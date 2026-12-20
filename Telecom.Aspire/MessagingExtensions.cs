using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Azure;

namespace Telecom.Aspire;

public static class MessagingExtensions
{
    public static IResourceBuilder<AzureServiceBusResource> AddAppMessaging(
        this IDistributedApplicationBuilder builder,
        string name = "messaging")
    {
        var messaging = builder.AddAzureServiceBus(name)
            .RunAsEmulator();

        // Queues
        messaging.AddServiceBusQueue("sourcing")
            .WithProperties(q =>
            {
                q.MaxDeliveryCount = 10;
                q.LockDuration = TimeSpan.FromMinutes(1);
            });

        // Topics & Subscriptions
        var candidateListingsTopic = messaging.AddServiceBusTopic("candidate-listings");
        candidateListingsTopic.AddServiceBusSubscription("net-cost-estimation")
            .WithProperties(sub =>
            {
                sub.MaxDeliveryCount = 10;
                sub.LockDuration = TimeSpan.FromMinutes(1);
                // sub.Rules.Add(new AzureServiceBusRule("OnlyOrderPlaced")
                // {
                //     CorrelationFilter = new()
                //     {
                //         Subject = "OrderPlaced"
                //     }
                // });
            });

        return messaging;
    }
}
