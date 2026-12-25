// Clawd the desktop pet: something is full screen.
//   FullFront   a game, a film or a presentation fills a screen and is in front (or was a moment ago: Alt+Tab)
//   FullOn(m)   ... on that monitor. What they sat on there is covered: they come down to the bottom edge and sit at its side
//   Hushed      the same, but it lasts until that window is closed, or was not in front for ten minutes: nobody comes
//   up by himself, nobody is asked up
//   Blind       the game has hidden the mouse pointer: for them there is no mouse, and every click goes through them
// While FullFront: nothing big, no rides, no trips, no games for two, nobody goes home by himself. A calm thing in
// the seat now and then, a word now and then.
// They are pictures on top of other windows, nothing more: nothing is put into a game, and over a game that has the
// screen all to itself they just cannot be seen.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;

partial class PetBrain {
  public const double FULLHOLD = 15, FULLOVER = 600;
  double fullAt = -1e9, fullFrom = -1e9;
  bool fullWas, hushWas;
  IntPtr fullH;
  bool fullGone;
  double fullLook;
  readonly Dictionary<int, double> fullMon = new Dictionary<int, double>();
  readonly Dictionary<int, int> fullSide = new Dictionary<int, int>();
  double FullHold { get { return fullGone ? 3 : FULLHOLD; } }
  public bool FullFront { get { return Wall - fullAt < FullHold; } }
  public bool FullOn(Mon m) {
    double t;
    return FullFront && fullMon.TryGetValue(m.All.id, out t) && Wall - t < FullHold;
  }
  public bool Hushed { get { return Wall - fullAt < (fullGone ? 300 : FULLOVER); } }
  public bool Blind { get { return cover != 2 && FullFront && Wall - fullAt < 0.5 && !W.Pointer(); } }

  // from Halt, with the clock on the wall: true = it fills a screen for certain (not a screenshot tool that nobody knows)
  bool FullSense(double real, int c) {
    bool sure = c == 3 || c == 1 && (real - oneAt > UNKNOWN || front != "" && wide.Contains(front));
    if (!sure) return false;
    foreach (Mon m in mons) {
      int f = W.Front(m.scr);
      if (f == 1 || f == 3) fullMon[m.id] = real;
    }
    if (real - fullAt > FULLHOLD) {
      fullFrom = real;
      fullSide.Clear();
    }
    fullAt = real;
    fullGone = false;
    if (real - fullLook > 0.5) {
      fullLook = real;
      RectangleF r;
      if (!W.Foreground(out fullH, out r)) fullH = IntPtr.Zero;
    }
    return true;
  }
  // once a frame, from Sense
  void FullStep(double t) {
    if (Wall - fullAt > 0.5 && fullH != IntPtr.Zero && Hushed && Wall - fullLook > 1) {
      fullLook = Wall;
      RectangleF r;
      bool g;
      fullGone = !W.WinRect(fullH, out r, out g) || g;
    }
    bool on = FullFront, hush = Hushed;
    if (on != fullWas) {
      fullWas = on;
      Log(on ? "something is full screen" : "nothing is full screen any more");
      Tell(on ? "full" : "fullover", "", 0);
      if (on) {
        LetGoOfCursor(null, "full");
        foreach (Buddy b in new Buddy[] { A, B }) if (FullOn(b.mon)) b.stayUntil = Math.Min(b.stayUntil, t + 1);
        A.next = B.next = pairNext = null;
        upNext2 = 0;
      } else {
        Mark(t);
        bigDue = Math.Max(bigDue, t + Rnd(60, 150));
        if (Wall - fullFrom > 600) Later(t);
        winsAt = -9;
      }
    }
    if (hush != hushWas) {
      hushWas = hush;
      Out.Enqueue("full " + (hush ? 1 : 0));
    }
    if (!on) return;
    foreach (Buddy b in new Buddy[] { A, B }) {
      if (b.Out && b.surf == "win" && !b.losing && !b.scripted && !Movie.Ours(b.winH) && FullOn(b.mon)
          && b.winH != fullH && Wall - fullFrom > 0.6 + 0.2 * (b.who - 1)) {
        cb = b;
        Lose(b, "behind something full screen", null);
      }
    }
    cb = A;
  }
  // in place of everything that begins something (CalmStep)
  void FullCalm(double t, float dt) {
    WorkStep(t);
    foreach (Buddy b in new Buddy[] { A, B })
      if (b.Out) {
        cb = b;
        HatStep(b, t);
      }
    cb = A;
    Box.Pause(dt);
    if (rideDue > 0) rideDue += dt;
    if (danceDue > 0) danceDue += dt;
    if (pixDue > 0) pixDue += dt;
    if (stayUntil < 1e17) stayUntil += dt;
    if (visitUntil < 1e17) visitUntil += dt;
    if (Wall - fullFrom > 5) PackUpBig(CALMACT);
    BigStep(t);
    cb = A;
    if (talk != null) TalkStep(t);
    cb = A;
    SmallTalk(t);
    cb = A;
  }
  // over a game a word now and then, no more: not within three minutes of the last one. What Claude or a timer has to say is always said
  public bool FullQuiet(Buddy b, int style) {
    return FullFront && !Film.On && style != 1 && !b.must && talk == null && chat == null
        && tNow - Math.Max(A.saidAt, B.saidAt) < 180;
  }
  // a big thing that is still going on is brought to an end. keep = what may go on
  void PackUpBig(HashSet<string> keep) {
    if (duo != null && duo != "hello" && A.OnSurf && B.OnSurf && !A.scripted && !B.scripted) EndDuo();
    if (duo == null)
      foreach (Buddy b in new Buddy[] { A, B }) {
        if (b.act == null || !b.Out || !b.OnSurf || b.scripted || b.act.prio > 1 || b.Is("packup")
            || !IsBig(b.act.name) || keep != null && keep.Contains(b.act.name) || b.surf == "held")
          continue;
        cb = b;
        string had = b.P.h1;
        Look q = new Look();
        q.Copy(b.hold[1]);
        Log((keep == null ? "nobody there: " : "full screen: ") + b.act.name + " ends");
        if (b.InStory) b.Do("packup", 1, b.PackUp(b.TakeOver(), had, q));
        else b.Do("spot", 0, b.SpotLife());
      }
    cb = A;
  }
  // something calm in the seat, half as often as usual
  bool ChooseCalm(double t) {
    List<Big> l = new List<Big>();
    foreach (Buddy b in new Buddy[] { A, B })
      if (ReadyFor(b) && b.surf == "ground")
        foreach (string n in CALMACT) {
          if (FLOOR.Contains(n) || n == "read" || n == "laptop" || n == "scope" || !Rested(n)) continue;
          double w = Fits(b, n) * Wide(b, n);
          if (w > 0) l.Add(Put(n, w, b));
        }
    cb = A;
    if (l.Count == 0 || Chance(0.5)) {
      bigDue = t + Rnd(150, 300);
      return true;
    }
    l.Sort(delegate(Big x, Big y) { return x.last.CompareTo(y.last); });
    Big p = l[rnd.Next(Math.Min(l.Count, 5))];
    Plan(p.b, p.n, t);
    return true;
  }
  // the seat over a game: both side by side at one end of the bottom edge, never in the middle of the picture
  Seat FullSeat(Buddy b) {
    Mon m = b.mon.All;
    int sd;
    if (!fullSide.TryGetValue(m.id, out sd)) {
      Buddy l = A.Out && A.mon == m ? A : b;
      float x = l.X;
      fullSide[m.id] = sd = x - m.Min < m.Max - x ? -1 : 1;
    }
    if (b.Perch != IntPtr.Zero) return null;
    float g = Beside(m, false), at = sd < 0 ? m.Min + 4 * m.u : m.Max - 4 * m.u - g, x1, x2;
    if (!Pair(m, IntPtr.Zero, PairSide > 0 ? at : at + g, PairSide, out x1, out x2)) return null;
    return Chair(b, m, IntPtr.Zero, b.who == 1 ? x1 : x2, false);
  }
  public static bool AtSide(Mon m, float x) {
    float w = m.All.Max - m.All.Min;
    return x < m.All.Min + 0.2f * w || x > m.All.Max - 0.2f * w;
  }
}

// ---------------- nobody is up: may one of them come by himself?  ----------------
// A game in front: no. A game behind another window or in the taskbar (Alt+Tab): no, for ten minutes from when it was first seen there
static class FullRest {
  // l = those windows, old = what was written last time (one "window since" in each line). True = still wait
  public static bool Wait(List<IntPtr> l, string old, double now, out string keep) {
    Dictionary<string, double> was = new Dictionary<string, double>();
    foreach (string x in (old ?? "").Split('\n')) {
      string[] a = x.Trim().Split(' ');
      double t;
      if (a.Length == 2 && double.TryParse(a[1], NumberStyles.Float, CultureInfo.InvariantCulture, out t) && t <= now)
        was[a[0]] = t;
    }
    bool wait = false;
    List<string> n = new List<string>();
    foreach (IntPtr h in l) {
      string k = h.ToInt64().ToString(CultureInfo.InvariantCulture);
      double t;
      if (!was.TryGetValue(k, out t)) t = now;
      if (now - t < PetBrain.FULLOVER) wait = true;
      n.Add(k + " " + t.ToString("0", CultureInfo.InvariantCulture));
    }
    keep = string.Join("\n", n.ToArray());
    return wait;
  }
  public static bool StillGame(double now) {
    string f = Path.Combine(PetCfg.Dir, "pet_full.txt"), old = null, keep;
    try {
      if (Files.Exists(f)) old = Files.Read(f);
    } catch {
    }
    bool w = Wait(OtherWindows.GamesBehind(), old, now, out keep);
    try {
      if (keep != (old ?? "").Trim()) Files.Write(f, keep);
    } catch {
    }
    return w;
  }
}
