// Clawd the desktop pet: what they say. Every line belongs to a situation (@key) and to one of the two: 1 = the tall-eyed
// Clawd (brave, curious, counts things, has theories), 2 = the squinty one (dry, cosy, always hungry, secretly soft), 0 = either.
// A line:   who[dNN][checks][:gesture] the words
//     1 ding dong!            2[late] at this hour?            1[act=cocoa,!hat]:nod mind the cup            1d30 a whole month
//   dNN = only from day NN on.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;

// kind: 0 = always fits, 1 = about how things are, 2 = about this very moment
class VLine {
  public int who, day, kind;
  public string text, key, ges;
  public string[] chk = NONE;
  public uint hash;
  public static readonly string[] NONE = new string[0];
}
class Chat {
  public string name;
  public bool big, film;
  public string[] chk = VLine.NONE;
  public int day, kind;
  public uint hash;
  public readonly List<VLine> l = new List<VLine>();
}

static partial class Voice {
  // Bad: what could not be read (the test wants none)
  static Dictionary<string, List<VLine>> by;
  static readonly List<Chat> chats = new List<Chat>(), talks = new List<Chat>(), calls = new List<Chat>(), flung =
      new List<Chat>(), carols = new List<Chat>();
  public static int Count;
  public static readonly List<string> Bad = new List<string>();
  static string[] Checks(string s) {
    List<string> r = new List<string>();
    foreach (string x in s.Split(',')) if (x.Trim() != "") r.Add(x.Trim());
    return r.ToArray();
  }
  static string[] Join(string[] a, string[] b) {
    if (a.Length == 0) return b;
    if (b.Length == 0) return a;
    List<string> r = new List<string>(a);
    foreach (string x in b) if (!r.Contains(x)) r.Add(x);
    return r.ToArray();
  }
  // the front of a line: "1", "2d30", "1[late,!hat]:nod"
  static VLine Head(string h) {
    VLine v = new VLine();
    if (h.Length == 0 || h[0] < '0' || h[0] > '2') return null;
    v.who = h[0] - '0';
    int i = 1;
    if (i < h.Length && h[i] == 'd') {
      int j = ++i;
      while (j < h.Length && char.IsDigit(h[j])) j++;
      if (j == i) return null;
      v.day = int.Parse(h.Substring(i, j - i));
      i = j;
    }
    if (i < h.Length && h[i] == '[') {
      int j = h.IndexOf(']', i);
      if (j < 0) return null;
      v.chk = Checks(h.Substring(i + 1, j - i - 1));
      i = j + 1;
    }
    if (i < h.Length && h[i] == ':') {
      v.ges = h.Substring(i + 1);
      i = h.Length;
      if (v.ges == "") return null;
    }
    return i == h.Length ? v : null;
  }
  // the words without commas and capitals, so "hey!" is "hey"
  public static uint Hash(string s) {
    uint h = 2166136261;
    foreach (char c in s.ToLowerInvariant())
      if (char.IsLetterOrDigit(c) || c == '{' || c == '}') {
        h ^= c;
        h *= 16777619;
      }
    return h;
  }
  static int Kind(string[] chk) {
    int k = 0;
    foreach (string c in chk) k = Math.Max(k, PetBrain.Moment(c) ? 2 : 1);
    return k;
  }
  // clawd_pet_lines2.cs
  static partial void MoreLines();
  static void Read(string all) {
    string key = "";
    string[] also = VLine.NONE;
    Chat chat = null;
    bool sit = false;
    foreach (string raw in all.Replace("\r", "").Split('\n')) {
      string l = raw.Trim();
      if (l == "" || l[0] == '#') continue;
      if (l.StartsWith("@@")) {
        chat = new Chat();
        string h = l.Substring(2);
        int b = h.IndexOf('[');
        if (b > 0) {
          chat.chk = Checks(h.Substring(b + 1).TrimEnd(']'));
          h = h.Substring(0, b);
        }
        int c = h.IndexOf(':');
        sit = c > 0;
        string sort = sit ? h.Substring(0, c).Trim() : "";
        chat.big = sort == "talk";
        if (sit) h = h.Substring(c + 1);
        chat.name = h.Trim();
        chat.hash = Hash(chat.name);
        chat.kind = Kind(chat.chk);
        (sort == "call" ? calls : sort == "flung" ? flung : sort == "carol" ? carols : sort == "pixel" ? pixels
            : sort == "film" ? films : sit ? talks : chats).Add(chat);
        continue;
      }
      if (chat != null && sit && (l == "~" || l == "~~")) {
        VLine p = new VLine();
        p.text = l;
        p.key = "chat";
        chat.l.Add(p);
        continue;
      }
      if (l[0] == '@') {
        chat = null;
        also = VLine.NONE;
        key = l.Substring(1);
        if (!by.ContainsKey(key)) by[key] = new List<VLine>();
        continue;
      }
      if (l[0] == '%') {
        also = Checks(l.Substring(1));
        continue;
      }
      int sp = l.IndexOf(' ');
      VLine v = sp < 0 ? chat != null && sit ? Head(l) : null : Head(l.Substring(0, sp));
      if (v == null || sp < 0 && v.ges == null) {
        Bad.Add(key + ": " + l);
        continue;
      }
      v.text = sp < 0 ? "" : l.Substring(sp + 1).Trim();
      v.hash = Hash(v.text);
      if (sp >= 0) Count++;
      if (chat != null) {
        v.key = "chat";
        chat.l.Add(v);
        continue;
      }
      v.chk = Join(also, v.chk);
      v.kind = Kind(v.chk);
      v.key = key;
      by[key].Add(v);
    }
  }
  static void Init() {
    if (by != null) return;
    by = new Dictionary<string, List<VLine>>();
    foreach (string all in new string[] { TOYS1, TOYS2, TOYS3, TOYS4, TOYS5, TOYS6, TOYS7, TOYS8, TOYS9, LEFT, GONE,
        TOYPICS, NUKE1, NUKE2, BALL, BAR, PERCH, DRAGS, ROPES, BALL2, THROWN1, TRIPS, TRIPS2, CLICKS1, CLICKS2, PETS,
        IDLE1, IDLE2, CALM, CALM1, ACTS1, ACTW1, ACTW2, ACTW3, ACTW4, ACTW5, CALLS1, ACTS2, EVENTW1, RAREW1, MEMW1,
        NAMES1, DUO1, DUOW1, DUOW2, DUOW3, CHATS, TALKS, SHORT1, SHORT2, TALK1, TALK2, TALK3, TALK4, TALK5, XMASW1,
        PIXEL, TRAVEL, FILM1, FILM2, FILM3 })
      Read(all);
    MoreLines();
  }
  public static List<VLine> For(string key) {
    Init();
    List<VLine> l;
    return by.TryGetValue(key, out l) ? l : null;
  }
  public static IEnumerable<string> Keys {
    get {
      Init();
      return by.Keys;
    }
  }
  // the little ones, from seat to seat
  public static List<Chat> Chats {
    get {
      Init();
      return chats;
    }
  }
  // @@call:name, his side of a phone call (clawd_pet_quiet.cs)
  public static List<Chat> Calls {
    get {
      Init();
      return calls;
    }
  }
  // @@flung:name, a few words when one of them was thrown a lot (clawd_pet_records.cs)
  public static List<Chat> Flung {
    get {
      Init();
      return flung;
    }
  }
  // @@carol:name, a Christmas song in turns (clawd_pet_xmas.cs)
  public static List<Chat> Carols {
    get {
      Init();
      return carols;
    }
  }
  // the two of them side by side
  public static List<Chat> Talks {
    get {
      Init();
      return talks;
    }
  }

  const string BALL = @"
@held
1 where are we going?
1 I can see everything
1 higher!
1 I'm ready
2 put me down gently
2 oh, we're doing this
2 I was comfortable
2 mind the legs
2 fine, carry me
@held.shaken
1 stop the ride
1 which way is up?
2 I just ate
2 I'm going to be sick
@throw.soft
1 whee!
1 hoopla!
1 further!
2 oh. air
2 that was gentle
@throw.hard
1 WHEEEEE!
1 I'm FLYING!
1 yesssss
1 look at meee
2 AAAAAAA
2 not the face!
2 I KNEW it
2 whyyyy
@bounce.many
1 {n} bounces!
1 I counted {n}!
2 that was {n} too many
2 {n}, I felt every one
@bounce.far
1 other screen!
1 I went next door!
2 where am I now?
2 great, the far side
@ball.done
1 again! again!
1 my theory: more speed
2 don't tell anyone I liked that
2 everything is still attached
2 I'm fine, thanks for asking
2 that was... ok
@ball.often
1 one more? please?
1 I could do this all day
1 I think I'm getting rounder
2 I live here, you know
2 is this my job now?
2 ok, last one, I mean it
@ball.soft
1 soft landing!
1 easy
2 much better
2 see, that was nice
@caught
1 you got me!
1 nice catch!
1 good hands!
2 oh thank you
2 took you long enough
2 nice, now down please
@caught.streak
1 {n} in a row!
1 {n}! don't drop me!
2 {n} catches, stop counting
2 {n}, now you're showing off
@caught.record
1 {n}! a new record!
2 {n}, a record, may I go?
";
}

partial class PetBrain {
  // what this Clawd says in this situation, or null when there is nothing that is true, fits and has not been said lately
  public string Line(Buddy b, string key) {
    VLine v = Words.Pick(this, b, key, null);
    return v == null ? null : Keep(b, v, Fill(b, v.text, null, null));
  }
  // a line handed out as plain text is only used up once it really appears in a bubble (Say tells)
  string keptText;
  VLine kept;
  Buddy keptBy;
  public string Keep(Buddy b, VLine v, string text) {
    kept = v;
    keptBy = b;
    keptText = text;
    return text;
  }
  public void Shown(Buddy b, string text) {
    if (kept != null && keptBy == b && (object)keptText == (object)text)
      Words.Said(b.who, kept.key, kept.hash, tNow, kept.text);
    kept = null;
  }
}

partial class Buddy {
  // 1 = tall eyes, 2 = squinty: who it is, wherever it stands
  public int who = 1;
  public bool SayV(string key) { return SayV(key, 0, null, null); }
  public bool SayV(string key, int style) { return SayV(key, style, null, null); }
  public bool SayV(string key, int style, object n) { return SayV(key, style, n, null); }
  public bool SayV(string key, int style, object n, string x) {
    if (!K.C.talk && style != 1) return false;
    VLine v = K.Words.Pick(K, this, key, null);
    return v != null && SayLine(v, style, n, x);
  }
  public bool SayLine(VLine v, int style, object n, string x) {
    return Say(K.Keep(this, v, K.Fill(this, v.text, n, x)), style);
  }
}
