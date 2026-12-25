// Clawd the desktop pet: the place under him goes away.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // ---------- a window comes in front of a ledge ----------
  // so long a window of a program, or a menu, a hint, a little window of some tool, has to be there
  public const double STAYS = 0.6, LINGERS = 3;
  // since when, and when seen last
  readonly Dictionary<long, double[]> over = new Dictionary<long, double[]>(), ledges = new Dictionary<long,
      double[]>();
  static double Since(Dictionary<long, double[]> d, long k, double now, double fresh) {
    double[] a;
    if (d.Count > 600) d.Clear();
    if (!d.TryGetValue(k, out a) || now - a[1] > 1.5 || now < a[1]) d[k] = a = new double[] { fresh, now };
    a[1] = now;
    return a[0];
  }
  // asked for every ledge each time, or it would look new when something comes over it
  double Born(PetWin w) { return Since(ledges, w.h.ToInt64(), tNow, tNow); }
  // o lies in front of the top edge of w. A ledge that is new itself: nobody sits there yet, so it counts at once. Or
  // it only takes the room above the edge: nobody climbs up there then, but whoever sits there sits in front of it
  // and stays
  bool Cuts(PetWin o, PetWin w) {
    return !o.soft && !(o.r.Bottom < w.r.Top + 2 && (A.surf == "win" && A.winH == w.h || B.surf == "win"
        && B.winH == w.h)) && tNow - Since(over, w.h.ToInt64() * 1000003 ^ o.h.ToInt64(), tNow, tNow - Born(w) < 0.05
        ? -1e9 : tNow) >= (o.perchable ? STAYS : LINGERS);
  }
  // why there is no ledge under him any more
  string Over(Buddy b) {
    int z = ZOf(b.winH);
    if (z >= wins.Count) return "gone";
    float y = wins[z].r.Top + 2;
    for (int j = 0; j < z; j++)
      if (!wins[j].soft && wins[j].r.Contains(b.X, y)) return "behind " + wins[j].cls + "|" + W.Program(wins[j].h);
    return wins[z].max ? "as big as the screen" : "no room up there";
  }

  // ---------- he has to go ----------
  int lost;
  public void Lose(Buddy b, string why, Plat p) {
    if (b.losing) return;
    string t = "loses his seat on " + (BarEye.IsBar(b.winH) ? "the message box" : "a window of " +
        W.Program(b.winH)) + ": " + why;
    Log(b.who + " " + t);
    if (lost++ < 60) Out.Enqueue("log Clawd " + b.who + " " + t + (b.act == null ? "" : " (" + b.act.name + ")"));
    cb = b;
    if (b.rolling || b.ball || leaving && b.Is("leave")) {
      b.Fall(null);
      return;
    }
    float x = float.NaN, best = 110 * b.u;
    if (p != null)
      foreach (float[] a in p.spans) {
        float d = Math.Max(a[0] - b.X, b.X - a[1]);
        if (d > 0 && d < best && a[1] - a[0] > 8 * b.u) {
          best = d;
          x = Cl(b.X, a[0] + 3 * b.u, a[1] - 3 * b.u);
        }
      }
    if (!float.IsNaN(x)) x = Aside(b, x);
    if (TraceOn) {
      string sp = p == null ? "no place" : "";
      if (p != null) foreach (float[] a in p.spans) sp += " " + a[0].ToString("0") + ".." + a[1].ToString("0");
      Log("  at " + b.X.ToString("0") + ", free:" + sp + ", unit " + b.u.ToString("0.00") + ", goes to " +
          x.ToString("0"));
    }
    b.Hush();
    bool two = duo != null && !Box.Far(b);
    b.Do("hopoff", 2, float.IsNaN(x) ? b.HopOff(why.StartsWith("behind")) : b.HopOver(x));
    b.losing = true;
    if (two) EndDuo();
  }
}

partial class Buddy {
  // it is gone, he knows it, and he is about to jump: for this moment he stands where he was
  public bool losing;
  // a look down, a crouch, and off he goes, to the side where there is room. Two of them part to the left and to the right
  public IEnumerator HopOff(bool covered) {
    Buddy o = K.Other(this);
    int d = X - spanL < spanR - X ? -1 : 1;
    if (o.Out && o.mon == mon && (o.surf == "win" || o.Is("hopoff")) && Math.Abs(o.X - X) < 60 * u)
      d = X < o.X || X == o.X && who == 1 ? -1 : 1;
    if (X + d * 60 * u < mon.Min) d = 1;
    if (X + d * 60 * u > mon.Max) d = -1;
    float late = LateBy();
    if (late > 0) {
      goalX = float.NaN;
      yield return late;
      if (surf != "win") {
        losing = false;
        yield break;
      }
    }
    goalX = float.NaN;
    P.eyes = "big";
    P.ly = 1;
    P.turn = 14;
    q.v += 2.5f;
    yield return Rnd(0.1, 0.2);
    dir = d;
    P.turn = 52;
    P.hip = 1.5f;
    P.q = -0.15f;
    P.lean = 5;
    P.a0 = P.a1 = -0.7f;
    yield return 0.14f;
    if (surf != "win") {
      losing = false;
      yield break;
    }
    P.hip = 3;
    P.q = 0;
    P.lean = 0;
    P.a0 = P.a1 = 2.2f;
    IntPtr was = winH;
    float y0 = Y;
    Leap(d * Rnd(95, 150) * s, -Rnd(200, 250) * s);
    longFall = true;
    skipH = was;
    skipAt = K.tNow;
    q.v += 5;
    while (surf == "air") {
      P.tuck = VY < 100 ? 0.8f : 0;
      if (VY > 420 * s) flail = 0.7f;
      P.ly = 1;
      yield return null;
    }
    P.tuck = 0;
    P.ly = 0;
    P.eyes = null;
    P.a0 = P.a1 = 0.8f;
    yield return 0.16f;
    P.a0 = P.a1 = 0;
    justLanded = false;
    act.prio = 1;
    if (surf == "ground" && Y - y0 > 480 * s) yield return Shake();
    if (surf == "ground") yield return Rejoin();
    if (Chance(0.35) && K.Ready("hopsay", 900)) {
      K.Used("hopsay");
      dir = -d;
      P.turn = 34;
      P.ly = -0.6f;
      yield return 0.35f;
      SayV(covered ? "hop.cover" : "hop.gone", 2);
      yield return 1.3f;
      P.ly = 0;
    }
  }
  // only his end of it is covered: over to the free part, and there he stays
  public IEnumerator HopOver(float x) {
    goalX = float.NaN;
    P.eyes = "big";
    P.ly = 0.6f;
    dir = x > X ? 1 : -1;
    P.turn = 40;
    q.v += 2;
    yield return Rnd(0.05, 0.16);
    if (surf != "win") {
      losing = false;
      yield break;
    }
    yield return JumpTo(x, Y, (10 + Math.Abs(x - X) / u * 0.25f) * s);
    losing = false;
    P.eyes = null;
    if (surf != "win") yield break;
    act.prio = 1;
    stayAt = null;
    stayUntil = Math.Max(stayUntil, Now + Rnd(120, 300));
    dir = -dir;
    yield return 0.4f;
  }
}

static partial class Voice {
  // hop.gone = what he sat on is not there any more, he has just hopped down.  hop.cover = another window has come over his place
  const string PERCH = @"
@hop.gone
1 hey, my seat! it was right here!
1 whoosh, gone! did you see that?
1 I jumped before I could fall! smart, right?
1 it left without saying bye!
1 first it's there, then it isn't! magic!
1 I'll find a new seat! a better one!
1 ta-da! the floor still works!
1 good landing! ten points for me!
2 I was sitting on that
2 fine. the floor, then
2 it was a good seat while it lasted
2 you could have warned me
2 one moment a seat, next moment air
2 I saw that coming. almost
2 seats these days. no loyalty
2 gone. just like my last snack
@hop.cover
1 big window coming through! I made room!
1 it sat down right on my seat!
1 okay okay, your turn, window!
1 that one is bigger than me, so I moved!
1 somebody parked a window on my seat!
1 good thing I can hop, or I'd be flat!
2 taken. I get it
2 a window on my seat. how nice
2 it wouldn't move, so I did
2 I want that place back later
2 no room up there any more
2 fine. I was done sitting there
";
}
