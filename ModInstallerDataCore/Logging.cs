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

using System;
using System.Diagnostics;
using System.IO;

namespace ModInstallerDataCore
{
    public class Logging
    {
        public static readonly string logDir = "logs";

        public static string logName = "";

        private static readonly object _syncObject = new object();

        public static void Write(string data, bool consoleInline = false)
        {
            if (!Directory.Exists(Helpers.BaseDir))
                return;

            if (!Directory.Exists(Helpers.BaseDir + logDir))
                Directory.CreateDirectory(Helpers.BaseDir + logDir);

            if (logName == "")
                logName = Helpers.BaseDir + logDir + CoreClass.DS + DateTime.Now.ToString("yyyy-MM-dd") + ".log";

            try
            {
                Console.Write(DateTime.Now.ToString("HH:mm:ss") + " -> " + data + (consoleInline ? "" : Environment.NewLine));
            }
            catch (Exception)
            {
            }

            lock (_syncObject)
            {
                try
                {
                    File.AppendAllText(logName, DateTime.Now.ToString("HH:mm:ss") + " -> " + data + Environment.NewLine);
                }
                catch (Exception)
                {
                }
            }
        }

        public static void WriteException(string data)
        {
            if (!Directory.Exists(Helpers.BaseDir))
                return;

            if (!Directory.Exists(Helpers.BaseDir + logDir))
                Directory.CreateDirectory(Helpers.BaseDir + logDir);

            string logName = Helpers.BaseDir + logDir + CoreClass.DS + "exception.log";

            if (File.Exists(logName))
                File.Delete(logName);

            File.AppendAllText(logName, data);
        }

        public static string ReadException()
        {
            string logName = Helpers.BaseDir + logDir + CoreClass.DS + "exception.log";

            if (File.Exists(logName))
                return File.ReadAllText(logName);

            return "";
        }
    }
}
