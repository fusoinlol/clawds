// Clawd the desktop pet: stories they play together, the long versions: one long plank.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= one long plank =================
  // the end of it meets him: off he goes, and there he lies. away = to which side
  IEnumerator Whacked(int away, float pow) {
    Hush();
    P.loaf = 0;
    P.q = 0;
    Bonk(pow);
    K.At(this, delegate {
      PFx f = K.Fx("ring", Head.x, Head.y);
      f.life = 0.3f;
      f.size = 1.0f;
    });
    Leap(away * 125 * pow * s, -150 * pow * s);
    P.a0 = P.a1 = 1.7f;
    P.f0 = P.f1 = 0;
    while (surf == "air") {
      P.eyes = "x";
      flail = 0.6f;
      yield return null;
    }
    P.a0 = P.a1 = 0;
    if (!OnSurf) yield break;
    yield return Topple(dir == away ? 1 : -1);
    P.eyes = "swirl";
    yield return 0.3f;
  }
  // something goes past just above him
  void Whoosh(int d) {
    K.At(this, delegate {
      for (int i = 0; i < 6; i++) {
        PFx f = K.Fx("speed", X + Rnd(-10, 10) * u, Y - Rnd(8, 12) * u);
        f.vx = d * Rnd(220, 380) * s;
        f.life = 0.25f;
        f.px = e;
      }
    });
  }
  // his little suitcase, shut, put down just there (cased)
  IEnumerator CaseDown(float x) {
    dir = x >= X ? 1 : -1;
    P.turn = 44;
    yield return Fetch(1, "case");
    if (!OnSurf) yield break;
    P.turn = 44;
    P.hip = 2.1f;
    P.lean = 6;
    yield return 0.14f;
    Thing c = Toss(1, dir * 40 * s, -120 * s, 0, 0);
    if (c == null) yield break;
    c.dir = 1;
    c.onTick = delegate(Thing q0) { if (q0.fall) q0.vx = (x - q0.x) * 6; };
    P.hip = 3;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    double t0 = Now;
    while (!c.rest && Now - t0 < 1.2) yield return null;
    c.onTick = null;
    c.x = x;
    c.vx = 0;
    c.tilt = 0;
    cased = c;
    q.v += 2;
    yield return 0.2f;
  }
  // knocks on his own helmet: that will do
  IEnumerator KnockHat() {
    P.turn = 14;
    for (int i = 0; i < 2; i++) {
      P.a1 = 2.5f;
      P.f1 = 1.4f;
      yield return 0.12f;
      P.f1 = 0.2f;
      q.v -= 1.6f;
      K.At(this, delegate { K.Spark(Head.x + dir * 3 * u, Head.y - 4 * u, 3, Color.White); });
      yield return 0.16f;
    }
    P.a1 = P.f1 = 0;
    P.eyes = "happy";
    yield return 0.4f;
    P.eyes = null;
  }
  // 0 the other one comes back with a helmet, 1 with four paws it is a bench, 2 the other one takes a seat on it
  public IEnumerator D_Beam() {
    Buddy o = K.B;
    int way = K.DuoWay(3);
    Buddy p = Chance(0.5) ? this : o, z = p == this ? o : this;
    Buddy[] both = { p, z };
    float fl = mon.ground, a = K.GroundMin(), b = K.GroundMax();
    int d = p.X <= z.X ? 1 : -1;
    double t0;
    float px = d > 0 ? Cl(p.X, a + 88 * u, b - 72 * u) : Cl(p.X, a + 72 * u, b - 88 * u);
    yield return K.Duet(p, p.Go(px - d * 36 * u, "trot"), z.Go(px + d * 46 * u, "trot"));
    if (!K.Two2) yield break;
    p.dir = d;
    z.dir = -d;
    p.P.turn = z.P.turn = 40;
    // he has something in mind. For that he needs a piece of wood. A long one
    yield return K.Of(p, p.Think(1.2f));
    if (!K.Two2) yield break;
    p.dir = d;
    p.P.turn = 40;
    p.P.eyes = "star";
    p.q.v += 5;
    yield return 0.6f;
    p.P.eyes = null;
    Thing bm = new Thing(p, "beam", px, fl, 11);
    bm.dir = d;
    bm.py = -1.3f;
    bm.shadow = 0;
    bm.landY = fl;
    bm.Facing(d * 90);
    bm.grow = 0.02f;
    z.P.eyes = "big";
    yield return K.Of(p, p.Unpack(bm));
    if (!K.Two2) yield break;
    z.P.eyes = null;
    yield return K.Of(p, p.Go(px, "walk"));
    if (!K.Two2) yield break;
    p.dir = d;
    p.P.turn = 20;
    p.P.ly = 0.8f;
    yield return 0.5f;
    p.P.ly = 0;
    if (!K.Two2) yield break;
    // up with it, on his head. It is much longer than he is
    bool up = false;
    float shake = 0, load = 0;
    bm.onTick = delegate(Thing q0) {
      if (!up) return;
      p.P.a0 = p.P.a1 = 2.3f;
      p.P.f0 = p.P.f1 = 0;
      V h = p.Head;
      q0.x = h.x;
      q0.y = h.y + U(0.4f);
      float lag = p.YawDeg, want = p.P.turn > 100 ? lag
          : lag * 90 / Math.Max(1, Math.Abs(p.P.turn) < 30 ? 48 : Math.Abs(p.P.turn));
      q0.Facing(Cl(want, -90, 90));
      q0.tilt = p.RotDeg * 0.6f + 1.2f * Sin2(Now * 7) * (p.Moving ? 1 : 0.2f) - load * Sin2(q0.Yaw * 0.01745) +
          shake * 6 * Sin2(Now * 62);
    };
    p.P.hip = 1.4f;
    p.P.a0 = p.P.a1 = -0.8f;
    p.P.eyes = "strain";
    yield return 0.5f;
    if (!K.Two2) yield break;
    t0 = Now;
    float y0 = bm.y;
    while (Now - t0 < 0.42) {
      float k = Ease((float)((Now - t0) / 0.42));
      bm.y = Lerp(y0, p.Head.y + U(0.4f), k);
      p.P.hip = 1.4f + 1.6f * k;
      p.P.a0 = p.P.a1 = -0.8f + 3.1f * k;
      if (!K.Two2) yield break;
      yield return null;
    }
    up = true;
    p.q.v -= 5;
    p.P.turn = 40;
    p.P.eyes = "happy";
    yield return 0.8f;
    p.P.eyes = null;
    if (!K.Two2) yield break;
    // off he goes with it. The other one would like to ask him something
    p.dir = -d;
    yield return 0.4f;
    yield return K.Of(p, p.Go(px - d * 14 * u, "walk"));
    if (!K.Two2) yield break;
    yield return K.Of(z, z.Go(p.X + d * 21.5f * u, "trot"));
    if (!K.Two2) yield break;
    z.dir = -d;
    z.P.turn = 40;
    z.P.a1 = 1.7f;
    z.P.f1 = 1.2f;
    z.SayX("beam.hey");
    yield return 2.1f;
    if (!K.Two2) yield break;
    z.P.a1 = z.P.f1 = 0;
    // hm?
    p.P.lx = d;
    yield return 0.45f;
    p.P.lx = 0;
    p.dir = d;
    yield return 0.26f;
    if (!K.Two2) yield break;
    yield return K.Of(z, z.Whacked(d, 1));
    if (!K.Two2) yield break;
    // was there somebody? He cannot see anybody
    p.P.turn = 40;
    p.P.ly = -0.5f;
    p.P.lx = d;
    yield return 0.8f;
    p.P.lx = -0.5f * d;
    yield return 0.6f;
    p.P.lx = p.P.ly = 0;
    p.SayX("beam.what");
    yield return 2.4f;
    if (!K.Two2) yield break;
    p.dir = -d;
    yield return 0.4f;
    yield return K.Duet(p, p.Go(p.X - d * 9 * u, "walk"), z.GetUp());
    if (!K.Two2) yield break;
    z.Easy();
    yield return K.Of(z, z.Shake());
    if (!K.Two2) yield break;
    z.P.eyes = "grumpy";
    yield return 0.5f;
    yield return K.Of(z, z.Go(p.X + d * 21.5f * u, "walk"));
    if (!K.Two2) yield break;
    z.dir = -d;
    z.P.turn = 40;
    z.P.eyes = "grumpy";
    z.P.a1 = 1.7f;
    z.P.f1 = 1.2f;
    yield return 0.6f;
    if (!K.Two2) yield break;
    // oh no. Not with him. Down
    p.P.lx = d;
    z.P.eyes = "big";
    z.P.a1 = z.P.f1 = 0;
    yield return 0.35f;
    p.P.lx = 0;
    z.P.loaf = 1;
    z.P.q = -0.2f;
    z.P.eyes = "closed";
    yield return 0.14f;
    p.dir = d;
    yield return 0.24f;
    z.Whoosh(d);
    yield return 0.7f;
    if (!K.Two2) yield break;
    p.P.lx = d;
    p.P.ly = -0.4f;
    z.P.eyes = "wink";
    yield return 1.0f;
    if (!K.Two2) yield break;
    p.P.lx = p.P.ly = 0;
    z.P.eyes = "closed";
    p.dir = -d;
    yield return 0.24f;
    z.Whoosh(-d);
    yield return 0.7f;
    if (!K.Two2) yield break;
    // ha! Did everybody see that?
    z.P.loaf = 0;
    z.P.q = 0;
    z.P.eyes = "happy";
    z.P.turn = 8;
    z.P.a0 = z.P.a1 = 2.2f;
    z.q.v += 6;
    yield return 1.2f;
    if (!K.Two2) yield break;
    p.dir = d;
    yield return 0.26f;
    yield return K.Of(z, z.Whacked(d, 1.2f));
    if (!K.Two2) yield break;
    p.P.lx = d;
    p.P.ly = -0.4f;
    yield return 0.6f;
    p.P.eyes = "half";
    yield return 0.6f;
    p.P.lx = p.P.ly = 0;
    p.P.eyes = null;
    p.dir = -d;
    yield return 0.4f;
    if (!K.Two2) yield break;
    yield return K.Duet(p, p.Go(p.X - d * 6 * u, "walk"), z.GetUp());
    if (!K.Two2) yield break;
    z.Easy();
    z.P.eyes = "swirl";
    yield return 0.5f;
    yield return K.Of(z, z.Shake());
    if (!K.Two2) yield break;
    z.dir = -d;
    yield return K.Of(z, z.Think(1.2f));
    if (!K.Two2) yield break;
    z.dir = -d;
    z.P.turn = 40;
    z.P.eyes = "star";
    z.q.v += 5;
    yield return 0.6f;
    z.P.eyes = null;
    if (way == 0) {
      // the right clothes for this work
      yield return K.Of(z, z.Don("hardhat"));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.KnockHat());
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Go(p.X + d * 21.5f * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = -d;
      z.P.turn = 40;
      z.P.eyes = "closed";
      z.P.a0 = z.P.a1 = -0.6f;
      z.P.q = 0.06f;
      z.P.lean = -3;
      yield return 1.0f;
      p.P.lx = d;
      yield return 0.4f;
      p.P.lx = 0;
      p.dir = d;
      yield return 0.26f;
      if (!K.Two2) yield break;
      // bong. It goes all the way through the wood, and through the one who carries it
      z.q.v -= 4;
      V hp = new V(z.X - d * 6 * u, z.Head.y - 1.5f * u);
      K.At(z, delegate {
        K.Spark(hp.x, hp.y, 9);
        for (int i = 0; i < 2; i++) {
          PFx f = K.Fx("ring", hp.x, hp.y);
          f.life = 0.35f + 0.2f * i;
          f.size = 1.1f + 0.9f * i;
        }
      });
      t0 = Now;
      while (Now - t0 < 2.6) {
        float e1 = (float)(Now - t0), amp = (float)Math.Exp(-e1 * 0.7) * Math.Min(1, e1 * 12);
        shake = amp;
        p.P.bx = 0.9f * amp * Sin2(Now * 66);
        p.P.q = 0.05f * amp * Sin2(Now * 51);
        p.P.eyes = e1 < 0.7f ? "big" : "swirl";
        p.VX = -d * 17 * s * amp;
        if (e1 > 1.2f) {
          z.P.eyes = e1 < 1.6f ? "wink" : "big";
          z.P.a0 = z.P.a1 = 0;
          z.P.q = 0;
          z.P.lean = 5;
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      // down it comes. He too
      shake = 0;
      up = false;
      p.P.bx = 0;
      p.P.q = 0;
      p.VX = 0;
      p.P.a0 = p.P.a1 = 0;
      bm.Throw(0, 0, 0);
      bm.shadow = -1;
      yield return 0.25f;
      yield return K.Of(p, p.Topple(-1));
      if (!K.Two2) yield break;
      p.P.eyes = "swirl";
      yield return 0.6f;
      z.P.lean = 0;
      yield return K.Of(z, z.Go(p.X + d * 23 * u, "run"));
      if (!K.Two2) yield break;
      z.dir = -d;
      z.P.turn = 44;
      z.P.lean = 9;
      z.P.ly = 0.5f;
      z.P.eyes = "sad";
      yield return 0.8f;
      p.P.eyes = "half";
      yield return 0.6f;
      p.P.eyes = "big";
      p.q.v += 5;
      yield return 0.5f;
      if (!K.Two2) yield break;
      // so that was him, all the time
      p.SayX("beam.sorry");
      yield return 2.5f;
      if (!K.Two2) yield break;
      z.P.lean = 0;
      z.P.ly = 0;
      z.P.eyes = "happy";
      yield return K.Of(p, p.GetUp());
      if (!K.Two2) yield break;
      p.Easy();
      K.Facing2(44);
      yield return K.Of(z, z.Nod(1));
      if (!K.Two2) yield break;
      yield return 0.3f;
      // safety first
      z.P.a1 = 2.4f;
      z.P.f1 = 0.4f;
      yield return 0.25f;
      z.costume = "";
      z.Take(1, "hat:hardhat");
      z.q.v += 3;
      z.P.a1 = 1.4f;
      z.P.f1 = 2;
      yield return 0.5f;
      yield return K.Of(z, z.Go(p.X + d * 18 * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = -d;
      z.P.turn = 46;
      z.P.a1 = 2.2f;
      z.P.f1 = 2.8f;
      z.P.lean = 8;
      yield return 0.35f;
      if (!K.Two2) yield break;
      z.Empty(1);
      K.Wear(p, "hardhat", 99);
      p.q.v -= 5;
      p.P.eyes = "closed";
      yield return 0.2f;
      z.P.a1 = z.P.f1 = 0;
      z.P.lean = 0;
      p.P.eyes = null;
      p.P.ly = -0.9f;
      p.P.turn = 12;
      yield return 0.8f;
      p.P.ly = 0;
      p.P.eyes = "happy";
      z.P.eyes = "happy";
      yield return K.Of(p, p.KnockHat());
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Beside(bm.x, 16, "walk"));
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Pack(bm));
      if (!K.Two2) yield break;
      yield return K.Of(p, p.HatOff(null));
      if (!K.Two2) yield break;
      p.costume = null;
      z.costume = null;
      yield return K.Hug2();
    } else if (way == 1) {
      // he goes right up to that end, and when it comes he holds on to it
      z.P.eyes = "sly";
      yield return K.Of(z, z.Go(p.X + d * 21.5f * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = -d;
      z.P.turn = 44;
      z.P.eyes = "sly";
      z.P.hip = 2.4f;
      yield return 0.7f;
      p.P.lx = d;
      yield return 0.4f;
      p.P.lx = 0;
      p.dir = d;
      z.P.a0 = z.P.a1 = 2.2f;
      yield return 0.26f;
      if (!K.Two2) yield break;
      z.q.v -= 4;
      z.P.hip = 3;
      shake = 0.7f;
      K.At(z, delegate { K.Spark(z.X - d * 4 * u, z.Head.y - u, 4); });
      yield return 0.15f;
      shake = 0;
      // oh. There he is
      p.P.eyes = "big";
      p.q.v += 7;
      K.At(p, delegate {
        PFx f = K.Fx("bang", p.Head.x, p.Head.y - 6 * u);
        f.life = 0.6f;
      });
      z.P.eyes = "happy";
      z.P.a0 = z.P.a1 = 2.3f;
      yield return 1.1f;
      if (!K.Two2) yield break;
      p.P.eyes = "sad";
      p.SayX("beam.sorry");
      yield return 2.5f;
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Nod(1));
      z.P.a0 = z.P.a1 = 2.3f;
      if (!K.Two2) yield break;
      z.SayX("beam.both");
      yield return 0.8f;
      p.P.eyes = "star";
      yield return 1.7f;
      if (!K.Two2) yield break;
      // one end each
      up = false;
      float sh = 0;
      bm.onTick = delegate(Thing q0) {
        p.P.a0 = p.P.a1 = z.P.a0 = z.P.a1 = 2.3f;
        p.P.f0 = p.P.f1 = z.P.f0 = z.P.f1 = 0;
        V h = p.Head, h2 = z.Head;
        Buddy l1 = p.X < z.X ? p : z, r1 = l1 == p ? z : p;
        q0.x = Lerp(h.x, (h.x + h2.x) / 2, sh);
        q0.y = Lerp(h.y, (h.y + h2.y) / 2, sh) + U(0.4f);
        q0.tilt = sh * (float)(Math.Atan2(r1.Head.y - l1.Head.y, r1.Head.x - l1.Head.x) * 57.3);
        q0.Facing(90);
      };
      bm.dir = 1;
      t0 = Now;
      while (Now - t0 < 0.6) {
        sh = Ease((float)((Now - t0) / 0.6));
        z.P.hip = 3 - 0.8f * Sin2(sh * 3.14);
        if (!K.Two2) yield break;
        yield return null;
      }
      sh = 1;
      z.q.v -= 3;
      p.q.v += 3;
      yield return 0.4f;
      // in step: left, right, left, right
      int g = (b + a) / 2 > (p.X + z.X) / 2 ? 1 : -1;
      float room = g > 0 ? b - Math.Max(p.X, z.X) - 18 * u : Math.Min(p.X, z.X) - a - 18 * u, dist =
          Math.Min(62 * u, Math.Max(0, room));
      p.dir = z.dir = g;
      foreach (Buddy q0 in both) {
        q0.Walkish();
        q0.SetGait("walk");
        q0.goalX = q0.X + g * dist;
        q0.P.eyes = "happy";
      }
      t0 = Now;
      double nn = Now;
      while ((!float.IsNaN(p.goalX) || !float.IsNaN(z.goalX)) && Now - t0 < 9) {
        if (Now > nn) {
          nn = Now + 0.5;
          Buddy w1 = ((int)((Now - t0) / 0.5)) % 2 == 0 ? p : z;
          K.At(w1, delegate {
            PFx f = K.Fx("note", w1.X + w1.dir * 6 * u, w1.Head.y - 4 * u);
            f.vy = -26 * s;
            f.life = 0.9f;
          });
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      p.goalX = z.goalX = float.NaN;
      K.Facing2(40);
      P.eyes = o.P.eyes = null;
      yield return 0.5f;
      if (!K.Two2) yield break;
      // here. One, two, down
      yield return K.Duet(p, p.Nod(2), z.Nod(2));
      if (!K.Two2) yield break;
      t0 = Now;
      while (Now - t0 < 0.5) {
        p.P.hip = z.P.hip = 3 - 1.6f * Ease((float)((Now - t0) / 0.5));
        if (!K.Two2) yield break;
        yield return null;
      }
      bm.onTick = null;
      bm.tilt = 0;
      bm.Throw(0, 0, 0);
      bm.shadow = -1;
      foreach (Buddy q0 in both) {
        q0.P.a0 = q0.P.a1 = 0;
        q0.P.hip = 3;
      }
      yield return 0.5f;
      if (!K.Two2) yield break;
      float cx = bm.x, top = fl - U(7.6f);
      Buddy l = p.X < z.X ? p : z, r = l == p ? z : p;
      // two small suitcases have to hold it
      yield return K.Duet(l, l.Go(cx - 9.5f * u, "walk"), r.Go(cx + 9.5f * u, "walk"));
      if (!K.Two2) yield break;
      yield return K.Duet(l, l.CaseDown(cx - 19.5f * u), r.CaseDown(cx + 19.5f * u));
      if (!K.Two2) yield break;
      Thing cl = l.cased, cr = r.cased;
      K.Facing2(20);
      yield return 0.3f;
      foreach (Buddy q0 in both) {
        q0.P.hip = 1.5f;
        q0.P.a0 = q0.P.a1 = -0.8f;
        q0.P.eyes = "strain";
      }
      yield return 0.5f;
      if (!K.Two2) yield break;
      t0 = Now;
      while (Now - t0 < 0.7) {
        float k = Ease((float)((Now - t0) / 0.7));
        bm.y = Lerp(fl, top - U(1.4f), k);
        foreach (Buddy q0 in both) {
          q0.P.hip = 1.5f + 1.5f * k;
          q0.P.a0 = q0.P.a1 = -0.8f + 2.0f * k;
          q0.P.bx = 0.2f * Sin2(Now * 50);
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      foreach (Buddy q0 in both) {
        q0.P.bx = 0;
        q0.P.a0 = q0.P.a1 = 0;
        q0.P.eyes = null;
      }
      t0 = Now;
      while (Now - t0 < 0.1) {
        bm.y = Lerp(top - U(1.4f), top, (float)((Now - t0) / 0.1));
        yield return null;
      }
      bm.y = top;
      p.q.v += 3;
      z.q.v += 3;
      K.At(l, delegate {
        K.Dust(cl.x, top, 4, s);
        K.Dust(cr.x, top, 4, s);
      });
      yield return 0.5f;
      if (!K.Two2) yield break;
      // it does not wobble. Then up with them
      yield return K.Of(p, p.Raps(2));
      if (!K.Two2) yield break;
      K.Facing2(40);
      p.P.eyes = z.P.eyes = "happy";
      yield return K.Of(p, p.Nod(1));
      if (!K.Two2) yield break;
      yield return 0.3f;
      if (bm.front != null) bm.front.front = false;
      float seat = fl - U(10.1f), dip = 0;
      Spring sp1 = new Spring(0);
      bm.onTick = delegate(Thing q0) {
        dip = sp1.To(0, 5, 0.35f, K.dtNow);
        q0.y = top + dip * u;
      };
      Func<bool> off = delegate { return l.surf != "wall" || r.surf != "wall"; };
      yield return K.Duet(l, l.Windup(0.9f), r.Windup(0.9f));
      if (!K.Two2) yield break;
      l.Lift();
      r.Lift();
      yield return K.Duet(l, l.Arc(delegate { return new V(cx - 9.2f * u, seat); }, 6 * u, 0.44f), r.Arc(delegate {
        return new V(cx + 9.2f * u, seat);
      }, 6 * u, 0.44f));
      if (off()) yield break;
      sp1.v = 9;
      foreach (Buddy q0 in both) {
        q0.P.tuck = 0;
        q0.P.a0 = q0.P.a1 = q0.P.f0 = q0.P.f1 = 0;
        q0.P.dangle = 1;
        q0.P.turn = 14;
        q0.q.v -= 6;
        q0.hip.v -= 14;
      }
      Action sit = delegate {
        l.X = cx - 9.2f * u;
        r.X = cx + 9.2f * u;
        l.Y = r.Y = seat + dip * u;
        l.dir = 1;
        r.dir = -1;
      };
      yield return Along(Wait(1.1), sit);
      if (off()) yield break;
      z.SayX("beam.bench");
      yield return Along(Wait(2.6), sit);
      if (off()) yield break;
      foreach (Buddy q0 in both) {
        q0.P.lx = q0.dir;
        q0.P.eyes = null;
      }
      yield return Along(Wait(0.9), sit);
      if (off()) yield break;
      foreach (Buddy q0 in both) {
        q0.P.lx = 0;
        q0.P.eyes = "happy";
      }
      yield return Along(Wait(0.6), sit);
      if (off()) yield break;
      t0 = Now;
      bool hrt = false;
      while (Now - t0 < 3.4) {
        float e1 = (float)(Now - t0), k = Ease(e1 / 0.8f) * Ease((3.4f - e1) / 0.5f);
        sit();
        foreach (Buddy q0 in both) {
          q0.P.lean = 11 * k;
          q0.P.bx = q0.dir * 0.7f * k;
          q0.P.eyes = "closed";
          q0.P.blush = true;
          q0.P.q = 0.03f * Sin2(e1 * 2.4);
        }
        if (!hrt && e1 > 1.0f) {
          hrt = true;
          K.At(l, delegate {
            PFx f = K.Fx("heart", cx, l.Head.y - 4 * u);
            f.vy = -26 * s;
            f.life = 1.6f;
            f.size = 1;
          });
        }
        if (off()) yield break;
        yield return null;
      }
      foreach (Buddy q0 in both) {
        q0.P.lean = 0;
        q0.P.bx = 0;
        q0.P.q = 0;
        q0.P.blush = false;
        q0.P.eyes = "half";
      }
      yield return Along(Wait(0.7), sit);
      if (off()) yield break;
      foreach (Buddy q0 in both) q0.P.eyes = null;
      // enough for today
      foreach (Buddy q0 in both) {
        q0.P.dangle = 0;
        q0.P.a0 = q0.P.a1 = 1.6f;
        q0.P.turn = 20;
      }
      yield return K.Duet(l, l.Arc(delegate { return new V(cx - 13 * u, fl); }, 5 * u, 0.4f), r.Arc(delegate {
        return new V(cx + 13 * u, fl);
      }, 5 * u, 0.4f));
      if (off()) yield break;
      bm.onTick = null;
      bm.y = top;
      foreach (Buddy q0 in both) {
        q0.Down1(IntPtr.Zero, 5);
        q0.P.a0 = q0.P.a1 = 0;
      }
      yield return 0.3f;
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Pack(bm));
      if (!K.Two2) yield break;
      yield return K.Duet(l, l.TakeCase(cl), r.TakeCase(cr));
      if (!K.Two2) yield break;
      yield return TapPaws(p, z);
    } else {
      // there is a free seat at the back
      z.P.eyes = "sly";
      yield return K.Of(z, z.Go(p.X + d * 26 * u, "sneak"));
      if (!K.Two2) yield break;
      z.dir = -d;
      z.P.turn = 44;
      z.P.ly = -0.8f;
      z.P.eyes = "sly";
      yield return 0.8f;
      z.P.ly = 0;
      yield return K.Of(z, z.Windup(1));
      if (!K.Two2) yield break;
      z.Lift();
      Func<V> end = delegate { return bm.At(-27, -2.6f); };
      yield return K.Of(z, z.Arc(end, 6 * u, 0.5f));
      if (z.surf != "wall") yield break;
      Func<bool> off = delegate { return z.surf != "wall" || p.surf != "ground"; };
      Action ride = delegate {
        V e1 = end();
        z.X = e1.x;
        z.Y = e1.y;
        if (Math.Abs(bm.Yaw) > 25) z.dir = bm.Yaw > 0 ? 1 : -1;
        z.P.dangle = 1;
        z.P.turn = 40;
        load += (8 - load) * Math.Min(1, K.dtNow * 9);
      };
      z.P.tuck = 0;
      z.P.a0 = z.P.a1 = z.P.f0 = z.P.f1 = 0;
      z.q.v -= 6;
      p.q.v -= 7;
      p.P.eyes = "strain";
      p.P.hip = 2.2f;
      K.At(p, delegate { K.Dust(p.X, fl, 6, s); });
      // it is so heavy all of a sudden
      yield return Along(Wait(0.9), ride);
      if (off()) yield break;
      p.P.hip = 2.7f;
      p.P.eyes = "big";
      p.P.lx = -d;
      yield return Along(Wait(0.6), ride);
      p.P.lx = 0;
      p.P.ly = -0.8f;
      yield return Along(Wait(0.6), ride);
      if (off()) yield break;
      p.P.ly = 0;
      p.P.eyes = "strain";
      p.P.sweat = true;
      z.P.eyes = "happy";
      double nn = Now;
      yield return Along(K.Of(p, p.Go(p.X - d * 24 * u, "sneak")), delegate {
        ride();
        p.P.sweat = true;
        p.P.eyes = "strain";
        z.P.lx = 0.9f * Sin2(Now * 1.7);
        if (Now > nn) {
          nn = Now + 0.6;
          V m = z.OnBody(5, -8);
          K.At(z, delegate {
            PFx f = K.Fx("note", m.x, m.y);
            f.vy = -26 * s;
            f.life = 0.9f;
          });
        }
      });
      if (off()) yield break;
      z.P.lx = 0;
      // is there somebody? No. There? No. There? No
      p.P.sweat = false;
      p.P.eyes = null;
      float[] T = { 1.1f, 0.9f, 0.7f, 0.5f, 0.42f, 0.38f, 0.36f, 0.36f };
      for (int i = 0; i < T.Length; i++) {
        p.dir = -p.dir;
        p.P.turn = 40;
        if (i > 1) {
          z.P.a0 = z.P.a1 = 2.3f;
          z.P.eyes = "star";
        }
        yield return Along(Wait(T[i]), delegate {
          ride();
          p.P.eyes = i == 0 ? null : i < 4 ? "big" : "swirl";
          p.P.lx = i < 3 ? p.dir : 0;
          if (i > 2 && Chance(0.12)) z.Whoosh(z.X > p.X ? -1 : 1);
        });
        if (off()) yield break;
      }
      // off he flies
      p.P.lx = 0;
      int og = z.X > p.X ? 1 : -1;
      float edge = og > 0 ? b - z.X : z.X - a;
      z.P.dangle = 0;
      z.Drop0(og * Math.Min(185 * s, Math.Max(0, edge) * 1.6f), -260 * s);
      z.tumble = true;
      z.av = og * 420;
      load = 0;
      p.P.eyes = "swirl";
      t0 = Now;
      while (z.surf == "air") {
        z.P.eyes = "star";
        z.P.a0 = z.P.a1 = 2.2f;
        p.P.lean = 7 * Sin2((Now - t0) * 6);
        yield return null;
      }
      z.P.a0 = z.P.a1 = 0;
      yield return K.Duet(z, z.Recover(0), Then(Wait(0.7), delegate { p.P.lean = -4; }));
      if (!K.Two2) yield break;
      // the one who has carried it all cannot stand any more
      t0 = Now;
      while (Now - t0 < 1.2) {
        float e1 = (float)(Now - t0);
        p.P.lean = 9 * Sin2(e1 * 5.5);
        p.P.eyes = "swirl";
        z.P.eyes = "star";
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.lean = 0;
      up = false;
      p.P.a0 = p.P.a1 = 0;
      bm.Throw(0, 0, 0);
      bm.shadow = -1;
      yield return 0.25f;
      yield return K.Of(p, p.Topple(-1));
      if (!K.Two2) yield break;
      p.P.eyes = "swirl";
      yield return 0.4f;
      int zs = z.X > p.X ? 1 : -1;
      yield return K.Of(z, z.Go(p.X + zs * 25 * u, "run"));
      if (!K.Two2) yield break;
      z.dir = -zs;
      yield return K.Of(z, z.Hooray(2));
      if (!K.Two2) yield break;
      z.dir = -zs;
      z.P.turn = 40;
      z.P.eyes = "star";
      z.SayX("beam.again");
      yield return 2.4f;
      if (!K.Two2) yield break;
      // no. Oh no
      p.P.eyes = "big";
      yield return 0.4f;
      yield return K.Of(p, p.GetUp());
      if (!K.Two2) yield break;
      p.Easy();
      p.dir = zs;
      p.P.turn = 40;
      yield return K.Of(p, p.NoNo());
      yield return K.Of(p, p.NoNo());
      if (!K.Two2) yield break;
      z.P.eyes = "sad";
      yield return 0.8f;
      K.Facing2(40);
      z.P.eyes = null;
      yield return K.Duet(p, p.Giggle(1.5f), Then(Wait(0.5), delegate { z.P.eyes = "happy"; }));
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Beside(bm.x, 16, "walk"));
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Pack(bm));
      if (!K.Two2) yield break;
      yield return TapPaws(p, z);
    }
    P.eyes = o.P.eyes = null;
    yield return 0.3f;
  }
  // his suitcase goes back into his pocket
  IEnumerator TakeCase(Thing c) {
    if (c == null || c.gone || !OnSurf) yield break;
    yield return Beside(c.x, 12, "walk");
    if (!OnSurf || c.gone) yield break;
    P.lean = 8;
    yield return 0.12f;
    P.lean = 0;
    yield return Grab(c);
    yield return Stow(1);
  }
}
