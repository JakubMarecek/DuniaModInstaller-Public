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
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ModInstallerDataCore
{
    public class CCombinedMoveFile
    {
        public static List<OffsetsHashesArrayItem> offsetsHashesArray;
        public static Dictionary<uint, ulong> offsetsHashesDict;
        public static Dictionary<ulong, PerMoveResourceInfoItem> perMoveResourceInfos;

        public CCombinedMoveFile()
        {
        }

        public void ConvertBin(Stream CombinedMoveFileStream, GameType currentGame, out MoveBinDataChunkItem moveBinDataChunkItem, out BinaryObjectFile fcbBinaryObjectFile)
        {
            offsetsHashesDict = new Dictionary<uint, ulong>();
            perMoveResourceInfos = new Dictionary<ulong, PerMoveResourceInfoItem>();
            moveBinDataChunkItem = new MoveBinDataChunkItem();

            BinaryReader CombinedMoveFileReader = new BinaryReader(CombinedMoveFileStream);

            uint moveCount = CombinedMoveFileReader.ReadUInt32();
            uint moveDataSize = CombinedMoveFileReader.ReadUInt32();
            uint fcbDataSize = CombinedMoveFileReader.ReadUInt32();

            if (moveCount != 64 && moveCount != 65)
            {
                moveBinDataChunkItem = null;
                fcbBinaryObjectFile = null;
                return;
            }

            moveBinDataChunkItem.Fields.Add("Version", moveCount.ToString());

            byte[] moveData = CombinedMoveFileReader.ReadBytes((int)moveDataSize);
            byte[] fcbData = CombinedMoveFileReader.ReadBytes((int)fcbDataSize);

            //****

            var bof = new BinaryObjectFile();
            bof.Deserialize(new MemoryStream(fcbData));
            fcbBinaryObjectFile = bof;

            foreach (BinaryObject fixupChilds in bof.Root.Children)
            {
                if (fixupChilds.Fields.Count == 2 && fixupChilds.Fields.ContainsKey(CRC32.Hash("offsetsArray")) && fixupChilds.Fields.ContainsKey(CRC32.Hash("hashesArray")))
                {
                    OffsetsHashesArray_Deserialize(fixupChilds.Fields);
                    fixupChilds.Fields.Clear();
                }
                else if (fixupChilds.Fields.Count == 3 && fixupChilds.Fields.ContainsKey(CRC32.Hash("rootNodeIds")) && fixupChilds.Fields.ContainsKey(CRC32.Hash("resourcePathIds")))
                {
                    PerMoveResourceInfo_Deserialize(fixupChilds.Fields);
                    fixupChilds.Fields.Clear();
                }
            }

            //****

            uint currentOffset = 0;
            Stream moveDataStream = new MemoryStream(moveData);
            for (int i = 0; i < perMoveResourceInfos.Count(); i++)
            {
                long currentPos = moveDataStream.Position;
                ulong resourcePathId = BitConverter.ToUInt64(moveDataStream.ReadBytes(sizeof(ulong)));
                moveDataStream.Seek(currentPos, SeekOrigin.Begin);

                PerMoveResourceInfoItem pmri = perMoveResourceInfos[resourcePathId];

                uint chunkLen = pmri.size;

                byte[] chunk = moveDataStream.ReadBytes((int)chunkLen);

                var moveBinDataChunk = new MoveBinDataChunk(currentOffset, currentGame);
                var item = moveBinDataChunk.Deserialize(chunk, pmri.rootNodeId);
                moveBinDataChunkItem.Children.Add(item);

                currentOffset += chunkLen;
            }

            //****

            CombinedMoveFileReader.Dispose();
            CombinedMoveFileStream.Dispose();
        }

        public void ConvertXml(MemoryStream outFile, MoveBinDataChunkItem moveBinDataChunkItem, BinaryObjectFile fcbBinaryObjectFile, GameType currentGame)
        {
            offsetsHashesArray = new List<OffsetsHashesArrayItem>();
            perMoveResourceInfos = new Dictionary<ulong, PerMoveResourceInfoItem>();

            uint ver = uint.Parse(moveBinDataChunkItem.Fields["Version"]);

            List<byte[]> chunks = new List<byte[]>();
            uint currentOffset = 0;
            for (int i = 0; i < moveBinDataChunkItem.Children.Count(); i++)
            {
                var moveBinDataChunk = new MoveBinDataChunk(currentOffset, currentGame);
                byte[] chunk = moveBinDataChunk.Serialize(moveBinDataChunkItem.Children[i]);

                chunks.Add(chunk);

                currentOffset += (uint)chunk.Length;
            }

            byte[] chunksByte = chunks.SelectMany(byteArr => byteArr).ToArray();

            foreach (BinaryObject fixupChilds in fcbBinaryObjectFile.Root.Children)
            {
                OffsetsHashesArray_Serialize(fixupChilds);
                PerMoveResourceInfo_Serialize(fixupChilds);
            }

            MemoryStream stream = new MemoryStream();
            fcbBinaryObjectFile.Serialize(stream);


            byte[] fcbByte = stream.ToArray();

            outFile.WriteValueU32(ver);
            outFile.WriteValueU32((uint)chunksByte.Length);
            outFile.WriteValueU32((uint)fcbByte.Length);
            outFile.WriteBytes(chunksByte);
            outFile.WriteBytes(fcbByte);
        }

        public enum ParamNames : uint
        {
            ANIMPARAM = 3324928103,
            POSEANIMPARAM = 698988808,
            MOTIONMATCHINGPARAM = 2395932676,
            BLENDPARAM = 1608936243,
            CURVEPARAM = 3020094394,
            CLIPPARAM = 438514225,
            LAYERPARAM = 1304798653,
            LOOAKATPARAM = 3106312372,
            MOVEBLENDPARAM = 1606123814,
            MOVESTATEPARAM = 3105302744,
            PMSVALUEPARAM = 2803151549,
            RAGDOLLPARAM = 1761566118,
            SECONDARYMOTIONPARAM = 670538874,
            BLENDADJUSTPARAM = 1387024244,
            MOTIONMATCHINGANIMSPEEDPARAM = 2695365952,
            MOTIONMATCHINGANIMMOTIONPARAM = 2309232124
        }

        private void OffsetsHashesArray_Deserialize(Dictionary<uint, byte[]> node)
        {
            var offsetsArray = Helpers.UnpackArray(node[CRC32.Hash("offsetsArray")], 4);
            var hashesArray = Helpers.UnpackArray(node[CRC32.Hash("hashesArray")], 8);

            for (int i = 0; i < offsetsArray.Count(); i++)
            {
                offsetsHashesDict.Add(BitConverter.ToUInt32(offsetsArray[i], 0), BitConverter.ToUInt64(hashesArray[i], 0));

                //Program.offsetsHashesArray.Add(new OffsetsHashesArray(BitConverter.ToUInt32(offsetsArray[i], 0), BitConverter.ToUInt64(hashesArray[i], 0), node.NameHash));

                /*writer.WriteStartElement("fixup");
                writer.WriteAttributeString("offset", BitConverter.ToUInt32(offsetsArray[i], 0).ToString());
                writer.WriteAttributeString("hash", Helpers.ByteArrayToString(hashesArray[i]));*/
                /*
                byte[] hashesArrayRev = new byte[hashesArray[i].Length];
                for (int j = 0; j < hashesArray[i].Length; j++)
                {
                    hashesArrayRev[j] = hashesArray[i][j];
                }
                Array.Reverse(hashesArrayRev);
                ulong aaa = ulong.Parse(ByteArrayToString(hashesArrayRev), NumberStyles.HexNumber);
                if (FCBConverter.Program.m_HashList.ContainsKey(aaa))
                {
                    string name = FCBConverter.Program.m_HashList[aaa];
                    writer.WriteAttributeString("hash", name);
                }
                else
                    writer.WriteAttributeString("hash", ByteArrayToString(hashesArray[i]));
                */
                //writer.WriteEndElement();

                //Program.combinedMoveFileHelper.Add(node.NameHash.ToString("X8"), offsetsArray[i], hashesArray[i]);
            }
        }

        private void OffsetsHashesArray_Serialize(BinaryObject node)
        {
            if (!Enum.IsDefined(typeof(ParamNames), node.NameHash))
                return;

            List<byte[]> fixupsOffsets = new List<byte[]>();
            List<byte[]> fixupsHashes = new List<byte[]>();

            for (int i = 0; i < offsetsHashesArray.Count(); i++)
            {
                if ((uint)offsetsHashesArray[i].param == node.NameHash)
                {
                    fixupsOffsets.Add(BitConverter.GetBytes(offsetsHashesArray[i].offset));
                    fixupsHashes.Add(BitConverter.GetBytes(offsetsHashesArray[i].hash));
                }
            }

            if (fixupsOffsets.Count > 0)
            {
                fixupsOffsets.Insert(0, BitConverter.GetBytes(fixupsOffsets.Count));
                fixupsHashes.Insert(0, BitConverter.GetBytes(fixupsHashes.Count));

                node.Fields.Add(CRC32.Hash("offsetsArray"), fixupsOffsets.SelectMany(byteArr => byteArr).ToArray());
                node.Fields.Add(CRC32.Hash("hashesArray"), fixupsHashes.SelectMany(byteArr => byteArr).ToArray());
            }
        }

        private void PerMoveResourceInfo_Deserialize(Dictionary<uint, byte[]> node)
        {
            var sizes = Helpers.UnpackArray(node[CRC32.Hash("sizes")], 4);
            var rootNodeIds = Helpers.UnpackArray(node[CRC32.Hash("rootNodeIds")], 8);
            var resourcePathIds = Helpers.UnpackArray(node[CRC32.Hash("resourcePathIds")], 8);

            for (int i = 0; i < sizes.Count(); i++)
            {
                perMoveResourceInfos.Add(BitConverter.ToUInt64(resourcePathIds[i], 0), new PerMoveResourceInfoItem(BitConverter.ToUInt32(sizes[i], 0), BitConverter.ToUInt64(rootNodeIds[i], 0)));
            }
        }

        private void PerMoveResourceInfo_Serialize(BinaryObject node)
        {
            if (node.NameHash != 1650810464)
                return;

            List<byte[]> sizes = new List<byte[]>();
            List<byte[]> rootNodeIds = new List<byte[]>();
            List<byte[]> resourcePathIds = new List<byte[]>();

            foreach (KeyValuePair<ulong, PerMoveResourceInfoItem> a in perMoveResourceInfos)
            {
                sizes.Add(BitConverter.GetBytes(a.Value.size));
                rootNodeIds.Add(BitConverter.GetBytes(a.Value.rootNodeId));
                resourcePathIds.Add(BitConverter.GetBytes(a.Key));
            }

            if (sizes.Count > 0)
            {
                sizes.Insert(0, BitConverter.GetBytes(sizes.Count));
                rootNodeIds.Insert(0, BitConverter.GetBytes(rootNodeIds.Count));
                resourcePathIds.Insert(0, BitConverter.GetBytes(resourcePathIds.Count));

                node.Fields.Add(CRC32.Hash("sizes"), sizes.SelectMany(byteArr => byteArr).ToArray());
                node.Fields.Add(CRC32.Hash("rootNodeIds"), rootNodeIds.SelectMany(byteArr => byteArr).ToArray());
                node.Fields.Add(CRC32.Hash("resourcePathIds"), resourcePathIds.SelectMany(byteArr => byteArr).ToArray());
            }
        }

        public static MoveBinDataChunkItem ParseXML(MIXElement root)
        {
            MoveBinDataChunkItem item = new MoveBinDataChunkItem();
            item.Type = root.Name.ToString();

            foreach (MIXAttribute attr in root.Attributes())
            {
                item.Fields.Add(attr.Name.ToString(), attr.Value);
            }

            foreach (MIXElement child in root.Elements())
            {
                item.Children.Add(ParseXML(child));
            }

            return item;
        }
    }

    public class OffsetsHashesArrayItem
    {
        public uint offset { get; set; }

        public ulong hash { get; set; }

        public CCombinedMoveFile.ParamNames param { get; set; }

        public OffsetsHashesArrayItem(uint offset, ulong hash, uint fixupsParam)
        {
            this.offset = offset;
            this.hash = hash;
            this.param = (CCombinedMoveFile.ParamNames)fixupsParam;
        }

        public OffsetsHashesArrayItem(uint offset, ulong hash, CCombinedMoveFile.ParamNames fixupsParam)
        {
            this.offset = offset;
            this.hash = hash;
            this.param = fixupsParam;
        }
    }

    public class PerMoveResourceInfoItem
    {
        public uint size { get; set; }

        public ulong rootNodeId { get; set; }

        public PerMoveResourceInfoItem(uint size, ulong rootNodeId)
        {
            this.size = size;
            this.rootNodeId = rootNodeId;
        }
    }

    public class MoveBinDataChunkItem
    {
        public string Type { set; get; }

        public List<MoveBinDataChunkItem> Children { set; get; } = new List<MoveBinDataChunkItem>();

        public Dictionary<string, string> Fields { set; get; } = new Dictionary<string, string>();

        /// <summary>
        /// Select ALL descendants with attribute uniqueID that equals the param.
        /// </summary>
        /// <param name="uniqueID"></param>
        /// <returns></returns>
        public IEnumerable<MoveBinDataChunkItem> GetDescendantChild(string uniqueID)
        {
            foreach (MoveBinDataChunkItem binaryObject in Children)
            {
                if (binaryObject.Fields.ContainsKey("uniqueID") && binaryObject.Fields["uniqueID"] == uniqueID)
                    yield return binaryObject;

                foreach (MoveBinDataChunkItem child in binaryObject.GetDescendantChild(uniqueID))
                {
                    yield return child;
                }
            }
        }
    }

    class MoveBinDataChunk
    {
        Stream dataStream;
        uint currentOffset;
        GameType currentGame;

        public MoveBinDataChunk(uint currentOffset, GameType currentGame)
        {
            this.currentOffset = currentOffset;
            this.currentGame = currentGame;
        }

        private string GetHashFromOffset(bool isShort = false)
        {
            long pos = dataStream.Position;

            if (isShort)
                dataStream.ReadValueU16(); // read
            else
                dataStream.ReadValueU32(); // read

            string a = CCombinedMoveFile.offsetsHashesDict[(uint)(currentOffset + pos)].ToString("X16");
            /*
            if (!OffsetsHashesArray.offsetsHashesDict2.ContainsKey((uint)(currentOffset + pos)))
                OffsetsHashesArray.offsetsHashesDict2.Add((uint)(currentOffset + pos), ulong.Parse(a, NumberStyles.HexNumber));
                */
            return a;

            throw new Exception("Data mismatch!");
        }

        private void GetOffsetFromHash(string value, CCombinedMoveFile.ParamNames type, bool isShort = false)
        {
            long pos = dataStream.Position;
            CCombinedMoveFile.offsetsHashesArray.Add(new OffsetsHashesArrayItem((uint)(currentOffset + pos), ulong.Parse(value, NumberStyles.HexNumber), type));

            if (type == CCombinedMoveFile.ParamNames.PMSVALUEPARAM)
                dataStream.WriteValueS16(-1);
            else
            {
                if (isShort)
                    dataStream.WriteValueS16((short)pos);
                else
                    dataStream.WriteValueU32((uint)pos);
            }
        }

        //******************************************************************************

        public MoveBinDataChunkItem Deserialize(byte[] data, ulong rootNodeId)
        {
            dataStream = new MemoryStream(data, 0, data.Length);

            ulong filename = dataStream.ReadValueU64(); // moveFileName

            MoveBinDataChunkItem item = new MoveBinDataChunkItem();
            item.Type = "CMove_BlendRoot_DTRoot";
            item.Fields.Add("hash", filename.ToString("X16"));
            item.Fields.Add("rootNodeId", rootNodeId.ToString("X16"));

            item.Children.Add(ChildDeserialize());

            return item;
        }

        private MoveBinDataChunkItem ChildDeserialize()
        {
            MoveBinDataChunkItem item = new MoveBinDataChunkItem();

            int endSpace = 0;
            byte childrenCount = 0, unknownA = 0, unknownB = 0, unknown = 0;

            sbyte classNameType = dataStream.ReadValueS8();

            if (classNameType == 10 || classNameType == 11)
                unknown = dataStream.ReadValueU8();
            else
            {
                childrenCount = dataStream.ReadValueU8();
                unknownA = dataStream.ReadValueU8();
                unknownB = dataStream.ReadValueU8();
            }

            byte childrenCountF = childrenCount;

            sbyte offset = 0;
            if (currentGame == GameType.FarCryNewDawn)
                offset = 4;

            // each class type has own binary structure
            if (classNameType == 7)
            {
                endSpace = 2;
                CMoveState(item, true);
            }
            else if (classNameType == 8)
            {
                endSpace = 2;
                CMoveBranch(item, true);
            }
            else if (classNameType == 9)
            {
                endSpace = 2;
                CMoveBracket(item, true);
            }
            else if (classNameType == 10)
                CMoveComparisonOpe(item, true);
            else if (classNameType == 11)
                CMoveIntervalOpe(item, true);
            else if (classNameType == 12)
            {
                childrenCountF = unknownA;
                unknownA = childrenCount;
                CMoveBlendRef(item, true);
            }
            else if (classNameType == 13)
            {
                childrenCountF = unknownA;
                unknownA = childrenCount;
                CMoveMultiBlendRef(item, true);
            }
            else if (classNameType == 14)
            {
                childrenCountF = unknownA;
                unknownA = childrenCount;
                CMoveSuspendLayer(item, true);
            }
            else if (classNameType == 15)
                CMoveStateRef(item, true);
            else if (classNameType == 16)
                CMoveSingleAnim(item, true);
            else if (classNameType == 17)
                CMoveSpeedScaledAnim(item, true);
            else if (classNameType == 18)
                CMoveRandomOffsetAnim(item, true);
            else if (classNameType == 19)
                CMoveTimeControlledAnim(item, true);
            else if (classNameType == 20)
                CMoveDoNothing(item, true);
            else if (classNameType == 21)
                CMoveMotionMatching(item, true);
            else if (classNameType == 22 + offset)
                CMoveFacialAnim(item, true);
            else if (classNameType == 24 + offset)
                CMoveProcedural(item, true);
            else if (classNameType == 26 + offset)
                CMoveRandomSelector(item, true);
            else if (classNameType == 27 + offset)
                CMovePMSSelector(item, true);
            else if (classNameType == 28 + offset)
                CMoveSequence(item, true);
            else if (classNameType == 29 + offset)
                CMoveRangeBlend(item, true);
            else if (classNameType == 30 + offset)
                CMoveAxialBlend(item, true);
            else if (classNameType == 32 + offset)
                CMoveMultiBlend(item, true);
            else if (classNameType == 35 + offset)
                CMoveSetGameParams(item, true);
            else if (classNameType == 36 + offset)
                CMoveAnimTechSetPMS(item, true);
            else if (classNameType == 37 + offset)
                CMoveAnimTechProgressToPMS(item, true);
            else if (classNameType == 38 + offset)
                CMoveAnimTechAnchor(item, true);
            else if (classNameType == 39 + offset)
                CMoveAnimTechIKPath(item, true);
            else if (classNameType == 41 + offset)
                CMoveTransition(item, true);
            else if (classNameType == 42 + offset)
            {
                endSpace = 1;
                childrenCountF = unknownA;
                unknownA = childrenCount;
                CMoveTransitionContainer(item, true);
            }
            else if (classNameType == 22 && currentGame == GameType.FarCryNewDawn)
                CMoveMotionMatchingList(item, true);
            else if (classNameType == 23 && currentGame == GameType.FarCryNewDawn)
                CMoveMotionMatchingAnim(item, true);
            else if (classNameType == 24 && currentGame == GameType.FarCryNewDawn)
                CMoveMotionMatchingPartialAnim(item, true);
            else if (classNameType == 25 && currentGame == GameType.FarCryNewDawn)
                CMoveMotionMatchingAnimGroup(item, true);
            else
            {
                throw new Exception("Missing class name type " + classNameType + " in template! Exiting.");
            }

            if (classNameType == 10 || classNameType == 11)
                item.Fields.Add("headerValue", unknown.ToString());
            else
            {
                item.Fields.Add("headerValueA", unknownA.ToString());
                item.Fields.Add("headerValueB", unknownB.ToString());
            }

            if (childrenCountF > 0)
            {
                List<ushort> childPos = new List<ushort>();
                for (int i = 0; i < childrenCountF; i++)
                    childPos.Add(dataStream.ReadValueU16()); //Position of child from begin * 4. Size with ending must be 8 bytes.

                int padding = (4 - ((childrenCountF - endSpace) % 4)) % 4;
                dataStream.ReadBytes(padding * sizeof(short));

                long currentPos, seekPos;
                for (int i = 0; i < childrenCountF; i++)
                {
                    currentPos = dataStream.Position;
                    seekPos = childPos[i] * 4;
                    dataStream.Seek(seekPos, SeekOrigin.Begin);

                    item.Children.Add(ChildDeserialize());

                    dataStream.Seek(currentPos, SeekOrigin.Begin);
                }
            }

            return item;
        }

        //******************************************************************************

        public byte[] Serialize(MoveBinDataChunkItem parent)
        {
            dataStream = new MemoryStream();

            dataStream.WriteValueU64(ulong.Parse(parent.Fields["hash"], NumberStyles.HexNumber));

            for (int i = 0; i < parent.Children.Count(); i++)
                ChildSerialize(parent.Children[i]);

            long size = dataStream.Position;

            dataStream.Seek(0, SeekOrigin.Begin);
            var memoryStream = new MemoryStream();
            dataStream.CopyTo(memoryStream);

            CCombinedMoveFile.perMoveResourceInfos.Add(ulong.Parse(parent.Fields["hash"], NumberStyles.HexNumber), new PerMoveResourceInfoItem((uint)size, ulong.Parse(parent.Fields["rootNodeId"], NumberStyles.HexNumber)));

            return memoryStream.ToArray();
        }

        private void ChildSerialize(MoveBinDataChunkItem parent)
        {
            int endSpace = 0;

            byte childCount = (byte)parent.Children.Count();

            byte unknown = 0;
            byte unknownHA = 0;
            byte unknownHB = 0;

            if (parent.Fields.ContainsKey("headerValue"))
                unknown = byte.Parse(parent.Fields["headerValue"]);

            if (parent.Fields.ContainsKey("headerValueA"))
                unknownHA = byte.Parse(parent.Fields["headerValueA"]);

            if (parent.Fields.ContainsKey("headerValueB"))
                unknownHB = byte.Parse(parent.Fields["headerValueB"]);

            sbyte offset = 0;
            if (currentGame == GameType.FarCryNewDawn)
                offset = 4;

            switch (parent.Type)
            {
                case "CMoveAxialBlend":
                    WriteChildHeader(30 + offset, childCount, unknownHA, unknownHB);
                    CMoveAxialBlend(parent, false);
                    break;
                case "CMoveSingleAnim":
                    WriteChildHeader(16, childCount, unknownHA, unknownHB);
                    CMoveSingleAnim(parent, false);
                    break;
                case "CMoveAnimTechAnchor":
                    WriteChildHeader(38 + offset, childCount, unknownHA, unknownHB);
                    CMoveAnimTechAnchor(parent, false);
                    break;
                case "CMoveSetGameParams":
                    WriteChildHeader(35 + offset, childCount, unknownHA, unknownHB);
                    CMoveSetGameParams(parent, false);
                    break;
                case "CMoveAnimTechSetPMS":
                    WriteChildHeader(36 + offset, childCount, unknownHA, unknownHB);
                    CMoveAnimTechSetPMS(parent, false);
                    break;
                case "CMoveAnimTechIKPath":
                    WriteChildHeader(39 + offset, childCount, unknownHA, unknownHB);
                    CMoveAnimTechIKPath(parent, false);
                    break;
                case "CMovePMSSelector":
                    WriteChildHeader(27 + offset, childCount, unknownHA, unknownHB);
                    CMovePMSSelector(parent, false);
                    break;
                case "CMoveTimeControlledAnim":
                    WriteChildHeader(19, childCount, unknownHA, unknownHB);
                    CMoveTimeControlledAnim(parent, false);
                    break;
                case "CMoveDoNothing":
                    WriteChildHeader(20, childCount, unknownHA, unknownHB);
                    CMoveDoNothing(parent, false);
                    break;
                case "CMoveRangeBlend":
                    WriteChildHeader(29 + offset, childCount, unknownHA, unknownHB);
                    CMoveRangeBlend(parent, false);
                    break;
                case "CMoveSpeedScaledAnim":
                    WriteChildHeader(17, childCount, unknownHA, unknownHB);
                    CMoveSpeedScaledAnim(parent, false);
                    break;
                case "CMoveState":
                    endSpace = 2;
                    WriteChildHeader(7, childCount, unknownHA, unknownHB);
                    CMoveState(parent, false);
                    break;
                case "CMoveBlendRef":
                    WriteChildHeader(12, unknownHA, childCount, unknownHB);
                    CMoveBlendRef(parent, false);
                    break;
                case "CMoveBranch":
                    endSpace = 2;
                    WriteChildHeader(8, childCount, unknownHA, unknownHB);
                    CMoveBranch(parent, false);
                    break;
                case "CMoveMultiBlendRef":
                    WriteChildHeader(13, unknownHA, childCount, unknownHB);
                    CMoveMultiBlendRef(parent, false);
                    break;
                case "CMoveBracket":
                    endSpace = 2;
                    WriteChildHeader(9, childCount, unknownHA, unknownHB);
                    CMoveBracket(parent, false);
                    break;
                case "CMoveComparisonOpe":
                    WriteChildHeader(10, unknown);
                    CMoveComparisonOpe(parent, false);
                    break;
                case "CMoveIntervalOpe":
                    WriteChildHeader(11, unknown);
                    CMoveIntervalOpe(parent, false);
                    break;
                case "CMoveMultiBlend":
                    WriteChildHeader(32 + offset, childCount, unknownHA, unknownHB);
                    CMoveMultiBlend(parent, false);
                    break;
                case "CMoveRandomSelector":
                    WriteChildHeader(26 + offset, childCount, unknownHA, unknownHB);
                    CMoveRandomSelector(parent, false);
                    break;
                case "CMoveTransition":
                    WriteChildHeader(41 + offset, childCount, unknownHA, unknownHB);
                    CMoveTransition(parent, false);
                    break;
                case "CMoveTransitionContainer":
                    endSpace = 1;
                    WriteChildHeader(42 + offset, unknownHA, childCount, unknownHB);
                    CMoveTransitionContainer(parent, false);
                    break;
                case "CMoveStateRef":
                    WriteChildHeader(15, childCount, unknownHA, unknownHB);
                    CMoveStateRef(parent, false);
                    break;
                case "CMoveSuspendLayer":
                    WriteChildHeader(14, unknownHA, childCount, unknownHB);
                    CMoveSuspendLayer(parent, false);
                    break;
                case "CMoveRandomOffsetAnim":
                    WriteChildHeader(18, childCount, unknownHA, unknownHB);
                    CMoveRandomOffsetAnim(parent, false);
                    break;
                case "CMoveProcedural":
                    WriteChildHeader(24 + offset, childCount, unknownHA, unknownHB);
                    CMoveProcedural(parent, false);
                    break;
                case "CMoveMotionMatching":
                    WriteChildHeader(21, childCount, unknownHA, unknownHB);
                    CMoveMotionMatching(parent, false);
                    break;
                case "CMoveFacialAnim":
                    WriteChildHeader(22 + offset, childCount, unknownHA, unknownHB);
                    CMoveFacialAnim(parent, false);
                    break;
                case "CMoveSequence":
                    WriteChildHeader(28 + offset, childCount, unknownHA, unknownHB);
                    CMoveSequence(parent, false);
                    break;
                case "CMoveAnimTechProgressToPMS":
                    WriteChildHeader(37 + offset, childCount, unknownHA, unknownHB);
                    CMoveAnimTechProgressToPMS(parent, false);
                    break;
                case "CMoveMotionMatchingList":
                    WriteChildHeader(22, childCount, unknownHA, unknownHB);
                    CMoveMotionMatchingList(parent, false);
                    break;
                case "CMoveMotionMatchingPartialAnim":
                    WriteChildHeader(24, childCount, unknownHA, unknownHB);
                    CMoveMotionMatchingPartialAnim(parent, false);
                    break;
                case "CMoveMotionMatchingAnim":
                    WriteChildHeader(23, childCount, unknownHA, unknownHB);
                    CMoveMotionMatchingAnim(parent, false);
                    break;
                case "CMoveMotionMatchingAnimGroup":
                    WriteChildHeader(25, childCount, unknownHA, unknownHB);
                    CMoveMotionMatchingAnimGroup(parent, false);
                    break;
                default:
                    Console.WriteLine("Missing class name type " + parent.Type + " in template! Exiting.");
                    return;
            }

            long posBeforeChildsPos = dataStream.Position;

            int padding = (4 - ((childCount - endSpace) % 4)) % 4;

            for (int i = 0; i < childCount + padding; i++)
                dataStream.WriteValueU16(0, Endian.Little);

            List<long> childsPos = new List<long>();
            if (childCount > 0)
            {
                for (int j = 0; j < childCount; j++)
                {
                    childsPos.Add(dataStream.Position);
                    ChildSerialize(parent.Children[j]);
                }
            }

            long currentPos = dataStream.Position;
            dataStream.Seek(posBeforeChildsPos, SeekOrigin.Begin);

            for (int i = 0; i < childCount; i++)
                dataStream.WriteValueU16((ushort)(childsPos[i] / 4), Endian.Little);

            dataStream.Seek(currentPos, SeekOrigin.Begin);
        }

        private void WriteChildHeader(int classType, byte childCount, byte unknownHA, byte unknownHB)
        {
            dataStream.WriteValueS8((sbyte)classType);
            dataStream.WriteValueU8(childCount);
            dataStream.WriteValueU8(unknownHA);
            dataStream.WriteValueU8(unknownHB);
        }

        private void WriteChildHeader(int classType, byte unknown)
        {
            dataStream.WriteValueS8((sbyte)classType);
            dataStream.WriteValueU8(unknown);
        }

        //******************************************************************************

        private void CMoveAxialBlend(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveAxialBlend";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("pmsvalueParamOffset", GetHashFromOffset(true));
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
            }
        }

        private void CMoveSingleAnim(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveSingleAnim";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("clipParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
                item.Fields.Add("animParamOffset", GetHashFromOffset());
                item.Fields.Add("space6", dataStream.ReadValueS32().ToString());
                item.Fields.Add("ragdollParamOffset", GetHashFromOffset());
                item.Fields.Add("space7", dataStream.ReadValueS32().ToString());
                item.Fields.Add("lookatParamOffset", GetHashFromOffset());
                item.Fields.Add("space8", dataStream.ReadValueS32().ToString());
                item.Fields.Add("secondarymotionParamOffset", GetHashFromOffset());
                item.Fields.Add("space9", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendadjustParamOffset", GetHashFromOffset());
                item.Fields.Add("space10", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownC", dataStream.ReadValueU16().ToString());
                item.Fields.Add("pmsvalueParamOffset1", GetHashFromOffset(true));
                item.Fields.Add("unknownE", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("unknownF", dataStream.ReadValueU16().ToString());
                item.Fields.Add("pmsvalueParamOffset2", GetHashFromOffset(true));
                item.Fields.Add("space11", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownH", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space12", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space13", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space14", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["clipParamOffset"], CCombinedMoveFile.ParamNames.CLIPPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
                GetOffsetFromHash(item.Fields["animParamOffset"], CCombinedMoveFile.ParamNames.ANIMPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space6"]));
                GetOffsetFromHash(item.Fields["ragdollParamOffset"], CCombinedMoveFile.ParamNames.RAGDOLLPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space7"]));
                GetOffsetFromHash(item.Fields["lookatParamOffset"], CCombinedMoveFile.ParamNames.LOOAKATPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space8"]));
                GetOffsetFromHash(item.Fields["secondarymotionParamOffset"], CCombinedMoveFile.ParamNames.SECONDARYMOTIONPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space9"]));
                GetOffsetFromHash(item.Fields["blendadjustParamOffset"], CCombinedMoveFile.ParamNames.BLENDADJUSTPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space10"]));
                dataStream.WriteValueU16(ushort.Parse(item.Fields["unknownC"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset1"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownE"], CultureInfo.InvariantCulture));
                dataStream.WriteValueU16(ushort.Parse(item.Fields["unknownF"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset2"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueS32(int.Parse(item.Fields["space11"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["unknownH"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space12"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space13"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space14"]));
            }
        }

        private void CMoveAnimTechAnchor(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveAnimTechAnchor";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset1", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset2", GetHashFromOffset());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("curveParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("PartID", dataStream.ReadValueU32().ToString());
                item.Fields.Add("ParentID", dataStream.ReadValueU32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownA"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["blendParamOffset1"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                GetOffsetFromHash(item.Fields["blendParamOffset2"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["curveParamOffset"], CCombinedMoveFile.ParamNames.CURVEPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                dataStream.WriteValueU32(uint.Parse(item.Fields["PartID"]));
                dataStream.WriteValueU32(uint.Parse(item.Fields["ParentID"]));
            }
        }

        private void CMoveSetGameParams(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveSetGameParams";
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("hash_83E5E874", dataStream.ReadValueS16().ToString());
                item.Fields.Add("MotionOrientationCorrection", dataStream.ReadValueU8().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueU8().ToString());
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS16(short.Parse(item.Fields["hash_83E5E874"]));
                dataStream.WriteValueU8(byte.Parse(item.Fields["MotionOrientationCorrection"]));
                dataStream.WriteValueU8(byte.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
            }
        }

        private void CMoveAnimTechSetPMS(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveAnimTechSetPMS";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset1", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset2", GetHashFromOffset());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("curveParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("pmsvalueParamOffset", GetHashFromOffset(true));
                item.Fields.Add("unknownC", dataStream.ReadValueU16().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownA"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["blendParamOffset1"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                GetOffsetFromHash(item.Fields["blendParamOffset2"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["curveParamOffset"], CCombinedMoveFile.ParamNames.CURVEPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueU16(ushort.Parse(item.Fields["unknownC"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
            }
        }

        private void CMoveAnimTechIKPath(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveAnimTechIKPath";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset1", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset2", GetHashFromOffset());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("curveParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("PartID", dataStream.ReadValueU32().ToString());
                item.Fields.Add("ParentID", dataStream.ReadValueU32().ToString());
                item.Fields.Add("hash_4FB3ADB0", dataStream.ReadValueU32().ToString());
                item.Fields.Add("hash_037DBE0E", dataStream.ReadValueU32().ToString());
                item.Fields.Add("pmsvalueParamOffset", GetHashFromOffset(true));
                item.Fields.Add("unknownE", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownA"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["blendParamOffset1"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                GetOffsetFromHash(item.Fields["blendParamOffset2"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["curveParamOffset"], CCombinedMoveFile.ParamNames.CURVEPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                dataStream.WriteValueU32(uint.Parse(item.Fields["PartID"]));
                dataStream.WriteValueU32(uint.Parse(item.Fields["ParentID"]));
                dataStream.WriteValueU32(uint.Parse(item.Fields["hash_4FB3ADB0"]));
                dataStream.WriteValueU32(uint.Parse(item.Fields["hash_037DBE0E"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownE"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
            }
        }

        private void CMovePMSSelector(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMovePMSSelector";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue_E664E4D2", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("pmsvalueParamOffset", GetHashFromOffset(true));
                item.Fields.Add("unknownC", dataStream.ReadValueS16().ToString());
                item.Fields.Add("CriteriaValue_86E56C10", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("ranges", dataStream.ReadBytes(168).ByteArrayToHexViaLookup32());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue_E664E4D2"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownC"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue_86E56C10"], CultureInfo.InvariantCulture));
                dataStream.WriteBytes(item.Fields["ranges"].StringToByteArray());
            }
        }

        private void CMoveTimeControlledAnim(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveTimeControlledAnim";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("clipParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
                item.Fields.Add("animParamOffset", GetHashFromOffset());
                item.Fields.Add("space6", dataStream.ReadValueS32().ToString());
                item.Fields.Add("ragdollParamOffset", GetHashFromOffset());
                item.Fields.Add("space7", dataStream.ReadValueS32().ToString());
                item.Fields.Add("lookatParamOffset", GetHashFromOffset());
                item.Fields.Add("space8", dataStream.ReadValueS32().ToString());
                item.Fields.Add("secondarymotionParamOffset", GetHashFromOffset());
                item.Fields.Add("space9", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendadjustParamOffset", GetHashFromOffset());
                item.Fields.Add("space10", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownC", dataStream.ReadValueU16().ToString());
                item.Fields.Add("pmsvalueParamOffset1", GetHashFromOffset(true));
                item.Fields.Add("unknownE", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("unknownF", dataStream.ReadValueU16().ToString());
                item.Fields.Add("pmsvalueParamOffset2", GetHashFromOffset(true));
                item.Fields.Add("space11", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownH", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space12", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space13", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space14", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space15", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownI", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("pmsvalueParamOffset3", GetHashFromOffset(true));
                item.Fields.Add("unknownK", dataStream.ReadValueU16().ToString());
                item.Fields.Add("space16", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["clipParamOffset"], CCombinedMoveFile.ParamNames.CLIPPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
                GetOffsetFromHash(item.Fields["animParamOffset"], CCombinedMoveFile.ParamNames.ANIMPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space6"]));
                GetOffsetFromHash(item.Fields["ragdollParamOffset"], CCombinedMoveFile.ParamNames.RAGDOLLPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space7"]));
                GetOffsetFromHash(item.Fields["lookatParamOffset"], CCombinedMoveFile.ParamNames.LOOAKATPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space8"]));
                GetOffsetFromHash(item.Fields["secondarymotionParamOffset"], CCombinedMoveFile.ParamNames.SECONDARYMOTIONPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space9"]));
                GetOffsetFromHash(item.Fields["blendadjustParamOffset"], CCombinedMoveFile.ParamNames.BLENDADJUSTPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space10"]));
                dataStream.WriteValueU16(ushort.Parse(item.Fields["unknownC"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset1"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownE"], CultureInfo.InvariantCulture));
                dataStream.WriteValueU16(ushort.Parse(item.Fields["unknownF"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset2"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueS32(int.Parse(item.Fields["space11"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["unknownH"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space12"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space13"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space14"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space15"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownI"], CultureInfo.InvariantCulture));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset3"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueU16(ushort.Parse(item.Fields["unknownK"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space16"]));
            }
        }

        private void CMoveDoNothing(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveDoNothing";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("clipParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["clipParamOffset"], CCombinedMoveFile.ParamNames.CLIPPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
            }
        }

        private void CMoveRangeBlend(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveRangeBlend";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("pmsvalueParamOffset", GetHashFromOffset(true));
                item.Fields.Add("unknownC", dataStream.ReadValueS16().ToString());
                item.Fields.Add("ranges", dataStream.ReadBytes(168).ByteArrayToHexViaLookup32());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownC"]));
                dataStream.WriteBytes(item.Fields["ranges"].StringToByteArray());
            }
        }

        private void CMoveSpeedScaledAnim(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveSpeedScaledAnim";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("clipParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
                item.Fields.Add("animParamOffset", GetHashFromOffset());
                item.Fields.Add("space6", dataStream.ReadValueS32().ToString());
                item.Fields.Add("ragdollParamOffset", GetHashFromOffset());
                item.Fields.Add("space7", dataStream.ReadValueS32().ToString());
                item.Fields.Add("lookatParamOffset", GetHashFromOffset());
                item.Fields.Add("space8", dataStream.ReadValueS32().ToString());
                item.Fields.Add("secondarymotionParamOffset", GetHashFromOffset());
                item.Fields.Add("space9", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendadjustParamOffset", GetHashFromOffset());
                item.Fields.Add("space10", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownC", dataStream.ReadValueU16().ToString());
                item.Fields.Add("pmsvalueParamOffset1", GetHashFromOffset(true));
                item.Fields.Add("unknownE", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("unknownF", dataStream.ReadValueU16().ToString());
                item.Fields.Add("pmsvalueParamOffset2", GetHashFromOffset(true));
                item.Fields.Add("space11", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownH", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space12", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space13", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space14", dataStream.ReadValueS32().ToString());
                item.Fields.Add("SpeedScale_hash_A2E017C2", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("SpeedScale_hash_9EED289B", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("SpeedScale_ScaleReferenceValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space15", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["clipParamOffset"], CCombinedMoveFile.ParamNames.CLIPPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
                GetOffsetFromHash(item.Fields["animParamOffset"], CCombinedMoveFile.ParamNames.ANIMPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space6"]));
                GetOffsetFromHash(item.Fields["ragdollParamOffset"], CCombinedMoveFile.ParamNames.RAGDOLLPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space7"]));
                GetOffsetFromHash(item.Fields["lookatParamOffset"], CCombinedMoveFile.ParamNames.LOOAKATPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space8"]));
                GetOffsetFromHash(item.Fields["secondarymotionParamOffset"], CCombinedMoveFile.ParamNames.SECONDARYMOTIONPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space9"]));
                GetOffsetFromHash(item.Fields["blendadjustParamOffset"], CCombinedMoveFile.ParamNames.BLENDADJUSTPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space10"]));
                dataStream.WriteValueU16(ushort.Parse(item.Fields["unknownC"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset1"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownE"], CultureInfo.InvariantCulture));
                dataStream.WriteValueU16(ushort.Parse(item.Fields["unknownF"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset2"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueS32(int.Parse(item.Fields["space11"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["unknownH"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space12"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space13"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space14"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["SpeedScale_hash_A2E017C2"], CultureInfo.InvariantCulture));
                dataStream.WriteValueF32(float.Parse(item.Fields["SpeedScale_hash_9EED289B"], CultureInfo.InvariantCulture));
                dataStream.WriteValueF32(float.Parse(item.Fields["SpeedScale_ScaleReferenceValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space15"]));
            }
        }

        private void CMoveState(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveState";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("ranges", dataStream.ReadBytes(60).ByteArrayToHexViaLookup32());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteBytes(item.Fields["ranges"].StringToByteArray());
            }
        }

        private void CMoveBlendRef(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveBlendRef";
                item.Fields.Add("unknownA", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("moveblendParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownA"], CultureInfo.InvariantCulture));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["moveblendParamOffset"], CCombinedMoveFile.ParamNames.MOVEBLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
            }
        }

        private void CMoveBranch(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                // is empty

                item.Type = "CMoveBranch";
            }
        }

        private void CMoveMultiBlendRef(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveMultiBlendRef";
                item.Fields.Add("unknownA", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownA"], CultureInfo.InvariantCulture));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                dataStream.WriteValueU32(uint.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
            }
        }

        private void CMoveBracket(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                // is empty

                item.Type = "CMoveBracket";
            }
        }

        private void CMoveComparisonOpe(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveComparisonOpe";
                item.Fields.Add("pmsvalueParamOffset", GetHashFromOffset(true));
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
            }
        }

        private void CMoveIntervalOpe(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveIntervalOpe";
                item.Fields.Add("pmsvalueParamOffset", GetHashFromOffset(true));
                item.Fields.Add("LowerBound_CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("UpperBound_CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space", dataStream.ReadValueS32().ToString());
            }
            else
            {
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueF32(float.Parse(item.Fields["LowerBound_CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueF32(float.Parse(item.Fields["UpperBound_CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space"]));
            }
        }

        private void CMoveMultiBlend(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveMultiBlend";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
            }
        }

        private void CMoveRandomSelector(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveRandomSelector";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("pmsvalueParamOffset", GetHashFromOffset(true));
                item.Fields.Add("unknownC", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownC"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
            }
        }

        private void CMoveTransition(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveTransition";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
            }
        }

        private void CMoveTransitionContainer(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveTransitionContainer";
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
            }
            else
            {
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
            }
        }

        private void CMoveStateRef(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveStateRef";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("movestateParamOffset", GetHashFromOffset());
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                GetOffsetFromHash(item.Fields["movestateParamOffset"], CCombinedMoveFile.ParamNames.MOVESTATEPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
            }
        }

        private void CMoveSuspendLayer(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveSuspendLayer";
                item.Fields.Add("unknownA", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownA"], CultureInfo.InvariantCulture));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM); // bad ParamNames took me two days finding out where is a problem...
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
            }
        }

        private void CMoveRandomOffsetAnim(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveRandomOffsetAnim";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("clipParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
                item.Fields.Add("animParamOffset", GetHashFromOffset());
                item.Fields.Add("space6", dataStream.ReadValueS32().ToString());
                item.Fields.Add("ragdollParamOffset", GetHashFromOffset());
                item.Fields.Add("space7", dataStream.ReadValueS32().ToString());
                item.Fields.Add("lookatParamOffset", GetHashFromOffset());
                item.Fields.Add("space8", dataStream.ReadValueS32().ToString());
                item.Fields.Add("secondarymotionParamOffset", GetHashFromOffset());
                item.Fields.Add("space9", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendadjustParamOffset", GetHashFromOffset());
                item.Fields.Add("space10", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownC", dataStream.ReadValueU16().ToString());
                item.Fields.Add("pmsvalueParamOffset1", GetHashFromOffset(true));
                item.Fields.Add("unknownE", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("unknownF", dataStream.ReadValueU16().ToString());
                item.Fields.Add("pmsvalueParamOffset2", GetHashFromOffset(true));
                item.Fields.Add("space11", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownH", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space12", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space13", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space14", dataStream.ReadValueS32().ToString());
                item.Fields.Add("RandomOffset_hash_79D9398B", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("RandomOffset_hash_DEEDB9F2", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("RandomOffset_hash_F2A55EDC", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space15", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["clipParamOffset"], CCombinedMoveFile.ParamNames.CLIPPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
                GetOffsetFromHash(item.Fields["animParamOffset"], CCombinedMoveFile.ParamNames.ANIMPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space6"]));
                GetOffsetFromHash(item.Fields["ragdollParamOffset"], CCombinedMoveFile.ParamNames.RAGDOLLPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space7"]));
                GetOffsetFromHash(item.Fields["lookatParamOffset"], CCombinedMoveFile.ParamNames.LOOAKATPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space8"]));
                GetOffsetFromHash(item.Fields["secondarymotionParamOffset"], CCombinedMoveFile.ParamNames.SECONDARYMOTIONPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space9"]));
                GetOffsetFromHash(item.Fields["blendadjustParamOffset"], CCombinedMoveFile.ParamNames.BLENDADJUSTPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space10"]));
                dataStream.WriteValueU16(ushort.Parse(item.Fields["unknownC"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset1"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownE"], CultureInfo.InvariantCulture));
                dataStream.WriteValueU16(ushort.Parse(item.Fields["unknownF"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset2"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueS32(int.Parse(item.Fields["space11"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["unknownH"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space12"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space13"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space14"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["RandomOffset_hash_79D9398B"], CultureInfo.InvariantCulture));
                dataStream.WriteValueF32(float.Parse(item.Fields["RandomOffset_hash_DEEDB9F2"], CultureInfo.InvariantCulture));
                dataStream.WriteValueF32(float.Parse(item.Fields["RandomOffset_hash_F2A55EDC"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space15"]));
            }
        }

        private void CMoveProcedural(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveProcedural";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("clipParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
                item.Fields.Add("Context", dataStream.ReadValueS32().ToString());
                item.Fields.Add("Callback", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["clipParamOffset"], CCombinedMoveFile.ParamNames.CLIPPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["Context"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["Callback"]));
            }
        }

        private void CMoveMotionMatching(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveMotionMatching";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("clipParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
                item.Fields.Add("motionmatchingParamOffset", GetHashFromOffset());
                item.Fields.Add("space6", dataStream.ReadValueS32().ToString());
                if (currentGame == GameType.FarCryNewDawn)
                {
                    item.Fields.Add("moveblendParamOffset", GetHashFromOffset());
                    item.Fields.Add("space7", dataStream.ReadValueS32().ToString());
                }
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["clipParamOffset"], CCombinedMoveFile.ParamNames.CLIPPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
                GetOffsetFromHash(item.Fields["motionmatchingParamOffset"], CCombinedMoveFile.ParamNames.MOTIONMATCHINGPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space6"]));
                if (currentGame == GameType.FarCryNewDawn)
                {
                    GetOffsetFromHash(item.Fields["moveblendParamOffset"], CCombinedMoveFile.ParamNames.MOVEBLENDPARAM);
                    dataStream.WriteValueS32(int.Parse(item.Fields["space7"]));
                }
            }
        }

        private void CMoveFacialAnim(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveFacialAnim";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("clipParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
                item.Fields.Add("poseanimParamOffset", GetHashFromOffset());
                item.Fields.Add("space6", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["blendParamOffset"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["clipParamOffset"], CCombinedMoveFile.ParamNames.CLIPPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
                GetOffsetFromHash(item.Fields["poseanimParamOffset"], CCombinedMoveFile.ParamNames.POSEANIMPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space6"]));
            }
        }

        private void CMoveSequence(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveSequence";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
            }
        }

        private void CMoveAnimTechProgressToPMS(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveAnimTechProgressToPMS";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset1", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("blendParamOffset2", GetHashFromOffset());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("curveParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("pmsvalueParamOffset", GetHashFromOffset(true));
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["unknownA"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["blendParamOffset1"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                GetOffsetFromHash(item.Fields["blendParamOffset2"], CCombinedMoveFile.ParamNames.BLENDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["curveParamOffset"], CCombinedMoveFile.ParamNames.CURVEPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["pmsvalueParamOffset"], CCombinedMoveFile.ParamNames.PMSVALUEPARAM, true);
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
            }
        }

        private void CMoveMotionMatchingList(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveMotionMatchingList";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("hash_26A3631F", dataStream.ReadValueS32().ToString());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("motionmatchingParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["hash_26A3631F"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["motionmatchingParamOffset"], CCombinedMoveFile.ParamNames.MOTIONMATCHINGPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
            }
        }

        private void CMoveMotionMatchingPartialAnim(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveMotionMatchingPartialAnim";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("animParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("clipParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
                item.Fields.Add("motionmatchinganimspeedParamOffset", GetHashFromOffset());
                item.Fields.Add("space6", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["animParamOffset"], CCombinedMoveFile.ParamNames.ANIMPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["clipParamOffset"], CCombinedMoveFile.ParamNames.CLIPPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
                GetOffsetFromHash(item.Fields["motionmatchinganimspeedParamOffset"], CCombinedMoveFile.ParamNames.MOTIONMATCHINGANIMSPEEDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space6"]));
            }
        }

        private void CMoveMotionMatchingAnim(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveMotionMatchingAnim";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
                item.Fields.Add("animParamOffset", GetHashFromOffset());
                item.Fields.Add("space4", dataStream.ReadValueS32().ToString());
                item.Fields.Add("motionmatchinganimspeedParamOffset", GetHashFromOffset());
                item.Fields.Add("space5", dataStream.ReadValueS32().ToString());
                item.Fields.Add("motionmatchinganimmotionParamOffset", GetHashFromOffset());
                item.Fields.Add("space6", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
                GetOffsetFromHash(item.Fields["animParamOffset"], CCombinedMoveFile.ParamNames.ANIMPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space4"]));
                GetOffsetFromHash(item.Fields["motionmatchinganimspeedParamOffset"], CCombinedMoveFile.ParamNames.MOTIONMATCHINGANIMSPEEDPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space5"]));
                GetOffsetFromHash(item.Fields["motionmatchinganimmotionParamOffset"], CCombinedMoveFile.ParamNames.MOTIONMATCHINGANIMMOTIONPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space6"]));
            }
        }

        private void CMoveMotionMatchingAnimGroup(MoveBinDataChunkItem item, bool state)
        {
            if (state)
            {
                item.Type = "CMoveMotionMatchingAnimGroup";
                item.Fields.Add("space0", dataStream.ReadValueS32().ToString());
                item.Fields.Add("uniqueID", dataStream.ReadValueU64().ToString());
                item.Fields.Add("CriteriaValue", dataStream.ReadValueF32().ToString(CultureInfo.InvariantCulture));
                item.Fields.Add("space1", dataStream.ReadValueS32().ToString());
                item.Fields.Add("layerParamOffset", GetHashFromOffset());
                item.Fields.Add("space2", dataStream.ReadValueS32().ToString());
                item.Fields.Add("unknownA", dataStream.ReadValueS16().ToString());
                item.Fields.Add("unknownB", dataStream.ReadValueS16().ToString());
                item.Fields.Add("space3", dataStream.ReadValueS32().ToString());
            }
            else
            {
                dataStream.WriteValueS32(int.Parse(item.Fields["space0"]));
                dataStream.WriteValueU64(ulong.Parse(item.Fields["uniqueID"]));
                dataStream.WriteValueF32(float.Parse(item.Fields["CriteriaValue"], CultureInfo.InvariantCulture));
                dataStream.WriteValueS32(int.Parse(item.Fields["space1"]));
                GetOffsetFromHash(item.Fields["layerParamOffset"], CCombinedMoveFile.ParamNames.LAYERPARAM);
                dataStream.WriteValueS32(int.Parse(item.Fields["space2"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownA"]));
                dataStream.WriteValueS16(short.Parse(item.Fields["unknownB"]));
                dataStream.WriteValueS32(int.Parse(item.Fields["space3"]));
            }
        }
    }
}