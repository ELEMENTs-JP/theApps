using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using theInfrastructure;
using theInfrastructure.Classes;

public class GeminiStructuredService : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _modelId;

    public GeminiStructuredService(
        HttpClient httpClient,
        string apiKey,
        string modelId = "gemini-3.5-flash-lite")
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        _modelId = string.IsNullOrWhiteSpace(modelId) ? "gemini-3.5-flash-lite" : modelId;
    }

    private string BuildEndpointUrl() =>
        $"https://generativelanguage.googleapis.com/v1/models/{_modelId}:generateContent?key={_apiKey}";

    public async Task<TOutput> ProcessDtoAsync<TInput, TOutput>(
        TInput inputDto,
        string instruction,
        IEnumerable<string>? outputPropertyNames = null,
        double temperature = 0.2,
        int maxRetries = 3)
        where TInput : IDTO
        where TOutput : class, IDTO, new()
    {
        ArgumentNullException.ThrowIfNull(inputDto);

        var inputPayload = new
        {
            id = inputDto.ID,
            title = inputDto.Title,
            content = inputDto.Content,
            properties = inputDto.Properties
        };

        string serializedInput = JsonSerializer.Serialize(
            inputPayload,
            new JsonSerializerOptions { WriteIndented = true });

        string prompt = $"{instruction}\n\nEingabe-DTO (JSON):\n{serializedInput}";

        var dynamicProps = (outputPropertyNames ?? Enumerable.Empty<string>())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct()
            .ToDictionary(name => name, _ => new { type = "STRING" });

        var schema = new
        {
            type = "OBJECT",
            properties = new
            {
                id = new { type = "STRING" },
                title = new { type = "STRING" },
                content = new { type = "STRING" },
                properties = new
                {
                    type = "OBJECT",
                    properties = dynamicProps
                }
            },
            required = new[] { "id", "title", "content", "properties" }
        };

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = prompt } }
                }
            },
            generationConfig = new
            {
                temperature,
                responseMimeType = "application/json",
                responseSchema = schema
            }
        };

        string url = BuildEndpointUrl();
        int delayMs = 1000;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                string jsonRequest = JsonSerializer.Serialize(requestBody);
                using var httpContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(url, httpContent);
                string responseBody = await response.Content.ReadAsStringAsync();

                if ((int)response.StatusCode == 429 && attempt < maxRetries)
                {
                    await Task.Delay(delayMs);
                    delayMs *= 2;
                    continue;
                }

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException(
                        $"Gemini API Fehler ({(int)response.StatusCode} {response.ReasonPhrase}): {responseBody}");
                }

                var geminiResponse = JsonSerializer.Deserialize<GeminiApiResponse>(responseBody);
                string? rawJsonOutput = geminiResponse?
                    .Candidates?
                    .FirstOrDefault()?
                    .Content?
                    .Parts?
                    .FirstOrDefault()?
                    .Text;

                if (string.IsNullOrWhiteSpace(rawJsonOutput))
                {
                    throw new InvalidOperationException("Die API-Antwort enthielt keinen strukturierten JSON-Text.");
                }

                var dtoPayload = JsonSerializer.Deserialize<StructuredDtoPayload>(
                    rawJsonOutput,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? throw new InvalidOperationException("Deserialisierung des DTO-Payloads ergab null.");

                var outputDto = new TOutput
                {
                    ID = string.IsNullOrWhiteSpace(dtoPayload.Id) ? inputDto.ID : dtoPayload.Id,
                    Title = dtoPayload.Title ?? inputDto.Title,
                    Content = dtoPayload.Content
                };

                if (dtoPayload.Properties != null)
                {
                    foreach (var kvp in dtoPayload.Properties)
                    {
                        outputDto[kvp.Key] = ExtractJsonElementValue(kvp.Value) ?? string.Empty;
                    }
                }

                return outputDto;
            }
            catch (HttpRequestException) when (attempt < maxRetries)
            {
                await Task.Delay(delayMs);
                delayMs *= 2;
            }
            catch (TaskCanceledException) when (attempt < maxRetries)
            {
                await Task.Delay(delayMs);
                delayMs *= 2;
            }
        }

        throw new TimeoutException("Maximale Anzahl an Wiederholungsversuchen überschritten.");
    }

    private static string? ExtractJsonElementValue(object? value)
    {
        if (value is null)
            return null;

        if (value is not JsonElement element)
            return value.ToString();

        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.GetRawText(),
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Null => null,
            _ => element.GetRawText()
        };
    }

    public void Dispose()
    {
    }

    private sealed class GeminiApiResponse
    {
        [JsonPropertyName("candidates")]
        public List<Candidate>? Candidates { get; set; }
    }

    private sealed class Candidate
    {
        [JsonPropertyName("content")]
        public Content? Content { get; set; }
    }

    private sealed class Content
    {
        [JsonPropertyName("parts")]
        public List<Part>? Parts { get; set; }
    }

    private sealed class Part
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    private sealed class StructuredDtoPayload
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("content")]
        public string? Content { get; set; }

        [JsonPropertyName("properties")]
        public Dictionary<string, object?>? Properties { get; set; }
    }
}