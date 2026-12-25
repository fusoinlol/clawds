// Clawd the desktop pet: the bag of words. Which line comes next, for each of the two and each situation, so that nothing comes
// back too soon, also not after a restart.
//   - Every line of a group has its turn before any of them comes back: the bag is only filled again when it is empty.
//   - And never one of the last 60 lines this Clawd said, or the last 60 they said together. Is there nothing else left, then he
//     says nothing (the caller lets him nod, wiggle or make a sound).
//   - A line that is about right now (first touch today, just woken) goes before one that always fits; two lines about the same
//     thing do not follow each other.
//   - Only a line that really appeared in a bubble counts as said.
// Kept in the data folder, pet_words.txt: one short row for each line said, with a number that stands for the line.
// Nothing about the owner, and never anything he typed. Rows that got damaged (power cut) are skipped.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class WordBag {
  public const int REST = 60;
  const int KEEP = 420;
  const string TOP =
      "# Which lines the desktop Clawds said last, so that none comes back too soon. Delete this file to start over.";
  struct Row {
    public int who;
    public uint h;
  }
  // Fresh = there was no file yet
  readonly string path;
  readonly Dictionary<string, int> round = new Dictionary<string, int>();
  readonly List<Row> last = new List<Row>();
  readonly List<string> texts = new List<string>();
  int rows;
  public bool Fresh;
  static CultureInfo Inv { get { return CultureInfo.InvariantCulture; } }
  static string Id(int who, string key, uint h) {
    return who.ToString(Inv) + " " + key + " " + h.ToString("x8", Inv);
  }

  public WordBag(string path) {
    this.path = path;
    if (path == null) return;
    Fresh = !Files.Exists(path) && !Files.Exists(path + ".bak");
    if (!Fresh) Load();
  }
  void Load() {
    try {
      string f = Files.Exists(path) ? path : path + ".bak";
      foreach (string l in Files.ReadLines(f)) Read(l);
      if (round.Count == 0 && f == path && Files.Exists(path + ".bak"))
        foreach (string l in Files.ReadLines(path + ".bak")) Read(l);
      if (rows > 600 && rows > round.Count * 3) Pack();
    } catch {
    }
  }
  void Read(string l) {
    if (l.Length < 12 || l[0] == '#' || l.IndexOf('\0') >= 0) return;
    string[] a = l.Split(' ');
    int w, r;
    uint h;
    if (a.Length != 5 || a[4] == "" || !int.TryParse(a[1], NumberStyles.None, Inv, out w) || w < 1 || w > 2
        || !int.TryParse(a[2], NumberStyles.None, Inv, out r) || r < 1 || a[3].Length != 8
        || !uint.TryParse(a[3], NumberStyles.HexNumber, Inv, out h))
      return;
    string id = Id(w, a[4], h);
    int o;
    if (!round.TryGetValue(id, out o) || r > o) round[id] = r;
    Remember(a[4] == "chat" ? 0 : w, h);
    rows++;
  }
  void Remember(int who, uint h) {
    Row r = new Row();
    r.who = who;
    r.h = h;
    last.Add(r);
    if (last.Count > KEEP * 2) last.RemoveRange(0, last.Count - KEEP);
  }
  // keeps the newest row of every line and drops the rest
  void Pack() {
    try {
      string[] all = Files.ReadLines(path);
      HashSet<string> seen = new HashSet<string>();
      List<string> keep = new List<string>();
      for (int i = all.Length - 1; i >= 0; i--) {
        string[] a = all[i].Split(' ');
        if (all[i].StartsWith("#") || a.Length != 5 || all[i].IndexOf('\0') >= 0) continue;
        if (seen.Add(a[1] + " " + a[3] + " " + a[4])) keep.Add(all[i]);
      }
      keep.Add(TOP);
      keep.Reverse();
      if (Safe.Write(path, string.Join("\n", keep.ToArray()) + "\n")) rows = keep.Count - 1;
    } catch {
    }
  }
  public int Round(int who, string key, uint h) {
    int r;
    return round.TryGetValue(Id(who, key, h), out r) ? r : 0;
  }
  // said within the last 60, by this one or by the two of them together
  // who 0 = a little chat began: that is no line of his
  public bool Lately(int who, uint h) {
    int own = 0, all = 0;
    for (int i = last.Count - 1; i >= 0 && own < REST; i--) {
      if (last[i].who > 0) {
        all++;
        if (last[i].who == who) own++;
        else if (all > REST) continue;
      }
      if (last[i].h == h) return true;
    }
    return false;
  }
  // the round each group was in when its line was picked
  readonly Dictionary<string, int> now = new Dictionary<string, int>();
  // for the tests
  public Action<int, string, uint> Heard;
  public void Said(int who, string key, uint h, double at, string text) {
    if (Heard != null) Heard(who, key, h);
    int r;
    if (!now.TryGetValue(who + " " + key, out r)) r = Round(who, key, h) + 1;
    r = Math.Max(1, Math.Max(r, Round(who, key, h)));
    round[Id(who, key, h)] = r;
    Remember(key == "chat" ? 0 : who, h);
    if (text != null) {
      texts.Add(text);
      if (texts.Count > 6) texts.RemoveAt(0);
    }
    if (path == null) return;
    rows++;
    // the line break comes first: a row that was cut off never spoils the next one
    try {
      bool head = !Files.Exists(path);
      Files.Append(path, (head ? TOP + "\n" : "") + "\n" + ((long)at).ToString(Inv) + " " + who + " " + r + " " +
          h.ToString("x8", Inv) + " " + key);
    } catch {
    }
  }
  // lines said before there was a bag count as said once
  public void Seed(int who, string key, uint h) {
    string id = Id(who, key, h);
    if (!round.ContainsKey(id)) round[id] = 1;
  }

  static readonly HashSet<string> plain = new HashSet<string>(new string[] { "that", "this", "with", "what", "have",
      "your", "here", "there", "from", "just", "like", "been", "they", "them", "then", "when", "were", "will",
      "would", "could", "should", "about", "again", "still", "more", "very", "than", "only", "into", "over", "know",
      "some", "where", "which", "does", "done", "doing" });
  static bool Alike(string a, string b) {
    foreach (string w in Words(a)) if (Words(b).Contains(w)) return true;
    return false;
  }
  public static HashSet<string> Words(string t) {
    HashSet<string> r = new HashSet<string>();
    StringBuilder b = new StringBuilder();
    foreach (char c in (t + " ").ToLowerInvariant()) {
      if (char.IsLetter(c)) {
        b.Append(c);
        continue;
      }
      if (c == '\'') continue;
      string w = b.ToString();
      b.Length = 0;
      if (w.EndsWith("s") && w.Length > 4) w = w.Substring(0, w.Length - 1);
      if (w.Length >= 4 && !plain.Contains(w)) r.Add(w);
    }
    return r;
  }
  bool LikeLast(string t) {
    foreach (string x in texts) if (Alike(t, x)) return true;
    return false;
  }

  // the next line for this Clawd in this situation, or null. "also" = anything more it has to be
  public VLine Pick(PetBrain K, Buddy b, string key, Predicate<VLine> also) {
    List<VLine> l = Voice.For(key);
    if (l == null) {
      K.Log("NO LINES " + key);
      return null;
    }
    int day = K.LifeOn ? K.Life.Day : 1, top = 0;
    List<VLine> can = new List<VLine>();
    foreach (VLine v in l)
      if ((v.who == 0 || v.who == b.who) && day >= v.day && K.True(b, v.chk) && !K.TooManyNames(v.text)
          && !K.Film.Odd(v.text) && (also == null || also(v))) {
        can.Add(v);
        top = Math.Max(top, Round(b.who, key, v.hash));
      }
    List<VLine> use = new List<VLine>();
    foreach (VLine v in can) if (Round(b.who, key, v.hash) < top && !Lately(b.who, v.hash)) use.Add(v);
    int turn = top;
    if (use.Count == 0) {
      turn = top + 1;
      foreach (VLine v in can) if (!Lately(b.who, v.hash)) use.Add(v);
    }
    if (use.Count == 0) return null;
    now[b.who + " " + key] = turn;
    // now and then on purpose one with a name, else they would hardly ever come
    if (K.NameDue) {
      List<VLine> named = use.FindAll(delegate(VLine v) { return PetBrain.HasName(v.text); });
      if (named.Count > 0) use = named;
    }
    return Best(use, K.rnd, delegate(VLine v) { return v.kind; }, delegate(VLine v) { return v.text; });
  }
  // what is about this very moment first, then what is about how things are, and not two alike in a row
  T Best<T>(List<T> use, Random rnd, Func<T, int> kind, Func<T, string> text) {
    List<T>[] k = { new List<T>(), new List<T>(), new List<T>() };
    foreach (T v in use) k[kind(v)].Add(v);
    List<T> c = k[2].Count > 0 && (rnd.NextDouble() < 0.85 || k[0].Count + k[1].Count == 0) ? k[2] : k[1].Count > 0
        && (rnd.NextDouble() < 0.35 || k[0].Count == 0) ? k[1] : k[0].Count > 0 ? k[0] : use;
    List<T> other = new List<T>();
    foreach (T v in c) if (!LikeLast(text(v))) other.Add(v);
    if (other.Count > 0) c = other;
    return c[rnd.Next(c.Count)];
  }
  // the next chat between the two: the same rules, the rest is measured in chats (never one of the last 30 of them)
  readonly List<uint> chatsLast = new List<uint>();
  public Chat PickChat(PetBrain K, Predicate<Chat> also) {
    int day = K.LifeOn ? K.Life.Day : 1, top = 0;
    List<Chat> can = new List<Chat>();
    foreach (Chat c in Voice.Chats)
      if (day >= c.day && K.True(K.A, c.chk) && !K.TooManyNames(c) && (also == null || also(c))) {
        can.Add(c);
        top = Math.Max(top, Round(1, "chat", c.hash));
      }
    List<Chat> use = new List<Chat>();
    foreach (Chat c in can) if (Round(1, "chat", c.hash) < top && !Lately(1, c.hash)) use.Add(c);
    int turn = top;
    if (use.Count == 0) {
      turn = top + 1;
      foreach (Chat c in can) if (!Lately(1, c.hash)) use.Add(c);
    }
    if (use.Count == 0) return null;
    now["1 chat"] = turn;
    return Best(use, K.rnd, delegate(Chat c) { return c.kind; }, delegate(Chat c) { return c.l[0].text; });
  }
}

partial class PetBrain {
  // The real pet keeps his bag on disk. What he said before there was a bag (pet_life.json remembers those lines) counts as said once.
  public void WordsFrom(string path) {
    Words = new WordBag(path);
    if (!Words.Fresh || !LifeOn) return;
    foreach (string k in Life.said.Keys) {
      int i = k.IndexOf('/');
      List<VLine> l = i < 1 ? null : Voice.For(k.Substring(0, i));
      if (l == null) continue;
      string t = k.Substring(i + 1);
      foreach (VLine v in l)
        if (v.text == t) for (int w = 1; w <= 2; w++) if (v.who == 0 || v.who == w) Words.Seed(w, v.key, v.hash);
    }
  }
}
