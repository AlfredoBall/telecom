// Telecom.Message.Contract/GenerateListingDraftMessage.cs
namespace Telecom.Message.Contract;

public sealed record GenerateListingDraftMessage(
    int DiscoveredListingId,
    int? InventoryProductId = null,
    string? CorrelationId = null);