// Clawd the desktop pet: how each of the short trips looks (when and which one: clawd_pet_travel.cs). All that fly share one Flight:
// up to a height over both ends, across, and down onto the goal the way that thing lands. How it steers itself is in clawd_pet_rides*.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

partial class Buddy {
  // on the way from one monitor to the other: no edge holds him
  public bool through;
  public Vehicle ride;
  public string rideName;
  public Buddy hanger;
  bool lostSaid;
  float On1(float x, float m) {
    float a = SurfMin() + m * u, b = SurfMax() - m * u;
    return a > b ? (SurfMin() + SurfMax()) / 2 : Cl(x, a, b);
  }
  // a place for a new thing beside him, on the side where there is room for it. He turns to it
  float Beside1(int d, float w) {
    float x = X + d * w * u;
    if (x > SurfMax() - 9 * u) d = -1;
    else if (x < SurfMin() + 9 * u) d = 1;
    dir = d;
    P.turn = 40;
    return On1(X + d * w * u, 9);
  }
  int Heading(Goal sp, float via) {
    return sp.m.All != mon.All ? PetBrain.SideTo(mon.All, sp.m.All, X) : (float.IsNaN(via) ? sp.x : via) >= X ? 1
        : -1;
  }
  float SurfEnd(Goal sp, int d) {
    if (sp.Win) {
      Plat p = K.FindPlat(sp.h, sp.x);
      float[] a = p == null ? null : K.SpanAt(p, sp.x);
      if (a != null) return a[d > 0 ? 1 : 0];
    }
    return d > 0 ? sp.m.Max : sp.m.Min;
  }
  // to which side he gets out: w = how much room he needs there
  int OutSide(Goal sp, float x, float w, int d) {
    int r = x + w * u > SurfEnd(sp, 1) ? -1 : x - w * u < SurfEnd(sp, -1) ? 1 : d;
    if (Taken(sp, x + r * (w - 7) * u) && !Taken(sp, x - r * (w - 7) * u)
        && (r > 0 ? x - w * u > SurfEnd(sp, -1) : x + w * u < SurfEnd(sp, 1)))
      return -r;
    return r;
  }
  // the other one stands there
  bool Taken(Goal sp, float x) {
    Buddy p = K.Other(this);
    return p.Out && p.OnSurf && p.mon.All == sp.m.All && Math.Abs(p.Y - sp.y) < 12 * u && Math.Abs(p.X - x) < 19 * u;
  }

  // from where he stands to the goal. Afterwards he stands there, or (goal gone, grabbed, thrown) wherever that has left him
  public IEnumerator Ride(string h, Goal sp, float via) {
    if (!OnSurf) yield break;
    int was = act == null ? 1 : act.prio;
    string from = surf == "win" ? BarEye.IsBar(winH) ? "bar" : "win" : "ground", to = sp.m.All != mon.All ? "monitor"
        : !float.IsNaN(via) ? "round" : sp.Win ? BarEye.IsBar(sp.h) ? "bar" : "win" : "ground";
    if (Low3) yield return StandUp();
    if (!OnSurf) yield break;
    K.RideBegins(this, h, from, to);
    double t0 = Now;
    rideName = h;
    lostSaid = false;
    try {
      if (act != null) act.prio = Math.Max(was, 1);
      switch (h) {
        case "heli":
          yield return T_Heli(sp, via);
          break;
        case "hotair":
          yield return T_HotAir(sp);
          break;
        case "hero":
          yield return T_Hero(sp, via);
          break;
        case "jet":
          yield return T_Jet(sp, via);
          break;
        case "dart":
          yield return T_Dart(sp, via);
          break;
        case "carpet":
          yield return T_Carpet(sp, via);
          break;
        case "soap":
          yield return T_Soap(sp);
          break;
        case "pigeon":
          yield return T_Pigeon(sp, via);
          break;
        case "hopper":
          yield return T_Hopper(sp);
          break;
        case "mole":
          yield return T_Mole(sp);
          break;
      }
      if (OnSurf) {
        bool there = sp.Win ? surf == "win" && winH == sp.h : surf == "ground" && mon.All == sp.m.All;
        K.Tell("rode", h + " " + (Now - t0).ToString("0.0", CultureInfo.InvariantCulture) +
            (sp.lost ? " lost" : there ? " there" : " elsewhere"), who);
        K.Log("ride over " + (Now - t0).ToString("0.0") + " s");
      }
    } finally {
      through = away = false;
      ride = null;
      rideName = null;
      P.eyes = null;
      P.mouth = null;
      if (act != null) act.prio = was;
      K.RideOver(this);
      if (surf == "wall" && scripted) {
        surf = "air";
        scripted = false;
        airSince = Now;
        fallFrom = Y;
      }
    }
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.lean = 0;
    P.tuck = 0;
    P.lx = P.ly = 0;
    P.bx = 0;
  }
  // how high he flies: over both ends, under the top of the screen, and not past the place where the owner is writing
  float Alt(Goal sp, float lift, float head) {
    float y = Math.Min(sp.m.All == mon.All ? Math.Min(Y, sp.y) : Y, mon.ground - 30 * u) - lift * u, top =
        mon.scr.Top + head * u;
    RectangleF z;
    if (K.TypeZone(mon, out z) && y > z.Top - 6 * u && y - 24 * u < z.Bottom) {
      y = z.Top - 8 * u;
      if (y < top) y = z.Bottom + 26 * u;
    }
    return Math.Max(top, y);
  }
  // the flight itself. pos: where it is, step: one picture towards a point, put: somewhere else at once (the other monitor). slow, fast: speeds
  IEnumerator Flight(Goal sp, float via, Func<V> pos, Action<float, float, float> step, Action<float, float> put,
      float lift, float head, float stop, float slow, float fast) {
    // those two come down by themselves, the others fly down on a slant
    if (sp.m.All != mon.All)
      yield return Cross(sp, pos, step, put, head, Math.Max(fast, K.EdgeWay(this, sp.m) / s / 2.2f),
          Alt(sp, lift, head));
    if (surf != "wall") yield break;
    float cy = Alt(sp, lift, head);
    double said = Now + Rnd(0.5, 0.9);
    bool say = Chance(edgeTrip == 1 ? 0.6 : 0.5), steep = rideName == "hero" || rideName == "dart";
    for (int leg = float.IsNaN(via) ? 1 : 0; leg < 2; leg++) {
      V p = pos();
      float top = Cl(Math.Abs((leg == 0 ? via : sp.x) - p.x) / s / (leg == 0 ? 1.5f : 1.9f), slow,
          Math.Max(fast, Math.Abs((leg == 0 ? via : sp.x) - p.x) / s / 2.6f));
      double t0 = Now, max = leg == 0 ? 5 : 11;
      while (Now - t0 < max) {
        sp.Fresh();
        if (sp.lost && !lostSaid) {
          lostSaid = true;
          yield return GoalGone(sp, pos, step, slow);
          if (surf != "wall") yield break;
          leg = 1;
          cy = Alt(sp, 14, head);
          t0 = Now;
          max = 11;
        }
        p = pos();
        float gx = leg == 0 ? via : sp.x, dx = Math.Abs(gx - p.x), gy = cy, low =
            sp.y - (hanger != null ? HANGS + 9 : lift) * u;
        if (hanger != null)
          gy = Math.Max(mon.scr.Top + head * u, Math.Min(gy, Math.Min(mon.ground, sp.y) - (HANGS + 9) * u));
        if (leg == 1 && !steep && low > gy) gy += (low - gy) * Cl(1.25f - dx / (620 * s), 0, 1);
        if (dx < (leg == 0 ? 60 : stop) * u && (leg == 0 || p.y < sp.y - (hanger != null ? HANGS + 2 : 5) * u
            && (steep || p.y > low - 24 * u)))
          break;
        step(gx, gy, top);
        if (say && Now > said) {
          say = false;
          SayV(edgeTrip == 1 ? "up." + DeckRide(rideName) : hanger != null ? "ride.two" : "ride.fly");
        }
        yield return null;
        if (surf != "wall") yield break;
      }
    }
  }
  // the window is gone: he brakes, looks, and turns to the next best place
  IEnumerator GoalGone(Goal sp, Func<V> pos, Action<float, float, float> step, float slow) {
    V p = pos();
    K.LostGoal(this, sp);
    K.Bang(this);
    double t0 = Now;
    bool said = false;
    while (Now - t0 < 0.8) {
      step(p.x, p.y, slow);
      P.eyes = "big";
      P.ly = 0.8f;
      if (!said && Now - t0 > 0.35) {
        said = true;
        SayV("ride.lost", 1);
      }
      yield return null;
      if (surf != "wall") yield break;
    }
    P.eyes = null;
    P.ly = 0;
  }
  // out over the edge of this screen, a moment nobody sees him, in over the edge of the other one
  IEnumerator Cross(Goal sp, Func<V> pos, Action<float, float, float> step, Action<float, float> put, float head,
      float fast, float cy) {
    Mon m0 = mon.All, m = sp.m.All;
    int d = PetBrain.SideTo(m0, m, X);
    float edge = d > 0 ? m0.scr.Right : m0.scr.Left;
    double t0 = Now;
    through = true;
    bool say = Chance(0.6);
    while (Now - t0 < 9) {
      V p = pos();
      if ((p.x - edge) * d > 44 * u) break;
      step(edge + d * 420 * u, cy, fast);
      if (say && Now - t0 > 0.7) {
        say = false;
        SayV("ride.over");
      }
      yield return null;
      if (surf != "wall") yield break;
    }
    float part = Cl((m0.ground - pos().y) / Math.Max(1, m0.ground - m0.scr.Top), 0.12f, 0.9f), um = m.u, y1 =
        Math.Max(m.scr.Top + head * um, m.ground - part * (m.ground - m.scr.Top)), x1 = d > 0 ? m.scr.Left - 44 * um
        : m.scr.Right + 44 * um;
    away = true;
    HushNow();
    SetMon(m);
    if (hanger != null) {
      hanger.away = true;
      hanger.HushNow();
      hanger.SetMon(m);
    }
    if (ride != null) ride.GoOver(m);
    double gone = K.C.farScreens ? Rnd(0.7, 1.2) : 0.05;
    t0 = Now;
    while (Now - t0 < gone) {
      put(x1, y1);
      yield return null;
      if (surf != "wall") yield break;
    }
    away = false;
    if (hanger != null) hanger.away = false;
    edge = d > 0 ? m.scr.Left : m.scr.Right;
    t0 = Now;
    while (Now - t0 < 5) {
      V p = pos();
      if ((p.x - edge) * d > 22 * u) break;
      step(edge + d * 420 * u, y1, Math.Min(fast, 560));
      yield return null;
      if (surf != "wall") yield break;
    }
    through = false;
  }

  // ================= the ten of them =================
  IEnumerator T_Heli(Goal sp, float via) {
    int d = Heading(sp, via);
    Heli r = new Heli(this);
    r.grow = 0.42f;
    if (edgeTrip != 1) r.x = Beside1(-d, 15);
    r.y = r.landY = Y;
    r.dir = d;
    r.sz = FORE;
    Action<float, float> put = delegate(float x, float y) {
      r.x = x;
      r.y = y;
      r.Seat(this, Heli.SX, Heli.SY, 0);
      HeliHands(r);
    };
    Action<float, float, float> step = delegate(float gx, float gy, float top) {
      if (edgeTrip != 2 && Math.Abs(gx - r.x) > 30 * u) r.dir = dir = gx > r.x ? 1 : -1;
      r.Fly(gx, gy, K.dtNow, top * s);
      r.Seat(this, Heli.SX, Heli.SY, 0);
      HeliHands(r);
    };
    try {
      if (edgeTrip == 1) {
        d = r.dir = dir;
        r.grow = 1;
        r.rpm = 1;
        r.landY = float.NaN;
        ride = r;
        yield return RiseOn(put);
        r.vy = -riseV;
      } else {
        yield return Inflate(r);
        if (!OnSurf) yield break;
        Prio(2);
        yield return HeliBoard(r);
        if (surf != "wall") yield break;
        ride = r;
        dir = r.dir = d;
        yield return HeliStart(r, true);
        r.landY = float.NaN;
        r.vy = -60 * s;
        if (edgeTrip == 2) {
          yield return Above(delegate { return new V(r.x, r.y); }, step, 24, 300, 1.5);
          yield return Over(put, 0, 0);
          yield break;
        }
      }
      yield return Flight(sp, via, delegate { return new V(r.x, r.y); }, step, put, 30, 46, 12, 280, 760);
      if (surf != "wall") yield break;
      yield return LetHimOff(sp);
      yield return HeliLand(r, sp, true);
      P.eyes = null;
      yield return HopOut(r, sp, OutSide(sp, r.x, 24, -r.dir) * 17 * u);
      if (!OnSurf) yield break;
      dir = r.x >= X ? 1 : -1;
      yield return Deflate(r);
      r.Puffs(4, 4);
      r.End();
      yield return Arrived(sp);
    } finally {
      r.Let();
    }
  }
  IEnumerator T_HotAir(Goal sp) {
    int d = Heading(sp, float.NaN);
    HotAir r = new HotAir(this);
    r.sz = FORE;
    r.fill = 0;
    r.bags = 0;
    r.grow = 0.42f;
    r.drapeX = d;
    if (edgeTrip != 1) r.x = Beside1(-d, 15);
    r.y = r.landY = Y;
    r.dir = 1;
    if (edgeTrip != 0) r.look = 0;
    Action<float, float> put = delegate(float x, float y) {
      r.x = x;
      r.y = y;
      InBasket(r, 0);
    };
    try {
      if (edgeTrip == 1) {
        d = dir;
        r.fill = 1;
        r.grow = 1;
        r.landY = float.NaN;
        ride = r;
        yield return RiseOn(put);
        r.vy = -riseV;
        r.lift = 0.8f;
      } else {
        yield return Inflate(r);
        if (!OnSurf) yield break;
        Prio(2);
        yield return HopIn(r, HotAir.SX, HotAir.SY);
        if (surf != "wall") yield break;
        ride = r;
        yield return HotFill(r, 2, 1.3f);
        r.landY = float.NaN;
        r.vy = -70 * s;
        r.lift = 0.8f;
        dir = d;
        if (edgeTrip == 2) {
          yield return Above(delegate { return new V(r.x, r.y); }, delegate(float gx, float gy, float top) {
            r.Drift(gx, gy, K.dtNow, top * s);
            InBasket(r, 0);
          }, 14, 170, 1.7);
          yield return Over(put, 0, 0);
          yield break;
        }
      }
      double wave = Now + 1.2;
      yield return Flight(sp, float.NaN, delegate { return new V(r.x, r.y); },
          delegate(float gx, float gy, float top) {
            r.Drift(gx, gy, K.dtNow, top * s);
            if (Math.Abs(gx - r.x) > 20 * u) {
              r.vx += Math.Sign(gx - r.x) * 90 * s * K.dtNow;
              dir = gx > r.x ? 1 : -1;
            }
            if (r.y > gy + 20 * u) r.vy -= 120 * s * K.dtNow;
            else if (r.y < gy - 20 * u) r.vy += 190 * s * K.dtNow;
            InBasket(r, 0);
            if (r.burn > 0) {
              NoHands();
              P.turn = 0;
              P.a1 = 2.4f;
              P.ly = -1;
              P.eyes = null;
            } else if (Now > wave && Now < wave + 1.3) {
              NoHands();
              P.turn = 10;
              P.ly = 0;
              P.eyes = "happy";
              P.a1 = 1.9f + 0.6f * Sin2(Now * 14);
            } else {
              P.a1 = 0;
              P.eyes = null;
              P.ly = 0.3f;
              P.turn = 36;
              Rim(r);
            }
          }, put, 14, 100 * Vehicle.UK + 6, 16, 170, 330);
      if (surf != "wall") yield break;
      NoHands();
      P.eyes = null;
      P.a1 = 0;
      yield return LetHimOff(sp);
      yield return HotLand(r, sp);
      int o = OutSide(sp, r.x, 26, dir);
      yield return HopOut(r, sp, o * 19 * u);
      if (!OnSurf) yield break;
      r.dir = 1;
      r.Let();
      r.vy = -40 * s;
      dir = -o;
      P.turn = 30;
      P.ly = -1;
      P.a1 = 1.9f;
      yield return 0.8f;
      P.a1 = 0;
      P.ly = 0;
      yield return Arrived(sp);
    } finally {
      NoHands();
      r.dir = 1;
      r.Let();
    }
  }
  void HeroStep(float gx, float gy, float top, float turnRate) {
    float dt = K.dtNow, dx = gx - X, dy = gy - (Y - 7.5f * u), dd = (float)Math.Sqrt(dx * dx + dy * dy), want =
        (float)Math.Atan2(dy, dx), df = WrapR(want - ha), tr = Math.Max(turnRate, 1.8f * hv / Math.Max(8 * u, dd));
    ha += Cl(df, -tr * dt, tr * dt);
    hv += (Math.Min(top * s, 60 * s + dd * 2.4f) * (Math.Abs(df) > 1 ? 0.75f : 1) - hv) * Math.Min(1, dt * 3);
    X += (float)Math.Cos(ha) * hv * dt;
    Y += (float)Math.Sin(ha) * hv * dt;
    if (Y > mon.ground - 3 * u) Y = mon.ground - 3 * u;
    HeroPose(0);
    if (Chance(0.25) && Math.Abs(Math.Cos(ha)) > 0.8) Gust(1, -dir);
  }
  IEnumerator T_Hero(Goal sp, float via) {
    int d = Heading(sp, via), lk = edgeTrip == 0 ? rnd.Next(4) : 0;
    Cape c = null;
    try {
      if (edgeTrip == 1) {
        ride = c = new Cape(this, lk);
        yield return RiseOn(delegate(float x, float y) {
          X = x;
          Y = y;
          ha = -1.5708f;
          HeroPose(0);
        });
        ha = -1.5708f;
        hv = riseV;
        double tr = Now;
        while (Now - tr < 0.22) {
          Y -= hv * K.dtNow;
          HeroPose(0);
          yield return null;
        }
        ha += dir * 0.05f;
        yield return HeroLoop(21, 0.95f);
      } else {
        yield return Whirl(0.5f, delegate { c = new Cape(this, lk); });
        if (!OnSurf || c == null) yield break;
        dir = d;
        P.eyes = "hero";
        Prio(2);
        yield return HeroUp(-1.5708f + (edgeTrip == 2 ? 0 : d * 0.45f));
        if (surf != "wall") yield break;
        ride = c;
        if (edgeTrip == 2) {
          Cape c2 = c;
          if (Chance(0.6)) SayV("down.ride");
          yield return HeroHover(c, 0.7f);
          evx = evy = 0;
          yield return Over(delegate(float x, float y) {
            X = x;
            Y = y;
            HeroOff();
            P.turn = 24;
            P.a0 = 0.3f;
            P.a1 = 2.4f;
            P.f1 = 1.5f;
            c2.blow = 1;
          }, 0, 0);
          yield break;
        }
      }
      Cape c0 = c;
      yield return Flight(sp, via, delegate { return new V(X, Y); }, delegate(float gx, float gy, float top) {
        HeroStep(gx, gy, top, 4.4f);
        P.eyes = "hero";
      }, delegate(float x, float y) {
        X = x;
        Y = y;
        ha = dir > 0 ? 0 : 3.14159f;
        hv = 420 * s;
        HeroPose(0);
      }, 26, 34, 14, 300, 760);
      if (surf != "wall") yield break;
      yield return LetHimOff(sp);
      yield return HeroDown(sp, 0.55f);
      if (!OnSurf) yield break;
      Prio(1);
      yield return Whirl(0.45f, delegate { c0.End(); });
      c = null;
      yield return Arrived(sp);
    } finally {
      HeroOff();
      if (c != null) c.Let();
    }
  }
  float jetTop = 350;
  IEnumerator T_Jet(Goal sp, float via) {
    int d = Heading(sp, via);
    if (edgeTrip != 1) dir = d;
    Jet j = new Jet(this);
    if (edgeTrip != 0) j.look = 0;
    jl = jw = 0;
    Action<float, float> put = delegate(float x, float y) {
      X = x;
      Y = y;
      P.turn = 30;
    };
    try {
      if (edgeTrip == 1) {
        ride = j;
        j.on = true;
        j.want = 1;
        yield return RiseOn(put);
        j.vy = -riseV;
        P.eyes = "happy";
      } else {
        j.Puffs(5, 7);
        yield return JetOn(j);
        if (!OnSurf) yield break;
        Prio(2);
        P.hip = 1.8f;
        yield return 0.12f;
        P.hip = 3;
        if (!OnSurf) yield break;
        Lift();
        ride = j;
        K.Dust(X, Y, 10, s);
        j.vy = -330 * s;
        P.eyes = "happy";
        if (edgeTrip == 2) {
          yield return Above(delegate { return new V(X, Y); }, delegate(float gx, float gy, float top) {
            jetTop = top;
            JetStep(j, gx, gy, K.dtNow, 1);
          }, 30, 260, 1.3);
          yield return Over(delegate(float x, float y) {
            put(x, y);
            j.want = 0.45f + 0.25f * Sin2(Now * 30);
          }, 0, 0);
          yield break;
        }
      }
      yield return Flight(sp, via, delegate { return new V(X, Y); }, delegate(float gx, float gy, float top) {
        jetTop = top;
        JetStep(j, gx, gy, K.dtNow, 1);
      }, delegate(float x, float y) {
        X = x;
        Y = y;
        j.vy = 0;
      }, 26, 34, 12, 350, 860);
      jetTop = 350;
      if (surf != "wall") yield break;
      P.eyes = null;
      yield return LetHimOff(sp);
      yield return JetLand(j, sp);
      if (!OnSurf) yield break;
      Prio(1);
      yield return 0.25f;
      Vector0(j);
      yield return Arrived(sp);
    } finally {
      jetTop = 350;
      if (OnSurf) j.cold = true;
      j.Let();
    }
  }
  // the paper plane is steered here: it banks towards the point, and the last bit is one long curve down to the goal
  void DartStep(Dart d, float gx, float gy, float top) {
    float dt = K.dtNow, dx = gx - d.x, dy = gy - d.y, dd = (float)Math.Sqrt(dx * dx + dy * dy), want =
        (float)Math.Atan2(dy, dx), df = WrapR(want - ha), tr = Math.Max(2.9f, 1.7f * hv / Math.Max(10 * u, dd));
    ha = WrapR(ha + Cl(df, -tr * dt, tr * dt));
    hv += (top * s * (1 + 0.35f * (float)Math.Sin(ha)) - hv) * Math.Min(1, dt * 2.2f);
    d.x += (float)Math.Cos(ha) * hv * dt;
    d.y += (float)Math.Sin(ha) * hv * dt;
    DartLook(d);
  }
  void DartLook(Dart d) {
    d.v = hv;
    float cx = (float)Math.Cos(ha), a = ha * 57.2958f;
    if (cx > 0.06f) d.dir = 1;
    else if (cx < -0.06f) d.dir = -1;
    d.tilt = d.dir > 0 ? a : a > 0 ? a - 180 : a + 180;
    OnDart(d, 0);
    P.eyes = "happy";
    P.a0 = P.a1 = ha > 0.3f && ha < 2.84f ? 2.1f : 0.6f;
    P.f0 = P.f1 = 1.4f;
  }
  IEnumerator T_Dart(Goal sp, float via) {
    int d0 = Heading(sp, via);
    Dart d = new Dart(this);
    d.sz = FORE;
    d.fold = 0;
    d.dir = d0;
    double t0;
    Action<float, float> put = delegate(float x, float y) {
      d.x = x;
      d.y = y;
      OnDart(d, 0);
      P.a0 = P.a1 = 0.5f;
    };
    try {
      if (edgeTrip == 1) {
        d.fold = 3;
        d.landY = float.NaN;
        ride = d;
        d0 = d.dir = dir;
        d.tilt = -45 * d0;
        yield return RiseOn(put);
        hv = riseV;
        t0 = Now;
        while (Now - t0 < 0.4) {
          float k = (float)(Now - t0) / 0.4f;
          ha = d0 > 0 ? -1.5708f + 0.95f * k : -1.5708f - 0.95f * k;
          hv += 420 * s * K.dtNow;
          d.x += (float)Math.Cos(ha) * hv * K.dtNow;
          d.y += (float)Math.Sin(ha) * hv * K.dtNow;
          d.tilt = -45 * d0 + 10 * k * d0;
          put(d.x, d.y);
          P.lean = Lerp(-25, d.tilt * d0, k);
          TurnTo(P.lean * d0);
          yield return null;
        }
      }
      // two paws push off, and up it goes
      else {
        d.x = Beside1(d0, 14);
        d.y = d.landY = Y;
        d.Puffs(5, 8);
        if (edgeTrip == 2) {
          d0 = -dir;
          d.dir = d0;
        }
        yield return DartFold(d, true);
        if (!OnSurf) yield break;
        Prio(2);
        yield return HopIn(d, Dart.SX, Dart.SY);
        if (surf != "wall") yield break;
        ride = d;
        d.dir = dir = d0;
        t0 = Now;
        while (Now - t0 < 0.22) {
          float k = (float)(Now - t0) / 0.22f;
          d.tilt = -14 * k * d0;
          OnDart(d, 0);
          P.a0 = P.a1 = -0.6f;
          yield return null;
        }
        K.Dust(d.x, d.y, 7, s);
        d.landY = float.NaN;
        ha = d0 > 0 ? -0.75f : -2.39f;
        hv = 460 * s;
        Gust(4, -d0);
        if (edgeTrip == 2) {
          if (Chance(0.6)) SayV("down.ride");
          evx = d0 * 130 * s;
          evy = -330 * s;
          yield return Over(put, -14, 40);
          yield break;
        }
      }
      yield return Flight(sp, via, delegate { return new V(d.x, d.y); }, delegate(float gx, float gy, float top) {
        DartStep(d, gx, gy, top);
      }, delegate(float x, float y) {
        d.x = x;
        d.y = y;
        ha = dir > 0 ? 0 : 3.14159f;
        DartLook(d);
      }, 34, 34, 95, 420, 760);
      if (surf != "wall") yield break;
      yield return LetHimOff(sp);
      // down: from where it is and the way it looks, to the goal, flat over the edge
      sp.Fresh();
      V p0 = new V(d.x, d.y), v0 = new V((float)Math.Cos(ha), (float)Math.Sin(ha)), pp = p0;
      float D = Math.Max(70 * u, (new V(sp.x, sp.y) - p0).Len), T = Cl(D * 1.25f / (330 * s), 0.9f, 2.6f);
      int side = sp.x >= p0.x + v0.x * D * 0.4f ? 1 : -1;
      t0 = Now;
      while (true) {
        sp.Fresh();
        float k = (float)Math.Min(1, (Now - t0) / T), q1 = 1 - k;
        V p3 = new V(sp.x - side * 7 * u, sp.y), p1 = p0 + v0 * (D * 0.45f), p2 =
            new V(p3.x - side * D * 0.38f, p3.y - Math.Min(24 * u, D * 0.16f)), p = p0 * (q1 * q1 * q1) +
            p1 * (3 * q1 * q1 * k) + p2 * (3 * q1 * k * k) + p3 * (k * k * k), mv = p - pp;
        if (mv.Len > 0.4f) ha = (float)Math.Atan2(mv.y, mv.x);
        pp = p;
        d.x = p.x;
        d.y = p.y;
        hv = D / T;
        DartLook(d);
        if (k >= 1) break;
        yield return null;
        if (surf != "wall") yield break;
      }
      d.y = d.landY = sp.y;
      d.dir = side;
      d.tilt = 0;
      K.Dust(d.x, d.y, 6, s);
      q.v -= 4;
      t0 = Now;
      while (Now - t0 < 0.35) {
        float k = (float)(Now - t0) / 0.35f;
        d.x = sp.x - side * 7 * u * (1 - Ease(k));
        OnDart(d, 0);
        P.a0 = P.a1 = 2.1f;
        yield return null;
      }
      TurnTo(0);
      yield return HopOut(d, sp, OutSide(sp, d.x, 24, side) * 19 * u);
      if (!OnSurf) yield break;
      Prio(1);
      Vector0(d);
      P.eyes = null;
      yield return Arrived(sp);
    } finally {
      P.eyes = null;
      P.tuck = 0;
      d.Let();
    }
  }
  IEnumerator T_Carpet(Goal sp, float via) {
    int d = Heading(sp, via);
    Carpet c = new Carpet(this);
    c.sz = FORE;
    c.dir = d;
    if (edgeTrip != 0) c.look = 0;
    Action<float, float> put = delegate(float x, float y) {
      c.x = x;
      c.y = y;
      OnCarpet(c, 0);
    };
    try {
      if (edgeTrip == 1) {
        c.dir = dir;
        c.rolled = 0;
        c.wave = 1.2f;
        c.landY = float.NaN;
        ride = c;
        yield return RiseOn(put);
        c.vy = -riseV;
      } else {
        c.x = Beside1(d, 22);
        c.y = c.landY = Y;
        c.rolled = 1;
        c.Puffs(6, 8);
        yield return CarpetOut(c, false);
        if (!OnSurf) yield break;
        Prio(2);
        yield return HopIn(c, 0, -4);
        if (surf != "wall") yield break;
        ride = c;
        c.dir = dir = d;
        yield return CarpetRise(c, 10 * u, 0.5f);
        c.landY = float.NaN;
        if (edgeTrip == 2) {
          yield return Above(delegate { return new V(c.x, c.y); }, delegate(float gx, float gy, float top) {
            c.Fly(gx, gy, K.dtNow, top * s);
            c.dir = dir = d;
            OnCarpet(c, 0);
          }, 22, 300, 1.4);
          yield return Over(put, 0, 0);
          yield break;
        }
      }
      int look = rnd.Next(3);
      yield return Flight(sp, via, delegate { return new V(c.x, c.y); }, delegate(float gx, float gy, float top) {
        c.Fly(gx, gy, K.dtNow, top * s);
        if (c.y > gy + 20 * u) c.vy -= 260 * s * K.dtNow;
        else if (c.y < gy - 20 * u) c.vy += 300 * s * K.dtNow;
        OnCarpet(c, 0);
        dir = c.dir;
        P.turn = look == 0 ? 10 : 40;
        P.eyes = look == 0 ? "happy" : look == 1 ? "closed" : null;
        P.a1 = look == 0 ? 1.9f + 0.5f * Sin2(Now * 13) : 0;
      }, put, 22, 34, 12, 260, 640);
      if (surf != "wall") yield break;
      P.eyes = null;
      P.a1 = 0;
      yield return LetHimOff(sp);
      yield return CarpetLand(c, sp);
      int o = OutSide(sp, c.x, 34, c.dir);
      yield return HopOut(c, sp, o * 29 * u);
      if (!OnSurf) yield break;
      Prio(1);
      dir = -o;
      P.turn = 34;
      double t0 = Now;
      while (Now - t0 < 0.4) {
        c.rolled = Ease((float)((Now - t0) / 0.4));
        yield return null;
      }
      Vector0(c);
      yield return Arrived(sp);
    } finally {
      P.eyes = null;
      P.tuck = 0;
      c.Let();
    }
  }
  IEnumerator T_Soap(Goal sp) {
    int d = Heading(sp, float.NaN);
    if (edgeTrip != 1) dir = d;
    Soap b = new Soap(this);
    b.r = 3;
    b.x = X;
    b.y = Y;
    b.landY = Y;
    soapX = 0;
    bool pop = false;
    double t0 = Now;
    float ph = Rnd(0, 6);
    Action<float, float> put = delegate(float x, float y) {
      b.x = x;
      b.y = y;
      InSoap(b, 1);
    };
    try {
      if (edgeTrip == 1) {
        b.r = 18;
        b.landY = float.NaN;
        ride = b;
        yield return RiseOn(put);
        b.vy = -riseV;
      } else {
        P.eyes = "happy";
        P.a0 = P.a1 = 1.4f;
        P.mouth = "o";
        while (Now - t0 < 0.9) {
          float k = Ease((float)((Now - t0) / 0.9));
          b.x = X;
          b.y = Y;
          b.r = Lerp(3, 18, k);
          b.wobV += Rnd(-1, 1);
          yield return null;
          if (!OnSurf) yield break;
        }
        b.r = 18;
        P.mouth = null;
        Prio(2);
        Lift();
        ride = b;
        b.landY = float.NaN;
        b.vy = -90 * s;
        if (edgeTrip == 2) {
          yield return Above(delegate { return new V(b.x, b.y); }, delegate(float gx, float gy, float top) {
            float dt = K.dtNow;
            b.vx += (Cl((gx - b.x) * 2, -90 * s, 90 * s) - b.vx) * Math.Min(1, dt * 3);
            b.vy += (Cl((gy - b.y) * 1.6f, -110 * s, 90 * s) - b.vy) * Math.Min(1, dt * 3);
            b.x += b.vx * dt;
            b.y += b.vy * dt;
            InSoap(b, 1);
          }, 16, 150, 1.4);
          yield return Over(put, 0, 0);
          yield break;
        }
      }
      yield return Flight(sp, float.NaN, delegate { return new V(b.x, b.y); },
          delegate(float gx, float gy, float top) {
            float dt = K.dtNow, wx = Cl((gx - b.x) * 0.95f, -top * s, top * s), hy = gy +
                3 * u * Sin2(Now * 1.3 + ph);
            b.vx += (wx - b.vx) * Math.Min(1, dt * 1.7f);
            b.vy += (Cl((hy - b.y) * 1.2f, -210 * s, 120 * s) - b.vy) * Math.Min(1, dt * 2);
            b.x += b.vx * dt;
            b.y += b.vy * dt;
            b.spin += b.vx / s * dt * 0.01f;
            InSoap(b, 1);
            P.turn = 26 + 16 * Sin2(Now * 0.9);
            P.eyes = Sin2(Now * 0.7 + ph) > 0 ? "happy" : null;
            P.a0 = 0.7f + 0.4f * Sin2(Now * 2.1);
            P.a1 = 0.7f + 0.4f * Sin2(Now * 2.4 + 1);
            if (Math.Abs(b.vx) > 20 * s) dir = b.vx > 0 ? 1 : -1;
            if (Poked(b)) {
              pop = true;
              surf = "air";
            }
          }, put, 14, 48, 9, 190, 360);
      if (pop) {
        surf = "wall";
        yield return SoapPop(b, true);
        yield break;
      }
      if (surf != "wall") yield break;
      // right over the goal it bursts, and he drops the last bit onto it
      yield return LetHimOff(sp);
      t0 = Now;
      while (Now - t0 < 3 && b.y < sp.y - 7 * u) {
        sp.Fresh();
        b.vx += (Cl((sp.x - b.x) * 2, -120 * s, 120 * s) - b.vx) * Math.Min(1, K.dtNow * 3);
        b.vy += (Math.Min(120 * s, (sp.y - b.y) * 1.6f) - b.vy) * Math.Min(1, K.dtNow * 3);
        b.x += b.vx * K.dtNow;
        b.y += b.vy * K.dtNow;
        InSoap(b, 1);
        P.ly = 0.8f;
        yield return null;
        if (surf != "wall") yield break;
      }
      b.Pop();
      P.eyes = "big";
      P.lean = 0;
      P.ly = 0.6f;
      yield return Arc(delegate {
        sp.Fresh();
        return new V(sp.x, sp.y);
      }, 4 * u, 0.34f);
      if (!Down1(sp.h, 6)) {
        Drop0(0, 0);
        yield return Falling(null);
        yield break;
      }
      Prio(1);
      P.eyes = null;
      P.ly = 0;
      yield return Shake();
      yield return Arrived(sp);
    } finally {
      P.eyes = null;
      P.mouth = null;
      soapX = 0;
      NoHands();
      b.Let();
    }
  }
  IEnumerator T_Pigeon(Goal sp, float via) {
    int d = Heading(sp, via);
    Pigeon g = new Pigeon(this);
    g.sz = FORE;
    g.x = mon.scr.Left - 90 * u;
    g.y = mon.scr.Top - 90 * u;
    Action<float, float> put = delegate(float x, float y) {
      g.x = x;
      g.y = y;
      OnPigeon(g, 0);
      P.a0 = P.a1 = 0.5f;
      P.f0 = P.f1 = 2.2f;
    };
    try {
      if (edgeTrip == 1) {
        g.dir = dir;
        g.fly = true;
        g.open = 1;
        ride = g;
        yield return RiseOn(put);
        g.vy = -riseV;
      } else {
        float gx1 = Beside1(-d, 19);
        Plat on = surf == "win" ? K.FindPlat(winH, X) : null;
        Goal at = on != null ? new Goal(K, on, gx1) : new Goal(K, mon.All, gx1);
        int side = gx1 > X ? 1 : -1;
        dir = side;
        P.turn = 30;
        P.mouth = "o";
        P.a1 = 1.7f;
        K.At(this, delegate {
          PFx n0 = K.Fx("note", Head.x + dir * 8 * u, Head.y);
          n0.vy = -40 * s;
        });
        yield return 0.3f;
        P.mouth = null;
        P.a1 = 0;
        if (!OnSurf) yield break;
        yield return PigeonIn(g, at, -side);
        if (!OnSurf) yield break;
        Prio(2);
        yield return HopIn(g, Pigeon.SX, Pigeon.SY);
        if (surf != "wall") yield break;
        ride = g;
        g.dir = dir = d;
        g.fly = true;
        g.open = 0.6f;
        g.vy = -170 * s;
        g.landY = float.NaN;
        K.Dust(g.x, g.y, 7, s);
        if (edgeTrip == 2) {
          yield return Above(delegate { return new V(g.x, g.y); }, delegate(float gx, float gy, float top) {
            g.Fly(gx, gy, K.dtNow, top * s);
            g.dir = d;
            OnPigeon(g, 0);
          }, 28, 300, 1.5);
          yield return Over(put, 0, 0);
          yield break;
        }
      }
      yield return Flight(sp, via, delegate { return new V(g.x, g.y); }, delegate(float gx, float gy, float top) {
        g.Fly(gx, gy, K.dtNow, top * s);
        OnPigeon(g, 0);
        P.a0 = P.a1 = 0.5f;
        P.f0 = P.f1 = 2.2f;
        P.eyes = g.vy < -120 * s ? "strain" : null;
      }, put, 26, 44, 14, 260, 640);
      if (surf != "wall") yield break;
      P.eyes = null;
      yield return LetHimOff(sp);
      yield return PigeonDown(g, sp);
      yield return HopOut(g, sp, OutSide(sp, g.x, 26, -g.dir) * 20 * u);
      if (!OnSurf) yield break;
      Prio(1);
      dir = g.x >= X ? 1 : -1;
      P.turn = 34;
      yield return 0.2f;
      g.dir = dir;
      g.Let();
      K.Dust(g.x, g.y, 5, s);
      P.a1 = 1.9f;
      P.ly = -0.7f;
      yield return 0.6f;
      P.a1 = 0;
      P.ly = 0;
      yield return Arrived(sp);
    } finally {
      P.eyes = null;
      P.mouth = null;
      P.tuck = 0;
      g.Let();
    }
  }
  void SayMaybe() { if (Chance(0.5)) SayV("ride.fly"); }
  IEnumerator T_Hopper(Goal sp) {
    int d = Heading(sp, float.NaN);
    Hopper h = new Hopper(this);
    h.sz = FORE;
    if (edgeTrip != 0) h.look = 3;
    Action<float, float> put = delegate(float x, float y) {
      h.x = x;
      h.y = y;
      OnHopper(h, 0);
    };
    try {
      if (edgeTrip == 1) {
        h.dir = dir;
        h.landY = float.NaN;
        ride = h;
        yield return RiseOn(put);
        float up1 = h.y - (mon.ground - 92 * u), v1 = from == null || from.ps == null
            ? (float)Math.Sqrt(2200 * s * up1) : riseV, g1 = v1 * v1 / (2 * up1), xa = h.x, ya = h.y, xb =
            Lerp(h.x, sp.x, 0.6f), T1 = v1 / g1 + (float)Math.Sqrt(184 * u / g1);
        if (Chance(0.6)) SayV("up.hopper");
        double t1 = Now;
        while (Now - t1 < T1) {
          float e = (float)(Now - t1);
          h.x = Lerp(xa, xb, e / T1);
          h.y = ya - v1 * e + g1 / 2 * e * e;
          if (e > v1 / g1) h.landY = mon.ground;
          h.dir = dir = sp.x >= xa ? 1 : -1;
          h.tilt = dir * (e < v1 / g1 ? -7 : 6) * Math.Min(1, e * 4);
          OnHopper(h, 0);
          P.eyes = e < v1 / g1 ? "happy" : null;
          P.ly = e < v1 / g1 ? -0.6f : 0.8f;
          yield return null;
        }
        h.x = xb;
        h.y = mon.ground;
        h.tilt = 0;
        OnHopper(h, 0);
        K.Dust(h.x, h.y, 6, s);
      } else {
        h.grow = 0.42f;
        h.x = Beside1(d, 16);
        h.y = h.landY = Y;
        h.dir = d;
        yield return Inflate(h);
        if (!OnSurf) yield break;
        Prio(2);
        yield return HopIn(h, 0, h.Top + 2.5f);
        if (surf != "wall") yield break;
        ride = h;
        if (edgeTrip == 2) {
          yield return HopperOver(h, put);
          yield break;
        }
        SayMaybe();
      }
      // over the edge with a big one, in at the other side with the next
      if (sp.m.All != mon.All) {
        Mon m = sp.m.All;
        int sd = PetBrain.SideTo(mon.All, m, X);
        float edge = sd > 0 ? mon.scr.Right : mon.scr.Left, x9 = h.x;
        int n0 = Math.Max(1, (int)Math.Round(Math.Abs(edge - h.x) / (250 * s)));
        for (int i = 1; i <= n0; i++) {
          float x1 = Lerp(x9, edge - sd * 10 * u, i / (float)n0);
          yield return Bounce(h, delegate { return new V(x1, mon.ground); }, Rnd(16, 24) * u);
          if (surf != "wall") yield break;
        }
        through = true;
        yield return Bounce(h, delegate { return new V(edge + sd * 34 * u, mon.ground); }, 26 * u);
        if (surf != "wall") yield break;
        away = true;
        HushNow();
        SetMon(m);
        h.GoOver(m);
        float in0 = sd > 0 ? m.scr.Left - 34 * m.u : m.scr.Right + 34 * m.u;
        h.landY = m.ground;
        double t1 = Now, gone = K.C.farScreens ? Rnd(0.8, 1.4) : 0.05;
        while (Now - t1 < gone) {
          h.x = in0;
          h.y = m.ground;
          OnHopper(h, 0);
          yield return null;
        }
        away = false;
        yield return Bounce(h, delegate {
          return new V(sd > 0 ? m.scr.Left + 26 * u : m.scr.Right - 26 * u, m.ground);
        }, 26 * u);
        through = false;
        if (surf != "wall") yield break;
      }
      // the highest bounce at the end when it goes up, at the start when it goes down
      sp.Fresh();
      float x0 = h.x, y0 = h.y;
      bool rise = sp.y < y0 - 40 * u, fall = sp.y > y0 + 40 * u;
      int n = Math.Max(1, (int)Math.Ceiling(Math.Abs(sp.x - x0) / (270 * s)));
      for (int i = 1; i <= n; i++) {
        sp.Fresh();
        if (sp.lost && !lostSaid) {
          lostSaid = true;
          K.LostGoal(this, sp);
          K.Bang(this);
          SayV("ride.lost", 1);
          x0 = h.x;
          y0 = h.y;
          n = Math.Max(1, (int)Math.Ceiling(Math.Abs(sp.x - x0) / (270 * s)));
          i = 1;
          rise = sp.y < y0 - 40 * u;
          fall = sp.y > y0 + 40 * u;
        }
        bool last = i == n;
        float x2 = Lerp(x0, sp.x, i / (float)n), low = rise ? y0 : fall ? mon.ground : sp.y;
        yield return Bounce(h, delegate {
          sp.Fresh();
          return last ? new V(sp.x, sp.y) : new V(x2, low);
        }, (last && rise ? 20 : i == 1 && fall ? 12 : Rnd(18, 28)) * u);
        if (surf != "wall") yield break;
      }
      h.landY = sp.y;
      h.sqV -= 5;
      NoHands();
      yield return HopOut(h, sp, OutSide(sp, h.x, 24, -h.dir) * 17 * u);
      if (!OnSurf) yield break;
      Prio(1);
      dir = h.x >= X ? 1 : -1;
      P.turn = 40;
      double t0 = Now;
      while (Now - t0 < 0.6) {
        h.flat = Ease((float)((Now - t0) / 0.6));
        h.sqV += Rnd(-1, 1);
        yield return null;
      }
      Vector0(h);
      P.eyes = null;
      yield return Arrived(sp);
    } finally {
      NoHands();
      P.eyes = null;
      P.tuck = 0;
      h.Let();
    }
  }
  IEnumerator T_Mole(Goal sp) {
    if (surf != "ground") yield break;
    Mound m = null;
    bool hard = hat == null && costume == null;
    try {
      if (hard) costume = "hardhat";
      q.v += 4;
      P.turn = 20;
      P.ly = 1;
      yield return 0.35f;
      P.ly = 0;
      if (surf != "ground") yield break;
      Prio(2);
      m = new Mound(this);
      m.h = 0;
      m.x = X;
      m.y = Y;
      yield return DigIn(m, 0.8f);
      m.h = 1;
      float far = Math.Abs(sp.x - X);
      if (sp.m.All != mon.All) {
        Mon m1 = sp.m.All;
        int sd = PetBrain.SideTo(mon.All, m1, X);
        float edge = sd > 0 ? mon.scr.Right + 24 * u : mon.scr.Left - 24 * u;
        through = freeX = true;
        yield return DigTo(m, edge, Cl(Math.Abs(edge - X) / s / 2.6f, 240, 620));
        away = true;
        HushNow();
        SetMon(m1);
        m.GoOver(m1);
        X = sd > 0 ? m1.scr.Left - 24 * m1.u : m1.scr.Right + 24 * m1.u;
        Y = m1.ground;
        m.x = X;
        m.y = Y;
        double t1 = Now, gone = K.C.farScreens ? Rnd(0.9, 1.6) : 0.05;
        while (Now - t1 < gone) yield return null;
        away = false;
        far = Math.Abs(sp.x - X);
      }
      yield return DigTo(m, sp.x, Cl(far / s / 3.2f, 240, 640));
      through = freeX = false;
      yield return DigPeek(m, 0, 0.22f);
      P.eyes = "happy";
      yield return 0.25f;
      yield return DigOut(m, false);
      m = null;
      if (!OnSurf) yield break;
      Prio(1);
      yield return Shake();
      yield return Brush();
      yield return Arrived(sp);
    } finally {
      if (hard) costume = null;
      freeX = false;
      scripted = false;
      P.dy = 0;
      P.eyes = null;
      if (m != null) m.Let();
      if (surf == "ground") X = Cl(X, mon.Min, mon.Max);
    }
  }
  // he is there: a look round, sometimes a word
  IEnumerator Arrived(Goal sp) {
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.lean = 0;
    P.tuck = 0;
    P.ly = P.lx = 0;
    if (sp.Win) {
      P.eyes = "happy";
      q.v += 3;
    }
    if (edgeTrip == 0 && Chance(0.35)) SayV(sp.lost ? "ride.else" : "ride.there");
    yield return 0.45f;
    P.eyes = null;
  }

  // ================= both together: he hangs on underneath, the rest of him swings behind =================
  // his feet this far under his paws
  const float HANGS = 19;
  public IEnumerator HangOn() {
    Buddy p = K.Other(this);
    double t0 = Now;
    if (Low3) yield return StandUp();
    while (Now - t0 < 14 && !(p.surf == "wall" && p.ride != null && p.Y < Y - 13 * u)) {
      if (!p.Out || surf != "ground" || p.mon != mon || Now - t0 > 6 && p.rideName == null) yield break;
      float to = Cl(p.X - (p.X >= X ? 1 : -1) * 21 * u, mon.Min, mon.Max);
      if (Math.Abs(p.X - X) > 27 * u && Math.Abs(to - X) > 6 * u) yield return Go(to, "trot");
      dir = p.X >= X ? 1 : -1;
      P.turn = 38;
      P.ly = -0.3f;
      P.lx = 0.4f * dir;
      yield return null;
    }
    P.ly = P.lx = 0;
    if (surf != "ground" || p.surf != "wall" || p.ride == null || p.rideName == "mole" || p.rideName == "hopper"
        || p.rideName == "soap" || Math.Abs(p.X - X) > 90 * u) {
      if (p.Out && p.rideName != null) {
        SayV("ride.wave");
        P.a1 = 1.9f;
        yield return 1.2f;
        P.a1 = 0;
      }
      yield break;
    }
    act.prio = 2;
    P.eyes = "big";
    yield return Windup(0.8f);
    if (surf != "ground" || p.surf != "wall" || p.ride == null) {
      act.prio = 1;
      yield break;
    }
    Lift();
    q.v += 7;
    try {
      float sw = 0, swv = 0, v9 = 0;
      yield return Arc(delegate {
        V a = p.ride == null ? new V(X, Y - HANGS * u) : Anchor(p);
        return new V(a.x, a.y + HANGS * u);
      }, 3 * u, 0.36f);
      if (p.surf != "wall" || p.ride == null) {
        Drop0(0, 0);
        yield return Falling(null);
        yield break;
      }
      p.hanger = this;
      K.Tell("hang", p.rideName, who);
      p.q.v -= 4;
      SayV("ride.hang", 1);
      P.tuck = 0;
      float ax = Anchor(p).x;
      t0 = Now;
      while (p.surf == "wall" && p.ride != null && p.hanger == this) {
        V a = Anchor(p);
        float dt = Math.Max(0.004f, K.dtNow), v = Cl((a.x - ax) / dt, -1500 * s, 1500 * s), acc = away ? 0
            : Cl((v - v9) / dt, -2600 * s, 2600 * s);
        ax = a.x;
        v9 = v;
        swv += (-sw * 26 - swv * 1.9f - acc / s * 0.012f - v / s * 0.008f) * dt;
        sw = Cl(sw + swv * dt, -0.9f, 0.9f);
        X = a.x + HANGS * u * (float)Math.Sin(sw);
        Y = a.y + HANGS * u * (float)Math.Cos(sw);
        if (mon != p.mon) SetMon(p.mon);
        dir = p.dir;
        P.turn = 34;
        P.lean = -sw * 57.3f * dir;
        TurnTo(P.lean * dir);
        P.on0 = P.on1 = true;
        P.w0 = PF(a.x - 2.2f * u, a.y);
        P.w1 = PF(a.x + 2.2f * u, a.y);
        if (flail < 0.35f) flail = 0.35f;
        P.eyes = Now - t0 < 1.2 ? "big" : "happy";
        P.ly = 0.4f;
        yield return null;
      }
      Drop0(Cl(v9 * 0.4f, -160 * s, 160 * s), 0);
      P.eyes = "big";
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      q.v -= 4;
      yield return 0.2f;
      P.eyes = null;
      act.prio = 1;
      {
        int o = X >= p.X ? 1 : -1;
        float to = p.X + o * 44 * u;
        if (surf == "ground" ? to > mon.Min && to < mon.Max : to > SurfMin() + 9 * u && to < SurfMax() - 9 * u)
          yield return Go(to, "trot");
        if (!OnSurf) yield break;
      }
      if (Chance(0.6)) SayV("ride.off");
      P.eyes = "happy";
      yield return 1.0f;
      P.eyes = null;
      stayAt = null;
      stayUntil = Now + Rnd(80, 200);
    } finally {
      NoHands();
      if (p.hanger == this) p.hanger = null;
      away = false;
      if (act != null) act.prio = 1;
      P.eyes = null;
      P.ly = 0;
      if (surf == "wall" && scripted) {
        surf = "air";
        scripted = false;
        airSince = Now;
        fallFrom = Y;
      }
    }
  }
  // where on the other one's thing his paws are
  static V Anchor(Buddy p) {
    Vehicle r = p.ride;
    float u = p.u;
    switch (p.rideName) {
      case "heli":
        return r.At(3, 0, 8.6f);
      case "hotair":
        return r.At(0, 0.5f);
      case "carpet":
        return r.At(-20, -2);
      case "pigeon":
        return r.At(-3, -1);
      case "dart":
        return r.At(-17, -5);
      case "hero":
        return new V(p.X - p.dir * 7 * u, p.Y - 3 * u);
      default:
        return new V(p.X, p.Y);
    }
  }
  // over the goal: first the one underneath gets off, then the thing comes down beside him
  IEnumerator LetHimOff(Goal sp) {
    if (hanger == null) yield break;
    Buddy b = hanger;
    hanger = null;
    int d = X >= b.X ? 1 : -1;
    if (d > 0 ? b.X + 62 * u > SurfEnd(sp, 1) : b.X - 62 * u < SurfEnd(sp, -1)) d = -d;
    float to = Cl(b.X + d * 40 * u, SurfEnd(sp, -1) + 20 * u, SurfEnd(sp, 1) - 20 * u);
    sp.Aside(to - sp.x);
    yield return null;
  }
}
