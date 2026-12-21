using System.ComponentModel.DataAnnotations;
using Amiasea.Aspire.Workflow.Contract;
using Aspire.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Telecom.Aspire.Workflow;

public static class TelecomWorkflowsExtensions
{
    public static IDistributedApplicationBuilder AddTelecomWorkflows(
        this IDistributedApplicationBuilder builder)
    {
        var catalogSection = CapabilityCatalogOptions.SectionName;
        var catalogFilePathKey = $"{CapabilityCatalogOptions.SectionName}:FilePath";
        builder.Configuration[$"{catalogSection}:SourceKind"] =
            CapabilitySourceKind.SolutionFile.ToString();
        builder.Configuration[catalogFilePathKey] = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..",
            "..",
            "..",
            "..",
            "capabilities",
            "telecom.slnx"));
        builder.Configuration[$"{catalogSection}:CapabilityFilterPattern"] = string.Empty;

        builder.Services
            .AddOptionsWithValidateOnStart<CapabilityCatalogOptions>()
            .BindConfiguration(CapabilityCatalogOptions.SectionName)
            .ValidateDataAnnotations();

        builder.Services.AddSingleton<CapabilityCatalog>();

        var engine = new WorkflowEngine(builder);

        engine.AddWorkflow<SearchCampaignWorkflow, SearchCampaignWorkflowOptions>(options =>
        {
            options.Name = "search-campaign";
            options.DisplayName = "Search Campaign";
            options.IsInteractive = true;
            options.StartMessagingAndHub =
                builder.Configuration.GetValue("Testing:StartMessagingAndHub", true);
        });

        engine.Initialize(builder.Services);
        return builder;
    }
}
