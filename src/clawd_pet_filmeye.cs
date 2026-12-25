// Clawd the desktop pet: movie night, the eye. When to look, at which window, and where the player is right now.
//   first of all       the browser itself is asked (FilmAsk): exact, a thousandth of a second each time. The pictures
//   then only say how big the page is drawn
//                      and whether the film runs. Everything below is the way out when the browser says nothing:
//   nobody knows yet   a burst of six pictures (PlayerFinder), and a second one a little later. Only when both say the same it is believed
//   it is known        four thin strips of the page, often while somebody sits there: is the lower edge still where
//   it was? If the page was scrolled, what lies
//                      under the player is somewhere else, and the player with it. If it cannot be found again, a new
//   burst; no answer within a second and a half: gone
//   Lost or not sure   (theatre switch, another page or size, one look without an answer): from that moment no place
//   is given out (Unsure), and only when two looks
//                      agree again, SURE seconds apart, there is one. Better no couch than one in the wrong place. A
//   page that is only scrolled is not unsure
//   In his hand        while one of them is in the owner's hand and nobody knows where the player is (Hurry): asked
//   at once and three times a second, whatever was said before
//   Kept is only where it is, how big, how big the page is drawn, and whether anything moves in it. Every picture is wiped right after the look.
//   A thread of its own, below normal priority, and none at all while nobody wants to know.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading;

// measured from the upper left corner of its window, so it goes with the window between two looks
// raw: all of the player, also what lies under the top bar (only if the browser said it). size: of the window then
class FilmSpot {
  public IntPtr own;
  public Rectangle r, raw;
  public Size size;
  public int bar;
  public double zoom, at;
  public bool screen;
  public Rectangle In(Rectangle win) {
    Rectangle q = r;
    q.Offset(win.X, win.Y);
    return q;
  }
}
// the browser window in front with a film in it. area = where the browser draws (without the frame), title = the film's (clawd_pet_filmtitle.cs)
class FilmWin {
  public IntPtr h;
  public Rectangle area;
  public string title;
  public bool screen, asks;
  public List<Rectangle> over = new List<Rectangle>();
}
interface IFilmSrc {
  double Now { get; }
  FilmWin Film();
  int[] Grab(Rectangle g);
  void Wipe();
  List<Rectangle> Mine();
  bool Sound { get; }
}

class FilmEye {
  public const int FRAMES = 6, GAP = 330;
  public const double AGAIN = 1.2, LOST = 1.5, CHECK = 25, SURE = 0.15;
  readonly IFilmSrc src;
  readonly PlayerFinder find = new PlayerFinder();
  volatile FilmSpot spot, maybe;
  volatile int every;
  volatile bool over;
  Thread th;
  readonly AutoResetEvent go = new AutoResetEvent(false);
  // looked for in vain: then more seldom
  Rectangle badArea;
  string badTitle;
  int fails;
  bool sized, check;
  double lostAt = -1, burstAt = -99, movedAt = -99, scrolledAt = -99, winAt = -99;
  Rectangle lastArea;
  string film;
  public volatile string why = "";
  public volatile int looks, bursts;
  public double ms;
  public FilmEye(IFilmSrc s) { src = s; }
  volatile bool unsure;
  int backs;
  double seenAt;
  public bool Unsure { get { return unsure; } }
  public FilmSpot Spot { get { return unsure ? null : spot; } }
  public string Title { get { return Spot == null ? null : film; } }
  // something moves in it, or there is sound
  public bool Plays { get { return Spot != null && (src.Now - movedAt < 1.6 || src.Sound); } }

  // how often to look, in milliseconds (0 = not at all: everything is forgotten)
  public void Want(int ms) {
    int was = every;
    every = ms;
    if (ms > 0 && th == null) {
      th = new Thread(Loop);
      th.IsBackground = true;
      th.Priority = ThreadPriority.BelowNormal;
      th.Start();
    }
    if (ms <= 0 != was <= 0 || ms < was / 2) go.Set();
  }
  public const int HAND = 300;
  bool Hurry {
    get {
      int e = every;
      return e > 0 && e <= HAND && Spot == null;
    }
  }
  bool quick;
  public void Stop() {
    over = true;
    go.Set();
  }
  void Loop() {
    int wait = 0;
    while (true) {
      go.WaitOne(every <= 0 ? -1 : Math.Max(15, wait));
      if (over) return;
      int e = every;
      if (e <= 0) {
        LetGo("nobody asks");
        wait = 0;
        continue;
      }
      if (Hurry != quick) {
        quick = !quick;
        Thread.CurrentThread.Priority = quick ? ThreadPriority.Normal : ThreadPriority.BelowNormal;
      }
      long a = Stopwatch.GetTimestamp();
      try {
        wait = Tick(e);
        if (Hurry) wait = Math.Min(wait, HAND);
      } catch (Exception x) {
        why = x.GetType().Name;
        if (spot != null) {
          unsure = true;
          backs = 0;
        }
        src.Wipe();
        wait = 500;
      }
      ms += ((Stopwatch.GetTimestamp() - a) * 1000.0 / Stopwatch.Frequency - ms) * 0.1;
    }
  }
  void Forget(string w) {
    spot = maybe = null;
    unsure = false;
    film = badTitle = null;
    lostAt = -1;
    sig = null;
    sized = check = false;
    why = w;
  }
  // no film in front any more, another window, or nobody wants to know: the browser is let go of, and no title is kept
  void LetGo(string w) {
    Forget(w);
    ask.Forget();
    silentAt = blindAt = -1;
    blind = false;
    askTitle = blindTitle = null;
    seen = ran = Rectangle.Empty;
    for (int i = 0; i < N; i++) inner[i] = null;
  }

  // one look; gives back how long to wait for the next one
  public int Tick(int e) {
    looks++;
    double t = src.Now;
    FilmWin w = src.Film();
    FilmSpot s = spot;
    if (w == null) {
      LetGo("no film in front");
      return Math.Max(e, 400);
    }
    if (s != null && s.own != w.h) {
      LetGo("another window");
      s = null;
    }
    if (w.area != lastArea) {
      if (w.area.Size != lastArea.Size) {
        sig = null;
        sized = true;
        if (s != null) {
          unsure = true;
          backs = 0;
        }
      }
      lastArea = w.area;
      winAt = t;
    }
    film = w.title;
    if (w.asks && !Eyes(w, t) && !StillBlind(w, t)) return Asked(e, w, s, t);
    if (s == null) {
      // the pictures rest, Firefox is asked all the same
      if (t - winAt < 0.5) return 200;
      if (w.area != badArea || w.title != badTitle) {
        badArea = w.area;
        badTitle = w.title;
        fails = 0;
        burstNext = -1;
      }
      if (t < burstNext && !(Hurry && t - burstAt > 1)) return Pause(w, t);
      Rectangle r;
      double z;
      if (!(Hurry ? Burst(w, out r, out z, 4, 120) : Burst(w, out r, out z))) {
        maybe = null;
        burstNext = src.Now + (++fails > 5 ? 9 : 2.5);
        return Pause(w, src.Now);
      }
      FilmSpot n = Make(w, r, z);
      if (maybe != null && maybe.own == w.h && maybe.screen == n.screen && PlayerFinder.Alike(maybe.r, n.r, 3)) {
        Seen(n, w);
        return e;
      }
      maybe = n;
      why = "maybe";
      return (int)(AGAIN * 1000);
    }
    if (s.screen != w.screen) { return Again(w, s, "full screen begins or ends"); }
    if (w.screen && unsure) return Again(w, s, why);
    if (w.screen) {
      s.at = t;
      if (t - burstAt > CHECK / 3) {
        Rectangle r;
        double z;
        Burst(w, out r, out z);
      }
      return e;
    }
    // the owner pulls the window about: it goes along, a look now would be off
    if (t - winAt < 0.25) return Math.Min(e, 60);
    // the page is laid out anew then: what looks like an edge at the old place says nothing
    if (sized) {
      sized = false;
      return Again(w, s, "the window has another size");
    }
    if (lostAt >= 0 && sig == null) return Again(w, s, why);
    int dy;
    int k = Strip(w, s, out dy);
    if (k == 1) {
      if (unsure && ++backs < 2) return (int)(SURE * 1000);
      unsure = false;
      s.at = t;
      lostAt = -1;
      if (!check && t - burstAt > 2.5 && Sides(w, s)) {
        check = true;
        scrolledAt = t - 1;
      }
      if (check && t - scrolledAt > 0.7 || t - burstAt > CHECK) {
        bool quick = check;
        check = false;
        Rectangle r;
        double z;
        if ((quick ? Burst(w, out r, out z, 4, 120) : Burst(w, out r, out z))
            && !PlayerFinder.Alike(Shift(r, w), s.r, 6))
          return Again(w, s, "it is somewhere else");
      }
      return e;
    }
    if (k == 2) {
      FilmSpot n = new FilmSpot();
      n.own = s.own;
      n.zoom = s.zoom;
      n.r = s.r;
      n.r.Offset(0, dy);
      n.size = s.size;
      n.at = t;
      backs = 0;
      spot = n;
      lostAt = -1;
      check = true;
      scrolledAt = t;
      why = "scrolled";
      return Math.Min(e, 30);
    }
    return Again(w, s, k == 3 ? "scrolled away" : "the edge is not there");
  }

  double burstNext = -1;
  int Pause(FilmWin w, double t) {
    double ms = Math.Max(every, (burstNext - t) * 1000);
    return (int)Math.Max(15, w.asks ? Math.Min(ms, 1000) : ms);
  }

  // ---------- the browser says it itself ----------
  // It said nothing for a while, so the pictures look.
  double eyesAsk, eyesGap = 1;
  string eyesTitle;
  bool Eyes(FilmWin w, double t) {
    if (t >= eyesTill) return false;
    if (w.title != eyesTitle) {
      eyesTill = silentAt = askAt = -1;
      return false;
    }
    if (t - eyesAsk < (Hurry && eyesGap < 2 ? 0.3 : eyesGap)) return true;
    asks++;
    Rectangle r;
    bool ok = ask.Find(w.h, out r) || ask.away && !ask.blind;
    eyesAsk = src.Now;
    eyesGap = eyesAsk - t > 0.4 ? 10 : 1;
    if (ok) {
      eyesTill = silentAt = -1;
      maybe = null;
    }
    return !ok;
  }
  public const double SILENT = 6, NONE = 60, EYES = 40;
  readonly FilmAsk ask = new FilmAsk();
  double silentAt = -1, eyesTill = -1, askAt = -99, pageAt = -99, runAt = -99;
  string askTitle;
  Rectangle seen, ran;
  Size pageOf;
  double pageZoom;
  int pageBar, pages;
  public volatile int asks;
  public bool ByAsking { get { return Spot != null && !blind && src.Now >= eyesTill; } }
  // the player is there, but Firefox has lost where (FilmAsk). The pictures look for it, and once a second Firefox is asked again
  bool blind;
  double blindAt = -1, blindAsk;
  string blindTitle;
  IntPtr blindWin;
  bool StillBlind(FilmWin w, double t) {
    if (!blind) return false;
    if (t - blindAsk > (Hurry ? 0.3 : 1) || w.title != blindTitle || w.h != blindWin) {
      blindAsk = t;
      blindTitle = w.title;
      blindWin = w.h;
      asks++;
      Rectangle r;
      if (!ask.Follow(w.h, out r)) ask.Find(w.h, out r);
      if (!ask.blind) {
        blind = false;
        blindAt = silentAt = -1;
        maybe = null;
        askAt = -99;
      }
    }
    return blind;
  }
  int Asked(int e, FilmWin w, FilmSpot s, double t) {
    // said before it is searched for: that can take more than half a second
    if (s != null && t - winAt < 0.25) return Math.Min(e, 60);
    asks++;
    Rectangle r;
    bool ok = ask.Follow(w.h, out r);
    if (!ok && s != null) unsure = true;
    if (!ok && (w.title != askTitle || t - askAt > (ask.away ? Hurry ? 0.3 : 1 : s != null || t - silentAt < 3 ? 0.1
        : Hurry ? 0.3 : 1))) {
      askAt = t;
      askTitle = w.title;
      ok = ask.Find(w.h, out r);
    }
    string said = ask.why;
    bool there = ok || ask.away, front = false;
    Rectangle raw = Rectangle.Empty;
    if (!ask.blind) blindAt = -1;
    else if (blindAt < 0) blindAt = t;
    else if (t - blindAt > 0.4) {
      blind = true;
      blindAsk = t;
      blindTitle = w.title;
      blindWin = w.h;
      sig = null;
      maybe = null;
      why = said;
      if (s == null) return 100;
      unsure = true;
      backs = 0;
      lostAt = t;
      return 30;
    }
    // the way out: pictures, for a while
    if (there) silentAt = -1;
    else if (silentAt < 0) silentAt = t;
    else if (t - silentAt > (ask.none ? NONE : SILENT)) {
      eyesTill = t + EYES;
      eyesTitle = w.title;
      eyesAsk = src.Now;
      eyesGap = 1;
      LetGo("the browser says nothing: " + said);
      return 100;
    }
    if (ok) {
      r.Offset(-w.area.X, -w.area.Y);
      raw = r;
      if (w.screen) {
        if (!PlayerFinder.Alike(r, new Rectangle(0, 0, w.area.Width, w.area.Height), 4)) {
          ok = false;
          said = "a page on the whole screen";
        }
      } else if (r.Bottom > w.area.Height - 2) {
        ok = false;
        said = "its lower edge is out of sight";
      } else
        foreach (Rectangle q in w.over) {
          Rectangle o = q;
          o.Offset(-w.area.X, -w.area.Y);
          if (o.IntersectsWith(w.screen ? r : Rectangle.FromLTRB(r.Left + 10, r.Bottom - 70, r.Right - 10, r.Bottom +
              12))) {
            ok = false;
            front = s != null && Same(s, r, raw) && Math.Abs(r.Bottom - s.r.Bottom) <= 2;
            said = "something lies in front of it";
          }
        }
    }
    if (ok && !w.screen) {
      if (r.Size != pageOf) {
        pageOf = r.Size;
        pages = 0;
        pageAt = t + 0.2;
        pageKnown = false;
        if (s != null && !s.screen && s.zoom > 0 && s.size == w.area.Size && s.raw.Size == raw.Size) {
          pageZoom = s.zoom;
          pageBar = s.bar;
          pageKnown = true;
        }
      }
      if (t - pageAt > (pages < 7 ? 0.4 : pageZoom > 0 ? CHECK : 5)) {
        pageAt = src.Now;
        double z = Page(w, r);
        if (z > 0 && (!pageKnown || z <= pageZoom || Rather(z))) {
          pageZoom = z;
          pageBar = find.bar;
          pageKnown = true;
          more = 0;
        } else if (pages == 3 && !pageKnown) pageZoom = pageBar = 0;
        pages++;
      }
      r = Rectangle.FromLTRB(Math.Max(0, r.Left), Math.Max(r.Top, pageBar), Math.Min(w.area.Width, r.Right),
          r.Bottom);
      if (r.Width < 320 || r.Height < 180) {
        ok = false;
        said = "too little of it to be seen";
      }
    }
    if (!ok) {
      seen = Rectangle.Empty;
      if (s != null && !front) unsure = true;
      if (s == null) {
        why = said;
        return ask.away ? Math.Max(e, 400) : silentAt >= 0 && t - silentAt > 3 && !Hurry ? 500 : 100;
      }
      if (lostAt < 0) lostAt = t;
      if (t - lostAt > (front ? HID : there || said.StartsWith("no player") ? 0.5 : LOST)) {
        Forget(said);
        return 100;
      }
      why = said;
      return 50;
    }
    // the same answer twice, then it is believed. How big the page is may come later
    bool same = seen == r;
    if (!same) seenAt = t;
    seen = r;
    lostAt = -1;
    if (s != null && (s.screen != w.screen || s.size != w.area.Size || !Same(s, r, raw))) unsure = true;
    if ((unsure || s == null) && t - seenAt < SURE) {
      why = "not sure yet";
      return 30;
    }
    if (same) Runs(w, r, t);
    if (s == null || s.r != r || s.screen != w.screen || s.size != w.area.Size || s.raw != raw
        || s.zoom != (w.screen ? 0 : pageZoom)) {
      FilmSpot n = Make(w, r, w.screen ? 0 : pageZoom);
      n.raw = raw;
      n.bar = pageBar;
      spot = n;
    } else s.at = t;
    unsure = false;
    why = said;
    return same ? e : Math.Min(e, 15);
  }
  // Another size of the player: the page is laid out anew, and a picture taken right then can still show the old one.
  // So the first look comes a little later, and
  // when three more in a row say the same bigger size, that is it. Only in those first seconds: later a dark film can
  // look like a bigger page, then the smallest counts
  // a menu or a message in front of it, and it is where it was: nothing to be unsure about, only after a while they leave
  const double HID = 2.9;
  // the same player, at most scrolled
  static bool Same(FilmSpot s, Rectangle r, Rectangle raw) {
    return s.raw.Width > 0 ? Math.Abs(raw.Width - s.raw.Width) <= 2 && Math.Abs(raw.Height - s.raw.Height) <= 2
        && Math.Abs(raw.X - s.raw.X) <= 2 : PlayerFinder.Alike(r, s.r, 6);
  }
  bool pageKnown;
  int more;
  double moreZ;
  bool Rather(double z) {
    if (pages > 6) {
      more = 0;
      return false;
    }
    if (more > 0 && Math.Abs(z - moreZ) <= 0.03 * z) more++;
    else more = 1;
    moreZ = z;
    return more >= 3;
  }
  // one picture: how big the page is drawn, and how far YouTube's top bar reaches down
  double Page(FilmWin w, Rectangle r) {
    int[] p = src.Grab(w.area);
    if (p == null) return 0;
    find.Begin(w.area.Width, w.area.Height);
    try {
      List<Rectangle> no = new List<Rectangle>();
      foreach (Rectangle q in src.Mine()) {
        Rectangle o = Rectangle.Inflate(q, 3, 3);
        o.Offset(-w.area.X, -w.area.Y);
        no.Add(o);
      }
      find.Feed(p, no);
      double z = find.BarZoom(r);
      return z < 0.45 || z > 5 ? 0 : z;
    } finally {
      find.Wipe();
      src.Wipe();
    }
  }
  // does the film run? Four thin strips of the player itself, compared with a moment ago
  void Runs(FilmWin w, Rectangle r, double t) {
    if (t - runAt < 0.25) return;
    runAt = t;
    bool first = ran != r, moved = false;
    ran = r;
    Rectangle g = new Rectangle(0, w.area.Y + r.Y + 8, 2, r.Height - 16);
    for (int i = 0; i < N; i++) {
      g.X = w.area.X + r.X + (int)(r.Width * AT[i]);
      bool mine = false;
      foreach (Rectangle q in src.Mine()) if (Rectangle.Inflate(q, 4, 4).IntersectsWith(g)) mine = true;
      int[] p = mine ? null : src.Grab(g), c = null;
      if (p != null) {
        c = new int[g.Height];
        for (int y = 0; y < c.Length; y++) c[y] = p[y * 2] & 0xFFFFFF;
        src.Wipe();
      }
      if (!first && c != null && inner[i] != null && inner[i].Length == c.Length)
        for (int y = 0; y < c.Length && !moved; y += 5) if (PlayerFinder.D(c[y], inner[i][y]) > 8) moved = true;
      inner[i] = c;
    }
    if (moved) movedAt = t;
  }

  Rectangle Shift(Rectangle r, FilmWin w) { return r; }
  FilmSpot Make(FilmWin w, Rectangle r, double z) {
    FilmSpot n = new FilmSpot();
    n.own = w.h;
    n.r = r;
    n.zoom = z;
    n.screen = w.screen;
    n.size = w.area.Size;
    n.at = src.Now;
    return n;
  }
  void Seen(FilmSpot n, FilmWin w) {
    spot = n;
    unsure = false;
    maybe = null;
    lostAt = -1;
    why = "found";
    sig = null;
    sideOk = sized = check = false;
    if (!n.screen) Sign(w, n);
  }
  // it was there a moment ago. A quick burst where it could be now, and if that says nothing for a second and a half, it is gone
  int Again(FilmWin w, FilmSpot s, string said) {
    unsure = true;
    backs = 0;
    double t = src.Now;
    if (lostAt < 0) lostAt = t;
    Rectangle r;
    double z;
    if (Burst(w, out r, out z, 4, 120)) {
      FilmSpot n = Make(w, r, z > 0 ? z : s.zoom);
      if (maybe != null && maybe.screen == n.screen && PlayerFinder.Alike(maybe.r, n.r, 3)) {
        Seen(n, w);
        return 30;
      }
      maybe = n;
      return 30;
    }
    maybe = null;
    if (src.Now - lostAt > LOST) {
      Forget(said);
      return 400;
    }
    why = said;
    return 60;
  }

  bool Burst(FilmWin w, out Rectangle r, out double zoom) { return Burst(w, out r, out zoom, FRAMES, GAP); }
  bool Burst(FilmWin w, out Rectangle r, out double zoom, int frames, int gap) {
    bursts++;
    burstAt = src.Now;
    r = Rectangle.Empty;
    zoom = 0;
    if (w.area.Width < 480 || w.area.Height < 320) {
      why = "too small";
      return false;
    }
    find.Begin(w.area.Width, w.area.Height);
    try {
      foreach (Rectangle q in w.over) {
        Rectangle o = q;
        o.Offset(-w.area.X, -w.area.Y);
        find.Over(o);
      }
      for (int i = 0; i < frames; i++) {
        if (i > 0) Thread.Sleep(gap);
        if (over || every <= 0) return false;
        int[] p = src.Grab(w.area);
        if (p == null) {
          why = "no picture";
          return false;
        }
        List<Rectangle> no = new List<Rectangle>();
        foreach (Rectangle q in src.Mine()) {
          Rectangle o = Rectangle.Inflate(q, 3, 3);
          o.Offset(-w.area.X, -w.area.Y);
          no.Add(o);
        }
        find.Feed(p, no);
        src.Wipe();
      }
      FilmWin n = src.Film();
      if (n == null || n.h != w.h || n.area != w.area || n.screen != w.screen) {
        why = "it moved meanwhile";
        return false;
      }
      r = find.Result(src.Sound, w.screen);
      why = find.why;
      if (r.Width == 0) return false;
      zoom = w.screen ? 0 : find.Zoom(r);
      if (find.moving > 0) movedAt = src.Now;
      return true;
    } finally {
      find.Wipe();
      src.Wipe();
    }
  }

  // ---------- four thin strips ----------
  // What lies under the player: where along each strip the brightness jumps, and which way. The glow around the
  // player changes all the time, but it has no jumps
  const int N = 4, DEEP = 240, JUMP = 14;
  static readonly float[] AT = { 0.06f, 0.24f, 0.72f, 0.9f };
  sbyte[] sig;
  int sigN;
  readonly int[][] inner = new int[N][];
  static int Lum(int c) { return ((c >> 16 & 255) * 3 + (c >> 8 & 255) * 6 + (c & 255)) / 10; }
  bool Column(FilmWin w, FilmSpot s, int i, int[] lum) {
    int x = s.r.X + (int)(s.r.Width * AT[i]);
    Rectangle g = new Rectangle(w.area.X + x, w.area.Y, 2, w.area.Height);
    foreach (Rectangle q in src.Mine())
      if (Rectangle.Inflate(q, 4, 4).IntersectsWith(new Rectangle(g.X, w.area.Y + s.r.Bottom - 30, 2, 60)))
        return false;
    int[] p = src.Grab(g);
    if (p == null) return false;
    for (int y = 0; y < g.Height; y++) lum[y] = p[y * 2] & 0xFFFFFF;
    src.Wipe();
    return true;
  }
  static sbyte[] Jumps(int[] c) {
    sbyte[] j = new sbyte[c.Length];
    for (int y = 2; y < c.Length; y++) {
      int d = Lum(c[y]) - Lum(c[y - 2]);
      j[y] = (sbyte)(d > JUMP ? 1 : d < -JUMP ? -1 : 0);
    }
    return j;
  }
  void Sign(FilmWin w, FilmSpot s) {
    sig = new sbyte[N * DEEP];
    sigN = 0;
    int[] c = new int[w.area.Height];
    for (int i = 0; i < N; i++) {
      if (!Column(w, s, i, c)) continue;
      sbyte[] j = Jumps(c);
      for (int k = 8; k < DEEP; k++) {
        int y = s.r.Bottom + k;
        if (y < j.Length) {
          sig[i * DEEP + k] = j[y];
          if (j[y] != 0) sigN++;
        }
      }
    }
  }
  // left and right of it was the page. Is there something else now (theatre: the lower edge can stay where it was,
  // but it got wider)? Then a new burst says what is true
  readonly int[] side = new int[4];
  bool sideOk;
  bool Sides(FilmWin w, FilmSpot s) {
    int far = 0, n = 0;
    bool first = !sideOk;
    for (int i = 0; i < 4; i++) {
      int x = i < 2 ? s.r.X - 7 : s.r.Right + 5, y = s.r.Y + (int)(s.r.Height * (i % 2 == 0 ? 0.3f : 0.65f));
      if (x < 1 || x + 2 >= w.area.Width || y < 1 || y >= w.area.Height) continue;
      int[] p = src.Grab(new Rectangle(w.area.X + x, w.area.Y + y, 2, 1));
      if (p == null) return false;
      int c = p[0] & 0xFFFFFF;
      src.Wipe();
      n++;
      if (first) side[i] = c;
      else if (PlayerFinder.D(c, side[i]) > 45) far++;
    }
    sideOk = true;
    return !first && n > 1 && far * 2 >= n;
  }
  // 1 = where it was, 2 = scrolled by dy, 3 = scrolled out of the window, 0 = not there
  int Strip(FilmWin w, FilmSpot s, out int dy) {
    dy = 0;
    int H = w.area.Height;
    int[][] c = new int[N][];
    sbyte[][] j = new sbyte[N][];
    int edge = 0, seen = 0;
    for (int i = 0; i < N; i++) {
      int[] q = new int[H];
      if (!Column(w, s, i, q)) continue;
      c[i] = q;
      j[i] = Jumps(q);
      seen++;
      int b = s.r.Bottom;
      if (b + 6 < H && b - 3 > 0) {
        bool even = PlayerFinder.D(q[b + 1], q[b + 5]) <= 5;
        int step = Math.Max(PlayerFinder.D(q[b - 1], q[b + 1]), PlayerFinder.D(q[b - 3], q[b + 2]));
        if (even && step >= 4) edge++;
      }
    }
    bool moved = false;
    for (int i = 0; i < N; i++) {
      if (c[i] != null && inner[i] != null && inner[i].Length == H)
        for (int y = Math.Max(0, s.r.Top + 8); y < s.r.Bottom - 8 && y < H && !moved; y += 5)
          if (PlayerFinder.D(c[i][y], inner[i][y]) > 8) moved = true;
      inner[i] = c[i];
    }
    // they stand in front of it themselves
    if (seen < 2) return 1;
    int here = Match(j, s.r.Bottom, H), far = -1, best = 0;
    bool same = sig == null || sigN < 8 || here >= sigN * 0.7;
    if (edge * 2 >= seen && same) {
      if (moved) movedAt = src.Now;
      if (sig == null || sigN < 8 || here < sigN * 0.85) Sign(w, s);
      return 1;
    }
    if (sig != null && sigN >= 8) {
      int second = 0;
      for (int b = 40; b < H - 30; b++) {
        int m = Match(j, b, H);
        if (m > best) {
          if (far >= 0 && Math.Abs(b - far) > 3) second = best;
          best = m;
          far = b;
        } else if (m > second && Math.Abs(b - far) > 3) second = m;
      }
      if (far >= 0 && best >= sigN * 0.55 && best > second * 1.25 && far != s.r.Bottom) {
        dy = far - s.r.Bottom;
        return 2;
      }
    }
    return edge * 2 >= seen ? 1 : 0;
  }
  int Match(sbyte[][] j, int bottom, int H) {
    int m = 0;
    for (int i = 0; i < N; i++) {
      if (j[i] == null) continue;
      for (int k = 8; k < DEEP; k++) {
        sbyte q = sig == null ? (sbyte)0 : sig[i * DEEP + k];
        int y = bottom + k;
        if (q == 0 || y >= H) continue;
        if (j[i][y] == q || y + 1 < H && j[i][y + 1] == q || j[i][y - 1] == q) m++;
      }
    }
    return m;
  }
}
