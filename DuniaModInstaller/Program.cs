using Avalonia;
using ModInstallerDataCore;
using System;
using System.Linq;

namespace FCModInstaller;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        //ModInstallerData.DiscordOwnRPC.Connect();

        Helpers.VerifyStruct(false);

        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            Logging.Write(ex.ToString());
            Logging.WriteException(ex.ToString());

            // run
            if (!Environment.GetCommandLineArgs().Contains("-exception"))
            {
                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                proc.StartInfo.FileName = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;
                proc.StartInfo.Arguments = "-exception -exceptionlogfile=" + Logging.logName;
                proc.Start();
            }
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect().UseSkia()
            .LogToTrace();
}
