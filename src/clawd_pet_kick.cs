// Clawd the desktop pet: a ball meets a Clawd. A thing that lies about only moves because of its own
// weight, the floor, the walls, or because somebody touches it, and it never goes through anybody. Whoever does not play sees the
// ball coming and does something about it: he hops over it, stops it and gives it back, kicks it straight back, or he does not
// look, and it hits him. The one who plays stops it with his foot when it comes back from a wall.
//   BallMeets   every frame, for every ball that moves        Ball...   what he does then, a small thing on top of what he is at
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // what is he going to do about it? Only somebody who is awake and has nothing better to do plays along
  string BallPlan(Buddy b, Toy y, bool low) {
    if (b.Asleep) return "bonk";
    if (duo != null || talk != null || !b.Calm || b.Cutting || b.act != null && b.act.prio > 0) return "bump";
    float v = Math.Abs(y.vx);
    double r = rnd.NextDouble();
    if (b.Low3) return r < 0.5 ? "trap" : "bonk";
    if (v < 110 * y.s) return "trap";
    if (r < 0.4 && v > 165 * y.s && low) return "hop";
    return r < 0.65 ? "trap" : r < 0.86 ? "back" : "bonk";
  }
  // how fast his feet really go: when he slides along sitting there is no walking speed
  double paceAt = -9;
  readonly float[] paceX = new float[3], pace = new float[3];
  void Paces(double t, float dt) {
    if (t == paceAt) return;
    bool gap = t - paceAt > 0.1;
    paceAt = t;
    foreach (Buddy b in new Buddy[] { A, B }) {
      float p = gap || dt <= 0 ? 0 : (b.X - paceX[b.who]) / dt;
      paceX[b.who] = b.X;
      pace[b.who] = Math.Abs(p) > Math.Abs(b.VX) && Math.Abs(p) < 900 * b.s ? p : b.VX;
    }
  }
  void BallMeets(Toy y, double t, float dt) {
    Paces(t, dt);
    float R = y.size * y.u, v = Math.Abs(y.vx);
    if (y.at != null) {
      if (!y.at.Out || y.at.mon != y.mon || y.at.surf != "ground" || t > y.atTill
          || Math.Abs(y.x - y.at.X) > 14 * y.u)
        y.at = null;
      else {
        y.vx = 0;
        return;
      }
    }
    Nudge(y);
    v = Math.Abs(y.vx);
    if (v < 14 * y.s && Math.Abs(y.vy) < 60 * y.s) {
      y.meet = 0;
      return;
    }
    foreach (Buddy b in new Buddy[] { A, B }) {
      // in the pass play the two do it themselves, this only keeps it from going through
      if (!b.Out || b.away || b.mon != y.mon || b.surf != "ground" && !(b.surf == "air" && !b.ball)) continue;
      float dx = b.X - y.x, half = 6.8f * b.u + R * 0.85f, top = b.TopY;
      bool plays = y.by == b.who || y.by == 0 && duo != null;
      if (y.by == 0 && duo != null) half -= 1.6f * b.u;
      // it was on this side a moment ago: it does not get past the middle of him
      float was = dx + y.vx * dt;
      if (!plays && b.surf == "ground" && was * dx < 0 && Math.Abs(was) < half) dx = was;
      // it goes away from him again
      if (dx * y.vx <= 0 && y.meet == b.id && Math.Abs(dx) > half * 0.5f) y.meet = 0;
      if (!plays && b.surf == "ground" && y.meet != b.id && dx * y.vx > 0 && Math.Abs(dx) > half) {
        float eta = (Math.Abs(dx) - half) / Math.Max(1, v), at = y.rest ? y.y
            : Math.Min(y.mon.ground, y.y + y.vy * eta + 500 * y.s * eta * eta);
        if (eta < 0.6f && at > top - R) {
          y.meet = b.id;
          y.plan = BallPlan(b, y, y.mon.ground - at < 3 * y.u);
          cb = b;
          Tell("small", "ball " + y.plan, b.who);
          if (y.plan == "hop") b.Over("ball", b.BallHop(y));
          else if (y.plan == "trap") b.Over("ball", b.BallTrap(y, Other(b)));
          else if (y.plan == "back") b.Over("ball", b.BallBack(y));
          cb = A;
        }
      }
      // is it at him?
      if (Math.Abs(dx) >= half || y.y <= top + 0.4f * b.u) continue;
      float gap = y.y - 2 * R - b.Y;
      // it is under him, he is in the air: neither comes through the other. The ball stays down, and he bounces off it once more
      if (gap >= -0.8f * b.u) {
        if (b.surf == "air" && gap - (b.VY - y.vy) * dt * 1.7f < 0.7f * b.u) {
          if (y.vy < 0) y.vy = -y.vy * 0.4f;
          if (b.VY > 0) {
            b.VY = -Math.Max(150 * b.s, b.VY * 0.45f);
            b.Jolt(-4, 0);
          }
        }
        continue;
      }
      int from = dx > 0 ? -1 : 1;
      string plan = plays ? "stop" : y.meet == b.id && y.plan != null ? y.plan : "bump";
      bool above = y.vy > 0 && y.y - y.vy * dt <= top + 2 * b.u;
      // from above, onto his head
      if (above && Math.Abs(dx) < 7 * b.u) {
        y.y = top;
        y.vy = -Math.Max(150 * y.s, y.vy * 0.5f);
        y.vx *= 0.8f;
        if (Math.Abs(y.vx) < 50 * y.s) y.vx = from * 70 * y.s;
        y.rest = false;
        b.Jolt(-7, -14);
        if (!plays && (plan == "bonk" || plan == "bump")) Bonked(b, y, 220 * y.s, plan);
        continue;
      }
      // it did not come in from the side
      bool deep = Math.Abs(dx) < half - 3.5f * b.u;
      // he jumped up into it: a header
      if (deep && y.y < top + 6 * b.u) {
        y.y = top;
        y.vy = Math.Min(y.vy, b.surf == "air" ? b.VY * 1.1f - 30 * y.s : -60 * y.s);
        y.rest = false;
        if (b.VY < 0) b.VY *= 0.7f;
        b.Jolt(-4, 0);
        continue;
      }
      // he came down on it: he bounces off
      if (deep && b.surf == "air" && gap > -5 * b.u && y.y > y.mon.ground - 2 * b.u) {
        b.Y = y.y - 2 * R;
        b.VY = -Math.Max(150 * b.s, b.VY * 0.45f);
        if (y.vy < 0) y.vy *= -0.4f;
        b.Jolt(-4, 0);
        continue;
      }
      // from below, while he is in the air over it
      if (y.vy < 0 && b.surf == "air" && gap > -5 * b.u) {
        y.y = Math.Min(y.mon.ground, b.Y + 2 * R);
        y.vy = Math.Abs(y.vy) * 0.4f;
        b.Jolt(-3, 0);
        continue;
      }
      // it still hops and he walks after it: his feet push it on
      if (dx * y.vx <= 0) {
        if (!plays && b.surf == "ground" && from * pace[b.who] > from * y.vx)
          y.vx = from * (Math.Abs(pace[b.who]) + 34 * y.s);
        // it is on its way out
        if (deep && v > 90 * y.s) y.x = b.X + from * (half - 3.5f * b.u);
        continue;
      }
      // he was too slow
      y.x = b.X + from * half;
      if (plan == "hop") plan = "bump";
      if (plan == "stop" || plan == "trap") {
        y.vx = from * v * 0.06f;
        if (y.vy < 0) y.vy *= 0.3f;
        b.Jolt(-1.5f, 0);
        if (plan == "trap") {
          y.vx = 0;
          y.at = b;
          y.atTill = t + 6;
        }
      } else if (plan == "back") {
        y.vx = from * Math.Max(230 * y.s, v * 0.85f);
        y.vy = -Rnd(60, 170) * y.s;
        y.rest = false;
        y.y = Math.Min(y.y, y.mon.ground - 1);
        b.Jolt(3, 0);
        cb = b;
        Puff(b.X + from * 6 * b.u, b.Y, from, b.s);
        cb = A;
        y.meet = 0;
      } else {
        y.vx = from * Math.Max(34 * y.s, v * 0.42f);
        y.vy = -(50 * y.s + v * 0.32f);
        y.rest = false;
        y.y = Math.Min(y.y, y.mon.ground - 1);
        b.Jolt(-4 - 9 * Cl(v / (420 * y.s), 0, 1), -10);
        Bonked(b, y, v, plan);
        y.meet = 0;
      }
    }
  }
  // it lies where he stands or walks: his feet push it out of the way, to the side where it is, always a little faster than he goes
  void Nudge(Toy y) {
    if (duo != null || y.y < y.mon.ground - 2 * y.u) return;
    float R = y.size * y.u, lo = y.mon.work.Left + 4 * y.u + R, hi = y.mon.work.Right - 4 * y.u - R;
    foreach (Buddy b in new Buddy[] { A, B }) {
      // comes at him: that is BallMeets. No room between him and the wall: it stays
      if (!b.Out || b.away || b.mon != y.mon || b.surf != "ground" || y.by == b.who) continue;
      float dx = y.x - b.X, half = 6.8f * b.u + R * 0.85f;
      int side = dx < 0 ? -1 : 1;
      if (Math.Abs(dx) > half * 0.9f || side * y.vx < -14 * y.s || (side < 0 ? b.X - half < lo : b.X + half > hi))
        continue;
      y.vx = side * Math.Max(side * y.vx, Math.Max(46 * y.s, side * pace[b.who] + 34 * y.s));
    }
  }
  // it has hit him. bump = he is busy with something else and only gets a jolt
  void Bonked(Buddy b, Toy y, float v, string plan) {
    cb = b;
    V h = b.Head;
    if (v > 190 * y.s) Spark(b.X + (y.x < b.X ? -6 : 6) * b.u, Math.Max(h.y, y.y - y.size * y.u), 4);
    if (plan == "bonk") {
      y.hit = b;
      if (b.Asleep) {
        if (v > 150 * y.s || b.who == 1) b.Do("startled", 2, b.who == 2 ? b.WakeSlow() : b.Startled());
        else b.Over("mumble", b.Mumble());
      } else b.Over("ball", b.BallBonk(y, v));
    }
    cb = A;
  }
}

partial class Buddy {
  // the top of his head
  public float TopY { get { return Y - (HipH + 9 * sY) * u; } }

  // it rolls along the floor: up, under him, and away
  public IEnumerator BallHop(Toy y) {
    int from = y.x < X ? -1 : 1;
    dir = from;
    P.turn = 46;
    P.lx = from;
    P.ly = 0.7f;
    P.eyes = "big";
    P.hip = 1.7f;
    P.q = -0.08f;
    double t0 = Now;
    while (Now - t0 < 1.2 && (X - y.x) * y.vx > 0 && Math.Abs(y.x - X) / Math.Max(1, Math.Abs(y.vx)) > 0.25f)
      yield return null;
    P.hip = 3;
    P.q = 0;
    if ((X - y.x) * y.vx > 0 && Math.Abs(y.vx) > 130 * s && surf == "ground") {
      Hop(33);
      while (surf == "air") {
        P.a0 = P.a1 = 1.7f;
        yield return null;
      }
      P.a0 = P.a1 = 0;
      dir = -from;
    }
    P.eyes = "happy";
    t0 = Now;
    bool said = false;
    while (Now - t0 < 1.7) {
      P.lx = Cl((y.x - X) / (60 * s), -1, 1);
      P.ly = 0.3f;
      if (!said && Now - t0 > 0.35) {
        said = true;
        if (Chance(0.6)) SayV("ball.hop");
      }
      yield return null;
    }
    P.lx = P.ly = 0;
    P.eyes = null;
  }
  // a foot on it (or a paw, when he sits), a look at the one who plays, and back it goes
  public IEnumerator BallTrap(Toy y, Buddy o) {
    int d = y.x < X ? -1 : 1;
    bool low = Low3;
    dir = d;
    P.turn = 48;
    P.lx = d;
    P.ly = 0.7f;
    if (!low) P.f1 = 0.6f;
    double t0 = Now;
    while (Now - t0 < 1.6 && y.at != this && (X - y.x) * y.vx > 0) yield return null;
    // it did not come as far as him
    if (y.at != this) {
      P.f1 = 0;
      P.lx = P.ly = 0;
      yield return 0.5f;
      yield break;
    }
    if (low) {
      P.a1 = 0.35f;
      P.f1 = 1.6f;
      P.lean = 5;
    } else P.f1 = 1;
    P.eyes = "happy";
    yield return 0.35f;
    SayV("ball.trap");
    P.ly = 0;
    double end = Now + Rnd(1.7, 2.6);
    while (Now < end && y.at == this) {
      P.lx = o != null && o.Out && o.mon == mon ? Cl((o.X - X) / (40 * s), -1, 1) : d;
      P.q = 0.02f * Sin2(Now * 5);
      yield return null;
    }
    P.lx = d;
    P.lean = -8;
    if (!low) P.f1 = -1;
    else P.a1 = -0.3f;
    yield return 0.16f;
    if (y.at != this || Math.Abs(y.x - X) > 13 * u) {
      P.lean = P.f1 = P.a1 = 0;
      P.eyes = null;
      yield break;
    }
    float far = o != null && o.Out && o.mon == mon && (o.X - X) * d > 0 ? Math.Abs(o.X - X) - 18 * u : 200 * s;
    P.lean = 10;
    y.at = null;
    y.meet = 0;
    y.vx = d * Cl(far * 0.95f + 60 * s, 140 * s, 430 * s);
    y.vy = -Rnd(40, 120) * s;
    y.rest = false;
    y.y = Math.Min(y.y, Y - 1);
    q.v += 2.5f;
    K.Puff(X + d * 6 * u, Y, d, s);
    if (low) {
      P.a1 = 1.2f;
      P.f1 = 2.4f;
    }
    yield return 0.25f;
    P.lean = P.f1 = P.a1 = 0;
    t0 = Now;
    while (Now - t0 < 1.4) {
      P.lx = Cl((y.x - X) / (60 * s), -1, 1);
      yield return null;
    }
    P.lx = 0;
    P.eyes = null;
  }
  // straight back, without stopping it
  public IEnumerator BallBack(Toy y) {
    int d = y.x < X ? -1 : 1;
    dir = d;
    P.turn = 50;
    P.lx = d;
    P.ly = 0.6f;
    P.lean = -9;
    P.f1 = -1;
    P.eyes = "strain";
    double t0 = Now;
    while (Now - t0 < 1.2 && (X - y.x) * y.vx > 0) yield return null;
    P.lean = 11;
    P.f1 = 1;
    yield return 0.2f;
    P.lean = P.f1 = 0;
    P.eyes = "happy";
    if (Chance(0.6)) SayV("ball.back");
    t0 = Now;
    while (Now - t0 < 1.5) {
      P.lx = Cl((y.x - X) / (60 * s), -1, 1);
      P.ly = 0;
      yield return null;
    }
    P.lx = P.ly = 0;
    P.eyes = null;
  }
  // he did not look
  public IEnumerator BallBonk(Toy y, float v) {
    int d = y.x < X ? -1 : 1;
    bool hard = v > 260 * s;
    P.eyes = hard ? "x" : "closed";
    P.lean = -8 * d * dir;
    if (!Low3 && hard) P.dizzy = true;
    yield return 0.45f;
    P.lean = 0;
    P.eyes = "big";
    if (!Low3) {
      dir = d;
      P.turn = 44;
    }
    P.lx = d;
    P.ly = 0.5f;
    yield return 0.25f;
    SayV("ball.bonk");
    yield return 1.4f;
    P.dizzy = false;
    P.eyes = who == 2 ? "grumpy" : null;
    P.ly = 0;
    Buddy o = K.Other(this);
    double t0 = Now;
    while (Now - t0 < 1.3) {
      if (o.Out && o.mon == mon) P.lx = Cl((o.X - X) / (40 * s), -1, 1);
      yield return null;
    }
    P.lx = 0;
    P.eyes = null;
  }
}
