using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Telecom.Contract.AI;
using Telecom.Provider.Client.AI;

namespace Telecom.Provider.Client;

public static class ProviderClientServiceCollectionExtensions
{
    public static IServiceCollection AddTelecomProviderClients(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var options = configuration
            .GetSection(LiteLlmOptions.SectionName)
            .Get<LiteLlmOptions>() ?? new LiteLlmOptions();

        services.AddSingleton(options);
        services.AddHttpClient<IListingDiscoveryAgent, LiteLlmListingDiscoveryAgent>();
        return services;
    }
}
