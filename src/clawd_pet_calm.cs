// Clawd the desktop pet: the calm. Most of the time each of the two sits at his own favourite
// spot and lives quietly there. Big things (anything with a prop, a trip, a climb, a visitor, the two of them playing, dancing,
// coming and going) come about every five minutes, one at a time, one clock for both, counted from the END of the last one.
// Small things are free: talking, looking about, stretching, dozing, a few steps.
// Here: the clock, which big thing is next (each rests three hours, remembered on disk), the favourite spots and how they slowly
// change, and the hats. What he does in his seat is in clawd_pet_spot.cs, the talks are in clawd_pet_talks.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

// a favourite spot: so many millimetres from one side of a monitor's work area, or from one side of the top edge of a window
class Spot {
  public bool win;
  public string mon = "0,0", prog = "";
  public int side = 1;
  public float mm = 16;
  public double since;
  static CultureInfo Inv { get { return CultureInfo.InvariantCulture; } }
  public string Text() {
    return (win ? "win" : "edge") + "|" + mon + "|" + prog.Replace("|", "").Replace(";", "") + "|" +
        side.ToString(Inv) + "|" + mm.ToString("0.0", Inv) + "|" + since.ToString("0", Inv);
  }
  public static Spot Read(string t) {
    if (string.IsNullOrEmpty(t)) return null;
    string[] a = t.Split('|');
    Spot s = new Spot();
    double since;
    if (a.Length != 6 || !int.TryParse(a[3], NumberStyles.AllowLeadingSign, Inv, out s.side)
        || !float.TryParse(a[4], NumberStyles.Float, Inv, out s.mm)
        || !double.TryParse(a[5], NumberStyles.Float, Inv, out since))
      return null;
    s.win = a[0] == "win";
    s.mon = a[1];
    s.prog = a[2];
    s.side = s.side < 0 ? -1 : 1;
    s.since = since;
    return s;
  }
  public bool Like(Spot o, float within) {
    return win == o.win && mon == o.mon && prog == o.prog && side == o.side && Math.Abs(mm - o.mm) <= within;
  }
}
// where he sits now, or is going to sit. fav = that is his favourite spot
class Seat {
  public Mon mon;
  public float x;
  public IntPtr win;
  public Spot spot;
  public bool fav;
}
// for the tests: what happened when
class Told {
  public double t;
  public string kind, name;
  public int who;
}

partial class PetBrain {
  static HashSet<string> Names(string s) { return new HashSet<string>(s.Split(' ')); }

  // ---------- small notes that survive a restart (pet_life.json: "when" and "keep") ----------
  readonly Dictionary<string, double> when0 = new Dictionary<string, double>();
  readonly Dictionary<string, string> keep0 = new Dictionary<string, string>();
  public double When(string k) {
    double v;
    return (LifeOn ? Life.when : when0).TryGetValue(k, out v) ? v : 0;
  }
  public void SetWhen(string k, double t) {
    (LifeOn ? Life.when : when0)[k] = Math.Floor(t);
    if (LifeOn) Life.dirty = true;
  }
  public string Kept(string k) {
    string v;
    return (LifeOn ? Life.keep : keep0).TryGetValue(k, out v) ? v : null;
  }
  public void SetKept(string k, string v) {
    if (v == null) (LifeOn ? Life.keep : keep0).Remove(k);
    else (LifeOn ? Life.keep : keep0)[k] = v;
    if (LifeOn) Life.dirty = true;
  }

  public bool TellOn;
  public readonly List<Told> Tells = new List<Told>();
  public void Tell(string kind, string name, int who) {
    if (!TellOn) return;
    Told x = new Told();
    x.t = tNow;
    x.kind = kind;
    x.name = name;
    x.who = who;
    Tells.Add(x);
  }

  static readonly HashSet<string> SMALL =
      Names("movie moviefloat moviewait ride hangon made spot bartype makeroom stepaside hopoff house toyup toydown boxknock idle walk sit stretch yawn wave nap sleep wake watch sneeze hiccups grow rise talk chat getoff getdown hello noticed packup"),
      ANSWER = Names("boop petted superHappy grumpy startled held thrown falling alert nudge ring clock come comeout pop envy mumble mutter dizzy shake");
  double followDue, upNext2;
  double bigDue = -1, quietAt, plannedAt, pushTo;
  string bigName;
  readonly List<string> bigAll = new List<string>();
  bool answering;
  public int bigs;
  public string pairNext;
  public double BigDue { get { return bigDue; } }
  public bool BigOn { get { return bigName != null; } }
  // a big thing of theirs on the couch was not long ago
  double filmAt = -1e9;
  public bool AfterFilm { get { return tNow - filmAt < C.eventMinutes * 60; } }
  // movie night: never less than the full five minutes
  public bool BigRested(double t) { return t >= BigFree && (quietAt <= 0 || t - quietAt >= C.eventMinutes * 60); }
  // five minutes at the very least (clawd_pet_five.cs), eight at the most
  double Gap() { return C.eventMinutes * 60 * (1.01 + 0.6 * Math.Pow(rnd.NextDouble(), 1.5)); }
  // the big thing that is going on, or null
  public string BigNow() {
    if (Film.On) return Film.Big;
    if (duo != null) return duo == "hello" ? null : duo;
    if (visitPending) return "visit";
    foreach (Buddy b in new Buddy[] { A, B })
      if (b.act != null && b.act != b.reacts && !Minor(b.act.name)) return b.act.name;
    return null;
  }
  bool AnswerNow() {
    foreach (Buddy b in new Buddy[] { A, B })
      if (b.act != null && ANSWER.Contains(b.act.name) || b.Cutting
          && (b.cut.what == "boop" || b.cut.what == "petted"))
        return true;
    return false;
  }

  void CalmStep(double t, float dt) {
    // movie night: nothing else begins
    if (Film.Step(t, dt)) {
      WorkStep(t);
      UseStep(t);
      Box.Pause(dt);
      if (rideDue > 0) rideDue += dt;
      if (danceDue > 0) danceDue += dt;
      if (pixDue > 0) pixDue += dt;
      BigStep(t);
      cb = A;
      if (talk != null) TalkStep(t);
      cb = A;
      return;
    }
    // nobody is there (clawd_pet_gone.cs)
    if (Gone) {
      GoneStep(t, dt);
      WorkStep(t);
      UseStep(t);
      BigStep(t);
      cb = A;
      if (talk != null) TalkStep(t);
      cb = A;
      return;
    }
    // a game or a film (clawd_pet_full.cs)
    if (FullFront) {
      FullCalm(t, dt);
      return;
    }
    WorkStep(t);
    UseStep(t);
    PlaceStep(t);
    DanceStep(t);
    PixelStep(t);
    RideStep(t);
    FollowMove(t);
    DidStep(t);
    foreach (Buddy b in new Buddy[] { A, B })
      if (b.Out) {
        cb = b;
        HatStep(b, t);
        if (lone) LikeStep(b, dt);
      }
    cb = A;
    UpStep(t);
    BigStep(t);
    cb = A;
    TalkStep(t);
    cb = A;
    SmallTalk(t);
    cb = A;
    FarStep(t);
    cb = A;
  }
  public bool IsBig(string n) { return n != "" && n != "hello" && !SMALL.Contains(n) && !ANSWER.Contains(n); }
  public bool IsPair(string n) {
    More m = n.StartsWith("x.") ? MoreOf(n.Substring(2)) : null;
    return m != null ? m.Two : Array.IndexOf(PAIR, n) >= 0;
  }
  void BigStep(double t) {
    FiveStep(t);
    string n = BigNow();
    if (n == null && A.next == null && B.next == null && pairNext == null) StageOff();
    if (n != null) {
      if (bigName == null) {
        bigName = n;
        bigs++;
        bigAll.Clear();
        went5[1] = went5[2] = false;
        Tell("big", n, B.act != null && !Minor(B.act.name) && duo == null ? B.who : A.who);
      }
      if (!bigAll.Contains(n)) {
        bigAll.Add(n);
        SetWhen("act:" + n, t);
        if (RARE.Contains(n)) SetWhen("rare", t);
        if (bigAll.Count > 1) Tell("bigpart", n, 0);
      }
      quietAt = t;
      return;
    }
    if (bigName != null) {
      if (GoesOn(t) || t - quietAt < 1.2) return;
      Mark(t);
      foreach (string x in bigAll) SetWhen("act:" + x, t);
      Tell("bigend", bigName, 0);
      Log("big over " + bigName);
      if (bigName == "dance" || bigName == "dance2") Danced(t);
      if (bigName != "window" && bigName != "bar") upNext2 = 0;
      bool film = bigName.StartsWith("mv.") || bigName.StartsWith("movie");
      bigName = null;
      bigDue = t + Gap();
      if (film) {
        filmAt = t;
        bigDue = Math.Max(bigDue, t + C.eventMinutes * 60);
      }
      return;
    }
    // midnight on December 31, and two or three other evenings (clawd_pet_works.cs)
    if (bigDue < 0) bigDue = t + Gap();
    if (Gone || Film.On || AfterFilm) return;
    if (!FullFront && A.next == null && B.next == null && pairNext == null && WorksStep(t)) return;
    // the owner played with one of them: that was it for a while
    bool ans = AnswerNow();
    if (ans && !answering) pushTo = Rnd(120, 210);
    answering = ans;
    if (ans) bigDue = Math.Max(bigDue, t + pushTo);
    // the toy box is open: nothing big begins there (clawd_pet_toytop.cs)
    if (Box.bar.open) BoxWaits(t);
    // somebody is getting ready for it
    if (A.next != null || B.next != null || pairNext != null) {
      if (pairNext != null && A.standby && B.standby && Together) {
        string p = pairNext;
        pairNext = null;
        A.standby = B.standby = false;
        DuoNamed(p);
        return;
      }
      if (t - plannedAt > 25) {
        Log("came to nothing");
        A.next = B.next = pairNext = null;
        bigDue = t + Rnd(30, 60);
      }
      return;
    }
    if (talk != null || chat != null || asks > 0 && askAt > t - 60 || RingingTimer || holdingCursor || panelOpen)
      return;
    // five minutes since the last one, whatever else has been said about it
    if (!Five(t) || Box.FirstTurn(t)) return;
    if (FullFront) {
      if (t >= bigDue) ChooseCalm(t);
      return;
    }
    if (BedTime(t)) {
      GoingHome();
      return;
    }
    if (upNext2 > t && !BigOn && quietAt > 0 && bigDue > t + 60) {
      upNext2 = 0;
      bigDue = Math.Max(t + Rnd(20, 50), Math.Min(t, When("ride")) + 75);
    }
    if (t < bigDue || Film.Waits) return;
    if (!Choose(t)) bigDue = t + Rnd(35, 75);
  }

  // ================= which one is next =================
  // does not disturb: sits or lies there, fine while the owner is working. Needs the floor under his feet. Only makes sense right now.
  static readonly HashSet<string> CALMACT =
      Names("bar cocoa cookie book scope laptop remember song letter icecream globe map popcorn apple lantern read meditate snowflake phone"),
      FLOOR = Names("skate football balloon bughunt edgepeek peekdeck snowman gift window hometime sweep water build invite tomain company bar outing plane cartwheel ducks snail arrow fallstar santa ufo xtree papersnow eve giftme"),
      MOMENT1 = Names("bar dance laptop read pounce grab leanon cheer rain cold hot gift dance2 water build window santa eve giftme"),
      SEATED = Names("movie noticed spot bartype sleep nap wake talk boop petted cocoa cookie bubbles book scope laptop remember song letter icecream globe map popcorn phone apple drum lantern meditate");
  // quiet: may go on during a film
  public static bool KeepsSeat(string act) { return SEATED.Contains(act); }
  public static bool Quiet(string act) { return CALMACT.Contains(act); }
  static readonly string[] SOLO =
      "bar cocoa cookie book bubbles juggle yoyo meditate flip cartwheel photo scope skate football plane balloon bughunt find remember edgepeek peekdeck snowflake snowman gift rain cold hot dance laptop read pounce grab leanon cheer window sweep hometime water build invite song letter icecream globe map popcorn phone apple drum lantern ufo ducks snail arrow fallstar santa xtree papersnow eve giftme".Split(' '),
      PAIR = "hug highfive dance2 snowfight race leapfrog piggyback tug pass hide gift2 carol".Split(' ');
  double RestFor { get { return 3 * 3600 * Math.Max(0.1, Math.Min(1, C.eventMinutes / 5)); } }
  public bool Rested(string n) { return tNow - When("act:" + n) >= RestFor; }
  // the owner is busy at the keyboard: something quiet, if anything
  bool AtWork { get { return Typing || W.IdleSec() < 4 && tNow - lastKeyAt < 20; } }
  bool ReadyFor(Buddy b) {
    return b.Out && b.grown && b.OnSurf && b.act != null && b.act.prio == 0 && !b.Is("house") && !b.Cutting
        && !b.Asleep && !b.scripted && !b.Moving && !Box.OpenOn(b.mon);
  }
  bool ClearSky { get { return !WeatherFresh || wx == "clear"; } }

  // how well it fits right now, for this one. 0 = not at all
  double Fits(Buddy b, string n) {
    StageOn(b, n);
    bool win = b.surf == "win", low = b.Low;
    double idle = W.IdleSec(), joy = LifeOn ? Life.joy : 0.4, en = LifeOn ? Life.energy : 0.8, bold = LifeOn
        ? Life.bold : 0.4;
    float u = b.u, s = b.s;
    cb = b;
    if (win && FLOOR.Contains(n) && b.seat != null && b.seat.fav && tNow - perchedAt < 900) return 0;
    switch (n) {
      case "cocoa":
        return Winter ? 1.4 : WeatherFresh && temp > 80 ? 0.2 : 0.9;
      case "book":
      case "letter":
        return Night ? 1.4 : 1;
      case "flip":
      case "cartwheel":
        return en < 0.35 ? 0.3 : 0.6 + 0.5 * Math.Max(0, joy);
      case "yoyo":
      case "juggle":
      case "bubbles":
      case "drum":
        return Late ? 0.3 : 1;
      case "photo":
        return idle < 60 ? 0.8 : 0;
      case "scope":
        return Night && ClearSky && !(WeatherFresh && (wx == "rain" || wx == "storm" || wx == "snow" || wx == "fog"
            || wx == "cloud")) ? 2 : 0;
      case "lantern":
        return Night ? 2 : 0;
      case "remember":
        return LifeOn && Life.Day > 1 ? 1.2 : 0;
      case "edgepeek":
        return b.mon == H && !BarBehind(H, X0) ? 0.8 : 0;
      case "peekdeck":
        return b.mon == H && !Other(b).Out && !BarBehind(H, X0) ? 0.8 : 0;
      case "snowflake":
        return WeatherFresh && wx == "snow" || Festive ? 1 : 0;
      case "snowman":
        return WeatherFresh && wx == "snow" ? 2 : Xmas ? 1.5 : Festive ? 0.5 : 0;
      case "gift":
        return Xmas ? 3 : 0;
      case "rain":
        return WeatherFresh && (wx == "rain" || wx == "storm") ? 1.5 : 0;
      case "cold":
        return WeatherFresh && !double.IsNaN(temp) && temp < 45 ? 0.9 : 0;
      case "hot":
        return WeatherFresh && !double.IsNaN(temp) && temp >= 92 ? 1 : 0;
      case "dance":
        return 0;
      case "laptop":
        return working > 0 ? 1.2 : 0;
      case "cheer":
        return doneSeen > 0 && tNow - doneSeen < 240 ? 2.5 : 0;
      case "read":
        {
          if (!Steady || !C.readTyping) return 0;
          PointF p = TypingSpot();
          return b.mon.scr.Contains((int)p.X, (int)p.Y) ? 3 : 0;
        }
      case "pounce":
        return C.chaseCursor && !AtWork && !W.Buttons() && tNow - curStillSince > 0.7 && idle < 40
            && Reach(b, cur, 620 * s, 180 * s) && Math.Abs(cur.X - b.X) > 40 * s ? 2.5 : 0;
      case "grab":
        return GrabTime && Reach(b, cur, 620 * s, 170 * s) ? 6 : 0;
      case "leanon":
        return tNow - curStillSince > 3 && idle < 60 && Reach(b, cur, 420 * s, 14 * u) && cur.Y > b.Y - 13 * u ? 2.5
            : 0;
      case "window":
        {
          if (win || !C.climbWindows || tNow - When("ups") < Math.Min(1, C.eventMinutes / 5) * 3600
              || UpFor(b) == null)
            return 0;
          Spot f = SpotOf(b.who);
          return f.win && MonOf(f) == b.mon && Resolve(b, f) != null ? lone ? 5 : 0 : 1.6 + bold;
        }
      // the message box of the Claude app: more often while the owner works in there, at most about once in 40 minutes
      case "bar":
        {
          if (win || !C.chatBar || !BarUp(b) || tNow - When("bars") < Math.Min(1, C.eventMinutes / 5) * (ClaudeFront
              ? 3300 : 6600))
            return 0;
          Spot f = SpotOf(b.who);
          return f.prog == BARPROG && MonOf(f) == b.mon ? lone ? 5 : 0 : ClaudeFront ? 2.2 : 1;
        }
      case "sweep":
        return HomeOn && homeUp && b == A ? 0.8 : 0;
      case "hometime":
        return HomeOn && homeUp && b.mon == H ? 1 : 0;
      case "water":
        return HomeOn && homeUp && PlantThirsty() && b == A ? 3 : 0;
      case "build":
        return HomeOn && homeUp && homeLevel < HomeDue() && idle < 120 && b == A ? 3 : 0;
      case "invite":
        return C.visits && !Hushed && b == A && !B.Out && b.mon == H && !visitPending && idle < 90
            && tNow - appearAt > 400 && visitAsked < tNow - 1500 ? (Xmas ? 1.8 : 1.1) : 0;
      case "santa":
        return W.Local.Month == 12 && W.Local.Day == 24 && Hour >= 18 && idle < 60 && !AtWork
            && tNow - When("act:santa") > 40 * 3600 ? 30 : 0;
      case "ufo":
      case "ducks":
      case "snail":
      case "arrow":
      case "fallstar":
        return !rareNow || tNow - When("rare") < 20 * 3600 || InFront(A) || idle > 60 || AtWork || n == "fallstar"
            && !(Night && ClearSky) ? 0 : 6;
      // clawd_pet_xmas.cs
      case "xtree":
      case "papersnow":
      case "eve":
      case "giftme":
        return XmasFits(b, n);
      default:
        return n.StartsWith("x.") ? MoreFits(b, n) : 1;
    }
  }
  double FitsTwo(string n) {
    switch (n) {
      case "dance2":
        return 0;
      case "snowfight":
        return Winter ? 1.2 : 0;
      case "gift2":
        return Festive ? 1 : 0;
      case "carol":
        return XmasDays(20, 26) ? 1.6 : 0;
      case "hide":
        return HomeOn && homeUp ? 1 : 0;
      default:
        return 1;
    }
  }
  class Big {
    public string n;
    public double w, last;
    public Buddy b;
  }
  // The next big thing. First what only makes sense now, then whatever has rested longest, a little shuffled.
  // about one of them on most days, at some time of the day
  static readonly HashSet<string> RARE = Names("ufo ducks snail arrow fallstar");
  bool rareNow;
  bool Choose(double t) {
    rareNow = Chance(0.035);
    if (A.Out && B.Out && t > visitUntil && ReadyFor(B) && !AtWork) {
      visitUntil = 1e17;
      SendHome();
      return true;
    }
    if (HomeMaybe()) return true;
    List<Buddy> can = new List<Buddy>();
    foreach (Buddy b in new Buddy[] { A, B }) if (ReadyFor(b)) can.Add(b);
    if (can.Count == 0) return false;
    bool two = can.Count == 2 && Together && A.surf == "ground" && B.surf == "ground", work = AtWork;
    if (work && Chance(0.35)) return false;
    // on the wrong screen: the way home is a trip of its own
    // the second one follows, nothing comes in between
    foreach (Buddy b in can)
      if (Astray(b, t) && !work) {
        Plan(b, "tomain", t);
        return true;
      }
    if (followDue > t && !work && (A.Out && Astray(A, t) || B.Out && Astray(B, t))) return false;
    Buddy up = WantsUp(can, t, work);
    if (up != null) {
      SetWhen("upfor" + up.who, t);
      Plan(up, SpotOf(1).prog == BARPROG ? "bar" : "window", t);
      Buddy o2 = Other(up);
      if (can.Contains(o2) && o2.surf == "ground" && o2.mon == up.mon) upNext2 = t + 400;
      return true;
    }
    if (DanceNow(can, t, work)) return true;
    if (PixelNow(can, t, work)) return true;
    Buddy w2 = work ? null : WantsOut(can, t);
    if (w2 != null) {
      Plan(w2, "outing", t);
      return true;
    }
    if (!work)
      foreach (Buddy b in can)
        if (b.outUntil > t + 150 && b.surf == "ground" && Chance(0.3)) {
          Plan(b, "roam", t);
          return true;
        }
    Buddy w0 = work ? null : WantsCompany(can);
    if (w0 != null) {
      Plan(w0, "company", t);
      return true;
    }
    Buddy w1 = work ? null : Box.Wants(can);
    if (w1 != null) {
      Plan(w1, "toy", t);
      return true;
    }
    if (fromDeck.Count > 0 && ReadyFor(A) && !work) {
      Plan(A, "fromdeck", t);
      return true;
    }
    List<Big> l = new List<Big>(), now = new List<Big>();
    if (two && !work) StageTwo();
    if (two && !work && Chance(0.5))
      foreach (string n in PAIR)
        if (Rested(n)) {
          double w = FitsTwo(n) * Wide(null, n);
          if (w > 0) (MOMENT1.Contains(n) ? now : l).Add(Put(n, w, null));
        }
    bool pairs = l.Count + now.Count > 0;
    if (pairs) MoreAdd(l, null);
    else StageOff();
    if (!pairs)
      foreach (Buddy b in can)
        foreach (string n in SOLO) {
          if (!Rested(n) && n != "window" && n != "bar" || work && !CALMACT.Contains(n) || b.surf == "win"
              && Chance(0.3) && FLOOR.Contains(n))
            continue;
          double w = Fits(b, n) * Wide(b, n) * Box.gal.Rarely(n);
          if (w > 0) (MOMENT1.Contains(n) ? now : l).Add(Put(n, w, b));
        }
    cb = A;
    if (!pairs && !work) MoreAdd(l, can);
    List<Big> from = now.Count > 0 && (l.Count == 0 || Chance(0.45)) ? now : l;
    if (from.Count == 0) return false;
    if (from == l) {
      from.Sort(delegate(Big x, Big y) { return x.last.CompareTo(y.last); });
      int m = Math.Min(from.Count, Math.Max(5, from.Count * 2 / 5));
      from = from.GetRange(0, m);
    }
    double sum = 0;
    foreach (Big x in from) sum += x.w;
    double r = rnd.NextDouble() * sum;
    Big pick = from[0];
    foreach (Big x in from) {
      r -= x.w;
      if (r <= 0) {
        pick = x;
        break;
      }
    }
    StageOff();
    if (pick.b == null) {
      StageTwo();
      pairNext = planned = pick.n;
      plannedAt = t;
      Log("next two " + pick.n);
      return true;
    }
    // both could do it: the one who did nothing for longer
    Buddy o = Other(pick.b);
    if (can.Contains(o) && When("big" + o.who) < When("big" + pick.b.who) && Chance(0.75) && Fits(o, pick.n) > 0)
      pick.b = o;
    Plan(pick.b, pick.n, t);
    return true;
  }
  Big Put(string n, double w, Buddy b) {
    Big x = new Big();
    x.n = n;
    x.w = w;
    x.b = b;
    x.last = When("act:" + n);
    return x;
  }
  void Plan(Buddy b, string n, double t) {
    StageOff();
    StageOn(b, n);
    b.next = planned = n;
    plannedAt = t;
    SetWhen("big" + b.who, t);
    Log("next " + b.who + " " + n);
  }
  // up to a window: every way rests three hours too, and all of them together happen at most about once an hour
  public Way UpFor(Buddy b) {
    if (!C.climbWindows || b.surf != "ground") return null;
    cb = b;
    Way best = null;
    Spot f = SpotOf(b.who);
    IntPtr fav = IntPtr.Zero;
    float fx = float.NaN;
    if (f.win && MonOf(f) == b.mon) {
      Seat q = Resolve(b, f);
      if (q != null) {
        fav = q.win;
        fx = q.x;
        float hx;
        if (Home(fav, b, out hx)) fx = hx;
      }
    }
    for (int i = 0; i < 6 && best == null; i++) {
      Way w = WayUp(b, i < 3 ? fav : IntPtr.Zero, i < 3 ? fx : float.NaN);
      if (w != null && (fav != IntPtr.Zero && w.h == fav || Rested("way:" + w.how))) best = w;
    }
    return best;
  }

  // the owner has gone to bed: so do they, also when they are asleep in their corners
  bool BedTime(double t) {
    return v2 && !Self && !leaving && W.IdleSec() > 1500 && (Hour >= 23 || Hour < 7) && asks == 0 && !visitPending
        && (A.act == null || A.act.prio < 2) && A.OnSurf && t > homeNo;
  }

  // ================= the favourite spots =================
  static CultureInfo Inv0 { get { return CultureInfo.InvariantCulture; } }
  public string MonKey(Mon m) {
    return (m.scr.Left - H.scr.Left).ToString(Inv0) + "," + (m.scr.Top - H.scr.Top).ToString(Inv0);
  }
  public Mon MonOf(Spot p) {
    foreach (Mon m in mons) if (MonKey(m) == p.mon) return m;
    return H;
  }
  readonly Spot[] spots = new Spot[3];
  public Spot SpotOf(int who) {
    // the first day: 1 in the right corner, 2 cosy next to the taskbar
    if (spots[who] == null) {
      spots[who] = Spot.Read(Kept("spot" + who));
      if (spots[who] == null) {
        Spot s = new Spot();
        s.side = who == 1 ? 1 : -1;
        s.mm = who == 1 ? 17 : 12;
        s.since = tNow;
        spots[who] = s;
        SetKept("spot" + who, s.Text());
      }
    }
    return spots[who];
  }
  // for the times when the owner works over there
  public void NewSpot(int who, Spot s, string why) {
    if (why == "test") lone = true;
    s.since = tNow;
    if (s.mon != MonKey(UseMon)) {
      SetKept("spot" + who + "@" + s.mon, s.Text());
      SetKept("sat" + who, null);
      SetKept("drops" + who, null);
      Log("place of " + who + " for that monitor " + s.Text());
      return;
    }
    spots[who] = s;
    SetKept("spot" + who, s.Text());
    SetKept("sat" + who, null);
    SetKept("drops" + who, null);
    Tell("spot", why + " " + s.Text(), who);
    Log("new spot for " + who + " (" + why + ") " + s.Text());
    if (LifeOn) Life.Bump("spots", 1);
  }
  // the message box counts as a window of its own
  const string BARPROG = "#bar";
  string ProgOf(IntPtr h) { return BarEye.IsBar(h) ? BARPROG : W.Program(h); }
  // where that is on the screen right now, or null when it is not there (the window is closed, covered, too high)
  Seat Resolve(Buddy b, Spot p) {
    Mon m = MonOf(p);
    Seat r = new Seat();
    r.mon = m;
    r.spot = p;
    float px = p.mm / m.mm;
    if (!p.win) {
      r.x = Cl(p.side < 0 ? m.work.Left + px : m.work.Right - px, m.Min, m.Max);
      return r;
    }
    foreach (Plat q in plats) {
      if (q.mon != m || ProgOf(q.w.h) != p.prog) continue;
      float x = p.side < 0 ? q.w.r.Left + px : q.w.r.Right - px, bd = 45 / m.mm;
      bool ok = false;
      foreach (float[] a in q.spans) {
        float c = Cl(x, a[0], a[1]);
        if (Math.Abs(c - x) < bd) {
          bd = Math.Abs(c - x);
          r.x = c;
          ok = true;
        }
      }
      if (ok) {
        r.win = q.w.h;
        return r;
      }
    }
    return null;
  }
  // the place he sits at now, as a spot
  Spot Here(Buddy b) {
    Spot s = new Spot();
    Mon m = b.mon;
    s.mon = MonKey(m);
    s.win = b.Perch != IntPtr.Zero;
    RectangleF q = b.PerchR;
    float l = s.win ? q.Left : m.work.Left, r = s.win ? q.Right : m.work.Right;
    s.side = b.X - l < r - b.X ? -1 : 1;
    s.mm = (float)Math.Round((s.side < 0 ? b.X - l : r - b.X) * m.mm);
    if (s.win) s.prog = ProgOf(b.Perch);
    s.since = tNow;
    return s;
  }

  // where the owner is working right now: the line he types in, and where he clicks
  class WorkPoint {
    public float x, y;
    public double t;
    public int w;
  }
  readonly List<WorkPoint> workAt = new List<WorkPoint>();
  double workSample;
  readonly Dictionary<string, double> blocked = new Dictionary<string, double>();
  void WorkStep(double t) {
    if (clickEdge && !OverPet(A, cur, 6) && !OverPet(B, cur, 6) && !(Box.bar.open && Box.bar.Panel.Contains(cur))) {
      WorkPoint p = new WorkPoint();
      p.x = cur.X;
      p.y = cur.Y;
      p.t = t;
      p.w = 1;
      workAt.Add(p);
    }
    if (t - workSample > 2) {
      workSample = t;
      if (Typing && t - caretGoodAt < 2) {
        WorkPoint p = new WorkPoint();
        p.x = caret.X;
        p.y = caret.Y;
        p.t = t;
        p.w = 1;
        workAt.Add(p);
      }
      workAt.RemoveAll(delegate(WorkPoint p) { return t - p.t > 90; });
    }
  }
  bool InTheWay(Mon m, float x, float y) {
    // on the floor in front of the box the owner is writing in: he keeps away from there for a while
    if (BarTyping && y > m.ground - 2 && BarBehind(m, x)) {
      blocked[(int)(x / 40) + "/" + (int)(y / 40)] = tNow + 400;
      return true;
    }
    string k = (int)(x / 40) + "/" + (int)(y / 40);
    double v;
    if (blocked.TryGetValue(k, out v) && tNow < v) return true;
    int n = 0;
    foreach (WorkPoint p in workAt)
      if (Math.Abs(p.x - x) < 34 * m.u && p.y > y - 26 * m.u && p.y < y + 6 * m.u) n += p.w;
    if (n < 3) return false;
    blocked[k] = tNow + 600;
    return true;
  }
  // Where he should be now: his favourite spot, or a second choice on the same screen while that one is gone or in the owner's way.
  // (While the toy box is open the floor under it is its upper edge, and his place may be up there: clawd_pet_toytop.cs)
  public Seat SeatFor(Buddy b) { return Space(b, Box.FitSeat(b, SeatFor0(b))); }
  Seat SeatFor0(Buddy b) {
    cb = b;
    double t = tNow;
    Seat now = b.seat;
    if (t < b.stayUntil && b.OnSurf) {
      if (b.stayAt == null || b.stayAt.mon != b.mon || b.stayAt.win != b.Perch) {
        b.stayAt = new Seat();
        b.stayAt.mon = b.mon;
        b.stayAt.x = Cl(b.X, b.SurfMin(), b.SurfMax());
        b.stayAt.win = b.Perch;
        b.stayAt.spot = Here(b);
      }
      b.stayAt.x = Aside(b, Cl(b.stayAt.x, b.SurfMin(), b.SurfMax()));
      if (OnThing(b, b.mon, b.Perch, b.Y, b.stayAt.x)) {
        Buddy z = Other(b);
        float n = Near(b, b.mon.All, b.Perch, b.stayAt.x, PlaceOf(z, b.mon, b.Perch), 0.9f * Beside(b.mon, OnBar(b)));
        if (!float.IsNaN(n)) b.stayAt.x = n;
      }
      if (OnBar(b) || !InTheWay(b.mon, b.stayAt.x, b.Y)) {
        b.Claim(b.stayAt.x, b.stayAt.win);
        return b.stayAt;
      }
      b.stayUntil = 0;
    }
    b.stayAt = null;
    if (FullOn(b.mon)) return FullSeat(b);
    if (!lone) return Shared(b);
    Spot f = SpotOf(b.who);
    Seat q = Resolve(b, f);
    bool up = q != null && q.win != IntPtr.Zero;
    if (q != null && q.mon == b.mon && b.OnSurf && b.Perch == q.win
        && (OnBar(b) || !InTheWay(q.mon, q.x, up ? b.Y : q.mon.ground))) {
      q.x = Aside(b, q.x);
      b.Claim(q.x, q.win);
      q.fav = true;
      if (b.favGone > 0) b.favBack = t - b.favGone;
      b.favGone = 0;
      b.whyGone = null;
      return q;
    }
    if (b.favGone == 0) b.favGone = t;
    if (b.Perch != IntPtr.Zero) {
      if (now != null && now.win == b.Perch && t - perchedAt < 240) return now;
      return null;
    }
    // the second choice stays where it is for a while, so that he does not wander from one to the other
    if (now != null && !now.fav && now.mon == b.mon && now.win == IntPtr.Zero && b.OnSurf
        && !InTheWay(now.mon, now.x, now.mon.ground) && !Crowded(b, now.x)) {
      b.Claim(now.x, now.win);
      return now;
    }
    int side = f.win ? f.side : f.side;
    for (int i = 0; i < 12; i++) {
      int sd = i % 2 == 0 ? side : -side;
      Seat r = new Seat();
      r.mon = b.mon;
      r.spot = new Spot();
      r.spot.side = sd;
      r.spot.mon = MonKey(b.mon);
      r.spot.mm = 15 + 42 * (i / 2) + 5 * b.who;
      r.x = Cl(sd < 0 ? b.mon.work.Left + r.spot.mm / b.mon.mm : b.mon.work.Right - r.spot.mm / b.mon.mm,
          b.mon.All.Min, b.mon.All.Max);
      if (!InTheWay(b.mon, r.x, b.mon.ground) && !Crowded(b, r.x)) {
        b.whyGone = f.win && q == null ? "spot.gone" : q != null && q.mon == b.mon && q.win == IntPtr.Zero
            ? "spot.busy" : null;
        b.Claim(r.x, r.win);
        return r;
      }
    }
    return null;
  }
  // Where the other one sits on this window (or on the floor), or where he is going to sit: they choose in the same moment, and without this both
  // choose the same place. NaN = he is somewhere else
  public float PlaceOf(Buddy o, Mon m, IntPtr on) {
    if (!o.Out || o.mon != m) return float.NaN;
    bool there = o.OnSurf && o.Perch == on;
    if (!float.IsNaN(o.claim) && o.claimWin == on && (there && (o.Is("spot") || o.Is("bartype") || o.Is("makeroom"))
        || o.Is("bar")))
      return there ? Cl(o.claim, o.SurfMin(), o.SurfMax()) : o.claim;
    return !there ? float.NaN : float.IsNaN(o.goalX) ? o.X : o.goalX;
  }
  // the owner put him down right on the other one, or both like the same place best: next to him and not inside him
  // (on the chat box shoulder to shoulder)
  public float Aside(Buddy b, float x) {
    float at = PlaceOf(Other(b), b.mon, b.Perch), near = (OnBar(b) ? 16 : 22) * b.u, step =
        (OnBar(b) ? 17 : 24) * b.u;
    if (float.IsNaN(at) || Math.Abs(at - x) >= near) return x;
    int d = x < at ? -1 : 1;
    float lo = b.FloorMin, hi = b.FloorMax, to = at + d * step;
    if (to < lo || to > hi) to = at - d * step;
    return Cl(to, lo, hi);
  }
  // the other one has come to a stand right in him, for more than two seconds, and there is a better place: he moves over
  public bool Tight(Buddy b) {
    if (Elsewhere(b)) return true;
    Buddy o = Other(b);
    if (duo != null || talk != null || chat != null || !o.Out || o.mon != b.mon || o.surf != b.surf
        || o.winH != b.winH || o.Moving || !float.IsNaN(o.goalX) || Math.Abs(o.X - b.X) > 12 * b.u) {
      b.tightAt = 0;
      return false;
    }
    if (b.tightAt == 0) b.tightAt = tNow;
    return tNow - b.tightAt > 2 && Math.Abs(Aside(b, b.X) - b.X) > 5 * b.u;
  }
  // too close to where the other one sits, or likes to sit
  bool Crowded(Buddy b, float x) {
    Buddy o = Other(b);
    if (o.Out && o.mon == b.mon && o.OnSurf && o.Perch == IntPtr.Zero && Math.Abs(o.X - x) < (lone ? 46 : 22) * b.u)
      return true;
    if (!lone) return false;
    Spot f = SpotOf(o.who);
    return o.Out && !f.win && MonOf(f) == b.mon && Math.Abs((f.side < 0 ? b.mon.work.Left + f.mm / b.mon.mm
        : b.mon.work.Right - f.mm / b.mon.mm) - x) < 46 * b.u;
  }
  public bool OwnSpot(Buddy b) { return b.seat != null && b.seat.fav && b.At(b.seat) && b.Low3; }

  // the owner put him down gently: that is a wish. He stays a while, and if it happens again and again the place becomes his spot
  public void PutDown(Buddy b, float speed) {
    if (!b.OnSurf) return;
    if (b.OnEdge) {
      b.stayAt = null;
      b.stayUntil = Math.Max(b.stayUntil, tNow + 240);
      return;
    }
    if (Box.On(b)) {
      b.stayUntil = tNow + Rnd(240, 540);
      b.stayAt = null;
      b.stayTop = true;
      return;
    }
    bool soft = speed < 520 * b.s;
    b.stayUntil = tNow + (soft ? (OnBar(b) ? Rnd(1500, 2700) : Rnd(240, 540)) : Rnd(40, 120));
    b.stayAt = null;
    if (!soft) return;
    Spot h = Here(b);
    List<string> l = new List<string>((Kept("drops" + b.who) ?? "").Split(';'));
    l.RemoveAll(delegate(string x) { return x == ""; });
    l.Add(h.Text());
    while (l.Count > 6) l.RemoveAt(0);
    SetKept("drops" + b.who, string.Join(";", l.ToArray()));
    if (h.Like(SpotOf(b.who), 25)) return;
    int n = 0;
    float sum = 0;
    foreach (string x in l) {
      Spot o = Spot.Read(x);
      if (o != null && o.Like(h, 25)) {
        n++;
        sum += o.mm;
      }
    }
    if (n < 3) return;
    h.mm = sum / n;
    if (lone) NewSpot(b.who, h, "drops");
    else NewPlace(b.who, h, "drops", PairSide);
    if (b.mon == UseMon) {
      b.stayUntil = 0;
      b.newSpot = true;
    }
  }
  // a place that is not his spot, and he likes sitting there: after 25 minutes in all, and not before the old spot had three days
  void LikeStep(Buddy b, float dt) {
    if (tNow < b.outUntil) return;
    if (!b.Low3 || !b.OnSurf || b.Moving || b.act == null || Box.On(b)
        || !(b.act.name == "window" && b.surf == "win" || b.act.name == "spot" && b.seat != null && !b.seat.fav
        && b.At(b.seat)))
      return;
    b.satHere += dt;
    if (b.satHere < 30) return;
    double min = b.satHere / 60;
    b.satHere = 0;
    Spot h = Here(b);
    if (h.Like(SpotOf(b.who), 25)) return;
    List<string> l = new List<string>((Kept("sat" + b.who) ?? "").Split(';'));
    l.RemoveAll(delegate(string x) { return x == ""; });
    double all = min;
    for (int i = 0; i < l.Count; i++) {
      int c = l[i].LastIndexOf('=');
      Spot o = c < 0 ? null : Spot.Read(l[i].Substring(0, c));
      double v;
      if (o == null || !double.TryParse(l[i].Substring(c + 1), NumberStyles.Float, Inv0, out v)) {
        l.RemoveAt(i--);
        continue;
      }
      if (!o.Like(h, 25)) continue;
      all += v;
      h = o;
      l.RemoveAt(i--);
    }
    // the tall one is curious: the first window he likes becomes his quickly
    l.Add(h.Text() + "=" + all.ToString("0.0", Inv0));
    while (l.Count > 8) l.RemoveAt(0);
    SetKept("sat" + b.who, string.Join(";", l.ToArray()));
    Spot old = SpotOf(b.who);
    bool first = b.who == 1 && h.win && !old.win;
    if (all < (first ? 6 : 25) || tNow - old.since < (first ? 0.3 : 3) * 86400) return;
    NewSpot(b.who, h, "liked");
    b.newSpot = b.mon == UseMon;
  }

  // ================= hats =================
  // His own hat: he puts it on, wears it half an hour to an hour and a half (some days all day), and then goes without for a while.
  static readonly string[] HATS = { "beanie", "earmuffs", "flower", "bow", "party", "tophat", "explorer", "chef",
      "crown", "santa", "beret", "straw", "cowboy", "detective", "propeller", "bandana", "grad", "sprout", "pirate",
      "viking", "wizard", "birthday" };
  double HatFits(string h) {
    int m = W.Local.Month;
    switch (h) {
      case "beanie":
      case "earmuffs":
        return Winter ? 3 : 0;
      case "santa":
        return m == 12 && W.Local.Day < 27 ? 3 : 0;
      case "straw":
        return m >= 5 && m <= 9 ? 2 : 0;
      case "flower":
      case "sprout":
        return m >= 3 && m <= 9 ? 2 : 0.4;
      case "crown":
      case "birthday":
      case "party":
        return 0.4;
      default:
        return 1;
    }
  }
  // the hat he had before the restart, else the one he comes up with from the place below the screen
  public void HatInit(Buddy b, string deck) {
    b.costume = null;
    string own = Kept("hat" + b.who);
    double until = When("hat" + b.who);
    if (own != null && tNow < until && (deck == null || LifeOn && tNow - Life.lastSeen < 900)) {
      b.hat = own;
      b.hatUntil = until;
      return;
    }
    b.hat = null;
    if (deck != null) PutOn(b, deck);
  }
  public void PutOn(Buddy b, string hat) {
    b.hat = hat;
    double sec = Rnd(30, 90) * 60;
    if (Chance(0.15))
      sec = Math.Max(sec, (DateTime.Today.AddHours(26) - DateTime.Today - W.Local.TimeOfDay).TotalSeconds);
    b.hatUntil = tNow + sec;
    SetKept("hat" + b.who, hat);
    SetWhen("hat" + b.who, b.hatUntil);
    SetWhen("hatnext" + b.who, b.hatUntil + Rnd(60, 180) * 60);
    Tell("hat", hat, b.who);
    Log("hat " + b.who + " " + hat + " for " + (sec / 60).ToString("0") + " min");
  }
  public void TakeOff(Buddy b) {
    b.hat = null;
    SetKept("hat" + b.who, null);
    Tell("hat", "none", b.who);
  }
  void HatStep(Buddy b, double t) {
    if (!b.Free || !b.Is("spot") || b.Full || b.Moving || !b.Low3 || b.bub != null) return;
    if (b.hat != null) {
      if (t > b.hatUntil) b.Over("hat", b.HatOff());
      return;
    }
    if (Holiday != null) return;
    double nx = When("hatnext" + b.who);
    if (nx == 0) {
      SetWhen("hatnext" + b.who, t + Rnd(20, 90) * 60);
      return;
    }
    if (t < nx) return;
    double sum = 0;
    string last = Kept("hatlast" + b.who);
    foreach (string h in HATS) if (h != last && h != Other(b).hat) sum += HatFits(h);
    double r = rnd.NextDouble() * sum;
    foreach (string h in HATS)
      if (h != last && h != Other(b).hat) {
        r -= HatFits(h);
        if (r <= 0) {
          SetKept("hatlast" + b.who, h);
          b.Over("hat", b.HatOn(h));
          return;
        }
      }
  }
  public string Holiday {
    get {
      DateTime d = W.Local;
      if (d.Month == 12 && d.Day >= 24 && d.Day <= 26) return "santa";
      if (d.Month == 4 && d.Day == 24 || d.Month == 12 && (d.Day == 31 || d.Day == 19) || d.Month == 1 && d.Day == 1)
        return "party";
      if (d.Month == 10 && d.Day == 31) return "pumpkin";
      return null;
    }
  }
  // what he has on his head now: something for this act, then the holiday's, then his own
  public string HatFor(Buddy b) {
    if (b.mvHat != null && Film.On) return b.mvHat;
    return b.costume != null ? (b.costume == "" ? null : b.costume) : b.act != null && b.act.name == "build"
        ? "hardhat" : Holiday != null ? Holiday : b.hat;
  }
  // only for this act: it is gone when the act ends, and his own hat is back
  public void Wear(Buddy b, string hat, double secs) { b.costume = hat; }
  // they go home, or a game hides them
  void CalmOver(string why) {
    if (talk != null) EndTalk(why);
    A.next = B.next = pairNext = null;
  }
  // a snowman that only stands there needs no 60 pictures a second
  bool ToysMove(double t) {
    foreach (Toy y in toys)
      if (y.life - (t - y.t0) < 10 || !(y.kind == "snowman" && y.stage >= 4 && y.shake <= 0
          || (y.kind == "ball" || y.kind == "plane") && y.rest && Math.Abs(y.vx) < 1))
        return true;
    return false;
  }
}

partial class Buddy {
  // a quiet act begins or ends: he stays seated the way he sits
  public float[] Seated() {
    return Low3 && OnSurf ? new float[] { P.sit, P.loaf, P.dangle, Math.Min(P.turn, 46) } : null;
  }
  public void SeatedAs(float[] k) {
    if (k == null) return;
    P.sit = k[0];
    P.loaf = k[1];
    P.dangle = k[2];
    P.turn = k[3];
  }
  // the place he has chosen, and on which window
  public string next, costume;
  public bool standby, newSpot;
  public Seat seat, stayAt;
  public float claim = float.NaN;
  public IntPtr claimWin;
  public void Claim(float x, IntPtr on) {
    claim = x;
    claimWin = on;
  }
  public double tightAt, stayUntil = -1, outUntil = -1, favGone;
  public float satHere;
  // nearly there is good enough, but not when a thing is in the way
  public bool At(Seat q) {
    return q != null && q.mon == mon && OnSurf && Perch == q.win && Math.Abs(X - q.x) < 5 * u
        && (Math.Abs(X - q.x) < 2 || !K.OnThing(this) && !K.InHim(this));
  }
  // a quiet act in his own seat: he does not get up for it
  public bool Stays {
    get {
      return act != null && act.name != "spot" && PetBrain.KeepsSeat(act.name) && seat != null && At(seat)
          && !K.leaving;
    }
  }
}
