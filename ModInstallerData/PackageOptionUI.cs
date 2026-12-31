using Avalonia.Controls;
using System.Collections.Generic;

namespace ModInstallerData
{
    public class PackageOptionUI
    {
        public List<ContentControl> PackageOptions { get; }

        public List<StackPanel> PackageOptionPanels { get; }

        public List<TextBlock> PackageOptionNames { get; }

        public List<TextBlock> PackageOptionSelecteds { get; }

        public PackageOptionUI()
        {
            PackageOptions = new();
            PackageOptionPanels = new();
            PackageOptionNames = new();
            PackageOptionSelecteds = new();
        }

        public void Add(ContentControl packageOption, StackPanel packageOptionPanel, TextBlock packageOptionName, TextBlock packageOptionSelected)
        {
            PackageOptions.Add(packageOption);
            PackageOptionPanels.Add(packageOptionPanel);
            PackageOptionNames.Add(packageOptionName);
            PackageOptionSelecteds.Add(packageOptionSelected);
        }
    }

}
