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
using System.Collections.Generic;
using System.Linq;

namespace ModInstallerDataCore
{
    public class Package
    {
        public readonly PackageLoadData Internal_LoadData;

        public Package(PackageLoadData loadData)
        {
            Internal_LoadData = loadData;
        }

        public int ID { get; set; }

        public bool DefaultInclude { get; set; }

        public bool Include { get; set; }

        //public string Filename { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string HeaderPicture1 { get; set; }

        public string HeaderPicture2 { get; set; }

        public string HeaderPicture3 { get; set; }

        public string Header1 { get; set; }

        public string Header2 { get; set; }

        public string Header3 { get; set; }

        public List<PackageDependency> Dependencies { get; set; }

        public bool DependencyHasOption { get; set; }

        public string Category { get; set; }

        public string OwnCategory { get; set; }

        public string Author { get; set; }

        public List<PackageFile> Files { get; set; }

        public bool FilesOptionsVars { set; get; }

        public List<OnlyOne> OnlyOne { get; set; }

        public List<string> CannotBeEnabledWith { get; set; }

        public int ListItemIndex { get; set; }

        /// <summary>
        /// 0 - package not selected;
        /// 1 - package is selected;
        /// 2 - package is in collision with another
        /// </summary>
        public int State { get; set; }

        public bool ReplaceMissingFile { get; set; }

        public bool Plus18 { get; set; }

        //public string Internal_ModifiedFilesDir { get; set; }

        //public List<string> Internal_PrepackedFiles { get; set; }

        public List<string> Games { set; get; }

        // ******************************************************

        public Package Internal_ParentPackage { get; set; }

        public List<Package> Internal_ChildrenPackages { set; get; }

        // ******************************************************
        public bool IsReplacePackage { get; set; }

        public List<PkgReplace> Replaces { set; get; }

        //public List<string> RequiredFile { get; set; }

        //public List<MIXElement> Replace { get; set; }

        //public List<string> RequiredFileOmit { set; get; }

        public IEnumerable<MIXElement> Templates { get; set; }

        // ******************************************************

        public bool OptionForFileExist { get; set; }

        private List<PackageOption> _options;

        public List<PackageOption> Options
        {
            get
            {
                if (Name == CoreClass.noName)
                {
                    return Internal_ParentPackage.Options;
                }
                else
                {
                    return _options;
                }
            }
            set
            {
                if (Name == CoreClass.noName)
                {
                    throw new Exception("Setting for children packages is not allowed.");
                }
                else
                {
                    _options = value;
                }
            }
        }

        // ******************************************************
        public bool IsBinaryPackage { get; set; }

        public string BinaryReplaceFile { get; set; }

        public List<BinaryReplace> BinaryReplaces { get; set; }

        public List<RsrcReplace> RsrcReplaces { get; set; }

        // ******************************************************

        public bool IsScriptPackage { get; set; }

        public List<PackageScriptFile> ScriptFiles { get; set; }

        // ******************************************************

        private Dictionary<string, DiceRoll> _dice;

        public Dictionary<string, DiceRoll> Dice
        {
            get
            {
                if (Name == CoreClass.noName)
                {
                    return Internal_ParentPackage.Dice;
                }
                else
                {
                    return _dice;
                }
            }
            set
            {
                if (Name == CoreClass.noName)
                {
                    throw new Exception("Setting for children packages is not allowed.");
                }
                else
                {
                    _dice = value;
                }
            }
        }

        public void RollDice()
        {
            if (Dice != null && Dice.Any() && Name != CoreClass.noName)
            {
                Random rnd = new();
                foreach (KeyValuePair<string, DiceRoll> dr in Dice)
                {
                    dr.Value.Selected = rnd.NextLong(dr.Value.Min, dr.Value.Max);
                }
            }
        }

        // ******************************************************

        private Dictionary<string, PkgComputeData> _computeDatas;

        public Dictionary<string, PkgComputeData> ComputeDatas
        {
            get
            {
                if (Name == CoreClass.noName)
                {
                    return Internal_ParentPackage.ComputeDatas;
                }
                else
                {
                    return _computeDatas;
                }
            }
            set
            {
                if (Name == CoreClass.noName)
                {
                    throw new Exception("Setting for children packages is not allowed.");
                }
                else
                {
                    _computeDatas = value;
                }
            }
        }

        public void ComputeData()
        {
            if (ComputeDatas != null && ComputeDatas.Any() && Name != CoreClass.noName)
            {
                foreach (KeyValuePair<string, PkgComputeData> dr in ComputeDatas)
                {
                    //if (dr.Value.Process == "WwiseFNV")
                    //    dr.Value.ComputedData = Helpers.WwiseFNV(ReplaceAllVariables(dr.Value.Value)).ToString();

                    if (dr.Value.Process == "WwiseMediaID" || dr.Value.Process == "WwiseFNV") // merged due to possible duplicated FNV hashes
                    {
                        static int randNum()
                        {
                            var rnd = new Random();
                            var num = rnd.Next(100, 1000000);

                            if (CoreClass.WwiseMediaIDs.Contains(num) || CoreClass.WwiseMediaIDsBfr.Contains(num)) return randNum();

                            CoreClass.WwiseMediaIDsBfr.Add(num);

                            return num;
                        }

                        dr.Value.ComputedData = randNum().ToString();
                    }
                }
            }
        }

        // ******************************************************

        /// <summary>
        /// Get selected option value for option ID.
        /// </summary>
        /// <param name="optionID"></param>
        /// <returns>Selected option value for ID.</returns>
        public string GetSelectedOptionValue(string optionID, int optionValueIndex)
        {
            PackageOption po = Options.Where(o => o.OptionID == optionID).FirstOrDefault();
            if (po == null) return null;
            return po.OptionValues[po.OptionSelected][optionValueIndex];
        }

        /// <summary>
        /// Check if option has conditions. If so, process them.
        /// </summary>
        /// <param name="optID"></param>
        /// <param name="optVal"></param>
        /// <returns>True if condition is met, false if not.</returns>
        public bool OptionConditions(string optID, string optVal, int optValIndx)
        {
            if (optID == "")
            {
                string pkgSelOptVal = GetSelectedOptionValue("0", optValIndx);
                if (optVal != pkgSelOptVal)
                    return false;
            }
            else
            {
                string pkgSelOptVal = GetSelectedOptionValue(optID, optValIndx);

                string[] reqFlOptArr = optVal.Split(',');
                bool cont = false;

                foreach (string reqFlOpt in reqFlOptArr)
                {
                    string reqFlOptCln = reqFlOpt[1..];

                    if (reqFlOpt.StartsWith("!"))
                    {
                        if (pkgSelOptVal == reqFlOptCln)
                            cont = true;
                    }
                    else if (reqFlOpt.StartsWith(">") || reqFlOpt.StartsWith("<"))
                    {
                        int pkgSelOptValInt = int.Parse(pkgSelOptVal);
                        int reqFlOptClnInt = int.Parse(reqFlOptCln);

                        if (reqFlOpt.StartsWith(">"))
                            if (pkgSelOptValInt <= reqFlOptClnInt)
                                cont = true;

                        if (reqFlOpt.StartsWith("<"))
                            if (pkgSelOptValInt >= reqFlOptClnInt)
                                cont = true;
                    }
                    else
                        if (pkgSelOptVal != reqFlOpt)
                        cont = true;
                }

                if (cont)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Replaces all options IDs with their selected values.
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns>Replaced option IDs with their selected values in filePath</returns>
        /*public string FileOptionVarReplace(string filePath)
        {
            if (FilesOptionsVars || true)
            {
                if (Options != null)
                {
                    foreach (PackageOption po in Options)
                    {
                        foreach (var oo in po.OptionValues)
                        {
                            for (int i = 0; i < oo.Count; i++)
                            {
                                string selVal = GetSelectedOptionValue(po.OptionID, i);
                                string sd = "{" + po.OptionID + (i == 0 ? "" : "|" + i.ToString()) + "}";
                                filePath = filePath.Replace(sd.ToLower(), selVal).Replace(sd, selVal);
                            }
                        }
                    }
                }
            }

            return filePath;
        }*/

        public string GetOptionForDeprecated(string optID, int optVal)
        {
            if (Options != null)
            {
                foreach (var po in Options)
                {
                    if (po.OptionID == optID)
                    {
                        return po.OptionValues[po.OptionSelected][optVal];
                    }
                }
            }

            return "";
        }

        public string ReplaceAllVariables(string sourceStr, bool replaceDice = true, bool acceptAnyCase = false)
        {
            string n = sourceStr;
            n = ReplaceVarOpt(n, acceptAnyCase);
            n = ReplaceVarCompute(n, acceptAnyCase);
            if (replaceDice) n = ReplaceVarDice(n, acceptAnyCase);
            return n;
        }

        private string ReplaceVarOpt(string sourceStr, bool acceptAnyCase)
        {
            if (sourceStr != null && Options != null)
                if (sourceStr.Contains('{') && sourceStr.Contains('}'))
                    foreach (PackageOption opt in Options)
                        for (int i = 0; i < opt.OptionValues[opt.OptionSelected].Count; i++)
                        {
                            string kk = "{" + opt.OptionID + (i == 0 ? "" : "|" + i.ToString()) + "}";
                            sourceStr = sourceStr.Replace(kk, opt.OptionValues[opt.OptionSelected][i]); //.Replace(kk, opt.OptionValues[opt.OptionSelected][i]);
                            if (acceptAnyCase) sourceStr = sourceStr.Replace(kk.ToLower(), opt.OptionValues[opt.OptionSelected][i]);
                        }

            return sourceStr;
        }

        private string ReplaceVarDice(string sourceStr, bool acceptAnyCase)
        {
            if (sourceStr != null && Dice != null)
                if (sourceStr.Contains('{') && sourceStr.Contains('}'))
                    foreach (KeyValuePair<string, DiceRoll> key in Dice)
                        if (sourceStr.Contains("{" + key.Key + "}") || (acceptAnyCase && sourceStr.Contains("{" + key.Key.ToLower() + "}")))
                        {
                            sourceStr = sourceStr.Replace("{" + key.Key + "}", Dice[key.Key].Selected.ToString());
                            if (acceptAnyCase) sourceStr = sourceStr.Replace("{" + key.Key.ToLower() + "}", Dice[key.Key].Selected.ToString());
                        }

            return sourceStr;
        }

        private string ReplaceVarCompute(string sourceStr, bool acceptAnyCase)
        {
            if (sourceStr != null && ComputeDatas != null)
                if (sourceStr.Contains('{') && sourceStr.Contains('}'))
                    foreach (KeyValuePair<string, PkgComputeData> key in ComputeDatas)
                        if (sourceStr.Contains("{" + key.Key + "}") || (acceptAnyCase && sourceStr.Contains("{" + key.Key.ToLower() + "}")))
                        {
                            sourceStr = sourceStr.Replace("{" + key.Key + "}", ComputeDatas[key.Key].ComputedData);
                            if (acceptAnyCase) sourceStr = sourceStr.Replace("{" + key.Key.ToLower() + "}", ComputeDatas[key.Key].ComputedData);
                        }

            return sourceStr;
        }
    }

    public class DiceRoll
    {
        public ulong Min { set; get; }

        public ulong Max { set; get; }

        public ulong Selected { set; get; }
    }

    public class PkgComputeData
    {
        public string Value { set; get; }

        public string Process { set; get; }

        public string ComputedData { set; get; }
    }

    public class PkgReplace
    {
        public List<string> RequiredFile { get; set; }

        public MIXElement Replace { get; set; }

        public bool CanBeOmitted { set; get; }

        public bool CanBeUsed(Package parentPackage)
        {
            if (parentPackage.Options != null)
            {
                // *************************************************************************************************************
                // DEPRECATED
                MIXAttribute requiredFilesOption = Replace.Attributes().Where(a => a.Name.StartsWith("Option") && a.Name != "Option").FirstOrDefault();
                if (requiredFilesOption != null)
                {
                    string optID = requiredFilesOption.Name.ToString().Replace("Option", "");

                    if (!parentPackage.OptionConditions(optID, requiredFilesOption.Value, 0))
                        return false;
                }
                // *************************************************************************************************************

                requiredFilesOption = Replace.Attributes().Where(a => a.Name == "Option").FirstOrDefault();
                if (requiredFilesOption != null)
                {
                    string[] valP = requiredFilesOption.Value.Split('|');

                    if (!parentPackage.OptionConditions(valP[0], valP[1], valP.Length > 2 ? int.Parse(valP[2]) : 0))
                        return false;
                }
            }

            return true;
        }
    }

    public class OnlyOne
    {
        public string ActiveOption { set; get; }

        public string Value { set; get; }
    }

    public class BinaryReplace
    {
        public byte[] Find { get; set; }

        public byte[] Replace { get; set; }

        public List<int> WhichOccurence { set; get; }

        public Dictionary<string, bool> Files { set; get; }

        public string OptionID { get; set; }

        public string OptionVal { get; set; }

        public int OptionValIndx { get; set; }
    }

    public class Category
    {
        public string ID { get; set; }

        public int ListID { get; set; }

        public string Name { get; set; }

        public bool IsCollapsed { get; set; }
    }

    public class PackageDependency
    {
        public string Name { get; set; }

        public DepAction Action { set; get; }

        public string OptionID { set; get; }

        public string OptionVal { set; get; }

        public int OptionValIndx { get; set; }

        public List<string> Packages { get; set; }

        public enum DepAction
        {
            Nothing = 0,
            OR = 1,
            AND = 2,
            Optional = 3
        }

        public bool IsAllowedByOption(Package parentPackage)
        {
            if (parentPackage.Options != null && OptionID != null)
            {
                if (parentPackage.GetSelectedOptionValue(OptionID, OptionValIndx) != OptionVal)
                {
                    return false;
                }
            }

            return true;
        }
    }

    public class PackageFile
    {
        public string Source { get; set; }

        public string Target { get; private set; }

        public void SetTarget(string target, GameType gameType)
        {
            Target = target;
            TargetHash = Helpers.FileNameToHash(target, gameType);
        }

        public ulong TargetHash { get; private set; } = 0;

        public string FromDatFile { get; set; }

        public List<string> ToDatFile { get; set; }

        public bool Overwrite { get; set; }

        public bool Prepacked { get; set; }

        public string OptionID { get; set; }

        public string OptionVal { get; set; }

        public int OptionValIndx { get; set; }

        public bool Internal_AlternativePackageFile { get; set; }

        //public string Internal_PackageFileName { get; set; }

        //public string Internal_ModifiedFilesDir { get; set; }

        //public long Internal_Offset { get; set; }

        //public PackageLoadData Internal_LoadData { get; set; }

        public Package Internal_ParentPackage { get; set; }

        public List<string> Internal_PrepackedFiles { get; set; }

        public bool External { get; set; }

        /// <summary>
        /// Creates copy of instance with replaced vars of options with selected values.
        /// </summary>
        /// <param name="parentPkg">Parent package</param>
        /// <returns>Copied class in new instance</returns>
        public PackageFile MakeCopy(Package parentPkg, GameType gameType)
        {
            PackageFile pf = new();

            pf.Source = parentPkg.ReplaceAllVariables(Source, false, true);
            pf.SetTarget(parentPkg.ReplaceAllVariables(Target, false, true), gameType);

            pf.ToDatFile = ToDatFile;
            pf.FromDatFile = FromDatFile;
            pf.Overwrite = Overwrite;
            pf.Prepacked = Prepacked;
            pf.OptionID = OptionID;
            pf.OptionVal = OptionVal;
            pf.Internal_AlternativePackageFile = Internal_AlternativePackageFile;
            //pf.Internal_PackageFileName = Internal_PackageFileName;
            //pf.Internal_ModifiedFilesDir = Internal_ModifiedFilesDir;
            //pf.Internal_Offset = Internal_Offset;

            /*PackageLoadData data = new();
            data.FileName = parentPkg.Internal_LoadData.FileName;
            data.IsStream = parentPkg.Internal_LoadData.IsStream;
            data.ParentObject = parentPkg.Internal_LoadData.ParentObject;
            data.StreamOffset = parentPkg.Internal_LoadData.StreamOffset;
            data.StreamSize = parentPkg.Internal_LoadData.StreamSize;
            pf.Internal_LoadData = data;*/

            pf.Internal_ParentPackage = parentPkg;

            return pf;
        }

        public string SortToDatFilesStr()
        {
            List<string> toDatFiles = new List<string>(ToDatFile);
            toDatFiles.Sort();
            return "$" + string.Join("$", toDatFiles.ToArray());
        }
    }

    public class PackageOption
    {
        public string OptionID;
        public int OptionInternalID;
        public string OptionName;
        public List<string> OptionNames;
        public List<List<string>> OptionValues;
        public int OptionSelected;

        public PackageOption()
        {
            OptionID = "0";
            OptionInternalID = 0;
            OptionName = "";
            OptionNames = new();
            OptionValues = new();
            OptionSelected = 0;
        }
    }

    public class PackageScriptFile
    {
        public string Source { get; set; }

        public string OptionID { get; set; }

        public string OptionVal { get; set; }

        public int OptionValIndx { get; set; }

        public string[] Hash { get; set; }
    }

    public class ManifestEntry
    {
        public List<string> ToDatFile { get; set; }

        public bool External { set; get; }
    }

    public class RsrcReplace
    {
        public Dictionary<string, bool> Files { set; get; }

        public string OptionID { get; set; }

        public string OptionVal { get; set; }

        public int OptionValIndx { get; set; }

        public string RscFileName { set; get; }

        public string FolderName { set; get; }

        public int RscFolder { set; get; }

        public int ResID { set; get; }
    }

    public class ModPackInfo
    {
        public ushort Version { set; get; }

        public string Name { set; get; }

        public GameType GameType { set; get; }

        public int PackagesCount { set; get; }
    }
}
