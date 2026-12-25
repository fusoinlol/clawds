// Clawd the desktop pet, the toy box: how the Clawds and the things get on with each other.
//   Give, Taken, Cleared      the owner hands something over, takes it away again, or empties the room
//   Coming, Struck            something flies or rolls at one of them: he sees it coming and catches it, hops, ducks, or does not look
//   Next, Begin               which use of a thing comes next. Each one rests until the others had their turn; those that need a second
//                             thing count for more when it lies about
//   PlayStep                  something new lies there: one of them goes and looks. the owner carries a thing over their heads: they want it
//   Buddy                     walking up to a thing, picking it up, putting it down, climbing on it, throwing it
// The uses themselves are in clawd_pet_toyacts.cs, the words in clawd_pet_toylines.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

partial class ToyBox {
  // ---------- which use comes next ----------
  class Use {
    public string toy, name;
    public Func<Buddy, ToyItem, double> fit;
    public Func<Buddy, ToyItem, IEnumerator> run;
    public bool two;
  }
  // done: when each use was last seen, kept over a restart
  readonly List<Use> uses = new List<Use>();
  readonly Dictionary<string, double> done = new Dictionary<string, double>();
  void U(string toy, string name, double w, Func<Buddy, ToyItem, IEnumerator> run) {
    U(toy, name, delegate(Buddy b, ToyItem i) { return w; }, run);
  }
  void U(string toy, string name, Func<Buddy, ToyItem, double> fit, Func<Buddy, ToyItem, IEnumerator> run) {
    Use u = new Use();
    u.toy = toy;
    u.name = name;
    u.fit = fit;
    u.run = run;
    uses.Add(u);
  }
  // for the two of them together: the first one has the thing
  void U2(string toy, string name, Func<Buddy, ToyItem, double> fit, Func<Buddy, ToyItem, IEnumerator> run) {
    U(toy, name, delegate(Buddy b, ToyItem i) {
      Buddy o = K.Other(b);
      return K.duo == null && o.Free && !o.Asleep && b.surf == "ground" && o.surf == "ground" && o.mon == b.mon
          ? fit(b, i) : 0;
    }, run);
    uses[uses.Count - 1].two = true;
  }
  // tests and films: this use and no other
  public string only;
  Use Next(Buddy b, ToyItem it) {
    if (wish != null) {
      string w0 = wish;
      wish = null;
      foreach (Use u in uses) if (u.toy == it.n && u.name == w0 && u.fit(b, it) > 0) return u;
    }
    List<Use> l = new List<Use>();
    List<double> ws = new List<double>();
    double sum = 0;
    if (only != null) {
      foreach (Use u in uses)
        if (u.toy == it.n && u.name == only) {
          l.Add(u);
          ws.Add(1);
        }
    } else {
      upHere = b.High;
      Choose(b, it, l, ws);
      upHere = false;
    }
    foreach (double w in ws) sum += w;
    if (l.Count == 0) return null;
    double r = R.NextDouble() * sum;
    for (int i = 0; i < l.Count; i++) {
      r -= ws[i];
      if (r <= 0) return l[i];
    }
    return l[l.Count - 1];
  }
  // he does not sit down in the cake that stands there already
  static readonly HashSet<string> CLIMB =
      Set("ball.ride ball.sit board.ride board.trick board.bed car.ride box.sit box.ship box.boo nuke.sit nuke.horse nuke.nap nuke.polish nuke.bell nuke.bench");
  // His mood has a say in it: wide awake and in high spirits he wants to ride, kick and make noise, tired or a bit
  // low he wants to sit, stroke and look. How cheeky
  // and how curious they have become over the weeks counts too. (The mood itself is kept in clawd_pet_life.cs.)
  static HashSet<string> Set(string l) { return new HashSet<string>(l.Split(' ')); }
  static readonly HashSet<string> LIVELY =
      Set("ball.head ball.wall ball.ride ball.catch board.ride board.trick guitar.rock blanket.hero kite.fly duck.catch jet.fly jet.board car.ride box.ship nuke.drum nuke.horse nuke.bell nuke.cake paint.over kite.wrap rod.dance"),
      QUIET = Set("ball.sit board.bed guitar.soft guitar.plant rod.fish rod.nothing cake.guard blanket.nap kite.nap duck.talk jet.chair plant.talk box.sit nuke.nap nuke.sit nuke.scarf nuke.tuck paint.look rod.nap plant.sing jet.fire blanket.picnic car.wash"),
      CHEEKY = Set("blanket.ghost box.boo duck.joke plant.hide cake.face duck.head scope.wrong nuke.fan"), NOSY =
      Set("scope.look scope.high magnet.hunt magnet.none magnet.board paint.pic plant.measure nuke.measure nuke.knock nuke.polish");
  double Mood(string u) {
    if (!K.LifeOn) return 1;
    double e = K.Life.energy, j = K.Life.joy;
    return LIVELY.Contains(u) ? Math.Max(0.2, Math.Min(2, 0.2 + 1.2 * e + 0.5 * j)) : QUIET.Contains(u)
        ? Math.Max(0.4, Math.Min(2.2, 2.1 - 1.3 * e - 0.4 * j)) : CHEEKY.Contains(u) ? 0.5 + 1.2 * K.Life.mischief
        : NOSY.Contains(u) ? 0.5 + 0.9 * K.Life.curious : 1;
  }
  // for the tests: how much of what he would do is lively, or quiet
  public double Share(Buddy b, bool lively) {
    double a = 0, n = 0;
    foreach (ToyDef d in ToyArt.All) {
      ToyItem it = new ToyItem(d, 0, 1);
      double x = 0, y = 0;
      foreach (Use u in uses)
        if (u.toy == d.n) {
          double w = u.fit(b, it) * Mood(u.name);
          y += w;
          if ((lively ? LIVELY : QUIET).Contains(u.name)) x += w;
        }
      if (y > 0) {
        a += x / y;
        n++;
      }
    }
    return a / Math.Max(1, n);
  }
  // for the tests: what was played
  public string last = "";
  public readonly Dictionary<string, int> seen = new Dictionary<string, int>();
  // the act itself. He has the thing in his paws, or he stands next to it
  // these begin with the thing in his paws. When it lies there he picks it up first; all the others put it down themselves, or leave it where it is
  public static readonly HashSet<string> HAND =
      new HashSet<string>(("ball.head ball.wall ball.catch guitar.rock guitar.soft guitar.plant guitar.nuke guitar.duck rod.fish rod.nothing cake.share scope.high paint.nuke " +
      "kite.blow kite.wrap rod.nap rod.dance blanket.hero blanket.nap blanket.ghost kite.fly kite.nap duck.talk duck.head duck.boat duck.catch jet.fly jet.chair jet.board magnet.hunt magnet.stuck magnet.none magnet.board").Split(' '));
  public IEnumerator Begin(Buddy b, ToyItem it) {
    if (b.High && !HighUse(it.n)) {
      it.fresh = false;
      it.lastPlay = now;
      it.lastBy = b.who;
      if (it.Free) yield return b.Nudge(it);
      yield break;
    }
    Use u = Next(b, it);
    ToyItem rig = RigFor(b, it, u == null ? null : u.name);
    if (rig != null) {
      it.lastPlay = now;
      it.fresh = it.thru = false;
      if (b.Has(it)) {
        if (it == rig) yield return b.SetDown(it, 1);
        else yield return b.PutAway(it);
      }
      pressBy = b;
      pressIt = rig;
      yield break;
    }
    if (u == null) {
      yield return b.Speak("toy.hm", 2);
      yield break;
    }
    if (it.Free && (HAND.Contains(u.name) || it.b.on == 2 && it.n != "nuke")) {
      yield return b.PickUp(it, "arms");
      if (!b.Has(it)) {
        K.Log("toy " + it.n + " not picked up");
        yield break;
      }
      yield return 0.25f;
    }
    done[u.name] = now;
    it.plays++;
    it.lastPlay = now;
    it.lastBy = b.who;
    it.moreAt = now + Rnd(240, 480);
    it.fresh = it.thru = false;
    b.toyNow = it;
    last = u.name;
    int n;
    seen.TryGetValue(u.name, out n);
    seen[u.name] = n + 1;
    K.Tell("small", "toy " + u.name, b.who);
    K.Log("toy play " + u.name + " " + b.who);
    dirty = true;
    Feel(b, 0.02);
    // the two of them start together, outside of this script (Together)
    if (u.two) {
      Duo p = new Duo();
      p.u = u;
      p.b = b;
      p.it = it;
      pend = p;
      yield break;
    }
    yield return u.run(b, it);
    b.toyNow = null;
    if (it.by == b && it.OnHim) yield return b.PutAway(it);
  }
  void Feel(Buddy b, double v) { if (K.LifeOn) K.Life.Feel(v, 0.001); }

  // ---------- the owner hands something over, or takes it away ----------
  public bool Can(Buddy b) {
    return b.Out && !b.away && b.grown && !K.Leaving && !K.Hidden && b.OnSurf && !b.scripted
        && (b.act == null || b.act.prio < 3) && !b.Is("alert") && !b.Is("ring");
  }
  bool Give(Buddy b, ToyItem it) {
    if (!Can(b)) return false;
    bool slept = b.Asleep;
    K.BoxStop();
    K.MyTurn(b);
    foreach (ToyItem o in items) if (o != it && o.rider == b) Off(o);
    if (Keeper(it) != b) KeepLost(it, "given");
    it.handTo = b.who;
    it.handed = now;
    it.more = it.n == "nuke" ? 3 : 1;
    it.fresh = false;
    K.Log("toy given " + it.n + " to " + b.who);
    b.Do("given", 1, b.Given(it, slept, null));
    InPaw(it, b, High(b));
    K.MyTurn(null);
    return true;
  }
  void Taken(Buddy b, ToyItem it) {
    if (!b.Out || b.away || b.act != null && b.act.prio >= 3 || !b.OnSurf && b.surf != "air") return;
    K.BoxStop();
    K.MyTurn(b);
    b.Do("given", 1, b.Robbed(it));
    K.MyTurn(null);
  }
  void Cleared(int n) {
    foreach (Buddy b in Two)
      if (b.Free && !b.Asleep) {
        K.MyTurn(b);
        b.Over("cleared", b.AllGone(b == K.A ? 0.8f : 1.6f));
      }
    K.MyTurn(null);
  }
  // out from under him: he drops from where he sat
  void Off(ToyItem it) {
    Buddy b = it.rider;
    it.rider = null;
    it.split = false;
    if (b != null) b.DropOff();
  }

  // ---------- something comes at him ----------
  static bool Light(ToyItem it) { return it.d.mass <= 1.3f; }
  double headAt = -9;
  void Coming() {
    K.A.WinceStep();
    K.B.WinceStep();
    Catching();
    foreach (ToyItem it in items) {
      // it has landed on his head and stays there: after a while he notices
      if (it.Free && it.b.on == 2 && it.b.onBody != null && it.b.onBody.post) {
        Buddy h = OfPost(it.b.onBody);
        it.sits += dt;
        if (it.sits > 1.7f && h != null && h.Free && !h.Asleep && !K.HandOn(h) && h.OnSurf && K.duo == null
            && now - headAt > 4) {
          it.sits = 0;
          headAt = now;
          K.MyTurn(h);
          h.Do("toy", 1, h.OnMyHead(it));
          h.reacts = h.act;
          K.MyTurn(null);
        }
      } else it.sits = 0;
      if (!it.Free || !it.b.awake || it.b.on != 0 && !(it.b.r > 0 || it.b.wheels)) continue;
      TBody b = it.b;
      float v = Math.Abs(b.vx);
      if (v < 60 && b.vy < 200) continue;
      foreach (Buddy c in Two) {
        if (Plays(c, it) || it.plan != null && it.planBy == c && now - it.planAt < 1.2 || !c.Out || c.away
            || c.mon != it.mon || !c.OnSurf || c.Asleep || c.scripted || c.act != null && c.act.prio > 1
            || it.b.pass.Contains(posts[c == K.A ? 0 : 1]))
          continue;
        TBody p = posts[c == K.A ? 0 : 1];
        float dx = p.x - b.x, gap = Math.Max(0, Math.Abs(dx) - it.Half - 7 * c.u);
        if (dx * b.vx < 0 && gap > 0) continue;
        float eta = gap <= 0 ? 0 : gap / Math.Max(1, v);
        if (eta > 0.5f) continue;
        if (gap <= 0) {
          float dy = c.Head.y - b.Low;
          if (dy < 0 || b.vy < 100) continue;
          eta = dy / b.vy;
          if (eta > 0.45f) continue;
        }
        float y = b.on != 0 ? b.y : Math.Min(it.mon.ground - b.reach, b.y + b.vy * eta +
            0.5f * world.grav * eta * eta);
        if (y + b.reach < c.Head.y || y - b.reach > c.Y) continue;
        float sp = (float)Math.Sqrt(b.vx * b.vx + b.vy * b.vy);
        bool roll = b.on == 1, busy = c.act != null && c.act.prio > 0 || c.Cutting || K.duo != null;
        it.planBy = c;
        it.planAt = now;
        double r = R.NextDouble();
        float stand, due;
        if (busy) it.plan = "none";
        else if (roll) it.plan = c.Low3 ? "none" : r < 0.5 && Light(it) && v > 110 ? "hop" : "foot";
        else if (Light(it) && sp < 1700)
          it.plan = r < (c.who == 1 ? 0.62 : 0.4) && Meets(c, it, out stand, out due) ? "catch"
              : r < (c.who == 1 ? 0.72 : 0.72) ? "duck" : "none";
        else it.plan = r < 0.5 ? "duck" : "none";
        K.Log("coming " + it.n + " at " + c.who + ": " + it.plan);
        K.MyTurn(c);
        if (it.plan == "hop") c.Over("toyhit", c.HopOver(it));
        else if (it.plan == "duck") c.Over("toyhit", c.DuckAway(it));
        else if (it.plan == "catch") c.Over("toyhit", c.Reaching(it));
        else if (it.plan == "foot") c.Over("toyhit", c.FootOut(it));
        K.MyTurn(null);
      }
    }
  }
  // it has touched him. The bounce itself is done by the weights; here is what he makes of it
  void Struck(Buddy c, ToyItem it, float v) {
    if (Plays(c, it)) {
      c.struckAt = now;
      c.Jolt(-3, it.b.y < c.Centre.y ? -6 : -1);
      if (it.n == "duck") Squeak(it, v);
      if (it.n == "guitar") Twang(it);
      return;
    }
    K.MyTurn(c);
    string plan = it.planBy == c && now - it.planAt < 1.6 ? it.plan : null;
    if (it.plan == "caught") {
      K.MyTurn(null);
      return;
    }
    float top = it.b.y < c.Centre.y ? 1 : 0;
    c.Jolt(-3 - 7 * Cl(v / 1500, 0, 1), top > 0 ? -12 : -4);
    if (it.n == "duck") Squeak(it, v);
    if (it.n == "guitar") Twang(it);
    // on his head is not in his paws
    if (plan == "catch" && it.Free && Can(c) && v < 2200) {
      if (it.b.y > c.Head.y) Caught(c, it, it.b.x > c.X ? 1 : -1);
      else it.plan = "none";
      K.MyTurn(null);
      return;
    }
    if (plan == "foot") {
      it.b.vx *= 0.15f;
      it.b.w *= 0.2f;
      it.touched = true;
      K.MyTurn(null);
      return;
    }
    if (v > 200) c.Wince(Cl(0.12f + v / 4000, 0.15f, 0.4f));
    if (v > 330) K.Spark(it.b.x + (c.X - it.b.x) * 0.4f, it.b.y, 5);
    if (c.surf == "air" || c.act != null && c.act.prio > 1 || !c.OnSurf || now - c.struckAt < 1.5) {
      K.MyTurn(null);
      return;
    }
    c.struckAt = now;
    if (c.Asleep) {
      it.thud = true;
      if (v > 1100 && c.who == 1) c.Do("startled", 2, c.Startled());
      else if (v > 230 && c.surf != "inside") Rouse(c, it);
      else Turns(c);
    } else if (v > 230 && c.act != null && c.act.prio < 1 || v > 700) {
      if (K.duo == null) c.Over("toyhit", c.Bonked(it, v));
      else K.Log("hit " + it.n + " " + c.who + ", but " + K.duo);
    } else
      K.Log("hit " + it.n + " " + c.who + " " + (int)v + ", but " +
          (c.act == null ? "no act" : c.act.name + " " + c.act.prio));
    K.MyTurn(null);
  }
  // two things meet, or one meets the floor
  void Knock(ToyItem a, ToyItem b, float v) {
    foreach (ToyItem i in new ToyItem[] { a, b }) {
      if (i == null) continue;
      if (i.n == "duck" && v > 260) Squeak(i, v);
      else if (i.n == "guitar" && v > 160) Twang(i);
      else if (i.n == "cake" && v > 700) i.q.on = false;
      else if (i.n == "nuke" && v > 200) NukeBump(i, v);
      else if (i.n == "plant" && v > 300)
        i.bend.v += (Math.Abs(i.bend.v) > 1 ? Math.Sign(i.bend.v) : Chance(0.5) ? 1 : -1) * 9 * Cl(v / 900, 0.3f, 1);
    }
  }
  // ---------- the stem of the plant ----------
  // A spring with a heavy flower on top. What hits, throws or shakes the pot makes it swing (the flower stays behind), never further than to its
  // limit, and one to two seconds later it stands still again, whatever it was. ToyLook.c is where it is just now
  void Shake(ToyItem it) {
    TBody b = it.b;
    if (b.off) return;
    float ax = b.vx - it.vx0, ay = b.vy - it.vy0 - (b.on == 0 && !b.held ? world.grav * dt : 0), side =
        Math.Sin(it.yaw / 57.29578) < 0 ? -1 : 1;
    it.bend.v -= Cl((float)(ax * Math.Cos(b.a) + ay * Math.Sin(b.a)) * side / it.mon.s, -1500, 1500) * 0.016f;
  }
  void Swing(ToyItem it) {
    Spring s = it.bend;
    bool led = now < it.leanTill;
    float hz = 2.6f - 0.15f * Cl(it.q.a, 0, 6), z = 2.5f / (6.2832f * hz), d = Math.Min(dt, 0.1f);
    int n = Math.Max(1, (int)Math.Ceiling(d * 240));
    for (int i = 0; i < n; i++) {
      s.To(led ? it.lean : 0, hz, z, d / n);
      if (s.x > 1) {
        s.x = 1;
        s.v = Math.Min(s.v, 0);
      } else if (s.x < -1) {
        s.x = -1;
        s.v = Math.Max(s.v, 0);
      }
    }
    if (!led && Math.Abs(s.x) < 0.015f && Math.Abs(s.v) < 0.2f) s.Snap(0);
    it.q.c = s.x;
  }
  // somebody makes it nod: to there (-1..1), for so many seconds
  public void Lean(ToyItem it, float to, double sec) {
    it.lean = Cl(to, -1, 1);
    it.leanTill = now + sec;
  }
  bool Used(ToyItem it) {
    foreach (Buddy b in Two) if (b.toyNow == it && (b.Is("toy") || b.Is("given") || b.Is("toyup"))) return true;
    return false;
  }
  double squeakAt;
  public void Squeak(ToyItem it, float v) {
    if (now - squeakAt < 0.18) return;
    squeakAt = now;
    it.q.a = 1;
    Notes(it, 2, "#FFD25A");
  }
  public void Twang(ToyItem it) { Twang(it, 2); }
  public void Twang(ToyItem it, int n) {
    it.q.a = 1;
    Notes(it, n, "#FFB27A");
  }
  // notes fly up from it; when he has it in his arms they go off to the side, so that they do not land on what he says
  // out from under what he says, not through it
  public void Notes(ToyItem it, int n, string col) {
    Buddy b = it.by != null ? it.by : it.rider;
    int sd = b == null ? 0 : b.Side;
    Mon m = it.mon;
    if (sd == 0) {
      int away = 0;
      float near = 1e9f;
      foreach (Buddy c in Two)
        if (c.Out && !c.away && c.mon == m && c.surf != "none") {
          float d = Math.Abs(c.X - it.b.x) - it.Half;
          if (d < 34 * m.u && d < near) {
            near = d;
            away = it.b.x < c.X ? -1 : 1;
          }
        }
      if (away == 0) K.FxAt(m, "note", it.b.x, it.b.High - 2 * m.u, n, -34, 0, Ink.H(col));
      else
        K.FxAt(m, "note", it.b.x + away * Math.Min(it.Half, 9 * m.u), it.b.High + 2 * m.u, n, -11, away * 44,
            Ink.H(col));
    } else {
      bool under = b.bub != null;
      K.FxAt(m, "note", b.X + sd * 13 * m.u, Math.Min(it.b.y, b.Centre.y + 2 * m.u) + (under ? 2 * m.u : 0), n, under
          ? -1 : -9, sd * (under ? 104 : 44), Ink.H(col));
    }
  }

  // ---------- every frame ----------
  // what goes on in a thing by itself
  // dropped on its back, on the button: its belly is heavy, it turns round its long axis until the button is on top again, and rocks a little
  void Belly(ToyItem it) {
    if (it.Free && it.b.on != 0 && Math.Abs(it.b.Tilt) > 140 && Math.Abs(it.b.w) < 3) {
      it.b.Over();
      it.face = -it.face;
      it.yaw = it.yawTo = Look(it);
      it.q.roll = it.q.roll + (Chance(0.5) ? 171 : -171);
      it.rollV = 0;
      it.touched = true;
    }
    if (it.q.roll == 0) return;
    if (!it.Free) {
      it.q.roll = 0;
      it.rollV = 0;
      return;
    }
    float a = (float)Math.IEEERemainder(it.q.roll, 360) / 57.29578f;
    it.rollV += (-90 * (float)Math.Sin(a) - 3.4f * it.rollV) * dt;
    a += it.rollV * dt;
    it.q.roll = a * 57.29578f;
    if (Math.Abs(a) < 0.012f && Math.Abs(it.rollV) < 0.1f) {
      it.q.roll = 0;
      it.rollV = 0;
    }
  }
  void Tail(ToyItem it) {
    if (it.OnHim || it.spot == "can") {
      it.q.rope = null;
      it.tail.on = false;
      return;
    }
    if (it.q.rope != null && !it.b.awake && !it.b.held && it.spot == null && !it.tail.moves) return;
    float k = it.b.k, wind = it.spot == "scene" && it.by != null
        ? Math.Sign(it.b.x - it.by.X) * world.grav * (0.45f + 0.5f * it.q.b + 0.15f * (float)Math.Sin(now * 7)) : 0;
    PointF a = it.b.Out(0, it.d.cy * k);
    it.tail.Step(a.X, a.Y, 1.36f * k, Math.Min(dt, 0.05f), world.grav * 0.55f, wind, delegate(float x) {
      float f = it.b.floor - 0.9f * k;
      foreach (TLedge l in world.Ledges)
        if (x > l.x0 && x < l.x1 && a.Y < l.y + 3 && it.b.y < l.y) f = Math.Min(f, l.y - 0.9f * k);
      return f;
    });
    float c = (float)Math.Cos(it.b.a), s = (float)Math.Sin(it.b.a), side = Math.Sin(it.yaw / 57.29578) < 0 ? -1 : 1;
    for (int i = 0; i < KiteTail.N; i++) {
      float dx = (it.tail.x[i] - a.X) / k, dy = (it.tail.y[i] - a.Y) / k;
      it.tail.to[2 * i] = side * (dx * c + dy * s);
      it.tail.to[2 * i + 1] = -dx * s + dy * c;
    }
    it.q.rope = it.tail.to;
  }
  void Live(ToyItem it) {
    float k = Math.Max(0, 1 - 4 * dt);
    switch (it.n) {
      case "duck":
        if (!it.OnHim || it.q.a < 0.9f || true) it.q.a = Math.Max(0, it.q.a - 4.5f * dt);
        break;
      case "guitar":
        it.q.a = Math.Max(0, it.q.a - 1.4f * dt);
        break;
      // the picture goes when somebody moves the set, or after some minutes
      case "paint":
        if (it.q.d > 0 && (K.tNow > it.leanTill || !it.Free || it.b.Upright == false)) {
          if (it.Free) K.FxAt(it.mon, "puff", it.b.x, it.b.High - 6 * it.mon.u, 3, -14, Color.Empty);
          it.q.d = it.q.c = 0;
        }
        break;
      // nobody has ever seen who brings the new one
      case "cake":
        if (it.q.n >= 8 && it.Free) {
          it.calm += dt;
          if (it.calm > 100) {
            it.calm = 0;
            it.q.n = 0;
            it.q.d = 0;
            it.q.on = true;
            it.q.a = 0;
            it.face = 1;
            K.SparkAt(it.mon, it.b.x, it.b.y, 9);
            K.Log("a new cake");
          }
        } else it.calm = 0;
        break;
      case "jet":
        if (it.by == null && it.q.a > 0) it.q.a = Math.Max(0, it.q.a - 1.2f * dt);
        break;
      case "magnet":
        if (it.by == null) it.q.a *= k;
        break;
      // lying down, its line is wound up
      case "rod":
        if (it.by == null) {
          it.q.a *= k;
          it.q.b = Math.Abs(it.b.Tilt) > 40 ? 1 : 0;
        }
        break;
      case "plant":
        if (it.grow > 0) {
          float d = Math.Min(it.grow, dt * 1.1f);
          it.q.a = Math.Min(6, it.q.a + d);
          it.grow -= d;
        }
        Swing(it);
        break;
      case "scope":
        if (!Used(it)) it.q.a *= k;
        break;
      case "car":
        Motor(it);
        break;
      case "box":
        {
          float want = it.rider != null ? 1 : it.b.awake && it.b.on == 0 ? 0.5f : it.Free && !it.b.Upright ? 0
              : 0.75f;
          it.q.a += (want - it.q.a) * Math.Min(1, dt * 5);
          break;
        }
      case "nuke":
        Belly(it);
        LiveNuke(it);
        break;
      // no wind any more
      case "kite":
        if (it.by == null) {
          it.q.a *= k;
          it.q.b *= k;
        }
        Tail(it);
        break;
    }
  }
  // wound up, its wheels pull it along the floor until the spring is empty
  void Motor(ToyItem it) {
    if (it.wound <= 0 || !it.Free && it.rider == null) return;
    it.wound -= dt;
    it.q.b += dt * 260;
    it.q.on = true;
    if (it.b.on == 0 || !it.b.Upright) return;
    float want = it.face * 190 * it.gas * it.mon.s, d = Cl(want - it.b.vx, -700 * dt, 700 * dt);
    it.b.vx += d;
    it.b.Wake();
    it.touched = true;
    if (it.wound <= 0) it.q.on = false;
  }
  // the owner has something in his hand, or the box is open
  public bool InUse { get { return Hands || bar.open || now - usedAt < 25; } }
  double seeAt, wantAt;
  void PlayStep() {
    if (now < seeAt) return;
    seeAt = now + 0.25;
    RestStep();
    if (drag != null) {
      HeldStep();
      return;
    }
    if (K.duo != null || K.Leaving || K.Gone) return;
    foreach (Buddy b in Two)
      if (b.Is("given") || b.Is("toy") || b.Is("toyup")) {
        playAt = now;
        return;
      }
    // something new lies there and nobody has had a look at it yet: the nearer one goes
    foreach (ToyItem it in items) {
      if (!it.fresh || !it.Lying || now - it.thrown < it.shy) continue;
      Buddy best = null, lives = UpWith(it);
      float bd = 1e9f;
      foreach (Buddy b in Two)
        if (AtEase(b) && b.mon == it.mon && (HighReach(b, it) || lives == null && (b.surf == "ground" || On(b)))
            && !K.HandOn(b) && b.bub == null) {
          float d = Math.Abs(b.X - it.b.x);
          if (d < bd) {
            bd = d;
            best = b;
          }
        }
      if (best == null && lives != null) continue;
      if (best == null) {
        if (it.lonely > 4 && now - it.thrown > it.shy + 4 && CallOver(it)) return;
        if (now - it.thrown > 12 && it.b.Low > it.mon.ground - 3 * it.mon.u) ComeDown(it);
        continue;
      }
      if (!Level(best, it)) {
        if (it.b.on > 7 && !it.high && now - it.thrown > 4 && !bar.open && !best.Low3) {
          it.high = true;
          K.MyTurn(best);
          best.Do("given", 1, best.ToyHigh(it));
          K.MyTurn(null);
          return;
        }
        continue;
      }
      it.shy = Rnd(2.5, 6);
      ToyItem foot = Foot(it), to = it;
      if (foot != it && foot.n == "nuke" && Reachable(best, foot)) {
        to = foot;
        it.fresh = false;
        wish = it.n == "cake" ? (it.q.n < 8 ? "nuke.cake" : null) : it.n == "duck" ? "nuke.duck" : it.n == "blanket"
            ? "nuke.tuck" : null;
        K.Log("toy " + it.n + " on the nuke");
      }
      K.MyTurn(best);
      best.Do("given", 1, best.ToyTime(to, true));
      K.MyTurn(null);
      return;
    }
    // and while it is still new they cannot leave it alone: soon the other one wants a go as well (the green one:
    // three times). Not while the owner is typing
    if (now - playAt > 14 && now - K.lastKeyAt > 4 && K.Five(now) && !K.FullFront)
      foreach (ToyItem it in items) {
        // it is the turn of the other one: he may finish first what he is doing
        if (it.more <= 0 || it.fresh || !it.Lying || now < it.moreAt) continue;
        if (now - Math.Max(it.handed, it.thrown) > 1800) {
          it.more = 0;
          continue;
        }
        Buddy go = null;
        foreach (Buddy b in Two)
          if (AtEase(b) && (b.surf == "ground" || On(b)) && !K.HandOn(b) && Reachable(b, it) && Ready(b, it)
              && (go == null || go.who == it.lastBy))
            go = b;
        if (go == null || go.who == it.lastBy && now < it.moreAt + 45 && K.Other(go).Out && !K.Other(go).away
            && K.Other(go).mon == go.mon)
          continue;
        it.more--;
        it.moreAt = now + Rnd(240, 480);
        K.Log("toy once more " + it.n + " " + go.who);
        K.MyTurn(go);
        go.Do("given", 1, go.ToyTime(it, false));
        K.MyTurn(null);
        return;
      }
  }
  // Everybody on this screen sits on a window or on the chat box (or sleeps): one of them comes down for it, as somebody who has seen something.
  // Not when somebody down there is only busy
  // the box stands on the main screen, and they may both be on the other one: the owner has put something new down
  // where nobody is. The nearer one comes over for it, soon
  bool CallOver(ToyItem it) {
    if (it.went > 0 || drag != null) return false;
    Buddy go = null;
    float bd = 1e9f;
    foreach (Buddy b in Two) {
      if (!b.Out || b.away || b.mon == it.mon || !AtEase(b) || b.surf != "ground" && b.surf != "win"
          || b.next != null || b.bub != null || K.HandOn(b))
        continue;
      float d = Math.Abs(b.X - it.b.x);
      if (d < bd) {
        bd = d;
        go = b;
      }
    }
    // shy: when something stops him on the way, he tries again a little later
    if (go == null) return false;
    it.shy = (float)(now - it.thrown) + Rnd(20, 40);
    K.MyTurn(go);
    go.Do("given", 1, go.ToyTrip(it));
    K.MyTurn(null);
    return true;
  }
  void ComeDown(ToyItem it) {
    Buddy go = null;
    foreach (Buddy b in Two) {
      if (!b.Out || b.away || b.mon != it.mon || b.Asleep) continue;
      if (b.surf != "win") return;
      if (AtEase(b) && (go == null || Math.Abs(b.X - it.b.x) < Math.Abs(go.X - it.b.x))) go = b;
    }
    if (go != null) ComeDown(it, go);
  }
  // not while the owner is typing, and not again and again (the other one may follow a few seconds later)
  double comeAt;
  Buddy comeBy;
  void ComeDown(ToyItem it, Buddy go) {
    if (now < comeAt + (go == comeBy ? 90 : 5) || K.duo != null || K.Leaving || drag != null || bar.open
        || now - K.lastKeyAt < 4 || !go.Spare || K.HandOn(go))
      return;
    comeAt = now;
    comeBy = go;
    K.Log("comes down for " + it.n + " " + go.who);
    K.MyTurn(go);
    go.Do("getdown", 1, go.DownFor(it));
    K.MyTurn(null);
  }
  // wish: what they do next with the green one, because the owner has just put something on it
  double playAt = -99;
  string wish;
  // the thing at the bottom of the pile it lies on (itself, when it lies on the floor)
  public ToyItem Foot(ToyItem it) {
    for (int n = 0; n < 8 && it.b.on == 2 && it.b.onBody != null; n++) {
      ToyItem u = Of(it.b.onBody);
      if (u == null || !u.Free) break;
      it = u;
    }
    return it;
  }
  // on top of something, but not higher than his paws reach (the back of the green one is 11 high)
  bool Piled(ToyItem it) {
    ToyItem f = it.n == "nuke" ? it : Foot(it);
    return f != it && f.b.Low > f.mon.ground - 3 * f.mon.u && it.b.Low > it.mon.ground - 13 * it.mon.u;
  }
  // while the box is open he goes over the bar to it, but beside it there must be room for him
  public bool Reachable(Buddy b, ToyItem it) {
    return it.mon == b.mon && (it.b.Low > it.mon.ground - 3 * it.mon.u || Piled(it))
        && (!OpenOn(it.mon) || PlaceFor(b, it) != 0);
  }
  // for the big clock (clawd_pet_calm.cs, Choose): somebody feels like playing with one of the things that lie about. From a window he gets
  // down first (Decide), but not when he has only just climbed up there
  bool Would(Buddy b) { return b.surf == "ground" || On(b) || b.surf == "win" && now - K.perchedAt > 900; }
  public Buddy Wants(List<Buddy> can) {
    goBy = null;
    goTo = Lonely();
    if (goTo != null)
      foreach (Buddy b in can) if (Would(b) && b.mon != goTo.mon && (goBy == null || Chance(0.5))) goBy = b;
    if (goBy != null) return goBy;
    foreach (Buddy m in can)
      if (WantsMark(m) && Chance(0.3)) {
        markBy = m;
        return m;
      }
    if (items.Count == 0 || !Chance(now - usedAt < 1500 ? 0.8 : 0.55)) return null;
    List<Buddy> l = new List<Buddy>();
    foreach (Buddy b in can) if (Would(b) && Pick(b) != null) l.Add(b);
    return l.Count == 0 ? null : l[R.Next(l.Count)];
  }
  // A new thing that lies on a screen where nobody is would never be found (the green one, when its time has come: clawd_pet_ripe.cs):
  // after some minutes one of them goes over (as one of the big things, at most every 40 minutes)
  // up on a window he could only look at it
  ToyItem goTo;
  Buddy goBy;
  public double goAt = -1e9;
  ToyItem Lonely() {
    if (now - goAt < 2400) return null;
    foreach (ToyItem i in items)
      if (i.Free && i.b.on != 0 && i.lonely > 200 && (i.fresh && !i.high && i.went < 2 || !i.fresh && !i.high
          && i.b.on < 3 && i.lonely > 2700 && Keeper(i) == null && now - farPlayAt > 5400))
        return i;
    return null;
  }
  double farPlayAt = -1e9;
  ToyItem Pick(Buddy b) {
    ToyItem best = null;
    double bw = 0;
    foreach (ToyItem it in items) {
      if (!it.Free || !Reachable(b, it) || !Ready(b, it) || !Lends(b, it)) continue;
      double w = R.NextDouble() * Math.Min(3, 0.2 + (now - it.lastPlay) / 3600);
      if (w > bw) {
        bw = w;
        best = it;
      }
    }
    return best;
  }
  public bool StartToy(Buddy b) {
    if (goBy == b) {
      ToyItem g = goTo;
      goBy = null;
      goTo = null;
      if (g != null && items.Contains(g) && g.Free && g.mon != b.mon && b.surf == "ground") {
        goAt = now - 2000;
        if (!g.fresh) farPlayAt = now;
        b.Do("toy", 1, b.ToyTrip(g));
        return true;
      }
    }
    if (markBy == b) {
      markBy = null;
      markAt = now;
      b.Do("toy", 1, b.MarkLook(scorchX));
      return true;
    }
    ToyItem it = Pick(b);
    if (it == null) return false;
    b.Do("toy", 1, Lender(b, it) != null ? b.Borrow(it) : b.ToyTime(it, false));
    return true;
  }

  // ---------- over a restart ----------
  List<string> Memory() {
    List<string> l = new List<string>();
    foreach (KeyValuePair<string, double> p in done)
      if (now - p.Value < 30 * 86400) l.Add("@use " + p.Key + " " + p.Value.ToString("0", Inv));
    NukeMemory(l);
    KeepMemory(l);
    ShelfMemory(l);
    return l;
  }
  bool Remember(string[] a) {
    if (a.Length == 0 || a[0].Length == 0 || a[0][0] != '@') return false;
    if (KeepRemember(a) || ShelfRemember(a)) return true;
    if (a[0] == "@use" && a.Length > 2) done[a[1]] = Nd(a[2]);
    else NukeRemember(a);
    return true;
  }
}

partial class PetBrain {
  public void MyTurn(Buddy b) { cb = b == null ? A : b; }
  public void FxAt(Mon m, string k, float x, float y, int n, float up, Color c) { FxAt(m, k, x, y, n, up, 0, c); }
  public void FxAt(Mon m, string k, float x, float y, int n, float up, float side, Color c) {
    Buddy was = cb;
    cb = B.Out && B.mon == m && !(A.Out && A.mon == m) ? B : A;
    float gap = k == "note" ? 17 : 9;
    for (int i = 0; i < n; i++) {
      PFx f = Fx(k, x + (i - (n - 1) / 2f) * gap * m.s + Rnd(-2, 2) * m.s, y - i * 3 * m.s +
          (k == "note" ? Rnd(-7, 5) * m.s : 0));
      f.own = PUFF + 1;
      f.mon = m;
      f.vy = up * m.s * Rnd(0.8, 1.2);
      f.vx = (side + Rnd(-8, 8)) * m.s;
      f.life = Rnd(1.0, 1.5);
      f.size = Rnd(0.8, 1.1);
      f.wob = true;
      f.col = c;
      f.px = m.e;
      f.z = m.s;
    }
    cb = was;
  }
  public void SparkAt(Mon m, float x, float y, int n) {
    Buddy was = cb;
    cb = A;
    for (int i = 0; i < n; i++) {
      double a = rnd.NextDouble() * 6.283, sp = Rnd(50, 130);
      PFx f = Fx("spark", x, y);
      f.own = PUFF + 2;
      f.mon = m;
      f.px = m.e;
      f.z = m.s;
      f.vx = (float)(Math.Cos(a) * sp) * m.s;
      f.vy = (float)(Math.Sin(a) * sp - 20) * m.s;
      f.g = 130 * m.s;
      f.drag = 1.5f;
      f.life = Rnd(0.45, 0.85);
      f.size = Rnd(0.6, 1.1);
    }
    cb = was;
  }
}

partial class Buddy {
  public int Side { get { return dir; } }
  public double struckAt = -99;
  ToyBox Bx { get { return K.Box; } }
  // ---------- small tools for the scripts ----------
  public IEnumerator Speak(string key, double sec) {
    SayV(key);
    double t0 = Now;
    while (Now - t0 < sec) yield return null;
  }
  public bool Has(ToyItem it) { return it.by == this; }
  // something else that lies about on this screen, free to be used
  public ToyItem Lies(string n) {
    ToyItem i = Bx.Find(n);
    return i != null && i.Free && i.b.on != 0 && Bx.Level(this, i) && !(n == "box" && i.b.on == 2) ? i : null;
  }
  void DryArms() {
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.on0 = P.on1 = P.front = false;
  }
  public void DropOff() {
    float h = Math.Max(dyS.x, 0);
    P.dy = 0;
    if (!High) dyS.Snap(0);
    P.dangle = P.sit = P.loaf = 0;
    if (surf == "ground" && h > 2.5f) {
      Y = mon.ground - h * u;
      surf = "air";
      winH = IntPtr.Zero;
      VX = VY = 0;
      fallFrom = Y;
      airSince = K.tNow;
      goalX = float.NaN;
      tumble = false;
      ball = rolling = false;
    }
  }
  // slides sideways to x while he does something else, not faster than v (his own pixels per second at size 3)
  void Glide(float x, float v) {
    float d = Cl(x, EndLo, EndHi) - X, m = v * s * K.dtNow;
    X += Cl(d, -m, m);
  }

  // walks up to a thing and stops next to it, on the side he comes from; gap = air between them in his own pixels
  public IEnumerator Beside(ToyItem it, float gap, string g) {
    for (int i = 0; i < 3; i++) {
      if (!it.Free || it.mon != mon) yield break;
      int sd = X < it.b.x ? -1 : 1;
      float to = it.b.x + sd * (it.Half + (7 + gap) * u);
      if (to < EndLo || to > EndHi || Bx.InZone(this, to)) {
        sd = -sd;
        to = it.b.x + sd * (it.Half + (7 + gap) * u);
      }
      if (Math.Abs(to - X) > 2 * u) yield return Go(to, g == null ? Math.Abs(to - X) > 420 * s ? "trot" : "walk" : g);
      if (!Stands) yield break;
      dir = it.b.x > X ? 1 : -1;
      if (Math.Abs(it.b.x - X) - it.Half < (12 + gap) * u) break;
    }
    P.turn = 44;
  }
  // 14: also what lies on the green one, but not what the bar has just lifted up
  public bool Near(ToyItem it, float gap) {
    return it.mon == mon && Stands && Math.Abs(it.b.x - X) - it.Half < (7 + gap) * u && Y - it.b.Low < 14 * u
        && (!High || it.b.Low - Y < 4 * u);
  }
  // bends down (or reaches up, when it lies on top of something), both paws on it, and up with it
  public IEnumerator PickUp(ToyItem it, string spot) {
    if (!it.Free || !Near(it, 7)) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 40;
    if (it.b.Low < Sole - 4 * u) {
      P.lean = 5;
      P.a0 = P.a1 = 1.7f;
      P.f0 = P.f1 = 3;
      P.ly = -0.6f;
    } else {
      P.hip = 1.5f;
      P.lean = 9;
      P.a0 = P.a1 = 0.2f;
      P.f0 = P.f1 = 3;
      P.ly = 0.8f;
    }
    P.lx = dir * 0.6f;
    yield return 0.32f;
    if (!it.Free || !Near(it, 8)) {
      P.hip = 3;
      P.lean = 0;
      DryArms();
      yield break;
    }
    Bx.InPaw(it, this, spot);
    if (it.d.mass > 1.35f) {
      P.eyes = "strain";
      yield return 0.3f;
    }
    P.hip = 3;
    P.lean = 0;
    P.ly = 0;
    Holds(spot);
    q.v += 2.5f;
    yield return 0.28f;
    P.eyes = null;
  }
  // how his arms are when he holds something there
  public void Holds(string spot) {
    P.f0 = P.f1 = 0;
    switch (spot) {
      case "up":
        P.a0 = P.a1 = 2.4f;
        break;
      case "arms":
        P.a0 = P.a1 = 0.55f;
        P.f0 = P.f1 = 2.2f;
        break;
      case "belly":
        P.a0 = 0.6f;
        P.a1 = 1.5f;
        P.f0 = 1.6f;
        P.f1 = 2;
        break;
      case "paw":
        P.a1 = 0.9f;
        P.f1 = 1.6f;
        P.a0 = 0;
        break;
      default:
        P.a0 = P.a1 = 0;
        break;
    }
  }
  public void Hold(ToyItem it, string spot) {
    if (it.by != this) return;
    Bx.Shift(it, spot);
    Holds(spot);
  }
  // puts it down in front of him, standing the way it stands. ahead = Clawd pixels between him and it
  public IEnumerator SetDown(ToyItem it, float ahead) {
    if (it.by != this) yield break;
    float half = it.d.w * it.b.k;
    if (!HasRoomAt(it, X + dir * (half + (7 + ahead) * u), half)) {
      if (HasRoomAt(it, X - dir * (half + (7 + ahead) * u), half)) {
        dir = -dir;
        P.turn = 40;
        yield return 0.2f;
      } else {
        float to = FreeSpot(it, half, ahead);
        if (Math.Abs(to - X) > 2 * u) yield return Go(to, "walk");
      }
      if (it.by != this || !Stands) yield break;
    }
    if (High && !HasRoomAt(it, X + dir * (half + (7 + ahead) * u), half)) {
      if (HasRoomAt(it, X - dir * (half + (7 + ahead) * u), half)) dir = -dir;
      else {
        Bx.Loose(it, dir * 60 * s, -80 * s);
        DryArms();
        yield break;
      }
    }
    float x = X + dir * (half + (7 + ahead) * u);
    if (x < RimLo + half - 1 || x > RimHi - half + 1) {
      dir = -dir;
      x = X + dir * (half + (7 + ahead) * u);
      P.turn = 40;
      yield return 0.2f;
      if (it.by != this) yield break;
    }
    P.turn = 42;
    P.hip = 1.6f;
    P.lean = 9;
    P.a0 = P.a1 = 0.2f;
    P.f0 = P.f1 = 3;
    P.ly = 0.7f;
    yield return Lay(it, x, 0.3f);
    P.hip = 3;
    P.lean = 0;
    P.ly = 0;
    DryArms();
    yield return 0.22f;
  }
  // is there room for it on the floor at x? Two things in the same place would push each other up into the air
  bool HasRoomAt(ToyItem it, float x, float half) {
    if (x < RimLo + half || x > RimHi - half || OnOther(x, half) || Bx.OpenOn(mon) && x > Bx.bar.x - half - u
        && x < Bx.bar.x + Bx.bar.w + half + u)
      return false;
    foreach (ToyItem o in Bx.items)
      if (o != it && o.Free && o.mon == mon && o.rider != this && OnMine(o) && Math.Abs(o.b.x - x) < o.Half + half +
          0.5f * u)
        return false;
    return true;
  }
  // the nearest place to stand from which he can put it down in front of him; where he is when there is none
  float FreeSpot(ToyItem it, float half, float ahead) {
    for (int i = 1; i < 40; i++)
      for (int sd = -1; sd < 2; sd += 2) {
        float to = X + sd * dir * -1 * i * 6 * u;
        if (to < EndLo || to > EndHi || Bx.InZone(this, to) || Bx.Between(this, to, false)) continue;
        int d = to > X ? 1 : -1;
        if (HasRoomAt(it, to + d * (half + (7 + ahead) * u), half)) return to;
      }
    return X;
  }
  // the thing goes from his paws to its place on the floor (x), upright, and is let go there. The long thin ones
  // cannot stand: they are set down a little askew and fall over
  IEnumerator Lay(ToyItem it, float x, float sec) {
    TBody b = it.b;
    float deg = it.n == "rod" ? dir * 12 : it.n == "guitar" ? dir * 27 : 0, wx = winR.Left, y = Sole - it.d.cy * b.k;
    if (deg != 0) {
      float a0 = b.a, y0 = b.y;
      b.a = deg / 57.29578f;
      b.y = 0;
      b.Turned();
      y = Sole - b.Low;
      b.a = a0;
      b.y = y0;
      b.Turned();
    }
    yield return Move3(it, x, y, deg, sec);
    if (it.by == this) {
      if (High) {
        x += winR.Left - wx;
        float y1 = b.y;
        b.a = deg / 57.29578f;
        b.y = 0;
        b.Turned();
        y = Sole - b.Low;
        b.y = y1;
        b.Turned();
      }
      Bx.Loose(it, 0, 0);
      b.x = x;
      b.y = y;
      b.a = deg / 57.29578f;
      b.Turned();
      b.vx = b.vy = b.w = 0;
    }
  }
  // a script moves it: from where it is to there, turned by "deg" at the end
  IEnumerator Move3(ToyItem it, float x, float y, float deg, float sec) {
    if (it.by != this) yield break;
    Bx.ToScene(it);
    float x0 = it.b.x, y0 = it.b.y, a0 = (float)Math.IEEERemainder(it.b.a, 6.2831853), a1 = deg / 57.29578f, low0 =
        High ? Math.Max(0, it.b.Low - Sole) : 0;
    double t0 = Now;
    while (it.by == this) {
      float k = Ease((float)((Now - t0) / sec));
      it.b.x = Lerp(x0, x, k);
      it.b.y = Lerp(y0, y, k);
      it.b.a = Lerp(a0, a1, k);
      it.b.Turned();
      if (High && Math.Abs(it.b.x - X) < 40 * u) {
        float over = it.b.Low - Sole - low0 * Cl(1 - 5 * k, 0, 1);
        if (over > 0 && y - it.d.cy * it.b.k < Sole) {
          it.b.y -= over;
          it.b.Turned();
        }
      }
      if (k >= 1) yield break;
      yield return null;
    }
  }
  // the act is over: he puts down what he still has, now and then he just drops it
  public IEnumerator PutAway(ToyItem it) {
    if (it.by != this) yield break;
    P.sit = P.loaf = 0;
    if (High) {
      yield return PutUp(it);
      yield break;
    }
    if (surf != "ground") {
      Bx.Loose(it, dir * 60 * s, -80 * s);
      yield break;
    }
    dir = X > (mon.work.Left + mon.work.Right) / 2f ? -1 : 1;
    yield return SetDown(it, 2);
    P.turn = 20;
    yield return 0.3f;
  }
  // throws it: away from him with this speed (screen pixels a second). Out of his paws it is in the world of weight again
  public void Toss(ToyItem it, float vx, float vy, float w) {
    if (it.by != this) return;
    Bx.Loose(it, 0, 0);
    Bx.Push(this, it, vx, vy, w);
    q.v += 3;
  }
  // so fast that it comes down there after "sec"
  public void TossTo(ToyItem it, float x, float y, float sec) {
    if (it.by != this) return;
    Bx.Loose(it, 0, 0);
    float g = Bx.world.grav;
    Bx.Push(this, it, (x - it.b.x) / sec, (y - it.b.y) / sec - 0.5f * g * sec, Rnd(-3, 3));
    q.v += 3;
  }

  // in one hop on top of it, rx = where on it (units from its middle). From then on he goes where it goes
  public IEnumerator ClimbOn(ToyItem it, float rx) {
    if (!it.Free || !Near(it, 10)) yield break;
    it.b.pass.Add(Bx.PostOf(this));
    dir = it.b.x > X ? 1 : -1;
    P.turn = 40;
    P.hip = 1.6f;
    P.q = -0.1f;
    P.a0 = P.a1 = -0.5f;
    P.ly = 0.3f;
    yield return 0.2f;
    if (!it.Free) {
      P.hip = 3;
      P.q = 0;
      DryArms();
      yield break;
    }
    float tx = it.b.x + rx * it.b.k, top = it.n == "box" ? 0 : (Sole - it.b.TopAt(tx)) / u, x0 = X, y0 = P.dy;
    if (top < 0) top = 0;
    P.hip = 3;
    P.q = 0;
    P.a0 = P.a1 = 1.9f;
    q.v += 4;
    P.over = "#loose";
    double t0 = Now;
    float T = Math.Max(0.3f + 0.012f * top, Math.Abs(tx - X) / (420 * s));
    while (true) {
      float k = (float)Math.Min(1, (Now - t0) / T);
      if (!it.Free || Math.Abs(it.b.x + rx * it.b.k - tx) > 5 * u) {
        P.over = null;
        DropOff();
        yield break;
      }
      X = Lerp(x0, it.b.x + rx * it.b.k, k);
      P.dy = Lerp(y0, top, k) + (9 + 0.3f * top) * 4 * k * (1 - k);
      if (k >= 1) break;
      yield return null;
    }
    P.over = null;
    Bx.Ride(it, this, rx);
    q.v -= 6;
    hip.v -= 30;
    DryArms();
    if (it.n == "box") it.split = true;
    K.MyTurn(this);
    yield return 0.12f;
  }
  public bool On(ToyItem it) { return it.rider == this; }
  // down again, to the side "sd"
  public IEnumerator HopOff(ToyItem it, int sd) {
    if (it.rider != this) yield break;
    P.sit = P.dangle = P.loaf = 0;
    P.hip = 1.7f;
    P.q = -0.08f;
    yield return 0.16f;
    if (it.rider != this) yield break;
    float half = it.Half, x1 = it.b.x + sd * (half + 9 * u);
    if (x1 < EndLo || x1 > EndHi) {
      sd = -sd;
      x1 = it.b.x + sd * (half + 9 * u);
    }
    if (High) x1 = Cl(x1, EndLo, EndHi);
    float x0 = X, y0 = dyS.x;
    it.rider = null;
    it.split = false;
    dir = sd;
    P.turn = 44;
    P.hip = 3;
    P.q = 0;
    P.a0 = P.a1 = 1.6f;
    P.over = "#loose";
    double t0 = Now;
    float T = Math.Max(0.34f, Math.Abs(x1 - x0) / (420 * s));
    while (Stands) {
      float k = (float)Math.Min(1, (Now - t0) / T);
      X = Lerp(x0, x1, k);
      P.dy = Lerp(y0, 0, k) + 6 * 4 * k * (1 - k);
      if (k >= 1) break;
      yield return null;
    }
    P.over = null;
    P.dy = 0;
    q.v -= 6;
    hip.v -= 30;
    DryArms();
    K.Dust(X, Y, 3, s);
    yield return 0.2f;
  }

  // ---------- the owner gives him something ----------
  // what he is playing with, also when it only stands in front of him: whoever takes it away takes it away from him
  public ToyItem toyNow;
  public IEnumerator Given(ToyItem it, bool slept, string line) {
    HushNow();
    toyNow = null;
    string at = line != null ? "arms" : ToyBox.High(this);
    P.loaf = P.sit = P.dangle = 0;
    P.turn = at == "up" ? 8 : 42;
    Holds(at);
    q.v -= 4;
    if (slept) {
      P.eyes = "sleepy";
      P.lid = 0.55f;
      P.lean = 3;
      yield return 1.3f;
      if (it.by != this) yield break;
      P.lid = 0.3f;
      P.eyes = "grumpy";
      SayV("toy.woken", 2);
      yield return 2.3f;
      if (it.by != this) yield break;
      P.lid = P.lean = 0;
      if (surf == "ground" && Chance(0.4)) {
        P.eyes = "sleepy";
        yield return PutAway(it);
        act.name = "nap";
        act.prio = 0;
        P.eyes = "sleep";
        yield return Slumber(Rnd(25, 60));
        yield break;
      }
    }
    P.eyes = "big";
    if (at == "up") P.ly = -1;
    else {
      P.lx = dir * 0.5f;
      P.ly = 0.5f;
    }
    yield return 0.35f;
    if (it.by != this) yield break;
    P.lx = 0;
    P.eyes = who == 1 ? "star" : "happy";
    q.v += 3;
    if (line != null && Chance(0.7)) SayV(line, 1);
    else if (!SayV(Bx.Words(it), it.d.mass > 3 ? 0 : 1)) SayV("toy.new", 1);
    if (who == 1 && it.d.mass < 1.5f && surf == "ground") {
      yield return Hops(2, 14);
      Holds(at);
      yield return 0.9f;
    } else if (it.d.mass >= 1.5f) {
      double t0 = Now;
      while (Now - t0 < 1.4 && it.by == this) {
        P.eyes = "strain";
        P.a0 = P.a1 = (at == "up" ? 2.2f : 0.6f) + 0.1f * Sin2(Now * 30);
        P.bx = 0.5f * Sin2(Now * 9);
        P.lean = 3 * Sin2(Now * 6.3);
        yield return null;
      }
      P.bx = P.lean = 0;
    } else yield return 1.5f;
    P.eyes = null;
    P.ly = 0;
    if (it.by != this) yield break;
    if (surf == "win" && !(High && ToyBox.HighUse(it.n))) {
      if (at == "up") P.a0 = P.a1 = 2;
      yield return DownWith(it);
      act.prio = 1;
      if (surf != "ground") yield break;
      Holds(at);
    }
    if (it.by != this) yield break;
    yield return Bx.Begin(this, it);
  }
  // down from the open bar (or from a window) with it, in a hurry, without a long look over the edge: he wants to play
  IEnumerator DownWith(ToyItem it) {
    int d = X - spanL < spanR - X ? -1 : 1;
    if (Atop) {
      d = Bx.WayDown(this);
      if (d == 0) {
        yield return WaitDown(30);
        yield break;
      }
    }
    yield return Go(d < 0 ? spanL : spanR, it.d.mass < 1.5f ? "run" : "trot");
    if (surf != "win") yield break;
    dir = d;
    P.turn = 48;
    P.hip = 1.6f;
    P.q = -0.12f;
    yield return 0.13f;
    if (surf != "win") yield break;
    P.hip = 3;
    P.q = 0;
    IntPtr was = winH;
    Leap(d * 120 * s, -220 * s);
    longFall = true;
    skipH = was;
    skipAt = K.tNow;
    q.v += 5;
    while (surf == "air") {
      P.tuck = VY < 100 ? 0.8f : 0;
      yield return null;
    }
    P.tuck = 0;
  }
  // and takes it away again
  public IEnumerator Robbed(ToyItem it) {
    HushNow();
    while (surf == "air") yield return null;
    P.eyes = "big";
    q.v += 3;
    yield return 0.2f;
    SayV("toy.robbed", 1);
    double t0 = Now;
    while (Now - t0 < 2.4 && Bx.drag == it) {
      dir = K.cur.X > X ? 1 : -1;
      P.turn = 24;
      P.lx = Cl((K.cur.X - X) / (80 * s), -1, 1);
      P.ly = Cl((K.cur.Y - Centre.y) / (90 * s), -1, 1);
      P.a0 = 2.1f + 0.3f * Sin2(Now * 17);
      P.a1 = 2.1f - 0.3f * Sin2(Now * 17);
      if (Math.Abs(K.cur.X - X) < 60 * s && surf == "ground" && Chance(0.05)) Hop(16);
      P.eyes = who == 1 ? "big" : "sad";
      yield return null;
    }
    DryArms();
    P.eyes = who == 2 ? "grumpy" : "sad";
    yield return 1.1f;
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // asleep, and the owner holds something near him: he turns over or mumbles once, his eyes stay shut
  public void Stir() {
    K.Log("stirs " + who);
    if (Chance(0.5) && bub == null) SayV("nap.mumble", 2);
    else {
      flail = 0.5f;
      dir = -dir;
    }
  }
  // it is over his head, in the owner's hand: he wants it
  public IEnumerator Wanting(ToyItem it) {
    bool low = Low3;
    double t0 = Now, sec = Rnd(1.8, 3.2);
    P.eyes = who == 1 ? "star" : "big";
    bool said = false;
    while (Now - t0 < sec && Bx.drag == it) {
      P.lx = Cl((K.cur.X - X) / (70 * s), -1, 1);
      P.ly = Cl((K.cur.Y - Centre.y) / (90 * s), -1, 1);
      if (!low) {
        dir = K.cur.X > X ? 1 : -1;
        P.turn = 16;
      }
      if (!Full) {
        P.a0 = 1.7f + 0.35f * Sin2(Now * 13);
        P.a1 = 1.7f - 0.35f * Sin2(Now * 13);
      }
      if (!said && Now - t0 > 0.5) {
        said = true;
        if (Chance(0.55)) SayV("toy.want");
      }
      yield return null;
    }
    P.eyes = null;
    if (!Full) DryArms();
    P.lx = P.ly = 0;
  }
  // it lies there. new = he sees it for the first time
  public IEnumerator ToyTime(ToyItem it, bool fresh) {
    toyNow = null;
    double t9 = Now;
    yield return StandUp();
    if (!Stands && !Atop) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 34;
    P.lx = dir * 0.8f;
    P.ly = 0.2f;
    if (fresh) {
      P.eyes = "big";
      yield return 0.5f;
      if (Chance(0.6)) SayV("toy.seen");
      yield return 1.0f;
      P.eyes = null;
    } else yield return 0.5f;
    P.lx = P.ly = 0;
    float gap = Math.Abs(it.b.x - X);
    yield return Beside(it, 1.5f, null);
    if (!it.Free || !Near(it, 6)) {
      K.Log("toy " + it.n + " not reached: " +
          (it.Free ? surf + " gap " + ((Math.Abs(it.b.x - X) - it.Half) / u - 7).ToString("0",
          CultureInfo.InvariantCulture) + ", he at " + (int)X + ", it at " + (int)it.b.x + ", the other at " +
          (int)K.Other(this).X + " " + K.Other(this).surf : "somebody has it") + " after " +
          (Now - t9).ToString("0.0", CultureInfo.InvariantCulture));
      yield return LookRound();
      yield break;
    }
    if (fresh && Chance(0.6)) {
      P.lean = 6;
      P.a1 = 0.6f;
      for (int i = 0; i < 2; i++) {
        P.f1 = 3;
        yield return 0.12f;
        P.f1 = 0.5f;
        yield return 0.2f;
      }
      if (it.Free && it.n == "duck") Bx.Squeak(it, 300);
      P.lean = 0;
      P.a1 = P.f1 = 0;
      yield return 0.5f;
    }
    if (!it.Free || !Near(it, 6)) yield break;
    it.fresh = false;
    yield return Bx.Begin(this, it);
  }
  // it lies on the other screen, and nobody is there: a trip of its own. He stays for a while, his place on the way home is not forgotten (Outing)
  public IEnumerator ToyTrip(ToyItem it) {
    // when something came in between: once more a few minutes later
    toyNow = null;
    Mon m = it.mon;
    K.Log("toy trip to " + it.n + " " + who);
    if (surf == "win") yield return DownFor(it);
    yield return TripTo(m, false, null);
    if (mon != m || surf != "ground") yield break;
    Bx.goAt = Now;
    it.went++;
    bool right = X > (m.Min + m.Max) / 2;
    float px = Rnd(25, 150) / m.mm;
    outUntil = stayUntil = Now + Rnd(20, 35) * 60;
    stayAt = new Seat();
    stayAt.mon = m;
    stayAt.win = IntPtr.Zero;
    stayAt.x = Cl(right ? m.work.Right - px : m.work.Left + px, m.Min, m.Max);
    if (Bx.items.Contains(it) && it.Free && Bx.Reachable(this, it)) yield return ToyTime(it, it.fresh);
  }
  // he sits up on a window and it lies down there: a look over the edge, and down he goes
  public IEnumerator DownFor(ToyItem it) {
    dir = it.b.x > X ? 1 : -1;
    P.turn = 30;
    P.lx = dir * 0.5f;
    P.ly = 1;
    P.lean = 5;
    P.eyes = "big";
    yield return 0.9f;
    P.eyes = null;
    P.lean = 0;
    P.lx = P.ly = 0;
    yield return GetDown();
  }
  // it lies up there on a window, and he is down here. He jumps for it (the other one: once, a little), and then he looks at the owner
  public IEnumerator ToyHigh(ToyItem it) {
    toyNow = null;
    yield return StandUp();
    if (surf != "ground") yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 34;
    P.lx = dir * 0.7f;
    P.ly = -1;
    P.eyes = "big";
    yield return 0.7f;
    float to = Room(it.b.x - dir * 5 * u);
    if (Math.Abs(to - X) > 12 * u) {
      P.eyes = null;
      yield return Go(to, Math.Abs(to - X) > 420 * s ? "run" : "trot");
      if (surf != "ground") yield break;
    }
    P.turn = 8;
    P.lx = Cl((it.b.x - X) / (60 * s), -1, 1);
    P.ly = -1;
    P.eyes = "big";
    yield return 0.4f;
    SayV("toy.high");
    yield return 1.5f;
    int n = who == 1 ? 3 : 1;
    for (int i = 0; i < n && it.Free; i++) {
      P.a0 = P.a1 = 2.4f;
      P.ly = -1;
      P.eyes = who == 1 ? "strain" : null;
      P.hip = 1.7f;
      P.q = -0.1f;
      yield return 0.14f;
      P.hip = 3;
      P.q = 0;
      Hop(who == 1 ? 26 + 12 * i : 7);
      while (surf == "air") yield return null;
      q.v -= 3;
      K.Dust(X, Y, 2, s);
      yield return 0.28f;
    }
    DryArms();
    P.ly = 0;
    P.lx = 0;
    if (it.Free) {
      P.eyes = who == 1 ? "sad" : null;
      double t0 = Now;
      bool said = false;
      while (Now - t0 < 3) {
        LookCursor(true);
        if (!said && Now - t0 > 0.5) {
          said = true;
          SayV("toy.high2");
        }
        yield return null;
      }
    }
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  public IEnumerator AllGone(float wait) {
    yield return wait;
    P.eyes = "big";
    if (!Low3) {
      dir = -dir;
      P.turn = 40;
      yield return 0.5f;
      dir = -dir;
    }
    P.lx = -dir;
    yield return 0.4f;
    P.lx = dir;
    if (who == 1 || Chance(0.4)) SayV("toy.cleared");
    yield return 1.6f;
    P.eyes = null;
    P.lx = 0;
  }

  // ---------- something flies or rolls at him ----------
  IEnumerator Watch2(ToyItem it, double sec) {
    double t0 = Now;
    while (Now - t0 < sec) {
      P.lx = Cl((it.b.x - X) / (60 * s), -1, 1);
      P.ly = Cl((it.b.y - Centre.y) / (90 * s), -1, 1);
      yield return null;
    }
    P.lx = P.ly = 0;
  }
  public IEnumerator HopOver(ToyItem it) {
    int from = it.b.x < X ? -1 : 1;
    dir = from;
    P.turn = 44;
    P.eyes = "big";
    P.hip = 1.7f;
    P.q = -0.08f;
    double t0 = Now;
    while (Now - t0 < 0.5 && (X - it.b.x) * it.b.vx > 0
        && (Math.Abs(it.b.x - X) - it.Half - 7 * u) / Math.Max(1, Math.Abs(it.b.vx)) > 0.16f)
      yield return null;
    P.hip = 3;
    P.q = 0;
    it.b.pass.Remove(Bx.PostOf(this));
    Hop(36);
    while (surf == "air") {
      P.a0 = P.a1 = 1.7f;
      yield return null;
    }
    P.a0 = P.a1 = 0;
    dir = -from;
    P.eyes = "happy";
    if (Chance(0.5)) SayV("toy.hop");
    yield return Watch2(it, 1.3);
    P.eyes = null;
  }
  public IEnumerator DuckAway(ToyItem it) {
    float l0 = P.loaf, s0 = P.sit;
    P.loaf = 1;
    P.sit = 0;
    P.q = -0.3f;
    q.v -= 6;
    P.eyes = "closed";
    P.a0 = P.a1 = 1.2f;
    double t0 = Now;
    while (Now - t0 < 0.75) yield return null;
    P.loaf = l0;
    P.sit = s0;
    P.q = 0;
    P.a0 = P.a1 = 0;
    q.v += 3;
    P.eyes = "big";
    yield return 0.3f;
    if (Now - struckAt > 1.2) {
      P.eyes = who == 2 ? "sly" : "happy";
      if (Chance(0.7)) SayV("toy.missed");
    }
    yield return Watch2(it, 1.2);
    P.eyes = null;
  }
  public IEnumerator Reaching(ToyItem it) {
    P.eyes = "big";
    double t0 = Now;
    while (Now - t0 < 0.9 && it.Free) {
      if (!Low3) {
        dir = it.b.x > X ? 1 : -1;
        P.turn = 40;
      }
      P.lx = Cl((it.b.x - X) / (60 * s), -1, 1);
      P.ly = Cl((it.b.y - Centre.y) / (90 * s), -1, 1);
      P.a0 = P.a1 = 0.7f;
      P.f0 = P.f1 = 3;
      float want, due;
      if (!Low3 && surf == "ground" && it.plan == "catch" && Bx.Meets(this, it, out want, out due)) Glide(want, 520);
      if (it.b.on != 0 && Math.Abs(it.b.vx) < 40) break;
      yield return null;
    }
    P.f0 = P.f1 = 0;
    P.a0 = P.a1 = 0;
    if (it.Free && Now - struckAt > 1) {
      P.eyes = "sad";
      yield return 0.8f;
    }
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  public IEnumerator FootOut(ToyItem it) {
    int d = it.b.x < X ? -1 : 1;
    if (!Low3) {
      dir = d;
      P.turn = 46;
    }
    P.f1 = 1.5f;
    P.a1 = 0.1f;
    P.lean = -4;
    yield return Watch2(it, 0.9);
    P.f1 = P.a1 = P.lean = 0;
  }
  // whatever he is doing: when something hits him he shuts his eyes for a moment
  double winceTill = -9;
  public void Wince(float sec) { winceTill = Math.Max(winceTill, K.tNow + sec); }
  public void WinceStep() { if (K.tNow < winceTill) blinkAt = K.tNow - 0.07; }
  public IEnumerator Bonked(ToyItem it, float v) {
    int d = it.b.x < X ? -1 : 1;
    bool hard = v > 900;
    P.eyes = hard ? "x" : "closed";
    P.lean = -8 * d * dir;
    if (hard && !Low3) P.dizzy = true;
    yield return 0.45f;
    P.lean = 0;
    P.eyes = "big";
    if (!Low3) {
      dir = d;
      P.turn = 44;
    }
    P.lx = d;
    P.ly = 0.5f;
    yield return 0.25f;
    SayV("toy.bonk");
    yield return 1.3f;
    P.dizzy = false;
    P.eyes = who == 2 ? "grumpy" : null;
    P.ly = 0;
    double t0 = Now;
    while (Now - t0 < 1.1) {
      LookCursor(!Low3);
      yield return null;
    }
    P.lx = 0;
    P.eyes = null;
  }
}
