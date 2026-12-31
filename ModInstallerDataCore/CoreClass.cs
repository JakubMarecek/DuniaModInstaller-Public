using AsmResolver;
using AsmResolver.IO;
using AsmResolver.PE;
using AsmResolver.PE.File;
using AsmResolver.PE.File.Headers;
using AsmResolver.PE.Win32Resources;
using AsmResolver.PE.Win32Resources.Builder;
using Gibbed.Dunia2.FileFormats;
using Gibbed.IO;
using K4os.Compression.LZ4;
using LZ4Sharp;
using Microsoft.Win32;
using SteamAcfReader;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ModInstallerDataCore
{
    public class CoreClass
    {
        public static char DS = Path.DirectorySeparatorChar;

        public GameType CurrentGame;
        public List<Package> Packages;
        public Dictionary<string, bool> IncludeFile = new();
        public Dictionary<string, Dictionary<string, int>> IncludeFileOption = new();
        public bool EnablePack;
        public bool enablePackHash = false;
        public string FatPath = "";
        public string FatPathSec = "";
        readonly object PackagesLock = new object();
        public List<LanguageClass> availableLanguages;
        private Dictionary<string, List<string>> filesToCheckHashes;
        public string selResF = "";
        private byte[] datFileSpacer;
        private string HDFileName = "";
        public string FCShortCode = "";
        public string FCVer = "";
        public string FCExe = "";
        public string FCDataPath = "";
        public string FCMainModifyFile = "";
        public string FCMinVersion = "";
        public string FCModifiedFiles = "";
        //private string FCMainDll = "";
        //private string FCMainDllF = "";
        //private string FCMainDllFP = "";
        //public readonly string FCVersionFile = "";
        public const string MIExeMain = "DuniaModInstaller";
        public const string MIExeFC2 = "FC2ModInstaller";
        public const string MIExeFC3 = "FC3ModInstaller";
        public const string MIExeFC3BD = "FC3BDModInstaller";
        public const string MIExeFC4 = "FC4ModInstaller";
        public const string MIExeFCP = "FCPModInstaller";
        public const string MIExeFC5 = "FC5ModInstaller";
        public const string MIExeFCND = "FCNDModInstaller";
        public const string MIExeFC6 = "FC6ModInstaller";
        public const string MIDataFile = "ModInstaller.bin";
        public static string MIBinariesFolder = "bin" + DS;
        public const string MIDataFileVFC4 = "ModInstallerFC4.bin";
        public const string MIDataFileVFCP = "ModInstallerFCP.bin";
        public static string DefaultAppName = "Far Cry Mod Installer";
        public const long datHashLastBytes = 100000000; // 100MB
        public const int hashSize = 10000000; // 10MB
        public const int fatBakHeader = 0x6f727452;
        public const string optionReplaceVar = "**ModInstallerOption**";
        public const string installedPkgsFile = "ModInstallerInstalled.bin";
        private const string installedExternalFiles = "ModInstallerExternalFiles.bin";
        private const string fatListFile = "ModInstallerList.bin";
        private const string installStateFile = "ModInstallerInstallState.bin";
        public readonly string nomadPath = "generated\\nomadobjecttemplates_rt.fcb";
        public const string fatBakExt = ".rtroBak";
        private const string patchBad = ".bad";
        public const string dirModifiedFilesExtBin = "a1";
        public const string dirModifiedFilesExtXml = "a2";
        public const string dirModifiedFilesExt = "a3";
        public const string dirModifiedFilesExtRar = "a4";
        public const string dirModifiedFilesExtRarP = "ae";
        public const string dirModifiedFilesExt7zip = "a5";
        public const string dirModifiedFilesExtBf = "bf";
        public const string dirModifiedFilesPack = "bin";
        public static bool cancelPacking = false;
        public readonly static string devNote = Environment.NewLine + "DEV NOTE: This exception was not shown! Catched by try-catch block!" + Environment.NewLine;
        public const string creditsFile = "credits.xml";
        public const string configFile = "config.xml";
        public const string noName = "--noname--";
        public const string quickSaveName = "Quick Savegame ";
        public Dictionary<string, HashSet<ulong>> fatFilesPerFile = new();
        public List<string> fatFilesToGet = new();
        public static HashSet<int> WwiseMediaIDs = new();
        public static HashSet<int> WwiseMediaIDsBfr = new();
        private bool fatFilesDeleted = false;
        //public const uint intVer = 1841059;
        private const int modpackBin = 0x46434D49;
        public static readonly List<byte> pkgSalt = new List<byte>() { 0x6A, 0x66, 0x25, 0x78, 0x5D, 0x32, 0x58, 0x5C, 0x78, 0x3A, 0x26, 0x4E, 0x51, 0x3B, 0x63, 0x72,
            0x21, 0x4D, 0x48, 0x36, 0x33, 0x5B, 0x32, 0x78,
            0x67, 0x22, 0x2A, 0x2C, 0x60, 0x52, 0x2E, 0x5F
        };
        private readonly static byte[] infoBinPass = new byte[] { 0x37, 0x21, 0xc2, 0x4b, 0xde, 0x65, 0x7c, 0xde, 0xe0, 0xbb, 0xd8, 0xa5, 0x78, 0x10, 0xd8, 0x5a, 0x37, 0x14, 0x32, 0xa9 };
        private readonly static byte[] infoBinSalt = new byte[] { 0x41, 0xb0, 0x5a, 0xe5, 0xb7, 0x1c, 0xc3, 0x95, 0x49, 0xa3, 0xee, 0xf1, 0x87, 0x0c, 0xdf, 0x67, 0x1f, 0x86, 0x40, 0xf5 };
        private readonly string externalOutDat = "external";
        public ReplacerEngine replacerEngine;

        public static readonly string[] infoRootVersions = new string[]
        {
            "8D70F7D2-7968-4DBB-A342-E3833BA17DEF", // new primary
            "DA8BBD83-5A3D-4A07-8D35-8D662756D72C", // primary used
            "A10AF608-F5F0-4D8F-844C-20ABDAD8D104", // Christmas Winter Stuff
            "646DFA3C-F109-4CA1-89C3-11E6F9303EE7" // a4 packages
        };

        public const string settingsFileExt = ".xml";
        public readonly static string[] settingsFiles = new string[]
        {
            "",
            "SettingsFC2",
            "SettingsFC3",
            "",
            "SettingsFC4",
            "SettingsFCP",
            "SettingsFC5",
            "SettingsFCND",
            "SettingsFC6",
        };

        //private readonly object multithreadPkgIDLock = new object();
        //public int multithreadPkgID = 0;
        public string multithreadPkgErrorPackages = "";
        public string multithreadPkgDifferentGame = "";
        public string multithreadPkgParentDir = "";

        //private int multithreadVerifyDll1 = 20;
        public int multithreadVerifyDll2 = 0;
        public int multithreadVerifyDat = 0;
        public int multithreadPackages = 0;
        public int multithreadPacking = 0;

        //private readonly string[] fatLoadOrder = new string[] { "patch_hd.fat", "patch.fat", "fcc_main.fat", "fc3_main.fat", "farcry5.fat", "fctworlds.fat", "fcbworlds.fat", "installpkg.fat", "common.fat" };

        public const string versionL = "20270101-0000";
        public const string version = versionL;

        public CoreClass()
        {
        }

        public CoreClass(GameType gameType)
        {
            Init(gameType);
        }

        private void Init(GameType gameType)
        {
            Packages = new List<Package>();

            //RMSMFix();

            CurrentGame = gameType;
            //FatPath = "";

            replacerEngine = new(CurrentGame);

            if (CurrentGame == GameType.FarCry6)
            {
                datFileSpacer = Encoding.ASCII.GetBytes("Far Cry 6 Mod Installer starts here.");

                //Logging.Write("Packing to HD is disabled.");
                HDFileName = "worlds" + DS + "installpkg_hd.fat";
                //HDFileName = ""; // no hashes
                FCExe = "FarCry6.exe";
                FCDataPath = "data_final" + DS + "pc" + DS;
                FCMainModifyFile = "patch";
                FCVer = "6";
                FCMinVersion = "1.7.0";
                FCShortCode = "FC6";
                FCModifiedFiles = "ModifiedFilesFC6";
            }

            if (CurrentGame == GameType.FarCryNewDawn)
            {
                datFileSpacer = Encoding.ASCII.GetBytes("Scavenger mod starts here.");

                HDFileName = "worlds" + DS + "fcbworlds_hd.fat";
                FCExe = "FarCryNewDawn.exe";
                FCDataPath = "data_final" + DS + "pc" + DS;
                FCMainModifyFile = "patch";
                FCVer = "New Dawn";
                FCMinVersion = "1.0.7";
                FCShortCode = "FCND";
                FCModifiedFiles = "ModifiedFilesFCND";
            }

            if (CurrentGame == GameType.FarCry5)
            {
                datFileSpacer = Encoding.ASCII.GetBytes("Resistance mod starts here.");

                HDFileName = "worlds" + DS + "installpkg_hd.fat";
                FCExe = "FarCry5.exe";
                FCDataPath = "data_final" + DS + "pc" + DS;
                FCMainModifyFile = "patch";
                FCVer = "5";
                FCMinVersion = "1.016";
                FCShortCode = "FC5";
                FCModifiedFiles = "ModifiedFilesFC5";
            }

            if (CurrentGame == GameType.FarCryPrimal)
            {
                datFileSpacer = Encoding.ASCII.GetBytes("Wenja mod starts here.");

                HDFileName = "worlds" + DS + "primal_main" + DS + "primal_main_hd_tex.fat";
                FCExe = "FCPrimal.exe";
                FCDataPath = "data_win32" + DS;
                FCMainModifyFile = "patch";
                FCVer = "Primal";
                FCMinVersion = "1.3.3";
                FCShortCode = "FCP";
                FCModifiedFiles = "ModifiedFilesFCP";
            }


            if (CurrentGame == GameType.FarCry4)
            {
                datFileSpacer = Encoding.ASCII.GetBytes("Golden Path mod starts here.");

                HDFileName = "";
                FCExe = "FarCry4.exe";
                FCDataPath = "data_win32" + DS;
                FCMainModifyFile = "patch_hd";
                FCVer = "4";
                FCMinVersion = "1.10.0";
                FCShortCode = "FC4";
                FCModifiedFiles = "ModifiedFilesFC4";
            }

            if (CurrentGame == GameType.FarCry3)
            {
                datFileSpacer = Encoding.ASCII.GetBytes("Far Cry 3 Mod Installer starts here.");

                HDFileName = "";
                FCExe = "FarCry3.exe";
                FCDataPath = "data_win32" + DS;
                FCMainModifyFile = "patch";
                FCVer = "3";
                FCMinVersion = "1.05";
                FCShortCode = "FC3";
                FCModifiedFiles = "ModifiedFilesFC3";
            }

            if (CurrentGame == GameType.FarCry2)
            {
                datFileSpacer = Encoding.ASCII.GetBytes("Far Cry 2 Mod Installer starts here.");

                HDFileName = "";
                FCExe = "FarCry2.exe";
                FCDataPath = "data_win32" + DS;
                FCMainModifyFile = "patch";
                FCVer = "2";
                FCMinVersion = "1.03";
                FCShortCode = "FC2";
                FCModifiedFiles = "ModifiedFilesFC2";
            }

            //if (CurrentGame != GameType.FarCry3 && CurrentGame != GameType.FarCry4 && CurrentGame != GameType.FarCryPrimal)
            //    FCMainDll = filesToCheckHashes.ElementAt(0).Value[0];

            //FCMainDllF = filesToCheckHashes.ElementAt(0).Key.ToLowerInvariant();
            //FCMainDllFP = filesToCheckHashes.ElementAt(1).Key.ToLowerInvariant();

            Logging.Write("");
            Logging.Write("*****************************************************************");
            Logging.Write("Far Cry " + FCVer + " Mod Installer");
            Logging.Write("  Starting new instance of Mod Installer Dynamic Link Library...");
            Logging.Write("  Current version: " + version);
            Logging.Write("*****************************************************************");

            MoveBINModpacks();
        }

        /// <summary>
        /// Return game ID by selected platform type.
        /// </summary>
        /// <param name="platformType">steam or uplay</param>
        /// <returns>Game ID</returns>
        /*public static string GetLauncherGameID(GameType game, string platformType)
        {
            string gameDir = "wrong";

            if (platformType == "uplay")
            {
                if (game == GameType.FarCry2)
                    gameDir = "Saved Games";

                if (game == GameType.FarCry3)
                    gameDir = "46";

                if (game == GameType.FarCry4)
                    gameDir = "420";

                if (game == GameType.FarCryPrimal)
                    gameDir = "2010";

                if (game == GameType.FarCry5)
                    gameDir = "1803";

                if (game == GameType.FarCryNewDawn)
                    gameDir = "5210";

                if (game == GameType.FarCry6)
                    gameDir = "5266";
            }

            if (platformType == "uplay_ru")
            {
                if (game == GameType.FarCry2)
                    gameDir = "Saved Games";

                if (game == GameType.FarCry3)
                    gameDir = "46";

                if (game == GameType.FarCry4)
                    gameDir = "969";

                if (game == GameType.FarCryPrimal)
                    gameDir = "2010";

                if (game == GameType.FarCry5)
                    gameDir = "1803";

                if (game == GameType.FarCryNewDawn)
                    gameDir = "5210";

                if (game == GameType.FarCry6)
                    gameDir = "5266";
            }

            if (platformType == "steam")
            {
                if (game == GameType.FarCry2)
                    gameDir = "Saved Games";

                if (game == GameType.FarCry3)
                    gameDir = "46";

                if (game == GameType.FarCry4)
                    gameDir = "856";

                if (game == GameType.FarCryPrimal)
                    gameDir = "2029";

                if (game == GameType.FarCry5)
                    gameDir = "4311";

                if (game == GameType.FarCryNewDawn)
                    gameDir = "5211";

                if (game == GameType.FarCry6)
                    gameDir = "920";
            }

            return gameDir;
        }*/

        public string FindAndGetGameID()
        {
            if (CurrentGame == GameType.FarCry2)
            {
                return "Saved Games";
            }

#if LINUXBUILD
            return "linux";
#else
            RegistryKey key = Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\Ubisoft\\Launcher\\Installs\\");
            if (key != null)
            {
                var subs = key.GetSubKeyNames();
                foreach (var sub in subs)
                {
                    RegistryKey game = Registry.LocalMachine.OpenSubKey($"Software\\Wow6432Node\\Ubisoft\\Launcher\\Installs\\{sub}\\");
                    string gamePath = (string)game.GetValue("InstallDir");
                    string exePath = gamePath + "bin\\" + FCExe;

                    if (File.Exists(exePath))
                        return sub;
                }
            }
#endif

            return "bad";
        }

        /// <summary>
        /// Loads and parses MD5 file inside a directory.
        /// </summary>
        /// <param name="dirName">Name of a directory.</param>
        /// <returns>Dictionary with hashes and filenames.</returns>
        private Dictionary<string, string> LoadAndParseMD5(string dirName)
        {
            Dictionary<string, string> md5s = new Dictionary<string, string>();

            string a = Helpers.BaseDir + dirName + "\\" + dirName + ".md5";

            if (File.Exists(a))
            {
                string[] lines = File.ReadAllLines(a);

                foreach (string line in lines)
                {
                    string[] parts = line.Split('*');

                    md5s.Add(parts[1].Trim(), parts[0].Trim());
                }
            }

            return md5s;
        }

        public ModPackInfo ParseModPack(string filename, List<PackageLoadData> files = null)
        {
            ModPackInfo info = new();

            try
            {
                string fName = Path.GetFileName(filename);

                if (fName.StartsWith("_" + FCShortCode + "_"))
                {
                    Logging.Write("Detected modpack file " + fName);

                    using FileStream f = new(filename, FileMode.Open, FileAccess.Read, FileShare.Read);

                    if (f.ReadValueU32() != modpackBin)
                    {
                        Logging.Write("Wrong data in " + fName);
                        f.Close();

                        if (files != null)
                            multithreadPkgErrorPackages = (multithreadPkgErrorPackages == "" ? "" : ", ") + fName;

                        return info;
                    }

                    info.GameType = (GameType)f.ReadByte();

                    info.Version = f.ReadValueU16();
                    if (info.Version == 2)
                    {
                        info.Name = f.ReadStringZ(Encoding.UTF8);
                    }

                    info.PackagesCount = f.ReadValueS32();

                    if (info.GameType != CurrentGame)
                    {
                        Logging.Write(fName + " was created for different game, it can't be loaded.");
                        f.Close();

                        if (files != null)
                            multithreadPkgDifferentGame = (multithreadPkgDifferentGame == "" ? "" : ", ") + (info.Name ?? fName);

                        return info;
                    }

                    if (files != null)
                    {
                        for (int i = 0; i < info.PackagesCount; i++)
                        {
                            string pkgName = f.ReadStringZ(Encoding.UTF8);
                            byte[] pkgMD5 = f.ReadBytes(16);
                            long pkgOffset = f.ReadValueS64();
                            long pkgSize = f.ReadValueS64();

                            long cp = f.Position;

                            //f.Seek(pkgOffset, SeekOrigin.Begin);
                            //f.ReadTillPosition = pkgOffset + pkgSize;

                            using var ff = new PackageFileStream(filename, pkgOffset, pkgOffset + pkgSize);

                            if (ff.Length > hashSize)
                                ff.Seek(ff.Length - hashSize, SeekOrigin.Begin);
                            else
                                ff.Seek(0, SeekOrigin.Begin);

                            MD5 md5 = MD5.Create();
                            byte[] hash = md5.ComputeHash(ff);
                            ff.Close();

                            //f.ReadTillPosition = f.Length;
                            //f.Seek(cp, SeekOrigin.Begin);

                            bool a = Helpers.ByteArrayCompare(pkgMD5, hash);
                            if (a)
                            {
                                if (!files.Any(z => z.FileName == pkgName))
                                {
                                    PackageLoadData data = new
                                    (
                                        IsStream: true,
                                        FileName: pkgName,
                                        ParentObject: FCModifiedFiles + DS + fName,
                                        StreamOffset: pkgOffset,
                                        StreamSize: pkgSize
                                    );
                                    files.Add(data);
                                }
                            }
                            else
                                Logging.Write("Bad MD5 in " + fName + " > " + pkgName);
                        }
                    }

                    f.Close();
                }
            }
            catch (Exception ex)
            {
                Logging.Write(devNote + ex.ToString());
            }

            return info;
        }

        public void LoadPackagesC()
        {
            List<PackageLoadData> files = new();

            if (Directory.Exists(Helpers.BaseDir + FCModifiedFiles))
            {
                DirectoryInfo d = new DirectoryInfo(Helpers.BaseDir + FCModifiedFiles);
                IEnumerable<FileInfo> Files = d.GetFilesByExtensions("." + dirModifiedFilesExt, "." + dirModifiedFilesExtBin, "." + dirModifiedFilesExtBf, "." + dirModifiedFilesExtRar, "." + dirModifiedFilesExtRarP, "." + dirModifiedFilesExt7zip, "." + dirModifiedFilesExtXml);

                foreach (FileInfo file in Files)
                {
                    PackageLoadData data = new
                    (
                        IsStream: false,
                        FileName: file.Name,
                        ParentObject: FCModifiedFiles,
                        StreamOffset: 0,
                        StreamSize: 0
                    );
                    files.Add(data);
                }

                IEnumerable<FileInfo> packedModifiedFiles = d.GetFilesByExtensions("." + dirModifiedFilesPack);
                foreach (FileInfo file in packedModifiedFiles)
                {
                    ParseModPack(file.FullName, files);
                }
            }

            /*DirectoryInfo nextDirs = new DirectoryInfo(Helpers.BaseDir);
            foreach (DirectoryInfo directoryInfo in nextDirs.GetDirectories(FCModifiedFiles + "_*"))
            {
                try
                {
                    Logging.Write("Detected next archive directory " + directoryInfo.Name);
                    Dictionary<string, string> archives = LoadAndParseMD5(directoryInfo.Name);

                    if (archives.Count == 0)
                    {
                        Logging.Write("Archive directory " + directoryInfo.Name + " contains no packages.");
                        continue;
                    }

                    foreach (KeyValuePair<string, string> archi in archives)
                    {
                        if (files.Where(e => e.FileName == archi.Key).Any()) continue;

                        string packagePath = Helpers.BaseDir + directoryInfo.Name + "\\" + archi.Key;

                        if (File.Exists(packagePath))
                        {
                            // to keep compatibility with older hash files
                            /*Stream stream = File.Open(packagePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                            if (stream.Length > hashSize)
                                stream.Seek(stream.Length - hashSize, SeekOrigin.Begin);
                            else
                                stream.Seek(0, SeekOrigin.Begin);

                            MD5 md5 = MD5.Create();
                            string hash = md5.ComputeHash(stream).ByteArrayToHexViaLookup32().ToLowerInvariant();
                            stream.Close();*

                            string hash = CalculateMD5File(packagePath);

                            //MD5 md5 = MD5.Create();
                            //string hash = md5.ComputeHash(File.ReadAllBytes(packagePath)).ByteArrayToHexViaLookup32().ToLowerInvariant();

                            if (hash == archi.Value.ToLowerInvariant())
                            {
                                if (!files.Any(z => z.FileName == archi.Key))
                                {
                                    PackageLoadData data = new
                                    (
                                        IsStream: false,
                                        FileName: archi.Key,
                                        ParentObject: directoryInfo.Name,
                                        StreamOffset: 0,
                                        StreamSize: 0
                                    );
                                    files.Add(data);
                                }
                            }
                            else
                                Logging.Write("Bad MD5 in " + archi.Key);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logging.Write(devNote + ex.ToString());
                }
            }*/

            //files = files.OrderBy(o => o.Key.Name.Replace("." + SharedFunctions.dirModifiedFilesExt, "").Replace("." + SharedFunctions.dirModifiedFilesExtBin, "").Replace("." + SharedFunctions.dirModifiedFilesExtBf, "").Replace("." + SharedFunctions.dirModifiedFilesExtRar, "").Replace("." + SharedFunctions.dirModifiedFilesExtRarP, "").Replace("." + SharedFunctions.dirModifiedFilesExt7zip, "").Replace("." + SharedFunctions.dirModifiedFilesExtXml, ""), new NameLengthComparer()).ToDictionary(t => t.Key, t => t.Value);

            var cq = new ConcurrentQueue<PackageLoadData>(files);
            var tasks = new List<Task>();
            for (int a = 0; a < multithreadPackages; a++) tasks.Add(Task.Factory.StartNew(() =>
            {
                while (cq.TryDequeue(out PackageLoadData file))
                {
                    LoadAndParsePackage(file);
                }
            }, TaskCreationOptions.LongRunning));
            Task.WaitAll(tasks.ToArray());

            /*foreach (PackageLoadData file in files)
                LoadAndParsePackage(file);*/

            VirtualPackages.AddReplacePackages(CurrentGame, Packages);

            int id = 0;
            Packages = Packages.OrderBy(o => o.Name, new NameLengthComparer()).ToList();
            foreach (Package p in Packages)
            {
                p.ID = id;
                id++;
            }

            foreach (Package pkg in Packages.Where(a => a.Name != noName))
            {
                IEnumerable<Package> pkgs = Packages.Where(p => p.Internal_LoadData.FileName == pkg.Internal_LoadData.FileName && p.Name == noName);

                if (pkgs.Any())
                    pkg.Internal_ChildrenPackages = new();

                foreach (Package pkgChild in pkgs)
                {
                    pkgChild.Internal_ParentPackage = pkg;
                    pkg.Internal_ChildrenPackages.Add(pkgChild);
                }

                LoadWwiseMediaIDs(pkg);
            }

            VerifySelectedPackages();
        }

        /// <summary>
        /// Load package archive and parse all info files.
        /// </summary>
        private void LoadAndParsePackage(PackageLoadData loadData)
        {
            Logging.Write(loadData.FileName + " - Loading package...");

            string iso = "null"; // currentLanguage.ToUpperInvariant();

            try
            {
                if (loadData.FileName.EndsWith(dirModifiedFilesExt7zip))
                {
                    if (loadData.GetLength() > 50000000)
                    {
                        Logging.Write(loadData.FileName + " - Package is in 7zip format and is bigger than 50MB. This can cause very high loading times because 7zip is not suitable for seeking in file. The package was not loaded.");
                        return;
                    }
                }

                PackageArchive archive = PackageArchive.LoadArchive(loadData);
                foreach (PackageArchiveEntry entry in archive.Entries)
                {
                    string entryName = entry.Name.ToLowerInvariant();

                    if (entryName == "info.xml" || entryName == "info_replace.xml" || entryName == "info_replace.bin" || entryName == "info_replace.bf" || entryName == "info_binary.xml" || entryName == "info_script.xml")
                    {
                        MIXDocument doc;
                        Stream stream = entry.Open();

                        if (entryName == "info_replace.bin")
                        {
                            entryName = "info_replace.xml";

                            MemoryStream ms = new();
                            stream.CopyTo(ms);
                            ms.Seek(0, SeekOrigin.Begin);
                            doc = MIXDocument.Load(BinaryInfoReplaceDeserialize(ms), loadData.FileName + " - " + entryName, true);
                        }
                        else if (entryName == "info_replace.bf")
                        {
                            entryName = "info_replace.xml";

                            MemoryStream ms = new();
                            stream.CopyTo(ms);
                            ms.Seek(0, SeekOrigin.Begin);
                            ms = new(Brainfuck.DecodeBinary(ms.ToArray()));
                            doc = MIXDocument.Load(BinaryInfoReplaceDeserialize(ms), loadData.FileName + " - " + entryName, true);
                        }
                        else
                            doc = MIXDocument.Load(stream, loadData.FileName + " - " + entryName, true);

                        stream.Close();

                        MIXElement root = null;

                        string type = "";
                        bool oldType = false;

                        void parseRootName(string infoRootName, string infoRootNameOld)
                        {
                            root = doc.Element(infoRootName);

                            if (root == null)
                            {
                                foreach (string irv in infoRootVersions)
                                {
                                    var a = doc.Element(infoRootName + "_" + irv);
                                    if (a != null)
                                    {
                                        root = a;
                                        break;
                                    }
                                }
                            }

                            // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                            // DEPRECATED
                            if (root == null)
                            {
                                root = doc.Element(infoRootNameOld);
                                oldType = true;

                                if (root == null)
                                {
                                    foreach (string irv in infoRootVersions)
                                    {
                                        var a = doc.Element(infoRootNameOld + "_" + irv);
                                        if (a != null)
                                        {
                                            root = a;
                                            break;
                                        }
                                    }
                                }
                            }
                            // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                        }

                        switch (entryName)
                        {
                            case "info.xml":
                                parseRootName("PackageInfo", "Info");
                                type = "info";
                                break;
                            case "info_replace.xml":
                                parseRootName("PackageInfoReplace", "InfoReplace");
                                type = "info_replace";
                                break;
                            case "info_binary.xml":
                                parseRootName("PackageInfoBinary", "InfoBinary");
                                type = "info_binary";
                                break;
                            case "info_script.xml":
                                parseRootName("PackageInfoScript", "");
                                type = "info_script";
                                break;
                        }

                        if (oldType && (CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry6 || CurrentGame == GameType.FarCryPrimal || CurrentGame == GameType.FarCry2))
                        {
                            Logging.Write(loadData.FileName + " - Package uses old format which is not compatible with new Mod Installer. Use new package format.");
                            continue;
                        }

                        if (oldType)
                            Logging.Write(loadData.FileName + " - Package uses old definitions.");

                        if (!oldType && !doc.HasDeclaration)
                        {
                            //Logging.Write("Package " + file.Name + " doesn't contain XML declaration.");
                            continue;
                        }

                        if (root == null)
                            continue;

                        /*if (root.Attribute("ReqVer") != null)
                        {
                            ulong reqVer = ulong.Parse(root.Attribute("ReqVer").Value);
                            if (reqVer != 0)
                            {
                                if (reqVer > intVer)
                                    continue;
                            }
                        }*/

                        Package package = new(loadData);
                        //package.Filename = file.Name;
                        package.HeaderPicture1 = root.Element("HeaderPicture1")?.Value;
                        package.HeaderPicture2 = root.Element("HeaderPicture2")?.Value;

                        package.HeaderPicture3 = root.Element("HeaderPicture3")?.Value;
                        if (CurrentGame == GameType.FarCry2 && package.HeaderPicture3 != "")
                        {
                            package.HeaderPicture3 = null;
                            Logging.Write(loadData.FileName + " - Third package picture is not supported. Picture will not be displayed.");
                        }

                        package.Header1 = root.Element("Header1")?.Value;
                        package.Header2 = root.Element("Header2")?.Value;

                        package.Header3 = root.Element("Header3")?.Value;
                        if (CurrentGame == GameType.FarCry2 && package.Header3 != "")
                        {
                            package.Header3 = null;
                            Logging.Write(loadData.FileName + " - Third package header is not supported. Picture will not be displayed.");
                        }

                        package.Category = root.Element("Category")?.Value;
                        package.Category ??= "0";
                        package.OwnCategory = root.Element("OwnCategory")?.Value;
                        package.Category = package.OwnCategory != null ? "99999" : package.Category;
                        package.Plus18 = root.Element("Plus18")?.Value.ToLowerInvariant() == "true";
                        //package.Internal_ModifiedFilesDir = directory;
                        package.Author = root.Element("Author")?.Value;

                        package.Name = noName;
                        package.Description = "";
                        MIXElement name = root.Element("Name");
                        if (name != null && name.Value != "" && !oldType)
                            package.Name = name.Value;

                        if (name != null && name.Value != "" && oldType)
                            throw new Exception("Cannot use Name with old package type.");

                        MIXElement description = root.Element("Description");
                        if (description != null)
                        {
                            // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                            // DEPRECATED
                            string[] desc = description.Value.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                            if (name == null)
                            {
                                package.Name = desc[0];
                                desc[0] = "";
                            }
                            // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

                            for (int a = 0; a < desc.Length; a++)
                            {
                                desc[a] = desc[a].Trim();
                            }
                            string fDesc = string.Join("\n", desc); // Regex.Replace(, @"[ ]+", " ");
                            var regex = new Regex(Regex.Escape("\n"));
                            package.Description = regex.Replace(fDesc, "", 1);
                        }

                        // ------------------------------
                        // localized name and description
                        MIXElement nameLang = root.Element("Name" + iso);
                        if (nameLang != null)
                            package.Name = nameLang.Value;

                        MIXElement descLang = root.Element("Description" + iso);
                        if (descLang != null)
                            package.Description = descLang.Value;

                        LanguagePackage lp = null;
                        string pkgF = loadData.FileName.ToLowerInvariant();
                        if (Languages.PackagesLang != null && Languages.PackagesLang.ContainsKey(pkgF))
                            lp = Languages.PackagesLang[pkgF];

                        if (lp != null && package.Name != noName)
                        {
                            package.Name = lp.Name;
                            package.Description = lp.Description;
                        }
                        // ------------------------------

                        if (package.Name != noName)
                        {
                            IEnumerable<MIXElement> games;
                            if (oldType)
                                games = root.Element("Games")?.Elements("Game");
                            else
                                games = root.Element("Games").Elements("Game");

                            package.Games = new();
                            if (games != null)
                            {
                                foreach (MIXElement g in games)
                                    package.Games.Add(g.Value);

                                if (package.Games.Count > 0 && !package.Games.Contains(FCShortCode))
                                {
                                    Logging.Write(loadData.FileName + " - Package was created for different game, it can't be loaded.");
                                    multithreadPkgDifferentGame += (multithreadPkgDifferentGame == "" ? "" : ", ") + package.Name;
                                    continue;
                                }
                            }
                        }


                        MIXElement parentDir = root.Element("ParentDir");
                        if (parentDir != null)
                            if (Path.GetFileName(loadData.ParentObject) != parentDir.Value)
                            {
                                Logging.Write(loadData.FileName + " - Package was intended to be used within modpack.");
                                /*Logging.Write(loadData.FileName + " - Package has own ModifiedFiles folder, it can't be loaded.");
                                multithreadPkgParentDir += (multithreadPkgParentDir == "" ? "" : ", ") + package.Name;
                                continue;*/
                            }


                        package.CannotBeEnabledWith = new List<string>();
                        IEnumerable<MIXElement> CannotBeEnabledWith = root.Element("CannotBeEnabledWith")?.Elements("Package");
                        if (CannotBeEnabledWith != null)
                        {
                            foreach (MIXElement g in CannotBeEnabledWith)
                                package.CannotBeEnabledWith.Add(g.Value);
                        }

                        package.OnlyOne = new();
                        IEnumerable<MIXElement> onlyOnes = root.Element("OnlyOnes")?.Elements("OnlyOne");
                        if (onlyOnes != null)
                        {
                            foreach (MIXElement g in onlyOnes)
                            {
                                OnlyOne oo = new();
                                oo.Value = g.Value;

                                var ooOpt = g.Attribute("Option");
                                if (ooOpt != null)
                                    oo.ActiveOption = ooOpt.Value;

                                package.OnlyOne.Add(oo);
                            }
                        }

                        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                        // DEPRECATED
                        else
                        {
                            IEnumerable<MIXElement> oo = root.Elements("OnlyOne");
                            if (oo != null && oo.Any())
                            {
                                if (!oldType) throw new Exception(loadData.FileName + " - New type of package contains old definition of OnlyOne.");

                                foreach (MIXElement e in oo)
                                    package.OnlyOne.Add(new() { Value = e.Value });
                            }
                        }
                        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!


                        package.DefaultInclude = root.Element("DefaultInclude")?.Value.ToLowerInvariant() == "true";
                        if (IncludeFile.Count > 0 && IncludeFile.ContainsKey(loadData.FileName))
                        {
                            package.Include = IncludeFile[loadData.FileName];
                        }
                        else
                        {
                            if (IncludeFile.Count == 0)
                                package.Include = root.Element("DefaultInclude")?.Value.ToLowerInvariant() == "true";
                            else
                                package.Include = false;
                        }

                        IEnumerable<MIXElement> dependencies = root.Element("Dependencies")?.Elements("Dependency");
                        if (dependencies != null && dependencies.Any())
                        {
                            package.Dependencies = new();
                            foreach (MIXElement dependency in dependencies)
                            {
                                PackageDependency pd = new();
                                pd.Name = dependency.Attribute("Name")?.Value;

                                // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                                // DEPRECATED
                                MIXAttribute depOpt = dependency.Attributes().Where(a => a.Name.StartsWith("Option") && a.Name != "Option").FirstOrDefault();
                                if (depOpt != null)
                                {
                                    pd.OptionID = depOpt.Name.Replace("Option", "");
                                    pd.OptionVal = depOpt.Value;
                                    pd.OptionValIndx = 0;

                                    package.DependencyHasOption = true;
                                }
                                // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

                                depOpt = dependency.Attributes().Where(a => a.Name == "Option").FirstOrDefault();
                                if (depOpt != null)
                                {
                                    string[] valP = depOpt.Value.Split('|');

                                    pd.OptionID = valP[0];
                                    pd.OptionVal = valP[1];
                                    pd.OptionValIndx = valP.Length > 2 ? int.Parse(valP[2]) : 0;

                                    package.DependencyHasOption = true;
                                }

                                string attrAct = dependency.Attribute("Action").Value;
                                if (attrAct == "nothing") pd.Action = PackageDependency.DepAction.Nothing;
                                if (attrAct == "and") pd.Action = PackageDependency.DepAction.AND;
                                if (attrAct == "or") pd.Action = PackageDependency.DepAction.OR;
                                if (attrAct == "optional") pd.Action = PackageDependency.DepAction.Optional;

                                pd.Packages = new();
                                foreach (MIXElement depPkg in dependency.Elements("Package"))
                                {
                                    pd.Packages.Add(depPkg.Value); //.Attribute("File")
                                }
                                package.Dependencies.Add(pd);
                            }
                        }
                        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                        // DEPRECATED
                        else
                        {
                            string deps = root.Element("Dependencies")?.Value;
                            if (deps != null)
                            {
                                if (!oldType) throw new Exception(loadData.FileName + " - New type of package contains old definition of Dependencies.");

                                Logging.Write(loadData.FileName + " - Package uses old definition of Dependencies.");

                                package.Dependencies = new();

                                string[] depsPkgs = deps.Split(',');

                                foreach (string depPkg in depsPkgs)
                                {
                                    PackageDependency pd = new();
                                    pd.Name = depPkg;
                                    pd.Action = PackageDependency.DepAction.Nothing;
                                    package.Dependencies.Add(pd);
                                }

                                //if (package.Dependencies != null) File.AppendAllText("a.txt", file.Name + Environment.NewLine);
                            }
                        }
                        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

                        IEnumerable<MIXElement> options = root.Element("Options")?.Elements("Option");
                        if (options != null && options.Any())
                        {
                            package.Options = new();

                            foreach (MIXElement option in options)
                            {
                                PackageOption po = new();
                                po.OptionInternalID = package.Options.Count;
                                po.OptionID = option.Attribute("ID").Value;

                                if (package.Options.Any(a => a.OptionID == po.OptionID))
                                    throw new Exception(loadData.FileName + " - An option with ID " + po.OptionID + " already exists. Package was not loaded.");

                                po.OptionName = option.Attribute("name").Value;
                                //po.OptionNames.AddRange(option.Elements("option").Select(e => e.Attribute("name").Value).ToArray());
                                //po.OptionValues.AddRange(option.Elements("option").Select(e => e.Attribute("value").Value).ToArray());

                                IEnumerable<MIXElement> optVals = option.Elements("option");
                                foreach (var optVal in optVals)
                                {
                                    List<string> addVal = new();
                                    IEnumerable<MIXAttribute> optValAttrs = optVal.Attributes().Where(a => a.Name.StartsWith("value"));
                                    foreach (var optValAttr in optValAttrs)
                                        addVal.Add(optValAttr.Value);
                                    po.OptionValues.Add(addVal);
                                }

                                if (IncludeFileOption.Count > 0 && IncludeFileOption.ContainsKey(loadData.FileName) && IncludeFileOption[loadData.FileName].ContainsKey(po.OptionID))
                                    po.OptionSelected = IncludeFileOption[loadData.FileName][po.OptionID];
                                else
                                    po.OptionSelected = 0;

                                // ------------------------------
                                // localized name
                                MIXAttribute optNameLang = option.Attribute("name" + iso);
                                if (optNameLang != null)
                                    po.OptionName = optNameLang.Value;

                                LanguagePackageOption lpo = null;
                                if (lp != null && lp.Options.ContainsKey(po.OptionID))
                                    lpo = lp.Options[po.OptionID];

                                if (lpo != null)
                                {
                                    po.OptionName = lpo.Name;
                                }
                                // ------------------------------

                                IEnumerable<MIXElement> optValNames = option.Elements("option");
                                foreach (MIXElement optValName in optValNames)
                                {
                                    string nm = optValName.Attribute("name").Value;
                                    //string v = optValName.Attribute("value").Value;

                                    // ------------------------------
                                    // localized name
                                    MIXAttribute optValNameLang = optValName.Attribute("name" + iso);
                                    if (optValNameLang != null)
                                        nm = optValNameLang.Value;

                                    if (lp != null && lpo.Vals.Count > po.OptionNames.Count)
                                    {
                                        nm = lpo.Vals[po.OptionNames.Count];
                                    }
                                    // ------------------------------

                                    po.OptionNames.Add(nm);
                                }

                                if (CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal)
                                    for (int i = 0; i < po.OptionNames.Count; i++)
                                        po.OptionNames[i] = po.OptionNames[i].ToUpper();

                                package.Options.Add(po);
                            }
                        }
                        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                        // DEPRECATED
                        else
                        {
                            IEnumerable<MIXElement> option = root.Element("Option")?.Elements("option");
                            if (option != null && option.Any())
                            {
                                if (!oldType) throw new Exception(loadData.FileName + " - New type of package contains old definition of Option.");

                                Logging.Write(loadData.FileName + " - Package uses old definition of Option.");

                                package.Options = new();

                                PackageOption po = new();
                                po.OptionInternalID = package.Options.Count;
                                po.OptionID = "0";
                                po.OptionName = root.Element("Option").Attribute("name").Value;
                                po.OptionNames.AddRange(root.Element("Option").Elements("option").Select(e => e.Attribute("name").Value).ToArray());
                                //po.OptionValues.AddRange(root.Element("Option").Elements("option").Select(e => e.Attribute("value").Value).ToArray());

                                IEnumerable<MIXElement> optVals = root.Element("Option").Elements("option");
                                foreach (var optVal in optVals)
                                {
                                    List<string> addVal = new();
                                    addVal.Add(optVal.Attribute("value").Value);
                                    po.OptionValues.Add(addVal);
                                }

                                if (IncludeFileOption.Count > 0 && IncludeFileOption.ContainsKey(loadData.FileName) && IncludeFileOption[loadData.FileName].ContainsKey(po.OptionID))
                                    po.OptionSelected = IncludeFileOption[loadData.FileName][po.OptionID];
                                else
                                    po.OptionSelected = 0;

                                if (CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal)
                                    for (int i = 0; i < po.OptionNames.Count; i++)
                                        po.OptionNames[i] = po.OptionNames[i].ToUpper();

                                package.Options.Add(po);
                            }
                        }
                        // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

                        IEnumerable<MIXElement> diceRolls = root.Element("Dice")?.Elements("Roll");
                        if (diceRolls != null && diceRolls.Any())
                        {
                            package.Dice = new();

                            foreach (MIXElement diceRoll in diceRolls)
                            {
                                string rollID = diceRoll.Attribute("ID").Value;
                                ulong min = ulong.Parse(diceRoll.Attribute("Min").Value);
                                ulong max = ulong.Parse(diceRoll.Attribute("Max").Value);

                                package.Dice.Add(rollID, new() { Min = min, Max = max, Selected = 0 });
                            }
                        }

                        IEnumerable<MIXElement> computeDatas = root.Element("ComputeData")?.Elements("Compute");
                        if (computeDatas != null && computeDatas.Any())
                        {
                            package.ComputeDatas = new();

                            foreach (MIXElement computeData in computeDatas)
                            {
                                string cdID = computeData.Attribute("ID").Value;
                                string cdValue = computeData.Attribute("Value").Value;
                                string cdProcess = computeData.Attribute("Process").Value;

                                package.ComputeDatas.Add(cdID, new() { Value = cdValue, Process = cdProcess });
                            }
                        }

                        // ***********************************************************************************************************************
                        // ************** specific parts

                        if (type == "info")
                        {
                            IEnumerable<MIXElement> pairs = root.Element("Pairs")?.Elements("Pair");
                            IEnumerable<MIXElement> directories = root.Element("Directories")?.Elements("Directory");
                            //IEnumerable<MIXElement> external = root.Element("External")?.Elements("File");

                            if ((pairs == null || !pairs.Any()) && (directories == null || !directories.Any()))
                            {
                                Logging.Write(loadData.FileName + " - Loading alternative package files structure...");
                                package.Files = AlternativePackageFiles(archive.Entries, package);
                                Logging.Write(loadData.FileName + " - Alternative package files structure loaded.");
                            }
                            else
                            {
                                Logging.Write(loadData.FileName + " - Loading package files...");

                                package.Files = new List<PackageFile>();

                                if (pairs != null)
                                {
                                    foreach (MIXElement pair in pairs)
                                    {
                                        PackageFile packageFile = new PackageFile();
                                        packageFile.Source = pair.Element("Source").Value.Replace("/", "\\").ToLowerInvariant();
                                        packageFile.Internal_AlternativePackageFile = false;
                                        packageFile.Internal_ParentPackage = package;
                                        //packageFile.Internal_LoadData = loadData;
                                        //packageFile.Internal_ModifiedFilesDir = directory;
                                        //packageFile.Internal_PackageFileName = package.Filename;

                                        bool prepacked = pair.Element("Prepacked")?.Value.ToLowerInvariant() == "true";
                                        bool prepackedHD = pair.Element("PrepackedHD")?.Value.ToLowerInvariant() == "true";
                                        packageFile.Prepacked = prepacked || prepackedHD;

                                        packageFile.ToDatFile = new();
                                        IEnumerable<MIXElement> toDats = pair.Element("ToDatFiles")?.Elements("ToDatFile");
                                        if (toDats == null)
                                            packageFile.ToDatFile.Add(FCMainModifyFile + ".fat");
                                        else
                                            foreach (MIXElement toDat in toDats)
                                            {
                                                packageFile.ToDatFile.Add(toDat.Value.Replace('\\', DS).Replace('/', DS).ToLowerInvariant());
                                            }

                                        if (prepackedHD)
                                        {
                                            packageFile.ToDatFile.Clear();
                                            packageFile.ToDatFile.Add(HDFileName);
                                        }

                                        MIXElement optD = pair.Element("Option");
                                        if (optD != null)
                                        {
                                            package.OptionForFileExist = true;

                                            if (optD.Value.Contains('|'))
                                            {
                                                string[] valP = optD.Value.Split('|');

                                                packageFile.OptionID = valP[0];
                                                packageFile.OptionVal = valP[1];
                                                packageFile.OptionValIndx = valP.Length > 2 ? int.Parse(valP[2]) : 0;
                                            }
                                            // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                                            // DEPRECATED
                                            else
                                            {
                                                packageFile.OptionVal = optD.Value;
                                                packageFile.OptionValIndx = 0;

                                                MIXAttribute optID = optD.Attribute("ID");
                                                if (optID != null)
                                                    packageFile.OptionID = optID.Value;
                                                else
                                                    packageFile.OptionID = "0";
                                            }
                                            // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                                        }

                                        if (packageFile.Prepacked)
                                        {
                                            packageFile.SetTarget(entry.FullName.ToLowerInvariant() + Helpers.RandomString(), CurrentGame);

                                            packageFile.Internal_PrepackedFiles = new(LoadPrepackedFiles(packageFile));
                                        }
                                        else
                                        {
                                            packageFile.FromDatFile = pair.Element("FromDatFile")?.Value.Replace('\\', DS).Replace('/', DS).ToLowerInvariant();
                                            packageFile.FromDatFile ??= "";
                                            packageFile.SetTarget(pair.Element("Target").Value.Replace("/", "\\").ToLowerInvariant(), CurrentGame);
                                            //packageFile.UseHD = pair.Element("UseHD")?.Value == "true";
                                            //packageFile.UseHDAndPatch = pair.Element("UseHDAndPatch")?.Value == "true";
                                            packageFile.Overwrite = pair.Element("Overwrite")?.Value.ToLowerInvariant() == "true";

                                            if (pair.Element("UseHD")?.Value == "true")
                                            {
                                                packageFile.ToDatFile.Clear();
                                                packageFile.ToDatFile.Add(HDFileName);
                                            }
                                            if (pair.Element("UseHDAndPatch")?.Value == "true")
                                                packageFile.ToDatFile.Add(HDFileName);
                                        }

                                        bool external = pair.Element("External")?.Value.ToLowerInvariant() == "true";
                                        if (external)
                                        {
                                            packageFile.External = true;
                                            packageFile.ToDatFile = new();
                                            packageFile.ToDatFile.Add(externalOutDat);
                                            packageFile.FromDatFile = "";
                                            packageFile.Prepacked = false;
                                            packageFile.Internal_PrepackedFiles = null;
                                            packageFile.Overwrite = false;
                                        }

                                        package.Files.Add(packageFile);

                                        if (packageFile.Source.ContainsAll('{', '}') || packageFile.Target.ContainsAll('{', '}'))
                                            package.FilesOptionsVars = true;
                                    }
                                }

                                if (directories != null)
                                {
                                    foreach (MIXElement dir in directories)
                                    {
                                        string dirName = dir.Element("SourcePath").Value.Replace("/", "\\").ToLowerInvariant();
                                        string outDirName = dir.Element("TargetPath").Value.Replace("/", "\\").ToLowerInvariant();

                                        Logging.Write(loadData.FileName + " - Processing directory " + dirName);

                                        if (!dirName.EndsWith("\\"))
                                        {
                                            Logging.Write(loadData.FileName + " - SourcePath must ends with \\.");
                                            continue;
                                        }

                                        if (!outDirName.EndsWith("\\"))
                                        {
                                            Logging.Write(loadData.FileName + " - TargetPath must ends with \\.");
                                            continue;
                                        }

                                        string dirOption = dir.Element("Option")?.Value;
                                        string dirOptionVal = "0";
                                        int dirOptionValIndx = 0;
                                        if (dirOption != null)
                                        {
                                            dirOptionVal = dir.Element("Option")?.Attribute("ID")?.Value ?? "0";
                                            dirOptionValIndx = int.Parse(dir.Element("Option")?.Attribute("ValIndex")?.Value ?? "0");
                                        }

                                        var pfs = AlternativePackageFiles(archive.Entries, package, dirName);

                                        IEnumerable<MIXElement> toDats = dir.Element("ToDatFiles")?.Elements("ToDatFile");

                                        foreach (PackageFile pf in pfs)
                                        {
                                            pf.SetTarget(outDirName + pf.Target.Replace(dirName, ""), CurrentGame);
                                            pf.ToDatFile = new();

                                            if (dirOption != null)
                                            {
                                                package.OptionForFileExist = true;
                                                pf.OptionVal = dirOption;
                                                pf.OptionID = dirOptionVal;
                                                pf.OptionValIndx = dirOptionValIndx;
                                            }

                                            /*if (!pf.Prepacked && !pf.PrepackedHD)
                                            {
                                                pf.UseHD = dir.Element("UseHD")?.Value == "true";
                                                pf.UseHDAndPatch = dir.Element("UseHDAndPatch")?.Value == "true";
                                            }*/

                                            if (toDats == null)
                                                pf.ToDatFile.Add(FCMainModifyFile + ".fat");
                                            else
                                                foreach (MIXElement toDat in toDats)
                                                {
                                                    pf.ToDatFile.Add(toDat.Value.Replace('\\', DS).Replace('/', DS).ToLowerInvariant());
                                                }

                                            if (dir.Element("UseHD")?.Value == "true")
                                            {
                                                pf.ToDatFile.Clear();
                                                pf.ToDatFile.Add(HDFileName);
                                            }
                                            if (dir.Element("UseHDAndPatch")?.Value == "true")
                                                pf.ToDatFile.Add(HDFileName);

                                            bool external = dir.Element("External")?.Value.ToLowerInvariant() == "true";
                                            if (external)
                                            {
                                                pf.External = true;
                                                pf.ToDatFile = new();
                                                pf.ToDatFile.Add(externalOutDat);
                                                pf.FromDatFile = "";
                                                pf.Prepacked = false;
                                                pf.Internal_PrepackedFiles = null;
                                                pf.Overwrite = false;
                                            }

                                            package.Files.Add(pf);
                                        }
                                    }
                                }

                                /*if (external != null)
                                {
                                    foreach (MIXElement pair in external)
                                    {
                                        PackageFile packageFile = new PackageFile();
                                        packageFile.Source = pair.Element("Source").Value.Replace("/", "\\").ToLowerInvariant();
                                        packageFile.Target = pair.Element("Target").Value.Replace("/", "\\").ToLowerInvariant();
                                        packageFile.Internal_AlternativePackageFile = false;
                                        packageFile.Internal_ModifiedFilesDir = directory;
                                        packageFile.Internal_PackageFileName = package.Filename;
                                        packageFile.External = true;
                                        packageFile.ToDatFile = new();
                                        packageFile.ToDatFile.Add(externalOutDat);

                                        packageFile.OptionVal = pair.Element("Option")?.Value;
                                        if (packageFile.OptionVal != null)
                                        {
                                            package.OptionForFileExist = true;

                                            MIXAttribute optID = pair.Element("Option")?.Attribute("ID");
                                            if (optID != null)
                                                packageFile.OptionID = optID.Value;
                                            else
                                                packageFile.OptionID = "0";
                                        }

                                        package.Files.Add(packageFile);
                                    }
                                }*/

                                Logging.Write(loadData.FileName + " - Package files loaded.");
                            }
                        }

                        // **************

                        if (type == "info_replace")
                        {
                            var tmpls = root.Element("Templates");

                            //if (tmpls != null)
                            //    ReplacerEngine.ReplacePackage_MakeBinaryValues(tmpls, file.Name);

                            IEnumerable<MIXElement> tmplsChilds = tmpls?.Elements("Template");
                            if (tmpls != null && !tmplsChilds.Any())
                                tmplsChilds = tmpls?.Elements("template");

                            package.IsReplacePackage = true;
                            package.Templates = tmplsChilds;
                            package.Replaces = new();

                            IEnumerable<MIXElement> replaces = root.Element("Replaces")?.Elements("Replace");
                            if (replaces != null)
                                foreach (MIXElement replace in replaces)
                                {
                                    //ReplacerEngine.ReplacePackage_MakeBinaryValues(replace, file.Name);
                                    var rpc = new PkgReplace();
                                    rpc.RequiredFile = new();

                                    MIXAttribute requiredFile = replace.Attribute("RequiredFile");
                                    string[] requiredFiles = requiredFile.Value.Split(',');

                                    for (int i = 0; i < requiredFiles.Length; i++)
                                    {
                                        string tmp = requiredFiles[i].Replace(" ", "");
                                        tmp = tmp.Replace("/", "\\");
                                        tmp = tmp.Replace("\t", "");
                                        requiredFiles[i] = tmp.ToLowerInvariant();
                                    }

                                    foreach (string reqFile in requiredFiles)
                                    {
                                        rpc.RequiredFile.Add(reqFile);
                                    }

                                    rpc.Replace = replace;

                                    rpc.CanBeOmitted = false;
                                    MIXAttribute canBeOmitted = replace.Attribute("CanBeOmitted");
                                    if (canBeOmitted != null && canBeOmitted.Value == "true")
                                        rpc.CanBeOmitted = true;

                                    package.Replaces.Add(rpc);
                                }
                        }

                        // **************

                        if (type == "info_binary")
                        {
                            package.IsBinaryPackage = true;
                            package.BinaryReplaces = new List<BinaryReplace>();
                            package.RsrcReplaces = new List<RsrcReplace>();

                            string deprecatedFileDef = root.Element("File")?.Value.Replace('\\', DS).Replace('/', DS);

                            IEnumerable<MIXElement> binaryReplaces = root.Element("BinaryReplaces")?.Elements("BinaryReplace");
                            if (binaryReplaces != null)
                            {
                                foreach (MIXElement binaryReplace in binaryReplaces)
                                {
                                    BinaryReplace br = new BinaryReplace
                                    {
                                        Find = binaryReplace.Element("FindBytes").Value.Replace(" ", "").StringToByteArray(),
                                        Replace = binaryReplace.Element("ReplaceBytes").Value.Replace(" ", "").StringToByteArray()
                                    };

                                    br.WhichOccurence = new();
                                    string WhichOccurence = binaryReplace.Attribute("WhichOccurence")?.Value;
                                    if (WhichOccurence != null && WhichOccurence != "")
                                    {
                                        if (WhichOccurence.Contains(","))
                                        {
                                            string[] pa = WhichOccurence.Split(',');
                                            foreach (string p in pa)
                                                br.WhichOccurence.Add(int.Parse(p));
                                        }
                                        else
                                            br.WhichOccurence.Add(int.Parse(WhichOccurence));
                                    }

                                    br.OptionVal = binaryReplace.Element("Option")?.Value;
                                    if (br.OptionVal != null)
                                    {
                                        package.OptionForFileExist = true;

                                        MIXAttribute optID = binaryReplace.Element("Option")?.Attribute("ID");
                                        if (optID != null)
                                            br.OptionID = optID.Value;
                                        else
                                            br.OptionID = "0";

                                        MIXAttribute optValIndx = binaryReplace.Element("Option")?.Attribute("ValIndex");
                                        if (optValIndx != null)
                                            br.OptionValIndx = int.Parse(optValIndx.Value);
                                        else
                                            br.OptionValIndx = 0;

                                    }

                                    br.Files = new();
                                    IEnumerable<MIXElement> binFiles = binaryReplace.Element("Files")?.Elements("File");
                                    if (binFiles != null)
                                    {
                                        foreach (MIXElement binFile in binFiles)
                                        {
                                            bool e = true;
                                            string a = binFile.Attribute("MustExist")?.Value;
                                            if (a != null)
                                            {
                                                if (a == "false")
                                                    e = false;
                                            }

                                            br.Files.Add(binFile.Value.Replace('\\', DS).Replace('/', DS), e);
                                        }
                                    }
                                    else
                                    {
                                        if (deprecatedFileDef != null && deprecatedFileDef != "")
                                            br.Files.Add(deprecatedFileDef, false);
                                    }

                                    package.BinaryReplaces.Add(br);
                                }
                            }

                            IEnumerable<MIXElement> rsrcReplaces = root.Element("RsrcReplaces")?.Elements("RsrcReplace");
                            if (rsrcReplaces != null)
                            {
                                foreach (MIXElement rsrcReplace in rsrcReplaces)
                                {
                                    RsrcReplace br = new RsrcReplace
                                    {
                                        ResID = int.Parse(rsrcReplace.Element("ResID").Value),
                                        RscFolder = int.Parse(rsrcReplace.Element("RscFolder").Value),
                                        FolderName = rsrcReplace.Element("FolderName").Value,
                                        RscFileName = rsrcReplace.Element("RscFileName").Value
                                    };

                                    br.OptionVal = rsrcReplace.Element("Option")?.Value;
                                    if (br.OptionVal != null)
                                    {
                                        package.OptionForFileExist = true;

                                        MIXAttribute optID = rsrcReplace.Element("Option")?.Attribute("ID");
                                        if (optID != null)
                                            br.OptionID = optID.Value;
                                        else
                                            br.OptionID = "0";

                                        MIXAttribute optValIndx = rsrcReplace.Element("Option")?.Attribute("ValIndex");
                                        if (optValIndx != null)
                                            br.OptionValIndx = int.Parse(optValIndx.Value);
                                        else
                                            br.OptionValIndx = 0;
                                    }

                                    br.Files = new();
                                    IEnumerable<MIXElement> binFiles = rsrcReplace.Element("Files")?.Elements("File");
                                    if (binFiles != null)
                                    {
                                        foreach (MIXElement binFile in binFiles)
                                            br.Files.Add(binFile.Value.Replace('\\', DS).Replace('/', DS), binFile.Attribute("MustExist")?.Value == "true");
                                    }
                                    else
                                    {
                                        if (deprecatedFileDef != null && deprecatedFileDef != "")
                                            br.Files.Add(deprecatedFileDef, false);
                                    }

                                    package.RsrcReplaces.Add(br);
                                }
                            }
                        }

                        // **************

                        if (type == "info_script")
                        {
                            package.IsScriptPackage = true;
                            package.Include = false; // script pkgs must be always not included

                            IEnumerable<MIXElement> scriptFiles = root.Element("Script")?.Elements("File");

                            if (scriptFiles != null)
                            {
                                package.ScriptFiles = new();

                                foreach (MIXElement scriptFile in scriptFiles)
                                {
                                    PackageScriptFile psf = new();
                                    psf.Source = scriptFile.Value.Replace("/", "\\").ToLowerInvariant();

                                    PackageArchiveEntry zipEntry = archive.Entries.Where(e => e.Name.ToLowerInvariant() == psf.Source).SingleOrDefault();
                                    Stream scriptStream = zipEntry.Open();
                                    MemoryStream m = new();
                                    scriptStream.CopyTo(m);
                                    scriptStream.Dispose();
                                    scriptStream.Close();
                                    zipEntry = null;
                                    m.Seek(0, SeekOrigin.Begin);

                                    List<string> hashes = new();
                                    MD5 md5 = MD5.Create();

                                    MIXAttribute option = scriptFile.Attributes()?.Where(a => a.Name.StartsWith("Option"))?.SingleOrDefault();
                                    if (option != null)
                                    {
                                        package.OptionForFileExist = true;
                                        psf.OptionID = option.Name.Replace("Option", "");

                                        string[] valP = option.Value.Split('|');

                                        psf.OptionVal = valP[0];
                                        psf.OptionValIndx = valP.Length > 1 ? int.Parse(valP[1]) : 0;
                                    }

                                    if (package.Options != null)
                                        foreach (var o in package.Options)
                                        {
                                            foreach (var oo in o.OptionValues)
                                            {
                                                for (int i = 0; i < oo.Count; i++)
                                                {
                                                    string optVarName = optionReplaceVar + (o.OptionID != "0" ? o.OptionID + "**" : "") + (i > 0 ? i.ToString() + "**" : "");
                                                    byte[] tmp = Helpers.ReplaceBytes(m.ToArray(), Encoding.ASCII.GetBytes(optVarName), Encoding.ASCII.GetBytes(oo[i]));
                                                    hashes.Add(md5.ComputeHash(tmp).ByteArrayToHexViaLookup32().ToLowerInvariant());
                                                }
                                            }
                                        }
                                    else
                                        hashes.Add(md5.ComputeHash(m).ByteArrayToHexViaLookup32().ToLowerInvariant());

                                    psf.Hash = hashes.ToArray();

                                    package.ScriptFiles.Add(psf);
                                }
                            }
                        }

                        // **************

                        lock (PackagesLock)
                        {
                            Packages.Add(package);
                        }

                        /*lock (multithreadPkgIDLock)
                        {
                            package.ID = multithreadPkgID;
                            Packages.Add(package);
                            multithreadPkgID++;
                        }*/
                        //package.ID = multithreadPkgID; //id;
                        //Packages.Add(package);
                        //Interlocked.Increment(ref multithreadPkgID);
                        //id++;
                    }


                    /*
                    if (entry.Name.ToLowerInvariant() == "info.xml")
                    {
                        Stream stream = entry.Open();
                        XDocument doc = XDocument.Load(stream);
                        CheckXMLDeclaration(doc, file.Name);

                        XElement root = doc.Element("Info");

                        Package package = new Package();
                        package.ID = id;
                        package.Filename = file.Name;
                        package.Dependencies = root.Element("Dependencies")?.Value;
                        package.HeaderPicture1 = root.Element("HeaderPicture1")?.Value;
                        package.HeaderPicture2 = root.Element("HeaderPicture2")?.Value;
                        package.Category = root.Element("Category")?.Value;
                        package.Category ??= "0";
                        package.OwnCategory = root.Element("OwnCategory")?.Value;
                        package.Category = package.OwnCategory != null ? "99999" : package.Category;
                        package.Plus18 = root.Element("Plus18")?.Value.ToLowerInvariant() == "true";
                        package.Internal_ModifiedFilesDir = directory;

                        package.OnlyOne = new List<string>();
                        foreach (XElement e in root.Elements("OnlyOne"))
                            package.OnlyOne.Add(e.Value);

                        string[] desc = root.Element("Description").Value.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

                        package.Name = desc[0];
                        desc[0] = "";
                        for (int a = 0; a < desc.Length; a++)
                        {
                            desc[a] = desc[a].Trim();
                        }
                        string fDesc = string.Join("\n", desc); // Regex.Replace(, @"[ ]+", " ");
                        var regex = new Regex(Regex.Escape("\n"));
                        package.Description = regex.Replace(fDesc, "", 1);

                        package.DefaultInclude = root.Element("DefaultInclude")?.Value.ToLowerInvariant() == "true";
                        if (IncludeFile.Count > 0 && IncludeFile.ContainsKey(file.Name))
                        {
                            package.Include = IncludeFile[file.Name];
                        }
                        else
                        {
                            package.Include = root.Element("DefaultInclude")?.Value.ToLowerInvariant() == "true";
                        }

                        IEnumerable<XElement> pairs = root.Element("Pairs")?.Elements();

                        if (pairs == null || pairs.Count() == 0)
                        {
                            Logging.Write("Loading alternative package files structure...");
                            package.Files = AlternativePackageFiles(archive.Entries, directory);
                            Logging.Write("Alternative package files structure loaded.");
                        }
                        else
                        {
                            Logging.Write("Loading package files...");

                            package.Files = new List<PackageFile>();

                            foreach (XElement pair in pairs)
                            {
                                PackageFile packageFile = new PackageFile();
                                packageFile.FromDatFile = pair.Element("FromDatFile")?.Value.Replace("/", "\\").ToLowerInvariant();
                                packageFile.FromDatFile ??= "";
                                packageFile.Source = pair.Element("Source").Value.Replace("/", "\\").ToLowerInvariant();
                                packageFile.Target = pair.Element("Target").Value.Replace("/", "\\").ToLowerInvariant();
                                packageFile.UseHD = pair.Element("UseHD")?.Value == "true";
                                packageFile.Internal_AlternativePackageFile = false;
                                packageFile.Internal_ModifiedFilesDir = directory;
                                packageFile.Overwrite = pair.Element("Overwrite")?.Value.ToLowerInvariant() == "true";

                                packageFile.TargetHash = Helpers.FileNameToHash(packageFile.Target);

                                package.Files.Add(packageFile);
                            }

                            Logging.Write("Package files loaded.");
                        }

                        // option in a package, now only for non-replace packages
                        IEnumerable<XElement> option = root.Element("Option")?.Elements();
                        if (option != null && option.Count() > 0)
                        {
                            package.OptionExist = true;
                            package.OptionName = root.Element("Option").Attribute("name").Value;
                            package.OptionNames = root.Element("Option").Elements().Select(e => e.Attribute("name").Value).ToArray();
                            package.OptionValues = root.Element("Option").Elements().Select(e => e.Attribute("value").Value).ToArray();
                            if (IncludeFileOption.Count() > 0 && IncludeFileOption.ContainsKey(file.Name))
                                package.OptionSelected = IncludeFileOption[file.Name];
                            else
                                package.OptionSelected = 0;
                        }

                        Packages.Add(package);
                        id++;
                    }
                    else if (entry.Name.ToLowerInvariant() == "info_replace.xml")
                    {
                        Logging.Write("Yay! This package is replace.");

                        Stream stream = entry.Open();
                        XDocument doc = XDocument.Load(stream);
                        CheckXMLDeclaration(doc, file.Name);

                        XElement root = doc.Element("InfoReplace");

                        Package package = new Package();
                        package.ID = id;
                        package.Filename = file.Name;
                        package.Dependencies = root.Element("Dependencies")?.Value;
                        package.HeaderPicture1 = root.Element("HeaderPicture1")?.Value;
                        package.HeaderPicture2 = root.Element("HeaderPicture2")?.Value;
                        package.Category = root.Element("Category")?.Value;
                        package.Category ??= "0";
                        package.OwnCategory = root.Element("OwnCategory")?.Value;
                        package.Category = package.OwnCategory != null ? "99999" : package.Category;
                        package.IsReplacePackage = true;
                        package.Templates = root.Element("Templates")?.Elements();
                        package.Plus18 = root.Element("Plus18")?.Value.ToLowerInvariant() == "true";
                        package.Internal_ModifiedFilesDir = directory;

                        package.OnlyOne = new List<string>();
                        foreach (XElement e in root.Elements("OnlyOne"))
                            package.OnlyOne.Add(e.Value);

                        package.Name = "--noname--";
                        package.Description = "";
                        XElement description = root.Element("Description");
                        if (description != null)
                        {
                            string[] desc = description.Value.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                            package.Name = desc[0];
                            desc[0] = "";

                            for (int a = 0; a < desc.Length; a++)
                            {
                                desc[a] = desc[a].Trim();
                            }
                            string fDesc = string.Join("\n", desc); // Regex.Replace(, @"[ ]+", " ");
                            var regex = new Regex(Regex.Escape("\n"));
                            package.Description = regex.Replace(fDesc, "", 1);
                        }

                        package.DefaultInclude = root.Element("DefaultInclude")?.Value.ToLowerInvariant() == "true";
                        if (IncludeFile.Count > 0 && IncludeFile.ContainsKey(file.Name))
                        {
                            package.Include = IncludeFile[file.Name];
                        }
                        else
                        {
                            package.Include = root.Element("DefaultInclude")?.Value.ToLowerInvariant() == "true";
                        }

                        package.RequiredFile = new List<string>();
                        package.Replace = new List<XElement>();
                        IEnumerable<XElement> replaces = root.Element("Replaces").Elements("Replace");
                        foreach (XElement replace in replaces)
                        {
                            XAttribute requiredFile = replace.Attribute("RequiredFile");
                            string[] requiredFiles = requiredFile.Value.Split(',');

                            foreach (string reqFile in requiredFiles)
                            {
                                string tmp = reqFile.Replace(" ", "");
                                tmp = tmp.Replace("/", "\\");
                                tmp = tmp.Replace("\t", "");
                                package.RequiredFile.Add(tmp.ToLowerInvariant());
                            }

                            package.Replace.Add(replace);
                        }

                        Packages.Add(package);
                        id++;
                    }
                    else if (entry.Name.ToLowerInvariant() == "info_binary.xml")
                    {
                        Logging.Write("Yay! This package is binary.");

                        Stream stream = entry.Open();
                        XDocument doc = XDocument.Load(stream);
                        CheckXMLDeclaration(doc, file.Name);

                        XElement root = doc.Element("InfoBinary");

                        Package package = new Package();
                        package.ID = id;
                        package.Filename = file.Name;
                        package.Dependencies = root.Element("Dependencies")?.Value;
                        package.HeaderPicture1 = root.Element("HeaderPicture1")?.Value;
                        package.HeaderPicture2 = root.Element("HeaderPicture2")?.Value;
                        package.Category = root.Element("Category")?.Value;
                        package.Category ??= "0";
                        package.OwnCategory = root.Element("OwnCategory")?.Value;
                        package.Category = package.OwnCategory != null ? "99999" : package.Category;
                        package.IsBinaryPackage = true;
                        package.Internal_ModifiedFilesDir = directory;

                        package.OnlyOne = new List<string>();
                        foreach (XElement e in root.Elements("OnlyOne"))
                            package.OnlyOne.Add(e.Value);

                        package.Name = "--noname--";
                        package.Description = "";
                        XElement description = root.Element("Description");
                        if (description != null)
                        {
                            string[] desc = description.Value.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                            package.Name = desc[0];
                            desc[0] = "";

                            for (int a = 0; a < desc.Length; a++)
                            {
                                desc[a] = desc[a].Trim();
                            }
                            string fDesc = string.Join("\n", desc); // Regex.Replace(, @"[ ]+", " ");
                            var regex = new Regex(Regex.Escape("\n"));
                            package.Description = regex.Replace(fDesc, "", 1);
                        }

                        package.DefaultInclude = root.Element("DefaultInclude")?.Value.ToLowerInvariant() == "true";
                        if (IncludeFile.Count > 0 && IncludeFile.ContainsKey(file.Name))
                        {
                            package.Include = IncludeFile[file.Name];
                        }
                        else
                        {
                            package.Include = root.Element("DefaultInclude")?.Value.ToLowerInvariant() == "true";
                        }

                        package.BinaryReplaceFind = root.Element("FindBytes").Value.StringToByteArray();
                        package.BinaryReplaceRepl = root.Element("ReplaceBytes").Value.StringToByteArray();

                        string runPath = FatPath.Replace("data_final\\pc\\patch.fat", "");
                        package.BinaryReplaceFile = runPath + root.Element("File").Value;

                        Packages.Add(package);
                        id++;
                    }*/
                }

                archive.Dispose();
            }
            catch (Exception ex)
            {
                multithreadPkgErrorPackages += (multithreadPkgErrorPackages == "" ? "" : ", ") + loadData.FileName;
                Logging.Write(loadData.FileName + " - Package has not been loaded." + devNote + ex.ToString());
            }
            Logging.Write(loadData.FileName + " - Package loaded.");
        }

        /// <summary>
        /// Checks if selected packages don't contain same files.
        /// </summary>
        public void VerifySelectedPackages()
        {
            Logging.Write("Verifying selected packages...");

            fatFilesToGet.Clear();
            WwiseMediaIDsBfr.Clear();

            EnablePack = true;

            List<string> filesToPack = new();
            List<string> onlyOneReplace = new();

            for (int a = 0; a < Packages.Count; a++)
            {
                Packages[a].State = Packages[a].Include ? 1 : 0;
                Packages[a].ReplaceMissingFile = false;

                if (Packages[a].Include)
                {
                    Packages[a].ComputeData(); //needs to be here due to usage in source and target

                    List<PackageFile> files = Packages[a].Files;
                    if (files != null)
                    {
                        for (int b = 0; b < files.Count; b++)
                        {
                            foreach (string todat in files[b].ToDatFile)
                            {
                                bool addFile = false;

                                //string toDats = files[b].SortToDatFilesStr();
                                if (Packages[a].OptionForFileExist && files[b].OptionVal != null) // double check
                                {
                                    if (files[b].OptionVal == Packages[a].GetSelectedOptionValue(files[b].OptionID, files[b].OptionValIndx))
                                        addFile = true;
                                }
                                else
                                    addFile = true;

                                if (addFile)
                                {
                                    if (files[b].Prepacked)
                                    {
                                        foreach (string prepFile in files[b].Internal_PrepackedFiles)
                                            filesToPack.Add(prepFile + "$" + todat);
                                        //filesToPack.AddRange(files[b].Internal_PrepackedFiles);
                                    }
                                    else
                                    {
                                        string target = Packages[a].ReplaceAllVariables(files[b].Target, false, true) + "$" + todat;

                                        if (files[b].Overwrite) // zatim to tu zustane, jeste to promyslim...
                                            filesToPack.Add(target + "$overwrite");
                                        else
                                            filesToPack.Add(target);
                                    }
                                }
                            }
                        }
                    }

                    if (Packages[a].OnlyOne != null)
                        foreach (var onlyOne in Packages[a].OnlyOne)
                        {
                            if (onlyOne.ActiveOption != null && onlyOne.ActiveOption != "")
                            {
                                string[] valP = onlyOne.ActiveOption.Split('|');

                                if (!Packages[a].OptionConditions(valP[0], valP[1], valP.Length > 2 ? int.Parse(valP[2]) : 0))
                                    continue;
                            }

                            onlyOneReplace.Add(Packages[a].Internal_LoadData.FileName + "$" + Packages[a].ReplaceAllVariables(onlyOne.Value));
                        }
                }
            }

            List<string> dupls = filesToPack.DuplicatesToList();
            /*IEnumerable<Package> duplPackages = packages.Where(p => p.Include && p.Files != null && p.Files.Count(f => dupls.Contains(f.Target)) > 0);
            foreach (Package p in duplPackages)
            {
                p.State = 2;
                enablePack = false;
            }*/

            // zapsat do logu duplikaty
            string duplsLog = "";
            if (dupls.Count > 0)
            {
                string aaa = string.Join(Environment.NewLine, dupls.ToArray());
                duplsLog = "There are some conflicts between files in selected packages:" + Environment.NewLine + aaa + Environment.NewLine + "In packages:" + Environment.NewLine;
            }

            // fixed - prvni je nutne oznacit vsechny replace, ktere sdili a3 archiv spolecne s info.xml
            for (int a = 0; a < Packages.Count; a++)
            {
                if (Packages[a].Internal_ChildrenPackages != null)
                    foreach (Package p in Packages[a].Internal_ChildrenPackages)
                    {
                        p.Include = Packages[a].Include;
                        p.State = Packages[a].Include ? 1 : 0;
                    }

                /*if (!Packages[a].IsReplacePackage && !Packages[a].IsBinaryPackage && !Packages[a].IsScriptPackage)
                {
                    IEnumerable<Package> includedReplaces = Packages.Where(p => p.Internal_LoadData.FileName == Packages[a].Internal_LoadData.FileName && (p.IsReplacePackage || p.IsBinaryPackage));

                    foreach (Package p in includedReplaces)
                    {
                        p.Include = Packages[a].Include;
                        p.State = Packages[a].Include ? 1 : 0;
                    }
                }*/
            }

            void ReqFileExists(Package pkg, List<PkgReplace> replaces)
            {
                foreach (PkgReplace rpc in replaces)
                {
                    if (!rpc.CanBeUsed(pkg))
                        continue;

                    foreach (string requireFile in rpc.RequiredFile)
                    {
                        string f = pkg.ReplaceAllVariables(requireFile, false, true);
                        bool foundReqFile = false;

                        foreach (string fileToPack in filesToPack)
                        {
                            //if (!requireFile.Contains("$"))
                            //{
                            if (fileToPack.Contains(f))
                            {
                                foundReqFile = true;
                                break;
                            }
                            //}
                            /*else
                            {
                                string[] reqFileDats = requireFile.Split('$');
                                string[] fileToPackDats = fileToPack.Split('$');
                                if (reqFileDats[0] == fileToPackDats[0] && reqFileDats.Length == fileToPackDats.Length)
                                {

                                }
                            }*/
                        }
                        //if (filesToPack.Contains(requireFile)) // foreach items - string contains
                        //    foundReqFile = true;

                        if (!foundReqFile)
                        {
                            ulong h = Helpers.FileNameToHash(f, CurrentGame);
                            foreach (HashSet<ulong> ff in fatFilesPerFile.Values)
                                if (ff.Contains(h))
                                {
                                    foundReqFile = true;
                                    if (!fatFilesToGet.Contains(f))
                                        fatFilesToGet.Add(f);
                                }
                        }

                        if (rpc.CanBeOmitted && !fatFilesToGet.Contains(f))
                        {
                            foundReqFile = true;
                        }

                        if (!foundReqFile)
                        {
                            pkg.State = 2;
                            EnablePack = false;
                            pkg.ReplaceMissingFile = true;
                            break;
                        }
                    }
                }
            }

            string gp = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "");

            for (int a = 0; a < Packages.Count; a++)
            {
                // projit vybrane balicky se stejnymi soubory
                if (Packages[a].Include && !Packages[a].IsReplacePackage && !Packages[a].IsBinaryPackage && !Packages[a].IsScriptPackage)
                {
                    IEnumerable<PackageFile> prepackedFiles = null;

                    if (Packages[a].OptionForFileExist)
                    {
                        foreach (PackageFile f in Packages[a].Files)
                        {
                            foreach (string todat in f.ToDatFile)
                            {
                                if (dupls.Contains(Packages[a].ReplaceAllVariables(f.Target, false, true) + "$" + todat) && f.OptionVal == Packages[a].GetSelectedOptionValue(f.OptionID, f.OptionValIndx))
                                {
                                    Packages[a].State = 2;
                                    EnablePack = false;

                                    duplsLog += Packages[a].Internal_LoadData.FileName + Environment.NewLine;
                                }
                            }
                        }

                        /*if (Packages[a].Files.Any(f => dupls.Contains(Packages[a].FileOptionVarReplace(f.Target) + f.SortToDatFilesStr()) && f.OptionVal == Packages[a].GetSelectedOptionValue(f.OptionID)))
                        {
                            Packages[a].State = 2;
                            EnablePack = false;

                            duplsLog += Packages[a].Filename + Environment.NewLine;
                        }*/

                        prepackedFiles = Packages[a].Files.Where(f => f.Prepacked && f.OptionVal == Packages[a].GetSelectedOptionValue(f.OptionID, f.OptionValIndx));
                    }
                    else
                    {
                        foreach (PackageFile f in Packages[a].Files)
                        {
                            foreach (string todat in f.ToDatFile)
                            {
                                if (dupls.Contains(Packages[a].ReplaceAllVariables(f.Target, false, true) + "$" + todat))
                                {
                                    Packages[a].State = 2;
                                    EnablePack = false;

                                    duplsLog += Packages[a].Internal_LoadData.FileName + Environment.NewLine;
                                }
                            }
                        }

                        /*if (Packages[a].Files.Any(f => dupls.Contains(Packages[a].FileOptionVarReplace(f.Target) + f.SortToDatFilesStr())))
                        {
                            Packages[a].State = 2;
                            EnablePack = false;

                            duplsLog += Packages[a].Filename + Environment.NewLine;
                            //IEnumerable<string> sameFiles = Packages[a].Files.Where(f => dupls.Contains(f.Target)).Select(a => a.Target);
                            //var delimitedString = sameFiles.Aggregate((x, y) => x + ", " + y);
                            //Logging.Write("There are some conflicts between files in selected packages: " + delimitedString);
                        }*/

                        prepackedFiles = Packages[a].Files.Where(f => f.Prepacked);
                    }

                    if (prepackedFiles.Any())
                    {
                        foreach (PackageFile pf in prepackedFiles)
                        {
                            foreach (string todat in pf.ToDatFile)
                            {
                                if (pf.Internal_PrepackedFiles.Any(f => dupls.Contains(f + "$" + todat)))
                                {
                                    Packages[a].State = 2;
                                    EnablePack = false;

                                    duplsLog += Packages[a].Internal_LoadData.FileName + Environment.NewLine;
                                }
                            }
                        }
                    }
                }

                // slozeny balicek, tj. replace je v normalnim balicku
                if (Packages[a].Include && Packages[a].Internal_ChildrenPackages != null)
                {
                    foreach (Package p in Packages[a].Internal_ChildrenPackages)
                    {
                        if (p.IsReplacePackage)
                            ReqFileExists(Packages[a], p.Replaces);
                    }
                }
                /*if (Packages[a].Include && !Packages[a].IsReplacePackage && !Packages[a].IsBinaryPackage && !Packages[a].IsScriptPackage)
                {
                    IEnumerable<Package> pkgs = Packages.Where(p => p.Internal_LoadData.FileName == Packages[a].Internal_LoadData.FileName && (p.IsReplacePackage /*|| p.IsBinaryPackage*));

                    foreach (Package pkg in pkgs)
                    {
                        ReqFileExists(Packages[a], pkg.RequiredFile, pkg.RequiredFileOmit);
                    }
                }*/

                // replace balicek, musi byt povolen zakladni balicek s vyzadovanym souborem
                if (Packages[a].Include && Packages[a].IsReplacePackage && Packages[a].Name != noName)
                {
                    ReqFileExists(Packages[a], Packages[a].Replaces);
                }

                // overeni, ze dependency balicky jsou povolene
                if (Packages[a].Include && Packages[a].Dependencies != null)
                {
                    bool hasAllDeps = true;

                    foreach (PackageDependency pkgDep in Packages[a].Dependencies)
                    {
                        if (!pkgDep.IsAllowedByOption(Packages[a]))
                            continue;

                        bool hasDep = false;

                        if (pkgDep.Action == PackageDependency.DepAction.OR)
                            hasDep = false;

                        if (pkgDep.Action == PackageDependency.DepAction.AND)
                            hasDep = true;

                        if (pkgDep.Action == PackageDependency.DepAction.Nothing || pkgDep.Action == PackageDependency.DepAction.Optional)
                            hasDep = true;

                        if (pkgDep.Packages != null)
                        {
                            foreach (string depPkgFile in pkgDep.Packages)
                            {
                                bool depPkgIncluded = Packages.Where(p => p.Include && p.Internal_LoadData.FileName == depPkgFile).Any();

                                if (pkgDep.Action == PackageDependency.DepAction.OR)
                                    hasDep |= depPkgIncluded;

                                if (pkgDep.Action == PackageDependency.DepAction.AND)
                                    hasDep &= depPkgIncluded;
                            }
                        }

                        hasAllDeps &= hasDep;
                    }

                    if (!hasAllDeps)
                    {
                        Packages[a].State = 2;
                        EnablePack = false;
                        Packages[a].ReplaceMissingFile = true;
                    }
                }

                // zvlastni nastaveni ktere balicky nesmi byt povoleny spolu
                if (Packages[a].Include && Packages[a].OnlyOne != null)
                {
                    foreach (var onlyOne in onlyOneReplace)
                    {
                        string[] aa = onlyOne.Split('$');

                        if (Packages[a].OnlyOne.Any(x => Packages[a].ReplaceAllVariables(x.Value) == aa[1]) && aa[0] != Packages[a].Internal_LoadData.FileName)
                        {
                            Packages[a].State = 2;
                            EnablePack = false;
                        }
                    }
                }

                // zvlastni nastaveni ktere balicky nesmi byt povoleny spolu
                if (Packages[a].Include && Packages[a].CannotBeEnabledWith != null)
                {
                    var existsPkgs = Packages.Where(b => b.Include && Packages[a].CannotBeEnabledWith.Contains(b.Internal_LoadData.FileName));
                    foreach (var existsPkg in existsPkgs)
                    {
                        existsPkg.State = 2;
                        Packages[a].State = 2;
                        EnablePack = false;
                    }
                }

                if (Packages[a].Include && Packages[a].IsBinaryPackage)
                {
                    foreach (BinaryReplace br in Packages[a].BinaryReplaces)
                        foreach (KeyValuePair<string, bool> file in br.Files)
                            if (file.Value)
                                if (!File.Exists(gp + file.Key))
                                {
                                    Packages[a].State = 2;
                                    EnablePack = false;
                                }

                    foreach (RsrcReplace br in Packages[a].RsrcReplaces)
                        foreach (KeyValuePair<string, bool> file in br.Files)
                            if (file.Value)
                                if (!File.Exists(gp + file.Key))
                                {
                                    Packages[a].State = 2;
                                    EnablePack = false;
                                }
                }

                /*
                if (onlyOneReplace.Count(oo => packages[a].OnlyOne.Contains(oo)) > 1)
                {
                    packages[a].State = 2;
                    enablePack = false;
                }*/
            }

            if (duplsLog != "")
                Logging.Write(duplsLog);

            // osetreni pokud balicek obsahuje v rootu info_replace a potom jeste dalsi info_replace v podslozce -> nesmi byt, zpusobuje problemy pri verifikaci balicku
            IEnumerable<Package> onlyReplaceInfos = Packages.Where(e => e.Name != noName && e.IsReplacePackage);
            foreach (Package o in onlyReplaceInfos)
            {
                int replaceRootHasAnother = Packages.Where(e => e.Internal_LoadData.FileName == o.Internal_LoadData.FileName && e.Name == noName && e.IsReplacePackage).Count();
                if (replaceRootHasAnother > 0)
                {
                    o.State = 2;
                    EnablePack = false;
                    Logging.Write("Package " + o.Internal_LoadData.FileName + " has info_replace.xml in root and then another info_replace.xml in subfolder. Please remove or join them.");
                }
            }

            IEnumerable<Package> bris = Packages.Where(e => e.Name != noName && e.IsBinaryPackage);
            foreach (Package o in bris)
            {
                int replaceRootHasAnother = Packages.Where(e => e.Internal_LoadData.FileName == o.Internal_LoadData.FileName && e.Name == noName && e.IsBinaryPackage).Count();
                if (replaceRootHasAnother > 0)
                {
                    o.State = 2;
                    EnablePack = false;
                    Logging.Write("Package " + o.Internal_LoadData.FileName + " has info_binary.xml in root and then another info_binary.xml in subfolder. Please remove or join them.");
                }
            }

            Logging.Write("Verifying selected packages completed.");

            /*
            foreach (string dupl in dupls)
            {
                for (int a = 0; a < packages.Count; a++)
                {
                    if (packages[a].Include && !packages[a].IsReplacePackage)
                    {
                        List<PackageFile> files = packages[a].Files;
                        if (files != null)
                            for (int b = 0; b < files.Count; b++)
                            {
                                if (files[b].Target == dupl)
                                {
                                    packages[a].State = 2;
                                    enablePack = false;
                                }
                            }
                    }
                }
            }
            
            foreach (Package pkg in packages)
            {
                if (!pkg.IsReplacePackage)
                {
                    IEnumerable<Package> includedReplaces = packages.Where(p => p.Filename == pkg.Filename && p.IsReplacePackage);

                    foreach (Package p in includedReplaces)
                    {
                        p.Include = pkg.Include;
                        p.State = pkg.Include ? 1 : 0;

                        if (pkg.Include)
                            foreach (string requireFile in p.RequiredFile)
                            {
                                if (!filesToPack.Contains(requireFile))
                                {
                                    pkg.State = 2;
                                    enablePack = false;
                                }
                            }
                    }
                }
            }

            for (int a = 0; a < packages.Count; a++)
            {
                if (packages[a].Include && packages[a].IsReplacePackage)
                {
                    foreach (string requireFile in packages[a].RequiredFile)
                    {
                        if (!filesToPack.Contains(requireFile))
                        {
                            packages[a].State = 2;
                            enablePack = false;
                        }
                    }
                }

                if (packages[a].Include && packages[a].OnlyOne != null && packages[a].OnlyOne != "")
                    if (onlyOneReplace.Count(oo => oo == packages[a].OnlyOne) > 1)
                    {
                        packages[a].State = 2;
                        enablePack = false;
                    }
            }
            */
        }

        /// <summary>
        /// Calculate MD5 hash of actual patch files.
        /// </summary>
        /// <returns>Returns string array with HEX hashes. First is FAT, second DAT.</returns>
        private string[] GetPatchHashes(string datFilePath, string fatFilePath = "", int fatSkip = 0, long datSeek = -1)
        {
            Logging.Write("Creating hashes of " + Path.GetFileName(datFilePath) + " pair...");

            try
            {
                MD5 md5 = MD5.Create();

                byte[] fat = File.ReadAllBytes(fatFilePath);

                if (fatSkip > 0)
                    fat = fat.Skip(fatSkip).ToArray();

                byte[] fatHashBytes = md5.ComputeHash(fat);
                string fatHash = fatHashBytes.ByteArrayToHexViaLookup32();


                long datLength = new FileInfo(datFilePath).Length;
                if (datSeek > 0)
                    datLength = datSeek;

                long seekLastBytes = datHashLastBytes;
                if (datLength - datHashLastBytes < 0)
                    seekLastBytes = datSeek >= 0 ? datSeek : datLength;

                if (CurrentGame == GameType.FarCry6 && datFilePath.EndsWith(FCMainModifyFile + ".dat"))
                {
                    //seekLastBytes = 0;
                    if (datLength == 0 || datSeek == 0) seekLastBytes = 0;
                }

                byte[] dat = new byte[seekLastBytes];
                using (BinaryReader reader = new BinaryReader(new FileStream(datFilePath, FileMode.Open)))
                {
                    reader.BaseStream.Seek(datLength - seekLastBytes, SeekOrigin.Begin);
                    reader.Read(dat, 0, (int)seekLastBytes);

                    reader.Close();
                }
                byte[] datHashBytes = md5.ComputeHash(dat);
                string datHash = datHashBytes.ByteArrayToHexViaLookup32();

                Logging.Write("Creating hashes of " + Path.GetFileName(datFilePath) + " pair completed.");
                return new string[] { fatHash, datHash };
            }
            catch (Exception ex)
            {
                Logging.Write("Error when creating hashes." + devNote + ex.ToString());

                return new string[] { "error" };
            }
            /*
            Logging.Write("Bump");
            return new string[] { "", "" };*/
        }

        /// <summary>
        /// Read all entries from FAT file.
        /// </summary>
        /// <param name="fatFile">Path to FAT file.</param>
        /// <param name="isRtroBak">Need to be specified, because it has some data in header.</param>
        /// <param name="datLength">Length of DAT file. This value will be filled. Need to use "out".</param>
        /// <returns>SortedDictionary with entries.</returns>
        private SortedDictionary<ulong, FatEntry> GetFatEntries(string fatFile, bool isRtroBak, out long datLength)
        {
            FileStream TFATStream = new FileStream(fatFile, FileMode.Open, FileAccess.Read);
            return GetFatEntriesStream(TFATStream, isRtroBak, out datLength);
        }
        private SortedDictionary<ulong, FatEntry> GetFatEntriesStream(FileStream TFATStream, bool isRtroBak, out long datLength)
        {
            datLength = 0;

            SortedDictionary<ulong, FatEntry> Entries = new SortedDictionary<ulong, FatEntry>();

            if (isRtroBak)
            {
                int bakMagic = TFATStream.ReadValueS32();
                datLength = TFATStream.ReadValueS64();
                long fatLength = TFATStream.ReadValueS64();

                if (bakMagic != fatBakHeader)
                {
                    Logging.Write("Wrong version of patch.fat.rtroBak.");
                    TFATStream.Dispose();
                    TFATStream.Close();
                    return null;
                }
            }

            int dwMagic = TFATStream.ReadValueS32();
            int dwVersion = TFATStream.ReadValueS32();
            int dwUnknown = TFATStream.ReadValueS32();

            int dwSubfatTotalEntryCount = 0;
            int dwSubfatCount = 0;
            if (dwVersion >= 9)
            {
                dwSubfatTotalEntryCount = TFATStream.ReadValueS32();
                dwSubfatCount = TFATStream.ReadValueS32();
            }

            int dwTotalFiles = TFATStream.ReadValueS32();

            if (dwMagic != 0x46415432)
            {
                Logging.Write("Invalid FAT Index file!");
                TFATStream.Dispose();
                TFATStream.Close();
                return null;
            }

            // versions
            // 11 - FC6
            // 10 - FC5, FCND
            // 9 - FC3, FC3BD, FC4
            // 5 - FC2
            if (
                ((CurrentGame == GameType.FarCry6) && dwVersion != 11) ||
                ((CurrentGame == GameType.FarCry5 || CurrentGame == GameType.FarCryNewDawn) && dwVersion != 10) ||
                ((CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal) && dwVersion != 9) ||
                ((CurrentGame == GameType.FarCry2) && dwVersion != 5)
            )
            {
                Logging.Write("Invalid version of FAT Index file!");
                TFATStream.Dispose();
                TFATStream.Close();
                return null;
            }

            for (int i = 0; i < dwTotalFiles; i++)
            {
                FatEntry entry = GetFatEntriesDeserialize(TFATStream, dwVersion);
                Entries[entry.NameHash] = entry;
            }

            uint unknown1Count = TFATStream.ReadValueU32();
            if (unknown1Count > 0)
                throw new NotSupportedException();
            /*for (uint i = 0; i < unknown1Count; i++)
            {
                TFATReader.ReadBytes(16);
            }*/

            if (dwVersion >= 7)
            {
                uint unknown2Count = TFATStream.ReadValueU32();
                for (uint i = 0; i < unknown2Count; i++)
                {
                    TFATStream.ReadBytes(16);
                }
            }

            // we support sub fats
            for (int i = 0; i < dwSubfatCount; i++)
            {
                uint subfatEntryCount = TFATStream.ReadValueU32();
                for (uint j = 0; j < subfatEntryCount; j++)
                {
                    FatEntry entry = GetFatEntriesDeserialize(TFATStream, dwVersion);
                    Entries[entry.NameHash] = entry;
                }
            }

            TFATStream.Dispose();
            TFATStream.Close();

            return Entries;
        }
        private ConcurrentDictionary<ulong, FatEntry> GetFatEntriesC(string fatFile, bool isRtroBak, out long datLength)
        {
            return new ConcurrentDictionary<ulong, FatEntry>(GetFatEntries(fatFile, isRtroBak, out datLength));
        }
        private static FatEntry GetFatEntriesDeserialize(FileStream TFATStream, int dwVersion)
        {
            ulong dwHash = 0;

            if (dwVersion == 11 || dwVersion == 10 || dwVersion == 9)
            {
                dwHash = TFATStream.ReadValueU64();
                dwHash = (dwHash << 32) + (dwHash >> 32);
            }
            if (dwVersion == 5)
            {
                dwHash = TFATStream.ReadValueU32();
            }

            uint dwUncompressedSize = TFATStream.ReadValueU32();
            uint dwUnresolvedOffset = TFATStream.ReadValueU32();
            uint dwCompressedSize = TFATStream.ReadValueU32();

            uint dwFlag = 0;
            ulong dwOffset = 0;

            if (dwVersion == 11)
            {
                dwFlag = dwUncompressedSize & 3;
                dwOffset = ((ulong)dwCompressedSize >> 29 | (ulong)dwUnresolvedOffset << 3) << 4; // thx to ミルクティー (miru)
                dwCompressedSize = (dwCompressedSize & 0x1FFFFFFF);
                dwUncompressedSize = (dwUncompressedSize >> 2);
            }
            if (dwVersion == 10)
            {
                dwFlag = dwUncompressedSize & 3;
                dwOffset = dwCompressedSize >> 29 | 8ul * dwUnresolvedOffset;
                dwCompressedSize = (dwCompressedSize & 0x1FFFFFFF);
                dwUncompressedSize = (dwUncompressedSize >> 2);
            }
            if (dwVersion == 9)
            {
                dwFlag = (dwUncompressedSize & 0x00000003u) >> 0;
                dwOffset = (ulong)dwUnresolvedOffset << 2;
                dwOffset |= (dwCompressedSize & 0xC0000000u) >> 30;
                dwCompressedSize = (uint)((dwCompressedSize & 0x3FFFFFFFul) >> 0);
                dwUncompressedSize = (dwUncompressedSize & 0xFFFFFFFCu) >> 2;
            }
            if (dwVersion == 5)
            {
                dwFlag = (dwUncompressedSize & 0x00000003u) >> 0;
                dwOffset = (ulong)dwCompressedSize << 2;
                dwOffset |= (dwUnresolvedOffset & 0xC0000000u) >> 30;
                dwCompressedSize = (uint)((dwUnresolvedOffset & 0x3FFFFFFFul) >> 0);
                dwUncompressedSize = (dwUncompressedSize & 0xFFFFFFFCu) >> 2;
            }

            var entry = new FatEntry();
            entry.NameHash = dwHash;
            entry.UncompressedSize = dwUncompressedSize;
            entry.Offset = (long)dwOffset;
            entry.CompressedSize = dwCompressedSize;
            entry.CompressionScheme = (CompressionScheme)dwFlag;

            return entry;
        }

        /// <summary>
        /// Get file from dat or stream or package archive.
        /// </summary>
        /// <param name="fileToPack">Instance of PackageFile which will be processed.</param>
        /// <param name="Entries">FAT entries</param>
        /// <param name="stream">If need to be extracted from stream.</param>
        /// <returns></returns>
        private byte[] GetFile(PackageFile fileToPack, ConcurrentDictionary<ulong, FatEntry> Entries, FileStream stream = null)
        {
            byte[] bytes = Array.Empty<byte>();

            if (fileToPack.FromDatFile != null && fileToPack.FromDatFile != "")
            {
                if (fileToPack.FromDatFile.ToLowerInvariant() == FCMainModifyFile + ".fat")
                {
                    if (Entries.TryGetValue(Helpers.FileNameToHash(fileToPack.Source, CurrentGame), out FatEntry fileEntry))
                    {
                        if (stream == null)
                            bytes = GetFileFromDatByEntry(FatPath, fileToPack.Source, fileEntry);
                        else
                            bytes = GetFileFromStream(stream, fileToPack.Target, fileEntry);
                    }
                }
                else
                    bytes = GetFileFromDat(FatPath.Replace((fileToPack.FromDatFile.StartsWith(DS) ? DS : "") + FCMainModifyFile + ".fat", "") + fileToPack.FromDatFile, fileToPack.Source);
            }
            else
            {
                PackageArchive archive = PackageArchive.LoadArchive(fileToPack.Internal_ParentPackage.Internal_LoadData);

                string srcTmp = fileToPack.Source.ToLowerInvariant().Replace("\\", "/");

                PackageArchiveEntry zipEntry = archive.Entries.Where(e =>
                    (!fileToPack.Internal_AlternativePackageFile && e.Name.ToLowerInvariant() == fileToPack.Source.ToLowerInvariant()) ||
                    (!fileToPack.Internal_AlternativePackageFile && e.FullName.ToLowerInvariant() == srcTmp) ||
                    (fileToPack.Internal_AlternativePackageFile && e.FullName.ToLowerInvariant() == fileToPack.Source.ToLowerInvariant())).FirstOrDefault();

                if (zipEntry != null)
                {
                    using Stream zipInput = zipEntry.Open();
                    var ms = new MemoryStream();
                    zipInput.CopyTo(ms);
                    bytes = ms.ToArray();
                }

                /*foreach (ZipArchiveEntry zipEntry in archive.Entries)
                {
                    if (
                        (!fileToPack.Internal_AlternativePackageFile && zipEntry.Name.ToLowerInvariant() == fileToPack.Source.ToLowerInvariant()) ||
                        (fileToPack.Internal_AlternativePackageFile && zipEntry.FullName.ToLowerInvariant() == fileToPack.Source.ToLowerInvariant())
                        )
                    {
                        Stream zipInput = zipEntry.Open();
                        var ms = new MemoryStream();
                        zipInput.CopyTo(ms);
                        bytes = ms.ToArray();
                    }
                }*/

                archive.Dispose();
            }

            return bytes;
        }

        /// <summary>
        /// Extracts a file from DAT file.
        /// </summary>
        /// <param name="fatFile">Path to FAT file.</param>
        /// <param name="fileName">Name of file which need to be extracted.</param>
        /// <returns>Byte array of needed file.</returns>
        public byte[] GetFileFromDat(string fatFile, string fileName)
        {
            Logging.Write("Getting file " + fileName + " from " + fatFile + "...");

            SortedDictionary<ulong, FatEntry> Entries = GetFatEntries(fatFile, fatFile.EndsWith(fatBakExt), out _);

            if (Entries == null)
                return Array.Empty<byte>();

            ulong hash = Helpers.FileNameToHash(fileName, CurrentGame);

            byte[] result = Array.Empty<byte>();
            if (Entries.TryGetValue(hash, out FatEntry value))
            {
                result = GetFileFromDatByEntry(fatFile, fileName, value, false);
            }

            return result;
        }

        /// <summary>
        /// Extracts a file from DAT file by FAT entry.
        /// </summary>
        /// <param name="fatFile">Path to FAT file.</param>
        /// <param name="fileName">Name of file which need to be extracted.</param>
        /// <param name="fileEntry">The FAT entry with file info.</param>
        /// <returns></returns>
        private byte[] GetFileFromDatByEntry(string fatFile, string fileName, FatEntry fileEntry, bool _internal = true)
        {
            if (_internal)
                Logging.Write("Getting file " + fileName + " by entry from " + fatFile + "...");

            using FileStream fileStream = File.Open(fatFile.Replace(fatBakExt, "").Replace(".fat", ".dat"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            fileStream.Seek(fileEntry.Offset, SeekOrigin.Begin);
            byte[] result = new byte[(CurrentGame == GameType.FarCry2 || CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal) && fileEntry.CompressionScheme == CompressionScheme.None ? fileEntry.CompressedSize : fileEntry.UncompressedSize];

            switch (fileEntry.CompressionScheme)
            {
                case CompressionScheme.None:
                    new BinaryReader(fileStream).Read(result, 0, (int)((CurrentGame == GameType.FarCry2 || CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal) ? fileEntry.CompressedSize : fileEntry.UncompressedSize));

                    //Logging.Write("Getting file completed.");

                    fileStream.Dispose();
                    fileStream.Close();

                    return result;

                case CompressionScheme.LZO1x:
                    BinaryReader binaryReader2 = new BinaryReader(fileStream);
                    byte[] array2 = new byte[fileEntry.CompressedSize];
                    binaryReader2.Read(array2, 0, (int)fileEntry.CompressedSize);

                    int actualUncompressedLength = (int)fileEntry.UncompressedSize;

                    var lzores = LZO.Decompress(array2, 0, array2.Length, result, 0, ref actualUncompressedLength);

                    if (lzores != LZO.ErrorCode.Success)
                        throw new FormatException(string.Format("LZO decompression failure ({0})", result));

                    if (actualUncompressedLength != fileEntry.UncompressedSize)
                        throw new FormatException("LZO decompression failure (uncompressed size mismatch)");

                    //Logging.Write("Getting file completed.");

                    fileStream.Dispose();
                    fileStream.Close();

                    return result;

                case CompressionScheme.LZ4:
                    BinaryReader binaryReader = new BinaryReader(fileStream);
                    byte[] array = new byte[fileEntry.CompressedSize];
                    binaryReader.Read(array, 0, (int)fileEntry.CompressedSize);

                    if (CurrentGame == GameType.FarCryPrimal)
                    {
                        LZ4Decompressor64.Decompress(array, result);
                    }
                    else
                    {
                        LZ4Codec.Decode(array, result);

                        //Logging.Write("Getting file completed.");
                    }

                    fileStream.Dispose();
                    fileStream.Close();

                    return result;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Get file from dat file. This function need opened stream of dat file.
        /// </summary>
        /// <param name="outputDat">Opened stream.</param>
        /// <param name="fileName">File name (only for display).</param>
        /// <param name="fileEntry">FatEntry with file infos.</param>
        /// <returns>Extracted file.</returns>
        private byte[] GetFileFromStream(FileStream outputDat, string fileName, FatEntry fileEntry)
        {
            Logging.Write("Getting file " + fileName + " through DAT FAT stream from " + outputDat.Name + "...");

            long currentPos = outputDat.Position;

            outputDat.Seek(fileEntry.Offset, SeekOrigin.Begin);
            byte[] result = new byte[(CurrentGame == GameType.FarCry2 || CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal) && fileEntry.CompressionScheme == CompressionScheme.None ? fileEntry.CompressedSize : fileEntry.UncompressedSize];

            switch (fileEntry.CompressionScheme)
            {
                case CompressionScheme.None:
                    outputDat.Read(result, 0, (int)((CurrentGame == GameType.FarCry2 || CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal) ? fileEntry.CompressedSize : fileEntry.UncompressedSize));
                    outputDat.Seek(currentPos, SeekOrigin.Begin);

                    //Logging.Write("Getting file completed.");

                    return result;

                case CompressionScheme.LZO1x:
                    byte[] array2 = new byte[fileEntry.CompressedSize];
                    outputDat.Read(array2, 0, (int)fileEntry.CompressedSize);
                    outputDat.Seek(currentPos, SeekOrigin.Begin);

                    int actualUncompressedLength = (int)fileEntry.UncompressedSize;

                    var lzores = LZO.Decompress(array2, 0, array2.Length, result, 0, ref actualUncompressedLength);

                    if (lzores != LZO.ErrorCode.Success)
                        throw new FormatException(string.Format("LZO decompression failure ({0})", result));

                    if (actualUncompressedLength != fileEntry.UncompressedSize)
                        throw new FormatException("LZO decompression failure (uncompressed size mismatch)");

                    //Logging.Write("Getting file completed.");

                    return result;

                case CompressionScheme.LZ4:
                    byte[] array = new byte[fileEntry.CompressedSize];
                    outputDat.Read(array, 0, (int)fileEntry.CompressedSize);
                    outputDat.Seek(currentPos, SeekOrigin.Begin);

                    if (CurrentGame == GameType.FarCryPrimal)
                    {
                        LZ4Decompressor64.Decompress(array, result);
                    }
                    else
                    {
                        LZ4Codec.Decode(array, result);

                        //Logging.Write("Getting file completed.");
                    }

                    return result;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Create rtroBak file of FAT file.
        /// </summary>
        /// <param name="datFilePath">DAT file of FAT file.</param>
        /// <param name="fatFilePath">FAT file which will be used for rtroBak.</param>
        /// <param name="fatBakFilePath">Name of created rtroBak file.</param>
        private void CreateRtroBak(string datFilePath, string fatFilePath, string fatBakFilePath)
        {
            long datLen = new System.IO.FileInfo(datFilePath).Length;
            byte[] fatOrig = File.ReadAllBytes(fatFilePath);

            FileStream bin = new FileStream(fatBakFilePath, FileMode.CreateNew);

            bin.Write(BitConverter.GetBytes(fatBakHeader), 0, 4);
            bin.Seek(0, SeekOrigin.Current);

            bin.Write(BitConverter.GetBytes(datLen), 0, sizeof(long));
            bin.Seek(0, SeekOrigin.Current);

            bin.Write(BitConverter.GetBytes((long)fatOrig.Length), 0, sizeof(long));
            bin.Seek(0, SeekOrigin.Current);

            bin.Write(fatOrig, 0, fatOrig.Length);
            bin.Seek(0, SeekOrigin.Current);

            bin.Close();
        }

        /// <summary>
        /// Create and write new FAT file.
        /// </summary>
        /// <param name="fatFilePath">File name of new FAT file.</param>
        /// <param name="Entries">SortedDictionary with FAT entries.</param>
        private void CreateNewFat(string fatFilePath, FileStream fatStream, ConcurrentDictionary<ulong, FatEntry> Entries)
        {
            if (fatFilePath != null && File.Exists(fatFilePath))
                File.Delete(fatFilePath);

            SortedDictionary<ulong, FatEntry> EntriesSorted = new(Entries);

            int fatVer = 0;

            if (CurrentGame == GameType.FarCry6)
                fatVer = 11;

            if (CurrentGame == GameType.FarCry5 || CurrentGame == GameType.FarCryNewDawn)
                fatVer = 10;

            if (CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCryPrimal)
                fatVer = 9;

            if (CurrentGame == GameType.FarCry2)
                fatVer = 5;

            FileStream output;
            if (fatFilePath == null)
                output = fatStream;
            else
                output = File.Create(fatFilePath);

            output.WriteValueU32(0x46415432, 0);
            output.WriteValueS32(fatVer, 0);

            output.WriteByte(1);

            if (CurrentGame == GameType.FarCry6 || CurrentGame == GameType.FarCry5 || CurrentGame == GameType.FarCryNewDawn)
                output.WriteByte(0);

            if (CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCryPrimal || CurrentGame == GameType.FarCry2)
                output.WriteByte(3);

            output.WriteValueU16(0);

            if (fatVer >= 9)
            {
                output.WriteValueS32(0, 0); // dwSubfatTotalEntryCount
                output.WriteValueS32(0, 0); // dwSubfatCount
            }

            output.WriteValueS32(EntriesSorted.Count, 0);

            foreach (ulong entryE in EntriesSorted.Keys)
            {
                var fatEntry = EntriesSorted[entryE];

                if (fatVer == 11)
                {
                    uint dwHash = (uint)((fatEntry.NameHash & 0xFFFFFFFF00000000ul) >> 32);
                    uint dwHash2 = (uint)((fatEntry.NameHash & 0x00000000FFFFFFFFul) >> 0);

                    uint dwUncompressedSize = 0u;
                    dwUncompressedSize = (uint)((int)dwUncompressedSize | ((int)(fatEntry.UncompressedSize << 2) & -4));
                    dwUncompressedSize = (uint)((int)dwUncompressedSize | (int)((int)fatEntry.CompressionScheme & 3L));

                    uint dwUnresolvedOffset = (uint)(((fatEntry.Offset >> 4) & 0x7FFFFFFF8) >> 3);

                    uint dwCompressedSize = 0u;
                    dwCompressedSize = (uint)((int)dwCompressedSize | (int)((fatEntry.Offset >> 4) << 29));
                    dwCompressedSize |= (fatEntry.CompressedSize & 0x1FFFFFFF);

                    output.WriteValueU32(dwHash, 0);
                    output.WriteValueU32(dwHash2, 0);
                    output.WriteValueU32(dwUncompressedSize, 0);
                    output.WriteValueU32(dwUnresolvedOffset, 0);
                    output.WriteValueU32(dwCompressedSize, 0);
                }
                if (fatVer == 10)
                {
                    uint value = (uint)((ulong)((long)fatEntry.NameHash & -4294967296L) >> 32);
                    uint value2 = (uint)(fatEntry.NameHash & uint.MaxValue);
                    uint num = 0u;
                    num = (uint)((int)num | ((int)(fatEntry.UncompressedSize << 2) & -4));
                    num = (uint)((int)num | (int)((long)(int)fatEntry.CompressionScheme & 3L));
                    uint value3 = (uint)((fatEntry.Offset & 0x7FFFFFFF8) >> 3);
                    uint num2 = 0u;
                    num2 = (uint)((int)num2 | (int)((fatEntry.Offset & 7) << 29));
                    num2 |= (fatEntry.CompressedSize & 0x1FFFFFFF);

                    output.WriteValueU32(value, 0);
                    output.WriteValueU32(value2, 0);
                    output.WriteValueU32(num, 0);
                    output.WriteValueU32(value3, 0);
                    output.WriteValueU32(num2, 0);
                }
                if (fatVer == 9)
                {
                    if (fatEntry.CompressionScheme == CompressionScheme.None)
                        fatEntry.UncompressedSize = 0;

                    var a = (uint)((fatEntry.NameHash & 0xFFFFFFFF00000000ul) >> 32);
                    var b = (uint)((fatEntry.NameHash & 0x00000000FFFFFFFFul) >> 0);

                    uint c = 0;
                    c |= ((fatEntry.UncompressedSize << 2) & 0xFFFFFFFCu);
                    c |= (uint)(((byte)fatEntry.CompressionScheme << 0) & 0x00000003u);

                    var d = (uint)((fatEntry.Offset & 0X00000003FFFFFFFCL) >> 2);

                    uint e = 0;
                    e |= (uint)((fatEntry.Offset & 0X0000000000000003L) << 30);
                    e |= (fatEntry.CompressedSize & 0x3FFFFFFFu) << 0;

                    output.WriteValueU32(a, 0);
                    output.WriteValueU32(b, 0);
                    output.WriteValueU32(c, 0);
                    output.WriteValueU32(d, 0);
                    output.WriteValueU32(e, 0);
                }
                if (fatVer == 5)
                {
                    uint a = (uint)fatEntry.NameHash;
                    uint b = 0;
                    b |= ((fatEntry.UncompressedSize << 2) & 0xFFFFFFFCu);
                    b |= (uint)(((byte)fatEntry.CompressionScheme << 0) & 0x00000003u);
                    ulong c = 0;
                    c |= ((ulong)(fatEntry.Offset << 30) & 0xFFFFFFFFC0000000ul);
                    c |= (ulong)((fatEntry.CompressedSize << 0) & 0x000000003FFFFFFFul);

                    output.WriteValueU32(a, 0);
                    output.WriteValueU32(b, 0);
                    output.WriteValueU64(c, 0);
                }
            }

            output.WriteValueU32(0, 0);

            if (fatVer >= 7)
                output.WriteValueU32(0, 0);

            output.Flush();
            output.Close();
        }

        /// <summary>
        /// Restores dat file to original state.
        /// </summary>
        /// <param name="isUsing">Just checking bool, required in one function.</param>
        /// <param name="FatBak">Path to rtroBak file.</param>
        /// <param name="dat">Path to modified dat file.</param>
        /// <param name="fat">Path to modified fat file.</param>
        public void RestoreOnlyRtroBakBackup(string FatBak, string dat, string fat)
        {
            if (File.Exists(FatBak) && File.Exists(dat) && File.Exists(fat))
            {
                Logging.Write("Restoring original " + dat + "...");

                FileStream TFATStream = new FileStream(FatBak, FileMode.Open);
                BinaryReader TFATReader = new BinaryReader(TFATStream);

                int bakMagic = TFATReader.ReadInt32();
                if (bakMagic != fatBakHeader)
                {
                    Logging.Write("Wrong version of " + FatBak);
                    throw new Exception();
                }
                long InstallpkgDatLength = TFATReader.ReadInt64();
                long InstallpkgFatLength = TFATReader.ReadInt64();

                byte[] origInstallpkgFat = TFATReader.ReadBytes((int)InstallpkgFatLength);

                FileStream outputInstallpkgDat = File.Open(dat, FileMode.Open);
                outputInstallpkgDat.Seek(InstallpkgDatLength, SeekOrigin.Begin);
                outputInstallpkgDat.SetLength(InstallpkgDatLength);
                outputInstallpkgDat.Flush();
                outputInstallpkgDat.Close();

                TFATReader.Close();
                TFATStream.Close();

                File.Delete(fat);
                File.Delete(FatBak);
                File.WriteAllBytes(fat, origInstallpkgFat);

                Logging.Write("Restoring was successful!");
            }
        }

        /// <summary>
        /// Adds mod's credits to credits.xml. Function is needed due to credit's numbering.
        /// </summary>
        /// <param name="outputDat">Currently opened stream with output.</param>
        /// <param name="origCredits">FatEntry with original credits file (available only in FC5).</param>
        /// <returns>Byte array of edited credits.xml file.</returns>
        private FatEntry CreateCredits(FileStream outputDat, FatEntry origCredits)
        {
            byte[] creditsBuffer = Array.Empty<byte>();
            FatEntry creditsOutEntry = origCredits;

            if (CurrentGame == GameType.FarCry3)
            {
                creditsBuffer = GetFileFromDat(FatPath.Replace(FCMainModifyFile, "common"), creditsFile);
                creditsOutEntry.NameHash = CRC64.Hash(creditsFile);
            }
            if (CurrentGame == GameType.FarCry4)
            {
                creditsBuffer = GetFileFromDat(FatPath.Replace(FCMainModifyFile, "patch"), creditsFile);
                //creditsBuffer = GetFileFromStream(outputDat, "credits.xml", origCredits);

                creditsOutEntry.NameHash = CRC64.Hash(creditsFile);
            }
            if (CurrentGame == GameType.FarCryPrimal)
            {
                creditsBuffer = GetFileFromStream(outputDat, "credits.xml", origCredits);
            }
            if (CurrentGame == GameType.FarCry5)
            {
                creditsBuffer = GetFileFromStream(outputDat, "credits.xml", origCredits);
            }
            if (CurrentGame == GameType.FarCryNewDawn)
            {
                creditsBuffer = GetFileFromStream(outputDat, "credits.xml", origCredits);
            }
            if (CurrentGame == GameType.FarCry6)
            {
                creditsBuffer = GetFileFromDat(FatPath.Replace(FCMainModifyFile, "common"), creditsFile);
                creditsOutEntry.NameHash = CRC64.Hash(creditsFile);
            }

            string a = Encoding.UTF8.GetString(creditsBuffer).Trim(new char[] { '\uFEFF', '\u200B' });
            MIXDocument xDocument = MIXDocument.Parse(a);
            MIXElement xElement = xDocument.Root.Element("section");

            if (CurrentGame == GameType.FarCry6)
            {
                MIXElement pic = xElement.Elements("string").Where(a => a.Attribute("category").Value == "CREDIT_IMAGE_").First();
                MIXElement last = pic;

                foreach (Credits.CreditEntry creditEntry in Credits.ReturnCredits(CurrentGame, version, availableLanguages, Packages))
                {
                    string type = "CREDIT_NAME_";
                    if (creditEntry.HeaderType == Credits.HeaderType.Title) type = "CREDIT_TITLE_";
                    if (creditEntry.HeaderType == Credits.HeaderType.Subtitle) type = "CREDIT_SUBTITLE_";
                    if (creditEntry.HeaderType == Credits.HeaderType.Job) type = "CREDIT_JOBTITLE_";

                    MIXElement cred = new MIXElement("string", new MIXAttribute("category", type), new MIXAttribute("platform", 63), new MIXAttribute("value", creditEntry.Credit));
                    last.AddAfterSelf(cred);
                    last = cred;
                }
            }
            else
            {
                List<MIXElement> list = xElement?.Elements().ToList();
                xElement?.RemoveNodes();

                int n = 0;

                foreach (MIXElement item in list)
                {
                    string value = item.Attribute("enum").Value;
                    if (int.TryParse(value.Substring(value.LastIndexOf('_') + 1), out int result))
                    {
                        if (result == 1)
                        {
                            n = result;

                            foreach (Credits.CreditEntry creditEntry in Credits.ReturnCredits(CurrentGame, version, availableLanguages, Packages))
                            {
                                if ((CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal) && creditEntry.HeaderType == Credits.HeaderType.Title)
                                    creditEntry.HeaderType = Credits.HeaderType.Subtitle;

                                string type = "Credit_Name_";
                                if (creditEntry.HeaderType == Credits.HeaderType.Title) type = "Credit_Title_";
                                if (creditEntry.HeaderType == Credits.HeaderType.Subtitle) type = "Credit_Subtitle_";
                                if (creditEntry.HeaderType == Credits.HeaderType.Job) type = "Credit_JobTitle_";

                                xElement.Add(new MIXElement("string", new MIXAttribute("enum", type + n), new MIXAttribute("value", creditEntry.Credit)));
                                n++;
                            }
                            n--;
                        }

                        string arg = item.Attribute("enum").Value.Substring(0, value.LastIndexOf('_'));
                        item.Attribute("enum").Value = $"{arg}_{result + n}";
                        xElement.Add(item);
                    }
                }
            }

            creditsBuffer = Encoding.UTF8.GetBytes(xDocument.ToString());

            creditsOutEntry.Offset = outputDat.Position;
            creditsOutEntry.CompressionScheme = CompressionScheme.None;
            creditsOutEntry.UncompressedSize = CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal ? 0 : (uint)creditsBuffer.Length;
            creditsOutEntry.CompressedSize = (uint)creditsBuffer.Length;

            outputDat.Write(creditsBuffer, 0, creditsBuffer.Length);
            outputDat.Seek(outputDat.Position.Align(16), SeekOrigin.Begin);

            return creditsOutEntry;
        }

        /// <summary>
        /// Get all modified files from archive. Alternative way of defined source files, this doesn't need Pairs section in info.xml file to be defined.
        /// </summary>
        /// <param name="zipArchiveEntries">All entries in archive.</param>
        /// <param name="loadData">Load data of a package.</param>
        /// <param name="filesDirPath">Makes List of PackageFile only in this directory.</param>
        /// <returns>List with modified files in archive, instances of PackageFile.</returns>
        private List<PackageFile> AlternativePackageFiles(IReadOnlyCollection<PackageArchiveEntry> zipArchiveEntries, Package pkg, string filesDirPath = null)
        {
            List<PackageFile> files = new List<PackageFile>();
            Dictionary<string, ManifestEntry> manifests = new();

            foreach (PackageArchiveEntry entry in zipArchiveEntries)
            {
                string filename = entry.FullName.Replace("/", "\\").ToLowerInvariant();

                if (filesDirPath != null)
                {
                    if (!filename.StartsWith(filesDirPath))
                        continue;
                }

                if (
                    Path.HasExtension(entry.FullName) &&
                    entry.Name.ToLowerInvariant() != "info.xml" &&
                    entry.Name.ToLowerInvariant() != "info_replace.xml" &&
                    entry.Name.ToLowerInvariant() != "info_replace.bin" &&
                    entry.Name.ToLowerInvariant() != "info_replace.bf" &&
                    /*(
                        (
                            filesDirPath == null &&
                            !entry.Name.ToLowerInvariant().EndsWith(".bak") &&
                            !entry.Name.ToLowerInvariant().EndsWith(".jpg") &&
                            !entry.Name.ToLowerInvariant().EndsWith(".png") &&
                            !entry.Name.ToLowerInvariant().EndsWith(".gif") &&
                            !entry.Name.ToLowerInvariant().EndsWith(".txt")
                        ) ||
                        filesDirPath != null
                    ) &&*/
                    !entry.Name.ToLowerInvariant().EndsWith(".prepacked.xml")
                    )
                {
                    string dir = filename.Split('\\')[0];
                    string dirManifest = dir + "\\" + dir + ".xml";

                    if (filename == dirManifest) continue;

                    ManifestEntry me = new();

                    if (filesDirPath == null)
                    {
                        if (manifests.ContainsKey(dirManifest))
                        {
                            me = manifests[dirManifest];
                            filename = filename.Replace(dir + "\\", "");
                        }
                        else
                        {
                            PackageArchiveEntry manifestEntry = zipArchiveEntries.Where(e => e.FullName.ToLowerInvariant().Replace("/", "\\") == dirManifest).SingleOrDefault();
                            if (manifestEntry != null)
                            {
                                MIXDocument xDocument = MIXDocument.Load(manifestEntry.Open(), manifestEntry.FullName);
                                if (xDocument.HasDeclaration)
                                {
                                    MIXElement root = xDocument.Element("Manifest");

                                    IEnumerable<MIXElement> ToDatFiles = root.Element("ToDatFiles")?.Elements("ToDatFile");
                                    if (ToDatFiles != null)
                                    {
                                        me.ToDatFile = new();

                                        foreach (MIXElement tdf in ToDatFiles)
                                            me.ToDatFile.Add(tdf.Value.ToLower());
                                    }
                                    else
                                        me.External = root.Element("External")?.Value == "true";
                                }

                                filename = filename.Replace(dir + "\\", "");
                                manifests.Add(dirManifest, me);
                            }
                        }
                    }

                    if (!me.External && filesDirPath == null)
                    {
                        if (
                            entry.Name.ToLowerInvariant().EndsWith(".bak") ||
                            entry.Name.ToLowerInvariant().EndsWith(".jpg") ||
                            entry.Name.ToLowerInvariant().EndsWith(".png") ||
                            entry.Name.ToLowerInvariant().EndsWith(".gif") ||
                            entry.Name.ToLowerInvariant().EndsWith(".txt")
                            )
                            continue;
                    }

                    if (me.External)
                    {
                        PackageFile packageFile = new PackageFile();
                        packageFile.Source = entry.FullName.ToLowerInvariant();
                        packageFile.SetTarget(filename, CurrentGame);
                        packageFile.Internal_AlternativePackageFile = false;
                        packageFile.Internal_ParentPackage = pkg;
                        //packageFile.Internal_LoadData = loadData;
                        //packageFile.Internal_ModifiedFilesDir = directory;
                        //packageFile.Internal_PackageFileName = package.Filename;
                        packageFile.External = true;
                        packageFile.ToDatFile = new();
                        packageFile.ToDatFile.Add(externalOutDat);
                        files.Add(packageFile);
                    }
                    else
                    {
                        if (me.ToDatFile == null)
                            me.ToDatFile = new();

                        if (!me.ToDatFile.Any())
                            me.ToDatFile.Add(FCMainModifyFile + ".fat");

                        bool UseHD = filename.Split('\\')[0] == "usehd";
                        bool UseHDAndPatch = filename.Split('\\')[0] == "usehdandpatch";
                        if (UseHD)
                        {
                            me.ToDatFile.Clear();
                            me.ToDatFile.Add(HDFileName);
                            filename = filename.Replace("usehd\\", "");
                        }
                        if (UseHDAndPatch)
                        {
                            me.ToDatFile.Add(HDFileName);
                            filename = filename.Replace("usehdandpatch\\", "");
                        }

                        PackageFile packageFile = new PackageFile();
                        packageFile.Source = entry.FullName.ToLowerInvariant();
                        packageFile.Internal_AlternativePackageFile = true;
                        packageFile.Internal_ParentPackage = pkg;
                        //packageFile.Internal_LoadData = loadData;
                        //packageFile.Internal_ModifiedFilesDir = directory;
                        //packageFile.Internal_PackageFileName = package.Filename;
                        if (entry.Name.ToLowerInvariant().EndsWith(".prepacked.dat") || entry.Name.ToLowerInvariant().EndsWith(".prepackedhd.dat"))
                        {
                            packageFile.Prepacked = true;
                            packageFile.SetTarget(entry.FullName.ToLowerInvariant() + Helpers.RandomString(), CurrentGame);

                            packageFile.Internal_PrepackedFiles = new(LoadPrepackedFiles(packageFile));

                            if (entry.Name.ToLowerInvariant().EndsWith(".prepackedhd.dat"))
                            {
                                me.ToDatFile.Clear();
                                me.ToDatFile.Add(HDFileName);
                            }
                        }
                        else
                        {
                            packageFile.FromDatFile = "";
                            packageFile.SetTarget(filename, CurrentGame);
                            //packageFile.UseHD = UseHD;
                            //packageFile.UseHDAndPatch = UseHDAndPatch;
                        }
                        packageFile.ToDatFile = me.ToDatFile;

                        files.Add(packageFile);
                    }
                }
            }

            return files;
        }

        /// <summary>
        /// Process and pack files from prepacked file.
        /// </summary>
        /// <param name="prepackedFile"></param>
        /// <param name="outputDat"></param>
        /// <param name="EntriesS"></param>
        private void PackPrepackedFile(PackageFile prepackedFile, FileStream outputDat, ConcurrentDictionary<ulong, FatEntry> EntriesC = null, SortedDictionary<ulong, FatEntry> EntriesS = null)
        {
            Logging.Write("Preparing to write prepacked file " + prepackedFile.Source);

            PackageFile tmp = new();
            //tmp.Internal_ModifiedFilesDir = prepackedFile.Internal_ModifiedFilesDir;
            //tmp.Internal_PackageFileName = prepackedFile.Internal_PackageFileName;
            //tmp.Internal_LoadData = prepackedFile.Internal_LoadData;
            tmp.Internal_ParentPackage = prepackedFile.Internal_ParentPackage;
            tmp.Internal_AlternativePackageFile = prepackedFile.Internal_AlternativePackageFile;
            tmp.Source = prepackedFile.Source.Replace(".dat", ".xml");

            byte[] XMLBytes = GetFile(tmp, null);
            //byte[] bytes = sharedFunctions.GetFile(filesToPack[a], null);

            MIXDocument doc = MIXDocument.Parse(XMLBytes);
            MIXElement root = doc.Element("Prepacked");

            bool compress = root.Attribute("Compress")?.Value == "true";

            IEnumerable<MIXElement> files = root.Elements("File");

            outputDat.Seek(outputDat.Position.Align(16), SeekOrigin.Begin);

            foreach (MIXElement ff in files)
            {
                ulong hash = ulong.Parse(ff.Attribute("Hash").Value);
                long offset = long.Parse(ff.Attribute("Offset").Value);
                int length = int.Parse(ff.Attribute("Length").Value);

                FatEntry fatEntry = new();

                if (EntriesC != null)
                {
                    if (!EntriesC.TryGetValue(hash, out fatEntry))
                    {
                        fatEntry = new FatEntry
                        {
                            NameHash = hash
                        };
                    }
                }
                if (EntriesS != null)
                {
                    if (!EntriesS.TryGetValue(hash, out fatEntry))
                    {
                        fatEntry = new FatEntry
                        {
                            NameHash = hash
                        };
                    }
                }
                fatEntry.CompressionScheme = CompressionScheme.None;
                fatEntry.UncompressedSize = CurrentGame == GameType.FarCry2 || CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal ? 0 : (uint)length;
                fatEntry.CompressedSize = (uint)length;
                fatEntry.Offset = outputDat.Position + offset;

                if (EntriesC != null)
                    EntriesC[fatEntry.NameHash] = fatEntry;

                if (EntriesS != null)
                    EntriesS[fatEntry.NameHash] = fatEntry;
            }

            PackageArchive archive = PackageArchive.LoadArchive(prepackedFile.Internal_ParentPackage.Internal_LoadData);
            PackageArchiveEntry zipEntry = archive.Entries.Where(e =>
                (!prepackedFile.Internal_AlternativePackageFile && e.Name.ToLowerInvariant() == prepackedFile.Source.ToLowerInvariant()) ||
                (prepackedFile.Internal_AlternativePackageFile && e.FullName.ToLowerInvariant() == prepackedFile.Source.ToLowerInvariant())).FirstOrDefault();

            if (zipEntry.Type == PackageArchiveType.RARE || zipEntry.Type == PackageArchiveType.RAR)
            {
                zipEntry.Open(outputDat);
            }
            else
            {
                using Stream zipInput = zipEntry.Open();
                if (compress)
                {
                    using var source = K4os.Compression.LZ4.Streams.LZ4Stream.Decode(zipInput);
                    source.CopyTo(outputDat);
                }
                else
                {
                    int readCount;
                    byte[] buffer = new byte[1048576];
                    while ((readCount = zipInput.Read(buffer, 0, 1048576)) != 0 && !cancelPacking)
                    {
                        outputDat.Write(buffer, 0, readCount);
                    }
                }
            }

            archive.Dispose();

            //outputDat.Write(bytes, 0, bytes.Length);
            outputDat.Seek(outputDat.Position.Align(16), SeekOrigin.Begin);

            Logging.Write("Wrote prepacked file " + prepackedFile.Source);
        }

        /// <summary>
        /// Binary replace using Resource Hacker.
        /// </summary>
        /// <param name="filename">File for binary replace.</param>
        /// <param name="tempDir">Temp dir of Mod Installer. Used for RH exe.</param>
        /// <param name="rhParam">Launch params for RH, got from package info.</param>
        private void CallResourceHackerForBinaryReplace(string fileName, string tempDir, Package package, string resourceFileName, string rhParam)
        {
            int unixTimestamp = (int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
            string rhPath = tempDir + "rh" + unixTimestamp.ToString() + ".exe";
            string resourceTemp = tempDir + "rsc" + unixTimestamp.ToString();
            string fileNameNew = fileName; // + ".tmp"

            PackageArchive archive = PackageArchive.LoadArchive(package.Internal_LoadData);
            PackageArchiveEntry zipEntry = archive.Entries.Where(e => e.Name == resourceFileName).SingleOrDefault();
            zipEntry.ExtractToFile(resourceTemp, true);
            archive.Dispose();

            Assembly assembly = GetType().Assembly;
            Stream stream = assembly.GetManifestResourceStream(assembly.GetName().Name + "." + selResF + ".Resources.ResourceHacker.exe");
            byte[] bytes = new byte[(int)stream.Length];
            stream.Read(bytes, 0, bytes.Length);
            File.WriteAllBytes(rhPath, bytes);

            rhParam = rhParam.Replace(":resource:", resourceTemp);

            Process rh = new();
            rh.StartInfo.FileName = rhPath;
            rh.StartInfo.Arguments = "-open \"" + fileName + "\" -save \"" + fileNameNew + "\" " + rhParam; // -action modify -res a.png -mask PNG,100,1033
            rh.Start();

            rh.WaitForExit();

            try
            {
                File.Delete(rhPath);
            }
            catch (Exception ex)
            {
                Logging.Write(devNote + ex.ToString());
            }
        }

        /// <summary>
        /// Gets all file names from prepacked file.
        /// </summary>
        /// <param name="packageFile">The prepacked file</param>
        /// <returns>List of strings with file names.</returns>
        private List<string> LoadPrepackedFiles(PackageFile packageFile)
        {
            PackageFile tmp = new();
            //tmp.Internal_ModifiedFilesDir = packageFile.Internal_ModifiedFilesDir;
            //tmp.Internal_PackageFileName = packageFile.Internal_PackageFileName;
            //tmp.Internal_LoadData = packageFile.Internal_LoadData;
            tmp.Internal_ParentPackage = packageFile.Internal_ParentPackage;
            tmp.Internal_AlternativePackageFile = packageFile.Internal_AlternativePackageFile;
            tmp.Source = packageFile.Source.Replace(".dat", ".xml");

            byte[] XMLBytes = GetFile(tmp, null);

            MIXDocument doc = MIXDocument.Parse(XMLBytes);

            List<string> filesArr = new();
            IEnumerable<MIXElement> files = doc.Element("Prepacked").Elements("File");

            foreach (MIXElement file in files)
            {
                filesArr.Add(file.Attribute("Name").Value.Replace("/", "\\").ToLowerInvariant());
            }

            return filesArr;
        }

        /// <summary>
        /// Creates MD5 of a package file.
        /// </summary>
        /// <param name="packageFile">PackageFile instance.</param>
        /// <returns>String with MD5 hash.</returns>
        private string PackageFileMD5(PackageFile packageFile)
        {
            string fileSource = packageFile.Source.ToLowerInvariant();

            if (packageFile.Prepacked)
                fileSource = packageFile.Source.Replace(".dat", ".xml");

            PackageArchive archive = PackageArchive.LoadArchive(packageFile.Internal_ParentPackage.Internal_LoadData);
            PackageArchiveEntry zipEntry = archive.Entries.Where(e =>
                (!packageFile.Internal_AlternativePackageFile && e.Name.ToLowerInvariant() == fileSource) ||
                (packageFile.Internal_AlternativePackageFile && e.FullName.ToLowerInvariant() == fileSource)).FirstOrDefault();

            Stream zipInput = zipEntry.Open();

            MD5 md5 = MD5.Create();
            string hash = md5.ComputeHash(zipInput).ByteArrayToHexViaLookup32().ToLowerInvariant();

            archive.Dispose();

            return hash;
        }

        /// <summary>
        /// Operation with SkipPack file.
        /// </summary>
        /// <param name="action">Action to do.</param>
        /// <param name="fatBakFilePath">Path to SkipPack file.</param>
        /// <param name="datLen">Length of DAT file.</param>
        /// <param name="filesToPack">List of files to add to SkipPack.</param>
        /// <param name="Entries">Entries in FAT to add to SkipPack file.</param>
        /// <returns>Loaded FAT entries from SkipPack file.</returns>
        public (ConcurrentDictionary<ulong, FatEntry>, List<string>) CreateSkipPack(int action, string fatBakFilePath, ref long datLen, List<PackageFile> filesToPack = null, ConcurrentDictionary<ulong, FatEntry> Entries = null)
        {
            if (action == 0)
            {
                if (filesToPack != null && filesToPack.Count > 0)
                {
                    FileStream bin = new FileStream(fatBakFilePath, FileMode.OpenOrCreate);
                    bin.SetLength(0);
                    bin.WriteValueU32(fatBakHeader);
                    bin.WriteValueS64(datLen);

                    bin.WriteValueS32(filesToPack.Count);
                    foreach (PackageFile pf in filesToPack)
                    {
                        string md5 = PackageFileMD5(pf);

                        bin.WriteStringZ(pf.Internal_ParentPackage.Internal_LoadData.ParentObject, Encoding.Default);
                        bin.WriteStringZ(pf.Internal_ParentPackage.Internal_LoadData.FileName, Encoding.Default);
                        bin.WriteStringZ(pf.Source, Encoding.Default);
                        bin.WriteStringZ(md5, Encoding.Default);
                    }

                    CreateNewFat(null, bin, Entries);
                }
            }

            if (action == 1)
            {
                if (!File.Exists(fatBakFilePath))
                    return (null, null);

                FileStream TFATStream = new FileStream(fatBakFilePath, FileMode.Open, FileAccess.Read);

                int bakMagic = TFATStream.ReadValueS32();
                if (bakMagic != fatBakHeader)
                {
                    Logging.Write("Wrong version of patch.fat.skippack.rtroBak.");
                    TFATStream.Dispose();
                    TFATStream.Close();
                    return (null, null);
                }

                datLen = TFATStream.ReadValueS64();

                List<string> skipPackFiles = new();

                int filesCount = TFATStream.ReadValueS32();
                for (int i = 0; i < filesCount; i++)
                {
                    string modFilesDir = TFATStream.ReadStringZ(Encoding.Default);
                    string pkgName = TFATStream.ReadStringZ(Encoding.Default);
                    string fileName = TFATStream.ReadStringZ(Encoding.Default);
                    string md5 = TFATStream.ReadStringZ(Encoding.Default);

                    var find = filesToPack.Where(f => f.Internal_ParentPackage.Internal_LoadData.ParentObject == modFilesDir && f.Internal_ParentPackage.Internal_LoadData.FileName == pkgName && f.Source == fileName).SingleOrDefault();

                    if (find == null)
                    {
                        TFATStream.Close();
                        return (null, null);
                    }

                    string md5File = PackageFileMD5(find);

                    if (md5 != md5File)
                    {
                        TFATStream.Close();
                        return (null, null);
                    }

                    skipPackFiles.Add(modFilesDir + pkgName + fileName);
                }

                return (new ConcurrentDictionary<ulong, FatEntry>(GetFatEntriesStream(TFATStream, false, out _)), skipPackFiles);
            }

            if (action == 2)
            {
                if (File.Exists(fatBakFilePath))
                    File.Delete(fatBakFilePath);
            }

            return (null, null);
        }

        /// <summary>
        /// Restores backup of binary files.
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public bool RestoreBinaryBackup(int state)
        {
            string gamePath = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "");

            List<string> binaryReplaced = new();

            if (File.Exists(gamePath + installedExternalFiles))
            {
                Stream extFilesStream = File.Open(gamePath + installedExternalFiles, FileMode.Open, FileAccess.Read);
                int extFilesCount = extFilesStream.ReadValueS32();

                for (int i = 0; i < extFilesCount; i++)
                {
                    string file = gamePath + extFilesStream.ReadStringZ(Encoding.ASCII) + fatBakExt;
                    binaryReplaced.Add(file);
                }

                extFilesStream.Close();
            }
            else
            {
                binaryReplaced.AddRange(Directory.GetFiles(gamePath + "bin", "*" + fatBakExt));
                if (Directory.Exists(gamePath + "bin_plus")) binaryReplaced.AddRange(Directory.GetFiles(gamePath + "bin_plus", "*" + fatBakExt));
            }

            if (state == 0)
            {
                return binaryReplaced.Count > 0;
            }

            if (state == 1)
            {
                foreach (string brf in binaryReplaced)
                    if (BinaryFileBak(1, brf))
                        return true;

                if (File.Exists(gamePath + installedExternalFiles))
                    File.Delete(gamePath + installedExternalFiles);
            }

            return false;
        }

        /// <summary>
        /// Creates list of files in FAT.
        /// </summary>
        private void ListGameFatFiles()
        {
            string gamePath = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "");
            string flf = gamePath + fatListFile;

            if (!fatFilesDeleted)
            {
                Logging.Write("Deleting FAT file list.");

                if (File.Exists(flf))
                    File.Delete(flf);

                fatFilesDeleted = true;
            }

            Logging.Write("Loading FAT file list...");

            fatFilesPerFile = new();
            //fatFilesToGet = new();

            if (File.Exists(flf))
            {
                Logging.Write("FAT file list exists.");

                FileStream bin = new(flf, FileMode.Open, FileAccess.Read);
                int count = bin.ReadValueS32();
                for (int i = 0; i < count; i++)
                {
                    HashSet<ulong> list = new();

                    string fatFile = bin.ReadStringZ(Encoding.Default);
                    int filesCount = bin.ReadValueS32();
                    for (int j = 0; j < filesCount; j++)
                        list.Add(bin.ReadValueU64());

                    fatFilesPerFile.Add(fatFile, list);
                }

                bin.Close();
            }
            else
            {
                Logging.Write("FAT file list doesn't exist. Creating...");

                string[] filesToGet = Array.Empty<string>();

                if (CurrentGame == GameType.FarCry2)
                    filesToGet = new string[]
                    {
                        "data_win32" + DS + "patch.fat",
                        "data_win32" + DS + "worlds" + DS + "worlds.fat",
                        "data_win32" + DS + "common.fat",
                        "data_win32" + DS + "downloadcontent" + DS + "dlc_jungle" + DS + "dlc_jungle.fat",
                        "data_win32" + DS + "downloadcontent" + DS + "dlc_jungle" + DS + "menus.fat",
                        "data_win32" + DS + "downloadcontent" + DS + "dlc1" + DS + "dlc1.fat",
                        "data_win32" + DS + "downloadcontent" + DS + "dlc1" + DS + "dominos.fat",
                        "data_win32" + DS + "downloadcontent" + DS + "dlc1" + DS + "entitylibrary.fat",
                        "data_win32" + DS + "downloadcontent" + DS + "dlc1" + DS + "menus.fat",
                    };

                if (CurrentGame == GameType.FarCry3)
                    filesToGet = new string[]
                    {
                        "data_win32" + DS + "patch.fat",
                        "data_win32" + DS + "worlds" + DS + "fc3_main" + DS + "fc3_main.fat",
                        "data_win32" + DS + "worlds" + DS + "multicommon" + DS + "multicommon.fat",
                        "data_win32" + DS + "worlds" + DS + "downloadcontent" + DS + "mp_dlc1" + DS + "mp_dlc1.fat",
                        "data_win32" + DS + "common.fat",
                    };

                if (CurrentGame == GameType.FarCry4)
                    filesToGet = new string[]
                    {
                        "data_win32" + DS + "patch_hd.fat",
                        "data_win32" + DS + "patch.fat",
                        "data_win32" + DS + "worlds" + DS + "fcc_main" + DS + "fcc_main.fat",
                        "data_win32" + DS + "worlds" + DS + "multicommon" + DS + "multicommon.fat",
                        "data_win32" + DS + "worlds" + DS + "downloadcontent" + DS + "fcc_d90_dlc" + DS + "fcc_d90_dlc.fat",
                        "data_win32" + DS + "worlds" + DS + "downloadcontent" + DS + "fcc_dlc30" + DS + "fcc_dlc30.fat",
                        "data_win32" + DS + "worlds" + DS + "downloadcontent" + DS + "fcc_dlc60" + DS + "fcc_dlc60.fat",
                        "data_win32" + DS + "common.fat",
                    };

                if (CurrentGame == GameType.FarCryPrimal)
                    filesToGet = new string[]
                    {
                        "data_win32" + DS + "patch.fat",
                        "data_win32" + DS + "worlds" + DS + "primal_main" + DS + "primal_main.fat",
                        "data_win32" + DS + "worlds" + DS + "multicommon" + DS + "multicommon.fat",
                        "data_win32" + DS + "installpkg.fat",
                        "data_win32" + DS + "common.fat",
                    };

                if (CurrentGame == GameType.FarCry5)
                    filesToGet = new string[]
                    {
                        "data_final" + DS + "pc" + DS + "patch.fat",
                        "data_final" + DS + "pc" + DS + "igepatch.fat",
                        "data_final" + DS + "pc" + DS + "ige.fat",
                        "data_final" + DS + "pc" + DS + "worlds" + DS + "farcry5.fat",
                        "data_final" + DS + "pc" + DS + "worlds" + DS + "installpkg.fat",
                        "data_final" + DS + "pc" + DS + "ingameeditor" + DS + "dlcpack0.fat",
                        "data_final" + DS + "pc" + DS + "ingameeditor" + DS + "igepack.fat",
                        "data_final" + DS + "pc" + DS + "downloadcontent" + DS + "dlc_mars" + DS + "dlc_mars.fat",
                        "data_final" + DS + "pc" + DS + "downloadcontent" + DS + "dlc_vietnam" + DS + "dlc_vietnam.fat",
                        "data_final" + DS + "pc" + DS + "common.fat",
                    };

                if (CurrentGame == GameType.FarCryNewDawn)
                    filesToGet = new string[]
                    {
                        "data_final" + DS + "pc" + DS + "patch.fat",
                        "data_final" + DS + "pc" + DS + "worlds" + DS + "fcbworlds.fat",
                        "data_final" + DS + "pc" + DS + "worlds" + DS + "installpkg.fat",
                        "data_final" + DS + "pc" + DS + "common.fat",
                    };

                if (CurrentGame == GameType.FarCry6)
                    filesToGet = new string[]
                    {
                        "data_final" + DS + "pc" + DS + "worlds" + DS + "fc6_lem0020.fat",
                        "data_final" + DS + "pc" + DS + "worlds" + DS + "fctber_disk.fat",
                        "data_final" + DS + "pc" + DS + "worlds" + DS + "fctber_dlc.fat",
                        "data_final" + DS + "pc" + DS + "worlds" + DS + "fctworlds.fat",
                        "data_final" + DS + "pc" + DS + "worlds" + DS + "installpkg.fat",
                        "data_final" + DS + "pc" + DS + "downloadcontent" + DS + "dlc_joseph" + DS + "dlc_joseph.fat",
                        "data_final" + DS + "pc" + DS + "downloadcontent" + DS + "dlc_pagan" + DS + "dlc_pagan.fat",
                        "data_final" + DS + "pc" + DS + "downloadcontent" + DS + "dlc_trials" + DS + "dlc_trials.fat",
                        "data_final" + DS + "pc" + DS + "downloadcontent" + DS + "dlc_vaas" + DS + "dlc_vaas.fat",
                        "data_final" + DS + "pc" + DS + "common.fat",
                    };

                foreach (string file in filesToGet)
                {
                    Logging.Write("Creating list of " + file);

                    string fullFile = gamePath + file;

                    SortedDictionary<ulong, FatEntry> entries = new();

                    if (File.Exists(fullFile + fatBakExt))
                        entries = GetFatEntries(fullFile + fatBakExt, true, out _);
                    else if (File.Exists(fullFile))
                        entries = GetFatEntries(fullFile, false, out _);

                    if (entries != null)
                        fatFilesPerFile.Add(fullFile.Replace(gamePath + FCDataPath, ""), entries.Keys.ToHashSet());
                }

                /*DirectoryInfo d = new DirectoryInfo(path);
                IEnumerable<FileInfo> fatFiles = d.GetFiles("*.fat", SearchOption.AllDirectories);

                fatFiles = fatFiles.OrderByDescending(p => fatLoadOrder.Contains(p.Name)).ThenBy(p => Array.IndexOf(fatLoadOrder, p.Name));

                foreach (FileInfo file in fatFiles)
                {
                    Logging.Write("Creating list of " + file.FullName);

                    SortedDictionary<ulong, FatEntry> entries;

                    if (File.Exists(file.FullName + fatBakExt))
                        entries = GetFatEntries(file.FullName + fatBakExt, true, out _);
                    else
                        entries = GetFatEntries(file.FullName, false, out _);

                    if (entries != null)
                        fatFilesPerFile.Add(file.FullName.Replace(path + "\\", ""), entries.Keys.ToList());
                }*/

                FileStream bin = new(flf, FileMode.Create);
                bin.WriteValueS32(fatFilesPerFile.Count);
                foreach (KeyValuePair<string, HashSet<ulong>> pair in fatFilesPerFile)
                {
                    bin.WriteStringZ(pair.Key, Encoding.Default);
                    bin.WriteValueS32(pair.Value.Count);
                    foreach (ulong nameHash in pair.Value)
                        bin.WriteValueU64(nameHash);
                }
                bin.Close();
            }

            Logging.Write("FAT file list loaded.");
        }

        /// <summary>
        /// Serializes info_replace to binary format.
        /// </summary>
        /// <param name="source"></param>
        /// <exception cref="InvalidOperationException"></exception>
        private static void BinaryInfoReplaceSerialize(string source)
        {
            MemoryStream ms = new();
            ms.WriteValueS32(0);

            Dictionary<string, short> strDict = new();

            short SD(string str)
            {
                if (strDict.ContainsKey(str)) return strDict[str];
                strDict.Add(str, (short)strDict.Count);
                return (short)(strDict.Count - 1);
            }
            void WriteReplacerTree(MIXElement node)
            {
                if (node.Name == "template" || node.Name == "Template")
                {
                    ms.WriteByte(0);
                    ms.WriteValueS16(SD(node.Attribute("id").Value));

                    IEnumerable<MIXAttribute> attrs = node.Attributes().Where(a => a.Name != "id");
                    ms.WriteValueS16((short)attrs.Count());
                    foreach (MIXAttribute attr in attrs)
                    {
                        ms.WriteValueS16(SD(attr.Name.ToString().Replace("templateValue", "")));
                        ms.WriteValueS16(SD(attr.Value));
                    }
                }
                else
                {
                    if (node.Name == "object") ms.WriteByte(1);
                    else if (node.Name == "field") ms.WriteByte(2);
                    else if (node.Name == "primaryKey") ms.WriteByte(3);
                    else if (node.Name == "Replace")
                    {
                        ms.WriteByte(4);
                        ms.WriteValueS16(SD(node.Attribute("RequiredFile").Value));

                        MIXAttribute option = node.Attributes().Where(a => a.Name.ToString().StartsWith("Option")).FirstOrDefault();
                        if (option != null)
                        {
                            ms.WriteByte(1);
                            ms.WriteValueS16(SD(option.Name.ToString()));
                            ms.WriteValueS16(SD(option.Value.ToString()));
                        }
                        else
                            ms.WriteByte(0);
                    }
                    else
                    {
                        ms.WriteByte(5);
                        ms.WriteValueS16(SD(node.Name.ToString()));

                        if (node.Attribute("ID") != null)
                        {
                            ms.WriteByte(1);
                            ms.WriteValueS16(SD(node.Attribute("ID").Value));
                        }
                        else
                            ms.WriteByte(0);
                    }

                    if (node.Name == "object" || node.Name == "field" || node.Name == "primaryKey")
                    {
                        string hashVal = node.Attribute("hash")?.Value;
                        string nameVal = node.Attribute("name")?.Value;

                        bool procOpt(string vv, bool val)
                        {
                            if (vv.Contains("{") && vv.Contains("}"))
                            {
                                ms.WriteByte((byte)(val ? 1 : 2));
                                ms.WriteValueS16(SD(vv));
                                return true;
                            }

                            ms.WriteByte(0);
                            return false;
                        }

                        if (hashVal != null)
                        {
                            if (!procOpt(hashVal, false))
                                ms.WriteValueU32(uint.Parse(hashVal, NumberStyles.AllowHexSpecifier));
                        }
                        else if (nameVal != null)
                        {
                            if (!procOpt(nameVal, true))
                                ms.WriteValueU32(CRC32.Hash(nameVal));
                        }
                    }

                    /*if (node.Name == "primaryKey")
                    {
                        byte[] bytes = node.Value.StringToByteArray();
                        ms.WriteValueS32(bytes.Length);
                        ms.WriteBytes(bytes);
                    }*/

                    if (node.Name == "field" || node.Name == "primaryKey")
                    {
                        byte[] bytes;
                        byte typeWrite = 1;
                        bool hasOpt = false;

                        string type = node.Attribute("type")?.Value;
                        if (type == null)
                        {
                            if (node.Elements().Any())
                                bytes = Array.Empty<byte>();
                            else
                                bytes = node.Value.StringToByteArray();
                        }
                        else
                        {
                            FieldType fieldType = FieldTypeConv.FromString(type);
                            if (fieldType == FieldType.Invalid)
                            {
                                throw new InvalidOperationException();
                            }
                            if (node.Value == "")
                            {
                                if (fieldType == FieldType.BinHex)
                                    bytes = node.Value.StringToByteArray();
                                else if (fieldType == FieldType.String || fieldType == FieldType.ComputeHash32 || fieldType == FieldType.ComputeHash64)
                                    bytes = BitConverter.GetBytes(SD(node.Value));
                                else
                                    bytes = FieldTypeConv.Serialize(fieldType, "0");
                            }
                            else
                            {
                                if (node.Value.Contains("{") && node.Value.Contains("}"))
                                {
                                    hasOpt = true;
                                    bytes = BitConverter.GetBytes(SD(node.Value));
                                }
                                else if (fieldType == FieldType.BinHex)
                                    bytes = node.Value.StringToByteArray();
                                else if (fieldType == FieldType.String || fieldType == FieldType.ComputeHash32 || fieldType == FieldType.ComputeHash64)
                                    bytes = BitConverter.GetBytes(SD(node.Value));
                                else
                                {
                                    bytes = FieldTypeConv.Serialize(fieldType, node.Value);
                                    /*try
                                    {
                                    }
                                    catch (Exception)
                                    {
                                        bytes = Gibbed.Dunia2.BinaryObjectInfo.FieldTypeSerializers.Serialize(fieldType, "0");
                                    }*/
                                }
                            }
                            typeWrite = (byte)fieldType;
                        }

                        ms.WriteValueBoolean(hasOpt);
                        ms.WriteByte(typeWrite);
                        ms.WriteValueS32(bytes.Length);
                        ms.WriteBytes(bytes);
                    }

                    byte makeParentDuplicate = byte.Parse(node.Attribute("makeParentDuplicate")?.Value ?? "0");
                    byte removeParent = byte.Parse(node.Attribute("removeParent")?.Value ?? "0");
                    byte contains = byte.Parse(node.Attribute("contains")?.Value ?? "0");
                    //byte count = byte.Parse(node.Attribute("count")?.Value ?? "-1");
                    byte clearNodeBeforeInsert = byte.Parse(node.Attribute("clearNodeBeforeInsert")?.Value ?? "0");
                    byte removeObject = byte.Parse(node.Attribute("removeObject")?.Value ?? "0");
                    byte addNode = byte.Parse(node.Attribute("addNode")?.Value ?? "0");
                    byte ifZeroOrNull = byte.Parse(node.Attribute("ifZeroOrNull")?.Value ?? "0");
                    byte process = byte.Parse(node.Attribute("process")?.Value ?? "0");
                    string makeObjectDuplicate = node.Attribute("makeObjectDuplicate")?.Value;
                    string reorder_object = node.Attribute("reorder_object")?.Value;
                    string makeFieldDuplicate = node.Attribute("makeFieldDuplicate")?.Value;
                    string templateValue = node.Attribute("templateValue")?.Value;

                    ushort pack = (ushort)
                        (
                        makeParentDuplicate |
                        (removeParent << 1) |
                        (contains << 2) |
                        //(count << 3) |
                        (clearNodeBeforeInsert << 3) |
                        (removeObject << 4) |
                        (addNode << 5) |
                        (ifZeroOrNull << 6) |
                        (process << 7) |
                        (((makeObjectDuplicate != null) ? 1 : 0) << 8) |
                        (((reorder_object != null) ? 1 : 0) << 9) |
                        (((makeFieldDuplicate != null) ? 1 : 0) << 10) |
                        (((templateValue != null) ? 1 : 0) << 11)
                        );

                    ms.WriteValueU16(pack);

                    ms.WriteValueS16(short.Parse(node.Attribute("count")?.Value ?? "-1"));

                    /*byte pack2 = (byte)
                        (
                        ((makeObjectDuplicate != null) ? 1 : 0) |
                        (((reorder_object != null) ? 1 : 0) << 1) |
                        (((makeFieldDuplicate != null) ? 1 : 0) << 2) |
                        (((templateValue != null) ? 1 : 0) << 3)
                        );

                    ms.WriteByte(pack2);*/

                    if (makeObjectDuplicate != null)
                        ms.WriteValueU32(uint.Parse(node.Attribute("newHash").Value, NumberStyles.AllowHexSpecifier));

                    if (reorder_object != null)
                    {
                        ms.WriteValueU32(uint.Parse(node.Attribute("reorder_object").Value, NumberStyles.AllowHexSpecifier));
                        ms.WriteValueU32(uint.Parse(node.Attribute("reorder_by").Value, NumberStyles.AllowHexSpecifier));
                        ms.WriteValueS16(SD(node.Attribute("reorder_type").Value));
                    }

                    if (makeFieldDuplicate != null)
                    {
                        ms.WriteValueU32(uint.Parse(node.Attribute("hash").Value, NumberStyles.AllowHexSpecifier));
                        ms.WriteValueU32(uint.Parse(node.Attribute("newHash").Value, NumberStyles.AllowHexSpecifier));
                    }

                    if (templateValue != null)
                        ms.WriteValueS16(SD(templateValue));

                    ms.WriteValueS16(SD(node.Attribute("ModInstallerOption")?.Value ?? ""));
                }

                ms.WriteValueS16((short)node.Elements().Count());
                foreach (MIXElement child in node.Elements())
                    WriteReplacerTree(child);
            }

            MIXDocument doc = MIXDocument.Load(source);
            MIXElement root = doc.Element("PackageInfoReplace");

            string reqVer = root.Attribute("ReqVer")?.Value;
            if (reqVer != null)
            {
                ms.WriteByte(1);
                ms.WriteBytes(new Guid(reqVer).ToByteArray());
            }
            else
                ms.WriteByte(0);

            ms.WriteStringZ(root.Element("Name")?.Value ?? "", Encoding.Default);
            ms.WriteStringZ(root.Element("Description")?.Value ?? "", Encoding.Default);
            ms.WriteStringZ(root.Element("HeaderPicture1")?.Value ?? "", Encoding.Default);
            ms.WriteStringZ(root.Element("HeaderPicture2")?.Value ?? "", Encoding.Default);
            ms.WriteStringZ(root.Element("HeaderPicture3")?.Value ?? "", Encoding.Default);
            ms.WriteStringZ(root.Element("Header1")?.Value ?? "", Encoding.Default);
            ms.WriteStringZ(root.Element("Header2")?.Value ?? "", Encoding.Default);
            ms.WriteStringZ(root.Element("Header3")?.Value ?? "", Encoding.Default);
            ms.WriteValueS32(int.Parse(root.Element("Category")?.Value ?? "0"));
            ms.WriteStringZ(root.Element("OwnCategory")?.Value ?? "", Encoding.Default);
            ms.WriteValueBoolean(root.Element("Plus18")?.Value.ToLowerInvariant() == "true");
            ms.WriteValueBoolean(root.Element("DefaultInclude")?.Value.ToLowerInvariant() == "true");

            IEnumerable<MIXElement> Options = root.Element("Options")?.Elements();
            ms.WriteValueS32(Options?.Count() ?? 0);
            if (Options != null)
                foreach (MIXElement po in Options)
                {
                    ms.WriteValueS16(SD(po.Attribute("ID").Value));
                    ms.WriteValueS16(SD(po.Attribute("name").Value));
                    ms.WriteValueS16((short)po.Elements("option").Count());
                    foreach (MIXElement poi in po.Elements("option"))
                    {
                        ms.WriteValueS16(SD(poi.Attribute("name").Value));
                        IEnumerable<MIXAttribute> vals = poi.Attributes().Where(a => a.Name.StartsWith("value"));
                        ms.WriteValueS16((short)vals.Count());
                        foreach (MIXAttribute vv in vals)
                        {
                            ms.WriteValueS16(SD(vv.Name));
                            ms.WriteValueS16(SD(vv.Value));
                        }
                    }
                }

            IEnumerable<MIXElement> Dependencies = root.Element("Dependencies")?.Elements();
            ms.WriteValueS32(Dependencies?.Count() ?? 0);
            if (Dependencies != null)
                foreach (MIXElement po in Dependencies)
                {
                    MIXAttribute depOpt = po.Attributes().Where(a => a.Name.ToString().StartsWith("Option")).FirstOrDefault();
                    ms.WriteValueS16(SD(depOpt?.Name.ToString().Replace("Option", "") ?? ""));
                    ms.WriteValueS16(SD(depOpt?.Value ?? ""));
                    ms.WriteValueS16(SD(po.Attribute("Action").Value));
                    ms.WriteValueS16((short)po.Elements("Package").Count());
                    foreach (MIXElement poi in po.Elements("Package"))
                    {
                        ms.WriteValueS16(SD(poi.Value));
                    }
                }

            IEnumerable<MIXElement> OnlyOnes = root.Element("OnlyOnes")?.Elements();
            ms.WriteValueS32(OnlyOnes?.Count() ?? 0);
            if (OnlyOnes != null)
                foreach (MIXElement po in OnlyOnes)
                {
                    ms.WriteValueS16(SD(po.Value));
                }

            IEnumerable<MIXElement> CannotBeEnabledWith = root.Element("CannotBeEnabledWith")?.Elements();
            ms.WriteValueS32(CannotBeEnabledWith?.Count() ?? 0);
            if (CannotBeEnabledWith != null)
                foreach (MIXElement po in CannotBeEnabledWith)
                {
                    ms.WriteValueS16(SD(po.Value));
                }

            IEnumerable<MIXElement> Games = root.Element("Games")?.Elements();
            ms.WriteValueS32(Games?.Count() ?? 0);
            if (Games != null)
                foreach (MIXElement po in Games)
                {
                    ms.WriteValueS16(SD(po.Value));
                }

            IEnumerable<MIXElement> Templates = root.Element("Templates")?.Elements();
            ms.WriteValueS32(Templates?.Count() ?? 0);
            if (Templates != null)
                foreach (MIXElement template in Templates)
                {
                    WriteReplacerTree(template);
                }

            IEnumerable<MIXElement> Replaces = root.Element("Replaces")?.Elements();
            ms.WriteValueS32(Replaces?.Count() ?? 0);
            if (Replaces != null)
                foreach (MIXElement replace in Replaces)
                {
                    WriteReplacerTree(replace);
                }

            long pos = ms.Position;
            ms.Seek(0, SeekOrigin.Begin);
            ms.WriteValueU32((uint)pos);
            ms.Seek(pos, SeekOrigin.Begin);

            ms.WriteValueS16((short)strDict.Count);
            foreach (KeyValuePair<string, short> kvp in strDict)
            {
                ms.WriteValueS16(kvp.Value);
                ms.WriteStringZ(kvp.Key, Encoding.Default);
            }

            byte[] bytes = ms.ToArray(); //File.WriteAllBytes("1.bin", bytes); //!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            ms = new();
            byte[] tmp = new byte[LZ4Codec.MaximumOutputSize(bytes.Length)];
            int compressedSize = LZ4Codec.Encode(bytes, tmp, LZ4Level.L12_MAX);
            byte[] compressed = new byte[compressedSize];
            Array.Copy(tmp, compressed, compressedSize);
            ms.WriteValueS32(bytes.Length);
            ms.WriteValueS32(compressedSize);
            ms.WriteValueU64(CRC64.Hash(bytes, 0, bytes.Length));
            ms.WriteBytes(compressed);
            ms.WriteValueU64(CRC64.Hash(compressed, 0, compressed.Length));

            ms.Close();

            byte[] data = ms.ToArray();
            ms = new();

            PasswordDeriveBytes pdb = new PasswordDeriveBytes(infoBinPass, infoBinSalt);
            Aes aes = Aes.Create();
            aes.Key = pdb.GetBytes(aes.KeySize / 8);
            aes.IV = pdb.GetBytes(aes.BlockSize / 8);
            CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            cs.Write(data, 0, data.Length);
            cs.Close();

            FileStream bin = new(source.Replace(".xml", "") + ".bin", FileMode.Create);
            bin.WriteValueU32(0x4966426E);
            bin.WriteByte(0);
            bin.WriteStringZ("All you can eat.", Encoding.Default);
            bin.WriteBytes(ms.ToArray());
            bin.Close();
        }

        /// <summary>
        /// Deserializes info_replace from binary format.
        /// </summary>
        /// <param name="bin"></param>
        /// <returns></returns>
        private static MemoryStream BinaryInfoReplaceDeserialize(Stream bin)
        {
            uint magic = bin.ReadValueU32();
            if (magic != 0x4966426E)
                return null;
            bin.ReadByte();
            bin.ReadStringZ(Encoding.Default);

            byte[] data = bin.ReadBytes((int)(bin.Length - bin.Position));

            bin.Close();

            MemoryStream ms = new();

            PasswordDeriveBytes pdb = new PasswordDeriveBytes(infoBinPass, infoBinSalt);
            Aes aes = Aes.Create();
            aes.Key = pdb.GetBytes(aes.KeySize / 8);
            aes.IV = pdb.GetBytes(aes.BlockSize / 8);
            CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write);
            cs.Write(data, 0, data.Length);
            cs.Close();

            ms = new(ms.ToArray());

            int decompSize = ms.ReadValueS32();
            int compSize = ms.ReadValueS32();
            ulong decompHash = ms.ReadValueU64();
            byte[] compressed = ms.ReadBytes(compSize);
            ulong hashAll = ms.ReadValueU64();

            if (hashAll != CRC64.Hash(compressed, 0, compressed.Length))
                return null;

            byte[] decompressed = new byte[decompSize];
            LZ4Codec.Decode(compressed, decompressed);

            if (decompHash != CRC64.Hash(decompressed, 0, decompressed.Length))
                return null;

            ms = new(decompressed);

            Dictionary<short, string> strDict = new();

            uint stringsPos = ms.ReadValueU32();
            long pos = ms.Position;
            ms.Seek(pos + stringsPos - sizeof(uint), SeekOrigin.Begin);

            int strDictCount = ms.ReadValueS16();
            for (int j = 0; j < strDictCount; j++)
            {
                short strID = ms.ReadValueS16();
                string str = ms.ReadStringZ(Encoding.Default);
                strDict.Add(strID, str);
            }

            ms.Seek(pos, SeekOrigin.Begin);

            void ReadReplacerTree(MIXElement parent)
            {
                MIXElement node = new("invalid");
                byte objectName = ms.ReadValueU8();

                if (objectName == 0)
                {
                    node.Name = "template";
                    node.Add(new MIXAttribute("id", strDict[ms.ReadValueS16()]));

                    short attrs = ms.ReadValueS16();
                    for (int j = 0; j < attrs; j++)
                    {
                        string id = strDict[ms.ReadValueS16()];
                        string val = strDict[ms.ReadValueS16()];
                        node.Add(new MIXAttribute("templateValue" + id, val));
                    }
                }
                else
                {
                    if (objectName == 1) node.Name = "object";
                    else if (objectName == 2) node.Name = "field";
                    else if (objectName == 3) node.Name = "primaryKey";
                    else if (objectName == 4)
                    {
                        node.Name = "Replace";
                        node.Add(new MIXAttribute("RequiredFile", strDict[ms.ReadValueS16()]));

                        byte optionExists = ms.ReadValueU8();
                        if (optionExists == 1)
                        {
                            string optionName = strDict[ms.ReadValueS16()];
                            string optionVal = strDict[ms.ReadValueS16()];

                            node.Add(new MIXAttribute(optionName, optionVal));
                        }
                    }
                    else if (objectName == 5)
                    {
                        node.Name = strDict[ms.ReadValueS16()];
                        if (ms.ReadValueU8() == 1)
                            node.Add(new MIXAttribute("ID", strDict[ms.ReadValueS16()]));
                    }

                    if (objectName == 1 || objectName == 2 || objectName == 3)
                    {
                        byte val = ms.ReadValueU8();

                        if (val == 1)
                            node.Add(new MIXAttribute("name", strDict[ms.ReadValueS16()]));
                        else if (val == 2)
                            node.Add(new MIXAttribute("hash", strDict[ms.ReadValueS16()]));
                        else
                            node.Add(new MIXAttribute("hash", ms.ReadBytes(sizeof(uint)).Reverse().ToArray().ByteArrayToHexViaLookup32()));
                    }

                    /*if (objectName == 3)
                    {
                        int len = ms.ReadValueS32();
                        node.Value = ms.ReadBytes(len).ByteArrayToHexViaLookup32();
                    }*/

                    if (objectName == 2 || objectName == 3)
                    {
                        bool hasOpt = ms.ReadValueBoolean();
                        byte type = ms.ReadValueU8();
                        int len = ms.ReadValueS32();
                        byte[] bytes = ms.ReadBytes(len);

                        FieldType fieldType = FieldTypeConv.FromInt(type);

                        if (hasOpt)
                            node.Value = strDict[BitConverter.ToInt16(bytes)];
                        else if (type == 1)
                        {
                            node.Value = bytes.ByteArrayToHexViaLookup32();
                        }
                        else if (type == 16 || type == 23 || type == 24)
                        {
                            node.Value = strDict[BitConverter.ToInt16(bytes)];
                        }
                        else
                        {
                            object data = FieldTypeConv.Deserialize(fieldType, bytes, 0, len, out _);
                            if (data is float single)
                                node.Value = single.ToString(CultureInfo.InvariantCulture);
                            else if (data is Vector2 vec2)
                                node.Value = vec2.X.ToString(CultureInfo.InvariantCulture) + "," + vec2.Y.ToString(CultureInfo.InvariantCulture);
                            else if (data is Vector3 vec3)
                                node.Value = vec3.X.ToString(CultureInfo.InvariantCulture) + "," + vec3.Y.ToString(CultureInfo.InvariantCulture) + "," + vec3.Z.ToString(CultureInfo.InvariantCulture);
                            else if (data is Vector4 vec4)
                                node.Value = vec4.X.ToString(CultureInfo.InvariantCulture) + "," + vec4.Y.ToString(CultureInfo.InvariantCulture) + "," + vec4.Z.ToString(CultureInfo.InvariantCulture) + "," + vec4.W.ToString(CultureInfo.InvariantCulture);
                            else
                                node.Value = data.ToString();
                        }

                        node.Add(new MIXAttribute("type", FieldTypeConv.ToString(fieldType)));
                    }

                    ushort pack = ms.ReadValueU16();
                    byte makeParentDuplicate = (byte)(pack & 1);
                    byte removeParent = (byte)((pack >> 1) & 1);
                    byte contains = (byte)((pack >> 2) & 1);
                    //byte count = (byte)((pack >> 3) & 0xFF);
                    byte clearNodeBeforeInsert = (byte)((pack >> 3) & 1);
                    byte removeObject = (byte)((pack >> 4) & 1);
                    byte addNode = (byte)((pack >> 5) & 1);
                    byte ifZeroOrNull = (byte)((pack >> 6) & 1);
                    byte process = (byte)((pack >> 7) & 1);
                    byte makeObjectDuplicate = (byte)((pack >> 8) & 1);
                    byte reorder_object = (byte)((pack >> 9) & 1);
                    byte makeFieldDuplicate = (byte)((pack >> 10) & 1);
                    byte templateValue = (byte)((pack >> 11) & 1);

                    short count = ms.ReadValueS16();

                    if (makeParentDuplicate > 0)
                        node.Add(new MIXAttribute("makeParentDuplicate", makeParentDuplicate.ToString()));
                    if (removeParent > 0)
                        node.Add(new MIXAttribute("removeParent", removeParent.ToString()));
                    if (contains > 0)
                        node.Add(new MIXAttribute("contains", contains.ToString()));
                    if (count >= 0)
                        node.Add(new MIXAttribute("count", count.ToString()));
                    if (clearNodeBeforeInsert > 0)
                        node.Add(new MIXAttribute("clearNodeBeforeInsert", clearNodeBeforeInsert.ToString()));
                    if (removeObject > 0)
                        node.Add(new MIXAttribute("removeObject", removeObject.ToString()));
                    if (addNode > 0)
                        node.Add(new MIXAttribute("addNode", addNode.ToString()));
                    if (ifZeroOrNull > 0)
                        node.Add(new MIXAttribute("ifZeroOrNull", ifZeroOrNull.ToString()));
                    if (process > 0)
                        node.Add(new MIXAttribute("process", process.ToString()));

                    /*byte pack2 = ms.ReadValueU8();
                    byte makeObjectDuplicate = (byte)(pack2 & 1);
                    byte reorder_object = (byte)((pack2 >> 1) & 1);
                    byte makeFieldDuplicate = (byte)((pack2 >> 2) & 1);
                    byte templateValue = (byte)((pack2 >> 3) & 1);*/

                    if (makeObjectDuplicate > 0)
                    {
                        node.Add(new MIXAttribute("makeObjectDuplicate", makeObjectDuplicate.ToString()));
                        node.Add(new MIXAttribute("newHash", ms.ReadBytes(sizeof(uint)).Reverse().ToArray().ByteArrayToHexViaLookup32()));
                    }

                    if (reorder_object > 0)
                    {
                        node.Add(new MIXAttribute("reorder_object", ms.ReadBytes(sizeof(uint)).Reverse().ToArray().ByteArrayToHexViaLookup32()));
                        node.Add(new MIXAttribute("reorder_by", ms.ReadBytes(sizeof(uint)).Reverse().ToArray().ByteArrayToHexViaLookup32()));
                        node.Add(new MIXAttribute("reorder_type", strDict[ms.ReadValueS16()]));
                    }

                    if (makeFieldDuplicate > 0)
                    {
                        node.Add(new MIXAttribute("makeFieldDuplicate", makeFieldDuplicate.ToString()));
                        node.Add(new MIXAttribute("hash", ms.ReadBytes(sizeof(uint)).Reverse().ToArray().ByteArrayToHexViaLookup32()));
                        node.Add(new MIXAttribute("newHash", ms.ReadBytes(sizeof(uint)).Reverse().ToArray().ByteArrayToHexViaLookup32()));
                    }

                    if (templateValue > 0)
                        node.Add(new MIXAttribute("templateValue", strDict[ms.ReadValueS16()]));

                    string ModInstallerOption = strDict[ms.ReadValueS16()];
                    if (ModInstallerOption != "")
                        node.Add(new MIXAttribute("ModInstallerOption", ModInstallerOption));
                }

                short childs = ms.ReadValueS16();
                for (int i = 0; i < childs; i++)
                    ReadReplacerTree(node);

                parent.Add(node);
            }

            MIXElement root = new("PackageInfoReplace");

            if (ms.ReadByte() == 1)
            {
                byte[] reqVer = ms.ReadBytes(16);
                var guid = new Guid(reqVer);
                if (!infoRootVersions.Contains(guid.ToString().ToUpper()))
                    return null;
            }

            /*ulong reqVer = ms.ReadValueU32();
            if (reqVer != 0)
            {
                if (reqVer > intVer)
                    return null;
            }*/

            root.Add(new MIXElement("Name", ms.ReadStringZ(Encoding.Default)));
            root.Add(new MIXElement("Description", ms.ReadStringZ(Encoding.Default)));
            root.Add(new MIXElement("HeaderPicture1", ms.ReadStringZ(Encoding.Default)));
            root.Add(new MIXElement("HeaderPicture2", ms.ReadStringZ(Encoding.Default)));
            root.Add(new MIXElement("HeaderPicture3", ms.ReadStringZ(Encoding.Default)));
            root.Add(new MIXElement("Header1", ms.ReadStringZ(Encoding.Default)));
            root.Add(new MIXElement("Header2", ms.ReadStringZ(Encoding.Default)));
            root.Add(new MIXElement("Header3", ms.ReadStringZ(Encoding.Default)));
            root.Add(new MIXElement("Category", ms.ReadValueS32().ToString()));
            root.Add(new MIXElement("OwnCategory", ms.ReadStringZ(Encoding.Default)));
            root.Add(new MIXElement("Plus18", ms.ReadValueBoolean() ? "true" : "false"));
            root.Add(new MIXElement("DefaultInclude", ms.ReadValueBoolean() ? "true" : "false"));

            int Options = ms.ReadValueS32();
            if (Options > 0)
            {
                MIXElement OptionsX = new("Options");
                for (int i = 0; i < Options; i++)
                {
                    MIXElement OptionX = new("Option");
                    OptionX.Add(new MIXAttribute("ID", strDict[ms.ReadValueS16()]));
                    OptionX.Add(new MIXAttribute("name", strDict[ms.ReadValueS16()]));
                    short opts = ms.ReadValueS16();
                    for (int j = 0; j < opts; j++)
                    {
                        MIXElement OptX = new("option");
                        OptX.Add(new MIXAttribute("name", strDict[ms.ReadValueS16()]));
                        short valsC = ms.ReadValueS16();
                        for (int k = 0; k < valsC; k++)
                            OptX.Add(new MIXAttribute(strDict[ms.ReadValueS16()], strDict[ms.ReadValueS16()]));
                        OptionX.Add(OptX);
                    }
                    OptionsX.Add(OptionX);
                }
                root.Add(OptionsX);
            }

            int Dependencies = ms.ReadValueS32();
            if (Dependencies > 0)
            {
                MIXElement DependenciesX = new("Dependencies");
                for (int i = 0; i < Dependencies; i++)
                {
                    MIXElement DependencyX = new("Dependency");

                    string optID = strDict[ms.ReadValueS16()];
                    string optVal = strDict[ms.ReadValueS16()];
                    if (optID != "" && optVal != "")
                        DependencyX.Add(new MIXAttribute("Option" + optID, optVal));

                    DependencyX.Add(new MIXAttribute("Action", strDict[ms.ReadValueS16()]));
                    short pkgs = ms.ReadValueS16();
                    for (int j = 0; j < pkgs; j++)
                    {
                        DependencyX.Add(new MIXElement("Package", strDict[ms.ReadValueS16()]));
                    }
                    DependenciesX.Add(DependencyX);
                }
                root.Add(DependenciesX);
            }

            int OnlyOnes = ms.ReadValueS32();
            if (OnlyOnes > 0)
            {
                MIXElement OnlyOnesX = new("OnlyOnes");
                for (int i = 0; i < OnlyOnes; i++)
                {
                    OnlyOnesX.Add(new MIXElement("OnlyOne", strDict[ms.ReadValueS16()]));
                }
                root.Add(OnlyOnesX);
            }

            int CannotBeEnabledWith = ms.ReadValueS32();
            if (CannotBeEnabledWith > 0)
            {
                MIXElement CannotBeEnabledWithX = new("CannotBeEnabledWith");
                for (int i = 0; i < CannotBeEnabledWith; i++)
                {
                    CannotBeEnabledWithX.Add(new MIXElement("Package", strDict[ms.ReadValueS16()]));
                }
                root.Add(CannotBeEnabledWithX);
            }

            int Games = ms.ReadValueS32();
            if (Games > 0)
            {
                MIXElement GamesX = new("Games");
                for (int i = 0; i < Games; i++)
                {
                    GamesX.Add(new MIXElement("Game", strDict[ms.ReadValueS16()]));
                }
                root.Add(GamesX);
            }

            int Templates = ms.ReadValueS32();
            if (Templates > 0)
            {
                MIXElement TemplatesX = new("Templates");
                for (int i = 0; i < Templates; i++)
                {
                    ReadReplacerTree(TemplatesX);
                }
                root.Add(TemplatesX);
            }

            int Replaces = ms.ReadValueS32();
            if (Replaces > 0)
            {
                MIXElement ReplacesX = new("Replaces");
                for (int i = 0; i < Replaces; i++)
                {
                    ReadReplacerTree(ReplacesX);
                }
                root.Add(ReplacesX);
            }

            MIXDocument xDocument = new(new MIXDeclaration("1.0", "utf-8", "yes"));
            xDocument.AddRoot(root);

            MemoryStream output = new();
            xDocument.Save(output);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }

        /// <summary>
        /// Verify patch files by checking hash. In DAT file, hash is calculated only from last 100MB.
        /// </summary>
        /// <returns></returns>
        public int VerifyPatchFiles(List<string> datsToCheck = null)
        {
            Logging.Write("Verifying game files...");

            int possibleError = -1;
            enablePackHash = true;

            Logging.Write("Current path: " + FatPath);

            if (!FatPath.EndsWith(FCMainModifyFile + ".fat"))
            {
                Logging.Write("Current path doesn't end with " + FCMainModifyFile + ".fat. Cannot continue.");
                possibleError = 11;
                enablePackHash = false;
                return possibleError;
            }

            // verify write perms
            //   -remove from Pack
            //   -...
            // verify pc folder exist

            if (!Directory.Exists(FatPath.Replace(FCMainModifyFile + ".fat", "")))
            {
                Logging.Write("Game data folder doesn't exist.");
                possibleError = 13;
                enablePackHash = false;
                return possibleError;
            }

            if (!WritePermissionA())
            {
                possibleError = 12;
                enablePackHash = false;
                return possibleError;
            }




            string currentFatFile = FatPath;
            string currentDatFile = currentFatFile.Replace(".fat", ".dat");

            // temp fix for FC6
            if (CurrentGame == GameType.FarCry6)
            {
                // fix, some user had only one file which caused error
                if (currentFatFile.EndsWith(FCMainModifyFile + ".fat"))
                {
                    if (!File.Exists(currentFatFile) && File.Exists(currentDatFile))
                        File.Delete(currentDatFile);

                    if (File.Exists(currentFatFile) && !File.Exists(currentDatFile))
                        File.Delete(currentFatFile);
                }

                if (!File.Exists(currentFatFile) && !File.Exists(currentDatFile) && currentFatFile.EndsWith(FCMainModifyFile + ".fat"))
                {
                    /*byte[] bytes = new byte[]
                    {
                        0x44, 0x2f, 0x15, 0x43, 0x57, 0xfc, 0x6f, 0xc1, 0xaa, 0x2e, 0x0f, 0x57, 0x4c, 0x7f, 0x40, 0x54,
                        0x60, 0xed, 0xf5, 0xbd, 0x98, 0x20, 0x4e, 0x9b, 0x4c, 0x78, 0x1a, 0x98, 0x2e, 0x8e, 0x1b, 0x41
                    };*/

                    Logging.Write("FC6 patch files don't exist, creating...");

                    File.WriteAllBytes(currentDatFile, new byte[] { });

                    byte[] bytes = new byte[]
                    {
                                0x32, 0x54, 0x41, 0x46, 0x0B, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
                                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
                    };

                    File.WriteAllBytes(currentFatFile, bytes);
                }
            }




            if (possibleError != -1 && possibleError != 100)
            {
                enablePackHash = false;
                CreateGameHashes();
                return possibleError;
            }



            Logging.Write("Verifying game files completed.");



            ListGameFatFiles();


            if (possibleError == -1 || possibleError == 100)
                FC4PatchFix(true);


            if (possibleError > 0 /*&& possibleError != 11 && possibleError != 12 && possibleError != 100*/)
                CreateGameHashes();



            GC.Collect();


            return possibleError;
        }

        /// <summary>
        /// Fix for FC4 patch_chn files which can cause problems with mods installing.
        /// This function rename patch_chn.dat, patch_chn.fat files to patch_chn.dat.bak, patch_chn.fat.bak
        /// </summary>
        /// <param name="bak">If true, then files will renamed as backup. False will restore them.</param>
        public void FC4PatchFix(bool bak)
        {
            if (CurrentGame != GameType.FarCry4)
                return;

            string patch_chn_fat = FatPath;
            string patch_chn_dat = FatPath.Replace(".fat", ".dat");

            patch_chn_fat = patch_chn_fat.Replace("patch_hd", "patch_chn");
            patch_chn_dat = patch_chn_dat.Replace("patch_hd", "patch_chn");

            if (bak)
            {
                if (File.Exists(patch_chn_fat) && File.Exists(patch_chn_dat))
                {
                    File.Move(patch_chn_fat, patch_chn_fat + ".bak", true);
                    File.Move(patch_chn_dat, patch_chn_dat + ".bak", true);
                }
            }
            else
            {
                if (File.Exists(patch_chn_fat + ".bak") && File.Exists(patch_chn_dat + ".bak") && !File.Exists(patch_chn_fat) && !File.Exists(patch_chn_dat))
                {
                    File.Move(patch_chn_fat + ".bak", patch_chn_fat);
                    File.Move(patch_chn_dat + ".bak", patch_chn_dat);
                }
            }
        }

        /// <summary>
        /// Shows a message box if patch files aren't writable.
        /// </summary>
        /// <returns>true if can write</returns>
        public bool WritePermissionA()
        {
            try
            {
                string dllPath = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "") + "bin" + DS + FCExe; // just for sure

                if (File.Exists(dllPath))
                {
                    var e = new FileStream(dllPath, FileMode.Open, FileAccess.ReadWrite);
                    e.Close();

                    File.Move(dllPath, dllPath + "test");
                    File.Move(dllPath + "test", dllPath);
                }
            }
            catch (Exception ex)
            {
                Logging.Write("Patch files aren't writable! Low permissions!" + devNote + ex.ToString());

                return false;
            }

            try
            {
                string testPath = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "") + "test.bin";

                if (File.Exists(testPath))
                    File.Delete(testPath);

                FileStream bin = new(testPath, FileMode.CreateNew);
                bin.WriteByte(0);
                bin.Close();

                if (File.Exists(testPath))
                    File.Delete(testPath);
            }
            catch (Exception ex)
            {
                Logging.Write("Patch files aren't writable! Low permissions!" + devNote + ex.ToString());

                return false;
            }

            string datPath = FatPath.Replace(".fat", ".dat");

            if (File.Exists(FatPath) && File.Exists(datPath) && FatPath.EndsWith(FCMainModifyFile + ".fat"))
            {
                try
                {
                    //File.Open(sharedFunctions.FatPath, FileMode.Open, FileAccess.ReadWrite).Dispose();

                    var t = new FileStream(FatPath, FileMode.Open, FileAccess.ReadWrite);
                    t.Close();

                    var s = new FileStream(datPath, FileMode.Open, FileAccess.ReadWrite);
                    s.Close();

                    File.Move(FatPath, FatPath + "test");
                    File.Move(FatPath + "test", FatPath);

                    File.Move(datPath, datPath + "test");
                    File.Move(datPath + "test", datPath);

                    if (File.Exists(FatPath + fatBakExt))
                    {
                        string bak = FatPath + fatBakExt;
                        File.Move(bak, bak + "test");
                        File.Move(bak + "test", bak);
                    }

                    /*string HDFat = FatPath.Replace("\\" + FCMainModifyFile + ".fat", "") + HDFileName;
                    string HDDat = HDFat.Replace(".fat", ".dat");

                    if (File.Exists(HDFat) && File.Exists(HDDat))
                    {
                        File.Move(HDFat, HDFat + "test");
                        File.Move(HDFat + "test", HDFat);

                        File.Move(HDDat, HDDat + "test");
                        File.Move(HDDat + "test", HDDat);
                    }*/

                    string testFile = FatPath.Replace(FCMainModifyFile + ".fat", "") + "testFile";
                    File.WriteAllText(testFile, "test");
                    File.Delete(testFile);
                }
                catch (Exception ex)
                {
                    Logging.Write("Patch files aren't writable! Low permissions!" + devNote + ex.ToString());

                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Get list of DAT files which will be affected by installation. Same code is inside Pack function.
        /// </summary>
        /// <returns>List of DAT files</returns>
        public List<string> GetDATEditList()
        {
            List<string> outDats = new();

            VerifySelectedPackages();

            if (!EnablePack)
                return outDats;

            foreach (Package package in Packages)
            {
                if (package.Include)
                {
                    if (package.Files != null)
                    {
                        foreach (PackageFile packageFile in package.Files)
                        {
                            if (package.OptionForFileExist && packageFile.OptionVal != null)
                                if (!package.OptionConditions(packageFile.OptionID, packageFile.OptionVal, packageFile.OptionValIndx))
                                    continue;

                            if (packageFile.External)
                            {
                                continue;
                            }

                            foreach (string tdf in packageFile.ToDatFile)
                                if (!outDats.Contains(tdf) && tdf != externalOutDat) outDats.Add(tdf);
                        }
                    }
                }
            }

            return outDats;
        }

        /// <summary>
        /// Main function of packing.
        /// </summary>
        /// <param name="packCredits"></param>
        /// <param name="tempDir"></param>
        /// <returns></returns>
        public int Pack(bool packCredits)
        {
            int returnVal = -1;

            VerifySelectedPackages();

            Logging.Write("Packing...");

            if (!EnablePack)
            {
                Logging.Write("There are some collisions in packages.");
                returnVal = 1;
                return returnVal;
            }

            List<string> outDats = new();

            string currentFatFile = "";
            string currentFatSkipPack = "";
            FileStream currentOutputDat = null;

            Stopwatch _stopwatch = new Stopwatch();
            _stopwatch.Restart();

            try
            {
                /*IEnumerable<Package> withOptions = Packages.Where(p => p.Options != null);
                foreach (Package wo in withOptions)
                    foreach (Package cp in Packages)
                        if (cp.ID != wo.ID && cp.Internal_LoadData.FileName == wo.Internal_LoadData.FileName)
                            cp.Options = wo.Options;

                IEnumerable<Package> withComputeData = Packages.Where(p => p.ComputeDatas != null);
                foreach (Package wo in withComputeData)
                    foreach (Package cp in Packages)
                        if (cp.ID != wo.ID && cp.Internal_LoadData.FileName == wo.Internal_LoadData.FileName)
                            cp.ComputeDatas = wo.ComputeDatas;*/

                List<PackageFile> filesToPack = new();
                List<PackageFile> extFilesToPack = new();
                //Dictionary<string, Dictionary<string, List<string>>> packagesFilesOption = new();
                //Dictionary<string, Dictionary<string, DiceRoll>> packagesFilesDiceRoll = new();

                foreach (Package package in Packages)
                {
                    if (package.Include)
                    {
                        package.RollDice();

                        if (package.Files != null)
                        {
                            foreach (PackageFile packageFile in package.Files)
                            {
                                if (package.OptionForFileExist && packageFile.OptionVal != null) // double check required, bcs of 'not equals' below
                                    if (!package.OptionConditions(packageFile.OptionID, packageFile.OptionVal, packageFile.OptionValIndx))
                                        continue;
                                //if (packageFile.OptionVal != package.GetSelectedOptionValue(packageFile.OptionID))
                                //continue;

                                if (packageFile.External)
                                {
                                    extFilesToPack.Add(packageFile);
                                    continue;
                                }

                                foreach (string tdf in packageFile.ToDatFile)
                                    if (!outDats.Contains(tdf) && tdf != externalOutDat) outDats.Add(tdf);

                                //string pkgTarget = package.ReplaceAllVariables(packageFile.Target, false, true);

                                // compare ToDatFile
                                //   -if same, then remove old, add new
                                //   -if not same, remove from old same ToDatFile

                                if (packageFile.Overwrite)
                                {
                                    List<PackageFile> toRem = new();
                                    foreach (var pf in filesToPack)
                                    {
                                        if (pf.Target == packageFile.Target)
                                        {
                                            var same = packageFile.ToDatFile.ContainsFromList(pf.ToDatFile, true);
                                            if (same)
                                            {
                                                toRem.Add(pf);
                                            }
                                            else
                                            {
                                                var svs = packageFile.ToDatFile.SameValues(pf.ToDatFile);
                                                if (svs.Any())
                                                    foreach (var sv in svs)
                                                        pf.ToDatFile.RemoveAll(a => a == sv);
                                            }
                                        }
                                    }
                                    foreach (var tR in toRem)
                                        filesToPack.Remove(tR);
                                }

                                List<string> toDatRem = new();
                                bool add = true;
                                foreach (var pf in filesToPack)
                                {
                                    if (pf.Overwrite && pf.Target == packageFile.Target)
                                    {
                                        var same = packageFile.ToDatFile.ContainsFromList(pf.ToDatFile, true);
                                        if (same)
                                        {
                                            add = false;
                                        }
                                        else
                                        {
                                            var svs = packageFile.ToDatFile.SameValues(pf.ToDatFile);
                                            if (svs.Any())
                                                toDatRem.AddRange(svs);
                                        }
                                    }
                                }

                                //bool add = !filesToPack.Where(a => a.Target == pkgTarget && a.Overwrite).Any();
                                if (add)
                                {
                                    //packageFile.Internal_PackageFileName = package.Filename;
                                    var nf = packageFile.MakeCopy(package, CurrentGame);
                                    filesToPack.Add(nf);

                                    if (toDatRem.Any())
                                        foreach (var tR in toDatRem)
                                            nf.ToDatFile.Remove(tR);

                                    /*if (package.Options != null)
                                    {
                                        if (!packagesFilesOption.ContainsKey(pkgTarget)) // due to Pair which has defined different option and has same target
                                        {
                                            Dictionary<string, List<string>> opts = new();
                                            foreach (PackageOption po in package.Options)
                                            {
                                                opts.Add(po.OptionID, po.OptionValues[po.OptionSelected]);
                                            }
                                            packagesFilesOption.Add(pkgTarget, opts);
                                        }
                                    }*/

                                    /*if (package.Dice != null && package.Dice.Any())
                                    {
                                        if (!packagesFilesDiceRoll.ContainsKey(pkgTarget))
                                            packagesFilesDiceRoll.Add(pkgTarget, package.Dice);
                                    }*/
                                }
                            }
                        }
                    }
                }

                /*IEnumerable<Package> withDice = Packages.Where(p => p.Dice != null && p.Dice.Any());
                foreach (Package wd in withDice)
                    foreach (Package cp in Packages)
                        if (cp.ID != wd.ID && cp.Internal_LoadData.FileName == wd.Internal_LoadData.FileName)
                            cp.Dice = wd.Dice;*/

                if (fatFilesToGet.Count == 0 && packCredits)
                    fatFilesToGet.Add(creditsFile);

                foreach (string fatFileToGet in fatFilesToGet)
                {
                    Logging.Write("Creating pseudo pkg file " + fatFileToGet);

                    ulong hash = Helpers.FileNameToHash(fatFileToGet, CurrentGame);

                    string fromFatFile = fatFilesPerFile.Where(a => a.Value.Contains(hash)).FirstOrDefault().Key.Replace('\\', DS).Replace('/', DS);

                    PackageLoadData data = new
                    (
                        FileName: "",
                        ParentObject: "",
                        IsStream: false,
                        StreamOffset: 0,
                        StreamSize: 0
                    );

                    Package pkg = new(data);

                    PackageFile pf = new();
                    pf.Internal_ParentPackage = pkg;
                    //pf.Internal_LoadData = data;
                    pf.Prepacked = false;
                    pf.Source = fatFileToGet;
                    pf.SetTarget(fatFileToGet, CurrentGame);
                    pf.FromDatFile = fromFatFile;
                    pf.ToDatFile = new() { FCMainModifyFile + ".fat" }; // replacers will be always packed to patch, can be changed in future
                    filesToPack.Add(pf);

                    foreach (string tdf in pf.ToDatFile)
                        if (!outDats.Contains(tdf)) outDats.Add(tdf);
                }

                // =============================================================================================================

                InstalledPackagesOps(1);
                InstallStateOp(2);

                var tasksOuter = new List<Task>();








                tasksOuter.Add(Task.Factory.StartNew(() =>
                {
                    foreach (string toDatFile in outDats)
                    {
                        Logging.Write("THREAD 1 - Starting to pack to " + toDatFile);

                        currentFatFile = FatPath.Replace(FCMainModifyFile + ".fat", "") + toDatFile;
                        string currentDatFile = currentFatFile.Replace(".fat", ".dat");
                        string currentFatBak = currentFatFile + fatBakExt;
                        currentFatSkipPack = currentFatFile + ".skippack" + fatBakExt;

                        if (!File.Exists(currentFatFile) || !File.Exists(currentDatFile))
                        {
                            Logging.Write("THREAD 1 - File " + toDatFile + " doesn't exist, skipping...");
                            continue;
                        }

                        // *****************************************************************************************

                        if (!File.Exists(currentFatBak))
                        {
                            CreateRtroBak(currentDatFile, currentFatFile, currentFatBak);
                        }

                        ConcurrentDictionary<ulong, FatEntry> Entries = null;
                        List<string> skipPackFiles = new();
                        long datLength = 0;
                        bool skipPackExists = true;

                        (Entries, skipPackFiles) = CreateSkipPack(1, currentFatSkipPack, ref datLength, filesToPack);

                        if (Entries == null)
                        {
                            Entries = GetFatEntriesC(currentFatBak, true, out datLength);
                            skipPackExists = false;
                            skipPackFiles = new();
                        }

                        // *****************************************************************************************

                        currentOutputDat = File.Open(currentDatFile, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);

                        if (skipPackExists)
                        {
                            Logging.Write("THREAD 1 - SkipPack for " + toDatFile + " exists.");
                            currentOutputDat.Seek(datLength, SeekOrigin.Begin);
                            currentOutputDat.SetLength(datLength);
                        }
                        else
                        {
                            Logging.Write("THREAD 1 - SkipPack for " + toDatFile + " doesn't exist.");
                            long _a = 0;
                            CreateSkipPack(2, currentFatSkipPack, ref _a);

                            currentOutputDat.Seek(datLength, SeekOrigin.Begin);
                            currentOutputDat.SetLength(datLength);
                            currentOutputDat.Seek(currentOutputDat.Position.Align(16), SeekOrigin.Begin);
                            currentOutputDat.Write(datFileSpacer, 0, datFileSpacer.Length);
                            currentOutputDat.Seek(currentOutputDat.Position.Align(16), SeekOrigin.Begin);
                            datLength = currentOutputDat.Position;
                        }

                        List<PackageFile> skipPack = new();

                        for (int a = 0; a < filesToPack.Count; a++)
                        {
                            if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                            {
                                returnVal = 0;
                                return;
                            }

                            string pfName = filesToPack[a].Internal_ParentPackage.Internal_LoadData.ParentObject + filesToPack[a].Internal_ParentPackage.Internal_LoadData.FileName + filesToPack[a].Source;

                            if (filesToPack[a].Prepacked && filesToPack[a].ToDatFile.Contains(toDatFile))
                            {
                                if (!skipPackFiles.Contains(pfName))
                                    PackPrepackedFile(filesToPack[a], currentOutputDat, Entries);
                                skipPack.Add(filesToPack[a]);
                            }
                        }

                        if (skipPack.Count > 0)
                        {
                            long pos = datLength = currentOutputDat.Position;

                            Logging.Write("THREAD 1 - Creating SkipPack for " + toDatFile + ".");
                            CreateSkipPack(0, currentFatSkipPack, ref pos, skipPack, Entries);
                        }

                        // *****************************************************************************************

                        ConcurrentDictionary<ulong, byte[]> outputFiles = new ConcurrentDictionary<ulong, byte[]>();

                        currentOutputDat.Seek(datLength, SeekOrigin.Begin);

                        var tasksMain = new List<Task>();
                        tasksMain.Add(Task.Factory.StartNew(() =>
                        {
                            // *****************************************************************************************
                            // process only replace files
                            // *****************************************************************************************

                            void ProcessPkgFile(PackageFile fileToPack)
                            {
                                if (!fileToPack.Prepacked && replacerEngine.ReplacePackage_HasReplaces(fileToPack.Target, Packages) && fileToPack.ToDatFile.Contains(toDatFile))
                                {
                                    Logging.Write("THREAD 1 - SUBTHREAD 1 - " + fileToPack.Source + " has replace packages...");

                                    if (!Entries.TryGetValue(fileToPack.TargetHash, out FatEntry entry))
                                    {
                                        entry = new FatEntry
                                        {
                                            NameHash = fileToPack.TargetHash
                                        };
                                    }

                                    byte[] bytes = GetFile(fileToPack, Entries);

                                    if (bytes.Length > 0)
                                    {
                                        Logging.Write("THREAD 1 - SUBTHREAD 1 - Getting file " + fileToPack.Source + "...");

                                        //if (fileToPack.Source == "databases\\generic\\inventorypack.ndb")
                                        //    File.WriteAllBytes("a.bin", bytes);

                                        bytes = replacerEngine.ReplacePackage_ProccessOnFile(fileToPack.Target, bytes, Packages);

                                        entry.CompressionScheme = CompressionScheme.None;
                                        entry.UncompressedSize = (CurrentGame == GameType.FarCry2 || CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal) ? 0 : (uint)bytes.Length;
                                        entry.CompressedSize = (uint)bytes.Length;

                                        //entry.Offset = outputDat.Position; pozdeji pri primem zapisovani do dat souboru
                                        Entries[entry.NameHash] = entry;

                                        outputFiles[entry.NameHash] = bytes;

                                        Logging.Write("THREAD 1 - SUBTHREAD 1 - Wrote file " + fileToPack.Source + " >>> " + fileToPack.Target);
                                    }
                                    else
                                        Logging.Write("THREAD 1 - SUBTHREAD 1 - File " + fileToPack.Source + " was not found in a3 package.");
                                }
                            }

                            var tasks = new List<Task>();

                            PackageFile pkgFileNomad = filesToPack.Where(a => a.Target == nomadPath).SingleOrDefault();
                            if (pkgFileNomad != null)
                            {
                                tasks.Add(Task.Factory.StartNew(() =>
                                {
                                    ProcessPkgFile(pkgFileNomad);
                                }, TaskCreationOptions.LongRunning));
                            }

                            var cq = new ConcurrentQueue<PackageFile>(filesToPack.Where(a => a.Target != nomadPath));

                            //Parallel.For(0, filesToPack.Count, new ParallelOptions { MaxDegreeOfParallelism = 12 }, a =>
                            for (int a = 0; a < multithreadPacking; a++) tasks.Add(Task.Factory.StartNew(() =>
                            {
                                PackageFile fileToPack;
                                while (!cancelPacking && cq.TryDequeue(out fileToPack)) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                                    ProcessPkgFile(fileToPack);
                            }, TaskCreationOptions.LongRunning));

                            Task.WaitAll(tasks.ToArray());

                        }, TaskCreationOptions.LongRunning));

                        tasksMain.Add(Task.Factory.StartNew(() =>
                        {
                            // *****************************************************************************************
                            // write only non replace files
                            // *****************************************************************************************

                            for (int a = 0; a < filesToPack.Count; a++)
                            {
                                if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                                {
                                    returnVal = 0;
                                    return;
                                }

                                if (!filesToPack[a].Prepacked && !replacerEngine.ReplacePackage_HasReplaces(filesToPack[a].Target, Packages) && filesToPack[a].ToDatFile.Contains(toDatFile))
                                {
                                    if (!Entries.TryGetValue(filesToPack[a].TargetHash, out FatEntry entry))
                                    {
                                        entry = new FatEntry
                                        {
                                            NameHash = filesToPack[a].TargetHash
                                        };
                                    }

                                    byte[] bytes = GetFile(filesToPack[a], Entries);

                                    if (bytes.Length > 0)
                                    {
                                        Logging.Write("THREAD 1 - SUBTHREAD 2 - Getting file " + filesToPack[a].Source + "...");

                                        bool binReplChecks(string orig, ref string nw)
                                        {
                                            int lenC = orig.Length - nw.Length;

                                            if (lenC > 0)
                                                for (int i = 0; i < lenC; i++)
                                                    nw += " ";

                                            if (lenC < 0)
                                            {
                                                Logging.Write("THREAD 1 - SUBTHREAD 2 - Binary replace in file " + filesToPack[a].Source + " failed - replacing value is bigger than source, this can cause damaging of binary file.");
                                                return false;
                                            }

                                            return true;
                                        }

                                        if (
                                            !filesToPack[a].Target.EndsWith(".xbt") &&
                                            !filesToPack[a].Target.EndsWith(".xbg") &&
                                            !filesToPack[a].Target.EndsWith(".wem")
                                        )
                                        {
                                            if (filesToPack[a].Internal_ParentPackage.Options != null)
                                            {
                                                foreach (var opts in filesToPack[a].Internal_ParentPackage.Options)
                                                {
                                                    for (int i = opts.OptionValues[opts.OptionSelected].Count - 1; i >= 0; i--)
                                                    {
                                                        string optVarName = optionReplaceVar + (opts.OptionID != "0" ? opts.OptionID + "**" : "") + (i > 0 ? i.ToString() + "**" : "");
                                                        string replVal = opts.OptionValues[opts.OptionSelected][i];

                                                        if (!binReplChecks(optVarName, ref replVal))
                                                            continue;

                                                        byte[] replValBin = Encoding.ASCII.GetBytes(replVal);
                                                        BoyerMoore bm = new(Encoding.ASCII.GetBytes(optVarName));
                                                        List<int> poses = bm.SearchAll(bytes);
                                                        for (int j = 0; j < poses.Count; j++)
                                                            for (int k = 0; k < replValBin.Length; k++)
                                                                bytes[poses[j] + k] = replValBin[k];

                                                        //bytes = Helpers.ReplaceBytes(bytes, Encoding.ASCII.GetBytes(optVarName), Encoding.ASCII.GetBytes(replVal), 10);
                                                    }
                                                }
                                            }
                                            if (filesToPack[a].Internal_ParentPackage.Dice != null)
                                            {
                                                foreach (var opts in filesToPack[a].Internal_ParentPackage.Dice)
                                                {
                                                    string optVarName = optionReplaceVar + "DiceRollID**" + opts.Key + "**";
                                                    string replVal = opts.Value.Selected.ToString();

                                                    if (!binReplChecks(optVarName, ref replVal))
                                                        continue;

                                                    byte[] replValBin = Encoding.ASCII.GetBytes(replVal);
                                                    BoyerMoore bm = new(Encoding.ASCII.GetBytes(optVarName));
                                                    List<int> poses = bm.SearchAll(bytes);
                                                    for (int j = 0; j < poses.Count; j++)
                                                        for (int k = 0; k < replValBin.Length; k++)
                                                            bytes[poses[j] + k] = replValBin[k];

                                                    //bytes = Helpers.ReplaceBytes(bytes, Encoding.ASCII.GetBytes(optVarName), Encoding.ASCII.GetBytes(replVal), 10);
                                                    //File.WriteAllBytes("a_"+ opts.Key + ".txt", bytes);
                                                }
                                            }
                                            if (filesToPack[a].Internal_ParentPackage.ComputeDatas != null)
                                            {
                                                foreach (var opts in filesToPack[a].Internal_ParentPackage.ComputeDatas)
                                                {
                                                    string optVarName = optionReplaceVar + "ComputeDataID**" + opts.Key + "**";
                                                    string replVal = opts.Value.ComputedData;

                                                    if (!binReplChecks(optVarName, ref replVal))
                                                        continue;

                                                    byte[] replValBin = Encoding.ASCII.GetBytes(replVal);
                                                    BoyerMoore bm = new(Encoding.ASCII.GetBytes(optVarName));
                                                    List<int> poses = bm.SearchAll(bytes);
                                                    for (int j = 0; j < poses.Count; j++)
                                                        for (int k = 0; k < replValBin.Length; k++)
                                                            bytes[poses[j] + k] = replValBin[k];

                                                    //bytes = Helpers.ReplaceBytes(bytes, Encoding.ASCII.GetBytes(optVarName), Encoding.ASCII.GetBytes(replVal), 10);
                                                    //File.WriteAllBytes("a_"+ opts.Key + ".txt", bytes);
                                                }
                                            }
                                        }

                                        /*if (packagesFilesOption.TryGetValue(filesToPack[a].Target, out Dictionary<string, List<string>> value))
                                        {
                                            var entFile = value;
                                            foreach (var opts in entFile)
                                            {
                                                for (int i = opts.Value.Count - 1; i >= 0; i--)
                                                {
                                                    string optVarName = optionReplaceVar + (opts.Key != "0" ? opts.Key + "**" : "") + (i > 0 ? i.ToString() + "**" : "");
                                                    string replVal = opts.Value[i];

                                                    if (!binReplChecks(optVarName, ref replVal))
                                                        continue;

                                                    bytes = Helpers.ReplaceBytes(bytes, Encoding.ASCII.GetBytes(optVarName), Encoding.ASCII.GetBytes(replVal), 10);
                                                }
                                            }
                                        }*/
                                        /*if (packagesFilesDiceRoll.TryGetValue(filesToPack[a].Target, out Dictionary<string, DiceRoll> value2))
                                        {
                                            var entFile = value2;
                                            foreach (var opts in entFile)
                                            {
                                                string optVarName = optionReplaceVar + "DiceRollID**" + opts.Key + "**";
                                                string replVal = opts.Value.Selected.ToString();

                                                if (!binReplChecks(optVarName, ref replVal))
                                                    continue;

                                                bytes = Helpers.ReplaceBytes(bytes, Encoding.ASCII.GetBytes(optVarName), Encoding.ASCII.GetBytes(replVal), 10);
                                                //File.WriteAllBytes("a_"+ opts.Key + ".txt", bytes);
                                            }
                                        }*/
                                        //File.WriteAllBytes("a_"+Path.GetFileNameWithoutExtension(filesToPack[a].Target) +".txt", bytes);

                                        entry.CompressionScheme = CompressionScheme.None;
                                        entry.UncompressedSize = (CurrentGame == GameType.FarCry2 || CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal) ? 0 : (uint)bytes.Length;
                                        entry.CompressedSize = (uint)bytes.Length;

                                        entry.Offset = currentOutputDat.Position;
                                        Entries[entry.NameHash] = entry;

                                        currentOutputDat.Write(bytes, 0, bytes.Length);
                                        currentOutputDat.Seek(currentOutputDat.Position.Align(16), SeekOrigin.Begin);

                                        Logging.Write("THREAD 1 - SUBTHREAD 2 - Wrote file " + filesToPack[a].Source + " >>> " + filesToPack[a].Target);
                                    }
                                    else
                                        Logging.Write("THREAD 1 - SUBTHREAD 2 - File " + filesToPack[a].Source + " was not found in a3 package.");
                                }
                            }

                            // virtual packages
                            foreach (var file in VirtualPackages.AddFilesToPack(CurrentGame))
                            {
                                var entry = new FatEntry();
                                entry.NameHash = Helpers.FileNameToHash(file.Key, CurrentGame);
                                entry.CompressionScheme = CompressionScheme.None;
                                entry.UncompressedSize = (CurrentGame == GameType.FarCry2 || CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4 || CurrentGame == GameType.FarCryPrimal) ? 0 : (uint)file.Value.Length;
                                entry.CompressedSize = (uint)file.Value.Length;
                                entry.Offset = currentOutputDat.Position;
                                Entries[entry.NameHash] = entry;

                                currentOutputDat.Write(file.Value, 0, file.Value.Length);
                                currentOutputDat.Seek(currentOutputDat.Position.Align(16), SeekOrigin.Begin);
                            }

                            // *****************************************************************************************
                            // write credits to patch
                            // *****************************************************************************************

                            if (packCredits && toDatFile == FCMainModifyFile + ".fat" && CurrentGame != GameType.FarCry2)
                            {
                                Logging.Write("THREAD 1 - Creating credits...");

                                Entries.TryGetValue(CRC64.Hash(creditsFile), out FatEntry origCredits);

                                FatEntry credits = CreateCredits(currentOutputDat, origCredits);
                                Entries[credits.NameHash] = credits;

                                Logging.Write("THREAD 1 - Writting credits completed...");
                            }
                        }, TaskCreationOptions.LongRunning));

                        Task.WaitAll(tasksMain.ToArray());

                        // *****************************************************************************************

                        if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                        {
                            currentOutputDat.Flush();
                            currentOutputDat.Close();

                            long _a = 0;
                            CreateSkipPack(2, currentFatSkipPack, ref _a);

                            Logging.Write("THREAD 1 - User cancelled packing.");

                            returnVal = 0;
                            return;
                        }

                        // *****************************************************************************************
                        // write bytes from parallel list to dat
                        // *****************************************************************************************

                        foreach (KeyValuePair<ulong, byte[]> outputFile in outputFiles)
                        {
                            FatEntry fatEntry = Entries[outputFile.Key];
                            fatEntry.Offset = currentOutputDat.Position;
                            Entries[outputFile.Key] = fatEntry;

                            currentOutputDat.Write(outputFile.Value, 0, outputFile.Value.Length);
                            currentOutputDat.Seek(currentOutputDat.Position.Align(16), SeekOrigin.Begin);
                        }

                        // close dats
                        currentOutputDat.Flush();
                        currentOutputDat.Close();

                        // write to new fat file
                        CreateNewFat(currentFatFile, null, Entries);

                        if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                        {
                            long _a = 0;
                            CreateSkipPack(2, currentFatSkipPack, ref _a);

                            Logging.Write("THREAD 1 - User cancelled packing.");

                            returnVal = 0;
                            return;
                        }
                    }
                }, TaskCreationOptions.LongRunning));






                tasksOuter.Add(Task.Factory.StartNew(() =>
                {
                    // *****************************************************************************************
                    // binary replace
                    // *****************************************************************************************

                    List<string> extFiles = new();

                    RestoreBinaryBackup(1);
                    List<string> binaryReplaced = new();

                    string gmPath = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "");

                    Dictionary<string, List<BinaryReplace>> binRepls = new();
                    foreach (Package package in Packages)
                    {
                        if (package.IsBinaryPackage)
                            if (package.Include)
                                if (package.BinaryReplaces.Any())
                                    foreach (BinaryReplace binaryReplace in package.BinaryReplaces)
                                    {
                                        if (package.OptionForFileExist && binaryReplace.OptionVal != null) // double check required, bcs of 'not equals' below
                                            if (!package.OptionConditions(binaryReplace.OptionID, binaryReplace.OptionVal, binaryReplace.OptionValIndx))
                                                continue;

                                        foreach (KeyValuePair<string, bool> file in binaryReplace.Files)
                                        {
                                            string binFile = gmPath + file.Key;
                                            if (File.Exists(binFile))
                                            {
                                                if (binRepls.ContainsKey(binFile))
                                                    binRepls[binFile].Add(binaryReplace);
                                                else
                                                {
                                                    binRepls.Add(binFile, new() { binaryReplace });
                                                }
                                            }
                                        }
                                    }
                    }

                    foreach (var binRepl in binRepls)
                    {
                        if (!File.Exists(binRepl.Key + fatBakExt))
                        {
                            BinaryFileBak(0, binRepl.Key);
                        }

                        byte[] bytes = File.ReadAllBytes(binRepl.Key);

                        Stream stream = File.Open(binRepl.Key, FileMode.Open);

                        foreach (var binReplDta in binRepl.Value)
                        {
                            //int[] poses = Helpers.SearchBytesMultiple(bytes, binReplDta.Find);
                            BoyerMoore a = new(binReplDta.Find);
                            List<int> poses = a.SearchAll(bytes);

                            for (int i = 0; i < poses.Count; i++)
                            {
                                if (binReplDta.WhichOccurence.Count > 0 && !binReplDta.WhichOccurence.Contains(i))
                                    continue;

                                stream.Position = poses[i];
                                stream.Write(binReplDta.Replace, 0, binReplDta.Replace.Length);
                            }
                        }

                        stream.Close();
                        stream.Dispose();

                        bytes = Array.Empty<byte>();

                        if (!binaryReplaced.Contains(binRepl.Key))
                            binaryReplaced.Add(binRepl.Key);

                        Logging.Write("THREAD 2 - Binary replace " + binRepl.Key + " was successfull.");

                        if (!extFiles.Contains(binRepl.Key.Replace(gmPath, "")))
                            extFiles.Add(binRepl.Key.Replace(gmPath, ""));
                    }

                    foreach (Package package in Packages)
                    {
                        if (package.IsBinaryPackage)
                            if (package.Include)
                                if (package.RsrcReplaces.Any())
                                    foreach (RsrcReplace rsrcReplace in package.RsrcReplaces)
                                    {
                                        if (package.OptionForFileExist && rsrcReplace.OptionVal != null) // double check required, bcs of 'not equals' below
                                            if (!package.OptionConditions(rsrcReplace.OptionID, rsrcReplace.OptionVal, rsrcReplace.OptionValIndx))
                                                continue;

                                        foreach (KeyValuePair<string, bool> file in rsrcReplace.Files)
                                        {
                                            string binFile = gmPath + file.Key;
                                            if (File.Exists(binFile))
                                            {
                                                if (!File.Exists(binFile + fatBakExt))
                                                {
                                                    BinaryFileBak(0, binFile);
                                                }

                                                PackageArchive archive = PackageArchive.LoadArchive(package.Internal_LoadData);
                                                PackageArchiveEntry zipEntry = archive.Entries.Where(e => e.Name == rsrcReplace.RscFileName).SingleOrDefault();
                                                MemoryStream ms = new();
                                                zipEntry.Open().CopyTo(ms);
                                                byte[] resBytes = ms.ToArray();
                                                archive.Dispose();


                                                using var service = new MemoryMappedFileService();
                                                var peImage = PEImage.FromFile(service.OpenFile(binFile));

                                                IResourceDirectory pngFolder = null;
                                                foreach (var entry in peImage.Resources.Entries)
                                                    if (entry.Name == rsrcReplace.FolderName)
                                                    {
                                                        pngFolder = (IResourceDirectory)entry;
                                                    }

                                                if (pngFolder != null)
                                                {
                                                    IResourceData pngFile = pngFolder.GetDirectory((uint)rsrcReplace.RscFolder).GetData((uint)rsrcReplace.ResID);
                                                    /*if (pngFile.CanRead)
                                                    {
                                                        byte[] buffer = new byte[pngFile.Contents.GetPhysicalSize()];

                                                        BinaryStreamReader reader = pngFile.CreateReader();
                                                        reader.ReadBytes(buffer, 0, buffer.Length);

                                                        File.WriteAllBytes("a.png", buffer);
                                                    }*/

                                                    pngFile.Contents = new DataSegment(resBytes);
                                                    //pngFolder.RemoveEntry(1033);
                                                    //pngFolder.AddOrReplaceEntry(pngFile);

                                                    PEFile peFile = PEFile.FromFile(service.OpenFile(binFile));
                                                    var resourceDirectoryBuffer = new ResourceDirectoryBuffer();
                                                    resourceDirectoryBuffer.AddDirectory(peImage.Resources);
                                                    //peFile.Sections.First(x => x.Name == ".rsrc").Contents = resourceDirectoryBuffer;
                                                    var directory = peFile.OptionalHeader.DataDirectories[(int)DataDirectoryIndex.ResourceDirectory];
                                                    if (directory.IsPresentInPE)
                                                    {
                                                        var section = peFile.GetSectionContainingRva(directory.VirtualAddress);
                                                        section.Contents = resourceDirectoryBuffer;
                                                    }
                                                    peFile.Write(binFile + ".tmp");

                                                    service.Dispose();

                                                    File.Delete(binFile);
                                                    File.Move(binFile + ".tmp", binFile);
                                                }


                                                if (!binaryReplaced.Contains(binFile))
                                                    binaryReplaced.Add(binFile);

                                                Logging.Write("THREAD 2 - Binary replace " + binFile + " was successfull.");

                                                if (!extFiles.Contains(file.Key))
                                                    extFiles.Add(file.Key);
                                            }
                                        }
                                    }
                    }

                    //List<string> binaryReplaces = new List<string>();
                    /*foreach (Package package in Packages)
                    {
                        if (package.IsBinaryPackage)
                        {
                            if (package.Include)
                            {
                                if (package.BinaryReplaces.Any())
                                {
                                    foreach (BinaryReplace binaryReplace in package.BinaryReplaces)
                                    {
                                        if (package.OptionForFileExist && binaryReplace.OptionVal != null) // double check required, bcs of 'not equals' below
                                            if (!package.OptionConditions(binaryReplace.OptionID, binaryReplace.OptionVal))
                                                continue;

                                        foreach (KeyValuePair<string, bool> file in binaryReplace.Files)
                                        {
                                            string binFile = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "") + file.Key;
                                            if (File.Exists(binFile))
                                            {
                                                // https://stackoverflow.com/questions/6525660/replace-sequence-of-bytes-in-binary-file
                                                // WhichOccurence

                                                Helpers.BinaryReplace(binFile, binaryReplace.Find, binFile + ".bin", binaryReplace.Replace);
                                            }
                                        }
                                    }
                                }

                                /*
                                string binFile = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "") + package.BinaryReplaceFile;

                                if (!File.Exists(binFile + fatBakExt))
                                {
                                    BinaryFileBak(0, binFile);
                                }

                                if (package.BinaryReplaces.Any())
                                {
                                    byte[] bytes = File.ReadAllBytes(binFile);

                                    Stream stream = File.Open(binFile, FileMode.Open);

                                    foreach (BinaryReplace binaryReplace in package.BinaryReplaces)
                                    {
                                        int[] poses = Helpers.SearchBytesMultiple(bytes, binaryReplace.Find);

                                        foreach (int pos in poses)
                                        {
                                            stream.Position = pos;
                                            stream.Write(binaryReplace.Replace, 0, binaryReplace.Replace.Length);
                                        }
                                    }

                                    stream.Close();

                                    bytes = Array.Empty<byte>();
                                }

                                foreach (RHReplace rhReplace in package.RHReplaces)
                                {
                                    CallResourceHackerForBinaryReplace(binFile, tempDir, package, rhReplace.ResourceFileName, rhReplace.Param);
                                }

                                if (!binaryReplaced.Contains(binFile))
                                    binaryReplaced.Add(binFile);
                                *
                                /*if (changed)
                                {
                                    long time = DateTime.Now.Ticks;

                                    File.SetCreationTime(binFile, new DateTime(time));
                                    File.SetLastWriteTime(binFile, new DateTime(time));
                                    File.SetLastAccessTime(binFile, new DateTime(time));

                                    Stream stream = File.Open(binFile, FileMode.Open);
                                    stream.Seek(0, SeekOrigin.End);
                                    stream.WriteStringZ(dllEditKey, Encoding.ASCII);
                                    stream.Close();
                                }*

                                Logging.Write("Binary replace " + package.Filename + " was successfull.");
                                //binaryReplaces.Add(binFile);

                                if (!extFiles.Contains(package.BinaryReplaceFile))
                                    extFiles.Add(package.BinaryReplaceFile);
                            }
                        }
                    }*/
                    foreach (string binFile in binaryReplaced)
                    {
                        Stream dllBakStream = File.Open(binFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                        MD5 md5 = MD5.Create();
                        string dllBakHash = md5.ComputeHash(dllBakStream).ByteArrayToHexViaLookup32();
                        dllBakStream.Close();

                        Stream stream = File.Open(binFile + fatBakExt, FileMode.Open);
                        stream.Seek(4, SeekOrigin.Begin);
                        stream.WriteStringZ(dllBakHash, Encoding.ASCII);
                        stream.Close();
                    }

                    // *****************************************************************************************
                    // installing external files
                    // *****************************************************************************************

                    string gameBaseDir = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "");
                    foreach (PackageFile extFile in extFilesToPack)
                    {
                        string target = gameBaseDir + extFile.Target;
                        byte[] bytes = GetFile(extFile, null);

                        if (File.Exists(target))
                        {
                            BinaryFileBak(0, target);
                            File.Delete(target);
                        }

                        string parentFolder = Path.GetDirectoryName(target);
                        if (!Directory.Exists(parentFolder))
                            Directory.CreateDirectory(parentFolder);

                        File.WriteAllBytes(target, bytes);

                        if (!extFiles.Contains(extFile.Target))
                            extFiles.Add(extFile.Target);
                    }

                    if (extFiles.Count > 0)
                    {
                        FileStream externFiles = File.Create(gameBaseDir + installedExternalFiles);
                        externFiles.WriteValueS32(extFiles.Count);
                        foreach (string extFile in extFiles)
                            externFiles.WriteStringZ(extFile, Encoding.ASCII);
                        externFiles.Close();
                    }
                }, TaskCreationOptions.LongRunning));





                Task.WaitAll(tasksOuter.ToArray());





                //GC.Collect();
            }
            catch (Exception ex)
            {
                Logging.Write(devNote + ex.ToString());

                if (currentOutputDat != null)
                    currentOutputDat.Close();

                long _a = 0;
                CreateSkipPack(2, currentFatSkipPack, ref _a);

                Logging.Write("Packages weren't installed.");

                returnVal = 6;
                return returnVal;
            }

            if (currentOutputDat != null)
                currentOutputDat.Close();

            Logging.Write("Cleaning unmodified DATs...");
            string bfolder = FatPath.Replace(FCMainModifyFile + ".fat", "");
            IEnumerable<string> files = Directory.EnumerateFiles(bfolder, "*" + fatBakExt, SearchOption.AllDirectories);
            foreach (string file in files)
            {
                if (!file.Contains(".skippack") && !outDats.Contains(file.Replace(bfolder, "").Replace(fatBakExt, "")))
                {
                    string fatFile = file.Replace(fatBakExt, "");
                    string datFile = fatFile.Replace(".fat", ".dat");
                    string skippackFile = fatFile + ".skippack" + fatBakExt;

                    if (File.Exists(fatFile) && File.Exists(datFile))
                    {
                        RestoreOnlyRtroBakBackup(file, datFile, fatFile);
                        Logging.Write(fatFile + " was restored.");
                    }

                    long _a = 0;
                    CreateSkipPack(2, skippackFile, ref _a);
                }
            }
            Logging.Write("Done.");

            _stopwatch.Stop();
            Logging.Write("Installation took " + _stopwatch.Elapsed.ToString(@"hh\:mm\:ss\.f"));

            if (replacerEngine.ConfigIDCheckerDuplicated.Any())
            {
                Logging.Write("Duplicated ID detected.");

                returnVal = 5;
                return returnVal;
            }

            if (replacerEngine.ErrorInReplacer != null)
            {
                Logging.Write("Error occured during processing replace packages.");

                returnVal = 7;
                return returnVal;
            }

            returnVal = 100;




            if (returnVal == 100)
            {
                InstallStateOp(1);
                InstalledPackagesOps(0);
            }



            return returnVal;




            /*
            string fatFilePath = FatPath;
            string datFilePath = fatFilePath.Replace(".fat", ".dat");
            string fatBakFilePath = fatFilePath + fatBakExt;
            string fatSkipPack = fatFilePath + ".skippack" + fatBakExt;

            // *********************************************************************************
            // for HD file
            // *********************************************************************************

            string HDFat = FatPath.Replace("\\" + FCMainModifyFile + ".fat", "") + HDFileName;
            string HDDat = HDFat.Replace(".fat", ".dat");
            string HDFatBak = HDFat + fatBakExt;
            string HDFatSkipPack = HDFat + ".skippack" + fatBakExt;
            bool HDUsing = false;

            // *********************************************************************************

            if (!File.Exists(fatFilePath) || !File.Exists(datFilePath))
            {
                Logging.Write("patch.fat was not found.");
                returnVal = 2;
                return returnVal;
            }
            if (!enablePackHash)
            {
                Logging.Write("Correct patch.fat or patch.dat was not found!");
                returnVal = 3;
                return returnVal;
            }

            if (!WritePermission())
            {
                returnVal = 4;
                return returnVal;
            }

            FC4PatchFix(true);
            InstalledPackagesOps();

            FileStream outputDat = null;

            Stopwatch _stopwatch = new Stopwatch();
            _stopwatch.Restart();

            try
            {
                IEnumerable<Package> withOptions = Packages.Where(p => p.OptionExist);
                foreach (Package wo in withOptions)
                {
                    foreach (Package cp in Packages)
                    {
                        if (cp.ID != wo.ID && cp.Filename == wo.Filename)
                        {
                            cp.OptionExist = wo.OptionExist;
                            cp.Options = wo.Options;
                        }
                    }
                }

                List<PackageFile> filesToPack = new();
                Dictionary<string, Dictionary<string, string>> packagesFilesOption = new();

                foreach (Package package in Packages)
                {
                    if (package.Include)
                    {
                        package.RollDice();

                        if (package.Files != null)
                        {
                            foreach (PackageFile packageFile in package.Files)
                            {
                                if (package.OptionForFileExist && packageFile.OptionVal != null) // double check required, bcs of 'not equals' below
                                    if (!package.OptionConditions(packageFile.OptionID, packageFile.OptionVal))
                                        continue;
                                //if (packageFile.OptionVal != package.GetSelectedOptionValue(packageFile.OptionID))
                                //continue;

                                string pkgTarget = package.FileOptionVarReplace(packageFile.Target);

                                if (packageFile.Overwrite)
                                {
                                    filesToPack.RemoveAll(r => r.Target == pkgTarget);
                                }

                                bool add = !filesToPack.Where(a => a.Target == pkgTarget && a.Overwrite).Any();
                                if (add)
                                {
                                    //packageFile.Internal_PackageFileName = package.Filename;
                                    filesToPack.Add(packageFile.MakeCopy(package));

                                    if (packageFile.UseHD || packageFile.UseHDAndPatch || packageFile.PrepackedHD)
                                        HDUsing = true;

                                    if (package.Options != null)
                                    {
                                        Dictionary<string, string> opts = new();
                                        foreach (PackageOption po in package.Options)
                                        {
                                            opts.Add(po.OptionID, po.OptionValues[po.OptionSelected]);
                                        }
                                        packagesFilesOption.Add(pkgTarget, opts);
                                    }
                                }

                            }
                        }
                    }
                }

                foreach (string fatFileToGet in fatFilesToGet)
                {
                    Logging.Write("Creating pseudo pkg file " + fatFileToGet);

                    ulong hash = Helpers.FileNameToHash(fatFileToGet);

                    string fromFatFile = fatFilesPerFile.Where(a => a.Value.Contains(hash)).FirstOrDefault().Key;

                    PackageFile pf = new();
                    pf.UseHD = false;
                    pf.UseHDAndPatch = false;
                    pf.Prepacked = false;
                    pf.PrepackedHD = false;
                    pf.Source = fatFileToGet;
                    pf.Target = fatFileToGet;
                    pf.TargetHash = hash;
                    pf.FromDatFile = fromFatFile;
                    filesToPack.Add(pf);
                }

                // *****************************************************************************************

                if (!File.Exists(fatBakFilePath))
                {
                    CreateRtroBak(datFilePath, fatFilePath, fatBakFilePath);
                }

                ConcurrentDictionary<ulong, FatEntry> Entries = null;
                List<string> skipPackFiles = new();
                long datLength = 0;
                bool skipPackExists = true;

                (Entries, skipPackFiles) = CreateSkipPack(1, fatSkipPack, ref datLength, false, filesToPack);

                if (Entries == null)
                {
                    Entries = GetFatEntriesC(fatBakFilePath, true, out datLength);
                    skipPackExists = false;
                    skipPackFiles = new();
                }

                // *****************************************************************************************

                outputDat = File.Open(datFilePath, FileMode.Open);

                if (skipPackExists)
                {
                    Logging.Write("SkipPack for patch exists.");
                    outputDat.Seek(datLength, SeekOrigin.Begin);
                    outputDat.SetLength(datLength);
                }
                else
                {
                    Logging.Write("SkipPack for patch doesn't exist.");
                    long _a = 0;
                    CreateSkipPack(2, fatSkipPack, ref _a);

                    outputDat.Seek(datLength, SeekOrigin.Begin);
                    outputDat.SetLength(datLength);
                    outputDat.Seek(outputDat.Position.Align(16), SeekOrigin.Begin);
                    outputDat.Write(datFileSpacer, 0, datFileSpacer.Length);
                    outputDat.Seek(outputDat.Position.Align(16), SeekOrigin.Begin);
                    datLength = outputDat.Position;
                }

                List<PackageFile> skipPack = new();

                for (int a = 0; a < filesToPack.Count; a++)
                {
                    if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                        break;

                    string pfName = filesToPack[a].Internal_ModifiedFilesDir + filesToPack[a].Internal_PackageFileName + filesToPack[a].Source;

                    if (filesToPack[a].Prepacked)
                    {
                        if (!skipPackFiles.Contains(pfName))
                            PackPrepackedFile(filesToPack[a], outputDat, Entries);
                        skipPack.Add(filesToPack[a]);
                    }
                }

                if (skipPack.Count > 0)
                {
                    long pos = datLength = outputDat.Position;

                    Logging.Write("Creating SkipPack.");
                    CreateSkipPack(0, fatSkipPack, ref pos, false, skipPack, Entries);
                }

                // close dats
                outputDat.Flush();
                outputDat.Close();

                ConcurrentDictionary<ulong, byte[]> outputFiles = new ConcurrentDictionary<ulong, byte[]>();

                // *****************************************************************************************
                // process only replace files
                // *****************************************************************************************

                var cq = new ConcurrentQueue<PackageFile>(filesToPack);
                var tasks = new List<Task>();

                //Parallel.For(0, filesToPack.Count, new ParallelOptions { MaxDegreeOfParallelism = 12 }, a =>
                for (int a = 0; a < 20; a++) tasks.Add(Task.Factory.StartNew(() =>
                {
                    PackageFile fileToPack;
                    while (!cancelPacking && cq.TryDequeue(out fileToPack)) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                    {
                        if (!fileToPack.UseHD && !fileToPack.UseHDAndPatch && !fileToPack.Prepacked && !fileToPack.PrepackedHD && ReplacePackage_HasReplaces(fileToPack.Target))
                        {
                            Logging.Write("What? " + fileToPack.Source + " has replace packages, but don't worry, we proccess it.");

                            if (!Entries.TryGetValue(fileToPack.TargetHash, out FatEntry entry))
                            {
                                entry = new FatEntry
                                {
                                    NameHash = fileToPack.TargetHash
                                };
                            }

                            byte[] bytes = GetFile(fileToPack, Entries);

                            if (bytes.Length > 0)
                            {
                                Logging.Write("Getting file " + fileToPack.Source + "...");

                                //if (fileToPack.Source == "databases\\generic\\inventorypack.ndb")
                                //    File.WriteAllBytes("a.bin", bytes);

                                bytes = ReplacePackage_ProccessOnFile(fileToPack.Target, bytes);

                                entry.CompressionScheme = CompressionScheme.None;
                                entry.UncompressedSize = (CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4) ? 0 : (uint)bytes.Length;
                                entry.CompressedSize = (uint)bytes.Length;

                                //entry.Offset = outputDat.Position; pozdeji pri primem zapisovani do dat souboru
                                Entries[entry.NameHash] = entry;

                                outputFiles[entry.NameHash] = bytes;

                                Logging.Write("Wrote file " + fileToPack.Source + " >>> " + fileToPack.Target);
                            }
                            else
                                Logging.Write("File " + fileToPack.Source + " was not found in a3 package.");
                        }
                    }
                }, TaskCreationOptions.LongRunning));
                Task.WaitAll(tasks.ToArray());

                // *****************************************************************************************

                outputDat = File.Open(datFilePath, FileMode.Open);
                outputDat.Seek(datLength, SeekOrigin.Begin);

                // *****************************************************************************************
                // write only non replace files
                // *****************************************************************************************

                for (int a = 0; a < filesToPack.Count; a++)
                {
                    if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                        break;

                    if (!filesToPack[a].UseHD && !filesToPack[a].Prepacked && !filesToPack[a].PrepackedHD && !ReplacePackage_HasReplaces(filesToPack[a].Target))
                    {
                        if (!Entries.TryGetValue(filesToPack[a].TargetHash, out FatEntry entry))
                        {
                            entry = new FatEntry
                            {
                                NameHash = filesToPack[a].TargetHash
                            };
                        }

                        byte[] bytes = GetFile(filesToPack[a], Entries, outputDat);

                        if (bytes.Length > 0)
                        {
                            Logging.Write("Getting file " + filesToPack[a].Source + "...");

                            if (packagesFilesOption.ContainsKey(filesToPack[a].Target))
                            {
                                var entFile = packagesFilesOption[filesToPack[a].Target];
                                foreach (var opts in entFile)
                                {
                                    string optVarName = optionReplaceVar + (opts.Key != "0" ? opts.Key + "**" : "");
                                    bytes = Helpers.ReplaceBytes(bytes, Encoding.ASCII.GetBytes(optVarName), Encoding.ASCII.GetBytes(opts.Value));
                                }
                            }
                            //File.WriteAllBytes("a.txt", bytes);

                            entry.CompressionScheme = CompressionScheme.None;
                            entry.UncompressedSize = (CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4) ? 0 : (uint)bytes.Length;
                            entry.CompressedSize = (uint)bytes.Length;

                            entry.Offset = outputDat.Position;
                            Entries[entry.NameHash] = entry;

                            outputDat.Write(bytes, 0, bytes.Length);
                            outputDat.Seek(outputDat.Position.Align(16), SeekOrigin.Begin);

                            Logging.Write("Wrote file " + filesToPack[a].Source + " >>> " + filesToPack[a].Target);
                        }
                        else
                            Logging.Write("File " + filesToPack[a].Source + " was not found in a3 package.");
                    }
                }

                if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                {
                    outputDat.Flush();
                    outputDat.Close();

                    long _a = 0;
                    CreateSkipPack(2, fatSkipPack, ref _a);
                    CreateSkipPack(2, HDFatSkipPack, ref _a);

                    Logging.Write("User cancelled packing.");

                    returnVal = 0;
                    return returnVal;
                }

                // *****************************************************************************************
                // write credits to patch
                // *****************************************************************************************

                if (packCredits)
                {
                    Logging.Write("Creating credits...");

                    Entries.TryGetValue(CRC64.Hash(SharedFunctions.creditsFile), out FatEntry origCredits);

                    FatEntry credits = CreateCredits(outputDat, origCredits);
                    Entries[credits.NameHash] = credits;

                    Logging.Write("Writting credits completed...");
                }

                // *****************************************************************************************
                // write bytes from parallel list to dat
                // *****************************************************************************************

                foreach (KeyValuePair<ulong, byte[]> outputFile in outputFiles)
                {
                    FatEntry fatEntry = Entries[outputFile.Key];
                    fatEntry.Offset = outputDat.Position;
                    Entries[outputFile.Key] = fatEntry;

                    outputDat.Write(outputFile.Value, 0, outputFile.Value.Length);
                    outputDat.Seek(outputDat.Position.Align(16), SeekOrigin.Begin);
                }

                // close dats
                outputDat.Flush();
                outputDat.Close();

                // write to new fat file
                CreateNewFat(fatFilePath, null, Entries);

                if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                {
                    long _a = 0;
                    CreateSkipPack(2, fatSkipPack, ref _a);
                    CreateSkipPack(2, HDFatSkipPack, ref _a);

                    Logging.Write("User cancelled packing.");

                    returnVal = 0;
                    return returnVal;
                }

                // *****************************************************************************************
                // for HD file
                // *****************************************************************************************

                if (!File.Exists(HDFat))
                    HDUsing = false;

                if (!File.Exists(HDFatBak) && File.Exists(HDFat) && HDUsing)
                {
                    Logging.Write("Some package has UseHD enabled. HD pack exists. Creating rtroBak.");
                    CreateRtroBak(HDDat, HDFat, HDFatBak);
                }

                if (HDUsing)
                {
                    Logging.Write("Some package has UseHD enabled. HD pack exists.");

                    ConcurrentDictionary<ulong, FatEntry> HDEntries = null;
                    skipPackFiles = new();
                    long HDDatLength = 0;
                    bool HDSkipPackExists = true;

                    (HDEntries, skipPackFiles) = CreateSkipPack(1, HDFatSkipPack, ref HDDatLength, true, filesToPack);

                    if (HDEntries == null)
                    {
                        HDEntries = GetFatEntriesC(HDFatBak, true, out HDDatLength);
                        HDSkipPackExists = false;
                        skipPackFiles = new();
                    }

                    FileStream outputHDDat = File.Open(HDDat, FileMode.Open);

                    if (HDSkipPackExists)
                    {
                        Logging.Write("SkipPack for HD exists.");
                        outputHDDat.Seek(HDDatLength, SeekOrigin.Begin);
                        outputHDDat.SetLength(HDDatLength);
                    }
                    else
                    {
                        Logging.Write("SkipPack for HD doesn't exist.");
                        outputHDDat.Seek(HDDatLength, SeekOrigin.Begin);
                        outputHDDat.SetLength(HDDatLength);
                        outputHDDat.Seek(outputHDDat.Position.Align(16), SeekOrigin.Begin);
                        outputHDDat.Write(datFileSpacer, 0, datFileSpacer.Length);
                        outputHDDat.Seek(outputHDDat.Position.Align(16), SeekOrigin.Begin);

                    }

                    skipPack = new();

                    for (int a = 0; a < filesToPack.Count; a++)
                    {
                        if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                            break;

                        string pfName = filesToPack[a].Internal_ModifiedFilesDir + filesToPack[a].Internal_PackageFileName + filesToPack[a].Source;

                        if (filesToPack[a].PrepackedHD)
                        {
                            if (!skipPackFiles.Contains(pfName))
                                PackPrepackedFile(filesToPack[a], outputHDDat, HDEntries);
                            skipPack.Add(filesToPack[a]);
                        }
                    }

                    if (skipPack.Count > 0)
                    {
                        long pos = outputHDDat.Position;

                        Logging.Write("Creating SkipPack for HD.");
                        CreateSkipPack(0, HDFatSkipPack, ref pos, true, skipPack, HDEntries);
                    }

                    for (int a = 0; a < filesToPack.Count; a++)
                    {
                        if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                            break;

                        if (filesToPack[a].UseHD || filesToPack[a].UseHDAndPatch)
                        {
                            if (!HDEntries.TryGetValue(filesToPack[a].TargetHash, out FatEntry entry))
                            {
                                entry = new FatEntry
                                {
                                    NameHash = filesToPack[a].TargetHash
                                };
                            }

                            byte[] bytes = GetFile(filesToPack[a], Entries);

                            if (bytes.Length > 0)
                            {
                                Logging.Write("Getting file " + filesToPack[a].Source + "...");

                                entry.Offset = outputHDDat.Position;
                                entry.CompressionScheme = CompressionScheme.None;
                                entry.UncompressedSize = (CurrentGame == GameType.FarCry3 || CurrentGame == GameType.FarCry4) ? 0 : (uint)bytes.Length;
                                entry.CompressedSize = (uint)bytes.Length;
                                HDEntries[entry.NameHash] = entry;

                                outputHDDat.Write(bytes, 0, bytes.Length);
                                outputHDDat.Seek(outputHDDat.Position.Align(16), SeekOrigin.Begin);

                                Logging.Write("Wrote file " + filesToPack[a].Source + " >>> " + filesToPack[a].Target + " to HD");
                            }
                            else
                                Logging.Write("File " + filesToPack[a].Source + " was not found in a3 package.");
                        }
                    }

                    outputHDDat.Flush();
                    outputHDDat.Close();

                    CreateNewFat(HDFat, null, HDEntries);
                }
                else
                {
                    Logging.Write("Deleting SkipPack for HD.");
                    long _a = 0;
                    CreateSkipPack(2, HDFatSkipPack, ref _a);
                }
                RestoreOnlyRtroBakBackup(HDUsing, HDFatBak, HDDat, HDFat);

                if (cancelPacking) // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! PACK CANCEL HERE
                {
                    long _a = 0;
                    CreateSkipPack(2, fatSkipPack, ref _a);
                    CreateSkipPack(2, HDFatSkipPack, ref _a);

                    Logging.Write("User cancelled packing.");

                    returnVal = 0;
                    return returnVal;
                }

                // binary replace
                RestoreBinaryBackup(1);
                List<string> binaryReplaced = new();
                List<string> binaryReplaces = new List<string>();
                foreach (Package package in Packages)
                {
                    if (package.IsBinaryPackage)
                    {
                        string binFile = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", "") + package.BinaryReplaceFile;

                        if (package.Include)
                        {
                            if (!File.Exists(binFile + SharedFunctions.fatBakExt))
                            {
                                Stream stream = File.Open(binFile, FileMode.Open);
                                Stream streamBak = File.Open(binFile + SharedFunctions.fatBakExt, FileMode.OpenOrCreate);
                                streamBak.WriteValueU32(SharedFunctions.fatBakHeader);
                                streamBak.Seek(33, SeekOrigin.Current);

                                int readCount;
                                byte[] buffer = new byte[1048576];
                                while ((readCount = stream.Read(buffer, 0, 1048576)) != 0)
                                {
                                    streamBak.Write(buffer, 0, readCount);
                                }

                                stream.Close();
                                streamBak.Close();
                            }

                            if (package.BinaryReplaces.Any())
                            {
                                byte[] bytes = File.ReadAllBytes(binFile);

                                Stream stream = File.Open(binFile, FileMode.Open);

                                foreach (BinaryReplace binaryReplace in package.BinaryReplaces)
                                {
                                    int[] poses = Helpers.SearchBytesMultiple(bytes, binaryReplace.Find);

                                    foreach (int pos in poses)
                                    {
                                        stream.Position = pos;
                                        stream.Write(binaryReplace.Replace, 0, binaryReplace.Replace.Length);
                                    }
                                }

                                stream.Close();

                                bytes = Array.Empty<byte>();
                            }

                            foreach (RHReplace rhReplace in package.RHReplaces)
                            {
                                CallResourceHackerForBinaryReplace(binFile, tempDir, package, rhReplace.ResourceFileName, rhReplace.Param);
                            }

                            if (!binaryReplaced.Contains(binFile))
                                binaryReplaced.Add(binFile);

                            /*if (changed)
                            {
                                long time = DateTime.Now.Ticks;

                                File.SetCreationTime(binFile, new DateTime(time));
                                File.SetLastWriteTime(binFile, new DateTime(time));
                                File.SetLastAccessTime(binFile, new DateTime(time));

                                Stream stream = File.Open(binFile, FileMode.Open);
                                stream.Seek(0, SeekOrigin.End);
                                stream.WriteStringZ(dllEditKey, Encoding.ASCII);
                                stream.Close();
                            }*

                            Logging.Write("Binary replace " + package.Filename + " was successfull.");
                            binaryReplaces.Add(binFile);
                        }
                    }
                }
                foreach (string binFile in binaryReplaced)
                {
                    Stream dllBakStream = File.Open(binFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                    MD5 md5 = MD5.Create();
                    string dllBakHash = md5.ComputeHash(dllBakStream).ByteArrayToHexViaLookup32();
                    dllBakStream.Close();

                    Stream stream = File.Open(binFile + SharedFunctions.fatBakExt, FileMode.Open);
                    stream.Seek(4, SeekOrigin.Begin);
                    stream.WriteStringZ(dllBakHash, Encoding.ASCII);
                    stream.Close();
                }


                /*
                for (int a = 0; a < filesToPack.Count; a++)
                {
                    FatEntry entry;
                    if (filesToPack[a].UseHD && HDUsing)
                    {
                        if (!HDEntries.TryGetValue(filesToPack[a].TargetHash, out entry))
                        {
                            entry = new FatEntry
                            {
                                NameHash = filesToPack[a].TargetHash
                            };
                        }
                    }
                    else
                    {
                        if (!Entries.TryGetValue(filesToPack[a].TargetHash, out entry))
                        {
                            entry = new FatEntry
                            {
                                NameHash = filesToPack[a].TargetHash
                            };
                        }
                    }

                    byte[] bytes = new byte[] { };

                    if (filesToPack[a].FromDatFile != "")
                    {
                        if (filesToPack[a].FromDatFile.ToLowerInvariant() == "patch.fat")
                        {
                            if (Entries.TryGetValue(filesToPack[a].TargetHash, out FatEntry fileEntry))
                                bytes = GetFileFromStream(outputDat, filesToPack[a].Target, fileEntry);
                        }
                        else
                            bytes = GetFileFromDat(fatPath.Replace("\\patch.fat", "") + filesToPack[a].FromDatFile, filesToPack[a].Source);
                    }
                    else
                    {
                        ZipArchive archive = ZipFile.OpenRead(baseDir + dirModifiedFiles + "\\" + packageToPack[a]);
                        foreach (ZipArchiveEntry zipEntry in archive.Entries)
                        {
                            if (
                                (!filesToPack[a].Internal_AlternativePackageFile && zipEntry.Name.ToLowerInvariant() == filesToPack[a].Source.ToLowerInvariant()) ||
                                (filesToPack[a].Internal_AlternativePackageFile && zipEntry.FullName.ToLowerInvariant() == filesToPack[a].Source.ToLowerInvariant())
                                )
                            {
                                Stream zipInput = zipEntry.Open();
                                var ms = new MemoryStream();
                                zipInput.CopyTo(ms);
                                bytes = ms.ToArray();
                            }
                        }

                        archive.Dispose();
                    }

                    if (bytes.Length > 0)
                    {
                        if (filesToPack[a].UseHD && HDUsing) // verify hd is installed
                        {
                            entry.Offset = outputHDDat.Position;
                            entry.CompressionScheme = CompressionScheme.None;
                            entry.UncompressedSize = (uint)bytes.Length;
                            entry.CompressedSize = (uint)bytes.Length;
                            HDEntries[entry.NameHash] = entry;

                            outputHDDat.Write(bytes, 0, bytes.Length);
                            outputHDDat.Seek(outputHDDat.Position.Align(16), SeekOrigin.Begin);

                            Logging.Write("Wrote file " + filesToPack[a].Target + " to HD");
                        }
                        else
                        {
                            if (packagesFilesOption.ContainsKey(filesToPack[a].Target))
                                bytes = ReplaceBytes(bytes, optionReplaceVar, Encoding.ASCII.GetBytes(packagesFilesOption[filesToPack[a].Target]));

                            if (ReplacePackage_HasReplaces(filesToPack[a].Target))
                                bytes = ReplacePackage_ProccessOnFile(filesToPack[a].Target, bytes);

                            entry.CompressionScheme = CompressionScheme.None;
                            entry.UncompressedSize = (uint)bytes.Length;
                            entry.CompressedSize = (uint)bytes.Length;

                            entry.Offset = outputDat.Position;
                            Entries[entry.NameHash] = entry;

                            outputDat.Write(bytes, 0, bytes.Length);
                            outputDat.Seek(outputDat.Position.Align(16), SeekOrigin.Begin);

                            Logging.Write("Wrote file " + filesToPack[a].Target);
                        }
                    }
                    else
                        Logging.Write("File " + filesToPack[a].Target + " was not found in a3 package.");

                    //double pgrs = 100 / (double)filesToPack.Count * a;
                    //progressValue = (int)Math.Round(pgrs) + 1;
                }
                *
            }
            catch (Exception ex)
            {
                Logging.Write(SharedFunctions.devNote + ex.ToString());

                if (outputDat != null)
                    outputDat.Close();

                long _a = 0;
                CreateSkipPack(2, fatSkipPack, ref _a);
                CreateSkipPack(2, HDFatSkipPack, ref _a);

                Logging.Write("Packages weren't installed.");

                returnVal = 6;
                return returnVal;
            }

            if (outputDat != null)
                outputDat.Close();

            _stopwatch.Stop();
            Logging.Write("Installation took " + _stopwatch.Elapsed.ToString(@"hh\:mm\:ss\.f"));

            if (ConfigIDCheckerDuplicated.Any())
            {
                Logging.Write("Duplicated ID detected.");

                returnVal = 5;
                return returnVal;
            }

            returnVal = 100;
            return returnVal;*/
        }

        /// <summary>
        /// Creates backup of a file.
        /// Adds bak header and MD5 byte size space at begin.
        /// </summary>
        /// <param name="op"></param>
        /// <param name="file"></param>
        private bool BinaryFileBak(int op, string file)
        {
            if (op == 0)
            {
                if (!File.Exists(file + fatBakExt))
                {
                    Stream stream = File.Open(file, FileMode.Open);
                    Stream streamBak = File.Open(file + fatBakExt, FileMode.OpenOrCreate);
                    streamBak.WriteValueU32(fatBakHeader);
                    streamBak.Seek(33, SeekOrigin.Current);

                    int readCount;
                    byte[] buffer = new byte[1048576];
                    while ((readCount = stream.Read(buffer, 0, 1048576)) != 0)
                    {
                        streamBak.Write(buffer, 0, readCount);
                    }

                    stream.Close();
                    streamBak.Close();
                }
            }

            if (op == 1)
            {
                string original = file.Replace(fatBakExt, "");

                try
                {
                    if (File.Exists(original))
                    {
                        File.Delete(original);
                        //File.Move(brf, original); //add try catch, crash caused probably by AV

                        if (File.Exists(file))
                        {
                            Stream stream = File.Open(file, FileMode.Open, FileAccess.Read);
                            Stream streamBak = File.Open(original, FileMode.OpenOrCreate);

                            stream.Seek(37, SeekOrigin.Begin);

                            int readCount;
                            byte[] buffer = new byte[1048576];
                            while ((readCount = stream.Read(buffer, 0, 1048576)) != 0)
                            {
                                streamBak.Write(buffer, 0, readCount);
                            }

                            stream.Close();
                            streamBak.Close();

                            File.Delete(file);
                        }

                        Logging.Write("File " + file + " was restored.");
                    }
                    else
                        Logging.Write("File " + file + " was not found.");
                }
                catch (Exception ex)
                {
                    Logging.Write("AV probably blocking file " + original + devNote + ex.ToString());
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Creates list of hashes of selected game directory.
        /// </summary>
        private void CreateGameHashes()
        {
            try
            {
                List<string> hs = new();

                string runPath = FatPath.Replace(DS + FCDataPath + FCMainModifyFile + ".fat", "");
                DirectoryInfo d = new DirectoryInfo(runPath);

                FileInfo[] Files = d.GetFiles("*.*", SearchOption.AllDirectories);

                foreach (FileInfo file in Files)
                {
                    MD5 md5 = MD5.Create();
                    string hash = "";

                    string folder = file.DirectoryName;

                    if (!folder.Contains(DS + "bin") && file.Length > datHashLastBytes)
                    {
                        long datLength = file.Length;

                        byte[] dat = new byte[datHashLastBytes];
                        using (BinaryReader reader = new BinaryReader(new FileStream(file.FullName, FileMode.Open, FileAccess.Read)))
                        {
                            reader.BaseStream.Seek(datLength - datHashLastBytes, SeekOrigin.Begin);
                            reader.Read(dat, 0, (int)datHashLastBytes);

                            reader.Close();
                        }
                        byte[] datHashBytes = md5.ComputeHash(dat);
                        hash = datHashBytes.ByteArrayToHexViaLookup32().ToUpperInvariant();
                    }
                    else
                    {
                        hash = md5.ComputeHash(File.ReadAllBytes(file.FullName)).ByteArrayToHexViaLookup32().ToUpperInvariant();
                    }

                    hs.Add(file.FullName + " " + hash + " " + file.Length.ToString());
                }

                Logging.Write("Game files hashes:" + Environment.NewLine + string.Join(Environment.NewLine, hs.ToArray()));
                //File.WriteAllLines(BaseDir + "GameHashes.list", hs.ToArray());
            }
            catch (Exception ex)
            {
                Logging.Write("Error when creating game hashes." + devNote + ex.ToString());
            }
        }

        private static byte[] CalculateMD5FileBinary(string filename, bool skipSize = false)
        {
            Stream stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            if (stream.Length > hashSize && !skipSize)
                stream.Seek(stream.Length - hashSize, SeekOrigin.Begin);
            else
                stream.Seek(0, SeekOrigin.Begin);

            MD5 md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(stream);
            stream.Close();

            return hash;
        }

        /// <summary>
        /// Calculates MD5 of input file.
        /// </summary>
        /// <param name="filename">Input file.</param>
        /// <param name="skipSize">If file size is over hashSize and this param is true, then hash is created from whole file. Otherwise only last hashSize bytes.</param>
        /// <returns></returns>
        public static string CalculateMD5File(string filename, bool skipSize = false)
        {
            return CalculateMD5FileBinary(filename, skipSize).ByteArrayToHexViaLookup32().ToLowerInvariant();
        }

        /// <summary>
        /// Saving and getting state of installation.
        /// </summary>
        /// <param name="op">0 - read state, 1 - save installed</param>
        /// <returns>Saved state</returns>
        public InstallState InstallStateOp(int op)
        {
            string fs = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", installStateFile);

            if (op == 0)
            {
                if (!File.Exists(fs))
                    return InstallState.NoFile;

                var f = File.Open(fs, FileMode.Open, FileAccess.Read);
                uint state = f.ReadValueU32();
                f.Close();

                return (InstallState)state;
            }

            if (op == 1)
            {
                Stream f = File.Open(fs, FileMode.OpenOrCreate);
                f.WriteValueU32((uint)InstallState.Installed);
                f.Close();
            }

            if (op == 2)
            {
                Stream f = File.Open(fs, FileMode.OpenOrCreate);
                f.WriteValueU32((uint)InstallState.NotInstalled);
                f.Close();
            }

            return InstallState.NoFile;
        }

        private void LoadWwiseMediaIDs(Package pkg)
        {
            if (!WwiseMediaIDs.Any() && pkg.ComputeDatas != null)
            {
                foreach (var cd in pkg.ComputeDatas)
                {
                    if (cd.Value.Process == "WwiseMediaID" || cd.Value.Process == "WwiseFNV")
                    {
                        WwiseMediaIDs = new();

                        Assembly assembly = typeof(CoreClass).Assembly;

                        using Stream stream = assembly.GetManifestResourceStream(assembly.GetName().Name + ".Resources.wwise_media_ids_" + FCShortCode.ToLower() + ".bin");
                        int cnt = stream.ReadValueS32();
                        for (int i = 0; i < cnt; i++)
                            WwiseMediaIDs.Add(stream.ReadValueS32());
                        stream.Close();

                        return;
                    }
                }

                /*BackgroundWorker backgroundWorker = new BackgroundWorker();
                backgroundWorker.DoWork += delegate (object o, DoWorkEventArgs ea)
                {
                };
                backgroundWorker.RunWorkerCompleted += delegate (object o, RunWorkerCompletedEventArgs ea)
                {
                };
                backgroundWorker.RunWorkerAsync();*/
            }
        }

        /// <summary>
        /// Operations with list of installed packages.
        /// </summary>
        /// <param name="action">Action to perform: 0-Save list, 1-Delete list, 2-Read list and show UI, 3-Hide UI</param>
        public void InstalledPackagesOps(int action)
        {
            string savFile = FatPath.Replace(FCMainModifyFile + ".fat", installedPkgsFile);
            //savFile = "installed.xml"; // dev

            if (!File.Exists(savFile))
                savFile = FatPath.Replace(FCDataPath + FCMainModifyFile + ".fat", installedPkgsFile);

            if (action == 0)
            {
                if (File.Exists(savFile))
                    File.Delete(savFile);

                FileStream bin = new(savFile, FileMode.CreateNew);

                IEnumerable<Package> pkgs = Packages.Where(p => p.Name != noName && p.Include);

                bin.WriteValueS32(pkgs.Count());
                foreach (Package package in pkgs)
                {
                    bin.WriteStringZ(package.Internal_LoadData.FileName, Encoding.Default);
                    bin.WriteStringZ(package.Name, Encoding.Default);

                    bin.WriteValueBoolean(package.Options != null);
                    if (package.Options != null)
                    {
                        bin.WriteValueS32(package.Options.Count);
                        foreach (PackageOption po in package.Options)
                        {
                            bin.WriteStringZ(po.OptionID, Encoding.Default);
                            bin.WriteValueS32(po.OptionSelected);
                            bin.WriteStringZ(po.OptionName, Encoding.Default);
                            bin.WriteStringZ(po.OptionNames[po.OptionSelected], Encoding.Default);
                        }
                    }
                }

                bin.Close();

                /*XDocument xDocument = new(new XDeclaration("1.0", "utf-8", "yes"));
                XElement root = new("ModInstallerInstalled");

                XElement Packages = new("Packages");

                foreach (Package package in sharedFunctions.Packages)
                {
                    if (package.Name == SharedFunctions.noName) continue;
                    if (!package.Include) continue;

                    XElement xPkg = new("Package");
                    xPkg.Add(new XAttribute("FileName", package.Filename));
                    xPkg.Add(new XAttribute("Name", package.Name));
                    xPkg.Add(new XAttribute("IsBasePackage", package.IsBasePackage ? "true" : "false" ));

                    if (package.OptionExist)
                    {
                        XElement optionsEl = new("Options");
                        foreach (PackageOption po in package.Options)
                        {
                            XElement optNode = new("Option");
                            optNode.Add(new XAttribute("ID", po.OptionID));
                            optNode.Add(new XAttribute("Value", po.OptionSelected.ToString()));
                            optNode.Add(new XAttribute("Name", po.OptionName));
                            optNode.Add(new XAttribute("ValName", po.OptionNames[po.OptionSelected]));
                            optionsEl.Add(optNode);
                        }
                        xPkg.Add(optionsEl);
                    }

                    Packages.Add(xPkg);
                }

                root.Add(Packages);
                xDocument.Add(root);
                xDocument.Save(savFile);*/
            }

            if (action == 1)
            {
                if (File.Exists(savFile))
                    File.Delete(savFile);
            }
        }

        /// <summary>
        /// Detecting where MI was launched.
        /// </summary>
        public async Task DetectLaunchLocation(Func<Task> tempAct, Func<Task> gameAct)
        {
            if (Helpers.BaseDir.ToLowerInvariant().Contains(DS + "temp" + DS) || Helpers.BaseDir.ToLowerInvariant().Contains(DS + "tmp" + DS))
            {
                Logging.Write("Mod Installer is in temp directory. Exiting.");

                await tempAct();

                Environment.Exit(0);
            }

            if (
                File.Exists(Helpers.BaseDir + "bin" + DS + FCExe) ||
                File.Exists(Helpers.BaseDir + FCExe) ||
                File.Exists(Helpers.BaseDir + FCMainModifyFile + ".fat")
                )
            {
                Logging.Write("Mod Installer is in game directory. Exiting.");

                await gameAct();

                Environment.Exit(0);
            }
        }

        private void LoadSettings(string settFile)
        {
            Logging.Write("Loading settings...");
            IncludeFile = new();
            IncludeFileOption = new();

            if (File.Exists(Helpers.BaseDir + settFile + settingsFileExt))
            {
                try
                {
                    MIXDocument doc = MIXDocument.Load(Helpers.BaseDir + settFile + settingsFileExt);
                    MIXElement root = doc.Element("Settings");

                    FatPath = root.Element("PatchLocation").Value.ToLowerInvariant();

                    IEnumerable<MIXElement> pairs = root.Element("ZipPairs").Elements();
                    foreach (MIXElement pair in pairs)
                    {
                        string filename = pair.Attribute("FileName").Value;
                        bool include = pair.Attribute("Include").Value.ToLowerInvariant() == "true";

                        if (!IncludeFile.ContainsKey(filename))
                            IncludeFile.Add(filename, include);

                        Dictionary<string, int> optSelVals = new();
                        IEnumerable<MIXElement> options = pair.Element("Options")?.Elements("Option");
                        if (options != null)
                        {
                            foreach (MIXElement opt in options)
                            {
                                string optID = opt.Attribute("ID").Value;
                                if (!optSelVals.ContainsKey(optID))
                                    optSelVals.Add(optID, int.Parse(opt.Value));
                            }
                        }

                        if (options != null && options.Any() && !IncludeFileOption.ContainsKey(filename))
                            IncludeFileOption.Add(filename, optSelVals);

                        Logging.Write("Package " + filename + " is " + (include ? "enabled." : "disabled."));
                    }
                }
                catch (Exception ex)
                {
                    Logging.Write("Error in loading settings. Settings cannot be loaded." + CoreClass.devNote + ex.ToString());
                }
            }

            Logging.Write("Settings loaded.");
        }

        public string PresetImportRead(MIXElement root)
        {
            string notFound = "";

            foreach (Package package in Packages)
            {
                package.Include = false;
                package.State = 0;
            }

            MIXElement Packagess = root.Element("Packages");

            foreach (MIXElement xPkg in Packagess.Elements("Package"))
            {
                string filename = xPkg.Attribute("FileName").Value;
                string selected = xPkg.Attribute("Selected")?.Value;

                if (selected != null && selected == "false")
                    continue;

                Package pkg = Packages.Where(p => p.Name != noName && p.Internal_LoadData.FileName.ToLower() == filename.ToLower()).SingleOrDefault();

                if (pkg == null)
                    notFound += (notFound != "" ? ", " : "") + filename;

                if (pkg != null)
                {
                    pkg.Include = true;
                    pkg.State = 1;

                    IEnumerable<MIXElement> options = xPkg.Element("Options")?.Elements("Option");
                    if (options != null)
                    {
                        foreach (MIXElement opt in options)
                        {
                            string optID = opt.Attribute("ID").Value;

                            foreach (PackageOption packageOption in pkg.Options)
                            {
                                if (packageOption.OptionID == optID)
                                    packageOption.OptionSelected = int.Parse(opt.Value);
                            }
                        }
                    }
                }
            }

            VerifySelectedPackages();

            return notFound;
        }

        public void MoveBINModpacks()
        {
            if (Directory.Exists(Helpers.BaseDir + FCModifiedFiles))
            {
                DirectoryInfo d = new DirectoryInfo(Helpers.BaseDir);
                
                IEnumerable<FileInfo> packedModifiedFiles = d.GetFilesByExtensions(".bin");
                foreach (FileInfo file in packedModifiedFiles)
                {
                    try
                    {
                        if (file.Name.StartsWith("_" + FCShortCode + "_"))
                        {
                            File.Move(file.FullName, Helpers.BaseDir + FCModifiedFiles + DS + Path.GetFileName(file.FullName));
                        }
                    }
                    catch (Exception ex)
                    {
                        Logging.Write(devNote + ex.ToString());
                    }
                }
            }
        }

        //****************************************************************************************************************************************

        /*
        Return codes and their meanings
        0 - Default exit code.
        100 - Bad launch params!
        101 - Some package was not loaded correctly.
        102 - A package is for different game.
        103 - Game directory is not writable.
        104 - A package has own ModifiedFiles folder.
        200 - Selected game directory has bad game version.
        201 - Game directory was not found. Try verify files.
        202 - Game data looks broken. Verify files.
        203 - Mod Installer was not able to read game data files.
        204 - It looks the game got an update. Mod Installer doesn't have support of it.
        205 - Backup of game data files is broken, so it was removed. Verify files.
        206 - An error happened during reading game data files.
        207 - It looks the game got an update or Mod Installer had small tweak.
        208 - Game data files aren't complete. Verify files.
        209 - Mod Installer can't write to game files.
        210 - Game data folder doesn't exist.
        300 - Game files restored.
        400 - There is a collision in packages.
        REMOVED 401 - Patch files are missing.
        REMOVED 402 - Can't pack packages.
        REMOVED 403 - Mod Installer can't write to game files.
        404 - There were some duplicated IDs in configs.
        405 - There was an error during packing.
        406 - Packing was cancelled.
        407 - Error occured during processing replace packages.
        */

        private bool isDev = false;

        private void CMD_Exit(int code)
        {
            Logging.Write("Exit: " + code.ToString());

            if (isDev)
            {
                Console.WriteLine("Press any key to exit");
                Console.ReadKey();
            }

            Environment.Exit(code);
        }

        public static void CMD_Main_Static(string[] args)
        {
            Logging.Write("");
            Logging.Write("*****************************************************************");
            Logging.Write("Mod Installer Command Line");
            Logging.Write("  Current version: " + version);
            Logging.Write("*****************************************************************");

            for (int index = 0; index < args.Length; index += 1)
            {
                if (Path.GetFileName(args[index]).StartsWith("_") && args[index].EndsWith(".bin"))
                {
                    CMD_UnpackModifiedFiles(args[index]);
                    Environment.Exit(0);
                }
                if (args[index].EndsWith("_prepacked"))
                {
                    CMD_Prepacked_Create(args[index]);
                    Environment.Exit(0);
                }
                else if (args[index].EndsWith(".prepacked.xml"))
                {
                    CMD_Prepacked_Unpack(args[index]);
                    Environment.Exit(0);
                }
                if (args[index].EndsWith("info_replace.xml"))
                {
                    BinaryInfoReplaceSerialize(args[index]);
                    Environment.Exit(0);
                }
                /*else if (args[index].EndsWith("info_replace.bin"))
                {
                    FileStream fs = File.OpenRead(args[index]);
                    MemoryStream ms = BinaryInfoReplaceDeserialize(fs);
                    File.WriteAllBytes("info_replace_c.xml", ms.ToArray());
                    Environment.Exit(0);
                }*/
                else if (args[index].EndsWith("info_replace.bin"))
                {
                    Brainfuck.GenerateBinary(args[index]);
                    Environment.Exit(0);
                }
                /*else if (args[index].EndsWith("info_replace.bf"))
                {
                    FileStream fs = File.OpenRead(args[index]);

                    MemoryStream ms = new();
                    fs.CopyTo(ms);
                    ms.Seek(0, SeekOrigin.Begin);
                    ms = new(Brainfuck.DecodeBinary(ms.ToArray()));

                    ms = BinaryInfoReplaceDeserialize(ms);
                    File.WriteAllBytes("info_replace_c.xml", ms.ToArray());
                    Environment.Exit(0);
                }*/
            }
        }

        public void CMD_Main(string[] args)
        {
            Logging.Write("INFO: Mod Installer launched in user-less mode.");

            GameType currentGame = GameType.Invalid;

            Arguments commandLine = new(args);

            isDev = commandLine["devstuff"] != null;
            bool settingsLoaded = false;
            bool presetLoaded = false;

            if (commandLine["settings"] != null)
            {
                foreach (var sf in settingsFiles)
                {
                    if (commandLine["settings"].StartsWith(sf) && File.Exists(Helpers.BaseDir + sf + settingsFileExt))
                    {
                        LoadSettings(sf);
                        settingsLoaded = true;

                        for (int i = 0; i < settingsFiles.Length; i++)
                            if (sf.Contains(settingsFiles[i]))
                                currentGame = (GameType)i;
                    }
                }
            }

            if (commandLine["preset"] != null)
            {
                MIXDocument xDocument = MIXDocument.Load(commandLine["preset"]);
                MIXElement root = xDocument.Element("ModInstallerPreset");

                currentGame = (GameType)int.Parse(root.Element("GameType").Value);

                presetLoaded = true;
            }

            if (commandLine["game"] != null)
            {
                currentGame = commandLine["game"].GameTypeFromString();
            }

            if (isDev)
            {
                Logging.Write("Launched DEV stuff.");
                currentGame = CMD_DevStuffSelGame();
            }

            if (commandLine["md5mi"] != null || currentGame == GameType.MI)
            {
                FCShortCode = "MI";
                CMD_CalculateMD5();
                CMD_Exit(0);
            }

            if (((commandLine["game"] == null && !isDev) || currentGame == GameType.Invalid) && !settingsLoaded && !presetLoaded)
            {
                Logging.Write("Bad launch params!");
                CMD_Exit(100);
            }

            if (currentGame == GameType.FarCry2) Logging.Write("CMD is running for FC2.");
            if (currentGame == GameType.FarCry3) Logging.Write("CMD is running for FC3.");
            if (currentGame == GameType.FarCry4) Logging.Write("CMD is running for FC4.");
            if (currentGame == GameType.FarCryPrimal) Logging.Write("CMD is running for FCP.");
            if (currentGame == GameType.FarCryNewDawn) Logging.Write("CMD is running for ND.");
            if (currentGame == GameType.FarCry5) Logging.Write("CMD is running for FC5.");
            if (currentGame == GameType.FarCry6) Logging.Write("CMD is running for FC6.");

            Init(currentGame);
            DetectLaunchLocation(async () => { await Task.FromResult(0); }, async () => { await Task.FromResult(0); });
            availableLanguages = new();

            if (isDev)
            {
                CMD_DevStuff();
                CMD_Exit(0);
            }

            if (!settingsLoaded)
            {
                if (commandLine["path"] != null)
                {
                    FatPath = commandLine["path"].ToLowerInvariant().Replace("bin" + DS + FCExe.ToLowerInvariant(), FCDataPath + FCMainModifyFile + ".fat");
                    Logging.Write("INFO: Got patch path from launch param.");
                }
                else
                {
                    Logging.Write("Bad launch params!");
                    CMD_Exit(100);
                }
            }

            if (!WritePermissionA())
                CMD_Exit(103);

            if (commandLine["hashes"] != null)
            {
                CreateGameHashes();
                CMD_Exit(0);
            }

            multithreadPkgErrorPackages = "";
            multithreadPkgDifferentGame = "";
            multithreadPkgParentDir = "";

            Logging.Write("Loading packages...");
            LoadPackagesC();
            Logging.Write("Packages loaded.");

            if (multithreadPkgErrorPackages != "")
            {
                Logging.Write("Error during loading a package. CMD can't continue.");
                CMD_Exit(101);
            }

            if (multithreadPkgDifferentGame != "")
            {
                Logging.Write("The package is for different game.");
                CMD_Exit(102);
            }

            if (multithreadPkgParentDir != "")
            {
                Logging.Write("The package has own ModifiedFiles folder.");
                CMD_Exit(104);
            }

            if (presetLoaded)
            {
                MIXDocument xDocument = MIXDocument.Load(commandLine["preset"]);
                MIXElement root = xDocument.Element("ModInstallerPreset");

                string notFound = PresetImportRead(root);

                if (notFound != "")
                    Logging.Write("Packages " + notFound + " from preset were not found.");
            }

            if (!settingsLoaded && !presetLoaded)
            {
                if (commandLine["packages"] != null)
                {
                    Logging.Write("Selecting packages based on launch param.");

                    foreach (var p in Packages)
                        p.Include = false;

                    string[] lnPackages = commandLine["packages"].Split(';');

                    foreach (string lnPackage in lnPackages)
                    {
                        string[] lnPkg = lnPackage.Split('|');

                        var pkg = Packages.Where(a => a.Internal_LoadData.FileName.ToLower() == lnPkg[0].ToLower() && a.Name != noName).SingleOrDefault();
                        if (pkg != null)
                        {
                            pkg.Include = true;

                            if (lnPkg.Length == 2)
                            {
                                string[] optParams = lnPkg[1].Split(',');
                                foreach (string optParam in optParams)
                                {
                                    string[] optParamS = optParam.Split('=');

                                    foreach (PackageOption packageOption in pkg.Options)
                                    {
                                        if (packageOption.OptionID == optParamS[0])
                                            packageOption.OptionSelected = int.Parse(optParamS[1]);
                                    }
                                }
                            }
                        }
                    }

                    VerifySelectedPackages();
                }
            }

            CMD_VerifyPatchFiles();

            if (commandLine["restore"] != null)
            {
                CMD_RestorePatchFiles();
                CMD_Exit(300);
            }

            int returnedVal = Pack(true);

            if (returnedVal == 1) // collisions in packages
                CMD_Exit(400);
            /*
            if (returnedVal == 2) // patch files are missing
                CMD_Exit(401);

            if (returnedVal == 3) // enable pack hash
                CMD_Exit(402);
            
            if (returnedVal == 4) // permissions
                CMD_Exit(403);
            */
            if (returnedVal == 5) // duplicated IDs
            {
                List<string> dplPkgs = replacerEngine.ConfigIDCheckerDuplicated.Distinct().ToList();
                dplPkgs.RemoveAll(item => item == null);
                string dupls_in_pkgs = string.Join(", ", dplPkgs.ToArray());

                Logging.Write("Duplicated IDs: " + dupls_in_pkgs);

                CMD_Exit(404);
            }
            if (returnedVal == 6) // an error
                CMD_Exit(405);

            if (returnedVal == 100) // success
            {
                CMD_Exit(0);
            }

            if (returnedVal == 0) // cancelled
                CMD_Exit(406);

            if (returnedVal == 7) // replace error
                CMD_Exit(407);
        }

        private void CMD_RestorePatchFiles()
        {
            Logging.Write("Restoring patch files...");

            IEnumerable<string> files = Directory.EnumerateFiles(FatPath.Replace(FCMainModifyFile + ".fat", ""), "*" + fatBakExt, SearchOption.AllDirectories);

            bool restoreAvail = false;
            foreach (string file in files)
                if (!file.Contains(".skippack"))
                    restoreAvail = true;

            bool isBinaryReplaced = RestoreBinaryBackup(0);

            if (restoreAvail || isBinaryReplaced)
            {
                Logging.Write("FAT files were changed, restoring original files...");

                foreach (string file in files)
                {
                    if (!file.Contains(".skippack"))
                    {
                        string fatFile = file.Replace(fatBakExt, "");
                        string datFile = fatFile.Replace(".fat", ".dat");
                        string skippackFile = fatFile + ".skippack" + fatBakExt;

                        if (File.Exists(fatFile) && File.Exists(datFile))
                        {
                            RestoreOnlyRtroBakBackup(file, datFile, fatFile);
                            Logging.Write(fatFile + " was restored.");
                        }

                        long _a = 0;
                        CreateSkipPack(2, skippackFile, ref _a);
                    }
                }

                if (isBinaryReplaced)
                {
                    if (RestoreBinaryBackup(1))
                    {
                        // error - files are blocked
                        Logging.Write("Error during restoring binary backups.");
                    }
                }

                FC4PatchFix(false);
                InstalledPackagesOps(1);
                InstallStateOp(2);

                Logging.Write("Restoring done.");

                CMD_VerifyPatchFiles();
            }
            else
            {
                Logging.Write("No files changed.");
            }
        }

        private void CMD_VerifyPatchFiles()
        {
            int possibleError = VerifyPatchFiles();

            if (possibleError > 0 && possibleError != 11 && possibleError != 12)
                InstalledPackagesOps(1);

            if (possibleError == 1)
                CMD_Exit(200);

            if (possibleError == 2 || possibleError == 11)
                CMD_Exit(201);

            if (possibleError == 3)
                CMD_Exit(202);

            if (possibleError == 4)
                CMD_Exit(203);

            if (possibleError == 5)
                CMD_Exit(204);

            if (possibleError == 6)
                CMD_Exit(205);

            if (possibleError == 8)
                CMD_Exit(206);

            if (possibleError == 9)
                CMD_Exit(207);

            if (possibleError == 10)
                CMD_Exit(208);

            /*if (possibleError == 12)
                CMD_Exit(209);*/

            if (possibleError == 12)
                CMD_Exit(209);

            if (possibleError == 13)
                CMD_Exit(210);
        }

        private void CMD_DevStuff()
        {
            if (CurrentGame == GameType.MI)
            {
                CMD_CalculateMD5();
            }
            else
            {
                Console.WriteLine($"Select an option:{Environment.NewLine}[1] All (pack files way){Environment.NewLine}[2] Create UOTA{Environment.NewLine}[3] Add ParentDir{Environment.NewLine}[4] Add ParentDir for pack files{Environment.NewLine}[5] Create pack files");
                var sel = Console.ReadKey().KeyChar;
                Console.WriteLine("");

                if (sel == '1')
                {
                    //CMD_ParentDir(true);
                    CMD_PackModifiedFiles();
                    CMD_CalculateMD5();
                }
                else if (sel == '2')
                {
                    CMD_CalculateMD5();
                }
                else if (sel == '3')
                {
                    CMD_ParentDir(false);
                }
                else if (sel == '4')
                {
                    CMD_ParentDir(true);
                }
                else if (sel == '5')
                {
                    CMD_PackModifiedFiles();
                }
                else
                {
                    Console.WriteLine("Wrong option.");
                }
            }
        }

        private GameType CMD_DevStuffSelGame()
        {
            string nl = Environment.NewLine;
            Console.WriteLine($"Select a game:{nl}[1] Far Cry 2{nl}[2] Far Cry 3{nl}[3] Far Cry 4{nl}[4] Far Cry Primal{nl}[5] Far Cry 5{nl}[6] Far Cry New Dawn{nl}[7] Far Cry 6{nl}[8] Mod Installer - create MD5");
            var sel = Console.ReadKey().KeyChar;
            Console.WriteLine("");

            if (sel == '1') return GameType.FarCry2;
            else if (sel == '2') return GameType.FarCry3;
            else if (sel == '3') return GameType.FarCry4;
            else if (sel == '4') return GameType.FarCryPrimal;
            else if (sel == '5') return GameType.FarCry5;
            else if (sel == '6') return GameType.FarCryNewDawn;
            else if (sel == '7') return GameType.FarCry6;
            else if (sel == '8') return GameType.MI;
            else
            {
                Console.WriteLine("Wrong option.");
                return GameType.Invalid;
            }
        }

        /// <summary>
        /// Creates md5 file with hashes of A3 packages in each special ModifiedFiles dirs.
        /// </summary>
        private void CMD_CalculateMD5()
        {
            Logging.Write("Calculating MD5 of packages...");

            MIXDocument xDocument = MIXDocument.Load(Helpers.BaseDir + "UOTA" + FCShortCode + ".xml");
            MIXElement xRoot = xDocument.Element("ModInstallerUOTA");
            MIXElement xFiles = xRoot.Element("Files");
            xFiles.RemoveNodes();

            IEnumerable<MIXElement> xSkipOptional = xRoot.Element("SkipOptional").Elements("File");
            List<string> skipOptional = new();
            foreach (MIXElement xSO in xSkipOptional)
            {
                skipOptional.Add(xSO.Value);
            }

            if (FCShortCode == "MI")
            {
                DirectoryInfo cd = new DirectoryInfo(Helpers.BaseDir + MIBinariesFolder);
                IEnumerable<FileInfo> binFiles = cd.GetFiles();
                foreach (FileInfo file in binFiles)
                {
                    string hash = CalculateMD5File(file.FullName, true);
                    string opt = "false";

                    if (skipOptional.Contains(file.Name)) opt = "true";
                    if (skipOptional.Contains(file.Name)) opt = "true";

                    xFiles.Add(new MIXElement("File", new MIXAttribute("Name", MIBinariesFolder + file.Name), new MIXAttribute("MD5", hash), new MIXAttribute("Optional", opt)));
                }

                string[] bsfs = new string[] { MIExeFC2, MIExeFC3, MIExeFC4, MIExeFCP, MIExeFC5, MIExeFCND, MIExeFC6, "FCSavegameManager" };
                foreach (string bsf in bsfs)
                {
                    string fName = bsf + ".exe";
                    string opt = "false";

                    if (skipOptional.Contains(fName)) opt = "true";
                    if (skipOptional.Contains(fName)) opt = "true";

                    if (File.Exists(Helpers.BaseDir + fName))
                    {
                        string hash = CalculateMD5File(Helpers.BaseDir + fName, true);
                        xFiles.Add(new MIXElement("File", new MIXAttribute("Name", fName), new MIXAttribute("MD5", hash), new MIXAttribute("Optional", opt)));
                    }
                }
            }
            else
            {
                DirectoryInfo cd = new DirectoryInfo(Helpers.BaseDir + FCModifiedFiles + DS);
                IEnumerable<FileInfo> packedModifiedFiles = cd.GetFilesByExtensions(".bin");
                foreach (FileInfo file in packedModifiedFiles)
                {
                    if (file.Name.StartsWith("_" + FCShortCode))
                    {
                        string hash = CalculateMD5File(file.FullName, true);

                        string opt = "false";

                        if (skipOptional.Contains(file.Name))
                            opt = "true";

                        xFiles.Add(new MIXElement("File", new MIXAttribute("Name", FCModifiedFiles + "\\" + file.Name), new MIXAttribute("MD5", hash), new MIXAttribute("Optional", opt)));
                    }
                }
            }

            /*IEnumerable<MIXElement> xRules = xRoot.Element("CreateRules").Elements("Rule");
            Dictionary<string, string> rulesOptional = new Dictionary<string, string>();
            Dictionary<string, string> rulesSkip = new Dictionary<string, string>();
            foreach (MIXElement xRule in xRules)
            {
                string n = "";

                if (xRule.Attribute("File") != null)
                    n = xRule.Attribute("File").Value;

                if (xRule.Attribute("Dir") != null)
                    n = xRule.Attribute("Dir").Value;

                rulesOptional.Add(n, xRule.Attribute("Optional").Value);
                rulesSkip.Add(n, xRule.Attribute("Skip").Value);
            }

            if (FCShortCode == "MI")
            {
                DirectoryInfo cd = new DirectoryInfo(Helpers.BaseDir + MIBinariesFolder);
                IEnumerable<FileInfo> binFiles = cd.GetFiles();
                foreach (FileInfo file in binFiles)
                {
                    string hash = CalculateMD5File(file.FullName, true);
                    string opt = "false";

                    if (file.Name == MIDataFileVFC4) opt = "true";
                    if (file.Name == MIDataFileVFCP) opt = "true";

                    xFiles.Add(new MIXElement("File", new MIXAttribute("Name", MIBinariesFolder + file.Name), new MIXAttribute("MD5", hash), new MIXAttribute("Optional", opt)));
                }

                string[] bsfs = new string[] { MIExeFC2, MIExeFC3, MIExeFC4, MIExeFCP, MIExeFC5, MIExeFCND, MIExeFC6 , "FCSavegameManager" };
                foreach (string bsf in bsfs)
                {
                    string fName = bsf + ".exe";

                    if (File.Exists(Helpers.BaseDir + fName))
                    {
                        string hash = CalculateMD5File(Helpers.BaseDir + fName, true);
                        xFiles.Add(new MIXElement("File", new MIXAttribute("Name", fName), new MIXAttribute("MD5", hash), new MIXAttribute("Optional", "false")));
                    }
                }
            }
            else
            {
                DirectoryInfo nextDirs = new DirectoryInfo(Helpers.BaseDir);
                foreach (DirectoryInfo directoryInfo in nextDirs.GetDirectories(FCModifiedFiles + "_*"))
                {
                    if (rulesSkip.ContainsKey(directoryInfo.Name) && rulesSkip[directoryInfo.Name] == "true")
                        continue;

                    string ph = directoryInfo.Name + "\\" + directoryInfo.Name + ".md5";
                    string hashFile = Helpers.BaseDir + ph;

                    if (File.Exists(hashFile) || !onlyUOTA)
                    {
                        IEnumerable<FileInfo> Files = directoryInfo.GetFilesByExtensions("." + dirModifiedFilesExt, "." + dirModifiedFilesExtBin, "." + dirModifiedFilesExtBf, "." + dirModifiedFilesExtRar, "." + dirModifiedFilesExtRarP, "." + dirModifiedFilesExt7zip, "." + dirModifiedFilesExtXml);
                        List<string> hashes = new List<string>();
                        foreach (FileInfo fileInfo in Files)
                        {
                            string ff = directoryInfo.Name + "\\" + fileInfo.Name;

                            if (rulesSkip.ContainsKey(ff) && rulesSkip[ff] == "true")
                                continue;

                            string hash = CalculateMD5File(fileInfo.FullName, true);

                            hashes.Add(hash + " *" + fileInfo.Name);

                            string opt = "false";

                            if (rulesOptional.ContainsKey(fileInfo.Name))
                                opt = rulesOptional[fileInfo.Name];

                            if (rulesOptional.ContainsKey(directoryInfo.Name))
                                opt = rulesOptional[directoryInfo.Name];

                            xFiles.Add(new MIXElement("File", new MIXAttribute("Name", ff), new MIXAttribute("MD5", hash), new MIXAttribute("Optional", opt)));
                        }

                        if (!onlyUOTA)
                            File.WriteAllLines(hashFile, hashes.ToArray());

                        string phHash = CalculateMD5File(hashFile, true);
                        xFiles.Add(new MIXElement("File", new MIXAttribute("Name", ph), new MIXAttribute("MD5", phHash), new MIXAttribute("Optional", "false")));

                        Logging.Write("MD5 for the directory " + directoryInfo.Name + " has been created!");
                    }
                    else
                        Logging.Write("MD5 for the directory " + directoryInfo.Name + " has been skipped because there is no MD5 file!");
                }

                DirectoryInfo cd = new DirectoryInfo(Helpers.BaseDir + FCModifiedFiles + "\\");
                IEnumerable<FileInfo> packedModifiedFiles = cd.GetFilesByExtensions(".bin");
                foreach (FileInfo file in packedModifiedFiles)
                {
                    if (file.Name.StartsWith("_" + FCShortCode))
                    {
                        string hash = CalculateMD5File(file.FullName, true);

                        string opt = "false";

                        if (rulesOptional.ContainsKey(file.Name))
                            opt = rulesOptional[file.Name];

                        xFiles.Add(new MIXElement("File", new MIXAttribute("Name", file.Name), new MIXAttribute("MD5", hash), new MIXAttribute("Optional", opt)));
                    }
                }
            }*/

            //string verHash = sharedFunctions.CalculateMD5File(sharedFunctions.FCVersionFile);
            //xFiles.Add(new XElement("File", new XAttribute("Name", sharedFunctions.FCVersionFile), new XAttribute("MD5", verHash), new XAttribute("Optional", "false")));

            xDocument.Save(Helpers.BaseDir + "UOTA" + FCShortCode + ".xml");

            Logging.Write("Calculating MD5 of packages done.");
        }

        private void CMD_PackModifiedFiles()
        {
            Logging.Write("Packing ModifiedFiles directories...");

            DirectoryInfo nextDirs = new DirectoryInfo(Helpers.BaseDir);
            foreach (DirectoryInfo directoryInfo in nextDirs.GetDirectories(FCModifiedFiles + "_*"))
            {
                Console.Write("Process folder " + directoryInfo.Name + "? [Y/N] ");
                char key = Console.ReadKey().KeyChar;
                Console.WriteLine("");
                if (key == 'y' || key == 'Y')
                {
                    IEnumerable<FileInfo> Files = directoryInfo.GetFilesByExtensions("." + dirModifiedFilesExt, "." + dirModifiedFilesExtBin, "." + dirModifiedFilesExtBf, "." + dirModifiedFilesExtRar, "." + dirModifiedFilesExtRarP, "." + dirModifiedFilesExt7zip, "." + dirModifiedFilesExtXml);

                    string fn = "_" + directoryInfo.Name.Replace("ModifiedFiles", "") + "." + dirModifiedFilesPack; //.Replace("_", "")
                    FileStream binMF = File.Open(Helpers.BaseDir + FCModifiedFiles + DS + fn, FileMode.OpenOrCreate);
                    binMF.WriteValueU32(modpackBin);
                    binMF.WriteByte((byte)CurrentGame);
                    binMF.WriteValueU16(2);
                    binMF.WriteStringZ(File.ReadAllText(Helpers.BaseDir + directoryInfo.Name + DS + "_name.txt"), Encoding.UTF8);
                    binMF.WriteValueS32(Files.Count());

                    Dictionary<string, long> tmp = new Dictionary<string, long>();
                    Dictionary<string, long> offsets = new Dictionary<string, long>();
                    Dictionary<string, long> sizes = new Dictionary<string, long>();
                    Dictionary<string, byte[]> md5s = new Dictionary<string, byte[]>();

                    foreach (FileInfo fileInfo in Files)
                    {
                        binMF.WriteStringZ(fileInfo.Name, Encoding.UTF8);
                        tmp.Add(fileInfo.Name, binMF.Position);
                        binMF.WriteBytes(new byte[16]);
                        binMF.WriteValueS64(0);
                        binMF.WriteValueS64(0);
                    }

                    foreach (FileInfo fileInfo in Files)
                    {
                        string pfName = CMD_EditInfo(fileInfo.FullName, directoryInfo.Name);

                        FileStream f = File.Open(pfName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

                        offsets.Add(fileInfo.Name, binMF.Position);
                        sizes.Add(fileInfo.Name, f.Length);
                        md5s.Add(fileInfo.Name, CalculateMD5FileBinary(pfName));

                        int readCount;
                        byte[] buffer = new byte[1048576];
                        while ((readCount = f.Read(buffer, 0, 1048576)) != 0 && !cancelPacking)
                        {
                            binMF.Write(buffer, 0, readCount);
                        }

                        f.Close();

                        File.Delete(pfName);
                    }

                    foreach (var t in tmp)
                    {
                        binMF.Seek(t.Value, SeekOrigin.Begin);
                        binMF.WriteBytes(md5s[t.Key]);
                        binMF.WriteValueS64(offsets[t.Key]);
                        binMF.WriteValueS64(sizes[t.Key]);
                    }

                    binMF.Close();

                    Logging.Write("Pack for the directory " + directoryInfo.Name + " has been created! Packed to file " + fn);
                }
            }

            Logging.Write("Packing of ModifiedFiles directories done.");
        }

        private string CMD_EditInfo(string inputFile, string folder)
        {
            Logging.Write("Editing info files for package " + Path.GetFileName(inputFile) + "...");

            void ProcessInfo(Stream stream)
            {
                List<string> lines = new();
                var reader = new StreamReader(stream, Encoding.UTF8);
                string l;
                while ((l = reader.ReadLine()) != null)
                {
                    lines.Add(l);
                }

                string parentDir = "_" + folder.Replace("ModifiedFiles", "") + ".bin";

                List<string> outLines = new();

                foreach (string line in lines)
                {
                    var lineT = line.Trim();

                    if (lineT.StartsWith("<PackageInfoReplace"))
                        outLines.Add($"<PackageInfoReplace_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("<PackageInfoBinary"))
                        outLines.Add($"<PackageInfoBinary_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("<PackageInfoScript"))
                        outLines.Add($"<PackageInfoScript_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("<PackageInfo"))
                        outLines.Add($"<PackageInfo_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</PackageInfoReplace"))
                        outLines.Add($"</PackageInfoReplace_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</PackageInfoBinary"))
                        outLines.Add($"</PackageInfoBinary_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</PackageInfoScript"))
                        outLines.Add($"</PackageInfoScript_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</PackageInfo"))
                        outLines.Add($"</PackageInfo_" + infoRootVersions[0] + ">");


                    else if (lineT.StartsWith("<InfoReplace"))
                        outLines.Add($"<InfoReplace_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("<InfoBinary"))
                        outLines.Add($"<InfoBinary_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("<Info"))
                        outLines.Add($"<Info_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</InfoReplace"))
                        outLines.Add($"</InfoReplace_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</InfoBinary"))
                        outLines.Add($"</InfoBinary_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</Info"))
                        outLines.Add($"</Info_" + infoRootVersions[0] + ">");

                    else if (!line.Contains("<ParentDir>"))
                        outLines.Add(line);

                    if (line.Contains("</Description>"))
                        outLines.Add($"  <ParentDir>{parentDir}</ParentDir>");
                }

                stream.SetLength(0);

                StreamWriter sw = new(stream, Encoding.UTF8);
                foreach (string line in outLines)
                    sw.WriteLine(line);

                sw.Close();
            }

            string newFileName = inputFile + ".tmp";
            File.Copy(inputFile, newFileName);

            if (Path.GetExtension(inputFile) == "." + dirModifiedFilesExt)
            {
                ZipArchive zip = ZipFile.Open(newFileName, ZipArchiveMode.Update);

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
                        ProcessInfo(stream);
                    }
                }

                zip.Dispose();
            }

            if (Path.GetExtension(inputFile) == "." + dirModifiedFilesExtXml)
            {
                Stream stream = File.Open(newFileName, FileMode.Open);
                ProcessInfo(stream);
            }

            Logging.Write("Editing info files was successfull.");

            return newFileName;
        }

        private static void CMD_UnpackModifiedFiles(string file)
        {
            Logging.Write("Unpacking " + file + "...");

            FileStream binMF = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read);

            if (binMF.ReadValueU32() != modpackBin)
            {
                Logging.Write("Wrong data in " + file);
                return;
            }

            string folder = file.Replace("." + dirModifiedFilesPack, "");
            Directory.CreateDirectory(folder);

            binMF.ReadByte();
            
            ushort ver = binMF.ReadValueU16();
            if (ver == 2)
            {
                string modpackName = binMF.ReadStringZ(Encoding.UTF8);
                File.WriteAllText(folder + DS + "_name.txt", modpackName);
            }

            uint filesCount = binMF.ReadValueU32();
            for (int i = 0; i < filesCount; i++)
            {
                string pkgName = binMF.ReadStringZ(Encoding.UTF8);
                binMF.ReadBytes(16);
                long pkgOffset = binMF.ReadValueS64();
                long pkgSize = binMF.ReadValueS64();

                using var ff = new PackageFileStream(file, pkgOffset, pkgOffset + pkgSize);
                using FileStream f = File.Open(folder + DS + pkgName, FileMode.OpenOrCreate);

                int readCount;
                byte[] buffer = new byte[1048576];
                while ((readCount = ff.Read(buffer, 0, 1048576)) != 0)
                {
                    f.Write(buffer, 0, readCount);
                }

                f.Close();
                ff.Close();
            }

            binMF.Close();

            Logging.Write("Unpacking of " + file + " finished.");
        }

        /// <summary>
        /// Go trough all ModifiedFiles folders and adds ParentDir tag to each pkg.
        /// </summary>
        private void CMD_ParentDir(bool forBin)
        {
            Logging.Write("Adding ParentDir to packages in ModifiedFiles directories...");

            if (forBin)
                Logging.Write("Adding special ParentDir for using with pack files.");

            void ProcessInfo(Stream stream, string folder)
            {
                List<string> lines = new();
                var reader = new StreamReader(stream, Encoding.UTF8);
                string l;
                while ((l = reader.ReadLine()) != null)
                {
                    lines.Add(l);
                }

                bool hasName = false;
                //bool wasPrimary = false;
                bool isOld = false;
                foreach (string line in lines)
                {
                    if (line.Contains("<Name>")) hasName = true;
                    //if (line.Contains("<Description>")) wasPrimary = true;
                    if (line.Contains("<Info") || line.Contains("<InfoReplace") || line.Contains("<InfoBinary")) isOld = true;
                }

                //if (!wasPrimary) return wasPrimary;

                string parentDir = folder;
                if (forBin)
                    parentDir = "_" + parentDir.Replace("ModifiedFiles", "") + ".bin"; // .Replace("_", "")

                List<string> outLines = new();

                foreach (string line in lines)
                {
                    var lineT = line.Trim();

                    if (line.Contains("<Description>") && !isOld) // && hasName
                    {
                        var result = line.Substring(line.LastIndexOf("<Description>") + 13).Trim();
                        if (result != "")
                        {
                            if (hasName)
                            {
                                outLines.Add("  <Description>");
                                outLines.Add("  " + result);
                            }
                            else
                            {
                                outLines.Add("  <Name>" + result + "</Name>");
                                outLines.Add("  <Description>");
                            }
                        }
                        else
                            outLines.Add(line);
                    }

                    else if (lineT.StartsWith("<PackageInfoReplace"))
                        outLines.Add($"<PackageInfoReplace_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("<PackageInfoBinary"))
                        outLines.Add($"<PackageInfoBinary_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("<PackageInfoScript"))
                        outLines.Add($"<PackageInfoScript_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("<PackageInfo"))
                        outLines.Add($"<PackageInfo_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</PackageInfoReplace"))
                        outLines.Add($"</PackageInfoReplace_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</PackageInfoBinary"))
                        outLines.Add($"</PackageInfoBinary_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</PackageInfoScript"))
                        outLines.Add($"</PackageInfoScript_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</PackageInfo"))
                        outLines.Add($"</PackageInfo_" + infoRootVersions[0] + ">");


                    else if (lineT.StartsWith("<InfoReplace"))
                        outLines.Add($"<InfoReplace_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("<InfoBinary"))
                        outLines.Add($"<InfoBinary_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("<Info"))
                        outLines.Add($"<Info_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</InfoReplace"))
                        outLines.Add($"</InfoReplace_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</InfoBinary"))
                        outLines.Add($"</InfoBinary_" + infoRootVersions[0] + ">");

                    else if (lineT.StartsWith("</Info"))
                        outLines.Add($"</Info_" + infoRootVersions[0] + ">");

                    /*
                    else if (line.StartsWith("<PackageInfoReplace"))
                        outLines.Add($"<PackageInfoReplace ReqVer=\"{intVer}\">");

                    else if (line.StartsWith("<PackageInfoBinary"))
                        outLines.Add($"<PackageInfoBinary ReqVer=\"{intVer}\">");

                    else if (line.StartsWith("<PackageInfoScript"))
                        outLines.Add($"<PackageInfoScript ReqVer=\"{intVer}\">");

                    else if (line.StartsWith("<PackageInfo"))
                        outLines.Add($"<PackageInfo ReqVer=\"{intVer}\">");
                    */
                    else if (!line.Contains("<ParentDir>"))
                        outLines.Add(line);

                    if (line.Contains("</Description>"))
                        outLines.Add($"  <ParentDir>{parentDir}</ParentDir>");
                }

                stream.SetLength(0);

                StreamWriter sw = new StreamWriter(stream, Encoding.UTF8);
                foreach (string line in outLines)
                    sw.WriteLine(line);

                sw.Close();

                //return wasPrimary;
            }

            DirectoryInfo nextDirs = new DirectoryInfo(Helpers.BaseDir);
            foreach (DirectoryInfo directoryInfo in nextDirs.GetDirectories(FCModifiedFiles + "_*"))
            {
                Console.Write("Process folder " + directoryInfo.Name + "? [Y/N] ");
                char key = Console.ReadKey().KeyChar;
                Console.WriteLine("");
                if (key == 'y' || key == 'Y')
                {
                    IEnumerable<FileInfo> files = directoryInfo.GetFilesByExtensions("." + dirModifiedFilesExt);
                    foreach (FileInfo f in files)
                    {
                        DateTime creation = File.GetCreationTime(f.FullName);
                        DateTime modification = File.GetLastWriteTime(f.FullName);

                        ZipArchive zip = ZipFile.Open(f.FullName, ZipArchiveMode.Update);

                        IEnumerable<ZipArchiveEntry> infos = zip.Entries.Where(a =>
                            a.Name.ToLowerInvariant() == "info.xml" ||
                            a.Name.ToLowerInvariant() == "info_replace.xml" ||
                            a.Name.ToLowerInvariant() == "info_binary.xml" ||
                            a.Name.ToLowerInvariant() == "info_script.xml"
                        );

                        //bool wasPrimary = false;
                        foreach (ZipArchiveEntry selInfo in infos)
                        {
                            if (selInfo != null) // && !wasPrimary
                            {
                                Stream stream = selInfo.Open();

                                ProcessInfo(stream, directoryInfo.Name); //wasPrimary = 

                                /*if (wasPrimary)
                                {
                                    break;
                                }*/
                            }
                        }

                        zip.Dispose();

                        File.SetCreationTime(f.FullName, creation);
                        File.SetLastWriteTime(f.FullName, modification);
                    }

                    files = directoryInfo.GetFilesByExtensions("." + dirModifiedFilesExtXml);
                    foreach (FileInfo f in files)
                    {
                        DateTime creation = File.GetCreationTime(f.FullName);
                        DateTime modification = File.GetLastWriteTime(f.FullName);

                        Stream stream = File.Open(f.FullName, FileMode.Open);
                        ProcessInfo(stream, directoryInfo.Name);

                        File.SetCreationTime(f.FullName, creation);
                        File.SetLastWriteTime(f.FullName, modification);
                    }

                    Logging.Write("Directory " + directoryInfo.Name + " has been processed!");
                }
            }

            Logging.Write("Adding ParentDir to packages in ModifiedFiles directories done.");
        }

        /// <summary>
        /// Create prepacked file with many files and save it next to the source dir.
        /// </summary>
        /// <param name="inputDir">Path to a directory which will be prepacked.</param>
        private static void CMD_Prepacked_Create(string inputDir)
        {
            if (!inputDir.EndsWith("_prepacked") || !Directory.Exists(inputDir))
            {
                Logging.Write("Bad directory path.");
                return;
            }

            Logging.Write("Creating prepacked file " + inputDir + "...");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Compress the prepacked file? It can reduce package size.");
            Console.WriteLine("Press Y to compress, N for not");
            Console.ResetColor();
            ConsoleKeyInfo key = Console.ReadKey();
            bool compress = key.Key == ConsoleKey.Y;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Is the prepacked for Far Cry 2?");
            Console.WriteLine("Press Y to compress, N for not");
            Console.ResetColor();
            key = Console.ReadKey();
            bool fc2 = key.Key == ConsoleKey.Y;

            string prepackedFilename = inputDir.Replace("_prepacked", "") + ".prepacked";

            MIXDocument xDocument = new MIXDocument(new MIXDeclaration("1.0", "utf-8", "yes"));
            MIXElement root = new MIXElement("Prepacked");
            root.Add(new MIXAttribute("Compress", compress ? "true" : "false"));

            var outputDat = File.Open(prepackedFilename + "." + (compress ? "tmp" : "dat"), FileMode.OpenOrCreate);
            outputDat.SetLength(0);
            outputDat.Seek(0, SeekOrigin.Begin);
            outputDat.Seek(outputDat.Position.Align(16), SeekOrigin.Begin);

            string[] files = Directory.GetFiles(inputDir, "*.*", SearchOption.AllDirectories);

            int cntAll = files.Count();
            int cnt = 0;
            foreach (string file in files)
            {
                cnt++;

                byte[] bytes = File.ReadAllBytes(file);

                /*byte[] tmp = new byte[K4os.Compression.LZ4.LZ4Codec.MaximumOutputSize(bytes.Length)];
                int compressedSize = K4os.Compression.LZ4.LZ4Codec.Encode(bytes, tmp, K4os.Compression.LZ4.LZ4Level.L00_FAST);
                bytes = new byte[compressedSize];
                Array.Copy(tmp, bytes, compressedSize);*/

                long offset = outputDat.Position;

                outputDat.Write(bytes, 0, bytes.Length);
                outputDat.Seek(outputDat.Position.Align(16), SeekOrigin.Begin);

                string filename = file.Replace(inputDir, "").TrimStart('\\').TrimStart('/');
                filename = filename.Replace('\\', DS).Replace('/', DS).ToLowerInvariant();

                ulong hash = Helpers.FileNameToHash(filename, fc2 ? GameType.FarCry2 : GameType.FarCry6);

                MIXElement xFile = new MIXElement("File");
                xFile.Add(new MIXAttribute("Name", filename));
                xFile.Add(new MIXAttribute("Hash", hash.ToString()));
                xFile.Add(new MIXAttribute("Offset", offset.ToString()));
                xFile.Add(new MIXAttribute("Length", bytes.Length.ToString()));
                root.Add(xFile);

                Logging.Write($"[{cnt}/{cntAll}] Added file: " + filename);
            }

            xDocument.AddRoot(root);
            xDocument.Save(prepackedFilename + ".xml");

            if (compress)
            {
                Logging.Write("Compressing...");

                outputDat.Seek(0, SeekOrigin.Begin);
                using var target = K4os.Compression.LZ4.Streams.LZ4Stream.Encode(File.Create(prepackedFilename + ".dat"), K4os.Compression.LZ4.LZ4Level.L00_FAST);
                outputDat.CopyTo(target);
                target.Close();

                Logging.Write("Compressed.");
            }

            outputDat.Close();

            if (compress)
                File.Delete(prepackedFilename + ".tmp");

            Logging.Write("Prepacked file created.");
        }

        /// <summary>
        /// Unpacks prepacked file into same location as source file.
        /// </summary>
        /// <param name="inputFile">Path to a prepacked file which will be unpacked.</param>
        private static void CMD_Prepacked_Unpack(string inputFile)
        {
            string datfile = inputFile.Replace(".xml", ".dat");

            if (!File.Exists(inputFile) || !File.Exists(datfile) || !inputFile.EndsWith(".prepacked.xml") || !datfile.EndsWith(".prepacked.dat"))
            {
                Logging.Write("Bad file path.");
                return;
            }

            Logging.Write("Unpacking prepacked file " + inputFile + "...");

            string dirname = Path.GetDirectoryName(inputFile);
            dirname = dirname + DS + Path.GetFileName(inputFile).Replace(".prepacked.xml", "") + "_prepacked" + DS;

            MIXDocument doc = MIXDocument.Load(inputFile);
            MIXElement root = doc.Element("Prepacked");

            bool compress = root.Attribute("Compress")?.Value == "true";

            FileStream dat;
            if (compress)
            {
                Logging.Write("Decompressing...");

                dat = File.Open(datfile + ".tmp", FileMode.OpenOrCreate);
                using var source = K4os.Compression.LZ4.Streams.LZ4Stream.Decode(File.OpenRead(datfile));
                source.CopyTo(dat);

                Logging.Write("Decompressed.");
            }
            else
                dat = File.Open(datfile, FileMode.Open);

            dat.Seek(0, SeekOrigin.Begin);

            IEnumerable<MIXElement> files = root.Elements("File");
            int cntAll = files.Count();
            int cnt = 0;
            foreach (MIXElement ff in files)
            {
                cnt++;

                string name = dirname + ff.Attribute("Name").Value;
                long offset = long.Parse(ff.Attribute("Offset").Value);
                int length = int.Parse(ff.Attribute("Length").Value);

                byte[] bytes = new byte[length];

                dat.Seek(offset, SeekOrigin.Begin);
                dat.Read(bytes, 0, length);

                if (!Directory.Exists(Path.GetDirectoryName(name)))
                    Directory.CreateDirectory(Path.GetDirectoryName(name));

                File.WriteAllBytes(name, bytes);

                Logging.Write($"[{cnt}/{cntAll}] Unpacked file: " + ff.Attribute("Name").Value);
            }

            dat.Flush();
            dat.Close();

            if (compress)
                File.Delete(datfile + ".tmp");

            Logging.Write("Unpacking done.");
        }
    }
}
