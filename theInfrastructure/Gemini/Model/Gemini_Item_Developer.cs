using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using theGeneration;

namespace theInfrastructure;

public sealed record Gem_BM_Request(
    Gem_GeneralDTO Item,
    string BusinessModelText,
    string Instructions,
    string Role,
    string Context,
    string Keywords,
    int EntriesPerCategory,
    int WordsPerEntry,
    IReadOnlyList<string> InScope,
    IReadOnlyList<string> OutOfScope
);



public sealed class Gem_BMC_Profile
    : IGeminiModelProfile<Gem_BM_Request, List<Gem_General_Result_Item>>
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

    public Gem_TransportConfig Transport { get; init; } = new(
             ApiVersion: Gem_ApiVersion.V1,
             ModelId: "gemini-3.5-flash-lite",
             Temperature: 0.5,
             UseGoogleSearch: false
         );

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

    public string BuildPrompt(Gem_BM_Request input)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(input.Role))
            sb.AppendLine($"Rolle: {input.Role.Trim()}");

        sb.AppendLine("Erstelle Einträge für das Business Model Canvas auf Deutsch.");
        sb.AppendLine($"Erstelle genau {Math.Max(1, input.EntriesPerCategory)} einzelne Einträge pro Kategorie.");
        sb.AppendLine($"Jeder Eintrag soll ca. {Math.Max(20, input.WordsPerEntry)} Wörter umfassen.");
        sb.AppendLine($"Kategorien: {string.Join(", ", CanvasCategories)}.");
        sb.AppendLine();

        string title = input.Item?.Title ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(title))
            sb.AppendLine($"Titel: {title}");

        if (!string.IsNullOrWhiteSpace(input.BusinessModelText))
            sb.AppendLine($"Geschäftsmodell: {input.BusinessModelText}");

        if (!string.IsNullOrWhiteSpace(input.Context))
            sb.AppendLine($"Kontext: {input.Context.Trim()}");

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

    public List<Gem_General_Result_Item> MapOutput(string rawJson)
    {
        string cleaned = StripCodeFences(rawJson);

        using var doc = JsonDocument.Parse(cleaned);
        if (!doc.RootElement.TryGetProperty("elements", out var elementsProp) ||
            elementsProp.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException($"Canvas-Einträge konnten nicht geparst werden. Rohdaten: {rawJson}");
        }

        var result = JsonSerializer.Deserialize<List<Gem_General_Result_Item>>(elementsProp.GetRawText(), ReadOpts);
        if (result is null || result.Count == 0)
            throw new InvalidOperationException($"Canvas-Einträge konnten nicht geparst werden. Rohdaten: {rawJson}");

        return result;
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
}