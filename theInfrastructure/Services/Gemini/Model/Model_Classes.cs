using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace theInfrastructure
{

    public sealed class PassageAlternativeModel : IGeminiModelProfile<string, List<string>>
    {
        private static readonly JsonSerializerOptions ReadOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public string ModelId => "gemini-3.5-flash-lite";
        public double Temperature => 0.7;
        public object? ResponseSchema => new
        {
            type = "OBJECT",
            properties = new { alternatives = new { type = "ARRAY", items = new { type = "STRING" } } },
            required = new[] { "alternatives" }
        };

        public string BuildPrompt(string input) =>
            $"Erstelle 3 Alternativtexte im JSON-Feld \"alternatives\" (Array aus Strings): {input}";

        public List<string> MapOutput(string rawJson)
        {
            string cleaned = StripCodeFences(rawJson);
            var parsed = JsonSerializer.Deserialize<Result>(cleaned, ReadOpts);

            if (parsed?.Alternatives is null || parsed.Alternatives.Count == 0)
                throw new InvalidOperationException($"Alternativen konnten nicht geparst werden. Rohdaten: {rawJson}");

            return parsed.Alternatives;
        }

        private static string StripCodeFences(string text)
        {
            string t = text.Trim();
            if (!t.StartsWith("```"))
                return t;
            int firstNewline = t.IndexOf('\n');
            if (firstNewline >= 0)
                t = t[(firstNewline + 1)..];
            int lastFence = t.LastIndexOf("```", StringComparison.Ordinal);
            return lastFence >= 0 ? t[..lastFence].Trim() : t;
        }

        private sealed class Result
        {
            [JsonPropertyName("alternatives")]
            public List<string> Alternatives { get; set; } = new();
        }
    }

    public sealed class SummaryModel : IGeminiModelProfile<string, string>
    {
        public string ModelId => "gemini-3.5-flash-lite";
        public double Temperature => 0.2;
        public object? ResponseSchema => null;

        public string BuildPrompt(string input) => $"Fasse kurz zusammen: {input}";
        public string MapOutput(string rawJson) => rawJson.Trim();
    }

    public sealed class KeywordExtractionModel : IGeminiModelProfile<string, List<string>>
    {
        public string ModelId => "gemini-3.5-flash-lite";
        public double Temperature => 0.0;
        public object? ResponseSchema => new
        {
            type = "ARRAY",
            items = new { type = "STRING" }
        };

        public string BuildPrompt(string input) => $"Extrahiere Stichworte als JSON-Array: {input}";
        public List<string> MapOutput(string rawJson) =>
            JsonSerializer.Deserialize<List<string>>(rawJson) ?? new();
    }





    // Parameter Bedeutung
    // temperature	Steuert die Streuung/Kreativität der Token-Auswahl (niedrig = deterministischer, höher = vielfältiger).
    // topP	Nucleus-Sampling: berücksichtigt nur die kleinste Token-Menge, deren kumulierte Wahrscheinlichkeit topP erreicht.
    // topK	Begrenzt die Auswahl auf die topK wahrscheinlichsten Tokens je Schritt.
    // maxOutputTokens	Obergrenze für die erzeugte Antwortlänge in Tokens.
    // stopSequences	Liste von Zeichenketten, bei denen die Generierung sofort abbricht.
    // candidateCount	Anzahl der Antwortkandidaten (bei generateContent typischerweise 1).
    // responseMimeType	Gewünschtes Ausgabeformat, z. B. text/plain oder application/json.
    // responseSchema	Strukturiertes Schema für JSON-Antworten.
    // presencePenalty
    // frequencyPenalty	Strafen für bereits vorkommende Themen bzw. wiederholte Tokens (modellabhängig).
}
