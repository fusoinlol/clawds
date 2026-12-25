// Clawd the desktop pet, the toy box: the file with the things they have made (clawd_pet_made.cs): pet_works.txt beside pet_toys.txt.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

partial class ToyBox {
  public partial class Gallery {
    bool shut;
    double saveAt, tryAt;
    string dayDone = "";
    public string Path1 {
      get { return X.Path0 != null ? X.Path0 + ".works" : Path.Combine(PetCfg.Dir, "pet_works.txt"); }
    }
    static string Crc(string s) {
      uint h = 2166136261;
      unchecked {
        foreach (char c in s) {
          h ^= c;
          h *= 16777619;
        }
      }
      return h.ToString("x8");
    }
    static string Sealed(string s) { return s + " #" + Crc(s) + "\n"; }
    static string Open(string l) {
      int i = l.LastIndexOf(" #");
      return i > 0 && l.Substring(i + 2).Trim() == Crc(l.Substring(0, i)) ? l.Substring(0, i) : null;
    }
    string Line(Work w) {
      if (w.mon != null && w != drag && w.fallAt < 0) Note(w);
      bool his = w.by != null;
      return string.Join(" ", new string[] { "w", w.id, w.kind, w.who.ToString(Inv), w.day, w.home, F(w.rx), his
          ? "0" : F(w.up), his ? "0" : F(w.a0), w.n.ToString(Inv), w.frame.ToString(Inv), w.face.ToString(Inv),
          w.hand ? "1" : "0", w.loose || his ? "1" : "0", F(w.soot), D0(w.madeAt), D0(w.lookedAt), w.art,
          w.rows == "" ? "-" : w.rows });
    }
    static Work Parse(string l) {
      string[] a = l.Split(' ');
      if (a[0] != "w" || a.Length < 19) return null;
      Work w = new Work();
      w.id = a[1];
      w.kind = a[2];
      w.who = (int)N(a[3]) == 1 ? 1 : 2;
      w.day = a[4];
      w.home = a[5];
      w.rx = N(a[6]);
      w.up = Math.Max(0, N(a[7]));
      w.a0 = N(a[8]);
      w.n = (int)N(a[9]);
      w.frame = (int)N(a[10]);
      w.face = N(a[11]) < 0 ? -1 : 1;
      w.hand = a[12] == "1";
      w.loose = a[13] == "1";
      w.soot = Cl(N(a[14]), 0, 1);
      w.madeAt = Nd(a[15]);
      w.lookedAt = Nd(a[16]);
      w.art = a[17];
      w.rows = a[18] == "-" ? "" : a[18];
      return w;
    }
    string Text() {
      StringBuilder b = new StringBuilder("works 1 " + all.Count.ToString(Inv) + "\n");
      foreach (Work w in all) b.Append(Sealed(Line(w)));
      for (int i = Math.Max(0, gone.Count - 600); i < gone.Count; i++) b.Append(Sealed("x " + gone[i]));
      foreach (KeyValuePair<string, float[]> c in chat)
        b.Append(Sealed("c " + c.Key + " " + F(c.Value[0]) + " " + F(c.Value[1])));
      string s = b.ToString();
      return s + "end " + Crc(s) + "\n";
    }
    static bool Whole(string x) {
      if (!x.StartsWith("works 1 ")) return false;
      int i = x.LastIndexOf("\nend ");
      return i > 0 && x.Substring(i + 5) == Crc(x.Substring(0, i + 1)) + "\n";
    }
    // now: it is on the disk when this comes back. made: something new is in the list or something has left it, that is not put off
    public void Save(bool now, bool made) {
      dirty = false;
      if (X.NoDisk) return;
      if (shut) {
        dirty = true;
        saveAt = K.tNow + 1;
        return;
      }
      saveAt = K.tNow + 4;
      try {
        string f = Path1, x = Text(), day = K.W.Local.ToString("yyyy-MM-dd", Inv);
        bool first = day != dayDone;
        dayDone = day;
        Files.MakeHome();
        if (now) {
          if (!Safe.Write(f, x, first)) dirty = true;
        } else
          Safe.Soon(f, x, first, delegate(bool ok) { if (!ok) dirty = true; });
      } catch (Exception e) {
        dirty = true;
        X.Tell("pieces not saved " + e.Message);
      }
    }
    public void Load() {
      if (X.NoDisk) return;
      string f = Path1;
      List<string> from = new List<string>();
      bool any = false, whole = false;
      shut = false;
      foreach (string p in Safe.Copies(f)) {
        if (!Files.Exists(p)) continue;
        any = true;
        string x;
        try {
          x = Files.Read(p);
        } catch (Exception) {
          shut = true;
          tryAt = K.tNow + 3;
          K.Log("the pieces cannot be read now");
          return;
        }
        if (from.Count == 0 && Whole(x)) {
          from.Add(x);
          whole = true;
          break;
        }
        from.Add(x);
      }
      if (!any) return;
      HashSet<string> off = new HashSet<string>(gone), have = new HashSet<string>();
      foreach (Work w in all) have.Add(w.id);
      List<Work> got = new List<Work>();
      List<string> lines = new List<string>();
      foreach (string x in from)
        foreach (string l in x.Split('\n')) {
          string o = Open(l);
          if (o != null) lines.Add(o);
        }
      foreach (string l in lines) {
        string[] a = l.Split(' ');
        if (a[0] == "x" && a.Length > 1) {
          if (off.Add(a[1])) gone.Add(a[1]);
        } else if (a[0] == "c" && a.Length > 3 && !chat.ContainsKey(a[1])) chat[a[1]] = new float[] { N(a[2]), N(a[3]) };
      }
      foreach (string l in lines) {
        Work w = l.StartsWith("w ") ? Parse(l) : null;
        if (w != null && !off.Contains(w.id) && have.Add(w.id)) got.Add(w);
      }
      if (!whole) {
        string a = null;
        foreach (string p in Safe.Copies(f)) if (a == null && Files.Exists(p)) a = p;
        try {
          Files.Copy(a, f + ".hurt-" + DateTime.UtcNow.Ticks.ToString("x"), false);
        } catch {
        }
        X.Tell("pieces: the file was damaged, " + got.Count + " found again");
        dirty = true;
      }
      all.InsertRange(0, got);
      had.Clear();
      foreach (Mon m in K.mons) had.Add(m);
      foreach (Work w in got)
        try {
          Put(w);
        } catch (Exception e) {
          w.mon = null;
          w.still = false;
          X.Tell("a piece cannot be shown " + e.Message);
        }
      stale = true;
      K.Log("pieces back " + got.Count);
    }
  }
}
