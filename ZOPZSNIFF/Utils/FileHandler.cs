using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading.Tasks;

namespace ZOPZ_SNIFF.Utils
{
    public class FileHandler
    {
        private static readonly string SettingDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ZOPZSNIFF", "Settings");
        private static readonly string ExtraDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ZOPZSNIFF", "Extra");

        public static void CheckDirectories()
        {
            if (!Directory.Exists(SettingDir))
                Directory.CreateDirectory(SettingDir);
            
            // Check if Extra directory exists and has content
            if (!Directory.Exists(ExtraDir) || !Directory.EnumerateFileSystemEntries(ExtraDir).Any())
            {
                // Create the directory first before downloading
                if (!Directory.Exists(ExtraDir))
                {
                    Directory.CreateDirectory(ExtraDir);
                }
                
                // Download asynchronously without blocking - fire and forget
                Task.Run(async () =>
                {
                    try
                    {
                        System.Diagnostics.Debug.WriteLine("Starting download of Extra.zip...");
                        await DownloadFiles("Extra.zip", ExtraDir);
                        System.Diagnostics.Debug.WriteLine("Successfully downloaded and extracted Extra.zip");
                    }
                    catch (Exception ex)
                    {
                        // Log error but don't crash - GetImage will handle missing files
                        System.Diagnostics.Debug.WriteLine($"Failed to download Extra.zip: {ex.Message}");
                        System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                    }
                });
            }
        }

        public static async Task DownloadFiles(string file, string extractPath)
        {
            using (HttpClient client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromMinutes(5); // Set timeout for large files
                System.Diagnostics.Debug.WriteLine($"Downloading {file} from https://zopzsniff.xyz/assets/zopzfiles/{file}");
                
                byte[] raw = await client.GetByteArrayAsync($"https://zopzsniff.xyz/assets/zopzfiles/{file}");
                System.Diagnostics.Debug.WriteLine($"Downloaded {raw.Length} bytes");
                
                string tempFilePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.zip");
                File.WriteAllBytes(tempFilePath, raw);
                System.Diagnostics.Debug.WriteLine($"Saved to temp file: {tempFilePath}");

                using (ZipArchive archive = ZipFile.OpenRead(tempFilePath))
                {
                    System.Diagnostics.Debug.WriteLine($"Extracting {archive.Entries.Count} entries to {extractPath}");
                    
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        try
                        {
                            string relativePath = entry.FullName;
                            
                            // Remove the first directory level if it exists (e.g., "Extra/filename.png" -> "filename.png")
                            int index = relativePath.IndexOf('/');
                            if (index >= 0)
                                relativePath = relativePath.Substring(index + 1);

                            if (string.IsNullOrEmpty(relativePath))
                                continue;

                            string destinationPath = Path.Combine(extractPath, relativePath);

                            // Handle directory entries
                            if (string.IsNullOrEmpty(entry.Name) || entry.FullName.EndsWith("/"))
                            {
                                if (!Directory.Exists(destinationPath))
                                {
                                    Directory.CreateDirectory(destinationPath);
                                }
                            }
                            else
                            {
                                // Ensure parent directory exists
                                string? parentDir = Path.GetDirectoryName(destinationPath);
                                if (!string.IsNullOrEmpty(parentDir) && !Directory.Exists(parentDir))
                                {
                                    Directory.CreateDirectory(parentDir);
                                }
                                
                                // Extract file
                                entry.ExtractToFile(destinationPath, overwrite: true);
                                System.Diagnostics.Debug.WriteLine($"Extracted: {relativePath}");
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Error extracting {entry.FullName}: {ex.Message}");
                        }
                    }
                }

                File.Delete(tempFilePath);
                System.Diagnostics.Debug.WriteLine($"Extraction complete. Deleted temp file.");
            }
        }

        public static Image GetImage(string fileName)
        {
            string fullPath = Path.Combine(ExtraDir, fileName);

            if (string.IsNullOrWhiteSpace(fileName) || !File.Exists(fullPath))
            {
                // Return a simple blank 100x100 transparent image
                Bitmap fallback = new Bitmap(100, 100);
                using (Graphics g = Graphics.FromImage(fallback))
                {
                    g.Clear(Color.Transparent); // Or any color you like
                }
                return fallback;
            }

            using (Stream stream = new MemoryStream(File.ReadAllBytes(fullPath)))
            {
                return Image.FromStream(stream);
            }
        }

    }
}
