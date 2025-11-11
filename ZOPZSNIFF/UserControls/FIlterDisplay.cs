using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ZOPZ_SNIFF.Config;
using ZOPZ_SNIFF.Config.Configs;

namespace ZOPZ_SNIFF.UserControls
{
    public partial class FilterDisplay : UserControl
    {
        private string? _filterName;
        private Sniffer? Sniffer = Configuration.SnifferConfig;

        // Modern colors and fonts
        private static class Styles
        {
            public static readonly Color Disabled = Color.FromArgb(20, 20, 20);
            public static readonly Color Enabled = Color.FromArgb(0, 150, 255);
            public static readonly Color Hover = Color.FromArgb(35, 35, 35);
            public static readonly Font NameFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            public static readonly Font TypeFont = new Font("Segoe UI", 9F, FontStyle.Regular);
            public static readonly Font ConsoleFont = new Font("Segoe UI", 9F, FontStyle.Italic);
        }

        // UI controls
        private Label NameLbl;
        private Label TypeLbl;
        private Label ConsoleLbl;
        private CheckBox ToggleCheck;
        private TableLayoutPanel layout;

        public string FilterName
        {
            get => _filterName ?? "";
            set
            {
                _filterName = value;
                NameLbl.Text = value;
                UpdateToggleState();
            }
        }

        public string FilterType
        {
            get => TypeLbl.Text;
            set => TypeLbl.Text = value;
        }

        public string FilterConsole
        {
            get => ConsoleLbl.Text;
            set => ConsoleLbl.Text = value;
        }

        public FilterDisplay(string? name, string? type, string? console)
        {
            SetupUI(); // Use custom method instead of InitializeComponent()

            FilterName = name ?? "";
            FilterType = type ?? "";
            FilterConsole = console ?? "";

            UpdateToggleState();
        }

        private void SetupUI()
        {
            this.Size = new Size(680, 51);
            this.BackColor = Styles.Disabled;
            this.Cursor = Cursors.Hand;

            // Labels
            NameLbl = new Label()
            {
                AutoSize = false,
                Font = Styles.NameFont,
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            TypeLbl = new Label()
            {
                AutoSize = false,
                Font = Styles.TypeFont,
                ForeColor = Color.LightGray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            ConsoleLbl = new Label()
            {
                AutoSize = false,
                Font = Styles.ConsoleFont,
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Toggle checkbox (modern flat)
            ToggleCheck = new CheckBox()
            {
                Appearance = Appearance.Normal,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Dock = DockStyle.Fill
            };
            ToggleCheck.FlatAppearance.BorderSize = 1;
            ToggleCheck.CheckedChanged += ToggleCheck_CheckedChanged;

            // Table layout for responsive design
            layout = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F)); // Name
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F)); // Type
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F)); // Console
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F)); // Toggle
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            layout.Controls.Add(NameLbl, 0, 0);
            layout.Controls.Add(TypeLbl, 1, 0);
            layout.Controls.Add(ConsoleLbl, 2, 0);
            layout.Controls.Add(ToggleCheck, 3, 0);

            this.Controls.Add(layout);

            // Click event for entire control
            AttachClickEvents(this);

            // Hover effect
            this.MouseEnter += (s, e) => { if (!IsFilterEnabled()) this.BackColor = Styles.Hover; };
            this.MouseLeave += (s, e) => UpdateToggleState();

            // Rounded corners
            this.Resize += (s, e) => ApplyRoundedCorners();
        }

        private void AttachClickEvents(Control parent)
        {
            parent.Click += (s, e) =>
            {
                // Only toggle if not clicking directly on checkbox
                if (!ToggleCheck.Bounds.Contains(this.PointToClient(Cursor.Position)))
                    ToggleCheck.Checked = !ToggleCheck.Checked;
            };

            foreach (Control ctl in parent.Controls)
            {
                AttachClickEvents(ctl);
            }
        }

        private bool IsFilterEnabled()
        {
            return Sniffer?.EnabledFilters?.Contains(_filterName) == true;
        }

        private void ToggleCheck_CheckedChanged(object? sender, EventArgs e)
        {
            if (Sniffer?.EnabledFilters == null || string.IsNullOrEmpty(_filterName)) return;

            if (ToggleCheck.Checked)
            {
                if (!Sniffer.EnabledFilters.Contains(_filterName))
                    Sniffer.EnabledFilters.Add(_filterName);
            }
            else
            {
                Sniffer.EnabledFilters.Remove(_filterName);
            }

            Configuration.SaveConfiguration(Sniffer);
            UpdateToggleState();
        }

        private void UpdateToggleState()
        {
            if (IsFilterEnabled())
            {
                BackColor = Styles.Enabled;
                ToggleCheck.Checked = true;
            }
            else
            {
                BackColor = Styles.Disabled;
                ToggleCheck.Checked = false;
            }
        }

        private void ApplyRoundedCorners()
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                int radius = 12;
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90);
                path.AddArc(0, this.Height - radius, radius, radius, 90, 90);
                path.CloseAllFigures();
                this.Region = new Region(path);
            }
        }
    }
}
