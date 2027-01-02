using Markdig;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace theInfrastructure
{
    public static partial class Helper
    {
        public static string ToAcronym(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            if (input.Length <= 9)
                return input;

            ReadOnlySpan<char> span = input.AsSpan();
            char[] buffer = new char[span.Length];
            int count = 0;
            bool isWordStart = true;

            for (int i = 0; i < span.Length; i++)
            {
                char c = span[i];

                if (char.IsWhiteSpace(c))
                {
                    isWordStart = true;
                }
                else if (isWordStart)
                {
                    buffer[count++] = char.ToUpperInvariant(c);
                    isWordStart = false;
                }
            }

            return new string(buffer, 0, count);
        }

        public static string? ExtractDomain(this string? url, bool includePort = false, bool removeWww = true)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri))
                return null;

            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                return null;

            var host = uri.Host;

            if (removeWww && host.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
                host = host[4..];

            if (includePort && !uri.IsDefaultPort)
                return $"{host}:{uri.Port}";

            return host;
        }
        public static DateTime StartOfYear(this DateTime date)
        {
            return new DateTime(date.Year, 1, 1, 0, 0, 0, date.Kind);
        }

        public static DateTime EndOfYear(this DateTime date)
        {
            if (date.Year == DateTime.MaxValue.Year)
            {
                return DateTime.SpecifyKind(DateTime.MaxValue, date.Kind);
            }

            DateTime nextYearStart = new DateTime(date.Year + 1, 1, 1, 0, 0, 0, date.Kind);
            return nextYearStart.AddTicks(-1);
        }

        public static IList<IDTO> FilterByTimeFrame(
            this IList<IDTO> items, IDTO TimeFrame)
        {
            if (TimeFrame == null)
                return items;

            DateTime startFilter = TimeFrame["Start"].ToSecureDateTime().Date;
            DateTime endFilter = TimeFrame["Ende"].ToSecureDateTime().Date;

            if (startFilter > endFilter)
            {
                return new List<IDTO>();
            }

            List<IDTO> result = items is ICollection<IDTO> col
                ? new List<IDTO>(col.Count)
                : new List<IDTO>();

            foreach (IDTO item in items)
            {
                DateTime itemStart = item.ToStartDate().Date;
                DateTime itemEnd = item.ToEndeDate().Date;

                if (itemStart <= itemEnd && itemStart <= endFilter && itemEnd >= startFilter)
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public static void ToPropertyName(this string? value, ref string target, [CallerArgumentExpression(nameof(target))] string? targetExpression = null)
        {
            if (string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(targetExpression))
            {
                var lastDot = targetExpression.LastIndexOf('.');
                target = lastDot >= 0 ? targetExpression[(lastDot + 1)..].Trim() : targetExpression.Trim();
            }
        }

        public static string MarkdownToHtml(this string markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
                return "";

            // var cleanedMarkdown = Regex.Replace(markdown, @"^\*([^\s\*])", "* $1", RegexOptions.Multiline);

            // Markdig Pipeline konfigurieren (Advanced für Tabellen, Listen, etc.)
            var pipeline = new MarkdownPipelineBuilder()
                .UseAdvancedExtensions()
                .Build();

            // Markdown zu HTML konvertieren
            return Markdown.ToHtml(markdown, pipeline);
        }



        public static bool IsNumeric(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            return int.TryParse(text.AsSpan(), NumberStyles.Integer, CultureInfo.InvariantCulture, out _);
        }
        private static readonly string[] Phrases = new string[]
        {
            "ein neues System entwickeln",
            "eine moderne Anwendung erstellen",
            "einen detaillierten Bericht erstellen",
            "eine sichere Plattform entwickeln",
            "komplexe Daten analysieren",
            "Geschäftsprozesse effizient optimieren",
            "die Kundenzufriedenheit deutlich verbessern",
            "technische Probleme schnell lösen",
            "wichtige Anforderungen klar definieren",
            "neue Funktionen erfolgreich implementieren",

            "eine zuverlässige Infrastruktur aufbauen",
            "sensible Daten sicher schützen",
            "wichtige Informationen zentral speichern",
            "große Datenmengen effizient verarbeiten",
            "bestehende Systeme regelmäßig warten",
            "veraltete Software vollständig ersetzen",
            "eine flexible Architektur entwickeln",
            "kritische Systeme zuverlässig überwachen",
            "technische Schnittstellen sauber integrieren",
            "externe Dienste sicher anbinden",

            "neue Benutzer erfolgreich registrieren",
            "Benutzer eindeutig identifizieren",
            "Benutzer sicher authentifizieren",
            "Zugriffsrechte gezielt verwalten",
            "vertrauliche Informationen verschlüsselt übertragen",
            "wichtige Dateien regelmäßig sichern",
            "beschädigte Daten vollständig wiederherstellen",
            "verdächtige Aktivitäten automatisch erkennen",
            "potenzielle Sicherheitsrisiken früh erkennen",
            "strenge Sicherheitsrichtlinien konsequent durchsetzen",

            "ein neues Projekt planen",
            "wichtige Projektziele gemeinsam definieren",
            "verfügbare Ressourcen sinnvoll verteilen",
            "wichtige Aufgaben rechtzeitig erledigen",
            "den aktuellen Projektstatus regelmäßig prüfen",
            "kritische Abhängigkeiten früh erkennen",
            "technische Herausforderungen gemeinsam lösen",
            "interne Teams effizient koordinieren",
            "klare Projektmeilensteine festlegen",
            "erfolgreiche Projekte nachhaltig umsetzen",

            "neue Geschäftsprozesse entwickeln",
            "bestehende Abläufe deutlich verbessern",
            "unnötige Arbeitsschritte konsequent reduzieren",
            "manuelle Aufgaben weitgehend automatisieren",
            "interne Prozesse sinnvoll vereinfachen",
            "wichtige Informationen zentral verwalten",
            "digitale Dokumente strukturiert organisieren",
            "gemeinsame Ressourcen effizient nutzen",
            "standardisierte Abläufe erfolgreich etablieren",
            "operative Kosten nachhaltig reduzieren",

            "neue Geschäftsmöglichkeiten identifizieren",
            "interessante Marktchancen früh erkennen",
            "aktuelle Markttrends regelmäßig analysieren",
            "strategische Entscheidungen fundiert treffen",
            "langfristige Geschäftsziele gemeinsam entwickeln",
            "nachhaltiges Unternehmenswachstum gezielt fördern",
            "neue Märkte erfolgreich erschließen",
            "bestehende Kundenbeziehungen langfristig stärken",
            "wichtige Geschäftspartner zuverlässig unterstützen",
            "neue Produkte erfolgreich vermarkten",

            "detaillierte Anforderungen dokumentieren",
            "technische Spezifikationen vollständig erfassen",
            "wichtige Änderungen sorgfältig dokumentieren",
            "aktuelle Projektdaten regelmäßig aktualisieren",
            "relevante Kennzahlen kontinuierlich überwachen",
            "geschäftliche Ergebnisse objektiv bewerten",
            "finanzielle Entwicklungen frühzeitig analysieren",
            "zukünftige Umsätze realistisch prognostizieren",
            "verfügbare Budgets sorgfältig planen",
            "finanzielle Ressourcen optimal einsetzen",

            "automatisierte Prozesse zuverlässig ausführen",
            "regelmäßige Aufgaben automatisch erledigen",
            "komplexe Arbeitsabläufe digitalisieren",
            "wiederkehrende Tätigkeiten effizient automatisieren",
            "interne Benachrichtigungen automatisch versenden",
            "wichtige Berichte automatisch erstellen",
            "neue Daten regelmäßig importieren",
            "aktuelle Daten automatisch synchronisieren",
            "verschiedene Systeme miteinander verbinden",
            "digitale Arbeitsabläufe zentral steuern",

            "technischen Support professionell anbieten",
            "Kundenanfragen schnell bearbeiten",
            "komplexe Kundenprobleme gezielt lösen",
            "wichtige Rückmeldungen systematisch erfassen",
            "die Servicequalität kontinuierlich verbessern",
            "Antwortzeiten deutlich verkürzen",
            "Kundenbedürfnisse besser verstehen",
            "Nutzerverhalten detailliert analysieren",
            "wertvolles Kundenfeedback regelmäßig sammeln",
            "kundenorientierte Lösungen gemeinsam entwickeln",

            "innovative Technologien erfolgreich einsetzen",
            "moderne Lösungen gezielt entwickeln",
            "neue Standards konsequent einführen",
            "technologische Entwicklungen aufmerksam beobachten",
            "digitale Möglichkeiten umfassend nutzen",
            "neue Wettbewerbsvorteile gezielt schaffen",
            "digitale Kompetenzen kontinuierlich erweitern",
            "technologische Risiken frühzeitig bewerten",
            "langfristige Strategien erfolgreich umsetzen",
            "digitale Transformation nachhaltig vorantreiben"
        };

        public static IEnumerable<string> RandomPhrases(int count = 10)
        {
            return Phrases
                .OrderBy(_ => Random.Shared.Next())
                .Take(count);
        }

        public static string ToValueIfNullOrEmpty(this object? obj, string value)
        {
            if (obj == null)
            {
                return value;
            }

            string str = obj.ToSecureString();
            return string.IsNullOrEmpty(str) ? value : str;
        }
        public static bool IsEmpty(this string? value)
        {
            return string.IsNullOrEmpty(value);
        }
        public static bool IsValidHttpsUrl(this string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            ReadOnlySpan<char> span = url.AsSpan().Trim();

            // 1. Schema-Prüfung ("https://")
            if (!span.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Schema abschneiden, um den Host-Teil zu analysieren
            span = span.Slice(8);

            // 2. Pfad/Query/Fragment abspalten, falls vorhanden
            int pathIndex = span.IndexOfAny('/', '?', '#');
            if (pathIndex >= 0)
            {
                span = span.Slice(0, pathIndex);
            }

            // 3. Port abspalten, falls vorhanden
            int portIndex = span.LastIndexOf(':');
            if (portIndex >= 0)
            {
                // Prüfen, ob nach dem Doppelpunkt ein gültiger Port folgt
                ReadOnlySpan<char> portSpan = span.Slice(portIndex + 1);
                if (portSpan.IsEmpty || !ushort.TryParse(portSpan, out _))
                {
                    return false;
                }
                span = span.Slice(0, portIndex);
            }

            // Host-Teil darf nach Entfernen von Port/Pfad nicht leer sein
            if (span.IsEmpty)
            {
                return false;
            }

            // 4. Prüfen auf gültigen Host (IPv4 oder Domain mit TLD)
            // Kein Punkt am Anfang oder Ende
            if (span[0] == '.' || span[^1] == '.')
            {
                return false;
            }

            // Host muss mindestens einen Punkt enthalten (z. B. "domain.com")
            // Ausgenommen: "localhost" für lokale Tests
            int dotIndex = span.IndexOf('.');
            if (dotIndex <= 0)
            {
                return span.Equals("localhost", StringComparison.OrdinalIgnoreCase);
            }

            // Keine zwei Punkte aufeinanderfolgend ("..")
            for (int i = 0; i < span.Length - 1; i++)
            {
                if (span[i] == '.' && span[i + 1] == '.')
                {
                    return false;
                }
            }

            return true;
        }

        public enum DefaultColor
        {
            transparent, weiss, hellgrau, grau, dunkelgrau, schwarz, violett, rot, orange, gelb, grün, blau, marine
        }
        public static string ColorByDefaultColor(DefaultColor color)
        {
            return DefaultColors().Find(se => se.Title == color.ToString()).ID;
        }
        public static string ColorByDefaultColorHex(DefaultColor color)
        {
            return DefaultColors().Find(se => se.Title == color.ToString())["Hex"];
        }
        public static List<IDTO> NoteColorsBorder()
        {
            List<IDTO> Items = new();

            Items.Add(new DTO() { ID = "#B8BFC9", Title = "hellgrau", ["Hex"] = "#B8BFC9" });
            Items.Add(new DTO() { ID = "#858E9B", Title = "grau", ["Hex"] = "#858E9B" });
            Items.Add(new DTO() { ID = "#565F6D", Title = "dunkelgrau", ["Hex"] = "#565F6D" });

            Items.Add(new DTO() { ID = "#182433", Title = "schwarz", ["Hex"] = "#182433" });

            Items.Add(new DTO() { ID = "#9B30C7", Title = "violett", ["Hex"] = "#9B30C7" });
            Items.Add(new DTO() { ID = "#E03142", Title = "rot", ["Hex"] = "#E03142" });
            Items.Add(new DTO() { ID = "#E86D14", Title = "orange", ["Hex"] = "#E86D14" });
            Items.Add(new DTO() { ID = "#F5D000", Title = "gelb", ["Hex"] = "#F5D000" });
            Items.Add(new DTO() { ID = "#1FA83D", Title = "grün", ["Hex"] = "#1FA83D" });
            Items.Add(new DTO() { ID = "#1D6FE5", Title = "blau", ["Hex"] = "#1D6FE5" });
            Items.Add(new DTO() { ID = "#254ED6", Title = "marine", ["Hex"] = "#254ED6" });

            return Items;
        }
        public static List<IDTO> NoteColors()
        {
            List<IDTO> Items = new();

            Items.Add(new DTO() { ID = "#ECEEF0", Title = "hellgrau", ["Hex"] = "#ECEEF0" });
            Items.Add(new DTO() { ID = "#D5D9DF", Title = "grau", ["Hex"] = "#D5D9DF" });
            Items.Add(new DTO() { ID = "#B8BFC9", Title = "dunkelgrau", ["Hex"] = "#B8BFC9" });

            Items.Add(new DTO() { ID = "#3A424E", Title = "schwarz", ["Hex"] = "#3A424E" });

            Items.Add(new DTO() { ID = "#E6B8FA", Title = "violett", ["Hex"] = "#E6B8FA" });
            Items.Add(new DTO() { ID = "#FBB6BC", Title = "rot", ["Hex"] = "#FBB6BC" });
            Items.Add(new DTO() { ID = "#FFD1A9", Title = "orange", ["Hex"] = "#FFD1A9" });
            Items.Add(new DTO() { ID = "#FFF9B1", Title = "gelb", ["Hex"] = "#FFF9B1" });
            Items.Add(new DTO() { ID = "#C6F6C8", Title = "grün", ["Hex"] = "#C6F6C8" });
            Items.Add(new DTO() { ID = "#B6D3FB", Title = "blau", ["Hex"] = "#B6D3FB" });
            Items.Add(new DTO() { ID = "#B5C7F8", Title = "marine", ["Hex"] = "#B5C7F8" });

            return Items;
        }
        public static List<IDTO> DefaultColors()
        {
            List<IDTO> Items = new();


            Items.Add(new DTO() { ID = "#00000000", Title = "transparent", ["Hex"] = "#00000000" });
            Items.Add(new DTO() { ID = "#ffffff", Title = "weiss", ["Hex"] = "#ffffff" });

            Items.Add(new DTO() { ID = "#a1a5ab", Title = "hellgrau", ["Hex"] = "#a1a5ab" });
            Items.Add(new DTO() { ID = "#626976", Title = "grau", ["Hex"] = "#626976" });
            Items.Add(new DTO() { ID = "#444a55", Title = "dunkelgrau", ["Hex"] = "#444a55" });

            Items.Add(new DTO() { ID = "#182433", Title = "schwarz", ["Hex"] = "#182433" });

            Items.Add(new DTO() { ID = "#8914a5", Title = "violett", ["Hex"] = "#8914a5" });
            Items.Add(new DTO() { ID = "var(--tblr-red)", Title = "rot", ["Hex"] = "#f01515" }); // #c11515
            Items.Add(new DTO() { ID = "var(--tblr-orange)", Title = "orange", ["Hex"] = "#f76707" }); // #f76707
            Items.Add(new DTO() { ID = "var(--tblr-yellow)", Title = "gelb", ["Hex"] = "#f5d700" });
            Items.Add(new DTO() { ID = "var(--tblr-green)", Title = "grün", ["Hex"] = "#0dc62a" });
            Items.Add(new DTO() { ID = "var(--tblr-blue)", Title = "blau", ["Hex"] = "#0461c0" });
            Items.Add(new DTO() { ID = "var(--tblr-marine)", Title = "marine", ["Hex"] = "#0461c0" });

            return Items;
        }


        // Colors 
        private static readonly string[] Formats = ["D", "N", "B", "P", "X"];

        public static bool IsValidGuid(this string? input)
        {
            Guid parsedGuid = Guid.Empty;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            ReadOnlySpan<char> span = input.AsSpan().Trim();

            // Prüft strikt gegen die vorgegebenen GUID-Formate (verhindert False Positives)
            foreach (var format in Formats)
            {
                if (Guid.TryParseExact(span, format, out parsedGuid))
                {
                    return true;
                }
            }

            return false;
        }
        public static List<tspColor> GetAllColors()
        {
            List<tspColor> colors = new List<tspColor>();

            colors.Add(new tspColor { HEX = "#1BA031", Color = GeneralColor.GreenDark });
            colors.Add(new tspColor { HEX = "#34A853", Color = GeneralColor.Green });
            colors.Add(new tspColor { HEX = "#36DB3C", Color = GeneralColor.GreenLight });

            colors.Add(new tspColor { HEX = "#D3133F", Color = GeneralColor.RedDark });
            colors.Add(new tspColor { HEX = "#E2104A", Color = GeneralColor.Red });
            colors.Add(new tspColor { HEX = "#EA2765", Color = GeneralColor.RedLight });

            colors.Add(new tspColor { HEX = "#0067CE", Color = GeneralColor.BlueDark });
            colors.Add(new tspColor { HEX = "#008CD8", Color = GeneralColor.Blue });
            colors.Add(new tspColor { HEX = "#0B91E5", Color = GeneralColor.BlueLight });

            colors.Add(new tspColor { HEX = "#AB117F", Color = GeneralColor.PinkLight });
            colors.Add(new tspColor { HEX = "#AB117F", Color = GeneralColor.Pink });
            colors.Add(new tspColor { HEX = "#AB117F", Color = GeneralColor.PinkDark });


            colors.Add(new tspColor { HEX = "#3B2F77", Color = GeneralColor.ViolettLight });
            colors.Add(new tspColor { HEX = "#3B2F77", Color = GeneralColor.Violett });
            colors.Add(new tspColor { HEX = "#3B2F77", Color = GeneralColor.ViolettDark });


            colors.Add(new tspColor { HEX = "#FCC200", Color = GeneralColor.YellowLight });
            colors.Add(new tspColor { HEX = "#FCC200", Color = GeneralColor.Yellow });
            colors.Add(new tspColor { HEX = "#FCC200", Color = GeneralColor.YellowDark });

            colors.Add(new tspColor { HEX = "#00A9A0", Color = GeneralColor.TurquoiseLight });
            colors.Add(new tspColor { HEX = "#00A9A0", Color = GeneralColor.Turquoise });
            colors.Add(new tspColor { HEX = "#00A9A0", Color = GeneralColor.TurquoiseDark });

            colors.Add(new tspColor { HEX = "#E2007D", Color = GeneralColor.RoseLight });
            colors.Add(new tspColor { HEX = "#E2007D", Color = GeneralColor.Rose });
            colors.Add(new tspColor { HEX = "#E2007D", Color = GeneralColor.RoseDark });

            colors.Add(new tspColor { HEX = "#E87A2C", Color = GeneralColor.OrangeLight });
            colors.Add(new tspColor { HEX = "#E87A2C", Color = GeneralColor.Orange });
            colors.Add(new tspColor { HEX = "#E87A2C", Color = GeneralColor.OrangeDark });

            // colors.Add(new tspColor { HEX = "#DC0A15", Color = GeneralColor.SignalRot });

            colors.Add(new tspColor { HEX = "#dddddd", Color = GeneralColor.Light });
            colors.Add(new tspColor { HEX = "#cccccc", Color = GeneralColor.Silver });
            colors.Add(new tspColor { HEX = "#aaaaaa", Color = GeneralColor.Grey });
            colors.Add(new tspColor { HEX = "#888888", Color = GeneralColor.Gray30 });
            colors.Add(new tspColor { HEX = "#666666", Color = GeneralColor.Gray50 });
            colors.Add(new tspColor { HEX = "#444444", Color = GeneralColor.Gray70 });
            colors.Add(new tspColor { HEX = "#222222", Color = GeneralColor.Dark });
            colors.Add(new tspColor { HEX = "#111111", Color = GeneralColor.Deep });
            colors.Add(new tspColor { HEX = "#000000", Color = GeneralColor.Deep });

            return colors;
        }
        public static tspColor GetColor(GeneralColor color)
        {
            return GetAllColors().FirstOrDefault(se => se.Color == color);
        }
        public static string ToNormalizedString(this string text, string toRemoveWord = "")
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            // 1. Wort entfernen (falls angegeben)
            if (!string.IsNullOrEmpty(toRemoveWord))
            {
                text = text.Replace(toRemoveWord, string.Empty);
            }

            if (text.Length == 0)
            {
                return string.Empty;
            }

            // 2. Maximale Kapazität vorab berechnen, um Array-Resizing zu verhindern
            // Im Worst-Case (nur Großbuchstaben) verdoppelt sich die Länge.
            StringBuilder newString = new StringBuilder(text.Length * 2);

            ReadOnlySpan<char> span = text.AsSpan();

            for (int i = 0; i < span.Length; i++)
            {
                char c = span[i];

                // Leerzeichen nur VOR Großbuchstaben einfügen, aber NICHT an Index 0
                if (char.IsUpper(c) && i > 0 && newString.Length > 0 && newString[newString.Length - 1] != ' ')
                {
                    newString.Append(' ');
                }

                newString.Append(c);
            }

            return newString.ToString();
        }

        private const string Base62Chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

        public static string ToShortCode(this Guid guid, int length = 5)
        {
            if (length < 1 || length > 6)
                throw new ArgumentOutOfRangeException(nameof(length));

            // SHA256 über die GUID bilden
            byte[] hash = SHA256.HashData(guid.ToByteArray());

            // Erste 4 Bytes als UInt32 verwenden
            uint value = BitConverter.ToUInt32(hash, 0);

            // Maximale Anzahl für die gewünschte Länge
            uint max = (uint)Math.Pow(62, length);

            value %= max;

            var result = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                result.Insert(0, Base62Chars[(int)(value % 62)]);
                value /= 62;
            }

            return result.ToString();
        }

        public static int ToSecureInt(this object text, int defaultValue = 0)
        {
            if (text == null || text == DBNull.Value)
                return defaultValue;

            // Falls das Objekt bereits ein numerischer Typ ist (z.B. double oder float)
            // fangen wir NaN hier direkt ab, bevor die Konvertierung fehlschlägt.
            if (text is double d && double.IsNaN(d))
                return defaultValue;
            if (text is float f && float.IsNaN(f))
                return defaultValue;

            string stringValue = text.ToString()?.Trim();

            if (string.IsNullOrEmpty(stringValue) || stringValue.Equals("NaN", StringComparison.OrdinalIgnoreCase))
                return defaultValue;

            // TryParse ist deutlich schneller als Convert.ToInt32 + Catch
            if (int.TryParse(stringValue, out int result))
            {
                return result;
            }

            // Normalisierung: Ersetzt das Komma durch einen Punkt, damit InvariantCulture 
            // die Fließkommazahl unabhängig von den Server-Regionaleinstellungen korrekt liest.
            string normalizedValue = stringValue.Replace(',', '.');

            if (double.TryParse(normalizedValue, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double dblResult))
            {
                return (int)Math.Round(dblResult);
            }

            return defaultValue;
        }
        public static string ToSecureString(this object? value, string placeholder = "")
        {
            // 1. Direktes Null-Handling (Pattern Matching)
            if (value is null)
                return placeholder;

            // 2. Performance-Boost: Falls es bereits ein String ist, Cast statt ToString()
            if (value is string s)
            {
                return string.IsNullOrWhiteSpace(s) ? placeholder : s;
            }

            // 3. Sicherer Aufruf von ToString() (nur einmal!)
            try
            {
                string? result = value.ToString();
                return string.IsNullOrWhiteSpace(result) ? placeholder : result;
            }
            catch (Exception ex)
            {
                // Fehler nur im Debug-Modus loggen
                System.Diagnostics.Debug.WriteLine($"ToSecureString FAIL: {ex.Message}");
                return placeholder; // Konsistent zum Null-Fall den Placeholder zurückgeben
            }
        }


        public static bool IsGuid(string input)
        {
            // Schneller Null- und Längencheck (Standard-GUIDs haben inkl. Bindestrichen 36 Zeichen)
            if (input == null || input.Length != 36)
                return false;

            // .NET 10 nutzt hier intern ReadOnlySpan<char> unter der Haube -> 0 Heap-Allokationen
            return Guid.TryParse(input, out _);
        }

        public static string ToSQLiteDateTimeString(this DateTime dt)
        {
            // 2023-06-19T09:00:00 

            string year = dt.Year.ToString();
            string month = (dt.Month <= 9) ? "0" + dt.Month.ToString() : dt.Month.ToString();
            string day = (dt.Day <= 9) ? "0" + dt.Day.ToString() : dt.Day.ToString();
            string hour = (dt.Hour <= 9) ? "0" + dt.Hour.ToString() : dt.Hour.ToString();
            string minute = (dt.Minute <= 9) ? "0" + dt.Minute.ToString() : dt.Minute.ToString();
            string second = (dt.Second <= 9) ? "0" + dt.Second.ToString() : dt.Second.ToString();

            string SQLite = year + "-" + month + "-" + day + "T" + hour + ":" + minute + ":" + second;

            System.Diagnostics.Debug.WriteLine("SQLite DateConversion: " + SQLite);

            return SQLite;
        }


        private static bool SafeConvertible(IConvertible convertible)
        {
            if (convertible == null)
                return false;

            switch (convertible.GetTypeCode())
            {
                case TypeCode.Boolean:
                return (bool)convertible;

                case TypeCode.String:
                return bool.TryParse((string)convertible, out var result)
                       && result;

                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.Byte:
                case TypeCode.SByte:
                case TypeCode.UInt16:
                case TypeCode.UInt32:
                case TypeCode.UInt64:
                return convertible.ToInt64(null) != 0;

                case TypeCode.Decimal:
                case TypeCode.Double:
                case TypeCode.Single:
                return convertible.ToDouble(null) != 0;

                default:
                return false;
            }
        }
        public static bool ToSecureBool(this object? obj)
        {
            return obj switch
            {
                null => false,
                bool b => b,
                int i => i != 0,
                string s when bool.TryParse(s, out var b) => b,
                string s when int.TryParse(s, out var i) => i != 0,
                IConvertible c => SafeConvertible(c), // Fallback für Spezialtypen
                _ => false
            };
        }
        public static string ToDate(this object? obj)
        {
            string val = obj.ToSecureString();

            if (val.Contains("T"))
            {
                val = val.SplitGetFirst("T");
            }

            return val;
        }

        public static string ToTimeField(this object? obj, bool includeSeconds = true)
        {
            string format = includeSeconds ? "HH:mm:ss" : "HH:mm";

            if (obj == null)
            {
                return string.Empty;
            }

            // 1. DateTime-Typ
            if (obj is DateTime dt)
            {
                return dt.ToString(format, CultureInfo.InvariantCulture);
            }

            // 2. DateOnly-Typ (.NET 6+)
            if (obj is DateOnly)
            {
                return string.Empty;
            }

            // 3. TimeOnly-Typ (.NET 6+)
            if (obj is TimeOnly to)
            {
                return to.ToString(format, CultureInfo.InvariantCulture);
            }

            // 4. TimeSpan-Typ
            if (obj is TimeSpan ts)
            {
                return DateTime.MinValue.Add(ts).ToString(format, CultureInfo.InvariantCulture);
            }

            // 5. String-Eingaben (z. B. aus HTML <input type="time">)
            string strInput = obj.ToString()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(strInput))
            {
                return string.Empty;
            }

            string[] timeFormats = ["HH:mm:ss", "HH:mm", "H:mm:ss", "H:mm", "hh:mm:ss tt", "hh:mm tt"];

            if (TimeOnly.TryParseExact(strInput, timeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly parsedTimeExact) ||
                TimeOnly.TryParseExact(strInput, timeFormats, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsedTimeExact))
            {
                return parsedTimeExact.ToString(format, CultureInfo.InvariantCulture);
            }

            if (TimeOnly.TryParse(strInput, CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly parsedTime) ||
                TimeOnly.TryParse(strInput, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsedTime))
            {
                return parsedTime.ToString(format, CultureInfo.InvariantCulture);
            }

            if (DateTime.TryParse(strInput, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDateTime) ||
                DateTime.TryParse(strInput, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsedDateTime))
            {
                return parsedDateTime.ToString(format, CultureInfo.InvariantCulture);
            }

            return string.Empty;
        }
        public static string ToDateField(this object? obj)
        {
            if (obj == null)
            {
                return string.Empty;
            }

            // 1. Echter DateTime-Typ
            if (obj is DateTime dt)
            {
                return dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            // 2. TimeSpan-Typ (Interpretation als Dauer seit/ab einem Basisdatum oder Zeitanteil)
            if (obj is TimeSpan ts)
            {
                return DateTime.MinValue.Add(ts).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            // 3. String-Eingaben
            string strInput = obj.ToString()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(strInput))
            {
                return string.Empty;
            }

            // Versuch, den String in ein gültiges Datum zu parsen (unterstützt verschiedene Formate & Kulturen)
            if (DateTime.TryParse(strInput, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate) ||
                DateTime.TryParse(strInput, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsedDate))
            {
                return parsedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            // Rückgabe bei nicht parsbaren Werten
            return string.Empty;
        }
        public static string SplitGetFirst(this string text, string separator = "-")
        {
            if (!text.Contains(separator))
            {
                return text;
            }

            List<char> cs = new List<char>();
            if (separator.Length > 1)
            {
                foreach (char c in separator)
                {
                    cs.Add(c);
                }
                return text.Split(cs.ToArray(), StringSplitOptions.RemoveEmptyEntries)[0];
            }
            return text.Split(new string[] { separator }, StringSplitOptions.RemoveEmptyEntries)[0];
        }
        public static string SplitGetLast(this string text, string separator = ".")
        {
            try
            {
                if (text == null)
                {
                    return string.Empty;
                }

                string[] arr = text.Split(new string[] { separator }, StringSplitOptions.RemoveEmptyEntries);
                return arr[arr.Length - 1];
            }
            catch
            {
                return string.Empty;
            }
        }

        public static DateTime TrimToMinute(this DateTime dateTime)
        {
            return new DateTime(
                dateTime.Year,
                dateTime.Month,
                dateTime.Day,
                dateTime.Hour,
                dateTime.Minute,
                0,
                0,
                dateTime.Kind);
        }
        public static DateTime ToSecureDateTime(this object text)
        {

            try
            {
                if (text == null)
                    return DateTime.Now;

                if (string.IsNullOrEmpty(text.ToString()))
                {
                    return DateTime.MinValue;
                }

                if (text.ToSecureString().ToLower().Contains("T".ToLower()))
                {
                    string date = text.ToSecureString().SplitGetFirst("T");
                    string time = text.ToSecureString().SplitGetLast("T");

                    // check 
                    time = (time.SplitGetFirst(":").Length == 1) ? ("0" + time) : time;

                    DateTime newDate = Convert.ToDateTime(date + "T" + time);
                    return newDate;
                }

                return Convert.ToDateTime(text.ToString());
            }
            catch (Exception ex)
            {
                Debug.WriteLine("FAIL : DateTime Conversion : " + ex.Message);
                return DateTime.Now;
            }
        }
        public static double ToSecureDouble(this object value, double defaultIfNullOrEmpty = 0.0, double defaultIfZero = 0.0)
        {
            try
            {
                if (value == null)
                {
                    return defaultIfNullOrEmpty;
                }

                string text = value.ToString()?.Trim();

                if (string.IsNullOrEmpty(text))
                {
                    return defaultIfNullOrEmpty;
                }

                // Komma durch Punkt ersetzen für kulturunabhängiges Parsing (z. B. "12,34" -> "12.34")
                text = text.Replace(',', '.');

                if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                {
                    return result == 0.0 ? defaultIfZero : result;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("FAIL : ToSecureDouble : " + ex.Message);
            }

            return defaultIfNullOrEmpty;
        }
        public static decimal ToSecureDecimal(this object text, decimal defaultIfNullOrEmpty = 0m, decimal defaultIfZero = 0m)
        {
            try
            {
                if (text == null)
                {
                    return defaultIfNullOrEmpty;
                }

                if (string.IsNullOrEmpty(text.ToSecureString()))
                {
                    return defaultIfNullOrEmpty;
                }

                if (decimal.TryParse(text.ToSecureString(), out decimal result))
                {
                    return result == 0 ? defaultIfZero : result;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("FAIL : ToSecureDecimal : " + ex.Message);
            }

            return defaultIfNullOrEmpty;
        }

        public static Guid ToSecureGUID(this object text)
        {
            try
            {
                if (text == null)
                    return Guid.Empty;

                if (CheckGUID(text.ToString()))
                {
                    return new Guid(text.ToSecureString());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("FAIL : ToSecureGUID : " + ex.Message);
            }

            return Guid.Empty;
        }
        public static bool CheckGUID(string text)
        {
            return text != null
                   && text.Length == 36
                   && Guid.TryParseExact(text, "D", out _);
        }
        // Mail 
        public static bool IsMailFormat(this string mail)
        {
            if (mail.ToLower().Contains("@".ToLower()))
            {
                if (mail.ToLower().Contains(".".ToLower()))
                {
                    return true;
                }
            }

            return false;
        }

        private static readonly CultureInfo GermanCulture = CultureInfo.GetCultureInfo("de-DE");
        public static string ToFormat(this string input, FieldTyp typ)
        {

            switch (typ)
            {
                case FieldTyp.Date:
                    {
                        return input.ToSecureDateTime().ToShortDateString();
                    }
                case FieldTyp.Time:
                    {
                        return input.ToSecureDateTime().ToShortTimeString();
                    }
                case FieldTyp.DateTime:
                    {
                        return input.ToSecureDateTime().ToShortDateString() + " | " + input.ToSecureDateTime().ToShortTimeString();
                    }
                case FieldTyp.Money:
                    {
                        return input.ToSecureDecimal().ToString("C", GermanCulture);
                    }
                default:
                    {
                        break;
                    }
            }

            return input;
        }
        public static string ToFormat(this string input, TextFormat format)
        {
            switch (format)
            {
                case TextFormat.Datum:
                    {
                        if (string.IsNullOrEmpty(input))
                            return string.Empty;

                        CultureInfo culture = new CultureInfo("de-DE");
                        return input.ToSecureDateTime().ToString("ddd, d. MMM yyyy", culture);
                    }
                case TextFormat.Text:
                    {
                        return input.ToSecureString();
                    }
                case TextFormat.Integer:
                    {
                        return input.ToSecureInt().ToSecureString();
                    }
                case TextFormat.Decimal:
                    {
                        return input.ToSecureDecimal().ToString("F2");
                    }
                case TextFormat.Byte:
                    {
                        return input.ToDecimalFormat() + " Byte";
                    }
                case TextFormat.KB:
                    {
                        return input.ToDecimalFormat() + " KB";
                    }
                case TextFormat.MB:
                    {
                        return input.ToDecimalFormat() + " MB";
                    }
                case TextFormat.CamelCaseWithSpace:
                    {
                        return input.SplitCamelCase();
                    }
                case TextFormat.FileName:
                    {
                        if (string.IsNullOrEmpty(input))
                            return string.Empty;

                        return Path.GetFileName(input);
                    }
                default:
                    {
                        break;
                    }
            }

            return input;
        }
        public static string SplitCamelCase(this string? input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input ?? string.Empty;
            }

            var sb = new StringBuilder(input.Length + 8);

            for (int i = 0; i < input.Length; i++)
            {
                char current = input[i];

                if (i > 0 && char.IsUpper(current))
                {
                    bool prevIsLowerOrDigit = char.IsLower(input[i - 1]) || char.IsDigit(input[i - 1]);
                    bool nextIsLower = (i + 1 < input.Length) && char.IsLower(input[i + 1]);

                    if (prevIsLowerOrDigit || nextIsLower)
                    {
                        sb.Append(' ');
                    }
                }

                sb.Append(current);
            }

            return sb.ToString();
        }
        public static string ToDecimalFormat(this string input, int maxDecimals = 2)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Parsing der deutschen Zahlenformatierung
            if (decimal.TryParse(input, NumberStyles.Number, GermanCulture, out decimal parsedValue))
            {
                // "0.##" formatiert auf maximal 2 Nachkommastellen ohne auffüllende Nullen am Ende.
                // Für exakt 2 Nachkommastellen (z. B. "1.234,50") stattdessen "N2" verwenden.
                string formatPattern = "0." + new string('#', maxDecimals);
                return parsedValue.ToString(formatPattern, GermanCulture);
            }

            return input; // Rückgabe des Originalstrings, falls das Parsing fehlschlägt
        }
        public static int WeekOfYear(this DateTime date)
        {
            // Verwende die Kulturinformationen, um die Kalenderwoche zu berechnen
            Calendar calendar = CultureInfo.InvariantCulture.Calendar;
            CalendarWeekRule weekRule = CalendarWeekRule.FirstFourDayWeek; // ISO-8601 Konvention
            DayOfWeek firstDayOfWeek = DayOfWeek.Monday; // ISO-8601: Woche beginnt am Montag

            // Berechne die Kalenderwoche und gib sie zurück
            return calendar.GetWeekOfYear(date, weekRule, firstDayOfWeek);
        }
        public static string GetItemUrl(IDTO dto)
        {
            // Url 
            return "/Item/" + dto.ItemType.ToSecureString() + "/" + dto.GUID.ToSecureString();
        }
        public static int GetDayOfWeek(DayOfWeek dow)
        {
            switch (dow)
            {
                case DayOfWeek.Monday:
                    { return 1; }
                case DayOfWeek.Tuesday:
                    { return 2; }
                case DayOfWeek.Wednesday:
                    { return 3; }
                case DayOfWeek.Thursday:
                    { return 4; }
                case DayOfWeek.Friday:
                    { return 5; }
                case DayOfWeek.Saturday:
                    { return 6; }
                case DayOfWeek.Sunday:
                    { return 7; }
            }

            return 0;
        }
        public static List<DateTime> GetDates(int year, int month)
        {
            List<DateTime> dates = Enumerable.Range(1, DateTime.DaysInMonth(year, month))  // Days: 1, 2 ... 31 etc.
                             .Select(day => new DateTime(year, month, day)) // Map each day to a date
                             .ToList(); // Load dates into a list


            // Vorher
            DateTime first = dates.FirstOrDefault();
            int before = GetDayOfWeek(first.DayOfWeek) - 1;
            for (int b = 0; b < before; b++)
            {
                dates.Insert(0, first.AddDays(-b - 1));
            }

            // Nachher
            DateTime last = dates.LastOrDefault();
            int after = 7 - GetDayOfWeek(last.DayOfWeek);
            for (int a = 0; a < after; a++)
            {
                dates.Add(last.AddDays(a + 1));
            }

            // return
            return dates;
        }
        public static string ToYearMonth(this DateTime date, string trennzeichen = "")
        {
            return date.Date.Year + trennzeichen + date.Date.Month;
        }

    }
}
