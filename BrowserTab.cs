using Microsoft.Web.WebView2.Wpf;
using System;

namespace WPFBrowser
{
    public class BrowserTab
    {
        public string Title { get; set; } = "New Tab";
        public string Url { get; set; } = "https://www.google.com";
        public WebView2 WebView { get; set; }
        public Guid Id { get; set; }

        public BrowserTab()
        {
            Id = Guid.NewGuid();
            WebView = new WebView2();
        }
    }
}