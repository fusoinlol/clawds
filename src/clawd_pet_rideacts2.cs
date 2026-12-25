// Clawd the desktop pet: riding, second half: jetpack, paper plane, carpet, soap bubble, pigeon, space hopper, digging.
// S_ = across the screen, to a window or to the other monitor; Up = over the bottom edge; Dn = back down. Shared
// helpers are in clawd_pet_rideacts.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // lets go of everything in the air: from here he falls the normal way
  void Drop0(float vx, float vy) {
    NoHands();
    footOn = null;
    surf = "air";
    scripted = false;
    VX = vx;
    VY = vy;
    P.lean = 0;
    P.tuck = 0;
    fallFrom = Y;
    airSince = Now;
  }
  void OverMon() {
    if (through) return;
    X -= OverEdge();
    Mon m = K.MonAt(X, Y - 7 * u);
    if (m != mon) SetMon(m);
  }
  // pats the dirt off, front and back
  IEnumerator Brush() {
    P.turn = 30;
    for (int i = 0; i < 4; i++) {
      P.a1 = i % 2 == 0 ? 0.9f : 0.2f;
      P.f1 = 1.5f;
      P.lean = i % 2 == 0 ? 7 : 3;
      K.At(this, delegate {
        PFx f = K.Fx("dust", X + dir * Rnd(4, 9) * u, Y - Rnd(3, 9) * u);
        f.vx = dir * 40 * s;
        f.life = 0.4f;
        f.px = e;
      });
      yield return 0.13f;
    }
    P.a1 = P.f1 = 0;
    P.lean = 0;
  }

  // ================= jetpack =================
  // which way he leans in the air (degrees, clockwise)
  float jl, jw;
  void JetStep(Jet j, float gx, float gy, float dt, float pw) {
    float wx = Cl((gx - X) * 1.15f, -jetTop * s, jetTop * s), wy = Cl((gy - Y) * 1.9f, -300 * s, 200 * s);
    if (j.on ? j.vy < wy - 55 * s : j.vy > wy + 50 * s) {
      j.on = !j.on;
      if (j.on) {
        q.v += 2.2f;
        j.spits++;
      }
    }
    if (pw <= 0) j.on = false;
    j.want = j.on ? 1 : 0.08f;
    jw += dt;
    float goal = Cl((wx - j.vx) / s * 0.17f, -30, 30) + 6 * Sin2(jw * 6.3);
    jl += (goal - jl) * Math.Min(1, dt * 7);
    double a = jl * Math.PI / 180;
    float acc = (j.on ? 1700 : 90) * s * Math.Max(0, pw);
    j.vx += ((float)Math.Sin(a) * acc - j.vx * 0.9f) * dt;
    j.vy += (-(float)Math.Cos(a) * acc + 660 * s - j.vy * 0.7f) * dt;
    X += j.vx * dt;
    Y += j.vy * dt;
    OverMon();
    if (Math.Abs(j.vx) > 45 * s) dir = j.vx > 0 ? 1 : -1;
    P.lean = jl * dir;
    P.turn = 46;
    P.a0 = 1.0f + 0.35f * Sin2(jw * 9);
    P.a1 = 1.0f - 0.35f * Sin2(jw * 9);
    P.tuck = j.on ? 0 : 0.35f;
  }
  IEnumerator JetGo(Jet j, Goal sp, float dy, float stop, double max) {
    double t0 = Now;
    while (Now - t0 < max) {
      sp.Fresh();
      if (Math.Abs(sp.x - X) < stop && Math.Abs(sp.y - dy - Y) < stop * 1.6f) break;
      JetStep(j, sp.x, sp.y - dy, K.dtNow, 1);
      yield return null;
    }
  }
  IEnumerator JetOn(Jet j) {
    P.turn = 40;
    P.a0 = P.a1 = 0.9f;
    q.v -= 5;
    yield return 0.2f;
    P.a1 = 0.5f;
    P.f1 = 2;
    j.shake = 1;
    yield return 0.35f;
    j.shake = 0;
    P.f1 = 0;
    for (int i = 0; i < 2; i++) {
      j.want = 0.5f;
      q.v += 3;
      yield return 0.09f;
      j.want = 0;
      P.eyes = i == 0 ? "big" : "happy";
      yield return 0.26f;
    }
  }
  // down onto the spot: runs out the last bit
  IEnumerator JetLand(Jet j, Goal sp) {
    double t0 = Now;
    while (Now - t0 < 6) {
      sp.Fresh();
      JetStep(j, sp.x, Y > sp.y - 30 * u && Math.Abs(X - sp.x) < 13 * u ? sp.y + 6 * u : sp.y - 16 * u, K.dtNow, 1);
      P.ly = 1;
      if (Y >= sp.y - 0.4f * u) break;
      yield return null;
    }
    sp.Fresh();
    float v = j.vx;
    P.lean = 0;
    P.a0 = P.a1 = 0;
    P.ly = 0;
    if (sp.Win) X = Cl(X, sp.x - 12 * u, sp.x + 12 * u);
    if (!Down1(sp.h, 6)) {
      Drop0(0, 0);
      yield return Falling(null);
      yield break;
    }
    j.want = 0;
    j.on = false;
    K.Dust(X, Y, 8, s);
    P.lean = -12;
    P.a0 = P.a1 = 1.6f;
    for (int i = 0; i < 3; i++) {
      P.bx = i % 2 == 0 ? 0.8f : -0.4f;
      yield return 0.09f;
    }
    P.bx = 0;
    P.lean = 0;
    P.a0 = P.a1 = 0;
    q.v -= 3;
  }
  // it goes back into his pocket with a puff
  void Vector0(Vehicle r) {
    r.Puffs(7, 7);
    r.End();
  }

  // ================= paper plane =================
  // stamps from one end to the other, folding: one, two, plane
  IEnumerator DartFold(Dart d, bool quick, float slow = 1) {
    for (int i = 0; i < 3; i++) {
      P.turn = 44;
      P.hip = 1.6f;
      P.lean = 12;
      P.a1 = 0.2f;
      P.f1 = 3;
      P.a0 = 0.2f;
      P.f0 = 2;
      P.ly = 1;
      yield return quick ? 0.06f : 0.17f * slow;
      P.hip = 3;
      P.lean = -3;
      P.a0 = P.a1 = 1.5f;
      q.v += 4;
      d.fold = i + 1;
      d.Puffs(3, 6);
      K.At(this, delegate { K.Spark(d.x, d.y - 5 * u, 2); });
      yield return quick ? 0.06f : 0.16f * slow;
      P.a0 = P.a1 = P.f0 = P.f1 = 0;
      P.lean = 0;
      P.ly = 0;
      if (!quick) yield return 0.08f * slow;
    }
  }
  void OnDart(Dart d, float lean) {
    d.Seat(this, Dart.SX, Dart.SY, lean);
    TurnTo(d.tilt);
    OverMon();
    d.mon = mon;
    dir = d.dir;
    P.turn = 44;
    P.tuck = 0.5f;
  }
  // runs behind it, jumps on
  IEnumerator DartPush(Dart d) {
    dir = d.dir;
    X = d.x - dir * 21 * u;
    P.a0 = P.a1 = 0.7f;
    P.f0 = P.f1 = 3;
    P.lean = 16;
    yield return 0.18f;
    float v = 40 * s, x0 = d.x;
    scripted = false;
    while (Math.Abs(d.x - x0) < 17 * u) {
      v += 700 * s * K.dtNow;
      d.x += dir * v * K.dtNow;
      X = d.x - dir * 21 * u;
      VX = dir * v;
      SetGait("run");
      goalX = X + dir * 60 * u;
      yield return null;
      if (!OnSurf) yield break;
    }
    goalX = float.NaN;
    P.lean = 0;
    P.a0 = P.a1 = 1.2f;
    P.f0 = P.f1 = 0;
    K.Dust(X, Y, 5, s);
    Lift();
    d.v = v;
    double t0 = Now;
    float X1 = X, Y1 = Y;
    while (Now - t0 < 0.26) {
      float k = (float)((Now - t0) / 0.26);
      d.x += dir * v * K.dtNow;
      V c = d.At(Dart.SX, Dart.SY);
      X = Lerp(X1 + dir * v * (float)(Now - t0), c.x, k);
      Y = Lerp(Y1, c.y, k) - 9 * u * Sin2(k * 3.14159);
      yield return null;
    }
    q.v -= 5;
    P.a0 = P.a1 = 0.5f;
    P.f0 = P.f1 = 1.4f;
  }

  // ================= carpet =================
  void OnCarpet(Carpet c, float at) {
    float t = at / (Carpet.L / 2);
    c.Seat(this, at, c.Yat(t) - 0.5f, 0);
    OverMon();
    c.mon = mon;
    P.tuck = 1;
    P.lean = c.tilt * dir * 0.6f;
  }
  IEnumerator CarpetOut(Carpet c, bool quick) {
    c.wave = 0.2f;
    double t0 = Now;
    float T = quick ? 0.35f : 0.8f;
    while (Now - t0 < T) {
      float k = (float)((Now - t0) / T);
      c.rolled = 1 - Ease(k);
      c.y = c.landY;
      yield return null;
    }
    c.rolled = 0;
  }
  IEnumerator CarpetRise(Carpet c, float up, float T) {
    float y0 = c.y;
    double t0 = Now;
    while (Now - t0 < T) {
      float k = Ease((float)((Now - t0) / T));
      c.y = y0 - up * k;
      c.wave = Lerp(0.2f, 1.2f, k);
      c.nod = 0.5f * Sin2(k * 6);
      OnCarpet(c, 0);
      yield return null;
    }
  }
  IEnumerator CarpetGo(Carpet c, Goal sp, float dy, float top, float stop, double max) {
    double t0 = Now, nx = Now + 1;
    int look = 1;
    while (Now - t0 < max) {
      sp.Fresh();
      if (Math.Abs(sp.x - c.x) < stop && Math.Abs(sp.y - dy - c.y) < stop) break;
      c.Fly(sp.x, sp.y - dy, K.dtNow, top * s);
      OnCarpet(c, 0);
      if (Now > nx) {
        nx = Now + Rnd(0.9, 1.7);
        look = rnd.Next(4);
      }
      dir = c.dir;
      P.turn = look == 0 ? 10 : 40;
      P.eyes = look == 0 ? "happy" : look == 1 ? "closed" : null;
      P.a1 = look == 0 ? 1.9f + 0.5f * Sin2(Now * 13) : 0;
      P.a0 = 0;
      P.ly = look == 2 ? 1 : 0;
      P.lx = look == 3 ? 1 : 0;
      yield return null;
    }
    P.eyes = null;
    P.a1 = 0;
    P.ly = P.lx = 0;
  }
  IEnumerator CarpetLand(Carpet c, Goal sp) {
    double t0 = Now;
    while (Now - t0 < 5) {
      sp.Fresh();
      c.landY = sp.y;
      c.Fly(sp.x, c.y + Cl((sp.y - c.y) * 2, 40 * s, 170 * s) * 0.7f, K.dtNow, 110 * s);
      c.tilt *= 0.9f;
      OnCarpet(c, 0);
      if (c.y >= sp.y - 0.3f * u) break;
      yield return null;
    }
    sp.Fresh();
    c.y = sp.y;
    c.landY = sp.y;
    c.tilt = 0;
    c.vx = c.vy = 0;
    q.v -= 3;
    t0 = Now;
    while (Now - t0 < 0.4) {
      c.wave = Math.Max(0.12f, c.wave - 3 * K.dtNow);
      OnCarpet(c, 0);
      yield return null;
    }
  }

  // ================= soap bubble =================
  // how far he is from the middle of it
  float soapX;
  void InSoap(Soap b, float k) {
    V m = b.Mid;
    X = m.x + soapX;
    Y = m.y + 7.5f * u + (1 + 0.6f * Sin2(Now * 1.7)) * u * k;
    P.lean = b.tilt * dir;
    OverMon();
    b.mon = mon;
  }
  // did the mouse touch it?
  bool Poked(Soap b) {
    V m = b.Mid;
    float dx = K.cur.X - m.x, dy = K.cur.Y - m.y;
    return K.W.IdleSec() < 1.5 && dx * dx + dy * dy < (b.r * b.k + 5 * s) * (b.r * b.k + 5 * s);
  }
  IEnumerator SoapPop(Soap b, bool high) {
    b.Pop();
    P.eyes = "big";
    P.lean = 0;
    P.on1 = false;
    Lift();
    double t0 = Now;
    while (high && Now - t0 < 0.4) {
      P.a0 = P.a1 = 0.5f;
      P.ly = Now - t0 > 0.2 ? 1 : 0;
      yield return null;
    }
    P.ly = 0;
    Drop0(0, 0);
    yield return Falling(null);
  }
  // drifts, wobbles; he drifts inside it, turns, presses his face against it
  IEnumerator SoapFly(Soap b, Goal sp, float cy, float top, double max) {
    double t0 = Now, nx = Now + 0.8;
    int look = 0;
    float ph = Rnd(0, 6);
    while (Now - t0 < max) {
      float dt = K.dtNow;
      sp.Fresh();
      float wx = Cl((sp.x - b.x) * 0.8f, -top * s, top * s), gy = cy + 5 * u * Sin2(Now * 1.3 + ph);
      b.vx += (wx - b.vx) * Math.Min(1, dt * 1.3f);
      b.vy += (Cl((gy - b.y) * 1.1f, -95 * s, 80 * s) - b.vy) * Math.Min(1, dt * 1.6f);
      b.x += b.vx * dt;
      b.y += b.vy * dt;
      b.spin += b.vx / s * dt * 0.01f;
      if (Now > nx) {
        nx = Now + Rnd(0.9, 1.6);
        look = rnd.Next(4);
        b.wobV += Rnd(-1.2, 1.2);
      }
      InSoap(b, 1);
      P.turn = look == 0 ? 0 : look == 1 ? 44 : 20;
      P.lx = look == 2 ? -1 : look == 3 ? 1 : 0;
      P.ly = look == 2 ? 1 : 0;
      P.eyes = look == 0 ? "happy" : null;
      P.a0 = 0.7f + 0.4f * Sin2(Now * 2.1);
      P.a1 = 0.7f + 0.4f * Sin2(Now * 2.4 + 1);
      if (Math.Abs(b.vx) > 20 * s) dir = b.vx > 0 ? 1 : -1;
      if (Math.Abs(sp.x - b.x) < 10 * u && Math.Abs(b.vx) < 40 * s || Poked(b)) break;
      yield return null;
    }
    P.eyes = null;
    P.lx = P.ly = 0;
    P.a0 = P.a1 = 0;
  }
  // runs into the skin of the bubble with his whole body. It stretches, and throws him back
  IEnumerator SoapPush(Soap b, int d, float T, float far) {
    dir = d;
    P.turn = 44;
    P.eyes = "strain";
    double t1 = Now;
    float room = 18 * b.k - 8.2f * u;
    while (Now - t1 < T) {
      float k = (float)((Now - t1) / T), go = k < 0.62f ? Ease(k / 0.62f) : Math.Max(0, 1 - (k - 0.62f) / 0.2f);
      soapX = d * (room + far * b.k) * go;
      b.pokeA = d > 0 ? 0 : 3.14159f;
      b.poke = Math.Max(0, Math.Abs(soapX) - room) / b.k;
      P.lean = 9 * go;
      P.a1 = 0.4f;
      P.f1 = 3 * go;
      if (flail < 0.4f) flail = 0.4f;
      InSoap(b, 1);
      P.lean = 9 * go;
      yield return null;
    }
    soapX = 0;
    b.poke = 0;
    b.wobV += 5;
    q.v += 4;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    P.eyes = "big";
  }
  // turns to the mouse with a look
  IEnumerator LookCursorAt(string face) {
    dir = K.cur.X >= X ? 1 : -1;
    P.turn = 30;
    P.eyes = face;
    P.lx = 1;
    P.ly = Cl((K.cur.Y - Y) / (60 * u), -1, 1);
    yield return 1.0f;
    P.lx = P.ly = 0;
    P.eyes = null;
  }

  // ================= pigeon =================
  void OnPigeon(Pigeon g, float lean) {
    g.Seat(this, Pigeon.SX, Pigeon.SY + 1.5f * Sin2(g.ph) * g.open, lean);
    OverMon();
    g.mon = mon;
    P.tuck = 0.8f;
    dir = g.dir;
    P.turn = 44;
  }
  // it comes flying in from the top of the screen and lands next to him
  IEnumerator PigeonIn(Pigeon g, Goal at, int from) {
    g.x = at.x - from * 260 * s;
    g.y = Math.Max(mon.scr.Top - 20 * u, at.y - 230 * s);
    g.dir = from;
    g.fly = true;
    g.open = 1;
    g.vx = from * 200 * s;
    double t0 = Now;
    while (Now - t0 < 5) {
      at.Fresh();
      float up = at.y - g.y;
      g.landY = Math.Abs(g.x - at.x) < 20 * u ? at.y : float.NaN;
      g.Fly(at.x, Math.Abs(g.x - at.x) < 14 * u ? at.y + 3 * u : at.y - 16 * u, K.dtNow, 260 * s);
      LookTo(g.x, g.y);
      if (up < 0.6f * u) break;
      yield return null;
    }
    g.y = at.y;
    g.landY = at.y;
    g.fly = false;
    g.tilt = 0;
    g.vx = g.vy = 0;
    K.Dust(g.x, at.y, 4, s);
  }
  void LookTo(float x, float y) {
    P.lx = Cl((x - X) / (30 * u), -1, 1) * (P.turn > 20 ? dir : 1);
    P.ly = Cl((y - (Y - 10 * u)) / (30 * u), -1, 1);
  }
  IEnumerator PigeonStep(Pigeon g, float to) {
    g.dir = to >= g.x ? 1 : -1;
    while (Math.Abs(to - g.x) > 2) {
      float d = Cl(to - g.x, -46 * s * K.dtNow, 46 * s * K.dtNow);
      g.x += d;
      g.walk += K.dtNow * 11;
      g.bob = 1.8f * Sin2(g.walk * 2);
      yield return null;
    }
    g.bob = 0;
    g.walk = 0;
  }
  IEnumerator PigeonPeck(Pigeon g, int n) {
    for (int i = 0; i < n; i++) {
      double t0 = Now;
      while (Now - t0 < 0.24) {
        g.peck = Sin2((Now - t0) / 0.24 * 3.14159);
        yield return null;
      }
      g.peck = 0;
      yield return Rnd(0.08, 0.2);
    }
  }
  IEnumerator PigeonGo(Pigeon g, Goal sp, float cy, float top, float stop, double max) {
    double t0 = Now;
    while (Now - t0 < max) {
      sp.Fresh();
      if (Math.Abs(sp.x - g.x) < stop) break;
      g.Fly(sp.x, cy, K.dtNow, top * s);
      OnPigeon(g, 0);
      P.a0 = P.a1 = 0.5f;
      P.f0 = P.f1 = 2.2f;
      P.eyes = g.vy < -120 * s ? "strain" : null;
      P.ly = Sin2(Now * 1.1) > 0.4f ? 1 : 0;
      yield return null;
    }
    P.eyes = null;
    P.ly = 0;
  }
  IEnumerator PigeonDown(Pigeon g, Goal sp) {
    double t0 = Now;
    while (Now - t0 < 6) {
      sp.Fresh();
      g.landY = Math.Abs(g.x - sp.x) < 24 * u ? sp.y : float.NaN;
      g.Fly(sp.x, Math.Abs(g.x - sp.x) < 12 * u ? sp.y + 3 * u : sp.y - 20 * u, K.dtNow, 220 * s);
      OnPigeon(g, 0);
      P.a0 = P.a1 = 0.5f;
      P.f0 = P.f1 = 2.2f;
      if (sp.y - g.y < 0.7f * u) break;
      yield return null;
    }
    g.y = sp.y;
    g.landY = sp.y;
    g.fly = false;
    g.tilt = 0;
    g.vx = g.vy = 0;
    q.v -= 4;
    K.Dust(g.x, sp.y, 5, s);
    t0 = Now;
    while (Now - t0 < 0.3) {
      OnPigeon(g, 0);
      yield return null;
    }
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
  }

  // ================= space hopper =================
  void OnHopper(Hopper h, float lean) {
    h.Seat(this, 0, h.Top + 2.5f, lean);
    OverMon();
    h.mon = mon;
    P.tuck = 0.9f;
    P.turn = 40;
    V a = h.At(8.4f, h.Top - 5);
    P.on1 = P.on0 = true;
    P.w1 = PF(a.x, a.y);
    V z = h.At(3.4f, h.Top - 4);
    P.w0 = PF(z.x, z.y);
  }
  // one bounce to x1 on height y1: squash, stretch, over, squash
  IEnumerator Bounce(Hopper h, Func<V> to, float apex) {
    h.sqV -= 11;
    q.v -= 4;
    double t0 = Now;
    while (Now - t0 < 0.09) {
      OnHopper(h, 0);
      yield return null;
    }
    h.sqV += 13;
    float x0 = h.x, y0 = h.y, g = 1500 * s;
    V p = to();
    float top = Math.Min(y0, p.y) - apex;
    float a = (float)Math.Sqrt(2 * (y0 - top) / g), b = (float)Math.Sqrt(2 * Math.Max(1, p.y - top) / g), T = a + b;
    K.Dust(h.x, h.y, 3, s);
    h.dir = dir = p.x >= x0 ? 1 : -1;
    t0 = Now;
    while (true) {
      float k = (float)(Now - t0);
      p = to();
      if (k >= T) break;
      h.x = Lerp(x0, p.x, k / T);
      h.y = k < a ? top + g / 2 * (a - k) * (a - k) : top + (p.y - top) * ((k - a) / b) * ((k - a) / b);
      h.tilt = h.dir * (k < a ? -7 : 6);
      h.landY = p.y;
      OnHopper(h, 0);
      P.ly = k < a ? -0.6f : 0.8f;
      P.eyes = k < a ? "happy" : null;
      P.a0 = P.a1 = 1;
      yield return null;
    }
    h.x = p.x;
    h.y = p.y;
    h.tilt = 0;
    h.roll += 0.6f;
    OnHopper(h, 0);
  }
  // pffff. on = he still sits on it and goes down with it, else he has pulled out the plug
  IEnumerator HopperOut(Hopper h, bool on) {
    double t0 = Now, n = 0;
    float T = on ? 1.9f : 1.25f;
    h.landY = Y;
    P.eyes = "big";
    while (Now - t0 < T) {
      float k = (float)((Now - t0) / T);
      h.flat = k < 0.12f ? 0 : Ease((k - 0.12f) / 0.88f);
      if (Now > n) {
        n = Now + 0.05;
        h.sqV += Rnd(-1.6, 1.6);
        float blow = 1 - k * 0.6f;
        K.At(this, delegate {
          PFx f = K.Fx("dust", h.x - h.dir * 10 * u, h.y - Rnd(2, 5) * u);
          f.vx = -h.dir * Rnd(120, 230) * blow * s;
          f.vy = Rnd(-34, 12) * s;
          f.drag = 3.4f;
          f.life = Rnd(0.3, 0.5);
        });
      }
      if (on) {
        OnHopper(h, 0);
        P.eyes = k < 0.3f ? "big" : k < 0.75f ? "half" : "closed";
        P.ly = k < 0.3f ? 1 : 0;
        P.turn = k < 0.5f ? 40 : 8;
      } else {
        P.lean = -5;
        P.eyes = k < 0.7f ? "closed" : null;
        P.bx = 0.25f * Sin2(k * 60) * blow0(k);
      }
      yield return null;
    }
    h.flat = 1;
    P.bx = 0;
    P.lean = 0;
    P.ly = 0;
  }
  static float blow0(float k) { return 1 - k; }
  // folds it up and puts it away
  IEnumerator HopperIn(Hopper h) {
    if (!OnSurf || h.gone) yield break;
    dir = h.x >= X ? 1 : -1;
    P.turn = 44;
    P.eyes = null;
    yield return Bend(0.22f);
    if (!OnSurf) yield break;
    float x0 = h.x, y0 = h.y;
    double t0 = Now;
    while (Now - t0 < 0.2) {
      float k = (float)((Now - t0) / 0.2);
      V p = Hand(1);
      h.grow = 1 - 0.7f * k;
      h.x = Lerp(x0, p.x, k);
      h.y = Lerp(y0, p.y + 3 * u, k);
      yield return null;
    }
    int lk = h.look;
    h.End();
    Take(1, "rubber").n = lk;
    yield return Unbend();
    P.a1 = 1;
    P.f1 = 1.6f;
    P.ly = 0.3f;
    P.eyes = "happy";
    yield return 0.55f;
    P.ly = 0;
    yield return Stow(1);
    P.eyes = null;
  }

  // ================= digging =================
  const float DEEP = -19;
  // goes down where he stands: the earth flies, he sinks
  IEnumerator DigIn(Mound m, float T) {
    double t0 = Now, n = 0;
    scripted = true;
    VX = 0;
    P.turn = 0;
    while (Now - t0 < T) {
      float k = (float)((Now - t0) / T);
      P.dy = DEEP * k * k;
      m.h = Math.Min(1, k * 1.6f);
      m.move = 0.01f;
      P.a0 = 1.2f + 1.1f * Sin2(Now * 26);
      P.a1 = 1.2f - 1.1f * Sin2(Now * 26);
      P.lean = 5 * Sin2(Now * 13);
      P.eyes = "strain";
      if (Now > n) {
        n = Now + 0.05;
        K.At(this, delegate {
          PFx f = K.Fx("crumb", X + Rnd(-6, 6) * u, Y - 2 * u);
          f.vx = Rnd(-130, 130) * s;
          f.vy = -Rnd(130, 300) * s;
          f.g = 800 * s;
          f.floor = Y;
          f.life = 0.9f;
          f.col = Ink.H(Chance(0.5) ? "#6B4421" : "#A8733D");
        });
      }
      yield return null;
    }
    P.dy = DEEP;
    P.lean = 0;
    P.a0 = P.a1 = 0;
    m.move = 0;
  }
  IEnumerator DigTo(Mound m, float x1, float sp) {
    int d = x1 >= X ? 1 : -1;
    float v = 0;
    while (Math.Abs(x1 - X) > 3) {
      v = Math.Min(sp * s * (1 + 0.35f * Sin2(Now * 9)), v + 500 * s * K.dtNow);
      X += Cl(x1 - X, -v * K.dtNow, v * K.dtNow);
      m.x = X;
      m.move = d;
      m.h = 1 + 0.12f * Sin2(Now * 21);
      P.dy = DEEP;
      yield return null;
    }
    m.move = 0;
    m.h = 1;
  }
  // the eyes come up: is this the place?
  IEnumerator DigPeek(Mound m, float up, float sec) {
    P.dy = -4.6f;
    m.h = 0.42f;
    P.eyes = "big";
    P.turn = 0;
    q.v += 3;
    yield return 0.2f;
    P.lx = -1;
    yield return sec;
    P.lx = 1;
    yield return sec;
    P.lx = 0;
  }
  // keep: the heap stays, he still needs it
  IEnumerator DigOut(Mound m, bool cork, bool keep = false) {
    if (cork) {
      P.eyes = "strain";
      P.dy = -9;
      double t0 = Now;
      P.a0 = P.a1 = 0.6f;
      while (Now - t0 < 1.3) {
        P.lean = 9 * Sin2(Now * 12);
        P.dy = -9 + 1.2f * Sin2(Now * 24);
        m.h = 1 + 0.1f * Sin2(Now * 30);
        yield return null;
      }
      P.lean = 0;
      q.v += 8;
      P.dy = 0;
      scripted = false;
      Hop(34);
      K.At(this, delegate {
        for (int i = 0; i < 16; i++) {
          PFx f = K.Fx("crumb", X + Rnd(-7, 7) * u, Y - 3 * u);
          f.vx = Rnd(-190, 190) * s;
          f.vy = -Rnd(160, 380) * s;
          f.g = 800 * s;
          f.floor = Y;
          f.life = 1;
          f.col = Ink.H(i % 2 == 0 ? "#6B4421" : "#A8733D");
        }
      });
      m.h = 0.6f;
      while (surf == "air") {
        P.eyes = "big";
        yield return null;
      }
    } else {
      P.a0 = P.a1 = 1.8f;
      P.dy = -8;
      yield return 0.18f;
      P.dy = 1.5f;
      q.v += 5;
      m.h = 0.7f;
      yield return 0.16f;
      P.dy = 0;
      P.a0 = P.a1 = 0;
      scripted = false;
    }
    P.eyes = null;
    if (!keep) m.Let();
    yield return 0.15f;
  }
  IEnumerator DnMole(bool hurry) {
    Mound m = null;
    try {
      costume = "hardhat";
      q.v += 4;
      if (!hurry) {
        P.turn = 20;
        P.a1 = 1.9f;
        if (Chance(0.6)) SayV("down.ride");
        for (int i = 0; i < 4; i++) {
          P.a1 = i % 2 == 0 ? 2.3f : 1.5f;
          yield return 0.13f;
        }
        P.a1 = 0;
      }
      m = new Mound(this);
      m.h = 0;
      m.x = X;
      m.y = Y;
      yield return DigIn(m, hurry ? 0.7f : 1.2f);
      m.h = 1;
      float dx = Math.Abs(DX - X);
      yield return DigTo(m, DX, Math.Max(190, dx / s / (hurry ? 1.0f : 2.4f)));
      Lands(Now + 0.5, "mole");
      m.Let();
      m = null;
      yield return 0.4f;
      surf = "wall";
      scripted = true;
      Y = K.bezelY + 40 * u;
      P.dy = 0;
    } finally {
      costume = null;
      if (m != null) m.Let();
      P.eyes = null;
    }
  }
}
