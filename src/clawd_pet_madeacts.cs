// Clawd the desktop pet, the toy box: what the two of them do with the things they have made (clawd_pet_made.cs).
//   MadeStep    twice a second: is there something to put right, is it time for a look
//   HangUp      from his paws to its place: a picture leans with the others, the snowman is pushed there
//   MadeTidy, MadeRight, MadeWipe     it has no place yet | it has fallen over | it is black from the bang
//   MadeLook, MadeShow, MadeSign      he looks at an old one and is proud of it | shows it to the other one | signs a picture
//   MadeGiven, MadeTaken, MadeGone    the owner drops it on him | takes it out of his paws | throws it away
// The words: clawd_pet_toylines7.cs. Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;

partial class ToyBox {
  public partial class Gallery {
    // soon: tests and films do not wait
    double lookAt = -1, fixAt = -1, askAt;
    public int looks, fixes;
    public bool soon;
    void MadeStep() {
      if (t < askAt) return;
      askAt = t + 0.5;
      if (lookAt < 0) {
        lookAt = t + X.Rnd(8, 25) * 60;
        fixAt = t + X.Rnd(50, 110);
      }
      if (soon) {
        soon = false;
        lookAt = fixAt = t;
      }
      // not right after a ride: one thing at a time
      if (drag != null || X.drag != null || K.Leaving || K.Hidden || X.bar.Up || K.duo != null || K.Gone
          || K.FullFront || t < fixAt && t < lookAt || t - K.When("ride") < 75)
        return;
      foreach (Buddy b in X.Two) {
        if (!b.Free || b.bub != null || b.next != null || K.HandOn(b) || t - K.lastKeyAt < 5 || b.surf != "ground"
            || !b.Low3)
          continue;
        Work w = null;
        string what = null;
        if (t >= fixAt) {
          double age = 1e18;
          foreach (Work o in all) {
            if (!Reach(b, o)) continue;
            string q = Wrong(b, o);
            if (q == null || t - o.letAt < (q == "right" ? 60 : 20)) continue;
            double g = o.lookedAt + (q == "tidy" ? 0 : 1e9);
            if (g < age) {
              age = g;
              w = o;
              what = q;
            }
          }
          if (w != null) fixAt = t + X.Rnd(45, 100);
        }
        if (w == null && t >= lookAt && K.Five(t)) {
          List<Work> l = new List<Work>();
          foreach (Work o in all)
            if (Reach(b, o) && t - o.madeAt > 300) {
              l.Add(o);
              if (o.who == b.who) l.Add(o);
            }
          if (l.Count == 0) continue;
          w = l[K.rnd.Next(l.Count)];
          for (int i = 0; i < 2; i++) {
            Work o = l[K.rnd.Next(l.Count)];
            if (o.lookedAt < w.lookedAt) w = o;
          }
          Buddy h = K.Other(b);
          what = w.kind != "snowman" && h.Free && !h.Asleep && h.surf == "ground" && h.mon == b.mon && X.Chance(0.4)
              ? "show" : "look";
          lookAt = t + X.Rnd(35, 80) * 60;
        }
        if (w == null) continue;
        w.lookedAt = t;
        dirty = true;
        if (what == "look" || what == "show") looks++;
        else fixes++;
        K.Log("with a piece: " + what + " " + w.kind + " " + b.who);
        K.Tell("small", "made " + what, b.who);
        K.MyTurn(b);
        switch (what) {
          case "tidy":
            b.Do("made", 1, b.MadeTidy(w));
            break;
          case "right":
            b.Do("made", 1, b.MadeRight(w));
            break;
          case "wipe":
            b.Do("made", 1, b.MadeWipe(w));
            break;
          case "show":
            b.Do("madelook", 1, b.MadeShow(w));
            break;
          default:
            b.Do("madelook", 1, b.MadeLook(w));
            break;
        }
        K.MyTurn(null);
        return;
      }
      if (t >= fixAt) fixAt = t + 20;
    }
    public bool Reach(Buddy b, Work w) {
      return w.still && w.mon != null && w.mon == b.mon && w.by == null && float.IsNaN(w.slideTo);
    }
    // What the owner has put down himself stays there. It is only stood up again and wiped
    string Wrong(Buddy b, Work w) {
      if (!w.hand) {
        if (w.loose) return "tidy";
        if (InTheWay(w)) {
          List<float[]> no = Closed(w.mon, false);
          float x = Place(b, w, 0);
          if (!float.IsNaN(x) && Inside(no, x - w.Half, x + w.Half) < Inside(no, w.b.Lft, w.b.Rgt) - 2) return "tidy";
        }
      }
      if (w.kind != "scarf" && !w.Upright) return "right";
      return w.soot > 0.25f && w.soot < 0.93f ? "wipe" : null;
    }
    // one that is there already and that he can get at, the one nobody has looked at for the longest time
    public Work Old(string kind, Buddy b, bool his) {
      Work w = null;
      foreach (Work o in all)
        if (o.kind == kind && Reach(b, o) && (!his || o.who == b.who) && (w == null || o.lookedAt < w.lookedAt))
          w = o;
      return w;
    }
    public int CountOf(string kind) {
      int n = 0;
      foreach (Work w in all) if (w.kind == kind) n++;
      return n;
    }

    // ---------- pictures, photos, letters ----------
    // from the easel: exactly what is on it now
    public Work OffEasel(Buddy b, ToyPic p, ToyItem it, string more, int seed) {
      string rows = ToyPics.Sheet(p, p.steps.Length);
      if (more != null) rows = With(rows, more, seed);
      Work w = Make(b, "pic", p.name, rows, 0, it.b.x, it.b.Foot - 8 * it.b.k, 1);
      Take(w, b, "proxy");
      w.easel = it;
      return w;
    }
    // the rows of a picture with something more on it: his sign in the corner, or a dot that the other one has put there
    public static string With(string rows, string what, int seed) {
      string[] r = rows.Split('/');
      char[][] c = new char[r.Length][];
      for (int i = 0; i < r.Length; i++) c[i] = r[i].ToCharArray();
      if (what == "sign") {
        int j = r.Length - 4, w = c[j].Length;
        for (int i = 0; i < 4; i++) {
          int x = w - 7 + i, y = j + i % 2;
          if (y < c.Length && x > 0 && x < c[y].Length) c[y][x] = "wWGlysca".IndexOf(c[y][x]) >= 0 ? 'k' : 'w';
        }
      } else {
        int x = 5 + seed % 11, y = 4 + seed / 11 % 7;
        char k = "roynbmp"[seed % 7];
        for (int j = 0; j < 3; j++)
          for (int i = 0; i < 3; i++) if (y + j < c.Length && x + i < c[y + j].Length) c[y + j][x + i] = k;
      }
      string[] o = new string[r.Length];
      for (int i = 0; i < r.Length; i++) o[i] = new string(c[i]);
      return string.Join("/", o);
    }
    public void Redraw(Work w, string rows) {
      w.rows = rows;
      Canvas(w);
      w.key = "";
      stale = true;
      Save(false, true);
    }
    const string PHOTO =
        "wwwwwwwwwww/wcccccccwcw/wcoooooocww/wcokookoccw/wcokookoccw/woooooooocw/wcoooooocnw/wnonoonoNnw/wNoNooNoNNw/wwwwwwwwwww/wwwwwwwwwww/WWWWWWWWWWW";
    // sky and ground: by day, in the evening, at night, in the snow, indoors, in spring
    static readonly string[] LIGHT = { "cnN", "hMP", "iBv", "aWG", "sTd", "fzn" };
    public static string PhotoRows(int seed) {
      string l = LIGHT[seed % LIGHT.Length];
      return PHOTO.Replace('c', '1').Replace('n', '2').Replace('N', '3').Replace('1', l[0]).Replace('2',
          l[1]).Replace('3', l[2]);
    }
    public static string NoteRows(int seed) {
      Random r = new Random(seed);
      System.Text.StringBuilder b = new System.Text.StringBuilder("wwwwwwwW./wwwwwwwwW");
      for (int i = 0; i < 4; i++) {
        int n = i == 3 ? 3 + r.Next(3) : 4 + r.Next(4);
        b.Append("/w").Append(new string('G', n)).Append(new string('w', 8 - n));
        if (i < 3) b.Append("/wwwwwwwww");
      }
      b.Append(seed % 3 == 0 ? "/wwwwwrwrW/wwwwwwrWW" : "/wwwwwwwWW");
      return b.ToString();
    }
  }
}

partial class Buddy {
  // what is on the photo and on the letter in his paw (clawd_pet_gear.cs)
  public string snapPhoto, snapNote;
  bool Got(Work w) { return Bx.gal.Has(w, this); }
  bool Beside(Work w) { return w.still && surf == "ground" && mon == w.mon && Math.Abs(w.b.x - X) < w.Half + 15 * u; }
  void EyesOn(Work w) {
    P.lx = Cl((w.b.x - X) / (70 * s), -1, 1);
    P.ly = Cl((w.b.y - Centre.y) / (90 * s), -1, 1);
  }
  IEnumerator GoTo(Work w, float gap) {
    // not into the other one
    float far = w.Half + (7 + gap) * u;
    int d = X <= w.b.x ? -1 : 1;
    if (w.b.x + d * far < SurfMin() || w.b.x + d * far > SurfMax()) d = -d;
    Buddy h = K.Other(this);
    if (h.surf == "ground" && !h.away && h.mon == mon && Math.Abs(h.X - w.b.x - d * far) < 15 * u
        && w.b.x - d * far > SurfMin() && w.b.x - d * far < SurfMax())
      d = -d;
    float to = Cl(w.b.x + d * far, SurfMin(), SurfMax());
    yield return Go(to, Math.Abs(to - X) > 260 * s ? "trot" : "walk");
    if (surf != "ground") yield break;
    dir = w.b.x > X ? 1 : -1;
    P.turn = 42;
    yield return 0.12f;
  }
  // up over his head with both arms
  IEnumerator Lift(Work w) {
    if (!Beside(w)) yield break;
    dir = w.b.x > X ? 1 : -1;
    P.turn = 40;
    P.hip = 1.5f;
    P.lean = 9;
    P.a0 = P.a1 = 0.2f;
    P.f0 = P.f1 = 3;
    P.ly = 0.8f;
    P.lx = dir * 0.6f;
    yield return 0.32f;
    if (!Beside(w) || w.by != null) {
      P.hip = 3;
      P.lean = 0;
      DryArms();
      yield break;
    }
    P.ly = 0;
    Bx.gal.Take(w, this, "up");
    if (w.b.d.mass > 1.5f) {
      P.eyes = "strain";
      yield return 0.3f;
    }
    P.hip = 3;
    P.lean = 0;
    P.a0 = P.a1 = 2.4f;
    P.f0 = P.f1 = 0;
    q.v += 2.5f;
    yield return 0.3f;
    P.eyes = null;
    P.lx = 0;
  }
  // down on the floor at x
  IEnumerator Lower(Work w, float x) {
    if (!Got(w)) yield break;
    dir = x > X ? 1 : -1;
    P.turn = 42;
    w.how = "scene";
    float x0 = w.b.x, y0 = w.b.y, a0 = w.b.a, y1 = mon.ground - w.b.d.h * w.cell / 2;
    P.hip = 1.7f;
    P.lean = 8;
    P.f0 = P.f1 = 3;
    P.ly = 0.7f;
    double t0 = Now;
    while (Got(w) && surf == "ground" && Now - t0 < 0.34) {
      float k = Ease((float)((Now - t0) / 0.34));
      w.b.x = x0 + (x - x0) * k;
      w.b.y = y0 + (y1 - y0) * k * k;
      w.b.a = a0 * (1 - k);
      w.b.Turned();
      P.a0 = P.a1 = 2.4f - 2.2f * k;
      yield return null;
    }
    if (Got(w)) {
      w.b.x = x;
      w.b.a = 0;
      w.b.Turned();
      Bx.gal.Settle(w, true);
      q.v -= 1;
    }
    P.hip = 3;
    P.lean = 0;
    P.ly = 0;
    DryArms();
    yield return 0.2f;
  }
  // a piece that is finished gets its place, close to his own and close to the others. Every scene that makes something ends with this
  public IEnumerator HangUp(Work w) {
    if (!Got(w)) yield break;
    P.lx = P.ly = 0;
    if (w.kind == "snowman") {
      yield return PushTo(w);
      yield break;
    }
    if (surf == "ground") yield return StandUp();
    if (!Got(w)) yield break;
    if (w.how != "up") {
      P.h1 = null;
      P.on0 = P.on1 = P.front = false;
      Bx.gal.Take(w, this, "up");
    }
    P.a0 = P.a1 = 2.4f;
    P.f0 = P.f1 = 0;
    P.turn = 24;
    q.v += 2;
    yield return 0.35f;
    if (surf == "win") {
      yield return GetDown();
      if (act != null && act.prio == 2) act.prio = 1;
      P.a0 = P.a1 = 2.4f;
      P.f0 = P.f1 = 0;
    }
    if (!Got(w) || surf != "ground") yield break;
    float x = Bx.gal.Place(this, w, 0);
    if (float.IsNaN(x)) x = X + dir * (w.Half + 8 * u);
    float far = w.Half + 8 * u;
    int d = X <= x ? -1 : 1;
    if (x + d * far < SurfMin() || x + d * far > SurfMax()) d = -d;
    float to = Cl(x + d * far, SurfMin(), SurfMax());
    if (Math.Abs(to - X) > 2 * u) {
      P.eyes = who == 1 ? "happy" : null;
      yield return Go(to, w.kind == "cards" ? Math.Abs(to - X) > 260 * s ? "walk" : "sneak"
          : Math.Abs(to - X) > 500 * s ? "trot" : "walk");
    }
    if (!Got(w) || surf != "ground") yield break;
    P.eyes = w.kind == "cards" ? "strain" : null;
    yield return Lower(w, x);
    if (!w.still) yield break;
    P.eyes = null;
    P.turn = 40;
    EyesOn(w);
    P.lean = -4;
    yield return 0.8f;
    P.lean = 0;
    P.eyes = who == 1 ? "star" : "happy";
    if (Chance(0.65)) SayV(w.kind == "pic" && Chance(0.4) ? "toy.paint.lean" : "toy.made.place");
    yield return 2;
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // the snowman is too heavy: he pushes him, and not very far
  IEnumerator PushTo(Work w) {
    w.how = "push";
    float x = Bx.gal.Place(this, w, 330 * u);
    if (float.IsNaN(x) || Math.Abs(x - w.b.x) < 6 * u) {
      Bx.gal.Settle(w, true);
      yield break;
    }
    int d = x > w.b.x ? 1 : -1;
    float far = w.Half + 6.5f * u;
    if (w.b.x - d * far < SurfMin() || w.b.x - d * far > SurfMax()) {
      Bx.gal.Settle(w, true);
      yield break;
    }
    yield return Go(w.b.x - d * (far + 2 * u), "walk");
    if (!Got(w) || surf != "ground") yield break;
    dir = d;
    P.turn = 46;
    yield return 0.2f;
    Walkish();
    P.eyes = "strain";
    SetGait("walk");
    goalX = Cl(x - d * far, SurfMin(), SurfMax());
    double t0 = Now;
    int n = 0;
    while (Got(w) && surf == "ground" && !float.IsNaN(goalX) && Now - t0 < 40) {
      P.hip = 2.4f;
      P.lean = 10;
      P.a0 = P.a1 = 0.5f;
      P.f0 = P.f1 = 3.2f;
      float to = X + d * far;
      if ((to - w.b.x) * d > 0) {
        w.b.x = to;
        w.b.Turned();
        if (Now - t0 > 0.5 * n) {
          n++;
          K.Dust(w.b.x - d * w.Half * 0.6f, Y, 1, s);
        }
      }
      yield return null;
    }
    goalX = float.NaN;
    P.hip = 3;
    P.lean = 0;
    DryArms();
    P.eyes = null;
    if (!Got(w)) yield break;
    Bx.gal.Settle(w, true);
    q.v -= 2;
    yield return 0.5f;
    P.a1 = 1.8f;
    P.eyes = "closed";
    yield return 0.7f;
    P.a1 = 0;
    P.eyes = "happy";
    if (Chance(0.6)) SayV("toy.made.place");
    yield return 1.8f;
    P.eyes = null;
  }

  // ---------- small moments ----------
  public IEnumerator MadeTidy(Work w) {
    yield return StandUp();
    yield return GoTo(w, 1);
    if (!Beside(w)) yield break;
    EyesOn(w);
    yield return 0.6f;
    if (!Beside(w)) yield break;
    if (w.kind == "snowman") {
      Bx.gal.Take(w, this, "push");
      yield return HangUp(w);
      yield break;
    }
    yield return Lift(w);
    if (!Got(w)) {
      DryArms();
      yield break;
    }
    if (Chance(0.4)) {
      SayV("toy.made.tidy");
      yield return 0.8f;
    }
    yield return HangUp(w);
    DryArms();
  }
  // it lies on its side: up with it, at the very same place
  public IEnumerator MadeRight(Work w) {
    yield return StandUp();
    yield return GoTo(w, 1);
    if (!Beside(w)) yield break;
    EyesOn(w);
    P.eyes = "big";
    yield return 0.8f;
    if (!Beside(w)) yield break;
    P.eyes = "strain";
    P.hip = 1.8f;
    P.lean = 8;
    P.a0 = P.a1 = 0.4f;
    P.f0 = P.f1 = 3;
    bool hand = w.hand;
    float x = w.b.x, a0 = (float)Math.IEEERemainder(w.b.a, 2 * Math.PI);
    yield return 0.3f;
    if (!Beside(w) || w.by != null) {
      P.hip = 3;
      P.lean = 0;
      DryArms();
      P.eyes = null;
      yield break;
    }
    Bx.gal.Take(w, this, "scene");
    w.hand = hand;
    double t0 = Now;
    while (Got(w) && surf == "ground" && Now - t0 < 0.55) {
      float k = Ease((float)((Now - t0) / 0.55));
      w.b.a = a0 * (1 - k);
      w.b.x = x;
      w.b.Turned();
      w.b.y += mon.ground - w.b.Low;
      w.b.Turned();
      P.a0 = P.a1 = 0.4f + 1.2f * k;
      P.lean = 8 - 10 * k;
      yield return null;
    }
    if (Got(w)) {
      w.b.a = 0;
      w.b.Turned();
      Bx.gal.Settle(w, true);
    }
    P.hip = 3;
    P.lean = 0;
    DryArms();
    P.eyes = "happy";
    yield return 0.3f;
    if (Chance(0.6)) SayV("toy.made.right");
    yield return 1.9f;
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  // black from the bang. He wipes it, and the ones beside it too
  public IEnumerator MadeWipe(Work w) {
    yield return StandUp();
    yield return GoTo(w, 0.5f);
    if (!Beside(w)) yield break;
    EyesOn(w);
    P.eyes = "sad";
    yield return 0.8f;
    if (Chance(0.6)) SayV("toy.made.soot");
    yield return 1;
    P.eyes = null;
    List<Work> l = new List<Work>();
    foreach (Work o in Bx.gal.all)
      if (o.still && o.mon == mon && o.soot > 0 && Math.Abs(o.b.x - w.b.x) < 26 * u) l.Add(o);
    double t0 = Now;
    while (Beside(w) && Now - t0 < 3.2) {
      float e = (float)(Now - t0);
      P.a1 = 1.1f + 0.5f * Sin2(e * 13);
      P.f1 = 3 + 0.4f * Sin2(e * 9);
      P.lean = 6 + 2 * Sin2(e * 6.5);
      P.eyes = "strain";
      foreach (Work o in l) if (o.still) Bx.gal.Cleaner(o, K.dtNow * 0.36f);
      yield return null;
    }
    foreach (Work o in l) if (o.still) Bx.gal.Cleaner(o, 1);
    P.lean = 0;
    DryArms();
    P.eyes = "happy";
    K.SparkAt(mon, w.b.x, w.b.High, 5);
    if (Chance(0.5)) SayV("toy.made.clean");
    yield return 1.8f;
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  public IEnumerator MadeLook(Work w) {
    yield return StandUp();
    yield return GoTo(w, 5);
    if (!w.still || surf != "ground" || mon != w.mon) yield break;
    P.turn = 40;
    EyesOn(w);
    yield return 0.9f;
    P.lid = 0.25f;
    double t0 = Now;
    while (Now - t0 < 2.6 && w.still) {
      float e = (float)(Now - t0);
      P.lean = e < 1.2f ? -8 * Ease(e / 0.5f) : -8 + 15 * Ease((e - 1.2f) / 0.5f);
      yield return null;
    }
    P.lean = 0;
    P.lid = 0;
    if (!w.still) yield break;
    P.eyes = who == 1 ? "star" : "happy";
    q.v += 2.5f;
    SayV(w.who == who ? "toy.made.look" : "toy.made.other");
    yield return 2.6f;
    P.eyes = null;
    P.lx = P.ly = 0;
    yield return 0.3f;
  }
  // up with it, so that the other one can see it. Then back to where it was
  public IEnumerator MadeShow(Work w) {
    yield return StandUp();
    float x = w.b.x;
    bool hand = w.hand;
    yield return GoTo(w, 1);
    if (!Beside(w)) yield break;
    EyesOn(w);
    yield return 0.5f;
    yield return Lift(w);
    if (!Got(w)) {
      DryArms();
      yield break;
    }
    w.hand = hand;
    Buddy h = K.Other(this);
    int side = dir;
    if (h.Out) dir = h.X > X ? 1 : -1;
    P.turn = 26;
    P.lx = dir * 0.7f;
    P.eyes = who == 1 ? "star" : "happy";
    yield return 0.3f;
    SayV(w.who == who ? "toy.made.show" : "toy.made.show2");
    q.v += 3;
    yield return 2.6f;
    if (Got(w) && h.Free && !h.Asleep && h.mon == mon) {
      K.MyTurn(h);
      h.dir = X > h.X ? 1 : -1;
      h.Over("pic", h.Speak("toy.made.shown", 2));
      K.MyTurn(this);
      yield return 2.4f;
    }
    P.eyes = null;
    P.lx = 0;
    if (!Got(w)) {
      DryArms();
      yield break;
    }
    dir = side;
    P.turn = 40;
    yield return 0.25f;
    yield return Lower(w, x);
    yield return 0.3f;
    P.lx = P.ly = 0;
  }
  // the picture is done long ago. What did he mean by it? Head to the left, head to the right, and then he signs it
  public IEnumerator MadeSign(Work w) {
    yield return StandUp();
    yield return GoTo(w, 9);
    if (!w.still || surf != "ground" || mon != w.mon) yield break;
    P.turn = 40;
    EyesOn(w);
    P.lid = 0.25f;
    yield return 1.2f;
    SayV("toy.paint.look");
    double t0 = Now;
    while (Now - t0 < 4.5 && w.still) {
      float e = (float)(Now - t0);
      P.lean = e < 2 ? -9 * Ease(e / 0.6f) : -9 + 18 * Ease((e - 2) / 0.6f);
      P.a1 = 1.3f;
      P.f1 = 0.8f;
      yield return null;
    }
    P.lean = 0;
    P.lid = 0;
    DryArms();
    if (!w.still) yield break;
    yield return 0.6f;
    SayV("toy.paint.look2");
    yield return 2;
    yield return GoTo(w, 0);
    if (!Beside(w)) yield break;
    P.turn = 46;
    P.a1 = 0.7f;
    P.f1 = 3;
    P.lean = 5;
    for (int i = 0; i < 4; i++) {
      P.a1 = 0.6f + 0.2f * (i % 2);
      yield return 0.13f;
    }
    if (w.still && w.kind == "pic") Bx.gal.Redraw(w, ToyBox.Gallery.With(w.rows, "sign", 0));
    P.lean = 0;
    DryArms();
    P.turn = 18;
    P.eyes = "happy";
    SayV("toy.paint.sign");
    yield return 2;
    P.eyes = null;
    P.lx = P.ly = 0;
  }

  // ---------- the owner ----------
  public IEnumerator MadeGiven(Work w) {
    P.a0 = P.a1 = 2.4f;
    P.turn = 12;
    P.eyes = "big";
    q.v -= 3;
    yield return 0.6f;
    while (surf == "air") yield return null;
    if (!Got(w)) {
      DryArms();
      P.eyes = null;
      yield break;
    }
    P.eyes = who == 1 ? "star" : "happy";
    LookCursor(false);
    SayV("toy.made.given");
    yield return 2;
    P.eyes = null;
    P.lx = P.ly = 0;
    if (surf == "wall") {
      DryArms();
      yield break;
    }
    yield return HangUp(w);
    DryArms();
  }
  public IEnumerator MadeTaken(Work w) {
    DryArms();
    P.eyes = "big";
    q.v += 3;
    double t0 = Now;
    bool said = false;
    while (Now - t0 < 2.6) {
      EyesOn(w);
      if (!said && Now - t0 > 0.5) {
        said = true;
        SayV("toy.made.taken");
      }
      yield return null;
    }
    P.eyes = null;
    P.lx = P.ly = 0;
  }
  public IEnumerator MadeGone() {
    P.eyes = "sad";
    P.ly = 0.4f;
    yield return 0.6f;
    SayV("toy.made.gone");
    yield return 2.2f;
    P.ly = 0;
    P.eyes = null;
  }
}

partial class ToyBox {
  public partial class Gallery {
    public void Cleaner(Work w, float by) {
      int s = Steps(w.soot);
      w.soot = Math.Max(0, w.soot - by);
      if (Steps(w.soot) != s) stale = dirty = true;
    }
  }
  // a plant that has grown, the paint and the scarf on the green one: they are still there when it comes out of the bar again
  readonly Dictionary<string, string> shelf = new Dictionary<string, string>();
  void Shelve(ToyItem it) {
    shelf.Remove(it.n);
    if (it.n == "plant" && it.q.a > 1.05f) shelf["plant"] = F(it.q.a);
    else if (it.n == "nuke" && (it.art > 0 || it.knit)) shelf["nuke"] = it.art.ToString(Inv) + (it.knit ? "k" : "");
  }
  void Unshelve(ToyItem it) {
    string v;
    if (!shelf.TryGetValue(it.n, out v)) return;
    shelf.Remove(it.n);
    if (it.n == "plant") it.q.a = Cl(N(v), 1, 6);
    else if (it.n == "nuke") {
      it.art = it.q.n = (int)N(v.TrimEnd('k'));
      if (v.EndsWith("k")) it.knit = it.q.on = true;
    }
    ToyArt.Within(it.n, it.q);
    dirty = true;
  }
  void ShelfMemory(List<string> l) {
    foreach (KeyValuePair<string, string> s in shelf) l.Add("@shelf " + s.Key + " " + s.Value);
  }
  bool ShelfRemember(string[] a) {
    if (a[0] != "@shelf") return false;
    if (a.Length > 2) shelf[a[1]] = a[2];
    return true;
  }
}
