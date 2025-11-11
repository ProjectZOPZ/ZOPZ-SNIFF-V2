using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ZOPZ_Panel
{
    /// <summary>
    /// Interaction logic for LoginView.xaml
    /// </summary>
    public partial class LoginView : UserControl
    {
        private readonly HttpClient _httpClient;
        private readonly string _settingsFilePath;
        public event EventHandler<LoginSuccessEventArgs> LoginSuccess;
        public event EventHandler SkipLogin;

        public LoginView()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);

            // Set settings file path in AppData
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appDataPath, "ZOPZ Panel");
            Directory.CreateDirectory(appFolder);
            _settingsFilePath = Path.Combine(appFolder, "settings.json");

            // Load saved credentials if Remember Me was checked
            Loaded += LoginView_Loaded;
        }

        private void LoginView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSavedCredentials();
            
            // Check if auto-login is enabled - just skip login, don't use credentials
            var settings = SettingsView.LoadSettings();
            if (settings.AutoLogin)
            {
                // Auto-skip login after a short delay
                Task.Delay(500).ContinueWith(_ =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        SkipLogin?.Invoke(this, EventArgs.Empty);
                    });
                });
            }
        }

        private void LoadSavedCredentials()
        {
            try
            {
                if (File.Exists(_settingsFilePath))
                {
                    var jsonContent = File.ReadAllText(_settingsFilePath);
                    var settings = JsonSerializer.Deserialize<AppSettings>(jsonContent);
                    
                    if (settings != null && settings.RememberMe)
                    {
                        UsernameTextBox.Text = settings.Username ?? string.Empty;
                        RememberMeCheckBox.IsChecked = settings.RememberMe;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading saved credentials: {ex.Message}");
            }
        }

        private void UsernameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                PasswordBox.Focus();
            }
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                LoginButton_Click(sender, e);
            }
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameTextBox.Text.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Please enter your username");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Please enter your password");
                return;
            }

            await AttemptLogin(username, password, RememberMeCheckBox.IsChecked == true);
        }

        private async Task AttemptLogin(string username, string password, bool rememberMe)
        {
            try
            {
                LoginButton.IsEnabled = false;
                LoginButton.Content = "Signing in...";
                HideError();

                // Validate credentials using plan API
                var apiUrl = $"http://45.156.87.169:8043/plan?username={Uri.EscapeDataString(username)}&password={Uri.EscapeDataString(password)}";
                var response = await _httpClient.GetAsync(apiUrl);

                // If 404 or not success, credentials are invalid
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound || !response.IsSuccessStatusCode)
                {
                    ShowError("Invalid username or password");
                    LoginButton.IsEnabled = true;
                    LoginButton.Content = "Sign In";
                    return;
                }

                // Success - parse response to verify
                var jsonContent = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var apiResponse = JsonSerializer.Deserialize<PlanApiResponse>(jsonContent, options);

                if (apiResponse?.Success == true)
                {
                    // Save credentials if Remember Me is checked
                    if (rememberMe)
                    {
                        SaveCredentials(username, password, true);
                    }
                    else
                    {
                        // Clear saved credentials if Remember Me is unchecked
                        SaveCredentials(string.Empty, string.Empty, false);
                    }

                    // Trigger login success event
                    LoginSuccess?.Invoke(this, new LoginSuccessEventArgs
                    {
                        Username = username,
                        Password = password
                    });
                }
                else
                {
                    ShowError("Invalid username or password");
                    LoginButton.IsEnabled = true;
                    LoginButton.Content = "Sign In";
                }
            }
            catch (HttpRequestException ex)
            {
                ShowError("Network error. Please check your connection.");
                System.Diagnostics.Debug.WriteLine($"Network error: {ex.Message}");
                LoginButton.IsEnabled = true;
                LoginButton.Content = "Sign In";
            }
            catch (Exception ex)
            {
                ShowError("An error occurred during login");
                System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
                LoginButton.IsEnabled = true;
                LoginButton.Content = "Sign In";
            }
        }

        private void SaveCredentials(string username, string password, bool rememberMe)
        {
            try
            {
                var settings = new AppSettings
                {
                    Username = rememberMe ? username : string.Empty,
                    Password = rememberMe ? password : string.Empty,
                    RememberMe = rememberMe
                };

                // Load existing settings to preserve other values
                if (File.Exists(_settingsFilePath))
                {
                    var existingJson = File.ReadAllText(_settingsFilePath);
                    var existingSettings = JsonSerializer.Deserialize<AppSettings>(existingJson);
                    if (existingSettings != null)
                    {
                        settings.BackgroundColor = existingSettings.BackgroundColor;
                        settings.BackgroundImagePath = existingSettings.BackgroundImagePath;
                        settings.BackgroundImageOpacity = existingSettings.BackgroundImageOpacity;
                        settings.DataGridBackgroundColor = existingSettings.DataGridBackgroundColor;
                        settings.AutoLogin = existingSettings.AutoLogin;
                    }
                }

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                var jsonContent = JsonSerializer.Serialize(settings, options);
                File.WriteAllText(_settingsFilePath, jsonContent);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving credentials: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            ErrorMessageTextBlock.Text = message;
            ErrorMessageTextBlock.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            ErrorMessageTextBlock.Text = string.Empty;
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;
        }

        private void SkipLoginButton_Click(object sender, RoutedEventArgs e)
        {
            SkipLogin?.Invoke(this, EventArgs.Empty);
        }
    }

    public class LoginSuccessEventArgs : EventArgs
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

