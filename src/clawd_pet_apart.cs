// Clawd the desktop pet: never one inside the other.
// The seat he remembers is a place on the window, not on the screen.
// On the lower edge of the player it is the same check, only the places are kept there (Movie.TooNear, Movie.Over in
// clawd_pet_sill.cs). Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Drawing;

partial class PetBrain {
  // closer than this from middle to middle is in each other (side by side they sit 17 apart on the message box, 24 everywhere else)
  public const float BODY = 14;
  double closeFor, overDone = -9;
  readonly double[] restAt = new double[3];
  // both on the same thing, and nobody is being carried about
  public bool OnSame(Buddy b, Buddy o) {
    return b.Out && o.Out && !b.away && !o.away && b.OnSurf && o.OnSurf && b.surf == o.surf && b.mon.All == o.mon.All
        && b.winH == o.winH && !b.scripted && !o.scripted && Math.Abs(b.Y - o.Y) < 6 * b.u;
  }
  public bool InHim(Buddy b) {
    Buddy o = Other(b);
    return duo == null && OnSame(b, o) && !o.Moving && float.IsNaN(o.goalX) && Math.Abs(o.X - b.X) < BODY * b.u;
  }
  // the other one walks the same way right in front of him
  public bool Behind(Buddy b, int sg) {
    Buddy o = Other(b);
    if (duo != null || !o.Moving || float.IsNaN(o.goalX) || Math.Sign(o.goalX - o.X) != sg || !OnSame(b, o))
      return false;
    float d = (o.X - b.X) * sg;
    return Math.Abs(d) < 16 * b.u && (d > 0 || d == 0 && b.who == 2);
  }
  // he walks past the other one, who sits or stands there: with quick steps
  public bool Through(Buddy b) {
    Buddy o = Other(b);
    return duo == null && !o.Moving && OnSame(b, o) && Math.Abs(o.X - b.X) < 17 * b.u;
  }
  // his seat, but not where the other one is
  Seat Space(Buddy b, Seat q) {
    if (q == null || duo != null || !b.OnSurf) return q;
    Buddy o = Other(b);
    float at = PlaceOf(o, q.mon, q.win);
    if (float.IsNaN(at) || Math.Abs(at - q.x) >= BODY * b.u) return q;
    // he sits there already and the other one is only on his way: that one finds another place
    if (b.Low3 && b.Perch == q.win && (b.Scoots || Math.Abs(b.X - q.x) < 5 * b.u)
        && (o.Moving || Math.Abs(o.X - q.x) >= BODY * b.u))
      return q;
    float g = Beside(b.mon, q.win != IntPtr.Zero && BarEye.IsBar(q.win)), n =
        Near(b, q.mon.All, q.win, q.x, at, 0.97f * g);
    if (float.IsNaN(n)) n = Near(b, q.mon.All, q.win, q.x, at, BODY * b.u);
    if (float.IsNaN(n)) return q;
    Seat r = new Seat();
    r.mon = q.mon;
    r.win = q.win;
    r.spot = q.spot;
    r.fav = q.fav;
    r.x = n;
    b.Claim(n, q.win);
    return r;
  }
  // Every picture: are they in each other? Passing by takes less than a second. Whoever came last moves over, unless
  // he is busy with something big and the other one is not
  void ApartStep(double t, float dt) {
    PartSlide(dt);
    foreach (Buddy b in new Buddy[] { A, B })
      if (!b.OnSurf || b.scripted || b.Moving || !float.IsNaN(b.goalX)) restAt[b.who] = t;
    bool on = duo == null && !leaving && !A.freeX && !B.freeX && OnSame(A, B)
        && (Film.Pair2 ? Film.TooNear : Math.Abs(A.X - B.X) < BODY * A.u);
    foreach (Buddy b in new Buddy[] { A, B }) b.OverStep(dt);
    if (!on) {
      closeFor = 0;
      return;
    }
    closeFor += dt;
    bool still = !A.Moving && !B.Moving && float.IsNaN(A.goalX) && float.IsNaN(B.goalX);
    if (closeFor < (still ? 0.35 : 0.6) || A.Scoots || B.Scoots) return;
    if (t - overDone < (still ? 0.3 : 0.9)) return;
    if (closeFor < 1.7 && (Leaves(A, B) || Leaves(B, A))) return;
    Buddy go = restAt[1] == restAt[2] ? (A.who == 2 ? A : B) : restAt[1] > restAt[2] ? (A.who == 1 ? A : B)
        : A.who == 2 ? A : B;
    if (Heavy(go) && !Heavy(Other(go))) go = Other(go);
    if (!MoveOver(go)) MoveOver(Other(go));
  }
  // on his way out of it already
  static bool Leaves(Buddy b, Buddy o) {
    return !float.IsNaN(b.goalX) && Math.Abs(b.goalX - (float.IsNaN(o.goalX) ? o.X : o.goalX)) >= BODY * b.u;
  }
  // up and busy: he keeps his place, and the one who sits there makes room (asleep, too)
  static bool Heavy(Buddy b) { return b.act != null && b.act.prio > 0 && !b.Low3; }
  // both came off something in the same moment: the one who speaks first speaks for both, until that is over
  public bool Echo(Buddy b) {
    if (!(b.Is("hopoff") || b.Is("falling") || b.Is("thrown") || b.Is("holdon") || b.surf == "air"
        && (b.longFall || b.ball)))
      return false;
    Buddy o = Other(b);
    double t = tNow;
    if (Math.Abs(b.offAt - o.offAt) > 1.5 || t - Math.Max(b.offAt, o.offAt) > 7) return false;
    return b.saidAt < b.offAt - 0.05 && o.saidAt >= o.offAt - 0.05;
  }
  // both slide along the floor side by side after they were shaken off: not one in the other
  void PartSlide(float dt) {
    if (duo != null || !(A.Is("thrown") && B.Is("thrown")) || !A.Out || !B.Out || A.mon.All != B.mon.All
        || Math.Abs(A.Y - B.Y) > 6 * A.u || !(A.OnSurf || A.ball) || !(B.OnSurf || B.ball) || A.ball && B.ball)
      return;
    float g = 22 * A.u, d = B.X - A.X, a = Math.Abs(d);
    if (a >= g) return;
    int sd = a < 0.5f ? 1 : Math.Sign(d);
    float k = Math.Min(g - a, 34 * A.u * dt);
    bool ma = A.OnSurf && A.Moving && float.IsNaN(A.goalX), mb = B.OnSurf && B.Moving && float.IsNaN(B.goalX);
    if (!ma && !mb) return;
    if (ma) A.X = Cl(A.X - sd * (mb ? k / 2 : k), A.mon.Min, A.mon.Max);
    if (mb) B.X = Cl(B.X + sd * (ma ? k / 2 : k), B.mon.Min, B.mon.Max);
  }
  bool MoveOver(Buddy b) {
    // where he belongs anyway
    Buddy o = Other(b);
    if (HandOn(b) || Box.On(b)) return false;
    if (b.OnEdge) {
      if (!Film.Over(b)) return false;
      overDone = tNow;
      return true;
    }
    float at = float.IsNaN(o.goalX) ? o.X : o.goalX, g = Beside(b.mon, OnBar(b)), side = b.X > at || b.X == at
        && b.who == 2 ? 1 : -1, want = at + side * 1.03f * g, x = float.NaN;
    Seat q = SeatFor(b);
    if (q != null && q.win == b.Perch && q.mon.All == b.mon.All && Math.Abs(q.x - at) >= BODY * b.u
        && Math.Abs(q.x - o.X) >= BODY * b.u && Math.Abs(q.x - b.X) < 60 * b.u)
      x = q.x;
    if (float.IsNaN(x)) x = Near(b, b.mon.All, b.Perch, want, at, 0.97f * g);
    if (float.IsNaN(x)) x = Near(b, b.mon.All, b.Perch, want, at, BODY * b.u);
    if (float.IsNaN(x) || Math.Abs(x - b.X) > 90 * b.u && !b.Low3) return false;
    overDone = tNow;
    b.Claim(x, b.Perch);
    if (b.stayAt != null && tNow < b.stayUntil) { b.stayAt.x = x; }
    if (b.seat != null && b.seat.win == b.Perch && b.seat.mon.All == b.mon.All) {
      Seat s = b.seat;
      b.seat = new Seat();
      b.seat.mon = s.mon;
      b.seat.win = s.win;
      b.seat.spot = s.spot;
      b.seat.fav = s.fav;
      b.seat.x = x;
    }
    b.Log("moves over by " + Math.Round((x - b.X) / b.u) + " units, " + (b.act == null ? "-" : b.act.name));
    if (b.Low3 && Math.Abs(x - b.X) < 40 * b.u) b.StartScoot(x);
    else {
      b.Unsit();
      b.SetGait("trot");
      b.goalX = x;
    }
    return true;
  }
}

partial class Buddy {
  // the window goes to the side: the places he remembers on it go along
  void Carry(float dx) {
    claim += dx;
    Seat a = seat, c = stayAt;
    if (a != null && a.win == winH && a.win != IntPtr.Zero) a.x += dx;
    if (c != null && c != a && c.win == winH && c.win != IntPtr.Zero) c.x += dx;
    if (!float.IsNaN(overTo)) overTo += dx;
  }
  // ---------- both come off at once ----------
  // The second one notices a moment later than the first, comes down beside him and leaves the talking to him
  // offAt: when he last came off something without wanting to
  double lateAt;
  string lateSay;
  public double offAt = -99;
  bool TooSoon(string say) {
    if (lateAt > 0) return K.tNow < lateAt;
    Buddy o = K.Other(this);
    if (!(surf == "win" || Holding) || !(o.surf == "air" && (o.longFall || o.ball) && K.tNow - o.airSince < 0.12)) {
      offAt = K.tNow;
      return false;
    }
    lateAt = K.tNow + Rnd(0.15, 0.32);
    lateSay = say;
    losing = true;
    P.eyes = "big";
    return true;
  }
  // true = go on as usual
  bool LateFall(double t) {
    if (surf != "win" && surf != "wall" || !losing) {
      lateAt = 0;
      return true;
    }
    if (t < lateAt) return false;
    Fall(lateSay);
    lateAt = 0;
    offAt = t;
    return true;
  }
  // how long the second one stands there before he sees it too
  float LateBy() {
    Buddy o = K.Other(this);
    offAt = K.tNow;
    return o.Out && o.mon.All == mon.All && K.tNow - o.offAt < 0.5 ? Rnd(0.22, 0.45) : 0;
  }
  // in the air: not down onto the other one, and not to the same place as he
  void PartAir(ref float nx, float ny, float dt) {
    Buddy o = K.Other(this);
    if (!o.Out || o.away || o.mon.All != mon.All || o.scripted || o.ball || !(o.OnSurf || o.surf == "air")
        || o.OnSurf && (o.Y < ny - 4 * u || K.SurfaceUnder(this) < o.Y - 2))
      return;
    float g = 24 * u, d = nx - o.X, a = Math.Abs(d);
    if (a >= g) return;
    int sd = a < 0.5f * u ? who == 1 ? -1 : 1 : Math.Sign(d);
    if (o.OnSurf && (sd < 0 ? o.X - g < mon.work.Left + 7 * u : o.X + g > mon.work.Right - 7 * u)) sd = -sd;
    // not into the message box: then the other one makes room
    float x = nx + sd * Math.Min(g - a, Math.Max(110 * s, (g - a) * 10) * dt);
    RectangleF r;
    if (K.BarSolid(this, out r) && ny > r.Top + 1 && ny - 12 * u < r.Bottom
        && (sd > 0 ? nx <= r.Left && x + 6.2f * u > r.Left : nx >= r.Right && x - 6.2f * u < r.Right))
      return;
    nx = Cl(x, mon.work.Left + 7 * u, mon.work.Right - 7 * u);
    if (VX * sd < 0) VX *= 1 - Math.Min(1, 8 * dt);
  }
  // it is over: the one who came down second goes over to the first
  IEnumerator Rejoin() {
    Buddy o = K.Other(this);
    if (K.tNow - o.offAt > 6 || offAt < o.offAt || offAt == o.offAt && who == 1 || !o.OnSurf || o.surf != surf
        || o.winH != winH || o.mon.All != mon.All || K.duo != null)
      yield break;
    double t0 = Now;
    while (o.Moving && Now - t0 < 2) yield return null;
    float g = 26 * u;
    if (Math.Abs(o.X - X) < 1.6f * g || !OnSurf || !o.OnSurf) yield break;
    float x = o.X + (X > o.X ? g : -g);
    yield return Go(Room(x), "walk");
    if (OnSurf) {
      dir = o.X > X ? 1 : -1;
      P.turn = 30;
      yield return 0.6f;
    }
  }
  // on his bottom to the side, three little hitches a second, without getting up
  float overTo = float.NaN;
  double overAt;
  IntPtr overOn;
  public bool Scoots { get { return !float.IsNaN(overTo); } }
  public void StartScoot(float x) {
    overTo = x;
    overOn = winH;
    overAt = K.tNow;
    goalX = float.NaN;
  }
  public void Unsit() { if (Low3) { P.sit = P.dangle = P.loaf = 0; } }
  public void OverStep(float dt) {
    if (float.IsNaN(overTo)) return;
    float d = Cl(overTo, Slo, Shi) - X;
    if (!OnSurf || scripted || !float.IsNaN(goalX) || winH != overOn || Math.Abs(d) < 0.3f * u || K.tNow - overAt > 4) {
      overTo = float.NaN;
      return;
    }
    double e = (K.tNow - overAt) * 3.4;
    float k = (float)Math.Abs(Math.Sin(e * Math.PI)), v = Math.Min((12 + 44 * k) * u, 5 * u + Math.Abs(d) * 9),
        step = Math.Sign(d) * Math.Min(Math.Abs(d), v * dt);
    float c = claim;
    X += step;
    hipPrev = new V(hipPrev.x + step, hipPrev.y);
    for (int i = 0; i < 4; i++) {
      footW[i] += step;
      stepX[i] += step;
    }
    claim = c;
    accLean = Cl(accLean + Math.Sign(d) * k * 30 * dt, -7, 7);
    if ((int)e != (int)((K.tNow - dt - overAt) * 3.4)) q.v -= 1.6f;
  }
}
