namespace Telecom.Contract.Message;

public sealed record ValuateListingMessage(
    int DiscoveredListingId,
    string? CorrelationId = null);