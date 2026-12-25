// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

// ---------------- the offline fake desktop ----------------
class FakeWin {
  public string id, title;
  public RectangleF r;
  public double t0 = -1e9, t1 = 1e9;
  public bool max, dark;
  public List<double[]> moves = new List<double[]>();
  // the Claude app: its message box, [from, how high it is then], [from, to, left, right] a menu on it, [from, to] another page without one
  public bool claude, light;
  public float barDx = 80, barW = 601, barTop = 71, barBot = 34, barRad = 12;
  public List<double[]> bars = new List<double[]>(), menus = new List<double[]>(), noBar = new List<double[]>();
  public float BarH(double t) {
    float h = barTop - barBot;
    foreach (double[] b in bars) if (t >= b[0]) h = (float)b[1];
    return h;
  }
  public bool HasBar(double t) {
    if (!claude || t < t0 || t >= t1) return false;
    foreach (double[] n in noBar) if (t >= n[0] && t < n[1]) return false;
    return true;
  }
}
partial class FakeWorld : IWorld {
  // epoch base
  public double t0 = 1797840000, t;
  public DateTime date0 = new DateTime(2026, 6, 2, 14, 0, 0);
  public Rectangle scr = new Rectangle(0, 0, 1920, 1080), work = new Rectangle(0, 0, 1920, 1040);
  public PointF cur = new PointF(900, 600);
  public List<double[]> curMoves = new List<double[]>();
  public List<double[]> downs = new List<double[]>(), types = new List<double[]>(), backs = new List<double[]>(),
      idles = new List<double[]>(), fulls = new List<double[]>();
  public List<double> enters = new List<double>();
  public List<double[]> carets = new List<double[]>();
  public List<double> clicks = new List<double>();
  public List<double[]> wiggles = new List<double[]>();
  public List<FakeWin> wins = new List<FakeWin>();
  public List<object[]> fronts = new List<object[]>();
  public string fgId;
  // others = other programs send input, wheels = the mouse wheel turns
  public double lastInput = 0;
  double keyAcc;
  int clickIdx;
  public bool petMoved;
  public PointF petSet;
  double backAcc;
  public bool listening, keyHeld;
  public List<double[]> others = new List<double[]>(), wheels = new List<double[]>();
  public readonly List<string> setLog = new List<string>();
  public int unsafeSets;
  public double Now { get { return t0 + t; } }
  public DateTime Local { get { return date0.AddSeconds(t); } }
  // a second and a third monitor, if the scene has them
  public Rectangle scr2 = Rectangle.Empty, work2, scr3 = Rectangle.Empty, work3;
  public float mm = 0.277f, mm2 = 0.277f, mm3 = 0.277f;
  public List<MonInfo> Monitors() {
    List<MonInfo> l = new List<MonInfo>();
    MonInfo m = new MonInfo();
    m.scr = scr;
    m.work = work;
    m.mm = mm;
    m.main = true;
    l.Add(m);
    if (scr2.Width > 0) {
      m = new MonInfo();
      m.scr = scr2;
      m.work = work2;
      m.mm = mm2;
      l.Add(m);
    }
    if (scr3.Width > 0) {
      m = new MonInfo();
      m.scr = scr3;
      m.work = work3;
      m.mm = mm3;
      l.Add(m);
    }
    return l;
  }
  static bool In(List<double[]> l, double t) {
    foreach (double[] a in l) if (t >= a[0] && t < a[1]) return true;
    return false;
  }
  static double[] Find(List<double[]> l, double t) {
    foreach (double[] a in l) if (t >= a[0] && t < a[1]) return a;
    return null;
  }
  // move the fake world to time nt (scripted cursor etc.)
  public void Advance(double nt) {
    double dt = nt - t;
    t = nt;
    PointF before = cur;
    // [t0, t1, x, y, fromX, fromY(NaN until started)]
    foreach (double[] m in curMoves) {
      if (t < m[0]) continue;
      if (double.IsNaN(m[4])) {
        m[4] = cur.X;
        m[5] = cur.Y;
      }
      double k = m[1] <= m[0] ? 1 : Math.Min(1, (t - m[0]) / (m[1] - m[0]));
      k = k * k * (3 - 2 * k);
      if (t - dt < m[1] + 1e-9 || k < 1)
        cur = new PointF((float)(m[4] + (m[2] - m[4]) * k), (float)(m[5] + (m[3] - m[5]) * k));
    }
    double[] wg = Find(wiggles, t);
    if (wg != null) cur = new PointF((float)(wg[2] + Math.Sin(t * 22) * wg[4]), (float)(wg[3] + Math.Sin(t * 7) * 3));
    if (petMoved) {
      if (Math.Abs(cur.X - before.X) < 0.5f && Math.Abs(cur.Y - before.Y) < 0.5f) cur = petSet;
      petMoved = false;
    }
    bool moved = Math.Abs(cur.X - before.X) > 0.5f || Math.Abs(cur.Y - before.Y) > 0.5f;
    // typing starts with a keystroke
    double[] ty = Find(types, t);
    if (ty != null) {
      keyAcc += ty[2] * dt;
      if (t - dt < ty[0]) keyAcc += 1;
    }
    double[] bk = Find(backs, t);
    if (bk != null) {
      backAcc += bk[2] * dt;
      if (backAcc >= 1) {
        backAcc -= 1;
        keyAcc += 1;
      }
    }
    if (!listening) keyAcc = 0;
    if ((moved || ty != null || LeftDown() || hand || In(others, t) || In(wheels, t)) && !In(idles, t)) lastInput = t;
    // [t0, t1, toL, toT, fromL(NaN), fromT]
    foreach (FakeWin w in wins)
      foreach (double[] m in w.moves) {
        if (t < m[0]) continue;
        if (double.IsNaN(m[4])) {
          m[4] = w.r.Left;
          m[5] = w.r.Top;
        }
        double k = m[1] <= m[0] ? 1 : Math.Min(1, (t - m[0]) / (m[1] - m[0]));
        if (t - dt <= m[1] + 1e-9)
          w.r = new RectangleF((float)(m[4] + (m[2] - m[4]) * k), (float)(m[5] + (m[3] - m[5]) * k), w.r.Width,
              w.r.Height);
      }
    foreach (object[] f in fronts) {
      if ((double)f[0] <= t && !(bool)f[2]) {
        f[2] = true;
        FakeWin w = wins.Find(delegate(FakeWin x) { return x.id == (string)f[1]; });
        if (w != null) {
          wins.Remove(w);
          wins.Insert(0, w);
          fgId = w.id;
        }
      }
    }
    EyeStep(dt);
  }
  public PointF Cursor() { return cur; }
  public bool hidden;
  public bool Pointer() { return !hidden; }
  // tests: the hand is moved from outside
  public bool hand, handDown;
  public bool Buttons() { return LeftDown(); }
  public bool LeftDown() { return handDown || In(downs, t); }
  bool wasDown;
  public bool LeftClicked() {
    bool dn = LeftDown(), e = dn && !wasDown;
    wasDown = dn;
    if (e) return true;
    if (clickIdx < clicks.Count && clicks[clickIdx] <= t) {
      clickIdx++;
      return true;
    }
    return false;
  }
  // silent = it counts whether something plays; sounds = [from, to]
  public double IdleSec() { return t - lastInput; }
  public bool silent;
  public List<double[]> sounds = new List<double[]>();
  public bool Sounding() { return !silent || In(sounds, t); }
  // something is written in the box and not sent yet
  public bool Typed(double t) {
    double last = -1e9, sent = -1e9;
    foreach (double[] a in types) if (a[0] <= t) last = Math.Max(last, Math.Min(t, a[1]));
    foreach (double e in enters) if (e <= t) sent = Math.Max(sent, e);
    return last > sent;
  }
  public int Keys() {
    int n = (int)Math.Floor(keyAcc);
    keyAcc -= n;
    return n;
  }
  public bool Listen(bool on) {
    listening = on;
    return true;
  }
  public bool KeyHeld() {
    bool r = keyHeld && listening;
    keyHeld = false;
    return r;
  }
  public string Program(IntPtr h) {
    foreach (FakeWin w in wins) if (H(w) == h) return w.id;
    return "";
  }
  // [from, to, 1 = over every screen]: a screenshot tool everybody knows; a window over the whole screen that nobody knows
  public List<double[]> veils = new List<double[]>(), covers = new List<double[]>();
  public int Front(Rectangle r) {
    double[] a = Find(veils, t);
    if (a != null && (r == scr || a.Length > 2 && a[2] == 1)) return 2;
    if (In(fulls, t) && r == (fullOn.IsEmpty ? scr : fullOn)) return 3;
    a = Find(covers, t);
    return a != null && (r == scr || a.Length > 2 && a[2] == 1) ? 1 : 0;
  }
  public bool Caret(out RectangleF r) {
    double[] c = Find(carets, t);
    r = RectangleF.Empty;
    if (c == null) return false;
    float tx = (float)(c[2] + ((t - c[0]) * (c.Length > 5 ? c[5] : 9)) % 500);
    r = new RectangleF(tx, (float)c[3], 2, (float)c[4]);
    return true;
  }
  public bool Foreground(out IntPtr h, out RectangleF r) {
    h = IntPtr.Zero;
    r = RectangleF.Empty;
    foreach (FakeWin w in wins)
      if (w.id == fgId && t >= w.t0 && t < w.t1) {
        h = H(w);
        r = w.r;
        return true;
      }
    return false;
  }
  // the message box as the eye saw it last: it looks only so often
  public int eyeMs, eyeLooks;
  double eyeAt = -99;
  public BarSpot seen;
  public double eyeOn, eyeFast;
  public float eyeLag;
  public void Eye(int ms, List<Rectangle> own, int body, int wide) {
    eyeMs = ms;
    if (ms == 0) seen = null;
  }
  public BarSpot SpotNow(FakeWin w) {
    BarSpot s = new BarSpot();
    s.own = H(w);
    s.dx = w.barDx;
    s.w = w.barW;
    s.bot = w.barBot;
    s.top = w.barBot + w.BarH(t);
    s.rad = (int)w.barRad;
    s.clear.Add(new float[] { 0, w.barW });
    foreach (double[] m in w.menus) if (t >= m[0] && t < m[1]) s.shut.Add(new float[] { (float)m[2], (float)m[3] });
    return s;
  }
  void EyeStep(double dt) {
    if (eyeMs <= 0 || Front(scr) != 0) return;
    eyeOn += dt;
    if (eyeMs <= 200) eyeFast += dt;
    if ((t - eyeAt) * 1000 < eyeMs) return;
    eyeAt = t;
    eyeLooks++;
    FakeWin c = null;
    foreach (FakeWin w in wins)
      if (w.claude && t >= w.t0 && t < w.t1) {
        c = w;
        break;
      }
    if (c == null || !c.HasBar(t)) {
      seen = null;
      return;
    }
    RectangleF b = SpotNow(c).In(Rect(c));
    foreach (FakeWin w in wins) {
      if (w == c) break;
      if (t >= w.t0 && t < w.t1 && Rect(w).Contains(b)) {
        seen = null;
        return;
      }
    }
    seen = SpotNow(c);
  }
  RectangleF Rect(FakeWin w) { return w.max ? new RectangleF(work.Left, work.Top, work.Width, work.Height) : w.r; }
  public IntPtr H(FakeWin w) {
    int k = 0;
    foreach (char ch in w.id) k = k * 31 + ch;
    return (IntPtr)(100000 + (k & 0xFFFFF));
  }
  public List<PetWin> Windows() {
    List<PetWin> res = new List<PetWin>();
    foreach (FakeWin w in wins) {
      if (t < w.t0 || t >= w.t1) continue;
      PetWin p = new PetWin();
      p.h = H(w);
      p.r = w.max ? new RectangleF(work.Left, work.Top, work.Width, work.Height) : w.r;
      p.max = w.max;
      p.perchable = true;
      p.title = w.title;
      p.claude = w.claude;
      res.Add(p);
    }
    double[] c = Find(covers, t);
    if (c != null && t - c[0] > 2) {
      PetWin p = new PetWin();
      p.h = (IntPtr)99;
      p.r = c.Length > 2 && c[2] == 1 && scr2.Width > 0 ? RectangleF.Union(scr, scr2) : (RectangleF)scr;
      p.max = true;
      res.Insert(0, p);
    }
    BarEye.AddTo(res, seen);
    return res;
  }
  public bool WinRect(IntPtr h, out RectangleF r, out bool gone) {
    r = RectangleF.Empty;
    gone = true;
    if (BarEye.IsBar(h)) {
      foreach (FakeWin w in wins)
        if (H(w) == BarEye.OwnerOf(h)) {
          if (seen == null || seen.own != H(w) || t < w.t0 || t >= w.t1) return false;
          r = seen.In(Rect(w));
          gone = false;
          return true;
        }
      return false;
    }
    foreach (FakeWin w in wins)
      if (H(w) == h) {
        if (t < w.t0 || t >= w.t1) return false;
        r = w.r;
        gone = w.max;
        return true;
      }
    return false;
  }
  public void SetCursor(float x, float y) {
    bool typing = false;
    foreach (double[] a in types) if (t >= a[0] && t < a[1] + 0.5) typing = true;
    if (Buttons() || typing || In(fulls, t)) unsafeSets++;
    setLog.Add(t.ToString("0.00"));
    cur = new PointF(x, y);
    petMoved = true;
    petSet = cur;
  }
}

static class PetHost {
  static CultureInfo Inv { get { return CultureInfo.InvariantCulture; } }
  // the parts of the program that Clawds.exe starts by itself, and the pictures of a scene for people who change something
  public static void Run(string[] args) {
    if (args[0] == "pet") RunPet(args);
    else if (args[0] == "petok") PetOk();
  }
  public static int Scene(string[] args) {
    if (args.Length < 2) {
      Console.WriteLine("which scene? Clawds.exe scene scenes\\hello.txt");
      return 2;
    }
    try {
      Dump(args[1]);
      return 0;
    } catch (Exception e) {
      Console.WriteLine("this did not work: " + e.Message);
      return 1;
    }
  }
  // petok: would now be a good moment to come up? One line, no window. Looks at the desktop for a second and a half
  static void PetOk() {
    string r = "ok";
    try {
      // full screen, a game, a presentation
      bool fresh;
      using (Mutex m = new Mutex(true, Place.Lock("Pet"), out fresh)) {
        if (fresh) m.ReleaseMutex();
        else r = "no busy";
      }
      PetCfg c = PetCfg.Load();
      if (r == "ok" && !c.alone) r = "no off";
      if (r == "ok" && OtherWindows.Busy) r = "no game";
      if (r == "ok" && !RealWorld.Dry) {
        RealWorld w = new RealWorld();
        if (w.IdleSec() > 150) r = "no away";
        else {
          foreach (MonInfo i in w.Monitors()) if (i.main && w.Front(i.scr) != 0) r = "no game";
          if (r == "ok" && FullRest.StillGame(w.Now)) r = "no game";
          int keys = 0;
          w.Listen(true);
          Stopwatch s = Stopwatch.StartNew();
          while (r == "ok" && s.ElapsedMilliseconds < 1500) {
            Application.DoEvents();
            w.Poll();
            keys += w.Keys();
            if (w.Buttons()) r = "no busy";
            Thread.Sleep(12);
          }
          w.Listen(false);
          if (r == "ok" && keys >= 4) r = "no typing";
        }
      }
    } catch (Exception ex) {
      r = "no error " + ex.GetType().Name;
    }
    Pipe.Say(r);
  }
  static void RunPet(string[] args) {
    bool fresh;
    Mutex m = new Mutex(true, Place.Lock("Pet"), out fresh);
    // one pet at a time
    if (!fresh) {
      Pipe.Say("busy");
      return;
    }
    long at = 0;
    long.TryParse(args.Length > 1 ? args[1] : "0", out at);
    if (at == 0) at = (long)((DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds) + 300;
    string face = args.Length > 2 ? args[2] : "tall", hat = args.Length > 3 ? args[3] : "none";
    int ppid = 0;
    if (args.Length > 4) int.TryParse(args[4], out ppid);
    bool useStdin = Array.IndexOf(args, "nostdin") < 0;
    Cfg mon = Cfg.Load();
    RealWorld w = new RealWorld();
    if (mon.x < 0)
      foreach (MonInfo q in w.Monitors())
        if (q.main) mon.x = (float)(q.scr.Width * (0.25 + 0.5 * new Random().NextDouble()));
    Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
    // if the program itself breaks: first save what he remembers
    Safe.Real = true;
    PetBrain b = null;
    Application.ThreadException += delegate(object o, ThreadExceptionEventArgs e) {
      try {
        if (b != null && b.LifeOn) b.Life.Save();
      } catch {
      }
      Pipe.Say("log fatal " + e.Exception.Message);
      Environment.Exit(2);
    };
    AppDomain.CurrentDomain.UnhandledException += delegate(object o, UnhandledExceptionEventArgs e) {
      try {
        if (b != null && b.LifeOn) b.Life.Save();
      } catch {
      }
      Environment.Exit(2);
    };
    b = new PetBrain(w, PetCfg.Load(), mon.x, mon.bottom, face, hat, at / 1000.0, Environment.TickCount,
        new Life(Path.Combine(PetCfg.Dir, "pet_life.json")));
    b.deckU = mon.cal ? mon.u : 0;
    b.A.SizeNow(false);
    b.B.SizeNow(false);
    b.TraceOn = false;
    b.FindsFile = Path.Combine(PetCfg.Dir, "clawd_finds.txt");
    b.PlanFile = Path.Combine(PetCfg.Dir, "pet_plan.json");
    b.WordsFrom(Path.Combine(PetCfg.Dir, "pet_words.txt"));
    b.Box.Real(RealWorld.Dry);
    ToyBox.InCall = InCall.Now;
    ToyBox.Still = FlashPicture.Take;
    if (b.LifeOn && b.Life.From != "" && !b.Life.From.EndsWith(".json"))
      b.Out.Enqueue("log memories came from the copy " + Path.GetFileName(b.Life.From));
    // clawds_host.cs
    if (args.Length > 5 && (args[5] == "1" || args[5] == "2")) {
      b.v2 = true;
      b.why = args.Length > 6 ? args[6] : "combo";
      b.how = args.Length > 7 ? args[7] : "jump";
      b.A.from = Edge.Read(args, 8);
      b.deckSees = b.A.from != null;
      b.PlanStay();
    }
    Application.Run(new PetApp(b, w, ppid, useStdin));
    GC.KeepAlive(m);
  }

  // ---------- scene: a scripted scenario rendered on a fake desktop ----------
  public class Scenario {
    public FakeWorld W = new FakeWorld();
    public double appear = 0, end = 20, fps = 30;
    public float x0 = 325, bottom = 0;
    public int seed = 1;
    public string cam = "follow";
    public RectangleF camR = new RectangleF(0, 0, 640, 360);
    public float camScale = 1;
    public List<object[]> cmds = new List<object[]>();
    public List<object[]> labels = new List<object[]>();
    public string face = "tall", hat = "none";
    public PetCfg cfg = new PetCfg();
    public bool allowGrabNow;
    public string title = "", life = "none";
    public float zoom = 1;
    public double from = -0.5;
    public bool clean;
    public float deckU;
    public Edge edge;
    public int who;
    public string why, how;
    public int ci;
    public double lastPing = -9;
    public List<double[]> musics = new List<double[]>();
  }
  static double D(string s) { return double.Parse(s, Inv); }
  static float F(string s) { return float.Parse(s, Inv); }
  public static Scenario Parse(string text) {
    Scenario sc = new Scenario();
    FakeWorld W = sc.W;
    foreach (string raw in text.Split('\n')) {
      string line = raw.Trim();
      int hash = line.IndexOf('#');
      if (hash >= 0 && line.IndexOf('"') < 0) line = line.Substring(0, hash).Trim();
      if (line == "") continue;
      List<string> a = new List<string>();
      foreach (System.Text.RegularExpressions.Match mm in System.Text.RegularExpressions.Regex.Matches(line,
          "\"[^\"]*\"|\\S+"))
        a.Add(mm.Value.Trim('"'));
      switch (a[0]) {
        case "title":
          sc.title = a[1];
          break;
        case "screen":
          W.scr = new Rectangle(int.Parse(a[1]), int.Parse(a[2]), int.Parse(a[3]), int.Parse(a[4]));
          break;
        case "work":
          W.work = new Rectangle(int.Parse(a[1]), int.Parse(a[2]), int.Parse(a[3]), int.Parse(a[4]));
          break;
        // pixels per Clawd pixel on the main monitor
        case "size":
          W.mm = 6.6f / 18 / F(a[1]);
          W.mm2 = W.mm * 1.123f;
          break;
        case "screen3":
          W.scr3 = new Rectangle(int.Parse(a[1]), int.Parse(a[2]), int.Parse(a[3]), int.Parse(a[4]));
          W.work3 = W.scr3;
          break;
        case "screen2":
          W.scr2 = new Rectangle(int.Parse(a[1]), int.Parse(a[2]), int.Parse(a[3]), int.Parse(a[4]));
          W.work2 = new Rectangle(W.scr2.X, W.scr2.Y, W.scr2.Width, W.scr2.Height - 40);
          break;
        case "x0":
          sc.x0 = F(a[1]);
          break;
        case "seed":
          sc.seed = int.Parse(a[1]);
          break;
        case "appear":
          sc.appear = D(a[1]);
          break;
        // it counts whether something plays: the owner can be gone
        case "end":
          sc.end = D(a[1]);
          break;
        case "silent":
          W.silent = true;
          break;
        case "fps":
          sc.fps = D(a[1]);
          break;
        case "hat":
          sc.hat = a[1];
          break;
        case "date":
          W.date0 = DateTime.ParseExact(a[1] + " " + a[2], "yyyy-MM-dd HH:mm", Inv);
          break;
        case "camera":
          if (a[1] == "follow" || a[1] == "both" || a[1] == "lock" || a[1] == "on") {
            sc.cam = a[1];
            sc.camR = new RectangleF(0, 0, F(a[2]), F(a[3]));
            sc.zoom = a.Count > 4 ? F(a[4]) : 1;
          } else {
            sc.cam = "fixed";
            sc.camR = new RectangleF(F(a[1]), F(a[2]), F(a[3]), F(a[4]));
            sc.camScale = a.Count > 5 ? F(a[5]) : 1;
          }
          break;
        case "cursor":
          W.curMoves.Add(new double[] { D(a[1]), D(a[1]), D(a[2]), D(a[3]), double.NaN, double.NaN });
          break;
        case "move":
          W.curMoves.Add(new double[] { D(a[1]), D(a[2]), D(a[3]), D(a[4]), double.NaN, double.NaN });
          break;
        case "wiggle":
          W.wiggles.Add(new double[] { D(a[1]), D(a[2]), D(a[3]), D(a[4]), D(a[5]) });
          break;
        case "down":
          W.downs.Add(new double[] { D(a[1]), D(a[2]) });
          break;
        case "click":
          W.clicks.Add(D(a[1]));
          break;
        case "type":
          W.types.Add(new double[] { D(a[1]), D(a[2]), D(a[3]) });
          break;
        case "back":
          W.backs.Add(new double[] { D(a[1]), D(a[2]), D(a[3]) });
          break;
        case "wheel":
          W.wheels.Add(new double[] { D(a[1]), D(a[2]) });
          break;
        case "others":
          W.others.Add(new double[] { D(a[1]), D(a[2]) });
          break;
        case "enter":
          W.enters.Add(D(a[1]));
          break;
        case "caret":
          W.carets.Add(new double[] { D(a[1]), D(a[2]), D(a[3]), D(a[4]), D(a[5]), a.Count > 6 ? D(a[6]) : 9 });
          break;
        case "idle":
          W.idles.Add(new double[] { D(a[1]), D(a[2]) });
          break;
        case "fullscreen":
          W.fulls.Add(new double[] { D(a[1]), D(a[2]) });
          break;
        // a screenshot tool; a window over the whole screen that nobody knows
        case "veil":
        case "cover":
          (a[0] == "veil" ? W.veils : W.covers).Add(new double[] { D(a[1]), D(a[2]), a.Contains("all") ? 1 : 0 });
          break;
        case "window":
          {
            FakeWin w = new FakeWin();
            w.id = a[1];
            w.t0 = D(a[2]);
            w.t1 = D(a[3]);
            w.r = new RectangleF(F(a[4]), F(a[5]), F(a[6]), F(a[7]));
            w.title = a.Count > 8 ? a[8] : a[1];
            w.max = a.Contains("max");
            w.dark = a.Contains("dark");
            W.wins.Add(w);
            if (W.fgId == null) W.fgId = w.id;
            break;
          }
        // the Claude app with its message box
        case "claude":
          {
            double ignore;
            if (double.TryParse(a[1], NumberStyles.Float, Inv, out ignore)) goto default;
            FakeWin w = new FakeWin();
            w.id = a[1];
            w.t0 = D(a[2]);
            w.t1 = D(a[3]);
            w.claude = w.dark = true;
            w.title = "Claude";
            if (a[4] == "max") w.max = true;
            else w.r = new RectangleF(F(a[4]), F(a[5]), F(a[6]), F(a[7]));
            if (a.Contains("light")) {
              w.light = true;
              w.dark = false;
            }
            W.wins.Add(w);
            if (W.fgId == null) W.fgId = w.id;
            break;
          }
        // where it is: from the middle, how wide, how high, how far above the bottom edge
        case "bar":
          {
            FakeWin w = W.wins.Find(delegate(FakeWin x) { return x.id == a[1]; });
            w.barDx = F(a[2]);
            w.barW = F(a[3]);
            w.barBot = F(a[5]);
            w.barTop = w.barBot + F(a[4]);
            if (a.Count > 6) w.barRad = F(a[6]);
            break;
          }
        case "barh":
          W.wins.Find(delegate(FakeWin x) { return x.id == a[1]; }).bars.Add(new double[] { D(a[2]), D(a[3]) });
          break;
        case "menu":
          W.wins.Find(delegate(FakeWin x) { return x.id == a[1]; }).menus.Add(new double[] { D(a[2]), D(a[3]),
              D(a[4]), D(a[5]) });
          break;
        case "nobar":
          W.wins.Find(delegate(FakeWin x) { return x.id == a[1]; }).noBar.Add(new double[] { D(a[2]), D(a[3]) });
          break;
        case "movewin":
          {
            FakeWin w = W.wins.Find(delegate(FakeWin x) { return x.id == a[1]; });
            w.moves.Add(new double[] { D(a[2]), D(a[3]), D(a[4]), D(a[5]), double.NaN, double.NaN });
            break;
          }
        case "front":
          W.fronts.Add(new object[] { D(a[2]), a[1], false });
          break;
        case "foreground":
          W.fgId = a[1];
          break;
        case "label":
          sc.labels.Add(new object[] { D(a[1]), D(a[2]), a[3] });
          break;
        case "cfg":
          sc.cfg = PetCfg.Parse("{" + line.Substring(4) + "}");
          break;
        case "grabnow":
          sc.allowGrabNow = true;
          break;
        // the new way: who, combo or self, how
        case "life":
          sc.life = a[1];
          break;
        case "trip":
          sc.who = int.Parse(a[1]);
          sc.why = a[2];
          sc.how = a[3];
          sc.face = sc.who == 2 ? "squint" : "tall";
          break;
        // one of his pixels below; how he left the place below: x v dir lean front vy
        case "decku":
          sc.deckU = F(a[1]);
          break;
        case "edge":
          sc.edge = Edge.Read(a.ToArray(), 1);
          break;
        case "from":
          sc.from = D(a[1]);
          break;
        case "clean":
          sc.clean = true;
          break;
        // a made-up film (clawd_pet_moviereal.cs)
        case "film":
        case "filmmove":
        case "filmpause":
        case "filmfull":
        case "filmlost":
        case "filmloud":
        case "filmtitle":
          W.FilmLine(a);
          break;
        // claude/music/bye/wave/force/cmd at time
        default:
          sc.cmds.Add(new object[] { D(a[1]), a[0], string.Join(" ", a.GetRange(2, a.Count - 2).ToArray()) });
          break;
      }
    }
    return sc;
  }

  // a made-up past for the offline scenes: none, new (day 1), day3, rich (day 9: a cottage, a shelf full of finds)
  public static Life MakeLife(string kind, DateTime d) {
    if (kind == "none") return null;
    Life l = new Life(null);
    if (kind == "new") {
      l.Tick(d);
      return l;
    }
    int days = kind == "rich" ? 9 : kind == "day2" ? 2 : 3;
    DateTime b = d.AddDays(1 - days);
    string[] f = { "marble", "sock", "greg", "cookie", "duck", "star", "cursor", "mushroom", "clover", "disc",
        "shell", "ball", "ufo", "gem", "boot" };
    int fi = 0;
    l.Tick(b);
    for (int i = 0; i < days; i++) {
      l.Tick(b.AddDays(i));
      if (i == days - 1) break;
      l.Note("throw", "", 420 + i * 130, 1 + i % 2);
      l.Note("pets", "", 3 + i, 1);
      if (i % 2 == 0) l.Note("pets", "", 3 + i, 2);
      l.Note("climb", "", 2 + i, 2 - i % 2);
      l.Note("done", "", 5 + i);
      if (i == 1) l.Note("visit", "", 1);
      if (i == 2) l.Note("late", "2 AM", 2);
      for (int k = 0; k < (kind == "rich" ? 2 : 3) && fi < f.Length; k++) {
        l.Find(f[fi]);
        l.Note("found", f[fi], 1, 1 + fi % 2);
        fi++;
      }
    }
    l.homeLevel = kind == "rich" ? 2 : 1;
    l.plant = kind == "rich" ? 5 : 2;
    l.planted = "x";
    l.watered = d.ToString("yyyy-MM-dd", Inv);
    l.homeX = 1500;
    l.joy = 0.5;
    l.bond = 0.6;
    l.mischief = 0.6;
    l.best["throw"] = 1200;
    l.best["height"] = 700;
    return l;
  }
  public static PetBrain MakeBrain(Scenario sc) {
    sc.W.t = -1;
    sc.W.Advance(-1);
    PetBrain b = new PetBrain(sc.W, sc.cfg, sc.x0, sc.bottom, sc.face, sc.hat, sc.W.t0 + sc.appear, sc.seed,
        MakeLife(sc.life, sc.W.Local));
    if (sc.deckU > 0) {
      b.deckU = sc.deckU;
      b.A.SizeNow(false);
      b.B.SizeNow(false);
    }
    if (sc.edge != null) {
      b.A.from = sc.edge;
      b.deckSees = true;
    }
    if (sc.allowGrabNow) b.DebugGrabNow();
    if (sc.who > 0) {
      b.v2 = true;
      b.why = sc.why;
      b.how = sc.how;
      b.PlanStay();
    }
    return b;
  }
  // apply the scenario's timed commands up to time t
  public static void Feed(Scenario sc, PetBrain b, double t, ref int ci, ref double lastPing, List<double[]> musics) {
    while (ci < sc.cmds.Count && (double)sc.cmds[ci][0] <= t) {
      object[] c = sc.cmds[ci++];
      string k = (string)c[1], v = (string)c[2];
      if (k == "godown") b.DebugDown(v);
      else if (k == "claude") b.Command("claude " + v);
      else if (k == "music") {
        string[] p = v.Split(' ');
        musics.Add(new double[] { (double)c[0], D(p[0]), D(p[1]) });
      } else if (k == "bye") b.Command("bye");
      else if (k == "wave") b.Command("wave");
      else if (k == "force") b.DebugForce(v);
      else if (k == "cmd") b.Command(v);
      else if (k == "at") {
        b.Command("debugx " + v);
      } else if (k == "visit") b.DebugB(F(v));
      else if (k == "stay") b.visitUntil = b.stayUntil = 1e18;
      else if (k == "home") {
        b.homeX = F(v);
        b.homeUp = true;
        b.homeNew = false;
        b.homeRise = 1;
      } else if (k == "panel") b.PanelOpen(v, false);
      else if (k == "hot") b.PanelHit(v);
      else if (k == "clickpet") b.UserClick(new PointF(b.A.Centre.x, b.A.Centre.y));
      else if (k == "homeclick") b.HomeClick();
      else if (k == "asks") b.Command("claude " + v);
      else if (k == "atpet") {
        string[] p = v.Split(' ');
        sc.W.curMoves.Add(new double[] { t, t + (p.Length > 2 ? D(p[2]) : 0), b.A.X + D(p[0]), b.A.FeetY() + D(p[1]),
            double.NaN, double.NaN });
      } else if (k == "wigglepet") {
        string[] p = v.Split(' ');
        sc.W.wiggles.Add(new double[] { t, t + D(p[0]), b.A.X, b.A.FeetY() - 20, D(p[1]) });
      }
    }
    if (t - lastPing > 2) {
      lastPing = t;
      b.Command("ping");
    }
    // [t0, t1, bpm]: a locked beat clock like the host sends
    foreach (double[] m in musics)
      if (t >= m[0] && t < m[1]) {
        double P = 60 / m[2];
        while (P < 0.36) P *= 2;
        double since = t - m[0];
        long n = (long)Math.Floor(since / P);
        double anchor = sc.W.t0 + m[0] + n * P;
        b.Command(string.Format(Inv, "beat 1 1 {0:0.0000} {1:0.000} {2} 0.8 0.5 0.3", P, anchor, n));
      }
  }

  // every picture drawn where its window would be, cut off at that window's edges (so a picture that is too small shows up here)
  static Bitmap tmp;
  public static void Paint(Graphics g, PetBrain b) {
    foreach (Layer l in b.Layers) {
      if (l.alpha >= 255) {
        GraphicsState st = g.Save();
        g.SetClip(l.r, CombineMode.Intersect);
        l.draw(g);
        g.Restore(st);
        continue;
      }
      if (tmp == null || tmp.Width < l.r.Width || tmp.Height < l.r.Height)
        tmp = new Bitmap(l.r.Width + 32, l.r.Height + 32, PixelFormat.Format32bppPArgb);
      using (Graphics q = Graphics.FromImage(tmp)) {
        q.Clear(Color.Transparent);
        q.TranslateTransform(-l.r.X, -l.r.Y);
        l.draw(q);
      }
      using (ImageAttributes ia = new ImageAttributes()) {
        ColorMatrix m = new ColorMatrix();
        m.Matrix33 = l.alpha / 255f;
        ia.SetColorMatrix(m);
        g.DrawImage(tmp, l.r, 0, 0, l.r.Width, l.r.Height, GraphicsUnit.Pixel, ia);
      }
    }
  }
  static void Dump(string scenarioPath) {
    Scenario sc = Parse(Files.ReadScene(scenarioPath));
    string outDir = Files.SceneFolder(Path.GetFileNameWithoutExtension(scenarioPath));
    PetBrain b = MakeBrain(sc);
    FakeWorld W = sc.W;
    float z0 = sc.cam == "fixed" ? sc.camScale : sc.zoom;
    int fw = (int)(sc.camR.Width * z0), fh = (int)(sc.camR.Height * z0);
    Bitmap frame = new Bitmap(fw, fh, PixelFormat.Format32bppArgb);
    // the camera goes over to the other monitor with him
    int ci = 0;
    double lastPing = -9;
    List<double[]> musics = new List<double[]>();
    double step = 1.0 / 120, t = -0.5;
    int n = 0;
    double nextFrame = sc.from;
    float camX = b.A.X, camY = b.groundY;
    double ms = 0;
    int steps = 0;
    List<string> way = new List<string>();
    Rectangle seen = W.scr;
    while (t < sc.end) {
      t += step;
      W.Advance(t);
      Feed(sc, b, t, ref ci, ref lastPing, musics);
      Stopwatch sw = Stopwatch.StartNew();
      b.Step(W.Now, (float)step);
      ms += sw.Elapsed.TotalMilliseconds;
      steps++;
      while (b.Out.Count > 0) b.Trace.Add(t.ToString("0.00", Inv) + " OUT " + b.Out.Dequeue());
      if (b.Done) break;
      float tx = b.A.X, ty = b.A.surf == "none" ? b.groundY : b.A.Y - 40;
      if (sc.cam == "lock") {
        camX = tx;
        camY = ty + 40 + sc.camR.Height * 0.04f;
      }
      if (sc.cam == "both" && b.B.surf != "none") tx = (b.A.X + b.B.X) / 2;
      Rectangle S = b.A.mon == null || b.A.surf == "none" ? W.scr : b.A.mon.All.scr;
      if (n == 0 || S != seen) {
        camX = tx;
        camY = ty;
        seen = S;
      }
      camX += (tx - camX) * 0.03f;
      camY += (ty - camY) * 0.03f;
      if (t + 1e-9 < nextFrame) continue;
      nextFrame += 1 / sc.fps;
      RectangleF cr = sc.cam != "fixed" ? new RectangleF(Math.Max(S.Left,
          Math.Min(S.Right - sc.camR.Width, camX - sc.camR.Width / 2f)),
          Math.Max(S.Top, Math.Min(S.Bottom - sc.camR.Height, camY - sc.camR.Height * 0.62f)), sc.camR.Width,
          sc.camR.Height) : sc.camR;
      if (sc.cam != "fixed" && b.A.OnSurf && cr.Bottom < b.A.Y + 3) cr.Y = b.A.Y + 3 - cr.Height;
      if (sc.cam == "on")
        cr = new RectangleF((float)Math.Round(b.A.Centre.x - sc.camR.Width / 2),
            (float)Math.Round(b.A.Centre.y - sc.camR.Height * 0.55f), sc.camR.Width, sc.camR.Height);
      if (z0 == 1 || z0 == Math.Round(z0)) {
        cr.X = (float)Math.Round(cr.X);
        cr.Y = (float)Math.Round(cr.Y);
      }
      using (Graphics g = Graphics.FromImage(frame)) {
        g.ResetTransform();
        g.Clear(Color.Black);
        g.ScaleTransform(z0, z0);
        g.TranslateTransform(-cr.X, -cr.Y);
        Desk.Draw(g, W, t, cr);
        if (!b.Hidden) Paint(g, b);
        Desk.Veil(g, W);
        Desk.Cursor(g, W.cur, W.Buttons());
        g.ResetTransform();
        string lab = "";
        foreach (object[] l in sc.labels) if (t >= (double)l[0] && t < (double)l[1]) lab = (string)l[2];
        if (!sc.clean)
          Desk.Caption(g, string.Format(Inv, "{0}  t={1:0.0}s  {2}{4}  {3}", sc.title, t, b.duo != null ? b.duo
              : b.A.act != null ? b.A.act.name : "-", lab, b.duo == null && b.B.act != null ? " / " + b.B.act.name
              : ""), fw);
      }
      Files.SavePicture(Path.Combine(outDir, "f" + n.ToString("00000") + ".png"), frame);
      n++;
      way.Add(string.Format(Inv, "{0:0.0000} {1:0.00} {2:0.00} {3} {4:0.00} {5:0.00} {6}", t, b.A.Centre.x,
          b.A.Centre.y, b.A.surf, b.B.Centre.x, b.B.Centre.y, b.B.surf));
    }
    // when, and where the two of them were in each picture
    Files.Write(Path.Combine(outDir, "trace.txt"), string.Join("\r\n", b.Trace.ToArray()));
    Files.Write(Path.Combine(outDir, "path.txt"), string.Join("\r\n", way.ToArray()));
    Console.WriteLine(n + " pictures in " + outDir);
  }
}

// draws the fake desktop for previews: wallpaper, taskbar, windows, caret, cursor
static class Desk {
  static readonly Font title = new Font("Segoe UI", 9f), cap = new Font("Consolas", 10f, FontStyle.Bold), body =
      new Font("Consolas", 9f);
  // a screenshot is being taken
  public static void Veil(Graphics g, FakeWorld W) {
    foreach (Rectangle r in new Rectangle[] { W.scr, W.scr2 })
      if (r.Width > 0 && (W.Front(r) == 1 || W.Front(r) == 2))
        using (SolidBrush b = new SolidBrush(Color.FromArgb(110, 0, 0, 0))) g.FillRectangle(b, r);
  }
  public static void Draw(Graphics g, FakeWorld W, double t, RectangleF cr) {
    g.SmoothingMode = SmoothingMode.None;
    if (W.FilmFull) {
      W.DrawFilm(g);
      return;
    }
    if (W.Front(W.scr) == 3) {
      using (LinearGradientBrush lb = new LinearGradientBrush(new PointF(0, W.scr.Top), new PointF(0, W.scr.Bottom),
          Color.FromArgb(18, 60, 120), Color.FromArgb(30, 110, 60)))
        g.FillRectangle(lb, W.scr);
      using (Font f = new Font("Segoe UI", 28f, FontStyle.Bold))
        g.DrawString("A GAME, FULL SCREEN", f, Brushes.White, W.scr.Left + 300, W.scr.Top + 400);
      return;
    }
    using (LinearGradientBrush lb = new LinearGradientBrush(new PointF(0, W.scr.Top), new PointF(0, W.scr.Bottom),
        Color.FromArgb(28, 34, 52), Color.FromArgb(52, 58, 84)))
      g.FillRectangle(lb, W.scr);
    // wallpaper dots, to see motion against
    using (SolidBrush b = new SolidBrush(Color.FromArgb(70, 120, 140, 200)))
      for (int i = 0; i < 9; i++)
        g.FillEllipse(b, W.scr.Left + 200 + i * 190, W.scr.Top + 150 + (i % 3) * 230, 90, 90);
    // the other monitor: a little greener, with its own bar at the left
    if (W.scr2.Width > 0) {
      using (LinearGradientBrush lb = new LinearGradientBrush(new PointF(0, W.scr2.Top),
          new PointF(0, W.scr2.Bottom), Color.FromArgb(26, 44, 50), Color.FromArgb(46, 74, 78)))
        g.FillRectangle(lb, W.scr2);
      using (SolidBrush b = new SolidBrush(Color.FromArgb(60, 120, 200, 180)))
        for (int i = 0; i * 190 + 290 < W.scr2.Width; i++)
          g.FillEllipse(b, W.scr2.Left + 200 + i * 190, W.scr2.Top + 150 + (i % 3) * 230, 90, 90);
      if (W.work2.Left > W.scr2.Left)
        using (SolidBrush b = new SolidBrush(Color.FromArgb(22, 22, 28)))
          g.FillRectangle(b, W.scr2.Left, W.scr2.Top, W.work2.Left - W.scr2.Left, W.scr2.Height);
    }
    W.DrawFilm(g);
    if (W.work.Left > W.scr.Left)
      using (SolidBrush b = new SolidBrush(Color.FromArgb(22, 22, 28)))
        g.FillRectangle(b, W.scr.Left, W.scr.Top, W.work.Left - W.scr.Left, W.scr.Height);
    if (W.work.Bottom < W.scr.Bottom)
      using (SolidBrush b = new SolidBrush(Color.FromArgb(22, 22, 28)))
        g.FillRectangle(b, W.scr.Left, W.work.Bottom, W.scr.Width, W.scr.Bottom - W.work.Bottom);
    for (int i = W.wins.Count - 1; i >= 0; i--) {
      FakeWin w = W.wins[i];
      if (t < w.t0 || t >= w.t1) continue;
      RectangleF r = w.max ? new RectangleF(W.work.Left, W.work.Top, W.work.Width, W.work.Height) : w.r;
      using (SolidBrush b = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
        g.FillRectangle(b, r.X + 6, r.Y + 8, r.Width, r.Height);
      if (w.claude) {
        ClaudeLook k = new ClaudeLook();
        k.light = w.light;
        k.seed = 3;
        k.t = t;
        bool has = w.HasBar(t);
        RectangleF bx = has ? W.SpotNow(w).In(r) : RectangleF.Empty;
        k.lines = W.Typed(t) ? Math.Max(1, (int)((bx.Height - 17) / 20)) : 0;
        if (!has) k.page = "words";
        List<float[]> ms = new List<float[]>();
        foreach (double[] m in w.menus) if (t >= m[0] && t < m[1]) ms.Add(new float[] { (float)m[2], (float)m[3] });
        FakeClaude.Draw(g, r, bx, w.barRad, k, ms);
        continue;
      }
      using (SolidBrush b = new SolidBrush(w.dark ? Color.FromArgb(30, 31, 36) : Color.FromArgb(246, 246, 248)))
        g.FillRectangle(b, r);
      using (SolidBrush b = new SolidBrush(w.dark ? Color.FromArgb(44, 46, 54) : Color.White))
        g.FillRectangle(b, r.X, r.Y, r.Width, 31);
      using (Pen p = new Pen(Color.FromArgb(90, 90, 100))) g.DrawRectangle(p, r.X, r.Y, r.Width - 1, r.Height - 1);
      using (SolidBrush b = new SolidBrush(w.dark ? Color.FromArgb(220, 220, 225) : Color.FromArgb(40, 40, 40))) {
        g.DrawString(w.title, title, b, r.X + 10, r.Y + 7);
        g.DrawString("—      ☐      ✕", title, b, r.Right - 120, r.Y + 7);
        for (int ln = 0; ln < (int)((r.Height - 50) / 18) && ln < 30; ln++) {
          string txt = "  " + new string('~', 6 + (ln * 37 % 41));
          g.DrawString(txt, body, b, r.X + 12, r.Y + 44 + ln * 18);
        }
      }
    }
    RectangleF c;
    if (W.Caret(out c) && (t * 2) % 1 < 0.6)
      using (SolidBrush b = new SolidBrush(Color.FromArgb(30, 30, 30))) g.FillRectangle(b, c.X, c.Y, 2, c.Height);
  }
  public static void Cursor(Graphics g, PointF p, bool down) {
    PointF[] a = { new PointF(0, 0), new PointF(0, 17), new PointF(4, 13), new PointF(7, 20), new PointF(10, 19),
        new PointF(7, 12), new PointF(12, 12) };
    for (int i = 0; i < a.Length; i++) a[i] = new PointF(p.X + a[i].X, p.Y + a[i].Y);
    g.SmoothingMode = SmoothingMode.AntiAlias;
    g.FillPolygon(down ? Brushes.Yellow : Brushes.White, a);
    g.DrawPolygon(Pens.Black, a);
  }
  public static void Caption(Graphics g, string s, int w) {
    using (SolidBrush b = new SolidBrush(Color.FromArgb(170, 0, 0, 0))) g.FillRectangle(b, 0, 0, w, 20);
    g.DrawString(s, cap, Brushes.White, 4, 2);
  }
}
