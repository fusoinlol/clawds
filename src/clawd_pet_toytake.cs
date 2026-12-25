// Clawd the desktop pet, the toy box: they take things out of the open bar themselves. Not every time: about every third time that somebody is close.
//   TakeStep        the bar is open: is somebody close, does he feel like it, and what does he want    (ToyBox)
//   MayTake         every moment of it: the owner goes first. What the mouse is on, or what he has in his hand, is his
//   FromBar         looks at it, wants it, gets there (from the side, from the top, head first), pulls, has it, plays    (Buddy)
//   Heavy           the green one is not for taking: a look, a knock, a try, too heavy
//   TugToo          the other one wants the same thing: both pull, one of them sits down
//   GiveBack        the owner clicks its empty place: he puts it back
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class ToyBox {
  // how often somebody who is close wants something; so many of the things that lie about are out because of them
  public const double TAKES = 0.38;
  public const int OWN = 3;
  // takeP, takeOnly, takeWay: for the tests
  public Buddy takeBy;
  public BarSlot takeS;
  public bool pulling;
  bool takeAsked, takeAgain;
  double takeAt = -9, openAt = -9;
  Buddy takeWho;
  readonly bool[] took = new bool[2];
  public double takeP = TAKES;
  public string takeOnly, takeWay;
  public int takeOne;
  // the bar waits with closing until he has it out, but not for ever
  public bool TakeHolds { get { return takeBy != null && takeS != null && now - usedAt < 15; } }
  // beside it, on top of it, or a few steps away with nothing in between
  public bool CloseTo(Buddy b) {
    if (!b.Out || b.away || b.mon != mon || !OpenOn(b.mon)) return false;
    if (On(b)) return true;
    if (b.surf != "ground") return false;
    int d = SideNow(b);
    if (d == 0) return false;
    float end = d < 0 ? bar.x : bar.x + bar.w;
    if (Math.Abs(end - b.X) > 70 * b.u) return false;
    float l = Math.Min(end, b.X), r = Math.Max(end, b.X);
    Buddy o = K.Other(b);
    if (o.Out && !o.away && o.mon == b.mon && o.surf == "ground" && o.X > l && o.X < r) return false;
    foreach (ToyItem it in items)
      if (it.mon == mon && it.Free && it.b.High > bar.Top - 2 * b.u && it.b.x > l && it.b.x < r) return false;
    return true;
  }
  public static float SlotX(BarSlot s) { return s.cell.X + s.cell.Width / 2; }
  // the owner goes first
  public bool ForOwner(BarSlot s) {
    if (drag != null && drag.d == s.d) return true;
    if (bar.over == s.d.n) return true;
    PointF c = K.cur;
    return bar.Panel.Contains(c) && !K.PanelUp && c.X > s.cell.X - 3 && c.X < s.cell.Right + 3;
  }
  public bool MayTake(Buddy b, BarSlot s) {
    return bar.open && takeBy == b && takeS == s && !s.gone && !ForOwner(s) && Carried == null && guest == null
        && !K.Leaving && (s.d.n == "nuke" || items.Count < MAX);
  }
  static double Likes(Buddy b, string n) {
    if (b.who == 1)
      switch (n) {
        case "ball":
          return 3;
        case "kite":
        case "jet":
        case "car":
        case "duck":
          return 2;
        case "nuke":
          return 0.7;
        case "guitar":
        case "plant":
          return 0.6;
        default:
          return 1;
      }
    switch (n) {
      case "cake":
        return 4;
      case "blanket":
        return 2.6;
      case "guitar":
      case "plant":
      case "rod":
        return 2;
      case "nuke":
        return 0.7;
      case "jet":
      case "board":
        return 0.5;
      default:
        return 1;
    }
  }
  public static bool Loves(Buddy b, string n) { return Likes(b, n) >= 2; }
  // what he has just played with does not tempt him
  bool Fresh1(string n) {
    foreach (KeyValuePair<string, double> d in done)
      if (now - d.Value < 2700 && d.Key.StartsWith(n + ".")) return false;
    return true;
  }
  BarSlot Tempts(Buddy b) {
    if (takeOnly != null) {
      foreach (BarSlot s in bar.slots) if (s.d.n == takeOnly && !s.gone) return s;
      return null;
    }
    double sum = 0;
    List<double> w = new List<double>();
    foreach (BarSlot s in bar.slots) {
      double v = s.gone || ForOwner(s) || !Fresh1(s.d.n) ? 0 : Likes(b, s.d.n);
      if (s.d.n == "nuke" && !K.Ready("toy.bar.heavy", 3000)) v = 0;
      float far = Math.Abs(SlotX(s) - b.X) / b.u;
      v *= far < 45 ? 3 : far < 90 ? 1.2 : far < 140 ? 0.35 : 0;
      w.Add(v);
      sum += v;
    }
    if (sum <= 0) return null;
    double r = R.NextDouble() * sum;
    for (int i = 0; i < w.Count; i++) {
      r -= w[i];
      if (r < 0 && w[i] > 0) return bar.slots[i];
    }
    return null;
  }
  bool CanTake(Buddy b) {
    return CloseTo(b) && AtEase(b) && (!b.crossing || On(b)) && !b.Scooting && !K.HandOn(b) && b.next == null
        && b.bub == null && !took[b.who - 1] && Can(b);
  }
  void TakeStep() {
    if (takeBy != null && (!takeBy.Is("toy") || !bar.Up)) TakeOver();
    if (!bar.open) {
      takeAsked = takeAgain = false;
      took[0] = took[1] = false;
      takeAt = -9;
      takeWho = null;
      openAt = now;
      return;
    }
    if (takeBy != null || bar.rise.x < 0.99f || now - openAt < 1.1 || drag != null || Carried != null || canPress
        || guest != null || K.duo != null || K.Leaving || boom != null || items.Count >= MAX)
      return;
    // the first moment that somebody is close: does he want something this time?
    if (!takeAsked) {
      if (now - usedAt > 6.5 || !CanTake(K.A) && !CanTake(K.B)) return;
      takeAsked = true;
      K.Log("toy bar: somebody is close");
      if (!Chance(takeP)) return;
      int own = 0;
      foreach (ToyItem it in items) if (it.own) own++;
      if (own >= OWN) return;
      bool a = CanTake(K.A), b = CanTake(K.B);
      takeWho = takeOne > 0 ? K.Who(takeOne) : a && (!b || Chance(0.5)) ? K.A : K.B;
      takeAt = now + Rnd(0.2, 1.6);
      takeAgain = Chance(0.16);
      return;
    }
    if (takeAt < 0 || now < takeAt || takeWho == null) return;
    Buddy w = takeWho;
    if (now - usedAt > 9) {
      takeAt = -9;
      return;
    }
    if (!CanTake(w)) return;
    takeAt = -9;
    if (takeOne > 0) takeAgain = false;
    BarSlot s = Tempts(w);
    if (s == null) return;
    Begin1(w, s);
  }
  void Begin1(Buddy w, BarSlot s) {
    took[w.who - 1] = true;
    takeBy = w;
    takeS = s;
    pulling = false;
    K.Log("toy wanted " + s.d.n + " by " + w.who);
    K.Used("toy.bar.sit");
    K.MyTurn(w);
    w.Do("toy", 1, s.d.n == "nuke" ? w.Heavy(s) : w.FromBar(s, Way(w, s)));
    K.MyTurn(null);
  }
  // 0 = from the side, 1 = from the top, 2 = head first
  int Way(Buddy b, BarSlot s) {
    if (takeWay != null) return takeWay == "side" ? 0 : takeWay == "top" ? 1 : 2;
    int i = bar.slots.IndexOf(s);
    if (i < 2 && !On(b) && SideNow(b) < 0 && HasFloor(b, -1)) return 0;
    return Chance(b.who == 1 ? 0.4 : 0.22) ? 2 : 1;
  }
  // it is over, one way or the other. Now and then the other one has seen it and wants something too, but never the same
  public void TakeOver() {
    if (takeS != null) takeS.pull = 0;
    Buddy was = takeBy;
    takeBy = null;
    takeS = null;
    pulling = false;
    if (was != null && takeAgain && bar.open) {
      takeAgain = false;
      takeWho = K.Other(was);
      takeAt = now + Rnd(0.6, 1.5);
    }
  }
  // out of the bar and into his paws, from the place where it is seen just now
  public ToyItem TakeOut(Buddy b, BarSlot s, string how) {
    if (!MayTake(b, s) || Find(s.d.n) != null) return null;
    ToyItem it = Lift1(s);
    it.own = true;
    it.fresh = false;
    it.handed = now;
    it.more = 0;
    Born(it);
    s.pull = 0;
    InPaw(it, b, "arms");
    K.Log("toy took " + it.n + " by " + b.who + " " + how);
    TakeOver();
    return it;
  }
  // he does not like it after all: back to its place
  public bool PutBack(ToyItem it) {
    if (!bar.open || it.by == null) return false;
    Back(it);
    return true;
  }
  // the owner clicks the empty place of something that one of them has only just taken: he can have it
  bool WantsBack(ToyItem it) {
    Buddy b = it.by;
    if (b == null || !it.own || now - it.outSince > 25 || !b.Is("toy") || b.mon != mon || !On(b)
        && !(b.surf == "ground" && SideNow(b) != 0
        && Math.Abs((SideNow(b) < 0 ? bar.x : bar.x + bar.w) - b.X) < 60 * b.u))
      return false;
    K.MyTurn(b);
    b.Do("toy", 1, b.GiveBack(it));
    InPaw(it, b, "arms");
    K.MyTurn(null);
    K.Log("toy given back " + it.n + " by " + b.who);
    return true;
  }
}

partial class Buddy {
  bool MyPick(BarSlot s) { return Bx.MayTake(this, s); }
  void EyesTo(BarSlot s) {
    float x = ToyBox.SlotX(s), y = Bx.bar.Top + Bx.bar.h * 0.45f;
    P.lx = Cl((x - X) / (40 * u), -1, 1);
    P.ly = Cl((y - Centre.y) / (22 * u), -1, 1);
  }
  // the owner is quicker, or he points at it: his paws are off it at once
  IEnumerator Yours(BarSlot s, bool said) {
    bool owner1 = Bx.bar.open && (s.gone || Bx.ForOwner(s));
    s.pull = 0;
    if (Bx.takeBy == this) Bx.TakeOver();
    P.hip = 3;
    P.q = 0;
    P.lean = 0;
    P.dy = 0;
    P.over = null;
    DryArms();
    P.eyes = "big";
    q.v += 3;
    yield return 0.35f;
    if (owner1) {
      LookCursor(false);
      if (said || Chance(0.5)) SayV("toy.bar.yours");
      yield return 1.5f;
    } else {
      P.eyes = "sad";
      if (said && Chance(0.6)) SayV("toy.bar.shut");
      yield return 1.2f;
    }
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // he gets there. false (Bx.takeBy is not him any more) when something has come in between
  IEnumerator GetTo(BarSlot s, int way) {
    if (way == 0) {
      float x = Bx.StandX(this, -1);
      if (Math.Abs(x - X) > 1.5f * u) yield return Go(x, "trot");
      if (surf == "ground") {
        dir = 1;
        P.turn = 50;
      }
      yield break;
    }
    if (!Atop) {
      yield return JumpUp("trot", true);
      if (!Atop) yield break;
      yield return 0.12f;
    }
    float to = Cl(ToyBox.SlotX(s), spanL, spanR);
    if (Math.Abs(to - X) > 1.5f * u) {
      P.eyes = null;
      yield return Go(to, Math.Abs(to - X) > 45 * u ? "run" : "trot");
    }
  }
  bool At1(BarSlot s, int way) {
    return way == 0 ? surf == "ground" && Math.Abs(X - Bx.StandX(this, -1)) < 4 * u : Atop
        && Math.Abs(X - Cl(ToyBox.SlotX(s), spanL, spanR)) < 5 * u;
  }
  // how he stands while he pulls: k = 0..1 how far down he is
  void Bend(BarSlot s, int way, float k, float t) {
    if (way == 0) {
      P.turn = 50;
      P.lean = 12 * k;
      P.a0 = 0.5f;
      P.a1 = 0.7f;
      P.f0 = P.f1 = 3;
      P.bx = 0;
      P.eyes = "strain";
      return;
    }
    if (way == 1) {
      P.turn = 10;
      P.hip = 3 - 1.7f * k;
      P.lean = 7 * k;
      P.a0 = P.a1 = -0.9f * k;
      P.f0 = P.f1 = 2.4f * k;
      P.ly = 1;
      P.eyes = "strain";
      return;
    }
    P.turn = 30;
    P.lean = 146 * k;
    P.dy = -5.5f * k;
    P.a0 = P.a1 = 2.2f * k;
    P.f0 = P.f1 = 0.6f;
    P.eyes = null;
    P.ly = 1;
    P.bx = 0.5f * Sin2(t * 13) * k;
  }
  public IEnumerator FromBar(BarSlot s, int way) {
    toyNow = null;
    ToyBar r = Bx.bar;
    string n = s.d.n;
    bool said = false;
    try {
      if (Low3 && !Atop) yield return StandUp();
      if (!MyPick(s)) {
        yield return Yours(s, false);
        yield break;
      }
      // he has seen it
      if (!Low3) {
        dir = ToyBox.SlotX(s) > X ? 1 : -1;
        P.turn = 30;
      }
      P.eyes = "big";
      double t0 = Now;
      bool ask = Chance(0.14), word = false;
      double sec = ask ? 2.3 : Rnd(1.1, 1.6);
      while (Now - t0 < sec && MyPick(s)) {
        float e = (float)(Now - t0);
        if (ask && e > 0.7) {
          LookCursor(false);
          P.a1 = 1.5f;
        } else EyesTo(s);
        if (!word && e > 0.45) {
          word = true;
          said = ask ? SayV("toy.bar.ask") : Chance(0.7)
              && SayV(ToyBox.Loves(this, n) && Chance(0.5) ? "toy.bar.love" : "toy.bar.want");
        }
        if (e > 0.6 && !ask) P.eyes = who == 1 ? "star" : "sly";
        yield return null;
      }
      P.eyes = null;
      P.a1 = 0;
      P.lx = P.ly = 0;
      if (!MyPick(s)) {
        yield return Yours(s, said);
        yield break;
      }
      yield return GetTo(s, way);
      if (!MyPick(s) || !At1(s, way)) {
        yield return Yours(s, said);
        yield break;
      }
      // paws on it, and pull: twice it only comes a little way, then it is out
      Walkish();
      goalX = float.NaN;
      P.hz = 6;
      t0 = Now;
      bool caught = false;
      float e2 = r.e, full = Math.Min(r.h * 0.75f, 13 * u);
      double T = way == 2 ? 2.3 : 1.7;
      Buddy o = K.Other(this);
      bool both = false;
      Bx.pulling = true;
      while (true) {
        float e = (float)(Now - t0), k = Ease(Math.Min(1, e / (way == 2 ? 0.45f : 0.25f)));
        if (!MyPick(s) || !At1(s, way)) {
          yield return Yours(s, true);
          yield break;
        }
        Bend(s, way, k, e);
        float p = (float)((e - 0.4) / (T - 0.4));
        float up = p < 0 ? 0 : p < 0.36f ? 3 * e2 * (float)Math.Sin(p / 0.36 * 3.1416) : p < 0.7f
            ? 5 * e2 * (float)Math.Sin((p - 0.36) / 0.34 * 3.1416) : full * Ease((p - 0.7f) / 0.3f);
        s.pull = Math.Max(0.01f, up);
        if (p > 0 && p < 0.7f) s.tip.v += (way == 0 ? -1 : Sin2(e * 21)) * 260 * K.dtNow;
        if (!caught && e > 0.5 && Math.Abs(K.cur.X - X) < 50 * u && Math.Abs(K.cur.Y - Centre.y) < 45 * u
            && Chance(0.02)) {
          caught = true;
          P.eyes = "big";
          for (double t1 = Now; Now - t1 < 0.9 && MyPick(s);) {
            LookCursor(false);
            P.eyes = "big";
            if (bub == null) SayV("toy.bar.caught");
            yield return null;
          }
          t0 += 0.9;
          continue;
        }
        if (!both && p > 0.36f && way == 1 && Bx.On(o) && o.Free && !o.Asleep && Math.Abs(o.X - X) < 90 * u
            && K.Ready("toy.bar.both", 1800) && Chance(0.3)) {
          both = true;
          K.Used("toy.bar.both");
          double t2 = Now;
          K.MyTurn(o);
          o.Do("toy", 1, o.TugToo(this, s));
          K.MyTurn(this);
          while (o.Is("toy") && Now - t2 < 5 && MyPick(s) && At1(s, way)) {
            float f = (float)(Now - t2);
            Bend(s, 1, 1, f);
            s.pull = (3 + 2 * Sin2(f * 5)) * e2;
            s.tip.v += Sin2(f * 7) * 300 * K.dtNow;
            yield return null;
          }
          t0 = Now - 0.4 - 0.7 * (T - 0.4);
          continue;
        }
        both = both || p > 0.36f;
        if (p >= 1) break;
        yield return null;
      }
      ToyItem it = Bx.TakeOut(this, s, way == 0 ? "side" : way == 1 ? "top" : "head");
      if (it == null) {
        yield return Yours(s, true);
        yield break;
      }
      // there it is
      toyNow = it;
      P.hip = 3;
      P.dy = 0;
      P.bx = 0;
      P.over = null;
      P.hz = 5;
      P.ly = 0;
      bool flop = way != 2 && Chance(0.16);
      if (flop) {
        P.eyes = "x";
        P.lean = -16;
        Holds("arms");
        q.v -= 9;
        hip.v -= 40;
        P.loaf = 1;
        P.turn = 14;
        K.Dust(X, Y, 5, this.s);
        yield return 0.9f;
        if (!Has(it)) yield break;
        SayV("toy.bar.oops");
        P.eyes = "big";
        yield return 1.7f;
        P.loaf = 0;
        P.lean = 0;
        q.v += 4;
        yield return 0.3f;
      } else {
        P.lean = way == 0 ? -7 : 0;
        P.turn = 24;
        Holds("arms");
        q.v += 4;
        yield return 0.3f;
        P.lean = 0;
      }
      if (!Has(it)) yield break;
      Holds("arms");
      P.eyes = who == 1 ? "star" : "happy";
      P.ly = 0.5f;
      yield return 0.3f;
      if (!flop) SayV("toy.bar.got", 1);
      yield return 1.7f;
      P.eyes = null;
      P.ly = 0;
      if (!Has(it)) yield break;
      if (!ToyBox.Loves(this, n) && Bx.bar.open && Chance(0.09)) {
        P.ly = 0.8f;
        P.eyes = "sly";
        yield return 0.9f;
        if (!Has(it)) yield break;
        SayV("toy.bar.nah");
        P.eyes = null;
        yield return 1.2f;
        if (Has(it) && At1(s, way) && !Bx.ForOwner(s) && Bx.PutBack(it)) {
          toyNow = null;
          DryArms();
          q.v -= 3;
          P.ly = 0;
          yield return 0.8f;
          yield break;
        }
        P.ly = 0;
        if (!Has(it)) yield break;
      }
      if (surf == "win") {
        yield return DownWith(it);
        if (surf != "ground") yield break;
        Holds("arms");
      }
      if (!Has(it)) yield break;
      yield return Bx.Begin(this, it);
    } finally {
      if (Bx.takeBy == this) Bx.TakeOver();
    }
  }
  // the green one: he looks, he knocks, he tries. It does not move
  public IEnumerator Heavy(BarSlot s) {
    toyNow = null;
    try {
      if (Low3 && !Atop) yield return StandUp();
      if (!MyPick(s)) {
        yield return Yours(s, false);
        yield break;
      }
      dir = ToyBox.SlotX(s) > X ? 1 : -1;
      P.turn = 30;
      P.eyes = "big";
      for (double t1 = Now; Now - t1 < 1.1; ) {
        EyesTo(s);
        yield return null;
      }
      P.eyes = null;
      P.lx = P.ly = 0;
      yield return GetTo(s, 1);
      if (!MyPick(s) || !At1(s, 1)) {
        yield return Yours(s, false);
        yield break;
      }
      Bx.pulling = true;
      Walkish();
      for (int i = 0; i < 3; i++) {
        P.turn = 10;
        P.hip = 1.8f;
        P.ly = 1;
        P.a1 = -0.9f;
        P.f1 = 2;
        yield return 0.13f;
        if (!MyPick(s) || !At1(s, 1)) {
          yield return Yours(s, true);
          yield break;
        }
        s.tip.v += 45;
        P.a1 = 0.2f;
        yield return 0.2f;
      }
      yield return 0.4f;
      double t0 = Now;
      while (Now - t0 < 2.2) {
        if (!MyPick(s) || !At1(s, 1)) {
          yield return Yours(s, true);
          yield break;
        }
        float e = (float)(Now - t0);
        Bend(s, 1, 1, e);
        P.sweat = e > 1;
        P.bx = 0.4f * Sin2(e * 40);
        s.pull = Sin2(e * 34) > 0.6f ? Bx.bar.e : 0.01f;
        yield return null;
      }
      s.pull = 0;
      Bx.pulling = false;
      Bx.TakeOver();
      K.Used("toy.bar.heavy");
      K.Log("toy too heavy " + who);
      P.hip = 3;
      P.lean = P.bx = P.ly = 0;
      DryArms();
      q.v += 4;
      P.puff = true;
      yield return 0.6f;
      SayV("toy.bar.heavy");
      yield return 2.2f;
      P.sweat = P.puff = false;
      P.eyes = null;
    } finally {
      P.sweat = P.puff = false;
      if (Bx.takeBy == this) Bx.TakeOver();
    }
  }
  // he wants the same thing. He comes along the edge, pulls as well, and in the end he sits there with nothing
  public IEnumerator TugToo(Buddy h, BarSlot s) {
    toyNow = null;
    Walkish();
    int d = X < h.X ? -1 : 1;
    float to = h.X + d * 14 * u;
    if (to < spanL || to > spanR) {
      d = -d;
      to = h.X + d * 14 * u;
    }
    if (Math.Abs(to - X) > 2 * u) yield return Go(to, "run");
    if (!Atop) yield break;
    dir = -d;
    P.turn = 40;
    double t0 = Now;
    bool said = false;
    while (Now - t0 < 1.9 && Bx.takeS == s && Bx.takeBy == h && Atop) {
      float e = (float)(Now - t0);
      P.hip = 1.5f;
      P.lean = -6 + 5 * Sin2(e * 5);
      P.a0 = P.a1 = -0.3f;
      P.f0 = P.f1 = 3;
      P.eyes = "strain";
      if (!said && e > 0.3) {
        said = true;
        SayV("toy.bar.mine");
      }
      yield return null;
    }
    P.hip = 3;
    P.lean = 0;
    DryArms();
    if (!Atop) yield break;
    P.loaf = 1;
    q.v -= 9;
    hip.v -= 35;
    P.eyes = "x";
    P.turn = 16;
    K.Dust(X, Y, 4, this.s);
    yield return 0.25f;
    act.prio = 0;
  }
  public IEnumerator GiveBack(ToyItem it) {
    toyNow = it;
    yield return null;
    Holds("arms");
    P.hip = 3;
    P.lean = P.dy = 0;
    if (Low3) Walkish();
    P.eyes = "sad";
    q.v += 2;
    for (double t0 = Now; Now - t0 < 0.5; ) {
      LookCursor(true);
      yield return null;
    }
    SayV("toy.bar.back");
    for (double t0 = Now; Now - t0 < 1.5 && Has(it); ) {
      LookCursor(true);
      P.a0 = P.a1 = 0.9f;
      yield return null;
    }
    if (Has(it)) Bx.PutBack(it);
    toyNow = null;
    DryArms();
    yield return 0.9f;
    P.eyes = null;
    P.lx = P.ly = 0;
  }
}
