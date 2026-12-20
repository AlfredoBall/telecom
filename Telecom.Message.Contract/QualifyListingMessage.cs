// Telecom.Message.Contract/QualifyListingMessage.cs
namespace Telecom.Message.Contract;

public sealed record QualifyListingMessage(
    int DiscoveredListingId,
    string? CorrelationId = null);