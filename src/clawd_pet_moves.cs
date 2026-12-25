// Clawd the desktop pet: how he plays. The small gestures every story is made of (nod, shrug, look twice, slump, strut), and what
// he does with things: take them out from behind his back, hold, throw, catch, put down, and the little suitcase that everything
// big comes out of. Acts are in clawd_pet_solo*.cs and clawd_pet_two*.cs, the things themselves in clawd_pet_props.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // every new act runs inside this: whatever way it ends (finished, picked up, a game), all that belongs to it is let go of
  // note = he does it for the first time, that goes into the diary; list = and he takes out his list before and after (clawd_pet_list.cs)
  IEnumerator Guard(IEnumerator e, Buddy a, Buddy b, string note = null, bool list = false) {
    a.Fresh1();
    if (b != null) b.Fresh1();
    try {
      if (list) {
        if (b == null) yield return a.ListOut();
        else yield return Duet(a, a.ListOut(), b.ListSee(a));
      }
      yield return e;
      if (note != null) FirstDone(note, b == null ? a.who : 0);
      if (b == null) yield return a.AfterBeat();
      else if (Two2) yield return Duet(a, a.AfterBeat(), b.AfterBeat());
      if (list && a.OnSurf) yield return a.ListTick();
    } finally {
      a.LetAll();
      if (b != null) b.LetAll();
    }
  }
}

partial class Buddy {
  public readonly Look[] hold = { new Look(), new Look(), new Look() };
  public readonly List<Vehicle> stuff = new List<Vehicle>();
  public void Fresh1() {
    LetAll();
    foreach (Look q in hold) q.Zero();
  }
  // the story is over: a moment of quiet, so that its end is seen. What still lies about goes away now
  public IEnumerator AfterBeat() {
    if (!OnSurf) yield break;
    if (K.duo == null && act != null) act.prio = 0;
    Straight();
    P.turn = 16;
    if (costume == "" && hat != null) {
      P.a1 = 2.4f;
      yield return 0.15f;
      costume = null;
      q.v -= 3;
      P.a1 = 0;
    }
    LetAll();
    yield return Rnd(0.5, 0.9);
    if (Chance(0.4)) LookCursor(false);
    yield return Rnd(0.6, 1.3);
    P.lx = P.ly = 0;
  }
  // under a burner or a roof there is no room for a tall hat: off it comes, into his pocket. AfterBeat puts it back on
  IEnumerator HatDown() {
    string h = K.HatFor(this);
    if (h == null || Things.HatHigh(h) < 3) yield break;
    P.turn = 20;
    P.a1 = 2.4f;
    yield return 0.16f;
    costume = "";
    Take(1, "hat:" + h);
    P.a1 = 1.2f;
    P.f1 = 1.6f;
    q.v += 2;
    yield return 0.25f;
    yield return Stow(1);
  }
  // what he has been wearing for this comes off: a knock on it, and out falls what was inside
  IEnumerator HatOff(string knock) {
    string h = costume;
    if (string.IsNullOrEmpty(h)) yield break;
    P.turn = 24;
    P.a1 = 2.4f;
    P.ly = -0.6f;
    yield return 0.2f;
    costume = "";
    Look l = Take(1, "hat:" + h);
    P.ly = 0.4f;
    P.a1 = 1.1f;
    P.f1 = 2;
    q.v += 3;
    yield return 0.2f;
    yield return For(0.18, delegate(float k) { l.ang = 180 * k; });
    for (int i = 0; i < 3; i++) {
      P.f1 = 2.8f;
      P.a1 = 0.8f;
      q.v -= 1.5f;
      if (knock != null) {
        V c = Hand(1);
        K.At(this, delegate {
          for (int j = 0; j < 5 - i; j++) {
            PFx f = K.Fx("crumb", c.x + Rnd(-4, 4) * u, c.y + 2 * u);
            f.vx = Rnd(-26, 26) * s;
            f.vy = Rnd(10, 60) * s;
            f.g = 700 * s;
            f.life = 0.8f;
            f.floor = Y - 1;
            f.col = Ink.H(j % 2 == 0 ? knock : "#A8733D");
          }
        });
      }
      yield return 0.1f;
      P.f1 = 1.8f;
      P.a1 = 1.2f;
      yield return 0.1f;
    }
    yield return For(0.14, delegate(float k) { l.ang = 180 * (1 - k); });
    l.ang = 0;
    yield return Stow(1);
  }
  public void LetAll() {
    foreach (Vehicle r in stuff) r.Let();
    stuff.Clear();
    if (costume != null) costume = null;
    skin = null;
    P.line = PointF.Empty;
    NoLeash();
  }
  // one unit of the models in his pixels
  const float UK = Vehicle.UK;
  // units -> screen pixels
  float U(float units) { return units * UK * u; }

  // ================= things in his paws. 0 = the back paw, 1 = the front one, 2 = over his head =================
  // how tall the thing on his head is, for the bubble above it (-1 = a big one)
  public float overH = -1;
  Look Take(int paw, string n) {
    Look q = hold[paw];
    q.Zero();
    if (paw == 2) overH = -1;
    q.seed = rnd.Next(1000);
    if (paw == 1) P.h1 = n;
    else if (paw == 0) P.h0 = n;
    else P.over = n;
    return q;
  }
  string Has(int paw) { return paw == 1 ? P.h1 : paw == 0 ? P.h0 : P.over; }
  void Empty(int paw) {
    if (paw == 1) P.h1 = null;
    else if (paw == 0) P.h0 = null;
    else P.over = null;
  }
  // from behind his back: a short look away, a rummage, there it is
  IEnumerator Fetch(int paw, string n) {
    float t0 = P.turn;
    P.eyes = null;
    P.turn = 128;
    if (paw == 0) {
      P.a0 = 0.2f;
      P.f0 = -1.6f;
    } else {
      P.a1 = 0.2f;
      P.f1 = -1.6f;
    }
    P.ly = 0.3f;
    yield return 0.2f;
    q.v -= 2.5f;
    yield return 0.12f;
    if (paw < 2) Take(paw, n);
    else {
      Take(2, n);
      P.a0 = P.a1 = 2.4f;
    }
    q.v += 5;
    P.turn = t0;
    P.ly = 0;
    if (paw == 0) {
      P.a0 = 1.2f;
      P.f0 = 1.4f;
    } else if (paw == 1) {
      P.a1 = 1.2f;
      P.f1 = 1.4f;
    }
    yield return 0.24f;
  }
  IEnumerator Stow(int paw) {
    float t0 = P.turn;
    P.turn = 128;
    if (paw == 0) {
      P.a0 = 0.2f;
      P.f0 = -1.6f;
    } else if (paw == 1) {
      P.a1 = 0.2f;
      P.f1 = -1.6f;
    }
    yield return 0.24f;
    Empty(paw);
    q.v -= 2.5f;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    yield return 0.1f;
    P.turn = t0;
    yield return 0.14f;
  }
  // out of the paw: from now on it is on its own
  Thing Toss(int paw, float vx, float vy, float av, int where = 0) {
    string n = Has(paw);
    if (n == null) return null;
    V h = paw == 2 ? Head : Hand(paw);
    Thing t = new Thing(this, n, h.x, h.y, where);
    t.q.Copy(hold[paw]);
    t.q.ang = t.q.outw = t.q.yaw = 0;
    t.dir = dir;
    t.tilt = dir * hold[paw].ang;
    t.Facing(YawDeg);
    if (paw < 2) {
      t.Size();
      V g = t.At(t.p.gx, t.p.gy, 0);
      t.x += h.x - g.x;
      t.y += h.y - g.y;
    }
    Empty(paw);
    t.Throw(vx, vy, av);
    return t;
  }
  Look Catch(Thing t, int paw) {
    Look q = Take(paw, t.n);
    q.Copy(t.q);
    q.ang = q.yaw = 0;
    t.End();
    stuff.Remove(t);
    return q;
  }
  // stands on whatever he stands on
  Thing Put(string n, float x, int where = 0) {
    Thing t = new Thing(this, n, x, OnSurf ? Y : mon.ground, where);
    t.dir = dir;
    if (surf == "win") t.landY = Y;
    t.Facing(t.dir * t.view);
    return t;
  }
  Thing Air(string n, float x, float y, int where = 0) {
    Thing t = new Thing(this, n, x, y, where);
    t.dir = dir;
    if (surf == "win") t.landY = Y;
    t.Facing(t.dir * t.view);
    return t;
  }
  Pile Heap(float x, int where = 0) {
    Pile p = new Pile(this, x, where);
    if (surf == "win") p.landY = Y;
    return p;
  }

  // ================= the little suitcase: something big comes out of it and goes back into it =================
  // he puts it down, a kick, the lid flies open, and up comes the thing
  IEnumerator Unpack(Thing t) {
    int d = t.x >= X ? 1 : -1;
    t.grow = 0.02f;
    float away = U(t.p.w + 9) + 3 * u;
    if (Math.Abs(t.x - X) < away || Math.Abs(t.x - X) > away + 14 * u) yield return Go(t.x - d * away, "trot");
    if (!OnSurf) yield break;
    dir = t.x >= X ? 1 : -1;
    P.turn = 44;
    yield return Fetch(1, "case");
    P.turn = 44;
    P.hip = 2.1f;
    P.lean = 6;
    yield return 0.12f;
    Thing c = Toss(1, dir * 60 * s, -150 * s, 0, 2);
    if (c == null) yield break;
    c.dir = 1;
    float tx = t.x;
    c.onTick = delegate(Thing z) {
      if (!z.fall) return;
      z.vx = (tx - z.x) * 6;
    };
    P.hip = 3;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    double t0 = Now;
    while (!c.rest && Now - t0 < 1.1) yield return null;
    c.x = tx;
    c.vx = 0;
    c.tilt = 0;
    yield return 0.1f;
    P.lean = -6;
    yield return 0.12f;
    P.lean = 9;
    q.v += 3;
    for (int i = 0; i < 3; i++) {
      c.tilt = i % 2 == 0 ? 7 : -7;
      yield return 0.05f;
    }
    c.tilt = 0;
    P.lean = 0;
    c.q.a = 1;
    K.At(this, delegate { K.Dust(tx, c.y, 6, s); });
    P.a0 = P.a1 = 1.2f;
    q.v += 4;
    yield return Swell(t);
    c.End();
    stuff.Remove(c);
    P.a0 = P.a1 = 0;
  }
  IEnumerator Swell(Thing t) {
    Spring g = new Spring(0.2f);
    g.v = 7;
    double t0 = Now;
    while (Now - t0 < 0.7) {
      t.grow = Cl(g.To(1, 3.1f, 0.3f, K.dtNow), 0.05f, 1.4f);
      yield return null;
    }
    t.grow = 1;
  }
  // and back in: it shrinks into the case, the case hops into his paw
  // the case he has just shut
  Thing cased;
  IEnumerator Encase(Thing t) {
    dir = t.x >= X ? 1 : -1;
    P.turn = 44;
    P.lean = -5;
    yield return 0.14f;
    P.lean = 8;
    P.a1 = 1;
    P.f1 = 3;
    q.v += 3;
    yield return 0.06f;
    Thing c = cased = Put("case", t.x, 2);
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
  }
  IEnumerator Pack(Thing t) {
    if (t.gone || !OnSurf) yield break;
    yield return Encase(t);
    yield return 0.16f;
    yield return Grab(cased);
    yield return Stow(1);
  }
  // falls from above: first the shadow, then the thing
  IEnumerator DropIn(Thing t, float high) {
    t.y = Math.Max(mon.scr.Top - U(t.p.h), t.Floor - high * u);
    bool hit = false;
    t.onHit = delegate(Thing z) {
      if (!hit) {
        hit = true;
        K.At(this, delegate { K.Dust(z.x, z.Floor, 9, s); });
        q.v -= 4;
        hip.v -= 22;
      }
    };
    t.Throw(0, 0, 0);
    double t0 = Now;
    while (!t.rest && Now - t0 < 2.5) {
      P.ly = Now - t0 < 0.35 ? -1 : 0.4f;
      yield return null;
    }
    t.onHit = null;
  }

  // ================= gestures =================
  void Straight() {
    P.q = 0;
    P.hip = 3;
    P.lean = P.bx = P.dy = 0;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.lx = P.ly = 0;
    P.eyes = null;
    P.mouth = null;
    P.on0 = P.on1 = P.front = false;
    P.sit = P.loaf = P.dangle = 0;
    P.sweat = P.blush = P.puff = false;
    P.lid = 0;
    P.tuck = P.splay = 0;
  }
  IEnumerator Nod(int n) {
    for (int i = 0; i < n; i++) {
      P.ly = 0.9f;
      P.q = -0.06f;
      P.lean = 6;
      yield return 0.12f;
      P.ly = 0;
      P.q = 0.02f;
      P.lean = 0;
      yield return 0.12f;
    }
    P.q = 0;
  }
  IEnumerator NoNo() {
    float t0 = P.turn;
    for (int i = 0; i < 4; i++) {
      P.turn = (i % 2 == 0 ? -26 : 26);
      P.lx = (i % 2 == 0 ? -1 : 1) * dir;
      yield return 0.12f;
    }
    P.turn = t0;
    P.lx = 0;
    yield return 0.1f;
  }
  IEnumerator Shrug() {
    P.turn = 8;
    P.a0 = P.a1 = 1.6f;
    P.hip = 2.4f;
    P.q = -0.06f;
    P.mouth = "flat";
    P.ly = -0.4f;
    yield return 0.6f;
    P.a0 = P.a1 = 0;
    P.hip = 3;
    P.q = 0;
    P.mouth = null;
    P.ly = 0;
    yield return 0.18f;
  }
  IEnumerator Think(float sec) {
    P.turn = 16;
    P.ly = -0.9f;
    P.lx = 0.7f * dir;
    P.lean = -4;
    HandTo(2.6f, -4.4f);
    double t0 = Now;
    while (Now - t0 < sec) {
      tap = 0.7f * Math.Max(0, Sin2((Now - t0) * 11));
      yield return null;
    }
    tap = 0;
    P.on1 = P.front = false;
    P.lean = 0;
    P.lx = P.ly = 0;
  }
  IEnumerator Slump(float sec) {
    P.eyes = "sad";
    P.q = -0.12f;
    P.hip = 1.8f;
    P.lean = 9;
    P.ly = 0.9f;
    P.a0 = P.a1 = -0.9f;
    yield return sec;
    Straight();
  }
  IEnumerator Strut(float sec) {
    P.eyes = "happy";
    P.q = 0.1f;
    P.lean = -8;
    P.turn = 26;
    P.a0 = P.a1 = -0.6f;
    P.blush = true;
    yield return 0.2f;
    double t0 = Now;
    while (Now - t0 < sec) {
      P.lean = -8 + 2 * Sin2((Now - t0) * 7);
      yield return null;
    }
    Straight();
  }
  IEnumerator Hooray(int n) {
    P.eyes = "happy";
    P.turn = 18;
    for (int i = 0; i < n; i++) {
      P.hip = 2;
      P.q = -0.09f;
      P.a0 = P.a1 = 0.6f;
      yield return 0.09f;
      P.hip = 3;
      P.q = 0;
      P.a0 = P.a1 = 2.3f;
      Hop(16 + 6 * i);
      while (surf == "air") yield return null;
      yield return 0.05f;
    }
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.12f;
  }
  IEnumerator Palm() {
    P.turn = 8;
    HandTo(1.8f, -6.2f);
    P.eyes = "closed";
    P.q = -0.05f;
    yield return 0.45f;
    P.lean = 3;
    yield return 0.16f;
    P.lean = -3;
    yield return 0.16f;
    P.lean = 0;
    yield return 0.2f;
    P.on1 = P.front = false;
    P.eyes = null;
    P.q = 0;
  }
  IEnumerator LookTwice(float x, float y) {
    LookAt(x, y, false);
    yield return 0.45f;
    P.lx = -P.lx;
    P.ly = 0;
    yield return 0.35f;
    LookAt(x, y, false);
    P.eyes = "big";
    q.v += 7;
    hip.v += 14;
    yield return 0.35f;
  }
  IEnumerator Gasp() {
    P.eyes = "big";
    P.mouth = "o";
    q.v += 7;
    P.a0 = P.a1 = 1.6f;
    yield return 0.4f;
    P.a0 = P.a1 = 0;
    P.mouth = null;
  }
  IEnumerator Giggle(float sec) {
    P.eyes = "happy";
    P.blush = true;
    yield return For(sec, delegate(float k) {
      P.q = 0.055f * Sin2(k * sec * 34);
      P.lean = 2.5f * Sin2(k * sec * 9);
    });
    P.q = 0;
    P.lean = 0;
    P.eyes = null;
    P.blush = false;
  }
  IEnumerator Shiver(float sec) {
    yield return For(sec, delegate(float k) {
      P.bx = 0.35f * Sin2(k * sec * 55);
      P.q = -0.05f;
    });
    P.bx = 0;
    P.q = 0;
  }
  IEnumerator Sigh() {
    P.q = 0.08f;
    P.ly = -0.5f;
    yield return 0.4f;
    P.eyes = "half";
    P.q = -0.09f;
    P.ly = 0.6f;
    P.a0 = P.a1 = -0.7f;
    K.At(this, delegate {
      V m = OnBody(8, -5);
      PFx f = K.Fx("dust", m.x, m.y);
      f.vx = dir * 40 * s;
      f.drag = 3;
      f.life = 0.5f;
    });
    yield return 0.55f;
    P.q = 0;
    P.ly = 0;
    P.a0 = P.a1 = 0;
    P.eyes = null;
  }
  // rubs the paws together: done
  IEnumerator Dusting() {
    P.turn = 14;
    P.ly = 0.6f;
    for (int i = 0; i < 4; i++) {
      HandsTo(0, -3.6f + (i % 2) * 1.4f, 6 - (i % 2) * 3);
      q.v += 1.2f;
      yield return 0.1f;
    }
    P.on0 = P.on1 = P.front = false;
    P.ly = 0;
  }
  IEnumerator Whistle(float sec) {
    P.turn = 10;
    P.mouth = "o";
    P.ly = -0.8f;
    P.lx = -0.8f * dir;
    double t0 = Now, n0 = 0;
    while (Now - t0 < sec) {
      P.bx = 0.5f * Sin2((Now - t0) * 5);
      if (Now > n0) {
        n0 = Now + 0.42;
        K.At(this, delegate {
          V m = OnBody(6, -7);
          PFx f = K.Fx("note", m.x, m.y);
          f.vy = -26 * s;
          f.vx = dir * 14 * s;
          f.life = 1;
        });
      }
      yield return null;
    }
    P.mouth = null;
    P.ly = P.lx = 0;
    P.bx = 0;
  }
  IEnumerator Scratch(float sec) {
    P.turn = 14;
    P.a1 = 2.3f;
    P.ly = -0.3f;
    yield return For(sec, delegate(float k) {
      P.f1 = 1.2f * Sin2(k * sec * 24);
      P.lean = 2 * Sin2(k * sec * 12);
    });
    P.a1 = P.f1 = 0;
    P.ly = 0;
    P.lean = 0;
  }
  IEnumerator Wipe() {
    P.eyes = "closed";
    P.turn = 12;
    HandTo(-3, -7.4f);
    yield return 0.12f;
    for (int i = 0; i < 5; i++) {
      HandTo(-3 + i * 1.7f, -7.4f);
      yield return 0.05f;
    }
    P.on1 = P.front = false;
    K.At(this, delegate {
      V m = OnBody(8, -7);
      PFx f = K.Fx("drop", m.x, m.y);
      f.vx = dir * 70 * s;
      f.vy = -60 * s;
      f.g = 500 * s;
      f.life = 0.5f;
    });
    P.eyes = null;
    yield return 0.15f;
  }
  IEnumerator Peer(int d, float sec) {
    dir = d;
    P.turn = 40;
    P.hip = 2.5f;
    P.lean = 12;
    P.lx = d;
    P.ly = 0.3f;
    P.a0 = -0.5f;
    yield return sec;
    P.hip = 3;
    P.lean = 0;
    P.lx = P.ly = 0;
    P.a0 = 0;
  }
  IEnumerator Gulp() {
    P.mouth = "flat";
    P.q = 0.07f;
    yield return 0.14f;
    P.q = -0.08f;
    P.ly = 0.5f;
    yield return 0.14f;
    P.q = 0;
    P.ly = 0;
    P.mouth = null;
  }
  // falls over like a board and lies there. d: 1 = on his front, -1 = on his back
  IEnumerator Topple(int d) {
    P.a0 = P.a1 = 1.6f;
    roll = (float)Math.Round(rot.x / 360) * 360 + 90 * d * dir;
    rot.v += 260 * d * dir;
    double t0 = Now;
    while (Now - t0 < 0.34) yield return null;
    q.v -= 6;
    K.Dust(X + d * dir * 8 * u, Y, 6, s);
    P.a0 = P.a1 = 0;
  }
  IEnumerator GetUp() {
    P.a0 = P.a1 = 1.2f;
    roll = (float)Math.Round(rot.x / 360) * 360;
    yield return 0.42f;
    roll = float.NaN;
    P.a0 = P.a1 = 0;
    q.v -= 3;
  }
  // walks up and stands so that the thing is within reach of the front paw; d = which side of it he stands on
  IEnumerator Beside(float x, float gap, string g, float near = 0) {
    float side = X <= x ? -1 : 1;
    if (x + side * gap * u < SurfMin()) side = 1;
    if (x + side * gap * u > SurfMax()) side = -1;
    yield return Go(x + side * gap * u, g, near);
    dir = x >= X ? 1 : -1;
    P.turn = 44;
  }
  // enough room to both sides? (in his pixels) else he walks a little first. l = behind him, r = in front of him
  IEnumerator RoomFor(float l, float r) {
    float a = SurfMin(), b = SurfMax();
    if (b - a < (l + r) * u) {
      if (surf == "win" && b - a < (l + r - 12) * u) yield return Miss(X, Y, 2);
      yield break;
    }
    if (dir > 0 && X + r * u > b && X - r * u > a) dir = -1;
    else if (dir < 0 && X - r * u < a && X + r * u < b) dir = 1;
    float lo = a + (dir > 0 ? l : r) * u, hi = b - (dir > 0 ? r : l) * u, x = Cl(X, lo, hi);
    int d = dir;
    if (Math.Abs(x - X) > 4) {
      yield return Go(x, "trot");
      dir = d;
      P.turn = 30;
      yield return 0.15f;
    }
  }
  void Note(float x, float y, float vx) {
    K.At(this, delegate {
      PFx f = K.Fx("note", x, y);
      f.vy = -Rnd(30, 46) * s;
      f.vx = vx;
      f.life = Rnd(1.0, 1.5);
    });
  }
  void Splash(float x, float y, int n, float pow, string col) {
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("crumb", x + Rnd(-4, 4) * u, y);
        f.vx = Rnd(-110, 110) * pow * s;
        f.vy = -Rnd(90, 250) * pow * s;
        f.g = 720 * s;
        f.life = Rnd(0.5, 0.95);
        f.size = Rnd(1, 2);
        f.floor = Y - 1;
        f.col = Ink.H(i % 3 == 0 ? "#FFFFFF" : col);
      }
    });
  }
  void Poof(float x, float y, int n) {
    K.At(this, delegate { K.Dust(x, y, n, s); });
  }
  void Ringing(float x, float y, float size, string col) {
    K.At(this, delegate {
      PFx f = K.Fx("ring", x, y);
      f.life = 0.35f;
      f.size = size;
      f.col = Ink.H(col);
    });
  }
  void SayX(string key) { SayV("x." + key); }
}
