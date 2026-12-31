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

using Gibbed.Dunia2.FileFormats;
using Gibbed.IO;
using SharpCompress;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ModInstallerDataCore
{
    public class ReplacerEngine
    {
        private readonly static string[] OasisIDDuplicatesFC6 = new string[] { "0x4CB9566A", "0xD5B007D0", "942451", "942452" };
        private readonly static string[] OasisIDDuplicatesFC3 = new string[] { "0x39235D60", "0x0DDD6463", "0x3C39E5B4", "0x8CFE4378", "0xE22A5882", "0xF712D635", "0xFAA8FFDA", "0xA7C0A3D0", "0xC139DE1B", "0xB605B23E", "0x3DC8CCB3", "0xB18090A4", "0x6F788C2B", "0xBD5B3508", "0x55CDF2AF", "0x2F3CAECD", "0x5F1B9396", "0x42B8808E", "0xDB6B39DB", "0xE3092862", "0x52EFE829", "0x6EE2D770", "0xEBDCF053", "0x3EC2D93E", "0xCDE8D446", "0xA6D3DD8F", "0x6ADF2E0A", "0x3D86CE15", "0xCAC90662", "0x5AEDE805", "0x917307D9", "0x87DAF62E", "0x0781A928", "0xE82C5081", "0x417D566B", "0xC6EA64B7", "0x3CB0BC30", "0xC1FE34EE", "0xEABB0B44", "0xECB9B42A", "0x4E80268F", "0xA81513DF", "0x091AD190", "0x3BA796E1", "0x2E09275C", "0x8DB237F8", "0x3FB600F8", "0x101ADE0E", "0x21968944", "0x6F5733A7", "0x880B39CF", "0x7002D856", "0x8C743864", "0x20B88557", "0x62F0F309", "0x0A67A2B7", "0x7BE2F174", "0xE1BB9CD6", "0x0F01ADF1", "0xEE2454EB", "0x0A744BA2", "0xB330C921", "0x46C434E2", "0xB924D927", "0x2C5B01C9", "0x394E2B30", "0x5661C19C", "0x8B8798B6", "0xE0EA2F55", "0x86B38CDF", "0xD75D3437", "0x060076C9", "0x401F23B3", "0x6CD75F49", "0xD6F464F2", "0x06383E56", "0x091C7DCB", "0xFABD78B2", "0x9DAC8F0F", "0xBC44273B", "0x08D3E386", "0x3F44B846", "0xA5338158", "0x16D6AB35", "0x095B8319", "0x05D22466", "0x0F0E3225", "0xEF579EF5", "0x322AE182", "0xDCAE91AD", "0xBAD31C37", "0x15129B19", "0x948E58ED", "0xA5631361", "0x4C8A8EE1", "0xBD354F3E", "0x379E763A", "0x63A4FCCE", "0xCDD18ADB", "0x78E917F0", "0x785589FD", "0x5FD47FB6", "0xE404947B", "0xC3C8BBE3", "0x1D1892CD", "0x8B621CDB", "0xA71C9C52", "0x5A2C8E63", "0x5CC115F3", "0x6E676B83", "0xCC821037", "0x7A7F3998", "0x862D5410", "0xC14DBEC1", "0xE37E31A5", "0xC78DC9E4", "0xDB423832", "0x767BD0C9", "0xA987E4EA", "0x198D7666", "0x456CC072", "0xCD6B3C1D", "0x3E9906C1", "0x65C074B4", "0xE3331AE9", "0x38251ED3", "0xDB0A9570", "0xC2E72AE1", "0x5BE032BA", "0xF9C9525D", "0x76F4854F", "0x6F6AC5F7", "0xD5ACAFCA", "0xCFD24FA6", "0x6B92F61D" };
        private readonly static string[] OasisIDDuplicatesFC4 = new string[] { "0x372FC14A", "0x4742EE91", "0x76E5893C", "0x85965333", "0x73E22C14", "0x52EC6672", "0x86425BF1", "0xD3965F2A", "0x1E26A271", "0xA4E64F9E", "0x46105F9B", "0xDBC28B23", "0xAAE82632", "0x59C6A9DA", "0xA92B3DCC", "0x02DFA135", "0xD5CFB7A5", "0x1316F217", "0x690E2BE4", "0x09866A93", "0x39235D60", "0x0DDD6463", "0x3C39E5B4", "0x8CFE4378", "0xE22A5882", "0xF712D635", "0xFAA8FFDA", "0xA7C0A3D0", "0xC139DE1B", "0xB605B23E", "0x3DC8CCB3", "0xB18090A4", "0x6F788C2B", "0xBD5B3508", "0x55CDF2AF", "0x5F1B9396", "0x42B8808E", "0xDB6B39DB", "0xE3092862", "0x52EFE829", "0x6EE2D770", "0xEBDCF053", "0x3EC2D93E", "0xCDE8D446", "0xA6D3DD8F", "0x6ADF2E0A", "0x3D86CE15", "0x5AEDE805", "0x917307D9", "0x87DAF62E", "0x0781A928", "0xE82C5081", "0x417D566B", "0xC6EA64B7", "0x3CB0BC30", "0xC1FE34EE", "0xEABB0B44", "0xCC7256ED", "0xECB9B42A", "0x4E80268F", "0xA81513DF", "0x091AD190", "0xE746EDCE", "0x4A22470F", "0x581197D0", "0x88E09564", "0x16623A03", "0x53B6F393", "0xE3FDB323", "0x880B39CF", "0x7002D856", "0x8C743864", "0x20B88557", "0x62F0F309", "0xEE2454EB", "0x0A744BA2", "0x12A44839", "0x9D9242CA", "0x629F1E07", "0x07455408", "0x135BFA5E", "0x69735639", "0x908F3B29", "0x55E81F90", "0x606A3BEB", "0x795463A4", "0x2082B6E8", "0x1E8171FC", "0xC048678C", "0xACB75CF6", "0xE404947B", "0xC3C8BBE3", "0x030F00A2", "0x67420542", "0xFD1F12CB", "0x595387C0", "0xE7A87812", "0x2176BB10", "0xE7B53994", "0x35AA47BA", "0x3C084167", "0x5CC115F3", "0x6E676B83", "0xCC821037", "0x7A7F3998", "0x862D5410", "0xC14DBEC1", "0xE37E31A5", "0xC78DC9E4", "0xDB423832", "0xF20A46DC", "0x44052824", "0xC2074D3E", "0x5A84E882", "0x2D06DD89", "0x462E8F6E", "0x08100C45", "0x585B171F", "0x2E1078CB", "0x2F2AD485", "0xCD4DB6C9", "0xD3C9A6AF", "0x962BFD6E", "0xBA0F1D87", "0xCE194476", "0x2108B230", "0x58AC683D", "0x9B91BFDB", "0x5BA9EC44", "0x586E8052", "0x36260E28", "0xFB5D8CDB", "0x6F5733A7", "0x98EAA776", "0xAC42224F", "0x3F6BFDFE", "0x2CD6ECF7", "0x6B0A3FF3", "0xB7A40796", "0xAB0EC05D", "0x8303CA4E", "0x607913F1", "0xB7BEC873", "0x3C425460", "0xF2F53C8B", "0x6A038449", "0xDC29191A", "0xA433409D", "0x9ADEAD02", "0x6BA3743C", "0x83ABD9FE", "0x380C40FB", "0x6FF127D0" };
        private readonly static string[] OasisIDDuplicatesFCP = new string[] { "0xCEA393D7", "0x20E425DF", "0xED3EC073", "0x9F0CE026", "0xDA448869", "0xD334A04B", "0x12D981D7", "0xCBCD0AFA", "0x80F23798", "0xAD823928", "0xF818C6F5", "0x8F27A07A", "0xEAF7576F", "0xA5101F32", "0x3C194E88", "0x4B1E7E1E", "0x5070EF88", "0x0074A240", "0xA95B54CD", "0xD8A0A8BE", "0x85965333", "0x73E22C14", "0x52EC6672", "0x86425BF1", "0xD3965F2A", "0x1E26A271", "0xA4E64F9E", "0x46105F9B", "0xDBC28B23" };
        private readonly static string[] OasisIDDuplicates = new string[] { "0x1316F217", "0x17CEC449", "0x1E26A271", "0x51E0FA42", "0x52EC6672", "0x59C6A9DA", "0x690E2BE4", "0x73E22C14", "0x85965333", "0x86425BF1", "0xA92B3DCC", "0xAAE82632", "0xB01176A4", "0xD5CFB7A5", "0xD66E599F", "0xDBC28B23", "0x09A1AEA2", "0x248816C8", "0x5C377CF0", "0x711EC49A", "0x932D6566", "0xC6BBB734", "0x0CF24ABD", "0xF9160999", "0x0DDD6463", "0x39235D60", "0x3C39E5B4", "0x3D86CE15", "0x3DC8CCB3", "0x3EC2D93E", "0x52EFE829", "0x6ADF2E0A", "0x6EE2D770", "0x6F788C2B", "0x8CFE4378", "0x917307D9", "0xA6D3DD8F", "0xA7C0A3D0", "0xB18090A4", "0xDB6B39DB", "0xE3092862", "0xF712D635", "0xFAA8FFDA", "0x02DFA135", "0x0AC94AD2", "0x462E8F6E", "0x4742EE91", "0x762B3376", "0x76E5893C", "0x7A7F3998", "0xC14DBEC1", "0xE37E31A5", "0x22917810", "0x5AEDE805", "0x245E889F", "0x395BB827", "0xA2CAFA31", "0xEF025B3A", "0xF2076B82", "0x484232A6", "0xB9576327", "0xB11C6623", "0xB817F7FB", "0x5CC115F3", "0x6E676B83", "0x862D5410", "0xC78DC9E4", "0xCC821037", "0xDB423832", "0xE66F25A3", "0x08100C45", "0x31123117", "0x47D68610", "0x534A61B2", "0x585B171F", "0x5CE8700A", "0x42B8808E", "0x55CDF2AF", "0x5F1B9396", "0xABA1C503", "0x659B51A6", "0xD1063096", "0xE6F415A6" };
        private readonly static string[] OasisIDDuplicatesND = new string[] { "0x1316F217", "0x17CEC449", "0x51E0FA42", "0x52EC6672", "0x59C6A9DA", "0x690E2BE4", "0x73E22C14", "0x85965333", "0x86425BF1", "0xA92B3DCC", "0xAAE82632", "0xD5CFB7A5", "0xD66E599F", "0xDBC28B23", "0x484232A6", "0x0D0EAEB4", "0xF4814021", "0xB817F7FB", "0x5CC115F3", "0x6E676B83", "0x7A7F3998", "0x862D5410", "0xC78DC9E4", "0xCC821037", "0xDB423832", "0x08100C45", "0x31123117", "0x47D68610", "0x534A61B2", "0x585B171F", "0x5CE8700A", "0xABA1C503" };
        public ConcurrentBag<string> ConfigIDCheckerDuplicated;
        public string[] ErrorInReplacer = null;
        private GameType CurrentGame;

        public ReplacerEngine(GameType currentGame)
        {
            CurrentGame = currentGame;

            ConfigIDCheckerDuplicated = new ConcurrentBag<string>();
        }

        /// <summary>
        /// Finds duplicated IDs in some main and mostly edited config files.
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="convertedXML"></param>
        /// <param name="bof"></param>
        /// <param name="isOasis"></param>
        /// <param name="isRML"></param>
        public void ConfigIDChecker(string fileName, MIXDocument convertedXML, BinaryObjectFile bof, bool isOasis, bool isRML, List<Package> Packages)
        {
            if (isRML)
            {
                Dictionary<string, string> search = new Dictionary<string, string>();

                if (fileName.EndsWith(".ndb"))
                {
                    search.Add("Generic", "disLibItemId");
                }

                string tolog = Environment.NewLine;

                foreach (KeyValuePair<string, string> keyValuePair in search)
                {
                    IEnumerable<string> nodes = convertedXML.Root.Descendants(keyValuePair.Key).Attributes(keyValuePair.Value).Select(a => a.Value);
                    List<string> nodes_dupl = nodes.DuplicatesToList();

                    tolog += ConfigIDCheckerHelper(fileName, nodes_dupl, Packages);
                }

                if (search.Count > 0)
                {
                    //ConfigIDCheckerDuplicated += Path.GetFileName(fileName) + ", ";
                    Logging.Write("File " + fileName + " contains more occurences of same ID. Here is list of all duplicated IDs: " + tolog);
                }
            }
            else if (isOasis)
            {
                string[] ignore = null;

                if (CurrentGame == GameType.FarCry3) ignore = OasisIDDuplicatesFC3;
                if (CurrentGame == GameType.FarCry4) ignore = OasisIDDuplicatesFC4;
                if (CurrentGame == GameType.FarCryPrimal) ignore = OasisIDDuplicatesFCP;
                if (CurrentGame == GameType.FarCry5) ignore = OasisIDDuplicates;
                if (CurrentGame == GameType.FarCryNewDawn) ignore = OasisIDDuplicatesND;
                if (CurrentGame == GameType.FarCry6) ignore = OasisIDDuplicatesFC6;

                IEnumerable<string> sections = convertedXML.Root.Elements("section").Attributes("name").Select(a => a.Value);
                List<string> sections_dupl = sections.DuplicatesToList();

                IEnumerable<string> string_enum = convertedXML.Root.Descendants("string").Where(a => !ignore.Contains(a.Attribute("enum").Value)).Attributes("enum").Select(a => a.Value);
                List<string> string_enum_dupl = string_enum.DuplicatesToList();

                IEnumerable<string> string_id = convertedXML.Root.Descendants("string").Where(a => !ignore.Contains(a.Attribute("id").Value)).Attributes("id").Select(a => a.Value);
                List<string> string_id_dupl = string_id.DuplicatesToList();

                //string ccc = string.Join("\", \"", string_enum_dupl.ToArray());

                if (sections_dupl.Any() || string_enum_dupl.Any() || string_id_dupl.Any())
                {
                    string tolog = "";

                    if (sections_dupl.Any())
                    {
                        tolog += Environment.NewLine + "-same ID in section tag: " + Environment.NewLine;
                        tolog += ConfigIDCheckerHelper(fileName, sections_dupl, Packages);
                    }
                    if (string_enum_dupl.Any())
                    {
                        tolog += Environment.NewLine + "-same enum in string tag: " + Environment.NewLine;
                        tolog += ConfigIDCheckerHelper(fileName, string_enum_dupl, Packages);
                    }
                    if (string_id_dupl.Any())
                    {
                        tolog += Environment.NewLine + "-same ID in string tag: " + Environment.NewLine;
                        tolog += ConfigIDCheckerHelper(fileName, string_id_dupl, Packages);
                    }

                    Logging.Write("File " + fileName + " contains more occurences of same ID. Here is list of all duplicated IDs: " + tolog);
                }
            }
            else if (fileName.EndsWith(".dbt.fcb") || fileName.EndsWith(".ndb") || fileName.EndsWith("nomadobjecttemplates_rt.fcb"))
            {
                Dictionary<uint, uint> search = new Dictionary<uint, uint>();

                if (fileName.EndsWith(".dbt.fcb"))
                {
                    search.Add(CRC32.Hash("ManagedObject"), CRC32.Hash("disLibItemId"));
                }
                if (fileName.EndsWith(".ndb"))
                {
                    search.Add(CRC32.Hash("Generic"), CRC32.Hash("disLibItemId"));
                }
                if (fileName.EndsWith("nomadobjecttemplates_rt.fcb"))
                {
                    search.Add(CRC32.Hash("Template"), CRC32.Hash("FullName"));
                }

                IEnumerable<string> fields = bof.Root.GetDescendantFields(search);
                List<string> dupls = fields.DuplicatesToList();

                if (dupls.Any())
                {
                    string tolog = Environment.NewLine;
                    foreach (string id in dupls)
                    {
                        string hexID = id;
                        string intID = BitConverter.ToUInt64(id.StringToByteArray(), 0).ToString();
                        List<string> pkgs = ConfigIDCheckerPkg(fileName, new string[] { hexID, intID }, Packages);

                        tolog += "HEX: " + hexID + ", INT: " + intID + " in packages: " + string.Join(", ", pkgs.ToArray()) + Environment.NewLine;

                        ConfigIDCheckerDuplicated.AddRange(pkgs);
                    }

                    //ConfigIDCheckerDuplicated += Path.GetFileName(fileName) + ", ";
                    Logging.Write("File " + fileName + " contains more occurences of same ID. Here is list of all duplicated IDs: " + tolog);
                }
            }
        }
        private string ConfigIDCheckerHelper(string fileName, List<string> dupl, List<Package> Packages)
        {
            string tolog = "";
            foreach (string id in dupl)
            {
                List<string> pkgs = ConfigIDCheckerPkg(fileName, new string[] { id }, Packages);
                tolog += id + " in packages: " + string.Join(", ", pkgs.ToArray()) + Environment.NewLine;
                ConfigIDCheckerDuplicated.AddRange(pkgs);
            }
            return tolog;
        }

        /// <summary>
        /// Try to find duplicated ID in packages - read whole info_replace.
        /// If the duplicated ID is in converted file, it will return nothing.
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="id">IDs to find</param>
        private List<string> ConfigIDCheckerPkg(string fileName, string[] id, List<Package> Packages)
        {
            List<string> pkgs = new List<string>();

            foreach (Package pkg in Packages)
            {
                if (pkg.Replaces != null)
                    foreach (PkgReplace rpc in pkg.Replaces)
                    {
                        if (rpc.CanBeUsed(pkg) && rpc.RequiredFile.Any(a => pkg.ReplaceAllVariables(a, false, true).Contains(fileName)) && pkg.Include)
                        {
                            bool? found = rpc.Replace?.Descendants().Where(d => id.Contains(d.Value)).Any();

                            if (found == false)
                                found = rpc.Replace?.Descendants().Attributes().Where(d => id.Contains(d.Value)).Any();

                            if (found == false)
                                found = pkg.Templates?.Descendants().Where(d => id.Contains(d.Value)).Any();

                            if (found == false)
                                found = pkg.Templates?.Descendants().Attributes().Where(d => id.Contains(d.Value)).Any();

                            if (found == true)
                                if (!pkgs.Contains(pkg.Internal_LoadData.FileName))
                                    pkgs.Add(pkg.Internal_LoadData.FileName);
                        }
                    }
            }

            /*foreach (Package package in Packages.Where(a => a.RequiredFile != null && a.RequiredFile.Contains(fileName) && a.Include))
            {
                bool? found = package.Replace?.Descendants().Where(d => id.Contains(d.Value)).Any();

                if (found == false)
                    found = package.Replace?.Descendants().Attributes().Where(d => id.Contains(d.Value)).Any();

                if (found == false)
                    found = package.Templates?.Descendants().Where(d => id.Contains(d.Value)).Any();

                if (found == false)
                    found = package.Templates?.Descendants().Attributes().Where(d => id.Contains(d.Value)).Any();

                if (found == true)
                    if (!pkgs.Contains(package.Internal_LoadData.FileName))
                        pkgs.Add(package.Internal_LoadData.FileName);
            }*/

            if (!pkgs.Any()) pkgs.Add("ID probably contains Options, so it can't be found in a source package. Please look at the ID and find it in a package manually.");

            return pkgs;
        }

        /// <summary>
        /// Convert all primaryKey values to binary.
        /// </summary>
        /// <param name="parentObject"></param>
        private void ReplacePackage_MakeBinaryValues(MIXElement parentObject, string file, Package pkg)
        {
            void findAndMakeHash(MIXElement parent)
            {
                try
                {
                    string hashValue = parent.Attribute("hash")?.Value;
                    string nameValue = parent.Attribute("name")?.Value;

                    if (hashValue != null)
                        hashValue = pkg.ReplaceAllVariables(hashValue);

                    if (nameValue != null)
                        nameValue = pkg.ReplaceAllVariables(nameValue);

                    if (hashValue == null)
                        parent.HashUInt = CRC32.Hash(nameValue);
                    else
                        parent.HashUInt = hashValue.ToUInt();
                }
                catch (Exception ex)
                {
                    Logging.Write(file + " - WARNING: Can't parse hash " + parent.Attribute("hash").Value + ". Removing the hash!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!" + Environment.NewLine + CoreClass.devNote + ex.ToString());
                    parent.HashUInt = 0;
                }
            }

            IEnumerable<MIXElement> pkValues = parentObject.Descendants("primaryKey");
            IEnumerable<MIXElement> pkValuesE = parentObject.Descendants("primaryKeyExact");

            var pkVals = pkValues.Concat(pkValuesE);

            foreach (MIXElement pkValue in pkVals)
            {
                findAndMakeHash(pkValue);

                string typeAttr = pkValue.Attribute("type")?.Value;

                if (typeAttr != null)
                    typeAttr = pkg.ReplaceAllVariables(typeAttr);

                if (typeAttr != null && typeAttr != "BinHex")
                {
                    try
                    {
                        FieldType fieldType = FieldTypeConv.FromString(typeAttr);
                        pkValue.ValueBinary = FieldTypeConv.Serialize(fieldType, pkValue.Value);

                        if (pkValue.Attribute("contains") != null)
                            pkValue.ValueBinary = pkValue.ValueBinary[..^1];
                    }
                    catch (Exception ex)
                    {
                        Logging.Write(file + " - WARNING: Wrong parsing primaryKey " + pkValue.Value + ". Removing the primaryKey!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!" + Environment.NewLine + CoreClass.devNote + ex.ToString());
                        pkValue.Remove();
                    }
                }
                else
                {
                    try
                    {
                        pkValue.ValueBinary = pkValue.Value.StringToByteArray();

                        if (pkValue.Attribute("contains") != null)
                            pkValue.ValueBinary = pkValue.ValueBinary[..^1];
                    }
                    catch (Exception ex)
                    {
                        Logging.Write(file + " - WARNING: Wrong bytes in primaryKey " + pkValue.Value + ". Removing the primaryKey!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!" + Environment.NewLine + CoreClass.devNote + ex.ToString());
                        pkValue.Remove();
                    }
                }
            }

            IEnumerable<MIXElement> hashesObjs = parentObject.Descendants("object");
            foreach (MIXElement hash in hashesObjs)
            {
                findAndMakeHash(hash);
            }

            IEnumerable<MIXElement> hashesFlds = parentObject.Descendants("field");
            foreach (MIXElement hash in hashesFlds)
            {
                findAndMakeHash(hash);
            }
        }

        /// <summary>
        /// Check if a file has replace packages.
        /// </summary>
        /// <param name="fileName">Target file name.</param>
        /// <returns>True if a file has replace packages.</returns>
        public bool ReplacePackage_HasReplaces(string fileName, List<Package> Packages)
        {
            // overit todats z split by $ z fileName
            //return Packages.Where(a => a.RequiredFile != null && a.RequiredFile.Contains(fileName) && a.Include).Any();

            return ReqFiles(fileName, Packages).Any();
        }

        /// <summary>
        /// For testing replaces.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="fileFatPath"></param>
        /// <param name="replaceFile"></param>
        /*private void ReplacePackage_DoTest(string file, string fileFatPath, string replaceFile, List<Package> Packages)
        {
            MIXDocument doc = MIXDocument.Load(replaceFile);
            MIXElement root = doc.Element("PackageInfoReplace");

            Package p = new();
            p.Include = true;
            p.RequiredFile = new();
            p.Replace = new List<MIXElement>();
            p.Templates = root.Element("Templates")?.Elements();

            IEnumerable<MIXElement> replaces = root.Element("Replaces").Elements("Replace");
            foreach (MIXElement replace in replaces)
            {
                MIXAttribute requiredFile = replace.Attribute("RequiredFile");
                string[] requiredFiles = requiredFile.Value.Split(',');

                foreach (string reqFile in requiredFiles)
                {
                    string tmp = reqFile.Replace(" ", "");
                    tmp = tmp.Replace("/", "\\");
                    tmp = tmp.Replace("\t", "");
                    p.RequiredFile.Add(tmp.ToLowerInvariant());
                }

                p.Replace.Add(replace);
            }

            Packages.Add(p);

            string newFile = Path.GetFileNameWithoutExtension(file) + "_new" + Path.GetExtension(file);
            string newFileX = Path.GetFileNameWithoutExtension(file) + "_new.xml";

            byte[] bytes = ReplacePackage_ProccessOnFile(fileFatPath, File.ReadAllBytes(file), Packages);
            File.WriteAllBytes(newFile, bytes);

            FileStream fs = File.OpenRead(newFile);
            FileStream fsX = File.Create(newFileX);
            BinaryObjectFile bof = new BinaryObjectFile();
            bof.Deserialize(fs);
            Gibbed.Dunia2.ConvertBinaryObject.Exporting.Export(fsX, bof);

            Environment.Exit(0);
        }*/

        /// <summary>
        /// Do the whole proccess of replacing. Convert, replace, convert.
        /// </summary>
        /// <param name="fileName">Target file name.</param>
        /// <param name="requiredFile">Bytes of target file.</param>
        /// <returns>Bytes of replaced file.</returns>
        public byte[] ReplacePackage_ProccessOnFile(string fileName, byte[] requiredFile, List<Package> Packages)
        {
            bool isOasis = false;
            bool isDepload = false;
            bool isRcache = false;
            bool isSoundInfo = false;
            bool isCombined = false;
            bool isMaterial = false;
            bool isSpBarkManager = false;
            bool isRML = false;
            bool isXML = false;
            bool isBNK = false;
            if (fileName.EndsWith(".oasis.bin")) isOasis = true;
            if (fileName.EndsWith("oasisstrings_compressed.bin")) isOasis = true;
            if (fileName.EndsWith("_depload.dat")) isDepload = true;
            if (fileName.EndsWith(".rcache")) isRcache = true;
            if (fileName.EndsWith("soundinfo.bin")) isSoundInfo = true;
            if (fileName.EndsWith("combinedmovefile.bin")) isCombined = true;
            if (fileName.EndsWith(".material.bin")) isMaterial = true;
            if (fileName.EndsWith("spbarkmanager.xml")) isSpBarkManager = true;
            if (fileName.EndsWith(".xml")) isXML = true;
            if (fileName.EndsWith(".bnk")) isBNK = true;

            byte[] mat = null;
            if (isMaterial)
            {
                int pos = Helpers.BytesIndexOf(requiredFile, new byte[] { 0x6E, 0x62, 0x43, 0x46 }); // nbCF

                mat = requiredFile.Take(pos).ToArray();
                requiredFile = requiredFile.Skip(pos).Take(requiredFile.Length).ToArray();
            }

            Stream streamIn = new MemoryStream(requiredFile);
            Stream streamLoaded = new MemoryStream();
            BinaryObjectFile bof = new BinaryObjectFile();
            MoveBinDataChunkItem moveBinDataChunkItem = null;
            List<DependencyLoaderItem> dependencyLoaderItems = null;
            SoundInfo si = null;
            byte[] outBytes = null;

            isRML = streamIn.ReadValueU8() == 0 && (fileName.EndsWith(".ndb") || fileName.EndsWith(".cseq"));
            streamIn.Seek(0, SeekOrigin.Begin);

            // convert to xml
            if (isOasis)
            {
                //OasisstringsCompressedFileConvert.ConvertBin(streamIn, streamLoaded, CurrentGame);
                OasisNew.OasisDeserialize(streamIn, streamLoaded, CurrentGame);
            }
            else if (isDepload)
            {
                Depload depload = new Depload();
                dependencyLoaderItems = depload.ConvertDat(streamIn);
            }
            else if (isSoundInfo)
            {
                //SoundInfo.ConvertBin(streamIn, streamLoaded);
                si = SoundInfo.Deserialize(streamIn);
            }
            else if (isCombined)
            {
                CCombinedMoveFile cCombinedMoveFile = new CCombinedMoveFile();
                cCombinedMoveFile.ConvertBin(streamIn, CurrentGame, out moveBinDataChunkItem, out bof);
            }
            else if (isSpBarkManager || isXML)
            {
                streamIn.CopyTo(streamLoaded);
            }
            else if (isRML)
            {
                XmlResourceFile xmlResourceFile = new XmlResourceFile();
                xmlResourceFile.FromRML(streamIn, streamLoaded);
            }
            else if (isBNK)
            {
                outBytes = requiredFile;
            }
            else
            {
                bof.Deserialize(streamIn);
                //Gibbed.Dunia2.ConvertBinaryObject.Exporting.Export(streamLoaded, bof);
            }

            streamIn.Close();

            if (streamLoaded.Length > 0)
                streamLoaded.Seek(0, SeekOrigin.Begin);

            /*if (fileName == @"languages\czech\oasisstrings_compressed.bin")
            {
                MemoryStream tmp = new MemoryStream();
                streamLoaded.CopyTo(tmp);
                streamLoaded.Seek(0, SeekOrigin.Begin);
                File.WriteAllBytes("oasisstrings_compressed.xml", tmp.ToArray());
            }*/

            //*********************************************************************************************************************************************************
            //*********************************************************************************************************************************************************

            // process the replacing
            MIXDocument convertedXML = null;
            if (streamLoaded.Length > 0)
                convertedXML = MIXDocument.Load(streamLoaded, fileName);

            List<object> ReplacePackage_NodesToClear;

            IEnumerable<Package> replacePackages = ReqFiles(fileName, Packages);

            foreach (Package replacePackage in replacePackages)
            {
                Logging.Write("ReplacePackage - Starting replace " + replacePackage.Internal_LoadData.FileName + " in " + fileName + "...");
                ReplacePackage_NodesToClear = new List<object>();

                foreach (PkgReplace replaceSingle in replacePackage.Replaces)
                {
                    try
                    {
                        /*string requiredFiles = replaceSingle.Attribute("RequiredFile").Value; //.Where(a => a.Value.Replace("/", "\\").ToLowerInvariant() == fileName);
                        requiredFiles = requiredFiles.Replace("/", "\\").ToLowerInvariant();
                        requiredFiles = replacePackage.ReplaceAllVariables(requiredFiles, false, true);*/

                        if (replaceSingle.RequiredFile.Any(a => replacePackage.ReplaceAllVariables(a, false, true).Contains(fileName)))
                        {
                            //Dictionary<string, List<string>> options = new();

                            /*if (replacePackage.Options != null)
                            {
                                /*foreach (PackageOption po in replacePackage.Options)
                                {
                                    if (po.OptionSelected > po.OptionValues.Count || po.OptionSelected < 0)
                                        po.OptionSelected = 0;

                                    options.Add(po.OptionID, po.OptionValues[po.OptionSelected]);
                                }*

                                // *************************************************************************************************************
                                // DEPRECATED
                                MIXAttribute requiredFilesOption = replaceSingle.Attributes().Where(a => a.Name.StartsWith("Option") && a.Name != "Option").FirstOrDefault();
                                if (requiredFilesOption != null)
                                {
                                    string optID = requiredFilesOption.Name.ToString().Replace("Option", "");

                                    if (!replacePackage.OptionConditions(optID, requiredFilesOption.Value, 0))
                                        continue;
                                }
                                // *************************************************************************************************************

                                requiredFilesOption = replaceSingle.Attributes().Where(a => a.Name == "Option").FirstOrDefault();
                                if (requiredFilesOption != null)
                                {
                                    string[] valP = requiredFilesOption.Value.Split('|');

                                    if (!replacePackage.OptionConditions(valP[0], valP[1], valP.Length > 2 ? int.Parse(valP[2]) : 0))
                                        continue;
                                }
                            }*/

                            if (!replaceSingle.CanBeUsed(replacePackage))
                                continue;

                            var useReplace = new MIXElement(replaceSingle.Replace);

                            ReplacePackage_MakeBinaryValues(useReplace, fileName, replacePackage);



                            List<MIXElement> selTemplates = new();
                            var tt = replacePackage.Templates?.Where(b => b.Attribute("sharedInPkg") == null);
                            if (tt != null)
                                selTemplates.AddRange(tt);

                            List<Package> toGet = new();
                            toGet.Add(replacePackage);
                            if (replacePackage.Internal_ParentPackage == null)
                                toGet = replacePackage.Internal_ChildrenPackages;
                            else
                                toGet = replacePackage.Internal_ParentPackage.Internal_ChildrenPackages;

                            if (toGet != null)
                                foreach (Package child in toGet)
                                {
                                    var sharedTemplates = child.Templates?.Where(b => b.Attribute("sharedInPkg")?.Value == "1");
                                    if (sharedTemplates != null)
                                        foreach (var sharedTemplate in sharedTemplates)
                                        {
                                            var tID = sharedTemplate.Attribute("id").Value;
                                            if (selTemplates.Any(a => a.Attribute("id").Value == tID))
                                                throw new Exception("Cannot make template " + tID + " shared, because there is another template with same ID.");
                                            else
                                                selTemplates.Add(sharedTemplate);
                                        }
                                }



                            if (isOasis)
                                ReplacePackage_ReplaceOasisStrings(useReplace, convertedXML.Root);
                            else if (isDepload && useReplace.Elements("CBinaryResourceContainer")?.Count() > 0)
                                ReplacePackage_ReplaceDepload(useReplace, dependencyLoaderItems);
                            else if (isDepload)
                                ReplacePackage_ReplaceDeploadOld(useReplace, dependencyLoaderItems);
                            else if (isRcache)
                                ReplacePackage_ReplaceRcache(useReplace, convertedXML.Root);
                            else if (isSoundInfo)
                                ReplacePackage_ReplaceSoundInfo(useReplace, ReplacePackage_NodesToClear, si, replacePackage);
                            else if (isSpBarkManager)
                                ReplacePackage_ReplaceSpBarkManager(useReplace, convertedXML.Root);
                            else if (isRML)
                                ReplacePackage_ReplaceRML(useReplace, selTemplates, ReplacePackage_NodesToClear, replacePackage, convertedXML.Root, true);
                            else if (isXML)
                                ReplacePackage_ReplaceRML(useReplace, selTemplates, ReplacePackage_NodesToClear, replacePackage, convertedXML.Root, true);
                            else if (isCombined)
                            {
                                MIXElement perMoveResourceInfos = useReplace.Element("PerMoveResourceInfos");
                                if (perMoveResourceInfos != null)
                                    ReplacePackage_ReplaceCombined(perMoveResourceInfos, moveBinDataChunkItem);

                                MIXElement fcbdata = useReplace.Element("FCBData");
                                if (fcbdata != null)
                                    ReplacePackage_ReplaceObjectFields(fcbdata, ReplacePackage_NodesToClear, selTemplates, replacePackage, bof.Root, true);
                            }
                            else if (isBNK)
                                outBytes = ReplacePackage_ReplaceBNK(useReplace, outBytes, replacePackage);
                            else
                                ReplacePackage_ReplaceObjectFields(useReplace, ReplacePackage_NodesToClear, selTemplates, replacePackage, bof.Root, true);

                            ReplacePackage_ProcessNodesToClear(ReplacePackage_NodesToClear, si);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorInReplacer = new[] { replacePackage.Internal_LoadData.FileName, fileName };

                        Logging.Write("ReplacePackage - An error occured during " + replacePackage.Internal_LoadData.FileName + " in " + fileName + ".");
                        Logging.Write(CoreClass.devNote + ex.ToString());

                        return ""u8.ToArray();
                    }
                }

                if (CoreClass.cancelPacking)
                    return Array.Empty<byte>();
            }

            ReplacePackage_NodesToClear = null;

            ConfigIDChecker(fileName, convertedXML, bof, isOasis, isRML, Packages);

            if (streamLoaded.Length > 0)
            {
                streamIn = new MemoryStream();
                convertedXML.Save(streamIn);
                convertedXML = null;
                streamIn.Seek(0, SeekOrigin.Begin);
            }

            //*********************************************************************************************************************************************************
            //*********************************************************************************************************************************************************

            byte[] output;
            // convert to fcb / bin
            if (isOasis)
            {
                MemoryStream stream = new MemoryStream();

                //OasisstringsCompressedFileConvert.ConvertXml(streamIn, stream, CurrentGame);
                OasisNew.OasisSerialize(streamIn, stream, CurrentGame);

                output = stream.ToArray();
                stream.Dispose();
            }
            else if (isDepload)
            {
                MemoryStream stream = new MemoryStream();

                Depload depload = new Depload();
                depload.ConvertXml(stream, dependencyLoaderItems);

                output = stream.ToArray();
                stream.Dispose();
            }
            else if (isSoundInfo)
            {
                MemoryStream stream = new MemoryStream();

                si.Serialize(stream);

                output = stream.ToArray();
                stream.Dispose();
            }
            else if (isCombined)
            {
                MemoryStream stream = new MemoryStream();

                CCombinedMoveFile cCombinedMoveFile = new CCombinedMoveFile();
                cCombinedMoveFile.ConvertXml(stream, moveBinDataChunkItem, bof, CurrentGame);

                output = stream.ToArray();
                stream.Dispose();
            }
            else if (isSpBarkManager || isXML)
            {
                MemoryStream stream = new MemoryStream();
                streamIn.CopyTo(stream);
                output = stream.ToArray();
                stream.Dispose();
            }
            else if (isRML)
            {
                MemoryStream stream = new MemoryStream();

                XmlResourceFile xmlResourceFile = new XmlResourceFile();
                xmlResourceFile.FromXML(streamIn, stream);

                output = stream.ToArray();
                stream.Dispose();
            }
            else if (isBNK)
            {
                output = outBytes;
            }
            else
            {
                /*var bof2 = new Gibbed.Dunia2.FileFormats.BinaryObjectFile();

                var doc = new XPathDocument(streamIn);
                var nav = doc.CreateNavigator();

                var root = nav.SelectSingleNode("/object");

                var importing = new Gibbed.Dunia2.ConvertBinaryObject.Importing();
                bof2.Root = importing.Import(root);

                MemoryStream stream2 = new MemoryStream();
                bof2.Serialize(stream2);
                output = stream2.ToArray();*/

                MemoryStream stream = new MemoryStream();
                bof.Serialize(stream);
                output = stream.ToArray();
                stream.Dispose();

                if (isMaterial)
                {
                    List<byte> bts = new List<byte>();
                    bts.AddRange(mat);
                    bts.AddRange(output);
                    output = bts.ToArray();
                }
            }

            streamIn.Close();

            //if (fileName == @"generated\nomadobjecttemplates_rt.fcb")
            //    File.WriteAllBytes("nomadobjecttemplates_rt.fcb", output);

            //if (fileName == @"soundbinary\soundinfo.bin")
            //    File.WriteAllBytes("soundinfo.bin", output);

            //if (fileName == @"worlds\fc3_main\generated\entitylibrary.fcb")
            //    File.WriteAllBytes("entitylibrary.fcb", output);

            //if (fileName == @"languages\czech\oasisstrings_compressed.bin")
            //    File.WriteAllBytes("oasisstrings_compressed.bin", output);

            //if (fileName == @"databases\generic\characterabilitylist.ndb")
            //    File.WriteAllBytes("characterabilitylist.ndb", output);

            //if (fileName == @"generated\worlds\fc6_main\levels\f4\worldsectors\worldsector_14314.data.fcb")
            //    File.WriteAllBytes("worldsector_14314.data.fcb", output);

            //File.WriteAllBytes("a.fcb", output);

            //if (fileName == @"patch.dbt.fcb")
            //    File.WriteAllBytes("a.fcb", output);

            Logging.Write("ReplacePackage - " + fileName + " finished.");

            return output;
        }

        /// <summary>
        /// Internal function of replacer - heard of it.
        /// </summary>
        /// <param name="parentObject"></param>
        /// <param name="nodesToClear"></param>
        /// <param name="templates"></param>
        /// <param name="docParent"></param>
        /// <param name="first"></param>
        private void ReplacePackage_ReplaceObjectFields(MIXElement parentObject, List<object> nodesToClear, IEnumerable<MIXElement> templates, Package pkg, BinaryObject docParent = null, bool first = false)
        {
            IEnumerable<MIXElement> objects = parentObject.Elements("object");

            foreach (MIXElement obj in objects)
            {
                /*IEnumerable<XElement> conditions = obj.Elements("condition");

                foreach (XElement condition in conditions)
                {
                    IEnumerable<XElement> docObjectsS = docParent.Descendants("field").Where(e => e.Attribute("hash").Value == condition.Attribute("hash").Value && e.Value == condition.Value);
                    if (docObjectsS.Count() == 0) continueCond = false;
                }*/

                IEnumerable<MIXElement> pkValues = obj.Elements("primaryKey").ToList();
                IEnumerable<MIXElement> pkValuesE = obj.Elements("primaryKeyExact").ToList();

                //string primaryKeyValue = obj.Elements("field").FirstOrDefault(el => el.Attribute("primaryKey")?.Value == "1")?.Value;
                //string primaryKeyHash = obj.Elements("field").FirstOrDefault(el => el.Attribute("primaryKey")?.Value == "1")?.Attribute("hash").Value;

                List<BinaryObject> docObjects = new List<BinaryObject>();
                //Dictionary<XElement, XElement> duplicated = new Dictionary<XElement, XElement>();
                List<KeyValuePair<BinaryObject, BinaryObject>> duplicated = new List<KeyValuePair<BinaryObject, BinaryObject>>();

                if (pkValues.Any() || pkValuesE.Any())
                {
                    //IEnumerable<BinaryObject> docObjectsS = docParent.GetDescendantChild(obj.Attribute("hash").Value.ToUInt()); // && e.Element("field").Value == primaryKeyValue && e.Element("field").Attribute("hash").Value == primaryKeyHash
                    IEnumerable<BinaryObject> docObjectsS = null;

                    if (pkValues.Any())
                        docObjectsS = docParent.GetDescendantChild(obj.HashUInt);

                    if (pkValuesE.Any())
                        docObjectsS = docParent.Children.Where(c => c.NameHash == obj.HashUInt);

                    foreach (BinaryObject docObj in docObjectsS)
                    {
                        var pkValuesT = pkValues.Concat(pkValuesE);
                        foreach (MIXElement pkValue in pkValuesT)
                        {
                            bool isDu = false;

                            bool primaryKeyMakeDuplicate = pkValue.Attribute("makeParentDuplicate")?.Value == "1";
                            if (primaryKeyMakeDuplicate)
                            {
                                KeyValuePair<uint, byte[]> a = docObj.Fields.Where(e => Helpers.ByteArrayCompare(e.Value, pkValue.ValueBinary) && e.Key == pkValue.HashUInt).SingleOrDefault();
                                if (a.Key > 0)
                                {
                                    /*BinaryObject mdEl = new BinaryObject
                                    {
                                        Position = -10,
                                        NameHash = docObj.NameHash
                                    };
                                    mdEl.Children.AddRange(docObj.Children);
                                    mdEl.Fields.AddRange(docObj.Fields);*/

                                    // bylo tu -10; proc, to je otazka, EDIT 7.7.20 - kvuli "Highwaymen High Tier" - proc, to se mi nechce zjistovat, hlavne, ze to funguje
                                    BinaryObject mdEl = BinaryObject.MakeNewInstance(null, docObj, -10);

                                    //duplicated.Add(docObj.Parent, mdEl);
                                    duplicated.Add(new KeyValuePair<BinaryObject, BinaryObject>(docObj.Parent, mdEl));
                                    isDu = true;
                                }
                            }

                            string primaryKeyRemoveParents = pkValue.Attribute("removeParent")?.Value;
                            if (primaryKeyRemoveParents != null)
                            {
                                KeyValuePair<uint, byte[]> a = docObj.Fields.Where(e => Helpers.ByteArrayCompare(e.Value, pkValue.ValueBinary) && e.Key == pkValue.HashUInt).SingleOrDefault();
                                if (a.Key > 0)
                                {
                                    if (primaryKeyRemoveParents == "1")
                                        nodesToClear.Add(docObj);
                                    if (primaryKeyRemoveParents == "2")
                                        nodesToClear.Add(docObj.Parent);
                                    if (primaryKeyRemoveParents == "3")
                                        nodesToClear.Add(docObj.Parent.Parent);

                                    isDu = true;
                                }
                            }

                            string primaryKeyContains = pkValue.Attribute("contains")?.Value;
                            KeyValuePair<uint, byte[]> docField;
                            if (primaryKeyContains != null && primaryKeyContains == "1")
                                docField = docObj.Fields.Where(e => Helpers.BytesIndexOf(e.Value, pkValue.ValueBinary) != -1 && e.Key == pkValue.HashUInt).SingleOrDefault();
                            else
                                docField = docObj.Fields.Where(e => Helpers.ByteArrayCompare(e.Value, pkValue.ValueBinary) && e.Key == pkValue.HashUInt).SingleOrDefault();

                            if (docField.Key > 0 && !isDu)
                                docObjects.Add(docObj);
                        }
                    }
                }
                else if (first)
                {
                    docObjects = docParent.GetDescendantChild(obj.HashUInt).ToList();

                    // edit for use root nodes, example omnis, root node Omnis
                    if (docObjects.Count == 0)
                    {
                        docObjects.Add(docParent);
                    }
                }
                else
                {
                    docObjects = docParent.Children.Where(e => e.NameHash == obj.HashUInt).ToList();
                }

                foreach (KeyValuePair<BinaryObject, BinaryObject> du in duplicated)
                {
                    du.Key.Children.Add(du.Value);
                    docObjects.Add(du.Value);
                }

                int cnt = -1;

                foreach (BinaryObject docObject in docObjects)
                {
                    cnt++;
                    if (obj.Attributes("count").Any() && obj.Attribute("count").Value != cnt.ToString())
                    {
                        continue;
                    }

                    if (obj.Attribute("clearNodeBeforeInsert")?.Value == "1")
                    {
                        docObject.Fields.Clear();
                        docObject.Children.Clear();
                    }

                    if (obj.Attribute("removeObject")?.Value == "1")
                    {
                        nodesToClear.Add(docObject);
                    }

                    if (obj.Attribute("makeObjectDuplicate")?.Value == "1")
                    {
                        uint nHash = 0;

                        string newHash = obj.Attribute("newHash")?.Value;
                        string newHame = obj.Attribute("newName")?.Value;

                        if (newHash != null)
                            newHash = pkg.ReplaceAllVariables(newHash);

                        if (newHame != null)
                            newHame = pkg.ReplaceAllVariables(newHame);

                        if (newHash == null)
                            nHash = CRC32.Hash(newHame);
                        else
                            nHash = newHash.ToUInt();

                        BinaryObject newBO = BinaryObject.MakeNewInstance(null, docObject, -10);
                        newBO.NameHash = nHash;
                        docObject.Parent.Children.Add(newBO);
                    }






                    // magic reorder function
                    if (obj.Attribute("reorder_object") != null)
                    {
                        string reorder_object = obj.Attribute("reorder_object").Value;
                        string reorder_by = obj.Attribute("reorder_by").Value;
                        string reorder_type = obj.Attribute("reorder_type").Value;

                        var selOrderNodes = docObject.Children.Where(e => e.NameHash == reorder_object.ToUInt()).ToList();

                        docObject.Children.RemoveAll(e => e.NameHash == reorder_object.ToUInt());

                        if (reorder_type == "asc")
                        {
                            var ordered = selOrderNodes.OrderBy(e => e.Fields[reorder_by.ToUInt()].ByteArrayToHexViaLookup32()).ToList();
                            docObject.Children.AddRange(ordered);
                        }

                        if (reorder_type == "desc")
                        {
                            var ordered = selOrderNodes.OrderByDescending(e => e.Fields[reorder_by.ToUInt()].ByteArrayToHexViaLookup32()).ToList();
                            docObject.Children.AddRange(ordered);
                        }
                    }






                    ReplacePackage_ProcessTemplate(obj, templates, false, pkg, docObject);




                    IEnumerable<MIXElement> addObjects = obj.Elements("object").Where(e => e.Attribute("addNode")?.Value == "1");

                    foreach (MIXElement addObject in addObjects)
                    {
                        //XElement newNode = new XElement("object", new XAttribute("hash", addObject.Attribute("hash").Value));
                        MIXElement newNode = new MIXElement(addObject);
                        ReplacePackage_ProcessTemplate(newNode, templates, true, pkg, null);

                        IEnumerable<MIXElement> hasOpts = newNode.Descendants().Where(d => d.Value != null && d.Value.Contains('{') && d.Value.Contains('}'));
                        foreach (MIXElement hasOpt in hasOpts)
                        {
                            hasOpt.Value = pkg.ReplaceAllVariables(hasOpt.Value);
                        }

                        BinaryObject binaryObject = BinaryObject.Import(newNode); //Gibbed.Dunia2.ConvertBinaryObject.Importing.Import(newNode.CreateNavigator());

                        docObject.Children.Add(binaryObject);
                    }




                    // specialne pro hardcode as infamous
                    // pro odstraneni / duplikaci objektu bez zname value - jedinym klicem je hash
                    /*IEnumerable<XElement> removeObjects = obj.Elements("object").Where(e => e.Attribute("removeObject")?.Value == "1");

                    foreach (XElement removeObject in removeObjects)
                    {
                        uint hash = removeObject.Attribute("hash").Value.ToUInt();

                        BinaryObject selected = docObject.Children.Where(c => c.NameHash == hash).SingleOrDefault();
                        if (selected != null)
                            nodesToClear.Add(selected);
                    }*/


                    /*IEnumerable<XElement> removeFields = obj.Elements("field").Where(e => e.Attribute("removeField")?.Value == "1");

                    foreach (XElement removeField in removeFields)
                    {
                        uint hash = removeField.Attribute("hash").Value.ToUInt();

                        docObject.Fields.Remove(hash);
                    }*/





                    // specialne pro hardcode as infamous
                    // pro odstraneni / duplikaci objektu bez zname value - jedinym klicem je hash
                    /*IEnumerable<XElement> makeObjectsDuplicate = obj.Elements("object").Where(e => e.Attribute("makeObjectDuplicate")?.Value == "1");

                    foreach (XElement makeObjectDuplicate in makeObjectsDuplicate)
                    {
                        uint hash = makeObjectDuplicate.Attribute("hash").Value.ToUInt();
                        uint newHash = makeObjectDuplicate.Attribute("newHash").Value.ToUInt();

                        BinaryObject selected = docObject.Children.Where(c => c.NameHash == hash).SingleOrDefault();

                        if (selected != null)
                        {
                            BinaryObject newBO = BinaryObject.MakeNewInstance(null, selected, -10);
                            newBO.NameHash = newHash;

                            docObject.Children.Add(newBO);
                        }
                    }*/

                    IEnumerable<MIXElement> makeFieldsDuplicate = obj.Elements("field").Where(e => e.Attribute("makeFieldDuplicate")?.Value == "1");

                    foreach (MIXElement makeFieldDuplicate in makeFieldsDuplicate)
                    {
                        uint hash = makeFieldDuplicate.HashUInt;
                        uint nHash = 0;

                        string newHash = makeFieldDuplicate.Attribute("newHash")?.Value;
                        string newHame = makeFieldDuplicate.Attribute("newName")?.Value;

                        if (newHash != null)
                            newHash = pkg.ReplaceAllVariables(newHash);

                        if (newHame != null)
                            newHame = pkg.ReplaceAllVariables(newHame);

                        if (newHash == null)
                            nHash = CRC32.Hash(newHame);
                        else
                            nHash = newHash.ToUInt();

                        if (docObject.Fields.ContainsKey(hash))
                        {
                            byte[] fieldVal = docObject.Fields[hash];

                            if (docObject.Fields.ContainsKey(nHash))
                                docObject.Fields[nHash] = fieldVal;
                            else
                                docObject.Fields.Add(nHash, fieldVal);
                        }
                    }





                    IEnumerable<MIXElement> addFields = obj.Elements("field").Where(e => e.Attribute("addNode")?.Value == "1");

                    foreach (MIXElement addField in addFields)
                    {
                        bool hasF = false;

                        // *************************************************************************************************************
                        // DEPRECATED
                        MIXAttribute optAttr = addField.Attribute("ModInstallerOption");
                        if (optAttr != null)
                        {
                            addField.Value = optAttr.Value == "1" ? pkg.GetOptionForDeprecated("0", 0) : pkg.GetOptionForDeprecated(optAttr.Value, 0); // for backward compatibility
                            hasF = true;
                        }

                        MIXAttribute diceAttr = addField.Attribute("DiceRollID");
                        if (diceAttr != null)
                        {
                            addField.Value = pkg.Dice[diceAttr.Value].Selected.ToString();
                            hasF = true;
                        }
                        // *************************************************************************************************************

                        if (!hasF)
                        {
                            var elms = addField.Elements();
                            if (elms.Any())
                            {
                                foreach (var e in elms)
                                    e.Value = pkg.ReplaceAllVariables(e.Value);
                            }
                            else
                                addField.Value = pkg.ReplaceAllVariables(addField.Value);
                        }

                        var ddd = FieldTypeConv.ProcessField(addField);

                        docObject.Fields.Add(addField.HashUInt, ddd);
                    }





                    IEnumerable<MIXElement> childFields = obj.Elements("field").Where(e => e.Attribute("addNode") == null && e.Attribute("makeFieldDuplicate") == null); // pokud neni addNode

                    foreach (MIXElement childField in childFields)
                    {
                        KeyValuePair<uint, byte[]> docField = docObject.Fields.Where(e => e.Key == childField.HashUInt).SingleOrDefault();
                        if (docField.Key > 0)
                        {
                            if (childField.Value == "")
                            {
                                docObject.Fields.Remove(docField.Key);
                            }
                            else
                            {
                                string ifNotZero = childField.Attribute("ifZeroOrNull")?.Value;

                                if (ifNotZero != null)
                                {
                                    string origVal = docField.Value.ByteArrayToHexViaLookup32();
                                    if (origVal == "FFFFFFFF" || origVal == "00000000" || origVal == "00")
                                    {
                                        docObject.Fields[docField.Key] = FieldTypeConv.ProcessField(childField, docObject.Fields[docField.Key]);
                                    }
                                }
                                else
                                {
                                    bool hasF = false;

                                    // *************************************************************************************************************
                                    // DEPRECATED
                                    MIXAttribute optAttr = childField.Attribute("ModInstallerOption");
                                    if (optAttr != null)
                                    {
                                        childField.Value = optAttr.Value == "1" ? pkg.GetOptionForDeprecated("0", 0) : pkg.GetOptionForDeprecated(optAttr.Value, 0); // for backward compatibility
                                        hasF = true;
                                    }

                                    MIXAttribute diceAttr = childField.Attribute("DiceRollID");
                                    if (diceAttr != null)
                                    {
                                        childField.Value = pkg.Dice[diceAttr.Value].Selected.ToString();
                                        hasF = true;
                                    }
                                    // *************************************************************************************************************

                                    if (!hasF)
                                    {
                                        var elms = childField.Elements();
                                        if (elms.Any())
                                        {
                                            foreach (var e in elms)
                                                e.Value = pkg.ReplaceAllVariables(e.Value);
                                        }
                                        else
                                            childField.Value = pkg.ReplaceAllVariables(childField.Value);
                                    }

                                    docObject.Fields[docField.Key] = FieldTypeConv.ProcessField(childField, docObject.Fields[docField.Key]);
                                }
                            }
                        }
                    }



                    IEnumerable<MIXElement> childObjects = obj.Elements("object").Where(e => e.Attribute("addNode") == null); // pokud neni addNode

                    if (childObjects.Any())
                    {
                        ReplacePackage_ReplaceObjectFields(obj, nodesToClear, templates, pkg, docObject);
                    }
                }
            }
        }

        /// <summary>
        /// Process template tags.
        /// </summary>
        /// <param name="obj">Replacer XML</param>
        /// <param name="templates">Templates section from info_replace</param>
        /// <param name="isAdd">Process on new element?</param>
        /// <param name="docObject">Parent where will be processed template inserted as child.</param>
        private void ReplacePackage_ProcessTemplate(MIXElement obj, IEnumerable<MIXElement> templates, bool isAdd, Package pkg, BinaryObject docObject = null)
        {
            IEnumerable<MIXElement> childTemplates;

            if (isAdd)
                childTemplates = obj.Descendants("template");
            else
                childTemplates = obj.Elements("template");

            foreach (MIXElement childTemplate in childTemplates)
            {
                var tName = pkg.ReplaceAllVariables(childTemplate.Attribute("id").Value);
                var selTeml = templates.Where(e => e.Attribute("id").Value == tName).SingleOrDefault() ?? throw new Exception("Template " + tName + " was not found.");
                IEnumerable<MIXElement> templateObjects = selTeml.Elements("object");

                if (templateObjects != null)
                {
                    foreach (MIXElement template in templateObjects)
                    {
                        /*
                        XElement findReplaceVal = template.Descendants("field").Where(e => e.Attribute("templateInsert")?.Value == "1").SingleOrDefault();
                        if (findReplaceVal != null)
                            findReplaceVal.Value = childTemplate.Attribute("templateInsert").Value;
                        */

                        MIXElement templateNew = new MIXElement(template);

                        IEnumerable<MIXElement> templateValues = templateNew.Descendants("field").Where(e => e.Attribute("templateValue")?.Value.Length > 0);
                        templateValues = templateValues.Concat(templateNew.Descendants("primaryKey").Where(e => e.Attribute("templateValue")?.Value.Length > 0));
                        templateValues = templateValues.Concat(templateNew.Descendants("primaryKeyExact").Where(e => e.Attribute("templateValue")?.Value.Length > 0));
                        foreach (MIXElement templateValue in templateValues)
                        {
                            if (templateValue != null)
                            {
                                string tvName = templateValue.Attribute("templateValue").Value;

                                var templValAttr = childTemplate.Attribute("templateValue" + tvName)?.Value;
                                if (templValAttr != null)
                                {
                                    templateValue.Value = pkg.ReplaceAllVariables(templValAttr);
                                }

                                var subTemplVal = childTemplate.Elements("templateValue")?.Where(a => a.Attribute("id")?.Value == tvName)?.SingleOrDefault();
                                if (subTemplVal != null)
                                {
                                    if (subTemplVal.Elements().Any())
                                    {
                                        templateValue.Value = null;

                                        foreach (var e in subTemplVal.Elements())
                                            templateValue.Add(new MIXElement(e));
                                    }
                                    else
                                        templateValue.Value = pkg.ReplaceAllVariables(subTemplVal.Value);
                                }

                                // *************************************************************************************************************
                                // DEPRECATED
                                string attDR = childTemplate.Attribute("templateValue" + tvName + "DiceRoll")?.Value;
                                if (attDR != null)
                                {
                                    templateValue.Value = pkg.Dice[attDR].Selected.ToString();
                                }

                                string attOpt = childTemplate.Attribute("templateValue" + tvName + "ModInstallerOption")?.Value;
                                if (attOpt != null)
                                {
                                    templateValue.Value = pkg.GetOptionForDeprecated(attOpt, 0);
                                }
                                // *************************************************************************************************************
                            }
                        }

                        ReplacePackage_ProcessTemplate(templateNew, templates, true, pkg);

                        if (isAdd)
                        {
                            childTemplate.Parent.Add(templateNew);
                        }
                        else
                        {
                            IEnumerable<MIXElement> fields = templateNew.Descendants().Where(a => a.Value != null && a.Value.Contains('{') && a.Value.Contains('}'));
                            foreach (var field in fields)
                            {
                                field.Value = pkg.ReplaceAllVariables(field.Value);
                            }

                            BinaryObject binaryObject = BinaryObject.Import(templateNew); //Gibbed.Dunia2.ConvertBinaryObject.Importing.Import(templateNew.CreateNavigator());

                            if (template.Parent.Attribute("process")?.Value == "1")
                            {
                                MIXElement tmp = new MIXElement("tmp", templateNew);
                                ReplacePackage_MakeBinaryValues(tmp, "TemplateProcess", pkg);
                                ReplacePackage_ReplaceObjectFields(tmp, new List<object>(), null, pkg, docObject); // process inside template tag
                            }
                            else
                                docObject.Children.Add(binaryObject);

                            /*
                            if (template.Parent.Attribute("process")?.Value == "1")
                            {
                                ReplacePackage_MakeBinaryValues(templateNew, "TemplateProcess", options);

                                MIXElement cpTemplateNew = new MIXElement(templateNew);

                                // case for situation when template contain options, they're processed later in ReplacePackage_ReplaceObjectFields
                                // without this it can cause error cuz of wrong data in node value
                                IEnumerable<MIXElement> fields = cpTemplateNew.Descendants("field").Where(a => a.Value.Contains('{') && a.Value.Contains('}'));
                                foreach (var field in fields)
                                    field.Value = "0";

                                BinaryObject binaryObject = Gibbed.Dunia2.ConvertBinaryObject.Importing.Import(cpTemplateNew.CreateNavigator());

                                ReplacePackage_ReplaceObjectFields(new MIXElement("temp", templateNew), new List<object>(), null, binaryObject, options, dice, true); // process inside template tag

                                docObject.Children.Add(binaryObject);
                            }
                            else
                            {
                                BinaryObject binaryObject = Gibbed.Dunia2.ConvertBinaryObject.Importing.Import(templateNew.CreateNavigator());
                                docObject.Children.Add(binaryObject);
                            }*/
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Internal function of replacer for oasis - heard of it.
        /// </summary>
        /// <param name="parentObject"></param>
        /// <param name="docParent"></param>
        private void ReplacePackage_ReplaceOasisStrings(MIXElement parentObject, MIXElement docParent = null)
        {
            IEnumerable<MIXElement> sections = parentObject.Elements("section");

            IEnumerable<MIXElement> addSections = sections.Where(e => e.Attribute("addNode")?.Value == "1");
            foreach (MIXElement addSection in addSections)
            {
                MIXElement newNode = new MIXElement("section", new MIXAttribute("name", addSection.Attribute("name").Value));

                IEnumerable<MIXElement> addStrings = addSection.Elements("string"); //.Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addString in addStrings)
                {
                    MIXElement newStringNode = new MIXElement("string",
                         new MIXAttribute("enum", addString.Attribute("enum").Value),
                         CurrentGame != GameType.FarCry5 ? new MIXAttribute("extra", addString.Attribute("extra").Value) : null,
                         new MIXAttribute("id", addString.Attribute("id").Value),
                         new MIXAttribute("value", addString.Attribute("value").Value)
                         );

                    newNode.Add(newStringNode);
                }

                docParent.Add(newNode);
            }

            foreach (MIXElement sec in sections)
            {
                string nameStr = sec.Attribute("name").Value;

                if (!nameStr.StartsWith("0x"))
                    nameStr = string.Format("0x{0,8:X8}", CRC32.Hash(nameStr));

                List<MIXElement> docSections = docParent.Elements("section").Where(e => e.Attribute("name")?.Value == nameStr).ToList();
                foreach (MIXElement docSection in docSections)
                {
                    IEnumerable<MIXElement> childStrings = sec.Elements("string");
                    foreach (MIXElement childString in childStrings)
                    {
                        MIXElement docString = docSection.Elements("string").Where(e => e.Attribute("enum").Value == childString.Attribute("enum").Value && e.Attribute("id").Value == childString.Attribute("id").Value).SingleOrDefault();
                        if (docString != null)
                        {
                            docString.Attribute("value").Value = childString.Attribute("value").Value;
                        }
                    }
                }
            }

            IEnumerable<MIXElement> replaceStrings = parentObject.Elements("ReplaceString");
            foreach (MIXElement replaceString in replaceStrings)
            {
                IEnumerable<MIXElement> docStrings = docParent.Descendants("string");
                foreach (MIXElement docString in docStrings)
                {
                    docString.Attribute("value").Value = docString.Attribute("value").Value.Replace(replaceString.Attribute("old").Value, replaceString.Attribute("new").Value);
                }
            }
        }

        /// <summary>
        /// Internal function of replacer for depload - heard of it.
        /// </summary>
        /// <param name="parentObject"></param>
        /// <param name="docParent"></param>
        private void ReplacePackage_ReplaceDeploadOld(MIXElement parentObject, List<DependencyLoaderItem> docParent)
        {
            IEnumerable<MIXElement> addFiles = parentObject.Elements("File").Where(e => e.Attribute("addNode")?.Value == "1");
            foreach (MIXElement addFile in addFiles)
            {
                DependencyLoaderItem newNode = new DependencyLoaderItem();
                newNode.FileName = Helpers.FileNameToHash(addFile.Attribute("name").Value, CurrentGame);
                newNode.Children = new List<DependencyLoaderItemChild>();

                IEnumerable<MIXElement> addDependencies = addFile.Elements("Dependency");
                foreach (MIXElement addDependency in addDependencies)
                {
                    DependencyLoaderItemChild newDependencyNode = new DependencyLoaderItemChild();
                    newDependencyNode.FileName = Helpers.FileNameToHash(addDependency.Attribute("fileName").Value, CurrentGame);
                    newDependencyNode.Type = addDependency.Attribute("type").Value;

                    newNode.Children.Add(newDependencyNode);
                }

                docParent.Add(newNode);
            }

            IEnumerable<MIXElement> files = parentObject.Elements("File").Where(e => e.Attribute("addNode") == null);
            foreach (MIXElement file in files)
            {
                ulong hash = Helpers.FileNameToHash(file.Attribute("name").Value, CurrentGame);
                IEnumerable<DependencyLoaderItem> docFiles = docParent.Where(e => e.FileName == hash);
                foreach (DependencyLoaderItem docFile in docFiles)
                {
                    IEnumerable<MIXElement> childDependencies = file.Elements("Dependency").Where(e => e.Attribute("addNode") == null && e.Attribute("deleteNode") == null);
                    foreach (MIXElement childDependency in childDependencies)
                    {
                        hash = Helpers.FileNameToHash(childDependency.Attribute("fileName").Value, CurrentGame);
                        DependencyLoaderItemChild docDependency = docFile.Children.Where(e => e.FileName == hash).SingleOrDefault();
                        if (docDependency != null)
                        {
                            hash = Helpers.FileNameToHash(childDependency.Attribute("newFileName").Value, CurrentGame);
                            docDependency.FileName = hash;
                            docDependency.Type = childDependency.Attribute("newType").Value;
                        }
                    }

                    IEnumerable<MIXElement> addDependencies = file.Elements("Dependency").Where(e => e.Attribute("addNode")?.Value == "1");
                    foreach (MIXElement addDependency in addDependencies)
                    {
                        DependencyLoaderItemChild newDependencyNode = new DependencyLoaderItemChild();
                        newDependencyNode.FileName = Helpers.FileNameToHash(addDependency.Attribute("fileName").Value, CurrentGame);
                        newDependencyNode.Type = addDependency.Attribute("type").Value;

                        docFile.Children.Add(newDependencyNode);
                    }

                    IEnumerable<MIXElement> childDependenciesDelete = file.Elements("Dependency").Where(e => e.Attribute("deleteNode")?.Value == "1");
                    foreach (MIXElement childDependencyDelete in childDependenciesDelete)
                    {
                        hash = Helpers.FileNameToHash(childDependencyDelete.Attribute("fileName").Value, CurrentGame);
                        DependencyLoaderItemChild docDependency = docFile.Children.Where(e => e.FileName == hash).SingleOrDefault();
                        if (docDependency != null)
                        {
                            docFile.Children.Remove(docDependency);
                        }
                    }
                }
            }
        }
        private void ReplacePackage_ReplaceDepload(MIXElement parentObject, List<DependencyLoaderItem> docParent)
        {
            IEnumerable<MIXElement> addFiles = parentObject.Elements("CBinaryResourceContainer").Where(e => e.Attribute("addNode")?.Value == "1");
            foreach (MIXElement addFile in addFiles)
            {
                DependencyLoaderItem newNode = new DependencyLoaderItem();
                newNode.FileName = Helpers.FileNameToHash(addFile.Attribute("ID").Value, CurrentGame);
                newNode.Children = new List<DependencyLoaderItemChild>();

                IEnumerable<MIXElement> addDependencies = addFile.Elements();
                foreach (MIXElement addDependency in addDependencies)
                {
                    DependencyLoaderItemChild newDependencyNode = new DependencyLoaderItemChild();
                    newDependencyNode.FileName = Helpers.FileNameToHash(addDependency.Attribute("ID").Value, CurrentGame);
                    newDependencyNode.Type = addDependency.Name.ToString();

                    newNode.Children.Add(newDependencyNode);
                }

                docParent.Add(newNode);
            }

            IEnumerable<MIXElement> files = parentObject.Elements("CBinaryResourceContainer").Where(e => e.Attribute("addNode") == null);
            foreach (MIXElement file in files)
            {
                ulong hash = Helpers.FileNameToHash(file.Attribute("ID").Value, CurrentGame);
                IEnumerable<DependencyLoaderItem> docFiles = docParent.Where(e => e.FileName == hash);
                foreach (DependencyLoaderItem docFile in docFiles)
                {
                    IEnumerable<MIXElement> childDependencies = file.Elements().Where(e => e.Attribute("addNode") == null && e.Attribute("deleteNode") == null);
                    foreach (MIXElement childDependency in childDependencies)
                    {
                        hash = Helpers.FileNameToHash(childDependency.Attribute("ID").Value, CurrentGame);
                        DependencyLoaderItemChild docDependency = docFile.Children.Where(e => e.FileName == hash).SingleOrDefault();
                        if (docDependency != null)
                        {
                            hash = Helpers.FileNameToHash(childDependency.Attribute("newID").Value, CurrentGame);
                            docDependency.FileName = hash;
                            docDependency.Type = childDependency.Attribute("newType").Value;
                        }
                    }

                    IEnumerable<MIXElement> addDependencies = file.Elements().Where(e => e.Attribute("addNode")?.Value == "1");
                    foreach (MIXElement addDependency in addDependencies)
                    {
                        DependencyLoaderItemChild newDependencyNode = new DependencyLoaderItemChild();
                        newDependencyNode.FileName = Helpers.FileNameToHash(addDependency.Attribute("ID").Value, CurrentGame);
                        newDependencyNode.Type = addDependency.Name.ToString();

                        docFile.Children.Add(newDependencyNode);
                    }

                    IEnumerable<MIXElement> childDependenciesDelete = file.Elements().Where(e => e.Attribute("deleteNode")?.Value == "1");
                    foreach (MIXElement childDependencyDelete in childDependenciesDelete)
                    {
                        hash = Helpers.FileNameToHash(childDependencyDelete.Attribute("ID").Value, CurrentGame);
                        DependencyLoaderItemChild docDependency = docFile.Children.Where(e => e.FileName == hash).SingleOrDefault();
                        if (docDependency != null)
                        {
                            docFile.Children.Remove(docDependency);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Internal function of replacer for rcache - heard of it.
        /// </summary>
        /// <param name="parentObject"></param>
        /// <param name="docParent"></param>
        private void ReplacePackage_ReplaceRcache(MIXElement parentObject, MIXElement docParent = null)
        {
            MIXElement count = docParent.Descendants().Where(e => e.Attribute("hash")?.Value == "44186B66").SingleOrDefault();

            uint newCountOfFiles = uint.Parse(count.Value, NumberStyles.HexNumber).Swap();

            IEnumerable<MIXElement> types = parentObject.Elements("Type");
            foreach (MIXElement type in types)
            {
                string hash = Gibbed.Dunia2.FileFormats.CRC32.Hash(type.Attribute("id").Value).Swap().ToString("X8");
                MIXElement typeNodeParent = docParent.Descendants().Where(e => e.Attribute("hash")?.Value == "9C5891A6" && e.Value == hash)?.SingleOrDefault()?.Parent;
                MIXElement ResIds = typeNodeParent.Elements().Where(e => e.Attribute("hash")?.Value == "6F0AC77A").SingleOrDefault();

                string hexArray = ResIds.Value.Remove(0, 8); // get without first 4 bytes - count > need to create new
                uint filesCount = uint.Parse(ResIds.Value.Substring(0, 8), NumberStyles.HexNumber).Swap();

                IEnumerable<MIXElement> filesToAdd = type.Elements("File");
                foreach (MIXElement file in filesToAdd)
                {
                    string fileHash = Gibbed.Dunia2.FileFormats.CRC64.Hash(file.Attribute("name").Value).Swap().ToString("X16");
                    hexArray += fileHash;
                    filesCount++;
                    newCountOfFiles++;
                }

                ResIds.Value = filesCount.Swap().ToString("X") + hexArray;
            }

            count.Value = newCountOfFiles.Swap().ToString("X");
        }

        /// <summary>
        /// Internal function of replacer for SoundInfo - heard of it.
        /// </summary>
        /// <param name="parentObject"></param>
        /// <param name="docParent"></param>
        private void ReplacePackage_ReplaceSoundInfo(MIXElement parentObject, List<object> nodesToClear, SoundInfo si, Package pkg)
        {
            MIXElement events = parentObject.Element("Events");
            if (events != null)
            {
                IEnumerable<MIXElement> addEvents = events.Elements("Event").Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addEvent in addEvents)
                {
                    SoundInfo.SIEvent newEvent = new();
                    newEvent.ShortID = uint.Parse(pkg.ReplaceAllVariables(addEvent.Attribute("ShortID").Value));
                    newEvent.SoundBankID = uint.Parse(pkg.ReplaceAllVariables(addEvent.Attribute("SoundBankID").Value));
                    newEvent.Priority = byte.Parse(addEvent.Attribute("Priority").Value);
                    newEvent.MemoryNodeId = byte.Parse(addEvent.Attribute("MemoryNodeId").Value);
                    newEvent.MaxRadius = byte.Parse(addEvent.Attribute("MaxRadius").Value);
                    newEvent.Unknown = byte.Parse(addEvent.Attribute("Unknown").Value);
                    newEvent.Duration = float.Parse(pkg.ReplaceAllVariables(addEvent.Attribute("Duration").Value), CultureInfo.InvariantCulture);

                    if (si.Version14)
                        newEvent.Unknown2 = uint.Parse(addEvent.Attribute("Unknown2").Value);

                    MIXElement Streams = addEvent.Element("Streams");
                    if (Streams != null)
                    {
                        IEnumerable<MIXElement> Streams2 = Streams.Elements("Stream");
                        foreach (var stream in Streams2)
                        {
                            SoundInfo.SIStream str = new();
                            str.FileName = Helpers.FileNameToHash(pkg.ReplaceAllVariables(stream.Value).ToLowerInvariant(), CurrentGame);
                            newEvent.Streams.Add(str);
                        }
                    }

                    si.Events.Add(newEvent);
                }

                IEnumerable<MIXElement> replaceEvents = events.Elements("Event").Where(e => e.Attribute("addNode") == null && e.Attribute("removeNode") == null);
                foreach (MIXElement replaceEvent in replaceEvents)
                {
                    string PrimaryKeyShortID = replaceEvent.Attribute("PrimaryKeyShortID").Value;
                    SoundInfo.SIEvent docEvent = si.Events.Where(e => e.ShortID == uint.Parse(PrimaryKeyShortID)).FirstOrDefault();

                    if (docEvent != null)
                    {
                        string SoundBankID = replaceEvent.Attribute("SoundBankID")?.Value;
                        string Priority = replaceEvent.Attribute("Priority")?.Value;
                        string MemoryNodeId = replaceEvent.Attribute("MemoryNodeId")?.Value;
                        string MaxRadius = replaceEvent.Attribute("MaxRadius")?.Value;
                        string Unknown = replaceEvent.Attribute("Unknown")?.Value;
                        string Duration = replaceEvent.Attribute("Duration")?.Value;

                        if (SoundBankID != null)
                            docEvent.SoundBankID = uint.Parse(pkg.ReplaceAllVariables(SoundBankID));
                        if (Priority != null)
                            docEvent.Priority = byte.Parse(Priority);
                        if (MemoryNodeId != null)
                            docEvent.MemoryNodeId = byte.Parse(MemoryNodeId);
                        if (MaxRadius != null)
                            docEvent.MaxRadius = byte.Parse(MaxRadius);
                        if (Unknown != null)
                            docEvent.Unknown = byte.Parse(Unknown);
                        if (Duration != null)
                            docEvent.Duration = float.Parse(Duration, CultureInfo.InvariantCulture);

                        if (si.Version14)
                        {
                            string Unknown2 = replaceEvent.Attribute("Unknown2")?.Value;

                            if (Unknown2 != null)
                                docEvent.Unknown2 = uint.Parse(Unknown2);
                        }

                        MIXElement Streams = replaceEvent.Element("Streams");
                        if (Streams != null)
                        {
                            IEnumerable<MIXElement> Streams2 = Streams.Elements("Stream");
                            foreach (var stream in Streams2)
                            {
                                SoundInfo.SIStream str = new();
                                str.FileName = Helpers.FileNameToHash(pkg.ReplaceAllVariables(stream.Value).ToLowerInvariant(), CurrentGame);
                                docEvent.Streams.Add(str);
                            }
                        }
                    }
                }

                IEnumerable<MIXElement> removeEvents = events.Elements("Event").Where(e => e.Attribute("removeNode")?.Value == "1");
                foreach (MIXElement removeEvent in removeEvents)
                {
                    var docEvent = si.Events.Where(e => e.ShortID == uint.Parse(removeEvent.Attribute("ShortID").Value)).FirstOrDefault();
                    nodesToClear.Add(docEvent);
                }
            }

            MIXElement initSoundBanks = parentObject.Element("InitSoundBanks");
            if (initSoundBanks != null)
            {
                IEnumerable<MIXElement> addInitSoundBanks = initSoundBanks.Elements("InitBank").Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addInitSoundBank in addInitSoundBanks)
                {
                    SoundInfo.SIInitSoundBank newInitSoundBank = new();
                    newInitSoundBank.ShortID = uint.Parse(pkg.ReplaceAllVariables(addInitSoundBank.Attribute("ShortID").Value));
                    si.InitSoundBanks.Add(newInitSoundBank);
                }

                IEnumerable<MIXElement> removeInitSoundBanks = initSoundBanks.Elements("InitBank").Where(e => e.Attribute("removeNode")?.Value == "1");
                foreach (MIXElement removeInitSoundBank in removeInitSoundBanks)
                {
                    var docInitSoundBank = si.InitSoundBanks.Where(e => e.ShortID == uint.Parse(removeInitSoundBank.Attribute("ShortID").Value)).FirstOrDefault();
                    nodesToClear.Add(docInitSoundBank);
                }
            }

            MIXElement soundBanks = parentObject.Element("SoundBanks");
            if (soundBanks != null)
            {
                IEnumerable<MIXElement> addSoundBanks = soundBanks.Elements("Bank").Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addSoundBank in addSoundBanks)
                {
                    SoundInfo.SISoundBank newSoundBank = new();
                    newSoundBank.ShortID = uint.Parse(pkg.ReplaceAllVariables(addSoundBank.Attribute("ShortID").Value));
                    newSoundBank.Unknown = uint.Parse(addSoundBank.Attribute("Unknown").Value);
                    newSoundBank.FileName = Helpers.FileNameToHash(pkg.ReplaceAllVariables(addSoundBank.Attribute("bnkFileName").Value).ToLowerInvariant(), CurrentGame);
                    si.SoundBanks.Add(newSoundBank);
                }

                IEnumerable<MIXElement> removeSoundBanks = soundBanks.Elements("Bank").Where(e => e.Attribute("removeNode")?.Value == "1");
                foreach (MIXElement removeSoundBank in removeSoundBanks)
                {
                    var docSoundBank = si.SoundBanks.Where(e => e.ShortID == uint.Parse(removeSoundBank.Attribute("ShortID").Value)).FirstOrDefault();
                    nodesToClear.Add(docSoundBank);
                }
            }

            MIXElement MemoryNodeAssociations = parentObject.Element("MemoryNodeAssociations");
            if (MemoryNodeAssociations != null)
            {
                IEnumerable<MIXElement> addMemoryNodeAssociations = MemoryNodeAssociations.Elements("MemoryNodeAssociation").Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addMemoryNodeAssociation in addMemoryNodeAssociations)
                {
                    SoundInfo.SIMemoryNodeAssociation newMemoryNodeAssociation = new();
                    newMemoryNodeAssociation.SoundBankID = uint.Parse(pkg.ReplaceAllVariables(addMemoryNodeAssociation.Attribute("SoundBankID").Value));
                    newMemoryNodeAssociation.MemoryNodeID = byte.Parse(addMemoryNodeAssociation.Attribute("MemoryNodeID").Value);
                    si.MemoryNodesAssociations.Add(newMemoryNodeAssociation);
                }

                IEnumerable<MIXElement> removeMemoryNodeAssociations = MemoryNodeAssociations.Elements("MemoryNodeAssociation").Where(e => e.Attribute("removeNode")?.Value == "1");
                foreach (MIXElement removeMemoryNodeAssociation in removeMemoryNodeAssociations)
                {
                    var docMemoryNodeAssociation = si.MemoryNodesAssociations.Where(e => e.SoundBankID == uint.Parse(removeMemoryNodeAssociation.Attribute("SoundBankID").Value)).FirstOrDefault();
                    nodesToClear.Add(docMemoryNodeAssociation);
                }
            }

            MIXElement MemoryNodeAssociations2 = parentObject.Element("MemoryNodeAssociations2");
            if (MemoryNodeAssociations2 != null)
            {
                IEnumerable<MIXElement> addMemoryNodeAssociations = MemoryNodeAssociations2.Elements("MemoryNodeAssociation").Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addMemoryNodeAssociation in addMemoryNodeAssociations)
                {
                    SoundInfo.SIMemoryNodeAssociation2 newMemoryNodeAssociation = new();
                    newMemoryNodeAssociation.SoundBankID = uint.Parse(pkg.ReplaceAllVariables(addMemoryNodeAssociation.Attribute("SoundBankID").Value));
                    newMemoryNodeAssociation.MemoryNodeID = byte.Parse(addMemoryNodeAssociation.Attribute("MemoryNodeID").Value);
                    si.MemoryNodesAssociations2.Add(newMemoryNodeAssociation);
                }

                IEnumerable<MIXElement> removeMemoryNodeAssociations = MemoryNodeAssociations2.Elements("MemoryNodeAssociation").Where(e => e.Attribute("removeNode")?.Value == "1");
                foreach (MIXElement removeMemoryNodeAssociation in removeMemoryNodeAssociations)
                {
                    var docMemoryNodeAssociation = si.MemoryNodesAssociations2.Where(e => e.SoundBankID == uint.Parse(removeMemoryNodeAssociation.Attribute("SoundBankID").Value)).FirstOrDefault();
                    nodesToClear.Add(docMemoryNodeAssociation);
                }
            }

            /*
            MIXElement events = parentObject.Element("Events");
            if (events != null)
            {
                MIXElement docEvents = docParent.Element("Events");

                IEnumerable<MIXElement> addEvents = events.Elements("Event").Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addEvent in addEvents)
                {
                    MIXElement newEvent = new(addEvent);

                    foreach (MIXAttribute attr in newEvent.Attributes())
                        attr.Value = ReplaceVarOpt(attr.Value, options);

                    foreach (MIXElement elm in newEvent.Elements())
                        elm.Value = ReplaceVarOpt(elm.Value, options);

                    docEvents.Add(newEvent);
                }

                IEnumerable<MIXElement> replaceEvents = events.Elements("Event").Where(e => e.Attribute("addNode") == null && e.Attribute("removeNode") == null);
                foreach (MIXElement replaceEvent in replaceEvents)
                {
                    string PrimaryKeyShortID = replaceEvent.Attribute("PrimaryKeyShortID").Value;
                    MIXElement docEvent = docEvents.Elements("Event").Where(e => e.Attribute("ShortID").Value == PrimaryKeyShortID).FirstOrDefault();

                    if (docEvent != null)
                    {
                        string SoundBankID = replaceEvent.Attribute("SoundBankID")?.Value;
                        string Priority = replaceEvent.Attribute("Priority")?.Value;
                        string MemoryNodeId = replaceEvent.Attribute("MemoryNodeId")?.Value;
                        string MaxRadius = replaceEvent.Attribute("MaxRadius")?.Value;
                        string Unknown = replaceEvent.Attribute("Unknown")?.Value;
                        string Duration = replaceEvent.Attribute("Duration")?.Value;

                        if (SoundBankID != null)
                            docEvent.Attribute("SoundBankID").Value = ReplaceVarOpt(SoundBankID, options);
                        if (Priority != null)
                            docEvent.Attribute("Priority").Value = Priority;
                        if (MemoryNodeId != null)
                            docEvent.Attribute("MemoryNodeId").Value = MemoryNodeId;
                        if (MaxRadius != null)
                            docEvent.Attribute("MaxRadius").Value = MaxRadius;
                        if (Unknown != null)
                            docEvent.Attribute("Unknown").Value = Unknown;
                        if (Duration != null)
                            docEvent.Attribute("Duration").Value = Duration;

                        // ver 14
                        string Unknown2 = replaceEvent.Attribute("Unknown2")?.Value;

                        if (Unknown2 != null)
                            docEvent.Attribute("Unknown2").Value = Unknown2;

                        MIXElement Streams = replaceEvent.Element("Streams");
                        if (Streams != null)
                        {
                            docEvent.Add(Streams);
                        }
                    }
                }

                IEnumerable<MIXElement> removeEvents = events.Elements("Event").Where(e => e.Attribute("removeNode")?.Value == "1");
                foreach (MIXElement removeEvent in removeEvents)
                {
                    MIXElement docEvent = docEvents.Elements("Event").Where(e => e.Attribute("ShortID").Value == removeEvent.Attribute("ShortID").Value).FirstOrDefault();
                    nodesToClear.Add(docEvent);
                }
            }

            MIXElement initSoundBanks = parentObject.Element("InitSoundBanks");
            if (initSoundBanks != null)
            {
                MIXElement docInitSoundBanks = docParent.Element("InitSoundBanks");

                IEnumerable<MIXElement> addInitSoundBanks = initSoundBanks.Elements("InitBank").Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addInitSoundBank in addInitSoundBanks)
                {
                    MIXElement newInitSoundBank = new(addInitSoundBank);

                    foreach (MIXAttribute attr in newInitSoundBank.Attributes())
                        attr.Value = ReplaceVarOpt(attr.Value, options);

                    docInitSoundBanks.Add(newInitSoundBank);
                }

                IEnumerable<MIXElement> removeInitSoundBanks = initSoundBanks.Elements("InitBank").Where(e => e.Attribute("removeNode")?.Value == "1");
                foreach (MIXElement removeInitSoundBank in removeInitSoundBanks)
                {
                    MIXElement docInitSoundBank = docInitSoundBanks.Elements("InitBank").Where(e => e.Attribute("ShortID").Value == removeInitSoundBank.Attribute("ShortID").Value).FirstOrDefault();
                    nodesToClear.Add(docInitSoundBank);
                }
            }

            MIXElement soundBanks = parentObject.Element("SoundBanks");
            if (soundBanks != null)
            {
                MIXElement docSoundBanks = docParent.Element("SoundBanks");

                IEnumerable<MIXElement> addSoundBanks = soundBanks.Elements("Bank").Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addSoundBank in addSoundBanks)
                {
                    MIXElement newSoundBank = new(addSoundBank);

                    foreach (MIXAttribute attr in newSoundBank.Attributes())
                        attr.Value = ReplaceVarOpt(attr.Value, options);

                    docSoundBanks.Add(newSoundBank);
                }

                IEnumerable<MIXElement> removeSoundBanks = soundBanks.Elements("Bank").Where(e => e.Attribute("removeNode")?.Value == "1");
                foreach (MIXElement removeSoundBank in removeSoundBanks)
                {
                    MIXElement docSoundBank = docSoundBanks.Elements("Bank").Where(e => e.Attribute("ShortID").Value == removeSoundBank.Attribute("ShortID").Value).FirstOrDefault();
                    nodesToClear.Add(docSoundBank);
                }
            }

            MIXElement MemoryNodeAssociations = parentObject.Element("MemoryNodeAssociations");
            if (MemoryNodeAssociations != null)
            {
                MIXElement docMemoryNodeAssociations = docParent.Element("MemoryNodeAssociations");

                IEnumerable<MIXElement> addMemoryNodeAssociations = MemoryNodeAssociations.Elements("MemoryNodeAssociation").Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addMemoryNodeAssociation in addMemoryNodeAssociations)
                {
                    MIXElement newMemoryNodeAssociation = new(addMemoryNodeAssociation);

                    foreach (MIXAttribute attr in newMemoryNodeAssociation.Attributes())
                        attr.Value = ReplaceVarOpt(attr.Value, options);

                    docMemoryNodeAssociations.Add(newMemoryNodeAssociation);
                }

                IEnumerable<MIXElement> removeMemoryNodeAssociations = MemoryNodeAssociations.Elements("MemoryNodeAssociation").Where(e => e.Attribute("removeNode")?.Value == "1");
                foreach (MIXElement removeMemoryNodeAssociation in removeMemoryNodeAssociations)
                {
                    MIXElement docMemoryNodeAssociation = docMemoryNodeAssociations.Elements("MemoryNodeAssociation").Where(e => e.Attribute("SoundBankID").Value == removeMemoryNodeAssociation.Attribute("SoundBankID").Value).FirstOrDefault();
                    nodesToClear.Add(docMemoryNodeAssociation);
                }
            }

            MIXElement MemoryNodeAssociations2 = parentObject.Element("MemoryNodeAssociations2");
            if (MemoryNodeAssociations2 != null)
            {
                MIXElement docMemoryNodeAssociations2 = docParent.Element("MemoryNodeAssociations2");

                IEnumerable<MIXElement> addMemoryNodeAssociations2 = MemoryNodeAssociations2.Elements("MemoryNodeAssociation").Where(e => e.Attribute("addNode")?.Value == "1");
                foreach (MIXElement addMemoryNodeAssociation in addMemoryNodeAssociations2)
                {
                    MIXElement newMemoryNodeAssociation = new(addMemoryNodeAssociation);

                    foreach (MIXAttribute attr in newMemoryNodeAssociation.Attributes())
                        attr.Value = ReplaceVarOpt(attr.Value, options);

                    docMemoryNodeAssociations2.Add(newMemoryNodeAssociation);
                }

                IEnumerable<MIXElement> removeMemoryNodeAssociations2 = MemoryNodeAssociations2.Elements("MemoryNodeAssociation").Where(e => e.Attribute("removeNode")?.Value == "1");
                foreach (MIXElement removeMemoryNodeAssociation in removeMemoryNodeAssociations2)
                {
                    MIXElement docMemoryNodeAssociation = docMemoryNodeAssociations2.Elements("MemoryNodeAssociation").Where(e => e.Attribute("SoundBankID").Value == removeMemoryNodeAssociation.Attribute("SoundBankID").Value).FirstOrDefault();
                    nodesToClear.Add(docMemoryNodeAssociation);
                }
            }*/
        }

        /// <summary>
        /// Internal function of replacer for combined move file - heard of it.
        /// </summary>
        /// <param name="parentObject"></param>
        /// <param name="docParent"></param>
        private void ReplacePackage_ReplaceCombined(MIXElement parentObject, MoveBinDataChunkItem docParent)
        {
            IEnumerable<MIXElement> removeMoveRoots = parentObject.Elements("CMove_BlendRoot_DTRoot").Where(e => e.Attribute("removeNode")?.Value == "1");
            foreach (MIXElement removeMoveRoot in removeMoveRoots)
            {
                string nodeHash = removeMoveRoot.Attribute("hash").Value;
                docParent.Children.RemoveAll(e => e.Fields["hash"] == nodeHash);
            }

            IEnumerable<MIXElement> addMoveRoots = parentObject.Elements("CMove_BlendRoot_DTRoot").Where(e => e.Attribute("addNode")?.Value == "1");
            foreach (MIXElement addMoveRoot in addMoveRoots)
            {
                docParent.Children.Add(CCombinedMoveFile.ParseXML(addMoveRoot));
            }

            IEnumerable<MIXElement> moveRoots = parentObject.Elements("CMove_BlendRoot_DTRoot").Where(e => e.Attribute("addNode") == null);
            foreach (MIXElement moveRoot in moveRoots)
            {
                IEnumerable<MoveBinDataChunkItem> moveRootsF = docParent.Children.Where(e => e.Fields["hash"] == moveRoot.Attribute("hash").Value);
                foreach (MoveBinDataChunkItem moveRootF in moveRootsF)
                {
                    ReplacePackage_ReplaceCombinedSub(moveRoot, moveRootF);
                }
            }

            IEnumerable<MIXElement> subMoves = parentObject.Elements().Where(e => e.Attribute("addNode") == null && e.Attribute("uniqueID") != null);
            foreach (MIXElement subMove in subMoves)
            {
                IEnumerable<MoveBinDataChunkItem> subMovesF = docParent.GetDescendantChild(subMove.Attribute("uniqueID").Value);
                foreach (MoveBinDataChunkItem subMoveF in subMovesF)
                {
                    IEnumerable<MIXAttribute> attrs = subMove.Attributes();
                    foreach (MIXAttribute attr in attrs)
                    {
                        subMoveF.Fields[attr.Name.ToString()] = attr.Value;
                    }

                    ReplacePackage_ReplaceCombinedSub(subMove, subMoveF);
                }
            }
        }
        private void ReplacePackage_ReplaceCombinedSub(MIXElement parentObject, MoveBinDataChunkItem docParent)
        {
            IEnumerable<MIXElement> cMoveClasses = parentObject.Elements();

            foreach (MIXElement cMoveClass in cMoveClasses)
            {
                int cnt = -1;

                List<MoveBinDataChunkItem> toClear = new List<MoveBinDataChunkItem>();

                IEnumerable<MoveBinDataChunkItem> cMoveClassesF = docParent.Children.Where(e => e.Type == cMoveClass.Name);
                foreach (MoveBinDataChunkItem cMoveClassF in cMoveClassesF)
                {
                    cnt++;
                    if (cMoveClass.Attributes("count").Count() > 0 && cMoveClass.Attribute("count").Value != cnt.ToString())
                    {
                        continue;
                    }

                    if (cMoveClass.Attribute("removeNode")?.Value == "1")
                    {
                        toClear.Add(cMoveClassF);
                    }
                    else
                    {
                        IEnumerable<MIXAttribute> attrs = cMoveClass.Attributes().Where(e => e.Name != "count");
                        foreach (MIXAttribute attr in attrs)
                        {
                            cMoveClassF.Fields[attr.Name.ToString()] = attr.Value;
                        }

                        IEnumerable<MIXElement> childs = cMoveClass.Elements();
                        if (childs.Count() > 0)
                            ReplacePackage_ReplaceCombinedSub(cMoveClass, cMoveClassF);
                    }
                }

                foreach (MoveBinDataChunkItem item in toClear)
                {
                    docParent.Children.Remove(item);
                }
            }
        }

        /// <summary>
        /// Internal function of replacer for SpBarkManager - heard of it.
        /// </summary>
        /// <param name="replaceParent"></param>
        /// <param name="convertedParent"></param>
        private void ReplacePackage_ReplaceSpBarkManager(MIXElement replaceParent, MIXElement convertedParent = null)
        {
            MIXElement BarkVariationsParent = convertedParent.Element("BarkVariations");

            IEnumerable<MIXElement> addBarks = replaceParent.Elements("Bark").Where(e => e.Attribute("addNode")?.Value == "1");
            foreach (MIXElement addBark in addBarks)
            {
                MIXElement newBark = new MIXElement(addBark);
                BarkVariationsParent.Add(newBark);
            }

            IEnumerable<MIXElement> removeBarks = replaceParent.Elements("Bark").Where(e => e.Attribute("deleteNode")?.Value == "1");
            foreach (MIXElement removeBark in removeBarks)
            {
                BarkVariationsParent.Elements("Bark").Where(e => e.Attribute("id").Value == removeBark.Attribute("id").Value).Remove();
            }

            IEnumerable<MIXElement> replaceBarks = replaceParent.Elements("Bark").Where(e => e.Attribute("addNode") == null);
            foreach (MIXElement replaceBark in replaceBarks)
            {
                IEnumerable<MIXElement> parentBarks = BarkVariationsParent.Elements("Bark").Where(e => e.Attribute("id")?.Value == replaceBark.Attribute("id").Value);
                foreach (MIXElement parentBark in parentBarks)
                {
                    // replace bark attrs here
                    if (replaceBark.Attribute("isFallback") != null)
                        parentBark.Attribute("isFallback").Value = replaceBark.Attribute("isFallback").Value;

                    if (replaceBark.Attribute("fallbackBark") != null)
                        parentBark.Attribute("fallbackBark").Value = replaceBark.Attribute("fallbackBark").Value;

                    if (replaceBark.Attribute("contextual") != null)
                        parentBark.Attribute("contextual").Value = replaceBark.Attribute("contextual").Value;

                    if (replaceBark.Attribute("stimuli") != null)
                        parentBark.Attribute("stimuli").Value = replaceBark.Attribute("stimuli").Value;

                    if (replaceBark.Attribute("actor") != null)
                        parentBark.Attribute("actor").Value = replaceBark.Attribute("actor").Value;

                    // new dawn
                    if (replaceBark.Attribute("actorTag") != null)
                        parentBark.Attribute("actorTag").Value = replaceBark.Attribute("actorTag").Value;

                    IEnumerable<MIXElement> replaceBarkVariations = replaceBark.Elements("Variation").Where(e => e.Attribute("addNode") == null && e.Attribute("deleteNode") == null);
                    foreach (MIXElement replaceBarkVariation in replaceBarkVariations)
                    {
                        MIXElement parentBarkVariation = parentBark.Elements("Variation").Where(e => e.Attribute("soundId")?.Value == replaceBarkVariation.Attribute("soundId")?.Value).SingleOrDefault();
                        if (parentBarkVariation != null)
                        {
                            parentBarkVariation.Attribute("emotion").Value = replaceBarkVariation.Attribute("emotion").Value;
                            parentBarkVariation.Attribute("debugSubtitle").Value = replaceBarkVariation.Attribute("debugSubtitle").Value;
                            parentBarkVariation.Attribute("debugLineId").Value = replaceBarkVariation.Attribute("debugLineId").Value;
                        }
                    }

                    IEnumerable<MIXElement> replaceAddBarkVariations = replaceBark.Elements("Variation").Where(e => e.Attribute("addNode")?.Value == "1");
                    foreach (MIXElement replaceAddBarkVariation in replaceAddBarkVariations)
                    {
                        MIXElement newVariation = new MIXElement(replaceAddBarkVariation);
                        parentBark.Add(newVariation);
                    }

                    IEnumerable<MIXElement> replaceRemoveBarkVariations = replaceBark.Elements("Variation").Where(e => e.Attribute("deleteNode")?.Value == "1");
                    foreach (MIXElement replaceRemoveBarkVariation in replaceRemoveBarkVariations)
                    {
                        parentBark.Elements("Variation").Where(e => e.Attribute("soundId").Value == replaceRemoveBarkVariation.Attribute("soundId").Value).Remove();
                    }
                }
            }

            IEnumerable<MIXElement> replaceStrings = replaceParent.Elements("ReplaceString");
            foreach (MIXElement replaceString in replaceStrings)
            {
                IEnumerable<MIXElement> docStrings = convertedParent.Descendants("Bark");
                foreach (MIXElement docString in docStrings)
                {
                    string attr = replaceString.Attribute("attr").Value;
                    docString.Attribute(attr).Value = docString.Attribute(attr).Value.Replace(replaceString.Attribute("old").Value, replaceString.Attribute("new").Value);
                }
            }
        }

        /// <summary>
        /// Internal function of replacer for RML format.
        /// </summary>
        /// <param name="parentObject"></param>
        /// <param name="templates"></param>
        /// <param name="nodesToClear"></param>
        /// <param name="docParent"></param>
        /// <param name="modInstallerOption"></param>
        /// <param name="first"></param>
        private void ReplacePackage_ReplaceRML(MIXElement parentObject, IEnumerable<MIXElement> templates, List<object> nodesToClear, Package pkg, MIXElement docParent = null, bool first = false)
        {
            IEnumerable<MIXElement> objects = parentObject.Elements();

            foreach (MIXElement obj in objects)
            {
                IEnumerable<MIXAttribute> pkValue = obj.Attributes().Where(a => a.Name.ToString().StartsWith("primaryKey_"));

                List<MIXElement> docObjects = new List<MIXElement>();
                List<KeyValuePair<MIXElement, MIXElement>> duplicated = new List<KeyValuePair<MIXElement, MIXElement>>();

                if (pkValue.Any())
                {
                    IEnumerable<MIXElement> docObjectsS = docParent.Descendants(obj.Name).ToList();
                    foreach (MIXElement docObj in docObjectsS)
                    {
                        MIXAttribute pkAttr = obj.Attributes().Where(a => a.Name.ToString().StartsWith("primaryKey_")).SingleOrDefault();
                        string pkAttrName = pkAttr.Name.ToString().Replace("primaryKey_", "");

                        bool isDu = false;

                        bool primaryKeyMakeDuplicate = obj.Attribute("makeParentDuplicate")?.Value == "1";
                        if (primaryKeyMakeDuplicate)
                        {
                            IEnumerable<MIXAttribute> a = docObj.Attributes().Where(a => a.Name.ToString() == pkAttrName && a.Value == pkAttr.Value);
                            if (a.Any())
                            {
                                duplicated.Add(new KeyValuePair<MIXElement, MIXElement>(docObj.Parent, new MIXElement(docObj)));
                                isDu = true;
                            }
                        }

                        string primaryKeyRemoveParents = obj.Attribute("removeParent")?.Value;
                        if (primaryKeyRemoveParents != null)
                        {
                            int howMany = Convert.ToInt32(primaryKeyRemoveParents);
                            IEnumerable<MIXAttribute> a = docObj.Attributes().Where(a => a.Name.ToString() == pkAttrName && a.Value == pkAttr.Value);
                            if (a.Any())
                            {
                                if (howMany == 1)
                                    nodesToClear.Add(docObj);
                                if (howMany == 2)
                                    nodesToClear.Add(docObj.Parent);
                                if (howMany == 3)
                                    nodesToClear.Add(docObj.Parent.Parent);

                                isDu = true;
                            }
                        }

                        string primaryKeyContains = obj.Attribute("contains")?.Value;
                        IEnumerable<MIXAttribute> docField;
                        if (primaryKeyContains != null && primaryKeyContains == "1")
                            docField = docObj.Attributes().Where(a => a.Name.ToString() == pkAttrName && a.Value.Contains(pkAttr.Value));
                        else
                            docField = docObj.Attributes().Where(a => a.Name.ToString() == pkAttrName && a.Value == pkAttr.Value);

                        if (docField.Any() && !isDu)
                            docObjects.Add(docObj);
                    }
                }
                else if (first)
                {
                    docObjects = docParent.Descendants(obj.Name).ToList();

                    if (docObjects.Count == 0)
                    {
                        docObjects.Add(docParent);
                    }
                }
                else
                {
                    docObjects = docParent.Elements(obj.Name).ToList();
                }

                foreach (KeyValuePair<MIXElement, MIXElement> du in duplicated)
                {
                    du.Key.Add(du.Value);
                    docObjects.Add(du.Value);
                }

                int cnt = -1;

                foreach (MIXElement docObject in docObjects)
                {
                    cnt++;
                    if (obj.Attributes("count").Any() && obj.Attribute("count").Value != cnt.ToString())
                    {
                        continue;
                    }

                    if (obj.Attribute("clearNodeBeforeInsert")?.Value == "1")
                    {
                        docObject.Attributes().Remove();
                        docObject.Elements().Remove();
                    }





                    ReplacePackage_ProcessRMLTemplate(obj, templates, false, pkg, docObject);


                    IEnumerable<MIXElement> addObjects = obj.Elements().Where(e => e.Attribute("addNode")?.Value == "1");

                    foreach (MIXElement addObject in addObjects)
                    {
                        MIXElement newNode = new MIXElement(addObject);
                        ReplacePackage_ProcessRMLTemplate(newNode, templates, true, pkg);

                        newNode.Attributes().Where(a => a.Name.ToString() == "addNode" || a.Name.ToString() == "clearNodeBeforeInsert" || a.Name.ToString() == "makeParentDuplicate").Remove();

                        docObject.Add(newNode);
                    }







                    IEnumerable<MIXAttribute> childFields = obj.Attributes();

                    foreach (MIXAttribute childField in childFields)
                    {
                        MIXAttribute a = docObject.Attributes().Where(e => e.Name.ToString() == childField.Name.ToString()).SingleOrDefault();

                        string atName = childField.Name.ToString();

                        if (a != null)
                        {
                            if (childField.Value == "")
                            {
                                docObject.Attributes().Where(a => a.Name.ToString() == childField.Name.ToString()).Remove();
                            }
                            else
                            {
                                // *************************************************************************************************************
                                // DEPRECATED
                                if (childField.Value.StartsWith("ModInstallerOption"))
                                {
                                    if (childField.Value.Contains(";"))
                                    {
                                        string[] d = childField.Value.Split(';');
                                        a.Value = pkg.GetOptionForDeprecated(d[1], 0);
                                    }
                                    else
                                        a.Value = pkg.GetOptionForDeprecated("0", 0); // for backward compatibility
                                }
                                else
                                // *************************************************************************************************************
                                {
                                    a.Value = pkg.ReplaceAllVariables(childField.Value);
                                }
                            }
                        }
                        else if (!atName.StartsWith("primaryKey_") && atName != "addNode" && atName != "clearNodeBeforeInsert" && atName != "makeParentDuplicate")
                        {
                            var nf = new MIXAttribute(childField);

                            // *************************************************************************************************************
                            // DEPRECATED
                            if (childField.Value.StartsWith("ModInstallerOption"))
                            {
                                if (childField.Value.Contains(";"))
                                {
                                    string[] d = childField.Value.Split(';');
                                    nf.Value = pkg.GetOptionForDeprecated(d[1], 0);
                                }
                                else
                                    nf.Value = pkg.GetOptionForDeprecated("0", 0); // for backward compatibility
                            }
                            else
                            // *************************************************************************************************************
                            {
                                nf.Value = pkg.ReplaceAllVariables(childField.Value);
                            }

                            docObject.Add(nf);
                        }
                    }

                    IEnumerable<MIXElement> childObjects = obj.Elements().Where(e => e.Attribute("addNode") == null);

                    if (childObjects.Any())
                    {
                        ReplacePackage_ReplaceRML(obj, templates, nodesToClear, pkg, docObject);
                    }
                }
            }
        }

        /// <summary>
        /// Process template tags for RML format.
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="templates"></param>
        /// <param name="isAdd"></param>
        /// <param name="docObject"></param>
        private void ReplacePackage_ProcessRMLTemplate(MIXElement obj, IEnumerable<MIXElement> templates, bool isAdd, Package pkg, MIXElement docObject = null)
        {
            IEnumerable<MIXElement> childTemplates;

            if (isAdd)
                childTemplates = obj.Descendants("ModInstallerTemplate");
            else
                childTemplates = obj.Elements("ModInstallerTemplate");

            foreach (MIXElement childTemplate in childTemplates)
            {
                IEnumerable<MIXElement> templateObjects = templates.Where(e => e.Attribute("id").Value == childTemplate.Attribute("id").Value).SingleOrDefault().Elements();

                if (templateObjects != null)
                {
                    foreach (MIXElement template in templateObjects)
                    {
                        MIXElement templateNew = new MIXElement(template);

                        IEnumerable<MIXAttribute> attrs = templateNew.Descendants().Attributes();
                        foreach (var attr in attrs)
                        {
                            attr.Value = pkg.ReplaceAllVariables(attr.Value);
                        }

                        // *************************************************************************************************************
                        // DEPRECATED
                        IEnumerable<MIXAttribute> templateValAttrs = templateNew.Descendants().Attributes().Where(a => a.Value.StartsWith("modInstallerTemplateValue"));
                        templateValAttrs = templateValAttrs.Concat(templateNew.Attributes().Where(a => a.Value.StartsWith("modInstallerTemplateValue")));
                        foreach (MIXAttribute templateValAttr in templateValAttrs)
                        {
                            string[] attrVal = templateValAttr.Value.Split(';');

                            if (attrVal.Length > 1)
                            {
                                templateValAttr.Value = attrVal[1];
                            }

                            if (childTemplate.Attribute(attrVal[0]) != null)
                            {
                                templateValAttr.Value = childTemplate.Attribute(attrVal[0]).Value;
                            }
                        }
                        // *************************************************************************************************************

                        if (isAdd)
                            childTemplate.Parent.Add(templateNew);
                        else
                            docObject.Add(templateNew);
                    }
                }
            }
        }

        private byte[] ReplacePackage_ReplaceBNK(MIXElement parentObject, byte[] bytes, Package pkg)
        {
            byte[] outBytes = bytes;

            IEnumerable<MIXElement> Replaces = parentObject.Elements("Replace");
            foreach (MIXElement Replace in Replaces)
            {
                string find = Replace.Attribute("find").Value;
                string replace = Replace.Attribute("replace").Value;
                string type = Replace.Attribute("type").Value;

                find = pkg.ReplaceAllVariables(find);
                replace = pkg.ReplaceAllVariables(replace);

                byte[] findBytes = FieldTypeConv.Serialize(FieldTypeConv.FromString(type), find);
                byte[] replaceBytes = FieldTypeConv.Serialize(FieldTypeConv.FromString(type), replace);

                //outBytes = Helpers.ReplaceBytes(outBytes, findBytes, replaceBytes);

                BoyerMoore a = new(findBytes);
                List<int> poses = a.SearchAll(outBytes);

                for (int i = 0; i < poses.Count; i++)
                {
                    for (int j = 0; j < findBytes.Length; j++)
                    {
                        outBytes[poses[i] + j] = replaceBytes[j];
                    }
                }
            }

            return outBytes;
        }

        /// <summary>
        /// Nodes which will be deleted.
        /// </summary>
        private void ReplacePackage_ProcessNodesToClear(List<object> nodesToClear, SoundInfo si = null)
        {
            if (nodesToClear.Any())
                foreach (object node in nodesToClear)
                {
                    if (node is BinaryObject)
                    {
                        //node.RemoveNodes();
                        (node as BinaryObject).Parent.Children.Remove(node as BinaryObject);
                    }

                    if (node is MIXElement)
                    {
                        //node.RemoveNodes();
                        (node as MIXElement).Remove();
                    }

                    if (node is SoundInfo.SIEvent)
                        si.Events.Remove(node as SoundInfo.SIEvent);

                    if (node is SoundInfo.SIInitSoundBank)
                        si.InitSoundBanks.Remove(node as SoundInfo.SIInitSoundBank);

                    if (node is SoundInfo.SISoundBank)
                        si.SoundBanks.Remove(node as SoundInfo.SISoundBank);

                    if (node is SoundInfo.SIMemoryNodeAssociation)
                        si.MemoryNodesAssociations.Remove(node as SoundInfo.SIMemoryNodeAssociation);

                    if (node is SoundInfo.SIMemoryNodeAssociation2)
                        si.MemoryNodesAssociations2.Remove(node as SoundInfo.SIMemoryNodeAssociation2);
                }
        }

        public IEnumerable<Package> ReqFiles(string fileName, List<Package> Packages)
        {
            foreach (Package pkg in Packages)
            {
                bool loop = false;
                if (pkg.Replaces != null && pkg.Include)
                    foreach (PkgReplace rpc in pkg.Replaces)
                        if (!loop)
                            if (rpc.CanBeUsed(pkg))
                                foreach (string reqFile in rpc.RequiredFile)
                                    if (!loop)
                                        if (pkg.ReplaceAllVariables(reqFile, false, true).Contains(fileName))
                                        {
                                            yield return pkg;
                                            loop = true;
                                        }

                /*if (pkg.RequiredFile != null && pkg.Include)
                {
                    foreach (string reqFile in pkg.RequiredFile)
                    {
                        if (pkg.ReplaceAllVariables(reqFile, false, true).Contains(fileName))
                        {
                            yield return pkg;
                            break;
                        }
                    }
                }*/
            }
        }
    }
}
