// Clawd the desktop pet: one place for both of them.
//   * One place, two seats, side by side: 24 units from middle to middle on the floor and on windows, 17 on the chat box. Each keeps his side.
//     spot1 and spot2 in pet_life.json are always written together (Peepers first, Squinty beside him).
//   * It moves by itself after three to eight hours that they are up, never on a beat: anywhere on the floor, on a window, on the chat box. Never the
//     same area twice in a row. Both walk over together. Where the owner puts one of them three times is taught: it
//   stays a day at least and comes up again.
//   * When it is not there right now both take the nearest free place for two.
//   * Whom the owner has just put down somewhere, or who stays somewhere for a while: the other one's seat is beside him, or on the floor below.
//   * Nobody sits, stands or lies in front of a thing out of the toy box: a seat needs free floor (OnThing). Old C#
//   (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

partial class PetBrain {
  // the tests give each of them a place of his own
  public bool lone;
  public static float Beside(Mon m, bool bar) { return (bar ? 17 : 24) * m.u; }

  // ---------- where one can sit ----------
  // a thing lies or stands there. (Whoever rides on it or uses it is not looking for a seat)
  public bool OnThing(Buddy b, Mon m, IntPtr win, float top, float x) { return OnThing(b, m, win, top, x, 8.6f); }
  bool OnThing(Buddy b, Mon m, IntPtr win, float top, float x, float w) {
    foreach (ToyItem i in Box.items) {
      if (i.mon != m || i.by != null || i.rider != null && i.rider == b || i.b.held || i.b.off || i.spot != null
          || Math.Abs(i.b.Low - top) > 7 * m.u)
        continue;
      if (x + w * m.u > i.b.Lft && x - w * m.u < i.b.Rgt) return true;
    }
    return false;
  }
  public bool OnThing(Buddy b) { return b.OnSurf && !Box.On(b) && OnThing(b, b.mon, b.Perch, b.Y, b.X); }
  List<float[]> Floors(Mon m, IntPtr win, out float top) {
    List<float[]> l = new List<float[]>();
    top = m.ground;
    if (win == IntPtr.Zero) {
      l.Add(new float[] { m.All.Min, m.All.Max });
      return l;
    }
    foreach (Plat p in plats)
      if (p.w.h == win && p.mon == m) {
        top = p.w.r.Top;
        l.AddRange(p.spans);
      }
    return l;
  }
  bool FreeAt(Buddy b, Mon m, IntPtr win, float top, float x) {
    return !OnThing(b, m, win, top, x, win == IntPtr.Zero ? 8.6f : 9.5f)
        && (win != IntPtr.Zero && BarEye.IsBar(win) ? !Shut(x, 7 * m.u) : !InTheWay(m, x, top));
  }
  static float[] SpanOf(List<float[]> l, float x) {
    foreach (float[] a in l) if (x >= a[0] - 0.5f && x <= a[1] + 0.5f) return a;
    return null;
  }
  // the nearest free seat for one. keep = not closer than "far" to this x (where the other one sits)
  public float Near(Buddy b, Mon m, IntPtr win, float want, float keep, float far) {
    float top;
    List<float[]> l = Floors(m, win, out top);
    float best = float.NaN, bd = 1e9f, st = 2 * m.u;
    if (l.Count == 0) return best;
    if (SpanOf(l, want) != null && (float.IsNaN(keep) || Math.Abs(want - keep) >= far)
        && FreeAt(b, m, win, top, want))
      return want;
    foreach (float[] a in l)
      for (float x = a[0]; x <= a[1] + 0.1f; x += st) {
        float d = Math.Abs(x - want);
        if (d < bd && (float.IsNaN(keep) || Math.Abs(x - keep) >= far) && FreeAt(b, m, win, top, x)) {
          bd = d;
          best = x;
        }
      }
    return best;
  }
  // the nearest place for two: x = where Peepers sits, sg = on which side of him the other one is
  bool Pair(Mon m, IntPtr win, float want, int sg, out float x1, out float x2) {
    float top, g = Beside(m, win != IntPtr.Zero && BarEye.IsBar(win));
    x1 = x2 = want;
    List<float[]> l = Floors(m, win, out top);
    for (int turn = 0; turn < 2; turn++, sg = -sg) {
      float bd = 1e9f, lo = 1e9f, hi = -1e9f;
      foreach (float[] a in l) {
        lo = Math.Min(lo, a[0]);
        hi = Math.Max(hi, a[1]);
      }
      if (hi - lo < g) return false;
      float w0 = Math.Max(Math.Min(want, sg > 0 ? hi - g : hi), sg > 0 ? lo : lo + g), most = turn == 0 ? hi - lo
          : 1e9f;
      for (float d = 0; d <= most && d <= hi - lo; d += 2 * m.u)
        for (int s = -1; s < 2; s += 2) {
          if (d == 0 && s > 0) continue;
          float a1 = w0 + s * d, a2 = a1 + sg * g;
          if (Math.Abs(a1 - want) >= bd) continue;
          float[] sp = SpanOf(l, a1);
          if (sp == null || SpanOf(l, a2) != sp || !FreeAt(A, m, win, top, a1) || !FreeAt(B, m, win, top, a2))
            continue;
          x1 = a1;
          x2 = a2;
          return true;
        }
    }
    return false;
  }

  // ---------- their place ----------
  static float Pos(Spot s) { return s.side < 0 ? s.mm : -s.mm; }
  int PairSide { get { return Pos(SpotOf(2)) >= Pos(SpotOf(1)) ? 1 : -1; } }
  bool Paired {
    get {
      Spot a = SpotOf(1), b = SpotOf(2);
      if (a.win != b.win || a.mon != b.mon || a.prog != b.prog || a.side != b.side) return false;
      Mon m = MonOf(a);
      float g = Beside(m, a.prog == BARPROG) * m.mm, d = Math.Abs(a.mm - b.mm);
      return d > 0.8f * g && d < 1.3f * g;
    }
  }
  static Spot Copy(Spot s) { return Spot.Read(s.Text()); }
  // the other one's seat beside this one's. Not enough room at the edge: he sits on the other side
  Spot Mate(int lead, Spot s, int sg) {
    Mon m = MonOf(s);
    float g = Beside(m, s.prog == BARPROG) * m.mm;
    int d = lead == 1 ? sg : -sg;
    Spot n = Copy(s);
    n.mm = (float)Math.Round(s.mm + (s.side < 0 ? d : -d) * g, 1);
    if (n.mm < (s.win ? 0 : 4)) n.mm = (float)Math.Round(s.mm + g, 1);
    return n;
  }
  void PairUp(int lead) {
    Spot s = SpotOf(lead), o = SpotOf(3 - lead);
    bool same = s.win == o.win && s.mon == o.mon && s.prog == o.prog && s.side == o.side && Math.Abs(s.mm - o.mm) > 3;
    SetPair(lead, s, same ? PairSide : s.side < 0 ? 1 : -1);
    Log("side by side: " + SpotOf(1).Text() + " and " + SpotOf(2).Text());
  }
  void SetPair(int lead, Spot s, int sg) {
    Spot n = Mate(lead, s, sg);
    n.since = s.since;
    spots[lead] = s;
    spots[3 - lead] = n;
    foreach (int w in new int[] { 1, 2 }) {
      SetKept("spot" + w, spots[w].Text());
      SetKept("sat" + w, null);
    }
  }
  // a new place for both. lead = whose seat it is
  void NewPlace(int lead, Spot s, string why, int sg) {
    s.since = tNow;
    if (s.mon != MonKey(UseMon)) {
      SetKept("spot" + lead + "@" + s.mon, s.Text());
      SetKept("spot" + (3 - lead) + "@" + s.mon, Mate(lead, s, sg).Text());
      SetKept("drops" + lead, null);
      Log("place for that monitor " + s.Text());
      return;
    }
    SetPair(lead, s, sg);
    SetKept("drops1", null);
    SetKept("drops2", null);
    SetWhen("placeup", 0);
    SetWhen("placefor", Rnd(3, 8) * 3600);
    SetWhen("taught", why == "drops" ? tNow : 0);
    if (why == "drops") Teach(s);
    placeX = float.NaN;
    Tell("place", why + " " + s.Text(), lead);
    Tell("spot", why + " " + s.Text(), lead);
    Log("new place (" + why + ") " + s.Text());
    if (LifeOn) Life.Bump("spots", 1);
    foreach (Buddy b in new Buddy[] { A, B })
      if (b.Out) {
        b.newSpot = true;
        SetWhen("upfor" + b.who, 0);
      }
    sayPlace = Chance(0.5) ? 1 + rnd.Next(2) : 0;
    if (s.win) bigDue = Math.Min(bigDue, tNow + Rnd(25, 70));
  }
  // which of them has a word about it
  public int sayPlace;
  void Teach(Spot s) {
    List<string> l = new List<string>((Kept("taught") ?? "").Split(';'));
    l.RemoveAll(delegate(string x) {
      Spot o = Spot.Read(x);
      return o == null || o.Like(s, 25);
    });
    l.Add(s.Text());
    while (l.Count > 4) l.RemoveAt(0);
    SetKept("taught", string.Join(";", l.ToArray()));
  }

  double placeSec, goneFor;
  float placeX = float.NaN;
  void PlaceStep(double t) {
    if (lone || t - placeSec < 2 && t >= placeSec) return;
    double dt = placeSec > 0 ? Cl((float)(t - placeSec), 0, 4) : 0;
    placeSec = t;
    if (SpotOf(1).mon != SpotOf(2).mon) return;
    if (!Paired) PairUp(1);
    if (Hidden || leaving || !A.Out && !B.Out) return;
    placeUp += dt;
    if (placeUp > 60) {
      SetWhen("placeup", When("placeup") + placeUp);
      placeUp = 0;
    }
    double most = When("placefor");
    if (most < 3600) {
      SetWhen("placefor", Rnd(3, 8) * 3600);
      return;
    }
    Spot f = SpotOf(1);
    bool taught = t - When("taught") < 86400;
    if (f.win && MonOf(f) == UseMon && Resolve(A, f) == null) goneFor += dt;
    else goneFor = 0;
    if (taught || When("placeup") < most && goneFor < 2700 || BigOn || talk != null || chat != null || duo != null
        || holdingCursor || HandOn(A) || HandOn(B) || t < A.stayUntil || t < B.stayUntil || visitPending)
      return;
    Spot n = Somewhere();
    goneFor = 0;
    if (n == null) {
      SetWhen("placefor", most + 900);
      return;
    }
    NewPlace(1, n, "moved", n.side == 9 ? 1 : newSide);
  }
  double placeUp;
  int newSide = 1;
  string Area(Mon m, IntPtr win, float x) {
    return win != IntPtr.Zero ? "w" + ProgOf(win) : "g" +
        (int)Cl(5 * (x - m.All.Min) / Math.Max(1, m.All.Max - m.All.Min), 0, 4);
  }
  // anywhere there is room for two
  Spot Somewhere() {
    Mon m = UseMon;
    Spot f = SpotOf(1);
    Seat was = Resolve(A, f);
    string old = was != null ? Area(m, was.win, was.x) : "w" + f.prog;
    float wide = m.All.Max - m.All.Min;
    List<IntPtr> tops = new List<IntPtr>();
    IntPtr bar = IntPtr.Zero;
    foreach (Plat p in plats)
      if (p.mon == m && !Movie.Ours(p.w.h)) {
        if (p.w.bar) bar = p.w.h;
        else if (C.climbWindows && !tops.Contains(p.w.h)) tops.Add(p.w.h);
      }
    foreach (string x in (Kept("taught") ?? "").Split(';')) {
      Spot k = Spot.Read(x);
      if (k == null || k.mon != f.mon || !Chance(0.3)) continue;
      Seat q = Resolve(A, k);
      if (q != null && Area(m, q.win, q.x) != old) {
        newSide = k.side < 0 ? 1 : -1;
        return k;
      }
    }
    for (int i = 0; i < 40; i++) {
      double r = rnd.NextDouble();
      IntPtr w = r < 0.6 ? IntPtr.Zero : r < 0.8 && bar != IntPtr.Zero ? bar : r >= 0.8 && tops.Count > 0
          ? tops[rnd.Next(tops.Count)] : IntPtr.Zero;
      float top;
      List<float[]> l = Floors(m, w, out top);
      if (l.Count == 0) continue;
      float all = 0;
      foreach (float[] a in l) all += a[1] - a[0];
      float at = Rnd(0, all), x = l[0][0];
      foreach (float[] a in l) {
        if (at <= a[1] - a[0]) {
          x = a[0] + at;
          break;
        }
        at -= a[1] - a[0];
      }
      int sg = Chance(0.5) ? 1 : -1;
      float x1, x2;
      if (!Pair(m, w, x, sg, out x1, out x2) || Math.Abs(x1 - x) > 30 * m.u) continue;
      if (Area(m, w, x1) == old || was != null && w == IntPtr.Zero && was.win == IntPtr.Zero
          && Math.Abs(was.x - x1) < 0.21f * wide)
        continue;
      newSide = x2 > x1 ? 1 : -1;
      return SpotAt(m, w, x1);
    }
    return null;
  }
  Spot SpotAt(Mon m, IntPtr win, float x) {
    Spot s = new Spot();
    s.mon = MonKey(m);
    s.win = win != IntPtr.Zero;
    float l = m.work.Left, r = m.work.Right;
    if (s.win)
      foreach (Plat p in plats)
        if (p.w.h == win) {
          l = p.w.r.Left;
          r = p.w.r.Right;
          s.prog = ProgOf(win);
          break;
        }
    s.side = x - l < r - x ? -1 : 1;
    s.mm = (float)Math.Round((s.side < 0 ? x - l : r - x) * m.mm, 1);
    s.since = tNow;
    return s;
  }

  // ---------- his seat right now ----------
  Seat Chair(Buddy b, Mon m, IntPtr win, float x, bool fav) {
    Seat r = new Seat();
    r.mon = m;
    r.win = win;
    r.x = x;
    r.fav = fav;
    r.spot = SpotOf(b.who);
    b.Claim(x, win);
    return r;
  }
  // the other one stays where he is for a while: the owner put him there, or he likes it
  bool Stays2(Buddy o, Buddy b) {
    return o.Out && !o.away && o.mon == b.mon && o.OnSurf && !Box.On(o) && tNow < o.stayUntil - 15
        && o.stayUntil < 1e17 && (tNow >= o.outUntil || tNow < b.outUntil);
  }
  Seat Shared(Buddy b) {
    double t = tNow;
    Buddy o = Other(b);
    int sg = PairSide, my = b.who == 1 ? -sg : sg;
    Mon m = b.mon.All;
    float x1, x2;
    Seat now = b.seat;
    Spot f = SpotOf(b.who);
    Mon pm = MonOf(f);
    if (Stays2(o, b) && (o.Perch == b.Perch || b.Perch == IntPtr.Zero)) {
      float ox = o.stayAt != null ? o.stayAt.x : o.X, g = Beside(m, BarEye.IsBar(b.Perch));
      bool same = o.Perch == b.Perch;
      float w = same ? ox + my * g : ox, x = same ? Near(b, m, b.Perch, w, ox, g * 0.97f)
          : Near(b, m, IntPtr.Zero, w, float.NaN, 0);
      if (!float.IsNaN(x) && (!same || Math.Abs(x - ox) < 60 * m.u)) return Chair(b, m, b.Perch, x, false);
    }
    Seat q = pm == b.mon ? Resolve(A, SpotOf(1)) : null;
    if (q != null) placeX = q.x;
    bool there = q != null && q.win == b.Perch;
    if (there && Pair(m, q.win, q.x, sg, out x1, out x2)) {
      bool fav = Math.Abs(x1 - q.x) < 9 * m.u;
      if (fav) {
        if (b.favGone > 0) b.favBack = t - b.favGone;
        b.favGone = 0;
        b.whyGone = null;
      } else {
        if (b.favGone == 0) b.favGone = t;
        b.whyGone = q.win == IntPtr.Zero ? "spot.busy" : null;
      }
      return Chair(b, m, q.win, b.who == 1 ? x1 : x2, fav);
    }
    if (b.favGone == 0) b.favGone = t;
    if (b.Perch != IntPtr.Zero) {
      if (now != null && now.win == b.Perch && t - perchedAt < 240 && !OnThing(b, m, b.Perch, b.Y, now.x)) return now;
      return null;
    }
    b.whyGone = pm == b.mon && f.win && q == null ? "spot.gone" : null;
    float at = pm == b.mon ? (float.IsNaN(placeX) ? (m.Min + m.Max) / 2 : placeX) : now != null && now.mon == b.mon
        && now.win == IntPtr.Zero ? now.x - (b.who == 1 ? 0 : sg * Beside(m, false)) : b.X;
    if (!Pair(m, IntPtr.Zero, at, sg, out x1, out x2)) return null;
    return Chair(b, m, IntPtr.Zero, b.who == 1 ? x1 : x2, false);
  }
  // his seat is somewhere else now: the place has moved, somebody has put something there, or the other one sits down somewhere new
  public bool Elsewhere(Buddy b) {
    if (lone || b.next != null || duo != null || talk != null || chat != null || !b.OnSurf || HandOn(b)) {
      b.elseAt = 0;
      return false;
    }
    if (tNow < b.elseLook) return b.elseAt > 0 && tNow - b.elseAt > (b.who == 1 ? 1.5 : 2.6);
    b.elseLook = tNow + 0.4;
    float c = b.claim;
    IntPtr w = b.claimWin;
    Seat q = SeatFor(b);
    b.Claim(c, w);
    if (q == null || q.win == b.Perch && Math.Abs(q.x - b.X) < 5 * b.u && (Math.Abs(q.x - b.X) < 2 || !OnThing(b))) {
      b.elseAt = 0;
      return false;
    }
    if (b.elseAt == 0) b.elseAt = tNow;
    return tNow - b.elseAt > (b.who == 1 ? 1.5 : 2.6);
  }
  // their place is up on a window or on the chat box, it is there, and he is on the floor
  Buddy WantsUp(List<Buddy> can, double t, bool work) {
    if (lone) return null;
    Spot f = SpotOf(1);
    if (!f.win || !C.climbWindows && f.prog != BARPROG) return null;
    bool bar = f.prog == BARPROG;
    if (work && !bar || bar && BarTyping) return null;
    Mon m = MonOf(f);
    Seat q = Resolve(A, f);
    if (q == null) return null;
    float x1, x2;
    if (!Pair(m, q.win, q.x, PairSide, out x1, out x2)) return null;
    foreach (Buddy b in can) {
      if (b.surf != "ground" || b.mon != m || t < b.stayUntil || t < b.outUntil) continue;
      Buddy o = Other(b);
      if (t - When("upfor" + b.who) < (o.Out && o.Perch == q.win ? 240 : 1700)
          || WayUp(b, q.win, b.who == 1 ? x1 : x2) == null)
        continue;
      return b;
    }
    return null;
  }
  // the way up to his own place, if it is up on something and can be reached right now. x = where he sits then
  public Way SpotWay(Buddy b, out float x) {
    x = float.NaN;
    Spot f = SpotOf(lone ? b.who : 1);
    if (!f.win || MonOf(f) != b.mon || b.surf != "ground" || FullOn(b.mon)) return null;
    bool bar = f.prog == BARPROG;
    if (bar ? !C.chatBar || BarTyping || !BarUp(b) : !C.climbWindows || AtWork) return null;
    Seat q = Resolve(lone ? b : A, f);
    if (q == null || q.win == IntPtr.Zero) return null;
    if (lone) x = q.x;
    else if (!Home(q.win, b, out x)) return null;
    cb = b;
    return WayUp(b, q.win, x);
  }
  // His place is up there, it can be reached, and he sits on the floor: he goes up, soon and without any fuss. Not in
  // the middle of something, and not again at once.
  // It takes the turn of the next big thing, so there are not more of them
  void UpStep(double t) {
    if (Gone || leaving || Hidden || duo != null || talk != null || chat != null || visitPending || asks > 0
        || RingingTimer || holdingCursor || panelOpen || Box.bar.open || A.next != null || B.next != null
        || pairNext != null) {
      A.upSee = B.upSee = 0;
      return;
    }
    if (t - upLook < 1) return;
    upLook = t;
    foreach (Buddy b in new Buddy[] { A, B }) {
      Buddy o = Other(b);
      float x;
      bool other = o.Out && o.Perch != IntPtr.Zero && o.seat != null && o.seat.fav;
      if (b.surf != "ground" || b.mon != MonOf(SpotOf(lone ? b.who : 1)) || t < b.stayUntil || t < b.outUntil
          || t - When("uphome" + b.who) < 240 || BigOn || !other && !TakenDown(b) && t - quietAt < 90 || Box.On(b)
          || SpotWay(b, out x) == null) {
        b.upSee = 0;
        continue;
      }
      if (b.upSee == 0) {
        b.upSee = t;
        b.upWait = Rnd(8, 20);
      }
      if (t - b.upSee < b.upWait || !ReadyFor(b) || t - Math.Max(A.offAt, B.offAt) < 6 || !TakenDown(b)
          && (!Five(t) || Box.FirstTurn(t)))
        continue;
      b.upSee = 0;
      SetWhen("uphome" + b.who, t);
      SetWhen("upfor" + b.who, t);
      Plan(b, SpotOf(lone ? b.who : 1).prog == BARPROG ? "bar" : "window", t);
      cb = A;
      return;
    }
    cb = A;
  }
  double upLook;
  public bool Home(IntPtr h, Buddy b, out float x) {
    x = float.NaN;
    if (lone) return false;
    Spot f = SpotOf(1);
    if (!f.win || MonOf(f) != b.mon) return false;
    Seat q = Resolve(A, f);
    float x1, x2;
    if (q == null || q.win != h || !Pair(b.mon, q.win, q.x, PairSide, out x1, out x2)) return false;
    x = b.who == 1 ? x1 : x2;
    return true;
  }
}
partial class Buddy {
  public double elseAt, elseLook, upSee, upWait;
}
