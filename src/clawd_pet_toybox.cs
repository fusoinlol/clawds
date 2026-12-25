// Clawd the desktop pet, the toy box: which things are out, where they lie, who has them, and what the mouse does with them.
//   ToyItem   one thing that is out: its weight (TBody), its look (ToyLook), who holds it, what they call it
//   ToyBox    opens and closes the bar, takes things out of it, drags, throws, hands over, puts back, throws away, saves
//   BoxWorld  the desktop as the brain sees it, with the bar as one more window top: they can stand on it and are lifted by it
// What they do with the things is in clawd_pet_toyplay.cs and clawd_pet_toyacts.cs, the nuke in clawd_pet_nuke.cs.
// Rules: a thing lies in the room of ONE screen, only the mouse carries it into the next one. It changes its speed only by its
// own weight, the floor, the walls, or because somebody touches it (Push), and it never goes through a Clawd: he is solid for
// everything that flies or rolls at him. A thing he holds is not in the world of weight; the moment his act ends, however it
// ends, it falls out of his paws.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;

class ToyItem {
  public readonly int slot;
  public readonly ToyDef d;
  public readonly ToyLook q = new ToyLook();
  public readonly TBody b;
  public Mon mon;
  public readonly Sheet pic = new Sheet(), pic2 = new Sheet();
  public string key = "";
  // by = who has it, in which act, and where on him: paw arms belly back head | scene (a script moves it) | can. rider = who is on top of it or in it
  public Buddy by, rider;
  public object hold;
  public string spot;
  // moved and turned away from the usual place on him (units, degrees); rx = where on it the rider is (units from its middle)
  public float ox, oy, oz, turn, tip, rx;
  // it flies from here into his paws
  public double takeT = -9, pushAt = -99;
  public float fx, fy, fa, fyaw;
  // name: what they call it
  public int handTo;
  public bool carry;
  public double asked, meant, outSince, handed = -9999, thrown = -9999, lastPlay = -9999, hitAt = -99;
  public int plays, more, lastBy;
  public double moreAt;
  public string name;
  // face -1: it looks to the left. front: drawn in front of them, split: somebody sits in it
  public float yaw, pitch, yawTo, pitchTo;
  int face0 = 1;
  public int face {
    get { return face0; }
    set {
      face0 = value < 0 ? -1 : 1;
      b.Face(face0);
    }
  }
  public bool front, split, high, fresh = true;
  public float vx0, vy0;
  public bool touched;
  // it comes at him: what he is going to do about it. game: he plays with it, so it does not surprise him
  public string plan;
  public Buddy planBy, game;
  public double planAt = -9;
  // only the nuke
  public double fuse = -1, lived;
  public bool forced;
  public int close, art;
  // over his shoulder, because he needs both paws (he holds on to a window)
  public bool slung;
  // worn: the blanket as a cape, tucked in, as a ghost (clawd_pet_toyworn.cs); grow: what the plant is still going to
  // grow. see: how much of it is there to see (Veil)
  public bool own;
  public string worn;
  public float see = 1, grow;
  // only the nuke: its propeller (degrees a second), how long the button stays down, it hums, it has a scarf
  public float prop, down;
  public bool armed, knit;
  // goes: who passes it by without a bump, and until when; gas: how fast the car drives (1 = by itself)
  public bool thud;
  public Buddy goes;
  public double goesTill = -9;
  public float gas = 1;
  public bool thru;
  // only the nuke: for how long the owner has been at the computer since its time came (clawd_pet_ripe.cs)
  public double here;
  // calm: how long an empty plate has been left alone; wound: seconds left in the spring of the car; shy: how long it
  // lies there before somebody goes and looks; lonely: for how long nobody has been on its screen; stood: how long it
  // has stood on top of something else; went: how often somebody has come over from the other screen for it
  public float calm, wound, shy = 3, shove, lonely, stood;
  public int went;
  // only the plant: its stem swings (-1..1), and for so long somebody makes it lean to there
  public readonly Spring bend = new Spring(0);
  public float lean;
  public double leanTill = -9;
  public string Key { get { return key; } }
  public ToyItem(ToyDef d, int slot, float k) {
    this.d = d;
    this.slot = slot;
    b = new TBody(d, k);
    b.id = slot + 1;
    yaw = yawTo = d.view;
    pitch = pitchTo = d.pitch;
    q.Copy(ToyBar.Fresh(d.n));
    if (d.n == "box") q.a = 0.75f;
    if (d.n == "plant") q.a = 1;
    q.seed = slot;
    if (d.n == "kite") tail = new KiteTail();
  }
  public string n { get { return d.n; } }
  public float X { get { return b.x; } }
  public float K { get { return b.k; } }
  public bool Free { get { return by == null && rider == null && !b.held && !b.off; } }
  public bool Lying { get { return Free && !b.awake; } }
  public bool OnHim { get { return by != null && spot != "scene" && spot != "can"; } }
  public float winX, winW = -1, glueX;
  public float Half { get { return b.r > 0 ? b.r : (b.Rgt - b.Lft) / 2; } }
  // the picture, made again only when something about it has changed. Twelve looks a second are enough for flames and lamps
  public void Render(int e) {
    ToyArt.Within(d.n, q);
    float k = b.k / e, tilt = (float)Math.Round(b.Tilt / 1.5f) * 1.5f, y = (float)Math.Round(yaw / 1.5f) * 1.5f, p =
        (float)Math.Round(pitch);
    string kk = k.ToString("0.000") + "|" + tilt + "|" + y + "|" + p + "|" + (Lives ? (int)(q.t * 12) % 100000 : 0) +
        "|" + (int)(q.a * 20) + "|" + (int)(q.b * 20) + "|" + (int)(q.c * 20) + "|" + (int)(q.d * 20) + "|" +
        (int)q.roll + "|" + q.n + (q.on ? "+" : "-") + (split ? "s" : "") +
        (q.rope != null ? "r" + tail.Mark(q.rope) : "");
    if (kk == key) return;
    key = kk;
    Kit.Begin(k, y, p, tilt, 0, -d.cy, 1e9f);
    ToyArt.half = split ? 1 : 0;
    d.m(q);
    Kit.Out(pic, null);
    if (split) {
      Kit.Begin(k, y, p, tilt, 0, -d.cy, 1e9f);
      ToyArt.half = 2;
      d.m(q);
      Kit.Out(pic2, null);
    }
    ToyArt.half = 0;
  }
  // seen a little from above, the front edge of a cake or a box is lower than its foot. The floor is the end of the
  // screen: there it is drawn so that all of it is seen
  public readonly KiteTail tail;
  public float rollV;
  public float upX, upY, sits;
  public void Fit(int e) {
    upX = upY = 0;
    if (mon == null || b.held || by != null && spot != "scene") return;
    float X = (float)Math.Round(b.x), Y = (float)Math.Round(b.Foot), low = Y + pic.Box.Bottom * e - mon.ground, l =
        mon.work.Left - (X + pic.Box.Left * e), r = X + pic.Box.Right * e - mon.work.Right;
    if (low > 0) upY = -Math.Min(low, 9 * e);
    if (l > 0) upX = Math.Min(l, 9 * e);
    else if (r > 0) upX = -Math.Min(r, 9 * e);
  }
  bool Lives {
    get {
      return d.n == "nuke" || d.n == "cake" && q.on || d.n == "plant" || d.n == "kite" && b.on == 0 || d.n == "jet"
          && q.a > 0 || d.n == "guitar" && q.a > 0 || d.n == "magnet" && q.a > 0;
    }
  }
  public RectangleF Area(int e, int part) {
    RectangleF r = part == 2 ? pic2.Box : pic.Box;
    int X = (int)Math.Round(b.x + upX), Y = (int)Math.Round(b.Foot + upY);
    return new RectangleF(X + r.X * e - 1, Y + r.Y * e - 1, r.Width * e + e + 2, r.Height * e + e + 2);
  }
  public void Draw(Graphics g, int e, int part) {
    float X = b.x + upX, Y = b.Foot + upY;
    if (part != 2) {
      pic.Shade(g, X, Y, e);
      pic.Show(g, X, Y, e);
    } else pic2.Show(g, X, Y, e);
  }
}

// the tail of the kite: eight points on a string. It hangs, it trails behind, it lies down on the floor
class KiteTail {
  public const int N = 8;
  public readonly float[] x = new float[N], y = new float[N], ox = new float[N], oy = new float[N], to =
      new float[2 * N];
  public bool on, moves;
  public void Step(float ax, float ay, float seg, float dt, float grav, float wind, Func<float, float> floor) {
    if (!on || Math.Abs(x[0] - ax) + Math.Abs(y[0] - ay) > seg * 60) {
      on = true;
      for (int i = 0; i < N; i++) {
        x[i] = ox[i] = ax + i * seg * 0.7f;
        y[i] = oy[i] = ay + i * seg * 0.6f;
      }
    }
    float sx = x[0], sy = y[0], far = 0;
    const int S = 5;
    float h = dt / S;
    for (int s = 1; s <= S; s++) {
      for (int i = 1; i < N; i++) {
        float vx = (x[i] - ox[i]) * 0.985f, vy = (y[i] - oy[i]) * 0.985f;
        ox[i] = x[i];
        oy[i] = y[i];
        x[i] += vx + wind * h * h;
        y[i] += vy + grav * h * h;
      }
      x[0] = sx + (ax - sx) * s / S;
      y[0] = sy + (ay - sy) * s / S;
      for (int n = 0; n < 6; n++) {
        for (int i = 1; i < N; i++) {
          float dx = x[i] - x[i - 1], dy = y[i] - y[i - 1], l = (float)Math.Sqrt(dx * dx + dy * dy) + 1e-4f, c =
              (l - seg) / l;
          if (i == 1) {
            x[1] -= dx * c;
            y[1] -= dy * c;
          } else {
            x[i - 1] += dx * c / 2;
            y[i - 1] += dy * c / 2;
            x[i] -= dx * c / 2;
            y[i] -= dy * c / 2;
          }
        }
        for (int i = 1; i < N; i++) {
          float f = floor(x[i]);
          if (y[i] > f) {
            y[i] = f;
            ox[i] += (x[i] - ox[i]) * 0.3f;
          }
        }
      }
      // a string has ONE length, however hard the kite is thrown
      for (int i = 1; i < N; i++) {
        float dx = x[i] - x[i - 1], dy = y[i] - y[i - 1], l = (float)Math.Sqrt(dx * dx + dy * dy);
        if (l > seg) {
          x[i] = x[i - 1] + dx * seg / l;
          y[i] = y[i - 1] + dy * seg / l;
        }
      }
    }
    for (int i = 1; i < N; i++) far = Math.Max(far, Math.Abs(x[i] - ox[i]) + Math.Abs(y[i] - oy[i]));
    moves = far > 0.05f;
  }
  public int Mark(float[] r) {
    int h = 17;
    unchecked { foreach (float v in r) h = h * 31 + (int)Math.Round(v * 1.5f); }
    return h;
  }
}

class BoxWorld : IWorld {
  public readonly IWorld w;
  readonly ToyBox x;
  public static readonly IntPtr BAR = new IntPtr(-7707);
  public BoxWorld(IWorld w, ToyBox x) {
    this.w = w;
    this.x = x;
  }
  // the game has hidden the pointer: there is no mouse
  public double Now { get { return w.Now - x.K.lag; } }
  public DateTime Local { get { return w.Local; } }
  public List<MonInfo> Monitors() { return w.Monitors(); }
  PointF last;
  public PointF Cursor() { return x.K.Blind ? last : last = w.Cursor(); }
  public bool Buttons() { return w.Buttons() && !x.K.Blind; }
  public bool LeftClicked() { return w.LeftClicked() && !x.K.Blind; }
  public bool LeftDown() { return w.LeftDown() && !x.K.Blind; }
  public bool Pointer() { return w.Pointer(); }
  // he drives with a wheel, or watches: he is there
  public double IdleSec() {
    double i = w.IdleSec();
    return x.K.FullFront ? Math.Min(i, 30) : i;
  }
  public bool Sounding() { return w.Sounding(); }
  public bool Listen(bool on) { return w.Listen(on); }
  public int Keys() { return w.Keys(); }
  public bool KeyHeld() { return w.KeyHeld(); }
  public string Program(IntPtr h) { return h == BAR ? "toybar" : h == Movie.LEDGE ? "film" : w.Program(h); }
  public int Front(Rectangle s) { return w.Front(s); }
  public bool Caret(out RectangleF r) { return w.Caret(out r); }
  public bool Foreground(out IntPtr h, out RectangleF r) { return w.Foreground(out h, out r); }
  // right in front of its own browser window, or that would hide it
  public List<PetWin> Windows() {
    List<PetWin> l = w.Windows();
    if (x.Solid) {
      PetWin p = new PetWin();
      p.h = BAR;
      p.r = x.bar.Panel;
      p.perchable = true;
      l.Insert(0, p);
    }
    if (x.K.Film.Solid) {
      PetWin p = new PetWin();
      p.h = Movie.LEDGE;
      p.r = x.K.Film.Rect;
      p.perchable = p.soft = true;
      int at = l.FindIndex(delegate(PetWin q) { return q.h == x.K.Film.Own; });
      l.Insert(at < 0 ? l.Count : at, p);
    }
    return l;
  }
  public bool WinRect(IntPtr h, out RectangleF r, out bool gone) {
    if (h == Movie.LEDGE) {
      r = x.K.Film.Rect;
      gone = !x.K.Film.Solid;
      return !gone;
    }
    if (h != BAR) return w.WinRect(h, out r, out gone);
    r = x.bar.Panel;
    gone = x.bar.rise.x < 0.012f;
    return true;
  }
  public void Eye(int ms, List<Rectangle> own, int body, int wide) { w.Eye(ms, own, body, wide); }
  public void SetCursor(float a, float b) { w.SetCursor(a, b); }
}

partial class ToyBox {
  public readonly PetBrain K;
  public readonly ToyBar bar = new ToyBar();
  public readonly TWorld world = new TWorld();
  public readonly List<ToyItem> items = new List<ToyItem>();
  public Mon mon;
  public const int MAX = 8;
  // auto: nobody tells it about presses (films and tests), it looks for itself
  public ToyItem drag;
  public volatile bool dirty;
  public bool auto = true, NoDisk = true, unseen;
  bool canPress;
  double usedAt, saveAt, now;
  float dt;
  int barTick;
  string barKey = "";
  readonly List<Falling> falls = new List<Falling>();
  // on its way into the can
  class Falling {
    public ToyItem it;
    public float x0, y0, a0;
    public double t0;
  }
  // where the hand was
  const int HN = 24;
  readonly float[] hx = new float[HN], hy = new float[HN];
  readonly double[] ht = new double[HN];
  int hn;
  Random R { get { return K.rnd; } }
  // the real program: windows tell it about presses, and it remembers what is out
  public void Real(bool dry) {
    auto = false;
    unseen = dry;
    NoDisk = dry && !Files.Trial;
    Load();
    gal.Load();
  }
  // for the lines: out=cake
  public bool IsOut(Buddy b, string n) {
    ToyItem i = Find(n);
    return i != null && i.mon == b.mon;
  }
  public ToyBox(PetBrain k) {
    K = k;
    world.Bump = Bumped;
    for (int i = 0; i < 2; i++) {
      posts[i] = new TBody(FLESH, 1);
      posts[i].id = -1 - i;
      posts[i].post = true;
      posts[i].awake = false;
    }
    gal = new Gallery(this);
    PlayInit();
  }
  public IWorld Wrap(IWorld w) { return new BoxWorld(w, this); }
  public float Rnd(double a, double b) { return (float)(a + R.NextDouble() * (b - a)); }
  public bool Chance(double p) { return R.NextDouble() < p; }
  static float Cl(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
  readonly float[] inFront = new float[2];
  Buddy[] Two { get { return new Buddy[] { K.A, K.B }; } }

  // ---------- the bar ----------
  public void Command(string[] a) {
    string w = a.Length > 1 ? a[1] : "toggle";
    if (w == "open" || w == "toggle" && !bar.open) Open();
    else if (w == "close" || w == "toggle") Close();
    else if (w == "clear") ClearAll();
  }
  // always on the main screen, the one above the place below the screen, wherever the two of them and the mouse are.
  // Things are carried to the other screen by hand
  public void Open() {
    if (bar.open || K.Hidden || K.Leaving) return;
    mon = K.H;
    Lay();
    bar.open = true;
    usedAt = K.tNow;
    K.Log("toy bar open");
    foreach (BarSlot s in bar.slots) s.gone = Find(s.d.n) != null;
    // the floor comes up under them: it lifts them (clawd_pet_toytop.cs)
    TakeUp();
  }
  public void Close() {
    if (!bar.open) return;
    if (guest != null) {
      closeLater = true;
      return;
    }
    bar.open = false;
    canPress = false;
    bar.hold = 0;
    K.Log("toy bar closed");
  }
  // on the floor beside the open bar: he does not walk in front of it, there he would stand in the way of the mouse.
  // To the other side he goes over it (clawd_pet_toytop.cs)
  public float Beside(Buddy b, int side, float edge) {
    if (!bar.open || b.mon != mon || b.surf != "ground") return edge;
    float l = StandX(b, -1), r = StandX(b, 1);
    if (SideNow(b) == 0) return edge;
    if (b.X < (l + r) / 2) return side > 0 ? Math.Min(edge, l) : edge;
    return side < 0 ? Math.Max(edge, r) : edge;
  }
  void Lay() {
    bar.Lay(mon.scr, mon.ground, mon.work.Left, mon.work.Right, mon.u * Buddy.GU / mon.e, mon.e);
    bar.max = MAX;
  }
  public ToyItem Find(string n) {
    foreach (ToyItem i in items) if (i.d.n == n) return i;
    return null;
  }
  // where something lies on the floor of that screen, from and to, with room for his elbows (the clear stretch for
  // something big: Clear in clawd_pet_bar.cs)
  public List<float[]> OnFloor(Mon m) {
    List<float[]> l = new List<float[]>();
    foreach (ToyItem i in items)
      if (i.mon == m && i.by == null && !i.b.held && !i.b.off && i.b.Low > m.ground - 26 * m.u)
        l.Add(new float[] { i.b.Lft - 12 * m.u, i.b.Rgt + 12 * m.u });
    if (OpenOn(m)) l.Add(new float[] { bar.x - 12 * m.u, bar.x + bar.w + 12 * m.u });
    gal.OnFloor(m, l);
    return l;
  }
  public ToyItem Get(int slot) {
    foreach (ToyItem i in items) if (i.slot == slot) return i;
    return null;
  }
  BarSlot SlotOf(ToyDef d) {
    foreach (BarSlot s in bar.slots) if (s.d == d) return s;
    return null;
  }

  // ---------- the mouse. Press comes from the window he really clicked on, letting go is seen here ----------
  public static bool Mine(string id) { return id == "bar" || id.StartsWith("box") || Gallery.Mine(id); }
  public bool Press(string id, PointF at) {
    if (!Mine(id)) return false;
    usedAt = K.tNow;
    if (Gallery.Mine(id)) {
      gal.Press(at);
      return true;
    }
    if (id == "bar") {
      if (!bar.open) return true;
      if (bar.OverCan(at, 0)) {
        canPress = items.Count > 0;
        if (!canPress) bar.bump.v += 3;
        return true;
      }
      BarSlot s = bar.At(at);
      if (s == null) return true;
      if (s.gone) {
        ToyItem o = Find(s.d.n);
        if (o != null && WantsBack(o)) return true;
        bar.Refuse(s, "it's out there");
        if (o != null && o.Free && o.b.on != 0) {
          o.b.Wake();
          o.b.vy = -260;
          o.touched = true;
        }
        return true;
      }
      if (items.Count >= MAX) {
        bar.Refuse(s, "eight is enough");
        return true;
      }
      Take(s, at);
      return true;
    }
    ToyItem it = Get(int.Parse(id.Substring(3).TrimEnd('f')));
    if (it != null && it.spot != "can") Grab(it, at);
    return true;
  }
  void Take(BarSlot s, PointF at) {
    ToyItem it = Lift1(s);
    Born(it);
    Hold(it, at);
    K.Log("toy out " + it.n);
  }
  // from its place in the bar into the world, exactly where it is seen
  ToyItem Lift1(BarSlot s) {
    float z = bar.e / 2f, k = bar.k * bar.e;
    ToyItem it = new ToyItem(s.d, s.d.idx, k);
    it.mon = mon;
    float up = (float)Math.Round(Math.Max(0, s.hop.x) / bar.e) * bar.e, sy =
        (float)Math.Round(bar.Top + bar.h - (8 * z + 3));
    it.b.x = s.cell.X + s.cell.Width / 2 - s.cx;
    it.b.y = sy - s.foot + bar.e - up - s.d.cy * k;
    it.b.a = s.d.barTilt / 57.29578f;
    it.yaw = s.d.barView;
    it.pitch = s.d.barPitch;
    it.b.Turned();
    Unshelve(it);
    it.outSince = K.tNow;
    items.Add(it);
    world.All.Add(it.b);
    s.gone = true;
    dirty = true;
    return it;
  }
  void Grab(ToyItem it, PointF at) {
    Buddy b = it.by != null ? it.by : it.rider;
    if (b == null)
      foreach (Buddy c in Two) if (c.toyNow == it && (c.Is("toy") || c.Is("given") || c.Is("toyup"))) b = c;
    if (it.by != null) Loose(it, 0, 0);
    if (it.rider != null) Off(it);
    Hold(it, at);
    K.Log("toy up " + it.n);
    if (b != null) Taken(b, it);
  }
  void Hold(ToyItem it, PointF at) {
    drag = it;
    it.game = null;
    hn = 0;
    Room(it);
    world.Grab(it.b, at.X, at.Y, 70);
    it.touched = true;
    it.plan = null;
  }
  // how fast the hand was going when it let go
  PointF Flick() {
    int n = Math.Min(hn, HN);
    if (n < 3) return new PointF(0, 0);
    int e = (hn - 1) % HN;
    for (int k = 1; k < n; k++) {
      int i = (hn - 1 - k) % HN;
      double d = ht[e] - ht[i];
      if (d >= 0.045 || k == n - 1)
        return d < 0.004 || K.tNow - ht[e] > 0.1 ? new PointF(0, 0)
            : new PointF((hx[e] - hx[i]) / (float)d, (hy[e] - hy[i]) / (float)d);
    }
    return new PointF(0, 0);
  }
  void LetGo() {
    ToyItem it = drag;
    drag = null;
    usedAt = K.tNow;
    PointF v = Flick();
    float sp = (float)Math.Sqrt(v.X * v.X + v.Y * v.Y), m = sp > 4200 ? 4200 / sp : 1;
    world.Drop(it.b);
    if (sp > 120) {
      it.b.vx = v.X * m;
      it.b.vy = v.Y * m;
    } else {
      it.b.vx *= 0.3f;
      it.b.vy *= 0.3f;
    }
    it.thrown = K.tNow;
    it.thud = false;
    it.more = it.fresh ? it.n == "nuke" ? 3 : 1 : Math.Max(it.more, 1);
    it.moreAt = K.tNow + (it.fresh ? Rnd(16, 34) : Rnd(70, 150));
    it.touched = true;
    it.plan = null;
    dirty = true;
    if (bar.open && bar.OverCan(K.cur, 8) && sp < 1500) {
      Trash(it, 0);
      return;
    }
    bool on = bar.open && bar.Panel.Contains(K.cur);
    Buddy b = sp < 1300 ? Under(K.cur, on ? 0 : 7 * it.mon.u) : null;
    if (b != null && Give(b, it)) return;
    if (on && sp < 900) {
      Back(it);
      return;
    }
    K.Log("toy down " + it.n + " " + (int)sp);
  }
  // a quick hand is faster than anything out here can fly (5000 pixels a second). On the long way from the bar to the
  // other screen it would hang half a screen behind, and be thrown to the edge when he lets go
  static void Follow(TBody b) {
    PointF g = b.Out(b.gx, b.gy);
    float dx = b.tx - g.X, dy = b.ty - g.Y, d = (float)Math.Sqrt(dx * dx + dy * dy);
    if (d <= 110) return;
    b.x += dx * (d - 110) / d;
    b.y += dy * (d - 110) / d;
    b.Turned();
  }
  // which of them is under the hand
  Buddy Under(PointF p, float pad) {
    Buddy best = null;
    float bd = 1e9f;
    foreach (Buddy b in Two) {
      if (!b.Out || b.away || b.surf == "none" || b.surf == "inside") continue;
      V c = b.Centre;
      float dx = Math.Max(0, Math.Abs(p.X - c.x) - 8 * b.u), dy = Math.Max(0, Math.Abs(p.Y - c.y) - 7 * b.u), q =
          Math.Max(dx, dy);
      if (q <= pad && q < bd) {
        bd = q;
        best = b;
      }
    }
    return best;
  }
  void Remove(ToyItem it) {
    KeepLost(it, "gone");
    items.Remove(it);
    world.All.Remove(it.b);
    if (drag == it) drag = null;
    it.by = it.rider = null;
    BarSlot s = SlotOf(it.d);
    if (s != null) s.gone = false;
    dirty = true;
  }
  void Back(ToyItem it) {
    Shelve(it);
    Remove(it);
    BarSlot s = SlotOf(it.d);
    if (s != null) {
      s.hop.x = 7 * bar.e;
      s.tip.v += 90;
    }
    K.Log("toy back " + it.n);
  }
  // over the edge of the can and in. The lid is up already
  public void Trash(ToyItem it, double wait) {
    KeepLost(it, "gone");
    Buddy b = it.by != null ? it.by : it.rider;
    if (it.by != null) Loose(it, 0, 0);
    if (it.rider != null) Off(it);
    if (b != null) Taken(b, it);
    it.b.off = true;
    it.spot = "can";
    Falling f = new Falling();
    f.it = it;
    f.x0 = it.b.x;
    f.y0 = it.b.y;
    f.a0 = it.b.a;
    f.t0 = K.tNow + wait;
    // it lay on the other screen: it is gone from there with a few sparks, and comes flying from that side
    if (mon != null && it.mon != null && it.mon != mon) {
      K.SparkAt(it.mon, it.b.x, it.b.y, 7);
      f.x0 = bar.CanMouth.X + PetBrain.SideTo(mon, it.mon, bar.CanMouth.X) * 150 * bar.e;
      f.y0 = bar.Top - 60 * bar.e;
    }
    falls.Add(f);
    K.Log("toy trash " + it.n);
  }
  public void ClearAll() {
    K.Log("toys all gone");
    int i = 0;
    foreach (ToyItem it in new List<ToyItem>(items)) if (it.spot != "can") Trash(it, 0.13 * i++);
    if (i > 0) Cleared(i);
  }

  // ---------- on him ----------
  public void InPaw(ToyItem it, Buddy b, string spot) {
    it.by = b;
    it.rider = null;
    it.split = false;
    it.spot = spot;
    it.hold = Doing(b);
    it.ox = it.oy = it.oz = it.turn = it.tip = 0;
    it.fx = it.b.x;
    it.fy = it.b.y;
    it.fa = it.b.a;
    it.fyaw = it.yaw;
    it.takeT = K.tNow;
    it.slung = false;
    it.b.off = true;
    it.b.held = false;
    it.b.vx = it.b.vy = it.b.w = 0;
    it.front = true;
    it.plan = null;
    if (drag == it) drag = null;
    dirty = true;
  }
  // he needs both paws and does something else now, but he does not let go of it: over his shoulder with it. What he wears stays where it is
  public void Sling(Buddy b) {
    foreach (ToyItem it in items)
      if (it.by == b && it.OnHim) {
        it.hold = b.act;
        if (it.spot == "worn") continue;
        Shift(it, "back");
        it.slung = true;
        b.P.prop = "toys";
        K.Log("slings " + it.n + " over his shoulder");
      }
  }
  public ToyItem WornBy(Buddy b) {
    foreach (ToyItem it in items) if (it.by == b && it.spot == "worn") return it;
    return null;
  }
  // on its way from one place on him to the other it goes along with the window
  public void Along(Buddy b, float dx, float dy) {
    foreach (ToyItem it in items)
      if (it.by == b) {
        it.fx += dx;
        it.fy += dy;
      }
  }
  public ToyItem Slung(Buddy b) {
    foreach (ToyItem it in items) if (it.by == b && it.slung) return it;
    return null;
  }
  // the same thing somewhere else on him: it slides over from where it is
  public void Shift(ToyItem it, string spot) {
    if (it.by == null || it.spot == spot) return;
    Buddy b = it.by;
    Place(it, b);
    it.fx = it.b.x;
    it.fy = it.b.y;
    it.fa = it.b.a;
    it.fyaw = it.yaw;
    it.takeT = K.tNow;
    it.spot = spot;
    it.slung = false;
    it.ox = it.oy = it.oz = it.turn = it.tip = 0;
  }
  // out of his paws into the world, from where it is seen now
  public void Loose(ToyItem it, float vx, float vy) {
    Buddy b = it.by;
    if (it.OnHim) Place(it, b);
    it.by = null;
    it.hold = null;
    it.spot = null;
    it.slung = false;
    it.carry = false;
    it.front = false;
    it.takeT = -9;
    it.b.off = false;
    it.b.vx = vx;
    it.b.vy = vy;
    it.b.w = 0;
    it.touched = true;
    it.b.above.Clear();
    it.b.pass.Clear();
    if (b != null) foreach (TBody p in posts) it.b.pass.Add(p);
    it.thrown = K.tNow;
    it.yaw = NearYaw(it.yaw, Look(it));
    Room(it);
    it.b.Turned();
    if (it.b.Low > it.b.floor) {
      it.b.y -= it.b.Low - it.b.floor;
      it.b.Turned();
    }
    it.b.Wake();
    dirty = true;
  }
  // it goes along to the film and is painted there, as part of the seat (clawd_pet_seatplan.cs)
  public void Lend(ToyItem it) {
    it.b.off = true;
    it.spot = "seat";
    it.front = false;
    it.plan = null;
    dirty = true;
  }
  public void LendBack(ToyItem it, Mon m, float x, float foot) {
    if (it.spot != "seat" || !items.Contains(it)) return;
    it.mon = m;
    it.b.x = x;
    it.b.a = 0;
    it.b.y = foot;
    it.b.Turned();
    it.b.y -= it.b.Low - foot + 1;
    it.b.Turned();
    Loose(it, 0, 0);
    it.touched = false;
  }
  static float NearYaw(float y, float to) {
    while (y - to > 180) y -= 360;
    while (y - to < -180) y += 360;
    return y;
  }
  // how it is seen when it lies there: to the left it shows the other side
  static float Look(ToyItem it) {
    if (it.n == "cake") return ToyArt.CakeYaw(it.q.n, it.face > 0);
    if (it.n == "box") return it.rider != null ? 90 : it.face < 0 ? 180 - it.d.view : it.d.view;
    return it.face < 0 ? 180 - it.d.view + 180 : it.d.view;
  }
  // what he is at: his own act, or what the two of them do together
  object Doing(Buddy b) { return K.duo != null && !Far(b) ? (object)K.duo : b.act; }
  bool Same(ToyItem it, Buddy b) {
    if (KeptOn(it, b)) return true;
    return it.hold is string ? K.duo == (string)it.hold : it.hold != null && it.hold == (object)b.act;
  }
  bool StillHeld(ToyItem it) {
    if (it.carry) {
      if (it.by.mon != it.mon) {
        it.mon = it.by.mon;
        Room(it);
      }
      return it.by.Out && Same(it, it.by);
    }
    return it.by.Out && !it.by.away && Same(it, it.by);
  }
  public TBody PostOf(Buddy b) { return posts[b == K.A ? 0 : 1]; }
  void Pass(ToyItem it, Buddy b) { if (!it.b.pass.Contains(PostOf(b))) it.b.pass.Add(PostOf(b)); }
  // how far what he holds up or wears on his head goes above it, in his own pixels: what he says stands above that
  // (HatTop). While he juggles, the way up stays free (Avoid)
  readonly float[] load = new float[2];
  public float TopLoad(Buddy b) { return load[b == K.A ? 0 : 1]; }
  void Loads() {
    for (int i = 0; i < 2; i++) {
      Buddy b = Two[i];
      float w = 0;
      foreach (ToyItem it in items)
        if (it.by == b && (it.spot == "up" || it.spot == "head")) w = Math.Max(w, (b.Head.y - it.b.High) / b.u + 1);
        else if (it.Free && it.b.onBody == posts[i] && it.b.on != 0 && it.b.y < b.Head.y)
          w = Math.Max(w, (b.Head.y - it.b.High) / b.u + 1);
        else if (it.game == b && it.Free && !Plays(b, it)) it.game = null;
      if (b.card >= 0) w = Math.Max(w, 17.4f * Buddy.GU);
      w = Math.Max(w, gal.LoadOn(b));
      if (lidOn && guest == b) w = 4.8f * 2.35f * bar.k * bar.e / b.u;
      w = Math.Max(0, w);
      load[i] += Cl(w - load[i], (K.tNow - Shifted(b) < 0.25 ? 0 : -60) * dt, 130 * dt);
    }
  }
  // when he last took one or moved it: the bubble comes down after it, not before
  double Shifted(Buddy b) {
    double t = -9;
    foreach (ToyItem it in items) if (it.by == b) t = Math.Max(t, it.takeT);
    return t;
  }
  public bool Plays(Buddy b, ToyItem it) {
    return it.game != null && (K.duo != null || it.game == b && (b.Is("given") || b.Is("toy")));
  }
  // and what lies next to him: he points at the duck, so we want to see the duck
  public void KeepFree(Buddy b, List<RectangleF> l) {
    foreach (ToyItem it in items)
      if (it.by == b && it.spot == "paw" && it.n == "rod") {
        V h = PointOf(it, 0, -6), p = RodTip(it);
        l.Add(RectangleF.FromLTRB(Math.Min(h.x, p.x) - 4 * b.u, Math.Min(h.y, p.y) - 3 * b.u, Math.Max(h.x, p.x) +
            4 * b.u, Math.Max(h.y, p.y)));
      } else if (it.by == b && it.spot == "scene" && it.n == "kite") {
        V h = b.Hand(1);
        l.Add(new RectangleF(it.b.x - 9 * b.u, it.b.y - 11 * b.u, 18 * b.u, 26 * b.u));
        l.Add(new RectangleF((h.x + it.b.x) / 2 - 7 * b.u, (h.y + it.b.y) / 2 - 7 * b.u, 14 * b.u, 14 * b.u));
      } else if (it.game != null && it.mon == b.mon && it.Free && it.b.on == 0 && Math.Abs(it.b.x - b.X) < 26 * b.u)
        l.Add(RectangleF.FromLTRB(Math.Min(it.b.x, b.X) - 8 * b.u, Math.Min(it.b.High, b.Head.y - 52 * b.u),
            Math.Max(it.b.x, b.X) + 8 * b.u, b.Head.y + 2 * b.u));
      else if (it.Free && it.rider == null && it.mon == b.mon && it.b.on != 0 && Math.Abs(it.b.vx) < 120 * b.s
          && Math.Abs(it.b.x - b.X) < 90 * b.u)
        l.Add(RectangleF.FromLTRB(it.b.Lft - 2 * b.u, it.b.High - 2 * b.u, it.b.Rgt + 2 * b.u, it.b.Low));
  }
  // from his paws into the hands of the script: it stays where it is seen now and only moves when he moves it
  public void ToScene(ToyItem it) {
    if (it.spot == "scene" || it.by == null) return;
    if (it.OnHim) Place(it, it.by);
    it.spot = "scene";
    it.front = true;
    it.takeT = -9;
    it.ox = it.oy = it.oz = it.turn = it.tip = 0;
  }
  // where a thing sits on him, measured from his hips in units: X forward, Y down (the foot of the thing), Z across;
  // T = how it is turned against him, tip = clockwise as we see it
  void Spot(ToyItem it, Buddy b, float sX, float sY, out V3 at, out float T, out float ox, out float oy,
      out float tip) {
    float D = 5.22f * sX, deep = Deep(it.n), h = it.d.h;
    T = 90;
    ox = it.ox;
    oy = it.oy;
    tip = it.tip;
    switch (it.spot) {
      case "arms":
        at = new V3(D + deep + 0.2f, Math.Min(3.2f, h - 5.0f), 0);
        break;
      // the guitar: flat and low, so that he looks over it. (Sitting there is no room for it below his eyes, so he always stands when he plays)
      case "belly":
        at = new V3(D + 1.5f, Math.Min(1.55f, b.FeetUnits - 3.65f), 0);
        tip += 75;
        ox -= 7.4f;
        break;
      // slung: he needs both paws just now (Buddy.StartHold)
      case "back":
        at = new V3(-D - (it.slung ? deep + 0.4f : 3.0f), it.slung ? Math.Min(2.6f, h - 9.5f) : 2.6f, 0);
        T = -90;
        break;
      case "head":
        at = new V3(0, -11.75f * sY - b.HatUnits, 0);
        break;
      case "worn":
        at = new V3(0, 0, 0);
        break;
      // held up high with both arms, above what he wears
      case "up":
        {
          V3 p = b.PawAt(1);
          at = new V3(0, Math.Min(-11.75f * sY - 0.6f - b.HatTall / Buddy.GU, p.y - 0.6f), 0);
          break;
        }
      // paw: it looks where he looks
      default:
        {
          V3 p = b.PawAt(1);
          at = new V3(p.x, p.y, p.z);
          T = 0;
          ox -= it.d.gx;
          oy -= it.d.gy;
          break;
        }
    }
    T += it.turn;
  }
  public static float Deep(string n) {
    switch (n) {
      case "ball":
      case "paint":
        return 5;
      case "cake":
        return 7.2f;
      case "board":
        return 3.4f;
      case "guitar":
        return 1.6f;
      case "rod":
      case "kite":
        return 0.6f;
      case "nuke":
        return 7;
      case "box":
        return 7;
      case "jet":
        return 3;
      case "magnet":
        return 1.6f;
      case "blanket":
        return 5;
      default:
        return 4.2f;
    }
  }
  // the same place on the screen: the middle of its weight and how it is turned
  void Place(ToyItem it, Buddy b) {
    V3 at;
    float T, ox, oy, tip;
    Spot(it, b, b.SX, b.SY, out at, out T, out ox, out oy, out tip);
    float k = b.u * Buddy.GU, y = b.YawW / 57.29578f, Y = y + T / 57.29578f, r = tip / 57.29578f, cy = it.d.cy, px =
        ox + cy * (float)Math.Sin(r), py = oy - cy * (float)Math.Cos(r);
    V c = b.FromHips(k * ((float)Math.Sin(y) * at.x - (float)Math.Cos(y) * at.z +
        (float)Math.Sin(Y) * px - (float)Math.Cos(Y) * it.oz), k * (at.y + py));
    it.b.x = c.x;
    it.b.y = c.y;
    it.b.a = (b.RotDeg + tip * (float)Math.Sin(Y)) / 57.29578f;
    it.yaw = b.YawW + T;
    it.b.Turned();
  }
  // where a point of its model (units, as it is built) is seen on the screen right now, on him or in the world
  public V PointOf(ToyItem it, float px, float py) {
    Buddy b = it.by;
    if (b == null || !it.OnHim) {
      PointF f = it.b.Out((it.b.flip ? -px : px) * it.b.k, (py + it.d.cy) * it.b.k);
      return new V(f.X, f.Y);
    }
    V3 at;
    float T, ox, oy, tip;
    Spot(it, b, b.SX, b.SY, out at, out T, out ox, out oy, out tip);
    float k = b.u * Buddy.GU, y = b.YawW / 57.29578f, Y = y + T / 57.29578f, r = tip / 57.29578f, n =
        Nods(it) / 57.29578f, c = (float)Math.Cos(r), s = (float)Math.Sin(r), x1 = px * c - py * s + ox, y1 =
        px * s + py * c + oy, near = (float)Math.Cos(Y) * x1 + (float)Math.Sin(Y) * it.oz;
    return b.FromHips(k * ((float)Math.Sin(y) * at.x - (float)Math.Cos(y) * at.z +
        (float)Math.Sin(Y) * x1 - (float)Math.Cos(Y) * it.oz),
        k * (at.y + y1 * (float)Math.Cos(n) + near * (float)Math.Sin(n)));
  }
  // how far its top leans towards us
  static float Nods(ToyItem it) { return it.spot == "belly" ? 0 : Math.Min(14, it.d.pitch); }
  public V RodTip(ToyItem it) {
    float bend = 3.2f + it.q.a * 5;
    return PointOf(it, bend, -27.8f + Math.Abs(bend) * 0.25f);
  }
  // drawn together with him, so that his arms and his body are in front of it or behind it as they really are (from Things.Prop)
  public void OnHim(Buddy b, float sX, float sY) {
    if (b.knit > 0) Things.Knitting(b.knit, sX, b.FeetUnits);
    if (b.card >= 0) Things.Picture(b.card, -11.75f * sY - b.HatUnits);
    if (b.cream > 0.02f) Things.Cream(b.cream, sX, sY);
    if (b.dabs > 0.02f) Things.Dabs(b.dabs, sX, sY);
    foreach (ToyItem it in items)
      if (it.by == b && it.OnHim && K.tNow - it.takeT >= FLY) {
        if (it.spot == "worn") {
          Kit.Push();
          Things.Worn(it.worn, sX, sY, b.FeetUnits);
          Kit.Pop();
          continue;
        }
        V3 at;
        float T, ox, oy, tip;
        Spot(it, b, sX, sY, out at, out T, out ox, out oy, out tip);
        it.q.t = (float)(K.tNow % 1000);
        Kit.Push();
        Kit.Move(at.x, at.y, at.z);
        Kit.Nod(Nods(it));
        Kit.TurnY(-T);
        Kit.Move(ox, oy, it.oz);
        Kit.TurnZ(tip);
        ToyArt.half = 0;
        ToyArt.Within(it.n, it.q);
        it.d.m(it.q);
        Kit.Pop();
      }
  }
  const double FLY = 0.15;
  // a string from his paw to the kite, a line from the rod to the hook: drawn on his pixel grid, for this one frame
  // from the tip of the rod, wherever that is when it is drawn
  class Str {
    public Mon m;
    public float x0, y0, x1, y1, sag;
    public Color c;
    public ToyItem rod;
  }
  readonly List<Str> strs = new List<Str>();
  public void RodLine(ToyItem rod, float x1, float y1, float sag, Color c) {
    Line(rod.mon, 0, 0, x1, y1, sag, c);
    strs[strs.Count - 1].rod = rod;
  }
  public void Line(Mon m, float x0, float y0, float x1, float y1, float sag, Color c) {
    Str q = new Str();
    q.m = m;
    q.x0 = x0;
    q.y0 = y0;
    q.x1 = x1;
    q.y1 = y1;
    q.sag = sag;
    q.c = c;
    strs.Add(q);
  }
  void Strings() {
    int n = 0;
    foreach (Str q0 in strs) {
      Str q = q0;
      if (q.rod != null) {
        V p = RodTip(q.rod);
        q.x0 = p.x;
        q.y0 = p.y;
      }
      float hang = Math.Max(0, q.sag);
      RectangleF r = RectangleF.FromLTRB(Math.Min(q.x0, q.x1) - 6, Math.Min(q.y0, q.y1) - 6, Math.Max(q.x0, q.x1) +
          6, Math.Max(q.y0, q.y1) + hang + 6);
      r = RectangleF.Intersect(r, K.RoomFor(q.m));
      if (r.Width < 1 || r.Height < 1) continue;
      Layer l = new Layer();
      l.id = "string" + n++;
      l.r = Rect(r);
      l.draw = delegate(Graphics g) {
        int e = q.m.e, last = int.MinValue, lasty = 0;
        g.SmoothingMode = SmoothingMode.None;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        int N = (int)(Math.Max(Math.Abs(q.x1 - q.x0), Math.Abs(q.y1 - q.y0) + hang * 2) / e) + 2;
        for (int i = 0; i <= N; i++) {
          float k = i / (float)N;
          int px = (int)Math.Floor((q.x0 + (q.x1 - q.x0) * k) / e), py =
              (int)Math.Floor((q.y0 + (q.y1 - q.y0) * k + hang * 4 * k * (1 - k)) / e);
          if (px == last && py == lasty) continue;
          last = px;
          lasty = py;
          g.FillRectangle(Ink.B(q.c), px * e, py * e, e, e);
        }
      };
      K.Layers.Add(l);
    }
    strs.Clear();
  }

  // ---------- the room it is in ----------
  void Room(ToyItem it) {
    TBody b = it.b;
    bool hand = it == drag;
    if (it.mon == null || hand || !K.mons.Contains(it.mon))
      it.mon = hand ? K.MonAt(K.cur.X, K.cur.Y) : K.MonAt(b.x, b.y);
    Mon m = it.mon;
    float k = m.u * Buddy.GU;
    if (Math.Abs(k - b.k) > 0.01f) {
      float q = k / b.k;
      b.Size(k);
      b.gx *= q;
      b.gy *= q;
      b.Turned();
    }
    b.floor = m.ground;
    b.top = m.scr.Top - 1500;
    b.left = hand ? -1e9f : m.work.Left;
    b.right = hand ? 1e9f : m.work.Right;
    world.grav = 2.5f * K.H.scr.Height;
    if (hand) return;
    float dx = b.x < m.work.Left ? m.work.Left - b.x : b.x > m.work.Right ? m.work.Right - b.x : 0;
    if (dx != 0) {
      b.x += dx;
      b.Turned();
    }
  }

  // ---------- the Clawds as the things meet them ----------
  static readonly ToyDef FLESH = MakeFlesh();
  static ToyDef MakeFlesh() {
    ToyDef d = new ToyDef();
    d.n = "clawd";
    d.mass = 60;
    d.hop = 0.38f;
    d.rub = 0.8f;
    d.hull = new float[] { -7, 0, -7, -12, 7, -12, 7, 0 };
    d.cy = 6;
    return d;
  }
  readonly TBody[] posts = new TBody[2];
  readonly bool[] postOn = new bool[2];
  Buddy OfPost(TBody p) { return p == posts[0] ? K.A : p == posts[1] ? K.B : null; }
  void Posts() {
    world.Posts.Clear();
    for (int i = 0; i < 2; i++) {
      Buddy b = Two[i];
      TBody p = posts[i];
      bool on = b.Out && !b.away && b.surf != "inside" && b.surf != "none"
          && !(b.act != null && b.act.prio >= 3 && b.surf == "wall");
      if (!on) {
        postOn[i] = false;
        continue;
      }
      float x0 = p.x, y0 = p.y;
      b.AsPost(p);
      if (postOn[i] && dt > 0) {
        p.vx = Cl((p.x - x0) / dt, -2600, 2600);
        p.vy = Cl((p.y - y0) / dt, -2600, 2600);
        if (Math.Abs(p.x - x0) > 200 || Math.Abs(p.y - y0) > 200) p.vx = p.vy = 0;
      } else p.vx = p.vy = 0;
      postOn[i] = true;
      world.Posts.Add(p);
      bool fast = b.surf == "air" && Math.Abs(p.vx) + Math.Abs(p.vy) > 260 * b.s;
      foreach (ToyItem it in items) {
        if (it.b.off || it.mon != b.mon) {
          if (!it.b.pass.Contains(p)) it.b.pass.Add(p);
          continue;
        }
        float deep = TWorld.Deep(it.b, p);
        bool pass = it.b.pass.Contains(p);
        if (it.rider == b) {
          if (!pass) it.b.pass.Add(p);
          continue;
        }
        // up on the bar, and on his way over it
        if (GoesBy(b, it)) {
          if (!pass) it.b.pass.Add(p);
          continue;
        }
        if (deep < -1) {
          if (it.shove > 0) it.shove = Math.Max(0, it.shove - 0.1f * dt);
          if (pass) it.b.pass.Remove(p);
          if (fast && deep > -30 && it.n != "nuke") it.b.Wake();
        } else if (!pass && deep > 4 * b.s && (!it.b.awake || K.tNow - it.hitAt > 0.12)) it.b.pass.Add(p);
        // on his way he nudges what lies there once and then steps past it: he does not shove it along in front of him like a snow plough
        // getting ready for something big he goes round what lies there: else he would nudge it right to where he wants to be
        else if (!pass && (b.next != null || K.pairNext != null) && b.OnSurf && !it.b.awake) it.b.pass.Add(p);
        else if (!pass && b.OnSurf && it.b.on != 0 && it.b.on != 2 && Math.Abs(p.vx) > 8 * b.s && it.b.vx * p.vx >= 0
            && Math.Abs(it.b.vx) < Math.Abs(p.vx) * 1.7f + 20 * b.s && (it.b.x - b.X) * p.vx > 0) {
          it.shove += dt;
          if (it.shove > 0.14f) {
            it.shove = 0;
            it.b.pass.Add(p);
          }
        }
      }
    }
  }
  // the only way a Clawd changes the speed of a thing: he has to be at it
  public bool Push(Buddy b, ToyItem it, float vx, float vy, float w) {
    if (it == null || it.by != null || it.b.held || it.b.off) return false;
    int i = b == K.A ? 0 : 1;
    b.AsPost(posts[i]);
    float far = it.rider == b ? 0 : -TWorld.Deep(it.b, posts[i]) / b.u;
    V h = b.Hand(1);
    if (it.b.Has(h.x, h.y, 4 * b.u)) far = 0;
    if (far > 4.5f) {
      K.Log("NOT TOUCHED " + it.n + " " + far.ToString("0.0", Inv));
      return false;
    }
    it.b.vx = vx;
    it.b.vy = vy;
    it.b.w = w;
    it.b.Wake();
    it.touched = true;
    it.pushAt = K.tNow;
    if (!it.b.pass.Contains(posts[i])) it.b.pass.Add(posts[i]);
    it.plan = null;
    return true;
  }
  static CultureInfo Inv { get { return CultureInfo.InvariantCulture; } }
  public int ghosts;

  // where it is on him now, or on its way there
  void OnHimNow(ToyItem it) {
    double t = K.tNow;
    Place(it, it.by);
    float k = Buddy.Ease((float)((t - it.takeT) / FLY));
    if (k < 1) {
      bool drops = it.spot == "arms" && it.plan == "caught";
      it.b.x = it.fx + (it.b.x - it.fx) * (drops ? k * k : k);
      it.b.y = it.fy + (it.b.y - it.fy) * (drops ? Math.Min(1, 2 * k) : k);
      it.b.a = it.fa + (float)Math.IEEERemainder(it.b.a - it.fa, 6.2831853) * k;
      it.yaw = it.fyaw + (NearYaw(it.yaw, it.fyaw) - it.fyaw) * k;
      it.b.Turned();
    }
  }
  // his body has its place for this picture only after Step: what he has on him goes there with it (a quick window
  // goes 60 pixels and more in one picture)
  public void Late() {
    gal.Late();
    if (items.Count > 0)
      Safely(delegate { foreach (ToyItem it in items) if (it.OnHim && it.by.Out) OnHimNow(it); });
  }

  // ---------- one frame ----------
  public void Step(double t, float dt0) {
    Safely(delegate { Step0(t, dt0); });
  }
  // only for the test of the safety net
  public Action Hurt;
  void Step0(double t, float dt0) {
    if (Hurt != null) Hurt();
    now = t;
    dt = dt0;
    if (mon == null) mon = K.H;
    if (bar.slots.Count > 0 && !K.mons.Contains(mon)) {
      mon = K.H;
      Lay();
    }
    if (bar.Up) {
      bar.outCount = items.Count;
      if (bar.open && K.Leaving) Close();
      bar.rider = On(K.A) || On(K.B);
      float was = bar.Top;
      bar.Step(dt, t, K.cur, !K.PanelUp, drag != null ? drag.n : gal.drag != null ? "made" : Carried != null
          ? "clawd" : null);
      Along(was);
      if (bar.open && (bar.Panel.Contains(K.cur) && !K.PanelUp || Hands)) usedAt = t;
      if (bar.open && t - usedAt > (OnBar() ? 9 : 10) && !TakeHolds) Close();
      if (bar.open && bar.rise.v > 0.05f && bar.rise.x < 1.01f) Lift();
    }
    Below();
    MakeWay();
    TakeStep();
    UpThere();
    foreach (Buddy b in Two) b.Underfoot(dt);
    if (canPress) {
      if (!K.W.LeftDown() || !bar.OverCan(K.cur, 6)) {
        canPress = false;
        bar.hold = 0;
        bar.lid.v += 1;
      } else {
        bar.hold += dt / 1.1f;
        if (bar.hold >= 1) {
          bar.hold = 0;
          canPress = false;
          ClearAll();
        }
      }
    }
    if (drag != null) {
      int i = hn % HN;
      hx[i] = K.cur.X;
      hy[i] = K.cur.Y;
      ht[i] = t;
      hn++;
      drag.b.tx = K.cur.X;
      drag.b.ty = K.cur.Y;
      Follow(drag.b);
      drag.touched = true;
      if (!K.W.LeftDown()) LetGo();
    }
    CanStep();
    Together();
    PressStep();
    if (askBy != null) {
      Buddy h = askBy;
      ToyItem i = askFor;
      askBy = null;
      if (K.duo == null && items.Contains(i) && i.Free) K.OffHead(h, i);
    }
    foreach (Buddy b in Two)
      if (!b.Is("toy") && !b.Is("given")) {
        b.card = -1;
        b.cream = b.dabs = 0;
      }
    if (items.Count > 0) {
      foreach (ToyItem it in items) {
        if (it.by != null && it.spot != "can" && !StillHeld(it)) Loose(it, it.by.VX * 0.6f, -90);
        if (it.rider != null && !Riding(it)) Off(it);
        if (!it.b.off) Room(it);
      }
      Glue();
      Tops();
      Posts();
      foreach (ToyItem it in items) {
        TBody b = it.b;
        if (!it.touched && it.Free && (Math.Abs(b.vx - it.vx0) > 2 || Math.Abs(b.vy - it.vy0) > 2)) {
          ghosts++;
          K.Log("GHOST " + it.n);
        }
        it.touched = false;
      }
      world.Step(dt);
      Glued();
      Hits();
      foreach (ToyItem it in items) {
        if (it.n == "plant") Shake(it);
        if (it.n == "blanket" && it.rider == null && it.q.a > 0) it.q.a = Math.Max(0, it.q.a - 0.06f);
        it.vx0 = it.b.vx;
        it.vy0 = it.b.vy;
        it.q.t = (float)(t % 1000);
        if (it.b.wheels) it.q.a = it.b.roll = it.b.roll % 360;
        if (it.OnHim) {
          OnHimNow(it);
          if (it.by.P.prop == null) it.by.P.prop = "toys";
        } else {
          it.yawTo = NearYaw(Look(it), it.yaw);
          it.pitchTo = it.d.pitch;
          float kk = Math.Min(1, dt * 9);
          it.yaw += (it.yawTo - it.yaw) * kk;
          it.pitch += (it.pitchTo - it.pitch) * kk;
          if (Math.Abs(it.yawTo - it.yaw) < 0.4f) it.yaw = it.yawTo;
          if (Math.Abs(it.pitchTo - it.pitch) < 0.4f) it.pitch = it.pitchTo;
        }
        if (it.rider != null) Carry(it);
        if (!K.Gone || it.n != "nuke") it.lived += dt;
        it.lonely = K.A.Out && K.A.mon == it.mon || K.B.Out && K.B.mon == it.mon ? 0 : it.lonely + dt;
        Live(it);
        if (it.b.onBody != null && it.b.onBody.post) it.b.Wake();
      }
      Coming();
    }
    Loads();
    gal.Step(t, dt);
    for (int i = falls.Count - 1; i >= 0; i--) {
      Falling f = falls[i];
      if (t < f.t0) continue;
      float a = (float)(t - f.t0) / 0.36f;
      PointF c = bar.CanMouth;
      if (!bar.Up) {
        falls.RemoveAt(i);
        Remove(f.it);
        continue;
      }
      bar.lid.x = Math.Max(bar.lid.x, 0.9f);
      float k = Math.Min(1, a / 0.7f), y0 = c.Y - 14 * bar.e;
      f.it.b.x = f.x0 + (c.X - f.x0) * k;
      f.it.b.y = a < 0.7f ? f.y0 + (y0 - f.y0) * k - 34 * bar.e * (float)Math.Sin(k * Math.PI) * 0.5f : y0 +
          34 * bar.e * (a - 0.7f) / 0.3f;
      f.it.b.a = f.a0 + 1.6f * a;
      f.it.b.Turned();
      if (a >= 1) {
        falls.RemoveAt(i);
        Remove(f.it);
        bar.bump.v += 9;
        bar.lid.v -= 5;
      }
    }
    Veil();
    NukeStep();
    PlayStep();
    KeepStep();
    HighStep();
    if (dirty && t > saveAt) {
      saveAt = t + 4;
      Save(false);
    }
  }
  // what lies in front of the chat box turns thin as glass while the owner writes in it, and is all there again a few seconds after he has stopped
  public float seeMark = 1;
  bool veil;
  void Veil() {
    RectangleF r = RectangleF.Empty;
    bool on = K.BarTyping && K.BarNow(out r);
    veil = false;
    foreach (ToyItem it in items)
      it.see = Thin(it.see, on && it.Free && it.mon != null
          && InWay(it.mon, r, it.b.x - it.Half, it.b.x + it.Half, it.b.High, it.b.Low));
    Mon m = MarkMon();
    seeMark = m == null ? 1 : Thin(seeMark, on && InWay(m, r, scorchX - 50 * m.e, scorchX + 50 * m.e,
        m.ground - 22 * m.e, m.ground));
  }
  float Thin(float a, bool way) {
    float to = way ? 0.2f : 1;
    if (a == to) return a;
    veil = true;
    return a + Cl(to - a, -4 * dt, 4 * dt);
  }
  static bool InWay(Mon m, RectangleF r, float x0, float x1, float high, float low) {
    return r.IntersectsWith(m.scr) && x1 > r.Left && x0 < r.Right && low > r.Top + 3 && r.Bottom > high - 8 * m.u;
  }
  // somebody is on top of it: he goes where it goes. When it is turned over, taken away or somebody else wants something from him, he falls off
  bool Riding(ToyItem it) {
    Buddy b = it.rider;
    return b.Out && b.Stands && b.mon == it.mon && Same(it, b) && !it.b.held && !it.b.off;
  }
  void Carry(ToyItem it) {
    Buddy b = it.rider;
    float x = it.b.x + it.rx * it.b.k, y = it.split ? it.b.Low : it.b.TopAt(x);
    if (y > 1e8f) y = it.b.Low;
    b.X = x;
    b.P.dy = Math.Max(0, (b.Sole - y) / b.u) + it.oy;
  }
  public void Ride(ToyItem it, Buddy b, float rx) {
    it.rider = b;
    it.rx = rx;
    it.oy = 0;
    it.hold = Doing(b);
    Pass(it, b);
  }
  // window tops, and the bar itself. Those that carry something are followed every frame, the others when the brain looks
  // the bar comes up under what lies there and takes it along, so that nothing is left lying in front of its
  // pictures. What stands on something goes up with it
  void Lift() {
    float top = bar.Top, v = bar.h * bar.rise.v * 0.7f;
    foreach (ToyItem it in items) {
      if (!it.Free || it.rider != null || it.mon != mon || it.b.x < bar.x || it.b.x > bar.x + bar.w || it.b.on == 2)
        continue;
      float up = it.b.Low - top;
      if (up <= 0 || up > bar.h + 4) continue;
      Raise(it, up, v);
      if (!it.b.above.Contains(7)) it.b.above.Add(7);
      for (int k = 0; k < items.Count; k++) {
        ToyItem o = items[k];
        ToyItem under = o;
        for (int n = 0; n < 8 && under != null && under != it; n++)
          under = under.Free && under.b.on == 2 && under.b.onBody != null && !under.b.onBody.post
              ? Of(under.b.onBody) : null;
        if (o != it && under == it) Raise(o, up, v);
      }
    }
  }
  // something new lies up on the bar, where they do not get at it: the bar goes away sooner
  bool OnBar() {
    foreach (ToyItem it in items) if (it.fresh && it.Lying && it.b.on == 7) return true;
    return false;
  }
  void Raise(ToyItem it, float up, float v) {
    it.b.y -= up;
    it.b.Turned();
    if (it.b.vy > -v) it.b.vy = -v;
    it.b.Wake();
    it.touched = true;
  }
  void Tops() {
    world.SetLedges(LedgesNow(delegate(long id) {
      foreach (ToyItem it in items) if (Uses(it.b, id)) return true;
      return false;
    }), dt);
  }
  static bool Uses(TBody b, long id) {
    if (b.on >> 3 == id >> 3) return true;
    foreach (long l in b.above) if (l >> 3 == id >> 3) return true;
    return false;
  }
  // uses: does something lie on this one? Then it is looked at in every frame
  List<TLedge> LedgesNow(Predicate<long> uses) {
    List<TLedge> l = new List<TLedge>();
    Dictionary<IntPtr, RectangleF> at = new Dictionary<IntPtr, RectangleF>();
    foreach (Plat p in K.plats) {
      if (Movie.Ours(p.w.h) || K.GoneUnder(p.w.h, p.mon)) continue;
      int n = 0;
      foreach (float[] a in p.spans) {
        long id = p.w.h.ToInt64() * 64 + p.mon.id * 8 + n++;
        TLedge q = new TLedge();
        q.id = id;
        q.x0 = a[0] - 5.5f * p.mon.u;
        q.x1 = a[1] + 5.5f * p.mon.u;
        q.y = p.w.r.Top;
        if (uses(id)) {
          RectangleF r;
          bool gone;
          if (!at.TryGetValue(p.w.h, out r)) {
            if (!K.W.WinRect(p.w.h, out r, out gone) || gone) r = RectangleF.Empty;
            at[p.w.h] = r;
          }
          if (r.IsEmpty) continue;
          float dl = r.Left - p.w.r.Left, dr = r.Right - p.w.r.Right;
          bool whole = Math.Abs(dl - dr) < 1;
          if (whole || a[0] < p.w.r.Left + 12 * p.mon.u) q.x0 += dl;
          if (whole || a[1] > p.w.r.Right - 12 * p.mon.u) q.x1 += dr;
          q.y = r.Top;
          q.low = r.Bottom;
          q.win = r;
          if (p.w.bar && !at.TryGetValue(p.w.own, out q.win)) {
            if (!K.W.WinRect(p.w.own, out q.win, out gone) || gone) q.win = RectangleF.Empty;
            at[p.w.own] = q.win;
          }
        }
        l.Add(q);
      }
    }
    if (bar.rise.x > 0.01f) {
      TLedge q = new TLedge();
      q.id = 7;
      q.x0 = bar.x;
      q.x1 = bar.x + bar.w;
      q.y = bar.Top;
      l.Add(q);
    }
    return l;
  }
  // is there anything of theirs on that window?
  public bool LiesOn(IntPtr h) {
    long w = h.ToInt64();
    foreach (ToyItem it in items) if (it.Free && it.b.on >> 6 == w) return true;
    return gal.LiesOn(w);
  }
  class Hit {
    public ToyItem a, b;
    public Buddy c;
    public float v, x, y, vx, vy;
  }
  readonly List<Hit> hits = new List<Hit>();
  void Bumped(TBody a, TBody b, float v, float x, float y, float land) {
    ToyItem i = Of(a), j = b == null || b.post ? null : Of(b);
    Buddy c = b != null && b.post ? OfPost(b) : null;
    if (i != null) i.hitAt = K.tNow;
    if (j != null) j.hitAt = K.tNow;
    if (i == null || v < 90 || hits.Count > 24) return;
    Hit h = new Hit();
    h.a = i;
    h.b = j;
    h.c = c;
    h.v = v;
    h.x = x;
    h.y = y;
    h.vx = a.vx;
    h.vy = a.vy;
    hits.Add(h);
  }
  // what lies on it
  public ToyItem Load(ToyItem it) {
    if (it.Free) foreach (ToyItem i in items) if (i != it && i.Free && i.b.on == 2 && i.b.onBody == it.b) return i;
    return null;
  }
  public ToyItem LoadOf(ToyItem it, string n) {
    if (it.Free) foreach (ToyItem i in items) if (i.n == n && i.Free && i.b.on == 2 && i.b.onBody == it.b) return i;
    return null;
  }
  public ToyItem Of(TBody b) {
    foreach (ToyItem i in items) if (i.b == b) return i;
    return null;
  }
  void Hits() {
    if (hits.Count == 0) return;
    List<Hit> l = new List<Hit>(hits);
    hits.Clear();
    foreach (Hit h in l) {
      if (h.v > 240 && h.c == null) K.BoxDust(h.a, h.x, h.y, h.v);
      if (h.c != null) Struck(h.c, h.a, h.v);
      else Knock(h.a, h.b, h.v);
    }
  }
  public bool Busy {
    get {
      if (gal.Busy || drag != null || guest != null || boom != null || veil || cap != null && cap.b.awake
          || falls.Count > 0 || world.Busy || bar.Up && !bar.Still)
        return true;
      foreach (ToyItem it in items)
        if (it.OnHim && K.tNow - it.takeT < 0.3 || it.rider != null || it.tail != null && it.tail.moves && !it.OnHim
            || Math.Abs(it.q.roll) > 0.6f || it.bend.x != 0 || Math.Abs(it.yaw - it.yawTo) > 0.5f && !it.b.off)
          return true;
      return false;
    }
  }

  // ---------- what to show ----------
  // An error in here must never take the two of them away with it. One is only written down. When they do not stop, everything out here is let go of,
  // and when even that does not help the box stays shut until the next start. (Films and tests want to see the error: they get it)
  public bool Shut;
  int broke;
  double broke0 = -99;
  public void Safely(Action a) {
    if (Shut) return;
    if (auto) {
      a();
      return;
    }
    try {
      a();
    } catch (Exception e) {
      Broke(e);
    }
  }
  // What may be of use later goes into the log. Never more than 40 lines, so that one fault does not fill it
  int told;
  void Tell(string m) {
    K.Log(m);
    if (!auto && told++ < 40) K.Out.Enqueue("log " + m.Replace('\r', ' ').Replace('\n', ' '));
  }
  void Broke(Exception e) {
    if (K.tNow - broke0 > 10) {
      broke0 = K.tNow;
      broke = 0;
    }
    if (broke++ == 0) {
      string st = e.StackTrace == null ? "" : e.StackTrace.Split('\n')[0].Trim();
      Tell("toys error " + e.GetType().Name + " " + e.Message.Replace('\n', ' ') + " " + st);
    }
    if (broke < 25) return;
    broke = 0;
    if (items.Count == 0 && !bar.Up && boom == null) {
      Shut = true;
      Tell("toys shut");
      return;
    }
    PutDown();
  }
  public void PutDown() {
    try {
      if (boom != null) EndBoom();
    } catch {
      boom = null;
      BoomGuard.Stop();
    }
    foreach (Buddy b in Two) {
      if (b.Is("toy") || b.Is("given") || b == guest) b.Do("idle", 0, b.Idle(1));
      if (b.P.prop == "toys") b.P.prop = null;
      b.toyNow = null;
    }
    K.BoxStop();
    drag = null;
    pend = null;
    CanOut();
    falls.Clear();
    items.Clear();
    world.All.Clear();
    hits.Clear();
    strs.Clear();
    Close();
    bar.rise.Snap(0);
    dirty = true;
    Tell("toys put away");
  }
  public void Under() { Safely(Under0); }
  public void Over() { Safely(Over0); }
  // behind them: the bar, what lies about, the back of the box somebody sits in
  void Under0() {
    bar.apart = AnyUp;
    Scorch();
    gal.Under();
    if (bar.Up) BarLayer();
    Strings();
    foreach (ToyItem it in items)
      if (it != drag && !it.b.off && !it.front && !(bar.apart && OnEdge(it))) Show(it, it.split ? 1 : 0);
  }
  // in front of them. What lies on the bar too, while somebody is up there: he goes along behind it
  void Over0() {
    if (bar.apart)
      foreach (ToyItem it in items)
        if (it != drag && !it.b.off && !it.front && OnEdge(it)) Show(it, it.split ? 1 : 0);
    foreach (ToyItem it in items) {
      if (it == drag || it.spot == "can" || it.carry && it.by != null && it.by.away) continue;
      if (it.split) Show(it, 2);
      else if (it.front && !it.b.off || it.spot == "scene" || it.spot == "boom") Show(it, 0);
      else if (it.OnHim) {
        if (K.tNow - it.takeT < FLY || it.by.P.prop != "toys") Show(it, 0);
        else Handle(it);
      }
    }
    CanFront();
    gal.Over();
    NameLayer();
    if (drag != null) Show(drag, 0);
  }
  void BarLayer() {
    bool fall = falls.Count > 0 || gal.Falls;
    RectangleF r = bar.Room;
    if (fall)
      r = RectangleF.Union(r, new RectangleF(bar.CanMouth.X - 160 * bar.e, bar.Top - 230 * bar.e, 320 * bar.e,
          230 * bar.e));
    r = RectangleF.Intersect(r, mon.scr);
    if (r.Width < 1 || r.Height < 1) return;
    string k = bar.over + (bar.apart ? "+|" : "|") + (int)bar.Top + "|" + (K.tNow < bar.noteUntil) + "|" +
        items.Count;
    if (k != barKey || !bar.Still || fall || K.tNow - bar.overAt < 0.3) {
      barKey = k;
      barTick++;
    }
    Layer l = new Layer();
    l.id = "bar";
    l.r = Rect(r);
    l.hit = bar.open && bar.Panel.Contains(K.cur) && !Hands && !K.holdingCursor;
    l.key = "bar" + barTick + "|" + (int)(K.tNow * 8);
    l.draw = delegate(Graphics g) {
      bar.inCan = falls.Count > 0 || gal.Falls ? (Action<Graphics>)InCan : null;
      bar.capped = lidOn;
      bar.Draw(g);
    };
    K.Layers.Add(l);
  }
  // 0.01: a sum of floats at the edge of the screen can be a hair too big, and would reach one pixel over it
  static Rectangle Rect(RectangleF r) {
    return Rectangle.FromLTRB((int)Math.Floor(r.Left), (int)Math.Floor(r.Top), (int)Math.Ceiling(r.Right - 0.01f),
        (int)Math.Ceiling(r.Bottom - 0.01f));
  }
  void InCan(Graphics g) {
    foreach (Falling f in falls) {
      f.it.Render(bar.e);
      f.it.upX = f.it.upY = 0;
      f.it.Draw(g, bar.e, 0);
    }
    gal.InCan(g);
  }
  // is the point on it? Of the plant everything counts that is drawn: its leaves and its flower too, where they are just now
  public bool Feels(ToyItem it, PointF p) {
    return it.b.Has(p.X, p.Y, 2.5f) || it.n == "plant" && it.mon != null && !it.OnHim
        && it.pic.Has(p.X, p.Y, it.b.x + it.upX, it.b.Foot + it.upY, it.mon.e, 1);
  }
  // he has something in his hand
  public bool Hands { get { return drag != null || gal.drag != null; } }
  // what he clicks in the chat box goes to the app, also when a thing is in front of it
  bool Hot(ToyItem it) {
    return !Hands && !K.Leaving && !K.holdingCursor && !K.PanelUp && Feels(it, K.cur) && !K.InBar(K.cur);
  }
  void Show(ToyItem it, int part) {
    int e = it.mon == null ? 2 : it.mon.e;
    it.Render(e);
    it.Fit(e);
    RectangleF r = RectangleF.Intersect(it.Area(e, part), it == drag ? K.Desk : K.RoomFor(it.mon));
    if (r.Width < 1 || r.Height < 1) return;
    Layer l = new Layer();
    l.id = "box" + it.slot + (part == 2 ? "f" : "");
    l.r = Rect(r);
    l.hit = Hot(it) && (part == 0 || it.rider == null || !K.OnClawd(it.rider, 0));
    l.key = it.key + "/" + part;
    l.alpha = (int)(255 * it.see);
    l.draw = delegate(Graphics g) { it.Draw(g, e, part); };
    K.Layers.Add(l);
  }
  // he has it in his paws and it is drawn with him: a piece of glass over it, so that the mouse can take it away from him
  void Handle(ToyItem it) {
    if (!Hot(it)) return;
    Layer l = new Layer();
    l.id = "box" + it.slot;
    Rectangle r = Rectangle.Intersect(new Rectangle((int)K.cur.X - 14, (int)K.cur.Y - 14, 28, 28),
        Rect(K.RoomFor(it.mon)));
    if (r.Width < 1 || r.Height < 1) return;
    l.r = r;
    l.hit = true;
    l.key = "glass";
    l.draw = delegate(Graphics g) { g.FillRectangle(Ink.B(Color.FromArgb(1, 0, 0, 0)), r); };
    K.Layers.Add(l);
  }

  // ---------- games in full screen, going home, coming back ----------
  public void Hide() {
    gal.Hide();
    if (guest != null) CanOut();
    if (drag != null) {
      world.Drop(drag.b);
      drag = null;
    }
    bar.open = false;
    bar.rise.Snap(0);
    canPress = false;
    bar.hold = 0;
    falls.Clear();
    foreach (ToyItem it in new List<ToyItem>(items)) {
      if (it.spot == "can") Remove(it);
      else if (it.by != null) Loose(it, 0, 0);
      it.rider = null;
      it.split = false;
    }
    Asleep();
  }
  static string F(double v) { return v.ToString("0.###", Inv); }
  static float N(string s) {
    float v;
    return float.TryParse(s, NumberStyles.Float, Inv, out v) && !float.IsNaN(v) && !float.IsInfinity(v) ? v : 0;
  }
  static double Nd(string s) {
    double v;
    return double.TryParse(s, NumberStyles.Float, Inv, out v) && !double.IsNaN(v) && !double.IsInfinity(v) ? v : 0;
  }
  public string File1 { get { return Path.Combine(PetCfg.Dir, "pet_toys.txt"); } }
  public string Path0;
  string Where1 { get { return Path0 ?? File1; } }
  // one line for each thing. How a file survives a crash: clawd_pet_safe.cs. now = he goes home, it is on the disk when this comes back
  public void Save() {
    Save(true);
    gal.Save(true, false);
  }
  void Save(bool now) {
    dirty = false;
    if (NoDisk) return;
    try {
      List<string> l = new List<string>();
      l.Add("toys 1");
      foreach (ToyItem i in items)
        if (i.spot != "can" && i.spot != "boom")
          l.Add(string.Join(" ", new string[] { i.n, F(i.b.x), F(i.b.y), F(i.b.a), F(i.q.a), F(i.q.b), F(i.q.d),
              i.q.n.ToString(Inv), i.q.on ? "1" : "0", i.plays.ToString(Inv), F(i.lived), F(i.fuse),
              i.close.ToString(Inv), i.art.ToString(Inv), string.IsNullOrEmpty(i.name) ? "-"
              : i.name.Replace(' ', '_'), i.face.ToString(Inv), i.fresh ? "1" : "0" }));
      l.AddRange(Memory());
      string f = Where1, all = string.Join("\n", l.ToArray()) + "\n";
      Files.MakeHome();
      if (!now)
        Safe.Soon(f, all, false, delegate(bool ok) { if (!ok) dirty = true; });
      else if (!Safe.Write(f, all)) dirty = true;
    } catch (Exception e) {
      Tell("toys not saved " + e.Message);
    }
  }
  public void Load() {
    if (NoDisk) return;
    foreach (string f in Safe.Copies(Where1))
      try {
        if (!Files.Exists(f)) continue;
        string[] l = Files.ReadLines(f);
        if (l.Length == 0 || l[0] != "toys 1") continue;
        items.Clear();
        world.All.Clear();
        for (int i = 1; i < l.Length; i++) {
          string[] a = l[i].Split(' ');
          if (Remember(a)) continue;
          ToyDef d = ToyArt.Get(a[0]);
          if (d == null || a.Length < 15 || items.Count >= MAX || Find(d.n) != null) continue;
          Mon m = K.MonAt(N(a[1]), N(a[2]));
          ToyItem t = new ToyItem(d, d.idx, m.u * Buddy.GU);
          t.mon = m;
          t.b.x = Cl(N(a[1]), m.work.Left + 8, m.work.Right - 8);
          t.b.y = Cl(N(a[2]), m.scr.Top + 8, m.ground - 4);
          t.b.a = N(a[3]);
          t.q.a = N(a[4]);
          t.q.b = N(a[5]);
          t.q.d = N(a[6]);
          t.q.n = (int)N(a[7]);
          t.q.on = a[8] == "1";
          if (d.n == "jet" || d.n == "guitar" || d.n == "magnet" || d.n == "kite" || d.n == "duck" || d.n == "rod"
              || d.n == "scope")
            t.q.a = 0;
          if (d.n == "paint") t.q.d = 0;
          if (d.n == "plant" || d.n == "kite") t.q.b = 0;
          if (d.n == "cake" && t.q.n > 0) {
            t.q.d = 1;
            t.q.on = false;
          }
          ToyArt.Within(d.n, t.q);
          t.plays = (int)N(a[9]);
          t.lived = N(a[10]);
          t.fuse = N(a[11]);
          t.close = (int)N(a[12]);
          t.art = (int)N(a[13]);
          t.name = a[14] == "-" ? null : a[14].Replace('_', ' ');
          if (a.Length > 16) {
            t.face = a[15] == "-1" ? -1 : 1;
            t.fresh = a[16] == "1";
          }
          t.yaw = Look(t);
          t.outSince = K.tNow;
          t.b.Turned();
          items.Add(t);
          world.All.Add(t.b);
          Room(t);
          for (int z = 0; z < 60; z++) TWorld.Inside(t.b);
          t.vx0 = t.vy0 = 0;
        }
        K.Log("toys back " + items.Count);
        return;
      } catch (Exception e) {
        Tell("toys not read " + e.Message);
      }
  }
}

// ================= what the brain lends the box (every hook in the other files is one line) =================
partial class PetBrain {
  public ToyBox Box;
  public bool Leaving { get { return leaving; } }
  public RectangleF Desk { get { return desk; } }
  public RectangleF RoomFor(Mon m) { return m == null ? desk : Room(m); }
  public bool OnClawd(Buddy b, float pad) { return b != null && OverPet(b, cur, pad); }
  public void BoxStop() { if (duo != null) EndDuo(); }
  // a press on a thing or on the bar is for the box, even when one of them flies by close to it. (Films and tests
  // have no windows that tell about presses)
  void BoxPress() {
    if (!Hidden && Box.auto && clickEdge && !Box.Hands)
      for (int i = Layers.Count - 1; i >= 0; i--)
        if (Layers[i].hit && Layers[i].r.Contains((int)cur.X, (int)cur.Y)) {
          Box.Press(Layers[i].id, cur);
          break;
        }
  }
  void BoxStep(double t, float dt) {
    if (Hidden) return;
    if (Box.Hands) pressUsed = true;
    Box.Step(t, dt);
    A.SootStep(dt);
    B.SootStep(dt);
    cb = A;
  }
  public void BoxDust(ToyItem it, float x, float y, float v) {
    cb = A;
    float s = it.mon.s, up = v > 900 ? 5 : v > 500 ? 3 : 2;
    if (it.b.on != 0 && it.n != "kite" && it.n != "blanket") { PuffAt(it.mon, x, y, (int)up, s); }
  }
  void PuffAt(Mon m, float x, float y, int n, float s) {
    for (int i = 0; i < n; i++) {
      PFx f = Fx("puff", x + Rnd(-10, 10) * s, y - 2 * s);
      f.own = PUFF;
      f.mon = m;
      f.vx = Rnd(-46, 46) * s;
      f.vy = Rnd(-26, -6) * s;
      f.drag = 3;
      f.life = Rnd(0.35, 0.7);
      f.size = Rnd(0.3, 0.6);
    }
  }
}

partial class Buddy {
  public float YawW { get { return Wrap(yaw.x); } }
  // the real top of it, in his own pixels
  public float HatTall {
    get {
      string h = HatNow;
      return h == null ? 0 : Things.Tall(h);
    }
  }
  public float HatUnits {
    get {
      string h = P.cap ? "nightcap" : HatNow;
      return h == null ? 0 : Things.HatHigh(h) * 0.55f;
    }
  }
  public V FromHips(float x, float y) { return hipPt + Rot(new V(x, y), rot.x); }
  // his front paw in units from his hips: forward, down, across. The same place the picture has (ArmNow), seen from his own side
  public V3 PawAt(int front) {
    int i = (front == 1 ? dir : -dir) < 0 ? 0 : 1;
    Stub b = ArmNow(i);
    float y = Rad(YawW), side = i == 0 ? 1 : -1, z = side * (7 * sX + 1.4f) / GU, x = armZ[i].x / GU + 1.0f;
    float sx = b.tx / GU, c = (float)Math.Cos(y), n = (float)Math.Sin(y);
    if (Math.Abs(n) > 0.35f) x = Cl((sx + c * z) / n, -2, 9);
    return new V3(x, b.ty / GU, z);
  }
  // his box as the things meet it: body and legs when he stands or sits, only the body when he flies or tumbles
  public void AsPost(TBody p) {
    float hw = (7 * Math.Abs(Cos) + 4 * Math.Abs(Sin)) * sX * u * 0.97f, r = Wrap(rot.x);
    V c = Centre;
    float top, low;
    bool up = OnSurf && Math.Abs(r) < 30;
    if (up) {
      top = Head.y - HatTall * u;
      low = Math.Max(top + 4 * u, FeetY());
      p.a = 0;
      p.x = c.x;
      p.y = (top + low) / 2;
    } else {
      p.a = Rad(r);
      p.x = c.x;
      p.y = c.y;
      top = -4.5f * sY * u;
      low = -top;
    }
    float hh = (low - top) / 2;
    if (p.n != 4) {
      p.n = 4;
      p.lx = new float[4];
      p.ly = new float[4];
      p.wx = new float[4];
      p.wy = new float[4];
    }
    p.lx[0] = p.lx[3] = -hw;
    p.lx[1] = p.lx[2] = hw;
    p.ly[0] = p.ly[1] = -hh;
    p.ly[2] = p.ly[3] = hh;
    p.reach = (float)Math.Sqrt(hw * hw + hh * hh);
    p.Turned();
  }
}
