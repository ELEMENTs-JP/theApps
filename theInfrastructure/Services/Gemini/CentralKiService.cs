using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

public interface IGeminiModelProfile<in TInput, TOutput>
{
    string ModelId { get; }
    double Temperature { get; }
    object? ResponseSchema { get; }
    string BuildPrompt(TInput input);
    TOutput MapOutput(string rawJson);
}

public sealed class GeminiApiService
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public GeminiApiService(HttpClient http) => _http = http;

    public async Task<TOutput> ExecuteAsync<TInput, TOutput>(
        IGeminiModelProfile<TInput, TOutput> profile,
        TInput input,
        string apiKey,
        CancellationToken ct = default)
    {
        string url = $"https://generativelanguage.googleapis.com/v1/models/{profile.ModelId}:generateContent?key={apiKey}";

    var body = new Dictionary<string, object?>
        {
            ["contents"] = new[]
            {
                new { role = "user", parts = new[] { new { text = profile.BuildPrompt(input) } } }
            },
            ["generationConfig"] = profile.ResponseSchema is null
                ? new { temperature = profile.Temperature }
                : new { temperature = profile.Temperature, responseMimeType = "application/json", responseSchema = profile.ResponseSchema }
        };

        using var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        using var resp = await _http.PostAsync(url, content, ct);
        resp.EnsureSuccessStatusCode();

        var env = await resp.Content.ReadFromJsonAsync<GeminiEnvelope>(JsonOpts, ct);
        string raw = env?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text
            ?? throw new InvalidOperationException("Leere Gemini-Antwort.");

        return profile.MapOutput(raw);
    }

    private sealed class GeminiEnvelope
    {
        [JsonPropertyName("candidates")] public List<Candidate>? Candidates { get; set; }
    }
    private sealed class Candidate
    {
        [JsonPropertyName("content")] public Content? Content { get; set; }
    }
    private sealed class Content
    {
        [JsonPropertyName("parts")] public List<Part>? Parts { get; set; }
    }
    private sealed class Part
    {
        [JsonPropertyName("text")] public string? Text { get; set; }
    }
}
 
