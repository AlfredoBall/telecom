using Aspire.Hosting;
using Microsoft.EntityFrameworkCore;
using Telecom.Common.Test;
using Telecom.Data;

namespace Telecom.Hub.Test.Fixtures;

public sealed class CandidateListingIntakeTestFixture
    : ServiceBusTestFixture<Projects.Telecom_Aspire, TestInfrastructureOutput, TelecomDbContext>
{
    private const string WorkflowResourceName = "search-campaign";

    protected override async Task<TestInfrastructureOutput> StartWithOutputAsync(
        DistributedApplication app,
        CancellationToken cancellationToken) =>
        await AspireWorkflowTestFixture.StartAsync<TestInfrastructureOutput>(
            app,
            WorkflowResourceName,
            cancellationToken);

    protected override string GetConnectionString(TestInfrastructureOutput output) =>
        output.ConnectionString;

    protected override string GetMessagingConnectionString(TestInfrastructureOutput output) =>
        output.MessagingConnectionString
        ?? throw new InvalidOperationException("The workflow returned no Service Bus connection string.");

    protected override void ConfigureDbContext(
        DbContextOptionsBuilder<TelecomDbContext> options,
        string connectionString)
    {
        options.UseSqlServer(connectionString);
    }

    protected override TelecomDbContext CreateDbContext(
        DbContextOptions<TelecomDbContext> options) => new(options);

    protected override async Task StopAsync(
        DistributedApplication app,
        CancellationToken cancellationToken) =>
        await AspireWorkflowTestFixture.StopAsync(app, WorkflowResourceName, cancellationToken);
}
