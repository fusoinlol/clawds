// Clawd the desktop pet: a rope never hangs from nothing.
// His rope belongs to the window its hook holds on to. RopeGuard looks after that in every frame, and it is the only place that does:
//   * The window is closed, made small, hidden, or another one lies over the edge where the hook is: a tenth of a
//   second later the hook lets go, the rope
//     falls down in a heap and is gone within about a second. Whoever hung on it falls with it, whoever stood under it pulls the rest in and shrugs.
//   * The window is moved: the hook goes along, and he walks after it. (A menu or a hint that passes over the edge does nothing, as for a seat.)
//   * Whatever else ends it (picked up, called away, a fall): the rope falls down, too, it does not vanish in the air.
// The same goes for whoever climbs up the side of a window without a rope.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // is the top edge of this window there to be seen at x?
  public bool EdgeThere(IntPtr h, float x, Mon m, out RectangleF r) {
    bool gone;
    if (!W.WinRect(h, out r, out gone) || gone || x < r.Left - 2 || x > r.Right + 2 || r.Top < m.scr.Top
        || r.Top > m.ground - 6 * m.u || x < m.scr.Left || x > m.scr.Right)
      return false;
    int z = ZOf(h);
    if (z >= wins.Count) return false;
    float y = r.Top + 2;
    for (int j = 0; j < z; j++) {
      PetWin o = wins[j];
      if (o.soft || Movie.Ours(o.h) || !o.r.Contains(x, y)) continue;
      if (o.perchable || o.max || tNow - Since(over, h.ToInt64() * 1000003 ^ o.h.ToInt64(), tNow, tNow) >= LINGERS)
        return false;
    }
    return true;
  }
  bool Roped {
    get {
      return A.rope.on && (A.rope.win != IntPtr.Zero || A.rope.loose >= 0) || B.rope.on
          && (B.rope.win != IntPtr.Zero || B.rope.loose >= 0) || A.surf == "wall" && A.winH != IntPtr.Zero
          || B.surf == "wall" && B.winH != IntPtr.Zero;
    }
  }
}

partial class Buddy {
  // the edge has to be gone for so long; so long the rope lies there
  const double SLIPS = 0.09, HEAP = 1.15;
  double noEdge;
  static readonly string[] WHOA = { "aah!", "the rope!", "whoa!", "who took my window?", "not fair!" };
  // from now on it belongs to this window. set = the hook is on its edge
  void RopeTie(IntPtr h, float ox, bool set) {
    rope.win = h;
    rope.ox = ox;
    rope.set = set;
  }
  void RopeGuard(float dt) {
    double t = K.tNow;
    if (rope.on && rope.loose >= 0) {
      if (t - rope.loose > (rope.pinA ? 1.0 : HEAP) || rope.pinA && !OnSurf) {
        if (rope.pinA && !OnSurf) rope.pinA = false;
        else rope.on = false;
      }
      return;
    }
    bool tied = rope.on && rope.win != IntPtr.Zero, wall = surf == "wall" && !Holding && winH != IntPtr.Zero
        && !Movie.Ours(winH);
    if (!tied && !wall) {
      noEdge = 0;
      return;
    }
    IntPtr h = tied ? rope.win : winH;
    RectangleF r;
    bool gone;
    K.W.WinRect(h, out r, out gone);
    float x = tied ? r.Left + rope.ox : Cl(X, r.Left + 3, r.Right - 3);
    bool there = K.EdgeThere(h, x, mon, out r);
    if (there) {
      noEdge = 0;
      if (!tied || !rope.set || wall || rope.hooked) return;
      V p = new V(x, r.Top);
      if (Math.Abs(p.x - rope.b.x) + Math.Abs(p.y - rope.b.y) < 0.5f) return;
      rope.b = p;
      RopeLen(Math.Max(rope.seg * (rope.p.Length - 1), (p - rope.a).Len * 1.03f));
      if (!float.IsNaN(goalX)) goalX = Cl(x, mon.Min, mon.Max);
      return;
    }
    if (noEdge == 0) noEdge = t;
    if (t - noEdge < SLIPS) return;
    noEdge = 0;
    Log("the rope lets go");
    bool hung = wall;
    RopeLet(!hung && OnSurf);
    if (hung) Fall(Chance(0.45) ? WHOA[rnd.Next(WHOA.Length)] : null);
  }
  // the hook lets go. keep = he still has the other end in his paw
  void RopeLet(bool keep) {
    if (!rope.on || rope.loose >= 0) {
      if (rope.on && !keep) rope.pinA = false;
      return;
    }
    if (rope.p == null || rope.line || rope.cable || K.Hidden || surf == "none" || surf == "inside") {
      rope.on = false;
      return;
    }
    // it ran from the hook to his paw and on down: one piece again
    if (rope.hooked) {
      List<V> l = new List<V>();
      l.Add(rope.hook);
      float all = 0;
      V[] was = rope.p;
      l.Add(rope.up);
      foreach (V p in was) l.Add(p);
      for (int i = 1; i < l.Count; i++) all += (l[i] - l[i - 1]).Len;
      int n = 14;
      rope.p = new V[n];
      rope.o = new V[n];
      int j = 1;
      float done = 0;
      for (int i = 0; i < n; i++) {
        float want = all * i / (n - 1);
        while (j < l.Count - 1 && done + (l[j] - l[j - 1]).Len < want) {
          done += (l[j] - l[j - 1]).Len;
          j++;
        }
        float len = Math.Max(0.01f, (l[j] - l[j - 1]).Len);
        rope.p[i] = l[j - 1] + (l[j] - l[j - 1]) * Cl((want - done) / len, 0, 1);
        rope.o[i] = rope.p[i] - new V((float)Math.Sin(i * 1.7) * 0.9f, 0);
      }
      rope.seg = Math.Max(1, all / (n - 1));
      rope.head = true;
    } else {
      rope.head = false;
      for (int i = 0; i < rope.p.Length; i++) rope.o[i] = rope.o[i] - new V((float)Math.Sin(i * 1.7) * 0.9f, 0);
    }
    rope.hooked = rope.pinB = false;
    rope.pinA = keep;
    rope.win = IntPtr.Zero;
    rope.loose = K.tNow;
    rope.len0 = rope.seg;
  }
  // falls, lies in a heap on the floor; the end in his paw is pulled in
  void RopeFree(float dt) {
    int n = rope.p.Length;
    float g = 2.4f * G(s) * dt * dt, floor = mon.ground - e;
    double q = K.tNow - rope.loose;
    if (rope.pinA) {
      rope.a = Hand(1);
      rope.seg = rope.len0 * (1 - 0.93f * Ease((float)((q - 0.3) / 0.6)));
    }
    for (int i = 0; i < n; i++) {
      V p = rope.p[i], v = (p - rope.o[i]) * 0.99f;
      bool down = p.y >= floor - 0.5f;
      rope.o[i] = p;
      rope.p[i] = new V(p.x + v.x * (down ? 0.6f : 1), Math.Min(floor, p.y + v.y + g));
    }
    for (int it = 0; it < 14; it++) {
      if (rope.pinA) rope.p[0] = rope.a;
      for (int i = 0; i < n - 1; i++) {
        V d = rope.p[i + 1] - rope.p[i];
        float l = d.Len;
        if (l < 0.01f || l <= rope.seg) continue;
        V c = d * ((l - rope.seg) / l * 0.5f);
        rope.p[i] = rope.p[i] + c;
        rope.p[i + 1] = rope.p[i + 1] - c;
      }
    }
    for (int i = rope.pinA ? 1 : 0; i < n; i++) if (rope.p[i].y > floor) rope.p[i] = new V(rope.p[i].x, floor);
    if (rope.pinA) rope.p[0] = rope.a;
  }
  float RopeSeen {
    get { return rope.loose < 0 || rope.pinA ? 1 : Cl((float)((HEAP - (K.tNow - rope.loose)) / 0.45), 0, 1); }
  }
  bool RopeLost { get { return !OnSurf || !rope.on || rope.loose >= 0; } }
  // he stood under it: looks after it, pulls the rest in, and that was that
  IEnumerator RopeOver() {
    if (!OnSurf) yield break;
    goalX = float.NaN;
    P.eyes = "big";
    P.ly = -1;
    P.hip = 3;
    P.lean = 0;
    P.f1 = 0;
    P.a1 = 1.6f;
    yield return 0.3f;
    while (rope.on && OnSurf) {
      P.ly = 0.5f;
      P.a1 = 0.9f + 0.9f * Sin2(Now * 22);
      P.a0 = 0.9f - 0.9f * Sin2(Now * 22);
      yield return null;
    }
    if (!OnSurf) yield break;
    P.eyes = null;
    P.turn = 8;
    P.ly = -0.3f;
    P.a0 = P.a1 = 1.25f;
    P.q = 0.04f;
    if (Chance(0.45)) SayV("rope.gone");
    yield return 0.75f;
    P.a0 = P.a1 = 0;
    P.q = 0;
    P.ly = 0;
    yield return 0.5f;
  }
}

static partial class Voice {
  // rope.gone = he threw his rope up to a window, and the window went away
  const string ROPES = @"
@rope.gone
1 the window ran off with my plan!
1 hey, I was about to climb that!
1 okay, new plan: no rope!
1 my rope wants a refund!
1 it was right there! I had it!
1 good knot, wrong window!
1 who moved my window?
1 the hook says hello to the floor!
1 wait! come back, window!
1 I was SO close to going up!
1 now I have a rope and no up!
1 up is gone! where did up go?
1 that's fine! I like it down here too!
1 the rope fell first! I saw it!
2 it went without me. typical
2 a rope needs a window. noted
2 I didn't want to go up anyway
2 all that throwing for nothing
2 fine. I'll keep the rope
2 windows. never there when you need one
2 and there goes upstairs
2 I blame the window
2 the floor is nice too
2 good thing I'm not up there now
2 a short trip, then
2 next time I take the stairs
2 so much for the view
2 the knot was perfect. just saying
";
}
