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
        public string Teaser { get; set; } = ""; // Original Teaser (nur für gespeicherte Nachrichtenkonvertierung) 
    }

    // --- Struktur für die Erweiterbarkeit ---
    public record NewsSource(string ProviderName, string Url);
    public record ThemeOption(string Name, List<NewsSource> Sources);


    public static partial class Helper
    {
        public static List<RssItem> SortRoundRobinBySource(this IEnumerable<RssItem> items)
        {
            if (items is null)
                return [];

            var queues = items
                .OrderByDescending(item => item.PublishDate)
                .GroupBy(item => item.Source ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .Select(group => new Queue<RssItem>(group))
                .ToList();

            var result = new List<RssItem>();
            bool hasRemaining;

            do
            {
                hasRemaining = false;
                foreach (var queue in queues)
                {
                    if (queue.Count == 0)
                        continue;

                    result.Add(queue.Dequeue());
                    hasRemaining = true;
                }
            } while (hasRemaining);

            return result;
        }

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
    new ThemeOption("US & Global Markets", new()
    {
        new NewsSource("CNBC Business", "https://search.cnbc.com/rs/search/view.xml?partnerId=2000&keywords=business"),
        new NewsSource("Yahoo Finance", "https://finance.yahoo.com/news/rssindex"),
        new NewsSource("MarketWatch", "http://feeds.marketwatch.com/marketwatch/topstories/"),
        new NewsSource("The Verge (Tech)", "https://www.theverge.com/rss/index.xml"),
        new NewsSource("MarketWatch Top", "https://feeds.content.dowjones.io/public/rss/mw_topstories"),
        new NewsSource("Reuters Business", "https://www.investing.com/rss/news_25.rss"),
        new NewsSource("Wall Street Journal", "https://feeds.a.dj.com/rss/WSJcomUSBusiness.xml"),
        // +5 weitere (ohne bereits im Gesamtbestand genutzte URLs)
        new NewsSource("Financial Times", "https://www.ft.com/rss/home"),
        new NewsSource("Bloomberg Markets", "https://feeds.bloomberg.com/markets/news.rss"),
        new NewsSource("Seeking Alpha", "https://seekingalpha.com/feed.xml"),
        new NewsSource("Barron's", "https://www.barrons.com/xml/rss/3_7510.xml"),
        new NewsSource("Fortune", "https://fortune.com/feed/"),
    }),

    new ThemeOption("Aktien", new()
    {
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
        // +5 weitere
        new NewsSource("Börse Frankfurt Xetra", "https://www.boerse-frankfurt.de/rss/news.xml"),
        new NewsSource("Onvista", "https://www.onvista.de/news/rss"),
        new NewsSource("ARIVA.DE", "https://www.ariva.de/news/rss"),
        new NewsSource("Investing.com DE", "https://de.investing.com/rss/news_25.rss"),
        new NewsSource("Aktiencheck", "https://www.aktiencheck.de/rss/news.xml"),
    }),

    new ThemeOption("Growth & Tech Trends", new()
    {
        new NewsSource("Heise", "https://www.heise.de/rss/heise-atom.xml"),
        new NewsSource("MIT Technology Review", "https://www.technologyreview.com/feed/"),
        new NewsSource("Sifted", "https://sifted.eu/feed"),
        new NewsSource("Wired", "https://www.wired.com/feed/rss"),
        new NewsSource("Gründerszene", "https://www.businessinsider.de/gruenderszene/feed/"),
        new NewsSource("EU-Startups", "https://www.eu-startups.com/feed/"),
        new NewsSource("Golem", "https://www.golem.de/rss.php?feed=RSS2.0"),
        new NewsSource("Product Hunt", "https://www.producthunt.com/feed"),
        new NewsSource("Handelsblatt", "https://www.handelsblatt.com/contentexport/feed/wirtschaft"),
        new NewsSource("Basic Thinking", "https://www.basicthinking.de/blog/feed/"),
        new NewsSource("TechCrunch", "https://techcrunch.com/feed/"),
        new NewsSource("VentureBeat", "https://venturebeat.com/feed/"),
    }),

    new ThemeOption("Technologie", new()
    {
        new NewsSource("Tagesschau", "https://www.tagesschau.de/wirtschaft/technologie/index~rss2.xml"),
        new NewsSource("Engadget", "https://www.engadget.com/rss.xml"),
        new NewsSource("Netzpolitik.org", "https://netzpolitik.org/feed/"),
        new NewsSource("n-tv", "https://www.n-tv.de/technik/rss"),
        new NewsSource("Welt", "https://www.welt.de/feeds/section/webwelt.rss"),
        new NewsSource("Euronews", "https://de.euronews.com/rss?format=mrss&level=theme&name=sci-tech"),
        new NewsSource("Golem", "https://www.golem.de/rss.php?feed=RSS2.0"),
        new NewsSource("heise", "https://www.heise.de/rss/heise-atom.xml"),
        new NewsSource("the Verge", "https://www.theverge.com/rss/index.xml"),
        new NewsSource("Chip", "https://www.chip.de/rss/rss_downloads.xml"),
        new NewsSource("ComputerBase", "https://www.computerbase.de/rss/news.xml"),
        new NewsSource("T3n", "https://t3n.de/rss.xml"),
        new NewsSource("Ars Technica", "https://feeds.arstechnica.com/arstechnica/index"),
        new NewsSource("ZDNet", "https://www.zdnet.com/news/rss.xml"),
        new NewsSource("Caschys Blog", "https://stadt-bremerhaven.de/feed/"),
    }),

    new ThemeOption("Wirtschaft & Finanzen", new()
    {
        new NewsSource("Tagesschau", "https://www.tagesschau.de/wirtschaft/index~rss2.xml"),
        new NewsSource("ifo Institut", "https://www.ifo.de/rss/pressemitteilungen.xml"),
        new NewsSource("Deutsche Bundesbank", "https://www.bundesbank.de/action/de/737046/bbk-rss"),
        new NewsSource("EZB Pressemitteilungen", "https://www.ecb.europa.eu/rss/press.html"),
        new NewsSource("Handelsblatt", "https://www.handelsblatt.com/contentexport/feed/wirtschaft"),
        new NewsSource("Manager Magazin", "https://www.manager-magazin.de/finanzen/index.rss"),
        new NewsSource("Yahoo Finance", "https://finance.yahoo.com/news/rssindex"),
        new NewsSource("Market Watch", "http://feeds.marketwatch.com/marketwatch/topstories/"),
        new NewsSource("n-tv", "https://www.n-tv.de/wirtschaft/rss"),
        new NewsSource("Welt", "https://www.welt.de/feeds/section/wirtschaft.rss"),
        new NewsSource("ZDF", "https://www.zdf.de/rss/zdf/nachrichten"),
        new NewsSource("Euronews", "https://de.euronews.com/rss?format=mrss&level=theme&name=business"),
        new NewsSource("CNBC", "https://search.cnbc.com/rs/search/view.xml?partnerId=2000&keywords=business"),
        new NewsSource("FAZ", "https://www.faz.net/rss/aktuell/finanzen/"),
        new NewsSource("Börse Online", "https://www.boerse-online.de/rss/spartoem"),
        new NewsSource("WirtschaftsWoche", "https://www.wiwo.de/contentexport/feed/rss/schlagzeilen"),
        new NewsSource("IMF News", "https://www.imf.org/en/News/rss"),
    }),

    new ThemeOption("Politik", new()
    {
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
        new NewsSource("Deutschlandfunk", "https://www.deutschlandfunk.de/nachrichten-100.rss"),
        new NewsSource("Politico Europe", "https://www.politico.eu/feed/"),
        new NewsSource("Tagesspiegel", "https://www.tagesspiegel.de/contentexport/feed/politik"),
        new NewsSource("Bundestag Aktuelles", "https://www.bundestag.de/static/appdata/includes/rss/aktuelle-meldungen.rss"),
        new NewsSource("BBC World", "https://feeds.bbci.co.uk/news/world/rss.xml"),
    }),

    new ThemeOption("Panorama & Vermischtes", new()
    {
        new NewsSource("Tagesschau", "https://www.tagesschau.de/inland/gesellschaft/index~rss2.xml"),
        new NewsSource("n-tv", "https://www.n-tv.de/panorama/rss"),
        new NewsSource("Welt", "https://www.welt.de/feeds/section/vermischtes.rss"),
        new NewsSource("ZDF", "https://www.zdf.de/rss/zdf/gesellschaft-mensch"),
        new NewsSource("Der Spiegel", "https://www.spiegel.de/panorama/index.rss"),
        new NewsSource("FAZ", "https://www.faz.net/rss/aktuell/gesellschaft/"),
        new NewsSource("Süddeutsche Zeitung", "https://rss.sueddeutsche.de/rss/Panorama"),
        new NewsSource("Stern", "https://www.stern.de/feed/standard/panorama/"),
        new NewsSource("Focus Online", "https://rss.focus.de/panorama/"),
        new NewsSource("BR24", "https://www.br.de/nachrichten/bayern/feed.xml"),
        new NewsSource("RND Panorama", "https://www.rnd.de/arc/outboundfeeds/rss/category/panorama/"),
        new NewsSource("NPR News", "https://feeds.npr.org/1001/rss.xml"),
    }),
};
    }
}
