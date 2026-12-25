// Clawd the desktop pet: stories they play together, the long versions: who blinks first, a pie.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= who blinks first =================
  void Zed(float dx) {
    V m = OnBody(dx, -10);
    K.At(this, delegate {
      PFx f = K.Fx("z", m.x, m.y);
      f.vy = -22 * s;
      f.vx = 6 * dir * s;
      f.life = 1.5f;
    });
  }
  // one frame of it: nose to nose, and nobody blinks. k = how hard it is by now (0 to 1), dark = he has his sunglasses on
  void Stares(float k, bool dark) {
    nextBlink = Math.Max(nextBlink, Now + 0.6);
    bool hard = k > 0.55f && !dark;
    P.eyes = dark ? "cool" : "big";
    P.lean = 5 * Ease(k * 2.5f) + 4 * k;
    P.bx = hard ? 0.16f * Sin2(Now * 55 + id) : 0;
    P.sweat = k > 0.75f && !dark;
    P.q = 0.02f * Sin2(Now * 3 + id);
    if (k > 0.85f && !dark && Chance(0.035)) {
      V m = OnBody(Rnd(0, 5), -5.2f);
      K.At(this, delegate {
        PFx f = K.Fx("drop", m.x, m.y);
        f.vx = dir * Rnd(4, 16) * s;
        f.vy = -8 * s;
        f.g = 260 * s;
        f.life = 0.6f;
      });
    }
  }
  // for a while. aside = what else there is to do in every frame of it
  IEnumerator StareOn(Buddy p, Buddy z, float sec, float k0, float k1, bool dark, Action aside) {
    double t0 = Now;
    while (Now - t0 < sec) {
      float k = Lerp(k0, k1, (float)((Now - t0) / sec));
      p.Stares(k, false);
      z.Stares(k, dark);
      if (aside != null) aside();
      if (!K.Two2) yield break;
      yield return null;
    }
  }
  // the funniest faces he has. His eyes stay open all the time
  IEnumerator Faces(int n) {
    for (int i = 0; i < n; i++) {
      double t0 = Now;
      float T = 1.15f;
      while (Now - t0 < T) {
        float e1 = (float)(Now - t0), k = Ease(e1 * 6) * Ease((T - e1) * 9);
        nextBlink = Math.Max(nextBlink, Now + 0.6);
        P.bx = 0;
        P.sweat = false;
        if (i == 0) {
          P.eyes = "swirl";
          P.puff = true;
          P.a0 = P.a1 = (2.2f + 0.4f * Sin2(e1 * 24)) * k;
          P.lean = 4;
          P.q = -0.05f * k;
        } else if (i == 1) {
          P.puff = false;
          P.eyes = "big";
          P.mouth = "yawn";
          P.a0 = 0;
          P.a1 = 0;
          P.lean = -16 * k + 5;
          P.q = 0.11f * k;
        } else {
          P.eyes = "big";
          P.mouth = "flat";
          P.puff = true;
          P.lean = 5 + 9 * k;
          P.a0 = P.a1 = -0.8f * k;
          P.q = 0.04f * Sin2(e1 * 32);
        }
        yield return null;
      }
    }
    P.puff = false;
    P.mouth = null;
    P.a0 = P.a1 = 0;
    P.q = 0;
  }
  // a feather slides down over his face. He holds on, he holds on. Then he sneezes. off = the moment it is blown away
  IEnumerator Tickled(Thing f, Action off) {
    double t0 = Now;
    while (Now - t0 < 1.4) {
      float k = (float)((Now - t0) / 1.4);
      V tip = OnBody(1.5f + 6 * k, -9.2f + 3.6f * k * k);
      f.x = tip.x;
      f.y = tip.y;
      f.tilt = 60 * k * dir;
      P.eyes = "strain";
      P.sweat = false;
      P.bx = 0;
      P.q = 0.1f * k;
      P.lean = 7 - 14 * k;
      P.mouth = k > 0.55f ? "o" : null;
      if (!OnSurf) yield break;
      yield return null;
    }
    P.lean = 18;
    P.q = -0.12f;
    P.eyes = "closed";
    P.mouth = "open";
    q.v -= 8;
    off();
    K.At(this, delegate {
      V m = OnBody(8, -5);
      for (int i = 0; i < 9; i++) {
        PFx g = K.Fx("dust", m.x, m.y);
        g.vx = dir * Rnd(60, 220) * s;
        g.vy = Rnd(-40, 20) * s;
        g.drag = 3;
        g.life = 0.5f;
      }
    });
    yield return 0.4f;
    P.mouth = null;
    P.lean = 0;
    P.q = 0;
    P.eyes = null;
    yield return 0.35f;
  }
  // he puts his sunglasses away again
  IEnumerator ShadesOff() {
    float t1 = P.turn;
    P.turn = 128;
    P.a1 = 0.2f;
    P.f1 = -1.6f;
    yield return 0.4f;
    P.eyes = null;
    P.a1 = P.f1 = 0;
    P.turn = t1;
    yield return 0.3f;
  }
  // 0 a feather decides, and then it comes back, 1 nobody blinks. Nobody is awake either, 2 those glasses
  public IEnumerator D_Stare() {
    Buddy o = K.B;
    int way = K.DuoWay(3);
    Buddy p = Chance(0.5) ? this : o, z = p == this ? o : this;
    Buddy[] both = { p, z };
    bool cool = way == 2;
    double t0;
    yield return K.MeetUp(20 * u, "walk");
    if (!K.Two2) yield break;
    K.Facing2(44);
    int pd = p.dir;
    float fl = mon.ground;
    // you and me. Now
    p.P.eyes = "grumpy";
    p.P.lean = 6;
    yield return 0.6f;
    p.P.a1 = 1.4f;
    p.P.f1 = 1.6f;
    p.q.v += 3;
    if (!K.Two2) yield break;
    p.SayX("stare.go");
    yield return 0.4f;
    z.P.eyes = "big";
    yield return 1.3f;
    z.P.eyes = "half";
    yield return 0.9f;
    p.P.a1 = p.P.f1 = 0;
    p.P.lean = 0;
    if (!K.Two2) yield break;
    yield return K.Of(z, z.Nod(2));
    if (!K.Two2) yield break;
    // first the necks. This is a serious sport
    yield return K.Duet(p, p.Limber(0), z.Limber(0));
    if (!K.Two2) yield break;
    K.Facing2(44);
    yield return 0.2f;
    // one moment, he has to get something
    if (cool) {
      z.P.a1 = 1.6f;
      z.P.f1 = 1;
      yield return 0.6f;
      z.P.turn = 128;
      z.P.a1 = 0.2f;
      z.P.f1 = -1.6f;
      p.P.lean = 7;
      p.P.lx = pd;
      yield return 0.8f;
      z.P.eyes = "cool";
      z.P.a1 = z.P.f1 = 0;
      z.P.turn = 44;
      z.q.v += 4;
      p.P.lean = 0;
      p.P.lx = 0;
      p.P.eyes = "big";
      yield return 0.9f;
      p.P.eyes = "half";
      p.P.turn = 8;
      yield return 1.0f;
      if (!K.Two2) yield break;
      p.P.eyes = null;
      yield return K.Of(p, p.Shrug());
      if (!K.Two2) yield break;
      K.Facing2(44);
    }
    yield return K.Duet(p, p.SitDown(false), z.SitDown(false));
    if (!K.Two2) yield break;
    K.Facing2(44);
    // one, two, three
    foreach (Buddy b in both) b.P.eyes = cool && b == z ? "cool" : "closed";
    yield return 0.6f;
    for (int i = 0; i < 3; i++) {
      foreach (Buddy b in both) {
        b.P.ly = 0.9f;
        b.P.q = -0.06f;
        b.P.lean = 5;
      }
      yield return 0.16f;
      foreach (Buddy b in both) {
        b.P.ly = 0;
        b.P.q = 0;
        b.P.lean = 0;
      }
      yield return 0.36f;
      if (!K.Two2) yield break;
    }
    p.q.v += 8;
    z.q.v += 8;
    yield return StareOn(p, z, 3.0f, 0, 0.5f, cool, null);
    if (!K.Two2) yield break;
    // over there, look! No. Nobody falls for that
    for (int i = 0; i < (way == 0 ? 2 : 1); i++) {
      Buddy a = i == 0 ? p : z, b = i == 0 ? z : p;
      int bd = b.dir;
      bool sees = !(cool && b == z);
      a.SayX("stare.trick");
      t0 = Now;
      yield return StareOn(p, z, 2.7f, 0.4f, 0.5f, cool, delegate {
        float e1 = (float)(Now - t0), w = Sin2(Cl((e1 - 0.6f) / 1.9f, 0, 1) * Math.PI);
        a.P.a1 = 1.6f;
        a.P.f1 = 1.5f + 0.4f * Sin2(e1 * 9);
        a.P.eyes = "big";
        if (sees) {
          b.P.lx = -bd * 1.0f * w * (0.7f + 0.3f * Sin2(e1 * 15));
          b.P.ly = -0.5f * w;
          b.P.bx = 0.14f * w * Sin2(Now * 50);
        }
      });
      a.P.a1 = a.P.f1 = 0;
      b.P.lx = b.P.ly = 0;
      b.P.bx = 0;
      if (!K.Two2) yield break;
      yield return StareOn(p, z, 0.8f, 0.5f, 0.5f, cool, null);
      if (!K.Two2) yield break;
    }
    // then with faces
    for (int i = 0; i < (way == 0 ? 2 : 1); i++) {
      Buddy a = i == 0 ? p : z, b = i == 0 ? z : p;
      Co f1 = new Co();
      f1.Start(K.Of(a, a.Faces(i == 0 ? 3 : 2)));
      bool dark = cool && b == z;
      t0 = Now;
      double nz = Now + 1.9;
      while (f1.Step(Now)) {
        float e1 = (float)(Now - t0);
        b.Stares(0.5f, dark);
        if (!dark) {
          float w = Ease(e1 / 2.4f);
          b.P.q = 0.06f * w * Sin2(Now * 34);
          b.P.mouth = w > 0.4f ? "flat" : null;
          b.P.lean = 5 - 6 * w;
        } else if (Now > nz) {
          nz = Now + 60;
          z.Zed(1);
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      a.Stares(0.5f, cool && a == z);
      b.P.mouth = null;
      b.P.q = 0;
      yield return StareOn(p, z, 0.7f, 0.5f, 0.6f, cool, null);
      if (!K.Two2) yield break;
    }
    if (way == 0) {
      // it begins to hurt. And there is something coming down from above
      yield return StareOn(p, z, 2.2f, 0.7f, 1, false, null);
      if (!K.Two2) yield break;
      Thing f = z.Air("feather", (p.X + z.X) / 2 + pd * 26 * u, fl - 70 * u, 2);
      f.dir = 1;
      f.q.outw = 60;
      f.shadow = 0;
      f.fall = false;
      float fx0 = f.x, fy0 = f.y;
      t0 = Now;
      yield return StareOn(p, z, 3.4f, 1, 1, false, delegate {
        float k = Cl((float)((Now - t0) / 3.4), 0, 1);
        V tip = z.OnBody(1.5f, -9.2f);
        f.x = Lerp(fx0, tip.x, k) + 11 * u * Sin2(k * 15) * (1 - k);
        f.y = Lerp(fy0, tip.y, k);
        f.tilt = 24 * Cos2(k * 15) * (1 - k);
        if (k > 0.12f) {
          p.LookAt(f.x, f.y, false);
          z.LookAt(f.x, f.y, false);
        }
      });
      if (!K.Two2) yield break;
      foreach (Buddy b in both) { b.P.lx = b.P.ly = 0; }
      // it is off again, up, and it takes its time
      bool land = false;
      Action away = delegate {
        float hx0 = f.x, hy0 = f.y;
        double s0 = Now;
        f.onTick = delegate(Thing q0) {
          if (land) return;
          float e1 = (float)(Now - s0), up = Ease(Math.Min(1, e1 / 1.0f)), dn = Cl((e1 - 1.0f) / 10, 0, 1), h =
              Lerp(Lerp(fl - hy0, 74 * u, up), 27 * u, dn);
          q0.x = Lerp(hx0, p.X, Ease(Math.Min(1, e1 / 3))) + 10 * u * Sin2(e1 * 1.9) * Math.Min(1, e1);
          q0.y = fl - h;
          q0.tilt = 22 * Cos2(e1 * 1.9);
        };
      };
      p.nextBlink = Now + 40;
      yield return K.Of(z, z.Tickled(f, away));
      if (!K.Two2) yield break;
      p.P.eyes = "big";
      p.P.sweat = false;
      p.P.bx = 0;
      p.q.v += 6;
      yield return 0.7f;
      if (!K.Two2) yield break;
      // he has won. Only now they do not close any more
      yield return K.Of(p, p.StandUp());
      if (!K.Two2) yield break;
      p.P.lean = 0;
      p.P.turn = 14;
      for (int i = 0; i < 2; i++) {
        p.P.a0 = p.P.a1 = 2.3f;
        p.P.eyes = "big";
        p.q.v += 5;
        p.Hop(12);
        while (p.surf == "air") {
          p.P.eyes = "big";
          yield return null;
        }
        yield return 0.08f;
      }
      if (!K.Two2) yield break;
      p.P.a0 = p.P.a1 = 0;
      z.P.eyes = "half";
      p.SayX("stare.won");
      yield return 2.5f;
      if (!K.Two2) yield break;
      p.P.turn = 10;
      p.P.lx = 0;
      yield return 0.5f;
      for (int i = 0; i < 2; i++) {
        p.HandsTo(0, -5.6f, 6.5f);
        yield return 0.2f;
        p.P.lid = 1;
        p.HandsTo(0, -4.4f, 6.5f);
        yield return 0.45f;
        p.P.on0 = p.P.on1 = p.P.front = false;
        yield return 0.25f;
        p.P.lid = 0;
        p.P.eyes = "big";
        p.q.v += 6;
        yield return 0.6f;
        if (!K.Two2) yield break;
      }
      // help
      z.P.eyes = null;
      t0 = Now;
      while (Now - t0 < 1.5) {
        float e1 = (float)(Now - t0);
        p.P.a0 = p.P.a1 = 2.0f + 0.4f * Sin2(e1 * 21);
        p.P.eyes = "big";
        p.P.mouth = "o";
        p.P.turn = 30 * Sin2(e1 * 8);
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.a0 = p.P.a1 = 0;
      p.P.mouth = null;
      p.dir = pd;
      p.P.turn = 44;
      yield return K.Of(z, z.StandUp());
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Go(p.X + pd * 18.5f * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = -pd;
      z.P.turn = 46;
      z.P.lean = 7;
      z.P.eyes = "half";
      yield return 0.8f;
      z.P.a1 = 1.4f;
      z.P.f1 = 3;
      yield return 0.16f;
      p.P.eyes = "closed";
      p.q.v -= 5;
      p.P.lean = -4;
      K.At(p, delegate {
        V m = p.OnBody(4, -7);
        K.Spark(m.x, m.y, 4);
      });
      yield return 0.25f;
      z.P.a1 = z.P.f1 = 0;
      z.P.lean = 0;
      z.P.eyes = null;
      yield return 0.6f;
      if (!K.Two2) yield break;
      p.nextBlink = Now + 9;
      p.P.lean = 0;
      p.P.eyes = null;
      yield return 0.35f;
      p.P.eyes = "closed";
      yield return 0.35f;
      p.P.eyes = null;
      yield return 0.35f;
      p.P.eyes = "happy";
      p.q.v += 4;
      yield return K.Of(p, p.Nod(1));
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Sigh());
      if (!K.Two2) yield break;
      K.Facing2(44);
      p.P.eyes = "closed";
      // and here it comes. On his nose, this time
      land = true;
      fx0 = f.x;
      fy0 = f.y;
      t0 = Now;
      while (Now - t0 < 1.6) {
        float k = (float)((Now - t0) / 1.6);
        V tip = p.OnBody(1.5f, -9.2f);
        f.x = Lerp(fx0, tip.x, Ease(k)) + 4 * u * Sin2(k * 9) * (1 - k);
        f.y = Lerp(fy0, tip.y, k);
        f.tilt = 20 * Cos2(k * 9) * (1 - k);
        z.LookAt(f.x, f.y, false);
        if (k > 0.3f) z.P.eyes = "big";
        if (!K.Two2) yield break;
        yield return null;
      }
      z.P.lx = z.P.ly = 0;
      yield return K.Of(p, p.Tickled(f, delegate {
        float hx0 = f.x, hy0 = f.y;
        double s0 = Now;
        float ex = Math.Abs(p.X - pd * 24 * u - (mon.Min + mon.Max) / 2) < (mon.Max - mon.Min) / 2
            ? p.X - pd * 24 * u : p.X + pd * 42 * u;
        f.onTick = delegate(Thing q0) {
          float e1 = (float)(Now - s0), k = Cl(e1 / 3.4f, 0, 1), up =
              Sin2(Math.Min(1, e1 / 1.6f) * Math.PI * 0.5) * (1 - k);
          q0.x = Lerp(hx0, ex, Ease(k)) + 7 * u * Sin2(e1 * 3.4) * (1 - k);
          q0.y = Lerp(hy0, fl - U(0.6f), k * k) - 34 * u * up * (1 - k);
          q0.tilt = 24 * Cos2(e1 * 3.4) * (1 - k);
          if (k >= 1) {
            q0.onTick = null;
            q0.y = fl;
            q0.tilt = 0;
            q0.rest = true;
            q0.shadow = -1;
          }
        };
      }));
      if (!K.Two2) yield break;
      p.P.eyes = "swirl";
      yield return 0.5f;
      p.P.eyes = null;
      yield return K.Of(z, z.Giggle(1.3f));
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.Giggle(1.3f), z.Giggle(1.0f));
      if (!K.Two2) yield break;
      // that thing had better come with him
      t0 = Now;
      p.dir = f.x >= p.X ? 1 : -1;
      p.P.turn = 40;
      while (!f.rest && Now - t0 < 4) {
        p.LookAt(f.x, f.y, false);
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.lx = p.P.ly = 0;
      if (!f.gone) {
        yield return K.Of(p, p.Beside(f.x, 11, "walk"));
        if (!K.Two2) yield break;
        p.P.lean = 8;
        yield return 0.15f;
        p.P.lean = 0;
        yield return K.Of(p, p.Grab(f));
        if (!K.Two2) yield break;
        p.P.a1 = 1.3f;
        p.P.f1 = 1.8f;
        p.P.eyes = "half";
        yield return 0.7f;
        p.P.eyes = null;
        yield return K.Of(p, p.Stow(1));
        if (!K.Two2) yield break;
      }
      yield return TapPaws(p, z);
      if (!K.Two2) yield break;
    } else if (way == 1) {
      // one of them yawns, with his eyes open. That is catching
      foreach (Buddy a in new Buddy[] { z, p }) {
        t0 = Now;
        Buddy a1 = a;
        yield return StareOn(p, z, 1.5f, 0.5f, 0.5f, false, delegate {
          float k = Sin2(Cl((float)((Now - t0) / 1.4), 0, 1) * Math.PI);
          a1.P.mouth = k > 0.25f ? "yawn" : null;
          a1.P.q = 0.11f * k;
          a1.P.lean = 5 - 9 * k;
        });
        a.P.mouth = null;
        if (!K.Two2) yield break;
      }
      // slowly, slowly
      t0 = Now;
      double nz = Now + 2.6;
      while (Now - t0 < 6.4) {
        float e1 = (float)(Now - t0), k = Ease(e1 / 3.2f);
        int i = 0;
        foreach (Buddy b in both) {
          float drop = e1 - 1.1f - 0.8f * i, nod = drop > 0 && drop < 0.9f ? Sin2(drop / 0.9f * Math.PI) : 0;
          b.nextBlink = Math.Max(b.nextBlink, Now + 0.6);
          b.P.eyes = drop > 1.4f ? "closed" : drop > 0.45f ? "half" : "big";
          b.P.lean = 5 + 11 * k + 5 * nod;
          b.P.bx = b.dir * 0.9f * k;
          b.P.q = -0.05f * k + 0.03f * Sin2(e1 * 2.2 + i);
          b.P.sweat = false;
          i++;
        }
        if (Now > nz) {
          nz = Now + 0.8;
          (((int)(e1 / 0.8f)) % 2 == 0 ? p : z).Zed(2);
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      // forehead against forehead. Until one of them slides off
      t0 = Now;
      nz = 0;
      while (Now - t0 < 1.7) {
        float e1 = (float)(Now - t0), k = Ease(e1 / 1.7f);
        p.P.eyes = z.P.eyes = "closed";
        p.P.lean = 16 - 26 * k;
        p.P.bx = p.dir * 0.9f * (1 - k);
        z.P.lean = 16 + 3 * k;
        z.P.q = -0.05f - 0.05f * k;
        if (Now > nz) {
          nz = Now + 0.7;
          z.Zed(1);
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.bx = 0;
      yield return K.Of(p, p.Topple(-1));
      if (!K.Two2) yield break;
      p.P.eyes = "big";
      z.P.eyes = "big";
      z.P.lean = -7;
      z.P.bx = 0;
      z.q.v += 10;
      K.At(z, delegate {
        PFx f = K.Fx("bang", z.Head.x, z.Head.y - 3 * u);
        f.life = 0.5f;
      });
      yield return 0.9f;
      if (!K.Two2) yield break;
      z.P.lean = 5;
      z.P.eyes = null;
      yield return 0.4f;
      p.P.sit = 0;
      p.P.lean = 0;
      yield return K.Duet(p, p.GetUp(), z.StandUp());
      if (!K.Two2) yield break;
      foreach (Buddy b in both) b.Easy();
      K.Facing2(44);
      yield return 0.4f;
      // hm. And now?
      p.SayX("stare.who");
      yield return 2.5f;
      if (!K.Two2) yield break;
      p.P.eyes = z.P.eyes = "half";
      yield return 0.6f;
      p.P.eyes = z.P.eyes = null;
      yield return K.Duet(p, p.Shrug(), z.Shrug());
      if (!K.Two2) yield break;
      K.Facing2(44);
      yield return 0.3f;
      yield return K.Of(z, z.Yawn());
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Yawn());
      if (!K.Two2) yield break;
      yield return TapPaws(p, z);
      if (!K.Two2) yield break;
    } else {
      // the other one does not even tremble. How does he do it?
      double nz = Now + 0.4;
      Action snore = delegate {
        z.P.lean = 5 + 2 * Sin2(Now * 1.8);
        z.P.q = 0.04f * Sin2(Now * 2.2);
        if (Now > nz) {
          nz = Now + 1.1;
          z.Zed(1);
        }
      };
      yield return StareOn(p, z, 3.4f, 0.7f, 1, true, snore);
      if (!K.Two2) yield break;
      // he cannot do it any longer
      p.P.sweat = false;
      p.P.bx = 0;
      p.P.eyes = "closed";
      p.q.v -= 4;
      p.P.lean = 0;
      yield return Along(Wait(1.0), snore);
      if (!K.Two2) yield break;
      p.P.eyes = "half";
      yield return Along(Wait(0.7), snore);
      p.P.eyes = null;
      if (!K.Two2) yield break;
      yield return Along(K.Of(p, p.StandUp()), snore);
      if (!K.Two2) yield break;
      // hello? Is anybody at home?
      yield return Along(K.Of(p, p.Go(z.X - pd * 15 * u, "sneak")), snore);
      if (!K.Two2) yield break;
      p.dir = pd;
      p.P.turn = 46;
      p.P.lean = 6;
      t0 = Now;
      while (Now - t0 < 1.5) {
        float e1 = (float)(Now - t0);
        snore();
        p.P.a1 = 1.6f + 0.6f * Sin2(e1 * 13);
        p.P.f1 = 1.6f;
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.a1 = p.P.f1 = 0;
      p.P.eyes = "half";
      yield return Along(Wait(0.6), snore);
      if (!K.Two2) yield break;
      // off with them
      p.P.a1 = 1.7f;
      p.P.f1 = 3;
      p.P.lean = 10;
      yield return Along(Wait(0.35), snore);
      if (!K.Two2) yield break;
      z.P.eyes = "closed";
      p.Take(1, "shades");
      p.P.a1 = 1.4f;
      p.P.f1 = 2;
      p.P.lean = 0;
      p.P.eyes = "big";
      p.q.v += 5;
      Action s2 = delegate {
        snore();
        z.P.eyes = "closed";
      };
      yield return Along(Wait(1.0), s2);
      if (!K.Two2) yield break;
      z.Zed(1);
      p.P.turn = 26;
      p.P.eyes = "half";
      p.SayX("stare.asleep");
      yield return Along(Wait(2.5), s2);
      if (!K.Two2) yield break;
      // well. If that is how it is done
      p.P.ly = 0.6f;
      p.P.eyes = null;
      yield return Along(Wait(0.7), s2);
      p.P.ly = 0;
      p.P.eyes = "sly";
      yield return Along(Wait(0.5), s2);
      if (!K.Two2) yield break;
      p.P.a1 = 2.3f;
      p.P.f1 = 0.6f;
      yield return Along(Wait(0.25), s2);
      p.Empty(1);
      p.P.a1 = p.P.f1 = 0;
      p.P.eyes = "cool";
      p.q.v += 4;
      yield return Along(Wait(0.8), s2);
      if (!K.Two2) yield break;
      yield return Along(K.Of(p, p.Go(z.X - pd * 17.5f * u, "walk")), s2);
      if (!K.Two2) yield break;
      p.dir = -pd;
      p.P.turn = 34;
      yield return Along(K.Of(p, p.SitDown(false)), s2);
      if (!K.Two2) yield break;
      t0 = Now;
      nz = Now + 1.5;
      double pz = Now + 1.4;
      while (Now - t0 < 4.2) {
        float e1 = (float)(Now - t0);
        s2();
        p.P.eyes = "cool";
        p.P.lean = -7 * Ease(e1 / 1.4f);
        p.P.q = 0.04f * Sin2(e1 * 2.4) * Math.Min(1, e1);
        if (Now > pz) {
          pz = Now + 1.1;
          p.Zed(1);
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      // mm? He feels for his glasses. There they are
      Action p2 = delegate {
        p.P.lean = -7;
        p.P.q = 0.04f * Sin2(Now * 2.4);
        if (Now > pz) {
          pz = Now + 1.3;
          p.Zed(1);
        }
      };
      z.P.q = 0;
      z.P.lean = 0;
      z.P.eyes = "half";
      yield return Along(Wait(0.8), p2);
      if (!K.Two2) yield break;
      z.P.eyes = null;
      z.P.turn = 14;
      z.HandTo(1.8f, -6.2f);
      yield return Along(Wait(0.7), p2);
      z.P.on1 = z.P.front = false;
      z.P.eyes = "big";
      yield return Along(Wait(0.5), p2);
      if (!K.Two2) yield break;
      z.P.turn = 44;
      z.P.lean = 6;
      z.P.eyes = "half";
      yield return Along(Wait(0.9), p2);
      if (!K.Two2) yield break;
      z.P.a1 = 1.7f;
      z.P.f1 = 3;
      z.P.eyes = "sly";
      yield return Along(Wait(0.4), p2);
      if (!K.Two2) yield break;
      z.Take(1, "shades");
      p.P.eyes = "closed";
      z.P.a1 = 1.3f;
      z.P.f1 = 2;
      z.P.lean = 0;
      yield return Along(Wait(0.5), p2);
      z.P.a1 = 2.3f;
      z.P.f1 = 0.6f;
      yield return Along(Wait(0.25), p2);
      if (!K.Two2) yield break;
      z.Empty(1);
      z.P.a1 = z.P.f1 = 0;
      z.P.eyes = "cool";
      z.q.v += 4;
      yield return Along(Wait(0.6), p2);
      if (!K.Two2) yield break;
      // he has been sitting here like this all the time
      for (int i = 0; i < 2; i++) {
        z.P.a1 = 1.2f;
        z.P.f1 = 3;
        yield return 0.12f;
        p.q.v -= 2;
        z.P.f1 = 1.4f;
        yield return 0.18f;
      }
      z.P.a1 = z.P.f1 = 0;
      if (!K.Two2) yield break;
      p.P.q = 0;
      p.P.lean = 0;
      p.P.eyes = "half";
      yield return 0.5f;
      p.P.eyes = "big";
      p.dir = pd;
      p.P.turn = 40;
      p.q.v += 6;
      yield return 0.7f;
      if (!K.Two2) yield break;
      z.SayX("stare.won");
      yield return 1.6f;
      p.P.eyes = "half";
      yield return 1.0f;
      if (!K.Two2) yield break;
      p.P.turn = 10;
      yield return 0.7f;
      yield return K.Of(p, p.Palm());
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Giggle(1.2f));
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.StandUp(), z.StandUp());
      if (!K.Two2) yield break;
      yield return K.Of(z, z.ShadesOff());
      if (!K.Two2) yield break;
      yield return TapPaws(p, z);
      if (!K.Two2) yield break;
    }
    P.eyes = o.P.eyes = null;
    nextBlink = Now + 1;
    o.nextBlink = Now + 1.4;
    yield return 0.3f;
  }

  // ================= a pie =================
  // the cream on his face
  Thing Creamed() {
    Thing c = Air("splat", X, Y, 12);
    c.shadow = 0;
    c.dir = 1;
    c.Facing(90 + YawDeg);
    c.onTick = delegate(Thing z) {
      V m = OnBody(0, -5.3f);
      z.x = m.x;
      z.y = m.y + U(4.6f);
      z.tilt = P.lean * dir;
      z.Facing(90 + YawDeg);
    };
    q.v -= 9;
    hip.v -= 25;
    V f0 = OnBody(6, -5);
    Splash(f0.x, f0.y, 14, 0.7f, "#FFF7E4");
    K.At(this, delegate {
      PFx f = K.Fx("ring", f0.x, f0.y);
      f.life = 0.3f;
      f.size = 1.1f;
      f.col = Ink.H("#FFF7E4");
    });
    return c;
  }
  // it runs down
  IEnumerator Drips(Thing c, float to, float sec) {
    float a0 = c.q.a;
    double t0 = Now;
    while (Now - t0 < sec) {
      c.q.a = Lerp(a0, to, (float)((Now - t0) / sec));
      yield return null;
    }
  }
  // two eyes come out of it, one paw after the other. Then he licks the rest
  IEnumerator Lick(Thing c, float sec) {
    double t0 = Now;
    P.mouth = "chew";
    while (Now - t0 < sec) {
      float k = (float)((Now - t0) / sec);
      c.q.b = k * 0.97f;
      P.q = 0.035f * Sin2(k * sec * 26);
      yield return null;
    }
    c.End();
    stuff.Remove(c);
    P.mouth = null;
    P.q = 0;
  }
  Thing Hurl(int d) {
    V h = Hand(1);
    Empty(1);
    Thing t = Air("pie", h.x, h.y, 2);
    t.dir = 1;
    t.fall = false;
    t.tilt = d * 80;
    t.shadow = 0;
    return t;
  }
  // away with it, behind his back: only the owner can still see it. eaten = how much of it is gone
  Thing Hides(float eaten) {
    V h0 = Hand(1);
    double t9 = Now;
    Empty(1);
    P.a1 = P.f1 = 0;
    P.a0 = -0.7f;
    P.f0 = -1.2f;
    P.lean = 0;
    Thing t = Air("pie", h0.x, h0.y, 10);
    t.own = true;
    t.q.a = eaten;
    t.dir = 1;
    t.fall = false;
    t.shadow = 0;
    t.onTick = delegate(Thing q0) {
      V m = OnBody(-6.6f, -2.4f);
      float k = Ease((float)((Now - t9) / 0.22));
      q0.x = Lerp(h0.x, m.x, k);
      q0.y = Lerp(h0.y, m.y, k);
      q0.tilt = -8 * dir * k;
    };
    q.v += 5;
    return t;
  }
  Look Shows(Thing t) {
    float a = t == null ? 0 : t.q.a;
    if (t != null) {
      t.End();
      stuff.Remove(t);
    }
    P.a0 = P.f0 = 0;
    Look l = Take(1, "pie");
    l.a = a;
    if (t != null) Grown(l, new V(t.x, t.y), t.tilt);
    return l;
  }
  // psst. This is only for the owner
  IEnumerator Whispers(string key) {
    P.turn = 8;
    P.eyes = "sly";
    HandTo(4.4f, -4.6f);
    yield return 0.3f;
    if (!OnSurf) yield break;
    SayX(key);
    yield return 2.5f;
    P.on1 = P.front = false;
    P.eyes = null;
    yield return 0.15f;
  }
  // the paw with the pie goes back
  void Aims() {
    P.turn = 40;
    P.eyes = "sly";
    P.a1 = 2.2f;
    P.f1 = -0.5f;
    P.lean = -9;
  }
  void Throws() {
    P.a1 = 1.2f;
    P.f1 = 3;
    P.lean = 12;
  }
  // 0 it slips out of his paw, straight up, 1 he turns round, twice. The third time he turns round too, 2 both of them had the same idea
  public IEnumerator D_Pie() {
    Buddy o = K.B;
    int way = K.DuoWay(3);
    Buddy p = Chance(0.5) ? this : o, z = p == this ? o : this;
    Buddy[] both = { p, z };
    float fl = mon.ground;
    double t0;
    yield return K.MeetUp(54 * u, "walk");
    if (!K.Two2) yield break;
    int d = p.X <= z.X ? 1 : -1;
    K.Facing2(40);
    // hello, hello
    foreach (Buddy b in both) b.P.eyes = "happy";
    for (int i = 0; i < 4; i++) {
      p.P.a1 = z.P.a1 = 1.8f;
      p.P.f1 = z.P.f1 = i % 2 == 0 ? 1.4f : 0.2f;
      yield return 0.17f;
    }
    foreach (Buddy b in both) b.Easy();
    yield return 0.4f;
    if (!K.Two2) yield break;
    if (way == 2) {
      // one of them has something to tell the owner. The other one too
      z.dir = d;
      z.P.turn = 30;
      yield return K.Of(p, p.Whispers("pie.plan"));
      if (!K.Two2) yield break;
      z.dir = -d;
      p.dir = -d;
      p.P.turn = 30;
      yield return 0.5f;
      yield return K.Of(z, z.Whispers("pie.plan"));
      if (!K.Two2) yield break;
      // back to back, each at his own suitcase
      p.dir = -d;
      z.dir = d;
      yield return K.Duet(p, p.Fetch(1, "pie"), Then(Wait(0.25), delegate { }));
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Fetch(1, "pie"));
      if (!K.Two2) yield break;
      foreach (Buddy b in both) {
        b.P.a1 = 1.3f;
        b.P.f1 = 2;
        b.P.eyes = "sly";
        b.P.turn = 20;
      }
      yield return 0.8f;
      if (!K.Two2) yield break;
      Thing hp = p.Hides(0), hz = z.Hides(0);
      p.dir = d;
      z.dir = -d;
      foreach (Buddy b in both) {
        b.P.turn = 34;
        b.P.eyes = "happy";
      }
      // oh, nothing. Nothing at all
      yield return 0.6f;
      yield return K.Duet(p, p.Whistle(1.5f), z.Whistle(1.6f));
      if (!K.Two2) yield break;
      foreach (Buddy b in both) {
        b.P.a0 = -0.7f;
        b.P.f0 = -1.2f;
        b.P.turn = 34;
        b.P.eyes = "happy";
      }
      float m1 = (p.X + z.X) / 2;
      p.dir = d;
      z.dir = -d;
      yield return K.Duet(p, p.Go(m1 - d * 19 * u, "sneak"), z.Go(m1 + d * 19 * u, "sneak"));
      if (!K.Two2) yield break;
      K.Facing2(34);
      yield return 0.5f;
      // now! Oh
      p.Shows(hp);
      z.Shows(hz);
      foreach (Buddy b in both) {
        b.Aims();
        b.P.eyes = "grumpy";
        b.q.v += 5;
      }
      yield return 0.55f;
      foreach (Buddy b in both) {
        b.P.eyes = "big";
        b.q.v += 6;
        Buddy b1 = b;
        K.At(b, delegate {
          PFx f = K.Fx("bang", b1.Head.x, b1.Head.y - 3 * u);
          f.life = 0.6f;
        });
      }
      yield return 1.1f;
      if (!K.Two2) yield break;
      // shall we pretend that this has not happened?
      foreach (Buddy b in both) {
        b.P.lean = 0;
        b.P.a1 = 1.2f;
        b.P.f1 = 1.6f;
      }
      yield return 0.5f;
      hp = p.Hides(0);
      hz = z.Hides(0);
      foreach (Buddy b in both) b.P.turn = 12;
      yield return K.Duet(p, p.Whistle(1.3f), z.Whistle(1.3f));
      if (!K.Two2) yield break;
      foreach (Buddy b in both) {
        b.P.a0 = -0.7f;
        b.P.f0 = -1.2f;
        b.P.turn = 26;
        b.P.eyes = "half";
        b.P.lx = b.dir;
      }
      yield return 0.9f;
      if (!K.Two2) yield break;
      foreach (Buddy b in both) b.P.lx = 0;
      p.Shows(hp);
      z.Shows(hz);
      K.Facing2(40);
      foreach (Buddy b in both) {
        b.Aims();
        b.P.eyes = "strain";
      }
      yield return 0.3f;
      foreach (Buddy b in both) b.Throws();
      yield return 0.05f;
      if (!K.Two2) yield break;
      Thing a1 = p.Hurl(d), a2 = z.Hurl(-d);
      float x1 = a1.x, x2 = a2.x, y1 = a1.y, y2 = a2.y, m0 = (x1 + x2) / 2;
      t0 = Now;
      while (Now - t0 < 0.14) {
        float k = (float)((Now - t0) / 0.14);
        a1.x = Lerp(x1, m0 - d * 3 * u, k);
        a2.x = Lerp(x2, m0 + d * 3 * u, k);
        a1.y = y1 - 3 * u * k;
        a2.y = y2 - 3 * u * k;
        yield return null;
      }
      a1.End();
      a2.End();
      p.stuff.Remove(a1);
      z.stuff.Remove(a2);
      // right in the middle. There is enough for everybody
      K.At(p, delegate {
        PFx f = K.Fx("ring", m0, y1 - 3 * u);
        f.life = 0.4f;
        f.size = 1.8f;
        f.col = Ink.H("#FFFFFF");
      });
      p.Splash(m0, y1 - 3 * u, 26, 1.1f, "#FFF7E4");
      Thing c1 = p.Creamed(), c2 = z.Creamed();
      foreach (Buddy b in both) {
        b.Easy();
        b.P.lean = -9;
        b.VX = -b.dir * 70 * s;
      }
      yield return 0.3f;
      foreach (Buddy b in both) {
        b.VX = 0;
        b.P.lean = 0;
      }
      yield return K.Duet(p, p.Drips(c1, 0.6f, 2.0f), z.Drips(c2, 0.6f, 2.0f));
      if (!K.Two2) yield break;
      p.dir = d;
      z.dir = -d;
      yield return K.Duet(p, p.Lick(c1, 1.0f), z.Lick(c2, 1.5f));
      if (!K.Two2) yield break;
      K.Facing2(40);
      P.eyes = o.P.eyes = "star";
      yield return 0.7f;
      z.SayX("pie.same");
      yield return 2.2f;
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.Giggle(1.5f), z.Giggle(1.3f));
      if (!K.Two2) yield break;
      // there is one more. Careful!
      yield return K.Of(p, p.Fetch(1, "pie"));
      if (!K.Two2) yield break;
      p.dir = d;
      p.P.turn = 40;
      p.P.a1 = 1.3f;
      p.P.f1 = 2;
      z.P.eyes = "big";
      z.P.hip = 2;
      z.P.lean = -8;
      z.P.a0 = z.P.a1 = 1.9f;
      yield return 1.1f;
      if (!K.Two2) yield break;
      p.P.eyes = "happy";
      yield return K.Of(p, p.NoNo());
      if (!K.Two2) yield break;
      p.dir = d;
      p.P.turn = 44;
      z.Easy();
      yield return K.Duet(p, p.Go((p.X + z.X) / 2 - d * 11.5f * u, "walk"),
          z.Go((p.X + z.X) / 2 + d * 11.5f * u, "walk"));
      if (!K.Two2) yield break;
      K.Facing2(44);
      p.P.a1 = 1.3f;
      p.P.f1 = 2.7f;
      Look q3 = p.hold[1];
      yield return 0.4f;
      for (int i = 0; i < 4; i++) {
        Buddy b = i % 2 == 0 ? z : p;
        b.P.mouth = "o";
        b.P.lean = 11;
        b.P.ly = 0.4f;
        yield return 0.14f;
        q3.a = 0.25f * (i + 1);
        b.Bits(4, "#FFF7E4");
        b.P.lean = 0;
        b.P.ly = 0;
        b.P.eyes = "happy";
        b.P.puff = true;
        yield return K.Of(b, b.Chew(0.6f));
        if (!K.Two2) yield break;
        b.P.puff = false;
      }
      p.P.a1 = 1.1f;
      p.P.f1 = 1.6f;
      yield return K.Duet(p, p.Gulp(), z.Gulp());
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Stow(1));
      if (!K.Two2) yield break;
      p.P.eyes = z.P.eyes = "happy";
      p.P.blush = z.P.blush = true;
      yield return 1.0f;
      p.P.blush = z.P.blush = false;
      if (!K.Two2) yield break;
      yield return TapPaws(p, z);
    } else if (way == 1) {
      // the other one goes his own way, whistling
      Co hum = new Co();
      Action tune = delegate { hum.Step(Now); };
      z.dir = d;
      hum.Start(K.Of(z, z.Whistle(90)));
      yield return Along(Wait(0.9), tune);
      if (!K.Two2) yield break;
      yield return Along(K.Of(p, p.Whispers("pie.plan")), tune);
      if (!K.Two2) yield break;
      yield return Along(K.Of(p, p.Fetch(1, "pie")), tune);
      if (!K.Two2) yield break;
      p.dir = d;
      p.P.turn = 40;
      p.P.a1 = 1.3f;
      p.P.f1 = 2;
      p.P.eyes = "star";
      yield return Along(Wait(0.8), tune);
      if (!K.Two2) yield break;
      Thing hid = null;
      for (int i = 0; i < 2; i++) {
        // back goes the arm. And he turns round
        p.Aims();
        yield return Along(Wait(i == 0 ? 0.8 : 0.5), tune);
        if (!K.Two2) yield break;
        hum.Stop();
        z.Easy();
        z.P.lx = z.P.ly = 0;
        z.dir = -d;
        z.P.turn = 40;
        hid = p.Hides(0);
        p.P.eyes = null;
        if (i == 0) z.P.eyes = "big";
        yield return K.Of(p, p.Whistle(i == 0 ? 1.4f : 1.0f));
        if (!K.Two2) yield break;
        p.P.a0 = -0.7f;
        p.P.f0 = -1.2f;
        if (i == 0) {
          z.P.eyes = null;
          yield return K.Of(z, z.Shrug());
          if (!K.Two2) yield break;
        }
        // he comes a step nearer. He looks at him from the left, he looks at him from the right
        else {
          z.P.eyes = "half";
          Co w1 = new Co();
          w1.Start(K.Of(p, p.Whistle(60)));
          Action pw = delegate {
            w1.Step(Now);
            p.P.a0 = -0.7f;
            p.P.f0 = -1.2f;
            p.P.sweat = true;
          };
          yield return Along(K.Of(z, z.Go(p.X + d * 24 * u, "walk")), pw);
          if (!K.Two2) yield break;
          z.dir = -d;
          z.P.turn = 44;
          z.P.eyes = "half";
          t0 = Now;
          while (Now - t0 < 2.4) {
            float e1 = (float)(Now - t0);
            pw();
            z.P.lean = 11 * Sin2(e1 * 2.7);
            z.P.ly = 0.4f * Sin2(e1 * 5.3);
            if (!K.Two2) yield break;
            yield return null;
          }
          z.P.lean = 0;
          z.P.ly = 0;
          yield return Along(Wait(0.4), pw);
          if (!K.Two2) yield break;
          w1.Stop();
          p.P.mouth = null;
          p.P.lx = p.P.ly = 0;
          p.P.bx = 0;
          p.P.eyes = "happy";
          p.P.turn = 34;
          p.dir = d;
          yield return 0.7f;
          if (!K.Two2) yield break;
          z.P.eyes = null;
        }
        z.dir = d;
        hum.Start(K.Of(z, z.Whistle(90)));
        if (i == 1) {
          yield return Along(K.Of(z, z.Wander1(d * 7)), delegate { });
          if (!K.Two2) yield break;
          z.dir = d;
        }
        yield return Along(Wait(0.4), tune);
        if (!K.Two2) yield break;
        p.P.sweat = false;
        p.P.turn = 30;
        p.P.eyes = "closed";
        yield return Along(Wait(0.4), tune);
        p.Shows(hid);
        p.P.a1 = 1.3f;
        p.P.f1 = 2;
        p.P.eyes = "sly";
        if (i == 0) {
          yield return Along(K.Of(p, p.Go(p.X + d * 8 * u, "sneak")), tune);
          if (!K.Two2) yield break;
          p.dir = d;
          p.P.a1 = 1.3f;
          p.P.f1 = 2;
        }
        yield return Along(Wait(0.4), tune);
        if (!K.Two2) yield break;
      }
      // the third time. He waits for it. Nothing. Really nothing?
      p.Aims();
      yield return Along(Wait(1.0), tune);
      if (!K.Two2) yield break;
      p.P.eyes = "big";
      yield return Along(Wait(0.8), tune);
      p.P.turn = 12;
      p.P.eyes = null;
      yield return Along(Wait(0.8), tune);
      if (!K.Two2) yield break;
      p.P.turn = 40;
      p.P.eyes = "happy";
      p.P.lean = -13;
      p.q.v += 4;
      yield return Along(Wait(0.4), tune);
      if (!K.Two2) yield break;
      p.Throws();
      hum.Stop();
      z.Easy();
      z.P.lx = z.P.ly = 0;
      z.dir = -d;
      z.P.turn = 40;
      z.P.eyes = "happy";
      yield return 0.05f;
      Thing pie = p.Hurl(d);
      float px0 = pie.x, py0 = pie.y, T = Math.Abs(z.X - pie.x) / (430 * s);
      t0 = Now;
      while (Now - t0 < T) {
        float k = (float)((Now - t0) / T);
        V face = z.OnBody(4, -5);
        pie.x = Lerp(px0, face.x, k);
        pie.y = Lerp(py0, face.y, k) - 4 * u * Sin2(k * 3.14);
        if (k > 0.6f) z.P.eyes = "big";
        if (!K.Two2) yield break;
        yield return null;
      }
      pie.End();
      p.stuff.Remove(pie);
      Thing cr = z.Creamed();
      z.P.lean = -14;
      z.P.eyes = null;
      z.VX = d * 90 * s;
      p.Easy();
      p.P.eyes = "happy";
      yield return 0.35f;
      z.VX = 0;
      z.P.lean = 0;
      yield return K.Duet(z, z.Drips(cr, 0.65f, 2.2f), p.Giggle(1.8f));
      if (!K.Two2) yield break;
      p.P.eyes = null;
      yield return 0.4f;
      // hm. Hm!
      z.dir = -d;
      z.P.turn = 34;
      yield return K.Of(z, z.Lick(cr, 1.6f));
      if (!K.Two2) yield break;
      z.P.eyes = "closed";
      yield return K.Of(z, z.Gulp());
      if (!K.Two2) yield break;
      z.P.eyes = "star";
      z.q.v += 8;
      p.P.eyes = "big";
      yield return 0.8f;
      z.SayX("pie.again");
      yield return 2.2f;
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Go(p.X + d * 23 * u, "trot"));
      if (!K.Two2) yield break;
      z.dir = -d;
      z.P.turn = 44;
      z.P.eyes = "closed";
      z.P.mouth = "yawn";
      z.P.lean = 7;
      yield return 0.7f;
      // very well, one more. It smells good, by the way
      yield return K.Of(p, p.Fetch(1, "pie"));
      if (!K.Two2) yield break;
      p.dir = d;
      Look q1 = p.hold[1];
      p.Aims();
      yield return 0.7f;
      p.P.lean = 0;
      p.P.a1 = 1.3f;
      p.P.f1 = 2.2f;
      p.P.ly = 0.5f;
      p.P.eyes = null;
      for (int i = 0; i < 2; i++) {
        p.P.q = 0.06f;
        yield return 0.2f;
        p.P.q = 0;
        yield return 0.2f;
      }
      if (!K.Two2) yield break;
      p.P.ly = 0;
      p.P.turn = 12;
      p.P.eyes = "star";
      yield return 0.9f;
      if (!K.Two2) yield break;
      for (int i = 0; i < 2; i++) {
        p.P.turn = 20;
        p.P.a1 = 1.6f;
        p.P.f1 = 2.8f;
        p.P.mouth = "o";
        p.P.lean = 6;
        yield return 0.14f;
        q1.a = 0.33f * (i + 1);
        p.Bits(4, "#FFF7E4");
        p.P.lean = 0;
        p.P.puff = true;
        p.P.eyes = "happy";
        yield return K.Of(p, p.Chew(0.9f));
        if (!K.Two2) yield break;
        yield return 0.15f;
      }
      // he is still waiting. With one eye now
      z.P.eyes = "wink";
      yield return 0.6f;
      z.P.mouth = null;
      z.P.lean = 0;
      z.P.eyes = "grumpy";
      z.q.v -= 4;
      yield return 0.5f;
      p.P.turn = 40;
      p.P.eyes = "big";
      hid = p.Hides(q1.a);
      p.P.puff = true;
      yield return 1.0f;
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Gulp());
      p.P.puff = false;
      p.P.eyes = "sad";
      yield return 0.6f;
      if (!K.Two2) yield break;
      p.Shows(hid);
      p.P.a1 = 1.2f;
      p.P.f1 = 3;
      p.P.lean = 5;
      yield return 0.6f;
      if (!K.Two2) yield break;
      // thank you. That is just enough
      yield return p.Hands(z);
      if (!K.Two2) yield break;
      p.Easy();
      z.P.a1 = 1.3f;
      z.P.f1 = 2;
      z.P.eyes = null;
      z.P.ly = 0.5f;
      p.P.eyes = "happy";
      yield return 0.8f;
      if (!K.Two2) yield break;
      z.P.ly = 0;
      z.P.turn = 12;
      z.P.eyes = "sly";
      yield return 0.8f;
      if (!K.Two2) yield break;
      z.P.turn = 46;
      z.P.a1 = 1.7f;
      z.P.f1 = 0.4f;
      z.P.lean = -6;
      yield return 0.25f;
      z.P.a1 = 1.3f;
      z.P.f1 = 3;
      z.P.lean = 13;
      yield return 0.09f;
      if (!K.Two2) yield break;
      z.Empty(1);
      Thing c3 = p.Creamed();
      p.P.eyes = null;
      p.P.lean = -8;
      yield return 0.3f;
      z.Easy();
      p.P.lean = 0;
      yield return K.Duet(p, p.Drips(c3, 0.6f, 1.8f), z.Giggle(1.8f));
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Lick(c3, 1.3f));
      if (!K.Two2) yield break;
      p.P.eyes = "star";
      p.q.v += 6;
      yield return 0.6f;
      p.SayX("pie.good");
      yield return 2.3f;
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.Giggle(1.4f), z.Giggle(1.5f));
      if (!K.Two2) yield break;
      yield return K.Hug2();
    } else {
      // the other one has found something. A flower!
      float zx = Cl(z.X, mon.Min + 15 * u, mon.Max - 15 * u);
      Thing fw = z.Put("flower", zx + d * 9.5f * u, 0);
      fw.q.a = 0.9f;
      fw.grow = 0.02f;
      z.dir = d;
      z.P.turn = 34;
      if (Math.Abs(zx - z.X) > u) {
        yield return K.Of(z, z.Go(zx, "walk"));
        if (!K.Two2) yield break;
      }
      z.dir = d;
      z.P.eyes = "big";
      yield return K.Of(z, z.Swell(fw));
      if (!K.Two2) yield break;
      z.P.eyes = "star";
      yield return 0.5f;
      double sn = Now;
      Action smell = delegate {
        float e1 = (float)(Now - sn) % 2.6f, k = e1 < 1.6f ? Ease(e1 * 3) : 1 - Ease((e1 - 1.6f) * 3);
        z.dir = d;
        z.P.turn = 40;
        z.P.hip = 3 - 1.4f * k;
        z.P.lean = 16 * k;
        z.P.q = e1 < 1.6f ? 0.05f * Sin2(e1 * 13) : 0;
        z.P.eyes = e1 < 1.6f ? "closed" : "happy";
      };
      yield return Along(Wait(0.5), smell);
      if (!K.Two2) yield break;
      yield return Along(K.Of(p, p.Whispers("pie.plan")), smell);
      if (!K.Two2) yield break;
      yield return Along(K.Of(p, p.Fetch(1, "pie")), smell);
      if (!K.Two2) yield break;
      p.dir = d;
      p.P.turn = 40;
      p.P.a1 = 1.3f;
      p.P.f1 = 2;
      p.P.eyes = "star";
      yield return Along(Wait(0.7), smell);
      p.P.eyes = "sly";
      yield return Along(K.Of(p, p.Go(p.X + d * 10 * u, "sneak")), smell);
      if (!K.Two2) yield break;
      p.dir = d;
      // one. Two
      for (int i = 0; i < 2; i++) {
        p.Aims();
        yield return Along(Wait(0.45), smell);
        p.P.a1 = 1.4f;
        p.P.f1 = 2;
        p.P.lean = 3;
        yield return Along(Wait(0.35), smell);
        if (!K.Two2) yield break;
      }
      // three! It slips out of his paw, straight up. He has not noticed
      p.Aims();
      p.P.a1 = 2.5f;
      p.P.eyes = "strain";
      yield return Along(Wait(0.35), smell);
      if (!K.Two2) yield break;
      Thing pie = p.Hurl(d);
      pie.shadow = 0;
      float x0 = pie.x, y0 = pie.y, H = Math.Min(170 * u, y0 - mon.scr.Top - 16 * u);
      double s1 = Now;
      const float UP = 5.2f;
      p.Throws();
      Action flies = delegate {
        smell();
        float k = Cl((float)((Now - s1) / UP), 0, 1), h = 1 - (2 * k - 1) * (2 * k - 1);
        pie.x = Lerp(x0, p.X, Ease(k * 1.4f));
        pie.y = y0 - H * h;
        pie.tilt = d * 80 + d * (720 + 100 * 1) * k;
      };
      yield return Along(Wait(0.5), flies);
      p.P.eyes = "big";
      yield return Along(Wait(0.45), flies);
      if (!K.Two2) yield break;
      p.P.lean = 0;
      p.P.a1 = 1.4f;
      p.P.f1 = 2;
      p.P.ly = 0.5f;
      yield return Along(Wait(0.5), flies);
      p.P.a1 = p.P.f1 = 0;
      p.P.a0 = 1.4f;
      p.P.f0 = 2;
      p.P.turn = -34;
      yield return Along(Wait(0.45), flies);
      p.P.a0 = p.P.f0 = 0;
      p.P.ly = 0;
      if (!K.Two2) yield break;
      p.dir = -d;
      p.P.turn = 40;
      yield return Along(Wait(0.4), flies);
      p.dir = d;
      p.P.turn = 16;
      p.P.eyes = null;
      yield return Along(K.Of(p, p.Scratch(0.75f)), flies);
      if (!K.Two2) yield break;
      yield return Along(K.Of(p, p.Shrug()), flies);
      if (!K.Two2) yield break;
      // why is it getting so dark round here?
      Thing sh = p.Put("shade", p.X, 0);
      sh.dark = true;
      sh.shadow = 1;
      p.P.turn = 10;
      p.P.ly = 0.8f;
      while (Now - s1 < UP) {
        flies();
        float k = (float)((Now - s1) / UP);
        sh.x = p.X;
        sh.shadow = 1 + 13 * Cl((k - 0.8f) / 0.2f, 0, 1);
        if (k > 0.86f) {
          p.P.ly = -1;
          p.P.eyes = "big";
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      sh.End();
      p.stuff.Remove(sh);
      pie.End();
      p.stuff.Remove(pie);
      // that is why
      Thing cr = p.Creamed();
      p.P.ly = 0;
      p.P.eyes = null;
      p.hip.v -= 50;
      Thing tin = p.Air("pie", p.X, p.Head.y, 12);
      tin.q.a = 1;
      tin.shadow = 0;
      tin.dir = 1;
      float wob = 0;
      tin.onTick = delegate(Thing q0) {
        V m = p.OnBody(-0.6f, -9.2f);
        q0.x = m.x;
        q0.y = m.y + U(3.4f);
        q0.tilt = 180 + p.P.lean * p.dir + wob;
      };
      z.Easy();
      z.P.eyes = "big";
      z.q.v += 7;
      yield return 0.35f;
      if (!K.Two2) yield break;
      z.dir = -d;
      z.P.turn = 40;
      Co dr = new Co();
      dr.Start(K.Of(p, p.Drips(cr, 0.7f, 2.4f)));
      t0 = Now;
      while (dr.Step(Now)) {
        wob = 7 * Sin2((Now - t0) * 6) * (float)Math.Exp(-(Now - t0) * 1.3);
        if (Now - t0 > 1.1) z.P.eyes = "half";
        if (!K.Two2) yield break;
        yield return null;
      }
      wob = 0;
      // he knows what helps in such a case
      z.P.eyes = null;
      z.dir = d;
      yield return 0.25f;
      yield return K.Of(z, z.Grab(fw));
      if (!K.Two2) yield break;
      z.P.a1 = 1.3f;
      z.P.f1 = 2;
      yield return 0.35f;
      yield return K.Of(z, z.Go(p.X + d * 19 * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = -d;
      z.P.turn = 44;
      z.P.a1 = 1.2f;
      z.P.f1 = 3;
      p.dir = d;
      p.P.turn = 40;
      yield return 0.5f;
      z.SayX("pie.flower");
      yield return 2.4f;
      if (!K.Two2) yield break;
      z.Empty(1);
      p.Take(1, "flower").a = 0.9f;
      p.P.a1 = 1.4f;
      p.P.f1 = 2;
      z.P.a1 = z.P.f1 = 0;
      z.P.eyes = "happy";
      yield return 0.6f;
      if (!K.Two2) yield break;
      // two eyes, a mouth. Mm!
      yield return K.Of(p, p.Lick(cr, 1.5f));
      if (!K.Two2) yield break;
      p.P.eyes = "star";
      p.q.v += 6;
      yield return 0.7f;
      p.P.eyes = "happy";
      p.P.blush = true;
      yield return K.Of(p, p.Gulp());
      K.At(p, delegate {
        PFx f = K.Fx("heart", (p.X + z.X) / 2, p.Head.y - 2 * u);
        f.vy = -30 * s;
        f.life = 1.4f;
      });
      yield return 1.0f;
      if (!K.Two2) yield break;
      p.P.blush = false;
      yield return K.Of(p, p.Stow(1));
      if (!K.Two2) yield break;
      // and there is still something on his head
      p.P.eyes = null;
      p.P.turn = 12;
      p.P.ly = -0.9f;
      yield return 0.7f;
      p.P.a0 = p.P.a1 = 2.3f;
      yield return 0.1f;
      yield return p.Snatch(tin);
      if (!K.Two2) yield break;
      p.P.ly = 0;
      p.P.a0 = 0;
      Look qt = p.hold[1];
      qt.a = 1;
      p.P.a1 = 1.3f;
      p.P.f1 = 2;
      p.P.ly = 0.4f;
      yield return 0.8f;
      if (!K.Two2) yield break;
      p.P.ly = 0;
      p.P.eyes = "half";
      p.P.turn = 8;
      yield return 0.8f;
      yield return K.Of(p, p.Stow(1));
      if (!K.Two2) yield break;
      p.P.eyes = null;
      p.dir = d;
      p.P.turn = 44;
      yield return K.Duet(z, z.Giggle(1.4f), Then(Wait(0.4), delegate { p.P.eyes = "happy"; }));
      if (!K.Two2) yield break;
      yield return K.Hug2();
    }
    P.eyes = o.P.eyes = null;
    yield return 0.3f;
  }
  // a few steps on, still whistling. far = how many units, to the right if it is more than 0
  IEnumerator Wander1(float far) { yield return Go(Room(X + far * u), "walk"); }
}
