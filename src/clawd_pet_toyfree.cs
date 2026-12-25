// Clawd the desktop pet, the toy box: busy means busy. Only somebody who is free looks up at what the owner holds,
// goes to something new or takes a thing out of the bar.
// A sleeper turns over or mumbles once, with his eyes shut. What is really dropped on him or right beside him may wake him, slowly and a bit grumpy.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;

// when he last slept or woke up; when a thing woke him; he has turned over already
partial class Buddy {
  public double restAt = -1e9, wokenAt = -1e9;
  public bool noTurn;
}
partial class ToyBox {
  const double DROWSY = 60;
  static readonly HashSet<string> EASY = new HashSet<string> { "idle", "spot", "sit", "walk", "watch", "stretch",
      "edgesit" };
  double heldAt = -1;
  // he sleeps, falls asleep, wakes up, or has done so a moment ago. A thing that woke him he may look at
  public bool Drowsy(Buddy b) { return b.Asleep || Rests(b) || now - b.restAt < DROWSY && now - b.wokenAt > DROWSY; }
  static bool Rests(Buddy b) {
    return b.Is("nap") || b.Is("sleep") || b.Is("wake") || b.P.eyes == "sleep" || b.P.eyes == "sleepy";
  }
  // nothing in his hands, nothing on his mind, nobody he talks to
  public bool AtEase(Buddy b) {
    return b.Free && EASY.Contains(b.act.name) && !Drowsy(b) && !b.Full && b.bub == null && K.duo == null
        && K.talk == null && !K.Chatting;
  }
  // every time PlayStep looks
  void RestStep() {
    foreach (Buddy b in Two) if (b.act != null && Rests(b)) b.restAt = now;
    if (drag == null) heldAt = -1;
    else if (heldAt < 0) {
      heldAt = now;
      K.A.noTurn = K.B.noTurn = false;
    }
    foreach (ToyItem it in items)
      if (!it.thud && it.Lying && now - it.thrown < 20) {
        Thud(it);
        break;
      }
  }
  bool HandNear(Buddy b) {
    V c = b.Centre;
    return b.mon == drag.mon && Math.Abs(K.cur.X - c.x) < 95 * b.u && Math.Abs(K.cur.Y - c.y) < 75 * b.u;
  }
  // the owner holds something, and somebody is near
  void HeldStep() {
    if (now - usedAt >= 60) return;
    foreach (Buddy b in Two) {
      if (!b.Out || b.away || !HandNear(b)) continue;
      if (b.Asleep) {
        if (!b.noTurn && now - heldAt > 2 && !b.Cutting && b.surf != "inside" && b.act.prio == 0
            && now - b.act.t0 > 5) {
          b.noTurn = true;
          if (Chance(0.6)) Turns(b);
        }
        continue;
      }
      if (now > wantAt && AtEase(b)) {
        wantAt = now + Rnd(9, 16);
        K.MyTurn(b);
        b.Over("want", b.Wanting(drag));
        K.MyTurn(null);
        return;
      }
    }
  }
  void Turns(Buddy b) {
    K.MyTurn(b);
    b.Over("turn over", b.TurnOver());
    b.P.eyes = "sleep";
    K.MyTurn(null);
  }
  // it came down on him or right beside him while he slept
  void Rouse(Buddy b, ToyItem it) {
    b.wokenAt = now;
    K.Log("toy " + it.n + " wakes " + b.who);
    K.MyTurn(b);
    b.Do("wake", 1, b.WokenBy(it));
    K.MyTurn(null);
  }
  void Thud(ToyItem it) {
    if (it.thud) return;
    it.thud = true;
    foreach (Buddy b in Two)
      if (b.Asleep && b.surf != "inside" && b.mon == it.mon && Math.Abs(b.Y - it.b.Low) < 6 * b.u
          && Math.Abs(b.X - it.b.x) < it.Half + 16 * b.u) {
        if (Chance(0.6)) Rouse(b, it);
        else if (!b.Cutting) Turns(b);
      }
  }
}

partial class Buddy {
  // his eyes stay shut
  public IEnumerator TurnOver() {
    P.eyes = "sleep";
    P.lid = 0;
    P.lean = -4;
    q.v += 2;
    yield return 0.5f;
    P.lean = -2;
    if (Chance(0.6)) SayV("nap.mumble", 2);
    for (int i = 0; i < 2; i++) {
      P.q = -0.09f;
      yield return 0.5f;
      P.q = -0.03f;
      yield return 0.5f;
    }
    P.lean = 4;
    yield return 0.4f;
  }
  // one eye, what is that, who did that. Then he makes up his mind: he has a look at it, or he goes on sleeping
  public IEnumerator WokenBy(ToyItem it) {
    dir = it.b.x > X ? 1 : -1;
    P.loaf = 1;
    P.sit = 0;
    P.lean = 4;
    P.eyes = "sleep";
    q.v -= 3;
    yield return 0.6f;
    P.eyes = "sleepy";
    P.lid = 0.55f;
    P.turn = 34;
    P.lx = dir * 0.7f;
    yield return 1.1f;
    P.lid = 0.3f;
    P.eyes = "grumpy";
    SayV("toy.woken", 2);
    yield return 2.4f;
    P.lid = 0;
    P.eyes = "sleepy";
    yield return 0.6f;
    if (surf == "ground" && Chance(0.45)) {
      wokenAt = -1e9;
      P.lx = 0;
      P.eyes = "sleep";
      act.name = "nap";
      act.prio = 0;
      yield return Slumber(Rnd(25, 60));
      yield break;
    }
    wokenAt = Now;
    P.lx = 0;
    P.loaf = 0.4f;
    P.q = -0.05f;
    yield return 0.4f;
    P.loaf = 0;
    P.lean = 0;
    P.q = 0;
    P.eyes = null;
    q.v += 2;
    yield return 0.5f;
    yield return Stretch(false);
  }
  IEnumerator Slumber(double len) {
    P.loaf = 1;
    P.sit = 0;
    P.lean = 4;
    P.cap = K.Night;
    double t0 = Now, z = Now + 1;
    while (Now - t0 < len) {
      P.q = -0.07f + 0.045f * Sin2((Now - t0) * 1.5);
      if (Now > z) {
        z = Now + 1.9;
        V h = OnBody(6, -9);
        K.Zed(this, h.x, h.y);
      }
      yield return null;
    }
    P.cap = false;
    P.eyes = "sleepy";
    P.q = 0;
    yield return 0.9f;
    P.loaf = 0;
    P.lean = 0;
    P.eyes = null;
    yield return Stretch(false);
  }
}
