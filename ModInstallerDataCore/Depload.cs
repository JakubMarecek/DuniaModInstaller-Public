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

using Gibbed.IO;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ModInstallerDataCore
{
    class DependentFile
    {
        public int DependencyFilesStartIndex { set; get; }

        public int CountOfDependencyFiles { set; get; }

        public ulong FileHash { set; get; }
    }

    class DependencyLoaderItem
    {
        public ulong FileName { set; get; }

        public List<DependencyLoaderItemChild> Children { set; get; }
    }

    class DependencyLoaderItemChild
    {
        public ulong FileName { set; get; }

        public string Type { set; get; }
    }

    class Depload
    {
        public Dictionary<uint, string> strings;

        public Depload()
        {
            string[] types = new string[] {
                "CNomadResource",
                "CMarkupResource",
                "CSoundResource",
                "CParticlesSystemParamResource",
                "CEntityArchetypeRes",
                "CMotionMatchingClipsResource",
                "CAnimationResource",
                "CPoseAnimationResource",
                "CMoveResource",
                "CDominoGlobalsResource",
                "CDominoBoxResource",
                "CBinkResource",
                "CMaterialResource",
                "CTextureResource",
                "CGlobalIlluminationNomadResource",
                "CGeometryResource",
                "CSkeletonResource",
                "CPoseDefinitionResource",
                "CTextureArraySliceResource",
                "CMotionMatchingResource",
                "CAnimationTrackCollectionResource",
                "CFireUIResource",
                "CFireTextureResource",
                "CFireUiFontResource",
                "CFireUiBlobResource",
                "CVectorDisplacementResource",
                "CMovementResource",
                "CParticlesEmitterParamResource",
                "CGSFResource",
                "CAnimationPackageResource",
                "CResourceContainer",
                "CDialogStimuliResource"
            };

            strings = new Dictionary<uint, string>();

            foreach (string type in types)
            {
                strings.Add(Gibbed.Dunia2.FileFormats.CRC32.Hash(type), type);
            }
        }

        public List<DependencyLoaderItem> ConvertDat(Stream inFile)
        {
            BinaryReader DeploadReader = new BinaryReader(inFile);

            List<DependentFile> DependentFiles = new List<DependentFile>();
            List<ulong> DependencyFiles = new List<ulong>();
            List<byte> DependencyFilesTypes = new List<byte>();
            List<string> Types = new List<string>();

            int DependentFilesCount = DeploadReader.ReadInt32();
            for (int i = 0; i < DependentFilesCount; i++)
            {
                int dependencyFilesStartIndex = DeploadReader.ReadInt32();
                int countOfDependencyFiles = DeploadReader.ReadInt32();
                ulong fileHash = DeploadReader.ReadUInt64();
                DependentFiles.Add(new DependentFile { DependencyFilesStartIndex = dependencyFilesStartIndex, CountOfDependencyFiles = countOfDependencyFiles, FileHash = fileHash });
            }

            int DependencyFilesCount = DeploadReader.ReadInt32();
            for (int i = 0; i < DependencyFilesCount; i++)
            {
                ulong fileHash = DeploadReader.ReadUInt64();
                DependencyFiles.Add(fileHash);
            }

            int DependencyFilesTypesCount = DeploadReader.ReadInt32();
            for (int i = 0; i < DependencyFilesTypesCount; i++)
            {
                byte fileTypeIndex = DeploadReader.ReadByte();
                DependencyFilesTypes.Add(fileTypeIndex);
            }

            int TypesCount = DeploadReader.ReadInt32();
            for (int i = 0; i < TypesCount; i++)
            {
                uint typeHash = DeploadReader.ReadUInt32();
                Types.Add(strings.ContainsKey(typeHash) ? strings[typeHash] : typeHash.ToString("X8"));
            }

            DeploadReader.Dispose();

            // ****************************************************************************************************
            // ********** Proccess
            // ****************************************************************************************************

            List<DependencyLoaderItem> dependencyLoaderItems = new List<DependencyLoaderItem>();

            for (int i = 0; i < DependentFiles.Count; i++)
            {
                DependencyLoaderItem dependencyLoaderItem = new DependencyLoaderItem();
                dependencyLoaderItem.FileName = DependentFiles[i].FileHash;
                dependencyLoaderItem.Children = new List<DependencyLoaderItemChild>();

                for (int j = 0; j < DependentFiles[i].CountOfDependencyFiles; j++)
                {
                    DependencyLoaderItemChild dependencyLoaderItemChild = new DependencyLoaderItemChild();
                    dependencyLoaderItemChild.FileName = DependencyFiles[DependentFiles[i].DependencyFilesStartIndex + j];
                    dependencyLoaderItemChild.Type = Types[DependencyFilesTypes[DependentFiles[i].DependencyFilesStartIndex + j]];
                    dependencyLoaderItem.Children.Add(dependencyLoaderItemChild);
                }

                dependencyLoaderItems.Add(dependencyLoaderItem);
            }

            return dependencyLoaderItems;

            // ****************************************************************************************************
            // ********** Write
            // ****************************************************************************************************
            /*
            XmlDocument xmlDoc = new XmlDocument();

            XmlDeclaration xmldecl;
            xmldecl = xmlDoc.CreateXmlDeclaration("1.0", "utf-8", "yes");

            XmlNode rootNode = xmlDoc.CreateElement("root");
            xmlDoc.AppendChild(rootNode);

            xmlDoc.InsertBefore(xmldecl, rootNode);

            for (int i = 0; i < dependencyLoaderItems.Count; i++)
            {
                XmlNode FileNode = xmlDoc.CreateElement("CBinaryResourceContainer");
                rootNode.AppendChild(FileNode);

                XmlAttribute FileNameAttribute = xmlDoc.CreateAttribute("ID");
                FileNameAttribute.Value = dependencyLoaderItems[i].fileName;
                FileNode.Attributes.Append(FileNameAttribute);

                for (int j = 0; j < dependencyLoaderItems[i].depFiles.Count; j++)
                {
                    XmlNode DependencyNode = xmlDoc.CreateElement(Types[dependencyLoaderItems[i].depTypes[j]]);
                    FileNode.AppendChild(DependencyNode);

                    XmlAttribute DependencyFileNameAttribute = xmlDoc.CreateAttribute("ID");
                    DependencyFileNameAttribute.Value = dependencyLoaderItems[i].depFiles[j];
                    DependencyNode.Attributes.Append(DependencyFileNameAttribute);
                }
            }

            xmlDoc.Save(outFile);*/
        }

        public void ConvertXml(MemoryStream outFile, List<DependencyLoaderItem> dependencyLoaderItems)
        {
            SortedDictionary<ulong, DependentFile> DependentFiles = new SortedDictionary<ulong, DependentFile>();
            List<ulong> DependencyFiles = new List<ulong>();
            List<byte> DependencyFilesTypes = new List<byte>();
            List<string> Types = new List<string>();

            foreach (DependencyLoaderItem dependencyLoaderItem in dependencyLoaderItems)
            {
                DependentFile dependentFile = new DependentFile();
                dependentFile.DependencyFilesStartIndex = DependencyFiles.Count;
                dependentFile.FileHash = dependencyLoaderItem.FileName;

                int i = 0;
                foreach (DependencyLoaderItemChild dependency in dependencyLoaderItem.Children)
                {
                    string dependType = dependency.Type;

                    if (!Types.Contains(dependType))
                        Types.Add(dependType);

                    DependencyFiles.Add(dependency.FileName);
                    DependencyFilesTypes.Add((byte)Types.FindIndex(a => a == dependType));
                    i++;
                }

                dependentFile.CountOfDependencyFiles = i;

                //DependentFiles.Add(fileHash, dependentFile);
                DependentFiles[dependencyLoaderItem.FileName] = dependentFile;
            }

            /*
            XDocument doc = XDocument.Load(inFile);
            XElement root = doc.Element("root");

            IEnumerable<XElement> DependentFilesXML = root.Elements("CBinaryResourceContainer");
            foreach (XElement DependentFileXML in DependentFilesXML)
            {
                string fileName = DependentFileXML.Attribute("ID").Value.ToLowerInvariant();
                ulong fileHash = ulong.Parse(fileName, NumberStyles.AllowHexSpecifier);

                DependentFile dependentFile = new DependentFile();
                dependentFile.DependencyFilesStartIndex = DependencyFiles.Count;
                dependentFile.FileHash = fileHash;

                int i = 0;
                IEnumerable<XElement> dependencies = DependentFileXML.Elements();
                foreach (XElement dependency in dependencies)
                {
                    string dependFileName = dependency.Attribute("ID").Value.ToString().ToLowerInvariant();
                    string dependType = dependency.Name.ToString();

                    if (!Types.Contains(dependType))
                        Types.Add(dependType);

                    DependencyFiles.Add(ulong.Parse(dependFileName, NumberStyles.AllowHexSpecifier));
                    DependencyFilesTypes.Add((byte)Types.FindIndex(a => a == dependType));
                    i++;
                }

                dependentFile.CountOfDependencyFiles = i;

                //DependentFiles.Add(fileHash, dependentFile);
                DependentFiles[fileHash] = dependentFile;
            }*/

            outFile.WriteValueS32(DependentFiles.Count, 0);

            foreach (ulong dependentFileHash in DependentFiles.Keys)
            {
                var dependentFile = DependentFiles[dependentFileHash];

                outFile.WriteValueS32(dependentFile.DependencyFilesStartIndex, 0);
                outFile.WriteValueS32(dependentFile.CountOfDependencyFiles, 0);
                outFile.WriteValueU64(dependentFile.FileHash);
            }

            outFile.WriteValueS32(DependencyFiles.Count, 0);
            for (int i = 0; i < DependencyFiles.Count; i++)
            {
                outFile.WriteValueU64(DependencyFiles[i]);
            }

            outFile.WriteValueS32(DependencyFilesTypes.Count, 0);
            for (int i = 0; i < DependencyFilesTypes.Count; i++)
            {
                outFile.WriteByte(DependencyFilesTypes[i]);
            }

            outFile.WriteValueS32(Types.Count, 0);
            for (int i = 0; i < Types.Count; i++)
            {
                uint type = 0;

                if (strings.ContainsValue(Types[i]))
                    type = Gibbed.Dunia2.FileFormats.CRC32.Hash(Types[i]);
                else
                    type = uint.Parse(Types[i], NumberStyles.AllowHexSpecifier);

                outFile.WriteValueU32(type, 0);
            }
        }
    }
}
