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
using System.Globalization;
using System.IO;
using System.Linq;
using Gibbed.Dunia2.FileFormats;
using Gibbed.IO;
using K4os.Compression.LZ4;

namespace ModInstallerDataCore
{
    public class BinaryObject
    {
        public long Position { get; set; }

        public uint NameHash { get; set; }

        public Dictionary<uint, byte[]> Fields { get; } = new Dictionary<uint, byte[]>();

        public List<BinaryObject> Children { get; } = new List<BinaryObject>();

        public BinaryObject Parent { set; get; }

        public void Serialize(Stream output, ref uint totalObjectCount, ref uint totalValueCount)
        {
            bool hasCompressedData = false;
            bool hasBuffer = false;

            if (this.Fields.ContainsKey(0xF39352CD))
                hasCompressedData = true;

            if (this.Fields.ContainsKey(0x315AF0F2))
                hasBuffer = true;

            totalObjectCount += (uint)(this.Children.Count - ((hasCompressedData || hasBuffer) ? 1 : 0));
            totalValueCount += (uint)this.Fields.Count;

            output.WriteCount(this.Children.Count - ((hasCompressedData || hasBuffer) ? 1 : 0), false, Endian.Little);

            output.WriteValueU32(this.NameHash);

            output.WriteCount(this.Fields.Count, false, Endian.Little);

            if (hasBuffer)
            {
                var buffer = new BinaryObjectFile();
                buffer.Root = this.Children[0];

                MemoryStream bufferStream = new();
                buffer.Serialize(bufferStream);
                bufferStream.Seek(0, SeekOrigin.Begin);

                byte[] sourceBytes = bufferStream.ToArray();

                output.WriteValueU32(0x315AF0F2);
                output.WriteCount(sourceBytes.Length, false, Endian.Little);
                output.WriteBytes(sourceBytes);
            }

            foreach (var kv in this.Fields)
            {
                if (kv.Key != 0xF39352CD && kv.Key != 0xB83F9910 && kv.Key != 0xA9A085C4 && kv.Key != 0x315AF0F2)
                {
                    output.WriteValueU32(kv.Key);
                    output.WriteCount(kv.Value.Length, false, Endian.Little);
                    output.WriteBytes(kv.Value);
                }

                if (kv.Key == 0xF39352CD && hasCompressedData)
                {
                    var CNHCompressedData = new BinaryObjectFile();
                    CNHCompressedData.Root = this.Children[0];

                    MemoryStream CNHCompressedDataStream = new();
                    CNHCompressedData.Serialize(CNHCompressedDataStream);
                    CNHCompressedDataStream.Seek(0, SeekOrigin.Begin);

                    byte[] sourceBytes = CNHCompressedDataStream.ToArray();

                    byte[] bytes = new byte[LZ4Codec.MaximumOutputSize(sourceBytes.Length)];
                    int compressedSize = LZ4Codec.Encode(sourceBytes, bytes, LZ4Level.L00_FAST);
                    byte[] compressedBytes = new byte[compressedSize];
                    Array.Copy(bytes, compressedBytes, compressedSize);

                    // CNH_CompressedData
                    output.WriteValueU32(0xF39352CD);
                    output.WriteCount(compressedBytes.Length + sizeof(uint), false, Endian.Little);
                    output.WriteValueU32((uint)compressedSize);
                    output.WriteBytes(compressedBytes);

                    // CNH_UncompressedSize
                    output.WriteValueU32(0xB83F9910);
                    output.WriteCount(sizeof(uint), false, Endian.Little);
                    output.WriteBytes(BitConverter.GetBytes(sourceBytes.Length));

                    // CNH_CompressedSize
                    output.WriteValueU32(0xA9A085C4);
                    output.WriteCount(sizeof(uint), false, Endian.Little);
                    output.WriteBytes(BitConverter.GetBytes(compressedSize));
                }
            }

            for (int i = 0; i < this.Children.Count; i++)
            {
                if ((hasCompressedData || hasBuffer) && i == 0)
                {
                }
                else
                    this.Children[i].Serialize(output, ref totalObjectCount, ref totalValueCount);
            }
        }

        public static BinaryObject MakeNewInstance(BinaryObject parent, BinaryObject pointer, int pos = 0)
        {
            BinaryObject pointerChild = new BinaryObject();
            pointerChild.NameHash = pointer.NameHash;
            pointerChild.Position = pos;
            pointerChild.Parent = parent;

            foreach (BinaryObject child in pointer.Children)
                pointerChild.Children.Add(MakeNewInstance(pointerChild, child, pos));

            pointerChild.Fields.AddRange(pointer.Fields);

            return pointerChild;
        }

        public static BinaryObject Deserialize(BinaryObject parent, Stream input, List<BinaryObject> pointers)
        {
            long position = input.Position;

            bool isOffset;
            var childCount = input.ReadCount(out isOffset, Endian.Little);

            if (isOffset == true)
            {
                return MakeNewInstance(parent, pointers[(int)childCount]);
                //return pointers[(int)childCount];
            }

            var child = new BinaryObject();
            child.Parent = parent;
            child.Position = position;
            pointers.Add(child);

            child.Deserialize(input, childCount, pointers);
            return child;
        }

        private void Deserialize(Stream input, uint childCount, List<BinaryObject> pointers)
        {
            bool isOffset;

            this.NameHash = input.ReadValueU32();

            var valueCount = input.ReadCount(out isOffset, Endian.Little);
            if (isOffset == true)
            {
                throw new NotImplementedException();
            }

            this.Fields.Clear();
            this.Children.Clear();
            for (var i = 0; i < valueCount; i++)
            {
                var nameHash = input.ReadValueU32();
                byte[] value;

                var position = input.Position;
                var size = input.ReadCount(out isOffset, Endian.Little);
                if (isOffset == true)
                {
                    input.Seek(position - size, SeekOrigin.Begin);

                    size = input.ReadCount(out isOffset, Endian.Little);
                    if (isOffset == true)
                    {
                        throw new FormatException();
                    }

                    value = input.ReadBytes((int)size);

                    input.Seek(position, SeekOrigin.Begin);
                    input.ReadCount(out isOffset, Endian.Little);
                }
                else
                {
                    value = input.ReadBytes((int)size);
                }

                this.Fields.Add(nameHash, value);
            }

            if (this.Fields.ContainsKey(0xF39352CD))
            {
                uint uncompressedSize = BitConverter.ToUInt32(this.Fields[0xB83F9910]);

                byte[] data = this.Fields[0xF39352CD];
                data = data.Skip(4).ToArray();

                var uncompressedBytes = new byte[uncompressedSize];
                LZ4Codec.Decode(data, uncompressedBytes);

                var CNHCompressedData = new BinaryObjectFile();
                var CNHCompressedDataStream = new MemoryStream(uncompressedBytes);
                CNHCompressedData.Deserialize(CNHCompressedDataStream);
                CNHCompressedDataStream.Close();

                //this.Fields.Add(nameHash, new byte[0]);
                this.Children.Add(CNHCompressedData.Root);
            }

            if (this.Fields.ContainsKey(0x315AF0F2))
            {
                byte[] data = this.Fields[0x315AF0F2];

                var buffer = new BinaryObjectFile();
                var bufferStream = new MemoryStream(data);
                buffer.Deserialize(bufferStream);
                bufferStream.Close();

                //this.Fields.Add(nameHash, new byte[0]);
                this.Children.Add(buffer.Root);
            }

            for (var i = 0; i < childCount; i++)
            {
                this.Children.Add(Deserialize(this, input, pointers));
            }
        }

        public IEnumerable<BinaryObject> GetDescendantChild(uint hashValue)
        {
            foreach (BinaryObject binaryObject in Children)
            {
                if (binaryObject.NameHash == hashValue && binaryObject.Position >= 0)
                    yield return binaryObject;

                foreach (BinaryObject child in binaryObject.GetDescendantChild(hashValue))
                {
                    yield return child;
                }
            }
        }

        /*public IEnumerable<byte[]> GetDescendantFields(uint hashValue, uint inParent)
        {
            foreach (BinaryObject binaryObject in Children)
            {
                foreach (KeyValuePair<uint, byte[]> binaryObjectField in binaryObject.Fields)
                    if (binaryObjectField.Key == hashValue && ((inParent != 0 && binaryObject.NameHash == inParent) || inParent == 0))
                        yield return binaryObjectField.Value;

                foreach (byte[] child in binaryObject.GetDescendantFields(hashValue, inParent))
                {
                    yield return child;
                }
            }
        }

        public IEnumerable<byte[]> GetDescendantFields(Dictionary<uint, uint> search)
        {
            foreach (BinaryObject binaryObject in Children)
            {
                foreach (KeyValuePair<uint, byte[]> binaryObjectField in binaryObject.Fields)
                    if (search.ContainsKey(binaryObject.NameHash) && search.ContainsValue(binaryObjectField.Key))
                        yield return binaryObjectField.Value;

                foreach (byte[] child in binaryObject.GetDescendantFields(search))
                {
                    yield return child;
                }
            }
        }*/

        /*public IEnumerable<byte[]> GetDescendantFields(Dictionary<uint, uint> search)
        {
            foreach (BinaryObject binaryObject in Children)
            {
                foreach (KeyValuePair<uint, byte[]> binaryObjectField in binaryObject.Fields)
                    foreach (KeyValuePair<uint, uint> srch in search)
                        if (((srch.Key != 0 && binaryObject.NameHash == srch.Key) || srch.Key == 0) && binaryObjectField.Key == srch.Value)
                            yield return binaryObjectField.Value;

                foreach (byte[] child in binaryObject.GetDescendantFields(search))
                {
                    yield return child;
                }
            }
        }*/

        public IEnumerable<string> GetDescendantFields(Dictionary<uint, uint> search)
        {
            foreach (KeyValuePair<uint, byte[]> binaryObjectField in Fields)
                foreach (KeyValuePair<uint, uint> srch in search)
                    if (((srch.Key != 0 && NameHash == srch.Key) || srch.Key == 0) && binaryObjectField.Key == srch.Value)
                        yield return binaryObjectField.Value.ByteArrayToHexViaLookup32();

            foreach (BinaryObject binaryObject in Children)
            {
                foreach (string child in binaryObject.GetDescendantFields(search))
                {
                    yield return child;
                }
            }
        }

        public BinaryObject GetDescendantBinaryObject(uint parentHash, uint fieldHash, byte[] fieldValue)
        {
            foreach (BinaryObject binaryObject in Children)
            {
                foreach (KeyValuePair<uint, byte[]> binaryObjectField in binaryObject.Fields)
                    if (binaryObject.NameHash == parentHash && binaryObjectField.Key == fieldHash && binaryObjectField.Value.SequenceEqual(fieldValue))
                        return binaryObject;

                var a = binaryObject.GetDescendantBinaryObject(parentHash, fieldHash, fieldValue);
                if (a != null)
                    return a;
            }

            return null;
        }

        public byte[] GetDescendantFieldValue(uint fieldHash)
        {
            foreach (BinaryObject binaryObject in Children)
            {
                foreach (KeyValuePair<uint, byte[]> binaryObjectField in binaryObject.Fields)
                    if (binaryObjectField.Key == fieldHash)
                        return binaryObjectField.Value;

                var a = binaryObject.GetDescendantFieldValue(fieldHash);
                if (a != null)
                    return a;
            }

            return null;
        }

        public BinaryObject GetDescendantField(uint fieldHash, byte[] fieldValue)
        {
            foreach (BinaryObject binaryObject in Children)
            {
                foreach (KeyValuePair<uint, byte[]> binaryObjectField in binaryObject.Fields)
                    if (binaryObjectField.Key == fieldHash && binaryObjectField.Value.SequenceEqual(fieldValue))
                        return binaryObject;

                var a = binaryObject.GetDescendantField(fieldHash, fieldValue);
                if (a != null)
                    return a;
            }

            return null;
        }

        /*public int GetDescendantFieldCount(uint hashValue, int count = 0)
        {
            foreach (BinaryObject binaryObject in Children)
            {
                foreach (KeyValuePair<uint, byte[]> binaryObjectField in binaryObject.Fields)
                    if (binaryObjectField.Key == hashValue)
                        count++;

                foreach (BinaryObject childs in binaryObject.Children)
                {
                    count += GetDescendantFieldCount(hashValue, count);
                }
            }

            return count;
        }*/

        public static BinaryObject Import(MIXElement nav)
        {
            var root = new BinaryObject();
            ReadNode(null, root, nav);
            return root;
        }

        private static void ReadNode(BinaryObject parent, BinaryObject node, MIXElement nav)
        {
            uint classNameHash;
            bool processed_hidShapePoints = false;

            LoadNameAndHash(nav, out classNameHash);

            node.NameHash = classNameHash;
            node.Parent = parent;

            var fields = nav.Elements("field");
            foreach (MIXElement field in fields)
            {
                uint fieldNameHash;

                LoadNameAndHash(field, out fieldNameHash);

                if (fieldNameHash == 24833497) //ArchetypeResDepList
                {
                    node.Fields.Add(fieldNameHash, WriteListFiles(field, "Resource"));
                }
                /*else if (fieldNameHash == CRC32.Hash("hidShapePoints"))
                {
                    List<byte[]> resIdsBytes = new List<byte[]>();

                    var points = field.Elements("Point");
                    foreach (MIXElement point in points)
                    {
                        var data = FieldTypeConv.Serialize(FieldType.Vector3, point.Value);
                        resIdsBytes.Add(data);
                    }

                    resIdsBytes.Insert(0, BitConverter.GetBytes(resIdsBytes.Count));

                    node.Fields.Add(fieldNameHash, resIdsBytes.SelectMany(byteArr => byteArr).ToArray());
                }*/
                else if (fieldNameHash == 1081335089) //hidShapePoints
                {
                    var data = FieldTypeConv.ProcessField(field);
                    node.Fields.Add(fieldNameHash, data);

                    var processBox = field.Attribute("computeBBoxMinMax")?.Value;
                    if (processBox == "1")
                    {
                        processed_hidShapePoints = true;

                        var subFields = field.Elements();

                        float
                            minX = float.MaxValue, minY = float.MaxValue, minZ = float.MaxValue,
                            maxX = float.MinValue, maxY = float.MinValue, maxZ = float.MinValue;

                        foreach (var subField in subFields)
                        {
                            var sp = subField.Value.Split(',');

                            float pX = float.Parse(sp[0], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture);
                            float pY = float.Parse(sp[1], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture);
                            float pZ = float.Parse(sp[2], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture);

                            minX = Math.Min(minX, pX);
                            minY = Math.Min(minY, pY);
                            minZ = Math.Min(minZ, pZ);

                            maxX = Math.Max(maxX, pX);
                            maxY = Math.Max(maxY, pY);
                            maxZ = Math.Max(maxZ, pZ);
                        }

                        byte[] minVal = new byte[12];
                        Array.Copy(BitConverter.GetBytes(minX), 0, minVal, 0, 4);
                        Array.Copy(BitConverter.GetBytes(minY), 0, minVal, 4, 4);
                        Array.Copy(BitConverter.GetBytes(minZ), 0, minVal, 8, 4);

                        if (node.Fields.ContainsKey(3342962870))
                            node.Fields[3342962870] = minVal;
                        else
                            node.Fields.Add(3342962870, minVal);

                        byte[] maxVal = new byte[12];
                        Array.Copy(BitConverter.GetBytes(maxX), 0, maxVal, 0, 4);
                        Array.Copy(BitConverter.GetBytes(maxY), 0, maxVal, 4, 4);
                        Array.Copy(BitConverter.GetBytes(maxZ), 0, maxVal, 8, 4);

                        if (node.Fields.ContainsKey(4216106991))
                            node.Fields[4216106991] = maxVal;
                        else
                            node.Fields.Add(4216106991, maxVal);
                    }
                }
                else if (processed_hidShapePoints && (fieldNameHash == 3342962870 || fieldNameHash == 4216106991)) //hidBBoxMin hidBBoxMax
                {
                    //do nothing
                }
                else
                {
                    var data = FieldTypeConv.ProcessField(field);
                    node.Fields.Add(fieldNameHash, data);
                }
            }

            var objects = nav.Elements("object");
            foreach (MIXElement obj in objects)
            {
                var child = new BinaryObject();
                ReadNode(node, child, obj);
                node.Children.Add(child);
            }
        }

        private static void LoadNameAndHash(MIXElement nav, out uint hash)
        {
            var nameAttribute = nav.Attribute("name")?.Value;
            var hashAttribute = nav.Attribute("hash")?.Value;

            if (string.IsNullOrWhiteSpace(nameAttribute) == true &&
                string.IsNullOrWhiteSpace(hashAttribute) == true)
            {
                throw new FormatException();
            }

            string name = string.IsNullOrWhiteSpace(nameAttribute) == false ? nameAttribute : null;
            hash = name != null ? CRC32.Hash(name) : uint.Parse(hashAttribute, NumberStyles.AllowHexSpecifier);
        }

        private static byte[] WriteListFiles(MIXElement fields, string nodeName)
        {
            var ms = new MemoryStream();

            var sels = fields.Elements(nodeName);

            ms.WriteValueS32(sels.Count());

            foreach (MIXElement sel in sels)
            {
                string fileName = sel.Attribute("ID")?.Value;
                if (fileName == null || fileName == "")
                    fileName = sel.Value;

                ulong fileHash;

                if (fileName.ToLowerInvariant().Contains("__unknown"))
                {
                    var partName = Path.GetFileNameWithoutExtension(fileName);

                    if (partName.Length > 16)
                    {
                        partName = partName.Substring(0, 16);
                    }

                    fileHash = ulong.Parse(partName, NumberStyles.AllowHexSpecifier);
                }
                else
                {
                    fileHash = CRC64.Hash(fileName);
                }

                ms.WriteBytes(BitConverter.GetBytes(fileHash));
            }

            return ms.ToArray();

            /*List<byte[]> resIdsBytes = new List<byte[]>();

            var sels = fields.Elements(nodeName);
            foreach (MIXElement sel in sels)
            {
                string fileName = sel.Attribute("ID")?.Value;
                if (fileName == null || fileName == "")
                    fileName = sel.Value;

                ulong fileHash = 0;

                if (fileName.ToLowerInvariant().Contains("__unknown"))
                {
                    var partName = Path.GetFileNameWithoutExtension(fileName);

                    if (partName.Length > 16)
                    {
                        partName = partName.Substring(0, 16);
                    }

                    fileHash = ulong.Parse(partName, NumberStyles.AllowHexSpecifier);
                }
                else
                {
                    fileHash = CRC64.Hash(fileName);
                }

                resIdsBytes.Add(BitConverter.GetBytes(fileHash));
            }

            resIdsBytes.Insert(0, BitConverter.GetBytes(resIdsBytes.Count));
            
            node.Fields.Add(fieldNameHash, resIdsBytes.SelectMany(byteArr => byteArr).ToArray());*/
        }

        public static void Export(Stream outputPath, BinaryObjectFile bof, string parentHash = "", string fieldHash = "", string fieldValue = "")
        {
            MIXDocument xDocument = new(new MIXDeclaration("1.0", "utf-8", "yes"));
            xDocument.AddRoot(Export(bof, parentHash, fieldHash, fieldValue));
            xDocument.Save(outputPath);
        }

        public static MIXElement Export(BinaryObjectFile bof, string parentHash = "", string fieldHash = "", string fieldValue = "")
        {
            if (parentHash != "" && fieldHash != "" && fieldValue != "")
            {
                BinaryObject bo = bof.Root.GetDescendantBinaryObject(parentHash.ToUInt(), fieldHash.ToUInt(), fieldValue.StringToByteArray());
                return WriteNode(bo);
            }
            else
                return WriteNode(bof.Root);
        }

        private static MIXElement WriteNode(BinaryObject node)
        {
            MIXElement obj = new("object");
            obj.Add(new MIXAttribute("hash", node.NameHash.ToString("X8")));

            if (node.Fields != null)
            {
                foreach (var kv in node.Fields)
                {
                    MIXElement field = new("field");
                    field.Add(new MIXAttribute("hash", kv.Key.ToString("X8")));
                    field.Add(new MIXAttribute("type", "BinHex"));
                    field.Value = kv.Value.ByteArrayToHexViaLookup32();
                    obj.Add(field);
                }
            }

            foreach (var childNode in node.Children)
            {
                obj.Add(WriteNode(childNode));
            }
            
            return obj;
        }
    }
}
