using System.Data;
using System.Threading.Tasks;
using System.Windows;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZ_SNIFF.Config;
using ZOPZ_SNIFF.Config.Configs;
using ZOPZ_SNIFF.Utils;

namespace ZOPZSNIFF_WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Check for updates in the background (non-blocking)
            // This will check for updates and prompt user if available
            _ = Task.Run(async () =>
            {
                try
                {
                    // Wait a bit to let the UI load first
                    await Task.Delay(2000);
                    await UpdateService.CheckAndInstallUpdateAsync(silent: false);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error checking for updates: {ex.Message}");
                }
            });

            // Ensure Extra directory exists before anything else loads
            // This downloads Extra.zip if the directory doesn't exist
            FileHandler.CheckDirectories();
            
            // Initialize localization
            var userInfo = ZOPZ_SNIFF.Config.Configuration.UserInfoConfig;
            if (userInfo != null && !string.IsNullOrEmpty(userInfo.Language))
            {
                LocalizationHelper.Instance.CurrentLanguage = userInfo.Language;
            }
            
            var mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }

}
