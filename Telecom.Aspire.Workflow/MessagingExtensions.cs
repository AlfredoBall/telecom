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

        messaging.AddServiceBusQueue("candidate-listings")
            .WithProperties(queue =>
            {
                queue.MaxDeliveryCount = 10;
                queue.LockDuration = TimeSpan.FromMinutes(2);
            });

        messaging.AddServiceBusQueue("listing-qualification")
            .WithProperties(queue =>
            {
                queue.MaxDeliveryCount = 8;
                queue.LockDuration = TimeSpan.FromMinutes(3);
            });

        messaging.AddServiceBusQueue("listing-itemization")
            .WithProperties(queue =>
            {
                queue.MaxDeliveryCount = 8;
                queue.LockDuration = TimeSpan.FromMinutes(5);
            });

        messaging.AddServiceBusQueue("listing-valuation")
            .WithProperties(queue =>
            {
                queue.MaxDeliveryCount = 8;
                queue.LockDuration = TimeSpan.FromMinutes(3);
            });

        messaging.AddServiceBusQueue("draft-generation")
            .WithProperties(queue =>
            {
                queue.MaxDeliveryCount = 5;
                queue.LockDuration = TimeSpan.FromMinutes(2);
            });

        return messaging;
    }
}
