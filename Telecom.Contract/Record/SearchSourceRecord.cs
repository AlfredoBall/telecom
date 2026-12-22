namespace Telecom.Contract.Record;

public sealed record SearchSourceRecord(
    int Id,
    int SourceProviderId,
    string SourceProviderCode,
    string? SearchInstructions);
