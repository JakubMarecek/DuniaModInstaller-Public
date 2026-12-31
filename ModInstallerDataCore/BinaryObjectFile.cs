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
using System.IO;
using Gibbed.IO;

namespace ModInstallerDataCore
{
    public class BinaryObjectFile
    {
        public const uint Signature = 0x4643626E;

        public ushort Version = 2;
        public HeaderFlags Flags = HeaderFlags.None;
        public BinaryObject Root;

        public void Serialize(Stream output)
        {
            if (this.Version != 2)
            {
                throw new FormatException("unsupported file version");
            }

            if (this.Flags != HeaderFlags.None)
            {
                throw new FormatException("unsupported file flags");
            }

            using (var data = new MemoryStream())
            {
                uint totalObjectCount = 1, totalValueCount = 0;

                this.Root.Serialize(data,ref totalObjectCount, ref totalValueCount);
                data.Flush();
                data.Position = 0;

                output.WriteValueU32(Signature);
                output.WriteValueU16(this.Version);
                output.WriteValueEnum<HeaderFlags>(this.Flags);
                output.WriteValueU32(totalObjectCount);
                output.WriteValueU32(totalValueCount);
                output.WriteFromStream(data, data.Length);
            }
        }

        public void Deserialize(Stream input)
        {
            var magic = input.ReadValueU32(Endian.Little);
            if (magic != Signature)
            {
                throw new FormatException("invalid header magic");
            }

            var version = input.ReadValueU16();
            if (version != 2)
            {
                throw new FormatException("unsupported file version");
            }

            var flags = input.ReadValueEnum<HeaderFlags>();
            if (flags != HeaderFlags.None)
            {
                throw new FormatException("unsupported file flags");
            }

            input.ReadValueU32(); //totalObjectCount
            input.ReadValueU32(); //totalValueCount

            var pointers = new List<BinaryObject>();

            this.Version = version;
            this.Flags = flags;
            this.Root = BinaryObject.Deserialize(null, input, pointers);
        }

        [Flags]
        public enum HeaderFlags : ushort
        {
            None = 0,
            Debug = 1 << 0, // "Not Stripped"
        }
    }
}
