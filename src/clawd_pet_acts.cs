// Clawd the desktop pet: what a Clawd does on its own.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  static float Sin2(double a) { return (float)Math.Sin(a); }
  IEnumerator For(double sec, Action<float> f) {
    double t0 = K.tNow;
    while (true) {
      float k = sec <= 0 ? 1 : (float)Math.Min(1, (K.tNow - t0) / sec);
      f(k);
      if (k >= 1) yield break;
      yield return null;
    }
  }
  IEnumerator While(Func<bool> f, double max) {
    double t0 = K.tNow;
    while (f() && K.tNow - t0 < max) yield return null;
  }
  double turnWant;
  bool Fresh { get { return K.tNow - K.curMovedAt < 14 && mon.scr.Contains((int)K.cur.X, (int)K.cur.Y); } }
  // eyes first, then the body turns if it's worth it
  void LookAt(float x, float y, bool body) {
    V c = Centre;
    float dx = x - c.x, dy = y - (c.y - 1.5f * u);
    P.lx = Cl(dx / (110 * s), -1, 1);
    P.ly = Cl(dy / (170 * s), -1, 1);
    if (body) {
      if (dx * dir < -44 * s) {
        if (turnWant == 0) turnWant = K.tNow;
        if (K.tNow - turnWant > 0.45) {
          dir = -dir;
          turnWant = 0;
        }
      } else turnWant = 0;
      float a = Math.Abs(dx) / (380 * s);
      P.turn = dx * dir > 0 ? Cl(a * 44, 0, 44) : 0;
    }
  }
  void LookCursor(bool body) { LookAt(K.cur.X, K.cur.Y, body); }
  void LookAhead() { P.lx = P.ly = 0; }
  double Now { get { return K.tNow; } }
  Life Li { get { return K.Life; } }
  void Bump(string k) { if (K.LifeOn) K.Life.Bump(k, 1); }
  float Room(float want) {
    float lo = SurfMin(), hi = SurfMax();
    return Cl(want, lo, hi);
  }

  // ================= coming and going =================
  // back after a game: pops up out of the bottom edge
  public IEnumerator PopUp(float wait) {
    surf = "wall";
    winH = IntPtr.Zero;
    scripted = true;
    Y = mon.ground + 22 * u;
    P.eyes = "big";
    P.a0 = P.a1 = 2;
    yield return wait;
    double t0 = Now;
    hipInit = false;
    while (Now - t0 < 0.55) {
      float k = (float)((Now - t0) / 0.55), h = -20 * u + 96 * u * k * 1.15f - 88 * u * k * k * 0.98f;
      Y = mon.ground - h;
      if (h < 0 && k > 0.6f) break;
      yield return null;
    }
    surf = "ground";
    scripted = false;
    Y = mon.ground;
    q.v -= 7;
    hip.v -= 50;
    landAt = Now;
    K.Dust(X, Y, 5, s);
    P.a0 = P.a1 = 0.8f;
    yield return 0.25f;
    P.a0 = P.a1 = 0;
    P.eyes = "happy";
    if (K.A == this && Chance(0.5)) SayV("pop.back");
    yield return 0.9f;
  }
  // ================= small talk with the desktop =================
  public IEnumerator Wave(double sec) {
    P.turn = 8;
    double t0 = Now;
    while (Now - t0 < sec) {
      float e = (float)(Now - t0);
      P.a1 = 1.9f + 0.55f * Sin2(e * 15);
      P.f1 = 0.4f * Sin2(e * 15 + 1);
      P.lean = 2.4f * Sin2(e * 7.5);
      P.bx = 0.25f * Sin2(e * 7.5);
      yield return null;
    }
    P.a1 = P.f1 = 0;
    P.lean = 0;
    P.bx = 0;
  }
  public IEnumerator Quick(string eyes, string line) {
    P.eyes = eyes;
    if (line != null) Say(line);
    yield return Hops(1, 12);
    yield return 0.7f;
  }
  public IEnumerator SuperHappy() {
    K.Confetti(Head.x, Head.y, 18);
    K.Hearts(this, 4);
    P.eyes = "happy";
    P.blush = true;
    SayV("trick.end", 1);
    for (int i = 0; i < 3; i++) {
      P.hip = 1.7f;
      P.q = -0.12f;
      P.a0 = P.a1 = -0.5f;
      yield return 0.1f;
      P.hip = 3;
      P.q = 0;
      P.a0 = P.a1 = 2.3f;
      dir = -dir;
      P.turn = 30;
      Hop(30 + i * 8);
      while (surf == "air") yield return null;
    }
    P.a0 = P.a1 = 0.8f;
    yield return 0.5f;
    P.a0 = P.a1 = 0;
  }
  public IEnumerator Grumpy() {
    P.eyes = "grumpy";
    P.puff = true;
    Say(Pick("hmph!", "that's enough", "no more"));
    q.v += 4;
    yield return 0.9f;
    dir = K.cur.X > X ? -1 : 1;
    P.turn = 135;
    yield return 1.6f;
    P.turn = 48;
    float to = Room(X + dir * Rnd(180, 380) * s);
    P.puff = true;
    yield return Go(to, "trot");
    P.eyes = "grumpy";
    P.turn = 130;
    yield return 1.4f;
    P.turn = 20;
    LookCursor(true);
    P.eyes = null;
    P.puff = false;
    yield return 0.9f;
    if (Chance(0.6)) Say(Pick("ok, I'm over it", "sorry", "friends?"), 2);
    yield return 0.8f;
  }
  public IEnumerator Startled() {
    K.Bang(this);
    P.eyes = "big";
    P.a0 = P.a1 = 2;
    P.loaf = P.sit = 0;
    if (OnSurf) Hop(26);
    while (surf == "air") yield return null;
    P.a0 = P.a1 = 0.6f;
    P.turn = 40;
    yield return 0.35f;
    dir = -dir;
    yield return 0.45f;
    P.a0 = P.a1 = 0;
    P.turn = 0;
    Answer(K.Words.Pick(K, this, "woken.up", null), 0);
    P.eyes = null;
    yield return 0.9f;
    yield return Stretch(false);
  }

  // ================= falls, throws, landings =================
  public IEnumerator Falling(string say) {
    P.eyes = "big";
    P.a0 = P.a1 = 2;
    flail = 1;
    yield return 0.07f;
    if (say != null && Chance(0.75)) Say(say, 1);
    while (surf == "air") {
      flail = Math.Max(flail, 0.6f);
      P.ly = 0.8f;
      P.mouth = VY > 480 * s ? "o" : null;
      yield return null;
    }
    P.mouth = null;
    yield return Recover(0);
  }
  // the ball does the flying (clawd_pet_ball.cs), this is how he feels about it
  public IEnumerator Thrown(float sp) {
    bool one = who == 1, hard = sp > 1500, soft = !tumble;
    K.throwsLately = K.tNow - K.lastThrow > 900 ? 1 : K.throwsLately + 1;
    K.lastThrow = K.tNow;
    int often = K.throwsLately;
    double t0 = Now, nextSay = 0;
    float x0 = throwX;
    bool far = false, saidStart = false;
    act.prio = 2;
    while (ball || rolling) {
      int hits = bounces + wallHits;
      float v = (float)Math.Sqrt(VX * VX + VY * VY);
      if (!saidStart && Now - t0 > 0.05) {
        saidStart = true;
        if (!soft && catches < 3 && (often < 5 || Chance(0.35)))
          SayV(hard ? "throw.hard" : "throw.soft", hard ? 1 : 0);
      }
      if (soft) {
        P.eyes = v > 700 ? "big" : null;
        P.a0 = P.a1 = v > 300 ? 1.7f : 0.5f;
        P.tuck = 0;
        P.mouth = v > 900 ? "o" : null;
      } else if (one) {
        P.tuck = 0.45f;
        P.splay = 0.5f;
        P.a0 = 1.5f + 0.6f * Sin2(Now * 13);
        P.a1 = 1.5f - 0.6f * Sin2(Now * 13);
        P.eyes = spun > 9 && v < 700 ? "swirl" : hits < 1 ? "big" : "happy";
        P.mouth = v > 700 ? "open" : hits > 0 ? "smile" : null;
      } else {
        P.tuck = 1;
        P.splay = 0;
        P.a0 = P.a1 = -0.7f;
        P.eyes = spun > 9 && v < 700 ? "swirl" : hits < 1 ? "big" : v > 1500 ? "strain" : "closed";
        P.mouth = hits < 1 && v > 900 ? "open" : v > 500 ? "wobble" : null;
      }
      if (crossings > 0 && !far && hits > 1) {
        far = true;
        if (Now > nextSay) {
          nextSay = Now + 1.5;
          SayV("bounce.far");
        }
      }
      if (rolling && Chance(0.12) && Math.Abs(VX) > 90) K.Puff(X, Y, -Math.Sign(VX), s);
      yield return null;
    }
    P.mouth = null;
    P.splay = 0;
    P.tuck = 0;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    int n = bounces, all = bounces + wallHits;
    float dist = Math.Abs(X - x0), w = Math.Abs(Wrap(rot.x));
    bool best = false;
    int run = catches;
    catches = 0;
    bool top = run > 5 && K.LifeOn && run > runBest && K.tNow - K.When("catchrecord") > 20 * 3600;
    if (top) K.SetWhen("catchrecord", K.tNow);
    if (K.LifeOn) {
      Li.Bump("throws", 1);
      if (dist > 60) Li.Note("throw", "", Math.Round(dist), who);
      Li.Record("throw", dist);
      best = all > 5 && Li.Record("bounces", all);
      Li.Feel(one || often < 6 ? 0.03 : -0.01, 0.002);
      Li.Nature("bold", 0.002);
    }
    if (soft) {
      tumble = false;
      q.v -= 1;
      yield return 0.25f;
      if (top) SayV("caught.record", 1, run);
      else if (Chance(0.45) && often < 6) SayV("ball.soft", 2);
      yield return 0.7f;
      yield return ComeBackIn();
      yield break;
    }
    // lies there for a moment the way he landed, then finds his feet
    bool dz = spun > 5 || all > 9;
    P.eyes = dz ? "swirl" : one ? "happy" : "closed";
    if (w > 105) {
      P.dizzy = dz;
      tumble = false;
      roll = (float)Math.Round((rot.x - 180) / 360) * 360 + 180;
      yield return 0.8f;
      P.dizzy = false;
      yield return OnBack();
    } else if (w > 38) {
      tumble = false;
      float side = Wrap(rot.x) >= 0 ? 1 : -1;
      roll = (float)Math.Round(rot.x / 360) * 360 + 90 * side;
      P.dizzy = dz;
      yield return one ? 0.6f : 1.5f;
      if (!OnSurf) {
        roll = float.NaN;
        yield break;
      }
      P.a0 = P.a1 = 1.4f;
      roll = (float)Math.Round(rot.x / 360) * 360;
      yield return 0.45f;
      roll = float.NaN;
      P.a0 = P.a1 = 0;
      q.v -= 3;
    } else {
      tumble = false;
      yield return 0.35f;
    }
    P.dizzy = false;
    roll = float.NaN;
    if (!OnSurf) yield break;
    if (dz) yield return Dizzy(Math.Min(2.6, 0.7 + spun * 0.07));
    P.eyes = null;
    dir = K.cur.X > X ? 1 : -1;
    P.turn = 14;
    // a number is a rare thing: a record at most once a day, else now and then
    if (top) best = false;
    if (best && K.tNow - K.When("bouncerecord") < 20 * 3600) best = false;
    bool tell = top || best || all > 7 && Chance(0.1) && K.tNow - K.When("bounces") > 1800;
    if (tell && !top) K.SetWhen("bounces", K.tNow);
    if (best) K.SetWhen("bouncerecord", K.tNow);
    // thrown a lot: clawd_pet_records.cs
    int about = K.Record(this);
    if (about > 0) yield return OnRecord(about);
    else if (tell) {
      P.eyes = one ? "star" : null;
      if (top) SayV("caught.record", 1, run);
      else SayV("bounce.many", best ? 1 : 0, all);
      if (one) yield return Hops(2, 18);
      else yield return 1.2f;
    } else if (often >= 5 && Chance(0.6)) {
      SayV("ball.often");
      if (one) yield return Hops(2, 14);
      else {
        P.eyes = "closed";
        yield return 0.6f;
      }
    }
    // one wants more, the other dusts himself off
    else if (Chance(0.75)) {
      SayV("ball.done");
      if (one) {
        P.eyes = "star";
        P.a0 = P.a1 = 1.8f;
        yield return Hops(2, 16);
        P.a0 = P.a1 = 0;
      } else {
        LookAhead();
        yield return For(0.7, delegate(float k) {
          P.a1 = 0.6f;
          P.f1 = 2 + 1.6f * Sin2(k * 26);
          P.a0 = 0.4f;
        });
        P.a0 = P.a1 = P.f1 = 0;
      }
    }
    yield return 0.7f;
    P.eyes = null;
    yield return ComeBackIn();
  }
  // rolled onto the taskbar: walks off it
  IEnumerator ComeBackIn() {
    if (surf == "ground" && (X < mon.Min || X > mon.Max)) {
      yield return 0.2f;
      float to = Cl(X, mon.Min + 14 * u, mon.Max - 14 * u);
      Walkish();
      SetGait("walk");
      goalX = to;
      double t0 = Now;
      while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 12) yield return null;
    }
  }
  IEnumerator Recover(float dist) {
    P.a0 = P.a1 = 0;
    P.tuck = 0;
    justLanded = false;
    if (!OnSurf) yield break;
    float fell = Math.Max(0, landedFell) / s, w = Math.Abs(Wrap(rot.x));
    bool rec = false;
    if (K.LifeOn) {
      if (fell > 150) {
        Li.Bump("falls", 1);
        Li.Note("fall", "", Math.Round(fell), who);
        Li.Nature("bold", -0.002);
      }
      if (dist > 120) {
        Li.Bump("throws", 1);
        Li.Note("throw", "", Math.Round(Math.Abs(X - throwX)), who);
        rec = Li.Record("throw", Math.Abs(X - throwX));
        Li.Feel(dist > 600 ? -0.03 : 0.03, 0.001);
      }
    }
    if (tumble && w > 105) yield return OnBack();
    else if (tumble && w > 45 || impact > 1150 * s) yield return Splat(w);
    else {
      tumble = false;
      if (fell > 420 || impact > 900 * s) {
        yield return Dizzy(1.8);
      } else if (fell > 170) {
        P.eyes = "closed";
        yield return 0.3f;
        P.eyes = "big";
        yield return For(0.5, delegate(float k) { P.lean = 6 * Sin2(k * 26) * (1 - k); });
        P.lean = 0;
        if (Chance(0.5)) SayV("fall.ok", 2);
      } else yield return 0.25f;
    }
    tumble = false;
    roll = float.NaN;
    P.eyes = null;
    if (rec) {
      yield return 0.3f;
      K.Spark(Head.x, Head.y, 7);
      P.eyes = "star";
      SayV("fall.far", 1, (int)Math.Abs(X - throwX));
      yield return Hops(2, 22);
      P.eyes = null;
    }
    yield return 0.4f;
  }
  // stuck like a turtle: rocks until it tips over
  IEnumerator OnBack() {
    tumble = false;
    float goal = (float)Math.Round((rot.x - 180) / 360) * 360 + 180;
    roll = goal;
    P.eyes = "x";
    q.v -= 6;
    yield return 0.6f;
    P.eyes = "big";
    flail = 1;
    if (Chance(0.7)) SayV("fall.back");
    double t0 = Now;
    int d = dir;
    while (Now - t0 < 1.9) {
      float e = (float)(Now - t0);
      flail = 1;
      roll = goal + Sin2(e * 5.6) * (8 + e * 17);
      P.a0 = 1 + Sin2(e * 9);
      P.a1 = 1 - Sin2(e * 9);
      yield return null;
    }
    if (!OnSurf) {
      roll = float.NaN;
      yield break;
    }
    P.a0 = P.a1 = 0;
    roll = goal + 180 * d;
    q.v += 4;
    yield return 0.42f;
    rot.x = Wrap(rot.x);
    roll = float.NaN;
    K.Dust(X, Y, 3, s);
    q.v -= 5;
    P.eyes = null;
    yield return 0.35f;
    if (Chance(0.4)) SayV("fall.up", 2);
    yield return Shake();
  }
  IEnumerator Splat(float w) {
    tumble = false;
    float side = Wrap(rot.x) >= 0 ? 1 : -1;
    if (w > 45) roll = (float)Math.Round(rot.x / 360) * 360 + 90 * side;
    else {
      P.loaf = 1;
      P.splay = 1;
      P.q = -0.34f;
      q.v -= 9;
    }
    P.eyes = "x";
    flail = 0;
    yield return 0.85f;
    P.eyes = "swirl";
    yield return 0.5f;
    if (!OnSurf) {
      roll = float.NaN;
      yield break;
    }
    if (w > 45) {
      P.a0 = P.a1 = 1.6f;
      roll = (float)Math.Round(rot.x / 360) * 360;
      yield return 0.5f;
      roll = float.NaN;
    }
    P.loaf = 0;
    P.splay = 0;
    P.q = 0;
    q.v += 3;
    P.a0 = P.a1 = 0;
    P.eyes = "closed";
    yield return 0.3f;
    yield return Dizzy(1.1);
    SayV("fall.flat", 2);
    yield return 0.4f;
  }
  public IEnumerator Dizzy(double sec) {
    P.eyes = "swirl";
    P.dizzy = true;
    double t0 = Now;
    while (Now - t0 < sec) {
      float e = (float)(Now - t0);
      P.lean = 9 * Sin2(e * 5);
      P.bx = 0.9f * Sin2(e * 5 + 0.5);
      P.turn = 24 * Sin2(e * 2.5) * dir;
      yield return null;
    }
    P.dizzy = false;
    P.lean = 0;
    P.bx = 0;
    P.eyes = null;
    yield return Shake();
  }
  IEnumerator Shake() {
    P.eyes = "closed";
    yield return For(0.45, delegate(float k) {
      P.turn = 26 * Sin2(k * 32) * (1 - k);
      P.q = 0.05f * Sin2(k * 40) * (1 - k);
    });
    P.turn = 0;
    P.q = 0;
    P.eyes = null;
    yield return 0.2f;
  }

  // Plucked out of the air. Counting out loud is a rare thing: that is decided once, at the first catch of a run (about one run in six, never
  // two within half an hour). Then he counts from one, now and then skips one or loses count. In every other run there is no number at all:
  // a word on about a third of the catches, else a face, a squeal or a wave. A new record is told once, after he has landed (Thrown).
  public bool counting;
  public int tally, runBest;
  static readonly string[] NUM =
      "zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen twenty".Split(' ');
  public static string Num(int n) { return n >= 0 && n < NUM.Length ? NUM[n] : n.ToString(); }
  void CountCatch() {
    tally++;
    double r = rnd.NextDouble();
    bool said = false;
    if (tally > 3 && r < 0.12) {
      said = SayV("count.lost");
      if (said) tally = 1;
    } else if (tally > 2 && r < 0.22) {
      said = SayV("count.skip", 0, null, Num(tally + 1));
      if (said) tally++;
    } else if (tally == catches && tally > 3 && r < 0.5) said = SayV("caught.streak", 0, tally);
    else if (tally > 1 && r > 0.75) said = SayV("count.on", 0, null, Num(tally));
    if (!said) Say(Num(tally) + (who == 1 ? "!" : "."));
  }
  public IEnumerator CaughtAct(float v, bool flying) {
    bool one = who == 1;
    int n = catches;
    if (n <= 1) {
      counting = flying && K.tNow - K.When("counting") > 1800 && Chance(1 / 6.0);
      tally = 0;
      runBest = K.LifeOn ? (int)Li.Best("juggle") : 0;
      if (counting) K.SetWhen("counting", K.tNow);
    }
    P.turn = 0;
    P.eyes = "big";
    P.mouth = v > 900 ? "o" : null;
    P.splay = 0.6f;
    P.a0 = 1.6f;
    flail = 1;
    if (flying) K.Spark(K.cur.X, K.cur.Y, 5);
    yield return 0.16f;
    P.mouth = null;
    P.splay = 0;
    if (flying && surf == "held") {
      double r = rnd.NextDouble(), t1 = Now;
      bool wave = false;
      if (counting) CountCatch();
      else if (r < 0.7 && InHandJoke()) {
      } else if (r < 0.34) SayV("caught");
      else if (r < 0.5) {
        SayV("caught.squeal");
        P.mouth = one ? "open" : "o";
      } else wave = r < 0.7;
      P.eyes = one ? "happy" : n >= 3 ? "grumpy" : "closed";
      while (surf == "held" && Now - t1 < (wave ? 1.2 : 0.7)) {
        P.a0 = 0.7f + 0.4f * Sin2(Now * 9);
        if (wave) {
          P.a1 = 1.9f + 0.5f * Sin2(Now * 15);
          P.f1 = 0.4f * Sin2(Now * 15 + 1);
        }
        yield return null;
      }
      P.mouth = null;
      if (wave) {
        P.a1 = 0.5f;
        P.f1 = 0;
      }
    }
    yield return HeldAct();
  }
  public IEnumerator HeldAct() {
    double t0 = Now, said = Now + (Now - K.caughtAt < 1 ? Rnd(2, 4) : Rnd(0.5, 1.1));
    bool one = who == 1;
    P.turn = 0;
    P.eyes = "big";
    while (surf == "held") {
      float e = (float)(Now - t0), sp = (float)Math.Sqrt(VX * VX + VY * VY);
      P.turn = 0;
      P.a0 = 0.5f + 0.45f * Sin2(e * 6);
      P.eyes = shaken > 1.1f ? "swirl" : sp > 1400 ? "big" : e > 1.1f ? (one ? "happy" : null) : "big";
      P.mouth = sp > 2200 ? "open" : null;
      P.dizzy = shaken > 1.6f;
      P.ly = -0.8f;
      P.lx = 0.4f;
      if (Now > said) {
        said = Now + Rnd(5, 11);
        if (shaken > 1.1f || !InHandJoke()) SayV(shaken > 1.1f ? "held.shaken" : "held");
      }
      yield return null;
    }
  }

  // ================= idling: never just standing =================
  public IEnumerator Idle(float sec) {
    double end = Now + sec;
    P.turn = 0;
    bool tired = K.LifeOn && Li.energy < 0.3, glad = K.LifeOn && Li.joy > 0.55;
    while (Now < end) {
      if (Fresh && Chance(Now - K.curMovedAt < 2.5 ? 0.6 : 0.22)) {
        float d = Rnd(0.9, 2.2), sh = Rnd(-0.9, 0.9), tl = Rnd(-3, 3);
        double t0 = Now;
        while (Now - t0 < d) {
          LookCursor(true);
          float e = (float)(Now - t0);
          P.bx = sh * Ease(e * 1.4f);
          P.lean = tl * Ease(e * 1.4f - 0.3f);
          yield return null;
        }
      } else {
        int c = rnd.Next(12);
        switch (c) {
          case 0:
            P.turn = 36;
            if (Chance(0.5)) dir = -dir;
            P.lx = dir * 0.8f;
            yield return Rnd(0.7, 1.4);
            break;
          // shifts its weight
          case 1:
            P.bx = Rnd(0.5, 0.9);
            P.lean = -2.5f;
            yield return Rnd(0.8, 1.6);
            P.bx = -P.bx;
            P.lean = 2.5f;
            yield return Rnd(0.6, 1.4);
            break;
          case 2:
            P.ly = -1;
            P.lx = Rnd(-0.6, 0.6);
            P.lean = -3;
            yield return Rnd(0.8, 1.5);
            break;
          // scratches its head
          case 3:
            P.a1 = 1.7f;
            P.f1 = 0.5f;
            P.lean = 3;
            yield return For(0.9, delegate(float k) { P.a1 = 1.8f + 0.22f * Sin2(k * 38); });
            P.a1 = P.f1 = 0;
            P.lean = 0;
            yield return 0.3f;
            break;
          // taps a foot
          case 4:
            yield return For(1.3, delegate(float k) {
              P.bx = -0.5f;
              P.lean = -2;
              tap = Math.Max(0, Sin2(k * 25)) * 1.1f;
            });
            tap = 0;
            break;
          // up on its toes to see better
          case 9:
            {
              P.hip = 1.7f;
              P.q = -0.05f;
              yield return 0.16f;
              P.hip = 3.5f;
              P.q = 0.05f;
              P.ly = -0.7f;
              yield return Rnd(0.5, 0.9);
              P.hip = 3;
              P.q = 0;
              break;
            }
          // was there something behind it?
          case 10:
            {
              int d0 = dir;
              P.turn = 48;
              dir = -d0;
              yield return 0.28f;
              P.lean = 6;
              P.ly = 0.5f;
              yield return Rnd(0.4, 0.8);
              dir = d0;
              yield return 0.3f;
              P.lean = 0;
              break;
            }
          // claps to itself
          case 11:
            {
              P.a0 = P.a1 = 1.5f;
              P.f0 = P.f1 = 2.2f;
              P.q = 0.05f;
              yield return 0.35f;
              P.a0 = P.a1 = 0.3f;
              yield return 0.12f;
              q.v += 3;
              for (int i = 0; i < 2; i++) {
                P.a0 = P.a1 = 1.1f;
                yield return 0.11f;
                P.a0 = P.a1 = 0.5f;
                yield return 0.11f;
              }
              break;
            }
          case 5:
            if (glad) {
              P.eyes = "happy";
              yield return For(1.5, delegate(float k) {
                P.lean = 4 * Sin2(k * 14);
                P.q = 0.03f * Sin2(k * 28);
              });
            } else if (tired) {
              P.eyes = "sleepy";
              P.lean = 5;
              yield return 1.4f;
              P.lean = 0;
              q.v += 2;
            } else yield return Rnd(0.8, 1.6);
            break;
          // looks at something on the floor
          case 6:
            P.turn = 46;
            P.lean = 5;
            P.lx = dir;
            P.ly = 0.6f;
            yield return Rnd(0.7, 1.2);
            break;
          // hands behind its back
          case 7:
            P.a0 = P.a1 = -0.6f;
            P.f0 = P.f1 = -1;
            P.turn = 30;
            P.lean = -2;
            yield return Rnd(1, 2);
            break;
          default:
            yield return Rnd(0.6, 1.5);
            break;
        }
      }
      P.eyes = null;
      P.bx = 0;
      P.lean = 0;
      P.a0 = P.a1 = P.f0 = P.f1 = 0;
      P.lx = P.ly = 0;
      P.q = 0;
      if (Chance(0.4)) P.turn = 0;
      yield return 0.15f;
    }
  }
  public IEnumerator Wander() {
    float lo = SurfMin(), hi = SurfMax(), tx;
    bool win = surf == "win";
    if (!win && Fresh && Chance(0.3)) tx = K.cur.X + Rnd(-90, 90) * s;
    else tx = X + (Chance(0.5) ? -1 : 1) * Rnd(70, win ? 300 : 560) * s;
    tx = Cl(tx, lo, hi);
    Buddy o = K.Other(this);
    if (o.surf == surf && o.winH == winH && o.mon == mon && Math.Abs(tx - o.X) < 24 * u)
      tx = Cl(o.X + (tx > o.X ? 26 : -26) * u, lo, hi);
    if (Math.Abs(tx - X) < 40 * s) tx = Cl(X + (X > (lo + hi) / 2 ? -1 : 1) * Rnd(90, 220) * s, lo, hi);
    bool glad = K.LifeOn && Li.joy > 0.5 && Li.energy > 0.4;
    string g = Chance(glad ? 0.4 : 0.14) ? "trot" : "walk";
    float x0 = X;
    if (Chance(0.22) && Math.Abs(tx - X) > 160 * s) {
      yield return Go(Lerp(x0, tx, Rnd(0.35, 0.65)), g);
      P.turn = Chance(0.5) ? 0 : 46;
      if (Chance(0.4)) dir = -dir;
      P.ly = Rnd(-1, 0.4);
      yield return Rnd(0.5, 1.3);
      LookAhead();
    }
    if (!win && Chance(0.012) && K.Ready("trip", 1500)) {
      yield return Go(Lerp(x0, tx, 0.6f), "trot");
      K.Used("trip");
      yield return Trip();
      yield break;
    }
    yield return Go(tx, g);
    P.turn = Chance(0.6) ? 0 : 40;
    yield return Rnd(0.2, 0.6);
  }
  // a foot catches on nothing at all
  IEnumerator Trip() {
    if (!OnSurf) yield break;
    P.eyes = "big";
    P.a0 = P.a1 = 1.8f;
    P.f0 = P.f1 = 2;
    roll = 88 * dir;
    VX = dir * 60 * s;
    q.v += 4;
    yield return 0.3f;
    K.Dust(X + dir * 5 * u, Y, 7, s);
    q.v -= 7;
    P.eyes = "x";
    P.f0 = P.f1 = 1;
    P.a0 = P.a1 = 0.4f;
    yield return 1.0f;
    P.eyes = "closed";
    yield return 0.5f;
    if (!OnSurf) {
      roll = float.NaN;
      yield break;
    }
    P.a0 = P.a1 = -0.8f;
    P.f0 = P.f1 = 1.6f;
    roll = 0;
    yield return 0.55f;
    roll = float.NaN;
    P.f0 = P.f1 = P.a0 = P.a1 = 0;
    yield return Shake();
    dir = -dir;
    P.turn = 48;
    P.ly = 1;
    P.lean = 5;
    yield return 0.8f;
    SayV("trip");
    P.lean = 0;
    yield return 1.0f;
    Bump("trips");
  }
  public IEnumerator SitAct(float sec) {
    yield return SitDown(false);
    double end = Now + sec;
    while (Now < end) {
      if (Fresh) {
        double t0 = Now;
        while (Now - t0 < 2) {
          LookCursor(true);
          P.turn = Math.Max(P.turn, 18);
          yield return null;
        }
      } else {
        P.lx = Rnd(-1, 1);
        P.ly = Rnd(-0.8, 0.5);
        P.turn = Rnd(12, 44);
        if (Chance(0.25)) dir = -dir;
        yield return Rnd(1.2, 3);
      }
      if (Chance(0.2)) {
        P.a1 = 0.6f;
        P.f1 = 1;
        yield return 0.5f;
        P.a1 = P.f1 = 0;
      }
    }
    yield return StandUp();
  }
  // sits on a window with its legs hanging down
  public IEnumerator EdgeSit(float sec) {
    if (K.OnBar(this)) {
      yield return BarSit(sec);
      yield break;
    }
    yield return Go(Rnd(SurfMin(), SurfMax()), "walk");
    if (surf != "win") yield break;
    yield return SitDown(true);
    double end = Now + sec;
    if (Chance(0.3)) SayV("window.top");
    while (Now < end && surf == "win") {
      if (Fresh && Chance(0.8)) {
        double t0 = Now;
        while (Now - t0 < 2.4) {
          LookCursor(false);
          yield return null;
        }
      } else {
        P.lx = Rnd(-1, 1);
        P.ly = Rnd(-0.4, 1);
        P.lean = Rnd(-3, 3);
        yield return Rnd(1, 2.6);
      }
    }
    if (surf == "win") yield return StandUp();
  }
  public IEnumerator Stretch(bool yawn) {
    P.hip = 2;
    P.q = -0.09f;
    P.a0 = P.a1 = -0.4f;
    P.lid = 0.6f;
    yield return 0.25f;
    P.hip = 3.7f;
    P.q = 0.2f;
    P.a0 = P.a1 = 2.4f;
    P.eyes = "closed";
    P.mouth = yawn ? "yawn" : "o";
    P.lean = -4;
    yield return For(1.05, delegate(float k) {
      P.q = 0.2f + 0.02f * Sin2(k * 44) * k;
      P.lean = -4 + 5 * k;
    });
    P.mouth = null;
    P.hip = 3;
    P.q = 0;
    P.a0 = P.a1 = 0;
    P.lean = 0;
    P.lid = 0;
    q.v -= 3;
    yield return 0.2f;
    yield return Shake();
  }
  public IEnumerator Yawn() {
    P.lid = 0.5f;
    P.lean = -5;
    P.a1 = 1.5f;
    P.f1 = 1.2f;
    yield return 0.3f;
    P.eyes = "closed";
    P.mouth = "yawn";
    P.q = 0.09f;
    yield return 1.1f;
    P.mouth = null;
    P.q = 0;
    P.a1 = P.f1 = 0;
    P.lean = 3;
    P.eyes = "sleepy";
    yield return 0.9f;
    P.lean = 0;
    P.eyes = null;
    P.lid = 0;
  }
  public IEnumerator Sneeze() {
    P.turn = 40;
    P.eyes = "closed";
    for (int i = 0; i < 2; i++) {
      P.lean = -5 - i * 4;
      P.q = 0.06f + i * 0.05f;
      P.mouth = "o";
      if (i == 1) Say("ah... ah...");
      yield return 0.42f;
      P.lean = -2;
      P.q = 0.02f;
      yield return 0.16f;
    }
    P.lean = -14;
    P.q = 0.17f;
    P.a0 = P.a1 = 1;
    yield return 0.35f;
    P.lean = 20;
    P.q = -0.2f;
    q.v -= 9;
    P.eyes = "strain";
    P.mouth = "open";
    P.f0 = P.f1 = -2;
    Say("ACHOO!", 1);
    V m = OnBody(9, -3);
    for (int i = 0; i < 9; i++) {
      PFx f = K.Fx("puff", m.x, m.y);
      f.vx = dir * Rnd(60, 190) * s;
      f.vy = Rnd(-34, 26) * s;
      f.drag = 3;
      f.life = Rnd(0.4, 0.8);
      f.size = Rnd(0.3, 0.8);
    }
    VX = -dir * 170 * s;
    yield return 0.3f;
    P.mouth = null;
    P.lean = 0;
    P.q = 0;
    P.f0 = P.f1 = P.a0 = P.a1 = 0;
    P.eyes = "big";
    yield return 0.6f;
    if (Chance(0.5)) SayV("sneeze.after", 2);
    P.eyes = null;
    yield return 0.5f;
  }
  public IEnumerator Hiccups() {
    int n = rnd.Next(3, 6);
    for (int i = 0; i < n; i++) {
      P.eyes = "big";
      q.v += 6;
      Hop(7);
      Say("hic");
      yield return 0.3f;
      P.eyes = null;
      yield return Rnd(0.7, 1.5);
    }
    P.puff = true;
    P.eyes = "closed";
    SayV("hic.hold", 2);
    yield return 1.6f;
    P.puff = false;
    P.eyes = null;
    yield return 0.5f;
    if (Chance(0.5)) {
      q.v += 7;
      Hop(12);
      Say("HIC", 1);
      P.eyes = "sad";
      yield return 1;
    } else {
      P.eyes = "happy";
      SayV("hic.end");
      yield return 0.9f;
    }
  }
  // ================= sleep =================
  // deep = the owner is away: sleeps until he's back
  public IEnumerator Nap(bool deep) {
    if (deep && K.HomeOn && surf == "ground" && K.homeUp && Math.Abs(K.homeX - X) < 1500 * s && Chance(0.6)) {
      yield return Yawn();
      yield return GoInside();
      K.homeSleep = true;
      double t2 = Now, z = 0;
      act.name = "sleep";
      while (surf == "inside") {
        if (Now > z) {
          z = Now + 2.6;
          K.Zed(this, K.homeX + 6 * u, K.HomeTop() - 2 * u);
        }
        if (!deep && Now - t2 > 40) break;
        yield return null;
      }
      yield break;
    }
    // turns round once, like a dog
    if (deep || Chance(0.6)) yield return Yawn();
    if (Chance(0.4)) {
      dir = -dir;
      P.turn = 60;
      yield return 0.35f;
      dir = -dir;
      yield return 0.35f;
    }
    if (deep) act.name = "sleep";
    P.turn = 30;
    P.sit = 1;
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
    P.loaf = 1;
    P.sit = 0;
    P.lean = 4;
    P.eyes = "sleep";
    P.cap = K.Night;
    P.q = -0.07f;
    if (K.Winter && deep) P.prop = "blanket";
    double t0 = Now, zz = Now + 1, dream = Now + Rnd(15, 40);
    float len = Rnd(25, 70);
    while (deep || Now - t0 < len) {
      P.q = -0.07f + 0.045f * Sin2((Now - t0) * 1.5);
      if (Now > zz) {
        zz = Now + 1.9;
        V h = OnBody(6, -9);
        K.Zed(this, h.x, h.y);
      }
      if (Now > dream) {
        dream = Now + Rnd(25, 70);
        if (Chance(0.6)) {
          SayV("nap.mumble", 2);
          P.a1 = 0.7f;
          yield return 0.3f;
          P.a1 = 0;
        } else {
          flail = 0.5f;
          dir = -dir;
        }
      }
      yield return null;
    }
    P.prop = null;
    P.eyes = null;
    P.loaf = 0;
    P.lean = 0;
    P.q = 0;
    P.cap = false;
    yield return 0.3f;
    yield return Stretch(true);
  }
  static string GoneText(double gone) {
    double m = Math.Floor(gone / 60);
    return m < 50 ? m + " minutes" : m < 90 ? "an hour" : m < 150 ? "2 hours" : Math.Round(m / 60) + " hours";
  }
  public IEnumerator WakeUp(double gone) {
    bool inside = surf == "inside";
    K.homeSleep = false;
    P.cap = false;
    if (inside) {
      yield return ComeOut();
    } else {
      P.loaf = 1;
      P.eyes = "sleepy";
      yield return 0.5f;
      P.loaf = 0;
      P.sit = 1;
      yield return 0.5f;
      P.sit = 0;
    }
    P.eyes = "big";
    if (gone > 600 && K.Ready("welcome", 1200)) {
      K.Used("welcome");
      K.Bang(this);
      Hop(20);
      while (surf == "air") yield return null;
      if (surf == "ground" && Math.Abs(K.cur.X - X) > 160 * s) yield return Go(K.cur.X, "run", 100 * s);
      P.eyes = "happy";
      P.blush = true;
      SayV("wake.long", 1, null, GoneText(gone));
      K.Hearts(this, 3);
      yield return Wave(1.4);
      P.blush = false;
      P.eyes = null;
      if (K.LifeOn) Li.Feel(0.15, 0.004);
    } else {
      P.eyes = null;
      yield return Stretch(true);
    }
  }

  // ================= Claude, timers =================
  public IEnumerator Alert(bool first) {
    if (surf == "inside") yield return ComeOut();
    if (!OnSurf) yield break;
    string n = K.SessionName("needs");
    P.loaf = P.sit = P.dangle = 0;
    P.eyes = "big";
    P.turn = 0;
    if (first) {
      K.Bang(this);
      K.Out.Enqueue("log alert");
    }
    if (first) {
      P.hip = 1.5f;
      P.q = -0.16f;
      P.a0 = P.a1 = -0.6f;
      yield return 0.12f;
      P.hip = 3;
      P.q = 0;
      P.a0 = P.a1 = 2.4f;
      Hop(38);
      while (surf == "air") yield return null;
      P.a0 = P.a1 = 0.5f;
      if (surf == "ground" && mon.scr.Contains((int)K.cur.X, (int)K.cur.Y) && Math.Abs(K.cur.X - X) > 190 * s) {
        float to = K.cur.X - Math.Sign(K.cur.X - X) * 100 * s;
        if (Math.Abs(to - X) > 560 * s) to = X + Math.Sign(to - X) * 560 * s;
        yield return Go(to, "run");
      }
      P.turn = 0;
      P.eyes = "big";
      SayV(n == null ? "alert.any" : "alert.name", 1, null, "\u201c" + n + "\u201d");
      for (int i = 0; i < 3; i++) {
        yield return For(0.5, delegate(float k) {
          P.a0 = 1.5f + 0.8f * Sin2(k * 14);
          P.a1 = 1.5f - 0.8f * Sin2(k * 14);
        });
        if (i < 2) {
          Hop(15);
          while (surf == "air") yield return null;
        }
      }
    } else {
      P.turn = 20;
      yield return Wave(0.7);
      SayV(n == null ? "alert.still.any" : "alert.still.name", 1, null, "\u201c" + n + "\u201d");
      yield return 0.9f;
    }
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.3f;
  }
  public IEnumerator RingAct() {
    if (surf == "inside") yield return ComeOut();
    if (!OnSurf) yield break;
    PetTimer tm = K.ringing;
    P.loaf = P.sit = P.dangle = 0;
    K.Bang(this);
    if (surf == "ground" && Fresh && !K.FullFront && Math.Abs(K.cur.X - X) > 220 * s) {
      P.h1 = "clock";
      P.amt = 1;
      P.a1 = 1.8f;
      yield return Go(K.cur.X, "run", 110 * s);
    }
    P.turn = 0;
    double say = 0;
    double t0 = Now;
    while (K.RingingTimer && Now - t0 < 60) {
      P.eyes = "big";
      P.h1 = "clock";
      P.amt = 1;
      P.a1 = 2 + 0.2f * Sin2(Now * 40);
      P.a0 = 1;
      P.lean = 3 * Sin2(Now * 24);
      if (Now > say) {
        say = Now + 6;
        SayV(tm != null && tm.name != "" ? "ring.name" : "ring.any", 1, null, tm == null ? null : tm.name);
        if (OnSurf) Hop(16);
        V h = Hand(1);
        PFx r = K.Fx("ring", h.x, h.y - 3 * u);
        r.life = 0.7f;
      }
      yield return null;
    }
    K.StopRing();
    P.h1 = null;
    P.a0 = P.a1 = 0;
    P.lean = 0;
    P.eyes = null;
    yield return 0.3f;
  }
  public IEnumerator WindClock(string line) {
    if (surf == "inside") yield return ComeOut();
    P.sit = P.loaf = P.dangle = 0;
    P.turn = 22;
    P.h1 = "clock";
    P.a1 = 1;
    P.f1 = 2;
    P.eyes = null;
    P.ly = 0.4f;
    Say(line);
    yield return For(1.2, delegate(float k) {
      P.a0 = 0.8f;
      P.f0 = 3 + 0.8f * Sin2(k * 30);
      P.lean = 2 * Sin2(k * 30);
    });
    P.eyes = "happy";
    P.a1 = 1.8f;
    P.f0 = P.a0 = 0;
    yield return 0.8f;
    P.h1 = null;
    P.a1 = P.f1 = 0;
    P.eyes = null;
  }

  // ================= the mouse =================
  public IEnumerator Watch(float sec) {
    double end = Now + sec;
    P.eyes = "big";
    while (Now < end) {
      LookCursor(true);
      P.hip = 3.2f;
      P.lean = 2;
      if (!K.CursorNear(this, 520 * s)) break;
      yield return null;
    }
    P.hip = 3;
    P.lean = 0;
    P.eyes = null;
    yield return 0.2f;
  }
  public IEnumerator Chase() {
    double t0 = Now;
    Walkish();
    P.eyes = "big";
    if (Chance(0.4)) SayV("mouse.chase");
    while (Now - t0 < 7 && OnSurf) {
      if (!K.Reach(this, K.cur, 760 * s, 430 * s) || K.W.Buttons()) break;
      float dx = K.cur.X - X;
      SetGait(Math.Abs(dx) > 140 * s ? "run" : "trot");
      goalX = Room(K.cur.X);
      P.lx = Cl(dx / (90 * s), -1, 1);
      P.ly = Cl((K.cur.Y - Centre.y) / (150 * s), -1, 1);
      if (Now - K.curMovedAt > 0.45 && Now - t0 > 0.8) {
        goalX = float.NaN;
        if (K.Reach(this, K.cur, 230 * s, 180 * s) && Chance(0.65)) {
          yield return Pounce(false);
          yield break;
        }
        break;
      }
      yield return null;
    }
    goalX = float.NaN;
    P.eyes = null;
    if (OnSurf) {
      yield return 0.25f;
      P.turn = 10;
      P.mouth = "open";
      yield return For(1.0, delegate(float k) { P.q = 0.05f * Sin2(k * 34); });
      P.mouth = null;
      P.q = 0;
      if (Chance(0.5)) SayV("mouse.fast", 2);
      yield return 0.6f;
    }
  }
  // creeps up on the mouse, wiggles, leaps. grab = catches it and drags it off a little way
  public IEnumerator Pounce(bool grab) {
    P.eyes = "big";
    float gap = Math.Abs(K.cur.X - X), stop = 105 * s;
    if (gap > stop + 30 * s) {
      double t1 = Now;
      Walkish();
      P.hip = 1.9f;
      P.q = -0.06f;
      SetGait(gap > 300 * s ? "trot" : "sneak");
      goalV = Math.Max(goalV, 40 * s);
      goalX = Room(K.cur.X - Math.Sign(K.cur.X - X) * stop);
      while (!float.IsNaN(goalX) && OnSurf && Now - t1 < 9) {
        LookCursor(false);
        if (Now - K.curMovedAt < 0.2 && Now - t1 > 0.5) {
          if (grab || Chance(0.02)) {
            goalX = float.NaN;
            break;
          }
        }
        if (Math.Abs(K.cur.X - X) < stop + 6 * s) goalX = float.NaN;
        yield return null;
      }
      goalX = float.NaN;
      P.hip = 3;
      P.q = 0;
    }
    if (!OnSurf || !K.Reach(this, K.cur, 320 * s, 190 * s)) {
      P.eyes = null;
      yield return 0.3f;
      yield break;
    }
    // the wiggle
    dir = K.cur.X > X ? 1 : -1;
    P.turn = 52;
    P.hip = 1.3f;
    P.q = -0.14f;
    P.lean = 7;
    P.f0 = P.f1 = -1;
    double t0 = Now;
    while (Now - t0 < 0.8) {
      LookCursor(false);
      P.bx = 0.75f * Sin2((Now - t0) * 24) * Ease((float)(Now - t0) * 3);
      yield return null;
    }
    P.bx = 0;
    if (grab && !K.GrabTime) grab = false;
    PointF at = K.cur;
    K.pounces++;
    Log(grab ? "pounce+grab" : "pounce");
    float handH = 13.5f * u, apex = Math.Max(14 * s, Y - at.Y - handH), T1 = (float)Math.Sqrt(2 * apex / G(s));
    P.hip = 3;
    P.q = 0;
    P.lean = 0;
    P.a0 = P.a1 = 2.4f;
    P.f0 = P.f1 = 1;
    q.v += 8;
    K.Dust(X, Y, 4, s);
    float land0 = Y;
    Leap((at.X - dir * 2 * u - X) / T1, -G(s) * T1);
    skipH = IntPtr.Zero;
    t0 = Now;
    bool hit = false;
    while (surf == "air") {
      float e = (float)(Now - t0);
      P.tuck = e < T1 * 0.6f ? 0 : 0.6f;
      if (!hit && e >= T1 * 0.94f && e < T1 * 1.4f) {
        hit = Math.Abs(K.cur.X - X) < 9 * u && Math.Abs(K.cur.Y - (Y - handH)) < 10 * u;
        if (hit) {
          VX *= 0.35f;
          if (grab && K.TakeCursor(this)) {
          } else {
            grab = false;
            K.Spark(K.cur.X, K.cur.Y, 6);
          }
        }
      }
      if (hit && grab && K.holdingCursor) {
        V h = Hand(1);
        K.HoldCursorAt(h.x, h.y - 2 * s);
      }
      yield return null;
    }
    P.tuck = 0;
    if (hit && grab && K.holdingCursor) {
      act.name = "grab";
      act.prio = 2;
      yield return DragMouse();
      yield break;
    }
    P.a0 = P.a1 = 0.6f;
    P.f0 = P.f1 = 0;
    yield return 0.2f;
    P.a0 = P.a1 = 0;
    if (hit) {
      P.eyes = "happy";
      SayV("mouse.got");
      yield return 0.9f;
    } else {
      P.eyes = "sad";
      SayV("mouse.miss");
      yield return 1;
    }
    P.eyes = null;
  }
  IEnumerator DragMouse() {
    SayV("mouse.mine", 1);
    if (K.LifeOn) {
      Li.Bump("grabs", 1);
      Li.Nature("mischief", 0.01);
    }
    int back = X - SurfMin() > SurfMax() - X ? -1 : 1;
    float dist = Rnd(130, 240) * s;
    dir = -back;
    backwards = true;
    P.turn = 50;
    P.eyes = "happy";
    SetGait("trot");
    goalV = 78 * s;
    goalX = Room(X + back * dist);
    double t0 = Now;
    while (K.holdingCursor && Now - t0 < 4.2 && OnSurf && !float.IsNaN(goalX)) {
      float tug = Sin2((Now - t0) * 11);
      P.lean = -11 - 3 * tug;
      P.a0 = P.a1 = 1.5f;
      P.f0 = P.f1 = 2.6f;
      V h = Hand(1);
      K.HoldCursorAt(h.x + dir * 1.5f * u, h.y - 1.5f * u);
      if (Chance(0.05)) K.Puff(X + dir * 4 * u, Y, dir, s);
      yield return null;
    }
    bool pulled = !K.holdingCursor;
    K.LetGoOfCursor(this, "done");
    goalX = float.NaN;
    backwards = false;
    if (pulled) {
      q.v += 5;
      P.lean = -16;
      P.eyes = "big";
      P.a0 = P.a1 = 1.6f;
      P.f0 = P.f1 = 0;
      VX = back * 90 * s;
      SayV("mouse.hey");
      yield return 0.5f;
      P.lean = 0;
      P.a0 = P.a1 = 0;
      yield return 0.8f;
    } else {
      P.lean = 0;
      P.a0 = P.a1 = 0;
      P.f0 = P.f1 = 0;
      yield return 0.2f;
      SayV("mouse.back");
      yield return Hops(1, 12);
      yield return 0.5f;
    }
    P.eyes = null;
  }
  // the mouse makes a good wall to lean on, until it moves
  public IEnumerator LeanOn() {
    float side = K.cur.X > X ? 1 : -1, wx = K.cur.X;
    yield return Go(wx - side * 9 * u, "walk");
    if (!OnSurf || Math.Abs(K.cur.X - wx) > 6) yield break;
    dir = (int)side;
    P.turn = 22;
    P.on1 = true;
    P.w1 = new PointF(K.cur.X, Math.Max(K.cur.Y, Y - 12 * u));
    P.lean = 9;
    P.a0 = -0.5f;
    P.eyes = null;
    yield return 0.5f;
    P.eyes = "cool";
    SayV("mouse.lean", 2);
    double t0 = Now, stay = Rnd(20, 45);
    while (Now - t0 < stay) {
      if (Math.Abs(K.cur.X - wx) > 5 || K.W.Buttons()) {
        P.on1 = false;
        P.eyes = "big";
        q.v += 3;
        P.lean = 24;
        flail = 1;
        P.a0 = P.a1 = 2;
        yield return 0.22f;
        if (Chance(0.5)) {
          yield return Trip();
        } else {
          VX = dir * 90 * s;
          yield return 0.3f;
          P.lean = -6;
          P.a0 = P.a1 = 1;
          yield return 0.3f;
          P.lean = 0;
          P.a0 = P.a1 = 0;
          SayV("mouse.rude");
          yield return 0.9f;
        }
        P.eyes = null;
        yield break;
      }
      yield return null;
    }
    P.on1 = false;
    P.lean = 0;
    P.a0 = 0;
    P.eyes = null;
    yield return 0.4f;
  }

  // ================= reading along while the owner types =================
  public IEnumerator ReadAlong() {
    if (surf == "inside") yield return ComeOut();
    double lastType = Now, t0 = Now;
    bool there = false;
    PointF tgt = K.TypingSpot();
    IntPtr fg;
    RectangleF fr;
    if (surf == "ground" && tgt.Y < mon.ground - 330 * s && K.C.climbWindows && K.W.Foreground(out fg, out fr)
        && K.FindPlat(fg) != null && tgt.Y - fr.Top < 420 * s && Chance(0.5)) {
      Way w = K.WayUp(this, fg, tgt.X);
      if (w != null) {
        act.prio = 2;
        yield return GoUp(w);
        act.prio = 1;
        if (surf != "win") yield break;
      }
    }
    while (Now - t0 < 90 && OnSurf) {
      if (K.Typing) lastType = Now;
      if (Now - lastType > 8) break;
      tgt = K.TypingSpot();
      float want = K.BesideBar(this, tgt.X + (tgt.X > X ? -1 : 1) * 70 * s);
      if (!there || Math.Abs(tgt.X - X) > 220 * s) {
        yield return Go(want, Math.Abs(want - X) > 240 * s ? "run" : "walk");
        if (!there && K.Steady && Chance(0.8)) SayV("read.start", 2);
        there = true;
      }
      double t1 = Now;
      while (Now - t1 < 1.2) {
        tgt = K.TypingSpot();
        LookAt(tgt.X, tgt.Y, true);
        float rate = K.TypingRate();
        P.hip = 3.2f;
        P.lean = 3 + 1.6f * Sin2(Now * 4.4);
        P.eyes = rate > 7 ? "big" : null;
        P.sweat = rate > 8;
        if (rate > 7.5f && K.Steady && K.Ready("saySpeed", 240)) {
          K.Used("saySpeed");
          SayV("read.fast", 2);
        }
        yield return null;
      }
    }
    P.sweat = false;
    P.hip = 3;
    P.lean = 0;
    P.eyes = "happy";
    if (OnSurf && there && Chance(0.6)) SayV("read.done", 2);
    yield return 0.9f;
    P.eyes = null;
  }

  // ================= windows =================
  public IEnumerator GoUp(Way w) { return GoUp(w, true); }
  public IEnumerator GoUp(Way w, bool rides) {
    // clawd_pet_travel.cs
    if (surf != "ground") yield break;
    Goal by = null;
    string ride1 = rides ? K.RideUp(this, w, out by) : null;
    K.WayDone(ride1 != null ? "ride" : w.how);
    if (ride1 != null) {
      yield return Ride(ride1, by, float.NaN);
      if (surf == "win") {
        K.perchedAt = Now;
        act.prio = 1;
        if (w.goOn && !float.IsNaN(w.x) && winH == w.h) yield return Go(w.x, "walk");
      }
      yield break;
    }
    yield return Go(w.stand, Math.Abs(w.stand - X) > 260 * s ? "trot" : "walk");
    if (surf != "ground" || Math.Abs(X - w.stand) > 4 * u) yield break;
    act.prio = 2;
    aim = w.h;
    bool bar = BarEye.IsBar(w.h);
    Log("way " + w.how + (bar ? " (bar)" : ""));
    K.ropes += w.how == "rope" ? 1 : 0;
    float y0 = Y;
    if (w.how == "jump") {
      RectangleF r;
      bool gone;
      if (K.W.WinRect(w.h, out r, out gone) && !gone) {
        float inn = 9 * u + (bar && K.Bar != null ? 0.5f * K.Bar.rad : 0), tx = w.side == 0 ? w.x
            : (w.side < 0 ? r.Left + inn : r.Right - inn);
        yield return JumpTo(tx, r.Top, (bar ? 40 : 26) * s);
        if (surf == "win" && K.LifeOn) {
          Li.Bump("climbs", 1);
          Li.Note("climb", "", Li.Today("climbs"), who);
        }
      }
    } else if (w.how == "grab") yield return JumpGrab(w.h, w.side);
    else if (w.how == "climb") yield return ClimbWall(w.h, w.side);
    else yield return RopeUp(w.h, w.x);
    aim = IntPtr.Zero;
    if (surf == "win") {
      K.perchedAt = Now;
      act.prio = 1;
      P.eyes = null;
      if (y0 - Y > 420 * s && Chance(0.7)) {
        yield return 0.2f;
        P.turn = 0;
        P.a0 = P.a1 = 2;
        P.eyes = "happy";
        SayV("window.top");
        yield return 1;
        P.a0 = P.a1 = 0;
        P.eyes = null;
      } else if (Chance(0.3)) {
        P.a1 = 1.4f;
        P.f1 = 1.4f;
        P.eyes = "closed";
        yield return 0.6f;
        P.a1 = P.f1 = 0;
        P.eyes = null;
      }
      if (w.goOn && !float.IsNaN(w.x)) yield return Go(w.x, "walk");
    }
  }
  public IEnumerator GetDown() {
    if (surf != "win") yield break;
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
    if (Atop) {
      d = Bx.WayDown(this);
      if (d == 0) {
        yield return WaitDown(6);
        yield break;
      }
    }
    act.prio = 2;
    if (drop > 170 * s && Chance(0.45)) yield return Float(d);
    else yield return HopDown(d);
    justLanded = false;
    if (surf == "ground" && drop > 480 * s && landedFell > 400 * s && Chance(0.6)) yield return Recover(0);
    yield return 0.2f;
  }
  public V RodTip() { return Hand(1) + new V(dir * 8 * u, -7 * u); }

  // ================= the place below the screen below =================
  public IEnumerator WaveDown() {
    P.eyes = null;
    if (surf == "ground" && Math.Abs(X - K.X0) > 40 * s && Math.Abs(X - K.X0) < 420 * s)
      yield return Go(K.X0, "trot", 20 * s);
    dir = K.X0 >= X ? 1 : -1;
    P.turn = 22;
    P.ly = 1;
    P.lean = 8;
    yield return 0.4f;
    SayV("deck.hello");
    double t0 = Now;
    while (Now - t0 < 1.5) {
      P.a1 = 1.7f + 0.6f * Sin2(Now * 14);
      yield return null;
    }
    P.a1 = 0;
    P.lean = 0;
    P.ly = 0;
    yield return 0.3f;
  }

  // ================= finding, keeping, remembering =================
  // looks at it, holds it up high, keeps it
  public IEnumerator Show(Treasure tr, bool fromDeck) {
    if (tr == null || !OnSurf) yield break;
    string it = "t:" + tr.id;
    P.sit = P.loaf = P.dangle = 0;
    P.turn = 26;
    P.h1 = it;
    P.a1 = 0.8f;
    P.f1 = 3;
    P.ly = 0.3f;
    P.lx = dir;
    P.eyes = "big";
    bool nw = K.LifeOn ? Li.Find(tr.id) : true;
    yield return 0.9f;
    P.h1 = null;
    P.over = it;
    P.turn = 0;
    P.a0 = P.a1 = 2.4f;
    P.f1 = 0;
    P.ly = 0;
    q.v += 5;
    P.eyes = nw ? "star" : "happy";
    V h = Head;
    PFx r = K.Fx("ring", h.x, h.y - 6 * u);
    r.life = 0.7f;
    K.Spark(h.x, h.y - 6 * u, nw ? 10 : 5);
    Say(fromDeck ? "from the basement! " + tr.name : tr.say, nw ? 1 : 0);
    yield return 1.9f;
    if (nw) {
      P.eyes = "happy";
      if (K.LifeOn) {
        Li.Note("found", tr.id, 1, who);
        Li.Feel(0.08, 0);
        Li.Nature("curious", 0.004);
        if (Li.finds.Count % 10 == 0) SayV("find.many", 0, Li.finds.Count);
      }
      yield return 1.0f;
    }
    if (nw && K.HomeOn && K.homeUp && surf == "ground" && Chance(0.75)) {
      yield return CarryHome(it);
      yield break;
    }
    P.over = null;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.4f;
  }
  IEnumerator CarryHome(string it) {
    float hx = K.homeX + (X < K.homeX ? -1 : 1) * 21 * u;
    P.eyes = "happy";
    yield return Carry(hx, it);
    if (surf != "ground") {
      P.over = null;
      P.a0 = P.a1 = 0;
      yield break;
    }
    dir = K.homeX > X ? 1 : -1;
    P.turn = 48;
    P.over = null;
    P.h1 = it;
    P.a1 = 1;
    P.f1 = 3;
    yield return 0.35f;
    P.h1 = null;
    P.f1 = P.a1 = P.a0 = 0;
    K.Spark(K.homeX, K.HomeTop() + 6 * u, 5);
    yield return 0.3f;
    if (Chance(0.5)) SayV("find.keep", 2);
    P.eyes = "happy";
    yield return 1;
    P.eyes = null;
  }
  public IEnumerator Carry(float x, string it) {
    P.over = it;
    P.a0 = P.a1 = 2.4f;
    P.turn = 48;
    SetGait("trot");
    goalV *= 0.8f;
    goalX = Room(x);
    double t0 = Now;
    while (!float.IsNaN(goalX) && OnSurf && Now - t0 < 25) {
      P.over = it;
      P.a0 = P.a1 = 2.4f;
      P.turn = 48;
      yield return null;
    }
  }

  // ================= home =================
  // day 1: drags in a cardboard box
  public IEnumerator MoveIn() {
    float hx = K.homeX;
    int side = hx > (mon.work.Left + mon.work.Right) / 2f ? 1 : -1;
    float edge = side > 0 ? mon.work.Right : mon.work.Left;
    P.turn = 20;
    Say(Pick("I need a place to stay", "now, where do I live?"));
    yield return 1.6f;
    P.eyes = "star";
    Say("wait here");
    yield return 0.8f;
    P.eyes = null;
    freeX = true;
    clipL = mon.work.Left;
    clipR = mon.work.Right;
    try {
      yield return Go(edge + side * 16 * u, "dash");
      if (surf != "ground") yield break;
      yield return 1.0f;
      K.homeNew = false;
      K.homeUp = true;
      K.homeRise = 1;
      dir = -side;
      P.turn = 52;
      X = edge + side * 34 * u;
      hipInit = false;
      SetGait("sneak");
      goalV = 52 * s;
      goalX = hx + side * 20.5f * u;
      double t0 = Now;
      bool said = false;
      while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 14) {
        K.homeX = X - side * 20.5f * u;
        P.hip = 2.2f;
        float push = Sin2(Now * 5);
        P.lean = 13 + 2.5f * push;
        P.a0 = P.a1 = 0.5f;
        P.f0 = P.f1 = 3.4f;
        P.eyes = push > 0.2f ? "strain" : null;
        if (!said && Now - t0 > 1) {
          said = true;
          Say("hnnng");
        }
        if (Chance(0.05)) K.Puff(X, Y, side, s);
        yield return null;
      }
      K.homeX = hx;
    } finally {
      freeX = false;
      clipL = -1e9f;
      clipR = 1e9f;
      K.homeNew = false;
      K.homeUp = true;
    }
    if (K.LifeOn) {
      Li.homeX = hx;
      Li.dirty = true;
    }
    P.hip = 3;
    P.lean = 0;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.eyes = null;
    yield return 0.3f;
    P.a1 = 1.4f;
    P.f1 = 1.5f;
    P.eyes = "closed";
    yield return 0.7f;
    P.a1 = P.f1 = 0;
    P.eyes = "happy";
    P.turn = 10;
    Say("this'll do");
    yield return 1.6f;
    P.eyes = null;
    yield return HopIn();
    yield return 1.4f;
    Say("I live here now");
    yield return 2.2f;
    yield return ComeOut();
  }
  public IEnumerator HopIn() { yield return GoInside(); }
  public IEnumerator GoInside() {
    if (!K.HomeOn || !K.homeUp || surf != "ground") yield break;
    K.homeUse = this;
    float d = X < K.homeX ? 1 : -1;
    if (K.homeLevel == 0) {
      yield return Go(K.homeX - d * 25 * u, Math.Abs(X - K.homeX) > 300 * s ? "trot" : "walk");
      if (surf != "ground") yield break;
      dir = (int)d;
      P.turn = 48;
      P.hip = 1.4f;
      P.q = -0.16f;
      yield return 0.2f;
      P.hip = 3;
      P.q = 0;
      P.a0 = P.a1 = 2;
      float x0 = X;
      double t0 = Now;
      surf = "wall";
      winH = IntPtr.Zero;
      scripted = true;
      q.v += 6;
      while (Now - t0 < 0.56) {
        float k = (float)((Now - t0) / 0.56);
        X = Lerp(x0, K.homeX, k);
        Y = mon.ground - 5 * u * k - 4 * 21 * u * k * (1 - k);
        P.tuck = 0.8f;
        yield return null;
      }
      P.tuck = 0;
    } else {
      yield return Go(K.homeX + K.DoorX(), Math.Abs(X - K.homeX) > 300 * s ? "trot" : "walk");
      if (surf != "ground") yield break;
      P.turn = 0;
      yield return 0.3f;
      K.homeDoor = 1;
      yield return 0.4f;
      P.turn = 175;
      yield return 0.55f;
    }
    surf = "inside";
    scripted = false;
    X = K.homeX + K.DoorX();
    Y = mon.ground - (K.homeLevel == 0 ? 5 * u : 0);
    hipInit = false;
    P.Reset();
    K.homeBump = K.tNow;
    K.homeIn = this;
    if (K.homeLevel > 0) {
      P.turn = 175;
      yaw.Snap(175 * dir);
      yield return For(0.6, delegate(float k) { K.homeDeep = k; });
      K.homeDoor = 0;
    }
    P.turn = 0;
    K.homeDeep = K.homeLevel == 0 ? 0 : 1;
    yield return 0.3f;
  }
  public IEnumerator ComeOut() {
    if (surf != "inside") yield break;
    K.homeSleep = false;
    float d = X > (mon.work.Left + mon.work.Right) / 2f ? -1 : 1;
    K.homeBump = K.tNow;
    if (K.homeLevel == 0) {
      P.eyes = "big";
      P.hip = 1.2f;
      yield return 0.28f;
      P.hip = 3;
      q.v += 5;
      float yb = Y;
      surf = "wall";
      winH = IntPtr.Zero;
      scripted = true;
      dir = (int)d;
      P.turn = 48;
      P.a0 = P.a1 = 2;
      float x0 = X, x1 = Cl(X + d * 27 * u, mon.Min, mon.Max);
      double t0 = Now;
      hipInit = false;
      while (Now - t0 < 0.55) {
        float k = (float)((Now - t0) / 0.55);
        X = Lerp(x0, x1, k);
        Y = Lerp(yb, mon.ground, k) - 4 * 20 * u * k * (1 - k);
        yield return null;
      }
      scripted = false;
    } else {
      K.homeDoor = 1;
      yield return 0.25f;
      P.turn = 0;
      yaw.Snap(0);
      yield return For(0.5, delegate(float k) { K.homeDeep = 1 - k; });
      P.Reset();
    }
    K.homeIn = null;
    K.homeUse = null;
    K.homeDeep = 0;
    surf = "ground";
    Y = mon.ground;
    q.v -= K.homeLevel == 0 ? 7 : 1;
    hip.v -= K.homeLevel == 0 ? 40 : 0;
    hipInit = false;
    if (K.homeLevel == 0) K.Dust(X, Y, 4, s);
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.3f;
    K.homeDoor = 0;
  }
  // the home gets better: planks, hammering, a cloud of dust, done
  public IEnumerator Build() {
    if (surf != "ground") yield break;
    int next = K.homeLevel + 1;
    float side = X < K.homeX ? -1 : 1, hx = K.homeX;
    SayV("build.start");
    yield return Hops(1, 14);
    yield return Go(hx + side * 34 * u, "trot");
    for (int i = 0; i < 3; i++) {
      yield return Carry(hx + side * 60 * u, null);
      P.over = null;
      P.a0 = P.a1 = 0;
      yield return 0.2f;
      yield return Carry(hx + side * 22 * u, "plank");
      if (surf != "ground") yield break;
      P.over = null;
      P.a0 = P.a1 = 0;
      q.v -= 4;
      K.Dust(X - side * 8 * u, Y, 5, s);
      yield return 0.4f;
    }
    dir = hx > X ? 1 : -1;
    P.turn = 50;
    P.h1 = "hammer";
    K.homeWork = 1;
    for (int i = 0; i < 18; i++) {
      P.a1 = 2.4f;
      P.f1 = -0.5f;
      P.lean = -5;
      yield return 0.2f;
      P.a1 = 0.3f;
      P.f1 = 3.6f;
      P.lean = 8;
      yield return 0.1f;
      q.v -= 3;
      K.homeBump = Now;
      V h = Hand(1);
      K.Spark(h.x, h.y, 3);
      PFx c = K.Fx("chip", h.x, h.y);
      c.vx = -dir * Rnd(20, 90) * s;
      c.vy = -Rnd(60, 160) * s;
      c.g = 500 * s;
      c.floor = Y - 2;
      c.col = Ink.H("#C68A4C");
      c.life = 1;
      if (i == 5) {
        P.a1 = 1;
        P.eyes = "x";
        SayV("build.thumb", 1);
        flail = 0.3f;
        yield return 1.4f;
        P.eyes = null;
      }
      if (i == 11) {
        P.a1 = 0.6f;
        P.f1 = 0;
        P.lean = 0;
        P.a0 = 1.6f;
        P.eyes = "closed";
        P.sweat = true;
        yield return 1.8f;
        P.a0 = 0;
        P.eyes = null;
        P.sweat = false;
      }
      yield return 0.07f;
    }
    P.h1 = null;
    P.a1 = P.f1 = P.lean = 0;
    for (int i = 0; i < 16; i++) {
      PFx f = K.Fx("puff", hx + Rnd(-16, 16) * u, Y - Rnd(0, 22) * u);
      f.vx = Rnd(-50, 50) * s;
      f.vy = Rnd(-40, 10) * s;
      f.drag = 2;
      f.life = Rnd(0.6, 1.3);
      f.size = Rnd(1, 2.4);
    }
    K.homeWork = 0;
    K.homeLevel = next;
    K.homeBump = Now;
    if (K.LifeOn) {
      Li.homeLevel = next;
      Li.Note("home", K.HomeName(next), next, who);
      Li.Feel(0.25, 0);
      Li.Save();
    }
    VX = -dir * 60 * s;
    yield return 0.8f;
    P.turn = 20;
    P.eyes = "star";
    P.a0 = P.a1 = 2;
    Say(K.HomeSay(next), 1);
    K.Confetti(hx, K.HomeTop(), 18);
    yield return Hops(2, 20);
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.6f;
  }
  public IEnumerator Water() {
    float px = K.PlantX();
    int d = px > X ? 1 : -1;
    yield return Go(px - d * 14.5f * u, "walk");
    if (surf != "ground") yield break;
    dir = d;
    P.turn = 40;
    yield return Reach();
    P.h1 = "can";
    P.a1 = 1;
    P.f1 = 3;
    yield return 0.8f;
    for (int i = 0; i < 2; i++) {
      double t0 = Now, d1 = i == 0 ? Rnd(4, 5.5) : Rnd(2, 3);
      while (Now - t0 < d1) {
        if (surf != "ground") yield break;
        P.lean = 6 + 2 * Sin2(Now * 3);
        P.ly = 0.4f;
        V h = Hand(1);
        if (Chance(0.6)) {
          PFx f = K.Fx("drop", h.x + dir * 4.5f * u, h.y - 1.5f * u);
          f.vx = dir * Rnd(2, 12) * s;
          f.vy = Rnd(10, 40) * s;
          f.g = 500 * s;
          f.life = 0.24f;
        }
        yield return null;
      }
      // enough? a little more
      P.lean = 9;
      P.ly = 0.7f;
      P.lx = dir * 0.5f;
      yield return Rnd(1.6, 2.4);
      P.lean = 0;
      P.ly = P.lx = 0;
    }
    P.h1 = null;
    P.a1 = P.f1 = 0;
    K.WateredPlant();
    yield return 0.7f;
    P.hip = 1.8f;
    P.lean = 9;
    P.ly = 0.5f;
    yield return Rnd(2.2, 3.4);
    P.lx = dir * 0.6f;
    yield return 0.9f;
    P.lx = 0;
    P.hip = 3;
    P.lean = 0;
    P.ly = 0;
    P.eyes = "happy";
    if (K.LifeOn && Li.plant > 5) SayV("plant.good");
    else Say(K.PlantSay());
    yield return 2.4f;
    P.eyes = null;
    P.turn = 24;
    yield return Rnd(1, 2);
  }

  // ================= music =================
  public IEnumerator Dance(float sec) {
    double end = Now + sec;
    string[] moves = danceTight ? ONSPOT : new string[] { "step", "bounce", "shuffle", "spin", "robot", "nod",
        "wave", "groove" };
    string m = moves[danceSync != 0 ? danceSync % moves.Length : rnd.Next(moves.Length)];
    long bar = -1;
    double note = 0;
    P.eyes = "happy";
    while (Now < end && K.Music) {
      double t = Now;
      float pu = K.BeatPulse(t), ph = (float)K.BeatPhase(t);
      long n = K.BeatCount(t);
      int sd = n % 2 == 0 ? 1 : -1;
      float big = 0.65f + 0.6f * Math.Min(1, K.beatEnv * 1.4f);
      if (n / 8 != bar) {
        bar = n / 8;
        m = moves[danceSync != 0 ? (int)((n / 8 * 5 + danceSync) % moves.Length) : rnd.Next(moves.Length)];
      }
      string mv = K.beatConf >= 0.2f ? m : "groove";
      P.eyes = mv == "robot" ? "cool" : mv == "nod" ? "closed" : "happy";
      P.lean = 0;
      P.f0 = P.f1 = 0;
      P.hip = 3;
      P.dy = 0;
      P.bx = 0;
      switch (mv) {
        case "step":
          P.bx = sd * 1.6f * Ease(ph * 2.4f) - sd * 1.6f * (1 - Ease(ph * 2.4f));
          P.turn = 26;
          if (ph > 0.3f) dir = sd;
          P.q = -0.1f * pu;
          P.hip = 3 - 0.9f * pu;
          P.a0 = sd > 0 ? 1.9f : 0.2f;
          P.a1 = sd > 0 ? 0.2f : 1.9f;
          P.lean = sd * 6;
          break;
        case "bounce":
          P.turn = 0;
          P.dy = 5.2f * big * Sin2(ph * Math.PI);
          P.q = -0.2f * pu + 0.09f * Sin2(ph * Math.PI);
          P.a0 = P.a1 = 1.2f + 1.2f * Sin2(ph * Math.PI);
          break;
        case "shuffle":
          P.turn = 44;
          dir = (n / 4) % 2 == 0 ? 1 : -1;
          P.bx = 2.2f * Sin2(Math.PI * (n + Ease(ph))) ;
          P.dy = 1.1f * Math.Abs(Sin2(ph * Math.PI * 2));
          P.f0 = 2 * Sin2(Math.PI * (n + ph));
          P.f1 = -P.f0;
          P.a0 = P.a1 = 0.7f;
          break;
        case "spin":
          P.turn = (float)((n % 4) * 90 + 90 * Ease(ph * 1.6f));
          if (P.turn > 180) P.turn -= 360;
          dir = 1;
          P.dy = 1.6f * pu;
          P.a0 = P.a1 = 1.4f;
          break;
        case "robot":
          {
            P.turn = new float[] { 0, 40, 0, -40 }[n % 4];
            dir = 1;
            float[] a = { 2.2f, 0, 2.2f, 0 }, b = { 0, 2.2f, 2.2f, 0 };
            P.a0 = a[n % 4];
            P.a1 = b[n % 4];
            P.q = -0.05f * pu;
            break;
          }
        case "nod":
          P.turn = 38;
          P.lean = 17 * pu;
          P.hip = 3 - 0.7f * pu;
          P.a0 = P.a1 = 0.4f;
          break;
        case "wave":
          P.turn = 0;
          P.a0 = 1.2f + 1.1f * Sin2(2 * Math.PI * ph + Math.PI * n);
          P.a1 = 1.2f - 1.1f * Sin2(2 * Math.PI * ph + Math.PI * n);
          P.bx = 1.1f * Sin2(Math.PI * (n + ph));
          P.lean = 6 * Sin2(Math.PI * (n + ph));
          P.hip = 3 - 0.5f * pu;
          break;
        default:
          P.turn = 14;
          P.lean = 7 * Sin2(Math.PI * (n + ph));
          P.bx = 0.9f * Sin2(Math.PI * (n + ph));
          P.hip = 3 - 0.7f * pu;
          P.a0 = 0.6f + 0.6f * Sin2(Math.PI * (n + ph));
          P.a1 = 0.6f - 0.6f * Sin2(Math.PI * (n + ph));
          break;
      }
      if (t > note) {
        note = t + Rnd(0.5, 1.0);
        V h = Head;
        PFx f = K.Fx("note", h.x + Rnd(-16, 16) * s, h.y - 4 * s);
        f.vx = Rnd(-12, 12) * s;
        f.vy = -Rnd(24, 40) * s;
        f.life = 1.5f;
        f.col = Ink.H(new string[] { "#FFD25A", "#FF8FB1", "#8CE0FF" }[rnd.Next(3)]);
      }
      yield return null;
    }
    if (K.LifeOn) {
      Li.Bump("dances", 1);
      Li.Feel(0.04, 0);
    }
    P.dy = P.bx = P.lean = P.q = 0;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.hip = 3;
    P.eyes = null;
    dir = 1;
    P.turn = 0;
    yield return 0.3f;
  }

  // ================= weather, seasons, play =================
  // Christmas: brings a present, and there really is something inside
  public IEnumerator Gift() {
    if (surf != "ground") yield break;
    float to = Fresh ? Cl(K.cur.X, mon.Min + 60 * s, mon.Max - 60 * s)
        : Room(X + (X > (SurfMin() + SurfMax()) / 2 ? -1 : 1) * 300 * s);
    P.eyes = "happy";
    if (K.HomeOn && K.homeUp && Math.Abs(K.homeX - X) < 700 * s) {
      yield return Go(K.homeX + (X < K.homeX ? -1 : 1) * 24 * u, "trot");
    } else {
      P.turn = 130;
      yield return 0.8f;
    }
    if (surf != "ground") yield break;
    q.v += 4;
    SayV("xgift.make");
    yield return Carry(to, "present");
    if (surf != "ground") {
      P.over = null;
      yield break;
    }
    P.turn = 20;
    yield return 0.3f;
    P.hip = 1.5f;
    P.lean = 8;
    P.over = null;
    P.a0 = P.a1 = 0;
    Toy g = K.AddToy("present", X + dir * 15 * u, Y);
    g.life = 60;
    q.v -= 3;
    yield return 0.4f;
    P.hip = 3;
    P.lean = 0;
    P.a1 = 1.2f;
    P.f1 = 2;
    P.eyes = "happy";
    SayV("xgift.for", 1);
    K.Hearts(this, 2);
    yield return 1.8f;
    P.a1 = P.f1 = 0;
    P.eyes = "big";
    double t0 = Now;
    while (Now - t0 < 5 && Math.Abs(K.cur.X - g.x) > 60 * s) {
      LookCursor(false);
      if (Now - t0 > 2.4 && Now - t0 < 2.45) SayV("xgift.open");
      yield return null;
    }
    dir = g.x > X ? 1 : -1;
    P.turn = 44;
    P.a1 = 0.6f;
    P.f1 = 3;
    g.shake = 1;
    yield return 0.9f;
    g.life = 0;
    K.Confetti(g.x, Y - 10 * u, 26);
    PFx r = K.Fx("ring", g.x, Y - 8 * u);
    r.life = 0.6f;
    q.v += 5;
    P.a1 = P.f1 = 0;
    P.eyes = "star";
    string[] x = { "cane", "bauble", "ginger", "flake", "bell", "mitten" };
    Treasure tr = null;
    foreach (string i in x)
      if (!K.LifeOn || !Li.Has(i)) {
        tr = Treasure.Get(i);
        break;
      }
    if (tr == null) tr = Treasure.Get(x[rnd.Next(6)]);
    yield return 0.5f;
    yield return Show(tr, false);
    SayV("xgift.wish", 1);
    yield return 1.6f;
    Bump("gifts");
  }
  // rolls two balls of snow, gives him a face, steps back, puts the nose straight. He stands there for half an hour or so
  public IEnumerator Snowman() {
    if (surf != "ground") yield break;
    float lo = SurfMin(), hi = SurfMax();
    int d = ToMiddle;
    dir = d;
    P.turn = 40;
    SayV("snowman.start");
    yield return 1.8f;
    for (int i = 0; i < 3; i++) {
      P.hip = 1.5f;
      P.lean = 10;
      P.a0 = P.a1 = 0.3f;
      P.f0 = P.f1 = 3;
      yield return 0.4f;
      P.f0 = P.f1 = 1.4f;
      K.Dust(X + d * 9 * u, Y, 2, s);
      yield return 0.35f;
    }
    P.hip = 3;
    P.lean = 0;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    if (surf != "ground") yield break;
    Toy b = K.AddToy("snowball", X + d * 8 * u, Y);
    b.size = 1.2f;
    b.life = 3600;
    b.rest = true;
    for (int part = 0; part < 2; part++) {
      Walkish();
      SetGait("walk");
      goalX = Cl(X + d * 230 * s, lo + 20 * u, hi - 20 * u);
      double t0 = Now;
      while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 14) {
        b.size = Math.Min(6.2f, b.size + Math.Abs(VX) / s * K.dtNow * 0.0165f);
        b.x = X + d * (6.5f + b.size) * u;
        b.rot += VX * K.dtNow / (b.size * u) * 57.3f;
        P.hip = 2.5f;
        P.lean = 9;
        P.a0 = P.a1 = 0.4f;
        P.f0 = P.f1 = 3.2f;
        yield return null;
      }
      goalX = float.NaN;
      if (surf != "ground") {
        b.life = 0;
        yield break;
      }
      // heavy, that
      if (part == 0) {
        P.lean = 0;
        P.hip = 3;
        P.a0 = P.f0 = P.f1 = 0;
        P.a1 = 1.6f;
        P.eyes = "closed";
        yield return For(1.8, delegate(float k) { P.q = 0.04f * Sin2(k * 20); });
        P.q = 0;
        P.a1 = 0;
        P.eyes = null;
        yield return 0.4f;
        if (surf != "ground") {
          b.life = 0;
          yield break;
        }
      }
    }
    b.kind = "snowman";
    b.stage = 1;
    b.rot = 0;
    P.lean = 0;
    P.hip = 3;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    q.v -= 3;
    yield return 0.8f;
    dir = -d;
    yield return Go(X - d * 90 * s, "walk");
    if (surf != "ground") {
      b.life = 0;
      yield break;
    }
    P.turn = 40;
    for (int i = 0; i < 2; i++) {
      P.hip = 1.5f;
      P.lean = 10;
      P.f0 = P.f1 = 3;
      yield return 0.45f;
      P.f0 = P.f1 = 1.4f;
      yield return 0.35f;
    }
    P.f0 = P.f1 = 0;
    P.hip = 3;
    P.lean = 0;
    yield return Carry(b.x - d * 13 * u, "snow");
    if (surf != "ground") {
      b.life = 0;
      yield break;
    }
    dir = d;
    P.hip = 1.6f;
    yield return 0.3f;
    P.hip = 3;
    Hop(30);
    yield return 0.22f;
    P.over = null;
    b.stage = 2;
    P.a0 = P.a1 = 1;
    while (surf == "air") yield return null;
    K.Spark(b.x, Y - 14 * u, 5, Color.White);
    P.a0 = P.a1 = 0;
    yield return 1.2f;
    if (surf != "ground") {
      b.life = 420;
      yield break;
    }
    yield return Reach();
    P.turn = 44;
    P.h1 = "carrot";
    P.a1 = 1.2f;
    P.f1 = 1.5f;
    yield return 0.9f;
    P.a1 = 1.6f;
    P.f1 = 3;
    yield return 0.6f;
    P.h1 = null;
    b.stage = 3;
    q.v += 2;
    yield return 0.7f;
    P.a1 = P.f1 = 0;
    // no, a bit more to the left. And eyes
    yield return Go(X - d * 26 * u, "walk");
    if (surf != "ground") yield break;
    dir = d;
    P.turn = 36;
    P.lean = -4;
    yield return 1.2f;
    P.lean = 7;
    P.eyes = "sly";
    yield return 1.4f;
    P.lean = 0;
    P.eyes = null;
    yield return Go(b.x - d * 13 * u, "walk");
    if (surf != "ground") yield break;
    dir = d;
    P.turn = 44;
    P.a1 = 1.9f;
    P.f1 = 3;
    yield return 0.4f;
    q.v += 1;
    P.f1 = 2.4f;
    yield return 0.5f;
    b.stage = 4;
    P.a1 = P.f1 = 0;
    yield return 0.6f;
    // from here on he stays until the owner throws him away (clawd_pet_made.cs)
    P.turn = 12;
    P.eyes = "happy";
    SayV("snowman.end");
    K.Hearts(this, 2);
    yield return Hops(2, 18);
    yield return 1.6f;
    P.eyes = null;
    Bump("snowmen");
    if (!K.toys.Contains(b)) yield break;
    Work w = Bx.gal.Make(this, "snowman", "", "", (int)Math.Round(b.size * 10), b.x, Y, 1);
    K.toys.Remove(b);
    Bx.gal.Take(w, this, "push");
    yield return HangUp(w);
  }
}

class Way {
  public IntPtr h;
  public string how;
  public int side;
  public float stand, x;
  public bool goOn;
}

partial class PetBrain {
  public PointF TypingSpot() {
    RectangleF bx;
    if (ClaudeFront && BarNow(out bx)) return new PointF(bx.X + bx.Width / 2, bx.Y + bx.Height / 2);
    if (tNow - caretGoodAt < 3 && scr.Contains((int)caret.X, (int)caret.Y)) return new PointF(caret.X, caret.Y);
    IntPtr h;
    RectangleF r;
    if (W.Foreground(out h, out r) && r.Width > 50) return new PointF(r.X + r.Width / 2, r.Bottom - 70 * s);
    return new PointF(A.X, A.Y - 200);
  }

  // the best way up to a window top (want = Zero: any good one): a jump, a jump and a pull-up, climbing its side, or the rope
  public Way WayUp(Buddy b, IntPtr want, float wantX) {
    if (b.surf != "ground" || !C.climbWindows && !BarEye.IsBar(want)) return null;
    Way best = null;
    float bs = -1e9f;
    IntPtr fg;
    RectangleF fr;
    W.Foreground(out fg, out fr);
    foreach (Plat p in plats) {
      if (Movie.Ours(p.w.h)) continue;
      bool bar = p.w.bar;
      if (want != IntPtr.Zero && p.w.h != want || want == IntPtr.Zero && bar || p.mon != b.mon && bar) continue;
      RectangleF r = p.w.r;
      int z = ZOf(p.w.h);
      float rise = groundY - r.Top, gap = groundY - r.Bottom, bonus = (p.w.h == fg ? 260 : 0) + Rnd(0, 260);
      foreach (int side in new int[] { -1, 1 }) {
        float wall = side < 0 ? r.Left : r.Right, stand = wall + side * 11.5f * u, inX =
            wall - side * (9 * u + (bar ? 0.5f * p.w.rad : 0));
        if (stand < GroundMin() || stand > GroundMax() || SpanAt(p, inX) == null) continue;
        string how = rise <= (bar ? 110 : 88) * s ? "jump" : rise <= (bar ? 175 : 170) * s ? "grab" : gap <= 120 * s
            && !bar ? "climb" : null;
        if (how == null) continue;
        // the side it climbs must not be behind another window
        bool clear = true;
        for (float yy = r.Top + 6; yy < Math.Min(r.Bottom, groundY) && clear; yy += 24)
          if (Covered(wall + side * 4, yy, z)) clear = false;
        if (!clear) continue;
        float sc = 1000 + bonus - Math.Abs(stand - b.X) / s * 0.6f;
        if (!float.IsNaN(wantX)) sc -= Math.Abs(wantX - inX) / s * 0.5f;
        if (sc > bs) {
          bs = sc;
          best = new Way();
          best.h = p.w.h;
          best.how = how;
          best.side = side;
          best.stand = stand;
          best.x = wantX;
          best.goOn = !float.IsNaN(wantX);
        }
      }
      if (rise > (bar ? 175 : 150) * s) {
        float[] sp = p.spans[rnd.Next(p.spans.Count)];
        float a = Math.Max(sp[0] + 2 * u, GroundMin()), c = Math.Min(sp[1] - 2 * u, GroundMax());
        if (c > a) {
          float x = float.IsNaN(wantX) ? Cl(b.X + Rnd(-120, 120) * s, a, c) : Cl(wantX, a, c);
          float sc = 760 + bonus - Math.Abs(x - b.X) / s * 0.6f;
          if (sc > bs) {
            bs = sc;
            best = new Way();
            best.h = p.w.h;
            best.how = "rope";
            best.stand = x;
            best.x = x;
          }
        }
      }
    }
    return best;
  }

  // something it hasn't found yet, if it can; how: 0 = on the floor, 1 = fished up
  public Treasure NewFind(int how) {
    List<Treasure> l = new List<Treasure>();
    double sum = 0;
    List<double> ws = new List<double>();
    foreach (Treasure t in Treasure.All) {
      if (t.rare < 1 || (t.id == "bug")) continue;
      double w = t.rare == 1 ? 10 : t.rare == 2 ? 4 : 1;
      if (LifeOn && Life.Has(t.id)) w *= 0.12;
      l.Add(t);
      ws.Add(w);
      sum += w;
    }
    double r = rnd.NextDouble() * sum;
    for (int i = 0; i < l.Count; i++) {
      r -= ws[i];
      if (r <= 0) return l[i];
    }
    return l[0];
  }

  // ---------- choosing what to do next ----------
  public string forceNext;
  // an act is over: what he wore for it is gone, and the place where the owner put him down counts (clawd_pet_calm.cs)
  void Ended(Buddy b, Act a) {
    b.costume = null;
    if (a.name == "thrown") PutDown(b, b.throwSp);
  }
  // Nothing is going on: is something waiting for him? If not, he lives at his favourite spot (clawd_pet_spot.cs)
  void Decide(Buddy b) {
    bool one = b == A;
    if (!b.grown && !leaving) {
      b.Do("grow", 2, b.Grow());
      return;
    }
    // back to the film (clawd_pet_movie.cs)
    if (b.OnEdge && Film.On) {
      b.Do("movie", 0, b.MovieLife());
      return;
    }
    if (!HandOn(b)) {
      if (one && forceNext != null) {
        string f = forceNext;
        if (MustDown(b, f)) {
          b.Do("getdown", 1, b.GetDown());
          return;
        }
        forceNext = null;
        StartNamed(b, f);
        return;
      }
      if (b.next != null) {
        string n = b.next;
        if (MustDown(b, n)) {
          b.Do("getdown", 1, b.GetDown());
          return;
        }
        if (b.OffStage) {
          b.Do("walk", 0, b.ToStage());
          return;
        }
        b.next = null;
        StartNamed(b, n);
        return;
      }
      if (one && HomeOn && homeNew && b.surf == "ground") {
        b.Do("movein", 2, b.MoveIn());
        return;
      }
      if (TalkNeeds(b)) {
        b.Do("talk", 0, b == talk.host ? b.TalkHost(talk) : b.TalkGuest(talk));
        return;
      }
      if (b.Low3 && b.At(b.seat) && ToBed(b)) {
        b.Do("sleep", 0, b.SleepHere());
        return;
      }
    }
    b.Do("spot", 0, b.SpotLife());
  }

  public void StartNamed(Buddy b, string n) {
    if (!b.mon.Small) StageOn(b, n);
    switch (n) {
      case "walk":
        b.Do(n, 0, b.Wander());
        break;
      case "idle":
        b.Do(n, 0, b.Idle(Rnd(2, 6)));
        break;
      case "sit":
        b.Do(n, 0, b.SitAct(Rnd(7, 18)));
        break;
      case "stretch":
        b.Do(n, 0, b.Stretch(false));
        break;
      case "yawn":
        b.Do(n, 0, b.Yawn());
        break;
      case "watch":
        b.Do(n, 0, b.Watch(Rnd(3, 6)));
        break;
      case "pounce":
        b.Do(n, 1, b.Pounce(false));
        break;
      case "grab":
        b.Do(n, 1, b.Pounce(true));
        break;
      case "leanon":
        b.Do(n, 1, b.LeanOn());
        break;
      case "dance":
        b.Do(n, 1, b.DanceAct());
        break;
      case "laptop":
        b.Do(n, 0, b.Laptop());
        break;
      case "chase":
        b.Do(n, 1, b.Chase());
        break;
      case "cocoa":
        b.Do(n, 0, b.Cocoa(null));
        break;
      case "cookie":
        b.Do(n, 0, b.Cookie());
        break;
      case "book":
        b.Do(n, 0, b.Book());
        break;
      case "bubbles":
        b.Do(n, 0, b.Bubbles());
        break;
      case "juggle":
        b.Do(n, 1, b.Juggle());
        break;
      case "yoyo":
        b.Do(n, 1, b.YoYo());
        break;
      case "meditate":
        b.Do(n, 0, b.Meditate());
        break;
      case "flip":
        b.Do(n, 1, b.FlipAct());
        break;
      case "cartwheel":
        b.Do(n, 1, b.Cartwheel());
        break;
      case "sneeze":
        b.Do(n, 1, b.Sneeze());
        break;
      case "hiccups":
        b.Do(n, 1, b.Hiccups());
        break;
      case "wave":
        b.Do(n, 1, b.Wave(1.6));
        break;
      case "nap":
        b.Do(n, 0, b.Nap(false));
        break;
      case "sleep":
        b.Do(n, 0, b.Nap(true));
        break;
      case "photo":
        b.Do(n, 1, b.Photo());
        break;
      case "scope":
        b.Do(n, 0, b.Scope());
        break;
      case "skate":
        b.Do(n, 1, b.Skate());
        break;
      case "football":
        b.Do(n, 1, b.Football());
        break;
      case "plane":
        b.Do(n, 1, b.PaperPlane());
        break;
      case "balloon":
        b.Do(n, 2, b.Balloon());
        break;
      case "bughunt":
        b.Do(n, 1, b.BugHunt());
        break;
      case "find":
        b.Do(n, 1, b.FindSomething());
        break;
      case "remember":
        b.Do(n, 0, b.RememberAct());
        break;
      case "perch":
        {
          Way w = WayUp(b, IntPtr.Zero, float.NaN);
          if (w == null) {
            b.Do("idle", 0, b.Idle(2));
            Used("perch");
          } else b.Do(n, 1, b.GoUp(w));
          break;
        }
      case "bar":
        b.Do(n, 1, b.GoBar());
        break;
      case "bartype":
        b.Do(n, 1, b.BarType());
        break;
      case "window":
        b.Do(n, 1, b.WindowAct());
        break;
      case "tomain":
        b.Do(n, 1, b.TripHome());
        break;
      case "ride":
        b.Do(n, 1, b.RideAct());
        break;
      case "hangon":
        b.Do(n, 1, b.HangOn());
        break;
      case "company":
        b.Do(n, 1, b.Company());
        break;
      case "toy":
        if (!Box.StartToy(b)) b.Do("idle", 0, b.Idle(1));
        break;
      case "outing":
        b.Do(n, 1, b.Outing());
        break;
      case "roam":
        b.Do(n, 1, b.Roam());
        break;
      case "fromdeck":
        if (fromDeck.Count > 0) {
          Treasure tr = Treasure.Get(fromDeck[0]);
          fromDeck.RemoveAt(0);
          b.Do("find", 1, b.Show(tr, true));
        } else b.Do("idle", 0, b.Idle(1));
        break;
      case "song":
        b.Do(n, 0, b.Song());
        break;
      case "letter":
        b.Do(n, 0, b.Letter());
        break;
      case "icecream":
        b.Do(n, 0, b.IceCream());
        break;
      case "globe":
        b.Do(n, 0, b.Globe());
        break;
      case "map":
        b.Do(n, 0, b.MapAct());
        break;
      case "popcorn":
        b.Do(n, 0, b.Popcorn());
        break;
      case "phone":
        b.Do(n, 0, b.Phone());
        break;
      case "apple":
        b.Do(n, 0, b.Apple());
        break;
      case "drum":
        b.Do(n, 0, b.Drum());
        break;
      case "lantern":
        b.Do(n, 0, b.Lantern());
        break;
      case "getdown":
        b.Do(n, 1, b.GetDown());
        break;
      case "edgesit":
        b.Do(n, 0, b.EdgeSit(Rnd(8, 26)));
        break;
      case "fishing":
        b.Do(n, 1, b.Fishing());
        break;
      case "edgepeek":
        b.Do(n, 1, b.EdgePeek());
        break;
      case "peekdeck":
        b.Do(n, 1, b.PeekDeck());
        break;
      case "hometime":
        b.Do(n, 0, b.HomeTime());
        break;
      case "sweep":
        b.Do(n, 1, b.Sweep());
        break;
      case "water":
        b.Do(n, 1, b.Water());
        break;
      case "movein":
        homeNew = true;
        homeUp = false;
        b.Do(n, 2, b.MoveIn());
        break;
      case "build":
        b.Do(n, 1, b.Build());
        break;
      case "rain":
        b.Do(n, 1, b.RainWalk());
        break;
      case "cold":
        b.Do(n, 1, b.Cold());
        break;
      case "hot":
        b.Do(n, 1, b.Hot());
        break;
      case "gift":
        b.Do(n, 1, b.Gift());
        break;
      case "snowman":
        b.Do(n, 1, b.Snowman());
        break;
      case "snowflake":
        b.Do(n, 1, b.Snowflake());
        break;
      case "xtree":
        b.Do(n, 1, b.PocketTree());
        break;
      case "papersnow":
        b.Do(n, 1, b.PaperSnow());
        break;
      case "eve":
        b.Do(n, 1, b.SantaEve());
        break;
      case "giftme":
        b.Do(n, 1, b.GiftMe());
        break;
      case "alert":
        b.Do(n, 2, b.Alert(true));
        break;
      case "cheer":
        b.Do(n, 2, b.Cheer());
        break;
      case "superhappy":
        b.Do(n, 1, b.SuperHappy());
        break;
      case "grumpy":
        b.Do(n, 1, b.Grumpy());
        break;
      case "startled":
        b.Do(n, 2, b.Startled());
        break;
      case "dizzy":
        b.Do(n, 1, b.Dizzy(2));
        break;
      case "read":
        b.Do(n, 1, b.ReadAlong());
        break;
      case "wavedown":
        b.Do(n, 1, b.WaveDown());
        break;
      case "invite":
        StartVisit();
        break;
      default:
        if (!MoreNamed(b, n) && !DuoNamed(n)) b.Do("idle", 0, b.Idle(2));
        break;
    }
    if (b.act != null) b.act.forced = true;
  }
  public void DebugGrabNow() { nextGrabAt = 0; }
  public void DebugPlace(Buddy b, float x, float y) {
    b.Abort();
    b.X = x;
    b.Y = y;
    b.SetMon(MonAt(x, y));
    b.TraceClear();
  }
  public void DebugForce(string n) {
    tNow = W.Now;
    string[] a = n.Split(' ');
    cb = A;
    if (a[0] == "film") {
      Film.Force(a);
      cb = A;
      return;
    }
    if (DebugWords(a)) return;
    if (a[0] == "grow") {
      A.Abort();
      A.SizeNow(false);
      A.growAs = a.Length > 1 ? a[1] : null;
      A.Do("grow", 2, A.Grow());
      return;
    }
    if (a[0] == "shrink") {
      A.SizeNow(true);
      A.Do("shrink", 2, A.Shrink(a.Length > 1));
      return;
    }
    if (a[0] == "pickup") {
      cur = W.Cursor();
      A.Abort();
      A.Do("held", 3, A.HeldAct());
      A.GrabBy();
      return;
    }
    if (a[0] == "grab") nextGrabAt = 0;
    if (a[0] == "ride" && a.Length > 1) {
      DebugTrip(a);
      return;
    }
    if (a[0] == "way" && a.Length > 1) {
      forcedWay = a[1];
      Way w = null;
      for (int i = 0; i < 40 && (w == null || w.how != a[1]); i++) w = WayUp(A, IntPtr.Zero, float.NaN);
      if (w != null) A.Do("perch", 1, A.GoUp(w));
      return;
    }
    if (a[0] == "float" || a[0] == "hopdown") {
      A.Do("getdown", 2, a[0] == "float" ? A.Float(a.Length > 1 ? int.Parse(a[1]) : 1)
          : A.HopDown(a.Length > 1 ? int.Parse(a[1]) : 1));
      return;
    }
    if (a[0] == "find" && a.Length > 1) {
      A.Do("find", 1, A.Show(Treasure.Get(a[1]), false));
      return;
    }
    if (a[0] == "throw") {
      cb = A;
      if (duo != null) EndDuo();
      A.Abort();
      A.surf = "air";
      A.Y -= 2;
      A.StartBall(float.Parse(a[1]), float.Parse(a[2]), float.Parse(a[3]));
      A.Do("thrown", 2, A.Thrown(A.throwSp));
      return;
    }
    if (a[0] == "go") {
      A.Do("walk", 1, A.Go(float.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture), a[2]));
      return;
    }
    if (a[0] == "table" && a.Length > 2) {
      A.Do("table", 1, A.Table(a[1], a[2]));
      return;
    }
    if (a[0] == "round") {
      A.Do("round", 1, A.Round(float.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture)));
      return;
    }
    if (a[0] == "homelevel") {
      homeLevel = int.Parse(a[1]);
      homeNew = false;
      homeUp = true;
      return;
    }
    StartNamed(A, a[0]);
  }
  public string forcedWay;
}
