// Clawd the desktop pet: the prop box. Everything the stories use, each thing once, as a small solid model with a name
// (clawd_pet_solid.cs). The same model is used wherever the thing is: in his paw, over his head, standing on the floor, flying.
//   Look    how a thing is right now: turned, opened, how full. Its model asks it.
//   Props   the box: Add(name, half width, height, where the paw holds it, model). 0,0,0 = the middle of its foot, on the floor;
//           x = forward, y = down, z = towards you when it faces right. Units: about one picture pixel (he is 18 wide, 15 high)
//           .Round() rolls, .Up() comes to stand upright again, .Flat() never rests on its edge
//   Thing   one of them on its own: falls, bounces, rolls, lies there, and goes away by itself when nobody needs it any more
//   Pile    many small ones in one picture: pins, popcorn, stones, cards
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

// ang, outw, yaw: turned in his paw, about the three axes
class Look {
  public float ang, outw, yaw, a, b, c, d, t, grow = 1, ox, oy, tw;
  public int n, seed;
  public bool held;
  public void Zero() {
    ang = outw = yaw = a = b = c = d = ox = oy = tw = 0;
    grow = 1;
    n = 0;
  }
  public void Copy(Look o) {
    ang = o.ang;
    outw = o.outw;
    yaw = o.yaw;
    a = o.a;
    b = o.b;
    c = o.c;
    d = o.d;
    grow = o.grow;
    n = o.n;
    seed = o.seed;
  }
}
delegate void Model(Look q);
// round: it rolls. hop: how much of a bounce is left. pitch: how far you look down on it when it stands. view: 90 = seen exactly from the side
class Prop {
  public string n;
  public Model m;
  public float w = 4, h = 8, gx, gy, gz, hop = 0.36f, pitch = 10, view = 90;
  public bool round, up, flat;
  public Prop Flat() {
    flat = true;
    return this;
  }
  public Prop Hop(float a) {
    hop = a;
    return this;
  }
  public Prop See(float v, float p) {
    view = v;
    pitch = p;
    return this;
  }
  public Prop Round() {
    round = true;
    return this;
  }
  public Prop Up() {
    up = true;
    return this;
  }
}

static partial class Props {
  static readonly Dictionary<string, Prop> by = new Dictionary<string, Prop>();
  static bool made;
  public static bool Has(string n) {
    Get(n);
    return by.ContainsKey(n);
  }
  static readonly Prop none = new Prop();
  static Prop Add(string n, float w, float h, float gx, float gy, Model m) {
    Prop p = new Prop();
    p.n = n;
    p.w = w;
    p.h = h;
    p.gx = gx;
    p.gy = gy;
    p.m = m;
    by[n] = p;
    return p;
  }
  static void Make() {
    if (made) return;
    made = true;
    Box1();
    Box2();
    Box3();
    Box4();
    Box5();
    Box6();
    Box7();
    Box8();
    Box9();
    Box10();
    Box11();
    BoxPixel();
  }
  static partial void Box11();
  static partial void Box1();
  static partial void Box2();
  static partial void Box3();
  static partial void Box4();
  static partial void Box5();
  static partial void Box6();
  static partial void Box7();
  static partial void Box8();
  static partial void Box9();
  static partial void Box10();
  public static Prop Get(string n) {
    Make();
    Prop p;
    return n == null ? null : by.TryGetValue(n, out p) ? p : n.StartsWith("hat:") ? HatProp(n) : null;
  }
  public static IEnumerable<string> Names {
    get {
      Make();
      return by.Keys;
    }
  }
  // not in this box: one of the things he has always had
  public static void Paint(string n, Look q) {
    Prop p = Get(n);
    if (p != null) p.m(q);
    else {
      Things.t = q.t;
      Things.flip = 1;
      Things.tip = 0;
      Things.up = 0.5f;
      Things.fore = 0;
      Things.low = 0;
      Things.Held(n, q.a, false);
    }
  }
  // asked for everything in his paws (paw 0 = the back one, 1 = the front one) and over his head (2). 0,0,0 is his paw then
  public static bool Held(string n, int paw, Buddy b) {
    Prop p = Get(n);
    if (p == null) return false;
    Look q = b.hold[paw];
    q.t = (float)(b.K.tNow % 1000);
    q.held = true;
    if (q.yaw != 0) Kit.TurnY(q.yaw);
    if (q.outw != 0) Kit.TurnX(-q.outw);
    if (q.ang + q.tw != 0) Kit.TurnZ(q.ang + q.tw);
    if (q.grow != 1) Kit.Grow(q.grow);
    if (paw < 2) Kit.Move(-p.gx, -p.gy, -p.gz);
    p.m(q);
    return true;
  }

  // ---------- colours, the same everywhere ----------
  static Mat M(string h) { return Mat.Of(h, 0); }
  static Mat M(string h, float shine) { return Mat.Of(h, shine); }
  public static readonly Mat WOOD = M("#B9793F"), OAK = M("#8A5A2B"), PINE = M("#E0B374"), RED = M("#E5484D"), WINE =
      M("#A92F3B"), BLUE = M("#4C8DFF"), DEEP = M("#2A5BC4"), GREEN = M("#3DBA70"), LEAF = M("#2F8F4E"), YELLOW =
      M("#FFC93A"), CREAM = M("#FFF4D6"), PINK = M("#FF8FB1"), PURPLE = M("#8A63D2"), ORANGE = M("#F2842B"), BROWN =
      M("#7A5230"), SKY = M("#8FD6F0"), TEAL = M("#2BA8A0"), GREY = M("#9AA3B5"), ROPE = M("#D9B27C"), SAND =
      M("#EBCB8B");
  public static readonly Mat WHITE = Mat.Steps("#8E98B4", "#AEB8D0", "#CDD5E6", "#F1F4FA", "#FFFFFF", "#FFFFFF", 0),
      BLACK = Mat.Steps("#0E0E14", "#16161E", "#1E1E28", "#2A2A36", "#454557", "#8E8EA6", 1), GOLD =
      Mat.Steps("#7A4E12", "#A8741C", "#D29A2C", "#F6C445", "#FFE07A", "#FFF8D8", 2), STEEL =
      Mat.Steps("#4A5162", "#6A7284", "#8E97A8", "#B4BCCB", "#D8DEE8", "#FFFFFF", 2), IRON =
      Mat.Steps("#2B303C", "#3B4150", "#515969", "#6C7587", "#97A1B3", "#E4E9F2", 1);
  public static readonly Mat LRED = M("#E5484D", 1), LBLUE = M("#4C8DFF", 1), LGREEN = M("#3DBA70", 1), LYELLOW =
      M("#FFC93A", 1), LORANGE = M("#F2842B", 1), LPURPLE = M("#8A63D2", 1), LWHITE =
      Mat.Steps("#8E98B4", "#AEB8D0", "#CDD5E6", "#F1F4FA", "#FFFFFF", "#FFFFFF", 1);
  public static readonly Mat INK = Mat.Glow("#1B1B22"), LIGHT = Mat.Glow("#FFFFFF"), WARM = Mat.Glow("#FFF1C0"),
      FLAME = Mat.Glow("#FF9A4A"), FLAME2 = Mat.Glow("#FFE27A"), RAGE = Mat.Glow("#E5484D"), CLAWD = M("#D97B3A"),
      WATER = M("#58B8F0", 1), PANE = Mat.Glow("#BFE8FF"), GLINT = Mat.Gleam("#FFFFFF", 0.5f);
  public static readonly Mat[] GAY = { LRED, LYELLOW, LGREEN, LBLUE, LPURPLE, LORANGE };
  static float S(double a) { return (float)Math.Sin(a); }
  static float C(double a) { return (float)Math.Cos(a); }
  const float TAU = 6.283185f;
  static float Fr(float a) { return a - (float)Math.Floor(a); }
  static float Lp(float a, float b, float k) { return a + (b - a) * k; }
  static float Cl(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
  static float Ez(float k) { return k < 0 ? 0 : k > 1 ? 1 : k * k * (3 - 2 * k); }
  static float Hash(int a, int b) {
    int n = a * 73856093 ^ b * 19349663;
    n = (n << 13) ^ n;
    return ((n * (n * n * 15731 + 789221) + 1376312589) & 0xFFFFFF) / 16777216f;
  }
  static float[] A(params float[] v) { return v; }
  // ---------- shapes that come up again and again ----------
  // stands at x, y, z and goes up
  static void Cyl(Mat m, float x, float y, float z, float r, float h, Pat p = null) {
    Kit.Push();
    Kit.Move(x, y, z);
    Kit.Lathe(m, A(0, r, -h, r), p, false, 24);
    Kit.Pop();
  }
  static void Turned(Mat m, float x, float y, float z, Pat p, bool smooth, bool open, params float[] pr) {
    Kit.Push();
    Kit.Move(x, y, z);
    Kit.Lathe(m, pr, p, smooth, 24, open);
    Kit.Pop();
  }
  // lies flat
  static void Ring(Mat m, float x, float y, float z, float r, float thick, int seg = 20) {
    float[] q = new float[(seg + 1) * 3];
    for (int i = 0; i <= seg; i++) {
      q[3 * i] = x + r * C(i * TAU / seg);
      q[3 * i + 1] = y;
      q[3 * i + 2] = z + r * S(i * TAU / seg);
    }
    Kit.Pipe(m, thick, thick, q);
  }
  // stands up, seen as a circle from the side
  static void Hoop(Mat m, float x, float y, float z, float r, float thick, int seg = 24) {
    float[] q = new float[(seg + 1) * 3];
    for (int i = 0; i <= seg; i++) {
      q[3 * i] = x + r * C(i * TAU / seg);
      q[3 * i + 1] = y + r * S(i * TAU / seg);
      q[3 * i + 2] = z;
    }
    Kit.Pipe(m, thick, thick, q);
  }
  static void Wheel(Mat rim, Mat hub, float x, float y, float z, float r, float wide, float ang) {
    Kit.Push();
    Kit.Move(x, y, z);
    Kit.TurnZ(ang);
    Kit.TurnX(90);
    Kit.Lathe(rim, A(-wide, r * 0.86f, -wide, r, wide, r, wide, r * 0.86f), null, false, 24, true);
    Kit.Lathe(hub, A(-wide * 0.6f, r * 0.86f, wide * 0.6f, r * 0.86f), delegate(float a, float h, float f) {
      return f == 0 ? null : hub;
    }, false, 20);
    Kit.Ball(rim, 0, 0, 0, r * 0.28f, wide * 1.3f, r * 0.28f);
    Kit.Pop();
  }
  public static void Fire(float h, float w, float t) {
    Kit.Push();
    Kit.Lathe(FLAME, A(0, w * 0.55f, -h * 0.25f, w, -h * 0.55f, w * 0.72f, -h * 0.8f, w * 0.3f,
        -h * (1 + 0.12f * S(t * 23)), 0.05f), null, true, 14);
    Kit.Move(0.5f * S(t * 17), 0, 0);
    Kit.Lift(w);
    Kit.Lathe(FLAME2, A(0, w * 0.35f, -h * 0.2f, w * 0.55f, -h * 0.45f, w * 0.36f,
        -h * (0.62f + 0.1f * S(t * 31 + 1)), 0.05f), null, true, 12);
    Kit.Pop();
  }
  // a small Clawd: for statues, pictures, puppets, dolls. s = size (1 = 9 high), m = what he is made of, eyes: 0 open, 1 happy, 2 shut
  public static void Mini(Mat m, Mat eye, float s, int eyes, float arms) {
    Kit.Push();
    Kit.Grow(s);
    for (int i = -1; i < 2; i += 2)
      for (int j = -1; j < 2; j += 2)
        Kit.Box(Mat.Dim(m), j * 1.3f - 0.6f, -2.2f, i * 3.0f - 0.7f, j * 1.3f + 0.6f, 0, i * 3.0f + 0.7f);
    Kit.Box(m, -2.4f, -8.6f, -4.4f, 2.4f, -2, 4.4f);
    for (int i = -1; i < 2; i += 2)
      Kit.Box(m, -1.1f, -6.2f - arms * 2, i > 0 ? 4.4f : -5.9f, 1.1f, -4.0f - arms * 2, i > 0 ? 5.9f : -4.4f);
    if (eye != null)
      for (int i = -1; i < 2; i += 2) {
        if (eyes == 0) Kit.Dot(eye, 2.4f, -6.2f, i * 2.0f, 1, 2, 3, 1.4f);
        else Kit.Dot(eye, 2.4f, -6.0f, i * 2.0f, 2, 1, 3, 1.4f);
      }
    Kit.Pop();
  }
}

// ================= one thing on its own =================
class Thing : Vehicle {
  // glide: how fast a light thing sails down (feather, paper, leaf); above: he wears it, and it goes that far above
  // his head (u): his bubble keeps clear of it
  public string n;
  public readonly Look q = new Look();
  public Prop p;
  public bool fall, rest, flip, walls = true, sinks, own;
  public float av, wall = 0.6f, grav = 1000, turnV, keep = 0.55f, glide, above;
  float sail;
  public int hits;
  public Action<Thing> onHit, onTick;
  public Action<Thing, float> loose;
  double restAt;
  float shrink = 1;
  static readonly Prop NONE = new Prop();
  readonly bool late;
  public override bool Late { get { return late; } }
  // where: 0 = behind them, 1 = around them (part behind, part in front), 2 = in front of them; 10, 11, 12 = the same
  // for a thing that is on his body or in his paws (it is moved after the body has moved, so it never trails)
  public Thing(Buddy b, string n, float x, float y, int where = 0) {
    late = where > 9;
    where %= 10;
    this.n = n;
    p = Props.Get(n) ?? NONE;
    Init(b, where == 1);
    if (where == 2) back.front = true;
    this.x = x;
    this.y = y;
    py = -p.h / 2;
    pitch = p.pitch;
    view = p.view;
    q.seed = R.Next(1000);
    b.stuff.Add(this);
    IntPtr h;
    float top;
    on = IntPtr.Zero;
    if (b.StoodOn(x, y, out h, out top)) {
      on = h;
      landY = top;
    }
  }
  public bool Over {
    get { return back.front; }
    set { back.front = value; }
  }
  public float shadow = -1;
  public override float ShadowW { get { return grow < 0.05f ? 0 : shadow >= 0 ? shadow : p.w * 0.95f; } }
  public override bool Whole { get { return !fall && Math.Abs(vx) < 1; } }
  protected override float YawGoal { get { return dir * view; } }
  public float Floor { get { return float.IsNaN(landY) ? mon.ground : landY; } }
  public float Low {
    get {
      if (p.round) return p.h / 2 * k;
      double a = tilt * Math.PI / 180;
      return (float)(Math.Abs(Math.Sin(a)) * p.w + Math.Abs(Math.Cos(a)) * p.h / 2) * k;
    }
  }
  public V Mid { get { return new V(x, y + py * k); } }
  // the lowest point of it, wherever it turns around
  public float Foot {
    get {
      double a = tilt * Math.PI / 180;
      return y + py * k - (p.h / 2 + py) * k * (float)Math.Cos(a) + Low;
    }
  }
  // own: it goes from paw to paw or into something he builds: nobody picks it up
  // down from where it is to y in T seconds, however far that is
  public void Drop(float to, float T) {
    T = Math.Max(0.12f, T);
    Throw(0, Math.Max(60 * s, (to - y) / T - grav * s * T / 2), 0);
  }
  public void Throw(float vx, float vy, float av) {
    this.vx = vx;
    this.vy = vy;
    this.av = av;
    fall = true;
    rest = false;
  }
  public override void Tick(float dt) {
    q.t = age;
    if (turnV != 0) YawSet(Yaw + turnV * dt);
    if (fall && !free) Steps(dt);
    if (onTick != null) onTick(this);
  }
  void Steps(float dt) {
    int n0 = Math.Max(1, (int)Math.Ceiling(dt / 0.008f));
    for (int i = 0; i < n0 && fall; i++) Phys(dt / n0);
  }
  // ---------- what it stands on (clawd_pet_ledge.cs) ----------
  public override void Ride(float dx, float dy, float was) {
    x += dx;
    y += dy;
    if (!float.IsNaN(landY)) landY += dy;
  }
  public override void Adrift() {
    on = IntPtr.Zero;
    fell = true;
    rest = false;
    fall = true;
    Edge();
  }
  public override void Under(float top) {
    if (Late || fall || grow < 0.05f || Math.Abs(Foot - top) > 2 * u || K.Over(on, x)) return;
    bool needed = !free && !rest;
    Adrift();
    if (needed && b.InStory) {
      b.missX = x;
      b.missY = y;
      b.missed = 1;
    }
  }
  // whatever it stood on in the story, now it stands on the real floor
  public void Settle() {
    if (on != IntPtr.Zero) landY = K.LedgeOf(on).top;
    else if (!fell) landY = float.NaN;
    turnV = 0;
    if (Foot < Floor - 2 * u) {
      rest = false;
      fall = true;
    } else if (!fall) rest = true;
  }
  void Edge() {
    if (on != IntPtr.Zero) {
      if (K.Over(on, x) || y + py * k > Floor + 1) return;
      on = IntPtr.Zero;
      fell = true;
    }
    if (!fell) return;
    float top;
    under = K.Below(mon, x, y + py * k, out top);
    landY = top;
  }
  IntPtr under;
  void Phys(float dt) {
    if ((on != IntPtr.Zero || fell) && !sinks) Edge();
    if (glide > 0) {
      sail += dt;
      float w = 3.1f, c1 = Cos(sail * w);
      vy += (glide * s * (0.6f + 0.7f * Math.Abs(c1)) - vy) * Math.Min(1, dt * 5);
      vx += (c1 * glide * 1.5f * s - vx) * Math.Min(1, dt * 4);
      tilt = 26 * Sin(sail * w);
    } else vy += grav * s * dt;
    x += vx * dt;
    y += vy * dt;
    tilt += av * dt;
    float c0 = y + py * k, low = Foot - c0, fl = Floor;
    if (walls) {
      float lo = mon.work.Left + p.w * k, hi = mon.work.Right - p.w * k;
      if (x < lo && vx < 0 && x > lo - 40 * u) {
        x = lo;
        vx = -vx * wall;
        av = -av * 0.6f;
        hits++;
      }
      if (x > hi && vx > 0 && x < hi + 40 * u) {
        x = hi;
        vx = -vx * wall;
        av = -av * 0.6f;
        hits++;
      }
    }
    // it has come down: it lies there and is still
    if (sinks || c0 + low < fl) return;
    y += fl - c0 - low;
    if (glide > 0) {
      glide = 0;
      av = 0;
      vx *= 0.5f;
    }
    if (vy > 80 * s) {
      hits++;
      vy = -vy * p.hop;
      if (onHit != null) {
        onHit(this);
        if (gone || !fall) return;
      }
      vx *= 0.74f;
      av = p.round ? vx / low * 57.3f : -av * 0.4f + vx * 0.25f / s;
      if (vy > -50 * s) vy = 0;
      return;
    }
    vy = 0;
    if (p.round) {
      vx *= Math.Max(0, 1 - 0.9f * dt);
      av = vx / low * 57.3f;
      if (Math.Abs(vx) < 7 * s) {
        vx = av = 0;
        Rest();
      }
      return;
    }
    // comes to lie on its side, or stands
    float near = p.up && Math.Abs(Buddy.Wrap(tilt)) < 40 ? 360 : p.flat || p.h > p.w * 2.3f ? 180 : 90, off = !p.flat
        && p.h > p.w * 2.3f && near < 200 ? 90 : 0, to = (float)Math.Round((tilt - off) / near) * near + off;
    av = 0;
    vx *= Math.Max(0, 1 - 7 * dt);
    tilt += (to - tilt) * Math.Min(1, dt * 13);
    if (Math.Abs(to - tilt) < 1 && Math.Abs(vx) < 5 * s) {
      tilt = to;
      vx = 0;
      y += Floor - Foot;
      Rest();
    }
  }
  void Rest() {
    rest = true;
    fall = false;
    restAt = K.tNow;
    if (fell && on == IntPtr.Zero) on = under;
  }
  public override void Paint() {
    if (grow < 0.05f) return;
    if (flip) Kit.Mirror();
    if (q.grow * shrink != 1) { Kit.Grow(q.grow * shrink); }
    if (q.ang != 0) Kit.TurnZ(q.ang);
    if (q.outw != 0) Kit.TurnX(-q.outw);
    Props.Paint(n, q);
  }
  // nobody needs it any more: it falls, lies there for a moment, is gone with a small puff
  bool settled;
  public override void Loose(float dt) {
    if (loose != null) {
      loose(this, dt);
      return;
    }
    if (!settled) {
      settled = true;
      Settle();
      if (fell) keep = Math.Max(keep, 6);
    }
    if (turnV != 0) turnV *= 1 - 3 * dt;
    if (!rest && !fall) {
      if (y < Floor - 2 * u) {
        fall = true;
      } else Rest();
    }
    if (fall) Phys(dt);
    if (fall && freeAge < 3) return;
    if (K.tNow - restAt < keep && freeAge < 3) return;
    shrink -= dt * 6.5f;
    if (shrink < 0.3f) {
      Puffs(p.w > 9 ? 9 : 5, Math.Min(12, p.w * 0.8f));
      gone = true;
    }
  }
}

// ================= many small things in one picture =================
class Bit {
  public bool fell;
  public float fl, lies;
  public string n;
  public readonly Look q = new Look();
  public Prop p;
  public float x, y, vx, vy, tilt, av, yaw = 90, z, dep, grow = 1, wait, goT, gx, gy;
  public bool fall, rest, gone;
  public double t0;
  public int hits;
  public Func<V> at;
  public Action<Bit> done;
  public float Low(float k) {
    if (p.round) return p.h / 2 * k;
    double a = tilt * Math.PI / 180;
    return (float)(Math.Abs(Math.Sin(a)) * p.w + Math.Abs(Math.Cos(a)) * p.h / 2) * k;
  }
}
class Pile : Vehicle {
  public readonly List<Bit> bits = new List<Bit>();
  public float hop = -1, keep = 0.7f;
  public Action<Bit> onHit;
  public Action<Pile, float> onTick;
  public Func<Bit, float> floor;
  float end = 1;
  readonly bool late;
  public override bool Late { get { return late; } }
  public Pile(Buddy b, float x, int where = 0) {
    late = where > 9;
    where %= 10;
    Init(b, where == 1);
    if (where == 2) back.front = true;
    this.x = x;
    y = b.OnSurf ? b.Y : b.mon.ground;
    pitch = 10;
    b.stuff.Add(this);
    IntPtr h;
    float top;
    on = IntPtr.Zero;
    if (b.StoodOn(x, b.Y, out h, out top)) {
      on = h;
      landY = top;
    }
  }
  public override void Ride(float dx, float dy, float was) {
    x += dx;
    y += dy;
    if (!float.IsNaN(landY)) landY += dy;
    foreach (Bit b0 in bits)
      if (!b0.fell) {
        b0.x += dx;
        b0.y += dy;
        b0.gx += dx;
        b0.gy += dy;
      }
  }
  public override void Adrift() {
    on = IntPtr.Zero;
    if (floor != null) return;
    foreach (Bit b0 in bits) Off(b0);
  }
  public override void Under(float top) {
    if (floor == null && !Late)
      foreach (Bit b0 in bits)
        if (b0.rest && !b0.fall && !b0.gone && b0.at == null && !b0.fell && Math.Abs(b0.y - top) < 2 * u
            && !K.Over(on, b0.x))
          Off(b0);
  }
  void Off(Bit b0) {
    if (b0.fell || b0.gone || b0.at != null || b0.wait > 0) return;
    b0.fell = true;
    b0.fall = true;
    b0.rest = false;
    b0.goT = 0;
  }
  public void Settle() {
    onTick = null;
    foreach (Bit b0 in bits) {
      if (b0.at != null || !b0.rest) {
        b0.at = null;
        b0.goT = 0;
        b0.fall = true;
        b0.rest = false;
      }
    }
  }
  public override bool Whole { get { return true; } }
  protected override float YawGoal { get { return 90; } }
  public Bit Add(string n, float x, float y) {
    Bit b0 = new Bit();
    b0.n = n;
    b0.p = Props.Get(n);
    b0.x = x;
    b0.y = y;
    b0.t0 = K.tNow;
    b0.q.seed = R.Next(1000);
    bits.Add(b0);
    return b0;
  }
  // (what has gone over the edge stays down there: Fly leaves it alone)
  public void Kick(Bit b0, float vx, float vy, float av) {
    b0.vx = vx;
    b0.vy = vy;
    b0.av = av;
    b0.fall = true;
    b0.rest = false;
    b0.goT = 0;
    b0.at = null;
  }
  // through the air to its own place: it is there after T seconds and stays (b0.at = a place that moves; b0.wait = starts later, not seen until then)
  public void Fly(Bit b0, float tx, float ty, float T, Action<Bit> done) {
    if (b0.fell && b0.y > ty + 12 * u) {
      b0.at = null;
      return;
    }
    b0.gx = tx;
    b0.gy = ty;
    b0.goT = T;
    b0.vx = (tx - b0.x) / T;
    b0.vy = (ty - b0.y) / T - 500 * s * T;
    b0.fall = true;
    b0.rest = false;
    b0.done = done;
  }
  public float FloorAt(Bit b0) {
    return b0.fell ? b0.fl : floor != null ? floor(b0) : float.IsNaN(landY) ? mon.ground : landY;
  }
  public override void Tick(float dt) {
    if (onTick != null) onTick(this, dt);
    Move(dt);
    Follow();
  }
  // its picture is only about a thousand screen pixels wide: it stays where the bits are
  void Follow() {
    float lo = 1e9f, hi = -1e9f;
    foreach (Bit b0 in bits) {
      if (b0.gone || b0.wait > 0) continue;
      lo = Math.Min(lo, b0.x);
      hi = Math.Max(hi, b0.x);
    }
    if (lo <= hi && Math.Abs((lo + hi) / 2 - x) > 60 * e) x = (lo + hi) / 2;
  }
  void Move(float dt) {
    int n0 = Math.Max(1, (int)Math.Ceiling(dt / 0.01f));
    float h = dt / n0;
    for (int j = bits.Count - 1; j >= 0; j--) {
      Bit b0 = bits[j];
      if (b0.gone) {
        bits.RemoveAt(j);
        continue;
      }
      b0.q.t = age;
      if (b0.fell && b0.rest && (b0.lies += dt) > 4) {
        b0.gone = true;
        float gx = b0.x, gy = b0.y;
        K.At(b, delegate { K.Dust(gx, gy, 2, s); });
        continue;
      }
      if (b0.wait > 0) {
        b0.wait -= dt;
        continue;
      }
      if (b0.at != null && b0.goT <= 0) {
        V p = b0.at();
        b0.x = p.x;
        b0.y = p.y;
        continue;
      }
      for (int i = 0; i < n0 && b0.fall; i++) Phys(b0, h);
    }
  }
  void Phys(Bit b0, float dt) {
    if (b0.goT > 0) {
      float r = Math.Max(dt, b0.goT);
      if (b0.at != null) {
        V p = b0.at();
        b0.gx = p.x;
        b0.gy = p.y;
        b0.vx = (b0.gx - b0.x) / r;
        b0.vy = (b0.gy - b0.y) / r - 500 * s * r;
      }
      b0.goT -= dt;
      b0.vy += 1000 * s * dt;
      b0.x += b0.vx * dt;
      b0.y += b0.vy * dt;
      b0.tilt += b0.av * dt;
      if (b0.goT > 0) return;
      b0.goT = 0;
      b0.x = b0.gx;
      b0.y = b0.gy;
      b0.av = b0.vx = b0.vy = 0;
      b0.fall = false;
      b0.rest = true;
      if (b0.done != null) {
        Action<Bit> d = b0.done;
        b0.done = null;
        d(b0);
      }
      return;
    }
    if (floor == null && (on != IntPtr.Zero || b0.fell)) {
      if (!b0.fell && b0.y < landY + 1 && !K.Over(on, b0.x)) b0.fell = true;
      if (b0.fell) {
        float top;
        K.Below(mon, b0.x, b0.y - b0.p.h / 2 * k, out top);
        b0.fl = top;
      }
    }
    b0.vy += 1000 * s * dt;
    b0.x += b0.vx * dt;
    b0.y += b0.vy * dt;
    b0.tilt += b0.av * dt;
    float hh = -b0.p.h / 2 * k, c0 = b0.y + hh, low = b0.Low(k), fl = FloorAt(b0);
    if (c0 + low < fl) return;
    b0.y += fl - c0 - low;
    if (b0.vy > 80 * s) {
      b0.hits++;
      if (onHit != null) onHit(b0);
      b0.vy = -b0.vy * (hop >= 0 ? hop : b0.p.hop);
      b0.vx *= 0.7f;
      b0.av = b0.p.round ? b0.vx / low * 57.3f : -b0.av * 0.4f + b0.vx * 0.25f / s;
      if (b0.vy > -50 * s) b0.vy = 0;
      return;
    }
    b0.vy = 0;
    if (b0.p.round) {
      b0.vx *= Math.Max(0, 1 - 1.1f * dt);
      b0.av = b0.vx / low * 57.3f;
      if (Math.Abs(b0.vx) < 7 * s) {
        b0.vx = b0.av = 0;
        b0.fall = false;
        b0.rest = true;
      }
      return;
    }
    bool tall = b0.p.h > b0.p.w * 2.3f;
    float near = b0.p.up && Math.Abs(Buddy.Wrap(b0.tilt)) < 30 ? 360 : b0.p.flat || tall ? 180 : 90, off = tall
        && !b0.p.flat && near < 200 ? 90 : 0, to = (float)Math.Round((b0.tilt - off) / near) * near + off;
    b0.av = 0;
    b0.vx *= Math.Max(0, 1 - 7 * dt);
    b0.tilt += (to - b0.tilt) * Math.Min(1, dt * 13);
    if (Math.Abs(to - b0.tilt) < 1 && Math.Abs(b0.vx) < 5 * s) {
      b0.tilt = to;
      b0.vx = 0;
      b0.fall = false;
      b0.rest = true;
      b0.y = FloorAt(b0) - hh - b0.Low(k);
    }
  }
  public override void Paint() {
    float ex = (float)Math.Floor(x / e) * e, ey = (float)Math.Round(y);
    foreach (Bit b0 in bits) {
      if (b0.gone || b0.wait > 0 || end * b0.grow < 0.05f) continue;
      Kit.Push();
      Kit.Shift((float)Math.Round((b0.x - ex) / e), (float)Math.Round((b0.y + b0.p.h / 2 * (-1) * k - ey) / e),
          b0.dep * Kit.K);
      Kit.Roll(b0.tilt);
      if (b0.yaw != 90) Kit.TurnY(90 - b0.yaw);
      if (end * b0.grow != 1) Kit.Grow(end * b0.grow);
      Kit.Move(0, b0.p.h / 2, b0.z);
      if (b0.q.ang != 0) Kit.TurnZ(b0.q.ang);
      b0.p.m(b0.q);
      Kit.Pop();
    }
  }
  public override void Loose(float dt) {
    bool busy = false;
    foreach (Bit b0 in bits) {
      if (b0.wait > 0) b0.gone = true;
      if (b0.at != null || b0.goT > 0) {
        b0.at = null;
        b0.goT = 0;
        b0.fall = true;
        b0.rest = false;
      }
      if (!b0.rest && !b0.fall) { b0.fall = true; }
      if (b0.fall) busy = true;
    }
    Move(dt);
    if (busy && freeAge < 1.6f) return;
    if (freeAge < keep) return;
    end -= dt * 6;
    if (end < 0.3f) {
      int n0 = 0;
      K.At(b, delegate {
        foreach (Bit b0 in bits) {
          if (n0++ > 14) break;
          PFx f = K.Fx("dust", b0.x, b0.y - 2 * u);
          f.px = e;
          f.vy = -Rnd(10, 40) * s;
          f.vx = Rnd(-30, 30) * s;
          f.drag = 3;
          f.life = Rnd(0.3, 0.5);
        }
      });
      gone = true;
    }
  }
}
