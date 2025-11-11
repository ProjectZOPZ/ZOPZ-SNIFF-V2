using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ZOPZ_SNIFF.Auth;
using ZOPZ_SNIFF.Config;
using ZOPZ_SNIFF.Config.Configs;
using ZOPZ_SNIFF.Forms;
using ZOPZ_SNIFF.Json.Auth;
using ZOPZ_SNIFF.Json.Sniffer;
using ZOPZ_SNIFF.UserControls;

namespace ZOPZ_SNIFF.Menus
{
    [Obfuscation(Exclude = true)]
    public partial class SettingsMenu : Form
    {
        private UserInfo userInfo = Configuration.UserInfoConfig!;
        private DateTime _lastChangeTime = DateTime.MinValue;
        private ChatClient chatClient { get; set; }
        public SettingsMenu()
        {
            InitializeComponent();
            Program.api?.LoadLableDatas();
            chatClient = new ChatClient(Program.api?.data?.message!);
            /* chatClient.OnConnected += () => //This isnt being called by Socket.io idk why
             {
                 Invoke(() => ChatClient_OnConnected);
             };*/
            chatClient.OnDisconnected += () =>
            {
                Invoke(() => ChatClient_OnDisconnected);
            };
            chatClient.OnMessageReceived += (m) =>
            {
                Invoke(() => ChatClient_OnMessageReceived(m));
            };
            chatClient.OnMessagesReceived += (ms) =>
            {
                Invoke(() => ChatClient_OnMessagesReceived(ms));
            };
        }


        private void ChatClient_OnDisconnected()
        {
            MessageAlert.Show("Alert", "Disconnected");
        }


        private void ChatClient_OnMessagesReceived(IEnumerable<ChatMessage> messages)
        {
            // Clear old messages
            chatPanel.Controls.Clear();

            // Add messages in chronological order (oldest first)
            foreach (var msg in messages)
            {
                AddMessage(msg);
            }
        }


        private void ChatClient_OnMessageReceived(ChatMessage msg)
        {
            AddMessage(msg);
        }

        private void AddMessage(ChatMessage msg)
        {
            // Create the message control
            var messageControl = new UserSentmessage(msg.Poster, msg.Message);

            // Add to chat panel
            chatPanel.Controls.Add(messageControl);

            // Scroll to the newest message
            chatPanel.ScrollControlIntoView(messageControl);
        }

        private async void SettingsMenu_Load(object sender, EventArgs e)
        {
            this.Text = string.Empty;
            this.ControlBox = false;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            FilterManager.Load();   // must be called first
            LoadFiltersUI();
            label12.Text = "Username: " + userInfo.Username;
            guna2CheckBox2.Checked = userInfo.ShowDiscordRPC;
            guna2CheckBox1.Checked = userInfo.AutoLogin;
            label15.Text = $"Last Login: {DateTime.Now:MMM/dd/20yy}";
            label13.Text = $"App Version: 5.0.0.0";
            label9.Text = $"Total Clients: {Program.api.statistics?.TotalUserCount}";
            label11.Text = $"Total With Plan: {Program.api.statistics?.ProgramStatistics?.Zopzsniff?.UserCount}";
            LoadGameFilters();
            Loadlogs();
            await chatClient.Connect();
            await chatClient.JoinRoom("zopzsniff");
        }

        private void Loadlogs()
        {
            if (Program.api.Labels != null)
            {
                DataTable dataTable = CreateDataTableFromLabels(Program.api.Labels);
                PopulateDataGridView(dataTable);
                guna2TextBox1_TextChanged(null, null);
            }
        }

        private void PopulateDataGridView(DataTable dataTable)
        {
            dataGridView1.DataSource = dataTable;
            dataGridView1.Columns[0].HeaderText = "ID";
            dataGridView1.Columns[1].HeaderText = "Label";
            dataGridView1.Columns[2].HeaderText = "IP Address";
        }

        private DataTable CreateDataTableFromLabels(List<LabelData> labels)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Label");
            dataTable.Columns.Add("IP Address");
            for (int i = 0; i < labels.Count; i++)
            {
                dataTable.Rows.Add([i + 1, labels[i].Name, labels[i].Value]);
            }
            return dataTable;
        }

        private void LoadGameFilters()
        {
            IOrderedEnumerable<Filter>? filters = Program.api?.Filters?.OrderByDescending(x => x.Name);
            if (filters != null)
            {
                foreach (Filter? filter in filters)
                {
                    ZOPZ_SNIFF.UserControls.FilterDisplay filterDisplay = new ZOPZ_SNIFF.UserControls.FilterDisplay(filter.Name, filter.Type, filter.Platform);
                    FilterDisplayPanel.Controls.Add(filterDisplay);
                }
            }
        }

        private async void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            try
            {
                await chatClient.Disconnect();
            }
            finally
            {
                Hide();
            }
        }

        private void guna2TextBox1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void FilterRows(string filterText)
        {
            List<LabelData> filteredEntries = new List<LabelData>();
            if (Program.api.Labels is not null)
            {
                foreach (LabelData label in Program.api.Labels)
                {
                    if (label is null || label.Name is null) continue;
                    if (label.Name.ToLower().Contains(filterText))
                    {
                        filteredEntries.Add(label);
                    }
                }
            }
            DataTable filteredDataTable = CreateDataTableFromLabels(filteredEntries);
            PopulateDataGridView(filteredDataTable);
        }

        private async void guna2TextBox1_TextChanged(object? sender, EventArgs? e)
        {
            _lastChangeTime = DateTime.Now;
            await Task.Delay(200);
            if (!(_lastChangeTime.AddMilliseconds(150.0) > DateTime.Now))
            {
                FilterRows(guna2TextBox1.Text.ToLower());
            }
        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (userInfo != null)
            {
                userInfo.AutoLogin = guna2CheckBox1.Checked;
                Configuration.SaveConfiguration(userInfo);
            }
        }

        private void guna2CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (userInfo != null)
            {
                userInfo.ShowDiscordRPC = guna2CheckBox2.Checked;
                Configuration.SaveConfiguration(userInfo);
            }
        }

        private void guna2TabControl1_TabIndexChanged(object sender, EventArgs e)
        {
            LoadGameFilters();
        }

        private void Messageboxtb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (Messageboxtb.Text.Length > 10000000)
                    MessageAlert.Show("Alert", "Your message exceeds the 10000000 character limit. Please shorten it");
                else
                {
                    chatClient.SendMessage(Messageboxtb.Text);
                    Messageboxtb.Text = string.Empty;
                }
            }
        }

        private void guna2ControlBox3_Click(object sender, EventArgs e)
        {

        }

        private void copyTooClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                if (selectedRow.Cells.Count >= 3)
                {
                    string cell1 = selectedRow.Cells[1]?.Value?.ToString() ?? "";
                    string cell2 = selectedRow.Cells[2]?.Value?.ToString() ?? "";
                    Clipboard.SetText($"{cell1} {cell2}");
                }
                else
                {
                    MessageAlert.Show("Alert", "Selected row does not contain enough cells to copy.");
                }
            }
            else
            {
                MessageAlert.Show("Alert", "No row selected. Please select a row to copy.");
            }

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                if (selectedRow.Cells.Count >= 3)
                {
                    string cell1 = selectedRow.Cells[1]?.Value?.ToString() ?? "";
                    string cell2 = selectedRow.Cells[2]?.Value?.ToString() ?? "";
                    Clipboard.SetText($"{cell1} {cell2}");
                }
                else
                {
                    MessageAlert.Show("Alert", "Selected row does not contain enough cells to copy.");
                }
            }
            else
            {
                MessageAlert.Show("Alert", "No row selected. Please select a row to copy.");
            }
        }

        private void clearAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            MessageAlert.Show("Alert", "Rows Have Been Cleared");
        }
        private void LoadFiltersUI()
        {
            portsPanel.Controls.Clear();
            foreach (var port in FilterManager.BlockedPorts)
                portsPanel.Controls.Add(CreateChip(port.ToString(), () =>
                {
                    FilterManager.RemovePort(port);
                    LoadFiltersUI();
                }));

            ispsPanel.Controls.Clear();
            foreach (var isp in FilterManager.BlockedISPs)
                ispsPanel.Controls.Add(CreateChip(isp, () =>
                {
                    FilterManager.RemoveISP(isp);
                    LoadFiltersUI();
                }));
        }
        private Control CreateChip(string text, Action removeAction)
        {
            // Main panel
            var panel = new Panel
            {
                Size = new Size(150, 50),
                BackColor = Color.FromArgb(10, 10, 10),
                Margin = new Padding(5),
                Padding = new Padding(8),
                BorderStyle = BorderStyle.None
            };

            // Label for text
            var label = new  System.Windows.Forms.Label
            {
                Text = text,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Size = new Size(panel.Width - 30, panel.Height),
                Location = new Point(0, 0)
            };

            var btn = new Button
            {
                Text = "×",
                Size = new Size(24, 24),
                BackColor = Color.FromArgb(10, 10, 10),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(panel.Width - 24 - 2, (panel.Height - 24) / 2)
            };
            btn.FlatAppearance.BorderSize = 0;

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(30, 30, 30);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(10, 10, 10);

            btn.Click += (s, e) => removeAction();

            panel.Controls.Add(label);
            panel.Controls.Add(btn);

            panel.Paint += (s, e) =>
            {
                System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
                int radius = 15;
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
                path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);
                path.CloseAllFigures();
                panel.Region = new Region(path);
            };

            return panel;
        }


        private void clearSelectedRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells.Count > 0)
            {
                DataGridViewRow? selectedRow = dataGridView1.SelectedCells[0].OwningRow;
                if (selectedRow != null)
                {
                    dataGridView1.Rows.Remove(selectedRow);
                    dataGridView1.Refresh();
                }
            }
            else
                MessageAlert.Show("Alert", "Please select a valid row from the DataGridView.");
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddLabelForm())
            {
                // Center the form over the main form
                addForm.StartPosition = FormStartPosition.Manual;
                addForm.Location = new Point(
                    this.Location.X + (this.Width - addForm.Width) / 2,
                    this.Location.Y + (this.Height - addForm.Height) / 2
                );

                if (addForm.ShowDialog(this) == DialogResult.OK)
                {
                    // Create new label
                    LabelData label = new LabelData
                    {
                        Name = addForm.LabelName,
                        Value = addForm.IPAddress
                    };

                    Program.api.CreateLableData(label);
                    Program.api.Labels?.Add(label);

                    // Optional: refresh DataGridView
                    guna2TextBox1_TextChanged(null, null);
                }
            }
        }

        private void PortFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (ushort.TryParse(PortFilter.Text.Trim(), out ushort port))
                    FilterManager.AddPort(port);

                PortFilter.Clear();
                LoadFiltersUI();

                e.Handled = true;
                e.SuppressKeyPress = true; // prevents "ding" sound on Enter
            }
        }

        private void ISPFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string isp = ISPFilter.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(isp))
                    FilterManager.AddISP(isp);

                ISPFilter.Clear();
                LoadFiltersUI();

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}
