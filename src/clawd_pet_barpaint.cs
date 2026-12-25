// Clawd the desktop pet: a painted Claude app (made-up words), for the scenes to look at and for tests. It is never shown on a screen.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class ClaudeLook {
  // chat | home | words | cards | code
  public bool light, arrow, code, banner, soft = true;
  public int seed = 1, attach;
  public float side = 262;
  public string page = "chat";
  // lines typed so far, gap = from the last words of the chat to the box
  public int lines = 0;
  public float gap = 22;
  public double t;
}
static class FakeClaude {
  static readonly Font BODY = new Font("Segoe UI", 14f, GraphicsUnit.Pixel), SMALL =
      new Font("Segoe UI", 12f, GraphicsUnit.Pixel), HEAD =
      new Font("Segoe UI", 17f, FontStyle.Bold, GraphicsUnit.Pixel), MONO =
      new Font("Consolas", 13f, GraphicsUnit.Pixel), BIG = new Font("Georgia", 30f, GraphicsUnit.Pixel);
  static readonly string[] W =
      "the ledge keeps its shape while a window moves and small feet stand on it so we round every corner twice before lunch then test again with rain or snow because a crab likes warm shelves near good words that grow line by line until somebody presses enter".Split(' ');
  static readonly string[] CODE = { "for (int i = 0; i < legs.Length; i++) {",
      "  float lift = Ease(phase + i * 0.25f);", "  legs[i].Step(lift, ground);", "}",
      "return shelf.Top - 3 * unit;", "// round corners push him outward", "if (falling) hop.Down(edge);",
      "body.Settle(0.2f);" };
  class Pal {
    public Color bg, side, box, line, tx, dim, bubble, menu, code;
  }
  static Pal P(bool light) {
    Pal p = new Pal();
    if (light) {
      p.bg = C(250, 249, 245);
      p.side = C(244, 243, 238);
      p.box = C(255, 255, 255);
      p.line = C(222, 220, 212);
      p.tx = C(28, 27, 25);
      p.dim = C(118, 116, 108);
      p.bubble = C(240, 238, 230);
      p.menu = C(255, 255, 255);
      p.code = C(246, 245, 240);
    } else {
      p.bg = C(25, 25, 25);
      p.side = C(20, 20, 20);
      p.box = C(48, 48, 48);
      p.line = C(62, 62, 62);
      p.tx = C(232, 231, 228);
      p.dim = C(150, 148, 142);
      p.bubble = C(40, 40, 40);
      p.menu = C(41, 41, 41);
      p.code = C(33, 33, 33);
    }
    return p;
  }
  static Color C(int r, int g, int b) { return Color.FromArgb(r, g, b); }
  static readonly Color CLAY = Color.FromArgb(217, 119, 87);
  public static Color Bg(bool light) { return P(light).bg; }
  static void Fill(Graphics g, Color c, float x, float y, float w, float h) {
    using (SolidBrush b = new SolidBrush(c))
      g.FillRectangle(b, (int)Math.Round(x), (int)Math.Round(y), (int)Math.Round(w), (int)Math.Round(h));
  }
  static void Box(Graphics g, RectangleF r, float rad, Color fill, Color line) {
    g.SmoothingMode = SmoothingMode.AntiAlias;
    g.PixelOffsetMode = PixelOffsetMode.Half;
    if (line != Color.Empty) {
      using (GraphicsPath p = Ink.Round(r.X, r.Y, r.Width, r.Height, rad))
        using (SolidBrush b = new SolidBrush(line)) g.FillPath(b, p);
      r.Inflate(-1, -1);
      rad = Math.Max(1, rad - 1);
    }
    using (GraphicsPath p = Ink.Round(r.X, r.Y, r.Width, r.Height, rad))
      using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
    g.PixelOffsetMode = PixelOffsetMode.Default;
    g.SmoothingMode = SmoothingMode.None;
  }
  static void T(Graphics g, string s, Font f, Color c, float x, float y) {
    using (SolidBrush b = new SolidBrush(c)) g.DrawString(s, f, b, x, y, StringFormat.GenericTypographic);
  }
  static float Wide(Graphics g, string s, Font f) {
    return g.MeasureString(s, f, 9999, StringFormat.GenericTypographic).Width;
  }
  static string Words(Random R, Graphics g, Font f, float w) {
    string s = "";
    while (true) {
      string n = s + (s == "" ? "" : " ") + W[R.Next(W.Length)];
      if (Wide(g, n, f) > w) return s;
      s = n;
    }
  }

  // r = the window, box = its message box (empty: a page without one), menus = [left, right] from the box's left end
  public static void Draw(Graphics g, RectangleF r, RectangleF box, float rad, ClaudeLook k, List<float[]> menus) {
    Pal p = P(k.light);
    Random R = new Random(k.seed * 131 + 7);
    GraphicsState st = g.Save();
    g.SetClip(r, CombineMode.Intersect);
    g.TextRenderingHint = k.seed % 3 == 0 ? TextRenderingHint.AntiAlias : TextRenderingHint.ClearTypeGridFit;
    g.SmoothingMode = SmoothingMode.None;
    Fill(g, p.bg, r.X, r.Y, r.Width, r.Height);
    float side = r.Width > 700 ? k.side : 0;
    if (side > 0) Chats(g, p, r, side, R);
    T(g, "Claude", SMALL, p.tx, r.X + side + 16, r.Y + 11);
    T(g, "\u2014      \u2610      \u2715", SMALL, p.dim, r.Right - 104, r.Y + 10);
    float cw = box.IsEmpty ? Math.Min(720, r.Width - side - 60) : box.Width, cx = box.IsEmpty ? r.X + side +
        (r.Width - side - cw) / 2 : box.X;
    if (k.page == "home") T(g, "What shall we make today?", BIG, p.tx, cx + 40, box.Y - 70);
    else if (k.page == "cards") Cards(g, p, r, cx, cw, r.Y + 74, R);
    else {
      Chat(g, p, k, cx, cw, r.Y + 44, box.IsEmpty ? r.Bottom - 16 : box.Y - k.gap, R);
      Fill(g, p.bg, r.X + side, r.Y + 34, r.Width - side, 8);
    }
    if (!box.IsEmpty) Message(g, p, box, rad, k, menus, R);
    g.Restore(st);
  }
  // the list on the left
  static void Chats(Graphics g, Pal p, RectangleF r, float side, Random R) {
    Fill(g, p.side, r.X, r.Y, side, r.Height);
    Fill(g, p.line, r.X + side - 1, r.Y, 1, r.Height);
    T(g, "New session", SMALL, p.tx, r.X + 18, r.Y + 56);
    for (int i = 0; i < (int)((r.Height - 170) / 30); i++) {
      float y = r.Y + 96 + i * 30;
      if (i == 2) Box(g, new RectangleF(r.X + 8, y - 5, side - 18, 27), 7, p.bubble, Color.Empty);
      T(g, Words(R, g, SMALL, side - 60), SMALL, i == 2 ? p.tx : p.dim, r.X + 18, y);
    }
  }
  static void Cards(Graphics g, Pal p, RectangleF r, float cx, float cw, float y, Random R) {
    T(g, "Settings", HEAD, p.tx, cx, y);
    y += 40;
    while (y < r.Bottom - 40) {
      float h = 60 + R.Next(5) * 18;
      Box(g, new RectangleF(cx, y, cw, h), 10, p.bubble, p.line);
      T(g, Words(R, g, BODY, cw * 0.5f), BODY, p.tx, cx + 16, y + 12);
      T(g, Words(R, g, SMALL, cw * 0.7f), SMALL, p.dim, cx + 16, y + 34);
      Box(g, new RectangleF(cx + cw - 54, y + 18, 38, 20), 10, CLAY, Color.Empty);
      y += h + 14;
    }
  }
  // from the bottom up
  static void Chat(Graphics g, Pal p, ClaudeLook k, float cx, float cw, float top, float y, Random R) {
    int n = 0;
    bool first = true;
    while (y > top && n++ < 60) {
      int kind = k.page == "code" ? 2 : first ? (k.code ? 2 : 0) : R.Next(8) == 0 ? 1 : R.Next(7) == 0 ? 2 : 0;
      if (first && kind == 0) {
        y -= 18;
        for (int i = 0; i < 4; i++) Box(g, new RectangleF(cx + 4 + i * 24, y + 2, 12, 12), 3, p.bg, p.dim);
        y -= 10;
      }
      first = false;
      if (kind == 1) {
        float bw = 120 + R.Next((int)Math.Max(40, cw * 0.6f - 120));
        int l = 1 + R.Next(3);
        float h = l * 21 + 18;
        y -= h;
        Box(g, new RectangleF(cx + cw - bw, y, bw, h), 12, p.bubble, Color.Empty);
        for (int i = 0; i < l; i++) T(g, Words(R, g, BODY, bw - 30), BODY, p.tx, cx + cw - bw + 14, y + 8 + i * 21);
        y -= 20;
      } else if (kind == 2) {
        int l = 2 + R.Next(6);
        float h = l * 18 + 22;
        y -= h;
        Box(g, new RectangleF(cx, y, cw, h), 8, p.code, p.line);
        for (int i = 0; i < l; i++)
          T(g, CODE[(i + n) % CODE.Length], MONO, i % 3 == 0 ? C(120, 170, 220) : p.tx, cx + 14, y + 10 + i * 18);
        y -= 16;
      } else {
        int l = 1 + R.Next(5);
        y -= l * 22;
        for (int i = 0; i < l; i++)
          T(g, Words(R, g, BODY, i == l - 1 ? cw * (0.2f + 0.7f * (float)R.NextDouble()) : cw - 6), BODY, p.tx, cx +
              2, y + i * 22);
        y -= 14;
        if (R.Next(5) == 0) {
          y -= 26;
          T(g, Words(R, g, HEAD, cw * 0.4f), HEAD, p.tx, cx + 2, y);
          y -= 10;
        }
      }
    }
  }
  static void Message(Graphics g, Pal p, RectangleF box, float rad, ClaudeLook k, List<float[]> menus, Random R) {
    if (k.arrow) {
      RectangleF a = new RectangleF(box.X + box.Width / 2 - 16, box.Y - 44, 32, 32);
      Box(g, a, 16, p.menu, p.line);
      T(g, "\u2193", BODY, p.tx, a.X + 11, a.Y + 6);
    }
    if (k.banner) {
      Box(g, new RectangleF(box.X + 14, box.Y - 34, box.Width - 28, 40), 10, p.bubble, p.line);
      T(g, Words(R, g, SMALL, box.Width * 0.6f), SMALL, p.dim, box.X + 28, box.Y - 26);
    }
    // a soft shadow
    if (k.soft) {
      g.SmoothingMode = SmoothingMode.AntiAlias;
      for (int i = 5; i > 0; i--)
        using (GraphicsPath q = Ink.Round(box.X - i, box.Y - i + 3, box.Width + 2 * i, box.Height + 2 * i, rad + i))
          using (SolidBrush b = new SolidBrush(Color.FromArgb(k.light ? 2 : 4, 0, 0, 0))) g.FillPath(b, q);
      g.SmoothingMode = SmoothingMode.None;
    }
    // plus
    Box(g, box, rad, p.box, p.line);
    float my = box.Bottom - 18;
    Fill(g, p.tx, box.X + 14, my, 11, 1);
    Fill(g, p.tx, box.X + 19, my - 5, 1, 11);
    // send, mic
    Box(g, new RectangleF(box.Right - 34, my - 13, 26, 26), 8, CLAY, Color.Empty);
    T(g, "\u2191", BODY, Color.White, box.Right - 25, my - 10);
    Box(g, new RectangleF(box.Right - 56, my - 7, 7, 11), 3.5f, p.dim, Color.Empty);
    bool low = box.Height < 46;
    float ty = box.Y + 9, tx = low ? box.X + 38 : box.X + 16;
    for (int i = 0; i < k.attach; i++) {
      Box(g, new RectangleF(box.X + 12 + i * 92, box.Y + 10, 84, 58), 8, p.bg, p.line);
      T(g, "notes.txt", SMALL, p.dim, box.X + 20 + i * 92, box.Y + 44);
    }
    if (k.attach > 0) ty += 66;
    if (k.lines <= 0) T(g, "Type / for commands", BODY, p.dim, tx, ty);
    else {
      int fit = (int)Math.Max(1, (box.Bottom - ty - (low ? 6 : 28)) / 20), i0 = Math.Max(0, k.lines - fit);
      for (int i = i0; i < k.lines; i++) {
        Random q = new Random(k.seed * 7 + i);
        float y = ty + (i - i0) * 20;
        string s = Words(q, g, BODY, box.Right - tx - (low ? 70 : 24));
        if (i == k.lines - 1) {
          s = s.Substring(0, Math.Min(s.Length, 4 + (int)(k.t * 9) % 46));
          if (k.t * 2 % 1 < 0.6) Fill(g, p.tx, tx + 2 + Wide(g, s, BODY), y + 1, 1, 17);
        }
        T(g, s, BODY, p.tx, tx, y);
      }
    }
    if (k.page != "home") {
      float by = box.Bottom + 8;
      T(g, "some-folder", SMALL, p.dim, box.X + 6, by);
      T(g, "Local", SMALL, p.dim, box.X + 104, by);
      T(g, "Ask first", SMALL, p.dim, box.Right - 190, by);
      T(g, "The big model", SMALL, p.dim, box.Right - 88, by);
    }
    if (menus != null)
      foreach (float[] m in menus) {
        float h = 210, bw = m[1] - m[0], x = box.X + m[0], y = box.Y - 7 - h;
        Box(g, new RectangleF(x, y, bw, h), 10, p.menu, p.line);
        for (int i = 0; i < 6; i++) {
          if (i == 1) Box(g, new RectangleF(x + 5, y + 7 + i * 33, bw - 10, 30), 6, p.line, Color.Empty);
          T(g, Words(R, g, BODY, bw * 0.7f), BODY, p.tx, x + 16, y + 13 + i * 33);
        }
      }
  }
}

// a painted desktop for the eye
class PaintSrc : IBarSrc {
  public readonly int W, H;
  public readonly Bitmap bmp;
  public double now = 1000;
  public List<PetWin> wins = new List<PetWin>();
  public Rectangle all;
  int[] px, buf;
  int gw, gh;
  public int grabs, wipes;
  public long area;
  public PaintSrc(int w, int h) {
    W = w;
    H = h;
    all = new Rectangle(0, 0, w, h);
    bmp = new Bitmap(w, h, PixelFormat.Format32bppRgb);
    px = new int[w * h];
  }
  // the picture is ready
  public void Take() {
    BitmapData d = bmp.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
    Pixels.Read(d.Scan0, px, 0, W * H);
    bmp.UnlockBits(d);
  }
  public bool veil;
  public bool Veil(RectangleF at) { return veil; }
  public double Now { get { return now; } }
  public Rectangle All { get { return all; } }
  public List<PetWin> Windows() { return new List<PetWin>(wins); }
  public RectangleF Bounds(IntPtr h) {
    foreach (PetWin w in wins) if (w.h == h) return w.r;
    return RectangleF.Empty;
  }
  public int[] Grab(Rectangle g) {
    grabs++;
    area += g.Width * g.Height;
    gw = g.Width;
    gh = g.Height;
    if (buf == null || buf.Length < gw * gh) buf = new int[gw * gh];
    for (int y = 0; y < gh; y++) Array.Copy(px, (g.Y - all.Y + y) * W + g.X - all.X, buf, y * gw, gw);
    return buf;
  }
  public void Wipe() {
    wipes++;
    if (buf != null) Array.Clear(buf, 0, buf.Length);
  }
  public bool Clean {
    get {
      if (buf == null) return true;
      foreach (int v in buf) if (v != 0) return false;
      return true;
    }
  }
  public static PetWin Win(int h, RectangleF r, bool claude) {
    PetWin w = new PetWin();
    w.h = (IntPtr)h;
    w.r = r;
    w.claude = claude;
    w.perchable = true;
    w.title = "x";
    return w;
  }
}
