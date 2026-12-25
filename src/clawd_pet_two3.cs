// Clawd the desktop pet: stories they play together, the long versions: the wall.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= the wall =================
  // up, a look over the top and down on the other side, and down again
  IEnumerator PeekOver(float h) {
    if (!OnSurf) yield break;
    P.turn = 44;
    yield return Windup(0.8f);
    if (!OnSurf) yield break;
    P.eyes = "big";
    Hop(h * u / s);
    while (surf == "air") {
      P.a0 = P.a1 = 1.4f;
      P.ly = VY > -120 * s ? 0.8f : -0.4f;
      P.lx = 0.6f * dir;
      yield return null;
    }
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.ly = P.lx = 0;
    q.v -= 4;
    P.eyes = null;
  }
  IEnumerator Wonder(float sec) {
    double t0 = Now;
    P.turn = 30;
    while (Now - t0 < sec) {
      tap = 0.7f * Math.Max(0, Sin2((Now - t0) * 11));
      P.ly = -0.5f;
      yield return null;
    }
    tap = 0;
    P.ly = 0;
    P.turn = 44;
  }
  // knocks on what is in front of him
  IEnumerator Raps(int n) {
    P.turn = 46;
    for (int i = 0; i < n; i++) {
      P.a1 = 1.2f;
      P.f1 = 3;
      P.lean = 5;
      yield return 0.09f;
      V h = Hand(1);
      K.At(this, delegate { K.Spark(h.x + dir * u, h.y, 2, Color.White); });
      q.v -= 1.2f;
      P.f1 = 1.5f;
      P.lean = 1;
      yield return 0.18f;
    }
    P.a1 = P.f1 = 0;
    P.lean = 0;
    yield return 0.15f;
  }
  // is there a hole down there?
  IEnumerator Under(float sec) {
    P.turn = 40;
    P.loaf = 1;
    P.lean = 9;
    P.ly = 0.8f;
    P.lx = 0.8f * dir;
    yield return sec;
    P.loaf = 0;
    P.lean = 0;
    P.ly = P.lx = 0;
    q.v += 2;
    yield return 0.25f;
  }
  // his shoulder against it, one frame of it. sec = for how long already
  void Shoves(float sec) {
    P.turn = 50;
    P.eyes = "strain";
    P.lean = 16 + 3 * Sin2(sec * 13);
    P.a0 = P.a1 = 1.1f;
    P.f0 = P.f1 = 3;
    P.hip = 2.6f;
    P.sweat = sec > 1.2f;
    if (Chance(0.05))
      K.At(this, delegate { K.Puff(X - dir * 6 * u, Y, -dir, s); });
  }
  // it leans, it leans more, and there it lies. d = to which side, len = how long it is (his pixels)
  IEnumerator TipOver(Thing w, int d, float fl, float len, Action each) {
    float th = Math.Abs(w.tilt), tv = 14;
    while (th < 90 && !w.gone) {
      tv += (14 + 420 * Sin2(th * 0.01745)) * K.dtNow;
      th = Math.Min(90, th + tv * K.dtNow);
      w.tilt = d * th;
      w.y = fl - U(2.8f) * Sin2(th * 0.01745);
      if (each != null) each();
      yield return null;
    }
    w.shadow = 0;
    K.At(this, delegate {
      for (int i = 0; i < 4; i++) K.Dust(w.x + d * len * (0.2f + 0.27f * i) * u, fl, 7, s);
      PFx f = K.Fx("ring", w.x + d * len * 0.6f * u, fl - 2 * u);
      f.life = 0.45f;
      f.size = 2;
      f.col = Ink.H("#CDBB9F");
    });
  }
  // where was he? Ah yes. What he has wanted to say all the time
  IEnumerator AtLast(Buddy p, Buddy z, string key) {
    yield return K.MeetUp(26 * u, "walk");
    if (!K.Two2) yield break;
    K.Facing2(44);
    p.P.eyes = z.P.eyes = null;
    yield return 0.3f;
    yield return K.Of(p, p.Think(1.2f));
    if (!K.Two2) yield break;
    K.Facing2(44);
    p.P.eyes = "star";
    p.q.v += 4;
    z.P.eyes = "big";
    z.P.lean = 5;
    yield return 0.6f;
    p.P.a1 = 1.5f;
    p.P.f1 = 1.2f;
    p.P.q = 0.07f;
    p.P.lean = -5;
    p.P.eyes = "closed";
    yield return 0.55f;
    p.P.q = 0;
    p.P.lean = 3;
    p.P.eyes = "happy";
    p.SayX(key);
    yield return 2.4f;
    if (!K.Two2) yield break;
    p.P.a1 = p.P.f1 = 0;
    p.P.lean = 0;
    z.P.lean = 0;
    z.P.eyes = "half";
    yield return 1.0f;
    z.P.eyes = null;
    yield return 0.2f;
    if (!K.Two2) yield break;
    yield return K.Duet(z, z.Giggle(1.5f), Then(Wait(0.35), delegate { p.P.eyes = "happy"; }));
    if (!K.Two2) yield break;
    yield return K.Of(p, p.Giggle(0.8f));
  }
  // 0 both look over it at the same moment, then they push, from both sides, 1 one of them walks round it: boo, 2 it
  // falls over him. There is a window in it
  public IEnumerator D_Wall() {
    // p stands on the side ps of it
    Buddy o = K.B;
    int way = K.DuoWay(3);
    float fl = mon.ground, lo = K.GroundMin() + 72 * u, hi = K.GroundMax() - 72 * u, mid = lo > hi ? (lo + hi) / 2
        : Cl((X + o.X) / 2, lo, hi), gap = way == 2 ? 17.2f : 14;
    double t0;
    Buddy l = X <= o.X ? this : o, r = l == this ? o : this;
    bool sw = Chance(0.5);
    Buddy p = sw ? r : l, z = sw ? l : r;
    int ps = p == l ? -1 : 1;
    Buddy[] both = { p, z };
    // hello, hello! And there is something he wants to tell him
    yield return K.Duet(l, l.Go(mid - 17 * u, "trot"), r.Go(mid + 17 * u, "trot"));
    if (!K.Two2) yield break;
    K.Facing2(44);
    P.eyes = o.P.eyes = "happy";
    for (int i = 0; i < 5; i++) {
      p.P.a1 = z.P.a1 = 1.7f;
      p.P.f1 = z.P.f1 = i % 2 == 0 ? 1.4f : 0;
      yield return 0.16f;
    }
    p.P.a1 = z.P.a1 = p.P.f1 = z.P.f1 = 0;
    yield return 0.35f;
    p.P.eyes = z.P.eyes = null;
    if (!K.Two2) yield break;
    p.P.a1 = 1.5f;
    p.P.f1 = 1.2f;
    p.P.q = 0.07f;
    p.P.lean = -4;
    yield return 0.5f;
    p.P.q = 0;
    p.P.lean = 2;
    if (!K.Two2) yield break;
    p.SayX("wall.start");
    yield return 0.5f;
    // the other one sees a shadow between them. It is growing
    Thing sh = l.Put("shade", mid, 0);
    sh.dark = true;
    sh.shadow = 1;
    t0 = Now;
    while (Now - t0 < 1.4) {
      float e1 = (float)(Now - t0);
      sh.shadow = 1 + 4 * e1;
      p.P.f1 = 1.2f + 0.8f * Sin2(e1 * 7);
      z.P.ly = e1 < 0.55f ? 0.7f : -1;
      if (e1 > 0.55f) z.P.eyes = "big";
      if (!K.Two2) yield break;
      yield return null;
    }
    Thing w = l.Air(way == 2 ? "window" : "wall", mid, fl, way == 2 ? 1 : 0);
    w.dir = way == 2 ? ps : 1;
    w.Facing(w.dir * w.view);
    w.q.a = 30;
    w.walls = false;
    w.y = Math.Max(mon.scr.Top - U(20), fl - 170 * u);
    w.Throw(0, 500 * s, 0);
    bool hit = false;
    w.onHit = delegate(Thing t) {
      if (hit) return;
      hit = true;
      sh.shadow = 0;
      p.Hush();
      K.At(l, delegate {
        K.Dust(mid - 4 * u, fl, 9, s);
        K.Dust(mid + 4 * u, fl, 9, s);
        PFx f = K.Fx("ring", mid, fl - 2 * u);
        f.life = 0.4f;
        f.size = 1.7f;
        f.col = Ink.H("#CDBB9F");
      });
    };
    t0 = Now;
    while (!hit && Now - t0 < 2) yield return null;
    sh.End();
    l.stuff.Remove(sh);
    w.y = fl;
    w.fall = false;
    w.rest = true;
    w.tilt = 0;
    w.py = 0;
    if (!K.Two2) yield break;
    // thud. That was not there before
    foreach (Buddy b in both) {
      b.P.a1 = b.P.f1 = b.P.lean = b.P.ly = 0;
      b.P.eyes = "big";
      b.Hop(9);
    }
    while (l.surf == "air" || r.surf == "air") yield return null;
    if (!K.Two2) yield break;
    yield return 0.9f;
    t0 = Now;
    while (Now - t0 < 1.2) {
      p.P.ly = z.P.ly = 0.7f - 1.7f * Ease((float)((Now - t0) / 1.2));
      if (!K.Two2) yield break;
      yield return null;
    }
    yield return 0.35f;
    p.P.ly = z.P.ly = 0;
    p.P.eyes = "half";
    z.P.eyes = null;
    yield return 0.6f;
    p.P.eyes = null;
    yield return K.Duet(l, l.Go(mid - gap * u, "sneak"), r.Go(mid + gap * u, "sneak"));
    if (!K.Two2) yield break;
    K.Facing2(44);
    yield return 0.35f;
    const float UP = 19;
    if (way < 2) {
      // knock, knock. And it knocks back
      yield return K.Of(p, p.Raps(2));
      if (!K.Two2) yield break;
      z.P.eyes = "big";
      z.q.v += 4;
      yield return 0.5f;
      z.P.eyes = null;
      yield return K.Duet(z, z.Listen(1.3f), p.Listen(1.0f));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Raps(2));
      if (!K.Two2) yield break;
      p.P.eyes = "big";
      p.q.v += 6;
      p.Hop(4);
      while (p.surf == "air") yield return null;
      if (!K.Two2) yield break;
      yield return 0.55f;
      p.P.eyes = null;
      yield return K.Of(p, p.Raps(3));
      if (!K.Two2) yield break;
      yield return 0.4f;
      yield return K.Of(z, z.Raps(3));
      if (!K.Two2) yield break;
      p.P.turn = 14;
      p.P.eyes = "big";
      p.SayX("wall.knock");
      yield return K.Duet(z, z.Scratch(1.6f), Wait(2.3));
      if (!K.Two2) yield break;
      K.Facing2(44);
      p.P.eyes = null;
      // one looks over it: nobody there. Then the other one
      yield return K.Duet(p, p.PeekOver(UP), z.Under(0.7f));
      if (!K.Two2) yield break;
      yield return 0.15f;
      yield return K.Duet(z, z.PeekOver(UP), p.Shrug());
      if (!K.Two2) yield break;
      K.Facing2(44);
      yield return 0.25f;
    }
    if (way == 0) {
      yield return K.Duet(p, p.PeekOver(UP + 1), z.Wonder(0.6f));
      if (!K.Two2) yield break;
      yield return K.Duet(z, z.PeekOver(UP + 1), p.Under(0.6f));
      if (!K.Two2) yield break;
      K.Facing2(44);
      yield return 0.35f;
      // and now both of them, at the same moment
      p.P.eyes = z.P.eyes = "sly";
      yield return 0.6f;
      yield return K.Duet(l, l.Windup(1), r.Windup(1));
      if (!K.Two2) yield break;
      l.Lift();
      r.Lift();
      float top = fl - 23 * u, g = 1000 * s, v0 = (float)Math.Sqrt(2 * g * 23 * u);
      t0 = Now;
      float T = v0 / g;
      bool seen = false;
      while (Now - t0 < T + 0.75) {
        float e1 = Math.Min(T, (float)(Now - t0));
        foreach (Buddy b in both) {
          b.Y = fl - v0 * e1 + g * e1 * e1 / 2;
          b.P.a0 = b.P.a1 = 1.5f;
          b.P.f0 = b.P.f1 = 0;
          b.P.turn = 50;
          if (Now - t0 > T * 0.75f) b.P.eyes = "big";
          if (Now - t0 > T) {
            b.P.a0 = b.P.a1 = 2.3f;
            b.Y = top + 0.5f * b.u * Sin2(Now * 30);
          }
        }
        if (!seen && Now - t0 > T) {
          seen = true;
          foreach (Buddy b in both) {
            Buddy b1 = b;
            b.q.v += 9;
            K.At(b, delegate {
              PFx f = K.Fx("bang", b1.Head.x, b1.Head.y - 3 * u);
              f.life = 0.6f;
            });
          }
        }
        if (l.surf != "wall" || r.surf != "wall") yield break;
        yield return null;
      }
      foreach (Buddy b in both) {
        int away = b == l ? -1 : 1;
        b.Drop0(away * 95 * s, -60 * s);
        b.tumble = true;
        b.av = away * 330;
      }
      while (l.surf == "air" || r.surf == "air") yield return null;
      yield return K.Duet(l, l.Recover(0), r.Recover(0));
      if (!K.Two2) yield break;
      P.eyes = o.P.eyes = "swirl";
      yield return 0.9f;
      P.eyes = o.P.eyes = null;
      yield return 0.3f;
      K.Facing2(44);
      yield return K.Duet(l, l.Giggle(1.4f), r.Giggle(1.3f));
      if (!K.Two2) yield break;
      // away with it. Both of them push as hard as they can. It does not move at all
      p.P.eyes = z.P.eyes = "grumpy";
      yield return 0.6f;
      yield return K.Duet(l, l.Go(mid - 12.8f * u, "walk"), r.Go(mid + 12.8f * u, "walk"));
      if (!K.Two2) yield break;
      K.Facing2(50);
      t0 = Now;
      while (Now - t0 < 3.0) {
        float e1 = (float)(Now - t0);
        p.Shoves(e1);
        z.Shoves(e1 + 0.24f);
        w.tilt = 1.3f * Sin2(e1 * 11) * Math.Min(1, e1);
        if (!K.Two2) yield break;
        yield return null;
      }
      w.tilt = 0;
      p.Easy();
      z.Easy();
      yield return K.Duet(p, p.Wipe(), z.Sigh());
      if (!K.Two2) yield break;
      yield return 0.3f;
      // how is the other one getting on? Oh
      Co look = new Co();
      look.Start(K.Of(p, p.PeekOver(UP + 2)));
      t0 = Now;
      while (look.Step(Now) || Now - t0 < 1.3) {
        z.Shoves((float)(Now - t0));
        w.tilt = ps * Math.Abs(1.5f * Sin2((Now - t0) * 9));
        if (z.surf != "ground" || p.surf != "ground" && p.surf != "air") yield break;
        yield return null;
      }
      w.tilt = 0;
      z.Easy();
      if (!K.Two2) yield break;
      p.P.turn = 14;
      yield return 0.3f;
      p.P.eyes = "star";
      p.q.v += 4;
      yield return 0.8f;
      p.P.eyes = null;
      Co sigh = new Co();
      sigh.Start(K.Of(z, z.Sigh()));
      Co round = new Co();
      round.Start(K.Of(p, p.Go(mid - ps * 30 * u, "trot")));
      while (round.Step(Now) | sigh.Step(Now)) {
        if (!K.Two2) yield break;
        yield return null;
      }
      // a word without words: you there, me here, and all in the same direction
      p.dir = ps;
      p.P.turn = 44;
      z.dir = -ps;
      z.P.turn = 40;
      z.P.eyes = "big";
      yield return 0.55f;
      p.P.a1 = 1.4f;
      p.P.f1 = 2.6f;
      yield return 0.5f;
      p.P.a1 = p.P.f1 = 0;
      yield return K.Of(p, p.Nod(1));
      if (!K.Two2) yield break;
      z.P.eyes = "happy";
      yield return K.Of(z, z.Nod(2));
      if (!K.Two2) yield break;
      z.dir = ps;
      yield return 0.3f;
      yield return K.Of(p, p.Go(mid - ps * 28 * u, "walk"));
      if (!K.Two2) yield break;
      p.dir = ps;
      t0 = Now;
      while (Now - t0 < 2.2) {
        float e1 = (float)(Now - t0);
        p.Shoves(e1);
        z.Shoves(e1 + 0.24f);
        w.tilt = ps * (4.5f * Ease(e1 / 2.2f) + 0.8f * Sin2(e1 * 13));
        if (!K.Two2) yield break;
        yield return null;
      }
      w.tilt = ps * Math.Max(2, Math.Abs(w.tilt));
      foreach (Buddy b in both) {
        b.Easy();
        b.P.turn = 50;
        b.P.eyes = "big";
        b.P.a0 = b.P.a1 = 2.2f;
        b.q.v += 5;
      }
      yield return TipOver(w, ps, fl, 24, null);
      if (!K.Two2) yield break;
      foreach (Buddy b in both) b.Hop(7);
      while (l.surf == "air" || r.surf == "air") yield return null;
      if (!K.Two2) yield break;
      yield return 0.9f;
      p.Easy();
      z.Easy();
      yield return K.Duet(p, p.Hooray(2), z.Hooray(2));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Beside(mid, 14, "walk"));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Pack(w));
      if (!K.Two2) yield break;
      yield return AtLast(p, z, "wall.point");
      if (!K.Two2) yield break;
      yield return TapPaws(p, z);
    } else if (way == 1) {
      // he goes round. The other one looks over it once more
      z.P.eyes = "sly";
      yield return 0.5f;
      Co a = new Co(), b1 = new Co();
      a.Start(K.Of(z, z.Go(mid + ps * 31 * u, "walk")));
      t0 = Now;
      bool up = false;
      while (a.Step(Now) || b1.On) {
        z.P.eyes = "sly";
        z.P.hip = 2.2f;
        if (!up && Now - t0 > 0.4) {
          up = true;
          b1.Start(K.Of(p, p.PeekOver(UP + 3)));
        }
        b1.Step(Now);
        if (z.surf != "ground" || p.surf != "ground" && p.surf != "air") yield break;
        yield return null;
      }
      z.P.hip = 3;
      if (!K.Two2) yield break;
      p.dir = -ps;
      z.dir = -ps;
      z.P.turn = 44;
      p.P.turn = 40;
      yield return K.Of(p, p.Wonder(1.1f));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Go(p.X + ps * 14.5f * u, "sneak"));
      if (!K.Two2) yield break;
      z.dir = -ps;
      z.P.turn = 44;
      z.P.eyes = "sly";
      for (int i = 0; i < 2; i++) {
        z.P.a1 = 1.2f;
        z.P.f1 = 3;
        yield return 0.12f;
        p.q.v -= 1.5f;
        z.P.f1 = 1.4f;
        yield return 0.18f;
      }
      z.P.a1 = z.P.f1 = 0;
      p.P.eyes = null;
      p.P.lx = ps;
      yield return 0.6f;
      if (!K.Two2) yield break;
      z.SayX("wall.boo");
      p.P.eyes = "big";
      p.q.v += 12;
      p.P.lx = 0;
      K.At(p, delegate {
        PFx f = K.Fx("bang", p.Head.x, p.Head.y - 3 * u);
        f.life = 0.5f;
      });
      yield return 0.1f;
      p.Lift();
      yield return K.Of(p, p.Sky(mid - ps * 20 * u, fl, 30, delegate(float k) {
        p.flail = 1;
        p.P.a0 = p.P.a1 = 2.2f;
        p.P.eyes = "big";
      }));
      if (p.surf != "wall") yield break;
      p.Down1(IntPtr.Zero, 7);
      p.P.a0 = p.P.a1 = 0;
      p.dir = ps;
      p.P.turn = 44;
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Giggle(1.5f));
      if (!K.Two2) yield break;
      // so now they are where they were, only the other way round. And where is he? He climbs up to have a look
      p.P.eyes = "grumpy";
      yield return 0.6f;
      p.P.turn = 14;
      p.P.eyes = "sly";
      yield return 0.6f;
      yield return K.Of(z, z.Go(mid + ps * 12.5f * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = -ps;
      z.P.turn = 46;
      yield return K.Of(z, z.Windup(0.9f));
      if (!K.Two2) yield break;
      z.Lift();
      float hx = mid + ps * 11.2f * u, hy = fl - 16.5f * u;
      yield return K.Of(z, z.Arc(delegate { return new V(hx, hy); }, 3 * u, 0.42f));
      if (z.surf != "wall") yield break;
      z.q.v -= 4;
      Action hang = delegate {
        float e2 = (float)(Now - t0);
        z.X = hx;
        z.Y = hy + 0.35f * u * Sin2(e2 * 2.6);
        z.dir = -ps;
        z.P.turn = 50;
        z.P.a0 = z.P.a1 = 2.3f;
        z.P.f0 = z.P.f1 = 0.4f;
        z.P.lean = 1.5f * Sin2(e2 * 2.1);
        z.P.tuck = 0.15f + 0.15f * Math.Abs(Sin2(e2 * 3.7));
      };
      t0 = Now;
      a = new Co();
      a.Start(K.Of(p, Wait(0.7)));
      bool gone = false;
      // the one he is looking for comes round to him from behind
      while (true) {
        float e2 = (float)(Now - t0);
        hang();
        z.P.eyes = null;
        z.P.ly = 0.6f;
        z.P.lx = -ps * (Sin2(e2 * 1.7) > 0 ? 0.9f : 0.2f);
        if (!a.Step(Now)) {
          if (gone) break;
          gone = true;
          a.Start(K.Of(p, p.Go(mid + ps * 26.5f * u, "walk")));
        }
        p.P.eyes = "sly";
        if (z.surf != "wall" || p.surf != "ground") yield break;
        yield return null;
      }
      p.dir = -ps;
      p.P.turn = 46;
      p.P.ly = -0.9f;
      p.P.eyes = null;
      for (int i = 0; i < 2; i++) {
        t0 = Now - 1.7 * i;
        double until = Now + 0.75;
        while (Now < until) {
          hang();
          z.P.lx = i == 0 ? -ps * 0.9f : ps * 0.2f;
          z.P.ly = i == 0 ? 0.7f : -0.3f;
          p.P.lx = z.P.lx;
          if (z.surf != "wall" || p.surf != "ground") yield break;
          yield return null;
        }
      }
      p.P.lx = -0.5f * ps;
      p.P.ly = -0.8f;
      p.SayX("wall.look");
      double w0 = Now;
      while (Now - w0 < 2.1) {
        hang();
        z.P.lx = -ps * 0.9f;
        z.P.ly = 0.6f;
        if (Now - w0 > 1.2) z.P.turn = ((int)((Now - w0) * 7)) % 2 == 0 ? 62 : 40;
        if (z.surf != "wall" || p.surf != "ground") yield break;
        yield return null;
      }
      // one moment
      w0 = Now;
      while (Now - w0 < 0.8) {
        hang();
        z.P.lx = 0;
        z.P.ly = 0;
        z.P.eyes = "big";
        if (z.surf != "wall") yield break;
        yield return null;
      }
      w0 = Now;
      while (Now - w0 < 0.7) {
        hang();
        z.dir = ps;
        z.P.turn = 40;
        z.P.ly = 0.8f;
        z.P.lx = ps * 0.8f;
        z.P.eyes = "big";
        if (z.surf != "wall") yield break;
        yield return null;
      }
      K.At(z, delegate {
        PFx f = K.Fx("bang", z.Head.x, z.Head.y - 3 * u);
        f.life = 0.5f;
      });
      z.q.v += 10;
      z.P.tuck = 0;
      z.P.a0 = z.P.a1 = 1.9f;
      z.P.lx = z.P.ly = 0;
      z.Drop0(-ps * 6 * s, -90 * s);
      z.flail = 1;
      while (z.surf == "air") {
        z.P.eyes = "big";
        yield return null;
      }
      z.P.a0 = z.P.a1 = z.P.f0 = z.P.f1 = 0;
      p.P.ly = p.P.lx = 0;
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Topple(-1));
      if (!K.Two2) yield break;
      z.P.eyes = "x";
      p.P.eyes = "big";
      yield return 0.9f;
      z.P.eyes = "happy";
      yield return K.Duet(p, p.Giggle(1.8f), Wait(1.0));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.GetUp());
      if (!K.Two2) yield break;
      z.Easy();
      yield return K.Of(z, z.Giggle(0.9f));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Beside(mid, 14, "walk"));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Pack(w));
      if (!K.Two2) yield break;
      yield return AtLast(p, z, "wall.point");
      if (!K.Two2) yield break;
      yield return K.Hug2();
    } else {
      // he waits with his back to it. The other one would like to know what is behind it
      p.dir = ps;
      p.P.turn = 14;
      Co a = new Co();
      a.Start(K.Of(p, p.Whistle(60)));
      z.dir = ps;
      z.P.turn = 44;
      t0 = Now;
      while (Now - t0 < 1.0) {
        a.Step(Now);
        if (!K.Two2) yield break;
        yield return null;
      }
      Co b1 = new Co();
      b1.Start(K.Of(z, z.Raps(2)));
      while (b1.Step(Now)) {
        a.Step(Now);
        if (!K.Two2) yield break;
        yield return null;
      }
      b1.Start(K.Of(z, z.PeekOver(UP + 1)));
      while (b1.Step(Now)) {
        a.Step(Now);
        if (p.surf != "ground") yield break;
        yield return null;
      }
      if (!K.Two2) yield break;
      b1.Start(K.Of(z, z.Go(mid - ps * 11.5f * u, "walk")));
      while (b1.Step(Now)) {
        a.Step(Now);
        if (!K.Two2) yield break;
        yield return null;
      }
      z.dir = ps;
      z.P.turn = 50;
      t0 = Now;
      while (Now - t0 < 2.4) {
        a.Step(Now);
        float e1 = (float)(Now - t0);
        z.Shoves(e1);
        w.tilt = ps * Math.Max(0, 1.6f * Sin2(e1 * 13) * Math.Min(1, e1 * 0.6f));
        if (!K.Two2) yield break;
        yield return null;
      }
      // it is moving. It is moving a lot
      z.Easy();
      z.P.turn = 50;
      z.P.eyes = "big";
      z.q.v += 6;
      w.tilt = ps * 2;
      yield return TipOver(w, ps, fl, 35, delegate {
        a.Step(Now);
        z.P.a0 = z.P.a1 = 2.3f;
      });
      if (!K.Two2) yield break;
      z.Hop(8);
      t0 = Now;
      while (Now - t0 < 1.7) {
        a.Step(Now);
        if (z.surf == "ground") {
          z.P.a0 = z.P.a1 = 2.1f;
          z.P.bx = 0.25f * Sin2(Now * 60);
        }
        if (p.surf != "ground") yield break;
        yield return null;
      }
      a.Stop();
      z.P.bx = 0;
      p.P.mouth = null;
      p.P.bx = p.P.ly = p.P.lx = 0;
      if (!K.Two2) yield break;
      // hm? Is something the matter?
      p.dir = -ps;
      p.P.turn = 40;
      p.P.eyes = null;
      yield return 0.7f;
      if (!K.Two2) yield break;
      p.SayX("wall.window");
      yield return 2.2f;
      z.P.eyes = "swirl";
      yield return 0.6f;
      if (!K.Two2) yield break;
      z.P.a0 = z.P.a1 = 0;
      z.dir = ps;
      yield return K.Of(z, z.Topple(-1));
      p.P.eyes = "big";
      yield return 1.0f;
      if (!K.Two2) yield break;
      // bricks in front of him. Bricks behind him. Bricks all round
      // nobody stands in it any more: they walk in front of it now
      p.P.eyes = null;
      p.P.turn = 12;
      p.P.ly = 0.9f;
      yield return 0.8f;
      p.P.lx = 1;
      yield return 0.6f;
      p.P.lx = -1;
      yield return 0.6f;
      p.P.lx = 0;
      p.P.ly = -0.9f;
      yield return 0.8f;
      p.P.ly = 0.9f;
      yield return 0.6f;
      p.P.ly = 0;
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Gasp());
      if (!K.Two2) yield break;
      p.P.eyes = "big";
      yield return 0.5f;
      p.dir = ps;
      p.P.turn = 40;
      yield return K.Of(p, p.Windup(0.8f));
      if (!K.Two2) yield break;
      p.Lift();
      float ox = Cl(mid + ps * 56 * u, mon.Min, mon.Max);
      yield return K.Of(p, p.Sky(ox, fl, 9, delegate(float k) {
        p.P.a0 = p.P.a1 = 1.9f;
        p.P.eyes = "big";
      }));
      if (p.surf != "wall" || !p.Down1(IntPtr.Zero, 4)) yield break;
      p.P.a0 = p.P.a1 = 0;
      if (w.front != null) w.front.front = false;
      // he looks back at the hole he stood in. Now his knees go soft too
      yield return 0.4f;
      p.dir = -ps;
      p.P.turn = 44;
      p.P.eyes = "big";
      p.P.ly = 0.5f;
      yield return 1.1f;
      p.P.ly = 0;
      p.P.eyes = "swirl";
      t0 = Now;
      while (Now - t0 < 1.3) {
        float e1 = (float)(Now - t0);
        p.P.lean = 8 * Sin2(e1 * 5) * Math.Min(1, e1 * 1.5f);
        p.P.hip = 3 - 0.8f * Ease(e1 / 1.3f);
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.lean = 0;
      p.P.hip = 3;
      yield return K.Of(p, p.Topple(-1));
      if (!K.Two2) yield break;
      p.P.eyes = "x";
      yield return 0.8f;
      z.P.eyes = "half";
      yield return 0.5f;
      yield return K.Of(z, z.GetUp());
      if (!K.Two2) yield break;
      z.Easy();
      z.dir = ps;
      z.P.turn = 44;
      yield return 0.4f;
      z.P.eyes = "big";
      yield return 0.5f;
      yield return K.Of(z, z.Windup(1));
      if (!K.Two2) yield break;
      z.Lift();
      yield return K.Of(z, z.Sky(p.X - ps * 15.5f * u, fl, 15, delegate(float k) {
        z.P.a0 = z.P.a1 = 2.1f;
        z.P.eyes = "big";
      }));
      if (z.surf != "wall" || !z.Down1(IntPtr.Zero, 5)) yield break;
      z.P.a0 = z.P.a1 = 0;
      if (!K.Two2) yield break;
      z.dir = ps;
      z.P.turn = 46;
      // some air for him
      t0 = Now;
      while (Now - t0 < 1.8) {
        float e1 = (float)(Now - t0);
        z.P.eyes = "sad";
        z.P.lean = 8;
        z.P.a1 = 1.3f + 0.6f * Sin2(e1 * 17);
        z.P.f1 = 2.4f;
        if (Chance(0.1))
          K.At(z, delegate {
            V h = z.Hand(1);
            PFx f = K.Fx("dust", h.x, h.y);
            f.vx = ps * Rnd(30, 60) * s;
            f.drag = 2;
            f.life = 0.4f;
          });
        if (e1 > 1.2f) p.P.eyes = "half";
        if (!K.Two2) yield break;
        yield return null;
      }
      z.Easy();
      yield return K.Of(p, p.GetUp());
      if (!K.Two2) yield break;
      p.Easy();
      K.Facing2(44);
      z.P.eyes = "happy";
      yield return 0.5f;
      yield return K.Hug2();
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Beside(mid, 14, "trot"));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Pack(w));
      if (!K.Two2) yield break;
      yield return AtLast(p, z, "wall.point");
    }
    P.eyes = o.P.eyes = null;
    yield return 0.3f;
  }

  // ================= the cannon =================
  // he sits in the barrel: only the eyes look out. f = how far out (units along the barrel)
  void InBarrel(Thing c, float f) {
    float el = c.q.a * 0.01745f;
    int d = c.dir;
    float th = (90 - c.q.a) * 0.01745f, px0 = c.x + d * U((-c.q.b * 3.75f) + f * Cos2(el)), py0 =
        c.y - U(11.75f + f * Sin2(el)), up = 7.5f * u;
    X = px0 + d * up * Sin2(th);
    Y = py0 + up * (1 - Cos2(th));
    dir = d;
    P.lean = 90 - c.q.a;
    P.turn = 26;
    P.a0 = P.a1 = 0.6f;
    P.tuck = 1;
  }
  // the tub, far away, a look back (that far?), and back he comes. d = which way the cannon points
  IEnumerator TubOut(Thing t, int d, float back) {
    yield return Go(t.x - d * 24 * u, "run");
    if (!OnSurf) yield break;
    dir = d;
    yield return Unpack(t);
    if (!OnSurf) yield break;
    dir = -d;
    yield return Gauge(1.3f);
    if (!OnSurf) yield break;
    yield return Go(back, "run");
  }
  // his cannon. Red. With gold. He is very fond of it
  IEnumerator CannonOut(Thing c, int d) {
    yield return Unpack(c);
    if (!OnSurf) yield break;
    yield return Dusting();
    if (!OnSurf) yield break;
    P.turn = 44;
    dir = c.x >= X ? 1 : -1;
    yield return Admire(c.x, c.y - 12 * u);
    if (!OnSurf) yield break;
    yield return Go(c.x - d * 36 * u, "walk");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 44;
  }
  // he works the barrel up or down until it stands at "to" degrees. The one inside goes with it
  IEnumerator Crank(Buddy p, Buddy z, Thing c, Action hold, float to, float sec) {
    float from = c.q.a;
    double t0 = Now;
    while (Now - t0 < sec) {
      float e1 = (float)(Now - t0);
      c.q.a = Lerp(from, to, Ease(e1 / sec));
      hold();
      z.P.turn = 46;
      z.P.lean = 7;
      z.P.hip = 2.5f + 0.4f * Sin2(e1 * 14);
      z.P.a1 = 1.2f + 0.5f * Sin2(e1 * 14);
      z.P.f1 = 2.6f;
      if (p.surf != "wall" || z.surf != "ground") yield break;
      yield return null;
    }
    c.q.a = to;
    hold();
    z.P.lean = 0;
    z.P.hip = 3;
    z.P.a1 = z.P.f1 = 0;
  }
  // up to the back end of it with a candle, very long arm, and away again
  IEnumerator LightIt(Thing c, int d) {
    P.turn = 40;
    yield return Fetch(1, "candle");
    hold[1].a = 1;
    dir = d;
    P.turn = 44;
    P.a1 = 1.1f;
    P.f1 = 2;
    yield return 0.3f;
    yield return Go(c.x - d * 22.5f * u, "sneak");
    if (!OnSurf) yield break;
    dir = d;
    P.lean = 9;
    P.a1 = 1.1f;
    P.f1 = 3;
    P.eyes = "half";
    yield return 0.55f;
    P.lean = 0;
    backwards = true;
    yield return Go(c.x - d * 36 * u, "run");
    backwards = false;
    dir = d;
    P.turn = 40;
  }
  // everything big back into its suitcase
  IEnumerator PutAway(Thing t, float gap, string g) {
    if (t.gone || !OnSurf) yield break;
    yield return Beside(t.x, gap, g);
    if (!OnSurf || t.gone) yield break;
    yield return 0.2f;
    yield return Pack(t);
    if (!OnSurf) yield break;
    yield return Dusting();
  }
  // the helmet lies there somewhere
  IEnumerator HatUp(Thing h) {
    if (h == null || h.gone || !OnSurf) yield break;
    yield return Beside(h.x, 12, "trot");
    if (!OnSurf || h.gone) yield break;
    P.lean = 8;
    yield return 0.15f;
    P.lean = 0;
    yield return Grab(h);
    if (Has(1) == null) yield break;
    P.a1 = 1.2f;
    P.f1 = 2;
    yield return 0.4f;
    yield return Stow(1);
  }
  // 0 right into the tub, 1 nothing. Both look into it, 2 it kicks. The one who lit it flies, the other one walks
  public IEnumerator D_Cannon() {
    yield return K.MeetUp(26 * u, "walk");
    if (!K.Two2) yield break;
    Buddy o = K.B;
    int way = K.DuoWay(3);
    Buddy p = Chance(0.5) ? this : o, z = p == this ? o : this;
    Buddy[] both = { p, z };
    float fl = mon.ground, a = K.GroundMin(), b = K.GroundMax(), len = Math.Min(140 * u, b - a - 62 * u);
    int d = p.X <= z.X ? 1 : -1;
    if ((d > 0 ? b - z.X : z.X - a) < len * 0.6f) d = -d;
    float cx = Cl((X + o.X) / 2 - d * len * 0.3f, a + (d > 0 ? 48 * u : len + 14 * u),
        b - (d > 0 ? len + 14 * u : 48 * u)), tx = cx + d * len;
    double t0;
    // somebody would like to fly. Properly
    K.Facing2(40);
    P.eyes = o.P.eyes = null;
    yield return 0.3f;
    yield return K.Of(p, p.Think(1.4f));
    if (!K.Two2) yield break;
    K.Facing2(40);
    p.P.eyes = "star";
    p.q.v += 5;
    p.SayX("cannon.idea");
    yield return 0.7f;
    z.P.eyes = "big";
    yield return 1.7f;
    if (!K.Two2) yield break;
    yield return K.Of(z, z.Gulp());
    z.P.eyes = "happy";
    yield return K.Of(z, z.Nod(2));
    if (!K.Two2) yield break;
    P.eyes = o.P.eyes = null;
    Thing c = z.Put("cannon", cx, 1);
    c.dir = d;
    c.py = 0;
    c.Facing(d * 90);
    c.grow = 0.02f;
    c.q.a = 12;
    Thing tub = p.Put("tub", tx, 1);
    tub.dir = 1;
    tub.grow = 0.02f;
    tub.q.a = 0.85f;
    yield return K.Duet(z, z.CannonOut(c, d), p.TubOut(tub, d, cx + d * 33 * u));
    if (!K.Two2) yield break;
    // the helmet, then the salute, then in with him
    Spring kick = new Spring(0);
    c.onTick = delegate(Thing t) { t.q.b = Cl(kick.To(0, 1.8f, 0.5f, K.dtNow), -0.4f, 1.5f); };
    p.dir = -d;
    p.P.turn = 30;
    yield return K.Of(p, p.Don("hardhat"));
    if (!K.Two2) yield break;
    p.dir = -d;
    z.dir = d;
    foreach (Buddy q0 in both) {
      q0.P.turn = 34;
      q0.P.eyes = "half";
      q0.P.a1 = 2.0f;
      q0.P.f1 = 1.5f;
      q0.P.q = 0.05f;
    }
    yield return 1.1f;
    foreach (Buddy q0 in both) {
      q0.P.a1 = q0.P.f1 = 0;
      q0.P.q = 0;
      q0.P.eyes = null;
    }
    yield return 0.25f;
    if (!K.Two2) yield break;
    yield return K.Of(p, p.Windup(1));
    if (!K.Two2) yield break;
    p.Lift();
    const float IN = 9.5f;
    yield return K.Of(p, p.Sky(cx + d * U(27), fl - U(20), 6, delegate(float k) { p.P.lean = -20 * k; }));
    if (p.surf != "wall") yield break;
    float hx = p.X, hy = p.Y;
    t0 = Now;
    while (Now - t0 < 0.26) {
      float k = Ease((float)(Now - t0) / 0.26f);
      p.InBarrel(c, Lerp(26, IN, k));
      float ix = p.X, iy = p.Y;
      p.X = Lerp(hx, ix, Math.Min(1, k * 1.6f));
      p.Y = Lerp(hy, iy, Math.Min(1, k * 1.6f));
      if (p.surf != "wall") yield break;
      yield return null;
    }
    p.P.eyes = "big";
    kick.v = 2;
    p.K.At(p, delegate { K.Puff(cx + d * U(16), fl - U(12), d, s); });
    // where does it point? Too high. Too low. That is it
    Action hold = delegate { p.InBarrel(c, IN + 0.4f * Sin2(Now * 3)); };
    Func<bool> off = delegate { return p.surf != "wall" || z.surf != "ground"; };
    yield return Along(Wait(0.7), hold);
    if (off()) yield break;
    p.P.eyes = null;
    yield return Along(K.Of(z, z.Go(cx - d * 23 * u, "walk")), hold);
    if (off()) yield break;
    z.dir = d;
    yield return Crank(p, z, c, hold, 66, 1.2f);
    if (off()) yield break;
    p.P.eyes = "big";
    yield return Along(K.Of(z, z.Gauge(1.0f)), hold);
    if (off()) yield break;
    yield return Crank(p, z, c, hold, 6, 1.0f);
    if (off()) yield break;
    p.P.eyes = "swirl";
    yield return Along(K.Of(z, z.Gauge(0.7f)), hold);
    if (off()) yield break;
    yield return Along(K.Of(z, z.NoNo()), hold);
    if (off()) yield break;
    z.dir = d;
    yield return Crank(p, z, c, hold, 42, 1.0f);
    if (off()) yield break;
    p.P.eyes = null;
    yield return Along(K.Of(z, z.Nod(2)), hold);
    if (off()) yield break;
    p.SayX("cannon.ready");
    yield return Along(Wait(2.5), hold);
    if (off()) yield break;
    // a little fire at the back
    Co cz = new Co();
    cz.Start(K.Of(z, z.LightIt(c, d)));
    while (cz.Step(Now)) {
      hold();
      p.P.eyes = Now % 2 < 1.6 ? null : "closed";
      if (off()) yield break;
      yield return null;
    }
    Func<V> breech = delegate {
      float e1 = c.q.a * 0.01745f;
      return new V(c.x - d * U(12.8f * Cos2(e1) + c.q.b * 3.75f), c.y - U(11.75f - 12.8f * Sin2(e1)));
    };
    t0 = Now;
    double sp = 0;
    float fuse = way == 1 ? 2.0f : 1.6f;
    bool blew = false;
    while (Now - t0 < fuse) {
      float e1 = (float)(Now - t0);
      if (Now > sp) {
        sp = Now + 0.05;
        V bp = breech();
        K.At(z, delegate {
          PFx f = K.Fx("crumb", bp.x, bp.y);
          f.vx = -d * Rnd(10, 90) * s;
          f.vy = -Rnd(20, 130) * s;
          f.g = 300 * s;
          f.life = Rnd(0.2, 0.4);
          f.col = Ink.H(Pick("#FFE27A", "#FF9A4A", "#FFFFFF"));
        });
      }
      hold();
      if (!blew && e1 > 0.35f) {
        blew = true;
        z.Empty(1);
        V hc = z.Hand(1);
        K.At(z, delegate {
          PFx f = K.Fx("smoke", hc.x, hc.y);
          f.vy = -20 * s;
          f.life = 0.6f;
          f.px = e;
        });
      }
      if (blew) {
        z.P.eyes = "closed";
        z.P.a0 = z.P.a1 = 2.0f;
        z.P.hip = 2.3f;
      }
      p.P.eyes = "strain";
      p.P.bx = 0.2f * Sin2(Now * 50);
      if (off()) yield break;
      yield return null;
    }
    p.P.bx = 0;
    Action bang = delegate {
      V mz = new V(c.x + d * U(21 * Cos2(c.q.a * 0.01745f)), c.y - U(11.75f + 21 * Sin2(c.q.a * 0.01745f)));
      kick.x = 1.3f;
      kick.v = 3;
      K.At(z, delegate {
        for (int i = 0; i < 12; i++) {
          PFx f = K.Fx("smoke", mz.x + Rnd(-3, 3) * u, mz.y + Rnd(-3, 3) * u);
          f.vx = d * Rnd(20, 170) * s;
          f.vy = -Rnd(0, 110) * s;
          f.drag = 2;
          f.life = Rnd(0.6, 1.3);
          f.px = e;
        }
        K.Spark(mz.x, mz.y, 10);
        PFx g1 = K.Fx("ring", mz.x, mz.y);
        g1.life = 0.4f;
        g1.size = 1.8f;
        K.Dust(c.x, fl, 9, s);
      });
    };
    float outX = tx + d * 19 * u;
    if (outX > b || outX < a) outX = tx - d * 19 * u;
    Thing hat = null;
    if (way == 0) {
      // bang
      bang();
      z.q.v -= 6;
      z.VX = -d * 60 * s;
      z.P.a0 = z.P.a1 = 0;
      z.P.hip = 3;
      z.P.eyes = "big";
      p.P.eyes = "happy";
      p.P.tuck = 0;
      float r0 = p.P.lean * d;
      p.P.lean = 0;
      p.tumble = true;
      p.av = 0;
      p.rot.Snap(r0);
      int turns = 1;
      Co fly = new Co();
      fly.Start(K.Of(p, p.Sky(tx, fl - U(6), 42, delegate(float k) {
        p.rot.x = r0 + d * (360 * turns + 180 - r0 * d) * Ease(k);
        p.av = 0;
        p.P.a0 = p.P.a1 = 2.4f;
        p.P.eyes = k < 0.6f ? "happy" : "closed";
      })));
      while (fly.Step(Now)) {
        z.LookAt(p.X, p.Y, false);
        if (z.surf != "ground") yield break;
        yield return null;
      }
      p.tumble = false;
      if (p.surf != "wall") yield break;
      p.costume = "";
      p.rot.x = 0;
      p.Sploosh(tub, 1.7f);
      tub.q.a = 0.5f;
      p.q.v -= 6;
      hat = p.Air("hat:hardhat", tx, fl - U(12), 2);
      hat.Throw(-d * 46 * s, -300 * s, -d * 300);
      Co run = new Co();
      t0 = Now;
      bool ran = false;
      while (Now - t0 < 1.0 || run.On) {
        float e1 = (float)(Now - t0);
        if (!ran && e1 > 0.5f) {
          ran = true;
          run.Start(K.Of(z, z.Go(tx - d * 25 * u, "run")));
        }
        if (ran) run.Step(Now);
        p.P.turn = 0;
        p.P.eyes = e1 < 0.9f ? "closed" : "happy";
        p.P.tuck = 0.6f;
        p.P.a0 = p.P.a1 = 0;
        p.InTub(tub, e1 < 0.5f ? 5 * (1 - e1 * 2) : 0.5f * Sin2(e1 * 5));
        z.P.eyes = e1 < 0.5f ? "big" : "star";
        if (off()) yield break;
        yield return null;
      }
      // from him: full marks
      z.dir = d;
      z.P.turn = 40;
      z.P.a0 = z.P.a1 = 2.3f;
      z.SayX("cannon.ten");
      t0 = Now;
      while (Now - t0 < 2.4) {
        p.InTub(tub, 0.5f * Sin2(Now * 5));
        z.P.eyes = "happy";
        if (Now - t0 > 0.5) {
          p.P.a1 = 1.9f;
          p.P.f1 = 1 + 0.6f * Sin2(Now * 12);
        }
        if (off()) yield break;
        yield return null;
      }
      z.P.a0 = z.P.a1 = 0;
      z.P.eyes = null;
      p.P.a1 = p.P.f1 = 0;
      // and a small fountain, for all who have come
      p.P.turn = 14;
      p.P.q = 0.1f;
      t0 = Now;
      while (Now - t0 < 1.7) {
        float e1 = (float)(Now - t0);
        p.InTub(tub, 0.5f * Sin2(Now * 5));
        p.P.eyes = "closed";
        p.P.ly = -0.7f;
        if (e1 > 0.5f) {
          p.P.mouth = "o";
          p.P.q = 0.1f - 0.12f * (e1 - 0.5f);
          V m = p.OnBody(3, -9.5f);
          K.At(p, delegate {
            PFx f = K.Fx("drop", m.x, m.y);
            f.vx = p.dir * Rnd(24, 40) * s;
            f.vy = -Rnd(190, 230) * s;
            f.g = 620 * s;
            f.life = 0.75f;
          });
          z.P.eyes = "happy";
        }
        if (off()) yield break;
        yield return null;
      }
      p.P.mouth = null;
      p.P.q = 0;
      p.P.ly = 0;
      yield return K.Of(p, p.FromTub(tub, outX, fl, IntPtr.Zero, true));
      if (!K.Two2) yield break;
      p.costume = null;
      yield return K.Of(z, z.HatUp(hat));
      if (!K.Two2) yield break;
      K.Facing2(30);
      yield return K.Duet(p, p.Bow(), z.Bow());
      if (!K.Two2) yield break;
    } else if (way == 1) {
      // pff
      V b0 = breech();
      K.At(z, delegate {
        PFx f = K.Fx("smoke", b0.x, b0.y);
        f.vy = -30 * s;
        f.life = 1.1f;
        f.px = e;
      });
      t0 = Now;
      while (Now - t0 < 1.8) {
        hold();
        float e1 = (float)(Now - t0);
        p.P.eyes = e1 < 0.8f ? "closed" : e1 < 1.2f ? "wink" : null;
        z.P.eyes = e1 < 1.0f ? "closed" : null;
        if (e1 > 1.0f) {
          z.P.a0 = z.P.a1 = 0;
          z.P.hip = 3;
        }
        if (off()) yield break;
        yield return null;
      }
      // he looks at the back of it. He looks at the front of it
      cz.Start(K.Of(z, z.Go(cx - d * 25 * u, "sneak")));
      while (cz.Step(Now)) {
        hold();
        if (off()) yield break;
        yield return null;
      }
      z.dir = d;
      z.P.turn = 46;
      z.P.lean = 11;
      z.P.ly = 0.4f;
      yield return Along(Wait(0.9), hold);
      if (off()) yield break;
      z.P.lean = 0;
      z.P.ly = 0;
      yield return Along(K.Of(z, z.Shrug()), hold);
      if (off()) yield break;
      cz.Start(K.Of(z, z.Go(cx + d * 44 * u, "walk")));
      while (cz.Step(Now)) {
        hold();
        p.P.eyes = null;
        if (off()) yield break;
        yield return null;
      }
      z.dir = -d;
      z.P.turn = 44;
      // out he comes again. Plop
      t0 = Now;
      while (Now - t0 < 0.8) {
        hold();
        p.P.eyes = "half";
        if (off()) yield break;
        yield return null;
      }
      p.P.tuck = 0;
      p.P.lean = 0;
      p.Drop0(d * 45 * s, -30 * s);
      while (p.surf == "air") yield return null;
      if (!K.Two2) yield break;
      p.q.v -= 7;
      p.K.At(p, delegate { K.Dust(p.X, fl, 5, s); });
      yield return 0.5f;
      yield return K.Duet(p, p.Go(cx + d * 32 * u, "walk"), z.Go(cx + d * 48 * u, "walk"));
      if (!K.Two2) yield break;
      p.dir = z.dir = -d;
      p.P.turn = z.P.turn = 44;
      yield return 0.4f;
      t0 = Now;
      while (Now - t0 < 0.6) {
        c.q.a = 42 - 34 * Ease((float)(Now - t0) / 0.6f);
        yield return null;
      }
      p.P.eyes = z.P.eyes = null;
      yield return K.Duet(p, p.Go(cx + d * 28 * u, "sneak"), z.Go(cx + d * 45 * u, "sneak"));
      if (!K.Two2) yield break;
      p.dir = z.dir = -d;
      p.P.lean = z.P.lean = 11;
      p.P.eyes = "half";
      p.P.lx = z.P.lx = -d;
      yield return 1.1f;
      if (!K.Two2) yield break;
      p.P.lean = z.P.lean = 0;
      p.P.lx = z.P.lx = 0;
      p.P.eyes = null;
      yield return K.Of(p, p.Raps(2));
      if (!K.Two2) yield break;
      yield return 0.9f;
      Co s0 = new Co(), s1 = new Co();
      s0.Start(K.Of(p, p.Shrug()));
      s1.Start(K.Of(z, z.Shrug()));
      t0 = Now;
      while (Now - t0 < 0.62) {
        s0.Step(Now);
        s1.Step(Now);
        if (!K.Two2) yield break;
        yield return null;
      }
      s0.Stop();
      s1.Stop();

      bang();
      foreach (Buddy q0 in both) {
        q0.Easy();
        q0.dir = -d;
        q0.P.turn = 30;
        q0.skin = global::Skin.Of("soot");
        q0.P.lean = -8;
        q0.P.lx = 0;
        q0.P.eyes = "big";
        q0.P.a0 = q0.P.a1 = 1.8f;
        q0.P.splay = 1;
        q0.VX = d * 90 * s;
        q0.q.v += 6;
      }
      p.costume = "";
      hat = p.Air("hat:hardhat", p.X, p.Head.y, 2);
      hat.Throw(d * 100 * s, -420 * s, d * 500);
      yield return 0.25f;
      foreach (Buddy q0 in both) {
        q0.VX = 0;
        q0.P.a0 = q0.P.a1 = 0;
        q0.P.splay = 0;
        q0.P.lean = 0;
      }
      yield return 1.4f;
      if (!K.Two2) yield break;
      K.Facing2(40);
      P.eyes = o.P.eyes = "big";
      yield return 0.8f;
      z.SayX("cannon.works");
      yield return 2.3f;
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.SootOff(), z.SootOff());
      p.costume = null;
      if (!K.Two2) yield break;
      K.Facing2(40);
      yield return K.Duet(p, p.Giggle(1.4f), z.Giggle(1.2f));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.HatUp(hat));
      if (!K.Two2) yield break;
    } else {
      // it goes off all right. Only backwards
      c.onTick = null;
      c.q.b = 0;
      bang();
      float vb = -d * 520 * s;
      float x9 = Cl(cx - d * 95 * u, a + 22 * u, b - 22 * u);
      p.P.tuck = 0;
      p.P.lean = 0;
      p.P.eyes = "big";
      p.Drop0(d * 70 * s, -90 * s);
      z.P.eyes = "x";
      z.Lift();
      z.P.lean = 0;
      z.P.hip = 3;
      t0 = Now;
      while (Now - t0 < 3 && Math.Abs(vb) > 12 * s) {
        float dt = K.dtNow;
        vb *= Math.Max(0, 1 - 1.5f * dt);
        if ((c.x - x9) * d < 26 * u) vb *= Math.Max(0, 1 - 7 * dt);
        c.x += vb * dt;
        if ((c.x - x9) * d < 0) {
          c.x = x9;
          vb = 0;
        }
        if (z.surf != "wall") yield break;
        z.X = c.x - d * 15 * u;
        z.Y = fl - 4 * u - 1.5f * u * Math.Abs(Sin2(Now * 25));
        z.dir = d;
        z.P.turn = 50;
        z.P.lean = 16;
        z.P.a0 = z.P.a1 = 1.6f;
        z.P.splay = 1;
        z.flail = 0.7f;
        if (Chance(0.6))
          K.At(z, delegate { K.Puff(c.x + d * 12 * u, fl, d, s); });
        if (p.surf == "ground") {
          p.P.eyes = "big";
          p.dir = -d;
          p.P.turn = 40;
        }
        yield return null;
      }
      // and he goes on alone
      if (z.surf != "wall") yield break;
      z.P.splay = 0;
      z.P.lean = 0;
      z.Drop0(-d * 150 * s, -330 * s);
      z.tumble = true;
      z.av = -d * 480;
      z.P.eyes = "big";
      while (z.surf == "air" || p.surf == "air") yield return null;
      yield return K.Of(z, z.Recover(0));
      if (!K.Two2) yield break;
      z.P.eyes = "swirl";
      p.dir = -d;
      p.P.turn = 40;
      p.P.eyes = null;
      yield return 1.2f;
      if (!K.Two2) yield break;
      z.P.eyes = null;
      z.dir = d;
      // he looks at the tub. He looks at his feet. Well
      p.dir = d;
      p.P.turn = 44;
      yield return 0.9f;
      p.P.turn = 6;
      p.P.ly = 0.8f;
      yield return 0.8f;
      p.P.ly = 0;
      p.P.eyes = "half";
      yield return 0.8f;
      p.P.eyes = null;
      yield return K.Of(p, p.Go(tx - d * 18 * u, "trot"));
      if (!K.Two2) yield break;
      Co back = new Co();
      back.Start(K.Of(z, z.Go(tx - d * 26 * u, "run")));
      yield return K.Of(p, p.Windup(0.5f));
      if (!K.Two2) yield break;
      p.Lift();
      Co over1 = new Co();
      over1.Start(K.Of(p, p.Sky(tx, fl - U(6), 7, delegate(float k) { p.P.a0 = p.P.a1 = 1.8f; })));
      while (over1.Step(Now)) {
        back.Step(Now);
        if (off()) yield break;
        yield return null;
      }
      if (p.surf != "wall") yield break;
      p.Sploosh(tub, 1.0f);
      tub.q.a = 0.7f;
      t0 = Now;
      bool said = false;
      while (back.Step(Now) || Now - t0 < 3.0) {
        p.P.turn = 0;
        p.P.tuck = 0.6f;
        p.P.eyes = "happy";
        p.InTub(tub, 0.5f * Sin2(Now * 5));
        p.P.a0 = p.P.a1 = Now - t0 < 1.6 ? 2.3f : 0;
        if (!said && Now - t0 > 0.5) {
          said = true;
          p.SayX("cannon.wow");
        }
        if (off()) yield break;
        yield return null;
      }
      // the other one has something to say to that. With water
      z.dir = d;
      z.P.turn = 44;
      z.P.eyes = "grumpy";
      t0 = Now;
      while (Now - t0 < 1.1) {
        p.InTub(tub, 0.5f * Sin2(Now * 5));
        p.P.turn = -34 * d * p.dir;
        if (off()) yield break;
        yield return null;
      }
      z.P.eyes = "sly";
      yield return Along(Wait(0.5), delegate { p.InTub(tub, 0.5f * Sin2(Now * 5)); });
      if (off()) yield break;
      for (int i = 0; i < 3; i++) {
        z.P.a1 = 0.7f;
        z.P.f1 = 3;
        z.P.lean = 9;
        yield return Along(Wait(0.13), delegate { p.InTub(tub, 0.5f * Sin2(Now * 5)); });
        if (off()) yield break;
        z.P.a1 = 1.9f;
        z.P.lean = 2;
        K.At(z, delegate {
          for (int j = 0; j < 9; j++) {
            PFx f = K.Fx("drop", tx - d * U(8), fl - U(10));
            f.vx = d * Rnd(20, 110) * s;
            f.vy = -Rnd(120, 230) * s;
            f.g = 700 * s;
            f.life = Rnd(0.4, 0.7);
          }
        });
        p.P.eyes = "closed";
        p.q.v -= 3;
        yield return Along(Wait(0.3), delegate { p.InTub(tub, 0.5f * Sin2(Now * 5)); });
        if (off()) yield break;
      }
      z.Easy();
      z.P.eyes = "happy";
      p.P.eyes = "happy";
      t0 = Now;
      while (Now - t0 < 1.4) {
        p.InTub(tub, 0.5f * Sin2(Now * 5));
        p.P.q = 0.05f * Sin2(Now * 34);
        z.P.q = 0.05f * Sin2(Now * 31);
        if (off()) yield break;
        yield return null;
      }
      p.P.q = z.P.q = 0;
      z.P.eyes = null;
      yield return K.Of(p, p.FromTub(tub, outX, fl, IntPtr.Zero, true));
      if (!K.Two2) yield break;
      yield return K.Of(p, p.HatOff(null));
      if (!K.Two2) yield break;
      p.costume = null;
    }
    // each one takes care of his own thing, and then they shake on it
    P.eyes = o.P.eyes = null;
    c.onTick = null;
    c.q.b = 0;
    yield return K.Duet(p, p.PutAway(tub, 18, "walk"), z.PutAway(c, 27, way == 2 ? "run" : "trot"));
    if (!K.Two2) yield break;
    yield return K.MeetUp(44 * u, "trot");
    if (!K.Two2) yield break;
    if (way == 1) yield return K.Hug2();
    else yield return TapPaws(p, z);
    P.eyes = o.P.eyes = null;
    yield return 0.3f;
  }
}
