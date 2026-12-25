// Clawd the desktop pet, the toy box: how they go about it.
//   Ready, Last             which use of a thing is rested. The same scene never comes twice in a row, and not again within half an hour while the
//                           thing knows others; a thing that has nothing rested left rests itself.
//   FreeFrom, FreeWay       how far something on wheels can go to one side: wall, the other one, what lies there, the open bar, the chat box
//   Behind, GetReady        he stands behind it and in front of it is a free way: he goes round it, or carries it to a better place first
//   Drive                   a ride with a length of its own. At the edge he brakes, turns round and drives on; now and then he does not brake
//   Paws, Catch             he takes what flies to him in front of his belly, never on top of what he wears
//   Uncandle                the candle comes out before the first bite, in every play
//   OnMyHead                nine ways to get something off his head. One that has failed is not tried again, after two he takes his paws
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class ToyBox {
  // ---------- which use is rested ----------
  public const double REST = 1800;
  bool Rested(string u) {
    double t;
    return !done.TryGetValue(u, out t) || now - t >= REST;
  }
  // what they did with this thing the last time
  string Last(string toy) {
    string n = null;
    double t = -1e18, v;
    foreach (Use u in uses)
      if (u.toy == toy && done.TryGetValue(u.name, out v) && v > t) {
        t = v;
        n = u.name;
      }
    return n;
  }
  // is there something to do with it that they have not done for half an hour?
  public bool Ready(Buddy b, ToyItem it) {
    string l = Last(it.n);
    bool full = Load(it) != null, other = false, same = false;
    foreach (Use u in uses) {
      if (u.toy != it.n || full && CLIMB.Contains(u.name) || u.fit(b, it) <= 0) continue;
      if (u.name == l) same = Rested(l);
      else {
        other = true;
        if (Rested(u.name)) return true;
      }
    }
    // it knows only this one: then again after half an hour
    return !other && same;
  }
  // a new picture is painted less often the more of them there are. When the owner has just handed him the paints he may always
  double Making(string n, ToyItem it) {
    return n != "paint.pic" && n != "paint.over" && n != "paint.model" && n != "paint.dot" || it.fresh
        || now - it.handed < 600 ? 1 : gal.Rarely("paint");
  }
  // the ones to choose from: the rested ones; when there are none, everything but the last one, the longest ago counts most
  void Choose(Buddy b, ToyItem it, List<Use> l, List<double> ws) {
    string was = Last(it.n);
    bool full = Load(it) != null;
    for (int pass = 0; pass < 3 && l.Count == 0; pass++)
      foreach (Use u in uses) {
        if (u.toy != it.n || !Suits(u.name) || full && CLIMB.Contains(u.name)) continue;
        double w = u.fit(b, it) * Mood(u.name) * Making(u.name, it), t;
        if (w <= 0 || pass < 2 && u.name == was) continue;
        bool had = done.TryGetValue(u.name, out t);
        double h = had ? (now - t) / 3600 : 99;
        if (pass == 0 && h < REST / 3600) continue;
        w *= h < 0.5 ? 0.02 + h * h : h < 3 ? 0.25 : h < 20 ? 0.6 : 1;
        l.Add(u);
        ws.Add(Math.Max(0.0001, w));
      }
  }

  // ---------- the free side ----------
  // how far it can go from x to that side (measured from the middle of the thing)
  public float FreeFrom(Buddy b, ToyItem it, float x, int d) {
    Mon m = it.mon;
    float to = d > 0 ? m.work.Right : m.work.Left;
    Buddy o = K.Other(b);
    if (!it.thru && o.Out && !o.away && o.mon == m && (o.surf == "ground" || o.surf == "air"))
      to = Nearer(x, to, o.X - d * 9 * o.u, o.X, d);
    foreach (ToyItem i in items)
      if (i != it && i.Free && i.mon == m && !(i.b.on == 2 && Foot(i) == it) && i.b.Low > m.ground - 6 * m.u)
        to = Nearer(x, to, i.b.x - d * i.Half, i.b.x, d);
    if (OpenOn(m)) {
      float e = d > 0 ? bar.x : bar.x + bar.w;
      to = Nearer(x, to, e, e, d);
    }
    RectangleF r;
    if (K.BarNow(out r) && r.IntersectsWith(m.scr) && r.Bottom > m.ground - 26 * m.u) {
      float e = d > 0 ? r.Left : r.Right;
      to = Nearer(x, to, e, e, d);
    }
    return Math.Max(0, (to - x) * d);
  }
  static float Nearer(float x, float to, float edge, float mid, int d) {
    return (mid - x) * d <= 0 ? to : d > 0 ? Math.Min(to, edge) : Math.Max(to, edge);
  }
  public float FreeWay(Buddy b, ToyItem it, int d) { return Math.Max(0, FreeFrom(b, it, it.b.x, d) - it.Half); }
  // the side he likes when it has room enough, else the one with more
  public int FreeSide(Buddy b, ToyItem it, int like, float need) {
    float a = FreeWay(b, it, like);
    return a >= need || a >= FreeWay(b, it, -like) ? like : -like;
  }
  // for so long it does not bump into him and he not into it: he steps round it, or it falls down beside him
  public void Past(ToyItem it, Buddy b, double sec) {
    it.goes = b;
    it.goesTill = K.tNow + sec;
  }
  // the two of them start together, outside of his script
  Buddy askBy;
  ToyItem askFor;
  public void AskHelp(Buddy h, ToyItem it) {
    askBy = h;
    askFor = it;
  }
  public bool Passing(Buddy b, ToyItem it) { return it.goes == b && K.tNow < it.goesTill; }

  // ---------- in front of him ----------
  // over his head only when there is nothing on it
  public static string High(Buddy b) { return b.HatNow != null ? "arms" : "up"; }
  // where his paws take it: in front of his belly, on the side d
  public PointF Paws(Buddy b, ToyItem it, int d) {
    float k = b.u * Buddy.GU;
    V p = b.FromHips(d * (5.6f + Deep(it.n)) * k * 0.94f, (Math.Min(3.2f, it.d.h - 5) - it.d.cy) * k);
    return new PointF(p.x, p.y);
  }
  // can he get it in front of him in time? eta = when it is there, x = where he has to stand for it
  public bool Meets(Buddy b, ToyItem it, out float x, out float eta) {
    // flat and high it would brush his hat: he lets it go by
    if (!Meets0(b, it, out x, out eta)) return false;
    if (b.HatNow == null) return true;
    float left = eta - 5.5f * b.u / Math.Max(1, Math.Abs(it.b.vx));
    return left <= 0 || it.b.y + it.b.vy * left + 0.5f * world.grav * left * left > b.Head.y + 2.8f * b.u;
  }
  bool Meets0(Buddy b, ToyItem it, out float x, out float eta) {
    float g = world.grav, vy = it.b.vy, y = Paws(b, it, 1).Y - it.b.y;
    x = it.b.x;
    eta = 0;
    if (y < 0 && vy >= 0 || !b.OnSurf) return false;
    float q = vy * vy + 2 * g * y;
    if (q < 0) return false;
    eta = (-vy + (float)Math.Sqrt(q)) / g;
    int d = it.b.x > b.X ? 1 : -1;
    float at = Paws(b, it, d).X, flat = Math.Abs(it.b.vx) < 1 ? 99 : (at - it.b.x) / it.b.vx;
    if (flat > 0 && flat < eta) {
      eta = flat;
      float yy = it.b.y + vy * eta + 0.5f * g * eta * eta;
      if (yy > b.Head.y + 3 * b.u) {
        x = b.X;
        return true;
      }
    }
    eta = (-vy + (float)Math.Sqrt(q)) / g;
    x = it.b.x + it.b.vx * eta;
    float want = x - d * Math.Abs(at - b.X), far = Math.Abs(want - b.X);
    x = want;
    return !b.Low3 && b.surf == "ground" && far < 520 * b.s * Math.Max(0, eta - 0.05f) + 3 * b.u && want > b.mon.Min
        && want < b.mon.Max && !InZone(b, want);
  }
  // every frame while something flies at him that he wants to catch: as soon as it is where his paws are, he has it
  void Catching() {
    foreach (ToyItem it in items) {
      Buddy c = it.planBy;
      if (it.plan != "catch" || c == null || !it.Free || now - it.planAt > 1.4) continue;
      int d = it.b.x > c.X ? 1 : -1;
      PointF p = Paws(c, it, d);
      float r = Math.Max(5 * c.u, Math.Min(11 * c.u, it.Half * 0.5f + 4 * c.u)), next =
          (Math.Abs(it.b.vx) + Math.Abs(it.b.vy)) * dt;
      // not past the brim of his hat
      if (c.HatNow != null && it.b.y < p.Y - 2.4f * c.u - Math.Abs(it.b.vy) * dt) continue;
      if (Math.Abs(it.b.x - p.X) < r + Math.Abs(it.b.vx) * dt && Math.Abs(it.b.y - p.Y) < r + Math.Abs(it.b.vy) * dt
          && Can(c)) {
        K.MyTurn(c);
        Caught(c, it, d);
        K.MyTurn(null);
        return;
      }
      if (next < 0) return;
    }
  }
  void Caught(Buddy c, ToyItem it, int d) {
    if (c.HatNow != null) it.b.y = Math.Max(it.b.y, Paws(c, it, d).Y - 0.6f * c.u);
    it.plan = "caught";
    it.planAt = now;
    c.Face(d);
    c.Do("given", 1, c.Given(it, false, "toy.caught"));
    InPaw(it, c, "arms");
    c.Holds("arms");
    c.Jolt(-4, -5);
    K.Spark(it.b.x, it.b.y, 5);
    K.Log("toy caught " + it.n);
  }

  // ---------- what state it is in ----------
  public static bool Candle(ToyItem it) { return it.n == "cake" && it.q.n == 0 && it.q.d < 0.5f; }
  public static bool Plate(ToyItem it) { return it.n == "cake" && it.q.n >= 8; }
  // the words for a thing that somebody gets: they fit what it looks like now
  public string Words(ToyItem it) {
    switch (it.n) {
      case "cake":
        return it.q.n >= 8 ? "toy.cake.plate" : it.q.n == 7 ? "toy.cake.last" : it.q.n > 0 ? "toy.cake.part"
            : it.q.on && Chance(0.35) ? "toy.cake.lit" : "toy.cake";
      case "plant":
        return it.q.a > 4.4f ? "toy.plant.full" : it.q.a > 2.2f ? "toy.plant.mid" : "toy.plant";
      case "nuke":
        return it.armed && Voice.For("toy.nuke.hums") != null ? "toy.nuke.hums" : "toy.nuke";
      default:
        return "toy." + it.n;
    }
  }
  // what can be said about it in the state it is in, for the list in the tests
  public static readonly string[] STATES = { "cake lit", "cake out", "cake part", "cake last", "cake plate",
      "plant small", "plant mid", "plant full" };
  public static void SetState(ToyItem it, string s) {
    ToyLook q = it.q;
    switch (s) {
      case "cake lit":
        q.n = 0;
        q.d = 0;
        q.on = true;
        break;
      case "cake out":
        q.n = 0;
        q.d = 0;
        q.on = false;
        break;
      case "cake part":
        q.n = 3;
        q.d = 1;
        q.on = false;
        break;
      case "cake last":
        q.n = 7;
        q.d = 1;
        q.on = false;
        break;
      case "cake plate":
        q.n = 8;
        q.d = 1;
        q.on = false;
        break;
      case "plant small":
        q.a = 1;
        break;
      case "plant mid":
        q.a = 3;
        break;
      case "plant full":
        q.a = 6;
        break;
    }
  }
}

partial class Buddy {
  // what he does with the other one or shows him, he does beside him (PetBrain.SideBySide). Far away and free: the other one comes over first
  public Buddy Next2 {
    get {
      Buddy o = K.Other(this);
      return K.SideBySide(this, o) ? o : null;
    }
  }
  public IEnumerator CallHim() {
    Buddy o = K.Other(this);
    if (K.SideBySide(this, o) || !PetBrain.SameFloor(this, o) || !o.Free || o.Asleep || K.HandOn(o) || K.duo != null
        || surf != "ground")
      yield break;
    float x = K.ByHim(this);
    if (float.IsNaN(x) || Bx.InZone(o, x) || Bx.Between(o, x, false)) yield break;
    int d = dir;
    dir = o.X > X ? 1 : -1;
    P.turn = 36;
    P.eyes = "happy";
    K.MyTurn(o);
    o.Do("toycome", 1, o.ComeTo(this, x));
    K.MyTurn(this);
    double t0 = Now;
    while (o.Is("toycome") && Now - t0 < 14) {
      P.a1 = Now - t0 < 2 ? 2.1f + 0.4f * Sin2(Now * 12) : 0;
      yield return null;
    }
    P.a1 = 0;
    P.eyes = null;
    dir = d;
    yield return 0.2f;
  }
  IEnumerator ComeTo(Buddy h, float x) {
    yield return StandUp();
    yield return Go(x, Math.Abs(x - X) > 420 * s ? "trot" : "walk");
    dir = h.X > X ? 1 : -1;
    P.turn = 38;
    yield return 0.2f;
    stayAt = null;
    stayUntil = Math.Max(stayUntil, Now + Rnd(60, 180));
  }
  // round to that side of it, without bumping into it
  public IEnumerator Round(ToyItem it, int sd) {
    float to = it.b.x + sd * (it.Half + 8.6f * u);
    if (!it.Free || to < mon.Min || to > mon.Max || Bx.InZone(this, to)) yield break;
    if (Math.Abs(to - X) > 2 * u) {
      double t0 = Now;
      Walkish();
      SetGait("walk");
      goalX = to;
      while (!float.IsNaN(goalX) && surf == "ground" && it.Free && Now - t0 < 8) {
        Bx.Past(it, this, 0.4);
        yield return null;
      }
      goalX = float.NaN;
    }
    if (surf != "ground") yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 44;
    yield return 0.15f;
  }
  // it stands on the floor, he stands behind it, and in front of it the way is free for at least "need". It looks to where it is going
  public IEnumerator GetReady(ToyItem it, float need) {
    if (!Has(it)) {
      if (!it.Free || !Near(it, 8)) yield break;
      int d = it.b.x > X ? 1 : -1;
      if (Bx.FreeWay(this, it, d) >= need) {
        if (it.face != d) {
          it.face = d;
          yield return 0.35f;
        }
        yield break;
      }
      // he looks: no room there
      P.lx = d * 0.9f;
      P.eyes = "big";
      yield return 0.45f;
      P.lx = -d * 0.9f;
      yield return 0.4f;
      P.lx = 0;
      P.eyes = null;
      if (Chance(0.6)) {
        SayV("toy.noroom");
        yield return 1.2f;
      }
      if (!it.Free) yield break;
      if (Bx.FreeWay(this, it, -d) >= need) {
        yield return Round(it, d);
        if (!it.Free) yield break;
        if ((it.b.x - X) * d < 0 && Near(it, 5)) {
          it.face = -d;
          yield return 0.4f;
          yield break;
        }
      }
      yield return Beside(it, 1, null);
      if (!it.Free || !Near(it, 7)) yield break;
      yield return PickUp(it, "arms");
      if (!Has(it)) yield break;
    }
    float half = it.d.w * it.b.k, best = -1e9f, at = X;
    int way = dir;
    for (float x = mon.Min; x <= mon.Max; x += 5 * u) {
      if (Bx.InZone(this, x) || Bx.Between(this, x, false)) continue;
      for (int d = -1; d < 2; d += 2) {
        float c = x + d * (half + 8 * u);
        if (!HasRoomAt(it, c, half)) continue;
        float w = Math.Max(0, Bx.FreeFrom(this, it, c, d) - half), v =
            Math.Min(w, need) * 4 - Math.Abs(x - X) - (d == dir ? 0 : 4 * u);
        if (v > best) {
          best = v;
          at = x;
          way = d;
        }
      }
    }
    if (Math.Abs(at - X) > 4 * u) {
      Hold(it, "arms");
      yield return CarryTo(at, Math.Abs(at - X) > 420 * s ? "trot" : "walk");
    }
    if (!Has(it) || surf != "ground") yield break;
    dir = way;
    P.turn = 44;
    it.face = way;
    yield return 0.2f;
    yield return SetDown(it, 0.8f);
    if (it.Free) it.face = it.b.x > X ? 1 : -1;
  }

  // ---------- a ride ----------
  // He sits in it. far = how long the way is in the end. Before the edge (or the other one, or what lies there) he
  // brakes, the car turns round, on he goes.
  // joke: one time he forgets to brake
  public IEnumerator Drive(ToyItem it, float far, bool joke) {
    Buddy o = K.Other(this);
    double hopAt = -9;
    float gone = 0, x0 = it.b.x, leg = 0;
    double t0 = Now, still = Now;
    int turns = 0;
    it.gas = 1.9f;
    P.eyes = "happy";
    while (On(it) && gone < far && Now - t0 < 42) {
      Under(it, o, ref hopAt);
      float e = (float)(Now - t0), m = Math.Abs(it.b.x - x0), free = Bx.FreeWay(this, it, it.face), fast =
          Math.Abs(it.b.vx);
      gone += m;
      leg += m;
      x0 = it.b.x;
      if (m > 0.3f) still = Now;
      dir = it.face;
      P.turn = 48;
      P.lean = 3 * Sin2(e * 8);
      P.bx = 0.2f * Sin2(e * 30);
      bool wall = joke && Wall(it.face) - it.Half < 60 * u;
      it.wound = 0.4f;
      // brakes
      if (!wall && free < 12 * u + fast * fast / (2 * 640 * s) || Now - still > 0.6) {
        bool bump = Now - still > 0.6 && Wall(it.face) - it.Half < 3 * u;
        if (turns >= 5 || gone > far - 60 * u) break;
        it.wound = 0;
        P.lean = -9;
        double t1 = Now;
        while (On(it) && Math.Abs(it.b.vx) > 12 * s && Now - t1 < 1) {
          Bx.Push(this, it, Toward(it.b.vx, 0, 760 * s * K.dtNow), it.b.vy, it.b.w);
          yield return null;
        }
        if (!On(it)) yield break;
        Bx.Push(this, it, 0, it.b.vy, 0);
        P.lean = 0;
        P.bx = 0;
        if (bump) {
          joke = false;
          P.eyes = "x";
          Jolt(-7, -6);
          K.Dust(it.b.x + it.face * it.Half, mon.ground, 4, s);
          yield return 0.7f;
          if (!On(it)) yield break;
          P.eyes = "big";
          P.lx = it.face;
          yield return 0.5f;
          SayV("toy.car.wall");
          yield return 1.3f;
          P.lx = 0;
          P.eyes = "happy";
        }
        if (!On(it)) yield break;
        if (Bx.FreeWay(this, it, -it.face) < 50 * u) break;
        it.face = -it.face;
        turns++;
        leg = 0;
        t1 = Now;
        while (On(it) && Now - t1 < 0.5) {
          float k = (float)((Now - t1) / 0.5);
          dir = k < 0.5f ? -it.face : it.face;
          P.turn = 48 * Math.Abs(1 - 2 * k);
          P.lean = 6 * Sin2(k * 6.3);
          yield return null;
        }
        still = Now;
        x0 = it.b.x;
        continue;
      }
      if (turns > 0 && leg > 60 * u && bub == null && Chance(0.004)) SayV("toy.car.brum", 1);
      yield return null;
    }
    it.gas = 1;
    P.bx = 0;
    P.lean = 0;
    if (!On(it)) yield break;
    it.wound = 0;
    double t2 = Now;
    while (On(it) && Math.Abs(it.b.vx) > 8 * s && Now - t2 < 1) {
      P.lean = -6;
      Bx.Push(this, it, Toward(it.b.vx, 0, 700 * s * K.dtNow), it.b.vy, it.b.w);
      yield return null;
    }
    P.lean = 0;
    driven = gone;
  }
  // the other one stands in the way: he hops, and it goes by under him. Who sits or sleeps only watches it go by in front of him
  void Under(ToyItem it, Buddy o, ref double hopAt) {
    if (!o.Out || o.away || o.mon != mon || o.surf != "ground" && o.surf != "air") return;
    float ahead = (o.X - it.b.x) * it.face;
    if (ahead < -it.Half - 12 * u || ahead > it.Half + 9 * u + 0.4f * Math.Abs(it.b.vx)) return;
    Bx.Past(it, o, 0.5);
    if (Now - hopAt > 1.2 && ahead > 0 && o.surf == "ground" && !o.Low3 && o.Free) {
      hopAt = Now;
      K.MyTurn(o);
      o.Hop(17);
      K.MyTurn(this);
    }
  }
  // driven: for the tests
  static float Toward(float v, float to, float by) { return v > to ? Math.Max(to, v - by) : Math.Min(to, v + by); }
  public float driven;
  // forty of his widths, more on the big monitor
  public float RideFar { get { return Math.Max(570 * u, 0.8f * mon.work.Width); } }

  // ---------- the candle ----------
  // blown out, pulled out, the end licked, put away. Only then somebody bites
  public IEnumerator Uncandle(ToyItem it) {
    if (!ToyBox.Candle(it)) yield break;
    if (it.q.on) {
      yield return Blow(it);
      if (!it.Free) yield break;
      it.q.on = false;
      K.FxAt(mon, "puff", it.b.x, it.b.High - u, 2, -20, Color.Empty);
      yield return 0.35f;
    }
    P.lean = 8;
    P.a1 = 1.25f;
    P.f1 = 3;
    P.ly = 0.3f;
    yield return 0.28f;
    if (!it.Free || !ToyBox.Candle(it)) {
      P.lean = 0;
      P.a1 = P.f1 = 0;
      yield break;
    }
    it.q.d = 1;
    Bx.dirty = true;
    Take(1, "stickcandle");
    q.v += 2;
    P.lean = 0;
    P.a1 = 1.35f;
    P.f1 = 1.7f;
    yield return 0.35f;
    P.ly = 0;
    P.eyes = "closed";
    P.a1 = 1.15f;
    P.f1 = 0.5f;
    P.mouth = "chew";
    bool said = Chance(0.5);
    yield return 0.55f;
    P.mouth = null;
    P.eyes = "happy";
    if (said) {
      SayV("toy.cake.candle");
      yield return 0.7f;
    }
    yield return Stow(1);
    P.eyes = null;
  }
  // the cake (or the plate) is turned so that the open side looks at him
  IEnumerator CakeToMe(ToyItem it) {
    int f = X > it.b.x ? 1 : -1;
    if (it.n != "cake" || it.face == f) yield break;
    bool cut = it.q.n > 0;
    it.face = f;
    if (cut) {
      P.a1 = 0.5f;
      P.f1 = 3;
      yield return 0.35f;
      P.a1 = P.f1 = 0;
    }
  }

  // ---------- off his head ----------
  // it has left his head for a moment, but it is still right above him and will come down there again
  bool Above(ToyItem it) {
    return it.Free && it.b.on == 0 && !Bx.Passing(this, it) && Math.Abs(it.b.x - X) < it.Half + 5 * u
        && it.b.y < Head.y && it.b.y > Head.y - 40 * u;
  }
  bool OnHead(ToyItem it) { return it.Free && it.b.on == 2 && it.b.onBody == Bx.PostOf(this); }
  // the side on which there is room for it: not towards a wall, the other one or something that lies there
  int HeadSide(ToyItem it) {
    int l = it.b.x >= X ? 1 : -1;
    if (Math.Abs(it.b.x - X) < 2 * u) l = Inward;
    float a = Bx.FreeFrom(this, it, X, l), c = Bx.FreeFrom(this, it, X, -l), need = 2 * it.Half + 16 * u;
    return a >= need || a >= c ? l : -l;
  }
  // the ways that fit this thing here, without those he has tried already
  string HeadWay(ToyItem it, List<string> had, int sd) {
    bool ground = surf == "ground", light = it.d.mass <= 1.35f, small = light && it.d.w <= 7.5f, heavy =
        it.d.mass > 3;
    float free = Bx.FreeFrom(this, it, X, sd);
    List<string> l = new List<string>();
    Buddy o = K.Other(this);
    if (heavy || had.Count >= 1) return "paws";
    l.Add("paws");
    if (ground && !heavy) {
      if (small && free > 40 * u) l.Add("shake");
      if (small && free > 40 * u) l.Add("shake");
      if (free > 60 * u) {
        l.Add("slip");
        l.Add("throw");
      }
      if (light && free > 80 * u) l.Add("butt");
      if (free > 130 * u) l.Add("stop");
      if (it.d.round > 0 || it.n == "duck") l.Add("roll");
      if (light && free > 90 * u && it.n != "cake" && HatNow == null) l.Add("proud");
      if (o.Out && !o.away && o.mon == mon && o.surf == "ground" && o.Free && !o.Asleep
          && Math.Abs(o.X - X) < 330 * u && K.duo == null)
        l.Add("friend");
    }
    l.RemoveAll(delegate(string n) { return had.Contains(n) || n == headLast && l.Count > 2; });
    return l.Count == 0 ? "paws" : l[rnd.Next(l.Count)];
  }
  // for the tests: which ways he took
  string headLast;
  public string forceWay;
  public readonly List<string> headDid = new List<string>();
  // something lies on his head, and he has been walking about with it
  public IEnumerator OnMyHead(ToyItem it) {
    yield return StandUp();
    P.turn = 6;
    P.ly = -1;
    P.eyes = "big";
    yield return 0.7f;
    if (!OnHead(it)) {
      P.eyes = null;
      P.ly = 0;
      yield break;
    }
    SayV("toy.onhead");
    P.eyes = null;
    P.ly = -0.8f;
    yield return 1.3f;
    List<string> had = new List<string>();
    headDid.Clear();
    for (int i = 0; i < 3 && OnHead(it); i++) {
      if (i > 0) {
        P.turn = 4;
        P.ly = -1;
        P.lid = 0.35f;
        yield return 0.5f;
        q.v -= 3;
        K.Puff(X, Head.y, dir, s);
        yield return 0.3f;
        P.lid = 0;
        if (i == 2 && Chance(0.6)) {
          SayV("toy.onhead.sigh");
          yield return 1.1f;
        }
        if (!OnHead(it)) break;
      }
      int sd = HeadSide(it);
      string w = forceWay != null && i == 0 ? forceWay : HeadWay(it, had, sd);
      had.Add(w);
      headDid.Add(w);
      headLast = w;
      K.Log("off my head " + it.n + " " + who + ": " + w);
      yield return HeadBy(it, w, sd);
      if (surf == "air") while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      P.lean = P.bx = P.ly = 0;
      P.hip = 3;
      P.q = 0;
      if (it.by == null) DryArms();
      double t0 = Now;
      while ((OnHead(it) || Above(it)) && Now - t0 < (OnHead(it) ? 0.35 : 1.2)) yield return null;
    }
    if (Has(it)) yield return PutAway(it);
    if (OnHead(it)) yield break;
    P.eyes = null;
    P.ly = 0.5f;
    P.lx = it.b.x > X ? dir : -dir;
    yield return 0.5f;
    if (headDid.Count == 0 || headDid[headDid.Count - 1] != "friend") SayV("toy.onhead2");
    yield return 1.5f;
    P.ly = P.lx = 0;
  }
  IEnumerator HeadBy(ToyItem it, string w, int sd) {
    double t0;
    switch (w) {
      // the shimmy, for small things
      case "shake":
        t0 = Now;
        P.eyes = "strain";
        while (Now - t0 < 0.55) {
          float e = (float)(Now - t0);
          P.lean = 9 * Sin2(e * 24);
          P.bx = 0.7f * Sin2(e * 24);
          yield return null;
        }
        P.bx = 0;
        P.lean = 16 * sd * dir;
        q.v += 4;
        if (OnHead(it)) {
          Bx.Past(it, this, 0.9);
          Bx.Push(this, it, sd * 230 * s, -190 * s, sd * 2.5f);
        }
        yield return 0.45f;
        break;
      // out from under it, so fast that it stays where it was and drops
      case "slip":
        P.turn = 44;
        dir = sd;
        P.lean = -8;
        P.hip = 2;
        P.eyes = "strain";
        yield return 0.4f;
        if (!OnHead(it)) break;
        {
          float x0 = X, x1 = Room(X + sd * (it.Half + 15 * u));
          Bx.Past(it, this, 1.2);
          Bx.Push(this, it, 0, 0, 0);
          t0 = Now;
          P.lean = 14;
          K.Puff(X - sd * 5 * u, Y, -sd, s);
          while (surf == "ground" && Now - t0 < 0.16) {
            X = Lerp(x0, x1, Ease((float)((Now - t0) / 0.16)));
            yield return null;
          }
          X = x1;
        }
        P.lean = 0;
        P.hip = 3;
        dir = -sd;
        P.eyes = "big";
        yield return 0.6f;
        break;
      // a jump that throws it up, and one step aside
      case "throw":
        P.turn = 8;
        P.hip = 1.5f;
        P.q = -0.14f;
        P.eyes = "strain";
        yield return 0.3f;
        t0 = Now;
        while (Above(it) && Now - t0 < 0.6) yield return null;
        if (!OnHead(it)) break;
        P.hip = 3;
        P.q = 0;
        Bx.Past(it, this, 1.6);
        Bx.Push(this, it, 0, -760 * s, sd * -1.5f);
        Hop(14);
        P.a0 = P.a1 = 1.8f;
        while (surf == "air") yield return null;
        {
          float x0 = X, x1 = Room(X + sd * (it.Half + 14 * u));
          dir = sd;
          P.turn = 44;
          t0 = Now;
          while (surf == "ground" && Now - t0 < 0.18) {
            X = Lerp(x0, x1, Ease((float)((Now - t0) / 0.18)));
            yield return null;
          }
          X = x1;
        }
        dir = -sd;
        P.eyes = "big";
        yield return Watch2(it, 0.7);
        break;
      // his head goes back, and forward
      case "butt":
        dir = sd;
        P.turn = 48;
        P.lean = -14;
        P.eyes = "strain";
        yield return 0.45f;
        if (!OnHead(it)) break;
        P.lean = 26;
        q.v += 5;
        Bx.Past(it, this, 1);
        Bx.Push(this, it, sd * 400 * s, -330 * s, sd * 5);
        yield return 0.4f;
        P.lean = 0;
        P.eyes = "happy";
        yield return Watch2(it, 0.6);
        break;
      // he runs, and he stops
      case "stop":
        {
          dir = sd;
          Walkish();
          SetGait("run");
          goalX = Room(X + sd * 74 * u);
          P.eyes = "strain";
          t0 = Now;
          while (!float.IsNaN(goalX) && surf == "ground" && (OnHead(it) || Above(it)) && Now - t0 < 2.5) {
            Bx.Tug(it, VX, 0);
            yield return null;
          }
          float v = Math.Max(240 * s, Math.Abs(VX));
          goalX = float.NaN;
          VX = 0;
          P.lean = -13;
          P.turn = 48;
          K.Puff(X + sd * 6 * u, Y, sd, s);
          if (OnHead(it) || Above(it)) {
            Bx.Past(it, this, 1);
            Bx.Push(this, it, sd * v * 1.35f, -120 * s, sd * 3);
          }
          yield return 0.5f;
          P.lean = 0;
          P.eyes = "happy";
          yield return Watch2(it, 0.5);
          break;
        }
      // he sits down and lets it roll off
      case "roll":
        P.loaf = 1;
        q.v -= 3;
        yield return 0.5f;
        dir = sd;
        P.turn = 40;
        P.lean = 17;
        yield return 0.35f;
        if (OnHead(it)) {
          Bx.Past(it, this, 1.2);
          Bx.Push(this, it, sd * 120 * s, -20 * s, sd * 5);
        }
        yield return 0.7f;
        P.loaf = 0;
        P.lean = 0;
        q.v += 3;
        yield return 0.3f;
        break;
      // it is a hat now, for a walk
      case "proud":
        {
          P.eyes = "closed";
          P.ly = 0;
          P.lean = 0;
          SayV("toy.onhead.proud");
          yield return 1.3f;
          if (!OnHead(it)) break;
          Bx.InPaw(it, this, "head");
          it.turn = -90;
          P.a0 = P.a1 = 0.6f;
          dir = sd;
          Walkish();
          SetGait("walk");
          goalX = Room(X + sd * 70 * u);
          t0 = Now;
          while (!float.IsNaN(goalX) && surf == "ground" && Has(it) && Now - t0 < 5) {
            P.eyes = "closed";
            yield return null;
          }
          goalX = float.NaN;
          if (!Has(it)) yield break;
          P.turn = 6;
          P.eyes = "happy";
          yield return 0.8f;
          yield return HeadPaws(it, sd);
          break;
        }
      case "friend":
        Bx.AskHelp(this, it);
        yield return 0.4f;
        yield break;
      default:
        yield return HeadPaws(it, sd);
        break;
    }
  }
  // both paws up, lifted off, put down on the free side. This always works
  IEnumerator HeadPaws(ToyItem it, int sd) {
    P.turn = 6;
    P.a0 = P.a1 = 2.3f;
    P.ly = -1;
    yield return 0.35f;
    if (!OnHead(it) && !Has(it)) yield break;
    bool heavy = it.d.mass > 1.35f;
    if (Has(it)) Bx.Shift(it, "up");
    else Bx.InPaw(it, this, "up");
    it.oy = 0;
    Holds("up");
    if (heavy) {
      P.eyes = "strain";
      double t0 = Now;
      while (Has(it) && Now - t0 < 0.7) {
        P.bx = 0.4f * Sin2(Now * 9);
        P.a0 = P.a1 = 2.2f + 0.1f * Sin2(Now * 30);
        yield return null;
      }
      P.bx = 0;
    } else yield return 0.3f;
    if (!Has(it)) yield break;
    dir = sd;
    P.turn = 42;
    Hold(it, "arms");
    yield return 0.35f;
    if (!Has(it)) yield break;
    if (surf != "ground") {
      Bx.Past(it, this, 1.5);
      Toss(it, sd * 190 * s, -150 * s, sd * 2);
      yield return 0.5f;
      yield break;
    }
    yield return SetDown(it, 2);
    Bx.Past(it, this, 0.5);
    P.eyes = null;
  }
}

partial class PetBrain {
  public float ByHim(Buddy h) { return PlaceBeside(h); }
  // the other one comes, reaches up and takes it down
  public void OffHead(Buddy h, ToyItem it) {
    MyTurn(h);
    DuoStart("toys", FriendHelps(h, it));
  }
  IEnumerator FriendHelps(Buddy h, ToyItem it) {
    Buddy o = Other(h);
    cb = h;
    int sd = o.X > h.X ? 1 : -1;
    h.Face(sd);
    h.P.ly = -0.6f;
    h.P.eyes = "sad";
    yield return 0.5f;
    if (!Together) yield break;
    float to = h.X + sd * (Math.Max(15 * o.u, it.Half + 8.5f * o.u));
    if (to < o.mon.Min || to > o.mon.Max) {
      sd = -sd;
      to = h.X + sd * (Math.Max(15 * o.u, it.Half + 8.5f * o.u));
    }
    cb = o;
    yield return Par(o.Go(to, Math.Abs(to - o.X) > 260 * o.s ? "run" : "trot"), Nothing(0.1));
    if (!Together) yield break;
    h.Face(sd);
    o.Face(-sd);
    o.P.ly = -0.6f;
    cb = h;
    h.SayV("toy.onhead.help");
    cb = o;
    yield return 1.1f;
    if (!it.Free || it.b.onBody != Box.PostOf(h)) yield break;
    o.P.hip = 3.5f;
    o.P.a0 = o.P.a1 = 2;
    o.P.f0 = o.P.f1 = 3;
    h.P.lean = 7;
    yield return 0.4f;
    if (!it.Free || it.b.onBody != Box.PostOf(h)) yield break;
    Box.InPaw(it, o, "arms");
    o.Holds("arms");
    Box.Past(it, h, 2);
    o.P.hip = 3;
    o.P.ly = 0;
    h.P.lean = 0;
    h.P.ly = 0;
    h.P.eyes = "happy";
    h.Jolt(0, 5);
    yield return 0.6f;
    cb = o;
    o.SayV("toy.onhead.friend");
    yield return 1.5f;
    o.dir = sd;
    if (o.Has(it)) yield return Par(o.PutAway(it), Nothing(0.1));
    cb = h;
    h.SayV("toy.onhead.thanks");
    yield return 1.6f;
    foreach (Buddy b in new Buddy[] { A, B }) {
      b.P.eyes = null;
      b.P.lx = b.P.ly = b.P.lean = 0;
      b.P.a0 = b.P.a1 = b.P.f0 = b.P.f1 = 0;
    }
    cb = A;
  }
}
