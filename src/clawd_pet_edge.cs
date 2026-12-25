// Clawd the desktop pet: one line through the air. The place below the screen stands under this screen, so when he jumps off there he comes over the
// lower edge right above the spot he left, just as fast to the side, looking the same way, just as big. On his way home he first picks a
// real place over the keys (clear of the one down there), goes there, and tells the place below the screen where and
// how he crosses the edge before he jumps.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

// how he goes over the edge: where, how fast to the side and upwards (deck units a second), which way he looks
class Edge {
  public float x, v, lean, vy;
  public int dir = 1;
  public bool front;
  // The two edges touch: while his head is up here, his feet are still down there. The one who leads says how he
  // crosses as a row of points, d seconds apart, four numbers each:
  // how high his feet are over the edge (deck units, minus = below), how far beside x, how far he leans, how much he
  // is stretched (percent). The other one follows it exactly.
  public float d;
  public float[] ps;
  public float Len { get { return ps == null ? 0 : d * (ps.Length / 4 - 1); } }
  public float At(double e, int j) {
    int n = ps.Length / 4;
    float f = Math.Max(0, Math.Min(n - 1, (float)e / d));
    int i = Math.Min(n - 2, (int)f);
    float k = f - i;
    return ps[i * 4 + j] + (ps[i * 4 + 4 + j] - ps[i * 4 + j]) * k;
  }
  // how fast at its end
  public float Slope(int j) {
    int n = ps.Length;
    return (ps[n - 4 + j] - ps[n - 8 + j]) / d;
  }
  static void ReadLine(Edge e, string t) {
    int c = t.IndexOf(':');
    float ms, v;
    CultureInfo inv = CultureInfo.InvariantCulture;
    if (c < 1 || !float.TryParse(t.Substring(0, c), NumberStyles.Float, inv, out ms) || ms < 10 || ms > 200) return;
    string[] q = t.Substring(c + 1).Split(';', ',');
    if (q.Length < 8 || q.Length > 320 || q.Length % 4 != 0) return;
    float[] a = new float[q.Length];
    for (int i = 0; i < a.Length; i++) {
      if (!float.TryParse(q[i], NumberStyles.Float, inv, out v) || float.IsNaN(v) || Math.Abs(v) > 2000) return;
      a[i] = v;
    }
    e.d = ms / 1000;
    e.ps = a;
  }
  public delegate float[] Course(double e);
  public static string Line(Course f, double len) {
    string l = "40:";
    CultureInfo c = CultureInfo.InvariantCulture;
    int n = Math.Max(1, (int)Math.Ceiling(len / 0.04 - 0.001));
    for (int i = 0; i <= n; i++) {
      float[] q = f(i * 0.04);
      l += (i > 0 ? ";" : "") + q[0].ToString("0.0", c) + "," + q[1].ToString("0.0", c) + "," +
          q[2].ToString("0", c) + "," + q[3].ToString("0", c);
    }
    return l;
  }
  public static Edge Read(string[] a, int i) {
    Edge e = new Edge();
    CultureInfo c = CultureInfo.InvariantCulture;
    NumberStyles n = NumberStyles.Float;
    float d = 1, f = 0;
    if (a.Length < i + 2 || !float.TryParse(a[i], n, c, out e.x) || !float.TryParse(a[i + 1], n, c, out e.v))
      return null;
    if (a.Length > i + 2) float.TryParse(a[i + 2], n, c, out d);
    if (a.Length > i + 3) float.TryParse(a[i + 3], n, c, out e.lean);
    if (a.Length > i + 4) float.TryParse(a[i + 4], n, c, out f);
    if (a.Length > i + 5) float.TryParse(a[i + 5], n, c, out e.vy);
    e.dir = d < 0 ? -1 : 1;
    e.front = f == 1;
    if (float.IsNaN(e.x) || float.IsNaN(e.v) || Math.Abs(e.x) > 400 || Math.Abs(e.v) > 2000) return null;
    e.lean = Math.Max(-40, Math.Min(40, e.lean));
    e.vy = Math.Max(0, Math.Min(3000, e.vy));
    if (a.Length > i + 6) ReadLine(e, a[i + 6]);
    return e;
  }
}

partial class PetBrain {
  // one of his pixels below, in pixels of the screen above them (0 = never lined up)
  public const float PITCH = 193.5f;
  public float deckU;
  // the place below the screen speaks about places; where the other one stands down there; where the last one is going to land
  public bool deckSees;
  public float belowX = float.NaN;
  float landX0 = float.NaN;
  double landX0At = -99;
  public float PerUnit { get { return (deckU > 0 ? deckU : 0.3354f / H.mm) / 3; } }
  public float Over(float x) { return X0 + x * PerUnit; }
  public float Deck(float px) { return (px - X0) / PerUnit; }
  void BelowIs(string[] a) {
    float v;
    deckSees = true;
    belowX = a.Length > 1 && float.TryParse(a[1], NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v
        : float.NaN;
  }
  bool Taken(float x) {
    return !float.IsNaN(belowX) && Math.Abs(belowX - x) < 76 || tNow - landX0At < 7 && Math.Abs(landX0 - x) < 76;
  }

  static float Flight(string h) { return h == "fall" ? 0.719f : h == "carry" ? 0.649f : h == "dive" ? 0.377f : 0; }
  static float Margin(string h) {
    return Array.IndexOf(RIDES, h) >= 0 ? 20 : h == "umbrella" ? 12 : h == "carry" ? 24 : h == "rope" ? 30 : 38;
  }
  // a place to come down: on one of the three keys, not on the other one's head, going on the way he comes from
  public Edge Place(Buddy b, string h) {
    if (!deckSees || b.mon != H) return null;
    float m = Margin(h), fl = Flight(h), best = 0, bd = -1;
    bool side = fl > 0;
    float v = !side ? 0 : h == "fall" ? 30 : Rnd(26, 58);
    for (int i = 0; i < 24; i++) {
      double r = rnd.NextDouble() * 4.8;
      int k = r < 2 ? 0 : r < 3.4 ? -1 : 1;
      float d = v * fl, lo = -m, hi = m - d, x = k * PITCH + Rnd(Math.Min(lo, hi), Math.Max(lo, hi)) + d;
      if (!Taken(x)) {
        best = x;
        bd = 1e9f;
        break;
      }
      float q = Math.Min(float.IsNaN(belowX) ? 999 : Math.Abs(belowX - x), Math.Abs(landX0 - x));
      if (q > bd) {
        bd = q;
        best = x;
      }
    }
    float mid = (float)Math.Round(best / PITCH) * PITCH;
    Edge e = new Edge();
    bool right = Over(best) >= b.X;
    if (side && !right) {
      best = 2 * mid - best;
      if (Taken(best)) {
        best = 2 * mid - best;
        right = true;
      }
    }
    e.v = right ? v : -v;
    e.x = best - e.v * fl;
    e.dir = right ? 1 : -1;
    return e;
  }

  // tells the place below the screen when somebody goes over the edge, and where: at = his feet are on the edge; line
  // = how he goes on from there. Pixels of this screen, NaN = nobody sees him go
  public void Announce(Buddy b, double at, string h, float px, float vx, float lean) {
    Announce(b, at, h, px, vx, lean, null);
  }
  public void Announce(Buddy b, double at, string h, float px, float vx, float lean, string line) {
    CultureInfo c = CultureInfo.InvariantCulture;
    string ms = ((long)((at + lag) * 1000)).ToString(c);
    b.announced = true;
    b.goneAt = at;
    lastDownAt = Math.Max(lastDownAt, at);
    string l = "down " + b.who + " " + ms + " " + h;
    if (deckSees && !float.IsNaN(px)) {
      float x = Deck(px), v = vx / PerUnit;
      l += " " + x.ToString("0.0", c) + " " + v.ToString("0.0", c) + " " + b.dir + " " + lean.ToString("0", c) +
          (line == null ? "" : " " + line);
      landX0 = x + v * Flight(h);
      landX0At = tNow;
      b.gone = new Edge();
      b.gone.x = x;
      b.gone.v = v;
    }
    Log("down " + b.who + " " + (at - tNow).ToString("0.00", c) + " " + h +
        (deckSees && !float.IsNaN(px) ? " " + Deck(px).ToString("0", c) : ""));
    if (v2) Out.Enqueue(l);
    else if (b.who == 1) {
      if (!etaSent) {
        etaSent = true;
        Out.Enqueue("eta " + ((long)((at + lag) * 1000) - 600).ToString(c));
      }
    } else Out.Enqueue("back " + ms);
  }
}

partial class Buddy {
  // how he left the place below the screen; where he wants to go down again; what the place below the screen was told
  public int tint = -1;
  public Edge from, to, gone;
  public double goneAt = -99;
  // the spot of the edge he comes over, and how fast to the side
  public float InX {
    get {
      float w = 8 * mon.u;
      return from == null ? K.X0 : Cl(K.Over(from.x), mon.scr.Left + w, mon.scr.Right - w);
    }
  }
  float InV { get { return from == null ? 0 : from.v * K.PerUnit; } }
  // the spot of the edge he leaves over
  float DX { get { return to == null ? K.X0 : Cl(K.Over(to.x), mon.Min, mon.Max); } }
  float DV { get { return to == null ? 0 : to.v * K.PerUnit; } }
  // from his jump until he is over the edge
  static float Lead(string h) { return h == "dive" ? DIVE0 : h == "fall" ? FALL0 : 0; }
  public const float DIVE0 = 0.5993f, FALL0 = 0.2267f, CARRY0 = 0.4f;
  float PU { get { return K.PerUnit; } }
  // on his way up: exactly where the place below the screen has him, until the end of the line it gave him. True = he is still on it
  bool OnLine(double T) {
    if (from == null || from.ps == null) return false;
    double e = Now - T;
    if (e >= from.Len) return false;
    LineAt(Math.Max(0, e));
    return true;
  }
  void LineAt(double e) {
    Y = K.bezelY - from.At(e, 0) * PU;
    X = Cl(K.Over(from.x + from.At(e, 1)), mon.scr.Left + 8 * u, mon.scr.Right - 8 * u);
    P.lean = from.At(e, 2);
    P.q = from.At(e, 3) / 100 - 1;
    q.Snap(P.q);
  }
  // and from there he goes on by himself: just as fast, leaning the same way. The time it ended
  double LineEnd(double T) {
    if (from == null || from.ps == null) return T;
    LineAt(from.Len);
    from.vy = Math.Max(0, from.Slope(0));
    from.v = from.Slope(1);
    from.lean = from.At(from.Len, 2);
    P.q = 0;
    return T + from.Len;
  }
  // pulls or rungs of `per` seconds, the last one ending with the line: which one, and how far along it is
  int Pull(double T, double per, out float k) {
    double r = Math.Max(0, (from.Len - (Now - T)) / per);
    int n = (int)Math.Ceiling(r);
    k = 1 - (float)(r - Math.Floor(r));
    if (k >= 1) k = 0;
    return n;
  }
  // comes down on something that flies: straight from there
  void Lands(double at, string h) { K.Announce(this, at, h, to == null ? float.NaN : DX, 0, 0); }
  // what is left of the speed he came with runs out softly
  float Coast(double t0) { return InV * 0.5f * (1 - (float)Math.Exp(-2 * (Now - t0))); }
  float LeanIn(float own, double t0) {
    return from == null ? own : Lerp(from.lean, own, Ease((float)((Now - t0) / 0.4)));
  }
  int Way0 { get { return from != null && Math.Abs(from.v) > 4 ? Math.Sign(from.v) : Chance(0.5) ? 1 : -1; } }
  // from y0 to y1 (upwards), as fast in the beginning as he left the place below the screen, still at the end. k: 0..1 of d seconds
  float Rise(float y0, float y1, double d, float k) {
    if (from == null || from.vy <= 0) return Lerp(y0, y1, 1 - (1 - k) * (1 - k));
    float z = y0 - y1, v = Math.Min((float)(from.vy * K.PerUnit * d), 2.9f * z);
    return y0 - v * k * (1 - k) * (1 - k) - z * k * k * (3 - 2 * k);
  }
}
