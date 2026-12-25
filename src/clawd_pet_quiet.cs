// Clawd the desktop pet: the long quiet things he does sitting down. A cup of cocoa, a cookie, a book, soap bubbles,
// the telescope, the laptop, a song on the guitar, a letter, an
// ice cream, the snow globe, a map, popcorn, a phone call, an apple, the drum, a lantern at night. Each has a beginning (he
// reaches behind him and there it is), several beats with pauses in between, and an end where he puts it away.
// In his own seat he does not get up for them (Stays). Clicks and strokes go on top (Over) and the act carries on afterwards.
// What he says is in clawd_pet_actlines.cs. The things themselves are drawn in clawd_pet_gear.cs and clawd_pet_things.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // ================= small steps they share =================
  // one paw behind him: something is there
  IEnumerator Reach() {
    P.lx = -0.8f * dir;
    P.ly = 0.5f;
    P.a1 = -0.6f;
    P.f1 = -1;
    P.lean = -5;
    yield return 0.55f;
    P.lean = 1;
    P.lx = P.ly = 0;
    q.v += 1.5f;
    yield return 0.1f;
    P.a1 = P.f1 = 0;
    P.lean = 0;
  }
  IEnumerator Take(string it, float x, float y) {
    yield return Reach();
    P.h1 = it;
    yield return Hold(x, y, 0.6);
  }
  IEnumerator Stow() {
    P.on0 = P.on1 = P.front = false;
    P.lx = -0.7f * dir;
    P.ly = 0.5f;
    P.a1 = 0.5f;
    P.f1 = 1;
    P.lean = -4;
    yield return 0.2f;
    P.a1 = -0.6f;
    P.f1 = -1;
    yield return 0.3f;
    P.h1 = P.h0 = null;
    yield return 0.25f;
    P.a1 = P.f1 = 0;
    P.lean = 0;
    P.lx = P.ly = 0;
    yield return 0.25f;
  }
  // keeps the front paw at a spot on his body
  IEnumerator Hold(float x, float y, double sec) {
    double t0 = Now;
    do {
      HandTo(x, y);
      yield return null;
    } while (Now - t0 < sec);
  }
  // both paws
  IEnumerator Hold2(float x, float y, float gap, double sec) {
    double t0 = Now;
    do {
      HandsTo(x, y, gap);
      yield return null;
    } while (Now - t0 < sec);
  }
  // a while with nothing new: the thing stays in his paw, his eyes wander, follow the mouse or the other one
  IEnumerator Linger(float x, float y, double sec) {
    double end = Now + sec, look = 0;
    int what = 0;
    float ph = Rnd(0, 6);
    while (Now < end) {
      HandTo(x, y);
      Buddy o = K.Sees(this);
      if (Now > look) {
        look = Now + Rnd(1.4, 5);
        what = K.Showing(o) && Chance(0.7) ? 2 : Fresh && Chance(0.45) ? 1 : 0;
        if (what == 0) {
          if (Chance(0.35)) P.lx = P.ly = 0;
          else {
            P.lx = Rnd(-0.9, 0.9);
            P.ly = Rnd(-0.6, 0.5);
          }
        }
      }
      if (what == 1 && Fresh) LookCursor(false);
      else if (what == 2 && o != null) LookAt(o.Centre.x, o.Centre.y, false);
      P.lean = 1.3f * Sin2(Now * 1.1 + ph);
      yield return null;
    }
    P.lean = 0;
    P.lx = P.ly = 0;
  }
  // both paws around it, eyes shut
  IEnumerator Both(float x, float y, float gap, double sec) {
    double t0 = Now;
    while (Now - t0 < sec) {
      HandsTo(x, y, gap);
      P.lean = 1.2f * Sin2(Now * 1.3);
      P.eyes = Now - t0 > 0.6 && Now - t0 < sec - 0.6 ? "closed" : null;
      yield return null;
    }
    P.on0 = false;
    P.lean = 0;
    P.eyes = null;
  }
  // blows on something hot
  IEnumerator Blow(float x, float y) {
    P.q = 0.06f;
    P.lean = -2;
    yield return Hold(x, y, 0.5);
    P.mouth = "o";
    P.q = -0.05f;
    P.lean = 4;
    for (int i = 0; i < 3; i++) {
      V h = Hand(1);
      PFx f = K.Fx("puff", h.x + dir * 1.5f * u, h.y - 4 * u);
      f.vx = dir * Rnd(30, 60) * s;
      f.vy = -12 * s;
      f.life = 0.5f;
      f.size = 0.3f;
      yield return Hold(x, y, 0.24);
    }
    P.mouth = null;
    P.q = 0;
    P.lean = 0;
    yield return Hold(x, y, 0.4);
  }
  // pats his belly
  IEnumerator Pat() {
    yield return For(1.0, delegate(float k) { HandTo(4.6f, 0.4f + 0.7f * Sin2(k * 25)); });
    P.on1 = P.front = false;
  }
  void Crumbs(int n, string col) {
    V m = OnBody(6, -3);
    for (int j = 0; j < n; j++) {
      PFx f = K.Fx("crumb", m.x, m.y);
      f.vx = Rnd(-30, 40) * dir * s;
      f.vy = -Rnd(20, 60) * s;
      f.g = 420 * s;
      f.life = 0.8f;
      f.floor = Y - 2;
      f.col = Ink.H(col);
    }
  }
  void Note(float dx) {
    V h = Head;
    PFx f = K.Fx("note", h.x + (dx + Rnd(-10, 10)) * s, h.y - 2 * s);
    f.vx = Rnd(-12, 12) * s;
    f.vy = -Rnd(22, 38) * s;
    f.life = 1.6f;
    f.col = Ink.H(new string[] { "#FFD25A", "#FF8FB1", "#8CE0FF" }[rnd.Next(3)]);
  }

  // ================= eating and drinking =================
  // first = what he says after the first sip, when he comes in from the cold
  public IEnumerator Cocoa(string first) {
    yield return SitDown(false);
    P.turn = 26;
    yield return Take("cup", 7.2f, -1.6f);
    if (first == null && Chance(0.6)) SayV("cocoa.start", 2);
    yield return Linger(7.2f, -1.6f, Rnd(1.5, 3));
    int blow = rnd.Next(4), n = rnd.Next(4, 9);
    bool said = false;
    for (int i = 0; i < blow; i++) yield return Blow(5.4f, -2.3f);
    for (int i = 0; i < n; i++) {
      bool last = i == n - 1;
      yield return Hold(4.6f, -2.7f, 0.35);
      P.eyes = "closed";
      P.lean = -7;
      P.amt = 1;
      yield return Hold(4.4f, -3.2f, last ? 2.0 : Rnd(0.8, 1.4));
      P.amt = 0;
      P.lean = 0;
      yield return Hold(7.2f, -1.6f, 0.25);
      if (i == 0 && blow == 0) {
        P.eyes = "strain";
        P.mouth = "tongue";
        q.v += 4;
        SayV("cocoa.hot");
        yield return Hold(7.2f, -1.6f, 1.5);
        P.mouth = null;
        P.eyes = null;
        yield return Blow(5.4f, -2.3f);
        yield return Blow(5.4f, -2.3f);
        continue;
      }
      P.eyes = "happy";
      if (!said) {
        said = true;
        if (first != null) Say(first, 2);
        else SayV("cocoa.first", 2);
      } else if (Chance(0.22)) SayV("cocoa.more", 2);
      yield return Hold(7.2f, -1.6f, Rnd(0.8, 1.4));
      P.eyes = null;
      if (last) break;
      if (Chance(0.3)) yield return Both(6.2f, -1.4f, 3.2f, Rnd(3, 7));
      else yield return Linger(7.2f, -1.6f, Rnd(5, 15));
    }
    P.lx = 0.5f * dir;
    P.ly = 0.9f;
    P.lean = 5;
    yield return Hold(6.2f, -1.4f, 1.3);
    SayV("cocoa.end", 2);
    yield return Hold(6.2f, -1.4f, 1.8);
    P.lean = 0;
    P.lx = P.ly = 0;
    yield return Stow();
    P.eyes = "happy";
    yield return Pat();
    yield return 0.6f;
    P.eyes = null;
    yield return StandUp();
  }
  public IEnumerator Cookie() {
    yield return SitDown(false);
    P.turn = 24;
    P.amt = 1;
    yield return Take("cookie", 8, -3.4f);
    P.eyes = "star";
    SayV("cookie.start", 2);
    yield return For(1.8, delegate(float k) {
      HandTo(8 + 0.6f * Sin2(k * 9), -4.2f + 0.5f * Sin2(k * 13));
      P.lx = 0.6f * dir;
    });
    P.eyes = null;
    yield return Linger(8, -3.2f, Rnd(1, 3));
    for (int i = 0; i < 5; i++) {
      P.eyes = "happy";
      yield return Hold(5.2f, -2.8f, 0.18);
      P.lean = 5;
      q.v -= 2;
      P.amt = 1 - (i + 1) * 0.18f;
      Crumbs(5, "#C68A4C");
      P.mouth = "open";
      yield return 0.12f;
      P.lean = 0;
      P.mouth = "chew";
      yield return Hold(7.4f, -2.2f, Rnd(1.6, 3.2));
      P.mouth = null;
      P.eyes = null;
      if (i == 1 || i == 3 && Chance(0.4)) SayV("cookie.mid", 2);
      yield return Linger(7.6f, -2.0f, i == 4 ? 0.8 : Rnd(2, 7));
    }
    yield return Hold(5.0f, -3.0f, 0.2);
    P.h1 = null;
    P.on1 = P.front = false;
    P.mouth = "chew";
    yield return 1.6f;
    P.mouth = null;
    P.ly = 0.9f;
    yield return 0.6f;
    yield return For(1.4, delegate(float k) { HandTo(5 + 1.5f * Sin2(k * 16), 0.6f); });
    P.on1 = P.front = false;
    P.ly = 0;
    if (Chance(0.45)) {
      q.v += 3;
      P.eyes = "big";
      SayV("burp");
      yield return 1.8f;
      P.eyes = null;
    } else {
      P.eyes = "happy";
      SayV("cookie.end", 2);
      yield return Pat();
      yield return 1;
      P.eyes = null;
    }
    yield return StandUp();
  }
  public IEnumerator Apple() {
    yield return SitDown(false);
    P.turn = 24;
    P.amt = 1;
    yield return Take("apple", 7.6f, -2.4f);
    if (Chance(0.6)) SayV("apple.start", 2);
    yield return Linger(7.6f, -2.6f, Rnd(1.2, 2.5));
    yield return For(1.8, delegate(float k) { HandTo(5.2f, -0.4f + 0.6f * Sin2(k * 34)); });
    yield return Hold(8, -4.2f, 0.3);
    V sp = Hand(1);
    K.Spark(sp.x, sp.y - 3 * u, 3, Color.White);
    P.lx = 0.6f * dir;
    P.ly = -0.4f;
    yield return Hold(8, -4.2f, 1.1);
    P.lx = P.ly = 0;
    bool worm = false;
    for (int i = 0; i < 6; i++) {
      yield return Hold(5.0f, -2.8f, 0.2);
      P.lean = 6;
      q.v -= 2.5f;
      P.mouth = "open";
      P.amt = 1 - (i + 1) / 7f;
      Crumbs(4, "#FFF0CC");
      yield return 0.14f;
      P.lean = 0;
      P.mouth = "chew";
      P.eyes = "happy";
      yield return Hold(7.4f, -2.0f, Rnd(1.6, 3.4));
      P.mouth = null;
      P.eyes = null;
      if (!worm && i == 2 && Chance(0.3)) {
        worm = true;
        P.eyes = "big";
        P.lx = 0.8f * dir;
        q.v += 3;
        yield return Hold(8, -2.6f, 0.9);
        SayV("apple.worm");
        yield return Hold(8, -2.6f, 2.4);
        P.eyes = null;
        yield return For(1.4, delegate(float k) {
          HandTo(8, -2.4f);
          P.lean = 4 * Sin2(k * 9);
        });
        P.lean = 0;
      } else if (i == 3 && Chance(0.5)) SayV("apple.mid", 2);
      yield return Linger(7.6f, -2.0f, Rnd(1.5, 6));
    }
    P.amt = 0.1f;
    yield return Hold(7.8f, -3.0f, 1.4);
    SayV("apple.end", 2);
    yield return Hold(7.8f, -3.0f, 1.8);
    yield return Stow();
    P.eyes = "happy";
    yield return Pat();
    yield return 0.5f;
    P.eyes = null;
    yield return StandUp();
  }
  public IEnumerator IceCream() {
    yield return SitDown(false);
    P.turn = 26;
    P.amt = 1;
    yield return Take("icecream", 7.6f, -1.2f);
    P.eyes = "star";
    if (Chance(0.8)) SayV("ice.start");
    yield return Hold(7.6f, -1.6f, 1.6);
    P.eyes = null;
    int n = rnd.Next(11, 16), freeze = Chance(0.6) ? rnd.Next(4, 8) : -1;
    for (int i = 0; i < n; i++) {
      float a0 = 1 - 0.76f * i / n, a1 = 1 - 0.76f * (i + 1) / n, up = -2.4f + 3.2f * i / n;
      yield return Hold(5.6f, up + 1.2f, 0.22);
      P.eyes = "happy";
      P.mouth = "tongue";
      P.lean = 5;
      yield return For(Rnd(0.5, 0.9), delegate(float k) {
        HandTo(5.4f, up + 1.0f - 1.2f * k);
        P.amt = Lerp(a0, a1, k);
      });
      P.lean = 0;
      P.mouth = "chew";
      yield return Hold(7.4f, -0.8f, Rnd(0.5, 1.1));
      P.mouth = null;
      P.eyes = null;
      if (Chance(0.3)) {
        V h = Hand(1);
        PFx f = K.Fx("drop", h.x + dir * 2 * u, h.y - 2 * u);
        f.g = 420 * s;
        f.life = 0.7f;
        f.floor = Y - 2;
        f.col = Ink.H(i < n / 3 ? "#8A5532" : i < 2 * n / 3 ? "#FFF0D0" : "#FF9DBC");
      }
      if (i == freeze) {
        P.eyes = "strain";
        P.a0 = 1.9f;
        q.v -= 3;
        SayV("ice.freeze");
        yield return For(2.2, delegate(float k) {
          HandTo(7.6f, -0.6f);
          P.bx = 0.35f * Sin2(k * 90) * (1 - k);
          P.q = -0.08f * (1 - k);
        });
        P.a0 = 0;
        P.bx = P.q = 0;
        P.eyes = null;
        yield return Linger(7.6f, -0.8f, Rnd(3, 6));
      } else if (i == n / 2) {
        SayV("ice.mid", 2);
        yield return Linger(7.6f, -0.8f, Rnd(3, 6));
      } else yield return Linger(7.6f, -0.8f, Rnd(0.8, 3.6));
    }
    for (int i = 0; i < 3; i++) {
      yield return Hold(5.2f, -1.4f, 0.2);
      P.mouth = "open";
      P.amt = 0.24f * (1 - (i + 1) / 3f);
      q.v -= 2;
      Crumbs(5, "#DDA45C");
      yield return 0.12f;
      P.mouth = "chew";
      P.eyes = "happy";
      yield return Hold(7, -0.6f, Rnd(0.9, 1.7));
    }
    P.h1 = null;
    P.on1 = P.front = false;
    P.mouth = "tongue";
    yield return 0.8f;
    P.mouth = null;
    SayV("ice.end");
    yield return Pat();
    yield return 1;
    P.eyes = null;
    yield return StandUp();
  }
  // sits there and watches the screen like a film
  public IEnumerator Popcorn() {
    yield return SitDown(false);
    P.turn = 24;
    P.amt = 1;
    yield return Take("popcorn", 7.4f, 0.4f);
    SayV("popcorn.start", 2);
    yield return Linger(7.4f, 0.4f, Rnd(2, 4));
    int n = rnd.Next(12, 20);
    bool said = false;
    for (int i = 0; i < n; i++) {
      P.amt = 1 - i / (float)n;
      bool high = Chance(0.3), miss = high && Chance(0.3);
      V h = Hand(1), to = miss ? Head : OnBody(6.4f, -3);
      float x0 = h.x, y0 = h.y - 6 * u, up = (high ? 34 : 10) * s, g = 620 * s, v0 =
          (float)Math.Sqrt(2 * g * (up + Math.Max(0, y0 - to.y))), T =
          (v0 + (float)Math.Sqrt(Math.Max(0, v0 * v0 - 2 * g * (y0 - to.y)))) / g;
      PFx c = K.Fx("crumb", x0, y0);
      c.vx = (to.x - x0) / T;
      c.vy = -v0;
      c.g = g;
      c.life = T;
      c.size = 2;
      c.col = Ink.H("#FFF0C2");
      q.v += 1;
      double t0 = Now;
      while (Now - t0 < T) {
        HandTo(7.4f, 0.4f);
        if (high) {
          P.ly = -1;
          P.lean = -5;
        }
        P.mouth = Now - t0 > T * 0.4 ? "open" : null;
        yield return null;
      }
      P.ly = 0;
      P.lean = 0;
      if (miss) {
        P.mouth = null;
        P.eyes = "closed";
        q.v -= 3;
        Crumbs(1, "#FFF0C2");
        yield return Hold(7.4f, 0.4f, 0.5);
        P.eyes = null;
        SayV("popcorn.miss", 2);
      } else {
        P.mouth = "chew";
        if (high) P.eyes = "happy";
        yield return Hold(7.4f, 0.4f, Rnd(0.8, 1.6));
        P.mouth = null;
        P.eyes = null;
      }
      if (!said && i > n / 2) {
        said = true;
        SayV("popcorn.mid", 2);
      }
      yield return Linger(7.4f, 0.4f, Rnd(1.6, 7));
    }
    P.amt = 0;
    P.lx = 0.5f * dir;
    P.ly = 0.9f;
    P.lean = 5;
    yield return Hold(6.4f, 0, 1.4);
    SayV("popcorn.end", 2);
    yield return Hold(6.4f, 0, 1.8);
    P.lean = 0;
    P.lx = P.ly = 0;
    yield return Stow();
    yield return StandUp();
  }

  // ================= reading, writing, looking =================
  public IEnumerator Book() {
    yield return SitDown(false);
    P.turn = 20;
    P.amt = 0;
    yield return Take("book", 9.0f, -1);
    P.ly = 0.7f;
    yield return For(0.6, delegate(float k) {
      P.amt = k;
      HandTo(9.6f, -0.4f);
    });
    if (Chance(0.6)) SayV("book.start", 2);
    int n = rnd.Next(12, 26), react = 0;
    bool nap = false;
    for (int i = 0; i < n; i++) {
      double t0 = Now;
      float d = Rnd(2.6, 6.2), sp = Rnd(0.5, 0.85);
      while (Now - t0 < d) {
        P.lx = 0.1f + 0.9f * (float)(((Now - t0) * sp) % 1);
        P.ly = 0.8f;
        P.lean = 2;
        HandTo(9.6f, -0.4f);
        yield return null;
      }
      if (react < 4 && i > 1 && Chance(0.2)) {
        react++;
        bool fun = Chance(0.5);
        P.eyes = fun ? "happy" : "big";
        q.v += 2;
        SayV(fun ? "book.fun" : "book.oh", 2);
        yield return For(fun ? 1.6 : 1.3, delegate(float k) {
          HandTo(9.6f, -0.4f);
          if (fun) P.q = 0.04f * Sin2(k * 44) * (1 - k);
        });
        P.q = 0;
        P.eyes = null;
      }
      // nods off over it
      else if (!nap && i > n / 2 && Chance(K.Night ? 0.2 : 0.06)) {
        nap = true;
        P.eyes = "sleepy";
        yield return For(2.2, delegate(float k) {
          P.lean = 2 + 7 * k;
          HandTo(9.4f, -0.4f + 1.6f * k);
        });
        P.eyes = "sleep";
        double e = Now + Rnd(5, 11), z = Now;
        while (Now < e) {
          HandTo(9.4f, 1.2f);
          P.q = -0.05f + 0.03f * Sin2(Now * 1.6);
          if (Now > z) {
            z = Now + 2;
            V h = OnBody(6, -9);
            K.Zed(this, h.x, h.y);
          }
          yield return null;
        }
        P.q = 0;
        P.lean = 0;
        P.eyes = "big";
        q.v += 5;
        yield return Hold(9.6f, -0.4f, 0.9);
        P.eyes = null;
        SayV("book.nap", 2);
        yield return Hold(9.6f, -0.4f, 1.2);
      } else if (Chance(0.12)) {
        P.lean = 0;
        yield return Linger(9.4f, -0.2f, Rnd(2, 5));
      }
      yield return For(0.26, delegate(float k) {
        P.amt = 1 - 0.55f * Sin2(k * Math.PI);
        HandTo(9.6f, -0.4f + 0.8f * Sin2(k * Math.PI));
      });
    }
    P.lean = 0;
    P.lx = P.ly = 0;
    yield return For(0.4, delegate(float k) {
      P.amt = 1 - k;
      HandTo(9.4f, -0.6f);
    });
    P.eyes = n > 20 ? "love" : "happy";
    SayV(n > 20 ? "book.end" : "book.mark", 2);
    yield return Hold(9.2f, -0.8f, 2);
    P.eyes = null;
    yield return Stow();
    yield return StandUp();
  }
  // writes to somebody, with much thinking in between
  public IEnumerator Letter() {
    yield return SitDown(false);
    P.turn = 16;
    P.amt = 0;
    Things.writing = false;
    yield return Take("letter", 8.2f, -0.6f);
    SayV("letter.start", 2);
    yield return Hold(8.2f, -0.6f, 1.6);
    bool cross = false;
    for (int i = 0; i < 5; i++) {
      P.ly = -0.9f;
      P.lx = Rnd(-0.6, 0.6);
      P.lean = -2;
      yield return Hold(8.2f, -0.6f, Rnd(1.6, 5));
      if (i > 0 && Chance(0.4)) {
        P.mouth = "chew";
        yield return Hold(5.6f, -2.0f, Rnd(1.4, 2.6));
        P.mouth = null;
      }
      P.lean = 3;
      P.ly = 0.8f;
      float d = Rnd(3.5, 7);
      int l = i;
      Things.writing = true;
      yield return For(d, delegate(float k) {
        P.amt = (l + k) / 5f;
        P.lx = -0.5f + k;
        HandTo(8.2f + 0.25f * Sin2(k * d * 21), -0.6f);
      });
      Things.writing = false;
      if (i == 1 || i == 3) SayV("letter.write", 2);
      // no, that is no good
      if (!cross && i > 0 && i < 4 && Chance(0.3)) {
        cross = true;
        P.eyes = "grumpy";
        yield return Hold(8.2f, -0.6f, 0.8);
        Things.writing = true;
        yield return For(1.4, delegate(float k) {
          P.amt = (l + 1 - k) / 5f;
          HandTo(8.2f + 0.5f * Sin2(k * 60), -0.6f);
          P.bx = 0.2f * Sin2(k * 60);
        });
        Things.writing = false;
        P.bx = 0;
        SayV("letter.no", 2);
        P.eyes = null;
        yield return Hold(8.2f, -0.6f, 1.4);
        i--;
      }
    }
    P.lean = -4;
    P.eyes = null;
    yield return For(3.4, delegate(float k) {
      HandTo(9.2f, -1.6f);
      P.ly = 0.2f + 0.6f * k;
      P.lx = -0.6f + 1.2f * ((k * 4) % 1);
    });
    P.lean = 0;
    P.lx = P.ly = 0;
    P.eyes = "happy";
    SayV("letter.end");
    yield return Hold(8.6f, -1.2f, 2.4);
    P.eyes = null;
    snapNote = ToyBox.Gallery.NoteRows(rnd.Next(100000));
    P.h1 = "note";
    V h = Hand(1);
    Work w = Bx.gal.Make(this, "letter", "", snapNote, 0, h.x, h.y, 1);
    Bx.gal.Take(w, this, "proxy");
    q.v += 2;
    yield return Hold(7.6f, -1.4f, 1.2);
    yield return HangUp(w);
    DryArms();
    snapNote = null;
    yield return StandUp();
  }
  IEnumerator ReadMap(float sec) {
    double t0 = Now, nx = 0;
    float lx = 0, ly = 0.6f;
    while (Now - t0 < sec) {
      if (Now > nx) {
        nx = Now + Rnd(0.5, 1.3);
        lx = Rnd(-0.6, 0.8);
        ly = Rnd(0.2, 1);
      }
      P.lx = lx;
      P.ly = ly;
      P.lean = 3 + 1.2f * Sin2(Now * 1.2);
      HandsTo(7.4f, -1.0f, 5);
      yield return null;
    }
    P.lx = P.ly = 0;
    P.lean = 0;
  }
  // unfolds it, reads it, turns it the right way up, finds something, and then it will not fold again
  public IEnumerator MapAct() {
    yield return SitDown(false);
    P.turn = 16;
    P.amt = 0.25f;
    yield return Take("map2", 7.4f, -1.0f);
    SayV("map.start", 2);
    yield return Hold(7.4f, -1.0f, 0.6);
    for (int i = 2; i <= 4; i++) {
      P.amt = i / 4f;
      q.v += 1.5f;
      yield return Hold2(7.4f, -1.0f, 5, 0.5);
    }
    yield return ReadMap(Rnd(5, 9));
    P.eyes = "big";
    yield return Hold2(7.4f, -1.2f, 5, 0.7);
    q.v += 3;
    P.h1 = "map";
    P.eyes = null;
    yield return Hold2(7.4f, -1.2f, 5, 0.6);
    SayV("map.turn", 2);
    yield return ReadMap(Rnd(7, 13));
    LookCursor(false);
    yield return Hold2(7.4f, -1.0f, 5, 1.6);
    P.ly = 0.9f;
    yield return Hold2(7.4f, -1.0f, 5, 1.2);
    P.ly = 0;
    P.eyes = "star";
    q.v += 4;
    SayV("map.found");
    yield return Hold2(7.4f, -1.0f, 5, 2.4);
    P.eyes = null;
    yield return ReadMap(Rnd(3, 6));
    for (int i = 0; i < 3; i++) {
      P.eyes = i == 2 ? "strain" : null;
      for (int j = 3; j >= (i == 2 ? 1 : 2 - i % 2); j--) {
        P.amt = j / 4f;
        q.v -= 1;
        yield return Hold2(7.2f, -0.8f, 4, 0.35);
      }
      if (i == 2) break;
      yield return Hold2(7.2f, -0.8f, 4, 0.5);
      P.amt = 1;
      q.v += 4;
      P.eyes = "big";
      yield return Hold2(7.4f, -1.0f, 5, 0.9);
    }
    SayV("map.fold", 2);
    yield return Hold2(7, -0.6f, 4, 1.6);
    P.eyes = null;
    P.on0 = false;
    yield return Stow();
    yield return StandUp();
  }
  // shakes the snow globe and watches the snow come down
  public IEnumerator Globe() {
    yield return SitDown(false);
    P.turn = 22;
    P.amt = 0;
    yield return Take("globe", 7.6f, -1.2f);
    if (Chance(0.7)) SayV("globe.start", 2);
    yield return Linger(7.6f, -1.2f, Rnd(1.5, 3));
    int n = rnd.Next(3, 6);
    for (int i = 0; i < n; i++) {
      P.eyes = "strain";
      yield return For(1.1, delegate(float k) {
        HandTo(7.6f + 0.9f * Sin2(k * 58), -1.4f);
        P.bx = 0.2f * Sin2(k * 58);
        P.amt = Math.Max(P.amt, k);
      });
      P.bx = 0;
      P.eyes = i % 2 == 0 ? "star" : null;
      float d = Rnd(9, 15), at = i == 0 || Chance(0.35) ? Rnd(0.25, 0.5) : 9;
      double t0 = Now;
      while (Now - t0 < d) {
        float k = (float)((Now - t0) / d);
        P.amt = 1 - k;
        HandTo(7.2f, -2.0f);
        P.lx = 0.6f * dir;
        P.ly = -0.1f + 0.7f * k;
        P.lean = 5 + 0.8f * Sin2(Now * 0.9);
        if (k > 0.25f) P.eyes = null;
        if (k > at) {
          at = 9;
          SayV("globe.look", 2);
        }
        yield return null;
      }
      P.lx = P.ly = 0;
      P.lean = 0;
      yield return Linger(7.6f, -1.2f, Rnd(1, 4));
    }
    P.eyes = "happy";
    SayV("globe.end", 2);
    yield return Both(7, -1.2f, 3.4f, 2.6);
    yield return Stow();
    yield return StandUp();
  }
  // looks at the stars. Only on a clear night (Fits)
  public IEnumerator Scope() {
    yield return SitDown(false);
    P.turn = 40;
    yield return Take("scope", 7.4f, -2.4f);
    if (Chance(0.6)) SayV("scope.start", 2);
    yield return Linger(7.4f, -2.4f, Rnd(1, 2));
    int n = rnd.Next(3, 6);
    bool star = false;
    for (int i = 0; i < n; i++) {
      P.ly = -1;
      P.eyes = "wink";
      float l0 = -5 - 4 * (i % 2), l1 = -11 + 4 * (i % 2), d = Rnd(4, 8);
      yield return For(d, delegate(float k) {
        P.lean = Lerp(l0, l1, Ease(k)) + 0.5f * Sin2(k * d * 2);
        HandTo(6.2f, -5.3f);
      });
      if (!star && i > 0 && Chance(0.3)) {
        star = true;
        V h = Head;
        PFx f = K.Fx("spark", h.x + dir * 40 * s, h.y - 60 * s);
        f.vx = -dir * 90 * s;
        f.vy = 34 * s;
        f.life = 0.8f;
        yield return Hold(6.2f, -5.3f, 0.6);
        P.eyes = "star";
        P.lean = -4;
        q.v += 4;
        yield return Hold(7.4f, -2.4f, 0.4);
        SayV("scope.star");
        yield return Hold(7.4f, -2.4f, 2.6);
        P.eyes = "closed";
        yield return Hold(7.4f, -2.4f, 1.8);
      } else {
        P.eyes = null;
        P.lean = -4;
        yield return Hold(7.4f, -2.8f, 0.4);
        if (i == 1 || Chance(0.35)) SayV("scope.look", 2);
        P.ly = -0.8f;
        P.lx = 0.5f * dir;
        yield return Hold(7.4f, -2.8f, Rnd(1.6, 3.4));
      }
      if (i == n / 2 && surf == "ground") {
        P.lean = 0;
        dir = -dir;
        yield return Hold(7.4f, -2.4f, 0.6);
      }
    }
    P.eyes = "happy";
    P.lean = 0;
    P.lx = P.ly = 0;
    SayV("scope.end", 2);
    yield return Hold(7.4f, -1.8f, 2);
    P.eyes = null;
    yield return Stow();
    yield return StandUp();
  }
  IEnumerator Blow2(float x, float y) {
    P.q = 0.07f;
    P.lean = -3;
    P.puff = true;
    yield return Hold(x, y, 0.6);
    P.puff = false;
    P.mouth = "o";
    P.q = -0.05f;
    P.lean = 6;
    yield return Hold(x, y, 0.5);
    P.mouth = null;
    P.q = 0;
    P.lean = 0;
  }
  // at night: lights a lantern, looks round with it, sits by its light for a while, blows it out
  public IEnumerator Lantern() {
    yield return SitDown(false);
    P.turn = 24;
    P.amt = 0;
    yield return Take("lantern", 8.2f, -5.4f);
    yield return Hold(8.2f, -5.4f, 0.7);
    for (int i = 0; i < 3; i++) {
      V h = Hand(1);
      K.Spark(h.x + dir * u, h.y + 5 * u, 2);
      q.v += 1;
      yield return Hold(8.2f, -5.4f, i == 2 ? 0.05 : 0.6);
    }
    yield return For(0.7, delegate(float k) {
      P.amt = Ease(k);
      HandTo(8.2f, -5.4f);
      P.ly = 0.5f;
    });
    P.eyes = "happy";
    SayV("lantern.on", 2);
    yield return Hold(8.2f, -5.4f, 1.8);
    P.eyes = null;
    int d0 = dir;
    for (int i = 0; i < 2; i++) {
      P.lean = 5;
      P.lx = dir;
      P.ly = -0.2f;
      P.eyes = "big";
      yield return Hold(8.4f, -6.4f, Rnd(1.6, 3));
      P.eyes = null;
      if (surf == "ground" && i == 0) {
        dir = -dir;
        yield return Hold(8.4f, -6.0f, 0.5);
      }
    }
    P.lean = 0;
    P.lx = 0;
    SayV("lantern.look", 2);
    yield return Hold(8.2f, -5.4f, 1.6);
    dir = d0;
    double end = Now + Rnd(24, 60), next = Now + Rnd(7, 14);
    while (Now < end) {
      yield return Linger(8.2f, -5.2f, Rnd(4, 9));
      P.ly = 0.5f;
      P.lx = 0.5f * dir;
      yield return Hold(8.2f, -5.2f, Rnd(2, 5));
      P.ly = P.lx = 0;
      if (Now > next) {
        next = Now + Rnd(16, 26);
        if (Chance(0.5)) {
          P.eyes = "sleepy";
          P.lean = 4;
          yield return Hold(8.2f, -5.0f, 2.4);
          P.lean = 0;
          P.eyes = null;
        } else SayV("lantern.mid", 2);
      }
    }
    P.eyes = null;
    yield return Blow2(8.0f, -4.6f);
    P.amt = 0;
    V w = Hand(1);
    for (int i = 0; i < 3; i++) {
      PFx f = K.Fx("smoke", w.x + dir * Rnd(-1, 1) * u, w.y + 2 * u);
      f.vy = -Rnd(12, 22) * s;
      f.life = Rnd(1, 1.8);
      f.size = 0.5f;
    }
    yield return Hold(8.2f, -5.2f, 0.8);
    SayV("lantern.end", 2);
    yield return Hold(8.2f, -5.2f, 1.6);
    yield return Stow();
    yield return StandUp();
  }
  // sits down with something from an earlier day and says what it was
  public IEnumerator RememberAct() {
    string[] m = Li.Remember(rnd, who);
    if (m == null) {
      yield return Idle(2);
      yield break;
    }
    yield return SitDown(surf == "win");
    P.turn = 18;
    string it = m[2];
    bool tr = Treasure.Get(it) != null;
    yield return Take(tr ? "t:" + it : "photo", 8.0f, -1.4f);
    yield return For(2.6, delegate(float k) {
      HandTo(8.0f + 0.5f * Sin2(k * 6), -1.6f);
      P.ly = 0.5f;
      P.lx = 0.6f * dir;
    });
    Say(m[0] + (who == 1 ? "!" : ""));
    Log("memory " + m[0] + " / " + m[1]);
    yield return Hold(8.0f, -1.6f, 3.4);
    LookCursor(false);
    yield return Hold(8.0f, -1.4f, 1.2);
    string b = m[1], about = "remember." + (b.StartsWith("#") ? "found" : m[2]);
    int many = int.Parse(m[3]);
    if (many > 1 && (m[2] == "pets" || m[2] == "climb")) about += "s";
    if (b.StartsWith("#")) b = "I kept it";
    P.eyes = "happy";
    P.blush = true;
    if (Voice.For(about) == null || !SayV(about, 0, many)) Say(b);
    yield return Hold(7.6f, -1.6f, 3);
    yield return Both(6.0f, -1.6f, 3, Rnd(3, 6));
    P.blush = false;
    P.eyes = null;
    yield return Linger(7.8f, -1.4f, Rnd(3, 7));
    Bump("memories");
    yield return Stow();
    yield return StandUp();
  }

  // ================= making something: bubbles, music, work =================
  public IEnumerator Bubbles() {
    yield return SitDown(false);
    P.turn = 34;
    yield return Take("wand", 7.8f, -1.4f);
    if (Chance(0.6)) SayV("bubbles.start", 2);
    yield return Hold(7.8f, -1.4f, 1.2);
    int rounds = rnd.Next(3, 6);
    for (int r = 0; r < rounds; r++) {
      bool big = r == rounds - 1 || Chance(0.2);
      int n = big ? 1 : rnd.Next(4, 8);
      P.q = 0.08f;
      P.lean = -3;
      yield return Hold(6.6f, -2.2f, 0.5);
      PFx b = null;
      // one big one, very slowly
      if (big) {
        P.mouth = "o";
        P.puff = true;
        V m = OnBody(9.5f, -3.4f);
        PFx z = K.Fx("bubble", m.x, m.y);
        b = z;
        z.life = 9;
        z.size = 0.3f;
        z.rot = Rnd(0, 6);
        yield return For(2.6, delegate(float k) {
          V w = OnBody(9 + 3 * k, -3.6f);
          z.x = w.x;
          z.y = w.y;
          z.vx = z.vy = 0;
          z.size = 0.3f + 2.3f * Ease(k);
          HandTo(6.6f, -2.2f);
          P.q = 0.08f - 0.14f * k;
          P.lean = -3 + 6 * k;
          P.eyes = k > 0.5f ? "strain" : null;
        });
        P.mouth = null;
        P.puff = false;
        P.eyes = "star";
        z.vx = dir * 20 * s;
        z.vy = -22 * s;
        z.life = (float)(Now - z.t0) + Rnd(2.6, 4);
      } else
        for (int i = 0; i < n; i++) {
          P.q = -0.04f;
          P.lean = 4;
          P.mouth = "o";
          V m = OnBody(9.5f, -3);
          PFx f = K.Fx("bubble", m.x, m.y);
          f.vx = dir * Rnd(18, 46) * s;
          f.vy = -Rnd(16, 40) * s;
          f.drag = 0.35f;
          f.life = Rnd(2, 3.8);
          f.size = Rnd(0.6, 1.5);
          f.rot = Rnd(0, 6);
          b = f;
          yield return Hold(6.6f, -2.2f, Rnd(0.22, 0.42));
          if (i % 3 == 2) {
            P.mouth = null;
            P.q = 0.07f;
            P.lean = -2;
            yield return Hold(6.6f, -2.2f, 0.5);
          }
        }
      P.mouth = null;
      P.q = P.lean = 0;
      double t0 = Now;
      bool look = !big && Chance(0.4);
      while (b != null && Now - b.t0 < b.life && Now - t0 < 5) {
        LookAt(b.x, b.y, false);
        HandTo(7.8f, -1.2f);
        if (look && Now - t0 > 0.8) {
          look = false;
          SayV("bubbles.look", 2);
        }
        yield return null;
      }
      if (big) {
        P.eyes = "big";
        q.v += 2;
        yield return Hold(7.8f, -1.2f, 0.5);
        SayV("bubbles.pop", 2);
        yield return Hold(7.8f, -1.2f, 1.4);
      }
      P.eyes = null;
      P.lx = P.ly = 0;
      yield return Linger(7.8f, -1.2f, Rnd(3, 9));
    }
    P.eyes = "happy";
    yield return Hold(7.8f, -1.2f, 0.8);
    yield return Stow();
    P.eyes = null;
    yield return StandUp();
  }
  void Strum(float force) {
    q.v -= force;
    Note(8);
  }
  // tunes the guitar, plays three or four verses, sings a line here and there
  public IEnumerator Song() {
    yield return SitDown(false);
    P.turn = 18;
    yield return Reach();
    P.prop = "guitar";
    q.v += 2;
    P.a0 = 1.0f;
    P.f0 = 2.4f;
    P.a1 = 0.5f;
    P.f1 = 2.2f;
    yield return 0.7f;
    int tune = rnd.Next(2, 5);
    for (int i = 0; i < tune; i++) {
      P.a1 = 0.75f;
      yield return 0.12f;
      P.a1 = 0.35f;
      Strum(1);
      P.lean = 5;
      P.eyes = i == tune - 1 ? "happy" : "strain";
      yield return Rnd(0.7, 1.3);
      P.a0 = 1.2f;
      yield return 0.2f;
      P.a0 = 1;
    }
    SayV("song.tune", 2);
    P.lean = 0;
    P.eyes = null;
    yield return 1.8f;
    int verses = rnd.Next(3, 5);
    for (int v = 0; v < verses; v++) {
      double t0 = Now, end = Now + Rnd(11, 19), note = 0, sing = Now + Rnd(1.5, 3);
      float rate = Rnd(1.5, 2.3);
      int last = -1;
      P.eyes = v % 2 == 0 ? "closed" : "happy";
      while (Now < end) {
        double b = K.MusicOn ? K.BeatCount(Now) + K.BeatPhase(Now) : (Now - t0) * rate;
        int n = (int)Math.Floor(b);
        if (n != last) {
          last = n;
          q.v -= 0.8f;
        }
        P.a1 = 0.35f + 0.45f * Math.Abs(Sin2(b * Math.PI));
        P.f1 = 2.3f;
        P.a0 = 1.0f + (n / 2 % 2 == 0 ? 0.18f : -0.1f);
        P.f0 = 2.4f;
        P.lean = 4.5f * Sin2(b * Math.PI / 2);
        P.bx = 0.3f * Sin2(b * Math.PI / 2);
        if (Now > note) {
          note = Now + Rnd(0.5, 1.1);
          Note(6);
        }
        if (Now > sing && Now < end - 2) {
          sing = Now + Rnd(5, 8);
          SayV("song.sing", 2);
        }
        yield return null;
      }
      P.lean = P.bx = 0;
      P.a1 = 0.4f;
      P.eyes = null;
      if (v == verses - 1) break;
      double w = Now + Rnd(3, 7);
      while (Now < w) {
        if (Fresh) LookCursor(false);
        yield return null;
      }
      P.lx = P.ly = 0;
      if (Chance(0.4)) {
        SayV("song.next", 2);
        yield return 1.6f;
      }
    }
    P.a1 = 1.2f;
    yield return 0.35f;
    P.a1 = 0.2f;
    Strum(4);
    Note(0);
    Note(14);
    P.eyes = "happy";
    yield return 1.4f;
    P.lean = 14;
    yield return 0.8f;
    P.lean = 0;
    SayV("song.end");
    yield return 2.0f;
    P.eyes = null;
    P.a0 = P.f0 = P.a1 = P.f1 = 0;
    yield return Reach();
    P.prop = null;
    yield return 0.4f;
    yield return StandUp();
  }
  public double drumHit = -9;
  static readonly string[] BEATS = { "x.x.x.xx", "x..x..x.", "xxx.xxx.", "x.xxx.x.", "xx.xx.x.", "x.x.xxxx" };
  public IEnumerator Drum() {
    yield return SitDown(false);
    P.turn = 26;
    yield return Reach();
    P.prop = "drum";
    K.Dust(X + dir * 9 * u, Y, 2, s);
    q.v += 2;
    yield return 0.5f;
    P.h1 = P.h0 = "stick";
    P.a0 = P.a1 = 1.6f;
    yield return 0.5f;
    for (int i = 0; i < 3; i++) {
      P.a0 = P.a1 = 1.9f;
      yield return 0.16f;
      P.a0 = P.a1 = 1.4f;
      q.v += 1;
      yield return 0.34f;
    }
    if (Chance(0.6)) SayV("drum.start");
    int rounds = rnd.Next(3, 5);
    for (int r = 0; r < rounds; r++) {
      string pat = BEATS[rnd.Next(BEATS.Length)];
      double step = Rnd(0.17, 0.24), t0 = Now, end = Now + Rnd(8, 13);
      int last = -1;
      bool right = true;
      P.eyes = r % 2 == 0 ? "happy" : "closed";
      while (Now < end) {
        double b = K.MusicOn ? (K.BeatCount(Now) + K.BeatPhase(Now)) * 4 : (Now - t0) / step;
        int n = (int)Math.Floor(b);
        float k = (float)(b - n);
        bool hit = pat[((n % 8) + 8) % 8] == 'x', next = pat[(((n + 1) % 8) + 8) % 8] == 'x';
        if (n != last) {
          last = n;
          if (hit) {
            right = !right;
            drumHit = Now;
            q.v -= 0.7f;
            if (n % 8 == 0) Note(12);
          }
        }
        P.a1 = !right ? 1.2f : hit && k < 0.4f ? 0.35f : next && k > 0.5f ? 1.5f : 1.0f;
        P.a0 = right ? 1.2f : hit && k < 0.4f ? 0.35f : next && k > 0.5f ? 1.5f : 1.0f;
        P.f0 = P.f1 = 2.6f;
        P.lean = 3 * Sin2(b * Math.PI / 4);
        P.ly = 0.5f;
        yield return null;
      }
      P.a0 = P.a1 = 1.7f;
      P.lean = 0;
      P.ly = 0;
      if (r == rounds - 1) break;
      P.eyes = null;
      yield return Rnd(1.5, 3);
      if (r == 0) SayV("drum.mid", 2);
      double w = Now + Rnd(2, 5);
      while (Now < w) {
        if (Fresh) LookCursor(false);
        yield return null;
      }
      P.lx = P.ly = 0;
    }
    P.eyes = "strain";
    double t1 = Now;
    while (Now - t1 < 1.8) {
      bool r2 = (int)((Now - t1) * 15) % 2 == 0;
      P.a1 = r2 ? 0.35f : 1.1f;
      P.a0 = r2 ? 1.1f : 0.35f;
      P.f0 = P.f1 = 2.6f;
      drumHit = Now;
      P.bx = 0.2f * Sin2(Now * 60);
      yield return null;
    }
    P.bx = 0;
    P.a0 = P.a1 = 2.3f;
    P.eyes = "big";
    yield return 0.4f;
    P.a0 = P.a1 = 0.3f;
    drumHit = Now;
    q.v -= 6;
    Note(0);
    Note(14);
    K.Spark(X + dir * 9 * u, Y - 8 * u, 5);
    yield return 0.3f;
    P.a0 = P.a1 = 1.6f;
    P.eyes = "happy";
    SayV("drum.end");
    yield return 2.0f;
    P.eyes = null;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.h0 = P.h1 = null;
    yield return 0.3f;
    yield return Reach();
    P.prop = null;
    yield return 0.4f;
    yield return StandUp();
  }
  IEnumerator Listen(double sec) {
    double end = Now + sec, nx = 0;
    float lx = 0, ly = 0;
    while (Now < end) {
      if (Now > nx) {
        nx = Now + Rnd(0.7, 2);
        lx = Rnd(-0.8, 0.8);
        ly = Rnd(-0.7, 0.3);
      }
      P.lx = lx;
      P.ly = ly;
      HandTo(6.8f, -4.4f);
      P.lean = 1.5f * Sin2(Now * 1.6);
      yield return null;
    }
    P.lx = P.ly = 0;
    P.lean = 0;
  }
  // a call. We only hear his side of it (@@call: in clawd_pet_actlines.cs)
  public IEnumerator Phone() {
    Chat c = K.PickCall(this);
    if (c == null) {
      yield return Idle(1.5f);
      yield break;
    }
    yield return SitDown(false);
    P.turn = 22;
    yield return Take("phone", 7.8f, -1.6f);
    double ring = Now;
    int rings = rnd.Next(2, 4);
    P.eyes = "big";
    while (rings > 0) {
      if (Now > ring) {
        ring = Now + 1.5;
        rings--;
        V h = Hand(1);
        PFx r = K.Fx("ring", h.x, h.y - 2 * u);
        r.life = 0.6f;
        q.v += 2;
      }
      HandTo(7.8f + (ring - Now > 0.8 ? 0.35f * Sin2(Now * 70) : 0), -1.6f);
      yield return null;
    }
    P.eyes = null;
    yield return Hold(6.8f, -4.4f, 0.5);
    foreach (VLine v in c.l) {
      if (v.text == "~" || v.text == "~~") {
        yield return Listen(v.text == "~" ? Rnd(2.5, 4.5) : Rnd(6, 10));
        continue;
      }
      if (!K.True(this, v.chk)) continue;
      if (v.text != "") Say(v.text);
      P.lean = 0;
      string g = v.ges;
      P.eyes = g == "star" ? "star" : g == "gasp" ? "big" : g == "laugh" ? "happy" : g == "sigh" ? "closed"
          : g == "doubt" ? "sly" : null;
      if (g == "gasp") q.v += 4;
      double t1 = Now;
      while (Now - t1 < 1.0 + v.text.Length * 0.06) {
        double e = Now - t1;
        HandTo(6.8f, -4.4f);
        P.lean = g == "nod" ? 4 * Math.Abs(Sin2(e * 5)) : g == "no" ? 0 : 1.5f * Sin2(e * 3);
        if (g == "no") P.lx = 0.8f * Sin2(e * 9);
        if (g == "laugh") P.q = 0.04f * Sin2(e * 30);
        yield return null;
      }
      P.q = 0;
      P.eyes = null;
      P.lx = 0;
      yield return Listen(Rnd(1.6, 3.8));
    }
    P.lean = 0;
    yield return Hold(7.8f, -1.6f, 0.7);
    P.ly = 0.6f;
    P.lx = 0.5f * dir;
    yield return Hold(7.8f, -1.6f, 1.2);
    P.lx = P.ly = 0;
    yield return Stow();
    yield return 0.5f;
    yield return StandUp();
  }
  // Claude is working, so he works too, for some minutes or until Claude is done
  public IEnumerator Laptop() {
    if (surf == "ground") dir = X < (SurfMin() + SurfMax()) / 2 ? 1 : -1;
    yield return SitDown(false);
    P.turn = 42;
    yield return Reach();
    P.turn = 42;
    P.prop = "laptop";
    q.v += 2;
    yield return 0.6f;
    if (Chance(0.6)) SayV("laptop.start", 2);
    double end = Now + Rnd(120, 330), key = Now, think = Now + Rnd(6, 14);
    int beat = rnd.Next(6);
    while (Now < end && K.working > 0) {
      if (Now > think) {
        think = Now + Rnd(9, 24);
        int c = (beat += 1 + rnd.Next(2)) % 6;
        P.a0 = P.a1 = P.f0 = P.f1 = 0;
        P.lx = P.ly = 0;
        if (c == 0) {
          P.a1 = 1.5f;
          P.f1 = 1.6f;
          P.ly = -0.8f;
          P.lx = 0.4f * dir;
          SayV("laptop.think", 2);
          yield return Rnd(2, 4);
        } else if (c == 1) {
          P.ly = -0.2f;
          P.eyes = "big";
          q.v += 2;
          SayV("laptop.oh", 2);
          yield return 1.6f;
          P.eyes = null;
        } else if (c == 2) {
          double t1 = Now, d = Rnd(2, 5);
          while (Now - t1 < d) {
            if (Fresh) LookCursor(false);
            yield return null;
          }
        } else if (c == 3) {
          P.eyes = "closed";
          P.a0 = P.a1 = 2;
          P.q = 0.08f;
          yield return 1.1f;
          P.q = 0;
          P.a0 = P.a1 = 0;
          q.v += 2;
          P.eyes = null;
          yield return 0.5f;
        } else if (c == 4) {
          P.lean = 9;
          P.lx = dir;
          P.ly = 0.4f;
          P.eyes = "strain";
          yield return Rnd(1.5, 3);
          P.eyes = null;
          P.lean = 0;
        } else {
          P.lean = -5;
          P.a0 = P.a1 = -0.4f;
          yield return Rnd(2, 4);
          P.lean = 0;
        }
        P.a1 = P.f1 = P.a0 = 0;
      }
      P.lx = dir * 0.4f;
      P.ly = 0.55f;
      float e = (float)Now;
      bool rest = Math.Sin(Now * 0.9) + Math.Sin(Now * 0.37 + 2) > 1.25;
      P.a1 = 0.15f + (rest ? 0 : 0.2f * Sin2(e * 23));
      P.a0 = 0.15f + (rest ? 0 : 0.2f * Sin2(e * 19 + 1));
      P.f1 = 2.6f + (rest ? 0 : 0.35f * Sin2(e * 21));
      P.f0 = 2.6f + (rest ? 0 : 0.35f * Sin2(e * 17));
      if (!rest && Now > key) {
        key = Now + Rnd(0.14, 0.6);
        V m = OnBody(9, -1);
        PFx f = K.Fx("key", m.x + Rnd(-6, 6) * s, m.y);
        f.vy = -Rnd(14, 26) * s;
        f.life = 0.5f;
      }
      yield return null;
    }
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    P.lx = P.ly = 0;
    yield return 0.5f;
    bool done = K.working == 0;
    P.eyes = "happy";
    SayV(done ? "laptop.done" : "laptop.end", 2);
    if (done) {
      P.a0 = P.a1 = 2;
      q.v += 4;
    }
    yield return 1.8f;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return Reach();
    P.prop = null;
    yield return 0.4f;
    yield return StandUp();
  }
  // breathes, and after a while he is a little lighter than air
  public IEnumerator Meditate() {
    yield return SitDown(false);
    P.turn = 0;
    yield return 0.6f;
    P.eyes = "closed";
    P.a0 = P.a1 = 0.3f;
    SayV("meditate.start", 2);
    yield return For(9, delegate(float k) { P.q = 0.05f * Sin2(k * 9 * 1.6 - 1.5); });
    float d = Rnd(20, 34);
    double peek = Now + Rnd(7, 13);
    bool said = false;
    double t0 = Now;
    while (Now - t0 < d) {
      float k = (float)((Now - t0) / d);
      P.dy = (4.5f * Ease(Math.Min(1, k * 5)) + 0.6f * Sin2(k * d * 1.3)) * Ease((1 - k) * 12);
      P.q = 0.03f * Sin2(k * d * 1.6);
      if (Chance(0.02)) K.Spark(X + Rnd(-26, 26) * s, FeetY() - Rnd(0, 30) * s, 1);
      if (Now > peek && Now < peek + 1.1) {
        P.eyes = "wink";
        P.lx = 0.6f * dir;
      } else {
        P.eyes = "closed";
        P.lx = 0;
      }
      if (!said && k > 0.6f) {
        said = true;
        SayV("meditate.mid", 2);
      }
      yield return null;
    }
    P.dy = 0;
    P.q = 0;
    q.v -= 4;
    yield return 0.9f;
    P.eyes = null;
    P.a0 = P.a1 = 0;
    yield return 0.8f;
    P.eyes = "happy";
    SayV("meditate.end", 2);
    yield return 2;
    P.eyes = null;
    yield return StandUp();
  }
}

partial class PetBrain {
  // the phone call he had longest ago
  public Chat PickCall(Buddy b) {
    Chat best = null;
    foreach (Chat c in Voice.Calls)
      if (c.l.Count > 0 && c.l[0].who == b.who && (best == null
          || When("talk:" + c.name) < When("talk:" + best.name)))
        best = c;
    if (best != null) SetWhen("talk:" + best.name, tNow + Rnd(0, 50));
    return best;
  }
}
