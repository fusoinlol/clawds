// Clawd the desktop pet, the toy box: the bar that slides up from the bottom of the screen with the sixteen things and the
// trash can in it. This file is the bar itself: where everything stands, how it looks, what is under the mouse. What a thing
// does once it is out is in clawd_pet_toyphys.cs and clawd_pet_toyplay.cs; the brain feeds this one (clawd_pet_toybox.cs).
// The things are drawn at exactly his own pixel size (e screen pixels each), the panel looks like his right-click panel.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

class BarSlot {
  // cx = the middle of its picture, foot = how far the picture goes below its own 0,0
  public ToyDef d;
  public readonly ToyLook q = new ToyLook();
  public readonly Sheet pic = new Sheet();
  public float cx, w, foot;
  public RectangleF cell;
  public readonly Spring hop = new Spring(0), glow = new Spring(0), tip = new Spring(0);
  public bool gone;
  public int key = -1;
  public float shake, pull;
}

partial class ToyBar {
  public static readonly Color BG = Ink.H("#0C0D0F"), CARD = Ink.H("#17181C"), LINE = Ink.H("#2A2C32"), TX =
      Ink.H("#F7F8F8"), DIM = Ink.H("#8A8F98"), ACC = Ink.H("#F2842B"), SHELF = Ink.H("#1D1F24");
  public readonly List<BarSlot> slots = new List<BarSlot>();
  public readonly Spring rise = new Spring(0), lid = new Spring(0), bump = new Spring(0);
  public bool open;
  public float x, w, h, k, floor;
  public int e;
  public Rectangle scr;
  // capped: the lid is on somebody's head
  public RectangleF canCell;
  float canX;
  readonly Sheet can = new Sheet(), canF = new Sheet();
  int canKey = -1;
  public string over = "";
  public double now, overAt;
  public float hold;
  public int outCount, max = 8;
  public string note;
  public double noteUntil;
  public bool capped;
  // inCan: what is just falling into the can, drawn between its back and its front
  public Action<Graphics> inCan;
  public const float PADX = 8, PADY = 9;
  float shelf;

  // where everything stands; k = picture pixels per unit, e = screen pixels per picture pixel
  public void Lay(Rectangle scr, float floor, float left, float right, float k, int e) {
    if (slots.Count > 0 && this.k == k && this.e == e && this.scr == scr && this.floor == floor) return;
    this.scr = scr;
    this.k = k;
    this.e = e;
    this.floor = floor;
    slots.Clear();
    float top = 0, sum = 0;
    foreach (ToyDef d in ToyArt.All) {
      BarSlot s = new BarSlot();
      s.d = d;
      s.q.Copy(Fresh(d.n));
      Kit.Begin(k, d.barView, d.barPitch, d.barTilt, 0, -d.cy, 1e9f);
      d.m(s.q);
      Kit.Out(s.pic, null);
      RectangleF b = s.pic.Box;
      s.w = b.Width * e;
      s.foot = b.Bottom * e;
      s.cx = (b.Left + b.Width / 2) * e;
      top = Math.Max(top, b.Height * e);
      slots.Add(s);
      s.key = 0;
      sum += Math.Max(26 * e / 2f, s.w) + 2 * PADX * e / 2f;
    }
    float canW = 16 * e + 2 * PADX * e / 2f;
    w = (float)Math.Round(sum + canW + 26 * e / 2f);
    if (w > right - left - 8) w = right - left - 8;
    h = (float)Math.Round(top + 2 * PADY * e / 2f + 6 * e / 2f);
    x = (float)Math.Round((left + right - w) / 2);
    shelf = 8 * e / 2f + 3;
    float at = x + 8 * e / 2f, gap = 0;
    foreach (BarSlot s in slots) {
      float cw = Math.Max(26 * e / 2f, s.w) + 2 * PADX * e / 2f + gap;
      s.cell = new RectangleF(at, 0, cw, h - 10 * e / 2f);
      at += cw;
    }
    canCell = new RectangleF(at + 9 * e / 2f, 0, canW, h - 10 * e / 2f);
    canX = canCell.X + canCell.Width / 2;
    canKey = -1;
  }
  public static ToyLook Fresh(string n) {
    ToyLook q = new ToyLook();
    q.t = 1.3f;
    q.seed = 1;
    if (n == "cake") q.on = true;
    if (n == "box") q.a = 0.95f;
    if (n == "plant") q.a = 1.0f;
    return q;
  }
  // the upper edge of the panel now
  public float Top { get { return floor - h * rise.x; } }
  public RectangleF Panel { get { return new RectangleF(x, Top, w, floor - Top); } }
  // everything it may draw on
  public RectangleF Room { get { return RectangleF.FromLTRB(x - 16, Top - 60 * e / 2f, x + w + 16, floor); } }
  public bool Up { get { return rise.x > 0.004f || open; } }
  public BarSlot At(PointF p) {
    if (!Panel.Contains(p)) return null;
    foreach (BarSlot s in slots) if (p.X >= s.cell.X && p.X < s.cell.Right) return s;
    return null;
  }
  public bool OverCan(PointF p, float grow) {
    RectangleF r = new RectangleF(canCell.X, Top, canCell.Width, h);
    r.Inflate(grow, grow);
    return p.Y < floor + 40 && r.Contains(p);
  }
  public PointF CanMouth { get { return new PointF(canX, floor - shelf - 12.0f * k * e); } }
  // whether anything still moves (then it wants to be drawn again)
  public bool Still {
    get {
      if (Math.Abs(rise.x - (open ? 1 : 0)) > 0.002f || Math.Abs(rise.v) > 0.01f || Math.Abs(lid.v) > 0.02f
          || Math.Abs(bump.v) > 0.02f || hold > 0 || guest || Math.Abs(big.v) > 0.01f)
        return false;
      foreach (BarSlot s in slots)
        if (Math.Abs(s.hop.v) > 0.05f || Math.Abs(s.tip.v) > 0.05f || Math.Abs(s.glow.v) > 0.02f || s.pull > 0
            || s == Hovered && !s.gone)
          return false;
      return true;
    }
  }
  public BarSlot Hovered {
    get {
      foreach (BarSlot s in slots) if (s.d.n == over) return s;
      return null;
    }
  }

  // carry: what the mouse is dragging right now, or null. Then only the can lights up
  public void Step(float dt, double t, PointF cur, bool mouse, string carry) {
    now = t;
    rise.To(open ? 1 : 0, open ? (rider ? 2.8f : 3.4f) : rider ? 2.3f : 4.2f, open ? (rider ? 0.7f : 0.62f) : 1.0f,
        dt);
    if (!open && rise.x < 0.003f) rise.Snap(0);
    string was = over;
    over = "";
    bool inside = open && mouse && Panel.Contains(cur);
    if (inside) {
      BarSlot s = carry == null ? At(cur) : null;
      if (s != null) over = s.d.n;
      else if (OverCan(cur, 0)) over = "can";
    }
    if (over != was) {
      overAt = t;
      BarSlot n = Hovered;
      if (n != null && !n.gone && carry == null) {
        n.hop.v += 46 * e;
        n.tip.v += (n.d.idx % 2 == 0 ? 1 : -1) * 130;
      }
    }
    foreach (BarSlot s in slots) {
      if (s.pull > 0 && !s.gone) s.hop.Snap(s.pull);
      else s.hop.To(s.d.n == over && !s.gone && carry == null ? 3 * e : 0, 4.2f, 0.34f, dt);
      s.tip.To(0, 3.6f, 0.22f, dt);
      s.glow.To(s.d.n == over ? 1 : 0, 7, 1, dt);
      s.q.t = (float)(t % 1000);
    }
    lid.To(!float.IsNaN(lidTo) ? lidTo : over == "can" && (carry != null || hold > 0) ? 1 : over == "can" ? 0.22f
        : 0, 5, 0.45f, dt);
    bump.To(0, 6, 0.3f, dt);
    big.To(guest || carry == "clawd" && over == "can" ? BIG : 1, 3.0f, 0.5f, dt);
    if (big.x < 0.6f) big.x = 0.6f;
  }
  public void Refuse(BarSlot s, string why) {
    s.tip.v += 260;
    note = why;
    noteUntil = now + 1.8;
  }

  // ---------- the picture ----------
  public void Draw(Graphics g) {
    float t0 = Top, z = e / 2f;
    SmoothingMode sm = g.SmoothingMode;
    g.SmoothingMode = SmoothingMode.AntiAlias;
    g.PixelOffsetMode = PixelOffsetMode.Half;
    float rad = 14 * z, below = 30;
    for (int i = 9; i > 0; i--)
      Ink.RR(g, Color.FromArgb(8, 0, 0, 0), x - i * 1.4f, t0 - i * 1.2f + 3, w + i * 2.8f, h + below, rad + i);
    Ink.RR(g, LINE, x - 1, t0 - 1, w + 2, h + below, rad + 1);
    Ink.RR(g, BG, x, t0, w, h + below, rad);
    using (Pen hp = new Pen(Color.FromArgb(20, 255, 255, 255), 1))
      g.DrawLine(hp, x + rad, t0 + 0.5f, x + w - rad, t0 + 0.5f);
    float sy = (float)Math.Round(t0 + h - shelf);
    g.SmoothingMode = SmoothingMode.None;
    Ink.R(g, SHELF, x + 10 * z, sy, w - 20 * z, 2 * z);
    g.SmoothingMode = SmoothingMode.AntiAlias;
    float dx = canCell.X - 9 * z;
    Ink.R(g, LINE, (float)Math.Round(dx), t0 + 14 * z, 1, h - 30 * z);
    foreach (BarSlot s in slots) {
      float mid = s.cell.X + s.cell.Width / 2, y = sy - s.foot + e;
      if (s.glow.x > 0.02f && !s.gone)
        Ink.RR(g, Ink.A(CARD, s.glow.x), s.cell.X + 1, t0 + 5 * z, s.cell.Width - 2, h - 13 * z, 9 * z);
      if (s.gone) {
        Ghost(g, s, (float)Math.Round(mid - s.cx), y);
        continue;
      }
      g.SmoothingMode = SmoothingMode.None;
      int up = (int)Math.Round(Math.Max(0, s.hop.x) / e) * e;
      float sw = s.w * (up > 0 ? 0.62f : 0.8f);
      Ink.R(g, Color.FromArgb(up > 0 ? 70 : 120, 0, 0, 0), (float)Math.Round((mid - sw / 2) / e) * e, sy,
          (float)Math.Round(sw / e) * e, e);
      float tilt = (float)Math.Round(s.tip.x / 3) * 3;
      int key = (int)tilt * 1000 + (Alive(s.d.n) ? (int)(s.q.t * 12) % 997 : 0);
      if (key != s.key) {
        s.key = key;
        Kit.Begin(k, s.d.barView, s.d.barPitch, s.d.barTilt + tilt, 0, -s.d.cy, 1e9f);
        s.d.m(s.q);
        Kit.Out(s.pic, null);
      }
      s.pic.Show(g, (float)Math.Round(mid - s.cx), y - up, e);
      g.SmoothingMode = SmoothingMode.AntiAlias;
    }
    // the trash can
    float cy = sy + e;
    if (over == "can") Ink.RR(g, Ink.A(CARD, 1), canCell.X + 1, t0 + 5 * z, canCell.Width - 2, h - 13 * z, 9 * z);
    g.SmoothingMode = SmoothingMode.None;
    float bk = k * big.x;
    int ck = (int)(lid.x * 40) * 100 + (int)(bump.x * 30) + (int)(big.x * 50) * 100000;
    if (ck != canKey) {
      canKey = ck;
      ToyLook q = new ToyLook();
      q.a = Math.Max(0, lid.x);
      q.b = Math.Max(0, bump.x);
      Kit.Begin(bk, 90, 14, 0, 0, -6, 1e9f);
      ToyArt.half = 0;
      ToyArt.Can(q);
      Kit.Out(can, null);
    }
    float sh2 = (float)Math.Round(7 * big.x);
    Ink.R(g, Color.FromArgb(120, 0, 0, 0), canX - sh2 * e, sy, 2 * sh2 * e, e);
    if (inCan == null && !guest) can.Show(g, canX, cy, e);
    else {
      ToyLook q = new ToyLook();
      q.a = Math.Max(0, lid.x);
      q.b = Math.Max(0, bump.x);
      for (int i = 1; i < (guest ? 2 : 3); i++) {
        Kit.Begin(bk, 90, 14, 0, 0, -6, 1e9f);
        ToyArt.half = i;
        ToyArt.noLid = capped;
        ToyArt.Can(q);
        Kit.Out(canF, null);
        ToyArt.half = 0;
        ToyArt.noLid = false;
        canF.Show(g, canX, cy, e);
        if (i == 1 && inCan != null) inCan(g);
      }
    }
    g.SmoothingMode = SmoothingMode.AntiAlias;
    if (hold > 0) {
      float r = 12 * z;
      PointF c = new PointF(canCell.Right - 13 * z, t0 + 18 * z);
      using (Pen p = new Pen(LINE, 3 * z)) g.DrawEllipse(p, c.X - r / 2, c.Y - r / 2, r, r);
      using (Pen p = new Pen(ACC, 3 * z)) g.DrawArc(p, c.X - r / 2, c.Y - r / 2, r, r, -90, 360 * Math.Min(1, hold));
    }
    if (!apart) Label(g, z, t0);
    g.SmoothingMode = sm;
  }
  // these move a little even when nobody touches them: the flame, the lamp, the leaves
  static bool Alive(string n) { return n == "cake" || n == "nuke" || n == "plant"; }
  // it is out there: only its dark shape is left
  void Ghost(Graphics g, BarSlot s, float X, float y) {
    g.SmoothingMode = SmoothingMode.None;
    s.pic.Tint(g, X, y, e, 0.105f, 0.11f, 0.125f);
    g.SmoothingMode = SmoothingMode.AntiAlias;
  }
  void Label(Graphics g, float z, float t0) {
    string a = null, b = null;
    float mx = 0;
    BarSlot s = Hovered;
    if (note != null && now < noteUntil && s != null) {
      a = note;
      mx = s.cell.X + s.cell.Width / 2;
    } else if (s != null) {
      a = s.d.label;
      b = s.gone ? "it's out there" : s.d.n == "nuke" ? "they have no idea" : null;
      mx = s.cell.X + s.cell.Width / 2;
    } else if (over == "can") {
      a = "trash";
      b = guest ? "occupied" : "hold to clear all";
      mx = canX;
    }
    if (a == null) return;
    // a big can needs the room above it for the one who is in it
    float k1 = Buddy.Ease((float)Math.Min(1, (now - overAt) / 0.12));
    if (k1 <= 0.02f) return;
    Font f = Ink.F(12.5f * z, true), f2 = Ink.F(12.5f * z, false);
    float wa = Ink.Measure(a, f).Width, wb = b == null ? 0 : Ink.Measure(b, f2).Width + 7 * z, lw = wa + wb + 20 * z,
        lh = 24 * z, lx = Math.Max(x + 4, Math.Min(x + w - lw - 4, mx - lw / 2)), ly = t0 - lh - 8 * z +
        (1 - k1) * 5 * z;
    if (s == null && big.x > 1.1f) lx = canX - 7.8f * k * e * big.x - lw - 6 * z;
    Ink.RR(g, Ink.A(LINE, k1), lx - 1, ly - 1, lw + 2, lh + 2, 8 * z + 1);
    Ink.RR(g, Ink.A(BG, k1), lx, ly, lw, lh, 8 * z);
    float ty = ly + (lh - Ink.Measure(a, f).Height) / 2 - 0.5f;
    Ink.Text(g, a, f, Ink.A(TX, k1), lx + 10 * z, ty);
    if (b != null) Ink.Text(g, b, f2, Ink.A(DIM, k1), lx + 10 * z + wa + 7 * z, ty);
  }
}
