// Clawd the desktop pet: two sizes. He comes over the edge of the screen just as big as he is below
// (settings.json: sizeMm), lands, and then grows in one lively move to the size he has up here (bigMm). Before he goes home he
// makes himself small again. The size rides on a spring, so it can be cut off at any moment (caught, thrown, a game) and still
// finishes by itself: feet stay planted, in the air his middle stays where it is.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  public bool grown;
  readonly Spring sz = new Spring(1);
  float mu, szTo = float.NaN, szHz = 2.6f, szZ = 0.3f;
  public double grewAt = -99;
  // 6.6 (as big as below) means just as big as the owner has lined him up there, to the pixel; any other number is that many millimetres
  public float Small {
    get {
      float w = K.C.sizeMm / Math.Max(1, K.C.bigMm);
      if (K.deckU > 0 && w < 0.93f && Math.Abs(K.C.sizeMm - 6.6f) < 0.01f) w = K.deckU / K.H.u;
      return Cl(w, 0.2f, 1);
    }
  }
  public bool TwoSizes { get { return Small < 0.93f; } }
  public bool SizeStill { get { return sz.v == 0 && float.IsNaN(szTo); } }
  public bool arrived;
  // 1 = big
  public float Size { get { return sz.x; } }
  // the size he is going to have: for things made for him
  public float GoalU { get { return mon.u * (grown ? 1 : Small); } }
  public int GoalE { get { return EOf(GoalU); } }
  int EOf(float v) { return Math.Max(1, Math.Min(mon.e, (int)Math.Round(v / 1.34f))); }
  public void SizeNow(bool big) {
    grown = big;
    szTo = float.NaN;
    sz.Snap(big ? 1 : Small);
    mu = mon.u;
    SetU(mu * sz.x);
  }
  void SizeStep(float dt) {
    // another monitor: other pixels, same millimetres
    if (mu != mon.u) mu = Math.Abs(mu - mon.u) < 0.004f ? mon.u : mu + (mon.u - mu) * Math.Min(1, dt * 14);
    float goal = !float.IsNaN(szTo) ? szTo : grown ? 1 : Small;
    if (sz.x != goal || sz.v != 0) {
      sz.To(goal, szHz, szZ, dt);
      if (Math.Abs(sz.x - goal) < 0.002f && Math.Abs(sz.v) < 0.04f) sz.Snap(goal);
      sz.x = Cl(sz.x, Small * 0.8f, 1.3f);
    }
    float n = mu * sz.x;
    if (n != u) SetU(n);
  }
  // everything that hangs on the body goes with it
  void SetU(float n) {
    if (n <= 0 || n == u) return;
    float r = u > 0 ? n / u : 1, y0 = Y;
    bool loose1 = surf == "air" || surf == "held";
    if (loose1) Y += 7.5f * (n - u);
    float fy = OnSurf ? Y : 0;
    V p0 = new V(X, loose1 ? y0 - 7.5f * u : y0), p1 = new V(X, loose1 ? Y - 7.5f * n : Y);
    hipPt = p1 + (hipPt - p0) * r;
    hipPrev = p1 + (hipPrev - p0) * r;
    for (int i = 0; i < 4; i++) {
      footW[i] = X + (footW[i] - X) * r;
      stepX[i] = X + (stepX[i] - X) * r;
    }
    u = n;
    s = u / 3f;
  }

  // ================= growing =================
  static readonly string[] GROWS = { "spring", "puffs", "stretch", "flicker", "shake" };
  public string growAs;
  string lastGrow;
  public IEnumerator Grow() {
    if (grown) yield break;
    if (!TwoSizes) {
      grown = true;
      yield break;
    }
    if (!OnSurf) yield break;
    goalX = float.NaN;
    string h = growAs;
    if (h == null) {
      bool first = K.LifeOn && Li.Get("grew") < 1;
      do
        h = first ? "spring" : who == 1 ? Pick("spring", "spring", "shake", "stretch", "flicker")
            : Pick("puffs", "puffs", "stretch", "flicker", "spring"); while (h == lastGrow && !first);
      lastGrow = h;
    }
    Bump("grew");
    Log("grow " + h);
    P.Reset();
    P.turn = 0;
    P.hz = 6;
    yield return 0.1f;
    switch (h) {
      case "puffs":
        yield return GrowPuffs();
        break;
      case "stretch":
        yield return GrowStretch();
        break;
      case "flicker":
        yield return GrowFlicker();
        break;
      case "shake":
        yield return GrowShake();
        break;
      default:
        yield return GrowSpring();
        break;
    }
    // pleased: a look down at itself, left and right
    P.hz = 5;
    P.q = 0;
    P.hip = 3;
    P.lean = 0;
    P.bx = 0;
    P.puff = false;
    P.eyes = "tall";
    P.a0 = P.a1 = 0.7f;
    P.ly = 0.9f;
    P.lx = 0.8f;
    yield return 0.2f;
    P.lx = -0.8f;
    yield return 0.2f;
    P.eyes = "happy";
    P.blush = true;
    P.lx = P.ly = 0;
    if (Chance(0.3)) SayV("grow");
    if (Chance(0.5)) {
      Hop(9);
      while (surf == "air") yield return null;
    }
    yield return 0.35f;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    P.blush = false;
  }
  void Release(float hz, float z, float kick) {
    grown = true;
    grewAt = Now;
    szTo = float.NaN;
    szHz = hz;
    szZ = z;
    sz.v += kick;
  }
  void GrowDust(int n) {
    float k = GoalU / 3;
    for (int i = 0; i < n; i++) {
      float d = i % 2 == 0 ? 1 : -1;
      PFx f = K.Fx("dust", X + d * Rnd(5, 12) * k, Y - 1);
      f.px = GoalE;
      f.vx = d * Rnd(30, 95) * k;
      f.vy = -Rnd(4, 22) * k;
      f.drag = 4.5f;
      f.life = Rnd(0.35, 0.6);
    }
  }
  // crouch, up, and it springs a little past its size twice
  IEnumerator GrowSpring() {
    P.hip = 1.0f;
    P.q = -0.25f;
    P.a0 = P.a1 = -0.8f;
    P.eyes = "closed";
    yield return 0.27f;
    Release(2.5f, 0.24f, 2.2f);
    q.v += 7;
    P.hip = 3;
    P.q = 0.1f;
    P.a0 = P.a1 = 2.2f;
    P.eyes = "big";
    GrowDust(6);
    yield return 0.2f;
    P.q = 0;
    P.a0 = P.a1 = 1.3f;
    yield return 0.22f;
    GrowDust(4);
    yield return 0.24f;
  }
  // blows itself up in three breaths
  IEnumerator GrowPuffs() {
    grown = true;
    for (int i = 1; i <= 3; i++) {
      szTo = sz.x;
      P.q = -0.09f;
      P.hip = 2.2f;
      P.puff = false;
      P.eyes = "tall";
      P.mouth = "o";
      P.a0 = P.a1 = 0.2f;
      yield return 0.13f;
      P.mouth = null;
      P.puff = true;
      P.eyes = "closed";
      P.hip = 3;
      P.q = 0.07f;
      P.a0 = P.a1 = 0.9f;
      q.v += 3;
      szHz = 4.2f;
      szZ = 0.36f;
      szTo = Lerp(Small, 1, i / 3f);
      if (i == 3) {
        Release(3.4f, 0.24f, 1.2f);
        GrowDust(5);
      }
      yield return i == 3 ? 0.42f : 0.2f;
    }
    P.puff = false;
    P.mouth = "o";
    float d = dir;
    for (int i = 0; i < 3; i++) {
      PFx f = K.Fx("dust", OnBody(5, -3).x, OnBody(5, -3).y);
      f.px = GoalE;
      f.vx = d * Rnd(40, 80) * s;
      f.vy = Rnd(-14, 6) * s;
      f.drag = 3;
      f.life = 0.5f;
    }
    yield return 0.14f;
    P.mouth = null;
  }
  // pulls itself up long and thin, then drops back wide
  IEnumerator GrowStretch() {
    P.hip = 1.6f;
    P.q = -0.14f;
    P.a0 = P.a1 = -0.6f;
    P.eyes = "strain";
    yield return 0.16f;
    grown = true;
    szHz = 3;
    szZ = 0.7f;
    szTo = Lerp(Small, 1, 0.6f);
    P.hip = 3;
    P.q = 0.42f;
    P.a0 = P.a1 = 2.4f;
    P.ly = -1;
    double t0 = Now;
    while (Now - t0 < 0.42) {
      P.bx = 0.25f * Sin2(Now * 70);
      yield return null;
    }
    P.bx = 0;
    Release(3, 0.26f, 1.5f);
    P.q = -0.26f;
    P.hip = 1.3f;
    q.v -= 5;
    P.a0 = P.a1 = 1.0f;
    P.eyes = "closed";
    GrowDust(8);
    yield return 0.2f;
    P.q = 0;
    P.hip = 3;
    q.v += 4;
    yield return 0.26f;
  }
  // the old video game way: small, bigger, small, bigger, big
  IEnumerator GrowFlicker() {
    P.eyes = "big";
    P.a0 = P.a1 = 1.0f;
    P.hip = 3;
    yield return 0.12f;
    grown = true;
    float a = Small, m = (Small + 1) / 2;
    float[] seq = { m, a, m, a, m, 1, m, 1, m, 1 };
    foreach (float z in seq) {
      szTo = z;
      sz.Snap(z);
      yield return 0.066f;
    }
    Release(3, 0.24f, 1.8f);
    q.v += 5;
    P.a0 = P.a1 = 2.1f;
    P.eyes = "star";
    GrowDust(5);
    V c = Centre;
    float k = GoalU / 3;
    for (int i = 0; i < 6; i++) {
      double an = i * 1.047 + 0.5;
      PFx f = K.Fx("spark", c.x + (float)Math.Cos(an) * 26 * k, c.y + (float)Math.Sin(an) * 20 * k);
      f.px = GoalE;
      f.vx = (float)Math.Cos(an) * 60 * k;
      f.vy = (float)Math.Sin(an) * 60 * k;
      f.drag = 3;
      f.life = 0.45f;
    }
    yield return 0.42f;
  }
  // something is coming... it shakes, holds it in, and out it pops
  IEnumerator GrowShake() {
    P.eyes = "strain";
    P.a0 = P.a1 = -0.7f;
    P.hip = 2.2f;
    double t0 = Now;
    grown = true;
    while (Now - t0 < 0.55) {
      float k = (float)((Now - t0) / 0.55);
      P.bx = (0.25f + 0.5f * k) * (Now * 28 % 1 < 0.5 ? 1 : -1);
      bx.Snap(P.bx);
      szHz = 6;
      szZ = 0.8f;
      szTo = Small * (1 + 0.14f * k);
      P.q = -0.05f - 0.16f * k;
      P.hip = 2.2f - 1.1f * k;
      yield return null;
    }
    P.bx = 0;
    Release(2.9f, 0.2f, 4.5f);
    P.q = 0;
    P.hip = 3;
    q.v += 9;
    P.a0 = P.a1 = 2.3f;
    P.eyes = "big";
    GrowDust(8);
    yield return 0.5f;
  }

  // ================= small again, for the way home =================
  public IEnumerator Shrink(bool hurry) {
    if (!grown) yield break;
    if (!TwoSizes || !OnSurf) {
      grown = false;
      yield break;
    }
    goalX = float.NaN;
    P.Reset();
    P.hz = 6;
    P.turn = 10;
    Log("shrink");
    int k = hurry ? 0 : rnd.Next(3);
    if (hurry) {
      P.hip = 1.2f;
      P.q = -0.22f;
      P.eyes = "closed";
      P.a0 = P.a1 = 0.8f;
      Smaller(4.2f, 0.62f);
      yield return 0.2f;
      P.hip = 3;
      P.q = 0;
      q.v += 3;
      yield return 0.12f;
    }
    // presses itself down with both hands
    else if (k == 0) {
      P.a0 = P.a1 = 2.4f;
      P.f0 = P.f1 = 0.4f;
      P.eyes = "strain";
      yield return 0.16f;
      P.hip = 0.9f;
      P.q = -0.3f;
      Smaller(3.4f, 0.5f);
      yield return 0.3f;
      P.hip = 3;
      P.q = 0;
      q.v += 4;
      P.a0 = P.a1 = 0.4f;
      P.eyes = "tall";
      yield return 0.2f;
    }   // lets the air out
    else if (k == 1) {
      P.puff = true;
      P.eyes = "closed";
      P.q = 0.05f;
      yield return 0.18f;
      P.puff = false;
      P.mouth = "o";
      Smaller(2.2f, 0.85f);
      double t0 = Now, z = 0;
      float side = -dir;
      while (Now - t0 < 0.45) {
        P.lean = 7 * Sin2(Now * 31);
        if (Now > z) {
          z = Now + 0.07;
          V m = OnBody(5, -3);
          PFx f = K.Fx("dust", m.x, m.y);
          f.px = 1;
          f.vx = dir * Rnd(60, 120) * s;
          f.vy = Rnd(-20, 10) * s;
          f.drag = 3;
          f.life = 0.4f;
        }
        yield return null;
      }
      P.lean = 0;
      P.mouth = null;
      P.eyes = "tall";
      yield return 0.12f;
    }   // big, small, big, small
    else {
      P.eyes = "big";
      P.a0 = P.a1 = 0.8f;
      float a = Small, m = (Small + 1) / 2;
      grown = false;
      foreach (float z in new float[] { m, 1, m, a, m, a }) {
        szTo = z;
        sz.Snap(z);
        yield return 0.066f;
      }
      Smaller(4, 0.5f);
      q.v -= 4;
      P.eyes = "tall";
      P.a0 = P.a1 = 0;
      yield return 0.18f;
    }
    P.Reset();
  }
  void Smaller(float hz, float z) {
    grown = false;
    szTo = float.NaN;
    szHz = hz;
    szZ = z;
  }
}
