using Gibbed.IO;
using ModInstallerDataCore;
using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;

namespace ModInstallerData
{
    public class DiscordOwnRPC
    {
        private const string PIPE_NAME = @"discord-ipc-{0}";
        private static readonly int MAX_SIZE = 16 * 1024;
        private static int processID = 0;
        private const string logPrefix = "Discord-RPC: ";

        private static Thread thread;
        private static NamedPipeClientStream _stream;
        private static byte[] _buffer = new byte[MAX_SIZE];
        private static int nonce = 0;
        private static string timestamp = "";
        private static bool end = false;
        private static string imageName = "";
        private static string largeText = "";
        private static string detailsName = "";
        private static string stateName = "";

        public static void Connect(GameType gameType)
        {
            Logging.Write(logPrefix + "Initializing...");

            processID = System.Diagnostics.Process.GetCurrentProcess().Id;
            timestamp = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();

            string gameName = "";

            if (gameType == GameType.FarCry2)
            {
                gameName = "Far Cry 2";
                imageName = "fc2mi";
            }
            if (gameType == GameType.FarCry3)
            {
                gameName = "Far Cry 3";
                imageName = "fc3mi";
            }
            if (gameType == GameType.FarCry4)
            {
                gameName = "Far Cry 4";
                imageName = "fc4mi";
            }
            if (gameType == GameType.FarCryPrimal)
            {
                gameName = "Far Cry Primal";
                imageName = "fcpmi";
            }
            if (gameType == GameType.FarCry5)
            {
                gameName = "Far Cry 5";
                imageName = "fc5mi";
            }
            if (gameType == GameType.FarCryNewDawn)
            {
                gameName = "Far Cry New Dawn";
                imageName = "fcndmi";
            }
            if (gameType == GameType.FarCry6)
            {
                gameName = "Far Cry 6";
                imageName = "fc6mi";
            }

            string linuxStr = " (Windows)";
#if LINUXBUILD
            linuxStr = " (Linux)";
#endif

            detailsName = "Game: " + gameName;
            largeText = "Mod Installer v" + CoreClass.versionL + linuxStr + " for " + gameName;

            thread = new Thread(MainLoop);
            thread.Name = "Discord IPC Thread";
            thread.IsBackground = true;
            thread.Start();

            Logging.Write(logPrefix + "Initialized.");
        }

        public static void Disconnect()
        {
            Logging.Write(logPrefix + "Disconnecting...");

            end = true;

            try
            {
                string handwave = "{\"cmd\": \"DISPATCH\", \"args\": {\"pid\":" + processID + ", \"close_reason\":\"\"}}";
                byte[] handwaveBytes = Encoding.UTF8.GetBytes(handwave);
                var ms = new MemoryStream();
                ms.WriteValueU32(2);
                ms.WriteValueS32(handwaveBytes.Length);
                ms.WriteBytes(handwaveBytes);
                _stream.WriteBytes(ms.ToArray());
                _stream.Dispose();
            }
            catch (Exception ex)
            {
                Logging.Write(logPrefix + CoreClass.devNote + ex.ToString());
            }

            Logging.Write(logPrefix + "Disconnected.");
        }

        public static void SetState(string state)
        {
            stateName = state;
        }

        private static void MainLoop()
        {
            int tries = 0;

            while (!end)
            {
                for (int i = 0; i < 10; i++)
                {
                    if (AttemptConnection(i, false) || AttemptConnection(i, true))
                    {
                        break;
                    }
                }

                BeginReadStream();

                try
                {
                    Logging.Write(logPrefix + "Handshaking...");

                    string handshake = "{\"v\":1, \"client_id\": \"830908312718934016\"}";
                    byte[] handshakeBytes = Encoding.UTF8.GetBytes(handshake);
                    var ms = new MemoryStream();
                    ms.WriteValueU32(0);
                    ms.WriteValueS32(handshakeBytes.Length);
                    ms.WriteBytes(handshakeBytes);
                    _stream.WriteBytes(ms.ToArray());

                    Logging.Write(logPrefix + "Handshaked.");

                    Thread.Sleep(1000);

                    Logging.Write(logPrefix + "Starting activity sending.");

                    while (_stream.IsConnected && !end)
                    {
                        string presence = "{\"cmd\": \"SET_ACTIVITY\", \"args\": {\"pid\":" + processID + ", \"activity\": {\"details\":\"" + detailsName + "\", " + (stateName != "" ? "\"state\":\"" + stateName + "\"," : "") + " \"timestamps\":{\"start\":"+ timestamp + "}, \"assets\":{\"large_image\":\"" + imageName + "\", \"large_text\":\"" + largeText + "\"}, \"buttons\":[{\"label\":\"Visit FCModding.com\", \"url\":\"https://fcmodding.com/\"}]}}, \"nonce\": \"" + nonce.ToString() + "\"}";
                        byte[] presenceBytes = Encoding.UTF8.GetBytes(presence);
                        var ms2 = new MemoryStream();
                        ms2.WriteValueU32(1);
                        ms2.WriteValueS32(presenceBytes.Length);
                        ms2.WriteBytes(presenceBytes);
                        _stream.WriteBytes(ms2.ToArray());
                        nonce++;

                        Thread.Sleep(1000);

                        //if (nonce > 10) end = true;

                        if (end)
                            return;
                    }
                }
                catch (Exception ex)
                {
                    Logging.Write(logPrefix + CoreClass.devNote + ex.ToString());
                }

                Logging.Write(logPrefix + "Failed to connect or an error happened. Wait 10sec then will try again to connect.");
                Thread.Sleep(10000);
                tries++;

                if (tries > 10)
                {
                    Logging.Write(logPrefix + "Limit for tries exceeded. Disabling Discord for this instance.");
                    return;
                }
            }
        }

        private static bool AttemptConnection(int pipe, bool useSandbox)
        {
            try
            {
                Logging.Write(logPrefix + "Connecting to pipe " + pipe.ToString() + ", sandbox: " + (useSandbox ? "yes" : "no"));

                string pipename = GetPipeName(0, useSandbox);

                _stream = new NamedPipeClientStream(".", pipename, PipeDirection.InOut, PipeOptions.Asynchronous);
                _stream.Connect(0);

                do { Thread.Sleep(10); } while (!_stream.IsConnected);

                Logging.Write(logPrefix + "Connected to pipe " + pipe.ToString() + ", sandbox: " + (useSandbox ? "yes" : "no"));
                return true;
            }
            catch (Exception ex)
            {
                Logging.Write(logPrefix + "Cannot connect to pipe " + pipe.ToString() + ", sandbox: " + (useSandbox ? "yes" : "no") + CoreClass.devNote + ex.ToString());
                return false;
            }
        }

        private static void BeginReadStream()
        {
            try
            {
                if (!end)
                {
                    _stream.BeginRead(_buffer, 0, _buffer.Length, new AsyncCallback(EndReadStream), _stream.IsConnected);
                }
            }
            catch (Exception ex)
            {
                Logging.Write(logPrefix + CoreClass.devNote + ex.ToString());
            }
        }

        private static void EndReadStream(IAsyncResult callback)
        {
            try
            {
                int bytes = 0;

                if (_stream == null || !_stream.IsConnected) return;

                bytes = _stream.EndRead(callback);

                if (bytes > 0)
                {
                    //string data = Encoding.UTF8.GetString(_buffer);
                    //Console.WriteLine(data);
                    /*using (MemoryStream memory = new MemoryStream(_buffer, 0, bytes))
                    {
                    }*/
                }

                if (!end)
                    BeginReadStream();
            }
            catch (Exception ex)
            {
                Logging.Write(logPrefix + CoreClass.devNote + ex.ToString());
            }
        }







        private static string GetPipeName(int pipe, bool sandbox)
        {
            if (!IsUnix()) return string.Format(PIPE_NAME, pipe);
            return Path.Combine(GetTemporaryDirectory(), (sandbox ? "snap.discord/" : "") + string.Format(PIPE_NAME, pipe));
        }

        private static string GetTemporaryDirectory()
        {
            string temp = null;
            temp = temp ?? Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");
            temp = temp ?? Environment.GetEnvironmentVariable("TMPDIR");
            temp = temp ?? Environment.GetEnvironmentVariable("TMP");
            temp = temp ?? Environment.GetEnvironmentVariable("TEMP");
            temp = temp ?? "/tmp";
            return temp;
        }

        private static bool IsUnix()
        {
            switch (Environment.OSVersion.Platform)
            {
                default:
                    return false;

                case PlatformID.Unix:
                case PlatformID.MacOSX:
                    return true;
            }
        }
    }
}
