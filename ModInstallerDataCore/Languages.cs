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

using System.Collections.Generic;

namespace ModInstallerDataCore
{
    public class LanguageClass
    {
        public string Name { set; get; }

        public string NameEN { set; get; }

        public string Author { set; get; }

        public string ISO { set; get; }

        public string Version { set; get; }
    }

    public class LanguagePackage
    {
        public string Name { set; get; }

        public string Description { set; get; }

        public Dictionary<string, LanguagePackageOption> Options { set; get; }
    }

    public class LanguagePackageOption
    {
        public string Name { set; get; }

        public List<string> Vals { set; get; }
    }

    public class Languages
    {
        public static Dictionary<string, LanguagePackage> PackagesLang;

    }
}
