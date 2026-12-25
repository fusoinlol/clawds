// Clawd the desktop pet, the toy box: what they do with the nuke while they have no idea what it is. A bench, a drum, a table, a horse,
// somebody with a name who listens.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class ToyBox {
  void NukeInit() {
    Func<ToyItem, double> early = delegate(ToyItem i) { return 1.4 - 0.8 * Ripe(i); }, late = delegate(ToyItem i) {
      return 0.35 + 1.5 * Ripe(i);
    };
    U("nuke", "nuke.name", (b, i) => i.name == null ? 3.0 : 0, (b, i) => b.NukeName(i));
    U("nuke", "nuke.sit", (b, i) => early(i), (b, i) => b.NukeSit(i));
    U("nuke", "nuke.knock", (b, i) => early(i), (b, i) => b.NukeKnock(i));
    U("nuke", "nuke.drum", (b, i) => b.who == 1 ? early(i) : 0.5, (b, i) => b.NukeDrum(i));
    U("nuke", "nuke.measure", (b, i) => b.who == 1 ? early(i) : 0.2, (b, i) => b.NukeMeasure(i));
    U("nuke", "nuke.fan", (b, i) => 1.0, (b, i) => b.NukeFan(i));
    U("nuke", "nuke.horse", (b, i) => b.who == 1 ? 1.1 : 0.2, (b, i) => b.NukeHorse(i));
    U("nuke", "nuke.nap", (b, i) => b.who == 2 ? late(i) + 0.4 : 0.2, (b, i) => b.NukeNap(i));
    U("nuke", "nuke.polish", (b, i) => late(i), (b, i) => b.NukePolish(i));
    U("nuke", "nuke.scarf", (b, i) => i.q.on ? 0 : b.who == 2 ? 1.6 : 0.4, (b, i) => b.NukeScarf(i));
    U("nuke", "nuke.bell", (b, i) => late(i), (b, i) => b.NukeBell(i));
    U("nuke", "nuke.cake", (b, i) => LoadOf(i, "cake") != null ? If(LoadOf(i, "cake").q.n < 8, 6)
        : If(b.CakeThere != null, 2.0), (b, i) => b.NukeCake(i));
    U("nuke", "nuke.duck", (b, i) => LoadOf(i, "duck") != null ? 5 : If(b.Lies("duck") != null, 1.8),
        (b, i) => b.NukeDuck(i));
    U("nuke", "nuke.tuck", (b, i) => LoadOf(i, "blanket") != null ? 5 : If(b.Lies("blanket") != null, 1.8),
        (b, i) => b.NukeTuck(i));
    U2("nuke", "nuke.bench", (b, i) => 1.4, (b, i) => K.NukeBench(b, i));
  }
}

partial class PetBrain {
  // the two of them on it, side by side, looking at nothing in particular
  public IEnumerator NukeBench(Buddy a, ToyItem it) {
    // one at each end, the red button between them
    if (a.Has(it)) yield return ParOf(a, a.SetDown(it, 1), null);
    if (!it.Free || !Together) yield break;
    Buddy o = Other(a);
    int sd = a.X < it.b.x ? -1 : 1;
    yield return ParOf(a, a.Beside(it, 1, "walk"), o.BesideAt(it, -sd));
    if (!it.Free || !Together) yield break;
    yield return ParOf(a, a.ClimbOn(it, sd * 9.3f), null);
    if (!a.On(it)) yield break;
    if (!o.Near(it, 14)) {
      yield return ParOf(a, a.HopOff(it, sd), null);
      yield break;
    }
    a.P.dangle = 1;
    a.P.turn = 14;
    // it carries one of them (rider); the other one is held at his place beside him
    float x1 = -sd * 9.3f, x0 = o.X;
    double t0 = tNow;
    o.P.over = "#loose";
    o.P.a0 = o.P.a1 = 1.8f;
    it.b.pass.Add(Box.PostOf(o));
    while (tNow - t0 < 0.45 && a.On(it)) {
      float k = (float)((tNow - t0) / 0.45), tx = it.b.x + x1 * it.b.k, top = (it.mon.ground - it.b.TopAt(tx)) / o.u;
      o.X = x0 + (tx - x0) * k;
      o.P.dy = top * k + 10 * 4 * k * (1 - k);
      yield return null;
    }
    o.P.over = null;
    o.P.a0 = o.P.a1 = 0;
    o.Jolt(-5, 0);
    o.P.dangle = 1;
    o.P.turn = 14;
    double until = tNow + 15.5, next = tNow + 0.8;
    int n = 0;
    while (tNow < until && a.On(it) && Together) {
      float tx = it.b.x + x1 * it.b.k;
      if (Math.Abs(tx - o.X) > 3 * o.u) break;
      o.X = tx;
      o.P.dy = (it.mon.ground - it.b.TopAt(tx)) / o.u;
      a.dir = o.X > a.X ? 1 : -1;
      o.dir = -a.dir;
      if (tNow > next && n < 4) {
        Buddy s1 = n % 2 == 0 ? a : o;
        cb = s1;
        s1.SayV("nuke.bench" + (n + 1));
        n++;
        next = tNow + 3.5;
      }
      foreach (Buddy b in new Buddy[] { A, B }) b.P.lean = 2.5f * (float)Math.Sin(tNow * 1.5 + b.id);
      yield return null;
    }
    foreach (Buddy b in new Buddy[] { A, B }) {
      b.P.lean = 0;
      b.P.dangle = 0;
    }
    cb = o;
    o.HopFrom(it, -sd);
    yield return ParOf(a, a.HopOff(it, sd), null);
    yield return 0.6f;
    cb = A;
  }
}

partial class Buddy {
  // to the other side of it than the first one, around it if need be
  public IEnumerator BesideAt(ToyItem it, int sd) {
    it.b.pass.Add(Bx.PostOf(this));
    yield return Go(Room(it.b.x + sd * (it.Half + 8 * u)), "walk");
    dir = -sd;
    P.turn = 44;
  }
  public void HopFrom(ToyItem it, int sd) {
    P.dy = 0;
    float h = Math.Max(dyS.x, 0);
    dyS.Snap(0);
    P.dangle = 0;
    Y = mon.ground - h * u;
    surf = "air";
    winH = IntPtr.Zero;
    VX = sd * 90 * s;
    VY = -120 * s;
    fallFrom = Y;
    airSince = K.tNow;
    goalX = float.NaN;
    tumble = false;
    ball = rolling = false;
    it.b.pass.Add(Bx.PostOf(this));
  }
  static readonly string[] NAMES1 = { "Greg the Great", "Captain Melon", "Big Kevin", "Sir Hum", "Rocky" }, NAMES2 =
      { "Brian", "Melonie", "Auntie Green", "Pickle", "Uncle Bob" };
  public IEnumerator NukeName(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 2);
    yield return Beside(it, 4, null);
    if (!it.Free) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 36;
    P.ly = 0.3f;
    SayV("nuke.name");
    yield return 2.4f;
    P.a1 = 1.6f;
    P.eyes = "closed";
    yield return 1.2f;
    P.a1 = 0;
    string[] l = who == 1 ? NAMES1 : NAMES2;
    it.name = l[rnd.Next(l.Length)];
    Bx.nukeName = it.name.Replace(' ', '_');
    Bx.dirty = true;
    P.eyes = "star";
    q.v += 3;
    SayV("nuke.name2", 0, null, it.name);
    yield return 2.6f;
    P.eyes = "happy";
    yield return Beside(it, 0.3f, null);
    if (!it.Free) yield break;
    P.a1 = 0.7f;
    for (int i = 0; i < 2; i++) {
      P.f1 = 3;
      yield return 0.12f;
      P.f1 = 0.5f;
      yield return 0.18f;
    }
    DryArms();
    Buddy o = Next2;
    if (o != null && o.Free && !o.Asleep) {
      K.MyTurn(o);
      o.Over("name", o.Speak("nuke.name3", 1.8));
      K.MyTurn(this);
    }
    yield return 1.4f;
    P.eyes = null;
    P.ly = 0;
  }
  // its time has come, and something keeps it waiting: up to it, a look, a sniff, a tap, an ear on it when it hums, and off again
  public IEnumerator NukeNear(ToyItem it) {
    toyNow = null;
    yield return StandUp();
    if (surf != "ground") yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 34;
    P.lx = dir * 0.8f;
    P.ly = 0.1f;
    yield return Rnd(0.5, 1.1);
    P.lx = P.ly = 0;
    yield return Beside(it, 5, null);
    if (!it.Free || !Near(it, 12)) yield break;
    P.turn = 40;
    P.eyes = "big";
    P.lean = 5;
    P.ly = 0.3f;
    yield return Rnd(0.8, 1.4);
    P.lean = 0;
    P.ly = 0;
    P.eyes = null;
    yield return Beside(it, 0.6f, "walk");
    if (!it.Free || !Near(it, 8)) yield break;
    int what = rnd.Next(3);
    if (what != 1) {
      P.eyes = "closed";
      for (int i = 0; i < 4 && it.Free; i++) {
        P.lean = 12;
        P.q = -0.04f;
        yield return 0.13f;
        P.lean = 8;
        P.q = 0.02f;
        yield return 0.17f;
      }
      P.q = 0;
      P.lean = 0;
      P.eyes = "big";
      yield return 0.5f;
    }
    if (what != 0) {
      int n = 1 + rnd.Next(3);
      for (int i = 0; i < n && it.Free; i++) {
        P.a1 = 0.9f;
        P.f1 = 3;
        P.lean = 5;
        yield return 0.1f;
        P.f1 = 1.2f;
        Bx.NukeBump(it, 140);
        K.Spark(X + dir * 10 * u, Centre.y, 1);
        yield return 0.2f;
      }
      DryArms();
      P.lean = 0;
      yield return 0.5f;
    }
    if (it.armed && it.Free) {
      P.lean = 12;
      P.eyes = "closed";
      P.a1 = 0.5f;
      P.f1 = 3;
      yield return 1.7f;
      P.lean = 0;
      DryArms();
    }
    P.eyes = null;
    if (Chance(0.6)) {
      SayV("nuke.near");
      yield return 2.0f;
    }
    if (Chance(0.4)) {
      LookCursor(true);
      yield return 1.0f;
      P.lx = P.ly = 0;
    }
    if (surf != "ground") yield break;
    int away = X < it.b.x ? -1 : 1;
    float to = Room(X + away * Rnd(45, 110) * u);
    if (Math.Abs(to - X) < 20 * u) yield break;
    yield return Go(to, "walk");
    if (surf == "ground" && it.Free && Chance(0.5)) {
      dir = -away;
      P.turn = 34;
      P.lx = dir * 0.7f;
      yield return 1.1f;
      P.lx = 0;
    }
  }
  public IEnumerator NukeSit(ToyItem it) {
    yield return UpNear(it, 10 * it.face);
    if (!On(it)) yield break;
    P.dangle = 1;
    P.turn = 12;
    SayV("nuke.sit");
    double t0 = Now;
    bool two = false;
    while (On(it) && Now - t0 < 8) {
      float e = (float)(Now - t0);
      P.lean = 2.5f * Sin2(e * 1.6);
      P.eyes = "happy";
      if (e > 4.2 && !two) {
        two = true;
        if (it.name != null) SayV("nuke.sit.name", 0, null, it.name);
        else SayV("nuke.sit2");
      }
      yield return null;
    }
    P.lean = 0;
    if (On(it)) yield return HopOff(it, Inward);
    P.eyes = null;
  }
  public IEnumerator NukeKnock(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    yield return Beside(it, 0.3f, null);
    if (!it.Free || !Near(it, 6)) yield break;
    for (int i = 0; i < 3; i++) {
      P.a1 = 0.9f;
      P.f1 = 3;
      yield return 0.09f;
      P.f1 = 1.2f;
      K.Spark(X + dir * 10 * u, Centre.y, 1);
      yield return 0.13f;
    }
    DryArms();
    SayV("nuke.knock");
    yield return 1.7f;
    P.lean = 12;
    P.eyes = "closed";
    P.a1 = 0.5f;
    P.f1 = 3;
    yield return 1.9f;
    P.lean = 0;
    DryArms();
    P.eyes = "big";
    yield return 0.4f;
    SayV("nuke.knock2");
    yield return 2.2f;
    P.eyes = null;
  }
  public IEnumerator NukeDrum(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    yield return Beside(it, 0.2f, null);
    if (!it.Free || !Near(it, 6)) yield break;
    P.turn = 46;
    SayV("nuke.drum");
    double t0 = Now, hit = 0;
    float rate = 9;
    while (it.Free && Now - t0 < 7) {
      float e = (float)(Now - t0);
      rate = e < 4 ? 9 : 15;
      P.a0 = 0.9f + 0.8f * Sin2(e * rate);
      P.a1 = 0.9f - 0.8f * Sin2(e * rate);
      P.f0 = P.f1 = 2.8f;
      P.lean = 5 + 2 * Sin2(e * rate * 2);
      P.eyes = e > 4 ? "closed" : "happy";
      P.q = 0.03f * Sin2(e * rate * 2);
      if (Now > hit) {
        hit = Now + 6.28 / rate;
        K.FxAt(mon, "note", it.b.x + dir * it.Half * 0.5f, it.b.High + 2 * u, 1, -13, dir * 40,
            Ink.H(rnd.Next(2) == 0 ? "#FFD25A" : "#8CE0FF"));
        it.q.c = Math.Max(it.q.c, 0.05f);
      }
      yield return null;
    }
    P.lean = P.q = 0;
    DryArms();
    P.eyes = "star";
    SayV("nuke.drum2");
    yield return 2;
    P.eyes = null;
  }
  // he lays himself down along it, one Clawd after the other
  public IEnumerator NukeMeasure(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free) yield break;
    int sd = X < it.b.x ? -1 : 1;
    it.b.pass.Add(Bx.PostOf(this));
    yield return Go(Room(it.b.x + sd * (it.Half + 2 * u)), "walk");
    if (!it.Free || surf != "ground") yield break;
    dir = -sd;
    SayV("nuke.measure");
    yield return 1.8f;
    int n = 0;
    float to = it.b.x - sd * (it.Half + 3 * u);
    while ((to - X) * dir > 0 && n < 8 && it.Free) {
      P.turn = 48;
      P.q = 0.12f;
      P.lean = 8;
      P.a1 = 2;
      P.f1 = 3;
      yield return 0.22f;
      P.q = -0.08f;
      float x0 = X, x1 = Room(X + dir * 13 * u);
      double t0 = Now;
      while (Now - t0 < 0.22) {
        X = Lerp(x0, x1, Ease((float)((Now - t0) / 0.22)));
        yield return null;
      }
      P.lean = 0;
      n++;
      yield return 0.12f;
      if (Math.Abs(X - x0) < 2 * u) break;
    }
    P.q = 0;
    DryArms();
    P.turn = 10;
    P.eyes = "star";
    SayV("nuke.measure2", 0, null, Num(Math.Max(2, n)));
    yield return 2.4f;
    P.eyes = null;
  }
  public IEnumerator NukeFan(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free) yield break;
    float nose = it.b.x + it.face * (it.Half + 8.5f * u);
    if (nose < mon.Min || nose > mon.Max) {
      yield return NukeKnock(it);
      yield break;
    }
    it.b.pass.Add(Bx.PostOf(this));
    yield return Go(nose, "walk");
    if (!it.Free || surf != "ground") yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 46;
    SayV("nuke.fan");
    yield return 1.4f;
    for (int i = 0; i < 4; i++) {
      P.a1 = 1.4f;
      P.f1 = 3;
      yield return 0.1f;
      P.a1 = 0.3f;
      it.prop = Math.Min(1500, it.prop + 420);
      yield return 0.12f;
    }
    DryArms();
    P.eyes = "closed";
    double t1 = Now, pf = 0;
    while (Now - t1 < 5.2 && it.Free) {
      float e = (float)(Now - t1);
      it.prop = Math.Max(it.prop, 1300 - 180 * e);
      P.lean = -4 + Sin2(e * 6);
      P.eyes = "closed";
      if (Now > pf) {
        pf = Now + 0.16;
        PFx f = K.Fx("puff", X + dir * 7 * u, Centre.y + Rnd(-5, 5) * u);
        f.vx = -dir * Rnd(120, 200) * s;
        f.vy = Rnd(-14, 14) * s;
        f.drag = 1.5f;
        f.life = 0.5f;
        f.size = Rnd(0.2, 0.4);
      }
      yield return null;
    }
    P.lean = 0;
    P.eyes = "happy";
    SayV("nuke.fan2");
    yield return 2;
    P.eyes = null;
  }
  public IEnumerator NukeHorse(ToyItem it) {
    yield return UpNear(it, 9 * it.face);
    if (!On(it)) yield break;
    dir = it.face;
    P.turn = 46;
    SayV("nuke.horse", 1);
    yield return 1.3f;
    double t0 = Now, hop = 0;
    while (On(it) && Now - t0 < 6.5) {
      float e = (float)(Now - t0), k = Sin2(e * 7);
      P.a1 = 1.9f + 0.4f * Sin2(e * 11);
      P.a0 = 0.5f;
      P.f0 = 2;
      P.lean = 9 * k;
      it.oy = 2.2f * Math.Max(0, k);
      P.eyes = "happy";
      if (k > 0.9f && Now > hop && it.b.on == 1) {
        hop = Now + 0.6;
        Bx.Push(this, it, it.face * 40 * s, -60 * s, 0.1f * it.face);
      }
      yield return null;
    }
    it.oy = 0;
    if (!On(it)) yield break;
    P.lean = 0;
    DryArms();
    SayV("nuke.horse2");
    yield return 1.9f;
    yield return HopOff(it, it.face);
    P.eyes = null;
  }
  // next to the button. Very next to it
  public IEnumerator NukeNap(ToyItem it) {
    yield return UpNear(it, 9 * it.face);
    if (!On(it)) yield break;
    P.loaf = 1;
    P.turn = 24;
    P.eyes = "sleepy";
    SayV("nuke.nap", 2);
    yield return 2.2f;
    double t0 = Now, zz = Now;
    P.eyes = "sleep";
    while (On(it) && Now - t0 < 9) {
      P.q = -0.07f + 0.045f * Sin2((Now - t0) * 1.6);
      if (Now > zz) {
        zz = Now + 1.8;
        V h = OnBody(6, -9);
        K.Zed(this, h.x, h.y);
      }
      if (Now - t0 > 4 && Now - t0 < 5) it.rx -= it.face * K.dtNow * 2.6f;
      yield return null;
    }
    if (!On(it)) yield break;
    P.eyes = "sleepy";
    P.q = 0;
    SayV("nuke.nap2", 2);
    yield return 2;
    P.loaf = 0;
    yield return HopOff(it, Inward);
    P.eyes = null;
  }
  public IEnumerator NukePolish(ToyItem it) {
    yield return UpNear(it, 8.5f * it.face);
    if (!On(it)) yield break;
    dir = -it.face;
    P.turn = 44;
    SayV("nuke.polish");
    yield return 1.8f;
    yield return Rub(it, 5);
    if (!On(it)) yield break;
    P.eyes = "star";
    P.lean = 6;
    P.ly = 0.4f;
    SayV("nuke.polish2");
    yield return 2.2f;
    P.lean = P.ly = 0;
    P.eyes = null;
    yield return HopOff(it, Inward);
  }
  // the paw is over the button already, and then something else is more interesting
  public IEnumerator NukeBell(ToyItem it) {
    yield return UpNear(it, 8.5f * it.face);
    if (!On(it)) yield break;
    dir = -it.face;
    P.turn = 42;
    P.ly = 0.5f;
    SayV("nuke.bell");
    yield return 2;
    P.a1 = 1.5f;
    P.f1 = 3;
    double t0 = Now;
    while (On(it) && Now - t0 < 2.2) {
      P.a1 = 1.2f - 0.4f * Ease((float)(Now - t0) / 2) + 0.06f * Sin2(Now * 23);
      P.lean = 6 * Ease((float)(Now - t0) / 2);
      yield return null;
    }
    if (!On(it)) yield break;
    P.lean = 0;
    DryArms();
    dir = -dir;
    P.turn = 30;
    P.eyes = "big";
    P.ly = -0.4f;
    yield return 0.4f;
    SayV("nuke.bell2");
    yield return 2.2f;
    P.eyes = null;
    P.ly = 0;
    yield return HopOff(it, dir);
  }
  // how much of the scarf is on his needles (0..1)
  public float knit;
  public IEnumerator NukeScarf(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 2);
    yield return Beside(it, 4, null);
    if (!it.Free) yield break;
    dir = it.b.x > X ? 1 : -1;
    SayV("nuke.scarf");
    yield return SitDown(false);
    P.turn = 20;
    yield return 1.0f;
    double t0 = Now;
    while (Now - t0 < 7 && it.Free) {
      float e = (float)(Now - t0);
      P.a0 = 0.6f + 0.35f * Sin2(e * 15);
      P.a1 = 0.6f - 0.35f * Sin2(e * 15);
      P.f0 = P.f1 = 2.6f;
      P.ly = 0.7f;
      P.eyes = "strain";
      knit = Math.Max(0.05f, Math.Min(1, e / 6.5f));
      P.prop = "toys";
      yield return null;
    }
    knit = 0;
    P.prop = null;
    if (!it.Free) {
      yield return StandUp();
      yield break;
    }
    DryArms();
    P.eyes = "happy";
    P.ly = 0;
    yield return StandUp();
    yield return Beside(it, 0.3f, null);
    if (!it.Free) yield break;
    P.a0 = P.a1 = 1.5f;
    P.f0 = P.f1 = 3;
    yield return 0.35f;
    it.knit = it.q.on = true;
    Bx.dirty = true;
    K.SparkAt(mon, it.b.x, it.b.High, 6);
    DryArms();
    q.v += 3;
    yield return 0.5f;
    SayV("nuke.scarf2");
    yield return 2.4f;
    P.eyes = null;
  }
  // puts something on top of it, at "off" units from its middle. false afterwards (g.b.onBody) = it did not stay there
  IEnumerator OnTop(ToyItem it, ToyItem g, float off) {
    P.f0 = P.f1 = 3;
    float tx = it.b.x + it.face * off * it.b.k;
    yield return Move3(g, tx, it.b.TopAt(tx) - g.d.cy * g.b.k - 1, 0, 0.45f);
    if (Has(g)) Bx.Loose(g, 0, 0);
    g.b.vx = g.b.vy = g.b.w = 0;
    DryArms();
  }
  IEnumerator Bring(ToyItem it, ToyItem g, string line) {
    if (Has(it)) yield return SetDown(it, 2);
    yield return Fetch(g, "arms");
    if (!Has(g) || !it.Free) yield break;
    SayV(line);
    yield return Beside(it, 0.5f, null);
    if (Has(g) && (!it.Free || !Near(it, 8))) yield return PutAway(g);
  }
  // it is the right height for a table
  public IEnumerator NukeCake(ToyItem it) {
    ToyItem g = Bx.LoadOf(it, "cake");
    if (g != null) {
      yield return Beside(it, 0.5f, null);
      if (!it.Free || !Near(it, 8) || !g.Free) yield break;
      P.eyes = who == 1 ? "star" : "big";
      EyesOn(g);
      SayV("nuke.cake");
      yield return 1.9f;
      P.eyes = null;
    } else {
      g = CakeThere;
      if (g == null) {
        yield return NukeSit(it);
        yield break;
      }
      yield return Bring(it, g, "nuke.cake");
      if (!Has(g)) yield break;
      yield return OnTop(it, g, 5);
      yield return 0.6f;
      if (!g.Free || g.b.onBody != it.b) {
        SayV("toy.bonk");
        yield return 1.5f;
        yield break;
      }
    }
    float at = (g.b.x - it.b.x) / it.b.k;
    yield return ClimbOn(it, at > 0 ? Math.Max(-10, at - 11) : Math.Min(10, at + 11));
    if (!On(it)) yield break;
    P.sit = 1;
    dir = g.b.x > X ? 1 : -1;
    P.turn = 40;
    int n = who == 2 ? 3 : 2;
    for (int i = 0; i < n && g.q.n < 8 && On(it); i++) {
      yield return Bite(g);
      yield return 0.4f;
    }
    SayV("nuke.cake2");
    yield return 2.2f;
    P.sit = 0;
    if (On(it)) yield return HopOff(it, g.b.x > X ? -1 : 1);
  }
  public IEnumerator NukeDuck(ToyItem it) {
    ToyItem g = Bx.LoadOf(it, "duck");
    if (g != null) {
      yield return Beside(it, 0.5f, null);
      if (!it.Free || !Near(it, 8) || !g.Free) yield break;
      EyesOn(g);
      SayV("nuke.duck");
      yield return 1.7f;
    } else {
      g = Lies("duck");
      if (g == null) {
        yield return NukeSit(it);
        yield break;
      }
      yield return Bring(it, g, "nuke.duck");
      if (!Has(g)) yield break;
      g.face = it.face;
      yield return OnTop(it, g, 6);
    }
    yield return 0.5f;
    Bx.Squeak(g, 400);
    P.a1 = 2.2f;
    P.turn = 36;
    yield return 1.4f;
    P.a1 = 0;
    SayV("nuke.duck2");
    yield return 2.2f;
  }
  public IEnumerator NukeTuck(ToyItem it) {
    ToyItem g = Bx.LoadOf(it, "blanket");
    if (g != null) {
      yield return Beside(it, 0.5f, null);
      if (!it.Free || !Near(it, 8) || !g.Free) yield break;
      SayV("nuke.tuck");
      yield return 1.7f;
    } else {
      g = Lies("blanket");
      if (g == null) {
        yield return NukeKnock(it);
        yield break;
      }
      yield return Bring(it, g, "nuke.tuck");
      if (!Has(g)) yield break;
      yield return OnTop(it, g, 4);
    }
    P.a1 = 0.7f;
    for (int i = 0; i < 3; i++) {
      P.f1 = 3;
      yield return 0.16f;
      P.f1 = 1;
      yield return 0.22f;
    }
    DryArms();
    P.eyes = "happy";
    SayV("nuke.tuck2", 2);
    yield return 2.4f;
    P.eyes = null;
  }
  // a face, flowers or stripes
  public IEnumerator PaintNuke(ToyItem it) {
    ToyItem g = Lies("nuke");
    if (g == null) {
      yield return PaintPic(it);
      yield break;
    }
    if (Has(it)) Hold(it, "arms");
    yield return Beside(g, 6, null);
    if (Has(it)) {
      dir = g.b.x > X ? -1 : 1;
      yield return SetDown(it, 1);
    }
    if (!g.Free) yield break;
    yield return Beside(g, 0.4f, null);
    if (!g.Free || !Near(g, 6)) yield break;
    int look = 1 + rnd.Next(3);
    if (look == g.art) look = 1 + look % 3;
    SayV("nuke.paint");
    double t0 = Now, d1 = 0;
    while (Now - t0 < 6.5 && g.Free) {
      float e = (float)(Now - t0);
      P.turn = 44;
      P.a1 = 0.9f + 0.8f * Sin2(e * 6);
      P.f1 = 3;
      P.lean = 6 + 3 * Sin2(e * 3);
      P.eyes = "strain";
      if (Now > d1) {
        d1 = Now + 0.3;
        V h = Hand(1);
        PFx f = K.Fx("crumb", h.x, h.y);
        f.col = Ink.H(new string[] { "#F0444C", "#FFCB2E", "#3B8CF5", "#FFFFFF" }[rnd.Next(4)]);
        f.vx = Rnd(-30, 30) * s;
        f.vy = Rnd(-60, -10) * s;
        f.g = 260 * s;
        f.life = 0.7f;
        f.size = 0.7f;
        f.floor = mon.ground - 2;
      }
      if (e > 3.2f && g.art != look) {
        g.art = look;
        Bx.dirty = true;
      }
      yield return null;
    }
    P.lean = 0;
    DryArms();
    P.eyes = "star";
    if (!g.Free) yield break;
    yield return Go(Room(X - dir * 14 * u), "walk");
    dir = g.b.x > X ? 1 : -1;
    P.turn = 34;
    SayV(g.art == 1 ? "nuke.paint.face" : g.art == 2 ? "nuke.paint.flowers" : "nuke.paint.stripes");
    yield return 2.4f;
    P.eyes = null;
  }
}
