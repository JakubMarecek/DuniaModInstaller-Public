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

namespace ModInstallerData
{
    /*public class ToastNotif
	{
		private const string toastUpdateTag = "211bcf48-9e68-44b6-b6fa-c76d0878a3ce";
		private const string toastUpdateArg = "37ef6ea7-765b-4126-8e55-0e7e11549e58";
		private const string toastUpdateBtn = "bdd291ba-bf3f-4706-9b96-4b33b0354ec0";
        private const string toastInstallTag = "f28ad0e1-2880-4bab-886e-fdc93399aeff";
        private const string toastInstallArg = "e74c339b-6e38-4c71-a558-19053a719ca8";
        private const string toastInstallBtn = "99c23765-c0ab-42d2-a19e-1387bb46ca72";
        private const string toastKey = "ModInstallerID";

        public static MainClass mainClassInst { set; get; }

        private static bool CanRun()
        {
            if (!System.OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763, 0))
                return false;

            if (Helpers.IsUnderWine)
                return false;

            if (!MainClass.snowToastNotifications)
                return false;

            return true;
        }

        private static (bool Exists, string Value) HasKey(ToastArguments args, string key, string value)
        {
            if (args.Contains(key))
            {
                string v = args.Get(key);
                return HasKey(v, value);
            }

            return (false, null);
        }

        private static (bool Exists, string Value) HasKey(string data, string value)
        {
            if (data.Contains('|'))
            {
                string[] vs = data.Split('|');
                if (vs[0] == value)
                {
                    return (true, vs[1]);
                }
            }

            return (false, null);
        }

        public static void OnActivated()
		{
            try
            {
                if (!CanRun())
                    return;

                ToastNotificationManagerCompat.OnActivated += toastArgs =>
                {
                    ToastArguments args = ToastArguments.Parse(toastArgs.Argument);
                    //ValueSet userInput = toastArgs.UserInput;

                    if (HasKey(toastArgs.Argument, toastUpdateBtn).Exists || HasKey(args, toastKey, toastUpdateArg).Exists)
                    {
                        Application.Current.Dispatcher.Invoke(delegate
                        {
                            mainClassInst.Updater(false, null);
                        });
                    }

                    if (HasKey(toastArgs.Argument, toastInstallBtn).Exists)
                    {
                        Application.Current.Dispatcher.Invoke(delegate
                        {
                            mainClassInst.RunTheGame();
                        });
                    }

                    /*Application.Current.Dispatcher.Invoke(delegate
                    {
                        MessageBox.Show("Toast activated. Args: " + toastArgs.Argument);
                    });*
                };
            }
            catch (Exception ex)
            {
                Logging.Write("Toast Notification exception!" + MainClass.devNote + ex.ToString());
            }
		}

        public static bool OnActivatedAtLaunch(Action<GameType> runAfterEvent)
        {
            try
            {
                if (!CanRun())
                    return false;

                if (ToastNotificationManagerCompat.WasCurrentProcessToastActivated())
                {
                    void ev(ToastNotificationActivatedEventArgsCompat toastArgs)
                    {
                        ToastArguments args = ToastArguments.Parse(toastArgs.Argument);

                        var a = HasKey(args, toastKey, toastUpdateArg);
                        if (!a.Exists)
                            a = HasKey(toastArgs.Argument, toastUpdateBtn);

                        if (a.Exists)
                        {
                            Application.Current.Dispatcher.Invoke(delegate
                            {
                                runAfterEvent(a.Value.GameTypeFromString());
                            });
                            ToastNotificationManagerCompat.OnActivated -= ev;
                        }
                        else
                            Environment.Exit(0);
                    }

                    ToastNotificationManagerCompat.OnActivated += ev;
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logging.Write("Toast Notification exception!" + MainClass.devNote + ex.ToString());
            }

            return false;
        }

        public static void ClearAllNotifs()
        {
            try
            {
                if (!CanRun())
                    return;

                ToastNotificationManagerCompat.History.Remove(toastInstallTag);
            }
            catch (Exception ex)
            {
                Logging.Write("Toast Notification exception!" + MainClass.devNote + ex.ToString());
            }
        }

        public static void UpdateAvail(Window window, string tempDir)
        {
            try
            {
                if (!CanRun())
                    return;

                string f = tempDir + "tmp" + CRC32.Hash("updateHdrPic");

                if (!File.Exists(f))
                {
                    Assembly assembly = window.GetType().Assembly;

                    Stream stream = assembly.GetManifestResourceStream(assembly.GetName().Name + ".Resources.Textures.header.jpg");

                    FileStream outputFileStream = new FileStream(f, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
                    stream.CopyTo(outputFileStream);
                    outputFileStream.Close();
                }

                new ToastContentBuilder()
                    .AddArgument(toastKey, toastUpdateArg + "|" + mainClassInst.FCShortCode.ToLower())
                    .AddText("New update available!")
                    .AddText("There are new updates waiting for download.")
                    .AddHeroImage(new Uri(f))
                    .AddButton("Update", ToastActivationType.Foreground, toastUpdateBtn + "|" + mainClassInst.FCShortCode.ToLower())
                    .SetToastDuration(ToastDuration.Short)
                    .Show(toast => { toast.Tag = toastUpdateTag; });
            }
            catch (Exception ex)
            {
                Logging.Write("Toast Notification exception!" + MainClass.devNote + ex.ToString());
            }
        }

        public static void InstallCompleted(bool success)
        {
            try
            {
                if (!CanRun())
                    return;

                if (!Helpers.ApplicationIsActivated())
                {
                    var t = new ToastContentBuilder()
                        .AddArgument(toastKey, toastInstallArg + "|" + mainClassInst.FCShortCode.ToLower())
                        .AddText("Installation completed")
                        .AddButton("Run the game", ToastActivationType.Foreground, toastInstallBtn + "|")
                        .SetToastDuration(ToastDuration.Long);

                    if (success)
                        t.AddText("Installation was successfull.");
                    else
                        t.AddText("Installation was not successfull.");

                    t.Show(toast => { toast.Tag = toastInstallTag; });
                }
            }
            catch (Exception ex)
            {
                Logging.Write("Toast Notification exception!" + MainClass.devNote + ex.ToString());
            }
        }
	}*/
}