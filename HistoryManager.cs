using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace WPFBrowser
{
    public class HistoryEntry
    {
        public string Title { get; set; } = "";
        public string Url { get; set; } = "";
        public DateTime VisitDate { get; set; }
    }

    public class HistoryManager
    {
        private readonly string historyFilePath;
        private List<HistoryEntry> history = new();

        public HistoryManager()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WPFBrowser"
            );
            Directory.CreateDirectory(appDataPath);
            historyFilePath = Path.Combine(appDataPath, "history.json");
            LoadHistory();
        }

        public void AddToHistory(string title, string url)
        {
            // Remove old entry if exists
            history.RemoveAll(h => h.Url == url);

            var entry = new HistoryEntry
            {
                Title = title,
                Url = url,
                VisitDate = DateTime.Now
            };
            history.Insert(0, entry);

            // Keep only last 1000 entries
            if (history.Count > 1000)
                history = history.Take(1000).ToList();

            SaveHistory();
        }

        public List<HistoryEntry> GetHistory(int count = 100)
        {
            return history.Take(count).ToList();
        }

        public void ClearHistory()
        {
            history.Clear();
            SaveHistory();
        }

        private void SaveHistory()
        {
            try
            {
                string json = JsonSerializer.Serialize(history, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(historyFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving history: {ex.Message}");
            }
        }

        private void LoadHistory()
        {
            try
            {
                if (File.Exists(historyFilePath))
                {
                    string json = File.ReadAllText(historyFilePath);
                    history = JsonSerializer.Deserialize<List<HistoryEntry>>(json) ?? new List<HistoryEntry>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading history: {ex.Message}");
                history = new List<HistoryEntry>();
            }
        }
    }
}