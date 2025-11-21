using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace WPFBrowser
{
    public class DownloadItem
    {
        public string FileName { get; set; } = "";
        public string FilePath { get; set; } = "";
        public string Url { get; set; } = "";
        public DateTime DownloadDate { get; set; }
        public long FileSize { get; set; }
        public string Status { get; set; } = "Completed";
    }

    public class DownloadManager
    {
        private readonly string downloadsFilePath;
        private List<DownloadItem> downloads = new();

        public DownloadManager()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WPFBrowser"
            );
            Directory.CreateDirectory(appDataPath);
            downloadsFilePath = Path.Combine(appDataPath, "downloads.json");
            LoadDownloads();
        }

        public void AddDownload(string fileName, string filePath, string url, long fileSize)
        {
            var download = new DownloadItem
            {
                FileName = fileName,
                FilePath = filePath,
                Url = url,
                DownloadDate = DateTime.Now,
                FileSize = fileSize,
                Status = "Completed"
            };
            downloads.Insert(0, download);

            // Keep only last 500 downloads
            if (downloads.Count > 500)
                downloads = downloads.Take(500).ToList();

            SaveDownloads();
        }

        public List<DownloadItem> GetDownloads(int count = 100)
        {
            return downloads.Take(count).ToList();
        }

        public void ClearDownloads()
        {
            downloads.Clear();
            SaveDownloads();
        }

        private void SaveDownloads()
        {
            try
            {
                string json = JsonSerializer.Serialize(downloads, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(downloadsFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving downloads: {ex.Message}");
            }
        }

        private void LoadDownloads()
        {
            try
            {
                if (File.Exists(downloadsFilePath))
                {
                    string json = File.ReadAllText(downloadsFilePath);
                    downloads = JsonSerializer.Deserialize<List<DownloadItem>>(json) ?? new List<DownloadItem>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading downloads: {ex.Message}");
                downloads = new List<DownloadItem>();
            }
        }

        public string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        public bool DeleteDownload(DownloadItem download)
        {
            try
            {
                if (File.Exists(download.FilePath))
                {
                    File.Delete(download.FilePath);
                }
                downloads.Remove(download);
                SaveDownloads();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting download: {ex.Message}");
                return false;
            }
        }

        public bool ShowInFolder(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{filePath}\"");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error showing file in folder: {ex.Message}");
                return false;
            }
        }

        public bool OpenFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening file: {ex.Message}");
                return false;
            }
        }
    }
}