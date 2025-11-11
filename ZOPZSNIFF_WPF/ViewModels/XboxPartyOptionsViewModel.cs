using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Newtonsoft.Json;
using ZOPZ_SNIFF.Api;
using ZOPZ_SNIFF.Json.Sniffer;
using ZOPZ_SNIFF.Json.Xbox;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Services;
using ZOPZSNIFF_WPF.Views;
using ZOPZSNIFF_WPF.Views.Dialogs;

namespace ZOPZSNIFF_WPF.ViewModels
{
    public class XboxPartyOptionsViewModel : BaseViewModel
    {
        private readonly XboxAPI _xboxApi;
        private readonly string _token;
        private string _userId = string.Empty;
        private string _gamerTag = string.Empty;
        private XboxFriend? _selectedFriend;

        public ObservableCollection<XboxFriend> Friends { get; } = new();
        public ObservableCollection<PartyMember> PartyMembers { get; } = new();

        public string UserId
        {
            get => _userId;
            set { _userId = value; OnPropertyChanged(); }
        }

        public string GamerTag
        {
            get => _gamerTag;
            set { _gamerTag = value; OnPropertyChanged(); }
        }

        public XboxFriend? SelectedFriend
        {
            get => _selectedFriend;
            set { _selectedFriend = value; OnPropertyChanged(); }
        }

        public PartyMember? SelectedPartyMember { get; set; }

        public ICommand LoadFriendsCommand { get; }
        public ICommand ClearFriendsCommand { get; }
        public ICommand GetPartyMembersCommand { get; }
        public ICommand PartyStatusCommand { get; }
        public ICommand OpenPartyCommand { get; }
        public ICommand ClosePartyCommand { get; }
        public ICommand HijackPartyCommand { get; }
        public ICommand TrackPartyCommand { get; }
        public ICommand VoiceSniffCommand { get; }
        public ICommand LinkedAccountsCommand { get; }
        public ICommand SpoofHostKickCommand { get; }
        public ICommand CrashPartyCommand { get; }
        public ICommand CrashPartyHostCommand { get; }
        public ICommand UnkickableCommand { get; }
        public ICommand SendFeedbackCommand { get; }
        public ICommand MegaLeakCommand { get; }

        public XboxPartyOptionsViewModel(string authorizationToken)
        {
            _token = authorizationToken;
            _xboxApi = new XboxAPI(authorizationToken);
            LoadFriendsCommand = new RelayCommand(async _ => await LoadFriendsAsync());
            ClearFriendsCommand = new RelayCommand(_ => ClearFriends());
            GetPartyMembersCommand = new RelayCommand(async _ => await GetPartyMembersAsync());
            PartyStatusCommand = new RelayCommand(async _ => await GetPartyStatusAsync());
            OpenPartyCommand = new RelayCommand(async _ => await OpenPartyAsync());
            ClosePartyCommand = new RelayCommand(async _ => await ClosePartyAsync());
            HijackPartyCommand = new RelayCommand(async _ => await HijackPartyAsync());
            TrackPartyCommand = new RelayCommand(async _ => await TrackPartyAsync());
            VoiceSniffCommand = new RelayCommand(async _ => await VoiceSniffAsync());
            LinkedAccountsCommand = new RelayCommand(async _ => await LinkedAccountsAsync());
            SpoofHostKickCommand = new RelayCommand(async _ => await SpoofHostKickAsync());
            CrashPartyCommand = new RelayCommand(async _ => await CrashPartyAsync());
            CrashPartyHostCommand = new RelayCommand(async _ => await CrashPartyHostAsync());
            UnkickableCommand = new RelayCommand(async _ => await UnkickableAsync());
            SendFeedbackCommand = new RelayCommand(async _ => await SendFeedbackAsync());
            MegaLeakCommand = new RelayCommand(async _ => await MegaLeakAsync());
            
            GetUserAsync();
        }

        private async void GetUserAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_token))
                {
                    Helpers.NotificationHelper.ShowNotification("Xbox token is not configured. Please set it in settings.");
                    return;
                }

                var profile = await _xboxApi.GetProfile();
                if (profile?.ProfileUsers?.FirstOrDefault() != null)
                {
                    UserId = profile.ProfileUsers.First().HostId ?? string.Empty;
                    GamerTag = profile.ProfileUsers.First().Settings.FirstOrDefault()?.Value ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error loading user profile: {ex.Message}");
            }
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
                    NotificationHelper.ShowNotification($"Error fetching friends: {ex.Message}", NotificationType.Error);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    NotificationHelper.ShowNotification($"Failed to load friends. Status: {response.StatusCode}", NotificationType.Error);
                    return;
                }

                string json = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(json))
                {
                    NotificationHelper.ShowNotification("No data received from Xbox API.", NotificationType.Warning);
                    return;
                }

                Roots root;
                try
                {
                    root = JsonConvert.DeserializeObject<Roots>(json);
                }
                catch (Exception ex)
                {
                    NotificationHelper.ShowNotification($"Failed to deserialize JSON: {ex.Message}", NotificationType.Error);
                    return;
                }

                if (root?.people == null || !root.people.Any())
                {
                    NotificationHelper.ShowNotification("No friends found.", NotificationType.Info);
                    return;
                }

                // Clear existing friends
                Application.Current.Dispatcher.Invoke(() => Friends.Clear());

                foreach (var person in root.people)
                {
                    BitmapImage? profileImg = null;
                    if (!string.IsNullOrEmpty(person.displayPicRaw))
                    {
                        try
                        {
                            var imgBytes = await client.GetByteArrayAsync(person.displayPicRaw);
                            profileImg = new BitmapImage();
                            profileImg.BeginInit();
                            profileImg.StreamSource = new System.IO.MemoryStream(imgBytes);
                            profileImg.CacheOption = BitmapCacheOption.OnLoad;
                            profileImg.EndInit();
                            profileImg.Freeze();
                        }
                        catch { profileImg = null; }
                    }

                    string presence = person.presenceText ?? "Offline";
                    string linkedAccountDisplayName = person.linkedAccounts?.FirstOrDefault()?.displayName ?? string.Empty;

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Friends.Add(new XboxFriend
                        {
                            Xuid = person.xuid ?? string.Empty,
                            Gamertag = person.gamertag ?? string.Empty,
                            DisplayName = person.displayName ?? string.Empty,
                            DisplayPicRaw = profileImg,
                            AddedDateTimeUtc = person.addedDateTimeUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                            LastSeenDateTimeUtc = person.lastSeenDateTimeUtc?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty,
                            LinkedAccountDisplayName = linkedAccountDisplayName,
                            Presence = presence
                        });
                    });
                }
            }
        }

        private void ClearFriends()
        {
            Friends.Clear();
            NotificationHelper.ShowNotification("Friends list cleared.", NotificationType.Info);
        }

        private async Task GetPartyMembersAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_token))
                {
                    Helpers.NotificationHelper.ShowNotification("Xbox token is not configured. Please set it in settings.");
                    return;
                }

                var members = await _xboxApi.GetPartyMembers(UserId);
                PartyMembers.Clear();
                if (members != null)
                {
                    bool isFirst = true;
                    foreach (var member in members)
                    {
                        string gamertag = member.Gamertag ?? string.Empty;
                        string xuid = member.Constants?.System?.Xuid ?? string.Empty;
                        
                        PartyMembers.Add(new PartyMember
                        {
                            Gamertag = gamertag,
                            Role = isFirst ? "Host" : "Member",
                            Xuid = xuid
                        });
                        
                        // Upload Xbox AI gamertag data to database
                        if (!string.IsNullOrEmpty(gamertag))
                        {
                            try
                            {
                                // Use XUID as the value if no IP is available, or we could use a placeholder
                                // Since Xbox party members don't have IPs directly, we'll use XUID as identifier
                                var label = new LabelData
                                {
                                    Name = gamertag,
                                    Value = !string.IsNullOrEmpty(xuid) ? xuid : "Xbox_Party_Member"
                                };
                                ZopzApiService.Api.CreateLableData(label);
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Failed to upload Xbox AI data to database: {ex.Message}");
                            }
                        }
                        
                        isFirst = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error getting party members: {ex.Message}");
            }
        }

        private async Task GetPartyStatusAsync()
        {
            var response = await _xboxApi.PartyStatusRequest(UserId);
            if (response?.Data?.Results?.FirstOrDefault() != null)
            {
                var result = response.Data.Results.First();
                string message = $"Total Members: {result.Accepted}\nRead Restriction: {result.ReadRestriction ?? "None"}";
                MessageAlertWindow.Show("Party Status", message);
            }
            else
            {
                MessageAlertWindow.Show("Party Status", "No party found.");
            }
        }

        private async Task OpenPartyAsync()
        {
            var result = await _xboxApi.OpenPartyRequest(UserId);
            MessageAlertWindow.Show("Alert", result?.Message ?? "No response");
        }

        private async Task ClosePartyAsync()
        {
            var result = await _xboxApi.ClosePartyRequest(UserId);
            MessageAlertWindow.Show("Alert", result?.Message ?? "No response");
        }

        private async Task HijackPartyAsync()
        {
            if (SelectedPartyMember == null)
            {
                NotificationHelper.ShowNotification("Please select a party member.", NotificationType.Warning);
                return;
            }
            var result = await _xboxApi.HijackPartyRequest(UserId);
            MessageAlertWindow.Show("Alert", result?.Message ?? "No response");
        }

        private async Task TrackPartyAsync()
        {
            if (SelectedPartyMember == null)
            {
                NotificationHelper.ShowNotification("Please select a party member.", NotificationType.Warning);
                return;
            }
            var response = await _xboxApi.MegaLeakRequest(UserId, SelectedPartyMember.Xuid);
            if (response != null)
            {
                string json = System.Text.Json.JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true });
                MessageAlertWindow.Show("Full Response", json);
            }
        }

        private async Task VoiceSniffAsync()
        {
            if (SelectedPartyMember == null)
            {
                NotificationHelper.ShowNotification("Please select a party member.", NotificationType.Warning);
                return;
            }
            var result = await _xboxApi.VoiceSniffRequest(UserId, SelectedPartyMember.Xuid);
            MessageAlertWindow.Show("Alert", result?.Message ?? "No response");
        }

        private async Task LinkedAccountsAsync()
        {
            if (SelectedPartyMember == null)
            {
                NotificationHelper.ShowNotification("Please select a party member.", NotificationType.Warning);
                return;
            }
            var result = await _xboxApi.SpoofUsernameAccountRequest(UserId, SelectedPartyMember.Xuid, SelectedPartyMember.Gamertag);
            MessageAlertWindow.Show("Alert", result?.Message ?? "No response");
        }

        private async Task SpoofHostKickAsync()
        {
            if (SelectedPartyMember == null)
            {
                NotificationHelper.ShowNotification("Please select a party member.", NotificationType.Warning);
                return;
            }
            var result = await _xboxApi.SpoofHostKickRequest(UserId, SelectedPartyMember.Xuid);
            MessageAlertWindow.Show("Alert", result?.Message ?? "No response");
        }

        private async Task CrashPartyAsync()
        {
            var result = await _xboxApi.CrashPartyRequest(UserId);
            MessageAlertWindow.Show("Alert", result?.Message ?? "No response");
        }

        private async Task CrashPartyHostAsync()
        {
            var result = await _xboxApi.Crashpartyhost(UserId);
            MessageAlertWindow.Show("Alert", result?.Message ?? "No response");
        }

        private async Task UnkickableAsync()
        {
            var result = await _xboxApi.Unkickable(UserId);
            MessageAlertWindow.Show("Alert", result?.Message ?? "No response");
        }

        private async Task SendFeedbackAsync()
        {
            if (SelectedPartyMember == null)
            {
                NotificationHelper.ShowNotification("Please select a party member.", NotificationType.Warning);
                return;
            }
            string response = await _xboxApi.SendFeedback(SelectedPartyMember.Xuid, "he was harassing me in the voice chat");
            MessageAlertWindow.Show("Alert", response);
        }

        private async Task MegaLeakAsync()
        {
            if (SelectedPartyMember == null)
            {
                NotificationHelper.ShowNotification("Please select a party member.", NotificationType.Warning);
                return;
            }
            var response = await _xboxApi.MegaLeakRequest(UserId, SelectedPartyMember.Xuid);
            if (response != null)
            {
                string json = System.Text.Json.JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true });
                MessageAlertWindow.Show("Full Response", json);
            }
        }

        // Helper classes
        public class XboxFriend
        {
            public string Xuid { get; set; } = string.Empty;
            public string Gamertag { get; set; } = string.Empty;
            public string DisplayName { get; set; } = string.Empty;
            public BitmapImage? DisplayPicRaw { get; set; }
            public string AddedDateTimeUtc { get; set; } = string.Empty;
            public string LastSeenDateTimeUtc { get; set; } = string.Empty;
            public string LinkedAccountDisplayName { get; set; } = string.Empty;
            public string Presence { get; set; } = string.Empty;
        }

        public class PartyMember
        {
            public string Gamertag { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public string Xuid { get; set; } = string.Empty;
        }

        private class Detail
        {
            public string accountTier { get; set; } = string.Empty;
            public string bio { get; set; } = string.Empty;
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
            public string location { get; set; } = string.Empty;
            public bool mute { get; set; }
            public string tenure { get; set; } = string.Empty;
            public List<string>? watermarks { get; set; }
        }

        private class LinkedAccount
        {
            public object? deeplink { get; set; }
            public string displayName { get; set; } = string.Empty;
            public bool isFamilyFriendly { get; set; }
            public string networkName { get; set; } = string.Empty;
            public bool showOnProfile { get; set; }
        }

        private class PreferredColor
        {
            public string primaryColor { get; set; } = string.Empty;
            public string secondaryColor { get; set; } = string.Empty;
            public string tertiaryColor { get; set; } = string.Empty;
        }

        private class Person
        {
            public DateTime addedDateTimeUtc { get; set; }
            public object? appXuid { get; set; }
            public object? avatar { get; set; }
            public object? broadcast { get; set; }
            public string colorTheme { get; set; } = string.Empty;
            public object? communityManagerTitles { get; set; }
            public Detail? detail { get; set; }
            public string displayName { get; set; } = string.Empty;
            public string displayPicRaw { get; set; } = string.Empty;
            public object? follower { get; set; }
            public object? friendedDateTimeUtc { get; set; }
            public string gamerScore { get; set; } = string.Empty;
            public string gamertag { get; set; } = string.Empty;
            public bool isBroadcasting { get; set; }
            public object? isCloaked { get; set; }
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
            public List<LinkedAccount>? linkedAccounts { get; set; }
            public string modernGamertag { get; set; } = string.Empty;
            public string modernGamertagSuffix { get; set; } = string.Empty;
            public object? multiplayerSummary { get; set; }
            public PreferredColor? preferredColor { get; set; }
            public string preferredFlag { get; set; } = string.Empty;
            public List<string>? preferredPlatforms { get; set; }
            public object? presenceDetails { get; set; }
            public object? presenceDevices { get; set; }
            public string presenceState { get; set; } = string.Empty;
            public string presenceText { get; set; } = string.Empty;
            public object? presenceTitleIds { get; set; }
            public string realName { get; set; } = string.Empty;
            public object? recentPlayer { get; set; }
            public object? recommendation { get; set; }
            public object? search { get; set; }
            public string showUserAsAvatar { get; set; } = string.Empty;
            public object? socialManager { get; set; }
            public object? suggestion { get; set; }
            public object? titleHistory { get; set; }
            public object? titlePresence { get; set; }
            public object? titleSummaries { get; set; }
            public string uniqueModernGamertag { get; set; } = string.Empty;
            public string xboxOneRep { get; set; } = string.Empty;
            public string xuid { get; set; } = string.Empty;
        }

        private class Roots
        {
            public object? accountLinkDetails { get; set; }
            public object? friendFinderState { get; set; }
            public object? friendRequestSummary { get; set; }
            public List<Person>? people { get; set; }
            public object? recommendationSummary { get; set; }
        }
    }
}

