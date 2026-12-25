// Clawd the desktop pet: stories he plays alone, third batch, fourth part: jelly, chili and soda. Each one is a small film: how he
// gets the idea, the first tries, the big moment (another one each time), what comes of it, and he clears it away himself.
// How they are made: see clawd_pet_solo1.cs. What he says: clawd_pet_words_play3.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= jelly =================
  // he goes there, and it hops after him
  IEnumerator Hopped(Thing j, Spring sq, float x, string gait, float gap, float speed) {
    Co go = new Co();
    go.Start(Go(x, gait));
    float fl = Y, hx = 0.76f;
    double t0 = Now;
    int d = x >= X ? 1 : -1;
    while (true) {
      bool on = go.Step(Now) && Now - t0 < 6;
      hx += K.dtNow * (gait == "walk" ? 3.4f : 5.5f);
      float ph = hx - (int)hx;
      if ((X - j.x) * d > gap * u && ph < 0.75f) j.x += d * speed * s * K.dtNow;
      else if (ph < 0.1f && (X - j.x) * d <= gap * u) hx = (int)hx + 0.76f;
      j.y = fl - 5 * u * Math.Max(0, Sin2(ph / 0.75f * 3.14159));
      if (ph > 0.75f && sq.v < 1) sq.v = 6;
      if (!OnSurf) yield break;
      if (!on && ph > 0.75f) break;
      yield return null;
    }
    j.y = fl;
  }
  // 0 he jumps on it until it keeps him, 1 he eats it, and now he wobbles, 2 it comes closer whenever he looks away
  public IEnumerator S_Jelly() {
    if (!OnSurf) yield break;
    int way = Way(3);
    IntPtr on = winH;
    yield return RoomFor(way == 2 ? 84 : 34, 46);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, lo = SurfMin() + 2, hi = SurfMax() - 2, to = 0;
    double t0;
    Thing j = Put("jelly", X + d * 25 * u, 0);
    j.py = 0;
    Spring wob = new Spring(0), sq = new Spring(0);
    j.onTick = delegate(Thing z) {
      z.q.a = Cl(wob.To(to, 3.1f, 0.055f, K.dtNow), -7, 7);
      z.q.b = Cl(sq.To(0, 4.4f, 0.12f, K.dtNow), -0.2f, 0.92f);
    };
    yield return Unpack(j);
    if (!OnSurf || j.gone) yield break;
    // it does not stop. He waits until it does, and goes along with it a little
    Action<float> with = delegate(float f) {
      float w = j.q.a * j.dir * d;
      P.bx = 0.28f * dir * w * f;
      P.lean = 1.7f * w * f;
      P.lx = Cl(j.q.a * j.dir * 0.3f, -1, 1);
    };
    d = dir;
    P.turn = 44;
    wob.v = 120;
    t0 = Now;
    while (Now - t0 < 2.6) {
      with(Now - t0 > 0.9 ? 1 : 0);
      P.eyes = Now - t0 < 0.9 ? "big" : null;
      if (!OnSurf || j.gone) yield break;
      yield return null;
    }
    P.bx = 0;
    P.lean = 0;
    P.lx = 0;
    // one poke, a real one, and one with all he has
    yield return Beside(j.x, 15.5f, "sneak", 0);
    if (!OnSurf || j.gone) yield break;
    d = dir;
    P.turn = 44;
    yield return 0.4f;
    for (int i = 0; i < 3; i++) {
      P.a1 = 0.7f;
      P.f1 = 2;
      P.lean = -4 - 3 * i;
      yield return 0.2f + 0.1f * i;
      P.a1 = 1.0f;
      P.f1 = 3;
      P.lean = 5 + 3 * i;
      yield return 0.12f;
      wob.v += j.dir * d * (55 + 32 * i);
      if (i == 2) sq.v = 6;
      P.a1 = 0.3f;
      P.f1 = 0;
      P.lean = 0;
      P.eyes = "big";
      if (i == 1) SayX("jelly.poke");
      t0 = Now;
      double T = i == 1 ? 1.9 : 1.2;
      while (Now - t0 < T) {
        with(1);
        if (Now - t0 > 0.45) P.eyes = "happy";
        if (!OnSurf || j.gone) yield break;
        yield return null;
      }
      P.bx = 0;
      P.lean = 0;
      P.lx = 0;
    }
    P.eyes = null;
    if (way == 0) {
      // there is only one thing to do with something like that
      P.eyes = "sly";
      P.ly = -0.5f;
      yield return 0.9f;
      P.ly = 0;
      P.eyes = null;
      yield return Beside(j.x, 27, "walk", 0);
      if (!OnSurf || j.gone) yield break;
      d = dir;
      yield return Gauge(1.1f);
      if (!OnSurf || j.gone) yield break;
      act.prio = 2;
      float top = fl - U(10.6f);
      float[] hs = { 13, 19, 25, 30, 34 };
      for (int i = 0; i < 5; i++) {
        if (i == 0) {
          yield return Windup(0.8f);
          if (!OnSurf) yield break;
          Lift();
        }
        int i0 = i;
        P.eyes = "happy";
        if (i == 2) SayX("jelly.jump");
        yield return Sky(j.x, top, hs[i], delegate(float k) {
          P.a0 = P.a1 = 2.1f;
          P.splay = i0 % 2 == 1 && k > 0.3f && k < 0.7f ? 1 : 0;
          if (i0 == 3) {
            P.turn = 44 + 360 * Ease(k);
            yaw.Snap(P.turn * dir);
          }
        });
        if (surf != "wall") yield break;
        if (i == 3) {
          P.turn = 44;
          yaw.Snap(44 * dir);
        }
        P.splay = 0;
        if (i == 4) break;
        t0 = Now;
        float T = 0.2f;
        while (Now - t0 < T) {
          float b = Sin2((Now - t0) / T * Math.PI);
          sq.Snap(0.75f * b);
          sq.v = 0;
          Y = top + U(6.9f) * b;
          P.tuck = 0.8f * b;
          P.a0 = P.a1 = 1.4f - 2 * b;
          if (surf != "wall") yield break;
          yield return null;
        }
        sq.Snap(0);
        sq.v = -14;
        wob.v = 50;
        q.v += 5;
        Splash(j.x, top, 6, 0.6f, "#66D987");
      }
      // the fifth time it keeps him. He pulls himself up, and sinks back in. Well, it is quite comfortable
      Splash(j.x, top, 12, 0.9f, "#66D987");
      wob.v = 90;
      q.v -= 8;
      P.turn = 6;
      P.eyes = "big";
      bool said = false;
      t0 = Now;
      while (Now - t0 < 8.4) {
        float e = (float)(Now - t0), up = 0;
        P.tuck = 1;
        P.bx = 0;
        P.lean = 0;
        P.a0 = P.a1 = 0.2f;
        if (e < 1.2f) {
          P.eyes = "big";
          P.ly = e > 0.5f ? 0.9f : 0;
        } else if (e < 3.0f) {
          float k = (e - 1.2f) / 1.8f;
          P.ly = 0;
          P.eyes = k < 0.75f ? "strain" : "big";
          P.a0 = P.a1 = 1.5f;
          up = 2.6f * (k < 0.75f ? Ease(k / 0.75f) : 1 - Ease((k - 0.75f) * 4));
          P.bx = 0.35f * Sin2(e * 40);
          if (k > 0.97f && sq.v < 1) sq.v = 5;
        } else if (e < 5.8f) {
          P.eyes = "half";
          if (!said && e > 3.5f) {
            said = true;
            SayX("jelly.stuck");
          }
        } else {
          float k = (e - 5.8f) / 2.6f;
          P.eyes = k < 0.25f ? "sly" : "happy";
          to = 6.5f * k * Sin2((e - 5.8f) * 8.2);
          P.lean = 2.2f * j.q.a * j.dir * d;
          P.a0 = P.a1 = 1.2f;
        }
        sq.Snap(0.62f + 0.03f * Sin2(e * 7) - 0.09f * up);
        sq.v = 0;
        X = j.x + U(j.q.a * 0.5f) * j.dir;
        Y = fl - U(4.2f) - up * u;
        if (surf != "wall") yield break;
        yield return null;
      }
      // left, right, left, and out
      to = 0;
      P.bx = 0;
      P.tuck = 0;
      P.lean = 0;
      sq.Snap(0.3f);
      sq.v = -16;
      wob.v = 130;
      Ringing(j.x, top, 1.1f, "#66D987");
      Splash(j.x, top, 10, 1, "#66D987");
      P.eyes = "big";
      float lx = j.x + d * 27 * u;
      if (lx > hi - 4 * u || lx < lo + 4 * u) lx = j.x - d * 27 * u;
      int fd = lx > j.x ? 1 : -1;
      float r1 = rot.x;
      tumble = true;
      av = 0;
      yield return Sky(lx, fl, 24, delegate(float k) {
        rot.x = r1 + fd * 360 * Ease(k);
        av = 0;
        P.a0 = P.a1 = 1.8f;
      });
      tumble = false;
      rot.x = 0;
      Thing bl = Air("blob", X, Head.y, 12);
      bl.shadow = 0;
      bl.keep = 0.2f;
      bl.onTick = delegate(Thing z) {
        V h = OnBody(0.6f, -9);
        z.x = h.x;
        z.y = h.y + U(0.5f);
        z.dir = 1;
        z.tilt = P.lean * dir;
      };
      if (!Down1(on, 7)) yield break;
      act.prio = 1;
      P.a0 = P.a1 = 0;
      dir = -fd;
      P.turn = 30;
      yield return 0.9f;
      if (!OnSurf || j.gone) yield break;
      // there is something on his head
      P.eyes = null;
      P.ly = -1;
      yield return 0.6f;
      P.lx = 0.6f;
      yield return 0.3f;
      P.lx = -0.6f;
      yield return 0.3f;
      P.lx = 0;
      P.a1 = 2.4f;
      yield return 0.12f;
      yield return Snatch(bl);
      if (P.h1 == null) yield break;
      Look bq = hold[1];
      P.a1 = 1.2f;
      P.f1 = 1.8f;
      P.ly = 0;
      q.v += 2;
      yield return 0.6f;
      P.eyes = "sly";
      P.lx = -1;
      yield return 0.3f;
      P.lx = 1;
      yield return 0.3f;
      P.lx = 0;
      P.a1 = 1.6f;
      P.f1 = 3;
      P.mouth = "o";
      yield return 0.18f;
      Empty(1);
      P.a1 = P.f1 = 0;
      P.eyes = "happy";
      yield return Chew(0.9f);
      SayX("jelly.out");
      yield return 1.9f;
      if (!OnSurf || j.gone) yield break;
      // good jelly
      P.eyes = null;
      yield return Beside(j.x, 14, "walk", 0);
      if (!OnSurf || j.gone) yield break;
      for (int i = 0; i < 3; i++) {
        P.a1 = 1.9f;
        P.f1 = 3;
        yield return 0.15f;
        P.a1 = 1.4f;
        sq.v = 4;
        wob.v += 22;
        yield return 0.18f;
      }
      P.a1 = P.f1 = 0;
      yield return 0.4f;
      yield return Pack(j);
    } else if (way == 1) {
      // the cherry first
      P.eyes = "star";
      P.ly = -0.3f;
      yield return 0.9f;
      P.ly = 0;
      yield return Beside(j.x, 14, "walk", 0);
      if (!OnSurf || j.gone) yield break;
      d = dir;
      P.eyes = null;
      P.lx = -1;
      yield return 0.35f;
      P.lx = 1;
      yield return 0.35f;
      P.lx = 0;
      P.a1 = 2.0f;
      P.f1 = 2.6f;
      P.lean = 9;
      yield return 0.25f;
      j.q.n = 1;
      wob.v += 50;
      P.lean = 0;
      P.a1 = 1.6f;
      P.f1 = 3;
      P.mouth = "o";
      yield return 0.16f;
      P.a1 = P.f1 = 0;
      P.eyes = "happy";
      yield return Chew(1.0f);
      yield return 0.4f;
      if (!OnSurf || j.gone) yield break;
      // the rest with a spoon, like somebody with manners. Each spoon is a little faster
      yield return Fetch(1, "spoon");
      Look sp = hold[1];
      for (int i = 0; i < 4; i++) {
        P.eyes = null;
        P.a1 = 1.6f;
        P.f1 = 2.2f;
        P.lean = 9;
        P.hip = 2.7f;
        yield return For(0.24 - 0.04 * i, delegate(float k) { sp.ang = 135 * Ease(k); });
        j.q.n = i + 2;
        wob.v += (i % 2 == 0 ? 1 : -1) * 70;
        Bits(2, "#66D987");
        P.lean = 2;
        P.hip = 3;
        P.a1 = 1.5f;
        P.f1 = 3;
        P.mouth = "o";
        yield return For(0.18, delegate(float k) { sp.ang = Lerp(135, -75, k); });
        P.eyes = i < 2 ? "closed" : "happy";
        yield return 0.08f;
        sp.ang = 0;
        P.a1 = 1.2f;
        P.f1 = 1.6f;
        yield return Chew(0.85f - 0.2f * i);
        if (!OnSurf || j.gone) yield break;
      }
      yield return Stow(1);
      if (!OnSurf || j.gone) yield break;
      P.eyes = null;
      P.turn = 30;
      P.lx = -1;
      yield return 0.4f;
      P.lx = 1;
      yield return 0.4f;
      P.lx = 0;
      P.turn = 44;
      P.mouth = "o";
      P.lean = 15;
      P.hip = 2.0f;
      yield return 0.3f;
      j.q.n = 6;
      Bits(4, "#66D987");
      P.lean = 2;
      P.hip = 3;
      P.eyes = "happy";
      yield return Chew(0.6f);
      P.lean = 0;
      yield return 0.5f;
      if (!OnSurf) yield break;
      // something is still wobbling
      P.turn = 6;
      yield return Gulp();
      P.eyes = null;
      q.v += 9;
      yield return 0.35f;
      P.eyes = "big";
      Action<float, float> wobble = delegate(float a, float w) {
        P.lean = 8 * a * Sin2(w);
        P.q = 0.09f * a * Sin2(w * 1.31 + 1);
        P.bx = 0.8f * a * Sin2(w * 1.1);
      };
      t0 = Now;
      while (Now - t0 < 1.3) {
        wobble(1.2f * (float)Math.Exp(-(Now - t0) * 1.3), (float)(Now - t0) * 21);
        yield return null;
      }
      P.eyes = null;
      yield return 0.4f;
      for (int i = 0; i < 2; i++) {
        P.a1 = 0.2f;
        HandTo(2, -4);
        yield return 0.2f;
        P.on1 = P.front = false;
        q.v -= 3;
        P.eyes = "big";
        if (i == 1) SayX("jelly.me");
        t0 = Now;
        while (Now - t0 < 1.0 + 0.9 * i) {
          wobble(1.4f * (float)Math.Exp(-(Now - t0) * (1.5 - 0.6 * i)), (float)(Now - t0) * 21);
          yield return null;
        }
        if (!OnSurf) yield break;
      }
      // four steps, and each one goes all the way through him
      dir = -d;
      P.turn = 44;
      for (int i = 0; i < 4; i++) {
        float gx = Cl(X + dir * 8 * u, lo, hi);
        Co cw = new Co();
        cw.Start(Go(gx, "walk"));
        t0 = Now;
        while (cw.Step(Now) || Now - t0 < 0.55) {
          wobble(1.1f, (float)(Now - t0) * 20);
          if (!OnSurf) yield break;
          yield return null;
        }
        q.v += 4;
      }
      // he holds his breath, that helps. Then he breathes out
      P.turn = 0;
      t0 = Now;
      while (Now - t0 < 0.8) {
        wobble(1.2f * (float)Math.Exp(-(Now - t0) * 4), (float)(Now - t0) * 21);
        yield return null;
      }
      P.lean = P.bx = 0;
      P.puff = true;
      P.eyes = "strain";
      P.q = 0.08f;
      yield return 1.6f;
      if (!OnSurf) yield break;
      P.puff = false;
      P.mouth = "o";
      P.eyes = "big";
      t0 = Now;
      while (Now - t0 < 1.5) {
        wobble(1.4f * (float)Math.Exp(-(Now - t0) * 1.2), (float)(Now - t0) * 21);
        if (Now - t0 > 0.4) P.mouth = null;
        if (Now - t0 > 0.6) P.eyes = "happy";
        yield return null;
      }
      P.lean = 0;
      P.q = 0;
      P.bx = 0;
      if (!OnSurf) yield break;
      // best lying down
      P.eyes = "half";
      P.loaf = 1;
      t0 = Now;
      while (Now - t0 < 3.4) {
        float e = (float)(Now - t0);
        if (e > 0.7f) P.eyes = "closed";
        float a = 0.7f * (float)Math.Exp(-e * 1.1);
        P.q = -0.06f + 0.07f * a * Sin2(e * 24);
        P.bx = 0.5f * a * Sin2(e * 21);
        if (!OnSurf) yield break;
        yield return null;
      }
      P.bx = 0;
      P.q = 0;
      P.loaf = 0;
      P.eyes = null;
      yield return 0.5f;
      if (!OnSurf || j.gone) yield break;
      yield return Beside(j.x, 12.5f, "walk", 0);
      if (!OnSurf || j.gone) yield break;
      yield return Grab(j, 4);
      yield return Stow(1);
    } else {
      // he turns away from it. It does not stay where it was
      P.eyes = null;
      dir = -d;
      yield return Go(X - d * 28 * u, "walk");
      if (!OnSurf || j.gone) yield break;
      for (int i = 0; i < 2; i++) {
        P.turn = 40;
        yield return i == 0 ? 0.8f : 0.6f;
        float x9 = j.x, step = (Math.Abs(j.x - X) - 24 * u) / (2 - i) / 2 * Math.Sign(X - j.x);
        for (int h = 0; h < 2; h++) {
          float x0 = x9 + step * h;
          sq.v = 9;
          yield return 0.08f;
          t0 = Now;
          while (Now - t0 < 0.26) {
            float k = (float)((Now - t0) / 0.26);
            j.x = x0 + step * k;
            j.y = fl - 5 * u * Sin2(k * 3.14159);
            if (i > 0 || h > 0) P.lx = 0.8f * d;
            yield return null;
          }
          j.y = fl;
          sq.v = 10;
          wob.v = 45;
          if (!OnSurf || j.gone) yield break;
          yield return 0.12f;
        }
        P.eyes = "big";
        q.v += 3;
        yield return 0.3f;
        // it was always there, wasn't it
        wob.Snap(0);
        wob.v = 0;
        sq.Snap(0);
        sq.v = 0;
        P.lx = 0;
        dir = d;
        P.turn = 44;
        yield return 1.1f;
        if (!OnSurf || j.gone) yield break;
        P.eyes = "half";
        P.lean = 7;
        yield return 0.8f;
        P.lean = 0;
        P.eyes = null;
        yield return 0.2f;
        dir = -d;
        yield return Go(X - d * 7 * u, "walk");
        if (!OnSurf || j.gone) yield break;
      }
      // the third time he only pretends to look away
      P.turn = 40;
      P.eyes = "sly";
      yield return 0.7f;
      sq.v = 9;
      yield return 0.08f;
      float x3 = j.x, dx3 = Math.Sign(X - j.x) * 5 * u;
      t0 = Now;
      while (Now - t0 < 0.16) {
        float k = (float)((Now - t0) / 0.32);
        j.x = x3 + dx3 * 2 * k;
        j.y = fl - 8 * u * Sin2(k * 3.14159);
        yield return null;
      }
      j.x = x3 + dx3;
      j.y = fl - 8 * u;
      j.fall = false;
      wob.Snap(0);
      wob.v = 0;
      sq.Snap(0);
      sq.v = 0;
      if (!OnSurf || j.gone) yield break;
      yaw.v += 900 * d;
      dir = d;
      P.turn = 44;
      P.eyes = "big";
      q.v += 5;
      yield return 1.4f;
      P.eyes = "half";
      P.lean = 5;
      yield return 0.6f;
      P.lean = 0;
      if (!OnSurf || j.gone) yield break;
      // it hangs in the air and does not move. Then it remembers that it cannot do that
      t0 = Now;
      while (Now - t0 < 0.18) {
        float k = (float)((Now - t0) / 0.18);
        j.y = fl - 8 * u * (1 - k * k);
        yield return null;
      }
      j.y = fl;
      sq.v = 16;
      wob.v = 80;
      Poof(j.x, fl, 5);
      SayX("jelly.creep");
      yield return 2.0f;
      if (!OnSurf || j.gone) yield break;
      // nose to nose, if they had one. He bends forward, it bends forward
      P.eyes = null;
      yield return Beside(j.x, 15.5f, "sneak", 0);
      if (!OnSurf || j.gone) yield break;
      d = dir;
      P.turn = 44;
      P.lean = 9;
      P.eyes = "half";
      yield return 0.9f;
      to = -d * j.dir * 5;
      P.eyes = null;
      yield return 0.6f;
      P.lean = -7;
      P.eyes = "big";
      yield return 0.7f;
      if (!OnSurf || j.gone) yield break;
      to = 0;
      sq.v = 18;
      float jx = j.x, near = X + d * 13.0f * u;
      yield return For(0.16, delegate(float k) {
        j.x = Lerp(jx, near, k);
        j.y = fl - 4 * u * Sin2(k * 3.14159);
      });
      j.y = fl;
      wob.v = 100;
      q.v += 12;
      P.lean = 0;
      P.a0 = P.a1 = 2;
      K.At(this, delegate {
        PFx f = K.Fx("bang", Head.x, Head.y - 3 * u);
        f.life = 0.5f;
      });
      if (OnSurf) Hop(12);
      while (surf == "air") yield return null;
      if (!OnSurf || j.gone) yield break;
      P.a0 = P.a1 = 0;
      // he runs. It hops
      dir = -d;
      P.eyes = "big";
      SayX("jelly.run");
      yield return Hopped(j, sq, Cl(X - d * 95 * u, lo, hi), "dash", 15, 230);
      if (!OnSurf || j.gone) yield break;
      dir = d;
      P.turn = 44;
      q.v += 9;
      yield return 0.35f;
      act.prio = 2;
      float ov = Cl(j.x + d * 24 * u, lo, hi);
      yield return Windup(0.6f);
      if (!OnSurf || j.gone) yield break;
      Lift();
      yield return Sky(ov, fl, 17, delegate(float k) {
        P.a0 = P.a1 = 2.1f;
        P.splay = k > 0.3f && k < 0.7f ? 1 : 0;
        P.ly = 0.8f;
      });
      P.splay = 0;
      P.ly = 0;
      P.a0 = P.a1 = 0;
      if (!Down1(on, 6)) yield break;
      act.prio = 1;
      dir = d;
      yield return Hopped(j, sq, Cl(X + d * 62 * u, lo, hi), "dash", 15, 230);
      if (!OnSurf || j.gone) yield break;
      d = X >= j.x ? -1 : 1;
      wob.v = 70;
      dir = d;
      P.turn = 44;
      P.a0 = P.a1 = 1.7f;
      P.f0 = P.f1 = 2;
      P.eyes = "closed";
      P.lean = -9;
      yield return 1.3f;
      P.eyes = "wink";
      yield return 0.7f;
      if (!OnSurf || j.gone) yield break;
      // it only wants to be near him
      P.eyes = null;
      P.lean = 0;
      P.a0 = P.a1 = 0;
      P.f0 = P.f1 = 0;
      yield return 0.3f;
      if (Math.Abs(j.x - X) > 14.5f * u) {
        float x4 = j.x, x5 = X + d * 14 * u;
        sq.v = 7;
        yield return For(0.24, delegate(float k) {
          j.x = Lerp(x4, x5, k);
          j.y = fl - 2.5f * u * Sin2(k * 3.14159);
        });
        j.y = fl;
      }
      to = -d * j.dir * 5.5f;
      yield return 0.9f;
      P.eyes = "half";
      yield return 0.5f;
      P.a1 = 1.7f;
      P.f1 = 3;
      for (int i = 0; i < 4; i++) {
        P.a1 = 1.9f;
        yield return 0.16f;
        P.a1 = 1.4f;
        sq.v = 3;
        wob.v += 20;
        yield return 0.2f;
        if (i == 1) P.eyes = "happy";
      }
      K.At(this, delegate {
        PFx f = K.Fx("heart", j.x, fl - U(17));
        f.vy = -30 * s;
        f.life = 1.2f;
      });
      P.a1 = P.f1 = 0;
      SayX("jelly.pet");
      yield return 1.9f;
      if (!OnSurf || j.gone) yield break;
      to = 0;
      P.eyes = null;
      // it comes along with him, and it goes into the suitcase all by itself
      int g = X + d * 60 * u < hi && X + d * 60 * u > lo ? d : -d;
      yield return Hopped(j, sq, Cl(X + g * 34 * u, lo + 24 * u, hi - 24 * u), "walk", 14, 130);
      if (!OnSurf || j.gone) yield break;
      g = X >= j.x ? 1 : -1;
      dir = g;
      P.turn = 44;
      yield return Fetch(1, "case");
      Thing c = Toss(1, g * 60 * s, -150 * s, 0, 2);
      if (c == null) yield break;
      float cx = X + g * 17 * u;
      c.dir = 1;
      c.onTick = delegate(Thing z) {
        if (!z.fall) return;
        z.vx = (cx - z.x) * 6;
      };
      P.a1 = P.f1 = 0;
      t0 = Now;
      while (!c.rest && Now - t0 < 1.1) yield return null;
      c.onTick = null;
      c.fall = false;
      c.x = cx;
      c.y = fl;
      c.vx = 0;
      c.tilt = 0;
      c.q.a = 1;
      Poof(cx, fl, 4);
      q.v += 2;
      yield return 0.3f;
      P.turn = 10;
      P.lx = -g;
      yield return 0.5f;
      P.a1 = 1.5f;
      P.f1 = 1.6f;
      yield return Nod(2);
      if (!OnSurf || j.gone || c.gone) yield break;
      float x6 = j.x;
      sq.v = 10;
      yield return 0.12f;
      yield return For(0.75, delegate(float k) {
        j.x = Lerp(x6, cx, k);
        j.y = fl - (27 * Sin2(k * 3.14159) + 4 * k) * u;
        if (k > 0.72f) j.grow = 1 - 0.92f * (k - 0.72f) / 0.28f;
        P.lx = k < 0.5f ? -g : g;
        P.ly = -0.9f * Sin2(k * 3.14159);
        P.turn = 10 + 34 * k;
      });
      j.End();
      stuff.Remove(j);
      c.q.a = 0;
      q.v += 2;
      Poof(cx, fl, 5);
      P.a1 = P.f1 = 0;
      P.lx = P.ly = 0;
      if (!OnSurf) yield break;
      // it is still in a good mood in there
      for (int i = 0; i < 3; i++) {
        yield return i == 2 ? 0.7f : 0.4f;
        if (c.gone) yield break;
        yield return For(0.22, delegate(float k) {
          c.y = fl - (2.5f + i) * u * Sin2(k * 3.14159);
          c.tilt = 6 * Sin2(k * 6.28);
        });
        c.y = fl;
        c.tilt = 0;
        Poof(c.x, fl, 2);
        if (i == 1) P.eyes = "happy";
        if (!OnSurf) yield break;
      }
      yield return 0.5f;
      yield return Beside(c.x, 15, "walk", 0);
      if (!OnSurf || c.gone) yield break;
      yield return Grab(c);
      yield return For(0.5, delegate(float k) { hold[1].ang = 9 * Sin2(k * 25) * (1 - k); });
      hold[1].ang = 0;
      yield return Stow(1);
    }
    if (!OnSurf) yield break;
    P.eyes = null;
    yield return 0.2f;
  }

  // ================= chili =================
  void Flame(float ox, float oy, float vx, float vy) {
    V m = OnBody(ox, oy);
    K.At(this, delegate {
      PFx f = K.Fx("crumb", m.x + Rnd(-1, 1) * u, m.y + Rnd(-1, 1) * u);
      f.vx = vx + Rnd(-40, 40) * s;
      f.vy = vy + Rnd(-40, 40) * s;
      f.g = -260 * s;
      f.drag = 2.5f;
      f.life = Rnd(0.22, 0.45);
      f.size = Rnd(1.4, 3.2);
      f.px = e;
      f.col = Ink.H(Pick("#FF7A2A", "#FFB23E", "#FFE27A", "#E5484D"));
    });
  }
  void Steam(int n) {
    for (int i = 0; i < n; i++) {
      V m = OnBody(i % 2 == 0 ? -5 : 5, -9);
      K.At(this, delegate {
        PFx f = K.Fx("dust", m.x, m.y);
        f.vy = -Rnd(50, 90) * s;
        f.vx = Rnd(-14, 14) * s;
        f.drag = 1.5f;
        f.life = 0.6f;
        f.px = e;
      });
    }
  }
  // a small cloud out of his mouth
  void Smoke(int n) {
    V m = OnBody(8, -5);
    int d0 = dir;
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("smoke", m.x, m.y);
        f.vx = d0 * Rnd(20, 60) * s;
        f.vy = -Rnd(10, 40) * s;
        f.life = 0.8f;
        f.px = e;
      }
    });
  }
  // 0 fire, and a whole tub of water, 1 very useful for a candle, 2 and for a marshmallow
  public IEnumerator S_Chili() {
    if (!OnSurf) yield break;
    int way = Way(3);
    yield return RoomFor(way == 0 ? 60 : 36, 46);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, lo = SurfMin() + 2, hi = SurfMax() - 2;
    double t0, nx = 0;
    // something small and red. He turns it round, he smells it
    P.turn = 34;
    yield return 0.3f;
    yield return Fetch(1, "chili");
    if (!OnSurf) yield break;
    Look c = hold[1];
    P.a1 = 1.3f;
    P.f1 = 1.8f;
    P.lx = 0.7f * d;
    P.ly = -0.2f;
    yield return For(1.3, delegate(float k) {
      c.ang = 28 * Sin2(k * 9.4);
      P.lean = 2 * Sin2(k * 9.4);
    });
    c.ang = 0;
    P.lean = 0;
    P.lx = P.ly = 0;
    P.a1 = 1.6f;
    P.f1 = 2.8f;
    for (int i = 0; i < 3; i++) {
      P.q = 0.05f;
      P.lean = 5;
      yield return 0.12f;
      P.q = 0;
      P.lean = 3;
      yield return 0.16f;
    }
    P.lean = 0;
    P.a1 = 1.2f;
    P.f1 = 1.8f;
    P.eyes = "sly";
    SayX("chili.go");
    yield return 1.9f;
    if (!OnSurf) yield break;
    // half of it. He waits. Nothing
    P.eyes = null;
    P.a1 = 1.5f;
    P.f1 = 3;
    P.lean = 5;
    P.mouth = "o";
    yield return 0.16f;
    c.n = 1;
    Bits(2, "#E5484D");
    P.a1 = 0.9f;
    P.f1 = 1.8f;
    P.lean = 0;
    yield return Chew(0.8f);
    if (!OnSurf) yield break;
    P.turn = 10;
    P.ly = -0.8f;
    yield return 0.6f;
    P.lx = 0.8f;
    yield return 0.5f;
    P.lx = -0.8f;
    yield return 0.5f;
    P.lx = P.ly = 0;
    yield return Shrug();
    if (!OnSurf) yield break;
    // then the other half. Ha
    P.turn = 34;
    P.a1 = 1.5f;
    P.f1 = 3;
    P.lean = 5;
    P.mouth = "o";
    yield return 0.16f;
    Empty(1);
    Bits(3, "#E5484D");
    P.a1 = P.f1 = 0;
    P.lean = 0;
    yield return Chew(0.7f);
    yield return Gulp();
    if (!OnSurf) yield break;
    yield return Flex(2);
    P.turn = 14;
    P.eyes = "half";
    SayX("chili.nothing");
    yield return 2.0f;
    if (!OnSurf) yield break;
    // it comes from below
    skin = global::Skin.Of("red");
    skin.to = 0;
    P.eyes = null;
    t0 = Now;
    while (Now - t0 < 2.4) {
      float k = (float)((Now - t0) / 2.4);
      skin.to = 1.1f * k;
      if (k > 0.3f) P.eyes = "big";
      if (k > 0.45f) P.bx = 0.35f * (k - 0.4f) * 2 * Sin2(Now * 60);
      if (k > 0.6f) P.sweat = true;
      P.q = 0.09f * k;
      P.ly = k < 0.3f ? 0.6f * k * 3 : 0;
      if (!OnSurf) yield break;
      yield return null;
    }
    skin.to = 1.1f;
    P.eyes = "strain";
    P.a0 = P.a1 = 1.5f;
    t0 = Now;
    while (Now - t0 < 0.8) {
      P.bx = 0.5f * Sin2(Now * 70);
      if (Now > nx) {
        nx = Now + 0.07;
        Steam(2);
      }
      yield return null;
    }
    P.sweat = false;
    P.bx = 0;
    P.q = 0;
    P.a0 = P.a1 = 0;
    if (!OnSurf) yield break;
    // up and down. That does not help either
    float x0 = X;
    for (int i = 0; i < 3; i++) {
      P.eyes = "big";
      Co go = new Co();
      go.Start(Go(Cl(x0 + (i == 0 ? 14 : i == 1 ? -14 : 0) * d * u, lo, hi), "dash"));
      while (go.Step(Now)) {
        if (Now > nx) {
          nx = Now + 0.06;
          Steam(2);
        }
        if (!OnSurf) yield break;
        yield return null;
      }
    }
    dir = d;
    P.turn = 44;
    bool hot = true;
    Action<Thing> steams = delegate(Thing z) {
      if (!hot || Now < nx) return;
      nx = Now + 0.12;
      Steam(2);
    };
    if (way == 0) {
      // out with it. Twice
      for (int r = 0; r < 2; r++) {
        P.eyes = "strain";
        P.puff = true;
        P.q = 0.12f;
        P.lean = -5;
        P.turn = 50;
        yield return r == 0 ? 0.5f : 0.7f;
        if (!OnSurf) yield break;
        P.puff = false;
        act.prio = 2;
        P.mouth = "o";
        P.eyes = "closed";
        P.lean = -8;
        float T = r == 0 ? 1.7f : 0.8f;
        t0 = Now;
        freeX = false;
        while (Now - t0 < T) {
          float k = (float)(Now - t0) / T;
          for (int i = 0; i < 3; i++) Flame(8, -4.6f, d * Rnd(230, 330) * s, 0);
          VX = X - d * 14 * u < lo || X - d * 14 * u > hi ? 0 : -d * 150 * s * (k < 0.8f ? 1 : (1 - k) * 5);
          P.bx = 0.3f * Sin2(Now * 70);
          P.a0 = P.a1 = 1.4f + 0.5f * Sin2(Now * 30);
          if (!OnSurf) yield break;
          yield return null;
        }
        VX = 0;
        act.prio = 1;
        P.mouth = null;
        P.lean = 0;
        P.bx = 0;
        P.q = 0;
        P.a0 = P.a1 = 0;
        P.eyes = "big";
        Steam(3);
        if (r == 0) {
          yield return 0.3f;
          HandTo(5.4f, -4.6f);
          yield return 0.9f;
          P.on1 = P.front = false;
        } else yield return 0.4f;
        if (!OnSurf) yield break;
      }
      // water. A lot of it
      float tx = X - d * 24 * u;
      if (tx < lo + 12 * u || tx > hi - 12 * u) tx = X + d * 24 * u;
      Thing tub = Put("tub", tx, 1);
      tub.dir = 1;
      tub.q.a = 0.9f;
      tub.onTick = steams;
      yield return Unpack(tub);
      if (!OnSurf || tub.gone) yield break;
      yield return Beside(tub.x, 14, "dash", 0);
      if (!OnSurf || tub.gone) yield break;
      int f0 = dir;
      for (int r = 0; r < 3; r++) {
        P.turn = 60;
        P.hip = 2.2f;
        P.eyes = "closed";
        yield return For(0.18, delegate(float k) {
          P.lean = 46 * k;
          P.bx = 9 * dir * k;
        });
        if (r == 0) Sploosh(tub, 0.8f);
        float w0 = tub.q.a, r0 = skin == null ? 0 : skin.to, q0 = -0.05f * (r + 1);
        t0 = Now;
        nx = 0;
        while (Now - t0 < 0.95) {
          float k = (float)((Now - t0) / 0.95);
          tub.q.a = w0 - 0.28f * k;
          if (skin != null) skin.to = r0 - 0.37f * k;
          P.q = q0 + 0.03f * Sin2(k * 34);
          if (r < 2 && Now > nx) {
            nx = Now + 0.12;
            K.At(this, delegate {
              PFx f = K.Fx("dust", tub.x + Rnd(-6, 6) * u, tub.y - U(10));
              f.vy = -Rnd(40, 80) * s;
              f.drag = 1.5f;
              f.life = 0.7f;
              f.px = e;
            });
          }
          if (!OnSurf || tub.gone) yield break;
          yield return null;
        }
        P.lean = 0;
        P.bx = 0;
        P.hip = 2.8f;
        P.eyes = r < 2 ? "big" : "half";
        P.mouth = "o";
        if (r == 2) {
          hot = false;
          skin = null;
        }
        yield return 0.45f;
        P.mouth = null;
        if (!OnSurf || tub.gone) yield break;
      }
      P.hip = 2.6f;
      P.q = -0.17f;
      yield return 0.6f;
      P.turn = 10;
      yield return Gulp();
      P.q = -0.15f;
      P.eyes = "happy";
      SayX("chili.done");
      yield return 2.0f;
      if (!OnSurf || tub.gone) yield break;
      // one last little flame
      P.eyes = "big";
      P.puff = true;
      yield return 0.5f;
      P.puff = false;
      dir = f0;
      P.turn = 44;
      P.mouth = "o";
      q.v += 6;
      for (int i = 0; i < 7; i++) Flame(8, -5, f0 * Rnd(90, 220) * s, Rnd(-60, 20) * s);
      yield return 0.16f;
      Smoke(4);
      yield return 0.4f;
      P.mouth = null;
      P.q = -0.08f;
      HandTo(5.0f, -4.4f);
      P.turn = 14;
      LookCursor(false);
      P.blush = true;
      yield return 1.2f;
      P.on1 = P.front = false;
      P.lx = P.ly = 0;
      P.blush = false;
      P.eyes = null;
      P.q = 0;
      P.hip = 3;
      yield return 0.3f;
      if (!OnSurf || tub.gone) yield break;
      tub.onTick = null;
      yield return Beside(tub.x, 16, "walk", 0);
      if (!OnSurf || tub.gone) yield break;
      yield return Pack(tub);
    } else if (way == 1) {
      // well, since it is there anyway: a candle
      P.puff = true;
      P.eyes = "strain";
      yield return 0.5f;
      Thing cd = Put("candle", X + d * 22 * u, 0);
      cd.dir = d;
      cd.onTick = steams;
      yield return Unpack(cd);
      if (!OnSurf || cd.gone) yield break;
      P.puff = true;
      P.a0 = P.a1 = 0;
      yield return Beside(cd.x, 15, "sneak", 0);
      if (!OnSurf || cd.gone) yield break;
      d = dir;
      P.turn = 50;
      P.eyes = "half";
      P.q = 0.1f;
      P.lean = 6;
      yield return 0.5f;
      P.puff = false;
      P.mouth = "o";
      P.lean = 9;
      P.hip = 2.6f;
      t0 = Now;
      while (Now - t0 < 0.5) {
        Flame(8, -3.0f, d * 120 * s, 40 * s);
        skin.to = 1.1f - (float)(Now - t0) * 2.2f;
        if (!OnSurf || cd.gone) yield break;
        yield return null;
      }
      skin = null;
      hot = false;
      cd.onTick = null;
      cd.q.a = 1;
      Ding(cd.x, fl - U(9), "#FFE27A");
      P.mouth = null;
      P.q = 0;
      P.lean = 0;
      P.hip = 3;
      P.eyes = "star";
      yield return 0.8f;
      P.eyes = "happy";
      SayX("chili.candle");
      yield return 2.0f;
      if (!OnSurf || cd.gone) yield break;
      // he sits down in front of it. Very cozy
      P.eyes = null;
      yield return SitDown(false);
      P.turn = 40;
      if (!OnSurf || cd.gone) yield break;
      P.eyes = "half";
      yield return For(1.2, delegate(float k) { P.lean = 2 * Sin2(k * 6.28); });
      P.eyes = "closed";
      yield return For(2.6, delegate(float k) {
        P.lean = 3 * Sin2(k * 9.4);
        P.q = 0.02f * Sin2(k * 9.4);
      });
      P.lean = 0;
      P.q = 0;
      if (!OnSurf || cd.gone) yield break;
      // one more little burp
      P.eyes = "big";
      P.puff = true;
      q.v += 7;
      yield return 0.6f;
      P.puff = false;
      P.mouth = "o";
      for (int i = 0; i < 26; i++) Flame(8, -4, d * Rnd(120, 420) * s, Rnd(-60, 60) * s);
      yield return 0.12f;
      Bits(cd.x, fl - U(5), 6, "#F7EBCF", "#D9C39A");
      Poof(cd.x, fl, 10);
      float wx = cd.x;
      cd.End();
      stuff.Remove(cd);
      Thing dot = Put("wax", wx, 0);
      P.mouth = null;
      P.sit = 0;
      skin = global::Skin.Of("soot");
      skin.from = 0.32f;
      VX = -d * 60 * s;
      yield return 1.1f;
      if (!OnSurf) yield break;
      yield return SootOff();
      if (!OnSurf || dot.gone) yield break;
      // that was the candle
      dir = d;
      P.turn = 44;
      P.ly = 0.8f;
      P.eyes = "half";
      yield return 0.9f;
      P.ly = 0;
      yield return Shrug();
      if (!OnSurf || dot.gone) yield break;
      P.eyes = null;
      yield return Beside(dot.x, 12, "walk", 0);
      if (!OnSurf || dot.gone) yield break;
      yield return Grab(dot, 4);
      yield return Stow(1);
    } else {
      // well, since it is there anyway: a marshmallow
      P.puff = true;
      P.eyes = "strain";
      yield return 0.6f;
      P.puff = false;
      yield return Fetch(1, "mallow");
      if (!OnSurf) yield break;
      Look m = hold[1];
      dir = d;
      P.turn = 46;
      P.a1 = 1.3f;
      P.f1 = 1.7f;
      for (int r = 0; r < 2; r++) {
        // very carefully, and always turning it
        P.eyes = "half";
        P.mouth = "o";
        P.lean = 5;
        float b0 = m.a;
        t0 = Now;
        nx = 0;
        while (Now - t0 < 1.3) {
          float k = (float)((Now - t0) / 1.3);
          if (Now > nx) {
            nx = Now + 0.03;
            Flame(8, -4.2f, d * Rnd(120, 190) * s, 10 * s);
          }
          m.a = b0 + 0.31f * k;
          m.ang = 5 * Sin2(k * 12);
          skin.to = 1.1f - 0.2f * (r + k);
          if (!OnSurf) yield break;
          yield return null;
        }
        P.mouth = null;
        P.lean = 0;
        m.ang = 0;
        P.eyes = null;
        P.lx = 0.8f * d;
        yield return 0.8f;
        P.lx = 0;
        if (!OnSurf) yield break;
      }
      P.eyes = "star";
      q.v += 4;
      yield return 0.8f;
      for (int i = 0; i < 2; i++) {
        yield return For(0.2, delegate(float k) {
          m.ang = -115 * k;
          P.a1 = 1.3f + 0.5f * k;
        });
        P.mouth = "o";
        yield return 0.12f;
        m.n = i + 1;
        Bits(2, "#EDB25A");
        P.eyes = "closed";
        yield return For(0.16, delegate(float k) {
          m.ang = -115 * (1 - k);
          P.a1 = 1.8f - 0.5f * k;
        });
        yield return Chew(0.9f);
        P.eyes = "happy";
        yield return 0.2f;
        if (!OnSurf) yield break;
      }
      SayX("chili.mallow");
      yield return 2.0f;
      if (!OnSurf) yield break;
      // another one. He breathes in, and then he has to hiccup
      yield return Stow(1);
      yield return Fetch(1, "mallow");
      if (!OnSurf) yield break;
      m = hold[1];
      P.turn = 46;
      P.a1 = 1.3f;
      P.f1 = 1.7f;
      P.eyes = "half";
      P.q = 0.06f;
      P.lean = -3;
      yield return 0.6f;
      P.eyes = "big";
      P.puff = true;
      yield return 0.35f;
      P.puff = false;
      P.mouth = "o";
      q.v += 9;
      for (int i = 0; i < 24; i++) Flame(8, -4.2f, d * Rnd(120, 380) * s, Rnd(-50, 50) * s);
      m.a = 1;
      if (skin != null) skin.to = 0.5f;
      yield return 0.2f;
      V mv = Hand(1);
      K.At(this, delegate {
        for (int i = 0; i < 5; i++) {
          PFx f = K.Fx("smoke", mv.x + d * Rnd(6, 10) * u, mv.y - 3 * u);
          f.vy = -Rnd(20, 50) * s;
          f.life = 1;
          f.px = e;
        }
      });
      P.mouth = null;
      P.q = 0;
      P.lean = 0;
      yield return 0.9f;
      if (!OnSurf) yield break;
      // black. He looks at it, he looks around, and eats it all the same
      P.eyes = null;
      P.lx = 0.8f * d;
      yield return 0.6f;
      P.turn = 12;
      LookCursor(false);
      yield return 0.9f;
      P.lx = P.ly = 0;
      P.turn = 46;
      P.eyes = "half";
      yield return For(0.2, delegate(float k) {
        m.ang = -115 * k;
        P.a1 = 1.3f + 0.5f * k;
      });
      P.mouth = "o";
      yield return 0.12f;
      m.n = 2;
      Bits(5, "#2B2B33");
      yield return For(0.16, delegate(float k) {
        m.ang = -115 * (1 - k);
        P.a1 = 1.8f - 0.5f * k;
      });
      yield return Chew(1.5f);
      Smoke(3);
      yield return Nod(2);
      if (!OnSurf) yield break;
      hot = false;
      yield return For(1.2, delegate(float k) { if (skin != null) skin.to = 0.5f * (1 - k); });
      skin = null;
      yield return Stow(1);
    }
    if (!OnSurf) yield break;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    P.puff = false;
    yield return 0.2f;
  }

  // ================= soda =================
  // the empty can goes into the bin: once at the rim, then over his shoulder without looking
  IEnumerator IntoBin(string say) {
    float fl = Y, lo = SurfMin() + 2, hi = SurfMax() - 2;
    int g = X + 56 * u < hi ? 1 : X - 56 * u > lo ? -1 : X < (lo + hi) / 2 ? 1 : -1;
    Look had = hold[1];
    string n = Has(1);
    if (n == null) yield break;
    int nn = had.n;
    Empty(1);
    P.a1 = P.f1 = 0;
    Thing bn = Put("bin", X + g * 22 * u, 2);
    bn.dir = 1;
    yield return Unpack(bn);
    if (!OnSurf || bn.gone) yield break;
    yield return Go(Cl(bn.x - g * 36 * u, lo, hi), "walk");
    if (!OnSurf || bn.gone) yield break;
    dir = g;
    P.turn = 44;
    yield return Fetch(1, n);
    hold[1].n = nn;
    if (!OnSurf || bn.gone) yield break;
    P.eyes = "wink";
    P.a1 = 1.7f;
    P.f1 = 1.8f;
    yield return For(1.2, delegate(float k) {
      P.a1 = 1.7f + 0.25f * Sin2(k * 15);
      P.lean = -2 + 3 * Sin2(k * 15);
    });
    P.eyes = null;
    P.a1 = 0.7f;
    P.lean = -8;
    yield return 0.16f;
    P.a1 = 2.1f;
    P.lean = 9;
    float rim = fl - U(12.8f);
    Thing c = Toss(1, 0, 0, 0, 0);
    if (c == null) yield break;
    yield return Lob(c, bn.x - g * U(6.4f), rim, 13 * u, 420 * g);
    P.a1 = 0;
    P.lean = 0;
    if (!OnSurf || c.gone || bn.gone) yield break;
    // so close
    Ding(c.x, rim, "#FFFFFF");
    c.sinks = false;
    c.walls = true;
    c.Throw(-g * 75 * s, -190 * s, -g * 300);
    P.eyes = "big";
    double t0 = Now;
    for (; Now - t0 < 0.5; ) {
      bn.tilt = g * 4 * Sin2((Now - t0) * 25) * (1 - (float)(Now - t0) * 2);
      LookAt(c.x, c.y, false);
      yield return null;
    }
    bn.tilt = 0;
    while (!c.rest && Now - t0 < 1.6) {
      LookAt(c.x, c.y, false);
      yield return null;
    }
    P.lx = P.ly = 0;
    P.eyes = "half";
    yield return 0.7f;
    if (!OnSurf || c.gone || bn.gone) yield break;
    P.eyes = null;
    P.turn = 14;
    P.lx = -1;
    yield return 0.35f;
    P.lx = 1;
    yield return 0.35f;
    P.lx = 0;
    yield return Beside(c.x, 10, "walk", 0);
    if (!OnSurf || c.gone || bn.gone) yield break;
    yield return Grab(c);
    if (!OnSurf || bn.gone) yield break;
    yield return Go(Cl(bn.x - g * 26 * u, lo, hi), "walk");
    if (!OnSurf || bn.gone) yield break;
    dir = -g;
    P.turn = 44;
    P.eyes = "half";
    P.a1 = 1.2f;
    P.f1 = 1.8f;
    yield return 0.7f;
    P.lx = 0.8f * g;
    yield return 0.4f;
    P.lx = 0;
    P.eyes = "closed";
    P.a1 = 0.5f;
    P.lean = 6;
    yield return 0.18f;
    P.a1 = 2.5f;
    P.lean = -6;
    c = Toss(1, 0, 0, 0, 0);
    if (c == null) yield break;
    yield return Lob(c, bn.x, fl - U(6), 15 * u, 520 * g);
    P.a1 = P.f1 = 0;
    P.lean = 0;
    P.lx = P.ly = 0;
    c.End();
    stuff.Remove(c);
    Ding(bn.x, fl - U(14), "#FFE27A");
    if (!OnSurf || bn.gone) yield break;
    // he does not even look round
    t0 = Now;
    while (Now - t0 < 0.5) {
      bn.tilt = g * 5 * Sin2((Now - t0) * 25) * (1 - (float)(Now - t0) * 2);
      yield return null;
    }
    bn.tilt = 0;
    P.eyes = "half";
    if (say != null) SayX(say);
    yield return 1.9f;
    if (!OnSurf || bn.gone) yield break;
    P.eyes = null;
    yield return Pack(bn);
  }
  // 0 the jet takes him along, 1 nothing. So he looks into it, 2 in one go, and then the burp
  public IEnumerator S_Soda() {
    if (!OnSurf) yield break;
    int way = Way(3);
    IntPtr on = winH;
    yield return RoomFor(36, 36);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, lo0 = SurfMin() + 2, hi0 = SurfMax() - 2;
    double t0;
    // so thirsty
    P.turn = 14;
    P.eyes = "half";
    P.mouth = "o";
    for (int i = 0; i < 4; i++) {
      P.q = 0.05f;
      P.lean = -2;
      yield return 0.2f;
      P.q = -0.03f;
      P.lean = 2;
      yield return 0.2f;
    }
    P.mouth = null;
    P.q = 0;
    P.lean = 0;
    yield return Gulp();
    SayX("soda.idea");
    yield return 1.9f;
    if (!OnSurf) yield break;
    P.turn = 24;
    yield return Fetch(1, "soda");
    if (!OnSurf) yield break;
    Look c = hold[1];
    P.eyes = "star";
    P.a1 = 1.1f;
    P.f1 = 1.8f;
    yield return 0.6f;
    // nice and cold, first of all against his forehead
    P.a1 = 1.9f;
    P.f1 = 3;
    P.eyes = "closed";
    P.lean = 3;
    yield return For(1.4, delegate(float k) { P.bx = 0.3f * Sin2(k * 9); });
    P.bx = 0;
    P.lean = 0;
    P.a1 = 1.1f;
    P.f1 = 1.8f;
    P.eyes = null;
    yield return 0.4f;
    if (!OnSurf) yield break;
    if (way != 2) {
      // a little shaking is good for it. A lot is better
      P.eyes = "sly";
      SayX("soda.shake");
      yield return 1.6f;
      float[] len = way == 0 ? new float[] { 0.9f, 1.0f, 1.4f } : new float[] { 0.8f, 1.0f, 0.9f };
      float sum = 0, all = 0;
      foreach (float a in len) all += a;
      for (int i = 0; i < len.Length; i++) {
        t0 = Now;
        while (Now - t0 < len[i]) {
          float e = (float)(Now - t0), sh = Sin2(e * (30 + 6 * i));
          sum += K.dtNow;
          c.a = Cl(sum / all, 0, 1);
          if (i == 0) {
            P.a1 = 1.4f + 0.7f * sh;
            P.eyes = "happy";
          } else if (i == 1) {
            P.turn = 24 + 20 * Sin2(e * 9);
            P.a1 = 1.7f + 0.7f * sh;
            P.a0 = 1.7f + 0.7f * sh;
            P.hip = 2.6f + 0.5f * Math.Abs(Sin2(e * 15));
            P.eyes = "sly";
          } else {
            P.turn = 360 * Ease(e / len[i]) + 24;
            yaw.Snap(P.turn * dir);
            P.a0 = P.a1 = 2.3f + 0.3f * sh;
            P.bx = 1.0f * Sin2(e * 18);
            P.eyes = "strain";
          }
          c.ang = 9 * sh;
          if (!OnSurf) yield break;
          yield return null;
        }
        P.turn = 24;
        yaw.Snap(24 * dir);
        yield return 0.18f;
      }
      P.bx = 0;
      P.hip = 3;
      P.a0 = 0;
      c.ang = 0;
      P.a1 = 1.1f;
      P.f1 = 2.2f;
      P.eyes = null;
      yield return 0.6f;
      if (!OnSurf) yield break;
      // the ring does not want to. Now it does
      P.a0 = 1.1f;
      P.f0 = 2.4f;
      P.eyes = "strain";
      for (int i = 0; i < 2; i++) {
        P.f0 = 2.8f;
        q.v += 1;
        yield return 0.12f;
        P.f0 = 2.3f;
        yield return 0.16f;
      }
      P.eyes = null;
      yield return 0.3f;
      P.f0 = 3.0f;
      yield return 0.1f;
      c.n = 1;
      q.v += 2;
      Ding(Hand(1), "#FFFFFF");
      P.f0 = 2.0f;
    }
    if (way == 0) {
      // he only wanted a sip
      act.prio = 2;
      P.eyes = "big";
      P.a0 = P.a1 = 1.1f;
      P.f0 = P.f1 = 3;
      c.ang = 78;
      P.turn = 50;
      float v = 0;
      double nx = 0;
      int go = -d;
      float lo = lo0 + 6 * u, hi = hi0 - 6 * u;
      int hits = 0;
      float level = 1;
      Action spray = delegate {
        if (Now < nx) return;
        nx = Now + 0.016;
        V h = Hand(1);
        double an = rot.x * Math.PI / 180;
        float cx = (float)Math.Cos(an) * dir, cy = (float)Math.Sin(an) * dir;
        K.At(this, delegate {
          for (int i = 0; i < 2; i++) {
            PFx f = K.Fx("crumb", h.x + cx * 3 * u, h.y + cy * 3 * u);
            float w = Rnd(200, 380) * (0.35f + 0.65f * level) * s;
            f.vx = cx * w;
            f.vy = cy * w + Rnd(-70, 30) * s;
            f.g = 500 * s;
            f.life = Rnd(0.35, 0.6);
            f.size = Rnd(1, 2.6);
            f.px = e;
            f.col = Ink.H(Pick("#A8642E", "#C98A4A", "#FFF4D6"));
          }
        });
      };
      t0 = Now;
      while (Now - t0 < 2.6) {
        float k = (float)((Now - t0) / 2.6), dt = K.dtNow;
        dir = -go;
        P.turn = 50;
        v += (340 * s * (0.4f + 0.6f * k) - v) * Math.Min(1, dt * 4);
        VX = go * v;
        level = 1 - 0.55f * k;
        c.a = level;
        P.lean = -14;
        P.bx = 0.3f * Sin2(Now * 60);
        P.a1 = 1.1f + 0.25f * Sin2(Now * 45);
        if (X < lo && go < 0 || X > hi && go > 0) {
          go = -go;
          v *= 0.7f;
          hits++;
          q.v -= 6;
          Stars(4);
          Poof(X, fl, 5);
          if (hits > 3) break;
        }
        spray();
        if (!OnSurf) yield break;
        yield return null;
      }
      // once round in the air. Nobody planned that
      if (X + go * 34 * u > hi || X + go * 34 * u < lo) {
        go = -go;
        q.v -= 4;
      }
      VX = 0;
      dir = -go;
      Lift();
      float cx0 = X, cy0 = Y - 14 * u;
      int g = go;
      tumble = true;
      av = 0;
      t0 = Now;
      while (Now - t0 < 1.05) {
        float k = (float)((Now - t0) / 1.05), an = k * 6.2832f;
        X = cx0 + g * (14 * Sin2(an) + 18 * k) * u;
        Y = cy0 + 14 * u * Sin2(an + 1.5708f);
        rot.x = -g * 360 * k;
        av = 0;
        level = 0.45f - 0.35f * k;
        c.a = level;
        P.lean = 0;
        P.bx = 0;
        spray();
        if (surf != "wall") {
          tumble = false;
          yield break;
        }
        yield return null;
      }
      tumble = false;
      rot.x = 0;
      if (!Down1(on, 8)) yield break;
      act.prio = 2;
      t0 = Now;
      while (Now - t0 < 0.6) {
        float k = (float)((Now - t0) / 0.6);
        VX = X + g * 6 * u > hi || X + g * 6 * u < lo ? 0 : g * 170 * (1 - k) * s;
        level = 0.1f * (1 - k);
        P.lean = -10 * (1 - k);
        if (k < 0.7f) spray();
        if (!OnSurf) yield break;
        yield return null;
      }
      VX = 0;
      act.prio = 1;
      P.lean = 0;
      P.bx = 0;
      c.a = 0;
      c.ang = 0;
      P.a0 = 0;
      P.a1 = 1.1f;
      P.f1 = 2;
      P.f0 = 0;
      P.eyes = "swirl";
      P.dizzy = true;
      yield return For(1.3, delegate(float k) { P.lean = 7 * Sin2(k * 9) * (1 - k); });
      P.dizzy = false;
      P.lean = 0;
      P.eyes = null;
      P.turn = 20;
      yield return 0.4f;
      if (!OnSurf) yield break;
      // and what is left of it?
      P.a1 = 2.2f;
      P.f1 = 2;
      yield return For(0.25, delegate(float k) { c.ang = 150 * k; });
      P.mouth = "o";
      P.ly = -0.8f;
      yield return 0.7f;
      for (int i = 0; i < 2; i++) {
        P.a1 = 2.35f;
        yield return 0.1f;
        P.a1 = 2.15f;
        yield return 0.12f;
      }
      V dr = Hand(1);
      K.At(this, delegate {
        PFx f = K.Fx("crumb", dr.x, dr.y + 2 * u);
        f.vy = 20 * s;
        f.g = 500 * s;
        f.life = 0.4f;
        f.size = 1.6f;
        f.px = e;
        f.col = Ink.H("#C98A4A");
      });
      yield return 0.45f;
      P.mouth = null;
      P.ly = 0;
      q.v -= 2;
      yield return Chew(0.4f);
      P.eyes = "happy";
      c.ang = 0;
      P.a1 = 1.1f;
      SayX("soda.sip");
      yield return 1.9f;
      if (!OnSurf) yield break;
    } else if (way == 1) {
      P.a0 = 0;
      P.f0 = 0;
      P.eyes = null;
      yield return 1.0f;
      P.a1 = 1.3f;
      yield return 0.3f;
      for (int i = 0; i < 3; i++) {
        c.ang = i % 2 == 0 ? 20 : 0;
        yield return 0.16f;
      }
      c.ang = 0;
      yield return 0.3f;
      P.lx = 0.9f * d;
      P.ly = 0.6f;
      P.lean = 9;
      P.a1 = 1.5f;
      P.f1 = 1.4f;
      P.eyes = "half";
      yield return 1.0f;
      P.eyes = "wink";
      P.lean = 12;
      yield return 0.6f;
      P.eyes = "big";
      P.turn = 6;
      yield return 0.5f;
      if (!OnSurf) yield break;
      // now
      P.eyes = "closed";
      K.At(this, delegate {
        V h = Hand(1);
        for (int i = 0; i < 26; i++) {
          PFx f = K.Fx("crumb", h.x, h.y - 3 * u);
          f.vx = Rnd(-90, 90) * s;
          f.vy = -Rnd(120, 360) * s;
          f.g = 640 * s;
          f.life = Rnd(0.5, 0.9);
          f.size = Rnd(1, 2.6);
          f.floor = fl;
          f.col = Ink.H(i % 3 == 0 ? "#C98A4A" : "#FFF7E4");
        }
      });
      q.v -= 9;
      hip.v -= 20;
      c.a = 0;
      Thing foam = Air("foam", X, Y, 12);
      foam.shadow = 0;
      foam.keep = 0.2f;
      foam.onTick = delegate(Thing z) {
        V m = OnBody(0, -3.4f);
        z.x = m.x;
        z.y = m.y + U(3.4f);
        z.dir = 1;
        z.Facing(90 + YawDeg);
      };
      P.lean = 0;
      P.lx = P.ly = 0;
      P.turn = 0;
      P.a1 = 0.4f;
      P.f1 = 0;
      Thing can = Toss(1, dir * 60 * s, -60 * s, 300 * dir, 2);
      if (can == null) yield break;
      yield return 1.1f;
      P.eyes = null;
      yield return 0.5f;
      P.lx = -1;
      yield return 0.35f;
      P.lx = 1;
      yield return 0.35f;
      P.lx = 0;
      P.ly = 0.9f;
      yield return 0.8f;
      P.ly = 0;
      if (!OnSurf || foam.gone) yield break;
      // it suits him. He strokes it, he looks very wise
      P.eyes = "half";
      for (int i = 0; i < 3; i++) {
        HandTo(2.0f, -3.6f);
        yield return 0.16f;
        HandTo(2.6f, -1.6f);
        yield return 0.22f;
      }
      P.on1 = P.front = false;
      P.a0 = P.a1 = 0.5f;
      P.q = -0.06f;
      SayX("soda.ho");
      for (int i = 0; i < 4; i++) {
        q.v -= 4;
        P.lean = -5;
        yield return 0.15f;
        q.v += 4;
        P.lean = 0;
        yield return 0.25f;
      }
      yield return 0.5f;
      if (!OnSurf || foam.gone) yield break;
      P.q = 0;
      P.a0 = P.a1 = 0;
      P.turn = 40;
      yield return 0.7f;
      P.turn = -40;
      yield return 0.7f;
      P.turn = 0;
      yield return 0.4f;
      // and it tastes good
      P.eyes = "closed";
      float g0 = 1;
      for (int i = 0; i < 3; i++) {
        P.mouth = "o";
        yield return 0.12f;
        g0 -= 0.2f;
        foam.q.grow = g0;
        Bits(2, "#FFF7E4");
        yield return Chew(0.45f);
        if (!OnSurf || foam.gone) yield break;
      }
      foam.End();
      stuff.Remove(foam);
      yield return Wipe();
      P.eyes = "happy";
      yield return 0.6f;
      if (!OnSurf || can.gone) yield break;
      P.eyes = null;
      yield return Beside(can.x, 10, "walk", 0);
      if (!OnSurf || can.gone) yield break;
      can.tilt = 0;
      yield return Grab(can);
      if (!OnSurf) yield break;
    } else {
      // in one go. All of it
      yield return 0.2f;
      P.a0 = 1.1f;
      P.f0 = 2.4f;
      yield return 0.2f;
      c.n = 1;
      Ding(Hand(1), "#FFFFFF");
      P.a0 = P.f0 = 0;
      yield return 0.4f;
      P.a1 = 1.9f;
      P.f1 = 2.4f;
      P.eyes = "closed";
      P.mouth = "o";
      P.lean = -9;
      t0 = Now;
      while (Now - t0 < 2.8) {
        float k = (float)((Now - t0) / 2.8);
        c.ang = 120 * Math.Min(1, k * 3.2f);
        P.q = -0.02f - 0.13f * k + 0.025f * Sin2(k * 80);
        if (!OnSurf) yield break;
        yield return null;
      }
      P.mouth = null;
      P.lean = 0;
      c.ang = 0;
      P.a1 = 1.1f;
      yield return 0.3f;
      P.eyes = "happy";
      P.q = -0.13f;
      P.a1 = 1.8f;
      yield return 0.4f;
      P.a1 = 1.0f;
      yield return 0.8f;
      P.turn = 10;
      P.eyes = null;
      yield return 0.8f;
      if (!OnSurf) yield break;
      // something moves in there. Hic
      for (int i = 0; i < 3; i++) {
        P.eyes = "big";
        P.mouth = "o";
        q.v += 6 + 2 * i;
        Hop(4 + 2 * i);
        V m = OnBody(6, -5);
        K.At(this, delegate {
          for (int j = 0; j < 2; j++) {
            PFx f = K.Fx("bubble", m.x, m.y);
            f.vx = d * Rnd(20, 70) * s;
            f.vy = -Rnd(20, 60) * s;
            f.life = Rnd(0.7, 1.1);
            f.drag = 1;
          }
        });
        while (surf == "air") yield return null;
        P.mouth = null;
        if (!OnSurf) yield break;
        yield return 0.2f;
        P.eyes = null;
        P.ly = i == 1 ? 0.8f : 0;
        yield return 0.7f - 0.15f * i;
        P.ly = 0;
      }
      // here it comes
      P.eyes = "strain";
      P.q = -0.2f;
      P.hip = 2;
      t0 = Now;
      while (Now - t0 < 1.0) {
        P.bx = 0.5f * Sin2(Now * 75);
        P.a0 = 0.8f;
        yield return null;
      }
      P.bx = 0;
      if (!OnSurf) yield break;
      act.prio = 2;
      dir = d;
      P.turn = 50;
      P.q = 0.16f;
      P.hip = 3;
      P.mouth = "o";
      P.eyes = "closed";
      P.lean = 12;
      SayX("soda.burp");
      t0 = Now;
      double nx = 0;
      while (Now - t0 < 1.3) {
        if (Now > nx) {
          nx = Now + 0.11;
          V m = OnBody(9, -5);
          int d0 = d;
          K.At(this, delegate {
            PFx f = K.Fx("ring", m.x, m.y);
            f.vx = d0 * 330 * s;
            f.life = 0.55f;
            f.size = 1.7f;
            f.col = Ink.H("#FFFFFF");
            for (int i = 0; i < 2; i++) {
              PFx g = K.Fx("bubble", m.x, m.y);
              g.vx = d0 * Rnd(80, 220) * s;
              g.vy = Rnd(-60, 20) * s;
              g.life = Rnd(0.6, 1.1);
              g.drag = 1;
            }
          });
        }
        VX = X - d * 5 * u < lo0 || X - d * 5 * u > hi0 ? 0 : -d * 110 * s;
        P.bx = 0.4f * Sin2(Now * 60);
        P.q = 0.14f;
        if (!OnSurf) yield break;
        yield return null;
      }
      VX = 0;
      act.prio = 1;
      P.mouth = null;
      P.lean = 0;
      P.bx = 0;
      P.q = 0;
      P.a0 = 0;
      P.eyes = "big";
      yield return 0.8f;
      if (!OnSurf) yield break;
      P.turn = 4;
      P.a0 = 0;
      P.lx = -0.8f;
      yield return 0.35f;
      P.lx = 0.8f;
      yield return 0.35f;
      LookCursor(false);
      P.blush = true;
      yield return 0.5f;
      SayX("soda.sorry");
      yield return 1.9f;
      P.lx = P.ly = 0;
      P.eyes = "happy";
      yield return 0.5f;
      P.blush = false;
      P.eyes = null;
      if (!OnSurf) yield break;
    }
    yield return IntoBin("soda.hit");
    if (!OnSurf) yield break;
    P.eyes = null;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    yield return 0.1f;
  }
}
