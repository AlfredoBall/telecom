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

        // Optional queues (keep if you still need them)
        messaging.AddServiceBusQueue("sourcing")
            .WithProperties(q =>
            {
                q.MaxDeliveryCount = 10;
                q.LockDuration = TimeSpan.FromMinutes(1);
            });

        // ── Candidate listings (entry point) ──────────────────────────────
        var candidateTopic = messaging.AddServiceBusTopic("candidate-listings");
        candidateTopic.AddServiceBusSubscription("intake")
            .WithProperties(sub =>
            {
                sub.MaxDeliveryCount = 10;
                sub.LockDuration = TimeSpan.FromMinutes(2);
            });

        // ── Main processing pipeline ──────────────────────────────────────
        var processingTopic = messaging.AddServiceBusTopic("listing-processing");

        processingTopic.AddServiceBusSubscription("qualification")
            .WithProperties(sub =>
            {
                sub.MaxDeliveryCount = 8;
                sub.LockDuration = TimeSpan.FromMinutes(3);
            });

        processingTopic.AddServiceBusSubscription("itemization")
            .WithProperties(sub =>
            {
                sub.MaxDeliveryCount = 8;
                sub.LockDuration = TimeSpan.FromMinutes(5); // images can take longer
            });

        processingTopic.AddServiceBusSubscription("valuation")
            .WithProperties(sub =>
            {
                sub.MaxDeliveryCount = 8;
                sub.LockDuration = TimeSpan.FromMinutes(3);
            });

        processingTopic.AddServiceBusSubscription("draft-generation")
            .WithProperties(sub =>
            {
                sub.MaxDeliveryCount = 5;
                sub.LockDuration = TimeSpan.FromMinutes(2);
            });

        return messaging;
    }
}