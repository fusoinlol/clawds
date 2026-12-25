// Clawd the desktop pet: stories he plays alone, third batch, fifth part: a cloud of his own, the red button, a banana. Each one is a
// small film: how it begins, the first tries, the big moment (another one each time), what comes of it, and he clears it away himself.
// How they are made: see clawd_pet_solo1.cs. What he says: clawd_pet_words_play3.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ---------- shared ----------
  // black from head to foot: blinks, one small cloud of smoke, then he shakes it off
  IEnumerator SootOff() {
    float fl = Y;
    P.turn = 4;
    P.eyes = null;
    LookCursor(false);
    yield return 0.7f;
    P.lx = P.ly = 0;
    for (int i = 0; i < 2; i++) {
      P.lid = 1;
      yield return 0.12f;
      P.lid = 0;
      yield return 0.2f;
    }
    yield return 0.3f;
    P.mouth = "o";
    V m = OnBody(4, -5);
    K.At(this, delegate {
      PFx f = K.Fx("smoke", m.x, m.y);
      f.vy = -30 * s;
      f.life = 0.9f;
      f.px = e;
    });
    yield return 0.5f;
    P.mouth = null;
    if (!OnSurf) yield break;
    bool off = false;
    double t0 = Now;
    while (Now - t0 < 0.6) {
      float k = (float)((Now - t0) / 0.6);
      P.turn = 30 * Sin2(k * 38) * (1 - k * 0.4f);
      P.q = 0.06f * Sin2(k * 46);
      if (!off && k > 0.25f) {
        off = true;
        skin = null;
        K.At(this, delegate {
          for (int i = 0; i < 16; i++) {
            PFx f = K.Fx("crumb", X + Rnd(-7, 7) * u, Head.y + Rnd(0, 7) * u);
            f.vx = Rnd(-90, 90) * s;
            f.vy = -Rnd(10, 80) * s;
            f.g = 260 * s;
            f.drag = 2;
            f.life = Rnd(0.4, 0.8);
            f.size = Rnd(1, 2);
            f.floor = fl;
            f.col = Ink.H("#2B2B33");
          }
        });
      }
      yield return null;
    }
    P.turn = 14;
    P.q = 0;
    P.eyes = null;
    yield return 0.5f;
  }
  // straight down out of the sky onto something at height y, faster and faster; pose gets 0..1
  IEnumerator Plunge(float x, float y0, float y1, float v, Action<float> pose) {
    Lift();
    dyS.Snap(0);
    P.dy = 0;
    X = x;
    Y = y0;
    while (Y < y1) {
      v += 1000 * s * K.dtNow;
      Y = Math.Min(y1, Y + v * K.dtNow);
      X = x;
      if (pose != null) pose((Y - y0) / (y1 - y0));
      if (surf != "wall") yield break;
      yield return null;
    }
  }

  // ================= a cloud of his own =================
  void RainOn(Thing c, float w, double[] nx, float fl) {
    if (Now < nx[0]) return;
    nx[0] = Now + 0.026;
    for (int i = 0; i < 2; i++) {
      float rx = c.x + Rnd(-w, w) * u, ry = c.y - U(1.5f), end = OnSurf && Math.Abs(rx - X) < 7 * u && Head.y > ry
          ? Head.y : fl, v = 260 * s, g = 700 * s, T =
          (float)((-v + Math.Sqrt(v * v + 2 * g * Math.Max(1, end - ry))) / g);
      K.At(this, delegate {
        PFx f = K.Fx("drop", rx, ry);
        f.vy = v;
        f.g = g;
        f.life = T;
      });
    }
    if (!Chance(0.4)) return;
    bool on = Math.Abs(c.x - X) < (w + 5) * u && Chance(0.6);
    float sx = on ? X + Rnd(-6, 6) * u : c.x + Rnd(-w, w) * u, sy = on ? Head.y : fl;
    K.At(this, delegate {
      PFx f = K.Fx("crumb", sx, sy - u);
      f.vx = Rnd(-50, 50) * s;
      f.vy = -Rnd(40, 90) * s;
      f.g = 600 * s;
      f.life = 0.22f;
      f.size = 1;
      f.col = Ink.H("#9FD4FF");
    });
  }
  void Flash(Thing c, float x) {
    c.q.b = 1;
    Thing z = Air("bolt", x, Head.y + u, 2);
    z.dir = Chance(0.5) ? 1 : -1;
    z.Facing(90);
    z.flip = z.dir < 0;
    z.dir = 1;
    z.shadow = 0;
    double t0 = Now;
    z.onTick = delegate(Thing b) {
      if (Now - t0 > 0.13) {
        b.End();
        c.q.b = 0;
      }
    };
  }
  IEnumerator SlideDown(Thing rb, int d, Action<float> also) {
    double t0 = Now;
    const float T = 1.0f;
    while (Now - t0 < T) {
      float k = (float)((Now - t0) / T), f = Props.BowEnd * k * k;
      X = rb.x + d * U(Props.BowR * Sin2(f));
      Y = rb.y - U(Props.BowR * Cos2(f) - (Props.BowR - Props.BowH));
      P.lean = f * 50 - 12;
      P.sit = 1;
      P.turn = 50;
      dir = d;
      P.a0 = P.a1 = 2.0f + 0.3f * Sin2(k * 30);
      if (also != null) also(k);
      if (surf != "wall") yield break;
      if (Chance(0.5))
        K.At(this, delegate {
          PFx p = K.Fx("star", X - d * 5 * u, Y - 2 * u);
          p.life = 0.5f;
          p.vy = -20 * s;
        });
      yield return null;
    }
    P.sit = 0;
    P.lean = 0;
  }
  // a string from his paw to something that floats: the same rope he climbs with
  bool leash;
  void Leash(V a, V b) {
    if (!leash || rope.p == null) return;
    rope.a = a;
    rope.b = b;
    rope.pinB = true;
    RopeLen(Math.Max(3 * u, (b - a).Len * 1.06f));
    rope.p[0] = a;
    rope.p[rope.p.Length - 1] = b;
  }
  void NoLeash() {
    if (leash) rope.on = false;
    leash = false;
  }
  // it goes back up to where it came from. He waves after it
  IEnumerator CloudUp(Thing c, int d) {
    float x0 = c.x, v = 0;
    double t1 = Now;
    bool gone = false;
    c.onTick = delegate(Thing z) {
      float e = (float)(Now - t1), dt = K.dtNow;
      v += 170 * u * dt;
      z.y -= v * dt;
      z.x = x0 + d * 5 * u * Math.Min(1, e) + 1.5f * u * Sin2(e * 3);
      z.q.a = -0.25f * Math.Min(1, e * 2) * (1 - Math.Min(1, e / 2));
      if (z.y < mon.scr.Top - 16 * u) gone = true;
    };
    P.eyes = "happy";
    P.a1 = 2.1f;
    while (!gone && Now - t1 < 2.6) {
      float e = (float)(Now - t1);
      P.ly = -0.9f;
      P.f1 = 0.6f + 0.8f * Sin2(e * 13);
      P.turn = 20;
      if (!OnSurf) yield break;
      yield return null;
    }
    P.a1 = P.f1 = 0;
    P.ly = 0;
    P.eyes = null;
    c.End();
    stuff.Remove(c);
    yield return 0.3f;
  }
  // 0 it only wanted somebody, 1 it has a big brother, 2 there is a rainbow in it
  public IEnumerator S_Cloud() {
    if (!OnSurf) yield break;
    int way = Way(3);
    IntPtr on = winH;
    yield return RoomFor(26, way == 2 ? 86 : 62);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, lo = SurfMin() + 2, hi = SurfMax() - 2, sky = mon.scr.Top - 18 * u, over = 25, gx = X - d * 12 * u,
        wide = 9.5f;
    double t0;
    double[] nx = { 0 };
    Thing c = Air("cloud", gx, sky, 2);
    c.dir = 1;
    c.Facing(90);
    c.shadow = 0;
    Spring cx = new Spring(gx), cy = new Spring(sky), press = new Spring(0);
    bool rain = false, follow = true, tied = false;
    float hz = 0.8f, vz = 0.42f;
    c.onTick = delegate(Thing z) {
      if (follow) gx = X;
      z.x = cx.To(gx, hz, 0.8f, K.dtNow);
      z.y = cy.To(fl - over * u, vz, 0.75f, K.dtNow) + 0.8f * u * Sin2(Now * 2.1);
      z.q.a = Cl(press.To(0, 2.6f, 0.2f, K.dtNow), -0.4f, 1);
      if (rain) RainOn(z, wide, nx, fl);
      if (tied) {
        P.a1 = 1.7f;
        P.f1 = 1.0f;
        Leash(Hand(1), z.At(0, -1.5f));
      }
    };
    // out for a walk. Something small and white comes down to him from above, and he does not see it
    P.eyes = "happy";
    Co cw = new Co();
    cw.Start(Go(X + d * 26 * u, "walk"));
    while (cw.Step(Now)) {
      P.eyes = "happy";
      if (!OnSurf) yield break;
      yield return null;
    }
    P.eyes = null;
    P.turn = 24;
    yield return 0.8f;
    // one drop. Another one
    for (int i = 0; i < 2; i++) {
      float dx0 = c.x + (i * 4 - 2) * u, dy0 = c.y;
      K.At(this, delegate {
        PFx f = K.Fx("drop", dx0, dy0);
        f.vy = 200 * s;
        f.g = 700 * s;
        f.life = 0.2f;
      });
      yield return 0.2f;
      q.v -= 2.5f;
      P.lid = 1;
      yield return 0.1f;
      P.lid = 0;
      if (i == 0) yield return 0.6f;
    }
    P.ly = -1;
    yield return 0.8f;
    P.a1 = 1.1f;
    P.f1 = 2.6f;
    yield return 0.6f;
    if (!OnSurf) yield break;
    // and then all of it
    rain = true;
    P.a1 = P.f1 = 0;
    P.ly = 0;
    P.eyes = "half";
    P.q = -0.06f;
    P.hip = 2.6f;
    yield return 1.5f;
    P.q = 0;
    P.hip = 3;
    if (!OnSurf) yield break;
    // an umbrella, then. It stops at once
    P.eyes = null;
    P.amt = 0;
    over = 32;
    yield return Fetch(1, "umbrella");
    if (!OnSurf) yield break;
    P.turn = 24;
    P.a1 = 2.3f;
    P.f1 = 0;
    yield return 0.2f;
    yield return For(0.22, delegate(float k) { P.amt = Ease(k); });
    rain = false;
    q.v += 2;
    yield return 0.9f;
    P.a0 = 1.3f;
    P.f0 = 2.4f;
    P.ly = -0.8f;
    yield return 0.9f;
    P.a0 = P.f0 = 0;
    P.ly = 0;
    if (!OnSurf) yield break;
    // shut: rain. Open: none. Shut
    for (int i = 0; i < 2; i++) {
      yield return For(0.18, delegate(float k) { P.amt = 1 - Ease(k); });
      yield return 0.3f - 0.15f * i;
      rain = true;
      P.eyes = "big";
      q.v -= 2;
      yield return 0.7f - 0.2f * i;
      yield return For(0.14, delegate(float k) { P.amt = Ease(k); });
      yield return 0.08f;
      rain = false;
      P.eyes = i == 0 ? null : "half";
      P.ly = -0.9f;
      yield return 0.9f - 0.2f * i;
      P.ly = 0;
      if (!OnSurf) yield break;
    }
    yield return For(0.2, delegate(float k) { P.amt = 1 - Ease(k); });
    rain = true;
    P.eyes = "half";
    yield return 0.7f;
    P.turn = 8;
    LookCursor(false);
    SayX("cloud.umbrella");
    yield return 2.2f;
    P.lx = P.ly = 0;
    if (!OnSurf) yield break;
    yield return Stow(1);
    over = 25;
    if (!OnSurf) yield break;
    // then he will just go somewhere else. Quickly
    P.eyes = "sly";
    P.turn = 24;
    yield return 0.35f;
    P.eyes = null;
    follow = false;
    yield return Go(X - d * 30 * u, "run");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 34;
    P.eyes = "happy";
    yield return 0.6f;
    follow = true;
    hz = 0.9f;
    t0 = Now;
    while (Now - t0 < 1.8 && Math.Abs(c.x - X) > 5 * u) {
      LookAt(c.x, c.y, false);
      if (Math.Abs(c.x - X) < 14 * u) P.eyes = "big";
      yield return null;
    }
    P.lx = P.ly = 0;
    P.eyes = "half";
    P.q = -0.06f;
    P.hip = 2.6f;
    P.turn = 6;
    yield return 1.2f;
    P.q = 0;
    P.hip = 3;
    if (!OnSurf) yield break;
    if (way == 0) {
      // perhaps it only wants somebody
      P.turn = 16;
      P.ly = -1;
      P.eyes = null;
      yield return 0.9f;
      P.eyes = "sad";
      over = 14.5f;
      yield return 1.1f;
      P.a1 = 2.3f;
      yield return 0.25f;
      for (int i = 0; i < 4; i++) {
        P.f1 = 0.8f;
        press.v += 5;
        yield return 0.17f;
        P.f1 = -0.4f;
        yield return 0.2f;
        if (i == 1) {
          rain = false;
          P.eyes = "happy";
        }
      }
      P.f1 = 0;
      K.At(this, delegate {
        PFx f = K.Fx("heart", c.x, c.y - U(14));
        f.vy = -30 * s;
        f.life = 1.2f;
      });
      cy.v = -90 * s;
      yield return 0.6f;
      P.a1 = 0;
      P.ly = 0;
      SayX("cloud.lonely");
      yield return 2.1f;
      if (!OnSurf) yield break;
      // on a string it goes for walks now
      over = 25;
      P.eyes = null;
      P.ly = -0.6f;
      yield return 0.3f;
      P.a1 = -0.6f;
      P.f1 = -1;
      yield return 0.22f;
      P.a1 = 0.7f;
      P.f1 = 2;
      V s0 = Hand(1);
      RopeOn(s0, s0 + new V(0, U(5)), U(5), 11);
      leash = true;
      yield return For(0.5, delegate(float k) {
        V h = Hand(1);
        Leash(h, h + new V(0, U(5)));
      });
      if (!OnSurf) yield break;
      P.ly = -0.9f;
      P.a1 = 2.0f;
      P.f1 = 0.4f;
      yield return For(0.4, delegate(float k) {
        V h = Hand(1), g = c.At(0, -1.5f), a = h + new V(0, U(5));
        Leash(h, a + (g - a) * k + new V(d * 6 * u * 4 * k * (1 - k), 0));
      });
      tied = true;
      press.v += 4;
      q.v += 2;
      P.eyes = "happy";
      P.ly = 0;
      yield return 0.6f;
      P.eyes = null;
      hz = 1.2f;
      float w1 = X + d * 46 * u;
      if (w1 > hi - 30 * u || w1 < lo + 30 * u) w1 = X - d * 40 * u;
      w1 = Cl(w1, lo, hi);
      int wd = w1 >= X ? 1 : -1;
      follow = false;
      cw.Start(Go(w1, "trot"));
      while (cw.Step(Now)) {
        gx = X - wd * 9 * u;
        P.eyes = "happy";
        if (Chance(0.03)) cy.v -= 60 * s;
        if (!OnSurf) yield break;
        yield return null;
      }
      gx = X;
      yield return 1.0f;
      if (!OnSurf) yield break;
      // it can rain, after all. He knows somebody who would like that
      P.eyes = null;
      P.ly = -0.9f;
      yield return 0.7f;
      P.ly = 0;
      P.eyes = "star";
      q.v += 5;
      yield return 0.5f;
      tied = false;
      press.v += 3;
      yield return For(0.35, delegate(float k) {
        V h = Hand(1), g = c.At(0, -1.5f);
        Leash(h, g + (h - g) * k);
      });
      NoLeash();
      P.a1 = P.f1 = 0;
      P.eyes = null;
      follow = true;
      over = 33;
      float fx = X + wd * 24 * u;
      if (fx > hi - 6 * u || fx < lo + 6 * u) fx = X - wd * 24 * u;
      Thing fw = Put("potted", fx, 0);
      fw.dir = 1;
      yield return Unpack(fw);
      if (!OnSurf || fw.gone) yield break;
      P.turn = 44;
      P.ly = 0.6f;
      P.eyes = "sad";
      yield return 1.1f;
      P.eyes = null;
      P.turn = 24;
      P.ly = -0.9f;
      yield return 0.6f;
      P.a1 = 1.4f;
      P.f1 = 2.8f;
      P.ly = 0;
      yield return 0.5f;
      follow = false;
      gx = fw.x;
      over = 31;
      hz = 0.7f;
      yield return 1.3f;
      P.a1 = P.f1 = 0;
      if (!OnSurf || fw.gone) yield break;
      // a little water, and it stands up
      wide = 3.5f;
      rain = true;
      t0 = Now;
      bool rung = false;
      while (Now - t0 < 4.4) {
        float e = (float)(Now - t0);
        P.turn = 44;
        fw.q.a = Ease((e - 0.9f) / 2.4f);
        c.grow = 1 - 0.3f * Cl(e / 3.6f, 0, 1);
        if (e > 1.5f) P.eyes = "star";
        if (e > 3.5f && !rung) {
          rung = true;
          rain = false;
          Ding(fw.x, fl - U(16), "#FF8FB1");
          q.v += 4;
          press.v += 4;
          P.eyes = "happy";
        }
        if (!OnSurf || fw.gone) yield break;
        yield return null;
      }
      fw.q.a = 1;
      P.turn = 24;
      SayX("cloud.flower");
      yield return 2.2f;
      if (!OnSurf || fw.gone) yield break;
      // it has rained itself empty, small and light as it is now. Up it goes
      yield return CloudUp(c, -wd);
      if (!OnSurf || fw.gone) yield break;
      // and it smells good
      yield return Beside(fw.x, 11.5f, "walk", 0);
      if (!OnSurf || fw.gone) yield break;
      P.eyes = "closed";
      P.lean = 9;
      for (int i = 0; i < 3; i++) {
        P.q = 0.05f;
        yield return 0.2f;
        P.q = 0;
        yield return 0.2f;
      }
      P.lean = 0;
      P.eyes = "happy";
      P.blush = true;
      K.At(this, delegate {
        PFx f = K.Fx("heart", Head.x, Head.y - 3 * u);
        f.vy = -30 * s;
        f.life = 1.2f;
      });
      yield return 1.0f;
      P.blush = false;
      P.eyes = null;
      if (!OnSurf || fw.gone) yield break;
      yield return Pack(fw);
    } else if (way == 1) {
      // enough. He can blow too. The first one it does not even notice
      P.turn = 24;
      P.eyes = "grumpy";
      P.ly = -1;
      yield return 0.7f;
      for (int r = 0; r < 2; r++) {
        int r0 = r;
        P.puff = true;
        yield return For(r == 0 ? 0.5 : 1.1, delegate(float k) {
          P.q = (0.10f + 0.07f * r0) * Ease(k);
          P.lean = (-6 - 5 * r0) * k;
        });
        if (!OnSurf) yield break;
        P.puff = false;
        P.mouth = "o";
        P.q = -0.08f;
        P.lean = -12;
        rain = false;
        if (r == 0) {
          cx.v = d * 90 * s;
          press.v = 7;
        } else {
          follow = false;
          hz = 0.4f;
          vz = 0.6f;
          gx = X + d * 46 * u;
          over = (fl - sky) / u;
          cx.v = d * 260 * s;
          cy.v = -260 * s;
          press.v = 6;
        }
        t0 = Now;
        double gn = 0;
        while (Now - t0 < (r0 == 0 ? 0.35 : 0.9)) {
          if (Now > gn) {
            gn = Now + 0.03;
            V m = OnBody(2, -7);
            K.At(this, delegate {
              PFx f = K.Fx("speed", m.x, m.y - 2 * u);
              f.vx = d * Rnd(120, 340) * s;
              f.vy = -Rnd(160, 320) * s;
              f.life = 0.3f;
              f.px = e;
            });
          }
          yield return null;
        }
        P.mouth = null;
        P.q = 0;
        P.lean = 0;
        if (!OnSurf) yield break;
        if (r == 0) {
          yield return 0.5f;
          rain = true;
          P.eyes = "half";
          yield return 0.9f;
          P.eyes = "grumpy";
        }
      }
      P.ly = -0.7f;
      P.lx = 0.8f * d;
      yield return 0.8f;
      P.lx = P.ly = 0;
      P.eyes = "happy";
      yield return Dusting();
      yield return Strut(0.8f);
      yield return 0.5f;
      if (!OnSurf) yield break;
      // it has fetched somebody
      Thing big = Air("cloud", X + d * 24 * u, sky - 8 * u, 2);
      big.dir = 1;
      big.Facing(90);
      big.q.n = 1;
      big.shadow = 0;
      Spring bx = new Spring(big.x), by = new Spring(big.y);
      float bgx = X, bover = 25;
      big.onTick = delegate(Thing z) {
        z.x = bx.To(bgx, 0.5f, 0.9f, K.dtNow);
        z.y = by.To(fl - bover * u, 0.42f, 0.85f, K.dtNow) + 0.8f * u * Sin2(Now * 1.7);
      };
      cx.Snap(X + d * 42 * u);
      cy.Snap(sky);
      gx = X + d * 26 * u;
      over = 31;
      vz = 0.42f;
      P.turn = 24;
      P.eyes = "happy";
      yield return Whistle(1.6f);
      if (!OnSurf) yield break;
      P.turn = 10;
      P.eyes = null;
      P.ly = -0.5f;
      yield return 0.7f;
      // that one there, says the small one
      press.v = 5;
      P.ly = -1;
      yield return 0.6f;
      P.eyes = "big";
      P.hip = 2.4f;
      yield return 0.6f;
      P.turn = 0;
      P.ly = 0;
      LookCursor(false);
      SayX("cloud.brother");
      yield return 2.1f;
      P.lx = P.ly = 0;
      if (!OnSurf || big.gone) yield break;
      P.eyes = "closed";
      P.a0 = P.a1 = 1.0f;
      yield return Shiver(0.5f);
      if (!OnSurf || big.gone) yield break;
      skin = global::Skin.Of("soot");
      for (int i = 0; i < 2; i++) {
        Flash(big, X);
        q.v += 8;
        P.eyes = "big";
        P.a0 = P.a1 = 2.2f;
        P.splay = 1;
        K.At(this, delegate { K.Spark(X, Head.y, 9); });
        yield return 0.15f;
        P.bx = 0.5f;
        yield return 0.05f;
        P.bx = -0.5f;
        yield return 0.05f;
        P.bx = 0;
        if (i == 0) yield return 0.16f;
      }
      P.a0 = P.a1 = 0;
      P.splay = 0;
      P.hip = 3;
      K.At(this, delegate {
        for (int i = 0; i < 4; i++) {
          PFx f = K.Fx("smoke", X + Rnd(-5, 5) * u, Head.y);
          f.vy = -Rnd(25, 50) * s;
          f.life = Rnd(0.8, 1.3);
          f.px = e;
        }
      });
      if (!OnSurf || big.gone) yield break;
      // the big one finds it very funny. Then it has to go
      t0 = Now;
      while (Now - t0 < 1.5) {
        big.q.a = 0.13f * Math.Abs(Sin2(Now * 12));
        P.lid = Now - t0 > 0.9 && Now - t0 < 1.02 || Now - t0 > 1.2 && Now - t0 < 1.32 ? 1 : 0;
        if (!OnSurf || big.gone) yield break;
        yield return null;
      }
      P.lid = 0;
      big.q.a = 0;
      bgx = X + d * 16 * u;
      bover = (fl - sky) / u + 14;
      gx = X + d * 24 * u;
      over = 25;
      P.eyes = null;
      P.turn = 14;
      P.ly = 0.8f;
      yield return 0.8f;
      P.ly = 0;
      P.eyes = "sad";
      yield return 1.0f;
      big.End();
      stuff.Remove(big);
      if (!OnSurf) yield break;
      // the small one has stayed. It did not mean it like that
      P.turn = 30;
      P.eyes = "half";
      P.lx = 0.8f * d;
      P.ly = -0.5f;
      yield return 0.7f;
      press.v = 3;
      yield return 0.6f;
      hz = 0.55f;
      follow = true;
      yield return 1.3f;
      P.lx = 0;
      P.ly = -1;
      wide = 7;
      rain = true;
      yield return 0.8f;
      if (!OnSurf) yield break;
      // a shower. Well, since it is there
      t0 = Now;
      double sn = 0, cn = 0;
      while (Now - t0 < 5.2) {
        float w = (float)(Now - t0), k = w / 5.2f;
        if (skin != null) skin.to = 1.12f - 1.2f * Cl((k - 0.12f) / 0.76f, 0, 1);
        P.eyes = k < 0.18f ? "half" : k < 0.75f ? "closed" : "happy";
        P.ly = 0;
        P.turn = 26 * Sin2(w * 1.7);
        HandsTo(2.6f * Sin2(w * 8), -4.6f + 2.2f * Cos2(w * 8) + 1.5f * (1 - k), 5);
        P.lean = 3 * Sin2(w * 3.4);
        if (Now > cn && k > 0.1f && k < 0.85f) {
          cn = Now + 0.05;
          K.At(this, delegate {
            PFx f = K.Fx("crumb", X + Rnd(-7, 7) * u, Y - Rnd(2, 5) * u);
            f.vy = Rnd(20, 60) * s;
            f.g = 500 * s;
            f.life = 0.35f;
            f.size = Rnd(1, 2);
            f.floor = fl;
            f.col = Ink.H("#3D3D47");
          });
        }
        if (Now > sn && k > 0.35f) {
          sn = Now + 0.5;
          Note(OnBody(6, -9).x, OnBody(6, -9).y, d * 12 * s);
        }
        if (!OnSurf) yield break;
        yield return null;
      }
      skin = null;
      GetClean();
      rain = false;
      P.on0 = P.on1 = P.front = false;
      P.lean = 0;
      P.eyes = "happy";
      Ding(Head.x, Head.y - 2 * u, "#FFFFFF");
      yield return Shake();
      P.turn = 20;
      SayX("cloud.wash");
      yield return 2.2f;
      if (!OnSurf) yield break;
      // no hard feelings
      over = 14.5f;
      P.ly = -0.7f;
      yield return 0.9f;
      P.a1 = 2.3f;
      for (int i = 0; i < 2; i++) {
        P.f1 = 0.8f;
        press.v += 5;
        yield return 0.17f;
        P.f1 = -0.4f;
        yield return 0.2f;
      }
      P.a1 = P.f1 = 0;
      over = 25;
      yield return 0.5f;
      if (!OnSurf) yield break;
      yield return CloudUp(c, d);
    } else {
      // it stops, and something comes out at its side
      rain = false;
      follow = false;
      dir = d;
      P.turn = 24;
      P.ly = -0.8f;
      P.eyes = null;
      gx = X;
      yield return 0.9f;
      Thing rb = Put("rainbow", X + d * 6 * u, 0);
      rb.dir = d;
      rb.py = 0;
      rb.Facing(d * 90);
      rb.shadow = 0;
      P.eyes = "star";
      P.lx = d;
      t0 = Now;
      rb.onTick = delegate(Thing z) { z.x = c.x + d * U(4); };
      while (Now - t0 < 1.3) {
        rb.q.a = Ease((float)(Now - t0) / 1.3f);
        P.ly = -0.8f + 1.0f * rb.q.a;
        if (!OnSurf) yield break;
        yield return null;
      }
      rb.q.a = 1;
      float ex = rb.x + d * U(73);
      Thing g = Put("gold", ex - d * 5 * u, 2);
      g.tilt = 90;
      g.dir = 1;
      Ding(g.x, fl - 2 * u, "#FFE27A");
      q.v += 5;
      yield return 0.7f;
      P.lx = P.ly = 0;
      if (!OnSurf) yield break;
      // everybody knows what there is at the end of one
      yield return Go(Cl(g.x - d * 11 * u, lo, hi), "run");
      if (!OnSurf || g.gone) yield break;
      dir = d;
      P.turn = 44;
      P.eyes = "star";
      P.hip = 2.4f;
      P.lean = 10;
      P.ly = 0.8f;
      yield return 0.8f;
      P.hip = 3;
      P.lean = 0;
      P.ly = 0;
      yield return Grab(g, 4);
      if (!OnSurf) yield break;
      Look cn1 = hold[1];
      P.a1 = 1.5f;
      P.f1 = 2.2f;
      Ding(Hand(1).x, Hand(1).y - 4 * u, "#FFE27A");
      yield return 0.9f;
      // is it real? One bite
      P.eyes = null;
      P.a1 = 1.6f;
      P.f1 = 3;
      P.mouth = "o";
      yield return 0.2f;
      P.mouth = null;
      cn1.n = 1;
      Bits(3, "#6B4226");
      P.a1 = 1.1f;
      P.f1 = 2;
      P.eyes = "big";
      yield return 1.0f;
      P.eyes = "half";
      yield return 0.4f;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.6f;
        P.f1 = 3;
        P.mouth = "o";
        yield return 0.16f;
        cn1.n = 2 + i;
        Bits(2, "#6B4226");
        P.a1 = 1.1f;
        P.f1 = 2;
        P.eyes = i == 0 ? "closed" : "happy";
        yield return Chew(0.8f);
        if (!OnSurf) yield break;
      }
      Empty(1);
      P.a1 = P.f1 = 0;
      SayX("cloud.gold");
      yield return 2.2f;
      if (!OnSurf) yield break;
      // and what else could one do with it? He looks up along it
      dir = -d;
      P.turn = 34;
      P.eyes = null;
      P.ly = 0;
      P.lx = -0.6f * d;
      yield return 0.5f;
      P.ly = -0.9f;
      yield return 0.8f;
      P.eyes = "star";
      q.v += 5;
      P.lx = P.ly = 0;
      yield return 0.5f;
      yield return Go(c.x - d * 15 * u, "trot");
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 44;
      P.eyes = null;
      P.ly = -0.8f;
      yield return 0.5f;
      P.ly = 0;
      // too low. The cloud says so too
      act.prio = 2;
      yield return Windup(0.6f);
      if (!OnSurf) yield break;
      Lift();
      bool hit = false;
      yield return Sky(c.x - d * 2 * u, fl, 13.5f, delegate(float k) {
        P.a0 = P.a1 = 2.1f;
        if (k > 0.46f && !hit) {
          hit = true;
          press.v = -7;
          cy.v = -70 * s;
          wide = 5;
          rain = true;
          P.eyes = "closed";
          q.v -= 6;
        }
      });
      if (!Down1(on, 4)) yield break;
      act.prio = 1;
      P.a0 = P.a1 = 0;
      P.eyes = "half";
      yield return 0.9f;
      rain = false;
      yield return Shake();
      if (!OnSurf) yield break;
      for (int i = 0; i < 2; i++) {
        // up on it: it is soft. And down
        P.eyes = null;
        yield return Go(c.x - d * (16 + 4 * (1 - i)) * u, i == 0 ? "walk" : "run");
        if (!OnSurf) yield break;
        dir = d;
        P.turn = 44;
        if (i == 0) yield return Breath(1);
        act.prio = 2;
        yield return Windup(1);
        if (!OnSurf) yield break;
        Lift();
        float cb = Math.Abs(cy.x - fl);
        rb.onTick = null;
        float hx = c.x;
        gx = hx;
        yield return Sky(hx, fl - cb - U(10.5f), 5, delegate(float k) { P.a0 = P.a1 = 2; });
        if (surf != "wall") yield break;
        press.v = 9;
        P.sit = 1;
        t0 = Now;
        float base0 = Y;
        while (Now - t0 < (i == 0 ? 1.3 : 0.6)) {
          Y = base0 + U(5 * c.q.a);
          P.eyes = "happy";
          P.a0 = P.a1 = 1.4f;
          P.turn = 44;
          if (surf != "wall") yield break;
          yield return null;
        }
        int i0 = i;
        float px0 = X, py0 = Y, sx = rb.x, sy = rb.y - U(Props.BowH);
        yield return For(0.2, delegate(float k) {
          X = Lerp(px0, sx, k);
          Y = Lerp(py0, sy, k);
        });
        if (surf != "wall") yield break;
        yield return SlideDown(rb, d, delegate(float k) {
          P.eyes = i0 == 0 || k < 0.35f ? "happy" : "big";
          if (i0 == 1 && k > 0.2f) rb.q.b = Math.Min(1, (k - 0.2f) * 1.55f);
        });
        if (surf != "wall") yield break;
        float x1 = Cl(X + d * 16 * u, SurfMin(), SurfMax());
        if (i == 0) {
          yield return Sky(x1, fl, 7, delegate(float k) {
            P.a0 = P.a1 = 2.2f;
            P.lean = 0;
          });
          if (!Down1(on, 5)) yield break;
          act.prio = 1;
          P.a0 = P.a1 = 0;
          P.eyes = "star";
          yield return 0.5f;
          SayX("cloud.again");
          yield return 0.9f;
          if (!OnSurf) yield break;
        } else {
          // nobody holds him up there any more
          rb.End();
          stuff.Remove(rb);
          P.a0 = P.a1 = 1.8f;
          P.eyes = "big";
          Drop0(d * 130 * s, 40 * s);
          while (surf == "air") yield return null;
          if (!OnSurf) yield break;
          act.prio = 1;
          P.sit = 1;
          q.v -= 9;
          Poof(X, fl, 7);
          P.a0 = P.a1 = 0;
          yield return 0.8f;
          P.turn = 8;
          P.eyes = "half";
          LookCursor(false);
          SayX("cloud.bow");
          yield return 2.2f;
          P.lx = P.ly = 0;
          if (!OnSurf) yield break;
        }
      }
      // the cloud comes to see how he is
      follow = true;
      hz = 0.6f;
      P.turn = 24;
      P.ly = -0.7f;
      yield return 1.5f;
      if (!OnSurf) yield break;
      P.eyes = "happy";
      yield return StandUp();
      yield return Nod(2);
      if (!OnSurf) yield break;
      yield return CloudUp(c, d);
    }
    if (!OnSurf) yield break;
    P.eyes = null;
    yield return 0.2f;
  }

  // ================= the red button =================
  // the floor is not there any more
  IEnumerator ThroughFloor(string eyes, float wait) {
    Thing h = Put("hole", X, 0);
    h.dir = 1;
    h.grow = 0.05f;
    Poof(X, Y, 3);
    double t0 = Now;
    while (Now - t0 < 0.12) {
      h.grow = 0.05f + 0.95f * (float)((Now - t0) / 0.12);
      yield return null;
    }
    h.grow = 1;
    if (!OnSurf) yield break;
    scripted = true;
    VX = 0;
    P.eyes = eyes;
    if (wait > 0) {
      P.ly = 1;
      yield return wait * 0.4f;
      P.ly = 0;
      P.turn = 0;
      P.a1 = 1.7f;
      P.f1 = 1;
      yield return wait * 0.25f;
      P.f1 = -0.3f;
      yield return wait * 0.35f;
    }
    P.a0 = P.a1 = 2.4f;
    P.f1 = 0;
    P.dy = DEEP - 4;
    t0 = Now;
    while (Now - t0 < 0.3) yield return null;
    if (!OnSurf) yield break;
    P.lid = 1;
    t0 = Now;
    while (Now - t0 < 0.14) {
      h.grow = Math.Max(0.02f, 1 - (float)((Now - t0) / 0.14));
      yield return null;
    }
    h.End();
    stuff.Remove(h);
    yield return 0.45f;
    P.lid = 0;
  }
  // scraps of paper out of the button: up they go, and then they come sailing down, each one in its own time
  void Scraps(Pile p, List<Bit> l, float x, float y, float fl, int n, float high, float wide) {
    for (int i = 0; i < n; i++) {
      Bit z = p.Add("conf", x, y);
      z.q.n = rnd.Next(6);
      z.dep = i % 5 - 2;
      l.Add(z);
      float tx = Cl(x + Rnd(-wide, wide) * u, mon.work.Left + 4 * u, mon.work.Right - 4 * u), h =
          Rnd(0.6, 1.0) * high * u, T = Rnd(0.35, 0.55), sp = Rnd(26, 44) * u, ph = Rnd(0, 6), w = Rnd(3, 5);
      double t1 = Now;
      Bit z0 = z;
      z.at = delegate {
        float e = (float)(Now - t1);
        if (e < T) {
          float k = 1 - e / T;
          z0.tilt = 200 * e;
          return new V(Lerp(x, tx, 1 - k * k), y - h * (1 - k * k));
        }
        float yy = y - h + sp * (e - T);
        if (yy >= fl) {
          z0.at = null;
          z0.rest = true;
          z0.tilt = 0;
          z0.x = tx + 3 * u * Sin2((fl - y + h) / sp * w + ph) - 3 * u * Sin2(ph);
          z0.y = fl;
          return new V(z0.x, fl);
        }
        z0.tilt = 55 * Sin2((e - T) * w + ph);
        return new V(tx + 3 * u * Sin2((e - T) * w + ph) - 3 * u * Sin2(ph), yy);
      };
    }
  }
  // an open suitcase, and all of them hop into it, the nearest first. gap = seconds between two of them
  IEnumerator AllIn(Pile p, List<Bit> bits, float cx, float gap) {
    float fl = Y;
    int g = cx >= X ? 1 : -1;
    dir = g;
    P.turn = 44;
    yield return Fetch(1, "case");
    if (!OnSurf) yield break;
    Thing c = Toss(1, g * 60 * s, -150 * s, 0, 2);
    if (c == null) yield break;
    c.dir = 1;
    c.onTick = delegate(Thing z) {
      if (!z.fall) return;
      z.vx = (cx - z.x) * 6;
    };
    P.a1 = P.f1 = 0;
    double t0 = Now;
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
    yield return 0.35f;
    if (!OnSurf || c.gone) yield break;
    List<Bit> l = new List<Bit>();
    foreach (Bit b in bits)
      if (!b.gone) {
        b.at = null;
        l.Add(b);
      }
    l.Sort(delegate(Bit a, Bit b) { return Math.Abs(a.x - cx).CompareTo(Math.Abs(b.x - cx)); });
    P.ly = 0.3f;
    int i0 = 0;
    foreach (Bit b in l) {
      b.av = g * 600;
      p.Fly(b, cx, fl - U(5), 0.4f, delegate(Bit z) { z.gone = true; });
      if (i0++ % 4 == 0) {
        q.v += 0.8f;
        c.tilt = i0 % 8 < 4 ? 2 : -2;
      }
      yield return gap;
      if (!OnSurf || c.gone) yield break;
    }
    yield return 0.45f;
    P.ly = 0;
    c.tilt = 0;
    c.q.a = 0;
    q.v += 2;
    Poof(cx, fl, 3);
    yield return 0.35f;
    if (!OnSurf || c.gone) yield break;
    yield return Beside(c.x, 11, "walk", 0);
    if (!OnSurf || c.gone) yield break;
    yield return Grab(c);
    yield return Stow(1);
  }
  // 0 the sign turns round, and then the world does, 1 he only leans on it, 2 he guards it, so that nobody presses it
  public IEnumerator S_Button() {
    if (!OnSurf) yield break;
    int way = Way(3);
    IntPtr on = winH;
    yield return RoomFor(40, 74);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, lo = SurfMin() + 2, hi = SurfMax() - 2, sx = X + d * 25 * u, bx = sx + d * 30 * u;
    double t0;
    Thing b = Put("button", bx, 0);
    b.dir = 1;
    b.py = 0;
    b.q.a = 0.02f;
    b.grow = 0.02f;
    Spring bp = new Spring(0);
    bool his = false;
    b.onTick = delegate(Thing z) { if (!his) z.q.b = Cl(bp.To(0, 5, 0.3f, K.dtNow), 0, 1); };
    // something comes up out of the floor. And something else beside it
    P.turn = 30;
    yield return Stand(0.8);
    if (!OnSurf) yield break;
    dir = d;
    b.grow = 1;
    Poof(bx, fl, 6);
    Spring up = new Spring(0.02f);
    t0 = Now;
    q.v += 4;
    P.eyes = "big";
    P.turn = 34;
    P.lx = d;
    while (Now - t0 < 0.9) {
      b.q.a = Math.Max(0.02f, up.To(1, 2.6f, 0.35f, K.dtNow));
      yield return null;
    }
    b.q.a = 1;
    if (!OnSurf) yield break;
    Thing sg = Put("sign", sx, 0);
    sg.dir = 1;
    sg.py = 0;
    sg.Facing(90);
    sg.shadow = 2;
    Spring flip = new Spring(90);
    q.v += 5;
    Poof(sx, fl, 4);
    t0 = Now;
    while (Now - t0 < 0.9) {
      sg.grow = Cl((float)(Now - t0) / 0.1f, 0.06f, 1);
      sg.tilt = d * flip.To(0, 2.4f, 0.32f, K.dtNow);
      yield return null;
    }
    sg.tilt = 0;
    P.lx = 0;
    P.eyes = null;
    yield return 0.3f;
    if (!OnSurf) yield break;
    // what does it say?
    yield return Beside(sx, 13.5f, "sneak", 0);
    if (!OnSurf || sg.gone) yield break;
    P.turn = 40;
    P.ly = -0.7f;
    P.lean = 4;
    for (int i = 0; i < 2; i++) {
      P.lx = -0.8f;
      yield return 0.35f;
      P.lx = 0.8f;
      yield return 0.4f;
    }
    P.lx = P.ly = 0;
    P.lean = 0;
    P.turn = 12;
    P.eyes = "half";
    LookCursor(false);
    SayX("button.sign");
    yield return 2.2f;
    P.lx = P.ly = 0;
    if (!OnSurf || b.gone) yield break;
    // so red, though. No. Better not
    P.eyes = null;
    yield return Go(bx - d * 15.5f * u, "sneak");
    if (!OnSurf || b.gone) yield break;
    dir = d;
    P.turn = 44;
    yield return 0.5f;
    P.eyes = "star";
    P.lean = 6;
    yield return For(0.8, delegate(float k) {
      P.a1 = 1.1f * k;
      P.f1 = 2.4f * k;
    });
    yield return 0.35f;
    P.eyes = "big";
    P.a1 = P.f1 = 0;
    P.lean = 0;
    q.v += 3;
    P.turn = 10;
    yield return 0.3f;
    P.eyes = null;
    yield return NoNo();
    if (!OnSurf || b.gone) yield break;
    Action press = delegate {
      his = true;
      b.q.b = 1;
      Ding(bx, fl - U(7), "#FFFFFF");
    };
    Action free = delegate {
      his = false;
      bp.Snap(1);
    };
    if (way == 0) {
      // what exactly did it say? One of the nails is loose
      yield return Go(sx + d * 13 * u, "walk");
      if (!OnSurf || sg.gone) yield break;
      dir = -d;
      P.turn = 40;
      P.ly = -0.6f;
      yield return 0.7f;
      P.a1 = 1.7f;
      P.f1 = 2.8f;
      yield return 0.14f;
      P.a1 = 1.2f;
      sg.q.n = 1;
      V nl = sg.At(0, -17, 2);
      Ding(nl, "#E4E9F2");
      K.At(this, delegate {
        PFx f = K.Fx("crumb", nl.x, nl.y);
        f.vx = d * 30 * s;
        f.vy = -60 * s;
        f.g = 700 * s;
        f.life = 0.9f;
        f.size = 1;
        f.floor = fl;
        f.col = Ink.H("#6C7587");
      });
      P.eyes = "big";
      yield return 0.12f;
      P.a1 = P.f1 = 0;
      // round it goes, once and back and once more
      float an = 3, av0 = 50;
      t0 = Now;
      while (Now - t0 < 3.6) {
        float e = (float)(Now - t0), dt = K.dtNow / 4;
        for (int i = 0; i < 4; i++) {
          av0 += (1500 * Sin2(an * 0.01745f) - 2.5f * av0) * dt;
          an += av0 * dt;
        }
        sg.q.a = an;
        P.lean = -5 * Cl(e, 0, 1);
        P.eyes = e < 1.6f ? "big" : null;
        P.ly = -0.6f + 0.4f * Cl(e - 0.6f, 0, 1);
        if (!OnSurf || sg.gone) yield break;
        yield return null;
      }
      sg.q.a = 180;
      P.lean = 0;
      // well, in that case
      for (int i = 0; i < 2; i++) {
        P.lx = -0.8f;
        yield return 0.3f;
        P.lx = 0.8f;
        yield return 0.35f;
      }
      P.lx = P.ly = 0;
      P.eyes = "star";
      q.v += 5;
      yield return 0.4f;
      SayX("button.on");
      yield return 2.2f;
      if (!OnSurf || b.gone) yield break;
      P.eyes = null;
      yield return Go(bx - d * 15.5f * u, "trot");
      if (!OnSurf || b.gone) yield break;
      dir = d;
      P.turn = 44;
      P.eyes = "sly";
      P.a1 = 1.9f;
      P.f1 = 1;
      yield return 0.6f;
      P.a1 = 1.2f;
      P.f1 = 3;
      P.lean = 10;
      yield return 0.08f;
      press();
      q.v += 2;
      P.eyes = "closed";
      yield return 0.25f;
      free();
      P.lean = -4;
      P.a0 = P.a1 = 1.5f;
      P.f1 = 0;
      P.hip = 2;
      yield return 1.1f;
      P.eyes = "wink";
      yield return 0.5f;
      P.eyes = null;
      P.hip = 3;
      P.lean = 0;
      P.a0 = P.a1 = 0;
      P.lx = -1;
      yield return 0.35f;
      P.lx = 1;
      yield return 0.35f;
      P.lx = 0;
      if (!OnSurf || b.gone) yield break;
      // nothing. And again, and again
      for (int i = 0; i < 6; i++) {
        P.a1 = 0.9f;
        P.f1 = 2;
        P.lean = 2;
        yield return i == 0 ? 0.3f : 0.09f;
        P.a1 = 1.2f;
        P.f1 = 3;
        P.lean = 10;
        press();
        q.v += 1;
        yield return 0.08f;
        free();
        yield return i == 0 ? 0.7f : 0.07f;
      }
      P.lean = 0;
      P.a1 = P.f1 = 0;
      yield return 0.3f;
      yield return Listen(1.0f);
      yield return Shrug();
      if (!OnSurf) yield break;
      // then not
      dir = -d;
      P.eyes = "half";
      yield return Go(sx - d * 21 * u, "walk");
      if (!OnSurf) yield break;
      float holeX = X;
      yield return ThroughFloor("big", 1.0f);
      if (!OnSurf || b.gone) yield break;
      act.prio = 2;
      for (int i = 0; i < 3; i++) {
        // the floor is the ceiling
        float top = mon.scr.Top - 14 * u;
        P.h1 = i == 1 ? "book" : null;
        if (i == 1) P.amt = 1;
        P.eyes = i == 0 ? "big" : "half";
        P.turn = i == 0 ? 0 : 20;
        P.a0 = P.a1 = i == 0 ? 2.3f : 1.0f;
        P.f1 = i == 1 ? 2 : 0;
        dir = d;
        scripted = false;
        if (i < 2) {
          int i0 = i;
          yield return Plunge(bx, top, fl - U(7.6f), 260 * s, delegate(float k) {
            if (i0 == 0) {
              flail = 1;
              P.ly = 0.8f;
            } else {
              P.sit = 1;
              P.a1 = 1.0f;
              P.f1 = 2.2f;
              P.ly = 0.5f;
            }
          });
          if (surf != "wall") yield break;
          press();
          q.v -= 10;
          Poof(bx, fl, 6);
          P.eyes = i == 0 ? "x" : "half";
          K.At(this, delegate { K.Spark(bx, fl - 7 * u, 6); });
          yield return 0.05f;
          free();
          yield return Sky(holeX, fl, i == 0 ? 19 : 17, delegate(float k) {
            P.sit = i0 == 1 ? 1 : 0;
            if (i0 == 1) {
              P.a1 = 1.0f;
              P.f1 = 2.2f;
            }
          });
          if (!Down1(on, 5)) yield break;
          act.prio = 2;
          P.sit = i == 1 ? 1 : 0;
          if (i == 1) {
            P.a1 = 1.0f;
            P.f1 = 2.2f;
            P.ly = 0.5f;
          } else P.a0 = P.a1 = 0;
          yield return i == 0 ? 0.6f : 1.1f;
          if (!OnSurf) yield break;
          yield return ThroughFloor(i == 0 ? "big" : "half", 0);
          P.sit = 0;
          if (!OnSurf) yield break;
        } else {
          // this time with a plan
          P.h1 = "umbrella";
          P.amt = 1;
          Lift();
          dyS.Snap(0);
          P.dy = 0;
          X = bx;
          Y = mon.scr.Top - 14 * u;
          t0 = Now;
          float x9 = Cl(bx - d * 15.5f * u, SpanLo, SpanHi);
          while (Y < fl && Now - t0 < 9) {
            float left = fl - Y;
            Y = Math.Min(fl, Y + Math.Max(26 * u, Math.Min(330 * u, left * 1.15f)) * K.dtNow);
            float k = Ease(1 - left / (110 * u));
            X = Lerp(bx, x9, k) + 3 * u * Sin2((Now - t0) * 2.2) * (1 - k);
            P.lean = 8 * Sin2((Now - t0) * 2.2 + 1.2) * (1 - k);
            P.a1 = 2.4f;
            P.f1 = 0;
            P.a0 = 0.4f;
            P.turn = 24;
            P.eyes = left < 60 * u ? "strain" : "half";
            P.ly = 0.8f;
            P.tuck = left < 60 * u ? 0.6f + 0.3f * Sin2(Now * 16) : 0;
            if (surf != "wall") yield break;
            yield return null;
          }
          if (!Down1(on, 1)) yield break;
          act.prio = 1;
          P.tuck = 0;
          P.a1 = 2.4f;
          P.eyes = null;
          P.ly = 0;
          yield return 0.8f;
          yield return For(0.25, delegate(float k) { P.amt = 1 - k; });
          P.h1 = null;
          P.a0 = P.a1 = 0;
        }
      }
      // the sign had been right the first time
      if (!OnSurf || b.gone || sg.gone) yield break;
      dir = d;
      P.turn = 44;
      P.eyes = "grumpy";
      yield return 0.9f;
      yield return Go(sx + d * 12.5f * u, "walk");
      if (!OnSurf || sg.gone) yield break;
      dir = -d;
      P.turn = 40;
      P.eyes = null;
      P.ly = -0.3f;
      P.a1 = 1.2f;
      P.f1 = 2.6f;
      yield return 0.3f;
      yield return For(0.8, delegate(float k) {
        sg.q.a = 180 * (1 - Ease(k));
        P.a1 = 1.2f + 0.8f * Ease(k);
        P.ly = -0.3f - 0.4f * k;
      });
      sg.q.a = 0;
      sg.q.n = 0;
      for (int i = 0; i < 2; i++) {
        P.f1 = 1.6f;
        yield return 0.16f;
        P.f1 = 3;
        Ding(sg.At(0, -17, 2), "#FFFFFF");
        q.v += 1;
        yield return 0.14f;
      }
      P.a1 = P.f1 = 0;
      P.ly = 0;
      P.eyes = "half";
      P.turn = 14;
      SayX("button.never");
      yield return 2.2f;
      if (!OnSurf || b.gone || sg.gone) yield break;
      // the button takes offense and goes back into the floor
      P.eyes = "big";
      P.lx = d;
      Poof(bx, fl, 5);
      yield return For(0.5, delegate(float k) { b.q.a = Math.Max(0.02f, 1 - Ease(k)); });
      b.End();
      stuff.Remove(b);
      yield return 0.7f;
      P.lx = 0;
      P.eyes = "happy";
      yield return Dusting();
      if (!OnSurf || sg.gone) yield break;
      P.eyes = null;
      yield return Pack(sg);
    } else if (way == 1) {
      // fine. Nobody presses anything here. He does not even look at it
      dir = -d;
      P.turn = 44;
      yield return Whistle(1.4f);
      if (!OnSurf) yield break;
      P.turn = 20;
      P.lx = 0.9f * d;
      yield return 0.6f;
      P.lx = 0;
      P.turn = 44;
      P.eyes = "closed";
      yield return 0.3f;
      P.eyes = null;
      yield return Go(X - d * 7 * u, "walk");
      if (!OnSurf || b.gone) yield break;
      yield return Whistle(0.9f);
      P.lx = 0.9f * d;
      yield return 0.5f;
      P.lx = 0;
      backwards = true;
      dir = -d;
      yield return Go(bx - d * 14 * u, "walk");
      backwards = false;
      if (!OnSurf || b.gone) yield break;
      dir = -d;
      P.turn = 30;
      P.eyes = "closed";
      P.lean = -15;
      P.a0 = P.a1 = 0.7f;
      yield return 0.16f;
      press();
      q.v -= 2;
      yield return 0.5f;
      P.eyes = "big";
      yield return 0.6f;
      P.ly = 0.8f;
      yield return 0.5f;
      P.turn = 0;
      P.ly = 0;
      LookCursor(false);
      yield return 1.0f;
      P.lx = P.ly = 0;
      if (!OnSurf || b.gone) yield break;

      float px = X;
      Thing sp = Put("springplate", px, 0);
      sp.dir = 1;
      sp.py = 0;
      act.prio = 2;
      Lift();
      P.lean = 0;
      Spring co = new Spring(0);
      co.v = 60;
      bool ride = true;
      sp.onTick = delegate(Thing z) { z.q.a = Cl(co.To(ride ? 0.9f : 0.42f, 6, 0.12f, K.dtNow), 0, 1.3f); };
      Poof(px, fl, 9);
      t0 = Now;
      while (Now - t0 < 0.07) {
        Y = fl - U(1 + 14 * sp.q.a);
        yield return null;
      }
      ride = false;
      q.v += 12;
      P.a0 = P.a1 = 0;
      P.eyes = "big";
      free();
      float r0 = rot.x;
      Gust(5, 0);
      tumble = true;
      av = 0;
      yield return Sky(px, fl - U(8), 118, delegate(float k) {
        rot.x = r0 + d * 720 * Ease(k);
        av = 0;
        P.tuck = 0.6f;
        flail = 1;
      });
      tumble = false;
      rot.x = 0;
      if (surf != "wall") yield break;
      float[] hs = { 34, 14, 5 };
      for (int i = 0; i < 3; i++) {
        co.Snap(0.15f);
        co.v = 9;
        q.v -= 7;
        Poof(px, fl, 3);
        int i0 = i;
        yield return Sky(px, fl - U(8), hs[i], delegate(float k) {
          P.eyes = i0 < 1 ? "x" : "swirl";
          P.a0 = P.a1 = 1.2f - 0.4f * i0;
          P.lean = 0;
        });
        if (surf != "wall") yield break;
      }
      t0 = Now;
      while (Now - t0 < 1.4) {
        float e = (float)(Now - t0);
        Y = fl - U(2.1f + 14 * sp.q.a);
        P.a0 = P.a1 = 0;
        P.dizzy = true;
        P.lean = 6 * Sin2(e * 7) * (1 - e / 1.4f);
        if (surf != "wall") yield break;
        yield return null;
      }
      P.dizzy = false;
      P.lean = 0;
      P.eyes = "half";
      P.turn = 4;
      t0 = Now;
      while (Now - t0 < 0.7) {
        Y = fl - U(2.1f + 14 * sp.q.a);
        yield return null;
      }
      sp.onTick = null;
      float a9 = sp.q.a;
      yield return For(0.5, delegate(float k) {
        sp.q.a = a9 * (1 - Ease(k));
        Y = fl - U(2.1f + 14 * sp.q.a) + U(2.1f) * k;
      });
      if (!Down1(on, 0)) yield break;
      act.prio = 1;
      sp.End();
      stuff.Remove(sp);
      yield return 0.4f;
      if (!OnSurf || b.gone) yield break;
      // that thing there
      dir = d;
      P.turn = 44;
      P.eyes = "grumpy";
      P.lean = 5;
      yield return 0.9f;
      SayX("button.you");
      yield return 2.2f;
      P.lean = 0;
      if (!OnSurf || b.gone) yield break;
      act.prio = 2;
      yield return Windup(0.9f);
      if (!OnSurf || b.gone) yield break;
      Lift();
      yield return Sky(bx, fl - U(7.7f), 12, delegate(float k) { P.a0 = P.a1 = 2; });
      if (surf != "wall") yield break;
      press();
      q.v -= 8;
      yield return For(0.1, delegate(float k) {
        b.q.a = Math.Max(0.02f, 1 - k);
        Y = fl - U(7.7f) * (1 - k);
      });
      b.grow = 0.02f;
      Poof(bx, fl, 8);
      if (!Down1(on, 6)) yield break;
      act.prio = 1;
      P.a0 = P.a1 = 0;
      yield return 0.3f;
      for (int i = 0; i < 2; i++) {
        Hop(5);
        while (surf == "air") yield return null;
        Poof(X, fl, 2);
        yield return 0.08f;
      }
      if (!OnSurf || sg.gone) yield break;
      P.eyes = "happy";
      yield return Dusting();
      P.eyes = null;
      // that was that. Or was it
      dir = -d;
      yield return Go(bx - d * 14 * u, "walk");
      if (!OnSurf || b.gone) yield break;
      Spring pop = new Spring(0.02f);
      bool upNow = false;
      b.onTick = delegate(Thing z) {
        z.q.b = 0;
        z.q.a = Math.Max(0.02f, pop.To(upNow ? 1 : 0.02f, upNow ? 3.2f : 6, upNow ? 0.35f : 1, K.dtNow));
        z.grow = z.q.a < 0.05f ? 0.02f : 1;
      };
      for (int i = 0; i < 2; i++) {
        upNow = true;
        Poof(bx, fl, 3);
        yield return 0.35f;
        P.eyes = "big";
        q.v += 3;
        P.lx = 0.9f * d;
        yield return 0.7f;
        if (!OnSurf || b.gone) yield break;
        P.lx = 0;
        yaw.v += 700 * d;
        dir = d;
        P.turn = 44;
        upNow = false;
        Poof(bx, fl, 2);
        yield return 0.9f;
        P.eyes = "half";
        yield return i == 0 ? 0.5f : 0.8f;
        if (!OnSurf || b.gone) yield break;
        if (i == 0) {
          P.eyes = null;
          dir = -d;
          yield return Go(X - d * 4 * u, "walk");
          if (!OnSurf || b.gone) yield break;
        }
      }
      // there is a lid for everything
      P.lx = -0.8f * d;
      P.eyes = "sly";
      yield return 0.6f;
      P.lx = 0;
      yield return Beside(sg.x, 9, "trot", 0);
      if (!OnSurf || sg.gone) yield break;
      sg.shadow = -1;
      yield return Grab(sg, 2);
      if (!OnSurf || b.gone) yield break;
      P.eyes = null;
      P.a1 = 1.2f;
      P.f1 = 1.6f;
      yield return Go(bx - d * 11 * u, "walk");
      if (!OnSurf || b.gone) yield break;
      dir = d;
      P.turn = 44;
      P.hip = 2.2f;
      P.lean = 9;
      P.a1 = 0.9f;
      yield return 0.16f;
      Empty(1);
      sg = Put("sign", bx, 0);
      sg.dir = 1;
      sg.py = 0;
      sg.Facing(90);
      sg.shadow = 2;
      Poof(bx, fl, 7);
      q.v += 3;
      P.hip = 3;
      P.lean = 0;
      P.a1 = P.f1 = 0;
      yield return 0.7f;
      if (!OnSurf || sg.gone) yield break;
      // it pushes from below. Twice. Then it has understood
      Spring lift = new Spring(0);
      float want = 0;
      Thing sg0 = sg;
      sg.onTick = delegate(Thing z) {
        float v = Cl(lift.To(want, 5, 0.3f, K.dtNow), 0, 4);
        z.y = fl - U(v);
        z.tilt = 3 * v * Sin2(Now * 24);
      };
      b.onTick = null;
      for (int i = 0; i < 2; i++) {
        want = 2.4f - 0.9f * i;
        b.grow = 1;
        b.q.b = 0;
        b.q.a = 0.30f - 0.1f * i;
        P.eyes = "big";
        yield return 0.6f;
        if (!OnSurf || sg.gone || b.gone) yield break;
        P.eyes = "grumpy";
        P.a1 = 1.9f;
        P.f1 = 1;
        yield return 0.18f;
        P.a1 = 1.1f;
        P.f1 = 3;
        P.lean = 8;
        yield return 0.05f;
        want = 0;
        lift.Snap(0);
        b.q.a = 0.02f;
        b.grow = 0.02f;
        Ding(bx, fl - U(12), "#FFFFFF");
        Poof(bx, fl, 4);
        q.v += 2;
        yield return 0.2f;
        P.a1 = P.f1 = 0;
        P.lean = 0;
        yield return 0.7f;
        if (!OnSurf || sg.gone) yield break;
      }
      P.eyes = "half";
      P.turn = 14;
      SayX("button.deal");
      yield return 2.2f;
      if (!OnSurf || sg.gone) yield break;
      sg.onTick = null;
      sg.y = fl;
      sg.tilt = 0;
      P.eyes = null;
      dir = -d;
      yield return Go(X - d * 16 * u, "sneak");
      if (!OnSurf || sg.gone) yield break;
      P.turn = 14;
      // when he is gone, it takes the sign with it
      float down = 0;
      Buddy me = this;
      sg0.loose = delegate(Thing z, float dt) {
        if (z.freeAge < 1.6f) {
          z.tilt = z.freeAge > 1.0f ? 4 * Sin2(z.freeAge * 40) : 0;
          return;
        }
        down += dt * 4;
        z.tilt = d * 90 * Math.Min(1, down * down);
        if (down > 1) {
          z.grow = 0.02f;
          K.At(me, delegate { K.Dust(z.x, z.y, 4, s); });
          z.gone = true;
        }
      };
    } else {
      // somebody has to see to it that nobody does
      yield return HatDown();
      if (!OnSurf || b.gone) yield break;
      P.turn = 24;
      yield return Fetch(1, "hat:hardhat");
      P.a1 = 1.4f;
      yield return 0.3f;
      P.a1 = 2.4f;
      yield return 0.18f;
      Empty(1);
      costume = "hardhat";
      q.v -= 3;
      P.a1 = 1.6f;
      yield return 0.25f;
      P.a1 = 2.4f;
      P.f1 = 1;
      q.v -= 2;
      Ding(Head.x, Head.y - 2 * u, "#FFFFFF");
      yield return 0.14f;
      P.a1 = P.f1 = 0;
      dir = -d;
      P.turn = 26;
      P.eyes = "half";
      SayX("button.guard");
      yield return 2.2f;
      if (!OnSurf || b.gone) yield break;
      // up and down, like a real one
      P.eyes = null;
      for (int i = 0; i < 3; i++) {
        Co go = new Co();
        go.Start(Go(bx + (i % 2 == 0 ? d : -d) * 15.5f * u, "walk"));
        while (go.Step(Now)) {
          P.lean = -5;
          P.a0 = 0.9f * Sin2(Now * 9);
          P.a1 = -P.a0;
          if (!OnSurf || b.gone) yield break;
          yield return null;
        }
        P.lean = 0;
        P.a0 = P.a1 = 0;
        Poof(X, fl, 2);
        q.v -= 3;
        yield return 0.25f;
        dir = -dir;
        P.turn = 26;
        yield return 0.5f;
        if (!OnSurf || b.gone) yield break;
      }
      // it is a long day, and there is only one seat
      yield return Yawn();
      if (!OnSurf || b.gone) yield break;
      P.turn = 14;
      P.lx = -1;
      yield return 0.4f;
      P.lx = 1;
      yield return 0.4f;
      P.lx = 0;
      int sd = X <= bx ? 1 : -1;
      dir = sd;
      act.prio = 2;
      yield return Windup(0.6f);
      if (!OnSurf || b.gone) yield break;
      Lift();
      yield return Sky(bx, fl - U(7.7f), 7, delegate(float k) { P.a0 = P.a1 = 1.8f; });
      if (surf != "wall") yield break;
      dir = -d;
      P.sit = 1;
      P.turn = 14;
      P.a0 = P.a1 = 0;
      P.eyes = "closed";
      for (int i = 0; i < 2; i++) {
        yield return For(0.6, delegate(float k) { P.lean = 4 * Sin2(k * 6.28); });
        if (surf != "wall") yield break;
      }
      press();
      Y = fl - U(5.2f);
      q.v -= 4;
      yield return 0.5f;
      P.eyes = "big";
      yield return 0.8f;
      P.ly = 0.8f;
      yield return 0.5f;
      P.ly = 0;
      P.turn = 0;
      LookCursor(false);
      yield return 1.1f;
      P.lx = P.ly = 0;
      if (surf != "wall" || b.gone) yield break;
      // very, very slowly down again. Perhaps it has not noticed
      dir = -sd;
      P.sit = 0;
      P.eyes = "strain";
      yield return 0.5f;
      yield return Sky(bx - sd * 15 * u, fl, 2, null);
      if (!Down1(on, 0)) yield break;
      act.prio = 1;
      P.eyes = "big";
      dir = sd;
      P.turn = 34;
      yield return 0.8f;
      if (!OnSurf || b.gone) yield break;
      Pile paper = Heap(bx, 2);
      paper.keep = 0.3f;
      List<Bit> bits = new List<Bit>();
      free();
      b.tilt = 0;
      q.v += 6;
      Poof(bx, fl, 6);
      K.At(this, delegate { K.Confetti(bx, fl - 7 * u, 26); });
      Scraps(paper, bits, bx, fl - U(7), fl, 20, 46, 30);
      P.eyes = "closed";
      P.a0 = P.a1 = 2.4f;
      P.f0 = P.f1 = -1;
      P.hip = 1.7f;
      P.q = -0.12f;
      yield return 1.5f;
      if (!OnSurf || b.gone) yield break;
      P.eyes = "wink";
      yield return 0.6f;
      P.hip = 3;
      P.q = 0;
      P.a0 = P.a1 = P.f0 = P.f1 = 0;
      P.eyes = "big";
      P.ly = -0.8f;
      yield return 0.7f;
      P.eyes = "star";
      q.v += 5;
      yield return 0.5f;
      P.ly = 0;
      SayX("button.party");
      yield return 2.2f;
      if (!OnSurf || b.gone) yield break;
      // once more. And once more
      P.eyes = null;
      P.turn = 14;
      P.lx = -1;
      yield return 0.35f;
      P.lx = 1;
      yield return 0.35f;
      P.lx = 0;
      yield return Beside(bx, 14.5f, "walk", 0);
      if (!OnSurf || b.gone) yield break;
      int[] many = { 14, 9, 1 };
      for (int i = 0; i < 3; i++) {
        P.eyes = i < 2 ? "sly" : "happy";
        P.a1 = 1.9f;
        P.f1 = 1;
        yield return 0.35f;
        P.a1 = 1.2f;
        P.f1 = 3;
        P.lean = 10;
        press();
        q.v += 2;
        yield return 0.1f;
        free();
        P.lean = 0;
        int m0 = many[i];
        if (i < 2)
          K.At(this, delegate { K.Confetti(bx, fl - 7 * u, m0); });
        Scraps(paper, bits, bx, fl - U(7), fl, i < 2 ? 5 : 1, i < 2 ? 40 : 16, i < 2 ? 26 : 5);
        P.eyes = "happy";
        if (i < 2) {
          P.a0 = P.a1 = 2.3f;
          P.f0 = P.f1 = 0;
          Hop(9);
          while (surf == "air") yield return null;
          yield return 0.8f;
        } else {
          P.a1 = P.f1 = 0;
          Bit last = bits[bits.Count - 1];
          t0 = Now;
          while (last.at != null && Now - t0 < 4) {
            LookAt(last.x, last.y, false);
            if (Now - t0 > 0.6) P.eyes = null;
            yield return null;
          }
          P.lx = P.ly = 0;
          yield return 0.6f;
        }
        P.a0 = P.a1 = P.f0 = P.f1 = 0;
        if (!OnSurf || b.gone) yield break;
      }
      // empty. It did well
      P.eyes = "half";
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.3f;
        P.f1 = 2.6f;
        yield return 0.18f;
        P.a1 = 0.9f;
        b.q.b = 0.3f;
        bp.Snap(0.3f);
        yield return 0.2f;
      }
      P.a1 = P.f1 = 0;
      yield return 0.3f;
      Poof(bx, fl, 4);
      yield return For(0.5, delegate(float k) { b.q.a = Math.Max(0.02f, 1 - Ease(k)); });
      b.End();
      stuff.Remove(b);
      Poof(sx, fl, 3);
      yield return For(0.3, delegate(float k) { sg.tilt = d * 90 * k * k; });
      sg.End();
      stuff.Remove(sg);
      yield return 0.5f;
      if (!OnSurf) yield break;
      // and who sweeps this up? Yes, yes
      P.eyes = null;
      P.ly = 0.8f;
      P.lx = -0.8f;
      yield return 0.5f;
      P.lx = 0.8f;
      yield return 0.5f;
      P.lx = P.ly = 0;
      yield return Sigh();
      if (!OnSurf) yield break;
      yield return Fetch(1, "broom");
      if (!OnSurf) yield break;
      float a1 = 1e9f, a2 = -1e9f;
      foreach (Bit z in bits) {
        a1 = Math.Min(a1, z.x);
        a2 = Math.Max(a2, z.x);
      }
      int side = Math.Abs(X - a1) < Math.Abs(X - a2) ? 1 : -1;
      if (side > 0 && a1 - 16 * u < lo) side = -1;
      if (side < 0 && a2 + 16 * u > hi) side = 1;
      yield return RakeTo(bits, side > 0 ? a2 + 6 * u : a1 - 6 * u, side > 0 ? a1 - 2 * u : a2 + 2 * u, fl, side);
      if (!OnSurf) yield break;
      P.lean = 0;
      yield return Stow(1);
      if (!OnSurf) yield break;
      yield return AllIn(paper, bits, X + side * 22 * u, 0.06f);
      if (!OnSurf) yield break;
      yield return HatOff("#FF8FB1");
    }
    if (!OnSurf) yield break;
    P.eyes = null;
    yield return 0.2f;
  }
  // the ends of what he stands on, also while he is in the air above the floor
  float SpanLo { get { return OnSurf ? SurfMin() : mon.Min; } }
  float SpanHi { get { return OnSurf ? SurfMax() : mon.Max; } }

  // ================= banana =================
  // glides along on something slippery until it stops
  IEnumerator Glide1(float v, float slow, Action<float> pose) {
    float v0 = v;
    while (Math.Abs(v) > 14 * s) {
      v -= v * slow * K.dtNow;
      VX = v;
      if (X < SurfMin() + 2 * u && v < 0 || X > SurfMax() - 2 * u && v > 0) {
        v = 0;
        q.v -= 4;
      }
      if (pose != null) pose(Math.Abs(v / v0));
      if (!OnSurf) yield break;
      yield return null;
    }
    VX = 0;
  }
  // 0 it is not getting him. It is, 1 into the bin with it, and then a very beautiful idea, 2 it does not want to be opened
  public IEnumerator S_Banana() {
    if (!OnSurf) yield break;
    int way = Way(3);
    IntPtr on = winH;
    yield return RoomFor(way == 0 ? 30 : 34, way == 0 ? 120 : 60);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, lo = SurfMin() + 2, hi = SurfMax() - 2;
    double t0;
    if (way == 2) {
      yield return HatDown();
      if (!OnSurf) yield break;
    }
    P.turn = 30;
    yield return Fetch(1, "banana");
    if (!OnSurf) yield break;
    Look c = hold[1];
    P.eyes = "happy";
    P.a1 = 1.2f;
    P.f1 = 2;
    yield return 0.9f;
    // hello?
    P.eyes = null;
    q.v += 4;
    c.ang = 8;
    yield return 0.09f;
    c.ang = -8;
    yield return 0.09f;
    c.ang = 0;
    yield return 0.35f;
    P.turn = 24;
    yield return For(0.25, delegate(float k) {
      P.a1 = 1.2f + 0.9f * k;
      P.f1 = 2 + k;
      c.ang = 24 * k;
    });
    P.lean = 3;
    P.lx = 0.5f * d;
    P.ly = -0.3f;
    yield return 0.3f;
    SayX("banana.phone");
    yield return 2.3f;
    P.lx = 0;
    for (int i = 0; i < 2; i++) {
      P.ly = 0.5f;
      P.lean = 6;
      yield return 0.14f;
      P.ly = 0;
      P.lean = 3;
      yield return 0.2f;
    }
    P.eyes = "half";
    yield return 0.6f;
    yield return For(0.2, delegate(float k) {
      P.a1 = 2.1f - 0.9f * k;
      P.f1 = 3 - k;
      c.ang = 24 * (1 - k);
    });
    P.lean = 0;
    P.eyes = null;
    yield return 0.4f;
    if (!OnSurf) yield break;
    if (way < 2) {
      // it was for him. So he may eat it
      P.a0 = 1.3f;
      P.f0 = 2.6f;
      P.eyes = "strain";
      yield return 0.5f;
      c.n = 1;
      q.v += 3;
      P.eyes = "star";
      K.At(this, delegate { K.Spark(Hand(1).x, Hand(1).y - 5 * u, 3); });
      P.a0 = P.f0 = 0;
      yield return 0.7f;
      for (int i = 2; i < 5; i++) {
        P.eyes = null;
        P.a1 = 1.5f;
        P.f1 = 2.8f;
        P.lean = 5;
        P.mouth = "o";
        yield return 0.16f;
        c.n = i;
        Bits(2, "#FFF3C9");
        P.a1 = 1.0f;
        P.f1 = 2;
        P.lean = 0;
        P.eyes = i == 2 ? "closed" : "happy";
        yield return Chew(i == 2 ? 0.9f : 0.6f);
        if (!OnSurf) yield break;
      }
      P.eyes = null;
      yield return 0.4f;
    }
    if (way == 0) {
      // over his shoulder
      P.eyes = "happy";
      P.turn = 34;
      P.a1 = 0.5f;
      P.f1 = 2.5f;
      yield return 0.18f;
      P.a1 = 2.3f;
      P.f1 = -0.5f;
      yield return 0.07f;
      V h0 = Hand(1);
      Empty(1);
      Thing p = Air("peel", h0.x, h0.y, 0);
      p.Throw(-d * 95 * s, -170 * s, -d * 300);
      yield return 0.35f;
      P.a1 = P.f1 = 0;
      yield return Go(X + d * 9 * u, "walk");
      if (!OnSurf || p.gone) yield break;
      P.eyes = null;
      yield return 0.5f;
      // wait a moment. He has seen this before
      P.turn = 10;
      P.lx = -d;
      yield return 0.7f;
      dir = -d;
      P.turn = 40;
      P.lx = 0;
      P.eyes = "half";
      yield return 0.8f;
      P.turn = 6;
      LookCursor(false);
      yield return 0.4f;
      SayX("banana.know");
      yield return 2.2f;
      P.lx = P.ly = 0;
      if (!OnSurf || p.gone) yield break;
      P.turn = 44;
      P.eyes = null;
      yield return Beside(p.x, 11, "sneak", 0);
      if (!OnSurf || p.gone) yield break;
      int k0 = dir;
      P.lean = -5;
      P.eyes = "sly";
      P.hip = 2.4f;
      yield return 0.6f;
      P.hip = 3;
      P.lean = 12;
      P.a0 = 1.6f;
      q.v += 4;
      p.walls = false;
      p.sinks = true;
      p.Throw(k0 * 30 * s, -Math.Max(1500 * s, (float)Math.Sqrt(2 * p.grav * s * Math.Max(0, p.y - mon.scr.Top +
          40 * u))), 700);
      p.onTick = delegate(Thing z) {
        if (z.y < mon.scr.Top - 16 * u) {
          z.fall = false;
          z.vx = z.vy = z.av = 0;
          z.onTick = null;
        }
      };
      K.At(this, delegate { K.Spark(p.x, fl - 2 * u, 6); });
      Gust(3, 0);
      yield return 0.2f;
      P.a0 = 0;
      P.lean = 0;
      P.ly = -1;
      P.eyes = null;
      yield return 1.6f;
      P.ly = 0;
      P.eyes = "happy";
      yield return Dusting();
      if (!OnSurf || p.gone) yield break;
      // la la la
      dir = d;
      P.turn = 34;
      float land = Cl(X + d * 38 * u, lo + 8 * u, hi - 8 * u);
      p.fall = false;
      p.x = land;
      p.y = mon.scr.Top - 12 * u;
      p.tilt = 0;
      p.sinks = false;
      p.vx = p.vy = p.av = 0;
      Co cw = new Co();
      cw.Start(Go(land + d * 30 * u, "walk"));
      t0 = Now;
      bool drop = false;
      double nt = 0;
      while (cw.Step(Now) && (land - X) * d > 6.5f * u) {
        P.eyes = "closed";
        P.mouth = "o";
        if (Now > nt) {
          nt = Now + 0.45;
          V m = OnBody(6, -8);
          Note(m.x, m.y, d * 14 * s);
        }
        if (!drop && (land - X) * d < 28 * u) {
          drop = true;
          p.Drop(fl, (float)((land - X) * d - 7 * u) / Math.Max(40 * s, Math.Abs(VX)));
        }
        if (!OnSurf || p.gone) yield break;
        yield return null;
      }
      cw.Stop();
      goalX = float.NaN;
      P.mouth = null;
      if (!OnSurf || p.gone) yield break;
      // so that is where it went
      p.onTick = delegate(Thing z) {
        z.fall = false;
        z.x = X + d * 1.5f * u;
        z.y = fl;
        z.tilt = 0;
      };
      P.eyes = "big";
      q.v += 5;
      flail = 1;
      act.prio = 2;
      double s0 = Now;
      yield return Glide1(d * 470 * s, 0.95f, delegate(float k) {
        float e = (float)(Now - s0);
        flail = 1;
        P.turn = 50;
        P.lean = -18 * k + 14 * Sin2(e * 6) * k;
        P.a0 = 1.6f + 0.7f * Sin2(e * 15);
        P.a1 = 1.6f - 0.7f * Sin2(e * 15);
        P.hip = 2.6f;
        if (Chance(0.4))
          K.At(this, delegate { K.Puff(X - d * 6 * u, fl, -d, s); });
      });
      act.prio = 1;
      if (!OnSurf || p.gone) yield break;
      // and still standing
      P.lean = 0;
      P.hip = 3;
      P.a0 = P.a1 = 1.4f;
      yield return 0.9f;
      P.eyes = null;
      P.turn = 14;
      P.lx = -1;
      yield return 0.4f;
      P.lx = 1;
      yield return 0.4f;
      P.lx = 0;
      P.eyes = "happy";
      P.a0 = P.a1 = 2.3f;
      q.v += 5;
      yield return 1.0f;
      if (!OnSurf || p.gone) yield break;
      p.onTick = null;
      int f0 = X + d * 34 * u < hi && X + d * 34 * u > lo ? d : -d;
      p.Throw(f0 * 120 * s, -330 * s, 500);
      P.eyes = "big";
      yield return 0.05f;
      P.sit = 1;
      q.v -= 9;
      P.a0 = P.a1 = 0.6f;
      Poof(X, fl, 7);
      K.At(this, delegate { K.Spark(X, fl - 3 * u, 5); });
      yield return 0.9f;
      P.eyes = "half";
      P.a0 = P.a1 = 0;
      SayX("banana.got");
      yield return 2.2f;
      if (!OnSurf || p.gone) yield break;
      yield return StandUp();
      P.eyes = null;
      yield return Dusting();
      if (!OnSurf || p.gone) yield break;
      // two claws, a stretched arm, and never let it out of his eyes
      yield return Beside(p.x, 11, "sneak", 0);
      if (!OnSurf || p.gone) yield break;
      P.eyes = "half";
      P.lean = -6;
      yield return 0.5f;
      P.a1 = 0.7f;
      P.f1 = 3;
      P.lean = 6;
      yield return 0.35f;
      P.a1 = 0;
      P.lean = -8;
      P.eyes = "big";
      yield return 0.35f;
      P.lean = 0;
      P.eyes = "strain";
      yield return Grab(p, 4);
      if (!OnSurf) yield break;
      P.a1 = 1.4f;
      P.f1 = 2.2f;
      yield return 0.6f;
      P.eyes = null;
      yield return IntoBin("banana.bin");
    } else if (way == 1) {
      // not on the floor. Never on the floor
      P.turn = 16;
      P.ly = 0.6f;
      yield return 0.5f;
      P.ly = 0;
      yield return NoNo();
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 44;
      Empty(1);
      P.a1 = P.f1 = 0;
      Thing b = Put("bin", X + d * 22 * u, 0);
      b.dir = 1;
      b.py = 0;
      yield return Unpack(b);
      if (!OnSurf || b.gone) yield break;
      float bx = b.x;
      d = dir;
      yield return Go(Cl(bx - d * 40 * u, lo, hi), "walk");
      if (!OnSurf || b.gone) yield break;
      dir = d;
      P.turn = 44;
      yield return Fetch(1, "banana");
      if (!OnSurf || b.gone) yield break;
      hold[1].n = 4;
      P.eyes = "wink";
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.9f;
        P.f1 = 0.3f;
        yield return 0.25f;
        P.a1 = 1.5f;
        P.f1 = 1.4f;
        yield return 0.25f;
      }
      P.a1 = 2.3f;
      P.f1 = -0.4f;
      P.lean = -6;
      yield return 0.25f;
      P.a1 = 1.4f;
      P.f1 = 3;
      P.lean = 8;
      yield return 0.04f;
      V h1 = Hand(1);
      Empty(1);
      Thing p = Air("peel", h1.x, h1.y, 0);
      p.fall = false;
      float px0 = p.x, py0 = p.y;
      yield return For(0.75, delegate(float k) {
        p.x = Lerp(px0, bx, k);
        p.y = Lerp(py0, fl - U(13), k) - 30 * u * 4 * k * (1 - k);
        p.tilt = d * 540 * k;
        LookAt(p.x, p.y, false);
        if (k > 0.5f) {
          P.a1 = 0;
          P.f1 = 0;
          P.lean = 0;
        }
      });
      p.End();
      stuff.Remove(p);
      if (!OnSurf || b.gone) yield break;
      Ding(bx, fl - U(13), "#FFE27A");
      P.ly = P.lx = 0;
      P.eyes = "happy";
      P.a0 = P.a1 = 2.3f;
      q.v += 6;
      Spring w = new Spring(0);
      w.v = d * 60;
      bool wob = true;
      b.onTick = delegate(Thing z) { if (wob) z.tilt = w.To(0, 1.6f, 0.05f, K.dtNow); };
      yield return 0.9f;
      P.a0 = P.a1 = 0;
      if (!OnSurf || b.gone) yield break;
      // wobble, wobble
      for (int i = 0; i < 3; i++) {
        w.v += (i % 2 == 0 ? -d : d) * (50 + 25 * i);
        P.eyes = "big";
        yield return 0.36f;
      }
      wob = false;
      float t1 = b.tilt;
      yield return For(0.34, delegate(float k) { b.tilt = Lerp(t1, -d * 88, k * k); });
      K.At(this, delegate { K.Dust(bx - d * 9 * u, fl, 7, s); });
      q.v -= 4;
      b.tilt = -d * 88;
      Pile heap = Heap(bx - d * 10 * u, 0);
      List<Bit> old = new List<Bit>();
      for (int i = 0; i < 6; i++) {
        Bit z = heap.Add("peel", bx - d * 8 * u, fl - 3 * u);
        z.dep = i % 2;
        old.Add(z);
        heap.Kick(z, -d * (20 + 24 * i) * s, -Rnd(90, 190) * s, Rnd(-200, 200));
      }
      yield return 1.2f;
      if (!OnSurf || b.gone) yield break;
      // so many of them. Hm. HM
      P.eyes = null;
      P.ly = 0.7f;
      yield return 0.8f;
      P.turn = 6;
      P.ly = 0;
      LookCursor(false);
      yield return 0.7f;
      P.lx = P.ly = 0;
      P.eyes = "star";
      q.v += 5;
      yield return 0.6f;
      if (!OnSurf) yield break;
      P.turn = 44;
      P.eyes = "happy";
      int sg = hi - X > X - lo ? 1 : -1;
      dir = sg;
      // two of them under his feet, and off he goes
      List<Bit> two = new List<Bit>();
      old.Sort(delegate(Bit a, Bit z) { return Math.Abs(a.x - X).CompareTo(Math.Abs(z.x - X)); });
      for (int i = 0; i < 2; i++) {
        Bit z = old[i];
        two.Add(z);
        heap.Fly(z, X + (i == 0 ? -3 : 3) * u, fl, 0.35f, null);
        q.v += 1;
        yield return 0.25f;
      }
      yield return 0.25f;
      if (!OnSurf) yield break;
      foreach (Bit z in two) z.gone = true;
      old.RemoveRange(0, 2);
      Thing sk = Put("peel", X, 0), sk2 = Put("peel", X, 2);
      sk.shadow = sk2.shadow = 0;
      float off = 3.2f;
      sk.onTick = delegate(Thing z) {
        z.x = X - off * u * Cos2(YawDeg * 0.01745);
        z.y = Y;
      };
      sk2.onTick = delegate(Thing z) {
        z.x = X + off * u * Cos2(YawDeg * 0.01745);
        z.y = Y;
      };
      yield return 0.3f;
      act.prio = 2;
      int go = sg;
      for (int leg = 0; leg < 4; leg++) {
        double s0 = Now;
        int g0 = go, l0 = leg;
        dir = go;
        yield return Glide1(go * (300 - 25 * leg) * s, leg == 3 ? 1.7f : 1.15f, delegate(float k) {
          float e = (float)(Now - s0);
          if (l0 < 3) {
            P.turn = 50;
            P.lean = 12 + 5 * Sin2(e * 5);
            P.a0 = 1.3f + 0.4f * Sin2(e * 5);
            P.a1 = 1.3f - 0.4f * Sin2(e * 5);
            P.bx = 0.8f * Sin2(e * 5);
            P.eyes = "closed";
            if (l0 == 2) {
              P.lean = 0;
              P.a0 = 2.2f;
              P.a1 = 0.9f;
              P.hip = 2.2f + 0.8f * Math.Abs(Cos2(e * 3));
              P.eyes = "happy";
            }
          } else {
            P.hip = 3;
            P.turn = 40 + 1080 * Ease(e / 1.6f);
            yaw.Snap(P.turn * g0);
            P.a0 = P.a1 = 2.4f;
            P.lean = 0;
            P.bx = 0;
            P.eyes = "closed";
          }
          if (Chance(0.12))
            K.At(this, delegate {
              PFx f = K.Fx("star", X + Rnd(-8, 8) * u, fl - Rnd(2, 14) * u);
              f.life = 0.5f;
            });
        });
        if (!OnSurf) yield break;
        go = -go;
      }
      // the end: both paws up. Somebody throws flowers
      act.prio = 1;
      P.turn = 0;
      yaw.Snap(0);
      P.a0 = 2.4f;
      P.a1 = 2.4f;
      P.bx = 0;
      P.lean = 0;
      P.hip = 3;
      P.eyes = "happy";
      yield return 0.8f;
      Pile fw = Heap(X, 0);
      fw.keep = 0.3f;
      List<Bit> fl4 = new List<Bit>();
      for (int i = 0; i < 4; i++) {
        Bit z = fw.Add("flower", X + Rnd(-60, 60) * u, fl - Rnd(60, 80) * u);
        fl4.Add(z);
        z.q.a = 1;
        z.wait = 0.15f * i;
        fw.Kick(z, (X - z.x) * 0.7f, 0, Rnd(-200, 200));
      }
      yield return Bow();
      yield return 0.5f;
      SayX("banana.ice");
      yield return 2.2f;
      if (!OnSurf || b.gone) yield break;
      // the bin stands up again, and everybody goes back in
      sk.onTick = sk2.onTick = null;
      sk.y = sk2.y = fl;
      P.a0 = P.a1 = 0;
      P.eyes = null;
      yield return Beside(bx, 17, "trot", 0);
      if (!OnSurf || b.gone) yield break;
      P.a1 = 0.7f;
      P.f1 = 3;
      P.lean = 9;
      P.hip = 2.3f;
      yield return 0.2f;
      float t2 = b.tilt;
      yield return For(0.4, delegate(float k) {
        b.tilt = t2 * (1 - Ease(k));
        P.lean = 9 * (1 - k);
        P.hip = 2.3f + 0.7f * k;
        P.a1 = 0.7f + 0.8f * k;
      });
      b.tilt = 0;
      Poof(bx, fl, 4);
      P.a1 = P.f1 = 0;
      yield return 0.4f;
      if (!OnSurf || b.gone) yield break;
      P.turn = 24;
      foreach (Thing z in new Thing[] { sk, sk2 })
        if (!z.gone) {
          Bit nb = heap.Add("peel", z.x, fl);
          nb.rest = true;
          old.Add(nb);
          z.End();
          stuff.Remove(z);
        }
      yield return Claps(2);
      old.Sort(delegate(Bit a, Bit z) { return Math.Abs(a.x - bx).CompareTo(Math.Abs(z.x - bx)); });
      foreach (Bit z in old) {
        z.av = 500;
        heap.Fly(z, bx, fl - U(11), 0.55f, delegate(Bit y) {
          y.gone = true;
          q.v += 1;
          b.tilt = b.tilt > 0 ? -3 : 3;
        });
        P.lx = Cl((z.x - X) / (60 * u), -1, 1);
        yield return 0.22f;
        if (!OnSurf || b.gone) yield break;
      }
      yield return 0.6f;
      b.tilt = 0;
      P.lx = 0;
      if (!OnSurf || b.gone) yield break;
      // one flower he keeps
      Bit one = null;
      foreach (Bit z in fl4) if (!z.gone && (one == null || Math.Abs(z.x - X) < Math.Abs(one.x - X))) one = z;
      b.onTick = null;
      yield return Pack(b);
      if (!OnSurf || one == null || fw.gone) yield break;
      yield return Beside(one.x, 9, "walk", 0);
      if (!OnSurf || fw.gone) yield break;
      P.hip = 2;
      P.lean = 10;
      P.a1 = 0.5f;
      P.f1 = 3;
      yield return 0.25f;
      one.gone = true;
      Look fh = Take(1, "flower");
      fh.a = 1;
      P.hip = 3;
      P.lean = 0;
      P.a1 = 1.3f;
      P.f1 = 1.8f;
      yield return 0.4f;
      P.eyes = "closed";
      P.a1 = 1.6f;
      P.f1 = 2.8f;
      yield return 0.9f;
      P.eyes = "happy";
      P.blush = true;
      yield return 0.6f;
      P.blush = false;
      yield return Stow(1);
    } else {
      // it will not open. Not here, and not at the other end
      Action<float> tug = delegate(float k) {
        P.f0 = 2.4f + 0.5f * Sin2(k * 44);
        P.bx = 0.25f * Sin2(k * 60);
        P.q = 0.05f * k;
        P.lean = -4 * k;
      };
      P.eyes = "strain";
      P.a0 = 1.3f;
      yield return For(1.1, tug);
      P.bx = P.q = P.lean = 0;
      P.a0 = P.f0 = 0;
      P.eyes = "half";
      yield return 0.7f;
      yield return For(0.25, delegate(float k) { c.ang = 180 * k; });
      yield return 0.4f;
      P.eyes = "strain";
      P.a0 = 1.3f;
      yield return For(1.0, tug);
      P.bx = P.q = P.lean = 0;
      P.a0 = P.f0 = 0;
      P.eyes = null;
      yield return For(0.2, delegate(float k) { c.ang = 180 * (1 - k); });
      c.ang = 0;
      yield return 0.5f;
      if (!OnSurf) yield break;
      // with his teeth, if he had any. A knock on the head, then
      P.a1 = 1.6f;
      P.f1 = 3;
      P.mouth = "chew";
      P.eyes = "closed";
      yield return For(0.9, delegate(float k) { P.lean = 5 + 3 * Sin2(k * 30); });
      P.mouth = null;
      P.lean = 0;
      P.a1 = 1.2f;
      P.f1 = 2;
      P.eyes = "half";
      yield return 0.5f;
      for (int i = 0; i < 3; i++) {
        P.a1 = 1.6f;
        P.f1 = 1.4f;
        yield return 0.13f;
        P.a1 = 2.3f;
        P.f1 = 3;
        c.ang = 40;
        yield return 0.09f;
        q.v -= 4;
        Stars(2);
        c.ang = 0;
      }
      P.a1 = 1.2f;
      P.f1 = 2;
      P.eyes = null;
      yield return 0.8f;
      if (!OnSurf) yield break;
      // now he is angry. Both paws, and he squeezes
      P.turn = 14;
      P.eyes = "grumpy";
      P.a0 = P.a1 = 1.2f;
      P.f0 = P.f1 = 2.7f;
      yield return 0.4f;
      t0 = Now;
      while (Now - t0 < 1.6) {
        float k = (float)(Now - t0) / 1.6f;
        P.eyes = k < 0.3f ? "grumpy" : "strain";
        P.bx = 0.4f * k * Sin2(Now * 60);
        P.q = -0.08f * k;
        P.hip = 3 - 0.8f * k;
        c.grow = 1 + 0.12f * k * Math.Abs(Sin2(Now * 30));
        if (!OnSurf) yield break;
        yield return null;
      }
      P.bx = 0;
      P.q = 0;
      P.hip = 3;
      c.grow = 1;
      V h2 = Hand(1);
      Empty(1);
      Take(1, "peel");
      P.a0 = 0;
      P.f0 = 0;
      P.a1 = 1.2f;
      P.f1 = 2;
      Thing fr = Air("fruit", h2.x, h2.y - 3 * u, 0);
      fr.walls = false;
      fr.sinks = true;
      Ding(h2.x, h2.y - 4 * u, "#FFF3C9");
      q.v -= 8;
      float away = mon.scr.Top - 14 * u;
      fr.Throw(0, -1.08f * (float)Math.Sqrt(2 * fr.grav * s * Math.Max(20 * u, fr.y - away)), 0);
      P.eyes = "big";
      P.lean = -6;
      t0 = Now;
      while (fr.y > away && Now - t0 < 2.2) {
        P.ly = Now - t0 < 0.25 ? 0.4f : -1;
        if (!OnSurf || fr.gone) yield break;
        yield return null;
      }
      P.lean = 0;
      fr.fall = false;
      fr.y = mon.scr.Top - 14 * u;
      fr.vx = fr.vy = 0;
      if (!OnSurf || fr.gone) yield break;
      // empty. It was in there a moment ago
      P.turn = 34;
      P.ly = 0.4f;
      yield return 0.6f;
      P.a1 = 1.7f;
      P.f1 = 2.4f;
      for (int i = 0; i < 2; i++) {
        hold[1].ang = 14;
        yield return 0.12f;
        hold[1].ang = -14;
        yield return 0.12f;
      }
      hold[1].ang = 0;
      P.a1 = 1.2f;
      yield return 0.5f;
      P.ly = -1;
      P.turn = 10;
      yield return 0.8f;
      P.eyes = "star";
      q.v += 5;
      yield return 0.4f;
      if (!OnSurf || fr.gone) yield break;
      // there it comes. Here! No, here! No, there
      float mid = X, goal = Cl(mid + d * 10 * u, lo, hi);
      P.ly = -1;
      foreach (float to in new float[] { mid + d * 22 * u, mid - d * 8 * u, goal }) {
        yield return Go(Cl(to, lo, hi), "dash");
        if (!OnSurf || fr.gone) yield break;
        P.turn = 20;
        P.ly = -1;
        P.eyes = "big";
        yield return 0.12f;
      }
      dir = d;
      P.turn = 14;
      P.eyes = "closed";
      P.mouth = "open";
      P.lean = -9;
      V mt = OnBody(1.5f, -8.5f);
      fr.x = mt.x;
      fr.Drop(mt.y, 0.75f);
      t0 = Now;
      while (fr.y < mt.y && Now - t0 < 2) {
        if (!OnSurf || fr.gone) yield break;
        yield return null;
      }
      fr.End();
      stuff.Remove(fr);
      q.v -= 9;
      hip.v -= 20;
      P.mouth = null;
      P.lean = 0;
      P.puff = true;
      P.eyes = "big";
      yield return 0.6f;
      for (int i = 0; i < 3; i++) {
        P.eyes = "closed";
        yield return Chew(0.7f);
        P.puff = true;
      }
      P.puff = false;
      yield return Gulp();
      P.eyes = "happy";
      SayX("banana.catch");
      yield return 2.2f;
      if (!OnSurf) yield break;
      // and the rest is a hat
      P.eyes = null;
      P.turn = 30;
      P.a1 = 1.4f;
      P.f1 = 1.8f;
      P.lx = 0.6f * d;
      yield return 0.8f;
      P.lx = 0;
      P.eyes = "sly";
      yield return 0.4f;
      Empty(1);
      Take(2, "peelhat");
      overH = 3.4f;
      P.a0 = P.a1 = 2.4f;
      q.v -= 3;
      yield return 0.3f;
      P.a0 = P.a1 = 0;
      P.turn = 44;
      P.eyes = "half";
      yield return 0.7f;
      P.turn = -44;
      yield return 0.7f;
      P.turn = 6;
      LookCursor(false);
      SayX("banana.hat");
      yield return 2.3f;
      P.lx = P.ly = 0;
      if (!OnSurf) yield break;
      yield return Strut(0.9f);
      P.turn = 20;
      P.a1 = 2.4f;
      yield return 0.2f;
      Empty(2);
      Take(1, "peel");
      P.a1 = 1.2f;
      P.f1 = 1.6f;
      P.eyes = null;
      yield return 0.5f;
      yield return IntoBin(null);
    }
    if (!OnSurf) yield break;
    P.eyes = null;
    P.a0 = P.a1 = 0;
    yield return 0.2f;
  }
}
