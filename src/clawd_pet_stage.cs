// Clawd the desktop pet: the stage. Tools for everything big the Clawds use up here: vehicles, tents, trees, machines.
//   Vehicle  something one or two Clawds sit in or hang on. A model made of solid shapes (Kit, clawd_pet_solid.cs) that is drawn
//         again for every angle: the part behind them and the part in front of them. It moves by its own rules, and when nobody
//         holds it any more it ends by itself (Loose): flies off, pops, floats down.
//   Goal  where to go: a place on the floor, a window's top edge, the other monitor. It stays true when a window moves.
// Every measure is in model units (k screen pixels, 0.77 u; about one picture pixel) or in his size (u), never in screen
// pixels, because he comes in two sizes.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

// where to go
class Goal {
  public float x, y;
  public IntPtr h;
  public Mon m;
  public bool lost;
  double miss;
  float off;
  readonly PetBrain K;
  public bool Win { get { return h != IntPtr.Zero; } }
  public Goal(PetBrain k, Mon m, float x) {
    K = k;
    this.m = m;
    this.x = x;
    y = m.ground;
  }
  public Goal(PetBrain k, Plat p, float x) {
    K = k;
    m = p.mon;
    this.x = x;
    y = p.w.r.Top;
    h = p.w.h;
    off = x - p.w.r.Left;
  }
  // the window it is on may have moved or gone
  public void Fresh() {
    if (h == IntPtr.Zero) {
      y = m.ground;
      return;
    }
    RectangleF r;
    bool gone;
    if (!K.W.WinRect(h, out r, out gone) || gone || r.Top > m.ground - 20 * m.u || r.Top < m.work.Top + 20 * m.u) {
      Floor();
      return;
    }
    x = r.Left + off;
    y = r.Top;
    // covered, or that end of it is off the screen
    Plat p = K.FindPlat(h, x);
    if (p != null && K.SpanAt(p, x) != null) miss = 0;
    else if (miss == 0) miss = K.tNow;
    else if (K.tNow - miss > 0.3) Floor();
  }
  // the window that is gone
  public IntPtr old;
  void Floor() {
    old = h;
    h = IntPtr.Zero;
    y = m.ground;
    x = Math.Max(m.Min, Math.Min(m.Max, x));
    lost = true;
  }
  // another place instead
  public void Take(Goal g) {
    x = g.x;
    y = g.y;
    h = g.h;
    m = g.m;
    off = g.off;
    miss = 0;
  }
  public void Aside(float d) {
    x += d;
    off += d;
  }
}

abstract class Vehicle {
  // spinTo: tests hold it at an angle
  public const float UK = 0.7663f, FORE = 60;
  public PetBrain K;
  public Buddy b;
  public Toy back, front;
  readonly Sheet sb = new Sheet();
  Sheet sf;
  readonly float[] vm = new float[12];
  float X0, Y0;
  int E0 = 1;
  bool yaw0;
  public float spinTo = float.NaN;
  public float x, y, vx, vy, tilt, u, s, k = 2, grow = 1, age, freeAge, px, py, pitch, view = 90, turnHz = 3.2f, sx,
      sy, sz;
  public int dir = 1, look;
  public bool free, gone, fixedSize;
  public Mon mon;
  public Random R;
  protected readonly Spring yaw = new Spring(90);
  // view: 90 = seen exactly from the side, 65 = a little from the front. pitch: how far you look down on it. px, py:
  // the point it tilts around. sx, sy, sz: where he sits. look: another colour or shape of the same thing
  protected void Init(Buddy b, bool near) {
    K = b.K;
    this.b = b;
    R = b.rnd;
    mon = b.mon;
    x = X0 = b.X;
    y = Y0 = b.Y;
    dir = b.dir;
    Size();
    back = K.AddToy("ride", x, y);
    back.life = 120;
    back.box = new RectangleF(-1, -1, 2, 2);
    back.paint = delegate(Graphics g, Toy t) {
      Shadow(g);
      sb.Shade(g, X0, Y0, E0);
      if (sf != null) sf.Shade(g, X0, Y0, E0);
      sb.Show(g, X0, Y0, E0);
    };
    K.put.Add(this);
    IntPtr h0;
    float top0;
    if (b.StoodOn(b.X, b.Y, out h0, out top0)) on = h0;
    if (Late) {
      back.step = Nothing;
      K.late.Add(this);
    } else
      back.step = delegate(Toy t, float dt) { Frame(dt); };
    if (near) {
      sf = new Sheet();
      front = K.AddToy("ride", x, y);
      front.life = 120;
      front.front = true;
      front.box = back.box;
      front.paint = delegate(Graphics g, Toy t) { sf.Show(g, X0, Y0, E0); };
      front.step = Nothing;
    }
  }
  static readonly Action<Toy, float> Nothing = delegate(Toy t, float dt) { };
  // hangs on his body: moved after the body has moved
  public virtual bool Late { get { return false; } }
  public int e { get { return Math.Max(1, (int)Math.Round(u / 1.34f)); } }
  // he takes it along to the other monitor
  public void GoOver(Mon m) {
    mon = m;
    if (back != null) back.mon = m;
    if (front != null) front.mon = m;
  }
  public void Size() {
    if (!fixedSize && b != null) {
      u = b.u;
      s = b.s;
    }
    k = u * UK * grow;
  }
  public float Rnd(double a, double z) { return (float)(a + R.NextDouble() * (z - a)); }
  protected static float Cl(float v, float a, float z) { return v < a ? a : v > z ? z : v; }
  protected static float Lerp(float a, float z, float k) { return a + (z - a) * k; }
  protected static float Sin(double a) { return (float)Math.Sin(a); }
  protected static float Cos(double a) { return (float)Math.Cos(a); }
  protected virtual float YawGoal { get { return dir * view; } }
  public float Yaw {
    get { return !float.IsNaN(spinTo) ? spinTo : yaw0 && !Stuck ? (float)Math.Round(yaw.x / 1.5f) * 1.5f : YawGoal; }
  }
  float Tilt { get { return (float)Math.Round(tilt); } }
  // turns exactly with him, no lag
  protected virtual bool Stuck { get { return false; } }
  protected void YawStep(float dt) {
    float g = YawGoal;
    if (!yaw0 || Stuck) {
      yaw0 = true;
      yaw.Snap(g);
    } else {
      yaw.To(g, turnHz, 0.85f, dt);
      if (Math.Abs(yaw.x - g) < 0.6f && Math.Abs(yaw.v) < 12) yaw.Snap(g);
    }
  }
  protected void YawSet(float a) {
    yaw0 = true;
    yaw.Snap(a);
  }
  public void Facing(float a) { YawSet(a); }
  public void Frame(float dt) {
    if (gone) return;
    age += dt;
    if (!free) {
      back.life = Math.Max(back.life, (float)(K.tNow - back.t0) + 60);
      if (front != null) front.life = back.life;
    }
    if (free) {
      freeAge += dt;
      int n = Math.Max(1, (int)Math.Ceiling(dt / 0.009f));
      for (int i = 0; i < n && !gone; i++) Loose(dt / n);
      if (freeAge > 12 || freeAge > 0.45f && !K.A.Out && !K.B.Out) gone = true;
    }
    if (gone) {
      End();
      return;
    }
    Size();
    YawStep(dt);
    Tick(dt);
    Redraw();
  }
  public void Redraw() {
    E0 = e;
    X0 = x;
    Y0 = y;
    if (Whole) {
      X0 = (float)Math.Floor(x / E0) * E0;
      Y0 = (float)Math.Round(y);
    }
    float ka = k / E0;
    Kit.View(vm, ka, Yaw, pitch, Tilt, px, py);
    Kit.Begin(ka, Yaw, pitch, Tilt, px, py, sz >= FORE ? 1e6f : sz <= -FORE ? -1e6f : Kit.Map(vm, sx, sy, sz).z);
    Paint();
    Kit.Out(sb, sf);
    RectangleF z = Big(sb.Box), f = sf == null ? z : Big(sf.Box);
    if (sf != null && sf.Any) z = sb.Any ? RectangleF.Union(z, f) : f;
    if (z.Width < 1) z = new RectangleF(-1, -1, 2, 2);
    if (front != null) {
      front.x = x;
      front.y = y;
      front.box = sf.Any ? RectangleF.Inflate(f, 1, 1) : new RectangleF(-1, -1, 2, 2);
    }
    z = RectangleF.FromLTRB(z.Left - 1, z.Top - 1, z.Right + e + 1, z.Bottom + e + 1);
    float gy = Ground();
    if (ShadowW > 0 && gy - y < 60 * u && gy >= y - 2 * u)
      z = RectangleF.Union(z, new RectangleF(-ShadowW * k - e, dark ? -4 * e : 0, ShadowW * 2 * k + 2 * e, gy - y +
          (dark ? 6 : 2) * e));
    back.x = x;
    back.y = y;
    back.box = z;
  }
  RectangleF Big(RectangleF q) { return new RectangleF(q.X * E0, q.Y * E0, q.Width * E0, q.Height * E0); }
  // its pixels keep their places on the floor when it moves
  public virtual bool Whole { get { return false; } }
  // half the width of its shadow on the floor
  public virtual float ShadowW { get { return 0; } }
  // the window it stands on; fell = it went over the edge (clawd_pet_ledge.cs)
  public IntPtr on;
  public bool fell;
  // the window goes there, with it
  public virtual void Ride(float dx, float dy, float was) {
    if (!free && (float.IsNaN(landY) || Math.Abs(landY - was) > 1.5f || Math.Abs(y - landY) > 2 * u)) return;
    x += dx;
    y += dy;
    landY += dy;
  }
  public virtual void Adrift() { on = IntPtr.Zero; }
  public virtual void Under(float top) { }
  public float landY = float.NaN;
  float Ground() { return float.IsNaN(landY) ? mon.ground : landY; }
  public Sheet Behind { get { return sb; } }
  public Sheet Before { get { return sf; } }
  // tests: without the shadow on the floor, which is a thing of its own
  public static bool Bare;
  // the shadow of something that is not here yet: it is the only thing you see, so it is deep and three rows high
  public bool dark;
  void Shadow(Graphics g) {
    if (Bare) return;
    float gy = Ground(), up = Math.Max(0, gy - Y0);
    if (ShadowW <= 0 || up > 60 * u || gy < Y0 - 2 * u) return;
    float q = 1 - up / (60 * u);
    int hw = Math.Max(2, (int)Math.Round(ShadowW * k / E0 * (0.5f + 0.5f * q))) * E0, x0 = (int)Math.Round(X0) - hw,
        y0 = (int)Math.Round(gy);
    g.SmoothingMode = SmoothingMode.None;
    if (dark) {
      for (int i = 0; i < 3; i++) {
        int inn = i == 0 ? 0 : i == 1 ? hw / 6 / E0 * E0 : hw / 2 / E0 * E0;
        Ink.R(g, Color.FromArgb(150, 0, 0, 0), x0 + inn, y0 - (i + 1) * E0, hw * 2 - 2 * inn, E0);
      }
      return;
    }
    Ink.R(g, Color.FromArgb((int)(70 * q), 0, 0, 0), x0 + 2 * E0, y0 - E0, hw * 2 - 4 * E0, E0);
    if (up > 2) Ink.R(g, Color.FromArgb((int)(40 * q), 0, 0, 0), x0, y0 - E0, hw * 2, E0);
  }
  public abstract void Paint();
  // its own clockwork: rotors, flames, ripples
  public virtual void Tick(float dt) { }
  // nobody on it: how it ends
  public virtual void Loose(float dt) { gone = true; }
  // everybody off
  public void Let() {
    if (free || gone) return;
    free = true;
    freeAge = 0;
    fixedSize = true;
    if (K.Hidden) gone = true;
  }
  public void End() {
    gone = true;
    back.life = -1;
    if (front != null) front.life = -1;
  }
  // a point on it (units, as modelled facing right) in the world
  public V At(float lx, float ly) { return At(lx, ly, 0); }
  public V At(float lx, float ly, float lz) {
    Kit.View(vm, k, Yaw, pitch, Tilt, px, py);
    V3 p = Kit.Map(vm, lx, ly, lz);
    return new V(x + p.x, y + p.y);
  }
  // puts a Clawd's feet on that point, leaning with it
  public V Feet(Buddy b, float lx, float ly, float lz) {
    V c = At(lx, ly, lz);
    double a = Tilt * Math.PI / 180;
    float up = 7.5f * b.u;
    return new V(c.x + up * (float)Math.Sin(a), c.y + up * (1 - (float)Math.Cos(a)));
  }
  public void Seat(Buddy b, float lx, float ly, float lean) { Seat(b, lx, ly, 0, lean); }
  public void Seat(Buddy b, float lx, float ly, float lz, float lean) {
    sx = lx;
    sy = ly;
    sz = lz;
    V c = Feet(b, lx, ly, lz);
    b.X = c.x;
    b.Y = c.y;
    float over = b.OverEdge();
    if (over != 0) {
      x -= over;
      b.X -= over;
    }
    b.P.lean = tilt * b.dir + lean;
    float up = 7.5f * b.u;
    if (b.surf == "wall" && !b.through && b.mon != K.MonAt(c.x, c.y - up)) {
      b.SetMon(K.MonAt(c.x, c.y - up));
      mon = b.mon;
    }
  }
  public void Puffs(int n, float spread) {
    K.At(b, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("dust", x + Rnd(-spread, spread) * u, y - Rnd(0, spread * 0.8) * u);
        f.px = e;
        f.vx = Rnd(-60, 60) * s;
        f.vy = Rnd(-50, 10) * s;
        f.drag = 3;
        f.life = Rnd(0.35, 0.65);
      }
    });
  }
}

partial class PetBrain {
  // things that hang on a body are moved right after the bodies
  public readonly List<Vehicle> late = new List<Vehicle>();
  void LateStep(float dt) {
    // the owner pushed the window he stands on over the edge of the screen: he stays, the window goes
    foreach (Buddy a in new Buddy[] { A, B })
      if (a.surf == "win" && a.X > a.mon.scr.Right + 3 * a.u && Touching(a.mon, 1, a.Y) == null || a.surf == "win"
          && a.X < a.mon.scr.Left - 3 * a.u && Touching(a.mon, -1, a.Y) == null) {
        bool mine = a.act != null && a.act.name.StartsWith("x.");
        if (mine) a.Abort();
        a.X = Cl(a.X, a.mon.Min, a.mon.Max);
        a.Fall("whoa!");
      }
    for (int i = late.Count - 1; i >= 0; i--) {
      Vehicle r = late[i];
      if (r.gone || !toys.Contains(r.back)) {
        late.RemoveAt(i);
        continue;
      }
      r.Frame(dt);
      if (r.gone) late.RemoveAt(i);
    }
  }
  // effects made here belong to that Clawd (its picture is big enough for them, and it has the right size)
  public void At(Buddy b, Action f) {
    Buddy w = cb;
    cb = b;
    try {
      f();
    } finally {
      cb = w;
    }
  }
}

partial class Buddy {
  // from here on a script moves him (X, Y = his feet), nothing pulls him down
  void Lift() {
    goalX = float.NaN;
    surf = "wall";
    winH = IntPtr.Zero;
    scripted = true;
    tumble = false;
    ball = rolling = false;
    VX = VY = 0;
    fallFrom = Y;
    airSince = Now;
  }
  // back on something solid: a window's top edge if h says so, else the floor
  bool Down1(IntPtr h, float kick) {
    tumble = false;
    P.tuck = 0;
    P.lean = 0;
    if (h != IntPtr.Zero) {
      if (!K.StandOn(this, h, X)) return false;
      q.v -= kick;
      hip.v -= kick * 7;
      landAt = Now;
      if (kick > 3) K.Dust(X, Y, (int)kick, s);
      return true;
    }
    if (mon != K.MonAt(X, Y - 6 * u)) SetMon(K.MonAt(X, Y - 6 * u));
    X = Cl(X, mon.Min, mon.Max);
    OnTheGround(kick);
    return true;
  }
  // an arc through the air to a point that may move
  IEnumerator Arc(Func<V> to, float apex, float T) {
    if (surf != "wall") Lift();
    float x0 = X, y0 = Y;
    double t0 = Now;
    while (true) {
      float k = (float)Math.Min(1, (Now - t0) / T);
      V p = to();
      float top = Math.Min(y0, p.y) - apex, a = y0 - top, b = p.y - top, m =
          (float)(Math.Sqrt(Math.Max(0.01, a)) / (Math.Sqrt(Math.Max(0.01, a)) + Math.Sqrt(Math.Max(0.01, b))));
      X = Lerp(x0, p.x, k);
      Y = k < m ? top + a * (1 - k / m) * (1 - k / m) : top + b * ((k - m) / (1 - m)) * ((k - m) / (1 - m));
      P.tuck = k > 0.2f && k < 0.75f ? 0.9f : 0;
      P.ly = k < m ? -0.4f : 0.6f;
      if (k >= 1) yield break;
      yield return null;
    }
  }
  IEnumerator Windup(float deep) {
    P.hip = 3 - 1.6f * deep;
    P.q = -0.17f * deep;
    P.a0 = P.a1 = -0.7f;
    P.f0 = P.f1 = -1.2f;
    yield return 0.1f + 0.1f * deep;
    P.hip = 3;
    P.q = 0;
    P.a0 = P.a1 = 1.9f;
    P.f0 = P.f1 = 0.8f;
    q.v += 4 + 3 * deep;
    K.Dust(X, Y, 3, s);
  }
  // into a ride: crouch, hop, sit. lx, ly = the seat
  IEnumerator HopIn(Vehicle r, float lx, float ly) {
    if (!OnSurf) yield break;
    dir = r.x >= X ? 1 : -1;
    P.turn = 40;
    P.ly = -0.4f;
    yield return Windup(0.8f);
    if (!OnSurf) yield break;
    Lift();
    yield return Arc(delegate { return r.Feet(this, lx, ly, 0); }, 5 * u, 0.42f);
    P.tuck = 0;
    P.a0 = P.a1 = 0.3f;
    P.f0 = P.f1 = 0;
    P.ly = 0;
    dir = r.dir;
    q.v -= 6;
  }
  // out of it, onto the spot's surface next to it
  IEnumerator HopOut(Vehicle r, Goal sp, float dx) {
    float x1 = X + dx, y1 = Y;
    IntPtr h = sp.h;
    if (sp.Win) {
      Plat p = K.FindPlat(h, X);
      float[] a = p == null ? null : K.SpanAt(p, X);
      if (a != null) x1 = Cl(x1, a[0] + 1, a[1] - 1);
      else h = IntPtr.Zero;
    } else x1 = Cl(x1, sp.m.Min, sp.m.Max);
    dir = x1 >= X ? 1 : -1;
    P.turn = 40;
    P.a0 = P.a1 = 1.8f;
    q.v += 5;
    sp.Fresh();
    yield return Arc(delegate { return new V(x1, sp.y); }, 6 * u, 0.4f);
    if (Down1(h, 5)) {
      r.sz = FORE;
      P.a0 = P.a1 = 0.8f;
      yield return 0.16f;
    }
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.ly = 0;
  }
  // sz of a ride while he walks about before it: all of it is behind him (-FORE: all of it is before him). Seat() makes it 0 again
  const float FORE = Vehicle.FORE;

  // somewhere else, not too near: the floor, a window's top edge, or the other monitor when that one stands right
  // next to this. need = how wide the place must be (in u)
  Goal FarSpot(float near, float need, double win, double other) {
    float d0 = near * s;
    if (!K.C.farScreens && Chance(other))
      foreach (int sd in Chance(0.5) ? new int[] { -1, 1 } : new int[] { 1, -1 }) {
        Mon o = K.Beside(mon, sd, mon.ground - 60 * u);
        if (o != null)
          return new Goal(K, o, Cl(sd < 0 ? o.Max - Rnd(80, 900) * s : o.Min + Rnd(80, 900) * s, o.Min +
              need * u / 2, o.Max - need * u / 2));
      }
    if (Chance(win) && K.C.climbWindows) {
      List<Goal> l = new List<Goal>();
      foreach (Plat p in K.plats) {
        if (p.mon != mon || Movie.Ours(p.w.h) || surf == "win" && p.w.h == winH) continue;
        foreach (float[] a in p.spans) {
          if (a[1] - a[0] < need * u) continue;
          float x = Rnd(a[0] + need * u / 2, a[1] - need * u / 2);
          if (Math.Abs(x - X) + Math.Abs(p.w.r.Top - Y) > d0 && p.w.r.Top > mon.scr.Top + 130 * u)
            l.Add(new Goal(K, p, x));
        }
      }
      if (l.Count > 0) return l[rnd.Next(l.Count)];
    }
    float lo = mon.Min + need * u / 2, hi = mon.Max - need * u / 2, sgn = X - lo > hi - X ? -1 : 1;
    if (Math.Abs(X - (lo + hi) / 2) < (hi - lo) * 0.2f && Chance(0.5)) sgn = -sgn;
    float room = sgn < 0 ? X - lo : hi - X;
    return new Goal(K, mon, Cl(X + sgn * Rnd(Math.Min(d0, room), Math.Max(d0, Math.Min(room, 1500 * s))), lo, hi));
  }
}
