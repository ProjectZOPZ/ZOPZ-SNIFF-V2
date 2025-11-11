using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace ZOPZSNIFF_WPF.Helpers
{
    public class LocalizationHelper
    {
        private static LocalizationHelper? _instance;
        private Dictionary<string, Dictionary<string, string>> _translations = new();
        private string _currentLanguage = "en-US";

        private LocalizationHelper()
        {
            LoadTranslations();
        }

        public static LocalizationHelper Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new LocalizationHelper();
                }
                return _instance;
            }
        }

        public string CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (_currentLanguage != value)
                {
                    _currentLanguage = value;
                    OnLanguageChanged?.Invoke();
                }
            }
        }

        public event Action? OnLanguageChanged;

        private void LoadTranslations()
        {
            try
            {
                string translationsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Translations.json");
                if (File.Exists(translationsPath))
                {
                    string json = File.ReadAllText(translationsPath);
                    _translations = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(json) ?? new();
                }
                else
                {
                    // Create default translations
                    CreateDefaultTranslations();
                }
            }
            catch
            {
                CreateDefaultTranslations();
            }
        }

        private void CreateDefaultTranslations()
        {
            _translations = new Dictionary<string, Dictionary<string, string>>
            {
                ["en-US"] = GetEnglishTranslations(),
                ["es-ES"] = GetSpanishTranslations(),
                ["fr-FR"] = GetFrenchTranslations(),
                ["de-DE"] = GetGermanTranslations(),
                ["it-IT"] = GetItalianTranslations(),
                ["pt-BR"] = GetPortugueseTranslations(),
                ["ru-RU"] = GetRussianTranslations(),
                ["zh-CN"] = GetChineseTranslations(),
                ["ja-JP"] = GetJapaneseTranslations(),
                ["ko-KR"] = GetKoreanTranslations()
            };

            // Save to file
            try
            {
                string resourcesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
                if (!Directory.Exists(resourcesDir))
                {
                    Directory.CreateDirectory(resourcesDir);
                }
                string translationsPath = Path.Combine(resourcesDir, "Translations.json");
                string json = JsonSerializer.Serialize(_translations, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(translationsPath, json);
            }
            catch { }
        }

        public string GetString(string key)
        {
            if (_translations.TryGetValue(_currentLanguage, out var langDict) && langDict.TryGetValue(key, out var value))
            {
                return value;
            }
            
            // Fallback to English
            if (_translations.TryGetValue("en-US", out var enDict) && enDict.TryGetValue(key, out var enValue))
            {
                return enValue;
            }
            
            return key;
        }

        public static string GetLocalizedString(string key)
        {
            return Instance.GetString(key);
        }

        public static List<LanguageInfo> GetAvailableLanguages()
        {
            return new List<LanguageInfo>
            {
                new LanguageInfo { Code = "en-US", Name = "English (United States)" },
                new LanguageInfo { Code = "es-ES", Name = "Español (España)" },
                new LanguageInfo { Code = "fr-FR", Name = "Français (France)" },
                new LanguageInfo { Code = "de-DE", Name = "Deutsch (Deutschland)" },
                new LanguageInfo { Code = "it-IT", Name = "Italiano (Italia)" },
                new LanguageInfo { Code = "pt-BR", Name = "Português (Brasil)" },
                new LanguageInfo { Code = "ru-RU", Name = "Русский (Россия)" },
                new LanguageInfo { Code = "zh-CN", Name = "中文 (简体)" },
                new LanguageInfo { Code = "ja-JP", Name = "日本語 (日本)" },
                new LanguageInfo { Code = "ko-KR", Name = "한국어 (대한민국)" }
            };
        }

        // Default English translations
        private Dictionary<string, string> GetEnglishTranslations()
        {
            return new Dictionary<string, string>
            {
                // Settings General Tab
                ["Settings"] = "Settings",
                ["GENERAL"] = "GENERAL",
                ["RememberLastSelectedInterface"] = "Remember Last Selected Interface",
                ["RememberLastSelectedTargets"] = "Remember Last Selected Targets",
                ["UseDiscordRichPresence"] = "Use Discord Rich Presence",
                ["TAB_VISIBILITY"] = "TAB VISIBILITY",
                ["ShowFilteredGamesTab"] = "Show Filtered Games Tab",
                ["ShowOtherInfoTab"] = "Show Other Info Tab",
                ["ShowXboxTab"] = "Show Xbox Tab",
                ["ShowPlayStationTab"] = "Show PlayStation Tab",
                ["ShowToolTab"] = "Show Tool Tab",
                ["ShowArpSpoofingTab"] = "Show ARP Spoofing Tab",
                ["LANGUAGE"] = "LANGUAGE",
                ["MISCELLANEOUS"] = "MISCELLANEOUS",
                ["AutoRemoveInactiveIPs"] = "Auto Remove Inactive IPs From Results",
                ["BackgroundImage"] = "Background Image",
                ["SelectImage"] = "Select Image",
                ["Clear"] = "Clear",
                ["Current"] = "Current",
                
                // Interface Tab
                ["Interface"] = "Interface",
                ["ProgramInformation"] = "Program Information",
                ["TotalClients"] = "Total Clients",
                ["TotalWithPlan"] = "Total With Plan",
                ["AppVersion"] = "App Version",
                ["AccountDetails"] = "Account Details",
                ["Username"] = "Username",
                ["Expiry"] = "Expiry",
                ["Lifetime"] = "Lifetime",
                ["LastLogin"] = "Last Login",
                ["AutoLogin"] = "Auto Login",
                ["DiscordRPC"] = "Discord RPC",
                
                // Game Filters Tab
                ["GameFilters"] = "Game Filters",
                ["FilterName"] = "Filter Name",
                ["Type"] = "Type",
                ["Platform"] = "Platform",
                ["Enabled"] = "Enabled",
                
                // Filtering Tab
                ["Filtering"] = "Filtering",
                ["PortFiltering"] = "Port Filtering",
                ["Port"] = "Port",
                ["ISPFiltering"] = "ISP Filtering",
                ["ISP"] = "ISP",
                
                // Saved Labels Tab
                ["SavedLabels"] = "Saved Labels",
                ["ID"] = "ID",
                ["Label"] = "Label",
                ["IPAddress"] = "IP Address",
                ["CopyToClipboard"] = "Copy to Clipboard",
                ["ClearSelectedRow"] = "Clear Selected Row",
                ["ClearAll"] = "Clear All",
                ["SearchLabel"] = "Search Label",
                ["CreateNewLabel"] = "Create New Label",
                
                // Buttons
                ["Logout"] = "Log out",
                ["OpenLogFile"] = "Open Log File"
            };
        }

        private Dictionary<string, string> GetSpanishTranslations()
        {
            return new Dictionary<string, string>
            {
                ["Settings"] = "Configuración",
                ["GENERAL"] = "GENERAL",
                ["RememberLastSelectedInterface"] = "Recordar Interfaz Seleccionada",
                ["RememberLastSelectedTargets"] = "Recordar Objetivos Seleccionados",
                ["UseDiscordRichPresence"] = "Usar Discord Rich Presence",
                ["TAB_VISIBILITY"] = "VISIBILIDAD DE PESTAÑAS",
                ["ShowFilteredGamesTab"] = "Mostrar Pestaña de Juegos Filtrados",
                ["ShowOtherInfoTab"] = "Mostrar Pestaña de Otra Información",
                ["ShowXboxTab"] = "Mostrar Pestaña de Xbox",
                ["ShowPlayStationTab"] = "Mostrar Pestaña de PlayStation",
                ["ShowToolTab"] = "Mostrar Pestaña de Herramientas",
                ["ShowArpSpoofingTab"] = "Mostrar Pestaña de ARP Spoofing",
                ["LANGUAGE"] = "IDIOMA",
                ["MISCELLANEOUS"] = "VARIOS",
                ["AutoRemoveInactiveIPs"] = "Eliminar Automáticamente IPs Inactivas",
                ["BackgroundImage"] = "Imagen de Fondo",
                ["SelectImage"] = "Seleccionar Imagen",
                ["Clear"] = "Limpiar",
                ["Current"] = "Actual",
                ["Interface"] = "Interfaz",
                ["ProgramInformation"] = "Información del Programa",
                ["TotalClients"] = "Total de Clientes",
                ["TotalWithPlan"] = "Total con Plan",
                ["AppVersion"] = "Versión de la App",
                ["AccountDetails"] = "Detalles de la Cuenta",
                ["Username"] = "Nombre de Usuario",
                ["Expiry"] = "Expiración",
                ["Lifetime"] = "De Por Vida",
                ["LastLogin"] = "Último Inicio de Sesión",
                ["AutoLogin"] = "Inicio Automático",
                ["DiscordRPC"] = "Discord RPC",
                ["GameFilters"] = "Filtros de Juegos",
                ["FilterName"] = "Nombre del Filtro",
                ["Type"] = "Tipo",
                ["Platform"] = "Plataforma",
                ["Enabled"] = "Habilitado",
                ["Filtering"] = "Filtrado",
                ["PortFiltering"] = "Filtrado de Puertos",
                ["Port"] = "Puerto",
                ["ISPFiltering"] = "Filtrado de ISP",
                ["ISP"] = "ISP",
                ["SavedLabels"] = "Etiquetas Guardadas",
                ["ID"] = "ID",
                ["Label"] = "Etiqueta",
                ["IPAddress"] = "Dirección IP",
                ["CopyToClipboard"] = "Copiar al Portapapeles",
                ["ClearSelectedRow"] = "Limpiar Fila Seleccionada",
                ["ClearAll"] = "Limpiar Todo",
                ["SearchLabel"] = "Buscar Etiqueta",
                ["CreateNewLabel"] = "Crear Nueva Etiqueta",
                ["Logout"] = "Cerrar Sesión",
                ["OpenLogFile"] = "Abrir Archivo de Registro"
            };
        }

        private Dictionary<string, string> GetFrenchTranslations()
        {
            return new Dictionary<string, string>
            {
                ["Settings"] = "Paramètres",
                ["GENERAL"] = "GÉNÉRAL",
                ["RememberLastSelectedInterface"] = "Se Souvenir de la Dernière Interface Sélectionnée",
                ["RememberLastSelectedTargets"] = "Se Souvenir des Derniers Objectifs Sélectionnés",
                ["UseDiscordRichPresence"] = "Utiliser Discord Rich Presence",
                ["TAB_VISIBILITY"] = "VISIBILITÉ DES ONGLETS",
                ["ShowFilteredGamesTab"] = "Afficher l'Onglet des Jeux Filtrés",
                ["ShowOtherInfoTab"] = "Afficher l'Onglet Autres Informations",
                ["ShowXboxTab"] = "Afficher l'Onglet Xbox",
                ["ShowPlayStationTab"] = "Afficher l'Onglet PlayStation",
                ["ShowToolTab"] = "Afficher l'Onglet Outils",
                ["ShowArpSpoofingTab"] = "Afficher l'Onglet ARP Spoofing",
                ["LANGUAGE"] = "LANGUE",
                ["MISCELLANEOUS"] = "DIVERS",
                ["AutoRemoveInactiveIPs"] = "Supprimer Automatiquement les IPs Inactives",
                ["BackgroundImage"] = "Image de Fond",
                ["SelectImage"] = "Sélectionner une Image",
                ["Clear"] = "Effacer",
                ["Current"] = "Actuel",
                ["Interface"] = "Interface",
                ["ProgramInformation"] = "Informations du Programme",
                ["TotalClients"] = "Total des Clients",
                ["TotalWithPlan"] = "Total avec Plan",
                ["AppVersion"] = "Version de l'Application",
                ["AccountDetails"] = "Détails du Compte",
                ["Username"] = "Nom d'Utilisateur",
                ["Expiry"] = "Expiration",
                ["Lifetime"] = "À Vie",
                ["LastLogin"] = "Dernière Connexion",
                ["AutoLogin"] = "Connexion Automatique",
                ["DiscordRPC"] = "Discord RPC",
                ["GameFilters"] = "Filtres de Jeux",
                ["FilterName"] = "Nom du Filtre",
                ["Type"] = "Type",
                ["Platform"] = "Plateforme",
                ["Enabled"] = "Activé",
                ["Filtering"] = "Filtrage",
                ["PortFiltering"] = "Filtrage des Ports",
                ["Port"] = "Port",
                ["ISPFiltering"] = "Filtrage ISP",
                ["ISP"] = "ISP",
                ["SavedLabels"] = "Étiquettes Enregistrées",
                ["ID"] = "ID",
                ["Label"] = "Étiquettes",
                ["IPAddress"] = "Adresse IP",
                ["CopyToClipboard"] = "Copier dans le Presse-papiers",
                ["ClearSelectedRow"] = "Effacer la Ligne Sélectionnée",
                ["ClearAll"] = "Tout Effacer",
                ["SearchLabel"] = "Rechercher une Étiquette",
                ["CreateNewLabel"] = "Créer une Nouvelle Étiquette",
                ["Logout"] = "Déconnexion",
                ["OpenLogFile"] = "Ouvrir le Fichier Journal"
            };
        }

        private Dictionary<string, string> GetGermanTranslations()
        {
            return new Dictionary<string, string>
            {
                ["Settings"] = "Einstellungen",
                ["GENERAL"] = "ALLGEMEIN",
                ["RememberLastSelectedInterface"] = "Zuletzt Ausgewählte Schnittstelle Merken",
                ["RememberLastSelectedTargets"] = "Zuletzt Ausgewählte Ziele Merken",
                ["UseDiscordRichPresence"] = "Discord Rich Presence Verwenden",
                ["TAB_VISIBILITY"] = "REITER-SICHTBARKEIT",
                ["ShowFilteredGamesTab"] = "Gefilterte Spiele Reiter Anzeigen",
                ["ShowOtherInfoTab"] = "Weitere Informationen Reiter Anzeigen",
                ["ShowXboxTab"] = "Xbox Reiter Anzeigen",
                ["ShowPlayStationTab"] = "PlayStation Reiter Anzeigen",
                ["ShowToolTab"] = "Werkzeuge Reiter Anzeigen",
                ["ShowArpSpoofingTab"] = "ARP Spoofing Reiter Anzeigen",
                ["LANGUAGE"] = "SPRACHE",
                ["MISCELLANEOUS"] = "VERSCHIEDENES",
                ["AutoRemoveInactiveIPs"] = "Inaktive IPs Automatisch Entfernen",
                ["BackgroundImage"] = "Hintergrundbild",
                ["SelectImage"] = "Bild Auswählen",
                ["Clear"] = "Löschen",
                ["Current"] = "Aktuell",
                ["Interface"] = "Benutzeroberfläche",
                ["ProgramInformation"] = "Programminformationen",
                ["TotalClients"] = "Gesamtkunden",
                ["TotalWithPlan"] = "Gesamt mit Plan",
                ["AppVersion"] = "App-Version",
                ["AccountDetails"] = "Kontodetails",
                ["Username"] = "Benutzername",
                ["Expiry"] = "Ablauf",
                ["Lifetime"] = "Lebenslang",
                ["LastLogin"] = "Letzte Anmeldung",
                ["AutoLogin"] = "Automatische Anmeldung",
                ["DiscordRPC"] = "Discord RPC",
                ["GameFilters"] = "Spielefilter",
                ["FilterName"] = "Filtername",
                ["Type"] = "Typ",
                ["Platform"] = "Plattform",
                ["Enabled"] = "Aktiviert",
                ["Filtering"] = "Filterung",
                ["PortFiltering"] = "Portfilterung",
                ["Port"] = "Port",
                ["ISPFiltering"] = "ISP-Filterung",
                ["ISP"] = "ISP",
                ["SavedLabels"] = "Gespeicherte Beschriftungen",
                ["ID"] = "ID",
                ["Label"] = "Beschriftung",
                ["IPAddress"] = "IP-Adresse",
                ["CopyToClipboard"] = "In Zwischenablage Kopieren",
                ["ClearSelectedRow"] = "Ausgewählte Zeile Löschen",
                ["ClearAll"] = "Alle Löschen",
                ["SearchLabel"] = "Beschriftung Suchen",
                ["CreateNewLabel"] = "Neue Beschriftung Erstellen",
                ["Logout"] = "Abmelden",
                ["OpenLogFile"] = "Protokolldatei Öffnen"
            };
        }

        private Dictionary<string, string> GetItalianTranslations()
        {
            return new Dictionary<string, string>
            {
                ["Settings"] = "Impostazioni",
                ["GENERAL"] = "GENERALE",
                ["RememberLastSelectedInterface"] = "Ricorda Interfaccia Selezionata",
                ["RememberLastSelectedTargets"] = "Ricorda Obiettivi Selezionati",
                ["UseDiscordRichPresence"] = "Usa Discord Rich Presence",
                ["TAB_VISIBILITY"] = "VISIBILITÀ SCHEDE",
                ["ShowFilteredGamesTab"] = "Mostra Scheda Giochi Filtrati",
                ["ShowOtherInfoTab"] = "Mostra Scheda Altre Informazioni",
                ["ShowXboxTab"] = "Mostra Scheda Xbox",
                ["ShowPlayStationTab"] = "Mostra Scheda PlayStation",
                ["ShowToolTab"] = "Mostra Scheda Strumenti",
                ["ShowArpSpoofingTab"] = "Mostra Scheda ARP Spoofing",
                ["LANGUAGE"] = "LINGUA",
                ["MISCELLANEOUS"] = "VARIE",
                ["AutoRemoveInactiveIPs"] = "Rimuovi Automaticamente IP Inattivi",
                ["BackgroundImage"] = "Immagine di Sfondo",
                ["SelectImage"] = "Seleziona Immagine",
                ["Clear"] = "Cancella",
                ["Current"] = "Attuale",
                ["Interface"] = "Interfaccia",
                ["ProgramInformation"] = "Informazioni del Programma",
                ["TotalClients"] = "Totale Clienti",
                ["TotalWithPlan"] = "Totale con Piano",
                ["AppVersion"] = "Versione App",
                ["AccountDetails"] = "Dettagli Account",
                ["Username"] = "Nome Utente",
                ["Expiry"] = "Scadenza",
                ["Lifetime"] = "A Vita",
                ["LastLogin"] = "Ultimo Accesso",
                ["AutoLogin"] = "Accesso Automatico",
                ["DiscordRPC"] = "Discord RPC",
                ["GameFilters"] = "Filtri Giochi",
                ["FilterName"] = "Nome Filtro",
                ["Type"] = "Tipo",
                ["Platform"] = "Piattaforma",
                ["Enabled"] = "Abilitato",
                ["Filtering"] = "Filtraggio",
                ["PortFiltering"] = "Filtraggio Porte",
                ["Port"] = "Porta",
                ["ISPFiltering"] = "Filtraggio ISP",
                ["ISP"] = "ISP",
                ["SavedLabels"] = "Etichette Salvate",
                ["ID"] = "ID",
                ["Label"] = "Etichetta",
                ["IPAddress"] = "Indirizzo IP",
                ["CopyToClipboard"] = "Copia negli Appunti",
                ["ClearSelectedRow"] = "Cancella Riga Selezionata",
                ["ClearAll"] = "Cancella Tutto",
                ["SearchLabel"] = "Cerca Etichetta",
                ["CreateNewLabel"] = "Crea Nuova Etichetta",
                ["Logout"] = "Esci",
                ["OpenLogFile"] = "Apri File di Log"
            };
        }

        private Dictionary<string, string> GetPortugueseTranslations()
        {
            return new Dictionary<string, string>
            {
                ["Settings"] = "Configurações",
                ["GENERAL"] = "GERAL",
                ["RememberLastSelectedInterface"] = "Lembrar Interface Selecionada",
                ["RememberLastSelectedTargets"] = "Lembrar Alvos Selecionados",
                ["UseDiscordRichPresence"] = "Usar Discord Rich Presence",
                ["TAB_VISIBILITY"] = "VISIBILIDADE DAS ABAS",
                ["ShowFilteredGamesTab"] = "Mostrar Aba de Jogos Filtrados",
                ["ShowOtherInfoTab"] = "Mostrar Aba de Outras Informações",
                ["ShowXboxTab"] = "Mostrar Aba Xbox",
                ["ShowPlayStationTab"] = "Mostrar Aba PlayStation",
                ["ShowToolTab"] = "Mostrar Aba de Ferramentas",
                ["ShowArpSpoofingTab"] = "Mostrar Aba ARP Spoofing",
                ["LANGUAGE"] = "IDIOMA",
                ["MISCELLANEOUS"] = "DIVERSOS",
                ["AutoRemoveInactiveIPs"] = "Remover Automaticamente IPs Inativos",
                ["BackgroundImage"] = "Imagem de Fundo",
                ["SelectImage"] = "Selecionar Imagem",
                ["Clear"] = "Limpar",
                ["Current"] = "Atual",
                ["Interface"] = "Interface",
                ["ProgramInformation"] = "Informações do Programa",
                ["TotalClients"] = "Total de Clientes",
                ["TotalWithPlan"] = "Total com Plano",
                ["AppVersion"] = "Versão do App",
                ["AccountDetails"] = "Detalhes da Conta",
                ["Username"] = "Nome de Usuário",
                ["Expiry"] = "Expiração",
                ["Lifetime"] = "Vitalício",
                ["LastLogin"] = "Último Login",
                ["AutoLogin"] = "Login Automático",
                ["DiscordRPC"] = "Discord RPC",
                ["GameFilters"] = "Filtros de Jogos",
                ["FilterName"] = "Nome do Filtro",
                ["Type"] = "Tipo",
                ["Platform"] = "Plataforma",
                ["Enabled"] = "Habilitado",
                ["Filtering"] = "Filtragem",
                ["PortFiltering"] = "Filtragem de Portas",
                ["Port"] = "Porta",
                ["ISPFiltering"] = "Filtragem de ISP",
                ["ISP"] = "ISP",
                ["SavedLabels"] = "Rótulos Salvos",
                ["ID"] = "ID",
                ["Label"] = "Rótulo",
                ["IPAddress"] = "Endereço IP",
                ["CopyToClipboard"] = "Copiar para Área de Transferência",
                ["ClearSelectedRow"] = "Limpar Linha Selecionada",
                ["ClearAll"] = "Limpar Tudo",
                ["SearchLabel"] = "Pesquisar Rótulo",
                ["CreateNewLabel"] = "Criar Novo Rótulo",
                ["Logout"] = "Sair",
                ["OpenLogFile"] = "Abrir Arquivo de Log"
            };
        }

        private Dictionary<string, string> GetRussianTranslations()
        {
            return new Dictionary<string, string>
            {
                ["Settings"] = "Настройки",
                ["GENERAL"] = "ОБЩИЕ",
                ["RememberLastSelectedInterface"] = "Запомнить Выбранный Интерфейс",
                ["RememberLastSelectedTargets"] = "Запомнить Выбранные Цели",
                ["UseDiscordRichPresence"] = "Использовать Discord Rich Presence",
                ["TAB_VISIBILITY"] = "ВИДИМОСТЬ ВКЛАДОК",
                ["ShowFilteredGamesTab"] = "Показать Вкладку Отфильтрованных Игр",
                ["ShowOtherInfoTab"] = "Показать Вкладку Другой Информации",
                ["ShowXboxTab"] = "Показать Вкладку Xbox",
                ["ShowPlayStationTab"] = "Показать Вкладку PlayStation",
                ["ShowToolTab"] = "Показать Вкладку Инструментов",
                ["ShowArpSpoofingTab"] = "Показать Вкладку ARP Spoofing",
                ["LANGUAGE"] = "ЯЗЫК",
                ["MISCELLANEOUS"] = "РАЗНОЕ",
                ["AutoRemoveInactiveIPs"] = "Автоматически Удалять Неактивные IP",
                ["BackgroundImage"] = "Фоновое Изображение",
                ["SelectImage"] = "Выбрать Изображение",
                ["Clear"] = "Очистить",
                ["Current"] = "Текущий",
                ["Interface"] = "Интерфейс",
                ["ProgramInformation"] = "Информация о Программе",
                ["TotalClients"] = "Всего Клиентов",
                ["TotalWithPlan"] = "Всего с Планом",
                ["AppVersion"] = "Версия Приложения",
                ["AccountDetails"] = "Детали Аккаунта",
                ["Username"] = "Имя Пользователя",
                ["Expiry"] = "Срок Действия",
                ["Lifetime"] = "Пожизненно",
                ["LastLogin"] = "Последний Вход",
                ["AutoLogin"] = "Автоматический Вход",
                ["DiscordRPC"] = "Discord RPC",
                ["GameFilters"] = "Фильтры Игр",
                ["FilterName"] = "Название Фильтра",
                ["Type"] = "Тип",
                ["Platform"] = "Платформа",
                ["Enabled"] = "Включено",
                ["Filtering"] = "Фильтрация",
                ["PortFiltering"] = "Фильтрация Порт",
                ["Port"] = "Порт",
                ["ISPFiltering"] = "Фильтрация ISP",
                ["ISP"] = "ISP",
                ["SavedLabels"] = "Сохранённые Метки",
                ["ID"] = "ID",
                ["Label"] = "Метка",
                ["IPAddress"] = "IP Адрес",
                ["CopyToClipboard"] = "Копировать в Буфер Обмена",
                ["ClearSelectedRow"] = "Очистить Выбранную Строку",
                ["ClearAll"] = "Очистить Всё",
                ["SearchLabel"] = "Поиск Метки",
                ["CreateNewLabel"] = "Создать Новую Метку",
                ["Logout"] = "Выйти",
                ["OpenLogFile"] = "Открыть Файл Лога"
            };
        }

        private Dictionary<string, string> GetChineseTranslations()
        {
            return new Dictionary<string, string>
            {
                ["Settings"] = "设置",
                ["GENERAL"] = "常规",
                ["RememberLastSelectedInterface"] = "记住最后选择的接口",
                ["RememberLastSelectedTargets"] = "记住最后选择的目标",
                ["UseDiscordRichPresence"] = "使用 Discord Rich Presence",
                ["TAB_VISIBILITY"] = "标签页可见性",
                ["ShowFilteredGamesTab"] = "显示已过滤游戏标签页",
                ["ShowOtherInfoTab"] = "显示其他信息标签页",
                ["ShowXboxTab"] = "显示 Xbox 标签页",
                ["ShowPlayStationTab"] = "显示 PlayStation 标签页",
                ["ShowToolTab"] = "显示工具标签页",
                ["ShowArpSpoofingTab"] = "显示 ARP 欺骗标签页",
                ["LANGUAGE"] = "语言",
                ["MISCELLANEOUS"] = "杂项",
                ["AutoRemoveInactiveIPs"] = "自动移除非活动 IP",
                ["BackgroundImage"] = "背景图片",
                ["SelectImage"] = "选择图片",
                ["Clear"] = "清除",
                ["Current"] = "当前",
                ["Interface"] = "界面",
                ["ProgramInformation"] = "程序信息",
                ["TotalClients"] = "总客户数",
                ["TotalWithPlan"] = "有计划的客户数",
                ["AppVersion"] = "应用版本",
                ["AccountDetails"] = "账户详情",
                ["Username"] = "用户名",
                ["Expiry"] = "到期",
                ["Lifetime"] = "终身",
                ["LastLogin"] = "最后登录",
                ["AutoLogin"] = "自动登录",
                ["DiscordRPC"] = "Discord RPC",
                ["GameFilters"] = "游戏过滤器",
                ["FilterName"] = "过滤器名称",
                ["Type"] = "类型",
                ["Platform"] = "平台",
                ["Enabled"] = "已启用",
                ["Filtering"] = "过滤",
                ["PortFiltering"] = "端口过滤",
                ["Port"] = "端口",
                ["ISPFiltering"] = "ISP 过滤",
                ["ISP"] = "ISP",
                ["SavedLabels"] = "已保存标签",
                ["ID"] = "ID",
                ["Label"] = "标签",
                ["IPAddress"] = "IP 地址",
                ["CopyToClipboard"] = "复制到剪贴板",
                ["ClearSelectedRow"] = "清除所选行",
                ["ClearAll"] = "清除全部",
                ["SearchLabel"] = "搜索标签",
                ["CreateNewLabel"] = "创建新标签",
                ["Logout"] = "登出",
                ["OpenLogFile"] = "打开日志文件"
            };
        }

        private Dictionary<string, string> GetJapaneseTranslations()
        {
            return new Dictionary<string, string>
            {
                ["Settings"] = "設定",
                ["GENERAL"] = "一般",
                ["RememberLastSelectedInterface"] = "最後に選択したインターフェースを記憶",
                ["RememberLastSelectedTargets"] = "最後に選択したターゲットを記憶",
                ["UseDiscordRichPresence"] = "Discord Rich Presence を使用",
                ["TAB_VISIBILITY"] = "タブの表示",
                ["ShowFilteredGamesTab"] = "フィルタリングされたゲームタブを表示",
                ["ShowOtherInfoTab"] = "その他の情報タブを表示",
                ["ShowXboxTab"] = "Xbox タブを表示",
                ["ShowPlayStationTab"] = "PlayStation タブを表示",
                ["ShowToolTab"] = "ツールタブを表示",
                ["ShowArpSpoofingTab"] = "ARP スプーフィングタブを表示",
                ["LANGUAGE"] = "言語",
                ["MISCELLANEOUS"] = "その他",
                ["AutoRemoveInactiveIPs"] = "非アクティブな IP を自動削除",
                ["BackgroundImage"] = "背景画像",
                ["SelectImage"] = "画像を選択",
                ["Clear"] = "クリア",
                ["Current"] = "現在",
                ["Interface"] = "インターフェース",
                ["ProgramInformation"] = "プログラム情報",
                ["TotalClients"] = "総クライアント数",
                ["TotalWithPlan"] = "プランありの総数",
                ["AppVersion"] = "アプリバージョン",
                ["AccountDetails"] = "アカウント詳細",
                ["Username"] = "ユーザー名",
                ["Expiry"] = "有効期限",
                ["Lifetime"] = "終身",
                ["LastLogin"] = "最終ログイン",
                ["AutoLogin"] = "自動ログイン",
                ["DiscordRPC"] = "Discord RPC",
                ["GameFilters"] = "ゲームフィルター",
                ["FilterName"] = "フィルター名",
                ["Type"] = "タイプ",
                ["Platform"] = "プラットフォーム",
                ["Enabled"] = "有効",
                ["Filtering"] = "フィルタリング",
                ["PortFiltering"] = "ポートフィルタリング",
                ["Port"] = "ポート",
                ["ISPFiltering"] = "ISP フィルタリング",
                ["ISP"] = "ISP",
                ["SavedLabels"] = "保存されたラベル",
                ["ID"] = "ID",
                ["Label"] = "ラベル",
                ["IPAddress"] = "IP アドレス",
                ["CopyToClipboard"] = "クリップボードにコピー",
                ["ClearSelectedRow"] = "選択した行をクリア",
                ["ClearAll"] = "すべてクリア",
                ["SearchLabel"] = "ラベルを検索",
                ["CreateNewLabel"] = "新しいラベルを作成",
                ["Logout"] = "ログアウト",
                ["OpenLogFile"] = "ログファイルを開く"
            };
        }

        private Dictionary<string, string> GetKoreanTranslations()
        {
            return new Dictionary<string, string>
            {
                ["Settings"] = "설정",
                ["GENERAL"] = "일반",
                ["RememberLastSelectedInterface"] = "마지막으로 선택한 인터페이스 기억",
                ["RememberLastSelectedTargets"] = "마지막으로 선택한 대상 기억",
                ["UseDiscordRichPresence"] = "Discord Rich Presence 사용",
                ["TAB_VISIBILITY"] = "탭 표시",
                ["ShowFilteredGamesTab"] = "필터링된 게임 탭 표시",
                ["ShowOtherInfoTab"] = "기타 정보 탭 표시",
                ["ShowXboxTab"] = "Xbox 탭 표시",
                ["ShowPlayStationTab"] = "PlayStation 탭 표시",
                ["ShowToolTab"] = "도구 탭 표시",
                ["ShowArpSpoofingTab"] = "ARP 스푸핑 탭 표시",
                ["LANGUAGE"] = "언어",
                ["MISCELLANEOUS"] = "기타",
                ["AutoRemoveInactiveIPs"] = "비활성 IP 자동 제거",
                ["BackgroundImage"] = "배경 이미지",
                ["SelectImage"] = "이미지 선택",
                ["Clear"] = "지우기",
                ["Current"] = "현재",
                ["Interface"] = "인터페이스",
                ["ProgramInformation"] = "프로그램 정보",
                ["TotalClients"] = "총 클라이언트",
                ["TotalWithPlan"] = "플랜 있는 총계",
                ["AppVersion"] = "앱 버전",
                ["AccountDetails"] = "계정 세부 정보",
                ["Username"] = "사용자 이름",
                ["Expiry"] = "만료",
                ["Lifetime"] = "평생",
                ["LastLogin"] = "마지막 로그인",
                ["AutoLogin"] = "자동 로그인",
                ["DiscordRPC"] = "Discord RPC",
                ["GameFilters"] = "게임 필터",
                ["FilterName"] = "필터 이름",
                ["Type"] = "유형",
                ["Platform"] = "플랫폼",
                ["Enabled"] = "활성화됨",
                ["Filtering"] = "필터링",
                ["PortFiltering"] = "포트 필터링",
                ["Port"] = "포트",
                ["ISPFiltering"] = "ISP 필터링",
                ["ISP"] = "ISP",
                ["SavedLabels"] = "저장된 레이블",
                ["ID"] = "ID",
                ["Label"] = "레이블",
                ["IPAddress"] = "IP 주소",
                ["CopyToClipboard"] = "클립보드에 복사",
                ["ClearSelectedRow"] = "선택한 행 지우기",
                ["ClearAll"] = "모두 지우기",
                ["SearchLabel"] = "레이블 검색",
                ["CreateNewLabel"] = "새 레이블 만들기",
                ["Logout"] = "로그아웃",
                ["OpenLogFile"] = "로그 파일 열기"
            };
        }
    }

    public class LanguageInfo
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
