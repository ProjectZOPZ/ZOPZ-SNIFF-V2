using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using ZOPZ_SNIFF.Json.Update;

namespace ZOPZ_SNIFF.Utils
{
    public class UpdateService
    {
        private const string VersionUrl = "https://zopzsniff.xyz/assets/zopzfiles/version.json";
        private const string UpdateBaseUrl = "https://zopzsniff.xyz/assets/zopzfiles/";
        private static readonly string UpdateDir = Path.Combine(Path.GetTempPath(), "ZOPZSNIFF_Update");

        /// <summary>
        /// Gets the current application version
        /// </summary>
        public static string GetCurrentVersion()
        {
            return AppVersion.Version;
        }

        /// <summary>
        /// Compares two version strings
        /// Returns: 1 if version1 > version2, -1 if version1 < version2, 0 if equal
        /// </summary>
        private static int CompareVersions(string version1, string version2)
        {
            if (string.IsNullOrEmpty(version1) || string.IsNullOrEmpty(version2))
                return 0;

            var v1Parts = version1.Split('.');
            var v2Parts = version2.Split('.');

            int maxLength = Math.Max(v1Parts.Length, v2Parts.Length);

            for (int i = 0; i < maxLength; i++)
            {
                int v1Part = i < v1Parts.Length && int.TryParse(v1Parts[i], out int v1) ? v1 : 0;
                int v2Part = i < v2Parts.Length && int.TryParse(v2Parts[i], out int v2) ? v2 : 0;

                if (v1Part > v2Part) return 1;
                if (v1Part < v2Part) return -1;
            }

            return 0;
        }

        /// <summary>
        /// Checks if an update is available
        /// </summary>
        public static async Task<VersionInfo?> CheckForUpdateAsync()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(10);
                    string json = await client.GetStringAsync(VersionUrl);
                    
                    var versionInfo = JsonSerializer.Deserialize<VersionInfo>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (versionInfo != null && !string.IsNullOrEmpty(versionInfo.Version))
                    {
                        string currentVersion = GetCurrentVersion();
                        int comparison = CompareVersions(versionInfo.Version, currentVersion);
                        
                        if (comparison > 0)
                        {
                            System.Diagnostics.Debug.WriteLine($"Update available: {versionInfo.Version} (current: {currentVersion})");
                            return versionInfo;
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"No update available. Current: {currentVersion}, Latest: {versionInfo.Version}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking for updates: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Downloads and installs the update
        /// </summary>
        public static async Task<bool> DownloadAndInstallUpdateAsync(string version)
        {
            try
            {
                // Create update directory
                if (!Directory.Exists(UpdateDir))
                {
                    Directory.CreateDirectory(UpdateDir);
                }

                // The update file is an executable installer
                string installerFileName = "ZOPZ_SNIFF.exe";
                string installerUrl = $"{UpdateBaseUrl}{installerFileName}";
                string installerPath = Path.Combine(UpdateDir, installerFileName);

                System.Diagnostics.Debug.WriteLine($"Downloading installer from: {installerUrl}");

                // Download the installer executable
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMinutes(10); // Longer timeout for large files
                    
                    try
                    {
                        byte[] installerData = await client.GetByteArrayAsync(installerUrl);
                        await File.WriteAllBytesAsync(installerPath, installerData);
                        System.Diagnostics.Debug.WriteLine($"Downloaded {installerData.Length} bytes");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to download installer: {ex.Message}");
                        throw new Exception($"Failed to download update installer: {ex.Message}");
                    }
                }

                // Verify the file was downloaded and is an executable
                if (!File.Exists(installerPath))
                {
                    throw new Exception("Installer file was not downloaded successfully.");
                }

                System.Diagnostics.Debug.WriteLine($"Installer downloaded successfully. Launching installer...");

                // Launch the installer
                // The installer should handle closing this application and restarting after installation
                // Common installer arguments (adjust based on your installer type):
                // InnoSetup: /SILENT /CLOSEAPPLICATIONS /RESTARTAPPLICATIONS
                // NSIS: /S
                // WiX: /quiet
                // Custom: adjust as needed
                ProcessStartInfo installerInfo = new ProcessStartInfo
                {
                    FileName = installerPath,
                    UseShellExecute = true,
                    CreateNoWindow = false,
                    WindowStyle = ProcessWindowStyle.Normal
                    // Arguments can be added here if your installer requires specific command-line parameters
                    // Arguments = "/SILENT /CLOSEAPPLICATIONS /RESTARTAPPLICATIONS"
                };

                Process installerProcess = Process.Start(installerInfo);
                
                if (installerProcess == null)
                {
                    throw new Exception("Failed to start installer process.");
                }

                System.Diagnostics.Debug.WriteLine($"Installer launched with PID: {installerProcess.Id}");

                // Wait a moment to ensure installer starts, then close this application
                // The installer should handle closing the application if needed
                await Task.Delay(1000);

                // Close current application - installer should handle the rest
                Application.Current.Shutdown();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error downloading/installing update: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        // Note: Update script creation removed - installer executable handles installation

        /// <summary>
        /// Checks for updates and installs them automatically (non-blocking)
        /// </summary>
        public static async Task CheckAndInstallUpdateAsync(bool silent = false)
        {
            try
            {
                var updateInfo = await CheckForUpdateAsync();
                
                if (updateInfo != null)
                {
                    if (!silent)
                    {
                        // Show update notification to user
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            var result = MessageBox.Show(
                                $"A new version ({updateInfo.Version}) is available!\n\n" +
                                $"Current version: {GetCurrentVersion()}\n\n" +
                                "Would you like to download and install it now?",
                                "Update Available",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Information);

                            if (result == MessageBoxResult.Yes)
                            {
                                _ = Task.Run(async () =>
                                {
                                    await DownloadAndInstallUpdateAsync(updateInfo.Version);
                                });
                            }
                        });
                    }
                    else
                    {
                        // Silent auto-update
                        await DownloadAndInstallUpdateAsync(updateInfo.Version);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in CheckAndInstallUpdateAsync: {ex.Message}");
            }
        }
    }
}

