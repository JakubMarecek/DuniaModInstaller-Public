/*
 * Far Cry Mod Installer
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

using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ModInstallerData;
using ModInstallerDataCore;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace FCModInstaller
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class StartupWnd : Window
    {
        public bool IsSaves = false;
        //private bool IsFullscreen = false;
        private bool IsException = false;

        public StartupWnd()
        {
            InitializeComponent();
        }

        public StartupWnd(Arguments args)
        {
            /*if (args["fullscreen"] != null)
            {
                Width = 1600;
                Height = 900;
                WindowState = WindowState.Maximized;
                IsFullscreen = true;
            }*/

            InitializeComponent();

            if (args["exception"] != null)
            {
                logFile = args["exceptionlogfile"].ToString();

                mainWnd.IsVisible = false;
                exceptionWnd.IsVisible = true;
                IsException = true;

                appName.Content = "Far Cry Mod Installer - Report problem";
                appDesc.Text = "An unhandled exception occurred" + Environment.NewLine + Environment.NewLine +
                    "Please contact the author of Mod Installer." + Environment.NewLine + 
                    "If there is a new version of Mod Installer, please update, the error can be already fixed." + Environment.NewLine + Environment.NewLine +
                    "Would you like to send the report file to the author?" + Environment.NewLine + Environment.NewLine +
                    "Error details:";

                buttonExcep1.Content = "Send report";
                buttonExcep2.Content = "Don't report";

                errDetails.Text = Logging.ReadException();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string tag = (string)((Button)sender).Tag;

            SelectMI.Run(tag.GameTypeFromString());

            Close();
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            string tag = (string)((Button)sender).Tag;

            if (MainClass.SavesAddFast(tag.GameTypeFromString()))
            {
                ShowDialog(ModInstallerData.Languages.GetString(69503), ModInstallerData.Languages.GetString(95803), ModInstallerData.Languages.GetString(42078));
            }
            else
            {
                ShowDialog(ModInstallerData.Languages.GetString(69503), ModInstallerData.Languages.GetString(36014), ModInstallerData.Languages.GetString(42078));
            }
        }

        private void ButtonChrome_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        
        private void ButtonSync_Click(object sender, RoutedEventArgs e)
        {
            string dlgName = ModInstallerData.Languages.GetString(48594);
            string dlgOK = ModInstallerData.Languages.GetString(42078);

            if (MainClass.SyncExists())
            {
                ShowDialog(dlgName, ModInstallerData.Languages.GetString(12074), ModInstallerData.Languages.GetString(45045), ModInstallerData.Languages.GetString(12408), ModInstallerData.Languages.GetString(94562));

                dialogBtnAct2 = () => { ShowDialogLoading(ModInstallerData.Languages.GetString(45634), ""); MainClass.SyncSettings(1, (err) => { HideDialog(); ShowDialog(dlgName, err, dlgOK); }); };
                dialogBtnAct3 = () => { ShowDialogLoading(ModInstallerData.Languages.GetString(48522), ""); MainClass.SyncSettings(0, (err) => { HideDialog(); ShowDialog(dlgName, err, dlgOK); }); };
            }
            else
            {
                ShowDialog(dlgName, ModInstallerData.Languages.GetString(41522), ModInstallerData.Languages.GetString(45045), ModInstallerData.Languages.GetString(48534));
                dialogSync.IsVisible = true;
                dialogInnerGrid.Height = 310;

                dialogBtnAct1 = () => { dialogInnerGrid.Height = defaultDialogHeight; dialogSync.IsVisible = false; };
                dialogBtnAct2 = () => { dialogInnerGrid.Height = defaultDialogHeight; dialogSync.IsVisible = false; ShowDialogLoading(dlgName, ""); MainClass.SyncSave(dialogSyncHost.Text, dialogSyncUser.Text, dialogSyncPass.Text, (err) => { HideDialog(); ShowDialog(dlgName, err, dlgOK); }); };
            }
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (!IsException)
            {
                MainClass.StartupWndLang();

                verTxt.Text = ModInstallerData.Languages.GetString(36251) + " " + CoreClass.versionL;
                verTxtUp.Text = "";

                string notAvailTxt = ModInstallerData.Languages.GetString(61280);
                btnFC2.NotAvailTxt = notAvailTxt;
                btnFC3.NotAvailTxt = notAvailTxt;
                btnFC3BD.NotAvailTxt = notAvailTxt;
                btnFC4.NotAvailTxt = notAvailTxt;
                btnFCP.NotAvailTxt = notAvailTxt;
                btnFC5.NotAvailTxt = notAvailTxt;
                btnFCND.NotAvailTxt = notAvailTxt;
                btnFC6.NotAvailTxt = notAvailTxt;

                ToolTip.SetTip(syncBtn, ModInstallerData.Languages.GetString(48594));
                dialogSyncHostN.Text = ModInstallerData.Languages.GetString(45776) + ":";
                dialogSyncUserN.Text = ModInstallerData.Languages.GetString(56325) + ":";
                dialogSyncPassN.Text = ModInstallerData.Languages.GetString(45230) + ":";

                if (IsSaves)
                {
                    //appName.Text = "Far Cry Savegame Manager";
                    //appDesc.Text = "Select for what Far Cry game you want to use the savegame manager:";
                    appName.Content = ModInstallerData.Languages.GetString(96026);
                    appDesc.Text = ModInstallerData.Languages.GetString(95266);

                    //ToolTip tooltip = new ToolTip{ Content = Languages.GetString(69503) };
                    ToolTip.SetTip(quick_1, ModInstallerData.Languages.GetString(69503));
                    ToolTip.SetTip(quick_2, ModInstallerData.Languages.GetString(69503));
                    ToolTip.SetTip(quick_3, ModInstallerData.Languages.GetString(69503));
                    ToolTip.SetTip(quick_4, ModInstallerData.Languages.GetString(69503));
                    ToolTip.SetTip(quick_5, ModInstallerData.Languages.GetString(69503));
                    ToolTip.SetTip(quick_6, ModInstallerData.Languages.GetString(69503));

                    //Icon = new BitmapImage(new Uri("pack://application:,,,/FCModInstaller;component/fcsm.ico"));

                    Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://DuniaModInstaller/fcsm.ico")));
                }
                else
                {
                    appName.Content = ModInstallerData.Languages.GetString(58995);
                    appDesc.Text = ModInstallerData.Languages.GetString(95982);

                    btns2.IsVisible = false;
                }
            }
            else
            {
                verTxt.Text = "Version " + CoreClass.versionL;
                verTxtUp.Text = "";
                syncBtn.IsVisible = false;
            }
        }

        private void MoveWnd(object sender, PointerPressedEventArgs e)
        {
            var props = e.GetCurrentPoint(this).Properties;
            if (props.IsLeftButtonPressed && e.ClickCount == 1)
            {
                Cursor = new Cursor(StandardCursorType.SizeAll);
                BeginMoveDrag(e);
                Cursor = new Cursor(StandardCursorType.Arrow);
            }
        }

        private void TextBlock_MouseLeftButtonDown(object sender, PointerReleasedEventArgs e)
        {
            ModInstallerDataCore.Helpers.OpenURL(((TextBlock)sender).Text);
        }

        bool excepSent = false;
        string logNum = "";
        string logFile = "";

        private async void ButtonExcep1_Click(object sender, RoutedEventArgs e)
        {
            appDesc.Text = "Sending report, please wait...";
            loadingIcon.IsVisible = true;
            buttonExcep1.IsVisible = false;
            buttonExcep2.IsVisible = false;
            errDetails.IsVisible = false;

            try
            {
                logNum = new DateTimeOffset(DateTime.UtcNow).ToUnixTimeMilliseconds().ToString();

                var client = new HttpClient();
                var formData = new MultipartFormDataContent
                {
                    { new StringContent(logNum), "logNum" },
                    { new ByteArrayContent(File.ReadAllBytes(logFile)), "file", "file" }
                };
                await client.PostAsync("https://fcmodding.com/logs/logs.php", formData);

                //await Task.Delay(5000);

                loadingIcon.IsVisible = false;

                appDesc.Text = "Thank you for sending the log." + Environment.NewLine + Environment.NewLine + "Please use this number when you write to the author:" + Environment.NewLine + logNum;

                buttonExcep2.Content = "Copy number";
                buttonExcep2.IsVisible = true;
                excepSent = true;
            }
            catch (Exception ex)
            {
                Logging.Write("There was a problem with sending the log!" + CoreClass.devNote + ex.ToString());
                appDesc.Text = "There was a problem with sending the log!";

                buttonExcep1.Content = "Try again";
                loadingIcon.IsVisible = false;
                buttonExcep1.IsVisible = true;
                buttonExcep2.IsVisible = true;
            }
        }

        private async void ButtonExcep2_Click(object sender, RoutedEventArgs e)
        {
            if (excepSent)
            {
                await Clipboard?.SetTextAsync(logNum);
                return;
            }

            Close();
        }

        // =========================================================================================================================

        private const int defaultDialogHeight = 180;
        CancellationTokenSource dialogCancellationTokenSource;

        private void ShowDialogLoading(string title, string desc)
        {
            ShowDialog(title, desc, null, null, null, true);
        }

        private void ShowDialog(string title, string desc, string? btn1 = null, string? btn2 = null, string? btn3 = null, bool loading = false)
        {
            dialogTitle.Content = title;
            dialogDesc.Text = desc;

            if (btn1 != null) { dialogBtn1.Content = btn1; dialogBtn1.IsVisible = true; } else dialogBtn1.IsVisible = false;
            if (btn2 != null) { dialogBtn2.Content = btn2; dialogBtn2.IsVisible = true; } else dialogBtn2.IsVisible = false;
            if (btn3 != null) { dialogBtn3.Content = btn3; dialogBtn3.IsVisible = true; } else dialogBtn3.IsVisible = false;
            dialogLoadingIcon.IsVisible = loading;
            dialogInnerGrid.Height = defaultDialogHeight;

            Animation(true, dialog, "");
        }

        private void HideDialog()
        {
            Animation(false, dialog, "");
        }

        Action dialogBtnAct1 = null;
        Action dialogBtnAct2 = null;
        Action dialogBtnAct3 = null;

        private void ButtonDialog_Click(object sender, RoutedEventArgs e)
        {
            string tag = (string)(sender as Button).Tag;
            Animation(false, dialog, tag);
        }
        
		private void Animation(bool fadeInOut, Grid grid, string tag)
		{
            foreach (var ch in grid.GetVisualDescendants().OfType<Button>())
            {
                if (fadeInOut)
                    (ch as Button).IsEnabled = true;
                else
                    (ch as Button).IsEnabled = false;
            }

            if (fadeInOut)
            {
                grid.IsVisible = true;
                grid.Opacity = 0;
            }

            grid.Opacity = fadeInOut ? 1 : 0;

            if (!fadeInOut)
            {
                dialogCancellationTokenSource = new();

                Task.Factory.StartNew(() =>
                {
                    Task.Delay(300).ContinueWith(t =>
                    {
                        dialogCancellationTokenSource.Cancel();
                    });
                });

                Dispatcher.UIThread.MainLoop(dialogCancellationTokenSource.Token);

                grid.IsVisible = false;

                if (tag == "0" && dialogBtnAct1 != null) dialogBtnAct1();
                if (tag == "1" && dialogBtnAct2 != null) dialogBtnAct2();
                if (tag == "2" && dialogBtnAct3 != null) dialogBtnAct3();

                dialogBtnAct1 = null;
                dialogBtnAct2 = null;
                dialogBtnAct3 = null;
            }
        }
    }
}
