// Clawd the desktop pet: stories he plays alone, first batch. Every S_ is one little story with a few ways to end (Way(n) picks one
// he has not had last time). What they are made of: the gestures and the suitcase in clawd_pet_moves.cs, the things in
// clawd_pet_props.cs and the boxes. Whatever stops him, Guard (clawd_pet_moves.cs) lets go of everything that belongs to it.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ---------- shared ----------
  // through the air under the story's control, with real gravity: to tx, ty, at least h (his pixels) above the higher end. pose gets 0..1
  IEnumerator Sky(float tx, float ty, float h, Action<float> pose) {
    if (surf != "wall") Lift();
    float x0 = X, y0 = Y, g = G(s), up = Math.Max(h * u, y0 - ty + 2 * u), vy = (float)Math.Sqrt(2 * g * up), T =
        vy / g + (float)Math.Sqrt(2 * Math.Max(0, ty - y0 + up) / g);
    double t0 = Now;
    while (true) {
      float e = (float)(Now - t0), k = Math.Min(1, e / T), v = -vy + g * e;
      X = Lerp(x0, tx, k);
      Y = y0 - vy * e + 0.5f * g * e * e;
      P.q = Cl(Math.Abs(v) / (1000 * s), 0, 0.15f);
      P.ly = v < 0 ? -0.6f : 0.7f;
      if (k >= 1) {
        X = tx;
        Y = ty;
        P.q = 0;
        P.ly = 0;
        yield break;
      }
      if (pose != null) pose(k);
      yield return null;
    }
  }
  void Stars(int n) {
    K.At(this, delegate { K.Spark(Head.x, Head.y, n); });
  }
  // something hits him on the head
  void Bonk(float pow) {
    q.v -= 6 * pow;
    hip.v -= 30 * pow;
    P.eyes = "x";
    P.ly = 0;
    Stars((int)(4 + 3 * pow));
  }
  // the floor shakes: he is thrown up a little, dust to both sides
  void Quake(float x, float y, float pow) {
    K.At(this, delegate {
      K.Dust(x, y, (int)(8 * pow), s);
      PFx f = K.Fx("ring", x, y - 2 * u);
      f.life = 0.4f;
      f.size = 1.1f * pow;
      f.col = Ink.H("#CDBB9F");
    });
    if (OnSurf) Hop(5 * pow);
  }
  void Bits(int n, string col) {
    K.At(this, delegate {
      V m = OnBody(4, -4.6f);
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("crumb", m.x + Rnd(-2, 2) * u, m.y);
        f.vx = Rnd(-60, 60) * s;
        f.vy = -Rnd(20, 90) * s;
        f.g = 600 * s;
        f.life = Rnd(0.35, 0.7);
        f.size = Rnd(0.8, 1.8);
        f.floor = Y - 1;
        f.col = Ink.H(col);
      }
    });
  }
  // chews: his cheeks work
  IEnumerator Chew(float sec) {
    P.mouth = "chew";
    yield return For(sec, delegate(float k) { P.q = 0.035f * Sin2(k * sec * 26); });
    P.mouth = null;
    P.q = 0;
  }
  // back on the surface he started from
  bool Ground0(IntPtr on, float kick) { return Down1(on, kick); }

  // ================= trampoline =================
  // his = he is in the cloth right now
  class Tramp {
    public Thing t;
    public readonly Spring rock = new Spring(0), cloth = new Spring(0);
    public bool his;
  }
  // down into the cloth and off again. ox = where on it (units), deep = how far, from = how far it hangs already
  IEnumerator Boing(Thing t, float ox, float deep, float from = 0) {
    float top = t.y - U(8.6f), r = Math.Min(1, Math.Abs(ox) / 15.4f), f = 1 - r * r * r, T = 0.2f + deep * 0.008f,
        dp = Math.Min(deep, 7.8f), hard = Math.Max(1, deep / dp);
    double t0 = Now;
    t.q.b = ox;
    X = t.x + t.dir * U(ox);
    while (Now - t0 < T) {
      float k = (float)((Now - t0) / T), b = Math.Max(Sin2(k * Math.PI), from / dp * (1 - k));
      t.q.a = dp * b;
      Y = top + U(dp * b * f);
      P.tuck = P.sit > 0 ? 0 : 0.9f * b;
      P.q = -0.14f * hard * b;
      P.a0 = P.a1 = 1.6f - 2.3f * b;
      yield return null;
    }
    t.q.a = 0;
    Y = top;
    P.tuck = 0;
    P.q = 0;
  }
  // stands on it: the cloth gives under him and rocks more and more softly
  IEnumerator OnCloth(Tramp m, float ox, double sec, Action<float> pose) {
    Thing t = m.t;
    float top = t.y - U(8.6f);
    Spring sp = new Spring(0);
    sp.v = 60;
    m.his = true;
    t.q.b = ox;
    double t0 = Now;
    while (Now - t0 < sec) {
      float e = (float)(Now - t0), dp = Cl(sp.To(1.5f, 2.4f, 0.13f, K.dtNow), 0, 7);
      t.q.a = dp;
      X = t.x + t.dir * U(ox);
      Y = top + U(dp * 0.92f);
      P.lean = 4 * Sin2(e * 5.4) * (float)Math.Exp(-e * 0.9);
      P.a0 = 0.5f + 0.7f * Sin2(e * 5.4) * (float)Math.Exp(-e * 0.7);
      P.a1 = 0.5f - 0.7f * Sin2(e * 5.4) * (float)Math.Exp(-e * 0.7);
      if (pose != null) pose((float)((Now - t0) / sec));
      yield return null;
    }
    P.lean = 0;
    P.a0 = P.a1 = 0;
  }
  // one jump: out of the cloth, h of his pixels up, down again at nx. fig: 0 arms up, 1 a star, 2 once round, 3 on his bottom
  IEnumerator Bounce(Tramp m, float ox, float nx, float deep, float from, float h, int fig) {
    Thing t = m.t;
    int d = t.dir;
    m.his = true;
    yield return Boing(t, ox, deep, from);
    m.his = false;
    m.cloth.Snap(0);
    m.cloth.v = -(60 + 5 * h);
    q.v += 3 + h * 0.08f;
    if (fig == 3) P.sit = 1;
    yield return Sky(t.x + d * U(nx), t.y - U(8.6f), h, delegate(float k) {
      P.a0 = P.a1 = fig == 3 ? 0.9f : 2.2f;
      P.splay = fig == 1 && k > 0.25f && k < 0.75f ? 1 : 0;
      if (fig == 2) {
        float a = 34 + 360 * Ease((k - 0.12f) / 0.76f);
        P.turn = a;
        yaw.Snap(a * dir);
      }
    });
    if (fig == 2) {
      P.turn = 34;
      yaw.Snap(34 * dir);
    }
    P.splay = 0;
  }
  // 0 two somersaults and a perfect landing, 1 comes down on the rim, 2 head first through the cloth, 3 off the top of the screen
  public IEnumerator S_Tramp() {
    if (!OnSurf) yield break;
    int way = Way(4);
    IntPtr on = winH;
    yield return RoomFor(18, 66);
    if (!OnSurf) yield break;
    int d = dir;
    float cx = X + d * 36 * u;
    // he wants to go up. His own legs are not made for it
    P.turn = 20;
    P.ly = -1;
    yield return 1.0f;
    for (int i = 0; i < 2; i++) {
      P.hip = 2;
      P.a0 = P.a1 = 0.4f;
      yield return 0.16f;
      P.hip = 3;
      P.a0 = P.a1 = 2.3f;
      P.eyes = "strain";
      Hop(12 + 8 * i);
      while (surf == "air") yield return null;
      P.a0 = P.a1 = 0;
      P.eyes = null;
      P.ly = -0.9f;
      yield return 0.5f + 0.4f * i;
    }
    if (!OnSurf) yield break;
    P.ly = 0;
    yield return Think(1.3f);
    P.eyes = "star";
    q.v += 5;
    SayX("tramp.idea");
    yield return 1.9f;
    P.eyes = null;
    if (!OnSurf) yield break;
    dir = d;
    Thing t = Put("trampoline", cx, 1);
    t.py = 0;
    t.dir = d;
    Tramp m = new Tramp();
    m.t = t;
    t.onTick = delegate(Thing z) {
      z.tilt = m.rock.To(0, 2.4f, 0.12f, K.dtNow);
      if (!m.his) z.q.a = Cl(m.cloth.To(0, 5.2f, 0.12f, K.dtNow), -9, 7.8f);
    };
    yield return Unpack(t);
    if (!OnSurf) yield break;
    yield return RoundIt(t, 27);
    if (!OnSurf) yield break;
    yield return Go(cx - d * 23 * u, "trot");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 44;
    yield return 0.2f;
    // one paw on the cloth: it gives, it pushes back
    P.lean = 10;
    P.hip = 2.6f;
    P.a1 = 1.3f;
    P.f1 = 3;
    P.ly = 0.6f;
    yield return 0.35f;
    t.q.b = -12;
    m.his = true;
    P.a1 = 0.7f;
    yield return For(0.25, delegate(float k) { t.q.a = 5 * k; });
    yield return 0.3f;
    m.his = false;
    m.cloth.Snap(5);
    P.a1 = 1.9f;
    P.eyes = "big";
    q.v += 4;
    yield return 0.6f;
    P.eyes = "star";
    P.lean = 0;
    P.hip = 3;
    P.a1 = 0;
    P.f1 = 0;
    P.ly = 0;
    yield return 0.5f;
    P.eyes = null;
    yield return Limber(3);
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 34;
    // up he goes. At first it is wobbly
    act.prio = 2;
    float top = t.y - U(8.6f);
    yield return Windup(0.7f);
    if (!OnSurf) yield break;
    Lift();
    dir = d;
    P.turn = 34;
    yield return Sky(cx - d * U(4), top, 9, null);
    P.eyes = "big";
    yield return OnCloth(m, -4, 1.9, null);
    float ox = -4, from = 1.5f;
    float[] low = { 5, 8, 12 };
    for (int i = 0; i < low.Length; i++) {
      float nx = -ox * 0.7f;
      P.eyes = i < 1 ? "big" : "happy";
      yield return Bounce(m, ox, nx, 2.6f + i, from, low[i], 0);
      ox = nx;
      from = 0;
    }
    // on his bottom, that works too
    for (int i = 0; i < 3; i++) {
      float nx = i == 2 ? 0 : -ox;
      P.eyes = "happy";
      P.blush = true;
      yield return Bounce(m, ox, nx, 4.4f, 0, i == 2 ? 13 : 10, i == 2 ? 0 : 3);
      if (i == 1) P.sit = 0;
      ox = nx;
    }
    P.sit = 0;
    P.blush = false;
    // out of breath already. He stands there and rocks, and looks who is watching
    P.eyes = null;
    yield return OnCloth(m, 0, 3.4, delegate(float k) {
      P.sweat = k < 0.6f;
      P.q = 0.05f * Sin2(k * 3.4 * 6) * (1 - k);
      if (k > 0.3f && k < 0.75f) LookCursor(false);
      else P.lx = P.ly = 0;
    });
    P.sweat = false;
    P.q = 0;
    P.lx = P.ly = 0;
    SayX("tramp.watch");
    P.eyes = "sly";
    yield return OnCloth(m, 0, 1.6, null);
    P.eyes = null;
    ox = 0;
    from = 1.5f;
    float[] high = way == 3 ? new float[] { 14, 24, 36, 50 } : new float[] { 12, 20, 29, 38 };
    int[] fig = { 0, 1, 2, 1 };
    for (int i = 0; i < high.Length; i++) {
      float nx = i == high.Length - 1 ? 0 : i % 2 == 0 ? 3 : -3;
      P.eyes = i == 0 ? null : "happy";
      yield return Bounce(m, ox, nx, 4.5f + i * 1.4f, from, high[i], fig[i]);
      ox = nx;
      from = 0;
    }
    m.his = true;
    yield return Boing(t, ox, 9.5f);
    m.his = false;
    m.cloth.Snap(0);
    m.cloth.v = -230;
    q.v += 8;
    float fl = t.y, r0 = rot.x;
    if (way == 0) {
      P.eyes = "happy";
      tumble = true;
      av = 0;
      yield return Sky(cx + d * 27 * u, fl, 58, delegate(float k) {
        float a = Cl((k - 0.12f) / 0.72f, 0, 1);
        rot.x = r0 + d * 720 * (a - Sin2(a * 6.2832) / 6.2832f * 0.5f);
        av = 0;
        P.tuck = k < 0.8f ? 1 : 0;
        P.a0 = P.a1 = k < 0.8f ? 0.5f : 2.2f;
      });
      tumble = false;
      rot.x = Wrap(rot.x);
      if (!Ground0(on, 9)) yield break;
      act.prio = 1;
      P.eyes = "closed";
      P.a0 = P.a1 = 2.3f;
      P.turn = 16;
      yield return 0.6f;
      P.eyes = "big";
      yield return For(1.1, delegate(float k) {
        float w = Sin2(k * 15) * (1 - k);
        P.lean = 15 * w;
        P.a0 = 1.6f + 0.8f * w;
        P.a1 = 1.6f - 0.8f * w;
      });
      P.lean = 0;
      P.a0 = P.a1 = 2.3f;
      yield return 0.5f;
      P.a0 = P.a1 = 0;
      P.lx = -0.8f;
      yield return 0.4f;
      P.lx = 0.8f;
      yield return 0.4f;
      P.lx = 0;
      P.eyes = "star";
      q.v += 5;
      yield return 0.4f;
      SayX("tramp");
      yield return Hooray(2);
      yield return 0.3f;
      yield return Bow();
      if (OnSurf) {
        dir = -dir;
        yield return 0.2f;
        yield return Bow();
      }
    } else if (way == 1) {
      yield return Sky(cx + d * U(18), t.y - U(9), 40, delegate(float k) {
        P.a0 = P.a1 = 2.2f;
        if (k > 0.45f) {
          P.eyes = "big";
          flail = 1;
          P.lx = d;
        }
      });
      m.rock.v = d * 330;
      q.v -= 9;
      Poof(X, Y, 4);
      yield return 0.05f;
      scripted = false;
      surf = "air";
      VX = d * 105 * s;
      VY = -300 * s;
      fallFrom = Y;
      airSince = Now;
      tumble = true;
      av = d * 430;
      act.prio = 1;
      P.eyes = "x";
      P.a0 = P.a1 = 2;
      while (surf == "air") yield return null;
      yield return Recover(0);
      if (!OnSurf) yield break;
      // that calls for a slap. It slaps back
      dir = cx >= X ? 1 : -1;
      P.turn = 40;
      P.eyes = "half";
      yield return 0.9f;
      P.eyes = "grumpy";
      P.puff = true;
      yield return 0.6f;
      P.puff = false;
      yield return Beside(cx, 23, "walk", 0);
      if (!OnSurf) yield break;
      int e0 = dir;
      yield return 0.6f;
      P.a1 = 2.4f;
      P.lean = -7;
      yield return 0.5f;
      P.a1 = 0.6f;
      P.f1 = 3;
      P.lean = 10;
      yield return 0.07f;
      t.q.b = -t.dir * e0 * 12;
      m.cloth.Snap(6);
      m.cloth.v = 60;
      yield return 0.1f;
      P.a1 = 2.4f;
      P.f1 = 0;
      Bonk(0.9f);
      VX = -e0 * 130 * s;
      P.lean = -14;
      yield return 0.65f;
      P.lean = 0;
      P.a1 = 0;
      P.eyes = "big";
      yield return 0.5f;
      P.eyes = "grumpy";
      SayX("tramp.rim");
      yield return 1.8f;
      // peace. He pats it, very softly
      P.eyes = "half";
      yield return Sigh();
      if (!OnSurf) yield break;
      yield return Beside(cx, 23, "sneak", 0);
      if (!OnSurf) yield break;
      t.q.b = -t.dir * dir * 12;
      for (int i = 0; i < 3; i++) {
        P.a1 = 1.5f;
        P.f1 = 3;
        P.lean = 6;
        yield return 0.18f;
        P.a1 = 1.0f;
        m.cloth.Snap(1.3f);
        yield return 0.18f;
      }
      P.a1 = P.f1 = 0;
      P.lean = 0;
      P.eyes = "happy";
      yield return 0.8f;
      P.eyes = null;
    } else if (way == 2) {
      bool rip = false;
      tumble = true;
      av = 0;
      yield return Sky(cx, fl + 2.4f * u, 48, delegate(float k) {
        float a = Cl((k - 0.1f) / 0.78f, 0, 1);
        rot.x = r0 + d * 540 * Ease(a);
        av = 0;
        P.tuck = k < 0.7f ? 1 : 0;
        P.eyes = k > 0.6f ? "big" : "happy";
        P.a0 = P.a1 = k > 0.7f ? 2.3f : 0.4f;
        if (!rip && k > 0.6f && Y - 3 * u > t.y - U(8.6f)) {
          rip = true;
          t.q.c = 1;
          m.rock.v = d * 150;
          Bits(cx, t.y - U(8), 9, "#1E1E28", "#2A2A36", "#454557");
        }
      });
      tumble = false;
      roll = (float)Math.Round((rot.x - 180) / 360) * 360 + 180;
      float up0 = roll;
      q.v -= 11;
      Poof(cx, fl, 6);
      P.a0 = P.a1 = 0.6f;
      yield return 1.0f;
      flail = 0.8f;
      yield return 0.7f;
      for (int i = 0; i < 4; i++) {
        double t1 = Now;
        float pow = 1.2f + 0.7f * i, sd = i % 2 == 0 ? 1 : -1;
        m.rock.v += sd * 110;
        while (Now - t1 < 0.6) {
          float e1 = (float)((Now - t1) / 0.6);
          flail = 1;
          P.tuck = 0.5f + 0.5f * Sin2(e1 * 25);
          Y = fl + 2.4f * u - pow * u * Math.Max(0, Sin2(e1 * 6.28));
          roll = up0 + sd * 8 * Sin2(e1 * 12.6);
          yield return null;
        }
        q.v -= 3;
        roll = up0;
        if (i < 3) yield return i == 1 ? 0.9f : 0.25f;
      }
      float r1 = rot.x;
      roll = float.NaN;
      tumble = true;
      av = 0;
      q.v += 10;
      m.rock.v = -d * 220;
      Poof(cx, top, 5);
      yield return Sky(cx - d * 28 * u, fl, 24, delegate(float k) {
        rot.x = r1 + 180 * d * Ease(k * 1.15f);
        av = 0;
        P.tuck = k < 0.7f ? 0.8f : 0;
        P.a0 = P.a1 = 1.6f;
      });
      tumble = false;
      rot.x = Wrap(rot.x);
      if (!Ground0(on, 8)) yield break;
      act.prio = 1;
      P.a0 = P.a1 = 0;
      P.eyes = "x";
      yield return 0.6f;
      P.eyes = null;
      yield return Shake();
      dir = d;
      P.turn = 44;
      P.lean = 9;
      P.eyes = "big";
      yield return 1.0f;
      P.lean = 0;
      P.eyes = null;
      yield return LookTwice(K.cur.X, K.cur.Y);
      P.eyes = null;
      yield return Whistle(1.3f);
      if (!OnSurf) yield break;
      // nobody saw that. And a plaster on it
      yield return Beside(cx, 22, "sneak", 0);
      if (!OnSurf) yield break;
      yield return Fetch(1, "plaster");
      P.eyes = "half";
      yield return 0.5f;
      P.a1 = 1.3f;
      P.f1 = 3;
      P.lean = 12;
      yield return 0.25f;
      Empty(1);
      t.q.b = 0;
      t.q.c = 0;
      t.q.n = 1;
      m.cloth.Snap(2);
      P.a1 = 0.9f;
      q.v -= 3;
      yield return 0.3f;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.4f;
        yield return 0.16f;
        P.a1 = 0.9f;
        m.cloth.Snap(1.6f);
        yield return 0.18f;
      }
      P.a1 = P.f1 = 0;
      P.lean = 0;
      P.eyes = "happy";
      SayX("tramp.fixed");
      yield return 1.7f;
      P.eyes = null;
    } else {
      float up = Math.Min(560, (Y - mon.scr.Top) / u + 40);
      bool gone = false;
      Gust(4, 0);
      yield return Sky(cx + d * U(2), top, up, delegate(float k) {
        P.a0 = P.a1 = 2.3f;
        P.eyes = k < 0.36f ? "happy" : "big";
        if (!gone && k > 0.48f) {
          gone = true;
          K.Wear(this, "nest", 26);
        }
        if (k > 0.6f) flail = 0.6f;
      });
      m.his = true;
      yield return Boing(t, 2, 14);
      m.his = false;
      m.cloth.Snap(0);
      m.cloth.v = -200;
      q.v += 4;
      yield return Sky(cx - d * 26 * u, fl, 9, null);
      if (!Ground0(on, 6)) yield break;
      act.prio = 1;
      P.a0 = P.a1 = 0.3f;
      P.turn = 12;
      P.eyes = "big";
      P.ly = -1;
      yield return 1.4f;
      P.lx = 0.6f;
      yield return 0.5f;
      P.lx = 0;
      P.a0 = P.a1 = 0;
      P.eyes = "happy";
      SayX("tramp.nest");
      yield return 2.4f;
      P.ly = 0;
      P.eyes = null;
      yield return Go(X - d * 9 * u, "sneak");
      if (!OnSurf) yield break;
      P.turn = 12;
      // somebody is missing her house
      Thing dv = Air("dove", X + d * 70 * u, fl - 78 * u, 2);
      dv.q.a = 1;
      dv.dir = -d;
      dv.fall = false;
      float dx0 = dv.x, dy0 = dv.y;
      P.ly = -0.7f;
      double t2 = Now;
      while (Now - t2 < 2.0) {
        float k = Ease((float)((Now - t2) / 2.0));
        V h = Head;
        dv.x = Lerp(dx0, h.x + d * 11 * u, k);
        dv.y = Lerp(dy0, h.y - 5 * u, k) + 2 * u * Sin2((Now - t2) * 5);
        LookAt(dv.x, dv.y, false);
        if ((Now - t2) > 0.5) P.eyes = "big";
        if (!OnSurf) yield break;
        yield return null;
      }
      t2 = Now;
      while (Now - t2 < 1.1) {
        V h = Head;
        dv.x = h.x + d * 11 * u;
        dv.y = h.y - 5 * u + 1.5f * u * Sin2(Now * 6);
        P.lx = 0.8f * d * dir;
        P.ly = -0.5f;
        yield return null;
      }
      P.eyes = "half";
      yield return 0.3f;
      if (!OnSurf) yield break;
      costume = "";
      Thing nest = Air("hat:nest", Head.x, Head.y, 2);
      nest.fall = false;
      nest.walls = false;
      q.v += 4;
      dv.dir = d;
      float vy = 0, vx = 0;
      bool said = false;
      t2 = Now;
      dv.x = Head.x;
      while (Now - t2 < 3.2 && dv.y > mon.scr.Top - 30 * u) {
        float dt = K.dtNow;
        vy = Math.Min(46 * u, vy + 34 * u * dt);
        vx = Math.Min(26 * u, vx + 14 * u * dt);
        dv.y -= vy * dt;
        dv.x += d * vx * dt;
        nest.x = dv.x;
        nest.y = dv.y + U(5.5f);
        LookAt(dv.x, dv.y, false);
        if (Now - t2 > 0.5) {
          P.a1 = 1.9f + 0.5f * Sin2(Now * 14);
          P.eyes = "happy";
          if (!said) {
            said = true;
            SayX("tramp.bye");
          }
        }
        if (!OnSurf) yield break;
        yield return null;
      }
      dv.End();
      stuff.Remove(dv);
      nest.End();
      stuff.Remove(nest);
      costume = null;
      P.a1 = 0;
      P.lx = P.ly = 0;
      P.eyes = null;
      yield return 0.5f;
    }
    if (!OnSurf) yield break;
    P.eyes = null;
    yield return Beside(t.x, 25, "walk", 0);
    if (way == 0 || way == 1) yield return PackTight(t);
    else yield return Pack(t);
    yield return 0.4f;
  }

  // ================= bowling =================
  // pushes a ball along the floor in front of him, to where he wants it
  IEnumerator RollTo(Thing b, float x) {
    int d = x >= b.x ? 1 : -1;
    yield return Go(b.x - d * 11.5f * u, "trot");
    if (!OnSurf || b.gone) yield break;
    dir = d;
    P.turn = 52;
    b.Over = true;
    yield return 0.3f;
    float r = b.Low, gap = (b.x - X) * d;
    b.fall = false;
    b.rest = true;
    Walkish();
    SetGait("walk");
    goalX = x - d * gap;
    double t0 = Now;
    while (!float.IsNaN(goalX) && OnSurf && Now - t0 < 14) {
      float nx = X + d * gap;
      b.tilt += (nx - b.x) / r * 57.3f;
      b.x = nx;
      P.a0 = P.a1 = 0.9f + 0.15f * Sin2(Now * 9);
      P.f0 = P.f1 = 3;
      P.lean = 10 + 2 * Sin2(Now * 9);
      yield return null;
    }
    goalX = float.NaN;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.lean = 0;
  }
  // three steps and off it goes: v = how fast, out comes the ball
  IEnumerator RunUp(float x0, int d) {
    P.lx = 1;
    P.eyes = "half";
    for (int i = 0; i < 2; i++) {
      P.f1 = 2.6f;
      P.a1 = 0.9f;
      P.lean = 4;
      yield return 0.34f;
      P.f1 = 0.4f;
      P.a1 = 0.4f;
      P.lean = -4;
      yield return 0.34f;
    }
    P.eyes = null;
    P.lx = 0;
    P.lean = 5;
    P.f1 = 1.4f;
    yield return Go(x0 + d * 13 * u, "trot");
    if (!OnSurf) yield break;
    P.turn = 60;
    P.f1 = -1.6f;
    P.a1 = 0.1f;
    P.hip = 1.8f;
    P.lean = 15;
    yield return 0.2f;
    P.f1 = 3;
    P.lean = 19;
    yield return 0.07f;
  }
  // the pins hop back into the little suitcase, one after the other. One of them needs an invitation of its own
  IEnumerator PinsIn(Pile p, List<Bit> pins, float px, int d, float fl) {
    P.Reset();
    yield return Go(px - d * 22 * u, "walk");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 44;
    yield return Fetch(1, "case");
    if (!OnSurf) yield break;
    P.hip = 2.1f;
    P.lean = 6;
    yield return 0.1f;
    Thing c = Toss(1, d * 40 * s, -110 * s, 0, 0);
    c.dir = 1;
    P.hip = 3;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    double t0 = Now;
    while (!c.rest && Now - t0 < 1.2) yield return null;
    c.q.a = 1;
    Poof(c.x, c.y, 3);
    yield return 0.35f;
    List<Bit> l = new List<Bit>();
    foreach (Bit b in pins) if (!b.gone) l.Add(b);
    l.Sort(delegate(Bit a, Bit b) { return Math.Abs(a.x - c.x).CompareTo(Math.Abs(b.x - c.x)); });
    P.ly = 0.3f;
    for (int i = 0; i < l.Count - 1; i++) {
      l[i].av = d * 700;
      p.Fly(l[i], c.x, c.y - 5 * u, 0.4f, delegate(Bit z) { z.gone = true; });
      if (i % 3 == 0) {
        P.lean = 3;
        q.v += 1;
      }
      yield return 0.13f;
      P.lean = 0;
    }
    yield return 0.45f;
    if (!OnSurf || l.Count == 0) yield break;
    Bit last = l[l.Count - 1];
    c.tilt = 0;
    p.Fly(last, c.x - d * 1 * u, c.y - 8 * u, 0.5f, delegate(Bit z) { p.Kick(z, -d * 34 * s, -150 * s, -d * 300); });
    P.eyes = "big";
    yield return 1.5f;
    P.eyes = "half";
    P.ly = 0.8f;
    yield return 0.7f;
    if (!OnSurf) yield break;
    yield return Beside(last.x, 9, "walk", 0);
    if (!OnSurf) yield break;
    if (last.gone) yield break;
    yield return GrabBit(p, last, 0, U(5) / u);
    P.eyes = null;
    dir = c.x >= X ? 1 : -1;
    P.a1 = 1.6f;
    yield return 0.3f;
    P.a1 = 2.1f;
    P.f1 = 3;
    last.at = null;
    p.Fly(last, c.x, c.y - 5 * u, 0.4f, delegate(Bit z) { z.gone = true; });
    yield return 0.45f;
    c.q.a = 0;
    q.v += 2;
    P.a1 = P.f1 = 0;
    P.ly = 0;
    yield return 0.3f;
    if (!OnSurf) yield break;
    yield return Beside(c.x, 10, "walk", 1.5f * u);
    if (!OnSurf) yield break;
    yield return Grab(c);
    yield return Stow(1);
  }
  // 0 all of them, 1 the ball stops just before the pins, 2 his paw is stuck in the ball, 3 one pin wobbles
  public IEnumerator S_Bowl() {
    if (!OnSurf) yield break;
    int way = Way(4);
    IntPtr on = winH;
    yield return RoomFor(18, 116);
    if (!OnSurf) yield break;
    int d = dir;
    float x0 = X, px = X + d * 80 * u, fl = Y;
    // so much empty floor
    yield return Stand(0.8);
    P.turn = 30;
    yield return Gauge(1.9f);
    SayX("bowl.idea");
    P.eyes = "happy";
    yield return 1.7f;
    P.eyes = null;
    if (!OnSurf) yield break;
    yield return Go(px - d * 21 * u, "trot");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 44;
    yield return Fetch(1, "case");
    if (!OnSurf) yield break;
    P.hip = 2.1f;
    P.lean = 6;
    yield return 0.1f;
    Thing c = Toss(1, d * 45 * s, -110 * s, 0, 0);
    c.dir = 1;
    P.hip = 3;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    double t0 = Now;
    while (!c.rest && Now - t0 < 1.2) yield return null;
    // a kick, and ten pins hop out, each to its own place
    P.lean = -7;
    yield return 0.13f;
    P.lean = 10;
    q.v += 3;
    yield return 0.05f;
    c.tilt = 6 * d;
    yield return 0.06f;
    c.tilt = 0;
    c.q.a = 1;
    Poof(c.x, c.y, 4);
    P.lean = 0;
    Pile p = Heap(px, 0);
    p.keep = 0.9f;
    List<Bit> pins = new List<Bit>();
    int n = 0;
    for (int r = 0; r < 4; r++)
      for (int j = 0; j <= r; j++) {
        Bit b0 = p.Add("pin", c.x, fl - U(3));
        b0.z = (j - r / 2f) * 4.8f;
        b0.wait = 0.09f * n;
        b0.av = d * 360 / 0.5f;
        p.Fly(b0, px + d * (r * 3.6f + (j % 2) * 0.5f) * u, fl, 0.5f, delegate(Bit z) {
          z.tilt = 0;
          K.At(this, delegate { K.Puff(z.x, z.y, d, s); });
        });
        pins.Add(b0);
        n++;
      }
    P.ly = -0.4f;
    P.eyes = "happy";
    yield return 1.6f;
    P.eyes = null;
    P.ly = 0;
    c.q.a = 0;
    yield return 0.2f;
    yield return Go(c.x - d * 9 * u, "walk");
    if (!OnSurf) yield break;
    dir = d;
    yield return Grab(c);
    yield return Stow(1);
    if (!OnSurf) yield break;
    // the first one stands crooked. Very, very carefully
    Bit odd = pins[0];
    float out1 = 0;
    Action<float> lean = delegate(float a) {
      odd.tilt = a;
      float to = Sin2(a * Math.PI / 180) * U(4.7f);
      odd.x += to - out1;
      out1 = to;
    };
    yield return For(0.5, delegate(float k) { lean(-d * 13 * Ease(k)); });
    P.eyes = "big";
    q.v += 3;
    yield return 0.6f;
    P.eyes = "half";
    yield return Go(px - d * 11 * u, "sneak");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 48;
    P.hip = 2.2f;
    P.lean = 7;
    P.a1 = 1.0f;
    P.f1 = 1.2f;
    yield return 0.7f;
    P.f1 = 2.6f;
    yield return For(0.45, delegate(float k) { lean(-d * 13 + d * 21 * Ease(k)); });
    P.eyes = "big";
    P.a1 = 1.7f;
    P.f1 = 0.6f;
    P.q = 0.06f;
    yield return For(1.7, delegate(float k) {
      lean(d * 8 * Cos2(k * 15) * (1 - k));
      P.bx = 0.12f * Sin2(k * 60);
    });
    lean(0);
    P.bx = 0;
    yield return 0.4f;
    P.a1 = P.f1 = 0;
    P.q = 0;
    P.hip = 3;
    P.lean = 0;
    P.eyes = null;
    yield return Wipe();
    if (!OnSurf) yield break;
    if (Chance(0.7)) {
      SayX("bowl.pin");
      yield return 1.3f;
    }
    yield return Go(px - d * 30 * u, "sneak");
    if (!OnSurf) yield break;
    yield return Go(x0, "trot");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 44;
    yield return 0.3f;
    // the ball: heavy, and it has to shine
    yield return Fetch(1, "bowlball");
    q.v -= 5;
    hip.v -= 24;
    P.hip = 2.5f;
    P.lean = -5;
    P.a1 = 0.7f;
    P.f1 = 1.8f;
    yield return 0.6f;
    P.hip = 3;
    yield return Polish(3);
    if (!OnSurf) yield break;
    HashSet<Bit> hit = new HashSet<Bit>();
    int first = rnd.Next(3);
    // the first throw is only for practice. 0 = three of them, 1 = it does not even get there
    if (first < 2) {
      yield return RunUp(x0, d);
      if (!OnSurf) yield break;
      float far = Math.Abs(px - (X + d * 9 * u));
      Thing b1 = Toss(1, d * (first == 1 ? far * 0.9f * 0.55f + 7 * s : far * 0.9f + 46 * s), 0, 0, 0);
      b1.y = b1.Floor;
      b1.keep = 1;
      Bit[] some = { pins[0], pins[1], pins[3] };
      b1.onTick = delegate(Thing z) {
        foreach (Bit b0 in some)
          if (!hit.Contains(b0) && (z.x + d * U(4.2f) - b0.x) * d > 0) {
            hit.Add(b0);
            p.Kick(b0, d * Rnd(20, 50) * s, -Rnd(30, 70) * s, d * Rnd(150, 260));
            z.vx *= 0.9f;
          }
      };
      P.a1 = 0.4f;
      yield return 0.15f;
      P.f1 = 1;
      P.hip = 2.4f;
      P.eyes = "big";
      t0 = Now;
      while (Now - t0 < 7 && !b1.rest) {
        P.lx = dir;
        P.lean = 6 + 7 * Cl((float)(Now - t0) / 2, 0, 1);
        P.bx = 0.2f * Sin2(Now * 6);
        yield return null;
      }
      P.bx = 0;
      P.lx = 0;
      P.lean = 0;
      P.hip = 3;
      P.a1 = P.f1 = 0;
      P.eyes = null;
      yield return 0.8f;
      if (!OnSurf) yield break;
      P.eyes = "half";
      SayX(first == 1 ? "bowl.soft" : "bowl.some");
      yield return 1.9f;
      P.eyes = null;
      // it does not come back by itself
      b1.onTick = null;
      yield return RollTo(b1, x0 + d * 11 * u);
      if (!OnSurf) yield break;
      yield return 0.3f;
      yield return Go(b1.x - d * 11.5f * u, "walk");
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 44;
      yield return 0.2f;
      yield return Grab(b1);
      q.v -= 5;
      hip.v -= 24;
      P.hip = 2.5f;
      P.lean = -5;
      P.a1 = 0.7f;
      P.f1 = 1.8f;
      yield return 0.5f;
      P.hip = 3;
      if (!OnSurf) yield break;
      yield return Go(x0, "walk");
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 44;
      P.a1 = 0.7f;
      P.f1 = 1.8f;
      yield return 0.4f;
    }
    yield return Breath(1);
    P.a1 = 0.7f;
    P.f1 = 1.8f;
    if (!OnSurf) yield break;
    yield return RunUp(x0, d);
    if (!OnSurf) yield break;
    float len = Math.Abs(px - (X + d * 9 * u)) - 5.2f * u;
    if (hit.Contains(pins[0])) len += 3.6f * u;
    Thing ball = Toss(1, d * (way == 1 ? len * 0.9f + 9 * s : 420 * s), 0, 0, way == 2 ? 2 : 0);
    ball.y = ball.Floor;
    ball.keep = 1;
    Bit last = way == 3 ? pins[4] : null;
    ball.onTick = delegate(Thing z) {
      foreach (Bit b0 in pins)
        if (!hit.Contains(b0) && b0 != last && (z.x + d * U(4.2f) - b0.x) * d > 0 && Math.Abs(z.vx) > 26 * s) {
          hit.Add(b0);
          p.Kick(b0, d * Rnd(90, 300) * s, -Rnd(90, 320) * s, d * Rnd(160, 760));
          z.vx *= 0.94f;
        }
    };
    // he is still in it
    if (way == 2) {
      act.prio = 2;
      Lift();
      P.eyes = "big";
      P.turn = 62;
      P.a0 = 1.6f;
      P.f0 = 0;
      P.lean = 0;
      P.loaf = 1;
      q.v += 5;
      hip.v += 40;
      float ox = X - ball.x, bob = 0;
      t0 = Now;
      ball.keep = 9;
      Action hang = delegate {
        P.on1 = true;
        P.w1 = new PointF(ball.x - d * U(3.4f), ball.y - U(4.6f));
      };
      while (Now - t0 < 4 && Math.Abs(ball.vx) > 24 * s) {
        float e1 = (float)(Now - t0), k = Ease(e1 / 0.2f), sp = Math.Abs(ball.vx) / (420 * s);
        X = ball.x + Lerp(ox, -d * 12.5f * u, k);
        bob = Math.Abs(Sin2(e1 * 17)) * 2.2f * sp;
        Y = fl - bob * u;
        hang();
        flail = 0.5f;
        P.lean = 7 + 5 * Sin2(e1 * 17);
        P.a0 = 1.5f + 0.6f * Sin2(e1 * 21);
        P.ly = -0.5f;
        P.eyes = e1 > 0.5f && (ball.x - px) * d > -8 * u ? "closed" : "big";
        if (bob < 0.6f && Chance(0.6))
          K.At(this, delegate { K.Puff(X - d * 7 * u, fl, -d, s); });
        float over = X < mon.Min ? mon.Min - X : X > mon.Max ? mon.Max - X : 0;
        if (over != 0 && on == IntPtr.Zero) {
          ball.vx = 0;
          break;
        }
        if (on != IntPtr.Zero && (ball.x - SpanEnd(d)) * d > 0) {
          ball.vx = 0;
          break;
        }
        yield return null;
      }
      ball.vx = 0;
      ball.av = 0;
      Y = fl;
      hang();
      P.lean = 0;
      P.a0 = -0.6f;
      P.q = -0.16f;
      q.v -= 5;
      P.eyes = "x";
      yield return 0.9f;
      P.eyes = "half";
      yield return 0.7f;
      float hx = X;
      Thing late = Air("pin", hx - d * 6 * u, fl - 62 * u, 2);
      late.Throw(d * 9 * s, 60 * s, 300);
      bool struck = false;
      t0 = Now;
      while (Now - t0 < 1.5 && !struck) {
        if (late.y > Head.y) struck = true;
        if (Now - t0 > 0.15) P.eyes = "big";
        yield return null;
      }
      Bonk(1);
      late.Throw(-d * 60 * s, -170 * s, -d * 400);
      yield return 1.1f;
      // up again, the ball comes along
      if (!Down1(on, 0)) yield break;
      act.prio = 1;
      P.on1 = false;
      {
        V bg = ball.At(ball.p.gx, ball.p.gy, 0);
        float bt = dir * ball.tilt;
        Look bq = Catch(ball, 1);
        Grown(bq, bg, bt);
      }
      P.loaf = 0;
      P.q = 0;
      P.a0 = 0;
      P.a1 = 0.2f;
      P.f1 = 2;
      q.v += 4;
      yield return 0.5f;
      P.eyes = null;
      P.a1 = 1.1f;
      P.turn = 36;
      P.ly = 0.4f;
      yield return 0.7f;
      SayX("bowl.stuck");
      yield return 1.6f;
      for (int i = 0; i < 4; i++) {
        P.f1 = 3;
        P.a1 = 1.9f;
        P.lean = -7;
        P.eyes = "strain";
        yield return 0.15f;
        P.f1 = 0.5f;
        P.a1 = 0.3f;
        P.lean = 9;
        q.v -= 3;
        yield return i == 1 ? 0.7f : 0.15f;
      }
      if (!OnSurf) yield break;
      Thing b2 = Toss(1, -d * 90 * s, -470 * s, 0, 2);
      q.v += 5;
      P.a1 = 2.3f;
      P.lean = 0;
      P.eyes = "big";
      t0 = Now;
      while (Now - t0 < 1.3 && !(b2.vy > 0 && b2.y > fl - 14 * u)) {
        LookAt(b2.x, b2.y, false);
        yield return null;
      }
      P.a1 = 0;
      Quake(b2.x, fl, 0.9f);
      while (surf == "air") yield return null;
      P.eyes = null;
      dir = -d;
      P.turn = 40;
      P.ly = 0.6f;
      yield return 0.7f;
      yield return Shrug();
      P.ly = 0;
      if (!OnSurf) yield break;
      P.eyes = "happy";
      yield return Strut(1.0f);
      if (!OnSurf) yield break;
      if (!late.gone) {
        Bit lb = p.Add("pin", late.x, late.y);
        lb.tilt = late.tilt;
        lb.rest = true;
        pins.Add(lb);
        late.End();
        stuff.Remove(late);
      }
      yield return Beside(b2.x, 11, "walk", 0);
      if (!OnSurf || b2.gone) yield break;
      yield return 0.3f;
      yield return Grab(b2);
      q.v -= 4;
      hip.v -= 20;
      P.eyes = "half";
      yield return 0.7f;
      P.eyes = null;
      yield return Stow(1);
      if (!OnSurf) yield break;
      yield return PinsIn(p, pins, px, d, fl);
      yield break;
    }
    P.a1 = 0.4f;
    yield return 0.15f;
    P.f1 = 1;
    P.lean = 6;
    P.hip = 2.4f;
    P.eyes = "big";
    t0 = Now;
    while (Now - t0 < 5 && ball.fall && (hit.Count < 10 && Now - t0 < 0.9 || Now - t0 < 1.2)
        && !(way == 1 && ball.rest)) {
      P.lx = dir;
      P.lean = 6 + 6 * Cl((float)(Now - t0), 0, 1);
      yield return null;
    }
    if (way == 0) {
      yield return 0.9f;
      P.lean = 0;
      P.hip = 3;
      P.lx = 0;
      P.eyes = "star";
      yield return 0.7f;
      SayX(first == 0 ? "bowl.spare" : "bowl.all");
      yield return Hooray(3);
      yield return Strut(1.4f);
      if (OnSurf) yield return Bow();
    }
    // so close. He walks over and helps with a bit of wind
    else if (way == 1) {
      t0 = Now;
      while (!ball.rest && Now - t0 < 2) yield return null;
      P.lean = 0;
      P.hip = 3;
      P.lx = 0;
      yield return 0.9f;
      P.eyes = "grumpy";
      yield return 0.8f;
      P.eyes = null;
      yield return Go(ball.x - d * 12 * u, "walk");
      if (!OnSurf) yield break;
      P.turn = 48;
      P.ly = 0.7f;
      yield return 0.7f;
      P.lx = -dir;
      P.turn = 10;
      yield return 0.6f;
      P.turn = 56;
      P.lx = 0;
      P.ly = 0;
      P.q = 0.2f;
      P.lean = -9;
      P.eyes = "closed";
      yield return 0.75f;
      P.q = -0.09f;
      P.lean = 11;
      P.mouth = "o";
      P.eyes = "strain";
      Gust(7, d);
      yield return 0.18f;
      int m = 0;
      foreach (Bit b0 in pins) {
        if (hit.Contains(b0)) continue;
        p.Kick(b0, d * 16 * s, 0, d * (m == 0 ? 105 : 190));
        hit.Add(b0);
        m++;
        Gust(1, d);
        yield return m == 1 ? 0.3f : 0.08f;
      }
      P.mouth = null;
      P.q = 0;
      P.lean = 0;
      P.eyes = "big";
      yield return 0.8f;
      P.eyes = null;
      yield return LookTwice(K.cur.X, K.cur.Y);
      P.eyes = "sly";
      SayX("bowl.wind");
      yield return 1.8f;
      P.eyes = null;
      yield return Dusting();
      yield return Strut(0.8f);
    }
    // one is still thinking about it
    else {
      yield return 0.5f;
      t0 = Now;
      float bx0 = last.x;
      while (Now - t0 < 4.6) {
        float e = (float)(Now - t0), a = 17 * Sin2(e * 4.4) * Cl(1.15f - e / 4.6f, 0, 1);
        last.tilt = a;
        last.x = bx0 + Sin2(a * Math.PI / 180) * U(4.7f);
        P.lean = 6 + a * d * 0.9f;
        P.bx = a * 0.05f;
        P.lx = dir;
        P.eyes = "big";
        yield return null;
      }
      last.tilt = 0;
      last.x = bx0;
      P.lean = 0;
      P.bx = 0;
      P.lx = 0;
      P.hip = 3;
      yield return 0.7f;
      P.eyes = "grumpy";
      SayX("bowl.last");
      yield return 1.6f;
      if (!OnSurf) yield break;
      yield return Go(last.x - d * 24 * u, "walk");
      if (!OnSurf) yield break;
      dir = d;
      P.eyes = "grumpy";
      yield return 0.5f;
      P.hip = 1.7f;
      P.q = -0.1f;
      yield return 0.2f;
      P.hip = 3;
      P.q = 0;
      Hop(13);
      while (surf == "air") yield return null;
      Quake(X, Y, 0.7f);
      p.Kick(last, d * 12 * s, -40 * s, d * 120);
      hit.Add(last);
      while (surf == "air") yield return null;
      yield return 0.8f;
      P.eyes = "happy";
      yield return Hooray(2);
    }
    P.eyes = null;
    if (!OnSurf) yield break;
    yield return PinsIn(p, pins, px, d, fl);
    if (!OnSurf || ball.gone) yield break;
    if (Math.Abs(ball.x - X) < 260 * u && ball.x > SurfMin() && ball.x < SurfMax()) {
      yield return Beside(ball.x, 11, "trot", 0);
      if (!OnSurf || ball.gone) yield break;
      yield return Grab(ball);
      q.v -= 4;
      hip.v -= 20;
      P.lean = -4;
      yield return 0.5f;
      P.lean = 0;
      yield return Stow(1);
    }
  }
  float SpanEnd(int d) { return d > 0 ? SurfMax() : SurfMin(); }

  // ================= toast =================
  // wipes his mouth and pats his belly
  IEnumerator Belly(float sec) {
    P.turn = 16;
    P.eyes = "happy";
    for (int i = 0; i < 3; i++) {
      HandTo(3 + i % 2 * 2.4f, -4.6f);
      yield return 0.12f;
    }
    yield return For(sec, delegate(float k) {
      HandTo(4.6f, 0.4f + 0.7f * Sin2(k * sec * 22));
      P.q = -0.02f;
    });
    P.on1 = P.front = false;
    P.q = 0;
    P.eyes = null;
  }
  void Whiff(Thing t, float up) {
    K.At(this, delegate {
      PFx f = K.Fx("smoke", t.x + Rnd(-3, 3) * u, t.y - U(up));
      f.vy = -Rnd(12, 20) * s;
      f.life = Rnd(0.9, 1.5);
      f.size = 0.4f;
    });
  }
  // 0 catches both without looking, 1 one lands on his head and becomes a hat, 2 it leaves through the top of the screen
  public IEnumerator S_Toast() {
    if (!OnSurf) yield break;
    int way = Way(3);
    yield return RoomFor(30, 46);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y;
    double t0;
    // his belly has an idea
    P.turn = 14;
    P.ly = 0.8f;
    yield return For(0.9, delegate(float k) { P.q = 0.03f * Sin2(k * 40); });
    P.q = 0;
    P.eyes = "big";
    yield return 0.5f;
    P.eyes = null;
    P.ly = 0;
    yield return For(1.2, delegate(float k) { HandTo(4.6f, 0.4f + 0.7f * Sin2(k * 26)); });
    P.on1 = P.front = false;
    SayX("toast.idea");
    yield return 1.8f;
    if (!OnSurf) yield break;
    dir = d;
    Thing t = Put("toaster", X + d * 24 * u, 0);
    t.dir = -d;
    t.q.a = -5;
    t.q.n = 2;
    yield return Unpack(t);
    if (!OnSurf) yield break;
    yield return Beside(t.x, 16, "walk", 0);
    if (!OnSurf) yield break;
    d = dir;
    P.a1 = 1.2f;
    P.f1 = 3;
    for (int i = 0; i < 2; i++) {
      P.a1 = 1.5f;
      yield return 0.13f;
      P.a1 = 1.0f;
      t.tilt = 1.5f * d;
      yield return 0.07f;
      t.tilt = 0;
      yield return 0.1f;
    }
    P.a1 = P.f1 = 0;
    yield return 0.3f;
    for (int i = 0; i < (way == 0 ? 2 : 1); i++) {
      if (i == 0) {
        yield return Fetch(1, "toast");
        P.ly = 0.2f;
        yield return 0.8f;
        P.ly = 0;
      } else {
        Take(1, "toast");
        P.a1 = 0.6f;
        P.f1 = 1;
        yield return 0.3f;
      }
      P.a1 = 2.1f;
      P.f1 = 3;
      P.lean = 6;
      yield return 0.3f;
      Empty(1);
      t.q.n = 1 - i;
      t.q.a = 1.5f;
      q.v -= 2;
      yield return 0.05f;
      t.q.a = 0;
      yield return 0.35f;
    }
    // lever down
    P.a1 = 1.4f;
    P.lean = 9;
    yield return 0.25f;
    P.a1 = 0.2f;
    P.hip = 2.3f;
    q.v -= 3;
    yield return For(0.09, delegate(float k) { t.q.a = -5 * k; });
    t.q.b = 1;
    t.tilt = -2 * d;
    yield return 0.05f;
    t.tilt = 0;
    P.hip = 3;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    yield return 0.5f;
    SayX("toast.wait");
    yield return 1.0f;
    // now he has to wait, and that is the hard part
    yield return Await(t.x, t.y - U(6), 4.2f);
    if (!OnSurf) yield break;
    Whiff(t, 11);
    yield return 0.3f;
    P.turn = 46;
    P.ly = 0.3f;
    P.lean = 13;
    P.hip = 2.4f;
    P.bx = 0.5f * dir;
    yield return 1.5f;
    P.lean = 0;
    P.hip = 3;
    P.bx = 0;
    P.ly = 0;
    yield return 0.3f;
    Whiff(t, 11);
    if (way == 0) {
      P.turn = 8;
      yield return 0.3f;
      yield return Whistle(2.2f);
      Whiff(t, 11);
      P.lx = -0.8f * dir;
      yield return 0.8f;
      P.lx = 0;
    }
    // knocks: hello?
    else if (way == 1) {
      yield return RoundIt(t, 17);
      if (!OnSurf) yield break;
      d = dir;
      Whiff(t, 11);
      P.a1 = 1.2f;
      P.f1 = 3;
      yield return 0.2f;
      for (int i = 0; i < 3; i++) {
        P.a1 = 1.6f;
        yield return 0.12f;
        P.a1 = 1.1f;
        t.tilt = 1.5f * d;
        yield return 0.06f;
        t.tilt = 0;
        yield return 0.14f;
      }
      P.a1 = P.f1 = 0;
      P.eyes = "half";
      yield return 0.9f;
      P.eyes = null;
    } else {
      yield return SitDown(false);
      P.turn = 24;
      t0 = Now;
      while (Now - t0 < 4.6) {
        float e = (float)(Now - t0);
        P.eyes = e < 1 ? null : e < 2.4f ? "half" : "sleep";
        P.lean = e < 1.4f ? 0 : 5 * Ease((e - 1.4f) / 1.5f) + 1.5f * Sin2(e * 1.7f);
        P.ly = 0.4f;
        P.q = -0.03f + 0.03f * Sin2(e * 2.2f);
        if (Chance(0.012)) Whiff(t, 11);
        if (e > 2.6f && Chance(0.03)) {
          V hz = OnBody(6, -9);
          K.Zed(this, hz.x, hz.y);
        }
        if (!OnSurf) yield break;
        yield return null;
      }
      P.q = 0;
      P.ly = 0;
    }
    if (way != 2) {
      P.turn = 46;
      P.ly = 0.3f;
      P.lean = 13;
      P.hip = 2.4f;
      P.bx = 0.5f * dir;
    }
    yield return For(0.9, delegate(float k) { t.q.c = k; });
    if (way != 2) P.eyes = "big";
    yield return For(0.35, delegate(float k) { t.q.c = 1.6f; });
    // and out
    t.q.c = 0;
    t.q.b = 0;
    t.q.n = 2;
    t.Throw(0, -80 * s, 0);
    act.prio = 1;
    Poof(t.x, t.y - U(9), 4);
    P.sit = 0;
    P.lean = 0;
    P.hip = 3;
    P.bx = 0;
    P.ly = -0.6f;
    P.eyes = "big";
    float sy = t.y - U(12);
    q.v += 6;
    if (OnSurf) {
      VX = -d * 60 * s;
      Hop(9);
    }
    if (way == 0) {
      Thing a = Air("toast", t.x - d * U(1.5f), sy, 2), b = Air("toast", t.x + d * U(1.5f), sy, 2);
      a.walls = b.walls = false;
      b.q.seed = 5;
      float T1 = 1.15f, T2 = 1.55f;
      float hx = X - d * 6 * u, hy = fl - 8.2f * u, hx2 = X + d * 5.5f * u;
      a.Throw((hx - a.x) / T1, (hy - a.y) / T1 - 500 * s * T1, 540 * -d);
      b.Throw((hx2 - b.x) / T2, (hy - b.y) / T2 - 500 * s * T2, 700 * -d);
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      t0 = Now;
      P.eyes = null;
      yield return 0.12f;
      P.turn = 6;
      P.eyes = "sly";
      P.ly = 0;
      P.a0 = 1.5f;
      P.f0 = 0;
      yield return While(delegate { return a.y < Hand(0).y - 3 * u && !a.rest && a.fall; }, 1.4);
      if (!OnSurf) yield break;
      Catch(a, 0).yaw = 70;
      q.v -= 4;
      P.a0 = 0.9f;
      yield return 0.05f;
      P.a1 = 1.5f;
      yield return While(delegate { return b.y < Hand(1).y - 3 * u && !b.rest && b.fall; }, 1.2);
      if (!OnSurf) yield break;
      Catch(b, 1).yaw = 70;
      q.v -= 4;
      P.a1 = 0.9f;
      yield return 0.6f;
      P.eyes = "wink";
      SayX("toast");
      yield return 1.7f;
      P.eyes = null;
      yield return SitDown(false);
      P.turn = 14;
      Look l = hold[1];
      for (int i = 0; i < 4; i++) {
        P.eyes = "happy";
        HandTo(3.2f, -5.4f);
        yield return 0.2f;
        if (i < 3) l.b = i + 1;
        Bits(4, "#D98F45");
        q.v -= 3;
        if (i == 3) {
          Empty(1);
          P.on1 = P.front = false;
          yield return Chew(1.2f);
        } else {
          P.on1 = P.front = false;
          P.a1 = 0.7f;
          P.f1 = 1.4f;
          yield return Chew(1.0f);
          P.eyes = null;
          yield return Rnd(0.4, 1.1);
        }
      }
      // the other one is for the owner. No? Fine
      LookCursor(true);
      P.eyes = null;
      P.a0 = 1.7f;
      yield return 0.6f;
      SayX("toast.you");
      yield return 2.4f;
      P.lx = P.ly = 0;
      P.eyes = "half";
      yield return 0.5f;
      yield return Shrug();
      P.eyes = null;
      P.a0 = 1.2f;
      P.f0 = 2;
      P.mouth = "open";
      P.lean = 5;
      yield return 0.25f;
      Empty(0);
      P.a0 = P.f0 = 0;
      Bits(7, "#D98F45");
      P.lean = 0;
      P.eyes = "happy";
      yield return Chew(1.6f);
      yield return Gulp();
      yield return Belly(1.4f);
      yield return StandUp();
    } else if (way == 1) {
      Thing a = new Thing(this, "toast", t.x, sy, 12);
      a.walls = false;
      float T1 = 1.0f;
      a.Throw((X - d * 3 * u - a.x) / T1, (fl - 14 * u - a.y) / T1 - 500 * s * T1, 450 * -d);
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      P.eyes = "big";
      t0 = Now;
      while (a.y < Head.y + U(3.2f) && Now - t0 < 1.6 && a.fall) {
        LookAt(a.x, a.y, false);
        a.vx += ((X - a.x) * 6 - a.vx) * Math.Min(1, K.dtNow * 6);
        yield return null;
      }
      if (!OnSurf) yield break;
      bool worn = true;
      a.fall = false;
      a.vx = a.vy = 0;
      a.py = 0;
      a.q.n = 2;
      Spring wob = new Spring(0);
      wob.v = 260;
      a.onTick = delegate(Thing z) {
        if (!worn) return;
        V hd = Head;
        z.q.outw = 84;
        z.x = hd.x;
        z.y = hd.y + U(0.4f);
        z.tilt = wob.To(rot.x, 4, 0.25f, K.dtNow);
        z.Facing(0);
        z.shadow = 0;
      };
      q.v -= 6;
      P.eyes = "closed";
      yield return 0.8f;
      P.eyes = null;
      P.turn = 6;
      P.ly = -1;
      yield return 1.0f;
      P.ly = 0;
      P.eyes = "happy";
      HandTo(5, -8.6f);
      yield return 0.3f;
      wob.v = 90;
      yield return 0.4f;
      P.on1 = P.front = false;
      SayX("toast.hat");
      yield return 1.6f;
      yield return Strut(0.9f);
      if (!OnSurf) yield break;
      // it suits him. Everybody has to see it, from both sides
      float c0 = X;
      int w0 = dir;
      yield return Go(Room(c0 - d * 34 * u), "walk");
      if (!OnSurf) yield break;
      P.turn = 10;
      yield return Strut(1.0f);
      if (!OnSurf) yield break;
      wob.v = 70;
      yield return Go(Room(c0 - d * 4 * u), "walk");
      if (!OnSurf) yield break;
      P.turn = 10;
      P.eyes = "wink";
      yield return 0.9f;
      P.eyes = null;
      wob.v = 70;
      yield return Go(Room(X - d * 18 * u), "walk");
      if (!OnSurf) yield break;
      // and then it smells so good
      P.turn = 12;
      P.eyes = "half";
      P.ly = -0.9f;
      yield return 0.8f;
      P.lx = 0.7f;
      yield return 0.4f;
      P.lx = -0.7f;
      yield return 0.4f;
      P.lx = P.ly = 0;
      LookCursor(true);
      yield return 0.5f;
      P.eyes = "closed";
      P.hip = 2.5f;
      P.lean = 17;
      yield return 0.35f;
      worn = false;
      a.py = -4.5f;
      a.q.outw = 0;
      a.shadow = -1;
      int g = dir;
      a.Throw(g * 40 * s, -120 * s, g * 300);
      P.mouth = "open";
      P.eyes = "big";
      yield return 0.16f;
      V m = OnBody(7, -5);
      t0 = Now;
      while (Now - t0 < 0.5 && a.y - U(4.5f) < m.y) {
        m = OnBody(7, -5);
        yield return null;
      }
      if (!OnSurf) yield break;
      a.End();
      stuff.Remove(a);
      P.lean = 0;
      P.hip = 3;
      Bits(9, "#D98F45");
      q.v -= 4;
      P.eyes = "happy";
      yield return Chew(1.8f);
      yield return Gulp();
      yield return Belly(1.4f);
    } else {
      Thing a = Air("toast", t.x, sy, 2);
      a.walls = false;
      a.Throw(0, -(float)Math.Sqrt(2 * 1000 * s * (sy - mon.scr.Top + 60 * u)), 320);
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      t0 = Now;
      while (Now - t0 < 1.4) {
        if (a.y < mon.scr.Top - 24 * u) {
          a.fall = false;
          a.vy = 0;
          a.y = mon.scr.Top - 60 * u;
        }
        LookAt(a.x, Math.Max(mon.scr.Top, a.y), false);
        yield return null;
      }
      a.fall = false;
      a.y = mon.scr.Top - 60 * u;
      P.eyes = null;
      P.ly = -1;
      yield return 1.2f;
      SayX("toast.gone");
      yield return 1.6f;
      P.ly = 0;
      if (!OnSurf) yield break;
      yield return Stand(1.6);
      if (!OnSurf) yield break;
      P.ly = -1;
      yield return 0.8f;
      P.ly = 0;
      yield return Shrug();
      if (!OnSurf) yield break;
      P.turn = 12;
      yield return SitDown(false);
      P.turn = 20;
      a.fall = false;
      a.x = X + dir * 1 * u;
      a.y = mon.scr.Top - 30 * u;
      t0 = Now;
      while (Now - t0 < 3.4) {
        tap = 0.7f * Math.Max(0, Sin2((Now - t0) * 9));
        P.lx = Sin2((Now - t0) * 1.9);
        yield return null;
      }
      tap = 0;
      P.lx = 0;
      a.q.b = 2;
      a.vy = 380 * s;
      a.vx = 0;
      a.fall = true;
      t0 = Now;
      while (Now - t0 < 3 && a.y < Head.y + U(1)) yield return null;
      Bonk(1.1f);
      a.Throw(dir * 95 * s, -190 * s, 500 * dir);
      yield return 0.9f;
      yield return StandUp();
      if (!OnSurf) yield break;
      P.eyes = "big";
      yield return Beside(a.x, 11, "walk", 0);
      if (!OnSurf || a.gone) yield break;
      yield return Grab(a);
      P.a1 = 1.3f;
      P.f1 = 2.4f;
      P.ly = 0.2f;
      yield return 0.7f;
      hold[1].ang = 14;
      yield return 0.6f;
      hold[1].ang = 0;
      P.eyes = "half";
      yield return 0.5f;
      P.ly = -1;
      P.eyes = "grumpy";
      P.turn = 14;
      SayX("toast.bite");
      P.a0 = 2.2f;
      yield return For(1.7, delegate(float k) { P.f0 = 1.2f * Sin2(k * 50) * (k < 0.6f ? 1 : 0); });
      P.a0 = P.f0 = 0;
      P.ly = 0;
      P.eyes = null;
      yield return 0.6f;
      HandTo(3.2f, -5.4f);
      yield return 0.2f;
      Empty(1);
      P.on1 = P.front = false;
      Bits(6, "#D98F45");
      P.eyes = "happy";
      yield return Chew(1.6f);
      yield return Gulp();
      yield return Belly(1.0f);
      P.ly = -0.9f;
      P.eyes = "half";
      yield return 0.7f;
      P.ly = 0;
    }
    P.a0 = P.a1 = 0;
    P.eyes = null;
    if (!OnSurf || t.gone) yield break;
    yield return Beside(t.x, 16, "walk", 0);
    if (!OnSurf) yield break;
    yield return 0.3f;
    for (int i = 0; i < 3; i++) {
      P.a1 = 1.4f;
      P.f1 = 3;
      yield return 0.1f;
      P.a1 = 0.9f;
      P.lean = 4;
      t.tilt = 2 * d;
      if (i > 0)
        K.At(this, delegate {
          for (int j = 0; j < 3; j++) {
            PFx f = K.Fx("crumb", t.x + Rnd(-5, 5) * u, t.y - 1 * u);
            f.vx = Rnd(-30, 30) * s;
            f.vy = -30 * s;
            f.g = 500 * s;
            f.life = 0.6f;
            f.floor = t.y - 1;
            f.col = Ink.H("#9A5A24");
          }
        });
      yield return 0.07f;
      t.tilt = 0;
      P.lean = 0;
      yield return 0.12f;
    }
    P.a1 = P.f1 = 0;
    yield return 0.3f;
    yield return Pack(t);
    yield return 0.3f;
  }

  // ================= the rake =================
  // the teeth go down, the handle comes up and meets his face. rk lies with the handle in the direction w
  IEnumerator RakeUp(Thing rk, int w, float hard) {
    float a0 = rk.tilt;
    double t0 = Now;
    while (Now - t0 < 0.17) {
      float k = (float)((Now - t0) / 0.17);
      rk.tilt = Lerp(w * 90, -w * 7, k * k);
      yield return null;
    }
    rk.tilt = -w * 7;
    Bonk(hard);
    VX = -w * 95 * s * hard;
    P.lean = -15 * hard;
    P.a0 = P.a1 = 1.4f;
    K.At(this, delegate {
      V m = OnBody(7, -7);
      K.Spark(m.x, m.y, 5);
    });
    yield return 0.09f;
  }
  IEnumerator RakeDown(Thing rk, int w) {
    double t0 = Now;
    float v = 0, a = rk.tilt;
    int n = 0;
    while (Now - t0 < 1.1) {
      float dt = K.dtNow;
      v += 620 * dt * Sin2(Math.Max(0.12, Math.Abs(a) * Math.PI / 180));
      a += w * v * dt;
      if (a * w >= 90) {
        a = w * 90;
        v = -v * 0.32f;
        n++;
        if (n == 1)
          K.At(this, delegate { K.Dust(rk.x + w * 10 * u, rk.y, 3, s); });
        if (n > 2) break;
      }
      rk.tilt = a;
      yield return null;
    }
    rk.tilt = w * 90;
  }
  // a leaf comes sailing down to x and lies there
  class Sail {
    public Bit b;
    public float x, ph, wait, v;
  }
  // its place in the heap
  static float LeafRow(int i, out float ox) {
    int[] rows = { 9, 8, 6, 4, 2 };
    int r = 0;
    while (r < rows.Length - 1 && i >= rows[r]) {
      i -= rows[r];
      r++;
    }
    ox = (i - (rows[r] - 1) / 2f) * 2.5f + (r % 2) * 0.5f;
    return r * 1.45f;
  }
  // rakes everything between here and there into the heap: he walks, the leaves go along in front of the rake
  IEnumerator RakeTo(List<Bit> leaves, float hx, float from, float fl, int side) {
    int d = side;
    float reach = 14 * u;
    yield return Go(from - d * reach, "trot");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 46;
    P.a1 = 0.5f;
    P.f1 = 3;
    yield return 0.25f;
    // one stroke after the other
    while ((hx - d * 9 * u - (X + d * reach)) * d > 2 * u && OnSurf) {
      float x1 = X, step = Math.Min(9 * u, Math.Abs(hx - d * 9 * u - (X + d * reach)));
      P.lean = 10;
      P.f1 = 3;
      P.hip = 2.6f;
      double t0 = Now;
      while (Now - t0 < 0.42) {
        float k = Ease((float)((Now - t0) / 0.42)), rx = X + d * reach;
        VX = 0;
        X = x1 + d * step * k;
        for (int i = 0; i < leaves.Count; i++) {
          Bit b = leaves[i];
          if ((b.x - rx) * d < 0 && (b.x - rx) * d > -14 * u) {
            b.x = rx + d * (i % 4) * 0.8f * u;
            b.y = fl - (i % 3) * 1.1f * u;
            b.tilt += d * 9;
          }
        }
        yield return null;
      }
      P.lean = -3;
      P.f1 = 0.8f;
      P.hip = 3;
      q.v += 1.5f;
      yield return 0.26f;
    }
    P.lean = 0;
    P.f1 = 1.4f;
  }
  // 0 jumps over it, straight onto the other end, 1 a whole row of them, 2 catches it. Once
  public IEnumerator S_Rake() {
    if (!OnSurf) yield break;
    int way = Way(3);
    IntPtr on = winH;
    yield return RoomFor(48, way == 1 ? 134 : 74);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, hx = X, x0 = X;
    double t1;
    // leaves come sailing down. One, and then a lot
    Pile lv = Heap(X, 2);
    lv.keep = 0.3f;
    List<Bit> leaves = new List<Bit>();
    List<Sail> sails = new List<Sail>();
    const int N = 28;
    for (int i = 0; i < N; i++) {
      Sail q0 = new Sail();
      q0.x = hx + (((i * 0.618f) % 1) * 2 - 1) * 33 * u;
      q0.ph = Rnd(0, 6);
      q0.wait = i == 0 ? 0 : 1.2f + 0.08f * i;
      q0.v = Rnd(46, 62) * u;
      Bit b = lv.Add("leaf", q0.x, mon.scr.Top - 10 * u);
      if (fl - b.y > 150 * u) b.y = fl - 150 * u;
      b.q.seed = rnd.Next(1000);
      b.rest = true;
      q0.b = b;
      leaves.Add(b);
      sails.Add(q0);
    }
    Action<Pile, float> sail = delegate(Pile z, float dt) {
      foreach (Sail q0 in sails) {
        Bit b = q0.b;
        if (b.gone || q0.v <= 0) continue;
        if (q0.wait > 0) {
          q0.wait -= dt;
          continue;
        }
        q0.ph += dt * 2.6f;
        b.y += q0.v * (0.7f + 0.5f * Math.Abs(Cos2(q0.ph))) * dt;
        b.x = q0.x + 5 * u * Sin2(q0.ph);
        b.tilt = 34 * Cos2(q0.ph);
        if (b.y >= fl) {
          b.y = fl;
          b.tilt = 0;
          q0.v = 0;
        }
      }
    };
    lv.onTick = sail;
    P.turn = 16;
    P.ly = -1;
    t1 = Now;
    while (Now - t1 < 1.8) {
      Bit b = leaves[0];
      LookAt(b.x, b.y, false);
      P.eyes = Now - t1 < 1.2 ? null : "happy";
      yield return null;
    }
    P.eyes = "big";
    t1 = Now;
    while (Now - t1 < 4.4) {
      bool air = false;
      foreach (Sail q0 in sails) if (q0.v > 0) air = true;
      P.ly = -0.9f;
      P.lx = 0.8f * Sin2((Now - t1) * 2.6);
      if (!air) break;
      yield return null;
    }
    P.ly = 0.8f;
    P.lx = -0.8f;
    yield return 0.5f;
    P.lx = 0.8f;
    yield return 0.5f;
    P.lx = P.ly = 0;
    P.eyes = "half";
    if (!OnSurf) yield break;
    SayX("rake.idea");
    yield return 1.8f;
    P.eyes = null;
    // well, then
    dir = d;
    yield return Fetch(1, "rake");
    if (!OnSurf) yield break;
    q.v += 3;
    yield return 0.3f;
    yield return RakeTo(leaves, hx, hx - d * 34 * u, fl, d);
    if (!OnSurf) yield break;
    yield return Go(hx - d * 24 * u, "walk");
    yield return Go(hx + d * 50 * u, "trot");
    if (!OnSurf) yield break;
    P.a1 = 0.6f;
    P.f1 = 1;
    yield return RakeTo(leaves, hx, hx + d * 34 * u, fl, -d);
    if (!OnSurf) yield break;
    // a pat, and it is a real heap
    lv.onTick = null;
    for (int i = 0; i < leaves.Count; i++) {
      float ox, oy = LeafRow(i, out ox);
      Bit b = leaves[i];
      b.q.ang = 0;
      lv.Fly(b, hx + ox * u, fl - oy * u, 0.26f + 0.008f * i, null);
    }
    P.f1 = 3;
    P.lean = 9;
    yield return 0.12f;
    P.f1 = 1;
    P.lean = 0;
    q.v += 2;
    yield return 0.7f;
    yield return Wipe();
    P.turn = 40;
    P.eyes = "happy";
    SayX("rake.heap");
    yield return 1.9f;
    P.eyes = null;
    if (!OnSurf) yield break;
    // done with raking: down it goes, whichever way it falls
    yield return Go(hx + d * 27 * u, "walk");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 46;
    P.a1 = 0.8f;
    P.f1 = 1.2f;
    yield return 0.3f;
    Empty(1);
    P.a1 = P.f1 = 0;
    Thing rk = Put("rake", X + d * 15 * u, 2);
    rk.py = 0;
    rk.dir = d;
    rk.Facing(d * rk.view);
    rk.tilt = -d * 4;
    P.eyes = "happy";
    yield return RakeDown(rk, d);
    if (!OnSurf) yield break;
    P.eyes = null;
    yield return Dusting();
    dir = -d;
    P.turn = 40;
    yield return 0.2f;
    P.mouth = "o";
    Note(X - d * 7 * u, Y - 12 * u, -d * 12 * s);
    yield return Go(X - d * 7 * u, "walk");
    P.mouth = null;
    if (!OnSurf) yield break;
    P.eyes = "star";
    yield return 0.7f;
    P.eyes = null;
    // but there is one more, far over there
    float ex = way == 1 ? rk.x + d * 91 * u : rk.x + d * 33 * u;
    ex = Room(ex);
    Bit one = lv.Add("leaf", ex, fl - 120 * u);
    one.q.seed = rnd.Next(1000);
    one.rest = true;
    Sail so = new Sail();
    so.b = one;
    so.x = ex;
    so.v = 60 * u;
    sails.Clear();
    sails.Add(so);
    lv.onTick = sail;
    dir = d;
    P.turn = 40;
    t1 = Now;
    while (Now - t1 < 4 && so.v > 0) {
      LookAt(one.x, one.y, false);
      if (Now - t1 > 0.8) P.eyes = "half";
      yield return null;
    }
    P.lx = P.ly = 0;
    yield return 0.4f;
    P.eyes = null;
    if (!OnSurf) yield break;
    yield return Go(rk.x - d * 5.5f * u, "trot");
    if (!OnSurf) yield break;
    P.ly = 0;
    yield return RakeUp(rk, d, 1);
    IEnumerator dn = RakeDown(rk, d);
    t1 = Now;
    while (dn.MoveNext()) {
      if (Now - t1 > 0.5) {
        P.lean = 0;
        P.a0 = P.a1 = 0;
      }
      yield return null;
    }
    if (!OnSurf) yield break;
    P.lean = 0;
    P.a0 = P.a1 = 0;
    yield return 0.5f;
    yield return Shake();
    P.eyes = "grumpy";
    dir = d;
    P.turn = 44;
    P.ly = 0.8f;
    yield return 1.2f;
    P.ly = 0;
    // over it in one great leap. Onto the end of the handle
    if (way == 0) {
      P.eyes = "half";
      yield return 0.4f;
      P.eyes = "sly";
      yield return 0.6f;
      P.eyes = null;
      yield return Go(X - d * 9 * u, "walk");
      if (!OnSurf) yield break;
      dir = d;
      yield return Breath(1);
      yield return Windup(1);
      if (!OnSurf) yield break;
      act.prio = 2;
      Lift();
      yield return Sky(rk.x + d * 15.5f * u, fl, 22, delegate(float k) {
        P.eyes = "happy";
        P.a0 = P.a1 = 2;
        P.tuck = k < 0.7f ? 0.9f : 0;
      });
      if (!Down1(on, 4)) yield break;
      act.prio = 1;
      P.a0 = P.a1 = 0;
      P.turn = 14;
      // now the teeth come up, over the other end
      t1 = Now;
      float bx = rk.x, L = 19 * UK * u;
      while (Now - t1 < 0.24) {
        float k = (float)((Now - t1) / 0.24), a = 82 * k * k;
        rk.tilt = d * (90 + a);
        float r = a * 0.01745f;
        rk.x = bx + d * L * (1 - Cos2(r));
        rk.y = fl - L * Sin2(r);
        yield return null;
      }
      Bonk(1.1f);
      VX = d * 80 * s;
      P.lean = 12;
      yield return 0.25f;
      t1 = Now;
      float a1 = 82, v = 0;
      while (Now - t1 < 0.7 && a1 > 0) {
        v += 700 * K.dtNow;
        a1 = Math.Max(0, a1 - v * K.dtNow);
        float r = a1 * 0.01745f;
        rk.tilt = d * (90 + a1);
        rk.x = bx + d * L * (1 - Cos2(r));
        rk.y = fl - L * Sin2(r);
        if (Now - t1 > 0.3) P.lean = 0;
        yield return null;
      }
      rk.tilt = d * 90;
      rk.x = bx;
      rk.y = fl;
      K.At(this, delegate { K.Dust(bx, fl, 4, s); });
      P.lean = 0;
      yield return 0.6f;
      P.eyes = null;
      yield return LookTwice(K.cur.X, K.cur.Y);
      P.eyes = "sad";
      SayX("rake");
      yield return 2.0f;
      P.eyes = null;
    }   // more of them. He knows what is coming, and goes through with it
    else if (way == 1) {
      List<Thing> row = new List<Thing>();
      for (int i = 0; i < 5; i++) {
        Thing r1 = Put("rake", rk.x + d * (16 + i * 14.5f) * u, 2);
        r1.py = 0;
        r1.dir = d;
        r1.Facing(d * r1.view);
        r1.tilt = d * 90;
        r1.y = fl - 130 * u;
        r1.vy = 0;
        row.Add(r1);
      }
      P.eyes = "big";
      t1 = Now;
      bool all = false;
      while (!all && Now - t1 < 2.4) {
        all = true;
        for (int i = 0; i < row.Count; i++) {
          float e = (float)(Now - t1) - i * 0.11f;
          Thing r1 = row[i];
          if (e < 0) {
            all = false;
            continue;
          }
          float y1 = fl - 130 * u + 500 * s * e * e;
          if (y1 < fl) {
            r1.y = y1;
            r1.tilt = d * (90 + 5 * Sin2(e * 20));
            all = false;
          } else if (r1.y != fl) {
            r1.y = fl;
            r1.tilt = d * 90;
            float x1 = r1.x;
            K.At(this, delegate { K.Dust(x1 + d * 8 * u, fl, 3, s); });
            q.v -= 1.5f;
          }
        }
        P.lx = dir;
        P.ly = -0.3f;
        yield return null;
      }
      foreach (Thing r1 in row) {
        r1.y = fl;
        r1.tilt = d * 90;
      }
      P.lx = P.ly = 0;
      yield return 0.8f;
      P.turn = 6;
      P.eyes = "half";
      SayX("rake.row");
      yield return 1.9f;
      yield return Sigh();
      if (!OnSurf) yield break;
      P.eyes = "half";
      for (int i = 0; i < row.Count; i++) {
        // this one does not...
        bool end = i == row.Count - 1;
        P.lean = 0;
        P.a0 = P.a1 = 0;
        yield return Go(row[i].x - d * 5.5f * u, end ? "sneak" : "walk");
        if (!OnSurf) yield break;
        if (end) {
          P.eyes = "closed";
          P.q = -0.1f;
          P.a0 = P.a1 = 1.6f;
          yield return 1.1f;
          P.eyes = "half";
          P.lx = 1;
          yield return 0.6f;
          P.lx = 0;
          P.q = 0;
          P.a0 = P.a1 = 0;
          P.eyes = "happy";
          P.turn = 8;
          yield return 0.8f;
          P.turn = 44;
        }
        yield return RakeUp(row[i], d, end ? 1.15f : 0.62f);
        P.eyes = "half";
        Thing r2 = row[i];
        r2.fall = false;
        IEnumerator back = RakeDown(r2, d);
        t1 = Now;
        while (back.MoveNext() && Now - t1 < (end ? 1.2 : 0.42)) yield return null;
        if (!end) r2.tilt = d * 88;
      }
      P.lean = 0;
      P.a0 = P.a1 = 0;
      yield return Dizzy(1.2);
      if (!OnSurf) yield break;
      // and now they are gone, one after the other. As if there had never been any
      dir = -d;
      P.turn = 40;
      P.eyes = "big";
      for (int i = row.Count - 1; i >= 0; i--) {
        Poof(row[i].x + d * 7 * u, fl, 5);
        row[i].End();
        stuff.Remove(row[i]);
        yield return 0.16f;
      }
      yield return 0.6f;
      P.eyes = null;
      P.turn = 14;
      HandTo(1.8f, -6.2f);
      yield return 0.3f;
      P.on1 = P.front = false;
      SayX("rake.gone");
      yield return 1.7f;
    }   // slowly this time, one foot out, paw ready
    else {
      P.eyes = "half";
      yield return Go(rk.x - d * 6 * u, "sneak");
      if (!OnSurf) yield break;
      P.a1 = 1.5f;
      P.f1 = 2;
      P.lean = -4;
      yield return 0.9f;
      t1 = Now;
      while (Now - t1 < 0.2) {
        float k = (float)((Now - t1) / 0.2);
        rk.tilt = Lerp(d * 90, d * 4, k * k);
        yield return null;
      }
      rk.tilt = d * 4;
      P.on1 = true;
      V hp = rk.At(0, -11);
      P.w1 = new PointF(hp.x, hp.y);
      q.v += 3;
      P.eyes = "sly";
      P.lean = 0;
      yield return 1.0f;
      P.turn = 10;
      P.eyes = "wink";
      SayX("rake.got");
      yield return 1.9f;
      P.turn = 46;
      P.eyes = "happy";
      if (!OnSurf) yield break;
      // leans on it, very pleased, and it slides away
      P.lean = 9;
      P.a0 = -0.5f;
      t1 = Now;
      while (Now - t1 < 1.5) {
        rk.tilt = d * (4 + 6 * Ease((float)(Now - t1) / 1.0f));
        hp = rk.At(0, -11);
        P.w1 = new PointF(hp.x, hp.y);
        yield return null;
      }
      P.eyes = "big";
      t1 = Now;
      P.on1 = false;
      rk.vx = 0;
      float x2 = rk.x;
      IEnumerator tp = Topple(1);
      while (tp.MoveNext()) {
        float k = (float)(Now - t1);
        rk.x = x2 - d * 24 * u * Ease(k / 0.4f);
        rk.tilt = d * Math.Min(90, 10 + 300 * k);
        yield return null;
        if (Now - t1 > 0.42) break;
      }
      rk.tilt = d * 90;
      P.eyes = "x";
      yield return 1.3f;
      if (!OnSurf) yield break;
      yield return GetUp();
      P.eyes = "half";
      yield return 0.9f;
      P.eyes = null;
    }
    // the last leaf. It was worth it
    if (!OnSurf) yield break;
    P.eyes = null;
    P.a0 = P.a1 = P.f1 = 0;
    lv.onTick = null;
    yield return Beside(one.x, 8, "walk", 0);
    if (!OnSurf) yield break;
    yield return GrabBit(lv, one, 1.5f, 0);
    P.a1 = 1.2f;
    P.f1 = 1.6f;
    P.eyes = "happy";
    yield return 0.9f;
    P.eyes = null;
    float side = way == 1 ? 26 : 20;
    yield return Go(hx + d * side * u, way == 1 ? "run" : "trot");
    if (!OnSurf) yield break;
    dir = -d;
    P.turn = 44;
    yield return 0.3f;
    yield return Go(hx + d * 15 * u, "walk");
    if (!OnSurf) yield break;
    dir = -d;
    P.a1 = 1.7f;
    P.f1 = 3;
    P.lean = 6;
    yield return 0.35f;
    one.at = null;
    {
      float ox, oy = LeafRow(N, out ox);
      lv.Fly(one, hx, fl - 7.4f * u, 0.3f, null);
    }
    P.a1 = P.f1 = 0;
    P.lean = 0;
    yield return 0.5f;
    leaves.Add(one);
    yield return Admire(hx, fl - 6 * u);
    if (!OnSurf) yield break;
    // and what is a heap of leaves for?
    P.eyes = "sly";
    P.lx = -1;
    yield return 0.5f;
    P.lx = 1;
    yield return 0.5f;
    P.lx = 0;
    P.eyes = "star";
    yield return 0.5f;
    P.eyes = null;
    yield return Go(hx + d * 40 * u, "trot");
    if (!OnSurf) yield break;
    dir = -d;
    P.turn = 44;
    yield return Windup(0.5f);
    if (!OnSurf) yield break;
    yield return Go(hx + d * 18 * u, "run");
    if (!OnSurf) yield break;
    act.prio = 2;
    Lift();
    P.eyes = "happy";
    yield return Sky(hx, fl, 22, delegate(float k) {
      P.a0 = P.a1 = 2.3f;
      P.splay = k > 0.3f ? 1 : 0;
      P.tuck = k > 0.75f ? 0.7f : 0;
    });
    if (!Down1(on, 10)) yield break;
    act.prio = 1;
    P.splay = 0;
    P.loaf = 1;
    P.turn = 12;
    P.a0 = P.a1 = 0;
    P.eyes = "closed";
    foreach (Bit b in leaves) lv.Kick(b, Rnd(-120, 120) * s, -Rnd(120, 420) * s, Rnd(-500, 500));
    Bit cap = leaves[3], cap2 = leaves[9];
    t1 = Now;
    lv.floor = delegate(Bit b) { return Math.Abs(b.x - X) < 9 * u ? fl - 1.2f * u * (b.q.seed % 4) : fl; };
    yield return 0.8f;
    cap.at = delegate { return L(-2.5f, 0.6f); };
    lv.Fly(cap, X, Y, 0.5f, null);
    yield return 0.9f;
    P.eyes = "happy";
    SayX("rake.jump");
    yield return 2.0f;
    P.eyes = null;
    yield return For(1.2, delegate(float k) { P.lx = 0.9f * Sin2(k * 6.3); });
    P.lx = 0;
    yield return Giggle(0.8f);
    P.eyes = "closed";
    yield return 0.6f;
    if (!OnSurf) yield break;
    // up again. They are everywhere, as at the beginning
    P.loaf = 0;
    q.v += 5;
    P.eyes = null;
    yield return 0.4f;
    P.eyes = "closed";
    t1 = Now;
    bool off = false;
    while (Now - t1 < 0.6) {
      float k = (float)((Now - t1) / 0.6);
      P.turn = 28 * Sin2(k * 36) * (1 - k * 0.5f);
      if (!off && k > 0.15f) {
        off = true;
        cap.at = null;
        lv.Kick(cap, d * 90 * s, -150 * s, 300);
      }
      yield return null;
    }
    P.turn = 14;
    P.eyes = null;
    yield return 0.6f;
    P.ly = 0.8f;
    P.lx = -0.9f;
    yield return 0.5f;
    P.lx = 0.9f;
    yield return 0.5f;
    P.lx = P.ly = 0;
    P.eyes = "big";
    yield return 0.6f;
    P.eyes = "half";
    SayX("rake.again");
    yield return 1.9f;
    if (!OnSurf) yield break;
    // the wind has a heart
    int wd = Chance(0.5) ? 1 : -1;
    P.eyes = "big";
    Gust(6, wd);
    lv.floor = null;
    t1 = Now;
    int n1 = 0;
    lv.onTick = delegate(Pile z, float dt) {
      float e = (float)(Now - t1);
      foreach (Bit b in leaves) {
        if (b.gone || b.at != null) continue;
        float st = Math.Max(0, e - ((b.x - hx) * wd + 60 * u) / (150 * u));
        if (st <= 0) continue;
        b.fall = false;
        b.rest = false;
        b.goT = 0;
        b.vx += (wd * 210 * u - b.vx) * Math.Min(1, dt * 3);
        b.x += b.vx * dt;
        b.y = Math.Min(fl, b.y - (22 + b.q.seed % 30) * u * dt * Math.Min(1.4f, st * 1.4f));
        b.tilt += wd * 420 * dt;
        if (b.x < mon.scr.Left - 6 * u || b.x > mon.scr.Right + 6 * u || Math.Abs(b.x - hx) > 210 * u) {
          b.gone = true;
          n1++;
        }
      }
    };
    while (Now - t1 < 3.2 && n1 < leaves.Count) {
      if (Chance(0.10)) Gust(2, wd);
      P.lean = 8 * wd * dir * Math.Min(1, (float)(Now - t1) * 2);
      P.lx = wd * dir;
      if (!OnSurf) yield break;
      yield return null;
    }
    P.lean = 0;
    P.lx = 0;
    P.eyes = null;
    yield return 0.5f;
    LookCursor(false);
    P.eyes = "happy";
    yield return Dusting();
    P.eyes = null;
    if (!OnSurf || rk.gone) yield break;
    // the rake goes back where it came from: from the side, never again from the front
    yield return Beside(rk.x + d * 8 * u, 13, "sneak", 0);
    if (!OnSurf || rk.gone) yield break;
    yield return Grab(rk);
    P.a1 = 1.2f;
    P.f1 = 2;
    P.eyes = "half";
    yield return 0.8f;
    yield return Stow(1);
    P.eyes = null;
    yield return 0.2f;
  }
  static float Cos2(double a) { return (float)Math.Cos(a); }

  // ================= something is coming down =================
  // a light thing sails down onto his head and stays there, he watches it come
  IEnumerator SailsDown(Thing f, float glide, double max) {
    f.glide = glide;
    f.fall = true;
    f.rest = false;
    double t0 = Now;
    while (Now - t0 < max + 8 && f.y < Head.y + U(1)) {
      float lft = (float)(t0 + max - Now), way = Head.y + U(1) - f.y;
      f.glide = Math.Max(glide, Math.Min(600, way / s / Math.Max(0.25f, lft)));
      LookAt(f.x, f.y, false);
      f.x += (X - f.x) * Math.Min(1, K.dtNow * 1.6f);
      yield return null;
    }
    f.fall = false;
    f.vx = f.vy = 0;
    f.onTick = delegate(Thing z) {
      V h0 = Head;
      z.x = h0.x;
      z.y = h0.y + U(0.8f);
      z.tilt = RotDeg;
    };
    q.v -= 1.5f;
    P.lx = 0;
  }
  // from one key of the piano to the next one, both feet at once. key = where that is, z = along the keyboard
  IEnumerator KeyHop(Func<float, V> key, float z0, float z1, float h, float T) {
    double t0 = Now;
    while (true) {
      float k = (float)Math.Min(1, (Now - t0) / T);
      V p = key(Lerp(z0, z1, k));
      X = p.x;
      Y = p.y - h * u * 4 * k * (1 - k);
      P.tuck = h > 2 && k > 0.2f && k < 0.8f ? 0.6f : 0;
      if (k >= 1) yield break;
      yield return null;
    }
  }
  // 0 a feather. And then a piano, 1 the shadow follows him everywhere, 2 an anvil, and he is so clever
  public IEnumerator S_Falling() {
    if (!OnSurf) yield break;
    int way = Way(3);
    IntPtr on = winH;
    yield return RoomFor(34, way == 0 ? 62 : 46);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, x0 = X;
    double t0;
    yield return Stand(1.2);
    if (!OnSurf) yield break;
    // it gets dark around his feet: he looks down on both sides, then up
    Thing sh = Put("shade", X, 0);
    sh.dark = true;
    sh.shadow = 1;
    P.turn = 18;
    yield return For(1.7, delegate(float k) {
      sh.shadow = 1 + 6 * k;
      if (k > 0.35f) {
        P.ly = 0.9f;
        P.lx = k > 0.68f ? 0.8f : -0.8f;
      }
    });
    P.eyes = "big";
    q.v += 4;
    P.lx = 0;
    yield return 0.6f;
    P.ly = -1;
    yield return 1.0f;
    P.ly = 0.9f;
    yield return 0.5f;
    P.ly = -1;
    SayX("fall.up");
    yield return 1.9f;
    P.ly = 0;
    if (!OnSurf) yield break;
    if (way == 0) {
      // paws over his head, eyes shut
      P.hip = 1.6f;
      P.q = -0.13f;
      HandsTo(0, -9.6f, 9);
      P.eyes = "closed";
      yield return For(1.5, delegate(float k) {
        sh.shadow = 7 + 4 * k;
        P.bx = 0.3f * Sin2(k * 110);
      });
      P.bx = 0;
      Thing f = Air("feather", X + d * 5 * u, Math.Max(mon.scr.Top, Y - 66 * u), 12);
      f.glide = 62;
      f.fall = true;
      t0 = Now;
      while (Now - t0 < 1.9) {
        sh.shadow = Math.Max(2.5f, sh.shadow - K.dtNow * 5);
        if (Now - t0 > 0.9) {
          P.eyes = "wink";
          P.ly = -1;
        }
        yield return null;
      }
      P.eyes = "half";
      yield return SailsDown(f, 62, 4);
      if (!OnSurf) yield break;
      // that is all?
      sh.shadow = 0;
      P.on0 = P.on1 = P.front = false;
      P.hip = 3;
      P.q = 0;
      P.eyes = null;
      P.ly = -1;
      yield return 1.0f;
      P.ly = 0;
      yield return Giggle(1.0f);
      P.a1 = 2.3f;
      yield return 0.1f;
      yield return Snatch(f);
      if (P.h1 == null) yield break;
      P.a1 = 1.2f;
      P.f1 = 2;
      P.ly = 0.2f;
      yield return 0.7f;
      hold[1].ang = 16;
      yield return 0.5f;
      hold[1].ang = 0;
      P.eyes = "happy";
      SayX("fall.feather");
      yield return 1.9f;
      P.eyes = null;
      P.ly = 0;
      if (!OnSurf) yield break;
      // he blows it up into the air, walks under it, and once more. Further and further away from where he stood
      P.turn = 34;
      P.a1 = 1.8f;
      P.lean = -4;
      yield return 0.4f;
      V h1 = Hand(1);
      Empty(1);
      P.a1 = P.f1 = 0;
      f = Air("feather", h1.x, h1.y, 12);
      f.walls = false;
      f.grav = 260;
      float tx = h1.x;
      f.onTick = delegate(Thing z) {
        if (!z.fall) return;
        if (z.glide == 0 && z.vy > 0) z.glide = 54;
        z.x += (tx - z.x) * Math.Min(1, K.dtNow * 2.4f);
        if (z.y < mon.scr.Top - 14 * u) {
          z.fall = false;
          z.y = mon.scr.Top - 40 * u;
        }
      };
      f.fall = true;
      f.glide = 54;
      for (int i = 0; i < 4; i++) {
        bool big = i == 3, inn = false;
        t0 = Now;
        while (Now - t0 < 4 && f.y < Head.y - 2.6f * u) {
          LookAt(f.x, f.y, false);
          if (!inn && f.glide > 0 && f.y > Head.y - (big ? 24 : 13) * u) {
            inn = true;
            P.eyes = big ? "closed" : null;
          }
          if (inn) {
            P.q += ((big ? 0.17f : 0.09f) - P.q) * Math.Min(1, K.dtNow * 6);
            P.lean += ((big ? -9 : -5) - P.lean) * Math.Min(1, K.dtNow * 6);
          }
          yield return null;
        }
        if (!OnSurf) yield break;
        P.q = -0.05f;
        P.mouth = "o";
        P.ly = -1;
        P.eyes = big ? "strain" : null;
        q.v -= 2;
        V m = OnBody(4, -7);
        K.At(this, delegate {
          for (int j = 0; j < (big ? 5 : 2); j++) {
            PFx p = K.Fx("dust", m.x + Rnd(-1, 1) * u, m.y - 3 * u);
            p.vy = -Rnd(90, 150) * s;
            p.vx = d * Rnd(0, 30) * s;
            p.drag = 3;
            p.life = 0.45f;
          }
        });
        f.glide = 0;
        f.vx = 0;
        f.vy = big ? -(float)Math.Sqrt(2 * 260 * s * (f.y - mon.scr.Top + 30 * u)) : -190 * s;
        tx = X + d * 13 * u;
        yield return 0.28f;
        P.mouth = null;
        P.q = 0;
        P.lean = 0;
        P.eyes = "happy";
        if (!big) {
          Co c0 = new Co();
          c0.Start(Go(X + d * 11 * u, "walk"));
          t0 = Now;
          while (c0.Step(Now) && Now - t0 < 3) {
            LookAt(f.x, f.y, false);
            yield return null;
          }
          if (!OnSurf) yield break;
          P.turn = 34;
          P.eyes = null;
        }
      }
      // high up it goes. And where he stood a moment ago
      P.turn = 20;
      t0 = Now;
      while (Now - t0 < 0.9) {
        LookAt(f.x, Math.Max(mon.scr.Top, f.y), false);
        yield return null;
      }
      x0 += driftX;
      Thing s2 = Put("shade", x0, 0);
      s2.dark = true;
      s2.shadow = 4;
      Thing pn = Air("piano", x0, mon.scr.Top - U(30), 0);
      pn.shadow = 0;
      Spring jelly = new Spring(0);
      bool boom = false;
      pn.vy = 520 * s;
      pn.fall = true;
      t0 = Now;
      pn.onHit = delegate(Thing z) {
        if (boom) return;
        boom = true;
        jelly.v = 9;
        z.q.a = 0.25f;
        s2.shadow = 0;
        z.shadow = 14;
        Quake(z.x, fl, 1.8f);
        Bits(z.x, fl - 8 * u, 16, "#FBF7EA", "#1E1E28", "#7E4A2A", "#FFFFFF");
      };
      pn.onTick = delegate(Thing z) { z.q.c = Cl(jelly.To(0, 4.2f, 0.17f, K.dtNow), -0.25f, 0.4f); };
      while (!boom && Now - t0 < 3) {
        s2.shadow = Math.Min(15, s2.shadow + K.dtNow * 16);
        LookAt(f.x, mon.scr.Top, false);
        yield return null;
      }
      P.lx = P.ly = 0;
      P.eyes = "big";
      P.a0 = P.a1 = 2;
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      P.a0 = P.a1 = 0;
      yield return 1.5f;
      P.lx = -0.9f * d;
      yield return 0.8f;
      P.lx = 0;
      dir = -d;
      P.turn = 34;
      yield return 1.1f;
      P.turn = 14;
      SayX("fall.piano");
      yield return 2.0f;
      P.eyes = null;
      if (!OnSurf) yield break;
      // one key. It works
      yield return Go(pn.x + d * 19 * u, "sneak");
      if (!OnSurf || pn.gone) yield break;
      dir = -d;
      P.turn = 46;
      yield return 0.5f;
      Func<float, V> key = delegate(float z) {
        V p = pn.At(4.6f, -13.3f, z);
        return new V(p.x, pn.y - (pn.y - p.y) * (1 - pn.q.c));
      };
      Action<float, int> plonk = delegate(float z, int n) {
        pn.q.d = Cl((int)((z + 12.8f) / 1.97f) + 1, 1, 13);
        jelly.v += 0.35f * n;
        for (int i = 0; i < n; i++) Note(key(z).x + Rnd(-4, 4) * (n > 1 ? u : 0), pn.y - U(28), Rnd(-18, 18) * s);
      };
      for (int i = 0; i < 4; i++) {
        float z = -d * (12 - 1.9f * i);
        V kp = key(z);
        P.on1 = true;
        P.lean = 8;
        P.w1 = new PointF(kp.x, kp.y - 2 * u);
        yield return i == 0 ? 0.5f : 0.2f;
        P.w1 = new PointF(kp.x, kp.y);
        plonk(z, 1);
        q.v -= 1;
        yield return 0.2f;
        pn.q.d = 0;
        P.w1 = new PointF(kp.x, kp.y - 2 * u);
        if (i == 0) {
          P.eyes = "big";
          yield return 0.7f;
          P.on1 = false;
          P.lean = 0;
          P.turn = 14;
          LookCursor(false);
          yield return 1.0f;
          P.lx = P.ly = 0;
          P.turn = 46;
          P.eyes = "star";
          yield return 0.4f;
        }
      }
      P.on1 = false;
      P.lean = 0;
      yield return 0.3f;
      if (!OnSurf) yield break;
      // that is not enough music for him: up onto the keys
      P.eyes = "happy";
      float zz = -d * 6;
      yield return Windup(0.8f);
      if (!OnSurf) yield break;
      act.prio = 2;
      Lift();
      V k0 = key(zz);
      yield return Sky(k0.x, k0.y, 6, null);
      P.a0 = P.a1 = 0.8f;
      q.v -= 5;
      plonk(zz, 3);
      P.turn = 10;
      t0 = Now;
      while (Now - t0 < 0.7) {
        V p = key(zz);
        X = p.x;
        Y = p.y;
        P.ly = 0.8f;
        yield return null;
      }
      pn.q.d = 0;
      P.ly = 0;
      float[] zs = { 5, -3, 7, -7, 3, -5, 6, -1, -6, 4, -2, 7 };
      for (int i = 0; i < zs.Length; i++) {
        bool top = i % 4 == 3;
        int sd = i % 2 == 0 ? 1 : -1;
        P.eyes = top ? "star" : "happy";
        P.a0 = sd > 0 ? 2.2f : 0.4f;
        P.a1 = sd > 0 ? 0.4f : 2.2f;
        P.lean = sd * 6;
        P.turn = sd * 24;
        yield return KeyHop(key, zz, zs[i] * d, top ? 8 : 3.6f, top ? 0.44f : 0.28f);
        zz = zs[i] * d;
        q.v -= top ? 5 : 3;
        plonk(zz, top ? 3 : 1);
        t0 = Now;
        while (Now - t0 < (top ? 0.32 : 0.1)) {
          V p = key(zz);
          X = p.x;
          Y = p.y;
          yield return null;
        }
        pn.q.d = 0;
      }
      // from one end to the other, all of them
      P.turn = 40;
      P.lean = 5;
      P.a0 = P.a1 = 0.6f;
      P.eyes = "happy";
      for (int i = 0; i < 12; i++) {
        float z1 = d * (7 - i * 1.25f);
        yield return KeyHop(key, zz, z1, 1.1f, 0.085f);
        zz = z1;
        plonk(zz, i % 2 == 0 ? 1 : 0);
      }
      pn.q.d = 0;
      P.lean = 0;
      P.turn = 8;
      yield return 0.25f;
      // and the last chord. That was too much for it
      P.eyes = "closed";
      P.a0 = P.a1 = -0.8f;
      P.hip = 1.5f;
      P.q = -0.13f;
      yield return 0.5f;
      P.hip = 3;
      P.q = 0;
      P.a0 = P.a1 = 2.4f;
      P.eyes = "star";
      q.v += 5;
      yield return KeyHop(key, zz, 0, 17, 0.68f);
      plonk(0, 7);
      pn.q.d = 0;
      pn.q.a = 0;
      pn.q.b = 1.1f;
      jelly.v = 7;
      q.v -= 8;
      P.eyes = "big";
      Bits(pn.x, fl - 14 * u, 14, "#7E4A2A", "#5A321B", "#F6C445", "#FBF7EA");
      Poof(pn.x, fl, 10);
      yield return Sky(X + d * 2 * u, fl, 2, delegate(float k) { flail = 0.8f; });
      if (!Down1(on, 6)) yield break;
      act.prio = 1;
      P.a0 = P.a1 = 0;
      P.sit = 1;
      P.turn = 12;
      P.eyes = "x";
      yield return 1.0f;
      P.eyes = "big";
      yield return 0.8f;
      Note(pn.x - d * 9 * u, pn.y - U(24), 0);
      jelly.v = 1;
      P.ly = -0.7f;
      P.lx = -0.6f * d;
      yield return 1.3f;
      P.lx = P.ly = 0;
      LookCursor(false);
      yield return 0.7f;
      P.eyes = null;
      yield return StandUp();
      if (!OnSurf) yield break;
      yield return Beside(pn.x, 23, "walk", 0);
      if (!OnSurf || pn.gone) yield break;
      P.turn = 10;
      yield return Whistle(2.0f);
      yield return Pack(pn);
      if (!OnSurf || f.gone) yield break;
      // there was something else up there
      f.x = X - d * 9 * u;
      f.y = mon.scr.Top - 12 * u;
      tx = f.x;
      f.vy = 0;
      P.turn = 14;
      yield return Stand(0.8);
      if (!OnSurf) yield break;
      f.vx = f.vy = 0;
      yield return SailsDown(f, 58, 5);
      if (!OnSurf) yield break;
      P.eyes = null;
      P.ly = -1;
      yield return 0.8f;
      P.ly = 0;
      P.eyes = "happy";
      yield return 1.2f;
      P.a1 = 2.3f;
      yield return 0.1f;
      yield return Snatch(f);
      if (P.h1 == null) yield break;
      P.a1 = 1.2f;
      P.f1 = 2;
      yield return 0.6f;
      yield return Stow(1);
    } else if (way == 1) {
      // a step to the side, a step to the other side. It comes along
      Spring lag = new Spring(sh.x);
      float gone = driftX;
      sh.onTick = delegate(Thing z) {
        lag.x += driftX - gone;
        gone = driftX;
        z.x = lag.To(X, 1.15f, 0.62f, K.dtNow);
      };
      float[] to = { 22, -14, 26 };
      string[] how = { "walk", "trot", "run" };
      for (int i = 0; i < 3; i++) {
        P.eyes = i == 2 ? "big" : null;
        yield return Go(Room(x0 + d * to[i] * u), how[i]);
        if (!OnSurf) yield break;
        P.turn = 14;
        P.ly = 0.9f;
        t0 = Now;
        while (Now - t0 < 1.2) {
          P.lx = Cl((sh.x - X) / (7 * u), -1, 1);
          sh.shadow = Math.Min(11, sh.shadow + K.dtNow);
          yield return null;
        }
        P.lx = 0;
        P.eyes = "big";
        q.v += 3;
        yield return 0.6f;
        P.eyes = "half";
        if (i == 1) {
          P.ly = 0;
          SayX("fall.follow");
          yield return 1.9f;
        }
      }
      // now a trick. One paw that way, and off the other way
      P.ly = 0;
      P.eyes = "sly";
      yield return 0.8f;
      int g = X > x0 ? 1 : -1;
      if (Math.Abs(Room(X - g * 36 * u) - X) < 30 * u) g = -g;
      dir = g;
      P.turn = 46;
      P.lean = 13;
      P.a1 = 1.5f;
      P.f1 = 2;
      P.bx = 0.6f * dir;
      bool fooled = true;
      sh.onTick = delegate(Thing z) {
        lag.x += driftX - gone;
        gone = driftX;
        z.x = lag.To(fooled ? X + g * 11 * u : X, 1.6f, 0.55f, K.dtNow);
      };
      t0 = Now;
      while (Now - t0 < 0.9) {
        P.lx = 0.9f * dir;
        P.ly = 0.7f;
        yield return null;
      }
      P.lean = 0;
      P.a1 = P.f1 = 0;
      P.bx = 0;
      P.lx = P.ly = 0;
      P.eyes = "big";
      yield return Go(Room(X - g * 36 * u), "dash");
      if (!OnSurf) yield break;
      fooled = false;
      P.turn = 14;
      dir = g;
      P.eyes = "sly";
      P.ly = 0.6f;
      t0 = Now;
      while (Now - t0 < 1.4) {
        P.lx = Cl((sh.x - X) / (9 * u) * dir, -1, 1) * dir;
        if (Math.Abs(sh.x - X) < 6 * u) P.eyes = "big";
        yield return null;
      }
      P.lx = P.ly = 0;
      yield return 0.5f;
      // all right. He gives up
      P.sweat = true;
      yield return Sigh();
      if (!OnSurf) yield break;
      P.eyes = "sad";
      LookCursor(false);
      yield return 1.0f;
      P.lx = P.ly = 0;
      P.loaf = 1;
      P.q = -0.14f;
      HandsTo(0, -9.4f, 9);
      P.eyes = "closed";
      yield return For(1.6, delegate(float k) {
        sh.shadow = 11 - 5 * k;
        P.bx = 0.35f * Sin2(k * 110);
      });
      P.bx = 0;
      P.sweat = false;
      Thing hp = Air("hat:propeller", X, Math.Max(mon.scr.Top - 12 * u, Y - 74 * u), 2);
      hp.walls = false;
      hp.shadow = 0;
      t0 = Now;
      while (Now - t0 < 5 && hp.y < Head.y) {
        hp.y += 74 * s * K.dtNow;
        hp.x = X + 5 * u * Sin2((Now - t0) * 2.1) * Cl((Head.y - hp.y) / (30 * u), 0, 1);
        hp.tilt = 7 * Cos2((Now - t0) * 2.1);
        sh.shadow = Math.Max(2, sh.shadow - K.dtNow * 2);
        hp.turnV = 300;
        if (Now - t0 > 1.6) P.eyes = "wink";
        yield return null;
      }
      if (!OnSurf) yield break;
      hp.End();
      stuff.Remove(hp);
      sh.shadow = 0;
      K.Wear(this, "propeller", 150);
      q.v -= 2;
      yield return 0.8f;
      P.on0 = P.on1 = P.front = false;
      P.loaf = 0;
      P.q = 0;
      P.eyes = null;
      P.ly = -1;
      yield return 1.0f;
      P.ly = 0;
      P.eyes = "star";
      SayX("fall.hat");
      yield return 1.9f;
      if (!OnSurf) yield break;
      // what does this do?
      P.eyes = null;
      P.a1 = 2.4f;
      P.ly = -1;
      yield return 0.35f;
      P.f1 = 1;
      q.v += 2;
      float spin = 2, cx = X;
      t0 = Now;
      while (Now - t0 < 0.9) {
        spin += 7 * K.dtNow;
        whirl += spin * K.dtNow;
        if (Now - t0 > 0.3) P.a1 = P.f1 = 0;
        P.eyes = "big";
        yield return null;
      }
      if (!OnSurf) yield break;
      act.prio = 2;
      Lift();
      P.turn = 12;
      float hi = 0, hv = 0;
      t0 = Now;
      const float FLY = 9.5f;
      while (Now - t0 < FLY + 2) {
        float e = (float)(Now - t0), dt = K.dtNow, goal = e < FLY ? 13 * u * Ease(e / 1.8f) +
            1.8f * u * Sin2(e * 2.3) : 0;
        bool tired = e > FLY - 1.6f;
        if (tired) goal *= 0.45f + 0.3f * Math.Abs(Sin2(e * 5));
        spin += ((tired ? 4 : 10) - spin) * Math.Min(1, dt * 2);
        whirl += spin * dt;
        hv += ((goal - hi) * 26 - hv * 5) * dt;
        hi = Math.Max(0, hi + hv * dt);
        if (e > FLY && hi < 0.6f * u) break;
        float sw = Sin2(e * 0.9f) * Ease(e / 2.5f), vx = Cos2(e * 0.9f);
        X = Cl(cx + 17 * u * sw, mon.Min, mon.Max);
        if (on != IntPtr.Zero) X = Cl(X, cx - 12 * u, cx + 12 * u);
        Y = fl - hi;
        dir = vx >= 0 ? 1 : -1;
        P.turn = 26;
        P.lean = 7 * vx * dir;
        P.a0 = P.a1 = 0.5f + 0.25f * Sin2(e * 7);
        P.eyes = e < 1.4f ? "big" : tired ? "big" : "happy";
        P.ly = tired ? -0.8f : 0.4f;
        P.splay = 0.3f;
        yield return null;
      }
      P.splay = 0;
      P.ly = 0;
      if (!Down1(on, 4)) yield break;
      act.prio = 1;
      P.a0 = P.a1 = 0;
      P.eyes = "big";
      yield return 0.7f;
      t0 = Now;
      while (Now - t0 < 0.6) {
        spin *= 1 - 3 * K.dtNow;
        whirl += spin * K.dtNow;
        yield return null;
      }
      P.eyes = "star";
      yield return Hooray(2);
      if (!OnSurf) yield break;
      // thank you, up there
      P.turn = 12;
      P.ly = -1;
      P.a1 = 2.2f;
      yield return For(1.3, delegate(float k) { P.f1 = 1.2f * Sin2(k * 26); });
      P.a1 = P.f1 = 0;
      P.ly = 0;
      P.eyes = null;
      yield return 0.4f;
      yield return HatOff(null);
    }   // sees it, works it out, takes a few steps to the side
    else {
      yield return Think(1.5f);
      P.eyes = "sly";
      yield return 0.7f;
      P.eyes = null;
      yield return Go(X + d * 22 * u, "walk");
      if (!OnSurf) yield break;
      dir = -d;
      P.turn = 34;
      P.eyes = "sly";
      P.a1 = 1.1f;
      P.f1 = 3;
      yield return 1.0f;
      P.a1 = P.f1 = 0;
      P.eyes = null;
      yield return Await(x0, fl, 4.4f);
      if (!OnSurf) yield break;
      // nothing? One paw over there, and quickly back again
      yield return Go(x0 + d * 15 * u, "sneak");
      if (!OnSurf) yield break;
      dir = -d;
      P.turn = 46;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.3f;
        P.f1 = 2.6f;
        P.lean = 11;
        P.ly = -0.8f;
        P.eyes = i == 0 ? "strain" : null;
        yield return i == 0 ? 0.4f : 1.2f;
        P.a1 = P.f1 = 0;
        P.lean = -8;
        P.eyes = "big";
        yield return i == 0 ? 0.6f : 0.2f;
        P.lean = 0;
        P.ly = 0;
        P.eyes = null;
        yield return 0.2f;
      }
      yield return Go(x0 + d * 21 * u, "walk");
      if (!OnSurf) yield break;
      P.turn = 10;
      P.eyes = "half";
      yield return Shrug();
      if (!OnSurf) yield break;
      P.eyes = null;
      dir = -d;
      P.turn = 34;
      yield return 0.5f;
      Thing an = Air("anvil", x0, mon.scr.Top - U(12), 2);
      an.shadow = 0;
      bool boom = false;
      Spring jelly = new Spring(0);
      an.vy = 700 * s;
      an.fall = true;
      an.onHit = delegate(Thing z) {
        if (boom) return;
        boom = true;
        jelly.v = 7;
        sh.shadow = 0;
        z.shadow = -1;
        Quake(z.x, fl, 1.5f);
      };
      an.onTick = delegate(Thing z) { z.q.c = Cl(jelly.To(0, 5, 0.2f, K.dtNow), -0.2f, 0.3f); };
      t0 = Now;
      while (!boom && Now - t0 < 3) {
        sh.shadow = Math.Min(11, sh.shadow + 6 * K.dtNow);
        yield return null;
      }
      P.eyes = "big";
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      yield return 1.3f;
      P.eyes = null;
      yield return Wipe();
      P.turn = 14;
      P.eyes = "sly";
      SayX("fall.clever");
      yield return 2.0f;
      if (!OnSurf || an.gone) yield break;
      // leans on it, sunglasses. Life is good
      yield return Go(x0 + d * 13 * u, "walk");
      if (!OnSurf) yield break;
      dir = -d;
      P.turn = 24;
      P.lean = 8;
      P.eyes = "cool";
      P.a1 = 1.0f;
      P.f1 = 3;
      P.q = 0.05f;
      yield return For(2.4, delegate(float k) { P.lean = 8 + Sin2(k * 9); });
      if (!OnSurf) yield break;
      Thing pot = Air("hat:pot", X, mon.scr.Top - 12 * u, 2);
      pot.walls = false;
      pot.vy = 420 * s;
      pot.fall = true;
      t0 = Now;
      while (Now - t0 < 3 && pot.y < Head.y + 1 * u) {
        pot.x = X;
        yield return null;
      }
      if (!OnSurf) yield break;
      pot.End();
      stuff.Remove(pot);
      K.Wear(this, "pot", 5.5);
      Bonk(1.2f);
      P.lean = 0;
      P.q = 0;
      P.a1 = P.f1 = 0;
      yield return 1.3f;
      P.eyes = "half";
      yield return 1.0f;
      P.a1 = 2.3f;
      for (int i = 0; i < 2; i++) {
        P.f1 = 1;
        yield return 0.12f;
        P.f1 = 0;
        q.v -= 2;
        yield return 0.16f;
      }
      P.a1 = 0;
      yield return Sigh();
      if (!OnSurf) yield break;
      yield return HatOff(null);
      if (!OnSurf || an.gone) yield break;
      // everything goes into the suitcase. He only has to carry it
      yield return Beside(an.x, 15, "walk", 0);
      if (!OnSurf || an.gone) yield break;
      an.onTick = null;
      an.q.c = 0;
      yield return Encase(an);
      Thing c = cased;
      yield return 0.5f;
      for (int i = 0; i < 2; i++) {
        P.a1 = 0.8f;
        P.f1 = 3;
        P.hip = 2.3f;
        yield return 0.2f;
        q.v += 2;
        P.eyes = "strain";
        P.a1 = 1.2f;
        float pull = i == 0 ? 10 : 17;
        yield return For(i == 0 ? 0.8 : 1.4, delegate(float k) {
          P.lean = -pull * Ease(k * 3);
          P.bx = 0.22f * Sin2(k * 60);
        });
        P.bx = 0;
        if (!OnSurf) yield break;
        P.lean = 5;
        P.a1 = P.f1 = 0;
        P.hip = 3;
        q.v -= 3;
        P.eyes = "big";
        yield return 0.4f;
        P.lean = 0;
        P.ly = 0.6f;
        yield return 0.5f;
        P.ly = 0;
        if (i == 0) {
          P.turn = 14;
          P.eyes = "half";
          SayX("fall.heavy");
          yield return 1.9f;
          P.turn = 44;
          P.eyes = null;
        }
      }
      // both paws and everything he has
      yield return Breath(1);
      if (!OnSurf || c.gone) yield break;
      P.turn = 44;
      P.eyes = "strain";
      P.sweat = true;
      P.a0 = P.a1 = 1.1f;
      P.f1 = 3;
      P.f0 = 3;
      float cx1 = c.x, cy1 = c.y;
      t0 = Now;
      c.fall = false;
      while (Now - t0 < 1.5) {
        float k = Ease((float)(Now - t0) / 1.5f);
        P.lean = -16 * k;
        P.hip = 2.6f - 0.9f * k;
        P.bx = 0.25f * Sin2(Now * 47);
        V h = Hand(1);
        c.x = Lerp(cx1, h.x - U(c.p.gx) * dir, k);
        c.y = Lerp(cy1, h.y - U(c.p.gy), k * k) + 0.4f * u * Sin2(Now * 41);
        if (!OnSurf) yield break;
        yield return null;
      }
      Catch(c, 1);
      P.bx = 0;
      P.a0 = P.f0 = 0;
      P.f1 = 1.6f;
      q.v -= 6;
      for (int i = 0; i < 4; i++) {
        P.eyes = "strain";
        yield return Go(X - d * 6 * u, "sneak");
        if (!OnSurf) yield break;
        P.lean = -13;
        P.hip = 1.7f;
        P.a1 = 1.1f;
        P.f1 = 1.6f;
        q.v -= 5;
        hip.v -= 22;
        K.At(this, delegate {
          K.Dust(X, Y, 4, s);
          PFx r = K.Fx("ring", X, Y - 2 * u);
          r.life = 0.3f;
          r.size = 0.6f;
          r.col = Ink.H("#CDBB9F");
        });
        yield return 0.34f;
      }
      yield return Stow(1);
      P.lean = 0;
      P.hip = 1.5f;
      P.q = -0.15f;
      P.eyes = "x";
      yield return 0.8f;
      P.hip = 3;
      P.q = 0;
      q.v += 7;
      P.sweat = false;
      P.eyes = "big";
      Hop(6);
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      P.eyes = null;
      yield return 0.5f;
      yield return Wipe();
      yield return Dusting();
    }
    P.eyes = null;
    P.a0 = P.a1 = P.f1 = 0;
    yield return 0.2f;
  }
}
