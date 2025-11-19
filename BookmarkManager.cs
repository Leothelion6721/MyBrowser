using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace WPFBrowser
{
    public class Bookmark
    {
        public string Title { get; set; } = "";
        public string Url { get; set; } = "";
        public DateTime DateAdded { get; set; }
    }

    public class BookmarkManager
    {
        private readonly string bookmarksFilePath;
        private List<Bookmark> bookmarks = new();

        public BookmarkManager()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WPFBrowser"
            );
            Directory.CreateDirectory(appDataPath);
            bookmarksFilePath = Path.Combine(appDataPath, "bookmarks.json");
            LoadBookmarks();
        }

        public void AddBookmark(string title, string url)
        {
            var bookmark = new Bookmark
            {
                Title = title,
                Url = url,
                DateAdded = DateTime.Now
            };
            bookmarks.Add(bookmark);
            SaveBookmarks();
        }

        public void RemoveBookmark(string url)
        {
            bookmarks.RemoveAll(b => b.Url == url);
            SaveBookmarks();
        }

        public List<Bookmark> GetAllBookmarks()
        {
            return new List<Bookmark>(bookmarks);
        }

        public bool IsBookmarked(string url)
        {
            return bookmarks.Exists(b => b.Url == url);
        }

        private void SaveBookmarks()
        {
            try
            {
                string json = JsonSerializer.Serialize(bookmarks, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(bookmarksFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving bookmarks: {ex.Message}");
            }
        }

        private void LoadBookmarks()
        {
            try
            {
                if (File.Exists(bookmarksFilePath))
                {
                    string json = File.ReadAllText(bookmarksFilePath);
                    bookmarks = JsonSerializer.Deserialize<List<Bookmark>>(json) ?? new List<Bookmark>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading bookmarks: {ex.Message}");
                bookmarks = new List<Bookmark>();
            }
        }
    }
}