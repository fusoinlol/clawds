// Clawd the desktop pet: both monitors are theirs, and their places are on the one the owner uses the most.
// - Use is measured by WHERE only: the monitor the mouse moves or clicks on, and for keys the one with the text
// cursor, else with the window in front.
//   Never which key, never a title.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // ---------- which monitor the owner uses ----------
  readonly Dictionary<string, int> useNow = new Dictionary<string, int>();
  readonly List<string> used = new List<string>();
  readonly List<double> usedAt = new List<double>();
  double useSec = -1, useMin = -1;
  PointF useCur;
  bool useClick;
  public Mon UseMon {
    get {
      string k = Kept("usemon");
      if (k != null) foreach (Mon m in mons) if (MonKey(m) == k) return m;
      return H;
    }
  }
  Mon KeyMon() {
    if (Typing && tNow - caretGoodAt < 4) return MonAt(caret.X, caret.Y);
    foreach (PetWin w in wins) if (!w.bar) return MonAt(w.r.Left + w.r.Width / 2, w.r.Top + w.r.Height / 2);
    return null;
  }
  void UseStep(double t) {
    if (clickEdge) useClick = true;
    if (t - useSec < 1 && t >= useSec) return;
    useSec = t;
    if (mons.Count < 2) {
      useClick = false;
      foreach (int w in new int[] { 1, 2 }) if (SpotOf(w).mon != MonKey(H)) Shift(w, H);
      return;
    }
    bool moved = !holdingCursor && (Math.Abs(cur.X - useCur.X) > 3 || Math.Abs(cur.Y - useCur.Y) > 3);
    useCur = cur;
    Mon at = t - lastKeyAt < 1.2 ? KeyMon() : moved || useClick ? MonAt(cur.X, cur.Y) : null;
    useClick = false;
    if (at != null) {
      string k = MonKey(at);
      int n;
      useNow.TryGetValue(k, out n);
      useNow[k] = n + 1;
    }
    double min = Math.Floor(t / 60);
    if (min != useMin) {
      useMin = min;
      string best = null;
      int most = 2;
      foreach (KeyValuePair<string, int> k in useNow)
        if (k.Value > most) {
          most = k.Value;
          best = k.Key;
        }
      useNow.Clear();
      if (best != null) {
        used.Add(best);
        usedAt.Add(t);
      }
      while (used.Count > 0 && t - usedAt[0] > 2700) {
        used.RemoveAt(0);
        usedAt.RemoveAt(0);
      }
      UseDecide(t);
    }
    Mon home = UseMon;
    foreach (int w in new int[] { 1, 2 }) if (SpotOf(w).mon != MonKey(home)) Shift(w, home);
  }
  void UseDecide(double t) {
    if (t - When("moved") < 1200) return;
    string home = MonKey(UseMon);
    foreach (Mon m in mons) {
      string k = MonKey(m);
      if (k == home || Filled(m)) continue;
      int all = 0, late = 0;
      foreach (string x in used) if (x == k) all++;
      int last = Math.Min(10, used.Count);
      for (int i = used.Count - last; i < used.Count; i++) if (used[i] == k) late++;
      if (all < 15 || all * 2 <= used.Count || late < 7) continue;
      SetKept("usemon", k);
      SetWhen("moved", t);
      Log("they move to the monitor " + k + ": " + all + " of " + used.Count + " minutes");
      Tell("home", k, 0);
      foreach (Buddy b in new Buddy[] { A, B }) {
        b.outUntil = 0;
        if (b.mon != m) b.stayUntil = Math.Min(b.stayUntil, t + Rnd(10, 60));
      }
      foreach (int w in new int[] { 1, 2 }) Shift(w, m);
      bigDue = Math.Min(bigDue, t + Rnd(15, 60));
      return;
    }
  }
  // something fills this monitor to the last pixel: a film, a game
  bool Filled(Mon m) {
    foreach (PetWin w in wins)
      if (!w.bar && w.r.Left <= m.scr.Left + 1 && w.r.Top <= m.scr.Top + 1 && w.r.Right >= m.scr.Right - 1
          && w.r.Bottom >= m.scr.Bottom - 1 && m.work != m.scr)
        return true;
    return false;
  }
  // his place moves to this monitor: the one he had there before, else the matching one (same side and distance, the same kind of window)
  void Shift(int who, Mon m) {
    Spot old = SpotOf(who);
    string k = MonKey(m);
    SetKept("spot" + who + "@" + old.mon, old.Text());
    Spot n = Spot.Read(Kept("spot" + who + "@" + k));
    if (n == null || n.mon != k) {
      n = new Spot();
      n.mon = k;
      n.side = old.side;
      n.mm = old.mm;
      n.win = old.win;
      n.prog = old.prog;
      n.since = tNow;
      if (n.win && Resolve(who == A.who ? A : B, n) == null) {
        n.win = false;
        n.prog = "";
        n.mm = who == 1 ? 17 : 12;
      }
    }
    if (!lone && n.win == false && old.win && who == 1) placeX = float.NaN;
    spots[who] = n;
    SetKept("spot" + who, n.Text());
    SetKept("sat" + who, null);
    SetKept("drops" + who, null);
    Log("place of " + who + " is now " + n.Text());
  }
  // right after a move the second one follows soon
  void FollowMove(double t) {
    if (t - When("moved") < 900 && bigDue > t + 100 && (A.Out && Astray(A, t) || B.Out && Astray(B, t))) {
      bigDue = t + Rnd(35, 90);
      followDue = t + 400;
    }
  }
  public bool JustMoved(Buddy b) { return tNow - When("moved") < 1800 && b.mon != UseMon; }

  // ---------- outings ----------
  double Remains(Buddy b) { return (b == A ? stayUntil : Math.Min(visitUntil, stayUntil)) - tNow; }
  Buddy WantsOut(List<Buddy> can, double t) {
    if (mons.Count < 2 || A.away || B.away) return null;
    double at = When("outnext");
    if (at == 0 || at > t + 5400) {
      SetWhen("outnext", t + Rnd(4, 14) * 60);
      return null;
    }
    if (t < at) return null;
    bool follow = Kept("outfollow") != null;
    List<Buddy> l = new List<Buddy>();
    foreach (Buddy b in can) {
      Buddy o = Other(b);
      if (b.surf != "ground" || b.mon != MonOf(SpotOf(b.who)) || t < b.stayUntil || Remains(b) < 840
          || OutTo(b) == null)
        continue;
      if (o.Out && o.mon != b.mon && !(follow && o.outUntil > t + 300)) continue;
      l.Add(b);
    }
    if (l.Count == 0) {
      if (follow && t - at > 600) SetKept("outfollow", null);
      return null;
    }
    if (l.Count == 2 && When("outing" + l[0].who) > When("outing" + l[1].who)) l.Reverse();
    return l[0];
  }
  public Mon OutTo(Buddy b) {
    Buddy o = Other(b);
    if (o.Out && o.mon != b.mon && !Filled(o.mon)) return o.mon;
    List<Mon> l = new List<Mon>();
    foreach (Mon m in mons) if (m != b.mon && !Filled(m)) l.Add(m);
    return l.Count == 0 ? null : l[rnd.Next(l.Count)];
  }
  // he is there: how long he stays, and when the next one goes
  public double OutingFor(Buddy b) {
    Buddy o = Other(b);
    SetWhen("outing" + b.who, tNow);
    bool second = o.Out && o.mon == b.mon && o.outUntil > tNow;
    double sec = second ? o.outUntil - tNow + Rnd(20, 150) : Rnd(11, 28) * 60;
    sec = Math.Max(300, Math.Min(sec, Remains(b) - 150));
    SetKept("outfollow", null);
    if (!second && o.Out && Chance(0.6)) {
      SetKept("outfollow", "1");
      SetWhen("outnext", tNow + Rnd(60, 200));
    } else SetWhen("outnext", tNow + Rnd(46, 74) * 60);
    return sec;
  }
  // better with a lot of floor
  static readonly HashSet<string> WIDE = Names("skate football plane cartwheel balloon race pass");
  double Wide(Buddy b, string n) { return (b == null ? A : b).mon.scr.Width > 2600 && WIDE.Contains(n) ? 2.5 : 1; }
}

partial class Buddy {
  public IEnumerator Outing() {
    Mon m = K.OutTo(this);
    if (m == null || surf != "ground") {
      yield return Idle(1);
      yield break;
    }
    yield return TripTo(m, false, null);
    if (mon != m || surf != "ground") yield break;
    outUntil = stayUntil = Now + K.OutingFor(this);
    stayAt = null;
    yield return Roam();
  }
  // makes use of the space, and then sits down somewhere new
  public IEnumerator Roam() {
    if (surf != "ground") {
      yield return Idle(1);
      yield break;
    }
    Mon m = mon;
    if (Low3) yield return UpFrom();
    double r = rnd.NextDouble();
    float wide = m.Max - m.Min;
    stayAt = null;
    Way w = r < 0.3 ? K.UpFor(this) : null;
    if (w != null) {
      K.SetWhen("ups", Now);
      K.SetWhen("way:" + w.how, Now);
      dir = w.stand > X ? 1 : -1;
      P.turn = 36;
      P.ly = -0.9f;
      yield return Rnd(0.8, 1.4);
      P.ly = 0;
      yield return GoUp(w);
      if (surf == "win") {
        act.prio = 0;
        yield break;
      }
      if (surf != "ground") yield break;
    }
    // from one side to the other as fast as he can
    if (r < 0.72) {
      bool right = X < (m.Min + m.Max) / 2;
      float to = right ? m.Max - Rnd(0.03, 0.14) * wide : m.Min + Rnd(0.03, 0.14) * wide;
      dir = right ? 1 : -1;
      P.turn = 46;
      P.lean = -6;
      P.hip = 2.3f;
      if (Chance(0.6)) SayV("trip.wide", 1);
      yield return 0.9f;
      P.hip = 3;
      P.lean = 0;
      yield return Rush(to, Math.Max(2.5f, Math.Abs(to - X) / (430 * s)));
      if (surf != "ground") yield break;
      P.lean = -13;
      VX = dir * 70 * s;
      yield return 0.4f;
      P.lean = 0;
      P.turn = 20;
      P.eyes = "happy";
      yield return Rnd(0.9, 1.6);
      P.eyes = null;
    } else
      for (int i = 0; i < 2; i++) {
        yield return Go(m.Min + wide * Rnd(0.12, 0.88), i == 0 ? "trot" : "walk");
        if (surf != "ground") yield break;
        yield return LookRound();
        if (surf != "ground") yield break;
      }
    float x = m.Min + wide * Rnd(0.15, 0.85);
    for (int i = 0; i < 12 && K.NotHere(this, x); i++) x = m.Min + wide * Rnd(0.1, 0.9);
    float by = K.BesideHim(this);
    if (!float.IsNaN(by) && Chance(0.8)) x = by;
    stayAt = new Seat();
    stayAt.mon = m;
    stayAt.win = IntPtr.Zero;
    stayAt.x = x;
    yield return Go(x, Math.Abs(x - X) > 700 * s ? "trot" : "walk");
  }
}
partial class PetBrain {
  // the other one sits on this floor already: the place beside him, on the side where he comes from
  public float BesideHim(Buddy b) {
    Buddy o = Other(b);
    if (!o.OnSurf || o.surf != "ground" || o.mon != b.mon || o.scripted) return float.NaN;
    Mon m = b.mon.All;
    float at = PlaceOf(o, b.mon, IntPtr.Zero), gap = Beside(b.mon, false), side = b.X < o.X ? -1 : 1;
    if (float.IsNaN(at)) at = o.X;
    foreach (float d in new float[] { side, -side }) {
      float x = at + d * gap;
      if (x > m.Min + 14 * b.u && x < m.Max - 14 * b.u && !InTheWay(b.mon, x, m.ground)
          && !OnThing(b, b.mon, IntPtr.Zero, m.ground, x))
        return x;
    }
    return float.NaN;
  }
  public bool NotHere(Buddy b, float x) {
    return InTheWay(b.mon, x, b.mon.ground) || Crowded(b, x) || OnThing(b, b.mon, IntPtr.Zero, b.mon.ground, x);
  }
}
