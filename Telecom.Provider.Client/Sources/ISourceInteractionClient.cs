namespace Telecom.Provider.Client.Sources;

public enum SourceInteractionChannel
{
    Email,
    MarketplaceMessaging,
    Phone,
    InPerson
}

public sealed record SourceInteractionRequest(
    string ExternalListingId,
    SourceInteractionChannel Channel,
    string? Recipient,
    string? Subject,
    string Message);

public sealed record SourceInteractionResult(
    string? ExternalMessageId,
    DateTimeOffset SentAt);

public sealed record SourceConversationMessage(
    string? ExternalMessageId,
    bool IsFromSeller,
    string? Subject,
    string Message,
    DateTimeOffset SentAt);

public interface ISourceInteractionClient
{
    string ProviderCode { get; }

    Task<SourceInteractionResult> SendMessageAsync(
        SourceInteractionRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<SourceConversationMessage>> GetConversationAsync(
        string externalListingId,
        string? conversationId,
        CancellationToken cancellationToken);
}

public interface ISourceInteractionClientResolver
{
    ISourceInteractionClient Resolve(string providerCode);
}
