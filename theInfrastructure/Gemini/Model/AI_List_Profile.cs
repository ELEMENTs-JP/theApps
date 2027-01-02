using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace theInfrastructure;

public sealed record AI_List_Request(
   string Instructions,
   string Role,
   string Context,
   string Keywords,
   int Count,
   int WordsPerItem,
   string Aufgabe
);

public sealed class AI_List_Result_Item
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

public sealed class AI_List_Response
{
    [JsonPropertyName("items")]
    public List<AI_List_Result_Item> Items { get; set; } = new();
}

public sealed class AI_List_Profile
    : ILlmModelProfile<AI_List_Request, List<AI_List_Result_Item>>
{
    public LlmTransportConfig Transport { get; init; } = Helper.GetTransportProtocoll();

    public string? SystemRole => "Du lieferst strukturierte Ergebnisse im erwarteten JSON-Format.";

    public object? ResponseSchema => new
    {
        type = "OBJECT",
        properties = new
        {
            items = new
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
        required = new[] { "items" }
    };

    public string BuildPrompt(AI_List_Request input)
    {
        int count = Math.Clamp(input.Count, 1, 30);
        int words = Math.Clamp(input.WordsPerItem, 20, 400);

        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(input.Role))
            sb.AppendLine($"Rolle: {input.Role.Trim()}");

        sb.AppendLine($"Aufgabe: {input.Aufgabe}.");
        sb.AppendLine($"Anzahl der Listenelemente: genau {count}.");
        sb.AppendLine($"Umfang je Element: ca. {words} Wörter.");
        sb.AppendLine("Vergib für jedes Element eine fortlaufende Nummer (nr ab 1), einen prägnanten Titel (titel), eine passende inhaltlich fachlich beschreibende Kategorie (kategorie) und eine Beschreibung (description).");

        if (!string.IsNullOrWhiteSpace(input.Instructions))
            sb.AppendLine($"Anweisungen: {input.Instructions.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Context))
            sb.AppendLine($"Kontext: {input.Context.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Keywords))
            sb.AppendLine($"Stichworte: {input.Keywords.Trim()}");

        sb.AppendLine();
        sb.AppendLine("Gib das Ergebnis ausschließlich als JSON-Objekt mit dem Feld \"items\" zurück.");
        return sb.ToString();
    }

    public List<AI_List_Result_Item> MapOutput(string rawJson)
    {
        string cleaned = Helper.StripCodeFences(rawJson);
        var parsed = JsonSerializer.Deserialize<AI_List_Response>(cleaned, Helper.AIReadOpts);

        if (parsed?.Items is null || parsed.Items.Count == 0)
            throw new InvalidOperationException($"Listenelemente konnten nicht geparst werden. Rohdaten: {rawJson}");

        return parsed.Items;
    }
  
}
















