// Clawd the desktop pet, the toy box: the green one's time has come, and it does not wait for ever.
//   Send     nobody is on its screen: one of them goes over there, for a reason of his own
//   here     how long the owner has been at the computer since then, kept over a restart. The longer, the less they
//   need a perfect moment: a small pause of the
//            mouse is enough, and in the end the mouse does not matter. What never gives way: he types right now, a call, a game or a film, asleep.
//            While they watch a film it stands still, and goes on afterwards where it was
//   Rigged   once its time has come there are no harmless plays with it any more: whoever begins one has the
//   accident, and it ends on the button. Only in a call, a game or a film it is a play like before
//   Visit    somebody has been on its screen for some minutes: now and then he goes up to it, sniffs at it, taps it and walks off, also
//            while something keeps it waiting.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.IO;

partial class ToyBox {
  // gates: seconds spent at each of them (tests)
  public const double HURRY = 300, LATE = 600;
  double hereAt, sendAt = -1, waitLog = -1;
  public string gate = "";
  public readonly Dictionary<string, double> gates = new Dictionary<string, double>();
  static bool Due(ToyItem it) { return it.lived >= it.fuse && it.lived >= 600; }
  bool AtDesk { get { return !K.Gone && K.W.IdleSec() < 150; } }
  // seconds without a key, and without the mouse, before it may go off
  double KeyGap(ToyItem it) { return it.armed || it.here > LATE ? 3 : it.here > HURRY ? 6 : 12; }
  double HandGap(ToyItem it) { return it.armed || it.here > LATE ? 0 : it.here > HURRY ? 1 : 2.5; }
  bool Called() {
    if (now - callAt > 2) {
      callAt = now;
      call = InCall != null && InCall();
    }
    return call;
  }
  bool Rigged(ToyItem it) {
    return it != null && it.n == "nuke" && (it.armed || Due(it)) && !Called() && !K.Film.On
        && !(it.mon != null && Playing(it.mon));
  }
  // a play that begins now: is it one with the green one, and has its time come? Then it is no play. (Also with a
  // brush, a guitar, the magnet or the spyglass in his paws)
  static readonly HashSet<string> WITHIT = Set("paint.nuke guitar.nuke magnet.stuck scope.high");
  ToyItem RigFor(Buddy b, ToyItem it, string use) {
    if (Rigged(it)) return it;
    if (use == null || !WITHIT.Contains(use)) return null;
    ToyItem g = b.Lies("nuke");
    return Rigged(g) ? g : null;
  }
  // Both of them belong in front of it. Is the other one up on his window, or busy for a moment? Then the one who is at it waves,
  // and waits for him: WAIT seconds, or DOWN when he is already on his way. After that it happens without him, and he
  // gets his fright where he is (AllSooty)
  const double WAIT = 12, DOWN = 30;
  double pressAt = -1, fetchAt;
  Buddy pressBy;
  ToyItem pressIt;
  public bool Pressing { get { return pressIt != null; } }
  void PressStep() {
    if (pressIt == null) return;
    ToyItem it = pressIt;
    Buddy a = pressBy;
    if (!items.Contains(it) || !it.Free || boom != null || K.duo != null || K.Leaving || !a.Out || a.away
        || a.surf != "ground" || a.mon != it.mon || pressAt >= 0 && (!Rigged(it) || !a.Is("given"))) {
      pressIt = null;
      pressAt = -1;
      return;
    }
    Buddy o = K.Other(a);
    if (Here(o, it.mon) && !With(o, it) && !o.Asleep) {
      if (pressAt < 0) {
        pressAt = now;
        fetchAt = now + 0.8;
        K.Log("nuke: " + a.who + " waits for " + o.who);
        K.MyTurn(a);
        a.Do("given", 1, a.CallOver(it, o));
        K.MyTurn(null);
      }
      if (o.surf == "win" && now > fetchAt && (o.Spare || now - pressAt > 3 && o.Calm) && !K.HandOn(o)
          && drag == null && !bar.open && now - K.lastKeyAt > 4) {
        fetchAt = now + 8;
        comeAt = now;
        comeBy = o;
        K.Log("comes down for " + it.n + " " + o.who);
        K.MyTurn(o);
        o.Do("getdown", 1, o.DownFor(it));
        K.MyTurn(null);
      }
      if (now - pressAt < (o.Is("getdown") || o.surf == "air" ? DOWN : WAIT)) return;
    }
    pressIt = null;
    pressAt = -1;
    K.Log("nuke: a play of " + a.who + " is the accident");
    Mishap(a, it);
  }
  // a film on the other screen as well: he is watching
  bool Playing(Mon m) { return K.FullFront || K.W.Front(m.scr) != 0; }

  // in every frame, while it is out and has not gone off
  void RipeStep(ToyItem it) {
    if (it.armed || Due(it)) {
      if (AtDesk && !K.Film.On) {
        it.here += dt;
        if (now > hereAt) {
          hereAt = now + 60;
          dirty = true;
        }
      }
    } else {
      it.here = 0;
      sendAt = waitLog = nearAt = -1;
      return;
    }
    if (now >= nextGate) {
      double st = Math.Min(2, now - gateAt);
      gateAt = now;
      nextGate = now + 1;
      gate = WhyNot(it);
      double s;
      gates.TryGetValue(gate, out s);
      gates[gate] = s + st;
      if (waitLog < 0) waitLog = now + 60;
      else if (now > waitLog) {
        waitLog = now + 600;
        Waits(it);
      }
    }
    if (it.here > HURRY && gate.StartsWith("up on") && K.Five(now)) ComeDown(it);
    Send(it);
    Visit(it);
    Rouse(it);
  }
  // Everybody on its screen sleeps, and the owner has been here for five minutes: one of them has slept enough. (Else
  // it waited for as long as they sleep)
  double rouseAt;
  void Rouse(ToyItem it) {
    if (now < rouseAt) return;
    rouseAt = now + 5;
    if (it.here < HURRY || !AtDesk || call || !it.Free || it.mon == null || Playing(it.mon) || K.duo != null
        || K.Leaving || K.Hidden || now - K.lastKeyAt < 5 || !it.forced && !K.Five(now))
      return;
    Buddy z = null;
    foreach (Buddy b in Two) {
      if (!b.Out || b.away || b.mon != it.mon) continue;
      if (!b.Asleep) return;
      if (z == null || Math.Abs(b.X - it.b.x) < Math.Abs(z.X - it.b.x)) z = b;
    }
    if (z == null || !z.OnSurf || z.act != null && z.act.prio > 1) return;
    rouseAt = now + 120;
    K.Log("nuke: " + z.who + " has slept enough");
    K.MyTurn(z);
    z.Do("wake", 1, z.WakeUp(0));
    K.MyTurn(null);
  }
  double nextGate, gateAt;
  // somebody is over there, or on his way
  bool Company(ToyItem it) {
    foreach (Buddy b in Two) if (b.Out && b.mon == it.mon) return true;
    return false;
  }
  void Send(ToyItem it) {
    if (it.armed && it.here < 60 || !it.Free || it.b.on == 0 || it.b.on > 2 || Company(it)) {
      sendAt = -1;
      return;
    }
    if (sendAt < 0) {
      sendAt = now + (it.here > HURRY ? Rnd(20, 60) : Rnd(60, 300));
      return;
    }
    if (now < sendAt || !K.Five(now) && !it.forced || !AtDesk || call || Playing(it.mon) || K.duo != null
        || K.Leaving || K.Hidden || drag != null || bar.open || now - K.lastKeyAt < 4)
      return;
    Buddy go = null;
    float bd = 1e9f;
    foreach (Buddy b in Two) {
      if (!b.Out || b.away || b.surf != "ground" && b.surf != "win" || !b.Free || b.bub != null || K.HandOn(b)
          || !(it.here > HURRY || AtEase(b) && b.next == null && !K.BigOn))
        continue;
      float d = Math.Abs(b.X - it.b.x);
      if (d < bd) {
        bd = d;
        go = b;
      }
    }
    // when something stops him on the way: once more in two minutes
    if (go == null) return;
    sendAt = now + Rnd(90, 150);
    K.Log("nuke: " + go.who + " goes over to its screen");
    K.MyTurn(go);
    go.next = null;
    go.Do("given", 1, go.ToyTrip(it));
    K.MyTurn(null);
  }

  double nearAt = -1;
  void Visit(ToyItem it) {
    // only in a call, for as long as it lasts. Else it is about to go off anyway, and a look at it is a thing of its
    // own, after which the five minutes begin anew
    if (!Called()) return;
    if (!it.Free || it.b.on == 0 || it.b.on > 2 || !Company(it)) {
      nearAt = -1;
      return;
    }
    if (nearAt < 0) nearAt = now + Rnd(100, 200);
    nearAt = Math.Max(nearAt, it.lastPlay + 240);
    // okAt: nothing is in the way, it is about to go off by itself
    if (now < nearAt || !K.Five(now) || K.FreeFor(now) < 60 || okAt >= 0 && now - okAt < 60 || !AtDesk
        || Playing(it.mon) || K.duo != null || K.Leaving || K.Hidden || drag != null || bar.open
        || now - K.lastKeyAt < 4)
      return;
    Buddy go = null;
    foreach (Buddy b in Two)
      if (b.Out && !b.away && b.mon == it.mon && AtEase(b) && b.next == null && !K.HandOn(b)
          && (b.surf == "ground" ? Reachable(b, it) : b.surf == "win" && now - K.perchedAt > 420)
          && (go == null || Math.Abs(b.X - it.b.x) < Math.Abs(go.X - it.b.x)))
        go = b;
    if (go == null) {
      nearAt = now + 1;
      return;
    }
    if (go.surf == "win") {
      nearAt = now + 6;
      ComeDown(it, go);
      return;
    }
    nearAt = now + Rnd(240, 420);
    K.Log("nuke: " + go.who + " goes near it");
    K.MyTurn(go);
    go.Do("given", 1, go.NukeNear(it));
    K.MyTurn(null);
  }

  // the first thing that is in the way
  public string WhyNot(ToyItem it) {
    if (!AtDesk) return "nobody at the computer";
    if (Called()) return "a call (something has the microphone or the camera open)";
    if (K.Hidden || it.mon != null && Playing(it.mon)) return "a game, a film or a screenshot";
    if (K.Film.On) return "movie night";
    if (now - K.lastKeyAt < KeyGap(it)) return "he types";
    if (bar.open) return "the bar is open";
    if (drag != null) return "he holds a thing";
    if (K.PanelUp || K.holdingCursor || K.Leaving)
      return "the little window, the mouse in their paws, or they are leaving";
    if (!it.Free) return "somebody has it";
    if (it.b.on == 2) return "it stands on something";
    if (it.b.on != 1) return "it lies up on a window";
    if (it.b.awake) return "it still moves";
    if (K.duo != null) return "a scene for two";
    if (!Company(it)) return "nobody on its screen";
    string w = "", l = null;
    foreach (Buddy b in Two) {
      if (!b.Out || b.away || b.mon != it.mon) continue;
      w = b.Asleep ? "asleep" : b.surf != "ground" ? "up on a window or the message box" : !b.Free ? "busy: " +
          (b.act == null ? "-" : b.act.name) : b.bub != null ? "he is talking" : K.HandOn(b) ? "he strokes them"
          : null;
      if (w == null) break;
      if (l == null || l == "asleep") l = w;
    }
    if (w != null) return l ?? "between two screens";
    if (!it.forced && !K.Five(now)) return "something big was a moment ago";
    if (now - K.curMovedAt < HandGap(it)) return "the mouse moves";
    return "the other one is busy";
  }
  // only in the real program: what it waited for, never who or what else is on the screen
  void Waits(ToyItem it) {
    string s = K.W.Local.ToString("d MMM h:mm tt", Inv) + "  its time came " +
        ((it.lived - Math.Max(600, it.fuse)) / 60).ToString("0", Inv) + " min ago, he was here for " +
        (it.here / 60).ToString("0", Inv) + " of them. Waits for: " + gate;
    K.Log("nuke waits: " + s);
  }
}
