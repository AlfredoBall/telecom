namespace Telecom.Contract.Record;

public sealed record SearchCampaignRecord(
    int Id,
    string Name,
    string DiscoveryInstructions,
    string GlobalValuationPrompt,
    decimal? MinimumTargetMargin);
