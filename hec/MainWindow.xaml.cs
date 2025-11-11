using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ZOPZ_Panel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly AttackHubView _attackHubView;
        public readonly SettingsView _settingsView;
        private readonly EnemyLogsView _enemyLogsView;
        private readonly ProfileView _profileView;
        private readonly DashboardView _dashboardView;
        private readonly LoginView _loginView;
        private readonly ToolHubView _toolHubView;
        private bool _isLoggedIn = false;

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;
        private const int HT_BOTTOMRIGHT = 17;

        public MainWindow()
        {
            InitializeComponent();
            _attackHubView = new AttackHubView();
            _settingsView = new SettingsView();
            _enemyLogsView = new EnemyLogsView();
            _profileView = new ProfileView();
            _dashboardView = new DashboardView();
            _loginView = new LoginView();
            _toolHubView = new ToolHubView();
            
            // Subscribe to login success event
            _loginView.LoginSuccess += LoginView_LoginSuccess;
            _loginView.SkipLogin += LoginView_SkipLogin;
            
            // Subscribe to settings saved event
            _settingsView.SettingsSaved += SettingsView_SettingsSaved;
            
            // Set initial content after window is loaded
            Loaded += MainWindow_Loaded;
            
            // Apply appearance settings
            ApplyAppearanceSettings();
        }

        private async void SettingsView_SettingsSaved(object sender, EventArgs e)
        {
            ApplyAppearanceSettings();
            UpdateRoleLabel(); // This will also update the profile image
            
            // Refresh plan stats in AttackHubView if it's currently displayed
            if (MainContent?.Content == _attackHubView)
            {
                await _attackHubView.RefreshPlanStats();
            }
            
            // Refresh dashboard if it's currently displayed
            if (MainContent?.Content == _dashboardView)
            {
                _dashboardView.RefreshDashboard();
            }
        }

        private void UpdateRoleLabel()
        {
            try
            {
                var settings = SettingsView.LoadSettings();
                var username = settings.Username?.Trim() ?? string.Empty;
                var usernameLower = username.ToLower();
                
                if (UsernameTextBlock != null)
                {
                    UsernameTextBlock.Text = string.IsNullOrWhiteSpace(username) ? "User" : username;
                }
                
                if (RoleTextBlock != null)
                {
                    RoleTextBlock.Text = usernameLower == "root" ? "Owner" : "User";
                }

                // Update profile image
                LoadProfileImage(settings.ProfileImagePath ?? string.Empty);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating role label: {ex.Message}");
                if (UsernameTextBlock != null)
                {
                    UsernameTextBlock.Text = "User";
                }
                if (RoleTextBlock != null)
                {
                    RoleTextBlock.Text = "User";
                }
            }
        }

        private void LoadProfileImage(string imagePath)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                    bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    
                    if (ProfileImageSidebar != null)
                    {
                        ProfileImageSidebar.Source = bitmap;
                        if (ProfileImageBorder != null)
                        {
                            ProfileImageBorder.Background = Brushes.Transparent;
                        }
                    }
                }
                else
                {
                    if (ProfileImageSidebar != null)
                    {
                        ProfileImageSidebar.Source = null;
                    }
                    if (ProfileImageBorder != null)
                    {
                        ProfileImageBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A1A"));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading profile image: {ex.Message}");
                if (ProfileImageSidebar != null)
                {
                    ProfileImageSidebar.Source = null;
                }
                if (ProfileImageBorder != null)
                {
                    ProfileImageBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A1A"));
                }
            }
        }

        private void ApplyAppearanceSettings()
        {
            try
            {
                var settings = SettingsView.LoadSettings();
                
                // Apply background color
                if (!string.IsNullOrWhiteSpace(settings.BackgroundColor))
                {
                    try
                    {
                        var color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(settings.BackgroundColor);
                        var brush = new System.Windows.Media.SolidColorBrush(color);
                        MainBorder.Background = brush;
                    }
                    catch
                    {
                        // Invalid color, use default
                        MainBorder.Background = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#0F0F0F"));
                    }
                }
                else
                {
                    // Default color
                    MainBorder.Background = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#0F0F0F"));
                }

                // Apply background image (as overlay)
                if (!string.IsNullOrWhiteSpace(settings.BackgroundImagePath) && File.Exists(settings.BackgroundImagePath))
                {
                    try
                    {
                        var imageBrush = new System.Windows.Media.ImageBrush
                        {
                            ImageSource = new System.Windows.Media.Imaging.BitmapImage(new Uri(settings.BackgroundImagePath, UriKind.Absolute)),
                            Stretch = System.Windows.Media.Stretch.UniformToFill
                        };
                        BackgroundImageBorder.Background = imageBrush;
                        BackgroundImageBorder.Opacity = 1.0; // Full opacity for background image
                        BackgroundImageBorder.Visibility = Visibility.Visible;
                        
                        // Make panels semi-transparent based on image opacity setting
                        // Higher opacity value = more transparent panels (so image shows through more)
                        // Convert opacity slider value (0-100) to panel opacity (1.0 to 0.4)
                        // At 0% image opacity: panels at 100% opacity (fully opaque)
                        // At 100% image opacity: panels at 40% opacity (transparent enough to see image)
                        double panelOpacity = 1.0 - (settings.BackgroundImageOpacity / 100.0 * 0.6); // Range: 1.0 to 0.4
                        
                        // Find sidebar and content area borders and make them transparent
                        var sidebarBorder = FindName("SidebarBorder") as System.Windows.Controls.Border;
                        if (sidebarBorder != null)
                        {
                            sidebarBorder.Opacity = panelOpacity;
                        }
                        
                        var contentAreaBorder = FindName("ContentAreaBorder") as System.Windows.Controls.Border;
                        if (contentAreaBorder != null)
                        {
                            contentAreaBorder.Opacity = panelOpacity;
                        }
                    }
                    catch
                    {
                        // Error loading image, hide overlay
                        BackgroundImageBorder.Visibility = Visibility.Collapsed;
                        // Reset panel opacity to full
                        var sidebarBorder = FindName("SidebarBorder") as System.Windows.Controls.Border;
                        if (sidebarBorder != null) sidebarBorder.Opacity = 1.0;
                        var contentAreaBorder = FindName("ContentAreaBorder") as System.Windows.Controls.Border;
                        if (contentAreaBorder != null) contentAreaBorder.Opacity = 1.0;
                    }
                }
                else
                {
                    BackgroundImageBorder.Visibility = Visibility.Collapsed;
                    // Reset panel opacity to full when no image
                    var sidebarBorder = FindName("SidebarBorder") as System.Windows.Controls.Border;
                    if (sidebarBorder != null) sidebarBorder.Opacity = 1.0;
                    var contentAreaBorder = FindName("ContentAreaBorder") as System.Windows.Controls.Border;
                    if (contentAreaBorder != null) contentAreaBorder.Opacity = 1.0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error applying appearance settings: {ex.Message}");
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Show login screen first
            if (LoginContent != null)
            {
                LoginContent.Content = _loginView;
            }
            
            // Hide main content initially
            if (MainGrid != null)
            {
                MainGrid.Visibility = Visibility.Collapsed;
            }
        }

        private void LoginView_LoginSuccess(object sender, LoginSuccessEventArgs e)
        {
            _isLoggedIn = true;
            
            // Hide login overlay
            if (LoginOverlay != null)
            {
                LoginOverlay.Visibility = Visibility.Collapsed;
            }
            
            // Show main content
            if (MainGrid != null)
            {
                MainGrid.Visibility = Visibility.Visible;
            }
            
            if (MainContent != null)
            {
                MainContent.Content = _dashboardView;
                _dashboardView.RefreshDashboard();
            }
            
            // Update window title
            UpdateWindowTitle("Dashboard");
            
            // Update role label
            UpdateRoleLabel();
            
            // Show notification
            ShowNotification("Login successful!", NotificationType.Success);
        }

        private void LoginView_SkipLogin(object sender, EventArgs e)
        {
            _isLoggedIn = true;
            
            // Hide login overlay
            if (LoginOverlay != null)
            {
                LoginOverlay.Visibility = Visibility.Collapsed;
            }
            
            // Show main content
            if (MainGrid != null)
            {
                MainGrid.Visibility = Visibility.Visible;
            }
            
            if (MainContent != null)
            {
                MainContent.Content = _dashboardView;
                _dashboardView.RefreshDashboard();
            }
            
            // Update window title
            UpdateWindowTitle("Dashboard");
            
            // Update role label
            UpdateRoleLabel();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                ReleaseCapture();
                SendMessage(new System.Windows.Interop.WindowInteropHelper(this).Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
            }
            else
            {
                WindowState = WindowState.Maximized;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ResizeGrip_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ReleaseCapture();
            SendMessage(new System.Windows.Interop.WindowInteropHelper(this).Handle, WM_NCLBUTTONDOWN, HT_BOTTOMRIGHT, 0);
        }

        private void MenuListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MenuListBox.SelectedItem is ListBoxItem selectedItem)
            {
                var tag = selectedItem.Tag?.ToString();

                // Handle navigation based on tag
                switch (tag)
                {
                    case "Dashboard":
                        ShowDashboard();
                        break;
                    case "AttackHub":
                        ShowAttackHub();
                        break;
                    case "EnemyLogs":
                        ShowEnemyLogs();
                        break;
                    case "ToolHub":
                        ShowToolHub();
                        break;
                    case "Profile":
                        ShowProfile();
                        break;
                    case "Settings":
                        ShowSettings();
                        break;
                }
            }
        }

        private void UpdateWindowTitle(string hubName)
        {
            Title = $"ZOPZ Panel | {hubName}";
            if (TitleTextBlock != null)
            {
                TitleTextBlock.Text = $"ZOPZ Panel | {hubName}";
            }
        }

        private void ShowDashboard()
        {
            if (MainContent == null) return;
            MainContent.Content = _dashboardView;
            _dashboardView.RefreshDashboard();
            UpdateWindowTitle("Dashboard");
        }

        private void ShowAttackHub()
        {
            if (MainContent == null) return;
            MainContent.Content = _attackHubView;
            UpdateWindowTitle("Attack Hub");
        }

        private void ShowEnemyLogs()
        {
            if (MainContent == null) return;
            MainContent.Content = _enemyLogsView;
            UpdateWindowTitle("Enemy Logs");
        }

        private void ShowToolHub()
        {
            if (MainContent == null) return;
            MainContent.Content = _toolHubView;
            UpdateWindowTitle("Tool Hub");
        }

        private void ShowProfile()
        {
            if (MainContent == null) return;
            MainContent.Content = _profileView;
            UpdateWindowTitle("Profile");
        }

        private void ShowSettings()
        {
            if (MainContent == null) return;
            MainContent.Content = _settingsView;
            UpdateWindowTitle("Settings");
        }

        public void ShowNotification(string message, NotificationType type = NotificationType.Info, int duration = 3000)
        {
            if (NotificationContainer == null) return;

            var notification = new NotificationView();
            NotificationContainer.Children.Add(notification);

            // Position notification - stack from bottom
            var existingCount = NotificationContainer.Children.Count - 1;
            Canvas.SetRight(notification, 0);
            Canvas.SetBottom(notification, existingCount * 70);

            notification.Show(message, type, duration);
            
            // Remove notification when it hides
            notification.HideCompleted += () =>
            {
                NotificationContainer.Children.Remove(notification);
                // Reposition remaining notifications
                for (int i = 0; i < NotificationContainer.Children.Count; i++)
                {
                    if (NotificationContainer.Children[i] is NotificationView n)
                    {
                        Canvas.SetBottom(n, i * 70);
                    }
                }
            };
        }
    }

    // Data model for attack log entries
    public class AttackLogEntry
    {
        public string IpAddress { get; set; } = string.Empty;
        public string Port { get; set; } = string.Empty;
        public int Time { get; set; } = 0;
        public string Method { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string DateTimeSent { get; set; } = string.Empty;
    }
}
