// Clawd the desktop pet: every screen is a room of its own. Two screens may stand far apart on a desk,
// so nothing reaches from one to the other: no talk, no ball, no bubble over the edge, and whoever is thrown bounces off the side of
// the screen he is on. Going to the other screen is a trip: he walks off at the edge, is away for some seconds, and comes in at the
// edge of the other one, out of breath. When each of them lives on his own screen, one goes to see the other now and then.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // what can be seen of him or his things: only what is on that screen. In the owner's hand he may hang across the edge
  RectangleF Room(Mon m) { return C.farScreens ? (RectangleF)m.scr : desk; }
  RectangleF RoomOf(Buddy b) {
    return b.surf == "held" || b.surf == "none" || b.astride && (b.surf == "win" || b.Holding) ? desk : Room(b.mon);
  }
  // on which side of this screen the way to that one is. When they stand above each other: the side he is nearer to
  public static int SideTo(Mon a, Mon b, float x) {
    float over = Math.Min(a.scr.Right, b.scr.Right) - Math.Max(a.scr.Left, b.scr.Left);
    if (over > 0.3f * Math.Min(a.scr.Width, b.scr.Width)) return x < (a.work.Left + a.work.Right) / 2f ? -1 : 1;
    return b.scr.Left + b.scr.Width / 2f > a.scr.Left + a.scr.Width / 2f ? 1 : -1;
  }
  // his place is on another screen and nothing keeps him here
  bool Astray(Buddy b, double t) { return b.mon != MonOf(SpotOf(b.who)) && b.surf == "ground" && t > b.stayUntil; }
  // each on his own screen for a while: one of them goes and sees the other one, or, once in a long while, calls across
  Buddy WantsCompany(List<Buddy> can) {
    if (!Split || tNow - When("company") < 5400 || A.away || B.away || A.outUntil > tNow || B.outUntil > tNow)
      return null;
    List<Buddy> l = new List<Buddy>();
    foreach (Buddy b in can)
      if (b.surf == "ground" && b.mon == MonOf(SpotOf(b.who)) && Other(b).OnSurf && !Other(b).Asleep) l.Add(b);
    return l.Count == 0 || !Chance(0.4) ? null : l[rnd.Next(l.Count)];
  }
  double farAt;
  void FarStep(double t) {
    if (!Split || !C.farScreens || A.away || B.away) {
      farAt = 0;
      return;
    }
    if (farAt == 0) farAt = t + Rnd(300, 1500);
    if (t < farAt || t - When("farcall") < 3 * 3600) return;
    if (BigOn || leaving || W.IdleSec() > 90 || AtWork || !A.Free || !B.Free || !A.Low3 || !B.Low3 || A.bub != null
        || B.bub != null || HandOn(A) || HandOn(B)) {
      farAt = t + Rnd(20, 60);
      return;
    }
    SetWhen("farcall", t);
    farAt = t + 4 * 3600;
    Buddy f = Either, o = Other(f);
    Tell("small", "farcall", f.who);
    cb = f;
    f.Over("far", f.FarCall(o));
    cb = o;
    o.Over("far", o.FarAnswer(f));
    cb = A;
  }
}

partial class Buddy {
  // between two screens: nobody can see, hear or catch him
  public bool away;

  // the trip to another screen. say = what he says when he is there
  // with what is his, when that is easy (clawd_pet_toykeep.cs)
  public IEnumerator TripTo(Mon m, bool hurry, string say) {
    return Bx.TakesAlong(this, m, hurry) != null ? TripWith(Bx.HisOwn(this), m, say) : TripTo0(m, hurry, say);
  }
  public IEnumerator TripTo0(Mon m, bool hurry, string say) {
    if (m == mon || surf != "ground") yield break;
    if (!hurry) yield return StandUp();
    int d = PetBrain.SideTo(mon, m, X), was = act == null ? 1 : act.prio;
    bool apart = K.C.farScreens;
    float edge = d > 0 ? mon.Max : mon.Min;
    if (hurry) yield return Rush(edge, 1.8f);
    else {
      // clawd_pet_travel.cs
      dir = d;
      P.turn = 46;
      P.lx = d * 0.8f;
      P.lean = 3;
      yield return 0.6f;
      if (Chance(0.6)) {
        SayV("trip.go");
        yield return 1.6f;
      }
      P.lx = 0;
      P.lean = 0;
      Goal by;
      string ride1 = K.RideAcross(this, m, out by);
      if (ride1 != null) {
        yield return Ride(ride1, by, float.NaN);
        if (mon.All == m.All && surf == "ground") {
          yield return LookRound();
          if (!string.IsNullOrEmpty(say) && surf == "ground") SayV(say);
        }
        yield break;
      }
      if (Math.Abs(edge - X) > 1100 * s) {
        yield return Go(Lerp(X, edge, Rnd(0.35, 0.6)), "trot");
        if (surf != "ground") yield break;
        yield return LookRound();
        if (surf != "ground") yield break;
        dir = d;
      }
      yield return Go(edge, Math.Abs(edge - X) > 500 * s ? "trot" : "walk");
    }
    // something was in the way: another time
    if (surf != "ground" || Math.Abs(X - edge) > 24 * u) yield break;
    if (act != null) act.prio = Math.Max(act.prio, 2);
    freeX = true;
    try {
      yield return Go(d > 0 ? mon.scr.Right + 15 * u : mon.scr.Left - 15 * u, hurry ? "run" : "walk");
      if (surf != "ground") yield break;
      away = true;
      HushNow();
      SetMon(m);
      float um = m.u;
      PlaceAt(d > 0 ? m.scr.Left - 15 * um : m.scr.Right + 15 * um, m.ground, "ground");
      dir = d;
      double t0 = Now, gone = !apart ? 0.05 : hurry ? 0.5 : Rnd(4, 9);
      while (Now - t0 < gone) yield return null;
      away = false;
      Log("on the other screen after " + (Now - t0).ToString("0.0") + " s");
      yield return Go(d > 0 ? m.Min + (hurry ? 1 : Rnd(16, 46)) * um : m.Max - (hurry ? 1 : Rnd(16, 46)) * um, hurry
          ? "run" : "walk");
    } finally {
      away = false;
      freeX = false;
      BackInside();
      if (act != null) act.prio = was;
    }
    if (surf != "ground" || hurry) yield break;
    if (!apart) {
      yield return LookRound();
      yield break;
    }
    // that was a long way: hands on the knees first
    P.turn = 26;
    P.hip = 2.1f;
    P.lean = 9;
    P.a0 = P.a1 = 0.25f;
    P.eyes = "closed";
    double t1 = Now;
    bool said = false;
    float sec = Rnd(3.4, 5);
    while (Now - t1 < sec && surf == "ground") {
      float e = (float)(Now - t1), k = Math.Max(0.25f, 1 - e / sec);
      P.q = 0.06f * k * Sin2(e * 6.5);
      P.mouth = Sin2(e * 6.5) > 0 ? "o" : null;
      if (e > sec * 0.55f) {
        P.eyes = null;
        P.hip = 2.8f;
        P.lean = 4;
      }
      if (!said && e > 1.1f && say != "") {
        said = true;
        SayV(say == null ? "trip.here" : say, 2);
      }
      yield return null;
    }
    P.mouth = null;
    P.q = 0;
    P.hip = 3;
    P.lean = 0;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.4f;
    yield return LookRound();
  }
  // back to the screen the place below the screen stands under
  public IEnumerator ToMain(bool hurry) { yield return TripTo(K.H, hurry, "trip.home"); }
  // home, where his place is
  public IEnumerator TripHome() {
    Mon m = K.MonOf(K.SpotOf(who));
    if (m == mon) m = K.H;
    string line = K.JustMoved(this) ? "trip.move" : "trip.home";
    yield return TripTo(m, false, "");
    if (mon.All != m.All || surf != "ground") yield break;
    homeSay = line;
    homeAt = Now;
    yield return UpHome();
  }
  // The way home ends in his place, not somewhere below it.
  // What he says about it he says when he sits there (TakeSeat). string "" = nothing on the way
  public string homeSay;
  public double homeAt = -99;
  public IEnumerator UpHome() {
    double t0 = Now;
    bool looked = false;
    while (surf == "ground" && Now - t0 < 12) {
      float x;
      Way w = K.SpotWay(this, out x);
      if (w == null) yield break;
      Buddy o = K.Other(this);
      // one after the other
      if (o.Out && !o.away && o.mon.All == mon.All && !o.OnSurf || o.Is("bar") && o.surf == "ground"
          || o.Is("window") && o.surf == "ground") {
        goalX = float.NaN;
        looked = true;
        dir = o.X > X ? 1 : -1;
        P.turn = 30;
        P.ly = o.Y < Y - 6 * u ? -0.7f : 0;
        P.lx = 0.6f * dir;
        yield return 0.2f;
        continue;
      }
      P.lx = P.ly = 0;
      bool bar = BarEye.IsBar(w.h);
      K.SetWhen(bar ? "bars" : "ups", Now);
      K.SetWhen("uphome" + who, Now);
      if (Low3) yield return StandUp();
      dir = w.stand > X ? 1 : -1;
      P.turn = 36;
      P.ly = -0.7f;
      P.lx = dir * 0.6f;
      yield return looked ? 0.3f : Rnd(0.5, 1.1);
      P.ly = P.lx = 0;
      act.prio = Math.Max(act.prio, 1);
      yield return GoUp(w, false);
      if (surf != "win") yield break;
      if (bar) Bump("bars");
      x = K.Aside(this, x);
      Claim(x, winH);
      yield return Go(x, "walk");
      act.prio = 0;
      yield break;
    }
    P.lx = P.ly = 0;
  }
  // over to the other one, and he sits with him for a while
  public IEnumerator Company() {
    Buddy o = K.Other(this);
    K.SetWhen("company", Now);
    if (!o.Out || o.mon == mon || surf != "ground") {
      yield return Idle(1);
      yield break;
    }
    Mon m = o.mon;
    yield return TripTo(m, false, "trip.visit");
    if (mon != m || surf != "ground") yield break;
    dir = o.X > X ? 1 : -1;
    P.turn = 40;
    if (o.OnSurf && o.mon == m) yield return Wave(1.2);
    float side = o.X < (m.Min + m.Max) / 2 ? 1 : -1;
    stayUntil = Now + Rnd(15, 40) * 60;
    stayAt = new Seat();
    stayAt.mon = m;
    stayAt.win = IntPtr.Zero;
    stayAt.x = Cl(o.X + side * Rnd(34, 64) * u, m.Min, m.Max);
  }

  // a joke for once in a day: calling somebody who is much too far away
  public IEnumerator FarCall(Buddy o) {
    int d = PetBrain.SideTo(mon, o.mon, X), d0 = dir;
    float t0 = P.turn;
    dir = d;
    P.turn = 38;
    P.lx = d * 0.8f;
    P.ly = -0.3f;
    yield return 0.8f;
    P.a0 = P.a1 = 2.1f;
    P.f0 = P.f1 = 2;
    P.lean = 5;
    P.mouth = "o";
    SayV("far.call", 1);
    yield return 1.4f;
    P.mouth = null;
    P.a0 = P.f0 = 0;
    P.a1 = 1.6f;
    P.f1 = 2.6f;
    P.lean = 3;
    yield return Rnd(4.6, 6);
    P.a1 = P.f1 = 0;
    P.lean = 0;
    SayV("far.end", 2);
    yield return 1.8f;
    P.lx = P.ly = 0;
    dir = d0;
    P.turn = t0;
  }
  public IEnumerator FarAnswer(Buddy o) {
    yield return Rnd(2.6, 3.4);
    int d = PetBrain.SideTo(mon, o.mon, X), d0 = dir;
    float t0 = P.turn;
    dir = d;
    P.turn = 38;
    P.lx = d * 0.8f;
    P.lean = 5;
    yield return 0.6f;
    SayV("far.answer", 1);
    P.a1 = 1.8f;
    double t1 = Now;
    while (Now - t1 < 1.8) {
      P.a1 = 1.8f + 0.45f * Sin2(Now * 12);
      yield return null;
    }
    P.a1 = 0;
    P.lean = 0;
    yield return 0.8f;
    P.lx = 0;
    dir = d0;
    P.turn = t0;
  }
}
