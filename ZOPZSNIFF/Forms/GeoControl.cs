using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZOPZ_SNIFF.Forms
{
    public partial class GeoControl : UserControl
    {
        private FlowLayoutPanel panel;

        public GeoControl()
        {
            this.Dock = DockStyle.Top; // ✅ allows stacking vertically
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,             // ✅ so it expands vertically
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = false,               // ✅ no scrollbars
                AutoSize = true,                  // ✅ grows automatically
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(5),
                BackColor = Color.FromArgb(20, 20, 20)
            };

            this.Controls.Add(panel);

            // Make the control itself also auto-size
            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        }

        public void AddData(string label, string value)
        {
            // A single “card” for one line of data
            Panel card = new Panel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(3, 3, 3, 6),
                Padding = new Padding(8),
                BackColor = Color.FromArgb(35, 35, 35),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblName = new Label
            {
                Text = label + ":",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = true
            };
            card.Controls.Add(lblName);

            Label lblValue = new Label
            {
                Text = string.IsNullOrWhiteSpace(value) ? "N/A" : value,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(lblName.Left, lblName.Bottom + 2)
            };
            card.Controls.Add(lblValue);

            panel.Controls.Add(card);

            // expand height dynamically
            this.Height = panel.PreferredSize.Height + 10;
        }

        public void ClearData()
        {
            panel.Controls.Clear();
            this.Height = panel.PreferredSize.Height + 10;
        }
    }
}
