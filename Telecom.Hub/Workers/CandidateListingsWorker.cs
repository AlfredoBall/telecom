using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Telecom.Message.Contract;
using Wolverine;

namespace Telecom.Hub.Workers;

public sealed class CandidateListingsWorker(
    ServiceBusClient client,
    IServiceScopeFactory scopeFactory,
    ILogger<CandidateListingsWorker> logger) : BackgroundService
{
    private ServiceBusProcessor? _processor;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _processor = client.CreateProcessor(
            topicName: "candidate-listings",
            subscriptionName: "net-cost-estimation",
            new ServiceBusProcessorOptions
            {
                MaxConcurrentCalls = 5,
                AutoCompleteMessages = false
            });

        _processor.ProcessMessageAsync += HandleMessageAsync;
        _processor.ProcessErrorAsync += HandleErrorAsync;

        await _processor.StartProcessingAsync(stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task HandleMessageAsync(ProcessMessageEventArgs args)
    {
        CandidateListingMessage? message;
        try
        {
            message = JsonSerializer.Deserialize<CandidateListingMessage>(
                args.Message.Body.ToMemory().Span);
        }
        catch (JsonException exception)
        {
            logger.LogWarning(
                exception,
                "Invalid candidate listing payload (MessageId: {MessageId})",
                args.Message.MessageId);
            await args.DeadLetterMessageAsync(
                args.Message,
                "DeserializationFailed",
                exception.Message,
                args.CancellationToken);
            return;
        }

        if (message is null)
        {
            logger.LogWarning(
                "Candidate listing payload was null (MessageId: {MessageId})",
                args.Message.MessageId);
            await args.DeadLetterMessageAsync(
                args.Message,
                "NullPayload",
                "Deserialized message was null.",
                args.CancellationToken);
            return;
        }

        await using var scope = scopeFactory.CreateAsyncScope();
        var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        await bus.InvokeAsync(message, args.CancellationToken);
        await args.CompleteMessageAsync(args.Message, args.CancellationToken);
    }

    private Task HandleErrorAsync(ProcessErrorEventArgs args)
    {
        logger.LogError(
            args.Exception,
            "Service Bus error on {EntityPath} ({Source})",
            args.EntityPath,
            args.ErrorSource);
        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_processor is not null)
        {
            await _processor.StopProcessingAsync(cancellationToken);
            await _processor.DisposeAsync();
        }

        await base.StopAsync(cancellationToken);
    }
}
