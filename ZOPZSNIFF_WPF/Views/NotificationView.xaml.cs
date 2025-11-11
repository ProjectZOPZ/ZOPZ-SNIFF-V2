using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ZOPZSNIFF_WPF.Views
{
    /// <summary>
    /// Interaction logic for NotificationView.xaml
    /// </summary>
    public partial class NotificationView : UserControl
    {
        public event Action? HideCompleted;

        public NotificationView()
        {
            InitializeComponent();
        }

        public void Show(string message, NotificationType type = NotificationType.Info, int duration = 3000)
        {
            NotificationTextBlock.Text = message;
            
            // Set icon and color based on type
            switch (type)
            {
                case NotificationType.Success:
                    NotificationIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.CheckCircle;
                    NotificationIcon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
                    break;
                case NotificationType.Error:
                    NotificationIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.AlertCircle;
                    NotificationIcon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F44336"));
                    break;
                case NotificationType.Warning:
                    NotificationIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.Alert;
                    NotificationIcon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF9800"));
                    break;
                default:
                    NotificationIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.Information;
                    NotificationIcon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
                    break;
            }

            // Animate in from bottom
            var slideIn = new DoubleAnimation
            {
                From = 100,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var fadeIn = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300)
            };

            var translateTransform = new TranslateTransform();
            RenderTransform = translateTransform;
            Opacity = 0;

            translateTransform.BeginAnimation(TranslateTransform.YProperty, slideIn);
            BeginAnimation(UIElement.OpacityProperty, fadeIn);

            // Auto-hide after duration
            if (duration > 0)
            {
                var timer = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(duration)
                };
                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    Hide();
                };
                timer.Start();
            }
        }

        public void Hide()
        {
            var slideOut = new DoubleAnimation
            {
                From = 0,
                To = 100,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            var fadeOut = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300)
            };

            fadeOut.Completed += (s, e) =>
            {
                HideCompleted?.Invoke();
            };

            if (RenderTransform is TranslateTransform transform)
            {
                transform.BeginAnimation(TranslateTransform.YProperty, slideOut);
            }
            BeginAnimation(UIElement.OpacityProperty, fadeOut);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Hide();
        }
    }

    public enum NotificationType
    {
        Info,
        Success,
        Warning,
        Error
    }
}

