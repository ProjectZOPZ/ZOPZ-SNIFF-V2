using System.Windows;
using ZOPZSNIFF_WPF.Views;

namespace ZOPZSNIFF_WPF.Helpers
{
    public static class NotificationHelper
    {
        public static void ShowNotification(string message, NotificationType type = NotificationType.Info, int duration = 3000)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var mainWindow = Application.Current.MainWindow as MainWindow;
                mainWindow?.ShowNotification(message, type, duration);
            });
        }
    }
}

