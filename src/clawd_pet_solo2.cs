// Clawd the desktop pet: stories he plays alone, first batch, second half: weights, popcorn, the magnet, a house of cards, the
// conjuror's hat, a hat stand that belongs to the owner. How they are made: see clawd_pet_solo1.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= weights =================
  // shows what he has got: to one side, to the other side
  IEnumerator Flex(int n) {
    P.turn = 6;
    for (int i = 0; i < n; i++) {
      P.a0 = P.a1 = 1.0f;
      P.q = 0.08f;
      P.lean = i % 2 == 0 ? 7 : -7;
      q.v += 3;
      yield return 0.55f;
      P.a0 = P.a1 = 1.7f;
      P.q = 0;
      yield return 0.2f;
    }
    P.lean = 0;
    P.a0 = P.a1 = 0;
    yield return 0.15f;
  }
  // chalk on both paws, one clap, a white cloud
  IEnumerator ChalkUp() {
    yield return Fetch(1, "chalk");
    P.ly = 0.4f;
    yield return 0.5f;
    P.turn = 12;
    Action<int> white = delegate(int n) {
      V c = OnBody(2, -3.4f);
      K.At(this, delegate {
        for (int j = 0; j < n; j++) {
          PFx f = K.Fx(j % 3 == 0 ? "smoke" : "crumb", c.x + Rnd(-4, 4) * u, c.y + Rnd(-2, 1) * u);
          f.vx = Rnd(-34, 34) * s;
          f.vy = -Rnd(4, 40) * s;
          f.g = j % 3 == 0 ? 0 : 260 * s;
          f.drag = 2;
          f.life = Rnd(0.5, 0.9);
          f.size = j % 3 == 0 ? 0.4f : 1;
          f.floor = Y - 1;
          f.col = Color.White;
        }
      });
    };
    for (int i = 0; i < 7; i++) {
      HandsTo(0, -3.4f + (i % 2) * 1.6f, 5 - (i % 2) * 3);
      q.v += 1;
      white(2);
      yield return 0.15f;
    }
    P.on0 = P.on1 = P.front = false;
    P.a1 = 1.2f;
    P.f1 = 1.4f;
    yield return Stow(1);
    P.turn = 8;
    P.ly = 0.5f;
    P.a0 = P.a1 = 1.3f;
    yield return 0.35f;
    HandsTo(0, -3.2f, 0);
    q.v -= 3;
    white(12);
    yield return 0.35f;
    P.on0 = P.on1 = P.front = false;
    P.a0 = P.a1 = 0;
    P.ly = 0;
    P.eyes = "closed";
    yield return 0.3f;
    P.eyes = null;
  }
  // things from the floor hop into an open suitcase, one after the other
  IEnumerator InHops(List<Thing> l, Thing c) {
    foreach (Thing a in l) {
      if (a.gone || c.gone) continue;
      if (a.y > c.y + 12 * u) {
        stuff.Remove(a);
        a.Let();
        continue;
      }
      float T = 0.5f;
      a.walls = false;
      a.Throw((c.x - a.x) / T, (c.y - U(7) - a.y) / T - 500 * s * T, Math.Sign(c.x - a.x) * 500);
      double t0 = Now;
      P.lean = 3;
      q.v += 1;
      while (Now - t0 < T) {
        P.ly = -0.3f;
        yield return null;
      }
      a.End();
      stuff.Remove(a);
      c.tilt = 4;
      yield return 0.06f;
      c.tilt = 0;
      P.lean = 0;
      yield return 0.12f;
    }
    P.ly = 0;
  }
  // 0 a feather is too much, 1 the discs slide off, 2 he really does it, 3 they are balloons
  public IEnumerator S_Weights() {
    if (!OnSurf) yield break;
    int way = Way(4);
    IntPtr on = winH;
    yield return RoomFor(36, 58);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y;
    double t0;
    // how strong is he? He has a look at his arm. Very strong
    P.turn = 14;
    P.a1 = 1.5f;
    P.lx = 0.8f * dir;
    P.ly = 0.1f;
    yield return 0.7f;
    q.v += 3;
    P.a1 = 1.8f;
    yield return 0.4f;
    P.a1 = 0;
    P.a0 = 1.5f;
    P.lx = -0.8f * dir;
    yield return 0.7f;
    q.v += 3;
    P.a0 = 1.8f;
    yield return 0.4f;
    P.a0 = 0;
    P.lx = P.ly = 0;
    P.eyes = "sly";
    yield return Flex(2);
    P.eyes = "sly";
    SayX("weights.idea");
    yield return 1.9f;
    P.eyes = null;
    if (!OnSurf) yield break;
    dir = d;
    Thing t = new Thing(this, "barbell", X + d * 27 * u, Y, 12);
    if (surf == "win") t.landY = Y;
    t.dir = 1;
    t.Facing(t.view);
    t.q.n = way == 3 ? 1 : 0;
    bool held = false, one = false;
    Spring bend = new Spring(0);
    t.onTick = delegate(Thing z) {
      z.q.a = z.q.n == 1 ? 0 : bend.To(held ? 2.3f : 0, 3.6f, 0.22f, K.dtNow);
      if (one) {
        V h = Hand(1);
        z.x = h.x;
        z.y = h.y + U(6.6f);
        return;
      }
      if (!held) return;
      V a = Hand(0), b = Hand(1);
      if (a.x > b.x) {
        V c = a;
        a = b;
        b = c;
      }
      z.tilt = (float)(Math.Atan2(b.y - a.y, b.x - a.x) * 57.3);
      z.x = (a.x + b.x) / 2;
      z.y = (a.y + b.y) / 2 + U(6.6f);
    };
    yield return Unpack(t);
    if (!OnSurf) yield break;
    // once around it, and a push. It does not even notice
    yield return RoundIt(t, 25);
    if (!OnSurf || t.gone) yield break;
    yield return Go(t.x - dir * 21 * u, "walk");
    if (!OnSurf) yield break;
    P.a1 = 1.2f;
    P.f1 = 3;
    yield return 0.2f;
    P.lean = 12;
    P.eyes = "strain";
    yield return For(0.8, delegate(float k) {
      P.bx = 0.15f * Sin2(k * 40);
      if (way == 3) t.tilt = 3 * Sin2(k * 12);
    });
    t.tilt = 0;
    P.bx = 0;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    P.eyes = "big";
    yield return 0.6f;
    yield return Nod(2);
    P.eyes = null;
    if (!OnSurf) yield break;
    yield return Go(t.x, "walk");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 0;
    yield return 0.2f;
    yield return ChalkUp();
    if (!OnSurf) yield break;
    yield return Limber(2);
    if (!OnSurf) yield break;
    P.turn = 0;
    P.eyes = way == 3 ? "sly" : "half";
    yield return 0.45f;
    if (way != 3) {
      // first with one paw, by the way
      P.hip = 2.0f;
      P.a1 = -1.0f;
      P.ly = 0.7f;
      yield return 0.35f;
      P.ly = 0;
      for (int i = 0; i < 2; i++) {
        P.a1 = -0.5f;
        P.lean = -6;
        q.v += 2;
        t.tilt = 1.5f;
        yield return 0.12f;
        t.tilt = 0;
        P.a1 = -1.0f;
        P.lean = 0;
        yield return i == 0 ? 0.35f : 0.1f;
      }
      P.a1 = 0;
      P.hip = 3;
      P.eyes = "big";
      P.ly = 0.8f;
      yield return 0.9f;
      P.ly = 0;
      P.eyes = "grumpy";
      yield return 0.5f;
      if (!OnSurf) yield break;
      // both paws: it does not care at all
      P.hip = 1.5f;
      P.a0 = P.a1 = -1.1f;
      P.ly = 0.8f;
      yield return 0.4f;
      if (!OnSurf) yield break;
      held = true;
      P.eyes = "strain";
      P.ly = 0;
      yield return For(1.5, delegate(float k) {
        P.hip = 1.5f + 0.5f * k;
        P.q = 0.09f * k;
        P.bx = 0.28f * Sin2(k * 90);
        P.sweat = k > 0.4f;
      });
      P.bx = 0;
      held = false;
      t.tilt = 0;
      t.Throw(0, 60 * s, 0);
      q.v -= 9;
      Poof(t.x, fl, 6);
      P.a0 = P.a1 = 1.5f;
      P.sit = 1;
      P.hip = 3;
      P.q = 0;
      P.eyes = "big";
      yield return 0.9f;
      P.a0 = P.a1 = 0;
      P.eyes = "half";
      yield return 1.0f;
      yield return Wipe();
      P.turn = 0;
      P.eyes = "grumpy";
      P.ly = 0.5f;
      yield return 0.9f;
      P.ly = 0;
      yield return StandUp();
      if (!OnSurf) yield break;
      P.turn = 0;
      P.sweat = false;
      // with everything he has
      yield return Breath(2);
      P.turn = 0;
      if (!OnSurf) yield break;
      P.q = -0.08f;
      P.hip = 1.3f;
      P.a0 = P.a1 = -1.1f;
      P.eyes = "closed";
      yield return 0.5f;
      if (!OnSurf) yield break;
      held = true;
      t.fall = false;
      bend.v = 40;
      P.eyes = "strain";
      P.sweat = true;
      yield return For(0.55, delegate(float k) {
        P.hip = 1.3f + 1.7f * Ease(k);
        P.a0 = P.a1 = -1.1f + 1.8f * Ease(k);
        P.bx = 0.2f * Sin2(k * 50);
      });
      q.v -= 5;
      yield return For(1.3, delegate(float k) {
        P.bx = 0.2f * Sin2(k * 100);
        P.q = -0.05f;
      });
      P.hip = 1.9f;
      yield return 0.25f;
      q.v += 7;
      bend.v = -60;
      yield return For(0.34, delegate(float k) {
        P.hip = 1.9f + 1.1f * Ease(k);
        P.a0 = P.a1 = 0.7f + 1.7f * Ease(k);
        P.q = 0.05f;
      });
      bend.v = 50;
      yield return For(1.4, delegate(float k) {
        P.bx = 0.22f * Sin2(k * 85);
        P.hip = 2.8f + 0.15f * Sin2(k * 57);
      });
      P.q = 0;
      if (!OnSurf) yield break;
    }
    if (way == 0) {
      P.eyes = "happy";
      yield return For(0.9, delegate(float k) { P.bx = 0.18f * Sin2(k * 40); });
      Thing f = Air("feather", t.x + d * U(14), Math.Max(mon.scr.Top, Head.y - 58 * u), 2);
      f.glide = 56;
      f.fall = true;
      t0 = Now;
      P.eyes = "strain";
      while (Now - t0 < 12 && f.y < Head.y - 5.5f * u) {
        if (Now - t0 > 3) f.glide = 56 + 90 * (float)(Now - t0 - 3);
        P.bx = 0.2f * Sin2(Now * 40);
        if (Now - t0 > 0.7) {
          P.lx = d;
          P.ly = -0.9f;
          P.eyes = "big";
        }
        f.x += (t.x + d * U(14) - f.x) * Math.Min(1, K.dtNow * 3);
        yield return null;
      }
      if (!OnSurf) yield break;
      // it sits down on one end. For a moment nothing happens
      f.fall = false;
      f.tilt = 0;
      float down = 0, v = 0;
      t0 = Now;
      while (Now - t0 < 2.6) {
        float e0 = (float)(Now - t0);
        if (e0 > 0.8f) {
          v += (0.4f + v * 1.6f) * K.dtNow;
          down = Math.Min(1, down + v * K.dtNow);
        }
        P.eyes = e0 < 0.8f ? "big" : "strain";
        P.a1 = 2.4f - 2.6f * down;
        P.a0 = 2.4f;
        P.lean = 14 * down;
        P.bx = d * 0.6f * down + 0.15f * Sin2(Now * 50) * (1 - down);
        P.hip = 2.8f - 0.6f * down;
        V e = t.At(0, -6.6f, d * 14);
        float near = e0 > 0.7f ? 1 : Math.Min(1, K.dtNow * 9);
        f.x += (e.x - f.x) * near;
        f.y += (e.y - U(5.6f) - f.y) * near;
        if (down >= 1) break;
        yield return null;
      }
      act.prio = 1;
      held = false;
      P.eyes = "x";
      P.lean = 0;
      P.bx = 0;
      P.a0 = P.a1 = -0.8f;
      P.loaf = 1;
      P.splay = 1;
      P.q = -0.32f;
      q.v -= 10;
      Quake(X, fl, 1.2f);
      t.vx = 0;
      t0 = Now;
      float tx = t.x, ty = t.y, tl = t.tilt;
      while (Now - t0 < 0.14) {
        float k = (float)((Now - t0) / 0.14);
        t.tilt = tl * (1 - k);
        t.x = Lerp(tx, X, k);
        t.y = Lerp(ty, fl - 3.6f * u, k * k);
        yield return null;
      }
      t.tilt = 0;
      t.y = fl - 3.6f * u;
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      P.loaf = 1;
      Poof(X, fl, 6);
      f.fall = true;
      f.glide = 40;
      t0 = Now;
      while (Now - t0 < 2.6) {
        f.x += (X + d * 3 * u - f.x) * Math.Min(1, K.dtNow * 4);
        t.y = Head.y + U(5.4f);
        if (f.y > Head.y + U(0.6f)) {
          f.fall = false;
          f.y += (Head.y + U(0.6f) - f.y) * Math.Min(1, K.dtNow * 11);
        }
        if (Now - t0 > 1.2) P.eyes = "half";
        yield return null;
      }
      SayX("weights.feather");
      yield return 1.9f;
      if (!OnSurf) yield break;
      P.mouth = "o";
      P.q = -0.2f;
      Gust(4, d);
      f.fall = true;
      f.vy = -190 * s;
      f.vx = d * 120 * s;
      f.glide = 0;
      f.grav = 260;
      yield return 0.35f;
      P.mouth = null;
      f.glide = 60;
      yield return 0.7f;
      // out from under it
      P.eyes = "strain";
      yield return For(0.7, delegate(float k) {
        P.q = -0.2f + 0.12f * k;
        P.bx = 0.25f * Sin2(k * 44);
        t.y = Head.y + U(5.4f);
      });
      P.bx = 0;
      t.Throw(-d * 40 * s, -150 * s, 0);
      q.v += 8;
      P.splay = 0;
      P.q = 0;
      P.loaf = 0;
      P.sweat = false;
      P.eyes = null;
      P.a0 = P.a1 = 0;
      yield return 0.6f;
      yield return Shake();
      P.eyes = "half";
      yield return 0.8f;
      P.eyes = null;
      if (!OnSurf || t.gone) yield break;
      yield return Beside(t.x, 22, "walk", 0);
      if (!OnSurf || t.gone) yield break;
      yield return Pack(t);
      if (!OnSurf || f.gone) yield break;
      // that was the wrong weight for him. This one here
      yield return Beside(f.x, 9, "walk", 0);
      if (!OnSurf || f.gone) yield break;
      P.ly = 0.8f;
      yield return 0.7f;
      P.ly = 0;
      P.eyes = "sly";
      LookCursor(false);
      yield return 0.7f;
      P.lx = P.ly = 0;
      P.eyes = null;
      yield return Touch(f);
      if (P.h1 == null) yield break;
      P.turn = 14;
      P.lean = 0;
      P.ly = 0;
      P.eyes = "strain";
      P.sweat = true;
      hold[1].ang = -20;
      yield return For(1.9, delegate(float k) {
        float e = Ease(k);
        P.hip = 1.5f + 1.5f * e;
        P.a1 = 0.2f + 2.2f * e;
        P.f1 = 3 - 3 * e;
        P.bx = 0.22f * Sin2(k * 120);
        P.a0 = -0.6f * e;
      });
      P.bx = 0;
      yield return For(0.7, delegate(float k) { P.bx = 0.15f * Sin2(k * 45); });
      P.bx = 0;
      P.sweat = false;
      P.eyes = "star";
      q.v += 6;
      yield return Hooray(2);
      if (!OnSurf) yield break;
      P.a1 = 1.2f;
      P.f1 = 1.6f;
      hold[1].ang = 0;
      P.eyes = "happy";
      yield return 0.9f;
      P.eyes = null;
      yield return Stow(1);
    } else if (way == 1) {
      // the outer one first
      List<Thing> discs = new List<Thing>();
      P.eyes = "happy";
      yield return 0.7f;
      P.eyes = "strain";
      yield return For(0.7, delegate(float k) {
        P.a1 = 2.4f - 1.0f * k;
        P.lean = 7 * k;
      });
      P.eyes = "big";
      P.lx = d;
      Action<int, int> off = delegate(int side, int j) {
        V e = t.At(0, -6.6f, side * (12.4f + j * 2.5f));
        Thing pl = Air("plate", e.x, e.y + U(5.6f), 2);
        pl.q.n = j;
        pl.dir = 1;
        pl.Facing(14);
        pl.grow = 1;
        pl.Throw(side * Rnd(55, 95) * s, -20 * s, 0);
        if (side > 0) t.q.c = 2 - j;
        else t.q.d = 2 - j;
        discs.Add(pl);
      };
      int far = d;
      off(far, 1);
      q.v += 3;
      bend.v = 60;
      yield return 0.4f;
      off(far, 0);
      q.v += 3;
      yield return 0.12f;
      P.lx = -d;
      t0 = Now;
      while (Now - t0 < 0.42) {
        float k = Ease((float)(Now - t0) / 0.4f);
        P.a1 = 1.4f + 1.0f * k;
        P.a0 = 2.4f - 2.4f * k;
        P.lean = 7 - 25 * k;
        P.hip = 2.8f - 0.7f * k;
        yield return null;
      }
      P.eyes = "big";
      yield return 0.12f;
      off(-far, 1);
      yield return 0.12f;
      off(-far, 0);
      q.v += 9;
      bend.v = -120;
      P.eyes = "swirl";
      P.hip = 3;
      P.lean = 0;
      t0 = Now;
      while (Now - t0 < 1.1) {
        float k = (float)((Now - t0) / 1.1), a = 1080 * (k * (2 - k));
        P.turn = a;
        yaw.Snap(a * dir);
        P.a0 = P.a1 = 1.2f;
        yield return null;
      }
      P.turn = 0;
      yaw.Snap(0);
      if (!OnSurf) yield break;
      yield return Dizzy(1.4);
      if (!OnSurf) yield break;
      // it has become so light
      P.turn = 0;
      P.a0 = P.a1 = 0.6f;
      P.ly = 0.6f;
      P.lx = -0.7f;
      yield return 0.6f;
      P.lx = 0.7f;
      yield return 0.6f;
      P.ly = 0;
      P.lx = 0;
      yield return LookTwice(K.cur.X, K.cur.Y);
      P.lx = P.ly = 0;
      P.eyes = "happy";
      P.sweat = false;
      for (int i = 0; i < 5; i++) {
        P.a0 = P.a1 = 2.4f;
        q.v += 4;
        yield return 0.24f;
        P.a0 = P.a1 = 0.8f;
        q.v -= 2;
        yield return 0.2f;
      }
      P.a0 = P.a1 = 2.4f;
      q.v += 6;
      yield return 0.5f;
      SayX("weights.easy");
      P.turn = 0;
      yield return 1.9f;
      if (!OnSurf) yield break;
      // one paw will do. And round it goes
      held = false;
      one = true;
      P.a0 = -0.4f;
      P.a1 = 1.9f;
      P.eyes = "happy";
      float sp = 0;
      t0 = Now;
      while (Now - t0 < 2.6) {
        float e = (float)(Now - t0);
        sp += ((e < 1.9f ? 620 : 0) - sp) * Math.Min(1, K.dtNow * 4);
        t.tilt += sp * K.dtNow;
        P.a1 = 1.9f + 0.2f * Sin2(e * 9);
        P.q = 0.03f * Sin2(e * 14);
        yield return null;
      }
      t.tilt = (float)Math.Round(t.tilt / 180) * 180;
      if (!OnSurf) yield break;
      P.eyes = "wink";
      yield return 0.8f;
      P.eyes = null;
      P.hip = 2;
      P.a1 = -0.6f;
      yield return 0.35f;
      one = false;
      t.tilt = 0;
      t.Throw(d * 20 * s, 0, 0);
      P.hip = 3;
      P.a0 = P.a1 = 0;
      yield return Dusting();
      if (!OnSurf || t.gone) yield break;
      // and all of it back into the suitcase
      foreach (Thing pl in discs) if (!pl.rest) { pl.vx = 0; }
      yield return Beside(t.x, 22, "walk", 0);
      if (!OnSurf || t.gone) yield break;
      float cx = t.x;
      yield return Encase(t);
      Thing c0 = cased;
      c0.q.a = 1;
      yield return 0.4f;
      discs.Sort(delegate(Thing a, Thing b) { return Math.Abs(a.x - cx).CompareTo(Math.Abs(b.x - cx)); });
      yield return InHops(discs, c0);
      if (!OnSurf || c0.gone) yield break;
      c0.q.a = 0;
      yield return 0.3f;
      yield return Beside(c0.x, 11, "walk", 1.5f);
      if (!OnSurf) yield break;
      yield return Grab(c0);
      yield return Stow(1);
    } else if (way == 2) {
      P.eyes = "strain";
      yield return For(1.0, delegate(float k) { P.bx = 0.25f * Sin2(k * 80); });
      P.bx = 0;
      P.eyes = "big";
      yield return 0.5f;
      P.eyes = "star";
      yield return For(1.4, delegate(float k) { P.bx = 0.12f * Sin2(k * 60); });
      P.bx = 0;
      held = false;
      t.tilt = 0;
      bool hit = false;
      t.onHit = delegate(Thing z) {
        if (hit) return;
        hit = true;
        bend.v = 160;
        Quake(z.x, fl, 1.7f);
      };
      t.Throw(0, 0, 0);
      P.a0 = P.a1 = 1.8f;
      t0 = Now;
      while (!hit && Now - t0 < 1.2) yield return null;
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      P.a0 = P.a1 = 0;
      P.sweat = false;
      P.eyes = "big";
      yield return 0.9f;
      P.eyes = "happy";
      P.turn = 0;
      yield return Hooray(3);
      if (!OnSurf) yield break;
      SayX("weights.did");
      P.eyes = "happy";
      yield return Flex(4);
      if (!OnSurf || t.gone) yield break;
      // and there is a cup for it. He had it with him all the time
      yield return Go(t.x + d * 22 * u, "walk");
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 24;
      yield return Fetch(1, "cup0");
      P.eyes = "star";
      yield return 0.9f;
      yield return Polish(4);
      P.eyes = "happy";
      P.turn = 10;
      P.a1 = 2.4f;
      P.f1 = 0;
      q.v += 6;
      yield return 0.6f;
      for (int i = 0; i < 3; i++) {
        P.lean = i % 2 == 0 ? 6 : -6;
        LookAt(X + (i % 2 == 0 ? 1 : -1) * 200 * s, Y - 60 * s, false);
        yield return 0.55f;
      }
      P.lean = 0;
      P.lx = P.ly = 0;
      V hc = Hand(1);
      K.At(this, delegate { K.Spark(hc.x, hc.y - 3 * u, 7, Color.White); });
      yield return 0.5f;
      P.a1 = 0.6f;
      P.f1 = 1.6f;
      P.lean = 14;
      P.eyes = "closed";
      yield return 1.0f;
      P.lean = 0;
      P.eyes = null;
      yield return 0.3f;
      yield return Stow(1);
      if (!OnSurf || t.gone) yield break;
      dir = -d;
      yield return 0.3f;
      yield return Pack(t);
    } else {
      // he makes it look very hard
      P.hip = 1.8f;
      P.a0 = P.a1 = -1.1f;
      yield return 0.4f;
      if (!OnSurf) yield break;
      held = true;
      P.eyes = "strain";
      P.sweat = true;
      yield return For(1.6, delegate(float k) {
        P.bx = 0.3f * Sin2(k * 100);
        P.hip = 1.8f + 0.5f * Math.Abs(Sin2(k * 7));
      });
      P.bx = 0;
      P.sweat = false;
      P.hip = 3;
      P.a0 = P.a1 = 2.4f;
      q.v += 6;
      yield return 0.7f;
      P.eyes = "wink";
      yield return 1.0f;
      P.eyes = "happy";
      for (int i = 0; i < 4; i++) {
        P.a0 = P.a1 = 1.3f;
        yield return 0.2f;
        P.a0 = P.a1 = 2.4f;
        q.v += 3;
        yield return 0.22f;
      }
      SayX("weights.easy");
      yield return 1.8f;
      if (!OnSurf) yield break;
      // it would like to go up. He would not, but he is still holding on
      act.prio = 2;
      Lift();
      float y0 = Y, vy = 0, x9 = X;
      P.eyes = "happy";
      t0 = Now;
      bool seen = false, told = false;
      while (Y > y0 - 40 * u && Now - t0 < 7) {
        float e = (float)(Now - t0);
        vy += (15 * u - vy) * Math.Min(1, K.dtNow * 1.2f);
        Y -= vy * K.dtNow;
        X = Cl(x9 + 5 * u * Sin2(e * 1.1), mon.Min, mon.Max);
        P.bx = 0;
        P.a0 = P.a1 = 2.4f;
        P.lean = 5 * Sin2(e * 2.6);
        if (!seen && Y < y0 - 9 * u) {
          seen = true;
          P.eyes = "big";
          q.v += 4;
        }
        if (seen) {
          flail = 0.4f;
          P.ly = 1;
        }
        if (!told && Y < y0 - 18 * u) {
          told = true;
          SayX("weights.up");
        }
        yield return null;
      }
      P.ly = 0;
      for (int i = 0; i < 4; i++) {
        int side = i % 2 == 0 ? 1 : -1, j = i < 2 ? 1 : 0;
        V e = t.At(0, -6.6f, side * (12.4f + j * 2.5f));
        if (side > 0) t.q.c = 2 - j;
        else t.q.d = 2 - j;
        Bits(e.x, e.y, 6, j == 0 ? "#E5484D" : "#FFC93A", "#FFFFFF");
        K.At(this, delegate { K.Spark(e.x, e.y, 5); });
        P.eyes = "big";
        q.v += 3;
        double t2 = Now;
        float fallv = 0;
        while (Now - t2 < (i < 2 ? 0.8 : 0.34)) {
          fallv += (i + 1) * 60 * u * K.dtNow;
          Y += Math.Min(fallv, (i < 2 ? 4 : 14) * u) * K.dtNow;
          flail = 0.8f;
          P.lean = side * 9 * dir;
          P.lx = side * 0.9f;
          yield return null;
        }
      }
      P.lx = 0;
      // nothing holds him any more. He notices it now
      P.lean = 0;
      P.eyes = "half";
      yield return 0.5f;
      held = false;
      t.Throw(d * 50 * s, -60 * s, 260);
      act.prio = 1;
      Drop0(0, 0);
      P.a0 = P.a1 = 2;
      flail = 1;
      P.eyes = "big";
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      P.a0 = P.a1 = 0;
      P.sit = 1;
      q.v -= 6;
      P.eyes = "x";
      yield return 1.2f;
      P.eyes = "half";
      P.turn = 0;
      LookCursor(false);
      yield return 1.3f;
      P.lx = P.ly = 0;
      yield return StandUp();
      yield return Shrug();
      if (!OnSurf || t.gone) yield break;
      yield return Beside(t.x, 22, "walk", 0);
      if (!OnSurf || t.gone) yield break;
      yield return 0.3f;
      yield return Pack(t);
    }
    P.eyes = null;
    P.sweat = false;
    P.lx = P.ly = 0;
    P.a0 = P.a1 = 0;
    yield return 0.3f;
  }

  // ================= popcorn =================
  // so high stands the pot
  const float STOVE = 9.0f;
  // the pot goes into the suitcase together with the stove under it, the lid hops in behind them
  IEnumerator PackStove(Thing st, Thing pot, Thing ld) {
    if (!OnSurf || st.gone || pot.gone) yield break;
    yield return Beside(st.x, 19, "walk", 0);
    if (!OnSurf || st.gone || pot.gone) yield break;
    yield return 0.35f;
    st.q.a = 0;
    pot.q.c = 0;
    pot.fall = false;
    float y0 = st.y;
    pot.onTick = delegate(Thing z) {
      z.grow = st.grow;
      z.x = st.x;
      z.y = y0 - U(STOVE) * st.grow;
    };
    yield return Encase(st);
    pot.End();
    stuff.Remove(pot);
    Thing c = cased;
    if (ld != null && !ld.gone) {
      yield return 0.3f;
      c.q.a = 1;
      List<Thing> l = new List<Thing>();
      l.Add(ld);
      yield return InHops(l, c);
      if (!OnSurf || c.gone) yield break;
      c.q.a = 0;
    }
    yield return 0.35f;
    yield return Grab(c);
    yield return Stow(1);
  }
  // along the floor with his mouth open: whatever lies there goes in
  IEnumerator EatUp(Pile p, List<Bit> l) {
    float lo = 1e9f, hi = -1e9f;
    foreach (Bit b in l)
      if (!b.gone) {
        lo = Math.Min(lo, b.x);
        hi = Math.Max(hi, b.x);
      }
    if (lo > hi) yield break;
    int g = Math.Abs(X - lo) < Math.Abs(hi - X) ? 1 : -1;
    yield return Go(g > 0 ? lo - 11 * u : hi + 11 * u, "trot");
    if (!OnSurf) yield break;
    dir = g;
    P.turn = 46;
    P.eyes = "sly";
    yield return 0.5f;
    P.eyes = null;
    Co c0 = new Co();
    c0.Start(Go((g > 0 ? hi : lo) + g * 2 * u, "walk"));
    int n = 0;
    double t0 = Now;
    while (c0.Step(Now) && Now - t0 < 9) {
      P.mouth = Now * 6 % 1 < 0.55 ? "open" : null;
      foreach (Bit b in l)
        if (!b.gone && b.goT <= 0 && (X + g * 8 * u - b.x) * g > 0) {
          V m = OnBody(7, -4);
          p.Fly(b, m.x, m.y, 0.09f, delegate(Bit z) { z.gone = true; });
          if (++n % 3 == 0) Bits(1, "#FFF1C4");
          q.v += 0.8f;
        }
      yield return null;
    }
    P.mouth = null;
    if (!OnSurf) yield break;
    P.eyes = "happy";
    yield return Chew(1.3f);
    P.eyes = null;
  }
  // 0 he sits on the lid, 1 he looks into the pot at the wrong moment, 2 one for the pot, the others for him, and it goes on inside him
  public IEnumerator S_Popcorn() {
    if (!OnSurf) yield break;
    int way = Way(3);
    IntPtr on = winH;
    yield return RoomFor(way == 0 ? 24 : 34, way == 0 ? 74 : 46);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, sx = X + d * 25 * u;
    double t0;
    // something is missing. Oh yes
    LookCursor(false);
    yield return 1.0f;
    P.lx = P.ly = 0;
    yield return Think(1.4f);
    P.eyes = "star";
    q.v += 5;
    yield return 0.5f;
    SayX("corn.idea");
    yield return 1.8f;
    P.eyes = null;
    if (!OnSurf) yield break;
    dir = d;
    Thing st = Put("stove", sx, 0);
    st.q.n = 1;
    yield return Unpack(st);
    if (!OnSurf) yield break;
    float hot = fl - U(STOVE), top = hot - U(8.2f);
    Thing pot = Air("pot", sx, hot, 0);
    pot.landY = hot;
    pot.shadow = 0;
    pot.q.n = 1;
    pot.keep = 0.2f;
    yield return Swell(pot);
    yield return Beside(sx, 16, "walk", 0);
    if (!OnSurf) yield break;
    d = dir;
    Pile p = Heap(sx, 2);
    P.turn = 44;
    yield return 0.2f;
    // the corn, one by one
    for (int i = 0; i < 6; i++) {
      bool mine = way == 2 && i > 0;
      P.a1 = 0.5f;
      P.f1 = 1;
      yield return 0.13f;
      P.a1 = 1.9f;
      P.f1 = mine ? 1 : 3;
      q.v += 1.5f;
      if (i == 5) {
        V h5 = Hand(1);
        Bit b5 = p.Add("kernel", h5.x, h5.y);
        b5.at = delegate {
          V h = Hand(1);
          return new V(h.x, h.y - 1 * u);
        };
        P.a1 = 1.4f;
        P.eyes = "half";
        yield return 0.8f;
        if (!mine) yield return Shrug();
        P.eyes = null;
        P.turn = 44;
        b5.gone = true;
        P.a1 = 1.9f;
        P.f1 = 3;
      }
      V hk = Hand(1);
      Bit b = p.Add("kernel", hk.x, hk.y);
      b.av = 500;
      if (mine) {
        V m = OnBody(6, -4.6f);
        P.mouth = "open";
        p.Fly(b, m.x, m.y, 0.3f, delegate(Bit z) { z.gone = true; });
        yield return 0.32f;
        yield return Chew(0.35f);
      } else
        p.Fly(b, sx + Rnd(-2, 2) * u, top + 2 * u, 0.42f, delegate(Bit z) { z.gone = true; });
      yield return 0.14f;
    }
    P.a1 = P.f1 = 0;
    if (way == 2) {
      P.eyes = "sly";
      LookCursor(false);
      yield return 0.8f;
      P.lx = P.ly = 0;
      P.eyes = null;
    }
    yield return 0.3f;
    if (!OnSurf) yield break;
    Spring lid = new Spring(0);
    float boil = 0;
    bool lidOn = false;
    pot.onTick = delegate(Thing z) {
      z.q.c = boil;
      if (!lidOn) return;
      z.q.a = lid.To(0, 4.2f, 0.25f, K.dtNow);
      if (lid.x < 0) {
        lid.x = 0;
        lid.v = Math.Abs(lid.v) * 0.3f;
        z.q.a = 0;
      }
      z.q.b = Math.Min(14, z.q.a * 2.4f) * (((int)(Now * 3)) % 2 == 0 ? 1 : -1);
    };
    yield return Fetch(1, "lid");
    P.a1 = 1.9f;
    P.f1 = 3;
    P.lean = 5;
    yield return 0.3f;
    Empty(1);
    pot.q.n = 0;
    lidOn = true;
    lid.x = 1.5f;
    P.a1 = 0.2f;
    P.lean = 0;
    yield return 0.35f;
    P.f1 = 3;
    P.a1 = 0.1f;
    P.hip = 2.4f;
    yield return 0.2f;
    st.q.a = 1;
    q.v -= 2;
    P.eyes = "happy";
    yield return 0.5f;
    P.hip = 3;
    P.a1 = P.f1 = 0;
    P.eyes = null;
    // and now: nothing. He waits, he listens at the pot
    yield return Await(sx, top, 3.4f);
    if (!OnSurf) yield break;
    SayX("corn.wait");
    yield return 1.7f;
    P.turn = 44;
    yield return Listen(1.7f);
    if (!OnSurf) yield break;
    P.turn = 30;
    t0 = Now;
    while (Now - t0 < 0.9) {
      boil = 0.3f * (float)(Now - t0);
      yield return null;
    }
    Action<float> pop = delegate(float v) {
      lid.v = v;
      K.At(this, delegate {
        PFx f = K.Fx("dust", sx + Rnd(-4, 4) * u, top);
        f.vy = -60 * s;
        f.vx = Rnd(-30, 30) * s;
        f.drag = 3;
        f.life = 0.4f;
      });
    };
    pop(70);
    P.eyes = "big";
    q.v += 6;
    P.turn = 44;
    yield return 0.9f;
    P.eyes = "star";
    yield return 0.5f;
    if (way != 2) {
      // they come faster and faster, and he dances to it
      float gap = 0.62f;
      int sd = 1;
      for (int i = 0; i < 13; i++) {
        pop(55 + 5 * i);
        boil = 0.25f + 0.04f * i;
        sd = -sd;
        P.eyes = "happy";
        P.turn = 14 + sd * 16;
        P.a0 = sd > 0 ? 2.0f : 0.3f;
        P.a1 = sd > 0 ? 0.3f : 2.0f;
        P.lean = sd * 8;
        P.hip = 2.1f;
        q.v -= 2;
        double t1 = Now;
        bool up = false;
        while (Now - t1 < gap) {
          if (!up && Now - t1 > gap * 0.4f) {
            up = true;
            P.hip = 3;
            q.v += 3;
            if (i % 4 == 3) Hop(7);
          }
          yield return null;
        }
        while (surf == "air") yield return null;
        if (!OnSurf) yield break;
        gap = Math.Max(0.25f, gap * 0.92f);
      }
      P.a0 = P.a1 = 0;
      P.lean = 0;
      P.hip = 3;
      P.turn = 44;
      P.eyes = null;
      yield return Beside(sx, 16, "walk", 0);
      if (!OnSurf) yield break;
    }
    if (way == 0) {
      for (int i = 0; i < 3; i++) {
        pop(80 + 25 * i);
        boil = 0.8f + 0.25f * i;
        yield return 0.2f - 0.03f * i;
      }
      P.eyes = "big";
      if (!OnSurf) yield break;
      P.a1 = 2.2f;
      P.f1 = 3;
      P.lean = 7;
      lid.Snap(0);
      yield return 0.4f;
      for (int i = 0; i < 4; i++) {
        pop(70 + 12 * i);
        P.a1 = 2.4f;
        P.eyes = i < 2 ? "big" : "strain";
        yield return 0.13f;
        P.a1 = 1.9f;
        lid.Snap(0);
        yield return 0.2f;
      }
      // sits on it. That will keep it shut
      P.eyes = "strain";
      yield return Windup(0.6f);
      if (!OnSurf) yield break;
      act.prio = 2;
      Lift();
      yield return Sky(sx, top - U(2.2f), 5, null);
      lid.Snap(0);
      lid.v = 0;
      q.v -= 6;
      P.turn = 16;
      P.a0 = P.a1 = 0.4f;
      t0 = Now;
      while (Now - t0 < 2.7) {
        float k = (float)((Now - t0) / 2.7);
        boil = 1 + 0.9f * k;
        X = sx + 0.5f * u * k * Sin2(Now * 70);
        P.tuck = 0.9f;
        P.eyes = k < 0.5f ? "sly" : k < 0.8f ? "big" : "strain";
        P.ly = k > 0.45f ? 0.8f : 0;
        P.q = 0.03f * Sin2(Now * 55);
        lid.Snap(0.4f * k * Math.Abs(Sin2(Now * 40)));
        yield return null;
      }
      P.ly = 0;
      // it will not
      pot.q.n = 1;
      lidOn = false;
      boil = 1.6f;
      Thing ld = Air("lid", sx, top - U(1), 0);
      ld.shadow = 0;
      float hx = sx + d * 30 * u;
      List<Bit> corn = new List<Bit>();
      int[] rows = { 11, 10, 8, 6 };
      int n = 0;
      for (int r = 0; r < rows.Length; r++)
        for (int i = 0; i < rows[r]; i++) {
          Bit b = p.Add("corn", sx + Rnd(-3, 3) * u, top);
          b.wait = 0.055f * n;
          b.av = Rnd(-700, 700);
          float T = Rnd(1.15f, 1.5f);
          b.z = Rnd(-3, 3);
          p.Fly(b, hx + ((i - (rows[r] - 1) / 2f) * 2.5f + Rnd(-0.4f, 0.4f)) * u, fl - r * 1.95f * u, T, null);
          corn.Add(b);
          n++;
        }
      P.eyes = "happy";
      q.v += 10;
      Poof(sx, top, 8);
      float hi = 0, hv = 95 * u, y0 = Y;
      t0 = Now;
      while (Now - t0 < 0.055 * n + 0.15) {
        float e = (float)(Now - t0), dt = K.dtNow, goal = 27 * u + 2.5f * u * Sin2(e * 9);
        hv += ((goal - hi) * 60 - hv * 7) * dt;
        hi += hv * dt;
        Y = y0 - hi;
        X = sx + 1.6f * u * Sin2(e * 7);
        P.lean = 9 * Sin2(e * 7 + 1);
        P.a0 = P.a1 = 1.8f;
        P.tuck = 0.3f;
        P.eyes = e < 0.35f ? "big" : "happy";
        ld.x = X;
        ld.y = Y + U(0.6f);
        ld.tilt = P.lean * d;
        yield return null;
      }
      boil = 0;
      st.q.a = 0;
      ld.Throw(-d * 60 * s, -80 * s, 200);
      ld.shadow = -1;
      P.eyes = "big";
      yield return Sky(hx, fl, 5, delegate(float k) {
        flail = 0.8f;
        P.a0 = P.a1 = 2;
      });
      if (!Down1(on, 6)) yield break;
      act.prio = 1;
      P.turn = 0;
      P.a0 = P.a1 = 0;
      foreach (Bit b in corn)
        if (Math.Abs(b.x - X) < 6 * u) {
          b.y -= 1.5f * u;
          p.Fly(b, b.x, b.gy, 0.3f, null);
        }
      yield return 1.0f;
      P.lx = -1;
      yield return 0.5f;
      P.lx = 1;
      yield return 0.5f;
      P.lx = 0;
      P.ly = 0.7f;
      yield return 0.6f;
      P.ly = 0;
      P.eyes = "star";
      yield return 0.6f;
      if (!OnSurf) yield break;
      // well, somebody has to. First one, then another one, then all of it
      corn.Sort(delegate(Bit a, Bit b) { return a.gy.CompareTo(b.gy); });
      for (int i = 0; i < corn.Count; i++) {
        Bit b = corn[i];
        V m = OnBody(0, -5);
        P.eyes = "happy";
        if (i < 3) {
          P.mouth = "open";
          HandTo(1, -5);
          yield return 0.12f;
        }
        p.Fly(b, m.x, m.y, 0.16f, delegate(Bit z) { z.gone = true; });
        if (i % 3 == 0) Bits(1, "#FFF1C4");
        if (!OnSurf) yield break;
        if (i < 3) {
          yield return 0.18f;
          P.on1 = P.front = false;
          yield return Chew(0.7f);
          P.eyes = i == 1 ? null : "happy";
          yield return i == 2 ? 0.7f : 0.3f;
          continue;
        }
        P.mouth = "chew";
        P.q = (i % 2 == 0 ? 0.05f : -0.05f) - 0.0035f * i;
        yield return i < 9 ? 0.2f : 0.08f;
      }
      P.mouth = null;
      P.q = -0.13f;
      P.eyes = "half";
      yield return 0.9f;
      yield return Gulp();
      P.q = -0.12f;
      P.sit = 1;
      P.eyes = "closed";
      yield return For(1.6, delegate(float k) {
        HandTo(4.2f, 0.2f + 0.8f * Sin2(k * 26));
        P.q = -0.12f;
      });
      P.on1 = P.front = false;
      P.mouth = "o";
      q.v += 8;
      V o = OnBody(3, -5);
      Bit last = p.Add("corn", o.x, o.y);
      p.Kick(last, d * 60 * s, -190 * s, 500);
      yield return 0.3f;
      P.mouth = null;
      P.eyes = "big";
      yield return 0.9f;
      P.eyes = "happy";
      P.blush = true;
      SayX("corn.full");
      yield return 2.0f;
      P.blush = false;
      P.eyes = null;
      P.q = 0;
      yield return StandUp();
      if (!OnSurf) yield break;
      // that one as well
      if (!last.gone) {
        yield return Beside(last.x, 8, "walk", 0);
        if (!OnSurf) yield break;
        yield return GrabBit(p, last, 0, 0.5f);
        HandTo(3.2f, -5);
        yield return 0.25f;
        last.gone = true;
        P.on1 = P.front = false;
        P.eyes = "happy";
        yield return Chew(0.9f);
        P.eyes = null;
        if (!OnSurf) yield break;
      }
      yield return PackStove(st, pot, ld);
    } else if (way == 1) {
      for (int i = 0; i < 3; i++) {
        pop(70 + 15 * i);
        boil = 0.7f + 0.2f * i;
        yield return 0.28f;
      }
      P.eyes = "happy";
      P.a1 = 2;
      P.f1 = 3;
      P.lean = 6;
      yield return 0.3f;
      if (!OnSurf) yield break;
      lidOn = false;
      pot.q.n = 1;
      Take(1, "lid");
      P.a1 = 2.3f;
      P.f1 = 0.6f;
      q.v += 2;
      yield return 0.2f;
      P.lean = 16;
      P.ly = 0.8f;
      P.hip = 3;
      P.eyes = "big";
      boil = 0;
      yield return 1.5f;
      // suddenly it is very quiet in there
      Pile on2 = Heap(X, 12);
      List<Bit> corn = new List<Bit>();
      boil = 1.5f;
      float[] ox = { -5.5f, -2.5f, 0.5f, 3.4f, 6 };
      for (int i = 0; i < 24; i++) {
        float ax = ox[i % 5] + Rnd(-0.9f, 0.9f), ay = -0.4f - (i / 5) * 2.1f + Rnd(-0.6f, 0.6f);
        if (i / 5 == 3 && Math.Abs(ax) > 1.6f && Math.Abs(ax) < 4.4f) ay += 1.4f;
        Bit b = on2.Add("corn", sx + Rnd(-3, 3) * u, top);
        b.wait = 0.012f * i;
        b.av = 900;
        float ax1 = ax, ay1 = ay;
        b.at = delegate { return L(ax1, ay1 + 1.1f); };
        on2.Fly(b, X, Y, 0.2f, null);
        corn.Add(b);
      }
      Poof(sx, top, 9);
      yield return 0.2f;
      q.v -= 6;
      VX = -d * 120 * s;
      P.lean = -9;
      Thing ld = Toss(1, -d * 70 * s, -210 * s, -d * 420, 2);
      P.a1 = 1.6f;
      P.a0 = 1.6f;
      P.eyes = "closed";
      yield return 0.9f;
      if (!OnSurf) yield break;
      boil = 0;
      st.q.a = 0;
      P.lean = 0;
      P.f1 = 0;
      P.a0 = P.a1 = 0.4f;
      P.turn = 6;
      P.ly = 0;
      yield return 0.6f;
      P.eyes = "big";
      yield return 1.3f;
      P.lx = -0.8f;
      yield return 0.5f;
      P.lx = 0.8f;
      yield return 0.5f;
      P.lx = 0;
      P.a0 = P.a1 = 0;
      if (!OnSurf) yield break;
      // it does taste good
      for (int i = 0; i < 3; i++) {
        HandTo(1 + i, -5);
        yield return 0.3f;
        corn[2 + 5 * (i + 1)].gone = true;
        Bits(2, "#FFF1C4");
        P.on1 = P.front = false;
        yield return Chew(0.7f);
        P.eyes = "happy";
        yield return 0.25f;
      }
      SayX("corn.face");
      yield return 2.0f;
      P.eyes = "closed";
      double t1 = Now;
      bool off = false;
      while (Now - t1 < 0.95) {
        float k = (float)((Now - t1) / 0.95);
        P.turn = 30 * Sin2(k * 50) * (1 - k * 0.5f);
        P.q = 0.06f * Sin2(k * 60);
        if (!off && k > 0.2f) {
          off = true;
          foreach (Bit b in corn) if (!b.gone) on2.Kick(b, Rnd(-150, 150) * s, -Rnd(60, 330) * s, Rnd(-600, 600));
        }
        yield return null;
      }
      P.turn = 14;
      P.q = 0;
      P.eyes = null;
      yield return 1.1f;
      if (!OnSurf) yield break;
      // the floor is clean, so it still counts
      P.ly = 0.8f;
      P.lx = -0.8f;
      yield return 0.5f;
      P.lx = 0.8f;
      yield return 0.5f;
      P.lx = P.ly = 0;
      yield return EatUp(on2, corn);
      if (!OnSurf) yield break;
      yield return Belly(1.2f);
      if (!OnSurf) yield break;
      yield return PackStove(st, pot, ld);
    } else {
      // he is ready to dance. It was the only one
      P.turn = 14;
      P.a1 = 2.1f;
      P.a0 = 0.3f;
      P.lean = 8;
      P.eyes = "happy";
      boil = 0.15f;
      yield return 1.5f;
      P.eyes = null;
      P.lx = 0.8f * d;
      yield return 0.8f;
      P.eyes = "half";
      P.lx = 0;
      P.a0 = P.a1 = 0;
      P.lean = 0;
      yield return 0.5f;
      if (!OnSurf) yield break;
      P.turn = 60;
      P.lean = 14;
      yield return 1.2f;
      if (!OnSurf) yield break;
      pop(130);
      Bit b = p.Add("corn", sx, top);
      b.av = 600;
      b.at = delegate { return OnBody(5, -4.2f); };
      p.Fly(b, X, Y, 0.95f, delegate(Bit z) { z.gone = true; });
      P.lean = -3;
      P.eyes = "big";
      P.ly = -0.9f;
      yield return 0.6f;
      P.mouth = "open";
      P.turn = 30;
      yield return 0.33f;
      q.v -= 4;
      P.ly = 0;
      Bits(3, "#FFF1C4");
      P.eyes = "happy";
      yield return Chew(1.3f);
      yield return Gulp();
      P.eyes = null;
      dir = d;
      P.turn = 44;
      yield return Await(sx, top, 2.4f);
      if (!OnSurf) yield break;
      SayX("corn.one");
      yield return 1.8f;
      yield return Shrug();
      if (!OnSurf) yield break;
      st.q.a = 0;
      boil = 0;
      P.turn = 10;
      yield return Stand(1.2);
      if (!OnSurf) yield break;
      // and then the ones he has eaten make up their minds
      P.ly = 0.8f;
      q.v += 5;
      P.eyes = "big";
      yield return 0.9f;
      P.ly = 0;
      float[] hop = { 5, 9, 14, 8, 16, 7 };
      for (int i = 0; i < hop.Length; i++) {
        if (!OnSurf) yield break;
        q.v += 6 + i;
        P.eyes = i < 2 ? "big" : "strain";
        P.a0 = P.a1 = 1.6f;
        P.lean = i % 2 == 0 ? 6 : -6;
        Hop(hop[i]);
        while (surf == "air") yield return null;
        P.a0 = P.a1 = 0.3f;
        P.lean = 0;
        yield return i == 0 ? 1.0f : i == 1 ? 0.5f : 0.16f;
      }
      HandsTo(0, -2.6f, 5);
      P.eyes = "big";
      yield return 1.0f;
      P.eyes = "closed";
      P.mouth = "o";
      q.v += 9;
      List<Bit> out3 = new List<Bit>();
      for (int i = 0; i < 5; i++) {
        V m = OnBody(4, -5);
        Bit c = p.Add("corn", m.x, m.y);
        p.Kick(c, d * Rnd(40, 130) * s * (sx > X == d > 0 ? -1 : 1), -Rnd(130, 240) * s, 500);
        out3.Add(c);
        yield return 0.09f;
      }
      yield return 0.3f;
      P.mouth = null;
      P.on0 = P.on1 = P.front = false;
      P.eyes = "big";
      yield return 0.8f;
      P.eyes = "happy";
      P.blush = true;
      SayX("corn.burp");
      yield return 2.0f;
      P.blush = false;
      P.eyes = null;
      if (!OnSurf) yield break;
      yield return EatUp(p, out3);
      if (!OnSurf) yield break;
      yield return PackStove(st, pot, null);
      if (!OnSurf) yield break;
      yield return 0.6f;
      q.v += 7;
      P.eyes = "big";
      Hop(6);
      while (surf == "air") yield return null;
      yield return 0.8f;
      P.eyes = "half";
      HandTo(4.2f, 0.4f);
      yield return 1.0f;
      P.on1 = P.front = false;
    }
    P.eyes = null;
    P.a0 = P.a1 = P.f1 = 0;
    P.lean = 0;
    yield return 0.2f;
  }

  // ================= the big magnet =================
  // it is its own broom: he picks it up, and everything made of iron jumps onto it once more. Then the whole lump goes behind his back
  IEnumerator MagnetHome(Thing mg, Pile p, List<Bit> got, Func<V> tip) {
    if (!OnSurf || mg.gone) yield break;
    yield return Beside(mg.x, 11, Math.Abs(mg.x - X) > 70 * u ? "trot" : "walk", 0);
    if (!OnSurf || mg.gone) yield break;
    yield return 0.3f;
    yield return Grab(mg);
    P.a1 = 1.7f;
    P.f1 = 1.4f;
    P.eyes = null;
    yield return 0.6f;
    float x0 = X;
    got.Sort(delegate(Bit a, Bit b) { return Math.Abs(a.x - x0).CompareTo(Math.Abs(b.x - x0)); });
    int n = 0;
    foreach (Bit b in got) {
      if (b.gone) continue;
      float a = n * 2.4f, r = 1.2f + 1.35f * (float)Math.Sqrt(n), ox = r * Cos2(a) * 1.2f, oy = r * Sin2(a);
      Bit b1 = b;
      b1.at = delegate {
        V t = tip();
        return new V(t.x + ox * u, t.y + (oy + 1) * u + U(b1.p.h / 2));
      };
      b1.av = Rnd(-900, 900);
      p.Fly(b1, X, Y, 0.34f, delegate(Bit z) {
        q.v -= 2;
        VX = -dir * 14 * s;
        K.At(this, delegate { K.Spark(z.x, z.y - 2 * u, 2); });
      });
      n++;
      if (!OnSurf) yield break;
      yield return n < 6 ? 0.22f : 0.1f;
    }
    yield return 0.6f;
    if (!OnSurf) yield break;
    P.turn = 30;
    P.eyes = "strain";
    P.hip = n > 6 ? 1.8f : 2.4f;
    P.lean = n > 6 ? -13 : -6;
    yield return For(n > 6 ? 1.6 : 0.8, delegate(float k) {
      P.bx = (n > 6 ? 0.25f : 0.1f) * Sin2(k * 60);
      P.a1 = 1.7f + 0.1f * Sin2(k * 14);
    });
    P.bx = 0;
    P.hip = 3;
    P.lean = 0;
    P.turn = 128;
    P.a1 = 0.2f;
    P.f1 = -1.6f;
    yield return 0.24f;
    Empty(1);
    foreach (Bit b in got) b.gone = true;
    q.v -= n > 6 ? 7 : 3;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    yield return 0.16f;
    P.turn = 16;
    P.eyes = null;
    yield return 0.5f;
    yield return Dusting();
  }
  // 0 a knight in a minute, 1 the frame of the screen is made of steel, 2 much too much of everything
  public IEnumerator S_Magnet() {
    if (!OnSurf) yield break;
    int way = Way(3);
    if (way == 1 && (surf != "ground" || !WallSide(1) && !WallSide(-1))) way = 0;
    yield return RoomFor(34, 34);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y;
    double t0;
    // look what he has got
    yield return Stand(0.9);
    if (!OnSurf) yield break;
    dir = d;
    yield return Fetch(1, "magnet");
    P.eyes = "star";
    P.a1 = 1.4f;
    P.f1 = 2;
    yield return 1.0f;
    P.eyes = null;
    P.ly = 0.3f;
    for (int i = 0; i < 3; i++) {
      hold[1].ang = 16;
      yield return 0.12f;
      hold[1].ang = -16;
      yield return 0.12f;
    }
    hold[1].ang = 0;
    P.ly = 0;
    yield return 0.4f;
    if (!OnSurf) yield break;
    Pile p = Heap(X, 12);
    Func<V> tip = delegate {
      V h = Hand(1);
      return new V(h.x, h.y - U(11));
    };
    List<Bit> got = new List<Bit>();
    // first a small one: a nut, over there on the floor
    P.turn = 40;
    P.a0 = 0.2f;
    P.f0 = -1.6f;
    yield return 0.3f;
    P.a0 = 1.2f;
    P.f0 = 1.6f;
    V h0 = Hand(0);
    Bit nut = p.Add("nut", h0.x, h0.y);
    nut.av = d * 500;
    p.Fly(nut, X + d * 27 * u, fl, 0.55f, null);
    q.v += 2;
    yield return 0.25f;
    P.a0 = P.f0 = 0;
    yield return 0.8f;
    if (!OnSurf) yield break;
    P.turn = 46;
    P.a1 = 1.0f;
    P.f1 = 3;
    P.hip = 2.6f;
    P.lean = 8;
    P.eyes = "half";
    t0 = Now;
    float nx = nut.x;
    while (Now - t0 < 1.5) {
      float e = (float)(Now - t0);
      if (e > 0.6f) {
        nut.x = nx - d * 1.6f * u * (e - 0.6f) + 0.5f * u * Sin2(e * 60) * (e - 0.5f);
        nut.tilt = 16 * Sin2(e * 47) * (e - 0.6f);
        P.eyes = "big";
      }
      yield return null;
    }
    nut.at = delegate {
      V q0 = tip();
      return new V(q0.x - d * 2 * u, q0.y + U(3));
    };
    nut.av = 700;
    p.Fly(nut, X, Y, 0.26f, null);
    got.Add(nut);
    yield return 0.26f;
    q.v -= 3;
    P.lean = -4;
    P.hip = 3;
    K.At(this, delegate { K.Spark(tip().x, tip().y, 3); });
    yield return 0.7f;
    P.lean = 0;
    P.eyes = "star";
    P.a1 = 1.4f;
    P.f1 = 2;
    SayX("magnet.idea");
    yield return 1.9f;
    P.eyes = null;
    if (!OnSurf) yield break;
    // and what else is there? He holds it up. For a while nothing comes
    P.turn = 14;
    P.a1 = 2.3f;
    P.f1 = 0;
    q.v += 4;
    yield return 0.5f;
    P.lx = 1;
    yield return 0.7f;
    P.lx = -1;
    yield return 0.7f;
    P.lx = 0;
    P.ly = -0.7f;
    yield return 0.8f;
    P.eyes = "half";
    P.ly = 0;
    yield return 0.6f;
    if (!OnSurf) yield break;
    // it comes from far away, and it does not brake
    Bit sp = p.Add("spoon", X - d * 90 * u, fl - 34 * u);
    sp.at = delegate {
      V q0 = tip();
      return new V(q0.x + d * 2.5f * u, q0.y + U(5));
    };
    sp.av = 900;
    p.Fly(sp, X, Y, 0.6f, null);
    got.Add(sp);
    yield return 0.35f;
    P.eyes = "big";
    P.lx = -1;
    yield return 0.25f;
    P.lx = 0;
    q.v -= 3;
    VX = d * 70 * s;
    P.lean = 8;
    K.At(this, delegate { K.Spark(tip().x, tip().y, 4); });
    yield return 0.5f;
    P.lean = 0;
    P.eyes = "star";
    yield return 0.8f;
    if (!OnSurf) yield break;
    if (way == 0) {
      string[] it = { "key", "fork", "tin", "nut" };
      float[] fx = { 1.5f, 3.5f, -4, 0.5f }, fy = { 1, 4, 5, -3 };
      for (int i = 0; i < it.Length; i++) {
        int sd = i % 2 == 0 ? 1 : -1;
        Bit b = p.Add(it[i], X + sd * d * Rnd(80, 110) * u, fl - Rnd(10, 60) * u);
        float ax = fx[i], ay = fy[i];
        b.at = delegate {
          V q0 = tip();
          return new V(q0.x + d * ax * u, q0.y + ay * u);
        };
        b.av = Rnd(-900, 900);
        b.wait = i * 0.5f;
        int sd1 = sd;
        p.Fly(b, X, Y, 0.5f, delegate(Bit z) {
          q.v -= 3;
          VX = -sd1 * d * 60 * s;
          Stars(2);
        });
        got.Add(b);
      }
      P.eyes = "big";
      t0 = Now;
      while (Now - t0 < 2.5) {
        P.lean = 6 * Sin2((Now - t0) * 6);
        P.a1 = 1.9f;
        P.lx = Sin2((Now - t0) * 6.3);
        yield return null;
      }
      P.lean = 0;
      P.lx = 0;
      if (!OnSurf) yield break;
      // a bucket for his head, a lid for his arm
      Thing bk = Air("hat:bucket", X + d * 100 * u, fl - 46 * u, 2);
      bk.walls = false;
      float T = 0.7f;
      bk.Throw((X - bk.x) / T, (Head.y + 1 * u - bk.y) / T - 500 * s * T, -d * 900 / T * 0.8f);
      P.lx = dir;
      yield return T;
      if (!OnSurf) yield break;
      bk.End();
      stuff.Remove(bk);
      K.Wear(this, "bucket", 40);
      Bonk(0.9f);
      VX = -d * 90 * s;
      yield return 0.9f;
      P.eyes = "half";
      yield return 0.6f;
      P.eyes = null;
      Thing sh = Air("shield", X - d * 100 * u, fl - 30 * u, 2);
      sh.walls = false;
      T = 0.6f;
      sh.Throw((X - d * 8 * u - sh.x) / T, (fl - 6 * u - sh.y) / T - 500 * s * T, 0);
      yield return T;
      if (!OnSurf) yield break;
      sh.End();
      stuff.Remove(sh);
      Take(0, "shield");
      P.a0 = 0.9f;
      P.f0 = 2;
      q.v -= 3;
      VX = d * 80 * s;
      P.eyes = "big";
      yield return 0.8f;
      // wait a moment. A helmet, a shield
      P.ly = 0.5f;
      P.lx = -0.7f;
      yield return 0.7f;
      P.lx = 0.7f;
      yield return 0.7f;
      P.lx = P.ly = 0;
      yield return LookTwice(K.cur.X, K.cur.Y);
      P.lx = P.ly = 0;
      P.eyes = null;
      Bit sword = got[3];
      got.Remove(sword);
      foreach (Bit b in got) p.Kick(b, Rnd(-120, 120) * s, -Rnd(60, 200) * s, Rnd(-500, 500));
      sword.gone = true;
      Thing mg = Toss(1, -d * 90 * s, -260 * s, -d * 300, 0);
      q.v += 4;
      yield return 0.45f;
      Take(1, "fork");
      hold[1].ang = 62;
      P.a1 = 1.2f;
      P.f1 = 2;
      P.eyes = "grumpy";
      P.turn = 34;
      P.q = 0.07f;
      yield return 1.0f;
      SayX("magnet.knight");
      yield return 1.9f;
      if (!OnSurf) yield break;
      // against whom? Against everybody. Forward, and back behind the shield
      for (int r = 0; r < 2; r++) {
        for (int i = 0; i < 3; i++) {
          P.f1 = 3;
          P.lean = 13;
          VX = dir * 90 * s;
          q.v += 2;
          yield return 0.16f;
          P.f1 = 1;
          P.lean = -4;
          yield return 0.2f;
        }
        P.lean = -9;
        P.hip = 2;
        P.a0 = 1.6f;
        P.f0 = 2.6f;
        P.eyes = "strain";
        P.turn = 50;
        yield return 0.9f;
        P.a0 = 0.9f;
        P.f0 = 2;
        P.hip = 3;
        P.lean = 0;
        P.eyes = "grumpy";
        if (!OnSurf) yield break;
        if (r == 0) {
          dir = -dir;
          P.turn = 34;
          q.v += 3;
          yield return 0.35f;
        }
      }
      // the last one comes late, and it hits the helmet
      P.eyes = "happy";
      P.a1 = 2.4f;
      hold[1].ang = 0;
      q.v += 5;
      yield return 1.1f;
      Thing tin = Air("tin", X + dir * 1 * u, mon.scr.Top - 8 * u, 2);
      tin.walls = false;
      tin.vy = 300 * s;
      tin.fall = true;
      t0 = Now;
      while (Now - t0 < 3 && tin.y < Head.y - 5 * u) {
        tin.x = X + dir * 1 * u;
        yield return null;
      }
      tin.Throw(dir * 70 * s, -210 * s, 500);
      Bonk(0.9f);
      P.a1 = 1.0f;
      P.q = 0;
      yield return 0.8f;
      if (!OnSurf) yield break;
      yield return Dizzy(1.2);
      if (!OnSurf) yield break;
      // the war is over. The magnet collects everything again
      P.a0 = P.f0 = 0;
      Thing sh2 = Toss(0, -dir * 40 * s, -90 * s, 0, 2), fk = Toss(1, dir * 60 * s, -120 * s, 400, 2);
      P.a1 = P.f1 = 0;
      Thing b2 = null;
      if (costume == "bucket") {
        P.a1 = 2.4f;
        yield return 0.25f;
        costume = "";
        b2 = Air("hat:bucket", Head.x, Head.y, 2);
        b2.Throw(dir * 40 * s, -190 * s, dir * 400);
        P.a1 = 0;
      }
      yield return 1.0f;
      if (!OnSurf || mg == null) yield break;
      Thing[] all = { sh2, fk, b2, tin };
      foreach (Thing z in all)
        if (z != null && !z.gone) {
          Bit b = p.Add(z.n, z.x, z.y);
          b.tilt = z.tilt;
          b.rest = true;
          got.Add(b);
          z.End();
          stuff.Remove(z);
        }
      yield return MagnetHome(mg, p, got, tip);
    } else if (way == 1) {
      int e = WallSide(1) && (!WallSide(-1) || X > (mon.Min + mon.Max) / 2) ? 1 : -1;
      dir = e;
      P.turn = 48;
      P.a1 = 1.1f;
      P.f1 = 3;
      P.eyes = "big";
      P.lean = 7;
      yield return 0.8f;
      float edge = e > 0 ? mon.work.Right : mon.work.Left;
      float v = 0;
      t0 = Now;
      bool told = false;
      freeX = true;
      while (Now - t0 < 12 && OnSurf) {
        float gap = Math.Abs(edge - X) - 18.5f * u;
        if (gap < 1) break;
        float e0 = (float)(Now - t0);
        v = Math.Min(330 * s, v + (30 + 90 * e0) * s * K.dtNow);
        if (e0 < 2) v *= 0.975f;
        if (!told && e0 > 1.2f) {
          told = true;
          SayX("magnet.pull");
        }
        X += e * Math.Min(gap, v * K.dtNow);
        VX = 0;
        goalX = float.NaN;
        P.lean = -20;
        P.hip = 2.1f;
        P.a1 = 1.1f;
        P.f1 = 3;
        P.a0 = 1.2f;
        P.f0 = 2;
        P.eyes = v > 150 * s ? "strain" : "big";
        if (Chance(0.4))
          K.At(this, delegate { K.Puff(X + e * 5 * u, fl, -e, s); });
        yield return null;
      }
      if (!OnSurf) yield break;
      freeX = false;
      Quake(edge - e * 3 * u, fl - 8 * u, 1.1f);
      q.v -= 8;
      Stars(4);
      P.lean = 0;
      P.a0 = P.f0 = 0;
      Empty(1);
      Thing mg = Air("magnet", edge - e * U(0.5f), Y - 6.5f * u, 2);
      mg.py = 0;
      mg.tilt = e * 90;
      mg.x = edge - e * U(11.6f);
      mg.dir = e;
      mg.walls = false;
      foreach (Bit b in got) p.Kick(b, -e * Rnd(40, 90) * s, -90 * s, 300);
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      P.eyes = "x";
      yield return 0.8f;
      P.eyes = null;
      P.a1 = P.f1 = 0;
      yield return 0.5f;
      // it does not come off. Once, twice, and once with everything
      dir = e;
      P.turn = 48;
      for (int i = 0; i < 3; i++) {
        P.on1 = true;
        P.w1 = new PointF(mg.x, mg.y);
        P.hip = 2;
        P.lean = -9 - 5 * i;
        P.eyes = "strain";
        q.v += 2;
        yield return For(0.6, delegate(float k) { P.bx = -0.2f * dir * Math.Abs(Sin2(k * 20)); });
        P.bx = 0;
        P.lean = 0;
        P.hip = 2.7f;
        P.eyes = "half";
        yield return 0.35f;
      }
      P.eyes = "grumpy";
      yield return 0.6f;
      P.lean = -25;
      P.hip = 1.7f;
      P.eyes = "strain";
      yield return For(1.1, delegate(float k) { P.bx = 0.2f * Sin2(k * 60); });
      P.bx = 0;
      P.on1 = false;
      P.lean = 0;
      P.hip = 3;
      if (!OnSurf) yield break;
      P.eyes = "big";
      Leap(-e * 200 * s, -230 * s);
      tumble = true;
      av = -e * 420;
      while (surf == "air") yield return null;
      yield return Recover(0);
      if (!OnSurf) yield break;
      dir = e;
      P.turn = 40;
      P.eyes = "half";
      yield return 0.9f;
      P.turn = 14;
      SayX("magnet.stuck");
      yield return 1.9f;
      P.eyes = null;
      if (!OnSurf || mg.gone) yield break;
      // and then he only touches it
      yield return Go(mg.x - e * 9 * u, "walk");
      if (!OnSurf || mg.gone) yield break;
      dir = e;
      P.turn = 46;
      P.a1 = 1.2f;
      P.f1 = 2;
      P.ly = -0.1f;
      yield return 0.5f;
      P.f1 = 3;
      P.a1 = 1.35f;
      yield return 0.12f;
      P.f1 = 1.6f;
      mg.py = -mg.p.h / 2;
      mg.Throw(-e * 26 * s, -20 * s, 0);
      yield return 0.2f;
      P.a1 = P.f1 = 0;
      P.eyes = "big";
      yield return 1.0f;
      P.eyes = "half";
      LookCursor(false);
      yield return 1.0f;
      P.lx = P.ly = 0;
      yield return Sigh();
      if (!OnSurf) yield break;
      yield return MagnetHome(mg, p, got, tip);
    } else {
      // the floor hums. That is a lot of iron on its way
      t0 = Now;
      int from = X - mon.Min > mon.Max - X ? -1 : 1;
      if (surf == "win") from = -d;
      float x0 = X;
      P.turn = 30;
      while (Now - t0 < 2.2) {
        float k = (float)((Now - t0) / 2.2);
        X = x0 + 0.35f * u * k * Sin2(Now * 80);
        P.eyes = "big";
        P.ly = k < 0.5f ? 0.8f : 0;
        P.lx = k > 0.55f ? from * dir : 0;
        if (k > 0.55f) dir = from;
        yield return null;
      }
      X = x0;
      if (!OnSurf) yield break;
      string[] it = { "tin", "nut", "spoon", "panlid", "key", "fork", "tin", "nut", "tin", "spoon", "nut", "panlid",
          "tin", "fork", "key", "nut" };
      List<Bit> wave = new List<Bit>();
      float wx = X + from * 95 * u, wv = 0;
      for (int i = 0; i < it.Length; i++) {
        Bit b = p.Add(it[i], wx + from * i * 3.2f * u, fl);
        b.q.seed = i;
        b.rest = true;
        wave.Add(b);
      }
      V goal = new V(X, Y);
      bool roll1 = true;
      int away = -from;
      Func<float> mx = delegate { return goal.x; };
      float fast = 1;
      p.onTick = delegate(Pile z, float dt) {
        if (!roll1) return;
        float sg = Math.Sign(mx() - wx);
        wv += (sg * 190 * s * fast - wv) * Math.Min(1, dt * 2.6f);
        wx += wv * dt;
        for (int i = 0; i < wave.Count; i++) {
          Bit b = wave[i];
          float ph = z.age * 7 + i * 1.7f, back = (i % 8) * 3.4f, up = (i / 8) * 3.6f;
          float tx = wx - Math.Sign(wv) * back * u;
          b.x += (tx - b.x) * Math.Min(1, dt * 9);
          b.y = fl - (up + 2.6f * Math.Abs(Sin2(ph))) * u;
          b.tilt += Math.Sign(wv) * dt * 520;
          b.fall = false;
        }
        if (Chance(dt * 26))
          K.At(this, delegate { K.Puff(wx - Math.Sign(wv) * 20 * u, fl, -Math.Sign(wv), s); });
      };
      // away, and it runs after him. The other way: it turns round as well
      yield return 0.5f;
      P.eyes = "big";
      SayX("magnet.run");
      for (int r = 0; r < 2; r++) {
        dir = away;
        P.a1 = 2.2f;
        P.a0 = 1.6f;
        Walkish();
        SetGait("dash");
        goalX = Room(X + away * (r == 0 ? 150 : 110) * u);
        t0 = Now;
        float stop = (r == 0 ? 30 : 24) * u;
        while (OnSurf && Now - t0 < 6 && !float.IsNaN(goalX) && Math.Abs(X - wx) > stop) {
          goal = new V(X, Y);
          flail = 0.5f;
          yield return null;
        }
        goalX = float.NaN;
        if (!OnSurf) yield break;
        if (r == 1) break;
        // he jumps over it. All of it passes under him and brakes, and comes back
        yield return Windup(0.8f);
        if (!OnSurf) yield break;
        IntPtr on = winH;
        act.prio = 2;
        Lift();
        float jx = Cl(X + from * 62 * u, SurfMin0(on), SurfMax0(on));
        yield return Sky(jx, fl, 26, delegate(float k) {
          P.a0 = P.a1 = 2.2f;
          P.tuck = k > 0.15f && k < 0.8f ? 0.9f : 0;
          P.eyes = "big";
        });
        if (!Down1(on, 5)) yield break;
        act.prio = 1;
        goal = new V(X, Y);
        away = from;
        from = -from;
        P.eyes = "happy";
        dir = from;
        P.turn = 40;
        yield return 0.35f;
        P.eyes = "big";
      }
      dir = from;
      P.turn = 40;
      P.ly = -0.6f;
      P.a1 = 2.3f;
      yield return 0.28f;
      // ah. It is this thing. Over the top of them and far away
      P.f1 = -1.5f;
      P.lean = -10;
      yield return 0.14f;
      P.lean = 12;
      P.f1 = 3;
      Thing mg = Toss(1, from * 210 * s, -430 * s, from * 420, 2);
      nut.at = delegate { return mg.At(-3, -10); };
      sp.at = delegate { return mg.At(3, -9); };
      q.v += 5;
      roll1 = true;
      t0 = Now;
      bool ducked = false;
      while (Now - t0 < 1.7 && !mg.rest) {
        goal = new V(mg.x, mg.y);
        if (!ducked && Math.Abs(wx - X) < 26 * u) {
          ducked = true;
          P.loaf = 1;
          P.q = -0.2f;
          HandsTo(0, -9, 8);
          P.eyes = "closed";
        }
        yield return null;
      }
      goal = new V(mg.x + from * 4 * u, fl);
      yield return 0.9f;
      P.on0 = P.on1 = P.front = false;
      P.loaf = 0;
      P.q = 0;
      P.a1 = P.f1 = P.a0 = 0;
      P.lean = 0;
      if (!OnSurf) yield break;
      roll1 = false;
      p.onTick = null;
      float cx = mg.x, hx0 = surf == "win" ? SurfMin0(winH) + 2.5f * u : mon.Min, hx1 = surf == "win"
          ? SurfMax0(winH) - 2.5f * u : mon.Max;
      wave.Add(nut);
      wave.Add(sp);
      nut.at = sp.at = null;
      for (int i = 0; i < wave.Count; i++) {
        Bit b = wave[i];
        float a = i * 2.4f, r = 1.2f + 0.36f * i;
        b.av = Rnd(-600, 600);
        p.Fly(b, hx1 > hx0 ? Cl(cx + r * u * Sin2(a) * 1.25f, hx0, hx1) : cx, fl - Math.Max(0, 5 + r * Cos2(a)) * u,
            0.25f + 0.05f * i, null);
      }
      P.eyes = "big";
      dir = cx >= X ? 1 : -1;
      P.turn = 40;
      yield return 1.3f;
      Quake(cx, fl, 1.0f);
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      yield return 0.9f;
      P.eyes = null;
      yield return Wipe();
      P.turn = 14;
      SayX("magnet.tidy");
      yield return 1.9f;
      if (!OnSurf) yield break;
      yield return MagnetHome(mg, p, wave, tip);
    }
    P.eyes = null;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    yield return 0.2f;
  }
  // the ends of the floor he stood on, also while a script holds him in the air
  float SurfMin0(IntPtr on) {
    if (on == IntPtr.Zero) return mon.Min;
    Plat p = K.FindPlat(on, X);
    float[] a = p == null ? null : K.SpanAt(p, X);
    return a == null ? X - 60 * u : a[0];
  }
  float SurfMax0(IntPtr on) {
    if (on == IntPtr.Zero) return mon.Max;
    Plat p = K.FindPlat(on, X);
    float[] a = p == null ? null : K.SpanAt(p, X);
    return a == null ? X + 60 * u : a[1];
  }
}
