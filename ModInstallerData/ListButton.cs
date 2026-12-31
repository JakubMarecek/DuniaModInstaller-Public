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

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ModInstallerData
{
    public class ListButton : INotifyPropertyChanged
    {
        public string ButtonContent { get; set; }

        public string ButtonID { get; set; }

        public double StlCompleted { get; set; }

        public double StlDisabled { get; set; }

        public int ButtonState
        {
            set
            {
                if (value == 0)
                {
                    StlCompleted = 0;
                    StlDisabled = 0;
                }
                if (value == 1)
                {
                    StlCompleted = 1;
                    StlDisabled = 0;
                }
                if (value == 2)
                {
                    StlCompleted = 0;
                    StlDisabled = 1;
                }
                OnPropertyChanged("StlCompleted");
                OnPropertyChanged("StlDisabled");
            }
        }

        public string ButtonStyle { get; set; }

        public bool ButtonIsCollapsed { get; set; }
        
        public string ButtonOtherData { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
