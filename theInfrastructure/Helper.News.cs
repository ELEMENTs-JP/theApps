using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace theInfrastructure
{
    public class RssItem
    {
        public string Title { get; set; } = "";
        public string Link { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime PublishDate { get; set; }
        public string Source { get; set; } = "";
        public string ImageUrl { get; set; } = ""; // Neues Feld für das Vorschaubild
        public string Theme { get; set; } = "";
    }

    // --- Struktur für die Erweiterbarkeit ---
    public record NewsSource(string ProviderName, string Url);
    public record ThemeOption(string Name, List<NewsSource> Sources);


    public static partial class Helper
    {
        public static async Task<List<RssItem>> FetchRssFeedAsync(
                    string url, string provider, string theme, HttpClient httpClient)
        {
            var result = new List<RssItem>();
            var seenLinks = new HashSet<string>(StringComparer.Ordinal);

            try
            {
                var xmlString = await httpClient.GetStringAsync(url);
                var doc = XDocument.Parse(xmlString);

                var items = doc.Descendants()
                    .Where(x => x.Name.LocalName == "item" || x.Name.LocalName == "entry")
                    .Select(x => new RssItem
                    {
                        Theme = theme, 
                        Title = x.Elements().FirstOrDefault(e => e.Name.LocalName == "title")?.Value ?? "",
                        Link = x.Elements().FirstOrDefault(e => e.Name.LocalName == "link")?.Value
                               ?? x.Elements().FirstOrDefault(e => e.Name.LocalName == "link")?.Attribute("href")?.Value ?? "",
                        Description = x.Elements().FirstOrDefault(e => e.Name.LocalName == "description" || e.Name.LocalName == "summary")?.Value ?? "",
                        PublishDate = ParseDate(x.Elements().FirstOrDefault(e => e.Name.LocalName == "pubDate"
                                                                              || e.Name.LocalName == "published"
                                                                              || e.Name.LocalName == "updated")?.Value),
                        Source = provider,
                        ImageUrl = x.Elements().FirstOrDefault(e => e.Name.LocalName == "enclosure" && e.Attribute("type")?.Value.StartsWith("image/") == true)?.Attribute("url")?.Value
                                   ?? x.Elements().FirstOrDefault(e => e.Name.LocalName == "content" && e.Attribute("url")?.Value != null)?.Attribute("url")?.Value
                                   ?? x.Elements().FirstOrDefault(e => e.Name.LocalName == "thumbnail")?.Attribute("url")?.Value ?? ""
                    });

                foreach (var item in items)
                {
                    if (!string.IsNullOrEmpty(item.Link) && seenLinks.Add(item.Link))
                    {
                        result.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler bei {provider}: {ex.Message}");
            }

            return result;
        }



        public static DateTime ParseDate(string? dateStr)
        {
            if (DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                return dt;
            return DateTime.Now;
        }
        public static List<ThemeOption> Themes = new()
    {
      

        new ThemeOption("US & Global Markets", new() {
            new NewsSource("CNBC Business", "https://search.cnbc.com/rs/search/view.xml?partnerId=2000&keywords=business"),
            new NewsSource("Yahoo Finance", "https://finance.yahoo.com/news/rssindex"),
            new NewsSource("MarketWatch", "http://feeds.marketwatch.com/marketwatch/topstories/"),
            new NewsSource("The Verge (Tech)", "https://www.theverge.com/rss/index.xml"),
            new NewsSource("MarketWatch Top", "https://feeds.content.dowjones.io/public/rss/mw_topstories"),
            new NewsSource("Reuters Business", "https://www.investing.com/rss/news_25.rss"),
            new NewsSource("Wall Street Journal", "https://feeds.a.dj.com/rss/WSJcomUSBusiness.xml"),
        }),

           new ThemeOption("Aktien", new() {
            new NewsSource("Analysen", "https://www.finanzen.net/rss/analysen"),
            new NewsSource("Der Aktionär", "https://www.deraktionaer.de/aktionaer-news.rss"),
            new NewsSource("Finanzen.net", "https://www.finanzen.net/rss/news"),
            new NewsSource("Finanznachrichten", "https://www.finanznachrichten.de/rss-aktien-nachrichten/"),
            new NewsSource("Wallstreet Online", "https://www.wallstreet-online.de/rss/nachrichten-alle.xml"),
            new NewsSource("Deutsche Börse", "https://api.boerse-frankfurt.de/v1/feeds/news.rss"),
            new NewsSource("Handelsblatt", "https://www.handelsblatt.com/contentexport/feed/finanzen"),
            new NewsSource("Manager Magazin", "https://www.manager-magazin.de/news/index.rss"),
            new NewsSource("Capital.de", "https://www.capital.de/rss"),
            new NewsSource("Welt", "https://www.welt.de/feeds/section/wirtschaft.rss"),
        }),


               new ThemeOption("Growth & Tech Trends", new() {
            new NewsSource("Heise", "https://www.heise.de/rss/heise-atom.xml"),
            new NewsSource("Golem", "https://www.golem.de/rss.php?feed=RSS2.0"),
            new NewsSource("Product Hunt", "https://www.producthunt.com/feed"), // International, aber top für Growth!
            new NewsSource("Handelsblatt", "https://www.handelsblatt.com/contentexport/feed/wirtschaft"),
            new NewsSource("Basic Thinking", "https://www.basicthinking.de/blog/feed/"),
            new NewsSource("TechCrunch", "https://techcrunch.com/feed/"),
            new NewsSource("VentureBeat", "https://venturebeat.com/feed/")
        }),

   new ThemeOption("Technologie", new() {
            new NewsSource("Tagesschau", "https://www.tagesschau.de/wirtschaft/technologie/index~rss2.xml"),
            new NewsSource("n-tv", "https://www.n-tv.de/technik/rss"),
            new NewsSource("Welt", "https://www.welt.de/feeds/section/webwelt.rss"),
            new NewsSource("Euronews", "https://de.euronews.com/rss?format=mrss&level=theme&name=sci-tech"),
            new NewsSource("Golem", "https://www.golem.de/rss.php?feed=RSS2.0"),
            new NewsSource("heise", "https://www.heise.de/rss/heise-atom.xml"),
            new NewsSource("the Verge", "https://www.theverge.com/rss/index.xml"),
            new NewsSource("Chip", "https://www.chip.de/rss/rss_downloads.xml"),
            new NewsSource("ComputerBase", "https://www.computerbase.de/rss/news.xml"),
            new NewsSource("T3n", "https://t3n.de/rss.xml"),
        }),

     new ThemeOption("Wirtschaft & Finanzen", new() {
            new NewsSource("Tagesschau", "https://www.tagesschau.de/wirtschaft/index~rss2.xml"),
            new NewsSource("n-tv", "https://www.n-tv.de/wirtschaft/rss"),
            new NewsSource("Welt", "https://www.welt.de/feeds/section/wirtschaft.rss"),
            new NewsSource("ZDF", "https://www.zdf.de/rss/zdf/nachrichten"),
            new NewsSource("Euronews", "https://de.euronews.com/rss?format=mrss&level=theme&name=business"),
            new NewsSource("Handelsblatt", "https://www.handelsblatt.com/contentexport/feed/wirtschaft"),
            new NewsSource("CNBC", "https://search.cnbc.com/rs/search/view.xml?partnerId=2000&keywords=business"),
            new NewsSource("Yahoo Finance", "https://finance.yahoo.com/news/rssindex"),
            new NewsSource("Market Watch", "http://feeds.marketwatch.com/marketwatch/topstories/"),
            new NewsSource("FAZ", "https://www.faz.net/rss/aktuell/finanzen/"),
            new NewsSource("Manager Magazin", "https://www.manager-magazin.de/finanzen/index.rss"),
            new NewsSource("Börse Online", "https://www.boerse-online.de/rss/spartoem"),
        }),

        new ThemeOption("Politik", new() {
            new NewsSource("Tagesschau", "https://www.tagesschau.de/inland/innenpolitik/index~rss2.xml"),
            new NewsSource("n-tv", "https://www.n-tv.de/politik/rss"),
            new NewsSource("Welt", "https://www.welt.de/feeds/section/politik.rss"),
            new NewsSource("ZDF", "https://www.zdf.de/rss/zdf/politik-gesellschaft"),
            new NewsSource("Phoenix", "https://www.phoenix.de/podcast/runde/video/rss.xml"),
            new NewsSource("Euronews", "https://de.euronews.com/rss?format=mrss&level=theme&name=news"),
            new NewsSource("Zeit", "https://newsfeed.zeit.de/index"),
            new NewsSource("FAZ", "https://www.faz.net/rss/aktuell/politik/"),
            new NewsSource("Süddeutsche Zeitung", "https://rss.sueddeutsche.de/rss/Topthemen"),
            new NewsSource("Der Spiegel", "https://www.spiegel.de/politik/index.rss"),
        }),
     
        new ThemeOption("Panorama & Vermischtes", new() {
            new NewsSource("Tagesschau", "https://www.tagesschau.de/inland/gesellschaft/index~rss2.xml"),
            new NewsSource("n-tv", "https://www.n-tv.de/panorama/rss"),
            new NewsSource("Welt", "https://www.welt.de/feeds/section/vermischtes.rss"),
            new NewsSource("ZDF", "https://www.zdf.de/rss/zdf/gesellschaft-mensch"),
            new NewsSource("Der Spiegel", "https://www.spiegel.de/panorama/index.rss"),
            new NewsSource("FAZ", "https://www.faz.net/rss/aktuell/gesellschaft/"),
            new NewsSource("Süddeutsche Zeitung", "https://rss.sueddeutsche.de/rss/Panorama"),
        }),
        
         
    };


    }
}
