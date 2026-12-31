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
using System.Linq;
using System.Reflection;

namespace ModInstallerDataCore
{
    public class VirtualPackages
    {
        public static Dictionary<string, byte[]> AddFilesToPack(GameType game)
        {
            Dictionary<string, byte[]> ret = new();

            /*if (game == GameType.FarCry6)
            {
                Assembly assembly = typeof(VirtualPackages).Assembly;
                Stream stream = assembly.GetManifestResourceStream(assembly.GetName().Name + ".Resources.599ab0ad-0d8f-4e4c-aa34-92ccaff863a5");
                MemoryStream mem = new();
                stream.CopyTo(mem);

                ret.Add(@"domino\user\fc6_main\activities\fc6_missions\mis0230\mis0230_b50.mis0230_b50.lua", mem.ToArray());
            }*/

            return ret;
        }

        public static void AddReplacePackages(GameType game, List<Package> Packages)
        {
            /*if (game == GameType.FarCry6)
            {
                Assembly assembly = typeof(VirtualPackages).Assembly;
                Stream stream = assembly.GetManifestResourceStream(assembly.GetName().Name + ".Resources.7440fc6c-d22e-4da4-9bc9-f2baea614dbd");

                Packages.Add(AddReplaceFromXML(stream));
            }*/
		}

		private static Package AddReplaceFromXML(Stream xml)
		{
            MIXDocument doc = MIXDocument.Load(xml);
            MIXElement root = doc.Element("PackageInfoReplace");

            var tmpls = root.Element("Templates");

            //ReplacerEngine.ReplacePackage_MakeBinaryValues(tmpls, "");

            IEnumerable<MIXElement> tmplsChilds = tmpls?.Elements("Template");
            if (tmpls != null && !tmplsChilds.Any())
                tmplsChilds = tmpls?.Elements("template");

            PackageLoadData data = new
            (
                IsStream: false,
                FileName: Guid.NewGuid().ToString(),
                StreamOffset: 0,
                StreamSize: 0,
                ParentObject: ""
            );

            Package p = new(data);
            p.Name = data.FileName;
            p.Include = true;
            p.IsReplacePackage = true;
            p.Files = new();
            p.Replaces = new();
            p.Templates = tmplsChilds;
			
            IEnumerable<MIXElement> replaces = root.Element("Replaces").Elements("Replace");
            foreach (MIXElement replace in replaces)
            {
                //ReplacerEngine.ReplacePackage_MakeBinaryValues(replace, "");

                var rpc = new PkgReplace();
                rpc.Replace = replace;

                MIXAttribute requiredFile = replace.Attribute("RequiredFile");
                string[] requiredFiles = requiredFile.Value.Split(',');

                foreach (string reqFile in requiredFiles)
                {
                    string tmp = reqFile.Replace(" ", "");
                    tmp = tmp.Replace("/", "\\");
                    tmp = tmp.Replace("\t", "");
                    rpc.RequiredFile.Add(tmp.ToLowerInvariant());
                }

                p.Replaces.Add(rpc);
            }

			return p;
		}

		/*public void AddFile(byte[] bytes, string target)
		{
            PackageFile packageFile = new PackageFile();
            packageFile.Source = "locFile" + BasePkg.Files.Count.ToString();
            packageFile.Internal_AlternativePackageFile = false;
            packageFile.Internal_ModifiedFilesDir = "";
            packageFile.Internal_PackageFileName = "VirtualPackage";
            packageFile.Prepacked = false;

            packageFile.ToDatFile = new();
            packageFile.ToDatFile.Add(FCMainModifyFile + ".fat");

            packageFile.OptionVal = null;

            packageFile.FromDatFile = "";
            packageFile.Target = target.Replace("/", "\\").ToLowerInvariant();
            packageFile.TargetHash = Helpers.FileNameToHash(packageFile.Target, CurrentGame);
            packageFile.Overwrite = false;

            BasePkg.Files.Add(packageFile);
		}*/
    }
}
