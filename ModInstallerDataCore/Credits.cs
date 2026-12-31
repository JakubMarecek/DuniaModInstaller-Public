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
using System.IO.Packaging;

namespace ModInstallerDataCore
{
    public static class Credits
    {
        public enum HeaderType
        {
            Nothing = 0,
            Title = 1,
            Subtitle = 2,
            Job = 3
        }

        public class CreditEntry
        {
            public HeaderType HeaderType { set; get; }

            public string Credit { set; get; }
        }

        public static List<CreditEntry> ReturnCredits(GameType currentGame, string version, List<LanguageClass> langs, List<Package> packages = null)
        {
            List<CreditEntry> credits = new List<CreditEntry>();

            if (currentGame == GameType.FarCry6)
            {
                credits.Add(new CreditEntry() { HeaderType = HeaderType.Title, Credit = "FAR CRY 6 LIBERTAD MOD" });
            }

            if (currentGame == GameType.FarCryNewDawn)
            {
                credits.Add(new CreditEntry() { HeaderType = HeaderType.Title, Credit = "FAR CRY NEW DAWN SCAVENGER MOD" });
            }

            if (currentGame == GameType.FarCry5)
            {
                credits.Add(new CreditEntry() { HeaderType = HeaderType.Title, Credit = "FAR CRY 5 RESISTANCE MOD" });
            }

            if (currentGame == GameType.FarCryPrimal)
            {
                credits.Add(new CreditEntry() { HeaderType = HeaderType.Title, Credit = "FAR CRY PRIMAL WENJA MOD" });
            }

            if (currentGame == GameType.FarCry4)
            {
                credits.Add(new CreditEntry() { HeaderType = HeaderType.Title, Credit = "FAR CRY 4 GOLDEN PATH MOD" });
            }

            if (currentGame == GameType.FarCry3)
            {
                credits.Add(new CreditEntry() { HeaderType = HeaderType.Title, Credit = "FAR CRY 3 RAKYAT MOD" });
            }

            credits.Add(new CreditEntry() { HeaderType = HeaderType.Subtitle, Credit = "FAR CRY MODDING COMMUNITY" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "ArmanIII (some packages, his work is credited in each package, new Mod Installer)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "AOY (big help with mod stuff, some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "MadMax (icons for store items, some packages, her work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "RtroActiv (tools, first version of Mod Installer - without him the mod would never have come into being)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "The Silver (many packages in the mod, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "mlleemiles (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "legendhavoc175 (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "wongyuhua (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Tihocan (some packages, her work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "ceano (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "VGoth (some packages, his work is credited in each package, description of the mod on its website)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Schrotflinte12 (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "xBaebsae (some packages, her work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "AJ (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Z_ (some packages, her work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "@Ganic (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Nick0Taylor (special ammo damage in the Weapon Editor)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "cowlick035 (found where are defined weapon sight params)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "FouN (icons for weapons)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "DarkMatterXD (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Mark Purayah II (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "LinkHero95 (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Bigvadrouiller (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Samir (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Urania (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Lexal (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "TASER (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "LowPolyOWG (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "NutBuster (some packages, his work is credited in each package)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "" });

            credits.Add(new CreditEntry() { HeaderType = HeaderType.Subtitle, Credit = "Mod Installer Translations" });
            foreach (LanguageClass lc in langs)
            {
                credits.Add(new CreditEntry() { HeaderType = HeaderType.Job, Credit = lc.NameEN });
                credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Author: " + lc.Author });
                credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Version: " + lc.Version });
            }

            if (packages != null)
            {
                credits.Add(new CreditEntry() { HeaderType = HeaderType.Subtitle, Credit = "Packages authors" });

                foreach (Package pkg in packages)
                {
                    if (pkg.Author != null)
                    {
                        credits.Add(new CreditEntry() { HeaderType = HeaderType.Job, Credit = pkg.Name });
                        credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Author: " + pkg.Author });
                    }
                }
            }

            credits.Add(new CreditEntry() { HeaderType = HeaderType.Subtitle, Credit = "THANKS" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "mistemitsmit" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "vbiguine" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Adlene" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Grntrenchman (testing Mod Installer)" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Subtitle, Credit = "Special thanks" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "rengareng" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "SunBeam" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Norway1999" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Gibbed" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Ekey" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "And others who I forgot to add!" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Packed with Mod Installer" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = version });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "Powered by AvaloniaUI" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "**********************************" });
            credits.Add(new CreditEntry() { HeaderType = HeaderType.Nothing, Credit = "" });
            return credits;
        }

        public static string ReturnBBCredits(GameType currentGame, string version, List<LanguageClass> langs, List<Package> packages = null)
        {
            string oc = "";

            if (currentGame == GameType.FarCry6)
            {
                oc += "[size=1][b][color=::main:color::]FAR CRY 6 LIBERTAD MOD[/color][/b][/size]" + Environment.NewLine;
            }

            if (currentGame == GameType.FarCryNewDawn)
            {
                oc += "[size=1][b][color=::main:color::]FAR CRY NEW DAWN SCAVENGER MOD[/color][/b][/size]" + Environment.NewLine;
            }

            if (currentGame == GameType.FarCry5)
            {
                oc += "[size=1][b][color=::main:color::]FAR CRY 5 RESISTANCE MOD[/color][/b][/size]" + Environment.NewLine;
            }

            if (currentGame == GameType.FarCryPrimal)
            {
                oc += "[size=1][b][color=::main:color::]FAR CRY PRIMAL WENJA MOD[/color][/b][/size]" + Environment.NewLine;
            }

            if (currentGame == GameType.FarCry4)
            {
                oc += "[size=1][b][color=::main:color::]FAR CRY 4 GOLDEN PATH MOD[/color][/b][/size]" + Environment.NewLine;
            }

            if (currentGame == GameType.FarCry3)
            {
                oc += "[size=1][b][color=::main:color::]FAR CRY 3 RAKYAT MOD[/color][/b][/size]" + Environment.NewLine;
            }

            oc += "[size=1][b][color=::main:color::]FAR CRY MODDING COMMUNITY[/color][/b][/size]";
            oc += "[list]";
            oc += "[*][color=::main:color::]ArmanIII[/color] (some packages, his work is credited in each package, new Mod Installer)";
            oc += "[*][color=::main:color::]AOY[/color] (big help with mod stuff, some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]MadMax[/color] (icons for store items, some packages, her work is credited in each package)";
            oc += "[*][color=::main:color::]RtroActiv[/color] (tools, first version of Mod Installer - without him the mod would never have come into being)";
            oc += "[*][color=::main:color::]The Silver[/color] (many packages in the mod, his work is credited in each package)";
            oc += "[*][color=::main:color::]mlleemiles[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]legendhavoc175[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]wongyuhua[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]Tihocan[/color] (some packages, her work is credited in each package)";
            oc += "[*][color=::main:color::]ceano[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]VGoth[/color] (some packages, his work is credited in each package, description of the mod on its website)";
            oc += "[*][color=::main:color::]Schrotflinte12[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]xBaebsae[/color] (some packages, her work is credited in each package)";
            oc += "[*][color=::main:color::]AJ[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]Z_[/color] (some packages, her work is credited in each package)";
            oc += "[*][color=::main:color::]@Ganic[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]Nick0Taylor[/color] (special ammo damage in the Weapon Editor)";
            oc += "[*][color=::main:color::]cowlick035[/color] (found where are defined weapon sight params)";
            oc += "[*][color=::main:color::]FouN[/color] (icons for weapons)";
            oc += "[*][color=::main:color::]DarkMatterXD[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]Mark Purayah II[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]LinkHero95[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]Bigvadrouiller[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]Samir[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]Urania[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]Lexal[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]TASER[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]LowPolyOWG[/color] (some packages, his work is credited in each package)";
            oc += "[*][color=::main:color::]NutBuster[/color] (some packages, his work is credited in each package)";
            oc += "[/list]";
            oc += "[size=1][b][color=::main:color::]Mod Installer Translations[/color][/b][/size]" + Environment.NewLine + Environment.NewLine;

            foreach (LanguageClass lc in langs)
            {
                oc += $"[b]{lc.NameEN}[/b]" + Environment.NewLine;
                oc += "Author: " + lc.Author + Environment.NewLine;
                oc += "Version: " + lc.Version + Environment.NewLine + Environment.NewLine;
            }

            if (packages != null)
            {
                oc += "[size=1][b][color=::main:color::]Packages authors[/color][/b][/size]" + Environment.NewLine + Environment.NewLine;

                foreach (Package pkg in packages)
                {
                    if (pkg.Author != null)
                    {
                        oc += $"[b]{pkg.Name}[/b]" + Environment.NewLine;
                        oc += "Author: " + pkg.Author + Environment.NewLine + Environment.NewLine;
                    }
                }
            }

            oc += "[size=1][b][color=::main:color::]THANKS[/color][/b][/size]";
            oc += "[list]";
            oc += "[*][color=::main:color::]mistemitsmit[/color]";
            oc += "[*][color=::main:color::]vbiguine[/color]";
            oc += "[*][color=::main:color::]Adlene[/color]";
            oc += "[*][color=::main:color::]Grntrenchman[/color] (testing Mod Installer)";
            oc += "[/list]";
            oc += "[size=1][b][color=::main:color::]Special thanks[/color][/b][/size]";
            oc += "[list]";
            oc += "[*][color=::main:color::]rengareng[/color]";
            oc += "[*][color=::main:color::]SunBeam[/color]";
            oc += "[*][color=::main:color::]Norway1999[/color]";
            oc += "[*][color=::main:color::]Gibbed[/color]";
            oc += "[*][color=::main:color::]Ekey[/color]";
            oc += "[/list]";
            oc += "And others who I forgot to add!" + Environment.NewLine + Environment.NewLine + Environment.NewLine;
            oc += "[center]Mod Installer" + Environment.NewLine;
            oc += version + Environment.NewLine;
            oc += "Powered by AvaloniaUI[/center]";
            return oc;
        }
    }
}
