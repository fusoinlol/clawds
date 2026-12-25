// Clawds: where things are kept, what is switched on, and the owner's name in what they say.
// Everything they remember is in one folder: %LOCALAPPDATA%\Clawds (or the folder in the variable CLAWDS_DATA, for tests).
// Old C# (the compiler that comes with Windows, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

static class Place {
  public static string Data { get { return Files.Home; } }
  public static string Of(string name) { return Path.Combine(Data, name); }
  // one name for each data folder, so that a test in another folder disturbs nobody
  public static string Lock(string what) {
    uint h = 2166136261;
    foreach (char c in Path.GetFullPath(Data).ToLowerInvariant()) h = unchecked((h ^ c) * 16777619);
    return "Local\\Clawds." + what + "." + h.ToString("x8", CultureInfo.InvariantCulture);
  }
  static PetCfg cfg;
  static DateTime at;
  // settings.json, read again every four seconds: system/Allowed.cs asks here
  public static PetCfg Settings {
    get {
      if (cfg == null || (DateTime.UtcNow - at).TotalSeconds > 4 || at > DateTime.UtcNow) {
        cfg = PetCfg.Load();
        at = DateTime.UtcNow;
      }
      return cfg;
    }
  }
}

// which screen they come up on
class Cfg {
  public int monitor = -1;
  public float x = -1, bottom = 0, u = 4;
  public bool cal;
  public static Cfg Load() {
    Cfg c = new Cfg();
    c.monitor = Place.Settings.monitor;
    return c;
  }
}

partial class PetCfg {
  public string owner = "", toyKey = "Ctrl+Alt+F8";
  public int monitor = -1;
  void ReadOwner(string t) {
    Match m = Regex.Match(t, "\"owner\"\\s*:\\s*\"([^\"\\\\]*)\"");
    if (m.Success) owner = Owner.Clean(m.Groups[1].Value);
    m = Regex.Match(t, "\"toyBoxKey\"\\s*:\\s*\"([^\"\\\\]{0,40})\"");
    if (m.Success) toyKey = m.Groups[1].Value.Trim();
  }
}

// In the lists of lines #me stands for the owner. With a name they say it. Without one, "hi #me!" is "hi!", "#me? is that you?" is
// "hello? is that you?", and everywhere else he is "our human".
static class Owner {
  public const char MARK = '\u0001';
  // which video it is, without its title: only to notice that another one began
  public static string Mark(string title) {
    return MARK + title.GetHashCode().ToString(CultureInfo.InvariantCulture);
  }
  public static string Clean(string s) {
    s = Regex.Replace(s == null ? "" : s, @"[^\p{L}\p{M}\p{Nd} .'\-]", "");
    s = Regex.Replace(s, @"\s+", " ").Trim();
    return s.Length > 16 ? s.Substring(0, 16).Trim() : s;
  }
  public static string In(string t, string name) {
    if (t == null || t.IndexOf('#') < 0) return t;
    if (!string.IsNullOrEmpty(name)) return t.Replace("#me", name).Replace("#ME", name.ToUpperInvariant());
    t = t.Replace("#ME", "#me");
    t = Regex.Replace(t, @"(^|[.!?] )#me([!?.,])", delegate(Match m) {
      string p = m.Groups[2].Value;
      return m.Groups[1].Value + (p == "?" ? "hello?" : p == "!" ? "hey!" : p == "." ? "hey." : "hey,");
    });
    t = Regex.Replace(t, @"\b(hi|hello|hey|bye|morning|evening|afternoon|ahoy) #me\b(?!')", "$1",
        RegexOptions.IgnoreCase);
    t = Regex.Replace(t, @", #me(?=[.!?,~]|$)", "");
    return t.Replace("#me", "our human");
  }
}

partial class Buddy {
  public float SX { get { return sX; } }
  public float SY { get { return sY; } }
}

partial class PetBrain {
  public Buddy Who(int n) { return A.who == n ? A : B; }
  // one of them goes home, the other one stays
  void HomeOne(int who) {
    Buddy b = A.who == who ? A : B;
    if (leaving || !b.Out) return;
    if (!Other(b).Out) {
      Leave(true);
      return;
    }
    LetGoOfCursor(null, "home");
    PanelClose();
    Box.Close();
    if (duo != null) EndDuo();
    CalmOver("called home");
    Depart(b, PickDown(b, true), true, 0, true);
  }
}
