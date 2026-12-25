// Clawd the desktop pet: stories they play together, first batch: car football, the seesaw, sumo (the plank: clawd_pet_two4.cs).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  static IEnumerator Wait(double sec) { yield return sec; }
  // hops up into something a script holds in place; ends when he is there
  IEnumerator HopTo(Func<V> to, float apex, float T) {
    if (!OnSurf) yield break;
    yield return Windup(0.7f);
    if (!OnSurf) yield break;
    Lift();
    yield return Arc(to, apex * u, T);
    P.tuck = 0;
    P.a0 = P.a1 = 0.3f;
    P.f0 = P.f1 = 0;
    P.ly = 0;
    q.v -= 5;
  }

  // ================= car football =================
  // out of his pocket, down on the floor, it grows, he hops in
  IEnumerator CarOut(Car c, float x, int d) {
    yield return Go(x - d * 15 * u, "trot");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 40;
    yield return Bend(0.25f);
    c.x = X + d * 15 * u;
    c.y = Y;
    c.dir = d;
    c.grow = 0.42f;
    yield return Unbend();
    P.eyes = "star";
    yield return Inflate(c);
    if (!OnSurf) yield break;
    P.eyes = null;
    yield return HopIn(c, Car.SX, Car.SY);
    c.rockV += 90;
    c.Seat(this, Car.SX, Car.SY, 0);
  }
  void InCar(Car c) {
    c.Seat(this, Car.SX, Car.SY, 0);
    dir = c.dir;
    P.turn = 42;
    P.a1 = 0.2f;
    P.f1 = 1.4f;
    P.a0 = 0.2f;
    P.f0 = 1;
    P.tuck = 0.5f;
  }
  // 0 goal, and what a goal, 1 they hit each other instead and it rolls in by itself, 2 he wants to save it: own goal
  public IEnumerator D_Carball() {
    yield return K.MeetUp(30 * u, "walk");
    if (!K.Two2) yield break;
    Buddy o = K.B;
    int way = K.DuoWay(3), wi = Chance(0.5) ? 0 : 1;
    float lo = K.GroundMin(), hi = K.GroundMax(), half = Math.Min(200 * u, (hi - lo) / 2 - 12 * u), mid =
        Cl((X + o.X) / 2, lo + half, hi - half), fl = mon.ground;
    Buddy l = X <= o.X ? this : o, r = l == this ? o : this;
    int w0 = rnd.Next(2);
    // a challenge
    K.Facing2(44);
    Buddy ch = w0 == 0 ? this : o, an = ch == this ? o : this;
    ch.P.eyes = "sly";
    ch.P.a1 = 1.5f;
    ch.P.f1 = 1.4f;
    ch.q.v += 3;
    yield return 0.3f;
    ch.SayX("car.go");
    an.P.eyes = "big";
    yield return 2.2f;
    ch.P.a1 = ch.P.f1 = 0;
    if (!K.Two2) yield break;
    an.P.eyes = "grumpy";
    yield return K.Of(an, an.Nod(2));
    if (!K.Two2) yield break;
    yield return 0.3f;
    Thing gl = l.Put("goal", mid - half, 0), gr = r.Put("goal", mid + half, 0);
    gl.dir = 1;
    gr.dir = -1;
    gl.Facing(gl.view);
    gr.Facing(-gr.view);
    gl.q.n = 0;
    gr.q.n = 1;
    gl.grow = gr.grow = 0.02f;
    Car cl = new Car(l, 0), cr = new Car(r, 1);
    l.stuff.Add(cl);
    r.stuff.Add(cr);
    cl.grow = cr.grow = 0.02f;
    cl.x = cr.x = -9999;
    K.Facing2(40);
    P.eyes = o.P.eyes = "star";
    yield return K.Duet(l, l.Swell(gl), r.Swell(gr));
    if (!K.Two2) yield break;
    yield return K.Duet(l, l.CarOut(cl, mid - 118 * u, 1), r.CarOut(cr, mid + 118 * u, -1));
    if (surf != "wall" || o.surf != "wall") yield break;
    // it comes from above. Both of them have seen it, and the engines roar
    Thing ball = Air("bigball", mid, mon.scr.Top - 30 * u, 2);
    ball.keep = 0.1f;
    ball.walls = false;
    ball.fall = false;
    Spring sq = new Spring(0);
    ball.onHit = delegate(Thing z) {
      sq.v = Math.Min(9, Math.Abs(z.vy) / s * 0.03f);
      K.At(this, delegate { K.Dust(z.x, fl, 6, s); });
    };
    ball.onTick = delegate(Thing z) { z.q.c = Cl(sq.To(0, 6, 0.2f, K.dtNow), -0.2f, 0.32f); };
    Car[] c = { cl, cr };
    Buddy[] w = { l, r };
    double t0 = Now;
    int cnt = 0;
    while (Now - t0 < 3.0) {
      if (cnt < 3 && Now - t0 > 0.9 + 0.65 * cnt) {
        cnt++;
        cl.Jump(95 * s);
        cr.Jump(95 * s);
        l.q.v += 3;
        r.q.v += 3;
      }
      for (int i = 0; i < 2; i++) {
        Car a = c[i];
        Buddy b = w[i];
        a.Drive(0, K.dtNow);
        b.InCar(a);
        b.P.ly = Cl((ball.y - b.Y) / (90 * u), -1, 0);
        b.P.eyes = "half";
        if (Now - t0 > 0.9 && Chance(0.25)) {
          a.rockV += Rnd(-50, 50);
          K.At(b, delegate { K.Puff(a.x - a.dir * 15 * u, fl, -a.dir, s); });
        }
      }
      if (!ball.fall && Now - t0 > 1.9) ball.Throw(0, 200 * s, 0);
      if (surf != "wall" || o.surf != "wall") yield break;
      yield return null;
    }
    // kick-off: both at once, then back and forth. Each one only plays the ball towards the other one's goal; after
    // eight to eleven touches comes the last one
    float br = U(12), reach = br + U(15);
    int gs = wi == 0 ? 1 : -1;
    float gx = mid + gs * half;
    double[] cool = { 0, 0 }, turnAt = { 0, 0 };
    float land = 0;
    double p1 = 0;
    int[] side = { -1, 1 };
    double start = Now, over = 0, meet = 0, bang = 0;
    int touches = 0, need = rnd.Next(8, 12), phase = 0;
    bool goal = false;
    Action<Car> shoot = delegate(Car a) {
      float T = Cl(Math.Abs(gx - ball.x) / (900 * s), 0.35f, 0.75f);
      phase = 2;
      ball.vx = (gx - ball.x) / T;
      ball.vy = (fl - 5 * u - ball.y) / T - 500 * s * T;
      over = Now + T;
      a.Jump(150 * s);
    };
    while (Now - start < 34 && !goal) {
      float dt = K.dtNow;
      if (surf != "wall" || o.surf != "wall") yield break;
      if (phase == 0 && Now - start > 19) need = 0;
      for (int i = 0; i < 2; i++) {
        Car a = c[i];
        Buddy b = w[i];
        int home = i == 0 ? 1 : -1, face = 0;
        bool me = i == wi, behind = (ball.x - a.x) * home > 0;
        float v = 0, far = Math.Abs(ball.x - a.x), up = fl - ball.y;
        b.P.eyes = null;
        // round to the right side of it first
        if (phase == 0)
          v = behind ? home * (up > 40 * u && far < 45 * u ? 120 : far > 60 * u ? 370 : 270) * s : -home * 300 * s;
        // it is high up. Both step back, both take a run, both jump
        else if (phase == 1 && way == 1) {
          double left = meet - Now;
          if (left > 0.56) {
            float mark = ball.x + side[i] * 82 * u;
            v = Cl((mark - a.x) * 6, -430 * s, 430 * s);
            if (Math.Abs(mark - a.x) < 6 * u) {
              v = 0;
              face = -side[i];
            }
          } else {
            face = -side[i];
            v = -side[i] * Math.Max(0, far - 14.6f * u) / (float)Math.Max(0.06, left);
            if (left < 0.26) a.Jump(300 * s);
            b.P.eyes = "strain";
          }
        }   // he will save it!
        else if (phase == 1) {
          if (me) v = a.vx * 0.9f;
          else {
            v = Cl((land - a.x) * 7, -460 * s, 460 * s);
            if (Math.Abs(land - a.x) < 5 * u) {
              v = 0;
              face = -gs;
            }
            b.P.eyes = "strain";
          }
        } else if (way == 1) {
          v = a.y < a.Low0 - 1 ? a.vx : 0;
          b.P.eyes = Now - bang < 0.9 ? "swirl" : "big";
          if (Now - bang > 0.9) face = ball.x > a.x ? 1 : -1;
        } else {
          v = a.vx * 0.92f;
          if (!me) b.P.eyes = "big";
        }
        if (a.x < mid - half + 22 * u && v < 0 || a.x > mid + half - 22 * u && v > 0) v = 0;
        if (face != 0) a.dir = face;
        else if (Math.Abs(v) > 20 * s && Math.Sign(v) != a.dir && phase < 2 && Now > turnAt[i]) {
          a.dir = Math.Sign(v);
          turnAt[i] = Now + 0.4;
        }
        if (phase == 0 && behind && up > 22 * u && up < 52 * u && far < 30 * u && Chance(0.2)) a.Jump(300 * s);
        a.Drive(v, dt);
        if (a.y < a.Low0 - 1 && phase < 2) a.tilt = -10 * a.dir * Cl(-a.vy / (200 * s), -1, 1);
        b.InCar(a);
        b.P.ly = Cl((ball.y - br - a.y + 12 * u) / (60 * u), -1, 0.3f);
        if ((ball.x - a.x) * a.dir < 0) b.P.turn = -20;
        // touch
        float ddx = ball.x - a.x, ddy = ball.y - br - a.y + U(8);
        bool own = phase == 1 && way == 2 && !me;
        if (Now < cool[i] || !(phase == 0 && behind || own) || Math.Abs(ddx) > reach || Math.Abs(ddy) > br + U(9))
          continue;
        cool[i] = Now + 0.45;
        touches++;
        int hd = ddx > 0 ? 1 : -1;
        a.rockV -= 120;
        b.q.v -= 4;
        V hp = new V(ball.x - hd * br, ball.y - br);
        K.At(b, delegate {
          K.Spark(hp.x, hp.y, 6);
          PFx f = K.Fx("ring", hp.x, hp.y);
          f.life = 0.3f;
          f.size = 0.8f;
        });
        sq.v = 5;
        ball.rest = false;
        ball.fall = true;
        if (ball.y > fl - 2) ball.y = fl - 2;
        if (own) shoot(a);
        else if (touches < 3 && Math.Abs(c[1 - i].x - ball.x) < reach * 1.3f) {
          ball.vx = Rnd(-50, 50) * s;
          ball.vy = -Rnd(540, 640) * s;
          a.vx *= -0.5f;
          c[1 - i].vx *= -0.5f;
          cool[1 - i] = Now + 0.5;
        } else if (touches >= need && me) {
          if (way == 0) shoot(a);
          else if (way == 1) {
            phase = 1;
            ball.vx = 0;
            ball.vy = -800 * s;
            float y1 = fl - 20 * u - ball.y;
            meet = Now + (800 + Math.Sqrt(640000 + 2000 * y1 / s)) / 1000;
            int li = c[0].x <= c[1].x ? 0 : 1;
            side[li] = -1;
            side[1 - li] = 1;
          } else {
            phase = 1;
            p1 = Now;
            land = gx - gs * 70 * u;
            float T = 1.1f;
            ball.vx = (land - ball.x) / T;
            ball.vy = (fl - ball.y) / T - 500 * s * T;
          }
        } else {
          float T = Rnd(0.62f, 0.95f), tx = Cl(ball.x + hd * Rnd(45, 85) * u, mid - half * 0.55f, mid + half * 0.55f);
          ball.vx = (tx - ball.x) / T;
          ball.vy = (fl - ball.y) / T - 500 * s * T;
        }
        ball.av = ball.vx / br * 57.3f;
      }
      if (phase == 1 && way == 2 && Now - p1 > 2.2) shoot(c[1 - wi]);
      // side by side, not one in the other
      float dxc = cr.x - cl.x;
      if (phase != 1 && Math.Abs(dxc) < 33 * u && Math.Abs(cl.vx - cr.vx) < 130 * s && Math.Abs(cl.y - cr.y) < 8 * u) {
        float push = (dxc >= 0 ? 1 : -1) * 70 * u * dt;
        cl.x -= push;
        cr.x += push;
      }
      if (phase == 0 && Math.Abs(ball.x - mid) > half * 0.62f && (ball.x - mid) * ball.vx > 0)
        ball.vx *= Math.Max(0, 1 - 5 * dt);
      if (phase == 1 && way == 1 && Now >= meet) {
        phase = 2;
        bang = Now;
        float bx = ball.x, by = Math.Min(cl.y, cr.y) - U(8);
        K.At(this, delegate {
          K.Spark(bx, by, 14);
          PFx f = K.Fx("ring", bx, by);
          f.life = 0.4f;
          f.size = 1.7f;
        });
        for (int i = 0; i < 2; i++) {
          c[i].vx = side[i] * 240 * s;
          c[i].vy = -190 * s;
          if (c[i].y >= c[i].Low0 - 1) c[i].y -= 2;
          c[i].tilt = side[i] * 12;
          w[i].q.v -= 9;
        }
      }
      if (phase == 2 && way == 1 && Now - bang > 0.5) {
        ball.rest = false;
        ball.fall = true;
        ball.vx += (gs * 190 * s - ball.vx) * Math.Min(1, dt * 1.6f);
        if ((ball.x - gx) * gs > -4 * u) goal = true;
      } else if (phase == 2 && way != 1 && Now >= over) goal = true;
      yield return null;
    }
    ball.End();
    stuff.Remove(ball);
    Buddy hero = w[wi], other = w[1 - wi];
    Car hc = c[wi], oc = c[1 - wi];
    string col = gs > 0 ? "#3F8CFF" : "#FF8A2A";
    float ex = gx - gs * 5 * u;
    // light, smoke, confetti, and the one who stood nearest goes up like a pancake
    if (goal && way != 1) {
      K.At(this, delegate {
        for (int i = 0; i < 3; i++) {
          PFx f = K.Fx("ring", ex, fl - 14 * u);
          f.life = 0.5f + 0.15f * i;
          f.size = 1.6f + 1.5f * i;
          f.col = Ink.H(i == 1 ? "#FFFFFF" : col);
        }
        K.Confetti(ex, fl - 14 * u, 34);
        K.Dust(ex, fl, 12, s);
      });
      int sd = -gs;
      const float T = 0.8f;
      oc.y -= 2;
      oc.vy = -500 * T * s;
      hc.Jump(260 * s);
      t0 = Now;
      bool twice = false, over1 = false;
      while (Now - t0 < 1.6) {
        float dt = K.dtNow, k = Cl((float)(Now - t0) / T, 0, 1);
        if (surf != "wall" || o.surf != "wall") yield break;
        oc.Drive(k < 1 ? sd * 150 * s : 0, dt);
        if (k < 1) oc.tilt = sd * 360 * Ease(k);
        else if (!over1) {
          over1 = true;
          oc.tilt = 0;
        }
        other.P.eyes = "swirl";
        hc.Drive(Math.Abs(hc.x - oc.x) < 46 * u ? (hc.x > oc.x ? 1 : -1) * 170 * s : 0, dt);
        hc.x = Cl(hc.x, mid - half + 24 * u, mid + half - 24 * u);
        if (!twice && Now - t0 > 0.7) {
          twice = true;
          hc.Jump(210 * s);
        }
        l.InCar(cl);
        r.InCar(cr);
        if (k <= 1 && Now - t0 < T + 0.05) other.TurnTo(oc.tilt);
        hero.P.eyes = "happy";
        hero.P.a0 = hero.P.a1 = 2.2f;
        oc.x = Cl(oc.x, mid - half + 24 * u, mid + half - 24 * u);
        yield return null;
      }
      if (way == 0) {
        hero.SayX("car.win");
        yield return Riding(l, cl, r, cr, 2.3);
        if (surf != "wall" || o.surf != "wall") yield break;
        other.P.eyes = "grumpy";
        other.SayX("car.save");
        yield return Riding(l, cl, r, cr, 2.4);
      } else {
        other.P.eyes = "sad";
        yield return Riding(l, cl, r, cr, 0.7);
        hero.SayX("car.own");
        yield return Riding(l, cl, r, cr, 2.5);
      }
      if (surf != "wall" || o.surf != "wall") yield break;
      // a lap of honor: to one end, to the other end, right over the car that stands in the middle
      int hd = hc.x < oc.x ? 1 : -1, laps = 0;
      double tl = Now;
      while (laps < 3 && Now - tl < 9) {
        float dt = K.dtNow, far = (oc.x - hc.x) * hd;
        hc.dir = hd;
        hc.Drive(hd * (laps == 2 && Math.Abs(hc.x - mid) < 60 * u ? 120 : 380) * s, dt);
        oc.Drive(0, dt);
        if (far > 0 && far < 52 * u) hc.Jump(430 * s);
        if (hc.y < hc.Low0 - 1) hc.tilt = -9 * hd * Cl(-hc.vy / (300 * s), -1, 1);
        if ((hc.x - (mid + hd * (half - 48 * u))) * hd > 0) {
          hd = -hd;
          laps++;
          hc.vx *= 0.3f;
          hc.rockV += 80;
        }
        if (laps == 2 && Math.Abs(hc.x - mid) < 14 * u) laps = 3;
        l.InCar(cl);
        r.InCar(cr);
        hero.P.eyes = "happy";
        hero.P.a0 = hero.P.a1 = 2.1f + 0.3f * Sin2(Now * 12);
        other.LookAt(hc.x, hc.y - 10 * u, false);
        if ((hc.x - oc.x) * oc.dir < 0) other.P.turn = -20;
        if (surf != "wall" || o.surf != "wall") yield break;
        yield return null;
      }
      hero.P.a0 = hero.P.a1 = 0;
      other.P.lx = other.P.ly = 0;
      other.P.eyes = null;
      yield return Riding(l, cl, r, cr, 0.8);
    }   // nobody was near it
    else if (goal) {
      K.At(this, delegate { K.Confetti(ex, fl - 10 * u, 5); });
      P.eyes = o.P.eyes = "big";
      yield return Riding(l, cl, r, cr, 0.8);
      if (surf != "wall" || o.surf != "wall") yield break;
      cl.dir = cl.x < cr.x ? 1 : -1;
      cr.dir = -cl.dir;
      P.eyes = o.P.eyes = "half";
      yield return Riding(l, cl, r, cr, 0.9);
      hero.SayX("car.miss");
      yield return Riding(l, cl, r, cr, 1.5);
      other.P.eyes = "half";
      yield return Riding(l, cl, r, cr, 1.0);
      hero.P.eyes = other.P.eyes = "happy";
      yield return Riding(l, cl, r, cr, 0.6);
    }
    yield return Riding(l, cl, r, cr, 0.4);
    if (surf != "wall" || o.surf != "wall") yield break;
    // out, and the cars are toys again
    Goal s0 = new Goal(K, mon, cl.x), s1 = new Goal(K, mon, cr.x);
    int to = cl.x < cr.x ? 1 : -1;
    yield return K.Duet(l, l.HopOut(cl, s0, to * 19 * u), r.HopOut(cr, s1, -to * 19 * u));
    if (!K.Two2) yield break;
    P.eyes = o.P.eyes = null;
    yield return 0.3f;
    yield return K.Duet(l, l.ToyCar(cl), r.ToyCar(cr));
    if (!K.Two2) yield break;
    // and each one takes his own goal home
    yield return K.Duet(l, l.PutAway(gl, 22, "run"), r.PutAway(gr, 22, "run"));
    if (!K.Two2) yield break;
    yield return K.MeetUp(24 * u, "run");
    if (!K.Two2) yield break;
    if (goal && way != 1) {
      yield return K.Of(other, other.Nod(1));
      yield return K.Hug2();
    } else yield return K.Five2();
  }
  // small again, and into his pocket with it
  IEnumerator ToyCar(Car c) {
    if (c.gone || !OnSurf) yield break;
    dir = c.x >= X ? 1 : -1;
    P.turn = 44;
    yield return Deflate(c);
    yield return 0.15f;
    if (!OnSurf || c.gone) yield break;
    yield return Go(c.x - dir * 10 * u, "walk");
    if (!OnSurf || c.gone) yield break;
    dir = c.x >= X ? 1 : -1;
    yield return Bend(0.3f);
    c.End();
    stuff.Remove(c);
    yield return Unbend();
    yield return Stow(1);
  }
  IEnumerator Riding(Buddy l, Car cl, Buddy r, Car cr, double sec) {
    double t0 = Now;
    while (Now - t0 < sec && l.surf == "wall" && r.surf == "wall") {
      cl.Drive(0, K.dtNow);
      cr.Drive(0, K.dtNow);
      l.InCar(cl);
      r.InCar(cr);
      yield return null;
    }
  }

  // ================= a board over a stand: one up, one down =================
  // runs a script of his and does one thing more in every frame of it
  IEnumerator Along(IEnumerator e, Action f) {
    Co c = new Co();
    c.Start(e);
    try {
      while (c.Step(Now)) {
        f();
        yield return null;
      }
    } finally {
      c.Stop();
    }
  }
  static IEnumerator Then(IEnumerator e, Action f) {
    yield return e;
    f();
  }
  // a hat out of his pocket, up onto his head
  IEnumerator Don(string h) {
    yield return Fetch(1, "hat:" + h);
    P.a1 = 2.5f;
    P.f1 = 0.4f;
    P.ly = -0.5f;
    yield return 0.24f;
    Empty(1);
    K.Wear(this, h, 99);
    q.v -= 3;
    P.ly = 0;
    P.a1 = P.f1 = 0;
    P.eyes = "happy";
    yield return 0.5f;
    P.eyes = null;
  }
  // the cup is in his front paw: a sip, he looks pleased, another one
  IEnumerator Sips(int n) {
    for (int i = 0; i < n; i++) {
      yield return Hold(7.2f, -1.6f, Rnd(0.4, 0.8));
      yield return Hold(4.6f, -2.7f, 0.3);
      P.eyes = "closed";
      P.lean = -6;
      P.amt = 1;
      yield return Hold(4.4f, -3.2f, Rnd(0.8, 1.1));
      P.amt = 0;
      P.lean = 0;
      P.eyes = "happy";
      yield return Hold(7.2f, -1.6f, 0.8);
      P.eyes = null;
    }
  }
  // a dove sits there: he sneaks after it, it hops on, and in the end it is gone
  IEnumerator AfterDove(Thing dv, int aw) {
    float fl = Y;
    P.eyes = "star";
    for (int i = 0; i < 3; i++) {
      P.a1 = 0;
      P.f1 = 0;
      yield return Go(dv.x - aw * 15 * u, "sneak");
      if (!OnSurf) yield break;
      dir = aw;
      P.turn = 46;
      P.lean = 8;
      P.a1 = 1.1f;
      P.f1 = 2.6f;
      P.ly = 0.3f;
      yield return 0.75f;
      P.lean = 0;
      P.a1 = P.f1 = 0;
      P.ly = 0;
      if (i == 2) break;
      dv.q.a = 1;
      dv.dir = aw;
      float x0 = dv.x, x1 = Cl(x0 + aw * 13 * u, mon.Min, mon.Max);
      double t0 = Now;
      while (Now - t0 < 0.45) {
        float k = (float)((Now - t0) / 0.45);
        dv.x = Lerp(x0, x1, k);
        dv.y = fl - 5 * u * Sin2(k * Math.PI);
        LookAt(dv.x, dv.y, false);
        yield return null;
      }
      dv.x = x1;
      dv.y = fl;
      dv.q.a = 0;
      yield return 0.3f;
    }
    dv.q.a = 1;
    dv.vx = aw * 80 * s;
    dv.vy = -150 * s;
    dv.onTick = delegate(Thing w) {
      w.x += w.vx * K.dtNow;
      w.y += w.vy * K.dtNow;
      w.dir = aw;
      if (w.y < mon.scr.Top - 20 * u) w.End();
    };
    P.eyes = "big";
    double t1 = Now;
    while (Now - t1 < 1.5) {
      LookAt(dv.x, dv.y, false);
      if (Now - t1 > 0.6) {
        P.eyes = null;
        P.a1 = 1.9f;
        P.f1 = 0.9f * Sin2(Now * 15);
      }
      yield return null;
    }
    P.a1 = P.f1 = 0;
    P.lx = P.ly = 0;
  }
  // 0 through the roof and back under an umbrella, 1 one of them just gets off, and the other one finds something heavy, 2 perfect balance. Almost
  public IEnumerator D_Seesaw() {
    // pd = where p looks when he looks at the other one
    Buddy o = K.B;
    int way = K.DuoWay(3);
    Buddy p = Chance(0.5) ? this : o, z = p == this ? o : this;
    float w0 = K.GroundMin(), w1 = K.GroundMax(), need = Math.Min((way == 1 ? 84 : 52) * u, (w1 - w0) / 2 - 2 * u),
        mid = Cl((X + o.X) / 2, w0 + need, w1 - need), fl = mon.ground;
    int pd = p.X <= z.X ? 1 : -1;
    double t0;
    // one of them has an idea, the other one likes it
    p.dir = pd;
    z.dir = -pd;
    z.P.turn = 40;
    yield return K.Of(p, p.Think(1.4f));
    if (!K.Two2) yield break;
    p.P.eyes = "star";
    p.P.turn = 40;
    p.q.v += 3;
    p.SayX("seesaw.idea");
    yield return 1.8f;
    if (!K.Two2) yield break;
    z.P.eyes = "happy";
    yield return K.Of(z, z.Nod(2));
    p.P.eyes = z.P.eyes = null;
    if (!K.Two2) yield break;
    yield return K.Duet(p, p.Go(mid - pd * 20 * u, "trot"), z.Go(mid + pd * 36 * u, "trot"));
    if (!K.Two2) yield break;
    K.Facing2(44);
    Thing st = p.Put("stand", mid, 0);
    st.dir = 1;
    yield return K.Of(p, p.Unpack(st));
    if (!K.Two2) yield break;
    // one has the stand, the other one has the board. It is a long one
    Thing bd = new Thing(z, "board", z.X, z.Y, 1);
    bd.py = 0;
    bd.dir = 1;
    bd.Facing(90);
    bd.shadow = 0;
    bd.landY = fl;
    bd.grow = 0.02f;
    bool carried = true;
    bd.onTick = delegate(Thing w) {
      if (!carried) return;
      V h = z.Head;
      w.x = h.x;
      w.y = h.y + U(0.2f);
      w.tilt = z.RotDeg * 0.6f + 1.6f * Sin2(Now * 7) * (z.Moving ? 1 : 0.2f);
    };
    z.P.eyes = "star";
    z.P.turn = 128;
    z.P.a0 = z.P.a1 = -0.8f;
    yield return 0.32f;
    z.P.turn = 24;
    z.P.a0 = z.P.a1 = 2.4f;
    z.q.v += 5;
    p.P.eyes = "big";
    yield return K.Of(z, z.Swell(bd));
    if (!K.Two2) yield break;
    z.P.eyes = null;
    yield return 0.3f;
    yield return Along(K.Duet(p, p.Go(mid - pd * 28 * u, "walk"), z.Go(mid + pd * 25 * u, "walk")), delegate {
      z.P.a0 = z.P.a1 = 2.4f;
    });
    if (!K.Two2) yield break;
    p.P.eyes = null;
    K.Facing2(44);
    z.P.a0 = z.P.a1 = 2.4f;
    yield return 0.35f;
    z.P.hip = 1.7f;
    z.P.q = -0.1f;
    yield return 0.2f;
    if (!K.Two2) yield break;
    // up onto the stand with it. It fits, it wobbles, and down it goes on one side
    const float MAX = 17, SEAT = 19.5f;
    float ay = fl - U(8.7f), g = 1000 * s, bx = bd.x, by = bd.y, T = 0.52f, ang = 0, fallV = 0;
    int ps = -pd;
    carried = false;
    z.P.hip = 3.2f;
    z.P.q = 0;
    z.q.v += 5;
    z.P.a0 = z.P.a1 = 2.8f;
    t0 = Now;
    while (Now - t0 < T) {
      float e = (float)(Now - t0);
      bd.x = Lerp(bx, mid, e / T);
      bd.y = by + ((ay - by) / T - g * T / 2) * e + g * e * e / 2;
      bd.tilt = pd * 9 * Sin2(e / T * Math.PI);
      if (e > 0.2f) {
        z.P.a0 = z.P.a1 = 1.2f;
        z.P.hip = 3;
      }
      yield return null;
      if (!K.Two2) yield break;
    }
    bd.x = mid;
    bd.y = ay;
    z.P.a0 = z.P.a1 = 0;
    K.At(z, delegate {
      K.Dust(mid, ay, 6, s);
      K.Spark(mid, ay, 4);
    });
    t0 = Now;
    while (Now - t0 < 0.75) {
      float e = (float)(Now - t0);
      bd.tilt = 5 * Sin2(e * 15) * (1 - e / 0.75f);
      yield return null;
      if (!K.Two2) yield break;
    }
    while (ang * ps < MAX) {
      fallV += 200 * K.dtNow;
      ang += ps * fallV * K.dtNow;
      bd.tilt = ang;
      yield return null;
      if (!K.Two2) yield break;
    }
    ang = ps * MAX;
    bd.tilt = ang;
    K.At(p, delegate { K.Dust(mid + ps * U(25), fl, 6, s); });
    p.P.eyes = "big";
    p.Hop(5);
    while (p.surf == "air") yield return null;
    yield return 0.5f;
    if (!K.Two2) yield break;
    z.P.eyes = "happy";
    p.P.eyes = "happy";
    yield return 0.6f;
    Buddy l = X <= o.X ? this : o, r = l == this ? o : this;
    bool[] on = { false, false };
    float[] up = { 0, 0 };
    Func<Buddy, V> seat = delegate(Buddy b) { return bd.Feet(b, b == l ? -SEAT : SEAT, -1.6f, 0); };
    Action place = delegate {
      bd.tilt = ang;
      foreach (Buddy b in new Buddy[] { l, r }) {
        int i = b == l ? 0 : 1;
        if (!on[i]) continue;
        V v = seat(b);
        b.X = v.x;
        b.Y = v.y - up[i];
        b.dir = b == l ? 1 : -1;
        b.P.lean = ang * b.dir * 0.8f;
        b.P.tuck = 0.4f;
      }
    };
    Action hold = delegate {
      place();
      foreach (Buddy b in new Buddy[] { l, r })
        if (on[b == l ? 0 : 1]) {
          b.P.turn = 46;
          b.P.a1 = 0.5f;
          b.P.f1 = 3;
        }
    };
    Action<float> set = delegate(float a) { ang = a; };
    Func<float> get = delegate { return ang; };
    // his end is down: he just sits down on it. The other one's end is up there
    p.P.eyes = z.P.eyes = null;
    yield return K.Of(p, p.Go(mid - pd * 22 * u, "walk"));
    if (!K.Two2) yield break;
    yield return K.Of(p, p.HopTo(delegate { return seat(p); }, 4, 0.38f));
    if (p.surf != "wall") yield break;
    on[p == l ? 0 : 1] = true;
    yield return Along(K.Of(z, z.Go(mid + pd * 20 * u, "walk")), hold);
    if (p.surf != "wall" || z.surf != "ground") yield break;
    z.dir = -pd;
    z.P.turn = 46;
    t0 = Now;
    while (Now - t0 < 0.8) {
      hold();
      z.P.ly = -0.5f;
      z.P.eyes = "big";
      if (p.surf != "wall" || z.surf != "ground") yield break;
      yield return null;
    }
    // pushing does not bring it down
    z.P.ly = 0;
    t0 = Now;
    while (Now - t0 < 2.25) {
      float e = (float)(Now - t0), k = Math.Abs(Sin2(e / 0.75 * Math.PI));
      ang = ps * (MAX - 5.5f * k);
      hold();
      V end = bd.At(pd * 25.5f, -1.5f);
      z.P.on0 = z.P.on1 = true;
      z.P.w1 = new PointF(end.x, end.y);
      z.P.w0 = new PointF(end.x + pd * 3 * u, end.y);
      z.P.hip = 3.3f - 1.4f * k;
      z.P.q = 0.03f - 0.1f * k;
      z.P.eyes = "strain";
      z.P.sweat = e > 1;
      p.P.eyes = e > 0.8f ? "happy" : null;
      if (p.surf != "wall" || z.surf != "ground") yield break;
      yield return null;
    }
    ang = ps * MAX;
    hold();
    z.P.on0 = z.P.on1 = false;
    z.P.hip = 3;
    z.P.q = 0;
    z.P.eyes = "half";
    t0 = Now;
    while (Now - t0 < 0.9) {
      hold();
      p.P.q = 0.05f * Sin2(Now * 30);
      if (p.surf != "wall" || z.surf != "ground") yield break;
      yield return null;
    }
    p.P.q = 0;
    z.P.sweat = false;
    z.P.eyes = null;
    // a jump does
    yield return Along(K.Of(z, z.Go(mid + pd * 36 * u, "walk")), hold);
    if (p.surf != "wall" || z.surf != "ground") yield break;
    z.dir = -pd;
    z.P.turn = 46;
    z.P.eyes = "grumpy";
    yield return Along(Wait(0.6), hold);
    yield return Along(K.Of(z, z.Go(mid + pd * 25 * u, "run")), hold);
    if (p.surf != "wall" || z.surf != "ground") yield break;
    z.dir = -pd;
    yield return Along(K.Of(z, z.HopTo(delegate { return seat(z); }, 9, 0.5f)), hold);
    if (l.surf != "wall" || r.surf != "wall") yield break;
    on[z == l ? 0 : 1] = true;
    p.P.eyes = z.P.eyes = null;
    // whoever comes down sends the other one up
    float[] h0 = way == 0 ? new float[] { 2.5f, 4, 7, 11, 16, 22 } : way == 1 ? new float[] { 2.5f, 4, 6, 9, 9 }
        : new float[] { 2.5f, 3.5f, 5, 7, 4 };
    Buddy fly = p;
    for (int n = 0; n < h0.Length; n++) {
      yield return SeeSwing(l, r, fly, h0[n], hold, up, set, get, bd, fl);
      if (l.surf != "wall" || r.surf != "wall") yield break;
      Buddy low0 = fly == l ? r : l;
      if (n == 3) fly.SayX("seesaw");
      fly = low0;
    }
    if (way == 0) {
      // one too many: he goes and goes
      Buddy low = fly == l ? r : l;
      int fi = fly == l ? 0 : 1;
      float top = seat(fly).y - mon.scr.Top + 20 * u, v0 = (float)Math.Sqrt(2 * g * top);
      yield return SeeSwing(l, r, fly, 0, hold, up, set, get, bd, fl);
      if (l.surf != "wall" || r.surf != "wall") yield break;
      t0 = Now;
      fly.P.eyes = "big";
      while (up[fi] < top - 1 && Now - t0 < 3) {
        float e = (float)(Now - t0);
        if (e > v0 / g) break;
        up[fi] = v0 * e - g * e * e / 2;
        hold();
        fly.P.a0 = fly.P.a1 = 2.2f;
        low.P.ly = -1;
        low.P.eyes = "big";
        if (l.surf != "wall" || r.surf != "wall") yield break;
        yield return null;
      }
      // and now? The other one waits, all alone on his end. There is time for a cup of something
      up[fi] = top + 14 * u;
      Func<bool> off2 = delegate { return l.surf != "wall" || r.surf != "wall"; };
      yield return Along(Wait(1.5), hold);
      if (off2()) yield break;
      low.P.eyes = null;
      low.P.ly = 0;
      low.P.a1 = low.P.f1 = 0;
      low.P.turn = 8;
      t0 = Now;
      while (Now - t0 < 0.8) {
        place();
        low.LookCursor(false);
        yield return null;
      }
      low.P.lx = low.P.ly = 0;
      low.SayX("seesaw.gone");
      yield return Along(Wait(2.0), place);
      if (off2()) yield break;
      low.P.turn = 40;
      low.P.ly = -1;
      yield return Along(Wait(1.0), place);
      low.P.ly = 0;
      yield return Along(K.Of(low, low.Fetch(1, "cup")), place);
      if (off2()) yield break;
      low.P.turn = 26;
      yield return Along(K.Of(low, low.Sips(2)), place);
      if (off2()) yield break;
      low.P.on1 = low.P.front = false;
      low.P.a1 = 1;
      low.P.f1 = 1.5f;
      // there he comes, under an umbrella
      fly.P.h1 = "umbrella";
      fly.P.amt = 1;
      fly.P.a0 = 0;
      bool away2 = false;
      Co put = new Co();
      t0 = Now;
      while (up[fi] > 0 && Now - t0 < 12) {
        up[fi] = Math.Max(0, up[fi] - (up[fi] > 60 * u ? 105 * u : 26 * u + up[fi] * 0.7f) * K.dtNow);
        place();
        fly.P.turn = 46;
        fly.P.a1 = 2.4f;
        fly.P.f1 = 0;
        fly.P.lean = 9 * Sin2((Now - t0) * 2.4);
        fly.P.eyes = "happy";
        if (!away2 && up[fi] < top * 0.75f) {
          away2 = true;
          low.P.eyes = "big";
          put.Start(K.Of(low, low.Stow(1)));
        }
        if (!put.On || !put.Step(Now)) low.P.turn = 40;
        low.P.ly = -1;
        if (off2()) yield break;
        yield return null;
      }
      up[fi] = 0;
      // light as a leaf: nothing happens. They look at each other. Then he folds the umbrella
      t0 = Now;
      while (Now - t0 < 1.5) {
        hold();
        fly.P.a1 = 2.4f;
        fly.P.f1 = 0;
        low.P.ly = 0;
        low.P.eyes = Now - t0 > 0.5 ? "half" : "big";
        fly.P.eyes = Now - t0 > 0.8 ? null : "happy";
        if (off2()) yield break;
        yield return null;
      }
      t0 = Now;
      while (Now - t0 < 0.35) {
        fly.P.amt = 1 - (float)((Now - t0) / 0.35);
        hold();
        fly.P.a1 = 2.4f;
        yield return null;
      }
      fly.P.h1 = null;
      fly.P.a1 = 0;
      Buddy off = low, sits = fly;
      low.P.eyes = "big";
      yield return SeeSwing(l, r, off, 0, hold, up, set, get, bd, fl);
      if (off2()) yield break;
      int away = off == l ? -1 : 1;
      on[off == l ? 0 : 1] = false;
      off.scripted = false;
      off.surf = "air";
      off.fallFrom = off.Y;
      off.airSince = Now;
      off.VX = away * 110 * s;
      off.VY = -640 * s;
      off.tumble = true;
      off.av = away * 500;
      off.P.eyes = "big";
      off.P.a0 = off.P.a1 = 2;
      off.P.lean = 0;
      off.P.tuck = 0.4f;
      t0 = Now;
      while (off.surf == "air" && Now - t0 < 6) {
        hold();
        sits.P.eyes = "big";
        sits.LookAt(off.X, off.Y, false);
        if (sits.surf != "wall") yield break;
        yield return null;
      }
      off.P.tuck = 0;
      on[0] = on[1] = false;
      yield return K.Duet(off, off.Recover(0), sits.OffBoard(fl));
      if (!K.Two2) yield break;
      yield return K.Of(sits, sits.Go(off.X - away * 18 * u, "run"));
      if (!K.Two2) yield break;
      K.Facing2(44);
      sits.P.eyes = null;
      sits.SayX("seesaw.sorry");
      yield return 1.9f;
      if (!K.Two2) yield break;
      yield return K.Of(off, off.Giggle(1.0f));
      if (!K.Two2) yield break;
      yield return K.Hug2();
      if (!K.Two2) yield break;
      yield return PackSaw(sits, off, st, bd);
    } else if (way == 1) {
      // the one down there has seen something. He does not need the seesaw any more
      Buddy low = fly, high = fly == l ? r : l;
      int aw = low == l ? -1 : 1, hi = high == l ? 0 : 1, hs = -aw;
      t0 = Now;
      Thing dv = low.Air("dove", low.X + aw * 40 * u, fl - 34 * u, 2);
      dv.q.a = 1;
      dv.dir = -aw;
      dv.shadow = 0;
      while (Now - t0 < 1.1) {
        hold();
        float k = Ease((float)(Now - t0) / 0.95f);
        dv.x = low.X + aw * Lerp(44, 27, k) * u;
        dv.y = fl - 34 * u * (1 - k);
        if (Now - t0 > 0.3) {
          low.P.turn = -30;
          low.P.eyes = "big";
        }
        if (l.surf != "wall" || r.surf != "wall") yield break;
        yield return null;
      }
      dv.q.a = 0;
      dv.y = fl;
      dv.shadow = -1;
      low.P.eyes = "star";
      yield return Along(Wait(0.5), place);
      if (l.surf != "wall" || r.surf != "wall") yield break;
      low.P.tuck = 0;
      float lx = low.X + aw * 9 * u;
      on[low == l ? 0 : 1] = false;
      IEnumerator hop = low.Arc(delegate { return new V(lx, fl); }, 4 * u, 0.32f);
      float v1 = 0;
      bool down = false;
      t0 = Now;
      bool there = false;
      while (!there || !down) {
        if (!there && !hop.MoveNext()) {
          there = true;
          low.Down1(IntPtr.Zero, 3);
          low.dir = aw;
          low.P.turn = 46;
          low.P.eyes = "star";
        }
        if (!down) {
          v1 += 330 * K.dtNow;
          ang += hs * v1 * K.dtNow;
          if (ang * hs >= MAX) {
            ang = hs * MAX;
            down = true;
            high.Bonk(1.3f);
            K.At(high, delegate { K.Dust(high.X, fl, 8, s); });
          }
        }
        hold();
        if (!down) high.P.eyes = "big";
        if (high.surf != "wall" || Now - t0 > 3) yield break;
        yield return null;
      }
      // one of them goes after the dove, the other one sits there and has to think of something
      Thing an = null;
      float ex = 0;
      bool flown = false, alone = false;
      yield return K.Duet(low, Then(low.AfterDove(dv, aw), delegate { alone = true; }),
          high.Alone(hs, MAX, place, set, delegate { return alone; }, delegate(Thing a) { an = a; }));
      if (an == null || an.gone || high.surf != "wall" || low.surf != "ground") yield break;
      // it comes down on the other end, and up he goes
      V to = bd.At(aw * SEAT, -1.2f);
      float ax = an.x, a0y = an.y, T2 = 0.95f;
      t0 = Now;
      an.fall = false;
      while (Now - t0 < T2) {
        float e = (float)(Now - t0);
        an.x = Lerp(ax, to.x, e / T2);
        an.y = a0y + ((to.y - a0y) / T2 - g * T2 / 2) * e + g * e * e / 2;
        an.tilt = 0;
        hold();
        high.P.a1 = high.P.f1 = 0;
        high.P.eyes = "happy";
        high.LookAt(an.x, an.y, false);
        if (high.surf != "wall") yield break;
        yield return null;
      }
      t0 = Now;
      while (Now - t0 < 0.12) {
        ang = Lerp(hs * MAX, aw * MAX, (float)((Now - t0) / 0.12));
        hold();
        V a1 = bd.At(aw * SEAT, -1.2f);
        an.x = a1.x;
        an.y = a1.y;
        an.tilt = ang;
        yield return null;
      }
      ang = aw * MAX;
      hold();
      an.onTick = delegate(Thing w) {
        if (w.fall || flown) return;
        V a1 = bd.At(aw * SEAT, -1.2f);
        w.x = a1.x;
        w.y = a1.y;
        w.tilt = ang;
      };
      K.At(low, delegate {
        K.Dust(mid + aw * U(24), fl, 9, s);
        PFx f = K.Fx("ring", mid + aw * U(22), fl - 2 * u);
        f.life = 0.4f;
        f.size = 1.6f;
        f.col = Ink.H("#CDBB9F");
      });
      low.Hop(5);
      low.P.eyes = "big";
      float top = seat(high).y - mon.scr.Top + 20 * u, v0 = (float)Math.Sqrt(2 * g * top) * 1.15f;
      t0 = Now;
      while (up[hi] < top && Now - t0 < 3) {
        float e = (float)(Now - t0);
        up[hi] = v0 * e - g * e * e / 2;
        hold();
        high.P.a0 = high.P.a1 = 2.3f;
        high.P.f1 = 0;
        high.P.eyes = "big";
        if (high.surf != "wall") yield break;
        yield return null;
      }
      up[hi] = top + 14 * u;
      // the other one comes back. Something is different
      if (low.surf != "ground") {
        t0 = Now;
        while (low.surf == "air" && Now - t0 < 2) yield return null;
      }
      if (low.surf != "ground") yield break;
      low.dir = hs;
      low.P.turn = 44;
      yield return Along(Wait(0.7), place);
      low.P.eyes = null;
      yield return Along(K.Of(low, low.Go(mid + aw * 37 * u, "run")), place);
      if (low.surf != "ground" || high.surf != "wall") yield break;
      low.dir = hs;
      low.P.turn = 46;
      yield return Along(K.Of(low, low.LookTwice(an.x, an.y - 4 * u)), place);
      low.P.lx = low.P.ly = 0;
      yield return Along(K.Of(low, low.Go(mid + aw * 30.5f * u, "sneak")), place);
      if (low.surf != "ground" || high.surf != "wall") yield break;
      low.dir = hs;
      low.P.turn = 46;
      low.P.lean = 9;
      yield return Along(Wait(0.8), place);
      low.P.eyes = null;
      low.P.lean = 0;
      low.SayX("seesaw.anvil");
      yield return Along(Wait(2.1), place);
      for (int i = 0; i < 3; i++) {
        low.P.a1 = 1.1f;
        low.P.f1 = 3;
        low.P.lean = 6;
        yield return Along(Wait(0.1), place);
        V kn = low.Hand(1);
        K.At(low, delegate { K.Spark(kn.x + hs * u, kn.y, 2, Color.White); });
        low.P.f1 = 1.6f;
        low.P.lean = 2;
        yield return Along(Wait(0.16), place);
      }
      low.P.a1 = low.P.f1 = 0;
      low.P.lean = 0;
      low.P.turn = 12;
      low.LookCursor(false);
      yield return Along(Wait(0.9), place);
      if (low.surf != "ground" || high.surf != "wall") yield break;
      low.P.lx = low.P.ly = 0;
      // a shadow on the other end. One step back would be good now
      ex = seat(high).x;
      Thing sh = low.Put("shade", ex, 0);
      sh.shadow = 1;
      low.dir = hs;
      low.P.turn = 40;
      t0 = Now;
      while (Now - t0 < 0.9) {
        place();
        sh.shadow = 1 + 8 * (float)(Now - t0);
        low.P.ly = Now - t0 < 0.4 ? 0.4f : -1;
        if (Now - t0 > 0.4) low.P.eyes = "big";
        yield return null;
      }
      low.P.ly = 0;
      low.backwards = true;
      yield return Along(K.Of(low, low.Go(mid + aw * 48 * u, "walk")), place);
      low.backwards = false;
      if (low.surf != "ground" || high.surf != "wall") yield break;
      low.dir = hs;
      low.P.turn = 44;
      low.P.ly = -1;
      float vf = 260 * s;
      high.P.eyes = "big";
      while (up[hi] > 0) {
        vf += g * K.dtNow;
        up[hi] = Math.Max(0, up[hi] - vf * K.dtNow);
        place();
        high.P.turn = 30;
        high.P.a0 = high.P.a1 = 2.3f;
        high.flail = 0.9f;
        if (high.surf != "wall") yield break;
        yield return null;
      }
      sh.End();
      up[hi] = 0;
      high.P.a0 = high.P.a1 = 0;
      // and now it is the anvil's turn
      t0 = Now;
      high.q.v -= 8;
      while (Now - t0 < 0.1) {
        ang = Lerp(aw * MAX, hs * MAX, (float)((Now - t0) / 0.1));
        hold();
        yield return null;
      }
      ang = hs * MAX;
      hold();
      flown = true;
      high.Bonk(1.4f);
      K.At(high, delegate { K.Dust(high.X, fl, 9, s); });
      an.shadow = -1;
      an.onHit = delegate(Thing w) {
        if (w.hits > 1) return;
        low.Quake(w.x, fl, 1.4f);
      };
      an.Throw(aw * 40 * s, -(float)Math.Sqrt(2 * g * 48 * u), 0);
      t0 = Now;
      while (Now - t0 < 2.6 && !an.rest) {
        hold();
        high.P.eyes = "swirl";
        if (low.surf == "ground") {
          low.LookAt(an.x, an.y - 4 * u, false);
          low.P.eyes = "big";
        }
        if (high.surf != "wall") yield break;
        yield return null;
      }
      low.P.lx = low.P.ly = 0;
      t0 = Now;
      while (Now - t0 < 1.0 || low.surf == "air") {
        hold();
        high.P.eyes = "swirl";
        high.P.lean += 7 * Sin2(Now * 5);
        if (Now - t0 > 3) yield break;
        yield return null;
      }
      on[0] = on[1] = false;
      if (high.surf != "wall" || low.surf != "ground") yield break;
      yield return K.Duet(low, Wait(0.3), high.OffBoard(fl));
      if (!K.Two2) yield break;
      yield return K.Of(high, high.Shake());
      if (!K.Two2) yield break;
      low.P.eyes = null;
      yield return K.Of(low, low.Go(high.X + aw * 18 * u, "run"));
      if (!K.Two2) yield break;
      K.Facing2(44);
      high.P.eyes = "grumpy";
      yield return 0.8f;
      low.P.eyes = "sad";
      low.SayX("seesaw.sorry");
      yield return 2.0f;
      high.P.eyes = "half";
      yield return 0.6f;
      high.P.eyes = low.P.eyes = null;
      if (!K.Two2) yield break;
      yield return K.Hug2();
      if (!K.Two2) yield break;
      // he picks up the anvil with one paw. The other one had better be nice to him from now on
      yield return K.Duet(high, high.Beside(an.x, 14, "trot"), low.Go(mid + hs * 16 * u, "walk"));
      if (!K.Two2 || an.gone) yield break;
      low.dir = aw;
      low.P.turn = 44;
      yield return K.Of(high, high.Grab(an));
      if (!K.Two2) yield break;
      low.P.eyes = "big";
      yield return 0.6f;
      yield return K.Of(high, high.Stow(1));
      if (!K.Two2) yield break;
      low.P.eyes = null;
      yield return PackSaw(low, high, st, bd);
    } else {
      // slower, slower, and level
      float a0 = ang;
      t0 = Now;
      while (Now - t0 < 2.4) {
        float e = (float)(Now - t0);
        ang = a0 * (float)Math.Exp(-e * 1.5) * Cos2(e * 4.2);
        up[0] = up[1] = 0;
        hold();
        if (l.surf != "wall" || r.surf != "wall") yield break;
        yield return null;
      }
      // everything counts from now on: a hat, a cup
      Spring sa = new Spring(ang);
      Func<Buddy, float> load = delegate(Buddy b) {
        return (string.IsNullOrEmpty(b.costume) ? 0 : 1) + (b.P.h1 == "cup" ? 1 : 0);
      };
      float extra = 0;
      Action level = delegate {
        ang = Cl(sa.To(Cl(6.5f * (load(r) - load(l)), -MAX, MAX) + extra, 0.95f, 0.28f, K.dtNow), -MAX, MAX);
        place();
      };
      p.P.a1 = z.P.a1 = p.P.f1 = z.P.f1 = 0;
      t0 = Now;
      while (Now - t0 < 1.7) {
        level();
        foreach (Buddy b in new Buddy[] { l, r }) {
          b.P.eyes = "big";
          b.P.a0 = b.P.a1 = 1.3f;
          b.P.q = 0.06f;
          b.P.bx = 0.12f * Sin2(Now * 40 + b.id);
        }
        if (l.surf != "wall" || r.surf != "wall") yield break;
        yield return null;
      }
      foreach (Buddy b in new Buddy[] { l, r }) {
        b.P.eyes = null;
        b.P.a0 = b.P.a1 = 0;
        b.P.q = b.P.bx = 0;
      }
      string[] hats = { "tophat", "cowboy", "party", "crown", "chef", "propeller", "wizard", "beret" };
      int h1 = rnd.Next(hats.Length), h2 = (h1 + 1 + rnd.Next(hats.Length - 1)) % hats.Length;
      Func<bool> lost = delegate { return l.surf != "wall" || r.surf != "wall"; };
      p.P.eyes = "sly";
      yield return Along(Wait(0.5), level);
      yield return Along(K.Of(p, p.Don(hats[h1])), level);
      if (lost()) yield break;
      z.P.eyes = "big";
      yield return Along(Wait(1.1), level);
      z.P.eyes = "sly";
      yield return Along(Wait(0.5), level);
      yield return Along(K.Of(z, z.Don(hats[h2])), level);
      if (lost()) yield break;
      p.P.eyes = "half";
      yield return Along(Wait(0.9), level);
      yield return Along(K.Of(z, z.Fetch(1, "cup")), level);
      if (lost()) yield break;
      p.P.eyes = "big";
      yield return Along(Wait(0.7), level);
      p.P.eyes = null;
      yield return Along(K.Of(p, p.Fetch(1, "cup")), level);
      if (lost()) yield break;
      yield return Along(Wait(0.6), level);
      p.P.turn = z.P.turn = 30;
      yield return Along(K.Duet(p, p.Sips(2), z.Sips(2)), level);
      if (lost()) yield break;
      p.SayX("seesaw.level");
      yield return Along(Wait(2.0), level);
      if (lost()) yield break;
      // a dove. Not on the board, please
      Thing dv = Air("dove", mid + 62 * u, fl - 74 * u, 2);
      dv.q.a = 1;
      dv.dir = -1;
      dv.shadow = 0;
      t0 = Now;
      int side = Chance(0.5) ? 1 : -1;
      while (Now - t0 < 2.1) {
        float k = Ease((float)(Now - t0) / 2.1f);
        V e = bd.At(side * 25.5f, -2.4f);
        dv.x = Lerp(mid + 62 * u, e.x, k);
        dv.y = Lerp(fl - 74 * u, e.y, k) + 1.5f * u * Sin2(k * 9);
        level();
        foreach (Buddy b in new Buddy[] { l, r }) {
          b.P.eyes = "big";
          b.P.ly = -0.6f;
          b.P.lx = Cl((dv.x - b.X) / (30 * u), -1, 1);
        }
        if (lost()) yield break;
        yield return null;
      }
      // it sits down on it
      dv.q.a = 0;
      dv.dir = side;
      Buddy dn = side > 0 ? r : l, hi2 = side > 0 ? l : r;
      float slide = 0, v2 = 0;
      List<Thing> flew = new List<Thing>(), cups = new List<Thing>();
      string hatL = l.costume, hatR = r.costume;
      t0 = Now;
      ang = Cl(ang, -2, 2);
      while (Now - t0 < 3 && slide < 1) {
        float e = (float)(Now - t0);
        if (e > 0.7f) {
          v2 += 34 * K.dtNow;
          ang = side * Math.Min(MAX, Math.Max(0, ang * side) + v2 * K.dtNow);
        }
        place();
        dn.P.eyes = hi2.P.eyes = "big";
        V dp = bd.At(side * 25.5f, -2.4f);
        if (dv.q.a == 0) {
          dv.x = dp.x;
          dv.y = dp.y;
        }
        if (lost()) yield break;
        if (Math.Abs(ang) > 11) {
          if (dv.q.a == 0) {
            dv.q.a = 1;
            float gx = dv.x, gy = dv.y;
            double t9 = Now;
            dv.onTick = delegate(Thing w) {
              float e9 = (float)(Now - t9);
              if (e9 < 4.2f) {
                w.x = gx + side * 30 * u * Ease(e9 / 1.4f);
                w.y = gy - 34 * u * Ease(e9 / 1.4f) + 2 * u * Sin2(e9 * 5);
                w.dir = e9 < 1.4f ? side : -side;
              } else {
                float k9 = Ease((e9 - 4.2f) / 1.6f);
                w.dir = -side;
                w.x = Lerp(gx + side * 30 * u, mid, k9);
                w.y = Lerp(gy - 34 * u, ay - U(1.4f), k9);
                if (k9 >= 1) w.q.a = 0;
              }
            };
            foreach (Buddy b in new Buddy[] { l, r }) {
              if (b.P.h1 == "cup") {
                Thing c = b.Toss(1, -b.dir * Rnd(30, 60) * s, -260 * s, b.dir * 400);
                if (c != null) {
                  cups.Add(c);
                  V cp = new V(c.x, c.y);
                  b.Splash(cp.x, cp.y, 7, 0.7f, "#7A4A2A");
                }
              }
              b.P.on1 = b.P.front = false;
              b.P.a1 = 0;
              b.P.amt = 0;
              Thing ht = b.Air("hat:" + b.costume, b.Head.x, b.Head.y, 2);
              ht.walls = false;
              ht.shadow = 0;
              ht.landY = fl + 9999;
              ht.Throw(-b.dir * 14 * s, -980 * s, 0);
              ht.onTick = delegate(Thing w) {
                if (w.glide == 0 && w.fall && w.vy > 0) {
                  w.glide = 74;
                  w.av = 0;
                }
              };
              flew.Add(ht);
              b.costume = null;
            }
          }
          slide = Math.Min(1, slide + K.dtNow * (0.6f + slide * 4));
          V at = bd.Feet(hi2, (hi2 == l ? -1 : 1) * Lerp(SEAT, -SEAT + 17.5f, Ease(slide)), -1.6f, 0);
          hi2.X = at.x;
          hi2.Y = at.y;
          hi2.P.a0 = hi2.P.a1 = 1.8f;
        }
        yield return null;
      }
      on[0] = on[1] = false;
      dn.q.v -= 6;
      hi2.q.v -= 6;
      dn.Stars(4);
      foreach (Buddy b in new Buddy[] { dn, hi2 }) {
        b.P.lean = 0;
        b.P.tuck = 0;
        b.scripted = false;
        b.surf = "air";
        b.fallFrom = b.Y;
        b.airSince = Now;
        b.VX = side * (b == dn ? 150 : 60) * s;
        b.VY = -(b == dn ? 170 : 210) * s;
        b.tumble = true;
        b.av = side * (b == dn ? 420 : 380);
      }
      // the board is level now: there is nobody on it
      Spring sb = new Spring(ang);
      bd.onTick = delegate(Thing w) {
        ang = sb.To(0, 0.9f, 0.22f, K.dtNow);
        w.tilt = ang;
      };
      while (l.surf == "air" || r.surf == "air") yield return null;
      yield return K.Duet(dn, dn.Recover(0), hi2.Recover(0));
      if (!K.Two2) yield break;
      K.Facing2(40);
      yield return K.Duet(hi2, hi2.Go(Room(mid + side * 34 * u), "walk"), dn.Go(Room(mid + side * 56 * u), "walk"));
      if (!K.Two2) yield break;
      K.Facing2(40);
      // their hats come down again. Each one on the wrong head
      if (flew.Count == 2) {
        yield return K.Duet(l, l.SailsDown(flew[1], 74, 8), r.SailsDown(flew[0], 74, 8));
        if (!K.Two2) yield break;
        foreach (Thing w in flew) w.End();
        K.Wear(l, hatR, 99);
        K.Wear(r, hatL, 99);
        l.P.ly = r.P.ly = -1;
        yield return 0.9f;
        l.P.ly = r.P.ly = 0;
        K.Facing2(44);
        l.P.eyes = r.P.eyes = "big";
        yield return 0.9f;
      }
      p.P.eyes = z.P.eyes = null;
      yield return K.Duet(p, p.Giggle(1.3f), z.Giggle(1.5f));
      if (!K.Two2) yield break;
      // and who sits up there, perfectly level?
      int bs = p.X <= mid ? 1 : -1;
      p.dir = bs;
      z.dir = z.X <= mid ? 1 : -1;
      p.P.turn = z.P.turn = 46;
      yield return 0.5f;
      p.P.eyes = z.P.eyes = "big";
      yield return 1.3f;
      if (!K.Two2) yield break;
      p.P.eyes = z.P.eyes = "happy";
      yield return 0.9f;
      p.P.eyes = z.P.eyes = null;
      int sp = p.X <= mid ? -1 : 1;
      yield return K.Duet(p, p.Beside(mid, 30, "sneak"), z.PickUp(cups));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Go(Room(mid - sp * 32 * u), "walk"));
      if (!K.Two2) yield break;
      K.Facing2(44);
      yield return 0.4f;
      if (!dv.gone) {
        dv.q.a = 1;
        int fd = p.dir;
        dv.onTick = delegate(Thing w) {
          w.x += fd * 90 * s * K.dtNow;
          w.y -= 170 * s * K.dtNow;
          w.dir = fd;
          if (w.y < mon.scr.Top - 20 * u) w.End();
        };
      }
      p.P.a1 = 1.9f;
      t0 = Now;
      while (Now - t0 < 1.0) {
        p.P.f1 = 0.9f * Sin2(Now * 15);
        p.P.ly = -0.8f;
        z.P.ly = -0.8f;
        yield return null;
      }
      p.P.a1 = p.P.f1 = 0;
      p.P.ly = z.P.ly = 0;
      if (!K.Two2) yield break;
      bd.onTick = null;
      yield return K.Duet(p, p.HatOff(null), z.HatOff(null));
      if (!K.Two2) yield break;
      yield return PackSaw(p, z, st, bd);
    }
    P.eyes = o.P.eyes = null;
    yield return 0.4f;
  }
  // all by himself on a seesaw: he pushes himself off, that is no fun. Then he throws something heavy on the other end
  IEnumerator Alone(int side, float MAX, Action place, Action<float> set, Func<bool> ready, Action<Thing> thrown) {
    double t0 = Now;
    while (Now - t0 < 1.2) {
      place();
      P.turn = 46;
      P.eyes = "x";
      yield return null;
    }
    P.eyes = "big";
    P.ly = -0.5f;
    yield return Along(Wait(1.0), place);
    P.ly = 0;
    P.eyes = "half";
    yield return Along(Wait(0.7), place);
    float[] up1 = { 7, 10 };
    foreach (float a in up1) {
      P.eyes = "strain";
      P.q = -0.12f;
      yield return Along(Wait(0.16), place);
      P.q = 0;
      q.v += 5;
      float T = 0.3f + a * 0.03f;
      t0 = Now;
      while (Now - t0 < T) {
        float k = (float)((Now - t0) / T);
        set(side * (MAX - a * 4 * k * (1 - k)));
        place();
        P.turn = 46;
        P.a1 = 0.5f;
        P.f1 = 3;
        if (surf != "wall") yield break;
        yield return null;
      }
      set(side * MAX);
      place();
      q.v -= 5;
      K.At(this, delegate { K.Dust(X, mon.ground, 3, s); });
      P.eyes = "half";
      P.a1 = P.f1 = 0;
      yield return Along(Wait(0.45), place);
      if (surf != "wall") yield break;
    }
    P.turn = 12;
    yield return Along(Sigh(), place);
    if (surf != "wall") yield break;
    P.turn = 16;
    P.lx = 0.7f * dir;
    P.ly = -0.9f;
    yield return Along(Wait(0.9), place);
    P.lx = P.ly = 0;
    P.eyes = "star";
    q.v += 4;
    yield return Along(Wait(0.6), place);
    P.eyes = "sly";
    yield return Along(Fetch(2, "anvil"), place);
    if (surf != "wall") yield break;
    q.v -= 6;
    P.eyes = "strain";
    P.sweat = true;
    P.turn = 40;
    t0 = Now;
    while (Now - t0 < 1.1 || !ready() && Now - t0 < 9) {
      place();
      P.a0 = P.a1 = 2.4f;
      P.q = -0.1f + 0.02f * Sin2(Now * 30);
      if (surf != "wall") yield break;
      yield return null;
    }
    P.sweat = false;
    P.q = 0.05f;
    q.v += 6;
    if (surf != "wall") yield break;
    Thing an = Toss(2, 0, 0, 0, 2);
    P.a0 = P.a1 = 1.6f;
    if (an != null) {
      an.fall = false;
      an.walls = false;
      an.shadow = 0;
      an.tilt = 0;
      thrown(an);
    }
  }
  // goes from one to the next and puts them into his pocket
  IEnumerator PickUp(List<Thing> l) {
    foreach (Thing t in l) {
      if (t.gone || !OnSurf) continue;
      yield return Beside(t.x, 11, "trot", 0);
      if (!OnSurf || t.gone) yield break;
      P.lean = 8;
      yield return 0.12f;
      P.lean = 0;
      yield return Grab(t);
      yield return Stow(1);
    }
  }
  // paw to paw, a short one, no words
  IEnumerator TapPaws(Buddy p, Buddy z) {
    yield return K.MeetUp(19 * u, "walk");
    if (!K.Two2) yield break;
    foreach (Buddy b in new Buddy[] { p, z }) {
      b.P.turn = 46;
      b.P.a1 = 1.3f;
      b.P.f1 = 1.2f;
      b.P.lean = -4;
    }
    yield return 0.35f;
    V a = p.Hand(1), c = z.Hand(1);
    PointF m = new PointF((a.x + c.x) / 2, (a.y + c.y) / 2);
    foreach (Buddy b in new Buddy[] { p, z }) {
      b.P.on1 = true;
      b.P.w1 = m;
      b.P.lean = 5;
      b.P.eyes = "happy";
    }
    yield return 0.09f;
    if (!K.Two2) yield break;
    K.At(p, delegate { K.Spark(m.X, m.Y, 5); });
    p.q.v += 3;
    z.q.v += 3;
    yield return 0.3f;
    foreach (Buddy b in new Buddy[] { p, z }) {
      b.P.on1 = false;
      b.P.a1 = b.P.f1 = 0;
      b.P.lean = 0;
    }
    yield return 1.0f;
    p.P.eyes = z.P.eyes = null;
    yield return 0.3f;
  }
  // board and stand go into the little suitcase together. The other one looks on
  IEnumerator PackSaw(Buddy q0, Buddy other, Thing st, Thing bd) {
    if (st.gone || bd.gone || !K.Two2) yield break;
    bd.onTick = delegate(Thing w) {
      w.grow = st.grow;
      w.y = st.y - U(8.7f) * st.grow;
      if (st.gone) w.End();
    };
    yield return K.Of(q0, q0.Beside(st.x, 14, "walk"));
    if (!K.Two2 || st.gone) yield break;
    yield return 0.3f;
    yield return K.Of(q0, q0.Pack(st));
    if (!K.Two2) yield break;
    yield return K.Of(q0, q0.Dusting());
    if (!K.Two2) yield break;
    K.Facing2(40);
    q0.P.eyes = other.P.eyes = "happy";
    yield return 0.9f;
    q0.P.eyes = other.P.eyes = null;
  }
  // the one who is up comes down on his end, the board swings over, and up goes the other one, h of his pixels above his seat (0 = the board only)
  IEnumerator SeeSwing(Buddy l, Buddy r, Buddy fly, float h, Action hold, float[] up, Action<float> set,
      Func<float> get, Thing bd, float fl) {
    const float MAX = 17;
    Buddy down = fly == l ? r : l;
    int side = down == l ? -1 : 1, fi = fly == l ? 0 : 1;
    float a0 = get();
    double t0 = Now;
    down.q.v -= 4;
    float T = Math.Abs(a0 - side * MAX) / 34 * 0.2f + 0.02f;
    while (Now - t0 < T) {
      float k = (float)Math.Min(1, (Now - t0) / T);
      set(Lerp(a0, side * MAX, k * k));
      hold();
      if (l.surf != "wall" || r.surf != "wall") yield break;
      yield return null;
    }
    set(side * MAX);
    hold();
    down.q.v -= 5 + h * 0.2f;
    K.At(down, delegate { K.Dust(bd.x + side * U(24), fl, 4, s); });
    if (h <= 0) yield break;
    float g = 1000 * s, v = (float)Math.Sqrt(2 * g * h * u), T2 = 2 * v / g;
    fly.q.v += 5;
    t0 = Now;
    while (Now - t0 < T2) {
      float e = (float)(Now - t0);
      up[fi] = Math.Max(0, v * e - g * e * e / 2);
      hold();
      fly.P.eyes = h > 9 ? "big" : "happy";
      fly.P.tuck = 0.7f;
      if (h > 5) {
        fly.P.a0 = fly.P.a1 = 2.2f;
        fly.P.f1 = 0;
      }
      down.P.eyes = "happy";
      down.P.ly = Cl(-up[fi] / (14 * u), -1, 0);
      fly.P.ly = 0.5f;
      if (l.surf != "wall" || r.surf != "wall") yield break;
      yield return null;
    }
    up[fi] = 0;
    down.P.ly = fly.P.ly = 0;
  }
  // off the board, onto the floor beside it
  IEnumerator OffBoard(float fl) {
    if (surf != "wall") yield break;
    P.loaf = 0;
    P.q = 0;
    float x1 = Cl(X - dir * 14 * u, mon.Min, mon.Max);
    P.a0 = P.a1 = 1.6f;
    P.f1 = 0;
    yield return Arc(delegate { return new V(x1, fl); }, 5 * u, 0.36f);
    Down1(IntPtr.Zero, 5);
    P.a0 = P.a1 = 0;
    yield return 0.2f;
  }

  // ================= sumo =================
  // one foot up, down it comes, then the other one. pow: how much of a thump it is
  IEnumerator Stomp(float pow) {
    P.eyes = "half";
    P.turn = 14;
    for (int i = 0; i < 2; i++) {
      int sd = i == 0 ? 1 : -1;
      P.hip = 1.8f;
      P.a0 = P.a1 = -0.4f;
      yield return 0.24f;
      P.hip = 3;
      P.lean = 15 * sd;
      P.a0 = P.a1 = 0.8f;
      yield return 0.42f;
      P.lean = 0;
      P.hip = 1.6f;
      q.v -= 7 * pow;
      K.Dust(X + sd * dir * 5 * u, Y, (int)(5 * pow), s);
      yield return 0.26f;
    }
    P.hip = 3;
    P.a0 = P.a1 = 0;
    P.eyes = null;
  }
  // turns his back for a moment, and then he is a wrestler. And back again
  IEnumerator Dress(string h) {
    P.eyes = null;
    P.a0 = P.a1 = 0;
    P.turn = 150;
    yield return 0.35f;
    for (int i = 0; i < 3; i++) {
      P.bx = i % 2 == 0 ? 0.6f : -0.6f;
      P.a0 = i % 2 == 0 ? 0.9f : 0.2f;
      P.a1 = i % 2 == 0 ? 0.2f : 0.9f;
      q.v += i % 2 == 0 ? 3 : -3;
      if (i == 1) {
        if (h == null) costume = null;
        else K.Wear(this, h, 200);
        K.At(this, delegate { K.Dust(X, Y, 4, s); });
      }
      yield return 0.17f;
    }
    P.bx = 0;
    P.a0 = P.a1 = 0;
    P.turn = 12;
    q.v += 5;
    yield return 0.3f;
  }
  // a pinch of salt into the ring. n = how many grains, far = how far
  IEnumerator Salt(int n, float far) {
    P.turn = 40;
    P.a1 = -0.9f;
    P.f1 = -0.6f;
    P.lean = -7;
    yield return 0.42f;
    P.a1 = 1.9f;
    P.f1 = 2.4f;
    P.lean = 7;
    q.v += 2;
    V h = Hand(1);
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("crumb", h.x + Rnd(-1, 1) * u, h.y + Rnd(-1, 1) * u);
        f.vx = dir * Rnd(0.35, 1.15) * far * s;
        f.vy = -Rnd(120, 250) * s;
        f.g = 620 * s;
        f.life = Rnd(1.0, 1.9);
        f.size = Rnd(0.8, 1.6);
        f.floor = Y - 1;
        f.col = Ink.H(i % 4 == 0 ? "#D5DBE8" : "#FFFFFF");
      }
    });
    yield return 0.5f;
    P.a1 = P.f1 = 0;
    P.lean = 0;
    yield return 0.25f;
  }
  // down on their haunches, nose to nose
  void Crouch() {
    P.turn = 50;
    P.hip = 1.3f;
    P.lean = 12;
    P.a0 = P.a1 = -1.2f;
    P.f1 = 2;
    P.eyes = "grumpy";
  }
  IEnumerator StareDown(Buddy a, Buddy b, float sec) {
    a.Crouch();
    b.Crouch();
    double t0 = Now;
    while (Now - t0 < sec) {
      a.P.bx = 0.12f * Sin2(Now * 40);
      b.P.bx = 0.12f * Sin2(Now * 44);
      if (!K.Two2) yield break;
      yield return null;
    }
    a.P.bx = b.P.bx = 0;
  }
  // they run at each other: thump. d = which way p looks
  IEnumerator Clash(Buddy p, Buddy z, int d, float mid, float gap) {
    foreach (Buddy b in new Buddy[] { p, z }) {
      b.P.hip = 3;
      b.P.lean = 16;
      b.SetGait("dash");
      b.goalX = mid - (b == p ? d : -d) * gap / 2;
      K.At(b, delegate { K.Dust(b.X, b.Y, 5, s); });
    }
    double t0 = Now;
    while (Math.Abs(p.X - z.X) > gap + 2 * u && Now - t0 < 1.6) yield return null;
    if (!K.Two2) yield break;
    p.goalX = z.goalX = float.NaN;
    p.q.v -= 7;
    z.q.v -= 7;
    V m0 = new V((p.X + z.X) / 2, mon.ground - 7 * u);
    K.At(p, delegate {
      PFx f = K.Fx("ring", m0.x, m0.y);
      f.life = 0.35f;
      f.size = 1.2f;
      K.Spark(m0.x, m0.y, 8);
    });
  }
  // chest to chest. They sway, the dust flies, and by the end the whole heap has moved "drift" of his pixels towards z's side
  IEnumerator Heave(Buddy p, Buddy z, int d, float gap, double dur, float drift) {
    float fl = mon.ground, mx = (p.X + z.X) / 2, vel = 0;
    double t0 = Now;
    while (Now - t0 < dur) {
      float e = (float)(Now - t0), k = e / (float)dur, sway = (Sin2(e * 4.1) + 0.6f * Sin2(e * 7.3 + 1)) * 9 * u,
          push = d * drift * u / (float)dur * 2 * k;
      vel += (sway + push - vel) * Math.Min(1, K.dtNow * 6);
      mx += vel * K.dtNow;
      float sq = 0.03f * Sin2(e * 31);
      for (int i = 0; i < 2; i++) {
        Buddy b = i == 0 ? p : z;
        int sd = i == 0 ? d : -d;
        b.dir = sd;
        b.X = mx - sd * (gap / 2 - 0.6f * u * Math.Abs(Sin2(e * 9)));
        b.VX = 0;
        b.goalX = float.NaN;
        b.P.turn = 58;
        b.P.f1 = 3;
        b.P.a1 = 0.7f;
        b.P.a0 = 0.6f;
        b.P.f0 = 2.4f;
        b.P.lean = 13 + 5 * Sin2(e * 6 + i * 2);
        b.P.hip = 2 + 0.4f * Sin2(e * 7 + i);
        b.P.q = -0.06f + (i == 0 ? sq : -sq);
        b.P.eyes = "strain";
        b.P.sweat = e > 1.2f;
        if (Chance(0.06))
          K.At(b, delegate { K.Puff(b.X - sd * 5 * u, fl, -sd, s); });
      }
      if (!K.Two2) yield break;
      yield return null;
    }
  }
  void Easy() {
    P.lean = 0;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.hip = 3;
    P.q = 0;
    P.bx = 0;
    P.sweat = P.blush = false;
    P.mouth = null;
    P.eyes = null;
  }
  // over the rope he goes, head over heels
  IEnumerator OutHeGoes(int d, float vx, float vy) {
    P.lean = 0;
    Leap(d * vx * s, -vy * s);
    tumble = true;
    av = d * 260;
    P.a0 = P.a1 = 1.8f;
    flail = 0.8f;
    while (surf == "air") yield return null;
    yield return Recover(0);
    Easy();
  }
  // 0 pushed out by one paw, held off by one paw, 1 both bounce off each other, twice, and then there is tea, 2 a
  // feather decides it, then two feathers, 3 one of them steps aside, and falls over all by himself
  public IEnumerator D_Sumo() {
    Buddy o = K.B;
    int way = K.DuoWay(4);
    Buddy p = Chance(0.5) ? this : o, z = p == this ? o : this;
    float fl = mon.ground, R = 46 * UK * u, w0 = K.GroundMin(), w1 = K.GroundMax(), need =
        Math.Min(R + 26 * u, (w1 - w0) / 2 - 2 * u), mid = Cl((X + o.X) / 2, w0 + need, w1 - need), gap = 13.6f * u;
    int pd = p.X <= z.X ? 1 : -1;
    double t0;
    // who is the stronger one? There is a way to find out
    p.dir = pd;
    z.dir = -pd;
    p.P.turn = z.P.turn = 40;
    yield return 0.5f;
    p.P.eyes = "sly";
    p.P.a0 = p.P.a1 = -0.7f;
    p.P.lean = -5;
    p.q.v += 4;
    p.SayX("sumo.idea");
    yield return 2.0f;
    if (!K.Two2) yield break;
    p.Easy();
    z.P.eyes = "grumpy";
    yield return K.Of(z, z.Nod(2));
    z.P.eyes = null;
    if (!K.Two2) yield break;
    yield return K.Duet(p, p.Go(mid - pd * (R + 11 * u), "trot"), z.Go(mid + pd * (R + 11 * u), "trot"));
    if (!K.Two2) yield break;
    K.Facing2(40);
    Thing ring = p.Put("ring", mid, 1);
    ring.dir = 1;
    yield return K.Of(p, p.Unpack(ring));
    if (!K.Two2) yield break;
    K.Facing2(40);
    yield return 0.3f;
    yield return K.Of(p, p.Dress("sumo"));
    if (!K.Two2) yield break;
    z.P.eyes = "big";
    yield return 0.5f;
    yield return K.Of(z, z.Dress("sumo"));
    if (!K.Two2) yield break;
    foreach (Buddy b in new Buddy[] { p, z }) {
      b.P.eyes = "grumpy";
      b.P.a0 = b.P.a1 = -0.6f;
      b.P.turn = 24;
    }
    yield return 0.8f;
    p.Easy();
    z.Easy();
    if (!K.Two2) yield break;
    // into the ring, a bow, a pinch of salt each. One of them has brought a little more
    yield return K.Duet(p, p.Go(mid - pd * 17 * u, "walk"), z.Go(mid + pd * 17 * u, "walk"));
    if (!K.Two2) yield break;
    K.Facing2(44);
    yield return K.Duet(p, p.Bow(), z.Bow());
    if (!K.Two2) yield break;
    K.Facing2(40);
    yield return K.Of(p, p.Salt(12, 120));
    if (!K.Two2) yield break;
    yield return K.Of(z, z.Salt(way == 1 ? 60 : 16, way == 1 ? 190 : 130));
    if (!K.Two2) yield break;
    if (way == 1) {
      p.P.eyes = "closed";
      yield return K.Of(p, p.Shake());
      if (!K.Two2) yield break;
      p.P.eyes = "half";
      yield return 0.6f;
    }
    // now the floor shakes
    K.Facing2(20);
    yield return K.Of(p, p.Stomp(1));
    if (!K.Two2) yield break;
    z.P.eyes = "half";
    yield return 0.3f;
    IEnumerator st = K.Of(z, z.Stomp(1.7f));
    Co sc = new Co();
    sc.Start(st);
    int thumps = 0;
    float qv = 0;
    while (sc.Step(Now)) {
      bool low = z.P.hip < 1.7f && z.P.lean == 0;
      if (low && qv == 0) {
        qv = 1;
        thumps++;
        p.Hop(6);
        p.P.eyes = "big";
      }
      if (!low) qv = 0;
      if (z.surf != "ground") {
        sc.Stop();
        yield break;
      }
      yield return null;
    }
    while (p.surf == "air") yield return null;
    if (!K.Two2) yield break;
    yield return StareDown(p, z, 1.7f);
    if (!K.Two2) yield break;
    if (way == 3) {
      // off they go, but only one of them
      p.P.bx = z.P.bx = 0;
      p.P.hip = 3;
      p.P.lean = 16;
      p.SetGait("dash");
      p.goalX = Cl(mid + pd * (R + 40 * u), mon.Min, mon.Max);
      K.At(p, delegate { K.Dust(p.X, p.Y, 6, s); });
      t0 = Now;
      while (Now - t0 < 0.14) yield return null;
      z.Easy();
      bool over = false;
      z.Hop(42);
      z.VX = -pd * 34 * s;
      z.P.tuck = 0.9f;
      while (z.surf == "air" || !float.IsNaN(p.goalX) && Now - t0 < 3) {
        if (!over && (p.X - z.X) * pd > 0) {
          over = true;
          p.P.eyes = "big";
        }
        yield return null;
      }
      z.P.tuck = 0;
      if (!K.Two2) yield break;
      z.dir = pd;
      z.P.turn = 40;
      z.P.eyes = "sly";
      p.Easy();
      p.P.eyes = "big";
      yield return 0.8f;
      p.dir = -pd;
      p.P.turn = 40;
      yield return 0.5f;
      p.P.ly = 0.8f;
      yield return 0.6f;
      p.P.ly = 0;
      p.P.eyes = "sad";
      if (!K.Two2) yield break;
      z.SayX("sumo.side");
      yield return K.Duet(z, z.Hooray(2), p.Slump(1.4f));
      if (!K.Two2) yield break;
      // once more. This time he does not run
      p.P.eyes = "grumpy";
      p.P.turn = 44;
      p.P.a1 = 1.3f;
      p.P.f1 = 3;
      yield return 0.8f;
      p.Easy();
      yield return K.Duet(p, p.Go(mid + pd * 17 * u, "walk"), z.Go(mid - pd * 15 * u, "walk"));
      if (!K.Two2) yield break;
      p.dir = -pd;
      z.dir = pd;
      yield return StareDown(p, z, 1.3f);
      if (!K.Two2) yield break;
      p.Easy();
      yield return K.Of(p, p.Go(z.X + pd * 14.2f * u, "sneak"));
      if (!K.Two2) yield break;
      p.dir = -pd;
      p.P.turn = 46;
      t0 = Now;
      while (Now - t0 < 1.4) {
        float e = (float)(Now - t0);
        z.P.bx = 0.2f * Sin2(Now * 44);
        z.P.eyes = e > 0.5f ? "strain" : "grumpy";
        z.P.sweat = true;
        if (e > 0.6f) {
          p.P.turn = 14;
          p.P.eyes = "sly";
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.turn = 46;
      p.P.a1 = 1.1f;
      p.P.f1 = 2;
      yield return 0.35f;
      p.P.f1 = 3.4f;
      yield return 0.12f;
      V nose = p.Hand(1);
      K.At(p, delegate { K.Spark(nose.x - pd * u, nose.y, 2, Color.White); });
      z.P.bx = 0;
      z.P.eyes = "big";
      yield return 0.3f;
      p.P.a1 = p.P.f1 = 0;
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Topple(-1));
      if (!K.Two2) yield break;
      z.P.eyes = "x";
      p.P.eyes = "big";
      yield return 0.9f;
      p.P.eyes = "happy";
      p.SayX("sumo.tip");
      yield return 1.9f;
      if (!K.Two2) yield break;
      z.P.eyes = "half";
      yield return 0.5f;
      yield return K.Of(z, z.GetUp());
      z.Easy();
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Shake());
    } else if (way == 1) {
      // two springs
      yield return Clash(p, z, pd, mid, gap);
      if (!K.Two2) yield break;
      yield return Heave(p, z, pd, gap, 2.4, 0);
      if (!K.Two2) yield break;
      foreach (Buddy b in new Buddy[] { p, z }) {
        b.P.q = -0.3f;
        b.P.hip = 1.6f;
        b.P.eyes = "closed";
      }
      yield return 0.3f;
      if (!K.Two2) yield break;
      float cx = (p.X + z.X) / 2;
      for (int i = 0; i < 2; i++) {
        Buddy b = i == 0 ? p : z;
        int d = i == 0 ? pd : -pd;
        b.Easy();
        b.P.eyes = "big";
        b.q.v += 12;
        b.Leap(-d * 215 * s, -270 * s);
        b.tumble = true;
        b.av = -d * 460;
        b.P.a0 = b.P.a1 = 2;
        b.flail = 1;
      }
      K.At(p, delegate {
        K.Spark(cx, fl - 7 * u, 10);
        PFx f = K.Fx("ring", cx, fl - 7 * u);
        f.life = 0.4f;
        f.size = 1.8f;
      });
      while (p.surf == "air" || z.surf == "air") yield return null;
      yield return K.Duet(p, p.Recover(0), z.Recover(0));
      if (!K.Two2) yield break;
      p.Easy();
      z.Easy();
      // neither of them has had enough. This time from further away, and with a jump
      K.Facing2(44);
      p.P.eyes = z.P.eyes = "grumpy";
      yield return 0.8f;
      yield return K.Duet(p, p.Go(Room(mid - pd * (R + 8 * u)), "walk"), z.Go(Room(mid + pd * (R + 8 * u)), "walk"));
      if (!K.Two2) yield break;
      K.Facing2(46);
      for (int i = 0; i < 3; i++) {
        Buddy b = i % 2 == 0 ? p : z;
        int d = b == p ? pd : -pd;
        b.P.eyes = "grumpy";
        b.P.lean = 9;
        b.P.hip = 2.3f;
        b.q.v -= 3;
        K.At(b, delegate { K.Puff(b.X - d * 6 * u, fl, -d, s); });
        yield return 0.32f;
        b.P.lean = 0;
        b.P.hip = 3;
      }
      if (!K.Two2) yield break;
      foreach (Buddy b in new Buddy[] { p, z }) {
        b.P.lean = 14;
        b.SetGait("dash");
        b.goalX = mid - (b == p ? pd : -pd) * gap / 2;
      }
      t0 = Now;
      while (Math.Abs(p.X - z.X) > 44 * u && Now - t0 < 2) yield return null;
      if (!K.Two2) yield break;
      float dx = Math.Abs(p.X - z.X) - gap, TA = 0.34f;
      for (int i = 0; i < 2; i++) {
        Buddy b = i == 0 ? p : z;
        b.Leap((i == 0 ? pd : -pd) * dx / 2 / TA, -300 * s);
        b.P.lean = -8;
        b.P.a0 = b.P.a1 = 1.9f;
        b.P.tuck = 0.7f;
        b.P.eyes = "strain";
      }
      t0 = Now;
      while (Now - t0 < 0.8 && Math.Abs(p.X - z.X) > gap && p.surf == "air" && z.surf == "air") yield return null;
      cx = (p.X + z.X) / 2;
      float hy = p.Centre.y;
      K.At(p, delegate {
        K.Spark(cx, hy, 14);
        PFx f = K.Fx("ring", cx, hy);
        f.life = 0.45f;
        f.size = 2;
      });
      for (int i = 0; i < 2; i++) {
        Buddy b = i == 0 ? p : z;
        int d = i == 0 ? pd : -pd;
        b.VX = -d * 34 * s;
        b.VY = -40 * s;
        b.q.v -= 9;
        b.P.eyes = "x";
        b.P.lean = 0;
        b.P.tuck = 0;
      }
      while (p.surf == "air" || z.surf == "air") yield return null;
      if (!K.Two2) yield break;
      // they stand there. They sway. Down they go, both at the same moment
      t0 = Now;
      foreach (Buddy b in new Buddy[] { p, z }) {
        b.Easy();
        b.P.eyes = "swirl";
      }
      while (Now - t0 < 1.5) {
        float e = (float)(Now - t0);
        p.P.lean = -9 * Sin2(e * 4.6);
        z.P.lean = -9 * Sin2(e * 4.6 + 0.3);
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.lean = z.P.lean = 0;
      yield return K.Duet(p, p.Topple(-1), z.Topple(-1));
      if (!K.Two2) yield break;
      p.P.eyes = z.P.eyes = "x";
      yield return 1.4f;
      p.P.eyes = z.P.eyes = "big";
      yield return 0.6f;
      p.P.eyes = z.P.eyes = null;
      p.SayX("sumo.both");
      yield return 2.2f;
      if (!K.Two2) yield break;
      t0 = Now;
      while (Now - t0 < 1.2) {
        p.P.eyes = z.P.eyes = "happy";
        p.P.q = 0.05f * Sin2(Now * 34);
        z.P.q = 0.05f * Sin2(Now * 31);
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.q = z.P.q = 0;
      yield return K.Duet(p, p.GetUp(), z.GetUp());
      p.Easy();
      z.Easy();
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.Shake(), z.Shake());
      if (!K.Two2) yield break;
      // enough. There is tea, right here in the ring
      yield return K.MeetUp(30 * u, "walk");
      if (!K.Two2) yield break;
      yield return K.Of(p, p.SitDown(false));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.SitDown(false));
      if (!K.Two2) yield break;
      p.P.turn = z.P.turn = 34;
      z.SayX("sumo.tea");
      yield return 1.6f;
      yield return K.Duet(p, p.Fetch(1, "cup"), z.Fetch(1, "cup"));
      if (!K.Two2) yield break;
      p.P.turn = z.P.turn = 30;
      yield return K.Duet(p, p.Sips(3), z.Sips(3));
      if (!K.Two2) yield break;
    } else if (way == 2) {
      // he is losing. There is a feather
      yield return Clash(p, z, pd, mid, gap);
      if (!K.Two2) yield break;
      yield return Heave(p, z, pd, gap, 2.8, -17);
      if (!K.Two2) yield break;
      p.P.sweat = z.P.sweat = false;
      p.P.eyes = "sly";
      p.P.lean = 4;
      yield return 0.2f;
      p.Take(0, "feather").grow = 1.5f;
      p.P.a0 = 0.9f;
      p.P.f0 = 3;
      bool said = false;
      t0 = Now;
      while (Now - t0 < 3.6) {
        float e = (float)(Now - t0);
        p.hold[0].ang = 22 * Sin2(e * 21);
        p.P.a0 = 0.6f + 0.35f * Sin2(e * 21);
        p.P.eyes = "sly";
        if (e > 0.35f) {
          z.P.eyes = "happy";
          z.P.blush = true;
          z.P.q = 0.08f * Sin2(e * 34);
          z.P.lean = -3 + 4 * Sin2(e * 13);
          z.P.a0 = z.P.a1 = 1 + 0.6f * Sin2(e * 17);
          z.P.mouth = "open";
          float v = pd * (e > 0.6f ? 17 : 0) * u;
          p.X += v * K.dtNow;
          z.X += v * K.dtNow;
          if (!said && e > 0.7f) {
            said = true;
            z.SayX("sumo.tickle");
          }
        }
        if ((z.X - mid) * pd > R + 2 * u) break;
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.a0 = p.P.f0 = 0;
      p.Empty(0);
      p.P.a1 = 1.2f;
      p.P.f1 = 3;
      z.P.mouth = null;
      yield return 0.1f;
      p.P.f1 = 1;
      yield return K.Of(z, z.OutHeGoes(pd, 80, 150));
      if (!K.Two2) yield break;
      p.Easy();
      // feather? What feather?
      p.dir = pd;
      p.P.turn = 40;
      z.dir = -pd;
      z.P.turn = 40;
      z.P.eyes = "grumpy";
      yield return K.Of(p, p.Whistle(1.8f));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Go(p.X + pd * 17 * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = -pd;
      z.P.turn = 44;
      z.P.lean = 10;
      z.P.ly = 0.3f;
      yield return 0.8f;
      z.P.lean = 0;
      z.P.ly = 0;
      z.P.eyes = "half";
      yield return 0.6f;
      z.P.turn = 14;
      z.P.eyes = "sly";
      yield return 0.8f;
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.Go(mid - pd * 17 * u, "walk"), z.Go(mid + pd * 17 * u, "walk"));
      if (!K.Two2) yield break;
      K.Facing2(50);
      yield return StareDown(p, z, 1.1f);
      if (!K.Two2) yield break;
      yield return Clash(p, z, pd, mid, gap);
      if (!K.Two2) yield break;
      yield return Heave(p, z, pd, gap, 1.5, 0);
      if (!K.Two2) yield break;
      // the same idea, at the same moment
      foreach (Buddy b in new Buddy[] { p, z }) {
        b.Easy();
        b.P.turn = 50;
        b.P.eyes = "sly";
      }
      yield return 0.5f;
      foreach (Buddy b in new Buddy[] { p, z }) {
        b.Take(0, "feather").grow = 1.5f;
        b.P.a0 = 0.9f;
        b.P.f0 = 3;
      }
      yield return 0.35f;
      p.P.eyes = z.P.eyes = "big";
      yield return 0.4f;
      t0 = Now;
      while (Now - t0 < 2.6) {
        float e = (float)(Now - t0);
        for (int i = 0; i < 2; i++) {
          Buddy b = i == 0 ? p : z;
          b.hold[0].ang = 22 * Sin2(e * 21 + i);
          b.P.a0 = 0.6f + 0.35f * Sin2(e * 21 + i);
          b.P.eyes = "happy";
          b.P.blush = true;
          b.P.mouth = "open";
          b.P.q = 0.08f * Sin2(e * 34 + i * 2);
          b.P.lean = -3 + 5 * Sin2(e * 13 + i * 2);
          b.P.a1 = 1 + 0.6f * Sin2(e * 17 + i);
          b.P.hip = 3 - 1.2f * Ease(e / 2.6f);
          b.X += (i == 0 ? -pd : pd) * 2.4f * u * K.dtNow;
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      foreach (Buddy b in new Buddy[] { p, z }) {
        b.Empty(0);
        b.Easy();
        b.P.eyes = "happy";
        b.P.blush = true;
      }
      yield return K.Duet(p, p.Topple(-1), z.Topple(-1));
      if (!K.Two2) yield break;
      t0 = Now;
      while (Now - t0 < 2.6) {
        float e = (float)(Now - t0), k = 1 - 0.7f * e / 2.6f;
        foreach (Buddy b in new Buddy[] { p, z }) {
          b.P.eyes = "happy";
          b.P.mouth = e < 1.8f ? "open" : null;
          b.flail = 0.7f * k;
          b.P.q = 0.07f * k * Sin2(Now * 34 + b.id);
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.q = z.P.q = 0;
      p.P.mouth = z.P.mouth = null;
      p.P.eyes = z.P.eyes = "closed";
      yield return 0.8f;
      yield return K.Duet(p, p.GetUp(), z.GetUp());
      p.Easy();
      z.Easy();
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.Wipe(), z.Sigh());
    } else {
      // on the rope, one foot over it. A little poke is enough
      yield return Clash(p, z, pd, mid, gap);
      if (!K.Two2) yield break;
      yield return Heave(p, z, pd, gap, 2.8, 18);
      if (!K.Two2) yield break;
      float ex = mid + pd * (R - 2 * u);
      t0 = Now;
      while ((z.X - ex) * pd < 0 && Now - t0 < 2) {
        float v = pd * 30 * u;
        for (int i = 0; i < 2; i++) {
          Buddy b = i == 0 ? p : z;
          b.X += v * K.dtNow;
          b.P.lean = i == 0 ? 17 : -12;
          b.P.eyes = i == 0 ? "strain" : "big";
          if (Chance(0.12))
            K.At(b, delegate { K.Puff(b.X, fl, -pd, s); });
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      p.Easy();
      z.P.sweat = false;
      Co cb0 = new Co();
      cb0.Start(K.Of(p, p.Go(p.X - pd * 5 * u, "walk")));
      t0 = Now;
      while (Now - t0 < 2.1) {
        float e = (float)(Now - t0), a = 15 * Sin2(e * 8);
        cb0.Step(Now);
        z.P.lean = -8 + a;
        z.flail = 0.9f;
        z.P.a0 = 1.4f + Sin2(e * 19);
        z.P.a1 = 1.4f - Sin2(e * 19);
        z.P.hip = 2.7f;
        z.P.eyes = "big";
        p.dir = pd;
        if (!K.Two2) yield break;
        yield return null;
      }
      p.dir = pd;
      p.P.turn = 46;
      p.P.eyes = "half";
      yield return K.Of(p, p.Go(z.X - pd * 14.5f * u, "walk"));
      if (!K.Two2) yield break;
      p.P.a1 = 1;
      p.P.f1 = 3;
      yield return 0.2f;
      p.P.f1 = 1;
      z.P.lean = -30;
      yield return K.Of(z, z.OutHeGoes(pd, 70, 110));
      if (!K.Two2) yield break;
      p.Easy();
      // that does not count. Once more, with a run-up
      z.dir = -pd;
      z.P.turn = 44;
      z.P.eyes = "grumpy";
      yield return 0.6f;
      yield return K.Duet(p, p.Go(mid - pd * 4 * u, "walk"), z.Go(Room(mid + pd * (R + 24 * u)), "walk"));
      if (!K.Two2) yield break;
      p.dir = pd;
      p.P.turn = 40;
      z.dir = -pd;
      z.P.turn = 46;
      for (int i = 0; i < 3; i++) {
        z.P.eyes = "grumpy";
        z.P.lean = 10;
        z.P.hip = 2.2f;
        z.q.v -= 3;
        K.At(z, delegate { K.Puff(z.X + pd * 6 * u, fl, pd, s); });
        yield return 0.3f;
        z.P.lean = 4;
        z.P.hip = 3;
        yield return 0.14f;
      }
      if (!K.Two2) yield break;
      float hx = p.X + pd * 14.4f * u;
      z.P.lean = 16;
      z.SetGait("dash");
      z.goalX = hx;
      t0 = Now;
      while ((z.X - hx) * pd > 3 * u && Now - t0 < 2) {
        if (Now - t0 > 0.15) {
          p.P.a1 = 1.1f;
          p.P.f1 = 3;
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      // one paw on his forehead. He runs and runs and stays where he is
      z.q.v -= 5;
      p.q.v -= 2;
      K.At(p, delegate { K.Spark(hx - pd * 7 * u, fl - 8 * u, 5); });
      z.SetGait("run");
      t0 = Now;
      while (Now - t0 < 4.2) {
        float e = (float)(Now - t0);
        z.goalX = z.X - pd * 60 * u;
        z.X = hx - z.VX * K.dtNow;
        z.dir = -pd;
        z.P.turn = 54;
        z.P.lean = 17 + 2 * Sin2(e * 20);
        z.P.a0 = z.P.a1 = 1.2f + 0.5f * Sin2(e * 24);
        z.P.eyes = "strain";
        z.P.sweat = e > 1.5f;
        p.P.on1 = true;
        p.P.w1 = new PointF(hx - pd * 6.6f * u, fl - 8.4f * u);
        p.VX = 0;
        if (e < 0.9f) {
          p.P.turn = 40;
          p.P.eyes = null;
        } else if (e < 2.1f) {
          p.P.turn = 14;
          p.P.eyes = "half";
          p.LookCursor(false);
        } else {
          p.P.lx = p.P.ly = 0;
          p.P.turn = 14;
          bool yawn = e < 3.4f;
          p.P.eyes = yawn ? "closed" : "sly";
          p.P.mouth = yawn && e > 2.3f ? "yawn" : null;
          p.P.lean = yawn ? -4 : 0;
        }
        if (Chance(0.16))
          K.At(z, delegate { K.Puff(z.X + pd * 5 * u, fl, pd, s); });
        if (!K.Two2) yield break;
        yield return null;
      }
      // and now he takes the paw away
      p.P.on1 = false;
      p.Easy();
      p.P.eyes = "sly";
      z.SetGait("dash");
      z.goalX = Cl(mid - pd * (R + 16 * u), mon.Min, mon.Max);
      p.Hop(42);
      p.P.tuck = 0.9f;
      t0 = Now;
      bool passed = false;
      while ((z.X - (mid - pd * (R + 2 * u))) * pd > 0 && Now - t0 < 2.5) {
        if (!passed && (z.X - p.X) * pd < 0) {
          passed = true;
          z.P.eyes = "big";
        }
        yield return null;
      }
      z.P.sweat = false;
      if (z.surf != "ground") yield break;
      yield return K.Of(z, z.OutHeGoes(-pd, 110, 120));
      p.P.tuck = 0;
      if (!K.Two2) yield break;
      p.dir = -pd;
      p.P.turn = 40;
      p.SayX("sumo.win");
      yield return K.Of(p, p.Strut(1.6f));
      if (!K.Two2) yield break;
      z.P.eyes = "half";
      yield return 0.5f;
      z.P.eyes = null;
    }
    if (!K.Two2) yield break;
    p.Easy();
    z.Easy();
    yield return SumoEnd(p, z, ring);
    P.eyes = o.P.eyes = null;
    yield return 0.3f;
  }
  // a bow each, out of the belts, and the ring goes back into the case
  IEnumerator SumoEnd(Buddy p, Buddy z, Thing ring) {
    foreach (Buddy b in new Buddy[] { p, z })
      if (b.P.h1 != null) {
        b.P.on1 = b.P.front = false;
        b.P.a1 = 1;
      }
    if (p.P.h1 != null) {
      yield return K.Duet(p, p.Stow(1), z.P.h1 == null ? Wait(0) : z.Stow(1));
      if (!K.Two2) yield break;
    }
    yield return K.Duet(p, p.StandUp(), z.StandUp());
    if (!K.Two2) yield break;
    yield return K.MeetUp(30 * u, "walk");
    if (!K.Two2) yield break;
    yield return K.Duet(p, p.Bow(), z.Bow());
    if (!K.Two2) yield break;
    yield return K.Of(p, p.Dress(null));
    if (!K.Two2) yield break;
    yield return K.Of(z, z.Dress(null));
    if (!K.Two2 || ring.gone) yield break;
    int sd = p.X <= ring.x ? -1 : 1;
    yield return K.Duet(p, p.Go(ring.x + sd * 14 * u, "walk"),
        z.Go(Room(ring.x - sd * (ring.p.w * UK + 10) * u), "trot"));
    if (!K.Two2 || ring.gone) yield break;
    z.dir = sd;
    z.P.turn = 40;
    yield return K.Of(p, p.Pack(ring));
    if (!K.Two2) yield break;
    yield return TapPaws(p, z);
  }
}
