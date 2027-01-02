using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using theGeneration;

namespace theInfrastructure;

public sealed record AI_QA_Request(
    Gem_GeneralDTO Item,
    string QuestionText,
    string Instructions,
    string Role,
    string Context,
    string Keywords,
    int AlternativesPerCategory,
    int WordsPerAnswer,
    string Aufgabe,
    string Unteraufgabe,
    IReadOnlyList<string> InScope,
    IReadOnlyList<string> OutOfScope
);

public sealed record AI_QA_Result_Mapping(
    AI_List_Result_Item Item,
    IReadOnlyList<string> IdentifiedCategories
);

public sealed class AI_QA_Response
{
    [JsonPropertyName("identified_categories")]
    public List<string> IdentifiedCategories { get; set; } = new();

    [JsonPropertyName("answers")]
    public List<AI_QA_AnswerItem> Answers { get; set; } = new();
}

public sealed class AI_QA_AnswerItem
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

public sealed class AI_QA_Profile :
    ILlmModelProfile<AI_QA_Request, List<AI_QA_Result_Mapping>>
{
    public LlmTransportConfig Transport { get; init; } = Helper.GetTransportProtocoll();

    public string? SystemRole => "Du lieferst strukturierte Ergebnisse im erwarteten JSON-Format.";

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

    public string BuildPrompt(AI_QA_Request input)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(input.Role))
            sb.AppendLine($"Rolle: {input.Role.Trim()}");

        sb.AppendLine($"Aufgabe: {input.Aufgabe} , {input.Unteraufgabe}");

        if (!string.IsNullOrWhiteSpace(input.Instructions))
            sb.AppendLine($"Anweisungen des Nutzers: {input.Instructions.Trim()}");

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

    public List<AI_QA_Result_Mapping> MapOutput(string rawJson)
    {
        string cleaned = Helper.StripCodeFences(rawJson);
        var parsed = JsonSerializer.Deserialize<AI_QA_Response>(cleaned, Helper.AIReadOpts)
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

            return new AI_QA_Result_Mapping(
                Item: new AI_List_Result_Item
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

}

