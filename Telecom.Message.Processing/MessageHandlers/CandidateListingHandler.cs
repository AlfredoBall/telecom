using Microsoft.Extensions.Logging;
using Telecom.Message.Contract;
using Wolverine;

namespace Telecom.Message.Processing.MessageHandlers;

public sealed class CandidateListingHandler(ILogger<CandidateListingHandler> logger)
{
    public async Task HandleAsync(CandidateListingMessage command, IMessageBus bus, CancellationToken ct)
    {
        logger.LogInformation(
            "Candidate listing received. ListingId={ListingId}, Source={Source}",
            command.DiscoveredListingId, command.Source);

        // For now just forward to qualification stage.
        // Later this can do light enrichment or quota checks.
        await bus.PublishAsync(new QualifyListingMessage(
            command.DiscoveredListingId,
            command.CorrelationId));
    }
}