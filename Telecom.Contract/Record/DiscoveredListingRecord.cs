namespace Telecom.Contract.Record;

public sealed record DiscoveredListingRecord(
    string ListingUrl,
    string RawTitle,
    string? RawDescription,
    decimal? AskingPrice,
    string CurrencyCode,
    string? ExternalListingId,
    string? SellerName);
