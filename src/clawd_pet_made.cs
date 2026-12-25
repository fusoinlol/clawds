// Clawd the desktop pet, the toy box: what they MAKE stays until the owner throws it away: pictures, the snowman, the sand castle, the small
// house of cards, paper planes, photos, letters, the scarf.
//   Work      one piece: who made it and when, exactly what it looks like (a picture is kept letter by letter, not by its name), where it is
//   Gallery   the list, where the pieces stand, how they fall and are carried, what is drawn
//   clawd_pet_madefile.cs: its file.   clawd_pet_madeacts.cs: what the two of them do with the pieces
// Rules: a piece is in the list and on the disk from the moment it is finished. Only the can takes it out of the list
// (Bin), nothing else does. A piece in his
// paws that he loses, however that happens, falls and lies there. On a screen that is not there it waits and is not drawn.
// What stands on the floor is not in the world of weight and costs nothing: a few quiet pictures, painted again only
// when something about them changes.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;

class Work {
  // rows: a flat one, row by row, letters as in Ink.PAL. home: the screen it belongs to
  public string id, kind, art = "-", rows = "", day = "-", home = "";
  public int who = 1, n, frame, face = 1;
  // where it is on that screen: from its left edge, how high above the floor, how it is turned
  public float rx, up, a0;
  // hand: the owner has put it there. loose: nobody has
  public Mon mon;
  public TBody b;
  public TWorld w;
  public bool still, hand, loose;
  public float soot, see = 1, slideTo = float.NaN;
  public double madeAt, lookedAt, waitTill, takeT = -9, letAt = -99;
  // how: up | push | scene (a script moves it) | proxy (something else is drawn for it: in his paw, the plane that flies, the easel)
  public Buddy by;
  public object hold;
  public string how;
  public Toy toy;
  public ToyItem easel;
  public float fx, fy, fa;
  public double fallAt = -1;
  public Bitmap pic;
  public float L, T;
  public int cell = 2, pw, ph;
  public string key = "";
  public int[] flat;
  public int fw, fh;
  public bool Flat { get { return rows != ""; } }
  public float Half { get { return (b.Rgt - b.Lft) / 2; } }
  public bool Upright { get { return Math.Abs(b.Tilt) < 12; } }
  public bool Proxy { get { return how == "proxy"; } }
}

partial class ToyBox {
  public readonly Gallery gal;
  public partial class Gallery {
    readonly ToyBox X;
    readonly PetBrain K;
    public readonly List<Work> all = new List<Work>();
    public readonly List<string> gone = new List<string>();
    public Work drag;
    public bool dirty;
    bool stale = true;
    double t;
    float dt;
    public Gallery(ToyBox x) {
      X = x;
      K = x.K;
      for (int i = 0; i < 2; i++) {
        posts[i] = new TBody(FLESH, 1);
        posts[i].id = -1 - i;
        posts[i].post = true;
        posts[i].awake = false;
      }
    }
    public int Count { get { return all.Count; } }
    public bool Falls {
      get {
        foreach (Work w in all) if (w.fallAt >= 0) return true;
        return false;
      }
    }
    public bool Has(Work w, Buddy b) { return w != null && w.by == b && w.fallAt < 0; }
    public bool HasPic(string name) {
      foreach (Work w in all) if (w.art == name) return true;
      return false;
    }

    // ---------- a new one ----------
    // x, foot: where it is seen at this moment. rows "" = one of the solid ones
    public Work Make(Buddy b, string kind, string art, string rows, int n, float x, float foot, int face) {
      Work w = new Work();
      w.kind = kind;
      w.art = art == "" ? "-" : art;
      w.rows = rows.Replace(' ', '.');
      w.who = b == null ? 2 : b.who;
      w.n = n;
      w.face = face;
      w.frame = K.rnd.Next(4);
      w.id = NewId();
      w.day = K.W.Local.ToString("yyyy-MM-dd", Inv);
      w.madeAt = w.lookedAt = K.tNow;
      w.loose = true;
      Shape(w, b == null ? K.MonAt(x, foot) : b.mon.All);
      w.b.x = x;
      w.b.y = foot - w.b.d.cy * w.cell;
      w.b.Turned();
      all.Add(w);
      w.still = true;
      Note(w);
      stale = true;
      K.Log("made " + kind + " " + w.art + " by " + w.who + ", " + all.Count + " now");
      K.Tell("made", kind, w.who);
      Save(false, true);
      return w;
    }
    string NewId() {
      while (true) {
        string s = ((long)Math.Max(0, K.tNow)).ToString("x") + "-" + K.rnd.Next(0x10000).ToString("x4");
        bool used = gone.Contains(s);
        foreach (Work w in all) if (w.id == s) used = true;
        if (!used) return s;
      }
    }

    // ---------- its look ----------
    static readonly Color[] WOOD = { Color.FromArgb(122, 78, 44), Color.FromArgb(82, 52, 36),
        Color.FromArgb(196, 146, 62), Color.FromArgb(206, 198, 184) };
    static readonly Color[] WOODL = { Color.FromArgb(158, 106, 62), Color.FromArgb(112, 74, 50),
        Color.FromArgb(232, 190, 104), Color.FromArgb(236, 230, 218) };
    static void Canvas(Work w) {
      string[] r = w.rows.Split('/');
      int cw = 0, f = w.kind == "pic" ? 1 : 0;
      foreach (string q in r) cw = Math.Max(cw, q.Length);
      w.fw = cw + 2 * f;
      w.fh = r.Length + 2 * f;
      w.flat = new int[w.fw * w.fh];
      if (f > 0)
        for (int j = 0; j < w.fh; j++)
          for (int i = 0; i < w.fw; i++)
            w.flat[j * w.fw + i] = (j == 0 || i == 0 && j < w.fh - 1 ? WOODL : WOOD)[w.frame & 3].ToArgb();
      for (int j = 0; j < r.Length; j++)
        for (int i = 0; i < r[j].Length; i++) {
          Color c;
          if (Ink.PAL.TryGetValue(r[j][i], out c)) w.flat[(j + f) * w.fw + i + f] = c.ToArgb();
        }
    }
    Sheet Solid(Work w, float tilt, float cy) {
      Sheet p = new Sheet();
      float k = w.mon.u * Buddy.GU / w.mon.e, yaw = 90, pitch = 10;
      Prop q = w.kind == "castle" || w.kind == "cards" ? Props.Get(w.kind == "cards" ? "cardhouse" : "castle") : null;
      if (q != null) {
        yaw = q.view;
        pitch = q.pitch;
      } else if (w.kind == "snowman") {
        yaw = 26;
        pitch = 8;
      } else if (w.kind == "plane") {
        yaw = w.face * 80;
        pitch = 42;
      }
      Things.t = 0;
      Things.swing = Things.twist = Things.lee = 0;
      Things.home = K.A;
      Things.up = 0.5f;
      Things.fore = 0;
      Things.flip = 1;
      Things.tip = 1;
      Kit.Begin(k, yaw, pitch, tilt, 0, -cy / (k * (float)Math.Cos(pitch / 57.29578f)), 1e9f);
      if (q != null) {
        global::Look o = new global::Look();
        o.a = w.kind == "castle" ? 1 : 0;
        o.n = w.n;
        if (w.kind == "cards" && w.n < 3) Kit.Move(7, 0, 0);
        q.m(o);
        if (w.kind == "castle") Kit.Tube(Props.OAK, 0, -11.6f, 0, 0, -17.6f, 0, 0.75f, 0.75f, null, 6);
      } else if (w.kind == "snowman") Things.Snowman(w.n / 10f / Buddy.GU, 4, 0);
      else {
        Kit.Move(0, -3.6f, 0);
        Kit.TurnX(w.face * 14);
        Things.Plane(1.5f);
      }
      Kit.Out(p, null);
      return p;
    }
    static float Heavy(string kind) {
      switch (kind) {
        case "snowman":
          return 3;
        case "castle":
          return 2;
        case "pic":
          return 0.6f;
        case "scarf":
        case "cards":
          return 0.3f;
        default:
          return 0.16f;
      }
    }
    // the piece on this screen: how big its pixels are, its outline and its weight. It keeps its place and stays on what it stands on
    void Shape(Work w, Mon m) {
      w.mon = m;
      w.cell = w.Flat ? Math.Max(1, (int)Math.Round(m.e * 0.75)) : m.e;
      w.key = "";
      float l, tp, r, bt;
      if (w.Flat) {
        Canvas(w);
        l = -w.fw / 2f;
        r = -l;
        tp = -w.fh;
        bt = 0;
      } else {
        Sheet s = Solid(w, 0, 0);
        RectangleF q = s.Box;
        s.Free();
        l = q.Left;
        r = q.Right;
        tp = q.Top;
        bt = q.Bottom;
      }
      ToyDef d = new ToyDef();
      d.n = "made";
      d.mass = Heavy(w.kind);
      d.hop = 0.2f;
      d.rub = 0.7f;
      d.cy = -(tp + bt) / 2;
      d.w = (r - l) / 2;
      d.h = bt - tp;
      d.hull = new float[] { l, bt, l, tp, r, tp, r, bt };
      TBody o = w.b, b = new TBody(d, w.cell);
      b.id = 1;
      if (o != null) {
        b.x = o.x;
        b.y = o.y;
        b.a = o.a;
        b.vx = o.vx;
        b.vy = o.vy;
        b.w = o.w;
        b.Turned();
        b.y += o.Low - b.Low;
      }
      b.Turned();
      w.b = b;
      if (w.w != null) {
        w.w.All.Clear();
        w.w.All.Add(b);
      }
      stale = true;
    }
    static int Steps(float soot) { return soot <= 0.02f ? 0 : 1 + (int)(Math.Min(0.99f, soot) * 4); }
    // the picture of it, made again only when it is turned or its soot has changed: one pixel for one of its own, the
    // small shadow to the right and below is part of it
    void Render(Work w) {
      float tilt = (float)Math.Round(w.b.Tilt / 1.5f) * 1.5f;
      int sm = Steps(w.soot);
      string k = w.cell + "|" + tilt.ToString("0.0", Inv) + "|" + sm;
      if (k == w.key && w.pic != null) return;
      w.key = k;
      if (w.pic != null) w.pic.Dispose();
      int[] px;
      int pw, ph;
      if (w.Flat) {
        double a = tilt / 57.29578, c = Math.Cos(a), s = Math.Sin(a);
        if (Math.Abs(tilt) % 90 < 0.01f) {
          c = Math.Round(c);
          s = Math.Round(s);
        }
        pw = (int)Math.Ceiling(Math.Abs(w.fw * c) + Math.Abs(w.fh * s) - 0.01);
        ph = (int)Math.Ceiling(Math.Abs(w.fw * s) + Math.Abs(w.fh * c) - 0.01);
        px = new int[pw * ph];
        w.L = -pw / 2f;
        w.T = -ph / 2f;
        for (int j = 0; j < ph; j++)
          for (int i = 0; i < pw; i++) {
            double x = i + 0.5 - pw / 2.0, y = j + 0.5 - ph / 2.0;
            int u = (int)Math.Floor(x * c + y * s + w.fw / 2.0), v = (int)Math.Floor(-x * s + y * c + w.fh / 2.0);
            if (u >= 0 && v >= 0 && u < w.fw && v < w.fh) px[j * pw + i] = w.flat[v * w.fw + u];
          }
      } else {
        Sheet p = Solid(w, tilt, w.b.d.cy);
        RectangleF q = p.Box;
        Bitmap z = p.Copy();
        p.Free();
        pw = z == null ? 1 : z.Width;
        ph = z == null ? 1 : z.Height;
        px = new int[pw * ph];
        w.L = q.Left;
        w.T = q.Top + w.b.d.cy;
        if (z != null) {
          BitmapData d = z.LockBits(new Rectangle(0, 0, pw, ph), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
          for (int j = 0; j < ph; j++)
            Pixels.Read(new IntPtr(d.Scan0.ToInt64() + (long)j * d.Stride), px, j * pw, pw);
          z.UnlockBits(d);
          z.Dispose();
        }
      }
      w.pw = pw;
      w.ph = ph;
      w.pic = new Bitmap(pw + 1, ph + 1, PixelFormat.Format32bppPArgb);
      int[] row = new int[pw + 1];
      BitmapData o = w.pic.LockBits(new Rectangle(0, 0, pw + 1, ph + 1), ImageLockMode.WriteOnly,
          PixelFormat.Format32bppPArgb);
      for (int j = 0; j <= ph; j++) {
        for (int i = 0; i <= pw; i++) {
          int v = i < pw && j < ph ? px[j * pw + i] : 0, al = v >> 24 & 255;
          if (al == 0) {
            row[i] = i > 0 && j > 0 && (px[(j - 1) * pw + i - 1] >> 24 & 255) > 127 ? 87 << 24 : 0;
            continue;
          }
          int R = v >> 16 & 255, G = v >> 8 & 255, B = v & 255;
          if (sm > 0) {
            float f = sm / 4f * (0.42f + 0.40f * (((i * 73 ^ j * 151 ^ i * j * 7) & 15) / 15f));
            R += (int)((34 - R) * f);
            G += (int)((31 - G) * f);
            B += (int)((33 - B) * f);
          }
          row[i] = al << 24 | R * al / 255 << 16 | G * al / 255 << 8 | B * al / 255;
        }
        Pixels.Write(row, 0, new IntPtr(o.Scan0.ToInt64() + (long)j * o.Stride), pw + 1);
      }
      w.pic.UnlockBits(o);
    }
    Rectangle Area(Work w, int rise) {
      Render(w);
      int x = (int)Math.Round(w.b.x + w.L * w.cell), bot = (int)Math.Round(w.b.y + (w.T + w.ph) * w.cell);
      if (w.still && w.mon != null && w.b.Low > w.mon.ground - 1) bot = (int)w.mon.ground;
      bot -= rise * w.cell;
      return new Rectangle(x, bot - w.ph * w.cell, (w.pw + 1) * w.cell, (w.ph + 1) * w.cell);
    }
    static void Draw(Graphics g, Work w, Rectangle r) {
      g.InterpolationMode = InterpolationMode.NearestNeighbor;
      g.PixelOffsetMode = PixelOffsetMode.Half;
      g.DrawImage(w.pic, r, new Rectangle(0, 0, w.pw + 1, w.ph + 1), GraphicsUnit.Pixel);
    }

    // ---------- which screen ----------
    string KeyOf(Mon m) {
      m = m.All;
      return (m == K.H ? "m" : "s") + "," + m.scr.X.ToString(Inv) + "," + m.scr.Y.ToString(Inv) + "," +
          m.scr.Width.ToString(Inv) + "," + m.scr.Height.ToString(Inv);
    }
    // the main one is the main one, whatever its size is now. Another one: the very same, or one at the same corner,
    // or one of the same size. Null: it is not there
    Mon Match(string home) {
      if (home.StartsWith("m")) return K.H;
      Mon best = null;
      string[] a = home.Split(',');
      foreach (Mon m in K.mons) {
        if (m == K.H) continue;
        string k = KeyOf(m);
        if (k == home) return m;
        if (a.Length < 5) continue;
        string[] q = k.Split(',');
        if (q[1] == a[1] && q[2] == a[2] || best == null && q[3] == a[3] && q[4] == a[4]) best = m;
      }
      return best;
    }
    // what is written down about its place
    void Note(Work w) {
      if (w.mon == null) return;
      w.home = KeyOf(w.mon);
      w.rx = w.b.x - w.mon.scr.Left;
      w.up = Math.Max(0, w.mon.ground - w.b.Low);
      w.a0 = w.b.a;
    }
    readonly List<object> had = new List<object>();
    void Screens() {
      bool same = had.Count == K.mons.Count;
      for (int i = 0; i < had.Count && same; i++) same = object.ReferenceEquals(had[i], K.mons[i]);
      if (same) return;
      had.Clear();
      foreach (Mon m in K.mons) had.Add(m);
      foreach (Work w in all) if (w != drag && w.by == null && w.fallAt < 0) Put(w);
    }
    // from what is written down to its place on the screen
    void Put(Work w) {
      Mon m = Match(w.home);
      stale = true;
      if (m == null) {
        if (w.mon != null) K.Log("a piece waits for its screen: " + w.kind);
        w.mon = null;
        w.still = false;
        w.w = null;
        return;
      }
      string[] a = w.home.Split(',');
      float was = a.Length > 4 ? N(a[3]) : 0, x = was > 0 && Math.Abs(was - m.scr.Width) > 1
          ? w.rx * m.scr.Width / was : w.rx;
      Shape(w, m);
      TBody b = w.b;
      b.a = w.a0;
      b.x = m.scr.Left + x;
      b.Turned();
      b.y += m.ground - w.up - b.Low;
      b.Turned();
      Inside(w);
      w.slideTo = float.NaN;
      w.w = null;
      w.still = w.up < 3;
      if (!w.still) {
        bool d = dirty;
        Loose(w, 0, 0, 0);
        dirty = d;
        w.waitTill = -1;
      }
    }
    static void Inside(Work w) {
      float dx = w.b.Lft < w.mon.work.Left ? w.mon.work.Left - w.b.Lft : w.b.Rgt > w.mon.work.Right
          ? w.mon.work.Right - w.b.Rgt : 0;
      if (dx != 0) {
        w.b.x += dx;
        w.b.Turned();
      }
    }

    // ---------- in his paws, out of them ----------
    public void Take(Work w, Buddy b, string how) {
      if (w.fallAt >= 0) return;
      w.by = b;
      w.hold = X.Doing(b);
      w.how = how;
      w.still = false;
      w.w = null;
      w.slideTo = float.NaN;
      w.fx = w.b.x;
      w.fy = w.b.y;
      w.fa = w.b.a;
      w.takeT = K.tNow;
      w.loose = true;
      w.hand = false;
      w.mon = b.mon.All;
      if (how != "proxy") {
        all.Remove(w);
        all.Add(w);
        w.toy = null;
        if (w.easel != null) {
          w.easel.q.c = w.easel.q.d = 0;
          w.easel = null;
        }
      }
      stale = true;
    }
    // it stands on the floor where it is, now
    public void Settle(Work w, bool placed) {
      TBody b = w.b;
      float a = b.Tilt, q = (float)Math.Round(a / 90) * 90;
      if (Math.Abs(a - q) < 5) b.a = q / 57.29578f;
      b.vx = b.vy = b.w = 0;
      b.held = b.off = false;
      b.Turned();
      b.y += w.mon.ground - b.Low;
      b.Turned();
      Inside(w);
      w.by = null;
      w.hold = null;
      w.how = null;
      w.toy = null;
      w.easel = null;
      w.w = null;
      w.still = true;
      if (placed) w.loose = false;
      Note(w);
      stale = true;
      dirty = true;
      if (!w.Flat && !placed) Aside(w);
    }
    // two solid ones in the same place, or one right where a Clawd sits or lives (nobody sits inside a snowman): the new one slides off to the side
    void Aside(Work w) {
      float best = float.NaN, h = w.Half;
      bool over = false;
      foreach (Work o in all)
        if (o != w && o.still && !o.Flat && o.mon == w.mon && Math.Abs(o.b.x - w.b.x) < (o.Half + h) * 0.6f)
          over = true;
      List<float[]> sit = Sits(w.mon);
      if (Inside(sit, w.b.Lft, w.b.Rgt) > 2) over = true;
      if (!over) return;
      foreach (float[] z in sit)
        for (int d = 0; d < 2; d++) {
          float x = d == 0 ? z[0] - h - 1 : z[1] + h + 1;
          if (x - h < w.mon.work.Left || x + h > w.mon.work.Right || Inside(sit, x - h, x + h) > 0) continue;
          bool free = true;
          foreach (Work p in all)
            if (p != w && p.still && !p.Flat && p.mon == w.mon && Math.Abs(p.b.x - x) < p.Half + h) free = false;
          if (free && (float.IsNaN(best) || Math.Abs(x - w.b.x) < Math.Abs(best - w.b.x))) best = x;
        }
      foreach (Work o in all)
        if (o != w && o.still && !o.Flat && o.mon == w.mon)
          for (int d = -1; d < 2; d += 2) {
            float x = o.b.x + d * (o.Half + h + 2);
            if (x - h < w.mon.work.Left || x + h > w.mon.work.Right || Inside(sit, x - h, x + h) > 0) continue;
            bool free = true;
            foreach (Work p in all)
              if (p != w && p.still && !p.Flat && p.mon == w.mon && Math.Abs(p.b.x - x) < p.Half + h) free = false;
            if (free && (float.IsNaN(best) || Math.Abs(x - w.b.x) < Math.Abs(best - w.b.x))) best = x;
          }
      if (!float.IsNaN(best) && Math.Abs(best - w.b.x) < 60 * w.mon.u) w.slideTo = best;
    }
    // it falls, from where it is seen now
    public void Loose(Work w, float vx, float vy, float turn) {
      w.by = null;
      w.hold = null;
      w.how = null;
      w.toy = null;
      if (w.easel != null) {
        w.easel.q.c = w.easel.q.d = 0;
        w.easel = null;
      }
      w.still = false;
      TBody b = w.b;
      b.held = b.off = false;
      b.vx = vx;
      b.vy = vy;
      b.w = turn;
      b.pass.Clear();
      b.above.Clear();
      foreach (TBody p in posts) b.pass.Add(p);
      World(w);
      if (b.Low > w.mon.ground) {
        b.y -= b.Low - w.mon.ground;
        b.Turned();
      }
      b.Wake();
      stale = true;
      dirty = true;
    }
    void World(Work w) {
      if (w.w == null) {
        w.w = new TWorld();
        Work z = w;
        w.w.Bump = delegate(TBody a, TBody o, float v, float x, float y, float land) { Bumped(z, o, v, x, y); };
      }
      w.w.All.Clear();
      w.w.All.Add(w.b);
      w.w.grav = 2.5f * K.H.scr.Height;
      TBody b = w.b;
      Mon m = w.mon;
      b.floor = m.ground;
      b.top = m.scr.Top - 1500;
      b.left = w == drag ? -1e9f : m.work.Left;
      b.right = w == drag ? 1e9f : m.work.Right;
    }
    void Bumped(Work w, TBody o, float v, float x, float y) {
      if (v < 200) return;
      if (o != null && o.post) {
        Buddy c = o == posts[0] ? K.A : K.B;
        c.Jolt(-Math.Min(5, v / 300), 0);
        K.SparkAt(w.mon, x, y, 3);
      } else if (v > 260) K.FxAt(w.mon, "puff", x, y - 2, 2, -12, Color.Empty);
    }
    bool Holds(Work w) {
      Buddy b = w.by;
      if (!b.Out || b.away) return false;
      return w.hold is string ? K.duo == (string)w.hold : w.hold != null && w.hold == (object)b.act;
    }
    // after the two of them have moved
    public void Late() { foreach (Work w in all) if (w.by != null && w.by.Out && w.fallAt < 0) InPaws(w); }
    void InPaws(Work w) {
      Buddy b = w.by;
      TBody q = w.b;
      if (w.how == "scene" || w.how == "push") return;
      if (w.mon != b.mon) {
        Shape(w, b.mon.All);
        q = w.b;
      }
      if (w.how == "up") {
        float k = b.u * Buddy.GU, y = Math.Min(-11.75f * b.SY - 0.6f - b.HatTall / Buddy.GU, b.PawAt(1).y - 0.6f),
            h = w.b.d.h * w.cell / 2;
        V c = b.FromHips(0, y * k - h);
        float e = Buddy.Ease((float)((K.tNow - w.takeT) / 0.25)), a = b.RotDeg / 57.29578f;
        if (e < 1) {
          c = new V(w.fx + (c.x - w.fx) * e, w.fy + (c.y - w.fy) * e);
          a = w.fa + (float)Math.IEEERemainder(a - w.fa, 6.2831853) * e;
        }
        q.x = c.x;
        q.y = c.y;
        q.a = a;
        q.Turned();
        return;
      }
      if (w.toy != null) {
        q.x = w.toy.x;
        q.y = w.toy.y - w.b.d.h * w.cell / 2;
        int f = w.toy.dir < 0 ? -1 : 1;
        if (f != w.face) {
          w.face = f;
          Shape(w, w.mon);
        }
      } else if (w.easel != null) {
        q.x = w.easel.b.x;
        q.y = w.easel.b.Foot - 16.2f * w.easel.b.k;
      } else {
        V h = b.Hand(1);
        q.x = h.x;
        q.y = h.y;
      }
      w.b.a = 0;
      w.b.Turned();
    }

    // ---------- the mouse ----------
    public Work At(PointF p) {
      for (int i = all.Count - 1; i >= 0; i--) {
        Work w = all[i];
        if (w.mon == null || w.Proxy || w.fallAt >= 0 || w.see < 0.1f || !Feels(w, p)) continue;
        return w;
      }
      return null;
    }
    bool Feels(Work w, PointF p) {
      if (Math.Abs(p.X - w.b.x) > w.b.reach + 4 || Math.Abs(p.Y - w.b.y) > w.b.reach + 12) return false;
      return w.b.Has(p.X, p.Y + Rank(w) * w.cell, 2.5f);
    }
    public static bool Mine(string id) { return id.StartsWith("made"); }
    public void Press(PointF at) {
      Work w = At(at);
      if (w != null) Grab(w, at);
    }
    public void Grab(Work w, PointF at) {
      Buddy b = w.by;
      if (w.w == null || w.by != null) { w.b.vx = w.b.vy = w.b.w = 0; }
      w.by = null;
      w.how = null;
      w.hold = null;
      w.slideTo = float.NaN;
      drag = w;
      w.still = false;
      w.waitTill = 0;
      all.Remove(w);
      all.Add(w);
      X.hn = 0;
      World(w);
      w.w.Grab(w.b, at.X, at.Y, 70);
      w.takeT = -9;
      stale = true;
      K.Log("a piece up: " + w.kind + " " + w.art);
      if (b != null && X.Can(b)) {
        K.BoxStop();
        K.MyTurn(b);
        b.Do("given", 1, b.MadeTaken(w));
        K.MyTurn(null);
      }
    }
    void Dragged() {
      Work w = drag;
      int i = X.hn % HN;
      X.hx[i] = K.cur.X;
      X.hy[i] = K.cur.Y;
      X.ht[i] = t;
      X.hn++;
      Mon m = K.MonAt(K.cur.X, K.cur.Y);
      if (m != w.mon) {
        if (m.e == w.mon.e && Math.Abs(m.u - w.mon.u) < 0.01f) w.mon = m;
        else {
          Shape(w, m);
          PointF c = w.b.In(K.cur.X, K.cur.Y);
          float hx = w.b.d.w * w.cell * 0.9f, hy = w.b.d.h * w.cell * 0.45f;
          w.b.x += c.X - Cl(c.X, -hx, hx);
          w.b.y += c.Y - Cl(c.Y, -hy, hy);
          w.b.Turned();
          w.w.Grab(w.b, K.cur.X, K.cur.Y, 70);
        }
        World(w);
      }
      w.b.tx = K.cur.X;
      w.b.ty = K.cur.Y;
      w.w.Step(dt);
      if (!K.W.LeftDown()) LetGo();
    }
    void LetGo() {
      Work w = drag;
      drag = null;
      PointF v = X.Flick();
      float sp = (float)Math.Sqrt(v.X * v.X + v.Y * v.Y), m = sp > 4200 ? 4200 / sp : 1;
      w.w.Drop(w.b);
      w.letAt = t;
      dirty = true;
      if (X.bar.open && X.bar.OverCan(K.cur, 8) && sp < 1500) {
        Fall(w);
        return;
      }
      Buddy b = sp < 1300 ? X.Under(K.cur, 7 * w.mon.u) : null;
      if (b != null && X.Can(b)) {
        K.BoxStop();
        K.MyTurn(b);
        b.Do("given", 1, b.MadeGiven(w));
        Take(w, b, "up");
        K.MyTurn(null);
        K.Log("a piece given to " + b.who);
        return;
      }
      if (sp > 120) Loose(w, v.X * m, v.Y * m, w.b.w);
      else Loose(w, w.b.vx * 0.3f, w.b.vy * 0.3f, w.b.w * 0.5f);
      w.hand = true;
      w.loose = false;
      K.Log("a piece down: " + w.kind + " " + (int)sp);
    }
    // into the can: this is the ONLY way out of the list
    void Fall(Work w) {
      w.fallAt = t;
      w.fx = w.b.x;
      w.fy = w.b.y;
      w.fa = w.b.a;
      w.w = null;
      w.still = false;
      stale = true;
      K.Log("a piece into the can: " + w.kind + " " + w.art);
    }
    void Bin(Work w) {
      all.Remove(w);
      gone.Add(w.id);
      if (w.pic != null) w.pic.Dispose();
      w.pic = null;
      stale = true;
      X.bar.bump.v += 9;
      X.bar.lid.v -= 5;
      Save(false, true);
      Buddy b = K.Who(w.who);
      if (b != null && X.Can(b) && !b.Asleep && !K.HandOn(b)) {
        K.MyTurn(b);
        b.Over("keepgone", b.MadeGone());
        K.MyTurn(null);
      }
    }
    void FallStep(Work w) {
      ToyBar bar = X.bar;
      float a = (float)(t - w.fallAt) / 0.36f;
      if (!bar.Up || a >= 1) {
        Bin(w);
        return;
      }
      PointF c = bar.CanMouth;
      bar.lid.x = Math.Max(bar.lid.x, 0.9f);
      float k = Math.Min(1, a / 0.7f), y0 = c.Y - 14 * bar.e;
      w.b.x = w.fx + (c.X - w.fx) * k;
      w.b.y = a < 0.7f ? w.fy + (y0 - w.fy) * k - 34 * bar.e * (float)Math.Sin(k * Math.PI) * 0.5f : y0 +
          34 * bar.e * (a - 0.7f) / 0.3f;
      w.b.a = w.fa + 1.6f * a;
      w.b.Turned();
    }
    public void InCan(Graphics g) {
      foreach (Work w in all)
        if (w.fallAt >= 0) {
          Rectangle r = Area(w, 0);
          Draw(g, w, r);
        }
    }

    // ---------- one frame ----------
    readonly TBody[] posts = new TBody[2];
    readonly bool[] on = new bool[2];
    void Posts() {
      for (int i = 0; i < 2; i++) {
        Buddy b = X.Two[i];
        TBody p = posts[i];
        bool o = b.Out && !b.away && b.surf != "inside" && b.surf != "none";
        if (!o) {
          on[i] = false;
          continue;
        }
        float x0 = p.x, y0 = p.y;
        b.AsPost(p);
        bool go = on[i] && dt > 0 && Math.Abs(p.x - x0) + Math.Abs(p.y - y0) < 200;
        p.vx = go ? (p.x - x0) / dt : 0;
        p.vy = go ? (p.y - y0) / dt : 0;
        on[i] = true;
      }
    }
    public void Step(double t0, float dt0) {
      t = t0;
      dt = dt0;
      if (shut && t > tryAt) {
        tryAt = t + 3;
        Load();
      }
      if (all.Count == 0) {
        if (dirty && t > saveAt) Save(false, false);
        return;
      }
      Screens();
      Chat();
      if (drag != null) Dragged();
      bool post = false;
      List<TLedge> tops = null;
      for (int i = all.Count - 1; i >= 0; i--) {
        Work w = all[i];
        if (w.soot > 0) {
          int s0 = Steps(w.soot);
          w.soot = Math.Max(0, w.soot - dt / 1200);
          if (Steps(w.soot) != s0) stale = dirty = true;
        }
        if (w.fallAt >= 0) {
          FallStep(w);
          continue;
        }
        if (w == drag || w.mon == null) continue;
        if (w.by != null) {
          if (Holds(w) || w.toy != null && K.toys.Contains(w.toy) && !w.toy.rest) {
            InPaws(w);
            continue;
          }
          InPaws(w);
          if (w.toy != null) K.toys.Remove(w.toy);
          K.Log("a piece slips out of his paws: " + w.kind);
          if (w.how == "push") {
            Settle(w, true);
            continue;
          }
          Loose(w, 0, 0, 0);
          w.loose = true;
        }
        if (w.still) {
          if (!float.IsNaN(w.slideTo)) {
            float d = w.slideTo - w.b.x, q = 420 * w.mon.s * dt;
            w.b.x += Cl(d, -q, q);
            w.b.Turned();
            stale = true;
            if (Math.Abs(d) <= q) {
              w.slideTo = float.NaN;
              Note(w);
              dirty = true;
            }
          }
          continue;
        }
        if (w.waitTill < 0) w.waitTill = t + 3;
        if (t < w.waitTill || w.w == null) continue;
        if (!post) {
          post = true;
          Posts();
          tops = X.LedgesNow(Uses);
        }
        float y0 = w.b.y;
        w.w.SetLedges(tops, dt);
        if (w.b.y != y0) stale = true;
        if (!w.w.Busy) {
          if (w.b.y != y0) {
            Note(w);
            dirty = true;
          }
          continue;
        }
        w.w.Posts.Clear();
        for (int j = 0; j < 2; j++)
          if (on[j]) {
            TBody p = posts[j];
            bool pass = w.b.pass.Contains(p);
            if (pass && w.b.on == 0 && TWorld.Deep(w.b, p) < -1) w.b.pass.Remove(p);
            else if (!pass && w.b.on != 0) w.b.pass.Add(p);
            w.w.Posts.Add(p);
          }
        w.w.Step(dt);
        if (w.b.onBody != null && w.b.onBody.post) w.b.Wake();
        if (!w.b.awake) {
          if (w.b.on == 1) Settle(w, false);
          else {
            Note(w);
            dirty = true;
          }
        }
      }
      Veil();
      MadeStep();
      if (dirty && t > saveAt) Save(false, false);
    }
    bool Uses(long id) {
      foreach (Work w in all) if (w.w != null && ToyBox.Uses(w.b, id)) return true;
      return false;
    }
    public bool LiesOn(long hwnd) {
      foreach (Work w in all) if (w.w != null && w.by == null && w.b.on >> 6 == hwnd) return true;
      return false;
    }
    // a game or a film fills that screen: nothing stands about in front of it
    bool veil;
    void Veil() {
      RectangleF r = RectangleF.Empty;
      bool typing = K.BarTyping && K.BarNow(out r);
      veil = false;
      foreach (Work w in all) {
        if (w.mon == null || w == drag) continue;
        bool way = typing && w.by == null && InWay(w.mon, r, w.b.Lft, w.b.Rgt, w.b.High, w.b.Low);
        float a = w.by == null && K.FullOn(w.mon) && !K.Film.Screen ? Math.Max(0, w.see - 0.05f) : X.Thin(w.see, way);
        if (a != w.see) {
          w.see = a;
          veil = stale = true;
        }
      }
    }
    public bool Busy {
      get {
        if (drag != null || veil) return true;
        foreach (Work w in all)
          if (w.by != null || w.fallAt >= 0 || !float.IsNaN(w.slideTo) || w.w != null && w.b.awake && w.mon != null)
            return true;
        return false;
      }
    }
    public float LoadOn(Buddy b) {
      float m = 0;
      foreach (Work w in all) if (w.by == b && w.how == "up") m = Math.Max(m, (b.Head.y - w.b.High) / b.u + 1);
      return m;
    }
    // the bang: everything on that screen is black, what stands near it falls over. Nothing is broken
    public void Swept(Mon m, float x) {
      List<Work> l = new List<Work>();
      foreach (Work w in all) {
        if (w.mon == null || w.mon != m || w == drag || w.fallAt >= 0) continue;
        w.soot = 1;
        if (w.by == null) l.Add(w);
      }
      l.Sort(delegate(Work a, Work b) { return Math.Abs(a.b.x - x).CompareTo(Math.Abs(b.b.x - x)); });
      stale = dirty = true;
      for (int i = 0; i < l.Count && i < 14; i++) {
        Work w = l[i];
        float d = w.b.x - x, k = 1 / (1 + Math.Abs(d) / (260 * m.s));
        if (k < 0.12f) break;
        bool lo = w.loose;
        Loose(w, (d < 0 ? -1 : 1) * (120 + 520 * k) * m.s, -(160 + 480 * k) * m.s, (d < 0 ? -1 : 1) * (1.5f + 3 * k));
        w.loose = lo;
      }
      if (l.Count > 0) K.Log("the bang: " + l.Count + " pieces are black");
    }
    // the scarf they had knitted for it is still there
    const string SCARF =
        "R.R.................R.R/RrrwwrrrwwrrrwwrrrwwrrR/rrrwwrrrwwrrrwwrrrwwrrr/RrrwwrrrwwrrrwwrrrwwrrR/R.RRWWRRRWWRRRWWRRRW.R";
    public void Scarf(ToyItem it) {
      Work w = Make(null, "scarf", "", SCARF, 0, it.b.x, it.b.y, 1);
      w.soot = 1;
      Loose(w, K.rnd.Next(2) == 0 ? -160 * w.mon.s : 160 * w.mon.s, -620 * w.mon.s, 5);
    }
    // a game, or he goes home: what he had in his paws stands on the floor
    public void Hide() {
      if (drag != null) {
        Work w = drag;
        drag = null;
        w.w.Drop(w.b);
        Loose(w, 0, 0, 0);
        w.hand = true;
        w.loose = false;
      }
      foreach (Work w in new List<Work>(all))
        if (w.by != null) {
          InPaws(w);
          if (w.toy != null) K.toys.Remove(w.toy);
          if (w.easel != null) w.easel.q.c = w.easel.q.d = 0;
          w.b.a = 0;
          Settle(w, false);
        }
    }

    // ---------- where he puts it ----------
    // where the box he types in was last seen, for each screen
    readonly Dictionary<string, float[]> chat = new Dictionary<string, float[]>();
    double chatAt;
    void Chat() {
      if (t < chatAt) return;
      chatAt = t + 1;
      RectangleF r;
      if (!K.BarNow(out r)) return;
      foreach (Mon m in K.mons)
        if (r.IntersectsWith(m.scr) && r.Bottom > m.ground - 40 * m.u) {
          string k = KeyOf(m);
          float[] o;
          float a = r.Left - m.scr.Left, b = r.Right - m.scr.Left;
          if (!chat.TryGetValue(k, out o) || Math.Abs(o[0] - a) + Math.Abs(o[1] - b) > 2) {
            chat[k] = new float[] { a, b };
            dirty = true;
          }
        }
    }
    // from, to: here nothing is put down. The box he types in, the toy bar, the home, where the two of them sit
    List<float[]> Closed(Mon m, bool seats) {
      List<float[]> l = new List<float[]>();
      float u = m.u;
      float[] c;
      if (chat.TryGetValue(KeyOf(m), out c))
        l.Add(new float[] { m.scr.Left + c[0] - 8 * u, m.scr.Left + c[1] + 8 * u });
      if (m == K.H) {
        if (X.bar.slots.Count == 0) {
          X.mon = K.H;
          X.Lay();
        }
        l.Add(new float[] { X.bar.x - 3 * u, X.bar.x + X.bar.w + 3 * u });
        if (K.HomeOn) l.Add(new float[] { K.homeX - 28 * u, K.homeX + 28 * u });
      }
      float fa, fb;
      if (K.Film.Before(m, out fa, out fb)) l.Add(new float[] { fa, fb });
      if (seats)
        foreach (Buddy b in X.Two) {
          if (!b.Out) continue;
          Seat q = K.SeatFor(b);
          if (q != null && q.mon == m && q.win == IntPtr.Zero) l.Add(new float[] { q.x - 9 * u, q.x + 9 * u });
        }
      return l;
    }
    List<float[]> Sits(Mon m) {
      List<float[]> l = new List<float[]>();
      float u = m.u;
      if (m == K.H && K.HomeOn) l.Add(new float[] { K.homeX - 20 * u, K.homeX + 20 * u });
      foreach (Buddy b in X.Two) {
        if (!b.Out) continue;
        Seat q = K.SeatFor(b);
        if (q != null && q.mon == m && q.win == IntPtr.Zero) l.Add(new float[] { q.x - 7 * u, q.x + 7 * u });
      }
      return l;
    }
    static float Inside(List<float[]> l, float a, float b) {
      float s = 0;
      foreach (float[] z in l) s += Math.Max(0, Math.Min(b, z[1]) - Math.Max(a, z[0]));
      return s;
    }
    public bool InTheWay(Work w) { return Inside(Closed(w.mon, false), w.b.Lft, w.b.Rgt) > 2; }
    // pictures lean one in front of the other, the solid ones stand singly. far: how far he would carry it at most (0 = any way). NaN: no place at all
    public float Place(Buddy b, Work w, float far) {
      Mon m = b.mon.All;
      float u = m.u, h = w.b.d.w * w.cell, best = float.NaN, low = 1e9f;
      Seat q = K.SeatFor(b);
      float x0 = q != null && q.mon == m ? q.x : b.X;
      int side = x0 > (m.work.Left + m.work.Right) / 2f ? 1 : -1;
      List<float[]> no = Closed(m, true);
      float step = 5 * w.cell;
      for (float x = m.work.Left + h + u; x <= m.work.Right - h - u; x += 2 * w.cell) {
        if (far > 0 && Math.Abs(x - w.b.x) > far) continue;
        float c = 0.12f * Math.Abs(x - x0) / u + ((x - x0) * side < 0 ? 4 : 0), bad = Inside(no, x - h, x + h);
        if (bad > 0) c += 3000 + bad / u * 20;
        float near = 1e9f;
        int stack = 0;
        foreach (Work o in all) {
          if (o == w || !o.still || o.mon != m) continue;
          float d = Math.Abs(x - o.b.x), ho = o.Half;
          near = Math.Min(near, d);
          if (d >= h + ho + (w.Flat && o.Flat ? 0 : 2 * u)) continue;
          if (w.Flat && o.Flat) {
            stack++;
            if (Math.Abs(h - ho) > 3 * w.cell && d < Math.Abs(h - ho) + 3 * w.cell) c += 14;
            if (d < step - 0.5f) c += 60 * (1 - d / step) + 4;
          } else c += 60 + (h + ho - d) / u * 5;
        }
        if (stack > 5) c += (stack - 5) * 9;
        if (stack > 0 && stack < 6) c -= 5;
        if (near < 1e8f) c += 0.10f * Math.Min(120, near / u);
        if (c < low) {
          low = c;
          best = x;
        }
      }
      return best;
    }
    // solid ones on the floor: something big is not played in front of them
    public void OnFloor(Mon m, List<float[]> l) {
      foreach (Work w in all)
        if (w.still && !w.Flat && w.kind != "plane" && w.mon == m)
          l.Add(new float[] { w.b.Lft - 8 * m.u, w.b.Rgt + 8 * m.u });
    }
    // the more there is, the longer it takes until something new is made: 1 at first, 0.5 with twelve pieces, 0.17
    // with sixty, and hardly anything for some time after the last one
    public double Rarely(string act) {
      switch (act) {
        case "snowman":
        case "plane":
        case "photo":
        case "letter":
        case "paint":
          break;
        case "x.punch":
        case "x.cards":
          return 0.5 + 0.5 * Rarely("paint");
        default:
          return 1;
      }
      double last = -1e18;
      foreach (Work w in all) last = Math.Max(last, w.madeAt);
      int n = all.Count;
      double f = 1 / (1 + n / 12.0);
      if (K.tNow - last < Math.Min(86400, n * n * 40.0)) f *= 0.15;
      return f;
    }

    // ---------- what is seen ----------
    // what leans behind others stands a little higher
    public int Rank(Work w) {
      if (!w.Flat || !w.still || !w.Upright) return 0;
      int i = all.IndexOf(w), n = 0;
      float h = w.Half * 1.5f;
      for (i++; i < all.Count && n < 4; i++) {
        Work o = all[i];
        if (o.still && o.Flat && o.mon == w.mon && o.Upright && Math.Abs(o.b.x - w.b.x) < h) n++;
      }
      return n;
    }
    class Heap {
      public Mon m;
      public int at;
      public List<Work> l = new List<Work>();
      public List<Rectangle> r = new List<Rectangle>();
      public Layer y;
      public float see;
    }
    readonly List<Heap> heaps = new List<Heap>();
    public int painted;
    void Heaps() {
      stale = false;
      heaps.Clear();
      int n = 0;
      foreach (Work w in all) {
        if (!w.still || w.mon == null || w.see <= 0) continue;
        Heap h = null;
        int at = (int)((w.b.x - w.mon.scr.Left) / 700);
        foreach (Heap q in heaps) if (q.m == w.mon && q.at == at && q.see == w.see) h = q;
        if (h == null) {
          h = new Heap();
          h.m = w.mon;
          h.at = at;
          h.see = w.see;
          heaps.Add(h);
        }
        h.l.Add(w);
        h.r.Add(Area(w, Rank(w)));
      }
      foreach (Heap h in heaps) {
        Rectangle r = h.r[0];
        System.Text.StringBuilder k = new System.Text.StringBuilder("made");
        for (int i = 0; i < h.l.Count; i++) {
          r = Rectangle.Union(r, h.r[i]);
          k.Append('|').Append(h.l[i].id).Append(h.l[i].key).Append(h.r[i].X).Append(',').Append(h.r[i].Y);
        }
        r = Rectangle.Intersect(r, ToyBox.Rect(K.RoomFor(h.m)));
        if (r.Width < 1 || r.Height < 1) continue;
        Layer y = new Layer();
        y.id = "made" + n++;
        y.r = r;
        y.key = k.ToString();
        y.alpha = (int)(255 * h.see);
        Heap z = h;
        y.draw = delegate(Graphics g) {
          painted++;
          for (int i = 0; i < z.l.Count; i++) if (z.l[i].pic != null) Draw(g, z.l[i], z.r[i]);
        };
        h.y = y;
      }
    }
    Work hot;
    Layer One(Work w, string id) {
      Rectangle a = Area(w, 0), r = Rectangle.Intersect(a, ToyBox.Rect(w == drag ? K.Desk : K.RoomFor(w.mon)));
      if (r.Width < 1 || r.Height < 1) return null;
      Layer y = new Layer();
      y.id = id;
      y.r = r;
      y.hit = w == hot;
      y.key = id + w.id + w.key + a.X + "," + a.Y;
      y.alpha = (int)(255 * w.see);
      y.draw = delegate(Graphics g) { if (w.pic != null) Draw(g, w, a); };
      return y;
    }
    // behind the two of them, and behind everything else
    public void Under() {
      hot = null;
      if (all.Count == 0) return;
      if (stale) Heaps();
      if (drag == null && X.drag == null && !K.Leaving && !K.holdingCursor && !K.PanelUp && !K.InBar(K.cur))
        hot = At(K.cur);
      List<Layer> l = new List<Layer>();
      foreach (Heap h in heaps)
        if (h.y != null) {
          h.y.hit = hot != null && h.l.Contains(hot);
          l.Add(h.y);
        }
      int n = 0;
      foreach (Work w in all)
        if (!w.still && w != drag && w.mon != null && w.fallAt < 0 && (w.by == null || w.how == "push")) {
          Layer y = One(w, "madef" + n++);
          if (y != null) l.Add(y);
        }
      K.Layers.InsertRange(0, l);
    }
    bool Up(Work w) { return w.by != null && !w.Proxy && w.how != "push" && w.fallAt < 0 && w.mon != null; }
    // what he holds up would hide these words: they are drawn in front of it
    public bool Covers(RectangleF r) {
      foreach (Work w in all) if (Up(w) && r.IntersectsWith(Area(w, 0))) return true;
      return false;
    }
    public void Over() {
      int at = K.Layers.FindIndex(delegate(Layer l) { return l.id.StartsWith("words"); });
      foreach (Work w in all)
        if (Up(w)) {
          Layer y = One(w, "madeh" + w.by.who);
          if (y == null) continue;
          if (at < 0) K.Layers.Add(y);
          else K.Layers.Insert(at++, y);
        }
      if (drag != null) {
        Layer y = One(drag, "madedrag");
        if (y != null) K.Layers.Add(y);
      }
    }
  }
}
