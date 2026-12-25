// Clawd the desktop pet, the toy box: the nuke. They have no idea what it is, and they never find out.
//   the fuse     how long they need until one of them sets it off by accident. Drawn when it is taken out of the bar: most of the time
//                20 minutes to four hours, now and then 11 to 20 minutes, never less than 10. Only the time it really lies out counts
//   the plays    what they do with it until then (clawd_pet_nukeplay.cs). The longer it lies there, the nearer to the button
//   the accident twelve innocent ways to press it (Fatal), then a small calm moment: "huh."
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Threading;

partial class ToyBox {
  // ---------- the fuse ----------
  // seconds: 11 to 20 minutes, or 20 minutes to 4 hours
  public static double DrawFuse(Random r) {
    double a = r.NextDouble();
    return a < 0.12 ? 660 + 540 * r.NextDouble() : 1200 * Math.Pow(12, r.NextDouble());
  }
  void Born(ToyItem it) {
    if (it.n != "nuke") return;
    it.fuse = DrawFuse(R);
    it.lived = 0;
    it.close = 0;
    it.art = 0;
  }
  // how near it is: 0 = just taken out, 1 = now
  static float Ripe(ToyItem it) { return it.fuse <= 0 ? 0 : (float)Math.Min(1, it.lived / it.fuse); }
  // the button, on the screen
  public PointF Btn(ToyItem it) { return it.b.Out(-4.6f * it.face * it.b.k, (it.d.cy - 17.4f) * it.b.k); }
  void LiveNuke(ToyItem it) {
    ToyLook q = it.q;
    q.a = (q.a + it.prop * dt) % 360;
    it.prop *= Math.Max(0, 1 - 0.9f * dt);
    if (Math.Abs(it.b.vx) + Math.Abs(it.b.vy) > 60) it.prop = Math.Max(it.prop, 500);
    q.n = it.art;
    if (it.down > 0) {
      it.down -= dt;
      q.b = Math.Min(1, q.b + dt * 14);
    } else q.b = Math.Max(0, q.b - dt * 7);
    q.d = Math.Max(0, q.d - dt / 240);
    if (it.armed) {
      q.c = Math.Min(1, q.c + dt * 0.35f);
      it.prop = Math.Max(it.prop, 260);
    } else q.c = Math.Max(0, q.c - dt * 0.8f);
  }
  // it bumps into something: the lamp blinks, and that is all. It is patient
  public void NukeBump(ToyItem it, float v) {
    it.q.c = Math.Max(it.q.c, Cl(v / 1400, 0.1f, 0.4f));
    it.prop = Math.Max(it.prop, 300 + v * 0.4f);
    if (v > 500) it.down = Math.Max(it.down, 0.1f);
  }
  public void Press1(ToyItem it) {
    it.down = 0.5f;
    if (it.armed) return;
    it.armed = true;
    armedAt = now;
    dirty = true;
    K.Log("the button is pressed after " + (it.lived / 60).ToString("0.0", Inv) + " min");
    PointF p = Btn(it);
    K.SparkAt(it.mon, p.X, p.Y, 4);
  }

  // ---------- may it? ----------
  // set by the real program (clawd_pet_host.cs)
  public static Func<bool> InCall;
  public static Func<Rectangle, int[]> Still;
  double okAt = -1, callAt = -99, armedAt = -99;
  bool call;
  public bool MayBoom(ToyItem it) {
    // on some computers a device renews the clock of the last input all the time: after five minutes that does not count any more
    Called();
    bool ok = (it.forced || it.armed && !K.BigOn || K.duo != null || K.Five(now)) && !call && !K.Hidden && !K.Leaving
        && now - K.lastKeyAt > KeyGap(it) && drag == null && !bar.open && it.Free && it.b.on == 1 && !it.b.awake
        && it.mon != null && K.mons.Contains(it.mon) && !K.PanelUp && !K.holdingCursor && !Playing(it.mon)
        && !K.Film.On && K.W.IdleSec() < 150 && (it.here > LATE || it.armed || now - K.curMovedAt > HandGap(it)
        && (K.W.IdleSec() > (it.here > HURRY ? 0.8 : 1.5) || K.C.readTyping && it.lived > it.fuse + 300) || it.armed
        && now - armedAt > 240);
    if (!ok) {
      okAt = -1;
      return false;
    }
    if (okAt < 0) okAt = now;
    return now - okAt > 1.2;
  }
  // in every frame, from Step
  double nextTry;
  void NukeStep() {
    BoomStep();
    CapStep();
    TidyStep();
    ToyItem it = Find("nuke");
    if (it == null || boom != null) return;
    RipeStep(it);
    it.stood = it.Lying && it.b.on == 2 && it.b.onBody != null && !it.b.onBody.post ? it.stood + dt : 0;
    if (it.stood > (it.lived >= it.fuse ? 30 : 200) && now > downAt) Down(it);
    if (now < nextTry) return;
    nextTry = now + 0.7;
    if (!it.armed && (it.lived < it.fuse || it.lived < 600)) return;
    if (!MayBoom(it) || K.duo != null) return;
    // he is here and busy, or at something big over there and may be about to come: a little later. From his window he comes down first
    Buddy a = null;
    foreach (Buddy b in Two)
      if (b.surf == "ground" && b.mon == it.mon && b.Free && !b.Asleep && b.bub == null && !K.HandOn(b))
        if (a == null || Math.Abs(b.X - it.b.x) < Math.Abs(a.X - it.b.x)) a = b;
    if (a == null) {
      ComeDown(it);
      return;
    }
    Buddy o = K.Other(a);
    bool both = With(o, it), far = o.Out && !o.away && o.mon != it.mon;
    if (!both && o.Out && (!far || it.here < HURRY && (K.BigOn || o.next != null))) {
      if (o.surf == "win" && o.mon == it.mon) ComeDown(it, o);
      return;
    }
    K.Log("nuke: " + (it.armed ? "it goes on" : "now"));
    Mishap(a, it);
  }
  // is he free to be in it, on the floor in front of it? And is he on its screen at all (then he gets his share in any case: AllSooty)
  bool With(Buddy o, ToyItem it) {
    return o.surf == "ground" && o.mon == it.mon && !o.away && !K.HandOn(o) && (o.act == null || o.act.prio < 2);
  }
  bool Here(Buddy o, Mon m) { return o.Out && !o.away && o.mon == m && o.surf != "inside"; }
  // one of them is at it, and it ends on the button (or it hums already and goes on)
  void Mishap(Buddy a, ToyItem it) {
    // alone: the other one goes on with what he is at, over there or up on his window, until it goes off
    Buddy o = K.Other(a);
    bool both = With(o, it), alone = o.Out && !o.away && !both;
    if (alone) K.BoxLone(a, K.Accident(a, null, it, it.armed));
    else K.BoxDuo(K.Accident(a, both ? o : null, it, it.armed));
    nextTry = now + 30;
  }
  // Whoever is on its screen gets his share, also up on a window, asleep, or in the owner's hand: soot, and a fright
  // as soon as he can. The two of the scene do it themselves (Accident)
  public readonly List<Buddy> crew = new List<Buddy>();
  readonly double[] fright = new double[2];
  void AllSooty() {
    foreach (Buddy b in Two) {
      if (!Here(b, boomMon) || K.duo != null && crew.Contains(b)) continue;
      if (boom.t > Boom.WAVE + 0.1f && burnt[b.who - 1] < boomT0) b.GetSooty();
      if (fright[b.who - 1] < boomT0 && boom.t < 4 && b.Calm) {
        fright[b.who - 1] = now;
        K.MyTurn(b);
        b.Do("startled", 2, b.Fright(scorchX));
        K.MyTurn(null);
      }
    }
  }
  // the owner has put it on top of something else (the skateboard, the box). Up there nobody gets at it, so after a while one of them lifts it down
  double downAt;
  void Down(ToyItem it) {
    downAt = now + 1;
    if (K.duo != null || K.Leaving || drag != null || bar.open || it.b.Low < it.mon.ground - 13.5f * it.mon.u) return;
    Buddy go = null;
    foreach (Buddy b in Two)
      if (b.Free && !b.Asleep && b.mon == it.mon && b.surf == "ground" && !K.HandOn(b) && b.bub == null
          && (go == null || Math.Abs(b.X - it.b.x) < Math.Abs(go.X - it.b.x)))
        go = b;
    if (go == null) {
      if (it.lived >= it.fuse) ComeDown(it);
      return;
    }
    downAt = now + 40;
    K.Log("the green one is lifted down by " + go.who);
    K.MyTurn(go);
    go.Do("given", 1, go.NukeDown(it));
    K.MyTurn(null);
  }
  // It happens to one of them while the other one is on another screen.
  Buddy lone;
  double loneAt;
  public void ByHimself(Buddy a, double t) {
    lone = a;
    loneAt = t;
  }
  public Buddy Lone { get { return lone != null && K.DuoSince == loneAt ? lone : null; } }
  public bool Far(Buddy b) {
    Buddy l = Lone;
    return l != null && l != b;
  }

  // ---------- the big one ----------
  public Boom boom;
  public Mon boomMon;
  Boom ready;
  Thread making;
  ToyItem boomIt;
  public double boomT0;
  public double lastBoom = -1e9;
  public int booms;
  public float scorchX;
  public string scorchDay = "", scorchMon = "";
  bool swept;
  int boomTick;
  public double boomMs;
  public int boomN;
  // the shards and the cloud need a moment to be made: that is done beside everything else, while it hums
  public void MakeReady(ToyItem it) {
    if (making != null || ready != null || boom != null) return;
    Mon m = it.mon;
    float x = it.b.x - m.scr.Left, y = m.ground - m.scr.Top;
    int w = m.scr.Width, h = m.scr.Height, e = m.e, seed = R.Next();
    boomIt = it;
    making = new Thread(delegate() {
      try {
        ready = new Boom(w, h, e, x, y, null, seed);
      } catch {
        ready = null;
      }
    });
    making.IsBackground = true;
    making.Start();
  }
  void Unmake() {
    if (making != null) {
      if (making.IsAlive) making.Join(3000);
      making = null;
    }
    if (ready != null) {
      ready.Dispose();
      ready = null;
      TidyLater();
    }
    if (boom == null) boomIt = null;
  }
  public bool Go(ToyItem it) {
    if (boom != null) return true;
    if (!items.Contains(it) || !MayBoom(it)) return false;
    if (making == null || boomIt != it) {
      Unmake();
      MakeReady(it);
      return false;
    }
    if (making.IsAlive) {
      if (!auto) return false;
      making.Join();
    }
    if (ready == null) {
      Unmake();
      return false;
    }
    boom = ready;
    ready = null;
    making = null;
    boomMon = it.mon;
    boomT0 = now;
    swept = false;
    cap = null;
    lastBoom = now;
    booms++;
    scorchX = it.b.x;
    scorchDay = K.W.Local.ToString("yyyy-MM-dd", Inv);
    scorchMon = it.mon.scr.X + "," + it.mon.scr.Y;
    boom.Picture(auto ? null : Still != null ? Still(boomMon.scr) : null);
    stillFrom = K.cur;
    it.b.off = true;
    it.spot = "boom";
    it.armed = false;
    K.Log("BOOM at " + (int)it.b.x + " after " + (it.lived / 60).ToString("0.0", Inv) + " min, " +
        (boom.HasStill ? "with" : "without") + " the still picture");
    dirty = true;
    if (!auto) BoomGuard.Start();
    return true;
  }
  PointF stillFrom;
  void BoomStep() {
    if (boom == null) return;
    if (!K.mons.Contains(boomMon) || boom.SW != boomMon.scr.Width || boom.SH != boomMon.scr.Height || K.Hidden
        || K.Leaving) {
      EndBoom();
      return;
    }
    BoomGuard.Beat();
    boom.Step(Math.Min(0.1f, dt));
    AllSooty();
    if (boom.HasStill && (boom.t > Boom.HEAL + 1.8f || Math.Max(K.lastKeyAt, K.busyAt) > boomT0
        || Math.Abs(K.cur.X - stillFrom.X) + Math.Abs(K.cur.Y - stillFrom.Y) > 3 || K.W.Buttons())) {
      boom.Drop();
      K.Log("the still picture is gone at " + boom.t.ToString("0.0", Inv));
    }
    if (!swept && boom.t > Boom.WAVE + 0.05f) {
      swept = true;
      gal.Swept(boomMon, scorchX);
      if (boomIt != null) {
        if (boomIt.knit) gal.Scarf(boomIt);
        Remove(boomIt);
        boomIt = null;
      }
      foreach (ToyItem i in items)
        if (i.Free && i.mon == boomMon) {
          float d = i.b.x - scorchX, k = 1 / (1 + Math.Abs(d) / (260 * i.mon.s));
          i.b.vx = (d < 0 ? -1 : 1) * (300 + 1500 * k) * i.mon.s / (0.6f + 0.4f * i.d.mass);
          i.b.vy = -(260 + 900 * k) * i.mon.s / (0.6f + 0.4f * i.d.mass);
          i.b.w = Rnd(-9, 9);
          i.b.Wake();
          i.touched = true;
        }
    }
    if (boom.t >= Boom.END) EndBoom();
  }
  public void EndBoom() {
    if (boom == null) return;
    if (boomN > 0) Paced();
    boom.Dispose();
    boom = null;
    BoomGuard.Stop();
    K.Layers.RemoveAll(delegate(Layer l) { return l.id == "boom"; });
    if (boomIt != null) {
      Remove(boomIt);
      boomIt = null;
    }
    K.Log("boom over");
    dirty = true;
    TidyLater();
  }
  void Asleep() {
    Unmake();
    if (boom != null) EndBoom();
    if (tidyAt >= 0) Tidy();
  }
  // Its pictures are as big as the monitor, about 50 MB together, and nobody needs them afterwards. But a program as quiet as this one looks
  // for what it can give back only once in many hours. So it is told to, once: some seconds after the end, as soon as both of them stand still
  // (it takes about a hundredth of a second), or at once when they hide from a game
  // Untidy: only for the test that shows what happens without it
  double tidyAt = -1;
  public int tidied;
  public double tidyMs;
  public bool Made { get { return making != null || ready != null; } }
  public static bool Untidy;
  void TidyLater() { tidyAt = now + 5; }
  void TidyStep() {
    // it went into the can while it hummed: what was made for it goes too
    if (boom != null || making != null && making.IsAlive) return;
    if (boomIt != null && !items.Contains(boomIt)) Unmake();
    if (tidyAt >= 0 && now > tidyAt && (!K.Fast || now > tidyAt + 90)) Tidy();
  }
  void Tidy() {
    tidyAt = -1;
    if (Untidy) return;
    long m0 = Environment.WorkingSet, w0 = System.Diagnostics.Stopwatch.GetTimestamp();
    System.Runtime.GCSettings.LargeObjectHeapCompactionMode =
        System.Runtime.GCLargeObjectHeapCompactionMode.CompactOnce;
    GC.Collect();
    tidyMs = (System.Diagnostics.Stopwatch.GetTimestamp() - w0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
    tidied++;
    Tell("toys memory " + m0 / 1048576 + " MB, tidied up " + Environment.WorkingSet / 1048576 + " MB, " +
        tidyMs.ToString("0", Inv) + " ms");
  }
  // everything on this monitor stands in the picture itself, so it is lit by the light and stands behind the smoke
  public void BoomLayer() { if (boom != null) Safely(BoomLayer0); }
  void BoomLayer0() {
    if (boom == null) return;
    List<Layer> rest = new List<Layer>(), front = new List<Layer>();
    boom.Cast.Clear();
    RectangleF s = boomMon.scr;
    foreach (Layer l in K.Layers) {
      RectangleF r = RectangleF.Intersect(l.r, s);
      if (r.Width < 1 || r.Height < 1 || l.id == "catch") {
        rest.Add(l);
        continue;
      }
      if (l.id == "panel" || boom.t > 10.5f && (l.id.StartsWith("clawd") || l.id.StartsWith("words"))) {
        front.Add(l);
        continue;
      }
      if (l.id == "scorch" && boom.t < 3) continue;
      Boom.Actor a = Snap(l);
      if (a != null) boom.Cast.Add(a);
    }
    long w0 = System.Diagnostics.Stopwatch.GetTimestamp();
    if (boomN == 0) pace.Clear();
    boom.Paint();
    boomMs += (System.Diagnostics.Stopwatch.GetTimestamp() - w0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
    boomN++;
    pace.Add(new double[] { boom.t, w0 / (double)System.Diagnostics.Stopwatch.Frequency });
    Boom q = boom;
    Layer b = new Layer();
    b.id = "boom";
    b.r = boomMon.scr;
    b.hit = false;
    b.key = "boom" + boomTick++;
    b.draw = delegate(Graphics g) { g.DrawImageUnscaled(q.Bmp, b.r.X, b.r.Y); };
    b.raw = q.Px;
    K.Layers.Clear();
    K.Layers.AddRange(rest);
    K.Layers.Add(b);
    K.Layers.AddRange(front);
  }
  // how evenly it ran: pictures a second in the first 3 seconds, until 8, and after that, and the longest wait between two of them
  readonly List<double[]> pace = new List<double[]>();
  void Paced() {
    double[] n = new double[3], s = new double[3];
    double worst = 0;
    for (int i = 1; i < pace.Count; i++) {
      double d = pace[i][1] - pace[i - 1][1], a = pace[i][0];
      int p = a < 3 ? 0 : a < 8 ? 1 : 2;
      n[p]++;
      s[p] += d;
      worst = Math.Max(worst, d);
    }
    string r = "boom pictures " + boomN + ", " + (boomMs / boomN).ToString("0.0", Inv) + " ms each; a second: " +
        (n[0] / Math.Max(1e-6, s[0])).ToString("0", Inv) + ", " + (n[1] / Math.Max(1e-6, s[1])).ToString("0", Inv) +
        ", " + (n[2] / Math.Max(1e-6, s[2])).ToString("0", Inv) + "; longest wait " +
        (worst * 1000).ToString("0", Inv) + " ms";
    Tell(r);
    pace.Clear();
    boomN = 0;
    boomMs = 0;
  }
  Boom.Actor Snap(Layer l) {
    int w = l.r.Width, h = l.r.Height;
    if (w < 1 || h < 1 || w > 4000) return null;
    Boom.Actor a = new Boom.Actor();
    a.soot = false;
    a.w = w;
    a.h = h;
    a.x = l.r.X - boomMon.scr.X;
    a.y = l.r.Y - boomMon.scr.Y;
    a.a = new int[w * h];
    using (Bitmap b = new Bitmap(w, h, PixelFormat.Format32bppPArgb)) {
      using (Graphics g = Graphics.FromImage(b)) {
        g.TranslateTransform(-l.r.X, -l.r.Y);
        l.draw(g);
      }
      BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
      Pixels.Read(d.Scan0, a.a, 0, a.a.Length);
      b.UnlockBits(d);
    }
    return a;
  }

  // ---------- black from head to foot ----------
  // the same Clawd, black all over and only his eyes light. After he has shaken himself he is charred: clawd_pet_char.cs
  readonly Bitmap[] sootB = new Bitmap[2];
  public void Sooty(Graphics g, Buddy b) {
    // in the can
    if (b == guest && deep) {
      GraphicsState st = g.Save();
      g.SetClip(new RectangleF(b.X - 2000, bar.RimY - 4000, 4000, 4000), CombineMode.Intersect);
      Sooty1(g, b);
      g.Restore(st);
      return;
    }
    // deep down in the box: nothing of him sticks out at its sides or under it
    ToyItem h = HouseOf(b);
    if (h != null && h.split && h.oy < 3) {
      GraphicsState st = g.Save();
      g.SetClip(new RectangleF(b.X - 2000, h.b.Low - 8 * h.b.k - 4000, 4000, 4000), CombineMode.Intersect);
      Sooty1(g, b);
      g.Restore(st);
    } else Sooty1(g, b);
  }
  void Sooty1(Graphics g, Buddy b) {
    float k = b.soot;
    if (k <= 0.97f) {
      b.Draw(g, false);
      return;
    }
    Rectangle r = Rect(b.Bounds());
    int w = r.Width, h = r.Height, n = b == K.A ? 0 : 1;
    if (w < 2 || h < 2 || w > 1600 || h > 1200) {
      b.Draw(g, false);
      return;
    }
    if (sootB[n] == null || sootB[n].Width < w || sootB[n].Height < h) {
      if (sootB[n] != null) sootB[n].Dispose();
      sootB[n] = new Bitmap(w + 40, h + 40, PixelFormat.Format32bppPArgb);
    }
    using (Graphics q = Graphics.FromImage(sootB[n])) {
      q.Clear(Color.Transparent);
      q.TranslateTransform(-r.X, -r.Y);
      b.Draw(q, false);
    }
    BitmapData d = sootB[n].LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite,
        PixelFormat.Format32bppPArgb);
    int[] line = new int[w];
    for (int y = 0; y < h; y++) {
      IntPtr p = new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride);
      Pixels.Read(p, line, 0, w);
      for (int x = 0; x < w; x++) {
        int c = line[x], al = c >> 24 & 255;
        if (al < 200) continue;
        int R1 = c >> 16 & 255, G1 = c >> 8 & 255, B1 = c & 255, z = Boom.Soot(R1, G1, B1);
        line[x] = al << 24 | (z >> 16 & 255) * al / 255 << 16 | (z >> 8 & 255) * al / 255 << 8 | (z & 255) * al / 255;
      }
      Pixels.Write(line, 0, p, w);
    }
    sootB[n].UnlockBits(d);
    g.DrawImage(sootB[n], r, 0, 0, w, h, GraphicsUnit.Pixel);
  }
  // ---------- over a restart ----------
  public string nukeName;
  bool wasArmed, wasKnit;
  double wasHere;
  void NukeMemory(List<string> l) {
    if (booms > 0)
      l.Add("@boom " + lastBoom.ToString("0", Inv) + " " + booms.ToString(Inv) + " " + F(scorchX) + " " +
          (scorchDay == "" ? "-" : scorchDay) + " " + (scorchMon == "" ? "-" : scorchMon) + " " +
          burnt[0].ToString("0", Inv) + " " + burnt[1].ToString("0", Inv));
    ToyItem it = Find("nuke");
    if (it != null && it.armed) l.Add("@armed 1");
    if (it != null && it.here > 1) l.Add("@here " + it.here.ToString("0", Inv));
    if (it != null && it.knit) l.Add("@knit 1");
    if (nukeName != null) l.Add("@name " + nukeName);
  }
  void NukeRemember(string[] a) {
    if (a[0] == "@boom" && a.Length > 5) {
      lastBoom = Nd(a[1]);
      booms = (int)N(a[2]);
      scorchX = N(a[3]);
      scorchDay = a[4] == "-" ? "" : a[4];
      scorchMon = a[5] == "-" ? "" : a[5];
      if (a.Length > 7) {
        burnt[0] = Nd(a[6]);
        burnt[1] = Nd(a[7]);
      }
    } else if (a[0] == "@armed") wasArmed = true;
    else if (a[0] == "@here" && a.Length > 1) wasHere = Math.Max(0, Math.Min(1e6, Nd(a[1])));
    else if (a[0] == "@knit") wasKnit = true;
    else if (a[0] == "@name" && a.Length > 1) nukeName = a[1];
    ToyItem it = Find("nuke");
    if (it != null) {
      if (wasArmed) it.armed = true;
      if (wasHere > 0) {
        it.here = wasHere;
        wasHere = 0;
      }
      if (wasKnit) it.knit = it.q.on = true;
    }
  }
}

// if the program should ever get stuck in the middle of it, the picture must not stay: a thread of its own ends the program then. Its
// windows go with it, and the place below the screen starts a new one when it is asked to
static class BoomGuard {
  static volatile bool on;
  static long beat, from;
  static double Sec(long a) {
    return (System.Diagnostics.Stopwatch.GetTimestamp() - a) / (double)System.Diagnostics.Stopwatch.Frequency;
  }
  public static void Start() {
    from = beat = System.Diagnostics.Stopwatch.GetTimestamp();
    if (on) return;
    on = true;
    Thread t = new Thread(delegate() {
      while (on) {
        Thread.Sleep(200);
        if (on && (Sec(Interlocked.Read(ref beat)) > 3 || Sec(Interlocked.Read(ref from)) > 40)) Environment.Exit(4);
      }
    });
    t.IsBackground = true;
    t.Priority = ThreadPriority.AboveNormal;
    t.Start();
  }
  public static void Beat() { Interlocked.Exchange(ref beat, System.Diagnostics.Stopwatch.GetTimestamp()); }
  public static void Stop() { on = false; }
}

partial class PetBrain {
  // ---------- how it happens. on = the button is down already and it hums ----------
  public static readonly string[] FATAL = { "sit", "nap", "drum", "jump", "polish", "bell", "sneeze", "five", "cake",
      "ball", "duck", "magnet", "cut", "pat" };
  public string fatal, forceFatal;
  public bool fatalDone;
  // ea is what "a" does, eo what the other one does
  IEnumerator ParOf(Buddy a, IEnumerator ea, IEnumerator eo) {
    if (eo == null) eo = Nothing(0.05);
    return a == A ? Par(ea, eo) : Par(eo, ea);
  }
  IEnumerator FatalRun(Buddy a, ToyItem it, Buddy o) {
    fatalDone = false;
    yield return a.Fatal(it, fatal, o);
    fatalDone = true;
  }
  public IEnumerator Accident(Buddy a, Buddy o, ToyItem it, bool on) {
    cb = a;
    if (!on) {
      List<string> l = new List<string>(FATAL);
      if (o == null) l.Remove("five");
      foreach (string n in new string[] { "cake", "ball", "duck", "magnet" })
        if (a.Lies(n) == null) l.Remove(n);
        else {
          l.Add(n);
          l.Add(n);
        }
      l.Remove("cut");
      l.Remove("pat");
      ToyItem ld = Box.Load(it);
      if (ld != null) {
        l.Clear();
        ToyItem ck = Box.LoadOf(it, "cake");
        l.Add(ck != null && ck.q.n < 8 ? "cut" : "pat");
      }
      fatal = forceFatal != null ? forceFatal : l[rnd.Next(l.Count)];
      Log("accident " + fatal + " by " + a.who);
      yield return ParOf(a, FatalRun(a, it, o), o == null ? null : o.Bystander(it, a));
      if (!it.armed) {
        Log("it did not work out");
        if (it.rider != null) {
          it.rider.DropOff();
          it.rider = null;
        }
        yield break;
      }
    }
    // a small calm moment. It hums
    Box.MakeReady(it);
    if (it.rider != null) {
      Buddy up = it.rider;
      yield return ParOf(up, up.HopOff(it, up.X > (it.mon.work.Left + it.mon.work.Right) / 2f ? -1 : 1), null);
    }
    yield return 0.4f;
    if (!Box.items.Contains(it) || !it.Free) yield break;
    Buddy p = a, r = o;
    yield return ParOf(p, p.Listen1(it), r == null ? null : r.Across(it, p.X < it.b.x ? 1 : -1));
    if (!Box.items.Contains(it) || !it.Free) yield break;
    cb = p;
    p.SayV(on ? "nuke.again" : "nuke.hum");
    yield return 2.2f;
    if (r != null) {
      cb = r;
      r.dir = it.b.x > r.X ? 1 : -1;
      r.P.turn = 40;
      r.SayV("nuke.hum2");
      yield return 2.0f;
    }
    double t0 = tNow;
    while (tNow - t0 < 7 && !Box.Go(it)) {
      if (!Box.items.Contains(it) || !it.Free) yield break;
      yield return 0.1f;
    }
    // the owner is busy: it goes on humming, they go on with their day
    if (Box.boom == null) {
      cb = p;
      p.P.eyes = null;
      p.P.lean = 0;
      p.SayV("nuke.wait");
      yield return 2;
      yield break;
    }
    // --- light ---
    Buddy other = Box.Lone == p ? Other(p) : null, near = other != null && !other.away && other.mon == it.mon ? other
        : null;
    if (near != null) other = null;
    if (other != null && other.Free && !other.away && !HandOn(other)) {
      cb = other;
      other.Over("far", other.FarLight(it.mon));
      cb = p;
    }
    Buddy[] us = r == null ? new Buddy[] { p } : new Buddy[] { p, r };
    Box.crew.Clear();
    Box.crew.AddRange(us);
    float gx = it.b.x;
    foreach (Buddy b in us) {
      b.HushNow();
      b.P.lean = 0;
      b.P.eyes = "big";
      b.P.a0 = b.P.a1 = 0.9f;
      b.P.f0 = b.P.f1 = 0;
      b.dir = gx > b.X ? 1 : -1;
      b.P.turn = 34;
    }
    while (Box.boom != null && Box.boom.t < Boom.WAVE + 0.1f) yield return null;
    foreach (Buddy b in us) {
      b.GetSooty();
      b.P.eyes = "closed";
      b.P.lean = -20;
      b.P.a0 = b.P.a1 = 1.8f;
      b.VX = -b.dir * 330 * b.s;
      b.Jolt(-9, -20);
      b.P.puff = true;
    }
    while (Box.boom != null && Box.boom.t < 2.4f) yield return null;
    foreach (Buddy b in us) {
      b.P.puff = false;
      b.P.lean = 0;
      b.P.a0 = b.P.a1 = 0;
      b.P.hip = 2.4f;
      b.P.splay = 0.6f;
    }
    while (Box.boom != null && Box.boom.t < 4.6f) yield return null;
    foreach (Buddy b in us) {
      b.P.eyes = "big";
      b.P.ly = -1;
      b.P.lx = b.dir * 0.6f;
      b.P.hip = 3;
      b.P.splay = 0;
      b.dir = gx > b.X ? 1 : -1;
      b.P.turn = 24;
    }
    while (Box.boom != null && Box.boom.t < 9.6f) {
      foreach (Buddy b in us) b.P.lid = (tNow + b.id * 0.7) % 2.9 < 0.13 ? 1 : 0;
      yield return null;
    }
    foreach (Buddy b in us) {
      b.P.lid = 0;
      b.P.ly = b.P.lx = 0;
      b.P.turn = 6;
    }
    // --- silence ---
    while (Box.boom != null && Box.boom.t < 11.6f) {
      foreach (Buddy b in us) b.P.lid = (tNow + b.id * 0.45) % 1.7 < 0.14 ? 1 : 0;
      yield return null;
    }
    // one of them is up on his window
    if (r != null) {
      FaceBoth(26);
      foreach (Buddy b in us) {
        b.P.lid = 0;
        b.P.lx = b.dir;
      }
      yield return 0.9f;
      cb = p;
      p.SayV("boom.us", 2);
      yield return 2.6f;
      cb = r;
      r.P.lid = 0.4f;
      yield return 0.5f;
      r.P.lid = 0;
      r.SayV("boom.no", 2);
      yield return 2.4f;
    } else if (near != null && near.Is("startled")) {
      cb = p;
      p.P.lid = 0;
      p.dir = near.X > p.X ? 1 : -1;
      p.P.turn = 26;
      p.P.lx = p.dir;
      p.P.ly = near.Y < p.Y - 20 * p.s ? -0.8f : 0;
      yield return 0.9f;
      p.SayV("boom.us", 2);
      yield return 3.1f;
      if (near.Is("startled")) {
        cb = near;
        near.SayV("boom.no", 2);
        cb = p;
        yield return 2.4f;
      }
      p.P.ly = 0;
    } else {
      cb = p;
      p.P.lid = 0;
      p.LookCursorNow();
      p.SayV("boom.me", 2);
      yield return 2.8f;
    }
    // and then something small comes down again
    while (Box.boom != null && Box.boom.t < 15.4f) yield return null;
    Box.DropCap();
    double tc = tNow;
    foreach (Buddy b in us) {
      b.P.lid = 0;
      b.P.eyes = "big";
    }
    while (Box.cap != null && tNow - tc < 5 && Box.cap.b.awake) {
      foreach (Buddy b in us) b.EyesOn(Box.cap);
      yield return null;
    }
    yield return 0.7f;
    foreach (Buddy b in us) b.P.eyes = null;
    if (Box.cap != null) {
      cb = p;
      p.SayV("boom.button", 2);
      yield return 2.7f;
    }
    while (Box.boom != null && Box.boom.t < 17.2f) yield return null;
    foreach (Buddy b in us) {
      b.P.Soft();
      b.P.turn = 14;
    }
    yield return ParOf(p, p.ShakeOff(0), r == null ? null : r.ShakeOff(0.5f));
    while (Box.boom != null) yield return null;
    cb = p;
    p.SayV("boom.theory");
    p.P.a1 = 1.7f;
    yield return 3.2f;
    p.P.a1 = 0;
    if (r != null) {
      cb = r;
      r.SayV("boom.theory2");
      yield return 2.8f;
    }
    foreach (Buddy b in us) b.P.Soft();
    cb = A;
  }
}

partial class Buddy {
  public float soot;
  public void LookCursorNow() { LookCursor(false); }
  // he sits on the other screen when it happens over there: he turns round to the light, and has no idea either
  public IEnumerator FarLight(Mon there) {
    int d = PetBrain.SideTo(mon, there, X), d0 = dir;
    float t0 = P.turn;
    bool cup = Full;
    yield return 0.2f;
    dir = d;
    P.turn = 42;
    P.eyes = "big";
    P.lx = d * 0.9f;
    P.ly = -0.3f;
    P.lean = -6;
    if (!cup) P.a0 = P.a1 = 0.5f;
    yield return 0.8f;
    if (!cup) P.a0 = P.a1 = 0;
    P.lean = 4;
    double t1 = Now;
    while (Now - t1 < 5.5) {
      P.lid = (Now + id * 0.7) % 2.6 < 0.13 ? 1 : 0;
      yield return null;
    }
    P.lid = 0;
    P.eyes = null;
    P.lean = 1;
    yield return 1.6f;
    P.lean = 0;
    P.lx = P.ly = 0;
    dir = d0;
    P.turn = t0;
    yield return 0.3f;
  }
  // it goes off on his screen while he is at something else: up on his window, asleep, or the owner strokes him. The
  // same as for the two in front of it (Accident),
  // but he stays where he is: from a window nobody is blown down
  public IEnumerator Fright(float gx) {
    HushNow();
    goalX = float.NaN;
    int d = gx > X ? 1 : -1;
    dir = d;
    P.turn = 34;
    P.eyes = "big";
    P.a0 = P.a1 = 0.9f;
    while (Bx.boom != null && Bx.boom.t < Boom.WAVE + 0.1f) yield return null;
    if (soot < 1) GetSooty();
    P.eyes = "closed";
    P.lean = -20;
    P.a0 = P.a1 = 1.8f;
    P.puff = true;
    Jolt(-9, -20);
    if (surf == "ground") VX = -d * 330 * s;
    else Hop(9);
    while (Bx.boom != null && Bx.boom.t < 2.4f) yield return null;
    while (surf == "air") yield return null;
    if (!OnSurf) yield break;
    P.puff = false;
    P.lean = 0;
    P.a0 = P.a1 = 0;
    P.hip = 2.4f;
    P.splay = 0.6f;
    while (Bx.boom != null && Bx.boom.t < 4.6f) yield return null;
    P.eyes = "big";
    P.ly = surf == "win" ? 0.8f : -1;
    P.lx = d * 0.6f;
    P.hip = 3;
    P.splay = 0;
    dir = d;
    P.turn = 24;
    while (Bx.boom != null && Bx.boom.t < 17.2f) {
      P.lid = (Now + id * 0.7) % 2.9 < 0.13 ? 1 : 0;
      yield return null;
    }
    P.lid = 0;
    P.Soft();
    P.turn = 14;
    yield return ShakeOff(0.5f);
    P.Soft();
  }
  // he is about to begin, and waves the other one over: up on his window, or busy with something. Now and then he looks at it. (PressStep ends this)
  public IEnumerator CallOver(ToyItem it, Buddy o) {
    P.eyes = null;
    P.lid = 0;
    double t0 = Now;
    while (Now - t0 < 32) {
      dir = o.X > X ? 1 : -1;
      P.turn = 36;
      P.lx = dir * 0.8f;
      P.ly = o.Centre.y < Centre.y - 20 * s ? -0.9f : 0;
      yield return 0.35f;
      double t1 = Now;
      while (Now - t1 < 1.1) {
        P.a1 = 1.8f + 0.5f * Sin2(Now * 13);
        yield return null;
      }
      P.a1 = 0;
      yield return 0.7f;
      dir = it.b.x > X ? 1 : -1;
      P.lx = dir * 0.7f;
      P.ly = 0.4f;
      yield return 1.2f;
    }
  }
  // it stands on top of something: he looks up at it, lifts it down and puts it on the floor, where a chair belongs
  public IEnumerator NukeDown(ToyItem it) {
    toyNow = null;
    yield return StandUp();
    if (surf != "ground") yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 36;
    P.lx = dir * 0.8f;
    P.ly = -0.4f;
    yield return 0.7f;
    if (!it.Free) yield break;
    yield return Beside(it, 1, null);
    if (!it.Free || !Near(it, 7)) {
      P.lx = P.ly = 0;
      yield break;
    }
    P.ly = -0.6f;
    P.lean = -4;
    SayV("nuke.down");
    yield return 1.7f;
    P.lean = 0;
    P.lx = P.ly = 0;
    yield return PickUp(it, "arms");
    if (!Has(it)) yield break;
    yield return 0.35f;
    yield return SetDown(it, 2);
    if (Has(it)) yield break;
    P.lean = 6;
    P.a1 = 0.8f;
    for (int i = 0; i < 2; i++) {
      P.f1 = 3;
      yield return 0.12f;
      P.f1 = 1;
      yield return 0.18f;
    }
    P.lean = 0;
    DryArms();
    yield return 0.5f;
  }
  // his ear on it
  public IEnumerator Listen1(ToyItem it) {
    yield return Beside(it, 0.4f, null);
    if (!it.Free) yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 44;
    P.lean = 12;
    P.eyes = "closed";
    P.a1 = 0.6f;
    P.f1 = 3;
    yield return 1.3f;
    P.eyes = "happy";
  }
  // the other one listens from the other side, so that both of them can be seen, now and afterwards
  public IEnumerator Across(ToyItem it, int sd) {
    float x = it.b.x + sd * (it.Half + 11 * u);
    if (x < mon.Min || x > mon.Max) x = it.b.x - sd * (it.Half + 36 * u);
    yield return Go(Room(x), Math.Abs(x - X) > 90 * u ? "trot" : "walk");
    if (surf != "ground") yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 40;
    P.lean = 5;
  }
  // the other one, while it happens: he comes nearer and watches
  public IEnumerator Bystander(ToyItem it, Buddy a) {
    yield return 0.5f;
    if (surf != "ground") yield break;
    int sd = X < it.b.x ? -1 : 1;
    yield return Go(Room(it.b.x + sd * (it.Half + 26 * u)), "walk");
    if (surf != "ground") yield break;
    dir = it.b.x > X ? 1 : -1;
    P.turn = 34;
    double t0 = Now;
    while (!it.armed && !K.fatalDone && Now - t0 < 40) {
      P.lx = dir * 0.7f;
      P.ly = -0.3f;
      yield return null;
    }
    P.eyes = "big";
    yield return 0.6f;
    P.eyes = null;
    P.lx = P.ly = 0;
  }

  // ================= the twelve ways =================
  // up on it, beside the button: off = units from it, to the right
  IEnumerator UpNear(ToyItem it, float off) {
    if (Has(it)) yield return SetDown(it, 1);
    yield return Beside(it, 1, null);
    if (!it.Free || !Near(it, 10)) yield break;
    yield return ClimbOn(it, -4.6f * it.face + off);
  }
  void Click(ToyItem it) {
    Bx.Press1(it);
    q.v -= 3;
  }
  public IEnumerator Fatal(ToyItem it, string how, Buddy o) {
    float side = 8.5f * it.face;
    switch (how) {
      case "sit":
        yield return UpNear(it, side);
        if (!On(it)) yield break;
        P.dangle = 1;
        P.turn = 12;
        SayV("nuke.f.sit");
        yield return 2.4f;
        if (!On(it)) yield break;
        P.dangle = 0;
        yield return Shuffle(it, -side);
        if (!On(it)) yield break;
        P.sit = 1;
        q.v -= 6;
        Click(it);
        P.eyes = "big";
        yield return 0.9f;
        SayV("nuke.click");
        yield return 2;
        P.sit = 0;
        break;
      case "nap":
        yield return UpNear(it, side);
        if (!On(it)) yield break;
        P.eyes = "sleepy";
        SayV("nuke.f.nap", 2);
        yield return 2.2f;
        yield return Shuffle(it, -side);
        if (!On(it)) yield break;
        P.loaf = 1;
        P.eyes = "sleep";
        yield return 0.5f;
        Click(it);
        yield return 1.1f;
        P.eyes = "sleepy";
        SayV("nuke.click", 2);
        yield return 2;
        P.loaf = 0;
        break;
      case "drum":
        yield return UpNear(it, side);
        if (!On(it)) yield break;
        dir = -it.face;
        P.turn = 44;
        SayV("nuke.f.drum", 1);
        {
          double t0 = Now, hit = 0;
          while (On(it) && Now - t0 < 5) {
            float e = (float)(Now - t0), rate = 8 + 2.4f * e;
            P.lean = 9;
            P.a0 = 0.9f + 0.8f * Sin2(e * rate);
            P.a1 = 0.9f - 0.8f * Sin2(e * rate);
            P.f0 = P.f1 = 3;
            P.eyes = e > 3 ? "closed" : "happy";
            if (Now > hit) {
              hit = Now + 6.28 / rate;
              K.FxAt(mon, "note", X + dir * 12 * u, FeetY() - 5 * u, 1, -11, dir * 48, Ink.H("#FFD25A"));
            }
            yield return null;
          }
        }
        if (!On(it)) yield break;
        P.a0 = P.a1 = 2.4f;
        P.eyes = "star";
        yield return 0.35f;
        P.a0 = P.a1 = 0.1f;
        P.lean = 16;
        yield return 0.09f;
        Click(it);
        yield return 0.9f;
        P.lean = 0;
        DryArms();
        SayV("nuke.click");
        yield return 1.9f;
        break;
      case "jump":
        yield return UpNear(it, side);
        if (!On(it)) yield break;
        SayV("nuke.f.jump", 1);
        yield return 1.5f;
        for (int i = 0; i < 4 && On(it); i++) {
          P.hip = 1.5f;
          P.q = -0.13f;
          yield return 0.12f;
          P.hip = 3;
          P.q = 0.08f;
          P.a0 = P.a1 = 2.2f;
          P.over = "#loose";
          double t1 = Now;
          float r0 = it.rx, r1 = i == 3 ? -4.6f * it.face : r0;
          while (On(it) && Now - t1 < 0.5) {
            float k = (float)((Now - t1) / 0.5);
            it.oy = (11 + 3 * i) * 4 * k * (1 - k);
            it.rx = Lerp(r0, r1, k);
            P.eyes = "happy";
            yield return null;
          }
          it.oy = 0;
          P.over = null;
          q.v -= 7;
          hip.v -= 30;
          Bx.NukeBump(it, 150);
        }
        if (!On(it)) yield break;
        Click(it);
        DryArms();
        P.eyes = "big";
        yield return 1.0f;
        SayV("nuke.click");
        yield return 1.9f;
        break;
      case "polish":
        yield return UpNear(it, side);
        if (!On(it)) yield break;
        dir = -it.face;
        P.turn = 44;
        SayV("nuke.f.polish");
        yield return 1.6f;
        yield return Rub(it, 5.2f);
        if (!On(it)) yield break;
        P.eyes = "strain";
        P.lean = 17;
        P.a1 = 0.1f;
        P.f1 = 3;
        yield return 0.25f;
        Click(it);
        yield return 0.8f;
        P.lean = 0;
        DryArms();
        P.eyes = "big";
        SayV("nuke.click");
        yield return 1.9f;
        break;
      case "bell":
        yield return UpNear(it, side);
        if (!On(it)) yield break;
        dir = -it.face;
        P.turn = 40;
        P.eyes = "happy";
        SayV("nuke.f.bell");
        yield return 2.4f;
        P.a1 = 1.8f;
        P.f1 = 3;
        yield return 0.3f;
        P.a1 = 0.1f;
        P.lean = 12;
        yield return 0.12f;
        Click(it);
        yield return 0.4f;
        DryArms();
        P.lean = 0;
        P.lx = dir;
        yield return 0.7f;
        SayV("nuke.nobody");
        yield return 2.2f;
        P.lx = 0;
        break;
      case "sneeze":
        yield return UpNear(it, side);
        if (!On(it)) yield break;
        P.turn = 16;
        SayV("nuke.f.sneeze");
        yield return 2.0f;
        P.eyes = "closed";
        P.mouth = "o";
        P.lean = -8;
        q.v += 2;
        yield return 0.6f;
        P.lean = -13;
        yield return 0.5f;
        if (!On(it)) yield break;
        dir = -it.face;
        P.turn = 40;
        P.lean = 26;
        P.eyes = "strain";
        q.v -= 7;
        {
          V m = OnBody(8, -4);
          for (int i = 0; i < 8; i++) {
            PFx f = K.Fx("puff", m.x, m.y);
            f.vx = dir * Rnd(80, 260) * s;
            f.vy = Rnd(-40, 40) * s;
            f.drag = 3;
            f.life = 0.5f;
            f.size = Rnd(0.2, 0.5);
          }
        }
        yield return 0.1f;
        yield return Shuffle(it, -side);
        if (!On(it)) yield break;
        P.loaf = 1;
        Click(it);
        yield return 0.9f;
        P.lean = 0;
        P.loaf = 0;
        P.mouth = null;
        P.eyes = "big";
        SayV("nuke.click");
        yield return 1.9f;
        break;
      case "five":
        yield return UpNear(it, side);
        if (!On(it)) yield break;
        SayV("nuke.f.five", 1);
        if (o != null) dir = o.X > X ? 1 : -1;
        P.turn = 30;
        yield return 1.6f;
        P.a1 = 2.4f;
        P.eyes = "star";
        yield return 0.8f;
        if (o != null && o.surf == "ground") o.Hop(26);
        yield return 0.25f;
        P.a1 = 1.2f;
        K.Spark(X + dir * 9 * u, Head.y, 6);
        yield return 0.2f;
        if (!On(it)) yield break;
        P.eyes = "big";
        P.a0 = P.a1 = 1.8f;
        flail = 1;
        P.lean = -18;
        yield return Shuffle(it, -side);
        if (!On(it)) yield break;
        P.lean = 0;
        P.sit = 1;
        DryArms();
        Click(it);
        yield return 1.0f;
        SayV("nuke.click");
        yield return 1.9f;
        P.sit = 0;
        break;
      // something stands on it already
      case "cut":
      case "pat":
        yield return FatalOn(it, how);
        break;
      default:
        yield return FatalWith(it, how);
        break;
    }
  }
  // the owner has put something on it himself: the cake is cut, whatever else stands there gets a pat. Both go straight down onto the button
  IEnumerator FatalOn(ToyItem it, string how) {
    ToyItem g = how == "cut" ? Bx.LoadOf(it, "cake") : Bx.Load(it);
    if (g == null) {
      yield return Fatal(it, "sit", null);
      yield break;
    }
    if (Has(it)) yield return SetDown(it, 1);
    yield return Beside(it, 1, null);
    if (!it.Free || !Near(it, 10) || !g.Free) yield break;
    float at = (g.b.x - it.b.x) / it.b.k;
    yield return ClimbOn(it, at > 0 ? Math.Max(-10, at - 11) : Math.Min(10, at + 11));
    if (!On(it) || !g.Free || g.b.onBody != it.b) yield break;
    dir = g.b.x > X ? 1 : -1;
    P.turn = 44;
    if (how == "cut") {
      yield return Uncandle(g);
      if (!On(it) || !g.Free) yield break;
    }
    P.eyes = who == 1 ? "star" : "happy";
    EyesOn(g);
    SayV("nuke.f." + how);
    yield return 2.3f;
    int n = how == "cut" ? 1 : 2;
    for (int i = 0; i < n; i++) {
      if (!On(it) || !g.Free) yield break;
      P.eyes = null;
      P.a1 = 2.4f;
      P.f1 = 3;
      P.lean = -5;
      yield return i == n - 1 ? 0.55f : 0.3f;
      if (!On(it) || !g.Free) yield break;
      P.a1 = 0.1f;
      P.lean = i == n - 1 ? 19 : 9;
      q.v -= 2;
      if (g.n == "duck") Bx.Squeak(g, 400);
      if (i < n - 1) yield return 0.3f;
    }
    yield return 0.08f;
    if (!On(it) || !g.Free) yield break;
    if (how == "cut") {
      g.q.n = Math.Min(8, g.q.n + 3);
      g.q.on = false;
      K.FxAt(mon, "crumb", g.b.x, g.b.High, 6, -60, Ink.H("#FFF4E4"));
    }
    Click(it);
    yield return 0.9f;
    P.lean = 0;
    DryArms();
    P.eyes = "big";
    yield return 0.3f;
    SayV("nuke.click");
    yield return 1.9f;
    P.lx = P.ly = 0;
  }
  // with something else that lies about
  IEnumerator FatalWith(ToyItem it, string n) {
    ToyItem g = Lies(n);
    if (g == null) {
      yield return Fatal(it, "sit", null);
      yield break;
    }
    yield return Fetch(g, "arms");
    if (!Has(g)) yield break;
    SayV("nuke.f." + n);
    yield return 1.6f;
    yield return Beside(it, 1, null);
    if (!it.Free || !Near(it, 10) || !Has(g)) {
      yield return PutAway(g);
      yield break;
    }
    yield return ClimbOn(it, -4.6f * it.face + 10 * it.face);
    if (!On(it) || !Has(g)) yield break;
    dir = -it.face;
    P.turn = 44;
    PointF p = Bx.Btn(it);
    if (n == "ball") {
      Hold(g, "up");
      yield return 0.4f;
      if (!On(it) || !Has(g)) yield break;
      Bx.ToScene(g);
      double t0 = Now;
      for (int i = 0; i < 3; i++) {
        t0 = Now;
        float y0 = Head.y - g.Half - HatTall * u;
        while (Now - t0 < 0.55 && Has(g)) {
          float k = (float)((Now - t0) / 0.55);
          g.b.x = X;
          g.b.y = y0 - 26 * u * 4 * k * (1 - k);
          g.b.a += 0.05f;
          g.b.Turned();
          P.ly = -1;
          yield return null;
        }
        q.v -= 4;
      }
      if (!Has(g)) yield break;
      float x0 = g.b.x, yy = g.b.y;
      t0 = Now;
      while (Now - t0 < 0.5 && Has(g)) {
        float k = (float)((Now - t0) / 0.5);
        g.b.x = Lerp(x0, p.X, k);
        g.b.y = Lerp(yy, p.Y - g.Half, k) - 14 * u * 4 * k * (1 - k);
        g.b.Turned();
        P.lx = dir;
        P.ly = 0;
        yield return null;
      }
      if (!Has(g)) yield break;
      Click(it);
      Bx.Loose(g, dir * 160 * s, -330 * s);
      g.b.w = dir * 6;
      DryArms();
      P.eyes = "big";
    } else {
      yield return Move3(g, p.X, p.Y - g.d.cy * g.b.k + 1, 0, 0.5f);
      if (!Has(g)) yield break;
      if (n == "duck") Bx.Squeak(g, 400);
      Click(it);
      if (Has(g)) Bx.Loose(g, 0, 0);
      g.b.vx = g.b.vy = 0;
      DryArms();
      P.eyes = "happy";
    }
    P.ly = 0;
    yield return 0.9f;
    SayV("nuke.click");
    yield return 1.9f;
  }
  // sideways on top of it, "off" units from where he is
  IEnumerator Shuffle(ToyItem it, float off) {
    float r0 = it.rx, r1 = it.rx + off;
    double t0 = Now;
    while (On(it) && Now - t0 < 0.5) {
      float k = Ease((float)((Now - t0) / 0.5));
      it.rx = Lerp(r0, r1, k);
      P.bx = 0.5f * Sin2(k * 9);
      yield return null;
    }
    P.bx = 0;
    if (On(it)) it.rx = r1;
  }
  IEnumerator Rub(ToyItem it, float sec) {
    double t0 = Now;
    while (On(it) && Now - t0 < sec) {
      float e = (float)(Now - t0);
      P.lean = 12 + 2 * Sin2(e * 9);
      P.f1 = 2.4f + 0.7f * Sin2(e * 18);
      P.a1 = 0.35f;
      P.ly = 0.6f;
      P.eyes = "strain";
      it.q.d = Math.Min(1, it.q.d + K.dtNow / 4);
      yield return null;
    }
    P.lean = 0;
    P.ly = 0;
    DryArms();
    P.eyes = null;
  }
}
