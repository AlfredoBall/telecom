namespace Telecom.Provider.Client.Shippers;

public enum PackageWeightUnit
{
    Ounce,
    Pound,
    Gram,
    Kilogram
}

public sealed record ShippingAddress(
    string Name,
    string AddressLine1,
    string? AddressLine2,
    string City,
    string Region,
    string PostalCode,
    string CountryCode,
    string? PhoneNumber);

public sealed record ShippingPackage(
    decimal Weight,
    PackageWeightUnit WeightUnit,
    decimal? Length,
    decimal? Width,
    decimal? Height);

public sealed record ShippingRateRequest(
    ShippingAddress Origin,
    ShippingAddress Destination,
    ShippingPackage Package,
    decimal? InsuredValue,
    string CurrencyCode);

public sealed record ShippingRateQuote(
    string CarrierCode,
    string ServiceCode,
    decimal ShippingCost,
    decimal InsuranceCost,
    string CurrencyCode,
    DateTimeOffset? EstimatedDelivery,
    string? ProviderQuoteId);

public sealed record ShippingLabelRequest(
    ShippingRateRequest Shipment,
    string ServiceCode,
    string? ProviderQuoteId);

public sealed record ShippingLabelResult(
    string ProviderShipmentId,
    string ProviderLabelId,
    string TrackingNumber,
    decimal ShippingCost,
    decimal InsuranceCost,
    string CurrencyCode,
    DateTimeOffset CreatedAt);

public sealed record ShippingTrackingResult(
    string TrackingNumber,
    string Status,
    DateTimeOffset? LastUpdatedAt,
    DateTimeOffset? DeliveredAt);

public interface IShippingProviderClient
{
    string CarrierCode { get; }

    Task<IReadOnlyList<ShippingRateQuote>> GetRatesAsync(
        ShippingRateRequest request,
        CancellationToken cancellationToken);

    Task<ShippingLabelResult> CreateLabelAsync(
        ShippingLabelRequest request,
        CancellationToken cancellationToken);

    Task<ShippingTrackingResult> GetTrackingAsync(
        string trackingNumber,
        CancellationToken cancellationToken);
}

public interface IShippingProviderClientResolver
{
    IShippingProviderClient Resolve(string carrierCode);
}
