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

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ModInstallerDataCore;
using SkiaSharp;
using System;
using System.IO;

namespace ModInstallerData
{
    public class Helpers
    {
        public static void SetDialogSizePos(Window dialogWindow, Window owner, GameType gameType)
        {
            if (owner.WindowState == WindowState.Maximized)
            {
                dialogWindow.WindowState = WindowState.Maximized;
                return;
            }

            //if (gameType == GameType.FarCry4 || gameType == GameType.FarCryPrimal || gameType == GameType.FarCry3 || gameType == GameType.FarCry6)
            {
                dialogWindow.Height = owner.Height;
                dialogWindow.Width = owner.Width;
            }
            /*else
            {
                PresentationSource source = PresentationSource.FromVisual(mainWindow);
                double dpiX = 0, dpiY = 0;
                if (source != null)
                {
                    dpiX = 96.0 * source.CompositionTarget.TransformToDevice.M11;
                    dpiY = 96.0 * source.CompositionTarget.TransformToDevice.M22;
                }

                dialogWindow.Height = mainWindow.Height - (300 / (dpiX / 96));
                dialogWindow.Width = mainWindow.Width;
            }*/

            dialogWindow.Position = new Avalonia.PixelPoint(
                (int)(owner.Position.X + (owner.Width - dialogWindow.Bounds.Width) / 2), 
                (int)(owner.Position.Y + (owner.Height - dialogWindow.Bounds.Height) / 2)
                );
        }

        public static void CreateArcSeg(Avalonia.Controls.Shapes.Path target, double progress, double radius)
        {
            double angle = ((progress / 100) * 359.999);
            double piang = angle * Math.PI / 180;

            double px = Math.Sin(piang) * radius + radius;
            double py = -Math.Cos(piang) * radius + radius;

            ArcSegment a = new();
            a.Point = new Point(px, py);
            a.IsLargeArc = angle > 180;
            a.Size = new(radius, radius);
            a.RotationAngle = 0;
            a.SweepDirection = SweepDirection.Clockwise;

            PathFigure pf = new();
            pf.StartPoint = new(radius, 0);
            pf.IsClosed = false;
            pf.Segments.Add(a);

            PathGeometry pg = new();
            pg.Figures.Add(pf);

            target.Data = pg;
        }

        public static byte[] ApplyMask(Stream source, Stream mask) {
            var signatureBitmap = SKBitmap.Decode(source);
            var signatureNewBitmap = new SKBitmap(signatureBitmap.Width, signatureBitmap.Height);

            var maskBitmap = SKBitmap.Decode(mask);
            var maskNewBitmap = new SKBitmap(signatureBitmap.Width, signatureBitmap.Height);
            maskBitmap.ScalePixels(maskNewBitmap, SKFilterQuality.Medium);

        for (int x = 0; x < signatureBitmap.Width; x++) {
            for (int y = 0; y < signatureBitmap.Height; y++) {
               var c = signatureBitmap.GetPixel(x, y);
               var d = maskNewBitmap.GetPixel(x, y);
                signatureNewBitmap.SetPixel(x, y, new SKColor(c.Red, c.Green, c.Blue, d.Alpha));
            }
         }

            var resultImage = SKImage.FromBitmap(signatureNewBitmap);
            var data = resultImage.Encode(SKEncodedImageFormat.Jpeg, 90);
            return data.ToArray();
        }
        
        public unsafe static byte[] ApplyMask2(Stream sourceStream, Stream maskStream) {
            var bitmap = WriteableBitmap.DecodeToHeight(sourceStream, 1080, BitmapInterpolationMode.HighQuality);
            var mask = WriteableBitmap.DecodeToHeight(maskStream, 1080, BitmapInterpolationMode.HighQuality);
            var outBitmap = new WriteableBitmap(new(bitmap.PixelSize.Width, bitmap.PixelSize.Height), bitmap.Dpi, PixelFormat.Bgra8888, null);
            
            using var aa = bitmap.Lock();
            var ptrBitmap = (uint*)aa.Address;
            
            
            using var bb = outBitmap.Lock();
            var ptrOutBitmap = (uint*)bb.Address;
            
            using var cc = mask.Lock();
            var ptrMask = (uint*)cc.Address;
            
            for (var i = 0; i < mask.PixelSize.Width * (mask.PixelSize.Height - 1); i++)
            {
                //byte b = buffer[i * 4];
                //byte g = buffer[i * 4 + 1];
                //byte r = buffer[i * 4 + 2];
                //byte a = buffer[i * 4 + 3];

                //var pixel = b + ((uint)g << 8) + ((uint)r << 16) + ((uint)a << 24);

                /*uint b = (uint)(*(ptrBitmap + i) & 0xff);
                uint g = (uint)((*(ptrBitmap + i) & 0xff00) >> 8);
                uint r = (uint)((*(ptrBitmap + i) & 0xff0000) >> 16);
                uint a = (uint)((*(ptrMask + i) & 0xff000000) >> 24);

                var pixel = b + ((uint)g << 8) + ((uint)r << 16) + ((uint)a << 24);

                *(ptrBitmap + i) = pixel;*/

                *(ptrBitmap + i) = (*(ptrBitmap + i) & 0xff0000) + ((uint)100 << 24);
            }



            /*var ptr = (uint*)aa.Address;

            for (var i = 0; i < bitmap.PixelSize.Width * (bitmap.PixelSize.Height - 1); i++)
            {
                var pixel = c.B + ((uint)c.G << 8) + ((uint)c.R << 16) + ((uint)c.A << 24);

                *(ptr + i) = (uint)(0 | 0 << 8 | 0 << 16 | 0xFE000000);
            }*/

            var ms = new MemoryStream();
            bitmap.Save(ms, 90);
            return ms.ToArray();
        }
    }
}
