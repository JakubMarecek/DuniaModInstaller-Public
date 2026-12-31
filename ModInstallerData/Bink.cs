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

using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using ModInstallerDataCore;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace ModInstallerData
{
    // https://github.com/nickdu088/Bink-Unity-Player/blob/main/Assets/Scripts/BinkPlayer.cs

    public class BinkPlayer
    {
        internal static class BinkNativeMethods
        {
            //=======================================================================

            public const ulong BINKOLDFRAMEFORMAT = 0x00008000L; // using the old Bink frame format (internal use only)
            public const ulong BINKCUSTOMCOLORSPACE = 0x00010000L; // file contains a custom colorspace matrix (only internal now)

            public const ulong BINKNOYPLANE = 0x00000200L; // Don't decompress the Y plane (internal flag)
            public const ulong BINKWILLLOOP = 0x00000080L; // You are planning to loop this Bink.

            public const ulong BINKYCRCBNEW = 0x00000010L; // File uses the new ycrcb colorspace (usually Bink 2)
            public const ulong BINKHDR = 0x00000004L; // Video is an HDR video
            public const ulong BINK_SLICES_2 = 0x00000000L; // Bink 2 file has two slices
            public const ulong BINK_SLICES_3 = 0x00000001L; // Bink 2 file has three slices
            public const ulong BINK_SLICES_4 = 0x00000002L; // Bink 2 file has four slices
            public const ulong BINK_SLICES_8 = 0x00000003L; // Bink 2 file has eight slices
            public const ulong BINK_SLICES_MASK = 0x00000003L; // mask against openflags to get the slice flags

            [DllImport("bink2w64")]
            internal static extern void BinkClose(IntPtr Bink);

            [DllImport("bink2w64", CallingConvention = CallingConvention.StdCall)]
            internal static extern IntPtr BinkOpen(byte[] fileHandle, BINK_OPEN_FLAGS flags);

            [DllImport("bink2w64")]
            internal static extern string BinkGetError();

            [DllImport("bink2w64")]
            internal static extern IntPtr BinkDoFrame(IntPtr Bink);

            [DllImport("bink2w64")]
            internal static extern IntPtr BinkDoFrameAsync(IntPtr bnk, uint yplane_thread_num, uint other_work_thread_num);

            [DllImport("bink2w64")]
            public static extern int BinkDoFrameAsyncWait(IntPtr bink, int microseconds);

            [DllImport("bink2w64")]
            internal static extern int BinkWait(IntPtr bink);

            [DllImport("bink2w64")]
            internal static extern void BinkNextFrame(IntPtr bink);

            [DllImport("bink2w64")]
            internal static extern void BinkSetWillLoop(IntPtr bink, int onoff);

            [DllImport("bink2w64")]
            public static extern void BinkGoto(IntPtr bnk, uint frame, int flags);

            [DllImport("bink2w64")]
            //internal static extern int BinkCopyToBuffer(IntPtr bink, IntPtr dest_addr, int dest_pitch, uint dest_height, uint dest_x, uint dest_y, BINK_COPY_FLAGS copy_flags);
            internal static extern int BinkCopyToBuffer(IntPtr bink, byte[] dest_addr, int dest_pitch, uint dest_height, uint dest_x, uint dest_y, BINK_COPY_FLAGS copy_flags);
            
            [DllImport("bink2w64")]
            internal static extern int BinkCopyToBufferRect(IntPtr bink, byte[] dest, int destpitch, uint destheight, uint destx, uint desty, uint srcx, uint srcy, uint srcw, uint srch, BINK_COPY_FLAGS flags);

            public struct BINK
            {
                public int Width;
                public int Height;
                public uint Frames;
                public uint FrameNum;
                public uint FrameRate;
                public uint FrameRateDiv;
                public uint ReadError;
                public BINK_OPEN_FLAGS OpenFlags;
                public BINKRECT FrameRects;
                public uint NumRects;
                public uint FrameChangePercent;
            };

            public struct BINKRECT
            {
                public int Left;
                public int Top;
                public int Width;
                public int Height;
            };

            public enum BINK_OPEN_FLAGS : ulong
            {
                BINKFILEOFFSET = 0x00000020L, // Use file offset specified by BinkSetFileOffset
                BINKFILEHANDLE = 0x00800000L, // Use when passing in a file handle
                BINKFROMMEMORY = 0x04000000L, // Use when passing in a pointer to the file
                BINKNOFRAMEBUFFERS = 0x00000400L, // Don't allocate internal frame buffers - application must call BinkRegisterFrameBuffers
                BINKUSETRIPLEBUFFERING = 0x00000008L, // Use triple buffering in the framebuffers
                BINKSNDTRACK = 0x00004000L, // Set the track number to play
                BINKDONTCLOSETHREADS = 0x00000040L, // Don't close threads on BinkClose (call BinkFreeGlobals to close threads)
                BINKGPU = 0x00000100L, // Open Bink in GPU mode
                BINKNOSKIP = 0x00080000L, // Don't skip frames if falling behind
                BINKPRELOADALL = 0x00002000L, // Preload the entire animation
                BINKALPHA = 0x00100000L, // Decompress alpha plane (if present)
                BINKGRAYSCALE = 0x00020000L, // Force Bink to use grayscale
                BINKFRAMERATE = 0x00001000L, // Override fr (call BinkFrameRate first)
                BINKSIMULATE = 0x00400000L, // Simulate the speed (call BinkSim first)
                BINKIOSIZE = 0x01000000L, // Set an io size (call BinkIOSize first)
                BINKNOFILLIOBUF = 0x00200000L, // Don't Fill the IO buffer (in BinkOpen and BinkCopyTo)
                BINKIOPROCESSOR = 0x02000000L, // Set an io processor (call BinkIO first)
                BINKNOTHREADEDIO = 0x08000000L, // Don't use a background thread for IO
                BINKWILLLOOP = 0x00000080L, // You are planning to loop this Bink.
        }

            public enum BINK_COPY_FLAGS : ulong
            {
                BINKSURFACE32BGRx = 3,
                BINKSURFACE32RGBx = 4,
                BINKSURFACE32BGRA = 5,
                BINKSURFACE32RGBA = 6,
                BINKSURFACE5551 = 8,
                BINKSURFACE555 = 9,
                BINKSURFACE565 = 10,
                BINKSURFACE32ARGB = 12,
                BINKSURFACEMASK = 15,
                BINKGRAYSCALE = 0x00020000L, // Force Bink to use grayscale
                BINKNOSKIP = 0x00080000L, // Don't skip frames if falling behind
                BINKYAINVERT = 0x00000800L // Reverse Y and A planes when blitting (for debugging)
            }
        }

        BinkNativeMethods.BINK bk;
        WriteableBitmap texture;
        IntPtr bink;
        byte[] buffer;

        private readonly Image image;

        byte[] movie;

        public uint MoveX { set; get; }

        public int WaitAfterLoop = 0;

        public BinkPlayer(Image image)
        {
            this.image = image;
        }

        // Start is called before the first frame update
        public void Start(byte[] file)
        {
            try
            {
                movie = file;

                bink = BinkNativeMethods.BinkOpen(movie,
                    BinkNativeMethods.BINK_OPEN_FLAGS.BINKFROMMEMORY |
                    BinkNativeMethods.BINK_OPEN_FLAGS.BINKWILLLOOP |
                    BinkNativeMethods.BINK_OPEN_FLAGS.BINKALPHA
                    );

                bk = Marshal.PtrToStructure<BinkNativeMethods.BINK>(bink);

                BinkNativeMethods.BinkSetWillLoop(bink, 1);

                texture = new WriteableBitmap(new Avalonia.PixelSize(bk.Width, bk.Height), new Avalonia.Vector(96, 96), PixelFormats.Bgra8888, null);

                unsafe
                {
                    using var backBuffer = texture.Lock();

                    var ptr = (uint*)backBuffer.Address;

                    for (var i = 0; i < texture.Size.Width * (texture.Size.Height - 1); i++)
                    {
                        *(ptr + i) = (uint)(0 | 0 << 8 | 0 << 16 | 0xFE000000);
                    }

                    //texture.AddDirtyRect(new Int32Rect(0, 0, texture.PixelWidth, texture.PixelHeight));
                }

                buffer = new byte[bk.Width * 4 * bk.Height];

                BinkNativeMethods.BinkDoFrame(bink);
                BinkNativeMethods.BinkCopyToBufferRect(bink, buffer, bk.Width * 4, (uint)bk.Height, 0, 0, MoveX, 0, (uint)bk.Width, (uint)bk.Height, BinkNativeMethods.BINK_COPY_FLAGS.BINKSURFACE32BGRA);
                //texture.WritePixels(new Int32Rect(0, 0, texture.PixelWidth, texture.PixelHeight), buffer, 4 * texture.PixelWidth, 0);

                unsafe
                {
                    using (var frameBuffer = texture.Lock())
                    {
                        Marshal.Copy(buffer, 0, frameBuffer.Address, buffer.Length);
                    }
                }

                image.Source = texture;
                //image.Stretch = Stretch.Uniform;
                //image.SnapsToDevicePixels = true;

                Task.Run(Update);
            }
            catch (Exception ex)
            {
                Logging.Write(CoreClass.devNote + ex.ToString());
            }
        }

        public void Stop()
        {
            BinkNativeMethods.BinkClose(bink);
        }

        private void Update()
        {
            int counter = 0;

            try
            {
                while (!Environment.HasShutdownStarted)
                {
                    if (MainClass.window.IsActive && !MainClass.loadingDialog)
                    {
                        if (bink != IntPtr.Zero && BinkNativeMethods.BinkWait(bink) == 0)
                        {
                            BinkNativeMethods.BinkDoFrame(bink);
                            BinkNativeMethods.BinkCopyToBufferRect(bink, buffer, bk.Width * 4, (uint)bk.Height, 0, 0, MoveX, 0, (uint)bk.Width, (uint)bk.Height, BinkNativeMethods.BINK_COPY_FLAGS.BINKSURFACE32BGRA);

                            if (!Environment.HasShutdownStarted)
                            {
                                Dispatcher.UIThread.InvokeAsync(() =>
                                {
                                    unsafe
                                    {
                                        using (var frameBuffer = texture.Lock())
                                        {
                                            Marshal.Copy(buffer, 0, frameBuffer.Address, buffer.Length);
                                        }
                                    }

                                    //texture.WritePixels(new Int32Rect(0, 0, texture.PixelWidth, texture.PixelHeight), buffer, 4 * texture.PixelWidth, 0);

                                    /*texture.Lock();
                                    unsafe
                                    {
                                        //BinkNativeMethods.BinkCopyToBuffer(bink, texture.BackBuffer, bk.Width * 4, (uint)bk.Height, 0, 0, BinkNativeMethods.BINK_COPY_FLAGS.BINKSURFACE32BGRA);

                                        Marshal.Copy(buffer
                                                    , 0
                                                    , texture.BackBuffer
                                                    , texture.PixelWidth * 4 * texture.PixelHeight);
                                    }
                                    texture.AddDirtyRect(new Int32Rect(0, 0, texture.PixelWidth, texture.PixelHeight));
                                    texture.Unlock();*/

                                    image.InvalidateVisual();
                                });
                            }

                            BinkNativeMethods.BinkNextFrame(bink);

                            if (WaitAfterLoop > 0)
                            {
                                counter++;
                                if (counter > bk.Frames)
                                {
                                    counter = 0;
                                    Thread.Sleep(WaitAfterLoop * 1000);
                                }
                            }
                        }
                    }

                    Thread.Sleep(33);
                }
            }
            catch(Exception ex)
            {
                Logging.Write(CoreClass.devNote + ex.ToString());
            }
        }
    }
}
