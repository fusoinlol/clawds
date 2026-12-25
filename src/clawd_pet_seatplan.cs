// Clawd the desktop pet: movie night, which seat tonight, and sitting there without one. The seats themselves: clawd_pet_seats.cs.
//   Tonight   the couch about one time in five, nothing at all one time in four, else one of the other things; never the same twice in a row
//   Poses     on the bare edge: dangle (legs down), belly (on the belly, head in the hands), lean (against each other), hang (by both paws), stand.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Movie {
  public static readonly string[] POSES = { "dangle", "belly", "lean", "hang", "half" };
  public string poses = "dangle";
  double changeAt = -1, poseAt;
  bool changed;
  // no room for something that hangs down under the edge
  public bool Shallow { get { return Edge > Where.ground - 36 * K.A.u; } }
  void Fit(Couch q) { q.framed = Shallow; }
  void FlyOn(string l) {
    if (l == null || c == null) return;
    Couch o = c;
    K.At(lead, delegate {
      Couch z = new Couch(lead, "air", o.x, o.y);
      z.on = IntPtr.Zero;
      z.was = o.kind;
      z.own = o.own;
      z.framed = o.framed;
      z.lift = l;
      z.Let();
    });
  }
  // what one of them keeps right now comes along: he sits on it (box, board, blanket), or it stands beside him (duck,
  // plant, guitar). As long as it is up there the
  // real one is out of sight; it is back, and falls down from there, when the seat is gone
  readonly List<ToyItem> lent = new List<ToyItem>();
  Couch lentTo;
  public bool toysToo;
  public int Lent { get { return lent.Count; } }
  ToyItem Brings(Buddy b) {
    ToyItem it = K.Box.HisOwn(b);
    return it != null && it.Lying && (ToySeat.Sit(it.n) || ToySeat.Beside(it.n)) ? it : null;
  }
  void Toys(Couch q) {
    if (!q.Each || force != null && !toysToo) return;
    foreach (Buddy b in Two) {
      ToyItem it = Brings(b);
      if (it == null) continue;
      int i = Side(b) < 0 ? 0 : 1;
      if (ToySeat.Sit(it.n)) q.own[i] = "t:" + it.n;
      else q.beside[i] = it.n;
      K.Box.Lend(it);
      lent.Add(it);
      K.Log("movie: brings " + it.n + " " + b.who);
      K.Tell("small", "movie brings " + it.n, b.who);
    }
    lentTo = q;
  }
  void ToysBack() {
    if (lent.Count == 0 || lentTo == c && c != null && On && !c.gone) return;
    Couch q = lentTo;
    foreach (ToyItem it in lent) {
      int i = q.own[0] == "t:" + it.n || q.beside[0] == it.n ? 0 : 1;
      bool sat = q.own[i] == "t:" + it.n;
      float x = q.x + (i == 0 ? -1 : 1) * (sat ? Couch.SIT : 28.4f * Vehicle.UK) * q.u;
      if (sat) q.own[i] = "none";
      else q.beside[i] = null;
      K.Box.LendBack(it, q.mon, x, q.y);
    }
    lent.Clear();
    lentTo = null;
  }

  // ---------- which one ----------
  string Other(string[] all, string not) {
    string k;
    do
      k = all[rnd.Next(all.Length)]; while (k == not);
    return k;
  }
  public string Tonight(bool bareToo) {
    string was = K.Kept("mv:seat") ?? "", k;
    bool edge = was.StartsWith("edge"), own = was.StartsWith("own");
    double r = rnd.NextDouble();
    if (!own && r > 0.5 && (Brings(K.A) != null || Brings(K.B) != null) && Chance(0.4)) r = 0.9;
    if (was != "couch" && r < 0.25) k = "couch";
    else if (bareToo && r < 0.5) k = "edge:" + Other(POSES, edge ? was.Substring(5) : "");
    else if (r < 0.78) k = Other(Couch.BOTH, was);
    else k = Pair(own ? was.Substring(4) : "");
    K.SetKept("mv:seat", k);
    return k;
  }
  string Pair(string was) {
    string[] w = was.Split('+');
    string a, b;
    do {
      a = Couch.EACH[rnd.Next(Couch.EACH.Length)];
      b = Chance(0.2) ? a : Couch.EACH[rnd.Next(Couch.EACH.Length)];
    } while (Array.IndexOf(w, a) >= 0 || Array.IndexOf(w, b) >= 0);
    return "own:" + a + "+" + b;
  }

  // ---------- without a seat ----------
  void Pose(string p) {
    if (p == "hang" && Shallow) p = "belly";
    poses = p;
    poseAt = K.tNow + Rnd(200, 420);
    Buddy a = Chance(0.5) ? K.A : K.B;
    foreach (Buddy b in Two) b.mvSit = p == "half" ? b == a ? "stand" : "dangle" : p;
  }
  // after a few minutes he sits there in another way
  void Shuffle(double t) {
    if (t < poseAt || c != null) return;
    poseAt = t + Rnd(200, 420);
    bool put = byHand;
    if (Close && !put && Both) {
      Pose(Other(POSES, poses));
      foreach (Buddy b in Two) Again3(b);
      return;
    }
    foreach (Buddy b in Two)
      if (Ready(b) && b.bare) {
        string[] can = put ? new string[] { "dangle", "belly" } : new string[] { "dangle", "belly", "stand", "hang" };
        b.mvSit = Other(can, b.mvSit ?? "dangle");
        Again3(b);
        break;
      }
  }
  void Again3(Buddy b) {
    if (b.OnEdge && b.Is("movie") && !b.Cutting && b.mvRun == null) {
      Buddy z = b;
      K.At(b, delegate {
        z.mvDo = null;
        z.Do("movie", 0, z.MovieLife());
      });
    }
  }
  // a line with the couch in it fits only the couch
  public bool Odd(string t) {
    return On && (c == null || c.kind != "couch") && !(phase == "come" && c == null && seatKind == "couch")
        && t != null && t.IndexOf("couch", StringComparison.OrdinalIgnoreCase) >= 0;
  }

  // ---------- another seat, once, in a long film ----------
  void Change(double t) {
    if (changeAt < 0) changeAt = onAt + Rnd(1900, 3400);
    if (changed || t < changeAt || c == null || byHand || Quiet || !Both || Big != null || t < K.BigDue
        || !K.BigRested(t))
      return;
    changed = true;
    Big = "mv.change";
    bigFrom = t;
    Give("change");
    nextBit = t + Rnd(40, 70);
  }
  public void NewSeat() {
    if (c == null) return;
    if (lent.Count > 0) {
      Couch was = c;
      c = null;
      ToysBack();
      c = was;
    }
    string k = next3 ?? Tonight(false);
    next3 = null;
    c.Be(k);
    Fit(c);
    c.slack = 0;
    c.pop = Math.Max(c.pop, 0.5f);
    c.duck = c.blanket = c.sheet = 0;
    c.up = 0.3f;
    c.tilt = 0;
    Toys(c);
    c.Puffs(14, 26);
    K.Log("movie seat " + c.Name);
    K.Tell("movieseat", c.Name, 0);
  }
  string next3;

  // ---------- once a frame: what hangs swings ----------
  float sway = 0;
  public void Push(float a) { sway = Math.Min(7, sway + a); }
  void Hanging(double t, float dt) {
    if (c == null) {
      K.A.mvTilt = K.B.mvTilt = 0;
      return;
    }
    float want = phase == "sit" ? 0 : 1;
    if (phase != "come" || c.up >= 1) c.slack += Math.Max(-dt * 1.5f, Math.Min(dt * 4, want - c.slack));
    if (phase == "sit") {
      sway += (1.6f - sway) * Math.Min(1, dt * 0.25f);
      c.tilt = c.Hangs ? sway * (1 - c.slack) * (float)Math.Sin(t * 1.9) : 0;
    }
    foreach (Buddy b in Two) b.mvTilt = b.OnEdge && !b.bare && phase == "sit" ? (float)Math.Round(c.tilt) : 0;
  }
  // his place on a seat that is turned a little around its hooks
  void Swung(Buddy b, ref float x, ref float y) {
    if (b.bare || c == null || b.mvTilt == 0) return;
    double a = b.mvTilt * Math.PI / 180;
    float rx = x - c.x, ry = y - c.y - c.HighAt(Side(b) * Couch.SIT + b.mvX) * b.u, co = (float)Math.Cos(a), si =
        (float)Math.Sin(a);
    x += rx * co - ry * si - rx;
    y += rx * si + ry * co - ry;
  }
}

partial class Buddy {
  // how he sits on the bare edge; how far he hangs under it (u); the seat swings and he with it (degrees)
  public string mvSit;
  public float mvDip, mvTilt;
  const float DIP = 9.6f;
  string MvWay {
    get {
      if (!bare && Mv.c != null) return Mv.c.Pose();
      string k = mvSit ?? "dangle";
      if (k == "lean" || k == "hang" && Mv.Shallow) k = "dangle";
      return k;
    }
  }
  bool Leans { get { return bare && mvSit == "lean" && Mv.Close && K.Other(this).mvSit == "lean"; } }
  void Sitting(string k) {
    P.loaf = k == "belly" || k == "loaf" ? 1 : 0;
    P.dangle = k == "dangle" || k == "hang" ? 1 : 0;
    P.sit = k == "sit" ? 1 : 0;
  }
  // the part of it that has to be done in every frame
  void MvPose(float ph) {
    string k = MvWay;
    float t = (float)(Now % 1000);
    if (k == "belly") {
      P.kick = 1;
      P.turn = 40;
      HandsTo(0, -4.4f, 9.0f);
      P.q = -0.13f + 0.012f * Sin2(t * 1.3 + ph);
    } else if (k == "hang") {
      bool up = Sin2(t * 0.31 + ph) > 0.55f;
      mvDip += ((up ? 6.6f : DIP + 0.25f * Sin2(t * 1.4 + ph)) - mvDip) * Math.Min(1, K.dtNow * 5);
      Paws();
      P.turn = 4;
      P.lean = 2.2f * Sin2(t * 1.2 + ph);
      P.tuck = up ? 0.7f : 0;
      if (up) P.eyes = "big";
    } else if (k == "stand") {
      P.a0 = Sin2(t * 0.23 + ph) > 0.4f ? 0.6f : 0;
      P.f0 = P.a0 * 3;
    }
    if (Leans) {
      P.lean = 5 + 0.6f * Sin2(t * 0.9);
      mvX += (-Mside * 1.0f - mvX) * Math.Min(1, K.dtNow * 3);
    }
  }
  void Paws() {
    P.on0 = P.on1 = true;
    P.front = false;
    float y = Mv.Top + 0.2f * u;
    P.w0 = new PointF(X - dir * 7.4f * u, y);
    P.w1 = new PointF(X + dir * 7.4f * u, y);
  }
  // a little hop where he sits. A real one would end on the floor in full screen: there the edge and the floor are the same height
  double leapAt = -9;
  float leapH;
  void MvLeap(float h) {
    leapAt = Now;
    leapH = h * s;
    q.v += 3.2f;
  }
  public float MvUpNow() {
    float g = G(s), v = (float)Math.Sqrt(2 * g * leapH), e = (float)(Now - leapAt);
    if (e < 0 || e > 2 * v / g) return 0;
    return v * e - g * e * e / 2;
  }
  // both arms, and up over the edge
  IEnumerator MvHeave() {
    if (mvDip < 0.5f) {
      mvDip = 0;
      yield break;
    }
    float d0 = mvDip;
    P.eyes = "strain";
    P.ly = -1;
    yield return For(0.18, delegate(float k) {
      mvDip = d0 + 0.8f * k;
      Paws();
      P.q = -0.1f * k;
    });
    d0 = mvDip;
    q.v += 4;
    flail = 0.7f;
    yield return For(0.42, delegate(float k) {
      mvDip = Lerp(d0, -1.4f, Ease(k));
      Paws();
      P.tuck = 0.8f * (1 - k);
      P.lean = 8 * Sin2(k * 6.28);
    });
    P.on0 = P.on1 = false;
    P.lean = P.tuck = P.q = 0;
    P.eyes = null;
    yield return For(0.12, delegate(float k) { mvDip = -1.4f * (1 - k); });
    mvDip = 0;
    q.v -= 4;
  }
  IEnumerator MvLower() {
    P.eyes = "sly";
    yield return 0.3f;
    P.eyes = "big";
    flail = 0.5f;
    yield return For(0.45, delegate(float k) {
      mvDip = DIP * Ease(k);
      Paws();
    });
    q.v += 5;
    P.eyes = null;
  }

  // ---------- up to the bare edge ----------
  public IEnumerator MovieUp(float wait) {
    Movie m = Mv;
    float high = Y - m.Top;
    bool far = mon.All != m.Where || surf == "win";
    string way = far || m.how != "edge" ? "balloon" : m.forceHow
        ?? (high < 150 * u && Chance(0.45) ? "jump" : Chance(0.5) ? "climb" : "glide");
    if (way != "jump" && way != "climb" && way != "glide" || high < 14 * u) {
      yield return MovieFloat(wait);
      yield break;
    }
    if (wait > 0) yield return wait;
    if (!OnSurf || !m.On) yield break;
    m.PlanFor(this);
    P.turn = 14;
    LookAt(m.Seat(this), m.Top, false);
    P.eyes = "big";
    yield return 0.6f;
    if (!m.Quiet) {
      if (K.Other(this).OnEdge) SayV("mv.wait");
      else if (wait == 0) SayV("mv.bare");
    }
    P.eyes = null;
    yield return StandUp();
    if (!OnSurf || !m.Up(this)) yield break;
    float gx = Cl(m.Seat(this), mon.Min, mon.Max);
    if (Math.Abs(gx - X) > 4 * u) yield return Go(gx, Math.Abs(gx - X) > 600 * s ? "run" : "trot");
    if (surf != "ground" || !m.Up(this)) yield break;
    P.turn = 6;
    P.ly = -1;
    double t0;
    float x0 = X, y0 = Y;
    if (way == "climb") {
      // the hook goes up, a pull to see whether it holds, then hand over hand
      P.a1 = 1.6f;
      q.v -= 3;
      yield return 0.3f;
      P.a1 = 2.4f;
      q.v += 4;
      t0 = Now;
      V h;
      while (Now - t0 < 0.45) {
        h = Hand(1);
        float k = Ease((float)((Now - t0) / 0.45));
        K.Box.Line(mon, h.x, h.y, Lerp(h.x, m.Seat(this), k), Lerp(h.y, m.Top, k), 0, CORD);
        if (!m.Up(this)) yield break;
        yield return null;
      }
      t0 = Now;
      while (Now - t0 < 0.5) {
        h = Hand(1);
        K.Box.Line(mon, h.x, h.y, m.Seat(this), m.Top, 0, CORD);
        P.lean = -6 * Sin2((Now - t0) * 12.6);
        if (!m.Up(this)) yield break;
        yield return null;
      }
      P.lean = 0;
      Lift();
      int n = 0;
      float y1 = m.Top + DIP * u;
      P.turn = 4;
      while (Y > y1 + 1) {
        float a = Y, b = Math.Max(y1, Y - 5.2f * u);
        t0 = Now;
        bool left = n++ % 2 == 0;
        while (Now - t0 < 0.23) {
          if (!m.Up(this)) {
            P.on0 = P.on1 = false;
            Fall(null);
            yield break;
          }
          float k = Ease((float)((Now - t0) / 0.23)), xx = m.Seat(this);
          X = xx + 0.5f * u * Sin2(Now * 5);
          Y = Lerp(a, b, k);
          K.Box.Line(mon, xx, m.Top, xx, mon.ground - 2, 0, CORD);
          P.on0 = P.on1 = true;
          float g0 = Y - (left ? 11 : 7.5f) * u + (left ? 0 : (b - a) * 0), g1 = Y - (left ? 7.5f : 11) * u;
          P.w0 = new PointF(xx - 1.2f * u * dir, g0);
          P.w1 = new PointF(xx + 1.2f * u * dir, g1);
          P.front = false;
          P.lean = (left ? 5 : -5) * Sin2(k * 3.14159);
          P.tuck = 0.5f;
          P.ly = -1;
          yield return null;
        }
        if (n % 7 == 0) { P.sweat = true; }
      }
      P.sweat = false;
      P.tuck = 0;
      P.lean = 0;
      if (!m.Up(this)) {
        P.on0 = P.on1 = false;
        Fall(null);
        yield break;
      }
      MvSeat(m.c);
      mvDip = DIP;
      Paws();
    } else if (way == "jump") {
      // down, down, and up to the edge with both paws
      P.eyes = "strain";
      P.q = -0.16f;
      P.hip = 1.6f;
      yield return 0.35f;
      P.q = -0.08f;
      yield return 0.12f;
      P.q = -0.26f;
      P.hip = 1;
      yield return 0.35f;
      if (!m.Up(this)) yield break;
      P.q = 0.2f;
      P.hip = 3;
      P.eyes = "big";
      q.v += 9;
      P.a0 = P.a1 = 2.4f;
      Lift();
      for (int i = -2; i < 3; i++) if (i != 0) K.Puff(X + i * 2 * u, Y, i < 0 ? -1 : 1, s);
      float g = 1500 * s, y1 = m.Top + (DIP - 1.5f) * u, v = (float)Math.Sqrt(2 * g * Math.Max(1, y0 - y1)), T =
          v / g;
      t0 = Now;
      while (Now - t0 < T) {
        if (!m.Up(this)) {
          Fall(null);
          yield break;
        }
        float e = (float)(Now - t0);
        X = Lerp(x0, m.Seat(this), e / T);
        Y = y0 - v * e + g * e * e / 2;
        P.tuck = -0.2f;
        P.ly = -1;
        yield return null;
      }
      P.a0 = P.a1 = P.q = P.tuck = 0;
      MvSeat(m.c);
      mvDip = DIP - 1.5f;
      q.v += 3;
      Paws();
    } else {
      // an umbrella, and the wind takes him along
      P.h1 = "umbrella";
      P.amt = 0;
      P.a1 = 2.4f;
      yield return For(0.25, delegate(float k) { P.amt = Ease(k); });
      P.eyes = "big";
      yield return 0.35f;
      if (surf != "ground" || !m.Up(this)) {
        P.h1 = null;
        yield break;
      }
      Lift();
      float T = Cl((y0 - m.Top) / (170 * s), 1.6f, 6), side = Chance(0.5) ? 1 : -1;
      t0 = Now;
      double leaf = 0;
      P.eyes = "happy";
      while (Now - t0 < T) {
        if (!m.Up(this)) {
          P.h1 = null;
          Fall(null);
          yield break;
        }
        float k = (float)((Now - t0) / T), w = (1 - k) * Math.Min(1, k * 5);
        X = Cl(Lerp(x0, m.Seat(this), Ease(k)) + side * 17 * u * w * Sin2(k * 9), mon.scr.Left + 9 * u,
            mon.scr.Right - 9 * u);
        Y = Lerp(y0, m.Top - 5 * u * Sin2(k * 3.14159), Ease(k));
        P.lean = 13 * w * Sin2(k * 9 + 1.4);
        P.a1 = 2.4f;
        P.ly = -0.6f;
        P.splay = 0.3f;
        if (Now > leaf) {
          leaf = Now + 0.16;
          PFx f = K.Fx("speed", X + Rnd(-9, 9) * u, Y + 3 * u);
          f.vy = -260 * s;
          f.life = 0.35f;
        }
        yield return null;
      }
      P.lean = P.splay = 0;
      if (!m.Up(this)) {
        P.h1 = null;
        Fall(null);
        yield break;
      }
      MvSeat(m.c);
      P.h1 = "umbrella";
      P.amt = 1;
      P.a1 = 2.4f;
      yield return For(0.25, delegate(float k) { P.amt = 1 - k; });
      P.h1 = null;
      P.a1 = 0;
    }
    if (mvDip > 0.5f && MvWay != "hang") yield return MvHeave();
    if (!OnEdge) yield break;
    yield return MvDownOn();
    if (!OnEdge) yield break;
    P.eyes = "happy";
    yield return 0.6f;
    if (!m.Quiet && m.Sitting > 1) SayV("mv.join", 2);
    P.eyes = null;
    yield return 0.4f;
  }
  static readonly Color CORD = Ink.H("#E3BE86");
}
