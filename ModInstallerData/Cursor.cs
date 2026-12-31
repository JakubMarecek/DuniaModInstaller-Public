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

namespace ModInstallerData
{
    public class CursorHelper
    {
        /*private struct IconInfo
        {
            public bool fIcon;
            public int xHotspot;
            public int yHotspot;
            public IntPtr hbmMask;
            public IntPtr hbmColor;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr CreateIconIndirect(ref IconInfo icon);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetIconInfo(IntPtr hIcon, ref IconInfo pIconInfo);

        private static Cursor InternalCreateCursor(System.Drawing.Bitmap bmp,
            int xHotSpot, int yHotSpot)
        {
            IconInfo tmp = new IconInfo();
            GetIconInfo(bmp.GetHicon(), ref tmp);
            tmp.xHotspot = xHotSpot;
            tmp.yHotspot = yHotSpot;
            tmp.fIcon = false;

            IntPtr ptr = CreateIconIndirect(ref tmp);
            SafeFileHandle handle = new SafeFileHandle(ptr, true);
            return CursorInteropHelper.Create(handle);
        }

        public static Cursor CreateCursor(UIElement element, int xHotSpot, int yHotSpot)
        {
            element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            element.Arrange(new Rect(0, 0, element.DesiredSize.Width,
                element.DesiredSize.Height));

            RenderTargetBitmap rtb = new RenderTargetBitmap((int)element.DesiredSize.Width,
                (int)element.DesiredSize.Height, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(element);

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));

            MemoryStream ms = new MemoryStream();
            encoder.Save(ms);

            System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(ms);

            ms.Close();
            ms.Dispose();

            Cursor cur = InternalCreateCursor(bmp, xHotSpot, yHotSpot);

            bmp.Dispose();

            return cur;
        }

        public static void SetCreateCursor(Assembly assembly, string resourceFolder, string cursorFileName)
        {
            Stream stream = assembly.GetManifestResourceStream(assembly.GetName().Name + "." + resourceFolder + ".Resources.Cursor." + cursorFileName);

            System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(stream);
            System.Drawing.Bitmap bmpRes = new System.Drawing.Bitmap(bmp, 50, 50);

            stream.Dispose();

            Mouse.OverrideCursor = InternalCreateCursor(bmpRes, 5, 5);

            bmp.Dispose();
            bmpRes.Dispose();
        }

        public static Cursor CreateCursor(Assembly assembly, string resourceFolder, string cursorFileName, int width, int height, int hotSpotX, int hotSpotY)
        {
            Stream stream = assembly.GetManifestResourceStream(assembly.GetName().Name + "." + resourceFolder + ".Resources.Cursor." + cursorFileName);

            System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(stream);
            System.Drawing.Bitmap bmpRes = new System.Drawing.Bitmap(bmp, width, height);

            stream.Dispose();

            Cursor cursor = InternalCreateCursor(bmpRes, hotSpotX, hotSpotY);

            bmp.Dispose();
            bmpRes.Dispose();

            return cursor;
        }*/
    }
}
