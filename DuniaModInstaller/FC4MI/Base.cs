/*
 * Far Cry 4 Mod Installer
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

using Avalonia;
using Avalonia.Data.Converters;
using System;

namespace FC4ModInstaller
{
    public class MarqueeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            double val = System.Convert.ToDouble(value);
            return (val < 510 ? 0 : -val + 490);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return -(System.Convert.ToDouble(value));
        }
    }

    public class AAAConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            Rect val = (Rect)value;

            if (parameter == "0") return new Point(val.X, val.Y);
            if (parameter == "00") return new Point(val.X, val.Y + 5);
            if (parameter == "1") return new Point(val.Width, val.Y);
            if (parameter == "11") return new Point(val.Width, val.Y + 5);
            if (parameter == "2") return new Point(val.Width, val.Height);
            if (parameter == "22") return new Point(val.Width, val.Height - 5);
            if (parameter == "3") return new Point(val.X, val.Height);
            if (parameter == "33") return new Point(val.X, val.Height - 5);

            return new Point(val.Width, val.Height);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /*public static class ExtensionMethods
    {
        public static double Remap(this double from, double fromMin, double fromMax, double toMin, double toMax)
        {
            var fromAbs = from - fromMin;
            var fromMaxAbs = fromMax - fromMin;

            var normal = fromAbs / fromMaxAbs;

            var toMaxAbs = toMax - toMin;
            var toAbs = toMaxAbs * normal;

            var to = toAbs + toMin;

            return to;
        }

        public static double SlowDown(this double source, double min, double max)
        {
            /*double minMaxMiddle = (max + min) / 2;

            double r1 = source.Remap(min, max, 0, Math.PI);
            double a = 0;


            a = Math.Abs((r1 % Math.PI) - Math.PI / 2) * (Math.Sin(r1) * 2);

            double b = a.Remap(0, Math.PI, 0, 0.125);

            double newv = 0;

            if (source < minMaxMiddle)
                newv = source + b;
            else
                newv = source - b;*

            double minMaxMiddle = (max + min) / 2;

            double r1 = source.Remap(min, max, 0, Math.PI);
            double a = 0;


            a = Math.Abs((r1 % Math.PI) - Math.PI / 2) * (Math.Sin(r1)*1.75);

            double b = a.Remap(0, Math.PI, 0, minMaxMiddle - min);

            double newv = 0;

            if (source < minMaxMiddle)
                newv = source + b;
            else
                newv = source - b;

            return newv;
        }
    }

    public class EasingDialog : Easing
    {
        public override double Ease(double progress)
        {
                /*double r1 = progress.Remap(0.25, 0.5, 0, Math.PI);
                double a = 0;


                a = Math.Cos(r1);

                bool neg = a < 0;

                a = Math.Abs(a);

                double b = a.Remap(0, 1, 0, 0.125);

                if (neg) b *= -1;

                return progress + b;*/



                /*double r1 = progress.Remap(0.25, 0.5, 0, 0.25);
                double a = 0;


                a = 0.25 - Math.Abs((r1 % 0.25) - 0.125);

                double b = a.Remap(0, 0.25, 0.25, 0.5);

                return progress + a;*/




                /*double r1 = progress.Remap(0.25, 0.5, 0, Math.PI);
                double a = 0;


                a = Math.Abs((r1 % Math.PI) - Math.PI / 2) * (Math.Sin(r1) * 1.2);

                double b = a.Remap(0, Math.PI, 0, 0.125);

                double newv = 0;

                if (progress < 0.375)
                    newv = progress + b;
                else
                    newv = progress - b;


                return newv;*

            if (progress >= 0 && progress < 0.1)
            {
                return progress.SlowDown(0, 0.1);
            }
            else
            if (progress >= 0.1 && progress < 0.5)
            {
                return progress.SlowDown(0.1, 0.5);
            }
            else
            if (progress >= 0.5 && progress < 0.6)
            {
                return progress.SlowDown(0.5, 0.6);
            }
            else
            if (progress >= 0.6 && progress < 1)
            {
                return progress.SlowDown(0.6, 1);
            }
            else
                return progress;
        }
    }*/
}
