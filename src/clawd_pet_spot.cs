// Clawd the desktop pet: life at his favourite spot. This is what he does most of the day: he sits
// there, his eyes follow the mouse or the other one, and now and then there is something small: he shifts, scratches himself, lies
// down like a loaf, dozes, swings his legs, walks a few steps and comes back. Lively and quiet stretches take turns.
// Nothing here has a prop or flies about. The big things are planned in clawd_pet_calm.cs; when one is his, he gets up for it.
// Also here: going to sleep and waking up in his seat, putting a hat on and taking it off, the visit to the top of a window.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // Nobody touches mouse or keyboard: the cosy one dozes off first, the curious one holds out twice as long. With music on, or while
  // Claude works, they stay up, but not for longer than twenty minutes
  public bool ToBed(Buddy b) {
    double idle = W.IdleSec();
    if (Gone) return GoneFor > AWAY10 + 100 + 240 * b.who && !visitPending && !RingingTimer;
    return asks == 0 && (idle > C.sleepAfterSec * (b.who == 1 ? 2 : 1) && !Music && working == 0 || idle > 1200)
        && !visitPending && !RingingTimer && !MidnightSoon;
  }
  public bool MusicOn { get { return musicFrom >= 0 && tNow - musicFrom > 8; } }
  // what the other one is doing is worth looking at
  public bool Showing(Buddy o) {
    return o != null && (o.act != null && o.act.prio > 0 || o.Moving || o.bub != null || o.surf == "air");
  }

  // talking to himself, and the small chats from seat to seat
  double chatAt, wordAt = -99;
  void SmallTalk(double t) {
    if (duo != null || talk != null || chat != null || leaving || visitPending || A.ComesUp || B.ComesUp) return;
    bool two = Sees(A) != null;
    double slow = (two ? 1.5 : 1) * (AtWork ? 1.5 : 1) * (FullFront ? 2.5 : 1);
    foreach (Buddy b in new Buddy[] { A, B }) {
      if (!b.Out || !(b.Is("spot") || b.Is("window")) || b.act.prio != 0) continue;
      if (b.mutterAt == 0) b.mutterAt = t + Rnd(40, 150);
      if (t < b.mutterAt) continue;
      if (t - wordAt < 22 || !b.Free || HandOn(b)) {
        b.mutterAt = t + Rnd(5, 25);
        continue;
      }
      cb = b;
      if (b.Mutter()) {
        wordAt = t;
        b.mutterAt = t + Rnd(110, 260) * slow * (b.resting ? 1.5 : 1);
        return;
      }
      b.mutterAt = t + Rnd(8, 20);
    }
    cb = A;
    if (!two || FullFront) {
      chatAt = 0;
      return;
    }
    if (chatAt == 0) chatAt = t + Rnd(200, 500);
    if (t < chatAt) return;
    if (t - wordAt < 30 || BigOn || !A.Free || !B.Free || HandOn(A) || HandOn(B)) {
      chatAt = t + Rnd(10, 30);
      return;
    }
    if (ChatMaybe()) {
      wordAt = t;
      chatAt = t + Rnd(480, 1200);
      Tell("chat", chat.name, 0);
    } else if (GoOver()) {
      wordAt = t;
      chatAt = t + Rnd(900, 1800);
    } else if (JoinUp()) chatAt = t + Rnd(60, 120);
    else chatAt = t + Rnd(20, 60);
  }
}

partial class Buddy {
  public double mutterAt;
  public bool resting;
  double modeTill, upNext, settledAt = -9999, backSaid = -9999, awaySince;
  public double wakeAt;
  readonly List<string> smalls = new List<string>();
  // Something wants him: the next big thing, the two of them together, a talk, or the owner has been away for a while
  bool Called {
    get {
      return !K.HandOn(this) && (next != null || K.pairNext != null || K.forceNext != null && K.A == this
          || K.TalkNeeds(this) || At(seat) && Low3 && !Cutting && K.ToBed(this));
    }
  }

  public IEnumerator SpotLife() {
    int miss = 0;
    standby = false;
    while (OnSurf) {
      if (K.pairNext != null && !K.HandOn(this)) {
        yield return StandBy();
        continue;
      }
      // the owner is busy with him: he stays where he is
      if (K.HandOn(this) && !(seat != null && At(seat) && Low3)) {
        LookCursor(!Low3);
        yield return 0.1f;
        continue;
      }
      // (he does not sit down with it right in the other one)
      if (Called) {
        if (next != null && (!PetBrain.KeepsSeat(next) || !At(seat)) || K.forceNext != null && K.A == this
            && !PetBrain.KeepsSeat(K.forceNext))
          yield return StandUp();
        if (next != null && PetBrain.KeepsSeat(next) && surf == "ground" && !At(seat)) {
          float x = K.Aside(this, X);
          if (Math.Abs(x - X) > 1) yield return Go(x, "walk");
        }
        yield break;
      }
      act.prio = 0;
      Seat q = K.SeatFor(this);
      if (q == null && Perch != IntPtr.Zero) {
        yield return OffTheWindow();
        continue;
      }
      if (q != null && !At(q)) {
        if (awaySince == 0) awaySince = Now;
        seat = q;
        yield return StrollTo(q);
        if (!OnSurf) yield break;
        if (!At(q)) {
          if (++miss > 3) {
            miss = 0;
            yield return Rest(Rnd(5, 9));
          } else yield return 0.3f;
        }
        continue;
      }
      miss = 0;
      if (q != null) seat = q;
      if (!Low3) {
        yield return TakeSeat();
        continue;
      }
      awaySince = 0;
      yield return Beat();
    }
  }
  // a game for two is next: he gets up and waits until the other one is ready too
  IEnumerator StandBy() {
    yield return StandUp();
    if (surf == "win") {
      yield return GetDown();
      act.prio = 0;
    }
    if (OffStage) yield return ToStage();
    Buddy o = K.Other(this);
    double t0 = Now;
    while (K.pairNext != null && Now - t0 < 26 && OnSurf) {
      standby = surf == "ground" && !Moving;
      dir = o.X > X ? 1 : -1;
      P.turn = 34;
      P.lx = dir * 0.8f;
      P.lean = 1.5f * Sin2(Now * 2.4);
      yield return null;
    }
    standby = false;
    P.lean = 0;
    P.lx = 0;
  }
  // like Go, but it stops when something wants him
  IEnumerator Amble(float x, string g) {
    // the open toy bar is in between: over it (clawd_pet_toytop.cs)
    if (!OnSurf) yield break;
    float want = x;
    if (Bx.InTheWay(this, x, true)) {
      yield return OverIt(x, g, 0, true);
      yield break;
    }
    x = Cl(x, SurfMin(), SurfMax());
    if (Math.Abs(x - X) <= 1) yield break;
    bool low = Low3;
    Walkish();
    if (low) yield return 0.22f;
    SetGait(g);
    goalX = x;
    double t0 = Now, cap = 8 + Math.Abs(x - X) / Math.Max(10, goalV) * 1.8f;
    IntPtr on = winH;
    while (!float.IsNaN(goalX) && OnSurf && winH == on && Now - t0 < cap && !Called && !K.HandOn(this)
        && !Bx.InTheWay(this, want, true))
      yield return null;
    goalX = float.NaN;
    P.hip = 3;
    P.q = 0;
    if (OnSurf && !Called && !K.HandOn(this) && Bx.Anew(this, on, want, true)) yield return Amble(want, g);
  }
  // back to his place: strolling, and when it is far he stops once or twice to look at something
  IEnumerator StrollTo(Seat q) {
    // over a game: straight to the side, no stops in the middle of the picture
    if (K.FullOn(mon)) {
      yield return Amble(q.x, Math.Abs(q.x - X) > 60 * u ? "trot" : "walk");
      yield break;
    }
    float far = Math.Abs(q.x - X), x0 = X;
    if (Low3) {
      yield return Rnd(0.1, 0.4);
      yield return StandUp();
    }
    ToyItem ride = Bx.Rolls(this, q.x);
    if (ride != null) {
      yield return RollHome(ride, q.x);
      if (!OnSurf || Called) yield break;
      far = Math.Abs(q.x - X);
      x0 = X;
    } else if (q.win == IntPtr.Zero && surf == "ground") {
      Goal by;
      string ride1 = K.RideFar(this, q.x, out by);
      if (ride1 != null) {
        yield return Ride(ride1, by, float.NaN);
        if (surf != "ground" || Called) yield break;
        far = Math.Abs(q.x - X);
        x0 = X;
      }
    }
    dir = q.x > X ? 1 : -1;
    P.turn = 48;
    yield return Rnd(0.1, 0.5);
    int stops = far > 900 * s ? rnd.Next(1, 3) : far > 260 * s && Chance(0.6) ? 1 : 0;
    for (int i = 0; i < stops; i++) {
      yield return Amble(Lerp(x0, q.x, (i + Rnd(0.45, 0.85)) / (stops + 0.6f)), far > 700 * s && Chance(0.5) ? "trot"
          : "walk");
      if (!OnSurf || Called) yield break;
      yield return LookRound();
      if (!OnSurf || Called) yield break;
    }
    yield return Amble(q.x, far > 1200 * s && Chance(0.5) ? "trot" : "walk");
    if (OnSurf && !Called && Math.Abs(q.x - X) < 2 * u) X = Cl(q.x, SurfMin(), SurfMax());
  }
  IEnumerator LookRound() {
    int c = rnd.Next(4);
    if (c == 0) {
      P.turn = 0;
      P.ly = -0.7f;
      P.lx = Rnd(-0.8, 0.8);
      yield return Rnd(0.8, 1.8);
    } else if (c == 1) {
      P.turn = 46;
      P.lean = 5;
      P.lx = dir;
      P.ly = 0.6f;
      yield return Rnd(0.7, 1.4);
    } else if (c == 2) {
      double t0 = Now;
      float d = Rnd(0.8, 1.8);
      while (Now - t0 < d) {
        LookCursor(false);
        yield return null;
      }
    } else {
      dir = -dir;
      P.turn = 40;
      yield return Rnd(0.6, 1.2);
      dir = -dir;
      yield return 0.3f;
    }
    P.lean = P.lx = P.ly = 0;
  }
  // sits down facing the room, wriggles until it is right, a small sigh
  IEnumerator TakeSeat() {
    bool edge = surf == "win", fav = seat != null && seat.fav, came = awaySince > 0 && Now - awaySince > 40;
    float mid = edge ? (winR.Left + winR.Right) / 2 : (mon.work.Left + mon.work.Right) / 2f;
    int room = mid > X ? 1 : -1;
    if (dir != room) {
      dir = room;
      P.turn = 34;
      yield return 0.35f;
    } else P.turn = 34;
    yield return Rnd(0.15, 0.5);
    if (!OnSurf) yield break;
    yield return SitDown(edge);
    P.turn = edge ? Rnd(0, 12) : Rnd(22, 36);
    yield return For(0.7, delegate(float k) { P.bx = 0.45f * Sin2(k * 19) * (1 - k); });
    P.bx = 0;
    if (OnEdge) {
      awaySince = 0;
      yield break;
    }
    bool homes = homeSay != null && Now - homeAt < 90;
    if (!came && !newSpot && !homes) yield break;
    P.q = 0.08f;
    P.eyes = "closed";
    yield return 0.5f;
    P.q = -0.07f;
    P.lean = 2;
    yield return 0.55f;
    P.q = 0;
    P.lean = 0;
    P.eyes = null;
    double gone = favBack;
    favBack = 0;
    if (homes && fav) {
      string l = homeSay;
      homeSay = null;
      newSpot = false;
      backSaid = settledAt = Now;
      if (K.sayPlace == who) K.sayPlace = 0;
      SayV(l, who == 1 ? 0 : 2);
      yield return 1.4f;
      whyGone = null;
      yield break;
    }
    if (homeSay != null && !homes) homeSay = null;
    if (newSpot && fav) {
      newSpot = false;
      settledAt = Now;
      if (K.lone || K.sayPlace == who) {
        K.sayPlace = 0;
        SayV("spot.new");
        yield return 1.4f;
      }
    } else if (fav && gone > 120 && Now - backSaid > 1500) {
      backSaid = settledAt = Now;
      SayV("spot.back");
      yield return 1.2f;
    } else if (fav && Now - settledAt > 1500 && Chance(0.6)) {
      settledAt = Now;
      SayV("spot.settle", 2);
      yield return 1.2f;
    } else if (!fav && whyGone != null && Now - backSaid > 1500) {
      backSaid = Now;
      SayV(whyGone);
      yield return 1.2f;
    }
    whyGone = null;
  }
  // how long his place was gone before he got it back; the line for why he cannot have it now
  public double favBack;
  public string whyGone;
  IEnumerator OffTheWindow() {
    if (surf != "win") yield break;
    if (Low3) {
      yield return StandUp();
      yield return Rnd(0.3, 0.9);
    }
    Goal by;
    string ride1 = K.RideDown1(this, out by);
    if (ride1 != null) {
      yield return Ride(ride1, by, float.NaN);
      if (surf != "win") yield break;
    }
    float drop = mon.ground - Y;
    int d = X - spanL < spanR - X ? -1 : 1;
    if ((d < 0 ? spanL : spanR) < mon.Min + 14 * u) d = 1;
    if ((d < 0 ? spanL : spanR) > mon.Max - 14 * u) d = -1;
    act.prio = 1;
    yield return HopDown(d);
    justLanded = false;
    act.prio = 0;
    if (surf == "ground" && drop > 480 * s) yield return Shake();
    yield return 0.3f;
  }

  // sits there. His eyes follow the mouse, or the other one when something goes on there, or they wander about
  IEnumerator Rest(double sec) {
    double end = Now + sec, look = 0;
    int what = 0;
    while (Now < end && OnSurf && !Called && !K.Tight(this)) {
      Buddy o = K.Sees(this);
      if (Now > look) {
        look = Now + Rnd(1.6, 6.5);
        what = K.Showing(o) && Chance(0.75) ? 2 : Fresh && Chance(0.5) ? 1 : 0;
        if (what == 0) {
          if (Chance(0.35)) P.lx = P.ly = 0;
          else {
            P.lx = Rnd(-0.9, 0.9);
            P.ly = Rnd(-0.6, 0.45);
          }
        }
      }
      if (what == 1 && Fresh) LookCursor(false);
      else if (what == 2 && o != null) LookAt(o.Centre.x, o.Centre.y, false);
      yield return 0.1f;
    }
    P.lx = P.ly = 0;
  }
  // the next small thing: never one of the last three
  void Offer(List<KeyValuePair<string, double>> l, string n, double w) {
    if (w > 0 && !smalls.Contains(n)) l.Add(new KeyValuePair<string, double>(n, w));
  }
  string SmallNext() {
    bool edge = P.dangle > 0.5f, loaf = P.loaf > 0.5f, low = K.LifeOn && Li.energy < 0.35, cosy = who == 2;
    double idle = K.W.IdleSec();
    List<KeyValuePair<string, double>> l = new List<KeyValuePair<string, double>>();
    Offer(l, "gest", 5);
    Offer(l, "shift", 3);
    Offer(l, "scratch", 1.6);
    Offer(l, "loaf", loaf ? 3 : cosy ? 2 : 1.2);
    Offer(l, "doze", (K.Night || low ? 1.6 : 0.7) * (cosy ? 1.6 : 0.8) * (idle > 45 ? 2 : 0.7));
    Offer(l, "legs", edge ? 3 : 0);
    Offer(l, "stretch", 0.9);
    Offer(l, "yawn", low || K.Night ? 1.4 : 0.5);
    Offer(l, "sway", 1);
    Offer(l, "wave", idle < 20 && K.CursorNear(this, 330 * s) && K.Ready("small wave" + who, 900) ? 5 : 0);
    Offer(l, "bob", K.MusicOn ? 7 : 0);
    Offer(l, "stroll", Now > upNext && !K.Gone ? 7 : 0);
    Offer(l, "other", K.Sees(this) != null ? 1.2 : 0);
    Offer(l, "sneeze", K.Rested("sneeze" + who) && !K.Gone ? K.Winter ? 0.35 : 0.2 : 0);
    Offer(l, "hiccups", K.Rested("hiccups" + who) && !K.Gone ? 0.15 : 0);
    if (K.OnBar(this) && !K.Gone) {
      Offer(l, "balance", K.Ready("balance", 1500) ? 2 : 0);
      Offer(l, "knock", K.Ready("knock", 2400) ? 1.4 : 0);
      Offer(l, "drumbar", K.working > 0 && K.Ready("drumbar", 600) ? 4 : 0);
      Offer(l, "readup", 3);
    }
    double sum = 0;
    foreach (KeyValuePair<string, double> k in l) sum += k.Value;
    double r = rnd.NextDouble() * sum;
    foreach (KeyValuePair<string, double> k in l) {
      r -= k.Value;
      if (r <= 0) return k.Key;
    }
    return "shift";
  }
  IEnumerator Beat() {
    if (Now > modeTill) {
      resting = !resting;
      modeTill = Now + (resting ? Rnd(180, 420) : Rnd(180, 360));
      if (upNext == 0) upNext = Now + Rnd(200, 600);
    }
    yield return Rest(resting ? Rnd(50, 150) : Rnd(13, 42));
    if (Called || K.HandOn(this) || !Low3 || !OnSurf) yield break;
    if (seat != null && K.SeatFor(this) != seat && !At(K.SeatFor(this))) yield break;
    string n = SmallNext();
    smalls.Add(n);
    if (smalls.Count > 3) smalls.RemoveAt(0);
    K.Tell("small", n, who);
    bool edge = surf == "win";
    switch (n) {
      case "gest":
        {
          string[] l = SOFT[who - 1];
          string g = l[rnd.Next(l.Length)];
          for (int i = 0; i < 6 && touch.moves.Contains(g); i++) g = l[rnd.Next(l.Length)];
          touch.moves.Add(g);
          if (touch.moves.Count > 8) touch.moves.RemoveAt(0);
          yield return Gest(g);
          break;
        }
      case "shift":
        {
          P.q = -0.07f;
          yield return 0.12f;
          P.q = 0.04f;
          P.bx = Rnd(-0.6, 0.6);
          q.v += 2;
          yield return 0.16f;
          P.q = 0;
          bool wall = !edge && Math.Min(X - mon.work.Left, mon.work.Right - X) < 60 * u;
          if (!wall && Chance(0.3)) dir = -dir;
          P.turn = Chance(0.3) ? Rnd(0, 10) : edge ? Rnd(0, 26) : Rnd(18, 46);
          yield return 0.5f;
          P.bx = 0;
          yield return 0.3f;
          break;
        }
      case "scratch":
        {
          P.lean = 4;
          bool top = Chance(0.6);
          if (top) {
            P.a1 = 1.7f;
            P.f1 = 0.5f;
          }
          yield return For(1.1, delegate(float k) {
            if (top) P.a1 = 1.8f + 0.22f * Sin2(k * 44);
            else HandTo(5.4f, -1.8f + 0.5f * Sin2(k * 44));
          });
          P.on1 = P.front = false;
          P.a1 = P.f1 = 0;
          P.lean = 0;
          yield return 0.3f;
          break;
        }
      case "loaf":
        if (P.loaf > 0.5f) {
          P.q = 0.05f;
          P.loaf = 0;
          if (edge) P.dangle = 1;
          else P.sit = 1;
          q.v += 2;
          yield return 0.5f;
          P.q = 0;
        } else {
          P.q = -0.06f;
          P.lean = 3;
          yield return 0.3f;
          P.loaf = 1;
          P.sit = P.dangle = 0;
          P.lean = 0;
          P.q = 0;
          yield return 0.6f;
        }
        break;
      case "doze":
        yield return Doze(Rnd(30, 120));
        break;
      case "legs":
        {
          float d = Rnd(2.5, 5);
          yield return For(d, delegate(float k) {
            P.bx = 0.28f * Sin2(k * d * 4.2);
            P.lean = 2.4f * Sin2(k * d * 4.2 + 0.7);
            P.ly = 0.7f;
          });
          P.bx = P.lean = P.ly = 0;
          break;
        }
      case "sway":
        {
          float d = Rnd(3, 6);
          P.eyes = "closed";
          yield return For(d, delegate(float k) { P.lean = 4 * Sin2(k * d * 1.7) * Math.Min(1, 6 * (1 - k)); });
          P.eyes = null;
          P.lean = 0;
          break;
        }
      case "stretch":
        yield return Stretch(false);
        break;
      case "yawn":
        yield return Yawn();
        break;
      case "wave":
        {
          K.Used("small wave" + who);
          float t0 = P.turn;
          LookCursor(false);
          yield return 0.25f;
          yield return Wave(who == 1 ? 1.1 : 0.8);
          P.turn = t0;
          break;
        }
      case "bob":
        yield return Bob(Rnd(8, 20));
        break;
      case "other":
        {
          Buddy o = K.Sees(this);
          if (o == null) break;
          int d0 = dir;
          float t0 = P.turn;
          dir = o.X > X ? 1 : -1;
          P.turn = 36;
          P.lx = dir * 0.8f;
          yield return Rnd(1.2, 2.6);
          if (Chance(0.4) && K.Showing(o) == false) {
            P.a1 = 1.7f;
            yield return For(0.8, delegate(float k) { P.a1 = 1.7f + 0.4f * Sin2(k * 22); });
            P.a1 = 0;
          }
          yield return Rnd(0.4, 1);
          P.lx = 0;
          dir = d0;
          P.turn = t0;
          break;
        }
      case "stroll":
        yield return AFewSteps();
        break;
      case "sneeze":
        K.SetWhen("act:sneeze" + who, Now);
        yield return Sneeze();
        break;
      case "hiccups":
        K.SetWhen("act:hiccups" + who, Now);
        yield return Hiccups();
        break;
      // the next four only on the message box (clawd_pet_bar.cs)
      case "balance":
        K.Used("balance");
        yield return StandUp();
        yield return Balance();
        break;
      case "knock":
        K.Used("knock");
        yield return StandUp();
        yield return Knock();
        break;
      case "drumbar":
        K.Used("drumbar");
        yield return DrumBar();
        break;
      case "readup":
        yield return ReadUp();
        break;
    }
  }
  // sways along with the music, in his seat; the bounce itself is a layer over everything he does (clawd_pet_bounce.cs)
  IEnumerator Bob(float sec) {
    double end = Now + sec;
    P.eyes = Chance(0.5) ? "closed" : "happy";
    float t0 = P.turn;
    while (Now < end && K.MusicOn && !Called && OnSurf) {
      float ph = (float)K.BeatPhase(Now);
      int sd = K.BeatCount(Now) % 2 == 0 ? 1 : -1;
      P.lean = sd * 4.5f * Ease(ph * 2.2f) - sd * 4.5f * (1 - Ease(ph * 2.2f));
      yield return null;
    }
    P.q = P.lean = 0;
    P.eyes = null;
    P.turn = t0;
  }
  // gets up, a few steps, a look at things. Going back to his seat is what SpotLife does anyway
  IEnumerator AFewSteps() {
    upNext = Now + Rnd(360, 780);
    yield return StandUp();
    if (Chance(0.35)) yield return Stretch(false);
    float lo = SurfMin(), hi = SurfMax();
    int d = X - lo < 90 * s ? 1 : hi - X < 90 * s ? -1 : Chance(0.5) ? 1 : -1;
    float to = Cl(X + d * Rnd(80, 300) * s, lo, hi);
    Buddy o = K.Other(this);
    if (o.Out && o.mon == mon && o.surf == surf && (o.X - X) * d > 0 && Math.Abs(o.X - to) < 40 * u)
      to = Cl(o.X - d * 40 * u, lo, hi);
    if (Math.Abs(to - X) < 40 * s) yield break;
    yield return Amble(to, "walk");
    if (!OnSurf || Called) yield break;
    yield return LookRound();
    if (Chance(0.35) && !Called) yield return LookRound();
    yield return Rnd(0.3, 1.5);
  }
  // a nap in his seat, with one ear open
  IEnumerator Doze(float sec) {
    bool edge = surf == "win";
    act.name = "nap";
    P.eyes = "sleepy";
    P.lean = 3;
    P.lid = 0.5f;
    yield return Rnd(1, 2.2);
    P.lid = 0;
    P.loaf = 1;
    P.sit = P.dangle = 0;
    P.eyes = "sleep";
    P.cap = K.Night;
    double end = Now + sec, z = Now + 1;
    while (Now < end && !Called && OnSurf && !K.Tight(this)) {
      P.q = -0.06f + 0.04f * Sin2(Now * 1.5);
      if (Now > z) {
        z = Now + 2.2;
        V h = OnBody(6, -9);
        K.Zed(this, h.x, h.y);
      }
      yield return null;
    }
    if (!OnSurf) yield break;
    P.eyes = "sleepy";
    P.q = 0;
    yield return 0.7f;
    act.name = "spot";
    P.cap = false;
    P.loaf = 0;
    if (edge && surf == "win") P.dangle = 1;
    else P.sit = 1;
    P.eyes = null;
    P.lean = 0;
    q.v += 2;
    yield return 0.5f;
    if (Chance(0.4) && !Called) yield return Yawn();
  }

  // ================= the owner is away: asleep in his seat, and awake again =================
  public IEnumerator SleepHere() {
    // turns round once, like a dog
    wakeAt = 0;
    if (K.HomeOn && K.homeUp && surf == "ground" && !(seat != null && seat.fav)) {
      yield return Nap(true);
      yield break;
    }
    yield return Rnd(0.2, who == 1 ? 3 : 1.5);
    yield return Yawn();
    if (Chance(0.4)) {
      P.sit = P.dangle = 0;
      dir = -dir;
      P.turn = 60;
      yield return 0.35f;
      dir = -dir;
      yield return 0.35f;
    }
    P.turn = 30;
    P.sit = 1;
    P.dangle = 0;
    P.eyes = "sleepy";
    yield return 0.9f;
    for (int i = 0; i < 2; i++) {
      P.lean = 9;
      P.lid = 1;
      yield return 0.8f;
      if (i == 0) {
        P.lean = 0;
        q.v += 2.5f;
        P.eyes = "big";
        yield return 0.35f;
        P.eyes = "sleepy";
        yield return 0.6f;
      }
    }
    P.lid = 0;
    P.loaf = 1;
    P.sit = 0;
    P.lean = 4;
    P.eyes = "sleep";
    P.cap = K.Night;
    if (K.Winter) P.prop = "blanket";
    double t0 = Now, z = Now + 1, dream = Now + Rnd(60, 200);
    while (true) {
      P.q = -0.07f + 0.045f * Sin2((Now - t0) * 1.5);
      if (Now > z) {
        z = Now + 1.9;
        V h = OnBody(6, -9);
        K.Zed(this, h.x, h.y);
      }
      if (Now > dream) {
        dream = Now + Rnd(120, 400);
        if (Chance(0.4)) SayV("nap.mumble", 2);
        else {
          flail = 0.5f;
          dir = -dir;
        }
      }
      yield return null;
    }
  }
  // no fuss: opens his eyes, sits up, a stretch. Only after a long time he has something to say about it
  public IEnumerator Waking(double gone) {
    if (surf == "inside") {
      yield return WakeUp(gone);
      yield break;
    }
    bool edge = surf == "win";
    P.cap = false;
    P.loaf = 1;
    P.eyes = "sleepy";
    yield return Rnd(0.5, 1.1);
    P.prop = null;
    P.eyes = null;
    q.v += 2;
    yield return 0.45f;
    P.loaf = 0;
    if (edge && surf == "win") P.dangle = 1;
    else P.sit = 1;
    P.turn = 24;
    P.eyes = "sleepy";
    yield return 0.6f;
    P.eyes = null;
    yield return Stretch(true);
    if (gone < 600 || !K.Ready("welcome", 1200)) yield break;
    K.Used("welcome");
    LookCursor(false);
    yield return 0.3f;
    P.eyes = "happy";
    SayV("wake.long", 0, null, GoneText(gone));
    yield return Wave(1.1);
    yield return 0.8f;
    P.eyes = null;
    if (K.LifeOn) Li.Feel(0.1, 0.004);
  }

  // ================= hats: he puts his own on and takes it off, in his seat =================
  public IEnumerator HatOn(string h) {
    P.ly = 0.5f;
    P.lx = -0.5f * dir;
    P.a0 = -0.6f;
    P.lean = -3;
    yield return 0.7f;
    P.lean = 0;
    P.ly = -0.6f;
    P.lx = 0;
    P.a0 = P.a1 = 2.1f;
    yield return 0.35f;
    K.PutOn(this, h);
    q.v -= 6;
    K.Spark(Head.x, Head.y - 2 * u, 3);
    yield return 0.25f;
    yield return For(0.9, delegate(float k) {
      P.a0 = P.a1 = 2.0f + 0.15f * Sin2(k * 24);
      P.lean = 4 * Sin2(k * 12) * (1 - k);
    });
    P.a0 = P.a1 = 0;
    P.lean = 0;
    P.ly = 0;
    P.eyes = "happy";
    yield return 0.5f;
    if (Chance(0.5)) SayV("hat.on");
    yield return 1.2f;
    P.eyes = null;
  }
  public IEnumerator HatOff() {
    P.a0 = P.a1 = 2.1f;
    P.ly = -0.6f;
    yield return 0.45f;
    K.TakeOff(this);
    q.v += 3;
    yield return 0.2f;
    P.a1 = 1.0f;
    P.a0 = -0.6f;
    P.ly = 0.4f;
    P.lx = -0.5f * dir;
    yield return 0.6f;
    P.a0 = P.a1 = 0;
    P.lx = P.ly = 0;
    yield return For(0.5, delegate(float k) {
      P.turn += 0;
      P.bx = 0.35f * Sin2(k * 30) * (1 - k);
    });
    P.bx = 0;
    yield return 0.3f;
  }

  // ================= small answers from his seat =================
  // a chat with Claude finished
  public IEnumerator SomethingDone(string n) {
    P.eyes = "happy";
    q.v += 4;
    if (!Full) P.a0 = P.a1 = 1.9f;
    yield return 0.12f;
    if (n != null) SayV("done", 1, null, "\u201c" + n + "\u201d");
    else SayV("done.any", 1);
    yield return For(0.9, delegate(float k) { P.q = 0.07f * Sin2(k * 30) * (1 - k); });
    if (!Full) P.a0 = P.a1 = 0;
    P.q = 0;
    LookCursor(false);
    yield return 1.2f;
    P.eyes = null;
  }
  // the one on the place below the screen waves, or the owner called him
  public IEnumerator WaveBack() {
    dir = K.X0 >= X ? 1 : -1;
    P.turn = 30;
    P.ly = 1;
    P.lx = dir;
    P.lean = 6;
    yield return 0.35f;
    SayV("did.waves");
    double t0 = Now;
    while (Now - t0 < 1.3) {
      if (!Full) P.a1 = 1.7f + 0.5f * Sin2(Now * 14);
      yield return null;
    }
    if (!Full) P.a1 = 0;
    P.ly = 0.5f;
    yield return 0.6f;
    P.ly = P.lean = P.lx = 0;
  }
  // about the one down there
  public IEnumerator Remark(string key, string gest) {
    dir = K.X0 >= X ? 1 : -1;
    P.turn = 30;
    P.ly = 1;
    P.lx = dir;
    P.lean = 5;
    yield return 0.5f;
    if (SayV(key)) yield return Gest(gest);
    yield return 0.9f;
    P.ly = P.lx = P.lean = 0;
  }

  // ================= a visit to the top of a window =================
  public IEnumerator WindowAct() {
    Way w = K.UpFor(this);
    if (w == null) {
      yield return Idle(1.5f);
      yield break;
    }
    K.SetWhen("ups", Now);
    K.SetWhen("way:" + w.how, Now);
    if (Low3) yield return StandUp();
    dir = w.stand > X ? 1 : -1;
    P.turn = 36;
    P.ly = -0.9f;
    P.lx = dir * 0.6f;
    P.hip = 3.3f;
    yield return Rnd(1.0, 1.8);
    P.hip = 3;
    if (Chance(0.5)) {
      SayV("window.up");
      yield return 1.0f;
    }
    P.ly = P.lx = 0;
    // his own window: he is home, life goes on up here
    yield return GoUp(w);
    if (surf != "win") yield break;
    act.prio = 0;
    yield return 0.3f;
    Seat f = K.SeatFor(this);
    if (f != null && f.fav) yield break;
    yield return UpThere(Rnd(110, 260));
    if (surf != "win") yield break;
    f = K.SeatFor(this);
    if (f != null && f.fav) yield break;
    if (Low3) yield return StandUp();
    yield return Rnd(0.4, 1.2);
    yield return GetDown();
    act.prio = 0;
  }
  // sits near the end of the window, legs over the edge, and looks at it all from above
  IEnumerator UpThere(float sec) {
    float m = (14 + 3 * who) / mon.mm, x = X - winR.Left < winR.Right - X ? winR.Left + m : winR.Right - m;
    float nx = K.Near(this, mon.All, winH, Cl(x, SurfMin(), SurfMax()), K.PlaceOf(K.Other(this), mon, winH),
        0.9f * PetBrain.Beside(mon, false));
    if (!float.IsNaN(nx)) x = nx;
    yield return Go(Cl(x, SurfMin(), SurfMax()), "walk");
    if (surf != "win") yield break;
    dir = (winR.Left + winR.Right) / 2 > X ? 1 : -1;
    yield return SitDown(true);
    yield return 0.8f;
    if (Chance(0.6)) SayV("window.top");
    double t0 = Now, end = Now + sec;
    bool fished = false;
    while (Now < end && surf == "win") {
      yield return Rest(Rnd(9, 30));
      if (surf != "win" || K.leaving) yield break;
      if (K.HandOn(this)) continue;
      if (K.asks > 0) yield break;
      if (!fished && Now - t0 > 25 && K.Rested("fishing") && mon.ground - Y > 150 * s && Chance(0.3)) {
        fished = true;
        act.name = "fishing";
        yield return StandUp();
        yield return Fishing();
        act.name = "window";
        if (surf != "win") yield break;
        if (!Low3) yield return SitDown(true);
        end = Math.Max(end, Now + 30);
        continue;
      }
      int c = rnd.Next(4);
      if (c == 0) {
        float d = Rnd(2.5, 5);
        yield return For(d, delegate(float k) {
          P.bx = 0.28f * Sin2(k * d * 4.2);
          P.lean = 2.4f * Sin2(k * d * 4.2 + 0.7);
          P.ly = 0.7f;
        });
        P.bx = P.lean = P.ly = 0;
      } else if (c == 1) {
        P.ly = 1;
        P.lean = 6;
        yield return Rnd(1.5, 3);
        P.ly = 0;
        P.lean = 0;
      } else {
        string[] l = SOFT[who - 1];
        yield return Gest(l[rnd.Next(l.Length)]);
      }
    }
  }
}
