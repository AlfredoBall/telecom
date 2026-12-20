// Telecom.Message.Contract/CandidateListingMessage.cs
namespace Telecom.Message.Contract;

/// <summary>
/// Entry-point message after a listing has been discovered and persisted.
/// </summary>
public sealed record CandidateListingMessage(
    int DiscoveredListingId,
    string Source,                          // "craigslist", "ebay", etc.
    string? ExternalListingId = null,
    string? CorrelationId = null);