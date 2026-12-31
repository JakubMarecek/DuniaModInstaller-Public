using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using FCModInstaller;
using ModInstallerDataCore;
using System;
using System.Threading.Tasks;
using TheArtOfDev.HtmlRenderer.Avalonia;

namespace DuniaModInstaller
{
    public class ModInstallerWindowBase : Window
    {
        public GameType CurrentGame = GameType.Invalid;

        public TextBlock dialog_header;
        public Button? dialog_header_btn = null;
        public NavButton button_ok;
        public NavButton button_nok;
        public NavButton button_cancel;
        public TextBox dialog_input;
        public TextBlock dialog_desc;
        public Grid animGrid;
        public Path progressBar;
        public Image? WarnIcon = null;
        public ContentControl loadingPic1;
        public ContentControl? loadingPic2 = null;
        public ContentControl? loadingPic3 = null;

        public Grid firstRunControls;
        public ItemsControl ic;
        public HtmlPanel packageDescription;
        public Image headerPictureViewer;
        public Grid headerPictureViewerBg;
        public ScrollViewer packageOptionScrollView;
        public Label packageOptionHeader;
        public Button SavesButton;
        public NavButton button_scripts;
        public NavButton button_conflicting;
        public NavButton button_pack;
        public Button UpdateButton;
        public TextBlock langEntryHeader;
        public TextBlock versionText;
        public Image backgroundImage;
        public NavButton button_restore;
        public NavButton button_run;
        public NavButton button_run2;
        public Button minimizeButton;
        public Grid noPkgsText;
        public StackPanel internalOptionsList;
        public Grid mainControls;
        public Grid mainControlsMain;
        public ItemsControl fric_langs;
        public ItemsControl fric_settings;
        public Label fi_settings_header;
        public ItemsControl wic;
        public Image snow;
        public MITextBox search_input;
        public MITextBox script_search_input;
        public NavButton? button_editor = null;
        public NavButton? button_resave= null;
        public NavButton? button_sesave= null;
        public NavButton? button_wesave = null;
        public NavButton? button_redelete= null;
        public NavButton? button_sedelete= null;
        public NavButton? button_wedelete = null;
        public Label langEntryLastSave;
        public NavButton button_sadd;
        public NavButton button_sdel;
        public NavButton button_sren;
        public NavButton button_ip_apply;
        public Button? buttonEditor1= null;
        public Button? buttonEditor2= null;
        public Button? buttonEditor3 = null;
        public Button? buttonEditorBack = null;
        public TextBlock? langEntrySelEditor = null;
        public MITextBox? weaponsListSearch = null;
        public MITextBox? rewardsListSearch = null;
        public TextBlock noPkgsTextC1;
        public TextBlock noPkgsTextC2;
        public Button button_wclose;
        public Button closeButton2;
        public Grid mainControlsInstalledPkgs;
        public Button button_ipclose;
        public Button? button_weclose = null;
        public Button? button_reclose = null;
        public Button? button_seclose = null;
        public Button closeButton;
        public NavButton button_fi_continue;
        public Grid wikiControls;
        public Grid mainGrid;
        public TextBlock packageInstallText;
        public Grid savesControls;
        public ItemsControl savesList;
        public TextBlock lastSave;
        public Button profilePath;
        public Button expandButton;
        public Grid ExpandMenu;
        public Grid? selectEditorControls = null;
        public Grid? weaponsEditorControls = null;
        public ItemsRepeater? weaponsList = null;
        public TextBlock? editorListColumnDesc = null;
        public Grid scriptsControls;
        public Grid? rewardEditorControls = null;
        public ItemsRepeater? rewardsList = null;
        public Grid? sightsEditorControls = null;
        public ItemsRepeater? sightsList = null;
        public Grid? parentGrid = null;
        public Image? ScriptLoading = null;

        //****************************************************************************************************************************************

        private async Task<bool> ShowDialog(string DialogHeader, string DialogDescription, string DialogOK, bool DialogNOKShow = false, string DialogNOK = "", bool DialogInput = false, bool DialogOKShow = true, bool DialogLoadingVisible = false)
        {
            if (mainClass != null)
                mainClass.Flash();

            ModInstallerData.MainClass.loadingDialog = DialogLoadingVisible;

            if (dialog_header_btn != null)
                dialog_header_btn.Content = CurrentGame == GameType.FarCry3 ? DialogHeader.ToLowerInvariant() : DialogHeader;
            else
                dialog_header.Text = CurrentGame == GameType.FarCry3 ? DialogHeader.ToLowerInvariant() : DialogHeader;
            button_ok.Content = DialogOK;
            button_nok.Content = DialogNOK;
            button_ok.IsVisible = DialogOKShow;
            button_nok.IsVisible = DialogNOKShow;
            dialog_input.IsVisible = DialogInput;
            dialog_desc.Text = DialogDescription;

            DialogOpen();

            while (IsDialogOpened)
            {
                await Task.Delay(25);
            }

            return resultd == true;
        }

        private async Task<(bool, string)> ShowInputDialog(string DialogHeader, string DialogDescription, string DialogOK, string DialogNOK)
        {
            mainClass.Flash();

            ModInstallerData.MainClass.loadingDialog = false;

            if (dialog_header_btn != null)
                dialog_header_btn.Content = CurrentGame == GameType.FarCry3 ? DialogHeader.ToLowerInvariant() : DialogHeader;
            else
                dialog_header.Text = CurrentGame == GameType.FarCry3 ? DialogHeader.ToLowerInvariant() : DialogHeader;
            button_ok.Content = DialogOK;
            button_nok.Content = DialogNOK;
            button_ok.IsVisible = true;
            button_nok.IsVisible = true;
            dialog_input.IsVisible = true;
            dialog_desc.Text = DialogDescription;
            dialog_input.Text = "";

            DialogOpen();

            while (IsDialogOpened)
            {
                await Task.Delay(25);
            }

            return (resultd == true, dialog_input.Text);
        }

        private async Task ShowDialogLoading(string DialogHeader, string DialogDescription, string DialogCancelBtn = "", string DialogCancelHeader = "", string DialogCancelText = "")
        {
            ModInstallerData.MainClass.loadingDialog = true;

            if (dialog_header_btn != null)
                dialog_header_btn.Content = CurrentGame == GameType.FarCry3 ? DialogHeader.ToLowerInvariant() : DialogHeader;
            else
                dialog_header.Text = CurrentGame == GameType.FarCry3 ? DialogHeader.ToLowerInvariant() : DialogHeader;
            button_ok.Content = "";
            button_nok.Content = "";
            button_ok.IsVisible = false;
            button_nok.IsVisible = false;
            dialog_input.IsVisible = false;
            dialog_desc.Text = DialogDescription;
            dialogCancelHeader = DialogCancelHeader;
            dialogCancelText = DialogCancelText;
            dialogCancelBtn = DialogCancelBtn;

            DialogOpen();

            while (LoadingDialogAnim)
            {
                await Task.Delay(25);
            }
        }

        private bool IsDialogOpened = false;
        private bool LoadingDialogAnim = false;
        private double progress = 50;
        bool? resultd = null;
        string dialogCancelText = "";
        string dialogCancelHeader = "";
        string dialogCancelBtn = "";
        DispatcherTimer dispatcherTimerDialog;
        DispatcherTimer dispatcherTimerDialog2;
        ContentControl loadingPic;

        private void DialogOpen()
        {
            IsDialogOpened = true;

            animGrid.IsVisible = true;
            if (parentGrid != null)
            {
                parentGrid.Classes.Clear();
                parentGrid.Classes.Add("FadeInAnim");
            }
            else
            {
                animGrid.Classes.Clear();
                animGrid.Classes.Add("FadeInAnim");
            }

            button_ok.IsEnabled = true;
            button_nok.IsEnabled = true;
            button_cancel.IsEnabled = true;
            button_cancel.IsVisible = false;

            progress = 50;
            progressBar.IsVisible = false;
            if (WarnIcon != null) WarnIcon.IsVisible = true;
            if (ScriptLoading != null) ScriptLoading.IsVisible = false;

            Random rnd = new();
            int a = rnd.Next(1, 4);
            loadingPic = loadingPic1;
            if (a == 2 && loadingPic2 != null) loadingPic = loadingPic2;
            if (a == 3 && loadingPic3 != null) loadingPic = loadingPic3;

            FocusManager?.ClearFocus();

            if (ModInstallerData.MainClass.loadingDialog)
            {
                LoadingDialogAnim = true;
                if (WarnIcon != null) WarnIcon.IsVisible = false;
                if (ScriptLoading != null) ScriptLoading.IsVisible = true;
                loadingPic.IsVisible = true;
                animGrid.Cursor = new Cursor(StandardCursorType.Wait);

                dispatcherTimerDialog = new DispatcherTimer();
                dispatcherTimerDialog.Tick += new EventHandler(dispatcherTimer_Tick);
                dispatcherTimerDialog.Interval = new TimeSpan(0, 0, ModInstallerData.MainClass.progressValue > 0 ? 0 : 15);
                dispatcherTimerDialog.Start();

                dispatcherTimerDialog2 = new DispatcherTimer();
                dispatcherTimerDialog2.Tick += new EventHandler(dispatcherTimer2_Tick);
                dispatcherTimerDialog2.Interval = new TimeSpan(0, 0, 5);
                dispatcherTimerDialog2.Start();

                //Cursor = Cursors.Wait;

                if (dialogCancelBtn != "")
                {
                    button_cancel.IsVisible = true;
                    button_cancel.Content = dialogCancelBtn;
                    if (ScriptLoading != null) ScriptLoading.IsVisible = false;
                }
            }

            DispatcherTimer dispatcherTimerLn = new DispatcherTimer();
            dispatcherTimerLn.Tick += (s, e) => {
                dispatcherTimerLn.Stop();
                LoadingDialogAnim = false;
            };
            dispatcherTimerLn.Interval = new TimeSpan(0, 0, 0, 0, 1000);
            dispatcherTimerLn.Start();
        }

        private void dispatcherTimer_Tick(object? sender, EventArgs e)
        {
            int size = 50;

            if (CurrentGame == GameType.FarCry2 ||
                CurrentGame == GameType.FarCry3 ||
                CurrentGame == GameType.FarCry4 ||
                CurrentGame == GameType.FarCry5) size = 60;

            dispatcherTimerDialog.Interval = new TimeSpan(0, 0, 0, 0, ModInstallerData.MainClass.progressValue > 0 ? 100 : 1000);
            //progressBar.Value = ModInstallerData.MainClass.progressValue > 0 ? ModInstallerData.MainClass.progressValue : progress;
            ModInstallerData.Helpers.CreateArcSeg(progressBar, ModInstallerData.MainClass.progressValue > 0 ? ModInstallerData.MainClass.progressValue : progress, size);
            progressBar.IsVisible = true;
            progress += (100 / progress) - 1;

            if (ModInstallerData.MainClass.updaterFile != "")
            {
                dialog_desc.Text = ModInstallerData.MainClass.updaterFile;
            }
        }

        private void dispatcherTimer2_Tick(object? sender, EventArgs e)
        {
            if (ModInstallerData.MainClass.updaterFile == "")
            {
                dialog_desc.Text = ModInstallerData.MainClass.LoadingTextSelect(dialog_desc.Text);
            }
        }

        private async Task DialogClose()
        {
            button_ok.IsEnabled = false;
            button_nok.IsEnabled = false;
            button_cancel.IsEnabled = false;

            FocusManager?.ClearFocus();

            while (LoadingDialogAnim)
            {
                await Task.Delay(25);
            }

            LoadingDialogAnim = true;

            if (parentGrid != null)
            {
                parentGrid.Classes.Clear();
                parentGrid.Classes.Add("FadeOutAnim");
            }
            else
            {
                animGrid.Classes.Clear();
                animGrid.Classes.Add("FadeOutAnim");
            }
            animGrid.Cursor = new Cursor(StandardCursorType.Arrow);

            if (dispatcherTimerDialog != null)
                dispatcherTimerDialog.Stop();
            if (dispatcherTimerDialog2 != null)
                dispatcherTimerDialog2.Stop();

            DispatcherTimer dispatcherTimer = new DispatcherTimer();
            dispatcherTimer.Tick += (s, e) => {
                dispatcherTimer.Stop();

                IsDialogOpened = false;
                ModInstallerData.MainClass.loadingDialog = false;
                LoadingDialogAnim = false;

                animGrid.IsVisible = false;
                loadingPic.IsVisible = false;
            };
            dispatcherTimer.Interval = new TimeSpan(0, 0, 0, 0, 400);
            dispatcherTimer.Start();

            while (LoadingDialogAnim)
            {
                await Task.Delay(25);
            }
        }

        public async void button_ok_Click(object sender, RoutedEventArgs e)
        {
            resultd = true;
            await DialogClose();
        }

        public async void button_nok_Click(object sender, RoutedEventArgs e)
        {
            resultd = false;
            await DialogClose();
        }

        public void button_cancel_Click(object sender, RoutedEventArgs e)
        {
            CoreClass.cancelPacking = true;

            dialog_desc.Text = dialogCancelText;
            dialog_header.Text = dialogCancelHeader;
            button_cancel.IsVisible = false;
        }

        //****************************************************************************************************************************************

        ModInstallerData.MainClass mainClass;

        private bool wiki = false;
        private bool saves = false;
        private bool scripts = false;
        private bool weaponsEditor = false;
        private bool rewardEditor = false;
        private bool sightEditor = false;
        private bool editor = false;
        bool firstRun = false;

        private long savesSelected = -1;

        public ModInstallerWindowBase()
        {
            AddHandler(DragDrop.DropEvent, main_Drop);
            AddHandler(DragDrop.DragEnterEvent, Grid_DragEnter);
            AddHandler(DragDrop.DragLeaveEvent, Grid_DragLeave);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            ModInstallerData.Keyboard.Keys.Add(e.Key);
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            ModInstallerData.Keyboard.Keys.Remove(e.Key);
            base.OnKeyUp(e);

            //await ShowDialog("header", "desc", "ok", false, "", false, true, true);
        }

        public void MainWindow_Deactivated(object sender, EventArgs e)
        {
            ModInstallerData.Keyboard.Clear();
        }

        public async void MainWindow_Closing(object sender, WindowClosingEventArgs e)
        {
            if (firstRunControls.IsVisible == false)
            {
                await mainClass.CloseWindow();
            }
        }

        public async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            mainClass = new ModInstallerData.MainClass(
                CurrentGame,
                ic,
                this,
                packageDescription,
                headerPictureViewer,
                headerPictureViewerBg,
                packageOptionScrollView,
                packageOptionHeader,
                SavesButton,
                button_scripts,
                button_conflicting,
                button_pack,
                UpdateButton,
                langEntryHeader,
                versionText,
                backgroundImage,
                button_restore,
                button_run,
                button_run2,
                minimizeButton,
                noPkgsText,
                internalOptionsList,
                ShowDialog,
                ShowInputDialog,
                ShowDialogLoading,
                DialogClose);

            /*byte[] a = System.IO.File.ReadAllBytes("oasisstrings.oasis.bin");
            byte[] b = mainClass.sharedFunctions.ReplacePackage_ProccessOnFile("oasisstrings.oasis.bin", a);
            return;*/

            //XDocument doc = XDocument.Load("oasisstrings.oasis.bin.converted.xml");
            //mainClass.sharedFunctions.ConfigIDChecker("", doc, null, true, false);

            mainControls.IsVisible = true;
            mainControlsMain.IsVisible = true;

            firstRun = mainClass.PrepareFirstRunWindow(fric_langs, fric_settings, fi_settings_header, mainControls, firstRunControls);
            if (!firstRun)
                await PostInit();

            //ShowDialogLoading("header", "desc", "cancel", "cancel header", "cancel text");

            if (!firstRun)
            {
                await mainClass.InitWindow(wic);
                mainClass.EasterEggSnow(snow);
            }
        }

        private async Task PostInit()
        {
            if (CurrentGame == GameType.FarCry2) langEntryHeader.Text = ModInstallerData.Languages.GetString(34902);
            if (CurrentGame == GameType.FarCry3) langEntryHeader.Text = ModInstallerData.Languages.GetString(40387);
            if (CurrentGame == GameType.FarCry4) langEntryHeader.Text = ModInstallerData.Languages.GetString(98017).ToUpper();
            if (CurrentGame == GameType.FarCryPrimal) langEntryHeader.Text = ModInstallerData.Languages.GetString(56498).ToUpper();
            if (CurrentGame == GameType.FarCry5) langEntryHeader.Text = ModInstallerData.Languages.GetString(52202);
            if (CurrentGame == GameType.FarCryNewDawn) langEntryHeader.Text = ModInstallerData.Languages.GetString(52203);
            if (CurrentGame == GameType.FarCry6) langEntryHeader.Text = ModInstallerData.Languages.GetString(70328).ToUpper();

            search_input.Tag = ModInstallerData.Languages.GetString(48670);
            script_search_input.Tag = ModInstallerData.Languages.GetString(48670);
            packageOptionHeader.Content = ModInstallerData.Languages.GetString(90924).ToUpper();
            if (button_editor != null) button_editor.Content = ModInstallerData.Languages.GetString(65459);
            button_run.Content = ModInstallerData.Languages.GetString(12577);
            //button_clear.Content = ModInstallerData.Languages.GetString(!90202);
            button_scripts.Content = ModInstallerData.Languages.GetString(56846);
            button_restore.Content = ModInstallerData.Languages.GetString(51365);
            button_pack.Content = ModInstallerData.Languages.GetString(53162);
            button_conflicting.Content = ModInstallerData.Languages.GetString(48922);

            //langEntryNameHeaderW.Header = ModInstallerData.Languages.GetString(!98681);
            if (button_wesave != null) button_wesave.Content = ModInstallerData.Languages.GetString(26588);
            if (button_wedelete != null) button_wedelete.Content = ModInstallerData.Languages.GetString(14999);

            //langEntryProfile.Content = ModInstallerData.Languages.GetString(!96523).ToUpper();
            //profilePath.Tag = ModInstallerData.Languages.GetString(!22450);
            langEntryLastSave.Content = ModInstallerData.Languages.GetString(42304).ToUpper();
            button_run2.Content = ModInstallerData.Languages.GetString(12577);
            button_sadd.Content = ModInstallerData.Languages.GetString(15523);
            button_sdel.Content = ModInstallerData.Languages.GetString(45572);
            button_sren.Content = ModInstallerData.Languages.GetString(56050);

            button_ip_apply.Content = ModInstallerData.Languages.GetString(86740);

            if (buttonEditor1 != null) buttonEditor1.Content = ModInstallerData.Languages.GetString(11573);
            if (buttonEditor2 != null) buttonEditor2.Content = ModInstallerData.Languages.GetString(93213);
            if (buttonEditor3 != null) buttonEditor3.Content = ModInstallerData.Languages.GetString(47012);
            if (buttonEditorBack != null) buttonEditorBack.Content = ModInstallerData.Languages.GetString(88327);
            if (langEntrySelEditor != null) langEntrySelEditor.Text = ModInstallerData.Languages.GetString(75226);
            if (weaponsListSearch != null) weaponsListSearch.Tag = ModInstallerData.Languages.GetString(63258);

            if (button_resave != null) button_resave.Content = ModInstallerData.Languages.GetString(89860);
            if (button_redelete != null) button_redelete.Content = ModInstallerData.Languages.GetString(78200);

            if (button_sesave != null) button_sesave.Content = ModInstallerData.Languages.GetString(76632);
            if (button_sedelete != null) button_sedelete.Content = ModInstallerData.Languages.GetString(76633);

            noPkgsTextC1.Text = ModInstallerData.Languages.GetString(48345);
            noPkgsTextC2.Text = ModInstallerData.Languages.GetString(68725);

            if (firstRun)
            {
                await mainClass.InitWindow(wic);
                mainClass.EasterEggSnow(snow);
            }

            if (mainClass.currentLanguage == "chs" && CurrentGame == GameType.FarCryPrimal)
            {
                langEntryHeader.Classes.Add("Header_FCZ_F");
                packageInstallText.Classes.Add("Header_FCZ_F");
            }
        }

        public void Window_MouseDown(object sender, PointerPressedEventArgs e)
        {
            var props = e.GetCurrentPoint(this).Properties;
            if (props.IsLeftButtonPressed && e.ClickCount == 1)
            {
                Cursor = new Cursor(StandardCursorType.SizeAll);
                BeginMoveDrag(e);
                Cursor = new Cursor(StandardCursorType.Arrow);
            }

            if (props.IsLeftButtonPressed && e.ClickCount == 2)
                if (WindowState == WindowState.Normal)
                    WindowState = WindowState.Maximized;
                else if (WindowState == WindowState.Maximized)
                    WindowState = WindowState.Normal;
        }

        public void Window_MouseUp(object sender, PointerReleasedEventArgs e)
        {
        }

        public void Button_exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        public async void Button_run_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.RunTheGame();
        }

        public void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (IsDialogOpened)
            {
                if (!ModInstallerData.MainClass.loadingDialog)
                {
                    if (button_nok.IsVisible == true)
                        if (e.Key == Key.Escape)
                            button_nok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                    if (button_ok.IsVisible == true)
                        if (e.Key == Key.Space)
                            button_ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                }
                if (button_cancel.IsVisible == true)
                    if (e.Key == Key.Escape)
                        button_cancel.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            else
            {
                if (search_input.IsFocused || (weaponsListSearch != null && weaponsListSearch.IsFocused) || (rewardsListSearch != null && rewardsListSearch.IsFocused)) return;
                if (headerPictureViewerBg.IsVisible == true) return;
                switch (e.Key)
                {
                    case Key.Escape:
                        if (wiki)
                            button_wclose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (saves)
                            closeButton2.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (scripts)
                            button_scripts.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (mainControlsInstalledPkgs.IsVisible == true)
                            button_ipclose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (weaponsEditor)
                            button_weclose?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (rewardEditor)
                            button_reclose?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (sightEditor)
                            button_seclose?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (editor)
                            buttonEditorBack?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else
                            closeButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        break;
                    case Key.Enter:
                        if (weaponsEditor)
                            button_wesave?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        if (rewardEditor)
                            button_resave?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        if (sightEditor)
                            button_sesave?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        break;
                    case Key.W:
                        if (!wiki && !editor && !weaponsEditor && !sightEditor && !rewardEditor && !saves && !scripts && mainControlsInstalledPkgs.IsVisible == false && firstRunControls.IsVisible == false && !mainClass.gameIsRunning)
                            button_pack.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        break;
                    case Key.R:
                        if (!wiki && !editor && !weaponsEditor && !sightEditor && !rewardEditor && !saves && !scripts && mainControlsInstalledPkgs.IsVisible == false && firstRunControls.IsVisible == false)
                            button_editor?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (saves)
                            button_sren.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        break;
                    case Key.F:
                        if (!wiki && !editor && !weaponsEditor && !sightEditor && !rewardEditor && !scripts && firstRunControls.IsVisible == false && mainControlsInstalledPkgs.IsVisible == false)
                            button_run.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (firstRunControls.IsVisible == true)
                            button_fi_continue.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (mainControlsInstalledPkgs.IsVisible == true)
                            button_ip_apply.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        break;
                    case Key.C:
                        if (!wiki && !editor && !weaponsEditor && !sightEditor && !rewardEditor && !saves && !scripts && mainControlsInstalledPkgs.IsVisible == false && firstRunControls.IsVisible == false)
                            button_scripts.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        break;
                    case Key.P:
                        if (!wiki && !editor && !weaponsEditor && !sightEditor && !rewardEditor && !saves && !scripts && mainControlsInstalledPkgs.IsVisible == false && firstRunControls.IsVisible == false && !mainClass.gameIsRunning)
                            button_restore.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        break;
                    case Key.A:
                        if (saves)
                            button_sadd.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        break;
                    case Key.T:
                        if (button_conflicting.IsVisible == true)
                            button_conflicting.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        break;
                    case Key.Delete:
                        if (saves)
                            button_sdel.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (weaponsEditor)
                            button_wedelete?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (rewardEditor)
                            button_redelete?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        else if (sightEditor)
                            button_sedelete?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        break;
                    default:
                        break;
                }
            }
        }

        public void Button_MouseEnter(object sender, PointerEventArgs e)
        {
            mainClass.BuildPackageDescription(sender);
        }

        public async void Button_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.HandlePkgSelect(sender, false);
        }

        public async void Button_MouseDoubleClick(object sender, PointerPressedEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                await mainClass.HandlePkgSelect(sender, true);
                e.Handled = true;
            }
        }

        public async void Button_pack_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.Pack();
        }

        public async void Button_clear_Click(object sender, RoutedEventArgs e)
        {
            mainClass.LoadSettings(true);
            await mainClass.LoadPackages(true);
        }

        public async void Button_restore_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.RestorePatchFiles();
        }

        public async void Search_input_TextChanged(object sender, TextChangedEventArgs e)
        {
            await mainClass.SearchPackages(search_input);
        }

        public void Search_input_MouseEnter(object sender, PointerEventArgs e)
        {
            var txb = sender as TextBox;
            txb.Focus();
            mainClass.UIHelpDescriptions("search_field");
        }

        public void Button_editor_MouseEnter(object sender, PointerEventArgs e)
        {
            var btn = sender as Button;
            mainClass.UIHelpDescriptions(btn.Tag.ToString());
        }

        public void Button_editor_MouseLeave(object sender, PointerEventArgs e)
        {
            mainClass.UIHelpDescriptions("");
        }

        public void HeaderPictureViewerBg_MouseUp(object sender, PointerReleasedEventArgs e)
        {
            mainClass.ShowHeaderPictureViewer(false, null);
        }

        public void WikiButton_Click(object sender, RoutedEventArgs e)
        {
            mainClass.WikiToggle(true, mainControls, wikiControls);
            wiki = true;
            DragDrop.SetAllowDrop(mainGrid, false);
        }

        public void Button_wclose_Click(object sender, RoutedEventArgs e)
        {
            mainClass.WikiToggle(false, mainControls, wikiControls);
            wiki = false;
            DragDrop.SetAllowDrop(mainGrid, true);
        }

        public void wButton_MouseEnter(object sender, PointerEventArgs e)
        {
            var btn = sender as Button;
            mainClass.WikiParseDescription(btn);
        }

        private async void main_Drop(object? sender, DragEventArgs e)
        {
            packageInstallText.IsVisible = false;
            headerPictureViewerBg.IsVisible = false;
            await mainClass.DragDropInstallFile(e);
        }

        private void Grid_DragEnter(object? sender, DragEventArgs e)
        {
            packageInstallText.Text = mainClass.DragDropInstallFileText(e);
            packageInstallText.IsVisible = true;
            headerPictureViewerBg.IsVisible = true;
        }

        private void Grid_DragLeave(object? sender, DragEventArgs e)
        {
            packageInstallText.IsVisible = false;
            headerPictureViewerBg.IsVisible = false;
        }

        public void mainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (mainClass != null)
                mainClass.ResizeWindow();
        }

        public async void SavesButton_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.SavesToggle(true, mainControls, savesControls, savesList, lastSave, profilePath);
            saves = true;
            DragDrop.SetAllowDrop(mainGrid, false);
        }

        public void sButton_MouseEnter(object sender, PointerEventArgs e)
        {
            var btn = sender as Button;

            bool isNumeric = long.TryParse(btn.Tag as string, out long tag);
            if (!isNumeric) return;

            mainClass.SavesParseDescription(tag);
            savesSelected = tag;
        }

        public void ProfilePath_MouseEnter(object sender, PointerEventArgs e)
        {
            var btn = sender as Button;
            mainClass.UIHelpDescriptions("profile_path");
        }

        public void ProfilePath_MouseLeave(object sender, PointerEventArgs e)
        {
            mainClass.UIHelpDescriptions("");
        }

        public async void ProfilePath_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.SelectProfilePath(profilePath);
        }

        public async void Button_sdel_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.SavesDelete(savesSelected, savesList);
        }

        public async void Button_sren_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.SavesRename(savesSelected, savesList);
        }

        public async void Button_sadd_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.SavesAddCurrent(savesList);
        }

        public async void sButton_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.SavesUse(savesSelected, lastSave);
        }

        public async void Button_sexit_Click(object sender, RoutedEventArgs e)
        {
            if (mainClass.OnlySaves)
                Close();
            else
            {
                await mainClass.SavesToggle(false, mainControls, savesControls, null, null, null);
                saves = false;
                DragDrop.SetAllowDrop(mainGrid, true);
            }
        }

        public void button_conflicting_Click(object sender, RoutedEventArgs e)
        {
            mainClass.ShowConflictingPackages(false);
        }

        public async void PatchButton_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.SelectPatchFile(async () => { await Task.FromResult(0); }, true);
        }

        public void fric_langs_Button_MouseEnter(object sender, PointerEventArgs e)
        {
            var btn = sender as Button;
            string tg = (string)btn.Tag;
            bool isNumeric = int.TryParse(tg, out int tag);
            if (!isNumeric) return;
            mainClass.PrepareFirstRunWindowLangDesc(tag, 0);
        }

        public async void Button_fi_continue_Click(object sender, RoutedEventArgs e)
        {
            mainClass.PrepareFirstRunWindowContinue(mainControls, firstRunControls);
            await PostInit();
        }

        public void fric_Button_MouseEnter(object sender, PointerEventArgs e)
        {
            var btn = sender as Button;
            string tg = (string)btn.Tag;
            bool isNumeric = int.TryParse(tg, out int tag);
            if (!isNumeric) return;
            mainClass.PrepareFirstRunWindowLangDesc(tag, 1);
        }

        public void Button_fric_langs_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string tg = (string)btn.Tag;
            bool isNumeric = int.TryParse(tg, out int tag);
            if (!isNumeric) return;
            mainClass.PrepareFirstRunWindowSelect(0, fric_langs, fric_settings, tag);
        }

        public void Button_fric_settings_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string tg = (string)btn.Tag;
            bool isNumeric = int.TryParse(tg, out int tag);
            if (!isNumeric) return;
            mainClass.PrepareFirstRunWindowSelect(1, fric_langs, fric_settings, tag);
        }

        public async void UpdatesButton_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.Updater(false, null);
        }

        public void expandButton_Click(object sender, RoutedEventArgs e)
        {
            mainClass.ExpandMenuToggle(expandButton, ExpandMenu);
        }

        public async void PresetButton_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.PresetImportExport(true);
        }

        public async void InstalledButton_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.InstalledPackagesOps(2, mainControlsMain, mainControlsInstalledPkgs);
        }

        public async void button_ipclose_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.InstalledPackagesOps(3, mainControlsMain, mainControlsInstalledPkgs);
        }

        public async void button_ip_apply_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.InstalledPackagesOps(4);
        }

        public void Button_editor_Click(object sender, RoutedEventArgs e)
        {
            mainControls.IsVisible = false;
            selectEditorControls.IsVisible = true;
            packageDescription.IsVisible = false;

            selectEditorControls.Classes.Add("buttonsEditorIn");

            editor = true;
            DragDrop.SetAllowDrop(mainGrid, false);
        }

        public void button_weclose_Click(object sender, RoutedEventArgs e)
        {
            mainClass.WeaponEditorClose(mainControls, weaponsEditorControls, weaponsList);
            weaponsEditor = false;
            DragDrop.SetAllowDrop(mainGrid, true);
            weaponsListSearch.Text = "";
        }

        public async void button_wesave_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.WeaponEditorSave(weaponsList);
        }

        public async void button_wedelete_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.WeaponEditorDelete(mainControls, weaponsEditorControls, weaponsList);
        }

        public void weaponsListSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (weaponsEditor)
                mainClass.WeaponEditorSearch(weaponsList, weaponsListSearch.Text);
        }

        public void Button_reclose_Click(object sender, RoutedEventArgs e)
        {
            mainClass.RewardEditorClose(mainControls, rewardEditorControls, rewardsList);
            rewardEditor = false;
            DragDrop.SetAllowDrop(mainGrid, true);
            rewardsListSearch.Text = "";
        }

        public async void Button_resave_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.RewardEditorSave(rewardsList);
        }

        public async void button_redelete_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.RewardEditorDelete(mainControls, rewardEditorControls, rewardsList);
        }

        public void rewardsListSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (rewardEditor)
                mainClass.RewardEditorSearch(rewardsList, rewardsListSearch.Text);
        }

        public void Button_seclose_Click(object sender, RoutedEventArgs e)
        {
            mainClass.SightEditorClose(mainControls, sightsEditorControls, sightsList);
            sightEditor = false;
            DragDrop.SetAllowDrop(mainGrid, true);
        }

        public async void Button_sesave_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.SightEditorSave(sightsList);
        }

        public async void button_sedelete_Click(object sender, RoutedEventArgs e)
        {
            await mainClass.SightEditorDelete(mainControls, sightsEditorControls, sightsList);
        }

        public void buttonsEditor_Click(object sender, RoutedEventArgs e)
        {
            if (buttonEditor1 != null) buttonEditor1.IsEnabled = false;
            if (buttonEditor2 != null) buttonEditor2.IsEnabled = false;
            if (buttonEditor3 != null) buttonEditor3.IsEnabled = false;
            buttonEditorBack.IsEnabled = false;

            selectEditorControls.Classes.Remove("buttonsEditorIn");
            selectEditorControls.Classes.Add("buttonsEditorOut");

            DispatcherTimer timer = new DispatcherTimer();
            timer.Tick += async (s, e) => {
                timer.Stop();

                selectEditorControls.Classes.Remove("buttonsEditorOut");
                selectEditorControls.IsVisible = false;

                var btn = sender as Button;
                int tag = int.Parse((string)btn.Tag);
                if (tag == 0)
                {
                    await mainClass.RewardEditorInit(rewardsList, mainControls, rewardEditorControls);
                    rewardEditor = true;
                }
                if (tag == 1)
                {
                    await mainClass.WeaponEditorInit(weaponsList, mainControls, weaponsEditorControls);
                    weaponsEditor = true;
                }
                if (tag == 2)
                {
                    await mainClass.SightEditorInit(sightsList, mainControls, sightsEditorControls);
                    sightEditor = true;
                }
                if (tag == 10)
                {
                    mainControls.IsVisible = true;
                    packageDescription.IsVisible = true;
                    DragDrop.SetAllowDrop(mainGrid, true);
                }

                if (buttonEditor1 != null) buttonEditor1.IsEnabled = true;
                if (buttonEditor2 != null) buttonEditor2.IsEnabled = true;
                if (buttonEditor3 != null) buttonEditor3.IsEnabled = true;
                buttonEditorBack.IsEnabled = true;
            };
            timer.Interval = new TimeSpan(0, 0, 0, 0, 500);
            timer.Start();

            editor = false;
        }

        public void TextBox_MouseEnter(object sender, PointerEventArgs e)
        {
            string tag = "";

            if (sender is TextBox) tag = (string)(sender as TextBox).Tag;
            if (sender is TextBlock) tag = (string)(sender as TextBlock).Tag;
            if (sender is NumericUpDown) tag = (string)(sender as NumericUpDown).Tag;

            mainClass.EditorSetColumnDesc(tag, editorListColumnDesc);
        }

        public void TextBox_MouseLeave(object sender, PointerEventArgs e)
        {
            mainClass.EditorSetColumnDesc("", editorListColumnDesc);
        }

        public void button_scripts_Click(object sender, RoutedEventArgs e)
        {
            mainClass.ScriptsToggle(scriptsControls, mainControlsMain);
            scripts = true;
            DragDrop.SetAllowDrop(mainGrid, false);
        }

        public void button_scrclose_Click(object sender, RoutedEventArgs e)
        {
            if (mainClass.OnlyScripts)
                Close();
            else
            {
                mainClass.ScriptsToggle(scriptsControls, mainControlsMain);
                scripts = false;
                DragDrop.SetAllowDrop(mainGrid, true);
            }
        }

        public async void script_search_input_TextChanged(object sender, TextChangedEventArgs e)
        {
            await mainClass.SearchPackages(script_search_input);
        }

        public void noPkgsText_Click(object sender, PointerReleasedEventArgs e)
        {
            Helpers.OpenURL("https://fcmodding.com/");
        }
    }
}
