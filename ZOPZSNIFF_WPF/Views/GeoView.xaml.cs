using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ZOPZSNIFF_WPF.ViewModels;

namespace ZOPZSNIFF_WPF.Views
{
    public partial class GeoView : Window
    {
        public GeoView()
        {
            InitializeComponent();
            DataContext = new GeoViewModel();
            StateChanged += GeoView_StateChanged;
        }

        private void IpTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is GeoViewModel vm)
            {
                vm.IpLookupCommand.Execute(null);
                e.Handled = true;
            }
        }

        private void UsernameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is GeoViewModel vm)
            {
                vm.UsernameLookupCommand.Execute(null);
                e.Handled = true;
            }
        }

        private void CombinedTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is GeoViewModel vm)
            {
                vm.CombinedLookupCommand.Execute(null);
                e.Handled = true;
            }
        }

        private void DomainTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is GeoViewModel vm)
            {
                // Domain lookup functionality can be added later
                e.Handled = true;
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void WindowButtonsCanvas_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var position = e.GetPosition(this);
            
            // Check if click is in the button area (top right, 70px from right for all 3 buttons)
            if (position.Y <= 34 && position.X >= ActualWidth - 70)
            {
                // Determine which button was clicked
                // Buttons are 20px wide, positioned at: Close (0), Maximize (25), Minimize (50) from right
                if (position.X >= ActualWidth - 70 && position.X < ActualWidth - 50)
                {
                    // Minimize button (Right 50, Width 20)
                    WindowState = WindowState.Minimized;
                    e.Handled = true;
                }
                else if (position.X >= ActualWidth - 45 && position.X < ActualWidth - 25)
                {
                    // Maximize button (Right 25, Width 20)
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
                else if (position.X >= ActualWidth - 20)
                {
                    // Close button (Right 0, Width 20)
                    Close();
                    e.Handled = true;
                }
            }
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

        private void GeoView_StateChanged(object sender, EventArgs e)
        {
            if (MaximizeIcon != null)
            {
                MaximizeIcon.Text = WindowState == WindowState.Maximized ? "❐" : "☐";
            }
        }
    }
}

