using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using theGeneration;

namespace theInfrastructure;

public sealed record Gem_QA_Request(
    Gem_GeneralDTO Item,
    string QuestionText,
    string Instructions,
    string Role,
    string Context,
    string Keywords,
    int AlternativesPerCategory,
    int WordsPerAnswer,
    IReadOnlyList<string> InScope,
    IReadOnlyList<string> OutOfScope
);

public sealed class Gem_QA_Response
{
    [JsonPropertyName("identified_categories")]
    public List<string> IdentifiedCategories { get; set; } = new();

    [JsonPropertyName("answers")]
    public List<Gem_QA_AnswerItem> Answers { get; set; } = new();
}

public sealed class Gem_QA_AnswerItem
{
    [JsonPropertyName("nr")]
    public int Nr { get; set; }

    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("answer")]
    public string Answer { get; set; } = string.Empty;
}

public sealed class Gem_QA_Profile : IGeminiModelProfile<Gem_QA_Request, List<Gem_QA_Result_Mapping>>
{
    private static readonly JsonSerializerOptions ReadOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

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
            identified_categories = new
            {
                type = "ARRAY",
                items = new { type = "STRING" }
            },
            answers = new
            {
                type = "ARRAY",
                items = new
                {
                    type = "OBJECT",
                    properties = new
                    {
                        nr = new { type = "INTEGER" },
                        category = new { type = "STRING" },
                        title = new { type = "STRING" },
                        answer = new { type = "STRING" }
                    },
                    required = new[] { "nr", "category", "title", "answer" }
                }
            }
        },
        required = new[] { "identified_categories", "answers" }
    };

    public string BuildPrompt(Gem_QA_Request input)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(input.Role))
            sb.AppendLine($"Rolle: {input.Role.Trim()}");

        sb.AppendLine("Aufgabe: Beantworte die folgende Frage aus verschiedenen, sinnvoll passenden Perspektiven/Kategorien.");
        sb.AppendLine("Identifiziere und konstruiere die Kategorien zuerst selbstständig anhand der Frage und des Kontexts (z. B. Strategisch, Rechtlich, Finanziell, Technisch, Risiko, Kunde).");

        if (!string.IsNullOrWhiteSpace(input.Instructions))
            sb.AppendLine($"Zusätzliche Anweisungen: {input.Instructions.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Context))
            sb.AppendLine($"Kontext: {input.Context.Trim()}");

        if (!string.IsNullOrWhiteSpace(input.Keywords))
            sb.AppendLine($"Stichworte: {input.Keywords.Trim()}");

        sb.AppendLine($"Frage / Ausgangstext: {input.QuestionText}");
        sb.AppendLine($"Vorgaben: Erstelle ca. {input.AlternativesPerCategory} Antworten/Alternativen je identifizierter Kategorie. Jede Antwort soll ca. {input.WordsPerAnswer} Wörter umfassen.");

        if (input.InScope.Count > 0)
            sb.AppendLine($"In-Scope (unbedingt berücksichtigen): {string.Join("; ", input.InScope)}");

        if (input.OutOfScope.Count > 0)
            sb.AppendLine($"Out-of-Scope (strikt ausschließen): {string.Join("; ", input.OutOfScope)}");

        sb.AppendLine("Gib ausschließlich valides JSON gemäß dem Schema zurück.");
        return sb.ToString();
    }

    public List<Gem_QA_Result_Mapping> MapOutput(string rawJson)
    {
        string cleaned = StripCodeFences(rawJson);
        var parsed = JsonSerializer.Deserialize<Gem_QA_Response>(cleaned, ReadOpts)
            ?? throw new InvalidOperationException("QA-Antwort konnte nicht deserialisiert werden.");

        var categories = parsed.IdentifiedCategories
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        int counter = 1;
        return parsed.Answers.Select(a =>
        {
            string cat = !string.IsNullOrWhiteSpace(a.Category)
                ? a.Category.Trim()
                : categories.FirstOrDefault() ?? "Allgemein";

            return new Gem_QA_Result_Mapping(
                Item: new Gem_General_Result_Item
                {
                    Nr = a.Nr > 0 ? a.Nr : counter++,
                    Titel = a.Title?.Trim() ?? string.Empty,
                    Kategorie = cat,
                    Description = a.Answer?.Trim() ?? string.Empty
                },
                IdentifiedCategories: categories
            );
        }).ToList();
    }

    private static string StripCodeFences(string text)
    {
        string s = text.Trim();
        if (!s.StartsWith("```", StringComparison.Ordinal))
            return s;

        int firstNewLine = s.IndexOf('\n');
        if (firstNewLine >= 0)
            s = s[(firstNewLine + 1)..];

        int lastFence = s.LastIndexOf("```", StringComparison.Ordinal);
        if (lastFence >= 0)
            s = s[..lastFence];

        return s.Trim();
    }
}

public sealed record Gem_QA_Result_Mapping(
    Gem_General_Result_Item Item,
    IReadOnlyList<string> IdentifiedCategories
);