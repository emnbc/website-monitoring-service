using Microsoft.Win32;
using System;
using System.IO;

namespace SiteMonitorApp.Services
{
    public static class AutostartService
    {
        private const string AppName = "SiteMonitorApp";
        private static readonly string RunKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        public static void SetAutostart(bool enable)
        {
            try
            {
                using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key == null) return;

                    if (enable)
                    {
                        string? exePath = System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName;
                        if (exePath != null)
                        {
                            key.SetValue(AppName, $"\"{exePath}\"");
                        }
                    }
                    else
                    {
                        key.DeleteValue(AppName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting autostart: {ex.Message}");
            }
        }

        public static bool IsAutostartEnabled()
        {
            try
            {
                using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    return key?.GetValue(AppName) != null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking autostart: {ex.Message}");
                return false;
            }
        }
    }
}
