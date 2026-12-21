using System.Text.Json;

namespace Telecom.Hub;

internal static class ServiceBusMessageSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static T? Deserialize<T>(BinaryData body) =>
        JsonSerializer.Deserialize<T>(body.ToMemory().Span, Options);
}
