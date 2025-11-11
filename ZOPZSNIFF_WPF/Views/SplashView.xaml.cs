using System.Windows;
using System.Windows.Controls;
using ZOPZSNIFF_WPF.ViewModels;

namespace ZOPZSNIFF_WPF.Views
{
    public partial class SplashView : UserControl
    {
        private SplashViewModel? viewModel;

        public SplashView()
        {
            InitializeComponent();
            viewModel = new SplashViewModel();
            DataContext = viewModel;
            viewModel.SplashComplete += ViewModel_SplashComplete;
        }

        private void ViewModel_SplashComplete()
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                var userInfo = ZOPZ_SNIFF.Config.Configuration.UserInfoConfig;
                if (userInfo != null && userInfo.AutoLogin && 
                    !string.IsNullOrEmpty(userInfo.Username) && 
                    !string.IsNullOrEmpty(userInfo.Password))
                {
                    mainWindow.NavigateToMainMenu();
                }
                else
                {
                    mainWindow.NavigateToLogin();
                }
            }
        }

        private void UserControl_Unloaded(object sender, System.Windows.RoutedEventArgs e)
        {
            viewModel?.Cleanup();
        }
    }
}

