// Clawd the desktop pet, the toy box: what they do with the things. Every use is a small script of some 10 to 25 seconds; the list
// (PlayInit) says for which thing it is, how well it fits right now, and for whom.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class ToyBox {
  static double If(bool ok, double w) { return ok ? w : 0; }
  void PlayInit() {
    PetBrain.BoxWords();
    MoreUses();
    U("ball", "ball.head", (b, i) => b.HatNow != null ? 0 : b.who == 1 ? 1.3 : 0.7, (b, i) => b.Header(i));
    U("ball", "ball.wall", (b, i) => 1.1, (b, i) => b.WallBall(i));
    U("ball", "ball.ride", (b, i) => b.who == 1 ? 1.0 : 0.5, (b, i) => b.BallRide(i));
    U("ball", "ball.sit", (b, i) => b.who == 2 ? 1.0 : 0.2, (b, i) => b.BallSit(i));
    U2("ball", "ball.catch", (b, i) => 1.5, (b, i) => K.CatchGame(b, i));
    U("board", "board.ride", (b, i) => 1.4, (b, i) => b.BoardRide(i));
    U("board", "board.trick", (b, i) => b.who == 1 ? 1.1 : 0.2, (b, i) => b.BoardTrick(i));
    U("board", "board.bed", (b, i) => b.who == 2 ? 1.2 : 0.1, (b, i) => b.BoardBed(i));
    U("board", "board.taxi", (b, i) => If(Load(i) != null || b.Lies("duck") != null || b.CakeThere != null
        || b.Lies("plant") != null, Load(i) != null ? 4 : 2.2), (b, i) => b.BoardTaxi(i));
    U("guitar", "guitar.rock", (b, i) => b.who == 1 ? 1.4 : 0.1, (b, i) => b.GuitarRock(i));
    U("guitar", "guitar.soft", (b, i) => b.who == 2 ? 1.4 : 0.1, (b, i) => b.GuitarSoft(i));
    U("guitar", "guitar.plant", (b, i) => If(b.Lies("plant") != null, 2.2), (b, i) => b.GuitarFor(i, "plant"));
    U("guitar", "guitar.nuke", (b, i) => If(b.Lies("nuke") != null, 1.8), (b, i) => b.GuitarFor(i, "nuke"));
    U("guitar", "guitar.duck", (b, i) => If(b.Lies("duck") != null, 1.6), (b, i) => b.GuitarFor(i, "duck"));
    U("rod", "rod.fish", (b, i) => 1.2, (b, i) => b.RodFish(i));
    U("rod", "rod.nothing", (b, i) => b.who == 2 ? 1.0 : 0.4, (b, i) => b.RodNothing(i));
    U("cake", "cake.eat", (b, i) => If(i.q.n < 8, 1.4), (b, i) => b.CakeEat(i));
    U("cake", "cake.face", (b, i) => If(b.who == 1 && i.q.n < 3, 1.1), (b, i) => b.CakeFace(i));
    U("cake", "cake.guard", (b, i) => If(b.who == 2 && i.q.n < 8, 0.9), (b, i) => b.CakeGuard(i));
    U("cake", "cake.empty", (b, i) => If(i.q.n >= 8, 3), (b, i) => b.CakeEmpty(i));
    U2("cake", "cake.share", (b, i) => If(i.q.n < 6, 1.4), (b, i) => K.CakeShare(b, i));
    U("scope", "scope.look", (b, i) => 1.3, (b, i) => b.ScopeLook(i, false));
    U("scope", "scope.wrong", (b, i) => b.who == 2 ? 1.2 : 0.6, (b, i) => b.ScopeLook(i, true));
    U("scope", "scope.high", (b, i) => If(b.Lies("box") != null || b.Lies("nuke") != null, 1.5),
        (b, i) => b.ScopeHigh(i));
    U("paint", "paint.pic", (b, i) => 1.4, (b, i) => b.PaintPic(i));
    U("paint", "paint.nuke", (b, i) => If(b.Lies("nuke") != null, 2.4), (b, i) => b.PaintNuke(i));
    U("blanket", "blanket.hero", (b, i) => b.who == 1 ? 1.4 : 0.1, (b, i) => b.BlanketHero(i));
    U("blanket", "blanket.nap", (b, i) => b.who == 2 ? 1.4 : 0.4, (b, i) => b.BlanketNap(i));
    U("blanket", "blanket.ghost", (b, i) => b.Next2 != null ? 1.6 : 0.5, (b, i) => b.BlanketGhost(i));
    U("kite", "kite.fly", (b, i) => b.who == 1 ? 1.4 : 0.8, (b, i) => b.KiteFly(i));
    U("kite", "kite.nap", (b, i) => b.who == 2 ? 1.2 : 0.3, (b, i) => b.KiteLazy(i));
    U("duck", "duck.talk", (b, i) => 1.3, (b, i) => b.DuckTalk(i));
    U("duck", "duck.head", (b, i) => If(b.HatNow == null, 1.1), (b, i) => b.DuckHead(i));
    U("duck", "duck.joke", (b, i) => 1.0, (b, i) => b.DuckJoke(i));
    U("duck", "duck.boat", (b, i) => If(b.Lies("box") != null, 1.8), (b, i) => b.DuckBoat(i));
    U2("duck", "duck.catch", (b, i) => 0.8, (b, i) => K.CatchGame(b, i));
    U("jet", "jet.fly", (b, i) => b.who == 1 ? 1.6 : 0.4, (b, i) => b.JetFly(i));
    U("jet", "jet.chair", (b, i) => b.who == 2 ? 1.5 : 0.2, (b, i) => b.JetChair(i));
    U("jet", "jet.board", (b, i) => If(b.Lies("board") != null, 2.6), (b, i) => b.JetBoard(i));
    U("magnet", "magnet.hunt", (b, i) => If(b.Iron() != null, 1.8), (b, i) => b.MagnetHunt(i));
    U("magnet", "magnet.stuck", (b, i) => If(b.Lies("nuke") != null, 1.4), (b, i) => b.MagnetStuck(i));
    U("magnet", "magnet.none", (b, i) => If(b.Iron() == null && b.Lies("nuke") == null, 1),
        (b, i) => b.MagnetNone(i));
    U("magnet", "magnet.board", (b, i) => If(b.Lies("board") != null, 2.4), (b, i) => b.MagnetBoard(i));
    U("plant", "plant.talk", (b, i) => 1.4, (b, i) => b.PlantTalk(i));
    U("plant", "plant.hide", (b, i) => b.who == 2 ? 1.0 : 0.7, (b, i) => b.PlantHide(i));
    U("plant", "plant.measure", (b, i) => b.who == 1 ? 1.0 : 0.2, (b, i) => b.PlantMeasure(i));
    U("car", "car.wind", (b, i) => 1.5, (b, i) => b.CarWind(i));
    U("car", "car.ride", (b, i) => b.who == 1 ? 1.1 : 0.4, (b, i) => b.CarRide(i));
    U("car", "car.duck", (b, i) => If(b.Lies("duck") != null, 1.9), (b, i) => b.CarDuck(i));
    U("box", "box.sit", (b, i) => b.who == 2 ? 1.5 : 0.7, (b, i) => b.BoxSit(i));
    U("box", "box.ship", (b, i) => b.who == 1 ? 1.5 : 0.2, (b, i) => b.BoxShip(i));
    U("box", "box.boo", (b, i) => b.Next2 != null ? 1.4 : 0.4, (b, i) => b.BoxBoo(i));
    U("box", "box.shop", (b, i) => If(b.Lies("duck") != null || b.Lies("plant") != null || b.Lies("ball") != null,
        1.4), (b, i) => b.BoxShop(i));
    NukeInit();
  }
  // several at once: starts outside of their own scripts, because both of them drop what they are at
  class Duo {
    public Use u;
    public Buddy b;
    public ToyItem it;
  }
  Duo pend;
  void Together() {
    if (pend == null) return;
    Duo p = pend;
    pend = null;
    Buddy o = K.Other(p.b);
    if (!items.Contains(p.it) || K.duo != null || !p.b.Out || !o.Out || p.b.surf != "ground" || o.surf != "ground"
        || p.b.mon != o.mon)
      return;
    K.MyTurn(p.b);
    K.BoxDuo(p.u.run(p.b, p.it));
    InPaw(p.it, p.b, "arms");
    p.b.Hold(p.it, "arms");
    K.MyTurn(null);
  }
}

partial class PetBrain {
  public static void BoxWords() {
    ANSWER.Add("given");
    FLOOR.Add("toy");
    SMALL.Add("hopup");
  }
  public void LookAgain() { winsAt = -9; }
  public void BoxDuo(IEnumerator e) { DuoStart("toys", e); }
  public double DuoSince { get { return duo == null ? -1 : duoAt; } }
  // the other one is on another screen and keeps what he is at
  public void BoxLone(Buddy a, IEnumerator e) {
    a.Abort();
    duo = "toys";
    duoAt = tNow;
    Log("duo toys, " + a.who + " by himself");
    Used("duo");
    Used("duo:toys");
    Box.ByHimself(a, tNow);
    duoCo.Start(e);
  }
  // back and forth. Light things fly, and whoever is slow gets it on the nose
  public IEnumerator CatchGame(Buddy a, ToyItem it) {
    yield return Meet(Rnd(66, 88) * a.u, "walk");
    if (!Together || !a.Has(it)) yield break;
    Buddy from = a, to = Other(a);
    int n = rnd.Next(4, 8);
    cb = from;
    it.game = a;
    from.SayV("toy.catch.go");
    from.Hold(it, "arms");
    yield return 1.2f;
    for (int i = 0; i < n && Together; i++) {
      if (!from.Has(it)) break;
      bool end = i == n - 1, oops = end && Chance(0.6);
      cb = from;
      if (to.HatNow != null) oops = false;
      from.Hold(it, "arms");
      from.P.lean = -8;
      it.ox = -1;
      to.P.eyes = "big";
      to.P.a0 = to.P.a1 = 0.5f;
      to.P.f0 = to.P.f1 = 3;
      yield return Rnd(0.35, 0.8);
      if (!from.Has(it) || !Together) break;
      from.P.lean = 11;
      it.ox = 3;
      yield return 0.06f;
      float T = Rnd(0.3, 0.36);
      PointF aim = oops ? new PointF(to.X + to.dir * 2 * u, to.Centre.y - 2 * u) : Box.Paws(to, it, to.dir);
      if (to.HatNow != null) aim.Y += 2 * u;
      from.TossTo(it, aim.X, aim.Y, T);
      if (!oops) Box.Past(it, to, T + 0.5);
      from.P.a0 = from.P.a1 = 0.9f;
      from.P.f0 = from.P.f1 = 3;
      double t0 = tNow;
      bool got = false;
      if (oops) {
        to.P.a0 = to.P.a1 = 0;
        to.P.lx = -to.dir;
      }
      while (tNow - t0 < T + 1.4) {
        float dx = it.b.x - aim.X, dy = it.b.y - aim.Y;
        from.P.lx = from.dir * 0.8f;
        if (!oops) {
          to.P.a0 = to.P.a1 = 0.7f;
          to.P.f0 = to.P.f1 = 3;
          to.P.lx = to.dir * 0.8f;
          to.P.ly = tNow - t0 < T * 0.7 ? -0.8f : 0.2f;
          if (Math.Abs(dx) < 7 * u && Math.Abs(dy) < 9 * u && tNow - t0 > T * 0.75) {
            got = true;
            break;
          }
        } else if (tNow - t0 > T) break;
        if (!it.Free) break;
        yield return null;
      }
      from.P.lean = 0;
      from.P.a0 = from.P.a1 = from.P.f0 = from.P.f1 = 0;
      to.P.lx = to.P.ly = 0;
      if (!it.Free) break;
      if (oops) {
        cb = to;
        to.P.eyes = "x";
        to.P.dizzy = true;
        yield return 0.8f;
        to.P.dizzy = false;
        to.P.eyes = to.who == 2 ? "grumpy" : "happy";
        to.SayV("toy.bonk");
        yield return 1.8f;
        cb = from;
        from.P.eyes = "happy";
        from.SayV("toy.catch.sorry");
        yield return 1.6f;
        break;
      }
      if (!got) {
        cb = to;
        to.SayV("toy.catch.miss");
        yield return 1.4f;
        if (it.Free) yield return Par(to.Fetch(it, "arms"), Nothing(0.1));
        FaceBoth(44);
        if (!to.Has(it)) break;
      } else {
        cb = to;
        Box.InPaw(it, to, "arms");
        to.Holds("arms");
        to.Jolt(-6, -3);
        to.P.lean = -6;
        Spark(it.b.x, it.b.y, 3);
        to.P.eyes = "happy";
        if (Chance(0.35)) to.SayV("toy.catch.got");
      }
      Buddy q = from;
      from = to;
      to = q;
      yield return 0.3f;
      from.P.lean = 0;
    }
    if (from.Has(it) && Together) {
      cb = from;
      from.P.eyes = "sly";
      from.Hold(it, "arms");
      from.SayV(from.who == 2 ? "toy.catch.mine" : "toy.catch.end");
      yield return 2;
      from.P.eyes = null;
      if (from.Has(it)) yield return Par(from.PutAway(it), Nothing(0.1));
    }
    foreach (Buddy b in new Buddy[] { A, B }) {
      b.P.eyes = null;
      b.P.lx = b.P.ly = 0;
      b.P.a0 = b.P.a1 = b.P.f0 = b.P.f1 = 0;
    }
    cb = A;
  }
  // half for you, half for me
  public IEnumerator CakeShare(Buddy a, ToyItem it) {
    Buddy o = Other(a);
    yield return Meet(38 * a.u, "walk");
    if (!Together || !a.Has(it)) yield break;
    cb = a;
    yield return Par(a.LayAt(it, (a.X + o.X) / 2), Nothing(0.1));
    if (!it.Free) yield break;
    a.SayV("toy.cake.for2");
    yield return Par(a.SitDown(false), o.SitDown(false));
    FaceBoth(40);
    yield return 1.6f;
    if (it.q.on) {
      cb = o;
      o.SayV("toy.cake.wish");
      yield return 1.6f;
      yield return Par(a.Blow(it), o.Blow(it));
      it.q.on = false;
      yield return 0.4f;
    }
    if (ToyBox.Candle(it)) {
      cb = o;
      yield return Par(o.Uncandle(it), Nothing(0.1));
      FaceBoth(40);
    }
    int[] n = new int[3];
    int last = it.q.n;
    for (int i = 0; i < 6 && it.q.n < 8 && it.Free && Together; i++) {
      Buddy b = i % 2 == 0 ? a : o;
      if (b.who == 1 && i == 4) { b = b == a ? o : a; }
      cb = b;
      int was = it.q.n;
      yield return Par(b.Bite(it), Nothing(0.1));
      if (it.q.n > was) n[b.who]++;
      yield return Rnd(0.2, 0.5);
    }
    cb = B.who == 1 ? B : A;
    if (n[2] > n[1]) {
      cb.SayV("toy.cake.count", 0, null, Buddy.Num(n[2]));
      yield return 2.2f;
      cb = Other(cb);
      cb.P.eyes = "closed";
      cb.SayV("toy.cake.so");
      yield return 1.8f;
    } else {
      cb.SayV("toy.cake.fair");
      yield return 1.8f;
    }
    A.P.eyes = B.P.eyes = null;
    cb = A;
  }
}

partial class Buddy {
  // ---------- pieces that come up again ----------
  public IEnumerator Fetch(ToyItem it, string spot) {
    yield return Beside(it, 1.2f, null);
    if (it.Free) yield return PickUp(it, spot);
  }
  public IEnumerator LayAt(ToyItem it, float x) {
    if (it.by != this) yield break;
    dir = x > X ? 1 : -1;
    P.turn = 42;
    P.hip = 1.7f;
    P.lean = 8;
    P.f0 = P.f1 = 3;
    P.a0 = P.a1 = 0.2f;
    yield return Lay(it, x, 0.35f);
    P.hip = 3;
    P.lean = 0;
    DryArms();
  }
  public IEnumerator Blow(ToyItem it) {
    P.puff = true;
    P.q = 0.08f;
    P.lean = -4;
    yield return 0.45f;
    P.puff = false;
    P.mouth = "o";
    P.lean = 9;
    P.q = -0.05f;
    V m = OnBody(9, -4);
    for (int i = 0; i < 5; i++) {
      PFx f = K.Fx("puff", m.x, m.y);
      f.vx = dir * Rnd(60, 120) * s;
      f.vy = Rnd(-10, 10) * s;
      f.drag = 3;
      f.life = 0.4f;
      f.size = Rnd(0.2, 0.5);
    }
    yield return 0.3f;
    P.mouth = null;
    P.lean = 0;
    P.q = 0;
  }
  // with something on the plate
  public ToyItem CakeThere {
    get {
      ToyItem i = Lies("cake");
      return i != null && i.q.n < 8 ? i : null;
    }
  }
  // one piece of the cake
  public IEnumerator Bite(ToyItem it) {
    yield return CakeToMe(it);
    yield return Uncandle(it);
    if (!it.Free || it.q.n >= 8 || ToyBox.Candle(it)) yield break;
    P.lean = 9;
    P.a1 = 0.5f;
    P.f1 = 3;
    P.ly = 0.6f;
    yield return 0.22f;
    if (!it.Free) {
      P.lean = P.a1 = P.f1 = P.ly = 0;
      yield break;
    }
    it.q.n = Math.Min(8, it.q.n + 1);
    it.q.on = false;
    Bx.dirty = true;
    P.f1 = 1.4f;
    P.a1 = 1.3f;
    P.lean = 0;
    P.mouth = "chew";
    P.eyes = "happy";
    V m = OnBody(7, -3);
    for (int i = 0; i < 4; i++) {
      PFx f = K.Fx("crumb", m.x, m.y);
      f.vx = Rnd(-30, 30) * s;
      f.vy = Rnd(-50, -10) * s;
      f.g = 260 * s;
      f.life = 0.7f;
      f.size = 0.7f;
      f.floor = Sole - 2;
    }
    yield return 0.75f;
    P.mouth = null;
    P.a1 = P.f1 = 0;
    P.ly = 0;
  }
  // the side with more room
  int Inward { get { return X > (High ? (spanL + spanR) / 2 : (mon.work.Left + mon.work.Right) / 2f) ? -1 : 1; } }
  public void EyesOn(ToyItem it) {
    P.lx = Cl((it.b.x - X) / (70 * s), -1, 1);
    P.ly = Cl((it.b.y - Centre.y) / (90 * s), -1, 1);
  }
  IEnumerator Strut(float px, string g) {
    Walkish();
    float to = Room(X + Inward * px * s);
    SetGait(g);
    goalX = to;
    double t0 = Now;
    while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 9) yield return null;
    goalX = float.NaN;
  }

  // ================= ball =================
  public IEnumerator Header(ToyItem it) {
    Hold(it, "up");
    P.turn = 0;
    P.eyes = "big";
    P.ly = -1;
    yield return 0.35f;
    int n = 0, goal = rnd.Next(4, 9);
    float h = 46 * u, g = Bx.world.grav;
    it.game = this;
    Toss(it, 0, -(float)Math.Sqrt(2 * g * h), Rnd(-4, 4));
    P.a0 = P.a1 = 0.7f;
    SayV("toy.ball.head");
    double t0 = Now, hit = Now;
    while (Now - t0 < 15 && it.Free && it.b.on != 1) {
      // left: air between his head and the ball. He only gives it a push when it is on his head
      Glide(it.b.x, 150);
      EyesOn(it);
      P.ly = -1;
      P.a0 = 0.7f + 0.3f * Sin2(Now * 9);
      P.a1 = 0.7f - 0.3f * Sin2(Now * 9);
      P.hip = Now - hit > 0.25 && it.b.vy > 0 ? 2.1f : 3;
      float left = Head.y - it.b.Low;
      if (Now - hit > 0.15 && Math.Abs(it.b.x - X) < 10 * u && left > -7 * u
          && (it.b.vy > 0 && left < 2.4f * u || it.hitAt > hit + 0.1 && it.hitAt > Now - 0.05 && left < 6 * u)) {
        n++;
        if (n >= goal) break;
        hit = Now;
        Bx.Push(this, it, (X - it.b.x) * 1.5f + Rnd(-26, 26) * s, -(float)Math.Sqrt(2 * g * h * Rnd(0.75, 1.15)),
            Rnd(-5, 5));
        Jolt(-6, -16);
        P.eyes = n % 2 == 0 ? "happy" : "big";
      }
      yield return null;
    }
    P.hip = 3;
    if (!it.Free) yield break;
    if (Chance(0.5) && Math.Abs(it.b.x - X) < 11 * u && it.b.on == 0) {
      Bx.InPaw(it, this, "up");
      Holds("up");
      Jolt(-5, -8);
      P.eyes = "star";
      SayV("toy.ball.done");
      yield return Hops(2, 14);
      yield return 1.2f;
    } else {
      DryArms();
      P.eyes = "closed";
      yield return 0.5f;
      P.eyes = null;
      yield return Watch2(it, 0.8);
      SayV("toy.ball.lost");
      yield return 1.6f;
    }
    P.eyes = null;
    P.ly = 0;
  }
  public IEnumerator WallBall(ToyItem it) {
    // to the nearer wall with it first: he wants it back
    int d = X - mon.work.Left < mon.work.Right - X ? -1 : 1;
    float wall = d < 0 ? mon.work.Left : mon.work.Right, spot = wall - d * 58 * u;
    if (Math.Abs(spot - X) > 12 * u) {
      Hold(it, "arms");
      yield return CarryTo(spot, Math.Abs(spot - X) > 600 * s ? "run" : Math.Abs(spot - X) > 220 * s ? "trot"
          : "walk");
      if (it.by != this) yield break;
    }
    dir = d;
    P.turn = 46;
    yield return 0.2f;
    if (it.by != this) yield break;
    yield return SetDown(it, 0.5f);
    if (!it.Free) yield break;
    it.game = this;
    SayV("toy.ball.wall");
    int n = rnd.Next(5, 9);
    float g = Bx.world.grav;
    bool ready = false;
    for (int i = 0; i < n; i++) {
      if (!Near(it, 3)) {
        ready = false;
        P.lean = P.f1 = 0;
        yield return Beside(it, 0.6f, "trot");
        if (!it.Free || !Near(it, 5)) yield break;
        dir = d;
        P.turn = 48;
        if ((it.b.x - X) * d < 0) {
          yield return Go(it.b.x - d * (it.Half + 8 * u), "walk");
          dir = d;
          if (!Near(it, 5)) yield break;
        }
      }
      bool end = i == n - 1;
      P.turn = 48;
      if (!ready) {
        P.lean = -9;
        P.f1 = -1;
        P.eyes = end ? "sly" : "strain";
        yield return end ? 0.4f : 0.16f;
      }
      if (!it.Free) yield break;
      if (!Near(it, 4.4f)) {
        ready = false;
        P.lean = P.f1 = 0;
        continue;
      }
      // the last one so hard that it comes back at the height of his face
      P.lean = 11;
      P.f1 = 1.2f;
      float gap = Math.Max(8 * u, Math.Abs(wall - it.b.x) - it.Half), vx = Rnd(430, 560) * s * (1 + 0.07f * i), vy =
          -Rnd(130, 300) * s;
      if (end) {
        vx = 780 * s;
        float T = gap / vx + gap / (vx * it.d.hop);
        vy = (Centre.y - 3 * u - it.b.y - 0.5f * g * T * T) / T;
      }
      Bx.Push(this, it, d * vx, vy, d * 9);
      q.v += 2.5f;
      K.Puff(X + d * 6 * u, Y, d, s);
      double t0 = Now, hit = it.hitAt;
      yield return 0.16f;
      P.lean = P.f1 = 0;
      P.eyes = null;
      ready = false;
      if (end) {
        P.turn = 4;
        LookCursor(false);
        P.eyes = "happy";
        P.a1 = 1.6f;
      }
      while (Now - t0 < 3.4 && it.Free) {
        if (!end) EyesOn(it);
        float air = (it.b.x - X) * d - it.Half - 7 * u, back = -it.b.vx * d;
        if (Math.Abs(it.b.vx) < 20 * s && it.b.on == 1) break;
        if (back > 0 && air < 2.2f * u) break;
        if (!end && back > 40 * s && air / back < 0.17f) {
          ready = true;
          P.lean = -9;
          P.f1 = -1;
          P.eyes = "strain";
        }
        yield return null;
      }
      if (!it.Free) yield break;
      if (end) {
        P.a1 = 0;
        if (Math.Abs(it.b.x - X) < it.Half + 11 * u) {
          P.eyes = "x";
          Jolt(-9, -12);
          P.lean = -9 * d * dir;
          P.dizzy = true;
          yield return 0.9f;
          P.dizzy = false;
          P.lean = 0;
          P.eyes = null;
          SayV("toy.bonk");
        } else SayV("toy.ball.gone");
        yield return 1.8f;
      }
    }
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // walks there with what he has in his paws
  public IEnumerator CarryTo(float to, string g) {
    P.lx = P.ly = 0;
    P.hip = 3;
    P.lean = 0;
    P.turn = 48;
    to = Room(to);
    dir = to > X ? 1 : -1;
    SetGait(g);
    goalX = to;
    double t0 = Now;
    while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 14) yield return null;
    goalX = float.NaN;
  }
  public IEnumerator BallRide(ToyItem it) {
    yield return SetDown(it, 1);
    yield return ClimbOn(it, 0);
    if (!On(it)) yield break;
    SayV("toy.ball.ride");
    double t0 = Now;
    float ph = Rnd(0, 6), sec = Rnd(5, 7.5);
    int d = Bx.FreeSide(this, it, Inward, 160 * u);
    while (On(it) && Now - t0 < sec) {
      float e = (float)(Now - t0), k = Ease(e / 1.2f), v = (d * 34 + 40 * Sin2(e * 1.5 + ph)) * s * k, w = 3 +
          9 * e / sec;
      if (Bx.FreeWay(this, it, v > 0 ? 1 : -1) < 10 * u) v = 0;
      Bx.Push(this, it, v, it.b.vy, v / it.b.r);
      P.turn = 40;
      dir = v > 0 ? -1 : 1;
      P.a0 = 1.3f + 0.6f * Sin2(e * 7);
      P.a1 = 1.3f - 0.6f * Sin2(e * 7);
      P.lean = w * Sin2(e * 4.3);
      P.bx = 0.5f * Sin2(e * 4.3 + 1);
      tap = 1.2f * Math.Max(0, Sin2(e * 14));
      P.eyes = e > sec * 0.6f ? "big" : who == 1 ? "happy" : "strain";
      yield return null;
    }
    tap = 0;
    P.bx = 0;
    if (!On(it)) yield break;
    P.eyes = "big";
    P.a0 = P.a1 = 2.2f;
    flail = 1;
    Bx.Push(this, it, d * 150 * s, it.b.vy, d * 150 * s / it.b.r);
    P.lean = -22;
    yield return 0.22f;
    if (On(it)) {
      it.rider = null;
      DropOff();
      VX = -d * 60 * s;
    }
    while (surf == "air") {
      flail = 1;
      yield return null;
    }
    if (surf != "ground") yield break;
    P.lean = 0;
    DryArms();
    q.v -= 9;
    P.loaf = 1;
    P.splay = 1;
    P.eyes = "x";
    K.Dust(X, Y, 6, s);
    yield return 1.0f;
    P.eyes = "closed";
    yield return 0.4f;
    P.loaf = 0;
    P.splay = 0;
    q.v += 3;
    P.eyes = null;
    yield return 0.4f;
    SayV("toy.ball.fell");
    yield return 1.9f;
  }
  public IEnumerator BallSit(ToyItem it) {
    yield return SetDown(it, 1);
    yield return ClimbOn(it, 0);
    if (!On(it)) yield break;
    P.dangle = 1;
    P.turn = 6;
    SayV("toy.ball.sit");
    double t0 = Now;
    while (On(it) && Now - t0 < 7) {
      float e = (float)(Now - t0), b1 = Math.Abs(Sin2(e * 5.2));
      it.oy = 1.6f * b1;
      P.q = -0.07f * (1 - b1);
      P.eyes = "happy";
      P.lean = 2.5f * Sin2(e * 2.6);
      P.a0 = P.a1 = 0.4f + 0.5f * b1;
      if (e > 4 && bub == null && Chance(0.01)) SayV("toy.ball.sit2");
      yield return null;
    }
    it.oy = 0;
    if (On(it)) yield return HopOff(it, Inward);
    P.eyes = null;
  }

  // ================= skateboard =================
  // on the board: his feet stay on it, it rolls by itself, a foot on the floor gives it speed
  IEnumerator Kick(ToyItem it, int d, float v) {
    P.turn = 46;
    dir = d;
    P.hip = 2.2f;
    P.lean = 6;
    tap = 0;
    for (int i = 0; i < 2; i++) {
      P.f1 = 1.5f;
      tap = 2;
      yield return 0.1f;
      if (!On(it)) yield break;
      Bx.Push(this, it, it.b.vx + d * v * 0.5f, it.b.vy, it.b.w);
      K.Puff(X - d * 6 * u, mon.ground, -d, s);
      tap = 0;
      P.f1 = 0;
      yield return 0.16f;
    }
    P.lean = 0;
  }
  float Wall(int d) { return d > 0 ? mon.work.Right - X : X - mon.work.Left; }
  public IEnumerator BoardRide(ToyItem it) {
    yield return GetReady(it, 260 * u);
    if (!it.Free || !Near(it, 10)) yield break;
    int d = Bx.FreeSide(this, it, Inward, 400 * u);
    yield return ClimbOn(it, 0);
    if (!On(it)) yield break;
    SayV("toy.board.go");
    for (int run = 0; run < 2 && On(it); run++) {
      yield return Kick(it, d, 300 * s);
      if (!On(it)) yield break;
      double t0 = Now, k0 = Now;
      while (On(it) && Now - t0 < 9 && Bx.FreeWay(this, it, d) > 20 * u + 0.32f * Math.Abs(it.b.vx)
          && Math.Abs(it.b.vx) > 14 * s) {
        float e = (float)(Now - t0);
        P.turn = 46;
        P.hip = 2.5f;
        P.a0 = 1.2f + 0.3f * Sin2(e * 5);
        P.a1 = 1.2f - 0.3f * Sin2(e * 5);
        P.lean = -4 + 2 * Sin2(e * 4);
        P.eyes = who == 1 ? "happy" : "strain";
        if (Now - k0 > 1.0 && Math.Abs(it.b.vx) < 230 * s && Bx.FreeWay(this, it, d) > 130 * u) {
          k0 = Now;
          yield return Kick(it, d, 170 * s);
        }
        if (it.b.vx * d < -5) {
          Bx.Push(this, it, it.b.vx * 0.84f, it.b.vy, 0);
          if (Math.Abs(it.b.vx) < 20 * s) break;
        }
        yield return null;
      }
      if (!On(it)) yield break;
      // the last run ends the way they always end
      if (run == 1 && Math.Abs(it.b.vx) > 60 * s) {
        P.eyes = "big";
        yield return 0.1f;
        float v = it.b.vx;
        it.rider = null;
        DropOff();
        if (surf == "ground") {
          surf = "air";
          Y = mon.ground - 3 * u;
          VY = -150 * s;
          fallFrom = Y;
          airSince = Now;
        }
        VX = v * 0.9f;
        VY = -170 * s;
        flail = 1;
        P.a0 = P.a1 = 2;
        while (surf == "air") yield return null;
        if (surf != "ground") yield break;
        DryArms();
        P.loaf = 1;
        P.splay = 1;
        q.v -= 9;
        P.eyes = "x";
        K.Dust(X, Y, 7, s);
        VX = 0;
        yield return 0.9f;
        P.loaf = 0;
        P.splay = 0;
        q.v += 3;
        P.eyes = null;
        yield return 0.4f;
        dir = it.b.x > X ? 1 : -1;
        P.turn = 40;
        SayV("toy.board.fell");
        yield return 1.9f;
        yield break;
      }
      P.lean = -10;
      P.f1 = 1;
      double t1 = Now;
      while (On(it) && Now - t1 < 0.5) {
        Bx.Push(this, it, it.b.vx * (it.b.vx * d < 0 ? 0.75f : 0.9f), it.b.vy, 0);
        yield return null;
      }
      if (!On(it)) yield break;
      Bx.Push(this, it, 0, 0, 0);
      P.lean = 0;
      P.f1 = 0;
      d = -d;
      dir = d;
      P.turn = 46;
      yield return 0.5f;
    }
    if (On(it)) yield return HopOff(it, d);
    SayV("toy.board.end");
    yield return 1.5f;
  }
  public IEnumerator BoardTrick(ToyItem it) {
    yield return SetDown(it, 1);
    yield return ClimbOn(it, 0);
    if (!On(it)) yield break;
    it.game = this;
    P.eyes = "cool";
    SayV("toy.board.watch");
    yield return 1.6f;
    for (int i = 0; i < 2 && On(it); i++) {
      int d = Inward;
      dir = d;
      P.turn = 46;
      P.hip = 1.2f;
      P.q = -0.16f;
      P.a0 = P.a1 = -0.5f;
      yield return 0.35f;
      if (!On(it)) yield break;
      bool ok = i == 0;
      float vy = 560 * s, T = 2 * vy / Bx.world.grav;
      it.rider = null;
      P.dy = 0;
      Bx.Push(this, it, (ok ? 0 : d * 150) * s, -vy, (ok ? 6.283f : 8.2f) / T * d);
      P.hip = 3;
      P.q = 0;
      P.a0 = P.a1 = 2;
      dyS.Snap(0);
      P.over = "#loose";
      float x0 = X, y0 = 5.2f * Bx.items.Count * 0 + 4;
      double t0 = Now;
      while (Now - t0 < T * 1.0f) {
        float k = (float)((Now - t0) / T);
        P.dy = y0 + 46 * u * 0 + 24 * 4 * k * (1 - k) * 1.0f;
        X = x0;
        EyesOn(it);
        yield return null;
      }
      P.over = null;
      if (ok && it.Free && it.b.Upright && Math.Abs(it.b.x - X) < 8 * u) {
        Bx.Ride(it, this, 0);
        q.v -= 6;
        P.a0 = P.a1 = 1.4f;
        P.eyes = "star";
        K.Spark(X, Y - 6 * u, 6);
        SayV("toy.board.yes");
        yield return 1.7f;
        P.eyes = "cool";
      } else {
        P.dy = 0;
        if (dyS.x > 3) DropOff();
        while (surf == "air") yield return null;
        if (surf != "ground") yield break;
        q.v -= 8;
        P.eyes = "big";
        DryArms();
        yield return 0.4f;
        yield return Watch2(it, 0.9);
        P.eyes = "closed";
        SayV("toy.board.no");
        yield return 1.8f;
        P.eyes = null;
        yield break;
      }
    }
    if (On(it)) yield return HopOff(it, Inward);
  }
  public IEnumerator BoardBed(ToyItem it) {
    yield return SetDown(it, 1);
    yield return ClimbOn(it, 0);
    if (!On(it)) yield break;
    P.loaf = 1;
    P.turn = 40;
    P.eyes = "closed";
    SayV("toy.board.bed", 2);
    int d = Bx.FreeSide(this, it, Inward, 170 * u);
    dir = d;
    yield return 1.8f;
    double t0 = Now;
    for (int i = 0; i < 3 && On(it); i++) {
      P.a1 = -0.6f;
      P.f1 = 2;
      yield return 0.2f;
      if (!On(it)) yield break;
      Bx.Push(this, it, d * 74 * s, 0, 0);
      P.a1 = 0;
      P.f1 = -1;
      yield return 0.3f;
      P.f1 = 0;
      double t1 = Now;
      while (On(it) && Now - t1 < 2.2 && Bx.FreeWay(this, it, d) > 12 * u) {
        P.q = -0.05f + 0.03f * Sin2(Now * 2);
        P.eyes = "closed";
        yield return null;
      }
      if (Bx.FreeWay(this, it, d) <= 12 * u) break;
    }
    if (!On(it)) yield break;
    P.eyes = null;
    SayV("toy.board.bed2", 2);
    yield return 1.8f;
    P.loaf = 0;
    yield return HopOff(it, -d);
  }
  // somebody else drives today
  public IEnumerator BoardTaxi(ToyItem it) {
    // he pushes it to where there is room
    ToyItem g = Bx.Load(it);
    bool on = g != null;
    if (g == null) g = Lies("duck");
    if (g == null) g = Lies("plant");
    if (g == null) g = CakeThere;
    if (g == null) {
      yield return BoardRide(it);
      yield break;
    }
    if (!on) {
      if (Has(it)) yield return GetReady(it, 130 * u);
      if (!it.Free) yield break;
      SayV("toy.board.taxi");
      yield return Fetch(g, "arms");
      if (!Has(g)) yield break;
    }
    yield return Beside(it, 0.5f, null);
    if (!it.Free || !Near(it, 6)) {
      if (Has(g)) yield return PutAway(g);
      yield break;
    }
    dir = it.b.x > X ? 1 : -1;
    P.turn = 44;
    if (Bx.FreeWay(this, it, dir) < 110 * u && Bx.FreeWay(this, it, -dir) > 110 * u) {
      yield return Round(it, dir);
      if (!it.Free || !Near(it, 6)) {
        if (Has(g)) yield return PutAway(g);
        yield break;
      }
    }
    if (on) {
      SayV("toy.board.taxi");
      EyesOn(g);
      yield return 1.6f;
      if (!it.Free || !Near(it, 7)) yield break;
    } else {
      P.f0 = P.f1 = 3;
      yield return Move3(g, it.b.x, it.b.High - (g.d.h - (g.d.h - g.d.cy)) * g.b.k - 1, 0, 0.35f);
      if (g.by == this) Bx.Loose(g, 0, 0);
      g.b.vx = g.b.vy = g.b.w = 0;
      DryArms();
      yield return 0.7f;
      if (!it.Free || !Near(it, 7)) yield break;
    }
    P.a1 = 1.8f;
    SayV("toy.board.taxi2");
    yield return 1.4f;
    P.a1 = 0;
    if (it.Free && !Near(it, 3)) {
      yield return Beside(it, 0.5f, null);
      if (!it.Free || !Near(it, 4)) yield break;
    }
    P.lean = 9;
    P.f1 = 3;
    P.a1 = 0.3f;
    yield return 0.15f;
    if (it.Free && Near(it, 4.4f) && Bx.Push(this, it, dir * 128 * s, 0, 0) && g.Free) { g.b.Wake(); }
    P.lean = 0;
    DryArms();
    P.a1 = 1.9f;
    double t0 = Now;
    while (Now - t0 < 3.2) {
      P.a1 = 1.9f + 0.4f * Sin2(Now * 13);
      EyesOn(it);
      yield return null;
    }
    P.a1 = 0;
    P.lx = P.ly = 0;
    yield return 0.4f;
  }

  // ================= guitar =================
  void Strum(ToyItem it, float e, float rate) {
    float k = Sin2(e * rate), a = 0.3f + 0.7f * k;
    bool l = dir < 0;
    P.a1 = l ? a : 0.6f;
    P.a0 = l ? 0.6f : a;
    P.f1 = l ? 2.4f : 1.8f;
    P.f0 = l ? 1.8f : 2.4f;
    if (k > 0.96f && Now - strumAt > 0.14) {
      strumAt = Now;
      Bx.Twang(it, rate > 9 ? 1 : 2);
    }
  }
  double strumAt;
  public IEnumerator GuitarRock(ToyItem it) {
    Hold(it, "belly");
    P.turn = 6;
    yield return 0.4f;
    SayV("toy.guitar.one", 1);
    yield return 1.5f;
    double t0 = Now;
    bool said = false;
    while (Has(it) && Now - t0 < 8) {
      float e = (float)(Now - t0);
      Strum(it, e, 13);
      P.eyes = e > 3 ? "closed" : "strain";
      P.lean = 9 * Sin2(e * 6.5);
      P.q = 0.06f * Math.Abs(Sin2(e * 6.5));
      P.mouth = Sin2(e * 3) > 0.2f ? "open" : null;
      if (surf == "ground" && Sin2(e * 3.25) > 0.97f) Hop(12);
      if (e > 4 && !said) {
        said = true;
        SayV("toy.guitar.yeah", 1);
      }
      yield return null;
    }
    P.mouth = null;
    if (!Has(it)) yield break;
    int d = Inward;
    dir = d;
    P.turn = 40;
    P.loaf = 0.9f;
    P.lean = -14;
    P.eyes = "closed";
    VX = d * 330 * s;
    Bx.Twang(it);
    double t1 = Now;
    while (Has(it) && Now - t1 < 1.1) {
      K.Puff(X - d * 5 * u, Y, -d, s);
      VX = d * 330 * s * (float)Math.Exp(-(Now - t1) * 2.6);
      P.a1 = 2.4f;
      yield return null;
    }
    VX = 0;
    P.a1 = 0.6f;
    yield return 0.9f;
    P.loaf = 0;
    P.lean = 0;
    P.turn = 6;
    P.eyes = who == 1 ? "star" : null;
    yield return 0.3f;
    SayV("toy.guitar.end");
    yield return 1.9f;
    P.eyes = null;
  }
  public IEnumerator GuitarSoft(ToyItem it) {
    Hold(it, "belly");
    P.turn = 14;
    yield return 0.5f;
    SayV("toy.guitar.soft", 2);
    yield return 1.6f;
    double t0 = Now;
    Buddy o = K.Sees(this);
    while (Has(it) && Now - t0 < 9) {
      float e = (float)(Now - t0);
      Strum(it, e, 4.2f);
      P.eyes = "closed";
      P.lean = 7 * Sin2(e * 2.1);
      P.bx = 1.2f * Sin2(e * 2.1);
      P.q = 0.02f * Sin2(e * 4.2);
      if (o != null) P.lx = (o.X > X ? 1 : -1) * 0.5f;
      yield return null;
    }
    if (!Has(it)) yield break;
    P.lean = P.bx = 0;
    yield return 0.8f;
    P.eyes = null;
    if (Next2 != null && o != null && o.Asleep) SayV("toy.guitar.asleep", 2);
    else SayV("toy.guitar.softend", 2);
    yield return 2.2f;
  }
  // somebody is listening
  public IEnumerator GuitarFor(ToyItem it, string who1) {
    ToyItem g = Lies(who1);
    if (g == null) yield break;
    Hold(it, "back");
    it.tip = 14;
    DryArms();
    yield return Beside(g, 5, null);
    if (!Has(it) || !g.Free) yield break;
    dir = g.b.x > X ? 1 : -1;
    Hold(it, "belly");
    P.turn = 22;
    yield return 0.4f;
    SayV("toy.guitar." + who1);
    yield return 1.7f;
    double t0 = Now;
    bool grew = false;
    while (Has(it) && Now - t0 < 7.5) {
      float e = (float)(Now - t0);
      Strum(it, e, 6);
      P.eyes = e % 3.2f < 2.2f ? "closed" : null;
      P.lean = 5 * Sin2(e * 3);
      EyesOn(g);
      if (g.n == "plant" && g.Free) {
        Bx.Lean(g, 0.75f * Sin2(e * 3), 0.2);
        if (e > 4.5 && !grew) {
          grew = true;
          Bx.Grow1(g);
        }
      }
      if (g.n == "nuke") g.q.c = Math.Max(g.q.c, 0.5f + 0.3f * Sin2(e * 3));
      yield return null;
    }
    if (!Has(it)) yield break;
    P.lean = 0;
    P.eyes = null;
    yield return 0.5f;
    SayV("toy.guitar." + who1 + "2");
    yield return 2;
    P.lx = P.ly = 0;
  }

  // ================= fishing rod =================
  static readonly Color LINE = Ink.H("#E8ECF6");
  // what lies far enough away and is light enough to come along
  ToyItem Catchable(ToyItem rod) {
    ToyItem best = null;
    float bd = 1e9f;
    foreach (ToyItem i in Bx.items)
      if (i != rod && i.Free && i.b.on != 0 && i.mon == mon && i.d.mass <= 1.7f && Bx.Reachable(this, i)) {
        float d = Math.Abs(i.b.x - X);
        if (d > 40 * u && d < 260 * u && d < bd) {
          bd = d;
          best = i;
        }
      }
    return best;
  }
  public IEnumerator RodFish(ToyItem it) {
    ToyItem g = Catchable(it);
    if (g == null) {
      yield return RodNothing(it);
      yield break;
    }
    dir = g.b.x > X ? 1 : -1;
    Hold(it, "paw");
    it.tip = -8;
    P.turn = 48;
    yield return 0.4f;
    SayV("toy.rod.go");
    yield return 1.3f;
    P.a1 = 2.2f;
    it.tip = -40;
    P.lean = -8;
    yield return 0.4f;
    if (!Has(it)) yield break;
    P.a1 = 0.9f;
    it.tip = 28;
    P.lean = 7;
    it.q.b = 1;
    double t0 = Now;
    float hx = 0, hy = 0;
    while (Has(it) && g.Free && Now - t0 < 0.6) {
      float k = (float)((Now - t0) / 0.6);
      V p = Bx.RodTip(it);
      hx = Lerp(p.x, g.b.x, k);
      hy = Lerp(p.y, g.b.High + 2 * u, k) - 60 * u * k * (1 - k);
      Bx.RodLine(it, hx, hy, 0, LINE);
      yield return null;
    }
    if (!Has(it) || !g.Free) yield break;
    P.lean = 0;
    P.eyes = "big";
    K.Bang(this);
    SayV("toy.rod.bite", 1);
    t0 = Now;
    float stop = g.Half + 14 * u;
    while (Has(it) && g.Free && Now - t0 < 9 && Math.Abs(g.b.x - X) > stop) {
      float e = (float)(Now - t0), pull = Math.Max(0, Sin2(e * 5.5));
      it.tip = 14 - 26 * pull;
      it.q.a = 0.9f * pull;
      P.lean = -4 - 12 * pull;
      P.eyes = "strain";
      P.a1 = 0.9f + 0.5f * pull;
      if (pull > 0.5f)
        Bx.Tug(g, (X > g.b.x ? 1 : -1) * 150 * s, g.b.on != 0 && pull > 0.9f && Chance(0.1) ? -60 * s : 0);
      Bx.RodLine(it, g.b.x, g.b.y, pull > 0.3f ? 0 : 5 * u, LINE);
      yield return null;
    }
    if (!Has(it)) yield break;
    it.q.a = it.q.b = 0;
    P.lean = 0;
    DryArms();
    Holds("paw");
    it.tip = -8;
    if (!g.Free) yield break;
    P.eyes = "star";
    SayV(ToyBox.Plate(g) ? "toy.rod.plate" : Voice.For("toy.rod." + g.n) != null ? "toy.rod." + g.n : "toy.rod.got",
        1);
    yield return Hops(2, 14);
    yield return 1.7f;
    P.eyes = null;
  }
  public IEnumerator RodNothing(ToyItem it) {
    dir = Inward;
    yield return RodSeat();
    if (!Has(it)) yield break;
    Hold(it, "paw");
    it.tip = 24;
    it.q.b = 1;
    P.turn = 48;
    SayV("toy.rod.sit");
    double t0 = Now, bite = Rnd(5, 7);
    bool up = false;
    while (Has(it) && Now - t0 < bite + 3) {
      float e = (float)(Now - t0);
      V p = Bx.RodTip(it);
      float hx = LineX(p.x + dir * 3 * u), hy = LineY(hx);
      bool b1 = e > bite && e < bite + 1.4f;
      if (b1) {
        it.q.a = 0.5f + 0.4f * Sin2(e * 30);
        P.eyes = "big";
        hx += 2 * u * Sin2(e * 40);
        if (!up) {
          up = true;
          K.Bang(this);
        }
      } else {
        it.q.a *= 0.9f;
        P.eyes = e > bite ? "sad" : e > 3 && who == 2 ? "closed" : null;
      }
      Bx.RodLine(it, hx, hy, 0, LINE);
      P.lean = b1 ? -8 : 2 * Sin2(e);
      if (e > bite + 1.6f && bub == null && up) {
        up = false;
        SayV("toy.rod.none");
      }
      yield return null;
    }
    it.q.a = it.q.b = 0;
    P.eyes = null;
    yield return 1;
  }

  // ================= cake =================
  public IEnumerator CakeEat(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1.5f);
    if (!it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    yield return SitDown(false);
    P.turn = 40;
    if (it.q.on) {
      P.eyes = "star";
      it.q.t = 0;
      SayV("toy.cake.wish");
      yield return 1.8f;
      yield return Blow(it);
      if (!it.Free) yield break;
      it.q.on = false;
      K.FxAt(mon, "puff", it.b.x, it.b.High - u, 2, -20, Color.Empty);
      yield return 0.4f;
      yield return Uncandle(it);
      if (Chance(0.6)) {
        SayV("toy.cake.wished");
        yield return 1.8f;
      }
    }
    int n = who == 2 ? rnd.Next(3, 5) : rnd.Next(1, 3);
    for (int i = 0; i < n && it.q.n < 8 && it.Free; i++) {
      yield return Bite(it);
      if (i == 0) {
        SayV("toy.cake.bite");
        yield return 1;
      }
      yield return who == 2 ? 0.15f : 0.5f;
    }
    P.eyes = null;
    yield return 0.4f;
    SayV(it.q.n >= 8 ? "toy.cake.gone" : it.q.n == 7 ? "toy.cake.left1" : who == 2 ? "toy.cake.more"
        : "toy.cake.left", 0, null, Num(8 - it.q.n));
    yield return 2;
  }
  public IEnumerator CakeFace(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 0.6f);
    if (!it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    yield return CakeToMe(it);
    yield return Uncandle(it);
    if (!it.Free || ToyBox.Candle(it)) yield break;
    P.turn = 48;
    P.lean = 8;
    P.eyes = "closed";
    SayV("toy.cake.smell");
    yield return 1.5f;
    P.lean = 14;
    P.hip = 2;
    yield return 0.7f;
    P.eyes = "big";
    P.a0 = P.a1 = 1.8f;
    flail = 1;
    yield return 0.2f;
    if (!it.Free) yield break;
    P.lean = 34;
    P.hip = 1;
    q.v -= 7;
    it.q.n = Math.Min(8, it.q.n + 2);
    it.q.on = false;
    K.FxAt(mon, "crumb", it.b.x, it.b.High, 6, -60, Ink.H("#FFF4E4"));
    K.Dust(it.b.x, mon.ground, 4, s);
    cream = 1;
    P.prop = "toys";
    yield return 1.1f;
    P.lean = 0;
    P.hip = 3;
    DryArms();
    P.turn = 10;
    P.puff = true;
    P.eyes = null;
    yield return 1.0f;
    SayV("toy.cake.face");
    yield return 2.4f;
    P.puff = false;
    P.a1 = 1.7f;
    P.f1 = 3;
    P.eyes = "closed";
    yield return 0.22f;
    cream = 0.62f;
    P.a1 = 0.9f;
    yield return 0.2f;
    P.a1 = 1.7f;
    yield return 0.22f;
    cream = 0.34f;
    DryArms();
    P.eyes = "happy";
    yield return 0.7f;
    yield return Shake();
    V h = Head;
    K.FxAt(mon, "crumb", h.x, h.y, 7, -110, Ink.H("#FFF4E4"));
    cream = 0;
    P.prop = null;
    P.eyes = null;
    yield return 0.3f;
  }
  public IEnumerator CakeGuard(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 30;
    P.eyes = "sly";
    P.lx = -dir;
    yield return 0.6f;
    P.lx = dir;
    SayV("toy.cake.guard", 2);
    yield return 1.8f;
    Buddy o = K.Sees(this);
    yield return SitDown(false);
    double t0 = Now;
    while (Now - t0 < 6 && it.Free) {
      float e = (float)(Now - t0);
      P.eyes = "sly";
      P.lx = o != null ? (o.X > X ? 1 : -1) : Sin2(e * 1.6);
      if (e % 2.4f < 0.05f && it.q.n < 8) {
        yield return Bite(it);
        P.eyes = "closed";
        yield return 0.3f;
      }
      yield return null;
    }
    P.eyes = null;
    SayV("toy.cake.guard2", 2);
    yield return 1.9f;
  }
  public IEnumerator CakeEmpty(ToyItem it) {
    if (Has(it)) {
      Hold(it, ToyBox.High(this));
      it.turn = 0;
      P.eyes = "big";
      yield return 0.8f;
      it.tip = 180;
      it.oy = it.spot == "up" ? -2 : -6;
      yield return 0.8f;
      SayV("toy.cake.empty");
      yield return 1.9f;
      it.tip = 0;
      it.oy = 0;
      P.eyes = "sad";
      yield return 1;
    } else {
      P.lean = 9;
      P.eyes = "sad";
      SayV("toy.cake.empty");
      yield return 2;
      P.lean = 0;
    }
    P.eyes = null;
  }

  // ================= telescope =================
  public IEnumerator ScopeLook(ToyItem it, bool wrong) {
    if (Has(it)) {
      dir = K.cur.X > X ? 1 : -1;
      if (wrong) dir = -dir;
      yield return SetDown(it, 0.4f);
    }
    if (!it.Free || !Near(it, 8)) yield break;
    it.face = dir > 0 == !wrong ? 1 : -1;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 50;
    P.hip = 2.4f;
    yield return 0.4f;
    float x = it.b.x - dir * (it.Half + 5.2f * u);
    double t0 = Now;
    Buddy o = K.Sees(this);
    int c = o != null && Chance(0.45) ? 1 : 0;
    string key = wrong ? "toy.scope.wrong" : c == 1 ? "toy.scope.other" : K.Night && Chance(0.5) ? "toy.scope.night"
        : "toy.scope.mouse";
    bool said = false;
    while (Now - t0 < 8 && it.Free) {
      float e = (float)(Now - t0);
      Glide(x, 60);
      P.lean = 6;
      P.eyes = "wink";
      it.q.a += ((c == 1 ? 0.1f : 0.5f + 0.3f * Sin2(e * 0.9)) - it.q.a) * Math.Min(1, K.dtNow * 4);
      P.a1 = 0.9f;
      P.f1 = 2.6f;
      P.bx = 0.3f * Sin2(e * 1.7);
      if (e > 1.2f && !said) {
        said = true;
        SayV(key);
      }
      yield return null;
    }
    P.bx = 0;
    P.lean = 0;
    P.hip = 3;
    DryArms();
    P.eyes = "big";
    P.turn = 10;
    if (c == 0) LookCursor(false);
    yield return 0.7f;
    SayV(wrong ? "toy.scope.wrong2" : c == 1 ? "toy.scope.other2" : "toy.scope.end");
    yield return 2;
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // up on the highest thing there is, with one eye shut
  public IEnumerator ScopeHigh(ToyItem it) {
    ToyItem g = Lies("nuke");
    if (g == null) g = Lies("box");
    if (g == null) {
      yield return ScopeLook(it, false);
      yield break;
    }
    if (Has(it)) Hold(it, "arms");
    yield return Beside(g, 1, null);
    if (!g.Free) yield break;
    bool had = Has(it);
    if (g.n == "box") {
      yield return ScopeSub(it, g);
      yield break;
    }
    if (had) {
      Hold(it, "paw");
      it.tip = -90;
    }
    yield return Beside(g, 1, null);
    yield return ClimbOn(g, -2);
    if (!On(g)) yield break;
    if (Has(it)) {
      it.tip = 80;
      it.turn = 0;
      Holds("paw");
      P.a1 = 1.7f;
      P.f1 = 2.4f;
    }
    P.turn = 46;
    P.eyes = "wink";
    SayV("toy.scope.high", 1);
    double t0 = Now;
    while (On(g) && Now - t0 < 6) {
      float e = (float)(Now - t0);
      dir = e < 3 ? 1 : -1;
      P.lean = 3 * Sin2(e * 2);
      yield return null;
    }
    if (!On(g)) yield break;
    SayV("toy.scope.high2");
    yield return 1.8f;
    P.eyes = null;
    yield return HopOff(g, Inward);
  }

  // the box is a submarine now, and the telescope is all that looks out of the water
  IEnumerator ScopeSub(ToyItem it, ToyItem g) {
    if (!Has(it)) {
      yield return Fetch(it, "arms");
      if (!Has(it)) yield break;
      yield return Beside(g, 1, null);
    }
    if (!Has(it) || !g.Free || !Near(g, 10)) yield break;
    yield return ClimbOn(g, 0);
    if (!On(g)) yield break;
    g.oy = SITIN;
    P.dangle = 1;
    P.turn = 0;
    q.v -= 5;
    if (Has(it)) Hold(it, "up");
    P.eyes = who == 1 ? "star" : "sly";
    SayV("toy.scope.sub", 1);
    yield return 2;
    double t0 = Now;
    bool said = false;
    P.eyes = null;
    while (On(g) && Has(it) && Now - t0 < 8) {
      float e = (float)(Now - t0), k = Ease(e / 1.2f);
      P.loaf = k > 0.3f ? 1 : 0;
      g.oy = Lerp(SITIN, -3.4f, k);
      P.q = -0.2f * k;
      P.a0 = P.a1 = Lerp(2.4f, 0, k);
      it.oy = 6.5f * k;
      it.turn = e < 1.5f ? 0 : 80 * Sin2((e - 1.5f) * 1.2);
      if (e > 2.8f && !said) {
        said = true;
        SayV("toy.scope.sub2", 2);
      }
      yield return null;
    }
    if (!On(g)) yield break;
    it.turn = it.oy = 0;
    P.loaf = 0;
    P.dangle = 1;
    g.oy = SITIN;
    P.q = 0.1f;
    q.v += 6;
    if (Has(it)) Holds("up");
    P.eyes = "big";
    yield return 0.4f;
    P.q = 0;
    SayV("toy.scope.sub3");
    yield return 2.1f;
    P.eyes = null;
    yield return OutOf(g);
  }

  // ================= paint =================
  // cream on his face, 0 to 1
  public int card = -1;
  public float cream;

  // ================= blanket =================
  public IEnumerator BlanketHero(ToyItem it) {
    Hold(it, "worn");
    Bx.Wear(it, "cape");
    q.v += 3;
    P.turn = 30;
    P.a0 = P.a1 = 0.4f;
    P.eyes = "cool";
    yield return 0.5f;
    SayV("toy.blanket.hero", 1);
    yield return 1.7f;
    int d = Inward;
    dir = d;
    for (int i = 0; i < 2 && Has(it); i++) {
      Walkish();
      SetGait("run");
      goalX = Room(X + d * Rnd(330, 520) * s);
      double t0 = Now;
      while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 5) {
        P.a0 = -1;
        P.a1 = 2.2f;
        P.f1 = 3;
        yield return null;
      }
      goalX = float.NaN;
      d = -d;
      dir = d;
      yield return 0.3f;
    }
    if (!Has(it)) yield break;
    P.hip = 1.6f;
    P.q = -0.12f;
    yield return 0.3f;
    P.hip = 3;
    P.q = 0;
    SayV("toy.blanket.fly", 1);
    VX = d * 200 * s;
    Hop(64);
    while (surf == "air") {
      P.a0 = P.a1 = 1.2f;
      P.f0 = P.f1 = 4;
      P.lean = 34;
      yield return null;
    }
    if (surf != "ground") yield break;
    VX = 0;
    P.lean = 0;
    DryArms();
    P.loaf = 1;
    P.splay = 1;
    q.v -= 9;
    P.eyes = "x";
    K.Dust(X, Y, 7, s);
    yield return 1;
    P.eyes = null;
    yield return 0.3f;
    SayV("toy.blanket.land", 2);
    yield return 1.8f;
    P.loaf = 0;
    P.splay = 0;
    q.v += 3;
    yield return 0.4f;
    Bx.Wear(it, null);
  }
  public IEnumerator BlanketNap(ToyItem it) {
    yield return SitDown(false);
    Bx.Shift(it, "worn");
    Bx.Wear(it, "tuck");
    DryArms();
    P.loaf = 1;
    P.sit = 0;
    P.turn = 24;
    P.lean = 3;
    P.eyes = "sleepy";
    q.v += 2;
    yield return 0.6f;
    SayV("toy.blanket.nap", 2);
    yield return 2;
    P.eyes = "sleep";
    double t0 = Now, zz = Now + 0.6;
    float len = Rnd(11, 17);
    while (Has(it) && Now - t0 < len) {
      P.q = -0.07f + 0.045f * Sin2((Now - t0) * 1.6);
      if (Now > zz) {
        zz = Now + 1.8;
        V h = OnBody(6, -9);
        K.Zed(this, h.x, h.y);
      }
      yield return null;
    }
    if (!Has(it)) yield break;
    P.eyes = "sleepy";
    yield return 0.7f;
    P.loaf = 0;
    P.lean = 0;
    P.q = 0;
    P.eyes = null;
    SayV("toy.blanket.nap2", 2);
    yield return 1.8f;
    Bx.Wear(it, null);
  }
  public IEnumerator BlanketGhost(ToyItem it) {
    Hold(it, "worn");
    Bx.Wear(it, "ghost");
    q.v += 4;
    P.turn = 0;
    P.a0 = P.a1 = 0.6f;
    yield return 0.6f;
    SayV("toy.blanket.boo0", 2);
    yield return 1.6f;
    Buddy o = K.Sees(this);
    if (o != null && o.surf == "ground" && surf == "ground") {
      Walkish();
      float to = o.X + (X < o.X ? -1 : 1) * 24 * u;
      SetGait("sneak");
      goalV = Math.Max(goalV, 60 * s);
      goalX = Room(to);
      double t0 = Now;
      while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 12) {
        P.bx = 0.5f * Sin2(Now * 3);
        yield return null;
      }
      goalX = float.NaN;
      P.bx = 0;
      dir = o.X > X ? 1 : -1;
    }
    if (!Has(it)) yield break;
    P.turn = 30;
    P.a0 = P.a1 = 2.2f;
    q.v += 5;
    Hop(12);
    SayV("toy.blanket.boo", 1);
    if (Next2 != null && o.Free) {
      K.MyTurn(o);
      o.Over("boo", o.Spooked(this));
      K.MyTurn(this);
    }
    double t1 = Now;
    while (Now - t1 < 3) {
      P.bx = 0.7f * Sin2(Now * 5);
      P.a0 = 1.8f + 0.4f * Sin2(Now * 8);
      P.a1 = 1.8f - 0.4f * Sin2(Now * 8);
      yield return null;
    }
    P.bx = 0;
    if (!Has(it)) yield break;
    Bx.Wear(it, null);
    Hold(it, "arms");
    P.eyes = "happy";
    K.Dust(X, Y, 3, s);
    yield return 0.3f;
    SayV("toy.blanket.me");
    yield return 2;
    P.eyes = null;
  }
  public IEnumerator Spooked(Buddy g) {
    dir = g.X > X ? 1 : -1;
    if (who == 1) {
      P.eyes = "big";
      P.a0 = P.a1 = 2;
      P.mouth = "o";
      if (!Low3) Hop(20);
      while (surf == "air") yield return null;
      yield return 0.8f;
      P.mouth = null;
      DryArms();
    } else {
      P.lid = 0.3f;
      P.lx = dir;
      yield return 1.2f;
      P.lid = 0;
    }
    SayV("toy.blanket.seen");
    yield return 2;
    P.eyes = null;
    P.lx = 0;
  }

  // ================= kite =================
  // it hangs in the air at the end of its string; the wind plays with it
  void KiteAt(ToyItem it, float len, float e, float gust) {
    V h = Hand(1);
    float a = 0.62f + 0.16f * Sin2(e * 0.9) + 0.07f * Sin2(e * 2.7) - 0.2f * gust, x = h.x +
        dir * len * (float)Math.Cos(a), y = h.y - len * (float)Math.Sin(a);
    float k = Math.Min(1, K.dtNow * 5);
    it.b.x += (x - it.b.x) * k;
    it.b.y += (y - it.b.y) * k;
    it.b.a = dir * (0.35f + 0.25f * Sin2(e * 2.7) + 0.25f * gust);
    it.q.a = Math.Min(1, 0.5f + 0.5f * gust);
    it.q.b = gust;
    it.b.Turned();
    PointF p = it.b.Out(0, 0);
    Bx.Line(mon, h.x, h.y, p.X, p.Y, 6 * u * (1 - gust), LINE);
  }
  public IEnumerator KiteFly(ToyItem it) {
    if (!Has(it)) yield break;
    int d = Inward;
    dir = d;
    Hold(it, ToyBox.High(this));
    if (it.spot == "arms") P.turn = 42;
    SayV("toy.kite.go");
    yield return 1.5f;
    Walkish();
    SetGait("run");
    goalX = Room(X + d * 420 * s);
    Bx.ToScene(it);
    double t0 = Now;
    dir = d;
    float len = 10 * u;
    while (Has(it) && surf == "ground" && !float.IsNaN(goalX) && Now - t0 < 5) {
      float e = (float)(Now - t0);
      len = Lerp(8 * u, 58 * u, Ease(e / 1.6f));
      dir = d;
      P.a1 = 1.6f;
      int dd = dir;
      dir = -d;
      KiteAt(it, len, e, 0.2f);
      dir = dd;
      yield return null;
    }
    goalX = float.NaN;
    if (!Has(it)) yield break;
    dir = -d;
    P.turn = 30;
    P.lean = -6;
    P.eyes = "happy";
    t0 = Now;
    bool said = false;
    while (Has(it) && surf == "ground" && Now - t0 < 7) {
      float e = (float)(Now - t0);
      P.a1 = 1.7f + 0.2f * Sin2(e * 5);
      P.f1 = 1.5f;
      P.a0 = 0.8f;
      P.lean = -7 + 3 * Sin2(e * 1.4);
      P.lx = dir * 0.6f;
      P.ly = -0.9f;
      KiteAt(it, len, e, 0);
      if (e > 1.5 && !said) {
        said = true;
        SayV("toy.kite.up");
      }
      yield return null;
    }
    if (!Has(it)) yield break;
    P.eyes = "big";
    P.a0 = P.a1 = 2.4f;
    SayV("toy.kite.gust", 1);
    P.over = "#loose";
    t0 = Now;
    float x0 = X, reach = Math.Min(170 * s, Wall(dir) - 24 * u);
    if (reach < 0) reach = 0;
    while (Has(it) && surf == "ground" && Now - t0 < 3.4) {
      float e = (float)(Now - t0), k = e / 3.4f;
      P.dy = 30 * (float)Math.Sin(Math.PI * Math.Min(1, k * 1.02)) + 1.5f * Sin2(e * 6);
      X = x0 + dir * reach * Ease(k);
      P.lean = 10 * Sin2(e * 5);
      KiteAt(it, len, e + 7, 1);
      yield return null;
    }
    P.over = null;
    P.dy = 0;
    if (dyS.x > 3) DropOff();
    while (surf == "air") {
      if (Has(it)) KiteAt(it, len, 10.4f, 0.4f);
      yield return null;
    }
    if (surf != "ground" || !Has(it)) yield break;
    P.lean = 0;
    q.v -= 6;
    K.Dust(X, Y, 4, s);
    t0 = Now;
    P.a0 = P.a1 = 0.6f;
    P.eyes = "happy";
    SayV("toy.kite.down");
    while (Has(it) && Now - t0 < 2.4) {
      float e = (float)(Now - t0);
      KiteAt(it, Lerp(len, 12 * u, Ease(e / 2.2f)), e, 0);
      yield return null;
    }
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // the string round his middle, and then a nap: the kite takes him for a walk
  public IEnumerator KiteLazy(ToyItem it) {
    if (!Has(it)) yield break;
    dir = Inward;
    yield return SitDown(false);
    Bx.ToScene(it);
    P.turn = 30;
    SayV("toy.kite.tie", 2);
    double t0 = Now;
    float x0 = X, reach = Math.Min(150 * s, Wall(dir) - 24 * u), len = 52 * u;
    if (reach < 0) reach = 0;
    while (Has(it) && surf == "ground" && Now - t0 < 11) {
      float e = (float)(Now - t0);
      len = Lerp(8 * u, 54 * u, Ease(e / 2));
      P.eyes = e > 2.4 ? "sleep" : "sleepy";
      P.loaf = e > 2.4 ? 1 : 0;
      P.sit = e > 2.4 ? 0 : 1;
      P.a1 = 0.3f;
      float tug = Math.Max(0, Sin2(e * 1.7));
      if (e > 3.5) {
        X = x0 + dir * reach * Ease((e - 3.5f) / 6.5f);
        if (tug > 0.9f && Chance(0.1)) K.Puff(X - dir * 6 * u, Y, -dir, s);
      }
      KiteAt(it, len, e, 0.3f * tug);
      yield return null;
    }
    if (!Has(it)) yield break;
    P.loaf = 0;
    P.eyes = "big";
    int kd = dir;
    t0 = Now;
    while (Has(it) && Now - t0 < 1) {
      float e = (float)(Now - t0);
      dir = kd;
      KiteAt(it, len, e, 0);
      dir = e < 0.5f ? kd : -kd;
      P.turn = 30;
      yield return null;
    }
    dir = kd;
    SayV("toy.kite.where");
    t0 = Now;
    while (Has(it) && Now - t0 < 2.2) {
      float e = (float)(Now - t0);
      KiteAt(it, Lerp(len, 12 * u, Ease(e / 2)), e, 0);
      yield return null;
    }
    P.eyes = null;
  }

  // ================= rubber duck =================
  public IEnumerator Squeeze(ToyItem it) {
    q.v -= 2;
    P.f0 = P.f1 = 1.4f;
    Bx.Squeak(it, 400);
    yield return 0.16f;
    P.f0 = P.f1 = 2.2f;
  }
  // it always has the last word
  public IEnumerator DuckTalk(ToyItem it) {
    Hold(it, "paw");
    P.turn = 48;
    P.a1 = 0.75f;
    P.f1 = 1.2f;
    it.ox = -7;
    it.oy = 1.5f;
    it.turn = dir > 0 ? 215 : 145;
    P.lx = 0.8f * dir;
    P.ly = 0.1f;
    yield return 0.5f;
    SayV("toy.duck.ask");
    yield return 1.8f;
    if (!Has(it)) yield break;
    yield return Squeeze(it);
    P.eyes = "big";
    yield return 0.8f;
    SayV("toy.duck.what");
    yield return 1.5f;
    if (!Has(it)) yield break;
    yield return Squeeze(it);
    yield return 0.15f;
    yield return Squeeze(it);
    P.eyes = who == 1 ? "star" : "sly";
    yield return 0.7f;
    SayV("toy.duck.says");
    yield return 2.1f;
    if (Has(it) && Chance(0.6)) {
      P.eyes = null;
      yield return Squeeze(it);
      yield return 0.6f;
      SayV("toy.duck.last");
      yield return 1.7f;
    }
    P.eyes = null;
    P.ly = 0;
  }
  public IEnumerator DuckHead(ToyItem it) {
    Hold(it, "head");
    DryArms();
    P.turn = 10;
    P.eyes = "happy";
    q.v -= 3;
    yield return 0.6f;
    SayV("toy.duck.hat");
    yield return 1.7f;
    int d = Inward;
    for (int i = 0; i < 2 && Has(it); i++) {
      Walkish();
      SetGait("walk");
      goalV *= 0.8f;
      goalX = Room(X + d * Rnd(190, 330) * s);
      double t0 = Now;
      while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 7) {
        P.a0 = P.a1 = 0.9f;
        P.eyes = "closed";
        P.lid = 0;
        if (Chance(0.006)) Bx.Squeak(it, 400);
        yield return null;
      }
      goalX = float.NaN;
      P.turn = 0;
      P.eyes = "happy";
      yield return 0.9f;
      d = -d;
      dir = d;
    }
    if (!Has(it)) yield break;
    yield return Wave2(it);
    P.eyes = null;
  }
  IEnumerator Wave2(ToyItem it) {
    P.lean = 13;
    P.eyes = "big";
    yield return 0.25f;
    if (Has(it)) {
      Bx.Loose(it, dir * 40 * s, -30 * s);
      Bx.Squeak(it, 400);
    }
    P.lean = 0;
    DryArms();
    yield return 0.7f;
    SayV("toy.duck.fell");
    yield return 1.8f;
  }
  public IEnumerator DuckJoke(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 5);
    if (!it.Free) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 24;
    yield return 0.4f;
    SayV("toy.duck.joke");
    yield return 3.4f;
    EyesOn(it);
    P.eyes = "happy";
    yield return 0.6f;
    yield return Gest("laugh");
    P.eyes = "big";
    EyesOn(it);
    yield return 2.0f;
    SayV("toy.duck.silent");
    yield return 2;
    P.eyes = "sad";
    yield return 0.8f;
    if (it.Free && Near(it, 9)) {
      yield return Beside(it, 0.5f, null);
      P.f1 = 3;
      P.a1 = 0.4f;
      yield return 0.2f;
      if (it.Free) Bx.Squeak(it, 400);
      yield return 0.2f;
      P.eyes = "star";
      P.a1 = P.f1 = 0;
      SayV("toy.duck.laughs", 1);
      yield return 1.9f;
    }
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // the duck goes to sea
  public IEnumerator DuckBoat(ToyItem it) {
    ToyItem g = Lies("box");
    if (g == null) {
      yield return DuckTalk(it);
      yield break;
    }
    if (Has(it)) Hold(it, "arms");
    yield return Beside(g, 0.8f, null);
    if (!Has(it) || !g.Free) yield break;
    dir = g.b.x > X ? 1 : -1;
    P.turn = 44;
    SayV("toy.duck.sea");
    yield return 1.6f;
    yield return Move3(it, g.b.x, g.b.High - it.d.cy * it.b.k - 2, 0, 0.4f);
    if (it.by == this) Bx.Loose(it, 0, 0);
    DryArms();
    it.b.vx = it.b.vy = 0;
    yield return 0.8f;
    P.a1 = 2;
    double t0 = Now;
    while (Now - t0 < 2.4 && g.Free && Near(g, 8)) {
      float e = (float)(Now - t0);
      P.lean = 6 * Sin2(e * 4);
      P.a0 = P.a1 = 0.4f;
      P.f0 = P.f1 = 3;
      if (g.b.on == 1 && !g.b.awake) { Bx.Push(this, g, 26 * s * Sin2(e * 4) * dir, 0, 0); }
      yield return null;
    }
    P.lean = 0;
    DryArms();
    SayV("toy.duck.sea2");
    yield return 2;
  }

  // ================= jetpack =================
  public IEnumerator JetFly(ToyItem it) {
    // seen: something hit him up there and he stopped to look: the flight goes on where it was
    Hold(it, "back");
    DryArms();
    P.turn = 52;
    P.eyes = "cool";
    dir = Inward;
    yield return 0.6f;
    SayV("toy.jet.count");
    yield return 1.8f;
    if (!Has(it)) yield break;
    double t0 = Now;
    while (Has(it) && Now - t0 < 0.9) {
      it.q.a = 0.35f + 0.2f * Sin2(Now * 40);
      P.q = -0.06f;
      P.bx = 0.25f * Sin2(Now * 50);
      K.Puff(X, Y, rnd.Next(2) * 2 - 1, s);
      yield return null;
    }
    P.bx = 0;
    if (!Has(it)) yield break;
    P.over = "#loose";
    P.eyes = "big";
    SayV("toy.jet.up", 1);
    float x0 = X, span = Math.Min(Math.Max(0, Wall(dir) - 30 * u), 620 * s), high =
        Math.Min(150, (mon.ground - mon.scr.Top) / u - 60);
    t0 = Now;
    int d = dir;
    float T = 7.4f;
    double sm = 0, seen = Now;
    while (Has(it) && surf == "ground" && Now - t0 < T) {
      if (Now - seen > 0.1) t0 += Now - seen;
      seen = Now;
      float k = (float)((Now - t0) / T), w = (float)(Now - t0), h = k < 0.22f ? Ease(k / 0.22f) * 0.7f : k < 0.62f
          ? 0.7f + 0.3f * Sin2((k - 0.22f) * 15) : 0.7f * (1 - Ease((k - 0.62f) / 0.38f)) + 0.1f * (1 - k), loop =
          Cl((k - 0.36f) / 0.2f, 0, 1);
      it.q.a = k < 0.62f ? 0.9f : 0.35f + 0.5f * Math.Max(0, Sin2(w * 21));
      P.dy = high * h;
      X = x0 + d * span * Ease(k) + 14 * u * Sin2(w * 2.2) * (1 - k);
      dir = d;
      P.turn = 62;
      P.a0 = P.a1 = 1.2f + 0.8f * Sin2(w * 13);
      roll = loop > 0 && loop < 1 ? -d * 360 * Ease(loop) : float.NaN;
      if (float.IsNaN(roll)) {
        rot.x = Wrap(rot.x);
        P.lean = 12 * Sin2(w * 3.1);
      }
      P.eyes = k < 0.3f ? "big" : k < 0.62f ? "happy" : "strain";
      if (Now > sm) {
        sm = Now + 0.05;
        PFx f = K.Fx("smoke", X - d * 6 * u, FeetY() + 1 * u);
        f.life = 0.8f;
        f.size = Rnd(0.5, 0.9);
        f.vy = 40 * s;
      }
      yield return null;
    }
    roll = float.NaN;
    P.over = null;
    P.dy = 0;
    it.q.a = 0;
    if (dyS.x > 3) DropOff();
    while (surf == "air") yield return null;
    if (surf != "ground") yield break;
    DryArms();
    P.lean = 0;
    P.loaf = 1;
    P.splay = 1;
    q.v -= 10;
    P.eyes = "swirl";
    K.Dust(X, Y, 9, s);
    yield return 1.2f;
    P.loaf = 0;
    P.splay = 0;
    q.v += 3;
    P.eyes = "star";
    yield return 0.4f;
    SayV("toy.jet.end", 1);
    yield return 2.1f;
    P.eyes = null;
  }
  // on the lowest step it is the best armchair in the world
  public IEnumerator JetChair(ToyItem it) {
    Hold(it, "back");
    DryArms();
    P.turn = 50;
    dir = Inward;
    SayV("toy.jet.loud", 2);
    yield return 1.8f;
    if (!Has(it)) yield break;
    it.q.a = 0.15f;
    P.over = "#loose";
    double t0 = Now;
    float sway = 0;
    bool said = false;
    while (Has(it) && surf == "ground" && Now - t0 < 9.5) {
      float e = (float)(Now - t0), k = Ease(e / 1.6f) * (1 - Ease((e - 8.4f) / 1.1f));
      it.q.a = 0.14f + 0.08f * Sin2(e * 30);
      P.dy = 15 * k + 1.6f * k * Sin2(e * 1.7);
      float to = 16 * u * k * Sin2(e * 0.6), st = Cl(to - sway, -1.6f * u, 1.6f * u);
      sway += st;
      X += st;
      P.tuck = 1;
      P.eyes = e < 2 ? null : "closed";
      P.a0 = P.a1 = -0.4f;
      P.lean = -9 * k;
      if (e > 3 && !said) {
        said = true;
        SayV("toy.jet.chair", 2);
      }
      yield return null;
    }
    it.q.a = 0;
    P.over = null;
    P.tuck = 0;
    P.lean = 0;
    P.dy = 0;
    DryArms();
    P.eyes = null;
    yield return 0.5f;
    SayV("toy.jet.warm", 2);
    yield return 1.9f;
  }
  // the jetpack on his back and wheels under his feet. He has thought of everything but the wall
  public IEnumerator JetBoard(ToyItem it) {
    ToyItem g = Lies("board");
    if (g == null) {
      yield return JetFly(it);
      yield break;
    }
    Hold(it, "back");
    DryArms();
    yield return Beside(g, 1, null);
    if (!Has(it) || !g.Free || !Near(g, 8)) yield break;
    P.turn = 40;
    EyesOn(g);
    P.eyes = "big";
    yield return 0.6f;
    P.eyes = who == 1 ? "star" : "cool";
    SayV("toy.jetboard");
    yield return 2.2f;
    P.lx = P.ly = 0;
    if (!Has(it) || !g.Free || !Near(g, 8)) yield break;
    yield return ClimbOn(g, 0);
    if (!On(g) || !Has(it)) yield break;
    Buddy o = K.Other(this);
    int d = Wall(1) > Wall(-1) ? 1 : -1;
    if (o.Out && o.mon == mon && (o.X - X) * d > 0 && Math.Abs(o.X - X) < 420 * s && Wall(-d) > 420 * s) d = -d;
    dir = d;
    P.turn = 62;
    P.eyes = "cool";
    P.hip = 2.4f;
    yield return 0.5f;
    double t0 = Now, sm = 0;
    while (On(g) && Has(it) && Now - t0 < 1.1) {
      it.q.a = 0.35f + 0.2f * Sin2(Now * 40);
      P.q = -0.06f;
      P.bx = 0.25f * Sin2(Now * 50);
      P.lean = 9;
      if (Now > sm) {
        sm = Now + 0.06;
        K.Puff(X - d * 9 * u, mon.ground, -d, s);
      }
      yield return null;
    }
    P.bx = 0;
    P.q = 0;
    if (!On(g) || !Has(it)) yield break;
    P.eyes = "big";
    SayV("toy.jetboard.go", 1);
    q.v -= 5;
    t0 = Now;
    float v = 0;
    int stuck = 0;
    while (On(g) && Has(it) && Now - t0 < 7) {
      float e = (float)(Now - t0);
      stuck = e > 0.2f && g.b.vx * d < v * 0.55f ? stuck + 1 : 0;
      if (stuck > 1 || Wall(d) < g.Half + 2 * u) break;
      v = Math.Min(940 * s, 200 * s + 840 * s * e);
      if (!Bx.Push(this, g, d * v, g.b.vy, 0)) break;
      it.q.a = 0.9f;
      dir = d;
      P.turn = 62;
      P.hip = 2.3f;
      P.lean = 22 + 3 * Sin2(e * 23);
      P.a0 = P.a1 = 1.7f + 0.5f * Sin2(e * 19);
      P.f0 = P.f1 = -2;
      P.eyes = who == 2 ? "strain" : e < 0.7f ? "big" : "happy";
      if (Now > sm) {
        sm = Now + 0.045;
        PFx f = K.Fx("smoke", X - d * 10 * u, FeetY() - 4 * u);
        f.life = 0.8f;
        f.size = Rnd(0.5, 0.9);
        f.vx = -d * 60 * s;
        f.vy = -14 * s;
      }
      yield return null;
    }
    // the board stops at the wall (or at the other one). He does not
    it.q.a = 0.3f;
    P.lean = 0;
    P.hip = 3;
    if (!On(g) || !Has(it)) yield break;
    bool over = o.Out && o.mon == mon && (o.X - X) * d > 0 && Math.Abs(o.X - X) < 60 * s;
    g.rider = null;
    DropOff();
    if (surf == "ground") {
      surf = "air";
      Y = mon.ground - 3 * u;
      fallFrom = Y;
      airSince = Now;
    }
    VX = d * Math.Max(300 * s, v * 0.8f);
    VY = (over ? -560 : -300) * s;
    flail = 1;
    P.a0 = P.a1 = 2;
    P.eyes = "big";
    t0 = Now;
    while (surf == "air") {
      it.q.a = Now - t0 < 0.35 ? 0.8f : 0.2f + 0.2f * Math.Max(0, Sin2(Now * 25));
      yield return null;
    }
    it.q.a = 0;
    if (surf != "ground") yield break;
    DryArms();
    P.loaf = 1;
    P.splay = 1;
    q.v -= 10;
    P.eyes = "x";
    K.Dust(X, Y, 9, s);
    VX = 0;
    yield return 0.7f;
    for (int i = 0; i < 2; i++) {
      PFx f = K.Fx("smoke", X - dir * (3 + 3 * i) * u, FeetY() - 9 * u);
      f.life = 1.3f;
      f.size = 0.7f;
      f.vy = -26 * s;
    }
    yield return 0.6f;
    P.loaf = 0;
    P.splay = 0;
    q.v += 3;
    P.eyes = who == 1 ? "star" : null;
    yield return 0.4f;
    dir = g.b.x > X ? 1 : -1;
    P.turn = 36;
    SayV("toy.jetboard.end", 1);
    yield return 2.3f;
    P.eyes = null;
  }

  // ================= magnet =================
  public ToyItem Iron() {
    foreach (string n in new string[] { "car", "scope", "jet", "board", "guitar" }) {
      ToyItem i = Lies(n);
      if (i != null) return i;
    }
    return null;
  }
  public IEnumerator MagnetHunt(ToyItem it) {
    ToyItem g = Iron();
    if (g == null) {
      yield return MagnetNone(it);
      yield break;
    }
    Hold(it, "paw");
    it.tip = 90;
    P.a1 = 0.8f;
    P.f1 = 3;
    dir = g.b.x > X ? 1 : -1;
    P.turn = 46;
    SayV("toy.magnet.go");
    yield return 1.6f;
    it.q.a = 0.4f;
    P.a1 = 0.8f;
    P.f1 = 3;
    yield return Go(g.b.x - dir * (g.Half + 19 * u), "sneak");
    if (!Has(it) || !g.Free || Math.Abs(g.b.x - X) > g.Half + 30 * u) yield break;
    dir = g.b.x > X ? 1 : -1;
    P.turn = 46;
    P.eyes = "big";
    double t0 = Now;
    while (Has(it) && Now - t0 < 0.9) {
      it.q.a = 0.6f + 0.4f * Sin2(Now * 30);
      P.bx = 0.2f * Sin2(Now * 40);
      P.lean = 6 * Ease((float)(Now - t0) * 2);
      yield return null;
    }
    P.bx = 0;
    if (!Has(it) || !g.Free) yield break;
    Bx.InPaw(g, this, "scene");
    V h = Hand(1);
    yield return Move3(g, h.x + dir * (g.Half + 4 * u), h.y, 0, 0.09f);
    if (!Has(g)) yield break;
    q.v -= 6;
    P.lean = -14;
    P.eyes = "star";
    K.Spark(h.x + dir * 6 * u, h.y, 9);
    SayV("toy.magnet.clack", 1);
    float ga = Rnd(-14, 14) / 57.3f;
    t0 = Now;
    while (Has(it) && Has(g) && Now - t0 < 5.4) {
      float e = (float)(Now - t0);
      bool shake = e > 2.4f;
      P.lean = shake ? 11 * Sin2(e * 13) : -3;
      P.a1 = shake ? 1.2f + 0.7f * Sin2(e * 13) : 0.8f;
      P.a0 = shake ? 1.2f : 0;
      P.f1 = 3;
      P.eyes = shake ? "strain" : "star";
      h = Hand(1);
      g.b.x = h.x + dir * (g.Half + 4 * u);
      g.b.y = h.y;
      g.b.a = ga + 0.2f * Sin2(e * 13) * (shake ? 1 : 0);
      g.b.Turned();
      if (e > 2.6f && e < 2.7f && bub == null) SayV("toy.magnet.off");
      yield return null;
    }
    if (Has(g)) {
      Bx.Loose(g, dir * 130 * s, -170 * s);
      g.b.w = dir * 5;
    }
    it.q.a = 0;
    P.lean = 0;
    DryArms();
    Holds("paw");
    P.eyes = "big";
    yield return 0.8f;
    SayV("toy.magnet.end");
    yield return 1.8f;
    P.eyes = null;
  }
  // this time it is he who comes along
  public IEnumerator MagnetStuck(ToyItem it) {
    ToyItem g = Lies("nuke");
    if (g == null) {
      yield return MagnetNone(it);
      yield break;
    }
    Hold(it, "paw");
    it.tip = 90;
    it.q.a = 0.5f;
    P.f1 = 3;
    dir = g.b.x > X ? 1 : -1;
    P.turn = 46;
    SayV("toy.magnet.go");
    yield return 1.4f;
    yield return Go(g.b.x - dir * (g.Half + 34 * u), "walk");
    if (!Has(it) || !g.Free) yield break;
    dir = g.b.x > X ? 1 : -1;
    P.turn = 46;
    P.eyes = "big";
    it.q.a = 1;
    P.lean = 20;
    yield return 0.4f;
    double t0 = Now;
    float x0 = X, x1 = g.b.x - dir * (g.Half + 9 * u);
    while (Has(it) && g.Free && Now - t0 < 0.42) {
      X = Lerp(x0, x1, Ease((float)((Now - t0) / 0.42)));
      K.Puff(X, Y, -dir, s);
      yield return null;
    }
    if (!g.Free) yield break;
    q.v -= 7;
    K.Spark(Hand(1).x, Hand(1).y, 9);
    Bx.NukeBump(g, 260);
    SayV("toy.magnet.stuck", 1);
    yield return 1.6f;
    t0 = Now;
    while (Has(it) && Now - t0 < 3) {
      P.lean = -16 + 5 * Sin2(Now * 9);
      P.eyes = "strain";
      P.a0 = P.a1 = 1;
      P.f0 = P.f1 = 4;
      if (Chance(0.06)) K.Puff(X, Y, -dir, s);
      yield return null;
    }
    it.q.a = 0;
    P.eyes = "big";
    VX = -dir * 170 * s;
    P.lean = -24;
    yield return 0.3f;
    VX = 0;
    P.lean = 0;
    P.sit = 1;
    q.v -= 6;
    yield return 0.6f;
    P.eyes = null;
    SayV("toy.magnet.likes");
    yield return 2.1f;
    P.sit = 0;
  }
  public IEnumerator MagnetNone(ToyItem it) {
    Hold(it, "paw");
    it.tip = 90;
    P.f1 = 3;
    it.q.a = 0.4f;
    dir = K.cur.X > X ? 1 : -1;
    P.turn = 44;
    SayV("toy.magnet.mouse");
    double t0 = Now;
    while (Has(it) && Now - t0 < 5) {
      float e = (float)(Now - t0);
      dir = K.cur.X > X ? 1 : -1;
      LookCursor(false);
      P.a1 = 1.2f + 0.2f * Sin2(e * 5);
      P.f1 = 3;
      P.lean = 7;
      it.q.a = 0.5f + 0.5f * Math.Max(0, Sin2(e * 4));
      yield return null;
    }
    it.q.a = 0;
    P.lean = 0;
    P.eyes = "sad";
    SayV("toy.magnet.nothing");
    yield return 2;
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // the magnet pulls the skateboard, the skateboard carries him, and he carries the magnet. He has worked it all out
  public IEnumerator MagnetBoard(ToyItem it) {
    ToyItem g = Lies("board");
    if (g == null) {
      yield return MagnetNone(it);
      yield break;
    }
    Hold(it, "paw");
    it.tip = 90;
    P.f1 = 3;
    yield return Beside(g, 1, null);
    if (!Has(it) || !g.Free || !Near(g, 8)) yield break;
    P.turn = 40;
    EyesOn(g);
    P.eyes = who == 1 ? "star" : "sly";
    SayV("toy.magnet.engine");
    yield return 2.7f;
    P.lx = P.ly = 0;
    P.eyes = null;
    if (!Has(it) || !g.Free || !Near(g, 8)) yield break;
    yield return ClimbOn(g, 0);
    if (!On(g) || !Has(it)) yield break;
    int d = Bx.FreeSide(this, g, Inward, 300 * u);
    dir = d;
    double t0 = Now;
    bool said = false;
    while (On(g) && Has(it) && Now - t0 < 5.4) {
      float e = (float)(Now - t0), k = Cl(e / 3, 0, 1);
      dir = d;
      P.turn = 48;
      P.hip = 2.6f;
      P.a1 = 0.9f + 0.1f * k * Sin2(e * 31);
      P.f1 = 3.2f;
      P.lean = 3 + 13 * k;
      P.bx = 0.2f * k * Sin2(e * 47);
      P.eyes = e < 1.2f ? "happy" : "strain";
      it.q.a = 0.6f + 0.4f * Math.Max(0, Sin2(e * 6));
      if (e > 2.2f && !said) {
        said = true;
        SayV("toy.magnet.engine2");
      }
      yield return null;
    }
    // he looks down at the wheels, then at the owner. And then he helps a little
    P.bx = 0;
    P.hip = 3;
    P.lean = 0;
    if (!On(g) || !Has(it)) yield break;
    it.q.a = 0.3f;
    P.eyes = "big";
    P.ly = 1;
    P.lx = 0.2f * d;
    yield return 0.8f;
    P.eyes = "sly";
    t0 = Now;
    while (On(g) && Now - t0 < 1.2) {
      LookCursor(true);
      yield return null;
    }
    P.lx = P.ly = 0;
    if (!On(g) || !Has(it)) yield break;
    P.eyes = "closed";
    yield return Kick(g, d, 280 * s);
    if (!On(g) || !Has(it)) yield break;
    it.q.a = 0.9f;
    SayV("toy.magnet.engine3", who == 1 ? 1 : 0);
    t0 = Now;
    while (On(g) && Has(it) && Now - t0 < 7 && Bx.FreeWay(this, g, d) > 16 * u
        && (Now - t0 < 0.5 || Math.Abs(g.b.vx) > 14 * s)) {
      float e = (float)(Now - t0);
      dir = d;
      P.turn = 48;
      P.hip = 2.6f;
      P.a1 = 1.0f + 0.15f * Sin2(e * 7);
      P.f1 = 3.2f;
      P.lean = -5 + 2 * Sin2(e * 4);
      P.eyes = who == 1 ? "star" : "cool";
      it.q.a = 0.7f + 0.3f * Math.Max(0, Sin2(e * 6));
      yield return null;
    }
    if (!On(g)) yield break;
    Bx.Push(this, g, 0, g.b.vy, 0);
    it.q.a = 0;
    P.lean = 0;
    P.hip = 3;
    P.eyes = "big";
    yield return 0.9f;
    SayV("toy.magnet.engine4");
    yield return 2.2f;
    P.eyes = null;
    if (On(g)) yield return HopOff(g, d);
  }

  // ================= plant =================
  public IEnumerator PlantTalk(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    yield return SitDown(false);
    P.turn = 42;
    P.lean = 6;
    SayV("toy.plant.talk");
    yield return 2.4f;
    bool more = it.q.a < 5.9f;
    if (more) {
      for (int i = 0; i < 3 && it.Free; i++) {
        Bx.Lean(it, 0.85f * Sin2(i * 2), 0.5);
        P.ly = 0.3f;
        yield return 0.5f;
      }
      if (!it.Free) yield break;
      Bx.Grow1(it);
      P.eyes = "big";
      q.v += 3;
      yield return 0.8f;
      SayV("toy.plant.grew", 1);
      yield return 2;
    } else {
      yield return 1;
      SayV("toy.plant.big");
      yield return 2;
    }
    P.lean = 0;
    P.eyes = null;
    P.ly = 0;
  }
  public IEnumerator PlantHide(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 0.5f);
    if (!it.Free || !Near(it, 8)) yield break;
    it.front = true;
    float x = it.b.x;
    P.eyes = "sly";
    yield return Go(x, "sneak");
    it.front = true;
    if (surf != "ground") yield break;
    P.turn = 0;
    P.loaf = 0.8f;
    P.a0 = P.a1 = 1.5f;
    P.eyes = "closed";
    SayV("toy.plant.hide", 2);
    yield return 2;
    double t0 = Now;
    while (Now - t0 < 5 && it.Free) {
      it.front = true;
      P.eyes = "closed";
      if ((Now - t0) % 1.9 > 1.5) {
        P.eyes = null;
        LookCursor(false);
      }
      P.turn = 0;
      yield return null;
    }
    P.lx = P.ly = 0;
    SayV("toy.plant.found");
    yield return 2;
    it.front = false;
    P.loaf = 0;
    P.eyes = null;
    DryArms();
    yield return Go(Room(X + Inward * 30 * u), "walk");
  }
  public IEnumerator PlantMeasure(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 0.5f);
    if (!it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 30;
    P.hip = 3.6f;
    P.a1 = 2.2f;
    P.f1 = 1;
    yield return 0.7f;
    P.a1 = 0.6f;
    P.f1 = 2;
    P.eyes = "wink";
    yield return 0.8f;
    P.hip = 3;
    P.a1 = 0;
    P.f1 = 0;
    P.eyes = null;
    bool less = it.q.a < 3.5f;
    SayV(less ? "toy.plant.small" : "toy.plant.tall");
    yield return 2.2f;
    P.lean = 5;
    EyesOn(it);
    yield return 1;
    P.lean = 0;
    SayV("toy.plant.note");
    yield return 1.9f;
    P.lx = P.ly = 0;
  }

  // ================= toy car =================
  IEnumerator Wind(ToyItem it, int turns) {
    P.turn = 44;
    P.hip = 2;
    P.lean = 7;
    P.ly = 0.6f;
    for (int i = 0; i < turns && it.Free && Near(it, 8); i++) {
      P.a1 = 0.9f;
      P.f1 = 3;
      it.q.b -= 60;
      yield return 0.1f;
      P.a1 = 0.3f;
      P.f1 = 2.4f;
      it.q.b -= 60;
      yield return 0.12f;
    }
    P.hip = 3;
    P.lean = 0;
    P.ly = 0;
    DryArms();
  }
  public IEnumerator CarWind(ToyItem it) {
    yield return GetReady(it, 270 * u);
    if (!it.Free || !Near(it, 8)) yield break;
    it.face = it.b.x > X ? 1 : -1;
    SayV("toy.car.key");
    yield return Wind(it, 7);
    if (!it.Free || !Near(it, 8)) yield break;
    it.wound = Math.Min(Rnd(2.6, 4.2), Math.Max(0.6f, (Bx.FreeWay(this, it, it.face) - 20 * u) / (240 * s)));
    Bx.Push(this, it, it.face * 40 * s, 0, 0);
    q.v += 3;
    P.eyes = "star";
    yield return 0.35f;
    SayV("toy.car.go", 1);
    double t0 = Now;
    Walkish();
    while (Now - t0 < 6 && it.Free && surf == "ground") {
      float to = Room(it.b.x - Math.Sign(it.b.x - X) * (it.Half + 13 * u));
      if (Math.Abs(to - X) > 5 * u) {
        SetGait(Math.Abs(to - X) > 70 * u ? "run" : "trot");
        goalX = to;
      }
      EyesOn(it);
      if (it.wound <= 0 && Math.Abs(it.b.vx) < 10 * s) break;
      yield return null;
    }
    goalX = float.NaN;
    P.eyes = "happy";
    P.lx = P.ly = 0;
    yield return 0.4f;
    SayV("toy.car.end");
    yield return 1.9f;
    P.eyes = null;
  }
  // it is much too small for him. Where he wants to go there is room: else he turns it round first (Drive)
  public IEnumerator CarRide(ToyItem it) {
    if (Has(it)) yield return GetReady(it, RideFar * 0.4f);
    if (!it.Free || !Near(it, 8)) yield break;
    it.face = it.b.x > X ? 1 : -1;
    yield return Wind(it, 5);
    if (!it.Free) yield break;
    if (!Near(it, 9)) {
      yield return Beside(it, 1, null);
      it.face = it.b.x > X ? 1 : -1;
    }
    it.thru = true;
    SayV("toy.car.in");
    yield return ClimbOn(it, -1);
    if (!On(it)) yield break;
    P.sit = 1;
    P.turn = 48;
    dir = it.face;
    P.a0 = P.a1 = 0.6f;
    P.f0 = P.f1 = 3;
    yield return 0.6f;
    if (!On(it)) yield break;
    int d = Bx.FreeSide(this, it, it.face, RideFar * 0.4f);
    if (d != it.face) {
      P.lx = it.face;
      P.eyes = "big";
      yield return 0.6f;
      if (!On(it)) yield break;
      P.lx = 0;
      P.eyes = null;
      it.face = d;
      double t0 = Now;
      while (On(it) && Now - t0 < 0.55) {
        float k = (float)((Now - t0) / 0.55);
        dir = k < 0.5f ? -d : d;
        P.turn = 48 * Math.Abs(1 - 2 * k);
        P.lean = 6 * Sin2(k * 6.3);
        yield return null;
      }
      P.lean = 0;
      dir = d;
      P.turn = 48;
      yield return 0.2f;
    }
    if (!On(it)) yield break;
    SayV("toy.car.brum", 1);
    yield return Drive(it, RideFar, Chance(0.12));
    if (!On(it)) yield break;
    it.wound = 0;
    yield return 0.6f;
    P.eyes = null;
    SayV("toy.car.stop");
    yield return 1.9f;
    P.sit = 0;
    if (On(it)) yield return HopOff(it, -it.face);
  }
  public IEnumerator CarDuck(ToyItem it) {
    ToyItem g = Lies("duck");
    if (g == null) {
      yield return CarWind(it);
      yield break;
    }
    yield return GetReady(it, 190 * u);
    if (!it.Free) yield break;
    int go = it.face;
    SayV("toy.car.driver");
    yield return Fetch(g, "arms");
    if (!Has(g) || !it.Free) yield break;
    yield return Beside(it, 0.6f, null);
    if (Has(g) && it.Free && (it.b.x - X) * go < 0 && Bx.FreeWay(this, it, -go) < 190 * u)
      yield return Round(it, -go);
    if (!Has(g) || !it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    it.face = dir;
    yield return Move3(g, it.b.x, it.b.High - g.d.cy * g.b.k - 1, 0, 0.35f);
    if (g.by == this) Bx.Loose(g, 0, 0);
    g.b.vx = g.b.vy = 0;
    DryArms();
    yield return 0.5f;
    yield return Wind(it, 6);
    if (!it.Free || !Near(it, 8)) yield break;
    it.wound = Math.Min(Rnd(1.6, 2.6), Math.Max(0.2f, (Bx.FreeWay(this, it, it.face) - 20 * u) / (240 * s)));
    Bx.Push(this, it, it.face * 30 * s, 0, 0);
    g.b.Wake();
    P.a1 = 1.9f;
    SayV("toy.car.bye");
    double t0 = Now;
    while (Now - t0 < 3.4) {
      P.a1 = 1.9f + 0.4f * Sin2(Now * 13);
      EyesOn(it);
      yield return null;
    }
    P.a1 = 0;
    P.lx = P.ly = 0;
    if (g.Free && g.b.onBody != it.b) {
      SayV("toy.car.crash");
      yield return 2;
    }
  }

  // ================= cardboard box =================
  // it is a little too small for him, and he does not admit it
  // how high he sits in it: his legs and the lower part of his body are behind the front wall, his mouth is free
  const float SITIN = 4.2f;
  IEnumerator Into(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free || !Near(it, 10)) yield break;
    yield return ClimbOn(it, 0);
    if (!On(it)) yield break;
    it.oy = SITIN + 0.75f;
    P.dangle = 1;
    P.turn = 0;
    P.a0 = P.a1 = 0.35f;
    P.f0 = P.f1 = 1;
    q.v -= 5;
    for (int i = 0; i < 3 && On(it); i++) {
      P.lean = 6 * (i % 2 == 0 ? 1 : -1);
      q.v -= 3;
      yield return 0.2f;
    }
    P.lean = 0;
  }
  public IEnumerator BoxSit(ToyItem it) {
    yield return Into(it);
    if (!On(it)) yield break;
    P.eyes = "happy";
    SayV("toy.box.fits");
    yield return 2.2f;
    double t0 = Now;
    while (On(it) && Now - t0 < 7) {
      float e = (float)(Now - t0);
      P.q = -0.03f + 0.03f * Sin2(e * 2);
      P.eyes = e > 2 ? "closed" : "happy";
      if (e > 4 && e < 4.05f && bub == null) SayV("toy.box.stay", 2);
      yield return null;
    }
    if (!On(it)) yield break;
    P.eyes = null;
    yield return OutOf(it);
  }
  IEnumerator OutOf(ToyItem it) {
    P.eyes = "strain";
    for (int i = 0; i < 2 && On(it); i++) {
      P.q = 0.14f;
      P.a0 = P.a1 = 1.8f;
      yield return 0.22f;
      P.q = -0.08f;
      yield return 0.16f;
    }
    P.q = 0;
    P.eyes = null;
    DryArms();
    if (Chance(0.4) && On(it)) {
      SayV("toy.box.stuck");
      yield return 1.6f;
    }
    yield return HopOff(it, Inward);
  }
  // a rocket, a ship, a racing car. Whatever it is, it hops
  public IEnumerator BoxShip(ToyItem it) {
    yield return Into(it);
    if (!On(it)) yield break;
    int c = rnd.Next(3);
    string key = c == 0 ? "toy.box.rocket" : c == 1 ? "toy.box.sea" : "toy.box.race";
    P.eyes = who == 1 ? "star" : null;
    SayV(key, 1);
    yield return 1.8f;
    int d = Bx.FreeSide(this, it, Inward, 200 * u);
    for (int i = 0; i < 13 && On(it); i++) {
      if (Bx.FreeWay(this, it, d) < 30 * u) {
        d = -d;
        dir = d;
        yield return 0.25f;
        if (Bx.FreeWay(this, it, d) < 30 * u) break;
      }
      dir = d;
      P.turn = 20;
      P.q = -0.12f;
      P.a0 = P.a1 = 0.2f;
      yield return 0.16f;
      if (!On(it)) yield break;
      Bx.Push(this, it, d * 230 * s, -300 * s, d * 0.4f);
      P.q = 0.1f;
      P.a0 = P.a1 = 1.9f;
      double t0 = Now;
      while (On(it) && Now - t0 < 0.75 && !(Now - t0 > 0.2 && it.b.on == 1)) {
        P.lean = it.b.Tilt * dir * 0.5f;
        yield return null;
      }
      q.v -= 4;
      P.q = 0;
      P.lean = 0;
      yield return 0.08f;
    }
    if (!On(it)) yield break;
    P.turn = 0;
    P.eyes = "big";
    yield return 0.5f;
    SayV("toy.box.there");
    yield return 2;
    P.eyes = null;
    yield return OutOf(it);
  }
  public IEnumerator BoxBoo(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free || !Near(it, 10)) yield break;
    P.eyes = "sly";
    SayV("toy.box.sneak", 2);
    yield return 1.4f;
    yield return ClimbOn(it, 0);
    if (!On(it)) yield break;
    it.oy = 0;
    P.loaf = 1;
    P.turn = 0;
    P.q = -0.2f;
    double t0 = Now;
    it.q.a = 0;
    while (On(it) && Now - t0 < 4.2) {
      float e = (float)(Now - t0);
      P.loaf = 1;
      it.oy = -4.5f + 2.5f * Math.Max(0, Sin2(e * 2.2));
      P.eyes = null;
      P.lx = Sin2(e * 3);
      yield return null;
    }
    if (!On(it)) yield break;
    P.lx = 0;
    it.oy = SITIN;
    P.loaf = 0;
    P.dangle = 1;
    P.q = 0.15f;
    q.v += 6;
    P.a0 = P.a1 = 2.4f;
    P.eyes = "big";
    SayV("toy.box.boo", 1);
    Buddy o = Next2;
    if (o != null && o.Free) {
      K.MyTurn(o);
      o.Over("boo", o.Spooked(this));
      K.MyTurn(this);
    }
    yield return 1.8f;
    P.q = 0;
    DryArms();
    P.eyes = "happy";
    yield return Gest("laugh");
    yield return OutOf(it);
  }
  // open for business
  public IEnumerator BoxShop(ToyItem it) {
    ToyItem g = Lies("duck");
    if (g == null) g = Lies("ball");
    if (g == null) g = Lies("plant");
    if (Has(it)) yield return SetDown(it, 1);
    if (g == null || !it.Free) yield break;
    yield return Fetch(g, "arms");
    if (!Has(g) || !it.Free) yield break;
    yield return Beside(it, 0.6f, null);
    if (!Has(g) || !it.Free || !Near(it, 8)) yield break;
    dir = it.b.x > X ? 1 : -1;
    yield return Move3(g, it.b.x, it.b.High - g.d.cy * g.b.k - 1, 0, 0.35f);
    if (g.by == this) Bx.Loose(g, 0, 0);
    g.b.vx = g.b.vy = g.b.w = 0;
    DryArms();
    P.turn = 14;
    P.a1 = 1.6f;
    P.eyes = "happy";
    yield return 0.5f;
    SayV("toy.shop.open", 1);
    yield return 2.4f;
    P.a1 = 0;
    LookCursor(false);
    yield return 1.6f;
    SayV("toy.shop.price");
    yield return 2.4f;
    LookCursor(false);
    P.eyes = null;
    yield return 1.5f;
    SayV("toy.shop.free");
    yield return 2.2f;
    P.lx = P.ly = 0;
  }
}
static class ToyWords {
  public static bool IsBig(this string s) { return s == "big"; }
}
