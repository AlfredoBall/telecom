// Telecom.Message.Contract/ValuateListingMessage.cs
namespace Telecom.Message.Contract;

public sealed record ValuateListingMessage(
    int DiscoveredListingId,
    string? CorrelationId = null);