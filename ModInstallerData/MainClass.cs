/* 
 * Mod Installer Dynamic Link Library
 * Copyright (C) 2020  Jakub Mareček (info@jakubmarecek.cz)
 * 
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * 
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with Mod Installer.  If not, see <https://www.gnu.org/licenses/>.
 */

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using FluentFTP;
using Gibbed.Dunia2.FileFormats;
using Gibbed.IO;
using Microsoft.Win32;
using ModInstallerDataCore;
using SteamAcfReader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ModInstallerData
{
    /*internal enum AccentState
    {
        ACCENT_DISABLED = 0,
        ACCENT_ENABLE_GRADIENT = 1,
        ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
        ACCENT_ENABLE_BLURBEHIND = 3,
        ACCENT_ENABLE_ACRYLICBLURBEHIND = 4,
        ACCENT_INVALID_STATE = 5
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct AccentPolicy
    {
        public AccentState AccentState;
        public uint AccentFlags;
        public uint GradientColor;
        public uint AnimationId;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct WindowCompositionAttributeData
    {
        public WindowCompositionAttribute Attribute;
        public IntPtr Data;
        public int SizeOfData;
    }

    internal enum WindowCompositionAttribute
    {
        WCA_ACCENT_POLICY = 19
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct FLASHWINFO
    {
        public UInt32 cbSize;
        public IntPtr hwnd;
        public UInt32 dwFlags;
        public UInt32 uCount;
        public Int32 dwTimeout;
    }*/

    public class MainClass
    {
        /*[DllImport("kernel32.dll", EntryPoint = "AllocConsole", SetLastError = true, CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        private static extern int AllocConsole();

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        /*[DllImport("user32.dll")]
        internal static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);*

        [DllImport("user32.dll")]
        static extern Int32 FlashWindowEx(ref FLASHWINFO pwfi);

        [DllImport("kernel32.dll", EntryPoint = "GetStdHandle", SetLastError = true, CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        private static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);

        [DllImport("user32.dll")]
        static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("user32.dll")]
        static extern int TrackPopupMenu(IntPtr hMenu, uint uFlags, int x, int y, int nReserved, IntPtr hWnd, IntPtr prcRect);

        [DllImport("user32.dll")]
        static extern bool RemoveMenu(IntPtr hMenu, uint uPosition, uint uFlags);

        //[DllImport("user32.dll")]
        //static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
        //struct RECT { public int left, top, right, bottom; }

        private const int STD_OUTPUT_HANDLE = -11;

        private const int GWL_STYLE = -16;
        private const int WS_MAXIMIZEBOX = 0x10000;
        //private const int SW_SHOW = 5;

        //private const UInt32 FLASHW_STOP = 0;
        //private const UInt32 FLASHW_CAPTION = 1;
        //private const UInt32 FLASHW_TRAY = 2;
        private const UInt32 FLASHW_ALL = 3;
        //private const UInt32 FLASHW_TIMER = 4;
        private const UInt32 FLASHW_TIMERNOFG = 12;*/

        public delegate Task<bool> ShowDialogDlg(string DialogHeader, string DialogDescription, string DialogOK, bool DialogNOKShow = false, string DialogNOK = "", bool DialogInput = false, bool DialogOKShow = true, bool DialogLoading1Visible = false);
        public delegate Task<(bool, string)> ShowInputDialogDlg(string DialogHeader, string DialogDescription, string DialogOK, string DialogNOK);
        public delegate Task ShowDialogLoadingDlg(string DialogHeader, string DialogDescription, string DialogCancelBtn = "", string DialogCancelHeader = "", string DialogCancelText = "");
        public delegate Task HideDialogDlg();

        private readonly ShowDialogDlg ShowDialog;
        private readonly ShowInputDialogDlg ShowInputDialog;
        private readonly ShowDialogLoadingDlg ShowDialogLoading;
        private readonly HideDialogDlg HideDialog;

        private readonly string[] rewardEditorItemsIDs = new string[]
        {
            "9D78A1F366072000", // ItemSpring
            "3545A4F366072000", // ItemTitanium
            "29E198F366072000", // ItemCarbonFiber
            "D258A1F366072000", // ItemGear
            "B38AB6F364072000", // ItemCopper
            "772CB7F364072000", // ItemComponents
            "8216B7F364072000", // ItemCircuitBoard
            "0603B7F364072000", // ItemDuctTape
            "2318564A67072000"  // ItemEthanol
        };

        private bool enableDiscord = true;
        Timer discordTimer;
        /*Discord.Discord discordClient;
        long startTimestamp;
        int discordUpdateCnt = 0;*/
        //DiscordRPC.DiscordRpcClient discordClient;
        //DiscordRPC.RichPresence discordPresence;

        public static string updaterFile = "";
        private string updaterChangelog = "";

        private readonly static string[] savesBFiles = new string[]
        {
            "",
            "ModInstallerSavesFC2.bin",
            "ModInstallerSavesFC3.bin",
            "",
            "ModInstallerSavesFC4.bin",
            "ModInstallerSavesFCP.bin",
            "ModInstallerSavesFC5.bin",
            "ModInstallerSavesFCND.bin",
            "ModInstallerSavesFC6.bin",
        };
        private readonly static string[][] savesSFiles = new string[][]
        {
            new string[] { },
            new string[] { },
            new string[] { "1.save", "2.save", "3.save", "5.save", "6.save", "7.save" },
            new string[] { },
            new string[] { "1.save", "2.save" },
            new string[]
            {
                "1.save", "2.save", "3.save", "4.save", "5.save", "6.save", "7.save", "8.save", "9.save", "10.save",
                "11.save", "12.save", "13.save", "14.save", "15.save", "16.save", "17.save", "18.save", "19.save", "20.save",
                "21.save", "22.save", "23.save",
            },
            new string[] { "1.save", "2.save" },
            new string[] { "1.save", "2.save" },
            new string[]
            {
                "character0_1.char.save",
                "character0_2.char.save",
                "saveSlot0_1.sav.save",
                "saveSlot0_2.sav.save",

                "character1_1.char.save",
                "character1_2.char.save",
                "saveSlot1_1.sav.save",
                "saveSlot1_2.sav.save",

                "character2_1.char.save",
                "character2_2.char.save",
                "saveSlot2_1.sav.save",
                "saveSlot2_2.sav.save",
            },
        };
        private const string SavesFTPPath = "Far Cry Mod Installer Backup";

        public CoreClass coreClass;

        private List<SettingsFile> availableSettings;

        private string FCSettingsFile = "";
        private string FCSettingsFileBase = "";
        private string FCSavesFile = "";
        public const string miTemp = "ModInstallerTemp";
        private string MIBackup = "";
        private readonly string MIBackupRoot = "Backups" + CoreClass.DS;
        readonly Arguments args;
        //public bool IsFullscreen = false;
        public static ImageBrush headerPictureOpacityMask;
        readonly Timer gameRunsTimer;
        public bool gameIsRunning = false;
        private BinkPlayer binkPlayer = null;
        public static Cursor cursorHand = new Cursor(StandardCursorType.Hand);
        public static Cursor cursorArrow = new Cursor(StandardCursorType.Arrow);
        private const string presetExt = "a3p";
        private const int minCharsToSearch = 2;
        private bool showOnlyScriptPackages = false;
        private string searchTerm = "";
        public string currentLanguage = "";
        private bool debug = false;
        private bool packCredits = true;
        private bool useBgVideo = true;
        //public static bool snowToastNotifications = true;
        private int optionSelectedPackage;
        private int scale = 0;
        private int scaleSec = 0;
        private const double aspectRatio = 1.7777;
        private bool showPackagesInCollision = false;
        private int backgroundImageID = 1;
        public string profilePath = "";
        public string profilePathSec = "";
        public string savesLastSlot = "";
        private bool watchModifiedFiles = true;
        private bool installedPackagesOpened = false;
        public static bool loadingDialog = false;
        private string argumentLoadPreset = "";
        private FileSystemWatcher modifiedFilesWatcher;
        private Thread refreshThread;
        //private string platformType = "";
        private readonly string mainColor = "";
        private readonly string headerColor = "";
        private readonly string textColor = "";
        public  static string redColor = "";
        private readonly static Dictionary<int, string> loadingTexts = new();
        private readonly static List<int> loadingTextsShown = new();
        private int enableSnowEasterEgg = 1;
        private readonly string customRewardsFile = "Z Rewards My Custom." + CoreClass.dirModifiedFilesExt;
        private readonly string rewardObjectPath = "databases\\generic\\rewardobject.ndb";
        private readonly string customWeaponsFile = "Z My Weapons Stats." + CoreClass.dirModifiedFilesExt;
        private readonly string customSightFile = "Z My Sights." + CoreClass.dirModifiedFilesExt;
        public static double progressValue = 0;
        public static HttpClient httpClient;
        public bool OnlySaves = false;
        public bool OnlyScripts = false;
        public List<Category> categories;
        private Dictionary<int, string> wikiPages;
        private Dictionary<long, SavesEntry> saves;
        public ObservableCollection<ListButton> listViewButton;
        private string tempDir;
        private List<string> cachedPics;
        private Dictionary<string, bool> categoriesCollapsed;
        private readonly ItemsControl ic;
        public static Window window;
        private readonly TheArtOfDev.HtmlRenderer.Avalonia.HtmlPanel packageDescription;
        private readonly Image headerPictureViewer;
        private readonly Grid headerPictureViewerBg;
        private PackageOptionUI packageOptionUIs;
        private readonly ScrollViewer packageOptionScrollView;
        private readonly Label packageOptionHeader;
        private readonly Button savesButton;
        private readonly Button button_conflicting;
        private readonly Button button_pack;
        private readonly Button update_button;
        private readonly Button button_restore;
        private readonly Button button_run;
        private readonly Button button_run2;
        private readonly Button button_scripts;
        private readonly TextBlock langEntryHeader;
        private readonly Image backgroundImage;
        private readonly Grid noPkgsText;
        private readonly string packageDescriptionCss = @"
            body {color: ::text:color::; margin: 0; font-family: 'DIN 1451 W1G Mittelschrift'; font-size: 17px; padding: 2px;}
            table {border-collapse:collapse;}
            table, table th, table td {padding:3px;}
            table.bdr, table.bdr th, table.bdr td {border:1px solid #dcdcdc;}
            ol, ul, p {margin-top:0;padding-top:0;}
            img {max-width:100%;}
            a,a:link,a:visited,a:hover,a:active {color: ::main:color::;}
            strong {font-family: 'FCZ';}"; //width:100%;height:150px;

        private const string versionLang = "20231022-1600";

        /// <summary>
        /// Main library class. Contains all functions of mod installer.
        /// </summary>
        public MainClass(
            GameType currentGame,
            ItemsControl Ic,
            Window Window,
            TheArtOfDev.HtmlRenderer.Avalonia.HtmlPanel PackageDescription,
            Image HeaderPictureViewer,
            Grid HeaderPictureViewerBg,
            ScrollViewer PackageOptionScrollView,
            Label PackageOptionHeader,
            Button SavesButton,
            Button button_scripts,
            Button Button_conflicting,
            Button Button_pack,
            Button Update_button,
            TextBlock LangEntryHeader,
            TextBlock versionText,
            Image BackgroundImage,
            Button button_restore,
            Button button_run,
            Button button_run2,
            Button minimizeButton,
            Grid noPkgsText,
            StackPanel internalOptionsList,
            ShowDialogDlg ShowDialogInstance,
            ShowInputDialogDlg ShowInputDialogInstance,
            ShowDialogLoadingDlg ShowDialogLoadingInstance,
            HideDialogDlg HideDialogInstance)
        {
            args = new(Environment.GetCommandLineArgs());

            /*IsFullscreen = args["fullscreen"] != null;
            if (IsFullscreen)
            {
                Window.WindowState = WindowState.Maximized;
                minimizeButton.IsVisible = false;
                Window.CanResize = false;
            }*/

            //_taskbarList = (ITaskbarList4)new CTaskbarList();
            //_taskbarList.HrInit();

            this.ic = Ic;
            window = Window;
            this.packageDescription = PackageDescription;
            this.headerPictureViewer = HeaderPictureViewer;
            this.headerPictureViewerBg = HeaderPictureViewerBg;
            this.packageOptionScrollView = PackageOptionScrollView;
            this.packageOptionHeader = PackageOptionHeader;
            this.savesButton = SavesButton;
            this.button_scripts = button_scripts;
            this.button_conflicting = Button_conflicting;
            this.button_pack = Button_pack;
            this.langEntryHeader = LangEntryHeader;
            this.update_button = Update_button;
            this.backgroundImage = BackgroundImage;
            this.button_restore = button_restore;
            this.button_run = button_run;
            this.button_run2 = button_run2;
            this.noPkgsText = noPkgsText;

            this.ShowDialog = ShowDialogInstance;
            this.ShowInputDialog = ShowInputDialogInstance;
            this.ShowDialogLoading = ShowDialogLoadingInstance;
            this.HideDialog = HideDialogInstance;

            ScaleWindow();

            Init(currentGame);

            listViewButton = new ObservableCollection<ListButton>();

            try
            {
                if (currentGame == GameType.FarCry2)
                {
                    coreClass.selResF = "FC2MI";
                    packageDescription.SetScrollBarWidth(30);
                }
                if (currentGame == GameType.FarCry3)
                {
                    coreClass.selResF = "FC3MI";
                }
                if (currentGame == GameType.FarCry4)
                {
                    coreClass.selResF = "FC4MI";
                }
                if (currentGame == GameType.FarCryPrimal)
                {
                    coreClass.selResF = "FCPMI";
                }
                if (currentGame == GameType.FarCry5)
                {
                    coreClass.selResF = "FC5MI";
                }
                if (currentGame == GameType.FarCryNewDawn)
                {
                    coreClass.selResF = "FCNDMI";
                }
                if (currentGame == GameType.FarCry6)
                {
                    coreClass.selResF = "FC6MI";
                    //packageDescription.SetScrollBarWidth(9);
                }

                //packageDescription.SetStyle("pack://application:,,,/FCModInstaller;Component/" + selResF + "/Style.xaml");
                //packageDescription.SetScrollBarStyle("ScrollBar");
                
                TheArtOfDev.HtmlRenderer.Avalonia.HtmlRender.AddFontFamily(new FontFamily("avares://DuniaModInstaller/Resources/Fonts/URANIACZECH.ttf#Urania Czech"));
                TheArtOfDev.HtmlRenderer.Avalonia.HtmlRender.AddFontFamily(new FontFamily("avares://DuniaModInstaller/Resources/Fonts/DogtownTypewriter.ttf#Dogtown Typewriter"));
                TheArtOfDev.HtmlRenderer.Avalonia.HtmlRender.AddFontFamily(new FontFamily("avares://DuniaModInstaller/Resources/Fonts/FC-Bold.ttf#FCZ"));
                TheArtOfDev.HtmlRenderer.Avalonia.HtmlRender.AddFontFamily(new FontFamily("avares://DuniaModInstaller/Resources/Fonts/FC-Regular.ttf#DIN Mittelschrift LT W1G"));
                //TheArtOfDev.HtmlRenderer.Avalonia.HtmlRender.AddFontFamily(new FontFamily("avares://DuniaModInstaller/Resources/Fonts/FCT-Common.ttf#TT Commons Ubisoft"));
                TheArtOfDev.HtmlRenderer.Avalonia.HtmlRender.AddFontFamily(new FontFamily("avares://DuniaModInstaller/Resources/Fonts/FCT-Titling.ttf#TitlingGothicFB"));
                
                // add font to description view area
                /*foreach (FontFamily fontFamily in Fonts.GetFontFamilies(new Uri("pack://application:,,,/;Component/"), "./" + selResF + "/Resources/Fonts/"))
                {
                    TheArtOfDev.HtmlRenderer.Avalonia.HtmlRender.AddFontFamily(fontFamily);
                }

                foreach (FontFamily fontFamily in Fonts.GetFontFamilies(new Uri("pack://application:,,,/FCModInstaller;Component/"), "./Resources/Fonts/"))
                {
                    TheArtOfDev.HtmlRenderer.Avalonia.HtmlRender.AddFontFamily(fontFamily);
                }*

                /*foreach (FontFamily fontFamily in Fonts.GetFontFamilies(new Uri("pack://application:,,,/ModInstallerData;Component/"), "./Resources/Fonts/"))
                {
                    TheArtOfDev.HtmlRenderer.WPF.HtmlRender.AddFontFamily(fontFamily);
                }*/

                packageDescription.LinkClicked += OnLinkClicked;

                // replace program's main color
                Color a = (Color)window.FindResource("ui_mainColor");
                mainColor = string.Format("#{0:X2}{1:X2}{2:X2}", a.R, a.G, a.B);

                a = (Color)window.FindResource("ui_headerColor");
                headerColor = string.Format("#{0:X2}{1:X2}{2:X2}", a.R, a.G, a.B);

                a = (Color)window.FindResource("ui_textColor");
                textColor = string.Format("#{0:X2}{1:X2}{2:X2}", a.R, a.G, a.B);
                
                redColor = "#ff0000";

                if (currentGame == GameType.FarCry6)
                {
                    packageDescriptionCss += ".header-text {color: ::header:color::;font-size:24px;margin-bottom:10px;font-family:'TitlingGothicFB';padding-left:10px;border-bottom: 3px solid ::header:color::;text-transform: uppercase;}";
                }
                else if (currentGame == GameType.FarCry2)
                {
                    packageDescriptionCss += ".header-text {color: ::header:color::;font-size:25px;margin-bottom:10px;font-family:'Dogtown Typewriter';} body {font-family: 'Urania Czech';font-size: 20px;}";
                    redColor = "#aa0000";
                }
                else
                    packageDescriptionCss += ".header-text {color: ::header:color::;font-size:25px;font-family:FCZ;margin-bottom:10px}";

                //if (currentGame == GameType.FarCry5 || currentGame == GameType.FarCryNewDawn)
                //    EnableBlur();

                ChangeUI(0);
                DisableMaximize();
                //LoadSettings(); moved on 11-26 to new func - prepare first window
                LoadMultithreadSettings();

                LoadVersionNumber(versionText);


                if (currentGame != GameType.FarCry4)
                    LoadHeaderPicOpacityMask("viewer_mask.png");

#if !LINUXBUILD
                GameRunsTimer_Tick();
                gameRunsTimer = new Timer(_ => GameRunsTimer_Tick(), null, 0, 5000);
#endif

                HttpClientHandler clientHandler = new();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };
                httpClient = new(clientHandler);
            }
            catch (Exception ex)
            {
                Logging.Write("Serious error during launch. Can't continue.");
                Logging.Write(ex.ToString());
                Environment.Exit(0);
            }

#if LINUXBUILD
            button_run.IsVisible = false;
            button_run2.IsVisible = false;
            Logging.Write("Running under Linux, some functions will not be available.");
#endif

            packageOptionUIs = new();

            for (int i = 0; i < 100; i++)
            {
                Button btn1 = new()
                {
                    Cursor = cursorHand,
                    Tag = i.ToString()
                };
                btn1.Classes.Add("SelectButtonArrow");
                btn1.Click += new EventHandler<RoutedEventArgs>(async (s, e) => { await OptionChangeSelected(2, int.Parse((s as Button).Tag as string)); });
                Button btn2 = new()
                {
                    Cursor = cursorHand,
                    Tag = i.ToString()
                };
                btn2.Classes.Add("SelectButtonArrow2");
                btn2.Click += new EventHandler<RoutedEventArgs>(async (s, e) => { await OptionChangeSelected(1, int.Parse((s as Button).Tag as string)); });
                Avalonia.Controls.Shapes.Rectangle rectangle = new();
                rectangle.Classes.Add("SelectButtonRect");
                StackPanel stackPanel = new()
                {
                    Name = "packageOptionPanel" + i.ToString()
                };
                stackPanel.Classes.Add("SelectButtonStack");
                stackPanel.Children.Add(rectangle);
                Grid grid = new();
                grid.Classes.Add("SelectButtonControlsInner");
                grid.Children.Add(btn1);
                grid.Children.Add(stackPanel);
                grid.Children.Add(btn2);
                Grid grid2 = new();
                grid2.Classes.Add("SelectButtonControls");
                grid2.Children.Add(grid);
                TextBlock textBlock1 = new()
                {
                    Name = "packageOptionName" + i.ToString()
                };
                textBlock1.Classes.Add("SelectButtonName");
                TextBlock textBlock2 = new()
                {
                    Name = "packageOptionSelected" + i.ToString()
                };
                textBlock2.Classes.Add("SelectButtonName");
                textBlock2.Classes.Add("SelectButtonText");
                Grid grid3 = new();
                grid3.Children.Add(textBlock1);
                grid3.Children.Add(textBlock2);
                grid3.Children.Add(grid2);

                int padding = 5;

                if (coreClass.CurrentGame == GameType.FarCry6 || coreClass.CurrentGame == GameType.FarCry2) padding = 0;

                ContentControl contentControl = new()
                {
                    Margin = new Thickness(0, padding, 0, 0),
                    Name = "packageOption" + i.ToString()
                };
                contentControl.Classes.Add("SelectButtonOuter");
                contentControl.Content = grid3;

                internalOptionsList.Children.Add(contentControl);

                packageOptionUIs.Add(contentControl, stackPanel, textBlock1, textBlock2);
            }

        }

        /// <summary>
        /// Continue of lib init.
        /// </summary>
        /// <param name="gameType"></param>
        private void Init(GameType gameType)
        {
            categories = new List<Category>();
            tempDir = Path.GetTempPath() + miTemp + CoreClass.DS;
            cachedPics = new List<string>();

            //IncludeFile = new();
            //IncludeFileOption = new();
            categoriesCollapsed = new();
            //Languages.LoadLanguage(GetConfig("Languages").Elements("language"), ref currentLanguage);

            if (!Directory.Exists(tempDir))
                Directory.CreateDirectory(tempDir);

            ClearTempDir(tempDir);

            MIBackup = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            Directory.CreateDirectory(ModInstallerDataCore.Helpers.BaseDir + MIBackupRoot + CoreClass.DS + MIBackup + CoreClass.DS);

            //RMSMFix();

            FCSettingsFileBase = CoreClass.settingsFiles[(int)gameType];
            FCSettingsFile = FCSettingsFileBase;
            
            FCSavesFile = savesBFiles[(int)gameType];

            coreClass = new(gameType);

            CreateBackup();
        }

        /// <summary>
        /// Detecting where MI was launched.
        /// </summary>
        private async Task DetectLaunchLocation()
        {
            await coreClass.DetectLaunchLocation(async () =>
            {
                await ShowDialog(Languages.GetString(54702), Languages.GetString(80349), Languages.GetString(52086));
            }, async () =>
            {
                await ShowDialog(Languages.GetString(54702), Languages.GetString(20145), Languages.GetString(52086));
            });
        }

        /// <summary>
        /// All time running timer for detecting game.
        /// </summary>
        private void GameRunsTimer_Tick()
        {
            Process[] pname = Process.GetProcessesByName(coreClass.FCExe.Replace(".exe", ""));
            gameIsRunning = pname.Length > 0;

            if (!Environment.HasShutdownStarted)
            {
                Dispatcher.UIThread.InvokeAsync(() =>
                {
                    button_pack.IsEnabled = !gameIsRunning;
                    button_restore.IsEnabled = !gameIsRunning;
                    button_run.IsEnabled = button_run2.IsEnabled = !gameIsRunning;
                });
            }
        }

        /// <summary>
        /// Loads all packages.
        /// </summary>
        /// <param name="disableUserSelectedPackages">If true, function will ignore user selected packages and use default.</param>
        public async Task LoadPackages(bool disableUserSelectedPackages = false)
        {
            if (disableUserSelectedPackages)
            {
                bool yes = await ShowDialog(Languages.GetString(90202), Languages.GetString(98221), Languages.GetString(39552), true, Languages.GetString(49607));
                if (!yes)
                    return;
            }

            if (disableUserSelectedPackages)
            {
                coreClass.IncludeFile.Clear();
                coreClass.IncludeFileOption.Clear();
                Logging.Write("Removed user selection of packages.");
            }

            Logging.Write("Loading packages...");

            noPkgsText.IsVisible = false;

            coreClass.Packages.Clear();

            TaskbarStatus(1);

            await ShowDialogLoading(Languages.GetString(75890), Languages.GetString(50970));
            coreClass.multithreadPkgErrorPackages = "";
            coreClass.multithreadPkgDifferentGame = "";
            coreClass.multithreadPkgParentDir = "";

            BackgroundWorker backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
            {
                coreClass.LoadPackagesC();
                BuildPackagesDependencies();
                LoadCategories();
                coreClass.IncludeFile.Clear();
                coreClass.IncludeFileOption.Clear();
                categoriesCollapsed.Clear();
            };
            backgroundWorker.RunWorkerCompleted += async delegate (object o, RunWorkerCompletedEventArgs ea)
            {
                UpdateList();
                ic.ItemsSource = listViewButton;

                await HideDialog();

                TaskbarStatus(0);

                ShowConflictingPackages(true);

                if (coreClass.multithreadPkgErrorPackages != "")
                {
                    string a = coreClass.multithreadPkgErrorPackages;
                    if (a.Length > 200) a = a.Substring(0, 200) + "...";
                    await ShowDialog(Languages.GetString(88506), Languages.GetString(81029, new LangRepl() { { "errorPackages", a } }), Languages.GetString(52086));
                }

                if (coreClass.multithreadPkgDifferentGame != "")
                {
                    string a = coreClass.multithreadPkgDifferentGame;
                    if (a.Length > 200) a = a.Substring(0, 200) + "...";
                    await ShowDialog(Languages.GetString(88506), Languages.GetString(68032, new LangRepl() { { "differentGame", a } }), Languages.GetString(52086));
                }

                if (coreClass.multithreadPkgParentDir != "")
                {
                    string a = coreClass.multithreadPkgParentDir;
                    if (a.Length > 200) a = a.Substring(0, 200) + "...";
                    await ShowDialog(Languages.GetString(88506), Languages.GetString(98345, new LangRepl() { { "parentDir", a } }), Languages.GetString(52086));
                }

                Logging.Write("Packages loaded.");

                if (coreClass.Packages.Count == 0)
                    noPkgsText.IsVisible = true;

                if (!OnlyScripts)
                    await WatchModifiedFilesDir();

                if (disableUserSelectedPackages)
                    await SaveSettings();

                if (argumentLoadPreset != "")
                {
                    await PresetImportExport(false, argumentLoadPreset);
                    argumentLoadPreset = "";
                }
            };
            backgroundWorker.RunWorkerAsync();
        }

        /// <summary>
        /// Loads settings.
        /// </summary>
        public void LoadSettings(bool keepScale, bool cmd = false)
        {
            Logging.Write("Loading settings...");
            coreClass.IncludeFile = new();
            coreClass.IncludeFileOption = new();
            categoriesCollapsed = new();

            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + FCSettingsFile + CoreClass.settingsFileExt))
            {
                try
                {
                    MIXDocument doc = MIXDocument.Load(ModInstallerDataCore.Helpers.BaseDir + FCSettingsFile + CoreClass.settingsFileExt);
                    MIXElement root = doc.Element("Settings");


                    //doc.Element("Settings").Element("ZipPairs").Parent.Add(new MIXElement("aa", "bb"));

                    //doc.Element("Settings").Element("ZipPairs").Elements("File").Where(e => e.Attribute("FileName").Value == "Bigger Fog of War Discovery.a3").Remove();


                    /*var a = doc.Element("Settings").Element("ZipPairs").Elements("File");
                    var b = a.Where(e => e.Attribute("FileName").Value == "Bigger Fog of War Discovery.a3");

                    foreach (var e in a)
                    {
                        var d = e.Attribute("FileName").Value;
                        if (d == "Bigger Fog of War Discovery.a3")
                        {

                        }
                    }*/


                    //doc.Element("Settings").Element("ZipPairs").Remove();
                    /*
                    doc.Element("Settings").Element("ZipPairs").Add(new MIXElement("aa", "bb"));

                    doc.Element("Settings").Element("ZipPairs").Element("aa").Remove();


                    root.Element("ZipPairs").Elements("File").Remove(); // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! test
                    */

                    string p1 = root.Element("PatchLocation")?.Value.ToLowerInvariant();
                    string p2 = root.Element("PatchLocationLinux")?.Value;

#if LINUXBUILD
                    coreClass.FatPath = p2 ?? "";
                    coreClass.FatPathSec = p1 ?? "";
#else
                    coreClass.FatPath = p1 ?? "";
                    coreClass.FatPathSec = p2 ?? "";
#endif

                    string dg = root.Element("Debug")?.Value.ToLowerInvariant();
                    debug = dg == "true";

                    if (currentLanguage == "" && currentLanguage != "detect")
                    {
                        string cl = root.Element("Language")?.Value.ToLowerInvariant();
                        currentLanguage = cl ?? "";
                    }

                    string pl1 = root.Element("ProfileLocation")?.Value.ToLowerInvariant();
                    string pl2 = root.Element("ProfileLocationLinux")?.Value;

#if LINUXBUILD
                    profilePath = pl2 ?? "";
                    profilePathSec = pl1 ?? "";
#else
                    profilePath = pl1 ?? "";
                    profilePathSec = pl2 ?? "";
#endif

                    string lsss = root.Element("LastSelectedSaveSlot")?.Value.ToLowerInvariant();
                    savesLastSlot = lsss ?? "";

                    //string pt = root.Element("PlatformType")?.Value.ToLowerInvariant();
                    //platformType = pt ?? "";

                    if (!keepScale)
                    {
                        var s1 = int.Parse(root.Element("Scale")?.Value.ToLowerInvariant() ?? "0");
                        var s2 = int.Parse(root.Element("ScaleLinux")?.Value.ToLowerInvariant() ?? "0");

#if LINUXBUILD
                        scale = s2;
                        scaleSec = s1;
#else
                        scale = s1;
                        scaleSec = s2;
#endif
                    }

                    string discord = root.Element("EnableDiscordPresence")?.Value.ToLowerInvariant();
                    enableDiscord = discord == null || discord == "true";

                    string credits = root.Element("PackCredits")?.Value.ToLowerInvariant();
                    packCredits = credits == null || credits == "true";

                    string bgV = root.Element("UseBgVideo")?.Value.ToLowerInvariant();
                    useBgVideo = bgV == null || bgV == "true";

                    /*if (
                        CurrentGame == GameType.FarCry3 || 
                        CurrentGame == GameType.FarCry5 || 
                        CurrentGame == GameType.FarCry6 ||
                        CurrentGame == GameType.FarCryNewDawn)*/
                    if (!cmd)
                    {
                        string bii = root.Element("BackgroundImage")?.Value;
                        backgroundImageID = bii != null ? int.Parse(bii) : 0;
                        RandomBackground();
                    }

                    string enableSnowEasterEggStr = root.Element("SnowEE")?.Value.ToLowerInvariant() ?? "1";
                    enableSnowEasterEgg = int.Parse(enableSnowEasterEggStr);

                    //string stStr = root.Element("SnowToastNotifications")?.Value.ToLowerInvariant();
                    //snowToastNotifications = stStr == null || stStr == "true";

                    IEnumerable<MIXElement> pairs = root.Element("ZipPairs").Elements();
                    foreach (MIXElement pair in pairs)
                    {
                        string filename = pair.Attribute("FileName").Value;
                        bool include = pair.Attribute("Include").Value.ToLowerInvariant() == "true";

                        if (!coreClass.IncludeFile.ContainsKey(filename))
                            coreClass.IncludeFile.Add(filename, include);

                        Dictionary<string, int> optSelVals = new();
                        IEnumerable<MIXElement> options = pair.Element("Options")?.Elements("Option");
                        if (options != null)
                        {
                            foreach (MIXElement opt in options)
                            {
                                /*string option = pair.Attribute("Option")?.Value.ToLowerInvariant();
                                if (option != null && !sharedFunctions.IncludeFileOption.ContainsKey(filename))
                                    sharedFunctions.IncludeFileOption.Add(filename, int.Parse(option));*/

                                string optID = opt.Attribute("ID").Value;
                                if (!optSelVals.ContainsKey(optID))
                                    optSelVals.Add(optID, int.Parse(opt.Value));
                            }
                        }

                        if (options != null && options.Any() && !coreClass.IncludeFileOption.ContainsKey(filename))
                            coreClass.IncludeFileOption.Add(filename, optSelVals);

                        Logging.Write("Package " + filename + " is " + (include ? "enabled." : "disabled."));
                    }

                    IEnumerable<MIXElement> categoriesNodes = root.Element("Categories")?.Elements();

                    if (categoriesNodes != null)
                        foreach (MIXElement categoryNode in categoriesNodes)
                        {
                            string name = categoryNode.Attribute("Name").Value;
                            bool collapsed = categoryNode.Attribute("Collapsed").Value.ToLowerInvariant() == "true";

                            if (!categoriesCollapsed.ContainsKey(name))
                                categoriesCollapsed.Add(name, collapsed);
                        }
                }
                catch (Exception ex)
                {
                    Logging.Write("Error in loading settings. Settings cannot be loaded." + CoreClass.devNote + ex.ToString());
                    //Logging.Write(Convert.ToBase64String(File.ReadAllBytes(SharedFunctions.BaseDir + settingsFile + settingsFileExt)));
                    //throw new Exception(ex.ToString()); // will be removed in future
                }
            }

            Logging.Write("Settings loaded.");

            if (!cmd)
            {
                Logging.Write("Loading languages...");
                Languages.LoadLanguage(GetConfig("Languages").Elements("language"), ref currentLanguage);
                Logging.Write("Languages loaded.");

                ScaleWindow();
                //VerifyPatchFiles();
            }
        }
        
        /// <summary>
        /// Update ItemsControl, remove all items and insert new items. Contains searching function.
        /// </summary>
        public void UpdateList()
        {
            Logging.Write("Updating list of packages...");

            listViewButton.Clear();

            foreach (Package p in coreClass.Packages)
                p.ListItemIndex = -1;

            if (showPackagesInCollision)
            {
                int itemIndex = 0;
                for (int i = 0; i < coreClass.Packages.Count; i++)
                {
                    if (coreClass.Packages[i].State == 2 && coreClass.Packages[i].Name != CoreClass.noName) // && !sharedFunctions.Packages[i].IsReplacePackage
                    {
                        listViewButton.Add(new ListButton
                        {
                            ButtonContent = coreClass.Packages[i].Name + (coreClass.Packages[i].ReplaceMissingFile ? " " + Languages.GetString(49901) : ""),
                            ButtonID = coreClass.Packages[i].ID.ToString(),
                            ButtonState = coreClass.Packages[i].State,
                            ButtonStyle = "ListButton"
                        });
                        coreClass.Packages[i].ListItemIndex = itemIndex;
                        itemIndex++;
                    }
                }
            }
            else
            {
                if (searchTerm.Length <= minCharsToSearch)
                {
                    int itemIndex = 0;
                    for (int i = 0; i < categories.Count; i++)
                    {
                        //List<Package> categoryPackages = sharedFunctions.Packages.Where(pkg => (pkg.Category == categories[i].ID || pkg.OwnCategory == categories[i].Name) && pkg.Name != "--noname--").ToList();
                        IEnumerable<Package> categoryPackages = coreClass.Packages.Where(pkg => (pkg.Category == categories[i].ID || pkg.OwnCategory == categories[i].Name) && pkg.Name != CoreClass.noName);

                        categoryPackages = categoryPackages.Where(p => p.IsScriptPackage == showOnlyScriptPackages);

                        if (categoryPackages != null && categoryPackages.Any())
                        {
                            listViewButton.Add(new ListButton
                            {
                                ButtonContent = categories[i].Name,
                                ButtonID = "category-" + categories[i].ListID,
                                ButtonState = 0,
                                ButtonStyle = "ListButtonHeader",
                                ButtonIsCollapsed = categories[i].IsCollapsed
                            });
                            itemIndex++;

                            if (!categories[i].IsCollapsed)
                            {
                                foreach (Package package in categoryPackages)
                                {
                                    string name = package.Name;
                                    if (debug)
                                    {
                                        if (package.DefaultInclude)
                                            name += " - DEFAULT";
                                        if (package.OnlyOne.Count() > 0)
                                            name += " - ONLYONE";
                                    }
                                    listViewButton.Add(new ListButton
                                    {
                                        ButtonContent = name,
                                        ButtonID = package.ID.ToString(),
                                        ButtonState = package.State,
                                        ButtonStyle = "ListButton"
                                    });
                                    package.ListItemIndex = itemIndex;
                                    itemIndex++;
                                }
                            }
                        }
                    }
                }
                else
                {
                    bool inDesc = false;
                    bool inFiles = false;

                    string term = searchTerm;
                    term = term.Replace("*", "");
                    term = term.Replace("/", "");
                    if (searchTerm[^1] == '*') inDesc = true;
                    if (searchTerm[^1] == '/') inFiles = true;

                    listViewButton.Clear();

                    int itemIndex = 0;
                    for (int i = 0; i < coreClass.Packages.Count; i++)
                    {
                        if (
                            (
                                (coreClass.Packages[i].Name.ToLowerInvariant().Contains(term.ToLowerInvariant()) && !inDesc && !inFiles) ||
                                ((coreClass.Packages[i].Name.ToLowerInvariant().Contains(term.ToLowerInvariant()) || coreClass.Packages[i].Description.ToLowerInvariant().Contains(term.ToLowerInvariant())) && inDesc && !inFiles)
                            ) && coreClass.Packages[i].Name != CoreClass.noName
                        )
                        {
                            if (showOnlyScriptPackages)
                            {
                                if (!coreClass.Packages[i].IsScriptPackage)
                                    continue;
                            }
                            else
                                if (coreClass.Packages[i].IsScriptPackage)
                                    continue;

                            listViewButton.Add(new ListButton
                            {
                                ButtonContent = coreClass.Packages[i].Name,
                                ButtonID = coreClass.Packages[i].ID.ToString(),
                                ButtonState = coreClass.Packages[i].State,
                                ButtonStyle = "ListButton"
                            });
                            coreClass.Packages[i].ListItemIndex = itemIndex;
                            itemIndex++;
                        }
                    }
                }
            }

            Logging.Write("Updating list of packages completed.");
        }

        /// <summary>
        /// Function for switching visibility of conflicting packages.
        /// </summary>
        /// <param name="show">True for show, false for hide.</param>
        public void ShowConflictingPackages(bool btn)
        {
            if (!showOnlyScriptPackages)
            {
                if (btn)
                {
                    if (!showPackagesInCollision)
                    {
                        if (coreClass.EnablePack)
                        {
                            button_conflicting.IsVisible = false;
                            button_pack.IsVisible = true;

                            Logging.Write("Button for packages conflict is hidden.");
                        }
                        else
                        {
                            button_conflicting.IsVisible = true;
                            button_pack.IsVisible = false;

                            Logging.Write("Button for packages conflict is visible.");
                        }
                    }
                }
                else
                {
                    if (!showPackagesInCollision)
                    {
                        showPackagesInCollision = true;
                        UpdateList();

                        Logging.Write("Packages in conflict are shown.");
                    }
                    else
                    {
                        showPackagesInCollision = false;
                        UpdateList();

                        if (coreClass.EnablePack)
                        {
                            button_conflicting.IsVisible = false;
                            button_pack.IsVisible = true;
                        }

                        Logging.Write("Packages in conflict are hidden.");
                    }
                }
            }
        }

        /// <summary>
        /// Action for click on item in list view.
        /// </summary>
        /// <param name="packageIndex">Index of a package in packages array.</param>
        public async Task ListItemSelect(int packageIndex)
        {
            Package pkg = coreClass.Packages[packageIndex];

            if (pkg.Plus18 && !pkg.Include)
            {
                bool yes = await ShowDialog(Languages.GetString(48021), Languages.GetString(77901), Languages.GetString(66489), true, Languages.GetString(49607));
                if (!yes)
                    return;
            }

            if (pkg.IsScriptPackage)
            {
                await ScriptsInstall(pkg);
                await SaveSettings();
                return;
            }

            pkg.Include = !pkg.Include;

            coreClass.VerifySelectedPackages();
            await SaveSettings();
            //mainClass.UpdateList();
            /*
            if (showPackagesInCollision)
            {
                int pkgCollision = packages.Where(p => p.State == 2).Count();

                if (pkgCollision == 0)
                {
                    showPackagesInCollision = false;
                    UpdateList();
                }
            }*/

            foreach (Package p in coreClass.Packages)
            {
                if (p.ListItemIndex != -1)
                    ((ListButton)ic.Items[p.ListItemIndex]).ButtonState = p.State;
            }

            ShowConflictingPackages(true);
        }

        /// <summary>
        /// Action for click on item in list view.
        /// </summary>
        /// <param name="index">Index of a category in categories array.</param>
        public async Task ListItemCategory(int index)
        {
            categories[index].IsCollapsed = !categories[index].IsCollapsed;
            await SaveSettings();
            UpdateList();
        }

        /// <summary>
        /// Saves selected packages, selected path, ...
        /// </summary>
        public async Task SaveSettings()
        {
            MIXDocument xDocument = new(new MIXDeclaration("1.0", "utf-8", "yes"));
            MIXElement root = new("Settings");

#if LINUXBUILD
            root.Add(new MIXElement("PatchLocation", coreClass.FatPathSec));
            root.Add(new MIXElement("PatchLocationLinux", coreClass.FatPath));
#else
            root.Add(new MIXElement("PatchLocation", coreClass.FatPath));
            root.Add(new MIXElement("PatchLocationLinux", coreClass.FatPathSec));
#endif

            root.Add(new MIXElement("Debug", debug ? "true" : "false"));
            root.Add(new MIXElement("Language", currentLanguage));

#if LINUXBUILD
            root.Add(new MIXElement("Scale", scaleSec.ToString()));
            root.Add(new MIXElement("ScaleLinux", scale.ToString()));
            root.Add(new MIXElement("ProfileLocation", profilePathSec));
            root.Add(new MIXElement("ProfileLocationLinux", profilePath));
#else
            root.Add(new MIXElement("Scale", scale.ToString()));
            root.Add(new MIXElement("ScaleLinux", scaleSec.ToString()));
            root.Add(new MIXElement("ProfileLocation", profilePath));
            root.Add(new MIXElement("ProfileLocationLinux", profilePathSec));
#endif

            root.Add(new MIXElement("LastSelectedSaveSlot", savesLastSlot));
            //root.Add(new MIXElement("PlatformType", platformType));
            root.Add(new MIXElement("EnableDiscordPresence", enableDiscord ? "true" : "false"));
            root.Add(new MIXElement("PackCredits", packCredits ? "true" : "false"));
            root.Add(new MIXElement("UseBgVideo", useBgVideo ? "true" : "false"));
            root.Add(new MIXElement("SnowEE", enableSnowEasterEgg.ToString()));
            //root.Add(new MIXElement("SnowToastNotifications", snowToastNotifications ? "true" : "false"));

            /*if (
                CurrentGame == GameType.FarCry3 || 
                CurrentGame == GameType.FarCry4 ||
                CurrentGame == GameType.FarCry5 || 
                CurrentGame == GameType.FarCry6 ||
                CurrentGame == GameType.FarCryNewDawn)*/
            root.Add(new MIXElement("BackgroundImage", backgroundImageID.ToString()));

            MIXElement pairs = new("ZipPairs");
            foreach (Package package in coreClass.Packages)
            {
                if (package.Name == CoreClass.noName) continue;

                MIXElement fileEl = new("File");
                fileEl.Add(new MIXAttribute("FileName", package.Internal_LoadData.FileName));
                fileEl.Add(new MIXAttribute("Include", package.Include ? "true" : "false"));

                if (package.Options != null)
                {
                    MIXElement optionsEl = new("Options");
                    foreach (PackageOption po in package.Options)
                    {
                        optionsEl.Add(new MIXElement("Option", po.OptionSelected.ToString(), new MIXAttribute("ID", po.OptionID)));
                    }
                    fileEl.Add(optionsEl);
                }

                pairs.Add(fileEl);
            }
            root.Add(pairs);

            MIXElement categs = new("Categories");
            foreach (Category category in categories)
            {
                MIXElement categEl = new("Category");
                categEl.Add(new MIXAttribute("Name", category.ID)); //CRC32.Hash(category.Name).ToString("X8");
                categEl.Add(new MIXAttribute("Collapsed", category.IsCollapsed ? "true" : "false"));
                categs.Add(categEl);
            }
            root.Add(categs);

            xDocument.AddRoot(root);

            try
            {
                if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + FCSettingsFile + CoreClass.settingsFileExt))
                    File.Delete(ModInstallerDataCore.Helpers.BaseDir + FCSettingsFile + CoreClass.settingsFileExt);

                xDocument.Save(ModInstallerDataCore.Helpers.BaseDir + FCSettingsFile + CoreClass.settingsFileExt);
            }
            catch (UnauthorizedAccessException ex)
            {
                Logging.Write("Error when saving settings!" + CoreClass.devNote + ex.ToString());
                await ShowDialog(Languages.GetString(98001), Languages.GetString(65032), Languages.GetString(52086));
            }
            catch (Exception ex)
            {
                Logging.Write("Error when saving settings!" + CoreClass.devNote + ex.ToString());
                await ShowDialog(Languages.GetString(98001), Languages.GetString(65032), Languages.GetString(52086));
            }

            Logging.Write("Settings saved.");
        }

        /// <summary>
        /// Verify patch files by checking hash. In DAT file, hash is calculated only from last 100MB.
        /// </summary>
        public async Task VerifyPatchFiles(Func<Task> afterDone, List<string> datsToCheck = null)
        {
            int possibleError = 0;

            await ShowDialogLoading(Languages.GetString(90327), Languages.GetString(29703));

            BackgroundWorker backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
            {
                possibleError = coreClass.VerifyPatchFiles(datsToCheck);
            };
            backgroundWorker.RunWorkerCompleted += async delegate (object o, RunWorkerCompletedEventArgs ea)
            {
                await HideDialog();

                if (possibleError > 0 && possibleError != 11 && possibleError != 12)
                    await InstalledPackagesOps(1);

                if (possibleError == 1)
                    await ShowDialog(Languages.GetString(16161), Languages.GetString(56160, new LangRepl() { { "version", coreClass.FCMinVersion } }), Languages.GetString(52086));

                if (possibleError == 2 || possibleError == 11)
                    await ShowDialog(Languages.GetString(38972), Languages.GetString(17749, new LangRepl() { { "type", coreClass.FCVer }, { "exefile", coreClass.FCExe } }), Languages.GetString(52086));

                if (possibleError == 3)
                    await ShowDialog(Languages.GetString(68246), Languages.GetString(14104), Languages.GetString(52086));

                if (possibleError == 4)
                {
                    await ShowDialog(Languages.GetString(68246), Languages.GetString(47002), Languages.GetString(52086));
                    Environment.Exit(0); // very serious problem which cannot allow continue
                }

                if (possibleError == 5)
                {
                    await ShowDialog(Languages.GetString(68246), Languages.GetString(48692), Languages.GetString(52086));
                    Environment.Exit(0);
                }

                if (possibleError == 6)
                    await ShowDialog(Languages.GetString(68246), Languages.GetString(27968, new LangRepl() { { "patch", coreClass.FCMainModifyFile }, { "patchbak", CoreClass.fatBakExt } }), Languages.GetString(52086));

                if (possibleError == 8)
                    await ShowDialog(Languages.GetString(68246), Languages.GetString(83310, new LangRepl() { { "patch", coreClass.FCMainModifyFile }, { "patchbak", CoreClass.fatBakExt } }), Languages.GetString(52086));

                if (possibleError == 9)
                    await ShowDialog(Languages.GetString(68246), Languages.GetString(87035), Languages.GetString(52086));

                if (possibleError == 10)
                    await ShowDialog(Languages.GetString(68246), Languages.GetString(40239), Languages.GetString(52086));

                /*if (possibleError == 12)
                    ShowDialog(Languages.GetString(68246), Languages.GetString(!56416), Languages.GetString(52086));*/

                if (possibleError == 12)
                    await ShowDialog(Languages.GetString(54002), Languages.GetString(44930), Languages.GetString(52086));

                if (possibleError == 13)
                    await ShowDialog(Languages.GetString(68246), Languages.GetString(40239), Languages.GetString(52086));

                if (possibleError == 100)
                {
                    await ShowDialog("CRACKED GAME", "You are using cracked game, this is not supported. Buy the game." + Environment.NewLine + "If you're using purchased version and see this message, verify game files to get Mod Installer working.", Languages.GetString(52086));
                }

                await afterDone();
            };
            backgroundWorker.RunWorkerAsync();
        }

        /// <summary>
        /// Main function of packing.
        /// </summary>
        public async Task Pack()
        {
            var dats = coreClass.GetDATEditList();
            await VerifyPatchFiles(async () =>
            {
                if (coreClass.enablePackHash)
                {
                    int returnedVal = -1;

                    watchModifiedFiles = false;
                    CoreClass.cancelPacking = false;

                    TaskbarStatus(1);

                    await ShowDialogLoading(Languages.GetString(66573), Languages.GetString(15514), Languages.GetString(78002), Languages.GetString(85402), Languages.GetString(98035));

                    BackgroundWorker backgroundWorker = new BackgroundWorker();
                    backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
                    {
                        returnedVal = coreClass.Pack(packCredits);
                    };
                    backgroundWorker.RunWorkerCompleted += async delegate (object o, RunWorkerCompletedEventArgs ea)
                    {
                        await HideDialog();

                        TaskbarStatus(0);

                        /*if (returnedVal == 100)
                            ToastNotif.InstallCompleted(true);
                        else
                            ToastNotif.InstallCompleted(false);*/

                        /*if (returnedVal == 1)
                        {
                            if (ShowDialog(Languages.GetString(52236), Languages.GetString(44518), Languages.GetString(39552), true, Languages.GetString(49607)))
                                ShowConflictingPackages(true);
                        }
                        if (returnedVal == 2) // patch files are missing
                        {
                            ShowDialog(Languages.GetString(68246), Languages.GetString(14104), Languages.GetString(52086));
                        }
                        if (returnedVal == 3) // enable pack hash
                        {
                            ShowDialog(Languages.GetString(52236), Languages.GetString(14104), Languages.GetString(52086));
                        }
                        if (returnedVal == 4) // permissions
                        {
                        }*/
                        if (returnedVal == 5) // duplicated IDs
                        {
                            List<string> dplPkgs = coreClass.replacerEngine.ConfigIDCheckerDuplicated.Distinct().ToList();
                            dplPkgs.RemoveAll(item => item == null);
                            string dupls_in_pkgs = string.Join(", ", dplPkgs.ToArray());

                            TaskbarStatus(3);
                            await ShowDialog(Languages.GetString(80355), Languages.GetString(14620, new LangRepl() { { "packages", dupls_in_pkgs } }), Languages.GetString(52086));
                            TaskbarStatus(0);

                            coreClass.replacerEngine.ConfigIDCheckerDuplicated.Clear();
                        }
                        if (returnedVal == 6) // an error
                        {
                            TaskbarStatus(2);
                            await ShowDialog(Languages.GetString(88506), Languages.GetString(35046), Languages.GetString(52086));
                            TaskbarStatus(0);
                        }
                        if (returnedVal == 100) // success
                        {
                            await ShowDialog(Languages.GetString(45953), Languages.GetString(48528), Languages.GetString(52086));
                        }
                        if (returnedVal == 0) // cancelled
                        {
                            await ShowDialog(Languages.GetString(98047), Languages.GetString(65871), Languages.GetString(52086));
                        }
                        if (returnedVal == 7) // replace error
                        {
                            TaskbarStatus(3);
                            await ShowDialog(Languages.GetString(88506), Languages.GetString(98722, new LangRepl() { { "package", coreClass.replacerEngine.ErrorInReplacer[0] }, { "file", coreClass.replacerEngine.ErrorInReplacer[1] } }), Languages.GetString(52086));
                            TaskbarStatus(0);

                            coreClass.replacerEngine.ErrorInReplacer = null;
                        }

                        watchModifiedFiles = true;
                    };
                    backgroundWorker.RunWorkerAsync();
                }
            }, dats);
        }

        /// <summary>
        /// Search a package.
        /// </summary>
        /// <param name="term">Search term typed by an user.</param>
        public async Task SearchPackages(TextBox term)
        {
            if (term.Text.Length > minCharsToSearch)
            {
                searchTerm = term.Text;
                UpdateList();

                await EasterEggLost(term);
            }
            else if ((term.Text.Length == minCharsToSearch && term.Text.Length < searchTerm.Length) || term.Text.Length == 0)
            {
                searchTerm = term.Text;
                UpdateList();
            }
        }

        Guid pkgDescGuid;

        /// <summary>
        /// Parses description of a package which can contain some BBcode tags.
        /// </summary>
        /// <param name="package">Source instance of Package.</param>
        public void BuildPackageDescription(object sender, Package package = null, bool onlyDesc = false)
        {
            if (sender != null)
            {
                Button btn = sender as Button;
                bool isNumeric = int.TryParse(btn.Tag as string, out int tag);
                if (!isNumeric) return;

                package = coreClass.Packages[tag];
            }

            /*BitmapImage hdr1 = null;
            BitmapImage hdr2 = null;*/

            bool st = false;

            BackgroundWorker backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
            {
                if (installedPackagesOpened)
                    return;
                    
                var g = Guid.NewGuid();
                pkgDescGuid = g;

                Thread.Sleep(500);

                if (pkgDescGuid != g)
                {
                    st = true;
                    return;
                }

                string debugg = "";
                /*if (debug)
                {
                    debugg += "[size=3][color=::main:color::]======Basic settings======[/color][/size]\n";
                    debugg += (package.DefaultInclude ? "[color=red]" : "") + "Default: " + package.DefaultInclude.ToString() + (package.DefaultInclude ? "[/color]" : "") + "\n";
                    debugg += (package.OnlyOne.Count > 0 ? "[color=red]" : "") + "OnlyOne: " + string.Join(",", package.OnlyOne.ToArray()) + (package.OnlyOne.Count > 0 ? "[/color]" : "") + "\n";
                    debugg += (package.IsReplacePackage ? "[color=red]" : "") + "IsReplace: " + package.IsReplacePackage.ToString() + (package.IsReplacePackage ? "[/color]" : "") + "\n";
                    debugg += "File: " + package.Internal_LoadData.FileName + "\n\n";

                    if (package.OnlyOne.Count > 0)
                    {
                        debugg += "[size=3][color=::main:color::]======Packages with the same OnlyOne======[/color][/size]\n";
                        foreach (Package p in Packages)
                        {
                            if (package.OnlyOne.Count(oo => p.OnlyOne.Contains(oo)) > 0)
                                debugg += p.Name + "\n";
                        }
                        debugg += "\n";
                    }

                    if (package.Files != null)
                    {
                        debugg += "[size=3][color=::main:color::]======Files in the package======[/color][/size]\n";
                        foreach (PackageFile pf in package.Files)
                        {
                            debugg += (pf.FromDatFile != "" ? "[color=lightgreen]" : "") + "FromDatFile: " + pf.FromDatFile + (pf.FromDatFile != "" ? "[/color]" : "") + "\n";
                            debugg += "Source: " + pf.Source + "\n";
                            debugg += "Target: " + pf.Target + "\n\n";
                        }
                    }

                    if (package.RequiredFile != null)
                    {
                        debugg += "[size=3][color=::main:color::]======Required files in the package======[/color][/size]\n";
                        foreach (string pf in package.RequiredFile)
                        {
                            debugg += pf + "\n";
                        }
                        debugg += "\n";
                    }

                    debugg += "[size=3][color=::main:color::]======Package description======[/color][/size]\n";
                }*/

                bool hdr1 = package.Header1 != null && package.Header1 != "";
                bool hdr2 = package.Header2 != null && package.Header2 != "";
                bool hdr3 = package.Header3 != null && package.Header3 != "";

                string headerPics = "";

                if (hdr1 || hdr2 || hdr3)
                {
                    headerPics += "<table width=100%><tr>";

                    if (hdr1)
                        headerPics += "<td style=\"text-align:center;" + (coreClass.CurrentGame == GameType.FarCry5 ? "font-family:'FCZ Title';" : "font-weight:bold;") + "font-size:18px;color:#" + (coreClass.CurrentGame == GameType.FarCry4 ? "f0cf28" : "fff") + "\">" + package.Header1 + "</td>";

                    if (hdr2)
                        headerPics += "<td style=\"text-align:center;" + (coreClass.CurrentGame == GameType.FarCry5 ? "font-family:'FCZ Title';" : "font-weight:bold;") + "font-size:18px;color:#" + (coreClass.CurrentGame == GameType.FarCry4 ? "f0cf28" : "fff") + "\">" + package.Header2 + "</td>";

                    if (hdr3)
                        headerPics += "<td style=\"text-align:center;" + (coreClass.CurrentGame == GameType.FarCry5 ? "font-family:'FCZ Title';" : "font-weight:bold;") + "font-size:18px;color:#" + (coreClass.CurrentGame == GameType.FarCry4 ? "f0cf28" : "fff") + "\">" + package.Header3 + "</td>";

                    headerPics += "</tr></table>";
                }

                bool pic1 = package.HeaderPicture1 != null && package.HeaderPicture1 != "";
                bool pic2 = package.HeaderPicture2 != null && package.HeaderPicture2 != "";
                bool pic3 = package.HeaderPicture3 != null && package.HeaderPicture3 != "";

                if (pic1 || pic2 || pic3)
                {
                    /*headerPics +=
                        "<table width=100% style=\"margin-bottom:10px\">" +
                        "<tr>" +
                        "<td>" +
                        (pic1 ? "<a href=\"[imgpath]" + package.HeaderPicture1 + "[/imgpath]\" isHeader=\"1\"><img src=\"[imgpath]" + package.HeaderPicture1 + "[/imgpath]\" style=\"width:305px;height:172px;\" /></a>" : "<img src=\"[hdrimgpath]\" style=\"width:305px;height:172px;\" />") +
                        "</td>" +
                        "<td>" +
                        (pic2 ? "<a href=\"[imgpath]" + package.HeaderPicture2 + "[/imgpath]\" isHeader=\"1\"><img src=\"[imgpath]" + package.HeaderPicture2 + "[/imgpath]\" style=\"width:305px;height:172px;\" /></a>" : "<img src=\"[hdrimgpath]\" style=\"width:305px;height:172px;\" />") +
                        "</td>" +
                        "<td>" +
                        (pic2 ? "<a href=\"[imgpath]" + package.HeaderPicture2 + "[/imgpath]\" isHeader=\"1\"><img src=\"[imgpath]" + package.HeaderPicture2 + "[/imgpath]\" style=\"width:305px;height:172px;\" /></a>" : "<img src=\"[hdrimgpath]\" style=\"width:305px;height:172px;\" />") +
                        "</td>" +
                        "</tr>" +
                        "</table>";*/

                    headerPics += "<table width=100% style=\"margin-bottom:10px;text-align:center\"><tr>";

                    if (pic1)
                        headerPics += "<td><a href=\"[imgpath]" + package.HeaderPicture1 + "[/imgpath]\" isHeader=\"1\"><img src=\"[imgpath]" + package.HeaderPicture1 + "[/imgpath]\" style=\"width:305px;height:172px;\" /></a></td>";

                    if (pic2)
                        headerPics += "<td><a href=\"[imgpath]" + package.HeaderPicture2 + "[/imgpath]\" isHeader=\"1\"><img src=\"[imgpath]" + package.HeaderPicture2 + "[/imgpath]\" style=\"width:305px;height:172px;\" /></a></td>";

                    if (pic3)
                        headerPics += "<td><a href=\"[imgpath]" + package.HeaderPicture3 + "[/imgpath]\" isHeader=\"1\"><img src=\"[imgpath]" + package.HeaderPicture3 + "[/imgpath]\" style=\"width:305px;height:172px;\" /></a></td>";

                    headerPics += "</tr></table>";

                    /*
                        "<div style=\"width:645px;height:180px;margin-bottom:10px\">" +
                        "<div style=\"display:inline-block;\">" +
                        (pic1 ? "<a href=\"[imgpath]" + package.HeaderPicture1 + "[/imgpath]\" isHeader=\"1\"><img src=\"[imgpath]" + package.HeaderPicture1 + "[/imgpath]\" style=\"width:320px;height:180px;\" /></a>" : "<img src=\"[hdrimgpath]\" style=\"width:320px;height:180px;\" />") +
                        "</div>" +
                        "<div style=\"display:inline-block;\">" +
                        (pic2 ? "<a href=\"[imgpath]" + package.HeaderPicture2 + "[/imgpath]\" isHeader=\"1\"><img src=\"[imgpath]" + package.HeaderPicture2 + "[/imgpath]\" style=\"width:318px;height:178px;\" /></a>" : "<img src=\"[hdrimgpath]\" style=\"width:320px;height:180px;\" />") +
                        "</div>" +
                        "</div>";*/
                }

                string pckName = "[mainheader]" + package.Name + "[/mainheader]";

                string deps = "";
                if (package.Dependencies != null)
                {
                    string deps_str = "", deps_names = "";
                    foreach (PackageDependency pkgDep in package.Dependencies)
                    {
                        if (!pkgDep.IsAllowedByOption(package))
                            continue;

                        deps_str += "\n[*][color=::main:color::]" + pkgDep.Name + "[/color]";

                        if (pkgDep.Packages != null)
                            deps_names += string.Join("*", pkgDep.Packages.ToArray()) + ",";
                    }
                    deps = "[box][boxheader]" + Languages.GetString(74320) + "[/boxheader][boxdesc]" + Languages.GetString(21007) + "\n";

                    if (deps_names != "")
                        deps += "[url=select_deps;" + deps_names + "]" + Languages.GetString(65120) + "[/url]";

                    deps += "[list]" + deps_str + "[/list][/boxdesc][/box]";
                }

                ParseDescription(pckName + deps + debugg + package.Description, package.Internal_LoadData, headerPics);
                /*
                if (package.HeaderPicture1 != null && package.HeaderPicture1 != "")
                    hdr1 = LoadImage(package.HeaderPicture1, baseDir + dirModifiedFiles + "\\" + package.Filename);
                else
                    hdr1 = null;

                if (package.HeaderPicture2 != null && package.HeaderPicture2 != "")
                    hdr2 = LoadImage(package.HeaderPicture2, baseDir + dirModifiedFiles + "\\" + package.Filename);
                else
                    hdr2 = null;*/
            };
            backgroundWorker.RunWorkerCompleted += async delegate (object o, RunWorkerCompletedEventArgs ea)
            {
                if (st)
                    return;

                /*headerPicture1.Source = hdr1;
                headerPicture2.Source = hdr2;

                if ((package.HeaderPicture1 != null && package.HeaderPicture1 != "") || (package.HeaderPicture2 != null && package.HeaderPicture2 != ""))
                {
                    if (package.OptionExist)
                        ChangeUI(3);
                    else
                        ChangeUI(1);
                }
                else
                {
                    if (package.OptionExist)
                        ChangeUI(2);
                    else
                        ChangeUI(0);
                }*/

                if (ea.Error == null)
                {
                    if (!onlyDesc)
                    {
                        ChangeUI(0);

                        if (package.Options != null)
                        {
                            optionSelectedPackage = package.ID;

                            for (int i = 0; i < packageOptionUIs.PackageOptions.Count; i++)
                            {
                                if (i < package.Options.Count)
                                {
                                    packageOptionUIs.PackageOptionNames[i].Text = package.Options[i].OptionName;
                                    await OptionChangeSelected(0, i);
                                }
                            }

                            ChangeUI(1);
                        }
                    }
                }
                else
                {
                    await ShowDialog(Languages.GetString(88506), Languages.GetString(38789), Languages.GetString(52086));
                    Logging.Write("And error occured when reading package description!" + CoreClass.devNote + package.Internal_LoadData.FileName);
                    Logging.Write(ea.Error.ToString());
                }
            };
            backgroundWorker.RunWorkerAsync();

            //InlineExpression.SetInlineExpression(packageDescription, desc);
            /*
            string[] descLines = description.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            foreach (string line in descLines)
            {
                string lineNew = line.Replace("[b]", "[b]b");
                var parts = line.Split(new[] { "[b]", "[/b]" }, StringSplitOptions.None);



            }*/


            // bold \[b.*?\](.*?)\[\/b\]
            // color \[color=(.*?)\]



            /*
            Image imgMessage = new Image();
            //imgMessage.Visibility = Visibility.Collapsed;
            BitmapImage bi = new BitmapImage();

            bi.BeginInit();
            bi.UriSource = new Uri(@"D:\Documents\fc4_fc5_tools\FC5ModInstaller\FC5ModInstaller\bin\Debug\a.jpg", UriKind.RelativeOrAbsolute);
            bi.EndInit();

            imgMessage.Source = bi;


            InlineUIContainer iuc = new InlineUIContainer(imgMessage);
            packageDescription.Inlines.Add(iuc);
            Run run = new Run();
            run.Text = "aaaa";
            packageDescription.Inlines.Add(run);
            */



            //Match match = Regex.Match(description, @"\[b.*?\](.*?)\[\/b\]", RegexOptions.IgnoreCase);


            /*

            This [b]is[/b] a [b]bold[/b] text. This [i]is[/i] a [i]bold[/i] text.



            */
        }

        /// <summary>
        /// Run the game.
        /// </summary>
        public async Task RunTheGame()
        {
#if !LINUXBUILD
            try
            {
                string runPath = coreClass.FatPath.Replace("\\" + coreClass.FCDataPath + coreClass.FCMainModifyFile + ".fat", "\\bin");
                string exePath = runPath + "\\" + coreClass.FCExe;

                if (!File.Exists(exePath))
                {
                    await ShowDialog(Languages.GetString(85751), Languages.GetString(17749, new LangRepl() { { "type", coreClass.FCVer }, { "exefile", coreClass.FCExe } }), Languages.GetString(52086));
                    return;
                }

                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                proc.StartInfo.FileName = exePath;
                proc.StartInfo.WorkingDirectory = runPath;

                if (coreClass.CurrentGame == GameType.FarCry4)
                    proc.StartInfo.Arguments = "-skipintro";

                proc.Start();


                watchModifiedFiles = false;
                CoreClass.cancelPacking = false;

                TaskbarStatus(1);

                await ShowDialogLoading(Languages.GetString(86302), Languages.GetString(37593));

                BackgroundWorker backgroundWorker = new BackgroundWorker();
                backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
                {
                    Thread.Sleep(1000);

                    int w = 0;
                    bool a = false;
                    while (!a)
                    {
                        Process[] pname = Process.GetProcessesByName(coreClass.FCExe.Replace(".exe", ""));
                        a = pname.Length > 0;
                        w++;
                        if (w > 60) a = true;
                        Thread.Sleep(1000);
                    }
                };
                backgroundWorker.RunWorkerCompleted += async delegate (object o, RunWorkerCompletedEventArgs ea)
                {
                    await HideDialog();

                    TaskbarStatus(0);

                    watchModifiedFiles = true;
                };
                backgroundWorker.RunWorkerAsync();
            }
            catch (Exception)
            {
                Logging.Write("Can't launch the game. Low permissions!");

                await ShowDialog(Languages.GetString(54002), Languages.GetString(44930), Languages.GetString(52086));
            }
#endif
        }

        /// <summary>
        /// Loads categories for packages.
        /// </summary>
        public void LoadCategories()
        {
            Logging.Write("Loading categories...");
            categories.Clear();

            int id = 0;
            bool tmp = false;

            IEnumerable<Package> categoryPackages = coreClass.Packages.Where(pkg => pkg.OwnCategory != null);
            if (categoryPackages.Count() > 0)
            {
                foreach (Package package in categoryPackages)
                {
                    IEnumerable<Category> existCateg = categories.Where(ctg => ctg.Name == package.OwnCategory);

                    if (existCateg.Count() == 0)
                    {
                        Category cc = new Category
                        {
                            ID = (categories.Count() + 100000).ToString(),
                            ListID = id,
                            Name = package.OwnCategory
                        };
                        categoriesCollapsed.TryGetValue(cc.ID, out tmp); //CRC32.Hash(cc.Name).ToString("X8")
                        cc.IsCollapsed = tmp;
                        categories.Add(cc);
                        id++;
                        Logging.Write("Added own category: " + package.OwnCategory);
                    }
                }
            }

            /*string ctgp = "";
            if (sharedFunctions.CurrentGame == GameType.FarCry3) ctgp = "3";
            if (sharedFunctions.CurrentGame == GameType.FarCry4) ctgp = "4";
            if (sharedFunctions.CurrentGame == GameType.FarCry5) ctgp = "5";
            if (sharedFunctions.CurrentGame == GameType.FarCryNewDawn) ctgp = "ND";
            if (sharedFunctions.CurrentGame == GameType.FarCry6) ctgp = "6";*/

            MIXElement categConfig = GetConfig("Categories");
            if (categConfig != null)
            {
                IEnumerable<MIXElement> pairs = categConfig./*Element("FC" + ctgp)?.*/Elements("category");

                if (pairs != null)
                    foreach (MIXElement pair in pairs)
                    {
                        string categName = pair.Value == null || pair.Value == "" ? Languages.GetString(int.Parse(pair.Attribute("stringID").Value)) : pair.Value;

                        Category customCateg = categories.Where(i => i.Name == categName).FirstOrDefault();
                        if (customCateg != null)
                        {
                            customCateg.ID = pair.Attribute("id").Value;

                            Logging.Write("Category " + categName + " was joined with OwnCategory.");
                        }
                        else
                        {
                            Category category = new Category();
                            category.ID = pair.Attribute("id").Value;
                            category.ListID = id;
                            category.Name = categName;
                            categoriesCollapsed.TryGetValue(category.ID, out tmp); //CRC32.Hash(category.Name).ToString("X8")
                            category.IsCollapsed = tmp;

                            if (category.ID == "99")
                                category.IsCollapsed = true;

                            categories.Add(category);
                            id++;
                        }
                    }
            }

            Category c = new Category
            {
                ID = "0",
                ListID = id,
                Name = Languages.GetString(97361)
            };
            categoriesCollapsed.TryGetValue(c.ID, out tmp); //CRC32.Hash(c.Name).ToString("X8")
            c.IsCollapsed = tmp;
            categories.Add(c);

            Logging.Write("Loading categories completed.");
        }

        /// <summary>
        /// Display a help text on description area.
        /// </summary>
        /// <param name="ui_control_name">Name for select a description.</param>
        public void UIHelpDescriptions(string ui_control_name)
        {
            if (installedPackagesOpened)
            {
                ChangeUI(0);
                return;
            }

            string desc = "";

            if (ui_control_name == "search_field")
                desc = Languages.GetString(24398);
            else if (ui_control_name == "button_editor")
                desc = Languages.GetString(41543);
            else if (ui_control_name == "button_run")
                desc = Languages.GetString(99054);
            else if (ui_control_name == "button_clear")
                desc = Languages.GetString(36443);
            else if (ui_control_name == "button_restore")
                desc = Languages.GetString(43770);
            else if (ui_control_name == "button_pack")
                desc = Languages.GetString(83610);
            else if (ui_control_name == "fat_path")
                desc = Languages.GetString(17749, new LangRepl() { { "type", coreClass.FCVer }, { "exefile", coreClass.FCExe } });
            else if (ui_control_name == "profile_path")
                if (coreClass.CurrentGame == GameType.FarCry2)
                {
                    desc = Languages.GetString(82347, new LangRepl() { { "currpath", profilePath } });
                }
                else
                {
                    desc = Languages.GetString(49620, new LangRepl() { { "currpath", profilePath } });
                }
            else if (ui_control_name == "button_sadd")
                desc = Languages.GetString(45780);
            else if (ui_control_name == "button_saves")
                desc = Languages.GetString(40687);
            else if (ui_control_name == "button_patch")
                desc = Languages.GetString(84320, new LangRepl() { { "currpath", coreClass.FatPath.Replace(CoreClass.DS + coreClass.FCDataPath + coreClass.FCMainModifyFile + ".fat", CoreClass.DS + "bin" + CoreClass.DS + coreClass.FCExe) } });
            else if (ui_control_name == "button_conflicting")
                desc = Languages.GetString(44518);
            else if (ui_control_name == "button_preset")
                desc = Languages.GetString(98034);
            else if (ui_control_name == "button_expand")
                desc = Languages.GetString(40358);
            else if (ui_control_name == "button_wiki")
                desc = Languages.GetString(84892);
            else if (ui_control_name == "button_installed")
                desc = Languages.GetString(64035);
            else if (ui_control_name == "button_scripts")
                desc = Languages.GetString(87560);
            else if (ui_control_name == "button_sdel")
                desc = Languages.GetString(26511);
            else if (ui_control_name == "button_sren")
                desc = Languages.GetString(45034);

            desc = desc.Replace("\n", Environment.NewLine);

            if (desc != "")
                ParseDescription(desc, null);
            else
                packageDescription.Text = null;

            if (ui_control_name == "button_updates")
                ParseDescription(Languages.GetString(47032) + updaterChangelog, null);

            ChangeUI(0);
        }

        /// <summary>
        /// Delete current patch files and restore backuped patch files.
        /// </summary>
        public async Task RestorePatchFiles()
        {
            //if (!WritePermission())
            //    return;

            await VerifyPatchFiles(async () =>
            {
                if (coreClass.enablePackHash)
                {
                    Logging.Write("Restoring patch files...");

                    IEnumerable<string> files = Directory.EnumerateFiles(coreClass.FatPath.Replace(coreClass.FCMainModifyFile + ".fat", ""), "*" + CoreClass.fatBakExt, SearchOption.AllDirectories);

                    bool restoreAvail = false;
                    foreach (string file in files)
                        if (!file.Contains(".skippack"))
                            restoreAvail = true;

                    bool isBinaryReplaced = coreClass.RestoreBinaryBackup(0);

                    if (restoreAvail || isBinaryReplaced)
                    {
                        bool yes = await ShowDialog(Languages.GetString(27583), Languages.GetString(60713), Languages.GetString(39552), true, Languages.GetString(49607));

                        if (yes)
                        {
                            Logging.Write("FAT files were changed, restoring original files...");

                            foreach (string file in files)
                            {
                                if (!file.Contains(".skippack"))
                                {
                                    string fatFile = file.Replace(CoreClass.fatBakExt, "");
                                    string datFile = fatFile.Replace(".fat", ".dat");
                                    string skippackFile = fatFile + ".skippack" + CoreClass.fatBakExt;

                                    if (File.Exists(fatFile) && File.Exists(datFile))
                                    {
                                        coreClass.RestoreOnlyRtroBakBackup(file, datFile, fatFile);
                                        Logging.Write(fatFile + " was restored.");
                                    }

                                    long _a = 0;
                                    coreClass.CreateSkipPack(2, skippackFile, ref _a);
                                }
                            }

                            if (isBinaryReplaced)
                            {
                                if (coreClass.RestoreBinaryBackup(1))
                                {
                                    await ShowDialog(Languages.GetString(27583), Languages.GetString(70023), Languages.GetString(52086));
                                }
                            }

                            coreClass.FC4PatchFix(false);
                            await InstalledPackagesOps(1);
                            coreClass.InstallStateOp(2);

                            Logging.Write("Restoring done.");
                            await ShowDialog(Languages.GetString(27583), Languages.GetString(80318), Languages.GetString(52086));

                            await VerifyPatchFiles(async () => { await Task.FromResult(0); });
                        }
                    }
                    else
                    {
                        Logging.Write("No files changed.");
                        await ShowDialog(Languages.GetString(27583), Languages.GetString(92711), Languages.GetString(52086));
                    }

                    /*
                    string patchFat = sharedFunctions.FatPath;
                    string patchDat = patchFat.Replace(".fat", ".dat");
                    string patchFatBak = patchFat + SharedFunctions.fatBakExt;
                    string fatSkipPack = patchFat + ".skippack" + SharedFunctions.fatBakExt;

                    string HDFat = sharedFunctions.FatPath.Replace("\\" + sharedFunctions.FCMainModifyFile + ".fat", "") + sharedFunctions.HDFileName;
                    string HDDat = HDFat.Replace(".fat", ".dat");
                    string HDFatBak = HDFat + SharedFunctions.fatBakExt;
                    string HDFatSkipPack = HDFat + ".skippack" + SharedFunctions.fatBakExt;

                    bool isBinaryReplaced = sharedFunctions.RestoreBinaryBackup(0);

                    if (File.Exists(patchFatBak) || File.Exists(HDFatBak) || isBinaryReplaced)
                    {
                        bool yes = ShowDialog(Languages.GetString(27583), Languages.GetString(60713), Languages.GetString(39552), true, Languages.GetString(49607));

                        if (yes)
                        {
                            Logging.Write("FAT files were changed, restoring original files...");

                            if (File.Exists(patchFatBak))
                            {
                                sharedFunctions.RestoreOnlyRtroBakBackup(false, patchFatBak, patchDat, patchFat);
                                //File.Delete(patchFatBak);
                                Logging.Write("Patch file was restored.");
                            }

                            if (File.Exists(HDFatBak))
                            {
                                sharedFunctions.RestoreOnlyRtroBakBackup(false, HDFatBak, HDDat, HDFat);
                                //File.Delete(HDFatBak);
                                Logging.Write("HD file was restored.");
                            }

                            long _a = 0;
                            sharedFunctions.CreateSkipPack(2, fatSkipPack, ref _a);
                            sharedFunctions.CreateSkipPack(2, HDFatSkipPack, ref _a);

                            if (isBinaryReplaced)
                            {
                                if (sharedFunctions.RestoreBinaryBackup(1))
                                {
                                    ShowDialog(Languages.GetString(27583), Languages.GetString(70023), Languages.GetString(52086));
                                }
                            }

                            sharedFunctions.FC4PatchFix(false);
                            InstalledPackagesOps(1);

                            Logging.Write("Restoring done.");
                            ShowDialog(Languages.GetString(27583), Languages.GetString(80318), Languages.GetString(52086));

                            VerifyPatchFiles(() => { });
                        }
                    }
                    else
                    {
                        Logging.Write("No files changed.");
                        ShowDialog(Languages.GetString(27583), Languages.GetString(92711), Languages.GetString(52086));
                    }*/
                }
            });
        }

        /// <summary>
        /// Shows a dialog for select patch.fat file.
        /// </summary>
        /// <param name="forceSelect">If true, dialog for select will be forced.</param>
        public async Task SelectPatchFile(Func<Task> afterDone, bool forceSelect = false, bool badVerify = false)
        {
            if (OnlySaves || OnlyScripts)
            {
                await afterDone();
                return;
            }

            /*
            if (sharedFunctions.CurrentGame != GameType.FarCry4)
                if (!File.Exists(sharedFunctions.FatPath) || forceSelect)
                {
                    if (ShowDialog(Languages.GetString(16545), Languages.GetString(85404), Languages.GetString(39552), true, Languages.GetString(49607)))
                    {
                        try
                        {
                            // try find game by registry key

                            Logging.Write("Trying to find the game...");

                            // Uplay
                            RegistryKey key = Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\Ubisoft\\Launcher\\Installs\\" + (sharedFunctions.CurrentGame == GameType.FarCryNewDawn ? "5210" : "1803"));
                            if (key != null)
                            {
                                object regData = key.GetValue("InstallDir");
                                if (regData != null)
                                {
                                    string installDir = regData as string;
                                    installDir = installDir.Replace("/", "\\") + sharedFunctions.FCDataPath + sharedFunctions.FCMainModifyFile + ".fat";

                                    if (File.Exists(installDir))
                                    {
                                        sharedFunctions.FatPath = installDir;
                                        Logging.Write("Got game path from registry key - Uplay version.");

                                        SaveSettings();

                                        if (!WritePermission())
                                            return;

                                        VerifyPatchFiles();

                                        return;
                                    }
                                    else
                                        sharedFunctions.FatPath = "";
                                }
                            }
                            else
                            {
                                // Steam
                                RegistryKey steamInstallDir = Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\Valve\\Steam");
                                if (steamInstallDir != null)
                                {
                                    object regData = steamInstallDir.GetValue("InstallPath");
                                    if (regData != null)
                                    {
                                        string installDir = regData as string;
                                        installDir += "\\steamapps\\";

                                        string acfFile = installDir + "appmanifest_" + (sharedFunctions.CurrentGame == GameType.FarCryNewDawn ? "939960" : "552520") + ".acf";

                                        if (File.Exists(acfFile))
                                        {
                                            SteamAcfReader.AcfReader acfReader = new SteamAcfReader.AcfReader(acfFile);
                                            SteamAcfReader.ACF_Struct aCF_Struct = acfReader.ACFFileToStruct();
                                            string gameDirName = aCF_Struct.SubACF["AppState"].SubItems["installdir"];

                                            gameDirName = installDir + "common\\" + gameDirName + sharedFunctions.FCDataPath + sharedFunctions.FCMainModifyFile + ".fat";

                                            if (File.Exists(gameDirName))
                                            {
                                                sharedFunctions.FatPath = gameDirName;
                                                Logging.Write("Got game path from registry key - Steam version.");

                                                SaveSettings();

                                                if (!WritePermission())
                                                    return;

                                                VerifyPatchFiles();

                                                return;
                                            }
                                            else
                                                sharedFunctions.FatPath = "";
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Logging.Write(SharedFunctions.devNote + ex.ToString());
                            sharedFunctions.FatPath = "";
                        }
                    }
                }
            */

            if (!File.Exists(coreClass.FatPath) && !forceSelect)
            {
                bool uplayWasSuccessfull = false;

                string gData = coreClass.FCDataPath + coreClass.FCMainModifyFile + ".fat";

#if LINUXBUILD
                {
                    Logging.Write("Running under Linux, expected Steam Deck, trying to find the game via default SD path...");

                    string[] defaultPaths = new string[]
                    {
                        CoreClass.DS + "home" + CoreClass.DS + "deck" + CoreClass.DS + ".steam" + CoreClass.DS + "steam" + CoreClass.DS + "steamapps" + CoreClass.DS + "common" + CoreClass.DS,
                        CoreClass.DS + "run" + CoreClass.DS + "media" + CoreClass.DS + "mmcblk0p1" + CoreClass.DS + "steamapps" + CoreClass.DS + "common" + CoreClass.DS,
                        CoreClass.DS + "home" + CoreClass.DS + "deck" + CoreClass.DS + "Documents" + CoreClass.DS
                    };
                    string possibleFolder = null;

                    if (coreClass.CurrentGame == GameType.FarCry2) possibleFolder = "Far Cry 2";
                    if (coreClass.CurrentGame == GameType.FarCry3) possibleFolder = "Far Cry 3";
                    if (coreClass.CurrentGame == GameType.FarCry4) possibleFolder = "Far Cry 4";
                    if (coreClass.CurrentGame == GameType.FarCryPrimal) possibleFolder = "Far Cry Primal";
                    if (coreClass.CurrentGame == GameType.FarCry5) possibleFolder = "Far Cry 5";
                    if (coreClass.CurrentGame == GameType.FarCryNewDawn) possibleFolder = "Far Cry New Dawn";
                    if (coreClass.CurrentGame == GameType.FarCry6) possibleFolder = "Far Cry 6";

                    foreach (var dp in defaultPaths)
                    {
                        void aa(string pf)
                        {
                            string ff = dp + pf + CoreClass.DS + gData;

                            if (File.Exists(ff) || (coreClass.CurrentGame == GameType.FarCry6 && File.Exists(ff.Replace(gData, "bin" + CoreClass.DS + coreClass.FCExe))))
                            {
                                coreClass.FatPath = ff;
                                Logging.Write("Got game path by default Steam Deck location.");
                                uplayWasSuccessfull = true;
                            }
                        }

                        aa(possibleFolder);
                        if (!uplayWasSuccessfull) aa(possibleFolder.Replace(" ", ""));
                        if (!uplayWasSuccessfull) aa(possibleFolder.ToLower());
                        if (!uplayWasSuccessfull) aa(possibleFolder.ToLower().Replace(" ", ""));
                    }
                }
#else
                if (!uplayWasSuccessfull)
                {
                    Logging.Write("Trying to find the game via Uplay registry keys...");
                    string id = coreClass.FindAndGetGameID(); //CoreClass.GetLauncherGameID(coreClass.CurrentGame, "uplay");
                    RegistryKey key = Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\Ubisoft\\Launcher\\Installs\\" + id);
                    if (key != null)
                    {
                        object regData = key.GetValue("InstallDir");
                        if (regData != null)
                        {
                            string installDir = regData as string;
                            installDir = installDir.Replace("/", "\\") + gData;

                            if (File.Exists(installDir) || (coreClass.CurrentGame == GameType.FarCry6 && File.Exists(installDir.Replace(gData, "bin\\" + coreClass.FCExe))))
                            {
                                coreClass.FatPath = installDir;
                                Logging.Write("Got game path from Uplay registry key.");
                                uplayWasSuccessfull = true;
                            }
                            else
                                coreClass.FatPath = "";
                        }
                    }
                }

                if (!uplayWasSuccessfull)
                {
                    try
                    {
                        Logging.Write("Trying to find the game via Steam registry keys...");

                        string id = "";

                        if (coreClass.CurrentGame == GameType.FarCry2) id = "19900";
                        if (coreClass.CurrentGame == GameType.FarCry3) id = "220240";
                        if (coreClass.CurrentGame == GameType.FarCry4) id = "298110";
                        if (coreClass.CurrentGame == GameType.FarCryPrimal) id = "371660";
                        if (coreClass.CurrentGame == GameType.FarCry5) id = "552520";
                        if (coreClass.CurrentGame == GameType.FarCryNewDawn) id = "939960";
                        if (coreClass.CurrentGame == GameType.FarCry6) id = "2369390";

                        RegistryKey key = Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\Valve\\Steam");
                        if (key != null)
                        {
                            object regData = key.GetValue("InstallPath");
                            if (regData != null)
                            {
                                string libFolders = (regData as string).Replace("/", "\\") + "\\steamapps\\libraryfolders.vdf";

                                AcfReader libFoldersReader = new AcfReader(libFolders);
                                var s = libFoldersReader.ACFFileToStruct().SubACF["libraryfolders"];
                                for (int i = 0; i < s.SubACF.Count; i++)
                                {
                                    var subLibPath = s.SubACF[i.ToString()].SubItems["path"] + "\\steamapps\\";
                                    subLibPath = subLibPath.Replace("\\\\", "\\");
                                    string appManifest = subLibPath + "appmanifest_" + id + ".acf";
                                    if (File.Exists(appManifest))
                                    {
                                        AcfReader appManifestReader = new AcfReader(appManifest);
                                        string gamePath = subLibPath + "common\\" + appManifestReader.ACFFileToStruct().SubACF["AppState"].SubItems["installdir"] + "\\" + gData;

                                        if (File.Exists(gamePath) || (coreClass.CurrentGame == GameType.FarCry6 && File.Exists(gamePath.Replace(gData, "bin\\" + coreClass.FCExe))))
                                        {
                                            coreClass.FatPath = gamePath;
                                            Logging.Write("Got game path from Steam registry key.");
                                            uplayWasSuccessfull = true;
                                        }
                                        else
                                            coreClass.FatPath = "";
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logging.Write(CoreClass.devNote + ex.ToString());
                    }
                }
#endif

                if (uplayWasSuccessfull)
                {
                    await SaveSettings();

                    if (!await WritePermission())
                    {
                        await afterDone();
                        return;
                    }

                    await VerifyPatchFiles(async () =>
                    {
                        await afterDone();
                    });

                    return;
                }
            }

            if (!forceSelect)
                if (!await WritePermission())
                {
                    await afterDone();
                    return;
                }

            async Task a()
            {
                if (!coreClass.enablePackHash || forceSelect)
                {
                    try
                    {
                        string filenamesel = coreClass.FatPath.Replace(coreClass.FCDataPath + coreClass.FCMainModifyFile + ".fat", "bin" + CoreClass.DS + coreClass.FCExe);

                        FilePickerOpenOptions opts = new();
                        opts.AllowMultiple = false;
                        opts.FileTypeFilter = new FilePickerFileType[] { new(coreClass.FCExe) { Patterns = new[] { coreClass.FCExe } } };
                        opts.Title = Languages.GetString(17749, new LangRepl() { { "type", coreClass.FCVer }, { "exefile", coreClass.FCExe } });

                        if (Directory.Exists(filenamesel))
                        {
                            IStorageFolder? folder = await window.StorageProvider.TryGetFolderFromPathAsync(Path.GetDirectoryName(filenamesel));
                            opts.SuggestedStartLocation = folder;
                        }

                        var d = await window.StorageProvider.OpenFilePickerAsync(opts);
                        if (d != null && d.Count > 0)
                        {
#if LINUXBUILD
                            coreClass.FatPath = d[0].Path.LocalPath.Replace("bin" + CoreClass.DS + coreClass.FCExe, coreClass.FCDataPath + coreClass.FCMainModifyFile + ".fat");
#else
                            coreClass.FatPath = d[0].Path.LocalPath.ToLowerInvariant().Replace("bin" + CoreClass.DS + coreClass.FCExe.ToLowerInvariant(), coreClass.FCDataPath + coreClass.FCMainModifyFile + ".fat");
#endif

                            await SaveSettings();
                            await ShowLegal(true);

                            if (!await WritePermission())
                            {
                                await afterDone();
                                return;
                            }

                            await VerifyPatchFiles(async () =>
                            {
                                if (!coreClass.enablePackHash)
                                    await SelectPatchFile(afterDone, forceSelect, true);
                                else
                                    await afterDone();
                            });
                        }
                        else
                            await afterDone();
                        /*else
                            sharedFunctions.FatPath = "";*/
                    }
                    catch (Exception ex)
                    {
                        Logging.Write(CoreClass.devNote + ex.ToString());
                        await ShowDialog(Languages.GetString(16545), Languages.GetString(50892), Languages.GetString(52086));
                        await afterDone();
                    }
                }
                else
                    await afterDone();
            }

            if (!forceSelect && !badVerify)
                await VerifyPatchFiles(async () => { await a(); /*afterDone();*/ });
            else
            {
                await a();
                //afterDone();
            }
        }

        /// <summary>
        /// Change size of package description area and hide headers pictures.
        /// </summary>
        /// <param name="state">0 - no pic, no option; 1 - pic, no option; 2 - no pic, option; 3 - pic, option</param>
        public void ChangeUI(int state)
        {
            if (state == 0)
            {
                packageOptionScrollView.IsVisible = false;
                packageOptionHeader.IsVisible = false;

                if (coreClass.CurrentGame == GameType.FarCry3)
                {
                    packageDescription.Margin = new Thickness(0, 90, 27, 0);
                }
                if (coreClass.CurrentGame == GameType.FarCry4)
                {
                    packageDescription.Margin = new Thickness(0, 90, 27, 0);
                }
                if (coreClass.CurrentGame == GameType.FarCryPrimal)
                {
                    packageDescription.Margin = new Thickness(0, 90, 27, 0);
                }
                if (coreClass.CurrentGame == GameType.FarCry5)
                {
                    packageDescription.Margin = new Thickness(0, 90, 27, 0);
                }
                if (coreClass.CurrentGame == GameType.FarCry6)
                {
                    packageDescription.Margin = new Thickness(0, 100, 27, 0);
                }
                if (coreClass.CurrentGame == GameType.FarCryNewDawn)
                {
                    packageDescription.Margin = new Thickness(0, 90, 27, 0);
                }

                packageDescription.Width = 945;
                packageDescription.Height = 725;
                
                if (coreClass.CurrentGame == GameType.FarCry2)
                {
                    packageDescription.Margin = new Thickness(0, 127, 140, 0);
                    packageDescription.Width = 640;
                    packageDescription.Height = 720;
                }
            }
            if (state == 1)
            {
                Package pkg = coreClass.Packages.FirstOrDefault(p => p.ID == optionSelectedPackage);

                if (pkg != null)
                {
                    if (coreClass.CurrentGame == GameType.FarCryNewDawn)
                    {
                        if (pkg.Options.Count == 1)
                        {
                            packageOptionScrollView.Height = 65;
                            packageOptionScrollView.Margin = new Thickness(0, 770, 27, 0);
                            packageOptionHeader.Margin = new Thickness(630, 735, 27, 0);
                            packageDescription.Height = 630;
                        }
                        if (pkg.Options.Count == 2)
                        {
                            packageOptionScrollView.Height = 130;
                            packageOptionScrollView.Margin = new Thickness(0, 705, 27, 0);
                            packageOptionHeader.Margin = new Thickness(630, 675, 27, 0);
                            packageDescription.Height = 570;
                        }
                        if (pkg.Options.Count > 2)
                        {
                            packageOptionScrollView.Height = 220;
                            packageOptionScrollView.Margin = new Thickness(0, 610, 27, 0);
                            packageOptionHeader.Margin = new Thickness(630, 575, 27, 0);
                            packageDescription.Height = 480;
                        }
                    }
                    if (coreClass.CurrentGame == GameType.FarCry5 || coreClass.CurrentGame == GameType.FarCry3)
                    {
                        if (pkg.Options.Count == 1)
                        {
                            packageOptionScrollView.Height = 45;
                            packageOptionScrollView.Margin = new Thickness(0, 770, 27, 0);
                            packageOptionHeader.Margin = new Thickness(630, 725, 27, 0);
                            packageDescription.Height = 630;
                        }
                        if (pkg.Options.Count == 2)
                        {
                            packageOptionScrollView.Height = 90;
                            packageOptionScrollView.Margin = new Thickness(0, 725, 27, 0);
                            packageOptionHeader.Margin = new Thickness(630, 680, 27, 0);
                            packageDescription.Height = 585;
                        }
                        if (pkg.Options.Count > 2)
                        {
                            packageOptionScrollView.Height = 200;
                            packageOptionScrollView.Margin = new Thickness(0, 620, 27, 0);
                            packageOptionHeader.Margin = new Thickness(630, 575, 27, 0);
                            packageDescription.Height = 480;
                        }
                    }
                    if (coreClass.CurrentGame == GameType.FarCry4 || coreClass.CurrentGame == GameType.FarCryPrimal)
                    {
                        if (pkg.Options.Count == 1)
                        {
                            packageOptionScrollView.Height = 50;
                            packageOptionScrollView.Margin = new Thickness(0, 780, 27, 0);
                            packageOptionHeader.Margin = new Thickness(630, 740, 27, 0);
                            packageDescription.Height = 640;
                        }
                        if (pkg.Options.Count == 2)
                        {
                            packageOptionScrollView.Height = 100;
                            packageOptionScrollView.Margin = new Thickness(0, 730, 27, 0);
                            packageOptionHeader.Margin = new Thickness(630, 690, 27, 0);
                            packageDescription.Height = 590;
                        }
                        if (pkg.Options.Count > 2)
                        {
                            packageOptionScrollView.Height = 200;
                            packageOptionScrollView.Margin = new Thickness(0, 630, 27, 0);
                            packageOptionHeader.Margin = new Thickness(630, 590, 27, 0);
                            packageDescription.Height = 490;
                        }
                    }
                    if (coreClass.CurrentGame == GameType.FarCry6)
                    {
                        if (pkg.Options.Count == 1)
                        {
                            packageOptionScrollView.Height = 60;
                            packageOptionScrollView.Margin = new Thickness(0, 780, 20, 0);
                            packageOptionHeader.Margin = new Thickness(630, 740, 27, 0);
                            packageDescription.Height = 635;
                        }
                        if (pkg.Options.Count == 2)
                        {
                            packageOptionScrollView.Height = 120;
                            packageOptionScrollView.Margin = new Thickness(0, 725, 20, 0);
                            packageOptionHeader.Margin = new Thickness(630, 685, 27, 0);
                            packageDescription.Height = 580;
                        }
                        if (pkg.Options.Count > 2)
                        {
                            packageOptionScrollView.Height = 280;
                            packageOptionScrollView.Margin = new Thickness(0, 560, 20, 0);
                            packageOptionHeader.Margin = new Thickness(630, 520, 27, 0);
                            packageDescription.Height = 415;
                        }
                    }
                    if (coreClass.CurrentGame == GameType.FarCry2)
                    {
                        if (pkg.Options.Count == 1)
                        {
                            packageOptionScrollView.Height = 60;
                            packageOptionScrollView.Margin = new Thickness(0, 790, 140, 0);
                            packageOptionHeader.Margin = new Thickness(820, 760, 27, 0);
                            packageDescription.Height = 630;
                        }
                        if (pkg.Options.Count == 2)
                        {
                            packageOptionScrollView.Height = 100;
                            packageOptionScrollView.Margin = new Thickness(0, 750, 140, 0);
                            packageOptionHeader.Margin = new Thickness(820, 720, 27, 0);
                            packageDescription.Height = 590;
                        }
                        if (pkg.Options.Count > 2)
                        {
                            packageOptionScrollView.Height = 200;
                            packageOptionScrollView.Margin = new Thickness(0, 640, 140, 0);
                            packageOptionHeader.Margin = new Thickness(820, 600, 27, 0);
                            packageDescription.Height = 470;
                        }
                    }

                    for (int i = 0; i < packageOptionUIs.PackageOptions.Count; i++)
                    {
                        packageOptionUIs.PackageOptions[i].IsVisible = i < pkg.Options.Count ? true : false;
                    }

                    packageOptionScrollView.IsVisible = true;
                    packageOptionHeader.IsVisible = true;
                }
            }
            if (state == 2)
            {
                if (coreClass.CurrentGame == GameType.FarCry2)
                {
                    packageDescription.Height = 290;
                    packageDescription.Width = 640;
                    packageDescription.Margin = new Thickness(0, 180, 140, 0);
                }
                else
                {
                    packageDescription.Height = 260;
                    packageDescription.Width = 900;
                    packageDescription.Margin = new Thickness(0, 150, 40, 0);
                }
            }

            /*
            if (state)
            {
                headerPictureOuter1.Visibility = Visibility.Hidden;
                headerPictureOuter2.Visibility = Visibility.Hidden;
                packageDescriptionOuter.Margin = new Thickness(630, 125, 27, 180);
            }
            else
            {
                headerPictureOuter1.Visibility = Visibility.Visible;
                headerPictureOuter2.Visibility = Visibility.Visible;
                packageDescriptionOuter.Margin = new Thickness(630, 315, 27, 180);
            }*/

            /*if (state == 0) // no pic, no option
            {
                packageOption.Visibility = Visibility.Hidden;
                packageOptionHeader.Visibility = Visibility.Hidden;
                //packageDescription.Margin = new Thickness(0, 95, 27, 0);
                packageDescription.Height = 675;
            }*/
            /*if (state == 1) // pic, no option
            {
                headerPictureOuter1.Visibility = Visibility.Visible;
                headerPictureOuter2.Visibility = Visibility.Visible;
                packageOption.Visibility = Visibility.Hidden;
                packageDescription.Margin = new Thickness(0, 280, 27, 0);
                packageDescription.Height = 380;
            }*/
            /*if (state == 2) // no pic, option
            {
                packageOption.Visibility = Visibility.Visible;
                packageOptionHeader.Visibility = Visibility.Visible;
                //packageDescription.Margin = new Thickness(0, 90, 27, 0);
                packageDescription.Height = 575;
            }*/
            /*if (state == 3) // pic, option
            {
                packageOption.Visibility = Visibility.Visible;
                packageDescription.Margin = new Thickness(0, 280, 27, 0);
                packageDescription.Height = 340;
            }*/
        }

        /// <summary>
        /// Displays viewer for header picture.
        /// </summary>
        /// <param name="state">If true, viewer is displayed.</param>
        /// <param name="source">Instance of ImageSource</param>
        public void ShowHeaderPictureViewer(bool state, IImage source)
        {
            if (state)
            {
                headerPictureViewerBg.IsVisible = true;
                headerPictureViewer.IsVisible = true;
                //headerPictureViewer.Opacity = 1;
                headerPictureViewer.Source = source;
                headerPictureViewer.Cursor = cursorHand;
                headerPictureViewer.Stretch = Stretch.Uniform;

                //headerPictureViewer.Opacity = 1;
            }
            else
            {
                //headerPictureViewer.Opacity = 0;

                headerPictureViewerBg.IsVisible = false;
                headerPictureViewer.IsVisible = false;
                //headerPictureViewer.Opacity = 1;
            }
        }

        /// <summary>
        /// Install of drap and drop files.
        /// </summary>
        /// <param name="e"></param>
        public async Task DragDropInstallFile(DragEventArgs e)
        {
            if (e.Data.Contains(DataFormats.Files))
            {
                var files = e.Data.GetFiles();

                foreach (var file in files)
                {
                    if (file is IStorageFile sf)
                    {
                        var ppp = sf.Path.LocalPath;
                        if (ppp != null)
                        {
                            if (ppp.EndsWith("." + presetExt))
                            {
                                await PresetImportExport(false, ppp);
                            }
                            else
                            {
                                await PackageInstall(ppp);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Change info text according to dragged file.
        /// </summary>
        /// <param name="e"></param>
        /// <param name="text"></param>
        public string DragDropInstallFileText(DragEventArgs e)
        {
            if (e.Data.Contains(DataFormats.Files))
            {
                var files = e.Data.GetFiles();

                foreach (var file in files)
                {
                    if (file is IStorageFile sf)
                    {
                        var ppp = sf.Path.LocalPath;
                        if (ppp != null)
                        {
                            if (ppp.EndsWith("." + presetExt))
                            {
                                return Languages.GetString(72935);
                            }
                            else
                            {
                                return Languages.GetString(77517);
                            }
                        }
                    }
                }
            }

            return "";
        }

        /// <summary>
        /// Read the file and check if it is a valid a3 package, if so, install it.
        /// </summary>
        /// <param name="file">Path to file which is needed to be installed.</param>
        private async Task PackageInstall(string file)
        {
            string fileName = Path.GetFileName(file);
            watchModifiedFiles = false;

            string ext = Path.GetExtension(file).Replace(".", "");
            if (ext != CoreClass.dirModifiedFilesPack && ext != CoreClass.dirModifiedFilesExt && ext != CoreClass.dirModifiedFilesExtBin && ext != CoreClass.dirModifiedFilesExtBf && ext != CoreClass.dirModifiedFilesExtRar && ext != CoreClass.dirModifiedFilesExtRarP && ext != CoreClass.dirModifiedFilesExt7zip && ext != CoreClass.dirModifiedFilesExtXml)
            {
                await ShowDialog(Languages.GetString(93651), Languages.GetString(13663, new LangRepl() { { "file", fileName } }), Languages.GetString(52086));
                Logging.Write(file + " is not valid package / modpack.");
                watchModifiedFiles = true;
                return;
            }
            else
            {
                try
                {
                    if (ext == CoreClass.dirModifiedFilesPack)
                    {
                        var modPackInfo = coreClass.ParseModPack(file);
                        string modPackName = modPackInfo.Name ?? fileName;

                        if (modPackInfo.GameType != coreClass.CurrentGame)
                        {
                            await ShowDialog(Languages.GetString(93651), Languages.GetString(54634, new LangRepl() { { "modpack", modPackName } }), Languages.GetString(52086));
                            Logging.Write(file + " is for different game.");
                            watchModifiedFiles = true;
                            return;
                        }

                        bool yes = await ShowDialog(Languages.GetString(93651), Languages.GetString(86213, new LangRepl() { { "modpack", modPackName } }), Languages.GetString(39552), true, Languages.GetString(49607));
                        if (yes)
                        {
                            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + fileName))
                            {
                                Logging.Write("ModPack is installed. Overwrite?");
                                yes = await ShowDialog(Languages.GetString(93651), Languages.GetString(68209, new LangRepl() { { "modpack", modPackName } }), Languages.GetString(39552), true, Languages.GetString(49607));
                                if (!yes)
                                {
                                    Logging.Write("No.");
                                    watchModifiedFiles = true;
                                    return;
                                }
                                File.Delete(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + fileName);
                            }

                            File.Move(file, ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + fileName);

                            await ShowDialog(Languages.GetString(93651), Languages.GetString(38512, new LangRepl() { { "modpack", modPackName } }), Languages.GetString(52086));
                            Logging.Write("ModPack successfully installed.");
                        }
                    }
                    else
                    {
                        bool foundDesc = false;
                        string parentDir = null;
                        string packageName = "";

                        PackageLoadData data = new
                        (
                            IsStream: false,
                            FileName: file,
                            ParentObject: "",
                            StreamOffset: 0,
                            StreamSize: 0,
                            IsExternalLocation: true
                        );

                        PackageArchive archive = PackageArchive.LoadArchive(data, true);
                        foreach (PackageArchiveEntry entry in archive.Entries)
                        {
                            if (!foundDesc)
                            {
                                MIXElement root = null;

                                if (
                                    entry.Name.ToLowerInvariant() == "info.xml" ||
                                    entry.Name.ToLowerInvariant() == "info_replace.xml" ||
                                    entry.Name.ToLowerInvariant() == "info_binary.xml" ||
                                    entry.Name.ToLowerInvariant() == "info_script.xml"
                                    )
                                {
                                    using Stream stream = entry.Open();
                                    MIXDocument doc = MIXDocument.Load(stream, entry.Name);

                                    void parseRootName(string infoRootName)
                                    {
                                        root = doc.Element(infoRootName);

                                        if (root == null)
                                        {
                                            foreach (string irv in CoreClass.infoRootVersions)
                                            {
                                                var a = doc.Element(infoRootName + "_" + irv);
                                                if (a != null)
                                                {
                                                    root = a;
                                                    break;
                                                }
                                            }
                                        }
                                    }

                                    switch (entry.Name.ToLowerInvariant())
                                    {
                                        case "info.xml":
                                            parseRootName("PackageInfo");
                                            break;
                                        case "info_replace.xml":
                                            parseRootName("PackageInfoReplace");
                                            break;
                                        case "info_binary.xml":
                                            parseRootName("PackageInfoBinary");
                                            break;
                                        case "info_script.xml":
                                            parseRootName("PackageInfoScript");
                                            break;
                                    }
                                }

                                if (root != null)
                                {
                                    packageName = root.Element("Name").Value.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None)[0];
                                    parentDir = root.Element("ParentDir")?.Value;
                                    foundDesc = true;
                                }
                            }
                        }
                        archive.Dispose();

                        if (packageName == "")
                        {
                            await ShowDialog(Languages.GetString(93651), Languages.GetString(13663, new LangRepl() { { "file", fileName } }), Languages.GetString(52086));
                            Logging.Write(file + " is not valid a3 package. No info found. Package name is empty.");
                            watchModifiedFiles = true;
                            return;
                        }

                        if (parentDir != null)
                        {
                            await ShowDialog(Languages.GetString(93651), Languages.GetString(34985, new LangRepl() { { "file", fileName } }), Languages.GetString(52086));
                            Logging.Write(file + " has own ModifiedFiles folder. Package can't be installed.");
                            watchModifiedFiles = true;
                            return;
                        }

                        bool yes = await ShowDialog(Languages.GetString(93651), Languages.GetString(22684, new LangRepl() { { "package", packageName } }), Languages.GetString(39552), true, Languages.GetString(49607));
                        if (yes)
                        {
                            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + fileName))
                            {
                                Logging.Write("Package is installed. Overwrite?");
                                yes = await ShowDialog(Languages.GetString(93651), Languages.GetString(86001, new LangRepl() { { "package", packageName } }), Languages.GetString(39552), true, Languages.GetString(49607));
                                if (!yes)
                                {
                                    Logging.Write("No.");
                                    watchModifiedFiles = true;
                                    return;
                                }
                                File.Delete(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + fileName);
                            }

                            File.Move(file, ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + fileName);

                            await ShowDialog(Languages.GetString(93651), Languages.GetString(55438, new LangRepl() { { "package", packageName } }), Languages.GetString(52086));
                            Logging.Write("Package successfully installed.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logging.Write(CoreClass.devNote + ex.ToString());
                    await ShowDialog(Languages.GetString(93651), Languages.GetString(13663, new LangRepl() { { "file", fileName } }), Languages.GetString(52086));
                    watchModifiedFiles = true;
                }
            }

            watchModifiedFiles = true;
        }

        /// <summary>
        /// Change selected value of option of a package.
        /// </summary>
        /// <param name="fwd">Forward? 0 - nothing, 1 - forward, 2 - backward</param>
        /// <param name="optionInternalID">Used for identify option and its UI controls.</param>
        public async Task OptionChangeSelected(int fwd, int optionInternalID)
        {
            Package selPkg = null;
            try
            {
                selPkg = coreClass.Packages[optionSelectedPackage];
                PackageOption po = selPkg.Options.Where(o => o.OptionInternalID == optionInternalID).FirstOrDefault();
                Panel packageOptionPanel = packageOptionUIs.PackageOptionPanels[optionInternalID];
                TextBlock packageOptionSelected = packageOptionUIs.PackageOptionSelecteds[optionInternalID];

                string[] options = po.OptionNames.ToArray();

                if (fwd == 0)
                {
                    packageOptionPanel.Children.Clear();
                    for (int i = 0; i < po.OptionNames.Count; i++)
                        packageOptionPanel.Children.Add(new Avalonia.Controls.Shapes.Rectangle());
                }
                else if (fwd == 1)
                {
                    po.OptionSelected++;
                    if (po.OptionSelected >= options.Length)
                        po.OptionSelected = 0;

                    await SaveSettings();
                }
                else if (fwd == 2)
                {
                    po.OptionSelected--;
                    if (po.OptionSelected < 0)
                        po.OptionSelected = options.Length - 1;

                    await SaveSettings();
                }

                if (po.OptionSelected > options.Length || po.OptionSelected < 0)
                    po.OptionSelected = 0;

                packageOptionSelected.Text = options[po.OptionSelected];

                int count = 10;
                if (coreClass.CurrentGame == GameType.FarCryNewDawn) count = 12;
                if (coreClass.CurrentGame == GameType.FarCry6) count = 24;

                int max = packageOptionPanel.Children.Count > count ? count : packageOptionPanel.Children.Count;
                for (int i = 0; i < max; i++)
                {
                    ((Avalonia.Controls.Shapes.Rectangle)packageOptionPanel.Children[i]).Classes.Clear();

                    if (i == po.OptionSelected)
                    {
                        ((Avalonia.Controls.Shapes.Rectangle)packageOptionPanel.Children[i]).Classes.Add("SelectButtonRect");
                        ((Avalonia.Controls.Shapes.Rectangle)packageOptionPanel.Children[i]).Classes.Add("SelectButtonRectSel");
                    }
                    else
                        ((Avalonia.Controls.Shapes.Rectangle)packageOptionPanel.Children[i]).Classes.Add("SelectButtonRect");
                }

                if (fwd > 0)
                //if (selPkg.OptionForFileExist || selPkg.DependencyHasOption || selPkg.FilesOptionsVars)
                {
                    coreClass.VerifySelectedPackages();
                    foreach (Package p in coreClass.Packages)
                    {
                        if (p.ListItemIndex != -1)
                            ((ListButton)ic.Items[p.ListItemIndex]).ButtonState = p.State;
                    }
                    ShowConflictingPackages(true);

                    if (selPkg.DependencyHasOption)
                        BuildPackageDescription(null, selPkg, true);
                }

                //SaveSettings();
            }
            catch (Exception ex)
            {
                Logging.Write("Error in option selection for " + selPkg?.Internal_LoadData.FileName + ", Pkgs: " + coreClass.Packages.Count + ", Fwd:" + fwd + CoreClass.devNote + ex.ToString());
            }
        }

        /// <summary>
        /// Set scale of main window.
        /// </summary>
        private void ScaleWindow()
        {
            /*if (IsFullscreen)
                return;*/

            Logging.Write("Scaling the UI...");

            try
            {
                if (window.Screens.Primary.WorkingArea.Height < 1000 && scale == 0)
                {
                    window.Height = 600;
                    window.Width = window.Height * aspectRatio;

                    window.Position = new(
                        (int)(window.Screens.Primary.WorkingArea.Width / 2 - window.Width / 2),
                        (int)(window.Screens.Primary.WorkingArea.Height / 2 - window.Height / 2)
                        );
                }

                if (scale > 490)
                {
                    window.Height = scale;
                    window.Width = window.Height * aspectRatio;

                    window.Position = new(
                        (int)(window.Screens.Primary.WorkingArea.Width / 2 - window.Width / 2),
                        (int)(window.Screens.Primary.WorkingArea.Height / 2 - window.Height / 2)
                        );
                }
            }
            catch (Exception ex)
            {
                Logging.Write("UI scale error." + CoreClass.devNote + ex.ToString());
            }

            Logging.Write("UI scaled.");
        }

        /// <summary>
        /// For keeping aspect ratio of the window.
        /// </summary>
        public void ResizeWindow()
        {
            /*if (IsFullscreen)
                return;*/

            if (window.WindowState == WindowState.Maximized)
                return;

            window.Width = window.Height * aspectRatio;
            scale = (int)window.Height;
        }
        
        /// <summary>
        /// Disable maximalize the window, it can destroy aspect ratio.
        /// </summary>
        public void DisableMaximize()
        {
            /*var hwnd = window.TryGetPlatformHandle().Handle;
            var value = GetWindowLong(hwnd, GWL_STYLE);
            SetWindowLong(hwnd, GWL_STYLE, (int)(value & ~WS_MAXIMIZEBOX));*/
        }

        /// <summary>
        /// Watch ModifiedFiles directory for changes, if you edit a package, you don't have to reload Mod Installer.
        /// </summary>
        public async Task WatchModifiedFilesDir()
        {
            if (!Directory.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles))
            {
                await ShowDialog(Languages.GetString(88506), Languages.GetString(48032), Languages.GetString(52086));
                Environment.Exit(0);
                return;
            }

            modifiedFilesWatcher = new FileSystemWatcher
            {
                Path = ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles,
                NotifyFilter = /*NotifyFilters.LastAccess |*/ NotifyFilters.LastWrite | NotifyFilters.FileName,
                //Filter = "*." + dirModifiedFilesExt -protoze toto proste MS neudelal pro vice pripon, hlavne ze umi *.* :facepalm:
            };
            modifiedFilesWatcher.Changed += new FileSystemEventHandler(OnModifiedFilesDirChanged);
            modifiedFilesWatcher.Created += new FileSystemEventHandler(OnModifiedFilesDirChanged);
            modifiedFilesWatcher.Deleted += new FileSystemEventHandler(OnModifiedFilesDirChanged);
            modifiedFilesWatcher.Renamed += new RenamedEventHandler(OnModifiedFilesDirChanged);
            modifiedFilesWatcher.EnableRaisingEvents = true;
        }

        /// <summary>
        /// Event handler for FileSystemWatcher.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnModifiedFilesDirChanged(object sender, FileSystemEventArgs e)
        {
            if (!e.FullPath.EndsWith(CoreClass.dirModifiedFilesPack) && !e.FullPath.EndsWith(CoreClass.dirModifiedFilesExt) && !e.FullPath.EndsWith(CoreClass.dirModifiedFilesExtBin) && !e.FullPath.EndsWith(CoreClass.dirModifiedFilesExtBf) && !e.FullPath.EndsWith(CoreClass.dirModifiedFilesExtRar) && !e.FullPath.EndsWith(CoreClass.dirModifiedFilesExtRarP) && !e.FullPath.EndsWith(CoreClass.dirModifiedFilesExt7zip) && !e.FullPath.EndsWith(CoreClass.dirModifiedFilesExtXml))
                return;

            if (modifiedFilesWatcher != null)
            {
                modifiedFilesWatcher.EnableRaisingEvents = false;
                modifiedFilesWatcher = null;

                refreshThread = new Thread(new ThreadStart(delegate ()
                {
                    Thread.Sleep(2000);
                    Logging.Write("Catched file: " + e.FullPath);

                    while (!watchModifiedFiles)
                        Thread.Sleep(2000);

                    Dispatcher.UIThread.InvokeAsync(async () =>
                    {
                        Logging.Write("Refreshing packages...");

                        headerPictureViewer.IsVisible = false;
                        headerPictureViewer.Opacity = 1;

                        LoadSettings(true);
                        await LoadPackages();
                    });
                }));
                refreshThread.Start();
            }
        }

        /// <summary>
        /// Last init of functions.
        /// </summary>
        /// <param name="wic">Wiki list.</param>
        public async Task InitWindow(ItemsControl wic)
        {
            await DetectLaunchLocation();
            await ShowLegal(false);

            OnlySaves = args["saves"] == "true";
            if (OnlySaves)
                savesButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

            OnlyScripts = args["scripts"] == "true";
            if (OnlyScripts)
                button_scripts.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

            if (args["console"] == "true")
                GetConsole();

            await SelectPatchFile(async () =>
            {
                foreach (DictionaryEntry val in args.AsEnumerable())
                {
                    string k = (string)val.Key;

                    if (k.EndsWith("." + presetExt))
                    {
                        argumentLoadPreset = k;
                    }
                    
                    if (File.Exists(k) && (k.EndsWith(CoreClass.dirModifiedFilesExt) || k.EndsWith(CoreClass.dirModifiedFilesExtBin) || k.EndsWith(CoreClass.dirModifiedFilesExtBf) || k.EndsWith(CoreClass.dirModifiedFilesExtRar) || k.EndsWith(CoreClass.dirModifiedFilesExtRarP) || k.EndsWith(CoreClass.dirModifiedFilesExt7zip) || k.EndsWith(CoreClass.dirModifiedFilesExtXml)))
                    {
                        await PackageInstall(k);
                    }
                }

                if (!OnlySaves && !OnlyScripts)
                {
                    WikiLoadPages(wic);
                    await LoadPackages();
                    LoadingTextsLoad();
                    await Updater(true, update_button);

                    RandomBackgroundVideo();
                }

                if (OnlyScripts)
                    await LoadPackages();

                // if MI was ran during game is already launched
                if (gameIsRunning)
                    gameRunsTimer.Dispose();

                if (enableDiscord)
                {
                    DiscordOwnRPC.Connect(coreClass.CurrentGame);
                    discordTimer = new Timer(_ => DiscordTimer_Tick(), null, 0, 5000);

                    /*try
                    {
                        string name = "";
                        string icon = "";

                        if (coreClass.CurrentGame == GameType.FarCry2)
                        {
                            name = "Far Cry 2";
                            icon = "fc2mi";
                        }
                        if (coreClass.CurrentGame == GameType.FarCry3)
                        {
                            name = "Far Cry 3";
                            icon = "fc3mi";
                        }
                        if (coreClass.CurrentGame == GameType.FarCry4)
                        {
                            name = "Far Cry 4";
                            icon = "fc4mi";
                        }
                        if (coreClass.CurrentGame == GameType.FarCryPrimal)
                        {
                            name = "Far Cry Primal";
                            icon = "fcpmi";
                        }
                        if (coreClass.CurrentGame == GameType.FarCry5)
                        {
                            name = "Far Cry 5";
                            icon = "fc5mi";
                        }
                        if (coreClass.CurrentGame == GameType.FarCryNewDawn)
                        {
                            name = "Far Cry New Dawn";
                            icon = "fcndmi";
                        }
                        if (coreClass.CurrentGame == GameType.FarCry6)
                        {
                            name = "Far Cry 6";
                            icon = "fc6mi";
                        }

                        handlers = new DiscordRpc.EventHandlers();
                        DiscordRpc.Initialize("830908312718934016", ref handlers, true, "");

                        presence = new DiscordRpc.RichPresence();
                        presence.details = "Game: " + name;
                        presence.startTimestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
                        presence.state = "Testing...";
                        presence.largeImageKey = icon;
                        presence.largeImageText = "Mod Installer v" + CoreClass.versionL + " for " + name;
                        DiscordRpc.UpdatePresence(presence);

                        discordTimer = new Timer(_ => DiscordTimer_Tick(), null, 0, 5000);
                    }
                    catch (Exception ex)
                    {
                        Logging.Write("Discord SDK: " + CoreClass.devNote + ex.ToString());
                    }*/

                    /*try
                    {
                        startTimestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
                        discordClient = new(830908312718934016, (UInt64)Discord.CreateFlags.NoRequireDiscord);
                        discordClient.SetLogHook(Discord.LogLevel.Debug, (level, message) =>
                        {
                            Logging.Write("Discord SDK: " + CoreClass.devNote + level + " - " + message);
                        });
                        discordTimer = new Timer(_ => DiscordTimer_Tick(), null, 0, 1000 / 60);
                    }
                    catch (Exception ex)
                    {
                        Logging.Write("Discord SDK: " + CoreClass.devNote + ex.ToString());
                    }*/
                    /*string name = "";
                    string icon = "";

                    if (CurrentGame == GameType.FarCry2)
                    {
                        name = "Far Cry 2";
                        icon = "fc2mi";
                    }
                    if (CurrentGame == GameType.FarCry3)
                    {
                        name = "Far Cry 3";
                        icon = "fc3mi";
                    }
                    if (CurrentGame == GameType.FarCry4)
                    {
                        name = "Far Cry 4";
                        icon = "fc4mi";
                    }
                    if (CurrentGame == GameType.FarCryPrimal)
                    {
                        name = "Far Cry Primal";
                        icon = "fcpmi";
                    }
                    if (CurrentGame == GameType.FarCry5)
                    {
                        name = "Far Cry 5";
                        icon = "fc5mi";
                    }
                    if (CurrentGame == GameType.FarCryNewDawn)
                    {
                        name = "Far Cry New Dawn";
                        icon = "fcndmi";
                    }
                    if (CurrentGame == GameType.FarCry6)
                    {
                        name = "Far Cry 6";
                        icon = "fc6mi";
                    }

                    discordClient = new("830908312718934016", -1, new MILogger());
                    discordClient.Initialize();
                    discordPresence = new DiscordRPC.RichPresence()
                    {
                        Details = "Game: " + name,
                        Timestamps = DiscordRPC.Timestamps.Now,
                        Buttons = new DiscordRPC.Button[] { new DiscordRPC.Button() { Label = "Visit FCModding.com", Url = "https://fcmodding.com/" } },
                        State = "Testing...",
                        Assets = new DiscordRPC.Assets()
                        {
                            LargeImageKey = icon,
                            LargeImageText = "Mod Installer v" + versionL + " for " + name
                        }
                    };
                    discordClient.SetPresence(discordPresence);
                    discordTimer = new Timer(_ => DiscordTimer_Tick(), null, 0, 5000);*/
                }
            });
        }

        //private DiscordRpc.RichPresence presence;
        //private DiscordRpc.EventHandlers handlers;

        /// <summary>
        /// Timer for update the presence.
        /// </summary>
        private void DiscordTimer_Tick()
        {
            DiscordOwnRPC.SetState(gameIsRunning ? "Playing the game" : "");

            /*if (discordUpdateCnt < 0)
            {
                discordUpdateCnt = 300;

                string name = "";
                string icon = "";

                if (coreClass.CurrentGame == GameType.FarCry2)
                {
                    name = "Far Cry 2";
                    icon = "fc2mi";
                }
                if (coreClass.CurrentGame == GameType.FarCry3)
                {
                    name = "Far Cry 3";
                    icon = "fc3mi";
                }
                if (coreClass.CurrentGame == GameType.FarCry4)
                {
                    name = "Far Cry 4";
                    icon = "fc4mi";
                }
                if (coreClass.CurrentGame == GameType.FarCryPrimal)
                {
                    name = "Far Cry Primal";
                    icon = "fcpmi";
                }
                if (coreClass.CurrentGame == GameType.FarCry5)
                {
                    name = "Far Cry 5";
                    icon = "fc5mi";
                }
                if (coreClass.CurrentGame == GameType.FarCryNewDawn)
                {
                    name = "Far Cry New Dawn";
                    icon = "fcndmi";
                }
                if (coreClass.CurrentGame == GameType.FarCry6)
                {
                    name = "Far Cry 6";
                    icon = "fc6mi";
                }

                var discordActivityManager = discordClient.GetActivityManager();
                var discordActivity = new Discord.Activity
                {
                    State = gameIsRunning ? "Playing the game" : "",
                    Details = "Game: " + name,
                    Assets =
                    {
                        LargeImage = icon,
                        LargeText = "Mod Installer v" + CoreClass.versionL + " for " + name
                    },
                    Timestamps =
                    {
                        Start = startTimestamp
                    }
                };
                discordActivityManager.UpdateActivity(discordActivity, res => { });
            }

            try
            {
                discordClient.RunCallbacks();
            }
            catch(Exception)
            {
            }

            discordUpdateCnt--;*/

            /*discordPresence.State = gameIsRunning ? "Playing the game" : "";
            discordClient.SetPresence(discordPresence);

            if (Process.GetProcessesByName("discord").Length == 0)
            {
                Logging.Write("Discord RPC: Discord Client is not running. Exiting the lib.");
                discordTimer.Dispose();
                discordClient.Dispose();
            }*/

            /*try
            {
                presence.state = gameIsRunning ? "Playing the game" : "";
                DiscordRpc.UpdatePresence(presence);
                
                //DiscordRpc.RunCallbacks();

                if (Process.GetProcessesByName("discord").Length == 0)
                {
                    Logging.Write("Discord RPC: Discord Client is not running. Exiting the lib.");
                    discordTimer.Dispose();
                    discordClient.Dispose();
                }
            }
            catch(Exception)
            {
            }*/
        }

        /// <summary>
        /// Do some things before close.
        /// </summary>
        public async Task CloseWindow()
        {
            if (OnlySaves)
                await SavesSaveSettings();
            else if (!OnlyScripts)
                await SaveSettings();

            if (enableDiscord)
            {
                discordTimer.Dispose();
                DiscordOwnRPC.Disconnect();

                /*try
                {
                    //DiscordRpc.Shutdown();
                    //discordClient.Dispose();
                }
                catch (Exception ex)
                {
                    Logging.Write("Discord SDK: " + CoreClass.devNote + ex.ToString());
                }*/
            }

            //ToastNotif.ClearAllNotifs();

            Logging.Write("Proper Mod Installer exit.");
        }

        /// <summary>
        /// Shows a message box if patch files aren't writable.
        /// </summary>
        /// <returns>true if can write</returns>
        private async Task<bool> WritePermission()
        {
            bool allowed = coreClass.WritePermissionA();

            if (!allowed)
                await ShowDialog(Languages.GetString(54002), Languages.GetString(44930), Languages.GetString(52086));

            return allowed;
        }

        /// <summary>
        /// First run of Mod Installer - select language or Settings file (if available).
        /// </summary>
        /// <param name="fric_langs"></param>
        /// <param name="fric_settings"></param>
        /// <param name="fi_settings_header"></param>
        /// <param name="mainControls"></param>
        /// <param name="firstRunControls"></param>
        /// <returns></returns>
        public bool PrepareFirstRunWindow(ItemsControl fric_langs, ItemsControl fric_settings, Label fi_settings_header, Grid mainControls, Grid firstRunControls)
        {
            string languageArg = args["language"];
            if (languageArg != null)
                currentLanguage = languageArg;

            string settingsArg = args["settings"];
            if (settingsArg != null)
                if (settingsArg.StartsWith(FCSettingsFile))
                    FCSettingsFile = settingsArg;

            if (languageArg == null || settingsArg == null)
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(ModInstallerDataCore.Helpers.BaseDir);
                FileInfo[] settingsFiles = directoryInfo.GetFiles(FCSettingsFile + "_*.xml");

                coreClass.availableLanguages = Languages.GetAllLanguages(GetConfig("Languages").Elements("language"));

                if (!File.Exists(ModInstallerDataCore.Helpers.BaseDir + FCSettingsFile + CoreClass.settingsFileExt) || settingsFiles.Length > 0)
                {
                    mainControls.IsVisible = false;
                    firstRunControls.IsVisible = true;
                    //packageDescription.Visibility = Visibility.Hidden;
                    ChangeUI(2);

                    List<ListButton> buttons = new List<ListButton>();

                    buttons.Add(new ListButton
                    {
                        ButtonContent = "Select by system",
                        ButtonID = "0",
                        ButtonOtherData = "detect",
                        ButtonState = 0,
                        ButtonStyle = "ListButton"
                    });

                    int idx = 1;
                    foreach (var lang in coreClass.availableLanguages)
                    {
                        buttons.Add(new ListButton
                        {
                            ButtonContent = lang.Name,
                            ButtonID = idx.ToString(),
                            ButtonOtherData = lang.ISO,
                            ButtonState = 0, //(lang.Key == currentLanguage || (currentLanguage == "" && lang.Key == "en")) ? 1 : 0,
                            ButtonStyle = "ListButton"
                        });

                        idx++;
                    }

                    fric_langs.ItemsSource = buttons;

                    if (settingsFiles.Length > 0)
                    {
                        availableSettings = new();
                        PrepareFirstRunWindowAddSettingsInfo(ModInstallerDataCore.Helpers.BaseDir + FCSettingsFile + CoreClass.settingsFileExt);

                        List<ListButton> buttonsSettings = new List<ListButton>();

                        buttonsSettings.Add(new ListButton
                        {
                            ButtonContent = "Default",
                            ButtonID = "0",
                            ButtonOtherData = "",
                            ButtonState = 0,
                            ButtonStyle = "ListButton"
                        });

                        idx = 1;
                        foreach (FileInfo fileInfo in settingsFiles)
                        {
                            PrepareFirstRunWindowAddSettingsInfo(fileInfo.FullName);

                            string nm = fileInfo.Name.Replace(FCSettingsFile + "_", "").Replace(CoreClass.settingsFileExt, "");

                            buttonsSettings.Add(new ListButton
                            {
                                ButtonContent = fileInfo.Name,
                                ButtonID = idx.ToString(),
                                ButtonOtherData = "_" + nm,
                                ButtonState = 0,
                                ButtonStyle = "ListButton"
                            });

                            idx++;
                        }

                        fric_settings.ItemsSource = buttonsSettings;

                        PrepareFirstRunWindowSelect(1, fric_langs, fric_settings, 0);
                    }
                    else
                    {
                        fric_settings.IsVisible = false;
                        fi_settings_header.IsVisible = false;

                        PrepareFirstRunWindowSelect(0, fric_langs, fric_settings, 0);
                    }

                    return true;
                }
            }

            PrepareFirstRunWindowContinue(mainControls, firstRunControls);
            return false;
        }

        /// <summary>
        /// Adds settings file info to list.
        /// </summary>
        /// <param name="filename"></param>
        private void PrepareFirstRunWindowAddSettingsInfo(string filename)
        {
            MIXDocument docN = MIXDocument.Load(filename);
            string selLangN = docN.Root.Element("Language").Value;

            string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern + " " + CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern;
            DateTime dt = new DateTime(File.GetLastWriteTime(filename).Ticks);

            availableSettings.Add(new()
            {
                Language = selLangN,
                Changetime = dt.ToString(sysFormat)
            });
        }

        /// <summary>
        /// Selection changed.
        /// </summary>
        /// <param name="act"></param>
        /// <param name="fric_langs"></param>
        /// <param name="fric_settings"></param>
        /// <param name="selIndx"></param>
        public void PrepareFirstRunWindowSelect(int act, ItemsControl fric_langs, ItemsControl fric_settings, int selIndx)
        {
            if (act == 0)
            {
                for (int i = 0; i < fric_langs.Items.Count; i++)
                {
                    ((ListButton)fric_langs.Items[i]).ButtonState = 0;
                }

                ((ListButton)fric_langs.Items[selIndx]).ButtonState = 1;

                currentLanguage = ((ListButton)fric_langs.Items[selIndx]).ButtonOtherData;
            }
            if (act == 1)
            {
                for (int i = 0; i < fric_settings.Items.Count; i++)
                {
                    ((ListButton)fric_settings.Items[i]).ButtonState = 0;
                }

                ((ListButton)fric_settings.Items[selIndx]).ButtonState = 1;

                FCSettingsFile = FCSettingsFileBase + ((ListButton)fric_settings.Items[selIndx]).ButtonOtherData;

                // select lang according to settings file
                for (int i = 0; i < fric_langs.Items.Count; i++)
                {
                    if (((ListButton)fric_langs.Items[i]).ButtonOtherData == availableSettings[selIndx].Language)
                        ((ListButton)fric_langs.Items[i]).ButtonState = 1;
                    else
                        ((ListButton)fric_langs.Items[i]).ButtonState = 0;
                }

                currentLanguage = availableSettings[selIndx].Language;
            }
        }

        /// <summary>
        /// Accept first run window.
        /// </summary>
        /// <param name="mainControls"></param>
        /// <param name="firstRunControls"></param>
        public void PrepareFirstRunWindowContinue(Grid mainControls, Grid firstRunControls)
        {
            // hide prepare overlay, show main overlay
            mainControls.IsVisible = true;
            firstRunControls.IsVisible = false;
            //packageDescription.Visibility = Visibility.Visible;
            packageDescription.Text = "";
            ChangeUI(0);

            //availableLanguages = new();
            availableSettings = new();

            LoadSettings(false);
        }

        /// <summary>
        /// Show info about selected lang.
        /// </summary>
        /// <param name="selected"></param>
        /// <param name="ctrl"></param>
        public void PrepareFirstRunWindowLangDesc(int selected, int ctrl)
        {
            string desc = "";

            if (selected > 0 && ctrl == 0)
            {
                desc += "[table]";
                desc += $"[tr][td width=230]Language name:[/td][td][color=::main:color::]{coreClass.availableLanguages[selected - 1].Name}[/color][/td][/tr]";
                desc += $"[tr][td]Language english name:[/td][td][color=::main:color::]{coreClass.availableLanguages[selected - 1].NameEN}[/color][/td][/tr]";
                desc += $"[tr][td]Author of the translation:[/td][td][color=::main:color::]{coreClass.availableLanguages[selected - 1].Author}[/color][/td][/tr]";
                desc += $"[tr][td]Language ISO:[/td][td][color=::main:color::]{coreClass.availableLanguages[selected - 1].ISO}[/color][/td][/tr]";
                desc += $"[tr][td]Version:[/td][td][color=::main:color::]{coreClass.availableLanguages[selected - 1].Version}[/color][/td][/tr]";
                desc += "[/table]";

                if (coreClass.availableLanguages[selected - 1].Version != versionLang)
                    desc += Environment.NewLine + Environment.NewLine + "[color=::red:color::][size=1]Outdated translation, some texts may be missing.[/size][/color]";
            }

            if (ctrl == 1)
            {
                string lang = "";
                var lInfo = coreClass.availableLanguages.Where(l => l.ISO == availableSettings[selected].Language).SingleOrDefault();
                if (lInfo != null)
                {
                    lang = lInfo.Name + " (" + lInfo.NameEN + ")";
                }

                desc += "[table]";
                desc += $"[tr][td width=230]Last change:[/td][td][color=::main:color::]{availableSettings[selected].Changetime}[/color][/td][/tr]";
                desc += $"[tr][td width=230]Language:[/td][td][color=::main:color::]{lang}[/color][/td][/tr]";
                desc += "[/table]";
            }

            ParseDescription(desc, null);
        }

        /// <summary>
        /// Exports selection state of all packages into a file.
        /// If during import a package doesn't exist and is enabled in the file, Mi show a message about it.
        /// </summary>
        /// <param name="state">True - export, False - import</param>
        /// <param name="path">File path of preset to load.</param>
        public async Task PresetImportExport(bool state, string path = "")
        {
            if (state)
            {
                FilePickerSaveOptions opts = new();
                opts.FileTypeChoices = new FilePickerFileType[] { new("Mod Installer Preset") { Patterns = new[] { "*." + presetExt } } };
                opts.SuggestedFileName = "My Preset";
                opts.Title = window.Title;

                var d = await window.StorageProvider.SaveFilePickerAsync(opts);

                if (d != null)
                {
                    MIXDocument xDocument = new MIXDocument(new MIXDeclaration("1.0", "utf-8", "yes"));
                    MIXElement root = new MIXElement("ModInstallerPreset");

                    root.Add(new MIXElement("GameType", ((int)coreClass.CurrentGame).ToString()));
                    //root.Add(new XElement("ForceNewSettings", "false"));

                    MIXElement Packagess = new MIXElement("Packages");

                    foreach (Package package in coreClass.Packages)
                    {
                        if (package.Name == CoreClass.noName) continue;
                        if (!package.Include) continue;

                        MIXElement xPkg = new MIXElement("Package");
                        xPkg.Add(new MIXAttribute("FileName", package.Internal_LoadData.FileName));

                        if (package.Options != null)
                        {
                            MIXElement optionsEl = new("Options");
                            foreach (PackageOption po in package.Options)
                            {
                                optionsEl.Add(new MIXElement("Option", po.OptionSelected.ToString(), new MIXAttribute("ID", po.OptionID)));
                            }
                            xPkg.Add(optionsEl);
                        }

                        Packagess.Add(xPkg);
                    }

                    root.Add(Packagess);
                    xDocument.AddRoot(root);

                    string aa = d.Path.LocalPath;
                    if (!aa.EndsWith(presetExt)) aa += "." + presetExt;

                    xDocument.Save(aa);

                    await ShowDialog(Languages.GetString(90175), Languages.GetString(44820, new LangRepl() { { "file", aa } }), Languages.GetString(52086));
                }
            }
            else
            {
                if (!path.EndsWith("." + presetExt))
                    return;

                if (!File.Exists(path))
                    return;

                MIXDocument xDocument = MIXDocument.Load(path);
                MIXElement root = xDocument.Element("ModInstallerPreset");

                GameType gametype = (GameType)int.Parse(root.Element("GameType").Value);

                if (gametype != coreClass.CurrentGame)
                {
                    await ShowDialog(Languages.GetString(90175), Languages.GetString(87301), Languages.GetString(52086));
                    return;
                }

                bool yes = await ShowDialog(Languages.GetString(90175), Languages.GetString(94278), Languages.GetString(39552), true, Languages.GetString(49607));

                if (yes)
                {
                    string notFound = coreClass.PresetImportRead(root);

                    UpdateList();
                    ShowConflictingPackages(true);

                    if (notFound != "")
                    {
                        await ShowDialog(Languages.GetString(90175), Languages.GetString(44830, new LangRepl() { { "list", notFound } }), Languages.GetString(52086));
                    }
                }
            }
        }

        /// <summary>
        /// Toggler for opening expand menu.
        /// </summary>
        /// <param name="expandButton"></param>
        /// <param name="ExpandMenu"></param>
        public void ExpandMenuToggle(Button expandButton, Grid ExpandMenu)
        {
            if (ExpandMenu.IsVisible == true)
            {
                expandButton.Content = "<";
                if (coreClass.CurrentGame == GameType.FarCry2) expandButton.Content = "+";
                ExpandMenu.IsVisible = false;
            }
            else
            {
                expandButton.Content = ">";
                if (coreClass.CurrentGame == GameType.FarCry2) expandButton.Content = "-";
                ExpandMenu.IsVisible = true;
            }
        }

        /// <summary>
        /// Loads version from a file and show it in TextBlock.
        /// </summary>
        /// <param name="versionText"></param>
        private void LoadVersionNumber(TextBlock versionText)
        {
            /*string versionFile = SharedFunctions.BaseDir + sharedFunctions.FCVersionFile;

            if (File.Exists(versionFile))
            {
                string version = File.ReadAllText(versionFile);
                if (version == "DEV")
                {
                    versionText.Text = version;
                }
                if (version.StartsWith("v") && version.Length == 5 && version[2] == '.')
                {
                    versionText.Text = version;
                }
                if (version.StartsWith("v") && version.Length == 7 && version[2] == '.' && version[5] == '.')
                {
                    versionText.Text = version;
                }
            }*/

            versionText.Text = "v" + CoreClass.versionL;
        }

        /// <summary>
        /// Creates names of dependencies which don't have defined Name attribute.
        /// </summary>
        public void BuildPackagesDependencies()
        {
            foreach (Package package in coreClass.Packages)
            {
                if (package.Dependencies != null)
                {
                    foreach (PackageDependency packageDependency in package.Dependencies)
                    {
                        string actStr = "";

                        if (packageDependency.Action == PackageDependency.DepAction.AND)
                            actStr = Languages.GetString(80125);

                        if (packageDependency.Action == PackageDependency.DepAction.OR)
                            actStr = Languages.GetString(98201);

                        if (packageDependency.Name == null)
                        {
                            string depName = "";

                            foreach (string depPkgFile in packageDependency.Packages)
                            {
                                Package depPkg = coreClass.Packages.Where(p => p.Internal_LoadData.FileName == depPkgFile && p.Name != CoreClass.noName).FirstOrDefault();
                                depName += (depName == "" ? "" : " [b]" + actStr + "[/b] ") + depPkg?.Name;
                            }

                            packageDependency.Name = depName;
                        }

                        if (packageDependency.Action == PackageDependency.DepAction.Optional)
                            packageDependency.Name = "[b]" + Languages.GetString(32015) + ":[/b] " + packageDependency.Name;
                    }
                }
            }
        }

        /// <summary>
        /// Operations with list of installed packages.
        /// </summary>
        /// <param name="action">Action to perform: 0-Save list, 1-Delete list, 2-Read list and show UI, 3-Hide UI</param>
        /// <param name="mainControlsMain"></param>
        /// <param name="mainControlsInstalledPkgs"></param>
        public async Task InstalledPackagesOps(int action, Grid mainControlsMain = null, Grid mainControlsInstalledPkgs = null)
        {
            string savFile = coreClass.FatPath.Replace(coreClass.FCMainModifyFile + ".fat", CoreClass.installedPkgsFile);
            //savFile = "installed.xml"; // dev

            if (!File.Exists(savFile))
                savFile = coreClass.FatPath.Replace(coreClass.FCDataPath + coreClass.FCMainModifyFile + ".fat", CoreClass.installedPkgsFile);

            if (action == 2 || action == 4)
            {
                if (!File.Exists(savFile))
                {
                    await ShowDialog(Languages.GetString(58603), Languages.GetString(23402), Languages.GetString(52086));
                    return;
                }
            }

            if (action == 0)
            {
                coreClass.InstalledPackagesOps(action);
            }

            if (action == 1)
            {
                coreClass.InstalledPackagesOps(action);
            }

            if (action == 2)
            {
                try
                {
                    installedPackagesOpened = true;

                    mainControlsMain.IsVisible = false;
                    mainControlsInstalledPkgs.IsVisible = true;

                    string list = "", listErr = "";

                    FileStream bin = new(savFile, FileMode.Open, FileAccess.Read);

                    int pkgCount = bin.ReadValueS32();
                    for (int i = 0; i < pkgCount; i++)
                    {
                        string filename = bin.ReadStringZ(Encoding.Default);
                        string name = bin.ReadStringZ(Encoding.Default);

                        bool pkgExist = coreClass.Packages.Where(p => p.Name != CoreClass.noName && p.Internal_LoadData.FileName.ToLower() == filename.ToLower()).Any();

                        string pkgStr = "<li>" + name;

                        bool optsExist = bin.ReadValueBoolean();
                        if (optsExist)
                        {
                            pkgStr += "<ul>";
                            int optionsCount = bin.ReadValueS32();
                            for (int j = 0; j < optionsCount; j++)
                            {
                                string optionID = bin.ReadStringZ(Encoding.Default);
                                int optionSelected = bin.ReadValueS32();
                                string optionName = bin.ReadStringZ(Encoding.Default);
                                string optionSel = bin.ReadStringZ(Encoding.Default);

                                pkgStr += "<li>" + optionName + ": " + optionSel + "</li>";
                            }
                            pkgStr += "</ul>";
                        }

                        pkgStr += "</li>";

                        if (pkgExist)
                        {
                            list += pkgStr;
                        }
                        else
                        {
                            listErr += pkgStr;
                        }
                    }

                    bin.Close();

                    if (listErr == "")
                        listErr = "<li>" + Languages.GetString(59701) + "</li>";

                    string output = "";

                    output += "<div style=\"margin-bottom:10px\"><span class=\"header-text\" style=\"font-size:22px;font-weight:bold\">" + Languages.GetString(97012) + "</span></div>";
                    output += "<p>" + Languages.GetString(39102) + "</p>";
                    output += "<p>" + Languages.GetString(30012) + "</p>";

                    output += "<div><span style=\"font-size:20px;color:" + mainColor + "; font-weight:bold\">" + Languages.GetString(45920) + "</span></div>";
                    output += "<ul>" + listErr + "</ul><br>";

                    output += "<div><span style=\"font-size:20px;color:" + mainColor + ";font-weight:bold\">" + Languages.GetString(86012) + "</span></div>";
                    output += "<ul>" + list + "</ul><br>";

                    string css = packageDescriptionCss.Replace("::main:color::", mainColor).Replace("::header:color::", headerColor).Replace("::text:color::", textColor).Replace("::red:color::", redColor);
                    DescriptionAreaStyle(output, css);
                }
                catch (Exception ex)
                {
                    Logging.Write("Error when reading installed packages." + CoreClass.devNote + ex.ToString());
                }

                /*string yrtyjrt = Encoding.UTF8.GetString(File.ReadAllBytes(savFile));
                string _byteOrderMarkUtf8 = Encoding.UTF8.GetString(Encoding.UTF8.GetPreamble());
                if (yrtyjrt.StartsWith(_byteOrderMarkUtf8))
                    yrtyjrt = yrtyjrt.Remove(0, _byteOrderMarkUtf8.Length);
                XDocument xDocument = XDocument.Parse(yrtyjrt);
                XElement root = xDocument.Element("ModInstallerInstalled");
                XElement Packages = root.Element("Packages");

                foreach (XElement xPkg in Packages.Elements("Package"))
                {
                    string filename = xPkg.Attribute("FileName").Value;
                    string name = xPkg.Attribute("Name").Value;
                    bool isBasePackage = xPkg.Attribute("IsBasePackage").Value == "true";
                    IEnumerable<XElement> xPkgOpts = xPkg.Element("Options")?.Elements("Option");

                    bool pkgExist = sharedFunctions.Packages.Where(p => p.Name != SharedFunctions.noName && p.Filename.ToLower() == filename.ToLower()).Any();

                    string pkgStr = "<li>" + name;

                    if (xPkgOpts != null)
                    {
                        pkgStr += "<ul>";
                        foreach (XElement xOpt in xPkgOpts)
                        {
                            pkgStr += "<li>" + xOpt.Attribute("Name").Value + ": " + xOpt.Attribute("ValName").Value + "</li>";
                        }
                        pkgStr += "</ul>";
                    }

                    pkgStr += "</li>";

                    if (pkgExist)
                    {
                        if (isBasePackage)
                            listBP += pkgStr;
                        else
                            list += pkgStr;
                    }
                    else
                    {
                        listErr += pkgStr;
                    }
                }*/
            }

            if (action == 3)
            {
                packageDescription.Text = null;
                installedPackagesOpened = false;

                mainControlsMain.IsVisible = true;
                mainControlsInstalledPkgs.IsVisible = false;
            }

            if (action == 4)
            {
                bool yes = await ShowDialog(Languages.GetString(58603), Languages.GetString(39502), Languages.GetString(39552), true, Languages.GetString(49607));
                if (yes)
                {
                    try
                    {
                        foreach (Package package in coreClass.Packages)
                        {
                            package.Include = false;
                            package.State = 0;
                        }

                        FileStream bin = new(savFile, FileMode.Open, FileAccess.Read);

                        int pkgCount = bin.ReadValueS32();
                        for (int i = 0; i < pkgCount; i++)
                        {
                            string filename = bin.ReadStringZ(Encoding.Default);
                            string name = bin.ReadStringZ(Encoding.Default);
                            //bool isBasePackage = bin.ReadValueBoolean();

                            Package pkg = coreClass.Packages.Where(p => p.Name != CoreClass.noName && p.Internal_LoadData.FileName.ToLower() == filename.ToLower()).SingleOrDefault();

                            if (pkg != null)
                            {
                                pkg.Include = true;
                                pkg.State = 1;
                            }

                            bool optsExist = bin.ReadValueBoolean();
                            if (optsExist)
                            {
                                int optionsCount = bin.ReadValueS32();
                                for (int j = 0; j < optionsCount; j++)
                                {
                                    string optionID = bin.ReadStringZ(Encoding.Default);
                                    int optionSelected = bin.ReadValueS32();
                                    string optionName = bin.ReadStringZ(Encoding.Default);
                                    string optionSel = bin.ReadStringZ(Encoding.Default);

                                    if (pkg != null)
                                        foreach (PackageOption packageOption in pkg.Options)
                                        {
                                            if (packageOption.OptionID == optionID)
                                                packageOption.OptionSelected = optionSelected;
                                        }
                                }
                            }
                        }

                        bin.Close();

                        /*string yrtyjrt = Encoding.UTF8.GetString(File.ReadAllBytes(savFile));
                        string _byteOrderMarkUtf8 = Encoding.UTF8.GetString(Encoding.UTF8.GetPreamble());
                        if (yrtyjrt.StartsWith(_byteOrderMarkUtf8))
                            yrtyjrt = yrtyjrt.Remove(0, _byteOrderMarkUtf8.Length);
                        XDocument xDocument = XDocument.Parse(yrtyjrt);
                        XElement root = xDocument.Element("ModInstallerInstalled");
                        XElement Packages = root.Element("Packages");

                        foreach (XElement xPkg in Packages.Elements("Package"))
                        {
                            string filename = xPkg.Attribute("FileName").Value;

                            Package pkg = sharedFunctions.Packages.Where(p => p.Name != SharedFunctions.noName && p.Filename.ToLower() == filename.ToLower()).SingleOrDefault();

                            if (pkg != null)
                            {
                                pkg.Include = true;
                                pkg.State = 1;

                                IEnumerable<XElement> options = xPkg.Elements("Options")?.Elements("Option");
                                foreach (XElement opt in options)
                                {
                                    string optID = opt.Attribute("ID").Value;

                                    foreach (PackageOption packageOption in pkg.Options)
                                    {
                                        if (packageOption.OptionID == optID)
                                            packageOption.OptionSelected = int.Parse(opt.Attribute("Value").Value);
                                    }
                                }
                            }
                        }*/

                        coreClass.VerifySelectedPackages();
                        UpdateList();
                        ShowConflictingPackages(true);
                    }
                    catch (Exception ex)
                    {
                        Logging.Write("Error when reading installed packages." + CoreClass.devNote + ex.ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Selects all packages sent in data param.
        /// </summary>
        /// <param name="data"></param>
        private async Task SelectDependencyPackages(string data)
        {
            bool yes = await ShowDialog(Languages.GetString(77921), Languages.GetString(60188), Languages.GetString(39552), true, Languages.GetString(49607));

            if (!yes)
                return;

            string[] linkSplitted = data.Split(';');
            string[] pkgs = linkSplitted[1].Split(',');

            foreach (string pkgS in pkgs)
            {
                string[] pkgsList = pkgS.ToLower().Split('*');

                IEnumerable<Package> selPkgs = coreClass.Packages.Where(p => p.Name != CoreClass.noName && pkgsList.Contains(p.Internal_LoadData.FileName.ToLower()));

                if (selPkgs.Any())
                {
                    bool oneEnabled = false;

                    foreach (Package package in selPkgs)
                    {
                        if (package.Include)
                            oneEnabled = true;
                    }

                    if (!oneEnabled)
                    {
                        Package pkg = selPkgs.FirstOrDefault();

                        pkg.Include = true;
                        pkg.State = 1;
                    }
                }
            }

            coreClass.VerifySelectedPackages();
            UpdateList();
            ShowConflictingPackages(true);
        }

        /// <summary>
        /// Loads and parses loading texts.
        /// </summary>
        private void LoadingTextsLoad()
        {
            string ctgp = "";
            if (coreClass.CurrentGame == GameType.FarCry2) ctgp = "2";
            if (coreClass.CurrentGame == GameType.FarCry3) ctgp = "3";
            if (coreClass.CurrentGame == GameType.FarCry4) ctgp = "4";
            if (coreClass.CurrentGame == GameType.FarCryPrimal) ctgp = "P";
            if (coreClass.CurrentGame == GameType.FarCry5) ctgp = "5";
            if (coreClass.CurrentGame == GameType.FarCryNewDawn) ctgp = "ND";
            if (coreClass.CurrentGame == GameType.FarCry6) ctgp = "6";

            int cnt = 0;

            IEnumerable<MIXElement> textsConfig = GetConfig("LoadingTexts").Element("FC" + ctgp).Elements("LoadingText");
            if (textsConfig != null)
                foreach (MIXElement textEl in textsConfig)
                {
                    string description = textEl.Value;

                    if (description == null || description == "")
                    {
                        int descriptionID = int.Parse(textEl.Attribute("stringID").Value);
                        description = Languages.GetString(descriptionID);
                    }

                    loadingTexts.Add(cnt, description);
                    cnt++;
                }
        }

        /// <summary>
        /// Randomly selects loading text.
        /// </summary>
        /// <param name="orig">If there are no loading texts, returns this variable.</param>
        /// <returns>Returns selected loading text.</returns>
        public static string LoadingTextSelect(string orig)
        {
            if (!loadingTexts.Any()) return orig;

            Random random = new();
            int rnd = random.Next(0, loadingTexts.Count);

            if (loadingTextsShown.Count == loadingTexts.Count)
                loadingTextsShown.Clear();

            while (loadingTextsShown.Contains(rnd))
                rnd = random.Next(0, loadingTexts.Count);

            loadingTextsShown.Add(rnd);
            return loadingTexts[rnd];
        }

        /// <summary>
        /// Changes background image.
        /// </summary>
        private void RandomBackground()
        {
            if (binkPlayer != null)
                return;
            
            if (coreClass.CurrentGame == GameType.FarCry2)
                return;

            string[] backgrounds = new string[] { };

            if (coreClass.CurrentGame == GameType.FarCry3)
            {
                backgrounds = new string[]
                {
                    "tx_mainmenu_fc3.jpg",
                    "tx_mainmenu_fc3.jpg",
                    "tx_mainmenu_fc3.jpg",
                    "tx_mainmenu_fc3.jpg",
                };
            }

            if (coreClass.CurrentGame == GameType.FarCry4)
            {
                backgrounds = new string[]
                {
                    "tx_mainmenu_fc4.jpg",
                    "tx_mainmenu_fc4_explore.jpg",
                    "tx_mainmenu_fc4_dlc30.jpg",
                    "tx_mainmenu_fc4_dlc90.jpg",
                };
            }

            if (coreClass.CurrentGame == GameType.FarCryPrimal)
            {
                backgrounds = new string[]
                {
                    "tx_mainmenu_fcp.jpg",
                };
            }
            if (coreClass.CurrentGame == GameType.FarCry5)
            {
                backgrounds = new string[]
                {
                    "tx_mainmenu_fc5.jpg",
                    "tx_mainmenu_fc5_john.jpg",
                    "tx_mainmenu_fc5_spreadeagle.jpg",
                    "tx_mainmenu_fc5_faith.jpg",
                    "tx_mainmenu_fc5_bliss.jpg",
                    "tx_mainmenu_fc5_prison.jpg",
                    "tx_mainmenu_fc5_jacob.jpg",
                    "tx_mainmenu_fc5_vetcenter.jpg",
                    "tx_mainmenu_fc5_wolfsden.jpg",
                    "tx_mainmenu_fc5_trippy.jpg",
                    "tx_mainmenu_fc5_dlcm.jpg",
                    "tx_mainmenu_fc5_dlcm_2.jpg",
                    "tx_mainmenu_fc5_dlcv.jpg",
                    "tx_mainmenu_fc5_dlcv_2.jpg",
                    "tx_mainmenu_fc5_dlcz.jpg"
                };
            }

            if (coreClass.CurrentGame == GameType.FarCryNewDawn)
            {
                backgrounds = new string[]
                {
                    "tx_mainmenu_fcnd.jpg",
                    "tx_mainmenu_fcnd_train.jpg",
                    "tx_mainmenu_fcnd_25.jpg",
                    "tx_mainmenu_fcnd_ch01.jpg",
                    "tx_mainmenu_fcnd_canyon_c2.jpg",
                    "tx_mainmenu_fcnd_canyon_h2.jpg",
                    "tx_mainmenu_fcnd_ch02.jpg",
                    "tx_mainmenu_fcnd_coast_c2.jpg",
                    "tx_mainmenu_fcnd_coast_c7.jpg",
                    "tx_mainmenu_fcnd_ch03.jpg",
                    "tx_mainmenu_fcnd_swamp_c2.jpg",
                    "tx_mainmenu_fcnd_swamp_c7.jpg",
                    "tx_mainmenu_fcnd_swamp_h2.jpg",
                    "tx_mainmenu_fcnd_homebase_03.jpg",
                    "tx_mainmenu_fcnd_end.jpg",
                };
            }

            if (coreClass.CurrentGame == GameType.FarCry6)
            {
                backgrounds = new string[]
                {
                    "tx_mainmenu_fc6.jpg",
                };
            }

            bool cn = false;
            if (backgroundImageID >= 100)
            {
                backgroundImageID = backgroundImageID - 100;
                cn = true;
            }

            if (backgroundImageID > backgrounds.Length - 1)
                backgroundImageID = 0;

            var bitmapImage = new Bitmap(AssetLoader.Open(new Uri("avares://" + window.GetType().Assembly.GetName().Name + "/" + coreClass.selResF + "/Resources/Backgrounds/" + backgrounds[backgroundImageID])));

            /*ObjectAnimationUsingKeyFrames anim = new();
            anim.Duration = new Duration(TimeSpan.FromSeconds(1));

            DiscreteObjectKeyFrame frame = new();
            frame.Value = bitmapImage;
            anim.KeyFrames.Add(frame);

            backgroundImage.BeginAnimation(Image.SourceProperty, anim);

            return;*/

            backgroundImage.Source = bitmapImage;

            if (cn)
                backgroundImageID = backgroundImageID + 100;
            else
                backgroundImageID++;
        }

        /// <summary>
        /// Load and play video on background. It's required to call first function RandomBackground().
        /// </summary>
        private void RandomBackgroundVideo()
        {
            /*BackgroundWorker bw = new BackgroundWorker();
            bw.DoWork += delegate (object o, DoWorkEventArgs ea)
            {
            };
            bw.RunWorkerCompleted += delegate (object o, RunWorkerCompletedEventArgs ea)
            {
                byte[] f = File.ReadAllBytes("fc_loading_opening.bik");
                binkPlayer = new BinkPlayer(window, backgroundImage);
                binkPlayer.Start(f);
            };
            bw.RunWorkerAsync();
            return;*/

#if !LINUXBUILD
            if (!coreClass.enablePackHash)
                return;

            if (!useBgVideo)
                return;

            string vf = "";
            if (coreClass.CurrentGame == GameType.FarCry4) vf = ModInstallerDataCore.Helpers.BaseDir + CoreClass.MIBinariesFolder + CoreClass.MIDataFileVFC4;
            if (coreClass.CurrentGame == GameType.FarCryPrimal) vf = ModInstallerDataCore.Helpers.BaseDir + CoreClass.MIBinariesFolder + CoreClass.MIDataFileVFCP;
            if (vf != "" && !File.Exists(vf))
                return;

            byte[] file = null;
            BackgroundWorker backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
            {
                List<string> backgrounds = new();

                if (coreClass.CurrentGame == GameType.FarCry2)
                {
                    backgrounds = new()
                    {
                        "mosquito.bik",
                    };
                }

                if (coreClass.CurrentGame == GameType.FarCry3)
                {
                    backgrounds = new()
                    {
                        "swan_30_sec_loop.bik",
                        "vaas_30_sec_wip.bik",
                        "16_9\\fc3_menu_fpp_placeholder01.bik",
                        "aa",
                    };
                }

                if (coreClass.CurrentGame == GameType.FarCry4)
                {
                    backgrounds = new()
                    {
                        "0", // tx_mainmenu_fc4
                        "1", // tx_mainmenu_fc4_explore
                        "2", // tx_mainmenu_fc4_dlc30
                        "3", // tx_mainmenu_fc4_dlc90
                    };
                }


                if (coreClass.CurrentGame == GameType.FarCryPrimal)
                {
                    backgrounds = new()
                    {
                        "0", // 
                    };
                }

                if (coreClass.CurrentGame == GameType.FarCry5)
                {
                    backgrounds = new()
                    {
                        "fc_loading_opening.bik",
                        "fc_loading_regionjohn.bik",
                        "aa", //tx_mainmenu_fc5_spreadeagle.jpg - static
                        "fc_loading_regionfaith.bik",
                        "fc_loading_specialbliss.bik",
                        "bb", // tx_mainmenu_fc5_prison.jpg - static
                        "fc_loading_regionjacob.bik",
                        "cc", // tx_mainmenu_fc5_vetcenter.jpg - static
                        "dd", // tx_mainmenu_fc5_wolfsden.jpg - static
                        "fc_loading_specialtrippy.bik",
                        "fc_loading_dlcm.bik",
                        "ee",
                        "fc_loading_dlcv.bik",
                        "ff",
                        "gg",
                    };
                }

                if (coreClass.CurrentGame == GameType.FarCryNewDawn)
                {
                    backgrounds = new()
                    {
                        "fc_loading_opening.bik",
                        "loading_playgo_trainwreck.bik",
                        "loading_mission_25.bik",
                        "loading_chapter01_homebase.bik",
                        "loading_expedition_canyon_c2.bik",
                        "loading_expedition_canyon_h2.bik",
                        "loading_chapter02_neweden.bik",
                        "loading_expedition_coast_c2.bik",
                        "loading_expedition_coast_c7.bik",
                        "loading_chapter03_highwaymen.bik",
                        "loading_expedition_swamp_c2.bik",
                        "loading_expedition_swamp_c7.bik",
                        "loading_expedition_swamp_h2.bik",
                        "loading_homebase_03.bik",
                        "loading_chapterend_openworld.bik",
                    };
                }

                if (coreClass.CurrentGame == GameType.FarCry6)
                {
                    backgrounds = new()
                    {
                        "darkui_newbg_apr29.bik",
                        //{ "ui_titlescreen_bg.bik", 0 },
                    };
                }

                int selector = backgroundImageID - 1;

                if (selector >= 100)
                    selector = selector - 100;

                if (selector > backgrounds.Count - 1)
                    selector = 0;

                string vid = backgrounds[selector];

                if (vid.Length != 2)
                {
                    if (coreClass.CurrentGame == GameType.FarCry4 || coreClass.CurrentGame == GameType.FarCryPrimal)
                    {
                        var fData = File.Open(vf, FileMode.Open, FileAccess.Read);
                        fData.Seek(int.Parse(vid) * (sizeof(int) * 2), SeekOrigin.Begin);
                        int pos = fData.ReadValueS32();
                        int len = fData.ReadValueS32();
                        fData.Seek(pos, SeekOrigin.Begin);
                        file = fData.ReadBytes(len);
                        fData.Close();
                    }
                    else
                    {
                        string fat = "worlds\\installpkg.fat";
                        if (coreClass.CurrentGame == GameType.FarCry3 || coreClass.CurrentGame == GameType.FarCry2) fat = "common.fat";
                        if (coreClass.CurrentGame == GameType.FarCry5 && selector == 10) fat = "downloadcontent\\dlc_mars\\dlc_mars.fat";
                        if (coreClass.CurrentGame == GameType.FarCry5 && selector == 12) fat = "downloadcontent\\dlc_vietnam\\dlc_vietnam.fat";

                        string v = "";
                        if (coreClass.CurrentGame == GameType.FarCry3 || coreClass.CurrentGame == GameType.FarCry5 || coreClass.CurrentGame == GameType.FarCryNewDawn) v = "ui\\singleplayer\\video\\" + vid;
                        if (coreClass.CurrentGame == GameType.FarCry6) v = "ui\\singleplayer\\video\\title_screens\\" + vid;
                        if (coreClass.CurrentGame == GameType.FarCry2) v = "ui\\video\\" + vid;

                        file = coreClass.GetFileFromDat(coreClass.FatPath.Replace(coreClass.FCMainModifyFile + ".fat", fat), v);
                        //File.WriteAllBytes("a.bik", file);
                    }
                }
            };
            backgroundWorker.RunWorkerCompleted += delegate (object o, RunWorkerCompletedEventArgs ea)
            {
                if (file != null)
                {
                    //if (CurrentGame == GameType.FarCryNewDawn) backgroundImage.Height = 810;
                    //if (CurrentGame == GameType.FarCry6) backgroundImage.Opacity = 0.5;

                    // bink bg
                    binkPlayer = new BinkPlayer(backgroundImage);
                    
                    if (coreClass.CurrentGame == GameType.FarCry2) binkPlayer.WaitAfterLoop = 30;

                    binkPlayer.Start(file);
                }
            };
            backgroundWorker.RunWorkerAsync();
#endif
        }

        private async Task ShowLegal(bool clear)
        {
            return;
        }

        /// <summary>
        /// Show the systemic menu.
        /// </summary>
        public static void ShowSystemicMenu(Window wnd, bool isFullscreen, Point pos)
        {
            /*var mousePos = wnd.PointToScreen(pos);
            IntPtr hWnd = window.TryGetPlatformHandle().Handle;
            //RECT pos;
            //GetWindowRect(hWnd, out pos);
            IntPtr hMenu = GetSystemMenu(hWnd, false);
            RemoveMenu(hMenu, 0xF030, 0x00000000);
            RemoveMenu(hMenu, 0xF120, 0x00000000);
            if (isFullscreen) RemoveMenu(hMenu, 0xF020, 0x00000000);
            int cmd = TrackPopupMenu(hMenu, 0x100, (int)mousePos.X, (int)mousePos.Y, 0, hWnd, IntPtr.Zero);
            if (cmd > 0) SendMessage(hWnd, 0x112, (IntPtr)cmd, IntPtr.Zero);*/
        }

        /// <summary>
        /// Loads mask picture to variable for using in HtmlPanel.
        /// </summary>
        /// <param name="path"></param>
        private void LoadHeaderPicOpacityMask(string path)
        {
            var img = new Bitmap(AssetLoader.Open(new Uri("avares://" + window.GetType().Assembly.GetName().Name + "/" + coreClass.selResF + "/Resources/Textures/" + path)));

            headerPictureOpacityMask = new ImageBrush();
            headerPictureOpacityMask.Source = img;
            headerPictureOpacityMask.Stretch = Stretch.Fill;
        }

        public static void StartupWndLang()
        {
            Logging.Write("Getting selected language from settings files...");

            foreach (var sett in CoreClass.settingsFiles)
            {
                if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + sett + CoreClass.settingsFileExt))
                {
                    MIXDocument doc = MIXDocument.Load(ModInstallerDataCore.Helpers.BaseDir + sett + CoreClass.settingsFileExt);
                    MIXElement root = doc.Element("Settings");
                    string cl = root.Element("Language")?.Value.ToLowerInvariant();

                    Languages.LoadLanguage(GetConfig("Languages").Elements("language"), ref cl);

                    Logging.Write("Getting selected language done - " + cl + ".");
                    return;
                }
            }

            string s = "en";
            Languages.LoadLanguage(GetConfig("Languages").Elements("language"), ref s);

            Logging.Write("No selected language, no settings files.");
        }

        public async Task HandlePkgSelect(object sender, bool isDoubleClick)
        {
            var btn = sender as Button;
            string tg = (string)btn.Tag;

            if (tg.StartsWith("category-"))
            {
                await ListItemCategory(int.Parse(tg.Replace("category-", "")));
                return;
            }

            bool isNumeric = int.TryParse(tg, out int tag);
            if (!isNumeric) return;
            
            if ((Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt)) && !isDoubleClick)
            {
                await UnpackPkgFromBin(tag);
                return;
            }

            await ListItemSelect(tag);
        }

        private async Task UnpackPkgFromBin(int packageIndex)
        {
            Package pkg = coreClass.Packages[packageIndex];

            Logging.Write("User called unpack for " + pkg.Internal_LoadData.FileName);

            bool create = await ShowDialog("UNPACK PACKAGE", "Do you want to unpack selected package \"" + pkg.Name + "\"?\nThe package will be placed in \"" + coreClass.FCModifiedFiles + "\" as \"" + pkg.Internal_LoadData.FileName + "\".", Languages.GetString(39552), true, Languages.GetString(49607));
            if (create)
            {
                Logging.Write("Unpacking " + pkg.Internal_LoadData.FileName + "...");

                if (!pkg.Internal_LoadData.IsStream)
                {
                    Logging.Write(pkg.Internal_LoadData.FileName + " is not part of a modpack.");
                    await ShowDialog("UNPACK PACKAGE", "Selected package \"" + pkg.Name + "\" is not part of a modpack.", Languages.GetString(52086));
                    return;
                }

                string outFile = ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + pkg.Internal_LoadData.FileName;

                if (File.Exists(outFile))
                {
                    Logging.Write(pkg.Internal_LoadData.FileName + " already exists.");
                    bool ov = await ShowDialog("UNPACK PACKAGE", "Package \"" + pkg.Name + "\" already exists, overwrite?", Languages.GetString(39552), true, Languages.GetString(49607));
                    if (ov)
                        File.Delete(outFile);
                    else
                        return;
                }

                using PackageFileStream f = new(ModInstallerDataCore.Helpers.BaseDir + pkg.Internal_LoadData.ParentObject, pkg.Internal_LoadData.StreamOffset, pkg.Internal_LoadData.StreamOffset + pkg.Internal_LoadData.StreamSize);
                using FileStream ff = File.Open(outFile, FileMode.OpenOrCreate);

                int readCount;
                byte[] buffer = new byte[1048576];
                while ((readCount = f.Read(buffer, 0, 1048576)) != 0)
                {
                    ff.Write(buffer, 0, readCount);
                }

                f.Close();
                ff.Close();

                Logging.Write("Done " + pkg.Internal_LoadData.FileName + ". Processing ParentDir...");

                void fu(Stream stream)
                {
                    List<string> lines = new();
                    var reader = new StreamReader(stream, Encoding.UTF8);
                    string l;
                    while ((l = reader.ReadLine()) != null)
                    {
                        if (!l.Contains("<ParentDir>") && !l.Contains("</ParentDir>"))
                        {
                            string nll = l;
                            //foreach (var infoRootVersion in CoreClass.infoRootVersions)
                            //    nll = nll.Replace("_" + infoRootVersion, "");
                            lines.Add(nll);
                        }
                    }

                    stream.SetLength(0);

                    StreamWriter sw = new StreamWriter(stream, Encoding.UTF8);
                    foreach (string line in lines)
                        sw.WriteLine(line);

                    sw.Close();
                }

                if (outFile.EndsWith(".a3"))
                {
                    ZipArchive zip = ZipFile.Open(outFile, ZipArchiveMode.Update);

                    IEnumerable<ZipArchiveEntry> infos = zip.Entries.Where(a =>
                        a.Name.ToLowerInvariant() == "info.xml" ||
                        a.Name.ToLowerInvariant() == "info_replace.xml" ||
                        a.Name.ToLowerInvariant() == "info_binary.xml" ||
                        a.Name.ToLowerInvariant() == "info_script.xml"
                    );

                    foreach (ZipArchiveEntry selInfo in infos)
                    {
                        if (selInfo != null)
                        {
                            Stream stream = selInfo.Open();
                            fu(stream);
                        }
                    }

                    zip.Dispose();
                }
                else if (outFile.EndsWith(".a2"))
                {
                    fu(File.Open(outFile, FileMode.Open));
                }
                else
                {
                    Logging.Write(pkg.Internal_LoadData.FileName + " can't be processed for ParentDir.");
                    await ShowDialog("UNPACK PACKAGE", "Package \"" + pkg.Name + "\" can't be processed for removing ParentDir. Please do it manually.", Languages.GetString(52086));
                    return;
                }

                Logging.Write("Unpacking of " + pkg.Internal_LoadData.FileName + " finished.");
            }
        }

        //****************************************************************************************************************************************

        /// <summary>
        /// Checks and update packages and Mod Installer exe file.
        /// </summary>
        /// <param name="onlyInform">true - only checks if updates are available</param>
        /// <param name="updBtn"></param>
        public async Task Updater(bool onlyInform, Button updBtn)
        {
        }

        //****************************************************************************************************************************************

        /// <summary>
        /// Toggle wiki pages visibility.
        /// </summary>
        /// <param name="open">Open wiki?</param>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="wikiControls">Controls of wiki UI.</param>
        public void WikiToggle(bool open, Grid mainControls, Grid wikiControls)
        {
            UIHelpDescriptions("");
            if (open)
            {
                if (coreClass.CurrentGame == GameType.FarCry6)
                {
                    packageDescription.Height = 690;
                    packageDescription.Margin = new Thickness(0, 100, 27, 0);
                }
                else
                {
                    packageDescription.Height = 660;
                    packageDescription.Margin = new Thickness(0, 100, 27, 0);
                }

                mainControls.IsVisible = false;
                wikiControls.IsVisible = true;
            }
            else
            {
                ChangeUI(0);
                mainControls.IsVisible = true;
                wikiControls.IsVisible = false;
            }
        }

        /// <summary>
        /// Load wiki pages from archive.
        /// </summary>
        /// <param name="wic">List control of wiki pages.</param>
        public void WikiLoadPages(ItemsControl wic)
        {
            Logging.Write("Loading wiki pages...");

            List<ListButton> buttons = new List<ListButton>();

            IEnumerable<MIXElement> wikiConfig = GetConfig("Wiki").Elements("WikiPage");
            if (wikiConfig != null)
            {
                wikiPages = new Dictionary<int, string>();

                if (wikiConfig.Count() > 0)
                {
                    foreach (MIXElement wikiPage in wikiConfig)
                    {
                        string id = wikiPage.Attribute("id").Value;
                        string description = wikiPage.Value;

                        if (description == null || description == "")
                        {
                            int descriptionID = int.Parse(wikiPage.Attribute("descriptionStringID").Value);
                            description = Languages.GetString(descriptionID);
                        }

                        string[] desc = description.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

                        string name = desc[0];
                        desc[0] = "";

                        for (int a = 0; a < desc.Length; a++)
                        {
                            desc[a] = desc[a].Trim();
                        }
                        description = string.Join("\n", desc);

                        string pckName = "[mainheader]" + name + "[/mainheader]";

                        wikiPages.Add(int.Parse(id), pckName + description);

                        buttons.Add(new ListButton
                        {
                            ButtonContent = name,
                            ButtonID = id,
                            ButtonState = 0,
                            ButtonStyle = "ListButton"
                        });
                    }
                }
            }

            wic.ItemsSource = buttons;
            
            Logging.Write("Wiki pages loaded.");
        }

        /// <summary>
        /// Parses description of wiki page.
        /// </summary>
        /// <param name="btn">Selected wiki page in the list.</param>
        public void WikiParseDescription(Button btn)
        {
            bool isNumeric = int.TryParse(btn.Tag as string, out int tag);
            if (!isNumeric) return;

            string wikiDesc = wikiPages[tag];

            if (wikiDesc.Contains("[credits]"))
                wikiDesc = wikiDesc.Replace("[credits]", Credits.ReturnBBCredits(coreClass.CurrentGame, CoreClass.version, coreClass.availableLanguages, coreClass.Packages));

            ParseDescription(wikiDesc, null);
        }

        //****************************************************************************************************************************************

        /// <summary>
        /// Toggle scripts page visibility.
        /// </summary>
        public void ScriptsToggle(Grid scriptsControls, Grid mainControlsMain)
        {
            Logging.Write("Script menu toggle...");

            UIHelpDescriptions("");
            if (!showOnlyScriptPackages)
            {
                scriptsControls.IsVisible = true;
                mainControlsMain.IsVisible = false;
                showOnlyScriptPackages = true;

                string gameBaseDir = coreClass.FatPath.Replace(coreClass.FCDataPath + coreClass.FCMainModifyFile + ".fat", "");
                string scrFile = gameBaseDir + "script.lua";

                if (File.Exists(scrFile))
                {
                    MD5 md5 = MD5.Create();
                    string hash = md5.ComputeHash(File.ReadAllBytes(scrFile)).ByteArrayToHexViaLookup32().ToLowerInvariant();

                    foreach (Package p in coreClass.Packages)
                        if (p.IsScriptPackage)
                        {
                            p.Include = false;

                            if (p.ScriptFiles.Any(a => a.Hash.Contains(hash)))
                                p.Include = true;

                            p.State = p.Include ? 1 : 0;
                            //((ListButton)ic.Items[p.ListItemIndex]).ButtonState = p.State;
                        }
                }
            }
            else
            {
                scriptsControls.IsVisible = false;
                mainControlsMain.IsVisible = true;
                showOnlyScriptPackages = false;
            }
            UpdateList();

            Logging.Write("Script menu toggle finished.");
        }

        /// <summary>
        /// Installs a script from input package.
        /// </summary>
        /// <param name="pkg">Source package.</param>
        private async Task ScriptsInstall(Package pkg)
        {
            Logging.Write("Script installing...");

            try
            {
                string gameBaseDir = coreClass.FatPath.Replace(coreClass.FCDataPath + coreClass.FCMainModifyFile + ".fat", "");
                string scrFile = gameBaseDir + (coreClass.CurrentGame == GameType.FarCry4 ? "bin" + CoreClass.DS : "") + "script.lua";
                string bakFile = scrFile + CoreClass.fatBakExt;

                if (!File.Exists(coreClass.FatPath))
                {
                    await ShowDialog(Languages.GetString(45642), Languages.GetString(17749, new LangRepl() { { "type", coreClass.FCVer }, { "exefile", coreClass.FCExe } }), Languages.GetString(52086));
                    return;
                }

                bool installed = false;

                string savFile = coreClass.FatPath.Replace(coreClass.FCDataPath + coreClass.FCMainModifyFile + ".fat", CoreClass.installedPkgsFile);
                if (File.Exists(savFile))
                {
                    FileStream bin = new(savFile, FileMode.Open, FileAccess.Read);
                    int pkgCount = bin.ReadValueS32();
                    for (int i = 0; i < pkgCount; i++)
                    {
                        string filename = bin.ReadStringZ(Encoding.Default);

                        if (filename == "Script Loader.a3")
                        {
                            installed = true;
                            break;
                        }

                        string name = bin.ReadStringZ(Encoding.Default);
                        bool optsExist = bin.ReadValueBoolean();
                        if (optsExist)
                        {
                            int optionsCount = bin.ReadValueS32();
                            for (int j = 0; j < optionsCount; j++)
                            {
                                bin.ReadStringZ(Encoding.Default);
                                bin.ReadValueS32();
                                bin.ReadStringZ(Encoding.Default);
                                bin.ReadStringZ(Encoding.Default);
                            }
                        }
                    }
                    bin.Close();
                }

                if (!installed)
                {
                    await ShowDialog(Languages.GetString(45642), Languages.GetString(64588), Languages.GetString(52086));
                    return;
                }

                foreach (PackageScriptFile psf in pkg.ScriptFiles)
                {
                    if (pkg.OptionForFileExist && psf.OptionVal != null) // double check required, bcs of 'not equals' below
                        if (!pkg.OptionConditions(psf.OptionID, psf.OptionVal, psf.OptionValIndx))
                            continue;

                    PackageArchive archive = PackageArchive.LoadArchive(pkg.Internal_LoadData);
                    PackageArchiveEntry zipEntry = archive.Entries.Where(e => e.Name.ToLowerInvariant() == psf.Source).SingleOrDefault();
                    MemoryStream ms = new();
                    zipEntry.Open().CopyTo(ms);
                    byte[] sFileBytes = ms.ToArray();
                    archive.Dispose();

                    if (pkg.Options != null)
                        foreach (var opts in pkg.Options)
                        {
                            foreach (var optVals in opts.OptionValues)
                            {
                                for (int i = 0; i < optVals.Count; i++)
                                {
                                    string optVarName = CoreClass.optionReplaceVar + (opts.OptionID != "0" ? opts.OptionID + "**" : "") + (i > 0 ? i.ToString() + "**" : "");
                                    sFileBytes = ModInstallerDataCore.Helpers.ReplaceBytes(sFileBytes, Encoding.ASCII.GetBytes(optVarName), Encoding.ASCII.GetBytes(opts.OptionValues[opts.OptionSelected][i]));
                                }
                            }
                        }

                    //if (File.Exists(scrFile) && !File.Exists(bakFile))
                    //    File.Move(scrFile, bakFile);

                    if (File.Exists(scrFile))
                        File.Delete(scrFile);

                    File.WriteAllBytes(scrFile, sFileBytes);

                    foreach (Package p in coreClass.Packages)
                        if (p.IsScriptPackage)
                        {
                            p.Include = false;

                            if (p.ID == pkg.ID)
                                p.Include = true;

                            p.State = p.Include ? 1 : 0;
                            //((ListButton)ic.Items[p.ListItemIndex]).ButtonState = p.State;
                            var b = ic.Items.Where(a => ((ListButton)a).ButtonID == p.ID.ToString());
                            foreach (var c in b)
                                ((ListButton)c).ButtonState = p.State;
                        }

                    await ShowDialog(Languages.GetString(45642), Languages.GetString(97242), Languages.GetString(52086));

                    Logging.Write("Script installation finished.");

                    return;
                }
            }
            catch (Exception ex)
            {
                Logging.Write("Can't write script to game dir!" + CoreClass.devNote + ex.ToString());

                await ShowDialog(Languages.GetString(45642), Languages.GetString(54764), Languages.GetString(52086));
            }
        }

        //****************************************************************************************************************************************

        /// <summary>
        /// Toggle saves visibility.
        /// </summary>
        /// <param name="open">Open saves?</param>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="savesControls">Controls of saves UI.</param>
        /// <param name="savesList">List control of saves.</param>
        /// <param name="lastSave">TextBlock with info about last selected save slot.</param>
        /// <param name="profilePathB">Select button.</param>
        public async Task SavesToggle(bool open, Grid mainControls, Grid savesControls, ItemsControl savesList, TextBlock lastSave, Button profilePathB)
        {
            if (OnlySaves)
            {
                if (coreClass.CurrentGame == GameType.FarCry2) langEntryHeader.Text = Languages.GetString(83235);
                if (coreClass.CurrentGame == GameType.FarCry3) langEntryHeader.Text = Languages.GetString(50560);
                if (coreClass.CurrentGame == GameType.FarCry4) langEntryHeader.Text = Languages.GetString(56855).ToUpper();
                if (coreClass.CurrentGame == GameType.FarCryPrimal) langEntryHeader.Text = Languages.GetString(35465).ToUpper();
                if (coreClass.CurrentGame == GameType.FarCry5) langEntryHeader.Text = Languages.GetString(26855);
                if (coreClass.CurrentGame == GameType.FarCryNewDawn) langEntryHeader.Text = Languages.GetString(82338);
                if (coreClass.CurrentGame == GameType.FarCry6) langEntryHeader.Text = Languages.GetString(86523).ToUpper();
            }

            UIHelpDescriptions("");
            if (open)
            {
                mainControls.IsVisible = false;
                savesControls.IsVisible = true;
                watchModifiedFiles = false;

                await SavesLoadArchive(savesList);
                lastSave.Text = savesLastSlot;
                //profilePathB.Content = profilePath;

#if !LINUXBUILD
                if (profilePath == "" || !Directory.Exists(profilePath))
                {
                    try
                    {
                        Logging.Write("Trying to find the profile path via Uplay registry keys...");

                        RegistryKey key = Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\Ubisoft\\Launcher");
                        if (key != null)
                        {
                            object regData = key.GetValue("InstallDir");
                            if (regData != null)
                            {
                                string installDir = regData as string;
                                installDir = installDir.Replace("/", "\\") + "savegames\\";

                                if (Directory.Exists(installDir))
                                {
                                    var directories = Directory.GetDirectories(installDir);
                                    if (directories.Length > 0)
                                    {
                                        string gameID = coreClass.FindAndGetGameID();
                                        profilePath = directories[0] + "\\" + gameID + "\\";

                                        if (gameID != "bad" && Directory.Exists(profilePath))
                                        {
                                            Logging.Write("Got profile path from Uplay registry key.");
                                        }
                                        else
                                            profilePath = "";

                                        /*platformType = "";

                                        if (
                                            Directory.Exists(profilePath + CoreClass.GetLauncherGameID(coreClass.CurrentGame, "uplay")) ||
                                            Directory.Exists(profilePath + CoreClass.GetLauncherGameID(coreClass.CurrentGame, "uplay_ru"))
                                        )
                                        {
                                            platformType = "uplay";
                                        }

                                        if (Directory.Exists(profilePath + CoreClass.GetLauncherGameID(coreClass.CurrentGame, "steam")))
                                        {
                                            platformType = "steam";
                                        }

                                        if (platformType != "")
                                            Logging.Write("Got profile path from Uplay registry key.");
                                        else
                                            profilePath = "";*/

                                        await SavesSaveSettings();
                                    }
                                }
                                else
                                    profilePath = "";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logging.Write(CoreClass.devNote + ex.ToString());
                    }
                }
#endif
            }
            else
            {
                mainControls.IsVisible = true;
                savesControls.IsVisible = false;
                watchModifiedFiles = true;

                await SavesSaveSettings();

                saves.Clear();
            }
        }

        /// <summary>
        /// Parses description of save.
        /// </summary>
        /// <param name="btn">Selected save in the list.</param>
        public void SavesParseDescription(long btn)
        {
            string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern + " " + CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern;

            string saveDesc = "";
            saveDesc += "[mainheader]" + saves[btn].Name + "[/mainheader]" + Environment.NewLine;
            saveDesc += "[size=1][b][color=::main:color::]" + Languages.GetString(10221) + "[/color][/b][/size]" + Environment.NewLine;
            saveDesc += Languages.GetString(44856) + Environment.NewLine + Environment.NewLine;

            saveDesc += "[table]";
            saveDesc += $"[tr][td][color=::main:color::]{Languages.GetString(10223)}[/color][/td][td][color=::main:color::]{Languages.GetString(10455)}[/color][/td][td][color=::main:color::]{Languages.GetString(15630)}[/color][/td][/tr]";
            for (int i = 0; i < saves[btn].Files.Count; i++)
            {
                DateTime dt = new DateTime(long.Parse(saves[btn].Times[i]));
                saveDesc += $"[tr][td]{saves[btn].Files[i]}[/td][td]{dt.ToString(sysFormat)}[/td][td]{saves[btn].Sizes[i]} kB[/td][/tr]";
            }
            saveDesc += "[/table]";

            ParseDescription(saveDesc, null);
        }

        /// <summary>
        /// Load saves from archive.
        /// </summary>
        /// <param name="savesList">List control of saves.</param>
        private async Task SavesLoadArchive(ItemsControl savesList)
        {
            Logging.Write("Loading saves...");

            bool usesOld = false;

            saves = new();

            SavesCreateArchive(FCSavesFile);

            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + FCSavesFile))
            {
                await ShowDialogLoading(Languages.GetString(47110), Languages.GetString(44001));

                BackgroundWorker backgroundWorker = new BackgroundWorker();
                backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
                {
                    ZipArchive archive = ZipFile.Open(ModInstallerDataCore.Helpers.BaseDir + FCSavesFile, ZipArchiveMode.Update);

                    ZipArchiveEntry info = archive.Entries.Where(a => a.FullName.ToLowerInvariant() == "saves.xml").SingleOrDefault();

                    if (info != null)
                    {
                        Stream stream = info.Open();
                        MIXDocument doc = MIXDocument.Load(stream);
                        stream.Close();

                        MIXElement root = doc.Element("ModInstallerSaves");

                        IEnumerable<MIXElement> savesE = root.Elements("Save");
                        if (savesE.Any())
                        {
                            long ind = DateTime.Now.Ticks;
                            savesE = savesE.Reverse();
                            foreach (MIXElement save in savesE)
                            {
                                SavesEntry entry = new();
                                entry.Files = new();
                                entry.Times = new();
                                entry.Sizes = new();
                                entry.IDs = new();

                                // for compatibilty with older
                                if (save.Element("Item") == null && save.Attribute("name") != null)
                                {
                                    string name = save.Attribute("name").Value;
                                    string fname1 = save.Attribute("file1").Value;
                                    string fname2 = save.Attribute("file2").Value;

                                    long len1 = archive.Entries.Where(e => e.Name == fname1).SingleOrDefault().Length;
                                    long len2 = archive.Entries.Where(e => e.Name == fname2).SingleOrDefault().Length;

                                    entry.Name = name;
                                    entry.Index = ind;
                                    entry.Files.Add(savesSFiles[(int)coreClass.CurrentGame][0]);
                                    entry.Files.Add(savesSFiles[(int)coreClass.CurrentGame][1]);
                                    entry.Times.Add(save.Attribute("changeTime1").Value);
                                    entry.Times.Add(save.Attribute("changeTime2").Value);
                                    entry.Sizes.Add(ModInstallerDataCore.Helpers.ShowSizekB(len1));
                                    entry.Sizes.Add(ModInstallerDataCore.Helpers.ShowSizekB(len2));
                                    entry.IDs.Add(fname1);
                                    entry.IDs.Add(fname2);

                                    usesOld = true;
                                }
                                else
                                {
                                    entry.Name = save.Attribute("Name").Value;
                                    entry.Index = long.Parse(save.Attribute("Index").Value);

                                    IEnumerable<MIXElement> itemsXml = save.Elements("Item");
                                    foreach (MIXElement item in itemsXml)
                                    {
                                        string itemId = item.Attribute("ID").Value;

                                        long itemSize = archive.Entries.Where(e => e.Name == itemId).SingleOrDefault().Length;

                                        entry.Files.Add(item.Attribute("Name").Value);
                                        entry.Times.Add(item.Attribute("Time").Value);
                                        entry.Sizes.Add(ModInstallerDataCore.Helpers.ShowSizekB(itemSize));
                                        entry.IDs.Add(itemId);
                                    }
                                }

                                saves.Add(entry.Index, entry);
                                ind++;
                            }
                        }

                        if (usesOld)
                        {
                            root.Elements().Remove();

                            foreach (KeyValuePair<long, SavesEntry> savesEntry in saves)
                            {
                                MIXElement saveRoot = new("Save");
                                saveRoot.Add(new MIXAttribute("Name", savesEntry.Value.Name));
                                saveRoot.Add(new MIXAttribute("Index", savesEntry.Value.Index));
                                for (int i = 0; i < savesEntry.Value.Files.Count; i++)
                                {
                                    MIXElement item = new("Item");
                                    item.Add(new MIXAttribute("Name", savesEntry.Value.Files[i]));
                                    item.Add(new MIXAttribute("Time", savesEntry.Value.Times[i]));
                                    item.Add(new MIXAttribute("ID", savesEntry.Value.IDs[i]));
                                    saveRoot.Add(item);
                                }
                                root.Add(saveRoot);
                            }

                            info.Delete();

                            ZipArchiveEntry newXml = archive.CreateEntry("saves.xml");
                            Stream saveStream = newXml.Open();
                            doc.Save(saveStream);
                        }
                    }

                    //saves = saves.ToDictionary(x => x.Value, x => x.Key);

                    archive.Dispose();
                };
                backgroundWorker.RunWorkerCompleted += async delegate (object o, RunWorkerCompletedEventArgs ea)
                {
                    List<ListButton> buttons = new List<ListButton>();

                    foreach (KeyValuePair<long, SavesEntry> savesEntry in saves)
                    {
                        buttons.Add(new ListButton
                        {
                            ButtonContent = savesEntry.Value.Name,
                            ButtonID = savesEntry.Value.Index.ToString(),
                            ButtonState = 0,
                            ButtonStyle = "ListButton"
                        });
                    }

                    await HideDialog();

                    savesList.ItemsSource = buttons;
                    Logging.Write("Saves loaded.");
                };
                backgroundWorker.RunWorkerAsync();
            }
        }

        private static void SavesCreateArchive(string savesFileB)
        {
            if (!File.Exists(ModInstallerDataCore.Helpers.BaseDir + savesFileB))
            {
                ZipArchive archive = ZipFile.Open(ModInstallerDataCore.Helpers.BaseDir + savesFileB, ZipArchiveMode.Create);

                MIXDocument doc = new MIXDocument();

                MIXElement root = new MIXElement("ModInstallerSaves");
                doc.AddRoot(root);

                ZipArchiveEntry newXml = archive.CreateEntry("saves.xml");
                Stream stream = newXml.Open();
                doc.Save(stream);

                archive.Dispose();

                Logging.Write("Created empty archive for savegames.");
            }
        }

        /// <summary>
        /// Shows a dialog for select profile path.
        /// </summary>
        /// <param name="profilePathB">Select button.</param>
        public async Task SelectProfilePath(Button profilePathB)
        {
            FolderPickerOpenOptions opts = new();
            opts.AllowMultiple = false;
            opts.Title = Languages.GetString(22450);

            if (Directory.Exists(profilePath))
            {
                IStorageFolder? folder = await window.StorageProvider.TryGetFolderFromPathAsync(Directory.GetParent(profilePath)?.FullName);
                opts.SuggestedStartLocation = folder;
            }

            var d = await window.StorageProvider.OpenFolderPickerAsync(opts);

            if (d != null && d.Count > 0)
            {
                string path = d[0].Path.LocalPath + CoreClass.DS;

                /*if (coreClass.CurrentGame != GameType.FarCry2)
                {
                    bool yes = await ShowDialog(Languages.GetString(a98501), Languages.GetString(a77410), Languages.GetString(a99745), true, Languages.GetString(a20013));
                    if (yes)
                    {
                        platformType = "uplay";
                    }
                    else
                    {
                        platformType = "steam";
                    }
                }
                else
                    platformType = "steam";*/

                string gameID = coreClass.FindAndGetGameID();
                if (gameID != "linux")
                    path += gameID + CoreClass.DS;

                Logging.Write("Saves path " + path);

                profilePath = path;

                if (await SavesVerifyPath(path) && gameID != "bad")
                {
                    //profilePathB.Content = path;
                    profilePath = path;
                    await SavesSaveSettings();
                }
                else
                    await SelectProfilePath(profilePathB);
            }
        }

        /// <summary>
        /// Verify profile path.
        /// </summary>
        /// <param name="pth">Path to check.</param>
        /// <returns>true is it is correct.</returns>
        private async Task<bool> SavesVerifyPath(string pth)
        {
            /*if (coreClass.CurrentGame == GameType.FarCry2)
            {
                string pthGm = profilePath + "GamerProfile.xml";

                if (!File.Exists(pthGm))
                {
                    Logging.Write("Incorrect saves path " + pth);
                    await ShowDialog(Languages.GetString(a42004), Languages.GetString(a77896), Languages.GetString(a52086));
                    return false;
                }
                return true;
            }
            else*/
            {
                /*string pthGm = profilePath + CoreClass.GetLauncherGameID(coreClass.CurrentGame, platformType);

                if (!Directory.Exists(pthGm) && platformType == "uplay")
                {
                    pthGm = profilePath + CoreClass.GetLauncherGameID(coreClass.CurrentGame, "uplay_ru");
                }*/

                if (!Directory.Exists(profilePath))
                {
                    Logging.Write("Incorrect saves path " + pth);
                    await ShowDialog(Languages.GetString(42004), Languages.GetString(77896), Languages.GetString(52086));
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// Adds new save entry.
        /// </summary>
        /// <param name="savesList">List control of saves.</param>
        public async Task SavesAddCurrent(ItemsControl savesList)
        {
            if (!await SavesVerifyPath(profilePath))
                return;

            (bool create, string name) = await ShowInputDialog(Languages.GetString(15523), Languages.GetString(44522), Languages.GetString(77586), Languages.GetString(65869));
            if (create)
            {
                SavesAddFast(coreClass.CurrentGame, profilePath, name);

                await SavesLoadArchive(savesList);
            }
        }

        /// <summary>
        /// Deletes currently selected entry.
        /// </summary>
        /// <param name="selected">Selected index in list control.</param>
        /// <param name="savesList">List control of saves.</param>
        public async Task SavesDelete(long selected, ItemsControl savesList)
        {
            //if (!SavesVerifyPath(profilePath))
            //    return;

            if (!saves.Any())
                return;

            if (!saves.ContainsKey(selected))
                return;

            string name = saves[selected].Name;
            bool create = await ShowDialog(Languages.GetString(88024), Languages.GetString(70558, new LangRepl() { { "savegame", name } }), Languages.GetString(39552), true, Languages.GetString(49607));
            if (create)
            {
                ZipArchive archive = ZipFile.Open(ModInstallerDataCore.Helpers.BaseDir + FCSavesFile, ZipArchiveMode.Update);
                ZipArchiveEntry info = archive.Entries.Where(a => a.FullName.ToLowerInvariant() == "saves.xml").SingleOrDefault();

                if (info != null)
                {
                    Stream stream = info.Open();
                    MIXDocument doc = MIXDocument.Load(stream);
                    stream.Close();

                    MIXElement root = doc.Element("ModInstallerSaves");

                    root.Elements("Save").Where(s => s.Attribute("Index").Value == saves[selected].Index.ToString()).Single().Remove();

                    foreach (string ids in saves[selected].IDs)
                    {
                        ZipArchiveEntry fileEntry = archive.GetEntry(ids);
                        fileEntry.Delete();
                    }

                    info.Delete();

                    ZipArchiveEntry newXml = archive.CreateEntry("saves.xml");
                    Stream saveStream = newXml.Open();
                    doc.Save(saveStream);

                    archive.Dispose();

                    await SavesLoadArchive(savesList);

                    Logging.Write("Deleted savegame file " + name);
                }
            }
        }

        public async Task SavesRename(long selected, ItemsControl savesList)
        {
            if (!saves.Any())
                return;

            if (!saves.ContainsKey(selected))
                return;

            (bool create, string name) = await ShowInputDialog(Languages.GetString(56050), Languages.GetString(68006, new LangRepl() { { "savegame", saves[selected].Name } }), Languages.GetString(56050), Languages.GetString(65869));
            if (create)
            {
                ZipArchive archive = ZipFile.Open(ModInstallerDataCore.Helpers.BaseDir + FCSavesFile, ZipArchiveMode.Update);
                ZipArchiveEntry info = archive.Entries.Where(a => a.FullName.ToLowerInvariant() == "saves.xml").SingleOrDefault();

                if (info != null)
                {
                    Stream stream = info.Open();
                    MIXDocument doc = MIXDocument.Load(stream);
                    stream.Close();

                    MIXElement root = doc.Element("ModInstallerSaves");

                    MIXElement save = root.Elements("Save").Where(s => s.Attribute("Index").Value == saves[selected].Index.ToString()).Single();

                    save.Attribute("Name").Value = name;

                    info.Delete();

                    ZipArchiveEntry newXml = archive.CreateEntry("saves.xml");
                    Stream saveStream = newXml.Open();
                    doc.Save(saveStream);

                    archive.Dispose();

                    await SavesLoadArchive(savesList);

                    Logging.Write("Renamed savegame file " + name);
                }
            }
        }

        /// <summary>
        /// Copy selected save entry to profile dir.
        /// </summary>
        /// <param name="selected">Selected index in list control.</param>
        /// <param name="lastSave">TextBlock with info about last selected save slot.</param>
        public async Task SavesUse(long selected, TextBlock lastSave)
        {
            if (!await SavesVerifyPath(profilePath))
                return;

            /*string exePath = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "") + "bin\\" + FCExe;

            if (!File.Exists(exePath))
            {
                ShowDialog(Languages.GetString(a55604), Languages.GetString(a14104), Languages.GetString(a52086));
                return;
            }*/

            bool create = await ShowDialog(Languages.GetString(55604), Languages.GetString(11000), Languages.GetString(39552), true, Languages.GetString(49607));
            if (create)
            {
                try
                {
                    ZipArchive archive = ZipFile.OpenRead(ModInstallerDataCore.Helpers.BaseDir + FCSavesFile);
                    ZipArchiveEntry info = archive.Entries.Where(a => a.FullName.ToLowerInvariant() == "saves.xml").SingleOrDefault();

                    if (info != null)
                    {
                        Stream stream = info.Open();
                        MIXDocument doc = MIXDocument.Load(stream);

                        MIXElement root = doc.Element("ModInstallerSaves");

                        MIXElement needed = root.Elements("Save").Where(s => s.Attribute("Index").Value == saves[selected].Index.ToString()).Single();

                        /*var sfs = new List<string>();

                        if (CurrentGame == GameType.FarCry2)
                        {
                            sfs = new();

                            DirectoryInfo d = new(profilePath + GetLauncherGameID(CurrentGame, platformType));

                            FileInfo[] Files = d.GetFiles("*.sav");
                            foreach (FileInfo file in Files)
                            {
                                file.Delete();
                            }
                        }
                        else
                            sfs.AddRange(savesSFiles[(int)CurrentGame]);*/

                        for (int i = 0; i < saves[selected].Files.Count; i++)
                        {
                            string filePath = profilePath + /*CoreClass.GetLauncherGameID(coreClass.CurrentGame, platformType) + CoreClass.DS +*/ saves[selected].Files[i];
                            archive.Entries.Where(e => e.Name == saves[selected].IDs[i]).SingleOrDefault().ExtractToFile(filePath, true);

                            long time = long.Parse(saves[selected].Times[i]);

                            File.SetCreationTime(filePath, new DateTime(time));
                            File.SetLastWriteTime(filePath, new DateTime(time));
                            File.SetLastAccessTime(filePath, new DateTime(time));
                        }

                        archive.Dispose();

                        lastSave.Text = savesLastSlot = saves[selected].Name;
                        Logging.Write("Applied savegame file " + saves[selected].Name);
                        await SavesSaveSettings();

                        /*if (!IsUnderWine)
                        {
                            bool ruunn = ShowDialog(Languages.GetString(!44560), Languages.GetString(!12032), Languages.GetString(!39552), true, Languages.GetString(!49607));
                            if (ruunn)
                            {
                                RunTheGame();
                                window.Close();
                            }
                        }*/
                    }
                }
                catch (Exception ex)
                {
                    Logging.Write("Can't write saves!" + CoreClass.devNote + ex.ToString());

                    await ShowDialog(Languages.GetString(55604), Languages.GetString(98014), Languages.GetString(52086));
                }
            }
        }

        /// <summary>
        /// Saves only settings from Saves.
        /// </summary>
        public async Task SavesSaveSettings()
        {
            if (!File.Exists(ModInstallerDataCore.Helpers.BaseDir + FCSettingsFile + CoreClass.settingsFileExt))
            {
                await SaveSettings();
                return;
            }

            MIXDocument doc = MIXDocument.Load(ModInstallerDataCore.Helpers.BaseDir + FCSettingsFile + CoreClass.settingsFileExt);

            MIXElement root = doc.Element("Settings");

            string a = "";
#if LINUXBUILD
            a = "Linux";
#endif

            MIXElement ProfileLocation = root.Element("ProfileLocation" + a);
            if (ProfileLocation == null) ProfileLocation = new("ProfileLocation" + a);
            ProfileLocation.Value = profilePath;

            MIXElement LastSelectedSaveSlot = root.Element("LastSelectedSaveSlot");
            LastSelectedSaveSlot.Value = savesLastSlot;

            /*MIXElement PlatformType = root.Element("PlatformType");
            if (PlatformType != null)
                PlatformType.Value = platformType;*/

            doc.Save(ModInstallerDataCore.Helpers.BaseDir + FCSettingsFile + CoreClass.settingsFileExt);

            Logging.Write("Saved only Saves settings.");
        }

        public static bool SavesAddFast(GameType game, string pfp = "", string saveName = "")
        {
            string settingsF = ModInstallerDataCore.Helpers.BaseDir + CoreClass.settingsFiles[(int)game] + CoreClass.settingsFileExt;
            if (!File.Exists(settingsF))
                return false;

            string profilePathL = pfp;
            if (profilePathL == "")
            {
                string a = "";
#if LINUXBUILD
                a = "Linux";
#endif

                MIXDocument docS = MIXDocument.Load(ModInstallerDataCore.Helpers.BaseDir + CoreClass.settingsFiles[(int)game] + CoreClass.settingsFileExt);
                profilePathL = docS.Element("Settings").Element("ProfileLocation" + a)?.Value;

#if !LINUXBUILD
                profilePathL = profilePathL.ToLowerInvariant();
#endif
            }

            if (!Directory.Exists(profilePathL))
                return false;

            SavesCreateArchive(savesBFiles[(int)game]);

            ZipArchive archive = ZipFile.Open(ModInstallerDataCore.Helpers.BaseDir + savesBFiles[(int)game], ZipArchiveMode.Update);
            ZipArchiveEntry info = archive.Entries.Where(a => a.FullName.ToLowerInvariant() == "saves.xml").SingleOrDefault();

            if (info != null)
            {
                Stream stream = info.Open();
                MIXDocument doc = MIXDocument.Load(stream);
                stream.Close();

                MIXElement root = doc.Element("ModInstallerSaves");

                List<string> tmpIDs = new();
                foreach (var savesEntry in root.Elements("Save"))
                    foreach (var savesItemEntry in savesEntry.Elements("Item"))
                        tmpIDs.Add(savesItemEntry.Attribute("ID").Value);

                if (saveName == "")
                {
                    int c = root.Elements("Save").Count(s => s.Attribute("Name").Value.StartsWith(CoreClass.quickSaveName));
                    saveName = CoreClass.quickSaveName + c.ToString();
                }

                MIXElement saveRoot = new("Save");
                saveRoot.Add(new MIXAttribute("Name", saveName));
                saveRoot.Add(new MIXAttribute("Index", DateTime.Now.Ticks.ToString()));

                var sfs = new List<string>();

                if (game == GameType.FarCry2)
                {
                    sfs = new();

                    DirectoryInfo d = new(profilePathL /*+ CoreClass.GetLauncherGameID(game, platformL)*/);

                    FileInfo[] Files = d.GetFiles("*.sav");
                    foreach (FileInfo file in Files)
                    {
                        sfs.Add(file.Name);
                    }
                }
                else
                    sfs.AddRange(savesSFiles[(int)game]);

                foreach (string saveFile in sfs)
                {
                    string file = profilePathL /*+ CoreClass.GetLauncherGameID(game, platformL) + CoreClass.DS*/ + saveFile;
                    long timestamp = File.GetLastWriteTime(file).Ticks;
                    string fileGenName = ModInstallerDataCore.Helpers.RandomString(tmpIDs);

                    if (File.Exists(file))
                    {
                        archive.CreateEntryFromFile(file, fileGenName);

                        MIXElement item = new("Item");
                        item.Add(new MIXAttribute("Name", saveFile));
                        item.Add(new MIXAttribute("Time", timestamp.ToString()));
                        item.Add(new MIXAttribute("ID", fileGenName));
                        saveRoot.Add(item);
                    }
                }

                root.Add(saveRoot);

                info.Delete();

                ZipArchiveEntry newXml = archive.CreateEntry("saves.xml");
                Stream saveStream = newXml.Open();
                doc.Save(saveStream);

                archive.Dispose();

                Logging.Write("Added new savegame file " + saveName);

                return true;
            }
            
            return false;
        }

        //****************************************************************************************************************************************

        Dictionary<string, RewardEntry> rewardEntries = new();

        /// <summary>
        /// Load and parse rewardobject.ndb file. Open Reward Editor UI.
        /// </summary>
        /// <param name="rewardsList">ListView where will be inserted reward lines.</param>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="rewardEditorControls">Controls of Reward Editor UI.</param>
        public async Task RewardEditorInit(ItemsRepeater rewardsList, Grid mainControls, Grid rewardEditorControls)
        {
            MIXDocument convertedXMLUser = null;

            mainControls.IsVisible = false;
            rewardEditorControls.IsVisible = true;
            packageDescription.IsVisible = false;
            watchModifiedFiles = false;

            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customRewardsFile))
            {
                ZipArchive a3 = ZipFile.OpenRead(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customRewardsFile);
                ZipArchiveEntry info = a3.Entries.Where(e => e.Name.ToLowerInvariant() == "info_replace.xml").FirstOrDefault();
                Stream stream = info.Open();
                convertedXMLUser = MIXDocument.Load(stream);
                a3.Dispose();
                Logging.Write("RewardEditor - Custom reward package found!");
            }

            if (!coreClass.enablePackHash)
            {
                await ShowDialog(Languages.GetString(11573), Languages.GetString(17749, new LangRepl() { { "type", coreClass.FCVer }, { "exefile", coreClass.FCExe } }), Languages.GetString(52086));
                Logging.Write("patch.fat was not found.");
                return;
            }

            Logging.Write("RewardEditor - Searching and getting rewardobject.ndb...");

            byte[] bytes = Array.Empty<byte>();
            try
            {
                if (coreClass.CurrentGame == GameType.FarCryNewDawn)
                {
                    string p = coreClass.FatPath.Replace(coreClass.FCMainModifyFile + ".fat", "worlds" + CoreClass.DS + "installpkg.fat");
                    bytes = coreClass.GetFileFromDat(p, rewardObjectPath);
                }
                else
                {
                    string p = File.Exists(coreClass.FatPath + CoreClass.fatBakExt) ? coreClass.FatPath + CoreClass.fatBakExt : coreClass.FatPath;
                    bytes = coreClass.GetFileFromDat(p, rewardObjectPath);
                }
            }
            catch(Exception ex)
            {
                Logging.Write(CoreClass.devNote + ex.ToString());
                await ShowDialog(Languages.GetString(54002), Languages.GetString(44930), Languages.GetString(52086));
                return;
            }

            if (bytes.Length == 0)
            {
                await ShowDialog(Languages.GetString(11573), Languages.GetString(58050), Languages.GetString(52086));
                return;
            }

            var ms = new MemoryStream(bytes);

            var bof = new BinaryObjectFile();
            bof.Deserialize(ms);
            var convertedXML = BinaryObject.Export(bof);

            Logging.Write("RewardEditor - Found and converted!");

            /*if (fcb.Length == 0)
            {
                ShowDialog(Languages.GetString(11573), Languages.GetString(58050), Languages.GetString(52086));
                return;
            }

            convertedXML = MIXDocument.Load(fcb);*/

            // ****

            IEnumerable<MIXElement> objects = convertedXML.Descendants().Where(d => d.Attribute("hash")?.Value == "59F2984F");
            IEnumerable<MIXElement> objectsUser = null;
            if (convertedXMLUser != null)
                objectsUser = convertedXMLUser.Root.Descendants().Where(d => d.Attribute("hash")?.Value == "59F2984F");

            foreach (MIXElement ob in objects)
            {
                MIXElement obj = ob;
                bool exists = false;

                string id = obj.Elements().Where(e => e.Attribute("hash").Value == "8EDB0295").FirstOrDefault().Value;

                if (objectsUser != null)
                {
                    MIXElement u = objectsUser.Where(e => e.Element("primaryKey").Value == id).FirstOrDefault();
                    if (u != null)
                    {
                        obj = u;
                        exists = true;
                    }
                }

                string name = obj.Elements().Where(e => e.Attribute("hash").Value == "D91FFFD3").FirstOrDefault().Value;

                if (ModInstallerDataCore.Helpers.FromHexString(name).ToLower().StartsWith("zz"))
                    continue;

                MIXElement rewardInfo = obj.Elements().Where(e => e.Attribute("hash").Value == "A36C1902").FirstOrDefault();
                string money = rewardInfo.Elements().Where(e => e.Attribute("hash").Value == "761E3CE0").FirstOrDefault()?.Value ?? "0";
                string perks = rewardInfo.Elements().Where(e => e.Attribute("hash").Value == "BA7A8E9B").FirstOrDefault()?.Value ?? "0";
                string rp = rewardInfo.Elements().Where(e => e.Attribute("hash").Value == "26DE08AA").FirstOrDefault()?.Value ?? "0";

                string itemSpring = "0";
                string itemTitanium = "0";
                string itemCarbonFiber = "0";
                string itemGear = "0";
                string itemCopper = "0";
                string itemComponents = "0";
                string itemCircuitBoard = "0";
                string itemDuctTape = "0";
                string itemEthanol = "0";

                if (coreClass.CurrentGame == GameType.FarCryNewDawn)
                {
                    MIXElement items = rewardInfo.Elements().Where(e => e.Attribute("hash").Value == "20DFC649").FirstOrDefault();
                    foreach (MIXElement item in items.Elements())
                    {
                        string count = item.Elements().Where(e => e.Attribute("hash").Value == "E40EE98E").FirstOrDefault()?.Value;
                        MIXElement itemdescriptorItem = item.Elements().Where(e => e.Attribute("hash").Value == "DCDE079E").FirstOrDefault();
                        string hid_DbRefId = itemdescriptorItem.Elements().Where(e => e.Attribute("hash").Value == "BD865AD7").FirstOrDefault().Value;
                        if (hid_DbRefId == rewardEditorItemsIDs[0])
                            itemSpring = count;
                        if (hid_DbRefId == rewardEditorItemsIDs[1])
                            itemTitanium = count;
                        if (hid_DbRefId == rewardEditorItemsIDs[2])
                            itemCarbonFiber = count;
                        if (hid_DbRefId == rewardEditorItemsIDs[3])
                            itemGear = count;
                        if (hid_DbRefId == rewardEditorItemsIDs[4])
                            itemCopper = count;
                        if (hid_DbRefId == rewardEditorItemsIDs[5])
                            itemComponents = count;
                        if (hid_DbRefId == rewardEditorItemsIDs[6])
                            itemCircuitBoard = count;
                        if (hid_DbRefId == rewardEditorItemsIDs[7])
                            itemDuctTape = count;
                        if (hid_DbRefId == rewardEditorItemsIDs[8])
                            itemEthanol = count;
                    }
                }

                RewardEntry re;
                if (exists)
                    re = new RewardEntry
                    {
                        ID = id,
                        Name = ModInstallerDataCore.Helpers.FromHexString(name) + ModInstallerDataCore.Helpers.PadString(80),
                        NameHex = name,
                        Perks = int.Parse(perks),
                        Money = int.Parse(money),
                        RP = int.Parse(rp),
                        PerksDefault = -9999,
                        MoneyDefault = -9999,
                        RPDefault = -9999,
                        Edited = true,
                        ItemSpring = int.Parse(itemSpring),
                        ItemTitanium = int.Parse(itemTitanium),
                        ItemCarbonFiber = int.Parse(itemCarbonFiber),
                        ItemGear = int.Parse(itemGear),
                        ItemCopper = int.Parse(itemCopper),
                        ItemComponents = int.Parse(itemComponents),
                        ItemCircuitBoard = int.Parse(itemCircuitBoard),
                        ItemDuctTape = int.Parse(itemDuctTape),
                        ItemEthanol = int.Parse(itemEthanol),
                        ItemSpringDefault = -9999,
                        ItemTitaniumDefault = -9999,
                        ItemCarbonFiberDefault = -9999,
                        ItemGearDefault = -9999,
                        ItemCopperDefault = -9999,
                        ItemComponentsDefault = -9999,
                        ItemCircuitBoardDefault = -9999,
                        ItemDuctTapeDefault = -9999,
                        ItemEthanolDefault = -9999,
                    };
                else
                    re = new RewardEntry
                    {
                        ID = id,
                        Name = ModInstallerDataCore.Helpers.FromHexString(name) + ModInstallerDataCore.Helpers.PadString(80),
                        NameHex = name,
                        Perks = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(perks), NumberStyles.HexNumber),
                        Money = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(money), NumberStyles.HexNumber),
                        RP = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(rp), NumberStyles.HexNumber),
                        PerksDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(perks), NumberStyles.HexNumber),
                        MoneyDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(money), NumberStyles.HexNumber),
                        RPDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(rp), NumberStyles.HexNumber),
                        ItemSpring = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemSpring), NumberStyles.HexNumber),
                        ItemTitanium = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemTitanium), NumberStyles.HexNumber),
                        ItemCarbonFiber = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemCarbonFiber), NumberStyles.HexNumber),
                        ItemGear = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemGear), NumberStyles.HexNumber),
                        ItemCopper = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemCopper), NumberStyles.HexNumber),
                        ItemComponents = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemComponents), NumberStyles.HexNumber),
                        ItemCircuitBoard = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemCircuitBoard), NumberStyles.HexNumber),
                        ItemDuctTape = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemDuctTape), NumberStyles.HexNumber),
                        ItemEthanol = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemEthanol), NumberStyles.HexNumber),
                        ItemSpringDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemSpring), NumberStyles.HexNumber),
                        ItemTitaniumDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemTitanium), NumberStyles.HexNumber),
                        ItemCarbonFiberDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemCarbonFiber), NumberStyles.HexNumber),
                        ItemGearDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemGear), NumberStyles.HexNumber),
                        ItemCopperDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemCopper), NumberStyles.HexNumber),
                        ItemComponentsDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemComponents), NumberStyles.HexNumber),
                        ItemCircuitBoardDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemCircuitBoard), NumberStyles.HexNumber),
                        ItemDuctTapeDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemDuctTape), NumberStyles.HexNumber),
                        ItemEthanolDefault = int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(itemEthanol), NumberStyles.HexNumber),
                    };

                rewardEntries.Add(id, re);
            }

            rewardsList.ItemsSource = rewardEntries.Values;

            Logging.Write("RewardEditor - Opened.");
        }

        /// <summary>
        /// Create replacer template and save it.
        /// </summary>
        /// <param name="rewardsList">ListView where are rewards lines.</param>
        public async Task RewardEditorSave(ItemsRepeater rewardsList)
        {
            RewardEditorListDataCp(rewardsList);

            MIXDocument doc = new MIXDocument(new MIXDeclaration("1.0", "utf-8", "yes"));
            MIXElement root = new MIXElement("PackageInfoReplace");

            string g = "";
            if (coreClass.CurrentGame == GameType.FarCry5) g = "FC5";
            if (coreClass.CurrentGame == GameType.FarCryNewDawn) g = "FCND";
            root.Add(new MIXElement("Games", new MIXElement("Game", g)));

            root.Add(new MIXElement("Name", "Rewards - My Custom"));
            root.Add(new MIXElement("Description", ""));
            root.Add(new MIXElement("Category", "19"));
            root.Add(new MIXElement("OnlyOnes", new MIXElement("OnlyOne", "rewards")));

            MIXElement elReplace = new MIXElement("Replace", new MIXAttribute("RequiredFile", rewardObjectPath));

            foreach (RewardEntry re in rewardEntries.Values)
            {
                if (coreClass.CurrentGame == GameType.FarCryNewDawn)
                {
                    if (re.ItemSpring != re.ItemSpringDefault || re.ItemTitanium != re.ItemTitaniumDefault || re.ItemCarbonFiber != re.ItemCarbonFiberDefault ||
                        re.ItemGear != re.ItemGearDefault || re.ItemCopper != re.ItemCopperDefault || re.ItemComponents != re.ItemComponentsDefault ||
                        re.ItemCircuitBoard != re.ItemCircuitBoardDefault || re.ItemDuctTape != re.ItemDuctTapeDefault || re.ItemEthanol != re.ItemEthanolDefault ||
                        re.Perks != re.PerksDefault)
                    {
                        MIXElement genericNode = EditorSaveWriteNode(elReplace, 0, "59F2984F");

                        EditorSaveWriteNode(genericNode, 2, "8EDB0295", re.ID);

                        EditorSaveWriteNode(genericNode, 1, "D91FFFD3", re.NameHex);

                        MIXElement rewardInfoNode = EditorSaveWriteNode(genericNode, 0, "A36C1902");

                        if (re.Perks != re.PerksDefault)
                            EditorSaveWriteNode(rewardInfoNode, 1, "BA7A8E9B", re.Perks.ToString(), "Int32");

                        MIXElement itemsNode = EditorSaveWriteNode(rewardInfoNode, 0, "20DFC649", "", "", 1);

                        if (re.ItemSpring != re.ItemSpringDefault)
                            EditorSaveRewardItem(itemsNode, re.ItemSpring, rewardEditorItemsIDs[0]);

                        if (re.ItemTitanium != re.ItemTitaniumDefault)
                            EditorSaveRewardItem(itemsNode, re.ItemTitanium, rewardEditorItemsIDs[1]);

                        if (re.ItemCarbonFiber != re.ItemCarbonFiberDefault)
                            EditorSaveRewardItem(itemsNode, re.ItemCarbonFiber, rewardEditorItemsIDs[2]);

                        if (re.ItemGear != re.ItemGearDefault)
                            EditorSaveRewardItem(itemsNode, re.ItemGear, rewardEditorItemsIDs[3]);

                        if (re.ItemCopper != re.ItemCopperDefault)
                            EditorSaveRewardItem(itemsNode, re.ItemCopper, rewardEditorItemsIDs[4]);

                        if (re.ItemComponents != re.ItemComponentsDefault)
                            EditorSaveRewardItem(itemsNode, re.ItemComponents, rewardEditorItemsIDs[5]);

                        if (re.ItemCircuitBoard != re.ItemCircuitBoardDefault)
                            EditorSaveRewardItem(itemsNode, re.ItemCircuitBoard, rewardEditorItemsIDs[6]);

                        if (re.ItemDuctTape != re.ItemDuctTapeDefault)
                            EditorSaveRewardItem(itemsNode, re.ItemDuctTape, rewardEditorItemsIDs[7]);

                        if (re.ItemEthanol != re.ItemEthanolDefault)
                            EditorSaveRewardItem(itemsNode, re.ItemEthanol, rewardEditorItemsIDs[8]);
                    }
                }
                else
                {
                    if (re.Money != re.MoneyDefault || re.Perks != re.PerksDefault || re.RP != re.RPDefault)
                    {
                        MIXElement genericNode = EditorSaveWriteNode(elReplace, 0, "59F2984F");

                        EditorSaveWriteNode(genericNode, 2, "8EDB0295", re.ID);

                        EditorSaveWriteNode(genericNode, 1, "D91FFFD3", re.NameHex);

                        MIXElement rewardInfoNode = EditorSaveWriteNode(genericNode, 0, "A36C1902");

                        EditorSaveWriteNode(rewardInfoNode, 1, "761E3CE0", re.Money.ToString(), "Int32");

                        EditorSaveWriteNode(rewardInfoNode, 1, "26DE08AA", re.RP.ToString(), "Int32");

                        EditorSaveWriteNode(rewardInfoNode, 1, "BA7A8E9B", re.Perks.ToString(), "Int32");
                    }
                }
            }

            root.Add(new MIXElement("Replaces", elReplace));
            doc.AddRoot(root);

            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customRewardsFile))
                File.Delete(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customRewardsFile);

            MemoryStream ms = new MemoryStream();
            doc.Save(ms);
            ms.Seek(0, SeekOrigin.Begin);

            ZipArchive zip = ZipFile.Open(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customRewardsFile, ZipArchiveMode.Create);
            ZipArchiveEntry ent = zip.CreateEntry("info_replace.xml");
            Stream entryStream = ent.Open();
            ms.CopyTo(entryStream);
            zip.Dispose();

            Logging.Write("RewardEditor - Saved.");
            await ShowDialog(Languages.GetString(11573), Languages.GetString(95057), Languages.GetString(52086));
        }

        /// <summary>
        /// Closes Reward Editor.
        /// </summary>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="rewardEditorControls">Controls of Reward Editor UI.</param>
        /// <param name="rewardsList">ListView where are rewards lines.</param>
        public void RewardEditorClose(Grid mainControls, Grid rewardEditorControls, ItemsRepeater rewardsList)
        {
            mainControls.IsVisible = true;
            rewardEditorControls.IsVisible = false;
            packageDescription.IsVisible = true;
            watchModifiedFiles = true;

            rewardsList.ItemsSource = null;
            rewardEntries = new();
        }

        /// <summary>
        /// Searching in reward editor.
        /// </summary>
        /// <param name="rewardsList">List of items</param>
        /// <param name="term">Searching term</param>
        public void RewardEditorSearch(ItemsRepeater rewardsList, string term)
        {
            RewardEditorListDataCp(rewardsList);

            List<RewardEntry> newEntries = new();

            if (term.Length > minCharsToSearch)
            {
                foreach (RewardEntry we in rewardEntries.Values)
                {
                    if (we.Name.ToLowerInvariant().Contains(term.ToLowerInvariant()))
                        newEntries.Add(we);
                }
            }
            else if ((term.Length == minCharsToSearch && term.Length < searchTerm.Length) || term.Length == 0)
            {
                newEntries.AddRange(rewardEntries.Values);
            }

            rewardsList.ItemsSource = newEntries;
        }

        private void RewardEditorListDataCp(ItemsRepeater rewardsList)
        {
            List<RewardEntry> entries = rewardsList.ItemsSource.OfType<RewardEntry>().ToList();
            foreach (RewardEntry entry in entries)
            {
                rewardEntries[entry.ID].ItemCarbonFiber = entry.ItemCarbonFiber;
                rewardEntries[entry.ID].ItemCircuitBoard = entry.ItemCircuitBoard;
                rewardEntries[entry.ID].ItemComponents = entry.ItemComponents;
                rewardEntries[entry.ID].ItemCopper = entry.ItemCopper;
                rewardEntries[entry.ID].ItemDuctTape = entry.ItemDuctTape;
                rewardEntries[entry.ID].ItemEthanol = entry.ItemEthanol;
                rewardEntries[entry.ID].ItemGear = entry.ItemGear;
                rewardEntries[entry.ID].ItemSpring = entry.ItemSpring;
                rewardEntries[entry.ID].ItemTitanium = entry.ItemTitanium;
                rewardEntries[entry.ID].RP = entry.RP;
                rewardEntries[entry.ID].Perks = entry.Perks;
                rewardEntries[entry.ID].Money = entry.Money;
            }
        }

        /// <summary>
        /// Delete custom reward package and close the editor.
        /// </summary>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="rewardEditorControls">Controls of Reward Editor UI.</param>
        /// <param name="rewardsList">ListView where are rewards lines.</param>
        public async Task RewardEditorDelete(Grid mainControls, Grid rewardEditorControls, ItemsRepeater rewardsList)
        {
            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customRewardsFile))
            {
                bool yes = await ShowDialog(Languages.GetString(78200), Languages.GetString(66423), Languages.GetString(39552), true, Languages.GetString(49607));
                if (yes)
                {
                    File.Delete(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customRewardsFile);
                    RewardEditorClose(mainControls, rewardEditorControls, rewardsList);
                }
            }
        }

        /// <summary>
        /// Generate and write node for reward item descriptor node.
        /// </summary>
        /// <param name="xmlDoc">Instance of XmlDocument</param>
        /// <param name="itemsNode">Parent of item node</param>
        /// <param name="count">Amount of inserted reward item</param>
        /// <param name="hashID">Hash ID of reward item descriptor</param>
        private void EditorSaveRewardItem(MIXElement itemsNode, int count, string hashID)
        {
            MIXElement itemNode = EditorSaveWriteNode(itemsNode, 0, "BF298A20", "", "", 2);
            EditorSaveWriteNode(itemNode, 1, "E40EE98E", count.ToString(), "Int32");
            EditorSaveWriteNode(itemNode, 1, "395CA6DD", "00000000", "BinHex");
            MIXElement itemdescriptorItemNode = EditorSaveWriteNode(itemNode, 0, "DCDE079E", "", "");
            EditorSaveWriteNode(itemdescriptorItemNode, 1, "BD865AD7", hashID, "BinHex");
            EditorSaveWriteNode(itemdescriptorItemNode, 1, "CB3EDEF1", "IItemDescriptor", "String");
            EditorSaveWriteNode(itemdescriptorItemNode, 1, "57C4D76B", "IItemDescriptor", "ComputeHash32");
            MIXElement arkArchetypeNode = EditorSaveWriteNode(itemNode, 0, "C246D853", "", "");
            EditorSaveWriteNode(arkArchetypeNode, 1, "561D06B4", "00000000", "BinHex");
        }

        Dictionary<string, WeaponEntry> weaponEntries = new();

        /// <summary>
        /// Load and parse nomadobjecttemplates_rt.fcb file. Open Weapon Editor UI.
        /// </summary>
        /// <param name="weaponsList">ListView where will be inserted weapon lines.</param>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="weaponsEditorControls">Controls of Weapon Editor UI.</param>
        public async Task WeaponEditorInit(ItemsRepeater weaponsList, Grid mainControls, Grid weaponsEditorControls)
        {
            MIXDocument convertedXMLUser = null;
            BinaryObject baseBO = null;

            mainControls.IsVisible = false;
            weaponsEditorControls.IsVisible = true;
            packageDescription.IsVisible = false;
            watchModifiedFiles = false;

            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customWeaponsFile))
            {
                ZipArchive a3 = ZipFile.OpenRead(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customWeaponsFile);
                ZipArchiveEntry info = a3.Entries.Where(e => e.Name.ToLowerInvariant() == "info_replace.xml").FirstOrDefault();
                Stream stream = info.Open();
                convertedXMLUser = MIXDocument.Load(stream);
                a3.Dispose();
                Logging.Write("WeaponEditor - Custom weapon package found!");
            }

            if (!coreClass.enablePackHash)
            {
                await ShowDialog(Languages.GetString(93213), Languages.GetString(17749, new LangRepl() { { "type", coreClass.FCVer }, { "exefile", coreClass.FCExe } }), Languages.GetString(52086));
                Logging.Write("patch.fat was not found.");
                return;
            }

            Logging.Write("WeaponEditor - Searching and getting nomadobjecttemplates_rt.fcb...");

            byte[] bytes = Array.Empty<byte>();
            try
            {
                string p = "";
                if (coreClass.CurrentGame == GameType.FarCry6)
                {
                    string commonfat = coreClass.FatPath.Replace(coreClass.FCMainModifyFile + ".fat", "") + CoreClass.DS + "common.fat";
                    p = File.Exists(commonfat + CoreClass.fatBakExt) ? commonfat + CoreClass.fatBakExt : commonfat;
                }
                else
                    p = File.Exists(coreClass.FatPath + CoreClass.fatBakExt) ? coreClass.FatPath + CoreClass.fatBakExt : coreClass.FatPath;

                bytes = coreClass.GetFileFromDat(p, coreClass.nomadPath);

            }
            catch (Exception ex)
            {
                Logging.Write(CoreClass.devNote + ex.ToString());
                await ShowDialog(Languages.GetString(54002), Languages.GetString(44930), Languages.GetString(52086));
                return;
            }

            if (bytes.Length == 0)
            {
                await ShowDialog(Languages.GetString(93213), Languages.GetString(64741), Languages.GetString(52086));
                return;
            }

            var ms = new MemoryStream(bytes);
            //**************************************************************************************************mozna pridat loader dialog
            await ShowDialogLoading(Languages.GetString(93213), Languages.GetString(70524));

            BackgroundWorker backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
            {
                var bof = new BinaryObjectFile();
                bof.Deserialize(ms);
                baseBO = bof.Root;
            };
            backgroundWorker.RunWorkerCompleted += async delegate (object o, RunWorkerCompletedEventArgs ea)
            {
                await HideDialog();
                Logging.Write("WeaponEditor - Found and converted!");

                // ************************************************************************************************************************
                // ************************************************************************************************************************

                IEnumerable<BinaryObject> objects = baseBO.GetDescendantChild("6E167DD5".ToUInt());
                IEnumerable<MIXElement> objectsUser = null;
                if (convertedXMLUser != null)
                    objectsUser = convertedXMLUser.Root.Descendants().Where(d => d.Attribute("hash")?.Value == "6E167DD5");

                foreach (BinaryObject ob in objects)
                {
                    BinaryObject obj = ob;
                    bool exists = false;

                    string id = obj.Fields.Where(e => e.Key == "C821B0C6".ToUInt()).FirstOrDefault().Value.ByteArrayToHexViaLookup32();
                    string name = ModInstallerDataCore.Helpers.FromHexString(id);
                    name = name.Remove(name.Length - 1);

                    if (name.Contains("WeaponProperties:"))
                    {
                        decimal FireRate = 0;
                        decimal Damage = 0;
                        decimal DamageSpecial = 0;
                        int MagSize = 0;
                        int UseBulletPhysic = 0;
                        decimal BulletSpeed = 0;
                        decimal BulletGravity = 0;
                        decimal BulletDropDistance = 0;
                        decimal NearFOV = 0;
                        int MagSizeExtended = 0;
                        string magazineUpgradeReplacementP = "";

                        WeaponEditorParseDataBinary(obj, false, ref FireRate, ref Damage, ref DamageSpecial, ref MagSize, ref UseBulletPhysic, ref BulletSpeed, ref BulletGravity, ref BulletDropDistance, ref NearFOV, ref MagSizeExtended, ref magazineUpgradeReplacementP);

                        // user saved loading

                        if (objectsUser != null)
                        {
                            MIXElement u = objectsUser.Where(e => e.Element("primaryKey").Value == id).FirstOrDefault();
                            if (u != null)
                            {
                                exists = true;
                                string nul = "";
                                WeaponEditorParseData(u, true, ref FireRate, ref Damage, ref DamageSpecial, ref MagSize, ref UseBulletPhysic, ref BulletSpeed, ref BulletGravity, ref BulletDropDistance, ref NearFOV, ref MagSizeExtended, ref nul);
                            }
                        }
                        
                        name = WeaponEditorNames.GetWeaponName(name);

                        WeaponEntry we;
                        if (exists)
                            we = new WeaponEntry
                            {
                                ID = id,
                                Name = name.Replace("WeaponProperties:", "") + ModInstallerDataCore.Helpers.PadString(80),
                                FireRate = FireRate,
                                Damage = Damage,
                                DamageSpecial = DamageSpecial,
                                MagSize = MagSize,
                                UseBulletPhysic = UseBulletPhysic,
                                BulletSpeed = BulletSpeed,
                                BulletGravity = BulletGravity,
                                BulletDropDistance = BulletDropDistance,
                                NearFOV = NearFOV,
                                MagSizeExtended = MagSizeExtended,

                                FireRateDefault = -9999,
                                DamageDefault = -9999,
                                DamageSpecialDefault = -9999,
                                MagSizeDefault = -9999,
                                UseBulletPhysicDefault = -9999,
                                BulletSpeedDefault = -9999,
                                BulletGravityDefault = -9999,
                                BulletDropDistanceDefault = -9999,
                                NearFOVDefault = -9999,
                                MagSizeExtendedDefault = -9999,

                                MagSizeExtendedParent = magazineUpgradeReplacementP,
                                Edited = true
                            };
                        else
                            we = new WeaponEntry
                            {
                                ID = id,
                                Name = name.Replace("WeaponProperties:", "") + ModInstallerDataCore.Helpers.PadString(80),
                                FireRate = FireRate,
                                Damage = Damage,
                                DamageSpecial = DamageSpecial,
                                MagSize = MagSize,
                                UseBulletPhysic = UseBulletPhysic,
                                BulletSpeed = BulletSpeed,
                                BulletGravity = BulletGravity,
                                BulletDropDistance = BulletDropDistance,
                                NearFOV = NearFOV,
                                MagSizeExtended = MagSizeExtended,

                                FireRateDefault = FireRate,
                                DamageDefault = Damage,
                                DamageSpecialDefault = DamageSpecial,
                                MagSizeDefault = MagSize,
                                UseBulletPhysicDefault = UseBulletPhysic,
                                BulletSpeedDefault = BulletSpeed,
                                BulletGravityDefault = BulletGravity,
                                BulletDropDistanceDefault = BulletDropDistance,
                                NearFOVDefault = NearFOV,
                                MagSizeExtendedDefault = MagSizeExtended,

                                MagSizeExtendedParent = magazineUpgradeReplacementP
                            };

                        weaponEntries.Add(id, we);
                    }
                }

                // ************************************************************************************************************************
                // ************************************************************************************************************************

                weaponsList.ItemsSource = weaponEntries.Values;

                Logging.Write("WeaponEditor - Opened.");
            };
            backgroundWorker.RunWorkerAsync();
        }

        /// <summary>
        /// Parsing data from nomad templates or from user saved package.
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="user"></param>
        /// <param name="FireRate"></param>
        /// <param name="Damage"></param>
        /// <param name="DamageSpecial"></param>
        /// <param name="MagSize"></param>
        /// <param name="UseBulletPhysic"></param>
        /// <param name="BulletSpeed"></param>
        /// <param name="BulletGravity"></param>
        /// <param name="BulletDropDistance"></param>
        /// <param name="NearFOV"></param>
        /// <param name="MagSizeExtended"></param>
        /// <param name="magazineUpgradeReplacementP"></param>
        private void WeaponEditorParseDataBinary(BinaryObject parent, bool user, ref decimal FireRate, ref decimal Damage, ref decimal DamageSpecial, ref int MagSize, ref int UseBulletPhysic, ref decimal BulletSpeed, ref decimal BulletGravity,
            ref decimal BulletDropDistance, ref decimal NearFOV, ref int MagSizeExtended, ref string magazineUpgradeReplacementP)
        {
            string bUseBulletPhysic = null;
            string fBulletSpeed = null;
            string fBulletGravity = null;
            string fBulletDropDistance = null;
            string magazineUpgradeReplacement = null;

            string iFireRate = parent.GetDescendantChild("DD5C06D9".ToUInt()).FirstOrDefault()?.Fields.Where(f => f.Key == "AEB7FAE1".ToUInt()).FirstOrDefault().Value?.ByteArrayToHexViaLookup32();
            string fLevel = parent.GetDescendantChild("6E2A2FC4".ToUInt()).FirstOrDefault()?.Fields.Where(f => f.Key == "F26659EE".ToUInt()).FirstOrDefault().Value?.ByteArrayToHexViaLookup32();
            string fLevelSpecial = parent.GetDescendantChild("33DF2E5B".ToUInt()).FirstOrDefault()?.GetDescendantFieldValue("F26659EE".ToUInt())?.ByteArrayToHexViaLookup32();
            string iAmmoInClip = parent.GetDescendantChild("4FBDD114".ToUInt()).FirstOrDefault()?.Fields.Where(f => f.Key == "88596C97".ToUInt()).FirstOrDefault().Value?.ByteArrayToHexViaLookup32();
            string fNearFovDegrees = parent.GetDescendantChild("FC33DE57".ToUInt()).FirstOrDefault()?.Fields.Where(f => f.Key == "DCD2897C".ToUInt()).FirstOrDefault().Value?.ByteArrayToHexViaLookup32();

            BinaryObject bulletPhysic = parent.GetDescendantChild("5C903070".ToUInt()).FirstOrDefault();

            if (bulletPhysic != null)
                bUseBulletPhysic = bulletPhysic.Fields.Where(f => f.Key == "4DD3B0C4".ToUInt()).FirstOrDefault().Value?.ByteArrayToHexViaLookup32();

            if (bulletPhysic != null)
                fBulletSpeed = bulletPhysic.Fields.Where(f => f.Key == "5E152C4B".ToUInt()).FirstOrDefault().Value?.ByteArrayToHexViaLookup32();

            if (bulletPhysic != null)
                fBulletGravity = bulletPhysic.Fields.Where(f => f.Key == "63AB1799".ToUInt()).FirstOrDefault().Value?.ByteArrayToHexViaLookup32();

            if (bulletPhysic != null)
                fBulletDropDistance = bulletPhysic.Fields.Where(f => f.Key == "2D22F869".ToUInt()).FirstOrDefault().Value?.ByteArrayToHexViaLookup32();

            BinaryObject ammoExtended = parent.GetDescendantField("3F31EED6".ToUInt(), "9770AF7C".StringToByteArray());

            if (ammoExtended != null)
            {
                magazineUpgradeReplacement = ammoExtended.Fields.Where(f => f.Key == "C9EE359F".ToUInt()).FirstOrDefault().Value?.ByteArrayToHexViaLookup32();
                magazineUpgradeReplacementP = ammoExtended.NameHash.ToString("X");
            }

            if (user)
            {
                FireRate = iFireRate != null ? decimal.Parse(iFireRate, CultureInfo.InvariantCulture) : FireRate;
                Damage = fLevel != null ? decimal.Parse(fLevel, CultureInfo.InvariantCulture) : Damage;
                DamageSpecial = fLevelSpecial != null ? decimal.Parse(fLevelSpecial, CultureInfo.InvariantCulture) : DamageSpecial;
                MagSize = iAmmoInClip != null ? int.Parse(iAmmoInClip) : MagSize;
                UseBulletPhysic = bUseBulletPhysic != null ? int.Parse(bUseBulletPhysic) : UseBulletPhysic;
                BulletSpeed = fBulletSpeed != null ? decimal.Parse(fBulletSpeed, CultureInfo.InvariantCulture) : BulletSpeed;
                BulletGravity = fBulletGravity != null ? decimal.Parse(fBulletGravity, CultureInfo.InvariantCulture) : BulletGravity;
                BulletDropDistance = fBulletDropDistance != null ? decimal.Parse(fBulletDropDistance, CultureInfo.InvariantCulture) : BulletDropDistance;
                NearFOV = fNearFovDegrees != null ? decimal.Parse(fNearFovDegrees, CultureInfo.InvariantCulture) : NearFOV;
                MagSizeExtended = magazineUpgradeReplacement != null ? int.Parse(magazineUpgradeReplacement) : MagSizeExtended;
            }
            else
            {
                FireRate = iFireRate != null ? (decimal)ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(iFireRate)) : FireRate;
                Damage = fLevel != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fLevel)) : Damage;
                DamageSpecial = fLevelSpecial != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fLevelSpecial)) : DamageSpecial;
                MagSize = iAmmoInClip != null ? int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(iAmmoInClip), NumberStyles.HexNumber) : MagSize;
                UseBulletPhysic = bUseBulletPhysic != null ? int.Parse(bUseBulletPhysic) : UseBulletPhysic;
                BulletSpeed = fBulletSpeed != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fBulletSpeed)) : BulletSpeed;
                BulletGravity = fBulletGravity != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fBulletGravity)) : BulletGravity;
                BulletDropDistance = fBulletDropDistance != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fBulletDropDistance)) : BulletDropDistance;
                NearFOV = fNearFovDegrees != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fNearFovDegrees)) : NearFOV;
                MagSizeExtended = magazineUpgradeReplacement != null ? int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(magazineUpgradeReplacement), NumberStyles.HexNumber) : MagSizeExtended;
            }
        }

        /// <summary>
        /// Parsing data from nomad templates or from user saved package.
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="user"></param>
        /// <param name="FireRate"></param>
        /// <param name="Damage"></param>
        /// <param name="DamageSpecial"></param>
        /// <param name="MagSize"></param>
        /// <param name="UseBulletPhysic"></param>
        /// <param name="BulletSpeed"></param>
        /// <param name="BulletGravity"></param>
        /// <param name="BulletDropDistance"></param>
        /// <param name="NearFOV"></param>
        /// <param name="MagSizeExtended"></param>
        /// <param name="magazineUpgradeReplacementP"></param>
        private void WeaponEditorParseData(MIXElement parent, bool user, ref decimal FireRate, ref decimal Damage, ref decimal DamageSpecial, ref int MagSize, ref int UseBulletPhysic, ref decimal BulletSpeed, ref decimal BulletGravity,
            ref decimal BulletDropDistance, ref decimal NearFOV, ref int MagSizeExtended, ref string magazineUpgradeReplacementP)
        {
            string bUseBulletPhysic = null;
            string fBulletSpeed = null;
            string fBulletGravity = null;
            string fBulletDropDistance = null;
            string magazineUpgradeReplacement = null;

            string iFireRate = parent.Descendants().Where(d => d.Attribute("hash")?.Value == "DD5C06D9").FirstOrDefault()?.Elements().Where(e => e.Attribute("hash").Value == "AEB7FAE1").FirstOrDefault()?.Value;
            string fLevel = parent.Descendants().Where(d => d.Attribute("hash")?.Value == "6E2A2FC4").FirstOrDefault()?.Elements().Where(e => e.Attribute("hash").Value == "F26659EE").FirstOrDefault()?.Value;
            string fLevelSpecial = parent.Descendants().Where(d => d.Attribute("hash")?.Value == "33DF2E5B").FirstOrDefault()?.Descendants().Where(e => e.Attribute("hash").Value == "F26659EE").FirstOrDefault()?.Value;
            string iAmmoInClip = parent.Descendants().Where(d => d.Attribute("hash")?.Value == "4FBDD114").FirstOrDefault()?.Elements().Where(e => e.Attribute("hash").Value == "88596C97").FirstOrDefault()?.Value;
            string fNearFovDegrees = parent.Descendants().Where(d => d.Attribute("hash")?.Value == "DCD2897C").FirstOrDefault()?.Value;

            MIXElement bulletPhysic = parent.Descendants().Where(d => d.Attribute("hash")?.Value == "5C903070").FirstOrDefault();

            if (bulletPhysic != null)
                bUseBulletPhysic = bulletPhysic.Elements().Where(e => e.Attribute("hash").Value == "4DD3B0C4").FirstOrDefault()?.Value;

            if (bulletPhysic != null)
                fBulletSpeed = bulletPhysic.Elements().Where(e => e.Attribute("hash").Value == "5E152C4B").FirstOrDefault()?.Value;

            if (bulletPhysic != null)
                fBulletGravity = bulletPhysic.Elements().Where(e => e.Attribute("hash").Value == "63AB1799").FirstOrDefault()?.Value;

            if (bulletPhysic != null)
                fBulletDropDistance = bulletPhysic.Elements().Where(e => e.Attribute("hash").Value == "2D22F869").FirstOrDefault()?.Value;

            MIXElement ammoExtended = parent.Descendants().Where(d => d.Value == "9770AF7C").FirstOrDefault();

            if (ammoExtended != null)
            {
                magazineUpgradeReplacement = ammoExtended.Parent.Elements().Where(d => d.Attribute("hash")?.Value == "C9EE359F").FirstOrDefault()?.Value;
                magazineUpgradeReplacementP = ammoExtended.Parent.Attribute("hash").Value;
            }
            
            if (user)
            {
                FireRate = iFireRate != null ? decimal.Parse(iFireRate, CultureInfo.InvariantCulture) : FireRate;
                Damage = fLevel != null ? decimal.Parse(fLevel, CultureInfo.InvariantCulture) : Damage;
                DamageSpecial = fLevelSpecial != null ? decimal.Parse(fLevelSpecial, CultureInfo.InvariantCulture) : DamageSpecial;
                MagSize = iAmmoInClip != null ? int.Parse(iAmmoInClip) : MagSize;
                UseBulletPhysic = bUseBulletPhysic != null ? int.Parse(bUseBulletPhysic) : UseBulletPhysic;
                BulletSpeed = fBulletSpeed != null ? decimal.Parse(fBulletSpeed, CultureInfo.InvariantCulture) : BulletSpeed;
                BulletGravity = fBulletGravity != null ? decimal.Parse(fBulletGravity, CultureInfo.InvariantCulture) : BulletGravity;
                BulletDropDistance = fBulletDropDistance != null ? decimal.Parse(fBulletDropDistance, CultureInfo.InvariantCulture) : BulletDropDistance;
                NearFOV = fNearFovDegrees != null ? decimal.Parse(fNearFovDegrees, CultureInfo.InvariantCulture) : NearFOV;
                MagSizeExtended = magazineUpgradeReplacement != null ? int.Parse(magazineUpgradeReplacement) : MagSizeExtended;
            }
            else
            {
                FireRate = iFireRate != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(iFireRate)) : FireRate;
                Damage = fLevel != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fLevel)) : Damage;
                DamageSpecial = fLevelSpecial != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fLevelSpecial)) : DamageSpecial;
                MagSize = iAmmoInClip != null ? int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(iAmmoInClip), NumberStyles.HexNumber) : MagSize;
                UseBulletPhysic = bUseBulletPhysic != null ? int.Parse(bUseBulletPhysic) : UseBulletPhysic;
                BulletSpeed = fBulletSpeed != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fBulletSpeed)) : BulletSpeed;
                BulletGravity = fBulletGravity != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fBulletGravity)) : BulletGravity;
                BulletDropDistance = fBulletDropDistance != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fBulletDropDistance)) : BulletDropDistance;
                NearFOV = fNearFovDegrees != null ? ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fNearFovDegrees)) : NearFOV;
                MagSizeExtended = magazineUpgradeReplacement != null ? int.Parse(ModInstallerDataCore.Helpers.ReverseHexString(magazineUpgradeReplacement), NumberStyles.HexNumber) : MagSizeExtended;
            }
        }

        /// <summary>
        /// Create replacer template and save it.
        /// </summary>
        /// <param name="weaponsList">ListView where are weapons lines.</param>
        public async Task WeaponEditorSave(ItemsRepeater weaponsList)
        {
            WeaponEditorListDataCp(weaponsList);

            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";

            MIXDocument doc = new MIXDocument(new MIXDeclaration("1.0", "utf-8", "yes"));
            MIXElement root = new MIXElement("PackageInfoReplace");

            string g = "";
            if (coreClass.CurrentGame == GameType.FarCry5) g = "FC5";
            if (coreClass.CurrentGame == GameType.FarCryNewDawn) g = "FCND";
            if (coreClass.CurrentGame == GameType.FarCry6) g = "FC6";
            root.Add(new MIXElement("Games", new MIXElement("Game", g)));

            root.Add(new MIXElement("Name", "My Weapons Stats"));
            root.Add(new MIXElement("Description", ""));
            root.Add(new MIXElement("Category", "19"));

            MIXElement elReplace = new MIXElement("Replace", new MIXAttribute("RequiredFile", coreClass.nomadPath));

            foreach (WeaponEntry we in weaponEntries.Values)
            {
                if (we.Damage != we.DamageDefault || we.DamageSpecial != we.DamageSpecialDefault || we.FireRate != we.FireRateDefault || we.MagSize != we.MagSizeDefault ||
                    we.NearFOV != we.NearFOVDefault || we.UseBulletPhysic != we.UseBulletPhysicDefault || we.BulletSpeed != we.BulletSpeedDefault || we.BulletGravity != we.BulletGravityDefault ||
                    we.BulletDropDistance != we.BulletDropDistanceDefault || we.MagSizeExtended != we.MagSizeExtendedDefault)
                {
                    if (we.UseBulletPhysic > 1 || we.UseBulletPhysic < 0)
                        we.UseBulletPhysic = 0;

                    MIXElement genericNode = EditorSaveWriteNode(elReplace, 0, "6E167DD5");

                    EditorSaveWriteNode(genericNode, 2, "C821B0C6", we.ID);

                    MIXElement commonPropertiesNode = EditorSaveWriteNode(genericNode, 0, "FC33DE57");

                    EditorSaveWriteNode(commonPropertiesNode, 1, "DCD2897C", we.NearFOV.ToString(nfi), "Float32");

                    MIXElement fireRateNode = EditorSaveWriteNode(commonPropertiesNode, 0, "DD5C06D9");

                    EditorSaveWriteNode(fireRateNode, 1, "AEB7FAE1", we.FireRate.ToString(nfi), "Float32");

                    MIXElement ammoNode = EditorSaveWriteNode(commonPropertiesNode, 0, "4FBDD114");

                    EditorSaveWriteNode(ammoNode, 1, "88596C97", we.MagSize.ToString(), "Int32");

                    MIXElement FireStrategyPropertiesNode = EditorSaveWriteNode(genericNode, 0, "4124E600");

                    if (coreClass.CurrentGame != GameType.FarCry6)
                    {
                        MIXElement BaseDamageNode = EditorSaveWriteNode(FireStrategyPropertiesNode, 0, "6E2A2FC4");

                        EditorSaveWriteNode(BaseDamageNode, 1, "F26659EE", we.Damage.ToString(nfi), "Float32");

                        MIXElement SupportedAlternateAmmoListNode = EditorSaveWriteNode(FireStrategyPropertiesNode, 0, "33DF2E5B");

                        MIXElement AlternateAmmoNode = EditorSaveWriteNode(SupportedAlternateAmmoListNode, 0, "A26F6609");

                        MIXElement AlternateAmmoBaseDamageNode = EditorSaveWriteNode(AlternateAmmoNode, 0, "6E2A2FC4");

                        EditorSaveWriteNode(AlternateAmmoBaseDamageNode, 1, "F26659EE", we.DamageSpecial.ToString(nfi), "Float32");
                    }

                    MIXElement BulletPhysicNode = EditorSaveWriteNode(FireStrategyPropertiesNode, 0, "5C903070");

                    EditorSaveWriteNode(BulletPhysicNode, 1, "4DD3B0C4", "0" + we.UseBulletPhysic.ToString(), "BinHex");
                    EditorSaveWriteNode(BulletPhysicNode, 1, "5E152C4B", we.BulletSpeed.ToString(nfi), "Float32");
                    EditorSaveWriteNode(BulletPhysicNode, 1, "63AB1799", we.BulletGravity.ToString(nfi), "Float32");
                    EditorSaveWriteNode(BulletPhysicNode, 1, "2D22F869", we.BulletDropDistance.ToString(nfi), "Float32");

                    if (we.MagSizeExtendedParent != "")
                    {
                        MIXElement attachmentsNode = EditorSaveWriteNode(commonPropertiesNode, 0, "C1587501");

                        MIXElement modelsForLoadNode = EditorSaveWriteNode(attachmentsNode, 0, "1943503F");

                        MIXElement attachments_Node = EditorSaveWriteNode(modelsForLoadNode, 0, we.MagSizeExtendedParent);

                        EditorSaveWriteNode(attachments_Node, 1, "3F31EED6", "9770AF7C", "BinHex");

                        EditorSaveWriteNode(attachments_Node, 1, "C9EE359F", we.MagSizeExtended.ToString(), "Int32");
                    }
                }
            }

            root.Add(new MIXElement("Replaces", elReplace));
            doc.AddRoot(root);

            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customWeaponsFile))
                File.Delete(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customWeaponsFile);

            MemoryStream ms = new MemoryStream();
            doc.Save(ms);
            ms.Seek(0, SeekOrigin.Begin);

            ZipArchive zip = ZipFile.Open(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customWeaponsFile, ZipArchiveMode.Create);
            ZipArchiveEntry ent = zip.CreateEntry("info_replace.xml");
            Stream entryStream = ent.Open();
            ms.CopyTo(entryStream);
            zip.Dispose();

            Logging.Write("WeaponEditor - Saved.");
            await ShowDialog(Languages.GetString(93213), Languages.GetString(89570), Languages.GetString(52086));
        }

        /// <summary>
        /// Closes Weapon Editor.
        /// </summary>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="weaponsEditorControls">Controls of Weapon Editor UI.</param>
        /// <param name="weaponsList">ListView where are weapons lines.</param>
        public void WeaponEditorClose(Grid mainControls, Grid weaponsEditorControls, ItemsRepeater weaponsList)
        {
            mainControls.IsVisible = true;
            weaponsEditorControls.IsVisible = false;
            packageDescription.IsVisible = true;
            watchModifiedFiles = true;

            weaponsList.ItemsSource = null;
            weaponEntries = new();
        }

        /// <summary>
        /// Searching in weapon editor.
        /// </summary>
        /// <param name="weaponsList">List of items</param>
        /// <param name="term">Searching term</param>
        public void WeaponEditorSearch(ItemsRepeater weaponsList, string term)
        {
            WeaponEditorListDataCp(weaponsList);

            List<WeaponEntry> newEntries = new();

            if (term.Length > minCharsToSearch)
            {
                foreach (WeaponEntry we in weaponEntries.Values)
                {
                    if (we.Name.ToLowerInvariant().Contains(term.ToLowerInvariant()))
                        newEntries.Add(we);
                }
            }
            else if ((term.Length == minCharsToSearch && term.Length < searchTerm.Length) || term.Length == 0)
            {
                newEntries.AddRange(weaponEntries.Values);
            }

            weaponsList.ItemsSource = newEntries;
        }

        private void WeaponEditorListDataCp(ItemsRepeater weaponsList)
        {
            List<WeaponEntry> entries = weaponsList.ItemsSource.OfType<WeaponEntry>().ToList();
            foreach (WeaponEntry entry in entries)
            {
                weaponEntries[entry.ID].BulletDropDistance = entry.BulletDropDistance;
                weaponEntries[entry.ID].BulletGravity = entry.BulletGravity;
                weaponEntries[entry.ID].BulletSpeed = entry.BulletSpeed;
                weaponEntries[entry.ID].Damage = entry.Damage;
                weaponEntries[entry.ID].DamageSpecial = entry.DamageSpecial;
                weaponEntries[entry.ID].FireRate = entry.FireRate;
                weaponEntries[entry.ID].MagSize = entry.MagSize;
                weaponEntries[entry.ID].MagSizeExtended = entry.MagSizeExtended;
                weaponEntries[entry.ID].NearFOV = entry.NearFOV;
                weaponEntries[entry.ID].UseBulletPhysic = entry.UseBulletPhysic;
            }
        }

        /// <summary>
        /// Delete custom weapon package and close the editor.
        /// </summary>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="weaponsEditorControls">Controls of Weapon Editor UI.</param>
        /// <param name="weaponsList">ListView where are weapons lines.</param>
        public async Task WeaponEditorDelete(Grid mainControls, Grid weaponsEditorControls, ItemsRepeater weaponsList)
        {
            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customWeaponsFile))
            {
                bool yes = await ShowDialog(Languages.GetString(14999), Languages.GetString(45033), Languages.GetString(39552), true, Languages.GetString(49607));
                if (yes)
                {
                    File.Delete(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customWeaponsFile);
                    WeaponEditorClose(mainControls, weaponsEditorControls, weaponsList);
                }
            }
        }

        /// <summary>
        /// Generate and write field, object or primaryKey node to xml.
        /// </summary>
        /// <param name="xmlDoc">Instance of XmlDocument</param>
        /// <param name="parent">Parent of node</param>
        /// <param name="nodeType">Type field, object or primaryKey</param>
        /// <param name="fieldHash">Hash of field, object or primaryKey</param>
        /// <param name="inputVal">Value for field or primaryKey</param>
        /// <param name="type">Type of field or primaryKey</param>
        /// <param name="replacerAction">Action for replacer</param>
        /// <returns>Generated node, its instance</returns>
        private MIXElement EditorSaveWriteNode(MIXElement parent, int nodeType, string fieldHash, string inputVal = "", string type = "", int replacerAction = 0)
        {
            string nt = "";
            if (nodeType == 0) nt = "object";
            if (nodeType == 1) nt = "field";
            if (nodeType == 2) nt = "primaryKey";

            MIXElement node = new MIXElement(nt, inputVal);
            node.Add(new MIXAttribute("hash", fieldHash));

            if (type != "")
                node.Add(new MIXAttribute("type", type));

            if (replacerAction == 1)
                node.Add(new MIXAttribute("clearNodeBeforeInsert", "1"));

            if (replacerAction == 2)
                node.Add(new MIXAttribute("addNode", "1"));

            parent.Add(node);

            return node;
        }

        /// <summary>
        /// Sets description of selected / hovered editor item.
        /// </summary>
        /// <param name="col">Identification of hovered item.</param>
        /// <param name="desc">Instance of TextBlock where is the text displayed.</param>
        public void EditorSetColumnDesc(string col, TextBlock desc)
        {
            if (col == "")
                desc.Text = "";
            if (col == "firerate")
                desc.Text = ModInstallerData.Languages.GetString(77331);
            if (col == "magsize")
                desc.Text = ModInstallerData.Languages.GetString(21537);
            if (col == "damage")
                desc.Text = ModInstallerData.Languages.GetString(32444);
            if (col == "money")
                desc.Text = ModInstallerData.Languages.GetString(34955);
            if (col == "rp")
                desc.Text = ModInstallerData.Languages.GetString(15964);
            if (col == "perks")
                desc.Text = ModInstallerData.Languages.GetString(70980);
            if (col == "bulletDropDistance")
                desc.Text = ModInstallerData.Languages.GetString(87002);
            if (col == "nearFOV")
                desc.Text = ModInstallerData.Languages.GetString(98002);
            if (col == "itemspring")
                desc.Text = ModInstallerData.Languages.GetString(48200);
            if (col == "itemtitanium")
                desc.Text = ModInstallerData.Languages.GetString(48201);
            if (col == "itemcarbonfiber")
                desc.Text = ModInstallerData.Languages.GetString(48202);
            if (col == "itemgear")
                desc.Text = ModInstallerData.Languages.GetString(48203);
            if (col == "itemcopper")
                desc.Text = ModInstallerData.Languages.GetString(48204);
            if (col == "itemcomponents")
                desc.Text = ModInstallerData.Languages.GetString(48205);
            if (col == "itemcircuitboard")
                desc.Text = ModInstallerData.Languages.GetString(48206);
            if (col == "itemducttape")
                desc.Text = ModInstallerData.Languages.GetString(48207);
            if (col == "itemethanol")
                desc.Text = ModInstallerData.Languages.GetString(48208);
            if (col == "damageSpecial")
                desc.Text = ModInstallerData.Languages.GetString(84201);
            if (col == "zoomfov")
                desc.Text = ModInstallerData.Languages.GetString(32014);
            if (col == "zoomfov2x")
                desc.Text = ModInstallerData.Languages.GetString(55402);
            if (col == "holdbreath")
                desc.Text = ModInstallerData.Languages.GetString(41023);
            if (col == "canswitch")
                desc.Text = ModInstallerData.Languages.GetString(14785);
            if (col == "zoomnearfov")
                desc.Text = ModInstallerData.Languages.GetString(98603);
            if (col == "zoomnearfov2x")
                desc.Text = ModInstallerData.Languages.GetString(47885);
            if (col == "lookspeedmultiplierironsight")
                desc.Text = ModInstallerData.Languages.GetString(10023);
            if (col == "lookspeedmultiplierironsightmouse")
                desc.Text = ModInstallerData.Languages.GetString(99736);
            if (col == "useBulletPhysic")
                desc.Text = ModInstallerData.Languages.GetString(40920);
            if (col == "bulletSpeed")
                desc.Text = ModInstallerData.Languages.GetString(36802);
            if (col == "bulletGravity")
                desc.Text = ModInstallerData.Languages.GetString(80047);
            if (col == "magsizeextended")
                desc.Text = ModInstallerData.Languages.GetString(19320);
            if (col == "weapname")
                desc.Text = ModInstallerData.Languages.GetString(98681);
            if (col == "rewardname")
                desc.Text = ModInstallerData.Languages.GetString(56695);
            if (col == "sightname")
                desc.Text = ModInstallerData.Languages.GetString(98012);
        }
        
        /// <summary>
        /// Load and parse archetypes of sights file. Open Sight Editor UI.
        /// </summary>
        /// <param name="sightsList">ListView where will be inserted sight lines.</param>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="sightsEditorControls">Controls of Sight Editor UI.</param>
        public async Task SightEditorInit(ItemsRepeater sightsList, Grid mainControls, Grid sightsEditorControls)
        {
            MIXDocument convertedXMLUser = null;

            mainControls.IsVisible = false;
            sightsEditorControls.IsVisible = true;
            packageDescription.IsVisible = false;
            watchModifiedFiles = false;

            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customSightFile))
            {
                ZipArchive a3 = ZipFile.OpenRead(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customSightFile);
                ZipArchiveEntry info = a3.Entries.Where(e => e.Name.ToLowerInvariant() == "info_replace.xml").FirstOrDefault();
                Stream stream = info.Open();
                convertedXMLUser = MIXDocument.Load(stream);
                a3.Dispose();
                Logging.Write("SightEditor - Custom sight package found!");
            }

            if (!coreClass.enablePackHash)
            {
                await ShowDialog(Languages.GetString(47012), Languages.GetString(17749, new LangRepl() { { "type", coreClass.FCVer }, { "exefile", coreClass.FCExe } }), Languages.GetString(52086));
                Logging.Write("patch.fat was not found.");
                return;
            }

            Logging.Write("SightEditor - Searching and getting archetype files...");

            string[][] SightsArchetypes = new string[][]
            {
                new string[] { "9015276555641610", "patch", "RIFLES / SNIPER - Tactical Scope" },
                new string[] { "9015276494801984", "patch", "RIFLES / SNIPER - Marksman Sight" },
                new string[] { "9015276494949966", "patch", "RIFLES - Red Dot Sight" },
                new string[] { "9015276495029003", "patch", "RIFLES - Reflex Sight" },
                new string[] { "9015276554293106", "patch", "RIFLES - Optical Sight" },
                new string[] { "9015314413103568", "patch", "RIFLES - Enhanced Ranger" },
                new string[] { "9015276494930309", "patch", "PISTOLS - Red Dot Sight" },
                new string[] { "9015276554273908", "patch", "PISTOLS - Optical Sight" },
                new string[] { "9015276494994491", "patch", "PISTOLS - Reflex Sight" },
                new string[] { "9015280297187418", "patch", "PISTOLS - Marksman Scope" },
                new string[] { "9015276557467535", "patch", "SHOTGUNS - Enhanced Ranger" },
                new string[] { "9015276495045642", "patch", "SHOTGUNS - Reflex Sight" },
                new string[] { "9015281805128347", "patch", "SHOTGUNS - Optical Sight" },
                new string[] { "9015276494959398", "patch", "SHOTGUNS - Red Dot Sight" },
                new string[] { "9015276494939721", "patch", "SUBMACHINE GUNS - Red Dot Sight" },
                new string[] { "9015276494813467", "patch", "SUBMACHINE GUNS - Marksman Sight" },
                new string[] { "9015276495019234", "patch", "SUBMACHINE GUNS - Reflex Sight" },
                new string[] { "9015276554304484", "patch", "SUBMACHINE GUNS - Optical Sight" },
                new string[] { "9015276556213599", "patch", "SNIPER RIFLES - Enhanced Ranger" },
                new string[] { "9015276557546631", "patch", "SNIPER RIFLES - Marksman Scope" },
                new string[] { "9015276557487434", "patch", "SNIPER RIFLES - Long Range Scope" },
                new string[] { "9015276557530571", "patch", "SNIPER RIFLES - MARKSMAN ADV-X SCOPE" },
                new string[] { "9015276497196329", "patch", "MACHINE GUNS - Red Dot Sight" },
                new string[] { "9015276496930003", "patch", "MACHINE GUNS - Reflex Sight" },
                new string[] { "9015276494788476", "patch", "MACHINE GUNS - Marksman Sight" },
                new string[] { "9015276554243969", "patch", "MACHINE GUNS - Optical Sight" },
                new string[] { "9015276556224038", "patch", "MACHINE GUNS - Enhanced Ranger" },
                new string[] { "9015276555630030", "patch", "MACHINE GUNS - Tactical Scope" },
                new string[] { "9015251317319315", "patch", "BOWS - Red Dot Sight" },
                new string[] { "9015251317350999", "patch", "BOWS - Marksman Sight" },
                new string[] { "9015256120937874", "installpkg", "RPG-7 - Tactical Scope" },
                new string[] { "9015266225341901", "patch", "RAT4 - Lock-On Upgrade" }
            };

            await ShowDialogLoading(Languages.GetString(47012), Languages.GetString(55411));

            List<SightEditorArkClass> arks = new();

            BackgroundWorker backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += async delegate (object o, DoWorkEventArgs ea)
            {
                foreach (string[] ark in SightsArchetypes)
                {
                    string arkF = "entityarchetypeslibrary\\" + ark[0] + ".ark.fcb";
                    string fromDatFile = "";

                    string p = "";
                    try
                    {
                        if (ark[1] == "patch")
                        {
                            p = File.Exists(coreClass.FatPath + CoreClass.fatBakExt) ? coreClass.FatPath + CoreClass.fatBakExt : coreClass.FatPath;
                            fromDatFile = coreClass.FCMainModifyFile + ".fat";
                        }
                        else
                        {
                            p = coreClass.FatPath.Replace(coreClass.FCMainModifyFile + ".fat", "worlds" + CoreClass.DS + ark[1] + ".fat");
                            fromDatFile = CoreClass.DS + "worlds" + CoreClass.DS + ark[1] + ".fat";
                        }
                    }
                    catch (Exception ex)
                    {
                        Logging.Write(CoreClass.devNote + ex.ToString());
                        await ShowDialog(Languages.GetString(54002), Languages.GetString(44930), Languages.GetString(52086));
                        return;
                    }

                    byte[] bytes = coreClass.GetFileFromDat(p, arkF);

                    var ms = new MemoryStream(bytes);

                    var bof = new BinaryObjectFile();
                    bof.Deserialize(ms);
                    MIXElement arkBase = BinaryObject.Export(bof);

                    bool exists = false;

                    if (convertedXMLUser != null)
                    {
                        MIXElement u = convertedXMLUser.Root.Descendants("Replace").Where(e => e.Attribute("RequiredFile").Value == arkF).FirstOrDefault();
                        if (u != null)
                        {
                            arkBase = u;
                            exists = true;
                        }
                    }

                    arks.Add(new()
                    {
                        ArkBase = arkBase,
                        ArchetypeFile = arkF,
                        FromDatFile = fromDatFile,
                        Name = ark[2] + ModInstallerDataCore.Helpers.PadString(80),
                        Exist = exists
                    });
                }
            };
            backgroundWorker.RunWorkerCompleted += async delegate (object o, RunWorkerCompletedEventArgs ea)
            {
                List<SightEntry> sightEntries = new List<SightEntry>();

                foreach (SightEditorArkClass ark in arks)
                {
                    string fAdditionalIronsightFOVDegrees = ark.ArkBase.Descendants().Where(e => e.Attribute("hash").Value == "2C114A0D").FirstOrDefault()?.Value ?? "0";
                    string fAdditionalIronsightFOVDegreesZoomX2 = ark.ArkBase.Descendants().Where(e => e.Attribute("hash").Value == "E9658F1C").FirstOrDefault()?.Value ?? "0";
                    string fAdditionalIronsightNearFOVDegrees = ark.ArkBase.Descendants().Where(e => e.Attribute("hash").Value == "974D0403").FirstOrDefault()?.Value ?? "0";
                    string fAdditionalIronsightNearFOVDegreesZoomX2 = ark.ArkBase.Descendants().Where(e => e.Attribute("hash").Value == "7C7CA9AF").FirstOrDefault()?.Value ?? "0";
                    string bEnablesHoldBreath = ark.ArkBase.Descendants().Where(e => e.Attribute("hash").Value == "9A7E385F").FirstOrDefault()?.Value ?? "0";
                    string bCanSwitchIronsight = ark.ArkBase.Descendants().Where(e => e.Attribute("hash").Value == "511D8CA1").FirstOrDefault()?.Value ?? "0";
                    string fLookSpeedMultiplierIronsight = ark.ArkBase.Descendants().Where(e => e.Attribute("hash").Value == "0D485530").FirstOrDefault()?.Value ?? "0";
                    string fLookSpeedMultiplierIronsightMouse = ark.ArkBase.Descendants().Where(e => e.Attribute("hash").Value == "F8217CCA").FirstOrDefault()?.Value ?? "0";

                    SightEntry se;
                    if (ark.Exist)
                        se = new SightEntry
                        {
                            ID = 0,
                            ArchetypeFile = ark.ArchetypeFile,
                            FromDatFile = ark.FromDatFile,
                            Name = ark.Name,
                            Edited = true,
                            ZoomFOV = decimal.Parse(fAdditionalIronsightFOVDegrees, CultureInfo.InvariantCulture),
                            ZoomFOV2X = decimal.Parse(fAdditionalIronsightFOVDegreesZoomX2, CultureInfo.InvariantCulture),
                            ZoomNearFOV = decimal.Parse(fAdditionalIronsightNearFOVDegrees, CultureInfo.InvariantCulture),
                            ZoomNearFOV2X = decimal.Parse(fAdditionalIronsightNearFOVDegreesZoomX2, CultureInfo.InvariantCulture),
                            HoldBreath = int.Parse(bEnablesHoldBreath),
                            CanSwitch = int.Parse(bCanSwitchIronsight),
                            LookSpeedMultiplierIronsight = decimal.Parse(fLookSpeedMultiplierIronsight, CultureInfo.InvariantCulture),
                            LookSpeedMultiplierIronsightMouse = decimal.Parse(fLookSpeedMultiplierIronsightMouse, CultureInfo.InvariantCulture),
                            DefaultZoomFOV = -9999,
                            DefaultZoomFOV2X = -9999,
                            DefaultZoomNearFOV = -9999,
                            DefaultZoomNearFOV2X = -9999,
                            DefaultHoldBreath = -9999,
                            DefaultCanSwitch = -9999,
                            DefaultLookSpeedMultiplierIronsight = -9999,
                            DefaultLookSpeedMultiplierIronsightMouse = -9999
                        };
                    else
                        se = new SightEntry
                        {
                            ID = 0,
                            ArchetypeFile = ark.ArchetypeFile,
                            FromDatFile = ark.FromDatFile,
                            Name = ark.Name,
                            ZoomFOV = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fAdditionalIronsightFOVDegrees)),
                            ZoomFOV2X = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fAdditionalIronsightFOVDegreesZoomX2)),
                            ZoomNearFOV = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fAdditionalIronsightNearFOVDegrees)),
                            ZoomNearFOV2X = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fAdditionalIronsightNearFOVDegreesZoomX2)),
                            HoldBreath = int.Parse(bEnablesHoldBreath),
                            CanSwitch = int.Parse(bCanSwitchIronsight),
                            LookSpeedMultiplierIronsight = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fLookSpeedMultiplierIronsight)),
                            LookSpeedMultiplierIronsightMouse = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fLookSpeedMultiplierIronsightMouse)),
                            DefaultZoomFOV = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fAdditionalIronsightFOVDegrees)),
                            DefaultZoomFOV2X = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fAdditionalIronsightFOVDegreesZoomX2)),
                            DefaultZoomNearFOV = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fAdditionalIronsightNearFOVDegrees)),
                            DefaultZoomNearFOV2X = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fAdditionalIronsightNearFOVDegreesZoomX2)),
                            DefaultHoldBreath = int.Parse(bEnablesHoldBreath),
                            DefaultCanSwitch = int.Parse(bCanSwitchIronsight),
                            DefaultLookSpeedMultiplierIronsight = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fLookSpeedMultiplierIronsight)),
                            DefaultLookSpeedMultiplierIronsightMouse = ModInstallerDataCore.Helpers.DecimalFromHexString(ModInstallerDataCore.Helpers.ReverseHexString(fLookSpeedMultiplierIronsightMouse))
                        };

                    sightEntries.Add(se);
                }

                await HideDialog();

                sightsList.ItemsSource = sightEntries;

                Logging.Write("SightEditor - Opened.");
            };
            backgroundWorker.RunWorkerAsync();
        }

        /// <summary>
        /// Closes Sight Editor.
        /// </summary>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="sightsEditorControls">Controls of Sight Editor UI.</param>
        /// <param name="sightsList">ListView where are sights lines.</param>
        public void SightEditorClose(Grid mainControls, Grid sightsEditorControls, ItemsRepeater sightsList)
        {
            mainControls.IsVisible = true;
            sightsEditorControls.IsVisible = false;
            packageDescription.IsVisible = true;
            watchModifiedFiles = true;

            sightsList.ItemsSource = null;
            weaponEntries = new();
        }

        /// <summary>
        /// Create replacer template and save it.
        /// </summary>
        /// <param name="sightsList">ListView where are sight lines.</param>
        public async Task SightEditorSave(ItemsRepeater sightsList)
        {
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";

            MIXDocument doc = new MIXDocument(new MIXDeclaration("1.0", "utf-8", "yes"));
            MIXElement root = new MIXElement("PackageInfoReplace");

            string g = "";
            if (coreClass.CurrentGame == GameType.FarCry5) g = "FC5";
            if (coreClass.CurrentGame == GameType.FarCryNewDawn) g = "FCND";
            root.Add(new MIXElement("Games", new MIXElement("Game", g)));

            root.Add(new MIXElement("Name", "My Sights"));
            root.Add(new MIXElement("Description", ""));
            root.Add(new MIXElement("Category", "19"));

            MIXElement elReplaces = new MIXElement("Replaces");

            foreach (SightEntry se in sightsList.ItemsSource)
            {
                if (se.ZoomFOV != se.DefaultZoomFOV || se.ZoomFOV2X != se.DefaultZoomFOV2X || se.HoldBreath != se.DefaultHoldBreath || se.CanSwitch != se.DefaultCanSwitch ||
                    se.ZoomNearFOV != se.DefaultZoomNearFOV || se.ZoomNearFOV2X != se.DefaultZoomNearFOV2X || se.LookSpeedMultiplierIronsight != se.DefaultLookSpeedMultiplierIronsight ||
                    se.LookSpeedMultiplierIronsightMouse != se.DefaultLookSpeedMultiplierIronsightMouse)
                {
                    if (se.CanSwitch > 1 || se.CanSwitch < 0)
                        se.CanSwitch = 0;

                    if (se.HoldBreath > 1 || se.HoldBreath < 0)
                        se.HoldBreath = 0;

                    MIXElement elReplace = new MIXElement("Replace", new MIXAttribute("RequiredFile", se.ArchetypeFile));

                    MIXElement fovModifiersNode = EditorSaveWriteNode(elReplace, 0, "3890F0D8");

                    EditorSaveWriteNode(fovModifiersNode, 1, "2C114A0D", se.ZoomFOV.ToString(nfi), "Float32");
                    EditorSaveWriteNode(fovModifiersNode, 1, "E9658F1C", se.ZoomFOV2X.ToString(nfi), "Float32");
                    EditorSaveWriteNode(fovModifiersNode, 1, "511D8CA1", "0" + se.CanSwitch.ToString(), "BinHex");
                    EditorSaveWriteNode(fovModifiersNode, 1, "974D0403", se.ZoomNearFOV.ToString(nfi), "Float32");
                    EditorSaveWriteNode(fovModifiersNode, 1, "7C7CA9AF", se.ZoomNearFOV2X.ToString(nfi), "Float32");

                    MIXElement modifiersNode = EditorSaveWriteNode(elReplace, 0, "D8A9FE73");

                    EditorSaveWriteNode(modifiersNode, 1, "9A7E385F", "0" + se.HoldBreath.ToString(), "BinHex");
                    EditorSaveWriteNode(modifiersNode, 1, "0D485530", se.LookSpeedMultiplierIronsight.ToString(nfi), "Float32");
                    EditorSaveWriteNode(modifiersNode, 1, "F8217CCA", se.LookSpeedMultiplierIronsightMouse.ToString(nfi), "Float32");

                    elReplaces.Add(elReplace);
                }
            }

            root.Add(elReplaces);
            doc.AddRoot(root);

            MemoryStream ms = new MemoryStream();
            doc.Save(ms);
            ms.Seek(0, SeekOrigin.Begin);

            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customSightFile))
                File.Delete(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customSightFile);

            ZipArchive zip = ZipFile.Open(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customSightFile, ZipArchiveMode.Create);

            ZipArchiveEntry ent = zip.CreateEntry("info_replace.xml");
            Stream entryStream = ent.Open();
            ms.CopyTo(entryStream);
            entryStream.Close();

            zip.Dispose();

            Logging.Write("SightEditor - Saved.");
            await ShowDialog(Languages.GetString(47012), Languages.GetString(99842), Languages.GetString(52086));
        }

        /// <summary>
        /// Delete custom sight package and close the editor.
        /// </summary>
        /// <param name="mainControls">Controls of main program.</param>
        /// <param name="sightsEditorControls">Controls of Sight Editor UI.</param>
        /// <param name="sightsList">ListView where are weapons lines.</param>
        public async Task SightEditorDelete(Grid mainControls, Grid sightsEditorControls, ItemsRepeater sightsList)
        {
            if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customSightFile))
            {
                bool yes = await ShowDialog(Languages.GetString(76633), Languages.GetString(88541), Languages.GetString(39552), true, Languages.GetString(49607));
                if (yes)
                {
                    File.Delete(ModInstallerDataCore.Helpers.BaseDir + coreClass.FCModifiedFiles + CoreClass.DS + customSightFile);
                    SightEditorClose(mainControls, sightsEditorControls, sightsList);
                }
            }
        }

        //****************************************************************************************************************************************

        /// <summary>
        /// Convert text with BBcode to HTML and display it in HTML Renderer.
        /// </summary>
        /// <param name="descriptionText">Text with BBcode.</param>
        /// <param name="archiveFileName">Archive filename for reading pictures data.</param>
        private void ParseDescription(string descriptionText, PackageLoadData loadData, string headerPics = "")
        {
            /*string[] descLines = descriptionText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            string formattedText = "";
            int tableStyle = 0;

            foreach (string line in descLines)
            {
                if (line.Contains("[img]"))
                {
                    formattedText = "<Section xml:space=\"preserve\" xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Paragraph>" + formattedText + "</Paragraph></Section>";
                    //packageDescription.Document.Blocks.Add((Section)XamlReader.Parse(formattedText));
                    formattedText = "";

                    string path = line.Replace("[img]", "").Replace("[/img]", "");

                    Image imgMessage = new Image();
                    imgMessage.Source = LoadImage(path, archiveFileName);
                    BlockUIContainer iuc = new BlockUIContainer(imgMessage);
                    //packageDescription.Inlines.Add(iuc);
                    //packageDescription.Inlines.Add("\n");

                    packageDescription.Document.Blocks.Add(iuc);
                    packageDescription.Document.Blocks.Add(new Paragraph(new Run("\n")));
                }
                else
                {
                    string desc = (formattedText == "" || line.Contains("[list]") || line.Contains("[table") ? "" : "\n") + line;

                    // replace program's main color
                    System.Windows.Media.Color a = (System.Windows.Media.Color)Application.Current.FindResource("ui_mainColor");
                    desc = desc.Replace("::main:color::", string.Format("#{0:X2}{1:X2}{2:X2}{3:X2}", a.A, a.R, a.G, a.B));

                    Regex exp;

                    exp = new Regex(@"\[b\](.+?)\[\/b\]");
                    desc = exp.Replace(desc, "<Run FontWeight=\"Bold\">$1</Run>");

                    exp = new Regex(@"\[i\](.+?)\[\/i\]");
                    desc = exp.Replace(desc, "<Run FontStyle=\"Italic\">$1</Run>");

                    exp = new Regex(@"\[u\](.+?)\[\/u\]");
                    desc = exp.Replace(desc, "<Run TextDecorations=\"Underline\">$1</Run>");

                    exp = new Regex(@"\[s\](.+?)\[\/s\]");
                    desc = exp.Replace(desc, "<Run TextDecorations=\"Strikethrough\">$1</Run>");

                    exp = new Regex(@"\[color=([^\]]+)\]([^\]]+)\[\/color\]");
                    desc = exp.Replace(desc, "<Run Foreground=\"$1\">$2</Run>");

                    exp = new Regex(@"\[size=1\]([^\]]+)\[\/size\]");
                    desc = exp.Replace(desc, "<Run FontSize=\"18\">$1</Run>");

                    exp = new Regex(@"\[size=2\]([^\]]+)\[\/size\]");
                    desc = exp.Replace(desc, "<Run FontSize=\"20\">$1</Run>");

                    exp = new Regex(@"\[size=3\]([^\]]+)\[\/size\]");
                    desc = exp.Replace(desc, "<Run FontSize=\"22\">$1</Run>");

                    desc = desc.Replace("</Run></Run></Run>", "</Run>");
                    desc = desc.Replace("</Run></Run>", "</Run>");
                    desc = desc.Replace("><Run ", " ");
                    /*
                    desc = desc.Replace("[b]", "<Bold>");
                    desc = desc.Replace("[/b]", "</Bold>");
                    desc = desc.Replace("[i]", "<Italic>");
                    desc = desc.Replace("[/i]", "</Italic>");
                    desc = desc.Replace("[u]", "<Underline>");
                    desc = desc.Replace("[/u]", "</Underline>");
                    *
                    // list processing
                    desc = desc.Replace("[list]", "</Paragraph><List MarkerStyle=\"Disc\" MarkerOffset=\"1\">");
                    desc = desc.Replace("[/list]", "</List><Paragraph>");

                    desc = desc.Replace("[*]", "<ListItem><Paragraph>");
                    desc += line.Contains("[*]") ? " </Paragraph></ListItem>" : "";

                    // table processing
                    if (line.Contains("[table style=1]"))
                        tableStyle = 1;
                    if (line.Contains("[/table]"))
                        tableStyle = 0;
                    exp = new Regex(@"\[table style=([^\]]+)\]");
                    desc = exp.Replace(desc, "</Paragraph><Table" + (tableStyle == 1 ? " CellSpacing=\"0\"" : "") + ">");
                    desc = desc.Replace("[table]", "</Paragraph><Table>");
                    desc = desc.Replace("[/table]", "</Table><Paragraph>");
                    desc = desc.Replace("[td]", "<TableRowGroup><TableRow>");
                    desc = desc.Replace("[/td]", "</TableRow></TableRowGroup>");
                    desc = desc.Replace("[tr]", "<TableCell" + (tableStyle == 1 ? " BorderBrush=\"Gray\" BorderThickness=\"1\"" : "") + "><Paragraph>");
                    desc = desc.Replace("[/tr]", "</Paragraph></TableCell>");
                    desc = desc.Replace("[cols]", "<Table.Columns>");
                    desc = desc.Replace("[/cols]", "</Table.Columns>");

                    exp = new Regex(@"\[col=([^\]]+)\]");
                    desc = exp.Replace(desc, "<TableColumn Width=\"$1\" />");
                    desc = desc.Replace("[col]", "<TableColumn />");

                    desc = desc.Replace("&", "&amp;");

                    formattedText += desc;

                    //Attached.SetFormattedText(packageDescription, desc);
                    //string formattedText = string.Format("<Span xml:space=\"preserve\" xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">{0}</Span>", desc);
                    /*using (var xmlReader = XmlReader.Create(new StringReader(formattedText)))
                    {
                        var result = (Span)XamlReader.Load(xmlReader);
                        packageDescription.Inlines.Add(result);
                    }
                    packageDescription.Inlines.Add("\n");*

                    //myFlowDoc.Blocks.Add(new Paragraph(new Run("\n")));
                }
            }

            formattedText = "<Section xml:space=\"preserve\" xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Paragraph>" + formattedText + "</Paragraph></Section>";
            packageDescription.Document.Blocks.Add((Section)XamlReader.Parse(formattedText));
            packageDescription.Document.Blocks.Add(new Paragraph(new Run("\n")));
            */

            string conv = descriptionText;

            conv = conv.Replace("::modified:files::", coreClass.FCModifiedFiles);
            conv = conv.Replace("::settings:file::", FCSettingsFileBase);
            conv = conv.Replace("::saves:file::", FCSavesFile);
            conv = conv.Replace("::game:exe::", coreClass.FCExe);
            conv = conv.Replace("::mi:exe::", CoreClass.MIExeMain);

            // replace program's main color
            conv = conv.Replace("::main:color::", mainColor);
            conv = conv.Replace("::header:color::", headerColor);
            conv = conv.Replace("::text:color::", textColor);
            conv = conv.Replace("::red:color::", redColor);
            string css = packageDescriptionCss.Replace("::main:color::", mainColor).Replace("::header:color::", headerColor).Replace("::text:color::", textColor).Replace("::red:color::", redColor);

            conv = Cyotek.Web.BbCodeFormatter.BbCodeProcessor.Format(conv);

            conv = headerPics + conv;

            if (conv.Contains("[/imgpath]"))
            {
                Regex regex = new Regex(@"\[imgpath].+?\[/imgpath]*");
                foreach (Match match in regex.Matches(conv))
                {
                    string path = match.Value.Replace("[imgpath]", "").Replace("[/imgpath]", "");
                    string pic = LoadImageFromPackageToFile(path, loadData);
                    conv = conv.Replace(match.Value, pic);
                }
            }

            if (conv.Contains("[hdrimgpath]"))
            {
                string pic = LoadImageFromResourcesToFile();
                conv = conv.Replace("[hdrimgpath]", pic);
            }

            conv = conv.Replace("\n", "");

            DescriptionAreaStyle(conv, css);
        }

        /// <summary>
        /// Insert a HTML string to description area.
        /// </summary>
        /// <param name="text">HTML string</param>
        /// <param name="css">Custom CSS</param>
        private void DescriptionAreaStyle(string text, string css)
        {
            Dispatcher.UIThread.InvokeAsync(() =>
            {
                packageDescription.Text = "<html><head><style type=\"text/css\">" + css + "</style></head><body>" + text + "</body></html>";
            });

            // pictures are sometimes loaded with wrong height, this will ensure that pictures will be displayed corectly
            /*Thread thread = new Thread(new ThreadStart(delegate ()
            {
                Thread.Sleep(10);
                window.Dispatcher.Invoke(() => packageDescription.InvalidateVisual());
            }));
            thread.Name = "thread-UpdateText";
            thread.Start();*/
        }
        
        /// <summary>
        /// Handles link click in description area.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private async void OnLinkClicked(object sender, TheArtOfDev.HtmlRenderer.Avalonia.HtmlRendererRoutedEventArgs<TheArtOfDev.HtmlRenderer.Core.Entities.HtmlLinkClickedEventArgs> args)
        {
            if (args.Event.Attributes.ContainsKey("isHeader") && args.Event.Attributes["isHeader"] == "1")
            {
                if (args.Event.Link == "")
                    return;

                if (File.Exists(args.Event.Link))
                {
                    byte[] pic = File.ReadAllBytes(args.Event.Link);
                    ShowHeaderPictureViewer(true, LoadPicture(pic));
                }
                else
                {
                    Logging.Write("Picture " + args.Event.Link + " was not found!");
                }

                args.Event.Handled = true;
            }

            if (args.Event.Link.StartsWith("select_deps"))
            {
                await SelectDependencyPackages(args.Event.Link);

                args.Event.Handled = true;
            }
        }

        /*private BitmapImage LoadImage(string picture, string packageFilename)
        {
            byte[] imageData = new byte[] { };

            ZipArchive archive = ZipFile.OpenRead(packageFilename);

            ZipArchiveEntry zipEntry = archive.Entries.Where(e => e.Name.ToLowerInvariant() == picture.ToLowerInvariant().Trim()).SingleOrDefault();

            Stream zipInput = zipEntry.Open();
            var ms = new MemoryStream();
            zipInput.CopyTo(ms);
            imageData = ms.ToArray();

            archive.Dispose();

            if (imageData == null || imageData.Length == 0) return null;
            var image = new BitmapImage();
            using (var mem = new MemoryStream(imageData))
            {
                mem.Position = 0;
                image.BeginInit();
                image.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = null;
                image.StreamSource = mem;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }*/

        /// <summary>
        /// Converts a picture from bytes to BitmapImage.
        /// </summary>
        /// <param name="imageData">Picture bytes.</param>
        /// <returns>BitmapImage</returns>
        private Bitmap LoadPicture(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0) return null;
            using var mem = new MemoryStream(imageData);
            var image = new Bitmap(mem);
            return image;
        }

        /*private string LoadImageFromPackageToBase64(string picture, string packageFilename)
        {
            byte[] imageData = new byte[] { };

            ZipArchive archive = ZipFile.OpenRead(packageFilename);

            ZipArchiveEntry zipEntry = archive.Entries.Where(e => e.Name.ToLowerInvariant() == picture.ToLowerInvariant().Trim()).SingleOrDefault();

            Stream zipInput = zipEntry.Open();
            var ms = new MemoryStream();
            zipInput.CopyTo(ms);
            imageData = ms.ToArray();

            archive.Dispose();

            return "data:image/" + Path.GetExtension(picture).Replace(".", "") + ";base64," + Convert.ToBase64String(imageData);
        }*/

        /// <summary>
        /// Save a picture from package to temp folder and return its path.
        /// </summary>
        /// <param name="picture">Name of picture file.</param>
        /// <param name="packageFilename">Name of package where the picture is located.</param>
        /// <returns>Picture path</returns>
        private string LoadImageFromPackageToFile(string picture, PackageLoadData loadData)
        {
            string f = tempDir + "tmp" + CRC32.Hash(picture) + CRC32.Hash(loadData.FileName);

            if (cachedPics.Contains(f))
                return f;

            byte[] imageData = Array.Empty<byte>();

            PackageArchive archive = PackageArchive.LoadArchive(loadData);

            PackageArchiveEntry entry = archive.Entries.Where(e => e.Name.ToLowerInvariant() == picture.ToLowerInvariant().Trim()).SingleOrDefault();

            if (entry == null)
            {
                Logging.Write("Picture " + picture + " was not found in " + loadData.FileName);
                return picture;
            }

           /* var ms = new MemoryStream();
            entry.Open().CopyTo(ms);
            ms.Seek(0, SeekOrigin.Begin);
            Assembly assembly = window.GetType().Assembly;
            Stream stream = assembly.GetManifestResourceStream(assembly.GetName().Name + "." + selResF + ".Resources.Textures." + "viewer_mask_e.png");

            //entry.ExtractToFile(f, true);
            File.WriteAllBytes(f, Helpers.ApplyMask2(ms, stream));*/

            entry.ExtractToFile(f, true);

            archive.Dispose();

            cachedPics.Add(f);

            return f;
        }

        /// <summary>
        /// Save a picture from resources to temp folder and return its path.
        /// </summary>
        /// <returns>Picture path</returns>
        private string LoadImageFromResourcesToFile()
        {
            string f = tempDir + "tmp" + CRC32.Hash("hdrpic");

            if (cachedPics.Contains(f))
                return f;

            string pic_tx = "";
            if (coreClass.CurrentGame == GameType.FarCry2) pic_tx = "_fc2";
            if (coreClass.CurrentGame == GameType.FarCry3) pic_tx = "_fc3";
            if (coreClass.CurrentGame == GameType.FarCry4) pic_tx = "_fc4";
            if (coreClass.CurrentGame == GameType.FarCryPrimal) pic_tx = "_fcp";
            if (coreClass.CurrentGame == GameType.FarCry6) pic_tx = "_fc6";
            if (coreClass.CurrentGame == GameType.FarCryNewDawn) pic_tx = "_nd";

            Stream stream = AssetLoader.Open(new Uri("avares://" + window.GetType().Assembly.GetName().Name + "/" + coreClass.selResF + "/Resources/Textures/tx_picture_outer" + pic_tx + ".png"));

            FileStream outputFileStream = new FileStream(f, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
            stream.CopyTo(outputFileStream);
            outputFileStream.Close();

            cachedPics.Add(f);

            return f;
        }

        /*
        /// <summary>
        /// Enables blur under a window.
        /// </summary>
        public void EnableBlur()
        {
            var windowHelper = new WindowInteropHelper(window);

            var accent = new AccentPolicy();
            accent.AccentState = AccentState.ACCENT_ENABLE_BLURBEHIND;
            //accent.GradientColor = ((uint)255 << 24) | (0x990000 & 0xFFFFFF);

            var accentStructSize = Marshal.SizeOf(accent);

            var accentPtr = Marshal.AllocHGlobal(accentStructSize);
            Marshal.StructureToPtr(accent, accentPtr, false);

            var data = new WindowCompositionAttributeData();
            data.Attribute = WindowCompositionAttribute.WCA_ACCENT_POLICY;
            data.SizeOfData = accentStructSize;
            data.Data = accentPtr;

            SetWindowCompositionAttribute(windowHelper.Handle, ref data);

            Marshal.FreeHGlobal(accentPtr);
        }
        */

        /// <summary>
        /// Open a console window.
        /// </summary>
        private void GetConsole()
        {
            /*AllocConsole();
            IntPtr stdHandle = GetStdHandle(STD_OUTPUT_HANDLE);
            Microsoft.Win32.SafeHandles.SafeFileHandle safeFileHandle = new Microsoft.Win32.SafeHandles.SafeFileHandle(stdHandle, true);
            FileStream fileStream = new FileStream(safeFileHandle, FileAccess.Write);
            StreamWriter standardOutput = new StreamWriter(fileStream, Encoding.ASCII)
            {
                AutoFlush = true
            };
            Console.SetOut(standardOutput);*/
        }

        /// <summary>
        /// Due to some reports in logs, taskbar setting needs own function with checking.
        /// </summary>
        /// <param name="state">0 - disable, 1 - working, 2 - error</param>
        private void TaskbarStatus(int state)
        {
            /*try
            {
                var windowHelper = window.TryGetPlatformHandle(); //new WindowInteropHelper(window);

                if (state == 0)
                {
                    //taskBarItemInfo.ProgressState = TaskbarItemProgressState.None;
                    //MassEffectModManagerCore.modmanager.helpers.TaskbarHelper.SetProgressState(Microsoft.WindowsAPICodePack.Taskbar.TaskbarProgressBarState.NoProgress);
                    _taskbarList.SetProgressState(windowHelper.Handle, TaskbarProgressBarStatus.NoProgress);
                }
                if (state == 1)
                {
                    //taskBarItemInfo.ProgressState = TaskbarItemProgressState.Indeterminate;
                    //MassEffectModManagerCore.modmanager.helpers.TaskbarHelper.SetProgressState(Microsoft.WindowsAPICodePack.Taskbar.TaskbarProgressBarState.Indeterminate);
                    _taskbarList.SetProgressState(windowHelper.Handle, TaskbarProgressBarStatus.Indeterminate);
                }
                if (state == 2)
                {
                    //taskBarItemInfo.ProgressState = TaskbarItemProgressState.Error;
                    //taskBarItemInfo.ProgressValue = 100;
                    //MassEffectModManagerCore.modmanager.helpers.TaskbarHelper.SetProgressState(Microsoft.WindowsAPICodePack.Taskbar.TaskbarProgressBarState.Error);
                    //MassEffectModManagerCore.modmanager.helpers.TaskbarHelper.SetProgress(100);
                    _taskbarList.SetProgressState(windowHelper.Handle, TaskbarProgressBarStatus.Error);
                    _taskbarList.SetProgressValue(windowHelper.Handle, 100, 100);
                }
                if (state == 3)
                {
                    _taskbarList.SetProgressState(windowHelper.Handle, TaskbarProgressBarStatus.Paused);
                    _taskbarList.SetProgressValue(windowHelper.Handle, 100, 100);
                }
            }
            catch (Exception ex)
            {
                Logging.Write("Error on taskbar progress." + devNote + ex.ToString());
            }*/
        }

        /// <summary>
        /// Flash the app on taskbar.
        /// </summary>
        public void Flash()
        {
            /*FLASHWINFO fw = new FLASHWINFO();

            fw.cbSize = Convert.ToUInt32(Marshal.SizeOf(typeof(FLASHWINFO)));
            fw.hwnd = window.TryGetPlatformHandle().Handle;
            fw.dwFlags = FLASHW_ALL | FLASHW_TIMERNOFG;
            fw.uCount = UInt32.MaxValue;

            FlashWindowEx(ref fw);*/
        }

        /// <summary>
        /// Clears Mod Installer temp dir.
        /// </summary>
        /// <param name="tempDir"></param>
        private void ClearTempDir(string tempDir)
        {
            try
            {
                DirectoryInfo di = new DirectoryInfo(tempDir);

                foreach (FileInfo file in di.GetFiles())
                {
                    file.Delete();
                }
                foreach (DirectoryInfo dir in di.GetDirectories())
                {
                    dir.Delete(true);
                }
            }
            catch (Exception ex)
            {
                Logging.Write("Error when cleaning TEMP dir!" + CoreClass.devNote + ex.ToString());
            }
        }

        public static MIXElement GetConfig(string requestedElement)
        {
            if (!File.Exists(ModInstallerDataCore.Helpers.BaseDir + ModInstallerDataCore.CoreClass.MIBinariesFolder + CoreClass.MIDataFile))
            {
                Logging.Write("Main data file doesn't exist!");
                Environment.Exit(0);
            }

            MIXElement returnEl = null;

            ZipArchive archive = ZipFile.OpenRead(ModInstallerDataCore.Helpers.BaseDir + ModInstallerDataCore.CoreClass.MIBinariesFolder + CoreClass.MIDataFile);

            ZipArchiveEntry mainConfig = archive.Entries.Where(a => a.FullName == CoreClass.configFile).SingleOrDefault();

            if (mainConfig != null)
            {
                Stream mainConfigStream = mainConfig.Open();
                MIXDocument doc = MIXDocument.Load(mainConfigStream);
                MIXElement root = doc.Element("ModInstaller");

                returnEl = root.Element(requestedElement);
            }

            archive.Dispose();

            return returnEl;
        }

        /*private string BuyLinks(int type)
        {
            string data = "";

            if (type == 0) data = Encoding.UTF8.GetString(new byte[] {0x44, 0x65, 0x74, 0x65, 0x63, 0x74, 0x65, 0x64, 0x20, 0x70, 0x69, 0x72, 0x61, 0x74, 0x65, 0x64, 0x20, 0x67, 0x61, 0x6D, 0x65, 0x2E });

            if (type > 0)
            {
                if (coreClass.CurrentGame == GameType.FarCry2)
                {
                    if (type == 1)
                        data = "";

                    if (type == 2)
                        data = "";
                }
                if (coreClass.CurrentGame == GameType.FarCry3)
                {
                    if (type == 1)
                        data = "https://store.ubi.com/us/far-cry-3/575ffd98a3be1633568b4d6c.html?lang=en_US";

                    if (type == 2)
                        data = "https://store.steampowered.com/app/220240/Far_Cry_3/";
                }
                if (coreClass.CurrentGame == GameType.FarCry4)
                {
                    if (type == 1)
                        data = "https://store.ubi.com/us/far-cry-4/56c4947a88a7e300458b45e2.html?lang=en_US";

                    if (type == 2)
                        data = "https://store.steampowered.com/app/298110/Far_Cry_4/";
                }
                if (coreClass.CurrentGame == GameType.FarCryPrimal)
                {
                    if (type == 1)
                        data = "https://store.ubi.com/us/far-cry-primal/575ffdd2a3be1633568b5018.html?lang=en_US";

                    if (type == 2)
                        data = "https://store.steampowered.com/app/371660/Far_Cry_Primal/";
                }
                if (coreClass.CurrentGame == GameType.FarCry5)
                {
                    if (type == 1)
                        data = "https://store.ubi.com/us/far-cry--5/591567f6ca1a6460388b4568.html?lang=en_US";

                    if (type == 2)
                        data = "https://store.steampowered.com/app/552520/Far_Cry_5/";
                }
                if (coreClass.CurrentGame == GameType.FarCryNewDawn)
                {
                    if (type == 1)
                        data = "https://store.ubi.com/us/far-cry-new-dawn/5bf319696b54a4ddc91e8843.html?lang=en_US";

                    if (type == 2)
                        data = "https://store.steampowered.com/app/939960/Far_Cry_New_Dawn/";
                }
                if (coreClass.CurrentGame == GameType.FarCry6)
                {
                    if (type == 1)
                        data = "https://store.ubi.com/us/far-cry-6/5ecd2c925cdf9a1528a8c1d1.html?lang=en_US";

                    if (type == 2)
                        data = "https://store.epicgames.com/en-US/p/far-cry-6";
                }

                Process.Start(new ProcessStartInfo(data)
                {
                    UseShellExecute = true,
                    Verb = "open"
                });

                return "";
            }

            return data;
        }*/
        
        /// <summary>
        /// Loads multithread settings from config.xml
        /// </summary>
        private void LoadMultithreadSettings()
        {
            IEnumerable<MIXElement> multithreadsConfig = GetConfig("Multithreads").Elements("Multithread");
            //multithreadVerifyDll1 = int.Parse(multithreadsConfig.Where(e => e.Attribute("name").Value == "VerifyDll1").Single().Value);
            double verifyDll = double.Parse(multithreadsConfig.Where(e => e.Attribute("name").Value == "VerifyDll").Single().Value, CultureInfo.InvariantCulture);
            double verifyDat = double.Parse(multithreadsConfig.Where(e => e.Attribute("name").Value == "VerifyDat").Single().Value, CultureInfo.InvariantCulture);
            double packages = double.Parse(multithreadsConfig.Where(e => e.Attribute("name").Value == "Packages").Single().Value, CultureInfo.InvariantCulture);
            double packing = double.Parse(multithreadsConfig.Where(e => e.Attribute("name").Value == "Packing").Single().Value, CultureInfo.InvariantCulture);

            int coreCount = Environment.ProcessorCount;

            coreClass.multithreadVerifyDll2 = (int)(coreCount * verifyDll);
            coreClass.multithreadVerifyDat = (int)(coreCount * verifyDat);
            coreClass.multithreadPackages = (int)(coreCount * packages);
            coreClass.multithreadPacking = (int)(coreCount * packing);

            if (coreClass.multithreadVerifyDll2 <= 0) coreClass.multithreadVerifyDll2 = 1;
            if (coreClass.multithreadVerifyDat <= 0) coreClass.multithreadVerifyDat = 1;
            if (coreClass.multithreadPackages <= 0) coreClass.multithreadPackages = 1;
            if (coreClass.multithreadPacking <= 0) coreClass.multithreadPacking = 1;

            Logging.Write($"MultithreadSettings:{Environment.NewLine}-ProcessorCount: {coreCount}{Environment.NewLine}-VerifyDLL: {coreClass.multithreadVerifyDll2}{Environment.NewLine}-VerifyDat: {coreClass.multithreadVerifyDat}{Environment.NewLine}-Packages: {coreClass.multithreadPackages}{Environment.NewLine}-Packing: {coreClass.multithreadPacking}");
        }

        private void CreateBackup()
        {
            MIXDocument doc = null;

            string a = ModInstallerDataCore.Helpers.BaseDir + MIBackupRoot + "backups.xml";
            if (File.Exists(a))
            {
                doc = MIXDocument.Load(a);
            }
            else
            {
                doc = new MIXDocument();
                doc.AddRoot(new("Backups"));
            }

            {
                foreach (var settFile in CoreClass.settingsFiles)
                {
                    if (settFile != "")
                    {
                        DirectoryInfo directoryInfo = new DirectoryInfo(ModInstallerDataCore.Helpers.BaseDir);
                        FileInfo[] settingsFiles = directoryInfo.GetFiles(settFile + "*.xml");
                        foreach (var sf in settingsFiles)
                        {
                            File.Copy(sf.FullName, ModInstallerDataCore.Helpers.BaseDir + MIBackupRoot + CoreClass.DS + MIBackup + CoreClass.DS + sf.Name);
                        }
                    }
                }

                foreach (var savFile in savesBFiles)
                {
                    if (savFile != "")
                    {
                        if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + savFile))
                            File.Copy(ModInstallerDataCore.Helpers.BaseDir + savFile, ModInstallerDataCore.Helpers.BaseDir + MIBackupRoot + CoreClass.DS + MIBackup + CoreClass.DS + savFile);
                    }
                }

                doc.Element("Backups").Add(new MIXElement("Backup", new MIXAttribute("Name", MIBackup)));
                doc.Save(a);
            }

            {
                var bkps = doc.Element("Backups").Elements("Backup");
                if (bkps.Count() < 21) return;

                int rem = bkps.Count() - 20;

                foreach (var bkp in bkps)
                {
                    string b = ModInstallerDataCore.Helpers.BaseDir + MIBackupRoot + CoreClass.DS + bkp.Attribute("Name").Value;
                    if (Directory.Exists(b))
                    {
                        Directory.Delete(b, true);
                        bkp.Remove();
                    }

                    rem--;

                    if (rem <= 0)
                        break;
                }
                doc.Save(a);
            }
        }

        public static bool SyncExists()
        {
            return File.Exists(ModInstallerDataCore.Helpers.BaseDir + "Backup.xml");
        }

        /*private static byte[] backupLoginSalt = new byte[] {
            0xa0, 0xaf, 0x79, 0xe5, 0x96, 0xcd, 0xc8, 0x15, 0x24, 0x6c, 0xed, 0xfd, 0x54, 0x17, 0x2f, 0xe5,
            0xf1, 0x70, 0xbb, 0x78, 0x4f, 0xba, 0x19, 0x05, 0x67, 0xe2, 0xb5, 0xc2, 0xda, 0x74, 0x02, 0x09
        };*/
        private static byte[] backupLoginPassword = new byte[] {
            0xba, 0x42, 0xb1, 0xb6, 0xac, 0x7b, 0x74, 0xe5, 0xbd, 0x6c, 0xdb, 0x8d, 0x4a, 0xee, 0x43, 0x00,
            0xb4, 0x92, 0x55, 0xbc, 0x80, 0xdb, 0x1b, 0xba, 0x9c, 0xdc, 0x5a, 0x12, 0xda, 0x8d, 0x05, 0x10
        };

        public static void SyncSave(string host, string user, string pass, Action<string> after)
        {
            string err = "";

            BackgroundWorker backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
            {
                try
                {
                    using var conn = new FtpClient(host, user, pass);
                    conn.Config.EncryptionMode = FtpEncryptionMode.Explicit;
                    conn.Config.ValidateAnyCertificate = true;
                    conn.Config.RetryAttempts = 3;
                    conn.Connect();

                    if (!conn.IsConnected)
                    {
                        err = Languages.GetString(31258);
                        throw new Exception(CoreClass.devNote + "Can't connect to FTP.");
                    }

                    if (!conn.IsAuthenticated)
                    {
                        err = Languages.GetString(35055);
                        throw new Exception(CoreClass.devNote + "Can't authenticate to FTP.");
                    }

                    conn.Dispose();

                    string enc(string input)
                    {
                        byte[] str = Encoding.UTF8.GetBytes(input);
                        byte[] backupLoginSalt = new byte[32];

                        RandomNumberGenerator rng = RandomNumberGenerator.Create();
                        rng.GetBytes(backupLoginSalt);

                        PasswordDeriveBytes pdb = new PasswordDeriveBytes(backupLoginPassword, backupLoginSalt);
                        Aes aes = Aes.Create();
                        aes.Key = pdb.GetBytes(aes.KeySize / 8);
                        aes.IV = pdb.GetBytes(aes.BlockSize / 8);

                        using var csms = new MemoryStream();

                        CryptoStream cs = new CryptoStream(csms, aes.CreateEncryptor(), CryptoStreamMode.Write);
                        cs.Write(str, 0, str.Length);
                        cs.Close();

                        using var ms = new MemoryStream();
                        ms.WriteBytes(backupLoginSalt);
                        ms.WriteBytes(csms.ToArray());
                        ms.Close();

                        return ms.ToArray().ByteArrayToHexViaLookup32();
                    }

                    MIXElement r = new("Backup");
                    r.Add(new MIXElement("FTPHost", enc(host)));
                    r.Add(new MIXElement("FTPUser", enc(user)));
                    r.Add(new MIXElement("FTPPass", enc(pass)));

                    MIXDocument doc = new(new MIXDeclaration("1.0", "utf-8", "yes"));
                    doc.AddRoot(r);
                    doc.Save(ModInstallerDataCore.Helpers.BaseDir + "Backup.xml");

                    err = Languages.GetString(32808);
                }
                catch (Exception ex)
                {
                    Logging.Write(CoreClass.devNote + ex.ToString());
                    err = Languages.GetString(25103);
                }
            };
            backgroundWorker.RunWorkerCompleted += delegate (object o, RunWorkerCompletedEventArgs ea)
            {
                after(err);
            };
            backgroundWorker.RunWorkerAsync();
        }

        public static void SyncSettings(int op, Action<string> after)
        {
            string dec(string input)
            {
                byte[] inputBytes = input.StringToByteArray();

                using MemoryStream ms = new(inputBytes);
                byte[] backupLoginSalt = ms.ReadBytes(32);
                byte[] data = ms.ReadBytes((int)ms.Length - 32);

                PasswordDeriveBytes pdb = new PasswordDeriveBytes(backupLoginPassword, backupLoginSalt);
                Aes aes = Aes.Create();
                aes.Key = pdb.GetBytes(aes.KeySize / 8);
                aes.IV = pdb.GetBytes(aes.BlockSize / 8);

                using var csms = new MemoryStream();

                CryptoStream cs = new CryptoStream(csms, aes.CreateDecryptor(), CryptoStreamMode.Write);
                cs.Write(data, 0, data.Length);
                cs.Close();

                return Encoding.UTF8.GetString(csms.ToArray());
            }

            //ShowDialogLoading("savegame manager", "syncing saves, please wait..."); //Languages.GetString(90327), Languages.GetString(29703)
            string err = "";
            MIXDocument doc = MIXDocument.Load(ModInstallerDataCore.Helpers.BaseDir + "Backup.xml");
            var r = doc.Element("Backup");
            string host = dec(r.Element("FTPHost").Value);
            string user = dec(r.Element("FTPUser").Value);
            string pass = dec(r.Element("FTPPass").Value);

            BackgroundWorker backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
            {
                try
                {
                    using var conn = new FtpClient(host, user, pass);
                    conn.Config.EncryptionMode = FtpEncryptionMode.Explicit;
                    conn.Config.ValidateAnyCertificate = true;
                    conn.Config.RetryAttempts = 3;
                    conn.Connect();

                    if (!conn.IsConnected)
                    {
                        err = Languages.GetString(31258);
                        throw new Exception(CoreClass.devNote + "Can't connect to FTP.");
                    }

                    if (!conn.IsAuthenticated)
                    {
                        err = Languages.GetString(35055);
                        throw new Exception(CoreClass.devNote + "Can't authenticate to FTP.");
                    }

                    List<string> filesToSync = new();

                    foreach (var savFile in savesBFiles)
                        if (savFile != "")
                            filesToSync.Add(savFile);

                    foreach (var settFile in CoreClass.settingsFiles)
                    {
                        if (settFile != "")
                        {
                            DirectoryInfo directoryInfo = new DirectoryInfo(ModInstallerDataCore.Helpers.BaseDir);
                            FileInfo[] settingsFiles = directoryInfo.GetFiles(settFile + "*.xml");
                            foreach (FileInfo settingsFile in settingsFiles)
                            {
                                filesToSync.Add(settingsFile.Name);
                            }
                        }
                    }

                    string ph = SavesFTPPath + "/";
                    string timestampFile = ph + "upload.xml";

                    if (op == 0)
                    {
                        if (conn.DirectoryExists(ph) && !conn.FileExists(timestampFile))
                            conn.DeleteDirectory(ph);

                        if (!conn.DirectoryExists(ph))
                        {
                            conn.CreateDirectory(ph);

                            MIXElement files = new("ModInstallerSaves");

                            foreach (var fts in filesToSync)
                            {
                                if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + fts))
                                {
                                    files.Add(new MIXElement("File", new MIXAttribute("Name", fts), new MIXAttribute("MD5", CoreClass.CalculateMD5File(ModInstallerDataCore.Helpers.BaseDir + fts, true))));
                                    conn.UploadFile(ModInstallerDataCore.Helpers.BaseDir + fts, ph + fts, FtpRemoteExists.Overwrite);
                                }
                            }

                            MIXDocument doc = new(new MIXDeclaration("1.0", "utf-8", "yes"));
                            doc.AddRoot(files);

                            var ms = new MemoryStream();
                            doc.Save(ms);
                            ms.Seek(0, SeekOrigin.Begin);
                            conn.UploadStream(ms, timestampFile, FtpRemoteExists.Overwrite);
                        }
                        else if (conn.FileExists(timestampFile))
                        {
                            conn.DownloadBytes(out byte[] f, timestampFile);

                            var doc = MIXDocument.Parse(f);
                            IEnumerable<MIXElement> el = doc.Element("ModInstallerSaves").Elements("File");

                            bool edit = false;

                            if (el != null && el.Any())
                            {
                                foreach (var ff in el)
                                {
                                    string fNameA = ff.Attribute("Name").Value;
                                    string fName = ModInstallerDataCore.Helpers.BaseDir + fNameA;

                                    if (File.Exists(fName))
                                    {
                                        var localMD5 = CoreClass.CalculateMD5File(fName, true);
                                        if (localMD5 != ff.Attribute("MD5").Value)
                                        {
                                            conn.UploadFile(fName, ph + fNameA, FtpRemoteExists.Overwrite);
                                            ff.Attribute("MD5").Value = localMD5;
                                            edit = true;
                                        }
                                    }
                                    else
                                    {
                                        conn.DeleteFile(ph + fNameA);
                                        ff.Remove();
                                        edit = true;
                                    }
                                }
                            }

                            if (edit)
                            {
                                var ms = new MemoryStream();
                                doc.Save(ms);
                                ms.Seek(0, SeekOrigin.Begin);
                                conn.UploadStream(ms, timestampFile, FtpRemoteExists.Overwrite);
                            }
                        }
                    }

                    if (op == 1)
                    {
                        if (!conn.DirectoryExists(ph) || !conn.FileExists(timestampFile))
                            return;

                        conn.DownloadBytes(out byte[] f, timestampFile);

                        var doc = MIXDocument.Parse(f);
                        IEnumerable<MIXElement> el = doc.Element("ModInstallerSaves").Elements("File");

                        if (el != null && el.Any())
                        {
                            foreach (var ff in el)
                            {
                                string fNameA = ff.Attribute("Name").Value;
                                string fName = ModInstallerDataCore.Helpers.BaseDir + fNameA;
                                if (File.Exists(fName))
                                {
                                    var localMD5 = CoreClass.CalculateMD5File(fName, true);
                                    if (localMD5 != ff.Attribute("MD5").Value)
                                        conn.DownloadFile(fName, ph + fNameA, FtpLocalExists.Overwrite);
                                }
                                else
                                    conn.DownloadFile(fName, ph + fNameA, FtpLocalExists.Overwrite);
                            }

                            foreach (var fts in filesToSync)
                            {
                                if (File.Exists(ModInstallerDataCore.Helpers.BaseDir + fts))
                                {
                                    var a = el.Any(x => x.Attribute("Name").Value == fts);
                                    if (!a)
                                        File.Delete(ModInstallerDataCore.Helpers.BaseDir + fts);
                                }
                            }
                        }
                    }

                    conn.Dispose();

                    err = Languages.GetString(68260);
                }
                catch (Exception ex)
                {
                    Logging.Write(CoreClass.devNote + ex.ToString());
                    err = Languages.GetString(25103);
                }

                /*List<string> filesToSync = new();
                filesToSync.Add(savesBFiles[(int)coreClass.CurrentGame]);

                DirectoryInfo directoryInfo = new DirectoryInfo(ModInstallerDataCore.Helpers.BaseDir);
                FileInfo[] settingsFiles = directoryInfo.GetFiles(FCSettingsFile + "*.xml");

                foreach (var sf in settingsFiles)
                    filesToSync.Add(sf.Name);

                string ph = SavesFTPPath + "/";
                string timestampFile = ph + "upload.xml";

                if (tag == "button_syncup")
                {
                    MIXDocument doc = null;

                    MIXElement files = new(coreClass.CurrentGame.StringFromGameType());

                    foreach (var fts in filesToSync)
                        files.Add(new MIXElement("File", new MIXAttribute("Name", fts), new MIXAttribute("MD5", coreClass.CalculateMD5File(ModInstallerDataCore.Helpers.BaseDir + fts, true))));

                    if (!conn.DirectoryExists(ph) || !conn.FileExists(timestampFile))
                    {
                        if (!conn.DirectoryExists(ph))
                            conn.CreateDirectory(ph);

                        doc = new();
                        doc.AddRoot(new("ModInstallerSaves", files));
                    }
                    else
                    {
                        conn.DownloadBytes(out byte[] f, timestampFile);
                        doc = MIXDocument.Parse(f);

                        var el = doc.Element("ModInstallerSaves").Element(coreClass.CurrentGame.StringFromGameType());

                        el?.Remove();

                        doc.Element("ModInstallerSaves").Add(files);
                    }

                    foreach (var fts in filesToSync)
                        conn.UploadFile(ModInstallerDataCore.Helpers.BaseDir + fts, ph + fts, FtpRemoteExists.Overwrite);

                    var ms = new MemoryStream();
                    doc.Save(ms);
                    ms.Seek(0, SeekOrigin.Begin);
                    conn.UploadStream(ms, timestampFile, FtpRemoteExists.Overwrite);
                }

                if (tag == "button_syncdown")
                {
                    if (!conn.DirectoryExists(ph) || !conn.FileExists(timestampFile))
                        return;

                    conn.DownloadBytes(out byte[] f, timestampFile);

                    var doc = MIXDocument.Parse(f);
                    MIXElement el = doc.Element("ModInstallerSaves").Element(coreClass.CurrentGame.StringFromGameType());

                    if (el != null)
                    {
                        foreach (var ff in el.Elements("File"))
                        {
                            string fNameA = ff.Attribute("Name").Value;
                            string fName = ModInstallerDataCore.Helpers.BaseDir + fNameA;
                            if (File.Exists(fName))
                            {
                                var localMD5 = coreClass.CalculateMD5File(fName, true);
                                if (localMD5 != ff.Attribute("MD5").Value)
                                    conn.DownloadFile(fName, ph + fNameA, FtpLocalExists.Overwrite);
                            }
                            else
                                conn.DownloadFile(fName, ph + fNameA, FtpLocalExists.Overwrite);
                        }
                    }
                }

                conn.Dispose();*/

                /*string locL = ModInstallerDataCore.Helpers.BaseDir + savesBFiles[(int)coreClass.CurrentGame];
                string ph = SavesFTPPath + "/";
                string locR = ph + savesBFiles[(int)coreClass.CurrentGame];
                string timestampFile = ph + "upload.xml";

                string md5Local = coreClass.CalculateMD5File(locL, true);

                if (op == 0)
                {
                    MIXDocument doc = null;

                    if (!conn.DirectoryExists(ph) || !conn.FileExists(timestampFile))
                    {
                        if (!conn.DirectoryExists(ph))
                            conn.CreateDirectory(ph);

                        doc = new();
                        doc.AddRoot(new("ModInstallerSaves", new MIXElement(coreClass.CurrentGame.StringFromGameType(), md5Local)));
                    }
                    else
                    {
                        conn.DownloadBytes(out byte[] f, timestampFile);
                        doc = MIXDocument.Parse(f);
                        var el = doc.Element("ModInstallerSaves").Element(coreClass.CurrentGame.StringFromGameType());
                        if (el != null)
                            el.Value = md5Local;
                        else
                            doc.Element("ModInstallerSaves").Add(new MIXElement(coreClass.CurrentGame.StringFromGameType(), md5Local));
                    }

                    conn.UploadFile(locL, locR, FtpRemoteExists.Overwrite);

                    var ms = new MemoryStream();
                    doc.Save(ms);
                    ms.Seek(0, SeekOrigin.Begin);
                    conn.UploadStream(ms, timestampFile, FtpRemoteExists.Overwrite);
                }

                if (op == 1)
                {
                    if (!conn.DirectoryExists(ph) || !conn.FileExists(timestampFile))
                        return;

                    conn.DownloadBytes(out byte[] f, timestampFile);

                    var doc = MIXDocument.Parse(f);
                    MIXElement el = doc.Element("ModInstallerSaves").Element(coreClass.CurrentGame.StringFromGameType());

                    if (el != null)
                    {
                        if (md5Local != el.Value)
                        {
                            conn.DownloadFile(locL, locR, FtpLocalExists.Overwrite);
                        }
                    }
                }

                conn.Dispose();*/
            };
            backgroundWorker.RunWorkerCompleted += delegate (object o, RunWorkerCompletedEventArgs ea)
            {
                //HideDialog();
                after(err);
            };
            backgroundWorker.RunWorkerAsync();
        }

        //****************************************************************************************************************************************

        private int easterEggLost = -10;
        private Timer easterEggLostTimer;

        private async Task EasterEggLost(TextBox term)
        {
            if (term.Text == "4 8 15 16 23 42")
            {
                if (easterEggLost == -10)
                {
                    await ShowDialog("Easter Egg", "You found an easter egg. So, you want to save the world? OK then, put here the numbers every 108 minutes.\nGood luck.", Languages.GetString(52086));
                    easterEggLostTimer = new Timer(_ => EasterEggLost_Tick(), null, 0, 1000);
                }
                easterEggLost = 6480 + 30;

                term.Text = "";
            }
        }

        private void EasterEggLost_Tick()
        {
            Dispatcher.UIThread.InvokeAsync(() =>
            {
                if (easterEggLost < 60)
                    window.Topmost = true;
                else
                    window.Topmost = false;

                if (easterEggLost < 0)
                    langEntryHeader.Text = "000 00";
                else
                    langEntryHeader.Text = (easterEggLost / 60).ToString("D3") + " " + (easterEggLost < 240 ? TimeSpan.FromSeconds(easterEggLost).ToString(@"ss") : "00");

                if (easterEggLost < 240)
                    Flash();
            });

            if (easterEggLost == -5)
                Process.GetCurrentProcess().Kill();

            easterEggLost--;
        }

        public void EasterEggSnow(Image snow)
        {
            if (enableSnowEasterEgg == 0)
                return;

            string date = DateTime.Now.ToString("MM-dd");
            Dictionary<string, int> snowData = new()
            {
                { "12-20", 1000 },
                { "12-21", 1000 },
                { "12-22", 2000 },
                { "12-23", 3000 },
                { "12-24", 3000 },
                { "12-25", 3000 },
                { "12-26", 3000 },
                { "12-27", 2000 },
                { "12-28", 1000 },
                { "12-29", 2000 },
                { "12-30", 3000 },
                { "12-31", 3000 },
            };

            if (enableSnowEasterEgg == 3000)
            {
                snowData.Clear();
                snowData.Add(date, 3000);
            }

            if (snowData.ContainsKey(date))
            {
                var _viewModel = new SnowViewModel(snow, snowData[date]);

                if (coreClass.CurrentGame == GameType.FarCry2)
                    _viewModel.Lines.Add(new() { X = 0.194, Y = 0.104, W = 140, H = 1, Color = Colors.Black });

                if (coreClass.CurrentGame == GameType.FarCry5)
                    _viewModel.Lines.Add(new() { X = 0.194, Y = 0.104, W = 140, H = 1, Color = Colors.Black });

                if (coreClass.CurrentGame == GameType.FarCry6)
                    _viewModel.Lines.Add(new() { X = 0.19, Y = 0.125, W = 140, H = 1, Color = Colors.Black });

                if (coreClass.CurrentGame == GameType.FarCryNewDawn)
                {
                    _viewModel.Lines.Add(new() { X = 0.196, Y = 0.104, W = 140, H = 1, Color = Colors.Black });
                    _viewModel.Lines.Add(new() { X = 0, Y = 0.95, W = 800, H = 2, Color = Colors.Black });
                }

                if (coreClass.CurrentGame == GameType.FarCry4)
                    _viewModel.Lines.Add(new() { X = 0.194, Y = 0.104, W = 140, H = 1, Color = Colors.Black });

                if (coreClass.CurrentGame == GameType.FarCryPrimal)
                    _viewModel.Lines.Add(new() { X = 0.196, Y = 0.108, W = 142, H = 1, Color = Colors.Black });

                if (coreClass.CurrentGame == GameType.FarCry3)
                    _viewModel.Lines.Add(new() { X = 0.194, Y = 0.100, W = 140, H = 1, Color = Colors.Black });
            }
        }
    }
}
