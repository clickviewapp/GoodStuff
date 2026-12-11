namespace ClickView.GoodStuff.Queues.RabbitMq.Serialization;

using System.Text.Json;

public class SystemTextJsonMessageSerializer(JsonSerializerOptions options) : IMessageSerializer
{
    private readonly JsonSerializerOptions _options = options;

    public SystemTextJsonMessageSerializer() : this(GetDefaultOptions())
    {
    }

    public static JsonSerializerOptions GetDefaultOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public ReadOnlyMemory<byte> Serialize<TData>(MessageWrapper<TData> message)
    {
        return JsonSerializer.SerializeToUtf8Bytes(message, _options);
    }

    public MessageWrapper<TData>? Deserialize<TData>(ReadOnlySpan<byte> bytes)
    {
        return JsonSerializer.Deserialize<MessageWrapper<TData>>(bytes, _options);
    }
}
