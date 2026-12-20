using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telecom.Data.Entity.Campaign;

public class SearchTarget
{
    public int Id { get; set; }
    public int SearchCampaignId { get; set; }
    public SearchCampaign SearchCampaign { get; set; } = null!;

    // Fuzzy product name, model number, or part description (e.g., "ThinkPad T480", "2015 Honda Civic alternator")
    [Required, MaxLength(250)]
    public string FuzzyQuery { get; set; } = string.Empty;

    public string SearchInstructions { get; set; } = string.Empty;

    // True if the agent is looking for loose components/parts rather than a complete unit
    public bool IsPartOrComponent { get; set; }

    // Optional reference price so the AI knows what "good value" looks like
    [Column(TypeName = "decimal(18,2)")]
    public decimal? EstimatedResaleValue { get; set; }
}