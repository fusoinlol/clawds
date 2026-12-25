// Clawd the desktop pet: going up and going home. Either of the two can be the first one up, because somebody called him, or by
// itself, and there are several ways to come over the bottom edge of the screen and to leave again (clawds_host.cs).
// Also here: how long they stay, who goes home when, and the plan for the next outing (pet_plan.json).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;

partial class PetBrain {
  // v2 = always so here (either Clawd, more ways up and down)
  public bool v2;
  public string why = "combo", how = "jump";
  public double stayUntil = 1e18;
  public string PlanFile, planLine;
  public double windMph;
  public string didWhat, didText;
  public double didAt = -99, touchedAt = -9999;
  double lastDownAt = -99, homeNo = -99;
  // the last ten: clawd_pet_rides.cs
  public static readonly string[] UPS = { "jump", "rope", "balloon", "umbrella", "ladder", "spring", "heli",
      "hotair", "hero", "jetpack", "glide", "carpet", "bubble", "pigeon", "hopper", "mole" }, DOWNS =
      { "dive", "umbrella", "rope", "fall", "heli", "hotair", "hero", "jetpack", "glide", "carpet", "bubble",
      "pigeon", "hopper", "mole" };
  public bool Self { get { return why == "self"; } }
  public string Daypart {
    get {
      int h = Hour;
      return h < 5 ? "late" : h < 11 ? "morning" : h < 18 ? "day" : h < 23 ? "evening" : "late";
    }
  }

  // tells the place below the screen when somebody goes over the edge: it drops in down there at that moment
  // the rest: clawd_pet_edge.cs
  public void Announce(Buddy b, double at, string h) { Announce(b, at, h, float.NaN, 0, 0); }
  // the one who stays becomes "A", the one everything else is about
  void SwapRoles() {
    Buddy x = A;
    A = B;
    B = x;
    A.id = 1;
    B.id = 2;
    foreach (PFx f in fx) f.own = f.own == 1 ? 2 : f.own == 2 ? 1 : f.own;
    cb = A;
    visitUntil = 1e18;
    Log("Clawd " + A.who + " is on its own now");
  }
  public void WentHome(Buddy b) {
    Log("Clawd " + b.who + " went home, the other one stays");
    if (b == A && B.Out) SwapRoles();
  }

  // how long the first one stays. Asked up: as long as the owner is around. By itself: a while, each in its own way
  public void PlanStay() {
    bool one = A.who == 1;
    double m = Self ? (one ? Rnd(25, 65) : Rnd(35, 80)) : Rnd(120, 260);
    if (Self && Late) m = Rnd(15, 35);
    stayUntil = appearAt + m * 60;
    Log("stays " + m.ToString("0") + " min");
  }
  // the owner is playing with it: no hurry
  public void Touched() {
    touchedAt = tNow;
    if (Self && stayUntil < 1e17) stayUntil = Math.Max(stayUntil, tNow + Rnd(10, 25) * 60);
  }

  // is it time to go home? Asked when A has nothing to do
  bool HomeMaybe() {
    if (!v2 || leaving || visitPending || asks > 0 || RingingTimer || holdingCursor) return false;
    double t = tNow, idle = W.IdleSec();
    // the owner has gone to bed: so do they
    bool bed = !Self && idle > 1500 && (Hour >= 23 || Hour < 7);
    if (t < stayUntil && !bed || t - touchedAt < 60 || t < homeNo) return false;
    if (B.Out && (B.act == null || B.act.prio > 1 || !B.OnSurf)) return false;
    GoingHome();
    return true;
  }
  public void GoingHome() {
    PanelClose();
    if (duo != null) EndDuo();
    double r = rnd.NextDouble();
    if (!B.Out) {
      LastOnes();
      Depart(A, PickDown(A), false, 0, true);
      return;
    }
    if (RideHome()) return;
    if (r < 0.42 && A.mon == H && B.mon == H && A.surf == "ground" && B.surf == "ground") {
      LastOnes();
      DuoStart("carry", CarryHome(false));
      return;
    }
    if (r < 0.75) {
      LastOnes();
      Buddy f = Chance(0.5) ? A : B, o = Other(f);
      Depart(f, PickDown(f), false, 0, true);
      Depart(o, PickDown(o), false, Rnd(1.6, 4.2), true);
      return;
    }
    // only one of them goes, the other one wants to stay a bit longer
    Buddy g = Chance(0.5) ? A : B, st = Other(g);
    stayUntil = tNow + Rnd(20, 50) * 60;
    Depart(g, PickDown(g), false, 0, true);
    if (st.Calm && st.mon == g.mon) {
      cb = st;
      st.Do("byebye", 1, st.SeeOff(g));
    }
  }
  void LastOnes() {
    CalmOver("going home");
    leaving = true;
    eta = tNow + 28;
    foreach (Buddy b in new Buddy[] { A, B })
      if (b.Out) eta = Math.Max(eta, tNow + 28 + (b.mon != H ? 60 : 0) + Math.Min(40, Math.Abs(b.X - X0) / (45 * s)));
    LetGoOfCursor(null, "home");
    if (LifeOn) Life.wasOut = false;
    Log("going home");
  }
  public string PickDown(Buddy b) { return PickDown(b, false); }
  public string PickDown(Buddy b, bool hurry) {
    string m = MoreDown(b, hurry);
    if (m != null) return m;
    double r = rnd.NextDouble();
    if (b.who == 1) return r < 0.44 ? "dive" : r < 0.66 ? "fall" : r < 0.84 ? "rope" : "umbrella";
    return r < 0.42 ? "umbrella" : r < 0.72 ? "rope" : r < 0.88 ? "dive" : "fall";
  }
  void Depart(Buddy b, string h, bool hurry, double wait, bool talk) {
    cb = b;
    b.announced = false;
    if (b.surf == "wall" && b.Y > b.mon.ground + 2 * b.u) {
      b.Do("leave", 3, b.DropBack());
      return;
    }
    b.Do("leave", 3, b.GoDown(h, hurry, wait, talk));
  }

  // "bye" from the place below the screen: everybody comes home now, in a few seconds
  void LeaveV2(double t) {
    eta = t + 9;
    Buddy[] bs = { A, B };
    if (Hidden || A.Is("arrive") && t < appearAt) {
      foreach (Buddy b in bs)
        if (b.Out || b.Is("arrive") || b.Is("climbin")) {
          Announce(b, t + 0.35 + (b == B ? 0.5 : 0), "fall");
          b.Abort();
          b.surf = "none";
        }
      eta = t + 0.6;
      return;
    }
    if (B.Out && A.surf == "ground" && B.surf == "ground" && A.mon == H && B.mon == H && Math.Abs(A.X - X0) < 600 * s
        && Math.Abs(B.X - X0) < 600 * s && Chance(0.45)) {
      DuoStart("carry", CarryHome(true));
      return;
    }
    if (B.Out) {
      bool aFirst = Math.Abs(A.X - X0) < Math.Abs(B.X - X0);
      Depart(A, PickDown(A, true), true, aFirst ? 0 : 1.3, true);
      Depart(B, PickDown(B, true), true, aFirst ? 1.3 : 0, true);
    } else Depart(A, PickDown(A, true), true, 0, true);
  }
  // called every frame while leaving in the new way: finished when nobody is left, and nobody is ever lost
  void LeavingStep(double t) {
    if (Done) return;
    Buddy[] bs = { A, B };
    if (duo == null)
      foreach (Buddy b in bs)
        if (b.Out && b.act == null) {
          cb = b;
          if (!b.OnSurf && b.surf != "held") {
            b.surf = "air";
            b.scripted = false;
            b.Do("falling", 2, b.Falling(null));
          } else if (!b.announced || b.OnSurf) Depart(b, PickDown(b, true), true, 0, false);
        }
    if (t > eta + 5)
      foreach (Buddy b in bs)
        if (b.Out && !(b.announced && t < b.goneAt + 1)) {
          Log("LATE, dropped " + b.who);
          if (!b.announced) Announce(b, t + 0.3, "fall");
          b.Abort();
          b.surf = "none";
        }
    if (!A.Out && !B.Out && t > lastDownAt + 0.25) Finish("gone");
  }

  // ---------- the two of them go home together, one on the other's back ----------
  IEnumerator CarryHome(bool hurry) {
    Buddy lo = A.who == 1 ? A : B;
    if (Chance(0.3)) lo = Other(lo);
    Buddy hi = Other(lo);
    lo.announced = hi.announced = false;
    lo.Hush();
    hi.Hush();
    if (hurry) {
      lo.P.eyes = hi.P.eyes = "happy";
      hi.SayV("carry.ask", 1);
      yield return 0.3f;
    } else {
      hi.P.eyes = "sleepy";
      hi.SayV("carry.ask", 1);
      yield return 1.3f;
      lo.SayV("carry.ok", 1);
      yield return 0.6f;
    }
    float sd = hi.X >= lo.X ? 1 : -1;
    string g = hurry ? "dash" : Math.Max(Math.Abs(lo.X - X0), Math.Abs(hi.X - X0)) > 500 * s ? "trot" : "walk";
    Edge ed = Place(lo, "carry");
    if (ed != null && Math.Sign(ed.v) != sd) {
      float md = (float)Math.Round(ed.x / PITCH) * PITCH;
      ed.x = 2 * md - ed.x;
      ed.v = -ed.v;
    }
    const float FLY = Buddy.CARRY0;
    float lx = ed == null ? X0 - sd * 13 * u : Over(ed.x) - ed.v * PerUnit * FLY;
    lx = Cl(lx, H.Min + 14 * u, H.Max - 14 * u);
    float gap = 26 * u;
    yield return Par(lo.Go(lx, g), hi.Go(lx + sd * gap, g));
    if (lo.surf != "ground" || hi.surf != "ground") yield break;
    yield return Par(lo.Shrink(hurry), hi.Shrink(hurry));
    gap = 26 * lo.GoalU;
    yield return Par(lo.Go(lx, "trot"), hi.Go(lx + sd * gap, "trot"));
    if (lo.surf != "ground" || hi.surf != "ground") yield break;
    lo.dir = (int)sd;
    hi.dir = -(int)sd;
    lo.P.turn = 26;
    hi.P.turn = 46;
    lo.P.hip = 1.2f;
    yield return hurry ? 0.1f : 0.4f;
    hi.P.hip = 1.5f;
    hi.P.q = -0.16f;
    yield return 0.16f;
    hi.P.hip = 3;
    hi.P.q = 0;
    hi.P.a0 = hi.P.a1 = 1.8f;
    float x0 = hi.X;
    double t0 = tNow;
    hi.surf = "wall";
    hi.winH = IntPtr.Zero;
    hi.scripted = true;
    while (tNow - t0 < 0.42) {
      float k = (float)((tNow - t0) / 0.42);
      hi.X = Lerp0(x0, lo.Head.x, k);
      hi.Y = Lerp0(groundY, lo.Head.y + 0.4f * u, k) - 4 * 26 * s * k * (1 - k);
      hi.P.tuck = 0.8f;
      yield return null;
    }
    // the first one named carries
    hi.P.tuck = 0;
    lo.Jolt(-9, -50);
    hi.P.eyes = "happy";
    hi.dir = lo.dir = 1;
    hi.P.turn = lo.P.turn = 20;
    hi.P.a0 = hi.P.a1 = 1.2f;
    lo.P.eyes = "strain";
    lo.P.hip = 2.4f;
    double wave = tNow + (hurry ? 0.5 : 1.5), at = wave + 0.36 + (ed == null ? 0.62 : FLY);
    float vx = ed == null ? 0 : ed.v * PerUnit, px = ed == null ? float.NaN : lo.X + vx * FLY;
    string line = ed == null ? null : global::Edge.Line(delegate(double e) {
      float z = (float)(FLY + e);
      return new float[] { 3 * (60 * z - 150 * z * z), ed.v * (float)e, 5, 100 };
    }, 0.44);
    Announce(lo, at, "carry", px, vx, 5, line);
    Announce(hi, at, "carry", px, vx, 0, line);
    while (tNow < wave) {
      float e = (float)(tNow - t0);
      hi.P.a1 = 1.9f + 0.6f * (float)Math.Sin(e * 15);
      Seat(hi, lo, e);
      yield return null;
    }
    lo.P.hip = 1.2f;
    lo.P.q = -0.14f;
    double t1 = tNow;
    t1 = wave;
    while (tNow - t1 < 0.36) {
      Seat(hi, lo, 0);
      yield return null;
    }
    hi.P.a0 = hi.P.a1 = 2.3f;
    hi.P.eyes = "big";
    lo.P.hip = 3;
    lo.P.q = 0;
    lo.P.a0 = lo.P.a1 = 2;
    Dust(lo.X, lo.Y, 5, s);
    lo.surf = "wall";
    lo.winH = IntPtr.Zero;
    lo.scripted = true;
    float xa = lo.X;
    t1 = wave + 0.36;
    hi.SayV("carry.jump", 1);
    while (true) {
      float e = (float)(tNow - t1), h = 60 * u * e - 150 * u * e * e;
      lo.X = ed == null ? Lerp0(xa, X0, Math.Min(1, e / 0.4f)) : xa + vx * e;
      lo.Y = groundY + (bezelY - groundY) * Math.Min(1, e / 0.4f) - h;
      lo.P.lean = 5;
      Seat(hi, lo, 0);
      if (h < -51 * u) break;
      yield return null;
    }
    foreach (Buddy b in new Buddy[] { lo, hi }) {
      b.surf = "none";
      b.scripted = false;
      b.HushNow();
      b.P.Reset();
    }
  }
  void Seat(Buddy hi, Buddy lo, float e) {
    V hd = lo.Head;
    float w = (float)Math.Sin(e * 3.1);
    hi.X = hd.x + w * 0.5f * u;
    hi.Y = hd.y + 0.4f * u;
    hi.P.lean = -w * 6;
  }

  // ---------- the next outing ----------
  public void WritePlan() {
    // one day in six is a quiet one
    if (!v2) return;
    DateTime d = W.Local;
    int wd = A.who;
    uint q = unchecked((uint)d.DayOfYear * 2654435761u + (uint)d.Year);
    bool quiet = (q >> 7) % 6 == 0;
    int next = Chance(0.6) ? 3 - wd : wd;
    double m = next == 1 ? Rnd(45, 110) : Rnd(60, 140);
    if (!Self) m += Rnd(20, 60);
    if (quiet) m *= 1.5;
    VLine up = Chance(0.55) ? Words.Pick(this, next == A.who ? A : B, "go.up", null) : null;
    if (up != null) Words.Said(next, up.key, up.hash, tNow, null);
    string say = up == null ? "" : up.text, hw = PickUp(next);
    bool both = Chance(0.1);
    planLine = "{\"v\":1,\"who\":" + next + ",\"after\":" +
        ((long)((Wall + m * 60) * 1000)).ToString(CultureInfo.InvariantCulture) + ",\"how\":\"" + hw +
        "\",\"both\":" + (both ? "true" : "false") + ",\"say\":\"" + say.Replace("\\", "").Replace("\"", "") + "\"}";
    Log("plan " + planLine);
    if (PlanFile != null)
      try {
        string tmp = PlanFile + ".tmp";
        Files.Write(tmp, planLine);
        if (Files.Exists(PlanFile)) Files.Replace(tmp, PlanFile, null);
        else Files.Move(tmp, PlanFile);
      } catch {
      }
  }
  public string PickUp(int who) {
    string m = MoreUp(who);
    if (m != null) return m;
    double r = rnd.NextDouble();
    if (windMph >= 15 && r < 0.5) return "umbrella";
    if (who == 1)
      return r < 0.26 ? "jump" : r < 0.52 ? "spring" : r < 0.72 ? "balloon" : r < 0.88 ? "ladder" : "rope";
    return r < 0.32 ? "rope" : r < 0.56 ? "ladder" : r < 0.76 ? "umbrella" : r < 0.92 ? "balloon" : "jump";
  }

  public void DebugDown(string h) {
    tNow = W.Now;
    if (duo != null) EndDuo();
    LastOnes();
    if (h == "carry") DuoStart("carry", CarryHome(false));
    else Depart(A, h, false, 0, true);
  }

  // ---------- news from the one below ----------
  void SceneAnswer(string kind, string id) { Log("scene " + kind + " " + id); }
  void Did(string verb, string text) {
    didWhat = verb;
    didText = text;
    didAt = tNow;
    Log("below: " + verb);
    if (LifeOn) Life.Bump("did:" + verb, 1);
  }
  // the one down there did something: a word about it from his seat. Not every time, and never often
  void DidStep(double t) {
    if (!v2 || didWhat == null) return;
    if (B.Out || t - didAt > 6) {
      didWhat = null;
      return;
    }
    if (!A.Free || !A.Is("spot") || A.bub != null || A.mon != H || A.surf != "ground" || !Ready("did", 600)) return;
    string d = didWhat;
    didWhat = null;
    if (Voice.For("did." + d) == null || !Chance(d == "waves" ? 0.8 : 0.5)) return;
    Used("did");
    if (d == "waves") Out.Enqueue("wave");
    A.Over("remark", A.Remark("did." + d, d == "waves" ? "wave" : d == "dance" ? "bounce" : d == "sleep" ? "whisper"
        : "nod"));
  }
}

partial class Buddy {
  public bool announced;
  bool FirstTime { get { return !K.LifeOn || Li.Get("arrivals") < 1; } }
  static PointF PF(float x, float y) { return new PointF(x, y); }

  // ================= coming up =================
  public IEnumerator Arrive() {
    arrived = false;
    double T = K.appearAt;
    string h = K.how;
    bool show = who == 1 && !K.Self && h == "jump", first = FirstTime;
    yield return UpBy(h, T, InX);
    K.Out.Enqueue("landed");
    arrived = true;
    Bump("arrivals");
    Bump("up" + who);
    if (!OnSurf) yield break;
    yield return Grow();
    if (!OnSurf) yield break;
    if (show || first) yield return HelloBig(first);
    else yield return HelloQuiet();
    P.eyes = null;
    P.turn = 0;
    P.lx = P.ly = 0;
    if (K.HomeOn && K.homeNew) {
      yield return 0.4f;
      yield return MoveIn();
    }
  }
  // the big hello: the one on the place below the screen reacts to these moments
  IEnumerator HelloBig(bool first) {
    P.turn = 46;
    P.lx = 1;
    P.ly = -0.5f;
    yield return 0.25f;
    if (first) Say(who == 1 ? "whoa... it's huge up here" : "oh. it's big up here");
    yield return 0.35f;
    P.ly = -1;
    yield return 0.2f;
    dir = -1;
    P.lx = -1;
    P.ly = -0.3f;
    yield return 0.5f;
    P.turn = 0;
    P.lx = P.ly = 0;
    yield return 0.25f;
    P.eyes = "happy";
    P.blush = true;
    K.Hearts(this, 1);
    if (SayV("hi." + K.Daypart, 1)) K.Used("greet");
    yield return Wave(1.35);
    P.eyes = null;
    P.blush = false;
    if (first) yield return Hops(2, 20);
    else if (Chance(0.5)) {
      yield return 0.3f;
      yield return who == 1 ? Hops(2, 18) : Quick("happy", null);
    }
  }
  // came up by itself: mostly it just gets on with things. A greeting only when the owner hasn't had one for a while
  IEnumerator HelloQuiet() {
    LookAhead();
    P.turn = 30;
    yield return Rnd(0.2, 0.5);
    bool greet = K.Ready("greet", 3 * 3600) && K.W.IdleSec() < 90;
    P.lx = 1;
    P.ly = -0.4f;
    yield return Rnd(0.4, 0.8);
    P.lx = -1;
    yield return Rnd(0.4, 0.7);
    P.lx = 0;
    P.ly = 0;
    if (Chance(0.4)) {
      dir = -dir;
      yield return 0.5f;
    }
    if (greet && !SpokeHere) {
      LookCursor(true);
      yield return 0.3f;
      P.turn = 0;
      P.eyes = "happy";
      if (SayV("hi." + K.Daypart, 1)) K.Used("greet");
      yield return Wave(who == 1 ? 1.3 : 0.9);
      P.eyes = null;
    } else if (Chance(K.Self ? 0.5 : 0.8)) {
      SayV(K.Self ? "up.self" : "up.called");
      yield return who == 1 && Chance(0.4) ? Hops(1, 14) : Idle(1.2f);
    }
    yield return 0.3f;
  }
  // the second one: after the combo, an invitation, or by its own idea
  public IEnumerator Visitor(string h, double at) {
    yield return UpBy(h, at, InX);
    K.Arrived();
    Bump("up" + who);
    if (!OnSurf) yield break;
    yield return 0.15f;
    yield return Grow();
    if (!OnSurf) yield break;
    P.eyes = "happy";
    Buddy o = K.Other(this);
    if (!SpokeHere && o.Out) {
      dir = o.X > X ? 1 : -1;
      P.turn = 34;
      SayV("up.second");
    }
    if (Chance(0.5)) yield return Wave(0.9);
    else yield return Hops(1, 14);
    P.eyes = null;
    bool said = SpokeHere;
    yield return SettleIn(Rnd(3.2, 6));
    if (OnSurf && o.surf == "ground" && o.Calm && K.duo == null && o.mon == mon) K.Hello(said);
  }

  public IEnumerator UpBy(string h, double T, float x0) {
    SizeNow(false);
    IEnumerator m = RideUp(h, T, x0);
    if (m != null) return m;
    switch (h) {
      case "held":
        return ClimbOver(T, x0);
      case "rope":
        return UpRope(T, x0);
      case "balloon":
        return UpBalloon(T, x0);
      case "umbrella":
        return UpUmbrella(T, x0);
      case "ladder":
        return UpLadder(T, x0);
      case "spring":
        return UpSpring(T, x0);
      default:
        return UpJump(T, x0);
    }
  }
  void Below(float x0) {
    surf = "wall";
    winH = IntPtr.Zero;
    scripted = true;
    hipInit = false;
    X = x0;
    Y = K.bezelY + 40 * u;
    dir = from == null ? 1 : from.dir;
    P.turn = from != null && from.front ? 0 : 18;
    if (from != null) P.lean = from.lean;
    VX = VY = 0;
  }
  // (where the toy box is open he stands on its edge)
  void OnTheGround(float kick) {
    bool up = Atop;
    float y = Math.Min(Y, mon.ground);
    if (!up) {
      surf = "ground";
      Y = mon.ground;
    }
    scripted = false;
    tumble = false;
    VX = VY = 0;
    landAt = Now;
    q.v -= kick;
    hip.v -= kick * 7;
    P.a0 = P.a1 = 0;
    P.tuck = P.splay = P.lean = P.q = 0;
    P.on0 = P.on1 = false;
    P.ly = P.lx = 0;
    if (!up && Bx.Solid && Bx.InZone(this, X)) {
      Y = y;
      ToyTop(Math.Max(0, y - Bx.bar.Top));
    }
    if (kick > 3) K.Dust(X, Y, (int)kick, s);
  }
  float LandY(float x) { return Bx.Solid && Bx.InZone(this, x) ? Bx.bar.Top : mon.ground; }
  // the rest of a jump: how fast he still is (pixels a second) and how high it goes; without a line from the place
  // below the screen he comes up from below the edge with all his arms
  float arcV, arcTop;
  void UpArc(double T, float pk, double dur, float kp, out double rest) {
    rest = LineEnd(T);
    arcTop = pk;
    if (rest > T) {
      arcV = Math.Max(60 * u, from.vy * PU);
      arcTop = Math.Max(pk, K.bezelY - Y + 20 * u);
    } else {
      Y = K.bezelY + 24 * u;
      arcV = 2 * (pk + 24 * u) / (float)(dur * kp);
    }
  }
  // the first second is always the same, so that the other one can follow
  IEnumerator UpJump(double T, float x0) {
    // straight on, the way he left the place below
    Below(x0);
    float dx = from == null ? 50 * s : Cl(x0 + InV, mon.Min, mon.Max) - x0;
    while (Now < T) yield return null;
    surf = "air";
    scripted = true;
    tumble = true;
    av = 0;
    hipInit = false;
    loose = 1;
    float h = 0;
    P.eyes = "big";
    P.a0 = P.a1 = 2.4f;
    airSince = Now;
    while (OnLine(T)) yield return null;
    double rest;
    float tx = x0 + dx;
    UpArc(T, 70 * u, 1.0, 0.55f, out rest);
    float x1 = X, h1 = (K.bezelY - Y), v1 = arcV, pk = arcTop, a = v1 * v1 / (2 * (pk - h1)), tp = v1 / a, tf =
        Math.Max(0.3f, (float)(T + 1.0 - rest) - tp), all = tp + tf;
    while (Now - rest < all) {
      float e = Math.Max(0, (float)(Now - rest)), k = Cl((float)(Now - T), 0, 1), f = (e - tp) / tf;
      h = e < tp ? h1 + v1 * e - a / 2 * e * e : pk * (1 - f * f);
      X = Lerp(x1, tx, e / all);
      Y = Lerp(K.bezelY, LandY(tx), e / all) - h;
      float r = Cl((k - 0.16f) / 0.62f, 0, 1);
      rot.x = 360 * (r - (float)Math.Sin(r * 6.2832) / 6.2832f * 0.6f);
      av = 0;
      P.tuck = k > 0.2f && k < 0.72f ? 1 : 0;
      VY = e < tp ? -300 : 420 * s;
      yield return null;
    }
    rot.Snap(0);
    X = tx;
    OnTheGround(10);
    P.a0 = P.a1 = 1.1f;
    P.turn = 0;
    yield return 0.35f;
    P.a0 = P.a1 = 0;
    P.eyes = null;
  }
  // shot up by a big spring: much too high, two turns, a hard landing that bounces
  IEnumerator UpSpring(double T, float x0) {
    Below(x0);
    while (Now < T) yield return null;
    surf = "air";
    scripted = true;
    tumble = true;
    loose = 1;
    P.eyes = "big";
    P.mouth = "open";
    airSince = Now;
    float pk = Rnd(120, 165) * u, dur = from == null ? 1.35f : 1.6f, sd = Way0, tx =
        Cl(x0 + (from == null ? sd * Rnd(60, 150) * s : InV * dur), mon.Min, mon.Max);
    bool said = false;
    if (from == null || from.ps == null) q.v += 9;
    P.a0 = P.a1 = 2.4f;
    while (OnLine(T)) yield return null;
    double rest;
    UpArc(T, pk, dur, 0.42f, out rest);
    float x1 = X, h1 = K.bezelY - Y, v1 = arcV, a = v1 * v1 / (2 * (arcTop - h1)), tp = v1 / a, tf =
        Math.Max(0.45f, (float)(T + dur - rest) - tp), all = tp + tf;
    pk = arcTop;
    while (Now - rest < all) {
      float k = Cl((float)((Now - T) / (rest - T + all)), 0, 1), kp = (float)((rest - T + tp) / (rest - T + all)),
          e = Math.Max(0, (float)(Now - rest)), f = (e - tp) / tf, h = e < tp ? h1 + v1 * e - a / 2 * e * e
          : pk * (1 - f * f);
      X = Lerp(x1, tx, e / all);
      Y = Lerp(K.bezelY, LandY(tx), Math.Min(1, e / all * 2)) - h;
      rot.x = sd * 720 * Ease((k - 0.2f) / 0.7f);
      av = 0;
      {
        float w = from == null ? 1 : Ease((k - 0.12f) / 0.2f);
        P.a0 = Lerp(2.4f, 1.4f + Sin2(Now * 15), w);
        P.a1 = Lerp(2.4f, 1.4f - Sin2(Now * 15), w);
      }
      if (!said && k > 0.36f) {
        said = true;
        SayV("up.high", 1);
      }
      VY = k < kp ? -300 : 420 * s;
      yield return null;
    }
    rot.Snap(0);
    X = tx;
    P.mouth = null;
    OnTheGround(12);
    yield return 0.12f;
    if (who == 1) {
      Hop(26);
      while (surf == "air") yield return null;
      Hop(9);
      while (surf == "air") yield return null;
      P.eyes = "star";
      yield return 0.5f;
    } else {
      P.loaf = 1;
      P.eyes = "x";
      yield return 0.8f;
      P.loaf = 0;
    }
    yield return Dizzy(0.9);
    P.eyes = null;
  }
  // hangs from a balloon that rises over the edge, swings a little, and lets go
  IEnumerator UpBalloon(double T, float x0) {
    tint = from == null ? -1 : (int)((long)Math.Round((T + K.lag) * 1000) % 4);
    Below(x0);
    P.h1 = "balloon";
    P.a1 = 2.5f;
    while (Now < T) yield return null;
    P.eyes = "big";
    bool said = false, line = from != null && from.ps != null;
    while (OnLine(T)) {
      P.a1 = 2.5f;
      P.a0 = 0.7f + 0.4f * Sin2(Now * 7);
      P.ly = 1;
      yield return null;
    }
    double t0 = LineEnd(T);
    if (line) x0 = X;
    float hi = Rnd(46, 88) * u, sd = Way0, y0 = line ? Y : K.bezelY + 40 * u;
    double d = line ? Math.Max(2, 3.4 - from.Len) : 3.4;
    while (Now - t0 < d) {
      float k = (float)((Now - t0) / d);
      Y = Rise(y0, mon.ground - hi, d, k);
      X = Cl(x0 + Coast(t0) + sd * 50 * s * Sin2(k * 4.6) * k, mon.Min, mon.Max);
      P.lean = LeanIn(-10 + 8 * Sin2(k * 9), t0);
      P.a1 = 2.5f;
      P.a0 = 0.7f + 0.4f * Sin2(Now * 7);
      flail = 0.25f;
      P.ly = k < 0.5f ? 1 : 0;
      P.lx = Sin2(k * 6);
      if (!said && k > 0.45f) {
        said = true;
        P.eyes = null;
        SayV("up.balloon");
      }
      yield return null;
    }
    V h = Hand(1);
    P.h1 = null;
    int tn = tint;
    tint = -1;
    bool pop = Chance(0.5);
    if (pop) {
      K.Confetti(h.x, h.y - 14 * u, 8);
      K.Bang(this);
    } else {
      Toy b = K.AddToy("balloon", h.x, h.y);
      b.stage = tn + 1;
      b.vy = -70 * s;
      b.vx = 12 * s;
      b.life = 9;
    }
    surf = "air";
    scripted = false;
    VX = VY = 0;
    fallFrom = Y;
    airSince = Now;
    P.eyes = pop ? "big" : null;
    P.a0 = P.a1 = 2;
    while (surf == "air") {
      if (pop) flail = 1;
      yield return null;
    }
    OnTheGround(pop ? 8 : 6);
    if (pop) {
      P.eyes = "closed";
      yield return 0.5f;
    } else {
      P.ly = -1;
      double t1 = Now;
      while (Now - t1 < 1.2) {
        P.a1 = 1.7f + 0.4f * Sin2(Now * 13);
        yield return null;
      }
      P.a1 = 0;
      P.ly = 0;
    }
    P.eyes = null;
  }
  // a gust of wind under the umbrella: up fast, down slowly
  IEnumerator UpUmbrella(double T, float x0) {
    Below(x0);
    P.h1 = "umbrella";
    P.amt = 1;
    P.a1 = 2.4f;
    while (Now < T) yield return null;
    P.eyes = "big";
    bool said = false, line = from != null && from.ps != null;
    while (OnLine(T)) {
      P.a1 = 2.4f;
      P.a0 = 1;
      flail = 0.4f;
      yield return null;
    }
    double t0 = LineEnd(T), d = line ? 0.95 : 1.3;
    if (line) x0 = X;
    float sd = Way0, hi = Rnd(78, 120) * u, y0 = line ? Y : K.bezelY + 40 * u;
    while (Now - t0 < d) {
      float k = (float)((Now - t0) / d);
      Y = Rise(y0, mon.ground - hi, d, k);
      X = Cl(x0 + Coast(t0) + sd * 46 * s * (from == null ? k : k * k), mon.Min, mon.Max);
      P.lean = LeanIn(-13 + sd * dir * 7 * (1 - k), t0);
      P.a1 = 2.4f;
      P.a0 = 1;
      flail = 0.5f;
      if (Chance(0.14)) {
        PFx f = K.Fx("leaf", X - sd * Rnd(10, 40) * s, Y + Rnd(-10, 30) * s);
        f.vx = sd * Rnd(60, 140) * s;
        f.vy = -Rnd(40, 110) * s;
        f.life = 1.4f;
        f.col = Ink.H(K.Winter ? "#E6EAF2" : "#8CBF5A");
      }
      yield return null;
    }
    surf = "air";
    scripted = false;
    VX = sd * 30 * s;
    VY = 0;
    airSince = Now;
    fallFrom = Y;
    chute = true;
    chuteX = sd * Rnd(10, 34) * s;
    q.v += 6;
    P.eyes = null;
    while (surf == "air") {
      P.a1 = 2.4f;
      P.a0 = 0.7f;
      P.ly = 0.8f;
      P.splay = 0.4f;
      if (!said && Now - t0 > 1.8) {
        said = true;
        SayV("up.umbrella");
      }
      yield return null;
    }
    chute = false;
    OnTheGround(3);
    P.a1 = 2.4f;
    yield return 0.25f;
    for (float e = 1; e > 0; e -= K.dtNow * 5) {
      P.amt = e;
      yield return null;
    }
    P.h1 = null;
    P.a1 = 0;
    if (Chance(0.5)) yield return Shake();
  }
  // a hook flies over the edge, then a pair of hands, two eyes, and the rest of it
  IEnumerator UpRope(double T, float x0) {
    Below(x0);
    while (Now < T - (from != null && from.ps != null ? 2.6 : 0.45)) yield return null;
    Toy h = K.AddToy("art:hook", x0 + (from == null ? 12 : from.dir * 8.2f) * u, mon.ground);
    h.life = 14;
    h.shake = 0.6f;
    K.Dust(h.x, h.y, 2, s);
    try {
      yield return ClimbOver(T, x0);
      h.shake = 0.4f;
      yield return 0.2f;
      dir = from == null ? 1 : from.dir;
      P.turn = 40;
      P.hip = 1.7f;
      P.lean = 9;
      P.a1 = 0.5f;
      P.f1 = 3;
      yield return 0.3f;
    } finally {
      h.life = 0;
    }
    P.hip = 3;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    yield return 0.2f;
  }
  IEnumerator UpRungs(double T, float x0) {
    Below(x0);
    while (Now < T - 2.2) yield return null;
    float g0 = mon.ground, top = K.bezelY - 22 * u;
    Toy l = K.AddToy("art:ladder", x0, K.bezelY + 4 * u);
    l.life = 20;
    double t0 = Now, d0 = Math.Min(0.3, Math.Max(0.05, T - t0)), off = T + from.Len + 1.0;
    try {
      while (Now < T) {
        float k = Cl((float)((Now - t0) / d0), 0, 1);
        l.y = Lerp(K.bezelY + 4 * u, top, k * k) + (k >= 1 ? 0 : 0);
        yield return null;
      }
      l.y = top;
      P.turn = 0;
      P.eyes = null;
      P.ly = -0.7f;
      bool said = false;
      while (OnLine(T)) {
        float k;
        int n = Pull(T, 0.25, out k);
        P.a0 = n % 2 == 0 ? 1.9f - 1.9f * k : 1.9f * k;
        P.a1 = n % 2 == 0 ? 1.9f * k : 1.9f - 1.9f * k;
        if (!said && n < 2) {
          said = true;
          SayV("up.ladder");
        }
        yield return null;
      }
      LineEnd(T);
      OnTheGround(1);
      dir = 1;
      yield return Go(Room(X + 15 * u), "trot");
      dir = -1;
      P.turn = 34;
      P.ly = 1;
      bool wob = Chance(0.4);
      while (Now < off - 0.35) yield return null;
      P.a1 = 1.2f;
      while (Now < off) yield return null;
      P.a1 = 0;
      K.Bang(this);
      P.eyes = "big";
      while (Now - off < 0.42) {
        float k = (float)((Now - off) / 0.42);
        l.y = top + 26 * u * k * k;
        yield return null;
      }
      l.life = 0;
      if (Chance(0.6)) SayV("up.ladder2");
      yield return wob ? 0.9f : 0.5f;
    } finally {
      l.life = 0;
    }
    P.ly = 0;
    P.eyes = null;
    yield return 0.2f;
  }
  // over the top of a ladder that somebody holds down there
  IEnumerator UpLadder(double T, float x0) {
    if (from != null && from.ps != null) {
      yield return UpRungs(T, x0);
      yield break;
    }
    Below(x0);
    while (Now < T - 0.5) yield return null;
    float g0 = mon.ground;
    Toy l = K.AddToy("art:ladder", x0, g0 + 4 * u);
    l.life = 14;
    double t0 = Now;
    try {
      while (Now < T) {
        l.y = Lerp(g0 + 4 * u, g0 - 11 * u, Ease((float)((Now - t0) / 0.42)));
        yield return null;
      }
      l.y = g0 - 11 * u;
      float y = g0 + (from == null ? 24 : 28) * u, top = g0 - 11 * u;
      P.turn = from == null ? 14 : 0;
      P.on0 = P.on1 = true;
      P.eyes = null;
      int n = 0;
      double step = from == null ? 0.27 : 0.17;
      float[] hy = { y - 9 * u, y - 5 * u };
      while (y > g0 - 1.5f * u && n < 10) {
        int H = n % 2;
        float hf = hy[H], ht = Math.Max(top, hy[1 - H] - 4 * u), y1 = y, y2 = y - 4 * u;
        double t1 = Now;
        float k = 0;
        while (k < 1) {
          k = (float)Math.Min(1, (Now - t1) / step);
          y = Lerp(y1, y2, Ease(k));
          hy[H] = Lerp(hf, ht, Ease(k * 1.3f));
          Y = y;
          X = x0 + (H == 0 ? -1 : 1) * 0.5f * u * Sin2(k * Math.PI);
          l.x = x0 + 0.4f * u * Sin2(Now * 7);
          P.w0 = PF(l.x - 8 * u, hy[0]);
          P.w1 = PF(l.x + 8 * u, hy[1]);
          P.lean = (H == 0 ? 4 : -4) * Sin2(k * Math.PI);
          P.ly = -0.7f;
          yield return null;
        }
        n++;
        if (n == 5) SayV("up.ladder");
      }
      OnTheGround(1);
      X = x0;
      yield return Go(Room(x0 + 15 * u), "walk");
      dir = -1;
      P.turn = 34;
      P.ly = 1;
      t0 = Now;
      bool wob = Chance(0.4);
      if (Chance(0.6)) SayV("up.ladder2");
      while (Now - t0 < 0.9) {
        P.a1 = 1.3f + 0.4f * Sin2(Now * 13);
        yield return null;
      }
      P.a1 = 0;
      t0 = Now;
      while (Now - t0 < 0.55) {
        float k = (float)((Now - t0) / 0.55);
        l.y = g0 - 11 * u + 15 * u * k * k;
        yield return null;
      }
      if (wob) {
        K.Bang(this);
        P.eyes = "big";
        yield return 0.6f;
      }
    } finally {
      l.life = 0;
    }
    P.ly = 0;
    P.eyes = null;
    yield return 0.2f;
  }

  // ================= going down =================
  public IEnumerator GoDown(string h, bool hurry, double wait, bool talk) {
    announced = false;
    Hush();
    if (surf == "held") LetGo();
    double t0 = Now;
    P.Reset();
    while (Now - t0 < wait) {
      if (OnSurf) {
        P.turn = 14;
        LookAt(K.X0, mon.ground, false);
      }
      yield return null;
    }
    if (surf == "inside") yield return ComeOut();
    double t9 = Now;
    while ((surf == "air" || rolling) && Now - t9 < 4) {
      if (Now - t9 > (hurry ? 0.9 : 2.5)) {
        if (ball) {
          ball = false;
          VX *= 0.4f;
        }
        rolling = false;
      }
      yield return null;
    }
    ball = rolling = tumble = false;
    roll = float.NaN;
    if (talk) {
      P.turn = 0;
      P.eyes = "happy";
      SayV(hurry ? "bye.called" : "bye.self", 1);
      yield return Wave(hurry ? 0.75 : who == 1 ? 1.4 : 1.0);
      P.eyes = null;
    }
    if (surf == "win") {
      if (!hurry) yield return GetDown();
      if (surf == "win") {
        int d = K.X0 > X ? 1 : -1;
        dir = d;
        P.hip = 1.5f;
        P.q = -0.15f;
        yield return 0.15f;
        P.hip = 3;
        P.q = 0;
        P.a0 = P.a1 = 2;
        if (surf == "win") {
          IntPtr was = winH;
          Leap(d * Math.Min(330 * s, Math.Abs(K.X0 - X) * 0.9f), -200 * s);
          skipH = was;
          skipAt = Now + 9;
        }
        while (surf == "air") yield return null;
        if (surf == "win") {
          winH = IntPtr.Zero;
          skipH = IntPtr.Zero;
          Fall(null);
          while (surf == "air") yield return null;
        }
        P.a0 = P.a1 = 0;
        tumble = false;
      }
    }
    t9 = Now;
    while (surf == "air" && Now - t9 < 4) yield return null;
    if (surf != "ground") {
      surf = "ground";
      Y = mon.ground;
      scripted = false;
    }
    if (mon != K.H) yield return ToMain(hurry);
    to = K.Place(this, h);
    float gx = Cl(DX - DV * Lead(h), mon.Min, mon.Max);
    yield return BarGone(gx);
    float far = Math.Abs(X - gx);
    if (hurry) yield return Rush(gx, 2.4f);
    else yield return Go(gx, far > 500 * s ? "trot" : "walk");
    if (Bx.bar.open) {
      yield return BarGone(gx);
      if (surf == "ground" && Math.Abs(X - gx) > 3) yield return Go(gx, "trot");
    }
    if (surf != "ground") {
      surf = "ground";
      Y = mon.ground;
    }
    if (Math.Abs(X - gx) > 3) X = gx;
    VX = 0;
    goalX = float.NaN;
    P.Reset();
    yield return Shrink(hurry);
    if (surf != "ground") {
      surf = "ground";
      Y = mon.ground;
    }
    Buddy o = K.Other(this);
    if (o.surf == "ground" && o.mon == mon && !o.Is("leave") && Math.Abs(o.X - X) < 14 * u)
      o.VX = (o.X >= X ? 1 : -1) * 90 * s;
    IEnumerator rd = RideDown(h, hurry);
    if (rd != null) yield return rd;
    else
      switch (h) {
        case "umbrella":
          yield return DownUmbrella();
          break;
        case "rope":
          yield return DownRope(hurry);
          break;
        case "fall":
          yield return DownFall(hurry);
          break;
        default:
          yield return DownDive(hurry);
          break;
      }
    surf = "none";
    scripted = tumble = false;
    rope.on = false;
    HushNow();
    P.Reset();
    rot.Snap(0);
    if (!K.leaving) K.WentHome(this);
  }
  // runs there in at most that many seconds, however far it is
  IEnumerator Rush(float x, float sec) {
    x = Cl(x, mon.Min, mon.Max);
    float far = Math.Abs(x - X);
    if (far < 3) yield break;
    Walkish();
    dir = x > X ? 1 : -1;
    if (far > 120 * s) {
      P.q = -0.13f;
      P.lean = -5;
      P.hip = 2.2f;
      yield return 0.13f;
      P.q = 0;
      P.lean = 0;
      P.hip = 3;
    }
    SetGait(far > 260 * s ? "dash" : far > 90 * s ? "run" : "trot");
    goalV = Math.Max(goalV, far / sec * 1.12f);
    goalA = Math.Max(goalA, goalV * 6);
    goalX = x;
    double t0 = Now;
    while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < sec + 0.6) {
      if (Chance(0.12)) K.Puff(X - dir * 6 * u, Y, -dir, s);
      yield return null;
    }
    goalX = float.NaN;
    if (surf == "ground") {
      X = x;
      VX = 0;
      accLean = -7 * dir;
    }
  }
  // called back while still climbing over the edge
  public IEnumerator DropBack() {
    float y0 = Y;
    double t0 = Now, len = 0.1;
    while (len < 0.6 && y0 + 260 * u * (0.15 + len) * (0.15 + len) < K.bezelY + 27 * u) len += 0.04;
    K.Announce(this, t0 + 0.15, "fall", X, 0, 0, global::Edge.Line(delegate(double e) {
      return new float[] { (K.bezelY - y0) / PU - 780 * (float)((0.15 + e) * (0.15 + e)), 0, 0, 100 };
    }, len));
    surf = "wall";
    scripted = true;
    tumble = false;
    P.eyes = "big";
    while (Now - t0 < 0.15 + len) {
      float e = (float)(Now - t0);
      Y = y0 + 260 * u * e * e;
      P.a0 = P.a1 = 2.3f;
      yield return null;
    }
    surf = "none";
    scripted = false;
    Hush();
    P.Reset();
  }
  IEnumerator DownDive(bool hurry) {
    dir = to == null ? -1 : to.dir;
    P.turn = 30;
    P.ly = 1;
    P.lx = -0.3f;
    P.lean = 6;
    double go = Now + (hurry ? 0.8 : 1.7), T = DIVE0;
    float vx = DV, xa = X;
    K.Announce(this, go + T, "dive", X + vx * (float)T, vx, 0, global::Edge.Line(delegate(double e) {
      float z = (float)(T + e);
      return new float[] { 3 * (166 * z - 277 * z * z), vx / PU * (float)e, 180, 100 };
    }, 0.16));
    yield return 0.3f;
    if (Chance(0.6)) SayV("down.dive");
    while (Now < go - 0.24) yield return null;
    P.hip = 1.3f;
    P.q = -0.18f;
    P.eyes = "closed";
    P.lean = 0;
    P.a0 = P.a1 = -0.8f;
    while (Now < go) yield return null;
    K.Dust(X, Y, 4, s);
    scripted = true;
    surf = "air";
    loose = 1;
    tumble = true;
    av = 0;
    P.hip = 3;
    P.q = 0.08f;
    P.eyes = "big";
    P.a0 = P.a1 = 2.4f;
    q.v += 6;
    rot.x = 0;
    while (true) {
      float e = (float)(Now - go), k = 166 * u * e - 277 * u * e * e;
      X = to == null ? Lerp(xa, K.X0, Math.Min(1, e / 0.5f)) : xa + vx * e;
      Y = mon.ground + (K.bezelY - mon.ground) * Math.Min(1, e / 0.4f) - k;
      rot.x = dir * 180 * Ease((e - 0.18f) / 0.36f);
      av = 0;
      if (k < -27 * u) break;
      yield return null;
    }
  }
  IEnumerator DownUmbrella() {
    // the umbrella goes last
    P.turn = 24;
    P.h1 = "umbrella";
    P.a1 = 2.4f;
    yield return For(0.25, delegate(float k) { P.amt = k; });
    P.amt = 1;
    q.v += 2;
    if (Chance(0.4)) SayV("down.umbrella");
    yield return 0.3f;
    P.hip = 1.4f;
    P.q = -0.15f;
    yield return 0.2f;
    P.hip = 3;
    P.q = 0;
    q.v += 5;
    K.Dust(X, Y, 3, s);
    surf = "wall";
    winH = IntPtr.Zero;
    scripted = true;
    double t0 = Now, tc = 0.3;
    float x0 = X, g0 = mon.ground;
    P.ly = 1;
    P.eyes = "happy";
    while (tc < 5 && g0 + Drift(tc) < K.bezelY) tc += 0.005;
    double all = tc;
    while (all < 8 && g0 + Drift(all) < K.bezelY + 62 * u) all += 0.04;
    K.Announce(this, t0 + tc, "umbrella", x0 + Sway(tc), 0, 0, global::Edge.Line(delegate(double e) {
      return new float[] { (K.bezelY - g0 - Drift(tc + e)) / PU, (Sway(tc + e) - Sway(tc)) / PU, -9 +
          7 * Sin2((tc + e) * 2.6), 100 };
    }, all - tc));
    while (Now - t0 < all) {
      double e = Now - t0;
      Y = g0 + Drift(e);
      X = x0 + Sway(e);
      P.a1 = 2.4f;
      P.a0 = 0.8f + 0.5f * Sin2(Now * 9);
      P.lean = -9 + 7 * Sin2(e * 2.6);
      P.splay = 0.4f;
      yield return null;
    }
  }
  // a hop, and then slower and slower down under the umbrella: how far below the place he left (pixels), and how far beside it
  float Drift(double e) {
    const double t1 = 215.0 / 900;
    if (e < t1) return s * (float)(-215 * e + 450 * e * e);
    double q = e - t1;
    return s * (float)(-215 * t1 / 2 + 92 * (q - (1 - Math.Exp(-5 * q)) / 5));
  }
  float Sway(double e) { return 2.2f * u * Sin2(e * 2.6); }
  // hooks a rope over the edge, turns round and climbs down backwards, pull by pull and without a stop: his feet are
  // still below while his eyes still look over the edge
  IEnumerator DownRope(bool hurry) {
    float x0 = X, g0 = mon.ground;
    dir = 1;
    P.turn = 40;
    P.hip = 1.7f;
    P.lean = 9;
    P.a1 = 0.5f;
    P.f1 = 3;
    const double PER = 0.2;
    const float LN = 34;
    double go = Now + 1.05, len = PER * 3;
    K.Announce(this, go, "rope", x0, 0, 0, global::Edge.Line(delegate(double e) {
      return new float[] { (K.bezelY - g0) / PU - Pulls(e, PER, LN), 0, 0, 100 };
    }, len));
    yield return 0.25f;
    Toy h = K.AddToy("art:hook", x0 + (to == null ? 12 : 8.2f) * u, g0);
    h.life = 14;
    h.shake = 0.5f;
    K.Dust(h.x, h.y, 2, s);
    yield return 0.2f;
    P.f1 = 1.5f;
    P.lean = -6;
    yield return 0.2f;
    P.f1 = 3;
    P.lean = 6;
    h.shake = 0.3f;
    yield return 0.18f;
    P.hip = 3;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    if (!hurry && Chance(0.6)) SayV("down.rope");
    try {
      P.turn = 16;
      while (Now < go) yield return null;
      surf = "wall";
      winH = IntPtr.Zero;
      scripted = true;
      P.on0 = P.on1 = true;
      P.w0 = PF(x0 - 8 * u, g0 + 0.3f * u);
      P.w1 = PF(x0 + 8 * u, g0 + 0.3f * u);
      bool wink = Chance(0.5);
      while (Now - go < len) {
        double e = Now - go;
        float d = Pulls(e, PER, LN) * PU, k = (float)(e / PER - Math.Floor(e / PER));
        Y = g0 + d;
        P.lean = ((int)(e / PER) % 2 == 0 ? 6 : -6) * Sin2(k * Math.PI);
        P.ly = 0;
        P.lx = e < PER ? -1 : 0;
        P.eyes = e < PER ? "big" : wink ? "wink" : "happy";
        if (d > 9 * u) {
          P.on0 = P.on1 = false;
          P.a0 = P.a1 = 2.3f;
        }
        yield return null;
      }
      h.shake = 0.5f;
    } finally {
      h.life = (float)(Now - h.t0) + 0.5f;
    }
  }
  static float Pulls(double e, double per, float step) {
    double n = Math.Floor(e / per);
    float k = Ease((float)((e / per - n) / 0.75));
    return step * ((float)n + k);
  }
  // waves goodbye walking backwards, and then there is no more screen
  IEnumerator DownFall(bool hurry) {
    dir = to != null ? -to.dir : Chance(0.5) ? 1 : -1;
    P.turn = 8;
    P.eyes = "happy";
    double t0 = Now;
    if (!hurry && Chance(0.5)) SayV("down.fall");
    while (Now - t0 < (hurry ? 0.4 : 1.1)) {
      P.a1 = 1.9f + 0.6f * Sin2(Now * 15);
      P.lean = 3 * Sin2(Now * 7);
      yield return null;
    }
    P.a1 = 0;
    const float LEN = 0.36f;
    double go = Now + 0.62;
    int dr = dir;
    K.Announce(this, go + FALL0, "fall", X - dir * 10 * FALL0 * u, -dir * 10 * u, 0,
        global::Edge.Line(delegate(double e) {
          float z = (float)(FALL0 + e);
          return new float[] { 3 * (34 * z - 150 * z * z), -dr * 30 * (float)e, 660 * z, 100 };
        }, LEN));
    P.eyes = "big";
    K.Bang(this);
    t0 = Now;
    while (Now < go) {
      float e = (float)(Now - t0);
      flail = 1;
      P.lean = -8 - 20 * e + 7 * Sin2(e * 24);
      P.a0 = 1.6f + 1.2f * Sin2(e * 26);
      P.a1 = 1.6f - 1.2f * Sin2(e * 26);
      yield return null;
    }
    SayV("down.slip", 1);
    scripted = true;
    surf = "air";
    tumble = true;
    av = 0;
    loose = 1;
    rot.x = 0;
    t0 = go;
    float y0 = mon.ground, xa = X;
    while (Now - t0 < FALL0 + LEN) {
      float e = (float)(Now - t0);
      Y = y0 - 34 * u * e + 150 * u * e * e + (K.bezelY - y0) * Math.Min(1, e / 0.2f);
      X = xa - dir * 10 * u * e;
      rot.x = -dir * 660 * e;
      av = 0;
      flail = 1;
      if (e > FALL0 + 0.2f) Hush();
      yield return null;
    }
  }

  // looks over the edge at the one below and answers
  public IEnumerator LookDown(string what) {
    yield return Go(Room(K.X0 + Rnd(-40, 40) * s), "trot");
    if (surf != "ground") yield break;
    P.turn = 30;
    P.hip = 1.6f;
    P.lean = 12;
    P.ly = 1;
    yield return 0.6f;
    SayV("did." + what);
    double t0 = Now;
    if (what == "waves") {
      while (Now - t0 < 1.6) {
        P.a1 = 1.7f + 0.6f * Sin2(Now * 14);
        yield return null;
      }
      P.a1 = 0;
      K.Out.Enqueue("wave");
    } else if (what == "dance") {
      while (Now - t0 < 2.6) {
        P.hip = 2.3f + 0.7f * Sin2(Now * 9);
        P.lean = 9 * Sin2(Now * 4.5);
        yield return null;
      }
    } else if (what == "sleep") {
      P.a1 = 1.1f;
      P.f1 = 3;
      yield return 1.2f;
      P.a1 = P.f1 = 0;
    } else yield return 1.2f;
    yield return 0.5f;
    P.hip = 3;
    P.lean = 0;
    P.ly = 0;
    yield return 0.25f;
  }
  // the one who stays waves the other one off
  public IEnumerator SeeOff(Buddy g) {
    double t0 = Now;
    if (surf == "ground") yield return Go(Room(K.X0 + (X > K.X0 ? 1 : -1) * 24 * u), "walk");
    SayV("see.off");
    while (g.Out && Now - t0 < 16) {
      dir = g.X > X ? 1 : -1;
      P.turn = 36;
      P.ly = 0.8f;
      P.a1 = Now % 3 < 1.6 ? 1.8f + 0.6f * Sin2(Now * 14) : 0;
      yield return null;
    }
    P.a1 = 0;
    yield return 0.8f;
    P.lean = 5;
    if (Chance(0.5)) SayV("alone");
    yield return 1.1f;
    P.lean = 0;
    P.ly = 0;
  }
}
