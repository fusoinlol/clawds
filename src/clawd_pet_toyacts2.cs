// Clawd the desktop pet, the toy box: more scenes for the things that had only two or three. The paints get courses of their own (he paints it over,
// paints himself, looks at it for a long time, the other one is the model or adds a dot), then the kite without wind and around him, a nap with the
// rod, a song for the plant, the car is polished, the jetpack is a fireplace, the blanket is a picnic. The words: clawd_pet_toylines6.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;

partial class ToyBox {
  void MoreUses() {
    U("paint", "paint.over", (b, i) => b.who == 1 ? 0.7 : 0.35, (b, i) => b.PaintOver(i));
    U("paint", "paint.face", (b, i) => b.who == 1 ? 0.7 : 0.4, (b, i) => b.PaintFace(i));
    U("paint", "paint.look", (b, i) => gal.Old("pic", b, true) == null ? 0 : b.who == 2 ? 0.8 : 0.4,
        (b, i) => b.PaintLook(i));
    U2("paint", "paint.model", (b, i) => 0.9, (b, i) => K.PaintModel(b, i));
    U2("paint", "paint.dot", (b, i) => 0.6, (b, i) => K.PaintDot(b, i));
    U("kite", "kite.blow", (b, i) => 0.8, (b, i) => b.KiteBlow(i));
    U("kite", "kite.wrap", (b, i) => b.who == 1 ? 0.9 : 0.5, (b, i) => b.KiteWrap(i));
    U("rod", "rod.nap", (b, i) => b.who == 2 ? 1.0 : 0.4, (b, i) => b.RodNap(i));
    U("rod", "rod.dance", (b, i) => b.who == 1 ? 0.9 : 0.3, (b, i) => b.RodFloss(i));
    U("plant", "plant.sing", (b, i) => 0.9, (b, i) => b.PlantSing(i));
    U("car", "car.wash", (b, i) => b.who == 2 ? 1.0 : 0.6, (b, i) => b.CarWash(i));
    U("jet", "jet.fire", (b, i) => b.who == 2 ? 1.1 : 0.4, (b, i) => b.JetFire(i));
    U("blanket", "blanket.picnic", (b, i) => 0.8, (b, i) => b.BlanketPicnic(i));
  }
  public int Portrait(Buddy b) {
    List<int> l = new List<int>();
    for (int i = 0; i < ToyPics.L.Count; i++) if (ToyPics.L[i].who == b.who && ToyPics.L[i].portrait) l.Add(i);
    return l.Count == 0 ? -1 : l[R.Next(l.Count)];
  }
}

partial class Buddy {
  // paint on his face, 0 to 1 (Things.Dabs)
  public float dabs;
  // a few strokes at the easel: the picture c grows from step "from" to step "to"
  public IEnumerator Strokes(ToyItem it, int c, int from, int to, float len) {
    it.q.c = c;
    for (int i = from; i < to && it.Free; i++) {
      it.leanTill = Now + 6;
      it.q.n = 1 + rnd.Next(4);
      dir = it.b.x > X ? 1 : -1;
      P.turn = 44;
      P.lx = dir * 0.6f;
      P.ly = -0.2f;
      double t0 = Now;
      bool put = false;
      float wide = who == 1 ? 1 : 0.45f;
      while (Now - t0 < len && it.Free) {
        P.a1 = 1.1f + wide * 0.6f * Sin2(Now * 11);
        P.f1 = 2.6f + wide * 0.8f * Sin2(Now * 7);
        P.lean = wide * 3 * Sin2(Now * 5.5);
        if (!put && Now - t0 > len * 0.6f) {
          put = true;
          it.q.d = i + 1;
        }
        yield return null;
      }
    }
    P.lean = 0;
    P.lx = P.ly = 0;
  }
  bool AtEasel(ToyItem it) { return it.Free && Near(it, 14); }
  // half way through he does not like it any more. Over it with the big brush, and quickly something better
  public IEnumerator PaintOver(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free || !Near(it, 8)) yield break;
    int c = Bx.NextPic(this, null);
    ToyPic p = ToyPics.Get(c);
    if (p == null) yield break;
    it.q.d = 0;
    it.leanTill = Now + 6;
    SayV("toy.paint.go");
    yield return 1.4f;
    int half = Math.Max(1, p.steps.Length * 2 / 3);
    yield return Strokes(it, c, 0, half, 1.1f);
    if (!AtEasel(it)) yield break;
    it.leanTill = Now + 9;
    DryArms();
    P.turn = 36;
    P.lid = 0.4f;
    P.lean = -5;
    yield return 1.3f;
    P.lid = 0;
    P.eyes = who == 2 ? "grumpy" : "sad";
    SayV("toy.paint.bad");
    yield return 2;
    if (!AtEasel(it)) yield break;
    P.eyes = "strain";
    P.turn = 44;
    P.lean = 5;
    for (int i = half; i > 0 && AtEasel(it); i--) {
      P.a1 = 1.9f;
      P.f1 = 3.4f;
      yield return 0.13f;
      P.a1 = 0.6f;
      it.q.d = i - 1;
      q.v -= 2;
      yield return 0.13f;
    }
    K.FxAt(mon, "puff", it.b.x, it.b.High - 6 * u, 3, -14, System.Drawing.Color.Empty);
    P.lean = 0;
    P.eyes = null;
    DryArms();
    yield return 0.5f;
    if (!AtEasel(it)) yield break;
    int c2 = Bx.NextPic(this, null);
    for (int i = 0; i < 6 && c2 == c; i++) c2 = Bx.NextPic(this, null);
    p = ToyPics.Get(c2);
    if (p == null || c2 == c) yield break;
    it.q.d = 0;
    yield return Strokes(it, c2, 0, p.steps.Length, 0.5f);
    if (!AtEasel(it) || it.q.d < p.steps.Length) yield break;
    DryArms();
    Bx.Shown(p);
    it.leanTill = Now + Rnd(120, 260);
    P.turn = 16;
    P.eyes = who == 1 ? "star" : "happy";
    q.v += 3;
    SayV("toy.paint.better");
    yield return 2.6f;
    P.eyes = null;
    if (!AtEasel(it) || it.q.c != c2 || it.q.d < p.steps.Length) yield break;
    yield return HangUp(Bx.gal.OffEasel(this, p, it, null, 0));
    DryArms();
  }
  // he thinks with the brush in his paw. It leaves traces
  public IEnumerator PaintFace(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free || !Near(it, 8)) yield break;
    int c = Bx.NextPic(this, null);
    ToyPic p = ToyPics.Get(c);
    if (p == null) yield break;
    it.q.d = 0;
    yield return Strokes(it, c, 0, 1, 1.0f);
    dabs = 0;
    P.prop = "toys";
    for (int i = 0; i < 3 && AtEasel(it); i++) {
      it.leanTill = Now + 8;
      P.turn = 26;
      P.ly = -0.7f;
      P.lid = 0.3f;
      P.a1 = 2.3f;
      P.f1 = 0.6f;
      yield return 0.35f;
      for (int j = 0; j < 3; j++) {
        P.a1 = 2.5f;
        yield return 0.1f;
        P.a1 = 2.2f;
        yield return 0.1f;
      }
      dabs = (i + 1) / 3f;
      P.lid = 0;
      P.ly = 0;
      if (i < 2) yield return Strokes(it, c, i + 1, Math.Min(p.steps.Length, i + 2), 0.9f);
    }
    DryArms();
    if (surf != "ground") {
      dabs = 0;
      P.prop = null;
      yield break;
    }
    P.turn = 4;
    P.eyes = null;
    LookCursor(false);
    yield return 0.9f;
    SayV("toy.paint.face");
    yield return 2.4f;
    P.a0 = P.a1 = 1.5f;
    P.eyes = "big";
    yield return 0.7f;
    SayV("toy.paint.face2");
    P.eyes = who == 1 ? "star" : "cool";
    yield return 2.2f;
    DryArms();
    P.lx = P.ly = 0;
    P.eyes = "closed";
    for (int i = 2; i >= 0; i--) {
      P.a1 = 1.8f;
      P.f1 = 3;
      yield return 0.18f;
      P.a1 = 0.9f;
      yield return 0.16f;
      dabs = i / 3f;
    }
    DryArms();
    yield return Shake();
    dabs = 0;
    P.prop = null;
    P.eyes = null;
    if (it.Free) it.q.d = 0;
    yield return 0.3f;
  }
  // a picture that is done long ago (clawd_pet_madeacts.cs). When there is none he paints one
  public IEnumerator PaintLook(ToyItem it) {
    Work w = Bx.gal.Old("pic", this, true);
    if (w == null) {
      yield return PaintPic(it);
      yield break;
    }
    if (Has(it)) yield return SetDown(it, 1);
    yield return MadeSign(w);
  }
  // no wind today. He waits, holds up a wet paw, and in the end he blows himself
  public IEnumerator KiteBlow(ToyItem it) {
    if (!Has(it)) yield break;
    Hold(it, "arms");
    P.turn = 30;
    P.ly = -0.8f;
    SayV("toy.kite.nowind");
    yield return 2;
    if (!Has(it)) yield break;
    P.a1 = 2.5f;
    P.f1 = 1;
    P.eyes = "closed";
    yield return 1.6f;
    P.eyes = "sad";
    P.a1 = 0.8f;
    yield return 1.2f;
    if (!Has(it)) yield break;
    dir = Inward;
    P.turn = 44;
    Bx.ToScene(it);
    double t0 = Now;
    float x0 = X + dir * 15 * u, y0 = mon.ground - 15 * u, lift = 0;
    SayV("toy.kite.blow");
    int n = 0;
    while (Has(it) && surf == "ground" && Now - t0 < 7.5) {
      float e = (float)(Now - t0), z = e % 1.5f;
      bool blow = z > 0.45f && z < 1.05f;
      P.puff = z < 0.45f;
      P.mouth = blow ? "o" : null;
      P.eyes = blow ? "closed" : "strain";
      P.lean = blow ? 8 : -7;
      lift += ((blow ? 1 : 0) - lift) * Math.Min(1, K.dtNow * (blow ? 7 : 1.7f));
      if (blow && n < (int)(e / 1.5f) + 1) {
        n++;
        V h = OnBody(9, -5);
        K.Puff(h.x, h.y, dir, s);
      }
      it.b.x += (x0 + dir * 9 * u * lift - it.b.x) * Math.Min(1, K.dtNow * 6);
      it.b.y += (y0 - 22 * u * lift - it.b.y) * Math.Min(1, K.dtNow * 6);
      it.b.a = dir * (0.5f - 0.5f * lift + 0.12f * Sin2(e * 9) * lift);
      it.q.b = lift;
      it.q.a = 0.4f + 0.5f * lift;
      it.b.Turned();
      yield return null;
    }
    P.puff = false;
    P.mouth = null;
    P.lean = 0;
    if (!Has(it)) yield break;
    P.dizzy = true;
    P.eyes = "x";
    Hold(it, "arms");
    yield return 1.5f;
    P.dizzy = false;
    P.eyes = null;
    SayV("toy.kite.blow2");
    yield return 2.2f;
  }
  // a gust from the wrong side: round and round him it goes, and then he is a parcel
  public IEnumerator KiteWrap(ToyItem it) {
    if (!Has(it)) yield break;
    int d = Inward;
    dir = d;
    P.turn = 34;
    SayV("toy.kite.go");
    yield return 1.4f;
    if (!Has(it)) yield break;
    Bx.ToScene(it);
    double t0 = Now;
    float len = 10 * u;
    while (Has(it) && surf == "ground" && Now - t0 < 3) {
      float e = (float)(Now - t0);
      len = Lerp(8 * u, 46 * u, Ease(e / 1.6f));
      P.a1 = 1.7f;
      P.lean = -6;
      P.lx = dir * 0.6f;
      P.ly = -0.9f;
      P.eyes = "happy";
      KiteAt(it, len, e, 0.1f);
      yield return null;
    }
    if (!Has(it)) yield break;
    P.eyes = "big";
    SayV("toy.kite.turns", 1);
    t0 = Now;
    while (Has(it) && surf == "ground" && Now - t0 < 3.6) {
      float e = (float)(Now - t0), k = e / 3.6f, a = 0.7f + e * (4.2f + 2.2f * k), r = Lerp(46, 12, Ease(k)) * u;
      V c = Centre;
      float x = c.x + d * r * (float)Math.Cos(a), y =
          Math.Min(mon.ground - 6 * u, c.y - 8 * u * (1 - k) - r * 0.72f * (float)Math.Sin(a));
      it.b.x += (x - it.b.x) * Math.Min(1, K.dtNow * 14);
      it.b.y += (y - it.b.y) * Math.Min(1, K.dtNow * 14);
      it.b.a = a * -d * 0.6f;
      it.q.b = 0.8f;
      it.q.a = 0.9f;
      it.b.Turned();
      dir = Math.Cos(a) * d > 0 ? 1 : -1;
      P.turn = 40 * (float)Math.Abs(Math.Cos(a));
      P.lx = dir * 0.8f;
      P.ly = -(float)Math.Sin(a);
      PointFLine(it, c);
      yield return null;
    }
    if (!Has(it)) yield break;
    Hold(it, "belly");
    DryArms();
    P.turn = 0;
    P.a0 = P.a1 = -0.2f;
    P.hip = 2;
    P.eyes = "x";
    q.v -= 5;
    P.lx = P.ly = 0;
    yield return 1.1f;
    P.eyes = null;
    LookCursor(false);
    SayV("toy.kite.parcel");
    yield return 2.4f;
    if (!Has(it)) yield break;
    t0 = Now;
    P.eyes = "strain";
    while (Has(it) && Now - t0 < 1.5) {
      P.bx = 0.8f * Sin2(Now * 19);
      P.lean = 6 * Sin2(Now * 13);
      yield return null;
    }
    P.bx = P.lean = 0;
    P.hip = 3;
    if (!Has(it)) yield break;
    P.a0 = P.a1 = 2;
    q.v += 5;
    Toss(it, d * 130 * s, -230 * s, d * 3);
    P.eyes = "happy";
    yield return 0.6f;
    SayV("toy.kite.free");
    yield return 2;
    DryArms();
    P.eyes = null;
  }
  void PointFLine(ToyItem it, V c) {
    System.Drawing.PointF p = it.b.Out(0, 0);
    Bx.Line(mon, c.x, c.y, p.X, p.Y, 2 * u, LINE);
  }
  // he falls asleep over it. The one time something bites
  public IEnumerator RodNap(ToyItem it) {
    dir = Inward;
    yield return RodSeat();
    if (!Has(it)) yield break;
    Hold(it, "paw");
    it.tip = 24;
    it.q.b = 1;
    P.turn = 46;
    SayV("toy.rod.quiet");
    double t0 = Now, zz = Now + 4;
    float bite = Rnd(9, 13);
    bool said = false;
    while (Has(it) && Now - t0 < bite + 4.4f) {
      float e = (float)(Now - t0);
      V p = Bx.RodTip(it);
      float hx = LineX(p.x + dir * 3 * u), hy = LineY(hx);
      bool pulls = e > bite && e < bite + 2.6f;
      P.eyes = e < 2.2f ? null : e < 3.6f ? "sleepy" : e < bite + 2.9f ? "sleep" : "big";
      P.lean = e < 3.6f ? 0 : pulls ? 5 * Sin2(e * 9) : e < bite + 2.9f ? 5 : -6;
      if (e > 3.6f && e < bite && Now > zz) {
        zz = Now + 1.8;
        V h = OnBody(6, -9);
        K.Zed(this, h.x, h.y);
      }
      if (pulls) {
        it.q.a = 0.6f + 0.35f * Sin2(e * 22);
        hx += 3 * u * Sin2(e * 26);
        it.tip = 24 + 7 * Sin2(e * 13);
      } else {
        it.q.a *= 0.9f;
        it.tip = 24;
      }
      Bx.RodLine(it, hx, hy, 0, LINE);
      if (e > bite + 2.9f && !said) {
        said = true;
        q.v += 5;
        K.Bang(this);
      }
      yield return null;
    }
    it.q.a = it.q.b = 0;
    if (!Has(it)) yield break;
    P.lean = 0;
    P.eyes = null;
    SayV("toy.rod.missed");
    yield return 2.2f;
  }
  // with a rod in his paw he is a conductor. Or a wizard
  public IEnumerator RodFloss(ToyItem it) {
    if (!Has(it)) yield break;
    Hold(it, "paw");
    it.tip = -14;
    P.turn = 14;
    P.eyes = "closed";
    yield return 0.5f;
    SayV("toy.rod.magic");
    double t0 = Now;
    int n = 0;
    while (Has(it) && Now - t0 < 6.4) {
      float e = (float)(Now - t0), k = Sin2(e * 4.2);
      P.a1 = 1.5f + 0.7f * k;
      it.tip = -14 + 30 * k;
      P.a0 = 1.3f - 0.6f * k;
      P.lean = 6 * Sin2(e * 2.1);
      if (e > 1.2f * (n + 1)) {
        n++;
        q.v += 2;
        V p = Bx.RodTip(it);
        K.Spark(p.x, p.y, 5);
      }
      yield return null;
    }
    P.lean = 0;
    if (!Has(it)) yield break;
    it.tip = 0;
    P.eyes = "big";
    P.a1 = 2.3f;
    yield return 0.8f;
    LookCursor(false);
    SayV("toy.rod.magic2");
    yield return 2.2f;
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // it is said to help
  public IEnumerator PlantSing(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 36;
    EyesOn(it);
    SayV("toy.plant.sing");
    yield return 1.8f;
    double t0 = Now, nn = Now;
    while (it.Free && Now - t0 < 7) {
      float e = (float)(Now - t0), k = Sin2(e * 3.1);
      P.mouth = e % 0.8f < 0.45f ? "o" : null;
      P.eyes = "closed";
      P.lean = 6 * k;
      P.a0 = 0.8f + 0.5f * k;
      P.a1 = 0.8f - 0.5f * k;
      Bx.Lean(it, 0.8f * k, 0.2);
      if (Now > nn) {
        nn = Now + 1.1;
        V h = Head;
        Bx.Notes(it, 1, "#8FE07A");
      }
      yield return null;
    }
    P.mouth = null;
    P.lean = 0;
    DryArms();
    P.eyes = null;
    yield return 0.6f;
    if (!it.Free) yield break;
    Bx.Lean(it, dir * -0.7f, 0.5);
    yield return 0.7f;
    Bx.Lean(it, 0, 0.1);
    P.eyes = "happy";
    SayV("toy.plant.sing2");
    yield return 2.2f;
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // it is washed and polished until it shines, and nobody may touch it
  public IEnumerator CarWash(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 44;
    SayV("toy.car.wash");
    yield return 1.4f;
    for (int i = 0; i < 3 && it.Free && Near(it, 9); i++) {
      double t0 = Now;
      P.lean = 8;
      P.eyes = i == 1 ? "strain" : null;
      while (Now - t0 < 1.3 && it.Free) {
        float e = (float)(Now - t0);
        P.a1 = 0.9f + 0.35f * Sin2(e * 15);
        P.f1 = 3 + 0.8f * Sin2(e * 15 + 1.5f);
        P.a0 = 0.5f;
        yield return null;
      }
      P.lean = -3;
      DryArms();
      if (it.Free) K.FxAt(mon, "bubble", it.b.x, it.b.High, 2, -16, Ink.H("#CFEFFF"));
      yield return 0.45f;
    }
    P.lean = 0;
    if (!it.Free) yield break;
    K.SparkAt(mon, it.b.x, it.b.High, 9);
    P.eyes = "star";
    yield return 0.8f;
    SayV("toy.car.shine");
    yield return 2.3f;
    P.eyes = null;
  }
  // on its smallest flame it is a fireplace
  public IEnumerator JetFire(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1.5f);
    if (!it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 42;
    P.a1 = 1;
    P.f1 = 3;
    yield return 0.3f;
    it.q.a = 0.4f;
    DryArms();
    yield return 0.4f;
    yield return SitDown(false);
    SayV("toy.jet.fire");
    double t0 = Now;
    while (it.Free && Now - t0 < 9) {
      float e = (float)(Now - t0);
      it.q.a = 0.34f + 0.08f * Sin2(e * 7);
      P.a0 = P.a1 = 0.95f + 0.05f * Sin2(e * 3);
      P.f0 = P.f1 = 2.6f;
      P.lean = 3;
      P.eyes = e > 2.5f ? "closed" : "happy";
      P.q = -0.02f + 0.02f * Sin2(e * 1.7);
      yield return null;
    }
    it.q.a = 0;
    DryArms();
    P.lean = P.q = 0;
    P.eyes = null;
    yield return 0.4f;
    SayV("toy.jet.fire2");
    yield return 2.2f;
  }
  // everything is there but the food
  public IEnumerator BlanketPicnic(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free || !Near(it, 8)) yield break;
    yield return ClimbOn(it, 0);
    if (!On(it)) yield break;
    P.sit = 1;
    P.turn = 12;
    P.eyes = "happy";
    it.q.a = 1;
    yield return 0.6f;
    SayV("toy.blanket.picnic");
    yield return 2.4f;
    ToyItem c = CakeThere;
    if (On(it) && c != null && c.q.n < 8) {
      dir = c.b.x > X ? 1 : -1;
      P.turn = 34;
      EyesOn(c);
      P.eyes = "star";
      SayV("toy.blanket.cake");
      yield return 2.4f;
    } else {
      for (int i = 0; i < 3 && On(it); i++) {
        P.a1 = 1.5f;
        P.f1 = 1;
        P.mouth = "o";
        yield return 0.22f;
        P.a1 = 0.9f;
        P.mouth = null;
        P.eyes = "closed";
        yield return 0.35f;
      }
      DryArms();
      if (!On(it)) yield break;
      SayV("toy.blanket.air");
      yield return 2.3f;
    }
    P.eyes = "closed";
    double t0 = Now;
    while (On(it) && Now - t0 < 4) {
      P.q = -0.03f + 0.03f * Sin2((Now - t0) * 2);
      yield return null;
    }
    P.q = 0;
    P.eyes = null;
    if (On(it)) yield return HopOff(it, Inward);
  }
}

partial class PetBrain {
  // the other one stands there and must not move
  public IEnumerator PaintModel(Buddy a, ToyItem it) {
    Buddy o = Other(a);
    yield return Meet(44 * a.u, "walk");
    if (!Together) yield break;
    cb = a;
    if (a.Has(it)) yield return Par(a.SetDown(it, 1), Nothing(0.1));
    if (!it.Free || !Together || !a.Near(it, 9)) yield break;
    int c = Box.Portrait(a);
    ToyPic p = ToyPics.Get(c);
    if (p == null) yield break;
    FaceBoth(36);
    a.SayV("toy.paint.model");
    yield return 1.8f;
    o.dir = a.X > o.X ? 1 : -1;
    o.P.turn = 26;
    o.P.a0 = 2.1f;
    o.P.a1 = 0.8f;
    o.P.eyes = o.who == 1 ? "star" : "cool";
    it.q.d = 0;
    int n = p.steps.Length, h = Math.Max(1, n / 2);
    yield return Par(a.Strokes(it, c, 0, h, 1.2f), o.Pose(false));
    if (!it.Free || !Together) yield break;
    it.leanTill = tNow + 30;
    cb = o;
    o.SayV("toy.paint.arm");
    yield return Par(a.Glance(), o.Pose(true));
    cb = a;
    a.SayV("toy.paint.still");
    yield return Par(a.Strokes(it, c, h, n, 1.0f), o.Pose(true));
    if (!it.Free || !Together || it.q.d < n) yield break;
    a.Dry(0);
    o.P.bx = 0;
    o.P.eyes = null;
    o.Dry(-5);
    yield return 0.8f;
    Box.Shown(p);
    it.leanTill = tNow + Rnd(120, 260);
    cb = a;
    a.P.turn = 20;
    a.P.eyes = "happy";
    a.SayV("toy.pic." + p.name);
    yield return 2.6f;
    cb = o;
    o.SayV("toy.pic.answer");
    yield return 2.2f;
    A.P.eyes = B.P.eyes = null;
    cb = a;
    if (it.Free && Together && it.q.c == c && it.q.d >= n) {
      Work w = Box.gal.OffEasel(a, p, it, null, 0);
      yield return a == A ? Par(a.HangUp(w), Nothing(0.1)) : Par(Nothing(0.1), a.HangUp(w));
      a.Dry(0);
    }
    cb = A;
  }
  // it is finished. Then the other one comes, and adds a dot
  public IEnumerator PaintDot(Buddy a, ToyItem it) {
    Buddy o = Other(a);
    yield return Meet(40 * a.u, "walk");
    if (!Together) yield break;
    cb = a;
    if (a.Has(it)) yield return Par(a.SetDown(it, 1), Nothing(0.1));
    if (!it.Free || !Together || !a.Near(it, 9)) yield break;
    int c = Box.NextPic(a, null);
    ToyPic p = ToyPics.Get(c);
    if (p == null) yield break;
    int n = p.steps.Length;
    it.q.c = c;
    it.q.d = Math.Max(0, n - 1);
    yield return Par(a.Strokes(it, c, n - 1, n, 1.4f), Nothing(0.1));
    if (!it.Free) yield break;
    a.Dry(0);
    a.P.turn = 18;
    a.P.eyes = "happy";
    cb = a;
    a.SayV("toy.paint.done");
    yield return 2;
    it.leanTill = tNow + 30;
    cb = o;
    o.P.eyes = "sly";
    yield return Par(Nothing(0.1), o.Beside(it, 1.5f, "sneak"));
    if (!it.Free || !Together || !o.Near(it, 8)) yield break;
    o.dir = it.b.x > o.X ? 1 : -1;
    o.P.turn = 46;
    o.P.a1 = 1.4f;
    o.P.f1 = 3;
    o.P.lean = 6;
    yield return 0.45f;
    it.q.n = 1 + rnd.Next(4);
    o.Dry(-2);
    o.P.lean = 0;
    o.SayV("toy.paint.dot");
    a.P.eyes = "big";
    yield return 1.9f;
    cb = a;
    bool likes = Chance(0.5);
    a.P.eyes = likes ? "star" : "grumpy";
    a.SayV(likes ? "toy.paint.dotyes" : "toy.paint.dotno");
    yield return 2.4f;
    A.P.eyes = B.P.eyes = null;
    if (it.Free && Together && it.q.c == c && it.q.d >= n) {
      Box.Shown(p);
      Work w = Box.gal.OffEasel(a, p, it, "dot", rnd.Next(77));
      yield return a == A ? Par(a.HangUp(w), Nothing(0.1)) : Par(Nothing(0.1), a.HangUp(w));
      a.Dry(0);
    }
    cb = A;
  }
}
partial class Buddy {
  // holds his arms up, after a while they begin to tremble
  public IEnumerator Pose(bool tired) {
    double t0 = Now;
    while (Now - t0 < 4.5) {
      if (tired) {
        P.bx = 0.35f * Sin2(Now * 31);
        P.a0 = 1.9f + 0.12f * Sin2(Now * 27);
        P.eyes = "strain";
      }
      yield return null;
    }
    P.bx = 0;
  }
  public void Dry(float squash) {
    DryArms();
    q.v += squash;
  }
  public IEnumerator Glance() {
    P.turn = 24;
    P.a1 = 1.6f;
    P.eyes = "wink";
    yield return 1.2f;
    P.eyes = null;
  }
}
