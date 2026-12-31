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
using ModInstallerDataCore;
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace FCModInstaller
{
    public class SelectMI
    {
        private static Mutex? _mutex;

#if !LINUXBUILD
        private const int SW_SHOWNORMAL = 1;

        [DllImport("User32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private static void ShowExistingWindow()
        {
            var currentProcess = Process.GetCurrentProcess();
            var processes = Process.GetProcessesByName(currentProcess.ProcessName);
            foreach (var process in processes)
            {
                if (process.MainWindowHandle != IntPtr.Zero)
                {
                    ShowWindow(process.MainWindowHandle, SW_SHOWNORMAL);
                    SetForegroundWindow(process.MainWindowHandle);
                    return;
                }
            }
        }

        [DllImport("shell32.dll", SetLastError = true)]
        static extern void SetCurrentProcessExplicitAppUserModelID([MarshalAs(UnmanagedType.LPWStr)] string AppID);
#endif

        public static void Run(GameType game)
        {
            void mutexDetect(string mutexName, string errName)
            {
                _mutex = new Mutex(true, mutexName);

                try
                {
                    if (!_mutex.WaitOne(TimeSpan.Zero))
                    {
                        string err = errName + " is already running. Two instances of same Mod Installer can't be launched.";
#if LINUXBUILD
                        Logging.Write(err);
#else
                        Helpers.ErrorMessage(err);
                        ShowExistingWindow();
#endif
                        Environment.Exit(0);
                    }
                }
                catch (Exception)
                {
                    Environment.Exit(0);
                }
            }

#if !LINUXBUILD
            SetCurrentProcessExplicitAppUserModelID(Guid.NewGuid().ToString());
#endif

            if (game == GameType.FarCry2)
            {
                string name = "Far Cry 2 Mod Installer";
                mutexDetect("FC2ModInstallerInstance", name);
                Logging.Write("Directly launching " + name + "...");
                var mi = new FC2ModInstaller.MainWindow();
#if LINUXBUILD
                mi.SystemDecorations = SystemDecorations.BorderOnly;
#endif
                mi.Show();
            }
            else
            if (game == GameType.FarCry3)
            {
                string name = "Far Cry 3 Mod Installer";
                mutexDetect("FC3ModInstallerInstance", name);
                Logging.Write("Directly launching " + name + "...");
                var mi = new FC3ModInstaller.MainWindow();
#if LINUXBUILD
                mi.SystemDecorations = SystemDecorations.BorderOnly;
#endif
                mi.Show();
            }
            /*else if (game == "fc3bd")
            {
            }*/
            else
            if (game == GameType.FarCry4)
            {
                string name = "Far Cry 4 Mod Installer";
                mutexDetect("FC4ModInstallerInstance", name);
                Logging.Write("Directly launching " + name + "...");
                var mi = new FC4ModInstaller.MainWindow();
#if LINUXBUILD
                mi.SystemDecorations = SystemDecorations.BorderOnly;
#endif
                mi.Show();
            }
            else
            if (game == GameType.FarCryPrimal)
            {
                string name = "Far Cry Primal Mod Installer";
                mutexDetect("FCPModInstallerInstance", name);
                Logging.Write("Directly launching " + name + "...");
                var mi = new FCPModInstaller.MainWindow();
#if LINUXBUILD
                mi.SystemDecorations = SystemDecorations.BorderOnly;
#endif
                mi.Show();
            }
            else
            if (game == GameType.FarCry5)
            {
                string name = "Far Cry 5 Mod Installer";
                mutexDetect("FC5ModInstallerInstance", name);
                Logging.Write("Directly launching " + name + "...");
                var mi = new FC5ModInstaller.MainWindow();
#if LINUXBUILD
                mi.SystemDecorations = SystemDecorations.BorderOnly;
#endif
                mi.Show();
            }
            else
            if (game == GameType.FarCryNewDawn)
            {
                string name = "Far Cry New Dawn Mod Installer";
                mutexDetect("FCNDModInstallerInstance", name);
                Logging.Write("Directly launching " + name + "...");
                var mi = new FCNDModInstaller.MainWindow();
#if LINUXBUILD
                mi.SystemDecorations = SystemDecorations.BorderOnly;
#endif
                mi.Show();
            }
            else
            if (game == GameType.FarCry6)
            {
                string name = "Far Cry 6 Mod Installer";
                mutexDetect("FC6ModInstallerInstance", name);
                Logging.Write("Directly launching " + name + "...");
                var mi = new FC6ModInstaller.MainWindow();
#if LINUXBUILD
                mi.SystemDecorations = SystemDecorations.BorderOnly;
#endif
                mi.Show();
            }
            else
            {
                Environment.Exit(0);
            }
        }
    }
}
