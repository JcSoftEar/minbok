namespace MinBok.AI;

public interface IAiProvider
{
    string Name { get; }
    Task<ChatCompletionResponse> ChatCompletionAsync(
        List<ChatMessage> messages,
        AiProviderConfig config,
        CancellationToken ct = default);
}

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class ChatCompletionResponse
{
    public string Content { get; set; } = string.Empty;
    public int TokensUsed { get; set; } = 0;
    public string Model { get; set; } = string.Empty;
}

public class AiProviderConfig
{
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int MaxTokens { get; set; } = 2000;
}