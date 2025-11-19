using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HtmlAgilityPack;

namespace WPFBrowser
{
    public class SearchEngine
    {
        private Dictionary<string, WebPage> indexedPages = new();
        private HashSet<string> crawledUrls = new();
        private readonly HttpClient httpClient = new();
        private readonly string indexFilePath;

        public SearchEngine()
        {
            httpClient.DefaultRequestHeaders.Add("User-Agent", "CustomSearchBot/1.0");
            httpClient.Timeout = TimeSpan.FromSeconds(10);

            try
            {
                string appDataPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "WPFBrowser"
                );

                // Force create directory
                if (!Directory.Exists(appDataPath))
                {
                    Directory.CreateDirectory(appDataPath);
                    Console.WriteLine($"Created directory: {appDataPath}");
                }

                indexFilePath = Path.Combine(appDataPath, "searchindex.json");
                Console.WriteLine($"Index file path: {indexFilePath}");

                LoadIndex();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SearchEngine constructor: {ex.Message}");
                System.Windows.MessageBox.Show($"Error initializing search engine: {ex.Message}", "Error");

                // Fallback to temp directory
                indexFilePath = Path.Combine(Path.GetTempPath(), "wpfbrowser_searchindex.json");
                Console.WriteLine($"Using fallback path: {indexFilePath}");
            }
        }

        // Crawl and index a website
        public async Task CrawlAndIndexAsync(string startUrl, int maxPages = 50)
        {
            var urlsToCrawl = new Queue<string>();
            urlsToCrawl.Enqueue(startUrl);

            int pagesCrawled = 0;

            while (urlsToCrawl.Count > 0 && pagesCrawled < maxPages)
            {
                string url = urlsToCrawl.Dequeue();

                if (crawledUrls.Contains(url))
                    continue;

                try
                {
                    var webPage = await FetchAndIndexPageAsync(url);

                    if (webPage != null)
                    {
                        indexedPages[url] = webPage;
                        crawledUrls.Add(url);
                        pagesCrawled++;

                        // Extract and queue new URLs from this page
                        foreach (var link in webPage.Links.Take(10))
                        {
                            if (!crawledUrls.Contains(link) && IsValidUrl(link))
                            {
                                urlsToCrawl.Enqueue(link);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error crawling {url}: {ex.Message}");
                }
            }
        }

        // Fetch and parse a webpage
        private async Task<WebPage?> FetchAndIndexPageAsync(string url)
        {
            try
            {
                var response = await httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                var html = await response.Content.ReadAsStringAsync();
                var htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(html);

                // Extract title
                var titleNode = htmlDoc.DocumentNode.SelectSingleNode("//title");
                string title = titleNode?.InnerText?.Trim() ?? "No Title";

                // Extract text content
                var bodyNode = htmlDoc.DocumentNode.SelectSingleNode("//body");
                string textContent = ExtractText(bodyNode);

                // Extract meta description
                var metaDesc = htmlDoc.DocumentNode.SelectSingleNode("//meta[@name='description']");
                string description = metaDesc?.GetAttributeValue("content", "") ??
                                   GetFirstSentences(textContent, 2);

                // Extract links
                var links = new List<string>();
                var linkNodes = htmlDoc.DocumentNode.SelectNodes("//a[@href]");

                if (linkNodes != null)
                {
                    foreach (var linkNode in linkNodes)
                    {
                        string href = linkNode.GetAttributeValue("href", "");
                        string absoluteUrl = MakeAbsoluteUrl(url, href);

                        if (!string.IsNullOrEmpty(absoluteUrl))
                            links.Add(absoluteUrl);
                    }
                }

                return new WebPage
                {
                    Url = url,
                    Title = title,
                    Description = description,
                    Content = textContent,
                    Links = links,
                    IndexedDate = DateTime.Now
                };
            }
            catch
            {
                return null;
            }
        }

        // Search indexed pages
        public List<SearchResult> Search(string query, int maxResults = 10)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<SearchResult>();

            var queryTerms = query.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var results = new List<SearchResult>();

            foreach (var page in indexedPages.Values)
            {
                double score = CalculateRelevanceScore(page, queryTerms);

                if (score > 0)
                {
                    results.Add(new SearchResult
                    {
                        Url = page.Url,
                        Title = page.Title,
                        Description = page.Description,
                        Score = score
                    });
                }
            }

            return results.OrderByDescending(r => r.Score).Take(maxResults).ToList();
        }

        // Calculate relevance score
        private double CalculateRelevanceScore(WebPage page, string[] queryTerms)
        {
            double score = 0;
            string titleLower = page.Title.ToLower();
            string contentLower = page.Content.ToLower();
            string descLower = page.Description.ToLower();

            foreach (var term in queryTerms)
            {
                // Title matches are worth more
                if (titleLower.Contains(term))
                    score += 10;

                // Description matches
                if (descLower.Contains(term))
                    score += 5;

                // Content matches
                int contentMatches = Regex.Matches(contentLower, Regex.Escape(term)).Count;
                score += contentMatches * 0.5;
            }

            return score;
        }

        // Helper methods
        private string ExtractText(HtmlNode? node)
        {
            if (node == null)
                return "";

            // Remove script and style elements
            var scripts = node.SelectNodes("//script|//style");
            if (scripts != null)
            {
                foreach (var script in scripts)
                    script.Remove();
            }

            string text = node.InnerText;
            text = Regex.Replace(text, @"\s+", " ");
            return text.Trim();
        }

        private string GetFirstSentences(string text, int count)
        {
            var sentences = Regex.Split(text, @"(?<=[.!?])\s+");
            return string.Join(" ", sentences.Take(count));
        }

        private string MakeAbsoluteUrl(string baseUrl, string relativeUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(relativeUrl))
                    return "";

                if (relativeUrl.StartsWith("http://") || relativeUrl.StartsWith("https://"))
                    return relativeUrl;

                var baseUri = new Uri(baseUrl);
                var absoluteUri = new Uri(baseUri, relativeUrl);
                return absoluteUri.ToString();
            }
            catch
            {
                return "";
            }
        }

        private bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        public int GetIndexedPageCount() => indexedPages.Count;

        public void ForceSave()
        {
            System.Windows.MessageBox.Show($"ForceSave called! Pages: {indexedPages.Count}", "Debug");
            SaveIndex();
        }

        public void ClearIndex()
        {
            indexedPages.Clear();
            crawledUrls.Clear();
            SaveIndex();
        }

        private void SaveIndex()
        {
            System.Windows.MessageBox.Show("SaveIndex method called!", "Debug 1");

            try
            {
                System.Windows.MessageBox.Show($"Pages: {indexedPages.Count}, Path: {indexFilePath}", "Debug 2");

                Console.WriteLine($"=== SAVING INDEX ===");
                Console.WriteLine($"Path: {indexFilePath}");
                Console.WriteLine($"Pages to save: {indexedPages.Count}");
                Console.WriteLine($"URLs to save: {crawledUrls.Count}");

                var indexData = new IndexData
                {
                    Pages = indexedPages.Values.ToList(),
                    Urls = crawledUrls.ToList()
                };

                System.Windows.MessageBox.Show("IndexData created", "Debug 3");

                string json = JsonSerializer.Serialize(indexData, new JsonSerializerOptions { WriteIndented = true });

                System.Windows.MessageBox.Show($"JSON created, length: {json.Length}", "Debug 4");

                // Ensure directory exists
                string? directory = Path.GetDirectoryName(indexFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                    Console.WriteLine($"Created directory: {directory}");
                }

                System.Windows.MessageBox.Show("About to write file...", "Debug 5");

                File.WriteAllText(indexFilePath, json);

                System.Windows.MessageBox.Show("File written!", "Debug 6");

                Console.WriteLine($"✓ Index saved successfully!");
                Console.WriteLine($"✓ File size: {new FileInfo(indexFilePath).Length} bytes");

                // Show success message
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    System.Windows.MessageBox.Show(
                        $"Index saved successfully!\n\nLocation: {indexFilePath}\nPages: {indexedPages.Count}",
                        "Save Success",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Information);
                });
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"EXCEPTION: {ex.Message}\n\n{ex.StackTrace}", "ERROR!");
                Console.WriteLine($"✗ Error saving index: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private void LoadIndex()
        {
            try
            {
                Console.WriteLine($"=== LOADING INDEX ===");
                Console.WriteLine($"Path: {indexFilePath}");
                Console.WriteLine($"File exists: {File.Exists(indexFilePath)}");

                if (File.Exists(indexFilePath))
                {
                    string json = File.ReadAllText(indexFilePath);
                    Console.WriteLine($"File size: {json.Length} bytes");

                    var indexData = JsonSerializer.Deserialize<IndexData>(json);

                    if (indexData != null && indexData.Pages != null)
                    {
                        indexedPages = indexData.Pages.ToDictionary(p => p.Url, p => p);
                        crawledUrls = new HashSet<string>(indexData.Urls ?? new List<string>());
                        Console.WriteLine($"✓ Index loaded successfully!");
                        Console.WriteLine($"✓ Pages loaded: {indexedPages.Count}");
                        Console.WriteLine($"✓ URLs loaded: {crawledUrls.Count}");
                    }
                    else
                    {
                        Console.WriteLine("⚠ Index data is null or empty");
                    }
                }
                else
                {
                    Console.WriteLine($"ℹ No index file found (this is normal on first run)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error loading index: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                indexedPages = new Dictionary<string, WebPage>();
                crawledUrls = new HashSet<string>();
            }
        }
    }

    public class IndexData
    {
        public List<WebPage> Pages { get; set; } = new();
        public List<string> Urls { get; set; } = new();
    }

    public class WebPage
    {
        public string Url { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Content { get; set; } = "";
        public List<string> Links { get; set; } = new();
        public DateTime IndexedDate { get; set; }
    }

    public class SearchResult
    {
        public string Url { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public double Score { get; set; }
    }
}