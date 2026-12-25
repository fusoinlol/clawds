// MOVING PIXELS between a picture and a list of numbers. Only for the Clawds' own drawings: nothing here looks at the screen.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

static class Pixels {
  public static void Read(IntPtr from, int[] to, int start, int count) {
    Marshal.Copy(from, to, start, count);
  }
  public static void Write(int[] from, int start, IntPtr to, int count) {
    Marshal.Copy(from, start, to, count);
  }
  // a picture with a table of up to 256 colours: for every dot its number in the table, and the table
  public static byte[] Numbers(Bitmap b, int[] table) {
    if (b.PixelFormat != PixelFormat.Format8bppIndexed) throw new ArgumentException("no table of colours");
    Color[] c = b.Palette.Entries;
    for (int i = 0; i < table.Length && i < c.Length; i++) {
      table[i] = c[i].ToArgb();
    }
    byte[] r = new byte[b.Width * b.Height];
    BitmapData d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, b.PixelFormat);
    for (int y = 0; y < b.Height; y++) {
      Marshal.Copy(new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), r, y * b.Width, b.Width);
    }
    b.UnlockBits(d);
    return r;
  }
}

// a picture whose dots can be changed directly in memory
class OpenPicture : IDisposable {
  public readonly int[] Dots;
  public readonly Bitmap Bmp;
  GCHandle pin;

  public OpenPicture(int w, int h) {
    Dots = new int[w * h];
    pin = GCHandle.Alloc(Dots, GCHandleType.Pinned);
    Bmp = new Bitmap(w, h, w * 4, PixelFormat.Format32bppPArgb, pin.AddrOfPinnedObject());
  }
  public void Dispose() {
    Bmp.Dispose();
    if (pin.IsAllocated) pin.Free();
    Array.Clear(Dots, 0, Dots.Length);
  }
}
