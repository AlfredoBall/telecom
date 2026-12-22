using System.Text.Json;
using Amiasea.Aspire.Workflow.Contract;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Azure;
using Aspire.Hosting.Dotnet;
using Microsoft.Extensions.DependencyInjection;

namespace Telecom.Aspire.Workflow;

/// <summary>
/// Aspire configuration workflow that owns the resources required for
/// search-campaign discovery and the first-stage message pipeline
/// (Service Bus topics/subscriptions + Hub workers).
///
/// This is a linear custom-resource definition (Amiasea WorkflowResource shape).
/// It is NOT the business/logical campaign pipeline.
/// </summary>
public sealed class SearchCampaignWorkflowOptions : WorkflowOptions
{
    /// <summary>
    /// Image tag used by the database migration container.
    /// </summary>
    public string ImageTag { get; set; } = "latest";

    /// <summary>
    /// Name of the Service Bus resource created by this workflow.
    /// </summary>
    public string MessagingResourceName { get; set; } = "messaging";

    /// <summary>
    /// Name of the Hub project resource.
    /// </summary>
    public string HubResourceName { get; set; } = "hub";

    public string DatabaseResourceName { get; set; } = "telecomdb";

    public string SqlServerResourceName { get; set; } = "sql";

    public bool StartMessagingAndHub { get; set; } = true;
}

public sealed class SearchCampaignWorkflow : WorkflowResource<SearchCampaignWorkflowOptions>
{
    private IResourceBuilder<AzureSqlServerResource>? _sql;
    private IResourceBuilder<AzureSqlDatabaseResource>? _database;
    private IResourceBuilder<ContainerResource>? _migration;
    private IResourceBuilder<AzureServiceBusResource>? _messaging;
    private IResourceBuilder<DotnetProjectResource>? _hub;

    public IResourceBuilder<AzureSqlDatabaseResource> Database =>
        _database ?? throw new InvalidOperationException("Configure() has not run yet.");

    /// <summary>
    /// Exposed so other workflows (or tests) can WaitFor / reference messaging.
    /// </summary>
    public IResourceBuilder<AzureServiceBusResource> Messaging =>
        _messaging ?? throw new InvalidOperationException("Configure() has not run yet.");

    /// <summary>
    /// Exposed so other workflows (or tests) can WaitFor / reference the Hub.
    /// </summary>
    public IResourceBuilder<DotnetProjectResource> Hub =>
        _hub ?? throw new InvalidOperationException("Configure() has not run yet.");

    protected override void RegisterCommands()
    {
        // Interactive start that also returns a small JSON summary useful for tests/dashboard.
        RegisterStartCommand(
            displayName: "Start Search Campaign Infrastructure",
            customHandler: async context =>
            {
                await StartAsync(context.CancellationToken);

                return CommandResults.Success(
                    message: "Search campaign infrastructure is ready.",
                    result: JsonSerializer.Serialize(new
                    {
                        ConnectionString = await GetConnectionStringAsync(context.CancellationToken),
                        MessagingConnectionString = Options.StartMessagingAndHub
                            ? await GetMessagingConnectionStringAsync(context.CancellationToken)
                            : null,
                        Messaging = Messaging.Resource.Name,
                        Hub = Hub.Resource.Name,
                        Queues = new[]
                        {
                            "candidate-listings",
                            "listing-qualification",
                            "listing-itemization",
                            "listing-valuation"
                        }
                    }),
                    resultFormat: CommandResultFormat.Json);
            });

        RegisterStopCommand(displayName: "Stop Search Campaign Infrastructure");
    }

    /// <summary>
    /// Structural registration only. No DI services allowed here.
    /// Mirrors the Amiasea DataWorkflow / ApplicationWorkflow pattern.
    /// </summary>
    public override void Configure()
    {
        _sql = Builder.AddAzureSqlServer(Options.SqlServerResourceName)
            .RunAsContainer(container =>
            {
                container
                    .WithImage("mssql/azure-sql-db-server", "latest")
                    .WithImageRegistry("mcr.microsoft.com")
                    .WithDataVolume()
                    .WithResourceTypeDisplayName("SQL Server")
                    .WithLifetime(ContainerLifetime.Session)
                    .WithParentRelationship(this)
                    .WithExplicitStart();
            });

        _database = _sql.AddDatabase(Options.DatabaseResourceName)
            .WithParentRelationship(this);

        _migration = Builder
            .AddContainer("migrations", "amiasea/ef-migrations", Options.ImageTag)
            .WithImageRegistry("ghcr.io")
            .WithImagePullPolicy(ImagePullPolicy.Always)
            .WithResourceTypeDisplayName("Database Migrations")
            .WithEnvironment("SQL_CONNECTION_STRING", Database)
            .WithLifetime(ContainerLifetime.Session)
            .WithParentRelationship(this)
            .WithExplicitStart()
            .WaitFor(Database);

        // ── Messaging (Service Bus emulator + topics/subscriptions) ──────────
        // Re-uses the existing Telecom.Aspire.Workflow.MessagingExtensions helper
        // so the queue/topic shape stays in one place.
        _messaging = Builder.AddAppMessaging(Options.MessagingResourceName);

        // Parent relationship so the dashboard groups resources under this workflow.
        _messaging
            .WithParentRelationship(this)
            .WithExplicitStart();

        // ── Hub workers (candidate intake → qualification → …) ───────────────
        _hub = Builder
            .AddDotnetProject(Options.HubResourceName, "../Telecom.Hub/Telecom.Hub.csproj")
            .WithReference(_messaging)
            .WithReference(Database)
            .WaitFor(Database)
            .WaitFor(_messaging)
            .WithParentRelationship(this);

        // Explicit start so the workflow (not the AppHost default) controls lifecycle
        // when AutoStart is false or when interactive commands are used.
        _hub.WithExplicitStart();
    }

    /// <summary>
    /// Called by WorkflowEngine once an IServiceProvider is available.
    /// Safe place for any DI-dependent final configuration.
    /// </summary>
    protected override void ConfigureResources(IServiceProvider services)
    {
        var catalog = services.GetRequiredService<CapabilityCatalog>();

        _migration = catalog.SourceKind switch
        {
            CapabilitySourceKind.SolutionFile => _migration!
                .WithEnvironment("MigrationProjects", catalog.MigrationReferenceList)
                .WithBindMount(catalog.CapabilitiesHostRoot, "/external"),
            CapabilitySourceKind.LockFile => _migration!
                .WithEnvironment("MigrationPackages", catalog.MigrationReferenceList),
            _ => throw new System.Diagnostics.UnreachableException(
                $"Unsupported capability source kind: {catalog.SourceKind}")
        };
    }

    private async Task<string> GetConnectionStringAsync(CancellationToken cancellationToken)
    {
        var connectionString = await Database.Resource.ConnectionStringExpression
            .GetValueAsync(cancellationToken);

        return string.IsNullOrWhiteSpace(connectionString)
            ? throw new InvalidOperationException("The Telecom database connection string is unavailable.")
            : connectionString;
    }

    private async Task<string> GetMessagingConnectionStringAsync(CancellationToken cancellationToken)
    {
        var connectionString = await Messaging.Resource.ConnectionStringExpression
            .GetValueAsync(cancellationToken);

        return string.IsNullOrWhiteSpace(connectionString)
            ? throw new InvalidOperationException("The Service Bus connection string is unavailable.")
            : connectionString;
    }

    protected override async Task StartCoreAsync(CancellationToken cancellationToken)
    {
        var commands = Services.GetRequiredService<ResourceCommandService>();
        var notifications = Services.GetRequiredService<ResourceNotificationService>();

        var sqlResult = await commands.ExecuteCommandAsync(
            _sql!.Resource,
            KnownResourceCommands.StartCommand,
            cancellationToken: cancellationToken);

        if (!sqlResult.Success)
        {
            throw new InvalidOperationException(
                sqlResult.Message ?? "Failed to start SQL Server.");
        }

        await notifications.WaitForResourceAsync(
            _sql.Resource.Name,
            KnownResourceStates.Running,
            cancellationToken);

        await notifications.WaitForResourceHealthyAsync(
            _sql.Resource.Name,
            WaitBehavior.WaitOnResourceUnavailable,
            cancellationToken);

        await notifications.WaitForResourceAsync(
            Database.Resource.Name,
            KnownResourceStates.Running,
            cancellationToken);

        await notifications.WaitForResourceHealthyAsync(
            Database.Resource.Name,
            WaitBehavior.WaitOnResourceUnavailable,
            cancellationToken);

        _ = await GetConnectionStringAsync(cancellationToken);

        var migrationResult = await commands.ExecuteCommandAsync(
            _migration!.Resource,
            KnownResourceCommands.StartCommand,
            cancellationToken: cancellationToken);

        if (!migrationResult.Success)
        {
            throw new InvalidOperationException(
                migrationResult.Message ?? "Failed to start database migrations.");
        }

        var migrationEvent = await notifications.WaitForResourceAsync(
            _migration.Resource.Name,
            e => KnownResourceStates.TerminalStates.Contains(e.Snapshot.State?.Text),
            cancellationToken);

        var migrationState = migrationEvent.Snapshot.State?.Text;
        var migrationExitCode = migrationEvent.Snapshot.ExitCode;

        if (migrationState != KnownResourceStates.Finished &&
            !(migrationState == KnownResourceStates.Exited && migrationExitCode is null or 0))
        {
            throw new InvalidOperationException(
                $"Database migrations failed (state: '{migrationState}', exit code: {migrationExitCode}).");
        }

        if (!Options.StartMessagingAndHub)
        {
            return;
        }

        // Start the Service Bus emulator and wait until healthy.
        var messagingResult = await commands.ExecuteCommandAsync(
            Messaging.Resource,
            KnownResourceCommands.StartCommand,
            cancellationToken: cancellationToken);

        if (!messagingResult.Success)
        {
            throw new InvalidOperationException(
                messagingResult.Message ?? "Failed to start Service Bus messaging.");
        }

        await notifications.WaitForResourceAsync(
            Messaging.Resource.Name,
            KnownResourceStates.Running,
            cancellationToken);

        await notifications.WaitForResourceHealthyAsync(
            Messaging.Resource.Name,
            WaitBehavior.WaitOnResourceUnavailable,
            cancellationToken);

        // 2. Start the Hub project (workers that consume the dedicated listing queues).
        var hubResult = await commands.ExecuteCommandAsync(
            Hub.Resource,
            KnownResourceCommands.StartCommand,
            cancellationToken: cancellationToken);

        if (!hubResult.Success)
        {
            throw new InvalidOperationException(
                hubResult.Message ?? "Failed to start Hub workers.");
        }

        await notifications.WaitForResourceAsync(
            Hub.Resource.Name,
            KnownResourceStates.Running,
            cancellationToken);

        await notifications.WaitForResourceHealthyAsync(
            Hub.Resource.Name,
            WaitBehavior.WaitOnResourceUnavailable,
            cancellationToken);
    }

    protected override async Task StopCoreAsync(CancellationToken cancellationToken)
    {
        var commands = Services.GetRequiredService<ResourceCommandService>();
        var notifications = Services.GetRequiredService<ResourceNotificationService>();

        if (Options.StartMessagingAndHub)
        {
            // Stop Hub first so it releases Service Bus processors cleanly.
            try
            {
                await commands.ExecuteCommandAsync(
                    Hub.Resource,
                    KnownResourceCommands.StopCommand,
                    cancellationToken: cancellationToken);
            }
            catch
            {
                // Already stopped or never started.
            }

            try
            {
                await notifications.WaitForResourceAsync(
                    Hub.Resource.Name,
                    e => e.Snapshot.State?.Text is null ||
                         e.Snapshot.State.Text == KnownResourceStates.NotStarted ||
                         KnownResourceStates.TerminalStates.Contains(e.Snapshot.State.Text),
                    cancellationToken);
            }
            catch
            {
                // Best-effort.
            }
        }

        try
        {
            await commands.ExecuteCommandAsync(
                _migration!.Resource,
                KnownResourceCommands.StopCommand,
                cancellationToken: cancellationToken);
        }
        catch
        {
            // The migration container may already have exited.
        }

        if (Options.StartMessagingAndHub)
        {
            var messagingResult = await commands.ExecuteCommandAsync(
                Messaging.Resource,
                KnownResourceCommands.StopCommand,
                cancellationToken: cancellationToken);

            if (messagingResult.Success)
            {
                await notifications.WaitForResourceAsync(
                    Messaging.Resource.Name,
                    e => e.Snapshot.State?.Text is null ||
                         e.Snapshot.State.Text == KnownResourceStates.NotStarted ||
                         KnownResourceStates.TerminalStates.Contains(e.Snapshot.State.Text),
                    cancellationToken);
            }
        }

        var sqlResult = await commands.ExecuteCommandAsync(
            _sql!.Resource,
            KnownResourceCommands.StopCommand,
            cancellationToken: cancellationToken);

        if (sqlResult.Success)
        {
            await notifications.WaitForResourceAsync(
                _sql.Resource.Name,
                e => e.Snapshot.State?.Text is null ||
                     e.Snapshot.State.Text == KnownResourceStates.NotStarted ||
                     KnownResourceStates.TerminalStates.Contains(e.Snapshot.State.Text),
                cancellationToken);
        }
    }
}