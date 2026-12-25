// Clawd the desktop pet: one thing every five minutes.
//   FIVE      the hard minimum from the END of one big thing to the start of the next, one clock for both of them, kept over a restart.
//             Rides, fireworks, the way up to their place, the green one and what they do by themselves with toys count as well.
//   Mark      it begins anew: one of them has come up or gone, the owner is back, a game is over, a toy has been played with, a bang.
//   GoesOn    what belongs to a big thing is done at once and is part of it: he climbs back to his place, the other one comes along.
//   free      what the owner starts himself: a toy he puts there, a throw, the little window. And the way back up after he took them down.
// Everything that begins something big by itself asks Five first.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;

partial class PetBrain {
  public const double FIVE = 300;
  public double HardGap { get { return FIVE * Math.Max(0.05, Math.Min(1, C.eventMinutes / 5)); } }
  // from when on something big may begin
  // (the notes are kept in whole seconds)
  public double BigFree {
    get {
      double w = When("bigover");
      return w <= 0 ? 0 : Math.Min(w, tNow) + 1 + HardGap;
    }
  }
  // (somebody getting ready for something counts: not two at once)
  public bool Five(double t) {
    return t >= BigFree && !toyOn && bigName == null && A.next == null && B.next == null && pairNext == null
        && BigNow() == null;
  }
  public double FreeFor(double t) { return t - BigFree; }
  public void Mark(double t) { SetWhen("bigover", t); }
  // a ride is a big thing too, although he takes it like a small one
  static bool Minor(string n) { return n != "ride" && n != "hangon" && (SMALL.Contains(n) || ANSWER.Contains(n)); }

  // something has landed on his head and he takes it off: that is no big thing of its own
  bool toyOn;
  readonly bool[] was5 = new bool[3], went5 = new bool[3];
  double goesLook;
  // once a frame, from BigStep
  void FiveStep(double t) {
    bool toy = Box.boom != null;
    foreach (Buddy b in new Buddy[] { A, B }) {
      if (b.Out != was5[b.who]) {
        was5[b.who] = b.Out;
        Mark(t);
      }
      if (b.Is("given")) toy = true;
    }
    if (toyOn && !toy) Mark(t);
    toyOn = toy;
    // what somebody was just getting ready for when a toy came in between: not straight after it
    if ((toy || duo == "toys") && (A.next != null || B.next != null || pairNext != null)) {
      bool big = pairNext != null;
      foreach (Buddy b in new Buddy[] { A, B })
        if (b.next != null && !Minor(b.next)) {
          b.next = null;
          big = true;
        }
      if (big) {
        pairNext = null;
        A.standby = B.standby = false;
        Log("later: a toy came in between");
      }
    }
  }
  // a big thing has just ended. Does something belong to it? true = it is not over yet
  bool GoesOn(double t) {
    if (Gone || Film.On || FullFront || leaving || Hidden || asks > 0 || RingingTimer || holdingCursor || panelOpen
        || Box.bar.open || talk != null || chat != null)
      return false;
    if (A.next != null || B.next != null || pairNext != null) return t - plannedAt < 20;
    if (t < goesLook) return t < goesTill && t - quietAt < 9;
    goesLook = t + 0.3;
    bool waits = false;
    foreach (Buddy b in new Buddy[] { A, B }) {
      if (went5[b.who] || !b.Out || b.Asleep) continue;
      bool ready = ReadyFor(b);
      if (ready && followDue > t && !AtWork && Astray(b, t)) {
        went5[b.who] = true;
        Plan(b, "tomain", t);
        return true;
      }
      float x;
      if (b.surf != "ground" || b.mon != MonOf(SpotOf(lone ? b.who : 1)) || t < b.stayUntil || t < b.outUntil
          || Box.On(b) || SpotWay(b, out x) == null)
        continue;
      // he is just doing something small: a few seconds
      if (!ready) {
        waits = true;
        continue;
      }
      went5[b.who] = true;
      b.upSee = 0;
      SetWhen("uphome" + b.who, t);
      SetWhen("upfor" + b.who, t);
      Plan(b, SpotOf(lone ? b.who : 1).prog == BARPROG ? "bar" : "window", t);
      cb = A;
      return true;
    }
    cb = A;
    if (waits) goesTill = t + 0.5;
    return waits && t - quietAt < 9;
  }
  double goesTill;
  // he came off his place since the last big thing (a throw, the window went away): the way back up is the answer to that and need not wait
  bool TakenDown(Buddy b) { return b.offAt > When("bigover"); }
}

partial class ToyBox {
  // The green one's time has come: the next free moment is its own, for a minute and a half, and later for as long as it takes.
  // (Not while it cannot go off anyway: a call, a game, nobody at the computer)
  public bool FirstTurn(double t) {
    ToyItem it = Find("nuke");
    if (it == null || boom != null || !(it.armed || Due(it)) || !AtDesk || call || it.mon == null || Playing(it.mon)
        || !it.Free || it.b.on == 0)
      return false;
    return K.FreeFor(t) < (it.here > LATE ? 1200 : it.here > HURRY ? 240 : 90);
  }
}
