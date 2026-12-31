/*
 * Far Cry Mod Installer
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
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using ModInstallerDataCore;
using System;
using System.Globalization;
using System.Threading;
using System.Xml.Linq;

namespace FCModInstaller
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        //public static GameType SystemFailureWnd = GameType.Invalid;

        public App()
        {
            //AppDomain currentDomain = AppDomain.CurrentDomain;
            //currentDomain.UnhandledException += new UnhandledExceptionEventHandler(OnDispatcherUnhandledException);
            //Current.ShutdownMode = ShutdownMode.OnLastWindowClose;

            Animation.RegisterCustomAnimator<IImage, IImageAnimator>();
        }

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.Startup += OnStartup;
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void OnStartup(object? s, ControlledApplicationLifetimeStartupEventArgs e)
        {
            Logging.Write("");
            Logging.Write("*****************************************************************");
            Logging.Write("Far Cry Mod Installer");
            Logging.Write("  Starting new instance of Mod Installer...");
            Logging.Write("  Current version: " + CoreClass.version);
            Logging.Write("*****************************************************************");

            Arguments args = new(Environment.GetCommandLineArgs());
            
            if (args["game"] != null)
            {
                SelectMI.Run(args["game"].GameTypeFromString());
            }
            else
            {
                Logging.Write("Displaying startup window...");
                var wnd = new StartupWnd(args);
#if LINUXBUILD
                wnd.SystemDecorations = SystemDecorations.BorderOnly;
#endif
                wnd.IsSaves = args["saves"] == "true";
                wnd.Show();
            }
        }

        /*void OnDispatcherUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Logging.Write(((Exception)e.ExceptionObject).ToString());

            /*if (SystemFailureWnd == GameType.FarCry2)
            {
                FC2ModInstaller.SystemFailure systemFailure = new();
                systemFailure.SetDesc(e.Exception.Message);
                systemFailure.ShowDialog();
            }*/
            /*if (SystemFailureWnd == GameType.FarCry3)
            {
                FC3ModInstaller.SystemFailure systemFailure = new();
                systemFailure.SetDesc(e.Exception.Message);
                systemFailure.ShowDialog();
            }
            else if (SystemFailureWnd == GameType.FarCry4)
            {
                FC4ModInstaller.SystemFailure systemFailure = new();
                systemFailure.SetDesc(e.Exception.Message);
                systemFailure.ShowDialog();
            }
            else if (SystemFailureWnd == GameType.FarCryPrimal)
            {
                FCPModInstaller.SystemFailure systemFailure = new();
                systemFailure.SetDesc(e.Exception.Message);
                systemFailure.ShowDialog();
            }
            else if (SystemFailureWnd == GameType.FarCry5)
            {
                FC5ModInstaller.SystemFailure systemFailure = new();
                systemFailure.SetDesc(e.Exception.Message);
                systemFailure.ShowDialog();
            }
            else if (SystemFailureWnd == GameType.FarCryNewDawn)
            {
                FCNDModInstaller.SystemFailure systemFailure = new();
                systemFailure.SetDesc(e.Exception.Message);
                systemFailure.ShowDialog();
            }
            else if(SystemFailureWnd == GameType.FarCry6)
            {
                FC6ModInstaller.SystemFailure systemFailure = new();
                systemFailure.SetDesc(e.Exception.Message);
                systemFailure.ShowDialog();
            }
            else
            {
                MessageBoxManager.GetMessageBoxStandard(DefaultAppName, "Runtime error!\n\nAn unhandled exception occurred: " + ((Exception)e.ExceptionObject).ToString() + "\n\nPlease contact author of Mod Installer.", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error).ShowAsync();
            }
            */

            //MessageBox.Show("Runtime error!\n\nAn unhandled exception occurred: " + e.Exception.Message + "\n\nPlease contact author of Mod Installer.", "Mod Installer", MessageBoxButton.OK, MessageBoxImage.Error);
            //Process.GetCurrentProcess().Kill();
            //e.Handled = true;
        //}
    }

    public class MenuButton : Button
    {
        public static readonly StyledProperty<IImage> ImageBackgroundProperty = AvaloniaProperty.Register<MenuButton, IImage>(nameof(ImageBackground), null);
        public static readonly StyledProperty<IImage> ImageLogoProperty = AvaloniaProperty.Register<MenuButton, IImage>(nameof(ImageLogo), null);
        public static readonly StyledProperty<int> ImageLogoHeightProperty = AvaloniaProperty.Register<MenuButton, int>(nameof(ImageLogoHeight), 0);
        public static readonly StyledProperty<string> NotAvailTxtProperty = AvaloniaProperty.Register<MenuButton, string>(nameof(NotAvailTxt), "Not yet available");

        public IImage ImageBackground
        {
            set { SetValue(ImageBackgroundProperty, value); }
            get { return (IImage)GetValue(ImageBackgroundProperty); }
        }

        public IImage ImageLogo
        {
            set { SetValue(ImageLogoProperty, value); }
            get { return (IImage)GetValue(ImageLogoProperty); }
        }

        public int ImageLogoHeight
        {
            set { SetValue(ImageLogoHeightProperty, value); }
            get { return (int)GetValue(ImageLogoHeightProperty); }
        }

        public string NotAvailTxt
        {
            set { SetValue(NotAvailTxtProperty, value); }
            get { return (string)GetValue(NotAvailTxtProperty); }
        }
    }

    public class NavButton : Button
    {
        public static readonly StyledProperty<IImage> ImageProperty = AvaloniaProperty.Register<NavButton, IImage>(nameof(Image), null);
        public static readonly StyledProperty<IImage> ImageMaskProperty = AvaloniaProperty.Register<NavButton, IImage>(nameof(ImageMask), null);

        public IImage Image
        {
            set { SetValue(ImageProperty, value); }
            get { return (IImage)GetValue(ImageProperty); }
        }

        public IImage ImageMask
        {
            set { SetValue(ImageMaskProperty, value); }
            get { return (IImage)GetValue(ImageMaskProperty); }
        }
    }

    public partial class CircularProgressBar : ProgressBar
    {
        public CircularProgressBar()
        {
            this.ValueChanged += CircularProgressBar_ValueChanged;
        }

        void CircularProgressBar_ValueChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            CircularProgressBar bar = sender as CircularProgressBar;
            double currentAngle = bar.Angle;
            double targetAngle = e.NewValue / bar.Maximum * 359.999;

            //DoubleAnimation anim = new DoubleAnimation(currentAngle, targetAngle, TimeSpan.FromMilliseconds(100));
            //bar.BeginAnimation(CircularProgressBar.AngleProperty, anim, HandoffBehavior.SnapshotAndReplace);

            bar.Angle = targetAngle;
        }

        public double Angle
        {
            get { return (double)GetValue(AngleProperty); }
            set { SetValue(AngleProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Angle.  This enables animation, styling, binding, etc...
        public static readonly StyledProperty<double> AngleProperty =
            AvaloniaProperty.Register<CircularProgressBar, double>(nameof(Angle), 0);

        public double StrokeThickness
        {
            get { return (double)GetValue(StrokeThicknessProperty); }
            set { SetValue(StrokeThicknessProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StrokeThickness.  This enables animation, styling, binding, etc...
        public static readonly StyledProperty<double> StrokeThicknessProperty =
            AvaloniaProperty.Register<CircularProgressBar, double>(nameof(Angle), 10);
    }
    
    public class MITextBox : TextBox
    {
        public MITextBox()
        {
            this.TextChanged += MITextBox_TextChanged;
        }

		private void MITextBox_TextChanged(object? sender, TextChangedEventArgs e)
		{
            PseudoClasses.Set(":hastext", Text != "");
		}
    }

    public class MITextBlock : TextBlock
    {
        public static readonly StyledProperty<string> SpaceTextProperty
            = AvaloniaProperty.Register<MITextBlock, string>(nameof(SpaceText), "");

        public static readonly StyledProperty<string> CapitalTextProperty
            = AvaloniaProperty.Register<MITextBlock, string>(nameof(CapitalText), "");

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == SpaceTextProperty)
            {
                TextBlock muc = (TextBlock)change.Sender;
                if (change.NewValue != null)
                {
                    string text = change.NewValue.ToString();
                    char[] chars = text.ToCharArray();
                    string outStr = "";

                    foreach (char ch in chars)
                    {
                        if (ch == ' ')
                            outStr += "  ";
                        else
                        {
                            if (outStr != "") outStr += " ";
                            outStr += char.ToUpper(ch, CultureInfo.InvariantCulture);
                        }
                    }

                    muc.Text = outStr;
                }
                else
                {
                    muc.Text = "N/A";
                }
            }

            if (change.Property == CapitalTextProperty)
            {
                TextBlock muc = (TextBlock)change.Sender;
                if (change.NewValue != null)
                {
                    string text = change.NewValue.ToString();
                    muc.Text = Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(text.ToLower());
                }
                else
                {
                    muc.Text = "N/A";
                }
            }
        }
        
        public string SpaceText
        {
            get { return (string)GetValue(SpaceTextProperty); }
            set { SetValue(SpaceTextProperty, value); }
        }

        public string CapitalText
        {
            get { return (string)GetValue(CapitalTextProperty); }
            set { SetValue(CapitalTextProperty, value); }
        }
    }

    public class CustomGrid : Grid
    {
        public static readonly StyledProperty<SolidColorBrush> ControlMainColorProperty
            = AvaloniaProperty.Register<CustomGrid, SolidColorBrush>(nameof(ControlMainColor), new SolidColorBrush(Colors.White));

        public static readonly StyledProperty<SolidColorBrush> ControlSecColorProperty
            = AvaloniaProperty.Register<CustomGrid, SolidColorBrush>(nameof(ControlSecColor), new SolidColorBrush(Colors.White));

        public SolidColorBrush ControlMainColor
        {
            get { return (SolidColorBrush)GetValue(ControlMainColorProperty); }
            set { SetValue(ControlMainColorProperty, value); }
        }

        public SolidColorBrush ControlSecColor
        {
            get { return (SolidColorBrush)GetValue(ControlSecColorProperty); }
            set { SetValue(ControlSecColorProperty, value); }
        }
    }

    public class BindableStyleClasses : AvaloniaObject
    {
        static BindableStyleClasses()
        {
            //ClassesProperty.Changed.Subscribe(x => HandleClassesChanged(x.Sender, x.NewValue.GetValueOrDefault<string>()));
            ClassesProperty.Changed.AddClassHandler<AvaloniaObject>(OnClassesPropertyChanged);
        }

        public static readonly AttachedProperty<string> ClassesProperty = AvaloniaProperty.RegisterAttached<BindableStyleClasses, StyledElement, string>(
            "Classes", default(string), false, BindingMode.OneTime);

        /*private static void HandleClassesChanged(AvaloniaObject element, string? classes)
        {
            if (element is StyledElement styled)
            {
                styled.Classes.Clear();
                styled.Classes.Add(classes);
            }
        }*/

        private static void OnClassesPropertyChanged(AvaloniaObject obj, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == ClassesProperty)
            {
                if (obj is StyledElement styled)
                {
                    styled.Classes.Clear();
                    styled.Classes.Add(e.NewValue.ToString());
                }
            }
        }

        public static void SetClasses(AvaloniaObject element, string commandValue)
        {
            element.SetValue(ClassesProperty, commandValue);
        }


        public static string GetClasses(AvaloniaObject element)
        {
            return element.GetValue(ClassesProperty);
        }
    }

    internal class IImageAnimator : InterpolatingAnimator<IImage>
    {
        public override IImage Interpolate(double progress, IImage oldValue, IImage newValue)
        {
            if (progress >= 1d)
                return newValue;
            if (progress >= 0)
                return oldValue;
            return oldValue;
        }
    }
}
