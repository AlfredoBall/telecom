namespace Telecom.Provider.Client.AI;

public sealed record DiscoveredListingDraft(
    string ListingUrl,
    string RawTitle,
    string? RawDescription,
    decimal? AskingPrice,
    string CurrencyCode,
    string? ExternalListingId,
    string? SellerName);
