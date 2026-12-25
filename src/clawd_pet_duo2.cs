// Clawd the desktop pet: what the two of them do together. One script moves both; Par runs two
// scripts side by side. They only start when both stand on the same screen (Together), and as soon as one of them is somewhere
// else the act is over (Split, clawd_pet_duo.cs). Each game has rounds, a break to get their breath back and a proper end.
// What they say is in clawd_pet_duolines.cs, the long and short talks are in clawd_pet_talks.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // ================= small steps they share =================
  Buddy[] AB { get { return new Buddy[] { A, B }; } }
  Buddy Either { get { return Chance(0.5) ? A : B; } }
  IEnumerator For2(double sec, Action<float> f) {
    double t0 = tNow;
    while (true) {
      float k = (float)Math.Min(1, (tNow - t0) / sec);
      f(k);
      if (k >= 1) yield break;
      yield return null;
    }
  }
  IEnumerator AsOf(Buddy b, IEnumerator e) { return b == B ? AsB(e) : e; }
  // both get their breath back and look at each other, or at whoever is watching
  IEnumerator Puffed(double sec) {
    double end = tNow + sec, look = 0;
    bool at = true;
    FaceBoth(40);
    while (tNow < end && Together) {
      if (tNow > look) {
        look = tNow + Rnd(1.2, 2.6);
        at = Chance(0.6);
      }
      foreach (Buddy b in AB) {
        b.P.q = 0.03f * (float)Math.Sin(tNow * 5.2 + b.id);
        b.P.mouth = Math.Sin(tNow * 5.2 + b.id) > 0.5 ? "open" : null;
        if (at) b.P.lx = b.dir;
        else b.LookMouse();
      }
      yield return null;
    }
    foreach (Buddy b in AB) {
      b.P.q = 0;
      b.P.mouth = null;
      b.P.lx = b.P.ly = 0;
    }
    FaceBoth(46);
  }

  // ================= hello, well done, goodbye =================
  // one jump. late = the second one jumps too late, and nobody is up there any more
  IEnumerator Five(bool late) {
    foreach (Buddy b in AB) {
      b.P.hip = 1.5f;
      b.P.q = -0.16f;
      b.P.a0 = b.P.a1 = -0.7f;
      b.P.f1 = 0;
      b.P.lean = 5;
    }
    yield return 0.26f;
    if (!Together) yield break;
    float vy = (float)Math.Sqrt(2 * 1000 * s * 40 * s), T = vy / (1000 * s), dx = late ? 0
        : (Math.Abs(A.X - B.X) - 19.5f * u) / 2 / T;
    Buddy slow = Either;
    foreach (Buddy b in new Buddy[] { Other(slow), slow }) {
      if (late && b == slow) {
        yield return 0.4f;
        if (B.surf != "ground" && A.surf != "ground") yield break;
      }
      b.P.hip = 3;
      b.P.q = 0;
      b.P.lean = 0;
      b.P.a1 = 2.1f;
      b.P.f1 = 1.4f;
      b.P.a0 = 0.6f;
      Dust(b.X, b.Y, 3, s);
      b.Jolt(7, 0);
      b.Leap(b.dir * dx, -vy);
    }
    double t0 = tNow;
    if (late) {
      while (A.surf == "air" || B.surf == "air") yield return null;
      foreach (Buddy b in AB) {
        b.P.a0 = b.P.a1 = 0.4f;
        b.P.f1 = 0;
        b.P.eyes = "big";
      }
      yield return 0.6f;
      yield break;
    }
    while (tNow - t0 < T * 0.92) yield return null;
    V a = A.Hand(1), c = B.Hand(1);
    PointF m = new PointF((a.x + c.x) / 2, Math.Min(a.y, c.y));
    A.P.on1 = B.P.on1 = true;
    A.P.w1 = B.P.w1 = m;
    yield return 0.05f;
    PFx r = Fx("ring", m.X, m.Y);
    r.life = 0.4f;
    Spark(m.X, m.Y, 9);
    A.VX = -A.dir * 70 * s;
    B.VX = -B.dir * 70 * s;
    yield return 0.07f;
    A.P.on1 = B.P.on1 = false;
    while (A.surf == "air" || B.surf == "air") yield return null;
    A.P.a1 = B.P.a1 = 0.6f;
    A.P.eyes = B.P.eyes = "happy";
  }
  IEnumerator HighFive() {
    yield return Meet(32 * u, "trot");
    if (!Together) yield break;
    A.P.eyes = B.P.eyes = "happy";
    Buddy f = Either;
    f.P.a1 = 1.9f;
    f.P.f1 = 1;
    f.SayV("hi5.ask");
    yield return 1.4f;
    f.P.a1 = f.P.f1 = 0;
    if (!Together) yield break;
    if (Chance(0.6)) {
      yield return Five(true);
      if (!Together) yield break;
      f = Either;
      f.SayV("hi5.miss");
      yield return 1.8f;
      if (!Together) yield break;
      yield return Meet(32 * u, "walk");
      if (!Together) yield break;
      A.P.eyes = B.P.eyes = "strain";
      yield return 0.5f;
    }
    yield return Five(false);
    if (!Together) yield break;
    f = Either;
    f.SayV("hi5.yes", 1);
    yield return 1.7f;
    foreach (Buddy b in AB) b.P.a0 = b.P.a1 = b.P.f1 = 0;
    if (!Together) yield break;
    if (Chance(0.5)) yield return Par(A.Hops(2, 16), B.Hops(2, 16));
    Other(f).SayV("hi5.after");
    yield return 1.8f;
    A.P.eyes = B.P.eyes = null;
  }
  // front against front; the paw on our side goes around the other one
  IEnumerator Hug() {
    float gap = 16 * u, d = B.X >= A.X ? 1 : -1;
    if (Math.Abs(Math.Abs(A.X - B.X) - gap) > 1.5f * u) {
      float mid = (A.X + B.X) / 2;
      yield return Par(A.Go(mid - d * gap / 2, "walk"), B.Go(mid + d * gap / 2, "walk"));
    }
    if (!Together) yield break;
    FaceBoth(34);
    A.P.a1 = B.P.a1 = 0;
    A.P.f1 = B.P.f1 = -1;
    A.P.a0 = B.P.a0 = 1.1f;
    A.P.f0 = B.P.f0 = 2.6f;
    A.P.eyes = B.P.eyes = "happy";
    yield return 0.3f;
    double t0 = tNow, T = Rnd(4, 6.5);
    int h = 0;
    while (tNow - t0 < T && Together) {
      float e = (float)(tNow - t0), sw = 0.7f * (float)Math.Sin(e * 2.6);
      A.P.bx = d * 0.7f + sw;
      B.P.bx = -d * 0.7f + sw;
      A.P.lean = 3 + sw * d * 3;
      B.P.lean = 3 - sw * d * 3;
      A.P.blush = B.P.blush = true;
      V c = B.Centre, a = A.Centre;
      float pat = e > T * 0.5f && e < T * 0.5f + 1.2f ? 0.8f * u * Math.Abs((float)Math.Sin(e * 9)) : 0;
      A.P.on0 = B.P.on0 = true;
      A.P.w0 = new PointF(c.x - d * 4 * u, c.y + 2.3f * u - pat);
      B.P.w0 = new PointF(a.x + d * 4 * u, a.y + 1.6f * u);
      A.P.q = B.P.q = -0.04f + 0.03f * (float)Math.Sin(e * 2.6);
      if (e > T * 0.3f) A.P.eyes = B.P.eyes = "closed";
      if (h < 2 && e > 0.4f + h * 1.9f) {
        h++;
        Hearts(A, 1);
        cb = B;
        Hearts(B, 1);
        cb = A;
      }
      yield return null;
    }
    foreach (Buddy b in AB) {
      b.P.on0 = b.P.on1 = false;
      b.P.bx = b.P.lean = b.P.q = b.P.a0 = b.P.f0 = b.P.a1 = b.P.f1 = 0;
      b.P.blush = false;
      b.P.eyes = "happy";
    }
    yield return 0.6f;
    A.P.eyes = B.P.eyes = null;
  }
  IEnumerator HugScene() {
    yield return Meet(26 * u, "trot");
    if (!Together) yield break;
    Buddy f = Either, o = Other(f);
    f.P.a0 = f.P.a1 = 1.4f;
    f.P.eyes = "happy";
    f.SayV("hug.ask");
    yield return 1.5f;
    if (!Together) yield break;
    if (Chance(0.4)) {
      o.P.lx = -o.dir;
      o.P.lean = -3;
      yield return 0.9f;
      o.LookMouse();
      yield return 0.9f;
      o.P.lx = o.P.ly = 0;
      o.P.lean = 0;
    }
    f.P.a0 = f.P.a1 = 0;
    if (!Together) yield break;
    yield return Hug();
    if (!Together) yield break;
    yield return 0.4f;
    o.SayV("hug.after");
    yield return 2.0f;
  }
  IEnumerator Goodbye() {
    float side = B.X >= A.X ? 1 : -1;
    yield return Par(A.Go(X0 - side * 23 * u, "walk"), B.Go(X0, "walk"));
    if (!Together) yield break;
    FaceBoth(46);
    yield return 0.4f;
    B.SayV("bye.out");
    yield return 2.0f;
    if (!Together) yield break;
    yield return Hug();
    if (!Together) yield break;
    yield return 0.5f;
    yield return Par(WaveOff(), B.GoDown(PickDown(B), false, 0, false));
  }
  IEnumerator WaveOff() {
    double t0 = tNow;
    A.SayV("bye.wave");
    while (tNow - t0 < 3.0 || B.surf != "none" && tNow - t0 < 14) {
      A.P.turn = 30;
      A.P.ly = 1;
      A.P.lx = A.dir;
      A.P.lean = 5;
      A.P.a1 = 1.8f + 0.6f * (float)Math.Sin(tNow * 14);
      yield return null;
    }
    A.P.a1 = 0;
    A.P.lean = 0;
  }

  // ================= dancing, and other things for two =================
  IEnumerator Dance2() {
    yield return Meet(27 * u, "trot");
    int rounds = rnd.Next(2, 5);
    for (int r = 0; r < rounds && Together && Music; r++) {
      int sy = 1 + rnd.Next(500);
      A.danceSync = B.danceSync = sy;
      float len = Rnd(13, 22);
      yield return Par(A.Dance(len), B.Dance(len));
      A.danceSync = B.danceSync = 0;
      if (!Together || !Music || r == rounds - 1) break;
      FaceBoth(46);
      yield return 0.3f;
      Either.SayV("dance2.break");
      yield return Puffed(Rnd(3, 6));
      if (!Together) break;
      // they change places
      if (Chance(0.5)) {
        float ax = A.X, bx = B.X;
        double t0 = tNow;
        A.P.eyes = B.P.eyes = "happy";
        yield return Par(A.Go(bx, "trot"), B.Go(ax, "trot"));
        FaceBoth(46);
        yield return 0.3f;
      }
    }
    A.danceSync = B.danceSync = 0;
    if (!Together) yield break;
    yield return Meet(32 * u, "walk");
    if (!Together) yield break;
    yield return Five(false);
    if (!Together) yield break;
    Either.SayV("dance2.end");
    yield return 1.8f;
    foreach (Buddy b in AB) {
      b.P.a0 = b.P.a1 = b.P.f1 = 0;
      b.P.eyes = null;
    }
  }
  // one stands on the other one's head and gives directions: there, a look round, and back
  IEnumerator Piggyback() {
    yield return Meet(26 * u, "walk");
    if (!Together) yield break;
    B.SayV("piggy.ask");
    yield return 1.7f;
    A.SayV("piggy.ok");
    yield return 1.2f;
    A.P.hip = 1.2f;
    A.P.turn = 20;
    yield return 0.6f;
    if (!Together) yield break;
    B.P.hip = 1.5f;
    B.P.q = -0.16f;
    yield return 0.2f;
    B.P.hip = 3;
    B.P.q = 0;
    B.P.a0 = B.P.a1 = 2;
    float x0 = B.X;
    double t0 = tNow;
    B.surf = "wall";
    B.winH = IntPtr.Zero;
    B.scripted = true;
    B.Jolt(6, 0);
    while (tNow - t0 < 0.46) {
      float k = (float)((tNow - t0) / 0.46);
      B.X = Lerp0(x0, A.Head.x, k);
      B.Y = Lerp0(groundY, A.Head.y + 0.4f * u, k) - 4 * 30 * s * k * (1 - k);
      B.P.tuck = 0.8f;
      yield return null;
    }
    B.P.tuck = 0;
    A.Jolt(-9, -50);
    B.Jolt(-5, 0);
    A.P.hip = 2.5f;
    A.P.eyes = "strain";
    A.SayV("piggy.oof");
    int d = A.X < (GroundMin() + GroundMax()) / 2 ? 1 : -1;
    B.dir = d;
    B.P.turn = 34;
    A.freeX = false;
    int leg = 0, legs = Chance(0.5) ? 2 : 3;
    bool go = false;
    double next = tNow + 1.8, tEnd = tNow + 75, look = 0;
    while (tNow < tEnd && A.surf == "ground") {
      float e = (float)(tNow - t0);
      if (!go && tNow > next) {
        if (leg == legs) break;
        go = true;
        leg++;
        if (leg > 1) d = -d;
        B.dir = d;
        A.P.eyes = null;
        A.Walkish();
        A.P.hip = 2.6f;
        A.SetGait("walk");
        A.goalV *= 0.85f;
        A.goalX = Cl(A.X + d * Rnd(330, 560) * s, GroundMin() + 12 * u, GroundMax() - 12 * u);
        B.P.turn = 34;
        B.SayV(leg == 1 ? "piggy.go" : "piggy.back");
      }
      if (go && float.IsNaN(A.goalX)) {
        go = false;
        next = tNow + (leg == legs ? 0.4 : Rnd(3.5, 6.5));
        if (leg < legs) {
          A.P.turn = 16;
          A.P.eyes = "closed";
          A.P.sweat = true;
        }
      }
      if (!go && leg > 0) {
        if (tNow > look) {
          look = tNow + Rnd(0.9, 1.8);
          B.P.lx = Rnd(-1, 1);
          B.P.ly = Rnd(-0.8, 0.3);
        }
        A.P.q = 0.03f * (float)Math.Sin(tNow * 5);
        if (tNow > next - 1.2) {
          A.P.eyes = null;
          A.P.sweat = false;
        }
      } else {
        A.P.q = 0;
        B.P.lx = 0.6f * d;
        B.P.ly = 0;
      }
      float wob = (float)Math.Sin(e * 3.1) * (go ? 1 : 0.4f);
      V hd = A.Head;
      B.X = hd.x + wob * 0.8f * u;
      B.Y = hd.y + 0.4f * u;
      bool point = go && e % 7 < 2.2f;
      B.P.lean = -wob * 9;
      B.P.a0 = 1.1f + wob * 0.7f;
      B.P.a1 = point ? 1.4f : 1.1f - wob * 0.7f;
      B.P.f1 = point ? 3 : 0;
      B.P.eyes = "happy";
      A.P.lean = wob * 3;
      yield return null;
    }
    A.P.q = 0;
    A.P.sweat = false;
    A.P.eyes = null;
    B.scripted = false;
    B.surf = "air";
    B.fallFrom = B.Y;
    B.airSince = tNow;
    B.VX = d * 120 * s;
    B.VY = -190 * s;
    B.P.a0 = B.P.a1 = 2;
    B.P.f1 = 0;
    B.P.lx = B.P.ly = 0;
    B.P.lean = 0;
    A.P.lean = 0;
    A.P.hip = 3;
    A.Jolt(6, 30);
    while (B.surf == "air") yield return null;
    B.P.a0 = B.P.a1 = 0;
    if (!Together) yield break;
    FaceBoth(44);
    B.SayV("piggy.end");
    A.P.eyes = "closed";
    A.P.sweat = true;
    yield return For2(2.2, delegate(float k) { A.P.q = 0.04f * (float)Math.Sin(k * 22); });
    A.P.sweat = false;
    A.P.eyes = null;
    A.P.q = 0;
    if (Chance(0.6)) {
      A.SayV("piggy.done");
      yield return 1.8f;
    }
  }

  // ================= games =================
  IEnumerator Apart(float gap, string g) {
    float lo = GroundMin() + 10 * u, hi = GroundMax() - 10 * u;
    gap = Math.Min(gap, hi - lo);
    float mid = Cl((A.X + B.X) / 2, lo + gap / 2, hi - gap / 2), sd = A.X <= B.X ? -1 : 1;
    yield return Par(A.Go(mid + sd * gap / 2, g), B.Go(mid - sd * gap / 2, g));
    FaceBoth(48);
  }
  // first to five, with a break to warm their paws
  IEnumerator SnowFight() {
    Buddy th = Either;
    th.SayV("snow.start");
    yield return 1.7f;
    if (!Together) yield break;
    yield return Apart(Rnd(210, 270) * s, "trot");
    yield return 0.5f;
    int[] hits = { 0, 0 };
    int shots = 0;
    bool rest = false;
    while (shots < 18 && hits[0] < 5 && hits[1] < 5 && Together) {
      if (!rest && shots > 6 && hits[0] < 4 && hits[1] < 4) {
        rest = true;
        Buddy r = Either;
        r.P.a0 = r.P.a1 = 1.9f;
        r.SayV("snow.rest");
        yield return 1.8f;
        r.P.a0 = r.P.a1 = 0;
        if (!Together) yield break;
        foreach (Buddy b in AB) {
          b.P.a0 = b.P.a1 = 0.5f;
          b.P.f0 = b.P.f1 = 2.4f;
          b.P.eyes = "closed";
        }
        yield return For2(3.4, delegate(float k) {
          foreach (Buddy b in AB) {
            b.P.f0 = 2.4f + 0.5f * (float)Math.Sin(k * 60);
            b.P.f1 = 2.4f - 0.5f * (float)Math.Sin(k * 60);
          }
        });
        foreach (Buddy b in AB) {
          b.P.a0 = b.P.a1 = b.P.f0 = b.P.f1 = 0;
          b.P.eyes = null;
        }
        yield return 0.5f;
        if (!Together) yield break;
      }
      shots++;
      Buddy ta = Other(th);
      FaceBoth(48);
      cb = th;
      th.P.hip = 1.3f;
      th.P.lean = 12;
      th.P.f1 = 3;
      th.P.a1 = -0.6f;
      yield return Rnd(0.4, 0.9);
      Dust(th.X + th.dir * 7 * u, th.Y, 3, s);
      th.P.h1 = "snowball";
      th.P.hip = 3;
      th.P.lean = -10;
      th.P.a1 = 2.2f;
      th.P.f1 = -1.6f;
      ta.P.eyes = "big";
      yield return Rnd(0.34, 0.7);
      if (!Together) {
        th.P.h1 = null;
        break;
      }
      th.P.lean = 12;
      th.P.f1 = 3.4f;
      th.P.a1 = 1.4f;
      th.Jolt(3, 0);
      yield return 0.07f;
      V h = th.Hand(1);
      th.P.h1 = null;
      Toy t = AddToy("snowb", h.x, h.y);
      t.life = 3;
      float T = Rnd(0.5, 0.68), tx = ta.Centre.x, ty = ta.Centre.y + 1.5f * u;
      t.vx = (tx - t.x) / T;
      t.vy = (ty - t.y) / T - 500 * s * T;
      bool hit = Chance(0.5);
      double t0 = tNow;
      yield return T * 0.45f;
      th.P.a1 = th.P.f1 = th.P.lean = 0;
      if (!hit) {
        if (Chance(0.5)) {
          ta.P.hip = 0.5f;
          ta.P.q = -0.3f;
          ta.P.loaf = 0.8f;
        } else {
          ta.P.a0 = ta.P.a1 = 1.8f;
          ta.Hop(52);
        }
      }
      while (tNow - t0 < T) yield return null;
      int who = ta == A ? 0 : 1;
      if (hit && ta.OnSurf && Math.Abs(t.x - ta.X) < 12 * u) {
        toys.Remove(t);
        cb = ta;
        Splat(t.x, t.y);
        ta.VX = Math.Sign(t.vx) * 120 * s;
        ta.Jolt(-8, -30);
        ta.P.eyes = "x";
        ta.P.lean = -14;
        hits[who]++;
        yield return 0.5f;
        ta.P.lean = 0;
        ta.P.eyes = hits[who] >= 5 ? "swirl" : "grumpy";
        if (Chance(0.45)) ta.SayV("snow.hit");
        else if (Chance(0.45)) th.SayV("snow.ha");
        yield return 0.6f;
        if (Chance(0.4)) yield return AsOf(ta, ta.ShakeOff());
      } else {
        yield return 0.3f;
        ta.P.loaf = 0;
        ta.P.hip = 3;
        ta.P.q = 0;
        ta.P.a0 = ta.P.a1 = 0;
        while (ta.surf == "air") yield return null;
        if (Chance(0.4)) ta.SayV("snow.miss");
        yield return 0.4f;
      }
      cb = A;
      ta.P.eyes = null;
      yield return Rnd(0.2, 1.2);
      if (Chance(0.8)) th = ta;
    }
    cb = A;
    if (!Together) yield break;
    Buddy win = hits[0] <= hits[1] ? A : B, lose = Other(win);
    win.P.eyes = "happy";
    win.P.a0 = win.P.a1 = 2.2f;
    win.SayV("snow.win", 1, hits[lose == A ? 0 : 1]);
    lose.P.eyes = "sad";
    lose.P.loaf = 0.8f;
    yield return 0.5f;
    yield return AsOf(win, win.Hops(3, 22));
    yield return 1.2f;
    lose.P.loaf = 0;
    lose.P.eyes = null;
    win.P.a0 = win.P.a1 = 0;
    win.P.eyes = null;
    yield return 0.6f;
    if (!Together) yield break;
    yield return Meet(20 * u, "walk");
    if (!Together) yield break;
    yield return Hug();
  }
  Buddy won;
  // one run; early = somebody can't wait for the "go"
  IEnumerator Heat(bool early) {
    won = null;
    float lo = GroundMin() + 30 * u, hi = GroundMax() - 30 * u, mid = (A.X + B.X) / 2;
    int d = mid < (lo + hi) / 2 ? 1 : -1;
    float start = Cl(mid, lo, hi), len = Math.Min(d > 0 ? hi - start : start - lo, 950 * s);
    if (len < 350 * s) {
      start = d > 0 ? lo : hi;
      len = Math.Min(hi - lo, 700 * s);
    }
    yield return Par(A.Go(start, "trot"), B.Go(start - d * 19 * u, "trot"));
    if (!Together) yield break;
    A.dir = B.dir = d;
    A.P.turn = B.P.turn = 52;
    yield return 0.6f;
    foreach (string c in new string[] { "3", "2", "1" }) {
      A.Hush();
      A.Say(c, 1);
      foreach (Buddy b in AB) {
        b.P.hip = c == "1" ? 1.4f : 2.2f;
        b.P.q = c == "1" ? -0.14f : -0.05f;
        b.P.lean = c == "1" ? 8 : 3;
      }
      if (c == "2" && early) {
        B.Hop(5);
        B.VX = d * 60 * s;
        yield return 0.4f;
        A.SayV("race.early");
        yield return 1.6f;
        if (!Together) yield break;
        B.P.hip = 3;
        yield return AsB(B.Go(start - d * 19 * u, "walk"));
        B.dir = d;
        B.P.turn = 52;
        yield return 0.5f;
      }
      yield return 0.7f;
    }
    if (!Together) yield break;
    A.Hush();
    A.Say("GO!", 1);
    double go = tNow;
    Buddy w = Either, l = Other(w);
    foreach (Buddy b in AB) {
      b.P.hip = 3;
      b.P.q = 0;
      b.P.lean = 4;
      b.SetGait("dash");
      b.goalV *= b == w ? 1.06f : 0.95f;
      b.goalX = start + d * len - (b == w ? 0 : d * 19 * u);
      Dust(b.X, b.Y, 6, s);
    }
    while ((!float.IsNaN(A.goalX) || !float.IsNaN(B.goalX)) && Together && tNow - go < 12) {
      if (Chance(0.08)) {
        cb = l;
        Puff(l.X, l.Y, -d, s);
        cb = A;
      }
      if (float.IsNaN(w.goalX)) break;
      yield return null;
    }
    if (!Together) {
      A.goalX = B.goalX = float.NaN;
      yield break;
    }
    won = w;
    cb = w;
    Confetti(w.Head.x, w.Head.y, 12);
    w.P.eyes = "happy";
    w.P.a0 = w.P.a1 = 2.3f;
    w.P.lean = 0;
    w.P.turn = 10;
    w.SayV("race.win", 1);
    while (!float.IsNaN(l.goalX) && Together && tNow - go < 14) yield return null;
    l.goalX = w.goalX = float.NaN;
    cb = A;
    if (!Together) {
      won = null;
      yield break;
    }
    l.P.lean = 12;
    l.P.sweat = true;
    l.P.hip = 2.2f;
    yield return Par(w == A ? A.Hops(3, 22) : Winded(l), w == B ? B.Hops(3, 22) : Winded(l));
    l.P.sweat = false;
    l.P.mouth = null;
    l.P.hip = 3;
    l.P.lean = 0;
    w.P.a0 = w.P.a1 = 0;
    w.P.eyes = null;
  }
  // out of breath
  IEnumerator Winded(Buddy l) {
    return For2(2.2, delegate(float k) {
      l.P.q = 0.05f * (float)Math.Sin(k * 34);
      l.P.mouth = Math.Sin(k * 34) > 0 ? "open" : null;
    });
  }
  // best of three, there and back
  IEnumerator Race() {
    Buddy f = Either;
    f.SayV("race.ask");
    yield return 1.8f;
    Other(f).SayV("race.ok");
    yield return 1.6f;
    int a = 0, b = 0, n = 0;
    bool early = Chance(0.4);
    while (a < 2 && b < 2 && Together) {
      yield return Heat(early && n == 0);
      if (won == null || !Together) yield break;
      if (won == A) a++;
      else b++;
      n++;
      Buddy l = Other(won);
      yield return 0.4f;
      if (a < 2 && b < 2) {
        l.SayV(n == 2 || a == b ? "race.even" : "race.again");
        yield return 1.6f;
        yield return Puffed(Rnd(2, 4));
      }
    }
    if (!Together) yield break;
    Buddy w = a > b ? A : B, lo2 = Other(w);
    if (LifeOn) Life.Bump(w == A ? "racewins" : "racelost", 1);
    FaceBoth(40);
    w.P.eyes = "star";
    w.P.a0 = w.P.a1 = 2.3f;
    cb = w;
    Confetti(w.Head.x, w.Head.y, 22);
    cb = A;
    w.SayV("race.all", 1);
    yield return 2.2f;
    w.P.a0 = w.P.a1 = 0;
    w.P.eyes = null;
    lo2.SayV("race.lose");
    yield return 2.2f;
  }
  // there, and at the end of the room round and back
  IEnumerator LeapFrog() {
    yield return Meet(40 * u, "trot");
    if (!Together) yield break;
    float lo = GroundMin() + 20 * u, hi = GroundMax() - 20 * u;
    int d = (A.X + B.X) / 2 < (lo + hi) / 2 ? 1 : -1;
    Buddy jump = (A.X < B.X) == (d > 0) ? A : B;
    int n = 0, turns = 0, most = rnd.Next(8, 13);
    jump.SayV("frog.start");
    yield return 1.6f;
    while (n < most && Together) {
      // the end of the room
      Buddy low = Other(jump);
      float land = low.X + d * 40 * u;
      if (land > hi || land < lo) {
        if (++turns > 2 || hi - lo < 130 * u) break;
        d = -d;
        jump = low;
        foreach (Buddy b in AB) {
          b.dir = d;
          b.P.turn = 46;
        }
        Either.SayV("frog.turn");
        yield return 1.8f;
        continue;
      }
      if (n == 5) {
        FaceBoth(40);
        Either.SayV("frog.mid");
        yield return Puffed(Rnd(2.5, 4.5));
        if (!Together) break;
      }
      low.dir = d;
      low.P.turn = 46;
      low.P.loaf = 0.75f;
      low.P.lean = 4;
      low.P.q = -0.1f;
      low.P.eyes = n > 3 ? "strain" : "closed";
      jump.P.loaf = 0;
      jump.P.q = 0;
      jump.P.eyes = null;
      jump.dir = d;
      if (Math.Abs(jump.X - (low.X - d * 38 * u)) > 4 * u)
        yield return AsOf(jump, jump.Go(low.X - d * 38 * u, "trot"));
      else yield return 0.25f;
      if (!Together) break;
      jump.dir = d;
      jump.P.turn = 50;
      jump.P.hip = 1.5f;
      jump.P.q = -0.15f;
      jump.P.a0 = jump.P.a1 = -0.7f;
      yield return 0.22f;
      if (!Together) break;
      jump.P.hip = 3;
      jump.P.q = 0;
      jump.P.a0 = jump.P.a1 = 1.6f;
      float ap = 62 * s, vy = (float)Math.Sqrt(2 * 1000 * s * ap), T = 2 * vy / (1000 * s);
      cb = jump;
      Dust(jump.X, jump.Y, 3, s);
      jump.Jolt(6, 0);
      jump.Leap((land - jump.X) / T, -vy);
      double t0 = tNow;
      bool pushed = false;
      while (jump.surf == "air") {
        float k = (float)((tNow - t0) / T);
        jump.P.splay = k > 0.2f && k < 0.8f ? 1 : 0;
        if (!pushed && k > 0.4f) {
          pushed = true;
          low.Jolt(-7, 0);
        }
        jump.P.a0 = jump.P.a1 = k > 0.25f && k < 0.6f ? -0.6f : 1.2f;
        yield return null;
      }
      cb = A;
      jump.P.splay = 0;
      jump.P.a0 = jump.P.a1 = 0;
      low.P.loaf = 0;
      low.P.lean = 0;
      low.P.q = 0;
      low.P.eyes = null;
      n++;
      jump = low;
      yield return Rnd(0.15, 0.45);
    }
    foreach (Buddy b in AB) {
      b.P.loaf = b.P.splay = b.P.lean = b.P.q = 0;
      b.P.eyes = null;
      b.P.hip = 3;
    }
    if (!Together) yield break;
    yield return 0.3f;
    FaceBoth(40);
    B.P.eyes = A.P.eyes = "happy";
    Buddy e = Either;
    if (Chance(0.35)) e.SayV("frog.end", 0, n);
    else e.SayV("frog.good");
    yield return 2.2f;
    yield return Puffed(2.5);
    A.P.eyes = B.P.eyes = null;
  }
  // one round of tug of war with a real rope; somebody ends up on the floor
  IEnumerator Pull() {
    won = null;
    yield return Meet(56 * u, "walk");
    if (!Together) yield break;
    FaceBoth(50);
    A.P.a1 = B.P.a1 = 0.6f;
    A.P.f1 = B.P.f1 = 3;
    yield return 0.7f;
    if (!Together) yield break;
    float len = Math.Abs(A.Hand(1).x - B.Hand(1).x) + 1 * u;
    A.RopeOn(A.Hand(1), B.Hand(1), len + 6 * u, 12);
    A.rope.reel = -1;
    Buddy w = Either, l = Other(w);
    double t0 = tNow, dur = Rnd(5, 8.5);
    float v = 0;
    try {
      while (tNow - t0 < dur && Together) {
        float e = (float)(tNow - t0), k = e / (float)dur, pullA =
            (float)(Math.Sin(e * 3.1) + 0.6 * Math.Sin(e * 5.3 + 1)), dirW = w.X < l.X ? -1 : 1;
        v += ((pullA * 30 + dirW * k * k * 26) * s - v) * Math.Min(1, dtNow * 6);
        A.VX = B.VX = v;
        A.goalX = B.goalX = float.NaN;
        foreach (Buddy b in AB) {
          bool mine = v * -b.dir > 0;
          b.P.turn = 54;
          b.P.lean = mine ? -20 : -9;
          b.P.hip = mine ? 2 : 2.7f;
          b.P.eyes = "strain";
          b.P.a1 = 0.7f;
          b.P.a0 = 0.6f;
          b.P.f1 = 3;
          b.P.f0 = 2.4f;
          b.P.sweat = e > 2;
          if (Chance(0.04)) {
            cb = b;
            Puff(b.X - b.dir * 5 * u, b.Y, b.dir, s);
            cb = A;
          }
        }
        A.RopeLen(len);
        A.rope.a = A.Hand(1);
        A.rope.b = B.Hand(1);
        if (e > 1 && Ready("tugsay", 3.2)) {
          Used("tugsay");
          Either.SayV("tug.pull");
        }
        yield return null;
      }
      if (!Together) yield break;
      w.Jolt(3, 0);
      l.P.eyes = "big";
      l.P.lean = 16;
      l.P.a0 = l.P.a1 = 2;
      float d = w.X < l.X ? -1 : 1;
      l.Leap(d * 190 * s, -190 * s);
      w.P.lean = -26;
      w.VX = d * 150 * s;
      while (l.surf == "air") {
        A.rope.a = A.Hand(1);
        A.rope.b = B.Hand(1);
        yield return null;
      }
    } finally {
      A.rope.on = false;
    }
    if (!Together) yield break;
    won = w;
    cb = l;
    l.roll = 88 * l.dir;
    l.P.eyes = "x";
    Dust(l.X, l.Y, 7, s);
    l.Jolt(-8, -30);
    cb = A;
    w.P.lean = 0;
    w.P.sweat = l.P.sweat = false;
    w.P.eyes = "happy";
    w.P.a0 = w.P.a1 = 2.2f;
    w.P.hip = 3;
    w.P.f0 = w.P.f1 = 0;
    w.SayV("tug.win", 1);
    yield return 1.6f;
    l.P.a0 = l.P.a1 = -0.8f;
    l.P.f0 = l.P.f1 = 1.5f;
    l.roll = 0;
    yield return 0.5f;
    l.roll = float.NaN;
    l.P.eyes = "grumpy";
    l.P.hip = 3;
    l.P.lean = 0;
    l.P.a0 = l.P.a1 = l.P.f0 = l.P.f1 = 0;
    w.P.a0 = w.P.a1 = 0;
    w.P.eyes = null;
    yield return 0.7f;
  }
  // best of three
  IEnumerator Tug() {
    yield return Meet(60 * u, "walk");
    if (!Together) yield break;
    Either.SayV("tug.start");
    yield return 1.8f;
    int a = 0, b = 0;
    while (a < 2 && b < 2 && Together) {
      yield return Pull();
      if (won == null || !Together) yield break;
      if (won == A) a++;
      else b++;
      Buddy l = Other(won);
      if (a < 2 && b < 2) {
        l.SayV("tug.again");
        yield return 1.8f;
        l.P.eyes = null;
        yield return Puffed(Rnd(2.5, 4.5));
      }
    }
    if (!Together) yield break;
    Buddy w = a > b ? A : B;
    Other(w).SayV("tug.lose");
    yield return 2.2f;
    Other(w).P.eyes = null;
    yield return Meet(20 * u, "walk");
    if (!Together) yield break;
    yield return Hug();
  }
  // to and fro; now and then one keeps his foot on it and gets his breath back
  IEnumerator PassBall() {
    Buddy f = Either;
    f.SayV("pass.start");
    yield return 1.6f;
    if (!Together) yield break;
    yield return Apart(66 * u, "trot");
    if (!Together) yield break;
    Toy b = AddToy("ball", A.X + A.dir * 9 * u, groundY);
    b.size = 2.8f;
    b.life = 200;
    b.rest = true;
    yield return 0.7f;
    Buddy k = A;
    int n = rnd.Next(14, 23), done = 0, rest = rnd.Next(5, 8);
    for (int i = 0; i < n && Together; i++) {
      Buddy r = Other(k);
      double t0 = tNow;
      while (tNow - t0 < 5 && Together) {
        float want = Cl(b.x - k.dir * 8.5f * u, GroundMin(), GroundMax());
        if (Math.Abs(want - k.X) < 7 * s && b.y > groundY - 12 * u) break;
        k.Walkish();
        k.SetGait("trot");
        k.goalX = want;
        k.backwards = (want - k.X) * k.dir < 0;
        yield return null;
      }
      k.goalX = float.NaN;
      k.backwards = false;
      if (!Together) break;
      // no foot at the ball: no kick
      if (Math.Abs(b.x - k.X) > 11 * u || b.y < groundY - 14 * u) {
        k.P.eyes = "sad";
        k.SayV("pass.lost");
        yield return 1.8f;
        k.P.eyes = null;
        break;
      }
      if (i == rest) {
        rest += rnd.Next(5, 8);
        b.vx = 0;
        b.rest = true;
        k.P.turn = 48;
        k.P.f1 = 1;
        k.SayV("pass.rest");
        double e = tNow + Rnd(3, 5.5);
        while (tNow < e && Together) {
          k.P.q = 0.03f * (float)Math.Sin(tNow * 5.5);
          r.P.q = 0.03f * (float)Math.Sin(tNow * 5);
          r.P.lx = r.dir;
          yield return null;
        }
        k.P.q = r.P.q = 0;
        k.P.f1 = 0;
        r.P.lx = 0;
        if (!Together) break;
        if (Math.Abs(b.x - k.X) > 11 * u) {
          i--;
          continue;
        }
      }
      k.P.turn = 50;
      k.P.lean = -9;
      k.P.f1 = -1;
      yield return 0.12f;
      if (Math.Abs(b.x - k.X) > 12 * u) {
        k.P.lean = 0;
        k.P.f1 = 0;
        i--;
        continue;
      }
      k.P.lean = 11;
      k.Jolt(3, 0);
      done++;
      bool high = Chance(0.45);
      float T = high ? Rnd(0.75, 0.95) : Rnd(0.5, 0.62), tx = r.X + r.dir * 8.5f * u;
      b.rest = false;
      b.y = Math.Min(b.y, groundY - 2);
      b.vx = (tx - b.x) / T;
      b.vy = -500 * s * T;
      bool bonk = high && Chance(0.25);
      if (bonk) b.vx = (r.X + r.dir * 3 * u - b.x) / (T * 0.8f);
      Puff(k.X + k.dir * 6 * u, k.Y, k.dir, s);
      yield return 0.2f;
      k.P.lean = 0;
      k.P.f1 = 0;
      t0 = tNow;
      while (tNow - t0 < 1.4 && Together) {
        r.P.lx = r.dir;
        r.P.ly = Cl((b.y - r.Centre.y) / (60 * s), -1, 1);
        if (bonk && Math.Abs(b.x - r.X) < 9 * u && b.y > r.Head.y - 2 * u) {
          b.vx = r.dir * 90 * s;
          b.vy = -260 * s;
          r.Jolt(-9, -20);
          r.P.eyes = "x";
          cb = r;
          Spark(r.Head.x, r.Head.y, 5);
          cb = A;
          r.SayV("pass.bonk");
          yield return 1.0f;
          r.P.eyes = null;
          break;
        }
        if (Math.Abs(b.x - r.X) < 10.5f * u && b.y > groundY - 9 * u) {
          b.vx *= 0.25f;
          r.P.f1 = 1;
          break;
        }
        yield return null;
      }
      r.P.lx = r.P.ly = 0;
      k = r;
      if (Chance(0.3)) yield return Rnd(0.3, 1.2);
      r.P.f1 = 0;
    }
    b.life = (float)(tNow - b.t0) + 1.4f;
    if (!Together) yield break;
    if (done > 5) {
      A.P.eyes = B.P.eyes = "happy";
      if (Chance(0.35)) Either.SayV("pass.end", 0, done);
      else Either.SayV("pass.good");
      yield return 2.2f;
    }
    yield return Puffed(2);
    A.P.eyes = B.P.eyes = null;
  }
  // one hides in the house, the other one looks everywhere else first
  IEnumerator HideSeek() {
    yield return Meet(40 * u, "walk");
    if (!Together) yield break;
    B.SayV("hide.start");
    yield return 2.0f;
    B.P.turn = 180;
    B.P.eyes = "closed";
    float hx = homeX;
    yield return Par(HideA(), CountB());
    if (A.surf != "inside" || B.surf != "ground" || Split) yield break;
    B.P.turn = 10;
    B.P.eyes = "big";
    B.SayV("hide.ready", 1);
    yield return 1.6f;
    B.P.eyes = null;
    int wrong = rnd.Next(2, 4), d = B.X < hx ? -1 : 1;
    // something rattled
    for (int i = 0; i < wrong; i++) {
      float to = Cl(B.X + (i % 2 == 0 ? d : -d) * Rnd(130, 280) * s, GroundMin(), GroundMax());
      if (Math.Abs(to - hx) < 34 * u) to = Cl(hx + d * 50 * u, GroundMin(), GroundMax());
      if (Math.Abs(to - B.X) > 40 * s) yield return AsB(B.Go(to, "walk"));
      if (B.surf != "ground" || A.surf != "inside" || Split) yield break;
      B.P.turn = 44;
      if (i % 2 == 0) {
        B.P.lean = 10;
        B.P.ly = 0.8f;
      } else {
        B.P.ly = -0.9f;
        B.P.hip = 3.5f;
      }
      yield return 1.0f;
      B.SayV("hide.no");
      yield return 1.2f;
      B.P.lean = 0;
      B.P.ly = 0;
      B.P.hip = 3;
      if (i == wrong - 2) {
        homeBump = tNow;
        yield return 0.3f;
        B.P.eyes = "big";
        yield return 0.9f;
        B.P.eyes = null;
      }
    }
    int sd = B.X < hx ? -1 : 1;
    yield return AsB(B.Go(hx + sd * 26 * u, "sneak"));
    if (B.surf != "ground" || A.surf != "inside" || Split) yield break;
    B.dir = -sd;
    B.P.turn = 48;
    B.P.eyes = "sly";
    yield return 1.2f;
    homeBump = tNow;
    B.P.a1 = 1.2f;
    B.P.f1 = 3;
    yield return 0.15f;
    B.P.f1 = 1;
    yield return 0.16f;
    homeBump = tNow;
    B.P.f1 = 3;
    yield return 0.3f;
    B.P.a1 = B.P.f1 = 0;
    B.P.eyes = "happy";
    B.SayV("hide.found", 1);
    yield return 1.4f;
    if (A.surf != "inside" || Split) yield break;
    yield return A.ComeOut();
    if (!Together) yield break;
    FaceBoth(46);
    A.SayV("hide.how");
    yield return 2.2f;
    B.P.eyes = null;
  }
  IEnumerator HideA() {
    yield return 0.3f;
    A.P.eyes = "sly";
    yield return A.GoInside();
    homeSleep = false;
  }
  IEnumerator CountB() {
    double t0 = tNow;
    int n = 1;
    while (A.surf != "inside" && tNow - t0 < 16 || n < 5) {
      B.P.turn = 180;
      B.P.eyes = "closed";
      B.Hush();
      B.Say(n == 7 ? "7... no wait... 7" : n + "...");
      n++;
      yield return 1.05f;
    }
  }
  // a present for the other one: shaking, guessing, opening
  IEnumerator GiftTwo() {
    yield return Meet(60 * u, "walk");
    if (!Together) yield break;
    B.P.over = "present";
    B.P.a0 = B.P.a1 = 2.4f;
    B.Jolt(4, 0);
    B.SayV("gift.here");
    A.P.eyes = "star";
    yield return 1.8f;
    if (!Together) {
      B.P.over = null;
      yield break;
    }
    yield return AsB(B.Carry(A.X + A.dir * 26 * u, "present"));
    if (!Together) {
      B.P.over = null;
      yield break;
    }
    FaceBoth(46);
    B.P.hip = 1.5f;
    B.P.lean = 8;
    yield return 0.25f;
    B.P.over = null;
    B.P.a0 = B.P.a1 = 0;
    Toy g = AddToy("present", (A.X + B.X) / 2, groundY);
    g.life = 90;
    yield return 0.6f;
    B.P.hip = 3;
    B.P.lean = 0;
    A.P.eyes = null;
    int n = rnd.Next(1, 4);
    for (int i = 0; i < n && Together; i++) {
      A.P.a1 = 0.6f;
      A.P.f1 = 3;
      A.P.lean = 5;
      g.shake = 1;
      yield return 1.1f;
      A.P.a1 = 1.4f;
      A.P.f1 = 1.5f;
      A.P.lean = 0;
      A.P.ly = -0.5f;
      A.SayV("gift.guess");
      yield return 1.9f;
      B.P.lx = -0.7f * B.dir;
      yield return 0.35f;
      B.P.lx = 0.7f * B.dir;
      yield return 0.35f;
      B.P.lx = 0;
      if (i == n - 1) {
        B.SayV("gift.open");
        yield return 1.5f;
      }
      A.P.a1 = A.P.f1 = 0;
      A.P.ly = 0;
      yield return 0.3f;
    }
    if (!Together) yield break;
    A.P.a1 = 0.6f;
    A.P.f1 = 3;
    g.shake = 1;
    yield return 1.0f;
    g.life = 0;
    A.P.a1 = A.P.f1 = 0;
    Confetti(g.x, groundY - 9 * u, 24);
    string[] x = { "mitten", "bell", "bauble", "cane", "ginger", "flake", "sock" };
    Treasure tr = null;
    foreach (string i in x)
      if (!LifeOn || !Life.Has(i)) {
        tr = Treasure.Get(i);
        break;
      }
    if (tr == null) tr = Treasure.Get("sock");
    if (LifeOn) {
      Life.Find(tr.id);
      Life.Note("found", tr.id, 1);
      Life.Bump("gifts", 1);
    }
    A.P.over = "t:" + tr.id;
    A.P.a0 = A.P.a1 = 2.4f;
    A.P.turn = 6;
    A.P.eyes = "star";
    A.Say(tr.id == "sock" ? "a sock!! just one!" : tr.say, 1);
    yield return 2.6f;
    A.P.over = null;
    A.P.a0 = A.P.a1 = 0;
    A.P.eyes = "happy";
    if (!Together) yield break;
    FaceBoth(46);
    A.SayV("gift.thanks");
    yield return 1.8f;
    if (!Together) yield break;
    yield return Hug();
  }
}

partial class Buddy {
  public void LookMouse() {
    if (Fresh) LookCursor(false);
    else P.lx = P.ly = 0;
  }
  public IEnumerator ShakeOff() { return Shake(); }
}
