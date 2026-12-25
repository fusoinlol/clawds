// Clawd the desktop pet: stories he plays alone, fourth batch, first part: a pizza, a very big horn. Each one is a small film: how it
// begins, the first tries, the big moment (another one each time), what comes of it, and he clears it away himself.
// How they are made: see clawd_pet_solo1.cs. The things are in clawd_pet_box10.cs. What he says: clawd_pet_words_play3.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ---------- shared ----------
  // a thing that hangs on his body goes with it, however he leans and turns
  void Worn(Thing z) {
    V m = OnBody(0, 3);
    z.x = m.x;
    z.y = m.y;
    z.tilt = P.lean * dir;
    z.Facing(YawDeg);
  }
  // the same for something that lies on his head and hangs down from there: it goes with the top of his head
  void Hung(Thing z) {
    V m = OnBody(0, -9);
    z.x = m.x;
    z.y = m.y + 12.3f * u;
    z.tilt = P.lean * dir;
    z.Facing(YawDeg);
  }
  // small crumbs of a colour from that place
  void Crumbs(float x, float y, int n, float pow, params string[] cols) {
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("crumb", x + Rnd(-2, 2) * u, y + Rnd(-1, 1) * u);
        f.vx = Rnd(-90, 90) * pow * s;
        f.vy = -Rnd(30, 170) * pow * s;
        f.g = 620 * s;
        f.life = Rnd(0.4, 0.8);
        f.size = Rnd(1, 2);
        f.floor = Y - 1;
        f.col = Ink.H(cols[i % cols.Length]);
      }
    });
  }
  // from the floor onto his head
  IEnumerator OnHead(Thing t, float high) {
    P.lean = 11;
    P.hip = 2.1f;
    P.a1 = 1.0f;
    P.f1 = 3;
    yield return 0.2f;
    P.lean = 0;
    P.hip = 3;
    P.f1 = 0;
    P.a0 = P.a1 = 2.4f;
    q.v += 4;
    float x0 = t.x, y0 = t.y;
    t.fall = false;
    double t0 = Now;
    while (Now - t0 < 0.34) {
      float k = (float)((Now - t0) / 0.34);
      t.x = Lerp(x0, Head.x, k);
      t.y = Lerp(y0, Head.y, k) - 9 * u * Sin2(k * 3.14159);
      P.ly = -0.7f;
      yield return null;
    }
    Catch(t, 2);
    overH = high;
    q.v -= 4;
    P.ly = 0;
    yield return 0.1f;
  }

  // ================= a pizza =================
  // the dough goes up, turning, and it has grown when it comes down again. h = how high (his pixels), to = how wide it is then
  IEnumerator DoughUp(float h, float to) {
    Look l = hold[2];
    float a0 = l.a, g = 1000 * s, v = (float)Math.Sqrt(2 * g * h * u), T = 2 * v / g;
    double t0 = Now;
    P.eyes = "strain";
    while (Now - t0 < 0.3) {
      l.b += 700 * K.dtNow;
      P.hip = 3 - 1.1f * (float)((Now - t0) / 0.3);
      P.q = -0.09f * (float)((Now - t0) / 0.3);
      yield return null;
    }
    P.hip = 3;
    P.q = 0.05f;
    q.v += 5;
    P.eyes = null;
    Thing t = Toss(2, 0, -v, 0);
    if (t == null) yield break;
    t.sinks = true;
    t.walls = false;
    t.shadow = 0;
    Poof(X, Head.y, 3);
    t0 = Now;
    if (to > 1.2f) T -= 0.045f;
    while (Now - t0 < T) {
      float k = (float)((Now - t0) / T);
      t.q.b += 1100 * K.dtNow;
      t.q.a = Lerp(a0, to, Ease(k * 1.3f));
      t.q.c = Lerp(0.45f, -0.4f, Ease(k * 3)) + 0.4f * Ease((k - 0.45f) * 2);
      LookAt(t.x, t.y, false);
      P.ly = -1;
      P.a0 = P.a1 = 2.4f;
      if (!OnSurf) yield break;
      yield return null;
    }
    if (to > 1.2f) {
      t.sinks = false;
      yield break;
    }
    Catch(t, 2);
    overH = 3;
    q.v -= 4;
    hip.v -= 18;
    P.ly = 0;
    P.lx = 0;
    P.q = 0;
  }
  // it turns on his paws. from, to = how fast (degrees per second)
  IEnumerator DoughTurns(float sec, float from, float to) {
    Look l = hold[2];
    yield return For(sec, delegate(float k) {
      l.b += Lerp(from, to, k) * K.dtNow;
      l.c = 0.45f - 0.35f * Math.Min(1, Lerp(from, to, k) / 1600);
      P.bx = 0.35f * Sin2(Now * 9);
      P.lean = 2 * Sin2(Now * 4.5);
    });
    P.bx = 0;
    P.lean = 0;
  }
  // one bite after the other, straight from the floor
  IEnumerator PizzaGone(Thing p, int from) {
    for (int n = from; n <= 6; n++) {
      P.lean = 15;
      P.ly = 1;
      P.hip = 2.5f;
      P.mouth = "open";
      yield return 0.13f;
      p.q.n = n;
      Crumbs(p.x, p.y - u, 4, 0.6f, "#DDA25A", "#FFD05A");
      q.v -= 2;
      P.lean = 9;
      yield return Chew(0.42f);
    }
    p.End();
    stuff.Remove(p);
    P.lean = 0;
    P.ly = 0;
    P.hip = 3;
  }
  // 0 a real one, out of a real oven, 1 it comes down on him, and he eats his way out, 2 it turns so fast that it flies away with him
  public IEnumerator S_Pizza() {
    if (!OnSurf) yield break;
    int way = Way(3);
    yield return RoomFor(way == 2 ? 44 : 34, way == 0 ? 92 : 44);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, x0 = X;
    IntPtr on = winH;
    double t0;
    // a small white ball. He throws it up and catches it, and then it goes onto the floor
    P.turn = 30;
    yield return 0.3f;
    yield return Fetch(1, "dough");
    if (!OnSurf) yield break;
    P.lx = 0.7f * d;
    yield return 0.7f;
    P.lx = 0;
    for (int i = 0; i < 2; i++) {
      P.a1 = 1.6f;
      Thing a = Toss(1, 0, -(200 + 60 * i) * s, 300 * d);
      a.sinks = true;
      a.walls = false;
      t0 = Now;
      while (Now - t0 < 0.4 + 0.12 * i) {
        LookAt(a.x, a.y, false);
        yield return null;
      }
      Catch(a, 1);
      P.a1 = 1.2f;
      q.v -= 2;
      P.lx = P.ly = 0;
      yield return 0.18f;
    }
    P.eyes = "star";
    SayX("pizza.idea");
    yield return 2.0f;
    if (!OnSurf) yield break;
    P.eyes = null;
    P.turn = 40;
    P.a1 = 1.9f;
    P.lean = -5;
    yield return 0.2f;
    P.lean = 6;
    Thing b = Toss(1, d * 90 * s, -110 * s, 0, 0);
    P.a1 = P.f1 = 0;
    t0 = Now;
    while (!b.rest && Now - t0 < 1.2) yield return null;
    Poof(b.x, fl, 4);
    P.lean = 0;
    yield return 0.35f;
    if (!OnSurf || b.gone) yield break;
    // it has to become flat. For that he has four feet
    yield return Go(b.x - d * 17 * u, "walk");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 44;
    yield return Windup(0.6f);
    if (!OnSurf) yield break;
    act.prio = 2;
    Lift();
    for (int i = 0; i < 4; i++) {
      yield return Sky(b.x, fl - U(i == 0 ? 5.0f : 2.6f - 0.3f * i), 8 + 3 * i, delegate(float k) {
        P.a0 = P.a1 = 2.0f;
        P.tuck = 0.6f * k;
      });
      if (surf != "wall") yield break;
      P.tuck = 0;
      P.turn = i % 2 == 0 ? 20 : -20;
      b.q.a = 0.13f * (i + 1);
      b.q.b += 50;
      q.v -= 9;
      hip.v -= 26;
      P.eyes = i < 3 ? "happy" : null;
      Crumbs(b.x, fl - u, 8, 0.8f, "#FFFFFF", "#F3DFB8");
      Poof(b.x, fl, 4);
      yield return 0.2f;
      P.hip = 2.2f;
      yield return 0.09f;
      P.hip = 3;
    }
    yield return Sky(b.x - d * 17 * u, fl, 5, null);
    if (!Down1(on, 3)) yield break;
    act.prio = 1;
    dir = d;
    P.turn = 44;
    P.a0 = P.a1 = 0;
    yield return 0.2f;
    yield return Dusting();
    if (!OnSurf) yield break;
    // up with it. It turns, it flies, it grows
    P.turn = 30;
    yield return OnHead(b, 3);
    if (!OnSurf) yield break;
    P.turn = 14;
    yield return DoughTurns(0.9f, 200, 900);
    yield return DoughUp(20, 0.72f);
    if (!OnSurf) yield break;
    P.eyes = "happy";
    yield return DoughTurns(0.8f, 1100, 900);
    P.eyes = null;
    yield return DoughUp(36, way == 2 ? 1.0f : 0.92f);
    if (!OnSurf) yield break;
    P.eyes = "star";
    yield return DoughTurns(1.0f, 1200, 1000);
    P.eyes = null;

    if (way == 0) {
      // that is what it looks like in the pictures. Down with it, and now all the rest
      yield return DoughUp(54, 1.0f);
      if (!OnSurf) yield break;
      P.eyes = "happy";
      yield return DoughTurns(0.9f, 1200, 300);
      P.eyes = null;
      P.turn = 44;
      dir = d;
      Thing z = Toss(2, d * 78 * s, -60 * s, 0, 0);
      z.tilt = 0;
      P.a0 = P.a1 = 0.9f;
      t0 = Now;
      while (!z.rest && Now - t0 < 1.4) {
        z.q.c *= 0.9f;
        z.tilt = 0;
        yield return null;
      }
      P.a0 = P.a1 = 0;
      Thing pz = Put("pizza", z.x, 0);
      pz.q.a = 1;
      pz.dir = 1;
      z.End();
      stuff.Remove(z);
      Poof(pz.x, fl, 6);
      q.v -= 2;
      yield return 0.5f;
      if (!OnSurf) yield break;
      yield return Beside(pz.x, 19, "walk");
      if (!OnSurf || pz.gone) yield break;
      yield return Fetch(1, "spoon");
      P.ly = 0.8f;
      P.lean = 9;
      yield return For(1.9, delegate(float k) {
        pz.q.a = 1 - 0.333f * k;
        P.a1 = 0.95f + 0.3f * Sin2(k * 19);
        P.f1 = 2.7f + 0.3f * Cos2(k * 19);
        if (Chance(0.12)) Crumbs(pz.x + Rnd(-6, 6) * u, fl - 2 * u, 1, 0.5f, "#D23F2E");
      });
      P.lean = 0;
      P.ly = 0;
      if (!OnSurf) yield break;
      yield return Stow(1);
      P.turn = 44;
      dir = pz.x >= X ? 1 : -1;
      P.a0 = P.a1 = 1.9f;
      P.eyes = "happy";
      yield return For(1.7, delegate(float k) {
        pz.q.a = 0.667f - 0.333f * k;
        P.lean = 7 + 3 * Sin2(k * 17);
        if (Chance(0.75))
          K.At(this, delegate {
            PFx f = K.Fx("crumb", pz.x + Rnd(-8, 8) * u, Head.y - Rnd(0, 4) * u);
            f.g = 500 * s;
            f.life = 0.55f;
            f.size = 1;
            f.floor = fl - u;
            f.col = Ink.H(Chance(0.5) ? "#FFD05A" : "#FFE69A");
          });
      });
      P.lean = 0;
      P.a0 = P.a1 = 0;
      P.eyes = null;
      if (!OnSurf) yield break;
      for (int i = 0; i < 7; i++) {
        P.a1 = 1.9f;
        P.lean = 3;
        yield return 0.07f;
        P.a1 = 0.9f;
        P.f1 = 2.2f;
        P.lean = 8;
        pz.q.a = 0.333f - 0.0476f * (i + 1);
        Crumbs(pz.x + Rnd(-6, 6) * u, fl - 2 * u, 1, 0.35f, "#A92B25");
        yield return 0.1f;
      }
      P.a1 = P.f1 = 0;
      P.lean = 0;
      yield return Admire(pz.x, pz.y);
      if (!OnSurf || pz.gone) yield break;
      // it needs a fire
      float ox = Cl(x0 + d * 76 * u, SurfMin() + 14 * u, SurfMax() - 14 * u);
      Thing ov = Put("oven", ox, 0);
      ov.dir = -d;
      ov.Facing(-d * ov.view);
      double sm = 0;
      bool lit = false, hot = false;
      ov.onTick = delegate(Thing o1) {
        if (!lit || Now < sm) return;
        sm = Now + (hot ? 0.16 : 0.5);
        V c = o1.At(-5, -24, 0);
        K.At(this, delegate {
          PFx f = K.Fx("smoke", c.x, c.y);
          f.vy = -Rnd(16, 30) * s;
          f.vx = Rnd(-5, 5) * s;
          f.life = Rnd(0.9, 1.5);
          f.size = hot ? 0.8f : 0.4f;
          f.px = e;
        });
      };
      yield return Unpack(ov);
      if (!OnSurf || ov.gone) yield break;
      lit = true;
      P.eyes = "big";
      yield return 0.6f;
      P.eyes = null;
      yield return Go(pz.x + d * 17 * u, "trot");
      if (!OnSurf || pz.gone) yield break;
      dir = -d;
      P.turn = 44;
      yield return OnHead(pz, 2);
      if (!OnSurf) yield break;
      yield return Go(ox - d * 40 * u, "walk");
      if (!OnSurf || ov.gone) yield break;
      dir = d;
      P.turn = 44;
      P.a0 = P.a1 = 2.4f;
      P.eyes = "wink";
      yield return 0.7f;
      P.eyes = "strain";
      P.hip = 2;
      P.lean = -8;
      yield return 0.22f;
      P.hip = 3;
      P.lean = 9;
      q.v += 4;
      Thing fz = Toss(2, 0, 0, 0, 2);
      fz.fall = false;
      fz.shadow = 0;
      P.a0 = P.a1 = 1.5f;
      P.eyes = null;
      V m0 = new V(fz.x, fz.y);
      t0 = Now;
      while (Now - t0 < 0.42) {
        float k = (float)((Now - t0) / 0.42);
        V m = ov.At(13, -4.6f, 0);
        fz.x = Lerp(m0.x, m.x, k);
        fz.y = Lerp(m0.y, m.y, k) - 5 * u * Sin2(k * 3.14159);
        fz.q.b += 1500 * K.dtNow;
        fz.grow = Lerp(1, 0.45f, k);
        yield return null;
      }
      fz.End();
      stuff.Remove(fz);
      hot = true;
      V mo = ov.At(15, -5, 0);
      Crumbs(mo.x, mo.y, 12, 0.9f, "#FFE27A", "#FF9A4A", "#E5484D");
      P.lean = 0;
      P.a0 = P.a1 = 0;
      for (int i = 0; i < 4; i++) {
        ov.tilt = i % 2 == 0 ? 2 : -2;
        yield return 0.05f;
      }
      ov.tilt = 0;
      P.eyes = "happy";
      yield return 0.5f;
      P.eyes = null;
      // the longest part of a pizza
      yield return Await(ov.x, ov.y - U(8), 3.6f);
      if (!OnSurf || ov.gone) yield break;
      yield return Go(ox - d * 28 * u, "sneak");
      if (!OnSurf || ov.gone) yield break;
      P.turn = 44;
      P.eyes = "closed";
      P.lean = 9;
      for (int i = 0; i < 3; i++) {
        P.q = 0.05f;
        yield return 0.2f;
        P.q = 0;
        yield return 0.16f;
      }
      K.At(this, delegate {
        V h = Head;
        PFx f = K.Fx("heart", h.x, h.y - 3 * u);
        f.vy = -24 * s;
        f.life = 1.1f;
      });
      P.lean = 0;
      P.eyes = "happy";
      yield return 0.7f;
      P.eyes = null;
      for (int i = 0; i < 3; i++) {
        ov.grow = 1.05f;
        yield return 0.07f;
        ov.grow = 0.98f;
        yield return 0.07f;
      }
      ov.grow = 1;
      P.eyes = "big";
      q.v += 5;
      if (OnSurf) {
        VX = -d * 120 * s;
        Hop(8);
      }
      Thing p1 = Air("pizza", mo.x, mo.y, 2);
      p1.dir = 1;
      p1.shadow = 0;
      p1.grow = 0.45f;
      float px1 = ox - d * 25 * u;
      t0 = Now;
      Crumbs(mo.x, mo.y, 10, 0.8f, "#FFE27A", "#FF9A4A");
      while (Now - t0 < 0.55) {
        float k = (float)((Now - t0) / 0.55);
        p1.x = Lerp(mo.x, px1, k);
        p1.y = Lerp(mo.y, fl, k * k) - 16 * u * Sin2(k * 3.14159) * (1 - 0.4f * k);
        p1.grow = Lerp(0.45f, 1, Math.Min(1, k * 2));
        p1.q.b += 900 * K.dtNow;
        yield return null;
      }
      p1.x = px1;
      p1.y = fl;
      p1.grow = 1;
      p1.shadow = -1;
      p1.Over = false;
      hot = false;
      Poof(px1, fl, 6);
      q.v -= 3;
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      double st = 0;
      p1.onTick = delegate(Thing o1) {
        if (Now < st) return;
        st = Now + 0.3;
        Whiff(o1, 2);
      };
      yield return Go(px1 - d * 19 * u, "sneak");
      if (!OnSurf || p1.gone) yield break;
      dir = d;
      P.turn = 44;
      P.eyes = "star";
      yield return 0.8f;
      P.eyes = null;
      yield return SitDown(false);
      P.turn = 34;
      P.lean = 12;
      P.a1 = 0.9f;
      P.f1 = 2.8f;
      yield return 0.4f;
      p1.q.n = 1;
      Look sl = Take(1, "slice");
      P.a1 = 1.9f;
      P.f1 = 1.2f;
      q.v += 3;
      yield return For(0.7, delegate(float k) { P.lean = 12 - 24 * Ease(k); });
      P.lean = 0;
      for (int i = 0; i < 4; i++) {
        P.eyes = "happy";
        HandTo(4.6f, -5.0f);
        P.mouth = "open";
        yield return 0.22f;
        sl.n = i + 1;
        Crumbs(OnBody(6, -4).x, OnBody(6, -4).y, 3, 0.4f, "#FFD05A", "#D23F2E");
        q.v -= 3;
        if (i == 3) Empty(1);
        P.on1 = P.front = false;
        P.a1 = 0.9f;
        P.f1 = 1.5f;
        if (i == 0) {
          P.mouth = null;
          P.eyes = "star";
          SayX("pizza.mm");
          yield return Chew(2.0f);
        } else yield return Chew(0.7f);
        P.eyes = null;
      }
      if (!OnSurf) yield break;
      // one piece is for somebody else. No? Really not?
      P.a1 = 0.9f;
      P.f1 = 2.8f;
      P.lean = 12;
      yield return 0.3f;
      p1.q.n = 2;
      sl = Take(1, "slice");
      P.lean = 0;
      LookCursor(true);
      P.a1 = 1.7f;
      P.f1 = 1.2f;
      yield return 1.6f;
      P.lx = P.ly = 0;
      P.turn = 6;
      P.eyes = "half";
      yield return 0.7f;
      P.eyes = "happy";
      HandTo(4.6f, -5.0f);
      P.mouth = "open";
      yield return 0.2f;
      Empty(1);
      P.on1 = P.front = false;
      P.a1 = P.f1 = 0;
      yield return Chew(1.2f);
      if (!OnSurf || p1.gone) yield break;
      yield return StandUp();
      P.turn = 44;
      dir = d;
      yield return Go(px1 - d * 12 * u, "walk");
      if (!OnSurf || p1.gone) yield break;
      dir = d;
      P.turn = 44;
      yield return PizzaGone(p1, 3);
      if (!OnSurf) yield break;
      P.turn = 8;
      yield return Topple(-1);
      P.eyes = "happy";
      yield return 1.7f;
      K.At(this, delegate {
        PFx f = K.Fx("heart", X, Y - 15 * u);
        f.vy = -20 * s;
        f.life = 1.2f;
      });
      yield return 1.0f;
      P.eyes = null;
      yield return GetUp();
      if (!OnSurf) yield break;
      lit = false;
      dir = ov.x >= X ? 1 : -1;
      yield return PackTight(ov);
    } else if (way == 1) {
      // the last one goes very high, and it takes its time. And then it is dark
      yield return DoughUp(64, 1.3f);
      if (!OnSurf) yield break;
      foreach (Vehicle v in new List<Vehicle>(stuff)) {
        Thing w = v as Thing;
        if (w != null && w.n == "dough") {
          w.End();
          stuff.Remove(w);
        }
      }
      HatHide(true);
      Thing dr = Air("draped", X, Y, 11);
      dr.shadow = 0;
      dr.dir = 1;
      Hung(dr);
      dr.onTick = Hung;
      P.a0 = P.a1 = 0;
      P.eyes = null;
      P.ly = 0;
      q.v -= 9;
      hip.v -= 26;
      Crumbs(X, fl - 4 * u, 12, 0.8f, "#FFFFFF", "#F3DFB8");
      Poof(X, fl, 8);
      P.turn = 16;
      yield return 1.2f;
      dr.q.b = 1;
      yield return 0.3f;
      yield return For(0.5, delegate(float k) { dr.q.c = -Ease(k * 2); });
      yield return 0.3f;
      yield return For(0.5, delegate(float k) { dr.q.c = -1 + 2 * Ease(k * 2); });
      yield return 0.3f;
      dr.q.c = 0;
      SayX("pizza.dark");
      yield return 2.4f;
      if (!OnSurf) yield break;
      // he goes for a walk in it
      yield return For(0.3, delegate(float k) { dr.q.d = k; });
      yield return Go(X + d * 24 * u, "sneak");
      if (!OnSurf) yield break;
      P.lean = 9;
      q.v -= 3;
      yield return 0.5f;
      P.lean = -4;
      yield return 0.4f;
      P.lean = 0;
      yield return Go(X - d * 30 * u, "sneak");
      if (!OnSurf) yield break;
      for (int i = 0; i < 3; i++) {
        dr.q.d = 1.5f;
        q.v += 4;
        Hop(6 + 2 * i);
        while (surf == "air") yield return null;
        if (!OnSurf) yield break;
        dr.q.d = 0.4f;
        yield return 0.12f;
      }
      dr.q.d = 0;
      P.turn = 14;
      yield return Shake();
      P.turn = 14;
      dr.q.c = 0;
      yield return 0.9f;
      if (!OnSurf) yield break;
      // very well. There is another way out
      dr.q.b = 0;
      P.eyes = "happy";
      for (int i = 0; i < 5; i++) {
        P.mouth = "chew";
        yield return For(0.62, delegate(float k) { P.q = 0.04f * Sin2(k * 22); });
        dr.q.a = 0.17f * (i + 1);
        V m = OnBody(4, -4.6f);
        Crumbs(m.x, m.y, 5, 0.6f, "#F3DFB8", "#FFFFFF");
        q.v -= 2;
        if (!OnSurf || dr.gone) yield break;
      }
      P.mouth = null;
      P.q = 0;
      P.eyes = "star";
      yield return 0.6f;
      SayX("pizza.raw");
      yield return 2.2f;
      if (!OnSurf || dr.gone) yield break;
      P.eyes = "happy";
      for (int i = 0; i < 4; i++) {
        P.mouth = "chew";
        yield return 0.3f;
        dr.q.a = 1 + 0.3f * i;
        Crumbs(X, Y - 5 * u, 6, 0.7f, "#F3DFB8", "#FFFFFF");
        q.v -= 2;
      }
      P.mouth = null;
      dr.End();
      stuff.Remove(dr);
      HatHide(false);
      if (!OnSurf) yield break;
      yield return Gulp();
      yield return Belly(1.6f);
      P.q = 0.06f;
      yield return 0.5f;
      P.mouth = "o";
      Smoke(3);
      q.v += 5;
      yield return 0.5f;
      P.mouth = null;
      P.q = 0;
      P.eyes = "big";
      P.lx = 0.8f;
      yield return 0.7f;
      P.lx = 0;
      P.blush = true;
      P.eyes = "happy";
      yield return 0.8f;
      P.blush = false;
      P.eyes = null;
      yield return Dusting();
    } else {
      // faster. And faster. He can no longer let go of it
      yield return DoughTurns(1.5f, 1000, 2600);
      if (!OnSurf) yield break;
      P.eyes = "big";
      Gust(4, d);
      act.prio = 2;
      Lift();
      Look l0 = hold[2];
      Thing ro = Air("dough", X, Y, 12);
      ro.shadow = 0;
      ro.dir = 1;
      ro.pitch = 0;
      ro.q.a = l0.a;
      ro.q.b = l0.b;
      ro.q.c = l0.c;
      float wob = 0;
      ro.onTick = delegate(Thing z) {
        V m = OnBody(0, -10.0f - 2.8f * z.pitch / 20);
        z.x = m.x;
        z.y = m.y + U(1.5f);
        z.tilt = P.lean * dir + wob;
      };
      Empty(2);
      Look l = ro.q;
      float v = 2600, X1 = X, lo = SurfMin() + 8 * u, hi = SurfMax() - 8 * u, far =
          Math.Min(30 * u, Math.Min(X1 - lo, hi - X1));
      bool said = false;
      t0 = Now;
      float yb = fl;
      while (Now - t0 < 8.2) {
        float e1 = (float)(Now - t0), up = e1 < 6.0f ? 25 * Ease(e1 / 2.4f) + 1.6f * Sin2(e1 * 3) * Math.Min(1, e1)
            : 25 * (1 - Ease((e1 - 6.0f) / 2.2f));
        X = X1 + far * Sin2(Math.Max(0, e1 - 0.8) * 1.0) * Math.Min(1, Math.Max(0, e1 - 0.8f));
        X = Cl(X, lo, hi);
        yb = fl - up * u;
        Y = yb;
        l.b += v * K.dtNow;
        l.c = 0.05f;
        ro.pitch = 20 * Ease(e1 / 0.7f);
        wob = 5 * Sin2(e1 * 9);
        v = e1 < 6 ? 2600 : 2600 - 900 * (e1 - 6);
        P.a0 = P.a1 = 2.4f;
        P.lean = 9 * Sin2(e1 * 2.6);
        P.splay = e1 < 3 ? 1 : 0;
        P.turn = 14;
        flail = e1 < 3 ? 0.6f : 0;
        P.eyes = e1 < 3.2f ? "big" : e1 < 6 ? "happy" : "big";
        if (!said && e1 > 2.0f) {
          said = true;
          SayX("pizza.fly");
        }
        if (Chance(0.3))
          K.At(this, delegate {
            PFx f = K.Fx("dust", X + Rnd(-12, 12) * u, Head.y - 2 * u);
            f.vx = Rnd(-90, 90) * s;
            f.vy = Rnd(10, 60) * s;
            f.drag = 3;
            f.life = 0.4f;
          });
        if (surf != "wall") yield break;
        yield return null;
      }
      flail = 0;
      P.splay = 0;
      Y = fl;
      if (!Down1(on, 6)) yield break;
      act.prio = 1;
      Poof(X, fl, 8);
      hip.v -= 22;
      // now it stands still, and he goes round
      t0 = Now;
      while (Now - t0 < 1.5) {
        float e1 = (float)(Now - t0);
        l.b += 500 * (1 - e1 / 1.5f) * K.dtNow;
        l.c = 0.05f + 1.0f * Ease(e1 / 1.2f);
        ro.pitch = 20 * (1 - Ease(e1 / 1.1f));
        wob *= 0.9f;
        P.turn = 14 + 720 * Ease(e1 / 1.5f);
        P.eyes = "swirl";
        if (!OnSurf) yield break;
        yield return null;
      }
      P.turn = 14;
      yaw.Snap(14 * dir);
      ro.End();
      stuff.Remove(ro);
      Look l2 = Take(2, "dough");
      l2.a = l.a;
      l2.b = l.b;
      l2.c = l.c;
      overH = 3;
      l = l2;
      P.a0 = P.a1 = 0;
      q.v -= 5;
      l.c = 1.5f;
      yield return Dizzy(1.6);
      if (!OnSurf) yield break;
      P.turn = 14;
      P.eyes = "half";
      yield return 1.0f;
      // that was no pizza. That was a flying machine
      P.a0 = P.a1 = 2.4f;
      yield return 0.25f;
      P.turn = 40;
      Thing w = Toss(2, d * 118 * s, -70 * s, 0, 0);
      P.a0 = P.a1 = 0.6f;
      t0 = Now;
      while (!w.rest && Now - t0 < 1.2) {
        w.tilt = 0;
        w.q.c *= 0.9f;
        yield return null;
      }
      P.a0 = P.a1 = 0;
      P.eyes = null;
      yield return 0.5f;
      if (!OnSurf || w.gone) yield break;
      yield return Beside(w.x, 17, "walk");
      if (!OnSurf || w.gone) yield break;
      P.lean = 10;
      P.a1 = 1;
      P.f1 = 2.8f;
      yield return For(1.3, delegate(float k) {
        w.q.a = 1 - Ease(k);
        w.q.b += 160 * K.dtNow;
        w.tilt = 0;
        P.bx = 0.4f * Sin2(k * 22);
      });
      w.q.a = 0;
      P.bx = 0;
      P.lean = 0;
      yield return Grab(w);
      if (!OnSurf) yield break;
      yield return 0.4f;
      P.lx = 0.6f * dir;
      yield return 0.7f;
      P.lx = 0;
      P.eyes = "sly";
      yield return 0.6f;
      HandTo(4.4f, -5.2f);
      P.mouth = "open";
      yield return 0.2f;
      Empty(1);
      P.on1 = P.front = false;
      P.a1 = P.f1 = 0;
      P.eyes = "happy";
      yield return Chew(1.4f);
      yield return Gulp();
      yield return Belly(1.0f);
    }
  }
  // something is over his head and body: his hat would stick out of it
  string hidHat;
  void HatHide(bool on) {
    if (on) {
      hidHat = costume == null ? "-" : costume;
      costume = "";
    } else {
      costume = hidHat == "-" ? null : hidHat;
      hidHat = null;
    }
  }

  // ================= a very big horn =================
  // takes a breath and blows. how = how hard (0..1). The horn swells a little
  IEnumerator Toot(Thing h, float how, float sec) {
    P.eyes = "closed";
    yield return For(0.45 + 0.35 * how, delegate(float k) {
      P.q = (0.05f + 0.07f * how) * Ease(k);
      P.lean = -4 * how * Ease(k);
    });
    P.puff = true;
    P.eyes = how > 0.6f ? "strain" : "closed";
    P.blush = how > 0.6f;
    double t0 = Now;
    while (Now - t0 < sec) {
      float e1 = (float)(Now - t0);
      h.q.a = how * Math.Min(1, e1 / sec * 1.3f) * (0.7f + 0.3f * Math.Abs(Sin2(e1 * 26)));
      P.q = 0.05f + 0.07f * how - 0.12f * (e1 / sec);
      P.bx = 0.22f * how * Sin2(e1 * 52);
      P.lean = -4 * how + 8 * how * e1 / sec;
      if (!OnSurf || h.gone) yield break;
      yield return null;
    }
    P.bx = 0;
    P.puff = false;
    P.blush = false;
    P.lean = 0;
    P.q = 0;
    h.q.a = 0;
    P.eyes = null;
  }
  V Bell(Thing h) { return h.At(6.2f, -27.4f, 0); }
  // 0 it is full of lost things, 1 somebody lives in it, 2 one note, but what a note
  public IEnumerator S_Horn() {
    if (!OnSurf) yield break;
    int way = Way(3);
    yield return RoomFor(way == 2 ? 62 : 30, way == 1 ? 34 : 56);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y;
    IntPtr on = winH;
    double t0;
    P.turn = 26;
    yield return Whistle(1.6f);
    P.eyes = "star";
    q.v += 5;
    yield return 0.4f;
    SayX("horn.idea");
    yield return 2.0f;
    P.eyes = null;
    if (!OnSurf) yield break;
    dir = d;
    float cx = X + d * 27 * u;
    // it is bigger than he is. He walks round it, he looks into it, he climbs in
    Thing h0 = Put("sousa", cx, 1);
    h0.dir = d;
    h0.py = 0;
    h0.Facing(d * 44);
    h0.onTick = delegate(Thing z) { z.Facing(d * 44); };
    yield return Unpack(h0);
    if (!OnSurf || h0.gone) yield break;
    P.ly = -0.9f;
    P.eyes = "big";
    yield return 0.8f;
    P.ly = 0;
    P.eyes = null;
    yield return RoundIt(h0, 20);
    if (!OnSurf || h0.gone) yield break;
    P.turn = 30;
    P.ly = -0.9f;
    P.lean = 6;
    yield return 0.8f;
    P.lean = 0;
    P.ly = 0;
    P.a1 = 1.6f;
    P.f1 = 2.2f;
    yield return 0.12f;
    P.a1 = 1.1f;
    h0.tilt = -2 * dir;
    Ding(h0.At(2, -24, 0), "#FFE07A");
    yield return 0.08f;
    h0.tilt = 0;
    P.a1 = P.f1 = 0;
    yield return 0.6f;
    yield return Windup(0.9f);
    if (!OnSurf || h0.gone) yield break;
    HatHide(true);
    act.prio = 2;
    Lift();
    yield return Sky(cx, fl, 16, delegate(float k) {
      P.a0 = P.a1 = 2.4f;
      P.turn = 44;
      dir = d;
    });
    if (!Down1(on, 5)) yield break;
    act.prio = 1;
    h0.End();
    stuff.Remove(h0);
    dir = d;
    P.turn = 44;
    Thing h = Air("sousa", X, Y, 11);
    h.above = 15.5f;
    h.shadow = 0;
    h.dir = 1;
    h.py = 0;
    Worn(h);
    h.onTick = Worn;
    P.a0 = P.a1 = 0;
    q.v -= 4;
    yield return 0.3f;
    P.a0 = 1.1f;
    P.a1 = 1.1f;
    yield return Shake();
    P.turn = 40;
    P.eyes = "happy";
    yield return 0.6f;
    P.eyes = null;
    if (!OnSurf || h.gone) yield break;
    Action arms = delegate {
      P.a0 = P.a1 = 1.1f;
      P.f0 = P.f1 = 1.5f;
    };
    arms();
    // well then. Nothing. Harder. Nothing
    // something moved in there
    yield return Toot(h, 0.35f, 0.9f);
    if (!OnSurf || h.gone) yield break;
    arms();
    yield return 0.4f;
    P.ly = -0.9f;
    yield return 1.0f;
    P.ly = 0;
    yield return Toot(h, 0.7f, 1.2f);
    if (!OnSurf || h.gone) yield break;
    arms();
    {
      V b = Bell(h);
      K.At(this, delegate {
        PFx f = K.Fx("dust", b.x, b.y);
        f.vx = d * 20 * s;
        f.vy = -12 * s;
        f.drag = 2;
        f.life = 0.7f;
        f.px = e;
      });
    }
    P.eyes = "half";
    yield return 1.0f;
    P.ly = -0.9f;
    P.eyes = null;
    yield return 0.7f;
    for (int i = 0; i < 2; i++) {
      P.lean = i % 2 == 0 ? 10 : -10;
      yield return 0.16f;
    }
    P.lean = 0;
    P.eyes = "big";
    yield return 0.7f;
    P.ly = 0;
    P.eyes = null;
    if (!OnSurf || h.gone) yield break;
    yield return Breath(2);
    if (!OnSurf || h.gone) yield break;
    P.turn = 40;
    arms();
    yield return Toot(h, 1, 1.7f);
    if (!OnSurf || h.gone) yield break;
    arms();

    if (way == 0) {
      // so that is where it went. And that. And that too
      string[] what = { "sock", "spoon", "sock", "key", "boot", "rubber", "bone", "sock" };
      List<Thing> l = new List<Thing>();
      Action<int, float> pop = delegate(int i, float pow) {
        V b = Bell(h);
        Thing t = Air(what[i], b.x, b.y, 2);
        t.q.n = i == 0 ? 0 : i == 2 ? 3 : 1;
        t.dir = d;
        t.walls = true;
        t.Throw(d * Rnd(70, 190) * pow * s, -Rnd(210, 330) * pow * s, d * Rnd(200, 600));
        l.Add(t);
        h.q.a = 0;
        q.v -= 5;
        hip.v -= 14;
        P.lean = -6;
        Ding(b, "#FFE07A");
        Crumbs(b.x, b.y, 4, 0.7f, "#B9C0CC", "#FFFFFF");
      };
      pop(0, 0.7f);
      VX = -d * 60 * s;
      yield return 0.2f;
      VX = 0;
      P.lean = 0;
      P.eyes = "big";
      t0 = Now;
      while (Now - t0 < 1.5) {
        LookAt(l[0].x, l[0].y, false);
        if (!OnSurf || h.gone) yield break;
        yield return null;
      }
      P.lx = P.ly = 0;
      yield return 0.3f;
      SayX("horn.lost");
      yield return 2.3f;
      if (!OnSurf || h.gone) yield break;
      P.eyes = null;
      for (int i = 1; i < what.Length; i++) {
        bool late = i == what.Length - 1;
        if (late) {
          yield return 0.9f;
          P.eyes = "half";
          yield return 0.6f;
        }
        P.puff = true;
        P.eyes = "closed";
        yield return For(late ? 0.5 : 0.26, delegate(float k) {
          h.q.a = k;
          P.q = 0.09f * k;
        });
        P.puff = false;
        P.q = 0;
        pop(i, late ? 0.5f : 1);
        yield return 0.1f;
        P.lean = 0;
        yield return late ? 0.6f : 0.16f;
        if (!OnSurf || h.gone) yield break;
      }
      P.eyes = null;
      yield return 0.6f;
      // and now it plays
      yield return Tune(h, 7, 0.30f, "#FFE07A");
      if (!OnSurf || h.gone) yield break;
      P.eyes = "star";
      yield return 0.9f;
      P.eyes = null;
      yield return OutOfHorn(h, on, cx - d * 20 * u);
      if (!OnSurf) yield break;
      Thing h2 = standing;
      if (h2 == null) yield break;
      dir = h2.x >= X ? 1 : -1;
      P.turn = 44;
      yield return Encase(h2);
      Thing c = cased;
      if (!OnSurf || c == null || c.gone) yield break;
      yield return 0.4f;
      c.q.a = 1;
      l.RemoveAll(delegate(Thing t) { return t.gone; });
      l.Sort(delegate(Thing a, Thing b) { return Math.Abs(a.x - c.x).CompareTo(Math.Abs(b.x - c.x)); });
      Thing own = l.Count > 0 && l[0].n == "sock" ? l[0] : null;
      if (own != null) l.RemoveAt(0);
      yield return InHops(l, c);
      if (!OnSurf || c.gone) yield break;
      c.q.a = 0;
      yield return 0.3f;
      yield return Grab(c);
      yield return Stow(1);
      if (own != null && !own.gone && OnSurf) {
        yield return Beside(own.x, 9, "walk");
        if (!OnSurf || own.gone) yield break;
        yield return Grab(own);
        P.eyes = "happy";
        P.lx = 0.6f * dir;
        P.ly = -0.1f;
        yield return 1.2f;
        P.lx = P.ly = 0;
        yield return Nod(2);
        yield return Stow(1);
        P.eyes = null;
      }
    } else if (way == 1) {
      // feathers. And then a head
      V b = Bell(h);
      K.At(this, delegate {
        for (int i = 0; i < 9; i++) {
          PFx f = K.Fx("crumb", b.x, b.y);
          f.vx = d * Rnd(10, 120) * s;
          f.vy = -Rnd(20, 120) * s;
          f.g = 90 * s;
          f.drag = 2.4f;
          f.life = Rnd(1.0, 1.8);
          f.size = Rnd(1, 2);
          f.col = Color.White;
        }
      });
      Ding(b, "#FFE07A");
      q.v -= 5;
      P.lean = -7;
      yield return 0.2f;
      P.lean = 0;
      P.eyes = "big";
      yield return 0.8f;
      Thing dv = Air("dove", b.x, b.y, 12);
      h.above = 22;
      dv.shadow = 0;
      dv.dir = d;
      float up = 0;
      double fly = -1;
      dv.onTick = delegate(Thing z) {
        if (fly >= 0) return;
        V m = h.At(4.4f, -20.4f - 5.4f * up, 0);
        z.x = m.x;
        z.y = m.y + U(3);
        z.dir = d;
      };
      dv.q.a = 0;
      dv.grow = 0.2f;
      yield return For(0.5, delegate(float k) {
        up = Ease(k);
        dv.grow = 0.2f + 0.8f * Ease(k * 2);
      });
      up = 1;
      if (!OnSurf || h.gone) yield break;
      // they look at each other for quite some time
      P.ly = -1;
      P.lx = 0.4f * d;
      P.turn = 26;
      yield return 1.4f;
      dv.dir = -d;
      dv.tilt = 14 * -d;
      yield return 1.0f;
      P.blush = true;
      P.eyes = "sad";
      SayX("horn.sorry");
      yield return 2.6f;
      if (!OnSurf || h.gone || dv.gone) yield break;
      P.blush = false;
      P.eyes = null;
      dv.tilt = 0;
      P.ly = 0;
      P.lx = 0;
      // very, very softly then
      yield return Tune(h, 6, 0.55f, "#BFE4FF");
      if (!OnSurf || h.gone || dv.gone) yield break;
      yield return For(1.4, delegate(float k) { up = 1 + 0.10f * Sin2(k * 9); });
      K.At(this, delegate {
        V m = Bell(h);
        PFx f = K.Fx("heart", m.x, m.y - 8 * u);
        f.vy = -22 * s;
        f.life = 1.2f;
      });
      P.eyes = "happy";
      yield return 1.0f;
      P.eyes = null;
      // it goes to look for a quieter street
      fly = Now;
      h.above = 15.5f;
      dv.fall = false;
      float fx = dv.x, fy = dv.y, ex = d > 0 ? mon.work.Right + 12 * u : mon.work.Left - 12 * u, way1 =
          Math.Abs(ex - fx);
      if (way1 > 130 * u) ex = fx + d * 130 * u;
      t0 = Now;
      dv.dir = d;
      while (Now - t0 < 2.6) {
        float k = (float)((Now - t0) / 2.6);
        dv.x = Lerp(fx, ex, k * k);
        dv.y = fy - 46 * u * k + 2 * u * Sin2(k * 20);
        dv.q.a = 0.5f + 0.5f * Sin2(k * 70);
        dv.grow = k < 0.85f ? 1 : 1 - (k - 0.85f) / 0.15f * 0.9f;
        LookAt(dv.x, dv.y, false);
        if (k > 0.2f) {
          P.a1 = 2.1f;
          P.f1 = 0.6f * Sin2(k * 40);
        }
        if (!OnSurf || h.gone) yield break;
        yield return null;
      }
      dv.End();
      stuff.Remove(dv);
      P.a1 = P.f1 = 0;
      P.lx = P.ly = 0;
      yield return 0.5f;
      yield return OutOfHorn(h, on, cx - d * 20 * u);
      if (!OnSurf || standing == null) yield break;
      Thing h2 = standing;
      yield return Go(h2.x + d * 20 * u, "sneak");
      if (!OnSurf || h2.gone) yield break;
      dir = -d;
      P.turn = 44;
      P.lean = 9;
      P.ly = -0.5f;
      yield return 1.0f;
      P.lean = 0;
      P.ly = 0;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.6f;
        yield return 0.12f;
        P.a1 = 1.1f;
        h2.tilt = 2 * -d;
        Ding(h2.At(0, -22, 0), "#FFE07A");
        yield return 0.07f;
        h2.tilt = 0;
        yield return 0.2f;
      }
      P.a1 = 0;
      yield return 0.6f;
      yield return Nod(1);
      yield return Pack(h2);
    } else {
      // it comes out slowly, and it does not stop coming out
      V b = Bell(h);
      Thing no = Air("bignote", b.x, b.y, 2);
      no.q.n = 1;
      no.dir = d;
      no.shadow = 0;
      no.py = -8.5f;
      bool there = false;
      float gr = 0.15f;
      no.onTick = delegate(Thing z) {
        if (there) return;
        V m = h.At(10 + 9 * gr, -27, 0);
        z.x = m.x;
        z.y = m.y + U(8.5f * gr);
        z.grow = gr;
        z.tilt = 10 * Sin2(Now * 9) * d;
      };
      P.puff = true;
      P.eyes = "strain";
      P.blush = true;
      float back = X - d * 34 * u, lo = SurfMin(), hi = SurfMax();
      back = Cl(back, lo, hi);
      float xs = X;
      t0 = Now;
      while (Now - t0 < 2.4) {
        float k = (float)((Now - t0) / 2.4);
        gr = 0.15f + 1.55f * Ease(k);
        h.q.a = 0.6f + 0.4f * Sin2(Now * 40);
        X = Lerp(xs, back, Ease(k));
        P.lean = 14;
        P.bx = 0.2f * Sin2(Now * 52);
        if (Chance(0.4))
          K.At(this, delegate { K.Puff(X + d * 6 * u, fl, d, s); });
        if (!OnSurf || h.gone || no.gone) yield break;
        yield return null;
      }
      P.puff = false;
      P.blush = false;
      P.lean = 0;
      P.bx = 0;
      h.q.a = 0;
      q.v -= 6;
      P.eyes = "big";
      Ding(Bell(h), "#FFE07A");
      // it hangs in the air for a moment. Then it remembers how heavy it is
      there = true;
      no.tilt = 0;
      float ny = no.y, nx = no.x + d * 19 * u;
      float nx0 = no.x;
      t0 = Now;
      while (Now - t0 < 1.7) {
        float k = (float)((Now - t0) / 1.7);
        no.x = Lerp(nx0, nx, Ease(k));
        no.y = ny - 3 * u * Sin2(k * 3.14159);
        no.tilt = 7 * Sin2(k * 9) * (1 - k);
        LookAt(no.x, no.y, false);
        if (!OnSurf || no.gone) yield break;
        yield return null;
      }
      no.shadow = -1;
      no.tilt = 0;
      no.Throw(0, 0, 0);
      t0 = Now;
      while (!no.rest && Now - t0 < 1.5) yield return null;
      Quake(no.x, fl, 1);
      yield return 0.05f;
      while (surf == "air") yield return null;
      if (!OnSurf || h.gone || no.gone) yield break;
      P.lx = P.ly = 0;
      yield return 0.9f;
      SayX("horn.note");
      yield return 2.3f;
      if (!OnSurf || h.gone || no.gone) yield break;
      P.eyes = null;
      // a small one comes after it. And another one. They belong together
      List<Thing> kids = new List<Thing>();
      for (int i = 0; i < 3; i++) {
        P.puff = true;
        P.eyes = "closed";
        yield return For(0.4, delegate(float k) {
          h.q.a = 0.5f * k;
          P.q = 0.07f * k;
        });
        P.puff = false;
        P.q = 0;
        h.q.a = 0;
        if (!OnSurf || h.gone || no.gone) yield break;
        V m = Bell(h);
        Thing t = Air("bignote", m.x, m.y, 2);
        t.q.n = new int[] { 3, 2, 0 }[i];
        t.q.grow = 0.62f - 0.1f * i;
        t.dir = d;
        t.walls = false;
        float T = 0.85f, tx = no.x - d * (13.5f + 7.8f * i - 0.6f * i * i) * u;
        t.Throw((tx - m.x) / T, (fl - m.y) / T - 500 * s * T, 360 / T * d);
        kids.Add(t);
        q.v -= 3;
        P.eyes = "happy";
        Ding(m, "#FFE07A");
        t0 = Now;
        while (Now - t0 < T + 0.1) {
          LookAt(t.x, t.y, false);
          yield return null;
        }
        t.tilt = 0;
        P.lx = P.ly = 0;
      }
      if (!OnSurf || h.gone) yield break;
      P.eyes = "star";
      yield return 0.8f;
      P.eyes = null;
      yield return OutOfHorn(h, on, X - d * 19 * u);
      if (!OnSurf || standing == null) yield break;
      Thing h2 = standing;
      dir = h2.x >= X ? 1 : -1;
      P.turn = 44;
      yield return Encase(h2);
      Thing c = cased;
      if (!OnSurf || c == null || c.gone) yield break;
      yield return 0.3f;
      c.q.a = 1;
      dir = d;
      P.turn = 34;
      // into the suitcase, everybody. The big one first, the smallest needs a paw
      kids.Insert(0, no);
      for (int i = 0; i < kids.Count; i++) {
        Thing t = kids[i];
        if (t.gone || c.gone) continue;
        P.a1 = 1.8f;
        P.f1 = 1;
        yield return 0.12f;
        P.a1 = 0.6f;
        int hops = Math.Max(1, (int)Math.Round(Math.Abs(t.x - c.x) / (22 * u)));
        float sx = t.x;
        for (int j = 0; j < hops; j++) {
          bool last = j == hops - 1;
          float x1 = Lerp(sx, c.x, (j + 1f) / hops), xa = t.x, ya = t.y, T = 0.42f;
          t.fall = false;
          t0 = Now;
          float gone = last ? U(6) : 0;
          while (Now - t0 < T) {
            float k = (float)((Now - t0) / T);
            t.x = Lerp(xa, x1, k);
            t.y = Lerp(ya, fl - gone, k) - (last ? 13 : 7) * u * Sin2(k * 3.14159);
            t.tilt = 12 * Sin2(k * 6.28) * Math.Sign(x1 - xa);
            t.grow = last ? 1 - 0.6f * k : 1;
            LookAt(t.x, t.y, false);
            if (!OnSurf || c.gone || t.gone) yield break;
            yield return null;
          }
          if (!last) Poof(t.x, fl, 2);
        }
        t.End();
        stuff.Remove(t);
        c.tilt = 5;
        q.v -= 1;
        yield return 0.07f;
        c.tilt = 0;
        yield return 0.16f;
      }
      P.a1 = P.f1 = 0;
      P.lx = P.ly = 0;
      c.q.a = 0;
      dir = c.x >= X ? 1 : -1;
      P.turn = 44;
      yield return 0.4f;
      for (int i = 0; i < 3; i++) {
        c.tilt = i % 2 == 0 ? 5 : -5;
        Note(c.x, c.y - 7 * u, 0);
        yield return 0.16f;
      }
      c.tilt = 0;
      P.eyes = "happy";
      yield return 0.7f;
      P.eyes = null;
      yield return Grab(c);
      yield return Stow(1);
    }
  }
  // a few notes, one after the other, out of the bell and up. gap = seconds between them
  IEnumerator Tune(Thing h, int n, float gap, string col) {
    P.eyes = "closed";
    for (int i = 0; i < n; i++) {
      P.puff = true;
      float k0 = gap < 0.4f ? 0.7f : 0.3f;
      yield return For(gap, delegate(float k) {
        h.q.a = k0 * Sin2(k * 3.14159);
        P.q = 0.05f * Sin2(k * 3.14159);
        P.lean = (i % 2 == 0 ? 3 : -3) * Sin2(k * 3.14159);
      });
      if (!OnSurf || h.gone) yield break;
      V b = Bell(h);
      K.At(this, delegate {
        PFx f = K.Fx("note", b.x + Rnd(-2, 2) * u, b.y);
        f.vy = -Rnd(26, 40) * s;
        f.vx = dir * Rnd(6, 22) * s;
        f.life = Rnd(1.2, 1.7);
        f.size = gap < 0.4f ? 1.3f : 0.9f;
      });
    }
    P.puff = false;
    h.q.a = 0;
    P.q = 0;
    P.lean = 0;
    P.eyes = null;
  }
  // out of the horn again: it stays standing there
  Thing standing;
  IEnumerator OutOfHorn(Thing h, IntPtr on, float to) {
    standing = null;
    if (!OnSurf || h.gone) yield break;
    float fl = Y;
    int d = dir;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.turn = 44;
    yield return Windup(0.9f);
    if (!OnSurf || h.gone) yield break;
    Thing n = Put("sousa", X, 1);
    n.dir = d;
    n.py = 0;
    n.Facing(d * 44);
    int d1 = d;
    n.onTick = delegate(Thing z) { z.Facing(d1 * 44); };
    h.End();
    stuff.Remove(h);
    act.prio = 2;
    Lift();
    to = Cl(to, on == IntPtr.Zero ? mon.Min : X - 40 * u, on == IntPtr.Zero ? mon.Max : X + 40 * u);
    yield return Sky(to, fl, 17, delegate(float k) {
      P.a0 = P.a1 = 2.2f;
      P.tuck = k < 0.5f ? 0.7f : 0;
    });
    if (!Down1(on, 5)) yield break;
    act.prio = 1;
    HatHide(false);
    P.a0 = P.a1 = 0;
    standing = n;
    for (int i = 0; i < 4; i++) {
      n.tilt = (i % 2 == 0 ? 4 : -4) / (i + 1f);
      yield return 0.07f;
    }
    n.tilt = 0;
    yield return 0.2f;
  }
}
