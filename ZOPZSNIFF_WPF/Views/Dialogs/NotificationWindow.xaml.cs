using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using ZOPZSNIFF_WPF.Views;

namespace ZOPZSNIFF_WPF.Views.Dialogs
{
    public partial class NotificationWindow : Window, INotifyPropertyChanged
    {
        private string _message = string.Empty;
        private DispatcherTimer? _autoCloseTimer;

        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }

        public NotificationWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        public void Show(string message, NotificationType type = NotificationType.Info, int duration = 4000)
        {
            Message = message;
            SetNotificationType(type);
            
            // Auto-close after duration
            if (_autoCloseTimer != null)
            {
                _autoCloseTimer.Stop();
            }
            
            _autoCloseTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(duration)
            };
            _autoCloseTimer.Tick += (s, args) =>
            {
                _autoCloseTimer?.Stop();
                Close();
            };
            
            Show();
            _autoCloseTimer.Start();
        }

        private void SetNotificationType(NotificationType type)
        {
            switch (type)
            {
                case NotificationType.Success:
                    IconBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
                    IconPackIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.CheckCircle;
                    break;
                case NotificationType.Error:
                    IconBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F44336"));
                    IconPackIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.AlertCircle;
                    break;
                case NotificationType.Warning:
                    IconBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF9800"));
                    IconPackIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.Alert;
                    break;
                default: // Info
                    IconBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
                    IconPackIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.Information;
                    break;
            }
        }

        public void SetMessage(string message)
        {
            Message = message;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            PositionNotification();
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            // Reposition after content is rendered to ensure correct size
            PositionNotification();
        }

        private void PositionNotification()
        {
            // Position at bottom right edge of main application window
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null)
            {
                // Position relative to main window's bottom right corner
                Left = mainWindow.Left + mainWindow.Width - ActualWidth - 8;
                Top = mainWindow.Top + mainWindow.Height - ActualHeight - 8;
            }
            else
            {
                // Fallback to screen positioning if main window not available
                var workingArea = SystemParameters.WorkArea;
                Left = workingArea.Right - ActualWidth - 20;
                Top = workingArea.Bottom - ActualHeight - 20;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            _autoCloseTimer?.Stop();
            Close();
        }
    }
}

