using System.Text;
using System.Text.Json;

namespace MinBok.AI;

public class OpenAiProvider : IAiProvider
{
    private readonly IHttpClientFactory _httpClientFactory;

    public string Name => "openai";

    public OpenAiProvider(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ChatCompletionResponse> ChatCompletionAsync(
        List<ChatMessage> messages,
        AiProviderConfig config,
        CancellationToken ct = default)
    {
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.ApiKey}");

        var requestBody = new
        {
            model = config.Model,
            messages = messages.Select(m => new { role = m.Role, content = m.Content }).ToArray(),
            max_tokens = config.MaxTokens
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync($"{config.BaseUrl}/chat/completions", content, ct);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync(ct);
        using var doc = JsonDocument.Parse(responseJson);

        var root = doc.RootElement;
        var choice = root.GetProperty("choices")[0].GetProperty("message");
        var usage = root.GetProperty("usage");

        return new ChatCompletionResponse
        {
            Content = choice.GetProperty("content").GetString() ?? string.Empty,
            TokensUsed = usage.GetProperty("total_tokens").GetInt32(),
            Model = config.Model
        };
    }
}