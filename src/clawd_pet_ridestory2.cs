// Clawd the desktop pet: the stories with a ride in them, second part: jetpack, paper plane, carpet. How these things move is in
// clawd_pet_rideacts2.cs, what he says in clawd_pet_words_play2.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // a ride gets small, hops into his paw and goes behind his back
  IEnumerator Pocket(Vehicle r) {
    if (r.gone || !OnSurf) yield break;
    dir = r.x >= X ? 1 : -1;
    P.turn = 40;
    P.a1 = 1.1f;
    P.f1 = 1.6f;
    r.sz = -FORE;
    float x0 = r.x, y0 = r.y;
    r.Puffs(4, 6);
    q.v += 3;
    yield return For(0.45, delegate(float k) {
      V h = Hand(1);
      r.grow = Lerp(1, 0.2f, Ease(k));
      r.x = Lerp(x0, h.x + dir * 2 * u, k);
      r.y = Lerp(y0, h.y + 2.5f * u, k) - 8 * u * Sin2(k * 3.14159);
    });
    r.End();
    q.v -= 3;
    yield return 0.1f;
    yield return Stow(1);
  }

  // ================= jetpack =================
  // stays where he is in the air
  IEnumerator JetHold(Jet j, float x, float y, float sec) {
    double t0 = Now;
    while (Now - t0 < sec) {
      JetStep(j, x, y, K.dtNow, 1);
      yield return null;
    }
  }
  // what he draws: 0 a heart, 1 a star, 2 himself. In units of his size, the middle is 0,0; after a NaN he lifts the pen
  static List<V> Sketch(int what) {
    List<V> l = new List<V>();
    if (what == 0) {
      for (int i = 0; i <= 80; i++) {
        double t = Math.PI + i * 6.283185 / 80, z = Math.Sin(t);
        l.Add(new V((float)(24 * z * z * z),
            -(float)(13 * Math.Cos(t) - 5 * Math.Cos(2 * t) - 2 * Math.Cos(3 * t) - Math.Cos(4 * t)) * 1.5f));
      }
      return l;
    }
    if (what == 1) {
      for (int i = 0; i <= 10; i++) {
        double a = 1.5708 + i * 0.628319;
        float r = i % 2 == 0 ? 13 : 28;
        l.Add(new V(r * (float)Math.Cos(a), r * (float)Math.Sin(a)));
      }
      return l;
    }
    float[] p = { -6, 2.5f, -5, 2.5f, -5, 5, -5, 2.5f, -2, 2.5f, -2, 5, -2, 2.5f, 2, 2.5f, 2, 5, 2, 2.5f, 5, 2.5f, 5,
        5, 5, 2.5f, 6, 2.5f, 6, -0.6f, 8, -0.6f, 6, -0.6f, 6, -4.5f, -6, -4.5f, -6, -0.6f, -8, -0.6f, -6, -0.6f, -6,
        2.5f, float.NaN, 0, -2.6f, -0.4f, -2.6f, -2.2f, float.NaN, 0, 2.6f, -2.2f, 2.6f, -0.4f };
    for (int i = 0; i < p.Length; i += 2) l.Add(new V(p[i] * 3.7f, p[i + 1] * 3.7f));
    return l;
  }
  // writes that into the sky with smoke, all in one go. It hangs there for a while
  IEnumerator SkyArt(Jet j, int what, float sec) {
    List<V> q0 = Sketch(what), pt = new List<V>();
    List<float> len = new List<float>();
    List<bool> pen = new List<bool>();
    bool down = true;
    foreach (V v in q0) {
      if (float.IsNaN(v.x)) {
        down = false;
        continue;
      }
      int n = pt.Count;
      len.Add(n == 0 ? 0 : len[n - 1] + (float)Math.Sqrt((v.x - pt[n - 1].x) * (v.x - pt[n - 1].x) +
          (v.y - pt[n - 1].y) * (v.y - pt[n - 1].y)) * (down ? 1 : 0.6f));
      pt.Add(v);
      pen.Add(down);
      down = true;
    }
    int d = dir;
    V p0 = pt[0];
    float cx = Cl(X - d * 5 * u - p0.x * u, mon.Min + 36 * u, mon.Max - 36 * u), cy =
        Math.Max(mon.scr.Top + 44 * u, Y - p0.y * u);
    double t0 = Now;
    while (Now - t0 < 2.5 && (Math.Abs(cx + p0.x * u + d * 5 * u - X) > 2 * u || Math.Abs(cy + p0.y * u - Y) > 3 * u)) {
      JetStep(j, cx + p0.x * u + d * 5 * u, cy + p0.y * u, K.dtNow, 1);
      dir = d;
      yield return null;
    }
    float x0 = X, y0 = Y, put = 0, lx = X, ly = Y, all = len[len.Count - 1];
    int at = 1;
    t0 = Now;
    j.on = true;
    while (Now - t0 < sec) {
      float k = (float)((Now - t0) / sec), l = (Ease(k) * 0.3f + k * 0.7f) * all;
      while (at < pt.Count - 1 && len[at] < l) at++;
      float z = Cl((l - len[at - 1]) / Math.Max(0.001f, len[at] - len[at - 1]), 0, 1), px = cx +
          Lerp(pt[at - 1].x, pt[at].x, z) * u, py = cy + Lerp(pt[at - 1].y, pt[at].y, z) * u, w = Cl(k * 9, 0, 1);
      X = Lerp(x0, px + d * 5 * u, w);
      Y = Lerp(y0, py, w);
      j.vx = (X - lx) / Math.Max(0.001f, K.dtNow);
      j.vy = (Y - ly) / Math.Max(0.001f, K.dtNow);
      lx = X;
      ly = Y;
      jl += (Cl(j.vx / s * 0.11f, -34, 34) - jl) * Math.Min(1, K.dtNow * 6);
      dir = d;
      P.lean = jl * d;
      P.turn = 46;
      P.a0 = P.a1 = 1.3f;
      P.eyes = "strain";
      P.tuck = 0.2f;
      j.want = 0.7f + 0.3f * Sin2(Now * 21);
      if (l > put) {
        put = l + 1.9f;
        if (pen[at]) {
          float rx = Rnd(-0.5, 0.5) * u, ry = Rnd(-0.5, 0.5) * u;
          K.At(this, delegate {
            PFx f = K.Fx("puff", px + rx, py + ry);
            f.px = e;
            f.size = what == 2 ? 0.55f : 0.75f;
            f.life = sec * (1 - k) + 8.5f;
            f.a0 = 2.4f;
          });
        }
      }
      yield return null;
    }
    P.eyes = null;
    j.vx *= 0.4f;
    j.vy *= 0.4f;
    int away = d;
    if (cx + away * 42 * u > mon.Max || cx + away * 42 * u < mon.Min) away = -away;
    t0 = Now;
    while (Now - t0 < 1.6 && Math.Abs(cx + away * 41 * u - X) > 6 * u) {
      JetStep(j, cx + away * 41 * u, cy, K.dtNow, 1);
      yield return null;
    }
    t0 = Now;
    bool said = false;
    while (Now - t0 < 3.4) {
      JetStep(j, cx + away * 41 * u, cy, K.dtNow, 1);
      dir = -away;
      P.eyes = Now - t0 < 0.8 ? "big" : "happy";
      if (!said && Now - t0 > 0.8) {
        said = true;
        SayX(what == 2 ? "jet.me" : "jet.art");
      }
      yield return null;
    }
    P.eyes = null;
  }
  public IEnumerator S_Jet() {
    // 0 he draws something into the sky, and then the thing is hot, 1 it stops and catches again, his face is black, 2 the straps come off
    if (!OnSurf) yield break;
    Goal sp = FarSpot(480, 34, 0.45, 0.35);
    Jet j = null;
    int way = Way(3);
    jl = jw = 0;
    double t0;
    try {
      yield return LookTo(sp);
      P.lx = 0;
      yield return RoomFor(18, 30);
      if (!OnSurf) yield break;
      j = new Jet(this);
      j.Puffs(5, 7);
      q.v -= 4;
      P.turn = 40;
      yield return 0.5f;
      P.turn = 62;
      P.lx = -dir;
      P.a0 = 0.6f;
      yield return 0.8f;
      P.lx = 0;
      P.a0 = 0;
      P.turn = 40;
      yield return Smile(0.6f);
      // the manual: this way up? That way up? Over the shoulder with it
      yield return Fetch(1, "paper");
      P.a1 = 1.3f;
      P.f1 = 2.2f;
      P.turn = 30;
      P.ly = 0.5f;
      P.lx = 0.4f * dir;
      yield return 1.3f;
      Look m = hold[1];
      yield return For(0.3, delegate(float k) { m.ang = 180 * Ease(k); });
      P.lean = 5;
      yield return 1.1f;
      yield return For(0.25, delegate(float k) { m.ang = 180 + 90 * Ease(k); });
      P.eyes = "half";
      P.lx = P.ly = 0;
      P.lean = 0;
      yield return 0.8f;
      SayX("jet.manual");
      yield return 1.8f;
      if (!OnSurf) yield break;
      P.eyes = "happy";
      P.a1 = 2.2f;
      yield return 0.12f;
      Thing pm = Toss(1, -dir * 120 * s, -260 * s, 0);
      if (pm != null) {
        pm.glide = 90;
        pm.Let();
      }
      P.a1 = P.f1 = 0;
      yield return 0.6f;
      P.eyes = null;
      yield return Dusting();
      yield return JetOn(j);
      if (!OnSurf) yield break;
      // three, two, one. Nothing
      P.turn = 18;
      SayX("jet.count");
      for (int i = 0; i < 3; i++) {
        P.hip = 2.1f;
        P.q = -0.06f;
        yield return 0.12f;
        P.hip = 3;
        P.q = 0;
        q.v += 3;
        yield return 0.6f;
      }
      P.hip = 1.5f;
      P.eyes = "closed";
      P.a0 = P.a1 = 1.1f;
      P.ly = -0.5f;
      yield return 1.1f;
      P.eyes = "wink";
      yield return 0.6f;
      P.eyes = null;
      P.hip = 3;
      P.a0 = P.a1 = 0;
      P.ly = 0;
      // a look over his shoulder, a shake, a slap. Now it goes
      P.turn = 62;
      P.lx = -1;
      yield return 0.9f;
      for (int i = 0; i < 3; i++) {
        j.shake = 1;
        P.bx = 0.6f;
        yield return 0.07f;
        P.bx = -0.6f;
        yield return 0.07f;
      }
      P.bx = 0;
      j.shake = 0;
      yield return 0.35f;
      P.a0 = 1.1f;
      P.f0 = -2.6f;
      yield return 0.12f;
      q.v -= 3;
      j.want = 0.5f;
      yield return 0.09f;
      j.want = 0;
      P.a0 = P.f0 = 0;
      yield return 0.3f;
      P.lx = 0;
      P.turn = 30;
      yield return 0.35f;
      if (!OnSurf) yield break;
      act.prio = 2;
      Lift();
      jl = 0;
      dir = sp.x >= X ? 1 : -1;
      j.on = true;
      j.want = 1;
      j.vy = -430 * s;
      K.Dust(X, Y, 12, s);
      P.eyes = "big";
      P.mouth = "open";
      t0 = Now;
      float spin = 0, xs = X;
      while (Now - t0 < 1.5) {
        float dt = K.dtNow, k = (float)(Now - t0);
        j.want = 1;
        j.vy += 235 * s * dt;
        Y = Math.Max(mon.scr.Top + 20 * u, Y + j.vy * dt);
        spin += dt * 620;
        X = Cl(X + (float)Math.Cos(k * 11) * 190 * s * dt, mon.Min + 8 * u, mon.Max - 8 * u);
        P.lean = 26 * Sin2(k * 11);
        P.turn = (spin % 360) > 180 ? spin % 360 - 360 : spin % 360;
        P.a0 = P.a1 = 2.1f;
        yield return null;
      }
      P.mouth = null;
      P.eyes = "strain";
      dir = sp.x >= X ? 1 : -1;
      P.turn = 46;
      yield return JetHold(j, X, Y, 1.2f);
      P.eyes = "big";
      SayX("jet.whoa");
      yield return JetHold(j, X, Y, 2.0f);
      P.eyes = null;
      float cy = Cruise(sp, 34, 64);
      float mid = Lerp(X, sp.x, way == 0 ? 0.4f : 0.5f);
      t0 = Now;
      while (Now - t0 < 6 && Math.Abs(mid - X) > 22 * u) {
        JetStep(j, sp.x, cy, K.dtNow, 1);
        P.eyes = Now - t0 > 0.8 ? "happy" : null;
        yield return null;
      }
      P.eyes = null;
      // coughs, stops, falls like a stone. Catches again a hand above the floor
      if (way == 1) {
        P.eyes = "big";
        for (int i = 0; i < 4; i++) {
          double t1 = Now;
          while (Now - t1 < 0.2) {
            JetStep(j, sp.x, Y + 16 * u, K.dtNow, 0.35f);
            j.want = Now - t1 < 0.08 ? 0.6f : 0;
            yield return null;
          }
          K.Fx("smoke", X, Y);
        }
        P.a0 = P.a1 = 2.2f;
        float lim = mon.ground - 12 * u;
        t0 = Now;
        while (Y < lim && Now - t0 < 2) {
          JetStep(j, X + j.vx * 0.3f, Y + 60 * u, K.dtNow, 0);
          P.a0 = 2.2f + 0.4f * Sin2(Now * 25);
          P.a1 = 2.2f - 0.4f * Sin2(Now * 25);
          P.mouth = "open";
          if (Now - t0 > 0.5) { j.want = Now * 7 % 1 < 0.3 ? 0.5f : 0; }
          yield return null;
        }
        P.mouth = null;
        j.vy = -120 * s;
        j.on = true;
        K.Dust(X, mon.ground, 12, s);
        P.eyes = "closed";
        yield return JetHold(j, X, lim - 24 * u, 1.3f);
        P.eyes = "strain";
        yield return JetGo(j, sp, 24 * u, 14 * u, 5);
        P.eyes = null;
        yield return JetLand(j, sp);
        if (!OnSurf) yield break;
        act.prio = 1;
        // a last bang: his face is black
        P.turn = 20;
        P.eyes = "happy";
        yield return 0.9f;
        K.At(this, delegate {
          for (int i = 0; i < 14; i++) {
            PFx f = K.Fx("smoke", X + Rnd(-9, 9) * u, Y - Rnd(0, 14) * u);
            f.px = e;
            f.vy = -Rnd(20, 70) * s;
            f.vx = Rnd(-50, 50) * s;
            f.drag = 2;
            f.life = Rnd(0.6, 1.1);
          }
        });
        j.End();
        j = null;
        P.eyes = "soot";
        P.a0 = P.a1 = 1.2f;
        q.v += 6;
        yield return 1.4f;
        P.eyes = "sootshut";
        P.a0 = P.a1 = 0;
        yield return 0.25f;
        P.eyes = "soot";
        yield return 0.5f;
        SayX("jet.soot");
        yield return 1.6f;
        P.eyes = "sootshut";
        yield return 0.2f;
        P.eyes = "soot";
        yield return 0.7f;
        yield return Shake();
        yield return Brush();
        yield return 0.4f;
      }   // the straps come off. The pack goes on without him
      else if (way == 2) {
        P.eyes = "happy";
        yield return JetHold(j, X, Y, 1.2f);
        P.eyes = "big";
        Jet j0 = j;
        j = null;
        j0.Let();
        K.Bang(this);
        Lift();
        t0 = Now;
        while (Now - t0 < 1.0) {
          P.turn = 12;
          P.lean = 0;
          P.ly = Now - t0 > 0.6 ? 1 : -1;
          P.a0 = P.a1 = 0.4f;
          X += dir * 40 * s * K.dtNow;
          X -= OverEdge();
          yield return null;
        }
        P.ly = 0;
        Drop0(dir * 40 * s, 0);
        yield return Falling(null);
        if (!OnSurf) yield break;
        act.prio = 1;
        P.eyes = null;
        P.turn = 24;
        P.ly = -1;
        yield return 1.2f;
        P.a1 = 1.7f;
        P.f1 = 1;
        yield return 0.9f;
        P.a1 = 0;
        P.f1 = 0;
        P.ly = 0;
        SayX("jet.straps");
        yield return 1.7f;
        yield return Shrug();
        yield return 0.4f;
      }   // draws a heart, a star or himself out of smoke. Then down, and the thing is hot
      else {
        int art = rnd.Next(3);
        yield return SkyArt(j, art, art == 2 ? 7.2f : 5.2f);
        yield return JetGo(j, sp, 22 * u, 14 * u, 7);
        yield return JetLand(j, sp);
        if (!OnSurf) yield break;
        act.prio = 1;
        P.eyes = "happy";
        yield return 0.7f;
        P.turn = 62;
        P.lx = -dir;
        yield return 0.4f;
        P.a0 = 1.2f;
        P.f0 = -2;
        yield return 0.2f;
        for (int i = 0; i < 2; i++) {
          P.f0 = -3;
          j.shake = 0.8f;
          yield return 0.12f;
          P.f0 = -1.6f;
          j.shake = 0;
          yield return 0.16f;
        }
        P.f0 = -3;
        yield return 0.35f;
        P.eyes = "big";
        P.a0 = P.f0 = 0;
        P.lx = 0;
        P.turn = 24;
        Hop(12);
        K.At(this, delegate {
          V t = j.At(-8, -5, 7);
          PFx f = K.Fx("smoke", t.x, t.y);
          f.px = e;
          f.vy = -30 * s;
          f.life = 0.9f;
        });
        while (surf == "air") yield return null;
        if (!OnSurf) yield break;
        SayX("jet.hot");
        for (int i = 0; i < 3; i++) {
          P.eyes = "closed";
          P.mouth = "o";
          yield return Hold(6.6f, -3.4f, 0.4);
          K.At(this, delegate {
            V w = OnBody(8, -4);
            PFx f = K.Fx("dust", w.x, w.y);
            f.px = e;
            f.vx = dir * 40 * s;
            f.drag = 3;
            f.life = 0.4f;
          });
          P.mouth = null;
          yield return Hold(6.6f, -2.6f, 0.2);
        }
        NoHands();
        P.front = false;
        P.eyes = null;
        yield return 0.6f;
        Vector0(j);
        j = null;
        q.v += 3;
        yield return 0.5f;
      }
    } finally {
      P.eyes = null;
      P.mouth = null;
      footOn = null;
      if (j != null) {
        if (surf != "wall" && surf != "air" && surf != "held") j.cold = true;
        j.Let();
      }
    }
  }

  // ================= paper plane =================
  // runs behind it and jumps, but the plane is quicker: it slides off without him, and he sits on the floor
  IEnumerator DartSlip(Dart d) {
    yield return Go(d.x - d.dir * 21 * u, "walk", 1);
    if (!OnSurf) yield break;
    dir = d.dir;
    P.turn = 44;
    P.a0 = P.a1 = 0.7f;
    P.f0 = P.f1 = 3;
    P.lean = 16;
    yield return 0.35f;
    float v = 40 * s, x0 = d.x, lim = d.dir > 0 ? SurfMax() - 12 * u : SurfMin() + 12 * u;
    while (Math.Abs(d.x - x0) < 13 * u) {
      v += 800 * s * K.dtNow;
      d.x += dir * v * K.dtNow;
      X = d.x - dir * 21 * u;
      VX = dir * v;
      SetGait("run");
      goalX = X + dir * 60 * u;
      yield return null;
      if (!OnSurf) yield break;
    }
    goalX = float.NaN;
    P.lean = 0;
    P.a0 = P.a1 = 1.8f;
    P.f0 = P.f1 = 0;
    P.eyes = "happy";
    Hop(12);
    VX = dir * 60 * s;
    v *= 1.7f;
    while (surf == "air") {
      v *= 1 - 1.2f * K.dtNow;
      d.x = dir > 0 ? Math.Min(lim, d.x + v * K.dtNow) : Math.Max(lim, d.x - v * K.dtNow);
      if (VY > 0) P.eyes = "big";
      yield return null;
    }
    if (!OnSurf) yield break;
    P.sit = 1;
    P.a0 = P.a1 = 0.4f;
    P.eyes = "big";
    q.v -= 9;
    hip.v -= 24;
    Poof(X, Y, 7);
    Stars(4);
    double t0 = Now;
    while (v > 14 * s && Now - t0 < 2) {
      v -= (120 * s + v * 1.6f) * K.dtNow;
      d.x = dir > 0 ? Math.Min(lim, d.x + v * K.dtNow) : Math.Max(lim, d.x - v * K.dtNow);
      if (Chance(0.2)) K.Dust(d.x - dir * 14 * u, d.y, 1, s);
      LookAt(d.x, d.y - 4 * u, false);
      yield return null;
    }
    yield return 0.5f;
    if (!OnSurf) yield break;
    P.eyes = null;
    P.lx = P.ly = 0;
    SayX("dart.slip");
    yield return 1.8f;
    P.sit = 0;
    q.v += 4;
    yield return 0.35f;
    yield return Dusting();
  }
  public IEnumerator S_Dart() {
    // 0 a long glide, 1 nose first, 2 down like a leaf
    if (!OnSurf) yield break;
    float lo = mon.Min, hi = mon.Max;
    int d0 = X < Lerp(lo, hi, 0.4f) ? 1 : X > Lerp(lo, hi, 0.6f) ? -1 : Chance(0.5) ? 1 : -1;
    if (surf == "win" && SurfMax() - SurfMin() < 110 * u) yield break;
    Dart d = null;
    int way = Way(3);
    double t0;
    try {
      // a small one first. It flies, and how
      dir = d0;
      yield return RoomFor(26, 78);
      if (!OnSurf) yield break;
      d0 = dir;
      P.turn = 34;
      yield return Fetch(1, "paper");
      P.ly = 0.4f;
      yield return 0.9f;
      P.hip = 2.4f;
      for (int i = 0; i < 3; i++) {
        HandsTo(5, -3, 7 - 2 * i);
        hold[1].grow = 1 - 0.15f * i;
        q.v += 1.5f;
        yield return 0.3f;
      }
      P.on0 = P.on1 = P.front = false;
      P.ly = 0;
      P.hip = 3;
      Empty(1);
      P.h1 = "plane";
      q.v += 4;
      P.a1 = 1.2f;
      P.f1 = 1.4f;
      yield return Smile(0.8f);
      P.a1 = 0.6f;
      P.f1 = -1.6f;
      P.lean = -8;
      yield return 0.4f;
      P.lean = 9;
      P.a1 = 1.9f;
      P.f1 = 2.2f;
      V h0 = Hand(1);
      P.h1 = null;
      Toy tp = K.AddToy("plane", h0.x + dir * 4 * u, h0.y - 2 * u);
      tp.vx = dir * 235 * s;
      tp.vy = -70 * s;
      tp.dir = dir;
      tp.life = 34;
      yield return 0.25f;
      P.a1 = P.f1 = 0;
      P.lean = 0;
      t0 = Now;
      while (!tp.rest && Now - t0 < 5) {
        LookAt(tp.x, tp.y, true);
        P.eyes = Now - t0 > 0.6 ? "happy" : null;
        yield return null;
      }
      P.eyes = null;
      if (!OnSurf) yield break;
      // the small plane, himself, the small plane. He needs a bigger one
      LookAt(tp.x, tp.y, false);
      yield return 0.6f;
      P.lx = 0;
      P.ly = 0.9f;
      yield return 0.7f;
      LookAt(tp.x, tp.y, false);
      yield return 0.5f;
      P.lx = P.ly = 0;
      P.eyes = "star";
      q.v += 5;
      yield return 0.6f;
      P.eyes = null;
      dir = d0;
      P.turn = 40;
      yield return Fetch(1, "paper");
      yield return Bend(0.25f);
      P.h1 = null;
      d = new Dart(this);
      d.sz = FORE;
      d.fold = 0;
      d.x = Cl(X + d0 * 21 * u, SurfMin() + 8 * u, SurfMax() - 8 * u);
      d.y = Y;
      d.landY = Y;
      d.dir = d0;
      d.Puffs(5, 8);
      yield return Unbend();
      if (!OnSurf) yield break;
      yield return StepBack(4, 0.35f);
      yield return 0.4f;
      if (!OnSurf) yield break;
      yield return Go(d.x - d0 * 19 * u, "walk", 1);
      dir = d0;
      SayX("dart.fold");
      yield return DartFold(d, false, 2.1f);
      if (!OnSurf) yield break;
      P.eyes = "happy";
      yield return 0.5f;
      P.eyes = null;
      yield return RoundIt(d, 28);
      if (!OnSurf) yield break;
      yield return Gauge(1.0f);
      yield return Go(d.x - d0 * 27 * u, "walk");
      if (!OnSurf) yield break;
      yield return DartSlip(d);
      if (!OnSurf) yield break;
      act.prio = 2;
      yield return Go(d.x - d.dir * 21 * u, "trot", 1);
      if (!OnSurf) yield break;
      dir = d.dir;
      P.turn = 44;
      P.eyes = "strain";
      yield return 0.5f;
      P.eyes = null;
      if ((mon.Small || WallSide(d.dir)) && (d.dir > 0 ? SurfMax() - d.x : d.x - SurfMin()) < 30 * u) {
        d.dir = -d.dir;
        yield return 0.4f;
        yield return Go(d.x - d.dir * 21 * u, "trot", 1);
        if (!OnSurf) yield break;
      }
      d0 = d.dir;
      yield return DartPush(d);
      if (surf != "wall") yield break;
      d.landY = float.NaN;
      d.g = 0.55f;
      d.v = 520 * s;
      Gust(5, -d0);
      P.eyes = "big";
      t0 = Now;
      double g1 = 0;
      float floor = mon.ground;
      bool dive = false, stall = false, said = false;
      float air = way == 0 ? 7.5f : 4.6f;
      while (Now - t0 < 16) {
        // a wall ahead: pulls up and turns over at the top
        floor = mon.ground;
        float up = floor - d.y, side = d.dir > 0 ? mon.scr.Right - d.x : d.x - mon.scr.Left, hold1 = 0;
        bool wall = Frame(d.dir);
        if (wall && side < 95 * u && !dive) hold1 = 3.4f;
        // a breeze carries him for a while
        if (way > 0 && !stall && Now - t0 > air && side > 110 * u) stall = true;
        if (stall && !dive) hold1 = d.y < mon.scr.Top + 40 * u ? 1 : 2.9f;
        if (stall && !dive && way == 1 && (d.v < 175 * s || d.g > 1.3f)) {
          dive = true;
          d.v = Math.Max(d.v, 90 * s);
          P.eyes = "big";
          K.Bang(this);
        }
        if (dive) hold1 = -3.5f;
        else if (up < 26 * u && d.g < -0.12f) hold1 = 3.2f;
        else if (up < 16 * u && d.v < 300 * s) hold1 = Now - t0 < air ? 1.4f : -0.5f;
        if (d.y < mon.scr.Top + 34 * u && !stall) hold1 = -2.5f;
        if (Now - t0 < air && !stall && !dive && d.v < 330 * s) d.v += 210 * s * K.dtNow;
        d.Glide(K.dtNow, hold1);
        OnDart(d, 0);
        P.eyes = dive || d.v < 200 * s ? "big" : d.g < -0.2f ? "strain" : "happy";
        P.a0 = P.a1 = d.g < -0.3f ? 2.1f : 0.6f;
        P.f0 = P.f1 = d.g < -0.3f ? 0 : 1.4f;
        if (Now > g1 && d.v > 420 * s) {
          g1 = Now + 0.07;
          Gust(1, -d.dir);
        }
        if (!said && Now - t0 > 1.6) {
          said = true;
          SayX("dart.fly");
        }
        if (way == 2 && stall && (d.v < 175 * s || d.g > 1.2f)) break;
        if (d.y > floor - 0.6f * u) break;
        yield return null;
      }
      // hangs still and comes down like a leaf, from side to side
      if (way == 2 && d.y < mon.ground - 8 * u) {
        float x0 = d.x, y0 = d.y;
        int dd = d.dir;
        t0 = Now;
        P.eyes = "big";
        while (Now - t0 < 12) {
          float k = (float)(Now - t0), w = 2.6f;
          d.x = x0 + dd * 26 * u * Sin2(k * w);
          float sw = (float)Math.Cos(k * w);
          d.y += (62 - 40 * Math.Abs(Sin2(k * w))) * 1.35f * s * K.dtNow;
          d.tilt = -27 * Sin2(k * w);
          OnDart(d, 0);
          P.a0 = 1.6f + 0.8f * sw;
          P.a1 = 1.6f - 0.8f * sw;
          if (d.y > mon.ground - 0.6f * u) break;
          yield return null;
        }
      }
      // nose first. The plane stands there, he goes on
      d.y = mon.ground;
      d.landY = mon.ground;
      if (dive) {
        d.tilt = 66 * d.dir;
        d.crumple = 1;
        d.quiver = 1.6f;
        d.y = mon.ground - 6 * u;
        K.Dust(d.x, mon.ground, 10, s);
        float vx = d.dir * 170 * s;
        Drop0(vx, -190 * s);
        tumble = true;
        double t1 = Now;
        while (surf == "air") {
          d.quiver = Math.Max(0, 1.6f - (float)(Now - t1) * 2);
          P.eyes = "big";
          yield return null;
        }
        d.quiver = 0;
        yield return Recover(1);
        if (!OnSurf) yield break;
        act.prio = 1;
        dir = d.x >= X ? 1 : -1;
        P.turn = 44;
        P.eyes = "grumpy";
        yield return 0.9f;
        yield return Go(d.x - dir * 14 * u, "walk", 1);
        if (!OnSurf) yield break;
        P.eyes = null;
        P.ly = 0.4f;
        yield return 0.7f;
        P.ly = 0;
        SayX("dart.nose");
        yield return 1.9f;
        P.a1 = 0.8f;
        P.f1 = 3;
        yield return 0.3f;
        d.tilt = 30 * d.dir;
        yield return 0.15f;
        d.Puffs(6, 7);
        d.End();
        Take(1, "paperball");
        P.a1 = 0.9f;
        P.f1 = 1.4f;
        q.v += 3;
        yield return 0.8f;
        if (!OnSurf) yield break;
        // two, three times up in the air, and one to his head
        for (int i = 0; i < 2; i++) {
          P.a1 = 0.6f;
          yield return 0.12f;
          P.a1 = 1.8f;
          Thing up1 = Toss(1, 0, -(200 + 60 * i) * s, dir * 200, 2);
          if (up1 == null) break;
          P.ly = -1;
          V hx = Hand(1);
          t0 = Now;
          while (Now - t0 < 1.6 && !(up1.vy > 0 && up1.y > hx.y)) yield return null;
          P.ly = 0;
          Catch(up1, 1);
          q.v -= 2;
          yield return 0.2f;
        }
        P.a1 = -0.3f;
        P.f1 = -2.4f;
        yield return 0.25f;
        P.a1 = 1.9f;
        P.f1 = 2.4f;
        Thing pb = Toss(1, dir * 230 * s, -260 * s, dir * 420);
        if (pb != null) pb.Let();
        yield return 0.9f;
        P.a1 = P.f1 = 0;
        P.ly = 0;
        P.eyes = "happy";
        yield return 0.5f;
        P.eyes = null;
      } else {
        float v = way == 2 ? 30 * s : Math.Max(150 * s, d.v * 0.8f);
        double g2 = 0;
        d.tilt = 0;
        q.v -= 6;
        K.Dust(d.x, d.y, 7, s);
        t0 = Now;
        while (v > 12 * s) {
          v -= (150 * s + v * 0.6f) * K.dtNow;
          d.x = Cl(d.x + d.dir * v * K.dtNow, mon.Min, mon.Max);
          d.tilt = Cl(4 * Sin2((Now - t0) * 14) * v / (300 * s), -5, 5);
          OnDart(d, 0);
          P.eyes = "happy";
          P.a0 = P.a1 = 2.1f;
          if (Now > g2) {
            g2 = Now + 0.06;
            K.Dust(d.x - d.dir * 14 * u, d.y, 1, s);
          }
          yield return null;
        }
        d.tilt = 9 * d.dir;
        t0 = Now;
        while (Now - t0 < 0.7) {
          OnDart(d, 0);
          P.a0 = P.a1 = 1.2f;
          yield return null;
        }
        Goal sp = new Goal(K, mon, d.x);
        yield return HopOut(d, sp, (d.x + 24 * u > mon.Max ? -1 : 1) * 22 * u);
        if (!OnSurf) yield break;
        act.prio = 1;
        yield return SeaLegs(1.0f);
        dir = d.x >= X ? 1 : -1;
        P.turn = 18;
        P.eyes = "happy";
        SayX(way == 2 ? "dart.leaf" : "dart.done");
        P.a0 = P.a1 = 2.2f;
        yield return 1.1f;
        P.a0 = P.a1 = 0.3f;
        P.lean = 18;
        yield return 0.8f;
        P.lean = 0;
        P.a0 = P.a1 = 0;
        yield return 0.4f;
        P.eyes = null;
        // folds it back into a sheet, fold by fold, smooths it out, puts it away
        yield return Go(d.x - dir * 20 * u, "walk", 1);
        if (!OnSurf) yield break;
        P.turn = 42;
        for (int i = 2; i >= 0; i--) {
          P.hip = 2;
          P.lean = 9;
          P.a1 = 1;
          P.f1 = 2.6f;
          yield return 0.2f;
          d.fold = i;
          d.Puffs(2, 4);
          P.a1 = 0.3f;
          P.hip = 3;
          P.lean = 0;
          yield return 0.28f;
        }
        yield return Bend(0.25f);
        d.End();
        Take(1, "paper");
        yield return Unbend();
        P.a1 = 0.9f;
        P.f1 = 1.4f;
        P.ly = 0.4f;
        yield return 0.7f;
        P.ly = 0;
        yield return Stow(1);
      }
    } finally {
      P.eyes = null;
      P.tuck = 0;
      if (P.h1 == "plane") P.h1 = null;
      if (d != null) d.Let();
    }
  }

  // ================= carpet =================
  // sits on it and waits; f = what the carpet does
  IEnumerator OnRug(Carpet c, float sec, Action<float> f) {
    double t0 = Now;
    while (Now - t0 < sec) {
      OnCarpet(c, 0);
      if (f != null) f((float)(Now - t0));
      yield return null;
    }
  }
  public IEnumerator S_Carpet() {
    // 0 it bows, 1 it throws him off and is sorry, 2 it rolls him up
    if (!OnSurf) yield break;
    Goal sp = FarSpot(480, 44, 0.45, 0.35);
    if (SurfMax() - SurfMin() < 100 * u) yield break;
    Carpet c = null;
    int way = Way(3);
    double t0;
    try {
      yield return LookTo(sp);
      P.lx = 0;
      yield return RoomFor(18, 76);
      if (!OnSurf) yield break;
      c = new Carpet(this);
      c.sz = FORE;
      c.rolled = 1;
      c.x = Cl(X + dir * 26 * u, SurfMin() + 14 * u, SurfMax() - 14 * u);
      c.y = c.landY = Y;
      c.dir = dir;
      c.wave = 0.1f;
      c.Puffs(5, 8);
      yield return 0.7f;
      P.a1 = 1;
      P.f1 = 2;
      P.lean = 8;
      yield return 0.25f;
      P.a1 = 0.3f;
      P.f1 = 3;
      q.v += 3;
      yield return CarpetOut(c, false);
      P.a1 = P.f1 = 0;
      P.lean = 0;
      if (!OnSurf) yield break;
      yield return Smile(0.7f);
      // a foot on it: it slides away from under him. And again
      int d = dir;
      for (int i = 0; i < 2; i++) {
        yield return Go(c.x - d * 23 * u, "walk", 1);
        if (!OnSurf) yield break;
        dir = d;
        P.turn = 44;
        P.ly = 0.7f;
        yield return 0.35f;
        P.lean = 7;
        P.a0 = 0.6f;
        yield return 0.2f;
        float cx0 = c.x, cx1 = c.x + d * 15 * u;
        if (cx1 > SurfMax() - 12 * u || cx1 < SurfMin() + 12 * u) break;
        q.v += 4;
        P.eyes = "big";
        yield return For(0.34, delegate(float k) {
          c.x = Lerp(cx0, cx1, Ease(k));
          c.wave = 0.2f + 1.5f * Sin2(k * 3.14159);
          P.lean = 7 + 9 * k;
        });
        c.wave = 0.15f;
        yield return 0.3f;
        P.lean = -4;
        yield return 0.2f;
        P.lean = 0;
        P.a0 = 0;
        P.ly = 0;
        P.eyes = i == 0 ? null : "half";
        yield return 0.6f;
      }
      if (!OnSurf) yield break;
      P.lean = 0;
      P.a0 = 0;
      P.ly = 0;
      P.eyes = null;
      SayX("carpet.shy");
      yield return 1.9f;
      if (!OnSurf) yield break;
      // it turns round and lifts its head a little. He strokes it
      c.dir = -d;
      yield return 0.5f;
      yield return For(0.5, delegate(float k) { c.rear = 0.35f * Ease(k); });
      P.eyes = "happy";
      yield return Go(c.x - d * 25 * u, "sneak", 1);
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 44;
      P.hip = 2.2f;
      P.lean = 9;
      for (int i = 0; i < 4; i++) {
        P.a1 = 1.1f;
        P.f1 = 3;
        c.nod = 0.5f;
        yield return 0.2f;
        P.a1 = 0.7f;
        c.nod = -0.1f;
        q.v -= 1;
        yield return 0.2f;
      }
      K.At(this, delegate {
        PFx h = K.Fx("heart", (X + c.x) / 2, Y - 15 * u);
        h.vy = -30 * s;
      });
      P.a1 = P.f1 = 0;
      P.hip = 3;
      P.lean = 0;
      yield return For(0.8, delegate(float k) { c.nod = 0.7f * Sin2(k * 19); });
      c.nod = 0;
      yield return For(0.35, delegate(float k) { c.rear = 0.35f * (1 - Ease(k)); });
      c.rear = 0;
      P.eyes = null;
      yield return 0.3f;
      if (!OnSurf) yield break;
      act.prio = 2;
      yield return HopIn(c, 0, c.Yat(0) - 0.5f);
      if (surf != "wall") yield break;
      c.dir = dir = sp.x >= c.x ? 1 : -1;
      // the magic word. No. No. Oh, that one
      yield return OnRug(c, 0.6f, delegate(float k) { P.turn = 14; });
      SayX("carpet.word");
      yield return OnRug(c, 2.4f, delegate(float k) {
        P.turn = 20;
        P.a0 = P.a1 = k < 1.7f ? 2.2f + 0.2f * Sin2(k * 9) : 0;
        P.eyes = k < 1.7f ? "hero" : null;
        P.ly = k > 1.9f ? 0.9f : 0;
      });
      yield return OnRug(c, 0.9f, delegate(float k) {
        P.turn = k < 0.45f ? 40 : -40;
        P.ly = 0.8f;
      });
      P.ly = 0;
      yield return OnRug(c, 0.8f, delegate(float k) {
        P.turn = 14;
        P.eyes = "half";
      });
      P.eyes = "happy";
      SayX("carpet.please");
      yield return OnRug(c, 1.7f, delegate(float k) {
        P.turn = 14;
        P.a0 = P.a1 = 0.5f;
        P.lean += 5 * Sin2(Cl(k, 0, 1) * 3.14159);
      });
      P.a0 = P.a1 = 0;
      yield return OnRug(c, 0.7f, delegate(float k) {
        c.nod = 0.8f * Sin2(k * 18);
        P.turn = 0;
        P.eyes = "big";
      });
      c.nod = 0;
      P.eyes = "star";
      yield return CarpetRise(c, 20 * u, 1.3f);
      c.landY = float.NaN;
      P.eyes = null;
      float cy = Cruise(sp, 32, 60), dy = mon.ground - cy;
      Goal mid = new Goal(K, mon, Lerp(c.x, sp.x, 0.55f));
      yield return CarpetGo(c, mid, dy, 250, 26 * u, 2.2);
      SayX("carpet.fly");
      yield return CarpetGo(c, mid, dy, 250, 26 * u, 7);
      // it has had enough of him: bucks like a horse, he flies off. Then it is sorry
      if (way == 1 && surf == "wall") {
        P.eyes = "big";
        for (int i = 0; i < 4; i++) {
          t0 = Now;
          while (Now - t0 < 0.42) {
            float k = (float)((Now - t0) / 0.42);
            c.rear = i % 2 == 0 ? 1.1f * Sin2(k * 3.14159) : 0;
            c.tailUp = i % 2 == 1 ? 1.2f * Sin2(k * 3.14159) : 0;
            c.tilt = (i % 2 == 0 ? -26 : 26) * dir * Sin2(k * 3.14159);
            c.y -= 40 * s * K.dtNow * (float)Math.Cos(k * 6.28);
            OnCarpet(c, 0);
            P.a0 = P.a1 = 2;
            P.lean = c.tilt * dir;
            yield return null;
          }
        }
        c.tailUp = 0;
        c.rear = 0;
        c.tilt = 0;
        float gx = X;
        Drop0(dir * 90 * s, -260 * s);
        tumble = true;
        while (surf == "air") {
          c.Fly(gx - dir * 34 * u, Math.Min(mon.ground, Y) - 40 * u, K.dtNow, 160 * s);
          c.wag = 1;
          c.nod = 1.2f * Sin2(Now * 21);
          yield return null;
        }
        act.prio = 1;
        yield return Along(Recover(1), delegate { c.Fly(gx - dir * 34 * u, Y - 36 * u, K.dtNow, 120 * s); });
        if (!OnSurf) yield break;
        dir = c.x >= X ? 1 : -1;
        c.dir = -dir;
        P.turn = 44;
        P.eyes = "grumpy";
        SayX("carpet.thrown");
        t0 = Now;
        while (Now - t0 < 3.4) {
          c.Fly(X + dir * 34 * u, Y - (Now - t0 < 1.6 ? 26 : 5) * u, K.dtNow, 90 * s);
          c.dir = -dir;
          c.rear = 0.5f;
          c.nod = 0.9f * Sin2((Now - t0) * 5);
          yield return null;
        }
        P.eyes = null;
        P.turn = 20;
        P.lx = -0.8f;
        yield return 0.7f;
        P.lx = 0.4f;
        yield return 0.5f;
        P.lx = 0;
        P.turn = 44;
        P.a1 = 1.3f;
        P.f1 = 3;
        P.eyes = "happy";
        for (int i = 0; i < 4; i++) {
          c.nod = 0.5f;
          P.a1 = 1.5f;
          yield return 0.17f;
          c.nod = -0.2f;
          P.a1 = 1.1f;
          yield return 0.17f;
        }
        K.At(this, delegate {
          PFx h = K.Fx("heart", (X + c.x) / 2, Y - 15 * u);
          h.vy = -30 * s;
        });
        P.a1 = P.f1 = 0;
        SayX("carpet.sorry");
        yield return 2.1f;
        c.dir = -dir;
        c.rear = 0;
        c.nod = 0;
        c.vy = -60 * s;
        c.Let();
        c = null;
        P.a1 = 1.9f;
        P.ly = -0.8f;
        for (int i = 0; i < 4; i++) {
          P.a1 = 2.2f;
          yield return 0.18f;
          P.a1 = 1.5f;
          yield return 0.18f;
        }
        P.a1 = 0;
        P.ly = 0;
        P.eyes = null;
        yield return 0.4f;
        yield break;
      }
      yield return CarpetGo(c, sp, 20 * u, 300, 12 * u, 9);
      yield return CarpetLand(c, sp);
      if (surf != "wall") yield break;
      // it rolls itself up, with him in it, and lets him spin out again
      if (way == 2) {
        if (!Down1(sp.h, 2)) {
          Drop0(0, 0);
          yield break;
        }
        act.prio = 1;
        P.tuck = 0;
        P.turn = 0;
        P.eyes = "happy";
        yield return 0.5f;
        P.eyes = "big";
        c.dir = 1;
        c.x = X;
        c.y = c.landY = Y;
        P.lx = -dir;
        yield return 0.4f;
        t0 = Now;
        while (Now - t0 < 0.55) {
          float k = (float)((Now - t0) / 0.55);
          c.wrap = Math.Max(0.02f, Ease(k));
          c.twist = 40 * k;
          P.lx = 0;
          c.x = X;
          yield return null;
        }
        c.wrap = 1;
        q.v -= 5;
        yield return 0.9f;
        P.lx = -1;
        yield return 0.45f;
        P.lx = 1;
        yield return 0.45f;
        P.lx = 0;
        SayX("carpet.roll");
        yield return 1.8f;
        for (int i = 0; i < 4; i++) {
          P.hip = 2;
          P.q = -0.1f;
          yield return 0.12f;
          P.hip = 3;
          P.q = 0;
          float hv0 = -190 * s, yy = 0;
          q.v += 4;
          while (true) {
            hv0 += 1500 * s * K.dtNow;
            yy += hv0 * K.dtNow;
            if (yy >= 0) break;
            P.dy = -yy / u;
            c.x = X;
            c.y = Y + yy;
            P.lean = (i % 2 == 0 ? 7 : -7);
            yield return null;
          }
          P.dy = 0;
          c.y = Y;
          P.lean = 0;
          q.v -= 4;
          K.Dust(X, Y, 2, s);
          yield return 0.14f;
        }
        P.eyes = "strain";
        t0 = Now;
        while (Now - t0 < 0.7) {
          P.lean = 4 * Sin2(Now * 40);
          yield return null;
        }
        P.lean = 0;
        P.eyes = "swirl";
        int d1 = X + 60 * u > SurfMax() ? -1 : 1;
        c.dir = d1;
        float x0 = X, x9 = Room(X + d1 * 36 * u);
        scripted = true;
        t0 = Now;
        while (Now - t0 < 0.95) {
          float k = (float)((Now - t0) / 0.95), a = 1080 * Ease(k);
          X = Lerp(x0, x9, Ease(k));
          c.x = X;
          c.wrap = Math.Max(0.02f, 1 - Ease(k));
          c.twist = -a * 0.15f;
          a %= 360;
          dir = 1;
          P.turn = a > 180 ? a - 360 : a;
          if (k > 0.7f) P.a0 = P.a1 = 1.4f;
          yield return null;
        }
        scripted = false;
        c.wrap = 0;
        c.sz = FORE;
        c.x = X - d1 * 32 * u;
        P.turn = 0;
        P.a0 = P.a1 = 0;
        yield return Dizzy(1.6);
        if (!OnSurf) yield break;
        dir = c.x >= X ? 1 : -1;
        P.turn = 44;
        P.eyes = "grumpy";
        yield return 0.8f;
        SayX("carpet.rolled");
        c.dir = -dir;
        yield return For(2.0, delegate(float k) {
          c.rear = 0.4f * Sin2(k * 3.14159);
          c.nod = 0.6f * Sin2(k * 16);
        });
        c.rear = c.nod = 0;
        P.eyes = null;
      }   // it bows, he bows
      else {
        P.eyes = "happy";
        yield return HopOut(c, sp, (Chance(0.5) ? 1 : -1) * 31 * u);
        if (!OnSurf) yield break;
        act.prio = 1;
        dir = c.x >= X ? 1 : -1;
        c.dir = -dir;
        P.turn = 34;
        yield return 0.5f;
        t0 = Now;
        while (Now - t0 < 1.0) {
          c.rear = 0.75f * Sin2(Cl((float)(Now - t0) * 3.3f, 0, 3.14159f));
          yield return null;
        }
        c.rear = 0;
        P.lean = 16;
        P.eyes = "closed";
        yield return 0.7f;
        P.lean = 0;
        P.eyes = "happy";
        yield return 0.3f;
        SayX("carpet.bye");
        yield return 1.9f;
        P.eyes = null;
      }
      if (!OnSurf) yield break;
      c.wave = 0.1f;
      yield return For(0.8, delegate(float k) { c.rolled = Ease(k); });
      c.rolled = 1;
      yield return 0.35f;
      if (!OnSurf) yield break;
      yield return Go(c.x - (c.x >= X ? 1 : -1) * 16 * u, "walk");
      yield return Pocket(c);
      P.eyes = null;
    } finally {
      P.eyes = null;
      P.tuck = 0;
      P.dy = 0;
      if (c != null) c.Let();
    }
  }
}
