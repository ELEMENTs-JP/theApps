using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;

namespace theInfrastructure
{
    public enum BoxStyle
    { 
        NULL = 0,

        Add = 1,
        Edit = 2,
        Search = 3,
    }
    public sealed class StoryLineItem
    {
        public string Nr { get; set; } = string.Empty;
        public string Titel { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Handlungsstrang { get; set; } = string.Empty;
    }

    public class ItemModel
    {
        // Diese Klasse nicht ändern // bzw. Gem_CheckBoxItemEntry zusätzlich berücksichtigen 
        public string Text { get; set; } = "";
        public bool IsChecked { get; set; }
    }

    // Link 
    public record LinkMetadata(string Title, string Description, Uri ResolvedUri);

    public class LinkMetadataExtractor
    {
        private static readonly Regex TitleRegex = new(
            @"<title[^>]*>(.*?)</title>",
            RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly Regex MetaTagRegex = new(
            @"<meta\b[^>]*>",
            RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly Regex AttrRegex = new(
            @"\b(name|property|content)\s*=\s*(?:""([^""]*)""|'([^']*)'|([^\s>]+))",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static bool TryExtractUrl(string? input, out Uri? uri)
        {
            uri = null;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string candidate = input.Trim();

            if (!candidate.Contains("http://", StringComparison.OrdinalIgnoreCase) &&
                !candidate.Contains("https://", StringComparison.OrdinalIgnoreCase) &&
                !candidate.Contains("www.", StringComparison.OrdinalIgnoreCase) &&
                !candidate.Contains(".com", StringComparison.OrdinalIgnoreCase) &&
                !candidate.Contains(".de", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!candidate.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !candidate.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                candidate = "https://" + candidate;
            }

            if (Uri.TryCreate(candidate, UriKind.Absolute, out Uri? parsed) &&
                (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps) &&
                parsed.Host.Contains('.'))
            {
                uri = parsed;
                return true;
            }

            return false;
        }

        public async Task<LinkMetadata?> FetchMetadataAsync(string? input, HttpClient Http, CancellationToken cancellationToken = default)
        {
            if (!TryExtractUrl(input, out Uri? uri) || uri is null)
                return null;

            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (compatible; MetadataFetcher/1.0)");

            using HttpResponseMessage response = await Http.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
                return new LinkMetadata(string.Empty, string.Empty, response.RequestMessage?.RequestUri ?? uri);

            string html = await response.Content.ReadAsStringAsync(cancellationToken);

            string title = ExtractTitle(html);
            string description = ExtractDescription(html);

            return new LinkMetadata(title, description, response.RequestMessage?.RequestUri ?? uri);
        }

        private static string ExtractTitle(string html)
        {
            Match match = TitleRegex.Match(html);
            if (!match.Success)
                return string.Empty;

            string raw = Regex.Replace(match.Groups[1].Value, @"\s+", " ").Trim();
            return WebUtility.HtmlDecode(raw);
        }

        private static string ExtractDescription(string html)
        {
            foreach (Match metaMatch in MetaTagRegex.Matches(html))
            {
                string? nameOrProp = null;
                string? content = null;

                foreach (Match attr in AttrRegex.Matches(metaMatch.Value))
                {
                    string key = attr.Groups[1].Value.ToLowerInvariant();
                    string val = attr.Groups[2].Success
                        ? attr.Groups[2].Value
                        : attr.Groups[3].Success
                            ? attr.Groups[3].Value
                            : attr.Groups[4].Value;

                    if (key is "name" or "property")
                        nameOrProp = val.Trim();
                    else if (key == "content")
                        content = val;
                }

                if (content is not null &&
                    (string.Equals(nameOrProp, "description", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(nameOrProp, "og:description", StringComparison.OrdinalIgnoreCase)))
                {
                    string cleaned = Regex.Replace(content, @"\s+", " ").Trim();
                    return WebUtility.HtmlDecode(cleaned);
                }
            }

            return string.Empty;
        }
    }
    public class EventRenderItem
    {
        public CalendarEvent Event { get; set; } = default!;
        public int RowStart { get; set; }
        public int RowSpan { get; set; }
        public int ColumnIndex { get; set; }
        public int MaxColumns { get; set; }

        public string LeftPositionCss => $"{(ColumnIndex * 100.0 / MaxColumns):F2}%";
        public string WidthCss => $"{(100.0 / MaxColumns):F2}%";
    }
    public class CalendarEvent
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string BackgroundColor { get; set; } = "#e7f1ff";
    }


    public class AudioEvent
    {
        public double CurrentTime { get; set; }
        public double Duration { get; set; }
        public double Volume { get; set; }
        public bool Muted { get; set; }
        public bool Ended { get; set; }
    }


    public enum GeneralColor
    {
        NULL = 0,

        GreenLight = 10,
        Green = 11,
        GreenDark = 12,

        RedLight = 30,
        Red = 31,
        RedDark = 32,

        BlueLight = 40,
        Blue = 41,
        BlueDark = 42,

        PinkLight = 51,
        Pink = 52,
        PinkDark = 53,

        ViolettLight = 61,
        Violett = 62,
        ViolettDark = 63,


        YellowLight = 71,
        Yellow = 72,
        YellowDark = 73,

        TurquoiseLight = 81,
        Turquoise = 82,
        TurquoiseDark = 83,

        RoseLight = 91,
        Rose = 92,
        RoseDark = 93,

        OrangeLight = 101,
        Orange = 102,
        OrangeDark = 103,

        // SignalRot = 12,

        Light = 201,
        Silver = 202,
        Grey = 203,
        Gray30 = 204,
        Gray50 = 205,
        Gray70 = 206,
        Dark = 207,
        Deep = 208,
        Black = 209,
    }
    public interface IColor
    {
        GeneralColor Color { get; set; }
        string HEX { get; set; }
    }
    public class tspColor : IColor
    {
        public GeneralColor Color { get; set; } = GeneralColor.NULL;
        public string HEX { get; set; } = string.Empty;
    }
    public class UrlAnalysis
    {
        public bool IsDevelopment { get; set; }
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public string Scheme { get; set; } = string.Empty;
        public string[] Segments { get; set; } = Array.Empty<string>();

        /// <summary>
        /// Prüft, ob ein bestimmter Suchbegriff in mindestens einem der Segmente enthalten ist.
        /// </summary>
        /// <param name="searchTerm">Der zu suchende String.</param>
        /// <param name="comparison">Optional: Die Art des String-Vergleichs (Standard: Ignoriert Groß-/Kleinschreibung).</param>
        /// <returns>True, wenn der Suchbegriff in irgendeinem Segment gefunden wurde.</returns>
        public bool ContainsInSegments(string searchTerm, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(searchTerm) || Segments == null)
            {
                return false;
            }

            return Segments.Any(segment => segment.Contains(searchTerm, comparison));
        }

        public static UrlAnalysis AnalyzeUrl(NavigationManager nm)
        {
            Uri uri = nm.ToAbsoluteUri(nm.Uri);

            // Bestimmung, ob es sich um eine Entwicklungsumgebung handelt
            bool isDev = uri.IsLoopback || uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase);

            // AbsolutePath nimmt nur den Pfad (ohne Query ? und ohne Fragment #)
            // ToBaseRelativePath sorgt dafür, dass die Base-URL der App abgezogen wird
            string relativePath = nm.ToBaseRelativePath(uri.GetLeftPart(UriPartial.Path));

            // Aufteilung in die einzelnen Segmente
            string[] cleanSegments = relativePath.Split('/', StringSplitOptions.RemoveEmptyEntries);

            return new UrlAnalysis
            {
                IsDevelopment = isDev,
                Host = uri.Host,
                Port = uri.Port,
                Scheme = uri.Scheme,
                Segments = cleanSegments
            };
        }
    }

    public static class Sections
    {
        // SectionOutlet, SectionContent 
        public static readonly object ModalOutlet = new();
    }
    public interface IDataValue
    {
        IField Field { get; set; }
        string Value { get; set; }

    }
    public class DataValue : IDataValue
    {
        public DataValue(IField field, string value)
        {
            Field = field;
            Value = value;
        }

        public IField Field { get; set; }
        public string Value { get; set; } = string.Empty;
    }

    public class KpiValue
    {
        public string Title { get; set; }
        public int Value { get; set; }
    }

    public class QueryResult : IQueryResult
    {
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Guid GUID { get; set; } = Guid.Empty;

        public List<IDTO> Items { get; set; } = new();

        public void Validate()
        {
            if (Status != "OK")
            {
                Console.WriteLine("FAIL: " + Message);
            }
        }
    }
    public class ItemHistory
    {

        public string OldValue { get; set; } = string.Empty;
        public string NewValue { get; set; } = string.Empty;
        public string Editor { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Property { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;

    }
    public class ItemProperty
    {
        public static ItemProperty Empty(string value) => new ItemProperty { Property = value, Value = string.Empty };
        public string Property { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
    public class Metadata
    {
        [DisplayName("Erstellt am")]
        public DateTime CreatedAt { get; set; } = DateTime.Now.Date;
        
        [DisplayName("Bearbeitet am")]
        public DateTime EditedAt { get; set; } = DateTime.Now.Date;

        [DisplayName("Erstellt von")]
        public Guid CreatedBy { get; set; } = Guid.Empty;

        [DisplayName("Bearbeitet von")]
        public Guid EditedBy { get; set; } = Guid.Empty;

        [DisplayName("Ersteller")]
        public string Creator { get; set; } = string.Empty;

        [DisplayName("Bearbeiter")]
        public string Editor { get; set; } = string.Empty;

        //[DisplayName("History")]
        //public string History { get; set; } = string.Empty;
    }

    public class FilterParameter : IFilterParameter
    {
        // Suche 
        public string Matchcode { get; set; } = string.Empty;

        // Filterung 
        public List<KeyValuePair<string, string>> Parameters { get; set; } = new();

        // Sortierung 
        public string SortColumn { get; set; } = string.Empty;
        public ListSortDirection? Direction { get; set; } = null;

        // Gruppierung 
        public string GroupColumn { get; set; } = string.Empty;
    }
    public class QueryParameter : IQueryParameter
    {
        // Identify 
        public Guid GUID { get; set; } = Guid.NewGuid();
        public Guid MasterGUID { get; set; } 
        public string ID { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Matchcode { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public Guid UserGUID { get; set; } = Guid.Empty;
        public string UserName { get; set; } = string.Empty;
        public bool IsPersonalizedQuery { get; set; } = false;
        public static IQueryParameter Default(string title)
        {
            IQueryParameter qp = new QueryParameter()
            {
                GUID = Guid.NewGuid(),
                Title = title
            };

            return qp;
        }

        public IEnumerable<string> ItemTypeExcludes { get; set; }

        // Validation 
        public string Message { get; set; } = string.Empty;
        public bool Validate()
        {
            if (this.MasterGUID == Guid.Empty)
            {
                this.Message = "Master GUID is Empty";
                return false;
            }
            return true;
        }
    }



}
