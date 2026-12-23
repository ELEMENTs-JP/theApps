using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace theInfrastructure; 

public sealed class Gem_BM_Input
{
    public string Title { get; set; } = string.Empty;
    public string BusinessModelText { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public string Keywords { get; set; } = string.Empty;
    public int EntriesPerCategory { get; set; } = 7;
    public int WordsPerEntry { get; set; } = 120;
    public IReadOnlyList<string> InScope { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> OutOfScope { get; set; } = Array.Empty<string>();
}

public sealed class Gem_BM_Elem
{
    [JsonPropertyName("nr")]
    public int Nr { get; set; }

    [JsonPropertyName("titel")]
    public string Titel { get; set; } = string.Empty;

    [JsonPropertyName("kategorie")]
    public string Kategorie { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}

public sealed class Gem_BMC_Profile
    : IGeminiModelProfile<Gem_BM_Input, List<Gem_BM_Elem>>
{
    private static readonly JsonSerializerOptions ReadOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly string[] CanvasCategories =
    [
        "Key Partners",
        "Key Activities",
        "Key Resources",
        "Value Propositions",
        "Customer Relationships",
        "Channels",
        "Customer Segments",
        "Cost Structure",
        "Revenue Streams"
    ];

    public string ModelId { get; init; } = "gemini-3.5-flash-lite";
    public double Temperature => 0.5;

    public object? ResponseSchema => new
    {
        type = "OBJECT",
        properties = new
        {
            elements = new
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
        required = new[] { "elements" }
    };

    public string BuildPrompt(Gem_BM_Input input)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Erstelle Einträge für das Business Model Canvas auf Deutsch.");
        sb.AppendLine($"Erstelle genau {Math.Max(1, input.EntriesPerCategory)} einzelne Einträge pro Kategorie.");
        sb.AppendLine($"Jeder Eintrag soll ca. {Math.Max(20, input.WordsPerEntry)} Wörter umfassen.");
        sb.AppendLine($"Kategorien: {string.Join(", ", CanvasCategories)}.");
        sb.AppendLine();

        if (!string.IsNullOrWhiteSpace(input.Title))
            sb.AppendLine($"Titel: {input.Title}");

        if (!string.IsNullOrWhiteSpace(input.BusinessModelText))
            sb.AppendLine($"Geschäftsmodell: {input.BusinessModelText}");

        if (!string.IsNullOrWhiteSpace(input.Instructions))
            sb.AppendLine($"Anweisungen: {input.Instructions}");

        if (!string.IsNullOrWhiteSpace(input.Keywords))
            sb.AppendLine($"Stichworte: {input.Keywords}");

        sb.AppendLine("In-Scope:");
        sb.AppendLine(input.InScope.Count > 0 ? string.Join("; ", input.InScope) : "- keine Vorgaben");

        sb.AppendLine("Out-of-Scope:");
        sb.AppendLine(input.OutOfScope.Count > 0 ? string.Join("; ", input.OutOfScope) : "- keine Vorgaben");

        sb.AppendLine();
        sb.AppendLine("Gib das Ergebnis ausschließlich als JSON-Objekt mit dem Feld \"elements\" zurück.");
        return sb.ToString();
    }

    public List<Gem_BM_Elem> MapOutput(string rawJson)
    {
        string cleaned = StripCodeFences(rawJson);
        var parsed = JsonSerializer.Deserialize<BusinessModelResult>(cleaned, ReadOpts);

        if (parsed?.Elements is null || parsed.Elements.Count == 0)
            throw new InvalidOperationException($"Canvas-Einträge konnten nicht geparst werden. Rohdaten: {rawJson}");

        return parsed.Elements;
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

    private sealed class BusinessModelResult
    {
        [JsonPropertyName("elements")]
        public List<Gem_BM_Elem> Elements { get; set; } = new();
    }
}