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
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using ModInstallerDataCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ModInstallerData
{
    public class SnowViewModel
    {
        private const byte MaxSpeed = 200;
        private int _flakeCount = 3000;
        private Flake[] _flakes;
        private readonly Random _rnd = new();
        private readonly int _delayMs = 10;
        private readonly Image image;
        private readonly Timer timer;
        private const int MaxDelay = 16;
        public List<Line> Lines = new();

        public WriteableBitmap Bitmap { get; }

        public SnowViewModel(Image image, int flakesCount)
        {
            this.image = image;
            _flakeCount = flakesCount;

            // Bgra8888 is device-native and much faster.
            Bitmap = new WriteableBitmap(new(800, 450), new(96, 96), PixelFormats.Bgra8888, null);

            InitFlakes();
            ResetBitmap();

            this.image.Source = Bitmap;

            Task.Run(MoveFlakes);

            timer = new Timer(_ => ClearFlakes(), null, 100, 1000 * 60 * 2);
        }

        private void ClearFlakes()
        {
            ResetBitmap();

            foreach (Line line in Lines)
                PutPixel(line);
        }

        public unsafe void PutPixel(Line line)
        {
            Dispatcher.UIThread.InvokeAsync(() =>
            {
                // Convert relative to absolute.
                var width = Bitmap.Size.Width;
                var height = Bitmap.Size.Height;

                var px = (int)(line.X * width);
                var py = (int)(line.Y * height);

                var c = line.Color;
                var pixel = c.B + ((uint)c.G << 8) + ((uint)c.R << 16) + ((uint)c.A << 24);

                using var aa = Bitmap.Lock();
                for (var x0 = px - line.W; x0 <= px + line.W; x0++)
                    for (var y0 = py - line.H; y0 <= py + line.H; y0++)
                    {
                        if (x0 >= 0 && x0 < width && y0 >= 0 && y0 < height)
                        {
                            var ptr = (uint*)aa.Address;
                            ptr += (uint)(width * y0 + x0);

                            *ptr = pixel;
                        }
                    }

                //Bitmap.AddDirtyRect(new Int32Rect(0, 0, Bitmap.PixelWidth, Bitmap.PixelHeight));
                //Bitmap.Unlock();
            });
        }

        private void InitFlakes()
        {
            _flakes = new Flake[_flakeCount];

            for (var i = 0; i < _flakes.Length; i++)
            {
                ref var f = ref _flakes[i];
                InitFlake(ref f);
                f.Y = (short)_rnd.Next(40);
                f.Y2 = 0;
            }
        }

        private void InitFlake(ref Flake f)
        {
            var tone = (byte)_rnd.Next(MaxSpeed);
            f.X = (short)_rnd.Next((int)Bitmap.Size.Width);
            f.Speed = tone;
            f.Y = 0;
            f.Y2 = 0;

            f.Wait = 0;
            f.WaitMax = 0;
        }

        private unsafe void ResizeFlakes(int newCount)
        {
            using var aa = Bitmap.Lock();
            var ptr = (uint*)aa.Address;

            var old = _flakes;
            var oldCount = _flakeCount;
            _flakes = new Flake[newCount];

            if (newCount < oldCount)
            {
                // Remove extra flakes, trim array.
                for (var i = newCount; i < oldCount; i++)
                {
                    *(ptr + old[i].X + old[i].Y * (int)Bitmap.Size.Width) = 0;
                }

                Array.Copy(old, _flakes, newCount);
            }
            else
            {
                // Add more flakes.
                Array.Copy(old, _flakes, oldCount);

                for (var i = oldCount; i < newCount; i++)
                {
                    InitFlake(ref _flakes[i]);
                }
            }

            _flakeCount = newCount;

            //Bitmap.AddDirtyRect(new Int32Rect(0, 0, Bitmap.PixelWidth, Bitmap.PixelHeight));
            //Bitmap.Unlock();
        }

        private unsafe void ResetBitmap()
        {
            Dispatcher.UIThread.InvokeAsync(() =>
            {
                using var aa = Bitmap.Lock();

                var ptr = (uint*)aa.Address;

                var w = (int)Bitmap.Size.Width;
                var h = (int)Bitmap.Size.Height;

                // Clear.
                for (var i = 0; i < w * (h - 1); i++)
                {
                    *(ptr + i) = 0;
                }

                // Draw bottom line.
                for (var i = w * (h - 1); i < w * h; i++)
                {
                    *(ptr + i) = uint.MaxValue;
                }

                //Bitmap.AddDirtyRect(new Int32Rect(0, 0, Bitmap.PixelWidth, Bitmap.PixelHeight));
                //Bitmap.Unlock();
            });
        }

        private unsafe void MoveFlakes()
        {
            try
            {
                while (!Environment.HasShutdownStarted)
                {
                    if (MainClass.window.IsActive && !MainClass.loadingDialog)
                    {
                        // MaxDelay means pause.
                        if (_delayMs < MaxDelay)
                        {
                            Dispatcher.UIThread.InvokeAsync(() =>
                            {
                                var w = (int)Bitmap.Size.Width;

                                using var aa = Bitmap.Lock();
                                var ptr = (uint*)aa.Address;

                                var flakes = _flakes;

                                for (var i = 0; i < flakes.Length; i++)
                                {
                                    MoveFlake(ref flakes[i], ptr, w);
                                }

                                //Bitmap.AddDirtyRect(new Int32Rect(0, 0, Bitmap.PixelWidth, Bitmap.PixelHeight));
                                //Bitmap.Unlock();
                            });
                        }

                        Dispatcher.UIThread.InvokeAsync(() => image.InvalidateVisual());
                    }

                    Thread.Sleep(_delayMs);
                }
            }
            catch (Exception ex)
            {
                Logging.Write(CoreClass.devNote + ex.ToString());
            }
            // ReSharper disable once FunctionNeverReturns
        }

        private unsafe void MoveFlake(ref Flake f, uint* ptr, int width)
        {
            f.Y2 += f.Speed;

            const short slowdown = 200;
            if (f.Y2 < slowdown)
            {
                return;
            }

            // Erase old flake.
            var oldPtr = ptr + width * f.Y + f.X;
            *oldPtr = 0;

            // New position.
            f.Y2 = (short)(f.Y2 % slowdown);
            f.Y++;
            var newPtr = oldPtr + width;
            var newAlphaPtr = (byte*)newPtr + 3;

            // Check snow below us.
            if (*newAlphaPtr == byte.MaxValue)
            {
                // Check pixels to the left or to the right: we might be on a slope.
                if (f.X > 0 && *(newAlphaPtr - 4) != byte.MaxValue)
                {
                    f.X--;
                    newPtr--;
                }
                else if (f.X + 1 < width && *(newAlphaPtr + 4) != byte.MaxValue)
                {
                    f.X++;
                    newPtr++;
                }
                else
                {
                    // Not on a slope, stop here and preserve the pixel.
                    InitFlake(ref f);
                    newPtr = ptr + width * f.Y + f.X;

                    // Mark as static by setting alpha to 255.
                    // Make persistent color lighter.
                    var clr = MaxSpeed * 0.8 + f.Speed * 0.2;
                    *oldPtr = GetGray((byte)clr) | 0xFF000000;
                }
            }
            else
            {
                if (f.Wait > f.WaitMax)
                {
                    f.Wait = 0;
                    f.WaitMax = (byte)_rnd.Next(5, 20);

                    int randMove = _rnd.Next(2);

                    if (randMove == 0)
                    {
                        f.X--;
                        newPtr--;
                    }
                    else
                    {
                        f.X++;
                        newPtr++;
                    }

                    if (f.X + 1 > width)
                    {
                        f.X--;
                        newPtr--;
                    }
                    if (f.X - 1 < 0)
                    {
                        f.X++;
                        newPtr++;
                    }
                }
                f.Wait++;
            }

            *newPtr = GetGray(f.Speed);
        }

        private static uint GetGray(byte tone)
        {
            var c = (byte)(byte.MaxValue - MaxSpeed + tone);

            // Non-max alpha indicates moving pixel.
            return (uint)(c | c << 8 | c << 16 | 0xFE000000);
        }

        private struct Flake
        {
            public short X;
            public short Y;
            public short Y2;
            public byte Speed;

            public byte Wait;
            public byte WaitMax;
        }

        public struct Line
        {
            public double X;
            public double Y;
            public int W;
            public int H;
            public Color Color;
        }
    }
}
