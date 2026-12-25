// Clawd the desktop pet: what his things stand on, and how he picks them up.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

class Ledge {
  public IntPtr h;
  public RectangleF r, app;
  public float top, inn;
  public bool bar, gone;
  public double movedAt = -99, lookAt;
}

partial class PetBrain {
  // put = every thing there is
  readonly List<Ledge> tops = new List<Ledge>();
  public readonly List<Vehicle> put = new List<Vehicle>();
  public Ledge LedgeOf(IntPtr h) {
    foreach (Ledge q in tops) if (q.h == h) return q;
    Ledge l = new Ledge();
    l.h = h;
    l.bar = BarEye.IsBar(h);
    bool g;
    if (!W.WinRect(h, out l.r, out g) || g) l.gone = true;
    if (l.bar && !W.WinRect(BarEye.OwnerOf(h), out l.app, out g)) l.app = RectangleF.Empty;
    PetWin w = l.bar ? Bar : null;
    l.inn = w == null ? 0 : 0.35f * w.rad;
    l.top = TopOf(l);
    tops.Add(l);
    return l;
  }
  // he stands on it: then it is where his feet are (the message box grows in steps, and he follows softly)
  float TopOf(Ledge l) {
    foreach (Buddy b in new Buddy[] { A, B }) if (b.surf == "win" && b.winH == l.h && !b.scripted) return b.Y;
    return l.r.Top;
  }
  // is there something under x on it?
  public bool Over(IntPtr h, float x) {
    Ledge l = LedgeOf(h);
    if (l.gone || x < l.r.Left + l.inn || x > l.r.Right - l.inn) return false;
    bool any = false;
    foreach (Plat p in plats) {
      if (p.w.h != h) continue;
      any = true;
      float on = Math.Abs(p.w.r.Width - l.r.Width) < 1.5f ? l.r.Left - p.w.r.Left : 0;
      foreach (float[] a in p.raw) if (x >= a[0] + on && x <= a[1] + on) return true;
      foreach (float[] a in p.whole ?? p.spans) if (x >= a[0] + on - 7 * u && x <= a[1] + on + 7 * u) return true;
    }
    return !any;
  }
  // the next surface under a point. 0 = the bottom of the screen
  public IntPtr Below(Mon m, float x, float y, out float top) {
    IntPtr r = IntPtr.Zero;
    top = m.ground;
    foreach (Plat p in plats) {
      float t = p.w.r.Top;
      if (t < y - 1 || t >= top || Movie.Ours(p.w.h)) continue;
      foreach (float[] a in p.raw)
        if (x >= a[0] && x <= a[1]) {
          top = t;
          r = p.w.h;
        }
    }
    return r;
  }
  // right after the bodies: where are the windows now? What stands on them goes along
  void LedgeStep(double t) {
    put.RemoveAll(delegate(Vehicle v) { return v.gone; });
    // also before he has put anything down: his story knows where the floor was
    foreach (Buddy b in new Buddy[] { A, B })
      if (b.surf == "win" && b.InStory && b.winH == b.lastWin) LedgeOf(b.winH);
    for (int i = tops.Count - 1; i >= 0; i--) {
      Ledge l = tops[i];
      bool used = false;
      foreach (Vehicle v in put) if (v.on == l.h) used = true;
      foreach (Buddy b in new Buddy[] { A, B }) if (b.lastWin == l.h && b.InStory) used = true;
      if (!used) {
        tops.RemoveAt(i);
        continue;
      }
      RectangleF r, a = l.app;
      bool g, whole = false;
      float dx = 0, was = l.top;
      if (l.gone || !W.WinRect(l.h, out r, out g) || g) {
        l.gone = true;
        foreach (Vehicle v in put) if (v.on == l.h) v.Adrift();
        tops.RemoveAt(i);
        continue;
      }
      bool same = Math.Abs(r.Width - l.r.Width) < 1.5f && Math.Abs(r.Height - l.r.Height) < 1.5f;
      if (l.bar) {
        if (!W.WinRect(BarEye.OwnerOf(l.h), out a, out g)) a = l.app;
        whole = Math.Abs(a.Width - l.app.Width) < 1 && Math.Abs(a.Height - l.app.Height) < 1;
        dx = whole ? a.Left - l.app.Left : 0;
      } else {
        dx = r.Left - l.r.Left;
        if (!same && Math.Abs(r.Right - l.r.Right) < 1.5f) dx = 0;
      }
      // it was sent somewhere else at once
      bool he = false;
      foreach (Buddy b in new Buddy[] { A, B }) if (b.winH == l.h && b.surf == "win" && !b.losing) he = true;
      if (!he && A.Leapt(dx, r.Top - l.r.Top, l.bar ? whole : same)) {
        l.gone = true;
        foreach (Vehicle v in put) if (v.on == l.h) v.Adrift();
        tops.RemoveAt(i);
        continue;
      }
      l.r = r;
      l.app = a;
      l.top = TopOf(l);
      float dy = l.top - was;
      if (Math.Abs(dx) + Math.Abs(dy) > 0.01f) {
        l.movedAt = t;
        foreach (Vehicle v in put) if (v.on == l.h) v.Ride(dx, dy, was);
        foreach (Buddy b in new Buddy[] { A, B })
          if (b.lastWin == l.h) {
            b.driftX += dx;
            b.driftY += dy;
          }
      }
      // it got narrower, or something came in front of it
      if (t > l.lookAt) {
        l.lookAt = t + 0.2;
        foreach (Vehicle v in put) if (v.on == l.h) v.Under(l.top);
      }
      foreach (Buddy b in new Buddy[] { A, B })
        if (b.lastWin == l.h && b.surf == "win" && (Math.Abs(b.driftX) > 8 * b.u || Math.Abs(b.driftY) > 2 * b.u)
            && b.InStory && !b.scripted) {
          b.driftX = b.driftY = 0;
          string had = b.P.h1;
          Look q = new Look();
          q.Copy(b.hold[1]);
          b.Do("packup", 1, b.PackUp(b.TakeOver(), had, q));
        }
    }
  }
  // a story cannot go on: there is no room for it here, or a thing it needs is out of reach
  void MissStep() {
    foreach (Buddy b in new Buddy[] { A, B }) {
      int m = b.missed;
      if (m == 0) continue;
      b.missed = 0;
      if (duo != null) EndDuo();
      if (!b.InStory && b.act != null || b.surf == "held") continue;
      if (m == 2) {
        Log("no room for " + (b.act == null ? "-" : b.act.name));
        b.Abort();
      } else if (b.OnSurf) b.Do("leaveit", 1, b.LeaveIt(b.missX, b.missY));
    }
  }
}

partial class Buddy {
  // lastWin: the window he stands on, or has just hopped up from
  public IntPtr lastWin;
  public float driftX, driftY, missX, missY;
  public int missed;
  public Act reacts;
  public bool InStory { get { return act != null && act.name.StartsWith("x."); } }
  public bool Leapt(float dx, float dy, bool same) { return Jumped(dx, dy, same); }
  public void LedgeSee() {
    if (surf == "win") {
      if (lastWin != winH) {
        lastWin = winH;
        driftX = driftY = 0;
      }
    } else if (surf == "ground" || surf == "held" || surf == "none" || surf == "air" && (longFall || ball))
      lastWin = IntPtr.Zero;
  }
  // what a thing that he lets go of now stands on
  public bool StoodOn(float x, float y, out IntPtr h, out float top) {
    h = surf == "win" ? winH : lastWin;
    top = 0;
    if (h == IntPtr.Zero) return false;
    Ledge l = K.LedgeOf(h);
    top = l.top;
    return !l.gone && (surf == "win" || K.Over(h, x) && y < top + 4 * u);
  }

  // ================= picking up =================
  static readonly HashSet<string> HEAVY =
      new HashSet<string>("bowlball case anvil barbell toolbox tv safe bell".Split(' '));
  bool got;
  int gripPaw;
  double gripAt = -9;
  // up to it, down to it, and his paw is on it (got = true). From that moment on it belongs to the paw. grip = where he takes it
  IEnumerator ReachFor(Func<V> grip, bool two) {
    got = false;
    V g = grip();
    float up = (Y - g.y) / u;
    if (!Reachable(g)) yield break;
    int d = g.x >= X ? 1 : -1;
    const float A1 = 8.4f;
    bool walks = OnSurf && !scripted;
    if (walks) {
      float want = g.x - d * A1 * u;
      if (want < SurfMin() - 2 * u || want > SurfMax() + 2 * u) {
        d = -d;
        want = g.x - d * A1 * u;
      }
      if (Math.Abs(want - X) > 2.5f * u) {
        string e0 = P.eyes;
        yield return Go(want, "walk");
        P.eyes = e0;
        if (!OnSurf) yield break;
        g = grip();
        if (!Reachable(g)) yield break;
        d = g.x >= X ? 1 : -1;
      }
    }
    dir = d;
    up = (Y - g.y) / u;
    float low = Cl((6 - up) / 5.5f, 0, 1), hipT = 3 - 2.5f * low, leanT = 4 + 15 * low, dist = 99;
    P.turn = 50;
    P.ly = up < 7 ? 0.9f : 0;
    P.lx = 0.6f * dir;
    P.front = false;
    P.a1 = 0.3f;
    P.f1 = 3;
    double t0 = Now;
    while (Now - t0 < 0.85) {
      g = grip();
      V h = Hand(1);
      float ex = (g.x - h.x) / u, ey = (g.y - h.y) / u, e = (float)(Now - t0), dt = K.dtNow;
      dist = (float)Math.Sqrt(ex * ex + ey * ey);
      if (e > 0.2f && dist < 1.1f) break;
      if (!Reachable(g)) yield break;
      P.on1 = true;
      P.w1 = new PointF(g.x, g.y);
      if (two) {
        P.on0 = true;
        P.w0 = new PointF(g.x - dir * 2.5f * u, g.y + 1.5f * u);
        P.a0 = 0.3f;
        P.f0 = 3;
      }
      if (e > 0.12f) {
        if (ey > 0.5f) {
          hipT = Math.Max(0.2f, hipT - 6 * dt);
          leanT = Math.Min(27, leanT + 34 * dt);
        } else if (ey < -0.8f) {
          hipT = Math.Min(3, hipT + 6 * dt);
          leanT = Math.Max(0, leanT - 34 * dt);
        }
        if (Math.Abs(ex) > 0.5f)
          X = Cl(X + Cl(ex * 9 * dt, -34 * dt, 34 * dt) * u, SurfMin() - 3 * u, SurfMax() + 3 * u);
      }
      P.hip = hipT;
      P.lean = leanT;
      yield return null;
    }
    got = dist < 2.6f;
  }
  // as high as his arm reaches and not under his feet, on the surface he stands on
  bool Reachable(V g) {
    float up = (Y - g.y) / u;
    if (up < -2.5f || up > 17) return false;
    if (!OnSurf || scripted) return Math.Abs(g.x - X) < 14 * u;
    return g.x > SurfMin() - 15 * u && g.x < SurfMax() + 15 * u;
  }
  // out of reach: the story ends here. (The main step takes over; this one never comes back)
  IEnumerator Miss(float x, float y, int why = 1) {
    missX = x;
    missY = y;
    missed = why;
    while (true) yield return null;
  }
  // where it was when he took hold of it: it does not jump into its place in the paw, it slides there while he gets up
  void Grown(Look q, V from, float tilt) {
    V r = Rot(from - Hand(1), -rot.x) * (1 / u);
    q.ox = r.x;
    q.oy = r.y;
    q.tw = Wrap(tilt);
    gripAt = Now;
  }
  void GripStep(float dt) {
    foreach (Look q in hold)
      if (q.ox != 0 || q.oy != 0 || q.tw != 0) {
        if (Now - gripAt < 0.08) continue;
        float k = Math.Max(0, 1 - 9 * dt);
        q.ox *= k;
        q.oy *= k;
        q.tw *= k;
        if (Math.Abs(q.ox) + Math.Abs(q.oy) < 0.05f && Math.Abs(q.tw) < 1) q.ox = q.oy = q.tw = 0;
      }
  }

  // something that lies or stands somewhere, into his front paw
  IEnumerator Grab(Thing c, float arc = 9) {
    if (c == null || c.gone) yield break;
    double t0 = Now;
    if (c.fall) {
      P.ly = 0.4f;
      while (c.fall && !c.rest && !c.gone && Now - t0 < 1.6) {
        P.lx = c.x >= X ? 0.7f : -0.7f;
        yield return null;
      }
      if (c.gone) yield break;
    }
    float turn0 = P.turn, ly0 = P.ly, lx0 = P.lx, a00 = P.a0, f00 = P.f0;
    string eyes0 = P.eyes;
    bool heavy = HEAVY.Contains(c.n) && c.grow > 0.6f;
    Func<V> grip = delegate { return c.At(c.p.gx, c.p.gy, 0); };
    yield return ReachFor(grip, heavy);
    if (c.gone) {
      UpAgain(turn0, eyes0, a00, f00);
      yield break;
    }
    if (!got) {
      V g0 = grip();
      yield return Miss(g0.x, g0.y);
    }
    if (!OnSurf && surf != "wall") yield break;
    V g = grip();
    float tilt = dir * c.tilt;
    c.dir = dir;
    Look q = Catch(c, 1);
    Grown(q, g, tilt);
    this.q.v -= 1.5f;
    yield return heavy ? 0.12f : 0.06f;
    yield return UpWith(heavy);
    UpAgain(turn0, eyes0, a00, f00);
    P.lx = lx0;
    P.ly = ly0;
  }
  // and up with it. A heavy one with both paws, in two goes
  IEnumerator UpWith(bool heavy) {
    if (!heavy) {
      P.on1 = false;
      P.a1 = 1.1f;
      P.f1 = 1.6f;
      P.hip = 3;
      P.lean = 0;
      P.ly = 0;
      q.v += 1.5f;
      yield return 0.2f;
      yield break;
    }
    P.on1 = P.on0 = false;
    P.eyes = "strain";
    P.a1 = 0.5f;
    P.f1 = 2.4f;
    P.a0 = 0.5f;
    P.f0 = 2.8f;
    float h0 = P.hip, l0 = P.lean;
    yield return For(0.2, delegate(float k) {
      P.hip = Lerp(h0, 1.3f, k);
      P.lean = Lerp(l0, 10, k);
      P.bx = 0.25f * Sin2(k * 40);
    });
    q.v -= 2.5f;
    yield return 0.08f;
    yield return For(0.3, delegate(float k) {
      P.hip = Lerp(1.1f, 3, Ease(k));
      P.lean = Lerp(12, -4, Ease(k));
      P.a1 = Lerp(0.5f, 1.1f, k);
      P.f1 = Lerp(2.4f, 1.6f, k);
      P.a0 = Lerp(0.5f, 0.9f, k);
      P.bx = 0.2f * Sin2(k * 50) * (1 - k);
    });
    P.bx = 0;
    q.v += 2;
    yield return 0.14f;
  }
  void UpAgain(float turn, string eyes, float a0, float f0) {
    P.on0 = P.on1 = false;
    P.hip = 3;
    P.lean = 0;
    P.bx = 0;
    P.eyes = eyes;
    P.turn = turn;
    P.a0 = a0;
    P.f0 = f0;
    P.a1 = 1.1f;
    P.f1 = 1.6f;
    P.ly = P.lx = 0;
  }
  // down to it and hold of it, but not up yet: for something that he makes a show of
  IEnumerator Touch(Thing c) {
    if (c == null || c.gone) yield break;
    yield return ReachFor(delegate { return c.At(c.p.gx, c.p.gy, 0); }, false);
    if (c.gone) {
      P.on1 = false;
      yield break;
    }
    V g = c.At(c.p.gx, c.p.gy, 0);
    if (!got) yield return Miss(g.x, g.y);
    float tilt = dir * c.tilt;
    c.dir = dir;
    Look q = Catch(c, 1);
    Grown(q, g, tilt);
    yield return 0.08f;
    P.on1 = false;
  }
  // something that sits on his head, or sails past in front of him: his paw goes to it and closes, and only then it belongs to the paw
  IEnumerator Snatch(Thing c) {
    if (c == null || c.gone) yield break;
    double t0 = Now;
    V g = c.At(c.p.gx, c.p.gy, 0);
    float last = 1e9f;
    P.f1 = 1;
    while (Now - t0 < 0.5) {
      g = c.At(c.p.gx, c.p.gy, 0);
      V h = Hand(1);
      float ex = g.x - h.x, ey = g.y - h.y, e = (float)(Now - t0), dist = (float)Math.Sqrt(ex * ex + ey * ey);
      if (e > 0.12f && (dist < 1.3f * u || e > 0.26f && dist > last - 0.02f * u && OnSurf)) break;
      last = dist;
      P.on1 = true;
      P.w1 = new PointF(g.x, g.y);
      if (!OnSurf && e > 0.05f && dist > 1.2f * u) {
        float k = Math.Min(1, K.dtNow * 12);
        X += ex * k;
        Y += ey * k;
      }
      yield return null;
      if (c.gone) {
        P.on1 = false;
        yield break;
      }
    }
    float tilt = dir * c.tilt;
    Look q = Catch(c, 1);
    Grown(q, g, tilt);
    yield return 0.07f;
    P.on1 = false;
    P.a1 = 2.1f;
    P.f1 = 1.4f;
    yield return 0.1f;
  }
  // from one to the other: both paws meet in the middle
  IEnumerator Hands(Buddy o) {
    if (P.h1 == null) yield break;
    string n = P.h1;
    V a = Hand(1), b = o.Hand(1);
    PointF mid = new PointF((X + o.X) / 2, (a.y + b.y) / 2);
    double t0 = Now;
    P.lean = o.P.lean = 7;
    while (Now - t0 < 0.45) {
      P.on1 = o.P.on1 = true;
      P.w1 = o.P.w1 = mid;
      yield return null;
    }
    a = Hand(1);
    Look q0 = hold[1], q1 = o.Take(1, n);
    q1.Copy(q0);
    o.Grown(q1, a, 0);
    Empty(1);
    yield return 0.12f;
    P.on1 = o.P.on1 = false;
    P.lean = o.P.lean = 0;
    o.P.a1 = 1.3f;
    o.P.f1 = 2;
    yield return 0.1f;
  }
  // the same for one of many small things in a heap: afterwards it goes where his paw goes. dx, dy = where it is in the paw (u, forward and down)
  IEnumerator GrabBit(Pile p, Bit b, float dx, float dy) {
    if (b.gone || p.gone) yield break;
    double t0 = Now;
    while (b.fall && Now - t0 < 1.2) yield return null;
    float turn0 = P.turn, a00 = P.a0, f00 = P.f0;
    string eyes0 = P.eyes;
    Func<V> grip = delegate { return new V(b.x, b.y - U(b.p.h) * 0.4f); };
    yield return ReachFor(grip, false);
    if (b.gone || p.gone) {
      UpAgain(turn0, eyes0, a00, f00);
      yield break;
    }
    if (!got) yield return Miss(b.x, b.y);
    V h = Hand(1);
    float ox = b.x - h.x, oy = b.y - h.y, tilt = b.tilt;
    t0 = Now;
    b.fall = false;
    b.rest = true;
    b.goT = 0;
    b.at = delegate {
      float k = Ease(Cl((float)(Now - t0 - 0.06) / 0.2f, 0, 1));
      V m = Hand(1);
      b.tilt = tilt * (1 - k);
      return new V(m.x + Lerp(ox, dx * dir * u, k), m.y + Lerp(oy, dy * u, k));
    };
    yield return 0.06f;
    yield return UpWith(false);
    UpAgain(turn0, eyes0, a00, f00);
  }

  // ================= when it does not work out =================
  // it is down there and he is up here. A look over the edge, and that was that. (It lies there for a while)
  public IEnumerator LeaveIt(float x, float y) {
    if (!OnSurf) yield break;
    float to = Cl(x, SurfMin(), SurfMax());
    bool down = y > Y + 8 * u;
    P.turn = 40;
    P.eyes = "big";
    dir = x >= X ? 1 : -1;
    yield return 0.4f;
    P.eyes = null;
    if (down && Math.Abs(to - X) > 3 * u) {
      yield return Go(to, "trot");
      if (!OnSurf) yield break;
    }
    dir = Math.Abs(x - X) < 2 * u ? dir : x >= X ? 1 : -1;
    P.turn = 46;
    P.ly = down ? 1 : 0;
    P.lx = 0.7f * dir;
    P.lean = down ? 15 : 0;
    P.hip = 2.3f;
    yield return 1.1f;
    if (!OnSurf) yield break;
    P.lean = 0;
    P.hip = 3;
    P.ly = P.lx = 0;
    if (down) {
      SayV("left.down");
      P.eyes = "half";
    }
    yield return Shrug();
    P.eyes = null;
    yield return 0.9f;
  }
  // his things out of the story he was in, so that they do not go away with it
  public bool Loaded {
    get {
      foreach (Vehicle v in stuff) if (v is Thing && !v.Late || v is Pile && !v.Late) return true;
      return false;
    }
  }
  public List<Vehicle> TakeOver() {
    List<Vehicle> l = new List<Vehicle>();
    foreach (Vehicle v in stuff) if (!v.Late && !v.gone && (v is Thing || v is Pile)) l.Add(v);
    foreach (Vehicle v in l) {
      stuff.Remove(v);
      Thing t = v as Thing;
      if (t != null) {
        t.onTick = null;
        t.onHit = null;
        t.Settle();
      }
      Pile p = v as Pile;
      if (p != null) p.Settle();
    }
    return l;
  }
  // the whole place has moved: he looks around, out comes the case, everything into it, and away with it
  public IEnumerator PackUp(List<Vehicle> l, string had, Look hq) {
    if (had != null) {
      Take(1, had).Copy(hq);
      P.a1 = 1.2f;
      P.f1 = 1.8f;
    }
    foreach (Vehicle v in l) stuff.Add(v);
    try {
      if (!OnSurf) yield break;
      IntPtr at = winH;
      double w0 = Now;
      P.turn = 20;
      P.eyes = "big";
      while (Now - w0 < 30 && OnSurf && at != IntPtr.Zero && Now - K.LedgeOf(at).movedAt < 0.4) yield return null;
      if (!OnSurf) yield break;
      P.lx = -0.8f;
      yield return 0.35f;
      P.lx = 0.8f;
      yield return 0.35f;
      P.lx = 0;
      P.eyes = null;
      if (!K.Gone && SayV("left.move")) yield return 1.2f;
      if (!OnSurf) yield break;
      if (P.h1 != null) {
        yield return Stow(1);
        if (!OnSurf) yield break;
      }
      float mid = 0;
      int n = 0;
      foreach (Vehicle v in l)
        if (!v.gone) {
          mid += v.x;
          n++;
        }
      if (n == 0) yield break;
      mid /= n;
      yield return Go(Cl(mid, SurfMin() + 16 * u, SurfMax() - 16 * u), "trot");
      if (!OnSurf) yield break;
      dir = X < (SurfMin() + SurfMax()) / 2 ? 1 : -1;
      P.turn = 44;
      Thing c = null;
      foreach (Vehicle v in l) {
        Thing z = v as Thing;
        if (z != null && !z.gone && z.n == "case" && Reachable(new V(z.x, z.y - 4 * u))) c = z;
      }
      if (c == null) {
        yield return Fetch(1, "case");
        if (!OnSurf) yield break;
        P.hip = 2.1f;
        P.lean = 6;
        yield return 0.1f;
        c = Toss(1, dir * 30 * s, -110 * s, 0, 0);
        c.dir = 1;
        P.hip = 3;
        P.lean = 0;
        P.a1 = P.f1 = 0;
        double t0 = Now;
        while (!c.rest && Now - t0 < 1.2) yield return null;
      }
      c.q.a = 1;
      Poof(c.x, c.y, 3);
      yield return 0.2f;
      foreach (Vehicle v in l) {
        if (v == c || v.gone || c.gone) continue;
        Pile p = v as Pile;
        Thing z = v as Thing;
        if (z != null) {
          if (Math.Abs(z.y - c.y) > 24 * u) {
            stuff.Remove(z);
            z.Let();
            continue;
          }
          float g0 = z.grow;
          double t1 = Now;
          V a = new V(z.x, z.y);
          z.fall = false;
          z.Over = true;
          while (Now - t1 < 0.42 && !z.gone && !c.gone) {
            float k = (float)((Now - t1) / 0.42);
            z.x = Lerp(a.x, c.x, k);
            z.y = Lerp(a.y, c.y - 4 * u, k) - 14 * u * Sin2(k * 3.14159);
            z.grow = Lerp(g0, 0.25f, k * k);
            yield return null;
          }
          z.End();
          stuff.Remove(z);
          q.v += 1;
          yield return 0.06f;
        } else if (p != null) {
          int i = 0;
          foreach (Bit b in new List<Bit>(p.bits)) {
            if (b.gone || i++ > 26) continue;
            b.at = null;
            b.av = 600;
            p.Fly(b, c.x, c.y - 5 * u, 0.36f, delegate(Bit w) { w.gone = true; });
            yield return i < 8 ? 0.07f : 0.03f;
          }
          yield return 0.4f;
        }
        if (!OnSurf) yield break;
      }
      if (c.gone) yield break;
      c.q.a = 0;
      yield return 0.15f;
      yield return Grab(c);
      yield return Stow(1);
      P.turn = 14;
      yield return 0.5f;
    } finally {
      LetAll();
    }
  }
}

static partial class Voice {
  const string LEFT = @"
@left.down
1 oh. it's down there now.
1 I'm not climbing down for that.
1 bye, thing! be good!
1 it fell off my window!
1 whoops. gravity got it.
1 that's a very long way down.
1 it wanted to see the bottom, I guess.
1 I had it, and then I didn't.
2 it lives down there now.
2 gone over the edge. respect.
2 not fetching that.
2 I meant to do that. sort of.
2 the floor can keep it.
2 one less thing to carry.
2 windows need railings.
2 well. that's below me.
1 careful down there! falling stuff!
1 I heard it land. it sounded fine.
1 it took the short way down.
1 good jump! no landing points though.
1 it slipped! my paws are round, okay?
1 can somebody push it back up? no? okay.
1 that thing is braver than me.
1 I waved. it did not wave back.
1 from up here it looks tiny!
1 well, the floor needed something new.
1 it's having an adventure without me!
1 oops. that edge came out of nowhere.
1 I dropped it! on purpose! almost!
1 it's too far. I measured with my eyes.
1 I'll get it later. later is a good time.
1 goodbye, my friend. we had fun.
1 it rolled off before I could say stop!
2 it knew the way down.
2 the edge wins again.
2 I saw it coming. I did nothing.
2 gravity. never takes a day off.
2 it left without a word. I like that.
2 that's a problem for the floor now.
2 down there it's somebody else's.
2 I could go and get it. I could.
2 it fell. I didn't. good day.
2 some things need their space.
2 I'll remember it the way it was.
2 no use looking down. I looked down.
2 it wasn't my favorite anyway.
2 the easy way down. no thanks.
2 a short flight. a hard landing.
2 let's say I put it there.
2 it's resting. so am I.
@left.move
1 whoa, the whole place moved!
1 are we moving? I'll pack!
1 okay, everybody back in the case!
1 my stage is going somewhere!
1 wait, wait, my stuff!
1 all aboard! mind the pins!
2 moving day, apparently.
2 fine, I'm packing.
2 can't work like this.
2 the floor has plans. show's over.
2 a bell would be nice, before you do that.
2 pack it up, we're relocating.
1 hey! I'm in the middle of something!
1 hold on to your hats! I mean mine!
1 the ground is driving! I like it!
1 intermission! everybody hold still!
1 oh no, my beautiful setup!
1 quick, before it slides away!
1 the show is going on tour!
1 I felt that! did you feel that?
1 okay, okay, I'm cleaning up!
1 new place, new show! after the packing!
1 that was not in my plan!
1 everything wobbles! abort, abort!
1 is this an elevator now?
1 I'll finish it when we stop!
1 wheee! wait, my things!
1 somebody is redecorating with me on top!
1 the rest comes after the ride!
1 nobody told me it's moving day!
1 pack first, scream later!
2 ah. an earthquake. with a hand on it.
2 right. that's my sign to stop.
2 I'll take that as the end.
2 the stage left. so do I.
2 I was almost done, you know.
2 next time I'll do it on the floor.
2 everything back in. no rush.
2 so much for that.
2 nobody asked me about this move.
2 good thing I travel light.
2 the view changed. so did my plans.
2 hm. wind from the side.
2 okay. I can take a hint.
2 I'd call that an interruption.
2 packing. again.
2 my work here is done. half done.
2 at least nothing broke. I think.
2 that'll do for today.
2 new address. same me.
";
}
