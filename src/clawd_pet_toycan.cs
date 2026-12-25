// Clawd the desktop pet, the toy box: a Clawd that is dropped on the trash can. He is never thrown away. The can makes itself big enough
// when he is carried over it, he falls in, it is quiet for a moment, then two offended eyes come up under the lid, and he climbs out.
//   CanCatch   from Buddy.LetGo: was he let go over the can?     CanFront   the front of the can and its lid, drawn over him
//   Buddy.InTheCan   the whole little scene      Buddy.MarkLook   he looks at the black spot the big one has left (once in a while)
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class ToyBox {
  // who is in the can; he wears the lid; he is in it, and only what sticks out of it is seen; the bar goes away when he is out
  public Buddy guest;
  public bool lidOn, deep;
  bool closeLater;
  public Buddy Carried { get { return K.A.surf == "held" ? K.A : K.B.surf == "held" ? K.B : null; } }
  public bool CanCatch(Buddy b) {
    // only when the hand has come to rest in there: not by accident, on his way over the bar
    if (guest != null || !bar.open || bar.rise.x < 0.9f || b.mon != mon || bar.over != "can"
        || K.tNow - bar.overAt < 0.1)
      return false;
    float h = (mon.ground - b.Y) / b.u;
    guest = b;
    bar.guest = true;
    usedAt = K.tNow;
    b.Hush();
    K.Log("into the can: " + b.who);
    b.Do("can", 3, b.InTheCan(Math.Max(0, h)));
    return true;
  }
  public void CanOut() {
    guest = null;
    bar.guest = lidOn = deep = false;
    bar.lidTo = float.NaN;
    if (closeLater) {
      closeLater = false;
      Close();
    }
  }
  void CanStep() {
    if (guest == null) return;
    usedAt = K.tNow;
    if (!guest.Is("can") || !bar.Up) CanOut();
  }
  void CanFront() {
    if (guest == null || !deep || !bar.Up) return;
    Buddy b = guest;
    RectangleF r = RectangleF.Intersect(bar.CanBig(lidOn ? 150 : 40), mon.scr);
    if (r.Width < 1 || r.Height < 1) return;
    Layer l = new Layer();
    l.id = "canfront";
    l.r = Rect(r);
    l.hit = false;
    float lx = b.X, ly = Math.Min(b.Head.y, bar.RimY + bar.e);
    bool on = lidOn;
    l.draw = delegate(Graphics g) { bar.DrawFront(g, on, lx, ly); };
    K.Layers.Add(l);
  }

  // ---------- the black spot ----------
  double markAt = -9999;
  Buddy markBy;
  bool WantsMark(Buddy b) {
    return MarkedAt(b.mon) && now - lastBoom > 240 && now - markAt > 2400 && b.surf == "ground"
        && Math.Abs(scorchX - b.X) < 900 * b.s;
  }
}

partial class ToyBar {
  public readonly Spring big = new Spring(1);
  public bool guest;
  public float lidTo = float.NaN;
  readonly Sheet lidS = new Sheet(), front = new Sheet();
  const float BIG = 2.35f;
  public float CanX { get { return canX; } }
  float CanFoot { get { return (float)Math.Round(Top + h - shelf) + e; } }
  public float RimY { get { return CanFoot - 11.2f * k * e * big.x; } }
  // how high he stands in it above the floor, in screen pixels
  public float CanBase { get { return floor - CanFoot + 2 * e; } }
  public RectangleF CanBig(float up) {
    float r = 7.2f * k * e * BIG;
    return RectangleF.FromLTRB(canX - r - 4, CanFoot - 17 * k * e * BIG - up, canX + r + 4, CanFoot + 6 * e);
  }
  public void DrawFront(Graphics g, bool lidOn, float lx, float ly) {
    System.Drawing.Drawing2D.SmoothingMode sm = g.SmoothingMode;
    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
    ToyLook q = new ToyLook();
    q.a = Math.Max(0, lid.x);
    q.b = Math.Max(0, bump.x);
    Kit.Begin(k * big.x, 90, 14, 0, 0, -6, 1e9f);
    ToyArt.half = 2;
    ToyArt.Can(q);
    Kit.Out(front, null);
    ToyArt.half = 0;
    front.Show(g, canX, CanFoot, e);
    if (lidOn) {
      Kit.Begin(k * big.x, 90, 14, -7, 0, 0, 1e9f);
      ToyArt.Lid();
      Kit.Out(lidS, null);
      lidS.Show(g, (float)Math.Round(lx / e) * e, (float)Math.Round(ly / e) * e + e, e);
    }
    g.SmoothingMode = sm;
  }
}

partial class Buddy {
  void Lift(float h) {
    P.dy = h;
    dyS.Snap(h);
  }
  public IEnumerator InTheCan(float h0) {
    // over the rim, and then down
    ToyBar r = Bx.bar;
    float x0 = X, b0 = r.CanBase / u;
    surf = "ground";
    Y = mon.ground;
    winH = IntPtr.Zero;
    VX = VY = 0;
    goalX = float.NaN;
    P.Reset();
    Lift(h0);
    P.turn = 0;
    P.over = "#loose";
    P.eyes = "big";
    P.a0 = P.a1 = 2.3f;
    r.lidTo = 1;
    double t0 = Now;
    float rim = (mon.ground - r.RimY) / u, up = Math.Max(h0, rim + 3);
    while (Now - t0 < 0.24) {
      float k = Ease((float)((Now - t0) / 0.24));
      X = Lerp(x0, r.CanX, k);
      Lift(Lerp(h0, up, k));
      flail = 1;
      yield return null;
    }
    Bx.deep = true;
    X = r.CanX;
    t0 = Now;
    while (Now - t0 < 0.26) {
      float k = (float)((Now - t0) / 0.26);
      Lift(Lerp(up, b0, k * k));
      flail = 1;
      yield return null;
    }
    flail = 0;
    X = r.CanX;
    Lift(b0);
    P.over = null;
    P.a0 = P.a1 = -0.8f;
    P.hip = 1.2f;
    P.eyes = "closed";
    r.bump.v += 16;
    K.Spark(X, r.Panel.Y + 10, 5);
    yield return 0.12f;
    r.lidTo = 0;
    yield return 0.85f;
    r.bump.v += 9;
    yield return 0.3f;
    r.bump.v += 9;
    yield return 0.75f;
    Bx.lidOn = true;
    P.hip = 3;
    P.eyes = "flat";
    P.lid = 0.3f;
    P.a0 = P.a1 = 0;
    t0 = Now;
    rim = (mon.ground - r.RimY) / u + 0.6f;
    while (Now - t0 < 0.8) {
      Lift(Lerp(b0, rim, Ease((float)((Now - t0) / 0.8))));
      X = r.CanX;
      yield return null;
    }
    P.lx = -1;
    yield return 0.55f;
    P.lx = 1;
    yield return 0.55f;
    P.lx = 0;
    LookCursor(false);
    yield return 0.3f;
    SayV("toy.can");
    yield return 2.7f;
    P.lid = 0;
    P.eyes = "strain";
    P.a0 = P.a1 = 1.6f;
    r.bump.v += 6;
    yield return 0.35f;
    int sd = mon.Max - r.CanX > 40 * u ? 1 : -1;
    Bx.CanOut();
    r.lid.v += 9;
    float h = dyS.x;
    P.dy = 0;
    dyS.Snap(0);
    Y = mon.ground - h * u;
    surf = "air";
    VX = sd * 150 * s;
    VY = -(float)Math.Sqrt(2 * G(s) * 15 * u);
    fallFrom = Y;
    airSince = K.tNow;
    tumble = false;
    ball = rolling = false;
    dir = sd;
    P.turn = 40;
    P.eyes = "closed";
    flail = 1;
    t0 = Now;
    while (surf == "air" && Now - t0 < 3) yield return null;
    flail = 0;
    DryArms();
    P.turn = 14;
    yield return 0.35f;
    t0 = Now;
    while (Now - t0 < 0.7) {
      P.bx = 0.9f * Sin2((Now - t0) * 44);
      P.lean = 5 * Sin2((Now - t0) * 31);
      if (Chance(0.3)) K.Dust(X, Centre.y, 1, s);
      yield return null;
    }
    P.bx = P.lean = 0;
    P.eyes = "grumpy";
    yield return 0.3f;
    SayV("toy.can2");
    Buddy o = Next2;
    yield return 2.2f;
    if (o != null && o.Free && !o.Asleep) {
      K.MyTurn(o);
      o.Over("can", o.Speak("toy.can3", 2));
      K.MyTurn(this);
    }
    P.eyes = null;
  }
  public IEnumerator MarkLook(float x) {
    int sd = X < x ? -1 : 1;
    yield return Go(Room(x + sd * 16 * u), "walk");
    if (surf != "ground") yield break;
    dir = -sd;
    P.turn = 40;
    P.lean = 9;
    P.ly = 0.9f;
    P.eyes = "big";
    yield return 1.3f;
    SayV("boom.mark");
    yield return 2.6f;
    P.f1 = 3;
    P.a1 = 0.2f;
    yield return 0.5f;
    K.Puff(X + dir * 9 * u, Y, dir, s);
    DryArms();
    P.lean = 0;
    P.eyes = "strain";
    yield return 1.2f;
    P.eyes = null;
    P.ly = 0;
    SayV("boom.mark2");
    yield return 2.6f;
  }
}
