using Azure.Messaging.ServiceBus;
using Aspire.Hosting.ApplicationModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using Telecom.Data.Entity.Campaign;
using Telecom.Data.Entity.Listing;
using Telecom.Data.Entity.Source;
using Telecom.Hub.Test.Fixtures;
using Telecom.Message.Contract;

namespace Telecom.Hub.Test;

public sealed class CandidateListingIntakeTests(
    CandidateListingIntakeTestFixture fixture)
    : IClassFixture<CandidateListingIntakeTestFixture>
{
    [Fact]
    public async Task CandidateListing_Message_Traverses_Hub_And_Records_Qualification()
    {
        int listingId;
        await using (var db = fixture.CreateDbContext())
        {
            var sourceProvider = await db.SourceProviders.SingleAsync(provider => provider.Id == 2);
            var campaign = new SearchCampaign
            {
                Name = "Candidate listing intake test",
                IsActive = true,
                DiscoveryInstructions = "Qualification test campaign.",
                SearchSources =
                {
                    new SearchSourceConfig
                    {
                        SourceProvider = sourceProvider,
                        IsEnabled = true
                    }
                }
            };

            db.SearchCampaigns.Add(campaign);
            await db.SaveChangesAsync();

            var listing = new DiscoveredListing
            {
                SearchCampaignId = campaign.Id,
                SearchSourceConfigId = campaign.SearchSources.Single().Id,
                ListingUrl = "https://example.test/listings/panasonic-lot",
                ExternalListingId = "candidate-intake-e2e",
                RawTitle = "Panasonic business phone system lot",
                RawDescription = "A complete office phone system lot.",
                AskingPrice = 175m,
                CurrencyCode = "USD",
                Status = ListingIntakeStatus.Discovered,
                SellerName = "Test seller"
            };

            db.DiscoveredListings.Add(listing);
            await db.SaveChangesAsync();
            listingId = listing.Id;
        }

        var candidateMessage = new CandidateListingMessage(
            listingId,
            "craigslist",
            "candidate-intake-e2e",
            "candidate-intake-test");

        await using (var client = fixture.CreateServiceBusClient())
        await using (var sender = client.CreateSender("candidate-listings"))
        {
            var messageBody = JsonSerializer.SerializeToUtf8Bytes(
                candidateMessage,
                new JsonSerializerOptions(JsonSerializerDefaults.Web));
            await sender.SendMessageAsync(
                new ServiceBusMessage(new BinaryData(messageBody)));
        }

        await WaitForSuccessfulQualificationAsync(listingId);

        await using var verificationDb = fixture.CreateDbContext();
        var qualifiedStatusWasRecorded = await verificationDb.ListingStatusHistory
            .AsNoTracking()
            .AnyAsync(history =>
                history.DiscoveredListingId == listingId &&
                history.Status == ListingIntakeStatus.Qualified);

        Assert.True(qualifiedStatusWasRecorded);
    }

    private async Task WaitForSuccessfulQualificationAsync(int listingId)
    {
        var timeoutAt = DateTime.UtcNow.AddSeconds(45);

        while (DateTime.UtcNow < timeoutAt)
        {
            await using var db = fixture.CreateDbContext();
            var qualificationSucceeded = await db.ListingProcessingRuns
                .AsNoTracking()
                .AnyAsync(run =>
                    run.DiscoveredListingId == listingId &&
                    run.Stage == ListingProcessingStage.Qualification &&
                    run.Status == ListingProcessingStatus.Succeeded);

            if (qualificationSucceeded)
            {
                return;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(250));
        }

        await using var diagnosticDb = fixture.CreateDbContext();
        var processingRuns = await diagnosticDb.ListingProcessingRuns
            .AsNoTracking()
            .Where(run => run.DiscoveredListingId == listingId)
            .Select(run => $"{run.Stage}:{run.Status}")
            .ToArrayAsync();
        var listingStatus = await diagnosticDb.DiscoveredListings
            .AsNoTracking()
            .Where(listing => listing.Id == listingId)
            .Select(listing => listing.Status)
            .SingleAsync();

        await using var client = fixture.CreateServiceBusClient();
        await using var intakeReceiver = client.CreateReceiver("candidate-listings", "intake");
        var pendingMessages = await intakeReceiver.PeekMessagesAsync(10);
        await using var deadLetterReceiver = client.CreateReceiver(
            "candidate-listings",
            "intake",
            new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter });
        var deadLetterMessages = await deadLetterReceiver.PeekMessagesAsync(10);
        await using var processingReceiver = client.CreateReceiver(
            "listing-processing",
            "qualification");
        var processingMessages = await processingReceiver.PeekMessagesAsync(10);
        await using var processingDeadLetterReceiver = client.CreateReceiver(
            "listing-processing",
            "qualification",
            new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter });
        var processingDeadLetters = await processingDeadLetterReceiver.PeekMessagesAsync(10);
        var processingDeadLetterDetails = string.Join(
            Environment.NewLine,
            processingDeadLetters.Select(message =>
                $"{message.DeadLetterReason}: {message.DeadLetterErrorDescription}; body={message.Body}"));

        var loggerService = fixture.App.Services.GetRequiredService<ResourceLoggerService>();
        var hubLogs = new List<string>();
        await foreach (var batch in loggerService.GetAllAsync("hub"))
        {
            hubLogs.AddRange(batch.Select(line => line.Content));
        }

        throw new TimeoutException(
            $"Hub did not successfully qualify discovered listing {listingId} within 45 seconds."
            + $"{Environment.NewLine}Listing status: {listingStatus}; runs: {string.Join(", ", processingRuns)}."
            + $"{Environment.NewLine}Active subscription messages: {pendingMessages.Count}; dead letters: {deadLetterMessages.Count}."
            + $"{Environment.NewLine}Qualification messages: {processingMessages.Count}; dead letters: {processingDeadLetters.Count}."
            + $"{Environment.NewLine}Qualification dead-letter details:{Environment.NewLine}{processingDeadLetterDetails}"
            + $"{Environment.NewLine}Hub logs:{Environment.NewLine}{string.Join(Environment.NewLine, hubLogs)}");
    }
}
