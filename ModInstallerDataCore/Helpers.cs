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
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace ModInstallerDataCore
{
    public class Helpers
    {
        /*
#if !LINUXBUILD
        [DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int GetWindowThreadProcessId(IntPtr handle, out int processId);
#endif

        /// <summary>Returns true if the current application has focus, false otherwise</summary>
        public static bool ApplicationIsActivated()
        {
#if LINUXBUILD
            return true;
#else
            var activatedHandle = GetForegroundWindow();
            if (activatedHandle == IntPtr.Zero)
            {
                return false;       // No window is currently activated
            }

            var procId = Process.GetCurrentProcess().Id;
            int activeProcId;
            GetWindowThreadProcessId(activatedHandle, out activeProcId);

            return activeProcId == procId;
#endif
        }*/

        public static List<byte[]> UnpackArray(byte[] buffer, int size)
        {
            int count = BitConverter.ToInt32(buffer, 0);

            var offset = 4;
            var result = new List<byte[]>();

            for (int i = 0; i < count; i++)
            {
                byte[] a = new byte[size];
                Buffer.BlockCopy(buffer, offset, a, 0, size);
                result.Add(a);
                offset += size;
            }

            return result;
        }
        /*
        public static string FileNameToHexHash(string fileName)
        {
            if (fileName.Contains("__unknown"))
            {
                var partName = Path.GetFileNameWithoutExtension(fileName);

                if (partName.Length > 16)
                {
                    partName = partName.Substring(0, 16);
                }

                return partName;
            }
            else
            {
                ulong hash = Gibbed.Dunia2.FileFormats.CRC64.Hash(fileName);

                return hash.ToString("X16");
            }
        }*/

        public static ulong FileNameToHash(string fileName, GameType currentGame)
        {
            fileName = fileName.Replace("/", "\\").ToLowerInvariant();

            if (fileName.Contains("__unknown"))
            {
                var partName = Path.GetFileNameWithoutExtension(fileName.Replace('\\', CoreClass.DS));

                if (currentGame == GameType.FarCry2)
                {
                    if (partName.Length > 8)
                        partName = partName.Substring(0, 8);

                    if (partName.Length == 8)
                        return uint.Parse(partName, NumberStyles.AllowHexSpecifier);

                    Logging.Write("Error during parsing filename " + fileName + ". The filename is not UInt32.");
                    return 0;
                }
                else
                {
                    if (partName.Length > 16)
                        partName = partName.Substring(0, 16);

                    if (partName.Length == 16)
                        return ulong.Parse(partName, NumberStyles.AllowHexSpecifier);

                    Logging.Write("Error during parsing filename " + fileName + ". The filename is not UInt64.");
                    return 0;
                }
            }
            else
            {
                if (currentGame == GameType.FarCry2)
                    return Gibbed.Dunia2.FileFormats.CRC32.Hash(fileName);
                else
                    return Gibbed.Dunia2.FileFormats.CRC64.Hash(fileName);
            }
        }


        /// <summary>
        /// Adds fill chars to string.
        /// </summary>
        /// <param name="count">Count of fill chars.</param>
        /// <returns>Generated string with fill chars.</returns>
        public static string PadString(int count)
        {
            string str = "";
            for (int i = 0; i < count; i++)
                str += "  .";
            return str;
        }

        /// <summary>
        /// Convert HEX string to string.
        /// </summary>
        /// <param name="hexString">String in HEX.</param>
        /// <returns>Converted HEX string.</returns>
        public static string FromHexString(string hexString)
        {
            var bytes = new byte[hexString.Length / 2];
            for (var i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            }

            return Encoding.UTF8.GetString(bytes);
        }

        /// <summary>
        /// Converts little endian HEX string to big endian HEX string.
        /// </summary>
        /// <param name="hexString">Little endian HEX.</param>
        /// <returns>Big endian HEX.</returns>
        public static string ReverseHexString(string hexString)
        {
            int number = Convert.ToInt32(hexString, 16);
            byte[] bytes = BitConverter.GetBytes(number);
            string retval = "";
            foreach (byte b in bytes)
                retval += b.ToString("X2");
            return retval;
        }

        /// <summary>
        /// Convert hex string to float..
        /// </summary>
        /// <param name="s">Hex string</param>
        /// <returns>Converted float</returns>
        /*public static float FloatFromHexString(string s)
        {
            var i = Convert.ToInt32(s, 16);
            var bytes = BitConverter.GetBytes(i);
            return BitConverter.ToSingle(bytes, 0);
        }*/

        /// <summary>
        /// Convert hex string to decimal..
        /// </summary>
        /// <param name="s">Hex string</param>
        /// <returns>Converted float</returns>
        public static decimal DecimalFromHexString(string s)
        {
            var i = Convert.ToInt32(s, 16);
            var bytes = BitConverter.GetBytes(i);
            return (decimal)BitConverter.ToSingle(bytes, 0);
        }

        /*
        /// <summary>
        /// Extract a resource from application's Resources.
        /// </summary>
        /// <param name="filename">Path to resource.</param>
        /// <returns>Byte array of selected file.</returns>
        public static byte[] ExtractResource(String filename)
        {
            System.Reflection.Assembly a = System.Reflection.Assembly.GetExecutingAssembly();
            using (Stream resFilestream = a.GetManifestResourceStream(filename))
            {
                if (resFilestream == null) return null;
                byte[] ba = new byte[resFilestream.Length];
                resFilestream.Read(ba, 0, ba.Length);
                return ba;
            }
        }
        */

        public static int FindBytes(byte[] src, byte[] find)
        {
            int index = -1;
            int matchIndex = 0;
            // handle the complete source array
            for (int i = 0; i < src.Length; i++)
            {
                if (src[i] == find[matchIndex])
                {
                    if (matchIndex == (find.Length - 1))
                    {
                        index = i - matchIndex;
                        break;
                    }
                    matchIndex++;
                }
                else if (src[i] == find[0])
                {
                    matchIndex = 1;
                }
                else
                {
                    matchIndex = 0;
                }

            }
            return index;
        }

        public static byte[] ReplaceBytes(byte[] src, byte[] search, byte[] repl, int howMany = 1)
        {
            byte[] dst = src;
            for (int i = 0; i < howMany; i++)
            {
                int index = FindBytes(src, search);
                if (index >= 0)
                {
                    dst = new byte[src.Length - search.Length + repl.Length];
                    // before found array
                    Buffer.BlockCopy(src, 0, dst, 0, index);
                    // repl copy
                    Buffer.BlockCopy(repl, 0, dst, index, repl.Length);
                    // rest of src array
                    Buffer.BlockCopy(
                        src,
                        index + search.Length,
                        dst,
                        index + repl.Length,
                        src.Length - (index + search.Length));
                }
                src = dst;
            }
            return dst;
        }

        /*public static int SearchBytes(byte[] haystack, byte[] needle, int start_index)
        {
            int len = needle.Length;
            int limit = haystack.Length - len;
            for (int i = start_index; i <= limit; i++)
            {
                int k = 0;
                for (; k < len; k++)
                {
                    if (needle[k] != haystack[i + k]) break;
                }
                if (k == len) return i;
            }
            return -1;
        }

        public static int[] SearchBytesMultiple(byte[] haystack, byte[] needle)
        {
            int index = 0;

            List<int> results = new List<int>();

            while (true)
            {
                index = SearchBytes(haystack, needle, index);

                if (index == -1)
                    break;

                results.Add(index);

                index += needle.Length;
            }

            return results.ToArray();
        }*/

        public static string RandomString()
        {
            Random random = new Random();
            int length = 40;

            const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            string newstr = new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());

            return newstr;
        }

        public static string RandomString(IEnumerable<string> strings)
        {
            Random random = new Random();
            int length = 40;

            const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            string newstr = new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());

            if (strings.Contains(newstr)) return RandomString(strings);

            strings.Append(newstr);
            return newstr;
        }

        public static string ShowSizekB(long size)
        {
            return ((int)(size / 1024)).ToString();
        }

        public static int BytesIndexOf(byte[] arrayToSearchThrough, byte[] patternToFind)
        {
            if (patternToFind.Length > arrayToSearchThrough.Length)
                return -1;
            for (int i = 0; i < arrayToSearchThrough.Length - patternToFind.Length; i++)
            {
                bool found = true;
                for (int j = 0; j < patternToFind.Length; j++)
                {
                    if (arrayToSearchThrough[i + j] != patternToFind[j])
                    {
                        found = false;
                        break;
                    }
                }
                if (found)
                {
                    return i;
                }
            }
            return -1;
        }

        static readonly string[] SizeSuffixes = { "bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };
        public static string SizeSuffix(Int64 value, int decimalPlaces = 1)
        {
            if (decimalPlaces < 0) { throw new ArgumentOutOfRangeException("decimalPlaces"); }
            if (value < 0) { return "-" + SizeSuffix(-value, decimalPlaces); }
            if (value == 0) { return string.Format("{0:n" + decimalPlaces + "} bytes", 0); }

            // mag is 0 for bytes, 1 for KB, 2, for MB, etc.
            int mag = (int)Math.Log(value, 1024);

            // 1L << (mag * 10) == 2 ^ (10 * mag) 
            // [i.e. the number of bytes in the unit corresponding to mag]
            decimal adjustedSize = (decimal)value / (1L << (mag * 10));

            // make adjustment when the value is large enough that
            // it would round up to 1000 or more
            if (Math.Round(adjustedSize, decimalPlaces) >= 1000)
            {
                mag += 1;
                adjustedSize /= 1024;
            }

            return string.Format("{0:n" + decimalPlaces + "} {1}",
                adjustedSize,
                SizeSuffixes[mag]);
        }

        /*public static IEnumerable<T> FindVisualChilds<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null) yield return (T)Enumerable.Empty<T>();
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                DependencyObject ithChild = VisualTreeHelper.GetChild(depObj, i);
                if (ithChild == null) continue;
                if (ithChild is T t) yield return t;
                foreach (T childOfChild in FindVisualChilds<T>(ithChild)) yield return childOfChild;
            }
        }

        public static void SetWndCursors(Window wnd)
        {
            wnd.Cursor = MainClass.cursorArrow;

            foreach (Button btn in FindVisualChilds<Button>(wnd))
                if (btn.Cursor == new Cursor(StandardCursorType.Hand))
                    btn.Cursor = MainClass.cursorHand;

            foreach (TextBox tb in Helpers.FindVisualChilds<TextBox>(wnd))
                if (tb.Cursor == new Cursor(StandardCursorType.Ibeam))
                    tb.Cursor = MainClass.cursorHand;
        }*/

#if LINUXBUILD
        [DllImport("libc.so.6", CallingConvention = CallingConvention.Cdecl)]
#else
        [DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
#endif
        static extern int memcmp(byte[] b1, byte[] b2, long count);

        public static bool ByteArrayCompare(byte[] b1, byte[] b2)
        {
            // Validate buffers are the same length.
            // This also ensures that the count does not exceed the length of either buffer.  
            return b1.Length == b2.Length && memcmp(b1, b2, b1.Length) == 0;
        }

        public static void OpenURL(string url)
        {
            try
            {
                Process.Start(url);
            }
            catch
            {
                // hack because of this: https://github.com/dotnet/corefx/issues/10361
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    url = url.Replace("&", "^&");
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    Process.Start("xdg-open", url);
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    Process.Start("open", url);
                }
                else
                {
                    throw;
                }
            }
        }

        /*public static uint WwiseFNV(string name)
        {
            byte[] namebytes = Encoding.UTF8.GetBytes(name.ToLower());
            uint hash = 2166136261;

            foreach (byte b in namebytes)
                hash = ((hash * 16777619) ^ b) & 0xFFFFFFFF;

            return hash;
        }*/

        /*[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
        static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

        [DllImport("kernel32", SetLastError = true, CharSet = CharSet.Ansi)]
        static extern IntPtr LoadLibrary([MarshalAs(UnmanagedType.LPStr)] string lpFileName);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool FreeLibrary(IntPtr hModule);

        private static bool? _IsUnderWine = null;

        public static bool IsUnderWine
        {
            get
            {
                if (_IsUnderWine == null)
                {
                    var hModule = LoadLibrary("ntdll.dll");
                    var proc = GetProcAddress(hModule, "wine_get_version");
                    _IsUnderWine = proc != IntPtr.Zero;
                    FreeLibrary(hModule);
                }

                return _IsUnderWine == true;
            }
        }*/

        private static string _BaseDir = null;

        public static string BaseDir
        {
            get
            {
                if (_BaseDir == null)
                {
                    using var processModule = Process.GetCurrentProcess().MainModule;
                    _BaseDir = Directory.GetParent(Path.GetDirectoryName(processModule?.FileName)).FullName + CoreClass.DS;
                }

                return _BaseDir;
            }
        }

#if !LINUXBUILD
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern int MessageBox(IntPtr hWnd, String text, String caption, ulong type);

        public static void ErrorMessage(string err)
        {
            MessageBox(0, err, CoreClass.DefaultAppName, 0x00000000L | 0x00000010L);
        }
#endif

        public static void VerifyStruct(bool cmd)
        {
#if DEBUG
            return;
#endif

            if (!Directory.Exists(BaseDir + CoreClass.MIBinariesFolder))
            {
#if !LINUXBUILD
                ErrorMessage("Bad folder structure.");
#else
                Console.WriteLine("Bad folder structure.");
#endif
                Environment.Exit(0);
            }

#if !LINUXBUILD
            if (cmd)
            {
                string[] dlls = new string[] { "lzo2", "UnRAR64" };
                foreach (string dll in dlls)
                    if (!File.Exists(BaseDir + CoreClass.MIBinariesFolder + dll + ".dll"))
                    {
                        ErrorMessage("Cannot load library " + dll + ".dll");
                        Environment.Exit(0);
                    }
            }
            else
            {
                string[] dlls = new string[] { "bink2w64", /*"discord_game_sdk",*/ "lzo2", "UnRAR64", "av_libglesv2", "libHarfBuzzSharp", "libSkiaSharp" };
                foreach (string dll in dlls)
                    if (!File.Exists(BaseDir + CoreClass.MIBinariesFolder + dll + ".dll"))
                    {
                        ErrorMessage("Cannot load library " + dll + ".dll");
                        Environment.Exit(0);
                    }
            }
#else
            if (cmd)
            {
                string[] dlls = new string[] { "liblzo2" };
                foreach (string dll in dlls)
                    if (!File.Exists(BaseDir + CoreClass.MIBinariesFolder + dll + ".so"))
                    {
                        Console.WriteLine("Cannot load library " + dll + ".so");
                        Environment.Exit(0);
                    }
            }
            else
            {
                string[] dlls = new string[] { /*"discord_game_sdk",*/ "libHarfBuzzSharp", "libSkiaSharp", "liblzo2" };
                foreach (string dll in dlls)
                    if (!File.Exists(BaseDir + CoreClass.MIBinariesFolder + dll + ".so"))
                    {
                        Console.WriteLine("Cannot load library " + dll + ".so");
                        Environment.Exit(0);
                    }
            }
#endif

            if (!File.Exists(BaseDir + CoreClass.MIBinariesFolder + CoreClass.MIDataFile) && !cmd)
            {
#if !LINUXBUILD
                ErrorMessage("Main data file doesn't exist!");
#else
                Console.WriteLine("Main data file doesn't exist!");
#endif
                Environment.Exit(0);
            }
        }
    }

    public class NameLengthComparer : IComparer<string>
    {
        public int Compare(string a, string b)
        {
            if (a.Contains(b))
            {
                if (a.Length == b.Length)
                    return a.CompareTo(b);
                
                return a.Length.CompareTo(b.Length);
            }
            return a.CompareTo(b);
        }
    }
    /*
    class NameLengthComparer : IComparer<string>
    {
        public int Compare(string a, string b)
        {
            if (a.Substring(0, 5) == b.Substring(0, 5))
            {
                return a.Length.CompareTo(b.Length);
            }
            return a.CompareTo(b);
        }
    }
    */
    public static class StringExtensions
    {
        private static readonly uint[] _lookup32 = CreateLookup32();

        private static uint[] CreateLookup32()
        {
            var result = new uint[256];
            for (int i = 0; i < 256; i++)
            {
                string s = i.ToString("X2");
                result[i] = ((uint)s[0]) + ((uint)s[1] << 16);
            }
            return result;
        }

        public static string ByteArrayToHexViaLookup32(this byte[] bytes)
        {
            var lookup32 = _lookup32;
            var result = new char[bytes.Length * 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                var val = lookup32[bytes[i]];
                result[2 * i] = (char)val;
                result[2 * i + 1] = (char)(val >> 16);
            }
            return new string(result);
        }

        /*
        private static readonly uint[] _lookup32Unsafe = CreateLookup32Unsafe();
        private unsafe static readonly uint* _lookup32UnsafeP = (uint*)GCHandle.Alloc(_lookup32Unsafe, GCHandleType.Pinned).AddrOfPinnedObject();

        private static uint[] CreateLookup32Unsafe()
        {
            var result = new uint[256];
            for (int i = 0; i < 256; i++)
            {
                string s = i.ToString("X2");
                if (BitConverter.IsLittleEndian)
                    result[i] = ((uint)s[0]) + ((uint)s[1] << 16);
                else
                    result[i] = ((uint)s[1]) + ((uint)s[0] << 16);
            }
            return result;
        }

        public unsafe static string ByteArrayToHexViaLookup32Unsafe(byte[] bytes)
        {
            var lookupP = _lookup32UnsafeP;
            var result = new char[bytes.Length * 2];
            fixed (byte* bytesP = bytes)
            fixed (char* resultP = result)
            {
                uint* resultP2 = (uint*)resultP;
                for (int i = 0; i < bytes.Length; i++)
                {
                    resultP2[i] = lookupP[bytesP[i]];
                }
            }
            return new string(result);
        }*/

        public static byte[] StringToByteArray(this string hex)
        {
            string hexCleaned = hex.Replace(" ", "").Replace("\r", "").Replace("\n", "");
            return Enumerable.Range(0, hexCleaned.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hexCleaned.Substring(x, 2), 16))
                             .ToArray();
        }
        /*
        public static string ByteArrayToString(this byte[] ba)
        {
            StringBuilder hex = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba)
                hex.AppendFormat("{0:x2}", b);
            return hex.ToString().ToUpperInvariant();
        }*/

        public static uint ToUInt(this string input)
        {
            return uint.Parse(input, System.Globalization.NumberStyles.HexNumber);
        }

        public static bool ContainsAll<T>(this IEnumerable<T> list, params T[] items)
        {
            foreach (var item in items)
            {
                if (!list.Contains(item))
                    return false;
            }

            return true;
        }

        public static GameType GameTypeFromString(this string source)
        {
            if (source == "fc2")
                return GameType.FarCry2;
            else if (source == "fc3")
                return GameType.FarCry3;
            else if (source == "fc4")
                return GameType.FarCry4;
            else if (source == "fcp")
                return GameType.FarCryPrimal;
            else if (source == "fc5")
                return GameType.FarCry5;
            else if (source == "fcnd")
                return GameType.FarCryNewDawn;
            else if (source == "fc6")
                return GameType.FarCry6;
            else
                return GameType.Invalid;
        }
    }

    /*public static class GameTypeHelper
    {
        public static string StringFromGameType(this GameType gameType, bool shorter = false)
        {
            if (gameType == GameType.FarCry2)
                return shorter ? "fc2" : "FarCry2";
            else if (gameType == GameType.FarCry3)
                return shorter ? "fc3" : "FarCry3";
            else if (gameType == GameType.FarCry4)
                return shorter ? "fc4" : "FarCry4";
            else if (gameType == GameType.FarCryPrimal)
                return shorter ? "fcp" : "FarCryPrimal";
            else if (gameType == GameType.FarCry5)
                return shorter ? "fc5" : "FarCry5";
            else if (gameType == GameType.FarCryNewDawn)
                return shorter ? "fcnd" : "FarCryNewDawn";
            else if (gameType == GameType.FarCry6)
                return shorter ? "fc6" : "FarCry6";
            else
                return "Invalid";
        }
    }*/

    public static class CollectionHelper
    {
        public static void AddRange<TKey, TValue>(this IDictionary<TKey, TValue> dic, IDictionary<TKey, TValue> dicToAdd)
        {
            dicToAdd.ForEach(x => dic.Add(x.Key, x.Value));
        }

        public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
        {
            foreach (var item in source)
                action(item);
        }
    }

    public static class ConcurrentHelper
    {
        public static void AddRange<T>(this ConcurrentBag<T> @this, IEnumerable<T> toAdd)
        {
            foreach (var element in toAdd)
            {
                @this.Add(element);
            }
        }
    }

    public static class EnumerableHelper
    {
        public static List<T> DuplicatesToList<T>(this IEnumerable<T> source)
        {
            return source.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        }
    }

    public static class ListHelper
    {
        public static List<T> SameValues<T>(this List<T> source, List<T> from)
        {
            return source.Intersect(from).ToList();
        }

        public static bool ContainsFromList<T>(this List<T> source, List<T> from, bool mustBeAllItems = false)
        {
            var same = SameValues(source, from);

            if (mustBeAllItems)
                return same.Count() == source.Count() && same.Count() == from.Count();
            else
                return same.Any();
        }
    }

    public static class DirectoryInfoExtensions
    {
        public static IEnumerable<FileInfo> GetFilesByExtensions(this DirectoryInfo dir, params string[] extensions)
        {
            if (extensions == null)
                throw new ArgumentNullException("extensions");
            IEnumerable<FileInfo> files = dir.EnumerateFiles();
            return files.Where(f => extensions.Contains(f.Extension));
        }
    }

    /// <summary>
    /// Arguments class
    /// </summary>
    public class Arguments
    {
        // Variables
        private StringDictionary Parameters;

        // Constructor
        public Arguments(string[] Args)
        {
            Parameters = new StringDictionary();
            Regex Spliter = new Regex(@"^-{1,2}|^/|=", //@"^-{1,2}|^/|=|:"
                RegexOptions.IgnoreCase | RegexOptions.Compiled);

            Regex Remover = new Regex(@"^['""]?(.*?)['""]?$",
                RegexOptions.IgnoreCase | RegexOptions.Compiled);

            string Parameter = null;
            string[] Parts;

            // Valid parameters forms:
            // {-,/,--}param{ ,=,:}((",')value(",'))
            // Examples: 
            // -param1 value1 --param2 /param3:"Test-:-work" 
            //   /param4=happy -param5 '--=nice=--'
            foreach (string Txt in Args)
            {
                // Look for new parameters (-,/ or --) and a
                // possible enclosed value (=,:)
                Parts = Spliter.Split(Txt, 3);

                switch (Parts.Length)
                {
                    // Found a value (for the last parameter 
                    // found (space separator))
                    case 1:
                        Parameters.Add(Parts[0], "true");
                        /*if (Parameter != null)
                        {
                            if (!Parameters.ContainsKey(Parameter))
                            {
                                Parts[0] =
                                    Remover.Replace(Parts[0], "$1");

                                Parameters.Add(Parameter, Parts[0]);
                            }
                            Parameter = null;
                        }*/
                        // else Error: no parameter waiting for a value (skipped)
                        break;

                    // Found just a parameter
                    case 2:
                        Parameters.Add(Parts[1], "true");
                        break;
                    /*case 2:
                        // The last parameter is still waiting. 
                        // With no value, set it to true.
                        if (Parameter != null)
                        {
                            if (!Parameters.ContainsKey(Parameter))
                                Parameters.Add(Parameter, "true");
                        }
                        Parameter = Parts[1];
                        break;*/

                    // Parameter with enclosed value
                    case 3:
                        // The last parameter is still waiting. 
                        // With no value, set it to true.
                        if (Parameter != null)
                        {
                            if (!Parameters.ContainsKey(Parameter))
                                Parameters.Add(Parameter, "true");
                        }

                        Parameter = Parts[1];

                        // Remove possible enclosing characters (",')
                        if (!Parameters.ContainsKey(Parameter))
                        {
                            Parts[2] = Remover.Replace(Parts[2], "$1");
                            Parameters.Add(Parameter, Parts[2]);
                        }

                        Parameter = null;
                        break;
                }
            }
            // In case a parameter is still waiting
            if (Parameter != null)
            {
                if (!Parameters.ContainsKey(Parameter))
                    Parameters.Add(Parameter, "true");
            }
        }

        // Retrieve a parameter value if it exists 
        // (overriding C# indexer property)
        public string this[string Param]
        {
            get
            {
                return (Parameters[Param]);
            }
        }

        public IEnumerable<DictionaryEntry> AsEnumerable()
        {
            foreach (DictionaryEntry value in Parameters)
            {
                yield return value;
            }
        }
    }

    public static class RandomExtensionMethods
    {
        /// <summary>
        /// Returns a random long from min (inclusive) to max (exclusive)
        /// </summary>
        /// <param name="random">The given random instance</param>
        /// <param name="min">The inclusive minimum bound</param>
        /// <param name="max">The exclusive maximum bound.  Must be greater than min</param>
        public static ulong NextLong(this Random random, ulong min, ulong max)
        {
            if (max <= min)
                throw new ArgumentOutOfRangeException("max", "max must be > min!");

            //Working with ulong so that modulo works correctly with values > long.MaxValue
            ulong uRange = max - min;

            //Prevent a modolo bias; see https://stackoverflow.com/a/10984975/238419
            //for more information.
            //In the worst case, the expected number of calls is 2 (though usually it's
            //much closer to 1) so this loop doesn't really hurt performance at all.
            ulong ulongRand;
            do
            {
                byte[] buf = new byte[8];
                random.NextBytes(buf);
                ulongRand = (ulong)BitConverter.ToInt64(buf, 0);
            } while (ulongRand > ulong.MaxValue - ((ulong.MaxValue % uRange) + 1) % uRange);

            return (ulongRand % uRange) + min;
        }

    }

    public struct SettingsFile
    {
        public string Language { set; get; }

        public string Changetime { set; get; }
    }

    public enum InstallState
    {
        NoFile = 0,
        NotInstalled = 1,
        Installed = 2
    }

    public struct SightEditorArkClass
    {
        public MIXElement ArkBase { set; get; }

        public string ArchetypeFile { set; get; }

        public string FromDatFile { set; get; }

        public string Name { set; get; }

        public bool Exist { set; get; }
    }
}
