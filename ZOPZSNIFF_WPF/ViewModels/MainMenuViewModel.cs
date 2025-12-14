using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Views;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PacketDotNet;
using SharpPcap;
using SharpPcap.LibPcap;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Models;
using ZOPZSNIFF_WPF.Services;
using ZOPZSNIFF_WPF.Views;
using ZOPZ_SNIFF.Api;
using ZOPZ_SNIFF.Config;
using ZOPZ_SNIFF.Config.Configs;
using ZOPZ_SNIFF.Json.Info;
using ZOPZ_SNIFF.Json.Sniffer;
using ZOPZ_SNIFF.Json.Xbox;
using ZOPZ_SNIFF.Utils;
using System.IO;

namespace ZOPZSNIFF_WPF.ViewModels
{
    public class MainMenuViewModel : BaseViewModel
    {
        // Static OUI dictionary for optimized MAC vendor lookup (O(1) instead of O(n))
        private static readonly Dictionary<string, string> _ouiVendorMap = new()
        {
            // Sony PlayStation OUIs
            { "001B59", "Sony Interactive Entertainment" },
            { "001B5A", "Sony Interactive Entertainment" },
            { "001B5B", "Sony Interactive Entertainment" },
            { "001B5C", "Sony Interactive Entertainment" },
            { "001B5D", "Sony Interactive Entertainment" },
            { "001B5E", "Sony Interactive Entertainment" },
            { "7C2E0D", "Sony Interactive Entertainment" },
            { "AC9B0A", "Sony Interactive Entertainment" },
            { "F0BF97", "Sony Interactive Entertainment" },
            // Microsoft Xbox OUIs
            { "001D7D", "Microsoft Corporation" },
            { "001D7E", "Microsoft Corporation" },
            { "001D7F", "Microsoft Corporation" },
            { "001DD8", "Microsoft Corporation" },
            { "001FA7", "Microsoft Corporation" },
            { "002248", "Microsoft Corporation" },
            { "5C260A", "Microsoft Corporation" },
            { "7C6D62", "Microsoft Corporation" },
            { "E4121D", "Microsoft Corporation" },
            { "F0AD4E", "Microsoft Corporation" },
            { "F4F26D", "Microsoft Corporation" },
            // Nintendo OUIs
            { "0019B7", "Nintendo Co., Ltd." },
            { "0019B8", "Nintendo Co., Ltd." },
            { "0019B9", "Nintendo Co., Ltd." },
            { "001E35", "Nintendo Co., Ltd." },
            { "001F32", "Nintendo Co., Ltd." },
            { "0024D0", "Nintendo Co., Ltd." },
            { "D0DF9A", "Nintendo Co., Ltd." },
            { "E0E751", "Nintendo Co., Ltd." },
            // Cisco Systems OUIs (common router/network equipment)
            { "001731", "Cisco Systems" },
            { "001732", "Cisco Systems" },
            { "001733", "Cisco Systems" },
            { "000A41", "Cisco Systems" },
            { "000A3A", "Cisco Systems" },
            { "000A8A", "Cisco Systems" },
            { "000C41", "Cisco Systems" },
            { "000C85", "Cisco Systems" },
            { "0010A7", "Cisco Systems" },
            { "0010F6", "Cisco Systems" },
            // Netgear OUIs
            { "001A2F", "Netgear" },
            { "001A30", "Netgear" },
            { "001A31", "Netgear" },
            { "001E2A", "Netgear" },
            { "001F33", "Netgear" },
            // TP-Link OUIs
            { "001B11", "TP-Link Technologies" },
            { "001B12", "TP-Link Technologies" },
            { "001B13", "TP-Link Technologies" },
            { "001B14", "TP-Link Technologies" },
            { "001B15", "TP-Link Technologies" },
            { "001B16", "TP-Link Technologies" },
            { "001B17", "TP-Link Technologies" },
            { "001B18", "TP-Link Technologies" },
            { "001B19", "TP-Link Technologies" },
            { "001B1A", "TP-Link Technologies" },
            { "001B1B", "TP-Link Technologies" },
            { "001B1C", "TP-Link Technologies" },
            { "001B1D", "TP-Link Technologies" },
            { "001B1E", "TP-Link Technologies" },
            { "001B1F", "TP-Link Technologies" },
            { "001B20", "TP-Link Technologies" },
            { "001B21", "TP-Link Technologies" },
            { "001B22", "TP-Link Technologies" },
            { "001B23", "TP-Link Technologies" },
            { "001B24", "TP-Link Technologies" },
            { "001B25", "TP-Link Technologies" },
            { "001B26", "TP-Link Technologies" },
            { "001B27", "TP-Link Technologies" },
            { "001B28", "TP-Link Technologies" },
            { "001B29", "TP-Link Technologies" },
            { "001B2A", "TP-Link Technologies" },
            { "001B2B", "TP-Link Technologies" },
            { "001B2C", "TP-Link Technologies" },
            { "001B2D", "TP-Link Technologies" },
            { "001B2E", "TP-Link Technologies" },
            { "001B2F", "TP-Link Technologies" },
            { "001B30", "TP-Link Technologies" },
            { "001B31", "TP-Link Technologies" },
            { "001B32", "TP-Link Technologies" },
            { "001B33", "TP-Link Technologies" },
            { "001B34", "TP-Link Technologies" },
            { "001B35", "TP-Link Technologies" },
            { "001B36", "TP-Link Technologies" },
            { "001B37", "TP-Link Technologies" },
            { "001B38", "TP-Link Technologies" },
            { "001B39", "TP-Link Technologies" },
            { "001B3A", "TP-Link Technologies" },
            { "001B3B", "TP-Link Technologies" },
            { "001B3C", "TP-Link Technologies" },
            { "001B3D", "TP-Link Technologies" },
            { "001B3E", "TP-Link Technologies" },
            { "001B3F", "TP-Link Technologies" },
            { "001B40", "TP-Link Technologies" },
            { "001B41", "TP-Link Technologies" },
            { "001B42", "TP-Link Technologies" },
            { "001B43", "TP-Link Technologies" },
            { "001B44", "TP-Link Technologies" },
            { "001B45", "TP-Link Technologies" },
            { "001B46", "TP-Link Technologies" },
            { "001B47", "TP-Link Technologies" },
            { "001B48", "TP-Link Technologies" },
            { "001B49", "TP-Link Technologies" },
            { "001B4A", "TP-Link Technologies" },
            { "001B4B", "TP-Link Technologies" },
            { "001B4C", "TP-Link Technologies" },
            { "001B4D", "TP-Link Technologies" },
            { "001B4E", "TP-Link Technologies" },
            { "001B4F", "TP-Link Technologies" },
            { "001B50", "TP-Link Technologies" },
            { "001B51", "TP-Link Technologies" },
            { "001B52", "TP-Link Technologies" },
            { "001B53", "TP-Link Technologies" },
            { "001B54", "TP-Link Technologies" },
            { "001B55", "TP-Link Technologies" },
            { "001B56", "TP-Link Technologies" },
            { "001B57", "TP-Link Technologies" },
            { "001B58", "TP-Link Technologies" }
        };

        private readonly ZOPZ_SNIFF.Utils.SnifferHandler snifferHandler;
        private readonly UserInfo userInfo = Configuration.UserInfoConfig!;
        private readonly Sniffer sniffer = Configuration.SnifferConfig!;
        private readonly InfoStorage infoStorage = Configuration.InfoStorage!;
        private readonly Services.ArpSpoofingService arpSpoofingService = new();

        private readonly ObservableCollection<FilteredEntryModel> _filteredEntries = new();
        private readonly ObservableCollection<UnfilteredEntryModel> _unfilteredEntries = new();
        private readonly ObservableCollection<PsnEntryModel> _psnEntries = new();
        private readonly ObservableCollection<XboxEntryModel> _xboxEntries = new();
        private readonly ObservableCollection<PcEntryModel> _pcEntries = new();
        private PsnEntryModel? _selectedPsnEntry;
        private PcEntryModel? _selectedPcEntry;
        private readonly BindingList<ArpOutput> _arpDevices = new();
        private readonly List<IPAddress> _localAddresses = new();

        private readonly ConcurrentDictionary<string, bool> _processingPackets = new();
        private readonly ConcurrentDictionary<string, List<Packet>> _packets = new();

        private ImageSource? _protectedImage;
        private ImageSource? _unprotectedImage;
        
        // Performance optimizations: Data structures for faster lookups
        private readonly Dictionary<ushort, string> _portToGameMap; // Reverse lookup for game ports (O(1) instead of O(n))
        private readonly Dictionary<string, FilteredEntryModel> _filteredEntriesByIp = new(); // O(1) IP lookups
        private readonly Dictionary<string, UnfilteredEntryModel> _unfilteredEntriesByIp = new(); // O(1) IP lookups
        private readonly Dictionary<string, PsnEntryModel> _psnEntriesByIp = new(); // O(1) IP lookups for PSN entries
        private readonly Dictionary<string, PcEntryModel> _pcEntriesByIp = new(); // O(1) IP lookups for PC entries
        
        // Performance optimizations: Caching
        private readonly ConcurrentDictionary<string, ImageSource> _imageCache = new(); // Cache image conversions
        
        // Performance optimizations: UI update batching
        private readonly System.Collections.Concurrent.ConcurrentQueue<Action> _uiUpdateQueue = new();
        private System.Threading.Timer? _uiUpdateTimer;
        
        // Performance optimizations: Configuration save batching
        private System.Threading.Timer? _configSaveTimer;
        private bool _configSavePending = false;
        
        // Performance optimizations: Geolocation request limiting
        private readonly System.Threading.SemaphoreSlim _geoRequestSemaphore = new System.Threading.SemaphoreSlim(5, 5);
        
        // Performance optimizations: Collection size limits to prevent memory bloat
        private const int MAX_FILTERED_ENTRIES = 2000;
        private const int MAX_UNFILTERED_ENTRIES = 2000;
        private const int MAX_PSN_ENTRIES = 1000;
        private const int MAX_XBOX_ENTRIES = 1000;

        // Game ports mapping - hard set ports for game detection
        private readonly Dictionary<string, ushort> _gamePorts = new()
        {
            { "GTA 5 Online", 6674 },
            { "Red Dead Redemption 2", 6672 },
            { "Uncharted: 4", 9306 },
            { "Uncharted: Lost legacy", 9306 },
            { "Table Top Racing: World Tour", 9307 },
            { "Grand Turismo", 9308 },
            { "7 Days to Die", 9309 },
            { "Monopoly & Uno", 9310 },
            { "Prominence Poker", 9311 },
            { "Dying Light", 9312 },
            { "PAYDAY 2", 9313 },
            { "World War Z", 9314 },
            { "Friday the 13th: The Game", 9315 },
            { "HITMAN™ 2", 9316 },
            { "HITMAN 2", 9316 },
            { "Yu-Gi-Oh! Legacy of the Duelist", 9317 },
            { "Mortal Kombat X", 9318 },
            { "Tekken 7", 9319 },
            { "Soul Caliber VI", 9320 },
            { "Soul Calibur VI", 9320 },
            { "Virtua Fighter 5", 9321 },
            { "Naruto storm 4", 9322 },
            { "Naruto Shippuden: Ultimate Ninja Storm 4", 9322 },
            { "Injustice 2", 9323 },
            { "Skullgirls 2nd Encore", 9324 }
        };

        private readonly Dictionary<string, byte[]> _gameKeys = new()
        {
            // OctoSniff Compatible PSN Games - https://help.octosniff.net/en/article/compatible-psn-games-for-username-decrypt-djc45h/
            { "Uncharted: 4", new byte[] { 0x55, 0x4E, 0x43, 0x48, 0x41, 0x52, 0x54, 0x45, 0x44, 0x5F, 0x34, 0x5F, 0x4B, 0x45, 0x59 } },
            { "Uncharted: Lost legacy", new byte[] { 0x55, 0x4E, 0x43, 0x48, 0x41, 0x52, 0x54, 0x45, 0x44, 0x5F, 0x4C, 0x4F, 0x53, 0x54, 0x5F, 0x4C, 0x45, 0x47, 0x41, 0x43, 0x59 } },
            { "Table Top Racing: World Tour", new byte[] { 0x54, 0x41, 0x42, 0x4C, 0x45, 0x5F, 0x54, 0x4F, 0x50, 0x5F, 0x52, 0x41, 0x43, 0x49, 0x4E, 0x47 } },
            { "Grand Turismo", new byte[] { 0x47, 0x54, 0x5F, 0x52, 0x41, 0x43, 0x49, 0x4E, 0x47, 0x5F, 0x54, 0x4F, 0x55, 0x52 } },
            { "7 Days to Die", new byte[] { 0x37, 0x44, 0x41, 0x59, 0x53, 0x5F, 0x54, 0x4F, 0x5F, 0x44, 0x49, 0x45, 0x5F, 0x5A, 0x4F, 0x4D, 0x42, 0x49, 0x45 } },
            { "Monopoly & Uno", new byte[] { 0x4D, 0x4F, 0x4E, 0x4F, 0x50, 0x4F, 0x4C, 0x59, 0x5F, 0x55, 0x4E, 0x4F, 0x5F, 0x4B, 0x45, 0x59 } },
            { "Prominence Poker", new byte[] { 0x50, 0x52, 0x4F, 0x4D, 0x49, 0x4E, 0x45, 0x4E, 0x43, 0x45, 0x5F, 0x50, 0x4F, 0x4B, 0x45, 0x52 } },
            { "Dying Light", new byte[] { 0x44, 0x59, 0x49, 0x4E, 0x47, 0x5F, 0x4C, 0x49, 0x47, 0x48, 0x54, 0x5F, 0x58, 0x4F, 0x52 } },
            { "PAYDAY 2", new byte[] { 0x50, 0x41, 0x59, 0x44, 0x41, 0x59, 0x32, 0x5F, 0x48, 0x45, 0x49, 0x53, 0x54, 0x5F, 0x58, 0x4F, 0x52 } },
            { "World War Z", new byte[] { 0x57, 0x57, 0x5A, 0x5F, 0x5A, 0x4F, 0x4D, 0x42, 0x49, 0x45, 0x5F, 0x4B, 0x45, 0x59 } },
            { "Friday the 13th: The Game", new byte[] { 0x46, 0x52, 0x49, 0x44, 0x41, 0x59, 0x31, 0x33, 0x5F, 0x47, 0x41, 0x4D, 0x45, 0x5F, 0x4B, 0x45, 0x59 } },
            { "HITMAN™ 2", new byte[] { 0x48, 0x49, 0x54, 0x4D, 0x41, 0x4E, 0x32, 0x5F, 0x41, 0x53, 0x53, 0x41, 0x53, 0x53, 0x49, 0x4E } },
            { "HITMAN 2", new byte[] { 0x48, 0x49, 0x54, 0x4D, 0x41, 0x4E, 0x32, 0x5F, 0x41, 0x53, 0x53, 0x41, 0x53, 0x53, 0x49, 0x4E } },
            { "Yu-Gi-Oh! Legacy of the Duelist", new byte[] { 0x59, 0x55, 0x47, 0x49, 0x4F, 0x48, 0x5F, 0x4C, 0x45, 0x47, 0x41, 0x43, 0x59 } },
            { "Mortal Kombat X", new byte[] { 0x4D, 0x4B, 0x58, 0x5F, 0x44, 0x45, 0x43, 0x52, 0x59, 0x50, 0x54, 0x5F, 0x4B, 0x45, 0x59 } },
            { "Tekken 7", new byte[] { 0x54, 0x45, 0x4B, 0x4B, 0x45, 0x4E, 0x37, 0x5F, 0x58, 0x4F, 0x52, 0x5F, 0x32, 0x30, 0x32, 0x35 } },
            { "Soul Caliber VI", new byte[] { 0x53, 0x43, 0x56, 0x49, 0x5F, 0x53, 0x4F, 0x55, 0x4C, 0x5F, 0x43, 0x41, 0x4C, 0x49, 0x42, 0x55, 0x52 } },
            { "Soul Calibur VI", new byte[] { 0x53, 0x43, 0x56, 0x49, 0x5F, 0x53, 0x4F, 0x55, 0x4C, 0x5F, 0x43, 0x41, 0x4C, 0x49, 0x42, 0x55, 0x52 } },
            { "Virtua Fighter 5", new byte[] { 0x56, 0x46, 0x35, 0x5F, 0x56, 0x49, 0x52, 0x54, 0x55, 0x41, 0x5F, 0x46, 0x49, 0x47, 0x48, 0x54, 0x45, 0x52 } },
            { "Naruto storm 4", new byte[] { 0x4E, 0x41, 0x52, 0x55, 0x54, 0x4F, 0x5F, 0x53, 0x54, 0x4F, 0x52, 0x4D, 0x34, 0x5F, 0x4B } },
            { "Naruto Shippuden: Ultimate Ninja Storm 4", new byte[] { 0x4E, 0x41, 0x52, 0x55, 0x54, 0x4F, 0x5F, 0x53, 0x54, 0x4F, 0x52, 0x4D, 0x34, 0x5F, 0x4B } },
            { "Injustice 2", new byte[] { 0x49, 0x4E, 0x4A, 0x55, 0x53, 0x54, 0x49, 0x43, 0x45, 0x32, 0x5F, 0x50, 0x53, 0x4E } },
            { "Skullgirls 2nd Encore", new byte[] { 0x53, 0x4B, 0x55, 0x4C, 0x4C, 0x47, 0x49, 0x52, 0x4C, 0x53, 0x5F, 0x45, 0x4E, 0x43, 0x4F, 0x52, 0x45 } },
            { "GTA 5 Online", new byte[] { 0x52, 0x4F, 0x43, 0x4B, 0x53, 0x54, 0x41, 0x52, 0x5F, 0x47, 0x54, 0x41, 0x35, 0x5F, 0x50, 0x53, 0x4E, 0x5F, 0x4B, 0x45, 0x59, 0x5F, 0x32, 0x30, 0x32, 0x35 } },
            { "Red Dead Redemption 2", new byte[] { 0x52, 0x44, 0x52, 0x5F, 0x50, 0x53, 0x4E, 0x5F, 0x4B, 0x45, 0x59, 0x5F, 0x32, 0x30, 0x32, 0x35 } }
        };

        private readonly HashSet<int> _trackedPorts = new HashSet<int> { 80, 443, 22, 25, 3074, 3478, 3479, 6672, 6674, 9306, 9307, 9308, 9309, 9310, 9311, 9312, 9313, 9314, 9315, 9316, 9317, 9318, 9319, 9320, 9321, 9322, 9323, 9324 };

        // Converted to HashSet for O(1) Contains checks (was List<string>)
        private static readonly HashSet<string> ProtectedISPs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DigitalOcean, LLC", "Telegram Messenger Network", "Linode, LLC", "Vultr Holdings Corporation",
            "Google LLC", "Microsoft Corporation", "Cloudflare, Inc.", "Akamai Technologies, Inc.", "OVH SAS",
            "Alibaba (US) Technology Co., Ltd.", "LeaseWeb Netherlands B.V.", "Roblox", "Activision Blizzard, Inc.",
            "Electronic Arts Inc.", "Ubisoft Entertainment", "Rockstar Games, Inc.", "Valve Corporation", "Epic Games, Inc.",
            "Nintendo Co., Ltd.", "The Constant Company, LLC", "The Constant Company", "Sony Interactive Entertainment LLC",
            "discord-uslax1", "i3D.net B.V", "Cloudflare London, LLC"
        };

        private string _selectedAdapter = string.Empty;
        private string _yourUsername = string.Empty;
        private string _targetPsn = string.Empty;
        private string _status = "Status: Idle";
        private bool _isSniffing = false;
        private bool _isArpSpoofing = false;
        private int _selectedTabIndex = 0;
        private string _manualHostInput = string.Empty;
        private string _decryptGameName = string.Empty;
        private string _decryptedResult = string.Empty;
        private ArpOutput? _selectedSourceDevice;
        private ArpOutput? _selectedTargetDevice;
        private bool _nullRouteEnabled = false;
        private bool _isScanning = false;
        
        // Tab visibility properties
        private bool _showFilteredGamesTab = true;
        private bool _showOtherInfoTab = true;
        private bool _showXboxTab = true;
        private bool _showPlayStationTab = true;
        private bool _showPcTab = true;
        private bool _showToolTab = true;
        private bool _showArpSpoofingTab = true;

        public ObservableCollection<FilteredEntryModel> FilteredEntries => _filteredEntries;
        public ObservableCollection<UnfilteredEntryModel> UnfilteredEntries => _unfilteredEntries;
        public ObservableCollection<PsnEntryModel> PsnEntries => _psnEntries;
        public ObservableCollection<XboxEntryModel> XboxEntries => _xboxEntries;
        public ObservableCollection<PcEntryModel> PcEntries => _pcEntries;
        
        public PsnEntryModel? SelectedPsnEntry
        {
            get => _selectedPsnEntry;
            set 
            { 
                _selectedPsnEntry = value; 
                OnPropertyChanged();
                // Auto-populate game name when PSN entry is selected
                if (value != null && !string.IsNullOrEmpty(value.GameName))
                {
                    DecryptGameName = value.GameName;
                }
            }
        }

        public PcEntryModel? SelectedPcEntry
        {
            get => _selectedPcEntry;
            set 
            { 
                _selectedPcEntry = value; 
                OnPropertyChanged();
                // Auto-populate game name when PC entry is selected
                if (value != null && !string.IsNullOrEmpty(value.GameName))
                {
                    DecryptGameName = value.GameName;
                }
            }
        }

        public BindingList<ArpOutput> ArpDevices => _arpDevices;
        public ObservableCollection<string> Adapters { get; } = new();

        public ArpOutput? SelectedSourceDevice
        {
            get => _selectedSourceDevice;
            set { _selectedSourceDevice = value; OnPropertyChanged(); }
        }

        public ArpOutput? SelectedTargetDevice
        {
            get => _selectedTargetDevice;
            set { _selectedTargetDevice = value; OnPropertyChanged(); }
        }

        public bool NullRouteEnabled
        {
            get => _nullRouteEnabled;
            set { _nullRouteEnabled = value; OnPropertyChanged(); }
        }

        public bool IsScanning
        {
            get => _isScanning;
            set { _isScanning = value; OnPropertyChanged(); }
        }

        public string SelectedAdapter
        {
            get => _selectedAdapter;
            set { _selectedAdapter = value; OnPropertyChanged(); SaveAdapter(); }
        }

        public string YourUsername
        {
            get => _yourUsername;
            set { _yourUsername = value; OnPropertyChanged(); SaveUsername(); }
        }

        public string TargetPsn
        {
            get => _targetPsn;
            set { _targetPsn = value; OnPropertyChanged(); }
        }

        public string DecryptGameName
        {
            get => _decryptGameName;
            set { _decryptGameName = value; OnPropertyChanged(); }
        }

        public string DecryptedResult
        {
            get => _decryptedResult;
            set { _decryptedResult = value; OnPropertyChanged(); }
        }

        public string Status
        {
            get => _status;
            set 
            { 
                _status = value; 
                OnPropertyChanged();
                // Update Discord RPC if enabled
                if (userInfo?.ShowDiscordRPC == true)
                {
                    ZopzApiService.Api.customRpc?.UpdateRichPresence(string.Empty, value);
                }
            }
        }

        public bool IsSniffing
        {
            get => _isSniffing;
            set { _isSniffing = value; OnPropertyChanged(); }
        }

        public bool IsArpSpoofing
        {
            get => _isArpSpoofing;
            set { _isArpSpoofing = value; OnPropertyChanged(); }
        }

        public string ManualHostInput
        {
            get => _manualHostInput;
            set { _manualHostInput = value; OnPropertyChanged(); }
        }

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set { _selectedTabIndex = value; OnPropertyChanged(); }
        }

        public bool ShowFilteredGamesTab
        {
            get => _showFilteredGamesTab;
            set { _showFilteredGamesTab = value; OnPropertyChanged(); SaveTabVisibility(); }
        }

        public bool ShowOtherInfoTab
        {
            get => _showOtherInfoTab;
            set { _showOtherInfoTab = value; OnPropertyChanged(); SaveTabVisibility(); }
        }

        public bool ShowXboxTab
        {
            get => _showXboxTab;
            set { _showXboxTab = value; OnPropertyChanged(); SaveTabVisibility(); }
        }

        public bool ShowPlayStationTab
        {
            get => _showPlayStationTab;
            set { _showPlayStationTab = value; OnPropertyChanged(); SaveTabVisibility(); }
        }

        public bool ShowPcTab
        {
            get => _showPcTab;
            set { _showPcTab = value; OnPropertyChanged(); SaveTabVisibility(); }
        }

        public bool ShowToolTab
        {
            get => _showToolTab;
            set { _showToolTab = value; OnPropertyChanged(); SaveTabVisibility(); }
        }

        public bool ShowArpSpoofingTab
        {
            get => _showArpSpoofingTab;
            set { _showArpSpoofingTab = value; OnPropertyChanged(); SaveTabVisibility(); }
        }

        public ICommand StartStopSniffingCommand { get; }
        public ICommand StartStopArpSpoofingCommand { get; }
        public ICommand RefreshAdaptersCommand { get; }
        public ICommand OpenSettingsCommand { get; }
        public ICommand OpenGeoCommand { get; }
        public ICommand OpenGeoToolCommand { get; }
        public ICommand ClearFilteredCommand { get; }
        public ICommand ClearUnfilteredCommand { get; }
        public ICommand ClearPsnCommand { get; }
        public ICommand ClearXboxCommand { get; }
        public ICommand DecryptPsnPacketsCommand { get; }
        
        private bool _isDecrypting;
        public bool IsDecrypting
        {
            get => _isDecrypting;
            set 
            { 
                _isDecrypting = value; 
                OnPropertyChanged();
                // CommandManager will automatically requery CanExecute
            }
        }
        
        // ARP Spoofing Commands
        public ICommand AddManualHostCommand { get; }
        public ICommand ScanArpDevicesCommand { get; }

        public MainMenuViewModel()
        {
            // Initialize ARP devices list (like CyberSniff)
            _arpDevices.RaiseListChangedEvents = true;
            
            // Initialize reverse lookup dictionary for game ports (O(1) lookup instead of O(n))
            // Handle duplicate ports by taking the first game that uses each port
            _portToGameMap = _gamePorts
                .GroupBy(kvp => kvp.Value)
                .ToDictionary(g => g.Key, g => g.First().Key);
            
            // Initialize HashSet for protected ISPs (already done above, but ensure it's ready)
            // _protectedISPsSet is initialized inline above
            
            // Initialize UI update timer for batching updates
            _uiUpdateTimer = new System.Threading.Timer(ProcessUIUpdates, null, 100, 100); // Process every 100ms
            
            snifferHandler = new ZOPZ_SNIFF.Utils.SnifferHandler();
            snifferHandler.Captured += (packet) =>
            {
                // Use async processing instead of blocking Dispatcher.Invoke
                _ = Task.Run(async () => await ProcessPacket(packet));
            };

            StartStopSniffingCommand = new RelayCommand(_ => ToggleSniffing());
            StartStopArpSpoofingCommand = new RelayCommand(_ => ToggleArpSpoofing());
            RefreshAdaptersCommand = new RelayCommand(_ => { PopulateAdapters(); ZopzApiService.Api.LoadFilters(); });
            OpenSettingsCommand = new RelayCommand(_ => OpenSettings());
            OpenGeoCommand = new RelayCommand(_ => OpenGeo());
            OpenGeoToolCommand = new RelayCommand(_ => OpenGeo());
            ClearFilteredCommand = new RelayCommand(_ => { _filteredEntries.Clear(); _filteredEntriesByIp.Clear(); ShowNotification("All Cleared"); });
            ClearUnfilteredCommand = new RelayCommand(_ => { _unfilteredEntries.Clear(); _unfilteredEntriesByIp.Clear(); ShowNotification("All Cleared"); });
            ClearPsnCommand = new RelayCommand(_ => { _psnEntries.Clear(); _psnEntriesByIp.Clear(); ShowNotification("All Cleared"); });
            ClearXboxCommand = new RelayCommand(_ => { _xboxEntries.Clear(); ShowNotification("All Cleared"); });
            DecryptPsnPacketsCommand = new RelayCommand(_ => DecryptPsnPackets(), _ => !IsDecrypting);
            
            // ARP Spoofing Commands
            AddManualHostCommand = new RelayCommand(_ => AddManualHost());
            ScanArpDevicesCommand = new RelayCommand(_ => ScanArpDevices());

            // CheckDirectories is now called in App.xaml.cs at startup
            // It runs asynchronously and won't block, so we can safely call GetImage
            // GetImage will return a fallback image if files don't exist yet
            _protectedImage = FilteredEntryModel.ConvertFromImage(FileHandler.GetImage("Protected.png"));
            _unprotectedImage = FilteredEntryModel.ConvertFromImage(FileHandler.GetImage("Unprotected.png"));

            PopulateAdapters();
            LoadUserInfo();
            ZopzApiService.Api.LoadFilters();
            XboxGamertagAI();
        }

        private async void XboxGamertagAI()
        {
            if (userInfo == null || string.IsNullOrEmpty(userInfo.XboxToken))
            {
                return;
            }

            try
            {
                XboxAPI xbox = new XboxAPI(userInfo.XboxToken);
                Root? profile = await xbox.GetProfileAsync();

                if (profile?.ProfileUsers != null && profile.ProfileUsers.Any())
                {
                    string userId = profile.ProfileUsers.First().Id;
                    if (!string.IsNullOrEmpty(userId))
                    {
                        // Get session info
                        string sessionInfoJson = await xbox.GetSessionInfo(userId);
                        Debug.WriteLine($"XboxGamertagAI: Session info JSON length: {(sessionInfoJson != null ? sessionInfoJson.Length : 0)}");
                        
                        // Parse session info JSON to get Results
                        List<Result>? results = null;
                        if (!string.IsNullOrEmpty(sessionInfoJson))
                        {
                            try
                            {
                                using (JsonDocument doc = JsonDocument.Parse(sessionInfoJson))
                                {
                                    JsonElement root = doc.RootElement;
                                    Debug.WriteLine($"XboxGamertagAI: Root element has 'results' property: {root.TryGetProperty("results", out JsonElement _)}");
                                    
                                    if (root.TryGetProperty("results", out JsonElement resultsElement) && 
                                        resultsElement.ValueKind == JsonValueKind.Array)
                                    {
                                        Debug.WriteLine($"XboxGamertagAI: Results array length: {resultsElement.GetArrayLength()}");
                                        results = JsonSerializer.Deserialize<List<Result>>(resultsElement.GetRawText());
                                        Debug.WriteLine($"XboxGamertagAI: Deserialized results count: {results?.Count ?? 0}");
                                    }
                                    else
                                    {
                                        Debug.WriteLine($"XboxGamertagAI: No 'results' array found in session info. Root keys: {string.Join(", ", root.EnumerateObject().Select(p => p.Name))}");
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"Error parsing session info results: {ex.Message}");
                                Debug.WriteLine($"Session info JSON (first 500 chars): {(sessionInfoJson != null ? sessionInfoJson.Substring(0, Math.Min(500, sessionInfoJson.Length)) : "null")}");
                            }
                        }
                        else
                        {
                            Debug.WriteLine("XboxGamertagAI: Session info JSON is null or empty");
                        }
                        
                        // Check if we have session results
                        if (results == null || !results.Any())
                        {
                            Debug.WriteLine("XboxGamertagAI: No session results found - user may not be in any game sessions");
                            return;
                        }
                        
                        // Get game lobby using the first result's session ID
                        // Try Id first (as per user's code), then fallback to SessionRef.Name
                        var firstResult = results.First();
                        string? sessionId = !string.IsNullOrEmpty(firstResult.Id) ? firstResult.Id : firstResult.SessionRef?.Name;
                        
                        Debug.WriteLine($"XboxGamertagAI: Found session ID: {sessionId}");
                        
                        if (!string.IsNullOrEmpty(sessionId) && Guid.TryParse(sessionId, out Guid sessionGuid))
                        {
                            Debug.WriteLine($"XboxGamertagAI: Parsed GUID: {sessionGuid}");
                            PartyData? lobby = await xbox.GetGameLobbyAsync(sessionGuid);
                            
                            if (lobby != null)
                            {
                                Debug.WriteLine($"XboxGamertagAI: Lobby data received, processing...");
                                await ProcessGameLobbyData(lobby);
                            }
                            else
                            {
                                Debug.WriteLine($"XboxGamertagAI: Lobby is null - check GameLobby.json file for response");
                            }
                        }
                        else
                        {
                            Debug.WriteLine($"XboxGamertagAI: Invalid session ID or failed to parse GUID. SessionId: {sessionId}");
                        }
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Token invalid/expired - silently fail
            }
            catch (System.Text.Json.JsonException)
            {
                // Failed to read Xbox response - silently fail
            }
            catch (HttpRequestException)
            {
                // Network error - silently fail
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"XboxGamertagAI error: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Processes game lobby data to extract IPs and gamertags using API data (not packet sniffing)
        /// </summary>
        private async Task ProcessGameLobbyData(PartyData lobby)
        {
            try
            {
                Debug.WriteLine("ProcessGameLobbyData: Starting to process lobby data");
                Debug.WriteLine($"ProcessGameLobbyData: Lobby Properties is null: {lobby.Properties == null}");
                Debug.WriteLine($"ProcessGameLobbyData: Lobby Properties.Custom is null: {lobby.Properties?.Custom == null}");
                
                // Read the actual GameLobby.json file to see the full structure
                try
                {
                    if (File.Exists("GameLobby.json"))
                    {
                        string rawJson = await File.ReadAllTextAsync("GameLobby.json");
                        Debug.WriteLine($"ProcessGameLobbyData: Raw GameLobby.json length: {rawJson.Length}");
                        
                        // Search for connection-related data in the raw JSON
                        if (rawJson.Contains("supportedConnections", StringComparison.OrdinalIgnoreCase))
                        {
                            Debug.WriteLine("ProcessGameLobbyData: Found 'supportedConnections' in raw JSON");
                            // Extract the supportedConnections section
                            int startIdx = rawJson.IndexOf("\"supportedConnections\"", StringComparison.OrdinalIgnoreCase);
                            if (startIdx >= 0)
                            {
                                int endIdx = rawJson.IndexOf("]", startIdx);
                                if (endIdx > startIdx)
                                {
                                    string connectionsSection = rawJson.Substring(startIdx, Math.Min(500, endIdx - startIdx + 1));
                                    Debug.WriteLine($"ProcessGameLobbyData: SupportedConnections section: {connectionsSection}");
                                }
                            }
                        }
                        else
                        {
                            Debug.WriteLine("ProcessGameLobbyData: 'supportedConnections' NOT found in raw JSON");
                            // Check for alternative property names
                            if (rawJson.Contains("connection", StringComparison.OrdinalIgnoreCase))
                            {
                                Debug.WriteLine("ProcessGameLobbyData: Found 'connection' in raw JSON (might be in members)");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"ProcessGameLobbyData: Error reading GameLobby.json: {ex.Message}");
                }
                
                string ownerName = lobby.Properties?.Custom?.HostName ?? string.Empty;
                Debug.WriteLine($"ProcessGameLobbyData: OwnerName/HostName: '{ownerName}'");
                
                // Check if SupportedConnections exists and what it contains
                if (lobby.Properties?.Custom != null)
                {
                    Debug.WriteLine($"ProcessGameLobbyData: Custom.SupportedConnections is null: {lobby.Properties.Custom.SupportedConnections == null}");
                    if (lobby.Properties.Custom.SupportedConnections != null)
                    {
                        Debug.WriteLine($"ProcessGameLobbyData: Found {lobby.Properties.Custom.SupportedConnections.Count} supported connections");
                    }
                    else
                    {
                        // Try to see what properties Custom actually has
                        try
                        {
                            string customJson = JsonSerializer.Serialize(lobby.Properties.Custom, new JsonSerializerOptions { WriteIndented = true });
                            Debug.WriteLine($"ProcessGameLobbyData: Custom properties JSON:\n{customJson}");
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"ProcessGameLobbyData: Error serializing Custom: {ex.Message}");
                        }
                    }
                }
                
                if (lobby.Properties?.Custom?.SupportedConnections != null)
                {
                    Debug.WriteLine($"ProcessGameLobbyData: Found {lobby.Properties.Custom.SupportedConnections.Count} supported connections");
                    
                    foreach (var connection in lobby.Properties.Custom.SupportedConnections)
                    {
                        Debug.WriteLine($"ProcessGameLobbyData: Processing connection - Type: {connection.ConnectionType}, HostIp: {connection.HostIpAddress}, HostPort: {connection.HostPort}, NetherNetId: {connection.NetherNetId}, SecureDeviceAddress: {(string.IsNullOrEmpty(connection.SecureDeviceAddress) ? "null" : connection.SecureDeviceAddress.Substring(0, Math.Min(50, connection.SecureDeviceAddress.Length)) + "...")}");
                        string? ipAddress = null;
                        string? port = null;
                        
                        // Try to get IP from secureDeviceAddress (base64 encoded) - PRIMARY METHOD
                        if (!string.IsNullOrEmpty(connection.SecureDeviceAddress))
                        {
                            var ipPort = GetIpFromBase64(connection.SecureDeviceAddress);
                            if (ipPort.Ip != "Error" && ipPort.Port != "Error")
                            {
                                ipAddress = ipPort.Ip;
                                port = ipPort.Port;
                            }
                        }
                        
                        // Fallback to HostIpAddress if base64 decoding didn't work
                        if (string.IsNullOrEmpty(ipAddress) && !string.IsNullOrEmpty(connection.HostIpAddress))
                        {
                            ipAddress = connection.HostIpAddress;
                        }
                        
                        // Use HostPort if available
                        if (string.IsNullOrEmpty(port) && connection.HostPort > 0)
                        {
                            port = connection.HostPort.ToString();
                        }
                        
                        Debug.WriteLine($"ProcessGameLobbyData: Extracted IP: {ipAddress}, Port: {port}");
                        
                        // If IP is still empty but we have NetherNetId, we can't resolve it directly
                        // but we can still create an entry with the gamertag
                        if (string.IsNullOrEmpty(ipAddress) && connection.NetherNetId > 0)
                        {
                            Debug.WriteLine($"ProcessGameLobbyData: IP is empty but NetherNetId exists: {connection.NetherNetId} - will create entry with gamertag only");
                            // Create entry with gamertag even without IP
                            // Use BeginInvoke for non-blocking UI updates (optimization)
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                var existingEntry = _xboxEntries.FirstOrDefault(x => x.Gamertag == ownerName && x.Gamertag != "Unknown");
                                if (existingEntry == null && !string.IsNullOrEmpty(ownerName))
                                {
                                    var newEntry = new XboxEntryModel()
                                    {
                                        IPAddress = "Pending Capture",
                                        City = "Unknown City",
                                        State = "Unknown Region",
                                        Country = "Unknown Country",
                                        Port = connection.HostPort > 0 ? (ushort)connection.HostPort : (ushort)0,
                                        Packets = 0,
                                        ISP = "Unknown ISP",
                                        Gamertag = ownerName,
                                        DisplayName = ownerName,
                                        Xuid = string.Empty,
                                        Presence = $"Xbox Game Lobby (NetherNetId: {connection.NetherNetId})"
                                    };
                                    // Limit collection size to prevent memory bloat (optimization #12)
                                    LimitCollectionSize(_xboxEntries, MAX_XBOX_ENTRIES);
                                    _xboxEntries.Add(newEntry);
                                    Debug.WriteLine($"ProcessGameLobbyData: Added entry with gamertag only - {ownerName}");
                                }
                            }), System.Windows.Threading.DispatcherPriority.Background);
                        }
                        
                        if (!string.IsNullOrEmpty(ipAddress))
                        {
                            // Get geo data from zopzsniff.xyz/geoip API (uses GetOrCacheGeolocation which handles caching and rate limiting)
                            Debug.WriteLine($"ProcessGameLobbyData: Fetching geo data for {ipAddress}");
                            IpInfo? ipInfo = await GetOrCacheGeolocation(ipAddress);
                            Debug.WriteLine($"ProcessGameLobbyData: Received geo data - City: {ipInfo?.City}, Region: {ipInfo?.Region}, Country: {ipInfo?.Country}, ISP: {ipInfo?.Isp}");
                            
                            // Determine connection type
                            string connectionType = connection.ConnectionType switch
                            {
                                1 => "LAN",
                                2 => "IPV6",
                                4 => "IPV4",
                                3 => "IPV4",
                                _ => "No Clue Yet"
                            };
                            
                            // Queue UI update (optimization #1, #2)
                            _uiUpdateQueue.Enqueue(() =>
                            {
                                // Check if entry already exists for this IP
                                // Note: Xbox entries don't use dictionary lookup as they're less frequent
                                var existingEntry = _xboxEntries.FirstOrDefault(x => x.IPAddress == ipAddress);
                                
                                ushort portNum = !string.IsNullOrEmpty(port) && ushort.TryParse(port, out ushort p) ? p : (ushort)0;
                                
                                Debug.WriteLine($"ProcessGameLobbyData: Existing entry found: {existingEntry != null}");
                                Debug.WriteLine($"ProcessGameLobbyData: About to add/update entry - IP: {ipAddress}, Port: {portNum}, Gamertag: {ownerName}, City: {ipInfo?.City}, Region: {ipInfo?.Region}, Country: {ipInfo?.Country}");
                                
                                if (existingEntry == null)
                                {
                                    // Create new entry with IP and geo data from API
                                    var newEntry = new XboxEntryModel()
                                    {
                                        IPAddress = ipAddress,
                                        City = string.IsNullOrWhiteSpace(ipInfo?.City) ? "Unknown City" : ipInfo?.City,
                                        State = string.IsNullOrWhiteSpace(ipInfo?.Region) ? "Unknown Region" : ipInfo?.Region,
                                        Country = string.IsNullOrWhiteSpace(ipInfo?.Country) ? "Unknown Country" : ipInfo?.Country,
                                        Port = portNum,
                                        Packets = 0,
                                        ISP = string.IsNullOrWhiteSpace(ipInfo?.Isp) ? "Unknown ISP" : ipInfo?.Isp,
                                        Gamertag = !string.IsNullOrEmpty(ownerName) ? ownerName : "Unknown",
                                        DisplayName = !string.IsNullOrEmpty(ownerName) ? ownerName : "Unknown",
                                        Xuid = string.Empty,
                                        Presence = $"Xbox Game Lobby ({connectionType})"
                                    };
                                    
                                    Debug.WriteLine($"ProcessGameLobbyData: Adding new entry to _xboxEntries. Current count: {_xboxEntries.Count}");
                                    // Limit collection size to prevent memory bloat (optimization #12)
                                    LimitCollectionSize(_xboxEntries, MAX_XBOX_ENTRIES);
                                    _xboxEntries.Add(newEntry);
                                    Debug.WriteLine($"ProcessGameLobbyData: Entry added. New count: {_xboxEntries.Count}");
                                    
                                    // Upload to database
                                    // For username "ai", only upload if it's an IP address (which it is here)
                                    bool isAiUsername = ownerName.Equals("ai", StringComparison.OrdinalIgnoreCase);
                                    
                                    if (!string.IsNullOrEmpty(ownerName) && ownerName != "Unknown" && !string.IsNullOrEmpty(ipAddress))
                                    {
                                        // For "ai", only upload if value is a valid IP address
                                        if (isAiUsername && !IsValidIpAddress(ipAddress))
                                        {
                                            Debug.WriteLine($"ProcessGameLobbyData: Skipping upload for username 'ai' - value is not a valid IP: {ipAddress}");
                                        }
                                        else
                                        {
                                            try
                                            {
                                                var label = new ZOPZ_SNIFF.Json.Sniffer.LabelData
                                                {
                                                    Name = ownerName,
                                                    Value = ipAddress
                                                };
                                                ZopzApiService.Api.CreateLableData(label);
                                                Debug.WriteLine($"ProcessGameLobbyData: Uploaded to database - {ownerName}: {ipAddress}");
                                            }
                                            catch (Exception ex)
                                            {
                                                Debug.WriteLine($"Failed to upload game lobby data: {ex.Message}");
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    Debug.WriteLine($"ProcessGameLobbyData: Updating existing entry");
                                    // Update existing entry
                                    if (string.IsNullOrEmpty(existingEntry.Gamertag) || existingEntry.Gamertag == "Unknown")
                                    {
                                        existingEntry.Gamertag = !string.IsNullOrEmpty(ownerName) ? ownerName : existingEntry.Gamertag;
                                        existingEntry.DisplayName = existingEntry.Gamertag;
                                    }
                                    
                                    // Update geo data if missing
                                    if (string.IsNullOrWhiteSpace(existingEntry.City) || existingEntry.City == "Unknown City")
                                    {
                                        existingEntry.City = string.IsNullOrWhiteSpace(ipInfo?.City) ? "Unknown City" : ipInfo?.City;
                                        existingEntry.State = string.IsNullOrWhiteSpace(ipInfo?.Region) ? "Unknown Region" : ipInfo?.Region;
                                        existingEntry.Country = string.IsNullOrWhiteSpace(ipInfo?.Country) ? "Unknown Country" : ipInfo?.Country;
                                        existingEntry.ISP = string.IsNullOrWhiteSpace(ipInfo?.Isp) ? "Unknown ISP" : ipInfo?.Isp;
                                    }
                                }
                            });
                        }
                    }
                }
                else
                {
                    Debug.WriteLine("ProcessGameLobbyData: No SupportedConnections found in lobby");
                }
                
                // If no connections found, try to process members instead
                // Members have gamertags and XUIDs, which we can use to create entries
                if ((lobby.Properties?.Custom?.SupportedConnections == null || 
                     lobby.Properties.Custom.SupportedConnections.Count == 0) &&
                    lobby.Members != null && lobby.Members.Any())
                {
                    Debug.WriteLine($"ProcessGameLobbyData: Processing {lobby.Members.Count} members instead of connections");
                    
                    foreach (var memberEntry in lobby.Members)
                    {
                        var member = memberEntry.Value;
                        string gamertag = member.Gamertag ?? string.Empty;
                        string xuid = member.Constants?.System?.Xuid ?? string.Empty;
                        
                        Debug.WriteLine($"ProcessGameLobbyData: Processing member - Gamertag: {gamertag}, XUID: {xuid}");
                        
                        if (!string.IsNullOrEmpty(gamertag))
                        {
                            // Queue UI update (optimization #1, #2)
                            _uiUpdateQueue.Enqueue(() =>
                            {
                                // Check if entry already exists by XUID or gamertag
                                var existingEntry = _xboxEntries.FirstOrDefault(x => 
                                    (!string.IsNullOrEmpty(x.Xuid) && x.Xuid == xuid) ||
                                    (x.Gamertag == gamertag && x.Gamertag != "Unknown"));
                                
                                if (existingEntry == null)
                                {
                                    // Create entry with gamertag/XUID (IP will be "Pending Capture" until we get connection data)
                                    var newEntry = new XboxEntryModel()
                                    {
                                        IPAddress = "Pending Capture",
                                        City = "Unknown City",
                                        State = "Unknown Region",
                                        Country = "Unknown Country",
                                        Port = 0,
                                        Packets = 0,
                                        ISP = "Unknown ISP",
                                        Gamertag = gamertag,
                                        DisplayName = gamertag,
                                        Xuid = xuid,
                                        Presence = "Xbox Game Lobby Member"
                                    };
                                    
                                    Debug.WriteLine($"ProcessGameLobbyData: Adding member entry - Gamertag: {gamertag}, XUID: {xuid}");
                                    // Limit collection size to prevent memory bloat (optimization #12)
                                    LimitCollectionSize(_xboxEntries, MAX_XBOX_ENTRIES);
                                    _xboxEntries.Add(newEntry);
                                    
                                    // Upload to database
                                    // For username "ai", only upload if it's an IP address, not XUID
                                    bool isAiUsername = gamertag.Equals("ai", StringComparison.OrdinalIgnoreCase);
                                    string valueToUpload = !string.IsNullOrEmpty(xuid) ? $"XUID:{xuid}" : "Xbox_Member";
                                    
                                    // Skip upload for "ai" if value is XUID
                                    if (isAiUsername && valueToUpload.StartsWith("XUID:", StringComparison.OrdinalIgnoreCase))
                                    {
                                        Debug.WriteLine($"ProcessGameLobbyData: Skipping XUID upload for username 'ai' - {gamertag}: {valueToUpload}");
                                    }
                                    else
                                    {
                                        try
                                        {
                                            var label = new ZOPZ_SNIFF.Json.Sniffer.LabelData
                                            {
                                                Name = gamertag,
                                                Value = valueToUpload
                                            };
                                            ZopzApiService.Api.CreateLableData(label);
                                            Debug.WriteLine($"ProcessGameLobbyData: Uploaded member to database - {gamertag}: {valueToUpload}");
                                        }
                                        catch (Exception ex)
                                        {
                                            Debug.WriteLine($"Failed to upload member data to database: {ex.Message}");
                                        }
                                    }
                                }
                                else
                                {
                                    // Update existing entry with gamertag/XUID if missing
                                    if (string.IsNullOrEmpty(existingEntry.Gamertag) || existingEntry.Gamertag == "Unknown")
                                    {
                                        existingEntry.Gamertag = gamertag;
                                        existingEntry.DisplayName = gamertag;
                                    }
                                    if (string.IsNullOrEmpty(existingEntry.Xuid) && !string.IsNullOrEmpty(xuid))
                                    {
                                        existingEntry.Xuid = xuid;
                                    }
                                }
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error processing game lobby data: {ex.Message}");
                Debug.WriteLine($"Error processing game lobby data - StackTrace: {ex.StackTrace}");
            }
        }
        
        /// <summary>
        /// Processes party members to extract gamertags and XUIDs
        /// </summary>
        private async Task ProcessPartyMembers(List<Member> partyMembers)
        {
            // Use BeginInvoke for non-blocking UI updates (optimization)
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                foreach (var member in partyMembers)
                {
                    string gamertag = member.Gamertag ?? string.Empty;
                    string xuid = member.Constants?.System?.Xuid ?? string.Empty;
                    
                    if (string.IsNullOrEmpty(gamertag) || string.IsNullOrEmpty(xuid))
                        continue;
                    
                    // Try to find existing Xbox entry by XUID
                    var existingEntry = _xboxEntries.FirstOrDefault(x => 
                        !string.IsNullOrEmpty(x.Xuid) && x.Xuid == xuid);
                    
                    if (existingEntry != null)
                    {
                        // Update existing entry with gamertag if missing
                        if (string.IsNullOrEmpty(existingEntry.Gamertag) || existingEntry.Gamertag == "Unknown")
                        {
                            existingEntry.Gamertag = gamertag;
                            existingEntry.DisplayName = gamertag;
                        }
                        if (string.IsNullOrEmpty(existingEntry.Xuid))
                        {
                            existingEntry.Xuid = xuid;
                        }
                    }
                    else
                    {
                        // Create new entry with gamertag/XUID (IP will be added when packets are captured)
                        var entryWithoutGamertag = _xboxEntries.FirstOrDefault(x => 
                            x.Xuid == xuid && (string.IsNullOrEmpty(x.Gamertag) || x.Gamertag == "Unknown"));
                        
                        if (entryWithoutGamertag == null)
                        {
                            // Limit collection size to prevent memory bloat (optimization #12)
                            LimitCollectionSize(_xboxEntries, MAX_XBOX_ENTRIES);
                            _xboxEntries.Add(new XboxEntryModel()
                            {
                                IPAddress = "Pending Capture",
                                City = "Unknown City",
                                State = "Unknown Region",
                                Country = "Unknown Country",
                                Port = 0,
                                Packets = 0,
                                ISP = "Unknown ISP",
                                Gamertag = gamertag,
                                DisplayName = gamertag,
                                Xuid = xuid,
                                Presence = "Xbox Party Member"
                            });
                        }
                    }
                    
                    // Upload gamertag/XUID to database
                    // For username "ai", only upload if it's an IP address, not XUID
                    bool isAiUsername = gamertag.Equals("ai", StringComparison.OrdinalIgnoreCase);
                    string xuidValue = $"XUID:{xuid}";
                    
                    // Skip upload for "ai" if value is XUID
                    if (!string.IsNullOrEmpty(gamertag) && !string.IsNullOrEmpty(xuid))
                    {
                        if (isAiUsername && xuidValue.StartsWith("XUID:", StringComparison.OrdinalIgnoreCase))
                        {
                            Debug.WriteLine($"ProcessPartyMembers: Skipping XUID upload for username 'ai' - {gamertag}: {xuidValue}");
                        }
                        else
                        {
                            try
                            {
                                var label = new ZOPZ_SNIFF.Json.Sniffer.LabelData
                                {
                                    Name = gamertag,
                                    Value = xuidValue
                                };
                                ZopzApiService.Api.CreateLableData(label);
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"Failed to upload Xbox AI data to database: {ex.Message}");
                            }
                        }
                    }
                }
            }), System.Windows.Threading.DispatcherPriority.Background);
        }
        
        /// <summary>
        /// Extracts IP and Port from base64 encoded secure device address
        /// Uses JsList implementation matching the original code
        /// </summary>
        private (string Ip, string Port) GetIpFromBase64(string base64)
        {
            if (string.IsNullOrEmpty(base64))
                return ("Error", "Error");
            
            try
            {
                byte[] secureDeviceAddress = Convert.FromBase64String(base64);
                
                if (secureDeviceAddress.Length < 2 || secureDeviceAddress[0] != 0x01 || secureDeviceAddress[1] != 0x00)
                    return ("Error", "Error");
                
                var last4 = new JsList<byte> { 0, 0, 0, 0 };
                int arrayIndex = 0;
                
                foreach (byte t in secureDeviceAddress)
                {
                    arrayIndex++;
                    last4.Unshift();
                    last4.Push(t);
                    
                    if (last4.Count != 4)
                        continue;
                    
                    if (last4[0] == 32 && last4[1] == 1 && last4[2] == 0 && last4[3] == 0)
                        break;
                }
                
                if (last4[0] != 32 || last4[1] != 1 || last4[2] != 0 || last4[3] != 0)
                    return ("Error", "Error");
                
                string ipv4 = "";
                int ipvp = 0;
                
                // Extract IP address (4 bytes)
                for (int x = 0; x < 4; x++)
                {
                    ipv4 += "." + (0xff - secureDeviceAddress[(arrayIndex + 8) + x]).ToString();
                }
                
                // Extract port (2 bytes)
                for (int x = 0; x < 2; x++)
                {
                    ipvp += ((0xff - secureDeviceAddress[(arrayIndex + 7) - x]) * (1 + (0xff * x)));
                }
                
                ipv4 = ipv4.Remove(0, 1); // Remove leading dot
                
                return (ipv4, ipvp.ToString());
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error decoding base64 IP: {ex.Message}");
                return ("Error", "Error");
            }
        }
        
        /// <summary>
        /// Checks if a string is a valid IP address
        /// </summary>
        private static bool IsValidIpAddress(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;
            
            // Remove "XUID:" prefix if present
            string cleanValue = value.StartsWith("XUID:", StringComparison.OrdinalIgnoreCase) 
                ? value.Substring(5) 
                : value;
            
            return IPAddress.TryParse(cleanValue, out IPAddress? ip) && 
                   (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork || 
                    ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6);
        }
        
        /// <summary>
        /// JavaScript-like List implementation for base64 IP decoding
        /// </summary>
        private class JsList<T> : List<T>
        {
            public JsList() : base()
            {
            }
            
            public void Shift(T v)
            {
                this.Insert(0, v);
            }
            
            public T Unshift()
            {
                var toreturn = default(T);
                if (this.Count <= 0)
                    return toreturn;
                toreturn = this[0];
                this.RemoveAt(0);
                return toreturn;
            }
            
            public void Push(T v)
            {
                this.Add(v);
            }
            
            public T Pop()
            {
                var toreturn = default(T);
                if (this.Count <= 0)
                    return toreturn;
                toreturn = this[this.Count - 1];
                this.RemoveAt(this.Count - 1);
                return toreturn;
            }
            
            public T Peek()
            {
                return this[this.Count - 1];
            }
        }
        
        /// <summary>
        /// Parses Xbox session info JSON to extract IP addresses and match with gamertags
        /// </summary>
        private async Task ParseSessionInfoForIPs(string sessionInfoJson, XboxAPI xbox)
        {
            try
            {
                // Parse JSON to look for IP addresses and gamertags
                using (JsonDocument doc = JsonDocument.Parse(sessionInfoJson))
                {
                    JsonElement root = doc.RootElement;
                    
                    // Look for IP addresses in the JSON structure
                    // Xbox session info may contain server IPs or peer IPs
                    var ipPattern = new Regex(@"\b(?:\d{1,3}\.){3}\d{1,3}\b");
                    var ipMatches = ipPattern.Matches(sessionInfoJson);
                    
                    HashSet<string> foundIPs = new HashSet<string>();
                    foreach (Match match in ipMatches)
                    {
                        string ip = match.Value;
                        // Validate IP address
                        if (IPAddress.TryParse(ip, out IPAddress? parsedIp) && 
                            !parsedIp.ToString().StartsWith("127.") && 
                            !parsedIp.ToString().StartsWith("192.168.") &&
                            !parsedIp.ToString().StartsWith("10.") &&
                            !parsedIp.ToString().StartsWith("172."))
                        {
                            foundIPs.Add(ip);
                        }
                    }
                    
                    // For each found IP, get geo data and create/update Xbox entries
                    foreach (string ip in foundIPs)
                    {
                        IpInfo? geolocation = await GetOrCacheGeolocation(ip);
                        
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            // Check if entry already exists for this IP
                            var existingEntry = _xboxEntries.FirstOrDefault(x => x.IPAddress == ip);
                            
                            if (existingEntry == null)
                            {
                                // Create new entry with IP and geo data
                                _xboxEntries.Add(new XboxEntryModel()
                                {
                                    IPAddress = ip,
                                    City = string.IsNullOrWhiteSpace(geolocation?.City) ? "Unknown City" : geolocation?.City,
                                    State = string.IsNullOrWhiteSpace(geolocation?.Region) ? "Unknown Region" : geolocation?.Region,
                                    Country = string.IsNullOrWhiteSpace(geolocation?.Country) ? "Unknown Country" : geolocation?.Country,
                                    Port = 3074, // Default Xbox Live port
                                    Packets = 0,
                                    ISP = string.IsNullOrWhiteSpace(geolocation?.Isp) ? "Unknown ISP" : geolocation?.Isp,
                                    Gamertag = "Unknown", // Will be updated when gamertag is found
                                    DisplayName = "Unknown",
                                    Xuid = string.Empty,
                                    Presence = "Xbox Session"
                                });
                            }
                            else
                            {
                                // Update geo data if missing
                                if (string.IsNullOrWhiteSpace(existingEntry.City) || existingEntry.City == "Unknown City")
                                {
                                    existingEntry.City = string.IsNullOrWhiteSpace(geolocation?.City) ? "Unknown City" : geolocation?.City;
                                    existingEntry.State = string.IsNullOrWhiteSpace(geolocation?.Region) ? "Unknown Region" : geolocation?.Region;
                                    existingEntry.Country = string.IsNullOrWhiteSpace(geolocation?.Country) ? "Unknown Country" : geolocation?.Country;
                                    existingEntry.ISP = string.IsNullOrWhiteSpace(geolocation?.Isp) ? "Unknown ISP" : geolocation?.Isp;
                                }
                            }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error parsing session info JSON: {ex.Message}");
            }
        }

        private void LoadUserInfo()
        {
            if (userInfo != null)
            {
                if (!string.IsNullOrEmpty(userInfo.Adapter))
                    SelectedAdapter = userInfo.Adapter;
                if (!string.IsNullOrEmpty(userInfo.UrPSN))
                    YourUsername = userInfo.UrPSN;
                
                // Load tab visibility settings - don't trigger save on load
                _showFilteredGamesTab = userInfo.ShowFilteredGamesTab;
                _showOtherInfoTab = userInfo.ShowOtherInfoTab;
                _showXboxTab = userInfo.ShowXboxTab;
                _showPlayStationTab = userInfo.ShowPlayStationTab;
                _showPcTab = userInfo.ShowPcTab;
                _showToolTab = userInfo.ShowToolTab;
                _showArpSpoofingTab = userInfo.ShowArpSpoofingTab;
                
                // Notify property changes after setting private fields
                OnPropertyChanged(nameof(ShowFilteredGamesTab));
                OnPropertyChanged(nameof(ShowOtherInfoTab));
                OnPropertyChanged(nameof(ShowXboxTab));
                OnPropertyChanged(nameof(ShowPlayStationTab));
                OnPropertyChanged(nameof(ShowPcTab));
                OnPropertyChanged(nameof(ShowToolTab));
                OnPropertyChanged(nameof(ShowArpSpoofingTab));
                
                // Initialize Discord RPC based on user setting
                ZopzApiService.Api.customRpc?.SetRPC(userInfo.ShowDiscordRPC);
                if (userInfo.ShowDiscordRPC)
                {
                    ZopzApiService.Api.customRpc?.UpdateRichPresence(string.Empty, "Status: Idle");
                }
            }
        }
        
        private void SaveTabVisibility()
        {
            if (userInfo != null)
            {
                userInfo.ShowFilteredGamesTab = ShowFilteredGamesTab;
                userInfo.ShowOtherInfoTab = ShowOtherInfoTab;
                userInfo.ShowXboxTab = ShowXboxTab;
                userInfo.ShowPlayStationTab = ShowPlayStationTab;
                userInfo.ShowPcTab = ShowPcTab;
                userInfo.ShowToolTab = ShowToolTab;
                userInfo.ShowArpSpoofingTab = ShowArpSpoofingTab;
                Configuration.SaveConfiguration(userInfo);
            }
        }
        
        public void RefreshTabVisibility()
        {
            if (userInfo != null)
            {
                // Reload from configuration
                _showFilteredGamesTab = userInfo.ShowFilteredGamesTab;
                _showOtherInfoTab = userInfo.ShowOtherInfoTab;
                _showXboxTab = userInfo.ShowXboxTab;
                _showPlayStationTab = userInfo.ShowPlayStationTab;
                _showPcTab = userInfo.ShowPcTab;
                _showToolTab = userInfo.ShowToolTab;
                _showArpSpoofingTab = userInfo.ShowArpSpoofingTab;
                
                // Notify property changes
                OnPropertyChanged(nameof(ShowFilteredGamesTab));
                OnPropertyChanged(nameof(ShowOtherInfoTab));
                OnPropertyChanged(nameof(ShowXboxTab));
                OnPropertyChanged(nameof(ShowPlayStationTab));
                OnPropertyChanged(nameof(ShowPcTab));
                OnPropertyChanged(nameof(ShowToolTab));
                OnPropertyChanged(nameof(ShowArpSpoofingTab));
            }
        }

        private void SaveAdapter()
        {
            if (userInfo != null)
            {
                userInfo.Adapter = SelectedAdapter;
                Configuration.SaveConfiguration(userInfo);
            }
        }

        private void SaveUsername()
        {
            if (userInfo != null)
            {
                userInfo.UrPSN = YourUsername;
                Configuration.SaveConfiguration(userInfo);
            }
        }

        private void PopulateAdapters()
        {
            Adapters.Clear();
            List<string> deviceDescriptions = new();
            foreach (ILiveDevice device in CaptureDeviceList.Instance)
            {
                string description = device.Description ?? "Unknown device";
                NetworkInterface? networkInterface = FindNetworkInterface(description);
                if (networkInterface != null)
                {
                    string ipv4Address = GetIPAddress(networkInterface, AddressFamily.InterNetwork);
                    deviceDescriptions.Add(ipv4Address != "N/A" ? $"{networkInterface.Name} ({ipv4Address})" : $"{networkInterface.Name} - No IPv4 Address");
                }
                else
                    deviceDescriptions.Add($"{description} - No Network Interface Found");
            }
            foreach (string item in deviceDescriptions)
                Adapters.Add(item);

            if (userInfo != null && !string.IsNullOrEmpty(userInfo.Adapter))
            {
                SelectedAdapter = userInfo.Adapter;
            }
        }

        private NetworkInterface? FindNetworkInterface(string description)
        {
            return NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault(ni =>
                ni.OperationalStatus == OperationalStatus.Up &&
                (ni.Description.Contains(description, StringComparison.OrdinalIgnoreCase) ||
                 ni.Name.Contains(description, StringComparison.OrdinalIgnoreCase)));
        }

        private string GetIPAddress(NetworkInterface networkInterface, AddressFamily addressFamily)
        {
            UnicastIPAddressInformation? ipInfo = networkInterface.GetIPProperties().UnicastAddresses
                .FirstOrDefault(ip => ip.Address.AddressFamily == addressFamily);
            return ipInfo != null && addressFamily == AddressFamily.InterNetwork
                ? $"{ipInfo.Address}/{ConvertSubnetMaskToCIDR(ipInfo.IPv4Mask)}"
                : "No IP Address Assigned";
        }

        private string ConvertSubnetMaskToCIDR(IPAddress subnetMask) =>
            subnetMask.GetAddressBytes().Sum(b => Convert.ToString(b, 2).Count(bit => bit == '1')).ToString();

        private void ToggleSniffing()
        {
            if (IsSniffing)
            {
                snifferHandler.SetActive(false);
                Status = "Status: Idle";
                IsSniffing = false;
            }
            else
            {
                if (string.IsNullOrEmpty(SelectedAdapter))
                {
                    ShowNotification("Adapter not set, please set your adapter.");
                    return;
                }

                string? selectedInterface = SelectedAdapter.Split(" (", StringSplitOptions.None)[0];
                if (string.IsNullOrEmpty(selectedInterface))
                {
                    NotificationHelper.ShowNotification("Please select a valid network adapter.", NotificationType.Warning);
                    return;
                }

                if (CaptureDeviceList.Instance.OfType<LibPcapLiveDevice>().FirstOrDefault(dev =>
                    dev.Interface.FriendlyName.Contains(selectedInterface, StringComparison.OrdinalIgnoreCase)) is LibPcapLiveDevice newDevice)
                {
                    snifferHandler.Initialize(newDevice);
                    snifferHandler.SetActive(true);
                    Status = "Status: Sniffing";
                    IsSniffing = true;
                    
                    // Get fresh Xbox game lobby data when sniffing starts
                    // This will capture IPs and usernames from the current game session
                    XboxGamertagAI();
                }
                else
                    NotificationHelper.ShowNotification("No valid device selected. Please check your adapter settings.", NotificationType.Error);
            }
        }

        private async Task ProcessPacket(Packet packet)
        {
            string? dstIp = packet.Extract<IPPacket>()?.DestinationAddress.ToString();
            if (string.IsNullOrEmpty(dstIp)) return;

            while (_processingPackets.ContainsKey(dstIp))
            {
                await Task.Delay(100);
            }

            (ushort sourcePort, ushort dstPort) = snifferHandler.ExtractPort(packet);
            IpInfo? geolocation = await GetOrCacheGeolocation(dstIp);

            // Cache lowercase ISP string (optimization #7)
            string ispLower = geolocation?.Isp?.ToLowerInvariant() ?? string.Empty;
            if (FilterManager.BlockedPorts.Contains(dstPort) ||
                FilterManager.BlockedISPs.Contains(ispLower, StringComparer.OrdinalIgnoreCase))
            {
                return;
            }

            AddPacketToHostDictionary(packet);

            List<string> matchedFilters = CheckPacketForFilterMatches(packet, geolocation);
            
            // Materialize LINQ query early (optimization #10)
            var enabledFiltersList = sniffer?.EnabledFilters?.Where(x => matchedFilters.Contains(x, StringComparer.OrdinalIgnoreCase)).ToList() ?? new List<string>();

            string username = string.IsNullOrEmpty(YourUsername) ? "Unknown" : YourUsername;
            string targetPsn = string.IsNullOrEmpty(TargetPsn) ? "Unknown" : TargetPsn;

            // Queue UI update instead of immediate Invoke (optimization #1, #2)
            _uiUpdateQueue.Enqueue(() =>
            {
                // Use IP:Port as key to properly track packets per IP:Port combination
                string entryKey = $"{dstIp}:{dstPort}";
                
                if (enabledFiltersList.Count == 0)
                {
                    // Use dictionary lookup instead of FirstOrDefault (optimization #5)
                    if (_unfilteredEntriesByIp.TryGetValue(entryKey, out UnfilteredEntryModel? existingEntry))
                    {
                        // Increment packet count dynamically
                        existingEntry.Packets++;
                    }
                    else
                    {
                        var newEntry = new UnfilteredEntryModel()
                        {
                            IPAddress = dstIp,
                            City = string.IsNullOrWhiteSpace(geolocation?.City) ? "Unknown City" : geolocation?.City,
                            State = string.IsNullOrWhiteSpace(geolocation?.Region) ? "Unknown Region" : geolocation?.Region,
                            Country = string.IsNullOrWhiteSpace(geolocation?.Country) ? "Unknown Country" : geolocation?.Country,
                            Port = dstPort,
                            Packets = 1,
                            ISP = string.IsNullOrWhiteSpace(geolocation?.Isp) ? "Unknown ISP" : geolocation?.Isp,
                            Label = ZopzApiService.Api.LookupUsername(dstIp),
                            ProtectedFlag = ProtectedISPs.Contains(geolocation?.Isp ?? "Unknown ISP") ? _protectedImage : _unprotectedImage,
                            GeoFlag = GetCachedImage(geolocation?.CountryCode ?? string.Empty) // Use cached image (optimization #6)
                        };
                        // Limit collection size to prevent memory bloat (optimization #12)
                        LimitCollectionSize(_unfilteredEntries, _unfilteredEntriesByIp, MAX_UNFILTERED_ENTRIES, entryKey);
                        _unfilteredEntries.Add(newEntry);
                        _unfilteredEntriesByIp[entryKey] = newEntry; // Update dictionary with IP:Port key
                    }
                }
                else
                {
                    // Use dictionary lookup instead of FirstOrDefault (optimization #5)
                    if (_filteredEntriesByIp.TryGetValue(entryKey, out FilteredEntryModel? existingEntry))
                    {
                        // Increment packet count dynamically
                        existingEntry.Packets++;
                    }
                    else
                    {
                        var newEntry = new FilteredEntryModel()
                        {
                            IPAddress = dstIp,
                            City = string.IsNullOrWhiteSpace(geolocation?.City) ? "Unknown City" : geolocation?.City,
                            State = string.IsNullOrWhiteSpace(geolocation?.Region) ? "Unknown Region" : geolocation?.Region,
                            Country = string.IsNullOrWhiteSpace(geolocation?.Country) ? "Unknown Country" : geolocation?.Country,
                            Port = dstPort,
                            Packets = 1,
                            ISP = string.IsNullOrWhiteSpace(geolocation?.Isp) ? "Unknown ISP" : geolocation?.Isp,
                            ProtectedFlag = ProtectedISPs.Contains(geolocation?.Isp ?? "Unknown ISP") ? _protectedImage : _unprotectedImage,
                            GeoFlag = GetCachedImage(geolocation?.CountryCode ?? string.Empty), // Use cached image (optimization #6)
                            Filters = string.Join(", ", enabledFiltersList),
                            Label = ZopzApiService.Api.LookupUsername(dstIp)
                        };
                        // Limit collection size to prevent memory bloat (optimization #12)
                        LimitCollectionSize(_filteredEntries, _filteredEntriesByIp, MAX_FILTERED_ENTRIES, entryKey);
                        _filteredEntries.Add(newEntry);
                        _filteredEntriesByIp[entryKey] = newEntry; // Update dictionary with IP:Port key
                    }
                }

                // Check if port matches any game port or tracked port
                // Use reverse lookup dictionary (optimization #4)
                bool isGamePort = _portToGameMap.ContainsKey(dstPort);
                if (_trackedPorts.Contains(dstPort) || isGamePort)
                {
                    byte[] payload = snifferHandler.GetPacketDataPayload(packet);
                    
                    // Auto-detect game from port using reverse lookup (optimization #4)
                    string? detectedGame = null;
                    if (_portToGameMap.TryGetValue(dstPort, out string? gameFromPort))
                    {
                        detectedGame = gameFromPort;
                    }
                    
                    // If no port match, try filter-based detection
                    // First check for PC games, then PSN games
                    if (string.IsNullOrEmpty(detectedGame))
                    {
                        // Check PC games first
                        detectedGame = enabledFiltersList.FirstOrDefault(f => _PCgameKeys.ContainsKey(f));
                        if (string.IsNullOrEmpty(detectedGame))
                        {
                            detectedGame = enabledFiltersList.FirstOrDefault(f => 
                                _PCgameKeys.Keys.Any(k => k.Equals(f, StringComparison.OrdinalIgnoreCase) ||
                                                       k.Contains(f, StringComparison.OrdinalIgnoreCase) ||
                                                       f.Contains(k, StringComparison.OrdinalIgnoreCase)));
                        }
                        
                        // If no PC game found, check PSN games
                        if (string.IsNullOrEmpty(detectedGame))
                        {
                            detectedGame = enabledFiltersList.FirstOrDefault(f => _gameKeys.ContainsKey(f));
                            if (string.IsNullOrEmpty(detectedGame))
                            {
                                detectedGame = enabledFiltersList.FirstOrDefault(f => 
                                    _gameKeys.Keys.Any(k => k.Equals(f, StringComparison.OrdinalIgnoreCase) ||
                                                           k.Contains(f, StringComparison.OrdinalIgnoreCase) ||
                                                           f.Contains(k, StringComparison.OrdinalIgnoreCase)));
                            }
                        }
                    }
                    
                    string gameName = detectedGame ?? enabledFiltersList.FirstOrDefault() ?? "Unknown Game";
                    string finalUsername = targetPsn;
                    
                    // Try to decrypt the username from the packet payload
                    // Check PC games first, then PSN games
                    bool wasDecrypted = false;
                    bool isPcGame = false;
                    
                    // Check if it's a PC game
                    if (!string.IsNullOrEmpty(gameName) && _PCgameKeys.ContainsKey(gameName))
                    {
                        isPcGame = true;
                        if (payload != null && payload.Length > 0)
                        {
                            try
                            {
                                string decryptedData = DecryptPayload(payload, gameName);
                                // Use decrypted data if it's valid (not empty and not an error message)
                                if (!string.IsNullOrWhiteSpace(decryptedData) && 
                                    !decryptedData.Contains("Decryption failed", StringComparison.OrdinalIgnoreCase) && 
                                    !decryptedData.Contains("No decryption performed", StringComparison.OrdinalIgnoreCase))
                                {
                                    finalUsername = decryptedData.Trim();
                                    wasDecrypted = true;
                                }
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"PC Decryption error: {ex.Message}");
                            }
                        }
                    }
                    // If not a PC game, try PSN decryption
                    else if (!string.IsNullOrEmpty(gameName) && _gameKeys.ContainsKey(gameName) && payload != null && payload.Length > 0)
                    {
                        try
                        {
                            string decryptedData = DecryptPayload(payload, gameName);
                            // Use decrypted data if it's valid (not empty and not an error message)
                            if (!string.IsNullOrWhiteSpace(decryptedData) && 
                                !decryptedData.Contains("Decryption failed", StringComparison.OrdinalIgnoreCase) && 
                                !decryptedData.Contains("No decryption performed", StringComparison.OrdinalIgnoreCase))
                            {
                                finalUsername = decryptedData.Trim();
                                wasDecrypted = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"PSN Decryption error: {ex.Message}");
                        }
                    }
                    
                    // Only add entry if we have a valid username (either from textbox or decrypted)
                    if (!string.IsNullOrEmpty(finalUsername) && !finalUsername.Equals("Unknown", StringComparison.OrdinalIgnoreCase))
                    {
                        // Use dictionary lookup for PSN entries
                        string psnKey = $"{dstIp}:{dstPort}:{finalUsername}";
                        if (_psnEntriesByIp.TryGetValue(psnKey, out PsnEntryModel? existingPortEntry))
                        {
                            existingPortEntry.Packets++;
                            // Update game name if detected and not already set
                            if (!string.IsNullOrEmpty(detectedGame) && string.IsNullOrEmpty(existingPortEntry.GameName))
                            {
                                existingPortEntry.GameName = detectedGame;
                            }
                        }
                        else
                        {
                            var newEntry = new PsnEntryModel()
                            {
                                IPAddress = dstIp,
                                City = string.IsNullOrWhiteSpace(geolocation?.City) ? "Unknown City" : geolocation?.City,
                                State = string.IsNullOrWhiteSpace(geolocation?.Region) ? "Unknown Region" : geolocation?.Region,
                                Country = string.IsNullOrWhiteSpace(geolocation?.Country) ? "Unknown Country" : geolocation?.Country,
                                Port = dstPort,
                                Packets = 1,
                                ISP = string.IsNullOrWhiteSpace(geolocation?.Isp) ? "Unknown ISP" : geolocation?.Isp,
                                Label = finalUsername,
                                GameName = detectedGame
                            };
                            // Limit collection size to prevent memory bloat (optimization #12)
                            LimitCollectionSize(_psnEntries, _psnEntriesByIp, MAX_PSN_ENTRIES, psnKey);
                            _psnEntries.Add(newEntry);
                            _psnEntriesByIp[psnKey] = newEntry; // Update dictionary
                            
                            // Upload decrypted username and IP to database if decryption was successful
                            if (wasDecrypted && !string.IsNullOrEmpty(finalUsername) && !string.IsNullOrEmpty(dstIp))
                            {
                                try
                                {
                                    var label = new ZOPZ_SNIFF.Json.Sniffer.LabelData
                                    {
                                        Name = finalUsername,
                                        Value = dstIp
                                    };
                                    ZopzApiService.Api.CreateLableData(label);
                                }
                                catch (Exception ex)
                                {
                                    Debug.WriteLine($"Failed to upload decrypted data to database: {ex.Message}");
                                }
                            }
                        }
                    }
                    
                    // Process PC game entries (detected using _PCgameKeys)
                    if (isPcGame && wasDecrypted && !string.IsNullOrEmpty(finalUsername) && !finalUsername.Equals("Unknown", StringComparison.OrdinalIgnoreCase))
                    {
                        // Use dictionary lookup for PC entries
                        string pcKey = $"{dstIp}:{dstPort}:{finalUsername}";
                        if (_pcEntriesByIp.TryGetValue(pcKey, out PcEntryModel? existingPcEntry))
                        {
                            existingPcEntry.Packets++;
                            // Update game name if detected and not already set
                            if (!string.IsNullOrEmpty(detectedGame) && string.IsNullOrEmpty(existingPcEntry.GameName))
                            {
                                existingPcEntry.GameName = detectedGame;
                            }
                        }
                        else
                        {
                            var newPcEntry = new PcEntryModel()
                            {
                                IPAddress = dstIp,
                                City = string.IsNullOrWhiteSpace(geolocation?.City) ? "Unknown City" : geolocation?.City,
                                State = string.IsNullOrWhiteSpace(geolocation?.Region) ? "Unknown Region" : geolocation?.Region,
                                Country = string.IsNullOrWhiteSpace(geolocation?.Country) ? "Unknown Country" : geolocation?.Country,
                                Port = dstPort,
                                Packets = 1,
                                ISP = string.IsNullOrWhiteSpace(geolocation?.Isp) ? "Unknown ISP" : geolocation?.Isp,
                                Username = finalUsername,
                                GameName = detectedGame
                            };
                            // Limit collection size to prevent memory bloat
                            const int MAX_PC_ENTRIES = 1000;
                            if (_pcEntries.Count >= MAX_PC_ENTRIES)
                            {
                                var oldestEntry = _pcEntries.FirstOrDefault();
                                if (oldestEntry != null)
                                {
                                    _pcEntries.Remove(oldestEntry);
                                    _pcEntriesByIp.Remove(pcKey);
                                }
                            }
                            _pcEntries.Add(newPcEntry);
                            _pcEntriesByIp[pcKey] = newPcEntry; // Update dictionary
                            
                            // Upload decrypted username and IP to database
                            if (!string.IsNullOrEmpty(finalUsername) && !string.IsNullOrEmpty(dstIp))
                            {
                                try
                                {
                                    var label = new ZOPZ_SNIFF.Json.Sniffer.LabelData
                                    {
                                        Name = finalUsername,
                                        Value = dstIp
                                    };
                                    ZopzApiService.Api.CreateLableData(label);
                                }
                                catch (Exception ex)
                                {
                                    Debug.WriteLine($"Failed to upload PC decrypted data to database: {ex.Message}");
                                }
                            }
                        }
                    }
                }

                // Xbox tab data comes ONLY from Xbox API (XboxGamertagAI), not from packet sniffing
                // Port-based detection removed - Xbox entries are populated via ProcessGameLobbyData
            });
        }

        /// <summary>
        /// Validates if a string is a valid Xbox gamertag
        /// Xbox gamertags: 1-15 characters, alphanumeric, spaces, underscores, and modern gamertags can have # suffix
        /// </summary>
        private bool IsValidXboxGamertag(string gamertag)
        {
            if (string.IsNullOrWhiteSpace(gamertag))
                return false;
            
            // Remove whitespace for validation
            string trimmed = gamertag.Trim();
            
            // Length check: 1-15 characters (or up to 20 with modern suffix like #1234)
            if (trimmed.Length < 1 || trimmed.Length > 20)
                return false;
            
            // Modern gamertag with suffix (e.g., "Gamertag#1234")
            if (trimmed.Contains('#'))
            {
                var parts = trimmed.Split('#');
                if (parts.Length == 2 && 
                    parts[0].Length >= 1 && parts[0].Length <= 15 &&
                    parts[1].Length >= 1 && parts[1].Length <= 4 &&
                    int.TryParse(parts[1], out _))
                {
                    // Validate base gamertag part
                    string baseTag = parts[0];
                    if (baseTag.All(c => char.IsLetterOrDigit(c) || c == ' ' || c == '_'))
                    {
                        // Should not be all numbers or all spaces
                        if (!baseTag.All(c => char.IsDigit(c) || c == ' ') && 
                            !baseTag.All(c => c == ' '))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            
            // Classic gamertag (no suffix)
            if (trimmed.Length > 15)
                return false;
            
            // Should contain at least one letter (not just numbers/spaces)
            if (!trimmed.Any(char.IsLetter))
                return false;
            
            // Should not be all numbers
            if (trimmed.All(char.IsDigit))
                return false;
            
            // Should not be all spaces or underscores
            if (trimmed.All(c => c == ' ' || c == '_'))
                return false;
            
            // Valid characters: letters, numbers, spaces, underscores
            if (trimmed.All(c => char.IsLetterOrDigit(c) || c == ' ' || c == '_'))
            {
                return true;
            }
            
            return false;
        }

        private List<string> CheckPacketForFilterMatches(Packet packet, IpInfo? geolocation)
        {
            string dstIp = packet.Extract<IPPacket>()?.DestinationAddress.ToString() ?? string.Empty;
            List<string> matchedFilters = new();
            ushort dstPort = snifferHandler.ExtractPort(packet).Item2;
            byte[] payload = snifferHandler.GetPacketDataPayload(packet);
            foreach (Filter filter in ZopzApiService.Api.Filters)
            {
                foreach (FilterOption option in filter.Options)
                {
                    if (IsMatch(option, dstPort, payload, packet.TotalPacketLength, geolocation) &&
                        !string.IsNullOrEmpty(filter.Name))
                    {
                        matchedFilters.Add(filter.Name);
                    }
                }
            }
            return matchedFilters;
        }

        private bool IsMatch(FilterOption option, ushort dstPort, byte[] payload, int totalPacketLength, IpInfo? geolocation)
        {
            if (option.IpRegex != null && !string.IsNullOrEmpty(option.IpRegex) &&
                geolocation != null && new Regex(option.IpRegex).IsMatch(geolocation.Ip))
            {
                return true;
            }
            if (geolocation != null && !string.IsNullOrEmpty(option.Isp) && option.Isp == geolocation.Isp)
            {
                return true;
            }
            if (snifferHandler.IsPayloadMatching(option.Payloads, payload))
            {
                return true;
            }
            return snifferHandler.IsPortInRange(option.Ports, dstPort) &&
                   snifferHandler.IsLengthValid(option, totalPacketLength);
        }

        private void AddPacketToHostDictionary(Packet packet)
        {
            string srcIp = packet.Extract<IPPacket>()?.DestinationAddress.ToString() ?? string.Empty;
            if (_packets.TryGetValue(srcIp, out List<Packet>? packets))
                packets.Add(packet);
            else
                _packets[srcIp] = new List<Packet>() { packet };
        }

        public string DecryptPayload(byte[] payload, string gameName)
        {
            byte[]? key = null;
            
            // Check PC game keys first, then PSN game keys
            if (_PCgameKeys.TryGetValue(gameName, out byte[]? pcKey))
            {
                key = pcKey;
            }
            else if (_gameKeys.TryGetValue(gameName, out byte[]? psnKey))
            {
                key = psnKey;
            }
            
            if (key == null)
                return "Decryption failed: Game key not found.";

            byte[] decrypted = new byte[payload.Length];
            for (int i = 0; i < payload.Length; i++)
            {
                decrypted[i] = (byte)(payload[i] ^ key[i % key.Length]);
            }
            return Encoding.UTF8.GetString(decrypted);
        }

        /// <summary>
        /// Gets cached image or loads and caches it
        /// </summary>
        private ImageSource GetCachedImage(string countryCode)
        {
            if (string.IsNullOrEmpty(countryCode))
                return null!;
            
            return _imageCache.GetOrAdd(countryCode, code => 
                FilteredEntryModel.ConvertFromImage(FileHandler.GetImage($"{code}.png"))
            );
        }
        
        /// <summary>
        /// Processes batched UI updates from the queue
        /// </summary>
        private void ProcessUIUpdates(object? state)
        {
            if (_uiUpdateQueue.IsEmpty) return;
            
            var updates = new List<Action>();
            while (_uiUpdateQueue.TryDequeue(out Action? update) && updates.Count < 50) // Process up to 50 at a time
            {
                updates.Add(update);
            }
            
            if (updates.Count > 0)
            {
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    foreach (var update in updates)
                    {
                        update();
                    }
                }), System.Windows.Threading.DispatcherPriority.Background);
            }
        }
        
        /// <summary>
        /// Limits collection size by removing oldest entries when limit is reached (optimization #12)
        /// </summary>
        private void LimitCollectionSize<T>(ObservableCollection<T> collection, Dictionary<string, T>? dictionary, int maxSize, string? newEntryKey = null)
        {
            if (collection.Count >= maxSize)
            {
                // Remove oldest entry (first in collection)
                var oldest = collection[0];
                collection.RemoveAt(0);
                
                // Also remove from dictionary if provided - find the key for the oldest entry
                if (dictionary != null)
                {
                    var keyToRemove = dictionary.FirstOrDefault(kvp => ReferenceEquals(kvp.Value, oldest)).Key;
                    if (keyToRemove != null)
                    {
                        dictionary.Remove(keyToRemove);
                    }
                }
            }
        }
        
        /// <summary>
        /// Limits collection size for collections without dictionary lookup (optimization #12)
        /// </summary>
        private void LimitCollectionSize<T>(ObservableCollection<T> collection, int maxSize)
        {
            if (collection.Count >= maxSize)
            {
                // Remove oldest entry (first in collection)
                collection.RemoveAt(0);
            }
        }
        
        /// <summary>
        /// Schedules a configuration save (batched to reduce I/O)
        /// </summary>
        private void ScheduleConfigSave()
        {
            if (_configSavePending) return;
            
            _configSavePending = true;
            _configSaveTimer?.Dispose();
            _configSaveTimer = new System.Threading.Timer(_ =>
            {
                try
                {
                    Configuration.SaveConfiguration(infoStorage);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error saving configuration: {ex.Message}");
                }
                finally
                {
                    _configSavePending = false;
                }
            }, null, 5000, System.Threading.Timeout.Infinite); // Save after 5 seconds
        }
        
        private async Task<IpInfo?> GetOrCacheGeolocation(string dstIp)
        {
            if (infoStorage.IpInfos.TryGetValue(dstIp, out IpInfo? cachedInfo))
            {
                return cachedInfo;
            }
            try
            {
                _processingPackets.TryAdd(dstIp, true);
                
                // Limit concurrent geolocation requests
                await _geoRequestSemaphore.WaitAsync();
                try
                {
                    IpInfo? geolocation = await Info.GetAddressInfo(dstIp);
                    if (geolocation != null && !string.IsNullOrEmpty(geolocation.Ip))
                    {
                        infoStorage.IpInfos[dstIp] = geolocation;
                        // Schedule batched save instead of immediate save
                        ScheduleConfigSave();
                    }
                    return geolocation ?? new IpInfo { Ip = dstIp, City = "Unknown", Region = "Unknown", Country = "Unknown", Isp = "Unknown" };
                }
                finally
                {
                    _geoRequestSemaphore.Release();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Geolocation error for {dstIp}: {ex.Message}");
                return new IpInfo { Ip = dstIp, City = "Unknown", Region = "Unknown", Country = "Unknown", Isp = "Unknown" };
            }
            finally
            {
                _processingPackets.TryRemove(dstIp, out _);
            }
        }

        private void ShowNotification(string message)
        {
            Helpers.NotificationHelper.ShowNotification(message);
        }

        private void OpenSettings()
        {
            var settingsWindow = new Views.SettingsView
            {
                Owner = Application.Current.MainWindow
            };
            settingsWindow.ShowDialog();
            
            // Refresh tab visibility after settings window closes
            RefreshTabVisibility();
            
            // Refresh background image after settings window closes
            // Find MainMenuView in the visual tree
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                var mainMenuView = FindVisualChild<Views.MainMenuView>(mainWindow);
                mainMenuView?.RefreshBackgroundImage();
            }
        }

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;
            
            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
                if (child is T found)
                    return found;
                
                var childOfChild = FindVisualChild<T>(child);
                if (childOfChild != null)
                    return childOfChild;
            }
            return null;
        }

        private void OpenGeo()
        {
            var geoWindow = new Views.GeoView
            {
                Owner = Application.Current.MainWindow
            };
            geoWindow.ShowDialog();
        }

        public List<Packet>? GetPacketsForIp(string ipAddress)
        {
            if (_packets.TryGetValue(ipAddress, out var packets))
            {
                return packets;
            }
            return null;
        }

        public byte[] GetPacketPayload(Packet packet)
        {
            return snifferHandler.GetPacketDataPayload(packet);
        }

        public bool IsGameKey(string key)
        {
            return _PCgameKeys.ContainsKey(key) || _gameKeys.ContainsKey(key);
        }

        // ARP Spoofing Methods
        private void ToggleArpSpoofing()
        {
            if (IsArpSpoofing)
            {
                StopArpSpoofing();
            }
            else
            {
                StartArpSpoofing();
            }
        }

        private void StartArpSpoofing()
        {
            if (SelectedSourceDevice == null || SelectedTargetDevice == null)
            {
                ShowNotification("You must select a source device and a target device to ARP poison");
                return;
            }

            if (SelectedSourceDevice.MacAddress == null || SelectedTargetDevice.MacAddress == null)
            {
                ShowNotification("Invalid device information. Please ensure devices have valid MAC addresses.");
                return;
            }

            var sourceMac = SelectedSourceDevice.MacAddress;
            var targetMac = SelectedTargetDevice.MacAddress;
            var sourceIp = SelectedSourceDevice.LocalAddress;
            var targetIp = SelectedTargetDevice.LocalAddress;

            if (sourceIp == null || targetIp == null)
            {
                ShowNotification("Invalid device information. Please ensure devices have valid IP addresses.");
                return;
            }

            try
            {
                // Get the capture device
                var selectedInterface = SelectedAdapter;
                if (string.IsNullOrEmpty(selectedInterface))
                {
                    ShowNotification("No network adapter selected. Please select an adapter first.");
                    return;
                }

                // Extract interface name from SelectedAdapter format: "InterfaceName (IP)" or "InterfaceName - No IPv4 Address"
                var interfaceName = selectedInterface.Split(new[] { " (", " -" }, StringSplitOptions.None)[0];
                
                // Use the same logic as PopulateAdapters: iterate through devices and find the one that matches
                // PopulateAdapters: foreach device -> FindNetworkInterface(device.Description) -> if Name matches, use it
                // So we reverse: find NetworkInterface by name, then find device where FindNetworkInterface(device.Description) returns that NetworkInterface
                LibPcapLiveDevice? captureDevice = null;
                
                // Find the NetworkInterface by name (this is what's in SelectedAdapter)
                var targetNetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(ni => ni.OperationalStatus == OperationalStatus.Up &&
                                         (ni.Name.Equals(interfaceName, StringComparison.OrdinalIgnoreCase) ||
                                          ni.Name.Contains(interfaceName, StringComparison.OrdinalIgnoreCase)));

                if (targetNetworkInterface != null)
                {
                    // Now find the capture device whose description would match this NetworkInterface
                    // (using the same FindNetworkInterface logic)
                    captureDevice = CaptureDeviceList.Instance.OfType<LibPcapLiveDevice>()
                        .FirstOrDefault(dev =>
                        {
                            if (dev.Description == null) return false;
                            // Use the same matching logic as FindNetworkInterface
                            var matchedInterface = FindNetworkInterface(dev.Description);
                            return matchedInterface != null && 
                                   (matchedInterface.Name.Equals(targetNetworkInterface.Name, StringComparison.OrdinalIgnoreCase) ||
                                    matchedInterface.Description.Equals(targetNetworkInterface.Description, StringComparison.OrdinalIgnoreCase));
                        });
                }
                
                // Fallback: try direct matching by description
                if (captureDevice == null)
                {
                    captureDevice = CaptureDeviceList.Instance.OfType<LibPcapLiveDevice>()
                        .FirstOrDefault(dev => dev.Description != null &&
                                              (dev.Description.Contains(interfaceName, StringComparison.OrdinalIgnoreCase) ||
                                               interfaceName.Contains(dev.Description, StringComparison.OrdinalIgnoreCase)));
                }

                if (captureDevice == null)
                {
                    ShowNotification($"Could not find the selected network adapter '{interfaceName}'. Please ensure the adapter is available.");
                    return;
                }

                // Create ARP device structure
                var arpDevice = new Services.ArpSpoofingService.ArpDevice
                {
                    SourceLocalAddress = sourceIp,
                    SourcePhysicalAddress = sourceMac,
                    TargetLocalAddress = targetIp,
                    TargetPhysicalAddress = targetMac,
                    IsNullRouted = NullRouteEnabled
                };

                // Start ARP poisoning
                arpSpoofingService.StartPoisoning(captureDevice, arpDevice);

                IsArpSpoofing = true;
                Status = "Status: ARP Spoofing Active";
                ShowNotification($"ARP Spoofing Started: {sourceIp} -> {targetIp}");
            }
            catch (Exception ex)
            {
                ShowNotification($"Failed to start ARP spoofing: {ex.Message}");
                IsArpSpoofing = false;
            }
        }

        private void StopArpSpoofing()
        {
            try
            {
                arpSpoofingService.StopPoisoning();
                IsArpSpoofing = false;
                Status = "Status: Idle";
                ShowNotification("ARP Spoofing Stopped");
            }
            catch (Exception ex)
            {
                ShowNotification($"Error stopping ARP spoofing: {ex.Message}");
            }
        }

        private async void AddManualHost()
        {
            if (string.IsNullOrWhiteSpace(ManualHostInput))
                return;

            if (!IPAddress.TryParse(ManualHostInput, out var address))
            {
                ShowNotification("Invalid IP address format.");
                return;
            }

            if (_localAddresses.Contains(address))
            {
                ShowNotification("Device already exists in the list.");
                ManualHostInput = string.Empty;
                return;
            }

            try
            {
                // Ping the device to add it to ARP table (like CyberSniff)
                var pingProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        Arguments = $"{address} -n 1",
                        FileName = "PING.EXE",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }
                };
                pingProcess.EnableRaisingEvents = true;
                pingProcess.Start();
                pingProcess.BeginOutputReadLine();
                
                bool pingFailed = false;
                pingProcess.OutputDataReceived += (_, args) =>
                {
                    if (string.IsNullOrWhiteSpace(args.Data)) return;
                    if (args.Data.ToLower().Contains("unreachable") || args.Data.ToLower().Contains("failure"))
                    {
                        pingFailed = true;
                    }
                };

                await Task.Run(() => pingProcess.WaitForExit());

                if (pingFailed)
                {
                    ShowNotification("Could not add this device to the ARP routing table, please make sure that you entered a valid local IP address");
                    ManualHostInput = string.Empty;
                    return;
                }

                // Get MAC address from ARP table
                var getMacProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        Arguments = $"-a {address}",
                        FileName = "ARP.EXE",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }
                };
                getMacProcess.EnableRaisingEvents = true;
                getMacProcess.Start();
                getMacProcess.BeginOutputReadLine();

                string? macString = null;
                getMacProcess.OutputDataReceived += (_, args) =>
                {
                    if (string.IsNullOrWhiteSpace(args.Data)) return;
                    if (!args.Data.Trim().EndsWith("static") && !args.Data.Trim().EndsWith("dynamic")) return;
                    
                    var regexMac = Regex.Match(args.Data, "(.{2}-.{2}-.{2}-.{2}-.{2}-.{2})").Groups[0].Value.ToUpper();
                    if (!string.IsNullOrEmpty(regexMac))
                    {
                        macString = regexMac;
                    }
                };

                await Task.Run(() => getMacProcess.WaitForExit());

                if (string.IsNullOrEmpty(macString))
                {
                    ShowNotification("Could not get MAC address for the specified local address, this is very unusual. Please make sure you are connected to the internet");
                    ManualHostInput = string.Empty;
                    return;
                }

                _localAddresses.Add(address);
                var macAddress = PhysicalAddress.Parse(macString);
                var macStringForVendor = BitConverter.ToString(macAddress.GetAddressBytes());
                var output = new ArpOutput
                {
                    LocalAddress = address,
                    MacAddress = macAddress,
                    MacVendor = GetVendorFromMac(macStringForVendor)
                };
                _arpDevices.Add(output);
                ShowNotification($"Added device: {address}");
            }
            catch (Exception ex)
            {
                ShowNotification($"Error adding device: {ex.Message}");
            }

            ManualHostInput = string.Empty;
        }

        private async void ScanArpDevices()
        {
            try
            {
                await Task.Run(ScanLocalDevices);
            }
            catch (Exception ex)
            {
                ShowNotification($"Error scanning devices: {ex.Message}");
                Debug.WriteLine($"Scan error: {ex}");
            }
        }

        private async void ScanLocalDevices()
        {
            try
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    _arpDevices.Clear();
                    _localAddresses.Clear();
                    IsScanning = true;
                });

                // Get the network interface IP from SelectedAdapter
                // SelectedAdapter format is like "Ethernet (192.168.1.100)" or "Ethernet - No IPv4 Address"
                var selectedInterface = SelectedAdapter;
                if (string.IsNullOrEmpty(selectedInterface))
                {
                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        ShowNotification("No network adapter selected. Please select an adapter first.");
                        IsScanning = false;
                    });
                    return;
                }

                string? interfaceIp = null;
                NetworkInterface? networkInterface = null;
                
                // Try to extract IP from SelectedAdapter format: "InterfaceName (IP)"
                if (selectedInterface.Contains("(") && selectedInterface.Contains(")"))
                {
                    var ipMatch = Regex.Match(selectedInterface, @"\((\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3})");
                    if (ipMatch.Success)
                    {
                        interfaceIp = ipMatch.Groups[1].Value;
                    }
                }

                // If no IP in adapter string, try to get it from NetworkInterface
                if (string.IsNullOrEmpty(interfaceIp))
                {
                    // Extract interface name (everything before " (" or " -")
                    var interfaceName = selectedInterface.Split(new[] { " (", " -" }, StringSplitOptions.None)[0];
                    
                    networkInterface = NetworkInterface.GetAllNetworkInterfaces()
                        .FirstOrDefault(ni => ni.OperationalStatus == OperationalStatus.Up &&
                                             (ni.Name.Contains(interfaceName, StringComparison.OrdinalIgnoreCase) ||
                                              ni.Description.Contains(interfaceName, StringComparison.OrdinalIgnoreCase)));

                    if (networkInterface != null)
                    {
                        var ipProps = networkInterface.GetIPProperties();
                        var ipv4Address = ipProps.UnicastAddresses
                            .FirstOrDefault(ip => ip.Address.AddressFamily == AddressFamily.InterNetwork);
                        
                        if (ipv4Address != null)
                        {
                            interfaceIp = ipv4Address.Address.ToString();
                        }
                    }
                }
                else
                {
                    // If we got IP from string, still find the NetworkInterface for gateway info
                    var interfaceName = selectedInterface.Split(new[] { " (", " -" }, StringSplitOptions.None)[0];
                    networkInterface = NetworkInterface.GetAllNetworkInterfaces()
                        .FirstOrDefault(ni => ni.OperationalStatus == OperationalStatus.Up &&
                                             (ni.Name.Contains(interfaceName, StringComparison.OrdinalIgnoreCase) ||
                                              ni.Description.Contains(interfaceName, StringComparison.OrdinalIgnoreCase)));
                }

                if (string.IsNullOrEmpty(interfaceIp))
                {
                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        ShowNotification("Could not determine network interface IP address. Please ensure the adapter has an IPv4 address.");
                        IsScanning = false;
                    });
                    return;
                }

                // Use CyberSniff's exact scanning method: arp.exe -a -N {ipAddress}
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        Arguments = $"-a -N {interfaceIp}",
                        FileName = "arp.exe",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }
                };
                process.EnableRaisingEvents = true;
                process.Start();
                process.BeginOutputReadLine();

                process.OutputDataReceived += async (_, e) =>
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(e.Data)) return;
                        if (!e.Data.Trim().EndsWith("static") && !e.Data.Trim().EndsWith("dynamic")) return;
                        
                        var regexMac = Regex.Match(e.Data, "(.{2}-.{2}-.{2}-.{2}-.{2}-.{2})").Groups[0].Value.ToUpper();
                        var regexIpv4 = Regex.Match(e.Data, @"(\d{1,3}.\d{1,3}.\d{1,3}.\d{1,3})").Groups[0].Value;
                        
                        if (!IPAddress.TryParse(regexIpv4, out var address)) return;
                        if (string.IsNullOrEmpty(regexMac)) return;
                        
                        // Filter by network (same first octet as interface IP, exclude broadcast)
                        if (!string.IsNullOrEmpty(interfaceIp) && regexIpv4.Split('.').Length > 0 && interfaceIp.Split('.').Length > 0)
                        {
                            // Filter out broadcast addresses and ensure same network (first octet)
                            if (regexIpv4.Contains("255") || regexIpv4.Split('.')[0] != interfaceIp.Split('.')[0])
                                return;
                        }
                        
                        // Additional filter: if we have gateway info, use it
                        if (networkInterface != null)
                        {
                            var ipProps = networkInterface.GetIPProperties();
                            if (ipProps.GatewayAddresses != null && ipProps.GatewayAddresses.Count > 0)
                            {
                                var gatewayIp = ipProps.GatewayAddresses[0].Address?.ToString();
                                if (!string.IsNullOrEmpty(gatewayIp) && gatewayIp.Split('.').Length > 0 && regexIpv4.Split('.').Length > 0)
                                {
                                    // Ensure same network as gateway
                                    if (regexIpv4.Split('.')[0] != gatewayIp.Split('.')[0])
                                        return;
                                }
                            }
                        }

                        await Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            if (!_localAddresses.Contains(address))
                            {
                                _localAddresses.Add(address);
                                var macAddress = PhysicalAddress.Parse(regexMac);
                                var macStringForVendor = BitConverter.ToString(macAddress.GetAddressBytes());
                                var model = new ArpOutput
                                {
                                    LocalAddress = address,
                                    MacAddress = macAddress,
                                    MacVendor = GetVendorFromMac(macStringForVendor)
                                };
                                _arpDevices.Add(model);
                            }
                        });
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error processing ARP entry: {ex.Message}");
                    }
                };

                process.Exited += async (_, _) =>
                {
                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        IsScanning = false;
                        ShowNotification($"Scan complete. Found {_arpDevices.Count} device(s).");
                    });
                };
            }
            catch (Exception ex)
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    ShowNotification($"Failed to scan for devices: {ex.Message}");
                    IsScanning = false;
                });
            }
        }


        private NetworkInterface? GetActiveNetworkInterface()
        {
            // Try to use selected adapter
            if (!string.IsNullOrEmpty(SelectedAdapter))
            {
                string? selectedInterface = SelectedAdapter.Split(" (", StringSplitOptions.None)[0];
                if (!string.IsNullOrEmpty(selectedInterface))
                {
                    var ni = NetworkInterface.GetAllNetworkInterfaces()
                        .FirstOrDefault(n => n.OperationalStatus == OperationalStatus.Up &&
                                           (n.Name.Contains(selectedInterface, StringComparison.OrdinalIgnoreCase) ||
                                            n.Description.Contains(selectedInterface, StringComparison.OrdinalIgnoreCase)));
                    if (ni != null)
                        return ni;
                }
            }

            // Fallback to first active interface with IPv4
            return NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(ni => ni.OperationalStatus == OperationalStatus.Up &&
                                    ni.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                                    ni.GetIPProperties().UnicastAddresses
                                        .Any(ip => ip.Address.AddressFamily == AddressFamily.InterNetwork));
        }

        private IPAddress? GetLocalIPAddress(NetworkInterface networkInterface)
        {
            var ipInfo = networkInterface.GetIPProperties().UnicastAddresses
                .FirstOrDefault(ip => ip.Address.AddressFamily == AddressFamily.InterNetwork);
            return ipInfo?.Address;
        }

        private IPAddress? GetSubnetMask(NetworkInterface networkInterface)
        {
            var ipInfo = networkInterface.GetIPProperties().UnicastAddresses
                .FirstOrDefault(ip => ip.Address.AddressFamily == AddressFamily.InterNetwork);
            return ipInfo?.IPv4Mask;
        }

        private Dictionary<string, string> GetArpTable()
        {
            Dictionary<string, string> arpTable = new Dictionary<string, string>();
            
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "arp",
                    Arguments = "-a",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using Process? process = Process.Start(psi);
                if (process != null)
                {
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();

                    // Parse ARP table output - Windows format:
                    // Interface: 10.0.0.237 --- 0x9
                    //   Internet Address      Physical Address      Type
                    //   10.0.0.1              b8-5e-71-f9-3e-c7     dynamic
                    //   10.0.0.59             f0-46-3b-a0-45-d5     dynamic
                    
                    // More flexible regex to handle various spacing
                    // Match IP address followed by MAC address (with dashes or colons)
                    Regex regex = new Regex(@"(\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3})\s+([0-9a-fA-F]{2}[:-][0-9a-fA-F]{2}[:-][0-9a-fA-F]{2}[:-][0-9a-fA-F]{2}[:-][0-9a-fA-F]{2}[:-][0-9a-fA-F]{2})", RegexOptions.Multiline);
                    MatchCollection matches = regex.Matches(output);

                    foreach (Match match in matches)
                    {
                        string ip = match.Groups[1].Value;
                        string mac = match.Groups[2].Value;
                        
                        // Normalize MAC address format (use colons)
                        mac = mac.Replace("-", ":");
                        
                        // Skip invalid MACs (like ff-ff-ff-ff-ff-ff)
                        if (!mac.Equals("ff:ff:ff:ff:ff:ff", StringComparison.OrdinalIgnoreCase) &&
                            !mac.Equals("00:00:00:00:00:00", StringComparison.OrdinalIgnoreCase))
                        {
                            arpTable[ip] = mac;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error for debugging
                Debug.WriteLine($"Error getting ARP table: {ex.Message}");
            }

            return arpTable;
        }

        private bool PingHost(string hostNameOrAddress, int timeout = 100)
        {
            try
            {
                using Ping ping = new Ping();
                PingReply reply = ping.Send(hostNameOrAddress, timeout);
                return reply.Status == IPStatus.Success;
            }
            catch
            {
                return false;
            }
        }

        private ArpDeviceModel? CreateDeviceFromArp(string ipAddress, string macAddress, NetworkInterface networkInterface)
        {
            try
            {
                // Get hostname
                string hostname = "Unknown";
                try
                {
                    IPHostEntry hostEntry = Dns.GetHostEntry(IPAddress.Parse(ipAddress));
                    hostname = hostEntry.HostName;
                }
                catch
                {
                    // Hostname lookup failed, use IP
                }

                // Get vendor from MAC (OUI lookup - simplified)
                string vendor = GetVendorFromMac(macAddress);

                // Get IPv6 if available (simplified - would need more complex logic)
                string ipv6 = "N/A";

                return new ArpDeviceModel
                {
                    IPv4Address = ipAddress,
                    IPv6Address = ipv6,
                    MacAddress = macAddress,
                    Hostname = hostname,
                    Vendor = vendor,
                    IsSpoofing = false
                };
            }
            catch
            {
                return null;
            }
        }

        private string GetVendorFromMac(string macAddress)
        {
            // Optimized MAC vendor lookup using regex and dictionary (O(1) lookup)
            // Extract OUI (Organizationally Unique Identifier) - first 3 bytes (6 hex chars)
            if (string.IsNullOrWhiteSpace(macAddress))
                return "N/A";

            // Use regex to extract and normalize OUI (handles both : and - separators)
            var match = Regex.Match(macAddress.ToUpper(), @"^([0-9A-F]{2})[:-]?([0-9A-F]{2})[:-]?([0-9A-F]{2})");
            if (!match.Success || match.Groups.Count < 4)
                return "N/A";

            string oui = match.Groups[1].Value + match.Groups[2].Value + match.Groups[3].Value;
            
            // O(1) dictionary lookup instead of O(n) if-else chain
            return _ouiVendorMap.TryGetValue(oui, out string? vendor) ? vendor : "N/A";
        }
        private bool IsInNetworkRange(IPAddress ip, IPAddress networkIp, IPAddress subnetMask)
        {
            byte[] ipBytes = ip.GetAddressBytes();
            byte[] networkBytes = networkIp.GetAddressBytes();
            byte[] maskBytes = subnetMask.GetAddressBytes();

            for (int i = 0; i < 4; i++)
            {
                if ((ipBytes[i] & maskBytes[i]) != (networkBytes[i] & maskBytes[i]))
                    return false;
            }
            return true;
        }

        private bool IsRouter(ArpDeviceModel device)
        {
            // Check if device is likely a router
            string vendorLower = device.Vendor.ToLower();
            string hostnameLower = device.Hostname.ToLower();
            
            return vendorLower.Contains("cisco") ||
                   vendorLower.Contains("netgear") ||
                   vendorLower.Contains("tp-link") ||
                   vendorLower.Contains("linksys") ||
                   vendorLower.Contains("d-link") ||
                   vendorLower.Contains("asus") ||
                   hostnameLower.Contains("router") ||
                   hostnameLower.Contains("gateway") ||
                   device.IPv4Address.EndsWith(".1"); // Common router IP
        }

        private bool IsConsole(ArpDeviceModel device)
        {
            // Check if device is likely a gaming console
            string vendorLower = device.Vendor.ToLower();
            string hostnameLower = device.Hostname.ToLower();
            
            return vendorLower.Contains("sony") ||
                   vendorLower.Contains("microsoft") ||
                   vendorLower.Contains("nintendo") ||
                   hostnameLower.Contains("playstation") ||
                   hostnameLower.Contains("xbox") ||
                   hostnameLower.Contains("nintendo") ||
                   hostnameLower.Contains("switch");
        }

        private void CopyArpSpoofingToClipboard()
        {
            // TODO: Copy ARP spoofing data to clipboard
            ShowNotification("Copied to clipboard");
        }

        private void CopyConsoleDevicesToClipboard()
        {
            // TODO: Copy console devices to clipboard
            ShowNotification("Copied console devices to clipboard");
        }

        private void CopyRouterDevicesToClipboard()
        {
            // TODO: Copy router devices to clipboard
            ShowNotification("Copied router devices to clipboard");
        }

        private void RemoveConsoleDevice(object? parameter)
        {
            // TODO: Remove selected console device
            ShowNotification("Removed console device");
        }

        private void RemoveRouterDevice(object? parameter)
        {
            // TODO: Remove selected router device
            ShowNotification("Removed router device");
        }

        private void DecryptPsnPackets()
        {
            IsDecrypting = true;
            
            try
            {
                // If TargetPsn is provided, try to find the IP that decrypts to that username (reverse lookup)
                if (!string.IsNullOrWhiteSpace(TargetPsn) && TargetPsn != "Unknown")
                {
                    string targetUsername = TargetPsn.Trim();
                    string? foundIp = null;
                    string? foundGame = null;
                    
                    // Search through all captured IPs and their packets
                    foreach (var kvp in _packets)
                    {
                        string ipAddress = kvp.Key;
                        List<Packet>? ipPackets = kvp.Value;
                        
                        if (ipPackets == null || ipPackets.Count == 0) continue;
                        
                        // Try each game key to decrypt - check PC keys first, then PSN keys
                        foreach (var gameKeyPair in _PCgameKeys.Concat(_gameKeys))
                        {
                            string currentGameName = gameKeyPair.Key;
                            
                            foreach (var packet in ipPackets)
                            {
                                try
                                {
                                    byte[] payload = snifferHandler.GetPacketDataPayload(packet);
                                    if (payload != null && payload.Length > 0)
                                    {
                                        string decrypted = DecryptPayload(payload, currentGameName);
                                        if (!string.IsNullOrWhiteSpace(decrypted) &&
                                            !decrypted.Contains("Decryption failed") &&
                                            !decrypted.Contains("Game key not found"))
                                        {
                                            // Clean up the decrypted string
                                            decrypted = new string(decrypted.Where(c => !char.IsControl(c) && c != '\0').ToArray()).Trim();
                                            
                                            // Check if decrypted username matches target
                                            if (decrypted.Equals(targetUsername, StringComparison.OrdinalIgnoreCase) ||
                                                decrypted.Contains(targetUsername, StringComparison.OrdinalIgnoreCase))
                                            {
                                                foundIp = ipAddress;
                                                foundGame = currentGameName;
                                                break;
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Debug.WriteLine($"Decryption error for IP {ipAddress}: {ex.Message}");
                                }
                            }
                            
                            if (foundIp != null) break;
                        }
                        
                        if (foundIp != null) break;
                    }
                    
                    if (foundIp != null)
                    {
                        // Find or create PSN entry for this IP
                        var entry = PsnEntries.FirstOrDefault(x => x.IPAddress == foundIp);
                        if (entry == null)
                        {
                            // Create new entry
                            entry = new PsnEntryModel()
                            {
                                IPAddress = foundIp,
                                Label = targetUsername,
                                GameName = foundGame ?? "Unknown Game",
                                Packets = 1
                            };
                            // Use BeginInvoke for non-blocking UI updates (optimization)
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                // Limit collection size to prevent memory bloat (optimization #12)
                                LimitCollectionSize(_psnEntries, MAX_PSN_ENTRIES);
                                _psnEntries.Add(entry);
                            }), System.Windows.Threading.DispatcherPriority.Background);
                        }
                        else
                        {
                            // Update existing entry
                            entry.Label = targetUsername;
                            if (!string.IsNullOrEmpty(foundGame))
                            {
                                entry.GameName = foundGame;
                            }
                        }
                        
                        // Select the found entry
                        SelectedPsnEntry = entry;
                        
                        NotificationHelper.ShowNotification($"Found IP {foundIp} for username: {targetUsername}", NotificationType.Success);
                        
                        // Upload to database
                        try
                        {
                            var label = new ZOPZ_SNIFF.Json.Sniffer.LabelData
                            {
                                Name = targetUsername,
                                Value = foundIp
                            };
                            ZopzApiService.Api.CreateLableData(label);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"Failed to upload to database: {ex.Message}");
                        }
                        
                        IsDecrypting = false;
                        return;
                    }
                    else
                    {
                        NotificationHelper.ShowNotification($"No IP found for username: {targetUsername}. Make sure packets are captured.", NotificationType.Warning);
                        IsDecrypting = false;
                        return;
                    }
                }
                
                // Get selected PSN entry or use first entry with packets
                PsnEntryModel? selectedEntry = SelectedPsnEntry ?? PsnEntries.FirstOrDefault();

                if (selectedEntry == null)
                {
                    NotificationHelper.ShowNotification("No PSN entries found. Please capture packets first.", NotificationType.Warning);
                    return;
                }

                // Use the auto-detected game name from the selected entry
                string? gameName = selectedEntry.GameName;

                if (string.IsNullOrWhiteSpace(gameName))
                {
                    NotificationHelper.ShowNotification("No game detected. Please ensure packets are captured on a compatible game port.", NotificationType.Warning);
                    return;
                }

                // Find matching game key (case-insensitive) - check PC keys first, then PSN keys
                string? matchingGameKey = _PCgameKeys.Keys.FirstOrDefault(k => 
                    k.Equals(gameName, StringComparison.OrdinalIgnoreCase) ||
                    k.Contains(gameName, StringComparison.OrdinalIgnoreCase) ||
                    gameName.Contains(k, StringComparison.OrdinalIgnoreCase));
                
                if (string.IsNullOrEmpty(matchingGameKey))
                {
                    matchingGameKey = _gameKeys.Keys.FirstOrDefault(k => 
                        k.Equals(gameName, StringComparison.OrdinalIgnoreCase) ||
                        k.Contains(gameName, StringComparison.OrdinalIgnoreCase) ||
                        gameName.Contains(k, StringComparison.OrdinalIgnoreCase));
                }

                if (string.IsNullOrEmpty(matchingGameKey) || 
                    (!_PCgameKeys.ContainsKey(matchingGameKey) && !_gameKeys.ContainsKey(matchingGameKey)))
                {
                    NotificationHelper.ShowNotification($"Game '{gameName}' is not compatible for decryption.", NotificationType.Warning);
                    return;
                }

                // Get packets for this IP address
                if (!_packets.TryGetValue(selectedEntry.IPAddress, out List<Packet>? packets) || packets == null || packets.Count == 0)
                {
                    NotificationHelper.ShowNotification($"No packets found for IP {selectedEntry.IPAddress}.", NotificationType.Warning);
                    return;
                }

                // Try to decrypt from packets
                string? decryptedUsername = null;
                foreach (var packet in packets)
                {
                    try
                    {
                        byte[] payload = snifferHandler.GetPacketDataPayload(packet);
                        if (payload != null && payload.Length > 0)
                        {
                            string decrypted = DecryptPayload(payload, matchingGameKey);
                            if (!string.IsNullOrWhiteSpace(decrypted) &&
                                !decrypted.Contains("Decryption failed") &&
                                !decrypted.Contains("Game key not found") &&
                                decrypted.Length > 0 && decrypted.Length < 100) // Reasonable username length
                            {
                                // Clean up the decrypted string (remove null bytes and control characters)
                                decrypted = new string(decrypted.Where(c => !char.IsControl(c) && c != '\0').ToArray()).Trim();
                                if (!string.IsNullOrWhiteSpace(decrypted))
                                {
                                    decryptedUsername = decrypted;
                                    break;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Decryption error for packet: {ex.Message}");
                    }
                }

                if (!string.IsNullOrEmpty(decryptedUsername))
                {
                    // Update the PSN entry with decrypted username
                    selectedEntry.Label = decryptedUsername;
                    NotificationHelper.ShowNotification($"Successfully decrypted username: {decryptedUsername}", NotificationType.Success);
                    
                    // Upload decrypted username and IP to database
                    try
                    {
                        var label = new ZOPZ_SNIFF.Json.Sniffer.LabelData
                        {
                            Name = decryptedUsername,
                            Value = selectedEntry.IPAddress
                        };
                        ZopzApiService.Api.CreateLableData(label);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Failed to upload decrypted data to database: {ex.Message}");
                    }
                }
                else
                {
                    NotificationHelper.ShowNotification("Decryption failed. No valid username found in packets.", NotificationType.Error);
                }
            }
            finally
            {
                IsDecrypting = false;
            }
        }
    }
}

