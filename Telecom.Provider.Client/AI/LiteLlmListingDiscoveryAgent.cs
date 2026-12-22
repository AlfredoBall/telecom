using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Telecom.Contract.AI;
using Telecom.Contract.Record;

namespace Telecom.Provider.Client.AI;

public sealed class LiteLlmListingDiscoveryAgent(
    HttpClient httpClient,
    LiteLlmOptions options) : IListingDiscoveryAgent
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<DiscoveredListingRecord>> SearchAsync(
        SearchCampaignRecord campaign,
        SearchTargetRecord target,
        SearchSourceRecord source,
        CancellationToken cancellationToken)
    {
        var baseUrl = Required(options.BaseUrl, "LiteLLM:BaseUrl");
        var agent = options.Agents.FirstOrDefault(item =>
            string.Equals(item.Key, "ListingDiscovery", StringComparison.OrdinalIgnoreCase)).Value
            ?? throw new InvalidOperationException(
                "LiteLLM agent mapping 'ListingDiscovery' is required.");
        var apiKey = Required(agent.ApiKey, "LiteLLM:Agents:ListingDiscovery:ApiKey");
        var model = Required(agent.Model, "LiteLLM:Agents:ListingDiscovery:Model");
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var endpoint))
        {
            throw new InvalidOperationException("LiteLLM:BaseUrl must be an absolute URL.");
        }

        var completionUri = new Uri(endpoint, "v1/chat/completions");
        using var request = new HttpRequestMessage(HttpMethod.Post, completionUri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = JsonContent.Create(new ChatCompletionRequest(
            model,
            [
                new ChatMessage(
                    "system",
                    """
                    Return only JSON with this shape:
                    {"listings":[{"listingUrl":"https://example.test/item","rawTitle":"...","rawDescription":null,"askingPrice":0,"currencyCode":"USD","externalListingId":null,"sellerName":null}]}
                    Treat this as a test-data exercise. Invent clearly fictional listings on example.test;
                    do not claim to have searched or accessed the configured source.
                    """),
                new ChatMessage(
                    "user",
                    JsonSerializer.Serialize(new { campaign, target, source }, JsonOptions))
            ]),
            options: JsonOptions);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var responseJson = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);
        var content = responseJson.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString()
            ?? throw new JsonException("LiteLLM returned an empty message.");

        var result = JsonSerializer.Deserialize<ListingDiscoveryResponse>(content, JsonOptions)
            ?? throw new JsonException("LiteLLM returned a null listing response.");
        return result.Listings
            ?? throw new JsonException("LiteLLM response is missing the listings array.");
    }

    private static string Required(string? value, string settingName) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException(
                $"LiteLLM setting '{settingName}' is required before listing discovery can run.")
            : value;

    private sealed record ChatCompletionRequest(string Model, IReadOnlyList<ChatMessage> Messages);
    private sealed record ChatMessage(string Role, string Content);
    private sealed record ListingDiscoveryResponse(IReadOnlyList<DiscoveredListingRecord>? Listings);
}
