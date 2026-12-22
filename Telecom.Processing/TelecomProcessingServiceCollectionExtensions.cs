using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Telecom.Processing.Services;
using Telecom.Provider.Client;

namespace Telecom.Processing;

public static class TelecomProcessingServiceCollectionExtensions
{
    public static IServiceCollection AddTelecomProcessing(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddTelecomProviderClients(configuration);
        services.AddScoped<Mappings.ContractEntityMapper>();
        services.AddScoped<CampaignQuotaService>();
        services.AddScoped<CampaignDiscoveryService>();
        return services;
    }
}
