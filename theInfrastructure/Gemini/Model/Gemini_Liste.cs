using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace theInfrastructure;

public sealed record KI_List_Entries_Generation_Request(
   string Instructions,
   string Role,
   string Context,
   string Keywords,
   int Count,
   int WordsPerItem,
   string Aufgabe
);

public sealed class Gem_List_Profile
    : IGeminiModelProfile<KI_List_Entries_Generation_Request, List<KI_General_Result_Item>>
{
    private static readonly JsonSerializerOptions ReadOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public Gem_TransportConfig Transport { get; init; } = new(
             ApiVersion: Gem_ApiVersion.V1,
             ModelId: "gemini-3.5-flash-lite",
             Temperature: 0.2,
             UseGoogleSearch: false
         );

    //public Gem_TransportConfig Transport { get; init; } = new(
    //    ApiVersion: Gem_ApiVersion.V1Beta,
    //    ModelId: "gemini-2.5-flash",
    //    Temperature: 0.5,
    //    UseGoogleSearch: true
    //);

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

    public string BuildPrompt(KI_List_Entries_Generation_Request input)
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

    public List<KI_General_Result_Item> MapOutput(string rawJson)
    {
        string cleaned = StripCodeFences(rawJson);
        var parsed = JsonSerializer.Deserialize<Gem_BusinessModelListResponse>(cleaned, ReadOpts);

        if (parsed?.Items is null || parsed.Items.Count == 0)
            throw new InvalidOperationException($"Listenelemente konnten nicht geparst werden. Rohdaten: {rawJson}");

        return parsed.Items;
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

    private sealed class Gem_BusinessModelListResponse
    {
        [JsonPropertyName("items")]
        public List<KI_General_Result_Item> Items { get; set; } = new();
    }
}
















