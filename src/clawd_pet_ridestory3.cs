// Clawd the desktop pet: the stories with a ride in them, last part: soap bubble, pigeon, space hopper, digging. How these things
// move is in clawd_pet_rideacts2.cs, what he says in clawd_pet_words_play2.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= soap bubble =================
  // a small bubble that he watches: f says where it is (k = 0..1), face what he does meanwhile. At the end it is gone, plop
  IEnumerator Bubble1(float x, float y, float size, float sec, Func<float, V> f, Action<float> face) {
    PFx b1 = null;
    K.At(this, delegate {
      b1 = K.Fx("bubble", x, y);
      b1.size = size;
      b1.life = 30;
    });
    yield return For(sec, delegate(float k) {
      V p = f(k);
      b1.x = p.x;
      b1.y = p.y;
      LookAt(p.x, p.y, false);
      if (face != null) face(k);
    });
    V z = new V(b1.x, b1.y);
    b1.t0 = -999;
    K.At(this, delegate {
      PFx o = K.Fx("ring", z.x, z.y);
      o.life = 0.18f;
      o.size = 0.25f * size;
      o.col = Color.FromArgb(200, 240, 255);
      for (int i = 0; i < 6; i++) {
        PFx g1 = K.Fx("drop", z.x, z.y);
        g1.px = e;
        g1.vx = Rnd(-50, 50) * s;
        g1.vy = Rnd(-60, 10) * s;
        g1.g = 420 * s;
        g1.life = 0.4f;
      }
    });
  }
  // blows into the ring: the bubble b grows from r0 to r1 with one breath
  IEnumerator Blow(Soap b, float r1, float sec) {
    P.puff = true;
    P.lean = -5;
    yield return 0.28f;
    P.puff = false;
    P.mouth = "o";
    P.lean = 7;
    float r0 = b.r;
    double t1 = Now;
    while (Now - t1 < sec) {
      float k = (float)((Now - t1) / sec);
      b.r = Lerp(r0, r1, Ease(k));
      V hn = Hand(1);
      b.x = hn.x + dir * (b.r * b.k + 2.6f * b.k);
      b.y = Math.Min(hn.y - 5 * b.k, Y - b.r * b.k) + 18 * b.k;
      b.landY = Y;
      b.wobV += Rnd(-0.6, 0.6);
      yield return null;
    }
    P.mouth = null;
  }
  public IEnumerator S_Soap() {
    // 0 it bursts up there, 1 he has to sneeze in it, 2 it comes down and bounces, with him inside
    if (!OnSurf) yield break;
    Goal sp = FarSpot(300, 40, 0.4, 0.2);
    if (!sp.Win && sp.m == mon) sp.x = Cl(sp.x, X - 620 * s, X + 620 * s);
    Soap b = null;
    int way = Way(3);
    double t0;
    try {
      yield return LookTo(sp);
      P.lx = P.ly = 0;
      yield return RoomFor(20, 44);
      if (!OnSurf) yield break;
      P.turn = 40;
      yield return Fetch(1, "wand");
      // the first one is as big as a pea. It comes back to look at him, sits down on his nose, and plop
      P.turn = 44;
      P.a1 = 1.0f;
      P.f1 = 2.2f;
      yield return 0.4f;
      P.puff = true;
      P.lean = -4;
      yield return 0.35f;
      P.puff = false;
      P.mouth = "o";
      P.lean = 6;
      V w0 = Hand(1);
      float wx = w0.x + dir * 3 * u, wy = w0.y - 5 * u;
      yield return Bubble1(wx, wy, 0.6f, 2.8f, delegate(float k) {
        V no = OnBody(8.5f, -6.5f);
        float q1 = Ease(Cl(k * 1.35f - 0.1f, 0, 1));
        return new V(Lerp(wx, no.x, q1), Lerp(wy, no.y, q1) - 8 * u * Sin2(q1 * 3.14159));
      }, delegate(float k) {
        if (k > 0.12f) {
          P.mouth = null;
          P.lean = 0;
        }
        P.eyes = k > 0.65f ? "big" : null;
      });
      P.eyes = "closed";
      q.v += 4;
      yield return 0.5f;
      P.lx = P.ly = 0;
      P.eyes = null;
      yield return 0.3f;
      SayX("soap.small");
      yield return 1.9f;
      if (!OnSurf) yield break;
      // the second one gets as big as his head, and leaves without him
      b = new Soap(this);
      b.sz = FORE;
      b.r = 1.5f;
      b.dir = dir;
      for (int i = 0; i < 2; i++) {
        yield return Blow(b, 5 + i * 3.4f, 0.5f);
        if (!OnSurf) yield break;
      }
      P.lean = 0;
      P.eyes = "star";
      float x2 = b.x, y2 = b.y;
      int d2 = dir;
      b.wobV += 4;
      bool up = false;
      t0 = Now;
      while (Now - t0 < 3.2 && OnSurf) {
        float k = (float)(Now - t0);
        b.x = x2 + d2 * (6 * k + 2 * Sin2(k * 2.4)) * u;
        b.y = y2 - (3 * k + 4.6f * k * k) * u;
        b.landY = Y;
        V m1 = b.Mid;
        LookAt(m1.x, m1.y, false);
        P.a0 = P.a1 = Cl(k * 1.4f, 0, 2.3f);
        if (k > 1.2f && !up) {
          up = true;
          Hop(9);
        }
        P.eyes = k < 1 ? "star" : k < 2 ? "big" : "sad";
        yield return null;
      }
      b.Pop();
      b.End();
      b = null;
      P.a0 = P.a1 = 0;
      yield return 0.35f;
      if (!OnSurf) yield break;
      P.lx = P.ly = 0;
      yield return Sigh();
      if (!OnSurf) yield break;
      // now with all the air there is: it gets bigger than he is, and it swallows him
      yield return Breath(1);
      P.turn = 44;
      P.a1 = 1.0f;
      P.f1 = 2.2f;
      yield return 0.25f;
      act.prio = 2;
      b = new Soap(this);
      b.r = 1.5f;
      b.dir = dir;
      for (int i = 0; i < 5; i++) {
        yield return Blow(b, 5 + i * 3.25f, 0.46f);
        if (!OnSurf) yield break;
      }
      P.lean = 0;
      P.f1 = 1;
      P.a1 = 0.6f;
      P.eyes = "big";
      yield return 0.45f;
      if (!OnSurf) yield break;
      float X0 = X, Y0 = Y, bx0 = b.x;
      int d0 = dir;
      t0 = Now;
      Lift();
      while (Now - t0 < 0.28) {
        float k = Ease((float)((Now - t0) / 0.28));
        b.x = Lerp(bx0, X0 + d0 * 4 * u, k);
        V m = b.Mid;
        X = Lerp(X0, m.x, k);
        Y = Lerp(Y0, m.y + 8.5f * u, k);
        yield return null;
      }
      b.wobV += 5;
      q.v += 6;
      K.At(this, delegate { K.Spark(X, Head.y, 4); });
      float y0 = b.y;
      t0 = Now;
      while (Now - t0 < 1.0) {
        InSoap(b, 0.3f);
        P.turn = Now - t0 < 0.5 ? 40 : -40;
        b.y = y0;
        yield return null;
      }
      SayX("soap.big");
      // walks along inside it like a hamster in its wheel
      b.landY = Y0;
      P.eyes = "happy";
      float v = 0;
      dir = sp.x >= b.x ? 1 : -1;
      t0 = Now;
      while (Now - t0 < 2.8) {
        v += (62 * s - v) * Math.Min(1, K.dtNow * 2);
        b.x = Cl(b.x + dir * v * K.dtNow, mon.Min + 14 * u, mon.Max - 14 * u);
        b.spin += dir * v / s * K.dtNow * 0.05f;
        b.wob = 0.03f * Sin2(Now * 12);
        b.y = y0;
        InSoap(b, 0.3f);
        if (footOn == null) footOn = new V[4];
        for (int i = 0; i < 4; i++) {
          double a = Now * 13 + i * 1.6;
          footOn[i] = Hips + new V((i - 1.5f) * 2.6f * u + 1.0f * u * Sin2(a),
              (2.6f - 0.9f * Math.Max(0, (float)Math.Cos(a))) * u);
        }
        P.turn = 46;
        P.bx = 0.2f * Sin2(Now * 13);
        yield return null;
      }
      footOn = null;
      P.bx = 0;
      b.landY = float.NaN;
      P.eyes = "big";
      P.ly = 1;
      b.vx = dir * v;
      float cy = Math.Max(mon.scr.Top + 40 * b.k + 10, Cruise(sp, 26, 46));
      yield return SoapFly(b, sp, cy, 60, 3.4);
      bool hit = Poked(b);
      if (!hit) {
        SayX("soap.fly");
        yield return SoapFly(b, sp, cy, 80, 8);
        hit = Poked(b);
      }
      // plop. He stands in the air for a moment, then he falls
      if (hit || way == 0) {
        if (!hit) {
          t0 = Now;
          while (Now - t0 < 0.6) {
            InSoap(b, 1);
            b.wobV += Rnd(-1, 1);
            yield return null;
          }
        }
        yield return SoapPop(b, true);
        b = null;
        if (!OnSurf) yield break;
        act.prio = 1;
        P.turn = 0;
        P.eyes = null;
        yield return 0.5f;
        if (hit) {
          yield return LookCursorAt("grumpy");
          SayX("soap.hit");
          yield return 1.8f;
        } else {
          yield return Shake();
          SayX("soap.pop");
          yield return 2.0f;
        }
      }
      // he pokes it from inside. It only stretches. And again. Then his nose tickles
      else if (way == 1) {
        for (int i = 0; i < 3; i++) {
          yield return SoapPush(b, i % 2 == 0 ? dir : -dir, 0.75f, 6 + i * 2);
          P.eyes = i < 2 ? "grumpy" : "half";
          double t1 = Now;
          while (Now - t1 < 0.5) {
            InSoap(b, 1);
            yield return null;
          }
        }
        P.turn = 14;
        P.eyes = "closed";
        t0 = Now;
        while (Now - t0 < 1.9) {
          float k = (float)(Now - t0), k1 = k < 0.7f ? k / 0.7f * 0.6f : k < 1.0f ? 0.25f : 0.25f +
              (k - 1.0f) / 0.9f * 0.75f;
          InSoap(b, 1);
          P.lean = -10 * k1;
          P.mouth = "o";
          P.a0 = P.a1 = 0.5f + k1 * 0.5f;
          P.q = 0.06f * k1;
          yield return null;
        }
        P.q = 0;
        P.mouth = null;
        P.lean = 14;
        q.v -= 6;
        yield return SoapPop(b, false);
        b = null;
        if (!OnSurf) yield break;
        act.prio = 1;
        P.eyes = null;
        yield return 0.6f;
        yield return Scratch(0.7f);
        SayX("soap.sneeze");
        yield return 2.0f;
      }
      // it comes down, bounces with him tumbling about inside, then bursts
      else {
        sp.Fresh();
        b.landY = sp.y;
        float vy = 30 * s, rot0 = 0, hop = 280 * s, dx = Chance(0.5) ? 1 : -1;
        int n = 0;
        P.eyes = "big";
        while (n < 6) {
          vy += 420 * s * K.dtNow;
          b.y += vy * K.dtNow;
          b.x = Cl(b.x + dx * 60 * s * K.dtNow, mon.Min + 14 * u, mon.Max - 14 * u);
          if (sp.Win) b.x = Cl(b.x, sp.x - 14 * u, sp.x + 14 * u);
          if (n > 0) rot0 += dx * 330 * K.dtNow;
          b.tilt = 0;
          InSoap(b, 0);
          TurnTo(rot0);
          P.lean = rot0 * dir;
          P.a0 = 1.6f + Sin2(Now * 20);
          P.a1 = 1.6f - Sin2(Now * 20);
          if (b.y >= sp.y) {
            b.y = sp.y;
            n++;
            vy = -hop;
            hop *= 0.78f;
            b.wobV += 3.2f;
            q.v -= 3;
          }
          yield return null;
        }
        TurnTo(0);
        P.lean = 0;
        P.a0 = P.a1 = 0;
        b.Pop();
        b.End();
        b = null;
        Y = sp.y;
        if (!Down1(sp.h, 4)) {
          Drop0(0, 0);
          yield return Falling(null);
          yield break;
        }
        act.prio = 1;
        yield return Dizzy(1.8);
        if (!OnSurf) yield break;
        SayX("soap.dizzy");
        yield return 1.9f;
      }
      if (!OnSurf) yield break;
      // the ring? It has had enough, away with it. And one last bubble comes out of him, all by itself
      P.a0 = P.a1 = 0;
      P.turn = 30;
      P.lx = 0;
      P.ly = 0.5f;
      P.a1 = 0.9f;
      P.f1 = 2;
      yield return 0.6f;
      P.ly = 0;
      yield return Stow(1);
      if (!OnSurf || hit) yield break;
      P.turn = 30;
      yield return 0.5f;
      P.eyes = "big";
      q.v += 5;
      P.mouth = "o";
      V m0 = OnBody(8.5f, -4.5f);
      int d3 = dir;
      yield return 0.12f;
      yield return Bubble1(m0.x, m0.y, 0.8f, 2.4f, delegate(float k) {
        return new V(m0.x + d3 * (3 + 7 * k + Sin2(k * 9)) * u, m0.y - 26 * k * u);
      }, delegate(float k) {
        P.mouth = k < 0.12f ? "o" : null;
        P.eyes = k < 0.35f ? "big" : null;
      });
      P.lx = P.ly = 0;
      P.eyes = "happy";
      yield return 0.8f;
      P.eyes = null;
    } finally {
      P.eyes = null;
      P.mouth = null;
      P.puff = false;
      P.h1 = null;
      footOn = null;
      soapX = 0;
      NoHands();
      if (b != null) b.Let();
    }
  }

  // ================= pigeon =================
  public IEnumerator S_Pigeon() {
    // 0 a good flight, 1 it sees a crumb down there, 2 he is too heavy and it walks
    if (!OnSurf || SurfMax() - SurfMin() < 70 * u) yield break;
    Goal sp = FarSpot(460, 40, 0.5, 0.35);
    Pigeon g = null;
    int way = Way(3);
    double t0;
    try {
      // he whistles. Nobody comes. He whistles with both paws
      yield return LookTo(sp);
      P.lx = P.ly = 0;
      yield return RoomFor(40, 40);
      if (!OnSurf) yield break;
      yield return Whistle(1.5f);
      yield return Await(X, mon.scr.Top, 2.4f);
      if (!OnSurf) yield break;
      SayX("pigeon.call");
      yield return 1.7f;
      P.turn = 14;
      P.q = 0.08f;
      P.ly = -0.5f;
      yield return 0.5f;
      P.eyes = "strain";
      P.mouth = "o";
      P.q = -0.05f;
      for (int i = 0; i < 4; i++) {
        HandsTo(7, -5, 5);
        q.v += 2;
        V nt = OnBody(8, -9);
        Note(nt.x, nt.y, dir * Rnd(20, 60) * s);
        yield return 0.2f;
      }
      P.on0 = P.on1 = P.front = false;
      P.mouth = null;
      P.eyes = null;
      P.q = 0;
      yield return 0.7f;
      P.ly = -0.9f;
      yield return 0.5f;
      P.eyes = "happy";
      int side = X + 60 * u > SurfMax() ? -1 : X - 60 * u < SurfMin() ? 1 : Chance(0.5) ? 1 : -1;
      dir = side;
      g = new Pigeon(this);
      g.sz = FORE;
      Goal at = surf == "win" ? new Goal(K, K.FindPlat(winH, X), X + side * 32 * u)
          : new Goal(K, mon, X + side * 32 * u);
      yield return PigeonIn(g, at, -side);
      if (!OnSurf) yield break;
      P.ly = P.lx = 0;
      P.eyes = null;
      yield return 0.5f;
      // the fare. A crumb? It looks the other way
      yield return PigeonStep(g, X + side * 25 * u);
      g.dir = -side;
      yield return 0.3f;
      g.stretch = 0.6f;
      yield return 0.6f;
      g.stretch = 0;
      dir = side;
      P.turn = 44;
      yield return Fetch(1, "crumb0");
      P.a1 = 1.0f;
      P.f1 = 3;
      g.stretch = 0.3f;
      yield return 0.8f;
      g.stretch = 0;
      g.dir = side;
      yield return 0.4f;
      P.eyes = "big";
      yield return 0.6f;
      if (!OnSurf) yield break;
      SayX("pigeon.fare");
      yield return 2.0f;
      P.eyes = null;
      yield return Stow(1);
      if (!OnSurf) yield break;
      // a whole cookie? That is something else
      P.eyes = "half";
      yield return 0.5f;
      yield return Fetch(1, "cookie");
      P.amt = 1;
      P.a1 = 1.0f;
      P.f1 = 3;
      P.eyes = null;
      yield return 0.35f;
      g.dir = -side;
      g.stretch = 0.8f;
      yield return 0.5f;
      yield return For(0.5, delegate(float k) { g.bob = 1.6f * Sin2(k * 18); });
      g.bob = 0;
      g.stretch = 0;
      for (int i = 0; i < 4; i++) {
        yield return For(0.2, delegate(float k) { g.peck = 0.3f * Sin2(k * 3.14159); });
        V ck = Hand(1);
        K.At(this, delegate {
          for (int j = 0; j < 3; j++) {
            PFx f = K.Fx("crumb", ck.x + dir * 2 * u, ck.y);
            f.px = e;
            f.vx = Rnd(-50, 50) * s;
            f.vy = -Rnd(20, 90) * s;
            f.g = 700 * s;
            f.floor = Y - 1;
            f.life = 0.8f;
            f.col = Ink.H("#C68A4C");
          }
        });
        P.amt = 1 - (i + 1) * 0.25f;
        if (i == 3) P.h1 = null;
        q.v += 1;
        yield return 0.12f;
      }
      g.peck = 0;
      P.amt = 1;
      P.a1 = P.f1 = 0;
      g.puffed = 0.8f;
      yield return 0.7f;
      g.puffed = 0;
      if (!OnSurf) yield break;
      act.prio = 2;
      yield return HopIn(g, Pigeon.SX, Pigeon.SY);
      if (surf != "wall") yield break;
      g.stretch = -0.5f;
      g.puffed = 0.6f;
      t0 = Now;
      while (Now - t0 < 0.7) {
        OnPigeon(g, 0);
        P.eyes = "happy";
        yield return null;
      }
      g.stretch = 0;
      g.puffed = 0;
      P.eyes = null;
      g.dir = sp.x >= g.x ? 1 : -1;
      // a few steps to run up
      float rx = Cl(g.x + g.dir * 26 * u, mon.Min + 20 * u, mon.Max - 20 * u);
      if (!sp.Win && g.y > mon.ground - 2 * u) {
        while (Math.Abs(rx - g.x) > 3) {
          g.x += Cl(rx - g.x, -86 * s * K.dtNow, 86 * s * K.dtNow);
          g.walk += K.dtNow * 17;
          g.bob = 1.8f * Sin2(g.walk * 2);
          OnPigeon(g, 4 * Sin2(g.walk));
          P.eyes = "strain";
          yield return null;
        }
        g.bob = 0;
        P.eyes = null;
      }
      g.fly = true;
      g.landY = float.NaN;
      g.vy = -160 * s;
      K.Dust(g.x, g.y, 9, s);
      float cy = Cruise(sp, 30, 60);
      // a crumb down there! Down it goes, no matter who sits on it
      if (way == 1) {
        Goal mid = new Goal(K, mon, Lerp(g.x, sp.x, 0.55f));
        yield return PigeonGo(g, mid, cy, 210, 30 * u, 1.8);
        SayX("pigeon.fly");
        yield return PigeonGo(g, mid, cy, 240, 30 * u, 7);
        int d = g.dir;
        float cx = Cl(g.x + d * 44 * u, mon.Min + 20 * u, mon.Max - 20 * u);
        Thing cr = new Thing(this, "crumb0", cx + d * 13 * u, mon.ground);
        g.stretch = 0.5f;
        t0 = Now;
        while (Now - t0 < 0.6) {
          g.Fly(g.x, cy, K.dtNow, 60 * s);
          OnPigeon(g, 0);
          yield return null;
        }
        K.At(this, delegate {
          PFx bg = K.Fx("bang", g.x + d * 16 * u, g.y - 32 * u);
          bg.vy = -10 * s;
        });
        P.eyes = "big";
        t0 = Now;
        float vy = 0;
        while (g.y < mon.ground - u && Now - t0 < 4) {
          vy = Math.Min(620 * s, vy + 1100 * s * K.dtNow);
          g.y += vy * K.dtNow;
          g.x += (cx - g.x) * Math.Min(1, K.dtNow * 3);
          g.tilt = Cl(vy / s * 0.09f, 0, 46) * d;
          g.flap = 4;
          OnPigeon(g, 0);
          P.a0 = P.a1 = 2.3f;
          P.mouth = "open";
          yield return null;
        }
        P.mouth = null;
        g.y = mon.ground;
        g.landY = g.y;
        g.fly = false;
        g.stretch = 0;
        g.tilt = 0;
        q.v -= 8;
        K.Dust(g.x, g.y, 9, s);
        for (int i = 0; i < 4; i++) {
          double t1 = Now;
          while (Now - t1 < 0.3) {
            g.peck = Sin2((Now - t1) / 0.3 * 3.14159);
            OnPigeon(g, 10 * g.peck);
            P.a0 = P.a1 = 0.6f;
            yield return null;
          }
          if (i == 2) cr.End();
        }
        g.peck = 0;
        P.eyes = "grumpy";
        t0 = Now;
        while (Now - t0 < 0.8) {
          OnPigeon(g, 0);
          yield return null;
        }
        SayX("pigeon.dive");
        t0 = Now;
        while (Now - t0 < 1.9) {
          OnPigeon(g, 0);
          P.turn = 20;
          yield return null;
        }
        P.eyes = null;
        sp = new Goal(K, mon, g.x);
      }
      // too heavy: it flaps harder and harder, gets lower and lower, and walks the rest
      else if (way == 2) {
        Goal mid = new Goal(K, mon, Lerp(g.x, sp.x, 0.45f));
        float hi = 28 * u;
        t0 = Now;
        while (Math.Abs(mid.x - g.x) > 12 * u && Now - t0 < 9 || Now - t0 < 3) {
          hi = Math.Max(5 * u, hi - 5 * u * K.dtNow);
          g.Fly(mid.x, mon.ground - hi, K.dtNow, 130 * s);
          g.flap = 24;
          OnPigeon(g, 0);
          P.a0 = P.a1 = 0.5f;
          P.f0 = P.f1 = 2;
          P.ly = 1;
          P.eyes = hi < 14 * u ? "big" : null;
          yield return null;
        }
        Goal dn = new Goal(K, mon, Cl(g.x + g.dir * 5 * u, mon.Min + 20 * u, mon.Max - 20 * u));
        yield return PigeonDown(g, dn);
        P.eyes = null;
        P.ly = 0;
        t0 = Now;
        while (Now - t0 < 0.9) {
          OnPigeon(g, 0);
          g.bob = 0.7f * Sin2((Now - t0) * 9);
          P.turn = 20;
          yield return null;
        }
        SayX("pigeon.walk");
        float gx = Cl(g.x + g.dir * 90 * u, mon.Min + 20 * u, mon.Max - 20 * u);
        g.dir = gx > g.x ? 1 : -1;
        while (Math.Abs(gx - g.x) > 3) {
          g.x += Cl(gx - g.x, -52 * s * K.dtNow, 52 * s * K.dtNow);
          g.walk += K.dtNow * 11;
          g.bob = 1.8f * Sin2(g.walk * 2);
          OnPigeon(g, 3 * Sin2(g.walk));
          P.bx = 0.2f * Sin2(g.walk);
          yield return null;
        }
        g.bob = 0;
        P.bx = 0;
        sp = new Goal(K, mon, g.x);
        P.eyes = null;
      } else {
        yield return PigeonGo(g, sp, cy, 240, 26 * u, 2.2);
        SayX("pigeon.fly");
        yield return PigeonGo(g, sp, cy, 330, 26 * u, 9);
        yield return PigeonDown(g, sp);
      }
      // off again. A thank you, a tip, and it is gone; a feather stays
      yield return HopOut(g, sp, -g.dir * 24 * u);
      if (!OnSurf) yield break;
      act.prio = 1;
      dir = g.x >= X ? 1 : -1;
      P.turn = 34;
      g.dir = -dir;
      g.look2 = 1;
      yield return 0.6f;
      yield return Fetch(1, "crumb0");
      P.a1 = 1.0f;
      P.f1 = 3;
      yield return 0.5f;
      Thing c2 = Put("crumb0", (X + g.x) / 2 - dir * 2 * u);
      P.h1 = null;
      P.a1 = P.f1 = 0;
      yield return PigeonPeck(g, 4);
      c2.End();
      if (!OnSurf) yield break;
      g.puffed = 0.5f;
      P.eyes = "happy";
      SayX("pigeon.bye");
      yield return 1.8f;
      g.puffed = 0;
      P.a1 = 1.9f;
      yield return 0.3f;
      g.dir = dir;
      g.landY = Y;
      g.Let();
      K.Dust(g.x, g.y, 6, s);
      Thing fe = Air("feather", g.x, g.y - 20 * u, 2);
      fe.glide = 40;
      fe.Throw(0, 0, 0);
      Pigeon g2 = g;
      g = null;
      for (int i = 0; i < 6; i++) {
        P.a1 = i % 2 == 0 ? 2.3f : 1.5f;
        LookAt(g2.x, g2.y - 12 * u, false);
        yield return 0.18f;
      }
      P.a1 = 0;
      P.eyes = null;
      // it tickles
      t0 = Now;
      while (!fe.rest && Now - t0 < 6 && OnSurf) {
        LookAt(fe.x, fe.y, false);
        yield return null;
      }
      P.lx = P.ly = 0;
      if (!OnSurf || fe.gone) yield break;
      yield return Beside(fe.x, 8, "walk");
      if (!OnSurf || fe.gone) yield break;
      yield return Grab(fe);
      P.a1 = 1.7f;
      P.f1 = 1;
      P.eyes = "star";
      yield return 0.9f;
      P.eyes = "closed";
      P.a1 = 1.9f;
      yield return For(0.7, delegate(float k) {
        P.f1 = 1.2f + 0.8f * Sin2(k * 30);
        P.bx = 0.3f * Sin2(k * 40);
      });
      P.bx = 0;
      P.eyes = "happy";
      yield return 0.5f;
      P.eyes = null;
      yield return Stow(1);
    } finally {
      P.eyes = null;
      P.mouth = null;
      P.tuck = 0;
      P.h1 = null;
      P.amt = 1;
      if (g != null) g.Let();
    }
  }

  // ================= space hopper =================
  // one push on the pump under his foot
  IEnumerator HopperPump(Hopper h, float f1) {
    P.turn = 40;
    P.hip = 2.9f;
    P.dy = 1.1f;
    P.lean = -4;
    P.a0 = P.a1 = 1.2f;
    yield return 0.16f;
    P.dy = 0;
    P.hip = 2.0f;
    P.q = -0.1f;
    P.lean = 6;
    P.a0 = P.a1 = 0.2f;
    q.v -= 3;
    float f0 = h.flat;
    h.sqV += 4;
    yield return For(0.18, delegate(float k) { h.flat = Lerp(f0, f1, k); });
  }
  // it has rolled away: he watches it until the floor has slowed it down, goes there, gives it a pat and pulls out the plug
  IEnumerator HopperCatch(Hopper h) {
    h.sz = FORE;
    P.turn = 40;
    double t0 = Now;
    while (h.roam && Now - t0 < 5 && OnSurf) {
      dir = h.x >= X ? 1 : -1;
      LookAt(h.x, h.y - 10 * u, false);
      if (Now - t0 > 1.3 && Math.Abs(h.x - X) > 50 * u) break;
      yield return null;
    }
    P.lx = P.ly = 0;
    if (!OnSurf) yield break;
    // it lies down there, he is up here: it lets go of its air by itself
    if (surf == "win" && Math.Abs(h.y - Y) > 6 * u) {
      LookAt(h.x, h.y, false);
      yield return Shrug();
      P.lx = P.ly = 0;
      yield break;
    }
    for (int i = 0; i < 4 && OnSurf && Math.Abs(h.x - X) > 21 * u; i++) yield return Beside(h.x, 17, "trot");
    if (!OnSurf) yield break;
    h.roam = false;
    h.vx = h.vy = 0;
    h.landY = h.y = Y;
    dir = h.x >= X ? 1 : -1;
    P.turn = 44;
    yield return 0.3f;
    P.eyes = "happy";
    for (int i = 0; i < 2; i++) {
      P.a1 = 1.5f;
      P.f1 = 2;
      yield return 0.12f;
      P.a1 = 0.95f;
      P.f1 = 3;
      h.sqV -= 6;
      yield return 0.2f;
    }
    yield return 0.3f;
    P.a1 = 0.5f;
    P.f1 = 3;
    P.lean = 7;
    yield return 0.18f;
    if (!OnSurf) yield break;
    q.v += 3;
    SayX("hopper.air");
    h.dir = dir;
    yield return HopperOut(h, false);
    yield return HopperIn(h);
  }
  public IEnumerator S_Hopper() {
    // 0 a good ride, 1 much too high, 2 it rolls and he runs on top of it
    if (!OnSurf || SurfMax() - SurfMin() < 60 * u) yield break;
    Goal sp = FarSpot(480, 36, 0.55, 0.35);
    Hopper h = null;
    int way = Way(3);
    double t0;
    try {
      // a flat piece of rubber out of his pocket, and a pump under his foot
      yield return LookTo(sp);
      P.lx = 0;
      yield return RoomFor(30, 46);
      if (!OnSurf) yield break;
      int lk = 1 + rnd.Next(3), d = dir;
      yield return Fetch(1, "rubber");
      hold[1].n = lk;
      P.ly = 0.4f;
      yield return 0.9f;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.7f;
        yield return 0.12f;
        P.a1 = 1.1f;
        q.v -= 1.5f;
        yield return 0.14f;
      }
      P.ly = 0;
      yield return Smile(0.5f);
      yield return Bend(0.25f);
      Empty(1);
      h = new Hopper(this);
      h.sz = FORE;
      h.look = lk;
      h.flat = 1;
      h.x = Cl(X + dir * 17 * u, SurfMin(), SurfMax());
      h.y = h.landY = Y;
      h.dir = dir;
      h.Puffs(3, 5);
      yield return Unbend();
      if (!OnSurf) yield break;
      for (int i = 0; i < 9; i++) {
        yield return HopperPump(h, 1 - (i + 1) / 9f);
        if (!OnSurf) yield break;
        if (i == 4) {
          P.hip = 3;
          P.q = 0;
          P.lean = 0;
          P.a0 = P.a1 = 0;
          yield return 0.3f;
          yield return Wipe();
          SayX("hopper.pump");
          yield return 1.7f;
          if (!OnSurf) yield break;
        }
      }
      P.hip = 3;
      P.q = 0;
      P.lean = 0;
      P.a0 = P.a1 = 0;
      h.flat = 0;
      yield return 0.3f;
      P.turn = 44;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.5f;
        P.f1 = 2;
        yield return 0.1f;
        P.a1 = 1.0f;
        P.f1 = 3;
        h.sqV -= 6;
        yield return 0.22f;
      }
      P.a1 = P.f1 = 0;
      yield return Smile(0.6f);
      if (!OnSurf) yield break;
      // up he goes, and off again on the other side
      act.prio = 2;
      float fl = h.y;
      yield return HopIn(h, 0, h.Top + 2.5f);
      if (surf != "wall") yield break;
      h.sqV -= 7;
      t0 = Now;
      while (Now - t0 < 0.8) {
        OnHopper(h, 0);
        P.eyes = Now - t0 > 0.5 ? "big" : "happy";
        yield return null;
      }
      float hx = h.x;
      t0 = Now;
      while (Now - t0 < 0.75) {
        float k = (float)((Now - t0) / 0.75);
        h.x = hx - d * 5 * u * k * k;
        h.tilt = d * 58 * k * k;
        OnHopper(h, 0);
        NoHands();
        P.a0 = P.a1 = 1.9f;
        yield return null;
      }
      P.tuck = 0;
      h.tilt = 0;
      h.sz = FORE;
      h.sqV += 10;
      h.landY = fl;
      h.vx = -d * 62 * s;
      h.vy = 0;
      h.roam = true;
      Drop0(d * 95 * s, -120 * s);
      while (surf == "air") {
        P.eyes = "big";
        flail = 1;
        yield return null;
      }
      if (!OnSurf) yield break;
      act.prio = 1;
      P.a0 = P.a1 = 0.4f;
      P.sit = 1;
      q.v -= 8;
      Stars(4);
      Poof(X, Y, 6);
      yield return 0.9f;
      if (!OnSurf) yield break;
      // he looks at it over his shoulder
      P.turn = 14;
      P.lx = -d;
      P.eyes = "half";
      yield return 0.8f;
      if (!OnSurf) yield break;
      SayX("hopper.slip");
      yield return 1.9f;
      P.lx = 0;
      P.sit = 0;
      P.eyes = null;
      P.a0 = P.a1 = 0;
      q.v += 3;
      yield return 0.35f;
      dir = h.x >= X ? 1 : -1;
      P.turn = 44;
      P.eyes = "grumpy";
      P.a1 = 1.5f;
      for (int i = 0; i < 3; i++) {
        P.f1 = 1;
        yield return 0.12f;
        P.f1 = 2.4f;
        yield return 0.12f;
      }
      P.a1 = P.f1 = 0;
      P.eyes = null;
      yield return 0.3f;
      if (!OnSurf) yield break;
      yield return Beside(h.x, 17, "walk");
      if (!OnSurf) yield break;
      h.roam = false;
      h.vx = h.vy = 0;
      h.y = h.landY = Y;
      dir = h.x >= X ? 1 : -1;
      yield return Breath(1);
      if (!OnSurf) yield break;
      act.prio = 2;
      yield return HopIn(h, 0, h.Top + 2.5f);
      if (surf != "wall") yield break;
      float y0 = h.y;
      h.sqV -= 6;
      dir = h.dir = sp.x >= h.x ? 1 : -1;
      P.eyes = "strain";
      t0 = Now;
      while (Now - t0 < 0.8) {
        OnHopper(h, 0);
        h.tilt = 4 * Sin2((Now - t0) * 14) * (1 - (float)(Now - t0) / 0.8f);
        yield return null;
      }
      h.tilt = 0;
      P.eyes = null;
      for (int i = 0; i < 3; i++) {
        float x1 = h.x;
        yield return Bounce(h, delegate { return new V(x1, y0); }, (3 + i * 5) * u);
      }
      SayX("hopper.go");
      float step = 62 * u;
      int n = Math.Max(3, (int)Math.Ceiling(Math.Abs(sp.x - h.x) / step));
      float sx = h.x;
      for (int i = 1; i <= n; i++) {
        // much too high: his head hits the top of the screen
        float x1 = Lerp(sx, sp.x, i / (float)n), gy = mon.ground;
        bool last = i == n;
        if (way == 1 && i == n / 2 + 1) {
          h.sqV -= 16;
          double t2 = Now;
          while (Now - t2 < 0.35) {
            OnHopper(h, 0);
            P.eyes = "strain";
            yield return null;
          }
          h.sqV += 20;
          float g = 1500 * s, top = mon.scr.Top + 40 * u, y9 = h.y, v0 =
              (float)Math.Sqrt(2 * g * Math.Max(20, y9 - top)) + 120 * s, yy = y9;
          bool bonk = false;
          K.Dust(h.x, h.y, 9, s);
          float sp9 = 0;
          while (true) {
            float dt = K.dtNow;
            v0 -= g * dt;
            yy -= v0 * dt;
            h.y = yy;
            h.x += (x1 - h.x) * Math.Min(1, dt * 0.9f);
            if (!bonk && yy < top) {
              bonk = true;
              v0 = -40 * s;
              K.At(this, delegate {
                for (int j = 0; j < 7; j++) {
                  PFx f = K.Fx("star", X + Rnd(-6, 6) * u, Head.y);
                  f.vx = Rnd(-110, 110) * s;
                  f.vy = Rnd(10, 60) * s;
                  f.g = 150 * s;
                  f.life = 0.9f;
                }
              });
              q.v -= 10;
            }
            h.landY = gy;
            if (bonk) sp9 += dt * 260 * dir;
            h.tilt = sp9;
            OnHopper(h, 0);
            P.eyes = bonk ? "swirl" : "big";
            P.ly = -1;
            if (bonk) {
              P.on0 = P.on1 = false;
              TurnTo(-sp9 * 0.6f);
            }
            if (yy > gy) break;
            yield return null;
          }
          h.y = gy;
          h.tilt = 0;
          TurnTo(0);
          NoHands();
          P.tuck = 0;
          h.sqV -= 14;
          h.vx = dir * 210 * s;
          h.vy = -520 * s;
          h.landY = float.NaN;
          h.sz = FORE;
          h.roam = true;
          surf = "air";
          scripted = false;
          VX = -dir * 40 * s;
          VY = -190 * s;
          fallFrom = Y;
          airSince = Now;
          yield return Falling(null);
          if (!OnSurf) yield break;
          act.prio = 1;
          yield return Dizzy(1.6);
          if (!OnSurf) yield break;
          P.eyes = "grumpy";
          P.turn = 8;
          P.ly = -1;
          yield return 0.9f;
          SayX("hopper.bonk");
          yield return 1.9f;
          P.ly = 0;
          P.eyes = null;
          yield return HopperCatch(h);
          yield break;
        }
        float hi = Rnd(26, 40);
        if (last)
          yield return Bounce(h, delegate {
            sp.Fresh();
            return new V(sp.x, sp.y);
          }, hi * u);
        else
          yield return Bounce(h, delegate { return new V(x1, gy); }, hi * u);
        if (surf != "wall") yield break;
      }
      // the ball rolls away under him: he runs on top of it like in the circus
      if (way == 2) {
        NoHands();
        h.landY = sp.y;
        double t3 = Now;
        float v = 0, lim = 0;
        int d2 = dir;
        float[] a = { mon.Min + 20 * u, mon.Max - 20 * u };
        if (sp.Win) {
          Plat pl = K.FindPlat(sp.h, sp.x);
          float[] z = pl == null ? null : K.SpanAt(pl, sp.x);
          if (z != null) a = new float[] { z[0] + 12 * u, z[1] - 12 * u };
        }
        if (h.x + d2 * 60 * u > a[1] || h.x + d2 * 60 * u < a[0]) d2 = -d2;
        h.dir = 1;
        while (Now - t3 < 4.6) {
          float k = (float)(Now - t3) * 0.62f;
          v += ((50 + 50 * k) * s - v) * Math.Min(1, K.dtNow * 2);
          if (Now - t3 < 3.4 && (h.x <= a[0] + 3 && d2 < 0 || h.x >= a[1] - 3 && d2 > 0)) {
            d2 = -d2;
            v = 20 * s;
          }
          h.x = Cl(h.x + d2 * v * K.dtNow, a[0], a[1]);
          h.roll += d2 * v / s * K.dtNow * 0.085f;
          h.Seat(this, 0, h.Top, 0);
          dir = d2;
          P.turn = 26;
          P.tuck = 0;
          P.lean = (6 + 9 * k) * Sin2(k * 7) * 0.7f;
          P.a0 = 1.1f + 0.6f * Sin2(k * 9);
          P.a1 = 1.1f - 0.6f * Sin2(k * 9);
          P.eyes = k > 1.9f ? "big" : k > 0.6f ? "happy" : null;
          if (footOn == null) footOn = new V[4];
          for (int i = 0; i < 4; i++) {
            double z = -Now * (9 + 3 * k) + i * 1.6;
            footOn[i] = Hips + new V((i - 1.5f) * 2.9f * u + 1.0f * u * Sin2(z),
                (3 - 1.1f * Math.Max(0, (float)Math.Cos(z))) * u);
          }
          lim = v;
          yield return null;
        }
        footOn = null;
        h.landY = sp.Win ? sp.y : float.NaN;
        h.vx = d2 * lim * 1.4f;
        h.vy = -60 * s;
        h.dir = d2;
        h.y = sp.y;
        h.sz = FORE;
        h.roam = true;
        Drop0(-d2 * 40 * s, -150 * s);
        tumble = true;
        while (surf == "air") yield return null;
        yield return Recover(1);
        if (!OnSurf) yield break;
        act.prio = 1;
        dir = d2;
        P.turn = 44;
        P.a1 = 1.6f;
        P.eyes = null;
        yield return 0.8f;
        P.a1 = 0;
        SayX("hopper.circus");
        yield return 1.8f;
        if (!OnSurf) yield break;
        yield return HopperCatch(h);
        yield break;
      }
      // that was fun. Pffff
      float x4 = h.x, y4 = h.y;
      yield return Bounce(h, delegate { return new V(x4, y4); }, 6 * u);
      if (surf != "wall") yield break;
      h.sqV -= 5;
      P.eyes = "happy";
      t0 = Now;
      while (Now - t0 < 0.9) {
        OnHopper(h, 0);
        yield return null;
      }
      SayX("hopper.air");
      yield return HopperOut(h, true);
      t0 = Now;
      while (Now - t0 < 1.1) {
        OnHopper(h, 0);
        P.eyes = "half";
        P.turn = 4;
        yield return null;
      }
      NoHands();
      yield return HopOut(h, sp, -h.dir * 17 * u);
      if (!OnSurf) yield break;
      act.prio = 1;
      yield return SeaLegs(0.9f);
      if (!OnSurf) yield break;
      yield return HopperIn(h);
    } finally {
      NoHands();
      footOn = null;
      P.eyes = null;
      P.tuck = 0;
      P.dy = 0;
      P.hip = 3;
      P.sit = 0;
      if (h != null) h.Let();
    }
  }

  // ================= digging =================
  void Earth(float x, int n, float vx0, float vx1, float vy0, float vy1) {
    K.At(this, delegate {
      for (int j = 0; j < n; j++) {
        PFx f = K.Fx("crumb", x + Rnd(-5, 5) * u, Y - 2 * u);
        f.px = e;
        f.vx = Rnd(vx0, vx1) * s;
        f.vy = -Rnd(vy0, vy1) * s;
        f.g = 800 * s;
        f.floor = Y;
        f.life = 0.9f;
        f.col = Ink.H(j % 2 == 0 ? "#6B4421" : "#A8733D");
      }
    });
  }
  // hits the heap flat with the spade
  IEnumerator Flatten(Mound m) {
    if (!OnSurf || m.gone) yield break;
    yield return Beside(m.x, 12, "walk");
    if (!OnSurf) yield break;
    yield return Fetch(1, "spade");
    P.turn = 44;
    float h0 = m.h;
    for (int i = 0; i < 4 && OnSurf; i++) {
      P.a1 = 2.2f;
      P.f1 = 0.4f;
      hold[1].ang = -34;
      P.lean = -5;
      yield return 0.22f;
      P.a1 = 0.7f;
      P.f1 = 2.8f;
      hold[1].ang = 62;
      P.lean = 9;
      yield return 0.07f;
      q.v -= 3;
      float a = m.h, z = h0 * (3 - i) / 4f;
      Earth(m.x, 6, -110, 110, 60, 160);
      yield return For(0.1, delegate(float k) { m.h = Lerp(a, z, k); });
      yield return 0.22f;
    }
    m.h = 0;
    m.End();
    hold[1].ang = 0;
    P.lean = 0;
    P.a1 = P.f1 = 0;
  }
  // tries the bone with his teeth
  IEnumerator BiteIt() {
    P.a1 = 1.2f;
    P.f1 = 0.6f;
    hold[1].ang = 70;
    P.turn = 34;
    for (int i = 0; i < 4; i++) {
      P.mouth = "flat";
      P.q = -0.04f;
      yield return 0.13f;
      P.mouth = "o";
      P.q = 0;
      yield return 0.13f;
    }
    P.mouth = null;
    hold[1].ang = 0;
    P.eyes = "half";
    yield return 0.6f;
    yield return NoNo();
    P.eyes = null;
  }
  public IEnumerator S_Mole() {
    // 0 a bone, 1 a worm under his helmet, 2 an old boot or a gem
    if (surf != "ground") yield break;
    Mound m = null;
    int way = Way(3);
    int d = X > (mon.Min + mon.Max) / 2 ? -1 : 1;
    string got = way == 0 ? "bone" : way == 1 ? "worm" : Pick("boot", "gem");
    try {
      // a map. An X, and it must be around here
      dir = d;
      yield return RoomFor(16, 46);
      if (surf != "ground") yield break;
      d = dir;
      P.turn = 30;
      yield return Fetch(1, "map");
      P.a1 = P.f1 = 0;
      yield return ReadMap(2.4f);
      SayX("mole.map");
      yield return ReadMap(2.2f);
      P.on0 = P.on1 = P.front = false;
      yield return Stow(1);
      if (surf != "ground") yield break;
      // three big steps and a stamp: here
      for (int i = 0; i < 3; i++) {
        P.a0 = P.a1 = 0.7f;
        yield return Go(Room(X + d * 9 * u), "walk");
        if (surf != "ground") yield break;
        dir = d;
        q.v -= 3;
        P.lean = 5;
        yield return 0.3f;
        P.lean = 0;
      }
      P.a0 = P.a1 = 0;
      P.turn = 14;
      P.ly = 1;
      yield return 0.4f;
      for (int i = 0; i < 2; i++) {
        Hop(6);
        while (surf == "air") yield return null;
        if (surf != "ground") yield break;
        K.Dust(X, Y, 4, s);
        yield return 0.1f;
      }
      P.ly = 0;
      yield return Nod(1);
      if (surf != "ground") yield break;
      yield return Don("hardhat");
      yield return Fetch(1, "spade");
      if (surf != "ground") yield break;
      P.turn = 40;
      for (int i = 0; i < 3; i++) {
        P.a1 = 0.8f;
        P.f1 = 2.8f;
        hold[1].ang = 20;
        P.hip = 2;
        P.lean = 12;
        yield return 0.2f;
        q.v -= 2;
        hold[1].ang = -40;
        P.a1 = 1.9f;
        P.hip = 3;
        P.lean = -6;
        Earth(X + dir * 9 * u, 7, Math.Min(-60 * dir, -170 * dir), Math.Max(-60 * dir, -170 * dir), 150, 290);
        yield return 0.28f;
      }
      hold[1].ang = 0;
      P.lean = 0;
      P.a1 = P.f1 = 0;
      yield return 0.3f;
      P.eyes = "half";
      yield return 0.5f;
      yield return Stow(1);
      P.eyes = null;
      if (surf != "ground") yield break;
      // that takes too long. With both paws, then
      act.prio = 2;
      m = new Mound(this);
      m.h = 0;
      m.x = X;
      m.y = Y;
      yield return DigIn(m, 1.8f);
      m.h = 1;
      float a1 = X, x1 = Cl(X + d * Rnd(300, 480) * s, mon.Min + 20 * u, mon.Max - 20 * u);
      yield return DigTo(m, Lerp(a1, x1, 0.45f), 120);
      yield return DigPeek(m, 0, 0.5f);
      P.eyes = "grumpy";
      SayX("mole.wrong");
      yield return 2.0f;
      P.dy = DEEP;
      q.v -= 3;
      yield return 0.2f;
      m.h = 1;
      yield return 0.3f;
      // too far, back again, and there is something hard
      yield return DigTo(m, x1, 170);
      yield return DigPeek(m, 0, 0.3f);
      P.eyes = "half";
      yield return 0.6f;
      P.dy = DEEP;
      yield return 0.15f;
      m.h = 1;
      yield return 0.2f;
      yield return DigTo(m, Lerp(a1, x1, 0.78f), 130);
      K.At(this, delegate {
        PFx bg = K.Fx("bang", X, Y - 17 * u);
        bg.vy = -10 * s;
        bg.life = 0.9f;
      });
      yield return For(1.2, delegate(float k) {
        m.h = 1 + 0.16f * Sin2(k * 60);
        m.move = 0.01f;
      });
      m.move = 0;
      m.h = 1;
      yield return 0.3f;
      if (way != 1) {
        yield return DigPeek(m, 0, 0.25f);
        P.eyes = "happy";
        yield return 0.35f;
      }
      yield return DigOut(m, way == 1, true);
      if (!OnSurf) yield break;
      act.prio = 1;
      m.sz = FORE;
      float hop1 = Room(X + d * 17 * u);
      if (Math.Abs(hop1 - X) < 12 * u) hop1 = Room(X - d * 17 * u);
      yield return Go(hop1, "trot");
      if (!OnSurf) yield break;
      dir = m.x >= X ? -1 : 1;
      yield return Shake();
      yield return Brush();
      if (!OnSurf) yield break;
      if (way != 1) {
        P.turn = 24;
        yield return Fetch(1, got);
        P.a1 = 1.9f;
        P.eyes = got == "gem" ? "star" : null;
        q.v += 5;
        V hg = Hand(1);
        K.At(this, delegate { K.Spark(hg.x, hg.y - 3 * u, 4); });
        yield return 0.9f;
        SayX("mole." + got);
        if (got == "boot") {
          P.a1 = 1.0f;
          P.f1 = 1.5f;
          P.eyes = "closed";
          P.lean = -8;
          yield return 1.0f;
          P.eyes = "grumpy";
          P.lean = 0;
          yield return 1.0f;
          P.eyes = null;
          for (int i = 0; i < 3; i++) {
            hold[1].ang = 150;
            q.v += 2;
            V b0 = Hand(1);
            K.At(this, delegate {
              PFx f = K.Fx("crumb", b0.x, b0.y + 3 * u);
              f.px = e;
              f.vy = 20 * s;
              f.g = 600 * s;
              f.floor = Y - 1;
              f.life = 0.8f;
              f.col = Ink.H("#6B4421");
            });
            yield return 0.14f;
            hold[1].ang = 130;
            yield return 0.12f;
          }
          hold[1].ang = 0;
          yield return 0.3f;
        } else if (got == "gem") {
          yield return 1.2f;
          P.eyes = null;
          yield return Polish(3);
        } else {
          P.eyes = "happy";
          yield return 1.4f;
          P.eyes = null;
          yield return BiteIt();
        }
        if (!OnSurf) yield break;
        yield return Stow(1);
      }
      if (!OnSurf) yield break;
      yield return HatOff("#6B4421");
      if (!OnSurf) yield break;
      // somebody was still in it
      if (way == 1) {
        P.eyes = "big";
        P.ly = 0.9f;
        Thing lost = Air("worm", X + dir * 9 * u, Y - 8 * u, 2);
        lost.fall = true;
        double t9 = Now;
        while (!lost.rest && Now - t9 < 1) yield return null;
        lost.fall = false;
        yield return 0.6f;
        P.eyes = null;
        P.hip = 2.2f;
        P.lean = 10;
        yield return 0.6f;
        SayX("mole.worm");
        lost.onTick = delegate(Thing z) { z.x += z.dir * 9 * s * K.dtNow; };
        lost.loose = delegate(Thing z, float dt) {
          z.x += z.dir * 15 * z.s * dt;
          if (z.freeAge > 1.4f) z.q.grow = Math.Max(0.05f, 1 - (z.freeAge - 1.4f) * 2.5f);
          if (z.freeAge > 1.75f) z.gone = true;
        };
        yield return 1.9f;
        P.hip = 3;
        P.lean = 0;
        P.eyes = "happy";
        P.a1 = 1.7f;
        for (int i = 0; i < 5; i++) {
          P.f1 = i % 2 == 0 ? 1.4f : 0;
          yield return 0.2f;
        }
        P.a1 = P.f1 = 0;
        P.ly = 0;
        P.eyes = null;
        lost.Let();
        yield return 0.5f;
        if (!OnSurf) yield break;
      }
      // and the heap? Flat, as if nothing had been
      yield return Flatten(m);
      if (!OnSurf) yield break;
      SayX("mole.flat");
      P.eyes = "happy";
      yield return 1.6f;
      P.eyes = null;
      yield return Stow(1);
      yield return Dusting();
    } finally {
      costume = null;
      scripted = false;
      P.dy = 0;
      P.hip = 3;
      P.lean = 0;
      P.h1 = null;
      P.eyes = null;
      P.on0 = P.on1 = P.front = false;
      if (m != null) m.Let();
    }
  }
}
