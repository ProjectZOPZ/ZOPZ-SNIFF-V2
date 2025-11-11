using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Shell;
using ZOPZSNIFF_WPF.Views;
using ZOPZSNIFF_WPF.ViewModels;
using ZOPZ_SNIFF.Config;

namespace ZOPZSNIFF_WPF
{
    public partial class MainWindow : Window
    {
        private const int WM_NCHITTEST = 0x0084;
        private const int HTCLIENT = 1;
        private const int HTCAPTION = 2;


        public MainWindow()
        {
            InitializeComponent();
            Configuration.LoadConfigurations();
            NavigateToSplash();
            StateChanged += MainWindow_StateChanged;
            SourceInitialized += MainWindow_SourceInitialized;
        }

        private void MainWindow_SourceInitialized(object sender, EventArgs e)
        {
            var helper = new WindowInteropHelper(this);
            var source = HwndSource.FromHwnd(helper.Handle);
            source?.AddHook(WndProc);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_NCHITTEST)
            {
                var x = (short)(lParam.ToInt32() & 0xFFFF);
                var y = (short)(lParam.ToInt32() >> 16);
                var screenPoint = new Point(x, y);
                var windowPoint = PointFromScreen(screenPoint);

                // Check if click is in the button area (top right, 70px from right for all 3 buttons)
                if (windowPoint.Y >= 0 && windowPoint.Y <= 34 && windowPoint.X >= ActualWidth - 70)
                {
                    handled = true;
                    return new IntPtr(HTCLIENT); // Return HTCLIENT so WindowChrome doesn't treat it as caption
                }
            }
            return IntPtr.Zero;
        }

        public void NavigateToSplash()
        {
            ContentArea.Content = new SplashView();
        }

        public void NavigateToLogin()
        {
            ContentArea.Content = new LoginView();
        }

        public void NavigateToMainMenu()
        {
            ContentArea.Content = new MainMenuView();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void MinimizeButton_Click(object sender, MouseButtonEventArgs e)
        {
            WindowState = WindowState.Minimized;
            e.Handled = true;
        }

        private void MaximizeButton_Click(object sender, MouseButtonEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
            }
            else
            {
                WindowState = WindowState.Maximized;
            }
            e.Handled = true;
        }

        private void CloseButton_Click(object sender, MouseButtonEventArgs e)
        {
            Close();
            e.Handled = true;
        }

        private void WindowButton_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(51, 255, 255, 255)); // #33FFFFFF
            }
        }

        private void WindowButton_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = System.Windows.Media.Brushes.Transparent;
            }
        }

        private void CloseButton_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(255, 232, 17, 35)); // #E81123
            }
        }

        private void CloseButton_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = System.Windows.Media.Brushes.Transparent;
            }
        }

        private void MainWindow_StateChanged(object sender, EventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                MaximizeIcon.Text = "❐"; // Restore icon (two overlapping squares)
            }
            else
            {
                MaximizeIcon.Text = "□"; // Maximize icon (single square)
            }
        }

        public void ShowNotification(string message, NotificationType type = NotificationType.Info, int duration = 3000)
        {
            if (NotificationContainer == null) return;

            Application.Current.Dispatcher.Invoke(() =>
            {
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
            });
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_BOTTOMRIGHT = 17;

        private void ResizeGrip_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ReleaseCapture();
            var helper = new WindowInteropHelper(this);
            SendMessage(helper.Handle, WM_NCLBUTTONDOWN, HT_BOTTOMRIGHT, 0);
        }
    }
}
