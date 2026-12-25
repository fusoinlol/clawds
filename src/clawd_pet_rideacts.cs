// Clawd the desktop pet: riding. What he does with the things in clawd_pet_rides.cs, alone: S_ = across the screen, to a window
// or to the other monitor; Up = over the bottom edge from below; Dn = back down. The first half of this file is what
// all of them share.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ---------- shared ----------
  // a toy grows up: small, big, small, big (the way he does it himself)
  IEnumerator Inflate(Vehicle r) {
    Spring g = new Spring(0.42f);
    g.v = 3;
    double t0 = Now;
    r.grow = 0.42f;
    yield return 0.12f;
    r.Puffs(7, 9);
    while (Now - t0 < 0.95) {
      r.grow = Cl(g.To(1, 2.9f, 0.27f, K.dtNow), 0.3f, 1.35f);
      yield return null;
    }
    r.grow = 1;
  }
  IEnumerator Deflate(Vehicle r) {
    double t0 = Now;
    while (Now - t0 < 0.34) {
      float q = (float)((Now - t0) / 0.34);
      r.grow = q < 0.3f ? 1 + 0.12f * Sin2(q * 10.5) : Lerp(1, 0.42f, Ease((q - 0.3f) / 0.7f));
      yield return null;
    }
    r.grow = 0.42f;
  }
  // little pieces that fly off and lie there for a second
  void Bits(float x, float y, int n, params string[] cols) {
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("chip", x + Rnd(-5, 5) * u, y + Rnd(-4, 4) * u);
        f.vx = Rnd(-150, 150) * s;
        f.vy = -Rnd(60, 230) * s;
        f.g = 700 * s;
        f.floor = Y - 1;
        f.life = Rnd(0.9, 1.7);
        f.col = Ink.H(cols[i % cols.Length]);
        f.px = e;
      }
    });
  }
  void Gust(int n, float d) {
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("speed", X + Rnd(-14, 14) * u, Centre.y + Rnd(-9, 9) * u);
        f.vx = d * Rnd(260, 420) * s;
        f.life = 0.3f;
        f.px = e;
      }
    });
  }
  // where he is going to fly: high enough over both ends, under the top of the screen
  float Cruise(Goal sp, double lo, double hi) {
    return Math.Max(mon.scr.Top + 62 * u, Math.Min(Y, sp.y) - Rnd(lo, hi) * u);
  }
  IEnumerator Smile(float sec) {
    P.eyes = "happy";
    yield return sec;
    P.eyes = null;
  }
  // bends down and puts something on the floor in front of him / picks it up
  IEnumerator Bend(float sec) {
    P.turn = 44;
    P.hip = 1.5f;
    P.lean = 13;
    P.a1 = 0.2f;
    P.f1 = 3;
    P.ly = 1;
    yield return sec;
  }
  IEnumerator Unbend() {
    P.hip = 3;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    P.ly = 0;
    yield return 0.22f;
  }
  // how far he is beyond an outer edge of the screens (0 = he is not)
  public float OverEdge() {
    if (through) return 0;
    float m = 3 * u;
    return X < mon.scr.Left + m && Frame(-1) ? X - mon.scr.Left - m : X > mon.scr.Right - m && Frame(1)
        ? X - mon.scr.Right + m : 0;
  }
  // a careful look round before anything big: at the way ahead, then up
  IEnumerator LookTo(Goal sp) {
    int d = sp.x >= X ? 1 : -1;
    dir = d;
    P.turn = 38;
    P.lx = d;
    P.ly = -0.5f;
    yield return Rnd(0.35, 0.6);
    P.ly = 0;
  }

  // ================= helicopter =================
  IEnumerator HeliBoard(Heli r) {
    dir = r.x >= X ? 1 : -1;
    yield return HopIn(r, Heli.SX, Heli.SY);
    r.rockV -= 60;
    r.Seat(this, Heli.SX, Heli.SY, 0);
    P.turn = 42;
    P.a0 = P.a1 = 0.1f;
    P.f1 = 0.6f;
    double t0 = Now;
    while (Now - t0 < 0.25) {
      r.Seat(this, Heli.SX, Heli.SY, 0);
      yield return null;
    }
  }
  void HeliHands(Heli r) {
    P.turn = 42;
    P.a1 = 0.1f;
    P.f1 = 1.0f + 0.3f * Sin2(Now * 3);
    P.a0 = 0.1f;
    P.hip = 3;
    P.tuck = 0.4f;
  }
  // turns the engine over; quick = the owner is waiting; else it coughs once first
  IEnumerator HeliStart(Heli r, bool quick) {
    // one thump on the dashboard helps
    double t0 = Now;
    if (!quick) {
      while (Now - t0 < 0.5) {
        r.rpm = 0.12f * Sin2((Now - t0) * 6.3);
        r.Seat(this, Heli.SX, Heli.SY, 0);
        P.ly = -0.8f;
        yield return null;
      }
      r.rpm = 0;
      r.rockV -= 50;
      r.smoke = true;
      P.eyes = "grumpy";
      double t1 = Now;
      while (Now - t1 < 0.55) {
        r.Seat(this, Heli.SX, Heli.SY, 0);
        yield return null;
      }
      r.smoke = false;
      P.f1 = 2.6f;
      r.rockV += 90;
      q.v -= 5;
      yield return 0.12f;
      P.eyes = null;
      t0 = Now;
    }
    float T = quick ? 0.8f : 1.9f;
    while (Now - t0 < T) {
      float k = (float)((Now - t0) / T);
      r.rpm = k * k;
      r.Seat(this, Heli.SX, Heli.SY, 0);
      HeliHands(r);
      P.bx = (Now * 26 % 1 < 0.5 ? 1 : -1) * 0.16f * (1 - k);
      P.ly = k < 0.6f ? -0.9f : 0;
      P.eyes = k > 0.75f ? "happy" : null;
      yield return null;
    }
    r.rpm = 1;
    P.bx = 0;
    P.eyes = null;
  }
  IEnumerator HeliGo(Heli r, float gx, float gy, float top, double max) {
    double t0 = Now;
    while (Now - t0 < max) {
      if (r.Fly(gx, gy, K.dtNow, top * s)) break;
      r.Seat(this, Heli.SX, Heli.SY, 0);
      HeliHands(r);
      P.lx = Cl((gx - r.x) / (90 * s), -1, 1) * dir;
      yield return null;
    }
  }
  // down onto the spot, with a bounce
  IEnumerator HeliLand(Heli r, Goal sp, bool quick = false) {
    double t0 = Now;
    while (Now - t0 < 7) {
      sp.Fresh();
      r.landY = Math.Abs(r.x - sp.x) < 26 * u ? sp.y : float.NaN;
      float up = sp.y - r.y;
      bool near = Math.Abs(r.x - sp.x) < 9 * u;
      r.Fly(sp.x, near ? sp.y + 9 * u : sp.y - 22 * u, K.dtNow, 230 * s);
      if (near) r.vy = Math.Min(r.vy, Math.Max((quick ? 58 : 26) * s, up * (quick ? 3.4f : 2.1f)));
      r.Seat(this, Heli.SX, Heli.SY, 0);
      HeliHands(r);
      P.ly = 0.8f;
      if (up <= 0.5f * u && near) break;
      yield return null;
    }
    sp.Fresh();
    r.y = sp.y;
    r.landY = sp.y;
    r.x = sp.x + (r.x - sp.x);
    float hit = r.vy;
    r.vx = r.vy = 0;
    r.rockV += 120;
    q.v -= 6;
    K.Dust(r.x, sp.y, 6, s);
    double t1 = Now, T1 = quick ? 0.55 : 1.0;
    while (Now - t1 < T1) {
      float k = (float)((Now - t1) / T1);
      r.tilt *= 0.8f;
      r.rpm = Math.Max(0, 1 - k * 0.95f);
      r.Seat(this, Heli.SX, Heli.SY, 0);
      HeliHands(r);
      P.ly = -0.5f;
      yield return null;
    }
  }
  // the engine stops in the air: it turns round and round and comes down hard
  IEnumerator HeliCrash(Heli r, Goal sp) {
    r.smoke = true;
    P.eyes = "big";
    K.Bang(this);
    double t0 = Now, flip = Now + 0.3;
    float gap = 0.3f;
    q.v += 3;
    while (Now - t0 < 6) {
      float dt = K.dtNow;
      sp.Fresh();
      r.landY = sp.y;
      r.rpm = Math.Max(0.25f, r.rpm - dt * 0.7f);
      r.vy += (185 * s - r.vy) * Math.Min(1, dt * 1.7f);
      r.vx += ((sp.x - r.x) * 1.4f - r.vx) * Math.Min(1, dt * 3);
      r.x += r.vx * dt;
      r.y += r.vy * dt;
      r.tilt = 11 * Sin2((Now - t0) * 7);
      if (Now > flip) {
        gap = Math.Max(0.13f, gap * 0.82f);
        flip = Now + gap;
        r.dir = -r.dir;
      }
      r.Seat(this, Heli.SX, Heli.SY, 0);
      P.turn = 20;
      P.a0 = 1.5f + Sin2(Now * 19);
      P.a1 = 1.5f - Sin2(Now * 19);
      if (r.y >= sp.y) break;
      yield return null;
    }
    sp.Fresh();
    r.y = sp.y;
    r.tilt = 0;
    r.vx = r.vy = 0;
    r.rockV += 300;
    r.rpm = 0;
    q.v -= 11;
    r.Puffs(12, 11);
    K.Dust(r.x, sp.y, 8, s);
    r.dir = dir;
    P.eyes = "x";
    P.a0 = P.a1 = 0.3f;
    t0 = Now;
    while (Now - t0 < 0.9) {
      r.Seat(this, Heli.SX, Heli.SY, 0);
      yield return null;
    }
  }

  // ================= hot air balloon =================
  void InBasket(HotAir r, float lean) { r.Seat(this, HotAir.SX, HotAir.SY, lean); }
  void Rim(HotAir r) {
    P.on0 = P.on1 = true;
    V a = r.At(-8 * dir * r.dir, -12), c = r.At(8 * dir * r.dir, -12);
    P.w0 = PF(a.x, a.y);
    P.w1 = PF(c.x, c.y);
  }
  void NoHands() { P.on0 = P.on1 = false; }
  // pulls the burner cord a few times: the cloth fills and stands up
  IEnumerator HotFill(HotAir r, int pumps, float sec = 2.3f) {
    for (int i = 0; i < pumps; i++) {
      float f0 = r.fill, f1 = (i + 1) / (float)pumps;
      P.turn = 0;
      P.a1 = 2.4f;
      P.ly = -1;
      P.eyes = null;
      yield return 0.12f;
      r.burn = 1;
      q.v -= 2;
      double t0 = Now;
      float T = sec / pumps;
      while (Now - t0 < T) {
        float k = (float)((Now - t0) / T);
        r.fill = Lerp(f0, f1, Ease(k)) + (i == pumps - 1 ? 0.05f * Sin2(k * 9) * (1 - k) : 0);
        InBasket(r, 0);
        if (k > 0.55f) {
          r.burn = 0;
          P.a1 = 1.2f;
        }
        yield return null;
      }
      r.burn = 0;
    }
    r.fill = 1;
    P.a1 = 0;
    r.swayV += 8;
    P.eyes = "star";
    double t1 = Now;
    while (Now - t1 < 0.45) {
      InBasket(r, 0);
      yield return null;
    }
    P.eyes = null;
    P.ly = 0;
  }
  // the trip: looks around, waves, leans out
  IEnumerator HotFly(HotAir r, Goal sp, float cy, double max) {
    double t0 = Now, next = Now + 0.8;
    int look = 0;
    while (Now - t0 < max) {
      sp.Fresh();
      float far = Math.Abs(sp.x - r.x);
      r.Drift(sp.x, cy, K.dtNow, 165 * s);
      InBasket(r, 0);
      if (far < 26 * u && Math.Abs(r.vx) < 60 * s) break;
      if (Now > next) {
        next = Now + Rnd(0.9, 1.6);
        look = rnd.Next(5);
      }
      P.turn = look == 0 ? 0 : 38;
      P.lx = look == 1 ? -dir : look == 2 ? dir : 0;
      P.ly = look == 3 ? 1 : look == 4 ? -0.8f : 0.2f;
      if (r.burn > 0) {
        NoHands();
        P.turn = 0;
        P.a1 = 2.4f;
        P.ly = -1;
      } else if (look == 0) {
        NoHands();
        P.eyes = "happy";
        P.a1 = 1.9f + 0.6f * Sin2(Now * 14);
      } else {
        P.a1 = 0;
        Rim(r);
        P.eyes = null;
      }
      yield return null;
    }
    NoHands();
    P.eyes = null;
    P.a1 = 0;
  }
  // sinks, touches, skids a little
  IEnumerator HotLand(HotAir r, Goal sp) {
    double t0 = Now;
    r.burn = 0;
    r.lift = -0.4f;
    P.turn = 38;
    P.ly = 1;
    while (Now - t0 < 9) {
      sp.Fresh();
      r.landY = sp.y;
      float up = sp.y - r.y;
      r.vy += (Cl(up * 1.5f, 26 * s, 96 * s) - r.vy) * Math.Min(1, K.dtNow * 2.4f);
      r.y += r.vy * K.dtNow;
      r.vx += (Cl((sp.x - r.x) * 0.9f, -60 * s, 60 * s) - r.vx) * Math.Min(1, K.dtNow * 1.4f);
      r.x += r.vx * K.dtNow;
      r.tilt = r.sway;
      InBasket(r, 0);
      Rim(r);
      if (up < 0.6f * u) break;
      yield return null;
    }
    sp.Fresh();
    r.y = sp.y;
    r.vy = 0;
    q.v -= 5;
    K.Dust(r.x, sp.y, 5, s);
    float hop = 34 * s;
    for (int i = 0; i < 2; i++) {
      float vy = -hop;
      while (true) {
        vy += 420 * s * K.dtNow;
        r.y += vy * K.dtNow;
        r.x += r.vx * K.dtNow;
        r.vx *= 0.97f;
        r.swayV += r.vx / s * 0.01f;
        r.tilt = r.sway;
        if (r.y >= sp.y) {
          r.y = sp.y;
          break;
        }
        InBasket(r, 0);
        yield return null;
      }
      q.v -= 2.5f;
      hop *= 0.5f;
      InBasket(r, 0);
    }
    r.vx = 0;
    r.tilt = 0;
    NoHands();
  }
  // blind under a cloth: walks one way, bumps, the other way, finds the edge, pulls it off, gathers it up, throws it
  // into the basket, and that goes into his pocket
  IEnumerator UnderCloth(ClothOn c, HotAir r) {
    float x0 = X;
    P.a0 = P.a1 = 1.2f;
    yield return 0.35f;
    for (int i = 0; i < 2; i++) {
      yield return Go(Room(x0 + (i == 0 ? 1 : -1) * dir * Rnd(12, 20) * u), "walk");
      if (!OnSurf) yield break;
      q.v -= 4;
      for (int j = 0; j < 2; j++) {
        c.pokeX = dir * (j == 0 ? 7 : -3);
        double t1 = Now;
        while (Now - t1 < 0.2) {
          c.poke = Sin2((Now - t1) * 15.7);
          yield return null;
        }
      }
      c.poke = 0;
    }
    double t0 = Now;
    while (Now - t0 < 0.7) {
      P.a0 = 1.4f + Sin2(Now * 17);
      P.a1 = 1.4f - Sin2(Now * 17);
      P.lean = 5 * Sin2(Now * 13);
      c.poke = 0.9f;
      c.pokeX = 8 * Sin2(Now * 9);
      yield return null;
    }
    P.lean = 0;
    c.poke = 0;
    c.side = -dir;
    t0 = Now;
    while (Now - t0 < 0.45) {
      c.off = Math.Max(0.01f, (float)((Now - t0) / 0.45));
      P.a0 = P.a1 = 2.2f;
      yield return null;
    }
    c.off = 1;
    P.a0 = P.a1 = 0.6f;
    P.eyes = "closed";
    yield return Shake();
    if (!OnSurf) yield break;
    dir = c.side;
    P.turn = 44;
    P.eyes = "big";
    P.ly = 0.8f;
    yield return 0.5f;
    P.eyes = null;
    P.hip = 2.2f;
    P.lean = 10;
    for (int i = 0; i < 5; i++) {
      float g0 = c.grow, g1 = 1 - (i + 1) * 0.16f;
      bool l = i % 2 == 0;
      q.v -= 1.5f;
      yield return For(0.2, delegate(float k) {
        P.a0 = l ? 0.9f : 0.3f;
        P.f0 = l ? 3 - 2.6f * k : 2.4f * k;
        P.a1 = l ? 0.3f : 0.9f;
        P.f1 = l ? 2.4f * k : 3 - 2.6f * k;
        c.grow = Lerp(g0, g1, Ease(k));
      });
      if (!OnSurf) yield break;
    }
    c.End();
    P.a0 = P.f0 = 0;
    P.hip = 3;
    P.lean = 0;
    P.ly = 0;
    Take(1, "clothball").n = r.look;
    P.a1 = 0.9f;
    P.f1 = 1.8f;
    q.v += 3;
    P.eyes = "happy";
    yield return 0.5f;
    SayX("hotair.cloth");
    yield return 1.8f;
    P.eyes = null;
    if (!OnSurf) yield break;
    yield return Beside(r.x, 21, "walk");
    if (!OnSurf) yield break;
    P.turn = 44;
    P.a1 = 0.4f;
    P.f1 = 0;
    P.lean = -5;
    yield return 0.3f;
    P.a1 = 1.9f;
    P.f1 = 3;
    P.lean = 6;
    Thing b1 = Toss(1, 0, 0, 0, 0);
    yield return Lob(b1, r.x, r.y - U(8), 9 * u, dir * 260);
    b1.End();
    r.swayV += 3;
    q.v += 2;
    P.a1 = P.f1 = 0;
    P.lean = 0;
    yield return 0.35f;
    if (!OnSurf) yield break;
    r.fill = 0;
    yield return Pocket(r);
    yield return Dusting();
  }

  // ================= the superhero =================
  // where he is heading (0 = right, clockwise) and how fast
  float ha, hv;
  static float WrapR(float a) {
    while (a > 3.14159f) a -= 6.28319f;
    while (a < -3.14159f) a += 6.28319f;
    return a;
  }
  // turns round and round on the spot, faster and slower again; in the middle of it something changes
  IEnumerator Whirl(float T, Action mid) {
    double t0 = Now, d = 0;
    bool done = false;
    P.eyes = "closed";
    int d0 = dir;
    while (Now - t0 < T) {
      float k = (float)((Now - t0) / T), a = 1080 * Ease(k) % 360;
      if (a > 180) a -= 360;
      dir = 1;
      P.turn = a;
      P.a0 = P.a1 = 1.5f * Sin2(k * 3.14159);
      P.dy = 1.5f * Sin2(k * 3.14159);
      if (Now > d) {
        d = Now + 0.07;
        K.At(this, delegate {
          PFx f = K.Fx("speed", X + Rnd(-9, 9) * u, Y - Rnd(1, 14) * u);
          f.vx = (Chance(0.5) ? 1 : -1) * 260 * s;
          f.life = 0.16f;
          f.px = e;
        });
      }
      if (!done && k > 0.5f) {
        done = true;
        K.At(this, delegate {
          K.Spark(X, Centre.y, 7);
          K.Dust(X, Y, 4, s);
        });
        mid();
      }
      yield return null;
    }
    dir = d0;
    P.turn = 20;
    P.a0 = P.a1 = 0;
    P.dy = 0;
    P.eyes = null;
    q.v -= 4;
  }
  void HeroPose(float hold) {
    // one stub up past his head, the legs flutter a little
    float cx = (float)Math.Cos(ha), sy = (float)Math.Sin(ha);
    if (cx > 0.12f) dir = 1;
    else if (cx < -0.12f) dir = -1;
    float el = (float)Math.Asin(Cl(-sy, -1, 1)) * 57.3f;
    P.turn = 50;
    P.lean = 58 - el * 0.62f;
    P.on0 = P.on1 = false;
    P.front = false;
    P.a1 = 2.4f;
    P.f1 = 1.5f;
    P.a0 = -0.6f;
    P.f0 = -1.6f;
    P.tuck = 0;
    P.lx = 0.8f;
    P.ly = -0.5f;
    if (flail < 0.2f) flail = 0.2f;
    X -= OverEdge();
  }
  void HeroOff() {
    footOn = null;
    P.on0 = P.on1 = false;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.lean = 0;
    P.lx = P.ly = 0;
    P.tuck = 0;
  }
  // steers towards a point; stop = how near is near enough. The nearer it is, the tighter he turns, or he would circle around it for ever
  IEnumerator HeroTo(float gx, float gy, float top, float turnRate, float stop, double max) {
    double t0 = Now, g = 0;
    while (Now - t0 < max) {
      float dt = K.dtNow, dx = gx - X, dy = gy - (Y - 7.5f * u);
      if (dx * dx + dy * dy < stop * stop) break;
      float want = (float)Math.Atan2(dy, dx), d = WrapR(want - ha), tr =
          Math.Max(turnRate, 1.8f * hv / (float)Math.Sqrt(dx * dx + dy * dy));
      ha += Cl(d, -tr * dt, tr * dt);
      float brake = Math.Abs(d) > 1 ? 0.75f : 1;
      hv += (top * s * brake - hv) * Math.Min(1, dt * 2.6f);
      X += (float)Math.Cos(ha) * hv * dt;
      Y += (float)Math.Sin(ha) * hv * dt;
      if (Y > mon.ground - 3 * u) Y = mon.ground - 3 * u;
      if (mon != K.MonAt(X, Y - 7 * u)) SetMon(K.MonAt(X, Y - 7 * u));
      HeroPose(0);
      if (Now > g && Math.Abs(Math.Cos(ha)) > 0.8) {
        g = Now + 0.06;
        Gust(1, -dir);
      }
      yield return null;
    }
  }
  // stops in the air and stands there, fists on his hips, the cape in the wind
  IEnumerator HeroHover(Cape c, float sec) {
    HeroOff();
    c.blow = 1;
    float vx = (float)Math.Cos(ha) * hv, vy = (float)Math.Sin(ha) * hv, y0 = Y;
    P.turn = 24;
    P.eyes = "hero";
    double t0 = Now;
    while (Now - t0 < sec) {
      float k = (float)(Now - t0), b = (float)Math.Exp(-K.dtNow * 5);
      vx *= b;
      vy *= b;
      X += vx * K.dtNow;
      y0 += vy * K.dtNow;
      float low = mon.ground - 26 * u;
      if (y0 > low) y0 = Math.Min(mon.ground - 5 * u, y0 + (low - y0) * Math.Min(1, K.dtNow * 5));
      X -= OverEdge();
      Y = y0 + 1.5f * u * Sin2(k * 3);
      P.lean = -4;
      P.tuck = 0.25f;
      if (k > 0.3f || sec < 0) HandsTo(0, -2.2f, 15.5f);
      else P.a0 = P.a1 = 1.3f;
      P.lx = k > sec * 0.5f ? -0.6f : 0.6f;
      yield return null;
    }
    NoHands();
    P.front = false;
    HeroOff();
    c.blow = 0;
    hv = 40 * s;
    ha = dir > 0 ? -0.3f : 3.44f;
  }
  IEnumerator HeroLoop(float R0, float turns) {
    float a0 = 0, sg = Math.Cos(ha) >= 0 ? -1 : 1;
    while (a0 < 6.28319f * turns) {
      float w = hv / (R0 * u), dt = K.dtNow;
      ha += sg * w * dt;
      a0 += w * dt;
      X += (float)Math.Cos(ha) * hv * dt;
      Y = Math.Min(mon.ground - 3 * u, Y + (float)Math.Sin(ha) * hv * dt);
      HeroPose(0);
      yield return null;
    }
  }
  // crouch, a look up, and off
  IEnumerator HeroUp(float ang) {
    P.on0 = P.on1 = false;
    P.eyes = "hero";
    P.turn = 40;
    P.ly = -1;
    P.a0 = P.a1 = -0.8f;
    P.f0 = P.f1 = -1.6f;
    P.hip = 0.9f;
    P.q = -0.2f;
    P.lean = 10;
    yield return 0.42f;
    if (!OnSurf) yield break;
    float y0 = Y, x0 = X;
    P.hip = 3;
    P.q = 0;
    Lift();
    ha = ang;
    hv = 260 * s;
    q.v += 9;
    K.Dust(x0, y0, 14, s);
    K.At(this, delegate {
      PFx f = K.Fx("ring", x0, y0 - 2 * u);
      f.life = 0.4f;
      f.size = 1.1f;
      f.col = Color.FromArgb(255, 244, 214);
    });
    double t0 = Now;
    while (Now - t0 < 0.3) {
      hv += 2600 * s * K.dtNow;
      X += (float)Math.Cos(ha) * hv * K.dtNow;
      Y += (float)Math.Sin(ha) * hv * K.dtNow;
      HeroPose(0);
      yield return null;
    }
  }
  // comes down feet first, one fist on the floor, and stays like that for a moment
  IEnumerator HeroDown(Goal sp, float hold) {
    P.on1 = false;
    P.a1 = 2;
    P.a0 = 1.2f;
    footOn = null;
    float vy = Math.Max(120 * s, (float)Math.Sin(ha) * hv), vx = (float)Math.Cos(ha) * hv;
    P.lean = -8;
    P.tuck = 0.7f;
    P.ly = 1;
    double t0 = Now;
    while (Now - t0 < 3) {
      sp.Fresh();
      vy += 1900 * s * K.dtNow;
      vx += ((sp.x - X) * 7 - vx) * Math.Min(1, K.dtNow * 9);
      X += vx * K.dtNow;
      Y += vy * K.dtNow;
      if (Y >= sp.y) break;
      yield return null;
    }
    Y = sp.y;
    X = Cl(X, sp.Win ? sp.x - 6 * u : mon.Min, sp.Win ? sp.x + 6 * u : mon.Max);
    HeroOff();
    if (!Down1(sp.h, 11)) {
      surf = "air";
      scripted = false;
      airSince = Now;
      yield return Falling(null);
      yield break;
    }
    K.At(this, delegate {
      PFx f = K.Fx("ring", X + dir * 5 * u, Y - u);
      f.life = 0.45f;
      f.size = 1.3f;
      f.col = Color.FromArgb(255, 244, 214);
      for (int i = 0; i < 9; i++) {
        PFx c = K.Fx("crumb", X + Rnd(-9, 9) * u, Y - u);
        c.vx = Rnd(-120, 120) * s;
        c.vy = -Rnd(90, 230) * s;
        c.g = 800 * s;
        c.floor = Y;
        c.life = 0.8f;
      }
    });
    t0 = Now;
    while (Now - t0 < hold) {
      float k = (float)(Now - t0);
      P.hip = 0.9f;
      P.lean = 17;
      P.turn = 48;
      P.ly = 1;
      P.eyes = k > hold * 0.62f ? "hero" : "heroshut";
      if (k > hold * 0.62f) {
        P.ly = -0.4f;
        P.lx = 0.6f;
      }
      P.on1 = true;
      P.w1 = PF(X + dir * 9.5f * u, Y - 1.2f * u);
      P.a0 = 1.5f;
      P.f0 = -2.5f;
      yield return null;
    }
    P.on1 = false;
    P.hip = 3;
    P.lean = 0;
    P.a0 = P.f0 = 0;
    P.lx = P.ly = 0;
    q.v += 3;
    yield return 0.3f;
  }
  IEnumerator HeroStand(Cape c, float sec) {
    P.turn = 22;
    P.lean = -4;
    P.eyes = "hero";
    P.ly = -0.3f;
    c.blow = 1;
    double t0 = Now;
    while (Now - t0 < sec) {
      HandsTo(0, -2.2f, 15.5f);
      P.q = 0.03f * Sin2((Now - t0) * 4);
      yield return null;
    }
    NoHands();
    P.front = false;
    P.lean = 0;
    P.q = 0;
    P.ly = 0;
    c.blow = 0;
  }
  // pulls the cloth off his face
  IEnumerator Uncover(Cape c) {
    P.front = true;
    double t0 = Now;
    while (Now - t0 < 0.55) {
      HandTo(4 + 2 * Sin2(Now * 24), -8);
      P.lean = 6 * Sin2(Now * 24);
      yield return null;
    }
    NoHands();
    P.front = false;
    P.lean = 0;
    c.over = 0;
    q.v += 5;
    P.eyes = "big";
    K.At(this, delegate { K.Spark(X, Head.y, 3); });
    yield return 0.4f;
  }
  // is there an edge of glass on that side? Always, when every screen is a room of its own (clawd_pet_rooms.cs)
  // the screen really ends there
  public bool Frame(int d) { return K.C.farScreens || K.Beside(mon, d, mon.ground - 60 * u) == null; }
  // and he can get there: his place beside the chat box ends before the screen does
  public bool WallSide(int d) {
    return Frame(d) && !(mon.Small && (d > 0 ? mon.Max < mon.All.Max - 1 : mon.Min > mon.All.Min + 1));
  }

  // ================= the ways up and down =================
  // (the ways over the lower edge: clawd_pet_edgerides.cs)
  IEnumerator RideUp(string h, double T, float x0) { return RideUpBy(h, T, x0); }
  IEnumerator RideDown(string h, bool hurry) { return RideDownBy(h, hurry); }
}
