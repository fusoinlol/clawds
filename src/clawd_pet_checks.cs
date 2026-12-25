// Clawd the desktop pet: is it true right now? Every line that talks about the owner, the clock, the weather, the other Clawd or
// himself names what has to be so (clawd_pet_talk.cs), and here that is looked up at the moment he opens his mouth. What is not
// known for certain counts as not true, and then he does not say it.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Globalization;

partial class PetBrain {
  // which line comes next; the real pet gets one that is kept on disk (RunPet)
  public WordBag Words = new WordBag(null);
  // set by whoever knows each Clawd's favourite place: is he there?
  public Func<Buddy, bool> AtSpot;
  double musicFrom = -1, wxAt = -1e9;
  // how long it has been going on (every frame)
  void WordSense(double t) {
    if (Music && beatLocked) {
      if (musicFrom < 0) musicFrom = t;
    } else if (!Music || t - beatRecv > 3) musicFrom = -1;
  }
  // not one shortcut: about five seconds of real typing (clawd_pet.cs)
  public bool TypingSteady { get { return Steady; } }
  // the place below the screen sends it every minute, and only when it is news
  public bool WeatherFresh { get { return tNow - wxAt < 1800; } }
  double Since(Buddy b, string act) {
    double v;
    return cd.TryGetValue(act + (b.id == 2 ? "2" : ""), out v) ? tNow - v : 1e9;
  }
  // the other one, when he can see him
  public Buddy Sees(Buddy b) {
    Buddy o = Other(b);
    return b.Out && o.Out && b.mon == o.mon && !b.away && !o.away && !Hidden && o.surf != "held"
        && o.surf != "inside" ? o : null;
  }

  static string Name(string c) {
    int i = c[0] == '!' ? 1 : 0;
    if (c.Length > i + 2 && c[i + 1] == '.') i += 2;
    int j = c.IndexOfAny(new char[] { '=', '>' });
    return j < 0 ? c.Substring(i) : c.Substring(i, j - i);
  }
  static readonly HashSet<string> MOMENT =
      new HashSet<string>("first long woken thrown busy act hands holds onbeat back asks nap row typing nearmouse still intro".Split(' '));
  public static bool Moment(string c) { return c[0] != '!' && MOMENT.Contains(Name(c)); }
  public static readonly HashSet<string> CHECKS =
      new HashSet<string>(("first intro long woken thrown busy act hands holds onbeat back asks nap row typing nearmouse still flew hat sit legs win floor corner spot both beside alone otherasleep music here working morning noon afternoon evening night late " +
      "monday tuesday wednesday thursday friday saturday sunday weekend weekday december advent christmas newyear halloween winter spring summer autumn rain storm snow fog windy sunny cloudy cold hot has boops pets throws treasures firsts day up home grown mouse life left right far out boomed scorch").Split(' '));
  public static bool Known(string c) { return CHECKS.Contains(Name(c)); }

  public bool True(Buddy b, string[] all) {
    foreach (string c in all) if (!True(b, c)) return false;
    return true;
  }
  public bool True(Buddy b, string c) {
    // "2.sit": about that one of the two
    if (c[0] == '!') return !True(b, c.Substring(1));
    if (c.Length > 2 && c[1] == '.') return True(c[0] - '0' == A.who ? A : B, c.Substring(2));
    string n = Name(c), v = c.Length > n.Length ? c.Substring(n.Length + 1) : null;
    bool more = c.Length > n.Length && c[n.Length] == '>';
    Touch T = b.touch;
    DateTime d = W.Local;
    int h = d.Hour;
    switch (n) {
      // about this very moment
      case "first":
        return T.first;
      case "long":
        return T.days >= 2;
      case "woken":
        return tNow - b.wokeAt < 90;
      case "nap":
        return b.napMin >= 1 && Over(b.napMin, v, more);
      case "thrown":
        return Since(b, "thrown") < 180 && !b.Is("thrown");
      case "flew":
        return flown == b;
      case "busy":
        return b.act != null && b.act.prio > 0 && !b.Is("boop") && !b.Is("petted") || duo != null;
      case "act":
        return b.Is(v);
      case "hands":
        return b.Full;
      case "holds":
        return b.P.h0 == v || b.P.h1 == v || b.P.over == v || b.P.prop == v;
      case "onbeat":
        {
          if (musicFrom < 0 || tNow - musicFrom < 8 || beatConf < 0.35f) return false;
          double p = BeatPhase(tNow);
          return p < 0.16 || p > 0.86;
        }
      case "back":
        return tNow - backAtDesk < 25 && idleWas > 300;
      case "asks":
        return asks > 0;
      case "row":
        return Over(T.row, v, more);
      case "typing":
        return TypingSteady;
      case "nearmouse":
        return Math.Abs(cur.X - b.X) < 300 * b.s && Math.Abs(cur.Y - b.Centre.y) < 240 * b.s && tNow - curMovedAt < 8;
      case "still":
        return tNow - curStillSince > 60 && b.mon.scr.Contains((int)cur.X, (int)cur.Y);
      case "mouse":
        return tNow - curMovedAt < 6 && b.mon.scr.Contains((int)cur.X, (int)cur.Y);
      // about him and the other one
      case "hat":
        {
          string w = b.HatNow;
          return v == null ? w != null : w == v;
        }
      case "sit":
        return b.Low3;
      case "legs":
        return b.P.dangle > 0.5f;
      case "win":
        return b.surf == "win";
      case "floor":
        return b.surf == "ground";
      case "grown":
        return b.grown;
      case "corner":
        return b.surf == "ground" && Math.Min(b.X - b.mon.work.Left,
            b.mon.work.Right - b.X) < b.mon.work.Width * 0.07f;
      case "left":
        return b.X - b.mon.work.Left < b.mon.work.Width * 0.3f;
      case "right":
        return b.mon.work.Right - b.X < b.mon.work.Width * 0.3f;
      case "spot":
        return AtSpot != null && AtSpot(b);
      case "home":
        return HomeOn && homeUp;
      case "intro":
        return Intro;
      case "both":
        return Sees(b) != null;
      case "beside":
        return SideBySide(b, Other(b));
      case "far":
        {
          Buddy o = Sees(b);
          return o != null && Math.Abs(o.X - b.X) > 700 * b.s;
        }
      case "alone":
        return Other(b).surf == "none" && !visitPending;
      case "otherasleep":
        {
          Buddy o = Sees(b);
          return o != null && (o.Is("sleep") || o.Is("nap")) && o.P.loaf > 0.5f;
        }
      // the owner and the room
      case "here":
        return W.IdleSec() < 45;
      case "music":
        return musicFrom >= 0 && tNow - musicFrom >= 8;
      case "working":
        return working > 0;
      case "life":
        return LifeOn;
      case "morning":
        return h >= 5 && h < 11;
      case "noon":
        return h == 12;
      case "afternoon":
        return h >= 12 && h < 17;
      case "evening":
        return h >= 17 && h < 21;
      case "night":
        return h >= 21 || h < 5;
      case "late":
        return h >= 23 || h < 5;
      case "weekend":
        return d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday;
      case "weekday":
        return d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday;
      case "monday":
      case "tuesday":
      case "wednesday":
      case "thursday":
      case "friday":
      case "saturday":
      case "sunday":
        return string.Equals(d.DayOfWeek.ToString(), n, StringComparison.OrdinalIgnoreCase);
      case "december":
        return d.Month == 12;
      case "advent":
        return d.Month == 12 && d.Day <= 24;
      case "christmas":
        return d.Month == 12 && d.Day >= 24 && d.Day <= 26;
      case "newyear":
        return d.Month == 12 && d.Day == 31 || d.Month == 1 && d.Day == 1;
      case "halloween":
        return d.Month == 10 && d.Day == 31;
      case "winter":
        return d.Month == 12 || d.Month <= 2;
      case "spring":
        return d.Month >= 3 && d.Month <= 5;
      case "summer":
        return d.Month >= 6 && d.Month <= 8;
      case "autumn":
        return d.Month >= 9 && d.Month <= 11;
      case "rain":
      case "storm":
      case "snow":
      case "fog":
        return WeatherFresh && wx == n;
      case "windy":
        return WeatherFresh && (wx == "wind" || windMph >= 20);
      case "cloudy":
        return WeatherFresh && wx == "cloud";
      case "sunny":
        return WeatherFresh && wx == "clear" && h >= 8 && h < 17;
      case "cold":
        return WeatherFresh && !double.IsNaN(temp) && temp < 45;
      case "hot":
        return WeatherFresh && !double.IsNaN(temp) && temp >= 92;
      // what is written down
      case "out":
        return Box.IsOut(b, v);
      case "boomed":
        return Box.booms > 0;
      case "scorch":
        return Box.MarkedAt(b.mon);
      case "has":
        return LifeOn && Life.Has(v);
      case "boops":
        return LifeOn && Over(Life.Today("boops" + b.who), v, more);
      case "pets":
        return LifeOn && Over(Life.Today("pets" + b.who), v, more);
      case "throws":
        return LifeOn && Over(Life.Today("throws" + b.who), v, more);
      case "treasures":
        return LifeOn && Over(Life.finds.Count, v, more);
      case "firsts":
        return LifeOn && Over(Firsts, v, more);
      case "day":
        return LifeOn && Over(Life.Day, v, more);
      case "up":
        return Over((tNow - b.upAt) / 60, v, more);
    }
    Log("UNKNOWN CHECK " + c);
    return false;
  }
  static bool Over(double x, string v, bool more) {
    double n;
    if (v == null) return x > 0;
    if (!double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out n)) return false;
    return more ? x > n : x == n;
  }

  public static readonly Dictionary<string, string> NEEDS = new Dictionary<string,
      string> { { "{boops}", "boops" }, { "{pets}", "pets" }, { "{throws}", "throws" },
      { "{treasures}", "treasures" }, { "{firsts}", "firsts" }, { "{day}", "day" }, { "{days}", "long" },
      { "{hour}", "" }, { "{temp}", "cold|hot" }, { "{row}", "row" }, { "{nap}", "nap" }, { "{up}", "up" },
      { "{n}", "*" }, { "{x}", "*" } };
  static string Num(double v) { return Math.Round(v).ToString(CultureInfo.InvariantCulture); }
  // "3 AM" just after the hour, else to the minute
  public string HourText {
    get {
      DateTime d = W.Local;
      int h = d.Hour, m = d.Minute;
      string half = h < 12 ? " AM" : " PM";
      if (m < 4) return h == 0 ? "midnight" : h == 12 ? "noon" : h % 12 + half;
      return (h % 12 == 0 ? 12 : h % 12) + ":" + m.ToString("00", CultureInfo.InvariantCulture) + half;
    }
  }
  public string Fill(Buddy b, string t, object n, string x) {
    if (t.IndexOf('{') < 0) return t;
    if (n != null) t = t.Replace("{n}", Convert.ToString(n, CultureInfo.InvariantCulture));
    if (x != null) t = t.Replace("{x}", x);
    if (t.IndexOf('{') < 0) return t;
    t = t.Replace("{hour}", HourText).Replace("{row}", Num(b.touch.row)).Replace("{days}",
        Num(b.touch.days)).Replace("{nap}", Num(b.napMin)).Replace("{up}",
        Num((tNow - b.upAt) / 60)).Replace("{temp}", Num(temp));
    if (LifeOn)
      t = t.Replace("{boops}", Num(Life.Today("boops" + b.who))).Replace("{pets}",
          Num(Life.Today("pets" + b.who))).Replace("{throws}",
          Num(Life.Today("throws" + b.who))).Replace("{treasures}", Num(Life.finds.Count)).Replace("{firsts}",
          Num(Firsts)).Replace("{day}", Num(Life.Day));
    return t;
  }
}

partial class Buddy {
  // upAt = when he came up here
  public readonly Touch touch = new Touch();
  public double wokeAt = -9999, napMin, upAt = 1e18;
  // his hands are busy
  public bool Full {
    get { return P.h0 != null || P.h1 != null || P.over != null || P.prop != null || P.on0 || P.on1; }
  }
  // he sits, lies or lets his legs hang
  public bool Low3 { get { return P.sit > 0.5f || P.loaf > 0.5f || P.dangle > 0.5f; } }
}
