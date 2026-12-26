using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace theInfrastructure;

public sealed record Gem_Item_Optimize_Request(
    string Title,
    string BusinessModelText,
    string Instructions,
    string Role,
    string Context,
    string Keywords,
    int AlternativesCount,
    int WordsPerAlternative,
    IReadOnlyList<string> InScope,
    IReadOnlyList<string> OutOfScope
);



public sealed class Gem_Item_Optimize_Profile
    : IGeminiModelProfile<Gem_Item_Optimize_Request, List<Gem_General_Result_Item>>
{
    private static readonly JsonSerializerOptions ReadOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public Gem_TransportConfig Transport { get; init; } = new(
             ApiVersion: Gem_ApiVersion.V1,
             ModelId: "gemini-3.5-flash-lite",
             Temperature: 0.6,
             UseGoogleSearch: false
         );

    public object? ResponseSchema => new
    {
        type = "OBJECT",
        properties = new
        {
            optimizations = new
            {
                type = "ARRAY",
                items = new
                {
                    type = "OBJECT",
                    properties = new
                    {
                        nr = new { type = "INTEGER" },
                        titel = new { type = "STRING" },
                        kategorie = new { type = "STRING" },
                        description = new { type = "STRING" }
                    },
                    required = new[] { "nr", "titel", "kategorie", "description" }
                }
            }
        },
        required = new[] { "optimizations" }
    };

    public string BuildPrompt(Gem_Item_Optimize_Request input)
    {
        int count = Math.Clamp(input.AlternativesCount, 1, 30);
        int words = Math.Clamp(input.WordsPerAlternative, 20, 500);

        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(input.Role))
            sb.AppendLine($"Rolle: {input.Role.Trim()}");

        sb.AppendLine($"Aufgabe: Erstelle alternative Sachverhalte. Analysiere den gegenwärtigen Sachverhalt, extrahiere wesentliche Sachverhalte, füge weitere wesentliche Sachverhalte hinzu, stimme die Sachverhalte aufeinander ab, prüfe insgesamt auf Stimmigkeit und formuliere den Sachverhalt kompakt neu. ");
        sb.AppendLine($"Anzahl der Alternativen: genau {count}. ");
        sb.AppendLine($"Umfang je Alternative: ca. {words} Wörter. ");
        sb.AppendLine("Vergib für jeden Eintrag eine fortlaufende Nummer (nr ab 1), einen prägnanten Titel (titel), eine passende Kategorie (kategorie, z. B. Monetarisierung, Zielgruppe, Kanäle, Kostenstruktur, Wertversprechen) und eine Beschreibung (description). ");
        sb.AppendLine();

        if (!string.IsNullOrWhiteSpace(input.Title))
            sb.AppendLine($"Titel: {input.Title.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.BusinessModelText))
            sb.AppendLine($"Aktueller Sachverhalt: {input.BusinessModelText.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Instructions))
            sb.AppendLine($"Anweisungen: {input.Instructions.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Context))
            sb.AppendLine($"Kontext: {input.Context.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Keywords))
            sb.AppendLine($"Stichworte: {input.Keywords.Trim()}");

        sb.AppendLine("In-Scope:");
        sb.AppendLine(input.InScope.Count > 0 ? string.Join("; ", input.InScope) : "- keine Vorgaben");

        sb.AppendLine("Out-of-Scope:");
        sb.AppendLine(input.OutOfScope.Count > 0 ? string.Join("; ", input.OutOfScope) : "- keine Vorgaben");

        sb.AppendLine();
        sb.AppendLine("Gib das Ergebnis ausschließlich als JSON-Objekt mit dem Feld \"optimizations\" zurück.");
        return sb.ToString();
    }

    public List<Gem_General_Result_Item> MapOutput(string rawJson)
    {
        string cleaned = StripCodeFences(rawJson);
        var parsed = JsonSerializer.Deserialize<Gem_BM_Optimize_Response>(cleaned, ReadOpts);

        if (parsed?.Optimizations is null || parsed.Optimizations.Count == 0)
            throw new InvalidOperationException($"Optimierungsvorschläge konnten nicht geparst werden. Rohdaten: {rawJson}");

        return parsed.Optimizations;
    }

    private static string StripCodeFences(string text)
    {
        string t = text.Trim();
        if (!t.StartsWith("```", StringComparison.Ordinal))
            return t;

        int firstNewline = t.IndexOf('\n');
        if (firstNewline >= 0)
            t = t[(firstNewline + 1)..];

        int lastFence = t.LastIndexOf("```", StringComparison.Ordinal);
        return lastFence >= 0 ? t[..lastFence].Trim() : t;
    }

    private sealed class Gem_BM_Optimize_Response
    {
        [JsonPropertyName("optimizations")]
        public List<Gem_General_Result_Item> Optimizations { get; set; } = new();
    }
}