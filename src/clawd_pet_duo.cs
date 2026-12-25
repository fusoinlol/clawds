// Clawd the desktop pet: the two of them together. Clawd 1 lowers a rope to the place below the screen, Clawd 2 climbs up over the bottom edge
// and stays a few minutes; what they do together is one script that moves both (Par runs two scripts side by side).
// The rare visitors are in clawd_pet_rare.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  public string duo;
  double duoAt;
  readonly Co duoCo = new Co();
  public bool visitPending;
  public double visitAsked = -99, visitAt, visitUntil, visitNo = -99;
  public bool visitDue;
  void DuoStart(string name, IEnumerator e) {
    A.Abort();
    B.Abort();
    duo = name;
    duoAt = tNow;
    Log("duo " + name);
    Used("duo");
    Used("duo:" + name);
    duoCo.Start(Together && IsPair(name) && !SideBySide(A, B) ? GoOverFirst(e) : e);
  }
  void EndDuo() {
    if (duo == null) return;
    Log("duo over " + duo + (Split ? " (different screens)" : ""));
    if (duo == "toys") Mark(tNow);
    duo = null;
    duoCo.Stop();
    LeaveToys(0);
    foreach (Buddy b in new Buddy[] { A, B }) if (b.act == null && b.surf != "none") b.Abort();
  }
  // two scripts at once
  IEnumerator Par(IEnumerator a, IEnumerator b) {
    Co p = new Co(), q = new Co();
    p.Start(a);
    q.Start(b);
    try {
      while (true) {
        cb = A;
        bool x = p.Step(tNow);
        cb = B;
        bool y = q.Step(tNow);
        cb = A;
        if (!x && !y) yield break;
        yield return null;
      }
    } finally {
      p.Stop();
      q.Stop();
    }
  }
  IEnumerator AsB(IEnumerator e) {
    Co q = new Co();
    q.Start(e);
    try {
      while (true) {
        cb = B;
        bool y = q.Step(tNow);
        cb = A;
        if (!y) yield break;
        yield return null;
      }
    } finally {
      q.Stop();
    }
  }
  static IEnumerator Nothing(double s0) { yield return s0; }
  // every screen is a room of its own (clawd_pet_rooms.cs): only on the same one
  bool Together { get { return A.surf == "ground" && B.surf == "ground" && A.mon == B.mon && !A.away && !B.away; } }
  bool Split { get { return A.Out && B.Out && A.mon != B.mon; } }
  void FaceBoth(float turn) {
    A.dir = B.X >= A.X ? 1 : -1;
    B.dir = -A.dir;
    A.P.turn = B.P.turn = turn;
  }
  // walk up to each other, stop "gap" apart, face each other
  IEnumerator Meet(float gap, string g) {
    float lo = GroundMin() + gap / 2, hi = GroundMax() - gap / 2, mid = Cl((A.X + B.X) / 2, lo, hi), sd = A.X <= B.X
        ? -1 : 1;
    yield return Par(A.Go(mid + sd * gap / 2, g), B.Go(mid - sd * gap / 2, g));
    FaceBoth(46);
    yield return 0.25f;
  }

  // ---------- the visit ----------
  public void StartVisit() {
    if (B.surf != "none" || visitPending || leaving) return;
    if (A.surf == "inside") {
      A.Do("invite", 2, A.InviteFromHome());
      return;
    }
    if (!A.OnSurf) return;
    cb = A;
    A.Do("invite", 2, A.Invite());
  }
  void VisitorAt(double at, string hat, string h, Edge e) {
    B.from = e;
    if (e != null) deckSees = true;
    bool asked = tNow - visitAsked < 20;
    visitAt = Math.Max(at, tNow + 0.2);
    B.announced = false;
    if (leaving || Hidden || B.surf != "none") {
      Announce(B, visitAt + 0.3, "fall");
      return;
    }
    visitPending = true;
    HatInit(B, hat == "none" ? null : hat);
    B.SetMon(H);
    visitStay = asked || Self ? Rnd(25, 70) * 60 : 1e17;
    Log("visitor in " + (visitAt - tNow).ToString("0.00") + " by " + (h == null ? "rope" : h));
    // (while A holds the rope for it, the invitation starts the climb)
    if (h == null) h = "rope";
    if (A.Is("invite") && h == "rope" && A.surf == "ground") return;
    B.Do("climbin", 3, B.Visitor(h, visitAt));
  }
  double visitStay = 300;
  void CancelVisit() {
    visitPending = false;
    if (B.act != null && B.Is("climbin") || B.surf == "none") {
      B.Abort();
      B.surf = "none";
      Announce(B, Math.Max(tNow, visitAt) + 0.3, "fall");
    }
  }
  public void Arrived() {
    visitPending = false;
    visits++;
    Out.Enqueue("up " + B.who);
    visitUntil = tNow + visitStay;
    stayUntil = Math.Max(stayUntil, tNow + Rnd(900, 2400));
    if (LifeOn) {
      Life.Bump("visits", 1);
      Life.Note("visit", "", Life.Today("visits"));
      Life.Feel(0.12, 0.003);
    }
  }
  public void SendHome() {
    if (B.surf == "none") return;
    if (duo != null) EndDuo();
    if (Together && A.act != null && A.act.prio < 2 && !A.Is("sleep")) DuoStart("goodbye", Goodbye());
    else {
      cb = B;
      B.Do("leave", 3, B.GoDown(PickDown(B), false, 0, true));
    }
  }
  bool DuoNamed(string n) {
    // beside the chat box, not in front of it
    if (IsPair(n) && Together && !A.mon.Small) StageTwo();
    // clawd_pet_more.cs
    if (n.StartsWith("x.")) return MoreNamed(A, n);
    if (n == "talk" || n == "longtalk") {
      Chat c = PickTalk(n == "longtalk");
      return c != null && StartTalk(c, null);
    }
    IEnumerator e = null;
    if (Together)
      switch (n) {
        case "hug":
          e = HugScene();
          break;
        case "highfive":
          e = HighFive();
          break;
        case "dance2":
          e = Dance2();
          break;
        case "snowfight":
          e = SnowFight();
          break;
        case "race":
          e = Race();
          break;
        case "leapfrog":
          e = LeapFrog();
          break;
        case "piggyback":
          e = Piggyback();
          break;
        case "tug":
          e = Tug();
          break;
        case "pass":
          e = PassBall();
          break;
        case "hide":
          e = HideSeek();
          break;
        case "gift2":
          e = GiftTwo();
          break;
        case "goodbye":
          e = Goodbye();
          break;
        case "carol":
          e = Carol();
          break;
      }
    if (e != null) {
      DuoStart(n, e);
      return true;
    }
    switch (n) {
      case "ufo":
        A.Do(n, 2, A.Ufo());
        return true;
      case "ducks":
        A.Do(n, 1, A.Ducks());
        return true;
      case "snail":
        A.Do(n, 1, A.GoldSnail());
        return true;
      case "arrow":
        A.Do(n, 1, A.LostArrow());
        return true;
      case "fallstar":
        A.Do(n, 1, A.FallStar());
        return true;
      case "santa":
        A.Do(n, 1, A.Santa());
        return true;
    }
    return false;
  }
  public void DebugB(float dx) {
    B.SizeNow(true);
    B.PlaceAt(Cl(A.X + dx, GroundMin(), GroundMax()), groundY, "ground");
    visitUntil = tNow + 500;
  }
}

partial class Buddy {
  public int danceSync;
  // ---------- Clawd 2 comes up ----------
  public IEnumerator InviteFromHome() {
    yield return ComeOut();
    yield return Invite();
  }
  public IEnumerator Invite() {
    K.visitAsked = K.visitNo = -99;
    if (surf == "win") yield return GetDown();
    if (surf != "ground") yield break;
    int side = K.X0 > (mon.work.Left + mon.work.Right) / 2f ? -1 : 1;
    yield return Go(K.X0 + side * 14 * u, Math.Abs(K.X0 - X) > 300 * s ? "run" : "trot");
    if (surf != "ground") yield break;
    dir = -side;
    P.turn = 44;
    P.lean = 12;
    P.ly = 1;
    P.hip = 2.2f;
    yield return 0.5f;
    SayV("invite.call", 1);
    K.visitAsked = Now;
    K.Out.Enqueue(K.v2 ? "invite rope" : "invite");
    double t0 = Now;
    while (Now - t0 < 8 && !K.visitPending && !(K.visitAsked < 0)) {
      P.a1 = Now - t0 < 1.6 ? 1.7f + 0.6f * Sin2(Now * 14) : 0;
      yield return null;
    }
    P.a1 = 0;
    if (!K.visitPending) {
      P.lean = 0;
      P.hip = 3;
      P.ly = 0;
      SayV("invite.nobody", 2);
      yield return 1.6f;
      yield break;
    }
    // lowers a rope over the bottom edge and holds on, right above the one who takes it
    float ex = K.B.InX;
    side = ex > (mon.work.Left + mon.work.Right) / 2f ? -1 : 1;
    if (Math.Abs(ex + side * 14 * u - X) > 4) {
      P.lean = 0;
      P.hip = 3;
      yield return Go(ex + side * 14 * u, "trot");
      if (surf != "ground") yield break;
      dir = -side;
      P.turn = 44;
      P.lean = 12;
      P.ly = 1;
    }
    P.a1 = 1;
    P.f1 = 3;
    P.a0 = 0.8f;
    P.f0 = 2.4f;
    yield return 0.2f;
    V b = new V(ex, K.bezelY + 30 * u);
    RopeOn(Hand(1), Hand(1) + new V(-side * 5 * u, 2 * u), 10 * u, 10);
    rope.reel = -1;
    rope.pinB = false;
    double t1 = Now;
    K.B.Do("climbin", 3, K.B.Visitor("held", K.visitAt));
    P.lean = -4;
    P.turn = 50;
    P.ly = 0.8f;
    while ((K.B.Is("climbin") || K.visitPending) && Now - t1 < 14 && surf == "ground") {
      float k = Ease((float)(Now - t1) / 0.7f), pull = K.B.climbPull;
      RopeLen(Lerp(10 * u, 46 * u, k));
      rope.a = Hand(1);
      if (k > 0.5f) {
        rope.pinB = true;
        rope.b = new V(Lerp(rope.p[9].x, b.x, 0.2f), Lerp(rope.p[9].y, b.y, 0.2f));
      }
      P.lean = -5 - 13 * pull;
      P.hip = 3 - 1.1f * pull;
      P.eyes = pull > 0.4f ? "strain" : null;
      P.f1 = 3 - pull;
      if (K.B.surf == "ground") break;
      yield return null;
    }
    rope.on = false;
    P.lean = 0;
    P.hip = 3;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.eyes = null;
    P.ly = 0;
    if (K.B.surf != "ground") yield break;
    yield return 0.3f;
    if (Chance(0.4)) {
      VX = side * 60 * s;
      P.lean = -14;
      yield return 0.3f;
      P.lean = 0;
    }
    P.eyes = "happy";
    double t2 = Now;
    while (Now - t2 < 3 && K.B.act != null && K.B.act.prio > 1) yield return null;
    if (K.duo == null && K.B.surf == "ground" && surf == "ground") K.Hello();
  }
  public float climbPull;
  // hand over hand up a rope down there, over the edge of the screen: first the pulls, then two paws, then two eyes, then all of him
  public IEnumerator ClimbOver(double at, float x) {
    surf = "wall";
    winH = IntPtr.Zero;
    scripted = true;
    hipInit = false;
    float g0 = mon.ground, y = g0 + 31 * u;
    X = x;
    Y = y;
    P.turn = 4;
    dir = from == null ? 1 : from.dir;
    P.ly = -1;
    P.eyes = null;
    climbPull = 0;
    P.on0 = P.on1 = true;
    P.w0 = new PointF(x - 8 * u, y - 9 * u);
    P.w1 = new PointF(x + 8 * u, y - 9 * u);
    while (Now < at) yield return null;
    // the place below the screen climbs and he comes over the edge with it, pull by pull, without a stop: paws on the
    // edge, eyes, all of him, and the feet leave the keys last
    if (from != null && from.ps != null) {
      while (OnLine(at)) {
        float k;
        int n = Pull(at, 0.227, out k);
        climbPull = Sin2(k * Math.PI);
        float e0 = g0 + 0.3f * u, hy = Math.Max(e0, Y - 9 * u), lift = 1.1f * u * climbPull;
        P.w0 = new PointF(X - 8 * u, hy - (n % 2 == 0 && hy > e0 ? lift : 0));
        P.w1 = new PointF(X + 8 * u, hy - (n % 2 != 0 && hy > e0 ? lift : 0));
        P.eyes = Y - 6 * u < g0 ? "big" : null;
        P.ly = -0.6f;
        flail = Y < g0 + 12 * u ? 0.5f : 0;
        yield return null;
      }
      LineEnd(at);
      climbPull = 0;
      P.on0 = P.on1 = false;
      P.w0 = P.w1 = PointF.Empty;
      OnTheGround(2);
      P.eyes = null;
      hip.Snap(2.2f);
      if (Chance(0.5)) {
        P.turn = 16;
        SayV("up.look");
        for (int i = 0; i < 2; i++) {
          P.lx = i == 0 ? -1 : 1;
          yield return 0.45f;
        }
        P.lx = 0;
      }
      yield return Shake();
      yield break;
    }
    int pulls = from == null ? 3 : 2;
    double per = from == null ? 0.34 : 0.27;
    for (int n = 0; n < pulls; n++) {
      double t0 = Now;
      float k = 0, y1 = y;
      while (k < 1) {
        k = (float)Math.Min(1, (Now - t0) / per);
        climbPull = Sin2(k * Math.PI);
        y = y1 - 16.2f / pulls * u * Ease((k - 0.1f) / 0.7f);
        X = x;
        Y = y;
        P.w0.Y = y - 9 * u;
        P.w1.Y = y - 9 * u;
        yield return null;
      }
    }
    yield return Mantle(IntPtr.Zero, 0, "up.look");
    climbPull = 0;
    if (surf == "ground") {
      if (Chance(0.5)) {
        P.turn = 16;
        SayV("up.look");
        for (int i = 0; i < 2; i++) {
          P.lx = i == 0 ? -1 : 1;
          yield return 0.5f;
        }
        P.lx = 0;
      }
      yield return Shake();
    }
  }
}

partial class PetBrain {
  public double duckSay;
  public void Hello() {
    if (Together && !Box.OpenOn(A.mon)) DuoStart("hello", Chance(0.5) ? HighFive() : HugScene());
  }
  public void Quack(Toy t, int d) {
    cb = A;
    PFx f = Fx("note", t.x + d * 30 * u, groundY - 12 * u);
    f.vy = -26 * s;
    f.life = 1.1f;
    f.own = A.id;
  }
}
