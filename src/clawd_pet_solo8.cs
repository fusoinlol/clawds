// Clawd the desktop pet: stories he plays alone, third batch, last part: dominoes and a house of cards. Each one is a small film:
// how he gets the idea, the first tries, the big moment (another one each time), what comes of it, and he clears it away himself.
// How they are made: see clawd_pet_solo1.cs. What he says: clawd_pet_words_play3.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= dominoes =================
  // a domino that tips over around its lower edge: a = how far (0 upright .. 90 flat), to = which way
  void Tip(Bit b, float x, float fl, float a, int to) {
    double r = a * Math.PI / 180;
    float h = U(4.5f);
    b.x = x + to * h * (float)Math.Sin(r) - to * U(0.9f) * (1 - (float)Math.Cos(r));
    b.y = fl + h * (1 - (float)Math.Cos(r)) - U(0.9f) * (float)Math.Sin(r);
    b.tilt = to * a;
  }
  // what he has in his front paw stands on the floor in front of him now
  Thing SetDown(float x, int where) {
    string n = Has(1);
    if (n == null) return null;
    Look l = hold[1];
    Thing t = Put(n, x, where);
    t.q.Copy(l);
    t.q.ang = t.q.outw = t.q.yaw = 0;
    t.dir = dir;
    t.py = 0;
    t.Facing(t.dir * t.view);
    Empty(1);
    K.At(this, delegate { K.Dust(x, t.y, 2, s); });
    q.v -= 2;
    return t;
  }
  void Blow(int n) {
    V m = OnBody(8, -5);
    int d0 = dir;
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("dust", m.x, m.y + (i - 1) * u);
        f.vx = d0 * Rnd(30, 75) * s;
        f.drag = 2.5f;
        f.life = 0.45f;
        f.px = e;
      }
    });
  }
  // 0 a very long way to a cookie, 1 too early, and he is the last one, 2 one of them does not want to
  public IEnumerator S_Domino() {
    if (!OnSurf) yield break;
    int way = Way(3);
    const float GAP = 6.4f;
    int n = 11;
    yield return RoomFor(26, (way == 0 ? 56 : 34) + n * GAP);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, lo = SurfMin() + 2, hi = SurfMax() - 2, x0 = X + d * 8 * u;
    double t0;
    n = Math.Max(7, Math.Min(n, (int)(((d > 0 ? hi - x0 : x0 - lo) / u - (way == 0 ? 50 : 30)) / GAP)));
    Pile p = Heap(x0, 0);
    Bit[] b = new Bit[n];
    float[] a = new float[n], va = new float[n];
    bool[] go = new bool[n], rise = new bool[n];
    Func<int, float> at = delegate(int i) { return x0 + d * i * GAP * u; };
    int put = way == 1 ? n - 1 : n, stuck = way == 2 ? n / 2 + 1 : -1;
    bool hold0 = way == 2, rung = false, shot = false;
    float end = at(n - 1), bellX = way == 1 ? at(n - 2) + d * 23 * u : end + d * 8.6f * u;
    Thing bell = null, fk = null, ck = null;
    Action shoot = null;
    p.onTick = delegate(Pile z, float dt) {
      for (int i = 0; i < n; i++) {
        if (b[i] == null) continue;
        bool next = i + 1 < n && b[i + 1] != null;
        float to = next ? 58 : way == 0 ? 77 : 54;
        if (rise[i]) {
          a[i] = Math.Max(0, a[i] - 460 * dt);
          va[i] = 0;
          go[i] = false;
          if (a[i] <= 0) rise[i] = false;
        } else if (go[i] && a[i] < to) {
          float lim = i == stuck && hold0 ? 17 : to;
          va[i] += (120 + 900 * Sin2(a[i] * 0.01745f + 0.06f)) * dt;
          a[i] = Math.Min(lim, a[i] + va[i] * dt);
          if (i == stuck && hold0 && a[i] >= lim) {
            go[i] = false;
            va[i] = 0;
          }
          if (a[i] > 24 && next && !go[i + 1] && a[i + 1] < 1) {
            go[i + 1] = true;
            va[i + 1] = 60;
          }
          if (i == n - 1 && way == 0 && fk != null && a[i] > 48) {
            fk.q.a = -1 + 2 * (a[i] - 48) / 29;
            if (!shot && a[i] > 58) {
              shot = true;
              if (shoot != null) shoot();
            }
          }
          if (i == n - 1 && way == 2 && bell != null && a[i] > 51 && !rung) {
            rung = true;
            bell.q.a = 1;
            Ding(bell.x, fl - U(6), "#FFE27A");
          }
        } else if (i == stuck && hold0 && a[i] > 0 && !go[i]) a[i] = Math.Max(0, a[i] - 40 * dt);
        if (b[i].grow < 1) b[i].grow = Math.Min(1, b[i].grow + dt * 7);
        Tip(b[i], at(i), fl, a[i], d);
      }
      if (bell != null && bell.q.a > 0) bell.q.a = Math.Max(0, bell.q.a - dt * 0.6f);
    };
    // a long, empty floor. He knows what is missing here
    P.turn = 40;
    P.ly = 0.3f;
    P.lx = d;
    yield return 0.8f;
    yield return Gauge(1.2f);
    P.eyes = "star";
    q.v += 5;
    P.turn = 24;
    yield return 0.4f;
    SayX("domino.idea");
    yield return 2.1f;
    P.eyes = null;
    if (!OnSurf) yield break;
    // the end comes first
    if (way == 0) {
      float fx = end + d * 12.4f * u;
      fk = Put("flick", fx, 0);
      fk.dir = d;
      fk.py = 0;
      fk.q.a = -1;
      fk.Facing(d * 90);
      yield return Unpack(fk);
      if (!OnSurf || fk.gone) yield break;
      d = dir;
      yield return Go(fx + d * 15 * u, "walk");
      if (!OnSurf || fk.gone) yield break;
      dir = -d;
      P.turn = 44;
      yield return Fetch(1, "cooky");
      if (!OnSurf || fk.gone) yield break;
      P.eyes = "star";
      P.a1 = 1.3f;
      P.f1 = 2.2f;
      yield return 0.9f;
      P.mouth = "o";
      P.a1 = 1.5f;
      P.f1 = 2.8f;
      yield return 0.35f;
      P.mouth = null;
      P.a1 = 1.2f;
      P.eyes = "strain";
      yield return 0.5f;
      P.eyes = null;
      P.a1 = 0.9f;
      P.f1 = 2.8f;
      P.lean = 7;
      yield return 0.2f;
      ck = SetDown(fx + d * U(7.6f), 0);
      if (ck == null) yield break;
      ck.y = fl - U(2.6f);
      ck.shadow = 0;
      ck.py = 0;
      P.lean = 0;
      P.a1 = P.f1 = 0;
      yield return 0.5f;
    } else {
      yield return Go(bellX - d * 11 * u, "trot");
      if (!OnSurf) yield break;
      dir = d;
      P.turn = 44;
      yield return Fetch(1, "bell");
      if (!OnSurf) yield break;
      P.hip = 2;
      P.lean = 10;
      P.a1 = 0.6f;
      P.f1 = 3;
      yield return 0.25f;
      bell = SetDown(bellX, 0);
      if (bell == null) yield break;
      bell.dir = 1;
      P.hip = 3;
      P.lean = 0;
      yield return 0.3f;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.3f;
        P.f1 = 1.6f;
        yield return 0.2f;
        P.a1 = 0.9f;
        P.f1 = 3;
        P.lean = 4;
        yield return 0.08f;
        bell.q.a = 0.8f;
        Ding(bellX, fl - U(6), "#FFE27A");
        yield return 0.3f;
        P.lean = 0;
      }
      P.a1 = P.f1 = 0;
      P.eyes = "happy";
      yield return 0.6f;
      P.eyes = null;
    }
    if (!OnSurf) yield break;
    // and then one after the other, walking backwards. The first ones very carefully
    yield return Go(x0 + d * 8.5f * u, "trot");
    if (!OnSurf) yield break;
    dir = -d;
    P.turn = 44;
    yield return 0.4f;
    int own = Math.Min(5, put - 3);
    if (own == stuck) own--;
    for (int i = 0; i < put; i++) {
      bool slow = i < 3 || i == put - 1;
      backwards = true;
      dir = -d;
      P.hip = 2.4f;
      P.lean = 9;
      P.a1 = 0.7f;
      P.f1 = 3;
      P.ly = 0.8f;
      yield return slow ? 0.24f : 0.07f;
      Bit z = p.Add("domino", at(i), fl);
      z.yaw = 62;
      z.q.n = i;
      z.grow = 0.3f;
      b[i] = z;
      if (slow) {
        K.At(this, delegate { K.Dust(z.x, fl, 1, s); });
        yield return 0.2f;
      }
      P.hip = 3;
      P.lean = 0;
      P.a1 = 0;
      P.f1 = 0;
      P.ly = 0;
      if (!OnSurf) yield break;
      if (i == own) {
        // this one has plans of its own
        yield return 0.12f;
        P.eyes = "big";
        float v = 14;
        while (a[i] < 21) {
          v += 70 * K.dtNow;
          a[i] += v * K.dtNow;
          P.a1 = a[i] > 9 ? 1.0f : 0;
          P.f1 = a[i] > 9 ? 3 : 0;
          if (!OnSurf) yield break;
          yield return null;
        }
        q.v -= 3;
        yield return 0.35f;
        int i1 = i;
        yield return For(0.5, delegate(float k) { a[i1] = 21 * (1 - Ease(k)); });
        a[i] = 0;
        P.a1 = P.f1 = 0;
        P.eyes = "half";
        yield return 0.4f;
        yield return Wipe();
        P.turn = 44;
        dir = -d;
        if (!OnSurf) yield break;
      }
      if (i + 1 < put) {
        float gx = at(i + 1) + d * 8.5f * u;
        if (slow) yield return Go(gx, "walk");
        else {
          float sx = X;
          yield return For(0.11, delegate(float k) { X = Lerp(sx, gx, k); });
        }
      }
      if (!OnSurf) yield break;
    }
    backwards = false;
    List<Bit> all = new List<Bit>();
    foreach (Bit z in b) if (z != null) all.Add(z);
    if (way == 1) {
      // only the last one is missing. It slips out of his paw
      yield return Go(at(n - 1) + d * 3 * u, "walk");
      if (!OnSurf) yield break;
      dir = -d;
      P.turn = 44;
      yield return Fetch(1, "domino");
      if (!OnSurf) yield break;
      hold[1].n = n - 1;
      P.eyes = "happy";
      P.a1 = 1.5f;
      yield return 0.7f;
      for (int i = 0; i < 2; i++) {
        P.a1 = 1.7f;
        P.f1 = 2.4f;
        yield return 0.1f;
        P.a1 = 1.2f;
        P.f1 = 1.4f;
        yield return 0.1f;
      }
      P.eyes = "big";
      Thing sl = Toss(1, d * 46 * s, -210 * s, d * 400, 2);
      if (sl == null) yield break;
      P.a1 = 2;
      bool thud = false;
      sl.onHit = delegate(Thing z) {
        if (thud) return;
        thud = true;
        Poof(z.x, fl, 5);
        q.v -= 4;
        for (int i = 0; i < put; i++) a[i] = i % 2 == 0 ? 5 : 2.5f;
      };
      t0 = Now;
      while (!thud && Now - t0 < 1.5) {
        LookAt(sl.x, sl.y, false);
        yield return null;
      }
      P.a1 = 0;
      P.lx = P.ly = 0;
      if (!OnSurf || sl.gone) yield break;
      // everything trembles. And at the far end the first one makes up its mind
      yield return For(0.9, delegate(float k) {
        for (int i = 0; i < put; i++) a[i] = Math.Max(0, 5 * (1 - k) * Math.Abs(Sin2(k * 14 + i)));
      });
      for (int i = 0; i < put; i++) a[i] = 0;
      P.eyes = null;
      yield return 0.35f;
      P.lx = -d;
      go[0] = true;
      va[0] = 40;
      yield return 0.35f;
      P.eyes = "big";
      q.v += 6;
      yield return 0.4f;
      P.lx = d;
      yield return 0.25f;
      P.lx = -d;
      if (!OnSurf || sl.gone) yield break;
      // it lies much too far away. Then there is only one thing left
      float hx = at(n - 2) + d * 12.2f * u;
      backwards = true;
      Co st = new Co();
      st.Start(Go(hx, "walk"));
      t0 = Now;
      while (Now - t0 < 5 && a[n - 2] < 40) {
        st.Step(Now);
        if (Now - t0 > 0.7) {
          P.a0 = P.a1 = -0.5f;
          P.eyes = "strain";
          P.hip = 3;
          P.q = 0.05f;
          P.lx = 0;
          P.sweat = true;
        }
        if (!OnSurf) yield break;
        yield return null;
      }
      st.Stop();
      goalX = float.NaN;
      backwards = false;
      while (a[n - 2] < 52 && Now - t0 < 7) yield return null;
      q.v -= 3;
      P.sweat = false;
      P.lean = -6;
      P.eyes = "closed";
      yield return 0.5f;
      if (!OnSurf || bell == null || bell.gone) yield break;
      // he does it properly: quite straight, and quite slowly
      P.q = 0;
      for (int i = 0; i < 2; i++) {
        yield return For(0.55, delegate(float k) { P.lean = -6 - (7 + 4 * i) * Sin2(k * Math.PI); });
        if (!OnSurf) yield break;
      }
      P.lean = 0;
      yield return Topple(-1);
      bell.q.a = 1;
      Ding(bellX, fl - U(6), "#FFE27A");
      Poof(X + d * 8 * u, fl, 6);
      bell.tilt = d * 6;
      yield return 0.12f;
      bell.tilt = 0;
      P.eyes = "x";
      yield return 0.7f;
      P.eyes = "happy";
      SayX("domino.last");
      yield return 2.2f;
      if (!OnSurf) yield break;
      yield return GetUp();
      if (!OnSurf || sl.gone) yield break;
      P.eyes = null;
      yield return 0.2f;
      yield return Shake();
      yield return Strut(0.8f);
      // and you, he says to the one that was too late
      if (!OnSurf || sl.gone) yield break;
      yield return Beside(sl.x, 9, "walk", 0);
      if (!OnSurf || sl.gone) yield break;
      P.eyes = "grumpy";
      P.ly = 0.6f;
      yield return 0.9f;
      P.ly = 0;
      yield return Grab(sl, 4);
      P.a1 = 1.3f;
      P.f1 = 1.8f;
      yield return 0.7f;
      P.eyes = "half";
      yield return NoNo();
      if (!OnSurf) yield break;
      P.eyes = null;
      yield return Stow(1);
    } else {
      // now nobody may breathe. Back to the beginning on tiptoe
      yield return StepBack(5, 0.5f);
      if (!OnSurf) yield break;
      dir = -d;
      P.turn = 30;
      P.eyes = "strain";
      SayX("domino.ready");
      yield return 2.1f;
      if (!OnSurf) yield break;
      P.a0 = P.a1 = 0.7f;
      float half = at(n - 3);
      yield return Go(half, "sneak");
      if (!OnSurf) yield break;
      int w0 = Math.Max(1, n - 5);
      P.eyes = "big";
      P.lx = -d;
      yield return For(1.3, delegate(float k) { a[w0] = 8 * Math.Abs(Sin2(k * 9)) * (1 - k); });
      a[w0] = 0;
      P.lx = 0;
      P.eyes = "strain";
      yield return 0.4f;
      yield return Go(x0 - d * 9.5f * u, "walk");
      if (!OnSurf) yield break;
      P.a0 = P.a1 = 0;
      dir = d;
      P.turn = 44;
      P.eyes = null;
      yield return 0.5f;
      yield return Breath(1);
      if (!OnSurf) yield break;
      for (int run = 0; run < 2; run++) {
        // one push. That is all it takes
        float bowl = fk == null ? 0 : fk.x + d * U(7.6f), land = bowl + d * 25 * u;
        if (run == 1) land = Cl(land, lo, hi);
        int r0 = run;
        if (way == 0) {
          shoot = delegate {
            if (ck == null || ck.gone) return;
            float h1 = (r0 == 1 ? 10.2f : 0) * u, g = ck.grav * s, up = 24 * u, vy = (float)Math.Sqrt(2 * g * up),
                T = vy / g + (float)Math.Sqrt(2 * Math.Max(1, up - h1 + U(2.6f)) / g);
            ck.shadow = -1;
            ck.sinks = r0 == 1;
            ck.py = -1;
            ck.Throw((land - ck.x) / T, -vy, d * 420);
          };
        }
        P.eyes = "star";
        P.hip = 2.4f;
        P.lean = 7;
        P.a1 = 0.8f;
        P.f1 = 1;
        yield return run == 0 ? 0.7f : 0.3f;
        P.f1 = 3;
        yield return 0.1f;
        go[0] = true;
        va[0] = 60;
        P.hip = 3;
        P.lean = 0;
        P.a1 = 0;
        P.f1 = 0;
        P.eyes = "happy";
        if (!OnSurf) yield break;
        // he runs along with it, a little faster than it does
        int last = way == 2 ? stuck : n - 1;
        float goal = way == 2 ? at(stuck) - d * 13 * u : run == 0 ? land - d * 8 * u : land;
        Co rn = new Co();
        rn.Start(Go(Cl(goal, lo, hi), "run"));
        t0 = Now;
        while (rn.Step(Now) && Now - t0 < 6) {
          P.eyes = "happy";
          P.a0 = P.a1 = 1.8f;
          if (!OnSurf) yield break;
          yield return null;
        }
        P.a0 = P.a1 = 0;
        if (way == 2) break;
        dir = -d;
        P.turn = 30;
        if (ck == null || ck.gone || fk.gone) yield break;
        // mouth open. It must come down exactly here
        P.eyes = "closed";
        P.mouth = "open";
        P.lean = -9;
        t0 = Now;
        while (!shot && Now - t0 < 5) {
          P.a0 = P.a1 = 0.6f;
          if (!OnSurf || ck.gone) yield break;
          yield return null;
        }
        t0 = Now;
        if (run == 0) {
          while (!ck.rest && Now - t0 < 2.6) {
            if (Now - t0 > 0.95) {
              P.mouth = null;
              P.lean = 0;
              P.a0 = P.a1 = 0;
              P.eyes = Now - t0 > 1.5 ? "big" : "closed";
            }
            if (!OnSurf || ck.gone) yield break;
            yield return null;
          }
          P.mouth = null;
          P.lean = 0;
          P.a0 = P.a1 = 0;
          P.eyes = null;
          yield return 0.4f;
          dir = d;
          P.turn = 44;
          P.ly = 0.6f;
          P.eyes = "half";
          yield return 0.9f;
          P.ly = 0;
          if (!OnSurf || ck.gone) yield break;
          // eight steps too short. So exactly here. He makes a note of it
          yield return Beside(ck.x, 9, "walk", 0);
          if (!OnSurf || ck.gone) yield break;
          yield return Nod(2);
          yield return Grab(ck, 4);
          ck = null;
          if (!OnSurf || fk.gone) yield break;
          P.a1 = 1.5f;
          P.f1 = 2.6f;
          P.mouth = "o";
          P.lean = 5;
          Blow(3);
          yield return 0.5f;
          P.mouth = null;
          P.lean = 0;
          P.a1 = 1.2f;
          P.f1 = 1.6f;
          yield return 0.3f;
          yield return Go(fk.x + d * 15 * u, "trot");
          if (!OnSurf || fk.gone) yield break;
          dir = -d;
          P.turn = 44;
          P.a1 = 0.9f;
          P.f1 = 2.8f;
          P.lean = 7;
          fk.q.a = -1;
          yield return 0.2f;
          ck = SetDown(fk.x + d * U(7.6f), 0);
          if (ck == null) yield break;
          ck.y = fl - U(2.6f);
          ck.shadow = 0;
          P.lean = 0;
          P.a1 = P.f1 = 0;
          yield return 0.3f;
          // up again, all of you
          Co bk = new Co();
          bk.Start(Go(x0 - d * 9.5f * u, "trot"));
          while (bk.Step(Now)) {
            for (int i = 0; i < n; i++)
              if ((at(i) - X) * d > -4 * u && a[i] > 0 && !rise[i] && (i == n - 1 || a[i + 1] < 30)) rise[i] = true;
            if (!OnSurf || ck.gone) yield break;
            yield return null;
          }
          for (int i = 0; i < n; i++) if (a[i] > 0) rise[i] = true;
          yield return 0.35f;
          for (int i = 0; i < n; i++) {
            a[i] = 0;
            va[i] = 0;
            go[i] = false;
            rise[i] = false;
          }
          shot = false;
          dir = d;
          P.turn = 44;
          if (!OnSurf || ck.gone) yield break;
          yield return 0.3f;
        } else {
          while (!ck.gone && Now - t0 < 2 && (ck.vy < 0 || ck.y < Y - 10.4f * u)) {
            P.eyes = Now - t0 > 0.5 ? "big" : "closed";
            P.ly = -0.8f;
            if (!OnSurf) yield break;
            yield return null;
          }
          if (ck.gone) yield break;
          ck.End();
          stuff.Remove(ck);
          ck = null;
          P.ly = 0;
          q.v -= 7;
          hip.v -= 16;
          P.mouth = null;
          P.lean = 0;
          P.a0 = P.a1 = 0;
          Bits(3, "#C9822F");
          P.eyes = "closed";
          for (int i = 0; i < 2; i++) yield return Chew(0.8f);
          yield return Gulp();
          P.eyes = "happy";
          SayX("domino.cookie");
          yield return 2.2f;
          if (!OnSurf || fk.gone) yield break;
          P.eyes = null;
        }
      }
      if (way == 2) {
        // well?
        yield return 0.5f;
        dir = d;
        P.turn = 44;
        P.eyes = "big";
        yield return 0.8f;
        if (!OnSurf) yield break;
        yield return Beside(at(stuck), 12.5f, "sneak", 0);
        if (!OnSurf) yield break;
        dir = d;
        P.turn = 50;
        P.hip = 2.2f;
        P.lean = 12;
        P.eyes = null;
        yield return 1.0f;
        P.mouth = "o";
        P.q = 0.06f;
        yield return 0.3f;
        P.q = -0.08f;
        Gust(2, d);
        yield return 0.4f;
        P.mouth = null;
        P.q = 0;
        yield return 0.6f;
        P.a1 = 0.8f;
        P.f1 = 3;
        yield return 0.2f;
        K.At(this, delegate { K.Spark(at(stuck), fl - 5 * u, 1); });
        a[stuck] = 14;
        P.f1 = 1;
        yield return 0.8f;
        P.a1 = P.f1 = 0;
        P.lean = 0;
        P.hip = 3;
        P.eyes = "half";
        yield return 0.4f;
        if (!OnSurf) yield break;
        // with everything he has. It leans, and leans back
        P.eyes = "strain";
        P.a0 = P.a1 = 1.2f;
        P.f0 = P.f1 = 2.6f;
        P.hip = 2.3f;
        hold0 = true;
        t0 = Now;
        while (Now - t0 < 2.0) {
          float e = (float)(Now - t0);
          P.lean = 14 + 2 * Sin2(e * 30);
          P.bx = 1.6f * dir + 0.3f * Sin2(e * 44);
          a[stuck] = Math.Min(16.5f, 3 + 13 * Ease(e / 1.4f));
          if (e > 1.4f) a[stuck] = 16.5f * (1 - Ease((e - 1.4f) / 0.4f));
          if (Chance(0.12))
            K.At(this, delegate { K.Puff(X - d * 6 * u, fl, -d, s); });
          if (!OnSurf) yield break;
          yield return null;
        }
        a[stuck] = 0;
        P.bx = 0;
        P.lean = 0;
        P.hip = 3;
        P.a0 = P.a1 = P.f0 = P.f1 = 0;
        P.eyes = null;
        yield return 0.3f;
        P.mouth = "o";
        yield return 0.5f;
        P.mouth = null;
        P.turn = 24;
        P.eyes = "grumpy";
        SayX("domino.stuck");
        yield return 2.2f;
        if (!OnSurf) yield break;
        // fine. Then not. He sits down with his back to it, and it was only waiting for that
        yield return Sigh();
        if (!OnSurf) yield break;
        dir = -d;
        P.eyes = "half";
        yield return Go(X - d * 13 * u, "walk");
        if (!OnSurf) yield break;
        yield return SitDown(false);
        P.turn = 40;
        P.eyes = "closed";
        yield return 1.0f;
        if (!OnSurf) yield break;
        hold0 = false;
        go[stuck] = true;
        va[stuck] = 40;
        t0 = Now;
        while (!rung && Now - t0 < 5) {
          if (Now - t0 > 0.7) P.eyes = "big";
          if (!OnSurf) yield break;
          yield return null;
        }
        yield return 0.3f;
        if (!OnSurf) yield break;
        yield return StandUp();
        dir = d;
        P.turn = 44;
        P.eyes = "big";
        yield return 1.0f;
        P.turn = 6;
        P.eyes = "half";
        LookCursor(false);
        SayX("domino.missed");
        yield return 2.2f;
        P.lx = P.ly = 0;
        if (!OnSurf) yield break;
        P.eyes = null;
      }
    }
    // and everybody back into the box
    if (!OnSurf) yield break;
    float mid = (at(0) + at(put - 1)) / 2;
    if (fk != null && !fk.gone) {
      yield return Beside(fk.x, 16, "walk", 0);
      if (!OnSurf || fk.gone) yield break;
      yield return Pack(fk);
      if (!OnSurf) yield break;
    }
    if (bell != null && !bell.gone) {
      yield return Beside(bell.x, 10, "walk", 0);
      if (!OnSurf || bell.gone) yield break;
      yield return Grab(bell, 4);
      P.a1 = 1.5f;
      for (int i = 0; i < 2; i++) {
        hold[1].a = 0.8f;
        hold[1].ang = 12;
        yield return 0.12f;
        hold[1].ang = -12;
        yield return 0.12f;
      }
      hold[1].ang = 0;
      yield return Stow(1);
      if (!OnSurf) yield break;
    }
    p.onTick = null;
    foreach (Bit z in all) z.rest = true;
    float cx = mid + d * (n * GAP / 2 + 4) * u;
    if (Math.Abs(X - cx) > 26 * u || (X - cx) * d < 12 * u) {
      yield return Go(Cl(cx + d * 17 * u, lo, hi), "walk");
      if (!OnSurf) yield break;
    }
    yield return AllIn(p, all, cx, 0.12f);
    if (!OnSurf) yield break;
    P.eyes = null;
    yield return 0.2f;
  }

  // ================= a house of cards =================
  // where the cards stand in the model "cardhouse" (its order): middle of each one, and how it leans
  static float[] CardSpot(int i) {
    float[][] rows = { new float[] { -7, 0, 7 }, new float[] { -3.5f, 3.5f }, new float[] { 0 } };
    float y = 0;
    int id = 0;
    for (int r = 0; r < 3; r++) {
      foreach (float c0 in rows[r])
        for (int j = -1; j < 2; j += 2) { if (id++ == i) return new float[] { c0 + j * 1.7f, y - 3.7f, -j * 21 }; }
      if (r < 2)
        for (int j = 0; j + 1 < rows[r].Length; j++)
          if (id++ == i) return new float[] { (rows[r][j] + rows[r][j + 1]) / 2, y - 7.7f, 90 };
      y -= 7.9f;
    }
    return new float[] { 0, -20, 0 };
  }
  // all of it comes down
  Pile Collapse(Thing h, float pow) {
    Pile p = Heap(h.x, 2);
    int n = h.q.n;
    for (int i = 0; i < n; i++) {
      float[] c = CardSpot(i);
      Bit z = p.Add("card", h.x + U(c[0]), h.y + U(c[1]) + U(4.1f));
      z.q.n = i;
      z.yaw = Rnd(25, 60) * (i % 2 == 0 ? 1 : -1);
      z.tilt = c[2];
      z.dep = i % 5 - 2;
      p.Kick(z, Rnd(-70, 70) * pow * s, -Rnd(0, 120) * pow * s, Rnd(-260, 260));
    }
    K.At(this, delegate { K.Dust(h.x, h.y, 2 + n / 3, s); });
    return p;
  }
  // one card goes from his paw to its place, and then he has the next one in his paw. T = how long he takes over it
  IEnumerator PutCard(Thing h, int i, float T, int d, float fl) {
    float[] c = CardSpot(i);
    P.a1 = 1.1f + 0.9f * Cl(-c[1] / 20, 0, 1);
    P.f1 = 3;
    P.lean = 5;
    P.hip = 2.5f + 0.5f * Cl(-c[1] / 14, 0, 1);
    V hd = Hand(1);
    Empty(1);
    Thing f1 = Air("card", hd.x, hd.y, 2);
    f1.shadow = 0;
    f1.own = true;
    f1.q.n = i;
    float x0 = f1.x, y0 = f1.y + U(4), tx = h.x + U(c[0]), ty = fl + U(c[1] + 4.1f);
    f1.Facing(60);
    double t1 = Now;
    while (Now - t1 < T) {
      float k = Ease((float)((Now - t1) / T));
      f1.x = Lerp(x0, tx, k);
      f1.y = Lerp(y0, ty, k) - 3 * u * Sin2(k * 3.14);
      f1.tilt = c[2] * k;
      f1.dir = 1;
      if (!OnSurf) yield break;
      yield return null;
    }
    f1.End();
    stuff.Remove(f1);
    h.q.n = i + 1;
    h.q.a = 0.5f;
    P.a1 = 0.9f;
    P.f1 = 1.4f;
    P.lean = 0;
    Take(1, "card").n = i + 1;
    yield return T * 0.6f;
    h.q.a = 0;
  }
  // they come back into his paw, one after the other
  IEnumerator Gather(Pile cp) {
    P.turn = 34;
    P.lean = 0;
    P.a1 = 1.1f;
    P.f1 = 1.8f;
    if (Has(1) != "card") Take(1, "card");
    List<Bit> l = new List<Bit>();
    foreach (Bit b in cp.bits) if (!b.gone) l.Add(b);
    l.Sort(delegate(Bit a, Bit b) { return Math.Abs(a.x - X).CompareTo(Math.Abs(b.x - X)); });
    foreach (Bit b in l) {
      V h = Hand(1);
      b.at = delegate { return Hand(1); };
      b.av = 500;
      cp.Fly(b, h.x, h.y, 0.34f, delegate(Bit z) {
        z.gone = true;
        q.v += 0.5f;
      });
      yield return l.Count < 4 ? 0.16f : 0.07f;
      if (!OnSurf || cp.gone) yield break;
    }
    yield return 0.4f;
    for (int i = 0; i < 2; i++) {
      P.f1 = 2.6f;
      P.a1 = 0.8f;
      yield return 0.1f;
      P.f1 = 1.8f;
      P.a1 = 1.1f;
      q.v += 1;
      yield return 0.12f;
    }
  }
  // the whole pack jumps from one paw into the other in a high arc
  IEnumerator Cascade(Pile cp, int from, int n) {
    P.turn = 6;
    P.a0 = P.a1 = 1.35f;
    P.f0 = P.f1 = 1.7f;
    yield return 0.1f;
    int to = 1 - from;
    for (int i = 0; i < n; i++) {
      V h = Hand(from), g = Hand(to);
      Bit z = cp.Add("card", h.x, h.y);
      z.q.n = i;
      z.yaw = 40;
      z.av = (from == 1 ? -1 : 1) * dir * 500;
      int i0 = i;
      cp.Fly(z, g.x, g.y, 0.44f, delegate(Bit y) {
        y.gone = true;
        if (i0 == 0) Take(to, "card");
      });
      if (i == n - 1) Empty(from);
      P.lx = 0.5f * (g.x > h.x ? 1 : -1);
      yield return 0.05f;
      if (!OnSurf || cp.gone) yield break;
    }
    yield return 0.5f;
    P.lx = 0;
  }
  // 0 it stands. Until the owner presses a key, 1 the sneeze does nothing, the sigh does, 2 one card is missing. No, it is there. Down there
  public IEnumerator S_Cards() {
    if (!OnSurf) yield break;
    int way = Way(3);
    yield return RoomFor(way == 1 ? 66 : 24, 34);
    if (!OnSurf) yield break;
    int d = dir;
    float fl = Y, hx = X + d * 21 * u;
    double t0;
    P.turn = 24;
    yield return Fetch(1, "card");
    if (!OnSurf) yield break;
    // first he shuffles them. That he can do
    Pile deck = Heap(X, 12);
    P.eyes = "half";
    for (int r = 0; r < 3; r++) {
      yield return Cascade(deck, r % 2 == 0 ? 1 : 0, 13);
      if (!OnSurf || deck.gone) yield break;
      P.eyes = r == 1 ? "closed" : "half";
    }
    Empty(0);
    Empty(1);
    Take(1, "card");
    P.a0 = P.f0 = 0;
    P.a1 = 1.1f;
    P.f1 = 1.8f;
    P.eyes = null;
    yield return 0.5f;
    deck.End();
    stuff.Remove(deck);
    // two cards lean on each other. They do not think much of it
    Thing h = Put("cardhouse", hx, 0);
    h.dir = 1;
    h.py = 0;
    h.q.n = 0;
    h.shadow = 0;
    dir = d;
    P.turn = 44;
    yield return 0.2f;
    for (int r = 0; r < 3; r++) {
      P.eyes = r == 2 ? "strain" : null;
      for (int i = 0; i < 2; i++) {
        yield return PutCard(h, i, r == 2 ? 0.55f : 0.3f, d, fl);
        if (!OnSurf || h.gone) yield break;
      }
      h.q.a = r == 2 ? 0.7f : 0.9f;
      P.a1 = 0.6f;
      yield return r == 2 ? 0.9f : 0.5f;
      if (!OnSurf || h.gone) yield break;
      if (r == 2) break;
      Pile two = Collapse(h, 0.35f);
      h.q.n = 0;
      h.q.a = 0;
      P.eyes = r == 0 ? "big" : "half";
      q.v -= 1;
      yield return r == 0 ? 1.1f : 0.9f;
      if (!OnSurf || two.gone) yield break;
      yield return Gather(two);
      if (!OnSurf || h.gone) yield break;
      two.End();
      stuff.Remove(two);
      P.turn = 44;
      if (r == 1) {
        yield return Breath(1);
        if (!OnSurf || h.gone) yield break;
        P.a1 = 1.1f;
        P.f1 = 1.8f;
      }
    }
    h.q.a = 0;
    P.eyes = "star";
    P.a1 = 0.9f;
    yield return 0.6f;
    P.turn = 24;
    SayX("cards.first");
    yield return 2.2f;
    P.turn = 44;
    P.eyes = null;
    if (!OnSurf || h.gone) yield break;
    int total = 15, till = way == 1 ? 13 : 14;
    for (int i = 2; i < till; i++) {
      yield return PutCard(h, i, i < 5 ? 0.3f : i < 11 ? 0.16f : 0.3f, d, fl);
      if (!OnSurf || h.gone) yield break;
      if (i == 7) {
        P.eyes = "happy";
        yield return 0.35f;
      }
      if (i >= 10) P.eyes = "strain";
    }
    Pile cp = null;
    if (way == 0) {
      // the last one
      P.sweat = true;
      P.a1 = 2.0f;
      P.f1 = 2.6f;
      P.hip = 3;
      yield return For(1.2, delegate(float k) {
        P.bx = 0.12f * Sin2(k * 70);
        P.f1 = 2.2f + 0.8f * k;
      });
      P.bx = 0;
      h.q.n = total;
      Empty(1);
      h.q.a = 0.8f;
      yield return 0.5f;
      h.q.a = 0;
      P.sweat = false;
      backwards = true;
      P.a1 = P.f1 = 0;
      yield return Go(X - d * 5 * u, "sneak");
      backwards = false;
      if (!OnSurf || h.gone) yield break;
      dir = d;
      P.turn = 34;
      P.eyes = "star";
      yield return 0.9f;
      P.eyes = "happy";
      P.turn = 18;
      SayX("cards.done");
      yield return 2.0f;
      double from = Now, k0 = K.lastKeyAt;
      P.a0 = P.a1 = 0;
      t0 = Now;
      bool key = false;
      while (Now - t0 < 8) {
        float e = (float)(Now - t0);
        if (K.lastKeyAt > Math.Max(k0, from)) {
          key = true;
          break;
        }
        P.lean = 2.5f * Sin2(e * 1.6);
        P.turn = e % 5 > 3.5f ? 8 : 38;
        P.eyes = e % 5 > 3.5f ? "happy" : e % 5 < 0.6f ? "closed" : null;
        if (!OnSurf || h.gone) yield break;
        yield return null;
      }
      if (key) {
        cp = Collapse(h, 0.8f);
        h.End();
        stuff.Remove(h);
        q.v -= 3;
        P.eyes = "big";
        P.turn = 44;
        P.lean = 0;
        yield return 1.2f;
        if (!OnSurf) yield break;
        P.eyes = "half";
        yield return 0.5f;
        yield return For(0.8, delegate(float k) { P.turn = 44 * (1 - Ease(k)); });
        LookCursor(false);
        yield return 0.9f;
        SayX("cards.key");
        yield return 2.2f;
        P.lx = P.ly = 0;
      } else {
        P.lean = 0;
        P.turn = 30;
        P.eyes = "star";
        P.a0 = P.a1 = 1.3f;
        P.f0 = P.f1 = 1;
        yield return 0.4f;
        P.f0 = P.f1 = 3;
        Ding(OnBody(9, -5), "#FFFFFF");
        q.v += 2;
        yield return 0.12f;
        cp = Collapse(h, 0.7f);
        h.End();
        stuff.Remove(h);
        P.a0 = P.a1 = 1.6f;
        P.f0 = P.f1 = 1;
        P.eyes = "big";
        yield return 1.1f;
        if (!OnSurf) yield break;
        P.a0 = P.a1 = P.f0 = P.f1 = 0;
        P.eyes = "half";
        P.turn = 4;
        LookCursor(false);
        SayX("cards.oops");
        yield return 2.2f;
        P.lx = P.ly = 0;
        yield return Slump(0.8f);
      }
      if (!OnSurf || cp.gone) yield break;
      P.eyes = null;
      dir = d;
      yield return Gather(cp);
      if (!OnSurf) yield break;
      // one of them he pulls out. He does not look at it himself, of course
      P.turn = 14;
      P.a0 = 1.2f;
      P.f0 = 2.2f;
      yield return 0.25f;
      P.eyes = "closed";
      for (int i = 0; i < 3; i++) {
        P.f0 = 2.8f;
        yield return 0.12f;
        P.f0 = 2.0f;
        yield return 0.12f;
      }
      P.a0 = P.f0 = 0;
      P.eyes = "sly";
      P.turn = 0;
      P.a1 = 1.7f;
      P.f1 = 2.2f;
      LookCursor(false);
      yield return 0.5f;
      SayX("cards.trick");
      yield return 2.6f;
      P.lx = P.ly = 0;
      if (!OnSurf) yield break;
      P.turn = 30;
      P.eyes = null;
      P.a1 = 1.4f;
      P.f1 = 1.8f;
      P.lx = 0.7f * d;
      yield return 1.0f;
      P.lx = 0;
      P.eyes = "happy";
      yield return Nod(2);
      yield return Stow(1);
    } else if (way == 1) {
      // oh no. Not now
      P.eyes = "big";
      yield return 0.4f;
      for (int i = 0; i < 2; i++) {
        P.eyes = "strain";
        P.mouth = "o";
        yield return For(0.5, delegate(float k) {
          P.lean = -8 * k;
          P.q = 0.08f * k;
        });
        P.eyes = "big";
        P.lean = 0;
        P.q = 0;
        P.mouth = null;
        yield return 0.35f;
      }
      if (!OnSurf || h.gone) yield break;
      yield return Stow(1);
      if (!OnSurf || h.gone) yield break;
      P.a1 = 1.2f;
      P.f1 = 3.4f;
      P.front = true;
      float away = d > 0 ? Math.Max(SurfMin(), X - 60 * u) : Math.Min(SurfMax(), X + 60 * u);
      yield return Go(away, "dash");
      if (!OnSurf || h.gone) yield break;
      P.a1 = P.f1 = 0;
      P.front = false;
      dir = -d;
      P.turn = 50;
      P.eyes = "closed";
      P.mouth = "o";
      yield return For(0.7, delegate(float k) {
        P.lean = -16 * k;
        P.q = 0.14f * k;
        P.a0 = P.a1 = 1.2f * k;
      });
      P.lean = 24;
      P.q = -0.16f;
      P.a0 = P.a1 = -0.6f;
      Say("ACHOO!", 1);
      V m = OnBody(9, -5);
      K.At(this, delegate {
        for (int i = 0; i < 16; i++) {
          PFx f = K.Fx(i % 2 == 0 ? "dust" : "speed", m.x, m.y);
          f.vx = -d * Rnd(120, 460) * s;
          f.vy = Rnd(-80, 60) * s;
          f.drag = 2;
          f.life = Rnd(0.3, 0.7);
          f.px = e;
        }
      });
      act.prio = 2;
      Leap(d * 90 * s, -190 * s);
      while (surf == "air") yield return null;
      act.prio = 1;
      if (!OnSurf || h.gone) yield break;
      h.q.a = 1;
      Poof(X, fl, 6);
      P.lean = 0;
      P.q = 0;
      P.mouth = null;
      P.a0 = P.a1 = 0;
      P.eyes = "big";
      dir = d;
      P.turn = 44;
      P.hip = 2.4f;
      t0 = Now;
      while (Now - t0 < 2.0) {
        h.q.a = 1.6f * (1 - (float)((Now - t0) / 2.0));
        if (!OnSurf || h.gone) yield break;
        yield return null;
      }
      h.q.a = 0;
      P.hip = 3;
      P.eyes = "happy";
      yield return Wipe();
      if (!OnSurf || h.gone) yield break;
      // it stands! Back on tiptoe, and the last two
      yield return Go(hx - d * 34 * u, "trot");
      yield return Go(hx - d * 20 * u, "sneak");
      if (!OnSurf || h.gone) yield break;
      dir = d;
      P.turn = 44;
      for (int i = 13; i < 15; i++) {
        P.a1 = 0.9f;
        P.f1 = -1;
        yield return 0.25f;
        Take(1, "card").n = i;
        P.eyes = "strain";
        yield return For(0.8, delegate(float k) {
          P.a1 = 0.9f + 1.1f * k;
          P.f1 = 3 * k;
          P.lean = 5 * k;
          P.bx = 0.12f * Sin2(k * 50);
        });
        P.bx = 0;
        Empty(1);
        h.q.n = i + 1;
        h.q.a = 0.6f;
        yield return 0.35f;
        h.q.a = 0;
        if (!OnSurf || h.gone) yield break;
      }
      P.lean = 0;
      P.a1 = P.f1 = 0;
      P.eyes = "star";
      yield return 1.0f;
      if (!OnSurf || h.gone) yield break;
      // phew
      P.eyes = "closed";
      P.a0 = P.a1 = 0.8f;
      yield return For(0.7, delegate(float k) { P.q = 0.1f * k; });
      P.mouth = "o";
      P.lean = 6;
      P.a0 = P.a1 = 0;
      V ph = OnBody(8, -5);
      K.At(this, delegate {
        for (int i = 0; i < 3; i++) {
          PFx f = K.Fx("dust", ph.x, ph.y + i * u);
          f.vx = d * (50 + 15 * i) * s;
          f.drag = 2;
          f.life = 0.6f;
        }
      });
      yield return For(0.3, delegate(float k) { P.q = 0.1f - 0.2f * k; });
      cp = Collapse(h, 0.6f);
      h.End();
      stuff.Remove(h);
      yield return 0.5f;
      P.mouth = null;
      P.lean = 0;
      P.q = 0;
      P.eyes = "big";
      yield return 1.1f;
      if (!OnSurf) yield break;
      P.eyes = "half";
      P.turn = 4;
      LookCursor(false);
      yield return 0.4f;
      SayX("cards.phew");
      yield return 2.2f;
      P.lx = P.ly = 0;
      if (!OnSurf || cp.gone) yield break;
      // then a small one. Two cards, nothing on top. He sits down in front of it, and nobody breathes out
      // this one stays (clawd_pet_made.cs)
      P.eyes = null;
      dir = d;
      yield return Gather(cp);
      if (!OnSurf) yield break;
      h = Put("cardhouse", hx, 0);
      h.dir = 1;
      h.py = 0;
      h.q.n = 0;
      h.shadow = 0;
      P.turn = 44;
      for (int i = 0; i < 2; i++) {
        yield return PutCard(h, i, 0.45f, d, fl);
        if (!OnSurf || h.gone) yield break;
      }
      yield return 0.3f;
      yield return Stow(1);
      if (!OnSurf || h.gone) yield break;
      yield return SitDown(false);
      P.turn = 40;
      P.eyes = "half";
      yield return 0.8f;
      SayX("cards.small");
      yield return 2.6f;
      if (!OnSurf || h.gone) yield break;
      P.eyes = null;
      Work w = Bx.gal.Make(this, "cards", "", "", 2, h.x, fl, 1);
      h.End();
      stuff.Remove(h);
      Bx.gal.Take(w, this, "scene");
      yield return StandUp();
      yield return HangUp(w);
      DryArms();
    } else {
      // where is the last one?
      Empty(1);
      P.eyes = null;
      P.a1 = 0.9f;
      P.f1 = 2;
      P.ly = 0.6f;
      yield return 0.7f;
      P.a1 = P.f1 = 0;
      P.a0 = 0.9f;
      P.f0 = 2;
      yield return 0.5f;
      P.a0 = P.f0 = 0;
      P.ly = 0;
      P.turn = -40;
      yield return 0.5f;
      P.turn = 14;
      yield return 0.3f;
      yield return Scratch(0.8f);
      if (!OnSurf || h.gone) yield break;
      P.turn = 44;
      P.eyes = "big";
      P.ly = 1;
      P.lx = d;
      P.hip = 2;
      P.lean = 12;
      h.q.b = 0;
      yield return 1.1f;
      P.turn = 8;
      P.ly = 0;
      P.lx = 0;
      P.lean = 0;
      LookCursor(false);
      SayX("cards.there");
      yield return 2.2f;
      P.lx = P.ly = 0;
      if (!OnSurf || h.gone) yield break;
      // two claws. Quick as a flash
      P.turn = 44;
      P.eyes = "strain";
      P.hip = 1.9f;
      P.lean = 14;
      P.a1 = 0.4f;
      P.f1 = 3;
      P.sweat = true;
      yield return For(0.7, delegate(float k) { P.bx = 0.8f * dir + 0.12f * Sin2(k * 70); });
      P.bx = -0.5f * dir;
      yield return 0.5f;
      yield return For(0.8, delegate(float k) { P.bx = 0.8f * dir + 0.14f * Sin2(k * 70); });
      P.bx = -1.5f * dir;
      P.lean = -6;
      P.hip = 3;
      h.q.b = d > 0 ? 1 : 6;
      Take(1, "card").n = 1;
      P.a1 = 1.2f;
      P.f1 = 1;
      q.v += 5;
      K.At(this, delegate { K.Spark(hx - d * U(9), fl - 3 * u, 4); });
      P.eyes = "big";
      h.q.a = 0.7f;
      yield return 1.1f;
      h.q.a = 0.25f;
      P.bx = 0;
      P.lean = 0;
      yield return 0.8f;
      if (!OnSurf || h.gone) yield break;
      // and it goes on top
      P.eyes = "strain";
      yield return For(1.0, delegate(float k) {
        P.a1 = 1.2f + 0.9f * k;
        P.f1 = 1 + 2 * k;
        P.lean = 5 * k;
      });
      Empty(1);
      h.q.n = 15;
      yield return 0.6f;
      P.lean = 0;
      P.a1 = P.f1 = 0;
      h.q.a = 0;
      P.sweat = false;
      P.eyes = "star";
      yield return 1.0f;
      if (!OnSurf || h.gone) yield break;
      P.eyes = "happy";
      P.turn = 16;
      P.a0 = P.a1 = 2.2f;
      q.v += 3;
      yield return 0.9f;
      P.a0 = P.a1 = 0;
      // a bow for everybody
      P.turn = 44;
      P.eyes = "closed";
      P.hip = 2.5f;
      P.bx = 2 * dir;
      bool down = false;
      yield return For(0.5, delegate(float k) {
        P.lean = 24 * Ease(k);
        if (k > 0.8f && !down) {
          down = true;
          cp = Collapse(h, 1.0f);
          h.End();
          stuff.Remove(h);
          foreach (Bit z in cp.bits) {
            z.vx -= d * 60 * s;
            z.vy -= 90 * s;
          }
        }
      });
      q.v -= 4;
      P.eyes = "x";
      yield return 0.8f;
      P.lean = 0;
      P.bx = 0;
      P.hip = 3;
      if (!OnSurf || cp == null || cp.gone) yield break;
      // one of them has stayed with him
      Look ov = Take(2, "card");
      overH = 1.8f;
      ov.ang = 78;
      ov.n = 3;
      P.eyes = "half";
      P.turn = 6;
      yield return 1.0f;
      LookCursor(false);
      SayX("cards.bow");
      yield return 2.2f;
      P.lx = P.ly = 0;
      if (!OnSurf || cp.gone) yield break;
      P.turn = 20;
      P.a1 = 2.4f;
      yield return 0.25f;
      Empty(2);
      Take(1, "card").n = 1;
      P.a1 = 1.3f;
      P.f1 = 1.9f;
      P.lx = 0.7f * d;
      P.eyes = null;
      yield return 0.8f;
      P.lx = 0;
      P.eyes = "half";
      yield return NoNo();
      P.eyes = null;
      if (!OnSurf || cp.gone) yield break;
      yield return Gather(cp);
      if (!OnSurf) yield break;
      deck = Heap(X, 12);
      yield return Cascade(deck, 1, 13);
      if (!OnSurf) yield break;
      Empty(1);
      P.a1 = P.f1 = 0;
      deck.End();
      stuff.Remove(deck);
      P.eyes = "happy";
      yield return 0.3f;
      yield return Stow(0);
    }
    if (!OnSurf) yield break;
    P.eyes = null;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    yield return 0.2f;
  }
}
