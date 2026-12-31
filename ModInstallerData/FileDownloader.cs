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

using ModInstallerData;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Timers;

namespace ModInstallerDataCore
{
    public class FileDownloader
    {
        const int BUFFER_SIZE = 16 * 1024;

        public static async Task<bool> DownloadFile(string url, string filename, string str)
        {
            if (File.Exists(filename)) File.Delete(filename);

            using HttpResponseMessage response = await MainClass.httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            var total = response.Content.Headers.ContentLength ?? -1L;

            using Stream contentStream = await response.Content.ReadAsStreamAsync(), fileStream = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.None, BUFFER_SIZE, true);
            var totalRead = 0L;
            var totalReads = 0L;
            var buffer = new byte[BUFFER_SIZE];
            var isMoreToRead = true;

            long spd = 0;
            long last = 0;
            var aTimer = new System.Timers.Timer(500);
            aTimer.Elapsed += (object sender, ElapsedEventArgs e) => { spd = totalRead - last; last = totalRead; };
            aTimer.AutoReset = true;
            aTimer.Enabled = true;

            do
            {
                var read = await contentStream.ReadAsync(buffer, 0, buffer.Length);
                if (read == 0)
                {
                    isMoreToRead = false;
                }
                else
                {
                    await fileStream.WriteAsync(buffer, 0, read);

                    totalRead += read;
                    totalReads += 1;

                    MainClass.progressValue = (totalRead * 1d) / (total * 1d) * 100;
                }

                MainClass.updaterFile = str + " | " + Helpers.SizeSuffix(totalRead) + " / " + Helpers.SizeSuffix(total) + " - " + Helpers.SizeSuffix(spd) + "/s";
            }
            while (isMoreToRead && !CoreClass.cancelPacking);

            aTimer.Stop();

            return true;
        }
    }
}