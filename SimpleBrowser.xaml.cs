using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;

namespace WPFBrowser
{
    public partial class SimpleBrowser : Window
    {
        private readonly SearchEngine searchEngine = new();
        private readonly BookmarkManager bookmarkManager = new();
        private readonly HistoryManager historyManager = new();
        private readonly SessionManager sessionManager = new();
        private readonly ThemeManager themeManager = new();
        private readonly DownloadManager downloadManager = new();
        private string newTabPageHtml = "";

        public SimpleBrowser()
        {
            InitializeComponent();
            LoadNewTabPageHtml();
            ApplyTheme();
            Loaded += SimpleBrowser_Loaded;
            Closing += SimpleBrowser_Closing;
        }

        private void LoadNewTabPageHtml()
        {
            string htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "NewTabPage.html");

            if (File.Exists(htmlPath))
            {
                newTabPageHtml = File.ReadAllText(htmlPath);
            }
            else
            {
                newTabPageHtml = GetEmbeddedNewTabHtml();
            }
        }

        private string GetEmbeddedNewTabHtml()
        {
            return @"<!DOCTYPE html>
<html><head><meta charset='UTF-8'><style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,sans-serif;background:linear-gradient(135deg,#667eea 0%,#764ba2 100%);min-height:100vh;display:flex;align-items:center;justify-content:center;color:#fff;padding:20px}
.container{max-width:900px;width:100%;text-align:center}
.logo{font-size:72px;margin-bottom:15px;animation:pulse 2s infinite}
@keyframes pulse{0%,100%{transform:scale(1)}50%{transform:scale(1.05)}}
h1{font-size:48px;font-weight:700;margin-bottom:12px;text-shadow:2px 2px 8px rgba(0,0,0,0.3)}
.time{font-size:20px;opacity:0.85;margin-bottom:30px}
.search-box{background:rgba(255,255,255,0.98);border-radius:50px;padding:22px 35px;box-shadow:0 15px 50px rgba(0,0,0,0.35);display:flex;align-items:center;margin-bottom:40px;transition:0.3s}
.search-box:focus-within{box-shadow:0 20px 60px rgba(0,0,0,0.45);transform:translateY(-2px)}
input{flex:1;border:none;outline:none;font-size:18px;background:transparent;color:#333;margin-left:15px}
input::placeholder{color:#999}
.shortcuts{display:grid;grid-template-columns:repeat(auto-fit,minmax(120px,1fr));gap:20px;margin-bottom:40px}
.shortcut{background:rgba(255,255,255,0.18);backdrop-filter:blur(12px);border-radius:22px;padding:28px 20px;text-decoration:none;color:#fff;transition:0.35s;border:2px solid rgba(255,255,255,0.25);position:relative;overflow:hidden}
.shortcut:hover{background:rgba(255,255,255,0.28);transform:translateY(-8px);box-shadow:0 15px 40px rgba(0,0,0,0.35)}
.shortcut-icon{font-size:44px;margin-bottom:14px}
.shortcut-name{font-size:15px;font-weight:600}
.features{display:grid;grid-template-columns:repeat(auto-fit,minmax(250px,1fr));gap:22px;margin-bottom:30px}
.feature-card{background:rgba(255,255,255,0.15);backdrop-filter:blur(12px);border-radius:18px;padding:28px;border:1px solid rgba(255,255,255,0.25);cursor:pointer;transition:0.35s}
.feature-card:hover{background:rgba(255,255,255,0.25);transform:translateY(-5px);box-shadow:0 12px 35px rgba(0,0,0,0.3)}
.feature-icon{font-size:36px;margin-bottom:12px}
.feature-title{font-size:20px;font-weight:600;margin-bottom:10px}
.feature-desc{font-size:14px;opacity:0.92;line-height:1.6}
.footer{text-align:center;margin-top:25px;opacity:0.85;font-size:14px}
</style></head><body>
<div class='container'>
<div class='logo'>🌐</div>
<div id='greeting'>Good Day</div>
<h1>Welcome to MyBrowser</h1>
<div class='time' id='time'></div>
<div class='search-box'><span style='font-size:26px'>🔍</span><input id='searchInput' placeholder='Search or enter URL...' autofocus/></div>
<div class='shortcuts'>
<a href='https://youtube.com' class='shortcut'><div class='shortcut-icon'>📺</div><div class='shortcut-name'>YouTube</div></a>
<a href='https://github.com' class='shortcut'><div class='shortcut-icon'>💻</div><div class='shortcut-name'>GitHub</div></a>
<a href='https://stackoverflow.com' class='shortcut'><div class='shortcut-icon'>📚</div><div class='shortcut-name'>StackOverflow</div></a>
<a href='https://gmail.com' class='shortcut'><div class='shortcut-icon'>📧</div><div class='shortcut-name'>Gmail</div></a>
<a href='https://reddit.com' class='shortcut'><div class='shortcut-icon'>🤖</div><div class='shortcut-name'>Reddit</div></a>
<a href='https://twitter.com' class='shortcut'><div class='shortcut-icon'>🐦</div><div class='shortcut-name'>Twitter</div></a>
</div>
<div class='features'>
<div class='feature-card' onclick='openThemes()'><div class='feature-icon'>🎨</div><div class='feature-title'>Themes</div><div class='feature-desc'>Customize with beautiful themes</div></div>
<div class='feature-card' onclick='openExtensions()'><div class='feature-icon'>🧩</div><div class='feature-title'>Extensions</div><div class='feature-desc'>Add Chrome extensions</div></div>
<div class='feature-card' onclick='openSearchSettings()'><div class='feature-icon'>🔍</div><div class='feature-title'>Search Engine</div><div class='feature-desc'>Manage custom search</div></div>
</div>
<div class='footer'>Powered by MySearch Engine 🚀</div>
</div>
<script>
function updateTime(){const now=new Date();const hour=now.getHours();let greeting='Good Evening';if(hour<12)greeting='Good Morning';else if(hour<18)greeting='Good Afternoon';document.getElementById('greeting').textContent=greeting;document.getElementById('time').textContent=now.toLocaleString('en-US',{weekday:'long',month:'long',day:'numeric',hour:'2-digit',minute:'2-digit'})}
updateTime();setInterval(updateTime,1000);
document.getElementById('searchInput').onkeypress=e=>{if(e.key==='Enter'&&e.target.value.trim())window.location.href=e.target.value.trim()};
function openThemes(){try{window.chrome.webview.postMessage({action:'openThemes'})}catch(e){}}
function openExtensions(){try{window.chrome.webview.postMessage({action:'openExtensions'})}catch(e){}}
function openSearchSettings(){try{window.chrome.webview.postMessage({action:'openSearchSettings'})}catch(e){}}
</script></body></html>";
        }

        private void ApplyTheme()
        {
            var theme = themeManager.GetCurrentTheme();
            this.Background = new SolidColorBrush(themeManager.GetBackgroundColor());
            statusText.Foreground = new SolidColorBrush(themeManager.GetTextColor());
        }

        private async void SimpleBrowser_Loaded(object sender, RoutedEventArgs e)
        {
            var savedTabs = sessionManager.LoadSession();

            if (savedTabs.Count > 0)
            {
                foreach (var tabSession in savedTabs)
                {
                    await CreateNewTab(tabSession.Url);
                }
                statusText.Text = $"Restored {savedTabs.Count} tab(s) - {searchEngine.GetIndexedPageCount()} pages indexed";
            }
            else
            {
                await CreateNewTab();
                statusText.Text = $"Ready - {searchEngine.GetIndexedPageCount()} pages indexed";
            }
        }

        private void SimpleBrowser_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            var currentTabs = new List<TabSession>();
            foreach (TabItem tab in tabControl.Items)
            {
                if (tab.Content is WebView2 webView && webView.Source != null)
                {
                    currentTabs.Add(new TabSession
                    {
                        Url = webView.Source.ToString(),
                        Title = tab.Header?.ToString() ?? "New Tab"
                    });
                }
            }
            sessionManager.SaveSession(currentTabs);
        }

        private async System.Threading.Tasks.Task<TabItem> CreateNewTab(string url = "")
        {
            var webView = new WebView2();
            var tabItem = new TabItem
            {
                Header = "New Tab",
                Content = webView
            };

            tabControl.Items.Add(tabItem);
            tabControl.SelectedItem = tabItem;

            await webView.EnsureCoreWebView2Async(null);

            webView.CoreWebView2.WebMessageReceived += (s, e) =>
            {
                Dispatcher.Invoke(() =>
                {
                    try
                    {
                        var json = System.Text.Json.JsonDocument.Parse(e.WebMessageAsJson);
                        if (json.RootElement.TryGetProperty("action", out var action))
                        {
                            switch (action.GetString())
                            {
                                case "openThemes":
                                    ShowThemeSelector();
                                    break;
                                case "openExtensions":
                                    ShowExtensionManager();
                                    break;
                                case "openSearchSettings":
                                    Settings_Click(this, new RoutedEventArgs());
                                    break;
                            }
                        }
                    }
                    catch { }
                });
            };

            webView.CoreWebView2.DownloadStarting += (s, e) =>
            {
                Dispatcher.Invoke(() =>
                {
                    var result = MessageBox.Show(
                        $"Download:\n\n{Path.GetFileName(e.DownloadOperation.ResultFilePath)}\n\nContinue?",
                        "Download",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.No)
                    {
                        e.Cancel = true;
                    }
                    else
                    {
                        statusText.Text = "Downloading...";
                        e.DownloadOperation.StateChanged += (ds, de) =>
                        {
                            Dispatcher.Invoke(() =>
                            {
                                if (e.DownloadOperation.State == CoreWebView2DownloadState.Completed)
                                {
                                    statusText.Text = "Download completed!";

                                    // Add to download manager
                                    string fileName = Path.GetFileName(e.DownloadOperation.ResultFilePath);
                                    string filePath = e.DownloadOperation.ResultFilePath;
                                    string url = e.DownloadOperation.Uri;
                                    long fileSize = new FileInfo(filePath).Length;

                                    downloadManager.AddDownload(fileName, filePath, url, fileSize);

                                    MessageBox.Show($"✅ Download completed!\n\n{filePath}",
                                        "Download", MessageBoxButton.OK, MessageBoxImage.Information);
                                }
                            });
                        };
                    }
                });
            };

            webView.CoreWebView2.NavigationCompleted += (s, e) =>
            {
                Dispatcher.Invoke(() =>
                {
                    if (tabControl.SelectedItem == tabItem)
                    {
                        string currentUrl = webView.Source?.ToString() ?? "";
                        string currentTitle = webView.CoreWebView2.DocumentTitle;

                        urlBox.Text = currentUrl;
                        tabItem.Header = string.IsNullOrWhiteSpace(currentTitle) ? "New Tab" : currentTitle;
                        statusText.Text = e.IsSuccess ? "Done" : "Failed";
                        backBtn.IsEnabled = webView.CanGoBack;
                        forwardBtn.IsEnabled = webView.CanGoForward;

                        if (e.IsSuccess && !string.IsNullOrWhiteSpace(currentUrl) && !currentUrl.StartsWith("data:"))
                        {
                            historyManager.AddToHistory(currentTitle, currentUrl);
                        }
                    }
                });
            };

            if (string.IsNullOrWhiteSpace(url))
            {
                webView.NavigateToString(newTabPageHtml);
            }
            else
            {
                webView.CoreWebView2.Navigate(url);
            }

            return tabItem;
        }

        private WebView2? GetCurrentWebView()
        {
            if (tabControl.SelectedItem is TabItem tab)
                return tab.Content as WebView2;
            return null;
        }

        private async void NewTab_Click(object sender, RoutedEventArgs e)
        {
            await CreateNewTab();
        }

        private void CloseTab_Click(object sender, RoutedEventArgs e)
        {
            if (tabControl.Items.Count > 1 && tabControl.SelectedItem is TabItem tab)
            {
                if (tab.Content is WebView2 wv)
                    wv.Dispose();
                tabControl.Items.Remove(tab);
            }
            else if (tabControl.Items.Count == 1)
            {
                Close();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            GetCurrentWebView()?.GoBack();
        }

        private void Forward_Click(object sender, RoutedEventArgs e)
        {
            GetCurrentWebView()?.GoForward();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            GetCurrentWebView()?.Reload();
        }

        private void Go_Click(object sender, RoutedEventArgs e)
        {
            Navigate(urlBox.Text);
        }

        private void UrlBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                Navigate(urlBox.Text);
        }

        private void Navigate(string url)
        {
            var webView = GetCurrentWebView();
            if (webView == null || string.IsNullOrWhiteSpace(url)) return;

            if (url.StartsWith("http://") || url.StartsWith("https://"))
            {
                webView.CoreWebView2.Navigate(url);
            }
            else if (url.Contains(".") && !url.Contains(" "))
            {
                webView.CoreWebView2.Navigate("https://" + url);
            }
            else
            {
                if (searchEngine.GetIndexedPageCount() > 0)
                {
                    var results = searchEngine.Search(url);
                    var resultsWindow = new SearchResultsWindow(url, results);
                    if (resultsWindow.ShowDialog() == true && !string.IsNullOrEmpty(resultsWindow.SelectedUrl))
                    {
                        webView.CoreWebView2.Navigate(resultsWindow.SelectedUrl);
                    }
                }
                else
                {
                    var result = MessageBox.Show(
                        "Your custom search engine has no indexed pages yet.\n\n" +
                        "Click OK to index some websites, or Cancel to use Google instead.",
                        "Custom Search Engine",
                        MessageBoxButton.OKCancel,
                        MessageBoxImage.Information);

                    if (result == MessageBoxResult.OK)
                    {
                        Settings_Click(this, new RoutedEventArgs());
                    }
                    else
                    {
                        webView.CoreWebView2.Navigate("https://www.google.com/search?q=" + Uri.EscapeDataString(url));
                    }
                }
            }
        }

        private void Bookmark_Click(object sender, RoutedEventArgs e)
        {
            var webView = GetCurrentWebView();
            if (webView == null) return;

            string url = webView.Source?.ToString() ?? "";
            string title = webView.CoreWebView2.DocumentTitle;

            if (bookmarkManager.IsBookmarked(url))
            {
                bookmarkManager.RemoveBookmark(url);
                MessageBox.Show("⭐ Bookmark removed!", "Bookmarks", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                bookmarkManager.AddBookmark(title, url);
                MessageBox.Show("⭐ Bookmark added!", "Bookmarks", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void History_Click(object sender, RoutedEventArgs e)
        {
            var history = historyManager.GetHistory(100);

            var dialog = new Window
            {
                Title = "🕒 Browse History",
                Width = 700,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush(Color.FromRgb(245, 245, 245))
            };

            var mainPanel = new StackPanel { Margin = new Thickness(20) };

            var headerPanel = new Grid { Margin = new Thickness(0, 0, 0, 20) };
            headerPanel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headerPanel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            headerPanel.Children.Add(new TextBlock
            {
                Text = "🕒 Your History",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(74, 144, 226)),
                VerticalAlignment = VerticalAlignment.Center
            });

            var clearHistoryBtn = new Button
            {
                Content = "🗑️ Clear All",
                Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(15, 8, 15, 8),
                Cursor = Cursors.Hand,
                FontWeight = FontWeights.SemiBold
            };
            clearHistoryBtn.Click += (s, args) =>
            {
                var result = MessageBox.Show("Clear all history?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    historyManager.ClearHistory();
                    dialog.Close();
                    MessageBox.Show("✅ History cleared!", "Success");
                }
            };
            Grid.SetColumn(clearHistoryBtn, 1);
            headerPanel.Children.Add(clearHistoryBtn);

            mainPanel.Children.Add(headerPanel);

            if (history.Count == 0)
            {
                mainPanel.Children.Add(new TextBlock
                {
                    Text = "No history yet. Start browsing!",
                    FontSize = 14,
                    Foreground = Brushes.Gray,
                    TextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 50, 0, 0)
                });
            }
            else
            {
                var scrollViewer = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 350 };
                var listPanel = new StackPanel();

                foreach (var item in history)
                {
                    var itemBorder = new Border
                    {
                        Background = Brushes.White,
                        CornerRadius = new CornerRadius(10),
                        Padding = new Thickness(15),
                        Margin = new Thickness(0, 0, 0, 10),
                        Cursor = Cursors.Hand
                    };

                    var grid = new Grid();
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                    var contentPanel = new StackPanel();
                    contentPanel.Children.Add(new TextBlock
                    {
                        Text = item.Title,
                        FontWeight = FontWeights.Bold,
                        FontSize = 14
                    });
                    contentPanel.Children.Add(new TextBlock
                    {
                        Text = item.Url,
                        Foreground = Brushes.Gray,
                        FontSize = 11,
                        Margin = new Thickness(0, 3, 0, 0),
                        TextTrimming = TextTrimming.CharacterEllipsis
                    });
                    contentPanel.Children.Add(new TextBlock
                    {
                        Text = item.VisitDate.ToString("MMM dd, yyyy - HH:mm"),
                        Foreground = Brushes.LightGray,
                        FontSize = 10,
                        Margin = new Thickness(0, 3, 0, 0)
                    });

                    grid.Children.Add(contentPanel);
                    itemBorder.Child = grid;
                    itemBorder.MouseLeftButtonDown += (s, args) =>
                    {
                        Navigate(item.Url);
                        dialog.Close();
                    };

                    listPanel.Children.Add(itemBorder);
                }

                scrollViewer.Content = listPanel;
                mainPanel.Children.Add(scrollViewer);
            }

            dialog.Content = mainPanel;
            dialog.ShowDialog();
        }

        private void Downloads_Click(object sender, RoutedEventArgs e)
        {
            var downloads = downloadManager.GetDownloads(100);

            var dialog = new Window
            {
                Title = "📥 Downloads",
                Width = 800,
                Height = 550,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush(Color.FromRgb(245, 245, 245))
            };

            var mainPanel = new StackPanel { Margin = new Thickness(20) };

            var headerPanel = new Grid { Margin = new Thickness(0, 0, 0, 20) };
            headerPanel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headerPanel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            headerPanel.Children.Add(new TextBlock
            {
                Text = "📥 Your Downloads",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(74, 144, 226)),
                VerticalAlignment = VerticalAlignment.Center
            });

            var clearDownloadsBtn = new Button
            {
                Content = "🗑️ Clear All",
                Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(15, 8, 15, 8),
                Cursor = Cursors.Hand,
                FontWeight = FontWeights.SemiBold
            };
            clearDownloadsBtn.Click += (s, args) =>
            {
                var result = MessageBox.Show("Clear all download history?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    downloadManager.ClearDownloads();
                    dialog.Close();
                    MessageBox.Show("✅ Download history cleared!", "Success");
                }
            };
            Grid.SetColumn(clearDownloadsBtn, 1);
            headerPanel.Children.Add(clearDownloadsBtn);

            mainPanel.Children.Add(headerPanel);

            if (downloads.Count == 0)
            {
                mainPanel.Children.Add(new TextBlock
                {
                    Text = "No downloads yet. Download some files to see them here!",
                    FontSize = 14,
                    Foreground = Brushes.Gray,
                    TextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 50, 0, 0)
                });
            }
            else
            {
                var scrollViewer = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 380 };
                var listPanel = new StackPanel();

                foreach (var download in downloads)
                {
                    var itemBorder = new Border
                    {
                        Background = Brushes.White,
                        CornerRadius = new CornerRadius(10),
                        Padding = new Thickness(15),
                        Margin = new Thickness(0, 0, 0, 10)
                    };

                    var grid = new Grid();
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    var contentPanel = new StackPanel();
                    contentPanel.Children.Add(new TextBlock
                    {
                        Text = download.FileName,
                        FontWeight = FontWeights.Bold,
                        FontSize = 14
                    });
                    contentPanel.Children.Add(new TextBlock
                    {
                        Text = $"Size: {downloadManager.FormatFileSize(download.FileSize)} • {download.DownloadDate:MMM dd, yyyy - HH:mm}",
                        Foreground = Brushes.Gray,
                        FontSize = 11,
                        Margin = new Thickness(0, 3, 0, 0)
                    });
                    contentPanel.Children.Add(new TextBlock
                    {
                        Text = download.FilePath,
                        Foreground = Brushes.LightGray,
                        FontSize = 10,
                        Margin = new Thickness(0, 3, 0, 0),
                        TextTrimming = TextTrimming.CharacterEllipsis
                    });

                    Grid.SetColumn(contentPanel, 0);

                    var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal };

                    var openBtn = new Button
                    {
                        Content = "📂 Open",
                        Background = new SolidColorBrush(Color.FromRgb(46, 204, 113)),
                        Foreground = Brushes.White,
                        BorderThickness = new Thickness(0),
                        Padding = new Thickness(10, 5, 10, 5),
                        Cursor = Cursors.Hand,
                        FontSize = 11,
                        Margin = new Thickness(0, 0, 5, 0)
                    };
                    openBtn.Click += (s, args) =>
                    {
                        if (!downloadManager.OpenFile(download.FilePath))
                        {
                            MessageBox.Show("File not found or cannot be opened!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    };

                    var showFolderBtn = new Button
                    {
                        Content = "📁 Show in Folder",
                        Background = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                        Foreground = Brushes.White,
                        BorderThickness = new Thickness(0),
                        Padding = new Thickness(10, 5, 10, 5),
                        Cursor = Cursors.Hand,
                        FontSize = 11,
                        Margin = new Thickness(0, 0, 5, 0)
                    };
                    showFolderBtn.Click += (s, args) =>
                    {
                        if (!downloadManager.ShowInFolder(download.FilePath))
                        {
                            MessageBox.Show("File not found!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    };

                    var deleteBtn = new Button
                    {
                        Content = "🗑️ Delete",
                        Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                        Foreground = Brushes.White,
                        BorderThickness = new Thickness(0),
                        Padding = new Thickness(10, 5, 10, 5),
                        Cursor = Cursors.Hand,
                        FontSize = 11
                    };
                    deleteBtn.Click += (s, args) =>
                    {
                        var result = MessageBox.Show(
                            $"Delete '{download.FileName}'?\n\nThis will remove the file from disk and download history.",
                            "Confirm Delete",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning);

                        if (result == MessageBoxResult.Yes)
                        {
                            if (downloadManager.DeleteDownload(download))
                            {
                                MessageBox.Show("Download deleted successfully!", "Success");
                                dialog.Close();
                                Downloads_Click(sender, e); // Refresh the dialog
                            }
                            else
                            {
                                MessageBox.Show("Failed to delete the download!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    };

                    buttonPanel.Children.Add(openBtn);
                    buttonPanel.Children.Add(showFolderBtn);
                    buttonPanel.Children.Add(deleteBtn);

                    Grid.SetColumn(buttonPanel, 1);

                    grid.Children.Add(contentPanel);
                    grid.Children.Add(buttonPanel);
                    itemBorder.Child = grid;

                    listPanel.Children.Add(itemBorder);
                }

                scrollViewer.Content = listPanel;
                mainPanel.Children.Add(scrollViewer);
            }

            dialog.Content = mainPanel;
            dialog.ShowDialog();
        }

        private void ViewBookmarks_Click(object sender, RoutedEventArgs e)
        {
            var bookmarks = bookmarkManager.GetAllBookmarks();

            var dialog = new Window
            {
                Title = "📚 My Bookmarks",
                Width = 700,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush(Color.FromRgb(245, 245, 245))
            };

            var mainPanel = new StackPanel { Margin = new Thickness(20) };

            mainPanel.Children.Add(new TextBlock
            {
                Text = "📚 Your Bookmarks",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(74, 144, 226)),
                Margin = new Thickness(0, 0, 0, 20)
            });

            if (bookmarks.Count == 0)
            {
                mainPanel.Children.Add(new TextBlock
                {
                    Text = "No bookmarks yet. Click the ★ button to bookmark pages!",
                    FontSize = 14,
                    Foreground = Brushes.Gray,
                    TextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 50, 0, 0)
                });
            }
            else
            {
                var scrollViewer = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 350 };
                var listPanel = new StackPanel();

                foreach (var bookmark in bookmarks)
                {
                    var bookmarkBorder = new Border
                    {
                        Background = Brushes.White,
                        CornerRadius = new CornerRadius(10),
                        Padding = new Thickness(15),
                        Margin = new Thickness(0, 0, 0, 10),
                        Cursor = Cursors.Hand
                    };

                    var grid = new Grid();
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    var contentPanel = new StackPanel();
                    contentPanel.Children.Add(new TextBlock
                    {
                        Text = bookmark.Title,
                        FontWeight = FontWeights.Bold,
                        FontSize = 14
                    });
                    contentPanel.Children.Add(new TextBlock
                    {
                        Text = bookmark.Url,
                        Foreground = Brushes.Gray,
                        FontSize = 11,
                        Margin = new Thickness(0, 5, 0, 0),
                        TextTrimming = TextTrimming.CharacterEllipsis
                    });

                    Grid.SetColumn(contentPanel, 0);

                    var deleteBtn = new Button
                    {
                        Content = "🗑️",
                        Background = Brushes.Transparent,
                        BorderThickness = new Thickness(0),
                        FontSize = 16,
                        Cursor = Cursors.Hand
                    };
                    deleteBtn.Click += (s, args) =>
                    {
                        bookmarkManager.RemoveBookmark(bookmark.Url);
                        MessageBox.Show("Bookmark removed!");
                        dialog.Close();
                        ViewBookmarks_Click(sender, e);
                    };
                    Grid.SetColumn(deleteBtn, 1);

                    grid.Children.Add(contentPanel);
                    grid.Children.Add(deleteBtn);
                    bookmarkBorder.Child = grid;
                    bookmarkBorder.MouseLeftButtonDown += (s, args) =>
                    {
                        Navigate(bookmark.Url);
                        dialog.Close();
                    };

                    listPanel.Children.Add(bookmarkBorder);
                }

                scrollViewer.Content = listPanel;
                mainPanel.Children.Add(scrollViewer);
            }

            dialog.Content = mainPanel;
            dialog.ShowDialog();
        }

        private void ShowThemeSelector()
        {
            var dialog = new Window
            {
                Title = "🎨 Choose Your Theme",
                Width = 700,
                Height = 600,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush(Color.FromRgb(245, 245, 245))
            };

            var panel = new StackPanel { Margin = new Thickness(25) };

            panel.Children.Add(new TextBlock
            {
                Text = "🎨 Browser Themes",
                FontSize = 32,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(74, 144, 226)),
                Margin = new Thickness(0, 0, 0, 15)
            });

            panel.Children.Add(new TextBlock
            {
                Text = "Choose a theme to personalize your browser experience",
                FontSize = 15,
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 0, 0, 25),
                TextWrapping = TextWrapping.Wrap
            });

            var scrollViewer = new ScrollViewer { MaxHeight = 420, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var themesPanel = new StackPanel();

            foreach (var theme in ThemeManager.GetPredefinedThemes())
            {
                var themeBorder = new Border
                {
                    Background = Brushes.White,
                    CornerRadius = new CornerRadius(15),
                    Padding = new Thickness(20),
                    Margin = new Thickness(0, 0, 0, 15),
                    Cursor = Cursors.Hand,
                    BorderThickness = new Thickness(3),
                    BorderBrush = Brushes.Transparent
                };

                themeBorder.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.LightGray,
                    BlurRadius = 8,
                    ShadowDepth = 2,
                    Opacity = 0.3
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var colorStack = new StackPanel { Orientation = Orientation.Horizontal };

                var primaryPreview = new Border
                {
                    Width = 45,
                    Height = 45,
                    CornerRadius = new CornerRadius(12),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(theme.PrimaryColor)),
                    Margin = new Thickness(0, 0, 8, 0)
                };

                var accentPreview = new Border
                {
                    Width = 45,
                    Height = 45,
                    CornerRadius = new CornerRadius(12),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(theme.AccentColor))
                };

                colorStack.Children.Add(primaryPreview);
                colorStack.Children.Add(accentPreview);
                Grid.SetColumn(colorStack, 0);

                var infoPanel = new StackPanel
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(15, 0, 15, 0)
                };
                infoPanel.Children.Add(new TextBlock
                {
                    Text = theme.Name,
                    FontSize = 20,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(51, 51, 51))
                });
                infoPanel.Children.Add(new TextBlock
                {
                    Text = $"Primary: {theme.PrimaryColor}",
                    FontSize = 12,
                    Foreground = Brushes.Gray,
                    Margin = new Thickness(0, 5, 0, 0)
                });
                Grid.SetColumn(infoPanel, 1);

                var selectBtn = new Button
                {
                    Content = "✓ Apply",
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(theme.PrimaryColor)),
                    Foreground = Brushes.White,
                    BorderThickness = new Thickness(0),
                    Padding = new Thickness(25, 12, 25, 12),
                    Cursor = Cursors.Hand,
                    FontWeight = FontWeights.Bold,
                    FontSize = 14
                };

                selectBtn.Click += (s, ev) => {
                    themeManager.SetTheme(theme);
                    ApplyTheme();
                    MessageBox.Show($"✅ {theme.Name} theme applied successfully!\n\nRestart the browser to see full theme changes.",
                        "Theme Changed", MessageBoxButton.OK, MessageBoxImage.Information);
                    dialog.Close();
                };
                Grid.SetColumn(selectBtn, 2);

                grid.Children.Add(colorStack);
                grid.Children.Add(infoPanel);
                grid.Children.Add(selectBtn);
                themeBorder.Child = grid;

                themeBorder.MouseEnter += (s, ev) =>
                {
                    themeBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(theme.PrimaryColor));
                    themeBorder.Background = new SolidColorBrush(Color.FromRgb(250, 250, 250));
                };
                themeBorder.MouseLeave += (s, ev) =>
                {
                    themeBorder.BorderBrush = Brushes.Transparent;
                    themeBorder.Background = Brushes.White;
                };

                themesPanel.Children.Add(themeBorder);
            }

            scrollViewer.Content = themesPanel;
            panel.Children.Add(scrollViewer);

            dialog.Content = panel;
            dialog.ShowDialog();
        }

        private void ShowExtensionManager()
        {
            var dialog = new Window
            {
                Title = "🧩 Extension Manager",
                Width = 750,
                Height = 650,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush(Color.FromRgb(245, 245, 245))
            };

            var panel = new StackPanel { Margin = new Thickness(30) };

            panel.Children.Add(new TextBlock
            {
                Text = "🧩 Browser Extensions",
                FontSize = 32,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(74, 144, 226)),
                Margin = new Thickness(0, 0, 0, 15)
            });

            panel.Children.Add(new TextBlock
            {
                Text = "Add powerful extensions to enhance your browsing experience",
                FontSize = 15,
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 0, 0, 30),
                TextWrapping = TextWrapping.Wrap
            });

            // Chrome Web Store
            var chromeCard = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(15),
                Padding = new Thickness(25),
                Margin = new Thickness(0, 0, 0, 20),
                Cursor = Cursors.Hand
            };

            chromeCard.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = Colors.LightGray,
                BlurRadius = 10,
                ShadowDepth = 3,
                Opacity = 0.3
            };

            var chromeGrid = new Grid();
            chromeGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            chromeGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            chromeGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var chromeHeader = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 15) };
            chromeHeader.Children.Add(new TextBlock
            {
                Text = "🌐",
                FontSize = 40,
                Margin = new Thickness(0, 0, 15, 0)
            });
            chromeHeader.Children.Add(new TextBlock
            {
                Text = "Chrome Web Store",
                FontSize = 26,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = new SolidColorBrush(Color.FromRgb(66, 133, 244))
            });
            Grid.SetRow(chromeHeader, 0);

            var chromeDesc = new TextBlock
            {
                Text = "Browse thousands of extensions including ad blockers, password managers, productivity tools, and more. All Chrome extensions work seamlessly with MyBrowser!",
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap,
                Foreground = Brushes.Gray,
                LineHeight = 22,
                Margin = new Thickness(0, 0, 0, 20)
            };
            Grid.SetRow(chromeDesc, 1);

            var chromeBtn = new Button
            {
                Content = "🚀 Open Chrome Web Store",
                Background = new SolidColorBrush(Color.FromRgb(66, 133, 244)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(30, 15, 30, 15),
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Cursor = Cursors.Hand,
                HorizontalAlignment = HorizontalAlignment.Left
            };
            chromeBtn.Click += (s, ev) =>
            {
                Navigate("https://chrome.google.com/webstore/category/extensions");
                dialog.Close();
            };
            Grid.SetRow(chromeBtn, 2);

            chromeGrid.Children.Add(chromeHeader);
            chromeGrid.Children.Add(chromeDesc);
            chromeGrid.Children.Add(chromeBtn);
            chromeCard.Child = chromeGrid;

            chromeCard.MouseEnter += (s, ev) => chromeCard.Background = new SolidColorBrush(Color.FromRgb(248, 249, 250));
            chromeCard.MouseLeave += (s, ev) => chromeCard.Background = Brushes.White;

            panel.Children.Add(chromeCard);

            // Microsoft Edge Add-ons
            var edgeCard = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(15),
                Padding = new Thickness(25),
                Margin = new Thickness(0, 0, 0, 25),
                Cursor = Cursors.Hand
            };

            edgeCard.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = Colors.LightGray,
                BlurRadius = 10,
                ShadowDepth = 3,
                Opacity = 0.3
            };

            var edgeGrid = new Grid();
            edgeGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            edgeGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            edgeGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var edgeHeader = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 15) };
            edgeHeader.Children.Add(new TextBlock
            {
                Text = "🔷",
                FontSize = 40,
                Margin = new Thickness(0, 0, 15, 0)
            });
            edgeHeader.Children.Add(new TextBlock
            {
                Text = "Microsoft Edge Add-ons",
                FontSize = 26,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 120, 212))
            });
            Grid.SetRow(edgeHeader, 0);

            var edgeDesc = new TextBlock
            {
                Text = "Explore Microsoft's curated extension marketplace with security-focused add-ons, privacy tools, and productivity enhancers optimized for Chromium browsers.",
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap,
                Foreground = Brushes.Gray,
                LineHeight = 22,
                Margin = new Thickness(0, 0, 0, 20)
            };
            Grid.SetRow(edgeDesc, 1);

            var edgeBtn = new Button
            {
                Content = "🚀 Open Edge Add-ons Store",
                Background = new SolidColorBrush(Color.FromRgb(0, 120, 212)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(30, 15, 30, 15),
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Cursor = Cursors.Hand,
                HorizontalAlignment = HorizontalAlignment.Left
            };
            edgeBtn.Click += (s, ev) =>
            {
                Navigate("https://microsoftedge.microsoft.com/addons/Microsoft-Edge-Extensions-Home");
                dialog.Close();
            };
            Grid.SetRow(edgeBtn, 2);

            edgeGrid.Children.Add(edgeHeader);
            edgeGrid.Children.Add(edgeDesc);
            edgeGrid.Children.Add(edgeBtn);
            edgeCard.Child = edgeGrid;

            edgeCard.MouseEnter += (s, ev) => edgeCard.Background = new SolidColorBrush(Color.FromRgb(248, 249, 250));
            edgeCard.MouseLeave += (s, ev) => edgeCard.Background = Brushes.White;

            panel.Children.Add(edgeCard);

            // Info box
            var infoBox = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(232, 245, 255)),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(20),
                BorderBrush = new SolidColorBrush(Color.FromRgb(74, 144, 226)),
                BorderThickness = new Thickness(2)
            };

            var infoStack = new StackPanel();
            infoStack.Children.Add(new TextBlock
            {
                Text = "💡 How Extensions Work",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(25, 118, 210)),
                Margin = new Thickness(0, 0, 0, 12)
            });
            infoStack.Children.Add(new TextBlock
            {
                Text = "MyBrowser uses Microsoft Edge WebView2, making it fully compatible with Chrome and Edge extensions!\n\n" +
                       "✓ Install extensions directly from the stores\n" +
                       "✓ Extensions work automatically in MyBrowser\n" +
                       "✓ Manage extensions from the store pages\n" +
                       "✓ All your favorite tools: uBlock Origin, LastPass, Grammarly, and more!",
                FontSize = 14,
                Foreground = new SolidColorBrush(Color.FromRgb(13, 71, 161)),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 22
            });
            infoBox.Child = infoStack;
            panel.Children.Add(infoBox);

            dialog.Content = new ScrollViewer { Content = panel };
            dialog.ShowDialog();
        }

        private async void Settings_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "🔍 Custom Search Engine Settings",
                Width = 550,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = new SolidColorBrush(Color.FromRgb(245, 245, 245))
            };

            var panel = new StackPanel { Margin = new Thickness(25) };

            var infoText = new TextBlock
            {
                Text = $"📚 Indexed Pages: {searchEngine.GetIndexedPageCount()}",
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(74, 144, 226)),
                Margin = new Thickness(0, 0, 0, 15)
            };
            panel.Children.Add(infoText);

            panel.Children.Add(new TextBlock
            {
                Text = "Your custom search engine searches only the websites you index below.",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 20),
                Foreground = Brushes.Gray,
                FontSize = 13
            });

            panel.Children.Add(new TextBlock
            {
                Text = "📌 Enter website URL to index:",
                Margin = new Thickness(0, 10, 0, 8),
                FontWeight = FontWeights.SemiBold,
                FontSize = 14
            });

            var urlBox = new TextBox
            {
                Text = "https://simple.wikipedia.org",
                Padding = new Thickness(12),
                FontSize = 13,
                BorderBrush = new SolidColorBrush(Color.FromRgb(224, 224, 224)),
                BorderThickness = new Thickness(2)
            };
            panel.Children.Add(urlBox);

            var indexBtn = new Button
            {
                Content = "🔍 Index Website (50 pages)",
                Height = 45,
                Margin = new Thickness(0, 15, 0, 0),
                Background = new SolidColorBrush(Color.FromRgb(74, 144, 226)),
                Foreground = Brushes.White,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };

            indexBtn.Click += async (s, ev) =>
            {
                if (!Uri.TryCreate(urlBox.Text, UriKind.Absolute, out _))
                {
                    MessageBox.Show("Please enter a valid URL!", "Invalid URL", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                indexBtn.IsEnabled = false;
                indexBtn.Content = "⏳ Indexing... Please wait...";
                statusText.Text = "Indexing website...";

                try
                {
                    await searchEngine.CrawlAndIndexAsync(urlBox.Text, 50);
                    searchEngine.ForceSave();

                    indexBtn.IsEnabled = true;
                    indexBtn.Content = "🔍 Index Website (50 pages)";
                    infoText.Text = $"📚 Indexed Pages: {searchEngine.GetIndexedPageCount()}";
                    statusText.Text = $"Done! {searchEngine.GetIndexedPageCount()} pages indexed";
                    MessageBox.Show($"✅ Successfully indexed!\n\nTotal pages in search engine: {searchEngine.GetIndexedPageCount()}",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    indexBtn.IsEnabled = true;
                    indexBtn.Content = "🔍 Index Website (50 pages)";
                    MessageBox.Show($"❌ Error indexing: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
            panel.Children.Add(indexBtn);

            panel.Children.Add(new TextBlock
            {
                Text = "💡 Suggested websites to index:",
                Margin = new Thickness(0, 25, 0, 8),
                FontWeight = FontWeights.SemiBold,
                FontSize = 13
            });

            var suggestions = new StackPanel();
            var suggestedSites = new[]
            {
                "https://simple.wikipedia.org",
                "https://en.wikipedia.org/wiki/Computer",
                "https://stackoverflow.com"
            };

            foreach (var site in suggestedSites)
            {
                var btn = new Button
                {
                    Content = site,
                    Margin = new Thickness(0, 3, 0, 3),
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Background = Brushes.White,
                    BorderBrush = new SolidColorBrush(Color.FromRgb(224, 224, 224)),
                    Padding = new Thickness(10, 8, 10, 8),
                    Cursor = Cursors.Hand,
                    FontSize = 12
                };
                btn.Click += (s, ev) => { urlBox.Text = site; };
                suggestions.Children.Add(btn);
            }
            panel.Children.Add(suggestions);

            var clearBtn = new Button
            {
                Content = "🗑️ Clear All Index",
                Height = 40,
                Margin = new Thickness(0, 20, 0, 0),
                Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                FontWeight = FontWeights.SemiBold
            };
            clearBtn.Click += (s, ev) =>
            {
                var result = MessageBox.Show("Are you sure you want to clear all indexed pages?",
                    "Clear Index", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    searchEngine.ClearIndex();
                    infoText.Text = $"📚 Indexed Pages: {searchEngine.GetIndexedPageCount()}";
                    statusText.Text = "Index cleared";
                    MessageBox.Show("✅ Index cleared!", "Success");
                }
            };
            panel.Children.Add(clearBtn);

            dialog.Content = new ScrollViewer { Content = panel };
            dialog.ShowDialog();
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var webView = GetCurrentWebView();
            if (webView != null)
            {
                urlBox.Text = webView.Source?.ToString() ?? "";
                backBtn.IsEnabled = webView.CanGoBack;
                forwardBtn.IsEnabled = webView.CanGoForward;
            }
        }
    }
}