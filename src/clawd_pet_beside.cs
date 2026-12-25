// Clawd the desktop pet: what the two of them do together, they do side by side.
// SideBySide(a, b) is the one test for it: the same surface, close, nothing between them. Whoever says something to
// the other one, shows him something or
// does something with him needs it. Too far away: one of them goes over first (StartTalk), or it is the kind for one
// alone. `Sees` is only good for a silent look.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;

partial class PetBrain {
  // units from middle to middle: about five of their widths
  public const float CLOSE = 72;
  public static bool SameFloor(Buddy a, Buddy b) {
    return a.Out && b.Out && a.mon == b.mon && a.OnSurf && a.surf == b.surf && a.winH == b.winH
        && Math.Abs(a.Y - b.Y) < 14 * a.u;
  }
  public bool SideBySide(Buddy a, Buddy b) {
    return Sees(a) == b && SameFloor(a, b) && Math.Abs(a.X - b.X) <= CLOSE * a.u && !Between(a, b);
  }
  // one of the things out of the toy box stands between them, high enough to hide the other one
  bool Between(Buddy a, Buddy b) {
    return a.surf == "ground" && Blocked(a.mon, Math.Min(a.X, b.X), Math.Max(a.X, b.X), a.Y, a.u);
  }
  bool Blocked(Mon m, float x0, float x1, float y, float u) {
    foreach (ToyItem i in Box.items)
      if (i.mon == m && i.by == null && i.rider == null && i.b.x - i.Half > x0 && i.b.x + i.Half < x1
          && Math.Abs(y - i.b.Low) < 14 * u && i.Half > 3 * u)
        return true;
    return false;
  }
  // the place beside the other one where one can sit down: towards the middle, or on the other side when something stands there
  float PlaceBeside(Buddy h) {
    float lo = h.surf == "ground" ? h.mon.Min : h.SurfMin(), hi = h.surf == "ground" ? h.mon.Max : h.SurfMax(), w =
        23 * h.u;
    int sd = h.X < (lo + hi) / 2 ? 1 : -1;
    for (int i = 0; i < 2; i++, sd = -sd) {
      float x = h.X + sd * w;
      if (x < lo || x > hi || OnThing(Other(h), h.mon, h.Perch, h.Y, x)) continue;
      if (h.surf != "ground" || !Blocked(h.mon, Math.Min(h.X, x + sd * 8 * h.u), Math.Max(h.X, x + sd * 8 * h.u),
          h.Y, h.u))
        return x;
    }
    return float.NaN;
  }
  // sits somewhere and has nothing to do: he can be visited, or go over
  bool Idling(Buddy b) {
    return b.Free && b.act != null && b.act.prio == 0 && (b.Is("spot") || b.Is("window")) && b.Low3 && b.OnSurf
        && !b.Moving && b.grown && !HandOn(b) && b.bub == null && !Quiet(b);
  }

  // a little chat when they sit apart: the one goes over, sits down beside the other one, and often stays there for a while
  bool GoOver() {
    if (chat != null || duo != null || talk != null || leaving || Hidden || !C.talk || visitPending || Sees(A) != B
        || BigOn || !SameFloor(A, B) || !Idling(A) || !Idling(B) || !Ready("goover", 900))
      return false;
    Chat c = Words.PickChat(this, null);
    if (c == null || !StartTalk(c, null)) return false;
    talk.little = true;
    Used("goover");
    Words.Said(1, "chat", c.hash, tNow, null);
    return true;
  }
  // before a play for two: the one goes over to the other, who sees him coming. Only then the first word is said
  IEnumerator GoOverFirst(IEnumerator e) {
    Buddy w = Either, h = Other(w);
    int d = w.X > h.X ? 1 : -1;
    h.dir = d;
    h.P.turn = 34;
    float x = Cl(h.X + d * 30 * u, GroundMin(), GroundMax());
    string g = Math.Abs(w.X - h.X) > 500 * s ? "trot" : "walk";
    yield return Par(w == A ? A.Go(x, g) : Nothing(0.1), w == B ? B.Go(x, g) : Nothing(0.1));
    if (!Together) yield break;
    FaceBoth(36);
    yield return Rnd(0.3, 0.6);
    yield return e;
  }
  // one of them has sat up on the message box for a while: the other one comes up too, so that they can talk
  bool JoinUp() {
    foreach (Buddy b in new Buddy[] { A, B }) {
      Buddy o = Other(b);
      if (OnBar(o) && Idling(o) && b.surf == "ground" && Idling(b) && b.next == null && !BarTyping && BarUp(b)
          && o.stayUntil - tNow > 300 && Ready("joinup", 2400)) {
        Used("joinup");
        cb = b;
        b.Do("bar", 1, b.GoBar());
        cb = A;
        Log("goes up to the other one");
        return true;
      }
    }
    return false;
  }
}
