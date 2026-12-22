namespace Telecom.Provider.Client.AI;

public sealed class LiteLlmOptions
{
    public const string SectionName = "LiteLLM";

    public string? BaseUrl { get; set; }
    public Dictionary<string, LiteLlmAgentOptions> Agents { get; set; } = new();
}

public sealed class LiteLlmAgentOptions
{
    public string? Model { get; set; }
    public string? ApiKey { get; set; }
}
