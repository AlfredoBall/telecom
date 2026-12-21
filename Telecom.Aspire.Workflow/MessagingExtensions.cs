using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Azure;

namespace Telecom.Aspire.Workflow;

public static class MessagingExtensions
{
    public static IResourceBuilder<AzureServiceBusResource> AddAppMessaging(
        this IDistributedApplicationBuilder builder,
        string name = "messaging")
    {
        var messaging = builder.AddAzureServiceBus(name)
            .RunAsEmulator();

        messaging.AddServiceBusQueue("sourcing")
            .WithProperties(queue =>
            {
                queue.MaxDeliveryCount = 10;
                queue.LockDuration = TimeSpan.FromMinutes(1);
            });

        var candidateTopic = messaging.AddServiceBusTopic("candidate-listings");
        candidateTopic.AddServiceBusSubscription("intake")
            .WithProperties(subscription =>
            {
                subscription.MaxDeliveryCount = 10;
                subscription.LockDuration = TimeSpan.FromMinutes(2);
            });

        var processingTopic = messaging.AddServiceBusTopic("listing-processing");

        processingTopic.AddServiceBusSubscription("qualification")
            .WithProperties(subscription =>
            {
                subscription.MaxDeliveryCount = 8;
                subscription.LockDuration = TimeSpan.FromMinutes(3);
            });

        processingTopic.AddServiceBusSubscription("itemization")
            .WithProperties(subscription =>
            {
                subscription.MaxDeliveryCount = 8;
                subscription.LockDuration = TimeSpan.FromMinutes(5);
            });

        processingTopic.AddServiceBusSubscription("valuation")
            .WithProperties(subscription =>
            {
                subscription.MaxDeliveryCount = 8;
                subscription.LockDuration = TimeSpan.FromMinutes(3);
            });

        processingTopic.AddServiceBusSubscription("draft-generation")
            .WithProperties(subscription =>
            {
                subscription.MaxDeliveryCount = 5;
                subscription.LockDuration = TimeSpan.FromMinutes(2);
            });

        return messaging;
    }
}
