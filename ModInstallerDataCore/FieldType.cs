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
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;

namespace ModInstallerDataCore
{
    public enum FieldType
    {
        Invalid,
        BinHex,
        Boolean,
        UInt8,
        Int8,
        UInt16,
        Int16,
        UInt32,
        Int32,
        UInt64,
        Int64,
        Float32,
        Float64,
        Vector2,
        Vector3,
        Vector4,
        String,
        Enum,
        Hash32,
        Hash64,
        Id32,
        Id64,
        Rml,
        ComputeHash32,
        ComputeHash64,
    }

    public class FieldTypeConv
    {
        public static FieldType FromString(string type)
        {
            FieldType t = FieldType.Invalid;

            if (type == "BinHex") t = FieldType.BinHex;
            if (type == "Boolean") t = FieldType.Boolean;
            if (type == "UInt8") t = FieldType.UInt8;
            if (type == "Int8") t = FieldType.Int8;
            if (type == "UInt16") t = FieldType.UInt16;
            if (type == "Int16") t = FieldType.Int16;
            if (type == "UInt32") t = FieldType.UInt32;
            if (type == "Int32") t = FieldType.Int32;
            if (type == "UInt64") t = FieldType.UInt64;
            if (type == "Int64") t = FieldType.Int64;
            if (type == "Float32") t = FieldType.Float32;
            if (type == "Float64") t = FieldType.Float64;
            if (type == "Vector2") t = FieldType.Vector2;
            if (type == "Vector3") t = FieldType.Vector3;
            if (type == "Vector4") t = FieldType.Vector4;
            if (type == "String") t = FieldType.String;
            if (type == "Enum") t = FieldType.Enum;
            if (type == "Hash32") t = FieldType.Hash32;
            if (type == "Hash64") t = FieldType.Hash64;
            if (type == "Id32") t = FieldType.Id32;
            if (type == "Id64") t = FieldType.Id64;
            if (type == "Rml") t = FieldType.Rml;
            if (type == "ComputeHash32") t = FieldType.ComputeHash32;
            if (type == "ComputeHash64") t = FieldType.ComputeHash64;

            return t;
        }

        public static FieldType FromInt(int type)
        {
            return (FieldType)type;
        }

        public static string ToString(FieldType type)
        {
            string t = "Invalid";

            if (type == FieldType.BinHex) t = "BinHex";
            if (type == FieldType.Boolean) t = "Boolean";
            if (type == FieldType.UInt8) t = "UInt8";
            if (type == FieldType.Int8) t = "Int8";
            if (type == FieldType.UInt16) t = "UInt16";
            if (type == FieldType.Int16) t = "Int16";
            if (type == FieldType.UInt32) t = "UInt32";
            if (type == FieldType.Int32) t = "Int32";
            if (type == FieldType.UInt64) t = "UInt64";
            if (type == FieldType.Int64) t = "Int64";
            if (type == FieldType.Float32) t = "Float32";
            if (type == FieldType.Float64) t = "Float64";
            if (type == FieldType.Vector2) t = "Vector2";
            if (type == FieldType.Vector3) t = "Vector3";
            if (type == FieldType.Vector4) t = "Vector4";
            if (type == FieldType.String) t = "String";
            if (type == FieldType.Enum) t = "Enum";
            if (type == FieldType.Hash32) t = "Hash32";
            if (type == FieldType.Hash64) t = "Hash64";
            if (type == FieldType.Id32) t = "Id32";
            if (type == FieldType.Id64) t = "Id64";
            if (type == FieldType.Rml) t = "Rml";
            if (type == FieldType.ComputeHash32) t = "ComputeHash32";
            if (type == FieldType.ComputeHash64) t = "ComputeHash64";

            return t;
        }

        public static int ToInt(FieldType type)
        {
            return (int)type;
        }
        
        private static bool HasLeft(byte[] data, int offset, int count, int needCount)
        {
            return data != null &&
                   data.Length >= offset + count &&
                   offset + needCount <= offset + count;
        }

        public static object Deserialize(FieldType fieldType, byte[] data, int offset, int count, out int read)
        {
            switch (fieldType)
            {
                case FieldType.Boolean:
                {
                    if (HasLeft(data, offset, count, 1) == false)
                    {
                        throw new FormatException("field type Boolean requires 1 byte");
                    }

                    if (data[offset] != 0 &&
                        data[offset] != 1)
                    {
                        throw new FormatException("invalid value for field type Boolean");
                    }

                    read = 1;
                    return data[offset] != 0;
                }

                case FieldType.UInt8:
                {
                    if (HasLeft(data, offset, count, 1) == false)
                    {
                        throw new FormatException("field type UInt8 requires 1 byte");
                    }

                    read = 1;
                    return data[offset];
                }

                case FieldType.Int8:
                {
                    if (HasLeft(data, offset, count, 1) == false)
                    {
                        throw new FormatException("field type Int8 requires 1 byte");
                    }

                    read = 1;
                    return (sbyte)data[offset];
                }

                case FieldType.UInt16:
                {
                    if (HasLeft(data, offset, count, 2) == false)
                    {
                        throw new FormatException("field type UInt16 requires 2 bytes");
                    }

                    read = 2;
                    return BitConverter.ToUInt16(data, offset);
                }

                case FieldType.Int16:
                {
                    if (HasLeft(data, offset, count, 2) == false)
                    {
                        throw new FormatException("field type Int16 requires 2 bytes");
                    }

                    read = 2;
                    return BitConverter.ToInt16(data, offset);
                }

                case FieldType.UInt32:
                {
                    if (HasLeft(data, offset, count, 4) == false)
                    {
                        throw new FormatException("field type UInt32 requires 4 bytes");
                    }

                    read = 4;
                    return BitConverter.ToUInt32(data, offset);
                }

                case FieldType.Int32:
                {
                    if (HasLeft(data, offset, count, 4) == false)
                    {
                        throw new FormatException("field type Int32 requires 4 bytes");
                    }

                    read = 4;
                    return BitConverter.ToInt32(data, offset);
                }

                case FieldType.UInt64:
                {
                    if (HasLeft(data, offset, count, 8) == false)
                    {
                        throw new FormatException("field type UInt64 requires 8 bytes");
                    }

                    read = 8;
                    return BitConverter.ToUInt64(data, offset);
                }

                case FieldType.Int64:
                {
                    if (HasLeft(data, offset, count, 8) == false)
                    {
                        throw new FormatException("field type Int64 requires 8 bytes");
                    }

                    read = 8;
                    return BitConverter.ToInt64(data, offset);
                }

                case FieldType.Float32:
                {
                    if (HasLeft(data, offset, count, 4) == false)
                    {
                        throw new FormatException("field type Float32 requires 4 bytes");
                    }

                    read = 4;
                    return BitConverter.ToSingle(data, offset);
                }

                case FieldType.Float64:
                {
                    if (HasLeft(data, offset, count, 8) == false)
                    {
                        throw new FormatException("field type Float64 requires 8 bytes");
                    }

                    read = 8;
                    return BitConverter.ToDouble(data, offset);
                }

                case FieldType.Vector2:
                {
                    if (HasLeft(data, offset, count, 8) == false)
                    {
                        throw new FormatException("field type Vector2 requires 8 bytes");
                    }

                    read = 8;
                    return new Vector2
                    {
                        X = BitConverter.ToSingle(data, offset + 0),
                        Y = BitConverter.ToSingle(data, offset + 4),
                    };
                }

                case FieldType.Vector3:
                {
                    if (HasLeft(data, offset, count, 12) == false)
                    {
                        throw new FormatException("field type Vector3 requires 12 bytes");
                    }

                    read = 12;
                    return new Vector3
                    {
                        X = BitConverter.ToSingle(data, offset + 0),
                        Y = BitConverter.ToSingle(data, offset + 4),
                        Z = BitConverter.ToSingle(data, offset + 8),
                    };
                }

                case FieldType.Vector4:
                {
                    if (HasLeft(data, offset, count, 16) == false)
                    {
                        throw new FormatException("field type Vector4 requires 16 bytes");
                    }

                    read = 16;
                    return new Vector4
                    {
                        X = BitConverter.ToSingle(data, offset + 0),
                        Y = BitConverter.ToSingle(data, offset + 4),
                        Z = BitConverter.ToSingle(data, offset + 8),
                        W = BitConverter.ToSingle(data, offset + 12),
                    };
                }

                case FieldType.String:
                {
                    if (HasLeft(data, offset, count, 1) == false)
                    {
                        throw new FormatException("field type String requires at least 1 byte");
                    }

                    int length, o;
                    for (length = 0, o = offset; data[o] != 0 && o < data.Length; length++, o++)
                    {
                    }

                    if (o == data.Length)
                    {
                        throw new FormatException("invalid trailing byte value for field type String");
                    }

                    /*
                    if (data[data.Length - 1] != 0)
                    {
                        throw new FormatException("invalid trailing byte value for field type String");
                    }
                    */

                    read = length + 1;
                    return Encoding.UTF8.GetString(data, offset, length);
                }

                case FieldType.Enum:
                {
                    if (HasLeft(data, offset, count, 4) == false)
                    {
                        throw new FormatException("field type Enum requires 4 bytes");
                    }

                    read = 4;
                    return BitConverter.ToInt32(data, offset);
                }

                case FieldType.Hash32:
                {
                    if (HasLeft(data, offset, count, 4) == false)
                    {
                        throw new FormatException("field type Hash32 requires 4 bytes");
                    }

                    read = 4;
                    return BitConverter.ToUInt32(data, offset);
                }

                case FieldType.Hash64:
                {
                    if (HasLeft(data, offset, count, 8) == false)
                    {
                        throw new FormatException("field type Hash64 requires 8 bytes");
                    }

                    read = 8;
                    return BitConverter.ToUInt64(data, offset);
                }

                case FieldType.Id32:
                {
                    if (HasLeft(data, offset, count, 4) == false)
                    {
                        throw new FormatException("field type Id32 requires 4 bytes");
                    }

                    read = 4;
                    return BitConverter.ToUInt32(data, offset);
                }

                case FieldType.Id64:
                {
                    if (HasLeft(data, offset, count, 8) == false)
                    {
                        throw new FormatException("field type Id64 requires 8 bytes");
                    }

                    read = 8;
                    return BitConverter.ToUInt64(data, offset);
                }

                default:
                {
                    throw new NotSupportedException("unsupported field type");
                }
            }
        }

        public static byte[] ProcessField(MIXElement field, byte[] source = null)
        {
            FieldType fieldType = FromString(field.Attribute("type")?.Value);
            if (fieldType == FieldType.Invalid)
            {
                fieldType = FieldType.BinHex;

                /*string hashValue = field.Attribute("hash")?.Value;
                string nameValue = field.Attribute("name")?.Value;
                throw new Exception("The field " + hashValue + "|" + nameValue + " doesn't have defined type.");*/
            }

            var subFields = field.Elements();
            if (subFields != null && subFields.Any())
            {
                var ms = new MemoryStream();
                ms.WriteValueS32(subFields.Count());

                foreach (var subField in subFields)
                {
                    ms.WriteBytes(Serialize(fieldType, subField.Value));
                }

                return ms.ToArray();
            }

            var arrayIndex = field.Attribute("arrayIndex")?.Value;
            if (arrayIndex != null && source != null)
            {
                var ms = new MemoryStream(source);

                var bytes = Serialize(fieldType, field.Value);

                int replacePos = 4 + int.Parse(arrayIndex) * bytes.Length;
                ms.Seek(replacePos, SeekOrigin.Begin);

                ms.WriteBytes(bytes);

                return ms.ToArray();
            }

            return Serialize(fieldType, field.Value);
        }

        public static byte[] Serialize(FieldType fieldType, string text)
        {
            switch (fieldType)
            {
                case FieldType.BinHex:
                {
                    return text.StringToByteArray();
                }

                case FieldType.Boolean:
                {
                    bool value;
                    if (bool.TryParse(text, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return new[] { (byte)(value == true ? 1 : 0) };
                }

                case FieldType.UInt8:
                {
                    byte value;
                    if (byte.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return new[] { value };
                }

                case FieldType.Int8:
                {
                    sbyte value;
                    if (sbyte.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return new[] { (byte)value };
                }

                case FieldType.UInt16:
                {
                    ushort value;
                    if (ushort.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                }

                case FieldType.Int16:
                {
                    short value;
                    if (short.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                }

                case FieldType.UInt32:
                {
                    uint value;
                    if (uint.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                }

                case FieldType.Int32:
                {
                    int value;
                    if (int.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                }

                case FieldType.UInt64:
                {
                    ulong value;
                    if (ulong.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                }

                case FieldType.Int64:
                {
                    long value;
                    if (long.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                }

                case FieldType.Float32:
                {
                    float value;
                    if (float.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                }

                case FieldType.Float64:
                {
                    double value;
                    if (double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                }

                case FieldType.Vector2:
                {
                    var parts = text.Split(',');
                    if (parts.Length != 2)
                    {
                        throw new FormatException("field type Vector2 requires 2 float values delimited by a comma");
                    }

                    float x, y;

                    if (float.TryParse(parts[0], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out x) == false)
                    {
                        throw new FormatException();
                    }

                    if (float.TryParse(parts[1], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out y) == false)
                    {
                        throw new FormatException();
                    }

                    var data = new byte[8];
                    Array.Copy(BitConverter.GetBytes(x), 0, data, 0, 4);
                    Array.Copy(BitConverter.GetBytes(y), 0, data, 4, 4);
                    return data;
                }

                case FieldType.Vector3:
                {
                    var parts = text.Split(',');
                    if (parts.Length != 3)
                    {
                        throw new FormatException("field type Vector3 requires 3 float values delimited by a comma");
                    }

                    float x, y, z;

                    if (float.TryParse(parts[0], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out x) == false)
                    {
                        throw new FormatException();
                    }

                    if (float.TryParse(parts[1], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out y) == false)
                    {
                        throw new FormatException();
                    }

                    if (float.TryParse(parts[2], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out z) == false)
                    {
                        throw new FormatException();
                    }

                    var data = new byte[12];
                    Array.Copy(BitConverter.GetBytes(x), 0, data, 0, 4);
                    Array.Copy(BitConverter.GetBytes(y), 0, data, 4, 4);
                    Array.Copy(BitConverter.GetBytes(z), 0, data, 8, 4);
                    return data;
                }

                case FieldType.Vector4:
                {
                    var parts = text.Split(',');
                    if (parts.Length != 4)
                    {
                        throw new FormatException("field type Vector4 requires 4 float values delimited by a comma");
                    }

                    float x, y, z, w;

                    if (float.TryParse(parts[0], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out x) == false)
                    {
                        throw new FormatException();
                    }

                    if (float.TryParse(parts[1], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out y) == false)
                    {
                        throw new FormatException();
                    }

                    if (float.TryParse(parts[2], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out z) == false)
                    {
                        throw new FormatException();
                    }

                    if (float.TryParse(parts[3], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out w) == false)
                    {
                        throw new FormatException();
                    }

                    var data = new byte[16];
                    Array.Copy(BitConverter.GetBytes(x), 0, data, 0, 4);
                    Array.Copy(BitConverter.GetBytes(y), 0, data, 4, 4);
                    Array.Copy(BitConverter.GetBytes(z), 0, data, 8, 4);
                    Array.Copy(BitConverter.GetBytes(w), 0, data, 12, 4);
                    return data;
                }

                case FieldType.String:
                {
                    var data = Encoding.UTF8.GetBytes(text);
                    Array.Resize(ref data, data.Length + 1);
                    return data;
                }

                case FieldType.Hash32:
                {
                    uint value;
                    if (uint.TryParse(text, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                    }

                case FieldType.Hash64:
                    {
                        ulong value;
                        if (ulong.TryParse(text, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out value) == false)
                        {
                            throw new FormatException();
                        }
                        return BitConverter.GetBytes(value);
                    }

                case FieldType.Id32:
                {
                    uint value;
                    if (uint.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                }

                case FieldType.Id64:
                {
                    ulong value;
                    if (text == "-1") return new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
                    if (ulong.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }
                    return BitConverter.GetBytes(value);
                }

                case FieldType.ComputeHash32:
                {
                    var value = Gibbed.Dunia2.FileFormats.CRC32.Hash(text);
                    return BitConverter.GetBytes(value);
                }

                case FieldType.ComputeHash64:
                {
                    var value = Gibbed.Dunia2.FileFormats.CRC64.Hash(text);
                    return BitConverter.GetBytes(value);
                }

                case FieldType.Enum:
                {
                    int value;
                    if (int.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value) == false)
                    {
                        throw new FormatException();
                    }

                    return BitConverter.GetBytes(value);
                }
            }

            throw new NotSupportedException("unsupported field type");
        }
    }
}
