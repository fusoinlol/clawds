// Clawd the desktop pet: the stories with a ride in them, first half: helicopter, hot air balloon, superhero, jetpack, paper plane.
// Each one is a small film: how he gets the idea, a first try that goes wrong, the trip, something that happens on the way (another
// thing each time) and how it ends. How each thing starts, flies and lands is in clawd_pet_rideacts.cs and _rideacts2.cs, what he
// says in clawd_pet_words_play2.cs. They stay on the screen he lives on: the other one is far away.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // the far side, the thing in his paw, the far side again: could it...?
  IEnumerator Scheme() {
    P.turn = 40;
    P.lx = 1;
    P.ly = 0;
    yield return 0.7f;
    P.lx = 0;
    P.ly = 0.6f;
    yield return 0.65f;
    P.lx = 1;
    P.ly = 0;
    yield return 0.6f;
    P.lx = 0;
    P.eyes = "star";
    q.v += 4;
    yield return 0.7f;
    P.eyes = null;
  }
  // out of something that shook him: the floor still sways a little
  IEnumerator SeaLegs(float sec) {
    P.turn = 14;
    P.eyes = "big";
    yield return For(sec, delegate(float k) {
      P.lean = 8 * (1 - k) * Sin2(k * sec * 6);
      P.bx = 0.8f * (1 - k) * Sin2(k * sec * 6 + 0.6);
      P.a0 = P.a1 = 0.9f * (1 - k);
    });
    P.lean = P.bx = 0;
    P.a0 = P.a1 = 0;
    P.eyes = null;
  }

  // ================= helicopter =================
  public IEnumerator S_Heli() {
    // 0 the engine stops in the air, 1 hovers and waves, 2 comes down hard, 3 needs two tries to land
    if (!OnSurf) yield break;
    Heli r = null;
    int way = Way(4);
    double t0;
    Goal sp = FarSpot(520, 46, 0.45, 0.35);
    try {
      // a toy. He plays with it the way everybody does
      yield return LookTo(sp);
      P.lx = P.ly = 0;
      yield return RoomFor(26, 44);
      if (!OnSurf) yield break;
      P.turn = 34;
      yield return Fetch(1, "helitoy");
      Look t = hold[1];
      yield return Smile(0.5f);
      SayX("heli.toy");
      yield return For(3.4, delegate(float k) {
        float a = k * 3.4f, w = Cl(Math.Min(k * 6, (1 - k) * 6), 0, 1);
        P.turn = 34 + 24 * w * Sin2(a * 2.1);
        P.a1 = 1.2f + w * 0.6f * Sin2(a * 3.4);
        P.f1 = 1.7f;
        t.ang = 16 * w * Sin2(a * 4.2);
        P.lean = 6 * w * Sin2(a * 2.1);
        P.bx = 0.6f * w * Sin2(a * 1.6);
        P.mouth = a * 8 % 1 < 0.5f ? "o" : null;
        P.eyes = "happy";
      });
      P.mouth = P.eyes = null;
      t.ang = 0;
      P.bx = P.lean = 0;
      yield return Scheme();
      yield return Bend(0.35f);
      P.h1 = null;
      r = new Heli(this);
      r.sz = FORE;
      r.x = X + dir * 15 * u;
      r.y = r.landY = Y;
      r.grow = 0.42f;
      yield return 0.15f;
      yield return Unbend();
      if (!OnSurf) yield break;
      yield return StepBack(8, 0.55f);
      // nothing happens. He claps twice, and it grows
      P.turn = 40;
      yield return 0.7f;
      yield return Claps(2);
      yield return 0.25f;
      P.eyes = "big";
      yield return Inflate(r);
      yield return Gasp();
      if (!OnSurf) yield break;
      SayX("heli.big");
      P.eyes = "star";
      yield return Hops(2, 12);
      yield return 1.0f;
      P.eyes = null;
      // once round it, two knocks on the glass, one ear to it
      yield return RoundIt(r, 25);
      if (!OnSurf) yield break;
      P.a1 = 1;
      P.f1 = 2.8f;
      for (int i = 0; i < 2; i++) {
        P.lean = 9;
        r.rockV += 80;
        q.v -= 2;
        yield return 0.13f;
        P.lean = 3;
        yield return 0.2f;
      }
      P.a1 = P.f1 = 0;
      P.lean = 0;
      yield return Listen(1.0f);
      yield return Nod(2);
      if (!OnSurf) yield break;
      yield return Go(r.x - (r.x >= X ? 1 : -1) * 16 * u, "walk");
      if (!OnSurf) yield break;
      act.prio = 2;
      yield return HeliBoard(r);
      if (surf != "wall") yield break;
      // headphones on. This is the captain
      K.Wear(this, "headphones", 90);
      q.v -= 3;
      r.dir = dir = sp.x >= X ? 1 : -1;
      SayX("heli.captain");
      t0 = Now;
      while (Now - t0 < 2.4) {
        float k = (float)(Now - t0);
        r.Seat(this, Heli.SX, Heli.SY, 0);
        P.turn = 18;
        P.a1 = 1.9f + 0.25f * Sin2(k * 12) * (k < 1 ? 1 : 0);
        P.f1 = 0.6f;
        P.eyes = k > 1.1f ? "happy" : null;
        yield return null;
      }
      P.eyes = null;
      yield return HeliStart(r, false);
      // a hand above the floor, and down again
      float y0 = r.y;
      r.landY = y0;
      yield return HeliGo(r, r.x, y0 - 15 * u, 60, 1.5);
      r.power = 0;
      P.eyes = "big";
      t0 = Now;
      while (r.y < y0 - 0.4f * u && Now - t0 < 1.5) {
        r.Fly(r.x, y0 + 4 * u, K.dtNow, 40 * s);
        r.Seat(this, Heli.SX, Heli.SY, 0);
        P.a0 = P.a1 = 1.6f;
        yield return null;
      }
      r.y = y0;
      r.vx = r.vy = 0;
      r.rockV += 160;
      q.v -= 7;
      P.a0 = P.a1 = 0.3f;
      SayX("heli.oops");
      t0 = Now;
      while (Now - t0 < 2.0) {
        r.tilt *= 0.9f;
        r.rpm = Math.Max(0.7f, r.rpm - 0.4f * K.dtNow);
        r.Seat(this, Heli.SX, Heli.SY, 0);
        P.turn = 14;
        if (Now - t0 > 0.8) {
          P.eyes = null;
          P.ly = -0.8f;
        }
        yield return null;
      }
      r.power = 1;
      P.eyes = "strain";
      t0 = Now;
      while (Now - t0 < 0.9) {
        r.rpm = Math.Min(1, r.rpm + K.dtNow * 0.6f);
        r.Seat(this, Heli.SX, Heli.SY, 0);
        HeliHands(r);
        P.bx = (Now * 26 % 1 < 0.5 ? 1 : -1) * 0.14f;
        yield return null;
      }
      P.bx = 0;
      r.rpm = 1;
      yield return HeliGo(r, r.x, y0 - 26 * u, 60, 1.7);
      r.landY = float.NaN;
      P.eyes = null;
      // the cough costs him a good bit of height
      float low = Math.Min(mon.ground, sp.y), cy = Cruise(sp, 40, 80), mid = (r.x + sp.x) / 2;
      if (way == 0) cy = Math.Min(cy, Math.Max(mon.scr.Top + 62 * u, low - 96 * u));
      yield return HeliGo(r, mid, cy, 300, 1.6);
      if (way != 0) SayX("heli.up");
      yield return HeliGo(r, mid, cy, 300, 6);
      r.dir = dir = sp.x >= r.x ? 1 : -1;
      // it coughs and drops. He thumps the dashboard, once, twice: it runs again
      if (way == 0) {
        r.smoke = true;
        r.power = 0;
        P.eyes = "big";
        K.Bang(this);
        t0 = Now;
        while (Now - t0 < 0.9) {
          r.rpm = Math.Max(0.4f, r.rpm - K.dtNow * 0.9f);
          r.Fly(mid + r.dir * 40 * u, r.y + 30 * u, K.dtNow, 160 * s);
          r.Seat(this, Heli.SX, Heli.SY, 0);
          HeliHands(r);
          if (r.y > low - 18 * u) break;
          yield return null;
        }
        for (int i = 0; i < 3; i++) {
          P.f1 = 3.2f;
          q.v -= 4;
          r.rockV += 80;
          double t1 = Now;
          while (Now - t1 < 0.18) {
            r.Fly(r.x + r.dir * 9 * u, r.y + 2 * u, K.dtNow, 90 * s);
            r.Seat(this, Heli.SX, Heli.SY, 0);
            yield return null;
          }
          P.f1 = 0.6f;
          t1 = Now;
          while (Now - t1 < 0.12) {
            r.Fly(r.x + r.dir * 9 * u, r.y, K.dtNow, 90 * s);
            r.Seat(this, Heli.SX, Heli.SY, 0);
            yield return null;
          }
        }
        r.smoke = false;
        r.power = 1;
        P.eyes = "closed";
        q.v += 3;
        t0 = Now;
        bool said = false;
        while (Now - t0 < 2.4) {
          r.rpm = Math.Min(1, r.rpm + K.dtNow * 2);
          r.Fly(r.x + r.dir * 30 * u, cy, K.dtNow, 120 * s);
          r.Seat(this, Heli.SX, Heli.SY, 0);
          HeliHands(r);
          if (!said && Now - t0 > 0.7) {
            said = true;
            P.eyes = "happy";
            SayX("heli.cough");
          }
          yield return null;
        }
        r.rpm = 1;
        P.eyes = null;
      }   // hovers and waves to both sides
      else if (way == 1) {
        t0 = Now;
        P.eyes = "happy";
        while (Now - t0 < 3.0) {
          float k = (float)(Now - t0);
          r.Fly(mid, cy + 4 * u * Sin2(k * 2.2), K.dtNow, 90 * s);
          r.Seat(this, Heli.SX, Heli.SY, 0);
          P.turn = k < 1.5f ? 14 : -20;
          P.a1 = 1.9f + 0.6f * Sin2(Now * 14);
          yield return null;
        }
        P.a1 = 0;
        P.eyes = null;
        P.turn = 42;
      }
      bool crash = way == 2;
      yield return HeliGo(r, sp.x, crash ? sp.y - 52 * u : cy, 430, 9);
      dir = r.dir;
      // much too fast: up again at the last moment, once round, and once more
      if (way == 3) {
        yield return HeliGo(r, sp.x + r.dir * 6 * u, sp.y - 14 * u, 260, 1.5);
        P.eyes = "big";
        K.Bang(this);
        r.rockV += 90;
        float x2 = Cl(sp.x + r.dir * 80 * u, mon.Min + 34 * u, mon.Max - 34 * u);
        yield return HeliGo(r, x2, cy, 420, 2.4);
        SayX("heli.again");
        P.eyes = "strain";
        r.dir = dir = sp.x >= r.x ? 1 : -1;
        yield return HeliGo(r, sp.x, cy, 260, 5);
        P.eyes = null;
      }
      if (crash) {
        // a kick, and it falls to pieces
        yield return HeliCrash(r, sp);
        costume = null;
        P.eyes = null;
        yield return HopOut(r, sp, -r.dir * 17 * u);
        if (!OnSurf) yield break;
        act.prio = 1;
        yield return Dizzy(1.5);
        if (!OnSurf) yield break;
        dir = r.x >= X ? 1 : -1;
        P.turn = 48;
        P.eyes = "grumpy";
        yield return 0.9f;
        yield return Go(r.x - dir * 15 * u, "walk", 1);
        if (!OnSurf) yield break;
        P.lean = -8;
        yield return 0.2f;
        P.lean = 12;
        P.f1 = 2;
        VX = dir * 40 * s;
        yield return 0.09f;
        float rx = r.x;
        Bits(r.x, r.y - 12 * u, 22, "#E5484D", "#A82E36", "#F3D9B1", "#3A3A46", "#BFE8FF");
        r.Puffs(10, 10);
        r.End();
        Thing toy = Air("helitoy", rx, Y - 10 * u);
        toy.Throw(dir * 14 * s, -150 * s, 160 * dir);
        P.eyes = "big";
        Hop(14);
        while (surf == "air") yield return null;
        P.lean = 0;
        P.f1 = 0;
        yield return 0.5f;
        dir = -dir;
        P.turn = 20;
        P.eyes = "sly";
        yield return 0.6f;
        dir = -dir;
        yield return 0.6f;
        P.eyes = null;
        // in the middle of the bits lies the little toy
        yield return LookTwice(toy.x, toy.y);
        if (!OnSurf) yield break;
        P.lx = P.ly = 0;
        P.eyes = null;
        yield return Go(toy.x - (toy.x >= X ? 1 : -1) * 9 * u, "walk");
        if (!OnSurf) yield break;
        dir = toy.x >= X ? 1 : -1;
        P.turn = 44;
        yield return Grab(toy);
        P.a1 = 1.5f;
        P.f1 = 1.4f;
        yield return For(0.9, delegate(float k) {
          hold[1].ang = 22 * Sin2(k * 40) * (1 - k);
          P.lean = 6;
          P.eyes = "closed";
        });
        hold[1].ang = 0;
        P.lean = 0;
        P.eyes = null;
        SayX("heli.pieces");
        yield return 2.0f;
        P.eyes = "happy";
        yield return 0.4f;
        P.eyes = null;
        yield return Stow(1);
      } else {
        yield return HeliLand(r, sp);
        costume = null;
        q.v += 3;
        P.eyes = "happy";
        t0 = Now;
        while (Now - t0 < 0.8) {
          r.Seat(this, Heli.SX, Heli.SY, 0);
          P.turn = 14;
          yield return null;
        }
        P.eyes = null;
        yield return HopOut(r, sp, -r.dir * 17 * u);
        if (!OnSurf) yield break;
        act.prio = 1;
        yield return SeaLegs(1.3f);
        dir = r.x >= X ? 1 : -1;
        P.turn = 40;
        P.eyes = "happy";
        SayX("heli.done");
        for (int i = 0; i < 3; i++) {
          P.a1 = 1.3f;
          P.f1 = 2;
          r.rockV += 14;
          yield return 0.18f;
          P.a1 = 1.0f;
          yield return 0.18f;
        }
        P.a1 = P.f1 = 0;
        yield return 1.0f;
        P.eyes = null;
        // clap, clap: small again
        yield return Claps(2);
        yield return 0.2f;
        yield return Deflate(r);
        yield return 0.35f;
        if (!OnSurf) yield break;
        yield return Go(Room(r.x - dir * 11 * u), "walk");
        if (!OnSurf) yield break;
        yield return Bend(0.3f);
        r.End();
        Take(1, "helitoy");
        yield return Unbend();
        P.a1 = 0.9f;
        P.f1 = 1.5f;
        yield return Polish(2);
        yield return Stow(1);
        yield return 0.2f;
      }
    } finally {
      if (r != null) r.Let();
      if (costume == "headphones") costume = null;
    }
  }

  // ================= hot air balloon =================
  // lifts the burner's cord and lets go of it again; what the burner does about it is told by f (0..1)
  IEnumerator Cord(HotAir r, float sec, Action<float> f) {
    NoHands();
    P.turn = 0;
    P.a1 = 2.4f;
    P.ly = -1;
    q.v -= 2;
    yield return For(sec, delegate(float k) {
      InBasket(r, 0);
      if (k > 0.45f) P.a1 = 1.2f;
      f(k);
    });
    P.a1 = 0;
  }
  public IEnumerator S_HotAir() {
    // 0 the cloth comes down on him, 1 a leak, 2 it flies on without him
    if (!OnSurf) yield break;
    Goal sp = FarSpot(330, 34, 0.45, 0.25);
    if (Math.Abs(sp.x - X) > 950 * s && sp.m == mon)
      sp = sp.Win ? sp : new Goal(K, mon, X + Math.Sign(sp.x - X) * Rnd(500, 900) * s);
    HotAir r = null;
    int end = Way(3);
    if (sp.Win && end == 1) sp = new Goal(K, mon, sp.x);
    double t0;
    try {
      // one paw up: where does the wind come from?
      yield return LookTo(sp);
      P.lx = 0;
      yield return RoomFor(20, 44);
      if (!OnSurf) yield break;
      int wd = dir;
      P.turn = 14;
      P.eyes = "closed";
      P.a1 = 2.4f;
      yield return 0.5f;
      for (int i = 0; i < 3; i++) {
        Gust(3, wd);
        K.At(this, delegate {
          PFx f = K.Fx("leaf", X - wd * 34 * u, Y - Rnd(16, 26) * u);
          f.vx = wd * Rnd(120, 170) * s;
          f.vy = Rnd(2, 14) * s;
          f.life = 1.6f;
          f.col = Ink.H("#7FBF6A");
        });
        P.lean = 3 * wd * dir;
        yield return 0.45f;
      }
      P.lean = 0;
      P.eyes = null;
      P.lx = dir;
      SayX("hotair.wind");
      yield return 1.9f;
      P.lx = 0;
      P.a1 = 0;
      if (!OnSurf) yield break;
      yield return HatDown();
      if (!OnSurf) yield break;
      yield return Fetch(1, "basket");
      yield return Smile(0.6f);
      yield return Bend(0.3f);
      P.h1 = null;
      r = new HotAir(this);
      r.sz = FORE;
      r.fill = 0;
      r.drapeX = -dir;
      r.x = Cl(X + dir * 15 * u, SurfMin(), SurfMax());
      r.y = Y;
      r.landY = Y;
      r.dir = 1;
      yield return Unbend();
      if (!OnSurf) yield break;
      yield return Inflate(r);
      if (!OnSurf) yield break;
      yield return 0.4f;
      act.prio = 2;
      yield return HopIn(r, HotAir.SX, HotAir.SY);
      if (surf != "wall") yield break;
      r.swayV += 4;
      // the cord: nothing. Again: a little smoke. Again: FIRE
      yield return Cord(r, 0.8f, delegate(float k) { });
      P.turn = 10;
      t0 = Now;
      while (Now - t0 < 0.6) {
        InBasket(r, 0);
        P.lx = 0.5f * dir;
        yield return null;
      }
      P.lx = 0;
      yield return Cord(r, 0.9f, delegate(float k) {
        if (k > 0.3f && k < 0.6f && Chance(0.3)) {
          V b1 = r.At(0, -18);
          K.At(this, delegate {
            PFx f = K.Fx("smoke", b1.x + Rnd(-2, 2) * u, b1.y);
            f.vy = -24 * s;
            f.life = 0.7f;
          });
        }
      });
      P.eyes = "grumpy";
      t0 = Now;
      while (Now - t0 < 0.7) {
        InBasket(r, 0);
        yield return null;
      }
      P.eyes = null;
      yield return Cord(r, 0.25f, delegate(float k) { });
      r.burn = 1;
      P.eyes = "big";
      q.v -= 6;
      hip.v -= 20;
      t0 = Now;
      while (Now - t0 < 0.9) {
        InBasket(r, 0);
        P.a0 = P.a1 = 1.9f;
        P.hip = 1.7f;
        P.ly = -0.6f;
        P.bx = 0.25f * Sin2(Now * 50);
        yield return null;
      }
      r.burn = 0;
      P.bx = 0;
      P.hip = 3;
      P.a0 = P.a1 = 0;
      SayX("hotair.fire");
      t0 = Now;
      while (Now - t0 < 2.0) {
        InBasket(r, 0);
        P.turn = 8;
        P.ly = 0;
        if (Now - t0 > 0.9) P.eyes = null;
        yield return null;
      }
      yield return HotFill(r, 5, 5.5f);
      // it wants to go up but it is too heavy: tiptoe, down again. Out with the sand
      float y0 = r.y;
      for (int j = 0; j < 2; j++) {
        t0 = Now;
        while (Now - t0 < 0.9) {
          float k = (float)(Now - t0) / 0.9f;
          r.y = y0 - (3 + 3 * j) * u * Sin2(k * 3.14159);
          r.tilt = 3 * Sin2(k * 8);
          InBasket(r, 0);
          P.eyes = k > 0.5f ? "big" : "happy";
          yield return null;
        }
        r.y = y0;
        q.v -= 4;
        K.Dust(r.x, y0, 3, s);
        t0 = Now;
        while (Now - t0 < 0.35) {
          InBasket(r, 0);
          yield return null;
        }
      }
      P.eyes = null;
      SayX("hotair.heavy");
      P.turn = 40;
      P.ly = 1;
      t0 = Now;
      while (Now - t0 < 2.0) {
        InBasket(r, 5);
        P.turn = Now - t0 < 1 ? 40 : -40;
        yield return null;
      }
      P.turn = 40;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.4f;
        P.f1 = 3;
        dir = i == 0 ? 1 : -1;
        r.bags = 1 - i;
        V p = r.At(i == 0 ? 13 : -13, -8);
        Thing bag = Air("sandbag", p.x, p.y + 4 * u, 2);
        bag.landY = y0;
        bag.Throw(dir * 30 * s, -40 * s, dir * 90);
        bag.Let();
        q.v += 3;
        t0 = Now;
        while (Now - t0 < 0.4) {
          InBasket(r, 0);
          r.y -= (i == 0 ? 10 : 46) * s * K.dtNow;
          r.landY = y0;
          yield return null;
        }
        K.Dust(p.x, y0, 3, s);
        P.a1 = P.f1 = 0;
        if (i == 0) {
          P.eyes = "big";
          t0 = Now;
          while (Now - t0 < 0.8) {
            InBasket(r, 0);
            P.ly = 1;
            r.tilt = 3 * Sin2((Now - t0) * 7);
            yield return null;
          }
          P.eyes = null;
        }
      }
      r.landY = float.NaN;
      r.vy = -46 * s;
      r.lift = 0.6f;
      dir = sp.x >= X ? 1 : -1;
      float cy = Cruise(sp, 38, 70);
      cy = Math.Max(cy, mon.scr.Top + 98 * r.k + 6);
      // up there it is quiet. A cup of cocoa over the rim
      yield return HotFly(r, new Goal(K, mon, Lerp(r.x, sp.x, 0.3f)), cy, 3.5);
      SayX("hotair.up");
      t0 = Now;
      while (Now - t0 < 2.4) {
        r.Drift(Lerp(r.x, sp.x, 0.3f), cy, K.dtNow, 60 * s);
        InBasket(r, 0);
        if (r.burn > 0) {
          NoHands();
          P.turn = 0;
          P.a1 = 2.4f;
          P.ly = -1;
        } else {
          P.a1 = 0;
          Rim(r);
          P.turn = 38;
          P.ly = 0.8f;
          P.eyes = "happy";
        }
        yield return null;
      }
      NoHands();
      P.eyes = null;
      P.ly = 0;
      P.a1 = 0;
      Take(1, "cup");
      P.turn = 24;
      HotAir r1 = r;
      yield return Along(Sips(2), delegate {
        r1.Drift(sp.x, cy, K.dtNow, 34 * s);
        r1.burn = 0;
        InBasket(r1, 0);
        P.turn = 24;
      });
      P.on1 = P.front = false;
      P.h1 = null;
      P.a1 = 0;
      // a leak: it whistles round like a balloon somebody let go
      if (end == 1) {
        yield return HotFly(r, new Goal(K, mon, Lerp(r.x, sp.x, 0.5f)), cy, 5);
        K.Bang(this);
        P.eyes = "big";
        r.torn = true;
        r.burn = 0;
        V h = r.At(16, -70);
        K.Spark(h.x, h.y, 5);
        t0 = Now;
        Lift();
        float a = dir > 0 ? 0.3f : 2.8f, r0 = 0;
        while (Now - t0 < 2.8) {
          float e1 = (float)(Now - t0);
          a += K.dtNow * 6.4f * dir;
          r.vx += ((float)Math.Cos(a) * 330 * s + dir * 70 * s - r.vx) * Math.Min(1, K.dtNow * 5);
          r.vy += ((float)Math.Sin(a) * 250 * s + 26 * s - r.vy) * Math.Min(1, K.dtNow * 5);
          r.x = Cl(r.x + r.vx * K.dtNow, mon.Min + 14 * u, mon.Max - 14 * u);
          r.y = Math.Min(mon.ground - 8 * u, r.y + r.vy * K.dtNow);
          r0 += dir * K.dtNow * 200;
          r.tilt = r0;
          r.fill = 1 - 0.3f * e1 / 2.8f;
          InBasket(r, 0);
          P.turn = 20;
          P.a0 = 2 + Sin2(Now * 21);
          P.a1 = 2 - Sin2(Now * 21);
          P.mouth = "open";
          yield return null;
        }
        P.mouth = null;
        int lk = r.look;
        r.Let();
        surf = "air";
        scripted = false;
        VX = r.vx * 0.3f;
        VY = 0;
        fallFrom = Y;
        airSince = Now;
        while (surf == "air") {
          flail = 1;
          yield return null;
        }
        P.a0 = P.a1 = 0;
        act.prio = 1;
        yield return Dizzy(1.8);
        if (!OnSurf) yield break;
        SayX("hotair.leak");
        P.turn = 14;
        P.ly = -0.8f;
        yield return 2.2f;
        P.ly = 0;
        // what is left of it comes down on his head: a bit of cloth
        Thing rag = Air("clothball", X + dir * 9 * u, mon.scr.Top - 8 * u, 2);
        rag.q.n = lk;
        rag.glide = 205;
        rag.Throw(0, 0, 0);
        P.ly = -1;
        t0 = Now;
        while (!rag.rest && Now - t0 < 9 && OnSurf) {
          LookAt(rag.x, rag.y, false);
          yield return null;
        }
        if (!OnSurf) yield break;
        P.lx = 0;
        P.ly = 0.6f;
        yield return 0.6f;
        P.ly = 0;
        yield return Beside(rag.x, 9, "walk");
        if (!OnSurf) yield break;
        yield return Grab(rag);
        yield return Sigh();
        yield return Stow(1);
        yield break;
      }
      yield return HotFly(r, sp, cy, 12);
      yield return HotLand(r, sp);
      // he steps out, and without him it is too light: up it goes
      if (end == 2) {
        P.eyes = "happy";
        float dx = (Chance(0.5) ? 1 : -1) * 19 * u;
        yield return HopOut(r, sp, dx);
        if (!OnSurf) yield break;
        act.prio = 1;
        r.dir = 1;
        r.Let();
        r.vy = -30 * s;
        HotAir r2 = r;
        dir = r.x >= X ? 1 : -1;
        P.turn = 34;
        P.ly = -0.3f;
        P.eyes = null;
        yield return 0.6f;
        yield return LookTwice(r.x, r.y - 20 * u);
        P.a1 = 1.9f;
        P.f1 = 1;
        Hop(14);
        while (surf == "air") yield return null;
        Hop(18);
        while (surf == "air") yield return null;
        if (!OnSurf) yield break;
        P.a1 = 0;
        P.f1 = 0;
        t0 = Now;
        while (Now - t0 < 1.3) {
          P.lean = -6;
          LookAt(r2.x, r2.y, false);
          yield return null;
        }
        P.lean = 0;
        P.eyes = "sad";
        SayX("hotair.gone");
        yield return 1.7f;
        P.eyes = null;
        P.ly = -0.9f;
        for (int i = 0; i < 4; i++) {
          P.a1 = 2.2f;
          yield return 0.17f;
          P.a1 = 1.4f;
          yield return 0.17f;
        }
        P.a1 = 0;
        P.ly = 0;
        yield return Shrug();
      }   // the cloth comes down on top of him; a bump wanders about under it
      else {
        t0 = Now;
        r.drapeX = Chance(0.5) ? 1 : -1;
        P.ly = -1;
        P.eyes = "happy";
        while (Now - t0 < 0.8) {
          InBasket(r, 0);
          yield return null;
        }
        P.eyes = "big";
        t0 = Now;
        while (Now - t0 < 1.7) {
          float k = (float)(Now - t0) / 1.7f;
          r.fill = Lerp(1, 0.02f, Ease(k));
          InBasket(r, 0);
          P.a0 = P.a1 = k > 0.45f ? 2.2f : 0.5f;
          yield return null;
        }
        P.eyes = null;
        yield return HopOut(r, sp, r.drapeX * 22 * u);
        if (!OnSurf) yield break;
        act.prio = 1;
        ClothOn c = new ClothOn(this, r.look);
        r.bare = true;
        try {
          yield return UnderCloth(c, r);
        } finally {
          c.Let();
        }
      }
    } finally {
      NoHands();
      if (P.h1 == "cup") P.h1 = null;
      if (r != null) {
        r.dir = 1;
        r.Let();
      }
    }
  }

  // ================= the superhero =================
  public IEnumerator S_Hero() {
    // 0 he saves a flower, 1 the cape over his face, 2 no power left, 3 a foot on his own cape
    if (!OnSurf) yield break;
    Goal sp = FarSpot(480, 26, 0.5, 0.4);
    Cape c = null;
    int way = Way(4), lk = Chance(0.6) ? 0 : rnd.Next(4);
    if (way == 1 && !WallSide(sp.x >= X ? 1 : -1)) {
      if (WallSide(sp.x >= X ? -1 : 1))
        sp = new Goal(K, mon, Cl(X - Math.Sign(sp.x - X) * 500 * s, mon.Min, mon.Max));
      else way = 0;
    }
    if (way == 0 && sp.Win) sp = new Goal(K, mon, Cl(sp.x, mon.Min + 20 * u, mon.Max - 20 * u));
    Thing pot = null;
    double t0;
    try {
      // is anybody looking? A whirl, and there he stands
      yield return RoomFor(24, 40);
      if (!OnSurf) yield break;
      P.turn = 34;
      P.eyes = "sly";
      P.lx = dir;
      yield return 0.6f;
      dir = -dir;
      yield return 0.7f;
      dir = -dir;
      yield return 0.4f;
      P.lx = 0;
      yield return Whirl(1.0f, delegate {
        c = new Cape(this, lk);
        costume = "";
      });
      if (!OnSurf || c == null) yield break;
      yield return HeroStand(c, 0.9f);
      SayX("hero.here");
      yield return HeroStand(c, 2.0f);
      if (!OnSurf) yield break;
      dir = -dir;
      c.blow = 1;
      P.eyes = "hero";
      P.turn = 30;
      P.a1 = 2.4f;
      P.lean = -5;
      q.v += 4;
      yield return 0.9f;
      dir = -dir;
      P.a1 = 0;
      P.a0 = 2.4f;
      q.v += 4;
      yield return 0.8f;
      P.a0 = 0;
      P.lean = 0;
      c.blow = 0;
      // the first jump, both paws ahead: flat on his front
      dir = sp.x >= X ? 1 : -1;
      P.eyes = "hero";
      P.turn = 44;
      yield return Windup(0.8f);
      if (!OnSurf) yield break;
      act.prio = 2;
      IntPtr on = surf == "win" ? winH : IntPtr.Zero;
      float xa = X, ya = Y, x1 = Room(X + dir * 24 * u);
      Lift();
      yield return For(0.62, delegate(float k) {
        X = Lerp(xa, x1, k);
        Y = ya - 16 * u * Sin2(k * 3.14159);
        P.lean = 28 + 50 * k;
        P.turn = 50;
        P.a0 = P.a1 = 2.4f;
        P.f1 = 1.5f;
        P.eyes = k > 0.55f ? "herobig" : "hero";
      });
      Y = ya;
      HeroOff();
      if (!Down1(on, 9)) {
        Drop0(0, 0);
        yield return Falling(null);
        yield break;
      }
      act.prio = 1;
      P.lean = 78;
      P.turn = 50;
      P.hip = 1.2f;
      P.a0 = P.a1 = 2;
      P.eyes = "heroshut";
      float x2 = Room(X + dir * 9 * u), x3 = X;
      scripted = true;
      yield return For(0.5, delegate(float k) {
        X = Lerp(x3, x2, Ease(k));
        if (Chance(0.3)) K.Dust(X + dir * 8 * u, Y, 1, s);
      });
      scripted = false;
      P.a0 = P.a1 = 0.3f;
      yield return 0.6f;
      if (!OnSurf) yield break;
      SayX("hero.flop");
      yield return 2.0f;
      P.lean = 0;
      P.hip = 3;
      P.a0 = P.a1 = 0;
      q.v += 4;
      P.turn = 24;
      P.eyes = null;
      yield return 0.4f;
      if (!OnSurf) yield break;
      yield return Dusting();
      P.turn = 34;
      P.lx = dir;
      yield return 0.4f;
      dir = -dir;
      yield return 0.5f;
      P.lx = 0;
      yield return HeroStand(c, 0.8f);
      if (!OnSurf) yield break;
      // and now properly
      act.prio = 2;
      dir = sp.x >= X ? 1 : -1;
      float cy = Cruise(sp, 30, 60) - 7 * u;
      yield return HeroUp(-1.5708f + dir * 0.25f);
      if (surf != "wall") yield break;
      int d = dir;
      yield return HeroTo(X + d * 60 * u, cy, 640, 3.4f, 24 * u, 1.2);
      if (Y - 80 * u > mon.scr.Top) yield return HeroLoop(26, 1);
      // half way he stops and stands in the air, for everybody to see
      float hx = Lerp(X, sp.x, way == 1 ? 0.2f : 0.4f);
      if (Math.Abs(hx - X) < 50 * u) {
        int d1 = X + d * 70 * u > mon.scr.Right || X + d * 70 * u < mon.scr.Left ? -d : d;
        hx = X + d1 * 50 * u;
      }
      yield return HeroTo(hx, cy, 640, 3.4f, 26 * u, 2.5);
      yield return HeroHover(c, 1.1f);
      SayX("hero.up");
      yield return HeroHover(c, 2.3f);
      d = sp.x >= X ? 1 : -1;
      // a flower falls out of the sky. He is there in time, sets it down softly, and it is grateful
      if (way == 0) {
        pot = Air("flower", Cl(Lerp(X, sp.x, 0.7f), mon.Min + 30 * u, mon.Max - 30 * u), mon.scr.Top - 4 * u);
        pot.q.a = 1;
        pot.glide = 74;
        pot.Throw(0, 0, 0);
        K.Bang(this);
        P.eyes = "herobig";
        t0 = Now;
        while (Now - t0 < 7) {
          float dx = pot.x - X, dy = pot.y - 5 * u - (Y - 7.5f * u);
          if (dx * dx + dy * dy < 12 * u * 12 * u) break;
          yield return HeroTo(pot.x, pot.y - 5 * u, 620, 4.6f, 9 * u, 0.09);
          P.eyes = "herobig";
        }
        if (!pot.gone) {
          yield return Snatch(pot);
          q.v += 5;
          Stars(6);
        }
        pot = null;
        P.eyes = "hero";
        d = Math.Cos(ha) >= 0 ? 1 : -1;
        if (Y - 70 * u > mon.scr.Top && Y + 60 * u < mon.ground) yield return HeroLoop(22, 1);
        sp.x = Cl(X + d * Rnd(60, 110) * u, mon.Min + 24 * u, mon.Max - 24 * u);
        if (Math.Abs(sp.x - X) < 40 * u) sp.x = Cl(X - d * 90 * u, mon.Min + 24 * u, mon.Max - 24 * u);
        yield return HeroTo(sp.x, sp.y - 46 * u, 520, 4.4f, 18 * u, 4);
        // feet first and slowly, as if he had done it a thousand times
        HeroOff();
        P.turn = 26;
        P.eyes = "hero";
        P.lean = 0;
        t0 = Now;
        while (Now - t0 < 5) {
          float dt = K.dtNow;
          P.a1 = 1.9f;
          P.f1 = 1.2f;
          P.a0 = 0.8f;
          P.tuck = Cl((sp.y - Y) / (20 * u), 0, 0.5f);
          X += Cl(sp.x - X, -90 * s * dt, 90 * s * dt);
          Y += Cl((sp.y - Y) * 1.7f, 34 * s, 170 * s) * dt;
          if (Y >= sp.y - 0.2f * u) break;
          yield return null;
        }
        Y = sp.y;
        HeroOff();
        if (!Down1(sp.h, 3)) {
          Drop0(0, 0);
          yield return Falling(null);
          yield break;
        }
        act.prio = 1;
        yield return 0.3f;
        yield return Bend(0.35f);
        P.h1 = null;
        Thing fl = Put("flower", X + dir * 10 * u);
        fl.q.a = 1;
        double tf = Now;
        fl.onTick = delegate(Thing z) { z.tilt = 5 * Sin2((z.K.tNow - tf) * 2.2); };
        yield return Unbend();
        if (!OnSurf) yield break;
        yield return StepBack(5, 0.4f);
        yield return HeroStand(c, 0.7f);
        SayX("hero.saved");
        yield return HeroStand(c, 1.6f);
        K.At(this, delegate {
          PFx h = K.Fx("heart", fl.x, fl.y - 12 * u);
          h.vy = -24 * s;
        });
        q.v += 3;
        P.blush = true;
        P.eyes = "happy";
        yield return 1.0f;
        P.blush = false;
        P.turn = 34;
        P.lean = 16;
        P.eyes = "heroshut";
        P.a0 = P.a1 = 0.3f;
        yield return 0.7f;
        P.lean = 0;
        P.a0 = P.a1 = 0;
        if (!OnSurf) yield break;
        Cape c0 = c;
        yield return Whirl(0.9f, delegate {
          c0.End();
          costume = null;
        });
        c = null;
        if (!OnSurf) yield break;
        yield return Beside(fl.x, 9, "walk");
        if (!OnSurf || fl.gone) yield break;
        yield return Grab(fl);
        P.a1 = 1.7f;
        P.f1 = 1;
        P.eyes = "closed";
        P.lean = 5;
        yield return 0.9f;
        P.lean = 0;
        P.eyes = "happy";
        yield return 0.4f;
        yield return Stow(1);
        yield return Incognito();
        yield break;
      }   // the cape blows over his face. He flies on, straight into the edge of the screen, and slides down it
      else if (way == 1) {
        if (!WallSide(d)) d = -d;
        float wall = d > 0 ? mon.scr.Right : mon.scr.Left;
        yield return HeroTo(Lerp(X, wall, 0.45f), cy, 640, 3, 20 * u, 3);
        c.over = 1;
        P.eyes = "big";
        q.v += 4;
        double z = 0;
        t0 = Now;
        while (Now - t0 < 5) {
          ha = (d > 0 ? 0 : 3.14159f) + 0.5f * Sin2((Now - t0) * 7);
          hv += (430 * s - hv) * Math.Min(1, K.dtNow * 3);
          X += (float)Math.Cos(ha) * hv * K.dtNow;
          Y += (float)Math.Sin(ha) * hv * K.dtNow;
          HeroPose(0);
          P.on1 = false;
          P.a0 = 2 + Sin2(Now * 23);
          P.a1 = 2 - Sin2(Now * 23);
          if (d > 0 ? X > wall - 8 * u : X < wall + 8 * u) break;
          yield return null;
        }
        X = wall - d * 6.5f * u;
        HeroOff();
        dir = d;
        P.turn = 74;
        P.splay = 1;
        P.q = 0.26f;
        q.v += 14;
        P.a0 = P.a1 = 2.2f;
        K.At(this, delegate {
          K.Spark(wall - d * 3 * u, Centre.y, 8);
          for (int i = 0; i < 5; i++) {
            PFx f = K.Fx("star", X - d * 5 * u, Head.y);
            f.vx = -d * Rnd(20, 90) * s;
            f.vy = -Rnd(20, 90) * s;
            f.g = 120 * s;
            f.life = 0.9f;
          }
        });
        yield return 1.1f;
        z = Now;
        float v = (mon.ground - Y) / 3.0f;
        while (Y < mon.ground - 0.5f * u) {
          Y = Math.Min(mon.ground, Y + v * (1 - 0.9f * Sin2((Now - z) * 6.3)) * K.dtNow);
          X = wall - d * 6.5f * u;
          P.q = 0.2f;
          yield return null;
        }
        P.splay = 0;
        P.q = 0;
        X = Cl(X, mon.Min, mon.Max);
        OnTheGround(6);
        act.prio = 1;
        P.turn = 30;
        dir = -d;
        yield return 0.9f;
        yield return Uncover(c);
        P.eyes = "grumpy";
        P.turn = 60;
        yield return 0.8f;
        SayX("hero.wall");
        yield return 2.0f;
        P.eyes = null;
      }   // the power runs out up there. He stops, looks at you, swims a bit, and goes down
      else if (way == 2) {
        float y0 = Y;
        HeroOff();
        P.turn = 14;
        P.lean = 0;
        P.eyes = "herobig";
        c.blow = 0;
        t0 = Now;
        while (Now - t0 < 1.2) {
          X += (float)Math.Cos(ha) * hv * K.dtNow;
          hv *= 0.93f;
          X -= OverEdge();
          Y = y0 + 1.5f * u * Sin2((Now - t0) * 5);
          P.ly = Now - t0 > 0.5 ? 1 : 0;
          yield return null;
        }
        P.ly = 0;
        t0 = Now;
        while (Now - t0 < 1.8) {
          float k = (float)(Now - t0) / 1.4f;
          P.a0 = 1.5f + 1.1f * Sin2(k * 30);
          P.a1 = 1.5f - 1.1f * Sin2(k * 30);
          flail = 1;
          Y = y0 + k * k * 5 * u;
          yield return null;
        }
        HeroOff();
        surf = "air";
        scripted = false;
        VX = VY = 0;
        fallFrom = Y;
        airSince = Now;
        yield return Falling(null);
        if (!OnSurf) yield break;
        act.prio = 1;
        c.over = 1;
        P.turn = 0;
        yield return 1.0f;
        yield return Uncover(c);
        P.turn = 44;
        dir = 1;
        P.eyes = "herobig";
        P.lx = 1;
        yield return 0.6f;
        dir = -1;
        yield return 0.6f;
        P.lx = 0;
        P.turn = 14;
        P.eyes = "half";
        SayX("hero.empty");
        yield return 2.0f;
        P.eyes = null;
      }   // lands on one paw, two proud steps, and a foot on his own cape
      else {
        yield return HeroTo(sp.x - d * 26 * u, cy, 680, 3.2f, 30 * u, 6);
        yield return HeroTo(sp.x, sp.y - 40 * u, 620, 5, 24 * u, 1.2);
        yield return HeroDown(sp, 1.5f);
        if (!OnSurf) yield break;
        act.prio = 1;
        yield return HeroStand(c, 1.0f);
        if (!OnSurf) yield break;
        P.eyes = "hero";
        yield return Go(Room(X + dir * 13 * u), "walk");
        if (!OnSurf) yield break;
        P.turn = 60;
        P.lean = -14;
        P.eyes = "herobig";
        P.a0 = P.a1 = 1.8f;
        q.v += 6;
        yield return 0.18f;
        P.lean = 24;
        yield return 0.12f;
        P.lean = 74;
        P.hip = 1.2f;
        P.eyes = "heroshut";
        yield return 0.16f;
        q.v -= 9;
        K.Dust(X + dir * 8 * u, Y, 7, s);
        c.over = 1;
        P.a0 = P.a1 = 0.3f;
        yield return 1.5f;
        P.lean = 0;
        P.hip = 3;
        P.turn = 24;
        q.v += 4;
        yield return 0.5f;
        yield return Uncover(c);
        P.eyes = null;
        P.turn = 20;
        SayX("hero.cape");
        yield return 2.0f;
      }
      if (!OnSurf) yield break;
      P.a0 = P.a1 = 0;
      P.turn = 0;
      Cape c1 = c;
      yield return Whirl(0.9f, delegate {
        c1.End();
        costume = null;
      });
      c = null;
      yield return Incognito();
    } finally {
      HeroOff();
      costume = null;
      P.splay = 0;
      P.hip = 3;
      P.h1 = null;
      if (pot != null) pot.Let();
      if (c != null) c.Let();
    }
  }
  // just a normal Clawd again. Whistles, looks about, knows nothing
  IEnumerator Incognito() {
    if (!OnSurf) yield break;
    yield return 0.3f;
    yield return Whistle(1.7f);
    if (!OnSurf) yield break;
    P.turn = 24;
    P.eyes = "sly";
    P.lx = dir;
    yield return 0.4f;
    dir = -dir;
    yield return 0.4f;
    P.lx = 0;
    SayX("hero.over");
    P.eyes = "happy";
    yield return 1.8f;
    P.eyes = null;
  }
}
