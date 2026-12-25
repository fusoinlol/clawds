// Clawd the desktop pet: stories he plays alone, third batch, second part: the unicycle and karate.
// How they are made: see clawd_pet_solo1.cs. What he says: clawd_pet_words_play3.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= the unicycle =================
  // sits on it: the wheel stands at x, leaning a degrees
  void OnWheel(Thing w, float a) {
    w.tilt = a;
    V v = w.Feet(this, 0, -12.6f, 0);
    X = v.x;
    Y = v.y;
    P.lean = a * dir * 0.85f;
    P.tuck = 0.45f + 0.3f * Sin2(w.q.a * 0.01745f);
  }
  void Roll1(Thing w, float v) {
    w.x += v * K.dtNow;
    w.q.a += v / U(4.9f) * 57.3f * K.dtNow;
  }
  // it falls over: the wheel stays where it is, the seat comes down. d: to the right or to the left
  const float HUB = 5.2f, LIES = 113;
  IEnumerator FallsOver(Thing w, int d) {
    if (w.gone) yield break;
    if (w.py == 0) {
      w.x += U(HUB) * Sin2(w.tilt * 0.01745f);
      w.py = -HUB;
    }
    float a0 = w.tilt, gone = 0;
    yield return For(0.55, delegate(float k) {
      w.tilt = Lerp(a0, LIES * d, k * k);
      float to = -d * 2 * u * k * k;
      w.x += to - gone;
      gone = to;
    });
    Poof(w.x + d * 9 * u, w.y, 4);
    yield return For(0.26, delegate(float k) { w.tilt = LIES * d - 9 * d * Sin2(k * 3.14159); });
    w.tilt = LIES * d;
  }
  // and he picks it up again
  IEnumerator StandsUp(Thing w) {
    if (!OnSurf || w.gone) yield break;
    yield return Beside(w.x, 13, "walk", 0);
    if (!OnSurf || w.gone) yield break;
    float a0 = w.tilt;
    P.a1 = 0.3f;
    P.f1 = 3;
    P.lean = 10;
    P.hip = 2.2f;
    P.ly = 0.6f;
    yield return 0.3f;
    q.v -= 2;
    yield return For(0.45, delegate(float k) {
      float e = Ease(k);
      w.tilt = a0 * (1 - e);
      P.a1 = 0.3f + 1.4f * e;
      P.f1 = 3 - e;
      P.lean = 10 - 10 * e;
      P.hip = 2.2f + 0.8f * e;
    });
    w.tilt = 0;
    w.py = 0;
    P.ly = 0;
  }
  IEnumerator Mount(Thing w) {
    act.prio = 2;
    yield return HopTo(delegate { return w.Feet(this, 0, -12.6f, 0); }, 5, 0.42f);
    if (surf != "wall") yield break;
    P.turn = 44;
    q.v -= 4;
  }
  // 0 wobbles until he has it, and then he can do anything, 1 it only goes backwards, 2 the wheel goes on alone
  public IEnumerator S_Unicycle() {
    if (!OnSurf) yield break;
    int way = Way(3);
    IntPtr on = winH;
    yield return RoomFor(50, 80);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, lo = SurfMin() + 14 * u, hi = SurfMax() - 14 * u;
    double t0;
    Thing w = Put("unicycle", X + d * 22 * u, 0);
    w.py = 0;
    w.dir = 1;
    w.keep = 0.3f;
    yield return Unpack(w);
    if (!OnSurf || w.gone) yield break;
    // only one wheel. It stands there for a moment, and then it lies there
    yield return 0.4f;
    P.eyes = "star";
    yield return 0.5f;
    yield return FallsOver(w, dir);
    P.eyes = "big";
    q.v += 4;
    yield return 0.7f;
    P.eyes = null;
    if (!OnSurf) yield break;
    yield return StandsUp(w);
    if (!OnSurf || w.gone) yield break;
    yield return 0.5f;
    P.a1 = P.f1 = 0;
    P.eyes = "happy";
    yield return 0.4f;
    // the other way, that means towards him
    Co fall = new Co();
    fall.Start(FallsOver(w, -dir));
    yield return StepBack(9, 0.3f);
    P.eyes = "big";
    P.a0 = P.a1 = 1.5f;
    while (fall.Step(Now)) yield return null;
    P.a0 = P.a1 = 0;
    if (!OnSurf || w.gone) yield break;
    yield return 0.5f;
    P.eyes = "half";
    P.turn = 14;
    LookCursor(false);
    yield return 0.8f;
    P.lx = P.ly = 0;
    P.eyes = "sly";
    SayX("uni.idea");
    yield return 1.9f;
    P.eyes = null;
    if (!OnSurf || w.gone) yield break;
    // up he goes. For a moment he sits there
    yield return StandsUp(w);
    if (!OnSurf || w.gone) yield break;
    d = dir;
    yield return 0.3f;
    yield return Mount(w);
    if (surf != "wall") yield break;
    dir = d;
    P.eyes = "happy";
    yield return For(0.8, delegate(float k) {
      OnWheel(w, 3 * Sin2(k * 9));
      P.a0 = P.a1 = 1.4f;
    });
    if (surf != "wall") yield break;
    float rv = 0;
    P.eyes = "big";
    yield return For(0.42, delegate(float k) {
      rv = d * 170 * s * k;
      Roll1(w, rv);
      w.tilt = 0;
      OnWheel(w, -d * 40 * k * k);
      P.a0 = P.a1 = 2;
      flail = 1;
    });
    if (surf != "wall") yield break;
    w.tilt = 0;
    w.x -= d * U(8) * 0.6f;
    act.prio = 1;
    Drop0(-d * 40 * s, -40 * s);
    P.a0 = P.a1 = 2.2f;
    while (surf == "air") {
      Roll1(w, rv);
      yield return null;
    }
    if (!OnSurf) yield break;
    P.a0 = P.a1 = 0;
    P.sit = 1;
    P.lean = 0;
    P.eyes = "x";
    q.v -= 10;
    Poof(X, fl, 7);
    t0 = Now;
    float stop = Cl(w.x + d * 34 * u, lo, hi) - driftX;
    while (Now - t0 < 1.4) {
      float left = (stop + driftX - w.x) * d;
      if (left > 0) Roll1(w, d * Math.Min(170 * s, left * 3));
      yield return null;
    }
    P.eyes = "half";
    P.lx = d * dir;
    yield return FallsOver(w, d);
    yield return 0.7f;
    P.lx = 0;
    P.turn = 14;
    SayX("uni.oops");
    yield return 1.9f;
    if (!OnSurf || w.gone) yield break;
    yield return StandUp();
    yield return 0.2f;
    // a hat for what is coming. Tock, tock: that will hold
    yield return HatDown();
    if (!OnSurf) yield break;
    P.turn = 24;
    yield return Fetch(1, "hat:hardhat");
    P.a1 = 1.4f;
    yield return 0.4f;
    P.a1 = 2.4f;
    yield return 0.18f;
    Empty(1);
    costume = "hardhat";
    q.v -= 3;
    P.a1 = 1.6f;
    yield return 0.3f;
    for (int i = 0; i < 2; i++) {
      P.a1 = 2.4f;
      P.f1 = 1;
      q.v -= 2;
      Ding(Head.x, Head.y - 2 * u, "#FFFFFF");
      yield return 0.12f;
      P.a1 = 1.8f;
      yield return 0.16f;
    }
    P.a1 = P.f1 = 0;
    P.eyes = "half";
    yield return Nod(1);
    P.eyes = null;
    if (!OnSurf || w.gone) yield break;
    yield return StandsUp(w);
    if (!OnSurf || w.gone) yield break;
    d = dir;
    P.eyes = "strain";
    yield return 0.5f;
    yield return Mount(w);
    if (surf != "wall") yield break;
    dir = d;
    P.eyes = null;
    if (way != 1) {
      // left, right, left. Nearly. Got it
      float x0 = w.x, a = 0;
      t0 = Now;
      P.eyes = "big";
      float len = way == 0 ? 4.6f : 2.6f;
      while (Now - t0 < len) {
        float e = (float)(Now - t0), k = 1 - e / len, px0 = w.x, gx =
            Cl(x0 + 13 * u * Sin2(e * 3.7) * (0.35f + 0.65f * k), lo, hi);
        a = (21 * k + 3) * Sin2(e * 3.7 + 2.3) + 5 * k * Sin2(e * 9);
        w.q.a += (gx - px0) / U(4.9f) * 57.3f;
        w.x = gx;
        OnWheel(w, a);
        P.a0 = 1.2f + 0.9f * Sin2(e * 8);
        P.a1 = 1.2f - 0.9f * Sin2(e * 8);
        P.turn = 30 + 14 * Sin2(e * 3.7);
        if (surf != "wall") yield break;
        yield return null;
      }
      P.eyes = "happy";
      q.v += 5;
      SayX("uni.got");
      float v = 0;
      int go = d, laps = way == 0 ? 3 : 1;
      for (int i = 0; i < laps; i++) {
        float goal = Cl(w.x + go * (i == 0 ? 95 : i == 1 ? 120 : 60) * u, lo, hi);
        t0 = Now;
        while ((goal - w.x) * go > 0 && Now - t0 < 6) {
          float left = (goal - w.x) * go;
          v += (Math.Min(190 * s, left * 4 + 25 * s) - v) * Math.Min(1, K.dtNow * 4);
          Roll1(w, go * v);
          float e = (float)(Now - t0);
          OnWheel(w, go * (3 + 2 * Sin2(e * 5)));
          P.a0 = P.a1 = i == 1 ? 1.2f + 0.8f * Sin2(e * 7) : 1.25f;
          P.turn = 44;
          P.eyes = way == 2 && left < 60 * u || i == 1 && left > 40 * u && left < 90 * u ? "closed" : "happy";
          if (way == 2 && left < 34 * u) break;
          if (surf != "wall") yield break;
          yield return null;
        }
        if (i + 1 < laps) {
          go = -go;
          dir = go;
          yield return For(0.25, delegate(float k) { OnWheel(w, 0); });
          if (surf != "wall") yield break;
        }
      }
      d = go;
      if (way == 0) {
        // now he can do anything: three hops on the wheel, once round, and one that nobody has asked for
        P.turn = 20;
        yield return For(0.5, delegate(float k) {
          OnWheel(w, 4 * Sin2(k * 9));
          P.a0 = P.a1 = 1.2f;
        });
        for (int i = 0; i < 3; i++) {
          float high = (5 + 3 * i) * u;
          int i0 = i;
          P.a0 = P.a1 = 2.2f;
          q.v += 4;
          yield return For(0.3 + 0.05 * i, delegate(float k) {
            w.y = fl - high * Sin2(k * 3.14159);
            OnWheel(w, 0);
            if (i0 == 2) {
              P.turn = 20 + 360 * Ease(k);
              yaw.Snap(P.turn * dir);
            }
          });
          w.y = fl;
          if (i == 2) {
            P.turn = 20;
            yaw.Snap(20 * dir);
          }
          OnWheel(w, 0);
          q.v -= 5;
          Poof(w.x, fl, 3 + i);
          P.a0 = P.a1 = 1;
          yield return For(0.18, delegate(float k) { OnWheel(w, 3 * Sin2(k * 6)); });
          if (surf != "wall") yield break;
        }
        t0 = Now;
        while (Now - t0 < 2.1) {
          float e = (float)(Now - t0), k = Ease(e / 2.0f);
          OnWheel(w, 4 * Sin2(e * 9) * (1 - k));
          P.turn = 720 * k + 20 * (1 - k);
          yaw.Snap(P.turn * dir);
          P.a0 = P.a1 = 2.1f;
          P.eyes = "happy";
          if (surf != "wall") yield break;
          yield return null;
        }
        P.turn = 0;
        yaw.Snap(0);
        yield return For(0.7, delegate(float k) {
          OnWheel(w, 2 * Sin2(k * 9));
          P.a0 = P.a1 = 2.3f;
          P.eyes = "wink";
        });
        if (surf != "wall") yield break;
        w.tilt = 0;
        dir = d;
        float off = X + d * 19 * u;
        if (off > hi || off < lo) {
          off = X - d * 19 * u;
          dir = -d;
        }
        yield return Sky(Cl(off, lo, hi), fl, 8, delegate(float k) { P.a0 = P.a1 = 2; });
        if (!Down1(on, 6)) yield break;
        act.prio = 1;
        P.eyes = "happy";
        P.a0 = P.a1 = 2.3f;
        yield return 0.5f;
        P.a0 = P.a1 = 0;
        yield return Bow();
        if (!OnSurf || w.gone) yield break;
        // and behind him: clonk. He does not even turn round
        yield return FallsOver(w, X > w.x ? -1 : 1);
        q.v += 4;
        P.eyes = "half";
        yield return 0.9f;
        P.eyes = null;
      } else {
        // it goes on. He does not
        float hangY = Y, hangX = X, ws = d * Math.Max(150 * s, v);
        P.eyes = "closed";
        P.lean = 0;
        P.tuck = 0;
        Action roll1 = delegate {
          w.tilt = 0;
          Roll1(w, ws);
          if (w.x > mon.scr.Right - 6 * u && ws > 0 || w.x < mon.scr.Left + 6 * u && ws < 0) {
            ws = -ws * 1.05f;
            K.At(this, delegate { K.Spark(w.x, fl - 6 * u, 6); });
          }
        };
        t0 = Now;
        while (Now - t0 < 0.95) {
          roll1();
          X = hangX + d * 10 * u * Ease((float)(Now - t0));
          Y = hangY;
          P.a0 = P.a1 = 1.25f;
          if (Now - t0 > 0.6) P.eyes = null;
          if (surf != "wall") yield break;
          yield return null;
        }
        t0 = Now;
        while (Now - t0 < 1.6) {
          roll1();
          float e = (float)(Now - t0);
          P.tuck = 0.3f + 0.3f * Sin2(e * 24);
          if (e > 0.45f) {
            P.ly = 1;
            P.eyes = "big";
          }
          if (e > 0.95f) {
            P.turn = 0;
            P.ly = 0;
            P.a0 = P.a1 = 0.4f;
          }
          if (surf != "wall") yield break;
          yield return null;
        }
        P.tuck = 0;
        P.a0 = P.a1 = 2.4f;
        act.prio = 1;
        Drop0(0, 60 * s);
        while (surf == "air") {
          roll1();
          yield return null;
        }
        if (!OnSurf) yield break;
        P.sit = 1;
        P.eyes = "x";
        q.v -= 10;
        Poof(X, fl, 8);
        t0 = Now;
        while (Now - t0 < 1.2) {
          roll1();
          yield return null;
        }
        P.eyes = "grumpy";
        P.a0 = P.a1 = 0;
        // the edge of the screen sends it back
        if ((w.x - X) * d > 260 * u) {
          w.x = X + d * 260 * u;
          ws = -d * 260 * s;
        }
        t0 = Now;
        bool heard = false;
        while (Now - t0 < 7 && (w.x - X) * d > 9 * u) {
          roll1();
          if (ws * d > 0 && Now - t0 > 0.6) ws = -d * 270 * s;
          if (!heard && (w.x - X) * d < 90 * u && ws * d < 0) {
            heard = true;
            P.eyes = "big";
            P.lx = d;
            dir = d;
            P.turn = 40;
            q.v += 5;
          }
          if (!OnSurf) yield break;
          yield return null;
        }
        if (!OnSurf) yield break;
        // picked up like a sack
        act.prio = 2;
        P.sit = 0;
        Lift();
        q.v -= 7;
        float x1 = X;
        ws = -d * 230 * s;
        dir = d;
        t0 = Now;
        float halt = Cl(w.x - d * 90 * u, lo, hi);
        while (Now - t0 < 4 && (w.x - halt) * d > 0) {
          float e = (float)(Now - t0), up0 = Ease(e / 0.18f);
          Roll1(w, ws * Cl((w.x - halt) * d / (20 * u), 0.15f, 1));
          OnWheel(w, -d * 7 * Sin2(e * 6));
          X = Lerp(x1, X, up0);
          Y = Lerp(fl, Y, up0);
          P.a0 = P.a1 = 1.8f;
          P.eyes = e < 0.5f ? "big" : "closed";
          P.turn = 44;
          if (surf != "wall") yield break;
          yield return null;
        }
        P.eyes = "wink";
        yield return For(0.8, delegate(float k) {
          OnWheel(w, 3 * Sin2(k * 9));
          P.a0 = P.a1 = 1.2f;
        });
        P.eyes = "happy";
        yield return For(0.5, delegate(float k) { OnWheel(w, 0); });
        if (surf != "wall") yield break;
        w.tilt = 0;
        yield return Sky(Cl(X - d * 19 * u, lo, hi), fl, 6, null);
        if (!Down1(on, 5)) yield break;
        act.prio = 1;
        P.a0 = P.a1 = 0;
        dir = d;
        P.turn = 30;
        yield return FallsOver(w, d);
        yield return 0.4f;
        P.turn = 6;
        P.eyes = "half";
        SayX("uni.meant");
        yield return 1.9f;
      }
    } else {
      // forward! No. Forward!
      for (int i = 0; i < 3; i++) {
        P.eyes = "strain";
        float pull = 0.55f + 0.15f * i;
        t0 = Now;
        while (Now - t0 < pull) {
          float e = (float)(Now - t0) / pull;
          Roll1(w, d * 40 * s * (1 - e));
          OnWheel(w, d * (12 + 4 * i) * Sin2(e * 3.1));
          P.a0 = P.a1 = 1.2f + 0.5f * Sin2(e * 20);
          if (surf != "wall") yield break;
          yield return null;
        }
        P.eyes = "big";
        t0 = Now;
        while (Now - t0 < 0.8) {
          float e = (float)(Now - t0) / 0.8f;
          Roll1(w, -d * (70 + 25 * i) * s * Sin2(e * 3.1));
          OnWheel(w, -d * 9 * Sin2(e * 3.1));
          P.lx = -d;
          if (surf != "wall") yield break;
          yield return null;
        }
        P.lx = 0;
      }
      P.eyes = "half";
      P.turn = 0;
      yield return For(1.0, delegate(float k) {
        OnWheel(w, 3 * Sin2(k * 9));
        P.a0 = P.a1 = 0.8f;
      });
      if (surf != "wall") yield break;
      // fine. Backwards, then. Properly, with a look over his shoulder
      SayX("uni.beep");
      for (int r = 0; r < 2; r++) {
        if (r == 1) {
          d = -d;
          dir = d;
          P.eyes = "happy";
          yield return For(0.4, delegate(float k) { OnWheel(w, 3 * Sin2(k * 9)); });
          if (surf != "wall") yield break;
        }
        float goal = Cl(w.x - d * 105 * u, lo, hi), v = 0;
        if (Math.Abs(goal - w.x) < 40 * u) {
          d = -d;
          dir = d;
          goal = Cl(w.x - d * 105 * u, lo, hi);
        }
        t0 = Now;
        double beep = 0;
        while ((w.x - goal) * d > 0 && Now - t0 < 7) {
          float left = (w.x - goal) * d, e = (float)(Now - t0);
          v += (Math.Min((95 + 45 * r) * s, left * 2.4f + 10 * s) - v) * Math.Min(1, K.dtNow * 3);
          Roll1(w, -d * v);
          OnWheel(w, -d * 3 + 2 * Sin2(e * 6));
          P.turn = -58;
          P.eyes = r == 0 ? null : "happy";
          P.a1 = 1.5f;
          P.f1 = 1;
          P.a0 = 0.8f;
          if (Now > beep) {
            beep = Now + 0.62;
            float rx = w.x - d * 9 * u;
            K.At(this, delegate {
              PFx f = K.Fx("ring", rx, fl - 9 * u);
              f.life = 0.3f;
              f.size = 0.6f;
              f.col = Ink.H("#FFC93A");
            });
          }
          if (surf != "wall") yield break;
          yield return null;
        }
      }
      // a little forward, a little back: parked
      P.f1 = 0;
      P.a1 = 0.5f;
      P.turn = -40;
      t0 = Now;
      while (Now - t0 < 1.0) {
        float e = (float)(Now - t0);
        Roll1(w, d * 22 * s * Sin2(e * 12.5) * (1 - e));
        OnWheel(w, 2 * Sin2(e * 12) * (1 - e));
        if (surf != "wall") yield break;
        yield return null;
      }
      P.eyes = "happy";
      P.turn = 10;
      yield return For(0.5, delegate(float k) { OnWheel(w, 0); });
      if (surf != "wall") yield break;
      w.tilt = 0;
      yield return Sky(Cl(X - d * 18 * u, lo, hi), fl, 7, null);
      if (!Down1(on, 5)) yield break;
      act.prio = 1;
      dir = w.x >= X ? 1 : -1;
      P.turn = 40;
      P.a0 = P.a1 = 0;
      yield return 0.3f;
      yield return Dusting();
      if (!OnSurf || w.gone) yield break;
      P.turn = 14;
      P.eyes = "happy";
      SayX("uni.park");
      yield return 1.9f;
      if (!OnSurf || w.gone) yield break;
      P.eyes = null;
      yield return FallsOver(w, -dir * (X > w.x ? 1 : -1) * dir);
      P.eyes = "half";
      yield return 0.7f;
    }
    // the hat off, the wheel into the suitcase
    if (!OnSurf || w.gone) yield break;
    P.eyes = null;
    P.tuck = 0;
    P.lean = 0;
    yield return HatOff(null);
    if (!OnSurf || w.gone) yield break;
    yield return StandsUp(w);
    if (!OnSurf || w.gone) yield break;
    P.a1 = P.f1 = 0;
    yield return 0.15f;
    yield return Pack(w);
    if (!OnSurf) yield break;
    P.eyes = "happy";
    yield return 0.5f;
    P.eyes = null;
  }

  // ================= karate =================
  // the paw over the pile: only to measure
  IEnumerator Measure(int n) {
    P.eyes = "half";
    for (int i = 0; i < n; i++) {
      P.a1 = 2.2f;
      P.f1 = 1;
      P.lean = -4;
      yield return 0.26f;
      P.a1 = 1.3f;
      P.f1 = 3;
      P.lean = 7;
      yield return 0.28f;
    }
    yield return 0.2f;
  }
  // up with it, and down. low: how far down
  IEnumerator Chop(float low) {
    P.a1 = 2.6f;
    P.f1 = -1;
    P.lean = -12;
    P.q = 0.1f;
    P.eyes = "strain";
    yield return 0.55f;
    P.lean = 17;
    P.bx = 2.2f * dir;
    P.q = -0.05f;
    P.a1 = low;
    P.f1 = 3;
    yield return 0.06f;
  }
  // slowly into a pose, and out of it like lightning. side 1 = the front paw
  IEnumerator Form(int side) {
    P.turn = 34;
    P.eyes = "half";
    float a = side > 0 ? 2.2f : 0.8f, b = side > 0 ? 0.8f : 2.2f;
    yield return For(0.75, delegate(float k) {
      float e = Ease(k);
      P.a0 = Lerp(1, a, e);
      P.a1 = Lerp(1, b, e);
      P.f0 = P.f1 = 1 + e;
      P.hip = 3 - 0.8f * e;
      P.lean = -6 * e;
    });
    yield return 0.3f;
    P.eyes = "closed";
    P.hip = 2.6f;
    P.lean = 11;
    if (side > 0) {
      P.a1 = 1.1f;
      P.f1 = 3;
    } else {
      P.a0 = 1.1f;
      P.f0 = 3;
    }
    q.v += 3;
    Gust(2, dir);
    VX = dir * 30 * s;
    yield return 0.4f;
    P.eyes = "half";
    P.lean = 0;
    P.hip = 3;
  }
  // 0 right through, 1 his paw throbs, then a sigh does it, 2 he bows, and his head does it
  public IEnumerator S_Karate() {
    if (!OnSurf) yield break;
    int way = Way(3);
    yield return RoomFor(34, 46);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y;
    double t0;
    Thing pl = null;
    // the band goes round his head. From now on he is a master
    yield return HatDown();
    if (!OnSurf) yield break;
    P.turn = 14;
    yield return Fetch(1, "hat:bandana");
    P.ly = 0.3f;
    yield return 0.6f;
    P.ly = 0;
    P.a0 = P.a1 = 2.4f;
    q.v += 3;
    yield return 0.2f;
    Empty(1);
    costume = "bandana";
    P.eyes = "closed";
    for (int i = 0; i < 4; i++) {
      P.lean = i % 2 == 0 ? 4 : -4;
      P.f0 = i % 2 == 0 ? 1 : -1;
      P.f1 = -P.f0;
      yield return 0.13f;
    }
    P.lean = 0;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    q.v -= 3;
    yield return 0.25f;
    P.eyes = "half";
    yield return 0.6f;
    if (!OnSurf) yield break;
    // some moves, so that the air knows as well
    dir = d;
    yield return Form(1);
    if (!OnSurf) yield break;
    dir = -d;
    yield return Form(-1);
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 34;
    P.hip = 2;
    P.a0 = P.a1 = 0.6f;
    yield return 0.3f;
    P.hip = 3;
    q.v += 4;
    Hop(24);
    t0 = Now;
    P.splay = 1;
    P.a0 = P.a1 = 1.7f;
    P.eyes = "big";
    Gust(3, d);
    while (surf == "air") {
      float k = Cl((float)(Now - t0) / 0.38f, 0, 1);
      P.turn = 34 + 360 * Ease(k);
      yaw.Snap(P.turn * dir);
      yield return null;
    }
    P.turn = 34;
    yaw.Snap(34 * dir);
    P.splay = 0;
    if (!OnSurf) yield break;
    q.v -= 6;
    Poof(X, fl, 5);
    P.hip = 2;
    P.a0 = 2.1f;
    P.a1 = 1.0f;
    P.f1 = 3;
    P.eyes = "half";
    SayX("karate.go");
    yield return 1.7f;
    Straight();
    P.turn = 34;
    if (!OnSurf) yield break;
    // one board. That is for warming up
    Thing b = Put("boards", X + d * 24 * u, 0);
    b.dir = 1;
    b.q.n = 7;
    yield return Unpack(b);
    if (!OnSurf || b.gone) yield break;
    yield return Beside(b.x, 16.5f, "walk", 0);
    if (!OnSurf || b.gone) yield break;
    d = dir;
    P.turn = 40;
    yield return Measure(1);
    yield return Chop(0.1f);
    P.hip = 2.2f;
    q.v -= 3;
    Bits(b.x, fl - U(5), 8, "#E0B374", "#B9793F", "#FFF4D6");
    K.At(this, delegate { K.Spark(b.x - d * 3 * u, fl - U(6), 5); });
    yield return For(0.3, delegate(float k) { b.q.a = Math.Max(0.01f, k); });
    yield return 0.4f;
    if (!OnSurf || b.gone) yield break;
    P.lean = 0;
    P.bx = 0;
    P.q = 0;
    P.a1 = P.f1 = 0;
    P.hip = 3;
    P.eyes = "star";
    q.v += 5;
    yield return 0.5f;
    P.turn = 24;
    SayX("karate.one");
    yield return 1.8f;
    if (!OnSurf || b.gone) yield break;
    // away with it, and a new pile, faster and faster
    P.eyes = null;
    P.turn = 44;
    P.a1 = 0.8f;
    P.f1 = 3;
    P.lean = 10;
    yield return 0.12f;
    Bits(b.x, fl - U(5), 7, "#E0B374", "#B9793F");
    Poof(b.x, fl - U(4), 5);
    b.q.n = 8;
    b.q.a = 0;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    yield return 0.4f;
    int many = way == 2 ? 6 : 8;
    for (int i = 0; i < many; i++) {
      float gap = Math.Max(0.09f, 0.3f - 0.04f * i);
      P.turn = i < 2 ? 100 : 60;
      P.a1 = 0.6f;
      P.f1 = -1;
      yield return gap;
      Take(1, "plank");
      P.turn = 44;
      P.a1 = Math.Min(2.3f, 0.9f + 0.2f * i);
      P.f1 = 3;
      P.lean = 6;
      yield return gap * 0.8f;
      Empty(1);
      b.q.n = 7 - i;
      q.v += 1.5f;
      P.lean = 0;
      Poof(b.x, fl - U(4.4f + 1.55f * i), 2);
      if (!OnSurf || b.gone) yield break;
    }
    P.a1 = P.f1 = 0;
    P.eyes = "happy";
    yield return 0.5f;
    // that is quite a lot
    P.eyes = null;
    float top = fl - U(4.4f + 1.55f * many);
    LookAt(b.x, fl, false);
    yield return 0.5f;
    LookAt(b.x, top - 4 * u, false);
    P.lean = -7;
    P.eyes = "big";
    yield return 0.8f;
    P.lx = P.ly = 0;
    P.lean = 0;
    yield return Gulp();
    if (!OnSurf) yield break;
    P.turn = 14;
    LookCursor(false);
    yield return 0.7f;
    P.lx = P.ly = 0;
    dir = d;
    P.turn = 30;
    yield return Breath(2);
    if (!OnSurf || b.gone) yield break;
    P.turn = 40;
    P.eyes = "half";
    if (way == 2) {
      // first of all, politeness
      yield return 0.5f;
      P.lean = -6;
      yield return 0.3f;
      P.eyes = "closed";
      P.hip = 2.6f;
      P.bx = 2.6f * dir;
      yield return For(0.3, delegate(float k) { P.lean = -6 + 40 * k * k; });
      if (!OnSurf || b.gone) yield break;
      b.q.a = 0.01f;
      Quake(b.x, fl, 1.2f);
      Bits(b.x, fl - U(13), 14, "#E0B374", "#B9793F", "#FFF4D6");
      Stars(6);
      P.lean = 34;
      yield return For(0.5, delegate(float k) { b.q.a = Math.Max(0.01f, k); });
      while (surf == "air") yield return null;
      if (!OnSurf || b.gone) yield break;
      P.lean = 34;
      P.bx = 2.6f * dir;
      yield return 0.9f;
      // up again, ready to begin. Where are they?
      P.eyes = "half";
      P.lean = 0;
      P.bx = 0;
      P.hip = 3;
      yield return 0.3f;
      P.a1 = 2.4f;
      P.f1 = 0;
      yield return 0.5f;
      P.eyes = "big";
      q.v += 6;
      P.ly = 0.7f;
      P.lx = d;
      yield return 0.9f;
      P.a1 = 1;
      P.f1 = 3;
      yield return 0.5f;
      P.a1 = P.f1 = 0;
      P.lx = -0.8f * d;
      P.ly = 0;
      yield return 0.5f;
      P.turn = 4;
      P.lx = 0;
      LookCursor(false);
      yield return 0.8f;
      P.lx = P.ly = 0;
      if (!OnSurf || b.gone) yield break;
      // ouch
      P.a1 = 2.3f;
      P.f1 = 1;
      P.eyes = "strain";
      q.v -= 3;
      Stars(3);
      yield return 0.7f;
      yield return Dizzy(1.3);
      if (!OnSurf || b.gone) yield break;
      P.turn = 14;
      SayX("karate.head");
      P.a1 = 2.3f;
      P.f1 = 1;
      yield return 1.8f;
      P.a1 = P.f1 = 0;
      P.eyes = null;
      yield return Fetch(1, "plaster");
      yield return 0.4f;
      P.a1 = 2.4f;
      P.f1 = 1.4f;
      yield return 0.2f;
      Empty(1);
      q.v -= 2;
      pl = Air("plaster", X, Y, 12);
      pl.shadow = 0;
      pl.onTick = delegate(Thing z) {
        V h = OnBody(1.5f, -9.2f);
        z.x = h.x;
        z.y = h.y + U(1.8f);
        z.tilt = P.lean * dir;
        z.dir = dir;
      };
      for (int i = 0; i < 2; i++) {
        P.a1 = 2.0f;
        yield return 0.12f;
        P.a1 = 2.4f;
        q.v -= 1.5f;
        yield return 0.12f;
      }
      P.a1 = P.f1 = 0;
      P.eyes = "happy";
      yield return 0.8f;
      P.eyes = null;
      if (!OnSurf || b.gone) yield break;
    } else if (way == 0) {
      yield return Measure(2);
      if (!OnSurf || b.gone) yield break;
      yield return Chop(0.5f);
      V tp = new V(b.x - d * 3 * u, fl - U(17));
      K.At(this, delegate { K.Spark(tp.x, tp.y, 6); });
      q.v -= 4;
      // nothing. He stays like that. Then a very small sound
      P.eyes = "closed";
      yield return 1.2f;
      P.eyes = "wink";
      yield return 0.7f;
      P.eyes = "closed";
      b.q.b = 0.6f;
      yield return 0.5f;
      b.q.b = 0;
      if (!OnSurf || b.gone) yield break;
      b.q.a = 0.01f;
      Quake(b.x, fl, 1.4f);
      Bits(b.x, fl - U(12), 16, "#E0B374", "#B9793F", "#FFF4D6");
      K.At(this, delegate { K.Spark(tp.x, tp.y, 10); });
      yield return For(0.8, delegate(float k) { b.q.a = Math.Max(0.01f, k); });
      while (surf == "air") yield return null;
      if (!OnSurf || b.gone) yield break;
      P.lean = 17;
      P.bx = 2.2f * dir;
      P.a1 = 0.5f;
      P.f1 = 3;
      yield return 0.8f;
      P.eyes = "wink";
      yield return 0.5f;
      P.eyes = "star";
      P.lean = 0;
      P.bx = 0;
      P.a1 = P.f1 = 0;
      P.q = 0;
      q.v += 6;
      yield return 0.6f;
      P.turn = 20;
      SayX("karate.did");
      yield return 1.8f;
      if (!OnSurf) yield break;
      P.eyes = null;
      yield return Flex(2);
      if (!OnSurf) yield break;
      yield return Strut(0.9f);
    } else {
      yield return Measure(2);
      if (!OnSurf || b.gone) yield break;
      yield return Chop(0.5f);
      V tp = new V(b.x - d * 3 * u, fl - U(17));
      // klonk
      q.v -= 5;
      K.At(this, delegate { K.Spark(tp.x, tp.y, 6); });
      b.q.b = 1;
      P.eyes = "big";
      yield return 0.4f;
      b.q.b = 0;
      yield return 0.8f;
      P.lean = 0;
      P.bx = 0;
      P.q = 0;
      P.a1 = P.f1 = 0;
      P.mouth = "flat";
      P.turn = 14;
      P.eyes = "half";
      LookCursor(false);
      yield return 0.8f;
      P.lx = P.ly = 0;
      SayX("karate.fine");
      yield return 1.7f;
      if (!OnSurf || b.gone) yield break;
      // he goes over there, quite calmly, and only there he lets it out
      yield return Go(X - d * 26 * u, "walk");
      if (!OnSurf || b.gone) yield break;
      P.mouth = null;
      dir = -d;
      P.turn = 60;
      yield return 0.2f;
      P.a1 = 1;
      P.f1 = 1.6f;
      P.eyes = "strain";
      Look g = Take(1, "sorepaw");
      double nh = 0;
      t0 = Now;
      while (Now - t0 < 2.6) {
        float e = (float)(Now - t0);
        g.grow = 1.0f + 0.35f * Math.Max(0, Sin2(e * 11));
        P.sweat = true;
        P.q = 0.03f * Sin2(e * 22);
        P.lx = Sin2(e * 11) > 0 ? 0.8f : 0;
        P.mouth = Sin2(e * 11) > 0.3f ? "o" : null;
        if (Now > nh && OnSurf) {
          nh = Now + 0.42;
          Hop(6);
        }
        if (surf != "air" && !OnSurf) yield break;
        yield return null;
      }
      while (surf == "air") yield return null;
      P.mouth = null;
      if (!OnSurf || b.gone) yield break;
      // he blows on it. The boards were only waiting for that
      yield return 0.3f;
      for (int i = 0; i < 2; i++) {
        P.mouth = "o";
        yield return For(0.4, delegate(float k) { P.q = 0.09f * k; });
        P.q = -0.09f;
        P.eyes = "closed";
        double nx = 0;
        int i0 = i;
        yield return For(0.8, delegate(float k) {
          g.grow = i0 == 0 ? 1.15f - 0.15f * k : Lerp(1.0f, 0.7f, k);
          if (Now < nx) return;
          nx = Now + 0.1;
          K.At(this, delegate {
            V m = OnBody(8, -5);
            PFx f = K.Fx("dust", m.x, m.y);
            f.vx = -dir * 60 * s;
            f.drag = 3;
            f.life = 0.4f;
          });
        });
        P.mouth = null;
        P.q = 0;
        yield return 0.2f;
      }
      Empty(1);
      P.sweat = false;
      P.a1 = P.f1 = 0;
      P.eyes = null;
      yield return 0.4f;
      if (!OnSurf || b.gone) yield break;
      Bits(b.x, fl - U(14), 5, "#E0B374", "#B9793F");
      yield return For(0.9, delegate(float k) { b.q.a = Math.Max(0.01f, k); });
      Poof(b.x, fl, 7);
      q.v += 5;
      P.eyes = "big";
      yield return 0.6f;
      dir = d;
      P.turn = 44;
      yield return 1.0f;
      yield return Go(b.x - d * 17 * u, "sneak");
      if (!OnSurf || b.gone) yield break;
      dir = d;
      P.turn = 44;
      P.a1 = 0.6f;
      P.f1 = 3;
      yield return 0.4f;
      P.a1 = P.f1 = 0;
      P.turn = 8;
      P.eyes = "half";
      LookCursor(false);
      yield return 0.8f;
      P.lx = P.ly = 0;
      P.turn = 20;
      SayX("karate.breath");
      P.eyes = "happy";
      yield return 1.9f;
      P.eyes = null;
      if (!OnSurf) yield break;
    }
    // the last bow is for the boards. The band comes off, everything goes home
    if (!OnSurf || b.gone) yield break;
    yield return Beside(b.x, 19, "walk", 0);
    if (!OnSurf || b.gone) yield break;
    P.turn = 40;
    yield return 0.2f;
    yield return Bow();
    if (!OnSurf || b.gone) yield break;
    P.turn = 14;
    P.a0 = P.a1 = 2.4f;
    yield return 0.3f;
    costume = "";
    Take(1, "hat:bandana");
    P.a0 = 0;
    P.a1 = 1.2f;
    P.f1 = 1.4f;
    q.v -= 2;
    yield return 0.5f;
    yield return Stow(1);
    if (!OnSurf || b.gone) yield break;
    yield return Pack(b);
    // the plaster. Slowly or fast? Fast
    if (pl == null || pl.gone || !OnSurf) yield break;
    yield return 0.3f;
    P.turn = 14;
    P.a1 = 2.4f;
    P.f1 = 1.4f;
    P.ly = -0.8f;
    yield return 0.6f;
    P.eyes = "closed";
    P.ly = 0;
    for (int i = 0; i < 2; i++) {
      P.q = -0.04f;
      q.v -= 1.5f;
      yield return 0.22f;
      P.q = 0.02f;
      yield return 0.2f;
    }
    P.eyes = "strain";
    yield return 0.35f;
    yield return Snatch(pl);
    if (P.h1 == null) yield break;
    P.a1 = 1.7f;
    P.f1 = 3;
    P.q = 0;
    q.v += 8;
    K.At(this, delegate { K.Spark(Head.x, Head.y, 5); });
    P.eyes = "big";
    yield return 0.7f;
    P.eyes = "half";
    P.ly = 0.4f;
    P.lx = 0.8f * dir;
    yield return 0.6f;
    P.lx = P.ly = 0;
    P.eyes = null;
    yield return Stow(1);
  }
}
