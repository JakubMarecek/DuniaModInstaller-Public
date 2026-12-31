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

using ModInstallerDataCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;

namespace ModInstallerData
{
    public class LangRepl : Dictionary<string, string>
    {
        public LangRepl() : base() { }
    }

    public class Languages
    {
        public static Dictionary<int, string> language;

        /// <summary>
        /// Get localized string by its ID.
        /// </summary>
        /// <param name="stringID">String ID</param>
        /// <param name="replaces">Optional in-string replace values.</param>
        /// <returns></returns>
        public static string GetString(int stringID, LangRepl replaces = null)
        {
            try
            {
                language.TryGetValue(stringID, out string text);

                if (text == null || text == "")
                    text = "Missing string!";

                if (replaces != null)
                    foreach (KeyValuePair<string, string> repl in replaces)
                    {
                        text = text.Replace(":" + repl.Key + ":", repl.Value.ToString());
                    }

                return text;
            }
            catch (Exception)
            {
                return "Error!";
            }
        }

        /// <summary>
        /// Find all localization files and parse them.
        /// </summary>
        /// <param name="currentLanguage">Two letter ISO name of language. If set, this language will be selected.</param>
        /// <returns></returns>
        public static void LoadLanguage(IEnumerable<MIXElement> langConfig, ref string currentLanguage)
        {
            CultureInfo tCurrentCulture = Thread.CurrentThread.CurrentCulture;
            Logging.Write("System language ISO: " + tCurrentCulture.TwoLetterISOLanguageName);

            if (currentLanguage == "detect") currentLanguage = "";

            try
            {
                string filename = "";

                string defaultLang = langConfig.Where(a => a.Attribute("default")?.Value == "1").Single().Attribute("file").Value;

                ZipArchive archive = ZipFile.OpenRead(ModInstallerDataCore.Helpers.BaseDir + ModInstallerDataCore.CoreClass.MIBinariesFolder + CoreClass.MIDataFile);

                foreach (MIXElement lang in langConfig)
                {
                    ZipArchiveEntry file = archive.Entries.Where(a => a.FullName == lang.Attribute("file").Value).Single();

                    Stream stream = file.Open();
                    MIXDocument tLangFile = MIXDocument.Load(stream);

                    MIXElement tInfo = tLangFile.Element("ModInstallerLanguage").Element("Info");

                    string tIso = tInfo.Element("ISO").Value;
                    string tName_en = tInfo.Element("NameEN").Value;

                    if (Path.GetFileNameWithoutExtension(file.Name).ToLowerInvariant() != tName_en.ToLowerInvariant())
                    {
                        Logging.Write("Language file " + file.Name + " doesn't have right format!");
                    }

                    if ((currentLanguage != "" && currentLanguage == tIso) || (currentLanguage == "" && tCurrentCulture.TwoLetterISOLanguageName == tIso))
                        filename = file.FullName;
                }

                if (filename == "")
                    filename = defaultLang;

                ZipArchiveEntry langFileEntry = archive.Entries.Where(a => a.FullName == filename).Single();
                Stream langFileStream = langFileEntry.Open();
                MIXDocument langFile = MIXDocument.Load(langFileStream);
                MIXElement root = langFile.Element("ModInstallerLanguage");

                MIXElement info = root.Element("Info");

                string name_en = info.Element("NameEN").Value;

                if (Path.GetFileNameWithoutExtension(langFileEntry.Name).ToLowerInvariant() != name_en.ToLowerInvariant())
                {
                    Logging.Write("Language file " + langFileEntry.Name + " doesn't have right format!");
                    return;
                }

                IEnumerable<MIXElement> strings = root.Element("Strings").Descendants("string");

                language = new Dictionary<int, string>();

                foreach (MIXElement strElement in strings)
                {
                    if (strElement.Attribute("id").Value.Length == 5)
                        language.Add(int.Parse(strElement.Attribute("id").Value), strElement.Value.Replace("\\n", Environment.NewLine));
                }

                currentLanguage = info.Element("ISO").Value;

                IEnumerable<MIXElement> elPackages = root.Element("Packages")?.Elements("Package");
                if (elPackages != null)
                {
                    ModInstallerDataCore.Languages.PackagesLang = new();
                    foreach (MIXElement elPackage in elPackages)
                    {
                        LanguagePackage lp = new();
                        lp.Name = elPackage.Element("Name").Value;
                        lp.Description = elPackage.Element("Description").Value;

                        IEnumerable<MIXElement> elOptions = elPackage.Element("Options").Elements("Option");
                        if (elOptions != null)
                        {
                            lp.Options = new();
                            foreach (MIXElement elOption in elOptions)
                            {
                                LanguagePackageOption lpo = new();
                                lpo.Name = elOption.Attribute("Name").Value;

                                IEnumerable<MIXElement> elOptionsVals = elOption.Elements("option");
                                if (elOptionsVals != null) lpo.Vals = new();
                                foreach (MIXElement elOptionVal in elOptionsVals)
                                {
                                    lpo.Vals.Add(elOptionVal.Value);
                                }

                                lp.Options.Add(elOption.Attribute("ID").Value, lpo);
                            }
                        }

                        ModInstallerDataCore.Languages.PackagesLang.Add(elPackage.Attribute("FileName").Value.ToLowerInvariant(), lp);
                    }
                }

                // fill missing strings with english
                ZipArchiveEntry langFileEntryE = archive.Entries.Where(a => a.FullName == defaultLang).Single();
                Stream langFileStreamE = langFileEntryE.Open();
                MIXDocument langFileE = MIXDocument.Load(langFileStreamE);

                IEnumerable<MIXElement> stringsE = langFileE.Root.Element("Strings").Descendants("string");
                foreach (MIXElement strElement in stringsE)
                {
                    string id = strElement.Attribute("id").Value;
                    if (id.Length == 5 && !language.ContainsKey(int.Parse(id)))
                        language.Add(int.Parse(strElement.Attribute("id").Value), strElement.Value.Replace("\\n", Environment.NewLine));
                }

                archive.Dispose();
            }
            catch (Exception ex)
            {
                Logging.Write(CoreClass.devNote + "Error when loading language." + Environment.NewLine + ex.ToString());
            }
        }

        /// <summary>
        /// Get all available languages.
        /// </summary>
        /// <returns></returns>
        public static List<LanguageClass> GetAllLanguages(IEnumerable<MIXElement> langConfig)
        {
            List<LanguageClass> outData = new();

            try
            {
                ZipArchive archive = ZipFile.OpenRead(ModInstallerDataCore.Helpers.BaseDir + ModInstallerDataCore.CoreClass.MIBinariesFolder + CoreClass.MIDataFile);

                foreach (MIXElement lang in langConfig)
                {
                    ZipArchiveEntry file = archive.Entries.Where(a => a.FullName == lang.Attribute("file").Value).Single();

                    Stream stream = file.Open();
                    MIXDocument tLangFile = MIXDocument.Load(stream);

                    MIXElement tInfo = tLangFile.Element("ModInstallerLanguage").Element("Info");

                    outData.Add(new()
                    {
                        Name = tInfo.Element("Name").Value,
                        NameEN = tInfo.Element("NameEN").Value,
                        Author = tInfo.Element("Author").Value,
                        ISO = tInfo.Element("ISO").Value,
                        Version = tInfo.Element("Version").Value
                    });
                }

                archive.Dispose();
            }
            catch (Exception ex)
            {
                Logging.Write(CoreClass.devNote + "Error when loading languages." + Environment.NewLine + ex.ToString());
            }

            return outData;
        }
    }
}
