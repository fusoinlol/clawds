// Clawd the desktop pet: choosing among everything new (the whole list is in MoreInit below). Each entry says when it can happen and how
// rare it is. When something big is due (clawd_pet_calm.cs), they stand in one line with the older acts: whatever has rested longest
// comes first, and the same one not again within three hours.
//   kind 1 = one of them alone, 2 = the two together, 3 = a rare surprise for one, 4 = a rare one for both
//   size 1 = small and quiet, 2 = walks and throws things about, 3 = big (vehicles, buildings, parades)
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

class More {
  public string n;
  public int kind, size, prio = 1;
  public double w, days;
  public Func<Buddy, bool> ok;
  public Func<Buddy, IEnumerator> go;
  public bool Two { get { return kind == 2 || kind == 4; } }
  public bool Rare { get { return kind > 2; } }
}

partial class PetBrain {
  // the place below the screen half of the new ways up and down is there
  List<More> more;
  readonly Dictionary<string, More> moreBy = new Dictionary<string, More>();
  public static bool DeckRides = true;
  More Reg(int kind, string n, int size, double w, double days, Func<Buddy, bool> ok, Func<Buddy, IEnumerator> go) {
    More m = new More();
    m.n = n;
    m.kind = kind;
    m.size = size;
    m.w = w;
    m.days = days;
    m.ok = ok;
    m.go = go;
    more.Add(m);
    moreBy[n] = m;
    return m;
  }
  // ok = null: on the floor of the screen, with room to both sides
  void One(string n, int size, double w, Func<Buddy, bool> ok, Func<Buddy, IEnumerator> go) {
    Reg(1, n, size, w, 0, ok, go);
  }
  void Two(string n, int size, double w, Func<bool> ok, Func<IEnumerator> go) {
    Reg(2, n, size, w, 0, delegate(Buddy b) { return ok == null || ok(); }, delegate(Buddy b) { return go(); });
  }
  void Rare(string n, double days, Func<Buddy, bool> ok, Func<Buddy, IEnumerator> go) {
    Reg(3, n, 3, 1, days, ok, go);
  }
  void RareTwo(string n, double days, Func<bool> ok, Func<IEnumerator> go) {
    Reg(4, n, 3, 1, days, delegate(Buddy b) { return ok == null || ok(); }, delegate(Buddy b) { return go(); });
  }
  static readonly Func<Buddy, bool> Anywhere = delegate(Buddy b) { return b.OnSurf; };
  static bool Wide(Buddy b, float need) { return b.OnSurf && b.SurfMax() - b.SurfMin() > need * b.u; }

  void MoreInit() {
    more = new List<More>();
    Func<Buddy, bool> fly = delegate(Buddy b) { return Wide(b, 90); };
    One("heli", 3, 1.2, fly, delegate(Buddy b) { return b.S_Heli(); });
    One("hotair", 3, 1.0, fly, delegate(Buddy b) { return b.S_HotAir(); });
    One("hero", 3, 1.3, fly, delegate(Buddy b) { return b.S_Hero(); });
    One("jet", 3, 1.1, fly, delegate(Buddy b) { return b.S_Jet(); });
    One("dart", 3, 1.0, fly, delegate(Buddy b) { return b.S_Dart(); });
    One("carpet", 3, 1.0, fly, delegate(Buddy b) { return b.S_Carpet(); });
    One("soap", 3, 1.1, fly, delegate(Buddy b) { return b.S_Soap(); });
    One("pigeon", 3, 1.0, fly, delegate(Buddy b) { return b.S_Pigeon(); });
    One("hopper", 3, 1.1, fly, delegate(Buddy b) { return b.S_Hopper(); });
    One("mole", 3, 1.0, delegate(Buddy b) { return b.surf == "ground"; }, delegate(Buddy b) { return b.S_Mole(); });
    // batch 2: the first stories, alone and together
    Func<Buddy, bool> room = delegate(Buddy b) { return Wide(b, 150); }, some = delegate(Buddy b) {
      return Wide(b, 90);
    };
    One("tramp", 2, 1.2, room, delegate(Buddy b) { return b.S_Tramp(); });
    One("bowl", 2, 1.2, delegate(Buddy b) { return Wide(b, 190); }, delegate(Buddy b) { return b.S_Bowl(); });
    One("toast", 2, 1.1, room, delegate(Buddy b) { return b.S_Toast(); });
    One("rake", 2, 1.1, room, delegate(Buddy b) { return b.S_Rake(); });
    One("falling", 2, 1.2, room, delegate(Buddy b) { return b.S_Falling(); });
    One("weights", 2, 1.1, some, delegate(Buddy b) { return b.S_Weights(); });
    One("popcorn", 2, 1.2, room, delegate(Buddy b) { return b.S_Popcorn(); });
    One("magnet", 2, 1.1, room, delegate(Buddy b) { return b.S_Magnet(); });
    Two("carball", 3, 1.6, delegate { return Two2 && A.SurfMax() - A.SurfMin() > 420 * A.u; }, delegate {
      return A.D_Carball();
    });
    Two("seesaw", 2, 1.2, delegate { return Two2; }, delegate { return A.D_Seesaw(); });
    Two("sumo", 2, 1.2, delegate { return Two2; }, delegate { return A.D_Sumo(); });
    Two("beam", 2, 1.1, delegate { return Two2 && A.SurfMax() - A.SurfMin() > 175 * A.u; }, delegate {
      return A.D_Beam();
    });
    // batch 3
    Func<Buddy, bool> small = delegate(Buddy b) { return Wide(b, 70); };
    One("golf", 2, 1.2, delegate(Buddy b) { return Wide(b, 130); }, delegate(Buddy b) { return b.S_Golf(); });
    One("punch", 1, 1.1, some, delegate(Buddy b) { return b.S_Punch(); });
    One("unicycle", 2, 1.1, room, delegate(Buddy b) { return b.S_Unicycle(); });
    One("karate", 1, 1.1, small, delegate(Buddy b) { return b.S_Karate(); });
    One("dive", 2, 1.2, some, delegate(Buddy b) { return b.S_Dive(); });
    One("pancake", 1, 1.2, small, delegate(Buddy b) { return b.S_Pancake(); });
    One("jelly", 1, 1.2, delegate(Buddy b) { return Wide(b, 120); }, delegate(Buddy b) { return b.S_Jelly(); });
    One("chili", 1, 1.1, some, delegate(Buddy b) { return b.S_Chili(); });
    One("soda", 1, 1.1, some, delegate(Buddy b) { return b.S_Soda(); });
    One("cloud", 2, 1.2, delegate(Buddy b) { return Wide(b, 125); }, delegate(Buddy b) { return b.S_Cloud(); });
    One("button", 1, 1.2, delegate(Buddy b) { return Wide(b, 118); }, delegate(Buddy b) { return b.S_Button(); });
    One("banana", 1, 1.1, room, delegate(Buddy b) { return b.S_Banana(); });
    One("domino", 2, 1.2, delegate(Buddy b) { return Wide(b, 160); }, delegate(Buddy b) { return b.S_Domino(); });
    One("cards", 1, 1.2, delegate(Buddy b) { return Wide(b, 105); }, delegate(Buddy b) { return b.S_Cards(); });
    // batch 4
    One("pizza", 1, 1.2, delegate(Buddy b) { return Wide(b, 132); }, delegate(Buddy b) { return b.S_Pizza(); });
    One("horn", 1, 1.1, delegate(Buddy b) { return Wide(b, 124); }, delegate(Buddy b) { return b.S_Horn(); });
    One("amp", 2, 1.2, delegate(Buddy b) { return Wide(b, 134); }, delegate(Buddy b) { return b.S_Amp(); });
    One("blocks", 2, 1.2, delegate(Buddy b) { return b.surf == "ground" && Wide(b, 116); }, delegate(Buddy b) {
      return b.S_Blocks();
    });
    One("robot", 1, 1.2, delegate(Buddy b) { return Wide(b, 146); }, delegate(Buddy b) { return b.S_Robot(); });
    // fireworks: only on their days, and then from clawd_pet_works.cs, never by chance
    Two("newyear", 3, 0, delegate { return Two2 && A.SurfMax() - A.SurfMin() > 134 * A.u; }, delegate {
      return A.D_Works("newyear");
    });
    Two("july", 3, 0, delegate { return Two2 && A.SurfMax() - A.SurfMin() > 134 * A.u; }, delegate {
      return A.D_Works("july");
    });
    Two("bigday", 3, 0, delegate { return Two2 && A.SurfMax() - A.SurfMin() > 134 * A.u; }, delegate {
      return A.D_Works("bigday");
    });
    // clawd_pet_pixel.cs: only when its turn has come, never by chance
    Two("pixel", 1, 0, delegate { return Two2 && A.SurfMax() - A.SurfMin() > 110 * A.u; }, delegate {
      return A.D_Pixel();
    });
    Two("wall", 2, 1.2, delegate { return Two2 && A.SurfMax() - A.SurfMin() > 150 * A.u; }, delegate {
      return A.D_Wall();
    });
    Two("cannon", 2, 1.3, delegate { return Two2 && A.SurfMax() - A.SurfMin() > 230 * A.u; }, delegate {
      return A.D_Cannon();
    });
    Two("stare", 1, 1.1, delegate { return Two2; }, delegate { return A.D_Stare(); });
    Two("pie", 1, 1.2, delegate { return Two2 && A.SurfMax() - A.SurfMin() > 110 * A.u; }, delegate {
      return A.D_Pie();
    });
  }
  public List<string> MoreNames(int kind) {
    if (more == null) MoreInit();
    List<string> l = new List<string>();
    foreach (More m in more) if (kind == 0 || m.kind == kind) l.Add(m.n);
    return l;
  }

  // when was it last seen (seconds since 1970), 0 = never
  double SeenAt(string n) {
    double v = LifeOn ? Life.Get("x:" + n) : 0, c;
    if (cd.TryGetValue("x:" + n, out c) && c > v) v = c;
    return v;
  }
  void Seen(string n) {
    Used("x:" + n);
    if (LifeOn) {
      Life.all["x:" + n] = Math.Floor(tNow);
      Life.dirty = true;
    }
  }
  public static readonly string[] FIRST =
      "tramp bowl toast rake falling weights popcorn magnet seesaw sumo".Split(' '), LATER =
      "heli hotair hero jet dart carpet soap pigeon hopper mole golf punch unicycle karate dive pancake jelly chili soda cloud button banana domino cards wall cannon stare pie beam carball pizza horn amp blocks robot".Split(' ');
  // what he did, for the diary and for "3 days ago I ..."
  static readonly string[] DID = { "tramp", "jumped on a trampoline", "bowl", "went bowling", "toast", "made toast",
      "rake", "stepped on a rake", "falling", "saw things fall from the sky", "weights", "lifted weights", "popcorn",
      "made far too much popcorn", "magnet", "played with a giant magnet", "seesaw", "sat on a seesaw", "sumo",
      "was a sumo wrestler", "heli", "flew a helicopter", "hotair", "flew in a balloon", "hero", "was a superhero",
      "jet", "flew with a jetpack", "dart", "flew on a paper plane", "carpet", "rode a flying carpet", "soap",
      "floated in a bubble", "pigeon", "flew on a pigeon", "hopper", "bounced on a giant ball", "mole",
      "dug a tunnel", "golf", "played golf", "punch", "boxed with a punchbag", "unicycle", "rode a unicycle",
      "karate", "did karate", "dive", "climbed a very high diving board", "pancake", "made pancakes", "jelly",
      "met a giant jelly", "chili", "ate a hot chili", "soda", "shook a can of soda", "cloud", "met a little cloud",
      "button", "found a big red button", "banana", "met a banana peel", "domino", "built a row of dominoes",
      "cards", "built a house of cards", "wall", "met a wall that fell from above", "cannon",
      "played with a big cannon", "stare", "had a staring contest", "pie", "had trouble with a pie", "beam",
      "met a very long plank", "carball", "played car soccer", "pixel", "found out who is taller", "pizza",
      "tried to make a pizza", "horn", "blew into a giant horn", "amp", "played the electric guitar", "blocks",
      "got into a game of falling blocks", "robot", "found a small tin robot", "newyear",
      "wrote the new year into the sky", "july", "had fireworks on the Fourth of July", "bigday",
      "had fireworks for our big day" };
  public static string Did(string n) {
    int i = Array.IndexOf(DID, n);
    return i < 0 ? "tried something new" : DID[i + 1];
  }
  static bool Finished(string n) { return Array.IndexOf(FIRST, n) >= 0 || Array.IndexOf(LATER, n) >= 0; }
  // for the word test: does this group of lines (x.tramp.idea, up.heli) belong to a story that comes by itself?
  public static bool OutGroup(string k) {
    string[] p = k.Split('.');
    return p.Length > 1 && Finished(p[1] == "fall" ? "falling" : p[1] == "corn" ? "popcorn" : p[1] == "uni"
        ? "unicycle" : p[1] == "car" ? "carball" : p[1]);
  }
  public bool IsOpen(string n) {
    return MoreAll || Array.IndexOf(FIRST, n) >= 0 || Array.IndexOf(LATER, n) >= 0
        && (!LifeOn || Life.all.ContainsKey("o:" + n));
  }
  // open = how many new things have come by now, left = how many are still to come, day = how many days he has lived
  static int DaysTo(int open, int left, double day) {
    return open < 10 ? 1 : open < 30 ? 2 : (int)Math.Max(1, Math.Min(5, Math.Floor((365 - day) / Math.Max(1, left))));
  }
  int WaysNow(string s, int n) {
    return MoreAll || !LifeOn || n < 3 || !Finished(s) ? n : Math.Min(n, 2 + (int)Life.Get("n:" + s));
  }
  bool NewWay(string s) {
    if (!LifeOn || !Life.all.ContainsKey("c:" + s)) return false;
    int all = (1 << WaysNow(s, (int)Life.Get("c:" + s))) - 1;
    return ((int)Life.Get("m:" + s) & all) != all;
  }
  // asked whenever something is due: is it time for a new one? "name" = a story, "name+" = one more way for a story he knows. Both are mixed
  // evenly, so that whole new stories come until the end
  public string OpenStep() {
    if (!LifeOn) return null;
    int open = 0, kind = -1, left = 0;
    double last = Life.all.ContainsKey("nw") ? Life.Get("nw") : -99, lastS = -99, day = Life.Get("days");
    List<string> shut = new List<string>(), ways = new List<string>();
    foreach (string n in LATER) {
      if (!Life.all.ContainsKey("o:" + n)) {
        shut.Add(n);
        left += 2;
        continue;
      }
      open++;
      double o = Life.Get("o:" + n);
      if (o >= lastS) {
        lastS = o;
        kind = SortOf(n);
      }
    }
    last = Math.Max(last, lastS);
    foreach (string[] l in new string[][] { FIRST, LATER })
      foreach (string n in l) {
        if (shut.Contains(n)) continue;
        int c = (int)Life.Get("c:" + n), k = (int)Life.Get("n:" + n);
        open += k;
        if (c == 0) left++;
        else if (c - 2 - k > 0) {
          left += c - 2 - k;
          if (!NewWay(n)) ways.Add(n);
        }
      }
    if (open < 10 && shut.Count > 0) ways.Clear();
    if (shut.Count + ways.Count == 0 || day - last < DaysTo(open, left, day)) return null;
    if (shut.Count == 0 || ways.Count > 0 && !Chance(shut.Count / (double)left)) {
      string s = ways[rnd.Next(ways.Count)];
      Life.all["n:" + s] = Life.Get("n:" + s) + 1;
      Life.all["nw"] = day;
      Life.dirty = true;
      Log("new from today: one more way for " + s);
      return s + "+";
    }
    List<string> other = shut.FindAll(delegate(string n) { return SortOf(n) != kind; });
    if (other.Count > 0) shut = other;
    string pick = shut[rnd.Next(shut.Count)];
    Life.all["o:" + pick] = day;
    Life.dirty = true;
    Log("new from today: " + pick);
    return pick;
  }
  int SortOf(string n) {
    More m = MoreOf(n);
    return m == null ? 0 : m.size == 3 ? 1 : m.Two ? 2 : 3;
  }
  // how many of all these things he has done so far
  public int Firsts {
    get {
      int n = 0;
      if (LifeOn)
        foreach (KeyValuePair<string, double> k in Life.all)
          if (k.Value > 0 && k.Key.StartsWith("x:") && k.Key.IndexOf('.') < 0) n++;
      return n;
    }
  }
  // done for the first time: into the diary with it. who 0 = both of them
  void FirstDone(string n, int who) {
    if (!LifeOn) return;
    Life.Note("first", n, 1, who);
    Life.Feel(0.08, 0);
    Log("first time " + n);
  }
  // for the tests: nothing new by itself; all of them
  public static bool MoreOff, MoreAll;
  // can = who has time for it, null = something for the two together
  void MoreAdd(List<Big> l, List<Buddy> can) {
    // vehicles: one in 45 minutes at most
    if (MoreOff) return;
    if (more == null) MoreInit();
    OpenStep();
    bool ride = tNow - When("bigride") < 45 * 60, here = W.IdleSec() < 90;
    foreach (More m in more) {
      // the first time he waits until the owner is there to see it
      string n = "x." + m.n;
      if (!IsOpen(m.n) || !Rested(n) || m.size == 3 && ride) continue;
      double w = m.w;
      if (LifeOn && SeenAt(m.n) == 0) {
        if (!here) continue;
        w *= 4;
      } else if (NewWay(m.n)) w *= here ? 2.5 : 0.5;
      if (can == null) {
        if (m.Two && m.ok(A)) l.Add(Put(n, w, null));
      } else if (!m.Two)
        foreach (Buddy b in can) {
          if (OnBar(b) && m.size > 1) continue;
          StageOn(b, n);
          if (m.ok(b)) l.Add(Put(n, w, b));
        }
    }
  }
  double MoreFits(Buddy b, string n) {
    More m = MoreOf(n.Substring(2));
    return m != null && !m.Two && (m.size == 1 || !OnBar(b)) && m.ok(b) ? m.w : 0;
  }
  // tests: as if the clock had picked it
  public bool DebugPlan(string n) {
    More m = MoreOf(n.Split(':')[0]);
    if (m.Two) {
      if (!Together) return false;
      StageTwo();
      if (!m.ok(A)) {
        StageOff();
        return false;
      }
      pairNext = "x." + n;
      plannedAt = tNow;
      return true;
    }
    StageOn(A, "x." + n);
    if (!m.ok(A)) {
      StageOff();
      return false;
    }
    Plan(A, "x." + n, tNow);
    return true;
  }

  // what the clock has picked; for the films: with the list
  public string planned;
  bool showList;
  bool Begin(Buddy b, More m) {
    // never done before, and picked by the clock: he takes out his list first, but not twice within some hours
    bool first = LifeOn && planned == "x." + m.n && SeenAt(m.n) == 0, list = showList || first
        && tNow - When("list") > 4 * 3600;
    if (list) {
      SetWhen("list", tNow);
      Log("shows his list");
    }
    planned = null;
    showList = false;
    string note = first || list ? m.n : null;
    if (m.Two) {
      if (!B.Out || A.surf != "ground" || B.surf != "ground" || A.mon != B.mon) return false;
      IEnumerator e = m.go(b);
      if (e == null) return false;
      DuoStart("x." + m.n, Guard(e, A, B, note, list));
    } else {
      IEnumerator e = m.go(b);
      if (e == null) return false;
      b.Do("x." + m.n, m.prio, Guard(e, b, null, note, list));
    }
    Seen(m.n);
    if (m.size == 3) SetWhen("bigride", tNow);
    return true;
  }
  public static Func<Buddy, string, IEnumerator> Table;
  bool MoreNamed(Buddy b, string n) {
    // films: as if for the first time
    if (n.StartsWith("x.new=")) {
      showList = true;
      n = "x." + n.Substring(6);
    }
    // "x.hero:2" = the third way it can go
    int at = n.IndexOf(':');
    forceWay = -1;
    if (at > 0) {
      forceWay = int.Parse(n.Substring(at + 1));
      n = n.Substring(0, at);
    }
    // tests: the next way home
    if (n.StartsWith("x.down=")) {
      forceDown = n.Substring(7);
      return false;
    }
    // tests: one thing on the turntable
    if (n.StartsWith("x.table=") && Table != null) {
      b.Do("table", 3, Table(b, n.Substring(8)));
      return true;
    }
    if (!n.StartsWith("x.")) return false;
    if (more == null) MoreInit();
    More m;
    if (!moreBy.TryGetValue(n.Substring(2), out m)) return false;
    return Begin(b, m);
  }

  // every story has a few ways to go: not the same one as last time
  public int forceWay = -1;
  readonly Dictionary<string, int> lastWay = new Dictionary<string, int>();
  // how many ways each story can go (tests ask)
  public static readonly Dictionary<string, int> WaysOf = new Dictionary<string, int>();
  public More MoreOf(string n) {
    if (more == null) MoreInit();
    More m;
    return moreBy.TryGetValue(n, out m) ? m : null;
  }
  // one he has not done yet, if there is one among those that are open
  public int NextWay(string act, int n) {
    WaysOf[act] = n;
    if (forceWay >= 0) {
      int f = forceWay;
      forceWay = -1;
      return f % n;
    }
    string s = act.StartsWith("x.") ? act.Substring(2) : act;
    int l;
    if (!lastWay.TryGetValue(act, out l))
      l = LifeOn && Life.all.ContainsKey("w:" + act) ? (int)Life.Get("w:" + act) : -1;
    int open = WaysNow(s, n), m = LifeOn ? (int)Life.Get("m:" + s) : 0;
    List<int> can = new List<int>(), never = new List<int>();
    for (int i = 0; i < open; i++) {
      if (i != l || open < 2) can.Add(i);
      if (LifeOn && (m >> i & 1) == 0) never.Add(i);
    }
    if (never.Count > 0) can = never;
    int w = can[rnd.Next(can.Count)];
    lastWay[act] = w;
    if (LifeOn) {
      Life.all["w:" + act] = w;
      Life.all["c:" + s] = n;
      Life.all["m:" + s] = m | 1 << w;
      Life.dirty = true;
    }
    return w;
  }
  public int DuoWay(int n) { return NextWay(duo == null ? "?" : duo, n); }
  // stories of both are written in Buddy (D_...) and run on Clawd 1: these let one script move both of them, each one's effects belonging to him
  // ep = p's script, eq = the other one's
  public IEnumerator Duet(Buddy p, IEnumerator ep, IEnumerator eq) { return p == A ? Par(ep, eq) : Par(eq, ep); }
  public IEnumerator Of(Buddy p, IEnumerator e) { return p == B ? AsB(e) : e; }
  public bool Two2 { get { return Together && A.mon == B.mon; } }
  public IEnumerator MeetUp(float gap, string g) { return Meet(gap, g); }
  public IEnumerator Away(float gap, string g) { return Apart(gap, g); }
  public void Facing2(float turn) { FaceBoth(turn); }
  public IEnumerator Hug2() { return Hug(); }
  public IEnumerator Five2() { return HighFive(); }

  // the new ways up and down, once the place below the screen knows them: one trip in three, always one of the three not used for longest
  static readonly string[] RIDES = { "heli", "hotair", "hero", "jetpack", "glide", "carpet", "bubble", "pigeon",
      "hopper", "mole" };
  string NextRide(string key) {
    List<string> l = new List<string>(RIDES);
    if (key == "up.") l.Remove("mole");
    string last = Kept("ridelast");
    if (last != null) l.Remove(Buddy.DeckRide(last));
    l.Sort(delegate(string a, string b) { return SeenAt(key + a).CompareTo(SeenAt(key + b)); });
    int never = 0;
    while (never < l.Count && SeenAt(key + l[never]) == 0) never++;
    string r = l[rnd.Next(Math.Max(3, never))];
    Seen(key + r);
    return r;
  }
  string MoreUp(int who) { return DeckRides && Chance(0.34) ? NextRide("up.") : null; }
  // when the owner calls them he does not want to wait for a balloon
  public string forceDown;
  string MoreDown(Buddy b, bool hurry) {
    if (forceDown != null) return forceDown;
    return DeckRides && !hurry && Chance(0.34) ? NextRide("dn.") : null;
  }
  bool RideHome() { return false; }
}
partial class Buddy {
  int Way(int n) { return K.NextWay(act == null ? "?" : act.name, n); }
}
