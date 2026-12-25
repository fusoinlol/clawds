// LOOKING AT THE SCREEN. Everything in here is OFF until you switch it on.
//
//   ScreenPiece    a copy of a part of the screen in memory, to find an edge in it: the message box of the Claude app
//                  (switch: chatBar), or the video on a YouTube page (switch: movies). It is always the same piece of
//                  memory, and it is painted black after every look (Wipe).
//   FlashPicture   one still picture of one monitor, for the big green toy (switch: flashPicture). It stays in memory
//                  for some seconds, then every dot of it is set to 0 (Boom.Drop in clawd_pet_boom.cs).
//
// No picture of the screen is ever saved: this file does not write files, and Files.cs has no way to do it for it.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

class ScreenPiece {
  const int CopyIt = 0x00CC0020, Black = 0x42;
  readonly Func<bool> allowed;
  IntPtr mem, dib, bits, old;
  int roomW, roomH, w, h;
  int[] dots;

  // allowed = the switch this one belongs to. It is asked before every single look
  public ScreenPiece(Func<bool> allowed) {
    this.allowed = allowed;
  }

  // the dots of this part of the screen, or null
  public int[] Look(Rectangle at) {
    if (!allowed()) return null;
    IntPtr screen = Calls.GetDC(IntPtr.Zero);
    if (screen == IntPtr.Zero) return null;
    try {
      if (!Room(screen, at.Width, at.Height)) return null;
      if (!Calls.BitBlt(mem, 0, 0, at.Width, at.Height, screen, at.X, at.Y, CopyIt)) return null;
      Calls.GdiFlush();
      w = at.Width;
      h = at.Height;
      if (dots == null || dots.Length < w * h) dots = new int[w * h];
      for (int y = 0; y < h; y++) {
        Marshal.Copy(new IntPtr(bits.ToInt64() + (long)y * roomW * 4), dots, y * w, w);
      }
      return dots;
    } finally {
      Calls.ReleaseDC(IntPtr.Zero, screen);
    }
  }

  // black again, both copies
  public void Wipe() {
    if (mem != IntPtr.Zero && w > 0) {
      Calls.PatBlt(mem, 0, 0, w, h, Black);
      Calls.GdiFlush();
    }
    if (dots != null) Array.Clear(dots, 0, dots.Length);
  }

  bool Room(IntPtr screen, int needW, int needH) {
    if (mem != IntPtr.Zero && roomW >= needW && roomH >= needH) return true;
    int nw = Math.Max(roomW, needW), nh = Math.Max(roomH, needH);
    Free();
    mem = Calls.CreateCompatibleDC(screen);
    Calls.BitmapInfo i = new Calls.BitmapInfo();
    i.size = 40;
    i.w = nw;
    i.h = -nh;   // the first row is the top one
    i.planes = 1;
    i.bits = 32;
    dib = Calls.CreateDIBSection(mem, ref i, 0, out bits, IntPtr.Zero, 0);
    if (dib == IntPtr.Zero) {
      Calls.DeleteDC(mem);
      mem = IntPtr.Zero;
      return false;
    }
    old = Calls.SelectObject(mem, dib);
    roomW = nw;
    roomH = nh;
    return true;
  }
  void Free() {
    if (mem != IntPtr.Zero) {
      Calls.SelectObject(mem, old);
      Calls.DeleteObject(dib);
      Calls.DeleteDC(mem);
      mem = IntPtr.Zero;
    }
    roomW = roomH = 0;
  }
}

static class FlashPicture {
  const uint NotInPictures = 0x11, Normal = 0;
  const int Hide = 0, ShowAgain = 8;

  // the dots of this monitor without the Clawds themselves, or null. Without it the flash simply has no broken desktop in it
  public static int[] Take(Rectangle monitor) {
    if (!Allowed.FlashPicture) return null;
    if (monitor.Width < 1 || monitor.Height < 1 || monitor.Width > 8000 || monitor.Height > 5000) return null;
    List<IntPtr> own = OtherWindows.Own();
    bool all = true;
    foreach (IntPtr h in own) {
      if (!Calls.SetWindowDisplayAffinity(h, NotInPictures)) all = false;
    }
    try {
      if (!all) {   // an old Windows: then they are hidden for this moment
        foreach (IntPtr h in own) Calls.ShowWindow(h, Hide);
      }
      Calls.DwmFlush();
      Calls.DwmFlush();
      return Copy(monitor);
    } catch {
      return null;
    } finally {
      if (!all) {
        foreach (IntPtr h in own) Calls.ShowWindow(h, ShowAgain);
      }
      foreach (IntPtr h in own) Calls.SetWindowDisplayAffinity(h, Normal);
    }
  }

  static int[] Copy(Rectangle r) {
    int[] dots = new int[r.Width * r.Height], black = new int[r.Width];
    using (Bitmap b = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppRgb)) {
      using (Graphics g = Graphics.FromImage(b)) {
        g.CopyFromScreen(r.X, r.Y, 0, 0, r.Size, CopyPixelOperation.SourceCopy);
      }
      BitmapData d = b.LockBits(new Rectangle(0, 0, r.Width, r.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppRgb);
      for (int y = 0; y < r.Height; y++) {
        IntPtr row = new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride);
        Marshal.Copy(row, dots, y * r.Width, r.Width);
        Marshal.Copy(black, 0, row, r.Width);   // the bitmap itself is black before it is let go of
      }
      b.UnlockBits(d);
    }
    for (int i = 0; i < dots.Length; i++) dots[i] |= unchecked((int)0xFF000000);
    return dots;
  }
}
