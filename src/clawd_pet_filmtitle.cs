// Clawd the desktop pet: movie night, what they may know of the film.
//   Only the title of the YouTube video that runs in the front browser window, out of that window's own title, only while they watch it.
//   A window title that is not a YouTube video's is dropped at once: nothing of it is kept, looked at or told. Private windows: never.
//   It stays in memory as long as the film runs. It is not saved, not logged, not sent anywhere, and no debug print shows it.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;

static class FilmTitle {
  // how each browser signs its windows. A private window signs differently ("... Private Browsing", "(Incognito)",
  // "[InPrivate]"), so it never ends like this
  static readonly string[][] SIGN = { new string[] { "firefox", " \u2014 Mozilla Firefox", " - Mozilla Firefox" },
      new string[] { "chrome", " - Google Chrome" }, new string[] { "brave", " - Brave" },
      new string[] { "msedge", " - Microsoft\u200b Edge", " - Microsoft Edge" },
      new string[] { "vivaldi", " - Vivaldi" } };
  static readonly string[] SECRET = { "Private Browsing", "Incognito", "InPrivate", "(Private)" };
  public static bool Browser(string prog) {
    foreach (string[] s in SIGN) if (s[0] == prog) return true;
    return false;
  }
  // null = no film (another page, the start page of YouTube, a private window, another program)
  public static string Of(string prog, string window) {
    if (window == null || prog == null) return null;
    string t = null;
    foreach (string[] s in SIGN)
      if (s[0] == prog)
        for (int i = 1; i < s.Length && t == null; i++)
          if (window.EndsWith(s[i], StringComparison.Ordinal)) t = window.Substring(0, window.Length - s[i].Length);
    if (t == null) return null;
    const string YT = " - YouTube";
    if (!t.EndsWith(YT, StringComparison.Ordinal)) return null;
    foreach (string s in SECRET)
      if (window.IndexOf(s, t.Length, StringComparison.OrdinalIgnoreCase) >= 0) return null;
    t = t.Substring(0, t.Length - YT.Length).Trim();
    // "(3) " = three messages wait
    if (t.Length > 3 && t[0] == '(') {
      int k = 1;
      while (k < t.Length && (char.IsDigit(t[k]) || t[k] == '+')) k++;
      if (k > 1 && k < 5 && k + 1 < t.Length && t[k] == ')' && t[k + 1] == ' ') t = t.Substring(k + 2).Trim();
    }
    return t.Length == 0 ? null : t;
  }
  public static string Check() {
    string bad = "";
    string[,] c = { { "firefox", "A made up film - YouTube \u2014 Mozilla Firefox", "A made up film" },
        { "firefox", "(3) A made up film - YouTube \u2014 Mozilla Firefox", "A made up film" },
        { "firefox", "(1999) - part 2 - YouTube \u2014 Mozilla Firefox", "(1999) - part 2" },
        { "firefox", "Cats - and dogs - YouTube \u2014 Mozilla Firefox", "Cats - and dogs" },
        { "firefox", "A made up film - YouTube \u2014 Mozilla Firefox Private Browsing", null },
        { "firefox", "A made up film - YouTube \u2014 Private Browsing", null },
        { "firefox", "YouTube \u2014 Mozilla Firefox", null },
        { "firefox", "(3) YouTube \u2014 Mozilla Firefox", null },
        { "firefox", " - YouTube \u2014 Mozilla Firefox", null },
        { "firefox", "My bank \u2014 Mozilla Firefox", null },
        { "firefox", "How YouTube works - Encyclopedia \u2014 Mozilla Firefox", null },
        { "firefox", "A made up film - YouTube Music \u2014 Mozilla Firefox", null },
        { "firefox", "Mozilla Firefox", null }, { "firefox", "", null },
        { "chrome", "A made up film - YouTube - Google Chrome", "A made up film" },
        { "chrome", "A made up film - YouTube - Google Chrome (Incognito)", null },
        { "msedge", "A made up film - YouTube - Microsoft\u200b Edge", "A made up film" },
        { "msedge", "A made up film - YouTube - [InPrivate] - Microsoft\u200b Edge", null },
        { "notepad", "A made up film - YouTube \u2014 Mozilla Firefox", null },
        { "firefox", "A made up film - YouTube - Google Chrome", null } };
    for (int i = 0; i < c.GetLength(0); i++) if (Of(c[i, 0], c[i, 1]) != c[i, 2]) bad += " case " + i;
    return bad;
  }
}
