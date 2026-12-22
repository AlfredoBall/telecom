using Telecom.Contract.Record;
using Telecom.Data.Entity.Campaign;

namespace Telecom.Processing.Test.Seeding;

public static class PanasonicCampaignSeed
{
    public static Telecom.Data.Entity.Campaign.SearchCampaign CreateActiveCampaign()
    {
        return new Telecom.Data.Entity.Campaign.SearchCampaign
        {
            Name = "Panasonic Business Phone Systems - Lot Buys",
            IsActive = true,
            DiscoveryInstructions = """
                Prefer complete or near-complete Panasonic business telephone system lots
                (KX-T / KX-TG / KX-NS series). Multiple handsets + base preferred.
                Exclude single consumer handsets and pure scrap parts unless residual value is high.
                """,
            GlobalValuationPrompt = "Estimate resale value against current eBay sold comps for similar complete systems; apply lot discount for incomplete kits.",
            MinimumTargetMargin = 0.35m,
            Targets =
            {
                new Telecom.Data.Entity.Campaign.SearchTarget
                {
                    FuzzyQuery = "Panasonic KX-TDA / KX-NS system lot",
                    SearchInstructions = "Look for multi-unit office/phone system lots, preferably with handsets and power supplies.",
                    IsPartOrComponent = false,
                    EstimatedResaleValue = 450m
                },
                new Telecom.Data.Entity.Campaign.SearchTarget
                {
                    FuzzyQuery = "Panasonic cordless business phone multi-handset kit lot",
                    SearchInstructions = "Bulk cordless systems sold as a lot.",
                    IsPartOrComponent = false,
                    EstimatedResaleValue = 280m
                }
            },
            SearchSources =
            {
                new Telecom.Data.Entity.Source.SearchSourceConfig
                {
                    SourceProviderId = 2,
                    IsEnabled = true,
                    SearchInstructions = "Search Craigslist for complete Panasonic business phone systems."
                }
            },
            Quotas =
            {
                new CampaignQuota
                {
                    Metric = CampaignQuotaMetric.SearchRequests,
                    Window = CampaignQuotaWindow.PerRun,
                    MaximumUnits = 2
                },
                new CampaignQuota
                {
                    Metric = CampaignQuotaMetric.CandidateListings,
                    Window = CampaignQuotaWindow.PerRun,
                    MaximumUnits = 2
                }
            }
        };
    }

    public static IReadOnlyList<DiscoveredListingRecord> MockAiSearchResults(SearchTargetRecord target) =>
    [
        target.FuzzyQuery.Contains("KX-TDA", StringComparison.OrdinalIgnoreCase)
            ? new DiscoveredListingRecord(
                "https://example.com/listings/panasonic-kx-lot-123",
                "Panasonic KX-TDA100 system + 12 handsets - LOT",
                "Complete office system, working when removed. Includes bases, handsets, power supplies.",
                175m,
                "USD",
                "cl-panasonic-lot-001",
                "OfficeLiquidator")
            : new DiscoveredListingRecord(
                "https://example.com/listings/panasonic-cordless-kit-456",
                "Panasonic business cordless phone multi-handset kit",
                "Four handsets, charging bases, and power supplies included.",
                95m,
                "USD",
                "cl-panasonic-lot-002",
                "OfficeLiquidator")
    ];
}
