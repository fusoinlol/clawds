// Clawd the desktop pet: sitting on the lower edge of the player itself, without any seat, and what happens when a seat loses its hold.
//   Places    PickAt: where a seat goes when they choose: three times out of four near an end of the player, not
//   always the same one. Every seat asks here.
//             Bare: he sits on the edge itself, exactly where he was put (edX, measured on the player, so he goes along with it)
//   Buttons   of the player: nobody makes room for them, in the page or in full screen. A click on one of them takes
//   hold of him, beside him it goes to the player
//   Falls     the seat has lost its hold: it falls with everybody on it, as one thing, bounces, and they stay seated.
//   Is the player there again it carries them back up,
//             if not they get up after a while.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Movie {
  // ================= places =================
  // so far his legs reach down over an edge
  public const float HANGS = 2.4f;
  // in his size: half of him, and how far apart two of them sit next to each other: as on the message box
  public const float ROOM = 7.5f, PAIR = PetBrain.SNUG;
  int lastEnd;
  int NextEnd() {
    int s = lastEnd == 0 ? Chance(0.5) ? 1 : -1 : Chance(0.65) ? -lastEnd : lastEnd;
    lastEnd = s;
    return s;
  }
  // 0 = as far left as it goes, 1 = as far right
  public float PickAt() {
    if (Chance(0.75)) return NextEnd() < 0 ? Rnd(0, 0.06) : Rnd(0.94, 1);
    return Rnd(0.15, 0.85);
  }
  // the whole edge, from screen to screen
  public float FL {
    get { return last == null ? L : Math.Max(last.r.Left, K.MonAt(last.r.Left + 1, last.r.Bottom - 4).All.scr.Left); }
  }
  public float FR {
    get {
      return last == null ? R : Math.Min(last.r.Right, K.MonAt(last.r.Right - 1, last.r.Bottom - 4).All.scr.Right);
    }
  }
  float OnIt(Buddy b, float x) { return Cl(x, FL + ROOM * b.u, FR - ROOM * b.u); }
  public void Plan(Buddy b, float x) {
    if (last == null) return;
    b.edX = OnIt(b, x) - last.r.Left;
    b.edW = last.r.Width;
    b.edPlan = true;
    if (K.A.bare && K.B.bare && K.A.edPlan && K.B.edPlan) leftWho = EdgeX(K.A) <= EdgeX(K.B) ? K.A.who : K.B.who;
  }
  // his place on the edge now. The player got another size: near an end he stays as near to it, else at the same part of the film
  public float EdgeX(Buddy b) {
    if (last == null || !b.edPlan) return b.X;
    float w = last.r.Width, a = b.edX, z = b.edW - b.edX, x = Math.Abs(w - b.edW) < 3 ? a
        : Math.Min(a, z) < 0.25f * b.edW ? a < z ? a : w - z : a * w / b.edW;
    return OnIt(b, last.r.Left + x);
  }
  public bool Close {
    get {
      Buddy a = K.A, b = K.B;
      return a.OnEdge && b.OnEdge && a.bare == b.bare
          && (!a.bare || Math.Abs(EdgeX(a) - EdgeX(b)) < (PAIR + 4) * a.u);
    }
  }
  public bool Plain { get { return c == null || K.A.OnEdge && K.A.bare || K.B.OnEdge && K.B.bare; } }
  // the edge is the end of the screen: he sits so much higher that his legs end at it (Level)
  public bool Feet { get { return Edge > Where.scr.Bottom - 5 * K.A.u; } }
  public void Put(Buddy b) {
    float x = b.X, u = b.u;
    if (c != null && Sits && Math.Abs(x - c.x) < 20 * u) {
      b.bare = b.edPlan = false;
      return;
    }
    b.bare = true;
    b.mvSit = null;
    b.mvDip = 0;
    if (c != null && (phase == "come" || phase == "fly")) Cancel();
    if (c != null && Sits) x = Aside(b, x, c.x, SEATGAP * u);
    Buddy o = K.Other(b);
    if (o.OnEdge && o.bare && o.edPlan) x = PetBrain.Beside2(b, x, EdgeX(o), FL + ROOM * u, FR - ROOM * u);
    Plan(b, x);
  }
  // the place he comes down on when the owner lets go of him here
  public float PlaceAt(Buddy b, float x) {
    float u = b.u;
    Buddy o = K.Other(b);
    x = OnIt(b, x);
    if (OverSeat(x, u)) return x;
    if (c != null && Sits && Riders > 0) x = Aside(b, x, c.x, SEATGAP * u);
    if (o.OnEdge && o.bare && o.edPlan) x = PetBrain.Beside2(b, x, EdgeX(o), FL + ROOM * u, FR - ROOM * u);
    return OnIt(b, x);
  }
  public bool OverSeat(float x, float u) { return c != null && Sits && Math.Abs(x - c.x) < 20 * u; }
  // down on the edge by the owner's hand: right there. (On a seat: over to it)
  void Landed2(Buddy b) {
    if (OverSeat(b.X, b.u)) {
      Buddy z = b;
      K.At(b, delegate { z.Do("setdown", 2, z.SetDownAct()); });
      return;
    }
    b.bare = true;
    b.mvSit = null;
    b.mvDip = 0;
    poseAt = Math.Max(poseAt, K.tNow + Rnd(200, 420));
    if (c != null && (phase == "come" || phase == "fly")) Cancel();
    Plan(b, b.X);
    b.mvOn = true;
    b.mvX = (b.X - EdgeX(b)) / b.u;
    b.mvY = 0;
  }

  // ================= never one in the other, looked at in every picture (PetBrain.ApartStep, the same as on the message box) =================
  public const float SEATGAP = Couch.WIDE / 2 + ROOM + 1;
  public bool Pair2 { get { return K.A.OnEdge && K.B.OnEdge; } }
  public bool TooNear {
    get {
      Buddy a = K.A, b = K.B;
      if (!On || phase != "sit" || !Pair2 || !a.bare && !b.bare || a.bare && !a.edPlan || b.bare && !b.edPlan)
        return false;
      if (a.bare && b.bare) return Math.Abs(EdgeX(a) - EdgeX(b)) < PetBrain.BODY * a.u;
      return c != null && Math.Abs(EdgeX(a.bare ? a : b) - GoalX) < (SEATGAP - 1.5f) * a.u;
    }
  }
  // he makes room: a little on his bottom, further with a hop. No room beside the seat: up onto it
  public bool Over(Buddy b) {
    if (!b.bare || !b.edPlan) return false;
    Buddy o = K.Other(b);
    bool seat = !o.bare && c != null;
    float u = b.u, x0 = EdgeX(b), at = seat ? GoalX : EdgeX(o), g = seat ? SEATGAP * u : 1.03f * PAIR * u;
    int s = x0 > at || x0 == at && b.who == 2 ? 1 : -1;
    float x = at + s * g;
    if (Math.Abs(OnIt(b, x) - x) > 1) x = at - s * g;
    if (Math.Abs(OnIt(b, x) - x) > 1) {
      if (!seat) return false;
      K.Log(b.who + " no room beside the seat: up onto it");
      b.bare = b.edPlan = false;
      Hopped(b);
      return true;
    }
    K.Log(b.who + " moves over on the player by " + Math.Round((x - x0) / u));
    if (Math.Abs(x - x0) < 40 * u && b.Low3 && !b.scripted) b.StartScoot(x + b.X - x0);
    else {
      Plan(b, x);
      Hopped(b);
    }
    return true;
  }
  // the player has another size: their places on it first, then they hop there
  void Respace() {
    if (!TooNear) return;
    Buddy b = K.B.bare ? K.B : K.A, o = K.Other(b);
    bool seat = !o.bare;
    float u = b.u, at = seat ? GoalX : EdgeX(o), g = (seat ? SEATGAP : PAIR) * u;
    if (seat && Math.Abs(OnIt(b, at - g) - at + g) > 1 && Math.Abs(OnIt(b, at + g) - at - g) > 1) {
      b.bare = b.edPlan = false;
      Hopped(b);
      return;
    }
    Plan(b, Aside(b, EdgeX(b), at, g));
  }
  // side by side on the bare edge there is less room between them than on the couch: what brings them closer does it by less
  float Near2(Buddy b) {
    Buddy o = K.Other(b);
    if (!b.bare || !o.bare || !Pair2 || Math.Abs(b.mvX) > 9) return 1;
    float d = EdgeX(o) - EdgeX(b);
    return b.mvX * d <= 0 ? 1 : Cl((Math.Abs(d) / b.u - 14.6f) / (2 * Couch.SIT - 14.6f), 0, 1);
  }
  float Aside(Buddy b, float x, float from, float gap) {
    if (Math.Abs(x - from) >= gap) return x;
    float a = from + (x < from ? -gap : gap), z = 2 * from - a;
    return Math.Abs(OnIt(b, a) - a) < 1 || Math.Abs(OnIt(b, z) - z) >= 1 ? a : z;
  }
  // the owner has put one of them up there while the couch is still on its way: no couch, then
  void Cancel() {
    K.Log("movie: no couch, he sits there already");
    c.lift = null;
    c.Let();
    c = null;
    Big = null;
    aboard = 0;
    wasScreen = last.screen;
    wasW = last.r.Width;
    Phase("sit");
    missAt = K.tNow + 2;
  }
  // a seat never lies over one who sits on the bare edge
  float Beside(float g, float h) {
    foreach (Buddy b in Two)
      if (b.bare && b.edPlan && (b.OnEdge || K.tNow < backTill)) {
        float n = h + (ROOM + 1) * b.u, x = EdgeX(b);
        if (Math.Abs(g - x) >= n) continue;
        float a = g < x ? x - n : x + n, z = 2 * x - a;
        g = a >= L + h && a <= R - h ? a : z >= L + h && z <= R - h ? z : g;
      }
    return Cl(g, L + h, R - h);
  }
  // both set off for the bare edge: together at one end, one at each end, or somewhere
  void PlanBoth() {
    foreach (Buddy b in Two) b.bare = true;
    float u = K.A.u, w = R - L;
    Buddy a = K.A.X <= K.B.X ? K.A : K.B, o = K.Other(a);
    double k = forceAt >= 0 ? 2 : rnd.NextDouble();
    if (poses == "lean" && k >= 0.45 && k < 0.75) k = 0.2;
    if (k < 0.45) {
      float d = Rnd(9, 20) * u;
      if (NextEnd() < 0) {
        Plan(a, L + d);
        Plan(o, L + d + PAIR * u);
      } else {
        Plan(o, R - d);
        Plan(a, R - d - PAIR * u);
      }
    } else if (k < 0.75) {
      Plan(a, L + Rnd(9, 22) * u);
      Plan(o, R - Rnd(9, 22) * u);
    } else {
      float x = L + w * (forceAt >= 0 ? forceAt : Rnd(0.12, 0.88));
      x = Cl(x, L + 20 * u, R - 20 * u);
      Plan(a, x - PAIR / 2 * u);
      Plan(o, x + PAIR / 2 * u);
    }
  }
  // where the one who is coming goes: his own place, next to the other one, or on the seat
  public void PlanFor(Buddy b) {
    if (b.bare && b.edPlan) return;
    Buddy o = K.Other(b);
    if (c != null && !(o.OnEdge && o.bare)) {
      b.bare = b.edPlan = false;
      return;
    }
    if (c != null) {
      b.bare = false;
      return;
    }
    b.bare = true;
    float x = o.edPlan ? EdgeX(o) : o.OnEdge ? o.X : (L + R) / 2, d = PAIR * b.u;
    int s = x < (L + R) / 2 ? -1 : 1;
    if (Math.Abs(OnIt(b, x + s * d) - x - s * d) > 1) s = -s;
    Plan(b, x + s * d);
  }
  // he is on the screen beside it: a balloon goes over there too
  bool Reaches(Buddy b) {
    Mon w = Where, m = b.mon.All;
    return Math.Abs(m.scr.Right - w.scr.Left) < 3 || Math.Abs(w.scr.Right - m.scr.Left) < 3;
  }
  // his place is there
  public bool Up(Buddy b) { return On && Sits && now != null && Room && (b.bare ? b.edPlan : c != null); }
  // the player has another shape or is back: over to his place with a little hop
  void Hopped(Buddy b) {
    b.mvOn = true;
    b.mvX = (b.X - Seat(b)) / b.u;
    b.mvY = (Level(b) - b.Y) / b.u;
    if (b.scripted || b.Cutting) return;
    Buddy z = b;
    K.At(b, delegate {
      z.mvDo = z.mvRun = null;
      z.Do("movie", 0, z.MovieLife());
    });
  }

  // ================= it falls, and they with it =================
  public double hitAt = -99;
  float fallV;
  int hits;
  bool final;
  double restFor, knownAt;
  IntPtr restOn;
  RectangleF restR;
  bool Aboard(Buddy b) {
    return c != null && (b.OnEdge && !b.bare && Sits || b.surf == "wall"
        && (b.Is("moviecome") || b.Is("moviedrop") || b.Is("moviego")));
  }
  public int Riders { get { return (Aboard(K.A) ? 1 : 0) + (Aboard(K.B) ? 1 : 0); } }
  public IntPtr RestOn { get { return restOn; } }
  // over = they were about to leave anyway
  public void Drop(string why, bool over) {
    K.Log("movie: the " + c.Name + " falls: " + why);
    final = over;
    Big = null;
    g0 = -1;
    hits = 0;
    fallV = 0;
    knownAt = -1;
    restOn = IntPtr.Zero;
    W.Loud(false);
    string l = c.lift;
    c.lift = null;
    if (l != "chute") FlyOn(l);
    // out of the lower end of a full screen: up and onto the floor
    float gr = c.mon.ground;
    if (c.y > gr + 1) fallV = -(float)Math.Sqrt(2 * 1300 * K.A.s * (c.y - gr + 8 * K.A.u));
    List<Buddy> on = new List<Buddy>();
    foreach (Buddy b in Two) if (b.OnEdge && !b.bare) on.Add(b);
    foreach (Buddy b in Two) if (b.OnEdge && b.bare && !b.losing) K.Lose(b, "the film is lost", null);
    Phase("drop");
    Spill(9, 70);
    foreach (Buddy b in on) {
      b.Hush();
      b.mvDo = b.mvRun = null;
      Buddy z = b;
      Couch q = c;
      K.At(b, delegate { z.Do("moviedrop", 1, z.MovieDrop(q)); });
    }
  }
  void Spill(int n, float wide) {
    if (c == null || c.pop <= 0) return;
    V p = c.Pop();
    float u = K.A.u, s = K.A.s;
    K.At(lead, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("crumb", p.x + Rnd(-3, 3) * u, p.y - 2 * u);
        f.vx = Rnd(-wide, wide) * s;
        f.vy = -Rnd(90, 260) * s;
        f.g = 620 * s;
        f.life = Rnd(0.7, 1.1);
        f.size = 2;
        f.col = Ink.H(i % 3 == 0 ? "#FFD98A" : "#FFF0C2");
      }
    });
  }
  void Falls(double t, float dt) {
    if (c == null || c.gone) {
      End("no couch");
      return;
    }
    if (Riders == 0) {
      End("nobody sits there");
      return;
    }
    float u = K.A.u, s = K.A.s, e = (float)(t - phaseAt), top;
    if (c.up < 1) c.up = Math.Min(1, c.up + dt * 2.6f);
    if (now != null && last != null && Room) {
      if (knownAt < 0) knownAt = t;
    } else knownAt = -1;
    if (phase == "drop") {
      c.loft = Math.Min(1, c.loft + dt * 5);
      c.tilt = hits > 0 ? 0 : 2.4f * (float)Math.Sin(e * 7) * Math.Min(1, e * 3);
      fallV += 1300 * s * dt;
      float y = c.y + fallV * dt;
      IntPtr h = K.Below(c.mon, c.x, c.y, out top);
      if (fallV <= 0 || y < top) {
        c.y = y;
        if (e > 6) End("it took too long");
        return;
      }
      c.y = top;
      c.tilt = 0;
      c.jolt = 0.9f;
      c.Sink(-1);
      c.Sink(1);
      hitAt = t;
      if (hits++ == 0) {
        c.Puffs(12, 24);
        Spill(12, 110);
        K.Thud(lead);
      }
      if (hits == 1 && fallV > 200 * s) {
        fallV *= -0.2f;
        return;
      }
      Phase("rest");
      restOn = h;
      bool g;
      if (h != IntPtr.Zero && !K.W.WinRect(h, out restR, out g)) restOn = IntPtr.Zero;
      restFor = final ? Rnd(1.6, 2.6) : Rnd(8, 11);
      return;
    }
    c.loft = Math.Max(0, c.loft - dt * 6);
    // it stands on a window: it goes along with it, and falls again when that one is gone too
    if (restOn != IntPtr.Zero) {
      RectangleF r;
      bool g;
      if (!K.W.WinRect(restOn, out r, out g) || g || Math.Abs(r.Top - restR.Top) > 60 * s
          || Math.Abs(r.Left - restR.Left) > 120 * s) {
        Again2();
        return;
      }
      c.x += r.Left - restR.Left;
      c.y = r.Top;
      restR = r;
      if (e > 0.3f && K.Below(c.mon, c.x, c.y - 1, out top) != restOn) {
        Again2();
        return;
      }
    } else c.y = c.mon.ground;
    if (!final && knownAt >= 0 && e > 1.3f && t - knownAt > 0.5) {
      K.Log("movie: there it is, up again");
      wasScreen = last.screen;
      wasW = last.r.Width;
      how = last.screen || Edge > c.mon.ground - 60 * u && c.mon.All == Where ? "here" : Chance(0.6) ? "balloons"
          : Chance(0.5) ? "rockets" : "rotor";
      Off();
      backTill = t + gT + BACK;
      missAt = t + gT;
      nextBit = Math.Max(nextBit, t + gT + 5);
      nextTalk = Math.Max(nextTalk, t + gT + 8);
      return;
    }
    if (e > restFor) Phase("landed");
  }
  void Again2() {
    restOn = IntPtr.Zero;
    hits = 0;
    fallV = 0;
    Phase("drop");
  }
}

partial class Buddy {
  // bare: he sits on the edge itself, edX from the left end of a player that was edW wide.
  public bool bare, edPlan;
  public float edX, edW;
  // where his feet are while he is carried on a seat. In the air his body hangs three units higher over them than on
  // the edge: without this he sat that much too high on it all the way
  float SeatAt(Couch c, float hop) {
    string k = c.Pose();
    return -(c.HighOf(Mside) - (k == "dangle" ? 3 : k == "loaf" ? 2.6f : 1.8f) + hop) / Vehicle.UK;
  }
  // seated on it while it falls, lands, rests, and carries him up again
  public IEnumerator MovieDrop(Couch c) {
    Movie m = Mv;
    bool first = who == 1;
    if (surf != "wall") Lift();
    P.Reset();
    Sitting(c.Pose());
    P.dy = 0;
    dyS.Snap(0);
    dir = -Mside;
    P.turn = SEATED;
    q.v += 3;
    double hit = m.hitAt, t0 = Now;
    float hop = 0, ph = Rnd(0, 6);
    while (m.On && m.c == c && !m.Sits && m.phase != "landed") {
      if (m.hitAt != hit) {
        hit = m.hitAt;
        q.v -= 9;
      }
      float since = (float)(Now - hit);
      if (m.phase == "drop" && since > 1) hop = Math.Min(1.3f, hop + K.dtNow * 9);
      else hop = since < 0.24f ? 3.2f * Sin2(since / 0.24f * 3.14159) : Math.Max(0, hop - K.dtNow * 20);
      c.Seat(this, Mx, SeatAt(c, hop), 0);
      // one paw holds on to the seat, the other one is up in the air
      if (m.phase == "drop") {
        P.eyes = "big";
        P.mouth = "o";
        P.a1 = 2.2f + 0.3f * Sin2(Now * 23 + ph);
        P.a0 = -0.5f;
        P.f0 = 1.4f;
        P.ly = 0.8f;
        P.lx = 0;
      } else if (m.phase == "rest") {
        P.mouth = null;
        P.a0 = P.a1 = P.f0 = 0;
        P.eyes = since < 0.8f ? "big" : null;
        P.lx = since < 1 ? 0 : since < 2 ? -0.8f * Mside : 0.7f * Sin2(Now * 1.1 + ph);
        P.ly = since < 1 ? 0.6f : since < 2 ? 0 : -0.8f;
      } else {
        bool fire = c.lift == "rockets";
        P.mouth = null;
        P.ly = -0.8f;
        P.lx = 0;
        P.eyes = fire ? first ? "star" : "strain" : null;
        P.a0 = P.a1 = fire ? first ? 2.2f : 0.6f : 0;
      }
      yield return null;
    }
    if (!m.On || m.c != c) {
      Fall(null);
      yield break;
    }
    P.eyes = P.mouth = null;
    P.a0 = P.a1 = P.f0 = 0;
    if (m.Sits) {
      MvSeat(c);
      P.eyes = "happy";
      yield return 0.5f;
      P.eyes = null;
      yield break;
    }
    // nobody knows where the film went: they get up, one after the other
    t0 = Now;
    float wait = first ? 0.3f : 1.0f;
    while (Now - t0 < wait && m.On && m.c == c) {
      c.Seat(this, Mx, SeatAt(c, 0), 0);
      P.lx = 0;
      P.ly = 0;
      yield return null;
    }
    if (!m.On || m.c != c) {
      Fall(null);
      yield break;
    }
    Plat p = m.RestOn == IntPtr.Zero ? null : K.FindPlat(m.RestOn, X);
    yield return HopOut(c, p == null ? new Goal(K, mon, X) : new Goal(K, p, X), Mside * (Couch.WIDE / 2 + 2) * u);
    dir = -Mside;
    P.turn = 34;
    yield return 0.6f;
    P.turn = 0;
  }
  // up to the edge on a balloon: onto the seat, or to his place on the bare edge
  public IEnumerator MovieFloat(float wait) {
    Movie m = Mv;
    if (wait > 0) yield return wait;
    if (!OnSurf || !m.On) yield break;
    m.PlanFor(this);
    P.turn = 14;
    LookAt(m.Seat(this), m.Top, false);
    P.eyes = "big";
    yield return 0.6f;
    if (!m.Quiet) {
      if (K.Other(this).OnEdge) SayV("mv.wait");
      else if (m.how == "edge" && wait == 0) SayV("mv.start");
    }
    P.eyes = null;
    yield return StandUp();
    if (surf == "win" && !OnEdge) yield return GetDown();
    if (!OnSurf || !m.Up(this)) yield break;
    yield return Fetch(1, "balloon");
    if (!OnSurf || !m.Up(this)) yield break;
    P.a1 = 2.3f;
    P.f1 = 0.2f;
    q.v += 4;
    yield return 0.35f;
    if (!OnSurf || !m.Up(this)) yield break;
    float x0 = X, y0 = Y, T = Cl((Math.Abs(y0 - m.Edge) + 0.6f * Math.Abs(x0 - m.Seat(this))) / (190 * s), 1.6f, 7);
    Lift();
    double t0 = Now;
    dir = m.Seat(this) > X ? 1 : -1;
    P.turn = 26;
    while (Now - t0 < T) {
      if (!m.Up(this)) {
        P.h1 = null;
        Fall(null);
        yield break;
      }
      float k = (float)((Now - t0) / T), w = Sin2((Now - t0) * 2), high = bare ? 0 : m.c.HighOf(Mside);
      X = Lerp(x0, m.Seat(this), Ease(Math.Min(1, k * 1.15f))) + 5 * u * w * (1 - k);
      Y = Lerp(y0, m.Level(this) - (high + 9 * (1 - k)) * u, Ease(k));
      P.lean = 6 * Sin2((Now - t0) * 2 + 0.6) * (1 - k);
      P.ly = -0.5f;
      P.a1 = 2.3f;
      P.splay = 0.3f;
      Mon o = K.MonAt(X, Y - 6 * u).All;
      if (mon.All != o) SetMon(o);
      yield return null;
    }
    {
      V h = Hand(1);
      K.Spark(h.x, h.y - 14 * u, 5);
    }
    if (!m.Up(this)) {
      Fall(null);
      yield break;
    }
    MvSeat(m.c);
    if (!bare) m.c.Sink(Mside);
    q.v -= 4;
    yield return MvDownOn();
    if (!OnEdge) yield break;
    P.eyes = "happy";
    yield return 0.6f;
    if (!m.Quiet && m.Sitting > 1) SayV("mv.join", 2);
    P.eyes = null;
    yield return 0.4f;
  }
  // it is over: from the bare edge down to the floor on an umbrella
  public IEnumerator MovieDown(bool lead) {
    Movie m = Mv;
    mvSit = null;
    MvBase();
    P.ly = 0;
    if (mvDip > 0.5f) yield return MvHeave();
    P.dangle = 1;
    yield return lead ? 0.2f : 1.3f;
    P.a0 = P.a1 = 2.2f;
    P.q = 0.14f;
    P.eyes = "closed";
    P.mouth = "o";
    yield return 0.9f;
    P.a0 = P.a1 = P.q = 0;
    P.eyes = P.mouth = null;
    q.v -= 3;
    if (lead && !m.Quiet) SayV("mv.go");
    yield return 1.6f;
    if (!OnEdge) yield break;
    P.h1 = "umbrella";
    P.amt = 0;
    P.a1 = 2.4f;
    yield return For(0.25, delegate(float k) { P.amt = Ease(k); });
    if (!OnEdge) yield break;
    Lift();
    P.dangle = 0;
    P.dy = 0;
    dyS.Snap(0);
    float x0 = X;
    double t0 = Now;
    while (Y < mon.ground && Now - t0 < 14) {
      float left = mon.ground - Y;
      Y = Math.Min(mon.ground, Y + Cl(left * 1.15f, 26 * u, 60 * u) * Math.Min(1, (float)(Now - t0) * 3) * K.dtNow);
      X = Cl(x0 + 4 * u * Sin2((Now - t0) * 2), mon.Min, mon.Max);
      P.lean = 7 * Sin2((Now - t0) * 2 + 1.2);
      P.a1 = 2.4f;
      P.ly = 0.7f;
      if (surf != "wall") yield break;
      yield return null;
    }
    if (!Down1(IntPtr.Zero, 2)) yield break;
    P.lean = 0;
    P.ly = 0;
    yield return 0.4f;
    yield return For(0.25, delegate(float k) { P.amt = 1 - k; });
    P.h1 = null;
    P.a1 = 0;
    yield return 0.5f;
  }
}
