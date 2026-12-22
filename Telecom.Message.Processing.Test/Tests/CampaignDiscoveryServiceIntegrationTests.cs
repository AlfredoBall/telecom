using Microsoft.EntityFrameworkCore;
using Moq;
using Telecom.Data.Entity.Listing;
using Telecom.Processing.Test.Fixtures;
using Telecom.Processing.Test.Mocks;
using Telecom.Processing.Test.Seeding;
using Telecom.Contract.Message;
using Telecom.Processing.Services;
using Wolverine;

namespace Telecom.Processing.Test;

public sealed class CampaignDiscoveryServiceIntegrationTests(
    CampaignDiscoveryTestFixture fixture)
    : IClassFixture<CampaignDiscoveryTestFixture>
{
    [Fact]
    public async Task Campaign_Seed_Produces_Candidate_Messages_Ready_For_Next_Worker()
    {
        await using var db = fixture.CreateDbContext();
        var campaign = PanasonicCampaignSeed.CreateActiveCampaign();
        db.SearchCampaigns.Add(campaign);
        await db.SaveChangesAsync();

        var publishedMessages = new List<CandidateListingMessage>();
        var messageBus = new Mock<IMessageBus>();
        messageBus
            .Setup(bus => bus.PublishAsync(
                It.IsAny<CandidateListingMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Callback<CandidateListingMessage, DeliveryOptions>(
                (message, _) => publishedMessages.Add(message))
            .Returns(ValueTask.CompletedTask);

        var service = new CampaignDiscoveryService(
            db,
            new MockListingDiscoveryAgent(),
            messageBus.Object,
            new Telecom.Processing.Mappings.ContractEntityMapper(),
            new Telecom.Processing.Services.CampaignQuotaService(db));
        const string correlationId = "panasonic-first-step";

        var discovered = await service.DiscoverAsync(
            campaign.Id,
            correlationId,
            CancellationToken.None);

        var persistedListings = await db.DiscoveredListings
            .AsNoTracking()
            .Where(listing => listing.SearchCampaignId == campaign.Id)
            .OrderBy(listing => listing.Id)
            .ToArrayAsync();
        var expectedResults = campaign.Targets
            .Select(target => new Telecom.Contract.Record.SearchTargetRecord(
                target.Id,
                target.FuzzyQuery,
                target.SearchInstructions,
                target.IsPartOrComponent,
                target.EstimatedResaleValue))
            .SelectMany(PanasonicCampaignSeed.MockAiSearchResults)
            .ToArray();

        Assert.Equal(expectedResults.Length, discovered.Count);
        Assert.Equal(expectedResults.Length, persistedListings.Length);
        Assert.Equal(4, await db.CampaignQuotaUsages
            .Where(usage => usage.CampaignQuota.SearchCampaignId == campaign.Id)
            .SumAsync(usage => usage.UnitsConsumed));
        Assert.All(persistedListings, listing =>
        {
            Assert.Equal(campaign.Id, listing.SearchCampaignId);
            Assert.Equal(campaign.SearchSources.Single().Id, listing.SearchSourceConfigId);
            Assert.Equal(ListingIntakeStatus.Discovered, listing.Status);
        });

        Assert.Equal(expectedResults.Length, publishedMessages.Count);
        Assert.Equal(
            persistedListings.Select(listing => listing.Id),
            publishedMessages.Select(message => message.DiscoveredListingId));
        Assert.All(publishedMessages, message =>
        {
            Assert.Equal("craigslist", message.Source);
            Assert.Equal(correlationId, message.CorrelationId);
        });
    }

}
