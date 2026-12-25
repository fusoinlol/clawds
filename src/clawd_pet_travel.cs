// Clawd the desktop pet: rides are how they get around. The same ten things as in the long stories (clawd_pet_rides.cs),
// but as short trips of 5 to 12 seconds from here to there: he gets it out, gets in, flies, lands ON the goal, and it is gone again.
// - When: up to a high window or onto the message box, down from one, far across the floor, over to the other monitor: about every second big way.
//   And when no way was long enough for a while, he takes a ride anyway (RideStep), so that the owner sees one about every 15 to 20 minutes.
// - Which: a bag with all ten, one after the other in a shuffled order, never the same one twice running (PickRide).
// - The goal may move or go away in the air (Goal.Fresh): then he turns round and picks another one (LostGoal).
// - Not a big thing on the clock, but not within a minute of one. Not in front of the place where the owner is typing (TypeZone).
// How each trip looks: clawd_pet_travel2.cs. What they say: clawd_pet_words_travel.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // ---------- which one ----------
  public static readonly string[] TRIPS = { "heli", "hotair", "hero", "jet", "dart", "carpet", "soap", "pigeon",
      "hopper", "mole" };
  // films and tests: this one next
  public string forceTrip;
  List<string> RideBag() {
    List<string> l = new List<string>();
    string k = Kept("ridebag");
    if (k != null) foreach (string x in k.Split(',')) if (Array.IndexOf(TRIPS, x) >= 0 && !l.Contains(x)) l.Add(x);
    return l;
  }
  List<string> NewBag() {
    List<string> l = new List<string>(TRIPS);
    for (int i = l.Count - 1; i > 0; i--) {
      int j = rnd.Next(i + 1);
      string t = l[i];
      l[i] = l[j];
      l[j] = t;
    }
    return l;
  }
  // the next one out of the bag that can do this way. The ones that can't stay in the bag for another day
  public string PickRide(Buddy b, Goal g, string not) {
    if (forceTrip != null && forceTrip != not) return CanRide(forceTrip, b, g) ? forceTrip : null;
    string last = Kept("ridelast");
    List<string> l = RideBag();
    foreach (string x in l) if (x != last && x != not && CanRide(x, b, g)) return x;
    if (l.Count <= 4) {
      foreach (string x in NewBag()) if (!l.Contains(x)) l.Add(x);
      SetKept("ridebag", string.Join(",", l.ToArray()));
      foreach (string x in l) if (x != last && x != not && CanRide(x, b, g)) return x;
    }
    return null;
  }
  public void RideBegins(Buddy b, string h, string from, string to) {
    List<string> l = RideBag();
    if (l.Count == 0) l = NewBag();
    l.Remove(h);
    SetKept("ridebag", l.Count == 0 ? null : string.Join(",", l.ToArray()));
    SetKept("ridelast", h);
    SetWhen("ride", tNow);
    rideDue = 0;
    if (bigDue > 0 && !BigOn) bigDue = Math.Max(bigDue, tNow + 75);
    Tell("ride", h + " " + from + ">" + to, b.who);
    if (DeckRides) Out.Enqueue("rode " + Buddy.DeckRide(h));
    Log("ride " + h + " " + from + " > " + to);
    if (LifeOn) Life.Bump("rides", 1);
  }
  public static bool Slow(string h) { return h == "hotair" || h == "soap"; }
  // room to get in here, room to land there, and the way between is something it can do
  public bool CanRide(string h, Buddy b, Goal g) {
    float u = b.u, s = b.s, room = b.SurfMax() - b.SurfMin(), dx = Math.Abs(g.x - b.X), up = b.Y - g.y;
    bool far = g.m.All != b.mon.All;
    float top = b.mon.scr.Top;
    float need = 0, wide = 12, head = 34;
    switch (h) {
      case "heli":
        need = 40;
        wide = 36;
        head = 46;
        break;
      case "hotair":
        need = 34;
        wide = 26;
        head = 100 * Vehicle.UK + 24;
        break;
      case "dart":
        need = 34;
        wide = 24;
        break;
      case "carpet":
        need = 44;
        wide = 36;
        break;
      case "soap":
        head = 48;
        break;
      case "pigeon":
        need = 34;
        wide = 26;
        head = 44;
        break;
      case "hopper":
        need = 28;
        wide = 20;
        break;
      case "mole":
        need = 40;
        break;
    }
    if (room < need * u || g.y < g.m.scr.Top + head * u || b.Y < top + head * u && h != "mole" && h != "hopper")
      return false;
    if (g.Win) {
      Plat p = FindPlat(g.h, g.x);
      float[] a = p == null ? null : SpanAt(p, g.x);
      if (a == null || a[1] - a[0] < wide * u) return false;
    }
    if (Slow(h) && (far || dx > 1000 * s || Math.Abs(up) > 900 * s)) return false;
    if (h == "mole")
      return b.surf == "ground" && !g.Win && (far ? EdgeWay(b, g.m) < 900 * s : dx > 240 * s && dx < 2200 * s);
    // those two take their time
    if ((h == "heli" || h == "pigeon" || h == "carpet") && (far ? EdgeWay(b, g.m) > 900 * s : dx > 1600 * s))
      return false;
    if (h == "hopper")
      return far ? b.surf == "ground" && !g.Win && EdgeWay(b, g.m) < 1000 * s : dx < 1900 * s && up < 1100 * s
          && (dx > 200 * s || Math.Abs(up) > 200 * s);
    return true;
  }
  public float EdgeWay(Buddy b, Mon m) {
    int d = SideTo(b.mon.All, m, b.X);
    return d > 0 ? b.mon.All.scr.Right - b.X : b.X - b.mon.All.scr.Left;
  }

  // ---------- where the owner is writing: nothing flies past there ----------
  public bool TypeZone(Mon m, out RectangleF r) {
    r = RectangleF.Empty;
    if (!Typing && tNow - lastKeyAt > 45) return false;
    PointF p = TypingSpot();
    if (!m.All.scr.Contains((int)p.X, (int)p.Y)) return false;
    float w = 46 * m.u;
    r = new RectangleF(p.X - w, p.Y - 30 * m.u, 2 * w, 48 * m.u);
    return true;
  }
  public bool InZone(Mon m, float x, float y) {
    RectangleF r;
    return TypeZone(m, out r) && r.Contains(x, y - 10 * m.u);
  }

  // ---------- ways up and down: how many of the last ones by ride, how many by rope ----------
  readonly List<string> ways = new List<string>();
  public void WayDone(string how) {
    ways.Add(how);
    if (ways.Count > 12) ways.RemoveAt(0);
    Tell("way", how, 0);
  }
  bool RopeSoon {
    get {
      if (ways.Count < 3) return true;
      for (int i = Math.Max(0, ways.Count - 5); i < ways.Count; i++) if (ways[i] == "rope") return true;
      return false;
    }
  }
  public bool RideOk(Buddy b) {
    return b.grown && b.OnSurf && !Hidden && !leaving && !b.scripted && !Box.On(b) && !Box.bar.open && !holdingCursor
        && !HandOn(b) && b.P.h1 == null && b.P.h0 == null && b.P.over == null;
  }
  // not one ride straight after the other: in between he walks and climbs
  bool Again { get { return forceTrip != null || tNow - When("ride") > 660; } }
  // nothing big within a minute, unless this way is a part of it
  bool Calm9(Buddy b) {
    if (forceTrip != null || BigOn && (b.Is("outing") || b.Is("tomain") || b.Is("window") || b.Is("bar")))
      return true;
    return !BigOn && tNow - quietAt > 62 && A.next == null && B.next == null && pairNext == null;
  }
  // up to this window by ride? null = on his own paws
  public string RideUp(Buddy b, Way w, out Goal g) {
    g = null;
    bool soon = w.how == "rope" && RopeSoon && tNow - When("ride") > 100;
    string no = RideUp1(b, w, soon, out g);
    if (g == null) {
      if (w.how == "rope") Tell("noride", no, b.who);
      return null;
    }
    return no;
  }
  // gives which one, or (g = null) why not
  string RideUp1(Buddy b, Way w, bool soon, out Goal g) {
    g = null;
    if (forcedWay != null) return "a scene wants this way";
    if (!RideOk(b)) return "busy";
    if (!Again && !soon) return "one just now";
    if (!Calm9(b)) return "something big";
    Plat p = FindPlat(w.h, float.IsNaN(w.x) ? b.X : w.x);
    if (p == null || p.spans.Count == 0) return "no edge";
    float rise = b.Y - p.w.r.Top;
    if (rise < (soon ? 150 : 380) * b.s) return "low";
    if (forceTrip == null && !soon && !Chance(0.52)) return "chance";
    float[] a = p.spans[0];
    float x = !float.IsNaN(w.x) ? w.x : w.side < 0 ? p.w.r.Left + 24 * b.u : w.side > 0 ? p.w.r.Right - 24 * b.u
        : b.X;
    foreach (float[] z in p.spans) if (x >= z[0] && x <= z[1]) a = z;
    float m = Math.Min(20 * b.u, (a[1] - a[0]) / 2 - 1);
    if (m < 5 * b.u) return "narrow";
    x = Cl(x, a[0] + m, a[1] - m);
    g = new Goal(this, p, x);
    if (InZone(b.mon, g.x, g.y)) {
      g = null;
      return "he writes there";
    }
    string h = PickRide(b, g, null);
    if (h == null) {
      g = null;
      return "none fits";
    }
    return h;
  }
  public string RideDown1(Buddy b, out Goal g) {
    g = null;
    if (!RideOk(b) || !Again || !Calm9(b) || b.surf != "win" || b.mon.ground - b.Y < 380 * b.s || forceTrip == null
        && !Chance(0.42))
      return null;
    float x = b.X;
    Spot f = SpotOf(b.who);
    Seat q = !f.win && MonOf(f) == b.mon.All ? Resolve(b, f) : null;
    if (q != null && q.win == IntPtr.Zero) x = q.x;
    if (Math.Abs(x - b.X) < 150 * b.s) x = b.X + (Chance(0.5) ? 1 : -1) * Rnd(200, 620) * b.s;
    g = FreeFloor(b, x);
    return g == null ? null : PickRide(b, g, null);
  }
  // a free place on the floor near there
  Goal FreeFloor(Buddy b, float x) {
    Mon m = b.mon.All;
    float lo = m.Min + 24 * b.u, hi = m.Max - 24 * b.u;
    for (int i = 0; i < 12; i++) {
      float z = Cl(x + (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * 26 * b.u, lo, hi);
      if (!InTheWay(m, z, m.ground) && !OnThing(b, m, IntPtr.Zero, m.ground, z) && !Crowded(b, z)
          && !InZone(m, z, m.ground))
        return new Goal(this, m, z);
    }
    return null;
  }
  public string RideFar(Buddy b, float x, out Goal g) {
    g = null;
    if (!RideOk(b) || !Again || !Calm9(b) || b.surf != "ground" || Math.Abs(x - b.X) < 900 * b.s || forceTrip == null
        && !Chance(0.5))
      return null;
    g = FreeFloor(b, x);
    return g == null || Math.Abs(g.x - x) > 60 * b.u ? null : PickRide(b, g, null);
  }
  public string RideAcross(Buddy b, Mon m, out Goal g) {
    g = null;
    if (!RideOk(b) || !Again || !Calm9(b) || forceTrip == null && !Chance(0.5)) return null;
    int d = SideTo(b.mon.All, m, b.X);
    Mon a = m.All;
    for (int i = 0; i < 8 && g == null; i++) {
      float w = Rnd(90, 700) * b.s, x = d > 0 ? a.Min + w : a.Max - w;
      if (!InTheWay(a, x, a.ground) && !InZone(a, x, a.ground)) g = new Goal(this, a, x);
    }
    return g == null ? null : PickRide(b, g, null);
  }

  // ---------- the owner has not seen one for a while ----------
  double rideDue, rideTwoAt;
  string rideTwo;
  public string RideTwo { get { return rideTwo != null && tNow - rideTwoAt < 40 ? rideTwo : null; } }
  // a race: where to, what the other one takes, how many have arrived
  public Goal raceTo;
  public double raceAt;
  public string raceWith;
  public int raceSide = 1, raceIn;
  void RideStep(double t) {
    // nobody there to see it
    if (When("ride") == 0 || When("ride") > t) SetWhen("ride", t - Rnd(0, 700));
    if (rideDue == 0) rideDue = When("ride") + Rnd(20, 25) * 60;
    if (t < rideDue) return;
    if (W.IdleSec() > 120) {
      rideDue = t + Rnd(20, 60);
      return;
    }
    if (Hidden || leaving || duo != null || BigOn || A.next != null || B.next != null || pairNext != null
        || talk != null || chat != null || asks > 0 && askAt > t - 60 || RingingTimer || holdingCursor || panelOpen
        || visitPending || Box.bar.open || AnswerNow())
      return;
    // the big ones wait a minute for him
    if (!Five(t) || Box.FirstTurn(t)) return;
    if (bigDue > 0) bigDue = Math.Max(bigDue, t + 75);
    List<Buddy> can = new List<Buddy>();
    foreach (Buddy b in new Buddy[] { A, B }) if (ReadyFor(b) && RideOk(b) && b.bub == null) can.Add(b);
    if (can.Count == 0) return;
    Buddy p = can.Count == 1 || When("ridden" + can[0].who) <= When("ridden" + can[1].who) ? can[0] : can[1], o =
        Other(p);
    SetWhen("ridden" + p.who, t);
    rideDue = t + 90;
    rideTwo = can.Count == 2 && Together && Math.Abs(A.X - B.X) < 1000 * s && !Typing && Chance(0.75) ? Chance(0.5)
        ? "hang" : "race" : null;
    Start2(p, o, t);
  }
  void Start2(Buddy p, Buddy o, double t) {
    rideTwoAt = t;
    raceTo = null;
    raceIn = 0;
    p.next = planned = "ride";
    plannedAt = t;
    if (rideTwo == "race") o.next = "ride";
    else if (rideTwo == "hang") o.next = "hangon";
    Log("next " + p.who + " ride" + (rideTwo == null ? "" : ", " + rideTwo));
  }
  public void DebugRide(string two) {
    rideTwo = two;
    Start2(A, B, tNow);
  }
  // films and tests: ride <which or any> <hang | race | win | bar | monitor | round | the x of a place on the floor>
  public void DebugTrip(string[] a) {
    forceTrip = a[1] == "any" ? null : a[1];
    string to = a.Length > 2 ? a[2] : "round";
    if (to == "hang" || to == "race") {
      DebugRide(to);
      return;
    }
    Goal g = null;
    float via = float.NaN;
    Mon m = A.mon.All;
    A.Abort();
    if (to == "win" || to == "bar") {
      foreach (Plat p in plats)
        if (p.w.bar == (to == "bar") && p.spans.Count > 0 && (A.surf != "win" || p.w.h != A.winH)
            && (g == null || p.w.r.Top < g.y))
          g = new Goal(this, p, (p.spans[0][0] + p.spans[0][1]) / 2);
    } else if (to == "monitor") {
      foreach (Mon o in mons)
        if (o.All != m)
          g = new Goal(this, o.All, SideTo(m, o.All, A.X) > 0 ? o.All.Min + 400 * s : o.All.Max - 400 * s);
    } else if (to == "round") {
      Plat on = A.surf == "win" ? FindPlat(A.winH, A.X) : null;
      g = on != null ? new Goal(this, on, A.X) : new Goal(this, m, A.X);
      via = Cl(A.X + (m.Max - A.X > A.X - m.Min ? 1 : -1) * 900 * s, m.Min + 40 * A.u, m.Max - 40 * A.u);
    } else g = new Goal(this, m, float.Parse(to, System.Globalization.CultureInfo.InvariantCulture));
    string h = forceTrip;
    if (g == null || h == null && (h = PickRide(A, g, null)) == null) {
      Log("no ride " + to);
      return;
    }
    if (!CanRide(h, A, g)) Log("ride " + h + " could not " + to);
    A.Do("ride", 1, A.Ride(h, g, via));
    forceTrip = null;
  }
  public void RideOver(Buddy b) {
    quietAt = tNow;
    bigDue = Math.Max(bigDue, tNow + 62);
  }
  // somewhere to go: a window, the message box, the other monitor, the far side of the floor. via = he only flies round and comes back to his seat
  public Goal RidePlan(Buddy b, bool two, out string h, out float via) {
    h = null;
    via = float.NaN;
    List<Goal> l = new List<Goal>();
    Mon m = b.mon.All;
    float u = b.u, s = b.s;
    Seat home = b.seat;
    if (!two && !Other(b).Out)
      foreach (Mon o in mons)
        if (o.All != m && !Filled(o)) {
          float w = Rnd(90, Math.Min(1100 * o.s, o.Max - o.Min - 90)), x = SideTo(m, o.All, b.X) > 0 ? o.Min + w
              : o.Max - w;
          if (!InTheWay(o, x, o.ground)) l.Add(new Goal(this, o.All, x));
        }
    if (C.climbWindows)
      foreach (Plat p in plats) {
        if (p.mon.All != m || b.surf == "win" && p.w.h == b.winH || p.w.bar && (AtWork || !C.chatBar)) continue;
        foreach (float[] a in p.spans) {
          if (a[1] - a[0] < 60 * u) continue;
          float x = Rnd(a[0] + 24 * u, a[1] - 24 * u);
          Goal g = new Goal(this, p, x);
          if (g.y < m.scr.Top + 46 * u || Math.Abs(g.x - b.X) + Math.Abs(g.y - b.Y) < 420 * s || InZone(m, g.x, g.y)
              || OnThing(b, m, p.w.h, g.y, g.x))
            continue;
          l.Add(g);
          break;
        }
      }
    if (!two || l.Count == 0)
      for (int i = 0; i < 6; i++) {
        Goal g = FreeFloor(b, Rnd(m.Min + 26 * u, m.Max - 26 * u));
        if (g != null && Math.Abs(g.x - b.X) > 700 * s) {
          l.Add(g);
          break;
        }
      }
    // a round trip
    if (!two && b.OnSurf && home != null && b.At(home) && Chance(0.45)) {
      float lo = m.Min + 40 * u, hi = m.Max - 40 * u, far = Rnd(650, 1300) * s;
      int d = hi - b.X > b.X - lo ? 1 : -1;
      Plat on = b.surf == "win" ? FindPlat(b.winH, b.X) : null;
      Goal g = on != null ? new Goal(this, on, b.X) : new Goal(this, m, b.X);
      List<string> bag = RideBag();
      if (bag.Count < 3) bag = NewBag();
      foreach (string x in bag)
        if (x != "mole" && x != "hopper" && !Slow(x) && x != Kept("ridelast")
            && (forceTrip == null || x == forceTrip) && CanRide(x, b, g)) {
          h = x;
          via = Cl(b.X + d * far * (x == "heli" || x == "pigeon" || x == "carpet" ? 0.62f : 1), lo, hi);
          return g;
        }
    }
    while (l.Count > 0) {
      int i = rnd.Next(l.Count);
      h = PickRide(b, l[i], null);
      if (h != null) return l[i];
      l.RemoveAt(i);
    }
    return null;
  }
  // the goal is gone while he is in the air: another window near him, else the floor
  public void LostGoal(Buddy b, Goal g) {
    Goal best = null;
    float bd = 620 * b.s;
    foreach (Plat p in plats) {
      if (p.mon.All != b.mon.All || p.w.bar || p.w.h == g.old) continue;
      foreach (float[] a in p.spans) {
        if (a[1] - a[0] < 44 * b.u) continue;
        float x = Cl(b.X, a[0] + 20 * b.u, a[1] - 20 * b.u), d = Math.Abs(x - b.X) + Math.Abs(p.w.r.Top - b.Y);
        if (p.w.r.Top < b.mon.scr.Top + 80 * b.u || d > bd || InZone(b.mon, x, p.w.r.Top)) continue;
        bd = d;
        best = new Goal(this, p, x);
      }
    }
    if (best == null) best = FreeFloor(b, b.X - b.dir * Rnd(60, 200) * b.s);
    if (best == null) best = new Goal(this, b.mon.All, Cl(b.X, b.mon.All.Min + 20 * b.u, b.mon.All.Max - 20 * b.u));
    g.Take(best);
    Tell("ridelost", g.Win ? "win" : "ground", b.who);
    Log("goal lost, now " + (g.Win ? "a window" : "the floor"));
  }
}

partial class Buddy {
  // ================= nobody has seen one for a while =================
  public IEnumerator RideAct() {
    string two = K.RideTwo, h = null;
    float via = float.NaN;
    if (Low3) yield return StandUp();
    Goal g = null;
    bool second = two == "race" && K.raceTo != null;
    if (second) {
      Goal r = K.raceTo;
      K.raceTo = null;
      Plat p = r.Win ? K.FindPlat(r.h, r.x) : null;
      float x = r.x + K.raceSide * 56 * u;
      if (p != null) g = new Goal(K, p, Cl(x, SurfEnd(r, -1) + 14 * u, SurfEnd(r, 1) - 14 * u));
      else if (!r.Win) g = new Goal(K, r.m, Cl(x, r.m.Min + 14 * u, r.m.Max - 14 * u));
      if (g != null) h = K.PickRide(this, g, K.raceWith);
    } else {
      g = K.RidePlan(this, two != null, out h, out via);
      if (g != null && h != null && two == "race") {
        K.raceTo = g;
        K.raceAt = Now;
        K.raceWith = h;
        K.raceSide = SurfEnd(g, 1) - g.x > g.x - SurfEnd(g, -1) ? 1 : -1;
      }
    }
    if (g == null || h == null) {
      yield return LookRound();
      yield break;
    }
    dir = (float.IsNaN(via) ? g.x : via) >= X ? 1 : -1;
    P.turn = 38;
    P.lx = dir;
    P.ly = g.y < Y - 60 * u ? -0.8f : -0.2f;
    yield return Rnd(0.4, 0.8);
    P.lx = P.ly = 0;
    if (two == "race" && !second) SayV("ride.race");
    else if (!second && Chance(0.4)) SayV("ride.go");
    yield return 0.3f;
    if (!OnSurf) yield break;
    bool up = g.Win && surf == "ground";
    yield return Ride(h, g, via);
    if (up) K.WayDone("ride");
    if (!OnSurf) yield break;
    if (two == "race") {
      K.raceIn++;
      if (K.raceIn == 1) {
        P.eyes = "happy";
        SayV("ride.won", 1);
        yield return Hops(2, 18);
      } else {
        P.eyes = "grumpy";
        yield return 0.5f;
        SayV("ride.second");
        yield return 1.0f;
      }
      P.eyes = null;
      if (!OnSurf) yield break;
    }
    // then back to the other one
    act.prio = 0;
    if (!float.IsNaN(via)) yield break;
    stayAt = null;
    stayUntil = Now + Rnd(45, 120);
  }
}
