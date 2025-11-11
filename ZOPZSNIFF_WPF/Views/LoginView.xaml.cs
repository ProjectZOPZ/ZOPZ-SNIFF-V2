using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ZOPZSNIFF_WPF.ViewModels;

namespace ZOPZSNIFF_WPF.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
            DataContext = new LoginViewModel();
            ((LoginViewModel)DataContext).LoginSuccessful += () => 
            {
                var mainWindow = Application.Current.MainWindow as MainWindow;
                mainWindow?.NavigateToMainMenu();
            };
            Loaded += LoginView_Loaded;
        }

        private void LoginView_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= LoginView_Loaded;
            LoadBackgroundImage();
            
            // Auto-fill password if RememberMe is enabled
            if (DataContext is LoginViewModel vm && !string.IsNullOrEmpty(vm.Password))
            {
                PasswordBox.Password = vm.Password;
            }
        }

        private void LoadBackgroundImage()
        {
            try
            {
                var settingsPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings", "background.txt");
                if (System.IO.File.Exists(settingsPath))
                {
                    var imagePath = System.IO.File.ReadAllText(settingsPath).Trim();
                    if (!string.IsNullOrWhiteSpace(imagePath) && System.IO.File.Exists(imagePath))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();

                        if (BackgroundImageBrush != null && MainGrid != null)
                        {
                            BackgroundImageBrush.ImageSource = bitmap;
                            // Restore ImageBrush as background when image is loaded
                            MainGrid.Background = BackgroundImageBrush;
                        }
                    }
                    else
                    {
                        // Clear background image if path is empty or file doesn't exist
                        if (BackgroundImageBrush != null)
                        {
                            BackgroundImageBrush.ImageSource = null;
                        }
                        // Set background to static dark color when no image
                        if (MainGrid != null)
                        {
                            MainGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E"));
                        }
                    }
                }
                else
                {
                    // Clear background image if settings file doesn't exist
                    if (BackgroundImageBrush != null)
                    {
                        BackgroundImageBrush.ImageSource = null;
                    }
                    // Set background to static dark color when no image
                    if (MainGrid != null)
                    {
                        MainGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E"));
                    }
                }
            }
            catch (Exception ex)
            {
                // Silently fail - background image is optional
                System.Diagnostics.Debug.WriteLine($"Failed to load background image: {ex.Message}");
                // Set background to static dark color on error
                if (MainGrid != null)
                {
                    MainGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E"));
                }
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm && sender is PasswordBox passwordBox)
            {
                vm.Password = passwordBox.Password;
            }
        }
    }
}

