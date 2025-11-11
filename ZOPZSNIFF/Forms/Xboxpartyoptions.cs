using System.Text.Json.Nodes;
using System.Text.Json;
using ZOPZ_SNIFF.Api;
using ZOPZ_SNIFF.Json.Xbox;
using static ZOPZ_SNIFF.Menus.Rec;
using System.Reflection;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
namespace ZOPZ_SNIFF.Menus
{
    [Obfuscation(Exclude = true)]
    public partial class Xboxpartyoptions : Form
    {
        public string UserID { get; set; } = string.Empty;
        public string? GamerTag { get; set; }
        public string? imageUrl { get; set; }
        public string? Email { get; set; }
        private string? _token { get; set; }
        private XboxAPI xbox { get; set; }

        public Xboxpartyoptions(string authorizationToken)
        {
            InitializeComponent();
            _token = authorizationToken;
            xbox = new XboxAPI(_token);
            GetUser();
        }

        public class XboxFriend
        {
            public string Xuid { get; set; }
            public string Gamertag { get; set; }
            public string DisplayName { get; set; }
            public string DisplayPicRaw { get; set; }
            public string AddedDateTimeUtc { get; set; }
            public string LastSeenDateTimeUtc { get; set; }
            public string LinkedAccountDisplayName { get; set; }
        }

        private async Task LoadFriendsAsync()
        {
            string url = "https://peoplehub.xboxlive.com/users/me/people/social/decoration/detail,preferredColor";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Authorization", _token);
                client.DefaultRequestHeaders.Add("x-xbl-contract-version", "7");
                client.DefaultRequestHeaders.Add("accept", "application/json");
                client.DefaultRequestHeaders.Add("accept-language", "en-US");

                HttpResponseMessage response;
                try
                {
                    response = await client.GetAsync(url);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error fetching friends: {ex.Message}");
                    return;
                }

                string json = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(json)) return;

                Roots root;
                try
                {
                    root = JsonConvert.DeserializeObject<Roots>(json);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to deserialize JSON: {ex.Message}");
                    return;
                }

                if (root?.people == null || !root.people.Any()) return;

                // Clear existing rows
                guna2DataGridView1.Invoke((System.Windows.Forms.MethodInvoker)(() => guna2DataGridView1.Rows.Clear()));

                foreach (var person in root.people)
                {
                    Image profileImg = null;
                    if (!string.IsNullOrEmpty(person.displayPicRaw))
                    {
                        try
                        {
                            var imgBytes = await client.GetByteArrayAsync(person.displayPicRaw);
                            using (var ms = new System.IO.MemoryStream(imgBytes))
                            {
                                profileImg = Image.FromStream(ms);
                            }
                        }
                        catch { profileImg = null; }
                    }

                    string presence = person.presenceText ?? "Offline";

                    // Add row: ProfileImg, Gamertag, DisplayName, XUID, Presence
                    guna2DataGridView1.Invoke((System.Windows.Forms.MethodInvoker)(() =>
                    {
                        guna2DataGridView1.Rows.Add(
                            profileImg,
                            person.gamertag,
                            person.displayName,
                            person.xuid,
                            presence
                        );
                    }));
                }
            }
        }

        public class Detail
        {
            public string accountTier { get; set; }
            public string bio { get; set; }
            public bool blocked { get; set; }
            public bool canBeFollowed { get; set; }
            public bool canBeFriended { get; set; }
            public int followerCount { get; set; }
            public int followingCount { get; set; }
            public int friendCount { get; set; }
            public bool hasGamePass { get; set; }
            public bool isFavorite { get; set; }
            public bool isFollowedByCaller { get; set; }
            public bool isFollowingCaller { get; set; }
            public bool isFriend { get; set; }
            public bool isFriendListShared { get; set; }
            public bool isFriendRequestReceived { get; set; }
            public bool isFriendRequestSent { get; set; }
            public bool isVerified { get; set; }
            public string location { get; set; }
            public bool mute { get; set; }
            public string tenure { get; set; }
            public List<string> watermarks { get; set; }
        }

        public class LinkedAccount
        {
            public object deeplink { get; set; }
            public string displayName { get; set; }
            public bool isFamilyFriendly { get; set; }
            public string networkName { get; set; }
            public bool showOnProfile { get; set; }
        }

        public class PreferredColor
        {
            public string primaryColor { get; set; }
            public string secondaryColor { get; set; }
            public string tertiaryColor { get; set; }
        }

        public class Person
        {
            public DateTime addedDateTimeUtc { get; set; }
            public object appXuid { get; set; }
            public object avatar { get; set; }
            public object broadcast { get; set; }
            public string colorTheme { get; set; }
            public object communityManagerTitles { get; set; }
            public Detail detail { get; set; }
            public string displayName { get; set; }
            public string displayPicRaw { get; set; }
            public object follower { get; set; }
            public object friendedDateTimeUtc { get; set; }
            public string gamerScore { get; set; }
            public string gamertag { get; set; }
            public bool isBroadcasting { get; set; }
            public object isCloaked { get; set; }
            public bool isFavorite { get; set; }
            public bool isFollowedByCaller { get; set; }
            public bool isFollowingCaller { get; set; }
            public bool isFriend { get; set; }
            public bool isFriendRequestReceived { get; set; }
            public bool isFriendRequestSent { get; set; }
            public bool isIdentityShared { get; set; }
            public bool isQuarantined { get; set; }
            public bool isXbox360Gamerpic { get; set; }
            public DateTime? lastSeenDateTimeUtc { get; set; }
            public List<LinkedAccount> linkedAccounts { get; set; }
            public string modernGamertag { get; set; }
            public string modernGamertagSuffix { get; set; }
            public object multiplayerSummary { get; set; }
            public PreferredColor preferredColor { get; set; }
            public string preferredFlag { get; set; }
            public List<string> preferredPlatforms { get; set; }
            public object presenceDetails { get; set; }
            public object presenceDevices { get; set; }
            public string presenceState { get; set; }
            public string presenceText { get; set; }
            public object presenceTitleIds { get; set; }
            public string realName { get; set; }
            public object recentPlayer { get; set; }
            public object recommendation { get; set; }
            public object search { get; set; }
            public string showUserAsAvatar { get; set; }
            public object socialManager { get; set; }
            public object suggestion { get; set; }
            public object titleHistory { get; set; }
            public object titlePresence { get; set; }
            public object titleSummaries { get; set; }
            public string uniqueModernGamertag { get; set; }
            public string xboxOneRep { get; set; }
            public string xuid { get; set; }
        }

        public class Roots
        {
            public object accountLinkDetails { get; set; }
            public object friendFinderState { get; set; }
            public object friendRequestSummary { get; set; }
            public List<Person> people { get; set; }
            public object recommendationSummary { get; set; }
        }
        public async void GetUser()
        {
            Root? profile = await xbox.GetProfile();
            UserID = profile?.ProfileUsers?.First()?.HostId ?? string.Empty;
            GamerTag = profile?.ProfileUsers?.First().Settings.First().Value;
        }

        private void xboxpartyoptions_Load(object sender, EventArgs e)
        {
            this.Text = string.Empty;
            this.ControlBox = false;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;

            //1
            guna2ContextMenuStrip1.RenderMode = ToolStripRenderMode.System;
            guna2ContextMenuStrip1.BackColor = Color.FromArgb(25, 25, 25);
            guna2ContextMenuStrip1.ForeColor = Color.White;
            guna2ContextMenuStrip1.Padding = new Padding(0);
            foreach (ToolStripItem item in guna2ContextMenuStrip1.Items.OfType<ToolStripItem>())
            {
                item.Padding = new Padding(0);
                item.BackColor = Color.FromArgb(25, 25, 25);
                item.ForeColor = Color.White;
                item.Margin = new Padding(0);
            }
            guna2ContextMenuStrip1.Renderer = new ToolStripProfessionalRenderer(new CustomColorTable());

            //2
            guna2ContextMenuStrip2.RenderMode = ToolStripRenderMode.System;
            guna2ContextMenuStrip2.BackColor = Color.FromArgb(25, 25, 25);
            guna2ContextMenuStrip2.ForeColor = Color.White;
            guna2ContextMenuStrip2.Padding = new Padding(0);
            foreach (ToolStripItem item in guna2ContextMenuStrip2.Items.OfType<ToolStripItem>())
            {
                item.Padding = new Padding(0);
                item.BackColor = Color.FromArgb(25, 25, 25);
                item.ForeColor = Color.White;
                item.Margin = new Padding(0);
            }
            guna2ContextMenuStrip2.Renderer = new ToolStripProfessionalRenderer(new CustomColorTable());
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e) => Hide();

        private async void partyStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Zopz? responseBody = await xbox.PartyStatusRequest(UserID);
            if (responseBody == null || responseBody.Data == null || responseBody.Data?.Results == null)
            {
                MessageAlert.Show("Alert", "Empty response received.");
                return;
            }
            Result? results = responseBody.Data?.Results?.FirstOrDefault();
            if (results != null)
            {
                string status = results.Status ?? "Unknown";
                string visibility = results.Visibility ?? "Unknown";
                string accepted = results.Accepted.ToString() ?? "0";
                string readRestriction = results.ReadRestriction ?? "None";
                string startTime = results.StartTime.ToString() ?? "Unknown";
                MessageAlert.Show("Alert", $"Total Members: {accepted}\nRead Restriction: {readRestriction}");
            }
            else
                MessageAlert.Show("Alert", "No results found.");
        }

        private void UpdateDataGridView(List<Member>? members)
        {
            if (members != null)
            {
                dataGridView1.Rows.Clear();
                bool isfirst = true;
                foreach (Member member in members)
                {
                    dataGridView1.Rows.Add(new object[]
                    {
                        member.Gamertag, isfirst ? "Host" : "Member", member.Constants.System.Xuid
                    });
                    isfirst = false;
                }
            }
        }


        private async void grabMyPartyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<Member>? partyMembers = await xbox.GetPartyMembers(UserID);
            UpdateDataGridView(partyMembers);
        }

        private void copyEntireRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
        }



        private async void clearAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Zopz? result = await xbox.Unkickable(UserID);
            if (result != null)
                MessageAlert.Show("Alert", result.Message ?? "");
        }



        private async void openPartyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Zopz? result = await xbox.OpenPartyRequest(UserID);
            if (result != null)
                MessageAlert.Show("Alert", result.Message);
        }



        private async void closePartyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Zopz? result = await xbox.ClosePartyRequest(UserID);
            if (result != null)
                MessageAlert.Show("Alert", result.Message);
        }

        private async void PartyStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Zopz? responseBody = await xbox.PartyStatusRequest(UserID);
            if (responseBody != null && responseBody.Data != null)
            {
                Result? result = responseBody.Data?.Results?.First();
                if (result != null)
                {
                    string status = result.Status ?? "Unknown";
                    string visibility = result.Visibility ?? "Unknown";
                    string accepted = result.Accepted.ToString() ?? "0";
                    string readRestriction = result.ReadRestriction ?? "None";
                    string startTime = result.StartTime.ToString() ?? "Unknown";
                    MessageAlert.Show("Alert", $"Total Members: {accepted}\nRead Restriction: {readRestriction}");
                }
                else
                    MessageAlert.Show("Alert", "No results found");
            }
        }



        private async void crashPartyHostToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Zopz? result = await xbox.Crashpartyhost(UserID);
            if (result != null)
                MessageAlert.Show("Alert", result.Message);
        }



        private async void massReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string? targetXuid = selectedRow.Cells[2].Value?.ToString();
                string feedbackText = "he was harassing me in the voice chat";
                if (string.IsNullOrEmpty(feedbackText))
                {
                    MessageAlert.Show("Alert", "Please enter feedback before reporting.");
                    return;
                }
                try
                {
                    string? response = await xbox.SendFeedback(targetXuid, feedbackText);
                    MessageAlert.Show("Alert", response);
                }
                catch (Exception ex)
                {
                    MessageAlert.Show("Alert", "Error: " + ex.Message);
                }

            }
            else
                MessageAlert.Show("Alert", "No user selected. Please select a user to report.");
        }

        private async void hijackPartyRequestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string? targetXuid = selectedRow.Cells[2].Value?.ToString();
                if (string.IsNullOrEmpty(targetXuid))
                {
                    MessageAlert.Show("Alert", "No valid XUID selected. Please select a user to hijack.");
                    return;
                }
                try
                {
                    Zopz? response = await xbox.HijackPartyRequest(UserID);
                    MessageAlert.Show("Alert", response?.Message ?? "No response from server.");
                }
                catch (Exception ex)
                {
                    MessageAlert.Show("Alert", "Error: " + ex.Message);
                }
            }
            else
            {
                MessageAlert.Show("Alert", "No user selected. Please select a user to hijack.");
            }
        }

        private async void trackPartyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataGridViewRow? selectedRow =
                dataGridView1.SelectedRows.Count > 0
                    ? dataGridView1.SelectedRows[0]
                    : dataGridView1.CurrentRow;

            if (selectedRow == null)
            {
                MessageAlert.Show("Alert", "No user selected. Please select a user to track.");
                return;
            }

            string? targetXuid = selectedRow.Cells[2].Value?.ToString();
            if (string.IsNullOrEmpty(targetXuid))
            {
                MessageAlert.Show("Alert", "No valid XUID selected. Please select a user to track.");
                return;
            }

            try
            {
                JsonNode? response = await xbox.MegaLeakRequest(UserID, targetXuid);

                if (response == null)
                {
                    MessageAlert.Show("Alert", "No response from server.");
                    return;
                }

                // Show the entire response as JSON string
                string fullResponse = response.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
                MessageAlert.Show("Full Response", fullResponse);
            }
            catch (Exception ex)
            {
                MessageAlert.Show("Alert", "Error: " + ex.Message);
            }

        }

        private async void linkedAccountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string? targetXuid = selectedRow.Cells[2].Value?.ToString();
                string? targetGamertag = selectedRow.Cells[1].Value?.ToString(); // Assume gamertag is in Cells[1]
                if (string.IsNullOrEmpty(targetXuid) || string.IsNullOrEmpty(targetGamertag))
                {
                    MessageAlert.Show("Alert", "Please select a user with a valid XUID and gamertag to spoof.");
                    return;
                }
                try
                {
                    Zopz? response = await xbox.SpoofUsernameAccountRequest(UserID, targetXuid, targetGamertag);
                    MessageAlert.Show("Alert", response?.Message ?? "No response from server.");
                }
                catch (Exception ex)
                {
                    MessageAlert.Show("Alert", "Error: " + ex.Message);
                }
            }
            else
            {
                MessageAlert.Show("Alert", "No user selected. Please select a user to spoof.");
            }
        }

        private async void voiceSniffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string? targetXuid = selectedRow.Cells[2].Value?.ToString();
                if (string.IsNullOrEmpty(targetXuid))
                {
                    MessageAlert.Show("Alert", "No valid XUID selected. Please select a user to sniff voice data.");
                    return;
                }
                try
                {
                    Zopz? response = await xbox.VoiceSniffRequest(UserID, targetXuid);
                    MessageAlert.Show("Alert", response?.Message ?? "No response from server.");
                }
                catch (Exception ex)
                {
                    MessageAlert.Show("Alert", "Error: " + ex.Message);
                }
            }
            else
            {
                MessageAlert.Show("Alert", "No user selected. Please select a user to sniff voice data.");
            }
        }

        private async void iPSniffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string? targetXuid = selectedRow.Cells[2].Value?.ToString();
                if (string.IsNullOrEmpty(targetXuid))
                {
                    MessageAlert.Show("Alert", "No valid XUID selected. Please select a user to sniff IPs.");
                    return;
                }
                try
                {
                    Zopz? response = await xbox.Unkickable(targetXuid);
                    MessageAlert.Show("Alert", response?.Message ?? "No response from server.");
                }
                catch (Exception ex)
                {
                    MessageAlert.Show("Alert", "Error: " + ex.Message);
                }
            }
            else
            {
                MessageAlert.Show("Alert", "No user selected. Please select a user to sniff IPs.");
            }
        }

        private async void spoofHostKickToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string? targetXuid = selectedRow.Cells[2].Value?.ToString();
                if (string.IsNullOrEmpty(targetXuid))
                {
                    MessageAlert.Show("Alert", "No valid XUID selected. Please select a user to spoof and kick.");
                    return;
                }
                try
                {
                    Zopz? response = await xbox.SpoofHostKickRequest(UserID, targetXuid); // Pass both UserID and targetXuid
                    MessageAlert.Show("Alert", response?.Message ?? "No response from server.");
                }
                catch (Exception ex)
                {
                    MessageAlert.Show("Alert", "Error: " + ex.Message);
                }
            }
            else
            {
                MessageAlert.Show("Alert", "No user selected. Please select a user to spoof and kick.");
            }
        }

        private async void spoofUsernameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string? targetXuid = selectedRow.Cells[2].Value?.ToString();
                string? targetGamertag = selectedRow.Cells[1].Value?.ToString(); // Assume gamertag is in Cells[1]
                if (string.IsNullOrEmpty(targetXuid) || string.IsNullOrEmpty(targetGamertag))
                {
                    MessageAlert.Show("Alert", "Please select a user with a valid XUID and gamertag to spoof.");
                    return;
                }
                try
                {
                    Zopz? response = await xbox.SpoofUsernameAccountRequest(UserID, targetXuid, targetGamertag);
                    MessageAlert.Show("Alert", response?.Message ?? "No response from server.");
                }
                catch (Exception ex)
                {
                    MessageAlert.Show("Alert", "Error: " + ex.Message);
                }
            }
            else
            {
                MessageAlert.Show("Alert", "No user selected. Please select a user to spoof.");
            }
        }

        private async void getFriendsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await LoadFriendsAsync();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            guna2DataGridView1.Rows.Clear();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow? selectedRow = guna2DataGridView1.SelectedRows[0];
                if (selectedRow.Cells.Count > 3)
                    Clipboard.SetText($"{selectedRow.Cells[2]?.Value?.ToString()} {selectedRow.Cells[3]?.Value?.ToString()}");
                else
                    MessageBox.Show("No row selected. Please select a row to copy.");
            }

        }

        private void copyTooClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                List<string> cellValues = new();

                foreach (DataGridViewCell cell in row.Cells)
                {
                    string text = cell.Value?.ToString() ?? "";
                    cellValues.Add(text);
                }

                string rowText = string.Join("\t", cellValues);

                Clipboard.SetText(rowText);
            }
        }

        private void guna2ContextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}
