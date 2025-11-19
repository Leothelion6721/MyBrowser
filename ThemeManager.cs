using System;
using System.IO;
using System.Text.Json;
using System.Windows.Media;

namespace WPFBrowser
{
    public class BrowserTheme
    {
        public string Name { get; set; } = "Default";
        public string PrimaryColor { get; set; } = "#4A90E2";
        public string BackgroundColor { get; set; } = "#F5F5F5";
        public string AccentColor { get; set; } = "#357ABD";
        public string TextColor { get; set; } = "#333333";
    }

    public class ThemeManager
    {
        private readonly string themeFilePath;
        private BrowserTheme currentTheme;

        public ThemeManager()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WPFBrowser"
            );
            Directory.CreateDirectory(appDataPath);
            themeFilePath = Path.Combine(appDataPath, "theme.json");
            currentTheme = LoadTheme();
        }

        public BrowserTheme GetCurrentTheme() => currentTheme;

        public void SetTheme(BrowserTheme theme)
        {
            currentTheme = theme;
            SaveTheme();
        }

        public static BrowserTheme[] GetPredefinedThemes()
        {
            return new[]
            {
                new BrowserTheme
                {
                    Name = "Ocean Blue",
                    PrimaryColor = "#4A90E2",
                    BackgroundColor = "#F5F9FC",
                    AccentColor = "#357ABD",
                    TextColor = "#2C3E50"
                },
                new BrowserTheme
                {
                    Name = "Dark Mode",
                    PrimaryColor = "#BB86FC",
                    BackgroundColor = "#121212",
                    AccentColor = "#9966CC",
                    TextColor = "#E0E0E0"
                },
                new BrowserTheme
                {
                    Name = "Sunset Orange",
                    PrimaryColor = "#FF6B35",
                    BackgroundColor = "#FFF8F0",
                    AccentColor = "#FF8C42",
                    TextColor = "#2C1810"
                },
                new BrowserTheme
                {
                    Name = "Forest Green",
                    PrimaryColor = "#27AE60",
                    BackgroundColor = "#F0F8F4",
                    AccentColor = "#229954",
                    TextColor = "#1E3A2E"
                },
                new BrowserTheme
                {
                    Name = "Purple Dream",
                    PrimaryColor = "#9B59B6",
                    BackgroundColor = "#F8F4FB",
                    AccentColor = "#8E44AD",
                    TextColor = "#4A235A"
                },
                new BrowserTheme
                {
                    Name = "Midnight",
                    PrimaryColor = "#3498DB",
                    BackgroundColor = "#1C1C1E",
                    AccentColor = "#2874A6",
                    TextColor = "#ECF0F1"
                },
                new BrowserTheme
                {
                    Name = "Rose Gold",
                    PrimaryColor = "#E91E63",
                    BackgroundColor = "#FFF0F5",
                    AccentColor = "#C2185B",
                    TextColor = "#880E4F"
                },
                new BrowserTheme
                {
                    Name = "Electric Cyan",
                    PrimaryColor = "#00BCD4",
                    BackgroundColor = "#E0F7FA",
                    AccentColor = "#0097A7",
                    TextColor = "#006064"
                }
            };
        }

        private void SaveTheme()
        {
            try
            {
                string json = JsonSerializer.Serialize(currentTheme, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(themeFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving theme: {ex.Message}");
            }
        }

        private BrowserTheme LoadTheme()
        {
            try
            {
                if (File.Exists(themeFilePath))
                {
                    string json = File.ReadAllText(themeFilePath);
                    return JsonSerializer.Deserialize<BrowserTheme>(json) ?? new BrowserTheme();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading theme: {ex.Message}");
            }
            return new BrowserTheme();
        }

        public Color GetPrimaryColor()
        {
            return (Color)ColorConverter.ConvertFromString(currentTheme.PrimaryColor);
        }

        public Color GetBackgroundColor()
        {
            return (Color)ColorConverter.ConvertFromString(currentTheme.BackgroundColor);
        }

        public Color GetAccentColor()
        {
            return (Color)ColorConverter.ConvertFromString(currentTheme.AccentColor);
        }

        public Color GetTextColor()
        {
            return (Color)ColorConverter.ConvertFromString(currentTheme.TextColor);
        }
    }
}