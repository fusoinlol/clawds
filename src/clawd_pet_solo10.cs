// Clawd the desktop pet: stories he plays alone, fourth batch, second part: a rock guitar, blocks that fall from above, a small robot.
// Each one is a small film: how it begins, the first tries, the big moment (another one each time), what comes of it, and he clears it
// away himself. How they are made: see clawd_pet_solo1.cs. The things are in clawd_pet_box10.cs. What he says: clawd_pet_words_play3.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= rock =================
  void AxeOn() {
    P.prop = "axe";
    P.a0 = 1.0f;
    P.f0 = 2.4f;
    P.a1 = 0.5f;
    P.f1 = 2.2f;
  }
  void AxeOff() {
    if (P.prop == "axe") P.prop = null;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
  }
  // the big strum: the paw goes up, stays there, comes down
  IEnumerator Chord(float hold) {
    P.a1 = 2.5f;
    P.f1 = 0.4f;
    P.lean = -8;
    P.hip = 3;
    yield return hold;
    P.a1 = 0.3f;
    P.f1 = 2.2f;
    P.lean = 9;
    P.hip = 2.4f;
    q.v -= 3;
  }
  // turns the big knob, click by click
  IEnumerator Knob(Thing am, int to, float gap) {
    P.a1 = 2.1f;
    P.f1 = 2.6f;
    P.ly = -0.5f;
    P.lean = 5;
    int step = to > am.q.n ? 1 : -1;
    bool odd = false;
    while (am.q.n != to) {
      am.q.n += step;
      odd = !odd;
      P.f1 = odd ? 2.0f : 2.7f;
      am.tilt = odd ? 1 : -1;
      if (!OnSurf || am.gone) yield break;
      yield return gap;
    }
    am.tilt = 0;
    P.a1 = P.f1 = 0;
    P.ly = 0;
    P.lean = 0;
  }
  // the loudspeaker: every push makes its cloth jump out and swing back, and the whole box jumps with it
  class Speaker {
    public readonly Spring cone = new Spring(0);
    public float jump;
  }
  Speaker Loud(Thing am) {
    Speaker z = new Speaker();
    am.onTick = delegate(Thing t) {
      t.q.a = Cl(z.cone.To(0, 5.5f, 0.16f, K.dtNow), 0, 1.2f);
      z.jump *= (float)Math.Exp(-K.dtNow * 5);
      t.tilt = z.jump > 0.05f ? 5 * z.jump * Sin2(Now * 60) : 0;
    };
    return z;
  }
  void Push(Thing am, Speaker z, float how) {
    z.cone.v += 34 * how;
    z.jump = how;
    V m = am.At(9, -7.8f, 0);
    K.At(this, delegate {
      for (int i = 0; i < 2; i++) {
        PFx f = K.Fx("ring", m.x, m.y);
        f.life = 0.3f + 0.16f * i;
        f.size = (0.8f + 0.9f * i) * how;
        f.col = Ink.H(i == 0 ? "#FFE07A" : "#FFFFFF");
      }
    });
  }
  void Notes(V m, int n, float dirx) {
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("note", m.x + Rnd(-3, 3) * u, m.y + Rnd(-4, 4) * u);
        f.vx = dirx * Rnd(30, 150) * s;
        f.vy = -Rnd(10, 90) * s;
        f.drag = 1.2f;
        f.life = Rnd(0.8, 1.5);
        f.size = Rnd(0.8, 1.4);
      }
    });
  }
  // 0 the first chord blows him across the floor, 1 it was not plugged in, and then everything comes at once, 2 a string winds him up
  public IEnumerator S_Amp() {
    if (!OnSurf) yield break;
    int way = Way(3);
    yield return RoomFor(way == 0 ? 86 : 34, way == 1 ? 96 : 42);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y;
    IntPtr on = winH;
    double t0;
    // for the time being he plays on nothing
    P.turn = 20;
    P.eyes = "closed";
    P.a0 = 1.0f;
    P.f0 = 2.4f;
    yield return For(2.6, delegate(float k) {
      P.a1 = 0.7f + 0.45f * Sin2(k * 44);
      P.f1 = 2.1f;
      P.lean = 7 * Sin2(k * 22);
      P.hip = 2.7f + 0.3f * Math.Abs(Cos2(k * 22));
    });
    if (!OnSurf) yield break;
    P.lean = 0;
    P.hip = 3;
    P.a1 = 2.2f;
    yield return 0.5f;
    P.eyes = null;
    P.ly = 0.7f;
    P.a1 = 0.6f;
    yield return 0.8f;
    P.ly = 0;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.eyes = "star";
    SayX("amp.idea");
    yield return 2.2f;
    P.eyes = null;
    if (!OnSurf) yield break;
    // the box. Its knob goes up to ten
    float ax = X + d * 27 * u;
    Thing am = Put("amp", ax, 0);
    am.dir = -d;
    am.Facing(-d * am.view);
    Speaker sp = Loud(am);
    yield return Unpack(am);
    if (!OnSurf || am.gone) yield break;
    float gx = ax - d * 13 * u;
    // whoever looks closely sees it now. He does not
    Thing pl = null;
    if (way == 1) {
      pl = Air("plug", ax + d * 15 * u, fl, 0);
      pl.dir = d;
      pl.tilt = 0;
      RopeOn(ax_(am, pl.x), new V(pl.x, pl.y - u), 17 * u, 11);
      rope.cable = true;
      leash = true;
      float ex = pl.x;
      pl.onTick = delegate(Thing t) { Cable(am, t); };
      Poof(ex, fl, 3);
    }
    yield return Go(gx, "walk");
    if (!OnSurf || am.gone) yield break;
    dir = d;
    P.turn = 44;
    yield return Knob(am, 3, 0.16f);
    if (!OnSurf || am.gone) yield break;
    am.q.b = way == 1 ? 0 : 1;
    yield return 0.5f;
    P.eyes = "half";
    yield return 0.6f;
    yield return Knob(am, 10, 0.06f);
    if (!OnSurf || am.gone) yield break;
    P.eyes = "sly";
    dir = d;
    P.turn = 14;
    LookCursor(true);
    yield return 1.0f;
    P.lx = P.ly = 0;
    P.eyes = null;
    // and now the other thing
    yield return Go(ax - d * 31 * u, "walk");
    if (!OnSurf || am.gone) yield break;
    dir = -d;
    P.turn = 128;
    P.a1 = 0.2f;
    P.f1 = -1.6f;
    yield return 0.3f;
    AxeOn();
    q.v += 5;
    P.turn = 30;
    P.eyes = "cool";
    yield return 0.7f;
    Strumlet();
    yield return 0.35f;
    P.a0 = 1.3f;
    yield return 0.2f;
    P.a0 = 1.0f;
    yield return 0.6f;
    if (!OnSurf || am.gone) yield break;

    if (way == 0) {
      yield return Chord(1.3f);
      if (!OnSurf || am.gone) yield break;
      Push(am, sp, 1);
      Notes(am.At(8, -8, 0), 9, -d);
      Gust(9, -d);
      float xa = X, xb = Cl(X - d * 50 * u, SurfMin() + 6 * u, SurfMax() - 6 * u);
      P.eyes = "big";
      roll = (float)Math.Round(rot.x / 360) * 360 + 86 * dir;
      act.prio = 2;
      Lift();
      double nx = 0;
      t0 = Now;
      while (Now - t0 < 0.85) {
        float k = (float)((Now - t0) / 0.85);
        X = Lerp(xa, xb, 1 - (1 - k) * (1 - k));
        Y = fl - 11 * u * Sin2(k * 3.14159) - u * (1 - k);
        flail = 0.8f;
        P.a1 = 2.3f;
        if (Now > nx) {
          nx = Now + 0.04;
          Gust(1, -d);
        }
        if (surf != "wall") yield break;
        yield return null;
      }
      flail = 0;
      P.a1 = 0.5f;
      Y = fl;
      if (!Down1(on, 7)) yield break;
      act.prio = 1;
      Poof(X, fl, 8);
      xa = X;
      xb = Cl(X - d * 15 * u, SurfMin(), SurfMax());
      t0 = Now;
      while (Now - t0 < 0.6) {
        float k = (float)((Now - t0) / 0.6);
        X = Lerp(xa, xb, 1 - (1 - k) * (1 - k));
        if (Chance(0.6))
          K.At(this, delegate { K.Puff(X, fl, d, s); });
        if (!OnSurf) yield break;
        yield return null;
      }
      yield return 1.3f;
      P.eyes = "swirl";
      yield return 0.6f;
      yield return GetUp();
      if (!OnSurf || am.gone) yield break;
      P.eyes = "big";
      P.turn = 20;
      yield return 0.8f;
      P.ly = 0.8f;
      yield return 0.6f;
      P.ly = 0;
      P.eyes = "star";
      SayX("amp.wow");
      yield return 2.4f;
      P.eyes = null;
      if (!OnSurf || am.gone) yield break;
      // again! No. Not like that again
      yield return Go(gx - d * 2 * u, "run");
      if (!OnSurf || am.gone) yield break;
      dir = d;
      P.turn = 44;
      P.a1 = 0.5f;
      P.f1 = 2.2f;
      yield return 0.6f;
      P.eyes = "half";
      P.lx = -0.6f * d;
      yield return 0.6f;
      P.lx = 0;
      P.eyes = null;
      yield return Knob(am, 1, 0.12f);
      if (!OnSurf || am.gone) yield break;
      yield return 0.3f;
      yield return Go(ax - d * 22 * u, "walk");
      if (!OnSurf || am.gone) yield break;
      dir = -d;
      yield return SitDown(false);
      P.turn = 20;
      AxeOn();
      P.eyes = "closed";
      yield return 0.5f;
      t0 = Now;
      nx = 0;
      int n = 0;
      while (Now - t0 < 7.2) {
        float e1 = (float)(Now - t0);
        P.lean = 4 * Sin2(e1 * 2.6);
        if (Now > nx) {
          nx = Now + (n % 4 == 3 ? 0.9 : 0.45);
          n++;
          P.a1 = n % 2 == 0 ? 0.35f : 0.7f;
          q.v -= 1.2f;
          sp.cone.v += 3;
          Notes(am.At(8, -8, 0), 1, -d * 0.3f);
        }
        if (!OnSurf || am.gone) yield break;
        yield return null;
      }
      P.lean = 0;
      K.At(this, delegate {
        PFx f = K.Fx("heart", Head.x, Head.y - 3 * u);
        f.vy = -22 * s;
        f.life = 1.3f;
      });
      yield return 0.9f;
      P.eyes = null;
      yield return StandUp();
      if (!OnSurf || am.gone) yield break;
      // one very small one of the other kind. For the road
      P.turn = 14;
      P.eyes = "sly";
      LookCursor(true);
      yield return 0.9f;
      P.lx = P.ly = 0;
      yield return Chord(0.7f);
      Push(am, sp, 0.25f);
      Notes(am.At(8, -8, 0), 1, -d);
      yield return 0.5f;
      Easy1();
      P.eyes = "happy";
      yield return 0.8f;
      P.eyes = null;
      yield return Bow();
    } else if (way == 1) {
      // nothing. Harder. Nothing
      yield return Chord(1.2f);
      if (!OnSurf || am.gone) yield break;
      yield return 1.1f;
      P.eyes = "big";
      Easy1();
      P.ly = 0.8f;
      yield return 0.8f;
      P.ly = 0;
      P.eyes = null;
      for (int i = 0; i < 4; i++) {
        yield return Chord(0.12f);
        yield return 0.13f;
      }
      if (!OnSurf || am.gone) yield break;
      Easy1();
      yield return 0.7f;
      P.lx = d;
      P.turn = 14;
      yield return 0.8f;
      P.lx = 0;
      yield return Chord(0.9f);
      P.a0 = 1.5f;
      yield return 1.0f;
      if (!OnSurf || am.gone) yield break;
      Easy1();
      P.eyes = "half";
      yield return 0.6f;
      yield return Go(gx, "walk");
      if (!OnSurf || am.gone) yield break;
      dir = d;
      P.turn = 44;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.7f;
        yield return 0.13f;
        P.a1 = 1.1f;
        am.tilt = 3 * d;
        yield return 0.09f;
      }
      P.a1 = 0.5f;
      yield return 0.5f;
      P.eyes = null;
      yield return Go(ax + d * 26 * u, "walk");
      if (!OnSurf || am.gone || pl.gone) yield break;
      dir = -d;
      P.turn = 44;
      P.ly = 0.8f;
      P.lean = 7;
      yield return 0.9f;
      P.lean = 0;
      P.ly = 0;
      P.turn = 10;
      P.eyes = "half";
      LookCursor(true);
      yield return 0.8f;
      P.blush = true;
      SayX("amp.plug");
      yield return 2.4f;
      P.blush = false;
      P.lx = P.ly = 0;
      if (!OnSurf || am.gone || pl.gone) yield break;
      // now where does it go? This floor has more than enough power
      P.eyes = null;
      dir = -d;
      P.turn = 44;
      AxeOff();
      yield return GrabPlug(am, pl);
      if (!OnSurf || am.gone) yield break;
      P.lx = 0.8f;
      yield return 0.5f;
      P.lx = -0.8f;
      yield return 0.5f;
      P.lx = 0;
      P.ly = 0.9f;
      yield return 0.8f;
      q.v += 5;
      P.eyes = "star";
      yield return 0.5f;
      P.a1 = 2.0f;
      P.ly = 0;
      yield return 0.35f;
      P.eyes = "strain";
      P.a1 = 0.3f;
      P.f1 = 2.6f;
      P.lean = 14;
      P.hip = 2.1f;
      q.v -= 6;
      V h1 = Hand(1);
      NoLeash();
      pl.End();
      stuff.Remove(pl);
      Thing pd = Air("plug", h1.x, fl, 1);
      pd.dir = 1;
      pd.tilt = 90;
      pd.y = fl - U(2.2f);
      pd.fall = false;
      RopeOn(ax_(am, pd.x), pd.At(-2.4f, -1.2f, 0), 17 * u, 11);
      rope.cable = true;
      leash = true;
      pd.onTick = delegate(Thing t) { Cable(am, t); };
      K.At(this, delegate { K.Spark(h1.x, fl - u, 9, Ink.H("#FFE07A")); });
      am.q.b = 1;
      yield return 0.25f;
      P.lean = 0;
      P.hip = 3;
      P.a1 = P.f1 = 0;
      P.eyes = "big";
      yield return 0.9f;
      if (!OnSurf || am.gone) yield break;
      // it has not forgotten a single one
      am.dir = d;
      Easy1();
      P.turn = 30;
      yield return 0.5f;
      dir = -d;
      float lim = Cl(X + d * 32 * u, SurfMin(), SurfMax());
      for (int i = 0; i < 7; i++) {
        bool end = i == 6;
        Push(am, sp, end ? 1.1f : 0.6f);
        Notes(am.At(8, -8, 0), end ? 14 : 6, d);
        Gust(end ? 7 : 3, d);
        P.eyes = "strain";
        P.lean = 16;
        P.a0 = P.a1 = 1.3f;
        P.f0 = P.f1 = 2.0f;
        float xa = X, xb = d > 0 ? Math.Min(lim, X + 4.4f * u) : Math.Max(lim, X - 4.4f * u);
        yield return For(end ? 0.7 : 0.24, delegate(float k) {
          X = Lerp(xa, xb, 1 - (1 - k) * (1 - k));
          if (Chance(0.3))
            K.At(this, delegate { K.Puff(X, fl, -d, s); });
        });
        if (!OnSurf || am.gone) yield break;
        if (i == 0 || i == 5) yield return 0.25f;
      }
      P.lean = 0;
      yield return Topple(-1);
      P.eyes = "swirl";
      yield return 1.4f;
      P.eyes = "star";
      SayX("amp.all");
      yield return 2.5f;
      if (!OnSurf) yield break;
      P.eyes = null;
      yield return GetUp();
      if (!OnSurf || am.gone) yield break;
      yield return 0.3f;
      P.turn = 128;
      P.a1 = 0.2f;
      P.f1 = -1.6f;
      yield return 0.3f;
      AxeOn();
      P.turn = 30;
      P.eyes = "cool";
      yield return 0.5f;
      dir = -d;
      yield return Chord(0.9f);
      Push(am, sp, 0.3f);
      Notes(am.At(8, -8, 0), 3, d);
      yield return 0.9f;
      Easy1();
      P.eyes = null;
      if (!OnSurf || am.gone || pd.gone) yield break;
      // out with it again. It sits tight
      P.turn = 128;
      P.a1 = 0.2f;
      P.f1 = -1.6f;
      yield return 0.28f;
      AxeOff();
      q.v -= 2;
      yield return 0.2f;
      yield return Go(pd.x + d * 10.5f * u, "walk");
      if (!OnSurf || am.gone || pd.gone) yield break;
      dir = -d;
      P.turn = 44;
      P.a1 = 1.0f;
      P.f1 = 2.7f;
      P.lean = 9;
      yield return 0.35f;
      for (int i = 0; i < 2; i++) {
        P.eyes = "strain";
        yield return For(0.55, delegate(float k) {
          P.lean = 6 - 20 * k + 2 * Sin2(k * 50);
          P.hip = 2.4f;
        });
        P.lean = 6;
        P.hip = 3;
        yield return 0.3f;
        if (!OnSurf || am.gone || pd.gone) yield break;
      }
      P.eyes = "strain";
      P.lean = -16;
      float px = pd.x, py = pd.y;
      am.q.b = 0;
      K.At(this, delegate { K.Spark(px, fl - u, 7, Ink.H("#FFE07A")); });
      Poof(px, fl, 4);
      P.a1 = 2.2f;
      P.f1 = 1.0f;
      P.hip = 3;
      q.v += 5;
      V jack = ax_(am, px);
      yield return For(0.55, delegate(float k) {
        pd.tilt = 90 + 540 * k;
        pd.x = Lerp(px, jack.x, k * k);
        pd.y = Lerp(py, jack.y, k * k) - 15 * u * Sin2(k * 3.14159);
      });
      NoLeash();
      if (!pd.gone) {
        pd.End();
        stuff.Remove(pd);
      }
      am.tilt = 4 * d;
      Poof(jack.x, jack.y, 3);
      yield return 0.1f;
      am.tilt = 0;
      P.a1 = P.f1 = 0;
      P.lean = 0;
      P.eyes = null;
      yield return 0.6f;
      yield return Dusting();
    } else {
      // the thinnest of the six has had enough
      yield return Chord(1.1f);
      if (!OnSurf || am.gone) yield break;
      Push(am, sp, 0.6f);
      Notes(am.At(8, -8, 0), 4, -d);
      yield return 0.5f;
      P.eyes = "happy";
      for (int i = 0; i < 5; i++) {
        P.a1 = i % 2 == 0 ? 1.1f : 0.35f;
        P.lean = i % 2 == 0 ? -5 : 7;
        q.v -= 2;
        sp.cone.v += 8;
        Notes(am.At(8, -8, 0), 2, -d);
        yield return 0.24f;
        if (!OnSurf || am.gone) yield break;
      }
      P.eyes = "strain";
      yield return Chord(0.8f);
      Push(am, sp, 0.7f);
      Ding(OnBody(8, -5), "#E3E8F0");
      P.prop = null;
      Thing co = Air("coil", X, Y, 11);
      co.shadow = 0;
      co.dir = 1;
      Worn(co);
      co.onTick = delegate(Thing z) {
        Worn(z);
        z.q.b *= (float)Math.Exp(-K.dtNow * 4);
      };
      P.a0 = P.a1 = P.f0 = P.f1 = 0;
      P.lean = 0;
      P.hip = 3;
      Thing ax1 = Put("axe", X - d * 15 * u, 0);
      ax1.dir = -d;
      ax1.y = fl - 9 * u;
      ax1.Throw(-d * 40 * s, -120 * s, 0);
      yield return For(0.7, delegate(float k) {
        co.q.a = 5 * k;
        P.turn = 20 + 1080 * Ease(k);
        P.eyes = "big";
        yaw.Snap(P.turn * dir);
      });
      P.turn = 20;
      yaw.Snap(20 * dir);
      co.q.a = 5;
      q.v += 3;
      yield return 0.9f;
      if (!OnSurf || co.gone) yield break;
      P.lx = 0.8f;
      yield return 0.4f;
      P.lx = -0.8f;
      yield return 0.4f;
      P.lx = 0;
      P.ly = 0.8f;
      yield return 0.6f;
      P.ly = 0;
      SayX("amp.string");
      yield return 2.5f;
      if (!OnSurf || co.gone) yield break;
      // he hops. He sounds. He hops again
      P.eyes = null;
      Hop(6);
      while (surf == "air") yield return null;
      if (!OnSurf || co.gone) yield break;
      Sounds(co, 1);
      yield return 0.9f;
      P.eyes = "big";
      yield return 0.4f;
      if (!OnSurf || co.gone) yield break;
      Hop(9);
      while (surf == "air") yield return null;
      if (!OnSurf || co.gone) yield break;
      Sounds(co, 1);
      P.eyes = "star";
      yield return 0.6f;
      int[] song = { 5, 5, 9, 5, 12, 10 };
      for (int i = 0; i < song.Length; i++) {
        P.eyes = "happy";
        VX = (i % 2 == 0 ? 1 : -1) * 36 * s;
        Hop(song[i]);
        while (surf == "air") yield return null;
        VX = 0;
        if (!OnSurf || co.gone) yield break;
        Sounds(co, song[i] > 8 ? 2 : 1);
        yield return song[i] > 8 ? 0.24f : 0.08f;
      }
      yield return 0.5f;
      P.eyes = null;
      yield return Bow();
      if (!OnSurf || co.gone) yield break;
      P.turn = 20;
      P.eyes = "strain";
      yield return Windup(0.5f);
      if (!OnSurf || co.gone) yield break;
      P.a0 = P.a1 = 1.5f;
      yield return For(0.9, delegate(float k) {
        co.q.a = 5 * (1 - Ease(k));
        P.turn = 20 - 1440 * Ease(k);
        yaw.Snap(P.turn * dir);
      });
      P.turn = 20;
      yaw.Snap(20 * dir);
      co.End();
      stuff.Remove(co);
      P.a0 = P.a1 = 0;
      Crumbs(X, Y - 6 * u, 5, 0.8f, "#C8D2E8", "#FFFFFF");
      yield return Dizzy(1.4);
      if (!OnSurf) yield break;
      P.turn = 30;
      // five are enough for a small goodbye
      if (!ax1.gone) {
        yield return Beside(ax1.x, 15, "walk");
        if (!OnSurf || ax1.gone) yield break;
        P.lean = 10;
        P.a1 = 1;
        P.f1 = 2.8f;
        yield return 0.2f;
        ax1.End();
        stuff.Remove(ax1);
        AxeOn();
        P.lean = 0;
        q.v += 3;
        yield return 0.6f;
        P.turn = 24;
        for (int i = 0; i < 5; i++) {
          P.a1 = 0.75f;
          yield return 0.16f;
          P.a1 = 0.35f;
          q.v -= 1.5f;
          Notes(OnBody(8, -5), 1, 0.2f);
          P.lx = 0.5f;
          yield return 0.3f;
        }
        P.lx = 0;
        yield return 0.3f;
        P.ly = 0.8f;
        P.eyes = "half";
        yield return 0.8f;
        P.ly = 0;
        P.eyes = "happy";
        yield return Chord(0.6f);
        if (!am.gone) Push(am, sp, 0.4f);
        Notes(OnBody(8, -5), 4, 0.3f);
        yield return 0.8f;
        P.eyes = null;
      }
    }
    // everything back
    if (!OnSurf || am.gone) yield break;
    if (P.prop == "axe") {
      P.turn = 128;
      P.a1 = 0.2f;
      P.f1 = -1.6f;
      yield return 0.28f;
      AxeOff();
      q.v -= 2;
      yield return 0.2f;
    }
    P.eyes = null;
    if (Math.Abs(am.x - X) > 26 * u) {
      yield return Go(am.x + (X < am.x ? -21 : 21) * u, "walk");
      if (!OnSurf || am.gone) yield break;
    }
    dir = am.x >= X ? 1 : -1;
    yield return PackTight(am);
  }
  // where the cable comes out: on the side of its plug
  V ax_(Thing am, float to) { return new V(am.x + (to > am.x ? 1 : -1) * U(10.2f), am.y - U(1.4f)); }
  // the cable between the amp and its plug, never longer than it has to be, so that it does not hang through the floor
  void Cable(Thing am, Thing t) {
    if (!leash || rope.p == null) return;
    rope.a = ax_(am, t.x);
    rope.b = t.At(-2.4f, -1.2f, 0);
    rope.pinB = true;
    RopeLen(Math.Max(3 * u, (rope.b - rope.a).Len * 1.02f));
  }
  void Easy1() {
    P.lean = 0;
    P.hip = 3;
    if (P.prop == "axe") {
      P.a0 = 1.0f;
      P.f0 = 2.4f;
      P.a1 = 0.5f;
      P.f1 = 2.2f;
    } else P.a0 = P.a1 = P.f0 = P.f1 = 0;
  }
  void Strumlet() {
    P.a1 = 0.75f;
    q.v -= 1;
  }
  void Sounds(Thing co, int n) {
    q.v -= 5;
    hip.v -= 14;
    co.q.b = 1;
    Notes(OnBody(0, -6), n, 0.25f * (Chance(0.5) ? 1 : -1));
    Ringing(X, Y - 6 * u, 1.1f, "#C8D2E8");
  }
  // the plug hops into his paw, its cable comes with it
  IEnumerator GrabPlug(Thing am, Thing pl) {
    yield return ReachFor(delegate { return new V(pl.x, pl.y - u); }, false);
    if (pl.gone) yield break;
    if (!got) yield return Miss(pl.x, pl.y);
    V h0 = Hand(1);
    float ox = pl.x - h0.x, oy = pl.y - h0.y;
    double t0 = Now;
    pl.fall = false;
    pl.onTick = delegate(Thing t) {
      float k = Ease(Cl((float)(Now - t0) / 0.25f, 0, 1));
      V h = Hand(1);
      t.x = h.x + Lerp(ox, 0, k);
      t.y = h.y + Lerp(oy, u, k);
      Cable(am, t);
    };
    yield return UpWith(false);
    P.lean = 0;
    P.hip = 3;
    yield return 0.12f;
  }

  // ================= blocks from above =================
  Blocks Piece(Blocks w, int kind, int turn, int col, float step) {
    Blocks p = new Blocks(this, w.x, w.y, w.dir, 2);
    p.heap = w;
    p.kind = kind;
    p.turn = turn;
    p.col = col;
    p.row = (int)((w.y - mon.scr.Top) / p.C) + 1;
    p.step = step;
    p.Shape();
    return p;
  }
  // it lies: from now on it belongs to the heap
  void Joins(Blocks w, Blocks p) {
    V m = p.Middle;
    w.Take(p);
    p.End();
    stuff.Remove(p);
    Poof(m.x, w.y - p.row * p.C, 5);
    q.v -= 3;
    hip.v -= 14;
    K.At(this, delegate {
      PFx f = K.Fx("ring", m.x, m.y);
      f.life = 0.22f;
      f.size = 0.9f;
      f.col = Color.White;
    });
  }
  // one comes down while he looks at it. near = from this row on it goes slowly, so that everybody can see where it will lie
  IEnumerator Comes(Blocks w, int kind, int turn, int col, float fast, float slow, int near) {
    Blocks p = Piece(w, kind, turn, col, fast);
    while (!p.landed) {
      if (p.gone || w.gone || !OnSurf) yield break;
      if (p.row < near) p.step = slow;
      V m = p.Middle;
      LookAt(m.x, m.y, false);
      if (P.eyes == null) P.eyes = "big";
      yield return null;
    }
    Joins(w, p);
    P.lx = P.ly = 0;
    P.eyes = null;
  }
  // whole rows: they light up a few times, then they go, from the middle outwards. also = he belongs to it
  IEnumerator Rows(Blocks w, bool also) {
    Skin sk = skin;
    for (int i = 0; i < 4; i++) {
      w.flash = true;
      if (also) skin = global::Skin.Of("white");
      yield return 0.13f;
      w.flash = false;
      if (also) skin = sk;
      yield return 0.12f;
      if (w.gone || !OnSurf) yield break;
    }
    w.flash = true;
    if (also) skin = global::Skin.Of("white");
    yield return 0.1f;
    float mid = (Blocks.W - 1) / 2f;
    if (w.wide > 0) mid = (w.wide - 1) / 2f;
    if (also) {
      skin = sk;
      away = true;
      Crumbs(X, Y - 7 * u, 14, 1.0f, "#FFFFFF", "#F2842B");
    }
    for (float r = 0.6f; r < 6; r += 1) {
      for (int i = w.c.Count - 1; i >= 0; i--)
        if (Math.Abs(w.c[i][0] - mid) < r) {
          V m = w.Mid(w.c[i]);
          int c0 = w.c[i][2];
          Crumbs(m.x, m.y, 2, 0.8f, "#FFFFFF", Blocks.COL[c0]);
          w.c.RemoveAt(i);
        }
      yield return 0.05f;
      if (w.gone) yield break;
    }
    w.flash = false;
  }
  // 0 he is the piece that was missing, 1 they do what he does, 2 they build him in
  public IEnumerator S_Blocks() {
    if (surf != "ground") yield break;
    int way = Way(3);
    yield return RoomFor(way == 1 ? 20 : 46, way == 1 ? 86 : way == 2 ? 62 : 46);
    if (surf != "ground") yield break;
    int d = dir;
    float fl = Y;
    double t0;
    float C = Blocks.Cell(this);
    P.turn = 20;
    yield return Stand(1.2);
    if (surf != "ground") yield break;
    X = (float)Math.Floor(X / this.e) * this.e;
    float x0 = X;
    Blocks w = new Blocks(this, way == 1 ? X + d * C * 1.5f : X - d * 5 * C, fl, d, 0);
    w.wide = way == 1 ? 8 : 10;
    if (way != 1) {
      // one falls to his left. One to his right. They fit
      yield return Comes(w, 5, 0, 0, 0.034f, 0.11f, 12);
      if (w.gone || !OnSurf) yield break;
      dir = -d;
      P.turn = 34;
      P.eyes = "big";
      yield return 0.8f;
      P.lean = 8;
      yield return 0.6f;
      P.lean = 0;
      P.eyes = null;
      P.turn = 14;
      SayX("blocks.what");
      yield return 2.3f;
      if (w.gone || !OnSurf) yield break;
      yield return Comes(w, 0, 0, 6, 0.03f, 0.1f, 11);
      if (w.gone || !OnSurf) yield break;
      dir = d;
      P.turn = 34;
      yield return 0.7f;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.4f;
        P.f1 = 1.0f;
        yield return 0.13f;
        P.f1 = 2.7f;
        yield return 0.09f;
        Ding(w.x + d * 6 * C, fl - C * 0.6f, "#BFE4FF");
      }
      P.a1 = P.f1 = 0;
      yield return 0.6f;
      if (w.gone || !OnSurf) yield break;
      yield return Comes(w, 5, 2, 1, 0.026f, 0.08f, 9);
      if (w.gone || !OnSurf) yield break;
      P.turn = 6;
      P.lx = -0.9f;
      yield return 0.5f;
      yield return Comes(w, 0, 0, 6, 0.024f, 0.07f, 8);
      if (w.gone || !OnSurf) yield break;
      P.turn = 0;
      P.lx = 0.9f;
      yield return 0.45f;
      P.lx = -0.9f;
      yield return 0.45f;
      P.lx = 0;
      P.eyes = null;
      P.ly = 0.7f;
      yield return 0.5f;
      P.ly = 0;
    }
    if (way == 0) {
      // two by two is free. And how wide is he?
      P.eyes = "big";
      P.a0 = P.a1 = 1.5f;
      q.v += 3;
      yield return 0.6f;
      P.a0 = P.a1 = 0;
      yield return 0.5f;
      SayX("blocks.me");
      yield return 2.5f;
      if (w.gone || !OnSurf) yield break;
      P.eyes = null;
      P.ly = -0.9f;
      yield return 0.8f;
      P.ly = 0;
      yield return Rows(w, true);
      if (w.gone || !OnSurf) yield break;
      w.End();
      stuff.Remove(w);
      yield return 1.7f;
      if (!OnSurf) yield break;
      // the next piece, please
      act.prio = 2;
      Lift();
      away = false;
      P.turn = 0;
      yaw.Snap(0);
      P.eyes = "big";
      P.a0 = P.a1 = 1.0f;
      int rows = (int)((fl - mon.scr.Top) / C) + 1, tn = 0;
      roll = 0;
      rot.x = 0;
      for (int r = rows; r > 0; r--) {
        Y = fl - r * C;
        P.ly = 0.9f;
        if (r == rows - 5 || r == rows - 9 || r == rows - 13 || r == rows - 17) {
          tn++;
          roll = 90 * tn * d;
          q.v += 3;
          P.eyes = tn < 3 ? "big" : "happy";
        }
        if (r < 9 && P.eyes != "strain") P.eyes = "strain";
        t0 = Now;
        float wait = r > 9 ? 0.085f : 0.12f;
        while (Now - t0 < wait) {
          X = x0;
          Y = fl - r * C;
          if (surf != "wall") yield break;
          yield return null;
        }
      }
      Y = fl;
      roll = float.NaN;
      rot.x = Wrap(rot.x);
      rot.v = 0;
      if (!Down1(IntPtr.Zero, 9)) yield break;
      act.prio = 1;
      Quake(X, fl, 0.8f);
      P.ly = 0;
      P.a0 = P.a1 = 0;
      yield return 0.06f;
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      Stars(4);
      P.eyes = "big";
      yield return 0.8f;
      P.lx = 0.9f;
      yield return 0.35f;
      P.lx = -0.9f;
      yield return 0.35f;
      P.lx = 0;
      P.eyes = "happy";
      SayX("blocks.back");
      yield return 2.6f;
      if (!OnSurf) yield break;
      // he would like to see the next one coming
      P.eyes = null;
      yield return Go(X + d * 15 * u, "sneak");
      if (!OnSurf) yield break;
      P.turn = 14;
      string hat0 = costume;
      yield return Don1("hardhat");
      if (!OnSurf) yield break;
      yield return Await(X, mon.scr.Top, 3.0f);
      if (!OnSurf) yield break;
      P.ly = -0.9f;
      P.eyes = "half";
      yield return 0.9f;
      P.ly = 0;
      P.eyes = null;
      yield return 0.5f;
      Thing cb = Air("cube", X + 2 * u, mon.scr.Top - 4 * u, 2);
      cb.q.n = 2;
      cb.dir = 1;
      cb.walls = true;
      bool hit = false;
      cb.onTick = delegate(Thing z) {
        if (!hit && z.y > Head.y && surf == "ground") {
          hit = true;
          z.y = Head.y;
          z.vy = -150 * s;
          z.vx = d * 74 * s;
          z.av = 380 * d;
          Bonk(0.8f);
        }
      };
      cb.Throw(0, 200 * s, 0);
      t0 = Now;
      while (!hit && Now - t0 < 3) yield return null;
      yield return 0.5f;
      P.eyes = "half";
      t0 = Now;
      while (!cb.rest && Now - t0 < 2) yield return null;
      if (!OnSurf || cb.gone) yield break;
      yield return 0.7f;
      P.eyes = null;
      yield return Beside(cb.x, 14, "walk");
      if (!OnSurf || cb.gone) yield break;
      P.lean = 8;
      P.ly = 0.6f;
      yield return 0.6f;
      P.lean = 0;
      P.ly = 0;
      yield return Hold2(cb);
      if (!OnSurf) yield break;
      P.turn = 14;
      P.eyes = "happy";
      yield return 1.2f;
      P.eyes = "wink";
      LookCursor(true);
      yield return 0.8f;
      P.lx = P.ly = 0;
      P.eyes = null;
      yield return StowHead();
      if (!OnSurf) yield break;
      costume = hat0;
      q.v += 2;
      yield return 0.3f;
    } else if (way == 1) {
      // a whole heap comes down beside him, neat and quick, with one column free
      yield return Comes(w, 6, 3, 0, 0.034f, 0.1f, 11);
      if (w.gone || !OnSurf) yield break;
      P.turn = 40;
      P.eyes = "big";
      yield return 0.7f;
      SayX("blocks.what");
      yield return 2.3f;
      if (w.gone || !OnSurf) yield break;
      int[][] rest = { new int[] { 3, 1, 1 }, new int[] { 1, 0, 6 }, new int[] { 0, 1, 3 }, new int[] { 5, 2, 0 },
          new int[] { 1, 0, 6 }, new int[] { 0, 1, 4 } };
      List<Blocks> fall = new List<Blocks>();
      int nx = 0;
      double nt = Now;
      while (nx < rest.Length || fall.Count > 0) {
        if (nx < rest.Length && Now > nt) {
          nt = Now + 0.62;
          fall.Add(Piece(w, rest[nx][0], rest[nx][1], rest[nx][2], 0.028f));
          nx++;
        }
        for (int i = 0; i < fall.Count; i++) {
          if (fall[i].gone || w.gone) yield break;
          if (fall[i].landed) {
            Joins(w, fall[i]);
            fall.RemoveAt(i--);
          }
        }
        if (fall.Count > 0) {
          V m = fall[0].Middle;
          LookAt(m.x, m.y, false);
        }
        P.eyes = "big";
        if (!OnSurf) yield break;
        yield return null;
      }
      P.lx = P.ly = 0;
      P.eyes = null;
      yield return 0.7f;
      P.lean = 7;
      P.lx = 0.8f * d;
      yield return 0.7f;
      P.lean = 0;
      P.lx = 0;
      // and then a long one. Halfway it stops, on the wrong side, and waits
      Blocks p = Piece(w, 0, 0, 0, 0.03f);
      Action look = delegate {
        V m = p.Middle;
        LookAt(m.x, m.y, false);
        if (p.row < 7) p.step = 9;
      };
      while (p.row > 16) {
        look();
        P.eyes = "big";
        if (p.gone || w.gone || !OnSurf) yield break;
        yield return null;
      }
      p.step = 1.6f;
      t0 = Now;
      while (Now - t0 < 1.7) {
        look();
        if (Now - t0 > 0.9) P.eyes = null;
        if (p.gone || w.gone || !OnSurf) yield break;
        yield return null;
      }
      P.a1 = 1.7f;
      P.f1 = 1.3f;
      yield return 0.4f;
      P.lean = 13;
      q.v += 2;
      yield return 0.12f;
      p.Move(1);
      yield return 0.5f;
      P.eyes = "big";
      P.lean = 0;
      P.a1 = P.f1 = 0;
      yield return 0.8f;
      if (p.gone || w.gone || !OnSurf) yield break;
      P.lean = -13;
      yield return 0.12f;
      p.Move(-1);
      yield return 0.6f;
      P.lean = 0;
      look();
      yield return 0.5f;
      P.eyes = "star";
      P.turn = 24;
      SayX("blocks.steer");
      yield return 2.4f;
      if (p.gone || w.gone || !OnSurf) yield break;
      P.eyes = null;
      P.turn = 40;
      // no further to that side, however much he leans
      for (int i = 0; i < 2; i++) {
        look();
        P.lean = -14 - 3 * i;
        P.eyes = i == 0 ? null : "strain";
        yield return 0.45f;
        P.lean = 0;
        yield return 0.18f;
      }
      P.eyes = null;
      yield return 0.3f;
      for (int i = 0; i < 3; i++) {
        look();
        P.lean = 13;
        yield return 0.1f;
        p.Move(1);
        yield return 0.24f;
        P.lean = 2;
        yield return 0.2f;
        if (p.gone || w.gone || !OnSurf) yield break;
      }
      P.lean = 0;
      look();
      P.eyes = "half";
      yield return 0.8f;
      P.lean = 9;
      yield return 0.3f;
      P.lean = -9;
      yield return 0.3f;
      P.lean = 0;
      P.eyes = null;
      Hop(9);
      yield return 0.12f;
      p.Turn();
      while (surf == "air") yield return null;
      if (p.gone || w.gone || !OnSurf) yield break;
      // it stands! He is so glad that he jumps. And now it lies again
      P.eyes = "happy";
      yield return 0.5f;
      P.a0 = P.a1 = 1.8f;
      Hop(13);
      yield return 0.12f;
      p.Turn();
      while (surf == "air") yield return null;
      P.a0 = P.a1 = 0;
      if (p.gone || w.gone || !OnSurf) yield break;
      look();
      P.eyes = "big";
      yield return 0.9f;
      P.eyes = "half";
      yield return 0.6f;
      Hop(8);
      yield return 0.12f;
      p.Turn();
      while (surf == "air") yield return null;
      if (p.gone || w.gone || !OnSurf) yield break;
      look();
      P.eyes = null;
      P.hip = 2.7f;
      yield return 0.7f;
      P.hip = 3;
      while (p.col < 5) {
        look();
        P.lean = 13;
        yield return 0.1f;
        p.Move(1);
        yield return 0.2f;
        P.lean = 2;
        yield return 0.16f;
        if (p.gone || w.gone || !OnSurf) yield break;
      }
      P.lean = 0;
      yield return Gauge(0.9f);
      if (p.gone || w.gone || !OnSurf) yield break;
      P.eyes = "strain";
      P.a0 = P.a1 = 2.3f;
      yield return 0.35f;
      P.a0 = P.a1 = 0.2f;
      P.hip = 1.9f;
      q.v -= 7;
      p.step = 0.012f;
      t0 = Now;
      while (!p.landed && Now - t0 < 3) {
        look();
        if (p.gone || w.gone || !OnSurf) yield break;
        yield return null;
      }
      Joins(w, p);
      P.hip = 3;
      Quake(w.x + d * 5.5f * C, fl, 1);
      yield return 0.05f;
      while (surf == "air") yield return null;
      P.lx = P.ly = 0;
      P.eyes = "big";
      if (w.gone || !OnSurf) yield break;
      yield return Rows(w, false);
      if (w.gone || !OnSurf) yield break;
      w.End();
      stuff.Remove(w);
      K.At(this, delegate {
        for (int i = 0; i < 40; i++) {
          PFx f = K.Fx("confetti", x0 + d * Rnd(10, 80) * u, fl - Rnd(4, 30) * u);
          f.vx = Rnd(-60, 60) * s;
          f.vy = -Rnd(60, 200) * s;
          f.g = 260 * s;
          f.drag = 1.2f;
          f.life = Rnd(1.2, 2.2);
        }
      });
      yield return Hooray(2);
      if (!OnSurf) yield break;
      P.eyes = "star";
      SayX("blocks.win");
      yield return 2.5f;
      P.eyes = null;
      if (!OnSurf) yield break;
      // does it work with everything now? He tries it with the mouse pointer
      LookCursor(true);
      yield return 0.7f;
      for (int i = 0; i < 2; i++) {
        P.lean = i == 0 ? 13 : -13;
        yield return 0.5f;
      }
      P.lean = 0;
      yield return 0.6f;
      P.lx = P.ly = 0;
      yield return Shrug();
      yield return Bow();
    } else {
      // and then the lid
      yield return Comes(w, 0, 0, 3, 0.03f, 0.13f, 12);
      if (w.gone || !OnSurf) yield break;
      P.turn = 0;
      P.ly = -0.9f;
      P.eyes = "big";
      yield return 0.9f;
      P.ly = 0;
      Action<float> lid = delegate(float v) { w.lift = (int)Math.Round(v); };
      P.hip = 2;
      yield return 0.12f;
      P.hip = 3.4f;
      q.v += 6;
      yield return 0.09f;
      Bonk(0.7f);
      P.hip = 3;
      Poof(X, fl - 2 * C, 4);
      lid(2);
      yield return 0.07f;
      lid(0);
      yield return 0.7f;
      P.eyes = null;
      for (int sd = -1; sd < 2; sd += 2) {
        dir = sd * d;
        P.turn = 40;
        P.a0 = P.a1 = 1.4f;
        P.f1 = 2.6f;
        P.eyes = "strain";
        yield return For(0.8, delegate(float k) { P.lean = 9 + 2 * Sin2(k * 40); });
        P.lean = 0;
        P.a0 = P.a1 = P.f1 = 0;
        P.eyes = null;
        yield return 0.25f;
        if (w.gone || !OnSurf) yield break;
      }
      dir = d;
      P.turn = 8;
      yield return 0.3f;
      SayX("blocks.in");
      yield return 2.6f;
      if (w.gone || !OnSurf) yield break;
      yield return SitDown(false);
      P.turn = 8;
      yield return Whistle(1.8f);
      if (w.gone || !OnSurf) yield break;
      P.lx = 0.7f;
      yield return 0.6f;
      P.lx = -0.7f;
      yield return 0.6f;
      P.lx = 0;
      P.eyes = "half";
      yield return 1.0f;
      P.eyes = null;
      yield return StandUp();
      if (w.gone || !OnSurf) yield break;
      // up is also a way out
      P.turn = 0;
      P.ly = -0.9f;
      yield return 0.5f;
      P.a0 = P.a1 = 2.4f;
      P.eyes = "strain";
      yield return For(1.3, delegate(float k) {
        lid(4 * Ease(k * 1.6f) + (k > 0.6f ? Sin2(k * 90) : 0));
        P.q = 0.03f * Sin2(k * 60);
      });
      lid(0);
      Poof(X, fl - 2 * C, 5);
      q.v -= 6;
      P.a0 = P.a1 = 0;
      P.q = 0;
      P.ly = 0;
      yield return 0.3f;
      yield return Sigh();
      if (w.gone || !OnSurf) yield break;
      yield return Breath(1);
      if (w.gone || !OnSurf) yield break;
      P.turn = 0;
      P.hip = 1.9f;
      P.q = -0.12f;
      P.eyes = "strain";
      P.a0 = P.a1 = 0.6f;
      yield return 0.5f;
      P.hip = 3;
      P.q = 0;
      P.a0 = P.a1 = 2.4f;
      q.v += 9;
      lid(5);
      yield return 0.05f;
      Pile pc = Heap(x0, 1);
      Bit on1 = null;
      int[] got = new int[2];
      float[] at0 = new float[2];
      at0[0] = 10.5f * u;
      at0[1] = 27 * u;
      List<int[]> all = new List<int[]>(w.c);
      all.Sort(delegate(int[] a, int[] b1) { return a[1].CompareTo(b1[1]); });
      foreach (int[] c in all) {
        V m = w.Mid(c);
        Bit b1 = pc.Add("cube", m.x, m.y + C / 2);
        b1.q.n = c[2];
        int sd = (m.x - x0) * d > 0 ? 1 : 0;
        if (on1 == null && c[1] >= 2) {
          on1 = b1;
          continue;
        }
        int nr = got[sd]++, row = nr < 4 ? 0 : nr < 7 ? 1 : nr < 9 ? 2 : 3, col =
            nr - (row == 0 ? 0 : row == 1 ? 4 : row == 2 ? 7 : 9);
        float T = Rnd(0.55, 0.75) + 0.12f * row;
        b1.av = 90 * (sd == 1 ? d : -d) * (2 + (int)Rnd(0, 2.99)) / T;
        pc.Fly(b1, x0 + (sd == 1 ? d : -d) * (at0[sd] + (col + 0.5f + 0.5f * row) * C) + Rnd(-0.5, 0.5) * u,
            fl - row * C, T, delegate(Bit z) {
              z.tilt = (float)Math.Round(z.tilt / 90) * 90;
              K.At(this, delegate { K.Dust(z.x, z.y, 1, s); });
            });
      }
      if (on1 != null) {
        on1.dep = 9;
        on1.av = 360 / 1.7f;
        pc.Fly(on1, X, Head.y, 1.7f, delegate(Bit z) {
          z.gone = true;
          Take(2, "cube").n = z.q.n;
          overH = 7;
          q.v -= 6;
          hip.v -= 18;
          Stars(3);
        });
      }
      pc.keep = 1.5f;
      w.End();
      stuff.Remove(w);
      Hop(12);
      Quake(X, fl, 0.7f);
      P.eyes = "happy";
      while (surf == "air") yield return null;
      if (!OnSurf || pc.gone) yield break;
      yield return 0.35f;
      P.a0 = P.a1 = 0;
      P.eyes = "big";
      P.lx = -0.8f;
      yield return 0.25f;
      P.lx = 0.8f;
      yield return 0.25f;
      P.lx = 0;
      P.ly = -0.9f;
      yield return 0.9f;
      if (!OnSurf || pc.gone) yield break;
      P.eyes = "half";
      P.turn = 12;
      yield return 0.9f;
      P.ly = 0;
      SayX("blocks.free");
      yield return 2.5f;
      if (!OnSurf || pc.gone) yield break;
      // into the suitcase, one after the other
      P.eyes = null;
      dir = d;
      P.turn = 40;
      yield return Fetch(0, "case");
      if (!OnSurf || pc.gone) yield break;
      P.a0 = 0.6f;
      yield return 0.15f;
      Thing cs = Toss(0, d * 60 * s, -150 * s, 0, 2);
      cs.dir = 1;
      float csx = x0 + d * 18.5f * u;
      cs.onTick = delegate(Thing z) { if (z.fall) z.vx = (csx - z.x) * 6; };
      t0 = Now;
      while (!cs.rest && Now - t0 < 1.2) yield return null;
      cs.onTick = null;
      cs.x = csx;
      cs.vx = 0;
      cs.tilt = 0;
      cs.q.a = 1;
      q.v += 2;
      yield return 0.35f;
      if (!OnSurf || pc.gone || cs.gone) yield break;
      List<Bit> l = new List<Bit>(pc.bits);
      l.Sort(delegate(Bit a, Bit b1) {
        return (Math.Abs(a.x - cs.x) - (fl - a.y)).CompareTo(Math.Abs(b1.x - cs.x) - (fl - b1.y));
      });
      int done = 0;
      Thing c9 = cs;
      Action<Bit> into = delegate(Bit z) {
        z.gone = true;
        done++;
        if (!c9.gone) c9.tilt = done % 2 == 0 ? 4 : -4;
      };
      for (int i = 0; i < l.Count; i++) {
        Bit b1 = l[i];
        b1.at = null;
        pc.Fly(b1, cs.x, cs.y - U(6), 0.42f, into);
        b1.av = (b1.x > cs.x ? -1 : 1) * 500;
        P.a1 = i % 2 == 0 ? 1.6f : 1.2f;
        P.f1 = 1.6f;
        if (!OnSurf || pc.gone || cs.gone) yield break;
        yield return 0.1f;
      }
      t0 = Now;
      while (done < l.Count && Now - t0 < 1.5) yield return null;
      P.a1 = P.f1 = 0;
      cs.tilt = 0;
      yield return 0.4f;
      P.ly = -0.9f;
      yield return 0.6f;
      if (!OnSurf || pc.gone || cs.gone) yield break;
      // and the one on his head
      if (P.over != null) {
        V h9 = Head;
        int n9 = hold[2].n, d9 = done;
        Empty(2);
        Bit b9 = pc.Add("cube", h9.x, h9.y);
        b9.q.n = n9;
        b9.dep = 9;
        b9.av = d * 400;
        q.v += 5;
        P.lean = 7;
        pc.Fly(b9, cs.x, cs.y - U(6), 0.5f, into);
        t0 = Now;
        while (done == d9 && Now - t0 < 1) yield return null;
        P.lean = 0;
      }
      P.ly = 0;
      if (cs.gone || !OnSurf) yield break;
      cs.tilt = 0;
      pc.End();
      stuff.Remove(pc);
      yield return 0.2f;
      cs.q.a = 0;
      Poof(cs.x, fl, 4);
      yield return 0.4f;
      yield return Dusting();
      P.turn = 44;
      dir = cs.x >= X ? 1 : -1;
      yield return Grab(cs);
      yield return Stow(1);
    }
  }
  IEnumerator Don1(string h) {
    P.turn = 128;
    P.a1 = 0.2f;
    P.f1 = -1.6f;
    yield return 0.3f;
    costume = h;
    P.a0 = P.a1 = 2.2f;
    P.turn = 14;
    q.v += 3;
    yield return 0.3f;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    q.v -= 3;
    yield return 0.2f;
  }
  // a thing from the floor, held up in front of him with both paws, and then away with it behind his back
  IEnumerator Hold2(Thing t) {
    yield return ReachFor(delegate { return new V(t.x - dir * U(t.p.w) * 0.6f, t.y - U(t.p.h) * 0.45f); }, true);
    if (t.gone) yield break;
    if (!got) yield return Miss(t.x, t.y);
    float x0 = t.x, y0 = t.y;
    t.fall = false;
    P.on0 = P.on1 = false;
    P.eyes = "strain";
    double t0 = Now;
    while (Now - t0 < 0.5) {
      float k = Ease((float)((Now - t0) / 0.5));
      V h = Head;
      P.hip = Lerp(1, 3, k);
      P.lean = Lerp(14, 0, k);
      P.f1 = P.f0 = Lerp(3, 0, k);
      P.a0 = P.a1 = 0.3f + 2.1f * k;
      t.x = Lerp(x0, h.x, k * k);
      t.y = Lerp(y0, h.y, k);
      t.tilt = 0;
      if (t.gone) yield break;
      yield return null;
    }
    P.eyes = null;
    Catch(t, 2);
    overH = t.p.h * UK;
    P.lean = 0;
    P.hip = 3;
    P.f1 = 0;
    q.v -= 4;
  }
  IEnumerator StowHead() {
    P.turn = 128;
    yield return 0.2f;
    P.a0 = P.a1 = 0.4f;
    Empty(2);
    q.v -= 3;
    yield return 0.2f;
    P.a0 = P.a1 = 0;
    P.turn = 14;
    yield return 0.2f;
  }

  // ================= a small robot =================
  // walks it there. v = his pixels per second
  IEnumerator BotGo(Thing t, float x, float v) {
    t.dir = x >= t.x ? 1 : -1;
    while (Math.Abs(x - t.x) > 0.6f * u) {
      float st = Math.Min(Math.Abs(x - t.x), v * u * K.dtNow);
      t.x += t.dir * st;
      t.q.a += st / (6.4f * u);
      t.tilt = 2 * Sin2(t.q.a * 12.566);
      if (t.gone) yield break;
      yield return null;
    }
    t.tilt = 0;
    t.q.a = (float)Math.Round(t.q.a * 2) / 2;
  }
  static void BotHop(Thing t, float h) { t.Throw(0, -(float)Math.Sqrt(2 * 1000 * h * t.s * t.u), 0); }
  // he turns the key in its back. n = how often
  IEnumerator Wind(Thing t, int n, float gap) {
    t.view = 68;
    P.a1 = 1.0f;
    P.f1 = 2.6f;
    P.ly = 0.3f;
    for (int i = 0; i < n; i++) {
      P.lean = 9;
      P.a1 = 1.4f;
      int a0 = t.q.n;
      yield return For(gap * 0.6, delegate(float k) {
        t.q.n = a0 + (int)(180 * k);
        P.f1 = 2.7f - 0.7f * k;
      });
      t.tilt = i % 2 == 0 ? 2 : -2;
      q.v -= 0.8f;
      P.a1 = 0.9f;
      P.lean = 7;
      if (!OnSurf || t.gone) yield break;
      yield return gap * 0.4f;
    }
    t.tilt = 0;
    P.a1 = P.f1 = 0;
    P.lean = 0;
    P.ly = 0;
  }
  // everything he does, a moment later. Remembers his last second
  class Echo {
    public readonly Queue<float[]> l = new Queue<float[]>();
    public float late = 0.42f;
    public bool on = true;
  }
  void Copies(Thing t, Echo z, float x0, float fl) {
    float up = Math.Max(0, fl + driftY - Y) / u, look = (P.lx * 40 + P.turn * dir * 0.7f);
    z.l.Enqueue(new float[] { (float)Now, P.a0, P.a1, up, look, P.lean, dir, X });
    float[] o = null;
    while (z.l.Count > 0 && Now - z.l.Peek()[0] >= z.late) o = z.l.Dequeue();
    if (o == null || !z.on) return;
    t.q.b = Lerp(t.q.b, Cl(Math.Max(o[1], o[2]), 0, 2.4f), 0.4f);
    t.fall = false;
    t.y = fl + driftY - o[3] * 0.8f * u;
    t.q.c = Lerp(t.q.c, Cl(o[4] * (t.dir > 0 ? 1 : -1), -60, 60), 0.3f);
    t.tilt = o[5] * 0.8f * o[6];
    t.dir = (int)-o[6];
  }
  // 0 it does everything he does, 1 he has wound it up much too far, 2 it is shy
  public IEnumerator S_Robot() {
    if (!OnSurf) yield break;
    int way = Way(3);
    yield return RoomFor(way == 1 ? 60 : 26, way == 1 ? 80 : 52);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y;
    double t0;
    // it stands there and does nothing. Why does it do nothing?
    float bx = X + d * 25 * u;
    Thing t = Put("tinbot", bx, 0);
    t.dir = d;
    t.q.d = 2;
    t.q.c = 0;
    yield return Unpack(t);
    if (!OnSurf || t.gone) yield break;
    yield return Go(bx + d * 17 * u, "walk");
    if (!OnSurf || t.gone) yield break;
    dir = -d;
    P.turn = 44;
    P.lean = 9;
    P.ly = 0.2f;
    yield return 0.9f;
    P.a1 = 1.4f;
    for (int i = 0; i < 3; i++) {
      P.f1 = 2.0f + 0.6f * Sin2(i * 2);
      P.a1 = i % 2 == 0 ? 2.0f : 1.3f;
      yield return 0.18f;
    }
    P.a1 = P.f1 = 0;
    P.lean = 0;
    yield return 0.5f;
    for (int i = 0; i < 2; i++) {
      P.a1 = 1.5f;
      P.f1 = 1.4f;
      yield return 0.12f;
      P.f1 = 2.8f;
      t.tilt = -3 * d;
      Ding(t.At(0, -14, 0), "#C2CBDA");
      yield return 0.08f;
      t.tilt = 0;
      P.f1 = 1.4f;
      yield return 0.2f;
    }
    P.a1 = P.f1 = 0;
    if (!OnSurf || t.gone) yield break;
    yield return Go(bx - d * 14 * u, "walk");
    if (!OnSurf || t.gone) yield break;
    dir = d;
    P.turn = 44;
    P.ly = 0.3f;
    yield return 0.6f;
    P.eyes = "star";
    P.ly = 0;
    SayX("robot.idea");
    yield return 2.4f;
    P.eyes = null;
    if (!OnSurf || t.gone) yield break;

    if (way == 0) {
      yield return Wind(t, 5, 0.42f);
      if (!OnSurf || t.gone) yield break;
      yield return 0.6f;
      t.view = t.p.view;
      t.q.d = 0;
      Ding(t.At(0, -24, 0), "#58E6FF");
      q.v += 3;
      for (int i = 0; i < 2; i++) {
        yield return For(0.4, delegate(float k) { t.q.c = (i == 0 ? 1 : -1) * 46 * Sin2(k * 3.14159); });
        if (t.gone) yield break;
      }
      t.q.c = 0;
      yield return 0.3f;
      yield return BotGo(t, bx + d * 8 * u, 13);
      if (!OnSurf || t.gone) yield break;
      yield return 0.3f;
      t.dir = -d;
      yield return 0.7f;
      if (t.gone) yield break;
      // it looks at him. He looks at it. A paw goes up. An arm goes up
      Echo z = new Echo();
      t.onTick = delegate(Thing o) { if (surf == "ground" || surf == "win" || surf == "air") Copies(o, z, bx, fl); };
      dir = d;
      P.turn = 30;
      yield return 0.5f;
      P.a0 = P.a1 = 2.1f;
      yield return 1.2f;
      P.eyes = "big";
      P.a0 = P.a1 = 0;
      yield return 0.9f;
      Hop(9);
      while (surf == "air") yield return null;
      if (!OnSurf || t.gone) yield break;
      yield return 0.9f;
      P.eyes = "star";
      SayX("robot.same");
      yield return 2.4f;
      if (!OnSurf || t.gone) yield break;
      P.eyes = null;
      // then let us see
      for (int i = 0; i < 4; i++) {
        P.lean = i % 2 == 0 ? 13 : -13;
        P.a0 = i % 2 == 0 ? 2.1f : 0;
        P.a1 = i % 2 == 0 ? 0 : 2.1f;
        yield return 0.42f;
      }
      P.lean = 0;
      P.a0 = P.a1 = 0;
      yield return 0.5f;
      for (int i = 0; i < 3; i++) {
        P.a0 = P.a1 = 1.8f;
        Hop(6 + 3 * i);
        while (surf == "air") yield return null;
        if (!OnSurf || t.gone) yield break;
        P.a0 = P.a1 = 0.4f;
        yield return 0.1f;
      }
      P.a0 = P.a1 = 0;
      P.eyes = "happy";
      yield return 0.8f;
      P.eyes = "sly";
      yield return 0.5f;
      // very quickly now, and then not at all
      for (int i = 0; i < 5; i++) {
        P.a0 = P.a1 = i % 2 == 0 ? 2.3f : 0;
        P.lean = i % 2 == 0 ? 12 : -12;
        P.lx = i % 2 == 0 ? 1 : -1;
        yield return 0.12f;
      }
      Straight();
      P.turn = 30;
      yield return 0.5f;
      z.on = false;
      t.q.d = 3;
      t.tilt = 0;
      t.y = fl;
      yield return For(1.5, delegate(float k) {
        t.q.c = 1080 * Ease(k);
        t.q.b = 1.2f + 1.2f * Sin2(k * 40) * (1 - k);
        t.tilt = 5 * Sin2(k * 60) * (1 - k);
      });
      if (!OnSurf || t.gone) yield break;
      t.q.c = 0;
      t.q.b = 0;
      t.tilt = 0;
      t.q.d = 0;
      Steamer(t, 3);
      yield return 0.3f;
      yield return Giggle(1.3f);
      if (!OnSurf || t.gone) yield break;
      t.q.d = 1;
      yield return For(1.0, delegate(float k) { t.tilt = 4 * Sin2(k * 44); });
      t.tilt = 0;
      if (!OnSurf || t.gone) yield break;
      yield return 0.5f;
      t.q.d = 0;
      z.l.Clear();
      z.on = true;
      // he is tired. It is tired. Its spring, that is
      P.mouth = "yawn";
      P.eyes = "closed";
      P.a1 = 1.9f;
      P.q = 0.05f;
      yield return 1.1f;
      P.mouth = null;
      P.eyes = "half";
      P.a1 = 0;
      P.q = 0;
      yield return 0.8f;
      z.on = false;
      t.q.d = 2;
      float b0 = t.q.b;
      t.tilt = 0;
      yield return For(0.8, delegate(float k) {
        t.q.b = b0 * (1 - k);
        t.q.c = 0;
        t.tilt = 5 * k;
      });
      if (!OnSurf || t.gone) yield break;
      yield return 0.7f;
      P.eyes = null;
      yield return Go(t.x - d * 12.5f * u, "sneak");
      if (!OnSurf || t.gone) yield break;
      dir = d;
      P.turn = 44;
      P.a1 = 1.5f;
      P.eyes = "happy";
      for (int i = 0; i < 3; i++) {
        P.f1 = 2.7f;
        yield return 0.2f;
        P.f1 = 1.9f;
        yield return 0.2f;
      }
      K.At(this, delegate {
        V h = t.At(0, -22, 0);
        PFx f = K.Fx("heart", h.x, h.y);
        f.vy = -20 * s;
        f.life = 1.3f;
      });
      P.a1 = P.f1 = 0;
      t.tilt = 0;
      P.eyes = "half";
      SayX("robot.night");
      yield return 2.5f;
      if (!OnSurf || t.gone) yield break;
      P.eyes = null;
      yield return Pack(t);
    } else if (way == 1) {
      // one more. And one more. One more will not hurt
      yield return Wind(t, 4, 0.4f);
      if (!OnSurf || t.gone) yield break;
      P.eyes = "sly";
      yield return 0.5f;
      yield return Wind(t, 6, 0.24f);
      if (!OnSurf || t.gone) yield break;
      P.eyes = "strain";
      yield return Wind(t, 9, 0.13f);
      if (!OnSurf || t.gone) yield break;
      P.eyes = null;
      t.view = t.p.view;
      t.q.d = 3;
      yield return For(1.5, delegate(float k) {
        t.tilt = 7 * k * Sin2(k * 120);
        t.q.b = 2.2f * k;
        t.q.c = 30 * Sin2(k * 50) * k;
        if (Chance(0.2 * k)) Steamer(t, 1);
        if (k > 0.4f) {
          P.eyes = "big";
          P.lean = -8;
        }
      });
      if (!OnSurf || t.gone) yield break;
      P.lean = 0;
      SayX("robot.much");
      yield return 0.9f;
      t.tilt = 0;
      // off it goes. There, and back, and over him, and there again
      t.walls = false;
      bool run = true;
      float v = 0, reach = Math.Min(62 * u, Math.Max(20 * u, (d > 0 ? SurfMax() - X : X - SurfMin()) - 8 * u)),
          back = Math.Min(50 * u, Math.Max(16 * u, (d > 0 ? X - SurfMin() : SurfMax() - X) - 8 * u));
      float bdir = d, c0 = X;
      double born = Now;
      bool over = false;
      int laps = 0;
      t.onTick = delegate(Thing o) {
        if (!run) return;
        v = Math.Min(112 * u, v + 260 * u * K.dtNow);
        float rel = (o.x - c0) * d;
        if (bdir * d > 0 && rel > reach || bdir * d < 0 && rel < -back) {
          bdir = -bdir;
          v = 24 * u;
          laps++;
          Poof(o.x, fl, 6);
        }
        o.dir = bdir > 0 ? 1 : -1;
        o.x += bdir * v * K.dtNow;
        o.q.a += v * K.dtNow / (6.4f * u);
        o.q.b = 2.2f + 0.2f * Sin2(Now * 40);
        o.q.c = 24 * Sin2(Now * 17);
        o.tilt = 7 * o.dir;
        bool near = Math.Abs(o.x - X) < 15 * u && OnSurf;
        if (near && !over && (X - o.x) * bdir > 0) {
          over = true;
          BotHop(o, 21);
        }
        if (!near && !o.fall) over = false;
        if (Chance(0.35))
          K.At(this, delegate { K.Puff(o.x, fl, -o.dir, s); });
        if (Chance(0.05)) Steamer(o, 1);
      };
      t0 = Now;
      while (laps < 3 && Now - t0 < 9) {
        LookAt(t.x, t.y - 6 * u, false);
        dir = t.x >= X ? 1 : -1;
        P.turn = 30;
        P.eyes = "big";
        if (over) {
          P.hip = 2;
          P.q = -0.1f;
        } else {
          P.hip = 3;
          P.q = 0;
        }
        if (!OnSurf || t.gone) yield break;
        yield return null;
      }
      // he wants to catch it. He catches it. It does not mind
      P.eyes = "strain";
      P.hip = 3;
      P.q = 0;
      P.a0 = P.a1 = 1.5f;
      P.f0 = P.f1 = 2.4f;
      t0 = Now;
      while (Now - t0 < 6 && !(Math.Abs(t.x - X) < 13 * u && (t.x - X) * bdir > 0 && t.y > fl - 4 * u)) {
        dir = t.x >= X ? 1 : -1;
        LookAt(t.x, t.y - 6 * u, false);
        if (Math.Abs(t.x - X) < 16 * u && (X - t.x) * bdir > 0) {
          P.hip = 1.9f;
          over = true;
          if (!t.fall) BotHop(t, 21);
        } else P.hip = 3;
        if (!OnSurf || t.gone) yield break;
        yield return null;
      }
      if (!OnSurf || t.gone) yield break;
      dir = bdir > 0 ? 1 : -1;
      P.lx = P.ly = 0;
      P.hip = 3;
      roll = (float)Math.Round(rot.x / 360) * 360 + 82 * dir;
      P.a1 = 2.4f;
      P.a0 = 2.2f;
      P.eyes = "big";
      act.prio = 2;
      IntPtr on = winH;
      Lift();
      int turns = laps;
      t0 = Now;
      float hold = 0;
      while (laps < turns + 3 && Now - t0 < 7) {
        float side = -bdir;
        hold = Lerp(hold, side, Math.Min(1, K.dtNow * 14));
        float gx = t.x + hold * 15 * u;
        X = Cl(gx, SurfMin2(on), SurfMax2(on));
        Y = Math.Min(fl, t.y) - 0.4f * u;
        int dn = bdir > 0 ? 1 : -1;
        if (dn != dir) {
          dir = dn;
          roll = (float)Math.Round(rot.x / 360) * 360 + 82 * dir;
        }
        P.a1 = 2.4f;
        flail = 0.6f;
        if (Chance(0.4))
          K.At(this, delegate { K.Puff(X, fl, -dir, s); });
        if (surf != "wall" || t.gone) yield break;
        yield return null;
      }
      flail = 0;
      Y = fl;
      if (!Down1(on, 5)) yield break;
      act.prio = 1;
      P.a0 = P.a1 = 0;
      if (t.gone) yield break;
      // and then the spring has nothing left, all of a sudden
      run = false;
      t.onTick = null;
      float v1 = v;
      int b1 = bdir > 0 ? 1 : -1;
      t0 = Now;
      float sx = t.x;
      while (Now - t0 < 0.9) {
        float k = (float)((Now - t0) / 0.9);
        float st = v1 * (1 - k) * 0.28f * K.dtNow;
        float nx = Cl(t.x + b1 * st, mon.work.Left + 8 * u, mon.work.Right - 8 * u);
        t.x = nx;
        t.q.a += st / (6.4f * u);
        t.q.b = 2.2f * (1 - k);
        t.q.c *= 0.9f;
        t.tilt = 7 * (1 - k) * b1;
        if (!t.fall) t.y = fl;
        if (t.gone) yield break;
        yield return null;
      }
      t.tilt = 0;
      t.q.b = 0;
      t.q.c = 0;
      t.q.d = 2;
      t.q.a = 0;
      Steamer(t, 5);
      P.eyes = "swirl";
      yield return 1.2f;
      yield return GetUp();
      if (!OnSurf || t.gone) yield break;
      yield return Dizzy(1.1);
      if (!OnSurf || t.gone) yield break;
      P.turn = 30;
      dir = t.x >= X ? 1 : -1;
      yield return 0.6f;
      yield return Beside(t.x, 15, "sneak");
      if (!OnSurf || t.gone) yield break;
      P.lean = 9;
      yield return 0.6f;
      P.a1 = 1.3f;
      P.f1 = 2.7f;
      yield return 0.15f;
      t.tilt = 5 * dir;
      yield return 0.1f;
      t.tilt = 0;
      P.a1 = P.f1 = 0;
      yield return 0.6f;
      Thing spg = Air("spiral", t.x, t.y - U(17), 2);
      spg.dir = 1;
      spg.Throw(-dir * 60 * s, -330 * s, 340);
      q.v += 7;
      P.eyes = "big";
      P.lean = -7;
      t0 = Now;
      while (!spg.rest && Now - t0 < 2.2) {
        LookAt(spg.x, spg.y, false);
        if (!OnSurf || spg.gone) yield break;
        yield return null;
      }
      P.lx = P.ly = 0;
      P.lean = 0;
      P.eyes = null;
      yield return 0.6f;
      P.turn = 12;
      SayX("robot.phew");
      yield return 2.5f;
      if (!OnSurf || t.gone) yield break;
      if (!spg.gone) {
        yield return Beside(spg.x, 10, "walk");
        if (!OnSurf || spg.gone || t.gone) yield break;
        yield return Grab(spg);
        P.turn = 30;
        P.lx = 0.6f * dir;
        yield return 0.7f;
        P.lx = 0;
        yield return Stow(1);
      }
      if (!OnSurf || t.gone) yield break;
      yield return Beside(t.x, 22, "walk");
      if (!OnSurf || t.gone) yield break;
      yield return Pack(t);
    } else {
      // it wakes up. It sees him. It had rather not
      yield return Wind(t, 4, 0.42f);
      if (!OnSurf || t.gone) yield break;
      yield return 0.5f;
      t.view = t.p.view;
      t.q.d = 0;
      Ding(t.At(0, -24, 0), "#58E6FF");
      q.v += 3;
      yield return For(0.5, delegate(float k) { t.q.c = 150 * Ease(k); });
      if (t.gone) yield break;
      P.eyes = "happy";
      P.a1 = 2.1f;
      for (int i = 0; i < 4; i++) {
        P.f1 = i % 2 == 0 ? 0.6f : -0.6f;
        yield return 0.14f;
      }
      P.a1 = P.f1 = 0;
      t.q.d = 3;
      BotHop(t, 5);
      t.q.b = 2.2f;
      yield return 0.4f;
      if (!OnSurf || t.gone) yield break;
      P.eyes = "big";
      t.q.c = 0;
      t.q.b = 0.4f;
      t.q.d = 0;
      float far = Math.Min(26 * u, (d > 0 ? SurfMax() - t.x : t.x - SurfMin()) - 6 * u);
      yield return BotGo(t, t.x + d * Math.Max(4 * u, far), 46);
      if (!OnSurf || t.gone) yield break;
      // it has something in front of its face, so nobody can see it
      Thing hide = Put("case", t.x - d * 9 * u, 2);
      hide.dir = 1;
      hide.grow = 0.1f;
      yield return Swell(hide);
      if (!OnSurf || t.gone || hide.gone) yield break;
      Poof(hide.x, fl, 4);
      t.dir = -d;
      float hy = 0;
      t.onTick = delegate(Thing o) {
        if (!o.fall) o.y = fl;
        o.tilt = hy;
      };
      yield return 0.6f;
      yield return For(0.4, delegate(float k) {
        t.q.c = 24 * k;
        hy = -8 * d * k;
      });
      if (t.gone) yield break;
      P.lx = 0.7f * d;
      yield return 0.7f;
      hy = 0;
      t.q.c = 0;
      P.lx = 0;
      P.eyes = null;
      SayX("robot.shy");
      yield return 2.5f;
      if (!OnSurf || t.gone || hide.gone) yield break;
      // he turns his back to it and sits down. And there lies a flower, quite by chance
      yield return Fetch(1, "flower");
      if (!OnSurf || t.gone) yield break;
      if (hold[1] != null) hold[1].a = 1;
      P.turn = 40;
      P.a1 = 0.7f;
      P.lean = 10;
      yield return 0.3f;
      Thing fw = Toss(1, d * 62 * s, -40 * s, 0, 0);
      P.a1 = P.f1 = 0;
      P.lean = 0;
      t0 = Now;
      while (fw != null && !fw.rest && Now - t0 < 1.4) yield return null;
      if (!OnSurf || t.gone || fw == null || fw.gone) yield break;
      yield return Go(X - d * 7 * u, "sneak");
      if (!OnSurf || t.gone) yield break;
      dir = -d;
      P.turn = 34;
      yield return SitDown(false);
      P.turn = 34;
      Co wh = new Co();
      wh.Start(Whistle(5.2f));
      t0 = Now;
      Co bot = new Co();
      bot.Start(Sneaks(t, hide, fw, d));
      bool more = true;
      while (more) {
        more = bot.Step(Now);
        wh.Step(Now);
        if (!OnSurf || t.gone || hide.gone || fw.gone) yield break;
        yield return null;
      }
      P.mouth = null;
      P.bx = 0;
      P.lx = P.ly = 0;
      P.turn = 34;
      // now it stands right behind him with the flower
      fw.fall = false;
      fw.landY = float.NaN;
      Look fl0 = fw.q;
      fw.onTick = delegate(Thing o) {
        V m = t.At(3.6f, -9.4f, 5);
        o.x = m.x;
        o.y = m.y + U(o.p.h * 0.2f);
        o.tilt = 0;
      };
      t.q.b = 1.4f;
      yield return 0.7f;
      P.lx = 0.9f * d;
      yield return 0.5f;
      P.lx = 0;
      yield return 0.3f;
      yield return StandUp();
      if (!OnSurf || t.gone) yield break;
      dir = d;
      P.turn = 40;
      P.eyes = "big";
      q.v += 3;
      yield return 0.5f;
      t.q.d = 1;
      for (int i = 0; i < 2; i++) {
        t.q.b = 1.9f;
        yield return 0.18f;
        t.q.b = 1.4f;
        yield return 0.18f;
      }
      P.eyes = "star";
      if (!OnSurf || t.gone || fw.gone) yield break;
      P.a1 = 1.2f;
      P.f1 = 1.9f;
      yield return 0.1f;
      yield return Touch(fw);
      if (P.h1 == null) yield break;
      P.hip = 3;
      P.lean = 0;
      P.a1 = 1.2f;
      P.f1 = 1.9f;
      t.q.b = 0.3f;
      q.v -= 2;
      yield return 0.4f;
      P.blush = true;
      P.eyes = "happy";
      SayX("robot.friend");
      yield return 2.6f;
      P.blush = false;
      if (!OnSurf || t.gone) yield break;
      // paw and gripper, and home together
      P.eyes = null;
      yield return Stow(1);
      dir = d;
      P.turn = 44;
      P.a1 = 1.3f;
      P.f1 = 1.8f;
      t.q.b = 1.4f;
      yield return 0.3f;
      for (int i = 0; i < 4; i++) {
        P.f1 = i % 2 == 0 ? 2.4f : 1.4f;
        t.q.b = i % 2 == 0 ? 1.15f : 1.6f;
        yield return 0.14f;
      }
      K.At(this, delegate {
        V h = Hand(1);
        PFx f = K.Fx("heart", h.x, h.y - 5 * u);
        f.vy = -20 * s;
        f.life = 1.3f;
      });
      P.a1 = P.f1 = 0;
      t.q.b = 0;
      yield return 0.8f;
      if (!OnSurf || t.gone || hide.gone) yield break;
      hide.q.a = 1;
      Poof(hide.x, fl, 3);
      yield return 0.3f;
      t.onTick = null;
      t.dir = hide.x >= t.x ? 1 : -1;
      float tx = t.x, hx = hide.x;
      t.fall = false;
      yield return For(0.5, delegate(float k) {
        t.x = Lerp(tx, hx, k);
        t.y = fl - U(5) * k - 12 * u * Sin2(k * 3.14159);
        t.grow = 1 - 0.7f * k;
      });
      t.End();
      stuff.Remove(t);
      hide.q.a = 0;
      for (int i = 0; i < 3; i++) {
        hide.tilt = i % 2 == 0 ? 5 : -5;
        yield return 0.09f;
      }
      hide.tilt = 0;
      if (!OnSurf || hide.gone) yield break;
      yield return 0.4f;
      yield return Beside(hide.x, 15, "walk");
      if (!OnSurf || hide.gone) yield break;
      P.a1 = 1.2f;
      P.f1 = 2.6f;
      yield return 0.2f;
      for (int i = 0; i < 2; i++) {
        P.f1 = 2.0f;
        yield return 0.12f;
        P.f1 = 2.7f;
        yield return 0.12f;
      }
      P.a1 = P.f1 = 0;
      yield return 0.3f;
      yield return Grab(hide);
      yield return Stow(1);
    }
  }
  float SurfMin2(IntPtr on) { return on == IntPtr.Zero ? mon.Min : X - 300 * u; }
  float SurfMax2(IntPtr on) { return on == IntPtr.Zero ? mon.Max : X + 300 * u; }
  void Steamer(Thing t, int n) {
    V m = t.At(0, -20, 0);
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("smoke", m.x + Rnd(-3, 3) * u, m.y);
        f.vy = -Rnd(16, 34) * s;
        f.vx = Rnd(-8, 8) * s;
        f.life = Rnd(0.8, 1.4);
        f.size = 0.5f;
        f.px = e;
      }
    });
  }
  // it comes out from behind the suitcase, two steps at a time, always ready to run
  IEnumerator Sneaks(Thing t, Thing hide, Thing fw, int d) {
    yield return 1.2f;
    float x1 = fw.x + d * 6.5f * u;
    yield return BotGo(t, Lerp(t.x, x1, 0.4f), 12);
    t.dir = -d;
    yield return 0.5f;
    yield return For(0.5, delegate(float k) { t.q.c = 40 * Sin2(k * 6.28); });
    yield return BotGo(t, Lerp(t.x, x1, 0.6f), 12);
    t.dir = -d;
    yield return 0.6f;
    yield return BotGo(t, x1, 10);
    t.dir = -d;
    yield return 0.4f;
    t.q.b = 1.0f;
    yield return 0.3f;
    float a = fw.x, b = fw.y;
    fw.fall = false;
    V m0;
    yield return For(0.35, delegate(float k) {
      m0 = t.At(3.6f, -9.4f, 5);
      fw.x = Lerp(a, m0.x, k);
      fw.y = Lerp(b, m0.y, k);
      fw.tilt = Lerp(fw.tilt, 0, k);
    });
    fw.onTick = delegate(Thing o) {
      V m = t.At(3.6f, -9.4f, 5);
      o.x = m.x;
      o.y = m.y;
      o.tilt = 0;
    };
    t.q.b = 1.4f;
    yield return 0.4f;
    yield return BotGo(t, X + d * 15 * u, 12);
    t.dir = -d;
    yield return 0.3f;
  }
}

// ================= coloured blocks, all on one grid: a heap, or one piece that comes down step by step =================
class Blocks : Vehicle {
  public const int W = 10;
  public static readonly string[] COL = { "#38C4E6", "#FFC93A", "#9A5FE0", "#3DBA70", "#E5484D", "#4C7DFF",
      "#F2842B" };
  static readonly int[][] SHAPES = { new int[] { 0, 0, 1, 0, 2, 0, 3, 0 }, new int[] { 0, 0, 1, 0, 0, 1, 1, 1 },
      new int[] { 0, 0, 1, 0, 2, 0, 1, 1 }, new int[] { 0, 0, 1, 0, 1, 1, 2, 1 },
      new int[] { 0, 1, 1, 1, 1, 0, 2, 0 }, new int[] { 0, 0, 1, 0, 2, 0, 0, 1 },
      new int[] { 0, 0, 1, 0, 2, 0, 2, 1 } };
  public readonly List<int[]> c = new List<int[]>();
  public Blocks heap;
  public int kind, turn, col, row, wide = W, lift;
  public bool flash, landed;
  public float step;
  double next;
  public static float Cell(Buddy b) { return 10 * Math.Max(1, (int)Math.Round(b.u / 1.34f)); }
  public float C { get { return 10 * e; } }
  public Blocks(Buddy b, float x, float y, int d, int where) {
    Init(b, false);
    if (where == 2) back.front = true;
    this.x = x;
    this.y = y;
    dir = d;
    pitch = 0;
    fixedSize = false;
    b.stuff.Add(this);
  }
  protected override float YawGoal { get { return 90; } }
  public override bool Whole { get { return true; } }
  // the four of one piece, turned
  public void Shape() {
    int[] s0 = SHAPES[kind];
    List<int[]> l = new List<int[]>();
    for (int i = 0; i < 4; i++) l.Add(new int[] { s0[2 * i], s0[2 * i + 1], kind });
    for (int t = 0; t < turn % 4; t++) {
      int mx = 99, my = 99;
      foreach (int[] q in l) {
        int a = -q[1], b1 = q[0];
        q[0] = a;
        q[1] = b1;
        mx = Math.Min(mx, a);
        my = Math.Min(my, b1);
      }
      foreach (int[] q in l) {
        q[0] -= mx;
        q[1] -= my;
      }
    }
    c.Clear();
    c.AddRange(l);
  }
  // seen from the other side, an L is a J
  int Colour(int k) { return dir > 0 ? k : k == 5 ? 6 : k == 6 ? 5 : k == 3 ? 4 : k == 4 ? 3 : k; }
  bool Free(int c0, int r0) {
    if (heap == null) return true;
    foreach (int[] q in c) {
      int a = q[0] + c0, b1 = q[1] + r0;
      if (b1 < 0 || a < 0 || a >= heap.wide) return false;
      foreach (int[] o in heap.c) if (o[0] == a && o[1] == b1) return false;
    }
    return true;
  }
  public void Move(int d) { if (Free(col + d, row)) col += d; }
  public void Turn() {
    int t = turn;
    turn = (turn + 1) % 4;
    Shape();
    if (Free(col, row)) return;
    turn = t;
    Shape();
  }
  public void Take(Blocks p) { foreach (int[] q in p.c) c.Add(new int[] { q[0] + p.col, q[1] + p.row, q[2] }); }
  public V Mid(int[] q) { return new V(x + dir * (q[0] + col + 0.5f) * C, y - (q[1] + 0.5f) * C); }
  public V Middle {
    get {
      float a = 0, b1 = 0;
      foreach (int[] q in c) {
        a += q[0];
        b1 += q[1];
      }
      int n = Math.Max(1, c.Count);
      return new V(x + dir * (a / n + col + 0.5f) * C, y - (b1 / n + 0.5f) * C);
    }
  }
  public override void Tick(float dt) {
    if (heap == null) return;
    if (next == 0) next = K.tNow;
    while (!landed && K.tNow >= next) {
      next += Math.Max(0.004f, step);
      if (Free(col, row - 1)) row--;
      else landed = true;
    }
    y = heap.y - row * C;
  }
  public override void Paint() {
    foreach (int[] q in c) {
      int a = q[0] + col, i0 = dir > 0 ? 10 * a : -10 * (a + 1), j0 = -10 * (q[1] + 1) - (q[1] >= 2 ? lift : 0);
      Mat m = flash ? Props.LIGHT : Mat.Of(COL[Colour(q[2])]);
      for (int j = 0; j < 10; j++)
        for (int i = 0; i < 10; i++) {
          int b = i == 0 && j == 0 ? 5 : i == 9 || j == 9 ? 1 : i == 0 || j == 0 ? 4
              : (i == 2 && (j == 2 || j == 3) || i == 3 && j == 2) ? 5 : i == 8 || j == 8 ? 2 : 3;
          Kit.Px(i0 + i, j0 + j, 0, m, b);
        }
    }
  }
  public override void Loose(float dt) {
    if (freeAge < 0.25f) {
      flash = (int)(freeAge * 16) % 2 == 0;
      return;
    }
    foreach (int[] q in c) {
      V m = Mid(q);
      K.At(b, delegate { K.Dust(m.x, m.y, 1, s); });
    }
    gone = true;
  }
}
