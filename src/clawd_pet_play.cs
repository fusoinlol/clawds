// Clawd the desktop pet: the things he gets up for. Tricks, toys,
// weather, the edge of the screen, fishing, his house. The quiet things he does in his seat are in clawd_pet_quiet.cs, what the
// two do together is in clawd_pet_duo.cs, what he says is in clawd_pet_actlines.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= small steps they share =================
  IEnumerator Bow() {
    P.turn = 14;
    P.eyes = "closed";
    P.a1 = 0.6f;
    P.f1 = 1.6f;
    P.lean = 14;
    P.q = -0.05f;
    yield return 0.9f;
    P.lean = 0;
    P.q = 0;
    P.a1 = P.f1 = 0;
    P.eyes = null;
    yield return 0.6f;
  }
  // gets his breath back and looks who is watching
  IEnumerator Breather(double sec) {
    double end = Now + sec;
    P.turn = 16;
    while (Now < end && OnSurf) {
      LookCursor(false);
      P.q = 0.03f * Sin2(Now * 5);
      yield return null;
    }
    P.q = 0;
    P.lx = P.ly = 0;
  }
  IEnumerator WarmUp() {
    yield return Stretch(false);
    P.turn = 10;
    for (int i = 0; i < 4; i++) {
      P.hip = 2;
      yield return 0.16f;
      P.hip = 3.5f;
      yield return 0.16f;
    }
    P.hip = 3;
    P.a0 = 1.9f;
    P.lean = -5;
    yield return 0.5f;
    P.a0 = 0;
    P.a1 = 1.9f;
    P.lean = 5;
    yield return 0.5f;
    P.a1 = 0;
    P.lean = 0;
    yield return 0.2f;
  }
  IEnumerator Wobble(double sec) {
    P.eyes = "big";
    yield return For(sec, delegate(float k) {
      P.lean = 13 * Sin2(k * 24) * (1 - k);
      P.a0 = 1.2f + Sin2(k * 24) * (1 - k);
      P.a1 = 1.2f - Sin2(k * 24) * (1 - k);
    });
    P.lean = 0;
    P.a0 = P.a1 = 0;
    P.eyes = null;
  }
  int ToMiddle { get { return X < (SurfMin() + SurfMax()) / 2 ? 1 : -1; } }

  // ================= tricks =================
  // warms up, two or three somersaults with a run-up, a bow
  public IEnumerator FlipAct() {
    if (!OnSurf) yield break;
    yield return WarmUp();
    SayV("trick.start");
    yield return 1.3f;
    int n = surf == "win" ? 1 : rnd.Next(2, 4);
    for (int i = 0; i < n; i++) {
      dir = ToMiddle;
      P.turn = 44;
      if (surf == "ground") yield return Go(Room(X + dir * Rnd(70, 140) * s), i == 0 ? "trot" : "run");
      if (!OnSurf) yield break;
      yield return Flip(1);
      while (surf == "air") yield return null;
      if (!OnSurf) yield break;
      if (i == n - 1) break;
      if (Chance(0.5)) {
        yield return Wobble(1.0);
        SayV("trick.fail", 2);
      } else {
        P.eyes = "happy";
        P.a0 = P.a1 = 2;
        yield return 1.0f;
        P.a0 = P.a1 = 0;
        P.eyes = null;
      }
      yield return Breather(Rnd(2, 4));
      SayV("trick.again");
      yield return 1.4f;
    }
    P.eyes = "happy";
    P.a0 = P.a1 = 2.2f;
    SayV("trick.end");
    yield return 1.4f;
    P.a0 = P.a1 = 0;
    yield return Bow();
  }
  IEnumerator Wheel(int d, int turns) {
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 40;
    P.a0 = P.a1 = 2.4f;
    yield return 0.35f;
    P.lean = -8;
    yield return 0.18f;
    P.lean = 0;
    float x0 = X, dist = 74 * s;
    double t0 = Now;
    P.turn = 12;
    scripted = true;
    while (Now - t0 < 0.78 * turns) {
      float k = (float)((Now - t0) / (0.78 * turns));
      roll = 360 * turns * d * k;
      rot.x = roll;
      X = Cl(x0 + d * dist * turns * k, SurfMin(), SurfMax());
      P.splay = 1;
      flail = 0;
      P.a0 = P.a1 = 2.2f;
      yield return null;
    }
    scripted = false;
    roll = float.NaN;
    rot.Snap(0);
    P.splay = 0;
    X = Cl(X, SurfMin(), SurfMax());
    q.v -= 5;
    hip.v -= 30;
    K.Dust(X, Y, 4, s);
    P.turn = 0;
    yield return 0.4f;
    P.a0 = P.a1 = 0;
  }
  // one way, then back the other way, then the room turns for a while
  public IEnumerator Cartwheel() {
    if (!OnSurf) yield break;
    if (SurfMax() - SurfMin() < 320 * s) {
      yield return FlipAct();
      yield break;
    }
    yield return WarmUp();
    SayV("trick.start");
    yield return 1.3f;
    int d = ToMiddle;
    yield return Wheel(d, 1);
    if (!OnSurf) yield break;
    P.eyes = "happy";
    yield return Breather(Rnd(1.6, 3));
    P.eyes = null;
    SayV("trick.again");
    yield return 1.2f;
    yield return Wheel(ToMiddle, 2);
    if (!OnSurf) yield break;
    yield return Breather(Rnd(1.2, 2.4));
    if (Chance(0.6)) {
      yield return Wheel(ToMiddle, 3);
      if (!OnSurf) yield break;
    }
    yield return Dizzy(2.4);
    SayV(Chance(0.5) ? "trick.fail" : "trick.end");
    yield return 1.6f;
    yield return Bow();
  }
  public IEnumerator Juggle() {
    P.turn = 10;
    yield return Reach();
    SayV("trick.start");
    yield return 1.2f;
    int rounds = rnd.Next(3, 5);
    bool dropped = false;
    for (int r = 0; r < rounds; r++) {
      float d = Rnd(6, 10), sp = 6.4f + 0.7f * r;
      P.turn = 0;
      P.ly = -1;
      P.prop = "juggle";
      double t0 = Now;
      while (Now - t0 < d) {
        float e = (float)(Now - t0);
        P.a0 = 0.9f + 0.6f * Sin2(e * sp);
        P.a1 = 0.9f - 0.6f * Sin2(e * sp);
        P.lx = 0.8f * Sin2(e * sp);
        P.bx = 0.4f * Sin2(e * sp / 2);
        P.q = 0.02f * Sin2(e * sp * 2);
        P.eyes = r == rounds - 1 ? "strain" : null;
        yield return null;
      }
      P.prop = null;
      P.a0 = P.a1 = 0;
      P.bx = P.q = 0;
      P.lx = 0;
      if (r == rounds - 1) break;
      if (!dropped && Chance(0.45)) {
        dropped = true;
        P.eyes = "x";
        q.v -= 6;
        K.Spark(Head.x, Head.y, 4);
        yield return 0.7f;
        P.eyes = null;
        SayV("trick.fail", 2);
        yield return 1.4f;
        P.turn = 40;
        P.ly = 1;
        P.hip = 1.5f;
        P.lean = 10;
        yield return 1.0f;
        P.hip = 3;
        P.lean = 0;
      } else {
        P.a0 = P.a1 = 1.1f;
        P.eyes = "happy";
        yield return 0.8f;
        P.a0 = P.a1 = 0;
        P.eyes = null;
      }
      P.ly = 0;
      yield return Breather(Rnd(2, 4));
      if (r == rounds - 2) {
        SayV("trick.again");
        yield return 1.2f;
      }
    }
    P.ly = 0;
    P.eyes = "happy";
    P.a0 = P.a1 = 2;
    SayV("trick.end");
    yield return 1.6f;
    P.a0 = P.a1 = 0;
    yield return Bow();
  }
  // up and down, then for a walk along the floor
  public IEnumerator YoYo() {
    P.turn = 30;
    yield return Reach();
    P.h1 = "yoyo";
    P.amt = 0.05f;
    P.a1 = 0.9f;
    P.f1 = 2;
    yield return 0.8f;
    int rounds = rnd.Next(3, 5);
    bool dog = false;
    for (int r = 0; r < rounds; r++) {
      if (!dog && r > 0 && surf == "ground") {
        dog = true;
        SayV("yoyo.dog");
        P.amt = 2;
        P.ly = 0.9f;
        yield return 1.4f;
        float to = Room(X + ToMiddle * Rnd(170, 320) * s);
        dir = to > X ? 1 : -1;
        Walkish();
        SetGait("walk");
        goalX = to;
        double t1 = Now;
        while (!float.IsNaN(goalX) && surf == "ground" && Now - t1 < 12) {
          P.a1 = 1.1f;
          P.f1 = 2.4f;
          P.ly = 0.8f;
          yield return null;
        }
        goalX = float.NaN;
        if (!OnSurf) yield break;
        P.turn = 30;
        P.amt = 0.05f;
        yield return Breather(Rnd(1.5, 3));
        continue;
      }
      double t0 = Now, d = Rnd(7, 12);
      float sp = 3.1f;
      while (Now - t0 < d) {
        P.amt = 1;
        float k = (float)Math.Abs(Math.Sin(Now % 1000 * sp));
        P.a1 = 1.55f + 0.4f * (1 - k);
        P.f1 = 2;
        P.ly = 0.3f + 0.7f * k;
        P.lx = 0.5f * dir;
        P.q = 0.02f * (1 - k);
        yield return null;
      }
      P.amt = 0.05f;
      P.q = 0;
      P.lx = P.ly = 0;
      if (r < rounds - 1) {
        yield return Breather(Rnd(2, 4));
        if (Chance(0.4)) {
          SayV("trick.again", 2);
          yield return 1;
        }
      }
    }
    P.eyes = "cool";
    SayV("trick.end", 2);
    yield return 2;
    P.eyes = null;
    yield return Stow();
  }
  // one run on the board
  IEnumerator Ride(float end, bool jump) {
    dir = end > X ? 1 : -1;
    P.turn = 50;
    scripted = true;
    float v = 0;
    int kicks = 0, max = Math.Abs(end - X) > 600 * s ? 5 : 3;
    double kick = Now, t0 = Now;
    bool trick = !jump;
    while ((end - X) * dir > 4 && Now - t0 < 14 && surf != "held") {
      float left = (end - X) * dir;
      if (Now > kick && kicks < max && left > 200 * s) {
        kick = Now + 0.6;
        kicks++;
        v += 90 * s;
        P.lean = 10;
        q.v -= 3;
        K.Puff(X - dir * 7 * u, Y, -dir, s);
      }
      P.lean += (3 - P.lean) * 0.08f;
      v *= 1 - 0.22f * K.dtNow;
      if (left < 130 * s) {
        v = Math.Min(v, Math.Max(26 * s, left * 2.4f));
        P.lean = -7;
      }
      if (!trick && kicks >= max - 1 && left > 300 * s && v > 190 * s) {
        trick = true;
        P.hip = 1.5f;
        P.q = -0.14f;
        double t1 = Now;
        while (Now - t1 < 0.18) {
          X += dir * v * K.dtNow;
          yield return null;
        }
        P.hip = 3;
        P.q = 0;
        q.v += 6;
        t1 = Now;
        float h0 = 46 * s, vy = (float)Math.Sqrt(2 * G(s) * h0), T = 2 * vy / G(s);
        P.a0 = P.a1 = 2;
        while (Now - t1 < T) {
          float e = (float)(Now - t1);
          P.dy = 3 + (vy * e - G(s) * e * e / 2) / u;
          dyS.Snap(P.dy);
          X += dir * v * K.dtNow;
          P.tuck = 1;
          yield return null;
        }
        P.dy = 3;
        P.tuck = 0;
        q.v -= 8;
        hip.v -= 40;
        K.Dust(X, Y, 5, s);
        P.a0 = P.a1 = 0.8f;
        P.eyes = "happy";
        SayV("skate.jump", 1);
      }
      X += dir * v * K.dtNow;
      P.a0 = 0.8f + 0.3f * Sin2(Now * 4);
      P.a1 = 0.8f - 0.3f * Sin2(Now * 4);
      yield return null;
    }
    P.lean = 0;
    P.a0 = P.a1 = 0;
    P.eyes = null;
  }
  // a few runs there and back
  public IEnumerator Skate() {
    if (surf != "ground") yield break;
    float lo = SurfMin(), hi = SurfMax();
    dir = ToMiddle;
    P.turn = 50;
    yield return Reach();
    Hop(9);
    while (surf == "air") yield return null;
    if (surf != "ground") yield break;
    P.prop = "board";
    P.dy = 3;
    SayV("skate.start");
    yield return 1.4f;
    int runs = rnd.Next(2, 5);
    for (int r = 0; r < runs; r++) {
      float room = dir > 0 ? hi - X : X - lo;
      yield return Ride(X + dir * Math.Min(room, Rnd(520, 1050) * s), r > 0 || runs < 3);
      if (surf != "ground") yield break;
      if (r == runs - 1) break;
      P.turn = 10;
      double w = Now + Rnd(1.4, 3.4);
      while (Now < w) {
        LookCursor(false);
        P.bx = 0.5f * Sin2(Now * 2.2);
        yield return null;
      }
      P.bx = 0;
      P.lx = P.ly = 0;
      if (Chance(0.4)) {
        SayV("trick.again");
        yield return 1;
      }
      dir = ToMiddle;
      P.turn = 50;
      yield return 0.4f;
    }
    scripted = false;
    P.prop = null;
    P.dy = 0;
    P.eyes = "happy";
    Bump("skates");
    yield return Hops(1, 16);
    SayV("trick.end");
    yield return 1.6f;
    P.eyes = null;
    yield return Bow();
  }
  // as long as the music plays, with a breather in between
  public IEnumerator DanceAct() {
    int sy = K.danceBoth, rounds = sy > 0 ? 2 + sy % 3 : rnd.Next(3, 6);
    if (sy > 0) {
      double w0 = Now;
      while (Now - w0 < 6 && !K.Other(this).Is("dance")) yield return null;
    }
    for (int r = 0; r < rounds && K.Music && OnSurf; r++) {
      danceSync = sy;
      yield return Dance(sy > 0 ? 13 + (sy * 7 + r * 5) % 10 : Rnd(13, 22));
      danceSync = 0;
      if (r == rounds - 1 || !K.Music || !OnSurf) break;
      P.turn = 20;
      if (r == 0 || Chance(0.4)) SayV("dance.break", 2);
      double end = Now + (sy > 0 ? 4.5 : Rnd(3, 7));
      while (Now < end && K.Music) {
        float pu = K.BeatPulse(Now);
        P.q = -0.05f * pu;
        P.lean = 3 * (K.BeatCount(Now) % 2 == 0 ? 1 : -1);
        LookCursor(false);
        yield return null;
      }
      P.q = P.lean = 0;
      P.lx = P.ly = 0;
    }
    P.eyes = "happy";
    P.a0 = P.a1 = 2.2f;
    P.turn = 24;
    yield return 1.0f;
    if (sy == 0 || who == 1) SayV("dance.end");
    yield return 1.4f;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    danceTight = false;
  }

  // ================= toys =================
  // three pictures: this way, that way, and one of whoever is looking
  public IEnumerator Photo() {
    if (Fresh && Math.Abs(K.cur.X - X) > 260 * s) yield return Go(K.cur.X, "walk", 120 * s);
    if (!OnSurf) yield break;
    P.turn = 20;
    yield return Take("camera", 7.6f, -2.2f);
    SayV("photo.start");
    yield return Hold(7.6f, -2.2f, 1.8);
    for (int i = 0; i < 3; i++) {
      bool last = i == 2;
      if (!last) {
        dir = i == 0 ? ToMiddle : -dir;
        P.turn = 44;
        P.ly = -0.4f;
      } else {
        P.turn = 10;
        LookCursor(false);
        SayV("photo.cheese");
      }
      P.eyes = "wink";
      yield return Hold(6.4f, -4.4f, Rnd(1.4, 2.6));
      V h = Hand(1);
      PFx r = K.Fx("ring", h.x, h.y);
      r.life = 0.35f;
      r.size = 1.4f;
      r.col = Color.White;
      K.Spark(h.x, h.y, 5, Color.White);
      q.v += 2;
      yield return Hold(6.4f, -4.4f, 0.4);
      P.eyes = null;
      yield return Hold(7.6f, -2.2f, last ? 0.6 : Rnd(1, 2));
    }
    P.lx = P.ly = 0;
    int look = rnd.Next(1000);
    snapPhoto = ToyBox.Gallery.PhotoRows(look);
    P.h1 = "photo";
    V h1 = Hand(1);
    Work w = Bx.gal.Make(this, "photo", "", snapPhoto, 0, h1.x, h1.y, 1);
    Bx.gal.Take(w, this, "proxy");
    P.ly = 0.6f;
    P.lx = 0.5f * dir;
    q.v += 2;
    yield return For(2.4, delegate(float k) { HandTo(7.8f + 0.7f * Sin2(k * 60), -1.8f); });
    yield return Hold(7.8f, -2.0f, 1.6);
    P.eyes = "happy";
    SayV("photo.look", 2);
    yield return Hold(7.8f, -2.0f, 2.6);
    P.eyes = null;
    Bump("photos");
    P.lx = P.ly = 0;
    yield return HangUp(w);
    DryArms();
  }
  // a balloon lifts him off his feet, carries him about for a while, and then it pops
  public IEnumerator Balloon() {
    if (surf != "ground") yield break;
    P.turn = 16;
    yield return Reach();
    P.h1 = "balloon";
    P.a1 = 2.4f;
    P.ly = -1;
    P.eyes = "star";
    SayV("balloon.start");
    yield return 2.0f;
    for (int i = 0; i < 2; i++) {
      P.dy = 2;
      P.hip = 3.6f;
      yield return 0.35f;
      P.dy = 0;
      P.hip = 3;
      yield return 0.5f;
    }
    if (surf != "ground") yield break;
    P.eyes = "big";
    float up = Math.Min(Rnd(190, 340) * s, mon.ground - mon.work.Top - 60 * u), x0 = X, wide = Rnd(60, 130) * s,
        down = Rnd(60, 110) * s;
    surf = "wall";
    winH = IntPtr.Zero;
    scripted = true;
    double t0 = Now, d = Rnd(13, 19);
    P.a0 = 0.6f;
    float y0 = Y;
    bool a = false, b = false;
    while (Now - t0 < d) {
      float k = (float)((Now - t0) / d), h = k < 0.35f ? Ease(k / 0.35f) : k < 0.6f ? 1
          : 1 - (1 - down / up) * Ease((k - 0.6f) / 0.4f);
      Y = y0 - up * h - 4 * s * Sin2(Now * 1.9) * Math.Min(1, k * 8);
      X = Cl(x0 + Sin2(k * 7) * wide, mon.Min, mon.Max);
      P.lean = 5 * Sin2(Now * 1.6);
      flail = k < 0.3f ? 0.3f : 0.05f;
      P.ly = k < 0.3f ? 1 : 0.6f * Sin2(Now * 0.8);
      P.lx = Sin2(Now * 0.5);
      P.eyes = k < 0.3f ? "big" : k > 0.42f && k < 0.75f ? "happy" : null;
      if (!a && k > 0.28f) {
        a = true;
        SayV("balloon.up");
      }
      if (!b && k > 0.62f) {
        b = true;
        P.a0 = 1.9f;
        SayV("balloon.fun");
      }
      if (k > 0.72f) P.a0 = 0.6f;
      yield return null;
    }
    V hh = Hand(1);
    P.h1 = null;
    K.Confetti(hh.x, hh.y - 14 * u, 8);
    K.Bang(this);
    surf = "air";
    scripted = false;
    VX = VY = 0;
    fallFrom = Y;
    airSince = Now;
    yield return Falling(null);
    if (OnSurf) {
      SayV("balloon.pop");
      yield return 1.8f;
    }
  }
  // dribbles it about, a rest with the ball at his foot, and at the end one big shot
  public IEnumerator Football() {
    // it falls out of the sky, over the top edge
    if (surf != "ground") yield break;
    float lo = mon.Min, hi = mon.Max;
    Toy b = K.AddToy("ball", Cl(X + ToMiddle * 90 * s, lo + 60, hi - 60), mon.scr.Top - 2 * u);
    b.life = 200;
    b.size = 2.8f;
    dir = ToMiddle;
    P.turn = 40;
    P.eyes = "big";
    double t2 = Now;
    bool hi1 = false;
    while (Now - t2 < 2.6 && surf == "ground") {
      P.lx = Cl((b.x - X) / (80 * s), -1, 1);
      P.ly = Cl((b.y - Centre.y) / (90 * s), -1, 1);
      if (!hi1 && Now - t2 > 0.9) {
        hi1 = true;
        SayV("ball.play");
      }
      yield return null;
    }
    P.eyes = null;
    P.ly = 0;
    int kicks = rnd.Next(8, 15);
    for (int i = 0; i < kicks; i++) {
      double t0 = Now;
      bool at = false, lastOne = i == kicks - 1;
      int side = b.x > X ? 1 : -1;
      Buddy o = K.Other(this);
      if (b.hit != null) {
        bool him = b.hit != this;
        b.hit = null;
        if (him && Chance(0.75)) {
          goalX = float.NaN;
          P.eyes = "big";
          double w = Now;
          while (Now - w < 3.4 && (o.bub != null || Now - w < 1.8)) {
            P.lx = Cl((o.X - X) / (40 * s), -1, 1);
            yield return null;
          }
          SayV("ball.sorry");
          yield return 1.6f;
          P.eyes = null;
        }
        t0 = Now;
      }
      // the other one has his foot on it: wait
      while (Now - t0 < 9 && surf == "ground" && K.toys.Contains(b)) {
        if (b.at != null && b.at != this) {
          goalX = float.NaN;
          t0 = Now;
          Walkish();
          P.lx = Cl((b.x - X) / (60 * s), -1, 1);
          P.ly = 0;
          if (Math.Abs(b.x - X) > 20 * u) dir = b.x > X ? 1 : -1;
          yield return null;
          continue;
        }
        side = b.x < lo + 90 * s ? 1 : b.x > hi - 90 * s ? -1 : (b.x > X ? 1 : -1);
        float want = Room(b.x - side * 9.5f * u);
        SetGait(Math.Abs(want - X) > 90 * s ? "run" : "trot");
        Walkish();
        goalX = want;
        P.lx = Cl((b.x - X) / (60 * s), -1, 1);
        P.ly = Cl((b.y - Y) / (60 * s) + 0.6f, -1, 1);
        if (Math.Abs(want - X) < 9 * s && b.y > Y - 13 * u && Math.Abs(b.vx) < 260 * s) {
          at = true;
          break;
        }
        yield return null;
      }
      goalX = float.NaN;
      if (surf != "ground" || b.life <= 0 || !K.toys.Contains(b)) break;
      if (!at) {
        P.eyes = "sad";
        P.turn = 30;
        P.a0 = P.a1 = 0.9f;
        SayV("ball.lost");
        yield return 1.8f;
        P.a0 = P.a1 = 0;
        break;
      }
      dir = side;
      P.turn = 52;
      b.vx = 0;
      if (lastOne || i > 0 && i % 4 == 0) {
        P.f1 = 1;
        P.ly = 0.8f;
        double r = Now + (lastOne ? 1.2 : Rnd(1.6, 3.4));
        while (Now < r) {
          P.q = 0.03f * Sin2(Now * 6);
          if (!lastOne) LookCursor(false);
          yield return null;
        }
        P.q = 0;
        P.f1 = 0;
        P.lx = P.ly = 0;
        if (lastOne) {
          SayV("ball.shot");
          yield return 1.2f;
        }
        if (surf != "ground" || Math.Abs(b.x - X) > 14 * u) {
          i--;
          if (surf != "ground") break;
          continue;
        }
      }
      // over = the other one sits right there: over his head
      P.lean = lastOne ? -13 : -8;
      P.f1 = -1;
      yield return lastOne ? 0.3f : 0.12f;
      P.lean = 10;
      bool far2 = lastOne || Chance(0.4), over = o.Out && o.mon == mon && (o.X - X) * side > 0
          && Math.Abs(o.X - X) < 150 * s && Chance(0.7);
      b.vx = side * (lastOne ? Rnd(380, 520) : over ? Rnd(240, 330) : Rnd(150, 360)) * s;
      b.vy = -(over ? Rnd(430, 520) : far2 ? Rnd(260, 470) : Rnd(50, 170)) * s;
      b.y = Math.Min(b.y, Y - 1);
      b.rest = false;
      q.v += 3;
      K.Puff(X + dir * 6 * u, Y, dir, s);
      VX = side * 60 * s;
      yield return 0.22f;
      P.lean = 0;
      P.f1 = 0;
      if (lastOne) {
        P.eyes = "big";
        yield return 0.8f;
        SayV("ball.goal", 1);
        P.a0 = P.a1 = 2.4f;
        P.eyes = "happy";
        yield return Hops(3, 24);
        P.a0 = P.a1 = 0;
      }
    }
    P.eyes = null;
    b.life = (float)(Now - b.t0) + 3;
    Bump("goals");
    if (surf == "ground") yield return Breather(1.6);
  }
  // folds it with care, throws it, fetches it and throws it again
  public IEnumerator PaperPlane() {
    // one of the old ones will do
    Work old = Bx.gal.Old("plane", this, false), w = null;
    int have = Bx.gal.CountOf("plane");
    if (old != null && Chance(0.35 + 0.15 * have)) {
      yield return StandUp();
      yield return GoTo(old, 0);
      if (!Beside(old)) yield break;
      EyesOn(old);
      SayV("toy.made.plane");
      yield return 1.6f;
      yield return Lift(old);
      if (!Got(old)) yield break;
      w = old;
      Bx.gal.Take(w, this, "proxy");
      P.lx = P.ly = 0;
      P.a0 = P.a1 = 0;
      P.h1 = "plane";
    }
    P.turn = 40;
    dir = ToMiddle;
    if (w == null) yield return Take("note", 7.6f, -1.0f);
    if (w == null) SayV("plane.fold", 2);
    P.ly = 0.6f;
    for (int i = 0; i < 4 && w == null; i++) {
      yield return Hold2(7.4f, -1.0f, 3 - i * 0.5f, 0.7);
      q.v += 1.2f;
      P.lean = 2 * (i % 2 * 2 - 1);
    }
    P.lean = 0;
    P.on0 = false;
    P.h1 = "plane";
    if (w == null) {
      V h0 = Hand(1);
      w = Bx.gal.Make(this, "plane", "", "", 0, h0.x, h0.y, dir);
      Bx.gal.Take(w, this, "proxy");
    }
    K.Spark(Hand(1).x, Hand(1).y, 3);
    P.eyes = "happy";
    yield return Hold(7.8f, -2.2f, 1.6);
    P.eyes = null;
    P.ly = 0;
    int throws = surf == "ground" ? rnd.Next(2, 5) : 1;
    for (int i = 0; i < throws; i++) {
      P.on1 = P.front = false;
      dir = ToMiddle;
      P.turn = 44;
      P.a1 = 1.7f;
      P.f1 = -1.4f;
      P.lean = -9;
      yield return 0.55f;
      P.lean = 11;
      P.f1 = 3.4f;
      q.v += 3;
      yield return 0.08f;
      V h = Hand(1);
      P.h1 = null;
      Toy p = K.AddToy("plane", h.x, h.y);
      p.vx = dir * Rnd(230, 330) * s;
      p.vy = -Rnd(70, 150) * s;
      p.life = 1e6f;
      w.toy = p;
      P.a1 = 1;
      yield return 0.3f;
      P.lean = 0;
      P.a1 = P.f1 = 0;
      if (i == 0 || Chance(0.3)) SayV("plane.fly");
      double t0 = Now;
      bool run = surf == "ground" && Chance(0.6);
      while (Now - t0 < 9 && !p.rest && OnSurf) {
        P.lx = Cl((p.x - X) / (80 * s), -1, 1);
        P.ly = Cl((p.y - Centre.y) / (90 * s), -1, 1);
        if (run) {
          Walkish();
          SetGait("run");
          goalX = Room(p.x);
          if (Math.Abs(goalX - X) < 26 * s) goalX = float.NaN;
        } else {
          P.turn = 40;
          dir = p.x > X ? 1 : -1;
        }
        yield return null;
      }
      goalX = float.NaN;
      P.lx = P.ly = 0;
      if (!OnSurf || !p.rest) yield break;
      yield return 0.7f;
      if (surf != "ground") break;
      yield return Go(p.x - Math.Sign(p.x - X) * 7 * u, Math.Abs(p.x - X) > 260 * s ? "trot" : "walk");
      if (surf != "ground") yield break;
      dir = p.x > X ? 1 : -1;
      P.turn = 44;
      P.hip = 1.5f;
      P.lean = 10;
      P.ly = 1;
      yield return 0.6f;
      if (!Got(w)) yield break;
      w.toy = null;
      K.toys.Remove(p);
      P.h1 = "plane";
      P.hip = 3;
      P.lean = 0;
      P.ly = 0;
      yield return Hold(7.8f, -2.0f, 0.8);
      if (i == throws - 1) break;
      if (Chance(0.5)) SayV("trick.again", 2);
      yield return Hold(7.8f, -2.0f, Rnd(1, 2.4));
    }
    P.eyes = "happy";
    SayV("plane.end", 2);
    if (P.h1 != null) {
      yield return Hold(7.8f, -2.4f, 2);
      yield return HangUp(w);
      DryArms();
    } else yield return 1.8f;
    P.eyes = null;
  }
  // a bug gets out; he tries to catch it with a net, and lets it go again
  public IEnumerator BugHunt() {
    if (surf != "ground") yield break;
    int side = ToMiddle;
    Toy b = K.AddToy("bug", Cl(X + side * 240 * s, mon.Min, mon.Max), Y);
    b.life = 90;
    b.rest = true;
    P.eyes = "big";
    dir = side;
    P.turn = 48;
    P.lx = dir;
    yield return 0.8f;
    SayV("bug.see", 1);
    K.Bang(this);
    yield return 1.4f;
    P.eyes = null;
    yield return Take("net", 7.4f, -2.0f);
    P.on1 = P.front = false;
    double t0 = Now;
    bool got = false;
    int tries = 0;
    while (Now - t0 < 60 && !got && surf == "ground" && b.life > 0) {
      float want = b.x - Math.Sign(b.x - X) * 17 * u;
      P.h1 = "net";
      Walkish();
      P.a1 = 1.6f;
      P.f1 = 0.5f;
      if (Math.Abs(b.x - X) > 24 * u) {
        SetGait(Math.Abs(b.x - X) > 140 * s ? "trot" : "sneak");
        goalV *= 1.2f;
        goalX = Room(want);
        P.hip = 2.2f;
        yield return null;
        continue;
      }
      goalX = float.NaN;
      dir = b.x > X ? 1 : -1;
      P.turn = 50;
      P.a1 = 2.4f;
      P.f1 = -1;
      P.lean = -8;
      yield return Rnd(0.4, 1.1);
      tries++;
      bool hit = tries > 2 && Chance(0.5) || tries > 5;
      if (!hit) {
        b.vx = Math.Sign(b.x - X) * 330 * s;
        b.shake = 1;
        if (b.x < mon.Min + 90 * s || b.x > mon.Max - 90 * s) b.vx = -b.vx;
      }
      P.a1 = 0.1f;
      P.f1 = 4;
      P.lean = 16;
      yield return 0.1f;
      q.v -= 5;
      K.Dust(X + dir * 13 * u, Y, 4, s);
      P.lean = 0;
      if (hit) {
        got = true;
        b.life = 0;
      } else {
        P.eyes = "grumpy";
        yield return 0.7f;
        if (Chance(0.6)) SayV("bug.miss", 2);
        P.eyes = null;
        double w = Now + Rnd(1.2, 3);
        while (Now < w) {
          LookAt(b.x, b.y, true);
          P.a1 = 1.2f;
          yield return null;
        }
        P.lx = P.ly = 0;
      }
    }
    P.h1 = null;
    P.a1 = P.f1 = 0;
    P.lean = 0;
    P.hip = 3;
    goalX = float.NaN;
    b.life = Math.Min(b.life, got ? 0 : (float)(Now - b.t0) + 3);
    if (!got) {
      P.eyes = "sad";
      SayV("bug.lost");
      yield return 1.8f;
      P.eyes = null;
      yield break;
    }
    Bump("bugs");
    yield return 0.3f;
    if (!K.LifeOn || !Li.Has("bug")) {
      yield return Show(Treasure.Get("bug"), false);
      yield break;
    }
    P.over = "bug";
    P.a0 = P.a1 = 2.2f;
    P.eyes = "happy";
    if (Chance(0.3)) SayV("bug.got", 1, (int)Li.Get("bugs"));
    else SayV("bug.yes", 1);
    yield return 2.6f;
    P.turn = 40;
    P.hip = 1.5f;
    P.lean = 9;
    yield return 0.6f;
    P.over = null;
    P.a0 = P.a1 = 0;
    Toy f = K.AddToy("bug", X + dir * 12 * u, Y);
    f.vx = dir * 120 * s;
    f.life = 7;
    P.hip = 3;
    P.lean = 0;
    SayV("bug.free", 2);
    double e = Now + 3;
    while (Now < e) {
      LookAt(f.x, f.y, false);
      P.a1 = 1.7f + 0.4f * Sin2(Now * 13);
      yield return null;
    }
    P.a1 = 0;
    P.lx = P.ly = 0;
    P.eyes = null;
  }
  // looks about on the floor, here and there, and then something glitters
  public IEnumerator FindSomething() {
    Treasure tr = K.NewFind(0);
    if (tr == null) yield break;
    float lo = SurfMin(), hi = SurfMax();
    IntPtr on = winH;
    int look = surf == "ground" ? rnd.Next(1, 4) : 0;
    if (Chance(0.6)) SayV("find.look", 2);
    for (int i = 0; i < look; i++) {
      yield return Go(Cl(X + (Chance(0.5) ? -1 : 1) * Rnd(90, 260) * s, lo, hi), "walk");
      if (!OnSurf || winH != on) yield break;
      P.turn = 46;
      P.lean = 9;
      P.ly = 1;
      P.hip = 2;
      P.lx = 0.6f * dir;
      yield return Rnd(1.2, 2.4);
      P.lean = 0;
      P.ly = 0;
      P.hip = 3;
      P.lx = 0;
      if (Chance(0.4)) {
        dir = -dir;
        yield return Rnd(0.6, 1.4);
      }
    }
    float gx = Cl(X + ToMiddle * Rnd(140, 420) * s, lo, hi);
    if (Math.Abs(gx - X) < 60 * s) gx = X > (lo + hi) / 2 ? Math.Max(lo, X - 160 * s) : Math.Min(hi, X + 160 * s);
    Toy g = K.AddToy("glint", gx, Y);
    g.life = 40;
    yield return 0.6f;
    dir = gx > X ? 1 : -1;
    P.turn = 48;
    P.eyes = "big";
    P.ly = 0.5f;
    P.lx = dir;
    P.hip = 3.4f;
    SayV("find.see", 2);
    yield return 1.4f;
    P.hip = 3;
    P.eyes = null;
    yield return Go(gx - dir * 7 * u, Math.Abs(gx - X) > 200 * s ? "run" : "trot");
    if (!OnSurf || winH != on) {
      g.life = 0;
      yield break;
    }
    dir = gx > X ? 1 : -1;
    P.hip = 1.3f;
    P.lean = 10;
    P.ly = 1;
    yield return 0.8f;
    P.f1 = 3;
    P.a1 = -0.5f;
    yield return 0.6f;
    g.life = 0;
    P.lean = 0;
    P.hip = 3;
    P.ly = 0;
    P.a1 = P.f1 = 0;
    yield return Show(tr, false);
  }

  // ================= weather =================
  void RainDrop() {
    V h = Head;
    float dx = Rnd(-13, 13) * u;
    PFx f = K.Fx("drop", h.x + dx, h.y - 40 * u);
    f.vx = -20 * s;
    f.vy = 420 * s;
    f.life = 0.26f;
    if (Chance(0.4)) {
      PFx p = K.Fx("drop", h.x + dx, h.y - 17 * u);
      p.t0 = Now;
      p.vx = Rnd(-60, 60) * s;
      p.vy = -70 * s;
      p.g = 500 * s;
      p.life = 0.3f;
    }
  }
  // with the umbrella there and back, and two jumps into a puddle
  public IEnumerator RainWalk() {
    P.ly = -1;
    P.turn = 10;
    P.a1 = 1.2f;
    P.f1 = 1;
    SayV("rain.start");
    yield return 2.0f;
    P.a1 = P.f1 = 0;
    yield return Reach();
    P.h1 = "umbrella";
    P.a1 = 2.2f;
    P.f1 = 0;
    yield return For(0.4, delegate(float k) { P.amt = k; });
    q.v += 2;
    P.ly = 0;
    int legs = 2;
    float first = Room(X + ToMiddle * Rnd(260, 520) * s), home = X;
    for (int l = 0; l < legs && OnSurf; l++) {
      float to = l == 0 ? first : home;
      Walkish();
      SetGait("walk");
      goalX = to;
      double t0 = Now, wait = 0;
      bool splash = false;
      while (!float.IsNaN(goalX) && OnSurf && Now - t0 < 24) {
        P.a1 = 2.2f;
        if (Chance(0.3)) RainDrop();
        if (!splash && surf == "ground" && Math.Abs(X - (l == 0 ? Lerp(home, first, 0.6f)
            : Lerp(first, home, 0.5f))) < 30 * s) {
          splash = true;
          float keep = goalX;
          goalX = float.NaN;
          P.turn = 30;
          P.ly = 1;
          yield return 0.8f;
          P.ly = 0;
          Hop(22);
          while (surf == "air") {
            P.a1 = 2.2f;
            yield return null;
          }
          if (!OnSurf) break;
          for (int i = 0; i < 14; i++) {
            PFx f = K.Fx("drop", X + Rnd(-8, 8) * u, Y - 2);
            f.vx = Rnd(-120, 120) * s;
            f.vy = -Rnd(90, 220) * s;
            f.g = 620 * s;
            f.life = 0.6f;
          }
          P.eyes = "happy";
          if (l == 0) SayV("rain.splash");
          wait = Now + 1.6;
          while (Now < wait) {
            P.a1 = 2.2f;
            if (Chance(0.3)) RainDrop();
            yield return null;
          }
          P.eyes = null;
          Walkish();
          SetGait("walk");
          goalX = keep;
        }
        yield return null;
      }
      if (l == 0) {
        P.turn = 14;
        P.ly = -0.8f;
        double w = Now + Rnd(3, 6);
        while (Now < w && OnSurf) {
          P.a1 = 2.2f;
          if (Chance(0.3)) RainDrop();
          P.lean = 2 * Sin2(Now * 1.3);
          yield return null;
        }
        P.ly = 0;
        P.lean = 0;
      }
    }
    if (!OnSurf) yield break;
    yield return 0.4f;
    yield return For(0.3, delegate(float k) { P.amt = 1 - k; });
    P.h1 = null;
    yield return Shake();
    P.a1 = 0;
    P.eyes = "happy";
    SayV("rain.end", 2);
    yield return 1.6f;
    P.eyes = null;
  }
  public IEnumerator Cold() {
    P.prop = "scarf";
    P.turn = 0;
    P.a0 = P.a1 = 0.2f;
    P.f0 = P.f1 = 1;
    SayV("cold.start", 0, Math.Round(K.temp));
    yield return For(3.6, delegate(float k) {
      P.bx = 0.35f * Sin2(k * 130);
      P.eyes = k > 0.5f ? "closed" : "big";
    });
    P.bx = 0;
    P.eyes = null;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    yield return 0.6f;
    P.prop = null;
    scarf = "#E5484D";
    try {
      yield return Cocoa(Chance(0.5) ? "better" : "warm again");
    } finally {
      scarf = null;
    }
  }
  // fans himself, melts a little, puts his sunglasses on and leaves them on
  public IEnumerator Hot() {
    P.turn = 16;
    P.sweat = true;
    P.eyes = "sleepy";
    P.a1 = 1.6f;
    P.f1 = 1.2f;
    SayV("hot.start", 0, Math.Round(K.temp));
    yield return For(5, delegate(float k) {
      P.a1 = 1.5f + 0.35f * Sin2(k * 75);
      P.f1 = 1.6f;
      P.lean = 1.5f * Sin2(k * 8);
    });
    P.a1 = P.f1 = 0;
    P.lean = 0;
    yield return SitDown(false);
    P.q = -0.14f;
    P.lid = 0.5f;
    yield return Rnd(4, 7);
    P.q = 0;
    P.lid = 0;
    P.sweat = false;
    yield return Reach();
    shadesUntil = Now + Rnd(30, 60) * 60;
    P.eyes = null;
    P.lean = -5;
    SayV("hot.shades", 2);
    yield return Rnd(7, 13);
    P.lean = 0;
    yield return StandUp();
  }
  // tries to catch one with his tongue. The first ones get away
  public IEnumerator Snowflake() {
    SayV("flake.start", 2);
    P.turn = 20;
    P.ly = -1;
    yield return 1.2f;
    int n = rnd.Next(3, 5);
    for (int i = 0; i < n; i++) {
      bool got = i == n - 1;
      P.eyes = "big";
      PFx f = K.Fx("snow", Head.x + dir * 34 * s, Head.y - 110 * s);
      f.vy = 46 * s;
      f.vx = -dir * 9 * s;
      f.life = 3.4f;
      f.size = 1.3f;
      double t0 = Now;
      while (Now - t0 < 3.2) {
        LookAt(f.x, f.y, false);
        P.bx = Cl((f.x - X) / u * 0.5f + (got ? 0 : 1.6f * Sin2(Now * 4)), -3, 3);
        if (Now - t0 > 1.1) {
          P.mouth = "tongue";
          P.lean = -9;
        }
        if (f.y > Head.y + (got ? 4 : 1) * u) break;
        yield return null;
      }
      K.fx.Remove(f);
      P.bx = 0;
      P.lean = 0;
      P.mouth = null;
      K.Spark(Head.x, Head.y + (got ? 3 : 0) * u, 4, Color.White);
      if (got) {
        P.eyes = "happy";
        SayV("flake.got");
        yield return 2;
      } else {
        P.eyes = "closed";
        q.v -= 2;
        yield return 0.6f;
        P.eyes = null;
        if (i == 0) SayV("flake.miss", 2);
        P.ly = -1;
        yield return Rnd(1.6, 3);
      }
    }
    P.eyes = null;
    P.ly = 0;
  }

  // ================= the edge of the screen, fishing =================
  // lies down at the edge and looks who is down there on the keys
  public IEnumerator PeekDeck() {
    if (surf != "ground") yield break;
    yield return Go(K.X0, Math.Abs(K.X0 - X) > 260 * s ? "trot" : "walk");
    if (surf != "ground") yield break;
    P.turn = 22;
    P.hip = 1.6f;
    P.lean = 12;
    P.ly = 1;
    yield return 1.4f;
    K.Out.Enqueue("wave");
    SayV("deck.hello");
    double t0 = Now;
    while (Now - t0 < 2.2) {
      P.a1 = 1.7f + 0.6f * Sin2(Now * 14);
      yield return null;
    }
    P.a1 = 0;
    P.hip = 3;
    P.lean = 0;
    P.loaf = 1;
    yield return Rnd(3, 6);
    P.lx = 0.7f * dir;
    yield return Rnd(1.5, 3);
    P.lx = -0.7f * dir;
    yield return Rnd(1.5, 3);
    P.lx = 0;
    SayV("deck.wait", 2);
    yield return 2.4f;
    P.loaf = 0;
    P.ly = 0;
    q.v += 2;
    yield return 0.5f;
  }
  // slips behind the edge of the screen, looks round it twice, and then "boo!"
  public IEnumerator EdgePeek() {
    if (surf != "ground") yield break;
    int side = X < (mon.work.Left + mon.work.Right) / 2f ? -1 : 1;
    float edge = side < 0 ? mon.work.Left : mon.work.Right;
    yield return Go(edge - side * 12 * u, Math.Abs(edge - X) > 300 * s ? "trot" : "walk");
    if (surf != "ground") yield break;
    P.eyes = "sly";
    P.turn = 10;
    LookCursor(false);
    yield return 1.2f;
    P.eyes = null;
    P.lx = P.ly = 0;
    freeX = true;
    clipL = mon.work.Left;
    clipR = mon.work.Right;
    try {
      yield return Go(edge + side * 13 * u, "sneak");
      act.prio = 2;
      X = edge + side * 13 * u;
      yield return Rnd(2, 4);
      dir = -side;
      P.turn = 40;
      for (int i = 0; i < 2; i++) {
        P.lean = 14;
        P.bx = -side * (6.5f + i);
        P.hip = i == 0 ? 3 : 1.6f;
        P.eyes = i == 0 ? "big" : "sly";
        yield return Rnd(1.0, 1.8);
        P.bx = 0;
        P.lean = 0;
        P.hip = 3;
        yield return Rnd(1.4, 3);
      }
      P.lean = 14;
      P.eyes = "big";
      P.bx = -side * 9.5f;
      P.a0 = P.a1 = 2;
      yield return 0.14f;
      SayV("peek.boo", 1);
      yield return 1.8f;
      P.bx = 0;
      P.lean = 0;
      P.a0 = P.a1 = 0;
      P.eyes = "happy";
      yield return For(1.2, delegate(float k) { P.q = 0.05f * Sin2(k * 40) * (1 - k); });
      yield return Go(edge - side * 34 * u, "trot");
    } finally {
      freeX = false;
      clipL = -1e9f;
      clipR = 1e9f;
      BackInside();
    }
    yield return 0.6f;
    P.eyes = null;
  }
  // fishes off the edge of a window: a long wait, a nibble or two, then a bite
  public IEnumerator Fishing() {
    if (surf != "win") yield break;
    int d = X - spanL < spanR - X ? -1 : 1;
    yield return Go(d < 0 ? spanL : spanR, "walk");
    if (surf != "win") yield break;
    dir = d;
    P.dangle = 1;
    P.turn = 30;
    P.hip = 3;
    hip.v -= 8;
    yield return 0.6f;
    P.h1 = "rod";
    P.a1 = 1.1f;
    P.f1 = 3;
    yield return 0.35f;
    V h = RodTip();
    float len = Math.Min(130 * s, mon.ground - Y - 20 * s);
    V b = new V(X + dir * 17 * u, Y + 4 * u);
    RopeOn(h, b, 8 * u, 8);
    rope.reel = -1;
    rope.pinB = false;
    rope.line = true;
    try {
      double t0 = Now, end = Now + Rnd(28, 75), nib = Now + Rnd(10, 20), look = 0;
      yield return For(0.9, delegate(float k) {
        rope.a = RodTip();
        RopeLen(Lerp(8 * u, len, Ease(k)));
      });
      SayV("fish.start", 2);
      float lx = 0.5f * dir, ly = 0.8f;
      while (Now < end && surf == "win") {
        rope.a = RodTip();
        if (Now > look) {
          look = Now + Rnd(2, 6);
          bool wan = Chance(0.35);
          lx = wan ? Rnd(-0.8, 0.8) : 0.5f * dir;
          ly = wan ? Rnd(-0.7, 0.2) : 0.8f;
        }
        P.lx = lx;
        P.ly = ly;
        P.lean = 1.5f * Sin2(Now * 1.1);
        if (Now > nib && Now < end - 7) {
          nib = Now + Rnd(14, 26);
          P.eyes = "big";
          P.lx = 0.5f * dir;
          P.ly = 1;
          t0 = Now;
          while (Now - t0 < 1.3 && surf == "win") {
            rope.a = RodTip();
            P.lean = -3 + 2 * Sin2(Now * 26);
            RopeLen(len + 5 * s * Math.Abs(Sin2(Now * 13)));
            yield return null;
          }
          RopeLen(len);
          P.eyes = null;
          SayV("fish.nibble", 2);
        }
        yield return null;
      }
      if (surf != "win") yield break;
      P.eyes = "big";
      SayV("fish.bite", 1);
      t0 = Now;
      while (Now - t0 < 2.6 && surf == "win") {
        float k = (float)(Now - t0) / 2.6f;
        rope.a = RodTip();
        P.lean = -12 + 6 * Sin2(Now * 22);
        P.a1 = 1.6f;
        RopeLen(Lerp(len, 14 * u, Ease(k * 1.2f - 0.2f) + 0.08f * Sin2(Now * 9) * (1 - k)));
        yield return null;
      }
    } finally {
      rope.on = false;
      if (P.h1 == "rod") P.h1 = null;
    }
    P.a1 = P.f1 = 0;
    P.eyes = null;
    P.lx = P.ly = 0;
    if (surf != "win") yield break;
    P.dangle = 0;
    P.lean = 0;
    yield return 0.2f;
    yield return Show(K.NewFind(1), false);
  }

  // ================= his house, and a small party =================
  // a while indoors: he looks out, moves the furniture, has a lie-down
  public IEnumerator HomeTime() {
    yield return GoInside();
    if (surf != "inside") yield break;
    yield return Rnd(3, 6);
    SayV("home.in", 2);
    double end = Now + Rnd(50, 130);
    while (Now < end && surf == "inside") {
      int c = rnd.Next(4);
      if (c == 0) {
        for (int i = 0; i < 3; i++) {
          K.homeBump = Now;
          yield return Rnd(0.35, 0.8);
        }
        SayV("home.move", 2);
        yield return Rnd(3, 6);
      } else if (c == 1 && end - Now > 25) {
        K.homeSleep = true;
        double w = Now + Rnd(12, 24), z = 0;
        while (Now < w && surf == "inside") {
          if (Now > z) {
            z = Now + 2.6;
            K.Zed(this, K.homeX + 6 * u, K.HomeTop() - 2 * u);
          }
          yield return null;
        }
        K.homeSleep = false;
        K.homeBump = Now;
        yield return 1.5f;
      } else {
        double w = Now + Rnd(5, 11), nx = 0;
        while (Now < w) {
          if (Fresh) LookCursor(false);
          else if (Now > nx) {
            nx = Now + Rnd(0.8, 2.5);
            P.lx = Rnd(-1, 1);
            P.ly = Rnd(-0.5, 0.5);
          }
          yield return null;
        }
      }
    }
    K.homeSleep = false;
    if (surf != "inside") yield break;
    yield return ComeOut();
    if (surf == "ground") {
      yield return 0.4f;
      yield return Stretch(false);
    }
  }
  // sweeps in front of the house, from one side to the other
  public IEnumerator Sweep() {
    if (surf != "ground") yield break;
    int side = X < K.homeX ? -1 : 1;
    yield return Go(K.homeX + side * 30 * u, "walk");
    if (surf != "ground") yield break;
    dir = -side;
    P.turn = 40;
    yield return 0.4f;
    P.h1 = "broom";
    for (int r = 0; r < 4; r++) {
      P.turn = 40;
      P.a1 = 0.6f;
      P.f0 = 2;
      for (int i = 0; i < 4; i++) {
        P.f1 = 3.4f;
        P.lean = 6;
        yield return 0.28f;
        P.f1 = 0.8f;
        P.lean = -3;
        for (int j = 0; j < 3; j++) K.Puff(X + dir * 9 * u, Y, dir, s);
        yield return 0.32f;
      }
      P.lean = 0;
      P.f1 = 1.4f;
      if (r == 1) {
        P.eyes = "closed";
        P.a0 = 1.6f;
        yield return 1.2f;
        P.a0 = 0;
        P.eyes = null;
        SayV("sweep.mid", 2);
        yield return 1.4f;
      }
      if (r == 3) break;
      Walkish();
      SetGait("walk");
      goalX = Room(X + dir * 17 * u);
      double t0 = Now;
      while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 5) {
        P.a1 = 0.6f;
        P.f1 = 2;
        yield return null;
      }
      if (surf != "ground") yield break;
    }
    P.h1 = null;
    P.a1 = P.f1 = P.f0 = 0;
    P.lean = 0;
    dir = K.homeX > X ? 1 : -1;
    P.turn = 40;
    yield return 0.8f;
    P.a1 = 1.4f;
    P.eyes = "happy";
    SayV("sweep.end", 2);
    yield return 2;
    P.a1 = 0;
    P.eyes = null;
    if (K.LifeOn) Li.Nature("tidy", 0.01);
  }
  // something Claude did is finished: a small party for it
  public IEnumerator Cheer() {
    if (surf == "inside") yield return ComeOut();
    if (!OnSurf) yield break;
    P.loaf = P.sit = P.dangle = 0;
    P.eyes = "happy";
    P.turn = 0;
    yield return 0.3f;
    P.hip = 1.5f;
    P.q = -0.16f;
    P.a0 = P.a1 = -0.6f;
    yield return 0.16f;
    P.hip = 3;
    P.q = 0;
    P.a0 = P.a1 = 2.4f;
    Hop(34);
    V h = Head;
    K.Confetti(h.x, h.y, 16);
    SayV("cheer", 1);
    while (surf == "air") yield return null;
    yield return 0.2f;
    yield return Hops(2, 18);
    if (surf == "ground") {
      int d = ToMiddle;
      for (int i = 0; i < 4; i++) {
        dir = i % 2 == 0 ? d : -d;
        P.turn = 34;
        P.a0 = i % 2 == 0 ? 2.2f : 0.6f;
        P.a1 = 2.8f - P.a0;
        Hop(9);
        while (surf == "air") yield return null;
        yield return 0.12f;
      }
    }
    if (!OnSurf) yield break;
    if (Chance(0.5)) yield return Flip(1);
    while (surf == "air") yield return null;
    if (!OnSurf) yield break;
    h = Head;
    K.Confetti(h.x, h.y, 10);
    P.a0 = P.a1 = 2;
    P.turn = 0;
    yield return 1.2f;
    P.a0 = P.a1 = 0;
    yield return Bow();
  }
}
