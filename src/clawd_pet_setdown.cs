// Clawd the desktop pet: set down on the lower edge of the player by the owner's own hand.
//   What the owner does counts more than all dice: let go of on the edge, up to two inside it (the hand is above him:
//   with the mouse on the edge his feet are that deep) or up to about one Clawd above it, and not thrown, he is
//   set down there and watches, whether the film runs or stands still. Dropped from higher up he lands on it, anywhere along the whole player.
//   He stays exactly where he was put, from the left end of the player to the right end, on the edge itself, without
//   a couch (clawd_pet_sill.cs). Let go of right over
//   the couch he sits down on it. A real throw is a throw (clawd_pet_ball.cs).
//   The edge is no special case: he falls, lands and sits down there with the
//   same code as on the message box: the ball, Thrown, TakeSeat. Put down a little too deep he pops up over it, like
//   out of the box (EdgePop, BarPop).
//   Aim: on both of them he comes down beside the other one, not in him.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.IO;
using System.Collections;
using System.Drawing;

partial class PetBrain {
  // down towards the edge is not yet a throw
  public static bool Throws(V v, float s) { return v.Len > (v.y > Math.Abs(v.x) * 1.5f ? 1300 : 750) * s; }
  // right over the seat: he comes down on the seat
  bool SetDown(Buddy b, V v) {
    Movie m = Film;
    if (leaving || Hidden || Throws(v, b.s) || !m.CanPut || !m.OverSeat(b.X, b.u) || Deep(b, v) > 34 * b.u
        || EdgeHid(b.X))
      return false;
    m.ByHand();
    Log(b.who + " set down on the player");
    b.Do("setdown", 2, b.SetDownAct());
    return true;
  }
  // how far his feet are under the edge. A hand on its way down opens a touch late
  float Deep(Buddy b, V v) { return b.Y - Film.Top - Math.Max(0, v.y) * 0.05f; }
  // another window lies over it there
  bool EdgeHid(float x) {
    RectangleF r = Film.Zone;
    int z = ZOf(Film.Own);
    return z < wins.Count && Covered(Cl(x, r.Left + 2, r.Right - 2), Film.Edge - 2, z);
  }
  // the owner lets go of him over the edge, or over the message box: straight down, and beside the other one if that
  // one sits right there. top = where his feet will be
  void Aim(Buddy b, ref V w, float top, float to, float pop) {
    float g = 2.5f * b.mon.scr.Height, h = top - Math.Max(b.Y, b.Lowest), up = pop > 0 ? pop : Math.Max(0, -w.y),
        down = pop > 0 ? 0 : Math.Max(0, w.y);
    if (Math.Abs(to - b.X) > 2 * b.u && pop <= 0 && h < 4 * b.u) {
      up = b.popV = (float)Math.Sqrt(2 * g * 5 * b.u);
      down = 0;
    }
    // there a little early, then straight down
    float t = (up - down + (float)Math.Sqrt(Math.Max(1, (up - down) * (up - down) + 2 * g * h))) / g;
    w = new V((to - b.X) / Math.Max(0.05f, 0.8f * t), w.y);
    b.aimed = true;
    b.aimX = to;
  }
  // let go of in front of a browser window, in the air, and no player is known: why (for a scene)
  void NoEdge(Buddy b) {
    if (!C.movies || b.Y > b.mon.ground - 40 * b.u) return;
    PetWin w = null;
    foreach (PetWin p in wins)
      if (!p.soft && p.r.Contains(b.X, b.Y)) {
        w = p;
        break;
      }
    if (w == null || !FilmTitle.Browser(W.Program(w.h))) return;
    string s = W.Local.ToString("d MMM h:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture) +
        "  let go in front of the browser, no player known: " + Film.Why;
    Log("edge: " + s);
  }
  public bool TrySetDown(Buddy b, V v, ref V w) {
    b.aimed = false;
    b.popV = 0;
    ReadWins();
    if (SetDown(b, v)) return true;
    b.handed = true;
    b.gentle = !Throws(v, b.s);
    if (!Film.CanPut) NoEdge(b);
    else {
      ReadWins();
      if (b.gentle) AimEdge(b, v, ref w);
    }
    if (b.gentle && !b.aimed) AimBar(b, ref w);
    return false;
  }
  void AimEdge(Buddy b, V v, ref V w) {
    RectangleF r = Film.Zone;
    float d = Deep(b, v), under = Math.Max(b.Y, b.Lowest) - Film.Top;
    if (leaving || Hidden || b.X < r.Left - 6 * b.u || b.X > r.Right + 6 * b.u || d > 34 * b.u || EdgeHid(b.X))
      return;
    if (under > -1) b.popV = (float)Math.Sqrt(2 * 2.5f * b.mon.scr.Height * (under + 3 * b.u));
    Aim(b, ref w, Film.Top, Film.PlaceAt(b, b.X), b.popV);
  }
  void AimBar(Buddy b, ref V w) {
    RectangleF r;
    Buddy o = Other(b);
    if (!OnBar(o) || o.scripted || !BarSolid(b, out r) || BarHid(b.X) || b.X < r.Left || b.X > r.Right
        || b.Y > r.Top + 1)
      return;
    float x = Beside2(b, b.X, o.X, r.Left + 6 * b.u, r.Right - 6 * b.u);
    if (x != b.X) Aim(b, ref w, r.Top, x, 0);
  }
  // shoulder to shoulder with the one who sits at "at", on his own side of him if there is room. The same distance on both bars
  public static float Beside2(Buddy b, float x, float at, float lo, float hi) {
    float near = SNUG0 * b.u, g = SNUG * b.u;
    if (Math.Abs(at - x) >= near) return x;
    int s = x < at ? -1 : 1;
    float a = at + s * g, z = at - s * g;
    return a >= lo && a <= hi || z < lo || z > hi ? Cl(a, lo, hi) : z;
  }
  // how far apart they sit on an edge, and what is too close
  public const float SNUG = 17, SNUG0 = 16;
  // where they sit shoulder to shoulder with their legs over it
  public static bool Sill(IntPtr h) { return BarEye.IsBar(h) || h == Movie.LEDGE; }
}

partial class Buddy {
  // in the air because the owner let go of him; aimed: he comes down on a certain place; popV: so fast up first
  public bool handed, gentle, aimed;
  public float popV, aimX;
  // he hangs askew: one corner of him is lower than his feet
  public float Lowest { get { return Mid.y + Ext(new V(0, 1)); } }
  void EdgePop() {
    if (popV > 0) {
      VY = -popV;
      popV = 0;
    }
  }
  // onto a seat: down as fast as he falls, then he sits down on it like on an edge
  public IEnumerator SetDownAct() {
    Movie m = Mv;
    m.Put(this);
    Lift();
    P.on1 = false;
    P.a0 = P.a1 = 0.9f;
    P.eyes = "big";
    float x0 = X, y0 = Y;
    double t0 = Now;
    float dist = Math.Abs(m.Seat(this) - x0) + Math.Abs(m.Level(this) - y0), T = Cl(dist / (620 * s), 0.14f, 0.75f),
        arc = Math.Min(12 * u, Math.Abs(m.Seat(this) - x0) * 0.2f);
    while (Now - t0 < T) {
      if (!m.CanPut) {
        Fall(null);
        yield break;
      }
      if (!bare && !m.Up(this)) m.Put(this);
      float k = Ease((float)((Now - t0) / T)), h = bare || m.c == null ? 0 : m.c.High * u;
      X = Lerp(x0, m.Seat(this), k);
      Y = Lerp(y0, m.Level(this) - h, k) - arc * Sin2(k * 3.14159);
      if (arc > 3 * u) dir = m.Seat(this) > x0 ? 1 : -1;
      yield return null;
    }
    if (!m.CanPut) {
      Fall(null);
      yield break;
    }
    if (!bare && !m.Up(this)) m.Put(this);
    {
      Mon o = K.MonAt(X, Y - 6 * u).All;
      if (mon.All != o) SetMon(o);
    }
    MvSeat(m.c);
    if (!bare) m.c.Sink(Mside);
    if (MvWay == "dangle") {
      P.dangle = 0;
      yield return 0.12f;
      if (!OnEdge) yield break;
      yield return SitOnEnd(-Mside);
      if (!OnEdge) yield break;
    }
    P.eyes = "happy";
    stayAt = null;
    stayUntil = Math.Max(stayUntil, Now + 240);
    t0 = Now;
    while (OnEdge && !m.On && Now - t0 < 0.5) yield return null;
    yield return 0.3f;
    P.eyes = null;
  }
}
