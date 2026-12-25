// Clawd the desktop pet: they ride along on moving windows, hold on and swing.
//   * How far a window goes does not matter any more, only how hard it pulls: speeding up, braking, turning round, and a little wind. That is
//     measured over about a sixth of a second, so one late picture is nothing (Pulls).
//   * Calm: he leans against it. Quick: he grabs the edge with both paws and flies behind it. Very quick, or stopped at once: he hangs
//     from the edge and swings, a real pendulum, a few times smaller and smaller, then he pulls himself up. Only a wild shake or a hard throw that
//     lasts costs him his grip: first the one paw, then the other, and he flies off as fast as the window went.
//   * The top edge of a window is one piece from one screen to the next one (ComputePlats). Whoever rides on it is in that room as soon as his
//     middle is over there (RoomStep), and his size goes over by itself (clawd_pet_size.cs).
//   * A window half off the screen: he shuffles along it to the part one can see. Right up at the top he hangs in front of it. Low: he steps down.
// Every speed in here is meant in pixels of 0.2766 mm (an ordinary 24 inch screen), so it is the same pull of the
// hand on every screen. Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

class HoldState {
  public const int FLY = 0, SWING = 1, UP = 2;
  // ox = where the paws are along the window, A = which way he hangs (0 = straight down, more = to the right, in radians), W = how fast that changes
  public int st;
  public bool one, top, again;
  public float ox, A, W, lead = 1, k, kT = 0.16f, grip = 1, tough = 1, most;
  public float arm = 1, damp = 2, rest = 0.3f;
  public double t0, calmAt, weakAt, seenAt, topTill;
  public V from, pawFrom;
  public float rot0;
  public int swings;
  public float wide;
  float lastA;
  public Buddy foot;
  public bool falls;
  public void Count(float dt) {
    wide = Math.Max(Math.Abs(A), wide - 0.45f * dt);
    if (A * lastA < 0 && Math.Abs(W) > 1.2f) swings++;
    if (A != 0) lastA = A;
    most = Math.Max(most, Math.Abs(A));
  }
}

partial class PetBrain {
  // as far as one can see a window's top edge at this height, from this screen on to every one that touches it
  public void Sight(Mon m, float y, out float lo, out float hi) {
    m = m.All;
    lo = m.work.Left;
    hi = m.work.Right;
    Mon a = m;
    for (int i = 0; i < 6; i++) {
      Mon n = Touching(a, -1, y);
      if (n == null) break;
      a = n;
      lo = n.work.Left;
    }
    a = m;
    for (int i = 0; i < 6; i++) {
      Mon n = Touching(a, 1, y);
      if (n == null) break;
      a = n;
      hi = n.work.Right;
    }
  }
  public Mon Touching(Mon m, int side, float y) {
    foreach (Mon o in mons)
      if (o != m && Math.Abs(side < 0 ? o.scr.Right - m.scr.Left : o.scr.Left - m.scr.Right) <= 2
          && y > o.scr.Top - 3 && y < o.ground)
        return o;
    return null;
  }
  // the screen right above (-1) or below (1) this one at that place
  public Mon Stacked(Mon m, int side, float x) {
    foreach (Mon o in mons)
      if (o != m.All && Math.Abs(side < 0 ? o.scr.Bottom - m.scr.Top : o.scr.Top - m.scr.Bottom) <= 2
          && x > o.scr.Left && x < o.scr.Right)
        return o;
    return null;
  }
  bool Rides(IntPtr h) {
    return A.winH == h && (A.surf == "win" || A.surf == "wall") || B.winH == h
        && (B.surf == "win" || B.surf == "wall");
  }
  // the pieces of a top edge, screen by screen from the left, put together where the screens touch
  static List<float[]> Joined(List<Plat> l, float inn, float least) {
    List<Plat> s = new List<Plat>(l);
    s.Sort(delegate(Plat a, Plat b) { return a.mon.scr.Left.CompareTo(b.mon.scr.Left); });
    List<float[]> r = new List<float[]>();
    Plat was = null;
    foreach (Plat p in s) {
      // over there it lies only in front of the taskbar yet
      bool near = was != null && Math.Abs(was.mon.scr.Right - p.mon.scr.Left) <= 2;
      if (near && p.raw.Count == 0 && r.Count > 0 && r[r.Count - 1][1] >= was.mon.work.Right - 1)
        r[r.Count - 1][1] = Math.Max(r[r.Count - 1][1], Math.Min(p.w.r.Right, p.mon.work.Left));
      if (near && was.raw.Count == 0 && p.raw.Count > 0 && p.raw[0][0] <= p.mon.work.Left + 1) {
        p.raw[0][0] = Math.Min(p.raw[0][0], Math.Max(p.w.r.Left, was.mon.work.Right));
      }
      for (int i = 0; i < p.raw.Count; i++) {
        float[] a = p.raw[i];
        if (i == 0 && was != null && r.Count > 0 && Math.Abs(was.mon.scr.Right - p.mon.scr.Left) <= 2
            && a[0] <= p.mon.work.Left + 1 && r[r.Count - 1][1] >= was.mon.work.Right - 1)
          r[r.Count - 1][1] = a[1];
        else r.Add(new float[] { a[0], a[1] });
      }
      was = p;
    }
    r.RemoveAll(delegate(float[] a) { return a[1] - a[0] <= least; });
    foreach (float[] a in r) {
      a[0] += inn;
      a[1] -= inn;
    }
    return r;
  }
  public void DuoOff(Buddy b) { if (duo != null && !Box.Far(b)) EndDuo(); }
  public bool HasToys(Buddy b) {
    foreach (Toy y in toys) if (y.by == b.id) return true;
    return false;
  }
  // two of them at the same window
  public Buddy Partner(Buddy b) {
    Buddy o = Other(b);
    return o.Holding && o.winH == b.winH ? o : null;
  }
}

partial class Buddy {
  // ---------- how hard the window pulls ----------
  // pixels per second squared; FASTEST: slower than this on average nothing ever shakes him off
  public const float GRAB = 6500, SWINGS = 21000, WILD = 42000, FASTEST = 3000;
  const int PN = 64;
  readonly float[] pX = new float[PN], pY = new float[PN];
  readonly double[] pT = new double[PN];
  int pN;
  float carX, carY, stepX0, stepY0;
  double downAt = -9, stirAt = -9;
  IntPtr pullOf;
  // the window's speed, what pulls at him because of it, how much that is, and its speed over the last moment
  public float dragX, dragY, pullX, pullY, pull, rush;
  void PullZero() {
    pN = 0;
    carX = carY = dragX = dragY = pullX = pullY = pull = rush = 0;
  }
  float PastX(double t, float[] a) {
    for (int i = pN - 1; i > 0 && i > pN - PN; i--) {
      double t1 = pT[i % PN], t0 = pT[(i - 1) % PN];
      if (t0 <= t)
        return t1 <= t0 ? a[i % PN] : Lerp(a[(i - 1) % PN], a[i % PN],
            (float)Math.Max(0, Math.Min(1, (t - t0) / (t1 - t0))));
    }
    return a[Math.Max(0, pN - PN + 1) % PN];
  }
  // in every frame he is on a window: how far it went
  void Pulls(float dx, float dy) {
    stepX0 = dx;
    stepY0 = dy;
    double t = K.tNow;
    if (pullOf != winH || pN > 0 && t - pT[(pN - 1) % PN] > 0.6) {
      PullZero();
      pullOf = winH;
    }
    if (pN == 0) {
      pX[0] = pY[0] = 0;
      pT[0] = t - 0.2;
      pN = 1;
      pX[1] = pY[1] = 0;
      pT[1] = t - 0.0001;
      pN = 2;
    }
    float el = (float)Math.Max(0.001, t - pT[(pN - 1) % PN]);
    // no new picture of it for a moment: that is not a stop yet, and when the next one comes the way in between counts as even
    if (K.W.LeftDown()) downAt = t;
    if (Math.Abs(dx) + Math.Abs(dy) > 0.4f) stirAt = t;
    else if (t - stirAt < 0.125 && rush > 0) return;
    carX += dx;
    carY += dy;
    pX[pN % PN] = carX;
    pY[pN % PN] = carY;
    pT[pN % PN] = t;
    pN++;
    const double D = 0.075;
    float mm = mon.mm / 0.2766f, d = (float)D;
    float x1 = PastX(t - D, pX), x2 = PastX(t - 2 * D, pX), y1 = PastX(t - D, pY), y2 = PastX(t - 2 * D, pY), vx =
        (carX - x1) / d, vy = (carY - y1) / d, ax = (carX - 2 * x1 + x2) / (d * d), ay =
        (carY - 2 * y1 + y2) / (d * d), q = 1 - (float)Math.Exp(-el / 0.03);
    // away under his feet is worse than up against them
    dragX += (vx - dragX) * q;
    dragY += (vy - dragY) * q;
    float fx = ax + vx / 0.35f, fy = ay + vy / 0.35f;
    pullX += (fx - pullX) * q;
    pullY += (fy - pullY) * q;
    float down = pullY > 0 ? 0.7f * pullY : 0.3f * pullY;
    pull = (float)Math.Sqrt(pullX * pullX + down * down) * mm;
    rush += ((float)Math.Sqrt(vx * vx + vy * vy) * mm - rush) * (1 - (float)Math.Exp(-el / 0.16));
  }
  // the last piece of a pull may come when the button is up already, and Windows puts a window straight after it was
  // let go of: that is no reason to jump off. Only another size, or somewhere quite different on its own, is
  bool Jumped(float dx, float dy, bool same) {
    return (Math.Abs(dx) > 90 || Math.Abs(dy) > 60)
        && !(K.W.LeftDown() ? same || Math.Abs(dx) < 260 && Math.Abs(dy) < 200 : same
        && (K.tNow - downAt < 1.2 || Math.Abs(dx) < 420 && Math.Abs(dy) < 320));
  }
  float HeadRoom(float y) { return y - mon.work.Top + (K.Stacked(mon, -1, X) != null ? 9999 : 0); }

  // ---------- standing on it ----------
  // astride: his picture lies over the line between two screens
  public bool astride;
  public double crossedAt = -99;
  // which screen he is on
  void RoomStep(float x, float y) {
    if (x < mon.scr.Left - 1.5f * u || x > mon.scr.Right + 1.5f * u || y < mon.scr.Top - 4
        && K.Stacked(mon, -1, x) != null || y > mon.scr.Bottom + 4 && K.Stacked(mon, 1, x) != null) {
      Mon n = K.MonAt(x, y);
      if (n != mon) {
        SetMon(n);
        crossedAt = K.tNow;
        if (stayUntil < 1e17) stayUntil = Math.Max(stayUntil, Now + Rnd(12, 30) * 60);
        Log("rides over to screen " + n.id);
      }
    }
    astride = x - mon.scr.Left < 22 * u && winR.Left < mon.scr.Left && K.Touching(mon, -1, y) != null
        || mon.scr.Right - x < 22 * u && winR.Right > mon.scr.Right && K.Touching(mon, 1, y) != null
        || y - mon.scr.Top < 24 * u && K.Stacked(mon, -1, x) != null || mon.scr.Bottom - y < 24 * u
        && K.Stacked(mon, 1, x) != null;
  }
  // after every step of the window, when he simply stands or sits up there: does he hold on, is his place still to be
  // seen? false = he is not standing there any more
  bool Riding(RectangleF r, float dt) {
    double t = K.tNow;
    if (pull > GRAB && !ball && !rolling && !losing && (!scripted || pull > SWINGS)) {
      StartHold(false);
      return false;
    }
    if (scripted || rolling || losing) return true;
    RoomStep(X, r.Top);
    if (r.Top >= mon.ground - 1.5f * u) {
      if (t - winMovedAt < 0.4 && K.Stacked(mon, 1, X) != null) return true;
      StepDown();
      return false;
    }
    if (HeadRoom(r.Top) < 12.3f * u && !OnBarNow) {
      StartHold(true);
      return false;
    }
    float lo, hi;
    K.Sight(mon, r.Top, out lo, out hi);
    float inn = 5.5f * u, a = Math.Max(r.Left, lo) + inn, b = Math.Min(r.Right, hi) - inn;
    if (b - a < 3 * u) {
      K.Lose(this, "nothing of it is left to be seen", null);
      return false;
    }
    spanL = Math.Max(spanL, a);
    spanR = Math.Min(spanR, b);
    if (!freeX && spanL < spanR && (t - winMovedAt < 1.5 || X < lo + 2 * u || X > hi - 2 * u)
        && (X < spanL - 0.3f || X > spanR + 0.3f) && Math.Max(spanL - X, X - spanR) < 60 * u) {
      Shuffle(lo, hi, dt);
    }
    if (crossedAt > 0 && t - crossedAt > 1.2 && t - winMovedAt > 0.8) {
      bool say = t - crossedAt < 6 && Calm && !Asleep && bub == null;
      if (say || t - crossedAt > 6) crossedAt = -99;
      if (say && K.Ready("drag.over", 1500) && Chance(0.6)) {
        K.Used("drag.over");
        SayV("drag.over");
      }
    }
    return true;
  }
  // his place is off the screen or past the window's end, not behind something: the piece he goes to
  public float[] AlongTo(Plat p, float X) {
    RectangleF winR = p.w.r;
    float lo, hi;
    K.Sight(mon, winR.Top, out lo, out hi);
    float[] best = null;
    float bd = 60 * u;
    float a0 = Math.Max(winR.Left, lo) + 9 * u, b0 = Math.Min(winR.Right, hi) - 9 * u;
    foreach (float[] a in p.whole != null ? p.whole : p.spans) {
      float d = Math.Max(a[0] - X, X - a[1]);
      if (d < bd && (X < a[0] ? a[0] <= a0 : a[1] >= b0)) {
        bd = d;
        best = a;
      }
    }
    return best;
  }
  // the owner pulls his window: the button is down for that, not to pick him up
  public bool Towed { get { return Holding || surf == "win" && K.tNow - winMovedAt < 0.3; } }
  bool OnBarNow { get { return BarEye.IsBar(winH); } }
  // the end of what one can see comes past him: with small steps he goes along with it
  void Shuffle(float lo, float hi, float dt) {
    float far = Math.Max(spanL - X, X - spanR), st = Math.Max(150 * s, 8 * far) * dt, was = X;
    X = Cl(X, lo, hi);
    if (X < spanL) X = Math.Min(spanL, X + st);
    else X = Math.Max(spanR, X - st);
    if (!float.IsNaN(goalX)) goalX = Cl(goalX, spanL, spanR);
    if (far > 4 * u && !Low3 && Calm && !Cutting && !Asleep) {
      dir = X < spanL + 1 ? 1 : -1;
      if (Math.Abs(P.turn) < 30) P.turn = 40;
      flail = Math.Max(flail, 0.3f);
    }
  }
  // the window has gone down so low that its top edge is the floor
  void StepDown() {
    surf = "ground";
    winH = IntPtr.Zero;
    Y = mon.ground;
    BarStart();
    landAt = K.tNow;
    q.v -= 2;
    Log("steps down, the window is that low");
  }

  // ---------- holding on ----------
  public HoldState clutch;
  public bool Holding { get { return clutch != null && surf == "wall"; } }
  static readonly HashSet<string> NOCUT = new HashSet<string>(new string[] { "leave", "arrive", "falling", "thrown",
      "hopoff", "held", "grab", "wake", "sleep", "nap", "holdon", "window", "makeroom" });
  void StartHold(bool top) {
    // each of them swings in his own time
    K.DuoOff(this);
    HoldState h = new HoldState();
    h.t0 = h.seenAt = h.calmAt = K.tNow;
    h.top = top;
    h.st = top || pull > SWINGS ? HoldState.SWING : HoldState.FLY;
    h.lead = Math.Abs(pullX) > 800 ? Math.Sign(pullX) : dir;
    h.tough = Rnd(0.8, 1.05) * (K.Partner(this) != null || who == 2 ? 1.25f : 1);
    h.from = Centre + new V(stepX0, stepY0);
    h.rot0 = Wrap(rot.x);
    if (top) h.kT = 0.34f;
    h.arm = who == 1 ? Rnd(0.86, 0.98) : Rnd(1.04, 1.2);
    h.damp = Rnd(1.8, 2.5);
    h.rest = Rnd(0.1, 0.7);
    float half = winR.Width / 2;
    h.ox = Cl(X - winR.Left + (top ? 0 : h.lead * 4 * u), Math.Min(2 * u, half), Math.Max(winR.Width - 2 * u, half));
    h.A = top ? 0 : -h.lead * 1.75f;
    IntPtr w = winH;
    bool over = act != null && act.prio < 3 && !Asleep && !scripted && P.over == null && P.prop == null
        && !K.HasToys(this) && !NOCUT.Contains(act.name) && !K.holdingCursor;
    float hx = X;
    if (over) Over("hold", HoldOn(h));
    else {
      Do("holdon", 2, HoldOn(h));
      K.Box.Sling(this);
    }
    clutch = h;
    surf = "wall";
    winH = w;
    scripted = true;
    tumble = false;
    goalX = float.NaN;
    aim = OnBarNow ? w : IntPtr.Zero;
    rot.Snap(h.rot0);
    dir = (int)h.lead;
    if (dir == 0) dir = 1;
    BarStart();
    if (!top) {
      Hush();
      q.v += 3;
    }
    Log(top ? "hangs in front of it, no room above" : h.st == 0 ? "grabs the edge" : "hangs from the edge");
  }
  // where his raised paws are, from the hips
  V PawsUp { get { return clutch.one ? PawUp : new V(0.7f * dir * Math.Abs(Sin), -(9 * sY + 0.7f)); } }
  V FeetAt { get { return hipPt + Rot(new V(0, 2.6f * u), rot.x); } }

  // one frame of hanging there: r = where the window is now
  void HoldStep(RectangleF r, float dt) {
    HoldState h = clutch;
    double t = K.tNow;
    float dx = r.Left - winR.Left, dy = r.Top - winR.Top;
    if (Math.Abs(dx) > 0.5f || Math.Abs(dy) > 0.5f) {
      winMovedAt = t;
      if (K.LifeOn && rush > 60) K.Life.Bump("rides", dt);
    }
    K.Box.Along(this, dx, dy);
    winR = r;
    if (h.st == HoldState.UP) {
      Shift(dx, dy);
      if (pull > GRAB) {
        h.again = true;
        h.st = HoldState.SWING;
        h.A = -Math.Sign(pullX) * 0.2f;
        h.W = 0;
        h.k = 0;
        h.from = Centre;
        h.rot0 = Wrap(rot.x);
        h.ox = X - r.Left;
        h.calmAt = t;
      } else {
        RoomStep(X, r.Top);
        return;
      }
    }
    // the grip: only something wild that goes on wears it out
    if (pull > WILD && rush > FASTEST)
      h.grip -= dt * Cl(pull / WILD - 0.55f, 0.45f, 2.4f) * (h.one ? 0.8f : 1.5f) / h.tough;
    else if (pull < SWINGS) h.grip = Math.Min(1, h.grip + dt * 0.4f);
    if (!h.one && h.grip < 0.45f) {
      h.one = true;
      h.falls = true;
      h.from = Centre;
      h.rot0 = Wrap(rot.x);
      h.k = 0;
      h.st = HoldState.SWING;
      Log("one paw slips");
    } else if (h.one && h.grip > 0.8f) {
      h.one = false;
      h.from = Centre;
      h.rot0 = Wrap(rot.x);
      h.k = 0;
    }
    if (h.grip <= 0) {
      ShakenOff();
      return;
    }
    // where his paws are: on the edge, or on the other one's foot
    // off the screen he does not go; with room for both paws he hangs better
    float lo, hi;
    Mon m = mon;
    K.Sight(m, r.Top, out lo, out hi);
    float l = Math.Max(r.Left, lo) + 2 * u, rr = Math.Min(r.Right, hi) - 2 * u;
    if (rr <= l) { l = rr = Cl((l + rr) / 2, lo, hi); }
    float px = r.Left + h.ox, go = px < l ? l - px : px > rr ? rr - px : 0, most = 60 * u + 1.15f * Math.Abs(dragX);
    if (go == 0 && pull < 0.5f * GRAB && h.st == HoldState.SWING && rr - l > 18 * u) {
      go = px < l + 8 * u ? l + 8 * u - px : px > rr - 8 * u ? rr - 8 * u - px : 0;
      most = 40 * u;
    }
    if (go != 0) h.ox += Math.Sign(go) * Math.Min(Math.Abs(go), most * dt + (most > 50 * u ? Math.Abs(dx) : 0));
    V piv = new V(r.Left + h.ox, Math.Max(r.Top, m.scr.Top) + 0.3f * u);
    if (h.foot != null) {
      if (!h.foot.Holding || h.foot.winH != winH || h.foot.clutch.st == HoldState.UP) LetFoot();
      else {
        piv = h.foot.FeetAt;
        h.ox = piv.x - r.Left;
      }
    }
    // which way he hangs
    float A0 = h.A;
    if (h.st == HoldState.FLY) {
      float goal = -h.lead * (1.8f + 0.1f * Sin2(t * 15 + id) + 0.05f * Sin2(t * 23));
      h.W += ((goal - h.A) * 190 - h.W * 19) * dt;
      h.A += h.W * dt;
      if (pull > SWINGS || pull > GRAB && Math.Sign(pullX) == -h.lead && Math.Abs(pullX) > 0.6f * GRAB) {
        h.st = HoldState.SWING;
        h.W += h.lead * 2.5f;
        Log("swings");
      } else if (pull < 0.55f * GRAB) {
        if (h.weakAt == 0) h.weakAt = t;
      } else h.weakAt = 0;
    } else {
      float Len = 11.5f * u * h.arm, g = G(s) * 1.25f, ax = Cl(pullX, -26000, 26000) * 0.36f, ay =
          Cl(pullY, -14000, 14000) * 0.2f;
      int n = 4;
      float q1 = dt / n;
      for (int i = 0; i < n; i++) {
        float acc = -(g - ay) / Len * (float)Math.Sin(h.A) - ax / Len * (float)Math.Cos(h.A) - h.W * h.damp;
        h.W = Cl(h.W + acc * q1, -24, 24);
        h.A += h.W * q1;
        if (Math.Abs(h.A) > 1.95f) {
          h.A = Math.Sign(h.A) * 1.95f;
          h.W *= -0.25f;
        }
      }
      h.Count(dt);
      if (Math.Abs(h.A) > 0.28f || Math.Abs(h.W) > 1.5f || pull > 0.45f * GRAB || t - winMovedAt < 0.12) h.calmAt = t;
    }
    // where that puts him
    float want = h.one ? ASKEW - h.A * 57.3f * 0.85f : -h.A * 57.3f;
    h.k = Math.Min(1, h.k + dt / h.kT);
    float k = Ease(h.k);
    if (h.one) dir = 1;
    rot.x = h.rot0 + Wrap(want - h.rot0) * k;
    rot.v = h.k < 1 ? 0 : -h.W * 57.3f;
    P.lean = rot.x * dir;
    accLean = 0;
    V pw = PawsUp, c = piv - Rot(new V(pw.x * u, (pw.y + 4.5f * sY) * u), rot.x);
    if (h.k < 1) {
      h.from = new V(h.from.x + dx, h.from.y + dy);
      c = h.from + (c - h.from) * k;
    }
    X = c.x;
    Y = c.y + 7.5f * u;
    if (Y > mon.ground + 1.5f * u && Math.Abs(h.A) < 0.9f) Y = mon.ground + 1.5f * u;
    V side = Rot(new V((1.3f * Math.Abs(Sin) + 7.6f * Math.Abs(Cos)) * u, 0), Math.Abs(rot.x) < 24 ? 0 : rot.x);
    if (h.one) {
      P.on0 = P.on1 = false;
      P.a1 = 2.4f;
      armH[1].Snap(Lerp(armH[1].x, 9 * sY + 0.5f, k));
      P.a0 = 1.1f + 0.9f * Sin2(t * 16);
    } else {
      P.on0 = P.on1 = h.k > 0.35f;
      P.a0 = P.a1 = 2.4f;
      P.w0 = new PointF(piv.x - side.x, piv.y - side.y);
      P.w1 = new PointF(piv.x + side.x, piv.y + side.y);
    }
    flail = Math.Max(flail, h.st == HoldState.FLY ? 0.55f : Cl(Math.Abs(h.W) * 0.07f - 0.12f, 0, 0.8f));
    RoomStep(piv.x, r.Top);
  }
  void LetFoot() {
    HoldState h = clutch;
    float at = h.foot.Holding ? h.foot.clutch.ox : h.ox, side = X >= h.foot.X ? 1 : -1;
    if (at + side * 17 * u < 9 * u || at + side * 17 * u > winR.Width - 9 * u) side = -side;
    h.foot = null;
    h.ox = at + side * 17 * u;
    h.from = Centre;
    h.rot0 = Wrap(rot.x);
    h.k = 0;
    h.kT = 0.3f;
    h.calmAt = K.tNow;
  }
  // his window cannot be found for the moment (the message box while it moves): he stays with the app's window for a little while
  bool HoldBlind(float dt) {
    if (clutch == null || !OnBarNow) return false;
    RectangleF a;
    bool gone;
    if (!K.W.WinRect(BarEye.OwnerOf(winH), out a, out gone) || gone || K.tNow - clutch.seenAt > 2) return false;
    float dx = appR.IsEmpty ? 0 : a.Left - appR.Left, dy = appR.IsEmpty ? 0 : a.Bottom - appR.Bottom;
    appR = a;
    Pulls(dx, dy);
    RectangleF r = winR;
    r.Offset(dx, dy);
    HoldStep(r, dt);
    return true;
  }
  void ShakenOff() {
    // the other one has just come off: he holds on for a blink longer
    if (K.tNow - K.Other(this).offAt < 0.2) return;
    offAt = K.tNow;
    float vx = dragX * 0.8f, vy = dragY * 0.8f - 120 * s, sp;
    if (K.Other(this).ball && K.tNow - K.Other(this).offAt < 1) vx *= 0.65f;
    sp = (float)Math.Sqrt(vx * vx + vy * vy);
    float top = 2600 * Math.Max(0.6f, s);
    if (sp > top) {
      vx *= top / sp;
      vy *= top / sp;
      sp = top;
    }
    clutch = null;
    aim = IntPtr.Zero;
    P.on0 = P.on1 = false;
    P.a0 = P.a1 = 0;
    scripted = false;
    IntPtr was = winH;
    K.falls++;
    StartBall(vx, vy, Cl(SpinFor(vx) * 0.6f - Math.Sign(vx) * 200, -1200, 1200));
    skipH = was;
    skipAt = K.tNow;
    Log("shaken off " + (int)sp);
    K.OnThrown(this, sp);
  }

  // what his face and his words do meanwhile, and the end of it
  IEnumerator HoldOn(HoldState h) {
    P.tuck = 0;
    P.sit = P.loaf = P.dangle = 0;
    P.hip = 3;
    bool said = false, word = !h.top && Chance(0.4) && K.Ready("dragsay", 420), joy = who == 1 ? Chance(0.8)
        : Chance(0.3);
    double t0 = K.tNow, stop = 0;
    string mouth = null;
    P.eyes = "big";
    while (clutch == h) {
      // the wider he swings the more from the side, the last small ones to the front with both paws on the edge
      yield return null;
      if (clutch != h || surf != "wall") yield break;
      double t = K.tNow;
      float e = (float)(t - t0);
      P.turn = h.one ? 6 : h.st == HoldState.FLY ? 48 : Lerp(8, 52, Cl((h.wide - 0.25f) / 0.7f, 0, 1));
      P.tuck = 0;
      if (h.top) {
        P.eyes = e < 0.5f ? "big" : null;
        P.ly = 1;
        P.lx = 0.6f * Sin2(e * 1.7f);
      } else if (h.one) {
        P.eyes = "big";
        mouth = "wobble";
      } else if (h.st == HoldState.FLY) {
        P.eyes = joy ? "happy" : who == 1 ? "big" : "strain";
        mouth = joy ? "open" : "wobble";
      } else {
        bool wide = Math.Abs(h.A) > 0.7f;
        P.eyes = joy ? "happy" : wide ? "big" : null;
        mouth = joy ? "smile" : wide ? "o" : null;
      }
      P.mouth = mouth;
      if (word && !said && e > 0.25f) {
        said = true;
        K.Used("dragsay");
        SayV(h.one ? "drag.slip" : "drag.hold", 1);
      }
      if (h.falls) {
        h.falls = false;
        if (K.Ready("dragslip", 90) && Chance(0.7)) {
          K.Used("dragslip");
          SayV("drag.slip", 1);
        }
      }
      Buddy o = K.Partner(this);
      if (o != null && h.st == HoldState.SWING && h.foot == null && o.clutch.foot == null
          && o.clutch.st == HoldState.SWING && !h.one && !h.top && e > 0.15f && e < 0.6f && !h.again
          && Math.Abs(o.X - X) < 30 * u && K.Ready("dragfoot", 2400)) {
        K.Used("dragfoot");
        if (Chance(0.4)) {
          h.foot = o;
          h.from = Centre;
          h.rot0 = Wrap(rot.x);
          h.k = 0;
          h.kT = 0.18f;
          Log("grabs the other one's foot");
          if (o.bub == null) o.SayV("drag.foot", 1);
        }
      }
      if (h.st == HoldState.FLY) {
        if (h.weakAt > 0 && t - h.weakAt > 0.2 && e > 0.3f) {
          if (GetUp(h)) {
            yield return AfterFly();
            yield return WithIt();
          }
          yield break;
        }
        continue;
      }
      if (t - winMovedAt > 0.3) {
        if (stop == 0) stop = t;
      } else stop = 0;
      if (h.foot != null) {
        if (t - h.calmAt > 0.1) LetFoot();
        continue;
      }
      if (!h.top && !said && stop > 0 && t - stop > 0.4 && h.most > 0.8f && Math.Abs(h.A) > 0.2f
          && K.Ready("dragswing", 420) && Chance(0.02)) {
        said = true;
        K.Used("dragswing");
        SayV("drag.swing");
      }
      if (t - h.calmAt < h.rest || o != null && o.clutch.foot == this) continue;
      if (winR.Top + 11 * u > mon.ground) {
        clutch = null;
        scripted = false;
        P.on0 = P.on1 = false;
        P.a0 = P.a1 = 0;
        P.lean = 0;
        aim = IntPtr.Zero;
        StepDown();
        P.eyes = null;
        P.mouth = null;
        yield return 0.3f;
        yield break;
      }
      // no room up there: he hangs on for a while, then he lets go
      if (HeadRoom(winR.Top) < 13.5f * u) {
        h.top = true;
        P.mouth = null;
        if (h.topTill == 0) {
          h.topTill = t + Rnd(4, 8);
          if (K.Ready("dragtop", 900) && Chance(0.5)) {
            K.Used("dragtop");
            SayV("drag.top");
          }
        }
        if (t < h.topTill) continue;
        P.ly = 1;
        P.eyes = "big";
        yield return 0.3f;
        if (clutch != h) yield break;
        if (HeadRoom(winR.Top) < 13.5f * u) {
          Do("hopoff", 2, LetDown());
          yield break;
        }
        continue;
      }
      // up again, the way he climbs up everywhere
      P.eyes = null;
      P.mouth = null;
      h.top = false;
      h.again = false;
      h.st = HoldState.UP;
      bool wild = h.most > 1.2f && h.swings > 2;
      int sw = h.swings;
      IEnumerator up = Mantle(winH, 0, null);
      rot.Snap(Wrap(rot.x));
      while (!h.again && clutch == h && up.MoveNext()) yield return up.Current;
      if (clutch != h) yield break;
      if (h.again) {
        P.eyes = "big";
        P.tuck = 0;
        P.q = 0;
        climbPull = 0;
        t0 = K.tNow - 1;
        continue;
      }
      clutch = null;
      aim = IntPtr.Zero;
      if (surf != "win") yield break;
      Log("up again after " + sw + " swings");
      yield return AfterSwing(wild);
      yield return WithIt();
      yield break;
    }
  }
  // the pull is over: he comes down on his belly and gets up
  bool GetUp(HoldState h) {
    IntPtr w = winH;
    float x = Cl(X, winR.Left + 6 * u, Math.Max(winR.Left + 6 * u, winR.Right - 6 * u));
    P.on0 = P.on1 = false;
    P.a0 = P.a1 = 0.6f;
    P.lean = 0;
    P.mouth = null;
    rot.v = 0;
    scripted = false;
    SettleFrom();
    settleWin = new V(winR.Left, winR.Top);
    if (!K.StandOn(this, w, x)) {
      clutch = null;
      return false;
    }
    clutch = null;
    aim = IntPtr.Zero;
    X = x;
    winMovedAt = K.tNow;
    hip.Snap(1.2f);
    q.v -= 3;
    Log("back on his feet");
    return true;
  }
  // the way from where he was to where he stands now, over a few pictures instead of in one
  float settle;
  bool settleNew;
  V settleOff;
  const float SETTLE = 0.16f;
  void SettleFrom() {
    settleOff = Centre;
    settle = SETTLE;
    settleNew = true;
  }
  void Settling(float dt) {
    if (settleNew) {
      settleNew = false;
      settleOff = settleOff + new V(winR.Left - settleWin.x, winR.Top - settleWin.y) - Centre;
    } else settle -= dt;
    if (settle <= 0 || !OnSurf) {
      settle = 0;
      return;
    }
    hipPt = hipPt + settleOff * Ease(settle / SETTLE);
  }
  V settleWin;
  IEnumerator AfterFly() {
    P.eyes = "closed";
    P.hip = 1.4f;
    P.turn = 50;
    yield return 0.22f;
    P.hip = 3;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.25f;
    if (OnSurf && Chance(0.5)) {
      P.turn = 24;
      yield return Shake();
    }
    if (OnSurf && Chance(0.3) && K.Ready("dragsay", 420)) {
      K.Used("dragsay");
      SayV("drag.up");
      yield return 0.8f;
    }
  }
  IEnumerator AfterSwing(bool wild) {
    if (wild && who == 2 || wild && Chance(0.4)) yield return Dizzy(Rnd(0.9, 1.5));
    else if (wild) {
      P.eyes = "star";
      q.v += 4;
      hip.v += 14;
      yield return 0.5f;
      P.eyes = null;
      yield return Shake();
    } else yield return Shake();
    if (!OnSurf) yield break;
    if (Chance(0.4) && K.Ready("dragsay", 420)) {
      K.Used("dragsay");
      SayV("drag.up");
      yield return 1.0f;
    }
  }
  // he had something with him: from his back into his arms again, a look at it, and on with what he wanted to do with it
  IEnumerator WithIt() {
    ToyItem it = K.Box.Slung(this);
    if (it == null) it = K.Box.WornBy(this);
    if (it == null || !OnSurf) yield break;
    act.name = "given";
    act.prio = 1;
    if (it.spot == "worn") {
      K.Box.Wear(it, null);
      yield return 0.3f;
    }
    P.turn = 42;
    Hold(it, "arms");
    q.v -= 3;
    P.lx = dir * 0.5f;
    P.ly = 0.5f;
    P.eyes = "happy";
    yield return 0.9f;
    P.lx = P.ly = 0;
    P.eyes = null;
    if (!Has(it) || !OnSurf) yield break;
    if (surf == "win") {
      yield return DownWith(it);
      if (surf != "ground") yield break;
      Hold(it, "arms");
    }
    if (Has(it)) yield return K.Box.Begin(this, it);
  }
  // he lets go on purpose and lands on his feet
  IEnumerator LetDown() {
    P.eyes = "big";
    P.ly = 1;
    P.a0 = P.a1 = 2;
    float y0 = Y;
    IntPtr was = skipH;
    longFall = true;
    double t0 = K.tNow;
    while (surf == "air") {
      flail = Math.Max(flail, 0.5f);
      P.ly = 1;
      yield return null;
    }
    P.ly = 0;
    P.eyes = null;
    P.a0 = P.a1 = 0.8f;
    yield return 0.16f;
    P.a0 = P.a1 = 0;
    justLanded = false;
    if (act != null) act.prio = 1;
    if (surf == "ground" && Y - y0 > 480 * s) yield return Shake();
    if (Chance(0.35) && K.Ready("hopsay", 900)) {
      K.Used("hopsay");
      SayV("drag.top.down", 2);
      yield return 1.2f;
    }
  }
}
