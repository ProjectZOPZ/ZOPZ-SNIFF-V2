using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using ZOPZ_SNIFF.Api;
using ZOPZ_SNIFF.Json.Rec;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Views.Dialogs;

namespace ZOPZSNIFF_WPF.ViewModels
{
    public class RecViewModel : BaseViewModel
    {
        private readonly HttpClient _client;
        private readonly string _token;
        private string _searchText = string.Empty;
        private AccountInfo? _selectedAccount;

        public ObservableCollection<AccountInfo> Accounts { get; } = new();
        public ObservableCollection<AccountInfo> FilteredAccounts { get; } = new();

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterAccounts();
            }
        }

        public AccountInfo? SelectedAccount
        {
            get => _selectedAccount;
            set { _selectedAccount = value; OnPropertyChanged(); }
        }

        public ICommand LoadFriendsCommand { get; }
        public ICommand SearchAccountCommand { get; }
        public ICommand GetAccountInfoCommand { get; }
        public ICommand GetPlayerBioCommand { get; }
        public ICommand GetModerationDetailsCommand { get; }
        public ICommand GetChildrenAccountsCommand { get; }
        public ICommand ReportUserCommand { get; }
        public ICommand SubscribeToUserCommand { get; }
        public ICommand SendCheerCommand { get; }
        public ICommand AddRelationshipCommand { get; }
        public ICommand UpdateBioCommand { get; }

        public RecViewModel(string token)
        {
            _token = token;
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

            LoadFriendsCommand = new RelayCommand(async _ => await LoadFriendsAsync());
            SearchAccountCommand = new RelayCommand(async _ => await SearchAccountAsync());
            GetAccountInfoCommand = new RelayCommand(async _ => await GetAccountInfoAsync());
            GetPlayerBioCommand = new RelayCommand(async _ => await GetPlayerBioAsync());
            GetModerationDetailsCommand = new RelayCommand(async _ => await GetModerationDetailsAsync());
            GetChildrenAccountsCommand = new RelayCommand(async _ => await GetChildrenAccountsAsync());
            ReportUserCommand = new RelayCommand(async _ => await ReportUserAsync());
            SubscribeToUserCommand = new RelayCommand(async _ => await SubscribeToUserAsync());
            SendCheerCommand = new RelayCommand(async _ => await SendCheerAsync());
            AddRelationshipCommand = new RelayCommand(async _ => await AddRelationshipAsync());
            UpdateBioCommand = new RelayCommand(async _ => await UpdateBioAsync());
        }

        private void FilterAccounts()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                FilteredAccounts.Clear();
                foreach (var account in Accounts)
                {
                    FilteredAccounts.Add(account);
                }
            }
            else
            {
                FilteredAccounts.Clear();
                foreach (var account in Accounts.Where(a => 
                    (a.username?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (a.displayName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false)))
                {
                    FilteredAccounts.Add(account);
                }
            }
        }

        private async Task LoadFriendsAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_token))
                {
                    Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                    return;
                }

                var friendEntries = await RecRoom.GetAccountData(_client);
                if (friendEntries != null)
                {
                    long[]? ids = friendEntries.Where(x => x.RelationshipType != 0L).Select(i => i.OtherPlayerID)?.ToArray();
                    if (ids != null && ids.Length > 0)
                    {
                        var friends = await RecRoom.GetBulkAccountInfo(_client, ids);
                        Accounts.Clear();
                        FilteredAccounts.Clear();
                        if (friends != null)
                        {
                            foreach (var friend in friends)
                            {
                                Accounts.Add(friend);
                                FilteredAccounts.Add(friend);
                            }
                        }
                    }
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error loading friends: {ex.Message}");
            }
        }

        private async Task SearchAccountAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return;

            try
            {
                if (string.IsNullOrWhiteSpace(_token))
                {
                    Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                    return;
                }

                var searchInfo = await RecRoom.GetAccountInfoFromUsername(_client, SearchText);
                if (searchInfo != null && searchInfo.accountId > 0)
                {
                    // Convert SearchInfo to AccountInfo - properties match exactly
                    var accountInfo = new AccountInfo
                    {
                        accountId = searchInfo.accountId,
                        username = searchInfo.username ?? string.Empty,
                        displayName = searchInfo.displayName ?? string.Empty,
                        profileImage = searchInfo.profileImage ?? string.Empty,
                        isJunior = searchInfo.isJunior,
                        platforms = searchInfo.platforms,
                        personalPronouns = searchInfo.personalPronouns,
                        identityFlags = searchInfo.identityFlags,
                        createdAt = searchInfo.createdAt ?? string.Empty,
                        isMetaPlatformBlocked = searchInfo.isMetaPlatformBlocked
                    };
                    
                    Accounts.Clear();
                    FilteredAccounts.Clear();
                    Accounts.Add(accountInfo);
                    FilteredAccounts.Add(accountInfo);
                }
                else
                {
                    Helpers.NotificationHelper.ShowNotification("Account not found.");
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error searching account: {ex.Message}");
            }
        }

        private async Task GetAccountInfoAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_token))
                {
                    Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                    return;
                }

                var info = await RecRoom.FetchAndDisplayUserProfile(_client);
                if (info != null)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine($"Account ID: {info.accountId}");
                    sb.AppendLine($"Username: {info.username}");
                    sb.AppendLine($"Display Name: {info.displayName}");
                    sb.AppendLine($"Birthday: {info.birthday}");
                    sb.AppendLine($"Email: {info.email}");
                    sb.AppendLine($"Platforms: {info.platforms}");
                    sb.AppendLine($"Profile Image: {info.profileImage}");
                    sb.AppendLine($"Is Junior: {info.isJunior}");
                    sb.AppendLine($"Personal Pronouns: {info.personalPronouns}");
                    sb.AppendLine($"Identity Flags: {info.identityFlags}");
                    sb.AppendLine($"Created At: {info.createdAt}");
                    MessageAlertWindow.Show("Account Information", sb.ToString());
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error: {ex.Message}");
            }
        }

        private async Task GetPlayerBioAsync()
        {
            if (SelectedAccount == null)
            {
                Helpers.NotificationHelper.ShowNotification("Please select an account.");
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(_token))
                {
                    Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                    return;
                }

                var bio = await RecRoom.GetPlayerBio(_client, SelectedAccount.accountId.ToString());
                if (bio != null)
                {
                    MessageAlertWindow.Show("Player Bio", bio.bio ?? "No bio available.");
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error: {ex.Message}");
            }
        }

        private async Task GetModerationDetailsAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_token))
                {
                    Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                    return;
                }

                var info = await RecRoom.GetModeratioDetails(_client);
                if (info != null && info.IsBan)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine($"Username: {info.AssociatedAccountUsername}");
                    sb.AppendLine($"Banned: {info.IsBan}");
                    sb.AppendLine($"Ban Time: {info.Duration}");
                    sb.AppendLine($"Device Ban: {info.IsDeviceBan}");
                    sb.AppendLine($"Host Kicked: {info.IsHostKick}");
                    sb.AppendLine($"Voice AutoBanned: {info.IsVoiceModAutoban}");
                    sb.AppendLine($"Warned: {info.IsWarning}");
                    sb.AppendLine($"Message: {info.Message}");
                    MessageAlertWindow.Show("Moderation Block Details", sb.ToString());
                }
                else
                {
                    MessageAlertWindow.Show("Moderation Block Details", "User is not banned");
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error: {ex.Message}");
            }
        }

        private async Task GetChildrenAccountsAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_token))
                {
                    Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                    return;
                }

                var accounts = await RecRoom.GetChildrenAccountInfo(_client);
                var sb = new StringBuilder();
                if (accounts != null && accounts.Count > 0)
                {
                    foreach (var account in accounts)
                    {
                        sb.AppendLine($"ID: {account.accountId}");
                        sb.AppendLine($"Username: {account.username}");
                        sb.AppendLine($"DisplayName: {account.displayName}");
                        sb.AppendLine($"Image: {account.profileImage}");
                        sb.AppendLine($"Junior: {account.isJunior}");
                        sb.AppendLine($"Platforms: {account.platforms}");
                        sb.AppendLine("===============================================");
                    }
                    MessageAlertWindow.Show("Children Account Information", sb.ToString());
                }
                else
                {
                    MessageAlertWindow.Show("Children Account Information", "No children account information found.");
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error: {ex.Message}");
            }
        }

        private async Task ReportUserAsync()
        {
            if (SelectedAccount == null)
            {
                Helpers.NotificationHelper.ShowNotification("Please select an account to report.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_token))
            {
                Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                return;
            }

            var category = SimpleTextPromptWindow.Show("Report Category", "Enter category number (100-104):");
            if (string.IsNullOrEmpty(category)) return;

            if (!int.TryParse(category, out int cat))
            {
                Helpers.NotificationHelper.ShowNotification("Invalid category number.");
                return;
            }

            var details = SimpleTextPromptWindow.Show("Report Details", "Enter report details:");
            if (string.IsNullOrEmpty(details)) return;

            try
            {
                var result = await RecRoom.ReportUser(_token, (ulong)SelectedAccount.accountId, cat, details);
                Helpers.NotificationHelper.ShowNotification(result);
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error: {ex.Message}");
            }
        }

        private async Task SubscribeToUserAsync()
        {
            if (SelectedAccount == null)
            {
                Helpers.NotificationHelper.ShowNotification("Please select an account.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_token))
            {
                Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                return;
            }

            try
            {
                var result = await RecRoom.SubscribeToUser(_token, (ulong)SelectedAccount.accountId);
                Helpers.NotificationHelper.ShowNotification(result);
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error: {ex.Message}");
            }
        }

        private async Task SendCheerAsync()
        {
            if (SelectedAccount == null)
            {
                Helpers.NotificationHelper.ShowNotification("Please select an account.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_token))
            {
                Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                return;
            }

            try
            {
                var result = await RecRoom.SendCheer(_token, _token, SelectedAccount.accountId);
                Helpers.NotificationHelper.ShowNotification(result);
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error: {ex.Message}");
            }
        }

        private async Task AddRelationshipAsync()
        {
            if (SelectedAccount == null)
            {
                Helpers.NotificationHelper.ShowNotification("Please select an account.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_token))
            {
                Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                return;
            }

            try
            {
                var result = await RecRoom.AddRelationship(_token, SelectedAccount.accountId.ToString());
                Helpers.NotificationHelper.ShowNotification(result);
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error: {ex.Message}");
            }
        }

        private async Task UpdateBioAsync()
        {
            if (string.IsNullOrWhiteSpace(_token))
            {
                Helpers.NotificationHelper.ShowNotification("Rec Room token is not configured. Please set it in settings.");
                return;
            }

            var newBio = SimpleTextPromptWindow.Show("Update Bio", "Enter new bio:");
            if (string.IsNullOrEmpty(newBio)) return;

            try
            {
                var result = await RecRoom.UpdateMyBio(_client, newBio);
                Helpers.NotificationHelper.ShowNotification(result);
            }
            catch (System.Text.Json.JsonException ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Invalid response from Rec Room API: {ex.Message}");
            }
            catch (Exception ex)
            {
                Helpers.NotificationHelper.ShowNotification($"Error: {ex.Message}");
            }
        }
    }
}

