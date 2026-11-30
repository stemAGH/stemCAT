// Reuse one premultiplied DIB instead of allocating a native bitmap on every frame.
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
namespace stemCAT
{
    public sealed class LayeredSurface : IDisposable
    {
        public Bitmap Bitmap { get; private set; }
        IntPtr dc, dib, previous;
        public LayeredSurface(int width, int height)
        {
            try
            {
                dc = Native.CreateCompatibleDC(IntPtr.Zero);
                if (dc == IntPtr.Zero) throw new Win32Exception();
                Native.BITMAPINFO info = new Native.BITMAPINFO();
                info.Header.Size = 40; info.Header.Width = width; info.Header.Height = -height;
                info.Header.Planes = 1; info.Header.BitCount = 32;
                IntPtr pixels;
                dib = Native.CreateDIBSection(dc, ref info, 0, out pixels, IntPtr.Zero, 0);
                if (dib == IntPtr.Zero) throw new Win32Exception();
                previous = Native.SelectObject(dc, dib);
                Bitmap = new Bitmap(width, height, width * 4, PixelFormat.Format32bppPArgb, pixels);
            }
            catch { Dispose(); throw; }
        }
        public void Present(IntPtr window, Point position, int opacity)
        {
            Native.POINT dst = new Native.POINT(position.X, position.Y), src = new Native.POINT(0, 0);
            Native.SIZE size = new Native.SIZE(Bitmap.Width, Bitmap.Height);
            Native.BLENDFUNCTION blend = new Native.BLENDFUNCTION();
            blend.SourceConstantAlpha = (byte)Math.Max(38, Math.Min(255, opacity * 255 / 100));
            blend.AlphaFormat = Native.AC_SRC_ALPHA;
            Native.UpdateLayeredWindow(window, IntPtr.Zero, ref dst, ref size, dc, ref src, 0, ref blend, Native.ULW_ALPHA);
        }
        public void Dispose()
        {
            if (Bitmap != null) { Bitmap.Dispose(); Bitmap = null; }
            if (previous != IntPtr.Zero && dc != IntPtr.Zero) Native.SelectObject(dc, previous);
            if (dib != IntPtr.Zero) Native.DeleteObject(dib);
            if (dc != IntPtr.Zero) Native.DeleteDC(dc);
            previous = dib = dc = IntPtr.Zero;
        }
    }
}
