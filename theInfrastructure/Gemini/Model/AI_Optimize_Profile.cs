using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace theInfrastructure;

public sealed record AI_Optimize_Request(
    string Title,
    string Sachverhalt,
    string Instructions,
    string Role,
    string Context,
    string Keywords,
    string Aufgabe,
    int AlternativesCount,
    int WordsPerAlternative,
    IReadOnlyList<string> InScope,
    IReadOnlyList<string> OutOfScope
);

public sealed class AI_Optimize_Response
{
    [JsonPropertyName("optimizations")]
    public List<AI_List_Result_Item> Optimizations { get; set; } = new();
}

public sealed class AI_Optimize_Profile
    : ILlmModelProfile<AI_Optimize_Request, List<AI_List_Result_Item>>
{
    public LlmTransportConfig Transport { get; init; } = Helper.GetTransportProtocoll();

    public string? SystemRole => "Du lieferst strukturierte Ergebnisse im erwarteten JSON-Format.";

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

    public string BuildPrompt(AI_Optimize_Request input)
    {
        int count = Math.Clamp(input.AlternativesCount, 1, 30);
        int words = Math.Clamp(input.WordsPerAlternative, 20, 500);

        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(input.Role))
            sb.AppendLine($"Rolle: {input.Role.Trim()}");

        sb.AppendLine($"Aufgabe: {input.Aufgabe} ");
        sb.AppendLine($"Anzahl der Alternativen: genau {count}. ");
        sb.AppendLine($"Umfang je Alternative: ca. {words} Wörter. ");
        sb.AppendLine("Vergib für jeden Eintrag eine fortlaufende Nummer (nr ab 1), einen prägnanten Titel (titel), eine passende Kategorie (kategorie, z. B. Monetarisierung, Zielgruppe, Kanäle, Kostenstruktur, Wertversprechen) und eine Beschreibung (description). ");
        sb.AppendLine();

        if (!string.IsNullOrWhiteSpace(input.Title))
            sb.AppendLine($"Titel: {input.Title.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Sachverhalt))
            sb.AppendLine($"Sachverhalt: {input.Sachverhalt.Trim()}");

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

    public List<AI_List_Result_Item> MapOutput(string rawJson)
    {
        string cleaned = Helper.StripCodeFences(rawJson);
        var parsed = JsonSerializer.Deserialize<AI_Optimize_Response>(cleaned, Helper.AIReadOpts);

        if (parsed?.Optimizations is null || parsed.Optimizations.Count == 0)
            throw new InvalidOperationException($"Optimierungsvorschläge konnten nicht geparst werden. Rohdaten: {rawJson}");

        return parsed.Optimizations;
    }

 
}