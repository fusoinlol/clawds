// Clawd the desktop pet: stories he plays alone, third batch, third part: the very high ladder and pancakes. Each one is a small film:
// how he gets the idea, the first tries, the big moment (another one each time), what comes of it, and he clears it away himself.
// How they are made: see clawd_pet_solo1.cs. What he says: clawd_pet_words_play3.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= the very high ladder =================
  void InTub(Thing tub, float deep) {
    X = tub.x;
    Y = tub.y - U(1.0f) - deep * u;
  }
  void Sploosh(Thing tub, float pow) {
    Splash(tub.x, tub.y - U(9), (int)(16 * pow), pow, "#58B8F0");
    K.At(this, delegate {
      PFx f = K.Fx("ring", tub.x, tub.y - U(9));
      f.life = 0.4f;
      f.size = 1.2f * pow;
      f.col = Ink.H("#BFE8FF");
    });
  }
  // hand over hand, with his back to us
  IEnumerator Climb(float x, float y1, float speed) {
    float y0 = Y, T = Math.Abs(y0 - y1) / (speed * u), pace = Math.Max(4.5f, 7 * speed / 66);
    double t0 = Now;
    P.turn = 180;
    while (Now - t0 < T) {
      float e = (float)(Now - t0);
      Y = Lerp(y0, y1, e / T);
      int st = (int)(e * pace);
      bool l = st % 2 == 0;
      X = x + (l ? 0.5f : -0.5f) * u;
      P.a0 = l ? 2.3f : 1.2f;
      P.a1 = l ? 1.2f : 2.3f;
      P.lean = l ? 3 : -3;
      P.tuck = 0.3f + 0.2f * Sin2(e * pace * 3.14);
      if (surf != "wall") yield break;
      yield return null;
    }
    Y = y1;
    X = x;
    P.a0 = P.a1 = 0;
    P.lean = 0;
    P.tuck = 0;
  }
  // sits in the water for a while, only the eyes look out
  IEnumerator Soak(Thing tub, double sec, float deep) {
    double t0 = Now;
    while (Now - t0 < sec) {
      InTub(tub, deep * Sin2((Now - t0) * 5));
      if (surf != "wall") yield break;
      yield return null;
    }
  }
  // out of it, down to the floor over there, and he shakes the water off
  IEnumerator FromTub(Thing tub, float x, float fl, IntPtr on, bool wet) {
    P.tuck = 0;
    P.sit = 0;
    P.eyes = null;
    P.a0 = P.a1 = 1.6f;
    dir = x >= X ? 1 : -1;
    P.turn = 40;
    yield return Sky(x, fl, 9, null);
    if (!Down1(on, 5)) yield break;
    if (act != null) act.prio = 1;
    P.a0 = P.a1 = 0;
    if (!wet) yield break;
    yield return 0.15f;
    yield return Shake();
    Splash(X, fl - 7 * u, 12, 0.7f, "#58B8F0");
    yield return 0.3f;
  }
  // 0 right into the tub, 1 beside it, 2 he would rather not, slips on the last step
  public IEnumerator S_Dive() {
    if (!OnSurf) yield break;
    int way = Way(3);
    IntPtr on = winH;
    yield return RoomFor(34, 58);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, H = Math.Min(118, (fl - mon.scr.Top) / (UK * u) - 34), lo = SurfMin() + 2, hi = SurfMax() - 2, tx =
        X + d * 25 * u, lx = tx - d * U(30);
    double t0;
    if (H < 40) yield break;
    // a tub full of water. One paw in it. Cold!
    Thing tub = Put("tub", tx, 1);
    tub.dir = 1;
    tub.q.a = 0.85f;
    yield return Unpack(tub);
    if (!OnSurf || tub.gone) yield break;
    yield return Go(tx - d * 14.5f * u, "walk", 0);
    if (!OnSurf || tub.gone) yield break;
    dir = d;
    P.turn = 50;
    P.hip = 2.6f;
    P.lean = 10;
    P.a1 = 1.4f;
    P.f1 = 3;
    P.ly = 0.6f;
    yield return 0.4f;
    P.a1 = 0.6f;
    yield return 0.12f;
    Splash(tx - d * 5 * u, fl - U(9), 6, 0.5f, "#58B8F0");
    yield return 0.5f;
    P.a1 = 1.7f;
    P.lean = -7;
    P.eyes = "big";
    q.v += 5;
    yield return 0.25f;
    yield return Shiver(0.7f);
    P.a1 = P.f1 = 0;
    P.lean = 0;
    P.hip = 3;
    P.ly = 0;
    P.eyes = null;
    yield return 0.3f;
    if (!OnSurf) yield break;
    // in there? Yes. But not just like that
    P.turn = 20;
    P.ly = -0.9f;
    P.lx = 0.3f * d;
    yield return 1.1f;
    P.ly = 0.7f;
    P.lx = 0.8f * d;
    yield return 0.6f;
    P.ly = -0.9f;
    P.lx = 0.3f * d;
    yield return 0.6f;
    P.lx = P.ly = 0;
    P.eyes = "sly";
    SayX("dive.idea");
    yield return 1.9f;
    P.eyes = null;
    if (!OnSurf || tub.gone) yield break;
    // goggles. The strap: snap
    yield return HatDown();
    if (!OnSurf) yield break;
    P.turn = 16;
    yield return Fetch(1, "hat:goggles");
    P.a1 = 2.4f;
    yield return 0.2f;
    Empty(1);
    costume = "goggles";
    q.v -= 3;
    yield return 0.2f;
    P.a1 = 2.3f;
    P.f1 = -1.4f;
    P.lean = 4;
    yield return 0.45f;
    P.f1 = 0.6f;
    P.lean = 0;
    P.eyes = "closed";
    q.v -= 4;
    K.At(this, delegate { K.Spark(Head.x, Head.y, 3); });
    yield return 0.5f;
    P.a1 = P.f1 = 0;
    P.eyes = null;
    yield return 0.2f;
    if (!OnSurf || tub.gone) yield break;
    // the ladder. A very small one
    yield return Go(Cl(lx - d * 17 * u, lo, hi), "walk");
    if (!OnSurf || tub.gone) yield break;
    dir = d;
    Thing l = Put("ladder", lx, 0);
    l.dir = d;
    l.q.a = 22;
    yield return Unpack(l);
    if (!OnSurf || l.gone || tub.gone) yield break;
    yield return 0.3f;
    yield return Go(lx - d * 1 * u, "walk");
    if (!OnSurf || l.gone || tub.gone) yield break;
    act.prio = 2;
    Lift();
    dir = d;
    yield return Climb(lx, fl - U(22) - U(1.4f), 20);
    if (surf != "wall") yield break;
    P.turn = 44;
    dir = d;
    q.v -= 2;
    yield return For(0.45, delegate(float k) {
      X = Lerp(lx, lx + d * U(8), k);
      P.a0 = P.a1 = 0.8f;
      l.q.b = 1.5f * k;
    });
    P.ly = 0.8f;
    P.lx = 0.5f * d;
    P.lean = 6;
    yield return 0.6f;
    P.lean = 0;
    P.ly = P.lx = 0;
    if (surf != "wall") yield break;
    // plip
    P.a0 = P.a1 = 2.2f;
    P.eyes = "closed";
    yield return 0.5f;
    if (surf != "wall") yield break;
    yield return Sky(tx, fl - U(5), 3, null);
    l.q.b = 0;
    Sploosh(tub, 0.4f);
    q.v -= 4;
    P.eyes = "half";
    P.turn = 10;
    P.a0 = P.a1 = 0;
    P.tuck = 0.6f;
    yield return Soak(tub, 1.2, 0.4f);
    P.turn = 0;
    P.lx = -0.8f * d;
    P.ly = -0.5f;
    yield return Soak(tub, 0.9, 0.4f);
    P.lx = P.ly = 0;
    SayX("dive.low");
    yield return Soak(tub, 1.9, 0.5f);
    if (surf != "wall" || l.gone) yield break;
    yield return FromTub(tub, Cl(lx - d * 13 * u, lo, hi), fl, on, true);
    if (!OnSurf || l.gone || tub.gone) yield break;
    dir = d;
    P.turn = 44;
    // higher! He pumps, and it grows. And grows
    P.eyes = "strain";
    Spring up = new Spring(22);
    float want = 22;
    l.onTick = delegate(Thing z) { z.q.a = Math.Max(20, up.To(want, 2.2f, 0.45f, K.dtNow)); };
    const int N = 7;
    for (int i = 0; i < N; i++) {
      P.a0 = P.a1 = 2.0f;
      P.f0 = P.f1 = 2.2f;
      P.hip = 3;
      P.lean = 0;
      P.ly = -0.5f - 0.07f * i;
      yield return Math.Max(0.12f, 0.28f - 0.025f * i);
      P.a0 = P.a1 = 0.6f;
      P.hip = 2;
      P.lean = 9;
      P.ly = 0.3f;
      q.v -= 2;
      want = 22 + (H - 22) * (i + 1) / N;
      yield return Math.Max(0.12f, 0.28f - 0.025f * i);
      if (!OnSurf || l.gone) yield break;
    }
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.hip = 3;
    P.lean = 0;
    P.ly = 0;
    P.eyes = null;
    yield return 0.4f;
    yield return For(1.0, delegate(float k) {
      P.ly = -Ease(k);
      P.lx = 0.4f * d;
      P.lean = -9 * Ease(k);
    });
    P.eyes = "big";
    yield return 0.9f;
    P.lean = 0;
    P.lx = P.ly = 0;
    yield return Gulp();
    if (!OnSurf || l.gone) yield break;
    l.onTick = null;
    l.q.a = H;
    P.eyes = null;
    yield return 0.2f;
    yield return Go(lx, "walk");
    if (!OnSurf || l.gone || tub.gone) yield break;
    act.prio = 2;
    Lift();
    dir = d;
    float topY = fl - U(H) - U(1.4f);
    yield return Climb(lx, Lerp(fl, topY, 0.55f), 42);
    if (surf != "wall") yield break;
    // half way. Never look down. He looks down
    P.a0 = P.a1 = 1.8f;
    yield return 0.35f;
    P.turn = 110;
    yield return 0.2f;
    P.turn = 60;
    P.ly = 1;
    P.lx = 0.3f * d;
    yield return 0.6f;
    P.eyes = "big";
    q.v += 4;
    t0 = Now;
    while (Now - t0 < 0.9) {
      P.bx = 0.35f * Sin2(Now * 45);
      if (surf != "wall") yield break;
      yield return null;
    }
    P.bx = 0;
    P.lx = P.ly = 0;
    P.eyes = "closed";
    yield return 0.5f;
    P.eyes = null;
    if (surf != "wall") yield break;
    yield return Climb(lx, topY, 32);
    if (surf != "wall") yield break;
    P.turn = 44;
    dir = d;
    q.v -= 3;
    float ex = lx + d * U(8.5f);
    yield return For(1.0, delegate(float k) {
      X = Lerp(lx, ex, k);
      P.q = 0.03f * Sin2(k * 25);
      l.q.b = 2.5f * k + 0.8f * Sin2(k * 25);
      P.a0 = P.a1 = 1.2f;
    });
    l.q.b = 2.5f;
    if (surf != "wall") yield break;
    P.a0 = P.a1 = 0;
    P.lean = 10;
    P.ly = 1;
    P.lx = 0.4f * d;
    yield return 0.9f;
    P.eyes = "big";
    q.v += 5;
    yield return 0.6f;
    P.lean = -5;
    P.lx = 0;
    yield return Gulp();
    P.lean = 0;
    P.turn = 12;
    SayX("dive.high");
    yield return 1.9f;
    if (surf != "wall") yield break;
    if (way == 2) {
      // no. No, no. Down again, much slower than up
      P.turn = 6;
      P.eyes = "big";
      yield return NoNo();
      yield return NoNo();
      if (surf != "wall") yield break;
      float bx0 = X;
      dir = -d;
      P.turn = 44;
      P.lean = 0;
      yield return For(0.5, delegate(float k) {
        X = Lerp(bx0, lx, k);
        P.eyes = "half";
        l.q.b = 2.5f * (1 - k);
      });
      P.eyes = null;
      dir = d;
      float stop = fl - 14 * u;
      yield return Climb(lx, Lerp(topY, stop, 0.5f), 36);
      if (surf != "wall") yield break;
      P.eyes = "closed";
      yield return 0.5f;
      P.eyes = null;
      yield return Climb(lx, stop, 44);
      if (surf != "wall") yield break;
      // two steps from the floor he is brave again
      P.turn = 16;
      P.eyes = "happy";
      P.a0 = P.a1 = 1.2f;
      SayX("dive.no");
      yield return 1.9f;
      if (surf != "wall") yield break;
      P.eyes = "big";
      q.v += 7;
      flail = 1;
      P.a0 = P.a1 = 2;
      yield return For(0.45, delegate(float k) {
        P.lean = 16 * k;
        X = lx + d * 3 * u * k;
        Y = stop + 1.5f * u * Math.Abs(Sin2(k * 9));
      });
      if (surf != "wall") yield break;
      float r1 = rot.x;
      P.lean = 0;
      tumble = true;
      av = 0;
      yield return Sky(tub.x, fl - U(5), 7, delegate(float k) {
        rot.x = r1 + d * (360 - r1 * d) * Ease(k);
        av = 0;
      });
      tumble = false;
      rot.x = 0;
      Sploosh(tub, 1.5f);
      tub.q.a = 0.5f;
      q.v -= 9;
      P.turn = 0;
      P.a0 = P.a1 = 0;
      P.lean = 0;
      P.tuck = 0.6f;
      P.eyes = "closed";
      yield return Soak(tub, 1.0, 0.6f);
      P.eyes = "half";
      LookCursor(false);
      yield return Soak(tub, 1.1, 0.4f);
      P.lx = P.ly = 0;
      SayX("dive.fell");
      yield return Soak(tub, 1.9, 0.4f);
      if (surf != "wall") yield break;
      yield return FromTub(tub, Cl(Math.Abs(Cl(tx + d * 21 * u, lo, hi) - tx) < 15 * u ? tx - d * 21 * u : tx +
          d * 21 * u, lo, hi), fl, on, true);
    } else {
      // he waves to everybody. Then he shakes his arms out
      P.lean = 0;
      P.lx = P.ly = 0;
      P.eyes = "happy";
      P.turn = 8;
      P.a1 = 2.1f;
      for (int i = 0; i < 5; i++) {
        P.f1 = i % 2 == 0 ? 1.6f : -0.2f;
        yield return 0.16f;
      }
      P.a1 = P.f1 = 0;
      P.eyes = null;
      yield return 0.2f;
      if (surf != "wall") yield break;
      P.turn = 44;
      dir = d;
      SayX("dive.go");
      yield return 1.7f;
      if (surf != "wall") yield break;
      for (int i = 0; i < 4; i++) {
        l.q.b = 6;
        P.hip = 2;
        P.q = -0.08f;
        Y = topY + 1.4f * u;
        yield return 0.12f;
        l.q.b = -3;
        P.hip = 3;
        P.q = 0.05f;
        float hop = (2 + 2 * i) * u;
        yield return For(0.2 + 0.03 * i, delegate(float k) {
          Y = topY - hop * Sin2(k * 3.14159);
          P.a0 = P.a1 = 0.5f + 1.2f * Sin2(k * 3.14159);
        });
        l.q.b = 2.5f;
        if (surf != "wall") yield break;
      }
      float aim = way == 0 ? tub.x : tub.x + d * U(23), r1 = rot.x;
      P.a0 = P.a1 = 2.4f;
      q.v += 6;
      tumble = true;
      av = 0;
      Spring bd = new Spring(8);
      l.onTick = delegate(Thing z) { z.q.b = bd.To(0, 5, 0.1f, K.dtNow); };
      bool wind = false;
      yield return Sky(aim, way == 0 ? fl - U(6) : fl, 16, delegate(float k) {
        rot.x = r1 + d * (way == 0 ? 540 : 450) * Ease(Cl(k * 1.7f, 0, 1));
        av = 0;
        P.tuck = k < 0.45f ? 1 : 0;
        P.eyes = k < 0.5f ? "happy" : way == 0 ? "closed" : "big";
        if (way == 0 && k > 0.45f) P.turn = 180;
        if (way == 1 && k > 0.55f) flail = 1;
        if (!wind && k > 0.5f) {
          wind = true;
          Gust(3, 0);
        }
      });
      tumble = false;
      if (way == 0) {
        // two legs, kicking
        roll = (float)Math.Round((rot.x - 180) / 360) * 360 + 180;
        float up0 = roll;
        P.a0 = P.a1 = 0;
        Sploosh(tub, 1.7f);
        tub.q.a = 0.55f;
        q.v -= 6;
        t0 = Now;
        while (Now - t0 < 1.7) {
          float e = (float)(Now - t0);
          X = tub.x;
          Y = fl - U(1) + 1.5f * u * Sin2(e * 5);
          flail = 0.6f;
          P.tuck = 0.5f + 0.5f * Sin2(e * 26);
          roll = up0 + 9 * Sin2(e * 13);
          if (surf != "wall") yield break;
          yield return null;
        }
        roll = float.NaN;
        rot.x = Wrap(rot.x);
        float r2 = rot.x;
        tumble = true;
        av = 0;
        P.turn = 0;
        t0 = Now;
        while (Now - t0 < 0.3) {
          float k = Ease((float)(Now - t0) / 0.3f);
          rot.x = Lerp(r2, 0, k);
          av = 0;
          Y = fl - U(3) - 9 * u * Sin2(k * 3.14159);
          if (surf != "wall") yield break;
          yield return null;
        }
        tumble = false;
        rot.x = 0;
        Sploosh(tub, 0.9f);
        q.v -= 7;
        // only the eyes look out. That was good
        P.turn = 0;
        P.a0 = P.a1 = 0;
        P.lean = 0;
        P.tuck = 0.6f;
        P.eyes = "closed";
        yield return Soak(tub, 1.1, 0.6f);
        if (surf != "wall") yield break;
        P.eyes = "happy";
        P.mouth = "o";
        t0 = Now;
        double nx = 0;
        while (Now - t0 < 1.4) {
          InTub(tub, 0.4f * Sin2((Now - t0) * 5));
          P.turn = 360 * Ease((float)(Now - t0) / 1.4f);
          yaw.Snap(P.turn * dir);
          if (Now > nx) {
            nx = Now + 0.03;
            V m = OnBody(0, -5.4f);
            K.At(this, delegate {
              PFx f = K.Fx("drop", m.x, m.y);
              f.vy = -Rnd(190, 230) * s;
              f.vx = Rnd(-26, 26) * s;
              f.g = 640 * s;
              f.life = 0.6f;
            });
          }
          if (surf != "wall") yield break;
          yield return null;
        }
        P.turn = 0;
        yaw.Snap(0);
        P.mouth = null;
        SayX("dive.wet");
        yield return Soak(tub, 1.9, 0.4f);
        if (surf != "wall") yield break;
        yield return FromTub(tub, Cl(Math.Abs(Cl(tx + d * 21 * u, lo, hi) - tx) < 15 * u ? tx - d * 21 * u : tx +
            d * 21 * u, lo, hi), fl, on, true);
        if (!OnSurf || tub.gone) yield break;
        // and the jury says?
        P.turn = 12;
        P.lx = -0.8f;
        yield return 0.5f;
        P.lx = 0.8f;
        yield return 0.5f;
        P.lx = 0;
        yield return Fetch(1, "score");
        hold[1].n = 10;
        P.a1 = 2.2f;
        P.f1 = 0.8f;
        P.eyes = null;
        P.ly = -0.7f;
        P.lx = 0.5f * dir;
        yield return 0.8f;
        P.lx = P.ly = 0;
        P.eyes = "happy";
        for (int i = 0; i < 3; i++) {
          P.a1 = i % 2 == 0 ? 2.4f : 2.1f;
          q.v += 2;
          yield return 0.3f;
        }
        LookCursor(false);
        yield return 1.0f;
        P.lx = P.ly = 0;
        yield return Stow(1);
      } else {
        // the floor was closer
        rot.x = 0;
        if (!Down1(on, 0)) yield break;
        act.prio = 1;
        q.v -= 16;
        P.q = -0.45f;
        P.loaf = 1;
        P.splay = 1;
        P.eyes = "x";
        Poof(X, fl, 12);
        P.a0 = P.a1 = -0.6f;
        Spring rock = new Spring(0);
        rock.v = 160;
        tub.onTick = delegate(Thing z) { z.tilt = d * 0.6f * Math.Abs(rock.To(0, 1.6f, 0.05f, K.dtNow)); };
        yield return 1.4f;
        if (!OnSurf) yield break;
        P.eyes = "half";
        yield return 0.7f;
        // and now that tips over as well
        P.eyes = null;
        P.ly = -0.5f;
        P.lx = -d;
        tub.onTick = null;
        float t9 = tub.tilt, tx9 = tub.x;
        tub.py = 0;
        yield return For(0.45, delegate(float k) {
          tub.tilt = Lerp(t9, d * 78, k * k);
          tub.x = tx9 + d * 2 * u * k;
        });
        tub.q.a = 0;
        for (int i = 0; i < 3; i++) Splash(X - d * 5 * u + i * d * 4 * u, fl - 5 * u, 12, 1.2f, "#58B8F0");
        q.v -= 6;
        P.eyes = "closed";
        yield return 0.9f;
        P.eyes = "half";
        P.turn = 4;
        LookCursor(false);
        yield return 1.0f;
        P.lx = P.ly = 0;
        P.loaf = 0;
        P.splay = 0;
        P.q = 0;
        yield return 0.3f;
        if (!OnSurf || tub.gone) yield break;
        P.mouth = "o";
        q.v -= 3;
        V m = OnBody(6, -5);
        Splash(m.x, m.y, 6, 0.5f, "#58B8F0");
        yield return 0.5f;
        P.mouth = null;
        yield return Shake();
        Splash(X, fl - 7 * u, 14, 0.8f, "#58B8F0");
        P.turn = 14;
        SayX("dive.miss");
        yield return 1.9f;
        if (!OnSurf || tub.gone) yield break;
        // he puts it up again. And gets in, on principle
        yield return Beside(tub.x, 15, "walk", 0);
        if (!OnSurf || tub.gone) yield break;
        P.a1 = 0.3f;
        P.f1 = 3;
        P.lean = 10;
        P.hip = 2.2f;
        yield return 0.25f;
        float t8 = tub.tilt;
        yield return For(0.4, delegate(float k) {
          tub.tilt = t8 * (1 - Ease(k));
          P.a1 = 0.3f + 1.0f * k;
          P.lean = 10 - 8 * k;
        });
        tub.tilt = 0;
        Poof(tub.x, fl, 4);
        P.a1 = P.f1 = 0;
        P.lean = 0;
        P.hip = 3;
        yield return 0.4f;
        if (!OnSurf || tub.gone) yield break;
        act.prio = 2;
        yield return HopTo(delegate { return new V(tub.x, tub.y - U(1)); }, 9, 0.45f);
        if (surf != "wall") yield break;
        q.v -= 5;
        P.turn = 0;
        P.tuck = 0.6f;
        P.a0 = P.a1 = 0;
        P.eyes = "closed";
        yield return 1.2f;
        if (surf != "wall") yield break;
        P.eyes = null;
        P.lx = -0.8f;
        yield return 0.6f;
        P.lx = 0.8f;
        yield return 0.6f;
        P.lx = 0;
        P.eyes = "half";
        SayX("dive.dry");
        yield return 1.9f;
        if (surf != "wall") yield break;
        P.eyes = "closed";
        yield return 0.9f;
        if (surf != "wall") yield break;
        yield return FromTub(tub, Cl(Math.Abs(Cl(tub.x + d * 21 * u, lo, hi) - tub.x) < 15 * u ? tub.x - d * 21 * u
            : tub.x + d * 21 * u, lo, hi), fl, on, false);
      }
    }
    if (!OnSurf || tub.gone || l.gone) yield break;
    P.eyes = null;
    tub.onTick = null;
    l.onTick = null;
    l.q.b = 0;
    yield return HatOff(null);
    if (!OnSurf || tub.gone || l.gone) yield break;
    // the plug: the water goes, round and round
    if (tub.q.a > 0.05f) {
      yield return Beside(tub.x, 14.5f, "walk", 0);
      if (!OnSurf || tub.gone) yield break;
      P.turn = 50;
      P.hip = 2.5f;
      P.lean = 13;
      P.a1 = 1.2f;
      P.f1 = 3;
      yield return 0.4f;
      P.lean = 4;
      P.a1 = 1.8f;
      q.v += 4;
      K.At(this, delegate { K.Spark(tub.x, fl - U(9), 3, Color.White); });
      P.ly = 0.6f;
      float a0 = tub.q.a;
      double nr = 0;
      yield return For(1.2, delegate(float k) {
        tub.q.a = a0 * (1 - k);
        if (Now > nr) {
          nr = Now + 0.3;
          K.At(this, delegate {
            PFx f = K.Fx("ring", tub.x, fl - U(3) - U(6) * (1 - k));
            f.life = 0.35f;
            f.size = 0.9f * (1 - 0.6f * k);
            f.col = Ink.H("#BFE8FF");
          });
        }
      });
      tub.q.a = 0;
      P.a1 = P.f1 = 0;
      P.lean = 0;
      P.hip = 3;
      P.ly = 0;
    }
    yield return Pack(tub);
    if (!OnSurf || l.gone) yield break;
    float h0 = l.q.a;
    yield return Beside(l.x, 17, "walk", 0);
    if (!OnSurf || l.gone) yield break;
    P.ly = -0.9f;
    P.a1 = 1.5f;
    P.f1 = 2;
    yield return 0.4f;
    P.a1 = 0.4f;
    q.v -= 3;
    yield return For(0.7, delegate(float k) {
      l.q.a = Lerp(h0, 22, Ease(k));
      P.ly = -0.9f + 0.9f * k;
    });
    Poof(l.x, fl, 6);
    P.a1 = P.f1 = 0;
    P.ly = 0;
    yield return 0.25f;
    if (!OnSurf || l.gone) yield break;
    yield return Pack(l);
  }

  // ================= pancakes =================
  // a stream of something thin runs from his front paw down to there
  void Pour(float x, float y, string col) {
    V h = Hand(1);
    float x0 = h.x + dir * 4.5f * u, y0 = h.y - 1 * u;
    K.At(this, delegate {
      PFx f = K.Fx("crumb", x0 + Rnd(-0.4, 0.4) * u, y0);
      f.vx = (x - x0) / 0.2f;
      f.vy = 20 * s;
      f.g = Math.Max(0, 2 * ((y - y0) - 4 * s) / 0.04f);
      f.life = 0.2f;
      f.size = 1.6f;
      f.col = Ink.H(col);
      f.px = e;
    });
  }
  // 0 he wears it, 1 it does not come down. Until it does, 2 the whole stack
  public IEnumerator S_Pancake() {
    if (!OnSurf) yield break;
    int way = Way(3);
    yield return RoomFor(48, 38);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y;
    double t0;
    // what was that? His tummy
    yield return 0.4f;
    P.turn = 16;
    t0 = Now;
    while (Now - t0 < 0.7) {
      P.q = 0.05f * Sin2(Now * 34);
      P.bx = 0.25f * Sin2(Now * 41);
      yield return null;
    }
    P.q = 0;
    P.bx = 0;
    P.eyes = "big";
    P.ly = 0.9f;
    yield return 0.7f;
    P.eyes = null;
    for (int i = 0; i < 5; i++) {
      HandTo(1.5f + (i % 2 == 0 ? 1.4f : -1.4f), -3.4f);
      yield return 0.2f;
    }
    P.on1 = P.front = false;
    P.ly = 0;
    yield return 0.2f;
    SayX("pancake.idea");
    yield return 1.9f;
    if (!OnSurf) yield break;
    dir = d;
    // the stove, and the pan on it
    float sx = X + d * 25 * u, hot = fl - U(STOVE);
    Thing st = Put("stove", sx, 0);
    st.q.n = 1;
    yield return Unpack(st);
    if (!OnSurf || st.gone) yield break;
    Thing pn = Air("pan", sx, hot, 2);
    pn.dir = d;
    pn.Facing(d * pn.view);
    pn.shadow = 0;
    pn.landY = hot;
    pn.keep = 0.2f;
    double ns = 0;
    bool cook = false;
    pn.onTick = delegate(Thing z) {
      if (!cook || Now < ns) return;
      ns = Now + 0.22;
      K.At(this, delegate {
        PFx f = K.Fx("dust", z.x + Rnd(-3, 3) * u, z.y - 3 * u);
        f.vy = -Rnd(40, 70) * s;
        f.drag = 1.2f;
        f.life = 0.7f;
        f.px = e;
      });
    };
    yield return Swell(pn);
    yield return Beside(sx, 17, "walk", 0);
    if (!OnSurf || st.gone || pn.gone) yield break;
    d = dir;
    P.a1 = 0.8f;
    P.f1 = 3;
    P.lean = 6;
    yield return 0.25f;
    q.v += 2;
    yield return For(0.3, delegate(float k) { st.q.a = 0.5f * k; });
    P.a1 = P.f1 = 0;
    P.lean = 0;
    yield return 0.3f;
    if (!OnSurf || st.gone || pn.gone) yield break;
    // the batter: he stirs it, and in it goes
    yield return Fetch(1, "batter");
    Look bw = hold[1];
    bw.a = 1;
    P.turn = 20;
    P.eyes = "happy";
    t0 = Now;
    while (Now - t0 < 1.3) {
      float e = (float)(Now - t0);
      P.a1 = 1.1f + 0.12f * Sin2(e * 15);
      P.f1 = 1.9f + 0.3f * Sin2(e * 15 + 1.57);
      bw.ang = 7 * Sin2(e * 15);
      P.a0 = 1.1f + 0.2f * Sin2(e * 15);
      P.f0 = 2.4f;
      yield return null;
    }
    bw.ang = 0;
    P.a0 = P.f0 = 0;
    P.eyes = null;
    P.turn = 50;
    if (!OnSurf || pn.gone) yield break;
    P.a1 = 1.6f;
    P.f1 = 3;
    P.lean = 5;
    Thing c = Air("pancake", sx, hot - U(0.5f), 2);
    c.shadow = 0;
    c.dir = 1;
    c.landY = hot;
    c.q.grow = 0.05f;
    Thing c1 = c;
    cook = true;
    double np = 0;
    yield return For(0.2, delegate(float k) { bw.ang = 70 * k; });
    yield return For(1.2, delegate(float k) {
      c1.q.grow = 0.1f + 0.9f * (float)Math.Sqrt(k);
      bw.a = 1 - 0.55f * k;
      if (k < 0.9f && Now > np) {
        np = Now + 0.02;
        Pour(sx - d * 1.5f * u, hot - U(1), "#FFE0A0");
      }
    });
    yield return For(0.15, delegate(float k) { bw.ang = 70 * (1 - k); });
    bw.ang = 0;
    float left = bw.a;
    P.lean = 0;
    yield return Stow(1);
    if (!OnSurf || pn.gone || c.gone) yield break;
    // now it only has to get brown
    P.turn = 30;
    yield return Await(sx, hot, 1.8f);
    if (!OnSurf || pn.gone || c.gone) yield break;
    SayX("pancake.wait");
    yield return Await(sx, hot, 2.3f);
    if (!OnSurf || pn.gone || c.gone) yield break;
    P.turn = 50;
    P.lean = 10;
    P.ly = 0.5f;
    yield return 0.7f;
    P.eyes = "star";
    q.v += 4;
    P.lean = 0;
    P.ly = 0;
    yield return 0.5f;
    P.eyes = null;
    // the pan in his paw, away from the stove
    cook = false;
    bool inPan = true;
    Action<Thing> sits = delegate(Thing z) {
      if (!inPan) return;
      if (!pn.gone) {
        z.x = pn.x;
        z.y = pn.y - U(0.5f);
        z.tilt = 0;
        return;
      }
      V h = Hand(1);
      z.x = h.x + dir * U(10.4f);
      z.y = h.y - U(0.4f);
      z.tilt = 0;
    };
    c.End();
    stuff.Remove(c);
    c = Air("pancake", sx, hot - U(0.5f), 12);
    c.shadow = 0;
    c.dir = 1;
    c.onTick = sits;
    yield return Grab(pn, 1.5f);
    if (!OnSurf) yield break;
    st.q.a = 0;
    P.a1 = 0.8f;
    P.f1 = 3;
    d = -d;
    yield return Go(X + d * 15 * u, "walk");
    if (!OnSurf || c.gone) yield break;
    dir = d;
    P.turn = 40;
    P.a1 = 0.8f;
    P.f1 = 3;
    yield return 0.2f;
    Thing plate = null;
    List<Thing> stack = new List<Thing>();
    if (way == 2) {
      P.eyes = "sly";
      yield return 0.4f;
      P.eyes = null;
      plate = Put("dish", X - d * 19 * u, 0);
      plate.grow = 0.02f;
      yield return Swell(plate);
      if (!OnSurf || plate.gone) yield break;
    }
    // up, over, and back. A little one first
    float[] hs = way == 2 ? new float[] { 13, 14, 15, 15, 16 } : new float[] { 7, 14, 25, 40 };
    int m0 = hs.Length;
    float gr = 1000 * s;
    for (int i = 0; i < m0; i++) {
      bool last = i == m0 - 1;
      P.eyes = i == 0 ? null : "happy";
      P.a1 = 0.45f;
      P.hip = 2.4f;
      P.lean = 6;
      yield return way == 2 ? 0.14f : 0.24f;
      if (!OnSurf) yield break;
      P.a1 = 1.5f;
      P.hip = 3;
      P.lean = -4;
      q.v += 3 + i;
      yield return 0.05f;
      inPan = false;
      Thing fly = c;
      fly.onTick = null;
      float v = (float)Math.Sqrt(2 * gr * hs[i] * u), sx0 = fly.x, sy = fly.y, T = 2 * v / gr;
      if (way != 2 && last) v = (float)Math.Sqrt(2 * gr * (way == 1 ? sy - mon.scr.Top + 24 * u : 46 * u));
      // over his head, onto the plate behind him
      if (way == 2) {
        float px = plate.x, py = fl - U(1.2f) - U(1.45f) * i, high = Math.Max(26 * u, sy - py + 26 * u), v2 =
            (float)Math.Sqrt(2 * gr * high), T2 = v2 / gr + (float)Math.Sqrt(2 * (py - sy + high) / gr);
        int turn0 = i % 2 == 0 ? 360 : 720;
        t0 = Now;
        P.a1 = 0.9f;
        while (Now - t0 < T2) {
          float e = (float)(Now - t0), k = e / T2;
          fly.x = Lerp(sx0, px, k);
          fly.y = sy - v2 * e + gr * e * e / 2;
          fly.tilt = -d * turn0 * k;
          P.lx = k > 0.45f ? -d : d;
          P.ly = -0.8f;
          if (k > 0.5f) P.turn = 10;
          if (!OnSurf) yield break;
          yield return null;
        }
        fly.x = px;
        fly.y = py;
        fly.tilt = 0;
        stack.Add(fly);
        q.v -= 1;
        Poof(px, py, 3);
        P.turn = 40;
        P.lx = P.ly = 0;
        if (i == 1) {
          SayX("pancake.flip");
          yield return 1.2f;
        }
        if (last) continue;
        // the next one, out of the bowl in his other paw
        if (i == 0) {
          yield return Fetch(0, "batter");
          hold[0].a = left;
        }
        P.a0 = 1.5f;
        P.f0 = 2.6f;
        P.turn = 20;
        hold[0].ang = 40;
        inPan = true;
        c = Air("pancake", X, Y, 12);
        c.shadow = 0;
        c.dir = 1;
        c.onTick = sits;
        c.q.grow = 0.1f;
        Thing c0 = c;
        float l0 = hold[0].a;
        yield return For(0.34, delegate(float k) {
          c0.q.grow = 0.1f + 0.9f * k;
          hold[0].a = l0 - 0.1f * k;
          P.a1 = 0.8f;
        });
        hold[0].ang = 0;
        P.a0 = 1.0f;
        P.f0 = 1.4f;
        P.turn = 40;
        K.At(this, delegate {
          V h = Hand(1);
          for (int j = 0; j < 3; j++) {
            PFx f = K.Fx("dust", h.x + dir * Rnd(5, 11) * u, h.y - 2 * u);
            f.vy = -Rnd(40, 80) * s;
            f.life = 0.5f;
            f.px = e;
          }
        });
        yield return 0.2f;
        if (!OnSurf) yield break;
        continue;
      }
      t0 = Now;
      int turns = 1 + i;
      while (true) {
        float e = (float)(Now - t0);
        fly.y = sy - v * e + gr * e * e / 2;
        fly.x = sx0 + (last ? (X - sx0) * Math.Min(1, e * (way == 1 ? 0.3f : 1.6f)) : 0);
        fly.tilt = d * 360 * turns * Math.Min(1, e / T);
        P.ly = Cl((fly.y - Centre.y) / (40 * u), -1, 0.4f);
        P.lx = 0.5f * d;
        P.a1 = 1.0f;
        if (!OnSurf) yield break;
        if (last && way == 1 && (fly.y < mon.scr.Top - 12 * u || e > v / gr)) break;
        if (last && way == 0 && e > v / gr && fly.y > Head.y - 0.3f * u) break;
        if (!last && e > T) break;
        yield return null;
      }
      if (!last) {
        inPan = true;
        fly.onTick = sits;
        q.v -= 3;
        P.a1 = 0.6f;
        Poof(fly.x, fly.y, 2);
        yield return 0.2f;
        P.a1 = 0.8f;
        P.lx = P.ly = 0;
        if (i == 1) {
          P.eyes = "star";
          P.turn = 24;
          SayX("pancake.flip");
          yield return 1.8f;
          P.turn = 40;
          P.eyes = null;
          if (!OnSurf) yield break;
        }
      }
    }
    if (way == 0) {
      // very elegant
      c.onTick = delegate(Thing z) {
        V h = OnBody(-1.2f, -9);
        z.x = h.x;
        z.y = h.y + U(0.5f);
        z.tilt = P.lean * dir - dir * 7;
      };
      q.v -= 6;
      P.eyes = "closed";
      P.lx = P.ly = 0;
      yield return 0.5f;
      P.eyes = null;
      P.ly = -0.9f;
      yield return 0.8f;
      P.ly = 0;
      yield return Stow(1);
      if (!OnSurf || c.gone) yield break;
      P.turn = 10;
      P.a1 = 2.3f;
      yield return 0.35f;
      P.a1 = 0;
      P.eyes = "half";
      P.lean = -6;
      yield return 0.6f;
      P.lean = 0;
      SayX("pancake.hat");
      yield return 1.9f;
      if (!OnSurf || c.gone) yield break;
      // to the left, to the right, a few steps on the big stage
      P.eyes = "happy";
      for (int i = 0; i < 3; i++) {
        P.turn = i == 0 ? 44 : i == 1 ? -40 : 14;
        P.lean = i == 1 ? 7 : -7;
        P.a1 = i == 2 ? 2.1f : 0.5f;
        q.v += 3;
        K.At(this, delegate { K.Spark(Head.x + Rnd(-8, 8) * u, Head.y - 3 * u, 3); });
        yield return 0.75f;
      }
      P.a1 = 0;
      P.lean = 0;
      P.eyes = "half";
      yield return Go(X + d * 14 * u, "walk");
      if (!OnSurf || c.gone) yield break;
      dir = -d;
      P.turn = 30;
      P.eyes = "wink";
      yield return 0.6f;
      yield return Go(X - d * 14 * u, "walk");
      if (!OnSurf || c.gone) yield break;
      P.turn = 16;
      P.eyes = null;
      yield return 0.3f;
      // and then he smells it
      P.ly = -1;
      yield return 0.9f;
      P.eyes = "star";
      yield return 0.5f;
      P.a1 = 2.4f;
      yield return 0.1f;
      yield return Snatch(c);
      if (P.h1 == null) yield break;
      Look l = hold[1];
      P.a1 = 1.6f;
      P.f1 = 2;
      P.ly = 0;
      q.v += 3;
      yield return 0.3f;
      for (int i = 0; i < 4; i++) {
        l.a = 0.24f * (i + 1);
        Bits(3, "#EDB25A");
        yield return Chew(0.55f);
        yield return 0.12f;
      }
      Empty(1);
      P.a1 = P.f1 = 0;
      P.eyes = "happy";
      yield return 0.8f;
    } else if (way == 1) {
      // it is gone. He holds the pan where it has to come down. A little more to the left
      c.x = -9999;
      P.a1 = 0.8f;
      P.ly = -1;
      P.lx = 0;
      P.eyes = null;
      yield return 1.2f;
      P.a1 = 1.2f;
      for (int i = 0; i < 3; i++) {
        float gx = Cl(X + (i == 1 ? 12 : -7) * d * u, SurfMin(), SurfMax());
        yield return Go(gx, "walk");
        if (!OnSurf) yield break;
        dir = d;
        P.turn = 30;
        P.a1 = 1.2f;
        P.f1 = 3;
        P.ly = -1;
        yield return i == 2 ? 1.0f : 0.5f;
      }
      if (!OnSurf) yield break;
      P.eyes = "half";
      t0 = Now;
      while (Now - t0 < 1.2) {
        tap = 0.7f * Math.Max(0, Sin2((Now - t0) * 11));
        P.ly = Now - t0 < 0.7 ? 0 : -1;
        yield return null;
      }
      tap = 0;
      // is it perhaps under the pan?
      P.eyes = null;
      P.a1 = 2.2f;
      P.f1 = 2;
      P.hip = 2.4f;
      P.lean = 5;
      P.ly = 0.5f;
      P.lx = d;
      yield return 0.9f;
      P.a1 = 0.7f;
      P.hip = 3;
      P.lean = 0;
      P.ly = 1;
      P.lx = 0.4f * d;
      yield return 0.7f;
      P.ly = P.lx = 0;
      P.a1 = 0.8f;
      P.turn = 14;
      SayX("pancake.where");
      yield return 1.9f;
      if (!OnSurf) yield break;
      yield return Stow(1);
      if (!OnSurf) yield break;
      yield return Shrug();
      P.turn = 44;
      float gx1 = X + d * 20 * u;
      if (gx1 < SurfMin() || gx1 > SurfMax()) gx1 = X - d * 8 * u;
      yield return Go(gx1, "walk");
      if (!OnSurf) yield break;
      P.turn = 6;
      P.ly = 0;
      P.eyes = null;
      yield return 0.6f;
      LookCursor(false);
      yield return 0.8f;
      P.lx = P.ly = 0;
      if (!OnSurf) yield break;
      // flap
      act.prio = 2;
      c.x = X;
      c.y = mon.scr.Top - 10 * u;
      c.q.outw = 90;
      c.tilt = 0;
      float v1 = 900 * s;
      t0 = Now;
      while (c.y < Head.y + 3 * u && Now - t0 < 2) {
        v1 += 900 * s * K.dtNow;
        c.y += v1 * K.dtNow;
        c.x = X;
        if (!OnSurf) yield break;
        yield return null;
      }
      c.onTick = delegate(Thing z) {
        V h = OnBody(0, -5.0f);
        z.x = h.x;
        z.y = h.y + U(0.8f);
        z.dir = 1;
      };
      q.v -= 10;
      hip.v -= 30;
      P.turn = 0;
      Poof(X, Head.y, 5);
      P.a0 = P.a1 = 1.7f;
      yield return 0.35f;
      P.a0 = P.a1 = 0;
      act.prio = 1;
      yield return 1.2f;
      if (!OnSurf || c.gone) yield break;
      // two holes, so that he can see
      c.q.n = 1;
      Bits(4, "#EDB25A");
      q.v += 3;
      yield return 0.4f;
      P.eyes = null;
      P.lx = -1;
      yield return 0.5f;
      P.lx = 1;
      yield return 0.5f;
      P.lx = 0;
      yield return 0.3f;
      SayX("pancake.face");
      yield return 1.9f;
      if (!OnSurf || c.gone) yield break;
      t0 = Now;
      double cr = 0;
      while (Now - t0 < 1.9) {
        float k = (float)((Now - t0) / 1.9);
        c.q.a = k * 0.95f;
        P.q = 0.03f * Sin2(k * 60);
        if (Now > cr) {
          cr = Now + 0.16;
          Bits(2, "#EDB25A");
        }
        if (!OnSurf || c.gone) yield break;
        yield return null;
      }
      c.End();
      stuff.Remove(c);
      P.q = 0;
      P.eyes = "happy";
      yield return Chew(0.7f);
      yield return 0.5f;
    } else {
      // five. Butter on top, and syrup until it runs down
      yield return Stow(0);
      if (!OnSurf) yield break;
      yield return Stow(1);
      if (!OnSurf || plate.gone) yield break;
      dir = -d;
      P.turn = 44;
      P.eyes = "star";
      yield return 0.8f;
      P.eyes = null;
      yield return Beside(plate.x, 13.5f, "walk", 0);
      if (!OnSurf || plate.gone) yield break;
      float top = fl - U(1.2f) - U(1.45f) * 5, px0 = plate.x;
      yield return Fetch(1, "butter");
      P.a1 = 1.6f;
      P.f1 = 2.6f;
      yield return 0.2f;
      Thing bt = Toss(1, 0, 0, 0, 2);
      P.a1 = P.f1 = 0;
      if (bt != null) {
        yield return Lob(bt, px0, top, 7 * u, 360 * dir);
        if (!OnSurf || bt.gone) yield break;
        bt.fall = false;
        bt.sinks = false;
        bt.x = px0;
        bt.y = top;
        bt.tilt = 0;
        bt.vx = bt.vy = 0;
        bt.av = 0;
        bt.rest = true;
        bt.keep = 0.3f;
        q.v += 1;
        stack.Add(bt);
      }
      yield return 0.3f;
      yield return Fetch(1, "syrup");
      if (!OnSurf || plate.gone) yield break;
      P.a1 = 2.0f;
      P.f1 = 3;
      P.lean = 6;
      Look sy1 = hold[1];
      yield return For(0.25, delegate(float k) { sy1.ang = 125 * Ease(k); });
      Thing ct = Air("coat", px0, top + U(0.4f), 2);
      ct.shadow = 0;
      ct.keep = 0.3f;
      ct.dir = 1;
      double n2 = 0;
      P.eyes = "happy";
      yield return For(2.0, delegate(float k) {
        ct.q.a = k;
        if (k < 0.85f && Now > n2) {
          n2 = Now + 0.02;
          Pour(px0, top, "#9C5220");
        }
        P.a1 = 2.0f + 0.08f * Sin2(k * 12);
      });
      yield return For(0.2, delegate(float k) { sy1.ang = 125 * (1 - k); });
      sy1.ang = 0;
      P.lean = 0;
      yield return Stow(1);
      if (!OnSurf || plate.gone || ct.gone) yield break;
      P.turn = 24;
      P.eyes = "star";
      SayX("pancake.stack");
      yield return 1.9f;
      P.eyes = null;
      if (!OnSurf || plate.gone) yield break;
      // one look left, one look right. In one go
      P.turn = 44;
      P.lx = -1;
      yield return 0.35f;
      P.lx = 1;
      yield return 0.35f;
      P.lx = 0;
      P.eyes = "closed";
      P.mouth = "o";
      P.hip = 1.6f;
      P.q = 0.16f;
      P.lean = 10;
      yield return 0.4f;
      for (int i = stack.Count - 1; i >= 0; i--) {
        Thing z = stack[i];
        if (z.gone) continue;
        z.fall = false;
        z.onTick = null;
        float x1 = z.x, y1 = z.y, cy = ct.y, ca = ct.q.a;
        yield return For(0.12, delegate(float k) {
          if (i < 5 && !ct.gone) {
            ct.y = cy + U(1.45f) * k;
            ct.q.a = Lerp(ca, 0.5f + 0.5f * Math.Min(1, i * 0.24f), k);
          }
          V m = OnBody(7, -4.5f);
          z.x = Lerp(x1, m.x, k);
          z.y = Lerp(y1, m.y, k);
          z.q.grow = 1 - 0.6f * k;
        });
        z.End();
        stuff.Remove(z);
        if (i == 0) {
          ct.End();
          stuff.Remove(ct);
        }
        P.q = 0.16f - 0.05f * (stack.Count - i);
        q.v -= 2.5f;
        Bits(2, "#EDB25A");
        if (!OnSurf) yield break;
      }
      P.mouth = null;
      P.lean = 0;
      P.hip = 2;
      yield return Chew(1.4f);
      P.q = -0.17f;
      P.eyes = "half";
      P.turn = 8;
      yield return 0.6f;
      yield return Gulp();
      P.q = -0.17f;
      P.eyes = "happy";
      P.blush = true;
      P.a0 = P.a1 = -0.4f;
      for (int i = 0; i < 3; i++) {
        P.a1 = 0.6f;
        q.v -= 2;
        yield return 0.2f;
        P.a1 = -0.2f;
        yield return 0.18f;
      }
      SayX("pancake.full");
      yield return 1.9f;
      P.eyes = "big";
      P.mouth = "o";
      q.v += 9;
      if (OnSurf) Hop(7);
      while (surf == "air") yield return null;
      if (!OnSurf || plate.gone) yield break;
      P.mouth = null;
      q.v -= 6;
      yield return 0.6f;
      // he lies down for a moment, next to the empty plate
      P.eyes = "half";
      P.q = -0.14f;
      P.loaf = 1;
      yield return 0.5f;
      P.eyes = "closed";
      yield return 2.2f;
      P.blush = false;
      P.eyes = null;
      P.loaf = 0;
      P.q = 0;
      yield return 0.3f;
      if (!OnSurf || plate.gone) yield break;
      yield return Beside(plate.x, 13, "walk", 0);
      if (!OnSurf || plate.gone) yield break;
      yield return Grab(plate);
      yield return Stow(1);
    }
    if (!OnSurf || st.gone) yield break;
    P.eyes = null;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    yield return 0.2f;
    yield return Pack(st);
    if (!OnSurf) yield break;
    yield return Dusting();
  }
}
