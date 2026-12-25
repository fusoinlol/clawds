// Clawd the desktop pet: they dance to the owner's music.
// A dance has a turn of its own, beside all the other things they do:
//   * While music runs and the beat is sure, a real dance every 25 minutes or so, at uneven times. It takes the place of the next big thing.
//   * A new song: every other time one of them can't sit still, soon after it began (not when they have danced a few minutes ago).
//   * When both are up and side by side they mostly dance together. On the chat box, on a window and while the owner
//   types: a small dance on the spot.
//   * Never right in front of where the owner types. The bouncing in between is clawd_pet_bounce.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // danceBoth: both on the spot, the same steps
  double danceDue, songP, songOdd;
  bool songOn;
  public int danceBoth;
  void DanceStep(double t) {
    if (!MusicOn) {
      if (!Music) songOn = false;
      return;
    }
    bool other = songOn && Math.Abs(beatP - songP) > 0.05 * songP;
    if (!other) songOdd = 0;
    else if (songOdd == 0) songOdd = t;
    if (!songOn || other && t - songOdd > 8) {
      songOn = true;
      songOdd = 0;
      songP = beatP;
      if (t - When("danced") > 540 && Chance(0.5)) {
        double at = t + Rnd(15, 120);
        danceDue = danceDue == 0 ? at : Math.Min(danceDue, at);
      }
    }
    if (danceDue == 0) danceDue = Math.Max(t + Rnd(3, 16) * 60, When("danced") + Rnd(12, 30) * 60);
  }
  void Danced(double t) {
    SetWhen("danced", t);
    danceDue = t + (10 + 26 * rnd.NextDouble()) * 60;
    danceBoth = 0;
  }
  // not in front of the line the owner types in
  bool MayDance(Buddy b) {
    if (Box.On(b)) return false;
    if (OnBar(b)) return true;
    if (b.surf == "ground" && InTheWay(b.mon, b.X, b.mon.ground)) return false;
    if (!AtWork) return true;
    PointF p = TypingSpot();
    return !b.mon.scr.Contains((int)p.X, (int)p.Y) || Math.Abs(p.X - b.X) > 100 * b.u
        || Math.Abs(p.Y - b.Y) > 80 * b.u;
  }
  bool DanceNow(List<Buddy> can, double t, bool work) {
    if (!MusicOn || !Bouncy || danceDue == 0 || t < danceDue) return false;
    List<Buddy> l = new List<Buddy>();
    foreach (Buddy b in can) if (MayDance(b)) l.Add(b);
    if (l.Count == 0) return false;
    danceBoth = 0;
    if (l.Count == 2 && SameFloor(A, B) && Math.Abs(A.X - B.X) < 140 * A.u && Chance(0.88)) {
      if (A.surf == "ground" && !work) {
        StageTwo();
        pairNext = planned = "dance2";
        plannedAt = t;
        Log("next two dance2");
        return true;
      }
      danceBoth = 1 + rnd.Next(500);
      A.danceTight = B.danceTight = true;
      Plan(B, "dance", t);
      Plan(A, "dance", t);
      return true;
    }
    Buddy w = l[l.Count == 2 && When("big" + l[1].who) < When("big" + l[0].who) ? 1 : 0];
    w.danceTight = w.surf != "ground" || work;
    Plan(w, "dance", t);
    return true;
  }
}
partial class Buddy {
  public bool danceTight;
  static readonly string[] ONSPOT = { "bounce", "nod", "groove", "wave", "bounce", "robot" };
}
