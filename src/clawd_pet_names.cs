// Clawd the desktop pet: their names. The tall-eyed one (1) is Peepers, the one with the > < eyes (2) is Squinty.
// In the lists the names stand as they are; whoever has other names in settings.json (name1, name2) hears those. Inside the code they stay 1 and 2.
// How often: at most one line in nine has a name in it, never two in a row, and their own name only to introduce
// themselves, a few times in the first days ([intro]).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Text.RegularExpressions;

partial class PetCfg {
  public string name1 = NAME1, name2 = NAME2;
  public const string NAME1 = "Peepers", NAME2 = "Squinty";
  public string NameOf(int who) { return who == 2 ? name2 : name1; }
  static string Word(string s, string key, string def) {
    Match m = Regex.Match(s, "\"" + key + "\"\\s*:\\s*\"([^\"\\\\{}]{1,14})\"");
    return m.Success && m.Groups[1].Value.Trim() != "" ? m.Groups[1].Value.Trim() : def;
  }
  void ReadNames(string t) {
    name1 = Word(t, "name1", NAME1);
    name2 = Word(t, "name2", NAME2);
    ReadOwner(t);
  }
}

partial class PetBrain {
  // so many lines without a name between two that have one
  const int APART = 8;
  int sinceName = APART;
  public static bool HasName(string t) {
    return t.IndexOf(PetCfg.NAME1, StringComparison.OrdinalIgnoreCase) >= 0
        || t.IndexOf(PetCfg.NAME2, StringComparison.OrdinalIgnoreCase) >= 0;
  }
  public bool NameNow { get { return sinceName >= APART; } }
  public bool NameDue { get { return sinceName >= 2 * APART && rnd.NextDouble() < 0.2; } }
  public bool TooManyNames(string t) { return !NameNow && HasName(t); }
  public bool TooManyNames(Chat c) {
    if (NameNow) return false;
    foreach (VLine v in c.l) if (HasName(v.text)) return true;
    return false;
  }
  // they introduce themselves six times in all, hours apart
  public bool Intro { get { return LifeOn && Life.Get("intro") < 6 && tNow - When("act:intro") > 7200; } }
  // only the tests listen
  public System.Collections.Generic.List<string> spoken;
  void NameSaid(Buddy b, string t) {
    if (spoken != null) spoken.Add(b.who + " " + t);
    if (!HasName(t)) {
      sinceName++;
      return;
    }
    sinceName = 0;
    if (t.IndexOf(b.who == 1 ? PetCfg.NAME1 : PetCfg.NAME2, StringComparison.OrdinalIgnoreCase) >= 0 && LifeOn) {
      Life.Bump("intro", 1);
      SetWhen("act:intro", tNow);
    }
  }
  public string Named(string t) {
    if (C.name1 != PetCfg.NAME1) t = t.Replace(PetCfg.NAME1, C.name1);
    if (C.name2 != PetCfg.NAME2) t = t.Replace(PetCfg.NAME2, C.name2);
    return Owner.In(t, C.owner);
  }
}
