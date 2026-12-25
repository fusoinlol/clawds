// Clawd the desktop pet: stories he plays alone, third batch, first part: golf and the punchbag. Each one is a small film: how he
// gets the idea, the first tries, the big moment (another one each time), what comes of it, and he clears it away himself.
// How they are made: see clawd_pet_solo1.cs. What he says: clawd_pet_words_play3.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ---------- shared ----------
  void Ding(float x, float y, string col) {
    K.At(this, delegate {
      PFx f = K.Fx("ring", x, y);
      f.life = 0.35f;
      f.size = 0.8f;
      f.col = Ink.H(col);
      K.Spark(x, y, 5);
    });
  }
  void Ding(V p, string col) { Ding(p.x, p.y, col); }
  // a thing goes a straight way, at this speed, turning
  IEnumerator Fly1(Thing t, float x, float y, float speed, Action pose) {
    float x0 = t.x, y0 = t.y, L = (float)Math.Sqrt((x - x0) * (x - x0) + (y - y0) * (y - y0)), T =
        Math.Max(0.02f, L / (speed * s));
    t.fall = false;
    double t0 = Now;
    while (true) {
      float k = (float)Math.Min(1, (Now - t0) / T);
      t.x = Lerp(x0, x, k);
      t.y = Lerp(y0, y, k);
      t.tilt += 700 * K.dtNow;
      if (pose != null) pose();
      if (k >= 1) yield break;
      yield return null;
    }
  }
  // one long step: a flat hop that ends exactly there
  IEnumerator Stride(float x, float high) {
    if (!OnSurf) yield break;
    dir = x >= X ? 1 : -1;
    P.turn = 48;
    P.hip = 2.1f;
    P.q = -0.07f;
    P.a0 = P.a1 = -0.5f;
    yield return 0.13f;
    if (!OnSurf) yield break;
    P.hip = 3;
    P.q = 0;
    P.a0 = P.a1 = 1.4f;
    float g = G(s), vy = (float)Math.Sqrt(2 * g * high * s);
    VX = (x - X) / (2 * vy / g);
    Hop(high);
    while (surf == "air") {
      P.tuck = 0.6f;
      yield return null;
    }
    P.tuck = 0;
    if (!OnSurf) yield break;
    VX = 0;
    P.a0 = P.a1 = 0;
    q.v -= 3;
    yield return 0.12f;
  }
  // a round thing rolls along the floor to there and lies still
  IEnumerator RollOn(Thing b, float x, float sec) {
    float x0 = b.x, way = 0;
    b.fall = false;
    b.rest = false;
    yield return For(sec, delegate(float k) {
      float n = Lerp(x0, x, k * (2 - k));
      b.tilt += (n - b.x) / b.Low * 57.3f;
      way += n - b.x;
      b.x = n;
    });
    b.rest = true;
  }

  // ================= golf =================
  // stands at the ball, the club down
  void Stance() {
    P.turn = 24;
    P.a0 = 0.3f;
    P.f0 = 2;
    P.a1 = 0.3f;
    P.f1 = 1.6f;
    P.lean = 5;
    P.hip = 2.6f;
    hold[1].ang = 0;
  }
  // his hips. They take their time
  IEnumerator Waggle(float sec) {
    Look c = hold[1];
    P.ly = 0.9f;
    yield return For(sec, delegate(float k) {
      float w = Sin2(k * sec * 24);
      P.bx = 1.1f * dir * w;
      P.lean = 5 + 3 * w;
      c.ang = 6 * w;
    });
    P.bx = 0;
    P.lean = 5;
    c.ang = 0;
    yield return 0.18f;
  }
  // the club goes back and up
  IEnumerator SwingUp(float slow) {
    Look c = hold[1];
    P.eyes = "half";
    yield return For(slow, delegate(float k) {
      float q1 = Ease(k);
      c.ang = 205 * q1;
      P.a1 = 0.3f + 1.7f * q1;
      P.f1 = 1.6f - 2 * q1;
      P.lean = 5 - 14 * q1;
      P.turn = 24 + 20 * q1;
    });
    yield return 0.16f;
  }
  // and through. at = the moment it passes the ball
  IEnumerator SwingDown(Action at) {
    Look c = hold[1];
    P.eyes = "closed";
    bool hit = false;
    yield return For(0.13, delegate(float k) {
      c.ang = 205 - 330 * k;
      P.a1 = 2.0f - 1.2f * k;
      P.f1 = -0.4f + 3.4f * k;
      P.lean = -9 + 20 * k;
      if (hit || k < 0.6f) return;
      hit = true;
      q.v += 4;
      if (at != null) at();
    });
    P.a1 = 2.2f;
    P.f1 = 0.5f;
    c.ang = -205;
    P.lean = -4;
    P.turn = 34;
  }
  // down with the club, slowly
  IEnumerator Lower(float sec) {
    Look c = hold[1];
    float a = c.ang, h = P.a1, f = P.f1, l = P.lean;
    yield return For(sec, delegate(float k) {
      float e = Ease(k);
      c.ang = a * (1 - e);
      P.a1 = Lerp(h, 0.3f, e);
      P.f1 = Lerp(f, 1.6f, e);
      P.lean = Lerp(l, 0, e);
    });
    P.a0 = P.f0 = 0;
  }
  // a ball out of his back pocket, and it lies exactly there
  IEnumerator TeeUp(float x, float fl, Action<Thing> got) {
    yield return Fetch(0, "golfball");
    P.a0 = 1.1f;
    P.f0 = 2.6f;
    yield return 0.3f;
    if (!OnSurf) yield break;
    Thing b = Toss(0, 0, 0, 0, 2);
    if (b == null) yield break;
    b.keep = 0.4f;
    got(b);
    P.a0 = 2.2f;
    P.f0 = 1;
    yield return Lob(b, x, fl, 13 * u, 0);
    b.fall = false;
    b.sinks = false;
    b.rest = true;
    b.x = x;
    b.y = fl;
    b.tilt = 0;
    b.vx = b.vy = 0;
    Poof(x, fl, 1);
    P.a0 = P.f0 = 0;
  }
  // 0 gone! and then it comes down right in the hole, 1 the lawn flies, the ball stays, 2 round the edges of the
  // screen and onto his head, 3 stops on the lip
  public IEnumerator S_Golf() {
    if (!OnSurf) yield break;
    int way = Way(4);
    yield return RoomFor(30, 112);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, x0 = X, hx = Cl(X + d * 96 * u, SurfMin() + 14 * u, SurfMax() - 14 * u);
    double t0;
    // such a long empty floor. What could one do with that?
    P.turn = 40;
    P.lx = d;
    yield return 1.0f;
    P.lx = -0.7f * d;
    yield return 0.45f;
    P.lx = d;
    yield return 0.6f;
    P.lx = 0;
    yield return Think(1.0f);
    P.eyes = "star";
    q.v += 5;
    SayX("golf.idea");
    yield return 1.9f;
    P.eyes = null;
    if (!OnSurf) yield break;
    dir = d;
    // the lawn goes over there. One knock on the flag, it stands
    Thing g = Put("green", hx, 0);
    g.dir = 1;
    Spring shake = new Spring(0);
    g.onTick = delegate(Thing z) { z.q.a = Math.Abs(shake.To(0, 3, 0.12f, K.dtNow)); };
    yield return Unpack(g);
    if (!OnSurf || g.gone) yield break;
    P.turn = 44;
    P.ly = -0.5f;
    yield return 0.5f;
    P.a1 = 1.9f;
    P.f1 = 3;
    P.lean = 8;
    yield return 0.15f;
    shake.v = 24;
    P.a1 = P.f1 = 0;
    P.lean = 0;
    P.ly = 0;
    yield return 0.8f;
    yield return Nod(1);
    if (!OnSurf) yield break;
    // five long steps back, as long as they get with such legs
    float from = X;
    for (int i = 0; i < 5; i++) {
      yield return Stride(Lerp(from, x0, (i + 1) / 5f), 11);
      if (!OnSurf) yield break;
    }
    yield return 0.2f;
    dir = d;
    yield return Gauge(1.3f);
    if (!OnSurf) yield break;
    // a swing in the air. And one that takes him along
    yield return Fetch(1, "club");
    Look c = hold[1];
    dir = d;
    Stance();
    yield return 0.35f;
    yield return SwingUp(0.42f);
    if (!OnSurf) yield break;
    yield return SwingDown(delegate { Gust(3, d); });
    yield return 0.35f;
    P.eyes = "happy";
    yield return 0.6f;
    yield return Lower(0.35f);
    P.eyes = null;
    Stance();
    yield return 0.2f;
    if (!OnSurf) yield break;
    yield return SwingUp(0.5f);
    if (!OnSurf) yield break;
    yield return SwingDown(delegate { Gust(5, d); });
    yield return For(0.95, delegate(float k) {
      P.turn = 34 + 720 * (k * (2 - k));
      yaw.Snap(P.turn * dir);
      P.eyes = "big";
      c.ang = -90;
      P.a1 = 1.3f;
      P.f1 = 2;
      P.a0 = 1.3f;
      P.f0 = 1;
    });
    P.turn = 34;
    yaw.Snap(34 * dir);
    P.a0 = P.f0 = 0;
    c.ang = 0;
    P.a1 = 0.6f;
    yield return Dizzy(1.0);
    if (!OnSurf) yield break;
    // the ball. As soon as he puts the club down, he bumps it away
    dir = d;
    P.turn = 34;
    Thing b = null;
    float bx = X + d * 11 * u;
    yield return TeeUp(bx, fl, delegate(Thing z) { b = z; });
    if (!OnSurf || b == null) yield break;
    for (int i = 0; i < 2; i++) {
      P.eyes = null;
      Stance();
      c.ang = 26;
      yield return 0.35f;
      yield return For(0.12, delegate(float k) { c.ang = 26 - 44 * k; });
      Ding(b.x, fl - u, "#FFFFFF");
      float to = b.x + d * 13 * u;
      P.eyes = "big";
      P.lx = d;
      P.ly = 0.7f;
      yield return RollOn(b, to, 0.8f);
      c.ang = 0;
      if (!OnSurf) yield break;
      P.eyes = i == 0 ? null : "half";
      yield return i == 0 ? 0.3f : 0.6f;
      P.lx = P.ly = 0;
      P.a0 = P.f0 = 0;
      P.lean = 0;
      P.hip = 3;
      yield return Go(b.x - d * 11 * u, i == 0 ? "walk" : "sneak");
      if (!OnSurf) yield break;
      dir = d;
    }
    // so, very, very slowly
    P.eyes = "half";
    Stance();
    c.ang = 40;
    P.ly = 0.9f;
    yield return 0.3f;
    yield return For(1.4, delegate(float k) {
      c.ang = 40 * (1 - Ease(k));
      P.bx = 0.12f * Sin2(k * 60);
      P.q = 0.05f * k;
    });
    P.bx = 0;
    P.q = 0;
    yield return 0.5f;
    P.eyes = null;
    SayX("golf.stay");
    yield return 1.8f;
    if (!OnSurf) yield break;
    bx = b.x;
    // the hips, a look at the flag, and WHOOSH
    for (int i = 0; i < 2; i++) {
      P.ly = 0.9f;
      P.lx = 0.6f * d;
      yield return 0.35f;
      P.ly = -0.2f;
      P.lx = d;
      yield return 0.4f;
    }
    yield return Waggle(1.0f);
    if (!OnSurf) yield break;
    yield return SwingUp(0.42f);
    if (!OnSurf) yield break;
    yield return SwingDown(delegate { Gust(5, d); });
    yield return 0.5f;
    P.eyes = null;
    yield return Lower(0.4f);
    P.a0 = 2.2f;
    P.f0 = 1;
    P.lx = d;
    P.ly = -0.3f;
    yield return 0.9f;
    P.ly = -0.8f;
    yield return 0.7f;
    P.a0 = P.f0 = 0;
    P.lx = 0.5f * d;
    P.ly = 0.9f;
    yield return 0.5f;
    P.eyes = "big";
    q.v += 5;
    yield return 0.6f;
    P.eyes = "half";
    P.lx = P.ly = 0;
    SayX("golf.air");
    yield return 1.9f;
    if (!OnSurf) yield break;
    // now it counts
    P.eyes = null;
    Stance();
    yield return 0.3f;
    yield return Waggle(way == 1 ? 1.7f : 1.0f);
    if (!OnSurf) yield break;
    yield return SwingUp(0.45f);
    if (!OnSurf) yield break;
    yield return SwingDown(delegate {
      K.At(this, delegate {
        if (way != 1) K.Spark(bx, fl - 2 * u, 7);
        K.Dust(bx, fl, way == 1 ? 8 : 3, s);
      });
      if (way == 0) {
        b.walls = false;
        b.sinks = true;
        b.Throw(d * 130 * s, -2300 * s, 900);
      } else if (way == 3) b.Throw(d * 250 * s, -330 * s, 900);
    });
    if (way == 0) {
      // what a shot. Where is it?
      Gust(5, d);
      yield return 0.9f;
      P.eyes = "wink";
      yield return 0.5f;
      P.eyes = null;
      P.ly = -0.9f;
      P.lx = 0.5f * d;
      yield return 0.7f;
      yield return Lower(0.4f);
      b.fall = false;
      b.x = -9999;
      P.a0 = 2.2f;
      P.f0 = 1;
      P.ly = -0.9f;
      yield return 1.3f;
      P.lx = -0.6f * d;
      yield return 1.0f;
      P.lx = P.ly = 0;
      P.a0 = P.f0 = 0;
      SayX("golf.where");
      yield return 1.9f;
      if (!OnSurf) yield break;
      yield return Shrug();
      if (!OnSurf) yield break;
      // well, he has another one
      dir = d;
      P.turn = 34;
      Thing b2 = null;
      bx = X + d * 11 * u;
      yield return TeeUp(bx, fl, delegate(Thing z) { b2 = z; });
      if (!OnSurf || b2 == null) yield break;
      Stance();
      c.ang = 20;
      yield return For(0.5, delegate(float k) { c.ang = 20 * (1 - Ease(k)); });
      yield return Waggle(0.8f);
      if (!OnSurf) yield break;
      yield return SwingUp(0.45f);
      if (!OnSurf) yield break;
      // tock
      b.x = hx;
      b.y = mon.scr.Top - 6 * u;
      b.tilt = 0;
      b.Drop(fl, 0.5f);
      t0 = Now;
      while (b.y < fl - 2 * u && Now - t0 < 2) yield return null;
      b.End();
      stuff.Remove(b);
      shake.v = 46;
      Ding(hx, fl - 3 * u, "#FFFFFF");
      q.v += 5;
      P.eyes = "big";
      yield return 1.1f;
      if (!OnSurf) yield break;
      // he stays just like that. Only his eyes move
      P.lx = d;
      yield return 0.7f;
      P.lx = 0;
      LookCursor(false);
      yield return 0.9f;
      P.lx = P.ly = 0;
      P.eyes = "half";
      yield return Lower(0.7f);
      P.a1 = 0.3f;
      P.eyes = "sly";
      P.lx = -0.8f;
      yield return 0.45f;
      P.lx = 0.8f;
      yield return 0.45f;
      P.lx = 0;
      yield return Stow(1);
      if (!OnSurf || b2.gone) yield break;
      yield return Grab(b2);
      yield return Stow(1);
      if (!OnSurf) yield break;
      yield return Whistle(1.2f);
      P.turn = 14;
      P.eyes = "happy";
      SayX("golf.sure");
      yield return 1.9f;
      if (!OnSurf) yield break;
      yield return Hooray(2);
    } else if (way == 1) {
      // everything flew, only the ball did not
      Thing dv = Air("divot", bx, fl, 12);
      dv.Throw(-d * 26 * s, -640 * s, 500);
      bool sat = false;
      dv.onTick = delegate(Thing z) {
        if (!sat) return;
        V h = OnBody(0.5f, -9);
        z.x = h.x;
        z.y = h.y + U(0.8f);
        z.tilt = P.lean * dir * 0.7f;
        z.dir = dir;
      };
      Bits(bx, fl - u, 9, "#4FB05A", "#7A5230");
      yield return 0.4f;
      P.eyes = "happy";
      P.lx = d;
      P.ly = -0.8f;
      P.a1 = 1;
      c.ang = -90;
      t0 = Now;
      while (Now - t0 < 2.2) {
        if (dv.vy > 0 && dv.y > Head.y - 1.5f * u) break;
        dv.x += (X - dv.x) * Math.Min(1, K.dtNow * 2.6f);
        yield return null;
      }
      sat = true;
      dv.fall = false;
      dv.tilt = 0;
      q.v -= 7;
      hip.v -= 25;
      K.At(this, delegate { K.Dust(Head.x, Head.y, 4, s); });
      P.eyes = "closed";
      yield return 0.4f;
      P.eyes = "big";
      P.ly = -1;
      P.lx = 0;
      yield return 0.8f;
      P.ly = 0.9f;
      P.lx = d;
      yield return 0.8f;
      P.lx = P.ly = 0;
      P.eyes = null;
      if (!OnSurf) yield break;
      yield return Lower(0.3f);
      yield return Stow(1);
      if (!OnSurf) yield break;
      // green hair. He strokes it to one side, to the other side
      P.turn = 10;
      for (int i = 0; i < 4; i++) {
        P.a1 = 2.4f;
        P.f1 = i % 2 == 0 ? 1.6f : -0.4f;
        P.lean = i % 2 == 0 ? 4 : -4;
        Bits(Head.x, Head.y, 1, "#4FB05A");
        yield return 0.26f;
      }
      P.a1 = P.f1 = 0;
      P.lean = 0;
      P.eyes = "sly";
      P.turn = 34;
      yield return 0.35f;
      dir = -dir;
      yield return 0.6f;
      dir = -dir;
      yield return 0.3f;
      P.turn = 8;
      SayX("golf.hair");
      P.eyes = "happy";
      yield return 2.0f;
      P.eyes = null;
      if (!OnSurf || b.gone) yield break;
      // nobody said it had to be a club: he rolls the ball along with his foot
      dir = d;
      b.fall = false;
      float v = 0;
      Co cw = new Co();
      cw.Start(Go(hx - d * 13 * u, "sneak"));
      while (cw.Step(Now)) {
        float want = X + d * 10.5f * u;
        if ((want - b.x) * d > 0) v = 210 * s;
        v *= Math.Max(0, 1 - 2.2f * K.dtNow);
        b.x = d > 0 ? Math.Min(hx - U(3), b.x + v * K.dtNow) : Math.Max(hx + U(3), b.x - v * K.dtNow);
        b.tilt += d * v / U(1.4f) * 57 * K.dtNow;
        P.ly = 0.7f;
        if (!OnSurf) yield break;
        yield return null;
      }
      P.turn = 44;
      P.lx = -0.8f * d;
      yield return 0.5f;
      P.lx = 0.4f * d;
      yield return 0.4f;
      P.lean = 9;
      P.a1 = 0.6f;
      P.f1 = 3;
      yield return 0.12f;
      float s0 = b.x;
      yield return For(0.35, delegate(float k) {
        b.x = Lerp(s0, hx, k);
        b.y = fl - (k > 0.5f ? U(0.9f) : 0);
        b.tilt += d * 9;
      });
      b.End();
      stuff.Remove(b);
      shake.v = 20;
      Ding(hx, fl - 2 * u, "#FFFFFF");
      P.lean = 0;
      P.a1 = P.f1 = 0;
      P.ly = P.lx = 0;
      yield return 0.4f;
      yield return Hooray(1);
      if (!OnSurf) yield break;
      // a bow, and his hair falls off. That bit belongs over there anyway: he pats it flat
      dir = d;
      P.turn = 34;
      P.eyes = "closed";
      P.a1 = 0.6f;
      P.f1 = 1.6f;
      P.lean = 16;
      yield return 0.3f;
      sat = false;
      yield return Lob(dv, hx - d * 9 * u, fl - U(0.6f), 3 * u, d * 300);
      dv.fall = false;
      dv.sinks = false;
      dv.tilt = 0;
      dv.y = fl - U(0.6f);
      dv.rest = true;
      Poof(dv.x, fl, 3);
      P.eyes = "big";
      yield return 0.7f;
      P.lean = 0;
      P.a1 = P.f1 = 0;
      P.eyes = null;
      yield return 0.5f;
      if (!OnSurf || dv.gone) yield break;
      yield return Go(dv.x - d * 9 * u, "walk", 1.5f);
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 44;
      for (int i = 0; i < 4; i++) {
        P.a1 = 1.6f;
        P.f1 = 3;
        yield return 0.13f;
        P.a1 = 0.3f;
        P.lean = 9;
        q.v += 2;
        Bits(dv.x, fl - U(1), 2, "#4FB05A");
        float g0 = dv.q.grow;
        yield return For(0.08, delegate(float k) { dv.q.grow = g0 - 0.22f * k; });
        P.lean = 2;
        yield return 0.12f;
      }
      dv.End();
      stuff.Remove(dv);
      P.a1 = P.f1 = 0;
      P.lean = 0;
      P.eyes = "happy";
      yield return 0.7f;
    } else if (way == 2) {
      // a very good shot, only not in one line
      b.walls = false;
      float r = mon.scr.Right - U(1.4f), l = mon.scr.Left + U(1.4f), far = d > 0 ? r : l, near = d > 0 ? l : r;
      if (Math.Abs(far - X) > 900 * s) far = X + d * 900 * s;
      if (Math.Abs(near - X) > 700 * s) near = X - d * 700 * s;
      float hi = Math.Max(mon.scr.Top + U(2), fl - 300 * u);
      P.eyes = null;
      Action eye = delegate {
        P.eyes = "big";
        LookAt(b.x, b.y, false);
      };
      float[] wx = { far, X + d * 60 * u, near }, wy = { fl - 130 * u, hi, fl - 150 * u };
      for (int i = 0; i < 3; i++) {
        yield return Fly1(b, wx[i], wy[i], 1500 - 180 * i, eye);
        if (!OnSurf) yield break;
        Ding(b.x, b.y, "#FFFFFF");
        if (i == 1) {
          P.a1 = 0.8f;
          c.ang = 0;
          P.lean = 0;
        }
      }
      P.eyes = "strain";
      P.a0 = P.a1 = 1.2f;
      yield return Fly1(b, X, Head.y, 1150, null);
      if (!OnSurf) yield break;
      Bonk(1);
      P.turn = 14;
      b.x = X;
      b.y = Head.y - u;
      b.Throw(d * 72 * s, -240 * s, 500);
      P.a0 = P.a1 = 0;
      Empty(1);
      Thing cl = Air("club", X - d * 8 * u, fl - 6 * u, 0);
      cl.dir = d;
      cl.Throw(-d * 30 * s, -40 * s, -200);
      yield return 0.6f;
      if (!OnSurf) yield break;
      yield return Topple(-1);
      yield return 1.0f;
      P.eyes = "swirl";
      yield return 1.2f;
      P.eyes = null;
      yield return GetUp();
      if (!OnSurf) yield break;
      yield return Dizzy(1.0);
      if (!OnSurf) yield break;
      // club back into the bag. And the ball? Nobody has seen anything
      yield return Beside(cl.x, 10, "walk");
      if (!OnSurf || cl.gone) yield break;
      yield return Grab(cl);
      yield return Stow(1);
      if (!OnSurf || b.gone) yield break;
      dir = b.x >= X ? 1 : -1;
      P.turn = 34;
      P.ly = 0.6f;
      P.lx = dir;
      P.eyes = "half";
      yield return 0.9f;
      P.ly = 0;
      P.lx = -1;
      yield return 0.45f;
      P.lx = 1;
      yield return 0.45f;
      P.lx = 0;
      P.eyes = "sly";
      yield return 0.4f;
      yield return Beside(b.x, 11, "sneak", 0);
      if (!OnSurf || b.gone) yield break;
      yield return Grab(b);
      if (!OnSurf) yield break;
      P.a1 = 0.9f;
      P.f1 = 1;
      P.a0 = 0.4f;
      yield return Go(hx - d * 34 * u, "sneak");
      if (!OnSurf) yield break;
      dir = -d;
      P.turn = 34;
      P.lx = -0.8f;
      yield return 0.6f;
      P.lx = 0;
      yield return Go(hx - d * 12 * u, "sneak");
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 50;
      P.lean = 10;
      P.a1 = 0.7f;
      P.f1 = 3;
      yield return 0.4f;
      P.turn = 6;
      LookCursor(false);
      yield return 1.0f;
      P.lx = P.ly = 0;
      Empty(1);
      shake.v = 16;
      Ding(hx, fl - 2 * u, "#FFFFFF");
      P.lean = 0;
      P.a1 = P.f1 = 0;
      yield return 0.5f;
      SayX("golf.one");
      P.eyes = "happy";
      yield return 1.9f;
      if (!OnSurf) yield break;
      yield return Hooray(2);
    } else {
      // on, on, on. Oh
      P.eyes = null;
      bool landed = false;
      float lip = hx - d * U(3.0f);
      t0 = Now;
      while (Now - t0 < 8) {
        LookAt(b.x, b.y, false);
        if (b.hits > 0) landed = true;
        if (landed) {
          b.fall = false;
          float left = (lip - b.x) * d, v = Cl(left * 1.5f, 9 * s, 230 * s);
          b.x += d * v * K.dtNow;
          b.tilt += d * v / U(1.4f) * 57 * K.dtNow;
          b.y = fl - (Math.Abs(b.x - hx) < U(12.5f) ? U(0.9f) : 0);
          if (left < 0.4f * u) break;
          if (left < 26 * u) {
            P.eyes = "star";
            P.lean = 9;
          }
        }
        if (!OnSurf) yield break;
        yield return null;
      }
      P.eyes = "big";
      P.a0 = 0.8f;
      yield return 1.1f;
      P.lean = 0;
      P.a0 = 0;
      P.eyes = null;
      P.lx = P.ly = 0;
      yield return Lower(0.25f);
      yield return Stow(1);
      if (!OnSurf || b.gone) yield break;
      yield return Go(hx - d * 17 * u, "run");
      if (!OnSurf) yield break;
      // he gets down there and has a look. One blade of grass
      dir = d;
      P.turn = 50;
      P.hip = 1.6f;
      P.lean = 12;
      P.ly = 1;
      P.eyes = "half";
      yield return 0.9f;
      P.eyes = "wink";
      yield return 0.8f;
      P.eyes = "half";
      P.hip = 3;
      P.lean = 0;
      P.ly = 0.5f;
      P.turn = 30;
      SayX("golf.lip");
      yield return 1.9f;
      if (!OnSurf) yield break;
      // blow. And harder
      for (int i = 0; i < 2; i++) {
        P.turn = 50;
        P.hip = 2;
        P.lean = 12;
        P.ly = 0.8f;
        P.mouth = "o";
        P.eyes = i == 0 ? "half" : "strain";
        float deep = i == 0 ? 0.08f : 0.15f;
        yield return For(0.3f + 0.3f * i, delegate(float k) { P.q = deep * k; });
        P.q = -0.1f;
        Gust(3 + 4 * i, d);
        shake.v = 5 + 6 * i;
        yield return 0.45f + 0.3f * i;
        P.mouth = null;
        P.q = 0;
        P.eyes = "grumpy";
        yield return 0.6f;
        if (!OnSurf) yield break;
      }
      P.lean = 0;
      P.hip = 3;
      P.ly = 0;
      // then the floor has to help
      for (int i = 0; i < 2; i++) {
        yield return Windup(0.8f);
        if (!OnSurf) yield break;
        Hop(i == 0 ? 20 : 46);
        while (surf == "air") yield return null;
        if (!OnSurf || b.gone) yield break;
        P.a0 = P.a1 = P.f0 = P.f1 = 0;
        q.v -= 8;
        Poof(X, fl, 6 + 4 * i);
        shake.v = 9 + 6 * i;
        b.y -= (1.5f + i * 2) * u;
        float by = b.y;
        yield return For(0.2 + 0.05 * i, delegate(float k) { b.y = Lerp(by, fl - U(0.9f), k * k); });
        P.turn = 44;
        P.ly = 0.7f;
        P.eyes = "star";
        yield return 0.55f;
        P.eyes = "half";
        yield return 0.3f;
      }
      // enough. He turns his back on it, and there it goes
      P.ly = 0;
      dir = -d;
      P.turn = 34;
      yield return 0.2f;
      yield return Slump(1.3f);
      if (!OnSurf || b.gone) yield break;
      dir = -d;
      P.turn = 34;
      float bx0 = b.x;
      yield return For(0.5, delegate(float k) {
        b.x = Lerp(bx0, hx, k * k);
        b.tilt += d * 4;
      });
      b.End();
      stuff.Remove(b);
      shake.v = 30;
      Ding(hx, fl - 2 * u, "#FFFFFF");
      P.eyes = "big";
      q.v += 6;
      P.lx = -1;
      yield return 0.9f;
      P.lx = 0;
      dir = d;
      P.turn = 44;
      yield return 0.5f;
      yield return Go(hx - d * 15 * u, "walk", 1.5f);
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 50;
      P.lean = 12;
      P.ly = 1;
      yield return 1.0f;
      P.lean = 0;
      P.ly = 0;
      P.eyes = "star";
      P.turn = 14;
      q.v += 6;
      SayX("golf.plop");
      yield return 1.9f;
      if (!OnSurf) yield break;
      yield return Hooray(3);
    }
    if (!OnSurf || g.gone) yield break;
    Empty(1);
    P.eyes = null;
    yield return 0.3f;
    // the lawn goes home with him, and the ball with it
    yield return Beside(g.x, 21, "walk", 0);
    if (!OnSurf || g.gone) yield break;
    P.turn = 44;
    yield return 0.3f;
    yield return Pack(g);
    if (!OnSurf) yield break;
    P.eyes = null;
    yield return Dusting();
  }

  // ================= the punchbag =================
  // one punch: the paw goes out, the whole of him goes with it
  IEnumerator Jab(int paw, float pow, Action hit) {
    P.lean = -5;
    if (paw == 1) {
      P.a1 = 0.9f;
      P.f1 = -1;
    } else {
      P.a0 = 0.9f;
      P.f0 = -1;
    }
    yield return 0.05f;
    P.lean = 9 + 4 * pow;
    P.bx = 0.8f * dir;
    if (paw == 1) {
      P.a1 = 1.1f;
      P.f1 = 3;
    } else {
      P.a0 = 1.1f;
      P.f0 = 3;
    }
    q.v += 1.5f;
    yield return 0.05f;
    if (hit != null) hit();
    yield return 0.05f;
    P.lean = 3;
    P.bx = 0;
    P.a0 = P.a1 = 0.9f;
    P.f0 = P.f1 = 1.4f;
  }
  IEnumerator Gloves() {
    yield return Fetch(1, "glove");
    Take(0, "glove");
    P.a0 = P.a1 = 0.9f;
    P.f0 = P.f1 = 1.4f;
    q.v += 3;
    yield return 0.1f;
    for (int i = 0; i < 2; i++) {
      P.a0 = P.a1 = 1.1f;
      P.f0 = P.f1 = 2.6f;
      yield return 0.07f;
      Ding(OnBody(9, -5), "#FFFFFF");
      P.f0 = P.f1 = 1.2f;
      yield return 0.1f;
    }
  }
  // from one foot to the other, fists up
  IEnumerator Prance(double sec) {
    P.a0 = P.a1 = 0.9f;
    P.f0 = P.f1 = 1.4f;
    double t0 = Now;
    while (Now - t0 < sec) {
      float e = (float)(Now - t0);
      P.hip = 2.7f + 0.5f * Sin2(e * 22);
      P.bx = 0.8f * Sin2(e * 11);
      yield return null;
    }
    P.hip = 3;
    P.bx = 0;
  }
  // a glove leaves his paw and lies on the floor until he packs
  void Lose(List<Thing> gl, int paw, float vx, float vy, float av) {
    Thing z = Toss(paw, vx, vy, av, 2);
    if (z != null) {
      z.keep = 1.2f;
      gl.Add(z);
    }
  }
  // first the one, then the other: he shakes them off
  IEnumerator GlovesOff(List<Thing> gl) {
    for (int i = 0; i < 2; i++) {
      int paw = 1 - i;
      if (paw == 1) {
        P.a1 = 1.7f;
        P.f1 = 1.6f;
      } else {
        P.a0 = 1.7f;
        P.f0 = 1.6f;
      }
      yield return 0.14f;
      if (paw == 1) {
        P.a1 = 0.2f;
        P.f1 = 2;
      } else {
        P.a0 = 0.2f;
        P.f0 = 2;
      }
      q.v -= 2;
      yield return 0.05f;
      Lose(gl, paw, (paw == 1 ? 1 : -1) * dir * 34 * s, -30 * s, paw == 1 ? 200 : -200);
      yield return 0.16f;
    }
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.lean = 0;
  }
  // the bag into the suitcase, and both gloves after it
  IEnumerator RingHome(Thing b, List<Thing> gl) {
    yield return Beside(b.x, 20, "walk", 0);
    if (!OnSurf || b.gone) yield break;
    float cx = b.x;
    yield return Encase(b);
    Thing c0 = cased;
    gl.RemoveAll(delegate(Thing z) { return z == null || z.gone; });
    if (gl.Count > 0) {
      c0.q.a = 1;
      yield return 0.35f;
      if (!OnSurf || c0.gone) yield break;
      gl.Sort(delegate(Thing m, Thing n) { return Math.Abs(m.x - cx).CompareTo(Math.Abs(n.x - cx)); });
      foreach (Thing z in gl) {
        dir = z.x >= X ? 1 : -1;
        LookAt(z.x, z.y, false);
        P.a1 = 1.4f;
        P.f1 = 2;
        yield return 0.16f;
        List<Thing> one = new List<Thing>();
        one.Add(z);
        yield return InHops(one, c0);
        P.a1 = P.f1 = 0;
        P.lx = P.ly = 0;
        if (!OnSurf || c0.gone) yield break;
      }
      dir = cx >= X ? 1 : -1;
      P.turn = 44;
      P.a1 = 1;
      P.f1 = 3;
      P.lean = 6;
      yield return 0.1f;
      c0.q.a = 0;
      P.a1 = P.f1 = 0;
      P.lean = 0;
    }
    yield return 0.2f;
    yield return Grab(c0);
    yield return Stow(1);
  }
  // 0 it hits back, 1 it bursts, and then he has a beach, 2 it comes for a hug
  public IEnumerator S_Punch() {
    if (!OnSurf) yield break;
    int way = Way(3);
    yield return RoomFor(48, 50);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, bx = X + d * 30 * u;
    double t0;
    List<Thing> gl = new List<Thing>();
    // so much energy today, and nobody to box with. The last punch takes him along
    P.turn = 30;
    yield return Limber(2);
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 40;
    P.eyes = "half";
    yield return Prance(0.8);
    for (int i = 0; i < 4; i++) {
      yield return Jab(i % 2 == 0 ? 1 : 0, 0.4f, delegate { Gust(1, d); });
      yield return i == 2 ? 0.4f : 0.14f;
      if (!OnSurf) yield break;
    }
    P.lean = -10;
    P.a1 = 0.7f;
    P.f1 = -2;
    yield return 0.3f;
    P.lean = 24;
    P.a1 = 1.1f;
    P.f1 = 3;
    P.eyes = "big";
    Gust(3, d);
    VX = d * 120 * s;
    Hop(4);
    while (surf == "air") yield return null;
    if (!OnSurf) yield break;
    t0 = Now;
    while (Now - t0 < 0.5) {
      P.lean = 24 * (1 - (float)(Now - t0) * 2);
      P.a0 = P.a1 = 1.7f;
      flail = 0.4f;
      yield return null;
    }
    Straight();
    P.turn = 20;
    yield return 0.6f;
    P.eyes = "sly";
    SayX("punch.idea");
    yield return 1.9f;
    P.eyes = null;
    if (!OnSurf) yield break;
    dir = d;
    bx = Cl(X + d * 30 * u, SurfMin() + 24 * u, SurfMax() - 24 * u);
    Thing b = Put("punchbag", bx, 0);
    b.py = 0;
    b.dir = d;
    yield return Unpack(b);
    if (!OnSurf || b.gone) yield break;
    Spring sw = new Spring(0);
    bool own = true;
    int bd = d;
    b.onTick = delegate(Thing z) {
      if (own) z.q.a = Cl(sw.To(0, 1.5f, 0.09f, K.dtNow), -80, 86);
      z.dir = bd;
    };
    sw.v = 90;
    P.a0 = P.a1 = 1.4f;
    P.eyes = "big";
    VX = -d * 40 * s;
    yield return 0.6f;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    // they look each other over. He leans to the left, it leans to the left
    yield return Beside(bx, 19, "walk", 0);
    if (!OnSurf) yield break;
    d = bd = dir;
    own = false;
    P.eyes = "half";
    float[] lean = { 9, -9, 14 };
    for (int i = 0; i < 3; i++) {
      float l0 = P.lean, l1 = lean[i], b0 = b.q.a;
      P.lx = i % 2 == 0 ? 0.7f : -0.7f;
      yield return For(0.3, delegate(float k) { P.lean = Lerp(l0, l1, Ease(k)); });
      yield return For(0.35, delegate(float k) { b.q.a = Lerp(b0, l1 * 1.7f, Ease(k)); });
      yield return 0.25f;
    }
    P.lx = 0;
    P.lean = 0;
    own = true;
    sw.Snap(b.q.a);
    yield return 0.4f;
    if (!OnSurf) yield break;
    yield return Gloves();
    if (!OnSurf) yield break;
    P.turn = 40;
    P.eyes = "half";
    yield return Prance(0.7);
    SayX("punch.go");
    yield return 1.8f;
    if (!OnSurf || b.gone) yield break;
    yield return Go(bx - d * 17 * u, "walk", 0);
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 40;
    P.a0 = P.a1 = 0.9f;
    P.f0 = P.f1 = 1.4f;
    Action<float> hit = delegate(float v) {
      sw.v += v;
      V h = OnBody(11, -5);
      K.At(this, delegate { K.Spark(h.x, h.y, 3 + (int)(v / 90)); });
    };
    // first quite carefully. Then left, right, left
    yield return Jab(1, 0.1f, delegate { hit(60); });
    P.eyes = "happy";
    yield return 0.9f;
    P.eyes = "half";
    for (int i = 0; i < 3; i++) {
      yield return Jab(i % 2 == 0 ? 1 : 0, 0.3f, delegate { hit(150); });
      yield return 0.3f;
      if (!OnSurf) yield break;
    }
    // it comes back, and he is not there. Twice
    yield return Prance(0.5);
    for (int i = 0; i < 2; i++) {
      yield return Jab(i % 2 == 0 ? 1 : 0, 0.8f, delegate { hit(40); });
      own = false;
      float a0 = b.q.a;
      yield return For(0.28, delegate(float k) { b.q.a = Lerp(a0, 66, k * (2 - k)); });
      P.eyes = "big";
      yield return For(0.62, delegate(float k) {
        b.q.a = 66 - 128 * Ease(k);
        float w = Cl(k * 2.4f - 0.5f, 0, 1);
        P.hip = 3 - 1.7f * w;
        P.q = -0.2f * w;
        P.lean = -14 * w;
        P.bx = -1.6f * dir * w;
        P.a0 = P.a1 = 0.9f + 0.8f * w;
      });
      yield return 0.1f;
      yield return For(0.55, delegate(float k) {
        b.q.a = -62 + 62 * Ease(k);
        if (k < 0.5f) return;
        float w = 1 - (k - 0.5f) * 2;
        P.hip = 3 - 1.7f * w;
        P.q = -0.2f * w;
        P.lean = -14 * w;
        P.bx = -1.6f * dir * w;
      });
      own = true;
      sw.Snap(0);
      sw.v = 60;
      Straight();
      P.turn = 40;
      P.a0 = P.a1 = 0.9f;
      P.f0 = P.f1 = 1.4f;
      P.eyes = "sly";
      yield return 0.35f;
      if (!OnSurf || b.gone) yield break;
    }
    P.eyes = "happy";
    SayX("punch.duck");
    yield return Prance(1.9);
    if (!OnSurf || b.gone) yield break;
    P.eyes = "half";
    if (way == 0) {
      // and now the big one
      P.turn = 60;
      P.lean = -14;
      P.a1 = 0.6f;
      P.f1 = -3;
      P.hip = 2;
      P.eyes = "strain";
      yield return For(1.1, delegate(float k) {
        P.bx = -1.2f * dir * k + 0.2f * Sin2(k * 110);
        P.a1 = 0.6f + 0.8f * Sin2(k * 38);
        P.q = 0.06f * k;
      });
      P.q = 0;
      if (!OnSurf || b.gone) yield break;
      P.turn = 34;
      P.lean = 22;
      P.bx = 2 * dir;
      P.hip = 3;
      P.a1 = 1.1f;
      P.f1 = 3;
      Gust(3, d);
      own = false;
      float a0 = b.q.a;
      V hp = OnBody(12, -5);
      K.At(this, delegate {
        K.Spark(hp.x, hp.y, 14);
        PFx f = K.Fx("ring", hp.x, hp.y);
        f.life = 0.35f;
        f.size = 1.4f;
      });
      yield return For(0.13, delegate(float k) { b.q.a = Lerp(a0, 104, k); });
      Poof(bx + d * 14 * u, fl, 8);
      yield return 0.3f;
      // it lies on the floor. He has won. He shows it to everybody, with his back to it
      P.lean = 0;
      P.bx = 0;
      P.eyes = "happy";
      P.a0 = P.a1 = 2.3f;
      P.f0 = P.f1 = 0;
      P.turn = 8;
      q.v += 5;
      t0 = Now;
      while (Now - t0 < 1.9) {
        float e = (float)(Now - t0);
        b.q.a = 104 - 3 * Math.Abs(Sin2(e * 30)) - (e > 1.3f ? 5 * (e - 1.3f) : 0);
        P.lean = 6 * Sin2(e * 7);
        P.a0 = P.a1 = 2.1f + 0.3f * Sin2(e * 14);
        if (e > 1.3f) P.eyes = "wink";
        yield return null;
      }
      P.lean = 0;
      if (!OnSurf || b.gone) yield break;
      float a9 = b.q.a;
      yield return For(0.17, delegate(float k) { b.q.a = Lerp(a9, -46, k * k); });
      if (!OnSurf) yield break;
      act.prio = 2;
      Bonk(1.5f);
      K.At(this, delegate {
        V m = OnBody(4, -6);
        PFx f = K.Fx("bang", m.x, m.y);
        f.life = 0.4f;
      });
      own = true;
      sw.Snap(-46);
      sw.v = 60;
      Lose(gl, 0, -d * 60 * s, -260 * s, 400);
      Lose(gl, 1, d * 40 * s, -230 * s, -400);
      P.a0 = P.a1 = 1.8f;
      Leap(-d * 300 * s, -230 * s);
      tumble = true;
      av = -d * 540;
      while (surf == "air") yield return null;
      act.prio = 1;
      yield return Recover(0);
      if (!OnSurf) yield break;
      yield return Dizzy(1.5);
      if (!OnSurf || b.gone) yield break;
      P.turn = 40;
      dir = d;
      P.eyes = "half";
      yield return 1.0f;
      P.eyes = null;
      // respect. He comes closer, very carefully; it only twitches, and he is three steps back
      yield return Go(bx - d * 24 * u, "sneak");
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 44;
      yield return 0.4f;
      sw.v = 50;
      P.eyes = "big";
      P.a0 = P.a1 = 1.8f;
      P.lean = -10;
      q.v += 6;
      VX = -d * 90 * s;
      yield return 0.7f;
      P.a0 = P.a1 = 0;
      P.lean = 0;
      yield return 0.6f;
      P.eyes = null;
      yield return Go(bx - d * 16.5f * u, "sneak", 0);
      if (!OnSurf || b.gone) yield break;
      dir = d;
      P.turn = 44;
      P.a1 = 1.1f;
      P.f1 = 3;
      yield return 0.6f;
      sw.v = -75;
      yield return 0.12f;
      Ding(OnBody(10, -5), "#FFFFFF");
      P.f1 = 1.8f;
      q.v -= 3;
      yield return 0.4f;
      P.a1 = P.f1 = 0;
      P.turn = 30;
      P.eyes = "happy";
      SayX("punch.respect");
      yield return 1.9f;
      if (!OnSurf || b.gone) yield break;
      // a bow to it, and it bows too
      dir = d;
      P.turn = 44;
      P.eyes = "closed";
      own = false;
      float bb = b.q.a;
      yield return For(0.4, delegate(float k) { P.lean = 18 * Ease(k); });
      yield return For(0.5, delegate(float k) { b.q.a = Lerp(bb, -34, Ease(k)); });
      yield return 0.6f;
      yield return For(0.4, delegate(float k) {
        P.lean = 18 * (1 - Ease(k));
        b.q.a = -34 * (1 - Ease(k));
      });
      own = true;
      sw.Snap(0);
      P.eyes = null;
    } else if (way == 1) {
      // faster. And faster
      P.eyes = "grumpy";
      for (int i = 0; i < 18 && OnSurf; i++) {
        P.lean = 8;
        P.a0 = i % 2 == 0 ? 1.1f : 0.8f;
        P.f0 = i % 2 == 0 ? 3 : 0;
        P.a1 = i % 2 == 0 ? 0.8f : 1.1f;
        P.f1 = i % 2 == 0 ? 0 : 3;
        hit(50 + 11 * i);
        q.v += 1.5f;
        P.sweat = i > 7;
        yield return Math.Max(0.06f, 0.15f - 0.01f * i);
      }
      if (!OnSurf || b.gone) yield break;
      P.turn = 34;
      P.lean = 20;
      P.a1 = 1.1f;
      P.f1 = 3;
      hit(300);
      yield return 0.06f;
      own = false;
      float a0 = b.q.a;
      V bg = new V(bx + d * U(6), fl - U(13));
      Bits(bg.x, bg.y, 18, "#EBCB8B", "#E0B374", "#FFF4D6");
      K.At(this, delegate {
        PFx f = K.Fx("ring", bg.x, bg.y);
        f.life = 0.4f;
        f.size = 1.6f;
      });
      Poof(bg.x, bg.y, 6);
      q.v += 8;
      P.eyes = "big";
      P.lean = -6;
      P.a0 = P.a1 = 1.7f;
      P.f0 = P.f1 = 0;
      P.sweat = false;
      Thing heap = Put("sand", bx + d * 11 * u, 2);
      heap.grow = 0.06f;
      double nx = 0;
      t0 = Now;
      while (Now - t0 < 2.6) {
        float k = (float)((Now - t0) / 2.6);
        b.q.b = Ease(k);
        b.q.a = Lerp(a0, 0, Ease(k * 2));
        heap.grow = 0.1f + 0.9f * Ease(k);
        if (Now > nx) {
          nx = Now + 0.04;
          float ex = heap.x + Rnd(-1, 1) * u, ey = Lerp(fl - U(15), fl - U(6), k);
          K.At(this, delegate {
            PFx f = K.Fx("crumb", ex, ey);
            f.vy = 120 * s;
            f.g = 500 * s;
            f.life = 0.4f;
            f.floor = fl;
            f.size = 1;
            f.col = Ink.H("#EBCB8B");
          });
        }
        if (k > 0.3f) {
          P.a0 = P.a1 = 0;
          P.lean = 0;
        }
        if (!OnSurf) yield break;
        yield return null;
      }
      yield return 0.5f;
      P.eyes = null;
      P.turn = 6;
      LookCursor(false);
      yield return 1.0f;
      P.lx = P.ly = 0;
      SayX("punch.burst");
      yield return 2.0f;
      if (!OnSurf || heap.gone) yield break;
      yield return GlovesOff(gl);
      yield return 0.6f;
      if (!OnSurf) yield break;
      // he pokes the sand. Nice and warm. He looks at it for a while, and then he gets an idea
      float hs = heap.x;
      yield return Go(hs + d * 15 * u, "walk");
      if (!OnSurf || heap.gone) yield break;
      dir = -d;
      P.turn = 44;
      P.a1 = 0.4f;
      P.f1 = 3;
      P.lean = 10;
      yield return 0.25f;
      Bits(hs + d * 5 * u, fl - U(3), 5, "#EBCB8B", "#FFF4D6");
      P.a1 = P.f1 = 0;
      P.lean = 0;
      P.ly = 0.7f;
      yield return 1.0f;
      P.ly = 0;
      yield return Think(1.1f);
      if (!OnSurf || heap.gone) yield break;
      P.eyes = "star";
      q.v += 5;
      yield return 0.6f;
      P.eyes = null;
      dir = -d;
      P.turn = 40;
      // pat, pat, pat
      Thing cs = Put("castle", hs, 2);
      cs.dir = 1;
      cs.q.a = 0.01f;
      cs.grow = 0.06f;
      for (int i = 0; i < 9; i++) {
        int i0 = i;
        P.a0 = P.a1 = 1.6f;
        P.f0 = P.f1 = 2.6f;
        P.lean = 2;
        yield return 0.13f;
        P.a0 = P.a1 = 0.4f + 0.1f * i;
        P.f0 = P.f1 = 3;
        P.lean = 9;
        q.v += 2;
        Bits(hs + Rnd(-5, 5) * u, fl - U(3 + i), 3, "#EBCB8B", "#E0B374", "#FFF4D6");
        yield return For(0.12, delegate(float k) {
          float a = (i0 + k) / 9;
          cs.q.a = a;
          cs.grow = Math.Min(1, 0.4f + a * 1.6f);
          heap.grow = Math.Max(0.06f, 1 - a * 1.25f);
        });
        P.lean = 4;
        P.eyes = i % 3 == 2 ? "happy" : null;
        yield return i % 3 == 2 ? 0.4f : 0.1f;
        if (!OnSurf || cs.gone) yield break;
      }
      heap.End();
      stuff.Remove(heap);
      P.a0 = P.a1 = P.f0 = P.f1 = 0;
      P.lean = 0;
      K.At(this, delegate { K.Spark(cs.x, cs.y - U(17), 6); });
      yield return Admire(cs.x, cs.y - 8 * u);
      if (!OnSurf || cs.gone) yield break;
      P.turn = 16;
      P.eyes = "happy";
      SayX("punch.castle");
      yield return SitDown(false);
      yield return 3.0f;
      P.eyes = null;
      yield return StandUp();
      if (!OnSurf || cs.gone || b.gone) yield break;
      // the castle stays (clawd_pet_made.cs)
      Work w = Bx.gal.Make(this, "castle", "", "", 0, cs.x, fl, 1);
      cs.End();
      stuff.Remove(cs);
      Bx.gal.Take(w, this, "scene");
      yield return HangUp(w);
      DryArms();
      if (!OnSurf || b.gone) yield break;
      yield return 0.3f;
    } else {
      // it swings back at him, and he does what anybody would
      hit(330);
      P.lean = 14;
      yield return 0.16f;
      P.a0 = P.a1 = 1.9f;
      P.f0 = P.f1 = 2.4f;
      P.eyes = "closed";
      P.lean = -9;
      P.q = -0.12f;
      P.hip = 2.2f;
      t0 = Now;
      while (Now - t0 < 1.2 && !(b.q.a < 2 && sw.v < 0)) yield return null;
      own = false;
      float v1 = -90;
      t0 = Now;
      while (b.q.a > -21 && Now - t0 < 1.6) {
        b.q.a += v1 * K.dtNow;
        v1 *= 1 - 1.2f * K.dtNow;
        yield return null;
      }
      if (!OnSurf || b.gone) yield break;
      q.v -= 3;
      yield return 1.0f;
      P.eyes = "wink";
      yield return 0.6f;
      P.eyes = null;
      P.ly = -0.3f;
      P.a0 = P.a1 = 0.9f;
      P.hip = 3;
      P.q = 0;
      P.lean = -3;
      yield return 0.9f;
      // nothing happens. It only wanted to lean on somebody
      yield return GlovesOff(gl);
      if (!OnSurf || b.gone) yield break;
      yield return 0.3f;
      yield return Go(bx - d * 12.5f * u, "sneak", 0);
      if (!OnSurf || b.gone) yield break;
      dir = d;
      P.turn = 50;
      P.a0 = P.a1 = 1.2f;
      P.f0 = P.f1 = 3;
      P.lean = 7;
      P.eyes = "closed";
      P.blush = true;
      float a1 = b.q.a;
      t0 = Now;
      bool said = false;
      while (Now - t0 < 3.4) {
        float e = (float)(Now - t0);
        b.q.a = Lerp(a1, -16, Ease(e * 2)) + 4 * Sin2(e * 3.2);
        P.lean = 7 - 3 * Sin2(e * 3.2);
        P.bx = -0.5f * dir * Sin2(e * 3.2);
        if (e > 0.8f && !said) {
          said = true;
          SayX("punch.hug");
          K.At(this, delegate {
            PFx f = K.Fx("heart", (X + bx) / 2, fl - 19 * u);
            f.vy = -30 * s;
            f.life = 1.2f;
          });
        }
        P.a1 = 1.2f + 0.5f * Math.Max(0, Sin2(e * 9));
        if (!OnSurf || b.gone) yield break;
        yield return null;
      }
      // a slow dance, then. To the left, to the right, and once round it
      double nn = 0;
      t0 = Now;
      while (Now - t0 < 5.0) {
        float e = (float)(Now - t0), w = Sin2(e * 2.5);
        b.q.a = -14 + 13 * w;
        P.lean = 7 - 9 * w;
        P.bx = 0.9f * dir * w;
        P.hip = 2.8f + 0.2f * Sin2(e * 5);
        P.a0 = P.a1 = 1.2f;
        P.f0 = P.f1 = 3;
        P.eyes = e % 2.6f < 1.9f ? "closed" : "happy";
        if (Now > nn) {
          nn = Now + 0.6;
          Note(X + d * Rnd(-4, 12) * u, fl - 17 * u, d * Rnd(-12, 12) * s);
        }
        if (!OnSurf || b.gone) yield break;
        yield return null;
      }
      P.blush = false;
      P.eyes = null;
      P.a0 = P.a1 = P.f0 = P.f1 = 0;
      P.lean = 0;
      P.bx = 0;
      P.hip = 3;
      own = true;
      sw.Snap(b.q.a);
      yield return Go(bx - d * 20 * u, "walk", 0);
      if (!OnSurf || b.gone) yield break;
      dir = d;
      P.turn = 44;
      yield return 0.3f;
      yield return Bow();
      if (!OnSurf || b.gone) yield break;
      dir = d;
      P.turn = 44;
      P.eyes = "happy";
      P.a1 = 1.8f;
      for (int i = 0; i < 4; i++) {
        P.f1 = i % 2 == 0 ? 2 : 0.6f;
        yield return 0.16f;
      }
      P.a1 = P.f1 = 0;
      sw.v = 40;
      yield return 0.8f;
      P.eyes = null;
    }
    if (!OnSurf || b.gone) yield break;
    P.eyes = null;
    if (way != 1) own = true;
    yield return RingHome(b, gl);
    if (!OnSurf) yield break;
    yield return Dusting();
  }
}
