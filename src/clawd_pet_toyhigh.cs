// Clawd the desktop pet, the toy box: things up on the message box and on windows.
//   GoneUnder               something fills the screen: what lies on a window behind it comes down together with who sits there
//   High, Stands, Sole     he is up on a window | there or on the floor | the floor under him, whichever it is. Walking up to a thing, picking it
//                           up, putting it down and climbing on it (clawd_pet_toyplay.cs) go by these
//   HIGH                    what can be done with a thing up there. All of it in his seat or next to it, nothing that needs a run
//   HighReach, HighPlace    does he get at it from where he is | the place beside his seat, away from the other one
//   HighStep                twice a second: is it time for something quiet up there? (A small thing: the big clock does not care.)
//   Falls                   something goes over the edge: he looks after it
//   PullUp, PullDown        his own thing comes up to him on a line, or is pulled down when he does not live up there any more
// Never over the message box itself, only on its upper edge: what comes up comes up beside it. The words: clawd_pet_toylines9.cs.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

partial class PetBrain {
  // The list of windows notices a game up to five seconds late (it is "young" for two, then it has to stay for a
  // moment). Who sits there has gone by then
  public bool GoneUnder(IntPtr h, Mon m) { return FullOn(m) && h != fullH && Wall - fullFrom > 0.6; }
  // do they live up there? (both have one place, unless a test gives each of them his own)
  public bool LivesUp(Buddy b, IntPtr h) {
    Spot s = SpotOf(lone ? b.who : 1);
    return s.win && s.prog == ProgOf(h);
  }
  // A program that was in front of everything for three minutes is no screenshot tool. It is remembered over a
  // restart (only which program), so that they do not stand still for two seconds first
  bool wideRead;
  void WideRead() {
    if (wideRead) return;
    wideRead = true;
    foreach (string p in (Kept("wide") ?? "").Split(';')) if (p != "") wide.Add(p);
  }
  string wideKept = "";
  void WideKeep(string p) {
    if (p == "" || p == wideKept) return;
    wideKept = p;
    List<string> l = new List<string>((Kept("wide") ?? "").Split(';'));
    l.Remove("");
    l.Remove(p);
    l.Add(p);
    while (l.Count > 12) l.RemoveAt(0);
    SetKept("wide", string.Join(";", l.ToArray()));
  }
}

partial class ToyBox {
  static readonly HashSet<string> HIGH =
      Set("duck.talk duck.joke plant.talk plant.measure plant.sing guitar.soft blanket.nap box.sit box.boo rod.nothing rod.nap scope.look scope.wrong magnet.none cake.eat cake.guard");
  // the one who chooses sits up there
  bool upHere;
  bool Suits(string use) { return !upHere || HIGH.Contains(use); }
  public static bool HighUse(string toy) {
    foreach (string u in HIGH) if (u.StartsWith(toy + ".")) return true;
    return false;
  }
  static IntPtr EdgeOf(ToyItem it) { return it.b.on > 7 ? new IntPtr(it.b.on / 64) : IntPtr.Zero; }
  // it lies on his window, and beside it there is room for him to stand. (The green one stays as it is: that needs the floor)
  public bool HighReach(Buddy b, ToyItem it) {
    if (!b.High || it.n == "nuke" || it.mon != b.mon || EdgeOf(it) != b.winH || Math.Abs(it.b.Low - b.Y) > 4 * b.u)
      return false;
    float d = it.Half + 8.5f * b.u, lo = b.SurfMin(), hi = b.SurfMax();
    return it.b.x - d >= lo && it.b.x - d <= hi || it.b.x + d <= hi && it.b.x + d >= lo;
  }
  // from where he is: up there what lies up there, on the floor what lies on the floor
  public bool Level(Buddy b, ToyItem it) { return b.High ? HighReach(b, it) : Reachable(b, it); }
  Buddy UpWith(ToyItem it) {
    IntPtr h = EdgeOf(it);
    if (h != IntPtr.Zero) foreach (Buddy b in Two) if (b.Out && b.High && b.winH == h && b.mon == it.mon) return b;
    return null;
  }

  // Room for it beside his seat: first on the side away from the other one, then further out. Nobody's seat is taken. NaN: there is none.
  // side = where it is, seen from the seat
  public float HighPlace(Buddy b, ToyItem it, out int side) {
    side = 1;
    if (!b.High) return float.NaN;
    Seat q = K.SeatFor(b);
    float at = q != null && q.win == b.winH ? q.x : b.X, half = it.d.w * it.b.k, far = half + 10 * b.u;
    Buddy o = K.Other(b);
    bool two = o.Out && !o.away && o.High && o.winH == b.winH;
    Seat p = two ? K.SeatFor(o) : null;
    float ox = p != null && p.win == b.winH ? p.x : two ? o.X : float.NaN;
    int first = two ? (ox > at ? -1 : 1) : at - b.SurfMin() < b.SurfMax() - at ? -1 : 1;
    for (int j = 0; j < 14; j++)
      for (int i = 0; i < 2; i++) {
        int d = i == 0 ? first : -first;
        float x = at + d * (far + j * 5 * b.u);
        if (two && Math.Abs(ox - x) < half + 10 * b.u || !b.RoomFor(it, x, half)) continue;
        float to = x - d * (half + 8.5f * b.u);
        if (to < b.SurfMin() - 1 || to > b.SurfMax() + 1) continue;
        side = d;
        return x;
      }
    return float.NaN;
  }

  // ---------- twice a second ----------
  double highAt, pullAt = -1e9;
  readonly double[] quietAt = new double[3];
  readonly Dictionary<ToyItem, double> alone = new Dictionary<ToyItem, double>();
  void HighStep() {
    Falls();
    HouseStep();
    if (now < highAt) return;
    highAt = now + 0.5;
    if (drag != null || K.Leaving || K.Hidden || K.Gone || bar.Up || K.FullFront || K.duo != null) return;
    foreach (Buddy b in Two) {
      if (!b.High || !AtEase(b) || !b.Low3 || b.next != null || K.pairNext != null || K.HandOn(b)
          || now - K.lastKeyAt < 5)
        continue;
      if (quietAt[b.who] == 0) quietAt[b.who] = now + Rnd(50, 160);
      if (now < quietAt[b.who]) continue;
      ToyItem best = null;
      double bw = 0;
      foreach (ToyItem it in items) {
        if (!it.Lying || it.fresh || !HighReach(b, it) || Load(it) != null || !Lends(b, it)) continue;
        double w = R.NextDouble() * Math.Min(3, 0.2 + (now - it.lastPlay) / 1800);
        if (w > bw) {
          bw = w;
          best = it;
        }
      }
      quietAt[b.who] = now + Rnd(240, 560);
      if (best == null) continue;
      K.Log("up here: " + best.n + " " + b.who);
      K.MyTurn(b);
      b.Do("toyup", 1, b.ToyTime(best, false));
      K.MyTurn(null);
      return;
    }
    // it lies up there, and nobody lives there any more: his own after two minutes, anything else after seven. The
    // green one only when its time has come: up there nobody gets at it
    foreach (ToyItem it in items) {
      IntPtr h = EdgeOf(it);
      if (h == IntPtr.Zero || !it.Lying || UpWith(it) != null || it.n == "nuke" && !(it.armed || Due(it))) {
        alone.Remove(it);
        continue;
      }
      double t;
      if (!alone.TryGetValue(it, out t)) alone[it] = t = now;
      Buddy k = Keeper(it);
      if (now - t < (it.n == "nuke" ? 45 : k != null ? 120 : 420) || now < pullAt || it.fresh && !it.high) continue;
      foreach (Buddy b in Two) {
        if (k != null && b != k || b.surf != "ground" || b.mon != it.mon || !AtEase(b) || K.pairNext != null
            || b.next != null || K.HandOn(b) || now - K.lastKeyAt < 5 || K.LivesUp(b, h)
            || float.IsNaN(b.OffEnd(it, h)))
          continue;
        pullAt = now + Rnd(200, 400);
        K.Log("pulls down " + it.n + " " + b.who);
        K.MyTurn(b);
        b.Do("toydown", 1, b.PullDown(it, h));
        K.MyTurn(null);
        return;
      }
    }
  }
  // his own thing lies on the floor, and he sits up there (from KeepStep). A little after he has come up, and later now and then
  bool FetchUp(Buddy b, Keep k, ToyItem it) {
    if (!b.Low3 || it.n == "board" || !it.Lying || it.b.on != 1 || Load(it) != null || it.mon != b.mon
        || K.pairNext != null || !AtEase(b) || now > k.until || now - it.thrown < 20 || now - k.leftAt < 600)
      return false;
    if (k.upFor != b.winH) {
      k.upFor = b.winH;
      k.fetchAt = now + Rnd(8, 22);
    }
    if (now < k.fetchAt) return false;
    k.fetchAt = now + Rnd(200, 480);
    int side;
    float x = HighPlace(b, it, out side), stand, hang;
    if (float.IsNaN(x) || !b.Hoist(it, x, side, out stand, out hang)) {
      K.Log("no room up there for " + it.n + " " + b.who);
      return false;
    }
    K.Log("pulls up " + it.n + " " + b.who);
    K.Tell("small", "pull up " + it.n, b.who);
    K.MyTurn(b);
    b.Do("toyup", 1, b.PullUp(it));
    K.MyTurn(null);
    return true;
  }

  // ---------- over the edge ----------
  readonly Dictionary<ToyItem, float> layAt = new Dictionary<ToyItem, float>();
  readonly Dictionary<ToyItem, Buddy> layBy = new Dictionary<ToyItem, Buddy>();
  void LayNot(ToyItem it) {
    layAt.Remove(it);
    layBy.Remove(it);
  }
  void Falls() {
    foreach (ToyItem it in items) {
      if (it.b.on > 7 && it.Free) {
        Buddy b = UpWith(it);
        if (b != null) {
          layAt[it] = it.b.Low;
          layBy[it] = b;
        } else LayNot(it);
        continue;
      }
      float y;
      if (!layAt.TryGetValue(it, out y)) continue;
      if (!it.Free || it.b.on == 1) {
        LayNot(it);
        continue;
      }
      if (it.b.on != 0 || it.b.vy < 60 || it.b.Low < y + 5 * it.mon.u) continue;
      Buddy z = layBy[it];
      LayNot(it);
      if (!z.Out || !z.High || z.Asleep || !z.Calm || z.Cutting || K.duo != null || K.HandOn(z) || K.FullFront)
        continue;
      K.Log("over the edge: " + it.n + " " + z.who);
      K.MyTurn(z);
      z.Over("toyhit", z.LookAfter(it));
      K.MyTurn(null);
    }
    if (layAt.Count > 0) foreach (ToyItem it in new List<ToyItem>(layAt.Keys)) if (!items.Contains(it)) LayNot(it);
    if (alone.Count > 0)
      foreach (ToyItem it in new List<ToyItem>(alone.Keys)) if (!items.Contains(it)) alone.Remove(it);
  }
  // he sits in it up there, and the window moves: it stays under him, whatever the weights would do with it
  void Glue() {
    foreach (ToyItem it in items) {
      Buddy b = it.rider;
      it.b.glued = b != null && b.High;
      if (!it.b.glued) {
        it.winW = -1;
        continue;
      }
      RectangleF r = b.winR;
      if (it.winW > 0) {
        float dx = r.Left - it.winX;
        float dw = Math.Abs(r.Width - it.winW), dr = Math.Abs(r.Right - it.winX - it.winW);
        if (dw > 1.5f && dr < 1.5f || dw > 0.5f && dr < 0.5f) dx = 0;
        if (dx != 0 || Math.Abs(b.Y - it.b.Low) > 0.05f) {
          it.b.x += dx;
          it.b.y += b.Y - it.b.Low;
          it.b.Turned();
        }
      }
      it.winX = r.Left;
      it.winW = r.Width;
      it.glueX = it.b.x;
    }
  }
  // after the weights: the edge that moves has pushed it as well
  void Glued() {
    foreach (ToyItem it in items)
      if (it.rider != null && it.winW > 0 && it.rider.High) {
        it.b.x = it.glueX;
        it.b.vx = it.b.vy = it.b.w = 0;
        it.b.a = 0;
        it.b.Turned();
        it.b.y += it.rider.Y - it.b.Low;
        it.b.Turned();
        it.touched = true;
      }
  }
}

partial class Buddy {
  public bool High {
    get { return surf == "win" && !losing && winH != IntPtr.Zero && !Movie.Ours(winH) && winH != BoxWorld.BAR; }
  }
  public bool Stands { get { return surf == "ground" || High; } }
  public float Sole { get { return High ? Y : mon.ground; } }
  // where he may stand
  float EndLo { get { return High ? spanL : mon.Min; } }
  float EndHi { get { return High ? spanR : mon.Max; } }
  // where a thing may lie
  float RimLo { get { return High ? spanL - 5.5f * u : mon.work.Left; } }
  float RimHi { get { return High ? spanR + 5.5f * u : mon.work.Right; } }
  bool OnMine(ToyItem o) { return High ? Math.Abs(o.b.Low - Y) < 4 * u : o.b.Low > mon.ground - 4 * u; }
  // the other one is there: nothing is put down in him
  bool OnOther(float x, float half) {
    if (!High) return false;
    Buddy o = K.Other(this);
    return o.Out && !o.away && o.surf == "win" && o.winH == winH && Math.Abs(o.X - x) < half + 7.5f * u;
  }
  // towards the end of the window that is nearer, and not past the other one
  int Outward {
    get {
      Buddy o = K.Other(this);
      if (o.Out && !o.away && o.surf == "win" && o.winH == winH && Math.Abs(o.X - X) < 60 * u)
        return o.X > X ? -1 : 1;
      return X - spanL < spanR - X ? -1 : 1;
    }
  }

  // ---------- fishing over the edge ----------
  // on the message box at its end, so that the line hangs down beside it and never over what the owner writes. On a window at its end when that is near
  IEnumerator RodSeat() {
    if (!High) {
      yield return SitDown(false);
      yield break;
    }
    int d = Outward;
    float e = d < 0 ? SurfMin() : SurfMax();
    if ((BarEye.IsBar(winH) || Math.Abs(e - X) < 130 * u) && Math.Abs(e - X) > 2 * u) yield return Go(e, "walk");
    if (!Stands) yield break;
    dir = d;
    yield return SitDown(false);
    dir = d;
  }
  float LineX(float x) {
    if (!High || !BarEye.IsBar(winH)) return x;
    return dir > 0 ? Math.Max(x, winR.Right + 3 * u) : Math.Min(x, winR.Left - 3 * u);
  }
  float LineY(float x) {
    float low = mon.ground - 1.2f * u;
    if (!High) return low;
    return x < winR.Left - u || x > winR.Right + u ? Math.Min(low, Y + 75 * u) : Math.Min(low, Y + 27 * u);
  }

  // ---------- something without a use up here ----------
  // the ball, the board, the car: he pushes it a little with one paw. It may well roll over the edge
  public IEnumerator Nudge(ToyItem it) {
    if (!it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 42;
    EyesOn(it);
    P.eyes = who == 1 ? "big" : "sly";
    if (Chance(0.6)) SayV("toy.up.nudge");
    yield return 1.6f;
    if (!it.Free) yield break;
    yield return Beside(it, 0.3f, null);
    P.lean = 6;
    P.a1 = 0.5f;
    P.f1 = 3;
    yield return 0.25f;
    if (it.Free && Near(it, 4)) Bx.Push(this, it, dir * Rnd(24, 60) * s, it.b.vy, 0);
    yield return 0.3f;
    P.lean = 0;
    DryArms();
    yield return Watch2(it, 2.2);
    P.eyes = null;
  }
  public IEnumerator LookAfter(ToyItem it) {
    float l0 = P.lean;
    dir = it.b.x > X ? 1 : -1;
    if (!Low3) P.turn = 40;
    P.eyes = "big";
    double t0 = Now;
    while (Now - t0 < 1.5) {
      P.lx = Cl((it.b.x - X) / (60 * s), -1, 1);
      P.ly = Cl((it.b.y - Centre.y) / (90 * s), -1, 1);
      P.lean = 8;
      yield return null;
    }
    P.lean = l0;
    P.eyes = who == 1 ? "sad" : null;
    SayV("toy.up.fell");
    yield return 2.1f;
    P.eyes = null;
    P.lx = P.ly = 0;
  }

  // ---------- on a line ----------
  // Where he stands to pull and where it hangs. At the end of the window when there is air beside it, else in front
  // of it. The message box: only beside it
  public bool Hoist(ToyItem it, float x, int side, out float stand, out float hang) {
    float half = it.d.w * it.b.k;
    stand = side < 0 ? SurfMin() : SurfMax();
    hang = side < 0 ? winR.Left - half - 2 * u : winR.Right + half + 2 * u;
    bool bar = BarEye.IsBar(winH), air = hang - half > mon.work.Left + u && hang + half < mon.work.Right - u
        && Math.Abs(stand - (side < 0 ? winR.Left : winR.Right)) < 12 * u;
    if (air && (bar || Math.Abs(stand - X) < 110 * u)) return true;
    if (bar) return false;
    stand = x - side * (half + 8.5f * u);
    hang = x;
    return stand >= SurfMin() - 1 && stand <= SurfMax() + 1;
  }
  // the hook flies over to it. ax, ay = the corner the line goes over (NaN: straight)
  IEnumerator Cast(ToyItem it, float ax, float ay) {
    P.a1 = 2.3f;
    P.f1 = 1;
    P.lean = -7;
    yield return 0.3f;
    P.a1 = 0.8f;
    P.f1 = 3;
    P.lean = 9;
    double t0 = Now;
    while (it.Free && Now - t0 < 0.55) {
      float k = Ease((float)((Now - t0) / 0.55));
      V h = Hand(1);
      if (float.IsNaN(ax)) Rope(h, it.b.x, it.b.High, k);
      else if (k < 0.6f) Bx.Line(mon, h.x, h.y, Lerp(h.x, ax, k / 0.6f), Lerp(h.y, ay, k / 0.6f), 0, LINE);
      else {
        float j = (k - 0.6f) / 0.4f;
        Over2(h, ax, ay, Lerp(ax, it.b.x, j), Lerp(ay, it.b.High, j));
      }
      yield return null;
    }
  }
  // the way of the line from his paw to it. At the message box it runs down beside it, never in front of what is written there
  void Rope(V h, float x, float y, float k) {
    List<V> l = new List<V>();
    l.Add(h);
    if (High && BarEye.IsBar(winH)) {
      float cx = dir < 0 ? winR.Left - 2 * u : winR.Right + 2 * u, at = Math.Abs(x - h.x) < 1 ? y : h.y +
          (y - h.y) * (cx - h.x) / (x - h.x);
      bool inward = (x - cx) * dir < 0;
      if (y > winR.Top && (inward || (cx - h.x) * dir > 0 && at > winR.Top - u)) {
        l.Add(new V(cx, winR.Top - u));
        if (inward) l.Add(new V(cx, Math.Min(Math.Max(winR.Bottom, appR.Bottom) + 2 * u, y)));
      }
    }
    l.Add(new V(x, y));
    float all = 0;
    for (int i = 1; i < l.Count; i++)
      all += (float)Math.Sqrt((l[i].x - l[i - 1].x) * (l[i].x - l[i - 1].x) +
          (l[i].y - l[i - 1].y) * (l[i].y - l[i - 1].y));
    all *= k;
    for (int i = 1; i < l.Count && all > 0.5f; i++) {
      float dx = l[i].x - l[i - 1].x, dy = l[i].y - l[i - 1].y, d = (float)Math.Sqrt(dx * dx + dy * dy);
      if (d < 0.5f) continue;
      float f = Math.Min(1, all / d);
      Bx.Line(mon, l[i - 1].x, l[i - 1].y, l[i - 1].x + dx * f, l[i - 1].y + dy * f, 0, LINE);
      all -= d;
    }
  }
  void Over2(V h, float ax, float ay, float x, float y) {
    Bx.Line(mon, h.x, h.y, ax, ay, 0, LINE);
    Bx.Line(mon, ax, ay, x, y, 0, LINE);
  }
  void Heave(float e, float w) {
    float p = Math.Max(0, Sin2(e * 5.2));
    P.lean = -3 - 11 * p * w;
    P.a0 = P.a1 = 0.7f + 0.8f * p;
    P.f0 = P.f1 = 3 - p;
    P.eyes = w > 0.6f ? "strain" : null;
    P.q = 0.05f * p;
  }
  public IEnumerator PullUp(ToyItem it) {
    yield return StandUp();
    int side;
    float x = Bx.HighPlace(this, it, out side), stand, hang;
    if (!High || !it.Free || float.IsNaN(x) || !Hoist(it, x, side, out stand, out hang)) yield break;
    yield return Go(stand, "walk");
    if (!High || !it.Free) yield break;
    dir = Math.Abs(hang - X) < u ? side : hang > X ? 1 : -1;
    P.turn = 38;
    P.ly = 1;
    P.lx = 0.5f * dir;
    P.lean = 7;
    yield return 0.6f;
    if (Chance(0.6)) {
      SayV("toy.up.fetch");
      yield return 1.7f;
    }
    P.lx = 0;
    if (!High || !it.Free) yield break;
    float wx = winR.Left, w = Cl(it.d.mass / 1.6f, 0.4f, 1);
    yield return Cast(it, float.NaN, 0);
    if (!High || !it.Free) {
      P.lean = 0;
      DryArms();
      yield break;
    }
    hang += winR.Left - wx;
    wx = winR.Left;
    TBody b = it.b;
    Bx.InPaw(it, this, "scene");
    float x0 = b.x, y0 = b.y, a0 = (float)Math.IEEERemainder(b.a, 6.2831853);
    double t0 = Now;
    // along the floor until it is under him, then up in pulls
    float T1 = Cl(Math.Abs(hang - x0) / (210 * s), 0.35f, 5), T2 = Cl((y0 - Sole) / (190 * s), 1.3f, 5);
    bool up = false;
    while (Has(it) && High) {
      hang += winR.Left - wx;
      wx = winR.Left;
      float e = (float)(Now - t0), k1 = Ease(e / T1), k2 = Cl((e - T1) / T2, 0, 1), st = k2 +
          (k2 > 0.02f && k2 < 0.97f ? 0.028f * Sin2(e * 5.2) : 0);
      if (!up && k2 > 0) {
        up = true;
        q.v -= 2;
      }
      b.x = Lerp(x0, hang, k1) + (up ? 1.6f * u * Sin2(e * 2.6) * (1 - k2) : 0);
      b.a = Lerp(a0, 0, k1) + (up ? 0.13f * Sin2(e * 2.6 + 0.6) * (1 - 0.6f * k2) : 0.05f * Sin2(e * 9));
      b.Turned();
      float hangs = b.Low - b.y;
      b.y = Lerp(Math.Min(y0, mon.ground - hangs), Sole - 2.5f * u - hangs, Cl(st, 0, 1));
      b.Turned();
      Heave(e, w);
      P.ly = 1 - 0.7f * k2;
      V h = Hand(1);
      Rope(h, b.x, b.High, 1);
      if (k2 >= 1) break;
      yield return null;
    }
    P.lean = P.q = P.ly = 0;
    P.eyes = null;
    DryArms();
    if (!Has(it) || !High) yield break;
    Bx.InPaw(it, this, "arms");
    Holds("arms");
    q.v += 3;
    P.eyes = who == 1 ? "happy" : null;
    yield return 0.35f;
    if (!Has(it)) yield break;
    if (Chance(0.5)) {
      SayV("toy.up.done", 1);
      yield return 1.5f;
      if (!Has(it)) yield break;
    }
    P.eyes = null;
    if (Bx.Keeper(it) == this) yield return KeepHome(it, false);
    else yield return PutUp(it);
  }
  // to its place up here. No room any more: over the edge with it
  IEnumerator PutUp(ToyItem it) {
    int side;
    float x = Bx.HighPlace(this, it, out side);
    P.dangle = 0;
    if (float.IsNaN(x)) {
      dir = Outward;
      Bx.Loose(it, dir * 70 * s, -80 * s);
      yield break;
    }
    Holds("arms");
    yield return Go(x - side * (it.d.w * it.b.k + 8.5f * u), "walk");
    if (!Has(it) || !High) yield break;
    dir = side;
    P.turn = 42;
    yield return 0.2f;
    yield return SetDown(it, 1.5f);
    P.turn = 20;
    yield return 0.3f;
  }
  // at which end of the window it comes down: where he can stand beside it. NaN: at neither
  public float OffEnd(ToyItem it, IntPtr h) {
    RectangleF r;
    bool gone;
    if (!K.W.WinRect(h, out r, out gone) || gone) return float.NaN;
    float half = it.d.w * it.b.k, best = float.NaN;
    foreach (int d in new int[] { -1, 1 }) {
      float e = d < 0 ? r.Left : r.Right, to = e + d * (2 * half + 13 * u);
      if (to < mon.Min || to > mon.Max) continue;
      if (float.IsNaN(best) || Math.Abs(e - it.b.x) < Math.Abs(best - it.b.x)) best = e;
    }
    return best;
  }
  public IEnumerator PullDown(ToyItem it, IntPtr h) {
    float e0 = OffEnd(it, h);
    if (float.IsNaN(e0)) yield break;
    int d = e0 < it.b.x ? -1 : 1;
    float half = it.d.w * it.b.k;
    yield return StandUp();
    yield return Go(e0 + d * (2 * half + 14 * u), "walk");
    if (surf != "ground" || !it.Free) yield break;
    dir = -d;
    P.turn = 34;
    P.ly = -1;
    P.lx = 0.5f * dir;
    P.eyes = "big";
    yield return 0.7f;
    SayV("toy.up.down");
    yield return 1.8f;
    P.eyes = null;
    if (!it.Free || it.b.on < 8) yield break;
    float cx = e0 + d * 2 * u, cy = it.b.High - 9 * u;
    yield return Cast(it, cx, cy);
    if (!it.Free || surf != "ground") {
      P.lean = 0;
      DryArms();
      yield break;
    }
    TBody b = it.b;
    Bx.InPaw(it, this, "scene");
    float x0 = b.x, y0 = b.y, x1 = e0 + d * (half + 2 * u), w = Cl(it.d.mass / 1.6f, 0.4f, 1), T =
        Cl(Math.Abs(x1 - x0) / (170 * s), 0.5f, 6);
    double t0 = Now;
    while (Has(it) && surf == "ground") {
      float e = (float)(Now - t0), k = Cl(e / T, 0, 1);
      b.x = Lerp(x0, x1, k);
      b.y = y0 - (k > 0.02f && k < 1 ? 0.5f * u * Math.Abs(Sin2(e * 9)) : 0);
      b.a = 0.05f * Sin2(e * 9);
      b.Turned();
      Heave(e, w);
      P.ly = -0.8f;
      V p = Hand(1);
      if ((b.x - cx) * d > -u) Bx.Line(mon, p.x, p.y, b.x, b.High, 0, LINE);
      else Over2(p, cx, cy, b.x, b.High);
      if (k >= 1) break;
      yield return null;
    }
    P.lean = P.q = 0;
    P.eyes = null;
    DryArms();
    if (!Has(it)) yield break;
    Bx.Loose(it, d * 25 * s, 0);
    P.eyes = "big";
    yield return Watch2(it, 1.2);
    P.eyes = "happy";
    yield return 0.9f;
    P.eyes = null;
  }
}
