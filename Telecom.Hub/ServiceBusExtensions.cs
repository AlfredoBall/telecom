using Azure.Identity;
using Azure.Messaging.ServiceBus;
using Telecom.Hub.Workers;

namespace Telecom.Hub;

public static class ServiceBusExtensions
{
    public static IServiceCollection AddMessagingWorker(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(_ =>
        {
            var connection = configuration.GetConnectionString("messaging")
                ?? throw new InvalidOperationException("ConnectionStrings:messaging is missing.");

            return connection.Contains("SharedAccessKey=", StringComparison.OrdinalIgnoreCase)
                ? new ServiceBusClient(connection)
                : new ServiceBusClient(connection, new DefaultAzureCredential());
        });

        services.AddHostedService<CandidateListingsWorker>();
        services.AddHostedService<QualifyListingWorker>();
        services.AddHostedService<ItemizeListingWorker>();
        services.AddHostedService<ValuateListingWorker>();
        // services.AddHostedService<GenerateListingDraftWorker>(); // enable later

        return services;
    }
}