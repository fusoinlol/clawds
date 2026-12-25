// Clawd the desktop pet: the body. One Buddy is one Clawd: where it is, what it stands on, and a small simulated rig.
// Nothing here is a canned picture. The body is a box that can turn (front, three-quarter, side, back), riding on springs
// over feet that are planted in the world: feet step when the body has moved on, hands hold real points on walls, edges
// and ropes, and jumps, throws and falls are ballistic. The behaviours (clawd_pet_acts.cs) only set targets (PetPose) and call
// the moves at the bottom of this file (Go, JumpTo, ClimbWall, Mantle, RopeUp, HopDown, Float...).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

struct V {
  public float x, y;
  public V(float a, float b) {
    x = a;
    y = b;
  }
  public static V operator +(V a, V b) { return new V(a.x + b.x, a.y + b.y); }
  public static V operator -(V a, V b) { return new V(a.x - b.x, a.y - b.y); }
  public static V operator *(V a, float k) { return new V(a.x * k, a.y * k); }
  public float Len { get { return (float)Math.Sqrt(x * x + y * y); } }
}
// implicit spring: never blows up, whatever the frame time
class Spring {
  public float x, v;
  public Spring(float a) { x = a; }
  public void Snap(float a) {
    x = a;
    v = 0;
  }
  public float To(float goal, float hz, float z, float dt) {
    float w = 6.2832f * hz, f = 1 + 2 * dt * z * w, h = dt * w * w, d = 1 / (f + dt * h), nx =
        (f * x + dt * v + dt * h * goal) * d;
    v = (v + h * (goal - x)) * d;
    x = nx;
    return x;
  }
}
class Spring2 {
  public Spring a = new Spring(0), b = new Spring(0);
  public V P { get { return new V(a.x, b.x); } }
  public void To(V g, float hz, float z, float dt) {
    a.To(g.x, hz, z, dt);
    b.To(g.y, hz, z, dt);
  }
  public void Snap(V g) {
    a.Snap(g.x);
    b.Snap(g.y);
  }
}

// a behaviour is a C# iterator: "yield return null" = next frame, a number = wait that many seconds, another iterator = do that first
class Co {
  readonly Stack<IEnumerator> st = new Stack<IEnumerator>();
  double wait;
  int ver;
  public bool On { get { return st.Count > 0; } }
  public void Start(IEnumerator e) {
    Stop();
    st.Push(e);
  }
  public void Stop() {
    ver++;
    wait = 0;
    Drop(0);
  }
  // something small on top of what is running (a click, a word in between): the rest waits underneath and goes on afterwards
  public int Depth { get { return st.Count; } }
  public double Left(double t) { return Math.Max(0, wait - t); }
  public void Drop(int depth) {
    while (st.Count > depth) {
      IDisposable d = st.Pop() as IDisposable;
      if (d != null) d.Dispose();
    }
  }
  public void Push(IEnumerator e) {
    ver++;
    wait = 0;
    st.Push(e);
  }
  public void Wait(double until) { wait = until; }
  public bool Step(double t) {
    int my = ver, guard = 0;
    while (st.Count > 0 && guard++ < 60) {
      if (t < wait) return true;
      wait = 0;
      // it started something else meanwhile
      IEnumerator top = st.Peek();
      bool more = top.MoveNext();
      if (my != ver) return st.Count > 0;
      if (!more) {
        st.Pop();
        IDisposable d = top as IDisposable;
        if (d != null) d.Dispose();
        continue;
      }
      object o = top.Current;
      if (o is IEnumerator) {
        st.Push((IEnumerator)o);
        continue;
      }
      if (o is float) wait = t + (float)o;
      else if (o is double) wait = t + (double)o;
      else if (o is int) wait = t + (int)o;
      return true;
    }
    return st.Count > 0;
  }
}

// what the behaviour wants the body to look like (targets: the springs get it there)
class PetPose {
  // degrees turned toward dir (0 = to us, 48 = walking, 80 = side, 180 = back), hips height, lean, squash...
  public float turn, hip, lean, q, sit, dangle, loaf, dy, bx, splay, tuck, kick;
  // arms: a0 = back arm, a1 = front arm (-1 down, 0 rest, 2.4 straight up), f = swung forward; look -1..1; lid 0..1
  public float a0, a1, f0, f1, lx, ly, lid;
  // hands holding a point in the world (0 = back, 1 = front); front = draw the arms over the body
  public PointF w0, w1;
  public bool on0, on1, front, armsUp;
  public string eyes, mouth, h0, h1, over, prop;
  public bool blush, sweat, puff, dizzy, cap;
  public float amt, propA;
  // the end of a string or fishing line and what hangs on it
  public float hz;
  public PointF line;
  public string lineItem, flagCol;
  public void Reset() {
    turn = 0;
    hip = 3;
    lean = q = sit = dangle = loaf = dy = bx = splay = tuck = kick = a0 = a1 = f0 = f1 = lx = ly = lid = amt =
        propA = 0;
    on0 = on1 = front = armsUp = false;
    eyes = mouth = h0 = h1 = over = prop = null;
    blush = sweat = puff = dizzy = cap = false;
    hz = 5;
    line = PointF.Empty;
    lineItem = flagCol = null;
  }
  public PetPose() { Reset(); }
  public PetPose Clone() { return (PetPose)MemberwiseClone(); }
  // everything, one by one: a new one above has to stand here too
  public void From(PetPose o) {
    turn = o.turn;
    hip = o.hip;
    lean = o.lean;
    q = o.q;
    sit = o.sit;
    dangle = o.dangle;
    loaf = o.loaf;
    dy = o.dy;
    bx = o.bx;
    splay = o.splay;
    tuck = o.tuck;
    kick = o.kick;
    a0 = o.a0;
    a1 = o.a1;
    f0 = o.f0;
    f1 = o.f1;
    lx = o.lx;
    ly = o.ly;
    lid = o.lid;
    w0 = o.w0;
    w1 = o.w1;
    on0 = o.on0;
    on1 = o.on1;
    front = o.front;
    armsUp = o.armsUp;
    eyes = o.eyes;
    mouth = o.mouth;
    h0 = o.h0;
    h1 = o.h1;
    over = o.over;
    prop = o.prop;
    blush = o.blush;
    sweat = o.sweat;
    puff = o.puff;
    dizzy = o.dizzy;
    cap = o.cap;
    amt = o.amt;
    propA = o.propA;
    hz = o.hz;
    line = o.line;
    lineItem = o.lineItem;
    flagCol = o.flagCol;
  }
  // lets go of everything that belongs to a movement; how he sits and what he holds stays
  public void Soft() {
    hip = 3;
    lean = q = bx = splay = tuck = lx = ly = lid = 0;
    if (h0 == null && h1 == null && over == null && prop == null && !on0 && !on1) a0 = a1 = f0 = f1 = 0;
    eyes = mouth = null;
    blush = sweat = puff = dizzy = armsUp = false;
    hz = 5;
    if (turn > 60) turn = 20;
  }
}

// hooked: it runs from the hook to the upper paw (up), to a, and hangs loose from there
class Rope {
  public V[] p, o;
  public float seg;
  public bool on;
  public V a, b;
  public bool pinB;
  public float reel = 1;
  public bool hooked, line, cable;
  public V hook, up;
  public IntPtr win;
  public float ox, len0;
  public bool set, pinA, head;
  public double loose = -1;
}

partial class Buddy {
  public readonly PetBrain K;
  public int id;
  public readonly Random rnd;
  public Mon mon;
  public float u, s;
  public string face = "tall", hat;
  public double hatUntil = 1e18;
  // where it is: X, Y = the spot under its feet
  // ground | win | air | held | wall | inside | none
  public float X, Y, VX, VY;
  public int dir = 1;
  public string surf = "none";
  public IntPtr winH;
  public RectangleF winR;
  public float spanL, spanR;
  double winMovedAt = -9;
  public readonly PetPose P = new PetPose();
  public float roll = float.NaN, tap;
  readonly Spring yaw = new Spring(0), hip = new Spring(3), q = new Spring(0), rot = new Spring(0), ex =
      new Spring(0), ey = new Spring(0), bx = new Spring(0), flop = new Spring(1), sitS = new Spring(0), dyS =
      new Spring(0);
  public float av;
  public bool tumble, chute, scripted;
  float loose, phase;
  V hipPt, hipPrev, hipVel, accel;
  bool hipInit;
  float sX = 1, sY = 1;
  public double landAt = -9;
  public float fallFrom, impact;
  public double airSince;
  // walking
  public float goalX = float.NaN, goalV, goalA;
  float stride = 8, swFrac = 0.42f, bobAmp = 0.45f, liftH = 1.3f;
  public string gait = "walk";
  public readonly Rope rope = new Rope();
  // blinking
  double blinkAt, nextBlink;
  public double petUntil, petStart, shadesUntil = -1;

  public Buddy(PetBrain k, int id, int seed) {
    K = k;
    this.id = id;
    rnd = new Random(seed);
    mon = k.H;
    mu = u = mon.u;
    s = u / 3f;
  }
  // its size follows over a moment (Sub)
  public void SetMon(Mon m) {
    if (m == mon) return;
    bool same = mon != null && mon.u == m.u;
    mon = m;
    K.LeaveFx(this, m);
    if (!same) Log("monitor " + m.id);
  }
  public float Rnd(double a, double b) { return (float)(a + rnd.NextDouble() * (b - a)); }
  public bool Chance(double p) { return rnd.NextDouble() < p; }
  public string Pick(params string[] a) { return a[rnd.Next(a.Length)]; }
  static float Cl(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
  static float Lerp(float a, float b, float k) { return a + (b - a) * k; }
  public static float Ease(float k) {
    k = Cl(k, 0, 1);
    return k * k * (3 - 2 * k);
  }
  static float Rad(float d) { return d * 0.0174533f; }
  // gravity, pixels per second squared
  public static float G(float s) { return 1000 * s; }

  public bool OnSurf { get { return surf == "ground" || surf == "win"; } }
  public bool Out { get { return surf != "none"; } }
  public float FeetY() { return Y - (dyS.x + gaitUp + Math.Max(0, hip.x - LEG)) * u; }
  public V Centre { get { return hipPt + Rot(new V(0, -4.5f * sY * u), rot.x); } }
  public V Head { get { return hipPt + Rot(new V(0, -9 * sY * u), rot.x); } }
  public float RotDeg { get { return rot.x; } }
  static V Rot(V a, float deg) {
    float r = Rad(deg), c = (float)Math.Cos(r), n = (float)Math.Sin(r);
    return new V(a.x * c - a.y * n, a.x * n + a.y * c);
  }
  // a point on the body (Clawd pixels from the hips) in the world
  V L(float x, float y) { return hipPt + Rot(new V(x * sX * u, y * sY * u), rot.x); }
  public V OnBody(float x, float y) { return L(x * dir, y); }
  float Cos { get { return (float)Math.Cos(Rad(yaw.x)); } }
  float Sin { get { return (float)Math.Sin(Rad(yaw.x)); } }
  public void PlaceAt(float x, float y, string sf) {
    X = x;
    Y = y;
    surf = sf;
    VX = VY = 0;
    hipInit = false;
    hipPt = new V(x, y - 3 * u);
    rot.Snap(0);
    tumble = false;
    av = 0;
    hip.Snap(3);
    q.Snap(0);
    bx.Snap(0);
    dyS.Snap(0);
    yaw.Snap(P.turn * dir);
    LimbsAt(sf == "air" || sf == "held" || sf == "none");
  }

  // ---------- one frame of the body ----------
  public void Body(float dt) {
    if (dt <= 0) return;
    int n = dt > 0.02f ? (int)Math.Ceiling(dt / 0.0167f) : 1;
    float h = dt / n;
    for (int i = 0; i < n; i++) Sub(h);
    // blinking: lids close and open over a few frames
    double t = K.tNow;
    if (nextBlink == 0) nextBlink = t + Rnd(1, 4);
    if (t > nextBlink) {
      blinkAt = t;
      nextBlink = t + (Chance(0.15) ? 0.28 : Rnd(2.2, 6));
    }
  }
  float BlinkLid() {
    double e = K.tNow - blinkAt;
    if (e < 0 || e > 0.17) return 0;
    return e < 0.05 ? (float)(e / 0.05) : e < 0.09 ? 1 : (float)(1 - (e - 0.09) / 0.08);
  }

  void Sub(float dt) {
    bool air = surf == "air" || surf == "held" || surf == "wall";
    SizeStep(dt);
    // turning: a real turn through the front, not a mirror flip
    yaw.To(P.turn * dir, Math.Abs(P.turn) > 100 ? 2.6f : 4.2f, 0.9f, dt);
    flop.To(dir, 3.2f, 0.62f, dt);
    float hz = P.hz;
    bool resting = OnSurf && !Moving;
    float hipGoal = P.loaf > 0 ? Lerp(P.hip, 0, P.loaf) : P.dangle > 0 ? Lerp(P.hip, 0, P.dangle)
        : Lerp(P.hip, 1.05f, P.sit);
    // standing tall is done with the body, the legs do not get longer
    float qGoal = P.q;
    if (hipGoal > LEG) {
      qGoal += (hipGoal - LEG) * 0.13f;
      hipGoal = LEG;
    }
    // breathing
    if (!Moving && !air) qGoal += 0.013f * (float)Math.Sin(K.tNow * (P.loaf > 0.5f ? 1.5 : 2.3) + id * 2);
    // running: down, squash, off again, with all four at once
    float up = 0;
    if (Gallop) {
      float r = Frac(phase);
      if (r < TOUCH) {
        float k = (float)Math.Sin(r / TOUCH * Math.PI);
        hipGoal -= bobAmp * k;
        qGoal -= 0.11f * k;
      } else {
        float k = (r - TOUCH) / (1 - TOUCH);
        up = liftH * (float)Math.Sin(k * Math.PI);
        qGoal += 0.07f * (1 - k);
      }
    }   // walking: lowest when both pairs are down, highest over the standing pair
    else if (Moving) {
      float c = (float)Math.Cos((phase * 2 + 0.15f) * Math.PI * 2);
      hipGoal -= bobAmp * (0.5f + 0.5f * c);
      qGoal += -c * bobAmp * 0.05f;
    }
    gaitUp += (up - gaitUp) * Math.Min(1, dt * 50);
    if (gaitUp < 0.01f) gaitUp = 0;
    hip.To(hipGoal, Moving ? 11 : hz, 0.72f, dt);
    if (hip.x < 0) {
      hip.x = 0;
      if (hip.v < 0) hip.v = 0;
    }
    Deform(dt);
    if (air && !scripted && !ball) qGoal += Cl(Math.Abs(VY) / (1000 * s), 0, 0.16f);
    q.To(qGoal, 3.7f, 0.33f, dt);
    q.x = Cl(q.x, -0.5f, 0.42f);
    // the music (clawd_pet_bounce.cs)
    sY = 1 + q.x;
    sX = 1 / (float)Math.Sqrt(Math.Max(0.4f, sY));
    if (squash > 0) {
      sY *= 1 - 0.085f * squash;
      sX *= 1 + 0.06f * squash;
    }
    // Peepers' body is exactly one of his own drawn pixels taller than Squinty's, however he is squashed or stretched
    // (the legs are not); everything on him hangs on sY
    if (who == 1) sY += e / (9 * u);
    bx.To(P.bx, 4, 0.7f, dt);
    dyS.To(P.dy, 16, 0.9f, dt);
    sitS.To(P.sit, 4, 0.9f, dt);
    ex.To(Cl(P.lx, -1, 1), 9, 0.85f, dt);
    ey.To(Cl(P.ly, -1, 1), 9, 0.85f, dt);
    // rotation: a lean on springs, or free spinning after a throw
    if (tumble) {
      if (ball && hitK >= 0 && hitW > 0) rot.x = hitR + hitT * hitW * Ease(hitK / 0.35f);
      else rot.x += av * dt;
      rot.v = av;
      av *= 1 - 0.25f * dt;
      if (ball) Refit();
    }
    // lying on its back or side
    else if (!float.IsNaN(roll)) rot.To(roll, 3.2f, 0.6f, dt);
    else {
      float lean = P.lean * dir + mvTilt;
      if (Moving) lean += Cl(VX / s * 0.045f + accLean, -11, 11);
      else lean += accLean * 0.6f;
      float near = (float)Math.Round(rot.x / 360) * 360;
      if (near != 0 && Math.Abs(rot.x - near) < 1) {
        rot.x -= near;
        near = 0;
      }
      rot.To(near + lean, air ? 2.6f : 3.6f, 0.62f, dt);
    }
    loose += ((air || P.over == "#loose" ? 1 : tumble || Math.Abs(Wrap(rot.x)) > 35 ? 1 : 0) - loose) * Math.Min(1,
        dt * 16);
    // the hips: over the feet on the ground, hung from the centre in the air or while rolling about
    V g0 = new V(X + bx.x * u, FeetY() - HipH * u);
    if (loose > 0.01f) {
      float ch = air ? 7.5f : LooseH(rot.x);
      V c = new V(X + bx.x * u, FeetY() - ch * u);
      V hp = c + Rot(new V(0, 4.5f * sY * u), rot.x);
      if (!air && Math.Abs(Wrap(rot.x)) < 35) hp = new V(hp.x, Lerp(hp.y, g0.y, 1 - Math.Abs(Wrap(rot.x)) / 35));
      hipPt = g0 + (hp - g0) * Cl(loose, 0, 1);
    } else hipPt = g0;
    if (settle > 0) Settling(dt);
    if (!hipInit) {
      hipPrev = hipPt;
      hipVel = accel = new V(0, 0);
      hipInit = true;
    }
    V vel = (hipPt - hipPrev) * (1 / dt), ac = (vel - hipVel) * (1 / dt);
    hipPrev = hipPt;
    hipVel = vel;
    float lim = 9000 * s;
    ac = new V(Cl(ac.x, -lim, lim), Cl(ac.y, -lim, lim));
    accel = accel + (ac - accel) * Math.Min(1, dt * 30);
    Feet(dt, air);
    Hands(dt);
    RopeGuard(dt);
    if (rope.on) {
      if (rope.loose >= 0) RopeFree(dt);
      else RopeStep(dt);
    }
  }
  public static float Wrap(float d) {
    d %= 360;
    if (d > 180) d -= 360;
    if (d < -180) d += 360;
    return d;
  }
  float HalfW { get { return 7 * Math.Abs(Cos) + 4 * Math.Abs(Sin); } }
  float LooseH(float deg) {
    float r = Rad(deg), c = (float)Math.Cos(r), n = Math.Abs((float)Math.Sin(r));
    return 4.5f * Math.Abs(c) * sY + HalfW * n * sX + (c > 0 ? HipH * c * c * (1 - n) : 0);
  }
  float accLean;

  public bool Moving { get { return OnSurf && Math.Abs(VX) > 5 * s && !scripted; } }

  // ---------- the ground under it, gravity, being held ----------
  public void Physics(float dt) {
    double t = K.tNow;
    if (lateAt > 0 && !LateFall(t)) { return; }
    if (surf == "win" || (surf == "wall" && winH != IntPtr.Zero)) {
      RectangleF r;
      bool gone;
      // the open toy bar: floor that has come up (clawd_pet_toytop.cs)
      if (winH == Movie.LEDGE) {
        if (!losing) Mv.Ride(this, dt);
      } else if (winH == BoxWorld.BAR) RideToys(dt);
      // he has noticed that it is gone and is about to jump: for this moment he stands where he was (clawd_pet_perch.cs)
      else if (losing) {
      } else if (!K.W.WinRect(winH, out r, out gone) || gone) {
        if (surf == "win" && Trusts(out r)) RideBar(r, dt);
        else if (surf == "win") K.Lose(this, "gone", null);
        else if (!HoldBlind(dt)) Fall("aah!");
      } else if (BarEye.IsBar(winH)) {
        unseenAt = -1;
        RideBar(r, dt);
      } else {
        float dx = r.Left - winR.Left, dy = r.Top - winR.Top;
        bool same = Math.Abs(r.Width - winR.Width) < 1.5f && Math.Abs(r.Height - winR.Height) < 1.5f;
        if ((surf == "win" && !scripted || Holding) && Jumped(dx, dy, same)) {
          if (Holding) Fall("whoa!");
          else K.Lose(this, "went somewhere else at once", null);
          return;
        }
        // only its left side is pulled, however slowly: he stays where he is
        if (!same && Math.Abs(r.Right - winR.Right) < 1.5f || dx != 0 && Math.Abs(r.Width - winR.Width) > 0.5f
            && Math.Abs(r.Right - winR.Right) < 0.5f) {
          spanL += dx;
          dx = 0;
        }
        Pulls(dx, dy);
        if (dx != 0) Carry(dx);
        if (Holding) {
          HoldStep(r, dt);
          return;
        }
        // the window is moving: it rides along, leaning against the pull, and lets go if it gets too wild
        if (Math.Abs(dx) > 0.5f || Math.Abs(dy) > 0.5f) {
          Shift(dx, dy);
          spanL += dx;
          spanR += dx;
          winR = r;
          winMovedAt = t;
          accLean = Cl(accLean - dx * 0.8f / s, -16, 16);
          if (Math.Abs(dx) > 8) flail = 0.6f;
          // half way up its side he cannot hold on that well
          if (surf == "wall" && pull > SWINGS) {
            VX = Cl(dragX * 0.35f, -500 * s, 500 * s);
            Fall("whoa!");
          } else if (surf == "win" && K.LifeOn && rush > 60) K.Life.Bump("rides", dt);
        } else winR = r;
        if (surf == "wall" && Y > mon.ground + 2) {
          Y = mon.ground - 1;
          Fall("oof!");
        }
        if (surf == "win") {
          if (!scripted) Y = r.Top;
          if (!Riding(r, dt)) return;
        }
      }
    }
    flail = Math.Max(0, flail - dt * 1.6f);
    float leanGoal = 0;
    if (OnSurf && !scripted) {
      if (surf == "ground") Y = mon.ground;
      float before = VX;
      if (rolling) Roll(dt);
      else Walk(dt);
      float a = (VX - before) / dt;
      leanGoal = Cl(a / s * 0.012f, -8, 8);
    }
    accLean += (leanGoal - accLean) * Math.Min(1, dt * 9);
    if (surf == "air" && ball) {
      Ball(dt);
      return;
    }
    if (surf == "air" && !scripted) {
      // he hangs from one paw, so that side is up
      if (chute) {
        float sway = (float)Math.Sin((t - airSince) * 2.3);
        VY += (78 * s + 0.085f * Math.Max(0, K.SurfaceUnder(this) - Y) - VY) * Math.Min(1, dt * 3.2f);
        VX += (sway * 46 * s + chuteX - VX) * Math.Min(1, dt * 2.4f);
        P.lean = -9 - sway * 7 * dir;
      } else
        VY = Math.Min(VY + G(s) * dt * (longFall ? 1 + Cl((Y - fallFrom) / (110 * s), 0, 4) : 1), longFall ? 3200 * s
            : 1500 * s);
      float ny = Y + VY * dt, nx = X + VX * dt;
      float lo = mon.work.Left + 7 * u, hi = mon.work.Right - 7 * u;
      if (nx < lo) {
        nx = lo;
        if (VX < -260 * s) {
          K.Thud(this);
          av *= -0.5f;
        }
        VX = Math.Abs(VX) * 0.42f;
      }
      if (nx > hi) {
        nx = hi;
        if (VX > 260 * s) {
          K.Thud(this);
          av *= -0.5f;
        }
        VX = -Math.Abs(VX) * 0.42f;
      }
      if (ny - 13 * u < mon.scr.Top && VY < 0) {
        VY *= -0.25f;
        ny = Math.Max(ny, mon.scr.Top + 13 * u);
      }
      BarPush(ref nx, ref ny, dt);
      ToyPush(ref nx, ref ny, dt);
      if (longFall && !chute) PartAir(ref nx, ny, dt);
      // a cat turns itself the right way up if there's time
      if (tumble && VY > 0) {
        float left = TimeToLand(ny);
        if (left < 0.42f && left > 0.02f && !flat) {
          float w = Wrap(rot.x);
          av += (-w / Math.Max(0.12f, left) - av) * Math.Min(1, dt * 14);
        }
      }
      if (VY > 0) {
        float land = mon.ground;
        Plat lp = null;
        float[] lsp = null;
        foreach (Plat p in K.plats) {
          float top = p.w.r.Top;
          if (p.w.h == skipH && t - skipAt < 1.3) continue;
          if (top >= Y - 1 && top <= ny && top < land) {
            float[] sp = K.SpanAt(p, nx);
            if (sp != null) {
              land = top;
              lp = p;
              lsp = sp;
            }
          }
        }
        if (ny >= land) {
          X = nx;
          Y = land;
          Landed(lp, lsp, land);
          return;
        }
      }
      X = nx;
      Y = ny;
    }
    if (surf == "held") Held(dt);
  }
  float TimeToLand(float y) {
    float land = mon.ground;
    foreach (Plat p in K.plats) {
      float top = p.w.r.Top;
      if (top >= y && top < land && K.SpanAt(p, X) != null) land = top;
    }
    float d = Math.Max(0, land - y), g = G(s);
    return (float)((-VY + Math.Sqrt(VY * VY + 2 * g * d)) / g);
  }
  public void Shift(float dx, float dy) {
    X += dx;
    Y += dy;
    hipPrev = new V(hipPrev.x + dx, hipPrev.y + dy);
    for (int i = 0; i < 4; i++) {
      footW[i] += dx;
      stepX[i] += dx;
    }
    if (!float.IsNaN(goalX)) goalX += dx;
  }
  public bool longFall;
  public IntPtr skipH;
  public double skipAt = -99;
  public float chuteX;
  public bool flat;

  void Landed(Plat lp, float[] sp, float y) {
    longFall = false;
    impact = VY;
    float fell = y - fallFrom;
    landAt = K.tNow;
    chute = false;
    q.v -= Cl(impact / s * 0.021f, 2, 15);
    hip.v -= Cl(impact / s * 0.13f, 10, 85);
    K.Dust(X, Y, impact > 500 * s ? 8 : impact > 260 * s ? 5 : 3, s);
    if (lp != null) {
      surf = "win";
      winH = lp.w.h;
      winR = lp.w.r;
      spanL = sp[0];
      spanR = sp[1];
      BarStart();
      if (lp.w.bar && stayUntil < Now + 5) {
        stayAt = null;
        stayUntil = Now + Rnd(50, 150);
      }
      bool toys = Movie.Ours(lp.w.h);
      Log(lp.w.bar ? "land on bar" : toys ? "land on toy bar" : "land on window");
      if (K.LifeOn && !toys) K.Life.Bump("perches", 1);
    } else {
      surf = "ground";
      winH = IntPtr.Zero;
      Log("land ground");
    }
    float w = Math.Abs(Wrap(rot.x));
    landedHard = impact > 780 * s || (tumble && w > 50);
    landedFell = fell;
    VY = 0;
    float vx0 = VX;
    VX *= landedHard ? 0.55f : 0.25f;
    if (tumble && w <= 50) {
      tumble = false;
      rot.v = av;
    }
    goalX = float.NaN;
    justLanded = true;
    landVX = vx0;
  }
  public bool justLanded, landedHard;
  public float landedFell, landVX;
  public void Fall(string say) {
    if (surf != "win" && surf != "wall" || TooSoon(say)) return;
    losing = false;
    longFall = true;
    ball = rolling = false;
    surf = "air";
    clutch = null;
    P.on0 = P.on1 = false;
    VY = -70 * s;
    fallFrom = Y;
    airSince = K.tNow;
    skipH = winH;
    skipAt = K.tNow;
    winH = IntPtr.Zero;
    scripted = false;
    RopeLet(false);
    goalX = float.NaN;
    K.falls++;
    Log("fall");
    K.OnFall(this, say);
  }

  // hanging from the mouse by one stub: a real pendulum. The arm is short, so all of him hangs right under the hand, a little askew
  float swA, swV;
  V holdPrev, holdVel;
  bool holdInit;
  public float shaken;
  public double heldAt;
  const float ASKEW = -20;
  public void GrabBy() {
    surf = "held";
    handed = false;
    clutch = null;
    winH = IntPtr.Zero;
    scripted = false;
    RopeLet(false);
    chute = false;
    tumble = false;
    flat = false;
    ball = rolling = false;
    longFall = false;
    hvN = 0;
    holdUntil = 0;
    holdIn = 0.16f;
    goalX = float.NaN;
    holdInit = false;
    heldAt = K.tNow;
    V c = Centre;
    swA = (float)Math.Atan2(c.x - K.cur.X, Math.Max(4 * u, c.y - K.cur.Y));
    swV = 0;
    shaken = 0;
  }
  void Held(float dt) {
    Mon hm = K.MonAt(K.cur.X, K.cur.Y);
    if (hm != mon) SetMon(hm);
    HandTrack();
    V piv = new V(K.cur.X, K.cur.Y);
    if (!holdInit) {
      holdPrev = piv;
      holdVel = new V(0, 0);
      holdInit = true;
    }
    V v = (piv - holdPrev) * (1 / dt), a = (v - holdVel) * (1 / Math.Max(dt, 0.004f));
    holdPrev = piv;
    holdVel = holdVel + (v - holdVel) * Math.Min(1, dt * 28);
    a = new V(Cl(a.x, -14000, 14000), Cl(a.y, -14000, 14000));
    float Len = 11.5f * u, g = G(s) * 1.25f;
    int n = 3;
    float h = dt / n;
    for (int i = 0; i < n; i++) {
      float acc = -(g +
          a.y * 0.25f) / Len * (float)Math.Sin(swA) - a.x * 0.42f / Len * (float)Math.Cos(swA) - swV * 2.0f;
      swV = Cl(swV + acc * h, -26, 26);
      swA += swV * h;
    }
    if (swA > Math.PI) swA -= 6.2832f;
    if (swA < -Math.PI) swA += 6.2832f;
    shaken = Math.Max(0, shaken + (Math.Abs(swV) > 9 ? dt * 1.4f : -dt * 0.5f));
    rot.x = ASKEW - swA * 57.3f * 0.85f;
    rot.v = -swV * 57.3f * 0.85f;
    dir = 1;
    V pw = PawUp;
    piv = new V(K.cur.X, K.cur.Y);
    float k = Ease((float)(K.tNow - heldAt) / holdIn);
    V c = piv - Rot(new V(pw.x * u, (pw.y + 4.5f * sY) * u), rot.x), now = new V(X, Y - 7.5f * u);
    c = now + (c - now) * k;
    VX = holdVel.x;
    VY = holdVel.y;
    X = c.x;
    Y = c.y + 7.5f * u;
    flail = Math.Max(flail, Cl(Math.Abs(swV) * 0.08f - 0.1f, 0, 1));
    P.a1 = 2.4f;
    P.on1 = false;
    armH[1].Snap(Lerp(armH[1].x, 9 * sY + 0.5f, k));
    if (!K.W.LeftDown() && K.tNow >= holdUntil) LetGo();
  }
  void LetGo() {
    V v = Flick(), w = v + new V((float)Math.Cos(swA) * swV, -(float)Math.Sin(swA) * swV) * (11.5f * u * 0.5f);
    float sp = w.Len;
    if (sp < 1300 && K.Box.CanCatch(this)) return;
    if (K.TrySetDown(this, v, ref w)) return;
    P.on1 = false;
    P.a1 = 0;
    StartBall(w.x, w.y, Cl(-swV * 57.3f * 0.5f + SpinFor(w.x) * 0.55f, -1500, 1500));
    Log("let go " + (int)sp);
    K.OnThrown(this, sp);
  }
  public float throwX, throwSp;
  public void Jolt(float squash, float rise) {
    q.v += squash;
    hip.v += rise;
  }
  public void Spin(float deg) {
    tumble = true;
    av = deg;
  }

  // ---------- walking ----------
  public void SetGait(string g) {
    gait = g;
    float m = K.Pace(this);
    switch (g) {
      case "sneak":
        goalV = 24;
        goalA = 140;
        stride = 4.6f;
        swFrac = 0.4f;
        bobAmp = 0.12f;
        liftH = 0.8f;
        break;
      case "trot":
        goalV = 84;
        goalA = 330;
        stride = 8;
        swFrac = 0.5f;
        bobAmp = 0.8f;
        liftH = 1.3f;
        break;
      // these two hop: liftH is how high
      case "run":
        goalV = 150;
        goalA = 620;
        stride = 14;
        bobAmp = 1.0f;
        liftH = 1.6f;
        break;
      case "dash":
        goalV = 290;
        goalA = 1300;
        stride = 24;
        bobAmp = 1.1f;
        liftH = 1.7f;
        break;
      default:
        gait = "walk";
        goalV = 44;
        goalA = 190;
        stride = 5.2f;
        swFrac = 0.46f;
        bobAmp = 0.35f;
        liftH = 1.1f;
        break;
    }
    goalV *= s * (g == "walk" || g == "trot" ? m : 1);
    goalA *= s;
  }
  // Beside: next to the open bar of the toy box he stays next to it
  float Slo { get { return surf == "win" ? spanL : K.Box.Beside(this, -1, mon.Min); } }
  float Shi { get { return surf == "win" ? spanR : K.Box.Beside(this, 1, mon.Max); } }
  public float SurfMin() { return Slo; }
  public float SurfMax() { return Shi; }
  void Walk(float dt) {
    if (float.IsNaN(goalX)) Stray();
    if (float.IsNaN(goalX)) {
      float dec = (Math.Abs(VX) > 200 * s ? 900 : 480) * s * dt;
      VX = Math.Abs(VX) <= dec ? 0 : VX - Math.Sign(VX) * dec;
      if (VX != 0) {
        float x0 = X;
        X += VX * dt;
        EdgeStop(x0);
      }
      return;
    }
    // the window went off or got narrower while he was on his way: he does not walk on the spot at its end
    if (surf == "win" && !freeX && !Atop) goalX = Cl(goalX, Slo, Shi);
    float d = goalX - X;
    int sg = Math.Sign(d);
    if (Math.Abs(d) < 0.9f && Math.Abs(VX) < 30 * s) {
      X = (float)Math.Round(goalX);
      VX = 0;
      goalX = float.NaN;
      return;
    }
    float want = sg * Math.Min(goalV, (float)Math.Sqrt(2 * goalA * 0.7f * Math.Abs(d)) + 4 * s);
    if (!backwards && sg != dir && Math.Abs(d) > 1.5f) {
      if (Math.Abs(VX) < 16 * s) dir = sg;
      want = 0;
    }
    if (!backwards && Math.Abs(yaw.x - P.turn * dir) > 42 && Math.Abs(P.turn) > 20) want *= 0.12f;
    // the other one is right in front of him, or he is just passing him
    if (K.Behind(this, sg)) want *= 0.06f;
    else if ((gait == "walk" || gait == "sneak") && K.Through(this)) want *= gait == "walk" ? 1.8f : 2.6f;
    float step = goalA * (Math.Abs(want) < Math.Abs(VX) ? 1.6f : 1) * dt;
    VX += Cl(want - VX, -step, step);
    float x1 = X;
    X += VX * dt;
    if (Math.Abs(goalX - X) < 0.9f || (goalX - X) * d < 0) {
      if (Math.Abs(VX) < 60 * s) {
        X = (float)Math.Round(goalX);
        VX = 0;
        goalX = float.NaN;
      }
    }
    EdgeStop(x1);
  }
  // he may have to walk in there first: until then the edges of the screen count
  bool onStage;
  public void Stage(Mon m) {
    if (m.Small && !mon.Small) onStage = false;
    mon = m;
  }
  // the end of where he may stand. Somebody who is beyond it already (a trip between the screens broken off by a
  // hand, a throw into the corner) is not set back in one picture: he goes no further, and walks in (Stray)
  void EdgeStop(float x0) {
    if (freeX) return;
    float a, b;
    Ends(out a, out b);
    if (X < a) {
      X = Math.Min(a, Math.Max(X, x0));
      if (VX < 0) VX = 0;
    }
    if (X > b) {
      X = Math.Max(b, Math.Min(X, x0));
      if (VX > 0) VX = 0;
    }
  }
  void Stray() {
    if (freeX || surf != "ground" || scripted) return;
    float a, b;
    Ends(out a, out b);
    if (X >= a - 1 && X <= b + 1) return;
    goalX = X < a ? a + u : b - u;
    goalV = 95 * s;
    goalA = 420 * s;
    gait = "walk";
    if (P.sit < 0.2f && P.loaf < 0.2f && Math.Abs(P.turn) < 20) P.turn = 48;
  }
  public void BackInside() {
    if (surf == "ground") {
      float c = Cl(X, mon.Min, mon.Max);
      if (Math.Abs(c - X) <= 3 * u) X = c;
    }
  }
  void Ends(out float a, out float b) {
    a = Slo;
    b = Shi;
    if (mon.Small && surf != "win" && !onStage) {
      if (X >= a && X <= b) onStage = true;
      else {
        a = Math.Min(a, mon.All.Min);
        b = Math.Max(b, mon.All.Max);
      }
    }
    a -= 3 * u;
    b += 3 * u;
  }
  public bool backwards, freeX;
  public void Log(string m) { K.Log((id == 1 ? "" : "B ") + m); }

  // ================= moves: the building blocks of every behaviour =================
  // each one leaves the pose ready for whatever comes next
  public void Stop() { goalX = float.NaN; }
  public void Face(int d) { if (d != 0) dir = d; }
  public void Walkish() {
    P.turn = 48;
    P.hip = 3;
    P.sit = P.loaf = P.dangle = 0;
  }

  public IEnumerator Go(float x, string g) { return Go(x, g, 0); }
  // walk there on the surface it's on
  public IEnumerator Go(float x, string g, float near) {
    // the open toy bar is in between: over it (clawd_pet_toytop.cs)
    if (!OnSurf) yield break;
    float want = x;
    bool run = warm;
    warm = false;
    if (Bx.InTheWay(this, x, false)) {
      yield return OverIt(x, g, near, false);
      yield break;
    }
    x = freeX ? x : Cl(x, Slo, Shi);
    if (Math.Abs(x - X) <= Math.Max(1, near)) yield break;
    float turn0 = P.turn;
    bool stoodUp = P.sit > 0 || P.loaf > 0 || P.dangle > 0;
    Walkish();
    if (stoodUp) yield return 0.22f;
    if (g == "sneak") {
      P.hip = 1.9f;
      P.q = -0.06f;
    }
    SetGait(g);
    goalX = near > 0 ? x - Math.Sign(x - X) * near : x;
    double t0 = K.tNow;
    float cap = 8 + Math.Abs(x - X) / Math.Max(10, goalV) * 1.8f;
    // winds up first
    if (!run && (g == "dash" || (g == "run" && Math.Abs(VX) < 30))) {
      P.q = -0.13f;
      P.lean = -5;
      P.hip = 2.2f;
      goalX = float.NaN;
      Face(Math.Sign(x - X));
      yield return 0.13f;
      P.q = 0;
      P.lean = 0;
      P.hip = 3;
      goalX = near > 0 ? x - Math.Sign(x - X) * near : x;
    }
    IntPtr on = winH;
    while (!float.IsNaN(goalX) && OnSurf && winH == on && K.tNow - t0 < cap && !Bx.InTheWay(this, want, false))
      yield return null;
    P.hip = 3;
    P.q = 0;
    if (!OnSurf) yield break;
    if (Bx.Anew(this, on, want, false)) {
      yield return Go(want, g, near);
      yield break;
    }
    // digs its heels in
    if (g == "run" || g == "dash") {
      accLean = -7 * dir;
      K.Puff(X + dir * 6 * u, Y, dir, s);
      yield return 0.16f;
    }
  }
  public IEnumerator Turn(int d) {
    if (d != 0 && d != dir) {
      dir = d;
      yield return 0.2f;
    }
  }
  public IEnumerator Settle(float sec) {
    double t0 = K.tNow;
    while (!OnSurf && K.tNow - t0 < 6) yield return null;
    yield return sec;
  }

  // a jump with a crouch, a push-off, a tuck and a landing. apex = how far above the higher of the two ends it goes.
  public IEnumerator JumpTo(float tx, float ty, float apex) {
    if (!OnSurf) yield break;
    float dx = tx - X;
    if (Math.Abs(dx) > 2 * s) dir = Math.Sign(dx);
    goalX = float.NaN;
    Walkish();
    P.turn = Math.Abs(dx) > 12 * s ? 50 : 22;
    P.ly = ty < Y - 20 ? -1 : 0;
    float top = Math.Min(Y, ty) - apex, up = Y - top, g = G(s), vy = (float)Math.Sqrt(2 * g * up), T = vy / g +
        (float)Math.Sqrt(2 * Math.Max(1, ty - top) / g);
    float big = Cl(up / (110 * s), 0.35f, 1.5f), pre = 0.13f + 0.13f * big;
    P.hz = 5.5f;
    P.hip = 3 - 1.5f * Math.Min(1, 0.5f + big * 0.5f);
    P.q = -0.1f - 0.09f * big;
    P.a0 = P.a1 = -0.7f;
    P.f0 = P.f1 = -1.6f;
    P.lean = 5;
    P.bx = -0.5f * dir;
    yield return pre;
    yield return null;
    if (!OnSurf) {
      P.Reset();
      yield break;
    }
    // off it goes
    P.hz = 5;
    P.hip = 3;
    P.q = 0;
    P.lean = 3;
    P.bx = 0;
    P.a0 = P.a1 = 2.1f;
    P.f0 = P.f1 = 1.2f;
    q.v += 5 + 3.5f * big;
    K.Dust(X, Y, 3, s);
    dx = tx - X;
    Leap(dx / T, -vy);
    if (landOn != IntPtr.Zero) { skipH = IntPtr.Zero; }
    double t0 = K.tNow;
    while (surf == "air") {
      float k = (float)((K.tNow - t0) / T);
      P.tuck = k < 0.25f ? 0 : k < 0.72f ? 0.9f : 0;
      P.a0 = P.a1 = k < 0.6f ? 2.1f : 1.3f;
      P.ly = k < 0.4f ? -0.4f : 0.8f;
      P.lean = k < 0.45f ? 5 : -3;
      yield return null;
    }
    P.tuck = 0;
    P.a0 = P.a1 = 0.7f;
    P.f0 = P.f1 = 0;
    P.ly = 0;
    P.lean = 0;
    yield return 0.12f;
    P.a0 = P.a1 = 0;
    yield return 0.16f;
  }
  public IntPtr landOn;
  public void Leap(float vx, float vy) {
    losing = false;
    skipH = surf == "win" ? winH : IntPtr.Zero;
    skipAt = K.tNow - 1.29;
    surf = "air";
    winH = IntPtr.Zero;
    VX = vx;
    VY = vy;
    fallFrom = Y;
    airSince = K.tNow;
    goalX = float.NaN;
    tumble = false;
    ball = rolling = false;
    longFall = false;
  }
  // a little hop on the spot
  public void Hop(float height) {
    if (!OnSurf) return;
    if (OnEdge && Mv.On && Mv.phase == "sit") {
      MvLeap(height);
      return;
    }
    float vy = (float)Math.Sqrt(2 * G(s) * height * s);
    IntPtr h = winH;
    string was = surf;
    Leap(VX, -vy);
    q.v += 3.2f;
    if (was == "win") { skipH = IntPtr.Zero; }
  }
  public IEnumerator Hops(int n, float height) {
    for (int i = 0; i < n; i++) {
      P.hip = 2.1f;
      P.q = -0.08f;
      yield return 0.09f;
      P.hip = 3;
      P.q = 0;
      Hop(height);
      while (surf == "air") yield return null;
      yield return 0.05f;
    }
  }
  // a somersault: spins exactly once
  public IEnumerator Flip(int d) {
    P.hip = 1.5f;
    P.q = -0.17f;
    P.a0 = P.a1 = -0.8f;
    P.ly = -0.6f;
    yield return 0.24f;
    P.hip = 3;
    P.q = 0;
    P.a0 = P.a1 = 1.6f;
    P.tuck = 1;
    float h = 92 * s, vy = (float)Math.Sqrt(2 * G(s) * h), T = 2 * vy / G(s);
    Leap(dir * d * 40 * s, -vy);
    q.v += 7;
    float r0 = rot.x;
    double t0 = K.tNow;
    tumble = true;
    av = 0;
    while (surf == "air") {
      float k = Cl((float)((K.tNow - t0) / T), 0, 1), kk = Cl((k - 0.08f) / 0.8f, 0, 1);
      rot.x = r0 + 360 * d * dir * (kk - (float)Math.Sin(kk * Math.PI * 2) / 6.2832f * 0.55f);
      av = 0;
      P.tuck = k < 0.75f ? 1 : 0;
      yield return null;
    }
    tumble = false;
    rot.x = Wrap(rot.x);
    P.tuck = 0;
    P.a0 = P.a1 = 1.8f;
    yield return 0.3f;
    P.a0 = P.a1 = 0;
  }

  // ---------- climbing: his stubs are short, so he goes up right against the thing he climbs, in quick small pulls. One paw holds, the
  // other one slides past it, the body follows with a little squash and stretch. Everything is measured from the edge he is going to ----------
  // feet this far under an edge when he hangs from it by his paws
  const float HANG = 12.4f;
  float Wide { get { return HalfW * sX; } }
  bool WallOk(IntPtr h, out RectangleF r) {
    bool gone;
    if (h == IntPtr.Zero) {
      r = new RectangleF(mon.work.Left, mon.ground, mon.work.Width, 99);
      return surf == "wall";
    }
    return K.W.WinRect(h, out r, out gone) && !gone && surf == "wall";
  }
  // feet, where this pull began, how far it goes, the reaching paw from and to, both paws, pulls so far
  float cY, cY0, cR, cF, cT;
  readonly float[] cP = new float[2];
  int cN;
  void ClimbFrom(float y) {
    cY = y;
    cP[0] = y - 9.5f * u;
    cP[1] = y - 11.5f * u;
    cN = 0;
    P.a0 = P.a1 = 0;
  }
  void PullStart(float r) {
    cY0 = cY;
    cR = r;
    cF = cP[cN % 2];
    cT = cY - r - (LEG + 9.2f) * u;
  }
  // k = 0..1; gives back how far the reaching paw is off the wall
  float Pull(float k) {
    int H = cN % 2;
    float reach = Ease(k / 0.62f), pull = Ease((k - 0.2f) / 0.72f);
    cP[H] = Lerp(cF, cT, reach);
    cY = cY0 - cR * pull + (k < 0.24f ? Sin2(k / 0.24f * Math.PI) * 0.4f * u : 0);
    P.q = -0.07f * Sin2(Cl(k / 0.3f, 0, 1) * Math.PI) + 0.1f * Sin2(Cl((k - 0.25f) / 0.7f, 0, 1) * Math.PI);
    P.tuck = 0.55f * Sin2(k * Math.PI);
    P.lean = (H == 0 ? 4 : -4) * Sin2(k * Math.PI);
    flail = Math.Max(flail, 0.22f);
    return Sin2(reach * Math.PI) * 0.9f * u;
  }
  // flat against a side at wx, paws on it
  void OnWall(float wx, int d, float top, float off0, float off1, float away) {
    X = wx - d * ((Wide + 0.25f) * u + away);
    Y = top + cY;
    P.on0 = P.on1 = true;
    P.w0 = new PointF(wx + d * 0.35f * u - d * (off0 + away), top + cP[0]);
    P.w1 = new PointF(wx + d * 0.35f * u - d * (off1 + away), top + cP[1]);
  }
  public IEnumerator ClimbWall(IntPtr h, int side) {
    RectangleF r;
    bool gone;
    if (!OnSurf || !K.W.WinRect(h, out r, out gone) || gone) yield break;
    int d = -side;
    dir = d;
    float wx = side < 0 ? r.Left : r.Right;
    Walkish();
    P.turn = 70;
    P.ly = -1;
    P.a0 = P.a1 = 1.2f;
    yield return 0.35f;
    // jumps up against the side and sticks to it
    float feet = Math.Min(Y - 5 * u, r.Bottom - 2 * u);
    P.hip = 1.5f;
    P.q = -0.16f;
    P.a0 = P.a1 = -0.6f;
    yield return 0.2f;
    P.hip = 3;
    P.q = 0;
    P.a0 = P.a1 = 2;
    q.v += 6;
    if (!K.W.WinRect(h, out r, out gone) || gone || !OnSurf) yield break;
    float x0 = X, y0 = Y, dur = 0.16f + (Y - feet) / (700 * s);
    double t0 = K.tNow;
    surf = "wall";
    winH = h;
    winR = r;
    fallFrom = Y;
    airSince = t0;
    K.Dust(X, Y, 3, s);
    P.turn = 78;
    while (K.tNow - t0 < dur) {
      float k = (float)((K.tNow - t0) / dur);
      if (surf != "wall") yield break;
      X = Lerp(x0, wx - d * (Wide + 0.25f) * u, Ease(k));
      Y = Lerp(y0, feet, k * (2 - k));
      yield return null;
    }
    if (surf != "wall") yield break;
    q.v -= 4;
    dfA.v -= 3;
    K.Puff(wx, Y - 9 * u, -d, s);
    ClimbFrom(Y - r.Top);
    float R0 = Rnd(4.3, 5.1) * u, T0 = Rnd(0.2, 0.235) * (cY > 420 * s ? 0.86f : 1);
    int rest = rnd.Next(6, 11), jump = rnd.Next(4, 7);
    while (cY > (HANG + 0.3f) * u) {
      // gathers himself and springs a good bit up
      if (cN == jump && cY > (HANG + 14) * u) {
        jump += rnd.Next(5, 9);
        float y1 = cY, p0 = cP[0], p1 = cP[1];
        t0 = K.tNow;
        float k = 0;
        P.lean = 0;
        while (k < 1) {
          k = Math.Min(1, (float)((K.tNow - t0) / 0.15f));
          if (!WallOk(h, out r)) yield break;
          cY = y1 + 0.9f * u * Ease(k);
          P.q = -0.17f * k;
          P.tuck = 0.9f * k;
          OnWall(side < 0 ? r.Left : r.Right, d, r.Top, 0, 0, 0);
          yield return null;
        }
        y1 = cY;
        P.tuck = 0;
        P.q = 0.12f;
        q.v += 4;
        t0 = K.tNow;
        k = 0;
        while (k < 1) {
          k = Math.Min(1, (float)((K.tNow - t0) / 0.27f));
          if (!WallOk(h, out r)) yield break;
          float up = k * (2 - k);
          cY = y1 - 10.5f * u * up;
          cP[0] = Lerp(p0, y1 - 21.6f * u, Ease(k / 0.7f));
          cP[1] = Lerp(p1, y1 - 22.8f * u, Ease(k / 0.7f));
          P.tuck = 0.7f * Sin2(k * Math.PI);
          OnWall(side < 0 ? r.Left : r.Right, d, r.Top, 0, 0, 1.5f * u * Sin2(k * Math.PI));
          yield return null;
        }
        P.q = 0;
        q.v -= 3;
        wx = side < 0 ? r.Left : r.Right;
        K.Puff(wx, r.Top + cP[1], -d, s);
        cN++;
        t0 = K.tNow;
        while (K.tNow - t0 < 0.1) {
          if (!WallOk(h, out r)) yield break;
          OnWall(side < 0 ? r.Left : r.Right, d, r.Top, 0, 0, 0);
          yield return null;
        }
        continue;
      }
      PullStart(Math.Min(R0, cY - HANG * u));
      float T = T0 * Rnd(0.92, 1.12);
      t0 = K.tNow;
      float kk = 0;
      while (kk < 1) {
        kk = Math.Min(1, (float)((K.tNow - t0) / T));
        if (!WallOk(h, out r)) yield break;
        float off = Pull(kk);
        OnWall(side < 0 ? r.Left : r.Right, d, r.Top, cN % 2 == 0 ? off : 0, cN % 2 == 1 ? off : 0, 0);
        P.ly = -0.9f;
        P.lx = 0.5f * dir;
        if (cN > 11 && cN % 3 == 0) P.sweat = true;
        yield return null;
      }
      // hangs there a moment, looks down, carries on
      cN++;
      if (cN >= rest && cY > 34 * u) {
        rest = cN + rnd.Next(9, 15);
        t0 = K.tNow;
        float dur2 = Rnd(0.9, 1.5), y1 = cY;
        bool said = false;
        P.tuck = 0;
        P.lean = 0;
        P.turn = 56;
        while (K.tNow - t0 < dur2) {
          if (!WallOk(h, out r)) yield break;
          float e = (float)(K.tNow - t0);
          cY = y1 + 0.3f * u * Sin2(e * 4);
          OnWall(side < 0 ? r.Left : r.Right, d, r.Top, 0, 0, 0);
          P.ly = e < dur2 * 0.7f ? 1 : -1;
          P.q = 0.03f;
          if (!said && e > 0.35f) {
            said = true;
            if (Chance(0.4)) SayV("climb.rest");
          }
          yield return null;
        }
        P.turn = 78;
        cY = y1;
      }
    }
    P.sweat = false;
    P.tuck = 0;
    P.lean = 0;
    yield return Mantle(h, side);
  }

  // from hanging under a top edge to standing on it: both paws on the edge, up until his eyes look over it, a dip, a heave with all of him, and in.
  // side: -1 / 1 = he hangs outside the left / right end of the window, 0 = in front of it, somewhere in the middle
  void Hang(RectangleF r, int side, float ox, float y, float into, float up0, float up1) {
    int d = side == 0 ? dir : -side;
    float wx = side < 0 ? r.Left : r.Right, rd = EndRad, ey = r.Top + 0.3f * u + (side == 0 ? 0 : 0.18f * rd), wh =
        wx + d * 0.32f * rd;
    Y = r.Top + y;
    P.on0 = P.on1 = true;
    if (side == 0) {
      X = r.Left + ox;
      P.w0 = new PointF(X - d * 8 * u, ey - up0 * u);
      P.w1 = new PointF(X + d * 8 * u, ey - up1 * u);
    } else {
      X = wx - d * ((Wide + 0.25f) * u - into);
      P.w0 = new PointF(wh + d * (0.35f * u + into), ey - up0 * u);
      P.w1 = new PointF(wh + d * (0.35f * u + into), ey - up1 * u);
    }
    if (rope.on) {
      rope.hook = rope.up = rope.a = new V(r.Left + ropeX, r.Top);
      RopeLen(Math.Max(8 * u, mon.ground - 2 - r.Top));
    }
  }
  float ropeX;
  public IEnumerator Mantle(IntPtr h, int side) { return Mantle(h, side, null); }
  // say: takes its time looking over the edge (the words come when he is up)
  public IEnumerator Mantle(IntPtr h, int side, string say) {
    RectangleF r;
    if (!WallOk(h, out r)) yield break;
    int d = side == 0 ? dir : -side;
    double t0 = K.tNow;
    float y0 = Y - r.Top, ox0 = X - r.Left, ox = side == 0 && rope.on ? ropeX : ox0, k = 0, a0 = P.w0.Y - r.Top, a1 =
        P.w1.Y - r.Top;
    bool held0 = P.on0 && P.on1;
    P.turn = side == 0 ? 4 : 74;
    P.tuck = 0;
    P.ly = -1;
    P.lx = 0;
    // one paw, then the other, onto the edge
    while (k < 1) {
      k = Math.Min(1, (float)((K.tNow - t0) / 0.34f));
      if (!WallOk(h, out r)) yield break;
      Hang(r, side, Lerp(ox0, ox, Ease(k)), Lerp(y0, HANG * u, Ease(k)), 0, 0, 0);
      float p1 = Ease(k / 0.5f), p0 = Ease((k - 0.45f) / 0.5f);
      if (held0) {
        P.w1.Y = r.Top + Lerp(a1, 0.3f * u, p1) - Sin2(p1 * Math.PI) * 0.8f * u;
        P.w0.Y = r.Top + Lerp(a0, 0.3f * u, p0) - Sin2(p0 * Math.PI) * 0.8f * u;
      }
      P.lean = 3 * Sin2(k * Math.PI * 2);
      yield return null;
    }
    P.lean = 0;
    flail = 0.8f;
    t0 = K.tNow;
    while (K.tNow - t0 < 0.24) {
      if (!WallOk(h, out r)) yield break;
      float e = (float)(K.tNow - t0);
      Hang(r, side, ox, (HANG + 0.5f * (float)Math.Exp(-e * 9) * Sin2(e * 24)) * u, 0, 0, 0);
      P.q = 0.06f;
      yield return null;
    }
    // pulls its eyes over the edge and has a look
    t0 = K.tNow;
    k = 0;
    while (k < 1) {
      k = Math.Min(1, (float)((K.tNow - t0) / 0.3f));
      if (!WallOk(h, out r)) yield break;
      Hang(r, side, ox, Lerp(HANG, 7.1f, Ease(k)) * u, 0, 0, 0);
      P.q = 0.06f - 0.13f * Sin2(k * Math.PI);
      P.tuck = 0.5f * k;
      P.ly = -1 + k;
      yield return null;
    }
    float look = say != null ? 1.05f : Chance(0.6) ? 0.55f : 0.12f;
    if (say != null) P.eyes = "big";
    P.turn = side == 0 ? 0 : 44;
    P.q = 0;
    t0 = K.tNow;
    while (K.tNow - t0 < look) {
      if (!WallOk(h, out r)) yield break;
      float e = (float)(K.tNow - t0);
      Hang(r, side, ox, (7.1f + 0.22f * Sin2(e * 9)) * u, 0, 0, 0);
      P.lx = e < look / 2 ? -1 : 1;
      if (say != null) {
        climbPull = 0.3f;
        P.turn = P.lx * 20 * dir;
      }
      yield return null;
    }
    // a dip, then up with everything he has: legs kicking, rocking over the edge
    P.eyes = "strain";
    P.lx = 0.5f;
    P.turn = side == 0 ? 0 : 66;
    t0 = K.tNow;
    k = 0;
    while (k < 1) {
      k = Math.Min(1, (float)((K.tNow - t0) / 0.13f));
      if (!WallOk(h, out r)) yield break;
      Hang(r, side, ox, Lerp(7.1f, 8.6f, Ease(k)) * u, 0, 0, 0);
      P.q = -0.15f * k;
      yield return null;
    }
    q.v += 3;
    P.q = 0.05f;
    P.tuck = 0.9f;
    t0 = K.tNow;
    k = 0;
    while (k < 1) {
      k = Math.Min(1, (float)((K.tNow - t0) / 0.34f));
      if (!WallOk(h, out r)) yield break;
      float up = Ease(k / 0.85f);
      climbPull = 1 - k;
      Hang(r, side, ox, Lerp(8.6f, -0.7f, up) * u, side == 0 ? 0 : 3.2f * u * Ease((k - 0.45f) / 0.55f), 0, 0);
      flail = Math.Max(flail, 0.7f * (1 - k));
      P.lean = side == 0 ? 9 * Sin2(k * Math.PI * 2) : 13 * Sin2(k * Math.PI);
      yield return null;
    }
    if (!WallOk(h, out r)) yield break;
    float inn = 5.2f * u + 0.6f * EndRad, wx = side < 0 ? r.Left : r.Right, x1 = side == 0 ? r.Left + ox : wx +
        d * inn, x2 = X;
    y0 = Y - r.Top;
    P.on0 = P.on1 = false;
    P.eyes = null;
    P.lean = 0;
    P.q = 0;
    P.tuck = 0;
    P.a0 = P.a1 = 0.8f;
    P.turn = 48;
    if (side != 0) {
      t0 = K.tNow;
      k = 0;
      while (k < 1) {
        k = Math.Min(1, (float)((K.tNow - t0) / 0.11f));
        if (!WallOk(h, out r)) yield break;
        wx = side < 0 ? r.Left : r.Right;
        X = Lerp(x2, wx + d * inn, k);
        Y = r.Top + Lerp(y0, 0, k * k);
        yield return null;
      }
      X = wx + d * inn;
    }
    Y = r.Top;
    climbPull = 0;
    if (h == IntPtr.Zero) {
      surf = "ground";
      scripted = false;
      landAt = K.tNow;
    } else if (!K.StandOn(this, h, X)) yield break;
    hip.Snap(1.7f);
    q.v -= 3;
    hip.v = -6;
    P.hip = 3;
    P.a0 = P.a1 = 0;
    K.Dust(X, Y, 3, s);
    if (side != 0) {
      freeX = true;
      SetGait("trot");
      goalX = Cl(wx + d * 9 * u, spanL, spanR);
      yield return 0.3f;
      freeX = false;
    }
    yield return 0.2f;
    P.lx = 0;
    if (!rope.on && h != IntPtr.Zero) Log("perched (climb)");
  }

  // jumps for a top edge that's too high to land on: catches it with both paws, swings under them, pulls himself up
  public IEnumerator JumpGrab(IntPtr h, int side) {
    RectangleF r;
    bool gone;
    if (!OnSurf || !K.W.WinRect(h, out r, out gone) || gone) yield break;
    int d = -side;
    float wx = side < 0 ? r.Left : r.Right;
    dir = d;
    Walkish();
    P.turn = 52;
    P.ly = -1;
    yield return 0.3f;
    aim = h;
    float hangY = r.Top + HANG * u, up = Math.Max(20 * s, Y - hangY + 6 * s), big = Cl(up / (110 * s), 0.6f, 1.6f);
    P.hip = 1.2f;
    P.q = -0.2f;
    P.a0 = P.a1 = -0.8f;
    P.f0 = P.f1 = -1.6f;
    P.lean = 4;
    yield return 0.2f + 0.08f * big;
    if (!OnSurf || !K.W.WinRect(h, out r, out gone) || gone) {
      P.Reset();
      yield break;
    }
    wx = side < 0 ? r.Left : r.Right;
    hangY = r.Top + HANG * u;
    up = Math.Max(20 * s, Y - hangY + 6 * s);
    P.hip = 3;
    P.q = 0;
    P.lean = 0;
    P.turn = 74;
    P.a0 = P.a1 = 2.4f;
    P.f0 = P.f1 = 2;
    float vy = (float)Math.Sqrt(2 * G(s) * up), T = vy / G(s);
    K.Dust(X, Y, 5, s);
    q.v += 9;
    float dx = wx - d * 6 * u - X;
    Leap(dx / T, -vy);
    double t0 = K.tNow;
    while (surf == "air" && K.tNow - t0 < T) yield return null;
    if (surf != "air") yield break;
    // it moved: misses
    if (!K.W.WinRect(h, out r, out gone) || gone || Math.Abs(Y - r.Top - HANG * u) > 14 * u) yield break;
    surf = "wall";
    winH = h;
    winR = r;
    P.f0 = P.f1 = 0;
    P.a0 = P.a1 = 0;
    wx = side < 0 ? r.Left : r.Right;
    float x0 = X - wx, y0 = Y - r.Top;
    q.v += 5;
    flail = 1;
    K.Puff(wx, r.Top, -d, s);
    // his feet swing out and back, the top of him stays under the paws
    t0 = K.tNow;
    while (K.tNow - t0 < 0.8) {
      if (!WallOk(h, out r)) yield break;
      wx = side < 0 ? r.Left : r.Right;
      float e = (float)(K.tNow - t0), sw = (float)(Math.Exp(-e * 2.8) * Math.Sin(e * 9)), k = Ease(e / 0.12f);
      Hang(r, side, 0, Lerp(y0, (HANG + 0.6f * Math.Abs(sw)) * u, k), 0, 0, 0);
      X = Lerp(wx + x0, X - d * Math.Max(-0.2f, sw) * 2.7f * u, k);
      P.lean = 15 * Math.Max(-0.2f, sw);
      rot.Snap(P.lean * dir);
      P.ly = -1;
      yield return null;
    }
    P.lean = 0;
    yield return Mantle(h, side);
  }

  // ---------- the rope: a chain of points with gravity. used to reach windows that have no side to climb, and to pull Clawd 2 up ----------
  public void RopeOn(V a, V b, float len, int n) {
    rope.p = new V[n];
    rope.o = new V[n];
    for (int i = 0; i < n; i++) {
      float k = i / (float)(n - 1);
      rope.p[i] = rope.o[i] = a + (b - a) * k;
    }
    rope.seg = len / (n - 1);
    rope.a = a;
    rope.b = b;
    rope.pinB = true;
    rope.hooked = rope.line = rope.cable = rope.set = rope.pinA = false;
    rope.win = IntPtr.Zero;
    rope.loose = -1;
    rope.on = true;
  }
  public void RopeLen(float len) { if (rope.p != null) rope.seg = len / (rope.p.Length - 1); }
  void RopeStep(float dt) {
    int n = rope.p.Length;
    float g = G(s) * dt * dt;
    for (int i = 0; i < n; i++) {
      V p = rope.p[i], v = (p - rope.o[i]) * 0.985f;
      rope.o[i] = p;
      rope.p[i] = new V(p.x + v.x, p.y + v.y + g);
    }
    for (int it = 0; it < 14; it++) {
      rope.p[0] = rope.a;
      if (rope.pinB) rope.p[n - 1] = rope.b;
      for (int i = 0; i < n - 1; i++) {
        V d = rope.p[i + 1] - rope.p[i];
        float l = d.Len;
        if (l < 0.01f || l <= rope.seg) continue;
        V c = d * ((l - rope.seg) / l * 0.5f);
        rope.p[i] = rope.p[i] + c;
        rope.p[i + 1] = rope.p[i + 1] - c;
      }
    }
    rope.p[0] = rope.a;
    if (rope.pinB) rope.p[n - 1] = rope.b;
  }
  // throws a hook up to the top edge above it, tests it, climbs hand over hand
  public IEnumerator RopeUp(IntPtr h, float atX) {
    RectangleF r;
    bool gone;
    if (!OnSurf || !K.W.WinRect(h, out r, out gone) || gone) yield break;
    Walkish();
    P.turn = 26;
    P.ly = -1;
    Face(rnd.Next(2) == 0 ? 1 : -1);
    yield return 0.3f;
    SayV("rope.up");
    double t0 = K.tNow;
    float ox = atX - r.Left;
    V hk = Hand(1);
    RopeOn(hk, hk, 20 * u, 9);
    RopeTie(h, ox, false);
    rope.reel = 1;
    // winds up
    while (K.tNow - t0 < 1.0) {
      if (RopeLost) {
        yield return RopeOver();
        yield break;
      }
      float e = (float)(K.tNow - t0), a = e * (6 + e * 8);
      P.a1 = 1.7f - 0.8f * (float)Math.Sin(a);
      P.f1 = 1.2f + 1.8f * (float)Math.Cos(a);
      P.a0 = 0.5f;
      P.lean = (float)Math.Sin(a) * 3;
      hk = Hand(1);
      rope.a = hk;
      rope.b = hk + new V((float)Math.Cos(a) * 10 * u,
          -(float)Math.Abs(Math.Sin(a)) * 3 * u - (float)Math.Sin(a) * 6 * u);
      yield return null;
    }
    // the arm goes back, and then up
    for (float k = 0; k < 1; k = Math.Min(1, k + K.dtNow / 0.22f)) {
      if (RopeLost) {
        yield return RopeOver();
        yield break;
      }
      float w = k < 0.45f ? Ease(k / 0.45f) : 1 - Ease((k - 0.45f) / 0.55f);
      P.a1 = Lerp(2.6f, -0.9f, w);
      P.f1 = 3 * (1 - w);
      P.lean = Lerp(5, -11, w);
      P.hip = Lerp(3, 1.9f, w);
      hk = Hand(1);
      rope.a = hk;
      V tg = hk + new V(-dir * 7 * u * w, (4 * w - 9 * (1 - w)) * u);
      float kk = Math.Min(1, K.dtNow * 22);
      rope.b = new V(Lerp(rope.b.x, tg.x, kk), Lerp(rope.b.y, tg.y, kk));
      yield return null;
    }
    if (RopeLost || !K.W.WinRect(h, out r, out gone) || gone) {
      RopeLet(OnSurf);
      yield return RopeOver();
      yield break;
    }
    atX = r.Left + ox;
    V from = rope.b;
    float up = Math.Max(1, from.y - (r.Top - 26 * s)), vy = (float)Math.Sqrt(2 * G(s) * 1.6f * up), T =
        vy / (G(s) * 1.6f) + (float)Math.Sqrt(2 * 26 * s / (G(s) * 1.6f));
    P.a1 = 2.4f;
    P.lean = -6;
    q.v += 3;
    t0 = K.tNow;
    RopeLen((Y - r.Top) * 1.25f);
    while (K.tNow - t0 < T) {
      if (RopeLost) {
        yield return RopeOver();
        yield break;
      }
      float e = (float)(K.tNow - t0);
      rope.a = Hand(1);
      rope.b = new V(Lerp(from.x, atX, e / T), from.y - vy * e + 0.8f * G(s) * e * e);
      P.ly = -1;
      yield return null;
      if (K.W.WinRect(h, out r, out gone) && !gone) atX = r.Left + ox;
    }
    if (RopeLost || !K.W.WinRect(h, out r, out gone) || gone) {
      RopeLet(OnSurf);
      yield return RopeOver();
      yield break;
    }
    atX = r.Left + ox;
    rope.b = new V(atX, r.Top);
    rope.set = true;
    K.Spark(atX, r.Top, 4);
    P.lean = 0;
    RopeLen(Y - 12 * u - r.Top + 3 * u);
    if (Math.Abs(atX - X) > 3 * u) {
      goalX = atX;
      SetGait("walk");
      while (!float.IsNaN(goalX) && !RopeLost) {
        rope.a = Hand(1);
        yield return null;
      }
    }
    if (RopeLost) {
      yield return RopeOver();
      yield break;
    }
    // two tugs
    for (int i = 0; i < 2 && !RopeLost; i++) {
      P.hip = 1.7f;
      P.lean = -5;
      rope.a = Hand(1);
      yield return 0.14f;
      P.hip = 3;
      P.lean = 0;
      rope.a = Hand(1);
      yield return 0.16f;
    }
    if (RopeLost || !K.W.WinRect(h, out r, out gone) || gone) {
      RopeLet(OnSurf);
      yield return RopeOver();
      yield break;
    }
    // hand over hand: the rope runs along in front of him, he sways with it
    surf = "wall";
    winH = h;
    winR = r;
    fallFrom = Y;
    airSince = K.tNow;
    ropeX = ox;
    atX = r.Left + ox;
    int d = dir;
    float off0 = X - (atX - d * (Wide + 0.7f) * u);
    P.turn = 78;
    q.v += 4;
    ClimbFrom(Y - r.Top);
    float R0 = Rnd(4.2, 4.8) * u, rT = Rnd(0.2, 0.23);
    V hd = Hand(1);
    RopeOn(hd, new V(hd.x, Y), Math.Max(4 * u, mon.ground - hd.y), 9);
    RopeTie(h, ox, true);
    rope.pinB = false;
    rope.hooked = true;
    rope.up = hd;
    rope.hook = new V(atX, r.Top);
    while (cY > (HANG + 0.3f) * u) {
      PullStart(Math.Min(R0, cY - HANG * u));
      t0 = K.tNow;
      float T1 = rT * Rnd(0.92, 1.12), k = 0;
      while (k < 1) {
        k = Math.Min(1, (float)((K.tNow - t0) / T1));
        if (!WallOk(h, out r)) {
          RopeLet(false);
          yield break;
        }
        atX = r.Left + ox;
        float off = Pull(k), sway = Sin2((K.tNow - airSince) * 3.1) * 1.8f * u * Cl(cY / (120 * s), 0.1f, 1);
        off0 *= Math.Max(0, 1 - K.dtNow * 9);
        X = atX - d * (Wide + 0.7f) * u + sway + off0;
        Y = r.Top + cY;
        P.lean += -sway / u * 3 * d;
        P.ly = -1;
        P.on0 = P.on1 = true;
        float so = sway / Math.Max(1, cY);
        P.w0 = new PointF(atX + so * cP[0] - (cN % 2 == 0 ? d * off * 0.6f : 0), r.Top + cP[0]);
        P.w1 = new PointF(atX + so * cP[1] - (cN % 2 == 1 ? d * off * 0.6f : 0), r.Top + cP[1]);
        bool hi = cP[0] < cP[1];
        PointF pu = hi ? P.w0 : P.w1, pl = hi ? P.w1 : P.w0;
        rope.hook = new V(atX, r.Top);
        rope.up = new V(atX + so * (hi ? cP[0] : cP[1]), pu.Y);
        rope.a = new V(atX + so * (hi ? cP[1] : cP[0]), pl.Y);
        RopeLen(Math.Max(4 * u, mon.ground - 2 - rope.a.y));
        yield return null;
      }
      cN++;
    }
    // turns to us under the edge, a paw on it left and right of the rope, and up
    dir = X - r.Left < r.Right - X ? 1 : -1;
    P.tuck = 0;
    P.lean = 0;
    RopeOn(new V(atX, r.Top), new V(atX, mon.ground - 2), Math.Max(8 * u, mon.ground - 2 - r.Top), 13);
    RopeTie(h, ox, true);
    rope.pinB = false;
    rope.hooked = true;
    rope.hook = rope.up = rope.a;
    yield return Mantle(h, 0);
    if (surf != "win" || RopeLost) {
      RopeLet(false);
      yield break;
    }
    Log("perched (rope)");
    if (K.W.WinRect(h, out r, out gone)) atX = r.Left + ox;
    // pulls the rope in, paw over paw
    P.ly = 1;
    P.turn = 10;
    float rl = Math.Max(8 * u, mon.ground - 2 - Y);
    for (float e = 0; e < 1; e += K.dtNow * 1.9f) {
      if (surf != "win" || RopeLost) break;
      rope.a = rope.hook = rope.up = new V(atX, Y);
      RopeLen(Math.Max(1, rl * (1 - e)));
      P.a1 = 0.9f + 0.9f * Sin2(e * 20);
      P.a0 = 0.9f - 0.9f * Sin2(e * 20);
      P.q = 0.03f * Sin2(e * 40);
      yield return null;
    }
    if (rope.loose < 0) rope.on = false;
    P.ly = 0;
    P.a0 = P.a1 = 0;
    P.q = 0;
  }

  // ---------- getting down ----------
  // steps up to the edge, looks over it, jumps
  public IEnumerator HopDown(int d) {
    if (surf != "win") yield break;
    if (Atop && !Bx.HasFloor(this, d)) {
      d = -d;
      if (!Bx.HasFloor(this, d)) {
        yield return WaitDown(6);
        yield break;
      }
    }
    float edge = d < 0 ? spanL : spanR;
    yield return Go(edge, Math.Abs(edge - X) > 220 * s ? "trot" : "walk");
    if (surf != "win") yield break;
    dir = d;
    P.turn = 55;
    P.lean = 9;
    P.ly = 1;
    P.hip = 2.4f;
    yield return Rnd(0.35, 0.8);
    P.lean = 0;
    if (surf != "win") yield break;
    float drop = mon.ground - Y;
    P.hip = 1.5f;
    P.q = -0.15f;
    P.a0 = P.a1 = -0.7f;
    yield return 0.2f;
    if (surf != "win") yield break;
    P.hip = 3;
    P.q = 0;
    P.a0 = P.a1 = 2.2f;
    IntPtr was = winH;
    Leap(d * 105 * s, -230 * s);
    longFall = true;
    skipH = was;
    skipAt = K.tNow;
    q.v += 5;
    P.eyes = "big";
    while (surf == "air") {
      P.tuck = VY < 100 ? 0.8f : 0;
      if (VY > 420 * s) flail = 0.8f;
      P.ly = 1;
      yield return null;
    }
    P.tuck = 0;
    P.eyes = null;
    P.ly = 0;
    P.a0 = P.a1 = 0.8f;
    yield return 0.15f;
    P.a0 = P.a1 = 0;
  }
  // opens an umbrella and drifts down
  public IEnumerator Float(int d) {
    if (surf != "win") yield break;
    float edge = d < 0 ? spanL : spanR;
    yield return Go(edge, "walk");
    if (surf != "win") yield break;
    dir = d;
    P.turn = 40;
    P.h1 = "umbrella";
    P.a1 = 2.4f;
    P.amt = 0;
    for (float e = 0; e < 1; e += K.dtNow * 5) {
      P.amt = e;
      yield return null;
    }
    P.amt = 1;
    q.v += 2;
    yield return 0.35f;
    if (surf != "win") {
      P.h1 = null;
      yield break;
    }
    P.hip = 1.7f;
    P.q = -0.12f;
    yield return 0.18f;
    P.hip = 3;
    P.q = 0;
    IntPtr was = winH;
    Leap(d * 90 * s, -250 * s);
    skipH = was;
    skipAt = K.tNow + 5;
    double t0 = K.tNow;
    while (surf == "air" && VY < 40 * s) yield return null;
    if (surf == "air") {
      chute = true;
      chuteX = d * Rnd(10, 40) * s;
      q.v += 6;
    }
    while (surf == "air") {
      P.a1 = 2.4f;
      P.a0 = 0.7f;
      P.ly = 0.8f;
      P.splay = 0.4f;
      yield return null;
    }
    chute = false;
    P.lean = 0;
    P.splay = 0;
    P.ly = 0;
    yield return 0.3f;
    for (float e = 1; e > 0; e -= K.dtNow * 5) {
      P.amt = e;
      yield return null;
    }
    P.h1 = null;
    P.a1 = 0;
  }

  // ---------- resting poses ----------
  public IEnumerator SitDown(bool edge) {
    goalX = float.NaN;
    if (P.sit > 0.5f || P.dangle > 0.5f && surf == "win") yield break;
    if (P.loaf > 0.5f) {
      P.loaf = 0;
      if (edge && surf == "win") P.dangle = 1;
      else P.sit = 1;
      q.v += 2;
      yield return 0.35f;
      yield break;
    }
    P.q = -0.05f;
    P.hip = 2.2f;
    yield return 0.12f;
    P.q = 0;
    P.hip = 3;
    if (edge && surf == "win") {
      P.dangle = 1;
      P.sit = 0;
      P.turn = 0;
    } else {
      P.sit = 1;
      P.turn = 34;
    }
    hip.v -= 8;
    yield return 0.3f;
  }
  public IEnumerator StandUp() {
    if (Stays) yield break;
    if (P.sit > 0 || P.dangle > 0 || P.loaf > 0) {
      P.lean = 6;
      P.q = -0.06f;
      yield return 0.12f;
      P.sit = P.dangle = P.loaf = 0;
      P.lean = 0;
      P.q = 0;
      q.v += 2;
      yield return 0.28f;
    }
  }
}
