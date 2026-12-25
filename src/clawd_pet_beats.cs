// Clawd the desktop pet: the quiet beats between the loud ones. Standing and
// looking about, a deep breath, warming up, measuring something with one eye shut, going round a thing, listening at it, polishing
// it, waiting with growing impatience, and a suitcase that will not shut. All of them leave the pose ready for whatever comes next.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // the propeller on his hat has turned this much further than by itself (seconds)
  public float whirl;
  // stands there for a while: breathes, sways, his eyes wander, now and then to the mouse
  IEnumerator Stand(double sec) {
    double end = Now + sec, nx = 0;
    float ph = Rnd(0, 6);
    bool cur = false;
    while (Now < end) {
      if (Now > nx) {
        nx = Now + Rnd(0.9, 2.2);
        cur = Fresh && Chance(0.35);
        if (!cur) {
          if (Chance(0.4)) P.lx = P.ly = 0;
          else {
            P.lx = Rnd(-0.8, 0.8);
            P.ly = Rnd(-0.5, 0.4);
          }
        }
      }
      if (cur) LookCursor(false);
      P.lean = 1.2f * Sin2(Now * 1.2 + ph);
      P.q = 0.015f * Sin2(Now * 2.1 + ph);
      yield return null;
    }
    P.lx = P.ly = 0;
    P.lean = 0;
    P.q = 0;
  }
  // a deep breath before something brave: in, hold it, out
  IEnumerator Breath(int n) {
    for (int i = 0; i < n; i++) {
      P.eyes = "closed";
      yield return For(0.75, delegate(float k) {
        float e = Ease(k);
        P.q = 0.1f * e;
        P.lean = -4 * e;
        P.a0 = P.a1 = -0.5f * e;
      });
      yield return 0.3f;
      P.mouth = "o";
      K.At(this, delegate {
        V m = OnBody(8, -5);
        PFx f = K.Fx("dust", m.x, m.y);
        f.vx = dir * 44 * s;
        f.drag = 3;
        f.life = 0.5f;
      });
      yield return For(0.65, delegate(float k) {
        float e = Ease(k);
        P.q = 0.1f - 0.13f * e;
        P.lean = -4 + 6 * e;
        P.a0 = P.a1 = -0.5f + 0.5f * e;
      });
      P.mouth = null;
      P.q = 0;
      P.lean = 0;
      yield return 0.12f;
    }
    P.eyes = null;
  }
  // warms up: a stretch to each side, then a few hops on the spot
  IEnumerator Limber(int hops) {
    P.turn = 8;
    for (int i = 0; i < 2; i++) {
      int sd = i == 0 ? 1 : -1;
      if (sd > 0) {
        P.a1 = 2.4f;
        P.a0 = -0.4f;
      } else {
        P.a0 = 2.4f;
        P.a1 = -0.4f;
      }
      P.eyes = "half";
      yield return For(0.75, delegate(float k) {
        float e = Sin2(k * Math.PI);
        P.lean = -sd * 13 * e;
        P.q = 0.05f * e;
      });
      P.lean = 0;
      P.q = 0;
      yield return 0.08f;
    }
    P.a0 = P.a1 = 0;
    P.eyes = null;
    for (int i = 0; i < hops && OnSurf; i++) {
      P.a0 = P.a1 = -0.6f;
      P.hip = 2.3f;
      yield return 0.07f;
      P.hip = 3;
      Hop(7);
      while (surf == "air") yield return null;
      yield return 0.05f;
    }
    P.a0 = P.a1 = 0;
    yield return 0.2f;
  }
  // one eye shut, one paw out: how far is that?
  IEnumerator Gauge(float sec) {
    P.turn = 40;
    P.a1 = 1.45f;
    P.f1 = 1.6f;
    P.eyes = "wink";
    P.lx = 0.9f * dir;
    P.lean = -3;
    yield return For(sec, delegate(float k) {
      P.a1 = 1.45f + 0.16f * Sin2(k * sec * 5.2);
      P.bx = 0.25f * Sin2(k * sec * 2.6);
    });
    P.bx = 0;
    P.a1 = P.f1 = 0;
    P.eyes = null;
    P.lx = 0;
    P.lean = 0;
    yield return 0.12f;
  }
  // goes to the other side of it and has a look from there too. gap = how far from its middle he stands
  IEnumerator RoundIt(Vehicle t, float gap) {
    if (t.gone || !OnSurf) yield break;
    int side = X <= t.x ? 1 : -1;
    float to = t.x + side * gap * u;
    if (to < SurfMin() || to > SurfMax()) yield break;
    yield return Go(to, "walk");
    if (!OnSurf) yield break;
    dir = -side;
    P.turn = 44;
    P.lean = 7;
    P.ly = 0.4f;
    yield return 0.7f;
    P.lean = 0;
    P.lx = 0.6f * dir;
    yield return 0.35f;
    P.lx = P.ly = 0;
  }
  // a step back from something that is about to get big
  IEnumerator StepBack(float far, float sec) {
    if (!OnSurf) yield break;
    backwards = true;
    SetGait("walk");
    goalX = Room(X - dir * far * u);
    yield return sec;
    backwards = false;
    goalX = float.NaN;
  }
  // throws a thing in an arc, so that it comes down exactly there, and looks after it
  IEnumerator Lob(Thing t, float x, float y, float apex, float spin) {
    float g = t.grav * s, top = Math.Min(t.y, y) - apex, v = (float)Math.Sqrt(2 * g * (t.y - top)), T = v / g +
        (float)Math.Sqrt(2 * (y - top) / g);
    t.sinks = true;
    t.walls = false;
    t.Throw((x - t.x) / T, -v, spin);
    double t0 = Now;
    while (Now - t0 < T && !t.gone) {
      LookAt(t.x, t.y, false);
      yield return null;
    }
    P.lx = P.ly = 0;
  }
  // claps his paws
  IEnumerator Claps(int n) {
    for (int i = 0; i < n; i++) {
      HandsTo(0, -4, 9);
      yield return 0.11f;
      HandsTo(0, -4, 2);
      q.v += 2;
      V m = OnBody(0, -5);
      K.At(this, delegate { K.Spark(m.x, m.y, 2, Color.White); });
      yield return 0.13f;
    }
    P.on0 = P.on1 = P.front = false;
  }
  // one ear to it
  IEnumerator Listen(float sec) {
    P.turn = 40;
    P.hip = 2.4f;
    P.eyes = "closed";
    yield return For(sec, delegate(float k) {
      P.lean = 15 * Ease(k * 5) + 0.8f * Sin2(k * sec * 2.2);
      P.bx = 0.5f * dir;
    });
    P.eyes = null;
    P.bx = 0;
    P.lean = 0;
    P.hip = 3;
  }
  // rubs the thing in his front paw until it shines
  IEnumerator Polish(int n) {
    P.eyes = "half";
    P.ly = 0.5f;
    for (int i = 0; i < n; i++) {
      P.f1 = 2.1f;
      P.a1 = 1.0f;
      P.lean = 3;
      q.v += 1;
      yield return 0.13f;
      P.f1 = 1.4f;
      P.a1 = 0.8f;
      P.lean = -1;
      yield return 0.13f;
    }
    P.ly = 0;
    P.lean = 0;
    P.mouth = "o";
    yield return 0.3f;
    P.mouth = null;
    P.a1 = 1.3f;
    P.f1 = 1.8f;
    V h = Hand(1);
    K.At(this, delegate { K.Spark(h.x + dir * 2 * u, h.y - 3 * u, 3, Color.White); });
    P.eyes = "happy";
    yield return 0.6f;
    P.eyes = null;
  }
  // waits for something: taps, looks at it, looks away, looks at it again, always a little more impatient
  IEnumerator Await(float x, float y, float sec) {
    double t0 = Now, nx = 0;
    int what = 0;
    P.turn = 26;
    while (Now - t0 < sec) {
      float e = (float)(Now - t0);
      if (Now > nx) {
        what = (what + 1) % 4;
        nx = Now + Rnd(0.6, 1.3);
      }
      if (what == 1 || what == 3) LookAt(x, y, false);
      else if (what == 2) {
        P.lx = -0.7f * dir;
        P.ly = -0.4f;
      } else {
        P.lx = 0;
        P.ly = -0.9f;
      }
      tap = what == 0 ? 0 : (0.4f + 0.5f * e / sec) * Math.Max(0, Sin2(e * (9 + 4 * e / sec)));
      P.lean = 1.5f * Sin2(e * 1.6);
      yield return null;
    }
    tap = 0;
    P.lx = P.ly = 0;
    P.lean = 0;
  }
  // looks over what he has done: one step back, head to one side, to the other, nods
  IEnumerator Admire(float x, float y) {
    P.turn = 40;
    LookAt(x, y, false);
    P.lean = -5;
    yield return 0.6f;
    P.lean = 6;
    yield return 0.45f;
    P.lean = 0;
    P.eyes = "happy";
    yield return Nod(2);
    P.eyes = null;
    P.lx = P.ly = 0;
  }

  // everything goes back into the little suitcase, but it will not shut: he sits on it. Then it does
  IEnumerator PackTight(Thing t) {
    if (t.gone || !OnSurf) yield break;
    dir = t.x >= X ? 1 : -1;
    int d = dir;
    P.turn = 44;
    P.lean = -5;
    yield return 0.14f;
    P.lean = 8;
    P.a1 = 1;
    P.f1 = 3;
    q.v += 3;
    yield return 0.06f;
    Thing c = Put("case", t.x, 2);
    c.dir = 1;
    c.Facing(c.view);
    c.q.a = 1;
    double t0 = Now;
    while (Now - t0 < 0.3) {
      float k = (float)((Now - t0) / 0.3);
      t.grow = k < 0.3f ? 1 + 0.12f * Sin2(k * 10.5) : Lerp(1, 0.08f, Ease((k - 0.3f) / 0.7f));
      yield return null;
    }
    K.At(this, delegate { K.Dust(t.x, t.y, 5, s); });
    t.End();
    stuff.Remove(t);
    c.q.a = 0;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    Spring lid = new Spring(0);
    bool held = false;
    c.onTick = delegate(Thing z) {
      if (held) {
        lid.Snap(0);
        z.q.a = 0;
        return;
      }
      z.q.a = Cl(lid.x, 0, 1);
    };
    yield return 0.45f;
    // it springs open again. And again
    for (int i = 0; i < 2 && !c.gone; i++) {
      q.v += 3;
      P.eyes = "big";
      yield return For(0.16, delegate(float k) { lid.x = 0.55f * Ease(k); });
      K.At(this, delegate { K.Puff(c.x, c.y - 6 * u, -d, s); });
      yield return 0.4f;
      if (!OnSurf) yield break;
      P.eyes = "strain";
      P.a1 = 1.2f;
      P.f1 = 3;
      P.lean = 10;
      yield return 0.12f;
      yield return For(0.14, delegate(float k) { lid.x = 0.55f * (1 - k); });
      lid.x = 0;
      q.v -= 2;
      yield return 0.28f;
      P.a1 = P.f1 = 0;
      P.lean = 0;
      P.eyes = i == 0 ? null : "half";
      yield return 0.3f;
    }
    if (!OnSurf || c.gone) yield break;
    if (Math.Abs(c.x - X) > 24 * u) {
      yield return Go(c.x - d * 13 * u, "walk");
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 44;
    }
    IntPtr on = winH;
    float y0 = Y, x0 = X, top = c.y - U(7.6f);
    yield return Windup(0.7f);
    if (!OnSurf) yield break;
    int pr = act == null ? 1 : act.prio;
    if (act != null) act.prio = 2;
    Lift();
    yield return Sky(c.x, top, 6, null);
    held = true;
    q.v -= 7;
    hip.v -= 20;
    P.turn = 18;
    P.sit = 1;
    P.eyes = "strain";
    Poof(c.x, y0, 4);
    t0 = Now;
    while (Now - t0 < 1.9) {
      float e = (float)(Now - t0), b = e < 1.2f ? Math.Abs(Sin2(e * 7.8)) * (1 - e / 1.3f) : 0;
      X = c.x;
      Y = top - 1.6f * u * b;
      if (e > 1.25f) P.eyes = "happy";
      if (e > 1.0f) {
        P.lx = 0;
        P.ly = 0;
      }
      yield return null;
    }
    P.sit = 0;
    P.eyes = null;
    yield return Sky(x0, y0, 4, null);
    if (!Down1(on, 4)) yield break;
    if (act != null) act.prio = pr;
    dir = d;
    P.turn = 44;
    yield return 0.25f;
    yield return Dusting();
    P.turn = 44;
    yield return Grab(c);
    yield return Stow(1);
  }
}
