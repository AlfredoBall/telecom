// Telecom.Message.Contract/ItemizeListingMessage.cs
namespace Telecom.Message.Contract;

public sealed record ItemizeListingMessage(
    int DiscoveredListingId,
    string? CorrelationId = null);