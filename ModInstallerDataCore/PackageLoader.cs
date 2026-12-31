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

using Schematrix;
using SharpCompress.Archives;
using SharpCompress.Archives.Rar;
using SharpCompress.Archives.SevenZip;
using SharpCompress.Archives.Zip;
using SharpCompress.Common;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;

namespace ModInstallerDataCore
{
    public enum PackageArchiveType
    {
        Unknown = 0,
        ZIP = 1,
        RAR = 2,
        SevenZIP = 3,
        XML = 4,
        BIN = 5,
        BF = 6,
        RARE = 7
    }

    public class PackageLoadData
    {
        public readonly string FileName;

        public readonly string ParentObject;

        public readonly bool IsStream;
        public readonly long StreamOffset;
        public readonly long StreamSize;

        public readonly bool IsExternalLocation;

        public PackageLoadData(string FileName, string ParentObject, bool IsStream, long StreamOffset, long StreamSize, bool IsExternalLocation = false)
        {
            this.FileName = FileName;
            this.ParentObject = ParentObject;
            this.IsStream = IsStream;
            this.StreamOffset = StreamOffset;
            this.StreamSize = StreamSize;
            this.IsExternalLocation = IsExternalLocation;
        }

        public string GetPhysicalFilePath()
        {
            if (IsStream)
                return null;

            if (IsExternalLocation)
                return FileName;
            else
                return Helpers.BaseDir + ParentObject + CoreClass.DS + FileName;
        }
        
        public long GetLength()
        {
            if (IsStream)
                return StreamSize;

            return new FileInfo(GetPhysicalFilePath()).Length;
        }
    }

    public class PackageArchiveEntry
    {
        public string Name { get; set; }

        public string FullName { get; set; }

        public PackageArchiveType Type { get; set; }

        private readonly ZipArchiveEntry entryZIP;
        private readonly SevenZipArchiveEntry entry7zip;
        private readonly RarArchiveEntry entryRAR;
        private readonly string pathFile = "";
        private PackageFileStream str = null;

        public PackageArchiveEntry(ZipArchiveEntry entry)
        {
            Type = PackageArchiveType.ZIP;
            entryZIP = entry;

            Name = Path.GetFileName(entry.Key);
            FullName = entry.Key;
        }

        public PackageArchiveEntry(PackageArchiveType type, string entryFileName, string archiveFileName)
        {
            Type = type;

            Name = Path.GetFileName(entryFileName);
            FullName = entryFileName;

            pathFile = archiveFileName;
        }

        public PackageArchiveEntry(SevenZipArchiveEntry entry)
        {
            Type = PackageArchiveType.SevenZIP;
            entry7zip = entry;

            Name = Path.GetFileName(entry.Key);
            FullName = entry.Key;
        }

        public PackageArchiveEntry(RarArchiveEntry entry)
        {
            Type = PackageArchiveType.RAR;
            entryRAR = entry;

            Name = Path.GetFileName(entry.Key);
            FullName = entry.Key;
        }

        public PackageArchiveEntry(PackageArchiveType type, string path, PackageFileStream stream)
        {
            if (type == PackageArchiveType.BIN)
            {
                Type = PackageArchiveType.BIN;
                Name = FullName = "info_replace.bin";
            }
            if (type == PackageArchiveType.XML)
            {
                Type = PackageArchiveType.XML;
                Name = FullName = "info_replace.xml";
            }
            if (type == PackageArchiveType.BF)
            {
                Type = PackageArchiveType.BF;
                Name = FullName = "info_replace.bf";
            }

            if (path != null)
                pathFile = path;

            if (stream != null)
                str = stream;
        }

        public Stream Open(Stream outStream = null)
        {
            if (Type == PackageArchiveType.ZIP)
                return entryZIP.OpenEntryStream();

            if (Type == PackageArchiveType.SevenZIP)
                return entry7zip.OpenEntryStream();

            if (Type == PackageArchiveType.XML || Type == PackageArchiveType.BIN || Type == PackageArchiveType.BF)
            {
                if (str != null)
                {
                    var ms = new MemoryStream();
                    str.CopyToNew(ms);
                    str.Close();

                    ms.Seek(0, SeekOrigin.Begin);

                    return ms;
                }

                return new FileStream(pathFile, FileMode.Open);
            }

            if (Type == PackageArchiveType.RARE || Type == PackageArchiveType.RAR)
            {
                if (entryRAR != null)
                {
                    Stream s = entryRAR.OpenEntryStream();

                    if (outStream != null)
                    {
                        int readCount;
                        byte[] buffer = new byte[1048576];
                        while ((readCount = s.Read(buffer, 0, 1048576)) != 0)
                        {
                            outStream.Write(buffer, 0, readCount);
                        }
                    }

                    return s;
                }
                else
                {
                    Stream newStream = null;

                    Unrar rar = new Unrar();
                    if (Type == PackageArchiveType.RARE) rar.Password = System.Text.Encoding.UTF8.GetString(CoreClass.pkgSalt.ToArray());
                    rar.Open(pathFile, Unrar.OpenMode.Extract);

                    while (rar.ReadHeader())
                    {
                        if (rar.CurrentFile.FileName == FullName)
                        {
                            newStream = rar.ExtractStream(outStream);
                            break;
                        }
                        rar.Skip();
                    }

                    rar.Close();

                    return newStream;
                }
            }

            return null;
        }

        public void ExtractToFile(string outputPath, bool overwrite)
        {
            if (Type == PackageArchiveType.ZIP)
                entryZIP.WriteToFile(outputPath, new ExtractionOptions()
                {
                    ExtractFullPath = false,
                    Overwrite = overwrite
                });

            if (Type == PackageArchiveType.SevenZIP)
                entry7zip.WriteToFile(outputPath, new ExtractionOptions()
                {
                    ExtractFullPath = false,
                    Overwrite = overwrite
                });

            if (Type == PackageArchiveType.XML || Type == PackageArchiveType.BIN || Type == PackageArchiveType.BF)
                throw new System.NotImplementedException();

            if (Type == PackageArchiveType.RARE || Type == PackageArchiveType.RAR)
            {
                if (entryRAR != null)
                {
                    entryRAR.WriteToFile(outputPath, new ExtractionOptions()
                    {
                        ExtractFullPath = false,
                        Overwrite = overwrite
                    });
                }
                else
                {
                    Unrar rar = new Unrar();
                    if (Type == PackageArchiveType.RARE) rar.Password = System.Text.Encoding.UTF8.GetString(CoreClass.pkgSalt.ToArray());
                    rar.Open(pathFile, Unrar.OpenMode.Extract);

                    while (rar.ReadHeader())
                    {
                        if (rar.CurrentFile.FileName == FullName)
                        {
                            if (overwrite) File.Delete(outputPath);
                            rar.Extract(outputPath);
                            break;
                        }
                        rar.Skip();
                    }

                    rar.Close();
                }
            }
        }
    }

    public class PackageArchive
    {
        public List<PackageArchiveEntry> Entries { get; set; }

        private ZipArchive archiveZIP;
        private RarArchive archiveRARStream;
        private Unrar archiveRAR;
        private Unrar archiveRARE;
        private SevenZipArchive archive7zip;

        private PackageArchiveType type = PackageArchiveType.Unknown;

        PackageFileStream stream = null;

        public void Dispose()
        {
            if (stream != null)
                stream.Close();

            if (archiveZIP != null)
                archiveZIP.Dispose();
                
            if (archiveRARStream != null)
                archiveRARStream.Dispose();
                
            if (archiveRAR != null)
                archiveRAR.Dispose();
                
            if (archive7zip != null)
                archive7zip.Dispose();
        }

        public static PackageArchive LoadArchive(PackageLoadData data, bool install = false)
        {
            PackageArchive archive = new();
            archive.Entries = new();

            if (data.IsStream)
            {
                archive.stream = new(Helpers.BaseDir + data.ParentObject, data.StreamOffset, data.StreamOffset + data.StreamSize);
            }

            if (data.FileName.EndsWith("." + CoreClass.dirModifiedFilesExt) || data.FileName.EndsWith(CoreClass.MIDataFile))
            {
                archive.type = PackageArchiveType.ZIP;
                archive.archiveZIP = data.IsStream ? ZipArchive.Open(archive.stream) : ZipArchive.Open(data.GetPhysicalFilePath());

                foreach (ZipArchiveEntry entry in archive.archiveZIP.Entries)
                {
                    archive.Entries.Add(new PackageArchiveEntry(entry));
                }
            }
            if (data.FileName.EndsWith("." + CoreClass.dirModifiedFilesExtRar))
            {
                archive.type = PackageArchiveType.RAR;

                if (data.IsStream)
                {
                    archive.archiveRARStream = RarArchive.Open(archive.stream);

                    foreach (RarArchiveEntry entry in archive.archiveRARStream.Entries)
                    {
                        archive.Entries.Add(new PackageArchiveEntry(entry));
                    }
                }
                else
                {
                    archive.archiveRAR = new Unrar();
                    archive.archiveRAR.Open(data.GetPhysicalFilePath(), Unrar.OpenMode.List);

                    while (archive.archiveRAR.ReadHeader())
                    {
                        archive.Entries.Add(new PackageArchiveEntry(archive.type, archive.archiveRAR.CurrentFile.FileName, data.GetPhysicalFilePath()));
                        archive.archiveRAR.Skip();
                    }

                    archive.archiveRAR.Close();
                }
            }
            if (data.FileName.EndsWith("." + CoreClass.dirModifiedFilesExtRarP))
            {
                if (data.IsStream)
                    throw new System.NotSupportedException();

                archive.type = PackageArchiveType.RARE;
                archive.archiveRARE = new Unrar();
                archive.archiveRARE.Password = System.Text.Encoding.UTF8.GetString(CoreClass.pkgSalt.ToArray());
                archive.archiveRARE.Open(data.GetPhysicalFilePath(), Unrar.OpenMode.List);

                while (archive.archiveRARE.ReadHeader())
                {
                    /*if (!archive.archiveRAR.CurrentFile.IsDirectory)
                    {
                    }*/
                    archive.Entries.Add(new PackageArchiveEntry(archive.type, archive.archiveRARE.CurrentFile.FileName, data.GetPhysicalFilePath()));
                    archive.archiveRARE.Skip();
                }

                archive.archiveRARE.Close();
            }
            if (data.FileName.EndsWith("." + CoreClass.dirModifiedFilesExt7zip))
            {
                archive.type = PackageArchiveType.SevenZIP;
                archive.archive7zip = data.IsStream ? SevenZipArchive.Open(archive.stream) : SevenZipArchive.Open(data.GetPhysicalFilePath());

                foreach (SevenZipArchiveEntry entry in archive.archive7zip.Entries)
                {
                    archive.Entries.Add(new PackageArchiveEntry(entry));
                }
            }
            if (data.FileName.EndsWith("." + CoreClass.dirModifiedFilesExtXml))
            {
                archive.type = PackageArchiveType.XML;
                archive.Entries.Add(new PackageArchiveEntry(archive.type, install ? data.FileName : data.GetPhysicalFilePath(), archive.stream));
            }
            if (data.FileName.EndsWith("." + CoreClass.dirModifiedFilesExtBin))
            {
                archive.type = PackageArchiveType.BIN;
                archive.Entries.Add(new PackageArchiveEntry(archive.type, data.GetPhysicalFilePath(), archive.stream));
            }
            if (data.FileName.EndsWith("." + CoreClass.dirModifiedFilesExtBf))
            {
                archive.type = PackageArchiveType.BF;
                archive.Entries.Add(new PackageArchiveEntry(archive.type, data.GetPhysicalFilePath(), archive.stream));
            }

            return archive;
        }
    }

    public class PackageFileStream : FileStream
    {
        /*public PartialFileStream(string path, FileMode mode, long startPosition, long endPosition) : base(path, mode)
        {
            base.Seek(startPosition, SeekOrigin.Begin);
            ReadTillPosition = endPosition;
        }

        public PartialFileStream(string path, FileMode mode, FileAccess access, FileShare share) : base(path, mode, access, share)
        {
            ReadTillPosition = base.Length;
        }*/

        public PackageFileStream(string path, long begin, long end) : base(path, FileMode.Open, FileAccess.Read, FileShare.Read)
        {
            base.Seek((int)begin, SeekOrigin.Begin);
            ReadFromPosition = begin;
            ReadTillPosition = end;
        }

        public long ReadFromPosition { get; set; }

        public long ReadTillPosition { get; set; }

        public override bool CanRead => true;

        public override bool CanSeek => true;

        public override bool CanWrite => false;

        public override long Length => ReadTillPosition - ReadFromPosition;

        public override long Position
        {
            get => base.Position - ReadFromPosition;
        }

        public override int Read(byte[] array, int offset, int count)
        {
            if (base.Position >= this.ReadTillPosition)
                return 0;

            if (base.Position + count > this.ReadTillPosition)
                count = (int)(this.ReadTillPosition - base.Position);

            return base.Read(array, offset, count);
        }

        public void CopyToNew(Stream destination)
        {
            const int DefaultCopyBufferSize = 81920;

            int bufferSize = DefaultCopyBufferSize;

            if (CanSeek)
            {
                long length = Length;
                long position = Position;
                if (length <= position)
                {
                    bufferSize = 1;
                }
                else
                {
                    long remaining = length - position;
                    if (remaining > 0)
                    {
                        bufferSize = (int)Math.Min(bufferSize, remaining);
                    }
                }
            }

            byte[] buffer = ArrayPool<byte>.Shared.Rent(bufferSize);
            try
            {
                int bytesRead;
                while ((bytesRead = Read(buffer, 0, buffer.Length)) != 0)
                {
                    destination.Write(buffer, 0, bytesRead);
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            if (origin == SeekOrigin.Begin)
                return base.Seek(ReadFromPosition + offset, SeekOrigin.Begin);

            if (origin == SeekOrigin.End)
                return base.Seek(ReadTillPosition + offset, SeekOrigin.End);

            //Seek will be complicated as there are three origin types.
            //you can do it yourself
            throw new NotImplementedException();
        }
    }
}