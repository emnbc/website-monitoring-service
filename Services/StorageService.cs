using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SiteMonitorApp.Models;

namespace SiteMonitorApp.Services
{
    public static class StorageService
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SiteMonitorApp",
            "sites.json"
        );

        private static readonly string SettingsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SiteMonitorApp",
            "settings.json"
        );

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static List<MonitoredSite> LoadSites()
        {
            if (!File.Exists(FilePath))
            {
                return new List<MonitoredSite>();
            }

            try
            {
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<MonitoredSite>>(json, Options) ?? new List<MonitoredSite>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading sites: {ex.Message}");
                return new List<MonitoredSite>();
            }
        }

        public static void SaveSites(List<MonitoredSite> sites)
        {
            try
            {
                string? directory = Path.GetDirectoryName(FilePath);
                if (directory != null && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonSerializer.Serialize(sites, Options);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving sites: {ex.Message}");
            }
        }

        public static int LoadGlobalInterval()
        {
            if (!File.Exists(SettingsFilePath)) return 5;
            try
            {
                string json = File.ReadAllText(SettingsFilePath);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("GlobalIntervalMinutes", out var prop))
                {
                    return prop.GetInt32();
                }
            }
            catch { }
            return 5;
        }

        public static void SaveGlobalInterval(int interval)
        {
            try
            {
                string? directory = Path.GetDirectoryName(SettingsFilePath);
                if (directory != null && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                var config = new { GlobalIntervalMinutes = interval };
                string json = JsonSerializer.Serialize(config, Options);
                File.WriteAllText(SettingsFilePath, json);
            }
            catch { }
        }
    }
}
