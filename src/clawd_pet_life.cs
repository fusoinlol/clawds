// Clawd the desktop pet: what it is like and what it remembers. Mood (hours), nature (weeks), what happened on which day,
// records, the treasures it has found, small photos of its best moments, timers. Kept in
// the data folder, pet_life.json (only counts, dates and short lines: never window titles or anything typed).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// a very small JSON reader and writer (objects = Dictionary<string, object>, lists = List<object>, numbers = double)
static class Js {
  public static object Parse(string s) {
    int i = 0;
    try {
      return Val(s, ref i);
    } catch {
      return null;
    }
  }
  static void Ws(string s, ref int i) { while (i < s.Length && (s[i] <= ' ' || s[i] == '\uFEFF')) i++; }
  static object Val(string s, ref int i) {
    Ws(s, ref i);
    char c = s[i];
    if (c == '{') {
      Dictionary<string, object> d = new Dictionary<string, object>();
      i++;
      Ws(s, ref i);
      while (s[i] != '}') {
        string k = (string)Val(s, ref i);
        Ws(s, ref i);
        i++;
        d[k] = Val(s, ref i);
        Ws(s, ref i);
        if (s[i] == ',') {
          i++;
          Ws(s, ref i);
        }
      }
      i++;
      return d;
    }
    if (c == '[') {
      List<object> l = new List<object>();
      i++;
      Ws(s, ref i);
      while (s[i] != ']') {
        l.Add(Val(s, ref i));
        Ws(s, ref i);
        if (s[i] == ',') {
          i++;
          Ws(s, ref i);
        }
      }
      i++;
      return l;
    }
    if (c == '"') {
      StringBuilder b = new StringBuilder();
      i++;
      while (s[i] != '"') {
        if (s[i] == '\\') {
          i++;
          char e = s[i];
          if (e == 'n') b.Append('\n');
          else if (e == 't') b.Append('\t');
          else if (e == 'u') {
            b.Append((char)int.Parse(s.Substring(i + 1, 4), NumberStyles.HexNumber));
            i += 4;
          } else b.Append(e);
        } else b.Append(s[i]);
        i++;
      }
      i++;
      return b.ToString();
    }
    if (c == 't') {
      i += 4;
      return true;
    }
    if (c == 'f') {
      i += 5;
      return false;
    }
    if (c == 'n') {
      i += 4;
      return null;
    }
    int j = i;
    while (i < s.Length && "+-.0123456789eE".IndexOf(s[i]) >= 0) i++;
    return double.Parse(s.Substring(j, i - j), CultureInfo.InvariantCulture);
  }
  public static string Str(object o) {
    StringBuilder b = new StringBuilder();
    W(b, o, 0);
    return b.ToString();
  }
  static void W(StringBuilder b, object o, int ind) {
    if (o == null) b.Append("null");
    else if (o is string) {
      b.Append('"');
      foreach (char c in (string)o) {
        if (c == '"' || c == '\\') b.Append('\\').Append(c);
        else if (c == '\n') b.Append("\\n");
        else if (c < ' ') b.Append(' ');
        else b.Append(c);
      }
      b.Append('"');
    } else if (o is bool) b.Append((bool)o ? "true" : "false");
    else if (o is Dictionary<string, object>) {
      bool f = true;
      b.Append('{');
      foreach (KeyValuePair<string, object> k in (Dictionary<string, object>)o) {
        if (!f) b.Append(ind < 1 ? ",\n " : ", ");
        f = false;
        W(b, k.Key, 9);
        b.Append(": ");
        W(b, k.Value, ind + 1);
      }
      b.Append('}');
    } else if (o is IList) {
      bool f = true;
      b.Append('[');
      foreach (object x in (IList)o) {
        if (!f) b.Append(ind < 2 ? ",\n  " : ", ");
        f = false;
        W(b, x, ind + 1);
      }
      b.Append(']');
    }
    // "NaN" in the file would make all of it unreadable
    else {
      double v = Convert.ToDouble(o, CultureInfo.InvariantCulture);
      b.Append((double.IsNaN(v) || double.IsInfinity(v) ? 0 : v).ToString("0.####", CultureInfo.InvariantCulture));
    }
  }
  public static object Get(object o, string k) {
    Dictionary<string, object> d = o as Dictionary<string, object>;
    object v;
    return d != null && d.TryGetValue(k, out v) ? v : null;
  }
  public static double Num(object o, string k, double def) {
    object v = Get(o, k);
    return v is double ? (double)v : def;
  }
  public static string Text(object o, string k, string def) {
    string v = Get(o, k) as string;
    return v == null ? def : v;
  }
  public static bool Flag(object o, string k, bool def) {
    object v = Get(o, k);
    return v is bool ? (bool)v : def;
  }
}

// everything it can find and keep
class Treasure {
  // rare: 1 everyday, 2 uncommon, 3 rare, 4 once in a long while; 0 = only from special moments
  public string id, name, say, pix;
  public int rare;
  static readonly Dictionary<string, Treasure> by = new Dictionary<string, Treasure>();
  public static readonly List<Treasure> All = new List<Treasure>();
  static void T(string id, int rare, string name, string say, string pix) {
    Treasure t = new Treasure();
    t.id = id;
    t.name = name;
    t.say = say;
    t.rare = rare;
    t.pix = pix;
    by[id] = t;
    All.Add(t);
  }
  public static Treasure Get(string id) {
    Treasure t;
    return by.TryGetValue(id, out t) ? t : null;
  }
  static Treasure() {
    // lost on a computer
    T("marble", 1, "blue marble", "ooh, a marble",
        "..bbbb../.bwwbbb./bwwbbbbB/bwbbcbbB/bbbccbBB/bbbbbbBB/.bbbBBB./..BBBB..");
    T("button", 1, "lost button", "somebody's button",
        "..rrrr../.rrrrrR./rrkrrkrR/rrrrrrrR/rrrrrrrR/rrkrrkRR/.rrrRRR./..RRRR..");
    T("clip", 1, "paper clip", "a paper clip", ".GGGG./G....G/G.GG.G/G.G.GG/G.G.GG/G.G.GG/G.G.G./G....G/.GGGG.");
    T("esc", 2, "Esc key", "so that's where it went",
        "KKKKKKKKK/KwwwwwwwK/KwkkwkkwK/KwkwwkwwK/KwkkwkkwK/KwwwwwwwK/KGGGGGGGK/KKKKKKKKK");
    T("cursor", 3, "lost cursor", "it's lost, can we keep it?",
        "k......./kk....../kwk...../kwwk..../kwwwk.../kwwwwk../kwwkkk../kwkwk.../kk.kwk../k...kk..");
    T("cookie", 1, "browser cookie", "mine now",
        "..tttt../.tttdtt./ttdtttTT/tttttdtT/tdttttTT/ttttdtTT/.ttttTT./..TTTT..");
    T("dust", 1, "dust bunny", "it's so soft",
        ".G...G../.GG.GG../.GWGWG../GGGGGGG./GkGGkGGG/GGGGGGGw/GGGGGGG./.GG.GG..");
    T("pixel", 2, "dead pixel", "poor little pixel", "kkkkk/kKKKk/kKkKk/kKKKk/kkkkk");
    T("pin", 1, "push pin", "ow, pointy", "..rrrr./..RrrR./...rr../..rrrr./.rrrrrR/...GG../...GG../...g...");
    T("usb", 1, "USB stick", "was it this way up?", ".GGGG./.GkGk./.GGGG./KKKKKK/KkkkkK/KkccKK/KkkkkK/KkkkkK/.KKKK.");
    T("battery", 1, "half a battery", "still some left", "..gg../.kkkk./.kkkk./.kkkk./.nnnn./.nnnn./.nnnn./.NNNN.");
    T("sticky", 1, "sticky note", "it says nothing",
        "yyyyyyyy/yyyyyyyy/yYYYYYyy/yyyyyyyy/yYYYYyyy/yyyyyyyY/yyyyyyYw/yyyyyyww");
    T("idea", 2, "bright idea", "I had an idea",
        "..yyyy../.ylyyyY./.lyyyyY./.yyyyyY./.yyyyYY./..yyYY../...GG.../...gg.../...GG...");
    T("comma", 2, "spare comma", "just in case,", "..kkk./.kkkkk/.kkkkk/..kkkk/...kkk/...kk./..kk../.kk...");
    T("disc", 2, "shiny disc", "look, rainbows",
        "..GGGG../.GcGGpG./GcGGGGpG/GGGkkGGG/GGGkkGGG/GyGGGGmG/.GyGGmG./..GGGG..");
    T("pencil", 1, "tiny pencil", "it's me-sized",
        "......mm/.....GGm/....yyG./...yyy../..yyy.../.syy..../.ss...../k.......");
    T("bug", 2, "a real bug", "got one!", ".k....k./..k..k../..pppp../kppkkppk/.pppPpP./kpPpPppk/.pppPPP./k.PPPP.k");
    T("hourglass", 2, "slow hourglass", "please wait",
        "TTTTTTT/.GyyyG./.GyyyG./..GyG../...G.../..GyG../.G.y.G./.GyyyG./TTTTTTT");
    T("magnet", 2, "magnet", "it keeps grabbing things",
        ".rr..rr./rrr..rrR/rrr..rrR/rrr..rrR/rrr..rrR/rrrrrrrR/.rrrrRR./..RRRR..");
    T("sock", 1, "single sock", "where's the other one?",
        ".rrrr.../.wwww.../.bbbb.../.bbbb.../.bbbbb../.bbbbbb./..bbbbbB/....rrrr");
    T("dice", 1, "lucky dice", "I rolled a six",
        "wwwwwwww/wkwwwwkW/wwwwwwwW/wkwwwwkW/wwwwwwwW/wkwwwwkW/wwwwwwWW/WWWWWWWW");
    T("greg", 2, "a rock named Greg", "this is Greg",
        "...ggg../..ggggg./.gwwgwwg/.gwkgwkg/ggggggggg/gggkkgggK/ggggggKKK/.KKKKKKK");
    T("car", 1, "toy car", "vroom", "...rrrr.../..rccrcr../.rrccrccr./rrrrrrrrrr/rrrrrrrrrR/.kGk..kGk./..k....k..");
    T("ball", 1, "little football", "kick it?",
        "..wwww../.wwkkww./wwwkkwww/wkwwwwkw/wkkwwkkW/wwwwwwWW/.wkwwkW./..WWWW..");
    T("pizza", 1, "cold pizza", "still good",
        "TTTTTTTTT/tttttttt./.yryyyt../.yyyyr.../..yry..../..yyy..../...y...../...y.....");
    T("mug", 1, "tiny mug", "for cocoa",
        ".ddddd.../wwwwwwww./wwwwwwW.W/wwrwrwW.W/wwrrrwW.W/wwwrwwWW./wwwwwwW../.WWWWW...");
    T("mushroom", 1, "red mushroom", "I won't eat it",
        "..rrrr../.rwrrrr./rrrrwrrR/rwrrrrwR/RRRRRRRR/..ssss../..skks../..ssss../..SSSS..");
    T("cactus", 2, "small cactus", "no hugs",
        "...nn.../...nN.n./.n.nN.n./.n.nNnn./.nnnN.../...nN.../..tttt../..tTTt../...TT...");
    T("clover", 3, "four-leaf clover", "lucky!!",
        ".nn..nn./nnnnnnnn/nnnNNnnn/.nNnnNn./.nNnnNn./nnnNNnnn/nnnnnnnn/.nn.Nnn./....N...");
    T("shell", 1, "seashell", "I can hear the sea",
        "...ff.../.ffmff../ffmffmff/fmffmffm/fmfmffmM/.fmfmfM./..fmmM../...MM...");
    T("acorn", 1, "acorn", "saving it for later",
        "....d.../..TTTT../.TdTdTT./TTTTTTTT/.tttttT./.tttttT./..tttT../...tT...");
    T("leaf", 1, "autumn leaf", "crunchy",
        "....x.../.x.xx.x./.xxxxxx./xxoxxoxx/.xxoxoxx/..xxoxx./...xo.../....d.../....d...");
    T("moon", 3, "moon rock", "it fell off the moon",
        "...WWW../..WWGWW./.WGWWWWG/WWWWGWWG/WGWWWWGG/WWWGWGGg/.GGWGGg./..Gggg..");
    T("ufo", 3, "tiny UFO", "do they know I have it?",
        "...ccc.../..cwccc../..ccccc../.GGGGGGG./GyGgyGgyG/.ggggggg./...e.e.../..e...e..");
    T("note", 1, "a stray note", "it's a C",
        "..pppppp/..pppppp/..p....p/..p....p/..p....p/.pp...pp/ppp..ppp/pp...pp.");
    // washed over from the place below the screen
    T("floppy", 0, "floppy disk", "it says SAVE",
        "bbbbbbbb/bBGGGkBb/bBGGGkBb/bBBBBBBb/bbbbbbbb/bwwwwwwb/bwGGGGwb/bwwwwwwb/bbbbbbbb");
    T("coins", 0, "gold coins", "we're rich", "...yyy../..ylyyY./..yyyYY./.yyy..../ylyyYyy./yyyYYyyY/.YYY.YY.");
    T("gem", 0, "blue gem", "sparkly", ".cccccc./cwccccCc/ccccccCC/.ccccCC./..cccC../...cC.../....C...");
    T("mixtape", 0, "mixtape", "side B is better",
        "KKKKKKKKKK/KrrrrrrrrK/KwwwwwwwwK/KwkGwwkGwK/KwkkwwkkwK/KwwwwwwwwK/KKgggggKKK");
    T("egg", 0, "spotted egg", "don't wake it",
        "...aa.../..aaaa../.aaCaaa./.aaaaaa./aaCaaaCa/aaaaaaaz/.aaaCaz./..zzzz..");
    T("trophy", 0, "small trophy", "first place in something",
        "yyyyyyyy/y.yyyy.y/y.lyyY.y/.yyyyYy./...yY.../...yY.../..yyYY../.dddddd.");
    T("compass", 0, "compass", "it points at you",
        "..YYYY../.YwrwwY./YwwrrwwY/YwwrkwwY/YwwkbwwY/YwwbbwwY/.YwwbwY./..YYYY..");
    T("banana", 0, "banana", "for scale", "......d./.....yy./....yyy./...yyyY./..yyyY../yyyyY.../.YYY....");
    T("oldkey", 0, "old key", "what does it open?", ".YYY..../Y..Y..../Y..YYYYY/Y..Y..Y./.YYY..Y.");
    T("feather", 0, "blue feather", "a bird left it for me",
        "......bb/....bbb./...bcbb./..bcbb../.bcbbb../.cbbb.../.cb...../w.......");
    T("flower", 0, "pressed flower", "we grew this",
        "..mm.mm./.mmmmmm./..myym../.mmyymm./.mm..mm./...N..../..NN..../...N....");
    T("snail", 0, "snail shell", "very slow, very nice",
        "..tttt../.tTTTtt./tTtttTt./tTtTtTt./tTttTTt./.tTTtttS/..ttSSSS");
    T("star", 0, "fallen star", "still warm",
        "....y..../....y..../...yly.../yyylllyyy/.yylllyy./..yllly../..yyyyy../.yy...yy./.y.....y.");
    T("golden", 0, "golden Clawd", "it looks like us",
        ".yyyyyyyy./.ylyyyyyY./.yykyykyY./yyykyykyYy/.yykyykyY./.yyyyyyyY./.YYYYYYYY./..y.yy.y..");
    T("whale", 0, "whale song", "shhh, listen",
        "........b./.bbbbb.bbb/bbbbbbb.b./bkbbbbbbb./bbbbbbbbB./.wwwwBBB../..wwww....");
    T("duck", 0, "rubber duck", "it helps with bugs",
        "...yyy../..yyyky./..yyyyoo/y.yyyy../yyyyyyy./yyyYYyy./.yyyyyY./..YYYY..");
    T("print", 0, "giant footprint", "it was THIS big", "TT.TT.TT/TT.TT.TT/TTTTTTTT/TTTTTTTT/.TTTTTT./..TTTT..");
    T("glitch", 0, "glitch in a jar", "don't open it",
        "..tttt../..GGGG../.G.e..G./.Gm.e.G./.G.emcG./.Gce.eG./.GemceG./..GGGG..");
    T("rainbow", 0, "bottled rainbow", "it's a bit heavy",
        "...tt.../...GG.../..G..G../.GrrrrG./.GooooG./.GyyyyG./.GnnnnG./.GbbbbG./..GGGG..");
    T("fish", 0, "deck fish", "caught it myself",
        "........c./..ccccc.cc/.cccccccc./ckccccCcc./.cccCCCC.c/..cccc..c.");
    T("boot", 0, "old boot", "not dinner",
        ".TTTT.../.dTTd.../.TTTT.../.TTTT.../.TTTTTT./.TTTTTTT/.dddddddd/.kkkkkkkk");
    T("bottle", 0, "message in a bottle", "it says hello",
        "...tt.../...aa.../..aaaa../..awwa../..awwa../..awwa../..aaaa../..zzzz..");
    // December
    T("cane", 0, "candy cane", "minty",
        "..rwwr../.rw..rw./.w....r./......w./.....r../....w.../....r.../...w..../...r....");
    T("bauble", 0, "red bauble", "careful, it's glass",
        "...YY.../..rrrr../.rwrrrr./rwrrrrrR/rrrrrrRR/rrrrrrRR/.rrrRRR./..RRRR..");
    T("ginger", 0, "gingerbread Clawd", "I can't eat this one",
        ".tttttttt./.tTttttTt./.twwttwwt./tttkttkttt/.tttttttt./.ttwwwwtt./.tttttttt./..t.tt.t..");
    T("flake", 0, "snowflake that won't melt", "it's not even cold",
        "...c.c.../.c..w..c./..c.w.c../...cwc.../cwwwwwwwc/...cwc.../..c.w.c../.c..w..c./...c.c...");
    T("bell", 0, "jingle bell", "jingle jingle", "...rr.../..yyyy../.ylyyyY./.yyyyyY./yyyyyyYY/YYYYYYYY/...dd...");
    T("mitten", 0, "red mitten", "one warm hand",
        "..rrrr../.rrrrrR./.rrrrrR./rrrrrrR./r.rrrrR./..rrrRR./..wwww../..wwww..");
  }
}

// who = "1", "2" or "12": which of the two it happened to, "" = nobody knows
class LifeEvent {
  public string date, kind, text, who = "";
  public double val;
}
class PetTimer {
  public double start, end;
  public string name;
  public bool rang;
}

class Life {
  string path;
  public DateTime born;
  public string lastDate = "";
  public double joy = 0.35, energy = 0.8, bond = 0.15;
  public double bold = 0.35, mischief = 0.4, cuddly = 0.45, curious = 0.6, tidy = 0.4;
  public double lastSeen;
  public readonly Dictionary<string, double> all = new Dictionary<string, double>(), today = new Dictionary<string,
      double>(), best = new Dictionary<string, double>(), when = new Dictionary<string, double>();
  public readonly Dictionary<string, string> keep = new Dictionary<string, string>();
  public readonly Dictionary<string, int> said = new Dictionary<string, int>();
  public readonly Dictionary<string, string> finds = new Dictionary<string, string>();
  public readonly List<string> order = new List<string>();
  public readonly List<LifeEvent> log = new List<LifeEvent>();
  public readonly List<PetTimer> timers = new List<PetTimer>();
  public int homeLevel = 0, plant = 0;
  public double homeX = double.NaN;
  public bool wasOut;
  public double findsRead;
  public string planted = "", watered = "", favourite = "";
  public volatile bool dirty;
  volatile bool dayDue;
  readonly List<string> told = new List<string>();
  public DateTime now;
  public Life(string path) {
    this.path = path;
    now = DateTime.Now;
    born = now.Date;
    if (path != null) Load();
  }
  static CultureInfo Inv { get { return CultureInfo.InvariantCulture; } }
  static string D(DateTime d) { return d.ToString("yyyy-MM-dd", Inv); }
  static DateTime D(string s) {
    DateTime d;
    return DateTime.TryParseExact(s, "yyyy-MM-dd", Inv, DateTimeStyles.None, out d) ? d : DateTime.MinValue;
  }
  public int Day { get { return Math.Max(1, (int)(now.Date - born.Date).TotalDays + 1); } }
  public double Get(string k) {
    double v;
    return all.TryGetValue(k, out v) ? v : 0;
  }
  public double Today(string k) {
    double v;
    return today.TryGetValue(k, out v) ? v : 0;
  }
  public double Best(string k) {
    double v;
    return best.TryGetValue(k, out v) ? v : 0;
  }
  public void Bump(string k, double n) {
    all[k] = Get(k) + n;
    today[k] = Today(k) + n;
    dirty = true;
  }
  public bool Record(string k, double v) {
    if (v <= Best(k)) return false;
    bool had = Best(k) > 0;
    best[k] = v;
    dirty = true;
    return had;
  }
  public bool Has(string id) { return finds.ContainsKey(id); }
  static double C01(double v) { return Math.Max(0, Math.Min(1, v)); }
  // mood moves quickly, nature moves slowly
  public void Feel(double dj, double db) {
    joy = Math.Max(-1, Math.Min(1, joy + dj));
    bond = C01(bond + db);
    dirty = true;
  }
  public void Nature(string k, double d) {
    switch (k) {
      case "bold":
        bold = C01(bold + d);
        break;
      case "mischief":
        mischief = C01(mischief + d);
        break;
      case "cuddly":
        cuddly = C01(cuddly + d);
        break;
      case "curious":
        curious = C01(curious + d);
        break;
      case "tidy":
        tidy = C01(tidy + d);
        break;
    }
    dirty = true;
  }
  public void Pass(double sec, bool asleep, bool night) {
    double h = sec / 3600;
    joy += (0.12 + bond * 0.2 - joy) * Math.Min(1, h * 0.55);
    energy = C01(energy + (asleep ? h * 1.6 : -h * (night ? 0.22 : 0.09)));
  }
  public string Mood() {
    if (energy < 0.22) return "sleepy";
    if (joy > 0.72) return "over the moon";
    if (joy > 0.38) return mischief > 0.55 ? "up to something" : "happy";
    if (joy > 0.02) return curious > 0.6 ? "curious" : "fine";
    if (joy > -0.35) return "a bit grumpy";
    return "sulking";
  }
  public string NatureWords() {
    List<KeyValuePair<double, string>> l = new List<KeyValuePair<double, string>>();
    l.Add(new KeyValuePair<double, string>(Math.Abs(bold - 0.4), bold > 0.4 ? "brave" : "careful"));
    l.Add(new KeyValuePair<double, string>(Math.Abs(mischief - 0.4), mischief > 0.4 ? "cheeky" : "well behaved"));
    l.Add(new KeyValuePair<double, string>(Math.Abs(cuddly - 0.42), cuddly > 0.42 ? "cuddly" : "likes its space"));
    l.Add(new KeyValuePair<double, string>(Math.Abs(curious - 0.55), curious > 0.55 ? "nosy" : "laid back"));
    l.Add(new KeyValuePair<double, string>(Math.Abs(tidy - 0.4), tidy > 0.4 ? "tidy" : "messy"));
    l.Sort(delegate(KeyValuePair<double, string> a, KeyValuePair<double, string> b) {
      return b.Key.CompareTo(a.Key);
    });
    return l[0].Value + ", " + l[1].Value;
  }

  public bool Find(string id) {
    bool nw = !finds.ContainsKey(id);
    if (nw) {
      finds[id] = D(now);
      order.Add(id);
    }
    Bump("found", 1);
    Bump("got:" + id, 1);
    dirty = true;
    return nw;
  }
  public void Note(string kind, string text, double val) { Note(kind, text, val, 0); }
  public void Note(string kind, string text, double val, int by) {
    // these are counted for the two of them together
    string w = by == 0 ? "" : by.ToString(Inv);
    bool both = kind == "pets" || kind == "climb";
    foreach (LifeEvent e in log)
      if (e.kind == kind && e.date == D(now)) {
        if (val > e.val) {
          e.val = val;
          e.text = text;
          if (!both) e.who = w;
          dirty = true;
        }
        if (both && w != "" && e.who.IndexOf(w) < 0) {
          e.who += w;
          dirty = true;
        }
        return;
      }
    LifeEvent n = new LifeEvent();
    n.date = D(now);
    n.kind = kind;
    n.text = text;
    n.val = val;
    n.who = w;
    log.Add(n);
    while (log.Count > 400) log.RemoveAt(4);
    dirty = true;
  }
  public static string Ago(int days) {
    return days <= 0 ? "today" : days == 1 ? "yesterday" : days < 7 ? days + " days ago" : days < 14 ? "last week"
        : days < 60 ? (days / 7) + " weeks ago" : (days / 30) + " months ago";
  }
  // something from an earlier day, said out loud. Every line is something that really happened.
  // Only days of his own: "you threw me" is not for the one who sat next to it. { what it was, a word about it, picture, how many (0 = shared) }
  public string[] Remember(Random rnd, int by) {
    List<LifeEvent> l = new List<LifeEvent>();
    foreach (LifeEvent e in log)
      if (e.date != D(now) && !told.Contains(e.date + e.kind)
          && (e.who == "" || e.who.IndexOf(by.ToString(Inv)) >= 0))
        l.Add(e);
    if (l.Count == 0) {
      if (told.Count > 0) { told.Clear(); }
      return null;
    }
    LifeEvent p = l[rnd.Next(l.Count)];
    foreach (LifeEvent e in l) if (e.kind == "movedin" && rnd.NextDouble() < 0.5) p = e;
    told.Add(p.date + p.kind);
    int ago = (int)(now.Date - D(p.date)).TotalDays, day = (int)(D(p.date) - born.Date).TotalDays + 1;
    string when = rnd.NextDouble() < 0.4 && day < 10 ? "day " + day : Ago(ago), on = when.StartsWith("day") ? "on " +
        when : when;
    string a, b;
    int v = (int)Math.Round(p.val);
    switch (p.kind) {
      case "movedin":
        a = on + ", I moved in";
        b = homeLevel > 0 ? "it was only a box then" : "best box ever";
        break;
      case "throw":
        a = on + " you threw me";
        b = v + " pixels, I counted";
        break;
      case "fall":
        a = on + " I fell " + v + " pixels";
        b = "I'm fine now";
        break;
      case "found":
        a = "I found this " + on;
        b = "#" + p.text;
        break;
      case "climb":
        a = on + " I climbed that";
        b = "all the way up";
        break;
      case "bar":
        a = on + " I sat on your chat bar";
        b = "you write a lot";
        break;
      case "pets":
        a = on + " you petted me";
        b = "I remember it well";
        break;
      case "visit":
        a = on + " we both came up here";
        b = "that was a good day";
        break;
      case "done":
        a = on + " Claude finished " + v + (v == 1 ? " job" : " jobs");
        b = "I helped";
        break;
      case "home":
        a = on + " I built this";
        b = "all by myself";
        break;
      case "xmas":
        a = when + " was Christmas";
        b = "I still think about it";
        break;
      case "late":
        a = on + " you were up at " + p.text;
        b = "sleep is nice too";
        break;
      case "ducks":
        a = on + " I walked with some ducks";
        b = "quack";
        break;
      case "santa":
        a = on + " Santa flew past";
        b = "he waved";
        break;
      case "snail":
        a = on + " I raced a golden snail";
        b = "I won";
        break;
      case "star":
        a = on + " a star fell right here";
        b = "I picked it up";
        break;
      case "ufo":
        a = on + " a UFO picked me up";
        b = "it was very round";
        break;
      case "plant":
        a = on + " my plant had its first flower";
        b = "with water and patience";
        break;
      // clawd_pet_more.cs
      case "first":
        a = on + " I " + PetBrain.Did(p.text);
        b = "my first time ever";
        break;
      default:
        a = when;
        b = p.text;
        break;
    }
    return new string[] { a, b, p.kind == "found" ? p.text : p.kind, (p.kind == "pets" || p.kind == "climb")
        && p.who.Length != 1 ? "0" : v.ToString(Inv) };
  }

  // newest first: date, line, line...
  public List<string[]> Diary() {
    SortedDictionary<string, List<string>> d = new SortedDictionary<string, List<string>>();
    foreach (LifeEvent e in log) {
      if (!d.ContainsKey(e.date)) d[e.date] = new List<string>();
      int v = (int)Math.Round(e.val);
      string s;
      switch (e.kind) {
        case "movedin":
          s = "Moved in.";
          break;
        case "throw":
          s = "Got thrown " + v + " pixels.";
          break;
        case "fall":
          s = "Fell " + v + " pixels.";
          break;
        case "found":
          {
            Treasure t = Treasure.Get(e.text);
            s = "Found: " + (t == null ? e.text : t.name) + ".";
            break;
          }
        case "climb":
          s = "Climbed " + v + (v == 1 ? " window." : " windows.");
          break;
        case "bar":
          s = "Sat on the chat bar" + (v > 1 ? " " + v + " times." : ".");
          break;
        case "pets":
          s = "Petted " + v + (v == 1 ? " time." : " times.");
          break;
        case "visit":
          s = "Clawd 2 came to visit.";
          break;
        case "done":
          s = "Claude finished " + v + (v == 1 ? " job." : " jobs.");
          break;
        case "home":
          s = "Built " + e.text + ".";
          break;
        case "xmas":
          s = "Christmas!";
          break;
        case "first":
          {
            string w = PetBrain.Did(e.text);
            s = char.ToUpperInvariant(w[0]) + w.Substring(1) + " for the first time.";
            break;
          }
        case "late":
          s = "Up late together, " + e.text + ".";
          break;
        default:
          s = e.text;
          break;
      }
      d[e.date].Add(s);
    }
    List<string[]> r = new List<string[]>();
    foreach (KeyValuePair<string, List<string>> k in d) {
      List<string> l = new List<string>();
      DateTime dt = D(k.Key);
      l.Add("Day " + ((int)(dt - born.Date).TotalDays + 1) + ", " + dt.ToString("ddd MMM d", Inv));
      l.AddRange(k.Value);
      r.Insert(0, l.ToArray());
    }
    return r;
  }

  // a new day: yesterday's counts become yesterday's story
  public bool Tick(DateTime local) {
    now = local;
    string d = D(local);
    if (d == lastDate) return false;
    bool first = lastDate == "";
    if (first) {
      born = local.Date;
      Note("movedin", "Moved in", 1);
    }
    today.Clear();
    lastDate = d;
    dirty = dayDue = true;
    if (!first) Bump("days", 1);
    return true;
  }

  // from the file, or from the best copy of it (clawd_pet_safe.cs). When it is there but nobody may read it now, he
  // remembers nothing this time and writes nothing over it either
  // "" = nothing there yet, or the file it came from
  public string From = "";
  void Load() {
    try {
      string src;
      bool shut;
      string txt = Safe.Read(path, delegate(string s) { return Js.Text(Js.Parse(s), "born", "") != ""; }, out src,
          out shut);
      if (src != path && Files.Exists(path)) try { Files.Copy(path, path + ".bad", true); } catch { }
      if (txt == null) {
        if (shut) path = null;
        return;
      }
      From = src;
      object o = Js.Parse(txt);
      born = D(Js.Text(o, "born", D(now)));
      if (born == DateTime.MinValue) born = now.Date;
      lastDate = Js.Text(o, "lastDate", "");
      object m = Js.Get(o, "mood");
      joy = Js.Num(m, "joy", joy);
      energy = Js.Num(m, "energy", energy);
      bond = Js.Num(m, "bond", bond);
      object n = Js.Get(o, "nature");
      bold = Js.Num(n, "bold", bold);
      mischief = Js.Num(n, "mischief", mischief);
      cuddly = Js.Num(n, "cuddly", cuddly);
      curious = Js.Num(n, "curious", curious);
      tidy = Js.Num(n, "tidy", tidy);
      Rd(Js.Get(o, "all"), all);
      Rd(Js.Get(o, "today"), today);
      Rd(Js.Get(o, "best"), best);
      Rd(Js.Get(o, "when"), when);
      Dictionary<string, object> kp = Js.Get(o, "keep") as Dictionary<string, object>;
      if (kp != null)
        foreach (KeyValuePair<string, object> k in kp) if (k.Value is string) keep[k.Key] = (string)k.Value;
      Dictionary<string, object> sd = Js.Get(o, "said") as Dictionary<string, object>;
      if (sd != null)
        foreach (KeyValuePair<string, object> k in sd) if (k.Value is double) said[k.Key] = (int)(double)k.Value;
      lastSeen = Js.Num(o, "lastSeen", 0);
      homeLevel = (int)Js.Num(o, "homeLevel", 0);
      homeX = Js.Num(o, "homeX", double.NaN);
      plant = (int)Js.Num(o, "plant", 0);
      planted = Js.Text(o, "planted", "");
      watered = Js.Text(o, "watered", "");
      favourite = Js.Text(o, "favourite", "");
      wasOut = Js.Flag(o, "out", false);
      findsRead = Js.Num(o, "findsRead", 0);
      Dictionary<string, object> f = Js.Get(o, "finds") as Dictionary<string, object>;
      if (f != null)
        foreach (KeyValuePair<string, object> k in f)
          if (Treasure.Get(k.Key) != null) {
            finds[k.Key] = k.Value as string;
            order.Add(k.Key);
          }
      List<object> l = Js.Get(o, "log") as List<object>;
      if (l != null)
        foreach (object x in l) {
          LifeEvent e = new LifeEvent();
          e.date = Js.Text(x, "d", "");
          e.kind = Js.Text(x, "k", "");
          e.text = Js.Text(x, "t", "");
          e.val = Js.Num(x, "v", 0);
          e.who = Js.Text(x, "w", "");
          if (e.date != "") log.Add(e);
        }
      l = Js.Get(o, "timers") as List<object>;
      if (l != null)
        foreach (object x in l) {
          PetTimer t = new PetTimer();
          t.start = Js.Num(x, "start", 0);
          t.end = Js.Num(x, "end", 0);
          t.name = Js.Text(x, "name", "");
          if (t.end > 0) timers.Add(t);
        }
    } catch {
    }
  }
  static void Rd(object o, Dictionary<string, double> to) {
    Dictionary<string, object> d = o as Dictionary<string, object>;
    if (d != null) foreach (KeyValuePair<string, object> k in d) if (k.Value is double) to[k.Key] = (double)k.Value;
  }
  static Dictionary<string, object> Wr(Dictionary<string, double> a) {
    Dictionary<string, object> d = new Dictionary<string, object>();
    foreach (KeyValuePair<string, double> k in a) d[k.Key] = k.Value;
    return d;
  }
  public string Json() {
    Dictionary<string, object> o = new Dictionary<string, object>();
    o["_help"] =
        "What the desktop Clawd remembers. To start over with a new Clawd delete all files whose name begins with pet_life.json (the others are copies, in case the computer crashes).";
    o["born"] = D(born);
    o["lastDate"] = lastDate;
    o["lastSeen"] = lastSeen;
    o["out"] = wasOut;
    Dictionary<string, object> m = new Dictionary<string, object>();
    m["joy"] = joy;
    m["energy"] = energy;
    m["bond"] = bond;
    o["mood"] = m;
    Dictionary<string, object> n = new Dictionary<string, object>();
    n["bold"] = bold;
    n["mischief"] = mischief;
    n["cuddly"] = cuddly;
    n["curious"] = curious;
    n["tidy"] = tidy;
    o["nature"] = n;
    o["homeLevel"] = (double)homeLevel;
    if (!double.IsNaN(homeX)) o["homeX"] = homeX;
    o["plant"] = (double)plant;
    o["planted"] = planted;
    o["watered"] = watered;
    o["favourite"] = favourite;
    o["findsRead"] = findsRead;
    Dictionary<string, object> f = new Dictionary<string, object>();
    foreach (string id in order) f[id] = finds[id];
    o["finds"] = f;
    o["all"] = Wr(all);
    o["today"] = Wr(today);
    o["best"] = Wr(best);
    o["when"] = Wr(when);
    Dictionary<string, object> kp = new Dictionary<string, object>();
    foreach (KeyValuePair<string, string> k in keep) kp[k.Key] = k.Value;
    o["keep"] = kp;
    Dictionary<string, object> sd = new Dictionary<string, object>();
    foreach (KeyValuePair<string, int> k in said) sd[k.Key] = (double)k.Value;
    o["said"] = sd;
    List<object> l = new List<object>();
    foreach (LifeEvent e in log) {
      Dictionary<string, object> x = new Dictionary<string, object>();
      x["d"] = e.date;
      x["k"] = e.kind;
      x["t"] = e.text;
      x["v"] = e.val;
      if (e.who != "") x["w"] = e.who;
      l.Add(x);
    }
    o["log"] = l;
    l = new List<object>();
    foreach (PetTimer t in timers) {
      Dictionary<string, object> x = new Dictionary<string, object>();
      x["start"] = t.start;
      x["end"] = t.end;
      x["name"] = t.name;
      l.Add(x);
    }
    o["timers"] = l;
    return Js.Str(o);
  }
  // now (it is on the disk when this comes back), or, while he is out, in a moment and on another thread
  public bool Save() {
    if (path == null) return false;
    bool day = dayDue;
    try {
      string j = Json();
      dayDue = dirty = false;
      if (Safe.Write(path, j, day)) return true;
    } catch {
    }
    if (day) dayDue = true;
    dirty = true;
    return false;
  }
  public void SaveSoon() {
    if (path == null) return;
    bool day = dayDue;
    string j;
    try {
      j = Json();
    } catch {
      return;
    }
    dayDue = dirty = false;
    Safe.Soon(path, j, day, delegate(bool ok) {
      if (ok) return;
      if (day) dayDue = true;
      dirty = true;
    });
  }
  public void ReadJson(string json) { }
  // treasures the two of them found on the place below the screen while nobody was up here
  public static string FromDeck(string kind) {
    int c = kind.IndexOf(':');
    string a = c < 0 ? kind : kind.Substring(0, c), b = c < 0 ? "" : kind.Substring(c + 1);
    if (a == "chest") return b == "key" ? "oldkey" : b;
    if (a == "fish")
      return b == "boot" ? "boot" : b == "key" ? "esc" : b == "duck" ? "duck" : b == "bottle" ? "bottle"
          : b == "crown" ? "trophy" : "fish";
    if (a == "ducks") return "duck";
    if (a == "giant") return "print";
    if (a.StartsWith("gift")) {
      string[] g = { "bauble", "bell", "mitten", "cane", "flake", "ginger" };
      int i;
      return int.TryParse(a.Substring(4), out i) && i >= 0 && i < g.Length ? g[i] : null;
    }
    return Treasure.Get(a) != null ? a : null;
  }
}
