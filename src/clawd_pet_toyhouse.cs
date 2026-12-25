// Clawd the desktop pet, the toy box: the cardboard box is his house. Whoever keeps it sits in it for ten to
// twenty-five minutes, on the floor or up on a window.
//   House       he dozes, looks over the rim, waves at the other one, hums, sinks down until only his eyes are to be seen. Never the same twice in
//               a row. When the mouse comes near he ducks. Out at once when something calls him; a click, a hand on him or on the box ends it anyway
//   HouseStep   now and then the other one comes over and knocks
// All of it is small (SMALL in clawd_pet_calm.cs): the big clock runs on, and the other one can do something big meanwhile; he himself is left alone.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;

partial class ToyBox {
  // the counts are for the tests
  double knockAt;
  public int knocks, ducked;
  public readonly Dictionary<string, int> homely = new Dictionary<string, int>();
  public void HouseOpen(Buddy b) { knockAt = now + Rnd(100, 330); }
  public ToyItem HouseOf(Buddy b) {
    foreach (ToyItem it in items) if (it.rider == b && it.n == "box") return it;
    return null;
  }
  void HouseStep() {
    foreach (Buddy b in Two) {
      if (!b.Is("house") || now < knockAt) continue;
      ToyItem it = HouseOf(b);
      if (it == null) continue;
      Buddy o = K.Other(b);
      knockAt = now + 15;
      if (!AtEase(o) || o.next != null || K.pairNext != null || o.mon != b.mon || o.surf != b.surf
          || o.winH != b.winH || K.HandOn(o) || K.HandOn(b) || now - K.lastKeyAt < 5 || K.FullFront || bar.Up
          || b.bub != null)
        continue;
      if (Math.Abs(o.X - b.X) > 260 * b.u && !Chance(0.1)) continue;
      knockAt = now + Rnd(280, 640);
      knocks++;
      K.Log("knocks at the box " + o.who);
      K.MyTurn(o);
      o.Do("boxknock", 1, o.BoxKnock(b, it));
      K.MyTurn(null);
      return;
    }
  }
}

partial class Buddy {
  public string houseBit;
  bool knocked, called;
  bool Stay(ToyItem it) { return On(it) && !called; }
  // the same with an eye on the mouse: when it comes near he leaves off what he is doing and ducks
  double houseShy;
  bool Idle(ToyItem it) { return Stay(it) && !(Now > houseShy && MouseBy(it)); }
  IEnumerator Linger(ToyItem it, float sec, bool eye) {
    double t0 = Now;
    while (Now - t0 < sec && (eye ? Idle(it) : Stay(it))) yield return null;
  }
  // the owner clicks him in there: he is wanted, out he comes
  public bool CalledOut() {
    if (!Is("house") || act.prio > 0) return false;
    called = true;
    return true;
  }
  string houseWas = "";
  double houseSaid = -999;
  // something wants him that he has to get out for. (A talk can wait: TalkMaybe does not ask anybody who sits in there)
  bool HouseOver {
    get {
      return called || !K.HandOn(this) && (next != null || K.pairNext != null || K.forceNext != null && K.A == this);
    }
  }
  bool MouseBy(ToyItem it) {
    return Now - K.curMovedAt < 0.5 && Math.Abs(K.cur.X - X) < it.Half + 17 * u && K.cur.Y > Sole - 36 * u
        && K.cur.Y < Sole + 10 * u;
  }
  void HouseSay(string key, double rest) {
    if (bub != null || Now - houseSaid < rest) return;
    houseSaid = Now;
    SayV(key);
  }
  public IEnumerator House(ToyItem it) {
    yield return StandUp();
    yield return Beside(it, 1, null);
    if (!it.Free || !Near(it, 6)) yield break;
    yield return Into(it);
    if (!On(it)) yield break;
    Bx.HouseOpen(this);
    knocked = called = false;
    if (Chance(0.6)) {
      houseSaid = Now;
      SayV("toy.keep.house");
    }
    P.eyes = "happy";
    yield return 2.4f;
    if (!On(it)) yield break;
    act.prio = 0;
    double end = Now + Rnd(600, 1500), due = Now + Rnd(9, 22), zed = Now, calm = Now, used = 0;
    houseShy = Now + 8;
    P.eyes = "closed";
    K.Log("at home in the box " + who + " for " + (int)(end - Now) + " s");
    while (On(it) && Now < end && !HouseOver) {
      it.oy += (SITIN + 0.75f - it.oy) * Math.Min(1, K.dtNow * 6);
      P.q = -0.05f + 0.03f * Sin2((Now - calm) * 1.6);
      if (Now > zed && Now - calm > 16) {
        zed = Now + 2.4;
        V h = OnBody(6, -9);
        K.Zed(this, h.x, h.y);
      }
      if (knocked) {
        knocked = false;
        yield return HouseAnswer(it);
        due = Now + Rnd(14, 40);
        calm = Now;
      }
      // (it is there all the time: he gets used to it)
      else if (Now > houseShy && MouseBy(it)) {
        used++;
        Bx.ducked++;
        yield return HouseDuck(it);
        houseShy = Now + (used > 4 ? Rnd(90, 240) : Rnd(10, 35));
        due = Math.Max(due, Now + 8);
        calm = Now;
      } else if ((Now > due || houseBit != null) && bub == null) {
        string n = houseBit != null ? houseBit : HouseNext(it);
        houseBit = null;
        houseWas = n;
        int c;
        Bx.homely.TryGetValue(n, out c);
        Bx.homely[n] = c + 1;
        yield return HouseBit(it, n);
        due = Now + Rnd(15, 62);
        calm = Now;
      }
      yield return null;
    }
    if (!On(it)) yield break;
    act.prio = 1;
    HouseFace();
    P.eyes = null;
    P.q = 0.1f;
    P.a0 = P.a1 = 1.2f;
    float o0 = it.oy, T1 = called ? 0.2f : 0.45f;
    double t1 = Now;
    while (On(it) && Now - t1 < T1) {
      it.oy = Lerp(o0, SITIN + 0.75f, Ease((float)(Now - t1) / 0.18f));
      yield return null;
    }
    if (!On(it)) yield break;
    it.oy = SITIN + 0.75f;
    P.q = 0;
    if (!HouseOver && Chance(0.4)) {
      P.eyes = "closed";
      P.a0 = P.a1 = 2.3f;
      yield return 0.9f;
      P.eyes = null;
    }
    DryArms();
    if (On(it)) yield return HopOff(it, Inward);
  }
  void HouseFace() {
    P.lean = P.bx = P.lx = P.ly = P.q = P.lid = 0;
    P.loaf = 0;
    P.dangle = 1;
    P.turn = 0;
    P.mouth = null;
    P.a0 = P.a1 = 0.35f;
    P.f0 = P.f1 = 1;
    P.eyes = "closed";
  }
  string HouseNext(ToyItem it) {
    Buddy o = K.Sees(this);
    bool near = o != null && !o.Asleep && Math.Abs(o.X - X) < 420 * u;
    string[] n = { "rim", "peek", "wave", "yawn", "hum", "turn", "tap", "sink", "word" };
    double[] w = { 3, 2.4, near ? 2.6 : 0, K.Night ? 1.8 : 0.9, who == 1 ? 1.5 : 0.8, 1.6, who == 1 ? 1.6 : 0.7,
        who == 2 ? 2.2 : 1.2, Now - houseSaid > 150 ? 1.6 : 0 };
    double sum = 0;
    for (int i = 0; i < n.Length; i++) {
      if (n[i] == houseWas) w[i] = 0;
      sum += w[i];
    }
    double r = rnd.NextDouble() * sum;
    for (int i = 0; i < n.Length; i++) {
      r -= w[i];
      if (r <= 0 && w[i] > 0) return n[i];
    }
    return "peek";
  }
  IEnumerator HouseBit(ToyItem it, string n) {
    double t0 = Now, d;
    float up = SITIN + 0.75f;
    switch (n) {
      // both paws on the rim, and a look out to one side, sometimes to the other as well
      case "rim":
        {
          int sd = Chance(0.5) ? 1 : -1, times = Chance(0.5) ? 2 : 1;
          P.eyes = null;
          for (int i = 0; i < times && Idle(it); i++, sd = -sd) {
            t0 = Now;
            d = Rnd(1.6, 3.4);
            while (Idle(it) && Now - t0 < d) {
              float k = Ease((float)(Now - t0) / 0.4f) * (1 - Ease((float)(Now - t0 - d + 0.4) / 0.4f));
              it.oy = up + 1.7f * k;
              P.a0 = P.a1 = Lerp(0.35f, 0.95f, k);
              P.f0 = P.f1 = 2;
              P.lean = 8 * k * sd * dir;
              P.lx = sd * 0.9f * k;
              P.ly = 0.35f * k;
              yield return null;
            }
          }
          break;
        }
      case "peek":
        P.eyes = null;
        P.q = 0.05f;
        d = Rnd(1.6, 4);
        while (Idle(it) && Now - t0 < d) {
          LookCursor(false);
          P.turn = 0;
          yield return null;
        }
        if (Idle(it) && Chance(0.3)) {
          HouseSay("toy.keep.peek", 90);
          yield return Linger(it, 1.8f, true);
        }
        break;
      case "wave":
        {
          Buddy o = K.Sees(this);
          if (o == null) break;
          int sd = o.X > X ? 1 : -1;
          dir = sd;
          P.turn = 22;
          P.eyes = "happy";
          P.lx = sd * 0.8f;
          yield return Linger(it, 0.35f, true);
          bool said = Chance(0.35);
          if (said) HouseSay("toy.house.wave", 60);
          t0 = Now;
          bool told = false;
          while (Idle(it) && Now - t0 < 1.5) {
            float e = (float)(Now - t0);
            P.a1 = 2.1f + 0.45f * Sin2(e * 13);
            P.f1 = 1.4f;
            it.oy = up + 0.8f * Ease(e * 4);
            if (!told && e > 0.7f) {
              told = true;
              if (o.Free && !o.Asleep && o.bub == null && K.duo == null && !K.HandOn(o)) {
                K.MyTurn(o);
                o.Over("boxwave", o.HouseWaves(this));
                K.MyTurn(this);
              }
            }
            yield return null;
          }
          P.a1 = 0.35f;
          yield return Linger(it, said ? 1.2f : 0.7f, true);
          break;
        }
      case "yawn":
        P.eyes = "closed";
        P.mouth = "o";
        P.lean = -4;
        while (Idle(it) && Now - t0 < 1.3) {
          float k = Sin2(Math.PI * (Now - t0) / 1.3);
          P.q = 0.12f * k;
          P.a0 = P.a1 = 0.35f + 1.7f * k;
          yield return null;
        }
        P.mouth = null;
        P.lean = 0;
        P.eyes = "sleepy";
        yield return Linger(it, 0.7f, true);
        break;
      case "hum":
        {
          double nn = Now;
          d = Rnd(4, 8);
          P.eyes = "closed";
          while (Idle(it) && Now - t0 < d) {
            float e = (float)(Now - t0);
            P.lean = 5 * Sin2(e * 2.7);
            P.q = 0.03f * Sin2(e * 5.4);
            P.mouth = Sin2(e * 5.4) > 0.5f ? "o" : null;
            if (Now > nn && bub == null) {
              nn = Now + 1.3;
              Bx.Notes(it, 1, "#8FC7FF");
            }
            yield return null;
          }
          break;
        }
      case "turn":
        P.eyes = "sleepy";
        d = Rnd(0.9, 1.5);
        while (Idle(it) && Now - t0 < d) {
          float e = (float)(Now - t0);
          P.bx = 0.7f * Sin2(e * 15) * (1 - e / (float)d);
          P.lean = 4 * Sin2(e * 8);
          it.oy = up + 0.7f * Math.Abs(Sin2(e * 8));
          yield return null;
        }
        q.v -= 4;
        P.eyes = "closed";
        yield return Linger(it, 0.5f, true);
        break;
      case "tap":
        P.eyes = "happy";
        d = Rnd(2.2, 4);
        while (Idle(it) && Now - t0 < d) {
          float e = (float)(Now - t0);
          int b = (int)(e * 6);
          bool rest = b % 8 > 5;
          P.a0 = b % 2 == 0 && !rest ? 1.25f : 0.8f;
          P.a1 = b % 2 == 1 && !rest ? 1.25f : 0.8f;
          P.f0 = P.f1 = 2;
          P.lean = 2.5f * Sin2(e * 9.4);
          yield return null;
        }
        break;
      // down until only his eyes are over the rim, and there he stays for a while
      case "sink":
        {
          d = Rnd(6, 16);
          P.eyes = null;
          while (Idle(it) && Now - t0 < d && !knocked) {
            float e = (float)(Now - t0), k = Ease(e / 0.9f) * (1 - Ease((e - (float)d + 0.7f) / 0.7f));
            it.oy = Lerp(up, 0.6f, k);
            P.loaf = k > 0.35f ? 1 : 0;
            P.dangle = 1 - P.loaf;
            P.a0 = P.a1 = 0.35f * (1 - k);
            P.lx = 0.8f * Sin2(e * 0.9);
            P.lid = e % 5 > 3.6f ? 0.5f : 0.15f;
            yield return null;
          }
          break;
        }
      default:
        P.eyes = null;
        LookCursor(false);
        yield return Linger(it, 0.5f, true);
        HouseSay("toy.keep.peek", 0);
        yield return Linger(it, 2.4f, true);
        break;
    }
    if (Stay(it)) HouseFace();
  }
  // the mouse! Down he goes, waits until it is gone, and then comes up again very slowly
  IEnumerator HouseDuck(ToyItem it) {
    float up = it.oy;
    HouseFace();
    P.eyes = "big";
    q.v += 3;
    yield return Linger(it, 0.12f, false);
    double t0 = Now, gone = Now;
    while (Stay(it) && Now - t0 < 7) {
      float k = Ease((float)(Now - t0) / 0.22f);
      it.oy = Lerp(up, -3.4f, k);
      P.loaf = k > 0.3f ? 1 : 0;
      P.dangle = 1 - P.loaf;
      P.q = -0.2f * k;
      P.a0 = P.a1 = 0;
      if (MouseBy(it)) gone = Now;
      if (Now - gone > 1.4 && Now - t0 > 1.8) break;
      yield return null;
    }
    if (!Stay(it)) yield break;
    t0 = Now;
    P.eyes = null;
    P.q = 0;
    float T = Rnd(1.6, 3);
    while (Stay(it) && Now - t0 < T) {
      it.oy = Lerp(-3.4f, 0.8f, Ease((float)((Now - t0) / T)));
      LookCursor(false);
      P.turn = 0;
      P.loaf = 1;
      P.dangle = 0;
      yield return null;
    }
    if (!Stay(it)) yield break;
    yield return Linger(it, 0.6f, false);
    if (Chance(0.4)) HouseSay("toy.house.duck", 45);
    t0 = Now;
    while (Stay(it) && Now - t0 < 0.5) {
      it.oy = Lerp(0.8f, SITIN + 0.75f, Ease((float)((Now - t0) / 0.5)));
      if (Now - t0 > 0.2) {
        P.loaf = 0;
        P.dangle = 1;
      }
      yield return null;
    }
    if (Stay(it)) {
      yield return Linger(it, 0.8f, false);
      HouseFace();
    }
  }
  // the other one waves back from where he is
  public IEnumerator HouseWaves(Buddy h) {
    if (!Low3) dir = h.X > X ? 1 : -1;
    P.lx = (h.X > X ? 1 : -1) * 0.8f;
    P.eyes = "happy";
    yield return 0.3f;
    if (!Full) {
      double t0 = Now;
      while (Now - t0 < 1.1) {
        P.a1 = 1.9f + 0.45f * Sin2((Now - t0) * 13);
        yield return null;
      }
      P.a1 = 0;
    } else yield return 0.9f;
    P.eyes = null;
    P.lx = 0;
  }

  // ---------- somebody at the door ----------
  public IEnumerator BoxKnock(Buddy h, ToyItem it) {
    yield return StandUp();
    int sd = X < it.b.x ? -1 : 1;
    float to = it.b.x + sd * (it.Half + 8 * u);
    if (to < SurfMin() || to > SurfMax()) {
      sd = -sd;
      to = it.b.x + sd * (it.Half + 8 * u);
      if (to < SurfMin() || to > SurfMax()) yield break;
    }
    yield return Go(to, "walk");
    if (!Stands || !h.On(it) || !h.Is("house") || Math.Abs(it.b.x - X) - it.Half > 12 * u) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 44;
    EyesOn(it);
    yield return 0.35f;
    for (int i = 0; i < 3 && h.On(it); i++) {
      P.a1 = 1.15f;
      P.f1 = 1.8f;
      P.lean = 3;
      yield return 0.11f;
      P.a1 = 0.8f;
      P.f1 = 3.4f;
      P.lean = 7;
      h.q.v -= 1.6f;
      K.Dust(it.b.x - dir * it.Half, it.b.y, 1, s);
      yield return 0.13f;
    }
    P.lean = 0;
    P.a1 = P.f1 = 0;
    if (!h.On(it)) yield break;
    SayV("toy.house.knock");
    yield return 1.9f;
    h.knocked = true;
    double t0 = Now;
    while (h.On(it) && Now - t0 < 3.6) {
      P.lx = dir * 0.7f;
      P.ly = 0;
      P.turn = 38;
      yield return null;
    }
    P.eyes = who == 1 ? "happy" : null;
    if (h.On(it) && Chance(0.6)) {
      SayV("toy.house.knock2");
      yield return 2.2f;
    }
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  IEnumerator HouseAnswer(ToyItem it) {
    // nobody at home
    Buddy o = K.Other(this);
    int sd = o.X > X ? 1 : -1;
    float up = SITIN + 0.75f;
    double t0 = Now;
    HouseFace();
    if (Chance(0.3)) {
      P.eyes = "big";
      while (Stay(it) && Now - t0 < 2.8) {
        float k = Ease((float)(Now - t0) / 0.3f);
        it.oy = Lerp(up, -3.0f, k);
        P.loaf = k > 0.3f ? 1 : 0;
        P.dangle = 1 - P.loaf;
        P.q = -0.2f * k;
        P.a0 = P.a1 = 0;
        if (Now - t0 > 0.6 && bub == null && Now - houseSaid > 3) {
          houseSaid = Now;
          SayV("toy.house.nobody");
        }
        yield return null;
      }
      if (Stay(it)) HouseFace();
      yield break;
    }
    dir = sd;
    P.turn = 24;
    P.eyes = "big";
    q.v += 4;
    P.lx = sd * 0.8f;
    yield return Linger(it, 0.25f, false);
    P.eyes = who == 1 ? "happy" : "sleepy";
    houseSaid = Now;
    SayV("toy.house.who");
    while (Stay(it) && Now - t0 < 3) {
      it.oy = up + 1.5f * Ease((float)(Now - t0) * 3);
      P.a0 = P.a1 = 0.95f;
      P.f0 = P.f1 = 2;
      yield return null;
    }
    if (Stay(it)) HouseFace();
  }
}
