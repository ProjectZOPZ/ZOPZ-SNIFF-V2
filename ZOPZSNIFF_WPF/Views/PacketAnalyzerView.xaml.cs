using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PacketDotNet;
using ZOPZSNIFF_WPF.ViewModels;

namespace ZOPZSNIFF_WPF.Views
{
    public partial class PacketAnalyzerView : UserControl
    {
        public PacketAnalyzerView()
        {
            InitializeComponent();
        }

        public PacketAnalyzerView(List<Packet> packets) : this()
        {
            DataContext = new PacketAnalyzerViewModel(packets);
        }

        private void TreeViewItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is TreeViewItem item && item.DataContext is PacketTreeNode node && !string.IsNullOrEmpty(node.Value))
            {
                Clipboard.SetText(node.Value);
            }
        }

        private void PreviousButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is PacketAnalyzerViewModel vm && vm.PreviousPacketCommand.CanExecute(null))
            {
                vm.PreviousPacketCommand.Execute(null);
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is PacketAnalyzerViewModel vm && vm.NextPacketCommand.CanExecute(null))
            {
                vm.NextPacketCommand.Execute(null);
            }
        }

        private void CopyPayload_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.PacketAnalyzerViewModel vm)
            {
                System.Windows.Clipboard.SetText(vm.HexContent);
                Helpers.NotificationHelper.ShowNotification("Payload copied to clipboard!", Views.NotificationType.Success);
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

        private void MinimizeButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Window parentWindow = Window.GetWindow(this);
            if (parentWindow != null)
            {
                parentWindow.WindowState = WindowState.Minimized;
            }
        }

        private void MaximizeButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Window parentWindow = Window.GetWindow(this);
            if (parentWindow != null)
            {
                if (parentWindow.WindowState == WindowState.Maximized)
                {
                    parentWindow.WindowState = WindowState.Normal;
                    MaximizeIcon.Text = "☐";
                }
                else
                {
                    parentWindow.WindowState = WindowState.Maximized;
                    MaximizeIcon.Text = "❐";
                }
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

        private void CloseButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Window parentWindow = Window.GetWindow(this);
            if (parentWindow != null)
            {
                parentWindow.Close();
            }
        }
    }
}

