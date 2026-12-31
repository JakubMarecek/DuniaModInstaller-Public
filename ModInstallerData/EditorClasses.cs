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

using Avalonia.Media;
using System.Collections.Generic;

namespace ModInstallerData
{
    public class RewardEntry
    {
        public string ID { get; set; }

        public string Name { get; set; }

        public string NameHex { get; set; }

        public int Perks { get; set; }

        public int PerksDefault { get; set; }


        // Only FC5 stuff
        public int Money { get; set; }

        public int RP { get; set; }

        public int MoneyDefault { get; set; }

        public int RPDefault { get; set; }
        // ****


        // Only New Dawn stuff
        public int ItemSpring { get; set; }

        public int ItemTitanium { get; set; }

        public int ItemCarbonFiber { get; set; }

        public int ItemGear { get; set; }

        public int ItemCopper { get; set; }

        public int ItemComponents { get; set; }

        public int ItemCircuitBoard { get; set; }

        public int ItemDuctTape { get; set; }

        public int ItemEthanol { get; set; }

        public int ItemSpringDefault { get; set; }

        public int ItemTitaniumDefault { get; set; }

        public int ItemCarbonFiberDefault { get; set; }

        public int ItemGearDefault { get; set; }

        public int ItemCopperDefault { get; set; }

        public int ItemComponentsDefault { get; set; }

        public int ItemCircuitBoardDefault { get; set; }

        public int ItemDuctTapeDefault { get; set; }

        public int ItemEthanolDefault { get; set; }
        // ****


        public bool Visible { get; set; }

        public bool Edited { get; set; }
    }

    public class SavesEntry
    {
        public string Name { get; set; }

        public long Index { get; set; }

        public List<string> Files { set; get; }

        public List<string> Times { set; get; }

        public List<string> Sizes { set; get; }

        public List<string> IDs { set; get; }
    }

    public class SightEntry
    {
        public int ID { get; set; }

        public string ArchetypeFile { get; set; }

        public string FromDatFile { get; set; }

        public string Name { get; set; }

        public decimal ZoomFOV { get; set; }

        public decimal ZoomFOV2X { get; set; }

        public decimal ZoomNearFOV { get; set; }

        public decimal ZoomNearFOV2X { get; set; }

        public decimal HoldBreath { get; set; }

        public decimal CanSwitch { get; set; }

        public decimal LookSpeedMultiplierIronsight { get; set; }

        public decimal LookSpeedMultiplierIronsightMouse { get; set; }

        public decimal DefaultZoomFOV { get; set; }

        public decimal DefaultZoomFOV2X { get; set; }

        public decimal DefaultZoomNearFOV { get; set; }

        public decimal DefaultZoomNearFOV2X { get; set; }

        public decimal DefaultHoldBreath { get; set; }

        public decimal DefaultCanSwitch { get; set; }

        public decimal DefaultLookSpeedMultiplierIronsight { get; set; }

        public decimal DefaultLookSpeedMultiplierIronsightMouse { get; set; }

        public bool Edited { get; set; }
    }

    public class WeaponEntry
    {
        public string ID { get; set; }

        public string Name { get; set; }

        public decimal FireRate { get; set; }

        public int MagSize { get; set; }

        public int MagSizeExtended { get; set; }

        public decimal Damage { get; set; }

        public decimal DamageSpecial { get; set; }

        public decimal NearFOV { get; set; }

        public decimal UseBulletPhysic { get; set; }

        public decimal BulletSpeed { get; set; }

        public decimal BulletGravity { get; set; }

        public decimal BulletDropDistance { get; set; }

        public decimal FireRateDefault { get; set; }

        public int MagSizeDefault { get; set; }

        public int MagSizeExtendedDefault { get; set; }

        public decimal DamageDefault { get; set; }

        public decimal DamageSpecialDefault { get; set; }

        public decimal NearFOVDefault { get; set; }

        public decimal UseBulletPhysicDefault { get; set; }

        public decimal BulletSpeedDefault { get; set; }

        public decimal BulletGravityDefault { get; set; }

        public decimal BulletDropDistanceDefault { get; set; }

        public string MagSizeExtendedParent { get; set; }

        public bool Visible { get; set; }

        public bool Edited { get; set; }
    }

    class WeaponEditorNames
    {
        public static string GetWeaponName(string nomadPropertyName)
        {
            return nomadPropertyName.ToLowerInvariant() switch
            {
                "weaponproperties:fcx.rifles.sa-50._prst" => "SA-50 \"FREE STATE\"",
                "weaponproperties:fcx.launchers.m-79._prst" => "M-79 \"SHARK SHOOTER\"",
                "weaponproperties:fcx.rpg.rpg-7_modern._liveevent_shovel._liveevent_shovel_alt" => "Shovel Launcher \"Big Farma\"",
                "weaponproperties:fcx.rifles.ar-c._prst1" => "AR-C \"STARS 'N STRIPES\"",
                "weaponproperties:fcx.pistols.d50" => "D50",
                "weaponproperties:fcx.pistols.1911.extended._prst" => "1911 Extended \"Golden Aerie\"",
                "weaponproperties:fc3.1887" => "1887",
                "weaponproperties:fcx.rifles.bp2" => "BP-2",
                "weaponproperties:fcx.smgs.v45_acp" => "VECTOR.45 ACP",
                "weaponproperties:melee.onehanded.dlcv_bamboostick.dlcv_bamboostick_postlaunch" => "Bamboo stick",
                "weaponproperties:fcx.rifles.postlaunch_m16a1" => "M-16",
                "weaponproperties:fcx.rifles.postlaunch_svd" => "SVD",
                "weaponproperties:fcx.lmg.m60e4.dlcv_m60vn.postlaunch_m60-v" => "M60-V",
                "weaponproperties:fcx.smgs.mp5.mp5sd.mp5sd_live_01" => "MP5SD \"Hours of Darkness\"",
                "weaponproperties:melee.onehanded.dlcv_bamboostick" => "Bamboo stick (HoD)",
                "weaponproperties:fcx.rifles.postlaunch_m16a1._dlcv" => "M-16 (HoD)",
                "weaponproperties:fcx.rifles.postlaunch_svd._dlcv" => "SVD (HoD)",
                "weaponproperties:fcx.lmg.m60e4.dlcv_m60vn" => "M60-V (HoD)",
                "weaponproperties:fcx.lasers.dlc_mars_phaserpistol_basic.dlc_mars_phaserpistol_upgraded_a.dlc_mars_phaserpistol_a_postlaunch" => "TAZER SPAZER ANNIHILAZER",
                "weaponproperties:fcx.dlc_m.dlc_mars_blasterpistol_basic.dlc_mars_blasterpistol_upgraded_a.dlc_mars_blasterpistol_a_postlaunch" => "THE OBLITERATORRRR",
                "weaponproperties:fcx.dlc_m.dlc_mars_blasterpistol_basic.dlc_mars_blasterpistol_upgraded_b.dlc_mars_blasterpistol_b_postlaunch" => "NUT HUGGER",
                "weaponproperties:fcx.rifles.ak47.dlc_mars_blastershotgun_basic.dlc_mars_blastershotgun_upgraded_a.dlc_mars_blastershotgun_a_postlaunch" => "BULLDOZER",
                "weaponproperties:fcx.rifles.ak47.dlc_mars_blastershotgun_basic.dlc_mars_blastershotgun_upgraded_b.dlc_mars_blastershotgun_b_postlaunch" => "HELLFIRE",
                "weaponproperties:fcx.rifles.ak47.dlc_mars_blasterrifle_basic.dlc_mars_blasterrifle_upgraded_a.dlc_mars_blasterrifle_a_postlaunch" => "NERVE REAPER",
                "weaponproperties:fcx.rifles.ak47.dlc_mars_blasterrifle_basic.dlc_mars_blasterrifle_upgraded_b.dlc_mars_blasterrifle_b_postlaunch" => "GRAPE POPPER",
                "weaponproperties:fcx.lasers.dlc_mars_phaserpistol_basic.dlc_mars_phaserpistol_upgraded_a" => "TAZER SPAZER ANNIHILAZER (LoM)",
                "weaponproperties:fcx.dlc_m.dlc_mars_blasterpistol_basic.dlc_mars_blasterpistol_upgraded_a" => "THE OBLITERATORRRR (LoM)",
                "weaponproperties:fcx.dlc_m.dlc_mars_blasterpistol_basic.dlc_mars_blasterpistol_upgraded_b" => "NUT HUGGER (LoM)",
                "weaponproperties:fcx.rifles.ak47.dlc_mars_blastershotgun_basic.dlc_mars_blastershotgun_upgraded_a" => "BULLDOZER (LoM)",
                "weaponproperties:fcx.rifles.ak47.dlc_mars_blastershotgun_basic.dlc_mars_blastershotgun_upgraded_b" => "HELLFIRE (LoM)",
                "weaponproperties:fcx.rifles.ak47.dlc_mars_blasterrifle_basic.dlc_mars_blasterrifle_upgraded_a" => "NERVE REAPER (LoM)",
                "weaponproperties:fcx.rifles.ak47.dlc_mars_blasterrifle_basic.dlc_mars_blasterrifle_upgraded_b" => "GRAPE POPPER (LoM)",
                "weaponproperties:fcx.pistols.6p9" => "6P9",
                "weaponproperties:fcx.smgs.bz19" => "BZ19",
                "weaponproperties:melee.onehanded.shovel._zombie" => "SHOVEL OF THE DEAD",
                "weaponproperties:fcx.revolver44magnum.barrel_02_long._zombie" => "O’BANNON HAND CANNON",
                "weaponproperties:fcx.shotguns.spas-12._zombie" => "BOOM ON A STICK",
                "weaponproperties:fcx.smgs.bz19._zombie" => "BOYLE-ING POINT",
                "weaponproperties:fcx.rifles.ak47.ak47_modern._zombie" => "THE BRAINDEADER",
                "weaponproperties:fcx.rifles.bp2._zombie" => "THE DE-ANIMATOR",
                "weaponproperties:fcx.rifles.sa-50._zombie" => "ALL ROADS LEAD TO ROMERO",
                "weaponproperties:melee.onehanded.shovel" => "SHOVEL",
                "weaponproperties:melee.onehanded.pipe_01.pipe_02" => "SOCKET PIPE",
                "weaponproperties:melee.onehanded.pipe_01.pipe_03" => "BOLTED PIPE",
                "weaponproperties:melee.onehanded.baseballbat" => "BASEBALL BAT",
                "weaponproperties:melee.onehanded.baseballbat.baseballbat_aluminum" => "ALUMINIUM BAT",
                "weaponproperties:melee.onehanded.baseballbat.baseballbat_spiked" => "SPIKED BAT",
                "weaponproperties:melee.fist.brassknuckles" => "BRASS KNUCKLES",
                "weaponproperties:melee.onehanded.paddle._prst" => "WHACK!",
                "weaponproperties:melee.onehanded.shovel._prst" => "OPTIMISM",
                "weaponproperties:melee.onehanded.baseballbat.baseballbat_live_03" => "WISDOM",
                "weaponproperties:melee.onehanded.baseballbat.baseballbat_live_01" => "Tooth and Nail",
                "weaponproperties:fcx.pistols.1911" => "1911",
                "weaponproperties:fcx.revolver44magnum" => ".44 MAGNUM",
                "weaponproperties:fcx.autopistols.smg-11" => "SMG-11",
                "weaponproperties:fcx.pistols.p226" => "P226",
                "weaponproperties:fcx.autopistols.skorpion" => "SKORPION",
                "weaponproperties:fcx.revolver44magnum.barrel_01_long" => ".44 MAGNUM L",
                "weaponproperties:fcx.autopistols.a-99" => "A-99",
                "weaponproperties:fcx.revolver44magnum.barrel_02_long" => ".44 MAGNUM \"SIXER\"",
                "weaponproperties:fcx.shotguns.d2" => "D2",
                "weaponproperties:fcx.launchers.m-79" => "M-79",
                "weaponproperties:fcx.revolver44magnum.barrel_03_long" => ".44 MAGNUM \"CANNON\"",
                "weaponproperties:fcx.pistols.m9" => "M9",
                "weaponproperties:fcx.pistols.m9.m9_liveevent" => "M9 \"Red Flag\"",
                "weaponproperties:fcx.pistols.p08_classic" => "P08",
                "weaponproperties:fcx.pistols.p08_classic._liveevent" => "P08 \"PASTEL POWER\"",
                "weaponproperties:fcx.pistols.p08_classic.p08_extended" => "P08-L",
                "weaponproperties:fcx.pistols.d50.d50_liveevent" => "D50 \"Sovereign\"",
                "weaponproperties:fcx.pistols.1911._prst" => "1911 \"THE SHARK\"",
                "weaponproperties:fcx.pistols.1911._prst2" => "1911 \"TOASTER\"",
                "weaponproperties:fcx.pistols.1911.1911_ulc_doomsday" => "1911 \"Doomsday Prepper\"",
                "weaponproperties:fcx.pistols.p226._prst" => "P226 \"AMENDMENT 2\"",
                "weaponproperties:fcx.autopistols.skorpion._prst" => "Skorpion \"Big Spender\"",
                "weaponproperties:fcx.autopistols.a-99.a99_liveevent_02" => "A-99 \"OVERGROWTH\"",
                "weaponproperties:fcx.autopistols.a-99.a99_liveevent" => "A-99 \"BLOOD AND BONE\"",
                "weaponproperties:fcx.shotguns.d2.sineater" => "D2 \"Sin Eater\"",
                "weaponproperties:fcx.shotguns.d2.d2_ulc_outlaw" => "D2 \"Outlaw\"",
                "weaponproperties:fcx.shotguns.m133" => "M133",
                "weaponproperties:fcx.shotguns.m133.m133_modern" => "M133 M",
                "weaponproperties:fcx.shotguns.sbs" => "SBS",
                "weaponproperties:fcx.shotguns.spas-12" => "SPAS-12",
                "weaponproperties:fcx.shotguns.m133.m133_modern.m133_modern_barrelshort" => "M133 MS",
                "weaponproperties:fcx.shotguns.1887.1887_liveevent" => "1887 \"ARCADE WEST\"",
                "weaponproperties:fcx.shotguns.1887.1887_modern" => "1887-T",
                "weaponproperties:fcx.shotguns.m133._prst" => "M133 \"THE GRAND SLAM\"",
                "weaponproperties:fcx.shotguns.sbs._prst" => "SBS \"THE FARMHAND\"",
                "weaponproperties:fcx.shotguns.spas-12._prst" => "SPAS-12 \"FLAMEOUT\"",
                "weaponproperties:fcx.smgs.mp5" => "MP5",
                "weaponproperties:fcx.smgs.mp40" => "MP40",
                "weaponproperties:fcx.smgs.mp5.mp5sd" => "MP5SD",
                "weaponproperties:fcx.smgs.mp5.mp5k" => "MP5k",
                "weaponproperties:fcx.smgs.mp5.mp5k.mp5k_ulc_americanmuscle" => "MP5K \"American Muscle\"",
                "weaponproperties:fcx.smgs.v45_acp.v45_acp_liveevent" => "VECTOR.45 ACP \"4 Color Fun\"",
                "weaponproperties:fcx.smgs.mp34" => "MP34",
                "weaponproperties:fcx.smgs.mp34._liveevent" => "MP34 \"Rye & Sons\"",
                "weaponproperties:fcx.rifles.ar-c" => "AR-C",
                "weaponproperties:fcx.rifles.4570_barrellong" => "45/70",
                "weaponproperties:fcx.rifles.ms16_barrelshort.ms16_barrellong" => "MS16",
                "weaponproperties:fcx.rifles.4570_barrellong.4570-t_barrelshort" => "45/70-T",
                "weaponproperties:fcx.rifles.ms16_barrelshort" => "MS16 Trooper",
                "weaponproperties:fcx.rifles.ak47" => "AK-47",
                "weaponproperties:fcx.rifles.ak47.ak47_modern" => "AK-M",
                "weaponproperties:fcx.rifles.bp2.bp2_live_event" => "BP-2 \"Infinite fun\"",
                "weaponproperties:fcx.rifles.ar-c._prst2" => "AR-C \"THE SHARK\"",
                "weaponproperties:fcx.rifles.4570_barrellong._prst" => "45/70 \"FALL'S GHOST\"",
                "weaponproperties:fcx.rifles.ak47.ak47_modern.ak47_modern_s._prst" => "AK-MS \"The Whitetailer\"",
                "weaponproperties:fcx.rifles.ak47.ak47_modern.ak47_modern_s_nostock" => "AK-MS \"Warrior\"",
                "weaponproperties:fcx.rifles.ar-cl" => "AR-CL",
                "weaponproperties:fcx.rifles.308carbine" => "308 CARBINE",
                "weaponproperties:fcx.rifles.mbp50" => "MBP .50",
                "weaponproperties:fcx.rifles.sa-50" => "SA-50",
                "weaponproperties:fcx.rifles.ar-cl._prst" => "AR-CL \"SHARKBITE\"",
                "weaponproperties:fcx.rifles.308carbine._prst" => "308 Carbine \"OLD FLAME\"",
                "weaponproperties:fcx.rifles.mbp50.mbp50_blood_dragon" => "MBP .50 \"BLOOD & DRAGON\"",
                //"weaponproperties:fcx.rifles.mbp50" => "JACOB'S RIFLE",
                "weaponproperties:fcx.rifles.mbp50.mbp50_ulc_damascus" => "MBP .50 Gold & Steel",
                "weaponproperties:fcx.lmg.m60e4" => "M60",
                "weaponproperties:fcx.lmg.m249" => "M249",
                "weaponproperties:fcx.bows.compound_bow" => "COMPOUND BOW",
                "weaponproperties:fcx.bows.slingshot" => "SLINGSHOT",
                "weaponproperties:fcx.bows.recurvebow" => "RECURVE BOW",
                "weaponproperties:fcx.rpg.rpg-7_modern" => "RPG-7",
                "weaponproperties:fcx.rpg.rat4" => "RAT4",
                "weaponproperties:fcx.flamethrower" => "FLAMETHROWER",
                "weaponproperties:fcx.magnopulzer" => "MAGNOPULSER",
                "weaponproperties:fcx.fishingrod" => "BASIC FISHING ROD",
                "weaponproperties:fcx.fishingrod.thenatural" => "NATURAL FISHING ROD",
                "weaponproperties:fcx.fishingrod.wonderboy" => "WONDERBOY FISHING ROD",
                "weaponproperties:fcx.fishingrod.oldbetsy" => "OLD BETSY FISHING ROD",
                "weaponproperties:fcx.lmg.m249._prst" => "M249 \"Militia\"",
                "weaponproperties:fcx.lmg.mg42" => "MG42",
                "weaponproperties:fcx.lmg.mg42.mg42_liveevent" => "MG42 \"BUZZKILL\"",
                "weaponproperties:fcx.rpg.rpg-7_modern._liveevent_shovel" => "SHOVEL LAUNCHER",
                "weaponproperties:fcx.flamethrower._prst" => "FLAMES ON FLAMES",
                "weaponproperties:fcx.flamethrower.flamethrower_liveevent_alt" => "Flamethrower \"Cleansing Fire\"",
                "weaponproperties:fcx.flamethrower.flamethrower_liveevent_alt.flamethrower_rainbow" => "FLAMETHROWER \"NEON SPARKLE\"",
                "weaponproperties:fcx.flamethrower.flamethrower_liveevent" => "Flamethrower \"Flamebearer\"",
                "weaponproperties:fc3.p416" => "P416",
                "weaponproperties:fc3.p416.p416_npc" => "P416 NPC",
                "weaponproperties:fc3.p416.bushman" => "BUSHMAN",
                "weaponproperties:fcx.autopistols.zpostlaunch_ajm9" => "A.J.M.9",

                "weaponproperties:melee.onehanded.01_common_baseballbat" => "Old Wood Bat",
                "weaponproperties:fcx.pistols.01_common_1911" => "Rusty 1911",
                "weaponproperties:fcx.revolver44magnum.01_common_magnum" => "Rusty .44 MAGNUM",
                "weaponproperties:fcx.autopistols.01_common_smg-11" => "Rusty SMG-11",
                "weaponproperties:fcx.smgs.01_common_mp5" => "Rusty MP5",
                "weaponproperties:fcx.shotguns.01_common_m133" => "Rusty M133",
                "weaponproperties:fcx.rifles.ar-c.01_common_ar-c" => "Rusty AR-C",
                "weaponproperties:fcx.rifles.01_common_svd" => "Rusty SVD",
                "weaponproperties:fcx.lmg.01_common_m60e4" => "Rusty M60",
                "weaponproperties:fcx.bows.04_epic_recurvebow.01_common_primitivebow" => "Treebranch Bow",
                "weaponproperties:fcx.rpg.01_common_rpg-7" => "Rusty RPG-7",
                "weaponproperties:fcx.flamethrower.01_common_flamethrower" => "Rusty Flamethrower",
                "weaponproperties:fcx.disclauncher.01_common_sawlauncher_v0" => "Saw Launcher V.0",
                "weaponproperties:melee.onehanded.pipe.03_rare_pipe_03" => "Makeshift Bolted Pipe",
                "weaponproperties:melee.onehanded.05_legendary_shovel.06_rare_shovel_ulc" => "\"Optimism\" Shovel",
                "weaponproperties:fcx.pistols.03_rare_m9" => "Makeshift M9",
                "weaponproperties:fcx.pistols.03_rare_p226" => "Makeshift P226",
                "weaponproperties:fcx.smgs.03_rare_mp34" => "Makeshift MP34",
                "weaponproperties:fcx.smgs.03_rare_mp40" => "Makeshift MP40",
                "weaponproperties:fcx.smgs.04_epic_v45_acp.06_prestige_v45_acp_prestige" => "\"Space Force\" VECTOR.45 ACP",
                "weaponproperties:fcx.shotguns.01_common_m133.zzcut_uncommon_m133_modern.03_rare_m133_modern_barrelshort" => "Makeshift M133 MS",
                "weaponproperties:fcx.shotguns.05_legendary_d2.06_epic_d2_ulc" => "\"Sin Eater\" D2",
                "weaponproperties:fcx.shotguns.03_rare_sbs" => "Makeshift SBS",
                "weaponproperties:fcx.rifles.4570_barrellong.03_rare_4570-t_barrellong" => "Makeshift 45/70-T",
                "weaponproperties:fcx.rifles.ak47.03_rare_ak47classic" => "Makeshift AK-47",
                "weaponproperties:fcx.rifles.03_rare_308carbine" => "Makeshift 308 CARBINE",
                "weaponproperties:fcx.lmg.01_common_m60e4.03_rare_m60vn" => "Makeshift M60",
                "weaponproperties:fcx.rpg.03_rare_rat4_v1" => "Makeshift RAT4",
                "weaponproperties:fcx.bows.04_epic_recurvebow.01_common_primitivebow.03_rare_primitivebowv2" => "Chosen Bow",
                "weaponproperties:fcx.bows.03_rare_slingshot" => "Makeshift Slingshot",
                "weaponproperties:fcx.disclauncher.03_rare_sawlauncher_v1" => "Saw Launcher V.1",
                "weaponproperties:melee.onehanded.pipe.04_epic_pipe_02" => "Optimized Socket Pipe",
                "weaponproperties:melee.onehanded.01_common_baseballbat.04_epic_baseballbat_aluminum" => "Optimized Steel Bat",
                "weaponproperties:fcx.autopistols.04_epic_ajm9" => "Optimized A.J.M.9",
                "weaponproperties:fcx.autopistols.04_epic_skorpion" => "Optimized SKORPION",
                "weaponproperties:fcx.revolver44magnum.barrel_03_long.06_rare_44mag_ulc" => "\"Guerilla-Gear\" .44 MAGNUM",
                "weaponproperties:fcx.smgs.04_epic_v45_acp" => "Optimized VECTOR.45 ACP",
                "weaponproperties:fcx.smgs.01_common_mp5.04_epic_mp5sd" => "Optimized MP5SD",
                "weaponproperties:fcx.shotguns.04_epic_1887" => "Optimized 1887",
                "weaponproperties:fcx.rifles.04_epic_ms16_barrelshort" => "Optimized MS16",
                "weaponproperties:fcx.rifles.ak47.ak47_modern.04_epic_ak47_modern_s_nostock" => "Optimized AKMS",
                "weaponproperties:fcx.rifles.04_epic_mbp50" => "Optimized MBP .50",
                "weaponproperties:fcx.lmg.04_epic_m249" => "\"Gardener's Fury\" M249",
                "weaponproperties:fcx.lmg.04_epic_m249.06_prestige_m249_prst" => "\"Graffiti\" M249",
                "weaponproperties:fcx.rpg.03_rare_rat4_v1.04_epic_rat4_v2" => "Optimized RAT4",
                "weaponproperties:fcx.bows.04_epic_recurvebow" => "Optimized Recurve Bow",
                "weaponproperties:fcx.flamethrower.01_common_flamethrower.04_epic_flamethrower" => "Optimized Flamethrower",
                "weaponproperties:fcx.disclauncher.04_epic_sawlauncher_v2" => "Saw Launcher V.2",
                "weaponproperties:melee.onehanded.01_common_baseballbat.05_legendary_baseballbat_spiked" => "\"Punk\" Bat",
                "weaponproperties:melee.onehanded.05_legendary_shovel" => "\"Nailed It\" Shovel",
                "weaponproperties:melee.onehanded.05_legendary_shovel.06_prestige_shovel_prst" => "\"Reality\" Shovel",
                "weaponproperties:fcx.pistols.05_legendary_p08_classic" => "\"It's A Tarp\" P08",
                "weaponproperties:fcx.pistols.05_legendary_d50" => "\"DIY\" D50",
                "weaponproperties:fcx.autopistols.04_epic_ajm9.06_prestige_ajm9_prst" => "\"Blood Dragon\" A.J.M.9",
                "weaponproperties:fcx.autopistols.04_epic_ajm9.06_rare_ajm9_ulc" => "\"Blood Dragon\" A.J.M.9",
                "weaponproperties:fcx.autopistols.05_legendary_a-99" => "\"X-MAS TAPE\" A-99",
                "weaponproperties:fcx.smgs.05_legendary_bz19" => "\"Belt It Out\" BZ19",
                "weaponproperties:fcx.shotguns.05_legendary_spas-12" => "\"Spraypaint And Pray\" SPAS-12",
                "weaponproperties:fcx.shotguns.05_legendary_d2" => "\"Such A Boar\" D2",
                "weaponproperties:fcx.shotguns.05_legendary_d2.06_prestige_d2_prst" => "\"Blissful Agony\" D2",
                "weaponproperties:fcx.rifles.ar-c.01_common_ar-c.05_legendary_ar-c" => "\"Rock-Paper-Scissors\" AR-C",
                "weaponproperties:fcx.rifles.05_legendary_bp2" => "\"The Works\" BP-2",
                "weaponproperties:fcx.rifles.05_legendary_m16a1" => "\"Giant Tool\" M-16",
                "weaponproperties:fcx.rifles.ak47.ak47_modern.04_epic_ak47_modern_s_nostock.06_prestige_ak47_modern_s_nostock_prst" => "\"Radiation-Pink\" AK-MS",
                "weaponproperties:fcx.rifles.05_legendary_sa-50" => "\"Length Of Pipe\" SA-50",
                "weaponproperties:fcx.rifles.05_legendary_sa-50.06_prestige_sa-50_prst" => "\"Space Force\" SA-50",
                "weaponproperties:fcx.rifles.04_epic_mbp50.06_prestige_mbp50_prst" => "\"Guerilla-Gear\" MBP .50",
                "weaponproperties:fcx.lmg.05_legendary_mg42" => "\"Blunderbuss\" MG42",
                "weaponproperties:fcx.launchers.05_legendary_m-79" => "\"Bison Burger\" M-79",
                "weaponproperties:fcx.launchers.05_legendary_m-79.06_prestige_m-79_prst" => "\"Color Spray\" M-79",
                "weaponproperties:fcx.bows.05_legendary_compound_bow" => "\"Lucky Shot\" Compound Bow",
                "weaponproperties:fcx.bows.04_epic_recurvebow.06_prestige_recurvebow_prst" => "\"Blood Dragon\" Recurve Bow",
                "weaponproperties:fcx.flamethrower.01_common_flamethrower.04_epic_flamethrower.05_legendary_flamethrower" => "\"Weedkiller\" Flamethrower",
                "weaponproperties:fcx.flamethrower.01_common_flamethrower.04_epic_flamethrower.05_legendary_flamethrower.06_prestige_flamethrower_prst" => "\"Unicorn\" Flamethrower",
                "weaponproperties:fcx.disclauncher.05_legendary_sawlauncher_v3" => "\"Bear With Me\" Saw Launcher V.3",
                "weaponproperties:fcx.disclauncher.05_legendary_sawlauncher_vt" => "Saw Launcher V.T",
                _ => nomadPropertyName,
            };
        }
    }
}
