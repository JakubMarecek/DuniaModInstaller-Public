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
using System.IO;
using System.Linq;

namespace ModInstallerDataCore
{
    public class SoundInfo
    {
        public uint Version { get; set; }

        public bool Version14 { get; set; }

        public uint SoundChangeList { get; set; }

        public List<SIEvent> Events { get; set; }

        public List<SIInitSoundBank> InitSoundBanks { get; set; }

        public List<SISoundBank> SoundBanks { get; set; }

        public List<SIMemoryNodeAssociation> MemoryNodesAssociations { get; set; }

        public List<SIMemoryNodeAssociation2> MemoryNodesAssociations2 { get; set; }

        public SoundInfo()
        {
            Events = new();
            InitSoundBanks = new();
            SoundBanks = new();
            MemoryNodesAssociations = new();
            MemoryNodesAssociations2 = new();
        }

        public class SIEvent
        {
            public uint ShortID { set; get; }

            public uint SoundBankID { set; get; }

            public byte Priority { set; get; }

            public byte MemoryNodeId { set; get; }

            public byte MaxRadius { set; get; }

            public byte Unknown { set; get; }

            public float Duration { set; get; }

            public uint Unknown2 { set; get; }

            public List<SIStream> Streams { set; get; }

            public SIEvent()
            {
                Streams = new();
            }
        }

        public class SIStream
        {
            public ulong FileName { set; get; }
        }

        public class SIInitSoundBank
        {
            public uint ShortID { set; get; }
        }

        public class SISoundBank
        {
            public uint ShortID { set; get; }

            public uint Unknown { set; get; }

            public ulong FileName { set; get; }
        }

        public class SIMemoryNodeAssociation
        {
            public uint SoundBankID { set; get; }

            public uint MemoryNodeID { set; get; }
        }

        public class SIMemoryNodeAssociation2
        {
            public uint SoundBankID { set; get; }

            public uint MemoryNodeID { set; get; }
        }

        public static SoundInfo Deserialize(Stream inFile)
        {
            SoundInfo si = new();

            BinaryReader SoundInfoReader = new BinaryReader(inFile);

            si.Version = SoundInfoReader.ReadUInt32();
            uint EventsCount = SoundInfoReader.ReadUInt32();
            uint InitSoundBanksCount = SoundInfoReader.ReadUInt32();
            uint SoundBanksCount = SoundInfoReader.ReadUInt32();

            si.Version14 = si.Version == 14;
            uint MemoryNodeAssociationsCount = 0;
            uint MemoryNodeAssociations2Count = 0;

            if (si.Version14)
            {
                MemoryNodeAssociationsCount = SoundInfoReader.ReadUInt32();
                si.SoundChangeList = SoundInfoReader.ReadUInt32();
                MemoryNodeAssociations2Count = SoundInfoReader.ReadUInt32();
            }

            for (int i = 0; i < EventsCount; i++)
            {
                SIEvent siEvent = new();
                siEvent.ShortID = SoundInfoReader.ReadUInt32();
                siEvent.SoundBankID = SoundInfoReader.ReadUInt32();
                siEvent.Priority = SoundInfoReader.ReadByte();
                siEvent.MemoryNodeId = SoundInfoReader.ReadByte();
                siEvent.MaxRadius = SoundInfoReader.ReadByte();
                siEvent.Unknown = SoundInfoReader.ReadByte();
                siEvent.Duration = SoundInfoReader.ReadSingle();
                si.Events.Add(siEvent);

                if (si.Version14)
                {
                    siEvent.Unknown2 = SoundInfoReader.ReadUInt32();
                    uint StreamsCount = SoundInfoReader.ReadUInt32();

                    for (int j = 0; j < StreamsCount; j++)
                    {
                        SIStream siStream = new();
                        siStream.FileName = SoundInfoReader.ReadUInt64();
                        siEvent.Streams.Add(siStream);
                    }
                }
            }

            for (int i = 0; i < InitSoundBanksCount; i++)
            {
                SIInitSoundBank siInitSoundBank = new();
                siInitSoundBank.ShortID = SoundInfoReader.ReadUInt32();
                si.InitSoundBanks.Add(siInitSoundBank);
            }

            for (int i = 0; i < SoundBanksCount; i++)
            {
                SISoundBank siSoundBank = new();
                siSoundBank.ShortID = SoundInfoReader.ReadUInt32();
                siSoundBank.Unknown = SoundInfoReader.ReadUInt32();
                siSoundBank.FileName = SoundInfoReader.ReadUInt64();
                si.SoundBanks.Add(siSoundBank);
            }

            if (si.Version14)
            {
                for (int i = 0; i < MemoryNodeAssociationsCount; i++)
                {
                    SIMemoryNodeAssociation siMemoryNodeAssociation = new();
                    siMemoryNodeAssociation.SoundBankID = SoundInfoReader.ReadUInt32();
                    siMemoryNodeAssociation.MemoryNodeID = SoundInfoReader.ReadUInt32();
                    si.MemoryNodesAssociations.Add(siMemoryNodeAssociation);
                }

                SoundInfoReader.ReadBytes((int)MemoryNodeAssociationsCount * 8);

                for (int i = 0; i < MemoryNodeAssociations2Count; i++)
                {
                    SIMemoryNodeAssociation2 siMemoryNodeAssociation = new();
                    siMemoryNodeAssociation.SoundBankID = SoundInfoReader.ReadUInt32();
                    siMemoryNodeAssociation.MemoryNodeID = SoundInfoReader.ReadUInt32();
                    si.MemoryNodesAssociations2.Add(siMemoryNodeAssociation);
                }

                SoundInfoReader.ReadBytes((int)MemoryNodeAssociations2Count * 8);
            }

            SoundInfoReader.Dispose();

            return si;
        }

        public void Serialize(MemoryStream outFile)
        {
            outFile.WriteValueU32(Version, 0);
            outFile.WriteValueU32((uint)Events.Count(), 0);
            outFile.WriteValueU32((uint)InitSoundBanks.Count(), 0);
            outFile.WriteValueU32((uint)SoundBanks.Count(), 0);

            if (Version14)
            {
                outFile.WriteValueU32((uint)MemoryNodesAssociations.Count(), 0);
                outFile.WriteValueU32(SoundChangeList, 0);
                outFile.WriteValueU32((uint)MemoryNodesAssociations2.Count(), 0);
            }

            foreach (var Event in Events)
            {
                outFile.WriteValueU32(Event.ShortID, 0);
                outFile.WriteValueU32(Event.SoundBankID, 0);
                outFile.WriteByte(Event.Priority);
                outFile.WriteByte(Event.MemoryNodeId);
                outFile.WriteByte(Event.MaxRadius);
                outFile.WriteByte(Event.Unknown);
                outFile.WriteValueF32(Event.Duration, 0);

                if (Version14)
                {
                    outFile.WriteValueU32(Event.Unknown2, 0);

                    outFile.WriteValueU32((uint)Event.Streams.Count(), 0);
                    foreach (var Str in Event.Streams)
                    {
                        outFile.WriteValueU64(Str.FileName, 0);
                    }
                }
            }

            foreach (var InitSoundBank in InitSoundBanks)
            {
                outFile.WriteValueU32(InitSoundBank.ShortID, 0);
            }

            SoundBanks = SoundBanks.OrderBy(o => o.ShortID).ToList();
            foreach (var SoundBank in SoundBanks)
            {
                outFile.WriteValueU32(SoundBank.ShortID, 0);
                outFile.WriteValueU32(SoundBank.Unknown, 0);
                outFile.WriteValueU64(SoundBank.FileName, 0);
            }

            if (Version14)
            {
                foreach (var MemoryNodeAssociation in MemoryNodesAssociations)
                {
                    outFile.WriteValueU32(MemoryNodeAssociation.SoundBankID, 0);
                    outFile.WriteValueU32(MemoryNodeAssociation.MemoryNodeID, 0);
                }

                outFile.WriteBytes(new byte[MemoryNodesAssociations.Count() * 8]);

                foreach (var MemoryNodeAssociation in MemoryNodesAssociations2)
                {
                    outFile.WriteValueU32(MemoryNodeAssociation.SoundBankID, 0);
                    outFile.WriteValueU32(MemoryNodeAssociation.MemoryNodeID, 0);
                }

                outFile.WriteBytes(new byte[MemoryNodesAssociations2.Count() * 8]);
            }
        }

        /*
        public static void ConvertXml(Stream inFile, MemoryStream outFile)
        {
            XDocument doc = XDocument.Load(inFile);
            XElement root = doc.Element("SoundInfo");

            string version = root.Attribute("Version").Value;
            outFile.WriteValueU32(uint.Parse(version), 0);

            IEnumerable<XElement> Events = root.Element("Events").Elements("Event");
            IEnumerable<XElement> InitSoundBanks = root.Element("InitSoundBanks").Elements("InitBank");
            IEnumerable<XElement> SoundBanks = root.Element("SoundBanks").Elements("Bank");
            outFile.WriteValueU32((uint)Events.Count(), 0);
            outFile.WriteValueU32((uint)InitSoundBanks.Count(), 0);
            outFile.WriteValueU32((uint)SoundBanks.Count(), 0);

            IEnumerable<XElement> MemoryNodeAssociations = null;
            IEnumerable<XElement> MemoryNodeAssociations2 = null;
            if (version == "14")
            {
                MemoryNodeAssociations = root.Element("MemoryNodeAssociations").Elements("MemoryNodeAssociation");
                MemoryNodeAssociations2 = root.Element("MemoryNodeAssociations2").Elements("MemoryNodeAssociation");
                string SoundChangeList = root.Attribute("SoundChangeList").Value;

                outFile.WriteValueU32((uint)MemoryNodeAssociations.Count(), 0);
                outFile.WriteValueU32(uint.Parse(SoundChangeList), 0);
                outFile.WriteValueU32((uint)MemoryNodeAssociations2.Count(), 0);
            }

            foreach (XElement Event in Events)
            {
                string ShortID = Event.Attribute("ShortID").Value;
                string SoundBankID = Event.Attribute("SoundBankID").Value;
                string Priority = Event.Attribute("Priority").Value;
                string MemoryNodeId = Event.Attribute("MemoryNodeId").Value;
                string MaxRadius = Event.Attribute("MaxRadius").Value;
                string Unknown = Event.Attribute("Unknown").Value;
                string Duration = Event.Attribute("Duration").Value;

                outFile.WriteValueU32(uint.Parse(ShortID), 0);
                outFile.WriteValueU32(uint.Parse(SoundBankID), 0);
                outFile.WriteByte((byte)int.Parse(Priority));
                outFile.WriteByte((byte)int.Parse(MemoryNodeId));
                outFile.WriteByte((byte)int.Parse(MaxRadius));
                outFile.WriteByte((byte)int.Parse(Unknown));
                outFile.WriteValueF32(float.Parse(Duration, CultureInfo.InvariantCulture), 0);

                if (version == "14")
                {
                    string Unknown2 = Event.Attribute("Unknown2").Value;
                    outFile.WriteValueU32(uint.Parse(Unknown2), 0);

                    IEnumerable<XElement> Streams = Event.Element("Streams")?.Elements("Stream");
                    outFile.WriteValueU32((uint)(Streams != null ? Streams.Count() : 0), 0);
                    if (Streams != null && Streams.Count() > 0)
                    {
                        foreach (XElement Str in Streams)
                        {
                            outFile.WriteValueU64(Helpers.FileNameToHash(Str.Value.ToLowerInvariant()), 0);
                        }
                    }
                }
            }

            foreach (XElement InitSoundBank in InitSoundBanks)
            {
                string ShortID = InitSoundBank.Attribute("ShortID").Value;
                outFile.WriteValueU32(uint.Parse(ShortID), 0);
            }

            foreach (XElement SoundBank in SoundBanks)
            {
                string ShortID = SoundBank.Attribute("ShortID").Value;
                string Unknown = SoundBank.Attribute("Unknown").Value;
                string bnkFileName = SoundBank.Attribute("bnkFileName").Value.ToString().ToLowerInvariant();

                outFile.WriteValueU32(uint.Parse(ShortID), 0);
                outFile.WriteValueU32(uint.Parse(Unknown), 0);
                outFile.WriteValueU64(Gibbed.Dunia2.FileFormats.CRC64.Hash(bnkFileName), 0);
            }

            if (version == "14")
            {
                foreach (XElement MemoryNodeAssociation in MemoryNodeAssociations)
                {
                    string SoundBankID = MemoryNodeAssociation.Attribute("SoundBankID").Value;
                    string MemoryNodeID = MemoryNodeAssociation.Attribute("MemoryNodeID").Value;
                    outFile.WriteValueU32(uint.Parse(SoundBankID), 0);
                    outFile.WriteValueU32(uint.Parse(MemoryNodeID), 0);
                }

                outFile.WriteBytes(new byte[MemoryNodeAssociations.Count() * 8]);

                foreach (XElement MemoryNodeAssociation in MemoryNodeAssociations2)
                {
                    string SoundBankID = MemoryNodeAssociation.Attribute("SoundBankID").Value;
                    string MemoryNodeID = MemoryNodeAssociation.Attribute("MemoryNodeID").Value;
                    outFile.WriteValueU32(uint.Parse(SoundBankID), 0);
                    outFile.WriteValueU32(uint.Parse(MemoryNodeID), 0);
                }

                outFile.WriteBytes(new byte[MemoryNodeAssociations2.Count() * 8]);
            }
        }

        public static void ConvertBin(Stream inFile, Stream outFile)
        {
            BinaryReader SoundInfoReader = new BinaryReader(inFile);

            XmlDocument xmlDoc = new XmlDocument();

            XmlDeclaration xmldecl;
            xmldecl = xmlDoc.CreateXmlDeclaration("1.0", "utf-8", "yes");

            XmlNode rootNode = xmlDoc.CreateElement("SoundInfo");
            xmlDoc.AppendChild(rootNode);

            xmlDoc.InsertBefore(xmldecl, rootNode);

            uint Version = SoundInfoReader.ReadUInt32();
            uint EventsCount = SoundInfoReader.ReadUInt32();
            uint InitSoundBanksCount = SoundInfoReader.ReadUInt32();
            uint SoundBanksCount = SoundInfoReader.ReadUInt32();

            bool ver14 = Version == 14;
            uint MemoryNodeAssociationsCount = 0;
            uint SoundChangeList = 0;
            uint MemoryNodeAssociations2Count = 0;
            if (ver14)
            {
                MemoryNodeAssociationsCount = SoundInfoReader.ReadUInt32();
                SoundChangeList = SoundInfoReader.ReadUInt32();
                MemoryNodeAssociations2Count = SoundInfoReader.ReadUInt32();

                XmlAttribute rootNodeAttributeSoundChangeList = xmlDoc.CreateAttribute("SoundChangeList");
                rootNodeAttributeSoundChangeList.Value = SoundChangeList.ToString();
                rootNode.Attributes.Append(rootNodeAttributeSoundChangeList);
            }

            XmlAttribute rootNodeAttributeVersion = xmlDoc.CreateAttribute("Version");
            rootNodeAttributeVersion.Value = Version.ToString();
            rootNode.Attributes.Append(rootNodeAttributeVersion);

            XmlNode EventsNode = xmlDoc.CreateElement("Events");
            rootNode.AppendChild(EventsNode);

            for (int i = 0; i < EventsCount; i++)
            {
                uint ShortID = SoundInfoReader.ReadUInt32();
                uint SoundBankID = SoundInfoReader.ReadUInt32();
                byte Priority = SoundInfoReader.ReadByte();
                byte MemoryNodeId = SoundInfoReader.ReadByte();
                byte MaxRadius = SoundInfoReader.ReadByte();
                byte Unknown = SoundInfoReader.ReadByte();
                float Duration = SoundInfoReader.ReadSingle();

                XmlNode EventNode = xmlDoc.CreateElement("Event");
                EventsNode.AppendChild(EventNode);

                XmlAttribute EventNodeAttributeShortID = xmlDoc.CreateAttribute("ShortID");
                EventNodeAttributeShortID.Value = ShortID.ToString();
                EventNode.Attributes.Append(EventNodeAttributeShortID);

                XmlAttribute EventNodeAttributeSoundBankID = xmlDoc.CreateAttribute("SoundBankID");
                EventNodeAttributeSoundBankID.Value = SoundBankID.ToString();
                EventNode.Attributes.Append(EventNodeAttributeSoundBankID);

                XmlAttribute EventNodeAttributePriority = xmlDoc.CreateAttribute("Priority");
                EventNodeAttributePriority.Value = ((int)Priority).ToString();
                EventNode.Attributes.Append(EventNodeAttributePriority);

                XmlAttribute EventNodeAttributeMemoryNodeId = xmlDoc.CreateAttribute("MemoryNodeId");
                EventNodeAttributeMemoryNodeId.Value = ((int)MemoryNodeId).ToString();
                EventNode.Attributes.Append(EventNodeAttributeMemoryNodeId);

                XmlAttribute EventNodeAttributeMaxRadius = xmlDoc.CreateAttribute("MaxRadius");
                EventNodeAttributeMaxRadius.Value = ((int)MaxRadius).ToString();
                EventNode.Attributes.Append(EventNodeAttributeMaxRadius);

                XmlAttribute EventNodeAttributeUnknown = xmlDoc.CreateAttribute("Unknown");
                EventNodeAttributeUnknown.Value = ((int)Unknown).ToString();
                EventNode.Attributes.Append(EventNodeAttributeUnknown);

                XmlAttribute EventNodeAttributeDuration = xmlDoc.CreateAttribute("Duration");
                EventNodeAttributeDuration.Value = Duration.ToString(CultureInfo.InvariantCulture);
                EventNode.Attributes.Append(EventNodeAttributeDuration);

                if (ver14)
                {
                    uint unknown2 = SoundInfoReader.ReadUInt32();
                    uint StreamsCount = SoundInfoReader.ReadUInt32();

                    XmlAttribute EventNodeAttributeUnknown2 = xmlDoc.CreateAttribute("Unknown2");
                    EventNodeAttributeUnknown2.Value = unknown2.ToString();
                    EventNode.Attributes.Append(EventNodeAttributeUnknown2);

                    if (StreamsCount > 0)
                    {
                        XmlNode StreamsNode = xmlDoc.CreateElement("Streams");
                        EventNode.AppendChild(StreamsNode);

                        for (int j = 0; j < StreamsCount; j++)
                        {
                            ulong StreamFileNameHash = SoundInfoReader.ReadUInt64();

                            XmlNode StreamNode = xmlDoc.CreateElement("Stream");
                            StreamNode.InnerText = "__unknown\\" + StreamFileNameHash.ToString("X16");
                            StreamsNode.AppendChild(StreamNode);
                        }
                    }
                }
            }

            XmlNode InitSoundBanksNode = xmlDoc.CreateElement("InitSoundBanks");
            rootNode.AppendChild(InitSoundBanksNode);

            for (int i = 0; i < InitSoundBanksCount; i++)
            {
                uint ShortID = SoundInfoReader.ReadUInt32();

                XmlNode InitBankNode = xmlDoc.CreateElement("InitBank");
                InitSoundBanksNode.AppendChild(InitBankNode);

                XmlAttribute InitBankNodeAttributeShortID = xmlDoc.CreateAttribute("ShortID");
                InitBankNodeAttributeShortID.Value = ShortID.ToString();
                InitBankNode.Attributes.Append(InitBankNodeAttributeShortID);
            }

            XmlNode SoundBanksNode = xmlDoc.CreateElement("SoundBanks");
            rootNode.AppendChild(SoundBanksNode);

            for (int i = 0; i < SoundBanksCount; i++)
            {
                uint ShortID = SoundInfoReader.ReadUInt32();
                uint Unknown = SoundInfoReader.ReadUInt32();
                ulong bnkFileNameHash = SoundInfoReader.ReadUInt64();

                XmlNode BankNode = xmlDoc.CreateElement("Bank");
                SoundBanksNode.AppendChild(BankNode);

                XmlAttribute BankNodeAttributeShortID = xmlDoc.CreateAttribute("ShortID");
                BankNodeAttributeShortID.Value = ShortID.ToString();
                BankNode.Attributes.Append(BankNodeAttributeShortID);

                XmlAttribute BankNodeAttributeUnknown = xmlDoc.CreateAttribute("Unknown");
                BankNodeAttributeUnknown.Value = Unknown.ToString();
                BankNode.Attributes.Append(BankNodeAttributeUnknown);

                XmlAttribute BankNodeAttributebnkFileName = xmlDoc.CreateAttribute("bnkFileName");
                BankNodeAttributebnkFileName.Value = "soundbinary\\" + ShortID.ToString() + ".bnk";
                BankNode.Attributes.Append(BankNodeAttributebnkFileName);
            }

            if (ver14)
            {
                XmlNode MemoryNodeAssociationsNode = xmlDoc.CreateElement("MemoryNodeAssociations");
                rootNode.AppendChild(MemoryNodeAssociationsNode);

                for (int i = 0; i < MemoryNodeAssociationsCount; i++)
                {
                    uint SoundBankID = SoundInfoReader.ReadUInt32();
                    uint MemoryNodeID = SoundInfoReader.ReadUInt32();

                    XmlNode MemoryNodeAssociationNode = xmlDoc.CreateElement("MemoryNodeAssociation");
                    MemoryNodeAssociationsNode.AppendChild(MemoryNodeAssociationNode);

                    XmlAttribute BankNodeAttributeSoundBankID = xmlDoc.CreateAttribute("SoundBankID");
                    BankNodeAttributeSoundBankID.Value = SoundBankID.ToString();
                    MemoryNodeAssociationNode.Attributes.Append(BankNodeAttributeSoundBankID);

                    XmlAttribute BankNodeAttributeMemoryNodeID = xmlDoc.CreateAttribute("MemoryNodeID");
                    BankNodeAttributeMemoryNodeID.Value = MemoryNodeID.ToString();
                    MemoryNodeAssociationNode.Attributes.Append(BankNodeAttributeMemoryNodeID);
                }

                SoundInfoReader.ReadBytes((int)MemoryNodeAssociationsCount * 8);

                XmlNode MemoryNodeAssociations2Node = xmlDoc.CreateElement("MemoryNodeAssociations2");
                rootNode.AppendChild(MemoryNodeAssociations2Node);

                for (int i = 0; i < MemoryNodeAssociations2Count; i++)
                {
                    uint SoundBankID = SoundInfoReader.ReadUInt32();
                    uint MemoryNodeID = SoundInfoReader.ReadUInt32();

                    XmlNode MemoryNodeAssociationNode = xmlDoc.CreateElement("MemoryNodeAssociation");
                    MemoryNodeAssociations2Node.AppendChild(MemoryNodeAssociationNode);

                    XmlAttribute BankNodeAttributeSoundBankID = xmlDoc.CreateAttribute("SoundBankID");
                    BankNodeAttributeSoundBankID.Value = SoundBankID.ToString();
                    MemoryNodeAssociationNode.Attributes.Append(BankNodeAttributeSoundBankID);

                    XmlAttribute BankNodeAttributeMemoryNodeID = xmlDoc.CreateAttribute("MemoryNodeID");
                    BankNodeAttributeMemoryNodeID.Value = MemoryNodeID.ToString();
                    MemoryNodeAssociationNode.Attributes.Append(BankNodeAttributeMemoryNodeID);
                }

                SoundInfoReader.ReadBytes((int)MemoryNodeAssociations2Count * 8);
            }

            SoundInfoReader.Dispose();

            xmlDoc.Save(outFile);
        }*/
    }
}
