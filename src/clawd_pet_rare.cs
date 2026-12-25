// Clawd the desktop pet: rare visitors.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  bool NewFind(string id) { return !K.LifeOn || !Li.Has(id); }
  // sits on the floor for a while and looks up at the sky, or after somebody who has left (tx = where that is, NaN = the sky)
  IEnumerator LookAfter(double sec, string line, float tx) {
    yield return SitDown(false);
    double t0 = Now;
    bool said = false;
    float w = Rnd(0, 6);
    while (Now - t0 < sec && OnSurf) {
      float e = (float)(Now - t0);
      if (float.IsNaN(tx)) {
        P.ly = -0.9f;
        P.lx = 0.6f * Sin2(e * 0.7 + w);
        P.lean = 1.5f * Sin2(e * 0.9);
      } else {
        dir = tx > X ? 1 : -1;
        P.turn = 40;
        P.lx = dir * 0.8f;
        P.ly = -0.1f;
      }
      if (!said && e > sec * 0.3) {
        said = true;
        if (line != null) SayV(line, 2);
      }
      yield return null;
    }
    P.lx = P.ly = P.lean = 0;
  }

  // ---------- a UFO: something goes past, comes back, has a good look at him from all sides and puts him down again ----------
  public IEnumerator Ufo() {
    if (!OnSurf) yield break;
    if (surf == "win") {
      yield return GetDown();
      if (surf != "ground") yield break;
    }
    act.prio = 2;
    yield return StandUp();
    float lo = mon.scr.Left + 26 * u, hi = mon.scr.Right - 26 * u, top = mon.scr.Top - 18 * u, hy =
        mon.ground - 150 * s, sky = Math.Max(mon.scr.Top + 36 * u, mon.ground - 640 * s);
    int d = X < (lo + hi) / 2 ? 1 : -1;
    Toy f = K.AddToy("ufo", Cl(X - d * 800 * s, lo, hi), top);
    f.life = 120;
    double t0 = Now;
    bool said = false;
    float xa = f.x, xb = Cl(X + d * 760 * s, lo, hi);
    try {
      while (Now - t0 < 3.8) {
        float k = (float)Math.Min(1, (Now - t0) / 3.6);
        f.x = Lerp(xa, xb, k);
        f.y = Lerp(top, sky, Sin2(k * Math.PI));
        f.rot = d * 14 * (float)Math.Cos(k * Math.PI);
        if (k > 0.2f) LookAt(f.x, f.y, true);
        if (!said && k > 0.45f) {
          said = true;
          P.eyes = "big";
          SayV("ufo.what");
        }
        yield return null;
      }
      // nothing there. or was there?
      P.lx = P.ly = 0;
      P.eyes = null;
      yield return Rnd(0.9, 1.6);
      yield return LookRound();
      yield return Rnd(0.8, 1.8);
      xa = Cl(X + d * 260 * s, lo, hi);
      xb = Cl(X, lo, hi);
      t0 = Now;
      said = false;
      while (Now - t0 < 3.5) {
        float k = Ease((float)(Now - t0) / 3.2f);
        f.x = Lerp(xa, xb, k);
        f.y = Lerp(top, hy, k) + 5 * s * Sin2(Now * 4) * k;
        f.rot = -d * 10 * (1 - k);
        P.turn = 8;
        P.ly = -1;
        P.lx = Cl((f.x - X) / (200 * s), -1, 1);
        if (!said && k > 0.55f) {
          said = true;
          P.eyes = "big";
          P.lean = -5;
          SayV("ufo.here");
        }
        yield return null;
      }
      P.lean = 0;
      P.a0 = P.a1 = 0.6f;
      t0 = Now;
      while (Now - t0 < 0.7) {
        f.a = (mon.ground - f.y) * Ease((float)(Now - t0) / 0.6f);
        f.y = hy + 4 * s * Sin2(Now * 4);
        yield return null;
      }
      // up he goes: it turns him round once, very politely, and tilts its head
      K.Bang(this);
      SayV("ufo.up", 1);
      surf = "wall";
      winH = IntPtr.Zero;
      scripted = true;
      float y0 = Y, x0 = X, spin = 0;
      bool fun = false;
      tumble = true;
      t0 = Now;
      while (Now - t0 < 9) {
        float e = (float)(Now - t0), k = Ease(e / 3f), c = Ease((e - 6.6f) / 2.2f);
        spin = 360 * Ease((e - 3.2f) / 2.8f);
        f.x = xb + 3 * u * Sin2(e * 1.1);
        f.y = hy + 4 * s * Sin2(Now * 4);
        f.rot = e > 3 && e < 6.6f ? 12 * Sin2((e - 3) * 1.9) : 0;
        f.a = mon.ground - f.y;
        Y = Lerp(y0, f.y + 20 * u, k * (1 - 0.7f * c)) + 2 * u * Sin2(e * 3) * k;
        X = Lerp(x0, f.x, k) + 4 * u * Sin2(e * 1.7) * k * (1 - c);
        av = 0;
        rot.x = 26 * Sin2(e * 1.9) * k * (1 - c) + spin;
        flail = e < 3 ? 0.7f : 0.25f;
        P.a0 = 1.3f + (e < 3 ? 1 : 0.35f) * Sin2(e * 6);
        P.a1 = 1.3f - (e < 3 ? 1 : 0.35f) * Sin2(e * 6);
        P.eyes = e > 3.6f ? "star" : "big";
        if (!fun && e > 3.9f) {
          fun = true;
          SayV("ufo.fun");
        }
        if (Chance(0.06)) K.Spark(X + Rnd(-30, 30) * s, Y - Rnd(0, 60) * s, 1, Color.FromArgb(200, 255, 210));
        yield return null;
      }
      f.a = 0;
      rot.x = Wrap(rot.x);
      tumble = false;
      surf = "air";
      scripted = false;
      VX = VY = 0;
      fallFrom = Y;
      airSince = Now;
      P.eyes = "big";
      flail = 1;
      while (surf == "air") yield return null;
      // everything still turns; it wiggles goodbye and is off
      P.a0 = P.a1 = 0;
      yield return 0.15f;
      P.eyes = "swirl";
      P.dizzy = true;
      t0 = Now;
      xa = f.x;
      float ya = f.y;
      xb = Cl(xa + d * 900 * s, lo, hi);
      while (Now - t0 < 3.8) {
        float e = (float)(Now - t0);
        if (e < 1.6f) {
          f.rot = 12 * Sin2(e * 11);
          f.y = ya + 3 * s * Sin2(e * 8);
        } else {
          float k = Math.Min(1, (e - 1.6f) / 1.6f);
          f.x = Lerp(xa, xb, k * k);
          f.y = Lerp(ya, top - 12 * u, k * k * k);
          f.rot = d * 24 * k;
        }
        P.lean = 8 * Sin2(e * 4) * Math.Max(0, 1 - e / 3.4f);
        if (e > 2.3f && P.dizzy) {
          P.dizzy = false;
          P.eyes = "big";
        }
        if (!P.dizzy) LookAt(f.x, f.y, false);
        yield return null;
      }
    } finally {
      f.life = 0;
      P.dizzy = false;
    }
    P.lean = 0;
    P.eyes = null;
    P.ly = -0.9f;
    P.lx = d * 0.4f;
    yield return Wave(1.5);
    yield return 0.5f;
    yield return Shake();
    yield return LookAfter(Rnd(9, 14), "ufo.after", float.NaN);
    if (!OnSurf) yield break;
    if (NewFind("ufo")) {
      yield return StandUp();
      P.turn = 30;
      P.ly = 0.8f;
      SayV("ufo.left");
      yield return 1.6f;
      P.ly = 0;
      yield return Show(Treasure.Get("ufo"), false);
    }
    if (K.LifeOn) {
      Li.Bump("ufos", 1);
      Li.Note("ufo", "Got picked up by a UFO.", 1, who);
    }
  }

  // ---------- a mother duck and four small ones march past; he joins the end of the line ----------
  public IEnumerator Ducks() {
    if (surf != "ground") yield break;
    yield return StandUp();
    int d = X < (mon.work.Left + mon.work.Right) / 2f ? 1 : -1;
    float x0 = d > 0 ? mon.work.Left - 60 * u : mon.work.Right + 60 * u, x1 = d > 0 ? mon.work.Right + 60 * u
        : mon.work.Left - 60 * u;
    Toy t = K.AddToy("ducks", x0, mon.ground);
    t.dir = d;
    t.life = 150;
    t.vx = d * 56 * s;
    bool saw = false, join = false, sang = false;
    double joined = 0;
    K.duckSay = Now;
    try {
      dir = -d;
      P.turn = 34;
      P.lx = -d * 0.8f;
      P.lean = 3;
      SayV("duck.hear");
      double t0 = Now, quack = Now + 1;
      float end = d > 0 ? SurfMax() : SurfMin();
      while (Now - t0 < 110 && (x1 - t.x) * d > 0 && surf == "ground") {
        t.x += t.vx * K.dtNow;
        float lead = t.x + d * 30 * u, tail = t.x - d * 40 * u;
        if (!saw && (X - lead) * d < 260 * s) {
          saw = true;
          dir = -d;
          P.turn = 40;
          P.lean = 0;
          P.eyes = "star";
          SayV("duck.see");
          goalX = float.NaN;
        }
        if (saw && !join) {
          P.a1 = 1.8f + 0.4f * Sin2(Now * 13);
          P.f1 = 1;
          P.lx = Cl((t.x - X) / (80 * s), -1, 1);
          if ((X - tail) * d < 0) {
            join = true;
            joined = Now;
            P.a1 = P.f1 = 0;
            P.lx = 0;
            Walkish();
            SetGait("walk");
            goalV = 56 * s;
            SayV("duck.wait", 2);
          }
        }
        if (join) {
          float w = Room(tail - d * 6 * u);
          goalV = Math.Abs(w - X) > 40 * s ? 96 * s : 56 * s;
          goalX = w;
          if (Math.Abs(X - end) < 8 * s) break;
          P.eyes = "happy";
          P.lean = 3 * Sin2(Now * 6.2);
          if (!sang && Now - joined > 6) {
            sang = true;
            SayV("duck.march");
          }
        }
        if (Now > quack) {
          quack = Now + Rnd(2, 4);
          K.Quack(t, d);
        }
        yield return null;
      }
      goalX = float.NaN;
      P.lean = 0;
      P.turn = 40;
      P.eyes = "happy";
      if (surf == "ground") {
        t0 = Now;
        SayV("duck.bye");
        while (Now - t0 < 2.6) {
          t.x += t.vx * K.dtNow;
          P.a1 = 1.8f + 0.5f * Sin2(Now * 14);
          yield return null;
        }
        P.a1 = 0;
        t0 = Now;
        while ((x1 - t.x) * d > 0 && Now - t0 < 9) {
          t.x += t.vx * K.dtNow;
          LookAt(t.x, mon.ground, true);
          yield return null;
        }
      }
    } finally {
      t.life = 0;
    }
    P.eyes = null;
    P.lx = P.ly = 0;
    if (surf != "ground") yield break;
    yield return Rnd(1.2, 2.4);
    if (NewFind("duck")) yield return Show(Treasure.Get("duck"), false);
    else yield return LookAfter(Rnd(4, 7), null, x1);
    if (K.LifeOn) Li.Note("ducks", "A family of ducks came through.", 1, who);
  }

  // ---------- a golden snail. He wins the race by so much that he nods off while he waits for it ----------
  public IEnumerator GoldSnail() {
    if (surf != "ground") yield break;
    yield return StandUp();
    int d = X < (SurfMin() + SurfMax()) / 2 ? 1 : -1;
    Toy t = K.AddToy("snail", Room(X + d * 130 * s), mon.ground);
    t.dir = d;
    t.life = 200;
    float v = 5 * s;
    yield return 0.4f;
    dir = d;
    P.turn = 48;
    P.eyes = "big";
    SayV("snail.see");
    yield return 1.6f;
    try {
      yield return CreepTo(t, d);
      if (surf != "ground") yield break;
      P.hip = 1.2f;
      P.lean = 12;
      P.eyes = "star";
      double t0 = Now;
      while (Now - t0 < 3.2) {
        t.x += d * v * K.dtNow;
        yield return null;
      }
      P.hip = 3;
      P.lean = 0;
      P.eyes = null;
      SayV("snail.race");
      yield return 1.8f;
      // on your marks: both at one line, then off he goes, and it does too
      Walkish();
      P.hip = 2;
      P.lean = 7;
      t0 = Now;
      while (Now - t0 < 1.2) {
        P.bx = 0.3f * Sin2(Now * 16);
        yield return null;
      }
      P.bx = 0;
      P.lean = 0;
      SetGait("run");
      goalX = Room(t.x + d * 210 * s);
      t0 = Now;
      while (!float.IsNaN(goalX) && Now - t0 < 8) {
        t.x += d * v * K.dtNow;
        yield return null;
      }
      goalX = float.NaN;
      if (surf != "ground") yield break;
      dir = -d;
      P.turn = 40;
      P.a0 = P.a1 = 2;
      P.eyes = "happy";
      SayV("snail.won", 1);
      t0 = Now;
      while (Now - t0 < 2) {
        t.x += d * v * K.dtNow;
        yield return null;
      }
      P.a0 = P.a1 = 0;
      P.eyes = null;
      yield return SitDown(false);
      P.turn = 36;
      t0 = Now;
      bool said = false;
      while (Now - t0 < 9) {
        t.x += d * v * K.dtNow;
        LookAt(t.x, mon.ground - 3 * u, false);
        if (!said && Now - t0 > 2) {
          said = true;
          SayV("snail.wait", 2);
        }
        if (Now - t0 > 5) P.lean = 3 * Sin2(Now * 1.6);
        yield return null;
      }
      P.lx = P.ly = 0;
      P.eyes = "sleepy";
      P.lid = 0.5f;
      t0 = Now;
      while (Now - t0 < 2.4) {
        t.x += d * v * K.dtNow;
        yield return null;
      }
      P.lid = 0;
      P.eyes = "sleep";
      P.lean = 4;
      double z = Now + 0.6;
      t0 = Now;
      while (Now - t0 < 7) {
        t.x += d * v * K.dtNow;
        P.q = -0.05f + 0.03f * Sin2(Now * 1.5);
        if (Now > z) {
          z = Now + 2.2;
          V h = OnBody(6, -9);
          K.Zed(this, h.x, h.y);
        }
        yield return null;
      }
      P.q = 0;
      P.lean = 0;
      t.life = 0;
      K.Spark(t.x, mon.ground - 4 * u, 9);
      q.v += 4;
      P.eyes = "big";
      K.Bang(this);
      yield return 0.6f;
      yield return StandUp();
      yield return LookRound();
      SayV("snail.gone");
      yield return 1.8f;
    } finally {
      t.life = 0;
      P.lid = 0;
    }
    P.eyes = null;
    if (NewFind("snail")) yield return Show(Treasure.Get("snail"), false);
    if (K.LifeOn) Li.Note("snail", "Beat a golden snail in a race.", 1, who);
  }
  IEnumerator CreepTo(Toy t, int d) {
    Walkish();
    SetGait("sneak");
    P.hip = 1.9f;
    double t0 = Now;
    goalX = Room(t.x - d * 15 * u);
    while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 9) {
      t.x += d * 5 * s * K.dtNow;
      yield return null;
    }
    goalX = float.NaN;
    P.hip = 3;
  }

  // ---------- a mouse pointer that belongs to nobody. He strokes it, and from then on it follows him like a puppy ----------
  public IEnumerator LostArrow() {
    if (surf != "ground") yield break;
    yield return StandUp();
    int d = X < (SurfMin() + SurfMax()) / 2 ? 1 : -1;
    Toy t = K.AddToy("arrow", X + d * 260 * s, mon.ground - 210 * s);
    t.life = 150;
    double t0 = Now;
    float ax = t.x, ay = t.y;
    int step = 0;
    try {
      while (Now - t0 < 5.2) {
        float e = (float)(Now - t0), w = Math.Min(e, 3.4f);
        t.x = ax + 34 * s * Sin2(e * 2.7) - d * 30 * s * w;
        t.y = ay + 22 * s * Sin2(e * 4.1) + 14 * s * w;
        t.rot = 24 * Sin2(e * 3.3);
        if (step < 2 || e > 4.4f) LookAt(t.x, t.y, true);
        if (step == 0 && e > 0.9f) {
          step = 1;
          P.eyes = "big";
          SayV("arrow.you");
        }
        if (step == 1 && e > 3) {
          step = 2;
          LookCursor(false);
          SayV("arrow.no");
        }
        yield return null;
      }
      P.eyes = null;
      dir = d;
      float tx = X + d * 17 * u, ty = Y - 13 * u;
      ax = t.x;
      ay = t.y;
      t0 = Now;
      P.turn = 44;
      P.a1 = 1.1f;
      P.f1 = 3;
      SayV("arrow.lost", 2);
      while (Now - t0 < 3) {
        float k = Ease((float)(Now - t0) / 2.7f);
        t.x = Lerp(ax, tx, k);
        t.y = Lerp(ay, ty, k) + 4 * s * Sin2(Now * 5);
        t.rot = 16 * Sin2(Now * 4) * (1 - k);
        yield return null;
      }
      for (int i = 0; i < 5; i++) {
        P.f1 = 3.6f;
        P.a1 = 1.5f;
        t.rot = -8;
        yield return 0.2f;
        P.f1 = 2.6f;
        P.a1 = 1.1f;
        t.rot = 0;
        yield return 0.24f;
      }
      K.Hearts(this, 1);
      t.stage = 1;
      q.v += 3;
      P.eyes = "happy";
      SayV("arrow.pat");
      yield return 1.8f;
      P.a1 = P.f1 = 0;
      ax = t.x;
      ay = t.y;
      t0 = Now;
      while (Now - t0 < 4) {
        float e = (float)(Now - t0), k = Ease(e / 1);
        t.x = Lerp(ax, X + 24 * u * (float)Math.Cos(e * 2.6 + (d > 0 ? 0 : Math.PI)), k);
        t.y = Lerp(ay, Y - 15 * u + 6 * u * Sin2(e * 5.2), k);
        t.rot = 10 * Sin2(e * 5.2);
        P.lx = Cl((t.x - X) / (50 * s), -1, 1);
        P.ly = -0.5f;
        yield return null;
      }
      // a few steps, a look over his shoulder: it is still there. Again: still there
      P.eyes = null;
      P.lx = P.ly = 0;
      int w0 = SurfMax() - X > X - SurfMin() ? 1 : -1;
      for (int i = 0; i < 2 && surf == "ground"; i++) {
        SetGait("walk");
        Walkish();
        dir = w0;
        goalX = Room(X + w0 * Rnd(110, 170) * s);
        double t1 = Now;
        while (!float.IsNaN(goalX) && surf == "ground" && Now - t1 < 6) {
          Trail(t, w0);
          yield return null;
        }
        goalX = float.NaN;
        t1 = Now;
        dir = -w0;
        P.turn = 40;
        if (i == 0) P.eyes = "big";
        while (Now - t1 < 1.8) {
          Trail(t, w0);
          if (i == 0 && Now - t1 > 0.5 && step == 2) {
            step = 3;
            SayV("arrow.follow");
          }
          yield return null;
        }
        P.eyes = null;
      }
      if (surf != "ground") yield break;
      P.eyes = "happy";
      SayV("arrow.keep");
      double t2 = Now;
      while (Now - t2 < 2.2) {
        Trail(t, w0);
        yield return null;
      }
      if (!NewFind("cursor")) {
        ax = t.x;
        ay = t.y;
        t0 = Now;
        while (Now - t0 < 2.4) {
          float k = (float)((Now - t0) / 2.4);
          t.y = ay - 560 * s * k * k;
          t.x = ax + 60 * s * Sin2(k * 5);
          t.rot = 14 * Sin2(k * 9);
          P.a1 = 1.8f + 0.5f * Sin2(Now * 14);
          P.ly = -1;
          yield return null;
        }
        P.a1 = 0;
        P.ly = 0;
        SayV("arrow.bye");
        yield return 1.8f;
      }
    } finally {
      t.life = 0;
    }
    if (NewFind("cursor")) yield return Show(Treasure.Get("cursor"), false);
    P.eyes = null;
  }
  void Trail(Toy t, int d) {
    float wx = X - d * 21 * u, wy = Y - 9 * u + 2 * u * Sin2(Now * 5), k = Math.Min(1, 3.2f * K.dtNow);
    t.x += (wx - t.x) * k;
    t.y += (wy - t.y) * k;
    t.rot = 8 * Sin2(Now * 6);
  }

  // ---------- a star falls down right next to him. It has to cool first ----------
  public IEnumerator FallStar() {
    if (surf != "ground") yield break;
    yield return StandUp();
    float lo = SurfMin() + 20 * u, hi = SurfMax() - 20 * u;
    int d = X < (lo + hi) / 2 ? 1 : -1;
    float lx = Cl(X + d * Rnd(260, 420) * s, lo, hi), h = Math.Min(620 * s, mon.ground - mon.scr.Top + 20 * u), sx =
        Cl(lx + d * 460 * s, mon.scr.Left + 10 * u, mon.scr.Right - 10 * u);
    P.turn = 10;
    P.ly = -0.9f;
    P.lx = d * 0.3f;
    yield return 0.6f;
    SayV("star.look", 2);
    yield return Rnd(3, 4.5);
    Toy t = K.AddToy("star", sx, mon.ground - h);
    t.life = 20;
    float T = 1.05f;
    t.vx = (lx - sx) / T;
    t.vy = h / T;
    double t0 = Now;
    P.eyes = "big";
    while (Now - t0 < T) {
      float k = (float)((Now - t0) / T);
      t.x = Lerp(sx, lx, k);
      t.y = mon.ground - h * (1 - k * k * 0.4f - k * 0.6f);
      LookAt(t.x, t.y, false);
      yield return null;
    }
    t.life = 0;
    K.Dust(lx, mon.ground, 12, s);
    K.Spark(lx, mon.ground - 6, 14);
    PFx r = K.Fx("ring", lx, mon.ground - 4 * u);
    r.life = 0.8f;
    r.size = 1.6f;
    q.v -= 5;
    Hop(9);
    K.Bang(this);
    Toy g = K.AddToy("glint", lx, mon.ground);
    g.life = 90;
    try {
      while (surf == "air") yield return null;
      yield return 0.5f;
      SayV("star.fell", 1);
      yield return 1.2f;
      yield return Go(lx - d * 9 * u, "run");
      if (surf != "ground" || Math.Abs(lx - X) > 14 * u) yield break;
      dir = d;
      P.turn = 46;
      P.lean = 10;
      P.hip = 1.5f;
      P.a1 = 0.4f;
      P.f1 = 3;
      yield return 0.35f;
      P.f1 = 1;
      P.lean = -4;
      P.eyes = "closed";
      SayV("star.hot", 1);
      t0 = Now;
      while (Now - t0 < 1.4) {
        P.a1 = 1 + 0.5f * Sin2(Now * 24);
        yield return null;
      }
      P.a1 = P.f1 = 0;
      P.eyes = null;
      P.hip = 3;
      P.lean = 0;
      yield return 0.6f;
      // blows on it
      yield return SitDown(false);
      P.turn = 44;
      for (int i = 0; i < 3; i++) {
        P.lean = 9;
        P.mouth = "o";
        P.ly = 0.6f;
        K.Puff(X + d * 8 * u, Y - 2 * u, -d, s);
        yield return 0.9f;
        P.mouth = null;
        P.lean = 2;
        yield return Rnd(0.8, 1.6);
        if (i == 1) SayV("star.cool", 2);
      }
      P.lean = 8;
      P.a1 = 0.4f;
      P.f1 = 3;
      yield return 0.5f;
      P.a1 = 0.7f;
      P.eyes = "happy";
      yield return 0.7f;
      P.lean = 0;
      P.a1 = P.f1 = 0;
      P.ly = 0;
      yield return StandUp();
    } finally {
      g.life = 0;
      P.mouth = null;
    }
    yield return Show(Treasure.Get("star"), false);
    if (K.LifeOn) Li.Note("star", "Caught a falling star.", 1, who);
    if (OnSurf) yield return LookAfter(Rnd(5, 8), "star.after", float.NaN);
  }

  // ---------- the evening of the 24th: he really comes past ----------
  public IEnumerator Santa() {
    if (!OnSurf) yield break;
    int d = X < (mon.work.Left + mon.work.Right) / 2f ? 1 : -1;
    float x0 = d > 0 ? mon.work.Left - 200 * s : mon.work.Right + 200 * s, x1 = d > 0 ? mon.work.Right + 200 * s
        : mon.work.Left - 200 * s, y0 = mon.scr.Top + 200 * s;
    if (surf == "win") yield return StandUp();
    P.turn = 10;
    P.ly = -0.9f;
    SayV("santa.hear", 2);
    yield return 3.5f;
    Toy t = K.AddToy("sleigh", x0, y0);
    t.dir = d;
    t.life = 60;
    Toy g = null;
    double t0 = Now, T = 13;
    P.eyes = "big";
    P.ly = -1;
    bool said = false;
    try {
      while (Now - t0 < T) {
        float k = (float)((Now - t0) / T);
        t.x = Lerp(x0, x1, k);
        t.y = y0 - 60 * s * Sin2(k * Math.PI) + 5 * s * Sin2(Now * 2);
        LookAt(t.x, t.y, true);
        P.ly = -1;
        if (Chance(0.25)) {
          PFx f = K.Fx("spark", t.x - d * Rnd(20, 60) * s, t.y + 14 * s);
          f.vy = 30 * s;
          f.life = 1;
          f.size = 0.6f;
          f.own = PetBrain.PUFF + 9;
        }
        if (!said && k > 0.12f) {
          said = true;
          K.Bang(this);
          SayV("santa.see", 1);
          Hop(24);
        }
        if (said && k > 0.2f && k < 0.7f) {
          P.a1 = 1.9f + 0.6f * Sin2(Now * 14);
          P.a0 = 1.2f;
          P.eyes = "star";
        } else P.a0 = P.a1 = 0;
        if (g == null && (t.x - X) * d > -20 * s) {
          g = K.AddToy("chute", Cl(X + d * 60 * s, mon.Min, mon.Max), t.y + 40 * s);
          g.life = 60;
        }
        yield return null;
      }
    } finally {
      t.life = 0;
    }
    P.a0 = P.a1 = 0;
    if (g == null) yield break;
    SayV("santa.drop");
    double t2 = Now;
    while (g.y < mon.ground - 1 && Now - t2 < 25) {
      LookAt(g.x, g.y, true);
      yield return null;
    }
    if (surf == "win") yield return GetDown();
    if (surf != "ground") {
      g.life = 0;
      yield break;
    }
    yield return Go(g.x - Math.Sign(g.x - X) * 15 * u, "run");
    if (surf != "ground") {
      g.life = 0;
      yield break;
    }
    dir = g.x > X ? 1 : -1;
    P.turn = 46;
    P.lean = 6;
    yield return 1.2f;
    g.shake = 1;
    P.a1 = 0.6f;
    P.f1 = 3;
    yield return 1.1f;
    P.lean = 0;
    P.eyes = "star";
    SayV("santa.guess", 2);
    yield return 2.2f;
    g.shake = 1;
    yield return 0.9f;
    g.life = 0;
    K.Confetti(g.x, Y - 9 * u, 30);
    P.a1 = P.f1 = 0;
    q.v += 5;
    yield return 0.6f;
    string[] x = { "bell", "ginger", "flake", "cane", "bauble", "mitten" };
    Treasure tr = Treasure.Get(x[rnd.Next(6)]);
    foreach (string i in x)
      if (!K.LifeOn || !Li.Has(i)) {
        tr = Treasure.Get(i);
        break;
      }
    yield return Show(tr, false);
    SayV("santa.thanks", 1);
    K.Hearts(this, 3);
    yield return 2.4f;
    yield return LookAfter(Rnd(6, 9), "santa.after", float.NaN);
    if (K.LifeOn) {
      Li.Note("santa", "Santa flew past. He waved.", 1, who);
      Li.Feel(0.4, 0.01);
    }
  }
}
