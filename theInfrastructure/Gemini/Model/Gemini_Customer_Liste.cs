using System.Text;
using System.Text.Json;

namespace theInfrastructure;

public sealed class Gem_CustomerListProfile
    : IGeminiModelProfile<Gem_List_Entries_Generation_Request, List<Gem_General_Result_Item>>
{
    private static readonly JsonSerializerOptions ReadOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public Gem_TransportConfig Transport { get; init; } = new(
            ApiVersion: Gem_ApiVersion.V1Beta,
            ModelId: "gemini-2.5-flash",
            Temperature: 0.5,
            UseGoogleSearch: true
        );

    public object? ResponseSchema => null;

    public string BuildPrompt(Gem_List_Entries_Generation_Request input)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(input.Role))
            sb.AppendLine($"Rolle: {input.Role.Trim()}");

        sb.AppendLine("Nutze die Google-Suche, um NUR reale, existierende Unternehmen zu recherchieren. Erfinde keine Firmen, Adressen, Ansprechpartner, Websites oder E-Mail-Adressen.");
        sb.AppendLine($"Erstelle genau {Math.Max(1, input.Count)} Einträge auf Deutsch.");
        sb.AppendLine($"Der Gesamtzielumfang für description liegt bei ca. {Math.Max(20, input.WordsPerItem)} Wörtern.");

        if (!string.IsNullOrWhiteSpace(input.Aufgabe))
            sb.AppendLine($"Aufgabe: {input.Aufgabe.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Instructions))
            sb.AppendLine($"Anweisungen: {input.Instructions.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Context))
            sb.AppendLine($"Kontext: {input.Context.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Keywords))
            sb.AppendLine($"Stichworte: {input.Keywords.Trim()}");

        sb.AppendLine();
        sb.AppendLine("Felder je Eintrag:");
        sb.AppendLine("- nr (int), titel (string), kategorie (string)");
        sb.AppendLine("- strasse_haus_nr (Straße + Hausnummer, sonst \"\")");
        sb.AppendLine("- plz_stadt (PLZ + Stadt, sonst \"\")");
        sb.AppendLine("- ansprechpartner (nur belegter Name/Funktion, sonst \"\")");
        sb.AppendLine("- website (reale URL, sonst \"\")");
        sb.AppendLine("- mail (nur belegte E-Mail, sonst \"\")");
        sb.AppendLine("- description: genau zwei kurze Absätze getrennt durch \"\\n\\n\" (1. kurze Firmenbeschreibung, 2. kurze Begründung für den Treffer).");
        sb.AppendLine();
        sb.AppendLine("Antworte ausschließlich mit validem JSON im Format {\"elements\":[...]} ohne Markdown-Codeblöcke.");

        return sb.ToString();
    }

    public List<Gem_General_Result_Item> MapOutput(string rawJson)
    {
        string json = ExtractJsonObject(rawJson);

        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("elements", out var elementsProp) ||
            elementsProp.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException($"Kundeneinträge konnten nicht geparst werden. Rohdaten: {rawJson}");
        }

        var result = JsonSerializer.Deserialize<List<Gem_General_Result_Item>>(elementsProp.GetRawText(), ReadOpts);
        if (result is null || result.Count == 0)
            throw new InvalidOperationException($"Kundeneinträge konnten nicht geparst werden. Rohdaten: {rawJson}");

        return result;
    }

    private static string ExtractJsonObject(string text)
    {
        string t = text.Trim();
        if (t.StartsWith("```"))
        {
            int firstNewline = t.IndexOf('\n');
            if (firstNewline >= 0)
                t = t[(firstNewline + 1)..];
            int lastFence = t.LastIndexOf("```", StringComparison.Ordinal);
            if (lastFence >= 0)
                t = t[..lastFence].Trim();
        }

        int start = t.IndexOf('{');
        int end = t.LastIndexOf('}');
        if (start >= 0 && end > start)
            return t[start..(end + 1)];

        return t;
    }
}