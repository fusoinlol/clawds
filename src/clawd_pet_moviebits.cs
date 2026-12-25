// Clawd the desktop pet: movie night, what they do while they watch. Each bit is a little scene of 2 to 25 seconds in
// their seats (mvX, mvY: away from the
// own seat, in his size). n = 1: one of them, 2: both (r = 0 begins, r = 1 answers, each keeps his own time), 3: a
// big one (at least five minutes after the last
// big thing, by the same clock as everything big). quiet = also fits a sad film. Movie (clawd_pet_movie.cs) picks what has rested longest.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

class MovieBit {
  public string name;
  public int n;
  public bool quiet;
  public double last;
  static readonly List<MovieBit> all = new List<MovieBit>();
  static void Add(int n, string names) {
    foreach (string x in names.Split(' ')) {
      MovieBit m = new MovieBit();
      m.quiet = x.EndsWith("*");
      m.name = x.TrimEnd('*');
      m.n = n;
      all.Add(m);
    }
  }
  static MovieBit() {
    Add(1, "munch* toss slurp* glasses remote yawn* lean* count laugh gasp tissue* bag clap point bounce cushion icecream slice cookie scope pad camera hiccup sneeze loaf* peek flag polish costume prop umbrella torch swing* duck mallow banana refill smell wrongway ticket");
    Add(2, "bothreach throwat feed tug share* blankethead sleepon* stack shh armaround* hold nodalong candles swap highfive pizza selfie whisper cards remotewar copy leanin* dozeon* pillow popfall");
    Add(3, "ovation scene shadow usher pillowfight dance explosion intermission change");
  }
  public static List<MovieBit> All { get { return all; } }
  public static MovieBit Of(string s) {
    foreach (MovieBit m in all) if (m.name == s) return m;
    return null;
  }
  // on the bare edge: only what needs no seat, no bucket and no blanket. NEXT: both, when they sit next to each
  // other. FAR: both, also from one end to the other
  static readonly HashSet<string> LONE =
      new HashSet<string>("bag slurp glasses remote yawn lean laugh gasp tissue clap point icecream slice cookie scope pad camera hiccup sneeze loaf peek flag polish costume prop umbrella torch swing mallow banana ticket bang paused goeson rate".Split(' ')),
      NEXT = new HashSet<string>("shh armaround hold highfive selfie whisper leanin dozeon sleepon".Split(' ')),
      FAR = new HashSet<string>("nodalong candles cards copy".Split(' '));
  public static bool Bare(string n) { return LONE.Contains(n) || NEXT.Contains(n) || FAR.Contains(n); }
  public bool Fits(Movie m) {
    if (m.Plain)
      return (LONE.Contains(name) || FAR.Contains(name) || NEXT.Contains(name) && m.Close)
          && (name != "costume" || m.Subj.hat != null) && (name != "prop" || m.Subj.prop != null);
    if (!m.Close && n > 1) return false;
    Couch q = m.c;
    string k = q == null ? "couch" : q.kind;
    if (name == "change" || name == "bag") return false;
    switch (name) {
      case "costume":
        return m.Subj.hat != null;
      case "prop":
        return m.Subj.prop != null;
      case "refill":
        return m.c != null && m.c.pop < 0.45f;
      case "duck":
        return q != null && q.duck <= 0 && (k == "couch" || k == "picnic" || k == "pillows" || k == "tub");
      case "swing":
        return q != null && q.Pose() == "dangle";
      case "loaf":
        return k == "couch" || k == "picnic" || k == "pillows" || k == "hammock" || k == "floor";
      case "swap":
      case "usher":
      case "ovation":
      case "scene":
      case "dance":
        return q == null || q.Stage;
      case "wrongway":
        return k != "tub" && k != "box" && k != "tent";
      case "shadow":
        return k == "couch" || k == "picnic" || k == "pillows" || k == "floor";
      case "tug":
      case "share":
      case "blankethead":
        return q == null || q.Lap;
      case "bounce":
        return q != null && q.Soft_;
      case "cushion":
        return k == "couch" || k == "pillows" || k == "own" && q.Soft_;
      case "pillowfight":
        return k != "tub";
      default:
        return true;
    }
  }
}

partial class Buddy {
  Buddy Mo { get { return K.Other(this); } }
  bool Mate {
    get {
      Buddy o = Mo;
      return o.OnEdge && o.Is("movie") && Mv.Close;
    }
  }
  Couch Mc { get { return Mv.c; } }
  void MvTo(bool mate) { dir = mate ? -Mside : Mside; }
  void MvSay(string key) { if (!Mv.Quiet) SayV(key, 0); }
  void MvSay(string key, double p) { if (Chance(p)) MvSay(key); }
  // a paw into the bucket between them, and what comes out
  IEnumerator MvReach(double sec) {
    double t0 = Now;
    MvTo(true);
    P.turn = 36;
    while (Now - t0 < sec) {
      if (Mc == null) yield break;
      V p = Mc.Pop();
      P.on1 = P.front = true;
      P.w1 = new PointF(p.x, p.y);
      P.lean = 5;
      P.ly = 0.3f;
      P.lx = 0.6f * dir;
      yield return null;
    }
    if (Mc != null) Mc.pop = Math.Max(0.06f, Mc.pop - 0.045f);
    q.v += 1;
  }
  IEnumerator MvEat(double chew) {
    P.lean = 0;
    P.turn = 14;
    MvLook();
    P.mouth = "open";
    yield return Hold(5.2f, -2.8f, 0.2);
    Crumbs(2, "#FFF0C2");
    P.on1 = P.front = false;
    P.mouth = "chew";
    yield return (float)chew;
    P.mouth = null;
  }
  PFx MvCorn(V from, V to, float up, out float T) {
    float g = 620 * s, v0 = (float)Math.Sqrt(2 * g * (up * s + Math.Max(0, from.y - to.y)));
    T = (v0 + (float)Math.Sqrt(Math.Max(0, v0 * v0 - 2 * g * (from.y - to.y)))) / g;
    PFx c = K.Fx("crumb", from.x, from.y);
    c.vx = (to.x - from.x) / T;
    c.vy = -v0;
    c.g = g;
    c.life = T;
    c.size = 2;
    c.col = Ink.H("#FFF0C2");
    return c;
  }
  void MvPops(int n, float wide) {
    if (Mc == null) return;
    V p = Mc.Pop();
    for (int i = 0; i < n; i++) {
      PFx f = K.Fx("crumb", p.x + Rnd(-3, 3) * u, p.y - 2 * u);
      f.vx = Rnd(-wide, wide) * s;
      f.vy = -Rnd(120, 330) * s;
      f.g = 620 * s;
      f.life = Rnd(0.7, 1.1);
      f.size = 2;
      f.col = Ink.H(i % 3 == 0 ? "#FFD98A" : "#FFF0C2");
    }
    Mc.pop = Math.Max(0.06f, Mc.pop - 0.02f * n);
  }
  IEnumerator MvBlanket(float to, float sec) {
    Couch c = Mc;
    if (c == null) yield break;
    float a = c.blanket;
    yield return For(sec, delegate(float k) { c.blanket = Lerp(a, to, Ease(k)); });
  }
  void MvUp() { P.sit = P.dangle = P.loaf = 0; }
  void MvDown() {
    string h = P.h1, h0 = P.h0;
    MvBase();
    P.h1 = h;
    P.h0 = h0;
  }

  IEnumerator MvBit(string n, int r) {
    Buddy o = Mo;
    Couch c = Mc;
    if ((c == null || bare) && !MovieBit.Bare(n)) yield break;
    float x0 = 0;
    double t0 = Now;
    switch (n) {
      // ---------- something happens to the film ----------
      case "bang":
        P.eyes = "big";
        P.mouth = "o";
        q.v += 9;
        P.q = 0.1f;
        P.a0 = P.a1 = 2.2f;
        mvY = 0;
        if (c != null) c.jolt = 0.7f;
        if (r == 0) MvPops(16, 90);
        yield return For(0.36, delegate(float k) { mvY = 6 * Sin2(k * 3.14159); });
        mvY = 0;
        q.v -= 6;
        P.a0 = P.a1 = 0;
        P.mouth = null;
        P.q = 0;
        if (!Mate) {
          yield return Hidden2(1.6);
          break;
        }
        if (r == 1) {
          MvTo(true);
          P.turn = 60;
          yield return MvShift(-Mside * 7, 3);
          P.eyes = "closed";
          yield return For(2.4, delegate(float k) {
            HandsTo(4.6f, -4.8f, 5.0f);
            P.lean = 6;
            P.bx = 0.3f * Sin2(k * 90) * (1 - k);
          });
          P.on0 = P.on1 = P.front = false;
          P.eyes = "big";
          P.bx = 0;
          yield return 0.5f;
          MvSay("mv.scared", 0.8);
          yield return 1.0f;
        } else {
          MvTo(true);
          P.turn = 24;
          yield return 0.7f;
          P.eyes = who == 2 ? "sly" : "big";
          P.lx = 0.7f * dir;
          yield return 1.9f;
          P.eyes = null;
          MvSay("mv.brave", 0.5);
          MvLook();
          yield return 1.2f;
        }
        break;
      case "paused":
        P.ly = 0;
        yield return r == 0 ? 0.1f : 0.5f;
        P.turn = 0;
        P.lx = P.ly = 0;
        q.v += 2;
        double tp = Now;
        while (Now - tp < 1.1) {
          LookCursor(false);
          yield return null;
        }
        if (who == 1 && Mate || !Mate) {
          P.lean = 6;
          MvSay("mv.pause");
        } else { P.a0 = P.a1 = 0.9f; }
        yield return 2.2f;
        P.lean = 0;
        P.a0 = P.a1 = 0;
        tp = Now;
        while (Now - tp < 1.4) {
          LookCursor(false);
          yield return null;
        }
        break;
      case "goeson":
        if (r == 0 && who == 2) {
          MvTo(true);
          P.turn = 24;
          yield return Hold(5.2f, -2.6f, 0.9);
          P.on1 = P.front = false;
        } else {
          P.eyes = "happy";
          q.v += 5;
          P.a0 = P.a1 = 1.6f;
          yield return 0.4f;
          P.a0 = P.a1 = 0;
          MvSay("mv.goeson", 0.7);
          yield return 0.9f;
        }
        break;
      case "rate":
        yield return r * 0.5f + 0.2f;
        P.a0 = P.a1 = 2.2f;
        P.q = 0.14f;
        P.eyes = "closed";
        yield return 0.8f;
        P.a0 = P.a1 = P.q = 0;
        P.eyes = null;
        yield return MvCard(r, true);
        break;
      // ---------- one of them ----------
      case "munch":
        for (int i = rnd.Next(3, 6); i > 0; i--) {
          yield return MvReach(0.3);
          yield return MvEat(Rnd(0.9, 1.6));
          yield return Rnd(0.3, 2.2);
        }
        break;
      case "toss":
        for (int i = rnd.Next(2, 5); i > 0; i--) {
          yield return MvReach(0.28);
          P.lean = 0;
          P.turn = 12;
          bool miss = Chance(0.3);
          float T;
          V h = Hand(1);
          MvCorn(h, miss ? Head : OnBody(5.6f, -3), 46, out T);
          P.a1 = 1.7f;
          P.on1 = false;
          q.v += 2;
          double t1 = Now;
          while (Now - t1 < T) {
            P.ly = -1;
            P.lean = -6;
            P.mouth = "open";
            yield return null;
          }
          P.lean = 0;
          P.a1 = 0;
          if (miss) {
            P.mouth = null;
            P.eyes = "closed";
            q.v -= 4;
            Crumbs(1, "#FFF0C2");
            yield return 0.5f;
            P.eyes = "grumpy";
            MvSay("mv.miss", 0.5);
            yield return 0.8f;
            P.eyes = null;
          } else {
            P.mouth = "chew";
            P.eyes = "happy";
            yield return 1.1f;
            P.mouth = P.eyes = null;
          }
          MvLook();
          yield return Rnd(0.4, 1.4);
        }
        break;
      case "bag":
        MvTo(false);
        P.turn = 18;
        P.amt = 1;
        yield return Take("popcorn", 7.4f, -0.2f);
        for (int i = rnd.Next(3, 6); i > 0; i--) {
          MvLook();
          P.amt = 0.25f + 0.13f * i;
          yield return Hold(7.2f, -0.4f, Rnd(0.8, 1.9));
          P.ly = 0.5f;
          P.a0 = 0.9f;
          P.f0 = 2.8f;
          yield return Hold(7.2f, -0.4f, 0.35);
          P.a0 = P.f0 = 0;
          P.mouth = "open";
          q.v += 1;
          yield return Hold(6.8f, -0.8f, 0.2);
          Crumbs(2, "#FFF0C2");
          P.mouth = "chew";
          MvLook();
          yield return Hold(7.2f, -0.4f, Rnd(0.8, 1.4));
          P.mouth = null;
        }
        P.h1 = null;
        P.on1 = P.front = false;
        yield return Pat();
        break;
      case "change":
        if (r == 0) MvSay("mv.change");
        yield return 1.7f;
        if (Mv.c == null) break;
        P.q = -0.14f;
        yield return 0.16f;
        P.q = 0.1f;
        q.v += 6;
        P.eyes = "big";
        P.a0 = P.a1 = 1.7f;
        MvUp();
        {
          double tc = Now;
          bool did = false;
          while (Now - tc < 0.62) {
            float k = (float)((Now - tc) / 0.62);
            mvY = 17 * Sin2(k * 3.14159);
            if (!did && k > 0.5f) {
              did = true;
              if (r == 0) Mv.NewSeat();
            }
            yield return null;
          }
        }
        mvY = 0;
        P.a0 = P.a1 = P.q = 0;
        if (Mv.c == null) break;
        MvDown();
        Mv.c.Sink(Mside);
        q.v -= 6;
        P.eyes = "happy";
        yield return 0.8f + r * 0.3f;
        if (r == 1) MvSay("mv.better");
        yield return 1.5f;
        P.eyes = null;
        break;
      case "slurp":
        MvTo(false);
        P.turn = 20;
        yield return Fetch(1, "soda");
        MvLook();
        yield return Hold(5.0f, -1.6f, 0.3);
        for (int i = 0; i < 2; i++) {
          P.mouth = "o";
          P.eyes = "closed";
          yield return For(1.3, delegate(float k) {
            HandTo(5.0f, -1.6f);
            P.q = 0.05f * k;
            Tremble(k > 0.7f ? 0.3f : 0.1f);
          });
          P.mouth = P.eyes = null;
          P.q = 0;
          yield return Hold(7, 0, Rnd(0.6, 1.4));
        }
        if (Chance(0.5)) {
          q.v += 5;
          P.mouth = "o";
          MvSay("mv.burp");
          yield return 0.9f;
          P.mouth = null;
        }
        P.on1 = P.front = false;
        yield return Stow(1);
        break;
      case "glasses":
        MvTo(false);
        yield return Fetch(1, "shades3");
        yield return Hold(5.6f, -5.5f, 0.35);
        P.h1 = null;
        P.on1 = P.front = false;
        glassTill = Now + Rnd(90, 200);
        P.eyes = "3d";
        q.v += 3;
        yield return 0.5f;
        P.a1 = 1.6f;
        P.f1 = 1.6f;
        MvSay("mv.3d");
        yield return For(1.6, delegate(float k) {
          P.f1 = 2 + Sin2(k * 30);
          P.lean = 6;
        });
        P.a1 = P.f1 = 0;
        P.lean = 0;
        break;
      case "remote":
        MvTo(false);
        yield return Fetch(1, "remote");
        P.turn = 26;
        P.a1 = 1.5f;
        P.f1 = 2.4f;
        for (int i = 0; i < 4; i++) {
          q.v += 1.5f;
          P.f1 = 3;
          yield return 0.12f;
          P.f1 = 2.2f;
          yield return 0.28f;
        }
        P.lean = 6;
        P.eyes = "grumpy";
        yield return 0.6f;
        P.eyes = null;
        MvSay("mv.remote");
        P.a1 = 0.8f;
        yield return For(1.0, delegate(float k) { P.a1 = 1.2f + 0.7f * Sin2(k * 38); });
        yield return 0.8f;
        yield return Stow(1);
        break;
      case "yawn":
        yield return Yawn();
        if (Mate && Chance(0.6)) {
          MvTo(true);
          P.turn = 14;
          yield return For(1.0, delegate(float k) {
            P.a1 = 2.2f * Ease(k * 2);
            P.q = 0.08f * k;
          });
          P.a1 = 1.1f;
          P.f1 = 3;
          P.lean = 7;
          MvLook();
          P.eyes = "sly";
          yield return 2.2f;
          P.eyes = null;
          P.a1 = P.f1 = 0;
          P.lean = 0;
        }
        break;
      case "lean":
        P.lean = 0;
        P.turn = 0;
        P.eyes = "big";
        yield return For(2.6, delegate(float k) {
          P.q = 0.09f * Ease(k * 2);
          P.hip = 3;
          P.ly = -1;
        });
        yield return Rnd(1.5, 3.5);
        q.v -= 3;
        P.q = 0;
        P.eyes = null;
        break;
      case "count":
        P.turn = 26;
        MvTo(true);
        for (int i = 0; i < 6; i++) {
          V p = c.Pop();
          P.on1 = P.front = true;
          P.w1 = new PointF(p.x + (i % 2 == 0 ? -1 : 2) * u, p.y - 2 * u);
          P.ly = 0.4f;
          P.lx = 0.6f * dir;
          q.v += 1;
          yield return 0.34f;
          P.w1.Y -= 2.5f * u;
          yield return 0.12f;
        }
        P.on1 = P.front = false;
        if (!Mv.Quiet) SayV("mv.count", 0, rnd.Next(41, 99));
        yield return 1.6f;
        break;
      case "laugh":
        MvSay("mv.laugh", 0.5);
        yield return Gest("laugh");
        P.a1 = 0.6f;
        yield return For(0.8, delegate(float k) { P.q = 0.06f * Sin2(k * 30); });
        P.a1 = 0;
        break;
      case "gasp":
        yield return Gest("gasp");
        yield return Hold(5.0f, -2.6f, 1.2);
        P.on1 = P.front = false;
        MvSay("mv.gasp", 0.5);
        yield return 0.8f;
        break;
      case "tissue":
        MvTo(false);
        P.eyes = "wet";
        P.ly = -0.7f;
        yield return For(1.6, delegate(float k) { P.q = -0.04f + 0.03f * Sin2(k * 26); });
        yield return Fetch(1, "tissue");
        P.eyes = "closed";
        yield return For(1.1, delegate(float k) { HandTo(5.6f, -4.4f + Sin2(k * 14)); });
        if (who == 2 && !Mv.Quiet) SayV("mv.tear", 2);
        yield return Hold(5.2f, -2.8f, 0.5);
        q.v += 6;
        P.q = 0.05f;
        yield return 0.3f;
        P.on1 = P.front = false;
        P.eyes = null;
        yield return 0.6f;
        yield return Stow(1);
        break;
      case "clap":
        P.eyes = "happy";
        for (int i = 0; i < 7; i++) {
          HandsTo(6.4f, -1.4f, 1.0f);
          yield return For(0.09, delegate(float k) { HandsTo(6.4f, -1.4f, 5 - 4 * k); });
          q.v += 1.3f;
          yield return For(0.11, delegate(float k) { HandsTo(6.4f, -1.4f, 1 + 4 * k); });
        }
        P.on0 = P.on1 = P.front = false;
        P.eyes = null;
        break;
      case "point":
        P.turn = 22;
        P.a1 = 2.5f;
        P.f1 = 0.8f;
        P.eyes = "big";
        q.v += 3;
        for (int i = 0; i < 3; i++) {
          P.a1 = 2.7f;
          yield return 0.16f;
          P.a1 = 2.3f;
          yield return 0.2f;
        }
        MvSay("mv.point");
        yield return 1.4f;
        P.a1 = P.f1 = 0;
        P.eyes = null;
        break;
      case "bounce":
        P.eyes = "happy";
        for (int i = 0; i < 5; i++) {
          float h = 3 + i * 1.3f;
          q.v += 4;
          yield return For(0.3, delegate(float k) { mvY = h * Sin2(k * 3.14159); });
          mvY = 0;
          q.v -= 5;
          c.Sink(Mside);
          if (Mate) o.q.v += 3;
          if (i == 2) MvSay("mv.boing", 0.7);
          yield return 0.05f;
        }
        P.eyes = null;
        break;
      case "cushion":
        MvTo(false);
        P.turn = 60;
        P.ly = 0.8f;
        P.lean = 12;
        P.a1 = -0.3f;
        P.f1 = 1;
        yield return For(1.4, delegate(float k) {
          P.bx = 0.5f * Sin2(k * 40);
          P.f1 = 1 + Sin2(k * 30);
        });
        P.bx = 0;
        {
          string[] f = { "sock", "key", "gem", "spoon", "banana", "feather", "nut", "cooky" };
          string g = f[rnd.Next(f.Length)];
          Take(1, g);
          P.lean = 0;
          P.turn = 18;
          P.a1 = 1.6f;
          P.f1 = 1.6f;
          P.eyes = "big";
          q.v += 5;
          yield return 0.6f;
          MvSay("mv.found");
          yield return 1.8f;
          P.eyes = null;
          yield return Stow(1);
        }
        break;
      case "icecream":
        MvTo(false);
        P.turn = 22;
        P.amt = 1;
        yield return Take("icecream", 7.6f, -1.2f);
        for (int i = 0; i < 6; i++) {
          yield return Hold(5.6f, -1.6f + 0.4f * i, 0.2);
          P.eyes = "happy";
          P.mouth = "tongue";
          yield return For(0.6, delegate(float k) {
            HandTo(5.4f, -1.4f + 0.4f * i - 1.2f * k);
            P.amt = 1 - 0.16f * (i + k);
          });
          P.mouth = "chew";
          P.eyes = null;
          MvLook();
          yield return Hold(7.4f, -0.6f, Rnd(0.7, 1.8));
          P.mouth = null;
          if (i == 3 && Chance(0.5)) {
            P.eyes = "strain";
            MvSay("ice.freeze");
            yield return For(1.4, delegate(float k) {
              HandTo(7.6f, -0.6f);
              Tremble(0.4f * (1 - k));
            });
            P.eyes = null;
          }
        }
        P.amt = 0.05f;
        yield return Hold(5.2f, -2.4f, 0.2);
        P.h1 = null;
        P.on1 = P.front = false;
        P.mouth = "chew";
        yield return 1.1f;
        P.mouth = null;
        break;
      case "slice":
        MvTo(false);
        yield return Fetch(1, "wedge");
        for (int i = 0; i < 4; i++) {
          MvLook();
          yield return Hold(8.4f, -0.8f, Rnd(0.6, 1.4));
          P.mouth = "open";
          yield return Hold(5.6f, -2.0f, 0.22);
          hold[1].n = i + 1;
          q.v -= 2;
          Crumbs(3, "#E9B24A");
          P.mouth = "chew";
          P.eyes = "happy";
          yield return Hold(7.6f, -0.6f, 1.0);
          P.eyes = null;
          P.mouth = null;
        }
        P.h1 = null;
        P.on1 = P.front = false;
        MvSay("mv.pizza", 0.6);
        yield return 1;
        break;
      case "cookie":
        MvTo(false);
        P.turn = 20;
        P.amt = 1;
        yield return Take("cookie", 8, -3.0f);
        for (int i = 0; i < 4; i++) {
          yield return Hold(5.2f, -2.8f, 0.2);
          P.amt = 1 - (i + 1) * 0.24f;
          Crumbs(4, "#C68A4C");
          q.v -= 2;
          P.mouth = "chew";
          MvLook();
          yield return Hold(7.4f, -2.0f, Rnd(0.9, 1.7));
          P.mouth = null;
        }
        P.h1 = null;
        P.on1 = P.front = false;
        yield return Pat();
        break;
      case "scope":
        MvTo(false);
        P.turn = 20;
        yield return Take("scope", 6.2f, -4.4f);
        P.ly = -1;
        P.eyes = "wink";
        yield return Hold(6.2f, -4.6f, 1.6);
        MvSay("mv.scope");
        yield return For(1.8, delegate(float k) {
          HandTo(6.2f, -4.6f);
          P.turn = 20 + 14 * Sin2(k * 5);
        });
        P.eyes = "big";
        q.v += 3;
        yield return Hold(7, -2, 0.6);
        P.eyes = null;
        yield return Stow();
        break;
      case "pad":
        MvTo(false);
        yield return Fetch(1, "pad");
        P.eyes = "sly";
        for (int i = 0; i < 3; i++) {
          MvLook();
          P.eyes = i == 1 ? "grumpy" : "sly";
          yield return Hold(7.2f, -0.6f, Rnd(0.9, 1.5));
          P.ly = 0.8f;
          P.eyes = null;
          yield return For(1.0, delegate(float k) {
            HandTo(7.2f, -0.6f);
            P.a0 = 0.8f;
            P.f0 = 2.2f + Sin2(k * 44);
            P.q = 0.01f * Sin2(k * 44);
          });
          P.a0 = P.f0 = 0;
        }
        MvSay("mv.critic");
        yield return Hold(7.2f, -0.6f, 1.8);
        P.on1 = P.front = false;
        yield return Stow(1);
        break;
      case "camera":
        MvTo(false);
        P.turn = 20;
        yield return Take("camera", 6.4f, -3.4f);
        P.ly = -0.9f;
        yield return Hold(6.4f, -3.6f, 1.0);
        {
          V f = Hand(1);
          K.Spark(f.x, f.y - 2 * u, 7, Color.White);
        }
        q.v += 2;
        MvSay("mv.photo", 0.8);
        yield return Hold(7.0f, -2.6f, 1.6);
        yield return Stow();
        break;
      case "hiccup":
        for (int i = rnd.Next(3, 6); i > 0; i--) {
          q.v += 9;
          P.eyes = "big";
          P.mouth = "o";
          yield return For(0.2, delegate(float k) { mvY = 2.5f * Sin2(k * 3.14159); });
          mvY = 0;
          P.mouth = null;
          yield return 0.3f;
          P.eyes = null;
          yield return Rnd(0.7, 1.6);
        }
        if (Mate && Chance(0.5)) MvSay("mv.hic");
        yield return 0.8f;
        break;
      case "sneeze":
        P.mouth = "o";
        P.eyes = "closed";
        yield return For(0.9, delegate(float k) {
          P.lean = -9 * k;
          P.q = 0.1f * k;
        });
        P.lean = 15;
        P.q = -0.1f;
        P.mouth = "open";
        q.v -= 6;
        MvPops(8, 120);
        if (Mate) o.q.v += 5;
        yield return 0.3f;
        P.mouth = null;
        P.lean = 0;
        P.q = 0;
        P.eyes = null;
        MvSay("mv.sneeze", 0.7);
        yield return 1.3f;
        break;
      case "loaf":
        P.dangle = P.sit = 0;
        P.loaf = 1;
        P.eyes = "half";
        yield return 1.0f;
        P.eyes = null;
        MvLook();
        yield return Rnd(5, 11);
        if (Chance(0.4)) {
          P.eyes = "sleepy";
          P.lid = 0.5f;
          yield return Rnd(2, 4);
          P.lid = 0;
          P.eyes = null;
        }
        P.loaf = 0;
        MvDown();
        q.v += 3;
        yield return 0.4f;
        break;
      case "peek":
        P.eyes = "closed";
        yield return Hold2(4.6f, -4.8f, 5.0f, 1.3);
        P.eyes = "wink";
        yield return Hold2(4.6f, -3.9f, 6.5f, 1.0);
        P.eyes = "closed";
        yield return Hold2(4.6f, -4.8f, 5.0f, 0.8);
        P.eyes = "big";
        P.on0 = P.on1 = P.front = false;
        MvSay("mv.peek", 0.7);
        yield return 1.2f;
        P.eyes = null;
        break;
      case "flag":
        MvTo(false);
        yield return Fetch(1, "flag");
        P.eyes = "happy";
        yield return For(3.2, delegate(float k) {
          P.a1 = 2.1f + 0.5f * Sin2(k * 34);
          P.f1 = 0.6f;
          P.lean = 4 * Sin2(k * 17);
          if (k > 0.3f && k < 0.33f) q.v += 2;
        });
        P.lean = 0;
        MvSay("mv.team");
        yield return 1.2f;
        P.a1 = P.f1 = 0;
        P.eyes = null;
        yield return Stow(1);
        break;
      case "polish":
        MvTo(false);
        yield return Fetch(1, "shades3");
        P.ly = 0.8f;
        yield return For(0.5, delegate(float k) {
          HandTo(6.2f, -2.4f);
          P.mouth = "o";
        });
        P.mouth = null;
        yield return For(1.6, delegate(float k) {
          HandTo(7, -0.8f);
          P.a0 = 0.8f;
          P.f0 = 2.4f + 0.8f * Sin2(k * 44);
        });
        P.a0 = P.f0 = 0;
        yield return Hold(5.6f, -5.5f, 0.3);
        P.h1 = null;
        P.on1 = P.front = false;
        glassTill = Now + Rnd(60, 140);
        P.eyes = "3d";
        yield return 0.8f;
        break;
      case "costume":
        {
          string h = Mv.Subj.hat;
          if (h == mvHat || h == o.mvHat) h = Mv.Subj.hat2 ?? h;
          P.turn = 120;
          P.a0 = P.a1 = 2.4f;
          yield return 0.4f;
          mvHat = h;
          q.v -= 3;
          P.turn = 0;
          P.a0 = P.a1 = 0;
          yield return 0.25f;
          P.a0 = P.a1 = 0.9f;
          P.eyes = "happy";
          MvSay("mv.costume");
          yield return 1.8f;
          P.a0 = P.a1 = 0;
          P.eyes = null;
          break;
        }
      case "prop":
        MvTo(false);
        yield return Fetch(1, Mv.Subj.prop);
        P.turn = 18;
        P.eyes = "star";
        yield return For(2.8, delegate(float k) {
          P.a1 = 1.5f + 0.7f * Sin2(k * 22);
          P.f1 = 1.6f + 0.6f * Sin2(k * 22 + 1);
          P.lean = 3 * Sin2(k * 11);
        });
        P.lean = 0;
        P.a1 = 1.1f;
        P.f1 = 1.4f;
        P.eyes = null;
        MvLook();
        yield return Rnd(1.4, 3);
        yield return Stow(1);
        break;
      case "umbrella":
        MvTo(false);
        P.turn = 12;
        P.h1 = "umbrella";
        P.amt = 1;
        P.a1 = 1.9f;
        q.v += 3;
        for (int i = 0; i < 9; i++) {
          V h = Head;
          PFx f = K.Fx("drop", h.x + Rnd(-11, 11) * u, h.y - 13 * u);
          f.g = 420 * s;
          f.life = 0.35f;
          f.col = Ink.H("#8CD0FF");
          yield return 0.22f;
        }
        MvSay("mv.rain");
        yield return 1.8f;
        P.h1 = null;
        P.a1 = 0;
        break;
      case "torch":
        yield return Fetch(1, "torch");
        hold[1].a = 1;
        P.turn = 0;
        P.eyes = "sly";
        yield return For(3, delegate(float k) {
          HandTo(4.8f, 0.4f);
          P.lean = 4 * Sin2(k * 5);
        });
        MvSay("mv.spook");
        yield return Hold(4.8f, 0.4f, 1.9);
        P.eyes = null;
        P.on1 = P.front = false;
        yield return Stow(1);
        break;
      case "swing":
        yield return For(4.5, delegate(float k) {
          P.bx = 0.5f * Sin2(k * 26);
          P.lean = -2.5f * Sin2(k * 26);
        });
        P.bx = 0;
        P.lean = 0;
        break;
      case "duck":
        yield return For(0.5, delegate(float k) { c.duck = Math.Max(0.02f, Ease(k)); });
        c.jolt = 0.3f;
        MvTo(true);
        P.turn = 30;
        P.eyes = "big";
        yield return 0.8f;
        MvSay("mv.duck");
        yield return 1.6f;
        P.eyes = null;
        {
          double end = Now + Rnd(14, 30);
          MvLook();
          P.turn = 7;
          while (Now < end) {
            c.duck = end - Now < 1 ? 1.5f : 1;
            if (mvDo != null) break;
            yield return null;
          }
          yield return For(0.4, delegate(float k) { c.duck = 1 - k; });
          c.duck = 0;
        }
        break;
      case "mallow":
        MvTo(false);
        yield return Fetch(1, "mallow");
        yield return For(2.6, delegate(float k) {
          P.a1 = 1.5f;
          P.f1 = 1.6f + 0.3f * Sin2(k * 10);
          P.ly = -0.6f;
        });
        P.mouth = "open";
        yield return Hold(5.2f, -2.8f, 0.25);
        P.h1 = null;
        P.on1 = P.front = false;
        P.a1 = P.f1 = 0;
        P.puff = true;
        P.mouth = null;
        yield return 1.8f;
        P.puff = false;
        MvSay("mv.full", 0.5);
        yield return 1.0f;
        break;
      case "banana":
        MvTo(false);
        yield return Fetch(1, "banana");
        P.turn = 30;
        yield return For(2.4, delegate(float k) {
          HandTo(5.0f, -3.6f);
          P.lean = -3;
          P.q = 0.02f * Sin2(k * 40);
        });
        MvSay("mv.call");
        yield return Hold(5.0f, -3.6f, 2.2);
        P.mouth = "open";
        yield return Hold(5.2f, -2.8f, 0.2);
        P.h1 = null;
        P.on1 = P.front = false;
        P.mouth = "chew";
        yield return 1.2f;
        P.mouth = null;
        break;
      case "refill":
        MvTo(true);
        P.turn = 40;
        P.ly = 0.7f;
        P.lean = 9;
        P.eyes = "big";
        yield return 0.8f;
        MvSay("mv.empty");
        yield return 1.4f;
        P.lean = 0;
        P.a1 = 2;
        P.eyes = null;
        yield return For(1.6, delegate(float k) {
          c.pop = Lerp(0.1f, 1, k);
          if (Chance(0.3)) {
            PFx f = K.Fx("crumb", c.Pop().x + Rnd(-3, 3) * u, c.Pop().y - 14 * u);
            f.g = 420 * s;
            f.life = 0.35f;
            f.size = 2;
            f.col = Ink.H("#FFF0C2");
          }
        });
        P.a1 = 0;
        P.eyes = "happy";
        yield return 0.7f;
        P.eyes = null;
        break;
      case "smell":
        MvTo(true);
        P.turn = 40;
        yield return For(1.4, delegate(float k) {
          P.lean = 9 * Ease(k * 2);
          P.ly = 0.5f;
          P.q = 0.05f * Sin2(k * 26);
        });
        P.eyes = "love";
        P.lean = 0;
        yield return 1.0f;
        P.eyes = null;
        yield return MvReach(0.3);
        yield return MvEat(1.4);
        break;
      case "wrongway":
        MvTo(true);
        P.turn = 178;
        P.ly = -0.6f;
        yield return Rnd(2.4, 3.6);
        if (Mate) {
          P.turn = 178;
          yield return 0.6f;
        }
        P.turn = 0;
        P.eyes = "big";
        yield return 0.4f;
        MvSay("mv.wrongway");
        P.eyes = null;
        yield return 1.5f;
        break;
      case "ticket":
        MvTo(false);
        yield return Fetch(1, "ticket");
        P.turn = 10;
        for (int i = 0; i < 2; i++) {
          P.a1 = 1.9f;
          yield return 0.3f;
          P.a1 = 1.4f;
          yield return 0.25f;
        }
        MvSay("mv.ticket");
        yield return 1.8f;
        P.mouth = "open";
        yield return Hold(5.2f, -2.8f, 0.25);
        P.h1 = null;
        P.on1 = P.front = false;
        P.mouth = "chew";
        yield return 1.0f;
        P.mouth = null;
        P.a1 = 0;
        break;

      // ---------- both ----------
      case "bothreach":
        yield return MvReach(r == 0 ? 0.9 : 0.8);
        P.eyes = "big";
        q.v += 3;
        yield return Hold3(0.5);
        if (r == 0) {
          MvSay("mv.mine");
          yield return Hold3(1.3);
          P.eyes = "grumpy";
          yield return MvEat(1.4);
        } else {
          yield return Hold3(0.9);
          P.on1 = P.front = false;
          P.eyes = who == 2 ? "sly" : "sad";
          P.turn = 20;
          yield return 1.6f;
          yield return MvReach(0.3);
          P.eyes = "happy";
          yield return MvEat(1.2);
        }
        P.eyes = null;
        break;
      case "throwat":
        if (r == 0) {
          yield return MvReach(0.3);
          P.eyes = "sly";
          P.a1 = 1.7f;
          P.on1 = false;
          yield return 0.25f;
          for (int i = 0; i < 3 && Mate; i++) {
            float T;
            P.f1 = 3;
            MvCorn(Hand(1), o.Head, 16, out T);
            q.v += 2;
            yield return T;
            o.q.v -= 3;
            o.Crumbs(1, "#FFF0C2");
            P.f1 = 0;
            yield return 0.7f;
          }
          P.a1 = P.f1 = 0;
          MvLook();
          P.turn = 7;
          P.mouth = null;
          yield return 2.2f;
          P.eyes = null;
        } else {
          yield return 2.6f;
          P.eyes = "grumpy";
          P.turn = 34;
          yield return 0.9f;
          MvSay("mv.stop");
          yield return 1.6f;
          yield return MvReach(0.25);
          P.on1 = false;
          P.a1 = 1.7f;
          yield return 0.15f;
          P.f1 = 3;
          float T;
          if (Mate) {
            MvCorn(Hand(1), o.Head, 20, out T);
            yield return T;
            o.q.v -= 5;
            o.Crumbs(3, "#FFF0C2");
          }
          P.a1 = P.f1 = 0;
          P.eyes = "happy";
          yield return 0.8f;
          P.eyes = null;
        }
        break;
      case "feed":
        if (r == 0) {
          for (int i = 0; i < 3 && Mate; i++) {
            yield return MvReach(0.3);
            P.on1 = false;
            P.a1 = 1.6f;
            yield return 0.35f;
            float T;
            P.f1 = 3;
            MvCorn(Hand(1), o.OnBody(5, -3), 34, out T);
            q.v += 2;
            yield return T;
            P.a1 = P.f1 = 0;
            P.eyes = "happy";
            yield return 0.9f;
            P.eyes = null;
          }
        } else {
          double end = Now + 5.2;
          MvTo(true);
          P.turn = 26;
          while (Now < end) {
            P.ly = -0.7f;
            P.lx = 0.5f * dir;
            P.lean = -4;
            P.mouth = (Now * 0.55) % 1 < 0.6 ? "open" : "chew";
            yield return null;
          }
          P.mouth = null;
          P.eyes = "happy";
          MvSay("mv.catch", 0.8);
          yield return 1.4f;
          P.eyes = null;
        }
        break;
      case "tug":
        MvTo(true);
        P.turn = 24;
        if (r == 0) yield return MvBlanket(1, 0.7f);
        else yield return 0.7f;
        for (int i = 0; i < 3; i++) {
          bool my = i % 2 == r;
          P.eyes = my ? "strain" : "big";
          HandsTo(4.6f, 0.4f, 4);
          P.lean = my ? -8 : 7;
          mvX = 0;
          yield return For(0.7, delegate(float k) {
            HandsTo(4.6f, 0.4f, 4);
            mvX = (my ? Mside : -Mside) * 1.6f * Sin2(k * 3.14159);
            if (my) Tremble(0.25f);
          });
          q.v += my ? 3 : -2;
        }
        P.lean = 0;
        mvX = 0;
        if (r == 0) MvSay("mv.blanket");
        yield return Hold2(4.6f, 0.2f, 4, 1.8);
        P.on0 = P.on1 = P.front = false;
        P.eyes = null;
        MvLook();
        yield return Rnd(10, 16);
        if (r == 0) yield return MvBlanket(0, 0.6f);
        break;
      case "share":
        P.turn = 12;
        if (r == 0) {
          yield return Hold2(4.6f, 0.2f, 4, 0.3);
          yield return MvBlanket(1, 1.2f);
        } else yield return 1.5f;
        P.on0 = P.on1 = P.front = false;
        P.eyes = "happy";
        yield return MvShift(-Mside * 1.8f, 1);
        yield return 1.2f;
        P.eyes = null;
        MvLook();
        yield return Rnd(14, 26);
        if (r == 0) yield return MvBlanket(0, 0.8f);
        break;
      case "blankethead":
        P.turn = 8;
        if (r == 0) yield return MvBlanket(1.0f, 0.4f);
        else yield return 0.4f;
        P.eyes = "big";
        Couch cb0 = c;
        for (int i = 0; i < 2; i++) {
          if (r == 0) yield return MvBlanket(1.72f, 0.3f);
          else yield return 0.3f;
          Tremble(0.3f);
          yield return 1.3f;
          if (r == 0) yield return MvBlanket(1.15f, 0.7f);
          else yield return 0.7f;
          P.lx = i == 0 ? 0.7f : -0.7f;
          yield return 0.9f;
        }
        if (r == 1) MvSay("mv.gone");
        yield return 1.3f;
        if (r == 0) yield return MvBlanket(0, 0.6f);
        P.eyes = null;
        break;
      case "sleepon":
        if (r == 0) {
          P.eyes = "sleepy";
          P.lid = 0.5f;
          for (int i = 0; i < 2; i++) {
            yield return For(1.3, delegate(float k) {
              P.lean = 9 * Ease(k);
              P.q = -0.05f * k;
            });
            q.v += 3;
            P.lean = 0;
            yield return 0.6f;
          }
          P.eyes = "sleep";
          yield return MvShift(-Mside * 3.4f, 0.5f);
          P.lean = 15;
          double end = Now + Rnd(9, 16), z = 0;
          while (Now < end && Mate) {
            P.lean = 15;
            P.q = 0.03f * Sin2(Now * 2);
            if (Now > z) {
              z = Now + 1.5;
              K.Zed(this, Head.x, Head.y - 3 * u);
            }
            yield return null;
          }
          P.lean = 0;
          P.eyes = "big";
          q.v += 6;
          yield return 0.6f;
          P.eyes = null;
          P.lid = 0;
          MvSay("mv.awake");
          yield return 1.6f;
        } else {
          yield return 5.6f;
          P.turn = 10;
          P.lx = -Mside * 0.9f;
          P.ly = 0;
          P.eyes = "big";
          yield return 1.0f;
          P.eyes = null;
          yield return 0.8f;
          MvLook();
          P.lean = -3;
          P.eyes = "happy";
          yield return 4.5f;
          P.eyes = null;
          P.lean = 0;
        }
        break;
      case "stack":
        if (r == 0) {
          P.eyes = "sleep";
          P.mouth = "open";
          P.lean = 0;
          P.turn = 4;
          double end = Now + 9, z = 0;
          while (Now < end) {
            P.q = 0.05f * Sin2(Now * 2.2);
            if (Now > z) {
              z = Now + 1.6;
              K.Zed(this, Head.x + 5 * u * dir, Head.y - 2 * u);
            }
            yield return null;
          }
          P.mouth = "chew";
          P.eyes = "big";
          q.v += 8;
          yield return 0.5f;
          Crumbs(6, "#FFF0C2");
          MvSay("mv.awake");
          yield return 1.7f;
          P.mouth = null;
          P.eyes = null;
        } else {
          P.eyes = "sly";
          MvTo(true);
          for (int i = 0; i < 4; i++) {
            yield return MvReach(0.3);
            P.on1 = P.front = false;
            P.turn = 30;
            P.a1 = 1.6f;
            P.f1 = 2.4f;
            P.lean = 7;
            yield return 0.35f;
            if (Mate) {
              float T;
              MvCorn(Hand(1), i == 3 ? o.OnBody(5, -3) : o.Head, 8, out T);
              yield return T;
              o.q.v -= 1;
            }
            P.f1 = 0;
            P.lean = 0;
            yield return 0.5f;
          }
          P.a1 = 0;
          MvLook();
          P.turn = 7;
          yield return 2;
          P.eyes = "happy";
          yield return 1.4f;
          P.eyes = null;
        }
        break;
      case "shh":
        if (r == 0) {
          P.turn = 26;
          P.mouth = "grin";
          for (int i = 0; i < 4; i++) {
            q.v += 2;
            P.a1 = 1.2f;
            yield return 0.2f;
            P.a1 = 0.6f;
            yield return 0.22f;
          }
          MvSay("mv.chatter");
          P.mouth = null;
          yield return 2.1f;
          P.eyes = "big";
          yield return Hold(5.0f, -2.6f, 1.8);
          P.on1 = P.front = false;
          P.eyes = null;
        } else {
          yield return 2.5f;
          P.turn = 34;
          P.eyes = "grumpy";
          P.lean = 6;
          yield return Hold(5.6f, -2.8f, 0.4);
          if (!Mv.Quiet) SayV("mv.shh", 2);
          yield return Hold(5.6f, -2.8f, 1.6);
          P.on1 = P.front = false;
          P.lean = 0;
          P.eyes = null;
        }
        break;
      case "armaround":
        if (r == 0) {
          MvTo(true);
          P.turn = 10;
          yield return MvShift(-Mside * 2.4f, 0.6f);
          yield return For(0.9, delegate(float k) {
            P.a1 = 2.2f * Ease(k * 1.6f);
            P.q = 0.05f * k;
          });
          P.a1 = 1.0f;
          P.f1 = 3;
          P.lean = 6;
          P.eyes = "happy";
          yield return Rnd(4, 8);
          P.a1 = P.f1 = 0;
          P.lean = 0;
          P.eyes = null;
        } else {
          yield return 1.6f;
          P.lx = -Mside;
          P.ly = -0.1f;
          yield return 0.9f;
          P.blush = true;
          yield return MvShift(-Mside * 1.4f, 0.3f);
          P.lean = 4;
          MvLook();
          yield return Rnd(3, 6);
          P.blush = false;
          P.lean = 0;
        }
        break;
      case "hold":
        P.eyes = "big";
        MvTo(true);
        P.turn = 20;
        yield return MvShift(-Mside * 3.4f, 1);
        P.a0 = P.a1 = 1.0f;
        P.f0 = P.f1 = 2.6f;
        P.lean = 6;
        yield return For(2.6, delegate(float k) {
          Tremble(0.35f);
          P.ly = -0.9f;
        });
        P.a0 = P.a1 = P.f0 = P.f1 = 0;
        P.lean = 0;
        P.turn = 30;
        P.ly = 0;
        P.lx = dir;
        yield return 0.7f;
        P.turn = 10;
        P.eyes = null;
        if (r == 0) MvSay("mv.notscared");
        P.blush = true;
        yield return 1.5f;
        P.blush = false;
        break;
      case "nodalong":
        {
          float ph = K.Music ? 0 : 0;
          for (double e = 0; e < 7.5; e = Now - t0) {
            float b = K.Music ? (float)K.BeatPhase(Now) * 6.2832f : (float)e * 7.2f;
            P.lean = (r == 0 ? 1 : -1) * dir * 5 * Sin2(b * 0.5f + ph);
            P.q = 0.05f * Sin2(b);
            P.eyes = e > 1.5 ? "happy" : null;
            if (e > 2 && Chance(0.02)) Note(5);
            yield return null;
          }
          P.lean = P.q = 0;
          P.eyes = null;
          break;
        }
      case "candles":
        MvTo(false);
        yield return Fetch(1, "candle");
        P.turn = 4;
        P.a1 = 2.2f;
        P.eyes = "happy";
        for (double e = 0; e < 7; e = Now - t0) {
          float w = Sin2(Now * 2.4);
          P.lean = 7 * w * dir;
          P.bx = 0.7f * w;
          yield return null;
        }
        P.lean = 0;
        P.bx = 0;
        if (r == 0) MvSay("mv.candle");
        yield return 1.2f;
        P.eyes = null;
        P.a1 = 0;
        yield return Stow(1);
        break;
      case "swap":
        if (r == 0) {
          MvTo(true);
          P.turn = 30;
          yield return 0.3f;
          MvSay("mv.swap");
          yield return 1.5f;
        } else {
          yield return 1.0f;
          P.turn = 30;
          yield return 0.9f;
        }
        x0 = -Mside * 2 * Couch.SIT;
        {
          float hi = r == 0 ? 15 : 3;
          P.turn = 60;
          q.v += 4;
          yield return MvShift(x0, hi);
        }
        dir = Mside;
        P.turn = 10;
        P.ly = -0.9f;
        yield return 1.4f;
        P.lx = 0.5f;
        yield return 1.0f;
        P.eyes = "grumpy";
        P.turn = 20;
        yield return 0.9f;
        if (r == 1) MvSay("mv.swapback");
        yield return 1.5f;
        P.eyes = null;
        P.turn = 60;
        yield return MvShift(0, r == 0 ? 3 : 15);
        yield return 0.5f;
        break;
      case "highfive":
        MvTo(true);
        P.turn = 30;
        P.eyes = "happy";
        P.a1 = 2.0f;
        P.f1 = 0.4f;
        yield return MvShift(-Mside * 2, 1);
        yield return 0.25f;
        P.f1 = 3;
        P.lean = 5;
        yield return 0.12f;
        if (r == 0) {
          V h = Hand(1);
          K.Spark(h.x, h.y, 6);
        }
        q.v -= 3;
        yield return 0.3f;
        P.a1 = P.f1 = 0;
        P.lean = 0;
        if (r == 0) MvSay("mv.yes", 0.6);
        yield return 1.1f;
        P.eyes = null;
        break;
      case "pizza":
        if (r == 0) {
          yield return Fetch(1, "pizza3");
          P.a1 = 1.2f;
          P.f1 = 2.6f;
          MvTo(true);
          P.turn = 30;
          MvSay("mv.half");
          yield return 1.6f;
          for (int i = 0; i < 3; i++) {
            hold[1].n = i + 1;
            q.v += 1;
            yield return 1.5f;
          }
          P.h1 = null;
          P.a1 = P.f1 = 0;
          P.mouth = "chew";
          yield return 1.6f;
          P.mouth = null;
        } else {
          yield return 2.2f;
          for (int i = 0; i < 3; i++) {
            MvTo(true);
            P.turn = 34;
            P.a1 = 1.1f;
            P.f1 = 3;
            yield return 0.3f;
            Take(1, "wedge");
            P.turn = 12;
            MvLook();
            for (int j = 1; j < 4; j++) {
              yield return Hold(5.4f, -2.2f, 0.12);
              hold[1].n = j;
              Crumbs(2, "#E9B24A");
              P.mouth = "chew";
              yield return Hold(7, -0.8f, 0.18);
            }
            P.h1 = null;
            P.on1 = P.front = false;
            yield return 0.4f;
          }
          P.puff = true;
          P.mouth = null;
          yield return 1.3f;
          P.puff = false;
        }
        break;
      case "selfie":
        MvTo(true);
        P.turn = 6;
        if (r == 0) {
          yield return Fetch(1, "camera");
          P.a1 = 2.0f;
          P.f1 = 1.5f;
        } else yield return 0.6f;
        yield return MvShift(-Mside * 3, 1);
        P.lx = r == 0 ? 0 : -Mside * 0.5f;
        P.ly = -0.3f;
        P.eyes = "happy";
        P.mouth = "grin";
        P.lean = 7;
        yield return 1.2f;
        if (r == 0) {
          V h = Hand(1);
          K.Spark(h.x, h.y - u, 8, Color.White);
          q.v += 1;
        }
        yield return 0.5f;
        P.mouth = null;
        P.lean = 0;
        if (r == 1) {
          P.eyes = "swirl";
          yield return 0.8f;
          MvSay("mv.blinked");
          yield return 1.4f;
        } else {
          P.a1 = 0.8f;
          P.ly = 0.6f;
          yield return 1.8f;
          yield return Stow(1);
        }
        P.eyes = null;
        break;
      case "whisper":
        if (r == 0) {
          MvTo(true);
          yield return MvShift(-Mside * 2.4f, 0.6f);
          P.turn = 38;
          P.eyes = "sly";
          P.lean = 8;
          yield return Hold(6.6f, -3, 0.4);
          if (!Mv.Quiet) SayV("mv.whisper", 2);
          yield return Hold(6.6f, -3, 2.4);
          P.on1 = P.front = false;
          P.lean = 0;
          P.eyes = null;
        } else {
          yield return 1.2f;
          P.lx = -Mside;
          P.lean = 5;
          yield return 2.2f;
          P.lean = 0;
          if (Chance(0.5)) {
            P.eyes = "big";
            P.mouth = "o";
            q.v += 5;
            yield return 1.0f;
            P.mouth = null;
            P.eyes = null;
          } else yield return Gest("laugh");
        }
        break;
      case "cards":
        yield return r * 0.4f;
        yield return MvCard(r, false);
        break;
      case "remotewar":
        if (r == 0) {
          yield return Fetch(1, "remote");
          P.a1 = 1.5f;
          P.f1 = 2;
          MvTo(true);
          yield return 0.8f;
        } else {
          yield return 1.1f;
          MvTo(true);
          P.turn = 34;
          MvSay("mv.giveme");
        }
        P.turn = 28;
        for (int i = 0; i < 5; i++) {
          bool my = i % 2 == r;
          P.a1 = 1.2f;
          P.f1 = 3;
          P.eyes = "strain";
          yield return For(0.45, delegate(float k) {
            mvX = (my ? Mside : -Mside) * 1.4f * Sin2(k * 3.14159);
            P.lean = my ? -7 : 8;
          });
        }
        mvX = 0;
        P.lean = 0;
        if (r == 0) {
          Thing z = Toss(1, dir * 6 * s, -330 * s, 500);
          z.Let();
        }
        P.a1 = P.f1 = 0;
        P.eyes = "big";
        P.ly = -1;
        yield return 1.0f;
        P.eyes = null;
        if (r == 0) MvSay("mv.nobody");
        yield return 1.6f;
        break;
      case "copy":
        {
          string[] g = { "tilt", "nod", "wiggle", "puff", "armsup", "bounce" };
          for (int i = 0; i < 3; i++) {
            string z = g[(i * 2 + (int)(K.tNow / 60)) % g.Length];
            if (r == 1) { yield return 0.7f; }
            yield return Gest(z);
            MvDown();
            if (r == 0) {
              P.lx = -Mside;
              P.ly = 0;
              yield return 0.8f;
            }
          }
          if (r == 0) {
            P.eyes = "grumpy";
            MvSay("mv.copy");
            yield return 1.6f;
          } else {
            P.eyes = "happy";
            yield return 1.2f;
          }
          P.eyes = null;
          break;
        }
      case "leanin":
        P.eyes = "big";
        P.turn = 0;
        yield return For(3.5, delegate(float k) {
          P.q = 0.1f * Ease(k);
          P.lean = 0;
          P.ly = -1;
          mvX = -Mside * 2.2f * Ease(k);
        });
        yield return Rnd(2.5, 4.5);
        if (r == 0) {
          q.v += 6;
          P.mouth = "o";
          yield return 0.4f;
          P.mouth = null;
        } else yield return 0.6f;
        P.q = 0;
        P.eyes = null;
        break;
      case "dozeon":
        P.eyes = "sleepy";
        P.lid = 0.5f;
        yield return Rnd(1.5, 2.5);
        P.eyes = "sleep";
        P.lid = 0;
        yield return MvShift(-Mside * 3, 0.3f);
        {
          double end = Now + (r == 0 ? 14 : 11), z = Now + r;
          while (Now < end) {
            P.lean = 13;
            P.q = 0.03f * Sin2(Now * 2 + r);
            if (Now > z) {
              z = Now + 2.2;
              K.Zed(this, Head.x, Head.y - 3 * u);
            }
            yield return null;
          }
        }
        P.lean = 0;
        P.eyes = "big";
        q.v += 5;
        yield return 0.7f;
        P.eyes = null;
        if (r == 0) MvSay("mv.awake");
        yield return 1.4f;
        break;
      case "pillow":
        MvTo(false);
        P.turn = 14;
        if (r == 0) {
          yield return Fetch(1, "pillow");
          yield return Hold2(6.2f, -0.6f, 4, 2.5);
          P.eyes = "closed";
          yield return Hold2(6.2f, -0.6f, 4, 2.5);
          P.eyes = null;
          yield return Hold2(6.2f, -0.6f, 4, 3.2);
          P.on0 = P.on1 = P.front = false;
          if (Mate) {
            MvTo(true);
            P.turn = 30;
            P.f1 = 3;
            P.a1 = 1.6f;
            yield return 0.4f;
          }
          P.h1 = null;
          P.a1 = P.f1 = 0;
          yield return 2;
        } else {
          yield return 4.5f;
          P.lx = -Mside;
          P.ly = 0.2f;
          yield return 1.2f;
          MvSay("mv.wantthat");
          P.eyes = "sad";
          yield return 3.2f;
          Take(1, "pillow");
          P.eyes = "happy";
          yield return Hold2(6.2f, -0.6f, 4, 3);
          P.on0 = P.on1 = P.front = false;
          yield return Stow(1);
          P.eyes = null;
        }
        break;
      case "popfall":
        if (r == 0) {
          yield return MvReach(0.35);
          P.lean = 13;
          P.eyes = "big";
          c.jolt = 0.4f;
          MvPops(14, 60);
          q.v += 5;
          yield return 0.6f;
          P.on1 = P.front = false;
          P.lean = 0;
          P.a0 = P.a1 = 1.2f;
          MvSay("mv.oops");
          yield return 1.6f;
          P.a0 = P.a1 = 0;
          P.eyes = null;
        } else {
          yield return 0.7f;
          P.eyes = "big";
          P.ly = 0.8f;
          P.lx = -Mside * 0.5f;
          yield return 1.4f;
          P.eyes = "closed";
          yield return Hold(5.4f, -5, 1.3);
          P.on1 = P.front = false;
          P.eyes = null;
          for (int i = 0; i < 2; i++) {
            P.ly = 0.9f;
            P.lean = 9;
            yield return 0.3f;
            P.lean = 0;
            P.mouth = "chew";
            yield return 0.8f;
          }
          P.mouth = null;
        }
        break;

      // ---------- big ones ----------
      case "ovation":
        yield return r * 0.35f;
        MvUp();
        q.v += 5;
        P.eyes = "happy";
        P.a0 = P.a1 = 0;
        yield return 0.3f;
        if (r == 0) SayV("mv.bravo", 1);
        {
          double end = Now + 5.5;
          while (Now < end) {
            HandsTo(6.4f, -1.4f, 1 + 4 * Math.Abs(Sin2(Now * 15)));
            P.q = 0.04f * Sin2(Now * 15);
            P.ly = -0.9f;
            if (r == 0 && Chance(0.05)) {
              V h = Head;
              PFx f = K.Fx("confetti", h.x + Rnd(-14, 14) * u, h.y - 16 * u);
              f.vy = 40 * s;
              f.g = 40 * s;
              f.life = 0.8f;
              f.col = Ink.H(new string[] { "#FF8FB1", "#FFD25A", "#8CE0FF" }[rnd.Next(3)]);
            }
            yield return null;
          }
        }
        P.on0 = P.on1 = P.front = false;
        yield return Gest("bow");
        yield return 0.4f;
        MvDown();
        q.v -= 4;
        c.Sink(Mside);
        P.eyes = "happy";
        yield return 1.2f;
        P.eyes = null;
        break;
      case "scene":
        if (r == 0) SayV("mv.scene");
        yield return 1.6f;
        MvUp();
        q.v += 4;
        yield return 0.4f;
        yield return Fetch(1, "wand");
        MvTo(true);
        P.turn = 44;
        for (int i = 0; i < 5; i++) {
          bool my = i % 2 == r;
          P.a1 = my ? 1.9f : 1.2f;
          P.f1 = my ? 3 : 0.6f;
          P.eyes = my ? "strain" : "big";
          float d0 = mvX, d1 = my ? -Mside * 3 : Mside * 1.4f;
          yield return For(0.34, delegate(float k) {
            mvX = Lerp(d0, d1, Ease(k));
            mvY = 2.5f * Sin2(k * 3.14159);
          });
          mvY = 0;
          if (my) {
            V h = Hand(1);
            K.Spark(h.x, h.y - 3 * u, 4);
          }
          yield return 0.34f;
        }
        mvY = 0;
        if (r == 0) {
          P.a1 = 2.3f;
          P.eyes = "star";
          mvX = 0;
          yield return 1.2f;
          SayV("mv.win");
          yield return 1.8f;
        } else {
          P.h1 = null;
          P.eyes = "x";
          P.a0 = P.a1 = 1.2f;
          roll = 60 * Mside;
          yield return 0.8f;
          P.ly = 0;
          yield return 2.0f;
          roll = float.NaN;
          P.eyes = null;
        }
        P.a0 = P.a1 = P.f1 = 0;
        yield return 0.3f;
        if (P.h1 != null) yield return Stow(1);
        yield return Gest("bow");
        P.h1 = null;
        break;
      case "shadow":
        if (r == 0) {
          yield return For(0.8, delegate(float k) { c.sheet = Ease(k); });
          SayV("mv.shadow");
        } else yield return 1.0f;
        MvUp();
        q.v += 3;
        P.turn = 170;
        yield return 0.6f;
        for (int i = 0; i < 4; i++) {
          if (r == 0) c.shape = i + 1;
          float a = i % 2 == 0 ? 2.4f : 1.4f;
          yield return For(1.0, delegate(float k) {
            P.a0 = a + 0.5f * Sin2(k * 14);
            P.a1 = a - 0.5f * Sin2(k * 14 + r);
            mvX = -Mside * (r == 0 ? 3.5f : 2) * Sin2(k * 3.14159);
            P.lean = 9 * Sin2(k * 6.28);
          });
        }
        P.a0 = P.a1 = 0;
        P.lean = 0;
        mvX = 0;
        P.turn = 8;
        yield return Gest("bow");
        MvDown();
        q.v -= 3;
        if (r == 0) c.shape = 0;
        if (r == 0)
          yield return For(0.6, delegate(float k) { c.sheet = 1 - Ease(k); });
        c.sheet = r == 0 ? 0 : c.sheet;
        yield return 0.8f;
        break;
      case "usher":
        if (r == 0) {
          MvUp();
          q.v += 3;
          mvHat = mvHat ?? null;
          yield return 0.3f;
          yield return Fetch(1, "torch");
          hold[1].a = 1;
          P.a1 = 1.2f;
          P.f1 = 2.6f;
          MvTo(true);
          P.turn = 40;
          yield return MvShift(-Mside * 5, 2);
          P.eyes = "sly";
          yield return 0.5f;
          SayV("mv.usher");
          yield return For(2.4, delegate(float k) {
            P.a1 = 1.2f + 0.3f * Sin2(k * 9);
            P.lean = 6;
          });
          P.lean = 0;
          yield return 1.8f;
          P.eyes = null;
          yield return MvShift(0, 3);
          yield return Stow(1);
          MvDown();
        } else {
          yield return 2.2f;
          P.eyes = "strain";
          P.a1 = 1.6f;
          P.f1 = 1.4f;
          P.turn = 26;
          yield return 1.9f;
          P.eyes = null;
          P.a1 = P.f1 = 0;
          yield return Fetch(1, "ticket");
          P.a1 = 1.7f;
          P.f1 = 2.4f;
          if (Chance(0.8)) SayV("mv.ticket2");
          yield return 2.4f;
          P.h1 = null;
          P.a1 = P.f1 = 0;
        }
        break;
      case "pillowfight":
        yield return r * 0.3f;
        yield return Fetch(1, "pillow");
        if (r == 0) SayV("mv.fight");
        MvTo(true);
        P.turn = 32;
        yield return 0.7f;
        for (int i = 0; i < 7; i++) {
          bool my = i % 2 == r;
          if (my) {
            P.eyes = "happy";
            P.a1 = 2.5f;
            P.f1 = 0;
            yield return 0.22f;
            P.a1 = 1.7f;
            P.f1 = 3;
            P.lean = 10;
            q.v += 2;
            yield return 0.12f;
            V h = Hand(1);
            for (int j = 0; j < 4; j++) {
              PFx f = K.Fx("dust", h.x + Rnd(-3, 3) * u, h.y - 3 * u);
              f.vx = Rnd(-40, 40) * s;
              f.vy = -Rnd(20, 70) * s;
              f.g = 60 * s;
              f.life = Rnd(0.6, 1.1);
              f.col = Color.White;
            }
            yield return 0.12f;
            P.lean = 0;
          } else {
            yield return 0.34f;
            P.eyes = "closed";
            q.v -= 6;
            P.lean = -11;
            mvX = Mside * 1.4f;
            yield return 0.12f;
            P.lean = 0;
            mvX = 0;
          }
        }
        P.a1 = 0.6f;
        P.eyes = r == 0 ? "happy" : "swirl";
        yield return 1.2f;
        if (r == 1) SayV("mv.peace");
        P.eyes = null;
        yield return 1.7f;
        yield return Stow(1);
        break;
      case "dance":
        if (r == 0) SayV("mv.dance");
        yield return 1.1f;
        MvUp();
        q.v += 4;
        yield return 0.3f;
        P.eyes = "happy";
        for (double e = 0; e < 8; e = Now - t0 - 1.4) {
          float b = K.Music ? (float)(K.BeatCount(Now) + K.BeatPhase(Now)) * 3.14159f : (float)e * 7.4f;
          int sd = Sin2(b) > 0 ? 1 : -1;
          P.lean = 9 * Sin2(b);
          P.bx = 0.9f * Sin2(b);
          P.a0 = 1.3f + 0.9f * Sin2(b);
          P.a1 = 1.3f - 0.9f * Sin2(b);
          P.q = 0.06f * Sin2(b * 2);
          P.turn = e > 3 && e < 5 ? (float)((e - 3) * 180) % 360 : 10 * sd;
          mvY = 1.6f * Math.Abs(Sin2(b));
          if (Chance(0.02)) Note(4);
          yield return null;
        }
        mvY = 0;
        P.lean = P.bx = P.q = 0;
        P.turn = 0;
        P.a0 = P.a1 = 2.3f;
        q.v += 4;
        yield return 0.9f;
        P.a0 = P.a1 = 0;
        MvDown();
        q.v -= 5;
        c.Sink(Mside);
        yield return 0.8f;
        break;
      case "explosion":
        if (r == 0) {
          MvTo(true);
          P.turn = 38;
          P.ly = 0.6f;
          P.eyes = "big";
          SayV("mv.rumble");
        } else {
          MvTo(true);
          P.turn = 30;
          P.ly = 0.5f;
        }
        yield return For(2.0, delegate(float k) {
          c.jolt = 0.3f + 0.7f * k;
          if (r == 0 && Chance(0.12 + 0.2 * k)) MvPops(1, 40);
        });
        if (r == 0) {
          c.pop = 1;
          for (int i = 0; i < 6; i++) {
            MvPops(12, 130);
            yield return 0.13f;
          }
        } else {
          P.a0 = P.a1 = 2.2f;
          P.eyes = "big";
          yield return For(0.5, delegate(float k) { mvY = 9 * Sin2(k * 3.14159); });
          mvY = 0;
          q.v -= 6;
          P.a0 = P.a1 = 0;
        }
        c.pop = 0.5f;
        P.eyes = "star";
        P.mouth = "open";
        P.ly = -1;
        yield return 1.0f;
        P.mouth = "chew";
        if (r == 1) SayV("mv.raining");
        yield return 2.0f;
        P.mouth = null;
        P.eyes = null;
        break;
      case "intermission":
        if (r == 0) {
          yield return Fetch(1, "bell");
          P.a1 = 1.9f;
          for (int i = 0; i < 6; i++) {
            P.f1 = i % 2 == 0 ? 1.4f : -0.4f;
            hold[1].a = i % 2 == 0 ? 20 : -20;
            q.v += 1;
            yield return 0.16f;
          }
          P.f1 = 0;
          SayV("mv.break", 1);
          yield return 1.6f;
          yield return Stow(1);
          P.a0 = P.a1 = 2.2f;
          P.q = 0.12f;
          P.eyes = "closed";
          yield return 1;
          P.a0 = P.a1 = P.q = 0;
          P.eyes = null;
          MvUp();
          for (int i = 0; i < 4; i++) {
            P.hip = 1.6f;
            yield return 0.3f;
            P.hip = 3;
            q.v += 2;
            yield return 0.3f;
          }
          MvDown();
          SayV("mv.breakover");
          yield return 1.7f;
        } else {
          yield return 2;
          P.eyes = "big";
          yield return 0.7f;
          P.eyes = null;
          yield return Fetch(1, "soda");
          yield return Hold(5, -1.6f, 1.8);
          P.on1 = P.front = false;
          yield return Stow(1);
          yield return MvReach(0.3);
          yield return MvEat(1.5);
          yield return MvReach(0.3);
          yield return MvEat(1.2);
        }
        break;
    }
  }
  IEnumerator Hidden2(double sec) {
    P.eyes = "closed";
    yield return Hold2(4.6f, -4.8f, 5, sec);
    P.on0 = P.on1 = P.front = false;
    P.eyes = "big";
    yield return 0.8f;
    P.eyes = null;
  }
  IEnumerator Hold3(double sec) {
    double t0 = Now;
    while (Now - t0 < sec && Mc != null) {
      V p = Mc.Pop();
      P.on1 = P.front = true;
      P.w1 = new PointF(p.x, p.y);
      yield return null;
    }
  }
  // a number held up. all: they mean the whole film, so there is a word about it
  IEnumerator MvCard(int r, bool all) {
    MvTo(false);
    yield return Fetch(1, "score");
    hold[1].n = who == 1 ? rnd.Next(7, 11) : Chance(0.2) ? 10 : rnd.Next(1, 7);
    P.turn = 8;
    P.a1 = 2.1f;
    P.f1 = 0.8f;
    P.ly = 0;
    q.v += 3;
    P.eyes = who == 1 ? "happy" : "sly";
    yield return 1.0f;
    int n = hold[1].n;
    if (r == 0) {
      if (!Mv.Quiet) SayV(n >= 7 ? "mv.good" : "mv.bad", 0, n);
    } else {
      P.lx = -Mside;
      if (Mate && Math.Abs(Mo.hold[1].n - n) > 3) { P.eyes = "big"; }
    }
    yield return 1.8f;
    if (r == 1) { if (all || Chance(0.5)) { if (!Mv.Quiet) SayV(n >= 7 ? "mv.good" : "mv.bad", 0, n); } }
    yield return 1.7f;
    P.eyes = null;
    P.a1 = P.f1 = 0;
    yield return Stow(1);
  }
}

// ================= what they need for it =================
static partial class Props {
  static partial void Box11() {
    Film2();
    Mat dark = Mat.Of("#2B2D38", 0), grip = Mat.Of("#3C3F50", 0), white = Mat.Of("#F4F1FF", 0), red =
        Mat.Glow("#FF5A5A"), lamp = Mat.Glow("#FFF3B0"), card = Mat.Of("#F6D77A", 0), blue = Mat.Of("#5B8DEF", 0),
        blue2 = Mat.Of("#7FA8F7", 0), paper = Mat.Of("#FFFDF2", 0), line = Mat.Glow("#8FA3C8"), cover =
        Mat.Of("#8C3B4A", 0);
    // the remote. It does nothing at all
    Add("remote", 2.2f, 8.4f, 0, -1.4f, delegate(Look q) {
      Kit.Box(dark, -1.2f, -7.4f, -1.7f, 1.2f, 0.8f, 1.7f);
      Kit.Box(grip, 1.0f, -7.0f, -1.3f, 1.5f, 0.4f, 1.3f);
      Kit.Dot(red, 1.6f, -6.2f, 0, 1, 1, 3, 1);
      for (int i = 0; i < 3; i++)
        for (int j = -1; j < 2; j += 2) Kit.Dot(white, 1.6f, -4.4f + i * 1.7f, j * 0.8f, 1, 1, 3, 0.8f);
    }).See(60, 12);
    // a torch: a = 1: it is on
    Add("torch", 2.6f, 9, 0, -2, delegate(Look q) {
      Kit.Push();
      Kit.TurnZ(-62);
      Kit.Lathe(dark, new float[] { 2.4f, 1.3f, -4.6f, 1.3f, -5.6f, 2.4f, -7.4f, 2.5f }, null, true, 16);
      Kit.Lathe(q.a > 0 ? lamp : grip, new float[] { -7.4f, 2.1f, -7.6f, 0.1f });
      if (q.a > 0) {
        Kit.Glass(0.72f, 0.6f);
        Kit.Lathe(lamp, new float[] { -7.8f, 2.1f, -19, 6.4f }, null, true, 18);
        Kit.Glass(0);
      }
      Kit.Pop();
    }).See(80, 8);
    Add("pillow", 6.2f, 9, 0, -4.4f, delegate(Look q) {
      Kit.Ball(blue, 0, -1, 0, 2.8f, 4.9f, 5.6f);
      for (int i = -1; i < 2; i += 2)
        for (int j = -1; j < 2; j += 2) Kit.Ball(blue2, 0, -1 + i * 4.2f, j * 4.8f, 1.1f, 1.1f, 1.1f);
      Kit.Dot(white, 2.8f, -1, 0, 1, 1, 3, 1);
    }).See(56, 8).Hop(0.2f);
    Add("tissue", 3, 6, 0, -1, delegate(Look q) {
      Kit.Cloth(white, 9, 7, delegate(float a, float b) {
        return new V3(1.2f * Sn(a * 7 + b * 4) * b, 4.6f * b - 1.2f, (a - 0.5f) * (2 + 5.4f * b));
      });
    }).See(50, 4);
    Add("ticket", 0.6f, 6.4f, 0, -1, delegate(Look q) {
      if (q.held) Kit.Facing(1);
      Kit.Move(0, -2.4f, 0);
      Kit.Card("yyyyyyyyy/y.kkkkk.y/yyyyyyyyy/y.kkkkk.y/yyyyyyyyy".Replace('.', 'y'), 0.6f, 0.5f);
    }).See(0, 6);
    Add("pad", 3.6f, 8, 0, -1.6f, delegate(Look q) {
      Kit.Push();
      Kit.TurnZ(18);
      Kit.Box(cover, -0.6f, -6.6f, -2.9f, 0.2f, 1.0f, 2.9f);
      Kit.Box(paper, 0.2f, -6.2f, -2.5f, 0.7f, 0.6f, 2.5f);
      for (int i = 0; i < 3; i++)
        Kit.Line(line, 0.9f, -5 + i * 1.6f, -1.7f, 0.9f, -5 + i * 1.6f, 1.7f - i * 0.6f, 1, 3);
      Kit.Pop();
    }).See(48, 10);
    Add("flag", 7, 17, 0, -2, delegate(Look q) {
      if (q.held) Kit.Facing(1);
      Kit.Tube(OAK, 0, 1, 0, 0, -15, 0, 0.6f, 0.6f, null, 8);
      Kit.Cloth(null, 12, 7, delegate(float a, float b) {
        return new V3(0.4f + 10 * a, -14.6f + 6.4f * b + 0.7f * Sn(q.t * 8 - a * 6) * a,
            1.1f * Sn(q.t * 8 - a * 6) * a);
      }, delegate(float a, float b, float f) { return (int)(a * 4) % 2 == 0 ? RED : card; });
    }).See(90, 4);
  }
  static void Film2() {
    // 3D glasses, folded out, and a slice of pizza seen from above: n bites are gone
    Add("shades3", 4.6f, 5, 0, -2, delegate(Look q) {
      if (q.held) Kit.Facing(1);
      Kit.Card("wwwwwwwww/wrrrwbbbw/wrrrwbbbw/.www.www.", 0.6f, 0.4f);
    }).See(0, 6);
    // the whole pizza, held up. n = 0..4 quarters are gone
    Add("pizza3", 6, 12, 0, -5, delegate(Look q) {
      if (q.held) Kit.Facing(1);
      string[] r = { "...ooooo...", ".ooyyryyoo.", ".oyryyyyro.", "oyyyyryyyyo", "oyryyyyyryo", "oyyyryyyyyo",
          "oryyyyyryyo", "oyyyyryyyyo", ".oyryyyyro.", ".ooyyyryoo.", "...ooooo..." };
      string[] z = new string[11];
      for (int j = 0; j < 11; j++) {
        char[] a = r[j].ToCharArray();
        for (int i = 0; i < 11; i++) {
          int k = j < 6 ? i > 5 ? 0 : 3 : i > 5 ? 1 : 2;
          if (k < q.n) a[i] = '.';
        }
        z[j] = new string(a);
      }
      Kit.Move(0, 0.5f, 0);
      Kit.Card(string.Join("/", z), 0.6f, 0.5f);
    }).See(0, 6);
    Add("wedge", 4.2f, 9, 0, -3, delegate(Look q) {
      if (q.held) Kit.Facing(1);
      string[] r = { "ooooooo", "oyyryyo", ".yryyy.", ".yyyry.", "..yyy..", "..ryy..", "...y..." };
      int n = Math.Max(0, Math.Min(5, q.n + (q.n > 0 ? 1 : 0)));
      string[] z = new string[7 - n];
      Array.Copy(r, z, 7 - n);
      Kit.Move(0, -3 + (7 - n), 0);
      Kit.Card(string.Join("/", z), 0.6f, 0.5f);
    }).See(0, 6);
  }
  static float Sn(double a) { return (float)Math.Sin(a); }
}
