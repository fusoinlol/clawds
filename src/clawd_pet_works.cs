// Clawd the desktop pet: fireworks for the two of them (newyear, july, bigday). Three bottles, three rockets, and a clock
// that counts the last ten seconds.
//   newyear  December 31. The first rocket bursts in the second in which the new year begins, and writes its number into the sky
//   july     July 4, in the evening
//   bigday   day 100, 200, 300 and so on, and every whole year they have been here
// The first two rockets do what they should. The third one never does: it takes him along (0), it is far too big and comes after them
// (1), or it comes back (2). When it is time for all this: WorksStep, asked by the clock in clawd_pet_calm.cs.
// What they say: clawd_pet_words_play3.cs (newyear.*, july.*, bigday.*, works.*).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

// ================= what a rocket turns into: sparks, each of them with a tail =================
// kind: ball, ring, love (a heart in a ring), star, willow (gold that hangs down), him (that is what he looks like from down here), pop
// (the smallest one there is), "#2027" = written. r = how far it goes, in picture pixels. It ends by itself.
class Burst : Vehicle {
  public string kind;
  class Sp {
    public float x, y, life, vt, h;
    public int tail, size;
    public Mat m;
  }
  readonly List<Sp> l = new List<Sp>();
  float drag = 3.3f, hang = 0.4f;
  public float end;
  readonly bool write;
  readonly Mat first;
  public Burst(Buddy b, float x, float y, string kind, float r, params string[] col) {
    Init(b, false);
    this.kind = kind;
    this.x = x;
    this.y = y;
    pitch = 0;
    Mat[] m = new Mat[col.Length];
    for (int i = 0; i < m.Length; i++) m[i] = Mat.Of(col[i]);
    Mat m1 = m[1 % m.Length];
    first = m[0];
    write = kind[0] == '#' || kind == "him";
    if (kind[0] == '#') {
      hang = 2.1f;
      Write(kind.Substring(1), m);
    } else
      switch (kind) {
        case "ball":
          Shell(r, 54, m[0], 1.7f, 5);
          Shell(r * 0.55f, 24, m1, 1.5f, 4);
          if (m.Length > 2) Shell(r * 0.27f, 10, m[2], 1.4f, 3);
          break;
        case "ring":
          Hoop(r, 34, m[0], -0.35f);
          Shell(r * 0.46f, 26, m1, 1.5f, 4);
          break;
        case "love":
          hang = 1.1f;
          Hoop(r, 34, m1, -0.30f);
          Line(Heart(r * 0.62f), 34, m[0], 2.3f, 2);
          break;
        case "star":
          hang = 0.9f;
          Line(Star(r), 40, m[0], 2.0f, 2);
          Shell(r * 0.4f, 20, m1, 1.5f, 4);
          break;
        case "willow":
          drag = 2.3f;
          hang = 0.15f;
          for (int i = 0; i < 42; i++) {
            float a = 6.283f * i / 42 + Rnd(-0.06, 0.06), q = r * Rnd(0.42, 1);
            Add(q * Cos(a), q * Sin(a) * 0.85f - 5, m[0], Rnd(2.5, 3.5), 30, 16, 1);
          }
          break;
        case "him":
          hang = 2.0f;
          Picture("..###########../..###########../..##.#####.##../####.#####.####/####.#####.####/..###########../..###########../..#.#.....#.#../..#.#.....#.#..",
              5, m[0]);
          break;
        case "pop":
          hang = 0.8f;
          Shell(r, 12, m1, 0.9f, 2);
          Line(Heart(r * 0.6f), 9, m[0], 1.8f, 1);
          break;
      }
    foreach (Sp z in l) end = Math.Max(end, z.life);
    b.stuff.Add(this);
  }
  protected override float YawGoal { get { return 90; } }
  public override bool Whole { get { return true; } }
  void Add(float ex, float ey, Mat m, float life, float vt, int tail, int size) {
    Sp z = new Sp();
    z.x = ex;
    z.y = ey;
    z.m = m;
    z.life = life;
    z.vt = vt;
    z.tail = tail;
    z.size = size;
    z.h = Rnd(0, 6.28);
    l.Add(z);
  }
  // evenly all over a ball
  void Shell(float r, int n, Mat m, float life, int tail) {
    float ph = Rnd(0, 6);
    for (int i = 0; i < n; i++) {
      float v = 1 - 2 * (i + 0.5f) / n, q = (float)Math.Sqrt(1 - v * v), a = i * 2.39996f + ph;
      Add(r * q * Cos(a) * Rnd(0.93, 1.07), r * v * Rnd(0.93, 1.07), m, life * Rnd(0.8, 1.15), 15, tail, 1);
    }
  }
  // a ring seen from the side a little, lying askew
  void Hoop(float r, int n, Mat m, float ask) {
    for (int i = 0; i < n; i++) {
      float a = 6.283f * i / n, px1 = r * Cos(a), py1 = r * 0.34f * Sin(a);
      Add(px1 * Cos(ask) - py1 * Sin(ask), px1 * Sin(ask) + py1 * Cos(ask), m, Rnd(1.7, 2.2), 14, 5, 1);
    }
  }
  static List<PointF> Heart(float r) {
    List<PointF> p = new List<PointF>();
    for (int i = 0; i < 120; i++) {
      double t = i * 6.28319 / 120;
      p.Add(new PointF(r / 17 * 16 * (float)Math.Pow(Math.Sin(t), 3),
          -r / 17 * (float)(13 * Math.Cos(t) - 5 * Math.Cos(2 * t) - 2 * Math.Cos(3 * t) - Math.Cos(4 * t))));
    }
    return p;
  }
  static List<PointF> Star(float r) {
    List<PointF> p = new List<PointF>();
    for (int i = 0; i < 10; i++) {
      double a = i * 0.628319 - 1.5708;
      float q = i % 2 == 0 ? r : r * 0.42f;
      p.Add(new PointF(q * (float)Math.Cos(a), q * (float)Math.Sin(a)));
    }
    return p;
  }
  // n sparks, evenly along a closed line
  void Line(List<PointF> p, int n, Mat m, float life, int size) {
    float all = 0;
    int c = p.Count;
    float[] d = new float[c];
    for (int i = 0; i < c; i++) {
      PointF a = p[i], b1 = p[(i + 1) % c];
      d[i] = (float)Math.Sqrt((a.X - b1.X) * (a.X - b1.X) + (a.Y - b1.Y) * (a.Y - b1.Y));
      all += d[i];
    }
    int at = 0;
    float gone1 = 0;
    for (int j = 0; j < n; j++) {
      float want = all * j / n;
      while (at < c - 1 && gone1 + d[at] < want) gone1 += d[at++];
      float k = d[at] <= 0 ? 0 : (want - gone1) / d[at];
      PointF a = p[at], b1 = p[(at + 1) % c];
      Add(a.X + (b1.X - a.X) * k, a.Y + (b1.Y - a.Y) * k, m, life * Rnd(0.9, 1.15), 14, 4, size);
    }
  }
  void Picture(string rows, int sp, Mat m) {
    string[] r = rows.Split('/');
    for (int j = 0; j < r.Length; j++)
      for (int i = 0; i < r[j].Length; i++)
        if (r[j][i] == '#')
          Add((i - (r[j].Length - 1) / 2f) * sp, (j - (r.Length - 1) / 2f) * sp, m, Rnd(3.0, 4.1), 13, 6, 2);
  }
  void Write(string t, Mat[] m) {
    int w = t.Length * 6 - 1;
    for (int c = 0; c < t.Length; c++) {
      if (t[c] < '0' || t[c] > '9') continue;
      string g = Props.NUM[t[c] - '0'];
      for (int i = 0; i < 35; i++)
        if (g[i] == '#')
          Add((c * 6 + i % 5 - (w - 1) / 2f) * 5, (i / 5 - 3) * 5, m[c % m.Length], Rnd(3.3, 4.4), 13, 6, 2);
    }
  }

  void Where(Sp z, float t, out int i, out int j) {
    float f = 1 - (float)Math.Exp(-drag * t), h = Math.Max(0, t - hang);
    i = (int)Math.Round(z.x * f);
    j = (int)Math.Round(z.y * f + z.vt * (h - (1 - (float)Math.Exp(-2.2f * h)) / 2.2f));
  }
  static void Disc(int r, Mat m) {
    for (int j = -r; j <= r; j++) for (int i = -r; i <= r; i++) if (i * i + j * j <= r * r + 1) Kit.Px(i, j, 2, m, 3);
  }
  public override void Paint() {
    if (age < 0.06f) Disc(6, Props.LIGHT);
    else if (age < 0.12f) Disc(4, first);
    int n = 0;
    foreach (Sp z in l) {
      n++;
      float t = age, left = z.life - t;
      if (left <= 0 || left < 0.5f && ((int)(age * 18) + n) % 3 == 0) continue;
      int i0, j0, i1, j1;
      Where(z, t, out i0, out j0);
      int band = t < 0.10f ? 5 : left < 0.3f ? 2 : t < 0.4f || write && Sin(age * 10 + z.h) > 0.55f ? 4 : 3;
      for (int v = 0; v < z.size; v++) for (int h = 0; h < z.size; h++) Kit.Px(i0 + h, j0 + v, 0, z.m, band);
      for (int q = 1; q <= z.tail; q++) {
        float tq = t - q * 0.03f;
        if (tq < 0) break;
        Where(z, tq, out i1, out j1);
        int m = Math.Max(Math.Abs(i1 - i0), Math.Abs(j1 - j0));
        float a = 0.85f * (1 - q / (z.tail + 1f)) * Math.Min(1, left * 2.2f);
        int rgb = z.m.c[q < 2 ? 4 : left < 0.7f ? 2 : 3] & 0xFFFFFF;
        for (int c = 1; c <= m; c++)
          Kit.Film(i0 + (int)Math.Round((i1 - i0) * c / (float)m), j0 + (int)Math.Round((j1 - j0) * c / (float)m),
              -1, rgb, a);
        i0 = i1;
        j0 = j1;
      }
    }
  }
  public override void Tick(float dt) {
    if (age > end) {
      End();
      if (b != null) b.stuff.Remove(this);
    }
  }
  // it is in the air: nobody has to hold it
  public override void Loose(float dt) { }
}

partial class PetBrain {
  // ---------- when there are fireworks ----------
  // the second the first rocket has to burst (by the clock on the wall: Wall), 0 = whenever they are ready
  public double worksAt;
  public string YearText { get { return W.Local.AddMonths(1).Year.ToString(); } }
  public string DayText { get { return (LifeOn && Life.Day > 99 ? Life.Day : 100).ToString(); } }
  // July 4 from 8:30 PM on; day 100, 200, 300, and every whole year, from 5 PM on
  string WorksDay() {
    DateTime d = W.Local;
    if (d.Month == 7 && d.Day == 4 && d.Hour * 60 + d.Minute >= 20 * 60 + 30) return "july";
    int n = LifeOn ? Life.Day : 0;
    return n > 99 && (n % 100 == 0 || n % 365 == 0) && d.Hour >= 17 ? "bigday" : null;
  }
  // the last minute and a half of the year (or a little more, when they are on two screens): nobody goes to bed now
  bool vigil;
  bool MidnightSoon {
    get {
      DateTime d = W.Local;
      return d.Month == 12 && d.Day == 31 && d.Hour == 23 && d.Minute * 60 + d.Second > 3600 - (vigil ? 340 : 95)
          && A.Out && B.Out;
    }
  }
  // the first rocket has burst: that was it for this time
  public void WorksOn(string what) {
    SetWhen("works", tNow);
    Tell("works", what, 0);
    if (LifeOn && !Life.all.ContainsKey("o:" + what)) {
      Life.all["o:" + what] = Life.Get("days");
      FirstDone(what, 0);
    }
  }
  // one of them goes over to the other one's screen first
  bool Gather(double t) {
    if (A.mon == B.mon || !ReadyFor(A) || !ReadyFor(B) || t - plannedAt < 60) return false;
    Plan(Either, "company", t);
    return true;
  }
  void Awake2() {
    foreach (Buddy b in new Buddy[] { A, B })
      if (b.Asleep) {
        cb = b;
        b.Do("wake", 1, b.WakeUp(0));
        cb = A;
      }
  }
  // asked whenever nothing big is going on. true = nothing else big now. (Which way it goes: 2027 begins with him in
  // the sky, July 2027 has the huge one)
  bool WorksStep(double t) {
    DateTime d = W.Local;
    bool nye = d.Month == 12 && d.Day == 31 && d.Hour == 23 && d.Minute >= 48, late = d.Month == 1 && d.Day == 1
        && d.Hour == 0 && d.Minute < 50;
    string what = nye || late ? "newyear" : WorksDay();
    if (what == null || !A.Out || !B.Out || A.away || B.away || t - When("works") < 20 * 3600 || leaving || asks > 0
        || RingingTimer || holdingCursor || panelOpen)
      return false;
    // twelve minutes for being on the same screen, and at the end of them nothing else that takes long
    if (nye) {
      double left = 3600 - d.Minute * 60 - d.Second - d.Millisecond / 1000.0, need = 40 +
          Math.Abs(A.X - B.X) / (50 * A.u);
      if (left > need + 25) {
        if (left < 330 && left > 120 && A.mon != B.mon) {
          vigil = true;
          Awake2();
        }
        return left > 120 && (left < 480 || Five(t)) && Gather(t) || left < 480;
      }
      // nobody may miss this
      Awake2();
      if (left > need || left < 32 || A.mon != B.mon) return true;
      StageTwo();
      if (!WorksRoom) {
        StageOff();
        return false;
      }
      worksAt = t + lag + left;
    }
    // a quiet moment in which the owner is there. (Shortly after midnight as well: they were not together, or the PC was asleep)
    else {
      // (one of them is just doing something small: the next big thing waits for him, it is this one)
      if (!Five(t) || t < bigDue && !late || W.IdleSec() > 90 || AtWork) return false;
      if (Gather(t)) return true;
      if (!ReadyFor(A) || !ReadyFor(B) || A.mon != B.mon) return t - bigDue < 240;
      StageTwo();
      if (!WorksRoom) {
        StageOff();
        return false;
      }
      worksAt = 0;
    }
    if (talk != null) EndTalk("fireworks");
    chat = null;
    pairNext = "x." + what + ":" + (what == "bigday" ? Life.Day / 60 + 1 : d.AddMonths(1).Year +
        (what == "july" ? 2 : 1)) % 3;
    planned = null;
    plannedAt = t;
    Log("next two " + pairNext);
    return true;
  }
  // (one of them may still sit on a window: he gets down first)
  bool WorksRoom {
    get {
      return (A.surf == "ground" || A.surf == "win") && (B.surf == "ground" || B.surf == "win")
          && A.mon.Max - A.mon.Min > 134 * A.u;
    }
  }
}

partial class Buddy {
  // ================= tools =================
  Burst Blooms(float x, float y, string kind, float r, params string[] col) {
    Burst z = null;
    K.At(this, delegate { z = new Burst(this, x, y, kind, r, col); });
    return z;
  }
  // what flies out behind it. up = -1: down, 1: up. They have a picture of their own, so his does not have to reach into the sky
  void Embers(float x, float y, float up, int n) {
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx f = K.Fx("crumb", x + Rnd(-0.7, 0.7) * u, y + Rnd(-1, 1) * u);
        f.vx = Rnd(-24, 24) * s;
        f.vy = -up * Rnd(20, 90) * s;
        f.g = 150 * s;
        f.life = Rnd(0.25, 0.6);
        f.size = 1;
        f.col = Ink.H(Pick("#FFE27A", "#FF9A4A", "#FFFFFF", "#FFC93A"));
        f.own = PetBrain.PUFF + 10;
      }
    });
  }
  // the same from the rocket in his paw: away from his face
  void Trail(V h) {
    int o = h.x >= X ? 1 : -1;
    K.At(this, delegate {
      for (int i = 0; i < 3; i++) {
        PFx f = K.Fx("crumb", h.x + o * Rnd(0.8, 2.2) * u, h.y + Rnd(-0.5, 1.5) * u);
        f.vx = o * Rnd(20, 80) * s;
        f.vy = Rnd(10, 90) * s;
        f.g = 150 * s;
        f.life = Rnd(0.3, 0.7);
        f.size = 1;
        f.col = Ink.H(Pick("#FFE27A", "#FF9A4A", "#FFFFFF", "#FFC93A"));
        f.own = PetBrain.PUFF + 10;
      }
    });
  }
  // up it goes, out of its bottle: there after T seconds. what = what happens then
  Thing Rocket(Thing from, float tx, float ty, float T, Action what) {
    from.q.a = 1;
    from.onTick = null;
    Thing r = Air("fwrock", from.x, from.y - U(7.6f), 0);
    r.q.n = from.q.n;
    r.walls = false;
    r.shadow = 0;
    float x0 = r.x, y0 = r.y;
    double t0 = Now, sm = 0;
    bool done = false;
    K.At(this, delegate { K.Dust(from.x, from.y, 6, s); });
    r.onTick = delegate(Thing t) {
      if (done) return;
      float k = Cl((float)(Now - t0) / T, 0, 1), up = 0.4f * k * k * (3 - 2 * k) + 0.6f * (1 - (1 - k) * (1 - k)),
          ox = t.x, oy = t.y;
      t.x = Lerp(x0, tx, k * k) + 1.1f * u * Sin2(k * 15) * (1 - k);
      t.y = Lerp(y0, ty, up);
      if (oy - t.y > 0.5f) t.tilt = Cl((t.x - ox) / (oy - t.y) * 57, -28, 28);
      Embers(t.x, t.y, -1, k < 0.85f ? 2 : 1);
      if (Now > sm) {
        sm = Now + 0.05;
        K.At(this, delegate {
          PFx f = K.Fx("smoke", t.x + Rnd(-1, 1) * u, t.y + 2 * u);
          f.vy = 14 * s;
          f.life = Rnd(0.5, 0.9);
          f.own = PetBrain.PUFF + 10;
        });
      }
      if (k < 1) return;
      done = true;
      t.End();
      stuff.Remove(t);
      if (what != null) what();
    };
    return r;
  }
  // of the sparkler in his paw
  V Tip(int paw) { return new V(hipPt.x + hold[paw].c * e, hipPt.y + hold[paw].d * e); }
  void Glimmer() {
    if (Has(1) != "sparkler" || hold[1].b < 0.5f) return;
    V t = Tip(1);
    K.At(this, delegate {
      PFx f = K.Fx("crumb", t.x, t.y);
      f.life = 0.5f;
      f.size = 2;
      f.col = Ink.H("#FFE27A");
      if (Chance(0.4)) {
        f = K.Fx("crumb", t.x, t.y);
        f.vx = Rnd(-50, 50) * s;
        f.vy = Rnd(-60, 10) * s;
        f.g = 260 * s;
        f.life = Rnd(0.3, 0.6);
        f.col = Ink.H(Pick("#FFFFFF", "#FF9A4A"));
      }
    });
  }
  // slow figures in the air with it. What it leaves behind hangs there for a moment
  void Waves(float k) {
    P.a1 = 1.9f + 0.5f * Sin2(k * 4.4);
    P.f1 = 1.5f + 1.1f * Sin2(k * 4.4 + 1.57);
    hold[1].ang = 30 * Sin2(k * 4.4 + 1.57);
    P.lean = 3 * Sin2(k * 2.2);
    Glimmer();
  }
  V FuseAt(Thing w) {
    float l = 1 - w.q.b;
    return w.At(0.9f + 1.6f * l, -12.0f + 2.2f * l, 0.6f);
  }
  void Fizz(V f, int n) {
    K.At(this, delegate {
      for (int i = 0; i < n; i++) {
        PFx z = K.Fx("crumb", f.x, f.y);
        z.vx = Rnd(-60, 60) * s;
        z.vy = -Rnd(10, 90) * s;
        z.g = 300 * s;
        z.life = Rnd(0.18, 0.4);
        z.col = Ink.H(Pick("#FFE27A", "#FFFFFF", "#FF9A4A"));
      }
    });
  }
  // the fuse burns: all of it in T seconds, but it stops at "stop" (0..1)
  void Burn(Thing w, Func<V> at, float T, float stop) {
    double t0 = Now;
    w.onTick = delegate(Thing t) {
      float k = (float)(Now - t0) / T;
      if (k >= stop) {
        t.q.b = stop;
        t.onTick = null;
        return;
      }
      t.q.b = k;
      Fizz(at(), Chance(0.6) ? 1 : 2);
    };
  }
  // both of them look at something up there, for so long
  IEnumerator Marvel(Buddy o, Func<V> at, double sec) {
    double t0 = Now;
    while (Now - t0 < sec) {
      V v = at();
      foreach (Buddy b in new Buddy[] { this, o }) {
        b.LookAt(v.x, v.y, false);
        b.P.ly = Math.Min(b.P.ly, -0.4f);
        if (b.P.loaf < 0.5f && Math.Abs(b.rot.x) < 20) b.P.lean = -3 + 0.8f * Sin2(Now * 2 + b.who);
      }
      if (!K.Two2) yield break;
      yield return null;
    }
    foreach (Buddy b in new Buddy[] { this, o }) {
      b.P.lx = b.P.ly = 0;
      b.P.lean = 0;
    }
  }

  // ================= what each of them does =================
  // all the bottles come out of one small suitcase, one after the other
  IEnumerator Bottles(Thing[] w) {
    float fl = Y;
    Co c = new Co();
    c.Start(Unpack(w[0]));
    double t1 = 0;
    float[] gx = new float[w.Length];
    for (int i = 0; i < w.Length; i++) gx[i] = w[i].x;
    bool on = true;
    while (on || Now - t1 < 0.9) {
      on = c.Step(Now);
      if (!OnSurf) yield break;
      if (t1 == 0 && w[0].grow > 0.5f) t1 = Now;
      if (t1 > 0)
        for (int i = 1; i < w.Length; i++) {
          float T = 0.40f + 0.14f * i, k = Cl((float)(Now - t1) / T, 0, 1);
          bool was = w[i].grow >= 1;
          w[i].grow = Lerp(0.2f, 1, k);
          w[i].x = Lerp(gx[0], gx[i], k);
          w[i].y = fl - (20 + 9 * i) * u * 4 * k * (1 - k);
          w[i].tilt = Math.Sign(gx[i] - gx[0]) * 360 * k;
          if (k >= 1) {
            w[i].tilt = 0;
            w[i].grow = 1;
            if (!was) {
              float dx = gx[i];
              q.v -= 2;
              K.At(this, delegate { K.Dust(dx, fl, 5, s); });
            }
          }
        }
      if (!on && t1 == 0) yield break;
      yield return null;
    }
    dir = w[0].x >= X ? 1 : -1;
    yield return Admire(w[w.Length - 1].x, fl - 12 * u);
  }
  // it is shaken: by whole picture pixels, or its numbers would break
  void Rattle(Thing c, float x, double since, float far) {
    c.x = x + e * (float)Math.Round(far * Sin2(since * 40) * Math.Exp(-since * 10));
  }
  IEnumerator ClockOut(Thing c) {
    yield return Unpack(c);
    if (!OnSurf) yield break;
    float kx = c.x;
    for (int i = 0; i < 2; i++) {
      P.a1 = 1.3f;
      P.f1 = 2.7f;
      P.lean = 6;
      yield return 0.12f;
      c.x = kx + e * dir;
      P.f1 = 1.8f;
      yield return 0.1f;
      c.x = kx;
      yield return 0.08f;
    }
    P.a1 = P.f1 = 0;
    P.lean = 0;
    c.q.n = 88;
    K.At(this, delegate { K.Spark(c.x, c.y - 10 * u, 4, Color.White); });
    yield return 0.35f;
  }
  // he has the fire. There, hold it to the fuse, and away again: back at "home" long before it goes up
  IEnumerator AtZero(Thing w, float home, int d, double zero) {
    double t0 = Now;
    while (Now < zero - 7.2) {
      Waves((float)(Now - t0));
      hold[1].a = Math.Min(0.8f, hold[1].a + 0.02f * K.dtNow);
      yield return null;
    }
    P.lean = 0;
    hold[1].ang = 0;
    P.a1 = 1.6f;
    P.f1 = 1.4f;
    yield return Go(w.x - d * 19 * u, "walk");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 44;
    P.eyes = "half";
    while (Now < zero - 4.3) {
      P.a1 = 1.6f;
      Glimmer();
      yield return null;
    }
    P.a1 = 1.15f;
    P.f1 = 2.5f;
    P.lean = 9;
    while (Now < zero - 3.5) {
      Glimmer();
      yield return null;
    }
    Burn(w, delegate { return FuseAt(w); }, 2.3f, 1);
    yield return 0.3f;
    P.lean = 0;
    hold[1].b = 0;
    P.eyes = null;
    P.a1 = 0.6f;
    P.f1 = 1;
    backwards = true;
    yield return Go(home, "run");
    backwards = false;
    dir = d;
    P.turn = 34;
    yield return Stow(1);
    P.turn = 34;
    while (Now < zero) {
      P.a0 = P.a1 = 1.1f + 0.3f * Sin2(Now * 30);
      P.eyes = "big";
      yield return null;
    }
  }
  // the same in peace. T = how long the fuse is, stop = how much of it burns, home = where he goes then
  IEnumerator Lights(Thing w, Func<V> at, float reach, float home, float T, float stop) {
    int d = w.x >= X ? 1 : -1;
    if (Has(1) != "sparkler") yield return Fetch(1, "sparkler");
    hold[1].b = 1;
    Fizz(Tip(1), 4);
    P.a1 = 1.6f;
    P.f1 = 1.4f;
    yield return 0.3f;
    yield return Go(w.x - d * reach * u, "trot");
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 44;
    P.eyes = "half";
    P.a1 = 1.15f;
    P.f1 = 2.5f;
    P.lean = 9;
    double t0 = Now;
    while (Now - t0 < 0.6) {
      Glimmer();
      yield return null;
    }
    Burn(w, at, T, stop);
    yield return 0.3f;
    hold[1].b = 0;
    P.lean = 0;
    P.eyes = null;
    P.a1 = 0.6f;
    P.f1 = 1;
    if (float.IsNaN(home)) yield break;
    backwards = true;
    yield return Go(home, "run");
    backwards = false;
    if (!OnSurf) yield break;
    dir = d;
    P.turn = 34;
    yield return Stow(1);
    P.turn = 34;
  }
  // all the bottles into one suitcase
  IEnumerator BottlesIn(Thing[] w) {
    Thing m = w[w.Length / 2];
    if (m.gone || !OnSurf) yield break;
    yield return Beside(m.x, 13 + (w.Length > 2 ? 8 : 0), "trot");
    if (!OnSurf || m.gone) yield break;
    yield return 0.2f;
    float fl = Y;
    double t0 = Now;
    float[] gx = new float[w.Length];
    for (int i = 0; i < w.Length; i++) gx[i] = w[i].x;
    P.a1 = 1.5f;
    P.f1 = 1.4f;
    q.v += 3;
    while (Now - t0 < 0.45) {
      float k = (float)(Now - t0) / 0.45f;
      for (int i = 0; i < w.Length; i++)
        if (w[i] != m && !w[i].gone) {
          w[i].x = Lerp(gx[i], m.x, k);
          w[i].y = fl - 18 * u * 4 * k * (1 - k);
          w[i].grow = Lerp(1, 0.3f, k);
          w[i].tilt = Math.Sign(m.x - gx[i]) * 360 * k;
        }
      if (!OnSurf) yield break;
      yield return null;
    }
    foreach (Thing t in w)
      if (t != m && !t.gone) {
        t.End();
        stuff.Remove(t);
      }
    P.a1 = P.f1 = 0;
    K.At(this, delegate { K.Dust(m.x, fl, 4, s); });
    yield return Pack(m);
    if (OnSurf) yield return Dusting();
  }

  // ================= the big one: it lies on the floor, looks at them, and then it comes =================
  // a = which way its nose points (degrees, 0 = up, 90 = right), v = how fast (u a second), turn = how quickly it goes round (degrees a second)
  class Bee {
    public float x, y, a, v, turn;
  }
  void Steer(Thing t, Bee b, float dt) {
    b.a += b.turn * dt;
    float an = b.a * 0.0174533f;
    b.x += b.v * u * Sin2(an) * dt;
    b.y -= b.v * u * (float)Math.Cos(an) * dt;
    t.fall = false;
    t.tilt = b.a;
    t.x = b.x;
    t.y = b.y + U(15.5f);
    Embers(b.x - U(15) * Sin2(an), b.y + U(15) * (float)Math.Cos(an), 0.3f, 3);
  }

  // ================= the story =================
  public IEnumerator D_Works(string what) {
    double wall = K.worksAt > K.Wall + 8 ? K.worksAt : 0, zero;
    K.worksAt = 0;
    yield return K.MeetUp(20 * u, "trot");
    if (!K.Two2) yield break;
    Buddy o = K.B;
    int way = K.DuoWay(3);
    float lo = K.GroundMin(), hi = K.GroundMax(), fl = mon.ground;
    Buddy l = X <= o.X ? this : o, r = l == this ? o : this;
    bool right = Math.Abs(hi - r.X - (l.X - lo)) < 30 * u ? Chance(0.5) : hi - r.X > l.X - lo;
    Buddy p = right ? r : l, z = right ? l : r;
    Buddy[] both = { p, z };
    int d = right ? 1 : -1;
    double t0;
    float cx = d > 0 ? Cl(p.X, lo + 48 * u, hi - 66 * u) : Cl(p.X, lo + 66 * u, hi - 48 * u), zx = cx - d * 18 * u,
        bx = Cl(cx + d * 12 * u, mon.work.Left + 54 * u, mon.work.Right - 54 * u), by =
        fl - Math.Min(92 * u, fl - mon.scr.Top - 46 * u);
    Func<V> top = delegate { return new V(bx, by); };
    // somebody has brought something
    K.Facing2(40);
    yield return 0.3f;
    z.q.v += 4;
    z.P.eyes = "star";
    z.SayX(what == "newyear" && wall == 0 ? "newyear.late" : what + ".soon");
    p.P.eyes = "sly";
    yield return 2.6f;
    if (!K.Two2) yield break;
    z.P.eyes = null;
    yield return K.Of(p, p.Nod(2));
    if (!K.Two2) yield break;
    p.P.eyes = null;
    float kx = cx - d * 36.5f * u;
    Thing clock = z.Put("alarm", kx, 0);
    clock.dir = 1;
    clock.q.n = -2;
    clock.grow = 0.02f;
    Thing[] w = new Thing[way == 1 ? 2 : 3];
    for (int i = 0; i < w.Length; i++) {
      w[i] = p.Put("fwork", cx + d * (22 + 14 * i) * u, 0);
      w[i].dir = -d;
      w[i].Facing(-d * w[i].p.view);
      w[i].grow = 0.02f;
      w[i].q.n = i == 0 ? 0 : i == 1 ? 3 : 1;
    }
    yield return K.Duet(p, p.Bottles(w), z.ClockOut(clock));
    if (!K.Two2) yield break;
    // it is not time yet. Until then they have a little light of their own
    yield return K.Duet(p, p.Go(cx, "walk"), z.Go(zx, "walk"));
    if (!K.Two2) yield break;
    p.dir = d;
    z.dir = -d;
    p.P.turn = z.P.turn = 20;
    yield return K.Duet(p, p.Fetch(1, "sparkler"), Lately(0.35, z.Fetch(1, "sparkler")));
    if (!K.Two2) yield break;
    foreach (Buddy b in both) {
      b.hold[1].b = 1;
      b.P.turn = 20;
      b.P.eyes = "happy";
      b.q.v += 4;
      b.Fizz(b.Tip(1), 6);
    }
    // (a screenshot meanwhile makes this wait shorter, not midnight later. Only the last ten seconds are never cut)
    zero = wall - K.lag;
    if (zero < Now + 13) {
      zero = Now + 15.4;
      wall = 0;
    }
    t0 = Now;
    double wait = zero - 10.05 - Now;
    int last = -1;
    double tick = -9;
    while (Now < zero - 10.05) {
      if (wall > 0) zero = Math.Max(Now + 10.05, wall - K.lag);
      float e1 = (float)(Now - t0);
      int n = (int)Math.Ceiling(zero - Now);
      if (n != last) {
        last = n;
        clock.q.n = Math.Min(99, n);
        tick = Now;
      }
      z.Rattle(clock, kx, Now - tick, 1.4f);
      foreach (Buddy b in both) {
        b.Waves(e1 + (b == p ? 0 : 0.7f));
        b.P.lx = e1 % 6 > 4.2f ? (b == p ? -d : d) : 0;
        b.hold[1].a = 0.75f * (float)Math.Min(1, e1 / Math.Max(9, wait));
        b.P.eyes = e1 % 5 < 3.6f ? "happy" : "star";
      }
      if (!K.Two2) yield break;
      yield return null;
    }
    // ten. Nine. Eight
    Co cp = new Co(), cz = new Co();
    p.P.lx = z.P.lx = 0;
    cp.Start(K.Of(p, p.AtZero(w[0], cx, d, zero)));
    z.hold[1].b = 0;
    z.P.eyes = null;
    z.P.lean = 0;
    z.P.a1 = z.P.f1 = 0;
    cz.Start(K.Of(z, z.Stow(1)));
    Thing rk = null;
    last = 99;
    string[] gay = { "#FF4D5E", "#FFC93A", "#3DDC84", "#4C9DFF" };
    Action first = delegate {
      K.WorksOn(what);
      if (what == "july") p.Blooms(bx, by, "ball", 42, "#E5484D", "#FFFFFF", "#4C8DFF");
      else p.Blooms(bx, by, "#" + (what == "newyear" ? K.YearText : K.DayText), 40, gay);
    };
    while (Now < zero || rk != null && !rk.gone) {
      double left = zero - Now;
      int n = Math.Max(1, (int)Math.Ceiling(left));
      if (n != last) {
        last = n;
        clock.q.n = n;
        tick = Now;
        z.q.v += n > 3 ? 2 : 5;
        if (n < 4) p.q.v += 4;
        if (n < 4)
          K.At(z, delegate { K.Spark(kx + (n % 2 == 0 ? 1 : -1) * U(5.4f), fl - U(21), 2, Color.White); });
      }
      z.Rattle(clock, kx, Now - tick, n > 3 ? 1.6f : 2.6f);
      clock.q.a = Now - tick < 0.14 ? n % 2 == 0 ? 1 : -1 : 0;
      clock.y = fl - (n > 3 ? 1.2f : 2.6f) * u * Math.Max(0, Sin2((Now - tick) * 14)) * (Now - tick < 0.22 ? 1 : 0);
      cp.Step(Now);
      if (!cz.Step(Now)) {
        z.dir = last > 3 ? -d : d;
        z.P.turn = 26;
        z.P.a1 = last % 2 == 0 ? 2.1f : 0.5f;
        z.P.a0 = last % 2 == 0 ? 0.5f : 2.1f;
        z.P.eyes = last < 4 ? "big" : null;
        if (last > 3) z.LookAt(clock.x, clock.y - 8 * u, false);
        else z.LookAt(w[0].x, fl - 12 * u, false);
      }
      if (rk == null && left <= 1.2) rk = p.Rocket(w[0], bx, by, (float)Math.Max(0.5, left), first);
      if (rk != null && !rk.gone)
        foreach (Buddy b in both) {
          b.LookAt(rk.x, rk.y, false);
          b.P.a0 = b.P.a1 = 0.8f;
          b.P.eyes = "big";
        }
      if (!K.Two2) yield break;
      yield return null;
    }
    cp.Stop();
    cz.Stop();
    double ring = Now;
    clock.q.n = -1;
    clock.onTick = delegate(Thing t) {
      float e1 = (float)(Now - ring);
      if (e1 > 2.6f) {
        t.q.a = 0;
        t.x = kx;
        t.y = fl;
        t.onTick = null;
        return;
      }
      t.q.a = Sin2(e1 * 60);
      t.x = kx + e * (float)Math.Round(1.4f * Sin2(e1 * 47));
      t.y = fl - 3 * u * Math.Abs(Sin2(e1 * 12));
    };
    // there it is
    foreach (Buddy b in both) {
      b.Easy();
      b.P.turn = 16;
      b.P.eyes = "star";
    }
    yield return p.Marvel(z, top, 0.8);
    if (!K.Two2) yield break;
    yield return K.Duet(p, p.Hooray(2), z.Hooray(2));
    if (!K.Two2) yield break;
    foreach (Buddy b in both) b.P.eyes = "star";
    p.SayX(what + ".happy");
    yield return p.Marvel(z, top, 2.7);
    if (!K.Two2) yield break;
    foreach (Buddy b in both) b.P.eyes = null;
    if (what == "newyear") {
      K.Facing2(44);
      z.P.eyes = "happy";
      z.SayX("newyear.too");
      yield return 2.4f;
      if (!K.Two2) yield break;
      yield return K.Hug2();
    } else if (what == "bigday") yield return K.Hug2();
    else yield return TapPaws(p, z);
    if (!K.Two2) yield break;

    // the other one would like to do that too. He is very interested in how it works
    foreach (Buddy b in both) b.P.eyes = null;
    z.q.v += 4;
    yield return K.Duet(p, Lately(1.1, p.Go(zx, "walk")),
        z.Lights(w[1], delegate { return z.FuseAt(w[1]); }, 19, float.NaN, 3.0f, 1));
    if (!K.Two2) yield break;
    t0 = Now;
    while (w[1].q.b < 1 && Now - t0 < 3) {
      z.dir = d;
      z.P.turn = 46;
      z.P.lean = 12;
      z.P.eyes = "big";
      V f = z.FuseAt(w[1]);
      z.LookAt(f.x, f.y, false);
      p.dir = d;
      p.P.turn = 40;
      p.P.eyes = "big";
      p.P.a1 = 1.9f + 0.5f * Sin2(Now * 17);
      if (!K.Two2) yield break;
      yield return null;
    }
    p.P.a1 = 0;
    z.P.lean = 0;
    z.Empty(1);
    float hx = Cl(bx + d * 6 * u, mon.work.Left + 40 * u, mon.work.Right - 40 * u), hy = by - 4 * u;
    rk = z.Rocket(w[1], hx, hy, 1.25f, delegate {
      z.Blooms(hx, hy, way == 2 ? "star" : "love", 46, "#FF4D7E", "#FFC93A");
    });
    z.P.a0 = z.P.a1 = 1.7f;
    z.P.eyes = "x";
    z.q.v -= 5;
    z.Leap(-d * 95 * s, -170 * s);
    while (z.surf == "air") {
      p.LookAt(rk.x, rk.y, false);
      yield return null;
    }
    if (!K.Two2) yield break;
    yield return K.Of(z, z.Topple(-1));
    if (!K.Two2) yield break;
    // from down there one sees it best
    z.P.eyes = "swirl";
    while (!rk.gone) {
      p.LookAt(rk.x, rk.y, false);
      if (!K.Two2) yield break;
      yield return null;
    }
    z.P.eyes = p.P.eyes = "star";
    Func<V> two = delegate { return new V(hx, hy); };
    yield return p.Marvel(z, two, 0.7);
    if (!K.Two2) yield break;
    z.SayX("works.ooh");
    yield return p.Marvel(z, two, 2.6);
    if (!K.Two2) yield break;
    yield return K.Of(z, z.GetUp());
    if (!K.Two2) yield break;
    foreach (Buddy b in both) b.Easy();

    if (way == 0) {
      // the last one. It hisses. Then it does not hiss any more
      yield return K.Duet(p, p.Lights(w[2], delegate { return p.FuseAt(w[2]); }, 19, cx + d * 14 * u, 2.6f, 0.7f),
          z.Go(cx - d * 12 * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = d;
      z.P.turn = 40;
      Func<V> bot = delegate { return new V(w[2].x, fl - 12 * u); };
      yield return p.Marvel(z, bot, 1.2);
      V fz = p.FuseAt(w[2]);
      K.At(p, delegate {
        PFx f = K.Fx("smoke", fz.x, fz.y);
        f.vy = -22 * s;
        f.life = 1;
      });
      yield return p.Marvel(z, bot, 1.3);
      if (!K.Two2) yield break;
      p.dir = -d;
      p.P.turn = 40;
      yield return 0.7f;
      yield return K.Of(z, z.Shrug());
      if (!K.Two2) yield break;
      z.P.turn = 40;
      yield return K.Of(p, p.Go(w[2].x - d * 11 * u, "sneak"));
      if (!K.Two2) yield break;
      p.dir = d;
      p.P.turn = 44;
      p.P.lean = 8;
      p.P.ly = -0.2f;
      yield return 0.8f;
      p.P.lean = 0;
      // out with it. Is it broken? He shakes it. He listens to it
      p.P.a1 = 1.5f;
      p.P.f1 = 1.8f;
      yield return 0.2f;
      w[2].q.a = 1;
      p.Take(1, "fwrock").n = w[2].q.n;
      p.q.v += 4;
      yield return 0.5f;
      for (int i = 0; i < 5; i++) {
        p.P.a1 = i % 2 == 0 ? 2.0f : 1.2f;
        yield return 0.1f;
      }
      p.P.a1 = 1.6f;
      if (!K.Two2) yield break;
      yield return K.Of(p, p.Listen(0.9f));
      if (!K.Two2) yield break;
      p.dir = -d;
      p.P.turn = 34;
      p.P.eyes = "half";
      p.P.a1 = 2.2f;
      yield return K.Of(p, p.NoNo());
      if (!K.Two2) yield break;
      p.dir = -d;
      p.P.turn = 34;
      p.P.a1 = 2.3f;
      p.P.eyes = null;
      yield return 0.4f;
      t0 = Now;
      while (Now - t0 < 0.7) {
        V h = p.Hand(1);
        p.Fizz(new V(h.x, h.y - u), 2);
        p.P.eyes = "big";
        p.P.ly = -1;
        p.P.bx = 0.25f * Sin2(Now * 55);
        z.P.eyes = "big";
        z.q.v += 0.1f;
        if (!K.Two2) yield break;
        yield return null;
      }
      p.P.bx = 0;
      // there he goes
      p.Lift();
      float x0 = p.X, y1 = by + 14 * u;
      t0 = Now;
      const float T = 2.1f;
      while (Now - t0 < T) {
        float k = (float)(Now - t0) / T, up = 0.55f * k * k * (3 - 2 * k) + 0.45f * k * k;
        p.X = Lerp(x0, bx, Ease(k)) + 1.6f * u * Sin2(k * 17) * (1 - k);
        p.Y = Lerp(fl, y1, up);
        p.P.a0 = p.P.a1 = 2.7f;
        p.P.f0 = p.P.f1 = 0;
        p.P.splay = 1;
        p.P.lean = 5 * Sin2(k * 17);
        p.flail = 0.3f;
        p.P.eyes = k < 0.55f ? "big" : "closed";
        p.P.mouth = "o";
        p.Trail(p.Hand(1));
        z.LookAt(p.X, p.Y, false);
        z.P.eyes = "big";
        if (p.surf != "wall" || z.surf != "ground") yield break;
        yield return null;
      }
      // and now he is part of it
      float ux = p.X, uy = p.Y - 13 * u;
      p.Empty(1);
      p.Blooms(ux, uy, "him", 40, "#E8873F");
      p.P.mouth = null;
      p.P.splay = 0;
      p.P.lean = 0;
      p.skin = global::Skin.Of("soot");
      p.P.eyes = "big";
      p.Drop0(0, -70 * s);
      t0 = Now;
      bool open = false;
      z.P.eyes = "star";
      while (p.surf == "air") {
        float e1 = (float)(Now - t0);
        if (e1 > 0.5f && !open) {
          open = true;
          p.P.h1 = "umbrella";
          p.P.amt = 0;
          p.q.v += 6;
        }
        if (open) {
          p.P.amt = Cl((e1 - 0.5f) * 5, 0, 1);
          p.P.a1 = 2.4f;
          p.P.f1 = 0;
          p.P.a0 = 0.7f;
          p.P.splay = 0.4f;
          p.chute = true;
          p.chuteX = Cl((cx + d * 8 * u - p.X) / 2, -46 * s, 46 * s);
          p.P.ly = 0.7f;
        } else p.P.a0 = p.P.a1 = 1.8f;
        if (e1 % 2.6f > 2.3f) p.P.eyes = "closed";
        else p.P.eyes = "big";
        if (e1 < 1.6f) z.LookAt(ux, uy, false);
        else z.LookAt(p.X, p.Y, false);
        yield return null;
      }
      p.chute = false;
      p.P.splay = 0;
      p.P.ly = 0;
      p.P.lean = 0;
      if (!K.Two2) yield break;
      yield return 0.3f;
      for (int i = 0; i < 6; i++) {
        p.P.amt = 1 - i / 6f;
        yield return 0.03f;
      }
      p.P.h1 = null;
      p.P.a0 = p.P.a1 = 0;
      z.dir = p.X >= z.X ? 1 : -1;
      p.P.turn = 14;
      p.P.eyes = "swirl";
      yield return 0.9f;
      if (!K.Two2) yield break;
      p.P.eyes = "star";
      p.P.ly = -0.9f;
      p.SayX("works.me");
      yield return 0.6f;
      p.P.ly = 0;
      yield return K.Duet(p, Wait(2.0), z.Claps(5));
      if (!K.Two2) yield break;
      z.P.eyes = "happy";
      yield return K.Duet(p, p.SootOff(), z.Giggle(1.5f));
      if (!K.Two2) yield break;
      z.P.eyes = null;
    } else if (way == 1) {
      // and now the real one
      Thing big = p.Put("fwbig", cx + d * 47 * u, 0);
      big.dir = -d;
      big.Facing(-d * big.p.view);
      big.grow = 0.02f;
      z.P.eyes = null;
      p.P.eyes = "sly";
      yield return 0.3f;
      yield return K.Duet(p, p.Unpack(big), z.Go(cx - d * 12 * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = d;
      z.P.turn = 40;
      z.P.eyes = "big";
      p.dir = -d;
      p.P.turn = 34;
      p.P.a1 = 1.6f;
      p.P.f1 = 2;
      p.SayX("works.big");
      yield return 2.4f;
      p.P.a1 = p.P.f1 = 0;
      if (!K.Two2) yield break;
      yield return K.Of(z, z.Gulp());
      if (!K.Two2) yield break;
      Func<V> bf = delegate {
        float f = 1 - big.q.b;
        return big.At(1.6f + 5.0f * f, -2.4f + 2.0f * f, 2.6f);
      };
      yield return K.Duet(p, p.Lights(big, bf, 23, cx + d * 6 * u, 3.0f, 1), z.StepBack(4, 0.5f));
      if (!K.Two2) yield break;
      t0 = Now;
      while (big.q.b < 1 && Now - t0 < 3) {
        foreach (Buddy b in both) {
          b.dir = d;
          b.P.turn = 40;
          b.P.hip = 1.7f;
          b.P.eyes = "strain";
          b.P.a0 = b.P.a1 = 2.3f;
          b.P.bx = 0.12f * Sin2(Now * 40);
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      // it goes up. A little. It has changed its mind
      big.q.a = 1;
      big.fall = false;
      t0 = Now;
      while (Now - t0 < 1.5) {
        float k = (float)(Now - t0) / 1.5f;
        big.y = fl - 9 * u * Sin2(k * 3.14159) * (0.8f + 0.2f * Sin2(k * 40));
        big.tilt = 7 * Sin2(k * 22) * k;
        big.x += 0.12f * u * Sin2(k * 31);
        p.Embers(big.x, big.y, -0.6f, 3);
        foreach (Buddy b in both) {
          b.P.hip = 3;
          b.P.bx = 0;
          b.P.a0 = b.P.a1 = 0.6f;
          b.P.eyes = "big";
          b.LookAt(big.x, big.y - 12 * u, false);
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      big.y = fl;
      big.q.a = 0;
      p.K.At(p, delegate { K.Dust(big.x, fl, 6, s); });
      t0 = Now;
      while (Now - t0 < 0.62) {
        float k = (float)(Now - t0) / 0.62f;
        big.tilt = -d * 90 * k * k;
        big.y = fl + (U(15.5f) - U(5.4f)) * k * k;
        if (!K.Two2) yield break;
        yield return null;
      }
      big.tilt = -d * 90;
      p.q.v -= 4;
      z.q.v -= 4;
      K.At(p, delegate { K.Dust(big.x, fl, 12, s); });
      yield return 0.7f;
      if (!K.Two2) yield break;
      // it looks at them. They look at each other
      p.dir = -d;
      p.P.turn = 40;
      yield return 0.5f;
      p.dir = d;
      yield return 0.35f;
      big.q.a = 1;
      Bee fly = new Bee();
      fly.x = big.x;
      fly.y = fl - U(5.4f);
      fly.a = -d * 90;
      fly.v = 4;
      int stage = 0;
      float xe = d > 0 ? Math.Max(lo + 6 * u, cx - 70 * u) : Math.Min(hi - 6 * u, cx + 70 * u), spun = 0;
      bool pj = false, zj = false, ck = false;
      t0 = Now;
      while (Now - t0 < 12) {
        float dt = K.dtNow;
        fly.v += (float)Math.Min(1, dt * 5) * ((stage == 4 ? 150 : 96) - fly.v);
        p.Steer(big, fly, dt);
        if (stage == 0) fly.y = Lerp(fly.y, fl - U(6.4f), 0.1f);
        // low over the floor: they jump. The clock jumps too
        if (stage == 0) {
          float dp = (fly.x - p.X) * d, dz = (fly.x - z.X) * d, dc = (fly.x - clock.x) * d;
          if (!pj && dp < 36 * u) {
            pj = true;
            p.P.a0 = p.P.a1 = 2.4f;
            p.P.eyes = "big";
            p.P.tuck = 1;
            p.Hop(78);
          }
          if (!zj && dz < 36 * u) {
            zj = true;
            z.P.a0 = z.P.a1 = 2.4f;
            z.P.eyes = "big";
            z.P.tuck = 1;
            z.Hop(78);
          }
          if (!ck && dc < 12 * u) {
            ck = true;
            clock.onTick = null;
            clock.Throw(0, -330 * s, 0);
          }
          if ((xe - fly.x) * d > 0) {
            stage = 1;
            fly.turn = d * 640;
            spun = 0;
          }
        } else if (stage == 1) {
          spun += Math.Abs(fly.turn) * dt;
          if (spun >= 180) {
            fly.a = d * 90;
            fly.turn = 0;
            stage = 2;
          }
        }
        // back over their heads
        else if (stage == 2) {
          foreach (Buddy b in both)
            if (b.OnSurf) {
              b.P.tuck = 0;
              b.P.hip = 1.0f;
              b.P.q = -0.16f;
              b.P.a0 = b.P.a1 = 0;
              b.P.eyes = "closed";
            }
          if ((fly.x - cx - d * 6 * u) * d > 0) {
            stage = 3;
            fly.turn = -d * 430;
            spun = 0;
          }
        }
        // round and round
        else if (stage == 3) {
          spun += Math.Abs(fly.turn) * dt;
          foreach (Buddy b in both)
            if (b.OnSurf) {
              b.P.hip = 2.6f;
              b.P.q = 0;
              b.P.eyes = "big";
              b.LookAt(fly.x, fly.y, false);
            }
          if (spun >= 720 + 90) {
            fly.a = 0;
            fly.turn = 0;
            stage = 4;
          }
        } else {
          foreach (Buddy b in both)
            if (b.OnSurf) {
              b.P.hip = 3;
              b.LookAt(fly.x, fly.y, false);
            }
          if (fly.y < by - 6 * u) break;
        }
        foreach (Buddy b in both)
          if (b.OnSurf && stage < 2) {
            b.P.tuck = 0;
            b.P.a0 = b.P.a1 = 0.7f;
            b.dir = fly.x >= b.X ? 1 : -1;
          }
        if (p.surf != "ground" && p.surf != "air" || z.surf != "ground" && z.surf != "air" || big.gone) yield break;
        yield return null;
      }
      // and that is what was in it
      float gx = fly.x, gy = fly.y;
      big.End();
      p.stuff.Remove(big);
      float ox = Cl(gx, mon.work.Left + 62 * u, mon.work.Right - 62 * u);
      p.Blooms(gx, gy, "ball", 48, "#FF4D5E", "#FFC93A", "#FFFFFF");
      foreach (Buddy b in both) {
        b.P.eyes = "big";
        b.P.tuck = 0;
        b.P.a0 = b.P.a1 = 0;
        b.P.hip = 3;
      }
      while (p.surf == "air" || z.surf == "air") yield return null;
      if (!K.Two2) yield break;
      clock.onTick = null;
      Func<V> up1 = delegate { return new V(ox, gy + 6 * u); };
      yield return p.Marvel(z, up1, 0.45);
      if (!K.Two2) yield break;
      p.Blooms(ox - d * 24 * u, gy + 16 * u, "ring", 40, "#4C9DFF", "#C77DFF");
      yield return p.Marvel(z, up1, 0.45);
      if (!K.Two2) yield break;
      z.Blooms(ox + d * 20 * u, gy + 8 * u, "willow", 44, "#FFC93A");
      foreach (Buddy b in both) b.P.eyes = "star";
      yield return K.Duet(p, p.SitDown(false), z.SitDown(false));
      if (!K.Two2) yield break;
      foreach (Buddy b in both) {
        b.dir = d;
        b.P.turn = 14;
      }
      yield return p.Marvel(z, up1, 2.4);
      if (!K.Two2) yield break;
      z.P.eyes = "half";
      z.P.lx = p.X > z.X ? 1 : -1;
      z.SayX("works.small");
      yield return 2.5f;
      if (!K.Two2) yield break;
      z.P.lx = 0;
      p.P.eyes = "happy";
      yield return K.Of(p, p.Nod(2));
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.StandUp(), z.StandUp());
      if (!K.Two2) yield break;
    } else {
      // the last one goes up. And up. And up
      yield return K.Duet(p, p.Lights(w[2], delegate { return p.FuseAt(w[2]); }, 19, cx + d * 6 * u, 2.4f, 1),
          z.Go(cx - d * 14 * u, "walk"));
      if (!K.Two2) yield break;
      z.dir = d;
      z.P.turn = 40;
      Func<V> bot = delegate { return new V(w[2].x, fl - 12 * u); };
      t0 = Now;
      while (w[2].q.b < 1 && Now - t0 < 3) {
        foreach (Buddy b in both) b.LookAt(w[2].x, fl - 12 * u, false);
        if (!K.Two2) yield break;
        yield return null;
      }
      float tx = Cl(w[2].x - d * 6 * u, mon.work.Left + 14 * u, mon.work.Right - 14 * u);
      rk = p.Rocket(w[2], tx, mon.scr.Top - 30 * u, 2.1f, null);
      while (!rk.gone) {
        foreach (Buddy b in both) {
          b.LookAt(rk.x, rk.y, false);
          b.P.eyes = "star";
          b.P.lean = -5;
        }
        if (!K.Two2) yield break;
        yield return null;
      }
      // now
      yield return p.Marvel(z, delegate { return new V(tx, mon.scr.Top); }, 1.6);
      if (!K.Two2) yield break;
      foreach (Buddy b in both) b.P.eyes = null;
      yield return p.Marvel(z, delegate { return new V(tx, mon.scr.Top); }, 1.4);
      if (!K.Two2) yield break;
      p.dir = -d;
      p.P.turn = 40;
      yield return 0.6f;
      yield return K.Duet(p, p.Shrug(), Lately(0.3, z.Shrug()));
      if (!K.Two2) yield break;
      // hm. There is something coming
      float gx = cx + d * 13 * u, y0 = fl - 118 * u;
      if (Math.Abs(p.X - gx) < 15 * u) {
        yield return K.Of(p, p.Go(gx - d * 17 * u, "walk"));
        if (!K.Two2) yield break;
      }
      Thing down = p.Air("fwdown", gx, y0, 0);
      down.q.n = w[2].q.n;
      down.fall = false;
      down.walls = false;
      down.dir = 1;
      float vy = 130 * u;
      bool wide1 = false;
      Buddy near = Math.Abs(p.X - gx) < Math.Abs(z.X - gx) ? p : z;
      if (Math.Abs(z.X - p.X) < 17 * u) {
        yield return K.Of(z, z.Go(p.X - d * 18 * u, "walk"));
        if (!K.Two2) yield break;
      }
      t0 = Now;
      while (down.y < fl && Now - t0 < 9) {
        float dt = K.dtNow;
        if (!wide1 && down.y > fl - 66 * u) { wide1 = true; }
        if (wide1) {
          down.q.a = Math.Min(1, down.q.a + dt * 5);
          vy += (17 * u - vy) * Math.Min(1, dt * 7);
          down.tilt = 7 * Sin2(Now * 2.2);
          down.x = gx + 1.5f * u * Sin2(Now * 2.2 + 1.2);
        }
        down.y = Math.Min(fl, down.y + vy * dt);
        foreach (Buddy b in both) {
          b.dir = d;
          b.P.turn = 34;
          b.LookAt(down.x, down.y - 8 * u, false);
          b.P.eyes = wide1 ? "big" : null;
        }
        if (!K.Two2 || down.gone) yield break;
        yield return null;
      }
      down.y = fl;
      down.x = gx;
      down.tilt = 0;
      K.At(p, delegate { K.Dust(gx, fl, 4, s); });
      float a0 = down.q.a;
      t0 = Now;
      while (Now - t0 < 0.5) {
        down.q.a = a0 * (1 - (float)(Now - t0) / 0.5f);
        if (!K.Two2) yield break;
        yield return null;
      }
      down.q.a = 0;
      yield return 0.9f;
      if (!K.Two2) yield break;
      // it stands there. He goes a little nearer. He gives it a little push
      yield return K.Of(near, near.Go(gx - d * 11.5f * u, "sneak"));
      if (!K.Two2 || down.gone) yield break;
      near.dir = d;
      near.P.turn = 44;
      near.P.lean = 8;
      yield return 0.8f;
      near.P.a1 = 1.2f;
      near.P.f1 = 1.6f;
      near.P.eyes = "half";
      yield return 0.4f;
      near.P.f1 = 2.7f;
      yield return 0.12f;
      if (!K.Two2) yield break;
      float px = gx, py = fl - U(9);
      near.stuff.Remove(down);
      p.stuff.Remove(down);
      down.End();
      near.Blooms(px, py - 3 * u, "pop", 13, "#FF4D7E", "#FFE27A");
      near.P.a1 = near.P.f1 = 0;
      near.P.lean = -6;
      near.q.v += 4;
      foreach (Buddy b in both) b.P.eyes = "closed";
      yield return 0.25f;
      near.P.lean = 0;
      foreach (Buddy b in both) b.P.eyes = null;
      yield return 1.4f;
      if (!K.Two2) yield break;
      K.Facing2(40);
      yield return 0.5f;
      near.SayX("works.tiny");
      yield return 2.5f;
      if (!K.Two2) yield break;
      yield return K.Duet(p, p.Giggle(1.5f), z.Giggle(1.3f));
      if (!K.Two2) yield break;
    }

    // everything back where it came from
    foreach (Buddy b in both) {
      b.Easy();
      b.costume = null;
    }
    clock.onTick = null;
    clock.q.a = 0;
    clock.x = kx;
    clock.y = fl;
    yield return K.Duet(p, p.BottlesIn(w), z.PutAway(clock, 19, "trot"));
    if (!K.Two2) yield break;
    yield return K.MeetUp(19 * u, "walk");
    if (!K.Two2) yield break;
    // and one very last spark, late
    foreach (Buddy b in both) b.P.turn = 10;
    float sx = Cl((X + o.X) / 2 + d * 14 * u, mon.Min, mon.Max), sy = fl - 78 * u;
    PFx sp = null;
    K.At(this, delegate {
      sp = K.Fx("spark", sx, sy);
      sp.life = 2.2f;
      sp.vy = 60 * s;
      sp.vx = -d * 14 * s;
      sp.own = PetBrain.PUFF + 10;
    });
    yield return Marvel(o, delegate { return new V(sp.x, sp.y); }, 2.0);
    if (!K.Two2) yield break;
    z.SayX(what + ".last");
    yield return 2.7f;
    if (!K.Two2) yield break;
    foreach (Buddy b in both) b.P.eyes = "happy";
    yield return K.Duet(p, p.Nod(2), Wait(0.5));
    foreach (Buddy b in both) {
      b.P.eyes = null;
      b.P.turn = 14;
    }
    yield return 0.4f;
  }
  static IEnumerator Lately(double sec, IEnumerator e) {
    yield return sec;
    yield return e;
  }
}
