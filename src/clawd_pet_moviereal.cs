// Clawd the desktop pet: movie night, where the film comes from: a made-up film for the tests and scenes.
//   The real one is in system/Browser.cs (ScreenFilm). Here:
//   FakeFilm    film, filmmove, filmpause, filmfull, filmlost, filmloud, filmtitle in a scene or a test
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;

// ================= a made-up film for the tests =================
class FakeFilm {
  public double t0, t1;
  public string title;
  public float x, y, w, h, zoom;
  public bool light;
  public List<double[]> moves = new List<double[]>(), pauses = new List<double[]>(), louds = new List<double[]>(),
      screens = new List<double[]>(), lost = new List<double[]>();
  public List<KeyValuePair<double, string>> titles = new List<KeyValuePair<double, string>>();
}
partial class FakeWorld : IFilmWorld {
  // fullOn: the screen that is full, empty = the main one
  public List<FakeFilm> films = new List<FakeFilm>();
  public int filmMs;
  public Rectangle fullOn;

  public FakeFilm FilmAt() {
    foreach (FakeFilm f in films) if (t >= f.t0 && t < f.t1) return f;
    return null;
  }
  public RectangleF FilmRect(FakeFilm f) {
    if (In(f.screens, t)) return fullOn.IsEmpty ? scr : fullOn;
    RectangleF r = new RectangleF(f.x, f.y, f.w, f.h);
    foreach (double[] m in f.moves)
      if (t >= m[0]) {
        float k = m[1] <= m[0] ? 1 : (float)Math.Min(1, (t - m[0]) / (m[1] - m[0]));
        r = new RectangleF(r.X + ((float)m[2] - r.X) * k, r.Y + ((float)m[3] - r.Y) * k, r.Width +
            ((float)m[4] - r.Width) * k, r.Height + ((float)m[5] - r.Height) * k);
      }
    return r;
  }
  public bool FilmFull {
    get {
      FakeFilm f = FilmAt();
      return f != null && In(f.screens, t);
    }
  }
  public bool FilmPlays {
    get {
      FakeFilm f = FilmAt();
      return f != null && !In(f.pauses, t);
    }
  }
  public FilmNow Film(int ms, List<Rectangle> own) {
    filmMs = ms;
    FakeFilm f = FilmAt();
    if (ms <= 0 || f == null || In(f.lost, t)) return null;
    FilmNow n = new FilmNow();
    n.own = (IntPtr)4242;
    foreach (FakeWin b in wins) if (b.id == "firefox") n.own = H(b);
    n.r = FilmRect(f);
    n.screen = FilmFull;
    n.zoom = n.screen ? 0 : f.zoom;
    n.plays = FilmPlays;
    n.title = f.title;
    foreach (KeyValuePair<double, string> k in f.titles) if (t >= k.Key) n.title = k.Value;
    return n;
  }
  public string FilmWhy { get { return "made up"; } }
  public float Loud(bool on) {
    if (!on || !FilmPlays) return 0;
    double[] a = Find(FilmAt().louds, t);
    return a != null ? (float)a[2] : 0.12f;
  }
  static double D(string s) { return double.Parse(s, CultureInfo.InvariantCulture); }
  public bool FilmLine(List<string> a) {
    if (a[0] == "film") {
      FakeFilm f = new FakeFilm();
      f.t0 = D(a[1]);
      f.t1 = D(a[2]);
      f.x = (float)D(a[3]);
      f.y = (float)D(a[4]);
      f.w = (float)D(a[5]);
      f.h = (float)D(a[6]);
      f.zoom = (float)D(a[7]);
      f.title = a[8];
      f.light = a.Contains("light");
      films.Add(f);
      return true;
    }
    if (!a[0].StartsWith("film") || films.Count == 0) return false;
    FakeFilm q = films[films.Count - 1];
    switch (a[0]) {
      case "filmmove":
        q.moves.Add(new double[] { D(a[1]), D(a[2]), D(a[3]), D(a[4]), D(a[5]), D(a[6]) });
        return true;
      case "filmpause":
        q.pauses.Add(new double[] { D(a[1]), D(a[2]) });
        return true;
      case "filmlost":
        q.lost.Add(new double[] { D(a[1]), D(a[2]) });
        return true;
      case "filmfull":
        q.screens.Add(new double[] { D(a[1]), D(a[2]) });
        fulls.Add(new double[] { D(a[1]), D(a[2]) });
        return true;
      case "filmloud":
        q.louds.Add(new double[] { D(a[1]), D(a[2]), D(a[3]) });
        return true;
      case "filmtitle":
        q.titles.Add(new KeyValuePair<double, string>(D(a[1]), a[2]));
        return true;
    }
    return false;
  }
  // the page and the player, drawn like the real one: the picture, the bar, the buttons where they are measured on YouTube
  public void DrawFilm(Graphics g) {
    FakeFilm f = FilmAt();
    if (f == null) return;
    RectangleF r = FilmRect(f);
    bool full = FilmFull, plays = FilmPlays;
    float z = full ? 1.5f * f.zoom : f.zoom;
    bool li = f.light;
    GraphicsState st = g.Save();
    g.SmoothingMode = SmoothingMode.AntiAlias;
    Color page = li ? Color.White : Color.FromArgb(15, 15, 15), ink = li ? Color.FromArgb(15, 15, 15)
        : Color.FromArgb(241, 241, 241), grey = li ? Color.FromArgb(228, 228, 228) : Color.FromArgb(48, 48, 48);
    if (!full) {
      using (SolidBrush b = new SolidBrush(page)) g.FillRectangle(b, scr);
      using (SolidBrush b = new SolidBrush(li ? Color.FromArgb(240, 240, 244) : Color.FromArgb(28, 27, 34)))
        g.FillRectangle(b, scr.Left, scr.Top, scr.Width, 84);
      using (SolidBrush b = new SolidBrush(li ? Color.White : Color.FromArgb(66, 65, 77))) {
        g.FillRectangle(b, scr.Left + 10, scr.Top + 6, 230, 34);
        g.FillRectangle(b, scr.Left + 460, scr.Top + 48, 900, 30);
      }
      using (SolidBrush b = new SolidBrush(ink)) { g.FillRectangle(b, r.Left, r.Bottom + 20 * z, 560 * z, 15 * z); }
      using (SolidBrush b = new SolidBrush(grey)) {
        g.FillEllipse(b, r.Left, r.Bottom + 52 * z, 40 * z, 40 * z);
        g.FillRectangle(b, r.Left + 52 * z, r.Bottom + 56 * z, 150 * z, 12 * z);
        g.FillRectangle(b, r.Left + 52 * z, r.Bottom + 76 * z, 90 * z, 9 * z);
        g.FillRectangle(b, r.Right - 360 * z, r.Bottom + 54 * z, 350 * z, 34 * z);
        g.FillRectangle(b, r.Left, r.Bottom + 108 * z, r.Width, 90 * z);
        for (int i = 0; i < 7; i++) {
          float y = r.Top + i * 104 * z;
          g.FillRectangle(b, r.Right + 24 * z, y, 168 * z, 94 * z);
          g.FillRectangle(b, r.Right + 200 * z, y + 4 * z, 180 * z, 12 * z);
          g.FillRectangle(b, r.Right + 200 * z, y + 26 * z, 120 * z, 9 * z);
        }
      }
    }
    g.SetClip(r);
    float tt = (float)t;
    using (LinearGradientBrush b = new LinearGradientBrush(new PointF(0, r.Top - 1), new PointF(0, r.Bottom + 1),
        Color.FromArgb(24, 28, 66), Color.FromArgb(214, 118, 84)))
      g.FillRectangle(b, r);
    using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 226, 150)))
      g.FillEllipse(b, r.Left + r.Width * 0.62f, r.Top + r.Height * (0.30f + 0.05f * (float)Math.Sin(tt * 0.2)),
          r.Height * 0.2f, r.Height * 0.2f);
    for (int k = 0; k < 3; k++) {
      PointF[] p = new PointF[44];
      for (int i = 0; i < 42; i++) {
        double a = i * 0.32 + tt * (0.04 + 0.06 * k) + k * 2;
        p[i] = new PointF(r.Left + r.Width * i / 41f, r.Top +
            r.Height * (0.58f + 0.12f * k) - r.Height * 0.09f * (float)(Math.Sin(a) + 0.5 * Math.Sin(a * 2.3)));
      }
      p[42] = new PointF(r.Right, r.Bottom);
      p[43] = new PointF(r.Left, r.Bottom);
      using (SolidBrush b = new SolidBrush(k == 0 ? Color.FromArgb(94, 62, 104) : k == 1 ? Color.FromArgb(58, 40, 78)
          : Color.FromArgb(28, 22, 46)))
        g.FillPolygon(b, p);
    }
    bool show = !plays || !full && Math.Abs(t - lastInput) < 3 && r.Contains(cur) || full && t - lastInput < 3;
    if (show) {
      using (LinearGradientBrush b = new LinearGradientBrush(new PointF(0, r.Bottom - 110 * z),
          new PointF(0, r.Bottom + 1), Color.FromArgb(0, 0, 0, 0), Color.FromArgb(150, 0, 0, 0)))
        g.FillRectangle(b, r.Left, r.Bottom - 109 * z, r.Width, 109 * z);
      using (SolidBrush b = new SolidBrush(Color.FromArgb(90, 255, 255, 255)))
        g.FillRectangle(b, r.Left + 12 * z, r.Bottom - 61 * z, r.Width - 24 * z, 4 * z);
      using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 0, 51)))
        g.FillRectangle(b, r.Left + 12 * z, r.Bottom - 61 * z, (r.Width - 24 * z) * 0.37f, 4 * z);
      using (SolidBrush b = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
        foreach (float[] q in new float[][] { new float[] { 12, 52 }, new float[] { 64, 104 },
            new float[] { 108, 224 }, new float[] { 230, 390 } })
          g.FillRectangle(b, r.Left + q[0] * z, r.Bottom - 48 * z, (q[1] - q[0]) * z, 40 * z);
      using (SolidBrush b = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
        g.FillRectangle(b, r.Right - 260 * z, r.Bottom - 48 * z, 248 * z, 40 * z);
      float x = r.Left + 32 * z, y0 = r.Bottom - 28 * z;
      if (plays) {
        g.FillRectangle(Brushes.White, x - 6 * z, y0 - 8 * z, 4 * z, 16 * z);
        g.FillRectangle(Brushes.White, x + 2 * z, y0 - 8 * z, 4 * z, 16 * z);
      } else
        g.FillPolygon(Brushes.White, new PointF[] { new PointF(x - 6 * z, y0 - 9 * z),
            new PointF(x - 6 * z, y0 + 9 * z), new PointF(x + 9 * z, y0) });
      using (Font f1 = new Font("Segoe UI", 13f * z, FontStyle.Bold, GraphicsUnit.Pixel)) {
        g.DrawString("7:21 / 19:58", f1, Brushes.White, r.Left + 118 * z, y0 - 9 * z);
        g.DrawString("A chapter", f1, Brushes.White, r.Left + 242 * z, y0 - 9 * z);
      }
      using (Pen p = new Pen(Color.White, 2 * z))
        for (int i = 0; i < 6; i++) g.DrawRectangle(p, r.Right - (246 - i * 41) * z, y0 - 7 * z, 20 * z, 14 * z);
    }
    g.Restore(st);
  }
}
