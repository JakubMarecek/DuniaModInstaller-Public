/*
 * Far Cry 5 Mod Installer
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

using DuniaModInstaller;

namespace FC5ModInstaller
{
    /// <summary>
    /// Interakční logika pro MainWindow.xaml
    /// </summary>
    public partial class MainWindow : ModInstallerWindowBase
    {
        public MainWindow()
        {
            InitializeComponent();

            CurrentGame = ModInstallerDataCore.GameType.FarCry5;

            base.dialog_header = dialog_header;
            base.button_ok = button_ok;
            base.button_nok = button_nok;
            base.button_cancel = button_cancel;
            base.dialog_input = dialog_input;
            base.dialog_desc = dialog_desc;
            base.animGrid = animGrid;
            base.progressBar = progressBar;
            base.loadingPic1 = loadingPic1;

            base.firstRunControls = firstRunControls;
            base.ic = ic;
            base.packageDescription = packageDescription;
            base.headerPictureViewer = headerPictureViewer;
            base.headerPictureViewerBg = headerPictureViewerBg;
            base.packageOptionScrollView = packageOptionScrollView;
            base.packageOptionHeader = packageOptionHeader;
            base.SavesButton = SavesButton;
            base.button_scripts = button_scripts;
            base.button_conflicting = button_conflicting;
            base.button_pack = button_pack;
            base.UpdateButton = UpdateButton;
            base.langEntryHeader = langEntryHeader;
            base.versionText = versionText;
            base.backgroundImage = backgroundImage;
            base.button_restore = button_restore;
            base.button_run = button_run;
            base.button_run2 = button_run2;
            base.minimizeButton = minimizeButton;
            base.noPkgsText = noPkgsText;
            base.internalOptionsList = internalOptionsList;
            base.mainControls = mainControls;
            base.mainControlsMain = mainControlsMain;
            base.fric_langs = fric_langs;
            base.fric_settings = fric_settings;
            base.fi_settings_header = fi_settings_header;
            base.wic = wic;
            base.snow = snow;
            base.search_input = search_input;
            base.script_search_input = script_search_input;
            base.button_editor = button_editor;
            base.button_wesave = button_wesave;
            base.button_wedelete = button_wedelete;
            base.langEntryLastSave = langEntryLastSave;
            base.button_sadd = button_sadd;
            base.button_sdel = button_sdel;
            base.button_sren = button_sren;
            base.button_ip_apply = button_ip_apply;
            base.buttonEditor2 = buttonEditor2;
            base.buttonEditorBack = buttonEditorBack;
            base.langEntrySelEditor = langEntrySelEditor;
            base.weaponsListSearch = weaponsListSearch;
            base.noPkgsTextC1 = noPkgsTextC1;
            base.noPkgsTextC2 = noPkgsTextC2;
            base.button_wclose = button_wclose;
            base.closeButton2 = closeButton2;
            base.mainControlsInstalledPkgs = mainControlsInstalledPkgs;
            base.button_ipclose = button_ipclose;
            base.button_weclose = button_weclose;
            base.closeButton = closeButton;
            base.button_fi_continue = button_fi_continue;
            base.wikiControls = wikiControls;
            base.mainGrid = mainGrid;
            base.packageInstallText = packageInstallText;
            base.savesControls = savesControls;
            base.savesList = savesList;
            base.lastSave = lastSave;
            base.profilePath = profilePath;
            base.expandButton = expandButton;
            base.ExpandMenu = ExpandMenu;
            base.selectEditorControls = selectEditorControls;
            base.weaponsEditorControls = weaponsEditorControls;
            base.weaponsList = weaponsList;
            base.editorListColumnDesc = editorListColumnDesc;
            base.scriptsControls = scriptsControls;
            base.rewardsList = rewardsList;
            base.rewardEditorControls = rewardEditorControls;
            base.sightsList = sightsList;
            base.sightsEditorControls = sightsEditorControls;
            base.rewardsListSearch = rewardsListSearch;

            base.buttonEditor1 = buttonEditor1;
            base.button_resave = button_resave;
            base.button_redelete = button_redelete;
            
            base.buttonEditor3 = buttonEditor3;
            base.button_sesave = button_sesave;
            base.button_sedelete = button_sedelete;

            base.loadingPic2 = loadingPic2;
            base.loadingPic3 = loadingPic3;
        }
    }
}
