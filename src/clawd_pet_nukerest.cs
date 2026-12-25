// Clawd the desktop pet, the toy box: what is left of the green one. For the rest of the day a burnt star on the floor where it stood,
// for the first minutes a little smoke over it, and the red button: it comes down again a good while after everything else.
//   Scorch    the mark, painted once and again every hour: it gets paler
//   CapStep   the button. It has weight like everything else, in a small world of its own: nobody can pick it up or trip over it
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

partial class ToyBox {
  Bitmap mark;
  int markE, markOld = -1;
  public bool Marked { get { return scorchDay != "" && scorchDay == K.W.Local.ToString("yyyy-MM-dd", Inv); } }
  public bool MarkedAt(Mon m) { return Marked && m.scr.X + "," + m.scr.Y == scorchMon; }
  Mon MarkMon() {
    if (!Marked) return null;
    foreach (Mon q in K.mons) if (MarkedAt(q)) return q;
    return null;
  }
  static readonly int[] MESH = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
  // half a star, lying flat: black in the middle, long and short rays, thinner and thinner towards the ends
  static Bitmap PaintMark(int e, float strong) {
    const int w = 100, h = 22, N = 22;
    Bitmap b = new Bitmap(w * e, h * e, PixelFormat.Format32bppPArgb);
    Random r = new Random(11);
    float[] ray = new float[N + 2];
    for (int i = 0; i < ray.Length; i++) ray[i] = (i % 2 == 0 ? 0.56f : 1) * (0.78f + 0.22f * (float)r.NextDouble());
    using (Graphics g = Graphics.FromImage(b)) {
      for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++) {
          float dx = (x + 0.5f - w / 2f) / (w / 2f), up = (h - 1 - y) / (float)h, q =
              (float)Math.Sqrt(dx * dx + up * up), a = (float)(Math.Atan2(up, dx) / Math.PI) * N;
          int i = (int)a;
          float f = a - i, v = 1 - q / (ray[i] * (1 - f) + ray[i + 1] * f);
          if (v <= 0) continue;
          float mesh = (MESH[(y & 3) * 4 + (x & 3)] + 0.5f) / 16;
          Color c;
          int al;
          if (v > 0.60f) {
            c = Color.FromArgb(14, 10, 13);
            al = 205;
          } else if (v > 0.60f - 0.24f * mesh) {
            c = Color.FromArgb(20, 14, 16);
            al = 170;
          } else if (v / 0.40f > mesh) {
            c = Color.FromArgb(38, 26, 24);
            al = 120;
          } else continue;
          using (SolidBrush s = new SolidBrush(Color.FromArgb((int)(al * strong), c)))
            g.FillRectangle(s, x * e, y * e, e, e);
        }
      // crumbs of ash
      for (int i = 0; i < 16; i++) {
        int x = 12 + r.Next(w - 24), y = h - 1 - (r.Next(3) == 0 ? 1 : 0);
        using (SolidBrush s = new SolidBrush(Color.FromArgb((int)(190 * strong), i % 3 == 0
            ? Color.FromArgb(168, 160, 158) : Color.FromArgb(104, 96, 98))))
          g.FillRectangle(s, x * e, y * e, e, e);
      }
    }
    return b;
  }
  void Scorch() {
    Mon m = MarkMon();
    if (m == null) return;
    int e = m.e, old = Math.Max(0, Math.Min(9, (int)((K.tNow - lastBoom) / 3600)));
    if (mark == null || markE != e || markOld != old) {
      if (mark != null) mark.Dispose();
      markE = e;
      markOld = old;
      mark = PaintMark(e, 1 - 0.055f * old);
    }
    int w = mark.Width, h = mark.Height;
    Rectangle to = new Rectangle((int)scorchX / e * e - w / 2, (int)m.ground - h, w, h), cut =
        Rectangle.Intersect(to, m.work);
    if (cut.Width < 1 || cut.Height < 1) return;
    Layer l = new Layer();
    l.id = "scorch";
    l.r = cut;
    l.key = "scorch" + to.X + "|" + old;
    l.alpha = (int)(255 * seeMark);
    Bitmap mk = mark;
    l.draw = delegate(Graphics g) { g.DrawImageUnscaled(mk, to.X, to.Y); };
    K.Layers.Insert(0, l);
    if (cap != null && cap.mon == m) {
      cap.Render(e);
      RectangleF r = RectangleF.Intersect(cap.Area(e, 0), K.RoomFor(m));
      if (r.Width < 1 || r.Height < 1) return;
      Layer c = new Layer();
      c.id = "cap";
      c.r = Rect(r);
      c.key = cap.Key;
      c.alpha = l.alpha;
      ToyItem it = cap;
      c.draw = delegate(Graphics g) { it.Draw(g, e, 0); };
      K.Layers.Insert(1, c);
    }
  }

  // ---------- the red button ----------
  static readonly ToyDef CAP = MakeCap();
  public ToyItem cap;
  readonly TWorld capRoom = new TWorld();
  double smokeAt;
  public double capHit = -99, capFrom = -99;
  float capY0;
  static ToyDef MakeCap() {
    ToyDef d = new ToyDef();
    d.n = "cap";
    d.label = "button";
    d.w = 3.8f;
    d.h = 4.3f;
    d.m = ToyArt.Cap;
    d.mass = 0.4f;
    d.hop = 0.6f;
    d.rub = 0.8f;
    d.pitch = 12;
    d.view = 90;
    d.hull = new float[] { -3.8f, 0, -3.5f, -1, -2.8f, -2.7f, -1, -4.3f, 1, -4.3f, 2.8f, -2.7f, 3.5f, -1, 3.8f, 0 };
    d.cy = 1.5f;
    return d;
  }
  ToyItem NewCap(Mon m, float x, float y) {
    ToyItem c = new ToyItem(CAP, 99, m.u * Buddy.GU);
    c.mon = m;
    c.b.x = x;
    c.b.y = y;
    c.b.Turned();
    capRoom.All.Clear();
    capRoom.All.Add(c.b);
    capRoom.Bump = delegate(TBody a, TBody b, float v, float px, float py, float land) {
      if (v < 120) return;
      capHit = K.tNow;
      K.SparkAt(m, px, py, v > 700 ? 6 : 3);
    };
    return c;
  }
  public void DropCap() {
    Mon m = MarkMon();
    if (m == null) return;
    cap = NewCap(m, Cl(scorchX + Rnd(-8, 8) * m.u, m.work.Left + 30 * m.u, m.work.Right - 30 * m.u),
        m.scr.Top - 10 * m.u);
    cap.b.vx = Rnd(-12, 12) * m.s;
    capFrom = K.tNow;
    capY0 = cap.b.y;
    cap.b.Turned();
    K.Log("the button comes down again");
  }
  void CapStep() {
    // after a restart it just lies there
    Mon m = MarkMon();
    if (m == null) {
      cap = null;
      return;
    }
    if (cap != null && cap.mon != m) cap = null;
    if (cap == null) {
      if (boom != null || now - lastBoom < 60) return;
      cap = NewCap(m, Cl(scorchX + 5 * m.u, m.work.Left + 8 * m.u, m.work.Right - 8 * m.u),
          m.ground - CAP.cy * m.u * Buddy.GU);
      cap.b.awake = false;
    }
    // light as it is, the air holds it: it never falls faster than this, and it does not whirl away when it lands on
    // its edge. Plink, plink, plink, and it lies on the star
    Room(cap);
    if (cap.b.awake) {
      // once head over heels on the way down, so it comes down flat
      capRoom.grav = 2.5f * K.H.scr.Height;
      TBody q = cap.b;
      int n = Math.Max(1, (int)Math.Ceiling(dt * 360));
      for (int i = 0; i < n; i++) {
        capRoom.Step(dt / n);
        q.vy = Math.Min(q.vy, 1150 * m.s);
        q.vx = Cl(q.vx, -60 * m.s, 60 * m.s);
        q.w = Cl(q.w, -9, 9);
      }
      if (capHit < capFrom && q.y < m.ground - 14 * m.u) {
        q.a = 6.2832f * Cl((q.y - capY0) / (m.ground - 14 * m.u - capY0), 0, 1);
        q.w = 0;
        q.Turned();
      }
    }
    if (boom == null && now - lastBoom < 170 && now > smokeAt) {
      smokeAt = now + Rnd(0.5, 1.3);
      K.FxAt(m, "smoke", scorchX + Rnd(-15, 15) * m.u, m.ground - 3 * m.u, 1, -24, Color.Empty);
    }
  }
}

static partial class ToyArt {
  // the button of the green one, on its own
  public static void Cap(ToyLook q) {
    Kit.Lathe(STEEL, A(0, 3.8f, -1.1f, 3.6f), null, true, 22);
    Kit.Lathe(BUTTON, A(-0.8f, 2.9f, -2.6f, 2.9f, -3.6f, 2.2f, -4.2f, 0.9f, -4.3f, 0.1f), null, true, 22);
  }
}
