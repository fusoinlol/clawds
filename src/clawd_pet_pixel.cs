// Clawd the desktop pet: Peepers is one pixel taller, and that is a joke.
// The pixel itself is one line in clawd_pet_body.cs (sY): his body, never his legs. Here is what the two of them make of it.
//   * About once in 45 minutes with both up something about it comes: a few words from seat to seat (@@pixel:name, clawd_pet_words_pixel.cs),
//     or, on the floor and not while the owner works, one of six little things they do (x.pixel). Nothing comes twice within five days.
//   * It waits until nobody talks and nobody does anything, so it never cuts another line off.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  // clearOf: the bubbles keep clear of this thing (what the act is about)
  double pixDue, pixTry;
  bool pixAct;
  public Thing clearOf;
  const double PIXREST = 5 * 86400;
  void PixNext(double t) {
    pixDue = t + Rnd(28, 62) * 60;
    pixAct = Chance(0.42);
    SetWhen("pixel", t);
  }
  // the one that was told longest ago, or never
  Chat PixPick(double t) {
    List<Chat> l = new List<Chat>();
    int day = LifeOn ? Life.Day : 1;
    foreach (Chat c in Voice.Pixels)
      if (day >= c.day && True(A, c.chk) && (When("pix:" + c.name) == 0 || t - When("pix:" + c.name) > PIXREST))
        l.Add(c);
    return l.Count == 0 ? null : l[rnd.Next(l.Count)];
  }
  void PixelStep(double t) {
    if (!A.Out || !B.Out) return;
    if (pixDue == 0) {
      pixDue = Math.Max(t, When("pixel")) + Rnd(9, 40) * 60;
      pixAct = Chance(0.42);
    }
    if (t < pixDue || t < pixTry) return;
    pixTry = t + Rnd(3, 6);
    // the next big thing is this one (PixelNow); if that takes too long, a few words do
    if (pixAct && t - pixDue < 1500 && !AtWork) return;
    if (chat != null || duo != null || talk != null || leaving || Hidden || !C.talk || visitPending || Sees(A) != B
        || !A.Free || !B.Free || A.Moving || B.Moving || A.bub != null || B.bub != null || Quiet(A) || Quiet(B)
        || A.next != null || B.next != null || pairNext != null || !SideBySide(A, B) || W.IdleSec() > 200)
      return;
    Chat c = PixPick(t);
    if (c == null) {
      pixDue = t + 1800;
      return;
    }
    SetWhen("pix:" + c.name, t);
    PixNext(t);
    Tell("pixel", c.name, 0);
    StartChat(c);
  }
  bool PixelNow(List<Buddy> can, double t, bool work) {
    if (!pixAct || pixDue == 0 || t < pixDue || work || can.Count < 2 || !Together
        || A.SurfMax() - A.SurfMin() < 110 * A.u)
      return false;
    StageTwo();
    PixNext(t);
    Tell("pixel", "act", 0);
    pairNext = planned = "x.pixel";
    plannedAt = t;
    Log("next two x.pixel");
    return true;
  }
}

static partial class Props {
  static partial void BoxPixel() {
    // a ruler, lying: 2 x 18 long. Every mark is one pixel of course
    Add("ruler", 18, 2.4f, 0, -1.2f, delegate(Look q) {
      Kit.Box(null, -18, -2.4f, -1.2f, 18, 0, 1.2f, delegate(float x, float y, float f) {
        if (f >= 4) return LYELLOW;
        float g = Fr((x + 18) / 6f);
        return f != 0 && g > 0.35f && g < 0.65f ? INK : LYELLOW;
      });
    }).See(90, 8).Flat().Hop(0.2f);
    // a thick book, shut, to stand on. n = its colour
    Add("tome", 8.6f, 4.2f, 0, -2.1f, delegate(Look q) {
      Mat c = q.n == 0 ? LBLUE : LRED;
      Kit.Box(null, -8.6f, -4.2f, -4.8f, 8.6f, 0, 4.8f, delegate(float x, float y, float f) {
        return y < -3.1f || y > -1.1f ? c : LWHITE;
      });
    }).See(90, 8).Flat().Hop(0.1f);
    // a toy balloon on a string. Its foot is the lower end of the string
    Add("loon", 5, 21, 0, 0, delegate(Look q) {
      Kit.Ball(LRED, 0, -16.2f, 0, 4.8f, 5.4f, 4.8f);
      Kit.Ball(LRED, 0, -10.6f, 0, 1.1f, 0.8f, 1.1f);
      Kit.Dot(LWHITE, 1.8f, -18.4f, 4.4f, 2, 2, 1, 0.8f);
      for (int i = 0; i < 10; i++) Kit.Dot(LWHITE, 0.7f * S(i * 0.8f + q.t * 2), -9.6f + i, 0, 1, 1, 1, 0.8f);
    }).See(90, 4).Up();
  }
  static partial void BoxPixel();
}

partial class Buddy {
  // ================= one pixel =================
  void Tiptoe(double t0, float up) {
    P.hip = 3 + up;
    P.q = 0.02f * Sin2((Now - t0) * 21);
    P.ly = -0.7f;
  }
  // he gets a thick book, puts it down in front of him and climbs on it
  IEnumerator Tome(int colour) {
    yield return Fetch(1, "tome");
    if (!OnSurf) yield break;
    Empty(1);
    Thing b = new Thing(this, "tome", X + dir * 9 * u, Y - 3 * u, 0);
    b.q.n = colour;
    b.Throw(0, 0, 0);
    b.landY = Y;
    q.v -= 2;
    yield return 0.4f;
    P.a1 = P.f1 = 0;
    P.hip = 2.1f;
    yield return 0.16f;
    P.hip = 3;
    float x0 = X, h = U(4.2f) / u, x1 = b.x;
    yield return For(0.34, delegate(float k) {
      X = Lerp(x0, x1, k);
      P.dy = h * Ease(k) + 3.4f * Sin2(k * Math.PI);
    });
    P.dy = h;
    q.v -= 5;
    yield return 0.25f;
  }
  IEnumerator OffTome() {
    float h = P.dy, x0 = X, x1 = X + dir * 9 * u;
    yield return For(0.3, delegate(float k) {
      X = Lerp(x0, x1, k);
      P.dy = h * (1 - k) + 2.5f * Sin2(k * Math.PI);
    });
    P.dy = 0;
    q.v -= 4;
    K.Dust(X, Y, 3, s);
  }

  // 0 back to back with a ruler on their heads and a ball on it, 1 the ruler beside him, 2 a book to stand on, 3 a
  // tall hat, 4 he can see farther up there, 5 a balloon just out of reach
  public IEnumerator D_Pixel() {
    Buddy o = K.B;
    int way = K.DuoWay(6);
    Buddy p = who == 1 ? this : o, z = p == this ? o : this;
    double t0;
    float px = e;
    yield return K.MeetUp((way == 2 ? 46 : 24) * u, "walk");
    if (!K.Two2) yield break;
    K.Facing2(40);
    int d = p.dir;
    float fl = mon.ground;
    yield return 0.3f;
    if (way == 0) {
      // back to back, like at the doctor's
      p.P.eyes = "star";
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.back");
      yield return 2.4f;
      if (!K.Two2) yield break;
      p.P.eyes = null;
      z.P.eyes = "half";
      yield return 0.5f;
      float c = (p.X + z.X) / 2;
      yield return K.Duet(p, p.Go(c - d * 7.6f * u, "walk"), z.Go(c + d * 7.6f * u, "walk"));
      if (!K.Two2) yield break;
      p.dir = -d;
      z.dir = d;
      p.P.turn = z.P.turn = 56;
      p.P.ly = -0.3f;
      yield return 0.6f;
      if (!K.Two2) yield break;
      // the ruler goes across both heads. It lies nearly level. Nearly
      Thing r = new Thing(p, "ruler", c, fl - 5 * u, 2);
      r.landY = fl;
      r.shadow = 0;
      r.dir = 1;
      r.Facing(90);
      r.grow = 0.02f;
      p.P.a1 = 2.4f;
      float y0 = fl - 6 * u;
      t0 = Now;
      bool on = false;
      r.onTick = delegate(Thing q0) {
        if (!on) return;
        V a = p.Head, b = z.Head;
        q0.x = (a.x + b.x) / 2;
        q0.y = (a.y + b.y) / 2;
        q0.tilt = (float)(Math.Atan2(b.y - a.y, b.x - a.x) * 57.3);
        if (q0.tilt > 90) q0.tilt -= 180;
        if (q0.tilt < -90) q0.tilt += 180;
      };
      while (Now - t0 < 0.6) {
        float k = Ease((float)((Now - t0) / 0.6));
        r.grow = Math.Min(1, 0.02f + k * 1.6f);
        r.y = Lerp(y0, (p.Head.y + z.Head.y) / 2, k);
        if (!K.Two2) yield break;
        yield return null;
      }
      on = true;
      p.P.a1 = 0;
      p.q.v -= 2;
      z.q.v -= 2;
      yield return 0.9f;
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.level");
      yield return 2.4f;
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Still2());
      if (!K.Two2) yield break;
      z.SayX("pixel.flat");
      yield return 2.2f;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      // then a ball will tell. It thinks for a moment, and then it knows where down is
      Thing g = new Thing(p, "golfball", c, r.y - 26 * u, 2);
      g.landY = r.y - U(2.4f);
      g.shadow = 0;
      g.Throw(0, 0, 0);
      p.P.lx = -0.6f;
      z.P.lx = -0.6f;
      p.P.ly = z.P.ly = -0.9f;
      t0 = Now;
      while (!g.rest && Now - t0 < 2) {
        if (!K.Two2) yield break;
        yield return null;
      }
      yield return 0.8f;
      t0 = Now;
      float v = 0, x0 = g.x;
      while (Math.Abs(g.x - c) < U(17.5f)) {
        v += 15 * s * K.dtNow;
        g.x += d * v * K.dtNow;
        g.tilt += d * v * K.dtNow / (U(1.45f)) * 57.3f;
        g.y = r.y - U(2.4f) + (g.x - c) * (float)Math.Tan(r.tilt * 0.01745);
        if (!K.Two2 || Now - t0 > 6) yield break;
        yield return null;
      }
      g.landY = fl;
      g.Throw(d * Math.Max(v, 16 * s), 0, d * 200);
      z.P.eyes = "big";
      z.P.ly = 0.8f;
      yield return 0.9f;
      if (!K.Two2) yield break;
      p.P.lx = p.P.ly = z.P.lx = 0;
      p.P.eyes = "star";
      p.q.v += 6;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.ball");
      yield return 2.5f;
      if (!K.Two2) yield break;
      z.P.eyes = "half";
      z.P.ly = 0;
      yield return K.Of(z, z.Still2());
      if (!K.Two2) yield break;
      z.SayX("pixel.floor");
      yield return 2.3f;
      if (!K.Two2) yield break;
      on = false;
      r.Throw(0, -60 * s, 40);
      r.shadow = -1;
      yield return K.Duet(p, p.Go(c - d * 14 * u, "walk"), z.Go(c + d * 14 * u, "walk"));
      if (!K.Two2) yield break;
      K.Facing2(40);
      yield return K.Of(p, p.Beside(r.x, 9, "walk"));
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Pack(r));
    } else if (way == 1) {
      // measured, properly, with a tool
      yield return K.Of(p, p.Fetch(1, "ruler"));
      if (!K.Two2) yield break;
      p.Empty(1);
      Thing r = new Thing(p, "ruler", p.X + d * 9.4f * u, fl, 0);
      r.landY = fl;
      r.dir = 1;
      r.Facing(90);
      r.tilt = 90;
      r.y = fl - U(18) + U(1.2f);
      p.P.a1 = 1.6f;
      p.P.f1 = 1.4f;
      p.P.turn = 20;
      p.P.ly = -0.9f;
      p.P.lx = d;
      yield return 0.9f;
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.mine");
      yield return 2.4f;
      if (!K.Two2) yield break;
      // now the other one. Same floor, same ruler
      p.P.ly = 0;
      p.P.lx = 0;
      float to = z.X - d * 9.4f * u, from = r.x;
      p.P.turn = 40;
      p.P.a1 = 1.2f;
      float gx = r.x - p.X;
      r.onTick = delegate(Thing q0) { if (p.P.a1 > 0.5f) q0.x = p.X + gx; };
      yield return K.Of(p, p.Go(to - gx, "walk"));
      if (!K.Two2) yield break;
      r.onTick = null;
      p.dir = d;
      z.P.eyes = "half";
      p.P.ly = -0.6f;
      p.P.lx = d;
      yield return 0.8f;
      p.P.eyes = "squint";
      yield return 0.7f;
      p.P.eyes = "star";
      p.q.v += 6;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.his");
      yield return 2.4f;
      if (!K.Two2) yield break;
      p.P.eyes = null;
      z.P.turn = 8;
      yield return K.Of(z, z.Still2());
      if (!K.Two2) yield break;
      z.SayX("pixel.tool");
      yield return 2.3f;
      if (!K.Two2) yield break;
      // it tips over. On him
      z.P.eyes = "sly";
      z.P.a1 = 1.4f;
      z.P.f1 = 1.6f;
      yield return 0.35f;
      p.P.a1 = p.P.f1 = 0;
      t0 = Now;
      float av = 0;
      while (true) {
        av += 520 * K.dtNow;
        r.tilt += -d * av * K.dtNow;
        float ang = Math.Abs(r.tilt - 90);
        r.y = fl - U(18) * (float)Math.Cos(ang * 0.01745) + U(1.2f);
        r.x = z.X - d * 9.4f * u - d * U(18) * (float)Math.Sin(ang * 0.01745);
        if (ang > 38 || Now - t0 > 2) break;
        if (!K.Two2) yield break;
        yield return null;
      }
      p.Bonk(0.5f);
      p.P.eyes = "closed";
      p.q.v -= 7;
      z.P.a1 = z.P.f1 = 0;
      r.Throw(-d * 30 * s, -90 * s, -d * 120);
      yield return 0.7f;
      p.P.eyes = "half";
      yield return 0.8f;
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.after");
      yield return 2.3f;
      if (!K.Two2) yield break;
      z.P.eyes = "happy";
      p.P.eyes = null;
      yield return K.Of(p, p.Beside(r.x, 9, "walk"));
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Pack(r));
    } else if (way == 2) {
      // a book is not only for reading
      p.P.eyes = "star";
      p.P.ly = -0.4f;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.proud");
      yield return 2.4f;
      if (!K.Two2) yield break;
      p.P.eyes = null;
      p.P.ly = 0;
      yield return K.Of(z, z.Think(0.8f));
      if (!K.Two2) yield break;
      z.dir = -d;
      yield return K.Of(z, z.Tome(0));
      if (!K.Two2) yield break;
      z.P.turn = 40;
      z.P.eyes = "sly";
      p.P.eyes = "big";
      p.P.ly = -1;
      yield return 0.8f;
      yield return K.Of(z, z.Still2());
      if (!K.Two2) yield break;
      z.SayX("pixel.book");
      yield return 2.4f;
      if (!K.Two2) yield break;
      // tiptoe does not help
      t0 = Now;
      while (Now - t0 < 1.7) {
        p.Tiptoe(t0, 0.9f);
        p.P.eyes = "strain";
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.hip = 3;
      p.P.q = 0;
      p.P.eyes = "half";
      p.q.v -= 4;
      yield return 0.6f;
      yield return K.Of(p, p.Think(0.9f));
      if (!K.Two2) yield break;
      p.dir = d;
      // he has one too. Same book, and so
      p.P.eyes = "star";
      yield return 0.4f;
      yield return K.Of(p, p.Tome(1));
      if (!K.Two2) yield break;
      p.P.turn = 40;
      p.P.eyes = "star";
      p.P.ly = 0.3f;
      z.P.eyes = "half";
      z.P.ly = -0.3f;
      yield return 0.9f;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.still");
      yield return 2.5f;
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Still2());
      if (!K.Two2) yield break;
      z.SayX("pixel.sigh");
      yield return 2.2f;
      if (!K.Two2) yield break;
      p.P.ly = z.P.ly = 0;
      p.P.eyes = z.P.eyes = null;
      p.dir = -d;
      z.dir = d;
      yield return 0.3f;
      yield return K.Duet(p, p.OffTome(), z.OffTome());
      if (!K.Two2) yield break;
      yield return 0.3f;
    } else if (way == 3) {
      // with a hat it is quite another matter
      p.P.eyes = "star";
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.proud");
      yield return 2.4f;
      if (!K.Two2) yield break;
      p.P.eyes = null;
      z.P.eyes = "half";
      yield return 0.6f;
      yield return K.Of(z, z.Don("tophat"));
      if (!K.Two2) yield break;
      z.P.turn = 30;
      z.P.eyes = "sly";
      z.P.a0 = z.P.a1 = -0.6f;
      z.P.q = 0.05f;
      p.P.eyes = "big";
      p.P.ly = -1;
      yield return 0.6f;
      yield return K.Of(z, z.Still2());
      if (!K.Two2) yield break;
      z.SayX("pixel.hat");
      yield return 2.5f;
      if (!K.Two2) yield break;
      // he bows to his audience. Hats do not like that
      z.P.a0 = z.P.a1 = 0;
      z.P.q = 0;
      z.P.eyes = "closed";
      z.P.lean = 16;
      z.P.ly = 0.8f;
      yield return 0.32f;
      if (!K.Two2) yield break;
      V h = z.Head;
      z.costume = "";
      Thing t = new Thing(z, "hat:tophat", h.x, h.y, 2);
      t.landY = fl;
      float T = 0.62f;
      V goal = p.Head;
      t.Throw((goal.x - h.x) / T, (goal.y - h.y) / T - 500 * s * T, d * -360 / T);
      t0 = Now;
      z.P.lean = 0;
      z.P.ly = 0;
      z.P.eyes = "big";
      while (Now - t0 < T) {
        if (!K.Two2) yield break;
        yield return null;
      }
      // and it knows where it belongs
      t.End();
      K.Wear(p, "tophat", 99);
      p.q.v -= 6;
      p.P.eyes = "closed";
      p.P.ly = 0;
      yield return 0.35f;
      p.P.eyes = null;
      p.P.ly = -1;
      p.P.turn = 14;
      yield return 1.0f;
      p.P.ly = 0;
      p.P.turn = 40;
      p.P.eyes = "star";
      p.q.v += 6;
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.hatted");
      yield return 2.5f;
      if (!K.Two2) yield break;
      z.P.eyes = "half";
      yield return K.Of(z, z.Still2());
      if (!K.Two2) yield break;
      z.SayX("pixel.sigh");
      yield return 2.3f;
      if (!K.Two2) yield break;
      p.P.eyes = null;
      yield return K.Of(p, p.HatOff(null));
      if (!K.Two2) yield break;
      p.costume = null;
      z.costume = null;
    } else if (way == 4) {
      // the view from up there
      p.dir = -d;
      p.P.turn = 40;
      p.P.eyes = "star";
      p.P.ly = -0.3f;
      t0 = Now;
      while (Now - t0 < 1.2) {
        p.Tiptoe(t0, 0.5f);
        p.HandTo(5.6f, -7.4f);
        if (!K.Two2) yield break;
        yield return null;
      }
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.view");
      t0 = Now;
      while (Now - t0 < 2.5) {
        p.Tiptoe(t0, 0.5f);
        p.HandTo(5.6f, -7.4f);
        p.P.lx = 0.8f * Sin2((Now - t0) * 2);
        if (!K.Two2) yield break;
        yield return null;
      }
      // is there something? He hops. He hops again
      z.P.eyes = "tall";
      z.P.ly = -0.6f;
      for (int i = 0; i < 3; i++) {
        z.P.hip = 1.7f;
        yield return 0.16f;
        z.P.hip = 3;
        z.Leap(0, -(120 + 25 * i) * s);
        while (z.surf == "air") {
          z.P.eyes = "big";
          if (!p.OnSurf) yield break;
          yield return null;
        }
        if (!K.Two2) yield break;
        yield return 0.18f;
      }
      z.P.ly = 0;
      z.P.eyes = "half";
      yield return K.Of(z, z.Still2());
      if (!K.Two2) yield break;
      z.SayX("pixel.what");
      yield return 2.4f;
      if (!K.Two2) yield break;
      p.P.on1 = p.P.front = false;
      p.P.hip = 3;
      p.P.q = 0;
      p.P.lx = p.P.ly = 0;
      p.dir = d;
      p.P.eyes = null;
      p.P.blush = true;
      yield return 0.4f;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.same");
      yield return 2.6f;
      if (!K.Two2) yield break;
      p.P.blush = false;
      yield return K.Of(z, z.Shrug());
    } else {
      // a balloon comes by, and stays. Just out of reach
      float mid = (p.X + z.X) / 2, reach = p.Y - 12.6f * u - 3 * px;
      Thing b = new Thing(z, "loon", mid, reach - 70 * u, 0);
      b.shadow = 0;
      b.dir = 1;
      b.walls = false;
      K.clearOf = b;
      double b0 = Now;
      float yb = reach - 70 * u;
      int mode = 0;
      Buddy holder = z;
      b.onTick = delegate(Thing q0) {
        if (mode == 0) {
          reach = Math.Min(reach, p.Head.y - 2 * px);
          yb += (reach - yb) * Math.Min(1, K.dtNow * 1.7f);
          q0.y = yb;
          q0.x = mid;
          q0.tilt = 3 * Sin2((Now - b0) * 1.6);
        } else if (mode == 1) {
          V w = holder.PawTip;
          q0.x = w.x;
          q0.y = w.y;
          q0.tilt = 4 * Sin2((Now - b0) * 2.2);
        } else {
          q0.y -= 46 * s * K.dtNow;
          q0.x += 5 * s * Sin2((Now - b0) * 1.5) * K.dtNow;
          q0.grow = Math.Max(0.03f, q0.grow - (q0.y < mon.scr.Top + 60 * u ? K.dtNow * 2 : 0));
          if (q0.grow < 0.05f) q0.End();
        }
      };
      b.loose = delegate(Thing q0, float dt) {
        q0.y -= 60 * s * dt;
        q0.grow -= dt * 0.7f;
        if (q0.grow < 0.05f) q0.End();
      };
      p.P.ly = z.P.ly = -1;
      p.P.eyes = z.P.eyes = "big";
      p.P.lx = z.P.lx = 0.6f;
      yield return 2.4f;
      if (!K.Two2) yield break;
      // he tries. No. Step aside, this is a job for somebody tall
      z.P.eyes = null;
      yield return K.Of(z, z.Go(mid + d * 8 * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = -d;
      z.P.turn = 20;
      z.P.a1 = 2.4f;
      t0 = Now;
      while (Now - t0 < 1.0) {
        z.Tiptoe(t0, 0.5f);
        z.P.eyes = "strain";
        if (!K.Two2) yield break;
        yield return null;
      }
      z.P.a1 = 0;
      z.P.hip = 3;
      z.P.q = 0;
      z.P.ly = 0;
      z.P.eyes = "half";
      p.P.eyes = "star";
      p.q.v += 5;
      yield return K.Of(p, p.Still2());
      if (!K.Two2) yield break;
      p.SayX("pixel.job");
      yield return 2.4f;
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.Go(mid - d * 8 * u, "walk"), z.Go(mid + d * 16 * u, "walk"));
      if (!K.Two2) yield break;
      p.dir = d;
      z.dir = -d;
      z.P.turn = 40;
      p.P.turn = 8;
      p.P.a1 = 2.4f;
      t0 = Now;
      while (Now - t0 < 2.2) {
        p.Tiptoe(t0, 0.5f);
        p.P.eyes = "strain";
        if (!K.Two2) yield break;
        yield return null;
      }
      // it is one pixel
      p.P.eyes = "big";
      p.SayX("pixel.miss");
      t0 = Now;
      while (Now - t0 < 2.5) {
        p.Tiptoe(t0, 0.5f);
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.a1 = 0;
      p.P.hip = 3;
      p.P.q = 0;
      p.P.ly = 0;
      p.P.eyes = "sad";
      z.P.eyes = "happy";
      if (!K.Two2) yield break;
      // he hops. That is all it takes
      yield return K.Duet(p, p.Go(mid - d * 13 * u, "walk"), z.Go(mid + d * 8 * u, "walk"));
      if (!K.Two2) yield break;
      p.dir = d;
      z.dir = -d;
      p.P.turn = z.P.turn = 30;
      z.P.a1 = 2.4f;
      z.P.hip = 1.6f;
      yield return 0.2f;
      z.P.hip = 3;
      z.Leap(0, -110 * s);
      t0 = Now;
      while (z.surf == "air" && z.VY < 0) {
        if (!p.OnSurf) yield break;
        yield return null;
      }
      mode = 1;
      while (z.surf == "air") {
        if (!p.OnSurf) yield break;
        yield return null;
      }
      if (!K.Two2) yield break;
      z.P.a1 = 2.4f;
      z.P.eyes = "sly";
      p.P.eyes = "big";
      yield return 0.6f;
      yield return K.Of(z, z.Still2());
      if (!K.Two2) yield break;
      z.SayX("pixel.hop");
      yield return 2.5f;
      if (!K.Two2) yield break;
      p.P.eyes = "half";
      yield return 0.8f;
      mode = 2;
      z.P.a1 = 0;
      p.P.ly = z.P.ly = -1;
      z.P.eyes = "big";
      yield return 1.8f;
      if (!K.Two2) yield break;
      p.P.ly = z.P.ly = 0;
      p.P.eyes = z.P.eyes = null;
      yield return 0.3f;
    }
  }
  // the other one has finished
  IEnumerator Still2() {
    Buddy o = K.Other(this);
    double t0 = Now;
    while (o.bub != null && Now - t0 < 2.5) yield return null;
  }
  public V PawTip {
    get {
      V p = PawUp;
      return hipPt + Rot(new V(p.x * dir * u, p.y * u), rot.x);
    }
  }
}
