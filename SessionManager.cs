using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace WPFBrowser
{
    public class TabSession
    {
        public string Url { get; set; } = "";
        public string Title { get; set; } = "";
    }

    public class SessionManager
    {
        private readonly string sessionFilePath;

        public SessionManager()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WPFBrowser"
            );
            Directory.CreateDirectory(appDataPath);
            sessionFilePath = Path.Combine(appDataPath, "session.json");
        }

        public void SaveSession(List<TabSession> tabs)
        {
            try
            {
                string json = JsonSerializer.Serialize(tabs, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(sessionFilePath, json);
                Console.WriteLine($"Session saved: {tabs.Count} tabs");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving session: {ex.Message}");
            }
        }

        public List<TabSession> LoadSession()
        {
            try
            {
                if (File.Exists(sessionFilePath))
                {
                    string json = File.ReadAllText(sessionFilePath);
                    var tabs = JsonSerializer.Deserialize<List<TabSession>>(json);
                    Console.WriteLine($"Session loaded: {tabs?.Count ?? 0} tabs");
                    return tabs ?? new List<TabSession>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading session: {ex.Message}");
            }
            return new List<TabSession>();
        }
    }
}