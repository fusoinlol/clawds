// Clawd the desktop pet, the toy box: the upper edge of the open bar is floor that has come up. It is as solid as the
// chat box. It lifts whoever stands there and lets him down again, softly. From the floor beside it
// he jumps up onto it, goes along it behind what lies there and jumps down on the other side, at once, without waiting for it to close.
// He can be put down or thrown onto it and sits there if he likes. What the mouse points at stays free: he hops aside.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  public void LookNow() { ReadWins(); }
  // what he goes on with while the floor lifts him: small things, answers to the owner, and what he does in his seat
  public bool GoesUp(string n) {
    return n != "given" && n != "hello" && (SMALL.Contains(n) || ANSWER.Contains(n) || SEATED.Contains(n));
  }
  public bool SitsBy(string n) { return SMALL.Contains(n) || SEATED.Contains(n); }
  public void BarBetween() { if (talk != null) EndTalk("the toy bar"); }
  // While the box is open on his screen nothing big begins there: the owner is busy with the things. What was planned comes a little later.
  // (Only the fireworks do not wait: for them the box closes)
  void BoxWaits(double t) {
    bool a = A.Out && Box.OpenOn(A.mon), b = B.Out && Box.OpenOn(B.mon);
    if (!a && !b) return;
    if (pairNext != null && planned == null) {
      Box.Close();
      return;
    }
    bool had = pairNext != null || a && A.next != null || b && B.next != null;
    if (a) A.next = null;
    if (b) B.next = null;
    pairNext = null;
    A.standby = B.standby = false;
    if (had) {
      StageOff();
      Log("later: the toy box is open");
    }
    if (bigDue >= 0 && bigDue < t + 15) bigDue = t + Rnd(25, 50);
  }
  // he is up on the bar, and this needs the floor
  bool MustDown(Buddy b, string n) {
    return b.surf == "win" && (Box.On(b) ? n != "toy" && !SMALL.Contains(n) && !SEATED.Contains(n)
        : FLOOR.Contains(n));
  }
}

partial class ToyBar {
  // rider: somebody stands on it, then it goes up and down a little softer; apart: the name of the thing under the
  // mouse is drawn by itself, in front of him
  public bool rider, apart;
  public RectangleF NameRoom { get { return RectangleF.FromLTRB(x, Top - 46 * e / 2f, x + w, Top); } }
  public void Name(Graphics g) {
    System.Drawing.Drawing2D.SmoothingMode sm = g.SmoothingMode;
    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
    Label(g, e / 2f, Top);
    g.SmoothingMode = sm;
  }
}

partial class ToyBox {
  // how far from its end he stands on the floor beside it; how near to its end he goes on top (his own pixels)
  const float SIDE = 8.5f, INN = 5.5f;
  public bool OpenOn(Mon m) { return bar.open && (object)m != null && m == mon; }
  public bool Solid { get { return bar.open && bar.rise.x > 0.05f; } }
  public bool On(Buddy b) { return b.surf == "win" && b.winH == BoxWorld.BAR; }
  bool AnyUp {
    get {
      foreach (Buddy b in Two) if (On(b) || b.crossing && bar.Up && b.mon == mon) return true;
      return false;
    }
  }
  public float EndL(Buddy b) { return Math.Max(bar.x, mon.work.Left) + INN * b.u; }
  public float EndR(Buddy b) { return Math.Min(bar.x + bar.w, mon.work.Right) - INN * b.u; }
  // on the floor beside it, side = -1 left, 1 right. On a narrow screen there may be no floor left there
  public float StandX(Buddy b, int side) { return side < 0 ? bar.x - SIDE * b.u : bar.x + bar.w + SIDE * b.u; }
  public bool HasFloor(Buddy b, int side) {
    float x = StandX(b, side);
    return side < 0 ? x > mon.All.Min + 2 * b.u : x < mon.All.Max - 2 * b.u;
  }
  public int SideOf(float x) { return x < bar.x ? -1 : x > bar.x + bar.w ? 1 : 0; }
  // 3.2: his feet may slip in a little (EdgeStop)
  public int SideNow(Buddy b) {
    return b.X <= StandX(b, -1) + 3.2f * b.u ? -1 : b.X >= StandX(b, 1) - 3.2f * b.u ? 1 : 0;
  }
  public bool InZone(Buddy b, float x) {
    return OpenOn(b.mon) && x > StandX(b, -1) + 0.5f * b.u && x < StandX(b, 1) - 0.5f * b.u;
  }
  // the nearer end where there is floor to jump down to; 0 = there is none
  public int WayDown(Buddy b) {
    int d = b.X - bar.x < bar.x + bar.w - b.X ? -1 : 1;
    return HasFloor(b, d) ? d : HasFloor(b, -d) ? -d : 0;
  }

  // is the open bar between him and x? up = he would also like to go up there, when x is on top of it
  public bool Between(Buddy b, float x, bool up) {
    if (!OpenOn(b.mon) || !b.OnSurf || b.rolling || b.freeX || b.scripted || b == guest || float.IsNaN(x))
      return false;
    int to = SideOf(x);
    if (On(b)) return to != 0 && HasFloor(b, to);
    if (b.surf != "ground") return false;
    int at = SideNow(b);
    return at != 0 && (to == 0 ? up : to != at && HasFloor(b, to));
  }
  public bool InTheWay(Buddy b, float x, bool up) {
    return bar.open && !b.crossing && K.tNow > b.noOver && Between(b, x, up);
  }
  // he set out for x, and now everything is different: the bar has come up under him or in front of him, or it is gone
  public bool Anew(Buddy b, IntPtr on, float x, bool up) {
    return b.winH != on && (b.winH == BoxWorld.BAR || on == BoxWorld.BAR) || InTheWay(b, x, up);
  }
  // the same place while the bar is open: on top of it when it lies under it, else beside it. Where he has hopped aside for the mouse he stays
  public float FitX(Buddy b, float x) {
    if (!OpenOn(b.mon)) return x;
    int to = SideOf(x);
    if (to != 0 && HasFloor(b, to)) return to < 0 ? Math.Min(x, StandX(b, to)) : Math.Max(x, StandX(b, to));
    if (to == 0 && !float.IsNaN(b.asideX)) x = b.asideX;
    return Cl(x, EndL(b), EndR(b));
  }
  public Seat FitSeat(Buddy b, Seat q) {
    if (q == null || !bar.open || q.win != IntPtr.Zero || q.mon != b.mon || !OpenOn(b.mon)) return q;
    float x = FitX(b, q.x);
    if (Math.Abs(x - q.x) < 0.5f) return q;
    Seat r = new Seat();
    r.mon = q.mon;
    r.spot = q.spot;
    r.fav = q.fav;
    r.win = q.win;
    r.x = x;
    b.Claim(x, IntPtr.Zero);
    return r;
  }

  // ---------- the edge itself ----------
  // the list of windows is up to half a second old. The edge of the bar is in it from the moment it comes up until it goes, and always where it is seen
  public void EdgeLive() {
    PetWin w = Edge();
    if (Solid != (w != null)) {
      K.LookNow();
      w = Edge();
    }
    if (w != null) w.r = bar.Panel;
  }
  PetWin Edge() {
    foreach (PetWin w in K.wins) if (w.h == BoxWorld.BAR) return w;
    return null;
  }
  // the bar has moved (it was at "was"): who stands on it goes with it in the same picture, and who is in the air there lands on it
  void Along(float was) {
    float top = bar.Top, v = dt > 0 ? (was - top) / dt : 0;
    foreach (Buddy b in Two) b.EdgeMoved(was, top, v);
  }
  // It begins to come up. Whoever stands there goes up with it and keeps doing what he is doing, when that can be done up there. What
  // needs the floor is over. Who stands right beside its end is pushed out a little
  void TakeUp() {
    int up = 0;
    foreach (Buddy b in Two) {
      if (b.surf != "ground" || b.away || b.mon != mon || b.act != null && b.act.prio >= 3
          && (b.scripted || b.Is("leave") && !b.grown))
        continue;
      int sd = b.X < bar.x - b.u ? -1 : b.X > bar.x + bar.w + b.u ? 1 : 0;
      if (sd != 0) {
        float d = (StandX(b, sd) - b.X) * sd;
        if (d <= 0) continue;
        if (HasFloor(b, sd)) {
          b.EdgeOut(StandX(b, sd));
          continue;
        }
        if (d < 3.2f * b.u) continue;
      }
      Lifted(b);
      up++;
    }
    bool apart = K.A.Out && K.B.Out && K.A.mon == mon && K.B.mon == mon && K.A.surf == "ground"
        && K.B.surf == "ground" && SideNow(K.A) != SideNow(K.B);
    if (up == 0 && !apart) return;
    K.BarBetween();
    if (K.duo != null && Lone == null) K.BoxStop();
  }
  void Lifted(Buddy b) {
    ToyItem on = null;
    foreach (ToyItem it in items) if (it.rider == b) on = it;
    bool two = K.duo != null && !Far(b), goes = !two && on == null && !b.scripted
        && (b.act == null || b.act.prio >= 3 || K.GoesUp(b.act.name));
    K.Log("the toy bar lifts " + b.who + (goes ? "" : ", " + (two ? K.duo : b.act == null ? "" : b.act.name) +
        " is over"));
    if (two) K.BoxStop();
    if (on != null) Off(on);
    if (!goes) {
      b.Hush();
      b.Abort();
    }
    if (b.surf == "ground") b.ToyTop(b.Y - bar.Top);
    if (K.Ready("toy.bar.lift", 900) && goes && !b.Asleep && b.bub == null && Chance(0.5)) {
      K.Used("toy.bar.lift");
      b.liftSay = K.tNow + 0.5;
    }
  }
  // Somebody stands on the floor in front of the open bar all the same (he has just arrived, or something locked is over): near its end he
  // steps out, else he jumps up onto it. Who is busy with something is lifted
  void Below() {
    for (int i = 0; i < 2; i++) {
      // the time runs on while he rides past: he does not get it anew when he steps off
      Buddy b = Two[i];
      bool there = bar.open && bar.rise.x > 0.95f && b.surf == "ground" && !b.away && b.mon == mon && b != guest
          && SideNow(b) == 0, here = there && !b.scripted && !b.freeX && !b.crossing && !b.Is("leave")
          && !(b.Is("arrive") && !b.arrived) && !b.Is("hopup");
      if (here) foreach (ToyItem it in items) if (it.rider == b) here = false;
      if (!there) {
        inFront[i] = 0;
        continue;
      }
      inFront[i] += dt;
      if (!here) continue;
      if (b.Free && inFront[i] > 0.35f) {
        inFront[i] = 0;
        int d = b.X - bar.x < bar.x + bar.w - b.X ? -1 : 1;
        float x = StandX(b, d);
        K.MyTurn(b);
        if (HasFloor(b, d) && Math.Abs(x - b.X) < 14 * b.u) b.Do("walk", 0, b.Go(x, "trot"));
        else b.Do("hopup", 1, b.HopUp());
        K.MyTurn(null);
      } else if (inFront[i] > 1.2f) {
        inFront[i] = 0;
        b.ToyTop(b.Y - bar.Top);
      }
    }
  }

  // It has come up, nothing new lies about and the owner has nothing in his hand: now and then one who is right beside it hops up onto its end
  // and sits there until it goes
  bool upAsked;
  float upFor;
  void UpThere() {
    if (!bar.open) {
      upAsked = false;
      upFor = 0;
      return;
    }
    if (upAsked || bar.rise.x < 0.99f) return;
    upFor += dt;
    if (upFor < 1.5f) return;
    upAsked = true;
    if (drag != null || Carried != null || canPress || guest != null || !K.Ready("toy.bar.sit", 240) || !Chance(0.45))
      return;
    foreach (ToyItem it in items) if (it.fresh) return;
    foreach (Buddy b in Two) {
      int d = SideNow(b);
      if (d == 0 || b.surf != "ground" || b.away || b.mon != mon || !b.Free || b.Cutting) continue;
      float end = d < 0 ? bar.x : bar.x + bar.w;
      if (Math.Abs(end - b.X) > 75 * b.u || Math.Abs(K.cur.X - end) < 26 * b.u) continue;
      K.Used("toy.bar.sit");
      K.MyTurn(b);
      b.Do("hopup", 1, b.SitUp());
      K.MyTurn(null);
      return;
    }
  }

  // ---------- the mouse comes first ----------
  // it is on the open bar: what it does there is meant for the things, also while he jumps past it (he is only caught
  // there when it is right on him, or when he flies as a ball)
  public bool ForToys(PointF p) { return bar.open && bar.Panel.Contains(p); }
  // when it has come to rest on a thing in the bar (or on the can) he does not stay over it: a few small hops to the side, with all he is at
  void MakeWay() {
    if (!bar.open || bar.over == "" || K.tNow - bar.overAt < 0.18) return;
    BarSlot s = bar.Hovered;
    float l = s != null ? s.cell.X : bar.canCell.X, r = s != null ? s.cell.Right : bar.canCell.Right;
    foreach (Buddy b in Two) {
      if (!On(b) || b.crossing || b.scripted || b.rolling || b.Scooting) continue;
      float a = l - 8 * b.u, c = r + 8 * b.u, x = float.IsNaN(b.goalX) ? b.X : b.goalX;
      if (x <= a || x >= c) continue;
      Buddy o = K.Other(b);
      float lo = EndL(b), hi = EndR(b), at = On(o) && o.mon == b.mon ? float.IsNaN(o.goalX) ? o.X : o.goalX
          : float.NaN, x0 = a - 2 * b.u, x1 = c + 2 * b.u;
      if (!float.IsNaN(at)) {
        if (Math.Abs(x0 - at) < 14 * b.u) x0 = at - 15 * b.u;
        if (Math.Abs(x1 - at) < 14 * b.u) x1 = at + 15 * b.u;
      }
      bool can0 = x0 >= lo, can1 = x1 <= hi;
      if (!can0 && !can1) continue;
      b.Scoot(!can1 || can0 && b.X - x0 < x1 - b.X ? x0 : x1);
    }
  }
  // Up there he goes behind what lies on it and never knocks it. And what the owner has just taken out of the bar goes up past him
  bool OnEdge(ToyItem it) {
    ToyItem f = Foot(it);
    return f.Free && f.b.on == 7;
  }
  bool GoesBy(Buddy b, ToyItem it) {
    return Passing(b, it) || b.crossing || On(b) && (OnEdge(it) || it == drag && K.tNow - it.outSince < 1.2);
  }
  // where he can stand to play with it: -1 = to the left of it, 1 = to the right, 0 = nowhere while the bar is open
  int PlaceFor(Buddy b, ToyItem it) {
    int d = b.X < it.b.x ? -1 : 1;
    for (int i = 0; i < 2; i++, d = -d) {
      float x = it.b.x + d * (it.Half + 8.5f * b.u);
      int s = SideOf(x);
      if (x >= b.mon.All.Min && x <= b.mon.All.Max && !InZone(b, x)
          && (HasFloor(b, s) || s == SideNow(b) && b.surf == "ground"))
        return d;
    }
    return 0;
  }
  void NameLayer() {
    bar.apart = AnyUp && bar.Up;
    if (!bar.apart || mon == null) return;
    RectangleF r = RectangleF.Intersect(bar.NameRoom, mon.scr);
    if (r.Width < 1 || r.Height < 1 || bar.over == "" && K.tNow > bar.noteUntil) return;
    Layer l = new Layer();
    l.id = "barname";
    l.r = Rect(r);
    l.hit = false;
    l.key = "name" + barTick + "|" + bar.over;
    l.draw = delegate(Graphics g) { bar.Name(g); };
    K.Layers.Add(l);
  }
}

partial class Buddy {
  // the window he is on. The open toy bar is none: it is floor (under: the low window it has come up over, he is back on it when it goes)
  public IntPtr Perch { get { return surf != "win" ? IntPtr.Zero : winH == BoxWorld.BAR ? under : winH; } }
  public bool Atop { get { return surf == "win" && winH == BoxWorld.BAR; } }
  // where that window is
  public RectangleF PerchR {
    get {
      RectangleF r;
      bool gone;
      return Atop && under != IntPtr.Zero && K.W.WinRect(under, out r, out gone) ? r : winR;
    }
  }
  public bool crossing, stayTop;
  public double noOver = -9, rodeDown = -999, liftSay = -9;
  public float asideX = float.NaN;
  float scootTo = float.NaN, scootV, slideTo = float.NaN, liftV;
  bool hopping, toyOut, warm;
  IntPtr under;
  public bool Scooting { get { return !float.IsNaN(scootTo); } }
  bool Asked { get { return Called || K.HandOn(this); } }
  public float FloorMin { get { return Atop ? mon.Min : SurfMin(); } }
  public float FloorMax { get { return Atop ? mon.Max : SurfMax(); } }

  // ================= up there, one frame =================
  // from now on the edge of the bar is what he stands on. lag = how far his feet are under it: it lifts him, quickly and softly
  public void ToyTop(float lag) {
    surf = "win";
    winH = BoxWorld.BAR;
    winR = Bx.bar.Panel;
    spanL = Bx.EndL(this);
    spanR = Bx.EndR(this);
    BarStart();
    barLag = Math.Max(0, lag);
    hopping = false;
    liftV = 0;
    under = IntPtr.Zero;
    slideTo = float.NaN;
    tumble = tumble && rolling;
    if (!rolling) {
      q.v -= 3.5f;
      hip.v -= 16;
    }
  }
  // dt = 0: only the bar has moved
  void RideToys(float dt) {
    // while his feet are off it, it moves without him
    ToyBar r = Bx.bar;
    float top = r.Top, d = top - winR.Top;
    winR = r.Panel;
    spanL = Bx.EndL(this);
    spanR = Bx.EndR(this);
    if (!float.IsNaN(d) && hopping && r.open) barLag -= d;
    if (!r.open) {
      if (hopping) {
        hopping = false;
        barV = 0;
      }
      if (P.dangle > 0 || cut != null) Legs();
      if (under != IntPtr.Zero && Back(top)) return;
      if (r.rise.x < 0.012f) {
        FloorAgain();
        return;
      }
    }
    if (dt > 0) {
      if (hopping) {
        barV += 2.1f * G(s) * dt;
        barLag += barV * dt;
        if (barLag >= 0) {
          hopping = false;
          if (barV > 40 * s) {
            q.v -= Cl(barV / s * 0.014f, 0.8f, 5);
            hip.v -= Cl(barV / s * 0.05f, 2, 18);
          }
          barLag = barV = 0;
        }
      } else if (barLag != 0) {
        float v = Math.Min(Math.Max(Math.Abs(barLag) * 22, 90 * u), 1050 * s) * dt;
        barLag = Math.Abs(barLag) <= v ? 0 : barLag - Math.Sign(barLag) * v;
      }
      if (!scripted && !rolling && !freeX) {
        float st = 240 * s * dt;
        if (X < spanL - 0.3f) X = Math.Min(spanL, X + st);
        else if (X > spanR + 0.3f) X = Math.Max(spanR, X - st);
        ScootStep(dt);
      }
      // he walks out of the screen over its end: down
      if (freeX && !scripted && (X < r.x - 2 * u || X > r.x + r.w + 2 * u)) {
        Fall(null);
        return;
      }
    }
    if (!scripted) Y = top + barLag;
  }
  // after the bar has moved. v = how fast it comes up, in pixels a second
  public void EdgeMoved(float was, float top, float v) {
    if (!Out || away || mon != Bx.mon) return;
    if (Atop) {
      RideToys(0);
      if (!Atop || !Bx.bar.open) {
        liftV = 0;
        return;
      }
      liftV = Math.Max(liftV, v);
      float cap = (Asleep || rolling ? 0 : Low3 ? 90 : 190) * s;
      // it stops, and he goes on for a moment as fast as it was: a small hop at the end
      if (liftV > 320 * s && v < Math.Max(cap, 30 * s)) {
        liftV = 0;
        if (cap > 0 && !scripted && !hopping && barLag < 1) {
          hopping = true;
          barV = -cap;
          barLag = Math.Min(barLag, -0.01f);
          q.v += 2;
        }
      }
      return;
    }
    if (!Bx.bar.open || X < Bx.bar.x + 4 * u || X > Bx.bar.x + Bx.bar.w - 4 * u || top >= was) return;
    Plat p = K.FindPlat(BoxWorld.BAR);
    if (p == null) return;
    if (surf == "air" && ball) {
      if (hitK >= 0) {
        if (hitP != null && hitP.w.h == BoxWorld.BAR && hitN.y > 0) hitAt = top;
        return;
      }
      float ed = Ext(new V(0, 1));
      if (Mid.y + ed > top && Mid.y + ed <= was + 2 && VY > -v) {
        VY = Math.Max(VY + v, 0);
        Hit(new V(0, 1), top, p, p.spans[0], X);
      }
    } else if (surf == "air" && !scripted) {
      if (Y > top && Y <= was + 1 && VY > -v && !(skipH == BoxWorld.BAR && K.tNow - skipAt < 1.3)) {
        VY = Cl(VY + v, 0, 400 * s);
        Y = top;
        Landed(p, p.spans[0], top);
      }
    }
    // a low window, or the chat box: the bar comes up over it
    else if (surf == "win" && !scripted && was >= Y - 1 && top < Y) {
      IntPtr h = winH;
      if (losing) Abort();
      ToyTop(Y - top);
      under = h;
    }
  }
  bool Back(float top) {
    RectangleF r;
    bool gone;
    if (!K.W.WinRect(under, out r, out gone) || gone || X < r.Left + 4 * u || X > r.Right - 4 * u) {
      under = IntPtr.Zero;
      return false;
    }
    if (top < r.Top - 1) return false;
    surf = "win";
    winH = under;
    under = IntPtr.Zero;
    winR = r;
    spanL = r.Left + 5.5f * u;
    spanR = r.Right - 5.5f * u;
    BarStart();
    hopping = false;
    Y = r.Top;
    q.v -= 2;
    return true;
  }
  // the bar is gone, and his feet are on the floor
  void FloorAgain() {
    surf = "ground";
    winH = under = IntPtr.Zero;
    BarStart();
    hopping = false;
    asideX = scootTo = float.NaN;
    liftV = 0;
    rodeDown = Now;
    if (!scripted) {
      Y = mon.ground;
      if (!rolling) {
        q.v -= 2.5f;
        hip.v -= 14;
      }
    }
    Legs();
    if (stayTop) {
      stayTop = false;
      stayUntil = Math.Min(stayUntil, Now + Rnd(15, 45));
    }
    Log("down with the toy bar");
  }
  // no leg can hang over an edge on the floor: he goes on with what he was at, sitting
  void Legs() {
    Legs(P);
    if (cut != null && cut.was != null) Legs(cut.was);
  }
  static void Legs(PetPose p) {
    if (p.dangle <= 0) return;
    if (p.loaf < 0.5f) p.sit = 1;
    p.dangle = 0;
    if (p.turn < 14) p.turn = 22;
  }
  // every frame, whatever the bar does
  public void Underfoot(float dt) {
    // (what he does in his seat still thinks of the edge)
    if (surf == "ground" && P.dangle > 0 && Now - rodeDown < 120 && P.dy < 0.5f && !scripted && act != null
        && K.SitsBy(act.name))
      Legs();
    if (!float.IsNaN(slideTo)) {
      float d = slideTo - X, m = 300 * s * dt;
      if (surf != "ground" || scripted || rolling || !Bx.OpenOn(mon)) slideTo = float.NaN;
      else {
        Shift(Cl(d, -m, m), 0);
        if (Math.Abs(d) <= m) slideTo = float.NaN;
      }
    }
    if (liftSay > 0 && Now > liftSay) {
      liftSay = -9;
      if (Atop && bub == null && Calm) SayV("toy.bar.lift");
    }
  }
  public void EdgeOut(float x) {
    slideTo = x;
    q.v -= 2;
    if (!float.IsNaN(goalX) && !freeX && (goalX - x) * (x < Bx.bar.x ? 1 : -1) > 0) goalX = float.NaN;
  }
  // small hops to the side; asleep he only slides over
  public void Scoot(float x) {
    asideX = scootTo = x;
    goalX = float.NaN;
    VX = 0;
    if (Low3 && !Asleep && bub == null && K.Ready("toy.bar.aside", 240) && Chance(0.4)) {
      K.Used("toy.bar.aside");
      SayV("toy.bar.aside");
    }
  }
  void ScootStep(float dt) {
    if (float.IsNaN(scootTo)) return;
    float d = scootTo - X;
    if (Math.Abs(d) < 0.7f || !Bx.bar.open || !float.IsNaN(goalX)) {
      if (Math.Abs(d) < 0.7f || !hopping) scootTo = float.NaN;
      return;
    }
    if (Asleep) {
      float m = 130 * s * dt;
      Shift(Cl(d, -m, m), 0);
      return;
    }
    if (!hopping) {
      if (barLag != 0) return;
      float step = Math.Min(Math.Abs(d), Cl(Math.Abs(d) * 0.45f, 3.5f * u, 9 * u));
      scootV = Math.Sign(d) * step / (2 * 150 / (2.1f * 1000));
      hopping = true;
      barV = -150 * s;
      barLag = -0.01f;
      q.v += 1.6f;
    }
    float go = scootV * dt;
    Shift(Math.Abs(go) > Math.Abs(d) ? d : go, 0);
  }

  // ================= over it =================
  // The open bar is between him and where he wants to go. He does not wait: up onto it, along its edge behind all that lies there, down on
  // the other side, and on. seat = he only strolls (something may call him away), and then x may also be on top of it
  IEnumerator OverIt(float x, string g, float near, bool seat) {
    int n = 0;
    crossing = true;
    try {
      if (Low3) {
        Walkish();
        yield return 0.22f;
      }
      while (OnSurf && Bx.Between(this, x, seat) && n < 5 && !(seat && Asked)) {
        n++;
        yield return null;
        if (!OnSurf) break;
        if (Atop) yield return TopTo(x, g, seat);
        else yield return JumpUp(g, seat);
      }
    } finally {
      crossing = false;
    }
    if (!OnSurf || seat && Asked) yield break;
    if (Bx.Between(this, x, seat)) noOver = Now + 4;
    warm = Math.Abs(VX) > 60 * s;
    if (seat) yield return Amble(x, g);
    else yield return Go(x, g, near);
    warm = false;
  }
  // how high, how fast and how long: over the edge with "over" to spare
  void JumpSize(float over, out float vy, out float T, out float t1) {
    float g = G(s), h = Bx.bar.h;
    vy = (float)Math.Sqrt(2 * g * (h + over));
    float back = (float)Math.Sqrt(2 * g * over);
    T = (vy + back) / g;
    t1 = (vy - back) / g;
  }
  void ArmsUp(float a, float f) {
    if (Full) return;
    P.a0 = P.a1 = a;
    P.f0 = P.f1 = f;
  }
  // Beside its end he goes up or down, above it he goes across: so he never goes through its corner. d = which way he goes, end = this end of
  // the bar, to = where his feet come down, up = he comes from the floor
  void Steer(int d, float end, float to, bool up) {
    if (!Bx.bar.open) return;
    float g = G(s), top = Bx.bar.Top, half = 7 * u, h = Y - top, want;
    bool above = h <= 0.5f;
    if (up && !above)
      want = d * Math.Max(0, (end - X) * d - half) / Math.Max(0.03f,
          (-VY - (float)Math.Sqrt(Math.Max(0, VY * VY - 2 * g * h))) / g);
    else if (up) want = (to - X) / Math.Max(0.04f, (-VY + (float)Math.Sqrt(Math.Max(0, VY * VY - 2 * g * h))) / g);
    else {
      want = (to - X) / Math.Max(0.04f, (-VY +
          (float)Math.Sqrt(Math.Max(0, VY * VY + 2 * g * (mon.ground - Y)))) / g);
      if (above) {
        float w1 = (end + d * half - X) / Math.Max(0.04f,
            (-VY + (float)Math.Sqrt(Math.Max(0, VY * VY - 2 * g * h))) / g);
        if (w1 * d > want * d) want = w1;
      }
    }
    VX += (want - VX) * Math.Min(1, K.dtNow * 30);
  }
  // up onto its end. Walking he stops in front of it, looks up and jumps; running he jumps out of the run
  IEnumerator JumpUp(string g, bool seat) {
    int at = Bx.SideNow(this), d = -at;
    if (at == 0) yield break;
    ToyBar r = Bx.bar;
    float end = at < 0 ? r.x : r.x + r.w, vy, T, t1;
    bool quick = g == "run" || g == "dash", trot = g == "trot";
    double t0 = Now;
    Walkish();
    Face(d);
    // it is on its way up; or somebody is in the trash can at this end
    while (Bx.OpenOn(mon) && (r.rise.x < 0.9f || Bx.guest != null && Math.Abs(r.CanX - end) < 40 * u)
        && Now - t0 < 12) {
      if (r.rise.x > 0.9f) LookAt(r.CanX, r.RimY, false);
      if (seat && Asked) yield break;
      yield return null;
    }
    if (surf != "ground" || !Bx.OpenOn(mon)) yield break;
    JumpSize(9 * u, out vy, out T, out t1);
    float far = Math.Abs(end - X), go = quick || trot ? 6 * u + goalOf(g) * t1 : 0;
    // a run-up, and off without a stop
    if (go > 0 && far > go + 6 * u) {
      SetGait(g);
      if (g == "dash" && Math.Abs(VX) < 60 * s) {
        P.q = -0.13f;
        P.lean = -5;
        P.hip = 2.2f;
        yield return 0.13f;
        P.q = 0;
        P.lean = 0;
        P.hip = 3;
      }
      goalX = end + d * 30 * u;
      t0 = Now;
      double cap = 6 + far / Math.Max(10, goalV) * 1.8;
      while (surf == "ground" && Bx.OpenOn(mon) && Now - t0 < cap && !(seat && Asked)) {
        far = (end - X) * d;
        if (far <= 6 * u + Math.Abs(VX) * t1) break;
        bool low = far <= 6 * u + Math.Abs(VX) * (t1 + 0.1f);
        P.hip = low ? 1.7f : 3;
        P.q = low ? -0.13f : 0;
        yield return null;
      }
      if (surf != "ground" || !Bx.OpenOn(mon) || seat && Asked || Now - t0 >= cap) {
        goalX = float.NaN;
        P.hip = 3;
        P.q = 0;
        yield break;
      }
      float vx = d * Math.Max(Math.Abs(VX), (far + 8 * u) / T);
      P.hip = 3;
      P.q = 0;
      ArmsUp(2.1f, 1.2f);
      q.v += 7;
      K.Dust(X, Y, 3, s);
      float to = Cl(X + vx * T, Bx.EndL(this), Bx.EndR(this));
      Leap(vx, -vy);
      yield return UpAir(T, d, end, to);
    } else {
      // something has held him up on the way
      float stand = Cl(end + at * 11 * u, mon.All.Min, mon.All.Max);
      if (far > 13 * u) {
        SetGait(trot ? "trot" : quick ? "run" : "walk");
        goalX = stand;
        t0 = Now;
        double cap = 6 + far / Math.Max(10, goalV) * 1.8;
        while (!float.IsNaN(goalX) && surf == "ground" && Bx.OpenOn(mon) && Now - t0 < cap && !(seat && Asked))
          yield return null;
        goalX = float.NaN;
      }
      if (surf != "ground" || !Bx.OpenOn(mon) || seat && Asked) yield break;
      far = (end - X) * d;
      if (far > 24 * u) yield break;
      Face(d);
      P.turn = 50;
      if (!quick && !trot) {
        P.ly = -0.9f;
        P.lx = d * 0.5f;
        yield return 0.22f;
      }
      P.hz = 5.5f;
      P.hip = 1.5f;
      P.q = -0.19f;
      ArmsUp(-0.7f, -1.6f);
      P.lean = 5;
      P.bx = -0.5f * dir;
      yield return 0.17f;
      yield return null;
      P.hz = 5;
      P.hip = 3;
      P.q = 0;
      P.bx = P.lx = P.ly = 0;
      if (surf != "ground" || !Bx.OpenOn(mon)) {
        P.lean = 0;
        ArmsUp(0, 0);
        yield break;
      }
      P.lean = 3;
      ArmsUp(2.1f, 1.2f);
      q.v += 8;
      K.Dust(X, Y, 3, s);
      far = (end - X) * d;
      Leap(d * Math.Max(0, far - 7 * u) / t1, -vy);
      yield return UpAir(T, d, end, end + d * 9 * u);
    }
    if (quick && Atop && landVX * d > 0) VX = landVX * 0.85f;
    else yield return 0.1f;
    ArmsUp(0, 0);
  }
  float goalOf(string g) { return (g == "dash" ? 290 : g == "run" ? 150 : 84 * K.Pace(this)) * s; }
  IEnumerator UpAir(float T, int d, float end, float to) {
    double t0 = Now;
    while (surf == "air") {
      if (d != 0) Steer(d, end, to, true);
      float k = (float)((Now - t0) / T);
      P.tuck = k < 0.25f ? 0 : k < 0.72f ? 0.9f : 0;
      ArmsUp(k < 0.6f ? 2.1f : 1.3f, k < 0.6f ? 1.2f : 0.6f);
      P.ly = k < 0.4f ? -0.4f : 0.8f;
      P.lean = k < 0.45f ? 5 : -3;
      yield return null;
    }
    P.tuck = 0;
    P.ly = 0;
    P.lean = 0;
    ArmsUp(0.7f, 0);
    justLanded = false;
  }
  // along its edge to the end that x lies behind, and down there. Out of a walk he falls into a trot: the way is long
  IEnumerator TopTo(float x, string g, bool seat) {
    int to = Bx.SideOf(x);
    if (to == 0 || !Bx.HasFloor(this, to)) yield break;
    ToyBar r = Bx.bar;
    bool quick = g == "run" || g == "dash";
    Walkish();
    scootTo = float.NaN;
    SetGait(quick ? g : "trot");
    float end = to < 0 ? spanL : spanR;
    goalX = end + to * 14 * u;
    double t0 = Now, cap = 8 + Math.Abs(end - X) / Math.Max(10, goalV) * 1.8;
    while (Atop && r.open && Now - t0 < cap) {
      if (seat && Asked) {
        goalX = float.NaN;
        yield break;
      }
      end = to < 0 ? spanL : spanR;
      float left = (end - X) * to;
      if (left <= 0.5f * u) break;
      Buddy c = Bx.guest;
      // somebody is in the trash can: he waits for him
      if (c != null && c != this && (r.CanX - X) * to > -4 * u && Math.Abs(r.CanX - X) < 17 * u) {
        goalX = float.NaN;
        P.hip = 3;
        P.q = 0;
        LookAt(c.Head.x, c.Head.y, false);
        cap += K.dtNow;
        yield return null;
        continue;
      }
      if (float.IsNaN(goalX)) {
        P.lx = P.ly = 0;
        Walkish();
        goalX = end + to * 14 * u;
      }
      bool low = left < 2.5f * u;
      P.hip = low ? 1.7f : 3;
      P.q = low ? -0.12f : 0;
      yield return null;
    }
    P.hip = 3;
    P.q = 0;
    if (!Atop || !r.open || (end - X) * to > 2 * u) {
      goalX = float.NaN;
      yield break;
    }
    float e1 = to < 0 ? r.x : r.x + r.w, tx = to > 0 ? Cl(x, e1 + 9 * u, e1 + 24 * u)
        : Cl(x, e1 - 24 * u, e1 - 9 * u), vy = 190 * s, T =
        (vy + (float)Math.Sqrt(vy * vy + 2 * G(s) * Math.Max(0, mon.ground - Y))) / G(s);
    tx = Cl(tx, mon.All.Min, mon.All.Max);
    float vx = (tx - X) / T;
    if (quick && VX * to > vx * to)
      vx = to * Math.Min(Math.Abs(VX), (to > 0 ? mon.All.Max - X : X - mon.All.Min) / T);
    dir = to;
    ArmsUp(1.7f, 0.8f);
    q.v += 5;
    tx = X + vx * T;
    Leap(vx, -vy);
    skipH = BoxWorld.BAR;
    skipAt = Now;
    while (surf == "air") {
      Steer(to, e1, tx, false);
      P.tuck = VY < 100 * s ? 0.8f : 0;
      P.ly = 0.8f;
      yield return null;
    }
    P.tuck = 0;
    P.ly = 0;
    justLanded = false;
    ArmsUp(0.7f, 0);
    if (quick && surf == "ground" && landVX * to > 0) VX = landVX * 0.85f;
    else yield return 0.12f;
    ArmsUp(0, 0);
  }
  // he stands on the floor in front of the open bar: one jump, and he stands on it
  public IEnumerator HopUp() {
    if (surf != "ground") yield break;
    if (Low3) {
      Walkish();
      yield return 0.22f;
    }
    float vy, T, t1;
    goalX = float.NaN;
    P.turn = 16;
    P.ly = -1;
    P.eyes = "big";
    yield return 0.2f;
    P.eyes = null;
    P.hz = 5.5f;
    P.hip = 1.5f;
    P.q = -0.19f;
    ArmsUp(-0.7f, -1.4f);
    yield return 0.17f;
    yield return null;
    P.hz = 5;
    P.hip = 3;
    P.q = 0;
    if (surf != "ground" || !Bx.OpenOn(mon)) {
      P.ly = 0;
      ArmsUp(0, 0);
      yield break;
    }
    JumpSize(9 * u, out vy, out T, out t1);
    q.v += 8;
    K.Dust(X, Y, 3, s);
    ArmsUp(2.1f, 1);
    Leap((Cl(X, Bx.EndL(this) + u, Bx.EndR(this) - u) - X) / T, -vy);
    yield return UpAir(T, 0, 0, 0);
    yield return 0.12f;
    ArmsUp(0, 0);
  }
  // he is beside it, hops up onto its end and sits there until it goes
  public IEnumerator SitUp() {
    yield return JumpUp("walk", true);
    if (!Atop) yield break;
    stayTop = true;
    stayAt = null;
    stayUntil = Now + 900;
  }
  // He goes home, and the way down is under the open bar: on top of it (or beside it) he waits until it is gone
  IEnumerator BarGone(float x) {
    if (!Bx.OpenOn(mon) || !Bx.InZone(this, x)) yield break;
    double t0 = Now;
    if (Low3) yield return StandUp();
    while (Bx.OpenOn(mon) && Now - t0 < 40) {
      LookAt(x, mon.ground, false);
      yield return 0.1f;
    }
    t0 = Now;
    while (Atop && Now - t0 < 3) yield return null;
    P.lx = P.ly = 0;
  }
  // up there and nowhere to jump down: he waits for the bar to go
  IEnumerator WaitDown(double sec) {
    double t0 = Now;
    goalX = float.NaN;
    while (Atop && Now - t0 < sec) {
      LookCursor(false);
      yield return 0.1f;
    }
    P.lx = P.ly = 0;
  }

  // ================= its two ends are walls =================
  // a jump or a fall that comes down at its end slides off it. From the side he may jump up past it; on top of it he lands (Physics)
  void ToyPush(ref float nx, ref float ny, float dt) {
    if (!Bx.Solid || mon != Bx.mon || VY < 0 && (crossing || Is("hopup")) || Is("arrive") || Is("leave") || Is("can"))
      return;
    RectangleF r = Bx.bar.Panel;
    float hw = 5 * u;
    if (nx + hw <= r.Left || nx - hw >= r.Right || ny <= r.Top + 1) return;
    if (VY > 0 && Y <= r.Top + 1 && nx > r.Left + 4 * u && nx < r.Right - 4 * u) return;
    // far in, or no floor at that end: out on top
    float l = nx + hw - r.Left, q = r.Right - nx + hw, need = Math.Min(l, q);
    int d = l < q ? -1 : 1;
    if (need > 12 * u || !Bx.HasFloor(this, d)) {
      if (VY > -60 * s) VY = -(float)Math.Sqrt(2 * G(s) * (ny - r.Top + 5 * u));
      if (need <= 12 * u) VX = -d * 70 * s;
      return;
    }
    nx += d * Math.Min(need, Math.Max(300 * s, need * 16) * dt);
    if (VX * d < 70 * s) VX = d * 70 * s;
  }
  // beside it there is room for a ball like him
  bool RoomBy(RectangleF p, int d) { return (d < 0 ? p.Left - mon.scr.Left : mon.scr.Right - p.Right) > 15 * u; }
  // thrown against it: he bounces off its ends, a corner sends him outward, and on top he lands like on any other edge
  bool ToyBounce(V c, float x, float y) {
    if (!Bx.Solid || mon != Bx.mon) {
      toyOut = false;
      return false;
    }
    RectangleF p = Bx.bar.Panel;
    float ex = Ext(new V(1, 0)), ew = Ext(new V(-1, 0)), l = p.Left - ex, r = p.Right + ew, t =
        p.Top - Ext(new V(0, 1));
    if (x <= l || x >= r || y <= t) {
      toyOut = false;
      return false;
    }
    if (toyOut && VY <= 0) return false;
    toyOut = false;
    bool wl = RoomBy(p, -1), wr = RoomBy(p, 1);
    float off = x < p.Left + 4 * u ? x - (p.Left + 4 * u) : x > p.Right - 4 * u ? x - (p.Right - 4 * u) : 0;
    Plat q = K.FindPlat(BoxWorld.BAR);
    if (c.y <= t + 2 && VY > 0) {
      if (off == 0) return false;
      if (q != null && Math.Abs(off) < 4 * u + 0.6f * ex) {
        int o = off < 0 ? (wl ? -1 : 1) : wr ? 1 : -1;
        Hit(new V(0, 1), p.Top, q, q.spans[0], x);
        hitPush = o * Cl(Math.Abs(off) / (4 * u + 0.4f * ex), 0.36f, 1);
        return true;
      }
    }
    if (wl && c.x <= l + 2 && VX > 0) {
      Hit(new V(1, 0), p.Left, null, null, y);
      return true;
    }
    if (wr && c.x >= r - 2 && VX < 0) {
      Hit(new V(-1, 0), p.Right, null, null, y);
      return true;
    }
    // a corner of him is in it already: out at the nearest side
    float dl = wl ? x - l : 1e9f, dr = wr ? r - x : 1e9f, du = y - t;
    if (du <= dl && du <= dr) {
      y = Math.Max(t, y - 4);
      VY = Math.Min(VY, -80);
    } else if (dl < dr) {
      x = Math.Max(l, x - 4);
      VX = Math.Min(VX, -90);
    } else {
      x = Math.Min(r, x + 4);
      VX = Math.Max(VX, 90);
    }
    X = x;
    Y = y + 7.5f * u;
    Within();
    return true;
  }
  // rolling along the floor against its end
  void ToyWall() {
    if (!Bx.Solid || mon != Bx.mon) return;
    RectangleF p = Bx.bar.Panel;
    float ex = 6 * u;
    int side = VX > 0 && X + ex > p.Left && X < p.Left + 5 * u ? 1 : VX < 0 && X - ex < p.Right
        && X > p.Right - 5 * u ? -1 : 0;
    if (side == 0) return;
    X = side > 0 ? p.Left - ex : p.Right + ex;
    if (Math.Abs(VX) > 40) {
      dfA.v = -6;
      K.Impact(this, new V(side, 0), side > 0 ? p.Left : p.Right, Math.Abs(VX));
    }
    VX *= -0.55f;
    wallHits++;
  }
  // let go of in front of the things: he pops out on top, and comes down on it
  void ToyPop() {
    toyOut = false;
    if (!Bx.Solid || mon != Bx.mon) return;
    RectangleF r = Bx.bar.Panel;
    float top = Math.Min(r.Top, mon.ground - Bx.bar.h);
    V m = Mid;
    if (m.x < r.Left || m.x > r.Right || m.y + Ext(new V(0, 1)) <= top + 2) return;
    float need = Math.Max(4 * u, Y - top + 3 * u);
    toyOut = true;
    VY = Math.Min(VY, -(float)Math.Sqrt(2 * BG(mon) * need));
    VX *= 0.4f;
    float T = 2 * Math.Abs(VY) / BG(mon), x = X + VX * T, to = Cl(x, r.Left + 7 * u, r.Right - 7 * u);
    VX += (to - x) / T;
    if (need > 9 * u) {
      K.Spark(X, r.Top, 4);
      Log("pops out of the toy bar");
    }
  }
}
