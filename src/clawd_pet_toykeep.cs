// Clawd the desktop pet, the toy box: keepers. Six of the things can become THEIRS for an hour or for most of a day, when the owner hands them over:
// the duck, the blanket, the plant, the cardboard box, the guitar and the skateboard. At most one each.
//   Keep                    whose it is, since when, until when. Kept over a restart ("@keep")
//   KeepStep                twice a second: does he want to keep it, does it lie where it belongs, is it time for a look, has he had enough
//   KeepLost                the owner takes it away, gives it to the other one, or it goes into the can: a little sad for a moment, that is all
// Up on a window or on the message box it is the same (clawd_pet_toyhigh.cs), and the box is a house (clawd_pet_toyhouse.cs).
//   KeptOn, Rolls, Lends    the blanket stays on his shoulders while he does small things | he takes the board home | the other one borrows it
//   Buddy                   KeepIt, KeepHome, and the small moments (KeepLook, KeepWater, KeepNotes, KeepRound)
// Most of the time it simply is there. The words: clawd_pet_toylines5.cs.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

class Keep {
  public string toy;
  public double since, until, next, grewAt, lentAt, fetchAt, leftAt = -1e9;
  public bool back;
  public IntPtr upFor;
}

partial class ToyBox {
  static readonly HashSet<string> KEEPABLE = Set("duck blanket plant box guitar board");
  // keepAll: tests and films, he keeps whatever he can
  readonly Keep[] keeps = new Keep[3];
  double keepAt;
  public bool keepAll;
  public int keepsHeld, keepsDone;
  public Keep KeepOf(Buddy b) { return keeps[b.who]; }
  public ToyItem HisOwn(Buddy b) {
    Keep k = keeps[b.who];
    return k == null ? null : Find(k.toy);
  }
  public Buddy Keeper(ToyItem it) {
    foreach (Buddy b in Two) if (keeps[b.who] != null && keeps[b.who].toy == it.n) return b;
    return null;
  }
  // how long it stays his, in hours: Peepers likes what makes noise and moves, Squinty what is soft and quiet
  static double Hours(int who, string n) {
    switch (n) {
      case "duck":
        return who == 1 ? 4 : 5;
      case "blanket":
        return who == 1 ? 3 : 8;
      case "plant":
        return who == 1 ? 6 : 10;
      case "box":
        return who == 1 ? 3 : 7;
      case "guitar":
        return who == 1 ? 6 : 3;
      default:
        return who == 1 ? 7 : 2;
    }
  }
  static double Likes(int who, string n) { return Math.Min(0.95, 0.5 + 0.06 * Hours(who, n)); }
  double Pause(string n) { return n == "board" ? Rnd(14, 34) * 60 : Rnd(18, 46) * 60; }

  public void KeepNow(Buddy b, ToyItem it) {
    Buddy o = Keeper(it);
    if (o != null) keeps[o.who] = null;
    Keep k = new Keep();
    k.toy = it.n;
    k.since = now;
    k.until = now + 3600 * Math.Max(1, Hours(b.who, it.n) * (0.4 + 1.3 * R.NextDouble()));
    k.next = now + Pause(it.n) * 0.6;
    k.grewAt = now;
    k.fetchAt = now + 120;
    keeps[b.who] = k;
    it.more = 0;
    it.fresh = false;
    keepsHeld++;
    dirty = true;
    it.meant = 0;
    K.Log("keeps " + it.n + " " + b.who + " for " + ((k.until - now) / 3600).ToString("0.0", Inv) + " h");
    K.Tell("small", "keeps " + it.n, b.who);
  }
  // why: gone (taken away, can), given (to the other one), enough (his own idea), swap
  void KeepEnd(Buddy b, string why) {
    Keep k = keeps[b.who];
    if (k == null) return;
    keeps[b.who] = null;
    dirty = true;
    if (why == "enough") keepsDone++;
    K.Log("keeps " + k.toy + " no longer " + b.who + " (" + why + ", " +
        ((now - k.since) / 3600).ToString("0.0", Inv) + " h)");
  }
  public void KeepLost(ToyItem it, string why) {
    Buddy b = Keeper(it);
    if (b == null) return;
    KeepEnd(b, why);
    if (why == "gone" || why == "given")
      if (Can(b) && !b.Asleep && !K.HandOn(b)) {
        K.MyTurn(b);
        b.Over("keepgone", b.KeepSad(why));
        K.MyTurn(null);
      }
  }
  // it stays on his shoulders although one little act ends and the next one begins. When something bigger comes, or
  // he has to use his hands for something else, it slides down
  bool KeptOn(ToyItem it, Buddy b) {
    if (it.spot != "worn" || it.worn == "ghost") return false;
    Keep k = keeps[b.who];
    if (k == null || k.toy != it.n) return false;
    if (it.carry) return b.act != null && b.act.prio < 3;
    if (b.surf != "ground" && b.surf != "win" && !(b.surf == "air" && !b.Is("falling")) || b.away || K.Leaving
        || b.act == null)
      return false;
    return b.act.prio < 2 && (b.P.prop == null || b.P.prop == "toys");
  }

  // the place beside his seat, on the side away from the other one. NaN: there is no room, then it stays where it is
  public float KeepPlace(Buddy b, ToyItem it, out int side) {
    if (b.High) return HighPlace(b, it, out side);
    side = 1;
    Seat q = K.SeatFor(b);
    if (q == null || q.win != IntPtr.Zero || q.mon != b.mon) return float.NaN;
    float half = it.d.w * it.b.k, far = half + 9 * b.u;
    Buddy o = K.Other(b);
    Seat p = o.Out && !o.away ? K.SeatFor(o) : null;
    bool near = p != null && p.mon == q.mon && p.win == IntPtr.Zero && Math.Abs(p.x - q.x) < far + half + 9 * b.u;
    int first = near ? (p.x > q.x ? -1 : 1) : q.x > (q.mon.work.Left + q.mon.work.Right) / 2f ? -1 : 1;
    for (int j = 0; j < 12; j++)
      for (int i = 0; i < 2; i++) {
        int d = i == 0 ? first : -first;
        float x = q.x + d * (far + j * 6 * b.u);
        if (p != null && p.mon == q.mon && p.win == IntPtr.Zero && Math.Abs(p.x - x) < half + 9 * b.u
            || !b.RoomFor(it, x, half))
          continue;
        side = d;
        return x;
      }
    return float.NaN;
  }
  bool AtHome(Buddy b, ToyItem it) {
    int d;
    float x = KeepPlace(b, it, out d);
    return float.IsNaN(x) || it.mon == b.mon && Math.Abs(it.b.x - x) < it.Half + 9 * b.u;
  }

  void KeepStep() {
    if (drag != null) KeepMoved(drag);
    if (now < keepAt) return;
    keepAt = now + 0.5;
    if (drag != null || K.Leaving || K.Hidden || K.Gone) return;
    foreach (Buddy b in Two) {
      Keep k = keeps[b.who];
      ToyItem it = k == null ? null : Find(k.toy);
      if (k != null && it == null) {
        KeepEnd(b, "gone");
        k = null;
      }
      if (k != null && (!b.Out || b.away)) {
        k.back = true;
        continue;
      }
      if (it != null && it.by == b && it.spot == "worn") { it.worn = b.Low3 || b.Asleep ? "tuck" : "cape"; }
      if (!b.Free || b.bub != null || b.next != null || K.duo != null || bar.Up || K.HandOn(b)
          || now - K.lastKeyAt < 5 || !b.Stands)
        continue;
      // something that the owner has given him a moment ago: is it one for keeps?
      if (k == null || it == null || now - it.handed > 400) {
        foreach (ToyItem n in items) {
          if (!KEEPABLE.Contains(n.n) || n.handTo != b.who || n.handed == n.asked && n.meant != n.handed
              || now - n.handed > 600 || !n.Lying || !Level(b, n) || Keeper(n) != null)
            continue;
          n.asked = n.handed;
          if (n.meant != n.handed && !keepAll && !Chance(Likes(b.who, n.n))) {
            K.Log("does not keep " + n.n + " " + b.who);
            continue;
          }
          n.meant = n.handed;
          K.MyTurn(b);
          b.Do(b.High ? "toyup" : "keep", 1, b.KeepIt(n));
          K.MyTurn(null);
          return;
        }
      }
      if (k == null || it == null || it.by != null && it.by != b || it.rider != null && it.rider != b) continue;
      bool on = it.by == b;
      if (K.FullFront || !b.High && !K.Five(now)) continue;
      if (b.High && !on && FetchUp(b, k, it)) return;
      string act = b.High ? "toyup" : "keep";
      if (now > k.until && (on || it.Lying && Level(b, it))) {
        K.MyTurn(b);
        b.Do(act, 1, b.KeepEnough(it));
        K.MyTurn(null);
        return;
      }
      if (it.mon != b.mon || !on && !it.Lying || !on && !Level(b, it)) continue;
      if (k.back) {
        k.back = false;
        k.next = now + Rnd(8, 25);
        k.fetchAt = Math.Max(k.fetchAt, now + 40);
        backTo = it;
      }
      if (now > k.fetchAt && b.Low3 && now - it.thrown > 20 && now - k.leftAt > 2400
          && (it.n == "blanket" ? !on : !AtHome(b, it))) {
        k.fetchAt = now + (it.n == "blanket" ? Rnd(70, 200) : Rnd(200, 480));
        K.MyTurn(b);
        b.Do(act, 1, b.KeepHome(it, true));
        K.MyTurn(null);
        return;
      }
      if (now < k.next || !b.Low3) continue;
      k.next = now + Pause(it.n);
      K.MyTurn(b);
      string how = backTo == it ? "back" : KeepWhat(b, k, it);
      backTo = null;
      K.Log("keep moment " + it.n + " " + how + " " + b.who);
      K.Tell("small", "keep " + it.n + " " + how, b.who);
      momentsAll++;
      switch (how) {
        case "water":
          b.Do(act, 1, b.KeepWater(it, now - k.grewAt > 20 * 3600));
          if (now - k.grewAt > 20 * 3600) k.grewAt = now;
          break;
        case "house":
          b.Do("house", 1, b.House(it));
          k.next += 1200;
          break;
        case "notes":
          b.Do(act, 1, b.KeepNotes(it));
          break;
        case "round":
          b.Do("keep", 1, b.KeepRound(it));
          break;
        case "tidy":
          b.Do(act, 1, b.KeepTidy(it));
          break;
        default:
          b.Over("keeplook", b.KeepLook(it, how));
          break;
      }
      K.MyTurn(null);
      return;
    }
  }
  // something light that lies close by comes along when he goes over to the other screen
  public ToyItem TakesAlong(Buddy b, Mon m, bool hurry) {
    ToyItem it = HisOwn(b);
    if (hurry || it == null || m == b.mon || b.surf != "ground" || it.n == "box" || it.n == "board" || bar.Up
        || it.mon != b.mon)
      return null;
    if (it.by == b && it.spot == "worn") return it;
    return it.Lying && Reachable(b, it) && Load(it) == null && Math.Abs(it.b.x - b.X) < 170 * b.u ? it : null;
  }
  // keepWay: tests and films
  ToyItem backTo;
  public int momentsAll;
  public string keepWay;
  string KeepWhat(Buddy b, Keep k, ToyItem it) {
    double r = R.NextDouble();
    if (it.by == b) return "wrap";
    if (keepWay != null) return keepWay;
    switch (it.n) {
      case "plant":
        return now - k.grewAt > 20 * 3600 || r < 0.4 ? "water" : r < 0.6 ? "tidy" : "look";
      case "box":
        return r < 0.55 ? "house" : r < 0.65 ? "tidy" : "look";
      case "guitar":
        return r < 0.45 ? "notes" : r < 0.6 ? "tidy" : "look";
      case "board":
        return r < 0.65 ? "round" : r < 0.75 ? "tidy" : "look";
      case "duck":
        return r < 0.35 ? "duckword" : r < 0.5 ? "tidy" : "look";
      default:
        return "look";
    }
  }
  // the owner has put it somewhere else himself: there it stays for a while, he does not carry it back behind his back
  void KeepMoved(ToyItem it) {
    Buddy b = Keeper(it);
    if (b != null) keeps[b.who].leftAt = now;
  }
  // the other one may have it now and then. Rarely: at most once in three hours
  public bool Lends(Buddy b, ToyItem it) {
    Buddy o = Keeper(it);
    if (o == null || o == b) return true;
    Keep k = keeps[o.who];
    if (now - k.lentAt < 3 * 3600 || now - k.since < 1200) return false;
    return Chance(0.5);
  }
  public Buddy Lender(Buddy b, ToyItem it) {
    Buddy o = Keeper(it);
    return o == b ? null : o;
  }
  public void Lent(ToyItem it) {
    Buddy o = Keeper(it);
    if (o != null) {
      keeps[o.who].lentAt = now;
      keeps[o.who].fetchAt = now + Rnd(100, 260);
    }
  }
  // his board is right there, and it is a long way to his place: he does not walk
  public ToyItem Rolls(Buddy b, float x) {
    ToyItem it = HisOwn(b);
    if (it == null || it.n != "board" || !it.Lying || !Reachable(b, it) || bar.Up || Load(it) != null) return null;
    float far = Math.Abs(x - b.X), to = Math.Abs(it.b.x - b.X);
    int d = x > it.b.x ? 1 : -1;
    return far > 200 * b.u && to < 70 * b.u && Math.Abs(x - it.b.x) > 150 * b.u && FreeWay(b, it, d) > 120 * b.u ? it
        : null;
  }

  void KeepMemory(List<string> l) {
    foreach (Buddy b in Two) {
      Keep k = keeps[b.who];
      if (k != null)
        l.Add("@keep " + b.who + " " + k.toy + " " + D0(k.since) + " " + D0(k.until) + " " + D0(k.next) + " " +
            D0(k.grewAt) + " " + D0(k.lentAt));
    }
  }
  static string D0(double v) { return v.ToString("0", Inv); }
  bool KeepRemember(string[] a) {
    if (a[0] != "@keep") return false;
    int w;
    if (a.Length < 8 || !int.TryParse(a[1], out w) || w < 1 || w > 2 || !KEEPABLE.Contains(a[2])) return true;
    Keep k = new Keep();
    k.toy = a[2];
    k.since = Nd(a[3]);
    k.until = Nd(a[4]);
    k.next = Nd(a[5]);
    k.grewAt = Nd(a[6]);
    k.lentAt = Nd(a[7]);
    k.back = true;
    if (k.until - k.since > 0 && k.until - k.since < 30 * 3600 && (keeps[3 - w] == null || keeps[3 - w].toy != k.toy))
      keeps[w] = k;
    return true;
  }
}

partial class Buddy {
  public bool RoomFor(ToyItem it, float x, float half) { return HasRoomAt(it, x, half); }
  // he looks at it, holds it tight, and it is his
  public IEnumerator KeepIt(ToyItem it) {
    ToyItem old = Bx.HisOwn(this);
    yield return StandUp();
    if (!Stands) yield break;
    yield return Beside(it, 1.5f, null);
    if (!it.Free || !Near(it, 6)) yield break;
    P.turn = 40;
    EyesOn(it);
    P.eyes = "big";
    yield return 1.1f;
    if (!it.Free) yield break;
    if (old != null && old != it) {
      P.lx = P.ly = 0;
      SayV("toy.keep.swap");
      yield return 2.2f;
      if (!it.Free) yield break;
    }
    bool big = it.d.mass > 1.35f;
    if (big) {
      P.a1 = 1.4f;
      P.f1 = 3;
      P.lean = 7;
      for (int i = 0; i < 3 && it.Free; i++) {
        P.a1 = 1.7f;
        yield return 0.16f;
        P.a1 = 1.2f;
        yield return 0.16f;
      }
      P.lean = 0;
    } else {
      yield return PickUp(it, "arms");
      if (!Has(it)) yield break;
      double t0 = Now;
      P.eyes = "closed";
      while (Has(it) && Now - t0 < 1.3) {
        P.bx = 0.6f * Sin2((Now - t0) * 7);
        P.lean = 3 * Sin2((Now - t0) * 7);
        yield return null;
      }
      P.bx = P.lean = 0;
      if (!Has(it)) yield break;
    }
    P.lx = P.ly = 0;
    P.eyes = who == 1 ? "star" : "happy";
    q.v += 3;
    Bx.KeepNow(this, it);
    SayV("toy.keep." + it.n, 1);
    yield return 2.4f;
    P.eyes = null;
    DryArms();
    yield return KeepHome(it, false);
  }
  // to its place beside his. The blanket goes round his shoulders
  public IEnumerator KeepHome(ToyItem it, bool say) {
    if (it.by != this) {
      yield return StandUp();
      if (!Stands) yield break;
      yield return Beside(it, 1.5f, null);
      if (!it.Free || !Near(it, 6)) yield break;
      if (say) {
        say = false;
        EyesOn(it);
        if (Chance(0.5)) {
          SayV("toy.keep.fetch");
          yield return 1.5f;
        } else yield return 0.4f;
        P.lx = P.ly = 0;
        if (!it.Free) yield break;
      }
      yield return PickUp(it, "arms");
      if (!Has(it)) yield break;
    }
    if (it.n == "blanket") {
      yield return 0.3f;
      if (!Has(it)) yield break;
      Hold(it, "worn");
      Bx.Wear(it, "cape");
      q.v += 3;
      DryArms();
      yield return 0.8f;
      yield break;
    }
    int side;
    float x = Bx.KeepPlace(this, it, out side);
    if (float.IsNaN(x)) {
      yield return PutAway(it);
      yield break;
    }
    float half = it.d.w * it.b.k, to = x - side * (half + 8.5f * u);
    Holds("arms");
    yield return Go(to, "walk");
    if (!Has(it) || !Stands) yield break;
    dir = side;
    P.turn = 42;
    yield return 0.2f;
    yield return SetDown(it, 1.5f);
    DryArms();
    yield return 0.2f;
    if (it.Free) {
      dir = it.b.x > X ? 1 : -1;
      EyesOn(it);
      yield return 0.7f;
    }
    P.lx = P.ly = 0;
    P.eyes = null;
  }
  // over to the other screen, and it comes along
  public IEnumerator TripWith(ToyItem it, Mon m, string say) {
    yield return StandUp();
    if (!Has(it)) {
      yield return Beside(it, 1.5f, null);
      if (it.Free && Near(it, 6)) yield return PickUp(it, "arms");
    }
    if (Has(it)) {
      it.carry = true;
      K.Log("takes the " + it.n + " along " + who);
      if (it.spot != "worn") {
        P.eyes = "happy";
        if (Chance(0.5)) {
          SayV("toy.keep.fetch");
          yield return 1.4f;
        }
        P.eyes = null;
      }
    }
    yield return TripTo0(m, false, say);
    if (!Has(it)) yield break;
    it.carry = false;
    if (it.spot != "worn" && surf == "ground") {
      yield return SetDown(it, 1.5f);
      DryArms();
    }
  }
  // sitting: a look at it, sometimes a word
  public IEnumerator KeepLook(ToyItem it, string how) {
    int d0 = dir;
    float t0 = P.turn;
    if (!Has(it)) {
      dir = it.b.x > X ? 1 : -1;
      P.turn = 34;
      EyesOn(it);
    }
    yield return 0.8f;
    P.eyes = who == 1 ? "happy" : null;
    q.v += 1.5f;
    string key = how == "back" ? "toy.keep.back" : how == "wrap" ? "toy.keep.wrap" : how == "duckword"
        ? "toy.keep.duckword" : "toy.keep.look";
    if (how == "duckword" && it.Free) Bx.Squeak(it, 300);
    if (how == "back" || how == "duckword" || Chance(0.35)) {
      SayV(key);
      yield return 2.4f;
    } else yield return 1.6f;
    P.eyes = null;
    P.lx = P.ly = 0;
    yield return 0.3f;
    dir = d0;
    P.turn = t0;
  }
  // a little to the left
  public IEnumerator KeepTidy(ToyItem it) {
    if (!Bx.Level(this, it)) yield break;
    yield return StandUp();
    yield return Beside(it, 1, null);
    if (!it.Free || !Near(it, 5)) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 42;
    EyesOn(it);
    yield return 0.6f;
    for (int i = 0; i < 4 && it.Free; i++) {
      P.lean = 6;
      P.a1 = 1.1f + 0.5f * (i % 2);
      P.a0 = 1.1f - 0.4f * (i % 2);
      P.f0 = P.f1 = 3;
      if (it.n == "plant") Bx.Lean(it, i % 2 == 0 ? 0.3f : -0.3f, 0.2);
      yield return 0.22f;
    }
    P.lean = -4;
    DryArms();
    yield return 0.5f;
    P.eyes = "happy";
    if (Chance(0.5)) SayV("toy.keep.tidy");
    yield return 1.7f;
    P.lean = 0;
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // the plant: a few drops, and about once a day there is a new leaf
  public IEnumerator KeepWater(ToyItem it, bool leaf) {
    yield return StandUp();
    yield return Beside(it, 1.5f, null);
    if (!it.Free || !Near(it, 6)) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 44;
    P.prop = "can";
    P.a1 = 1.0f;
    EyesOn(it);
    yield return 0.7f;
    for (int i = 0; i < 3 && it.Free; i++) {
      P.lean = 7;
      P.a1 = 0.7f;
      K.FxAt(mon, "drop", it.b.x - dir * 2 * u, it.b.High + 2 * u, 2, 26, Ink.H("#6FC3FF"));
      yield return 0.4f;
      P.lean = 3;
      yield return 0.2f;
    }
    P.lean = 0;
    P.prop = null;
    DryArms();
    if (!it.Free) yield break;
    if (leaf && it.q.a < 5.9f) {
      yield return 0.5f;
      Bx.Grow1(it);
      P.eyes = "big";
      q.v += 3;
      yield return 1;
      P.eyes = who == 1 ? "star" : "happy";
      SayV("toy.keep.leaf", 1);
      yield return 2.4f;
    } else {
      P.eyes = "happy";
      if (Chance(0.5)) SayV("toy.keep.water");
      yield return 1.9f;
    }
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // the guitar: a few notes, and back it goes
  public IEnumerator KeepNotes(ToyItem it) {
    yield return StandUp();
    yield return Beside(it, 1.5f, null);
    if (!it.Free || !Near(it, 6)) yield break;
    yield return PickUp(it, "arms");
    if (!Has(it)) yield break;
    Hold(it, "belly");
    P.turn = 16;
    yield return 0.4f;
    double t0 = Now;
    float len = Rnd(4, 7.5);
    while (Has(it) && Now - t0 < len) {
      float e = (float)(Now - t0);
      Strum(it, e, who == 1 ? 6 : 4.2f);
      P.eyes = "closed";
      P.lean = 5 * Sin2(e * 2.1);
      yield return null;
    }
    if (!Has(it)) yield break;
    P.lean = 0;
    P.eyes = "happy";
    if (Chance(0.5)) {
      SayV("toy.keep.notes");
      yield return 2;
    } else yield return 0.6f;
    P.eyes = null;
    yield return KeepHome(it, false);
  }
  // the skateboard: once around the block
  public IEnumerator KeepRound(ToyItem it) {
    yield return StandUp();
    yield return Beside(it, 1.5f, null);
    if (!it.Free || !Near(it, 6)) yield break;
    int d = Bx.FreeSide(this, it, Inward, 300 * u);
    float far = Math.Min(Bx.FreeWay(this, it, d) - 30 * u, Rnd(140, 330) * u), home = X;
    if (far < 90 * u) {
      yield return KeepTidy(it);
      yield break;
    }
    if (Chance(0.5)) {
      SayV("toy.keep.ride");
      yield return 1.4f;
    }
    yield return RollTo(it, X + d * far);
    if (surf != "ground") yield break;
    if (On(it)) {
      P.lean = 0;
      yield return Rnd(0.6, 1.6);
      yield return RollTo(it, home);
    }
    if (On(it)) yield return HopOff(it, dir);
    if (Chance(0.4)) {
      P.eyes = "happy";
      SayV("toy.keep.home");
      yield return 1.8f;
      P.eyes = null;
    }
  }
  // on the board to there, slower and slower at the end. He is still on it afterwards, when nothing has come in between
  public IEnumerator RollTo(ToyItem it, float x) {
    if (!On(it)) {
      yield return ClimbOn(it, 0);
      if (!On(it)) yield break;
    }
    int d = x > it.b.x ? 1 : -1;
    dir = d;
    P.turn = 46;
    P.hip = 2.5f;
    double t0 = Now, k0 = Now - 9;
    float V = Math.Min(330, 120 + Math.Abs(x - it.b.x) / s * 0.5f) * s;
    while (On(it) && Now - t0 < 14) {
      float rest = (x - it.b.x) * d, way = Bx.FreeWay(this, it, d);
      if (rest < 6 * u || way < 12 * u || it.b.vx * d < -5) break;
      float want = Math.Min(V, Math.Max(26 * s, 1.5f * Math.Min(rest, way - 8 * u))), v = it.b.vx * d;
      if (v > want) Bx.Push(this, it, d * want, it.b.vy, 0);
      else if (v < want * 0.7f && Now - k0 > 0.75) {
        k0 = Now;
        tap = 2;
        P.f1 = 1.5f;
        P.lean = 6;
      } else if (Now - k0 < 0.3) Bx.Push(this, it, d * Math.Min(want, v + 900 * s * K.dtNow), it.b.vy, 0);
      if (Now - k0 > 0.3) {
        tap = 0;
        P.f1 = 0;
        P.lean = -3 + 2 * Sin2(Now * 4);
      }
      P.a0 = 1.1f + 0.3f * Sin2(Now * 5);
      P.a1 = 1.1f - 0.3f * Sin2(Now * 5);
      P.eyes = who == 1 ? "happy" : "cool";
      yield return null;
    }
    tap = 0;
    P.f1 = 0;
    P.lean = -6;
    double t1 = Now;
    while (On(it) && Now - t1 < 0.35) {
      Bx.Push(this, it, it.b.vx * 0.8f, it.b.vy, 0);
      yield return null;
    }
    if (On(it)) Bx.Push(this, it, 0, 0, 0);
    P.lean = 0;
    P.hip = 3;
    P.eyes = null;
    DryArms();
  }
  // home on his board
  public IEnumerator RollHome(ToyItem it, float x) {
    yield return Beside(it, 1.5f, null);
    if (!it.Free || !Near(it, 6)) yield break;
    K.Log("rolls home " + who);
    int d = x > it.b.x ? 1 : -1;
    yield return RollTo(it, x - d * 24 * u);
    if (On(it)) yield return HopOff(it, d);
  }
  // he has had it long enough. Up with it, a last look, and it is back in the box
  public IEnumerator KeepEnough(ToyItem it) {
    if (!Has(it)) {
      yield return StandUp();
      yield return Beside(it, 1.5f, null);
      if (!it.Free || !Near(it, 6)) yield break;
      yield return PickUp(it, "arms");
      if (!Has(it)) yield break;
    } else {
      yield return StandUp();
      if (!Has(it)) yield break;
      Bx.Wear(it, null);
      yield return 0.3f;
      if (!Has(it)) yield break;
    }
    EyesOn(it);
    P.eyes = "happy";
    SayV("toy.keep.enough");
    yield return 2.6f;
    if (!Has(it)) yield break;
    Hold(it, "up");
    P.ly = -1;
    yield return 0.5f;
    if (!Has(it)) yield break;
    K.SparkAt(mon, it.b.x, it.b.y, 8);
    Bx.KeepBack(it);
    DryArms();
    P.ly = 0;
    yield return 0.8f;
    P.eyes = null;
  }
  public IEnumerator KeepSad(string why) {
    P.eyes = "sad";
    P.ly = 0.4f;
    yield return 0.6f;
    SayV(why == "given" ? "toy.keep.given" : "toy.keep.gone");
    yield return 2.2f;
    P.ly = 0;
    P.eyes = null;
  }
  // it is the other one's. He asks first, or he is very quiet
  public IEnumerator Borrow(ToyItem it) {
    Buddy o = Bx.Lender(this, it);
    if (o != null) {
      Bx.Lent(it);
      K.Log("borrows " + it.n + " " + who);
      yield return StandUp();
      bool sleeps = o.Asleep, sees = o.Out && !o.away && o.mon == mon;
      if (sees) {
        dir = o.X > X ? 1 : -1;
        P.turn = 36;
        P.lx = dir * 0.7f;
      }
      yield return 0.5f;
      if (sleeps || !sees) {
        P.eyes = "sly";
        SayV("toy.keep.sneak");
        yield return 1.8f;
        P.eyes = null;
      } else {
        SayV("toy.keep.ask");
        yield return 2.1f;
        if (o.Free && !o.Asleep) {
          K.MyTurn(o);
          o.Over("lend", o.KeepAnswer(this));
          K.MyTurn(this);
        }
        yield return 1.9f;
      }
      P.lx = 0;
      if (!it.Free) yield break;
    }
    yield return ToyTime(it, false);
    if (o != null && Mine2(o, it) && o.Free && !o.Asleep && o.mon == mon && Chance(0.5)) {
      K.MyTurn(o);
      o.Over("lend", o.Speak("toy.keep.mine", 2.2));
      K.MyTurn(this);
      yield return 1.5f;
    }
  }
  bool Mine2(Buddy o, ToyItem it) { return Bx.Keeper(it) == o; }
  public IEnumerator KeepAnswer(Buddy o) {
    int d0 = dir;
    float t0 = P.turn;
    dir = o.X > X ? 1 : -1;
    P.turn = 32;
    P.lx = dir * 0.6f;
    yield return 0.3f;
    SayV("toy.keep.yes");
    yield return 2;
    P.lx = 0;
    dir = d0;
    P.turn = t0;
  }
}

partial class ToyBox {
  public void KeepBack(ToyItem it) {
    Buddy b = Keeper(it);
    if (b != null) KeepEnd(b, "enough");
    Back(it);
  }
}
