using Microsoft.Extensions.Logging;
using Telecom.Message.Contract;

namespace Telecom.Message.Processing;

public sealed class CandidateListingCostEstimationHandler(ILogger<CandidateListingCostEstimationHandler> logger)
{
    // Discovered automatically by Wolverine via naming convention + message type
    public async Task HandleAsync(CandidateListingMessage command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Processing candidate listing for {Source}", command.Source);
        // AI integration / domain work here...
    }
}