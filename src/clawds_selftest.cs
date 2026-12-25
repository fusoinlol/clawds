// Clawds: the test it can do by itself, in half a minute (or as long as asked): Clawds.exe selftest [minutes].
// It plays through made-up desktops in quick motion: one screen, one at 150 %, two at different scalings, windows that come and go,
// typing, a mouse, toys that are thrown, music, a film, a game. Nothing is shown, nothing real is looked at or changed.
// Old C# (about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Text;

static class SelfTest {
  static CultureInfo Inv { get { return CultureInfo.InvariantCulture; } }
  static readonly StringBuilder all = new StringBuilder();
  static int fails;
  static void Say(string s) {
    all.Append(s).Append("\r\n");
    try {
      Console.WriteLine(s);
    } catch {
    }
  }
  static void Check(bool ok, string s) {
    Say((ok ? "  ok    " : "  FAIL  ") + s);
    if (!ok) fails++;
  }
  static string F(string f, params object[] a) { return string.Format(Inv, f, a); }

  // <size>: how many millimetres a pixel is (a Clawd is as big in the hand on every screen)
  class Lay {
    public string name;
    public Rectangle[] scr, work;
    public float[] mm;
    public bool bare;
  }
  static Lay L(string name, bool bare, params float[] v) {
    Lay l = new Lay();
    l.name = name;
    l.bare = bare;
    int n = v.Length / 6;
    l.scr = new Rectangle[n];
    l.work = new Rectangle[n];
    l.mm = new float[n];
    for (int i = 0; i < n; i++) {
      l.scr[i] = new Rectangle((int)v[i * 6], (int)v[i * 6 + 1], (int)v[i * 6 + 2], (int)v[i * 6 + 3]);
      l.work[i] = l.scr[i];
      l.work[i].Height -= (int)v[i * 6 + 4];
      l.mm[i] = v[i * 6 + 5];
    }
    return l;
  }
  // x, y, width, height, how high the taskbar is, millimetres in a pixel
  static readonly Lay[] LAYS = {
    L("one screen, 100 %", false, 0, 0, 1920, 1080, 40, 0.277f),
    L("one screen, 150 %", false, 0, 0, 2560, 1440, 60, 0.18f),
    L("two screens, 100 % and 150 %", false, 0, 0, 1920, 1080, 40, 0.277f, 1920, -180, 2560, 1440, 60, 0.18f),
    L("a small laptop, no window open, no browser, no Claude app", true, 0, 0, 1366, 768, 40, 0.226f),
    L("two screens, the second at the left and 4K", false, 0, 0, 1920, 1080, 40, 0.277f, -3840, 0, 3840, 2160, 80, 0.16f) };
  static readonly string[] HOWS = { "jump", "rope", "balloon", "umbrella", "ladder", "spring", "heli", "hotair",
      "hero", "jetpack", "glide", "carpet", "bubble", "pigeon", "hopper" };

  // one visit: they come up, live there for <minutes>, and go home. Returns what went wrong, "" = nothing
  class Visit {
    readonly Random r;
    readonly Lay l;
    readonly PetHost.Scenario sc;
    public readonly PetBrain b;
    readonly FakeWorld W;
    double ping = -9, t = -0.5, music = -1;
    int ci;
    readonly Bitmap paper;
    public int frames, acts, toys, landed, pictures, homes;
    string lastA = "";
    public string bad = "";
    readonly List<double[]> mus = new List<double[]>();
    bool gone;
    readonly double[] outside = new double[2];
    readonly HashSet<string> did = new HashSet<string>();
    float R(double a, double z) { return (float)(a + r.NextDouble() * (z - a)); }
    // open = everything that is off at first is switched on
    public Visit(Lay lay, int seed, double minutes, Bitmap paper, bool open) {
      l = lay;
      r = new Random(seed);
      this.paper = paper;
      int who = 1 + seed % 2;
      string how = HOWS[seed % HOWS.Length];
      StringBuilder s = new StringBuilder("life " + (seed % 3 == 0 ? "none" : seed % 3 == 1 ? "new" : "rich") +
          "\nseed " + seed + "\nappear 0\nend 999999\nx0 " +
          R(l.scr[0].Width * 0.25, l.scr[0].Width * 0.75).ToString("0", Inv) + "\ntrip " + who + " combo " + how +
          "\n");
      double end = minutes * 60;
      if (!l.bare) {
        for (int i = 0; i < 2 + seed % 3; i++) {
          double a = R(-20, end * 0.6);
          s.Append(F("window w{0} {1:0.0} {2:0.0} {3:0} {4:0} {5:0} {6:0}\n", i, a, a + R(60, end + 60),
              l.work[0].Left + R(0, l.work[0].Width * 0.4), l.work[0].Top + R(90, l.work[0].Height * 0.5),
              R(420, l.work[0].Width * 0.55), R(260, l.work[0].Height * 0.45)));
        }
        if (seed % 2 == 0)
          s.Append(F("claude app 20 {0:0} {1:0} {2:0} {3:0} {4:0}\n", end, l.work[0].Left + 60, l.work[0].Top + 80,
              l.work[0].Width * 0.6, l.work[0].Height * 0.75));
        if (seed % 3 == 1) {
          float w = l.work[0].Width * 0.5f, h = w * 9 / 16, x = l.work[0].Left + 120, y = l.work[0].Top + 140;
          s.Append(F("film 60 {0:0} {1:0} {2:0} {3:0} {4:0} 1 \"A small house in the woods\"\nwindow firefox 58 {0:0} {5:0} {6:0} {7:0} {8:0} browser\n",
              Math.Min(end, 400), x, y, w, h, x - 30, y - 100, w + 200, h + 220));
        }
      }
      for (double a = 20; a < end; a += R(40, 160))
        s.Append(F("type {0:0.0} {1:0.0} {2:0}\n", a, a + R(3, 20), R(3, 9)));
      if (seed % 4 == 3) s.Append(F("fullscreen {0:0} {1:0}\n", end * 0.6, end * 0.6 + 20));
      sc = PetHost.Parse(s.ToString());
      if (open)
        foreach (string k in new string[] { "readTyping", "movies", "chatBar", "callCheck", "flashPicture",
            "grabCursor" })
          sc.cfg.Set(k, true);
      W = sc.W;
      W.scr = l.scr[0];
      W.work = l.work[0];
      W.mm = l.mm[0];
      if (l.scr.Length > 1) {
        W.scr2 = l.scr[1];
        W.work2 = l.work[1];
        W.mm2 = l.mm[1];
      }
      W.cur = new PointF(l.scr[0].Left + l.scr[0].Width * 0.6f, l.scr[0].Top + 300);
      W.date0 = new DateTime(2026, 5, 4, 10 + seed % 12, 5, 0).AddDays(seed * 17 % 365);
      b = PetHost.MakeBrain(sc);
    }
    void Bad(string s) { if (bad.Length < 700) bad += "\r\n          " + F("{0:0.0} s: ", t) + s; }
    void Frame() {
      double dt = b.Fast ? 1 / 60.0 : 1 / 30.0;
      t += dt;
      W.Advance(t);
      if (music > 0 && t > music) {
        mus.Clear();
        music = -1;
      }
      PetHost.Feed(sc, b, t, ref ci, ref ping, mus);
      b.Step(W.Now, (float)dt);
      frames++;
      while (b.Out.Count > 0) {
        string o = b.Out.Dequeue();
        if (o.StartsWith("landed")) landed++;
        else if (o.StartsWith("down ")) homes++;
        else if (o.StartsWith("gone")) gone = true;
        else if (o.StartsWith("invite"))
          b.Command("visitor " + ((long)((W.Now + 1.5) * 1000)).ToString(Inv) + " none rope 60 0 -1 0 0 0");
      }
      foreach (Buddy z in new Buddy[] { b.A, b.B }) {
        if (float.IsNaN(z.X + z.Y)) {
          Bad("Clawd " + z.who + " is nowhere");
          gone = true;
          return;
        }
        if (!z.Out || !z.OnSurf || Inside(z.X, z.Y)) outside[z.who - 1] = t;
        else if (t - outside[z.who - 1] > 20) {
          outside[z.who - 1] = 1e9;
          Bad(F("Clawd {0} is outside the screens for twenty seconds, at {1:0} {2:0}, {3}, {4}", z.who, z.X, z.Y,
              z.surf, z.act == null ? "-" : z.act.name));
        }
        string n = z.act == null ? "" : z.act.name;
        if (n != lastA && n != "") {
          did.Add(n);
          lastA = n;
        }
      }
      acts = did.Count;
      if (b.Trace.Count > 4000) {
        for (int i = 0; i < b.Trace.Count; i++) if (b.Trace[i].Contains("Exception")) Bad(b.Trace[i]);
        b.Trace.Clear();
      }
      if (frames % 11 == 0)
        foreach (Buddy z in new Buddy[] { b.A, b.B })
          if (z.surf != "none" && z.surf != "inside") {
            int la, ll;
            z.Adrift(out la, out ll);
            if (la + ll > 0)
              Bad((la > 0 ? "an arm" : "a leg") + " of Clawd " + z.who + " hangs in the air (" + z.surf + ")");
          }
      if (frames % 97 == 0)
        using (Graphics g = Graphics.FromImage(paper)) {
          foreach (Layer y in b.Layers) {
            if (y.r.Width <= 0 || y.r.Height <= 0 || y.r.Width > 9000 || y.r.Height > 5000) {
              Bad("a picture of " + y.r.Width + " x " + y.r.Height + ": " + y.id);
              continue;
            }
            g.ResetTransform();
            g.Clear(Color.Transparent);
            g.TranslateTransform(-y.r.X, -y.r.Y);
            y.draw(g);
            pictures++;
          }
        }
    }
    bool Inside(float x, float y) {
      foreach (Rectangle q in l.scr)
        if (x > q.Left - 3 && x < q.Right + 3 && y > q.Top - 60 && y < q.Bottom + 60) return true;
      return false;
    }
    void Sec(double s) {
      double e = t + s;
      while (t < e && !gone) Frame();
    }
    void Move(float x, float y, double s) {
      PointF p = W.cur;
      double a = t;
      while (t < a + s && !gone) {
        float k = (float)Math.Min(1, (t - a) / s);
        W.cur = new PointF(p.X + (x - p.X) * k, p.Y + (y - p.Y) * k);
        Frame();
      }
      W.cur = new PointF(x, y);
      Frame();
    }
    void Throw() {
      W.hand = true;
      Frame();
      W.handDown = true;
      Sec(0.25);
      Rectangle q = l.scr[r.Next(l.scr.Length)];
      Move(q.Left + R(80, q.Width - 80), q.Top + R(120, q.Height * 0.7), R(0.15, 0.7));
      W.handDown = false;
      Frame();
      W.hand = false;
    }
    void Toy() {
      if (!b.Box.bar.open) {
        b.Command("toys open");
        Sec(1.2);
      }
      if (!b.Box.bar.open || b.Box.bar.slots.Count == 0) return;
      BarSlot s = b.Box.bar.slots[r.Next(b.Box.bar.slots.Count)];
      Move(s.cell.X + s.cell.Width / 2, b.Box.bar.Top + b.Box.bar.h * 0.6f, 0.3);
      Throw();
      toys = Math.Max(toys, b.Box.items.Count);
      if (r.Next(3) == 0) {
        b.Command("toys close");
        Sec(1);
      }
    }
    public void Live(double minutes) {
      double end = minutes * 60;
      Sec(8);
      if (landed == 0) Bad("nobody came up");
      b.Command("visitor " + ((long)((W.Now + 1.5) * 1000)).ToString(Inv) + " none " + HOWS[r.Next(HOWS.Length)] +
          " 90 0 -1 0 0 0");
      Sec(9);
      if (!b.B.Out) Bad("the other one did not come");
      while (t < end && !gone)
        switch (r.Next(9)) {
          case 0:
          case 1:
            Toy();
            Sec(R(3, 12));
            break;
          case 2:
            {
              Buddy z = r.Next(2) == 0 ? b.A : b.B;
              if (!z.Out) break;
              Move(z.Centre.x, z.Centre.y, 0.3);
              Throw();
              Sec(R(3, 10));
              break;
            }
          case 3:
            {
              if (b.Box.items.Count == 0) break;
              ToyItem i = b.Box.items[r.Next(b.Box.items.Count)];
              Move(i.b.x, i.b.y, 0.3);
              Throw();
              Sec(R(2, 8));
              break;
            }
          case 4:
            {
              Rectangle q = l.scr[r.Next(l.scr.Length)];
              Move(q.Left + R(20, q.Width - 20), q.Top + R(20, q.Height - 20), R(0.2, 2));
              Sec(R(1, 10));
              break;
            }
          case 5:
            mus.Clear();
            mus.Add(new double[] { t, t + 40, R(80, 150) });
            music = t + 40;
            Sec(R(4, 30));
            break;
          case 6:
            if (r.Next(3) == 0 && b.A.Out && b.B.Out) {
              b.Command("bye " + (1 + r.Next(2)));
              {
                double z = t;
                Sec(5);
                while (!gone && b.A.Out && b.B.Out && t < z + 30) Sec(1);
              }
              if (gone) break;
              if (b.A.Out && b.B.Out) Bad("one was called home, and both are there after half a minute");
              b.Command("visitor " + ((long)((W.Now + 1.5) * 1000)).ToString(Inv) + " none jump -80 20 1 0 1 0");
              Sec(9);
            } else Sec(R(5, 20));
            break;
          default:
            Sec(R(5, 40));
            break;
        }
      if (gone) {
        if (bad == "" && t < end * 0.9 && t < 600) Bad("they went home much too early");
        return;
      }
      b.Command("bye");
      double a = t;
      while (!gone && t < a + 45) Frame();
      if (!gone) Bad("called home, and not gone after 45 seconds");
    }
  }

  static string Names() {
    string bad = "";
    string[,] c = { { "hi #me!", "Sam", "hi Sam!" }, { "#ME!!", "Sam", "SAM!!" }, { "hi #me!", "", "hi!" },
        { "#me? is that you?", "", "hello? is that you?" }, { "good night, #me", "", "good night" },
        { "I like #me's desk", "", "I like our human's desk" }, { "I like #me's desk", "Mo", "I like Mo's desk" },
        { "no name here", "Mo", "no name here" } };
    for (int i = 0; i < c.GetLength(0); i++) {
      string s = Owner.In(c[i, 0], c[i, 1]);
      if (s != c[i, 2]) bad += "\r\n          " + s + ", should be " + c[i, 2];
    }
    if (Owner.Clean("  <b>\"Sam\\\n  Lee}  ").IndexOfAny("<>\"\\}\n".ToCharArray()) >= 0)
      bad += "\r\n          a name that would break the settings";
    return bad;
  }

  public static int Run(string[] a) {
    double minutes = 0;
    if (a.Length > 1) double.TryParse(a[1], NumberStyles.Float, Inv, out minutes);
    int first = 1;
    if (a.Length > 2) int.TryParse(a[2], out first);
    Stopwatch sw = Stopwatch.StartNew();
    Programs.StepBack();
    Say("Clawds self-test, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm", Inv));
    try {
      string f = Place.Of("test.tmp");
      Files.MakeHome();
      Files.Write(f, "x");
      Files.Delete(f);
      Check(true, "their folder can be written: " + Place.Data);
    } catch (Exception e) {
      Check(false, "their folder can not be written: " + Place.Data + " (" + e.Message + ")");
    }
    string n = Names();
    Check(n == "", "the owner's name in what they say" + n);
    try {
      n = BeatTracker.Check();
    } catch (Exception e) {
      n = e.ToString();
    }
    Check(n == "", "the beat of made-up drums is found" + (n == "" ? "" : ": " + n));
    int poses = 0;
    try {
      n = LimbTest.Run(out poses);
    } catch (Exception e) {
      n = ": " + e;
    }
    Check(n == "", "arms and legs always meet the body, in " + poses + " poses" + n);
    n = "";
    for (int i = 0; i < GreenTest.WHERE.Length; i++) {
      string w;
      try {
        w = GreenTest.Run(i);
      } catch (Exception e) {
        w = e.ToString();
      }
      if (w != "") n += "\r\n          the other one " + GreenTest.WHERE[i] + ": " + w;
    }
    Check(n == "", "the big green toy: both of them are black afterwards, wherever the other one is" + n);
    using (Bitmap paper = new Bitmap(2600, 1500, PixelFormat.Format32bppPArgb))
      for (int k = 0, round = 0; ; k++) {
        if (k == LAYS.Length) {
          k = 0;
          round++;
        }
        if (round > 0 && sw.Elapsed.TotalMinutes >= minutes) break;
        Lay l = LAYS[k];
        int seed = first + round * 7 + k * 3;
        double len = minutes > 2 ? 12 : 3;
        Visit v = null;
        string bad;
        bool open = (k + round) % 2 == 1;
        try {
          v = new Visit(l, seed, len, paper, open);
          v.Live(len);
          bad = v.bad;
        } catch (Exception e) {
          bad = "\r\n          " + e;
        }
        Check(bad == "", F("{0}, {4} (no. {1}){2}{3}", l.name, seed, v == null ? ""
            : F(": {0} minutes, {1} different things done, up to {2} toys out, {3} pictures drawn", len, v.acts,
            v.toys, v.pictures), bad, open ? "every switch on" : "as it comes"));
        GC.Collect();
      }
    Say(fails == 0 ? "ALL PASS (" + sw.Elapsed.TotalSeconds.ToString("0", Inv) + " seconds)" : fails + " FAILED");
    try {
      Files.Write(Place.Of("selftest.txt"), all.ToString());
    } catch {
    }
    return fails == 0 ? 0 : 1;
  }
}
