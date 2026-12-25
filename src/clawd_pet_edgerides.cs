// Clawd the desktop pet: the rides between the place below and this screen. They are the short trips of
// clawd_pet_travel2.cs with another beginning or another end:
// - up: he is on it already. As long as the line lasts that the place below the screen gave him (Edge.ps) he is
// exactly where the place below the screen draws the other half of
//   him, then the thing flies on by itself, just as fast, and lands beside that spot like after any other trip.
// - down: he gets it out here, goes up a bit, waves, and sinks past the lower edge right over his place on the keys.
// The place below the screen is told
//   beforehand when his feet cross the edge and how he goes on from there. When the owner calls them they never do it, it would take too long.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // 1 = comes up over the edge, 2 = goes down over it; when; how fast he is at the end of the line; how he moves before he sinks
  int edgeTrip;
  double riseAt;
  float riseV, evx, evy;
  // what the place below the screen calls them, in the order of PetBrain.TRIPS
  static readonly string[] ONDECK = { "heli", "hotair", "hero", "jetpack", "glide", "carpet", "bubble", "pigeon",
      "hopper", "mole" };
  public static string DeckRide(string h) {
    int i = Array.IndexOf(PetBrain.TRIPS, h);
    return i < 0 ? h : ONDECK[i];
  }
  // on the way up or home it stays as it is
  void Prio(int p) { if (act != null && edgeTrip == 0) act.prio = p; }
  IEnumerator Trip(string h, Goal sp) {
    switch (h) {
      case "heli":
        return T_Heli(sp, float.NaN);
      case "hotair":
        return T_HotAir(sp);
      case "hero":
        return T_Hero(sp, float.NaN);
      case "jetpack":
        return T_Jet(sp, float.NaN);
      case "glide":
        return T_Dart(sp, float.NaN);
      case "carpet":
        return T_Carpet(sp, float.NaN);
      case "bubble":
        return T_Soap(sp);
      case "pigeon":
        return T_Pigeon(sp, float.NaN);
      case "hopper":
        return T_Hopper(sp);
    }
    return null;
  }
  public IEnumerator RideUpBy(string h, double T, float x0) {
    return Array.IndexOf(ONDECK, h) < 0 || h == "mole" ? null : RideOnUp(h, T, x0);
  }
  public IEnumerator RideDownBy(string h, bool hurry) {
    return Array.IndexOf(ONDECK, h) < 0 ? null : RideHome(h, hurry);
  }
  void EdgeOver() {
    edgeTrip = 0;
    ride = null;
    rideName = null;
    P.eyes = null;
    P.mouth = null;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.lean = P.tuck = P.lx = P.ly = P.bx = 0;
  }

  // ================= up =================
  IEnumerator RideOnUp(string h, double T, float x0) {
    string own = PetBrain.TRIPS[Array.IndexOf(ONDECK, h)];
    Below(x0);
    edgeTrip = 1;
    riseAt = T;
    rideName = own;
    lostSaid = false;
    K.RideBegins(this, own, "deck", "ground");
    try {
      Goal sp = null;
      double lo = h == "glide" ? 260 : h == "hero" ? 120 : 70, hi = h == "glide" ? 380 : h == "hero" ? 190 : 140;
      for (int i = 0; i < 12; i++) {
        int d = i > 5 ? Way0 : Chance(0.5) ? 1 : -1;
        if (x0 + d * hi * s > mon.Max - 26 * u) d = -1;
        else if (x0 - hi * s < mon.Min + 26 * u) d = 1;
        sp = new Goal(K, mon, Cl(x0 + d * Rnd(lo, hi) * s, mon.Min + 26 * u, mon.Max - 26 * u));
        if (!Taken(sp, sp.x) && !Taken(sp, sp.x + 17 * u) && !Taken(sp, sp.x - 17 * u)) break;
      }
      yield return Trip(h, sp);
    } finally {
      EdgeOver();
      K.RideOver(this);
      if (surf == "wall" && scripted) {
        surf = "air";
        scripted = false;
        airSince = Now;
        fallFrom = Y;
      }
    }
    while (surf == "air") yield return null;
  }
  // his feet are at X, Y: the thing goes under him, however it is made. He leans as the line says, not as the thing does
  void Follow(Action<float, float> put) {
    float x = X, y = Y, l = P.lean;
    int d = dir;
    put(x, y);
    put(x + (x - X), y + (y - Y));
    X = x;
    Y = y;
    dir = d;
    P.lean = l;
    TurnTo(l * d);
  }
  IEnumerator RiseOn(Action<float, float> put) {
    double T = riseAt;
    float x0 = X;
    P.eyes = "happy";
    if (from != null && from.ps != null) {
      while (OnLine(T)) {
        Follow(put);
        P.turn = 18;
        P.a1 = 1.9f + 0.6f * Sin2(Now * 14);
        yield return null;
        if (surf != "wall") yield break;
      }
      double t1 = LineEnd(T);
      riseV = Math.Max(40, from.vy) * PU;
      Y -= riseV * Cl((float)(Now - t1), 0, 0.1f);
      Follow(put);
    }   // a deck that does not say how: straight up out of the edge
    else {
      riseV = 270 * s;
      while (true) {
        Y = K.bezelY + 40 * u - riseV * (float)Math.Max(0, Now - T);
        X = x0;
        P.lean = 0;
        Follow(put);
        if (Y < K.bezelY - 6 * u) break;
        yield return null;
        if (surf != "wall") yield break;
      }
    }
    P.a1 = 0;
    P.eyes = null;
  }

  // ================= down =================
  IEnumerator RideHome(string h, bool hurry) {
    string own = PetBrain.TRIPS[Array.IndexOf(ONDECK, h)];
    edgeTrip = 2;
    lostSaid = false;
    rideName = own;
    K.RideBegins(this, own, "ground", "deck");
    try {
      if (h == "mole") yield return DnMole(hurry);
      else yield return Trip(h, new Goal(K, mon, DX));
    } finally {
      EdgeOver();
      K.RideOver(this);
    }
    // it did not work out: he jumps
    if (!announced) {
      surf = "ground";
      Y = mon.ground;
      scripted = false;
      yield return DownDive(true);
    }
  }
  // before he sinks: up over the place, a wave
  IEnumerator Above(Func<V> pos, Action<float, float, float> step, float high, float top, double max) {
    double t0 = Now;
    float gy = mon.ground - high * u;
    if (Chance(0.6)) SayV("down.ride");
    while (Now - t0 < max) {
      V p = pos();
      if (Now - t0 > 0.7 && Math.Abs(DX - p.x) < 5 * u && p.y < gy + 6 * u) break;
      float ax = X, ay = Y, dt = Math.Max(0.004f, K.dtNow);
      step(DX, gy, top);
      evx = Cl((X - ax) / dt, -300 * s, 300 * s);
      evy = Cl((Y - ay) / dt, -200 * s, 200 * s);
      P.eyes = "happy";
      P.a1 = 1.9f + 0.6f * Sin2(Now * 14);
      yield return null;
      if (surf != "wall") yield break;
    }
  }
  // how fast each of them sinks (deck units a second), and how much of it is above his feet (the balloon is three times as tall)
  static float Sinks(string h) {
    switch (h) {
      case "heli":
        return 260;
      case "hotair":
        return 170;
      case "hero":
        return 700;
      case "jet":
        return 420;
      case "dart":
        return 480;
      case "carpet":
        return 280;
      case "soap":
        return 165;
      case "pigeon":
        return 330;
      default:
        return 300;
    }
  }
  static float TopOver(string h) { return h == "hotair" ? 224 : 112; }
  // past the edge, softly up to its speed, until nothing of it is to be seen any more. n0, n1: how it holds its nose
  IEnumerator Over(Action<float, float> put, float n0, float n1) {
    if (surf != "wall") yield break;
    float v1 = Sinks(rideName) * PU, v0 = Math.Min(evy, v1), y0 = Y, x0 = X, tau = 0.35f, low = K.bezelY +
        TopOver(rideName) * PU, lean = n1 * 0.6f, l0 = P.lean, gx = DX, vx = evx;
    double tc;
    Func<double, float> fall = delegate(double e) {
      return y0 + v1 * (float)e - (v1 - v0) * tau * (1 - (float)Math.Exp(-e / tau));
    };
    while (true) {
      tc = 0;
      while (fall(tc) < K.bezelY) tc += 0.004;
      if (tc >= 0.7 || tau > 3) break;
      tau += 0.08f;
    }
    double all = tc;
    while (fall(all) < low) all += 0.01;
    all += 0.04;
    float tx = (float)tc * 0.85f;
    Vehicle r = ride;
    double t0 = Now;
    int d = dir;
    bool hush = false;
    K.Announce(this, t0 + tc, DeckRide(rideName), gx, 0, 0, global::Edge.Line(delegate(double e) {
      return new float[] { (K.bezelY - fall(tc + e)) / PU, 0, lean, 100 };
    }, all - tc));
    while (Now - t0 < all) {
      double e = Now - t0;
      if (!hush && e > tc - 0.25) {
        hush = true;
        Hush();
      }
      float k = Cl((float)e / tx, 0, 1);
      Y = fall(e);
      X = x0 + vx * tx * k * (1 - k) * (1 - k) + (gx - x0) * k * k * (3 - 2 * k);
      P.lean = Lerp(l0, lean, Ease(k));
      if (n0 != n1) r.tilt = Lerp(n0, n1, Ease(k)) * d;
      else r.tilt *= 0.9f;
      dir = d;
      Follow(put);
      P.eyes = "happy";
      P.ly = 0.4f;
      if (rideName != "hero") P.a1 = 1.9f + 0.6f * Sin2(Now * 14);
      yield return null;
      if (surf != "wall") yield break;
    }
    r.End();
  }
  // the hopper: one to get over the spot, and the next one goes past the floor
  IEnumerator HopperOver(Hopper h, Action<float, float> put) {
    if (Chance(0.6)) SayV("down.ride");
    float gx = DX;
    yield return Bounce(h, delegate { return new V(gx, mon.ground); }, 16 * u);
    if (surf != "wall") yield break;
    float y0 = Y, g = 950 * s, v = (float)Math.Sqrt(2 * g * 34 * u), low = K.bezelY + TopOver("hopper") * PU;
    Func<double, float> fall = delegate(double e) { return y0 - v * (float)e + g / 2 * (float)(e * e); };
    double tc = v / g;
    while (fall(tc) < K.bezelY) tc += 0.004;
    double all = tc;
    while (fall(all) < low) all += 0.004;
    all += 0.04;
    int d = dir;
    double go = Now + 0.12;
    K.Announce(this, go + tc, "hopper", gx, 0, 0, global::Edge.Line(delegate(double e) {
      return new float[] { (K.bezelY - fall(tc + e)) / PU, 0, 0, 100 };
    }, all - tc));
    h.sqV -= 11;
    q.v -= 4;
    while (Now < go) {
      OnHopper(h, 0);
      yield return null;
      if (surf != "wall") yield break;
    }
    h.sqV += 13;
    h.landY = float.NaN;
    K.Dust(h.x, h.y, 4, s);
    bool hush = false;
    float off = Y - y0, xo = X;
    while (Now - go < all) {
      double e = Now - go;
      if (!hush && e > tc - 0.25) {
        hush = true;
        Hush();
      }
      float k = (float)Math.Exp(-e * 14);
      Y = fall(e) + off * k;
      X = gx + (xo - gx) * k;
      P.lean = 0;
      h.tilt = 0;
      dir = d;
      Follow(put);
      P.on1 = false;
      P.a1 = 1.9f + 0.6f * Sin2(Now * 14);
      P.eyes = "happy";
      yield return null;
      if (surf != "wall") yield break;
    }
    h.End();
  }
}
