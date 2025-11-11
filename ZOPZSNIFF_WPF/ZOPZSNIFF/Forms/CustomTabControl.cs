using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace ZOPZ_SNIFF.Forms
{
    public partial class CustomTabControl : UserControl
    {
        private Panel headerPanel;
        private Panel contentPanel;
        private FlowLayoutPanel tabButtonPanel;
        private Panel underlinePanel;
        private Dictionary<string, Control> tabContents;
        private Dictionary<string, Button> tabButtons;

        // For smooth underline animation
        private System.Windows.Forms.Timer underlineTimer;
        private int targetLeft;
        private int targetWidth;

        public CustomTabControl()
        {
            tabContents = new Dictionary<string, Control>();
            tabButtons = new Dictionary<string, Button>();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Main Control
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.Padding = new Padding(10);
            this.MinimumSize = new Size(600, 400);

            // Header Panel
            headerPanel = new Panel
            {
                Height = 50,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(25, 25, 25)
            };

            // Tab Button Panel
            tabButtonPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(25, 25, 25),
                AutoSize = true,
                WrapContents = false,
            };
            headerPanel.Controls.Add(tabButtonPanel);

            // Underline Panel
            underlinePanel = new Panel
            {
                Height = 3,
                BackColor = Color.FromArgb(0, 120, 215),
                Visible = false
            };
            headerPanel.Controls.Add(underlinePanel);
            underlinePanel.BringToFront();

            // Content Panel
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(35, 35, 35),
                Margin = new Padding(0)
            };

            this.Controls.Add(contentPanel);
            this.Controls.Add(headerPanel);

            // Timer for smooth underline animation
            underlineTimer = new System.Windows.Forms.Timer { Interval = 10 };
            underlineTimer.Tick += UnderlineTimer_Tick;
        }

        public void AddTab(string tabName, Control control, bool autoShow = false)
        {
            if (tabContents.ContainsKey(tabName)) return;

            tabContents[tabName] = control;

            // Create modern rounded button
            Button tabButton = new Button
            {
                Text = tabName,
                Size = new Size(130, 35),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(10, 10, 10),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatAppearance =
    {
        BorderSize = 0,
        MouseOverBackColor = Color.FromArgb(50, 50, 50),
        MouseDownBackColor = Color.FromArgb(0, 120, 215)
    },
                Margin = new Padding(0, -10, 0, 0) // <-- move up by 2 pixels
            };

            tabButton.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, tabButton.Width, tabButton.Height, 15, 15));
            tabButton.Click += (s, e) => SwitchTab(tabName);

            tabButtonPanel.Controls.Add(tabButton);
            tabButtons[tabName] = tabButton;

            if (autoShow || tabContents.Count == 1)
                SwitchTab(tabName);
        }
        private void SwitchTab(string tabName)
        {
            if (!tabButtons.ContainsKey(tabName)) return;

            // Update button colors
            foreach (var kvp in tabButtons)
                kvp.Value.ForeColor = kvp.Key == tabName ? Color.White : Color.White;

            // Target underline position and width based on the active button
            Button activeButton = tabButtons[tabName];
            targetLeft = activeButton.Left;
            targetWidth = activeButton.Width;

            // Directly below the active button
            underlinePanel.Top = activeButton.Bottom - underlinePanel.Height;

            underlinePanel.Visible = true;
            underlineTimer.Start();

            // Switch content
            contentPanel.Controls.Clear();
            Control content = tabContents[tabName];
            content.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(content);
        }


        private void UnderlineTimer_Tick(object sender, EventArgs e)
        {
            // Smooth movement
            int speed = 8;

            // Left position
            if (underlinePanel.Left != targetLeft)
            {
                int diff = targetLeft - underlinePanel.Left;
                underlinePanel.Left += Math.Abs(diff) < speed ? diff : Math.Sign(diff) * speed;
            }

            // Width
            if (underlinePanel.Width != targetWidth)
            {
                int diff = targetWidth - underlinePanel.Width;
                underlinePanel.Width += Math.Abs(diff) < speed ? diff : Math.Sign(diff) * speed;
            }

            if (underlinePanel.Left == targetLeft && underlinePanel.Width == targetWidth)
                underlineTimer.Stop();
        }

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse
        );
    }
}
