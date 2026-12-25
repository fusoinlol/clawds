// Clawd the desktop pet: drawing. The same pixel character as on the place below the screen (colours, eyes, hats, props, drop shadow), but
// built from a box that really turns, with limbs that reach. Everything is drawn in screen pixels; the caller has already
// moved the picture's origin. Also speech bubbles, little effects and the things it holds.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

// a little effect (dust, hearts, notes...), in screen pixels
class PFx {
  public string k, txt;
  public float x, y, vx, vy, g, life, size = 1, rot, drag, floor = float.NaN, a0 = 1;
  public double t0;
  public Color col;
  public bool wob;
  public int own, px = 1;
  public float z = 1;
  public Mon mon;
}

// shared paint box
static class Ink {
  public static Color Hex(string h) { return ColorTranslator.FromHtml(h); }
  public static readonly Color OR = Hex("#F2842B"), OR_D = Hex("#C9631A"), OR_L = Hex("#FFA24D"), INK =
      Hex("#141414"), BLUSH = Hex("#FF7A9A"), SIDE_L = Hex("#DD7623"), SIDE_R = Hex("#CC651B"), FAR = Hex("#B25511");
  static readonly Dictionary<int, SolidBrush> brushes = new Dictionary<int, SolidBrush>();
  public static bool shadow;
  public static SolidBrush B(Color c) {
    if (shadow) c = Color.Black;
    int k = c.ToArgb();
    SolidBrush b;
    if (!brushes.TryGetValue(k, out b)) {
      if (brushes.Count > 1500) brushes.Clear();
      b = new SolidBrush(c);
      brushes[k] = b;
    }
    return b;
  }
  static readonly Dictionary<string, Color> names = new Dictionary<string, Color>();
  public static Color H(string h) {
    Color c;
    if (!names.TryGetValue(h, out c)) {
      c = Hex(h);
      names[h] = c;
    }
    return c;
  }
  public static Color A(Color c, float a) { return Color.FromArgb((int)(Math.Max(0, Math.Min(1, a)) * c.A), c); }
  public static Color Mix(Color a, Color b, float k) {
    k = Math.Max(0, Math.Min(1, k));
    return Color.FromArgb(a.A + (int)((b.A - a.A) * k), a.R + (int)((b.R - a.R) * k), a.G + (int)((b.G - a.G) * k),
        a.B + (int)((b.B - a.B) * k));
  }
  public static void R(Graphics g, Color c, float x, float y, float w, float h) {
    if (w > 0 && h > 0) g.FillRectangle(B(c), x, y, w, h);
  }
  public static void R(Graphics g, string c, float x, float y, float w, float h) { R(g, H(c), x, y, w, h); }
  public static void Poly(Graphics g, Color c, params float[] xy) {
    PointF[] p = new PointF[xy.Length / 2];
    for (int i = 0; i < p.Length; i++) p[i] = new PointF(xy[i * 2], xy[i * 2 + 1]);
    g.FillPolygon(B(c), p);
  }
  public static void Poly(Graphics g, string c, params float[] xy) { Poly(g, H(c), xy); }
  public static void Circ(Graphics g, Color c, float x, float y, float r) {
    g.FillEllipse(B(c), x - r, y - r, r * 2, r * 2);
  }
  public static void Circ(Graphics g, string c, float x, float y, float r) { Circ(g, H(c), x, y, r); }
  public static void Line(Graphics g, Color c, float w, float x0, float y0, float x1, float y1) {
    Line(g, c, w, x0, y0, x1, y1, false);
  }
  public static void Line(Graphics g, Color c, float w, float x0, float y0, float x1, float y1, bool round) {
    using (Pen p = new Pen(shadow ? Color.Black : c, w)) {
      if (round) p.StartCap = p.EndCap = LineCap.Round;
      g.DrawLine(p, x0, y0, x1, y1);
    }
  }
  public static GraphicsPath Round(float x, float y, float w, float h, float r) {
    r = Math.Min(r, Math.Min(w, h) / 2);
    GraphicsPath p = new GraphicsPath();
    p.AddArc(x, y, r * 2, r * 2, 180, 90);
    p.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
    p.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90);
    p.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);
    p.CloseFigure();
    return p;
  }
  public static void RR(Graphics g, Color c, float x, float y, float w, float h, float r) {
    if (w <= 0 || h <= 0) return;
    using (GraphicsPath p = Round(x, y, w, h, r)) g.FillPath(B(c), p);
  }
  public static void RR(Graphics g, string c, float x, float y, float w, float h, float r) {
    RR(g, H(c), x, y, w, h, r);
  }
  public static void Star(Graphics g, float x, float y, float r, Color c) {
    Poly(g, c, x, y - r, x + r * 0.3f, y - r * 0.3f, x + r, y, x + r * 0.3f, y + r * 0.3f, x, y + r, x - r * 0.3f,
        y + r * 0.3f, x - r, y, x - r * 0.3f, y - r * 0.3f);
  }
  // round things made of whole picture pixels: x, y = the middle on the screen, r = half as wide in picture pixels, p = one of them on the screen
  static int Chord(float r, float j) {
    float d = r * r - j * j;
    return d <= 0 ? 0 : (int)Math.Round(Math.Sqrt(d));
  }
  public static void Disc(Graphics g, Color c, float x, float y, int r, int p) {
    x = (float)Math.Round(x);
    y = (float)Math.Round(y);
    if (r < 1) {
      R(g, c, x, y, p, p);
      return;
    }
    for (int j = -r; j < r; j++) {
      int w = Chord(r, j + 0.5f);
      R(g, c, x - w * p, y + j * p, 2 * w * p, p);
    }
  }
  public static void Hoop(Graphics g, Color c, float x, float y, int r, int thick, int p) {
    x = (float)Math.Round(x);
    y = (float)Math.Round(y);
    if (r < 1) {
      R(g, c, x, y, p, p);
      return;
    }
    for (int j = -r; j < r; j++) {
      int w = Chord(r, j + 0.5f), v = Math.Min(w - 1, Chord(r - thick, j + 0.5f));
      if (w < 1) continue;
      if (v < 1) {
        R(g, c, x - w * p, y + j * p, 2 * w * p, p);
        continue;
      }
      R(g, c, x - w * p, y + j * p, (w - v) * p, p);
      R(g, c, x + v * p, y + j * p, (w - v) * p, p);
    }
  }
  // a board with stepped round corners; w, h, r in picture pixels
  public static void Board(Graphics g, Color c, float x, float y, int w, int h, int r, int p) {
    r = Math.Min(r, Math.Min(w, h) / 2);
    for (int j = 0; j < r; j++) {
      int o = r - Chord(r, r - j - 0.5f);
      R(g, c, x + o * p, y + j * p, (w - 2 * o) * p, p);
      R(g, c, x + o * p, y + (h - 1 - j) * p, (w - 2 * o) * p, p);
    }
    R(g, c, x, y + r * p, w * p, (h - 2 * r) * p);
  }
  // pixel pictures: rows of letters, one letter per pixel ('.' = empty), centred on 0,0; px = size of one pixel
  static readonly Dictionary<string, Bitmap> sprites = new Dictionary<string, Bitmap>();
  public static readonly Dictionary<char, Color> PAL = MakePal();
  static Dictionary<char, Color> MakePal() {
    string[] a = { "k#1B1B22", "K#3A3A46", "g#7D8494", "G#B9C0CC", "w#FFFFFF", "W#E6EAF2", "r#E5484D", "R#A82E36",
        "o#F2842B", "O#C9631A", "y#FFD25A", "Y#D9A32E", "n#3DBA70", "N#23814A", "b#4C8DFF", "B#2A5BC4", "c#8CE0FF",
        "C#4FB3DC", "p#C77DFF", "P#8A4FC4", "m#FF8FB1", "M#D9557F", "t#C68A4C", "T#8A5A2B", "d#5A3A1E", "s#F3D9B1",
        "S#D9B98A", "e#8CFF7A", "l#FFF4D6", "v#6A4FD0", "i#26324F", "a#B5EFE0", "f#FFB3C7", "h#FFA24D", "z#9AD0B0",
        "x#FF6A3D" };
    Dictionary<char, Color> d = new Dictionary<char, Color>();
    foreach (string x in a) d[x[0]] = Hex(x.Substring(1));
    return d;
  }
  public static Bitmap Sprite(string rows) { return Sprite(rows, false, Color.Empty); }
  // "1" in a picture takes the colour given here
  public static Bitmap Sprite(string rows, bool flip, Color one) {
    string key = (shadow ? "#" : "") + (flip ? "<" : "") + (one.A == 0 && one.R == 0 ? "" : one.ToArgb() + ":") +
        rows;
    Bitmap b;
    if (sprites.TryGetValue(key, out b)) return b;
    if (sprites.Count > 900) {
      foreach (Bitmap x in sprites.Values) x.Dispose();
      sprites.Clear();
    }
    string[] r = rows.Split('/');
    int w = 0;
    foreach (string x in r) w = Math.Max(w, x.Length);
    b = new Bitmap(w, r.Length, PixelFormat.Format32bppPArgb);
    for (int j = 0; j < r.Length; j++)
      for (int i = 0; i < r[j].Length; i++) {
        Color c;
        char ch = r[j][i];
        if (ch == '.' || ch == ' ') continue;
        if (ch == '1') c = one.A < 255 || r.Length < 4 ? one : Lit(one, r, i, j);
        else if (!PAL.TryGetValue(ch, out c)) continue;
        b.SetPixel(flip ? w - 1 - i : i, j, shadow ? Color.Black : c);
      }
    sprites[key] = b;
    return b;
  }
  // hearts, notes, stars: lighter where the light comes from (up and to the left), darker on the other side
  static bool In(string[] r, int i, int j) {
    return j >= 0 && j < r.Length && i >= 0 && i < r[j].Length && r[j][i] == '1';
  }
  static Color Lit(Color c, string[] r, int i, int j) {
    bool up = !In(r, i, j - 1), dn = !In(r, i, j + 1), le = !In(r, i - 1, j), ri = !In(r, i + 1, j);
    return up && !dn && !ri ? Mix(c, Color.White, 0.5f) : (dn || ri) && !up && !le
        ? Mix(c, Color.FromArgb(40, 10, 60), 0.3f) : c;
  }
  public static bool Tilted(Graphics g) {
    using (Matrix m = g.Transform) {
      float[] e = m.Elements;
      return Math.Abs(e[1]) > 0.002f || Math.Abs(e[2]) > 0.002f;
    }
  }
  // a picture with its top left corner at x, y; e = screen pixels per picture pixel. Crisp unless the paper is turned.
  public static void Spr(Graphics g, string rows, float x, float y, float e, bool flip) {
    Spr(g, rows, x, y, e, flip, Color.Empty);
  }
  public static void Spr(Graphics g, string rows, float x, float y, float e, bool flip, Color one) {
    Bitmap b = Sprite(rows, flip, one);
    InterpolationMode im = g.InterpolationMode;
    PixelOffsetMode pm = g.PixelOffsetMode;
    bool tilt = Tilted(g);
    g.InterpolationMode = tilt ? InterpolationMode.HighQualityBilinear : InterpolationMode.NearestNeighbor;
    g.PixelOffsetMode = PixelOffsetMode.Half;
    if (!tilt) {
      x = (float)Math.Round(x);
      y = (float)Math.Round(y);
    }
    g.DrawImage(b, new RectangleF(x, y, b.Width * e, b.Height * e), new RectangleF(0, 0, b.Width, b.Height),
        GraphicsUnit.Pixel);
    g.InterpolationMode = im;
    g.PixelOffsetMode = pm;
  }
  // a named picture, held at its anchor
  public static void Art1(Graphics g, string name, float x, float y, float e, bool flip) {
    Art1(g, name, x, y, e, flip, Color.Empty);
  }
  public static void Art1(Graphics g, string name, float x, float y, float e, bool flip, Color one) {
    Pic p = Art.Get(name);
    if (p == null) return;
    Spr(g, p.rows, x - (flip ? p.w - p.ax : p.ax) * e, y - p.ay * e, e, flip, one);
  }
  public static void Pix(Graphics g, string rows, float cx, float cy, float px) {
    Bitmap b = Sprite(rows);
    Spr(g, rows, cx - b.Width * px / 2, cy - b.Height * px / 2, px, false);
  }
  // words
  static FontFamily Fam(params string[] n) {
    foreach (string x in n) try { return new FontFamily(x); } catch { }
    return FontFamily.GenericSansSerif;
  }
  public static readonly FontFamily UI = Fam("Segoe UI"), SEMI = Fam("Segoe UI Semibold", "Segoe UI");
  static readonly Dictionary<string, Font> fonts = new Dictionary<string, Font>();
  public static Font F(float px, bool semi) {
    string k = px.ToString("0.0") + semi;
    Font f;
    if (!fonts.TryGetValue(k, out f)) {
      f = new Font(semi ? SEMI : UI, px, FontStyle.Regular, GraphicsUnit.Pixel);
      fonts[k] = f;
    }
    return f;
  }
  static readonly Graphics mg = Graphics.FromImage(new Bitmap(4, 4));
  static readonly StringFormat sf = new StringFormat(StringFormat.GenericTypographic) { FormatFlags =
      StringFormatFlags.MeasureTrailingSpaces };
  public static SizeF Measure(string t, Font f) {
    mg.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
    return mg.MeasureString(t, f, 4000, sf);
  }
  public static void Text(Graphics g, string t, Font f, Color c, float x, float y) {
    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
    g.DrawString(t, f, B(c), x, y, sf);
  }
}

// what it says: a small solid bubble (readable on any window), one at a time
class Bubble {
  public List<string> lines = new List<string>();
  public string text;
  public double t0, until;
  public int style;
  public float w, h, fs;
  public Spring px = new Spring(0), py = new Spring(0);
  public bool placed;
  public int side = -1;
  public double chosen;
  public bool loose, over;
  public RectangleF r;
  public RectangleF Room(double now) {
    bool pop = now - t0 < 0.2;
    return RectangleF.Inflate(r, 8 + (pop ? w * 0.08f : 0), 12 + (pop ? h * 0.08f : 0));
  }
}

partial class Buddy {
  public Bubble bub;
  public double saidAt = -99;
  // screen pixels per picture pixel
  public int e { get { return EOf(u); } }
  public bool must;
  public bool Say(string text) { return Say(text, 0); }
  // style: 0 = talking, 1 = loud, 2 = quiet. True = the words are there to be read
  public bool Say(string text, int style) {
    if (K.Echo(this) || K.FullQuiet(this, style)) return false;
    if (string.IsNullOrEmpty(text) || (!K.C.talk && style != 1)) return false;
    double t = K.tNow;
    if (style != 1 && !must && K.Quiet(this)) return false;
    bool later;
    if (!Manners(text, style, out later)) return later;
    saidIn = act;
    Bubble b = new Bubble();
    string said = text;
    text = K.Named(text);
    b.text = text;
    b.style = style;
    b.t0 = t;
    b.until = t + 1.2 + text.Length * 0.055;
    b.fs = (style == 1 ? 13 : style == 2 ? 11 : 12) * (e == 1 ? 1 : 1 + (e - 1) * 0.35f);
    Font f = Ink.F(b.fs, true);
    // even lines, no word left alone on the last one
    float max = b.fs * 12.5f;
    b.lines = Break(text, f, max);
    if (b.lines.Count > 1)
      for (float m = max - 4; m > 40; m -= 4) {
        List<string> l2 = Break(text, f, m);
        if (l2.Count > b.lines.Count) break;
        b.lines = l2;
      }
    foreach (string l in b.lines) b.w = Math.Max(b.w, Ink.Measure(l, f).Width);
    b.w = (float)Math.Ceiling(b.w + b.fs * 1.05f);
    b.h = (float)Math.Ceiling(b.lines.Count * b.fs * 1.25f + b.fs * 0.5f);
    bub = b;
    saidAt = t;
    K.Shown(this, said);
    if (K.Film.Mum(said)) Log("say (about the film)");
    else {
      K.Heard(this, said);
      Log("say " + text);
    }
    return true;
  }
  static List<string> Break(string text, Font f, float max) {
    List<string> r = new List<string>();
    string line = "";
    foreach (string w in text.Split(' ')) {
      string n = line == "" ? w : line + " " + w;
      if (line != "" && Ink.Measure(n, f).Width > max) {
        r.Add(line);
        line = w;
      } else line = n;
    }
    r.Add(line);
    return r;
  }
  // his highest point, also when he lies on his back (then he is taller than when he stands)
  float HeadTopY {
    get { return Math.Min(Head.y, Centre.y - Math.Max(4, 7.6f * Math.Abs(Sin2(rot.x * 0.01745f))) * u); }
  }
  // how far what he wears and holds goes above his head
  float HatTop {
    get {
      string h = P.cap ? "nightcap" : HatNow;
      return (h == null ? 0 : Things.Tall(h)) + (P.over != null ? overH >= 0 ? overH : 13 * e / u : 0) +
          (P.on1 && surf == "held" ? 0 : P.a1 > 1.5f && P.turn < 30 ? 2 * e / u : 0) +
          (P.h1 == "umbrella" ? 12 : P.h1 == "balloon" ? 18 : 0) * e / u + Above1 + K.Box.TopLoad(this);
    }
  }
  // and the big horn he stands in
  float Above1 {
    get {
      float a = 0;
      for (int i = 0; i < stuff.Count; i++) {
        Thing t = stuff[i] as Thing;
        if (t != null && !t.gone && t.above > a) a = t.above;
      }
      return a;
    }
  }
  public string HatNow { get { return P.cap ? "nightcap" : K.HatFor(this); } }

  // picks the place for the bubble: above the head if it can, never over the line being typed, the other Clawd, or off the screen
  PointF BubSpot(Bubble b, V hd, float hw, float gap, int k) {
    float x = k == 0 ? hd.x - b.w / 2 : k == 1 ? hd.x - b.w * 0.2f : k == 2 ? hd.x - b.w * 0.8f
        : (k == 3) == (dir > 0) ? hd.x + hw + gap * 0.6f : hd.x - hw - gap * 0.6f - b.w;
    return new PointF(x, k < 3 ? hd.y - gap - b.h : Centre.y - b.h / 2 - 3 * u);
  }
  void PlaceBubble(float dt) {
    Pending();
    Bubble b = bub;
    if (b == null) return;
    gone0 = K.tNow;
    if (K.tNow > b.until + 0.14) {
      bub = null;
      return;
    }
    if (b.loose) {
      b.r.Y -= 16 * dt * (float)Math.Exp(-(K.tNow - b.t0) * 2);
      return;
    }
    V hd = new V(Centre.x, HeadTopY - HatTop * u);
    float gap = 6 + 2 * e, hw = 10.5f * u;
    int best = 0;
    float bs = 1e9f;
    List<RectangleF> av = K.Avoid(this);
    if (b.side < 0 || K.tNow - b.chosen > 0.35) {
      for (int k = 0; k < 5; k++) {
        PointF q = BubSpot(b, hd, hw, gap, k);
        RectangleF r = new RectangleF(q.X, q.Y, b.w, b.h);
        float bad = k * 6 + (k > 2 ? 30 : 0);
        if (k == b.side) bad -= 25;
        bad += 4 * (Math.Max(0, mon.work.Left + 4 - r.Left) + Math.Max(0, r.Right - mon.work.Right + 4) +
            Math.Max(0, mon.scr.Top + 4 - r.Top) + Math.Max(0, r.Bottom - mon.ground));
        foreach (RectangleF a in av) {
          RectangleF i = RectangleF.Intersect(a, r);
          if (!i.IsEmpty && i.Height > e + 5) bad += 60 + (float)Math.Sqrt(i.Width * i.Height) * 3;
        }
        if (bad < bs) {
          bs = bad;
          best = k;
        }
      }
      if (best != b.side) b.chosen = K.tNow;
      b.side = best;
    }
    PointF bp = BubSpot(b, hd, hw, gap, b.side);
    float cx = Cl(bp.X, mon.work.Left + 3, mon.work.Right - b.w - 3), low = mon.ground - b.h - 3 * e, cy =
        Math.Max(mon.scr.Top + 3, Math.Min(low, bp.Y));
    if (!b.placed) {
      b.placed = true;
      b.px.Snap(cx - hd.x);
      b.py.Snap(cy - hd.y);
    } else {
      b.px.To(cx - hd.x, 6, 0.9f, dt);
      b.py.To(cy - hd.y, 6, 0.9f, dt);
    }
    // too fast to read along: the words stay hanging where he said them
    b.r = new RectangleF((float)Math.Round(hd.x + b.px.x), (float)Math.Round(Math.Min(low, hd.y + b.py.x)), b.w, b.h);
    if (ball && VX * VX + VY * VY > 420 * 420) {
      b.loose = true;
      b.until = Math.Min(b.until, Math.Max(K.tNow + 0.5, b.t0 + 1.3));
    }
  }
  void DrawBubble(Graphics g) {
    Bubble b = bub;
    if (b == null || !b.placed) return;
    float a = (float)(K.tNow - b.t0), o = (float)(K.tNow - b.until);
    float k = a < 0.18f ? 1 - (float)(Math.Exp(-a * 24) * Math.Cos(a * 26)) : 1;
    if (o > 0) k = 1 - o / 0.14f;
    if (k <= 0.05f) return;
    RectangleF r = b.r;
    V hd = new V(Centre.x, HeadTopY - HatTop * u);
    bool side = r.Bottom > hd.y + 2 * u;
    PointF tip = side ? new PointF(r.Left > Centre.x ? Centre.x + 9.6f * u : Centre.x - 9.6f * u, Centre.y - 2 * u)
        : new PointF((float)Math.Round(hd.x), (float)Math.Round(hd.y - 1.5f));
    float far = 9 + 5 * e;
    if (b.loose) {
      side = false;
      tip = new PointF(Cl(Centre.x, r.Left + 10, r.Right - 10), r.Bottom + 6);
    } else if (side) {
      if (r.Left > Centre.x) tip.X = Math.Max(tip.X, r.Left - far);
      else tip.X = Math.Min(tip.X, r.Right + far);
    } else tip.Y = Math.Min(tip.Y, r.Bottom + far);
    GraphicsState st = g.Save();
    g.SmoothingMode = SmoothingMode.None;
    g.PixelOffsetMode = PixelOffsetMode.Half;
    int p = e;
    k = Math.Min(1.08f, k);
    Color fill = Ink.H("#FFFDF9"), low = Ink.H("#ECE6DA"), edge = b.style == 1 ? Ink.OR_D : Ink.H("#23232B"), sh =
        Color.FromArgb(70, 0, 0, 0);
    int bw = Math.Max(4, (int)Math.Ceiling(r.Width * k / p)), bh = Math.Max(4, (int)Math.Ceiling(r.Height * k / p)),
        cr = Math.Min(4, bh / 2);
    float X = (float)Math.Round(tip.X + (r.X - tip.X) * k), Y = (float)Math.Round(tip.Y + (r.Y - tip.Y) * k);
    if (k == 1) {
      X = r.X;
      Y = r.Y;
    }
    Ink.Board(g, sh, X, Y, bw + 2, bh + 2, cr + 1, p);
    Ink.Board(g, edge, X - p, Y - p, bw + 2, bh + 2, cr + 1, p);
    Ink.Board(g, fill, X, Y, bw, bh, cr, p);
    Ink.R(g, low, X + (cr - 1) * p, Y + (bh - 1) * p, (bw - 2 * cr + 2) * p, p);
    // the tail: a row at a time, one picture pixel narrower toward its tip
    float along = side ? Math.Abs(tip.X - (r.Left > Centre.x ? X : X + bw * p)) : tip.Y - (Y + bh * p);
    int n = Math.Max(2, (int)Math.Round(along / p));
    float t0 = side ? Cl(tip.Y, Y + (cr + 3) * p, Y + (bh - cr - 3) * p)
        : Cl(tip.X, X + (cr + 4) * p, X + (bw - cr - 4) * p), t1 = side ? tip.Y : tip.X, o0 = side ? Y : X;
    bool right = r.Left > Centre.x;
    for (int pass = 0; pass < 2; pass++)
      for (int j = -1; j <= n; j++) {
        float q = Math.Max(0, (j + 0.5f) / n), c = (t0 + (t1 - t0) * Math.Min(1, q) - o0) / p, hw =
            (1 - q) * (side ? 2.4f : 3.0f);
        int c0 = Rd(c - hw), c1 = Math.Max(c0, Rd(c + hw));
        if (pass == 0) {
          if (j < 0) continue;
          c0--;
          c1++;
        } else if (j >= n - 1 || c1 <= c0) continue;
        if (j == n) {
          c0 = Rd(c);
          c1 = c0 + 1;
        }
        Color col = pass == 0 ? edge : fill;
        if (side) Ink.R(g, col, right ? X - (j + 1) * p : X + (bw + j) * p, Y + c0 * p, p, (c1 - c0) * p);
        else Ink.R(g, col, X + c0 * p, Y + (bh + j) * p, (c1 - c0) * p, p);
      }
    if (k < 0.9f) {
      g.Restore(st);
      return;
    }
    if (k != 1) {
      r.X = X + (bw * p - r.Width) / 2;
      r.Y = Y + (bh * p - r.Height) / 2;
    }
    Font f = Ink.F(b.fs, true);
    for (int i = 0; i < b.lines.Count; i++) {
      float lw = Ink.Measure(b.lines[i], f).Width;
      Ink.Text(g, b.lines[i], f, b.style == 2 ? Ink.H("#5B5B66") : b.style == 1 ? Ink.H("#A8410C")
          : Ink.H("#1C1C22"), (float)Math.Round(r.X + (r.Width - lw) / 2),
          (float)Math.Round(r.Y + b.fs * 0.17f + i * b.fs * 1.25f));
    }
    g.Restore(st);
  }

  // ---------- the picture ----------
  static readonly ImageAttributes shAttr = MakeShadowAttr();
  static ImageAttributes MakeShadowAttr() {
    ImageAttributes a = new ImageAttributes();
    ColorMatrix m = new ColorMatrix();
    m.Matrix00 = m.Matrix11 = m.Matrix22 = 0;
    m.Matrix33 = 0.34f;
    a.SetColorMatrix(m);
    return a;
  }
  public RectangleF Bounds() {
    float m = 17 * u, top = Math.Max(m, 9 * u + HatTop * u + 8 * u);
    RectangleF r = RectangleF.FromLTRB(Centre.x - m, Centre.y - top, Centre.x + m,
        Math.Max(Centre.y + m, surf == "ground" ? mon.ground : 0));
    if (P.h1 != null || P.h0 != null || P.prop != null || P.on0 || P.on1) r.Inflate(9 * u, 7 * u);
    if (ball) {
      r.Inflate(6 * u, 4 * u);
      for (int k = 0; k < TN && k < trN; k++) {
        int i = (trN - 1 - k) % TN;
        if (K.tNow - trT[i] > 0.06) break;
        r = RectangleF.Union(r, new RectangleF(trX[i] - 8 * u, trY[i] - 8 * u, 16 * u, 16 * u));
      }
    }
    if (P.line.X != 0) r = RectangleF.Union(r, new RectangleF(P.line.X - 8 * e, P.line.Y - 8 * e, 16 * e, 16 * e));
    if (bub != null && bub.placed && !bub.loose && !bub.over) r = RectangleF.Union(r, bub.Room(K.tNow));
    if (rope.on) {
      foreach (V p in rope.p) r = RectangleF.Union(r, new RectangleF(p.x - 3 * u, p.y - 3 * u, 6 * u, 6 * u));
      if (rope.hooked)
        r = RectangleF.Union(r, new RectangleF(rope.hook.x - 4 * u, rope.hook.y - 4 * u, 8 * u, 8 * u));
    }
    return r;
  }
  static int Rd(float v) { return (int)Math.Round(v); }
  public void Draw(Graphics g, bool insideHome) {
    if (surf == "none") return;
    g.SmoothingMode = SmoothingMode.AntiAlias;
    g.PixelOffsetMode = PixelOffsetMode.Half;
    Render();
    // contact shadow, smaller and fainter the higher it is; on the same grid as he is
    if (surf != "wall" && !insideHome) {
      float sf = K.SurfaceUnder(this), above = Math.Max(0, sf - (OnSurf ? FeetY() : Y));
      if (surf == "win" && dyS.x < 0.5f) above = 0;
      if (above < 60 * u && sf < K.bezelY + 1) {
        float k = 1 - above / (60 * u), w = (HalfW * 2 + 3) * u * (0.45f + 0.55f * k);
        Ink.shadow = false;
        g.SmoothingMode = SmoothingMode.None;
        int x0 = oX + Rd((Centre.x - w / 2 - oX) / e) * e, x1 = oX + Rd((Centre.x + w / 2 - oX) / e) * e;
        Ink.R(g, Color.FromArgb((int)(70 * k), 0, 0, 0), x0 + 2 * e, sf - 1 * e, x1 - x0 - 4 * e, e);
        if (above > 2) Ink.R(g, Color.FromArgb((int)(40 * k), 0, 0, 0), x0, sf - e, x1 - x0, e);
      }
    }
    if (rope.on) DrawRope(g);
    Streak(g);
    // the place below the screen's drop shadow: the same silhouette in black, one pixel down and to the right
    GraphicsState st = g.Save();
    g.PixelOffsetMode = PixelOffsetMode.Half;
    g.InterpolationMode = InterpolationMode.NearestNeighbor;
    GraphicsState s2 = g.Save();
    if (OnSurf) g.IntersectClip(new RectangleF(Centre.x - 600, Centre.y - 600, 1200, 600 + Y - Centre.y));
    Rectangle src = new Rectangle(oL, oT, oR - oL + 1, oB - oT + 1);
    if (oR >= oL) {
      g.DrawImage(outBmp, new Rectangle(oX + oL * e + e, oY + oT * e + e, src.Width * e, src.Height * e), src.X,
          src.Y, src.Width, src.Height, GraphicsUnit.Pixel, shAttr);
      g.Restore(s2);
      g.DrawImage(outBmp, new Rectangle(oX + oL * e, oY + oT * e, src.Width * e, src.Height * e), src,
          GraphicsUnit.Pixel);
    }
    g.Restore(st);
    Overhead(g);
  }

  // ---------- one grid ----------
  // He is drawn upright, limbs, hat, things in his hands and all, on a small sheet where one pixel is one picture pixel,
  // whatever his size on the screen; the sheet is then shown e times bigger with hard edges. So he and everything on him share
  // one grid. Leaning, tumbling, squashing: the sheet is read back pixel by pixel through the turn (every pixel takes the colour
  // most of it covers, nothing is ever blended), in steps of a sixteenth of a turn while he tumbles, like turned poses drawn by
  // hand. The face is stamped on last, so it stays whole.
  static Bitmap inBmp, outBmp;
  static Graphics inG;
  static int[] inPx, outPx;
  static int SZ;
  int oX, oY, oL, oT, oR, oB;
  struct Stamp {
    public string rows;
    public float x, y;
    public bool flip;
    public Color one;
  }
  readonly List<Stamp> stamps = new List<Stamp>();
  bool stamping;
  void Face1(Graphics g, string rows, float x, float y, float p, bool flip) {
    if (!stamping) {
      Ink.Spr(g, rows, x, y, p, flip);
      return;
    }
    Bitmap b = Ink.Sprite(rows, flip, Color.Empty);
    Stamp q = new Stamp();
    q.rows = rows;
    q.flip = flip;
    q.x = Rd(hipPt.x) + x + b.Width * p / 2f;
    q.y = Rd(hipPt.y) + y + b.Height * p / 2f;
    stamps.Add(q);
  }
  static readonly Dictionary<string, int[]> turned = new Dictionary<string, int[]>();
  // eyes and mouths that lose their shape when they are turned by 45 degrees: that picture is drawn by hand
  static readonly Dictionary<string, string> slant = new Dictionary<string,
      string> { { "kk../.kk./..kk/.kk./kk..", "....k../....k../....k../...kk../kkkkk../......./......." },
      { "kk../.kkk/kk..", "...k/...k/...k/kkkk" }, { "k..k/.kk./.kk./k..k", "..k../..k../kkkkk/..k../..k.." } };
  // a small picture, turned by step x 45 degrees; the first two numbers are its size
  static int[] TurnedPic(string rows, bool flip, int e, int step, out int w, out int h) {
    string sl;
    if (step % 2 == 1 && slant.TryGetValue(rows, out sl))
      return TurnedPic(sl, flip, e, (step + (flip ? 1 : 7)) % 8, out w, out h);
    string key = rows + (flip ? "<" : ">") + e + "," + step;
    int[] r;
    if (!turned.TryGetValue(key, out r)) {
      Bitmap b = Ink.Sprite(rows, flip, Color.Empty);
      int bw = b.Width * e, bh = b.Height * e;
      bool half = step % 2 == 1;
      float dg = step * 45, rd = Rad(dg), c = (float)Math.Cos(rd), n = (float)Math.Sin(rd);
      int W = half ? (int)Math.Ceiling((bw + bh) * 0.7072f) : step % 4 == 0 ? bw : bh, H = half ? W : step % 4 == 0
          ? bh : bw;
      r = new int[W * H + 2];
      r[0] = W;
      r[1] = H;
      for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) {
          float dx = x + 0.5f - W / 2f, dy = y + 0.5f - H / 2f, sx = dx * c + dy * n + bw / 2f, sy = -dx * n +
              dy * c + bh / 2f;
          int ix = (int)Math.Floor(sx / e), iy = (int)Math.Floor(sy / e);
          if (ix < 0 || iy < 0 || ix >= b.Width || iy >= b.Height) continue;
          r[2 + y * W + x] = b.GetPixel(ix, iy).ToArgb();
        }
      if (turned.Count > 1500) turned.Clear();
      turned[key] = r;
    }
    w = r[0];
    h = r[1];
    return r;
  }
  void Render() {
    int E = e;
    float U = u, s0 = s, feet = FeetY();
    V hip0 = hipPt, cW = Centre, mid = Mid;
    bool bent = Bent, held = surf == "held", stand = !feetAir;
    float real = rot.x, turn = Wrap(real), b11 = 1, b12 = 0, b22 = 1;
    // a small lean slides the rows sideways, a real turn goes in steps
    bool free = tumble || ball || rolling || !float.IsNaN(roll) || held, skew = !bent && !free
        && Math.Abs(turn) <= 24;
    if (skew && Math.Abs(turn) < 1.6f) {
      turn = 0;
      skew = false;
    }
    if (!skew && turn != 0) {
      float st = held ? 11.25f : 22.5f;
      if (Math.Abs(Wrap(turn - turnQ)) > st * 0.62f) turnQ = (float)Math.Round(turn / st) * st;
      turn = turnQ = Wrap(turnQ);
    } else turnQ = 0;
    if (FlatOn) {
      turn = turnQ = Wrap(hitR + hitT);
      cW = mid + hitN * ((Ext(hitN, real) - Ext(hitN, turn)) / (1 + Math.Abs(dfA.x)));
    }
    if (bent)
      using (Matrix bm = BendM(turn)) {
        float[] q = bm.Elements;
        b11 = q[0];
        b12 = q[1];
        b22 = q[3];
      }
    float tk = skew ? (float)Math.Tan(Rad(turn)) : 0;
    bool plain = turn == 0 && !bent;
    // from here on he is measured in picture pixels
    u = U / E;
    s = u / 3;
    int S = (int)Math.Ceiling(80 * u);
    S += S % 2;
    if (inBmp == null || SZ < S) {
      if (inG != null) {
        inG.Dispose();
        inBmp.Dispose();
        outBmp.Dispose();
      }
      SZ = S;
      inBmp = new Bitmap(S, S, PixelFormat.Format32bppPArgb);
      outBmp = new Bitmap(S, S, PixelFormat.Format32bppPArgb);
      inG = Graphics.FromImage(inBmp);
      inPx = new int[S * S];
      outPx = new int[S * S];
    }
    S = SZ;
    // where the sheet lies on the screen: across it goes with him, up and down it stands on the ground when he does
    int ax = Rd(X), row = S / 2 + Rd(4.5f * u), gy = row + Rd(LEG * u), ay = stand ? Rd(feet) : Rd(hip0.y), hx =
        S / 2 + Rd((hip0.x - ax) / E), hy = stand ? gy - Rd((ay - hip0.y) / E) : row;
    oX = ax - S / 2 * E;
    oY = ay - (stand ? gy : hy) * E;
    V hipS = new V(hx, hy);
    float ca = (float)Math.Cos(Rad(turn)), sa = (float)Math.Sin(Rad(turn));
    legFit = armFit = 1;
    if (bent) {
      float lx = -sa * b11 + ca * b12, ly = -sa * b12 + ca * b22, kx = ca * b11 + sa * b12, ky = ca * b12 + sa * b22;
      legFit = 1 / Math.Max(1, (float)Math.Sqrt(lx * lx + ly * ly));
      armFit = 1 / Math.Max(1, (float)Math.Sqrt(kx * kx + ky * ky));
    }
    hipPt = hipS;
    rot.x = 0;
    drawing = true;
    mapSkew = skew || plain;
    mapTk = tk;
    mapA = turn;
    mapU = U;
    mapE = E;
    mapHip = mapSkew ? new V(oX + hx * E, oY + hy * E) : hip0;
    mapGround = gy;
    PointF ln = P.line;
    if (ln.X != 0) P.line = new PointF((ln.X - oX) / E, (ln.Y - oY) / E);
    stamps.Clear();
    stamping = true;
    inG.ResetTransform();
    inG.Clear(Color.Transparent);
    inG.SmoothingMode = SmoothingMode.None;
    inG.PixelOffsetMode = PixelOffsetMode.Half;
    try {
      Figure(inG);
      BitmapData d = inBmp.LockBits(new Rectangle(0, 0, S, S), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
      Pixels.Read(d.Scan0, inPx, 0, S * S);
      inBmp.UnlockBits(d);
      int l = S, t = S, r = -1, m = -1;
      for (int y = 0; y < S; y++)
        for (int x = 0; x < S; x++) {
          int i = y * S + x, v = inPx[i], al = (int)((uint)v >> 24);
          if (al == 0) continue;
          if (al < 110) {
            inPx[i] = 0;
            continue;
          }
          if (al < 255) {
            int R = Math.Min(255, ((v >> 16) & 255) * 255 / al), G0 = Math.Min(255, ((v >> 8) & 255) * 255 / al),
                B0 = Math.Min(255, (v & 255) * 255 / al);
            inPx[i] = unchecked((int)0xFF000000) | R << 16 | G0 << 8 | B0;
          }
          if (x < l) l = x;
          if (x > r) r = x;
          if (y < t) t = y;
          if (y > m) m = y;
        }
      // the paw he hangs from
      int high = Rd(9 * u * sY);
      float cx = hx, cy = hy - high / 2f, pwx = hx + ArmNow(1).x * u, pwy = hy + (ArmNow(1).y - 1.1f) * u;
      if (skin != null && !Mark) skin.On(inPx, S, l, t, r, m, hy, high);
      if (Burning) Burn(inPx, S, l, t, r, m, hx, hy, high);
      else burn.Clear();
      if (Mark) {
        mk[0] = mk[3] = mk[7] = mk[8] = 1;
        mk[1] = mk[2] = mk[6] = mk[11] = 0;
        mk[4] = hx;
        mk[5] = hy;
        mk[9] = tk;
        mk[10] = stand ? 1 : 0;
      }
      // rows slide, nothing else changes; the legs he stands on do not
      if (skew) {
        Array.Clear(outPx, 0, S * S);
        oL = S;
        oR = -1;
        oT = t;
        oB = m;
        for (int y = t; y <= m; y++) {
          int sh = stand && y >= hy ? 0 : Rd(-(y + 0.5f - hy) * tk);
          for (int x = Math.Max(l, -sh); x <= r && x + sh < S; x++) {
            int v = inPx[y * S + x];
            if (v == 0) continue;
            outPx[y * S + x + sh] = v;
            if (x + sh < oL) oL = x + sh;
            if (x + sh > oR) oR = x + sh;
          }
        }
        for (int i = 0; i < stamps.Count; i++) {
          Stamp q = stamps[i];
          q.x += Rd(-(q.y - hy) * tk);
          stamps[i] = q;
        }
        pwx += Rd(-(pwy - hy) * tk);
      } else if (plain) {
        Array.Copy(inPx, outPx, S * S);
        oL = l;
        oT = t;
        oR = r;
        oB = m;
      } else {
        V cc = cW;
        if (bent && !FlatOn) {
          float dx = cW.x - mid.x, dy = cW.y - mid.y;
          cc = new V(mid.x + b11 * dx + b12 * dy, mid.y + b12 * dx + b22 * dy);
        }
        float px = S / 2, py = S / 2 + (high % 2) * 0.5f, wy = bent || free && turn != 0 ? cc.y
            : Lerp(oY + (hy - high / 2f) * E, cc.y, Cl((Math.Abs(turn) - 30) / 30, 0, 1));
        oX = Rd(cc.x) - S / 2 * E;
        oY = (int)Math.Floor(wy - py * E + 0.5f);
        // there and back: sheet = turn^-1 (bend^-1 (place)); the bend has size 1, so its inverse is easy
        float i11 = b22, i12 = -b12, i22 = b11, m11 = ca * i11 + sa * i12, m12 = ca * i12 + sa * i22, m21 =
            -sa * i11 + ca * i12, m22 = -sa * i12 + ca * i22;
        int[] cs = new int[5], cn = new int[5];
        if (Mark) {
          float r1 = b11 * ca + b12 * sa, r2 = b12 * ca + b22 * sa, d1 = -b11 * sa + b12 * ca, d2 = -b12 * sa +
              b22 * ca;
          mk[0] = m11;
          mk[1] = m12;
          mk[2] = m21;
          mk[3] = m22;
          mk[4] = px;
          mk[5] = py;
          mk[6] = high / 2f;
          mk[7] = (float)Math.Sqrt(r1 * r1 + r2 * r2);
          mk[8] = (float)Math.Sqrt(d1 * d1 + d2 * d2);
          mk[9] = mk[10] = 0;
          mk[11] = 1;
        }
        float rad = 0;
        foreach (float qx in new float[] { l - cx, r + 1 - cx })
          foreach (float qy in new float[] { t - cy, m + 1 - cy })
            rad = Math.Max(rad, (float)Math.Sqrt(qx * qx + qy * qy));
        rad = rad * (float)Math.Max(1, Math.Sqrt(Math.Max(b11 * b11 + b12 * b12, b22 * b22 + b12 * b12))) + 2;
        int X0 = Math.Max(0, (int)(px - rad)), X1 = Math.Min(S - 1, (int)(px + rad)), Y0 =
            Math.Max(0, (int)(py - rad)), Y1 = Math.Min(S - 1, (int)(py + rad));
        Array.Clear(outPx, 0, S * S);
        oL = S;
        oT = S;
        oR = oB = -1;
        for (int y = Y0; y <= Y1; y++)
          for (int x = X0; x <= X1; x++) {
            int n = 0, all = 0;
            for (int k = 0; k < 5; k++) {
              float gx = x + 0.5f - px + (k == 0 ? 0 : k < 3 ? -0.27f : 0.27f), gy2 = y + 0.5f - py +
                  (k == 0 ? 0 : k % 2 == 0 ? -0.27f : 0.27f), ux = m11 * gx + m12 * gy2 + cx, uy = m21 * gx +
                  m22 * gy2 + cy;
              if (ux < 0 || uy < 0 || ux >= S || uy >= S) continue;
              int v = inPx[(int)uy * S + (int)ux];
              if (v == 0) continue;
              all++;
              int j = 0;
              for (; j < n; j++)
                if (cs[j] == v) {
                  cn[j]++;
                  break;
                }
              if (j == n) {
                cs[n] = v;
                cn[n++] = 1;
              }
            }
            if (all < 3) continue;
            int best = 0;
            for (int j = 1; j < n; j++) if (cn[j] > cn[best]) best = j;
            outPx[y * S + x] = cs[best];
            if (x < oL) oL = x;
            if (x > oR) oR = x;
            if (y < oT) oT = y;
            if (y > oB) oB = y;
          }
        {
          float lx = pwx - cx, ly = pwy - cy, tx = lx * ca - ly * sa, ty = lx * sa + ly * ca;
          pwx = px + b11 * tx + b12 * ty;
          pwy = py + b12 * tx + b22 * ty;
        }
        cx = -cx;
        cy = -cy;
        foreach (Stamp q in stamps) {
          float lx = q.x + cx, ly = q.y + cy, tx = lx * ca - ly * sa, ty = lx * sa + ly * ca;
          Put(q, px + b11 * tx + b12 * ty, py + b12 * tx + b22 * ty, turn, S);
        }
        stamps.Clear();
      }
      foreach (Stamp q in stamps) Put(q, q.x, q.y, 0, S);
      // the paw is exactly where the hand is, however he is turned
      if (held) {
        float k = Ease((float)(K.tNow - heldAt) / holdIn);
        oX += Rd((K.cur.X - oX - pwx * E) * k);
        oY += Rd((K.cur.Y - oY - pwy * E) * k);
      }
      d = outBmp.LockBits(new Rectangle(0, 0, S, S), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
      Pixels.Write(outPx, 0, d.Scan0, S * S);
      outBmp.UnlockBits(d);
    } finally {
      stamping = drawing = false;
      rot.x = real;
      hipPt = hip0;
      P.line = ln;
      u = U;
      s = s0;
    }
  }
  static readonly int skin0 = Ink.OR.ToArgb(), skin1 = Ink.OR_L.ToArgb(), skin2 = Ink.BLUSH.ToArgb(), skin3 =
      Ink.H("#FF9F80").ToArgb();
  // skin with lamplight on it (#FFCF7A, see "lantern")
  static bool Lit(int v, int k) {
    int b0 = k & 255;
    float a = ((v & 255) - b0) / (float)(122 - b0);
    if (a <= 0 || a > 0.4f) return false;
    int r0 = k >> 16 & 255, g0 = k >> 8 & 255;
    return Math.Abs(r0 + a * (255 - r0) - (v >> 16 & 255)) < 7 && Math.Abs(g0 + a * (207 - g0) - (v >> 8 & 255)) < 7;
  }
  // the face is only drawn on the face: a paw, a hat or a book in front of it stays in front
  static bool Skin(int v) {
    return v == skin0 || v == skin1 || v == skin2 || v == skin3 || Lit(v, skin0) || Lit(v, skin1);
  }
  void Put(Stamp q, float x, float y, float turn, int S) {
    int w, h;
    int st = (int)Math.Round(turn / 45);
    st = ((st % 8) + 8) % 8;
    int[] pic = TurnedPic(q.rows, q.flip, e, st, out w, out h);
    int x0 = (int)Math.Floor(x - w / 2f + 0.5f), y0 = (int)Math.Floor(y - h / 2f + 0.5f);
    bool light = Lights(pic, w, h, x0, y0, S);
    for (int j = 0; j < h; j++)
      for (int i = 0; i < w; i++) {
        int v = pic[2 + j * w + i];
        if ((v & unchecked((int)0xFF000000)) == 0) continue;
        int X1 = x0 + i, Y1 = y0 + j;
        if (X1 < 0 || Y1 < 0 || X1 >= S || Y1 >= S) continue;
        int un = outPx[Y1 * S + X1];
        if (skin == null ? !Skin(un) && !burn.Contains(un) : !skin.Face(un, Skin(un))) continue;
        outPx[Y1 * S + X1] = skin == null ? EyeOn(light, v) : skin.Eye(un, v);
        if (X1 < oL) oL = X1;
        if (X1 > oR) oR = X1;
        if (Y1 < oT) oT = Y1;
        if (Y1 > oB) oB = Y1;
      }
  }
  public void DrawFront(Graphics g) {
    if (!(K.PanelUp && this == K.A) && !(bub != null && (bub.loose || bub.over))) DrawBubble(g);
  }
  public void DrawLoose(Graphics g) { DrawBubble(g); }

  // the step of the turn that is drawn now; it only goes to the next one when he is clearly past it, so nothing flickers
  float turnQ;
  // standing straight: everything lands on whole pixels
  bool flatB;
  // he lies on his belly: his feet are up in the air behind him, and wave
  void Kick(Graphics g) {
    int lw = LegW, hx = Rd(hipPt.x), top = Rd(hipPt.y) - Rd(9 * u * sY);
    float t = (float)(K.tNow % 1000);
    SmoothingMode sm = g.SmoothingMode;
    g.SmoothingMode = SmoothingMode.None;
    for (int i = -1; i < 2; i += 2) {
      float a = Sin2(t * 2.6f + (i > 0 ? 3.14159f : 0));
      int h = Rd((2.3f + 0.8f * a) * u / e) * e, x = hx - dir * Rd((HalfW - 2.4f - (i > 0 ? 3.4f : 0)) * u) - lw / 2;
      Ink.R(g, i > 0 ? Ink.FAR : Ink.OR_D, x, top - h, lw, h + e);
      Ink.R(g, i > 0 ? Ink.OR_D : Ink.OR, x - (dir > 0 ? e : 0), top - h, lw + e, 2 * e);
    }
    g.SmoothingMode = sm;
  }
  void Figure(Graphics g) {
    flatB = Math.Abs(Wrap(rot.x)) < 1.6f;
    int near = Sin >= 0 ? 0 : 1;
    Stub[] st = { ArmNow(0), ArmNow(1) };
    armR[0] = armR[1] = Rectangle.Empty;
    if (P.prop != "blanket") {
      if (!st[1 - near].over) Arm(g, 1 - near, st[1 - near]);
      if (!st[near].over) Arm(g, near, st[near]);
    }
    bool behind = P.dangle < 0.5f, tucked = P.prop == "blanket";
    if (tucked) legR[0] = legR[1] = legR[2] = legR[3] = Rectangle.Empty;
    else if (behind) Legs(g, false);
    if (P.kick > 0.5f && P.loaf > 0.5f) Kick(g);
    BodyBox(g);
    if (!behind && !tucked) Legs(g, true);
    if (st[1 - near].over && !tucked) Arm(g, 1 - near, st[1 - near]);
    if (st[near].over && !tucked) Arm(g, near, st[near]);
    if (!Plain) Gear(g, st);
  }
  // where the middle of the visible big face sits
  float M {
    get {
      float c = Cos, n = Sin;
      return c >= 0 ? 4 * n : -4 * n;
    }
  }
  // the colour of the scarf it wears, if it has one
  public string scarf;
  void BodyBox(Graphics g) {
    float c = Cos, n = Math.Abs(Sin), b = 7 * Math.Abs(c), m = M, W = b + 4 * n, w = u * sX;
    GraphicsState st = g.Save();
    int L0 = -Rd(W * w), R0 = Rd(W * w), T = -Rd(9 * u * sY), F0 = Math.Max(L0, Rd((m - b) * w)), F1 =
        Math.Min(R0, Rd((m + b) * w)), p = e;
    if (flatB) {
      g.TranslateTransform(Rd(hipPt.x), Rd(hipPt.y));
      g.SmoothingMode = SmoothingMode.None;
    } else {
      g.TranslateTransform(hipPt.x, hipPt.y);
      g.RotateTransform(rot.x);
      g.SmoothingMode = SmoothingMode.AntiAlias;
    }
    if (Ink.shadow) Ink.R(g, Color.Black, L0, T, R0 - L0, -T);
    else {
      bool left = m > 0;
      Ink.R(g, left ? Ink.SIDE_L : Ink.SIDE_R, L0, T, R0 - L0, -T);
      if (n > 0.02f && F0 - L0 + R0 - F1 > 0) {
        int px = left ? L0 : F1, pw = left ? F0 - L0 : R0 - F1;
        Ink.R(g, Ink.H(left ? "#EC8838" : "#DB7528"), px, T, pw, p);
        Ink.R(g, Ink.FAR, px, -p, pw, p);
      }
      Ink.R(g, Ink.OR, F0, T, F1 - F0, -T);
      Ink.R(g, Ink.OR_L, F0, T, F1 - F0, p);
      int col = left ? (n < 0.95f ? p : 0) : n < 0.4f ? p : 0;
      if (col > 0 && F1 - F0 > 3 * p) Ink.R(g, Ink.OR_D, F1 - col, T, col, -T);
      Ink.R(g, Ink.OR_D, F0, -p, F1 - F0, p);
      if (c > 0.12f) FaceOn(g, c, m, w, T);
    }
    g.Restore(st);
  }

  static readonly string[] SWIRL = { "swirl0", "swirl1" };
  static readonly Dictionary<string, string> thin = new Dictionary<string, string>();
  // the same little picture, n pixels wide
  static string Squeeze(string rows, int w, int n) {
    if (n >= w) return rows;
    string key = rows + "|" + n, o;
    if (thin.TryGetValue(key, out o)) return o;
    string[] r = rows.Split('/');
    for (int j = 0; j < r.Length; j++) {
      string a = r[j].PadRight(w, '.'), b = "";
      for (int i = 0; i < n; i++) b += a[(int)((i + 0.5f) * w / n)];
      r[j] = b;
    }
    o = string.Join("/", r);
    thin[key] = o;
    return o;
  }
  void FaceOn(Graphics g, float c, float m, float w, int T) {
    double t = K.tNow;
    string eyes = P.eyes;
    bool pet = t < petUntil;
    if (pet && !Cutting) eyes = "happy";
    if (t - touch.at < 0.14 && !Asleep) eyes = "closed";
    if (eyes == null) eyes = surf == "air" || surf == "held" ? "big" : face == "squint" ? "happy" : "tall";
    if (face == "squint" && eyes == "tall") eyes = "happy";
    if (t < shadesUntil && surf != "held") eyes = "cool";
    if (In3D) eyes = "3d";
    int p = e;
    float mx = m * w, lx = ex.x * 1.35f * u * (0.45f + 0.55f * c), Y0 = T * 0.62f, lid =
        Math.Max(P.lid, eyes == "tall" || eyes == "big" || eyes == "sad" ? BlinkLid() : 0);
    int ly = Rd(ey.x * 1.2f * p);
    // sunglasses are a thing he wears: Things.Glasses
    if (eyes != "cool" && eyes != "3d") {
      string art = eyes;
      switch (eyes) {
        case "happy":
          art = "squint";
          break;
        case "swirl":
          art = SWIRL[(int)(t * 7) % 2];
          break;
        case "wink":
          art = "tall";
          break;
        case "tall":
          art = lid > 0.72f ? "shut" : lid > 0.3f ? "half" : "tall";
          break;
        case "big":
          art = lid > 0.6f ? "shut" : "big";
          break;
      }
      bool mir = Art.Has(art + "-");
      Pic q = Art.Get(mir ? art + "-" : art);
      if (q == null) {
        q = Art.Get("tall");
        mir = false;
      }
      int right = Rd((m + 7 * c) * w) - 1, left = Rd((m - 7 * c) * w) + (m > 0 ? 0 : 1), room = right - left, nw =
          Math.Max(1, Math.Min(Rd(q.w * Math.Min(1, 0.12f + c * 1.35f)), (room - 1) / 2));
      bool one = room < 3;
      if (room < 1) return;
      float d = Math.Max(2.5f * c * w, nw * 0.5f + 0.5f);
      // both stay on the face, with a gap between them
      int a0 = Rd(mx + lx - d - nw / 2f), a1 = Math.Max(a0 + nw + 1, Rd(mx + lx + d - nw / 2f)), move =
          Math.Min(0, right - a1 - nw);
      if (a0 + move < left) move = left - a0;
      a0 += move;
      a1 += move;
      if (one) a1 = left + (room - 1) / 2;
      for (int i = one ? 1 : 0; i < 2; i++) {
        Pic z = q;
        bool fl = mir && i == 1;
        if (eyes == "wink" && i == (dir > 0 ? 0 : 1)) {
          z = Art.Get("shut");
          fl = false;
        }
        float x = i == 0 ? a0 : a1, y = Rd(Y0) + (eyes == "closed" || eyes == "sleep" ? p : ly) - z.ay * p;
        Face1(g, Squeeze(z.rows, z.w, nw), x, y, p, fl);
      }
    }
    int my = T + Rd(-T * 0.66f), mc = Rd(mx + lx * 0.6f);
    if (pet || P.blush) {
      float bx = 5 * c * w;
      Ink.R(g, Ink.BLUSH, Rd(mx - bx) - p, my, 2 * p, p);
      Ink.R(g, Ink.BLUSH, Rd(mx + bx) - p, my, 2 * p, p);
    }
    if (P.puff) {
      float bx = 4.8f * c * w;
      Ink.R(g, Ink.H("#FF9F80"), Rd(mx - bx) - p, my, 3 * p, 2 * p);
      Ink.R(g, Ink.H("#FF9F80"), Rd(mx + bx) - 2 * p, my, 3 * p, 2 * p);
    }
    string mo = P.mouth;
    if (mo == null && K.TalkingNow(this)) {
      double s0 = Math.Sin(t * 26);
      mo = s0 > 0.3 ? "talk" : s0 > -0.4 ? "talk2" : null;
    }
    if (mo == "chew") mo = Math.Sin(t * 16) > 0 ? "flat" : "talk2";
    if (mo != null && !Art.Has(mo)) mo = "m" + mo;
    if (mo != null) {
      Pic q = Art.Get(mo);
      if (q != null) Face1(g, q.rows, mc - q.w * p / 2f, my, p, false);
    }
    if (P.sweat) {
      int x = Rd((m + 5.6f * c) * w), y = T + Rd((float)(t * 1.6 % 1) * 3 * p);
      Ink.R(g, Ink.H("#7CC8FF"), x + p, y, p, p);
      Ink.R(g, Ink.H("#7CC8FF"), x, y + p, 3 * p, 2 * p);
    }
  }

  // a twisted rope in whole pixels: a light and a dark strand side by side, with a darker step every few pixels
  // a fishing line, one pixel wide, with a float at its end
  void DrawLine(Graphics g) {
    int p = e, lx = int.MinValue, ly = 0;
    g.SmoothingMode = SmoothingMode.None;
    Color c = Ink.H("#E4EAF4");
    for (int i = 0; i + 1 < rope.p.Length; i++) {
      float x0 = rope.p[i].x / p, y0 = rope.p[i].y / p, dx = rope.p[i + 1].x / p - x0, dy = rope.p[i + 1].y / p - y0;
      int n = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(dx), Math.Abs(dy)) * 2));
      for (int k = 0; k <= n; k++) {
        int x = Rd(x0 + dx * k / n), y = Rd(y0 + dy * k / n);
        if (x == lx && y == ly) continue;
        lx = x;
        ly = y;
        Ink.R(g, c, x * p, y * p, p, p);
      }
    }
    string[] f = { ".A.", "RRR", "RLR", "WWW", "VWV", ".H." };
    string key = "ARLWVH";
    string[] col = { "#2A2E3A", "#E5484D", "#FF9A94", "#FFFFFF", "#B9C2D6", "#8E97A8" };
    for (int j = 0; j < f.Length; j++)
      for (int i = 0; i < 3; i++)
        if (f[j][i] != '.') Ink.R(g, Ink.H(col[key.IndexOf(f[j][i])]), (lx - 1 + i) * p, (ly + j) * p, p, p);
    g.SmoothingMode = SmoothingMode.AntiAlias;
  }
  void DrawRope(Graphics g) {
    if (rope.line) {
      DrawLine(g);
      return;
    }
    g.SmoothingMode = SmoothingMode.None;
    int p = e, cnt = 0;
    List<V> l = new List<V>();
    if (rope.hooked) {
      l.Add(rope.hook);
      l.Add(rope.up);
    }
    for (int i = 0; i < rope.p.Length; i++) l.Add(rope.p[i]);
    Color a = Ink.H(rope.cable ? "#FF7A6B" : "#E3BE86"), b = Ink.H(rope.cable ? "#D9443F" : "#C89A5E"), c =
        Ink.H(rope.cable ? "#7E1F26" : "#7A4E26");
    if (RopeSeen < 1) {
      int al = (int)(255 * RopeSeen);
      a = Color.FromArgb(al, a);
      b = Color.FromArgb(al, b);
      c = Color.FromArgb(al, c);
    }
    for (int i = 0; i + 1 < l.Count; i++) {
      float x0 = l[i].x / p, y0 = l[i].y / p, x1 = l[i + 1].x / p, y1 = l[i + 1].y / p, dx = x1 - x0, dy = y1 - y0;
      bool up = Math.Abs(dy) >= Math.Abs(dx);
      int n = Rd(up ? y1 : x1) - Rd(up ? y0 : x0), sg = Math.Sign(n);
      n = Math.Abs(n);
      for (int k = 0; k < n; k++) {
        float t = (k + 0.5f) / n;
        int x = up ? Rd(x0 + dx * t) : Rd(x0) + (sg < 0 ? -k - 1 : k), y = up ? Rd(y0) + (sg < 0 ? -k - 1 : k)
            : Rd(y0 + dy * t);
        bool knot = cnt++ % 4 == 3;
        Ink.R(g, knot ? b : a, x * p, y * p, p, p);
        Ink.R(g, c, (up ? x + 1 : x) * p, (up ? y : y + 1) * p, p, p);
      }
    }
    if (rope.hooked || rope.pinB && rope.reel > 0 || rope.loose >= 0 && RopeSeen > 0.4f) {
      V h = rope.loose >= 0 ? rope.p[rope.head ? 0 : rope.p.Length - 1] : rope.hooked ? rope.hook : rope.b;
      int x = Rd(h.x / p) * p, y = Rd(h.y / p) * p;
      Ink.R(g, "#7D8494", x - 2 * p, y - p, 5 * p, p);
      Ink.R(g, "#B9C0CC", x - 2 * p, y - 2 * p, p, 2 * p);
      Ink.R(g, "#7D8494", x - 2 * p, y, p, 2 * p);
      Ink.R(g, "#7D8494", x + 2 * p, y, p, 2 * p);
      Ink.R(g, "#3A3A46", x + 2 * p, y + p, p, p);
      Ink.R(g, "#B9C0CC", x, y - 3 * p, p, 3 * p);
    }
    g.SmoothingMode = SmoothingMode.AntiAlias;
  }

  // above the head: dizzy stars, juggling
  void Overhead(Graphics g) {
    g.SmoothingMode = SmoothingMode.None;
    if (P.dizzy) {
      V h = Head;
      double t = K.tNow;
      for (int i = 0; i < 3; i++) {
        double a = t * 4.4 + i * 2.094;
        Ink.Art1(g, Math.Sin(a) > 0 ? "spark5" : "spark3", h.x + (float)Math.Cos(a) * 8 * u, h.y - 3 * u +
            (float)Math.Sin(a) * 1.6f * u, e, false, Ink.H("#FFD25A"));
      }
    }
    if (P.prop == "juggle") {
      V c = Centre;
      int nb = P.propA < 1 ? 3 : (int)P.propA;
      string[] cs = { "#FFD25A", "#FF5A7A", "#5AD1FF", "#8CFF7A", "#C77DFF" };
      for (int i = 0; i < nb; i++) {
        double ph = (K.tNow * (0.75 + nb * 0.13) + i / (double)nb) % 1;
        bool r = ph < 0.5;
        float k = (float)(r ? ph * 2 : (ph - 0.5) * 2), x = r ? Lerp(-7, 7, k) : Lerp(7, -7, k), y =
            -5 - 4 * (8 + nb * 1.6f) * k * (1 - k);
        float X1 = Rd(c.x + x * u), Y1 = Rd(c.y + y * u);
        Sheet q = Things.Bead(cs[i % 5], (int)(K.tNow * 14 + i * 3) & 7);
        q.Shade(g, X1, Y1, e);
        q.Show(g, X1, Y1, e);
      }
    }
    g.SmoothingMode = SmoothingMode.AntiAlias;
  }
}

partial class PetBrain {
  // ---- effects: little pixels too ----
  public void DrawFx(Graphics g, PFx f) {
    float k = (float)((tNow - f.t0) / f.life), a = Math.Max(0, Math.Min(1, 1 - k));
    float x = (float)Math.Round(f.x), y = (float)Math.Round(f.y), s = f.z;
    int p = f.px;
    g.SmoothingMode = SmoothingMode.None;
    g.PixelOffsetMode = PixelOffsetMode.Half;
    Color c1 = f.col;
    switch (f.k) {
      case "dust":
        {
          int r = k < 0.25f ? 2 : k < 0.7f ? 3 : 2;
          Color d = Color.FromArgb((int)(a * 190), Ink.H("#CDBB9F"));
          Ink.R(g, d, x - r * p / 2, y - r * p, r * p, r * p);
          break;
        }
      case "spark":
        Ink.Art1(g, k < 0.55f ? "spark5" : "spark3", x, y, p, false, c1.A == 0 ? Ink.H("#FFE27A") : c1);
        break;
      case "heart":
        {
          float wob = f.wob ? (float)Math.Round(Math.Sin((tNow - f.t0) * 5 + f.x) * 1.4) * p : 0;
          if (a < 0.12f && (int)(tNow * 20) % 2 == 0) break;
          string n = f.size > 0.85f && k > 0.08f ? "heart7" : "heart5";
          Ink.Art1(g, n, x + wob + p, y + p, p, false, Color.FromArgb(120, 60, 10, 30));
          Ink.Art1(g, n, x + wob, y, p, false, c1.A == 0 ? Ink.H("#FF4A6E") : c1);
          break;
        }
      case "note":
        {
          float xx = x + (float)Math.Round(Math.Sin(k * 8) * 2) * p;
          string n = ((int)(f.t0 * 10)) % 2 == 0 ? "note8" : "note16";
          if (a < 0.1f) break;
          Ink.Art1(g, n, xx + p, y + p, p, false, Color.FromArgb(150, 40, 26, 6));
          Ink.Art1(g, n, xx, y, p, false, c1.A == 0 ? Ink.H("#FFD25A") : c1);
          break;
        }
      case "confetti":
        Ink.R(g, Ink.A(c1, Math.Min(1, a * 3)), x, y, (Math.Cos(k * 20 + f.rot) > 0 ? 2 : 1) * p,
            (Math.Sin(k * 14 + f.rot) > 0 ? 2 : 1) * p);
        break;
      case "puff":
        {
          a = Math.Min(1, a * f.a0);
          int r = Math.Max(1, (int)Math.Round((3 + k * 7) * s * f.size / p));
          Ink.Disc(g, Color.FromArgb((int)(a * 0.62f * 255), Ink.H("#C9D3EA")), x, y, r, p);
          Ink.Disc(g, Color.FromArgb((int)(a * 0.8f * 255), Ink.H("#F4F8FF")), x - Math.Max(1, r / 5) * p,
              y - Math.Max(1, r / 4) * p, Math.Max(1, (int)Math.Round(r * 0.72f)), p);
          break;
        }
      case "smoke":
        {
          int r = 2 + (int)(k * 3);
          float sx = x + (float)Math.Round(Math.Sin(k * 5 + f.rot) * 2) * p;
          Color d = Color.FromArgb((int)(a * 130), Ink.H("#C9CFDD"));
          Ink.R(g, d, sx - r * p / 2, y - r * p / 2, r * p, r * p);
          if (r > 3) {
            Ink.R(g, d, sx - r * p / 2 - p, y - r * p / 2 + p, p, (r - 2) * p);
            Ink.R(g, d, sx - r * p / 2 + r * p, y - r * p / 2 + p, p, (r - 2) * p);
          }
          break;
        }
      case "key":
        Ink.R(g, Ink.A(Ink.H("#8CE0FF"), a), x, y, p, p);
        break;
      case "crumb":
        {
          int z = f.size > 1.5f ? 2 : 1;
          Ink.R(g, Ink.A(c1.A == 0 ? Ink.H("#C68A4C") : c1, Math.Min(1, a * 2)), x, y, z * p, z * p);
          break;
        }
      case "chip":
        Ink.R(g, Ink.A(c1, Math.Min(1, a * 2)), x, y, 2 * p, p);
        break;
      case "drop":
        Ink.R(g, Ink.A(Ink.H("#5AA9FF"), Math.Min(1, a * 2)), x, y - 3 * p, p, 3 * p);
        break;
      case "leaf":
        {
          float sx = x + (float)Math.Round(Math.Sin((tNow - f.t0) * 2 + f.rot) * 5) * p;
          double w = Math.Cos((tNow - f.t0) * 2 + f.rot);
          Ink.Spr(g, w > 0.35 ? "..11/.111/111./1..." : w > -0.35 ? "...1/1111/.11./...." : "11../111./.111/...1",
              sx, y, p, false, c1);
          break;
        }
      case "snow":
        {
          float sx = x + (float)Math.Round(Math.Sin((tNow - f.t0) * 1.5 + f.rot) * 2) * p;
          int z = f.size > 1.2f ? 3 : f.size > 0.9f ? 2 : 1;
          Color sh = Color.FromArgb((int)(110 * Math.Min(1, a * 3)), 110, 140, 190), wh =
              Color.FromArgb((int)(255 * Math.Min(1, a * 3)), Color.White);
          if (z == 3) {
            Ink.R(g, sh, sx, y + p, 3 * p, p);
            Ink.R(g, sh, sx + p, y + 2 * p, p, p);
            Ink.R(g, wh, sx - p, y, 3 * p, p);
            Ink.R(g, wh, sx, y - p, p, p);
            Ink.R(g, wh, sx, y + p, p, p);
            break;
          }
          Ink.R(g, sh, sx + p, y + p, z * p, z * p);
          Ink.R(g, wh, sx, y, z * p, z * p);
          break;
        }
      case "bubble":
        {
          int r = Math.Max(1, (int)Math.Round(4.6f * f.size * s * Math.Min(1, k * 8 + 0.3f) / p));
          float bx = f.x + (float)Math.Sin(k * 9 + f.rot) * 3 * s;
          if (k > 0.95f) {
            Ink.Art1(g, "spark5", (float)Math.Round(bx), y, p, false, Ink.H("#BFE8FF"));
            break;
          }
          Ink.Disc(g, Color.FromArgb(54, Ink.H("#9ED8FF")), bx, y, r, p);
          Ink.Hoop(g, Color.FromArgb(235, Ink.H("#6DB6E6")), bx, y, r, 1, p);
          bx = (float)Math.Round(bx);
          if (r < 2) break;
          // a soap bubble: rim, light, a little pink and green
          Ink.R(g, Color.White, bx - (r * 0.5f > 1 ? (int)(r * 0.5f) : 1) * p, y - (int)Math.Round(r * 0.55f) * p,
              r > 3 ? 2 * p : p, p);
          if (r > 3) {
            Ink.R(g, Color.White, bx - (int)Math.Round(r * 0.62f) * p, y - (int)Math.Round(r * 0.3f) * p, p, p);
            Ink.R(g, Color.FromArgb(210, 255, 170, 220), bx + (int)(r * 0.35f) * p, y + (int)(r * 0.5f) * p, 2 * p,
                p);
            Ink.R(g, Color.FromArgb(200, 190, 255, 210), bx + (int)(r * 0.55f) * p, y + (int)(r * 0.3f) * p, p, p);
          }
          break;
        }
      case "z":
        {
          float sx = x + (float)Math.Round(Math.Sin(k * 6) * 2) * p;
          string n = k < 0.35f ? "zz4" : "zz5";
          if (a < 0.1f) break;
          Ink.Art1(g, n, sx + p, y + p, p, false, Color.FromArgb(200, 30, 40, 70));
          Ink.Art1(g, n, sx, y, p, false, Ink.H("#DCE8FF"));
          break;
        }
      case "bang":
        Ink.Art1(g, "bang", x, y, p, false);
        break;
      case "speed":
        {
          int sw = Math.Max(2, (int)Math.Round(Math.Abs(f.vx * 0.05f) / p)) * p;
          Ink.R(g, Ink.A(Ink.H("#FFF4D6"), 0.55f * a), f.vx < 0 ? x - sw : x, y, sw, p);
          break;
        }
      case "ring":
        Ink.Hoop(g, Ink.A(c1.A == 0 ? Ink.H("#FFE27A") : c1, a), x, y,
            Math.Max(1, (int)Math.Round((4 + k * 22) * s * f.size / p)), Math.Max(1, (int)Math.Round(2 * s * a / p)),
            p);
        break;
    }
    g.SmoothingMode = SmoothingMode.AntiAlias;
  }
}
