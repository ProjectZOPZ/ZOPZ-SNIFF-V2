using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace ZOPZ_Panel
{
    /// <summary>
    /// Interaction logic for SettingsView.xaml
    /// </summary>
    public partial class SettingsView : UserControl
    {
        private readonly string _settingsFilePath;
        private readonly HttpClient _httpClient;
        private string _currentProfileImagePath = string.Empty;

        public SettingsView()
        {
            InitializeComponent();
            
            // Set settings file path in AppData
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appDataPath, "ZOPZ Panel");
            Directory.CreateDirectory(appFolder);
            _settingsFilePath = Path.Combine(appFolder, "settings.json");

            // Initialize HttpClient
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);

            // Load settings on load
            Loaded += SettingsView_Loaded;
        }

        private async void SettingsView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSettingsIntoUI();
            await LoadPlanStats();
        }

        private void LoadSettingsIntoUI()
        {
            try
            {
                if (File.Exists(_settingsFilePath))
                {
                    var jsonContent = File.ReadAllText(_settingsFilePath);
                    var settings = JsonSerializer.Deserialize<AppSettings>(jsonContent);
                    
                    if (settings != null)
                    {
                        UsernameTextBox.Text = settings.Username ?? string.Empty;
                        PasswordBox.Password = settings.Password ?? string.Empty;
                        AutoLoginCheckBox.IsChecked = settings.AutoLogin;
                        BackgroundColorTextBox.Text = settings.BackgroundColor ?? "#0F0F0F";
                        BackgroundImagePathTextBox.Text = settings.BackgroundImagePath ?? string.Empty;
                        DataGridBackgroundColorTextBox.Text = settings.DataGridBackgroundColor ?? "#141414";
                        
                        // Load profile image
                        LoadProfileImage(settings.ProfileImagePath ?? string.Empty);
                        
                        // Set opacity slider value
                        if (OpacitySlider != null)
                        {
                            OpacitySlider.Value = settings.BackgroundImageOpacity;
                        }
                        UpdateOpacityText();
                        
                        // Update color previews
                        UpdateColorPreview();
                        UpdateDataGridColorPreview();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading settings: {ex.Message}");
            }
        }

        private void UpdateColorPreview()
        {
            try
            {
                if (ColorPreviewBorder == null || BackgroundColorTextBox == null)
                    return;

                var colorText = BackgroundColorTextBox.Text.Trim();
                if (!string.IsNullOrWhiteSpace(colorText))
                {
                    var color = (Color)ColorConverter.ConvertFromString(colorText);
                    ColorPreviewBorder.Background = new SolidColorBrush(color);
                }
            }
            catch
            {
                // Invalid color, use default
                if (ColorPreviewBorder != null)
                {
                    ColorPreviewBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F0F0F"));
                }
            }
        }

        private void UpdateDataGridColorPreview()
        {
            try
            {
                if (DataGridColorPreviewBorder == null || DataGridBackgroundColorTextBox == null)
                    return;

                var colorText = DataGridBackgroundColorTextBox.Text.Trim();
                if (!string.IsNullOrWhiteSpace(colorText))
                {
                    var color = (Color)ColorConverter.ConvertFromString(colorText);
                    DataGridColorPreviewBorder.Background = new SolidColorBrush(color);
                }
            }
            catch
            {
                // Invalid color, use default
                if (DataGridColorPreviewBorder != null)
                {
                    DataGridColorPreviewBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#141414"));
                }
            }
        }

        private void DataGridBackgroundColorTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateDataGridColorPreview();
        }

        private void BrowseImageButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*",
                Title = "Select Background Image"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                BackgroundImagePathTextBox.Text = openFileDialog.FileName;
            }
        }

        private void ClearImageButton_Click(object sender, RoutedEventArgs e)
        {
            BackgroundImagePathTextBox.Text = string.Empty;
        }

        private void BrowseProfileImageButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*",
                Title = "Select Profile Image"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                LoadProfileImage(openFileDialog.FileName);
            }
        }

        private void ClearProfileImageButton_Click(object sender, RoutedEventArgs e)
        {
            LoadProfileImage(string.Empty);
        }

        private void LoadProfileImage(string imagePath)
        {
            try
            {
                _currentProfileImagePath = imagePath ?? string.Empty;
                
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    
                    ProfileImage.Source = bitmap;
                    ProfileImageBorder.Background = Brushes.Transparent;
                }
                else
                {
                    ProfileImage.Source = null;
                    ProfileImageBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A1A"));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading profile image: {ex.Message}");
                ProfileImage.Source = null;
                ProfileImageBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A1A"));
            }
        }

        private void OpacitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateOpacityText();
            
            // Apply opacity changes in real-time
            if (SettingsSaved != null)
            {
                // Trigger settings save to apply opacity immediately
                var settings = new AppSettings
                {
                    Username = UsernameTextBox.Text,
                    Password = PasswordBox.Password,
                    AutoLogin = AutoLoginCheckBox.IsChecked == true,
                    ProfileImagePath = _currentProfileImagePath,
                    BackgroundColor = BackgroundColorTextBox.Text,
                    BackgroundImagePath = BackgroundImagePathTextBox.Text,
                    BackgroundImageOpacity = OpacitySlider != null ? (int)OpacitySlider.Value : 30,
                    DataGridBackgroundColor = DataGridBackgroundColorTextBox.Text
                };
                
                // Save to file
                try
                {
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    var jsonContent = JsonSerializer.Serialize(settings, options);
                    File.WriteAllText(_settingsFilePath, jsonContent);
                    
                    // Notify MainWindow to update appearance
                    SettingsSaved?.Invoke(this, EventArgs.Empty);
                }
                catch
                {
                    // Ignore errors during real-time updates
                }
            }
        }

        private void UpdateOpacityText()
        {
            if (OpacityValueTextBlock != null && OpacitySlider != null)
            {
                OpacityValueTextBlock.Text = $"{(int)OpacitySlider.Value}%";
            }
        }

        private async void SaveSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate color
                var colorText = BackgroundColorTextBox.Text.Trim();
                try
                {
                    ColorConverter.ConvertFromString(colorText);
                }
                catch
                {
                    ShowNotification("Invalid color format. Please use hex format (e.g., #0F0F0F)", NotificationType.Warning);
                    return;
                }

                // Validate DataGrid color
                var dataGridColorText = DataGridBackgroundColorTextBox.Text.Trim();
                try
                {
                    ColorConverter.ConvertFromString(dataGridColorText);
                }
                catch
                {
                    ShowNotification("Invalid DataGrid color format. Please use hex format (e.g., #141414)", NotificationType.Warning);
                    return;
                }

                var settings = new AppSettings
                {
                    Username = UsernameTextBox.Text,
                    Password = PasswordBox.Password,
                    AutoLogin = AutoLoginCheckBox.IsChecked == true,
                    ProfileImagePath = _currentProfileImagePath,
                    BackgroundColor = colorText,
                    BackgroundImagePath = BackgroundImagePathTextBox.Text,
                    BackgroundImageOpacity = OpacitySlider != null ? (int)OpacitySlider.Value : 30,
                    DataGridBackgroundColor = dataGridColorText
                };

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                var jsonContent = JsonSerializer.Serialize(settings, options);
                File.WriteAllText(_settingsFilePath, jsonContent);

                // Notify MainWindow to update appearance
                SettingsSaved?.Invoke(this, EventArgs.Empty);
                
                // Notify EnemyLogsView to update DataGrid background
                DataGridBackgroundChanged?.Invoke(this, EventArgs.Empty);

                // Refresh plan stats after saving credentials
                await LoadPlanStats();

                ShowNotification("Settings saved successfully!", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"Error saving settings: {ex.Message}", NotificationType.Error);
            }
        }

        public event EventHandler SettingsSaved;
        public event EventHandler DataGridBackgroundChanged;

        private void ShowNotification(string message, NotificationType type = NotificationType.Info)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.ShowNotification(message, type);
            }
        }

        private void BackgroundColorTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateColorPreview();
        }

        private async Task LoadPlanStats()
        {
            try
            {
                var settings = LoadSettings();
                if (string.IsNullOrWhiteSpace(settings.Username) || string.IsNullOrWhiteSpace(settings.Password))
                {
                    // Don't show error, just leave stats as "-"
                    return;
                }

                var apiUrl = $"http://45.156.87.169:8043/plan?username={Uri.EscapeDataString(settings.Username)}&password={Uri.EscapeDataString(settings.Password)}";
                var response = await _httpClient.GetAsync(apiUrl);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var apiResponse = JsonSerializer.Deserialize<PlanApiResponse>(jsonContent, options);

                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        // Update UI on UI thread
                        await Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            if (PlanUsernameTextBlock != null)
                                PlanUsernameTextBlock.Text = apiResponse.Data.Username ?? "-";
                            
                            if (PlanExpiryTextBlock != null)
                                PlanExpiryTextBlock.Text = apiResponse.Data.Expiry ?? "-";
                            
                            if (PlanMaxTimeTextBlock != null)
                                PlanMaxTimeTextBlock.Text = apiResponse.Data.MaxTime.ToString();
                            
                            if (PlanConcurrentsTextBlock != null)
                                PlanConcurrentsTextBlock.Text = apiResponse.Data.Concurrents.ToString();
                            
                            if (PlanVipTextBlock != null)
                                PlanVipTextBlock.Text = apiResponse.Data.Vip ? "Yes" : "No";
                            
                            if (PlanAdminTextBlock != null)
                                PlanAdminTextBlock.Text = apiResponse.Data.Admin ? "Yes" : "No";
                            
                            if (PlanResellerTextBlock != null)
                                PlanResellerTextBlock.Text = apiResponse.Data.Reseller ? "Yes" : "No";
                            
                            if (PlanApiTextBlock != null)
                                PlanApiTextBlock.Text = apiResponse.Data.Api ? "Yes" : "No";
                            
                            if (PlanSpambypassTextBlock != null)
                                PlanSpambypassTextBlock.Text = apiResponse.Data.Spambypass ? "Yes" : "No";
                            
                            if (PlanBlacklistbypassTextBlock != null)
                                PlanBlacklistbypassTextBlock.Text = apiResponse.Data.Blacklistbypass ? "Yes" : "No";
                            
                            if (PlanHomeholderTextBlock != null)
                                PlanHomeholderTextBlock.Text = apiResponse.Data.Homeholder ? "Yes" : "No";
                            
                            if (PlanBotnetTextBlock != null)
                                PlanBotnetTextBlock.Text = apiResponse.Data.Botnet ? "Yes" : "No";
                            
                            if (PlanSelectedThemeTextBlock != null)
                                PlanSelectedThemeTextBlock.Text = apiResponse.Data.SelectedTheme ?? "-";
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading plan stats: {ex.Message}");
            }
        }

        public static AppSettings LoadSettings()
        {
            try
            {
                var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var appFolder = Path.Combine(appDataPath, "ZOPZ Panel");
                var settingsFilePath = Path.Combine(appFolder, "settings.json");

                if (File.Exists(settingsFilePath))
                {
                    var jsonContent = File.ReadAllText(settingsFilePath);
                    return JsonSerializer.Deserialize<AppSettings>(jsonContent) ?? new AppSettings();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading settings: {ex.Message}");
            }
            return new AppSettings();
        }
    }

    // Settings model
    public class AppSettings
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; } = false;
        public bool AutoLogin { get; set; } = false;
        public string ProfileImagePath { get; set; } = string.Empty;
        public string BackgroundColor { get; set; } = "#0F0F0F";
        public string BackgroundImagePath { get; set; } = string.Empty;
        public int BackgroundImageOpacity { get; set; } = 30;
        public string DataGridBackgroundColor { get; set; } = "#141414";
    }
}

