namespace Telecom.Provider.Client.Sources;

public enum SourceOfferStatus
{
    Pending,
    Accepted,
    Countered,
    Rejected,
    Withdrawn,
    Expired
}

public sealed record PurchaseOfferSubmission(
    string ExternalListingId,
    decimal Amount,
    string CurrencyCode,
    string? Message,
    DateTimeOffset? ExpiresAt);

public sealed record PurchaseOfferUpdate(
    string ExternalOfferId,
    SourceOfferStatus Status,
    decimal? CounterAmount,
    string CurrencyCode,
    string? SellerMessage,
    DateTimeOffset UpdatedAt);

public interface IPurchaseOfferClient
{
    string ProviderCode { get; }

    Task<string> SubmitOfferAsync(
        PurchaseOfferSubmission submission,
        CancellationToken cancellationToken);

    Task<PurchaseOfferUpdate> GetOfferUpdateAsync(
        string externalOfferId,
        CancellationToken cancellationToken);
}

public interface IPurchaseOfferClientResolver
{
    IPurchaseOfferClient Resolve(string providerCode);
}
