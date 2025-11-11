using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;
using Guna.UI2.WinForms.Suite;
using System.ComponentModel;
using System.Drawing.Text;

namespace ZOPZ_SNIFF.Menus
{
    partial class Xboxpartyoptions
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;
        private Panel panel1;
        private Guna2ControlBox guna2ControlBox3;
        private Guna2ControlBox guna2ControlBox2;
        private Guna2ControlBox guna2ControlBox1;
        private Label label1;
        private Guna2ContextMenuStrip guna2ContextMenuStrip1;
        private ToolStripMenuItem copyTooClipboardToolStripMenuItem;
        private ToolStripMenuItem copyEntireRowToolStripMenuItem;
        private ToolStripMenuItem clearAllToolStripMenuItem;
        private ToolStripMenuItem clearSelectedRowToolStripMenuItem;
        private ToolStripMenuItem pingCellToolStripMenuItem;
        private Guna2VScrollBar guna2vScrollBar1;
        private Guna2DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private ToolStripMenuItem openPartyToolStripMenuItem;
        private ToolStripMenuItem closePartyToolStripMenuItem;
        private ToolStripMenuItem partyStatusToolStripMenuItem;
        private ToolStripMenuItem crashPartyHostToolStripMenuItem;
        private ToolStripMenuItem massReportToolStripMenuItem;
        private ToolStripMenuItem grabMyPartyToolStripMenuItem;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            CustomizableEdges customizableEdges1 = new CustomizableEdges();
            CustomizableEdges customizableEdges2 = new CustomizableEdges();
            CustomizableEdges customizableEdges3 = new CustomizableEdges();
            CustomizableEdges customizableEdges4 = new CustomizableEdges();
            CustomizableEdges customizableEdges5 = new CustomizableEdges();
            CustomizableEdges customizableEdges6 = new CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Xboxpartyoptions));
            panel1 = new Panel();
            guna2ControlBox3 = new Guna2ControlBox();
            guna2ControlBox2 = new Guna2ControlBox();
            guna2ControlBox1 = new Guna2ControlBox();
            label1 = new Label();
            guna2ContextMenuStrip1 = new Guna2ContextMenuStrip();
            copyTooClipboardToolStripMenuItem = new ToolStripMenuItem();
            copyEntireRowToolStripMenuItem = new ToolStripMenuItem();
            clearSelectedRowToolStripMenuItem = new ToolStripMenuItem();
            grabMyPartyToolStripMenuItem = new ToolStripMenuItem();
            openPartyToolStripMenuItem = new ToolStripMenuItem();
            closePartyToolStripMenuItem = new ToolStripMenuItem();
            partyStatusToolStripMenuItem = new ToolStripMenuItem();
            crashPartyHostToolStripMenuItem = new ToolStripMenuItem();
            clearAllToolStripMenuItem = new ToolStripMenuItem();
            pingCellToolStripMenuItem = new ToolStripMenuItem();
            massReportToolStripMenuItem = new ToolStripMenuItem();
            spoofHostKickToolStripMenuItem = new ToolStripMenuItem();
            iPSniffToolStripMenuItem = new ToolStripMenuItem();
            linkedAccountsToolStripMenuItem = new ToolStripMenuItem();
            voiceSniffToolStripMenuItem = new ToolStripMenuItem();
            spoofUsernameToolStripMenuItem = new ToolStripMenuItem();
            hijackPartyRequestToolStripMenuItem = new ToolStripMenuItem();
            trackPartyToolStripMenuItem = new ToolStripMenuItem();
            guna2vScrollBar1 = new Guna2VScrollBar();
            dataGridView1 = new Guna2DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            guna2DataGridView1 = new Guna2DataGridView();
            ProfilePic = new DataGridViewImageColumn();
            Gamertag = new DataGridViewTextBoxColumn();
            DisplayName = new DataGridViewTextBoxColumn();
            Xuid = new DataGridViewTextBoxColumn();
            Presence = new DataGridViewTextBoxColumn();
            guna2ContextMenuStrip2 = new Guna2ContextMenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            getFriendsToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripMenuItem();
            toolStripMenuItem7 = new ToolStripMenuItem();
            toolStripMenuItem8 = new ToolStripMenuItem();
            guna2vScrollBar2 = new Guna2VScrollBar();
            panel1.SuspendLayout();
            guna2ContextMenuStrip1.SuspendLayout();
            ((ISupportInitialize)dataGridView1).BeginInit();
            ((ISupportInitialize)guna2DataGridView1).BeginInit();
            guna2ContextMenuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(10, 10, 10);
            panel1.Controls.Add(guna2ControlBox3);
            panel1.Controls.Add(guna2ControlBox2);
            panel1.Controls.Add(guna2ControlBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(787, 34);
            panel1.TabIndex = 9;
            // 
            // guna2ControlBox3
            // 
            guna2ControlBox3.BackColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox3.ControlBoxStyle = ControlBoxStyle.Custom;
            guna2ControlBox3.ControlBoxType = ControlBoxType.MinimizeBox;
            guna2ControlBox3.CustomizableEdges = customizableEdges1;
            guna2ControlBox3.Dock = DockStyle.Right;
            guna2ControlBox3.FillColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox3.IconColor = Color.White;
            guna2ControlBox3.Location = new Point(652, 0);
            guna2ControlBox3.Name = "guna2ControlBox3";
            guna2ControlBox3.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2ControlBox3.Size = new Size(45, 34);
            guna2ControlBox3.TabIndex = 5;
            // 
            // guna2ControlBox2
            // 
            guna2ControlBox2.BackColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox2.ControlBoxStyle = ControlBoxStyle.Custom;
            guna2ControlBox2.ControlBoxType = ControlBoxType.MaximizeBox;
            guna2ControlBox2.CustomizableEdges = customizableEdges3;
            guna2ControlBox2.Dock = DockStyle.Right;
            guna2ControlBox2.FillColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox2.IconColor = Color.White;
            guna2ControlBox2.Location = new Point(697, 0);
            guna2ControlBox2.Name = "guna2ControlBox2";
            guna2ControlBox2.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2ControlBox2.Size = new Size(45, 34);
            guna2ControlBox2.TabIndex = 4;
            // 
            // guna2ControlBox1
            // 
            guna2ControlBox1.BackColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox1.ControlBoxStyle = ControlBoxStyle.Custom;
            guna2ControlBox1.CustomizableEdges = customizableEdges5;
            guna2ControlBox1.Dock = DockStyle.Right;
            guna2ControlBox1.FillColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox1.IconColor = Color.White;
            guna2ControlBox1.Location = new Point(742, 0);
            guna2ControlBox1.Name = "guna2ControlBox1";
            guna2ControlBox1.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2ControlBox1.Size = new Size(45, 34);
            guna2ControlBox1.TabIndex = 3;
            guna2ControlBox1.Click += guna2ControlBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(4, 9);
            label1.Name = "label1";
            label1.Size = new Size(137, 15);
            label1.TabIndex = 2;
            label1.Text = "ZOPZ SNIFF | Xbox Tool";
            // 
            // guna2ContextMenuStrip1
            // 
            guna2ContextMenuStrip1.AllowDrop = true;
            guna2ContextMenuStrip1.BackColor = Color.FromArgb(25, 25, 25);
            guna2ContextMenuStrip1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            guna2ContextMenuStrip1.Items.AddRange(new ToolStripItem[] { copyTooClipboardToolStripMenuItem, copyEntireRowToolStripMenuItem, clearSelectedRowToolStripMenuItem, clearAllToolStripMenuItem, pingCellToolStripMenuItem });
            guna2ContextMenuStrip1.Name = "guna2ContextMenuStrip1";
            guna2ContextMenuStrip1.RenderStyle.ArrowColor = Color.FromArgb(30, 30, 30);
            guna2ContextMenuStrip1.RenderStyle.BorderColor = Color.FromArgb(25, 25, 25);
            guna2ContextMenuStrip1.RenderStyle.ColorTable = null;
            guna2ContextMenuStrip1.RenderStyle.RoundedEdges = false;
            guna2ContextMenuStrip1.RenderStyle.SelectionArrowColor = Color.White;
            guna2ContextMenuStrip1.RenderStyle.SelectionBackColor = Color.FromArgb(30, 30, 30);
            guna2ContextMenuStrip1.RenderStyle.SelectionForeColor = Color.White;
            guna2ContextMenuStrip1.RenderStyle.SeparatorColor = Color.FromArgb(15, 15, 15);
            guna2ContextMenuStrip1.RenderStyle.TextRenderingHint = TextRenderingHint.SystemDefault;
            guna2ContextMenuStrip1.ShowImageMargin = false;
            guna2ContextMenuStrip1.Size = new Size(161, 136);
            guna2ContextMenuStrip1.Opening += guna2ContextMenuStrip1_Opening;
            // 
            // copyTooClipboardToolStripMenuItem
            // 
            copyTooClipboardToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            copyTooClipboardToolStripMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            copyTooClipboardToolStripMenuItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            copyTooClipboardToolStripMenuItem.ForeColor = Color.White;
            copyTooClipboardToolStripMenuItem.Name = "copyTooClipboardToolStripMenuItem";
            copyTooClipboardToolStripMenuItem.Size = new Size(160, 22);
            copyTooClipboardToolStripMenuItem.Text = "Copy To Clipboard";
            copyTooClipboardToolStripMenuItem.TextImageRelation = TextImageRelation.Overlay;
            copyTooClipboardToolStripMenuItem.Click += copyTooClipboardToolStripMenuItem_Click;
            // 
            // copyEntireRowToolStripMenuItem
            // 
            copyEntireRowToolStripMenuItem.ForeColor = Color.White;
            copyEntireRowToolStripMenuItem.Name = "copyEntireRowToolStripMenuItem";
            copyEntireRowToolStripMenuItem.Size = new Size(160, 22);
            copyEntireRowToolStripMenuItem.Text = "Clear All";
            copyEntireRowToolStripMenuItem.Click += copyEntireRowToolStripMenuItem_Click;
            // 
            // clearSelectedRowToolStripMenuItem
            // 
            clearSelectedRowToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { grabMyPartyToolStripMenuItem, openPartyToolStripMenuItem, closePartyToolStripMenuItem, partyStatusToolStripMenuItem, crashPartyHostToolStripMenuItem });
            clearSelectedRowToolStripMenuItem.ForeColor = Color.White;
            clearSelectedRowToolStripMenuItem.Name = "clearSelectedRowToolStripMenuItem";
            clearSelectedRowToolStripMenuItem.Size = new Size(160, 22);
            clearSelectedRowToolStripMenuItem.Text = "Party Options";
            // 
            // grabMyPartyToolStripMenuItem
            // 
            grabMyPartyToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            grabMyPartyToolStripMenuItem.ForeColor = Color.White;
            grabMyPartyToolStripMenuItem.Name = "grabMyPartyToolStripMenuItem";
            grabMyPartyToolStripMenuItem.Size = new Size(180, 22);
            grabMyPartyToolStripMenuItem.Text = "Grab My Party";
            grabMyPartyToolStripMenuItem.Click += grabMyPartyToolStripMenuItem_Click;
            // 
            // openPartyToolStripMenuItem
            // 
            openPartyToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            openPartyToolStripMenuItem.ForeColor = Color.White;
            openPartyToolStripMenuItem.Name = "openPartyToolStripMenuItem";
            openPartyToolStripMenuItem.Size = new Size(180, 22);
            openPartyToolStripMenuItem.Text = "Open Party";
            openPartyToolStripMenuItem.Click += openPartyToolStripMenuItem_Click;
            // 
            // closePartyToolStripMenuItem
            // 
            closePartyToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            closePartyToolStripMenuItem.ForeColor = Color.White;
            closePartyToolStripMenuItem.Name = "closePartyToolStripMenuItem";
            closePartyToolStripMenuItem.Size = new Size(180, 22);
            closePartyToolStripMenuItem.Text = "Close Party";
            closePartyToolStripMenuItem.Click += closePartyToolStripMenuItem_Click;
            // 
            // partyStatusToolStripMenuItem
            // 
            partyStatusToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            partyStatusToolStripMenuItem.ForeColor = Color.White;
            partyStatusToolStripMenuItem.Name = "partyStatusToolStripMenuItem";
            partyStatusToolStripMenuItem.Size = new Size(180, 22);
            partyStatusToolStripMenuItem.Text = "Party Status";
            partyStatusToolStripMenuItem.Click += partyStatusToolStripMenuItem_Click;
            // 
            // crashPartyHostToolStripMenuItem
            // 
            crashPartyHostToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            crashPartyHostToolStripMenuItem.ForeColor = Color.White;
            crashPartyHostToolStripMenuItem.Name = "crashPartyHostToolStripMenuItem";
            crashPartyHostToolStripMenuItem.Size = new Size(180, 22);
            crashPartyHostToolStripMenuItem.Text = "Crash Party Host";
            crashPartyHostToolStripMenuItem.Click += crashPartyHostToolStripMenuItem_Click;
            // 
            // clearAllToolStripMenuItem
            // 
            clearAllToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            clearAllToolStripMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            clearAllToolStripMenuItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            clearAllToolStripMenuItem.ForeColor = Color.White;
            clearAllToolStripMenuItem.Name = "clearAllToolStripMenuItem";
            clearAllToolStripMenuItem.Size = new Size(160, 22);
            clearAllToolStripMenuItem.Text = "Become Unkickable";
            clearAllToolStripMenuItem.Click += clearAllToolStripMenuItem_Click;
            // 
            // pingCellToolStripMenuItem
            // 
            pingCellToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { massReportToolStripMenuItem, spoofHostKickToolStripMenuItem, iPSniffToolStripMenuItem, linkedAccountsToolStripMenuItem, voiceSniffToolStripMenuItem, spoofUsernameToolStripMenuItem, hijackPartyRequestToolStripMenuItem, trackPartyToolStripMenuItem });
            pingCellToolStripMenuItem.ForeColor = Color.White;
            pingCellToolStripMenuItem.Name = "pingCellToolStripMenuItem";
            pingCellToolStripMenuItem.Size = new Size(160, 22);
            pingCellToolStripMenuItem.Text = "Misc Options";
            // 
            // massReportToolStripMenuItem
            // 
            massReportToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            massReportToolStripMenuItem.ForeColor = Color.White;
            massReportToolStripMenuItem.Name = "massReportToolStripMenuItem";
            massReportToolStripMenuItem.Size = new Size(187, 22);
            massReportToolStripMenuItem.Text = "Mass Report";
            massReportToolStripMenuItem.Click += massReportToolStripMenuItem_Click;
            // 
            // spoofHostKickToolStripMenuItem
            // 
            spoofHostKickToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            spoofHostKickToolStripMenuItem.ForeColor = Color.White;
            spoofHostKickToolStripMenuItem.Name = "spoofHostKickToolStripMenuItem";
            spoofHostKickToolStripMenuItem.Size = new Size(187, 22);
            spoofHostKickToolStripMenuItem.Text = "Spoof Host Kick";
            spoofHostKickToolStripMenuItem.Click += spoofHostKickToolStripMenuItem_Click;
            // 
            // iPSniffToolStripMenuItem
            // 
            iPSniffToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            iPSniffToolStripMenuItem.ForeColor = Color.White;
            iPSniffToolStripMenuItem.Name = "iPSniffToolStripMenuItem";
            iPSniffToolStripMenuItem.Size = new Size(187, 22);
            iPSniffToolStripMenuItem.Text = "IP Sniff";
            iPSniffToolStripMenuItem.Click += iPSniffToolStripMenuItem_Click;
            // 
            // linkedAccountsToolStripMenuItem
            // 
            linkedAccountsToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            linkedAccountsToolStripMenuItem.ForeColor = Color.White;
            linkedAccountsToolStripMenuItem.Name = "linkedAccountsToolStripMenuItem";
            linkedAccountsToolStripMenuItem.Size = new Size(187, 22);
            linkedAccountsToolStripMenuItem.Text = "Linked Accounts";
            linkedAccountsToolStripMenuItem.Click += linkedAccountsToolStripMenuItem_Click;
            // 
            // voiceSniffToolStripMenuItem
            // 
            voiceSniffToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            voiceSniffToolStripMenuItem.ForeColor = Color.White;
            voiceSniffToolStripMenuItem.Name = "voiceSniffToolStripMenuItem";
            voiceSniffToolStripMenuItem.Size = new Size(187, 22);
            voiceSniffToolStripMenuItem.Text = "Voice Sniff";
            voiceSniffToolStripMenuItem.Click += voiceSniffToolStripMenuItem_Click;
            // 
            // spoofUsernameToolStripMenuItem
            // 
            spoofUsernameToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            spoofUsernameToolStripMenuItem.ForeColor = Color.White;
            spoofUsernameToolStripMenuItem.Name = "spoofUsernameToolStripMenuItem";
            spoofUsernameToolStripMenuItem.Size = new Size(187, 22);
            spoofUsernameToolStripMenuItem.Text = "Spoof username";
            spoofUsernameToolStripMenuItem.Click += spoofUsernameToolStripMenuItem_Click;
            // 
            // hijackPartyRequestToolStripMenuItem
            // 
            hijackPartyRequestToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            hijackPartyRequestToolStripMenuItem.ForeColor = Color.White;
            hijackPartyRequestToolStripMenuItem.Name = "hijackPartyRequestToolStripMenuItem";
            hijackPartyRequestToolStripMenuItem.Size = new Size(187, 22);
            hijackPartyRequestToolStripMenuItem.Text = "hijack Party Request";
            hijackPartyRequestToolStripMenuItem.Click += hijackPartyRequestToolStripMenuItem_Click;
            // 
            // trackPartyToolStripMenuItem
            // 
            trackPartyToolStripMenuItem.BackColor = Color.FromArgb(25, 25, 25);
            trackPartyToolStripMenuItem.ForeColor = Color.White;
            trackPartyToolStripMenuItem.Name = "trackPartyToolStripMenuItem";
            trackPartyToolStripMenuItem.Size = new Size(187, 22);
            trackPartyToolStripMenuItem.Text = "Track Party";
            trackPartyToolStripMenuItem.Click += trackPartyToolStripMenuItem_Click;
            // 
            // guna2vScrollBar1
            // 
            guna2vScrollBar1.BindingContainer = dataGridView1;
            guna2vScrollBar1.FillColor = Color.FromArgb(10, 10, 10);
            guna2vScrollBar1.InUpdate = false;
            guna2vScrollBar1.LargeChange = 10;
            guna2vScrollBar1.Location = new Point(769, 276);
            guna2vScrollBar1.Minimum = 1;
            guna2vScrollBar1.Name = "guna2vScrollBar1";
            guna2vScrollBar1.ScrollbarSize = 18;
            guna2vScrollBar1.Size = new Size(18, 252);
            guna2vScrollBar1.TabIndex = 11;
            guna2vScrollBar1.ThumbColor = Color.FromArgb(25, 25, 25);
            guna2vScrollBar1.ThumbStyle = ThumbStyle.Inset;
            guna2vScrollBar1.Value = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowDrop = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(25, 25, 25);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeight = 30;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dataGridView1.ContextMenuStrip = guna2ContextMenuStrip1;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(25, 25, 25);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.GridColor = Color.FromArgb(25, 25, 25);
            dataGridView1.Location = new Point(0, 276);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.Size = new Size(787, 252);
            dataGridView1.TabIndex = 12;
            dataGridView1.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dataGridView1.ThemeStyle.AlternatingRowsStyle.Font = null;
            dataGridView1.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dataGridView1.ThemeStyle.BackColor = Color.FromArgb(30, 30, 30);
            dataGridView1.ThemeStyle.GridColor = Color.FromArgb(25, 25, 25);
            dataGridView1.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dataGridView1.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView1.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dataGridView1.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dataGridView1.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.ThemeStyle.HeaderStyle.Height = 30;
            dataGridView1.ThemeStyle.ReadOnly = true;
            dataGridView1.ThemeStyle.RowsStyle.BackColor = Color.White;
            dataGridView1.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dataGridView1.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridView1.ThemeStyle.RowsStyle.Height = 35;
            dataGridView1.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridView1.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // Column1
            // 
            Column1.HeaderText = "Gamertag";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Resizable = DataGridViewTriState.False;
            // 
            // Column2
            // 
            Column2.HeaderText = "Role";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Resizable = DataGridViewTriState.False;
            // 
            // Column3
            // 
            Column3.HeaderText = "Xuid";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Resizable = DataGridViewTriState.False;
            // 
            // guna2DataGridView1
            // 
            guna2DataGridView1.AllowDrop = true;
            guna2DataGridView1.AllowUserToAddRows = false;
            guna2DataGridView1.AllowUserToDeleteRows = false;
            guna2DataGridView1.AllowUserToResizeColumns = false;
            guna2DataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(25, 25, 25);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            guna2DataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            guna2DataGridView1.BackgroundColor = Color.FromArgb(30, 30, 30);
            guna2DataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            guna2DataGridView1.ColumnHeadersHeight = 30;
            guna2DataGridView1.Columns.AddRange(new DataGridViewColumn[] { ProfilePic, Gamertag, DisplayName, Xuid, Presence });
            guna2DataGridView1.ContextMenuStrip = guna2ContextMenuStrip2;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(25, 25, 25);
            dataGridViewCellStyle7.SelectionForeColor = Color.White;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            guna2DataGridView1.DefaultCellStyle = dataGridViewCellStyle7;
            guna2DataGridView1.Dock = DockStyle.Bottom;
            guna2DataGridView1.GridColor = Color.FromArgb(25, 25, 25);
            guna2DataGridView1.Location = new Point(0, 40);
            guna2DataGridView1.Name = "guna2DataGridView1";
            guna2DataGridView1.ReadOnly = true;
            guna2DataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle8.SelectionForeColor = Color.White;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            guna2DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            guna2DataGridView1.RowHeadersVisible = false;
            guna2DataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            guna2DataGridView1.RowTemplate.Height = 35;
            guna2DataGridView1.Size = new Size(787, 236);
            guna2DataGridView1.TabIndex = 13;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.Font = null;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            guna2DataGridView1.ThemeStyle.BackColor = Color.FromArgb(30, 30, 30);
            guna2DataGridView1.ThemeStyle.GridColor = Color.FromArgb(25, 25, 25);
            guna2DataGridView1.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            guna2DataGridView1.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.Single;
            guna2DataGridView1.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            guna2DataGridView1.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            guna2DataGridView1.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            guna2DataGridView1.ThemeStyle.HeaderStyle.Height = 30;
            guna2DataGridView1.ThemeStyle.ReadOnly = true;
            guna2DataGridView1.ThemeStyle.RowsStyle.BackColor = Color.White;
            guna2DataGridView1.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            guna2DataGridView1.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            guna2DataGridView1.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            guna2DataGridView1.ThemeStyle.RowsStyle.Height = 35;
            guna2DataGridView1.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            guna2DataGridView1.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // ProfilePic
            // 
            ProfilePic.FillWeight = 30F;
            ProfilePic.HeaderText = "";
            ProfilePic.ImageLayout = DataGridViewImageCellLayout.Stretch;
            ProfilePic.Name = "ProfilePic";
            ProfilePic.ReadOnly = true;
            ProfilePic.Resizable = DataGridViewTriState.False;
            // 
            // Gamertag
            // 
            Gamertag.HeaderText = "Gamertag";
            Gamertag.Name = "Gamertag";
            Gamertag.ReadOnly = true;
            Gamertag.Resizable = DataGridViewTriState.False;
            Gamertag.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // DisplayName
            // 
            DisplayName.HeaderText = "Display Name";
            DisplayName.Name = "DisplayName";
            DisplayName.ReadOnly = true;
            DisplayName.Resizable = DataGridViewTriState.False;
            DisplayName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // Xuid
            // 
            Xuid.HeaderText = "XUID";
            Xuid.Name = "Xuid";
            Xuid.ReadOnly = true;
            Xuid.Resizable = DataGridViewTriState.False;
            Xuid.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // Presence
            // 
            Presence.HeaderText = "Presence";
            Presence.Name = "Presence";
            Presence.ReadOnly = true;
            Presence.Resizable = DataGridViewTriState.False;
            Presence.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // guna2ContextMenuStrip2
            // 
            guna2ContextMenuStrip2.AllowDrop = true;
            guna2ContextMenuStrip2.BackColor = Color.FromArgb(25, 25, 25);
            guna2ContextMenuStrip2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            guna2ContextMenuStrip2.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, toolStripMenuItem2, getFriendsToolStripMenuItem, toolStripMenuItem3 });
            guna2ContextMenuStrip2.Name = "guna2ContextMenuStrip1";
            guna2ContextMenuStrip2.RenderStyle.ArrowColor = Color.FromArgb(30, 30, 30);
            guna2ContextMenuStrip2.RenderStyle.BorderColor = Color.FromArgb(25, 25, 25);
            guna2ContextMenuStrip2.RenderStyle.ColorTable = null;
            guna2ContextMenuStrip2.RenderStyle.RoundedEdges = false;
            guna2ContextMenuStrip2.RenderStyle.SelectionArrowColor = Color.White;
            guna2ContextMenuStrip2.RenderStyle.SelectionBackColor = Color.FromArgb(30, 30, 30);
            guna2ContextMenuStrip2.RenderStyle.SelectionForeColor = Color.White;
            guna2ContextMenuStrip2.RenderStyle.SeparatorColor = Color.FromArgb(15, 15, 15);
            guna2ContextMenuStrip2.RenderStyle.TextRenderingHint = TextRenderingHint.SystemDefault;
            guna2ContextMenuStrip2.ShowImageMargin = false;
            guna2ContextMenuStrip2.Size = new Size(148, 92);
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.BackColor = Color.FromArgb(25, 25, 25);
            toolStripMenuItem1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripMenuItem1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            toolStripMenuItem1.ForeColor = Color.White;
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(147, 22);
            toolStripMenuItem1.Text = "Copy To Clipboard";
            toolStripMenuItem1.TextImageRelation = TextImageRelation.Overlay;
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.ForeColor = Color.White;
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(147, 22);
            toolStripMenuItem2.Text = "Clear All";
            toolStripMenuItem2.Click += toolStripMenuItem2_Click;
            // 
            // getFriendsToolStripMenuItem
            // 
            getFriendsToolStripMenuItem.ForeColor = Color.White;
            getFriendsToolStripMenuItem.Name = "getFriendsToolStripMenuItem";
            getFriendsToolStripMenuItem.Size = new Size(147, 22);
            getFriendsToolStripMenuItem.Text = "Get Friends";
            getFriendsToolStripMenuItem.Click += getFriendsToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem4, toolStripMenuItem5, toolStripMenuItem6, toolStripMenuItem7, toolStripMenuItem8 });
            toolStripMenuItem3.ForeColor = Color.White;
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(147, 22);
            toolStripMenuItem3.Text = "Party Options";
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.BackColor = Color.FromArgb(25, 25, 25);
            toolStripMenuItem4.ForeColor = Color.White;
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(165, 22);
            toolStripMenuItem4.Text = "Grab My Party";
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.BackColor = Color.FromArgb(25, 25, 25);
            toolStripMenuItem5.ForeColor = Color.White;
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(165, 22);
            toolStripMenuItem5.Text = "Open Party";
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.BackColor = Color.FromArgb(25, 25, 25);
            toolStripMenuItem6.ForeColor = Color.White;
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(165, 22);
            toolStripMenuItem6.Text = "Close Party";
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.BackColor = Color.FromArgb(25, 25, 25);
            toolStripMenuItem7.ForeColor = Color.White;
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.Size = new Size(165, 22);
            toolStripMenuItem7.Text = "Party Status";
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.BackColor = Color.FromArgb(25, 25, 25);
            toolStripMenuItem8.ForeColor = Color.White;
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.Size = new Size(165, 22);
            toolStripMenuItem8.Text = "Crash Party Host";
            // 
            // guna2vScrollBar2
            // 
            guna2vScrollBar2.BindingContainer = guna2DataGridView1;
            guna2vScrollBar2.FillColor = Color.FromArgb(10, 10, 10);
            guna2vScrollBar2.InUpdate = false;
            guna2vScrollBar2.LargeChange = 10;
            guna2vScrollBar2.Location = new Point(769, 40);
            guna2vScrollBar2.Minimum = 1;
            guna2vScrollBar2.Name = "guna2vScrollBar2";
            guna2vScrollBar2.ScrollbarSize = 18;
            guna2vScrollBar2.Size = new Size(18, 236);
            guna2vScrollBar2.TabIndex = 14;
            guna2vScrollBar2.ThumbColor = Color.FromArgb(25, 25, 25);
            guna2vScrollBar2.ThumbStyle = ThumbStyle.Inset;
            guna2vScrollBar2.Value = 1;
            // 
            // Xboxpartyoptions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 25);
            ClientSize = new Size(787, 528);
            Controls.Add(guna2vScrollBar2);
            Controls.Add(guna2vScrollBar1);
            Controls.Add(guna2DataGridView1);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Xboxpartyoptions";
            Text = "ZOPZ SNIFF";
            Load += xboxpartyoptions_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            guna2ContextMenuStrip1.ResumeLayout(false);
            ((ISupportInitialize)dataGridView1).EndInit();
            ((ISupportInitialize)guna2DataGridView1).EndInit();
            guna2ContextMenuStrip2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion


        public class CustomColorTable : ProfessionalColorTable
        {
            public override Color MenuItemSelected
            {
                get => Color.FromArgb(30, 30, 30);
            }

            public override Color MenuItemBorder
            {
                get => Color.FromArgb(30, 30, 30);
            }

            public override Color MenuItemSelectedGradientBegin
            {
                get => Color.FromArgb(30, 30, 30);
            }

            public override Color MenuItemSelectedGradientEnd
            {
                get => Color.FromArgb(30, 30, 30);
            }

            public override Color MenuItemPressedGradientBegin
            {
                get => Color.FromArgb(30, 30, 30);
            }
            public override Color MenuItemPressedGradientEnd
            {
                get => Color.FromArgb(30, 30, 30);
            }
        }
        private ToolStripMenuItem spoofHostKickToolStripMenuItem;
        private ToolStripMenuItem iPSniffToolStripMenuItem;
        private ToolStripMenuItem linkedAccountsToolStripMenuItem;
        private ToolStripMenuItem voiceSniffToolStripMenuItem;
        private ToolStripMenuItem spoofUsernameToolStripMenuItem;
        private ToolStripMenuItem hijackPartyRequestToolStripMenuItem;
        private ToolStripMenuItem trackPartyToolStripMenuItem;
        private Guna2DataGridView guna2DataGridView1;
        private Guna2VScrollBar guna2vScrollBar2;
        private Guna2ContextMenuStrip guna2ContextMenuStrip2;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem getFriendsToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem toolStripMenuItem5;
        private ToolStripMenuItem toolStripMenuItem6;
        private ToolStripMenuItem toolStripMenuItem7;
        private ToolStripMenuItem toolStripMenuItem8;
        private DataGridViewImageColumn ProfilePic;
        private DataGridViewTextBoxColumn Gamertag;
        private DataGridViewTextBoxColumn DisplayName;
        private DataGridViewTextBoxColumn Xuid;
        private DataGridViewTextBoxColumn Presence;
    }
}