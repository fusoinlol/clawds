// Clawd the desktop pet: the brain. Clawd 1 comes over the bottom edge onto the monitor and
// lives there: it has a small home, a mood, a memory (clawd_pet_life.cs), and Clawd 2 can climb up a rope to visit. This
// file senses the desktop, keeps the rules, decides what each Clawd does next, and lists the pictures to show
// (Layers). The body is in clawd_pet_body.cs, what
// they do in clawd_pet_acts.cs, home and panel in clawd_pet_home.cs, windows and offline tests in clawd_pet_host.cs.
// Everything it senses comes through IWorld, so the same brain runs on the real desktop and in offline scenarios.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

// the data folder, settings.json (written with the defaults the first time the pet comes out; re-read while it runs)
partial class PetCfg {
  public float sizeMm = 6.6f, bigMm = 13, grabEveryMinMin = 25, grabEveryMaxMin = 60, sleepAfterSec = 150,
      eventMinutes = 5;
  // what is off here stays off until somebody switches it on
  public bool grabCursor = false, grabPet = true, chaseCursor = true, climbWindows = true, chatBar = false,
      readTyping = false, hideFullscreen = false, talk = true, home = false, visits = true, comeBack = true, alone =
      true, farScreens = true, movies = false, videoTitles = false, flashPicture = false, callCheck = false, dance =
      true;
  public long stamp;
  static readonly string[] BOOLS = { "talk", "grabCursor", "chaseCursor", "climbWindows", "chatBar", "readTyping",
      "grabPet", "home", "visits", "alone", "comeBack", "hideForFullscreen", "farScreens", "movies", "videoTitles",
      "flashPicture", "callCheck", "dance" };
  public static string Dir { get { return Place.Data; } }
  public static string FilePath { get { return Path.Combine(Dir, "settings.json"); } }
  public bool Get(string k) {
    switch (k) {
      case "talk":
        return talk;
      case "grabCursor":
        return grabCursor;
      case "chaseCursor":
        return chaseCursor;
      case "climbWindows":
        return climbWindows;
      case "chatBar":
        return chatBar;
      case "readTyping":
        return readTyping;
      case "grabPet":
        return grabPet;
      case "home":
        return home;
      case "visits":
        return visits;
      case "comeBack":
        return comeBack;
      case "alone":
        return alone;
      case "farScreens":
        return farScreens;
      case "movies":
        return movies;
      case "videoTitles":
        return videoTitles;
      case "flashPicture":
        return flashPicture;
      case "callCheck":
        return callCheck;
      case "dance":
        return dance;
      default:
        return hideFullscreen;
    }
  }
  public void Set(string k, bool v) {
    switch (k) {
      case "talk":
        talk = v;
        break;
      case "grabCursor":
        grabCursor = v;
        break;
      case "chaseCursor":
        chaseCursor = v;
        break;
      case "climbWindows":
        climbWindows = v;
        break;
      case "chatBar":
        chatBar = v;
        break;
      case "readTyping":
        readTyping = v;
        break;
      case "grabPet":
        grabPet = v;
        break;
      case "home":
        home = v;
        break;
      case "visits":
        visits = v;
        break;
      case "comeBack":
        comeBack = v;
        break;
      case "alone":
        alone = v;
        break;
      case "farScreens":
        farScreens = v;
        break;
      case "movies":
        movies = v;
        break;
      case "videoTitles":
        videoTitles = v;
        break;
      case "flashPicture":
        flashPicture = v;
        break;
      case "callCheck":
        callCheck = v;
        break;
      case "dance":
        dance = v;
        break;
      case "hideForFullscreen":
        hideFullscreen = v;
        break;
    }
  }
  public string Json() {
    CultureInfo c = CultureInfo.InvariantCulture;
    string r = "{\n  \"sizeMm\": " + sizeMm.ToString("0.##", c) + ",\n  \"bigMm\": " + bigMm.ToString("0.##", c) +
        ",\n  \"name1\": \"" + name1 + "\",\n  \"name2\": \"" + name2 + "\",\n  \"owner\": \"" + owner +
        "\",\n  \"toyBoxKey\": \"" + toyKey + "\",\n  \"monitor\": " + monitor.ToString(c) + ",\n";
    foreach (string b in BOOLS) r += "  \"" + b + "\": " + (Get(b) ? "true" : "false") + ",\n";
    return r + "  \"grabEveryMinMin\": " + grabEveryMinMin.ToString("0.#", c) + ",\n  \"grabEveryMaxMin\": " +
        grabEveryMaxMin.ToString("0.#", c) + ",\n  \"sleepAfterSec\": " + sleepAfterSec.ToString("0", c) +
        ",\n  \"eventMinutes\": " + eventMinutes.ToString("0.#", c) +
        ",\n  \"_help\": \"The same switches are in the menu of the Clawd next to the clock. owner = your name, the way they say it (empty: they do without). toyBoxKey = the keys that open the toy box, for example Ctrl+Alt+F8 (empty: none). monitor = the screen they come up on, -1 = the main one. These are off until you switch them on: readTyping = they notice THAT you type, never what. movies = they look for a YouTube video in your browser and watch along. videoTitles = they may also read the title of that video (only in memory). chatBar = they look for the message box of the Claude app and sit on it. flashPicture = the big green toy may take one still picture of the screen for its flash (only in memory, wiped after seconds). callCheck = the big green toy waits while a microphone or camera is in use. grabCursor = they may (rarely, gently) take the mouse; grabEvery... = minutes between. dance = they listen to the beat of what the PC plays (nothing is recorded). name1, name2 = what they are called (the tall-eyed one, the squinting one). sizeMm = how wide a Clawd is in millimetres when it comes up or goes home. bigMm = how wide it is once it has grown on the screen. eventMinutes = minutes from one big thing (a game, a trip, something with a prop) to the next; small things are free. alone = one of them may come up by itself now and then. hideForFullscreen = out of sight while a game or a film is full screen; off, they sit at the edge of it. farScreens = the monitors stand far apart: each is a room of its own, going to the other one is a trip.\"\n}\n";
  }
  public static PetCfg Parse(string t) {
    PetCfg c = new PetCfg();
    c.ReadNames(t);
    c.monitor = (int)Num(t, "monitor", -1);
    c.sizeMm = Math.Max(4, Math.Min(40, Num(t, "sizeMm", c.sizeMm)));
    c.bigMm = Math.Max(c.sizeMm, Math.Min(40, Num(t, "bigMm", c.bigMm)));
    c.grabEveryMinMin = Math.Max(1, Num(t, "grabEveryMinMin", c.grabEveryMinMin));
    c.grabEveryMaxMin = Math.Max(c.grabEveryMinMin, Num(t, "grabEveryMaxMin", c.grabEveryMaxMin));
    c.sleepAfterSec = Math.Max(20, Num(t, "sleepAfterSec", c.sleepAfterSec));
    c.eventMinutes = Math.Max(0.5f, Math.Min(240, Num(t, "eventMinutes", c.eventMinutes)));
    foreach (string b in BOOLS) c.Set(b, Bool(t, b, c.Get(b)));
    return c;
  }
  // a crash can leave the file empty or full of zeros: then the copy next to it is taken and the file is written
  // again. What somebody typed into it is never written over
  static bool Whole(string t) {
    if (t.IndexOf('\0') >= 0 || t.IndexOf('}') < 0) return false;
    if (t.IndexOf("\"sizeMm\"") >= 0 || t.IndexOf("\"bigMm\"") >= 0 || t.IndexOf("\"eventMinutes\"") >= 0)
      return true;
    foreach (string b in BOOLS) if (t.IndexOf("\"" + b + "\"") >= 0) return true;
    return false;
  }
  static bool Dead(string f) {
    try {
      if (!Files.Exists(f)) return true;
      string t = Files.Read(f);
      return t.Trim() == "" || t.IndexOf('\0') >= 0;
    } catch {
      return false;
    }
  }
  public static PetCfg Load() {
    try {
      string f = FilePath, src;
      bool shut, any = false;
      foreach (string x in Safe.Copies(f)) if (Files.Exists(x)) any = true;
      if (!any) Safe.Write(f, new PetCfg().Json());
      string t = Safe.Read(f, Whole, out src, out shut);
      if (t != null && src != f && Dead(f)) {
        Safe.Write(f, t);
        src = f;
      }
      if (src == f) Safe.Twin(f, t);
      PetCfg c = t == null ? new PetCfg() : Parse(t);
      c.stamp = Files.ChangedAt(f);
      return c;
    } catch {
      return new PetCfg();
    }
  }
  public void Save() {
    try {
      string t = Json();
      Safe.Write(FilePath, t);
      Safe.Twin(FilePath, t);
      stamp = Files.ChangedAt(FilePath);
    } catch {
    }
  }
  static float Num(string s, string key, float def) {
    Match m = Regex.Match(s, "\"" + key + "\"\\s*:\\s*(-?[0-9.]+)");
    float v;
    return m.Success && float.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out v)
        ? v : def;
  }
  static bool Bool(string s, string key, bool def) {
    Match m = Regex.Match(s, "\"" + key + "\"\\s*:\\s*(true|false)");
    return m.Success ? m.Groups[1].Value == "true" : def;
  }
}

// one monitor: its edges, how big a Clawd is on it, and the ground he walks on
// mm = width of one pixel
class MonInfo {
  public Rectangle scr, work;
  public float mm;
  public bool main;
}
class Mon {
  public Rectangle scr, work;
  public float u, s, ground, mm;
  public int e, id;
  Mon all;
  float lo, hi;
  public float Min { get { return Small ? lo : work.Left + 10 * u; } }
  public float Max { get { return Small ? hi : work.Right - 10 * u; } }
  // a part of its floor: the same monitor, only the walls stand nearer (for something big beside the chat box, clawd_pet_bar.cs)
  public Mon Part(float l, float r) {
    Mon m = (Mon)All.MemberwiseClone();
    m.all = All;
    m.lo = l;
    m.hi = r;
    return m;
  }
  public Mon All { get { return Small ? all : this; } }
  public bool Small { get { return (object)all != null; } }
  public static bool operator ==(Mon a, Mon b) {
    return (object)a == null || (object)b == null ? (object)a == (object)b : (object)a.All == (object)b.All;
  }
  public static bool operator !=(Mon a, Mon b) { return !(a == b); }
  public override bool Equals(object o) { return this == (o as Mon); }
  public override int GetHashCode() { return id; }
  public Mon(int id, MonInfo m, float sizeMm, float bottom) {
    this.id = id;
    scr = m.scr;
    work = m.work;
    mm = m.mm > 0.05f && m.mm < 1.5f ? m.mm : 0.2766f;
    u = sizeMm / 18 / mm;
    s = u / 3;
    e = Math.Max(1, (int)Math.Round(u / 1.34f));
    ground = Math.Min(work.Bottom, scr.Bottom - bottom);
  }
}
// claude = the Claude app; bar = the message box in it (clawd_pet_bar.cs), own = the window it is in, rad = its round
// corners; soft = something of Windows that comes and goes (Alt+Tab, the little pictures over the taskbar): nothing
// stands on it and it takes nobody's ledge away (Veils.Sort)
class PetWin {
  public IntPtr h;
  public RectangleF r;
  public bool max, perchable;
  public string title, cls;
  public bool claude, bar, soft;
  public IntPtr own;
  public float rad;
  public List<float[]> clear, shut;
}
// spans = its places on this screen; raw = the same to the very ends; whole = its whole top edge, in one piece from
// screen to screen (clawd_pet_hold.cs)
class Plat {
  public Mon mon;
  public PetWin w;
  public List<float[]> spans = new List<float[]>(), raw, whole;
}

// everything the pet can sense or do to the desktop
interface IWorld {
  // epoch seconds
  double Now { get; }
  // local clock (night, holidays)
  DateTime Local { get; }
  // main = the one the place below the screen stands under
  List<MonInfo> Monitors();
  PointF Cursor();
  // any mouse button held right now
  bool Buttons();
  // left button went down since the last call
  bool LeftClicked();
  // it is down now
  bool LeftDown();
  // the mouse pointer can be seen (a game may hide it)
  bool Pointer();
  // seconds since the last keyboard/mouse input
  double IdleSec();
  // something has been playing for some seconds now (music, a film, a call). Only how loud, never what
  bool Sounding();
  // count key presses from now on, or stop. false = it cannot
  bool Listen(bool on);
  // new key presses on a real keyboard since the last call, never which ones
  int Keys();
  // a key was held down long enough to repeat (games, scrolling with the arrows: not writing)
  bool KeyHeld();
  // which program a window belongs to, never its title
  string Program(IntPtr h);
  // what lies over that monitor: 0 nothing, 1 a window nobody knows, 2 the veil of a screenshot tool or of Windows, 3 a game (clawd_pet_still.cs)
  int Front(Rectangle scr);
  // the text caret, if the focused app shows one
  bool Caret(out RectangleF r);
  bool Foreground(out IntPtr h, out RectangleF r);
  // visible top-level windows on this monitor, front to back
  List<PetWin> Windows();
  // gone = closed, minimised, maximised or hidden
  bool WinRect(IntPtr h, out RectangleF r, out bool gone);
  // look for the message box of the Claude app this often (0 = not at all, -1 = not now, it is where it was); own = where his pictures are
  void Eye(int ms, List<Rectangle> own, int body, int wide);
  void SetCursor(float x, float y);
}

class Session {
  public string name, state;
  public double at;
}
// prio: 0 = idling, 1 = playing, 2 = busy (a call can wait), 3 = locked
class Act {
  public string name;
  public double t0;
  public int prio;
  public bool forced;
}
// raw: the picture is there already, row by row, as wide and as high as r (the big one, toy box)
class Layer {
  public string id, key;
  public int alpha = 255;
  public bool panel;
  public Rectangle r;
  public bool hit;
  public Action<Graphics> draw;
  public int[] raw;
}

partial class Buddy {
  public Act act;
  public readonly Co co = new Co();
  public bool Is(string n) { return act != null && act.name == n; }
  public void Do(string name, int prio, IEnumerator e) {
    float[] low = PetBrain.KeepsSeat(name) ? Seated() : null;
    Abort();
    SeatedAs(low);
    standby = false;
    if (mon.Small && PetBrain.Whole(name)) Stage(mon.All);
    act = new Act();
    act.name = name;
    act.t0 = K.tNow;
    act.prio = prio;
    driftX = driftY = 0;
    missed = 0;
    K.Used(name + (id == 2 ? "2" : ""));
    Log("act " + name);
    co.Start(e);
  }
  public void Abort() {
    co.Stop();
    act = null;
    cut = null;
    away = crossing = false;
    P.Reset();
    K.LetGoOfCursor(this, "stopped");
    RopeLet(false);
    footOn = null;
    aim = IntPtr.Zero;
    szTo = float.NaN;
    scripted = losing = false;
    clutch = null;
    chute = false;
    backwards = freeX = false;
    goalX = float.NaN;
    roll = float.NaN;
    tap = 0;
    climbPull = 0;
    danceSync = 0;
    ball = ball && surf == "air";
    rolling = false;
    clipL = -1e9f;
    clipR = 1e9f;
    tumble = tumble && surf == "air";
    if (surf == "wall") {
      surf = "air";
      VX = VY = 0;
      fallFrom = Y;
      airSince = K.tNow;
      skipH = winH;
      skipAt = K.tNow;
      winH = IntPtr.Zero;
    }
  }
  // "surf" says it can be interrupted without looking broken: standing on something, not mid-climb or mid-air
  public bool Calm { get { return OnSurf && !scripted && !tumble && (act == null || act.prio < 2); } }
  public bool Low { get { return OnSurf && !scripted && !tumble && cut == null && (act == null || act.prio == 0); } }
}

partial class PetBrain {
  public readonly IWorld W;
  public PetCfg C;
  public readonly Random rnd;
  public readonly Life Life;
  public bool LifeOn { get { return Life != null; } }
  // H = home: the monitor above the place below the screen
  public readonly List<Mon> mons = new List<Mon>();
  public Mon H;
  // always those of the one whose turn it is
  public float u { get { return cb.u; } }
  public float s { get { return cb.s; } }
  public int e { get { return cb.e; } }
  public Rectangle scr { get { return cb.mon.scr; } }
  public Rectangle work { get { return cb.mon.work; } }
  public float groundY { get { return cb.mon.ground; } }
  public float X0, bezelY;
  float monX, monBottom;
  double monsAt;
  public readonly string faceA, faceB;
  string baseHat;
  public Buddy A, B;
  public double tNow;
  public float dtNow;
  public double appearAt;
  double lastSave;
  // outputs
  public bool Hidden, Done, Fast = true, Sleeping;
  public readonly Queue<string> Out = new Queue<string>();
  public readonly List<string> Trace = new List<string>();
  public bool TraceOn = true;
  public readonly List<Layer> Layers = new List<Layer>();
  public int grabs, pounces, falls, hides, climbs, ropes, visits;
  public bool holdingCursor;
  Buddy holder;
  // senses
  public PointF cur, curPrev;
  public float curSpeed;
  public double curMovedAt = -99, curStillSince;
  readonly List<double> keyTimes = new List<double>();
  public double lastKeyAt = -99, busyAt = -99, heldKeyAt = -99, keyRunAt = -99;
  public List<PetWin> wins = new List<PetWin>();
  double winsAt = -9;
  double hiddenAt;
  public List<Plat> plats = new List<Plat>();
  public int working, asks, dones;
  public double askAt = -99, doneAt = -99, lastHeard;
  double nudgeAt = 1e18;
  int nudges;
  public readonly List<Session> sessions = new List<Session>();
  public double usage = -1, usageReset;
  public string wx = "clear";
  public double temp = double.NaN;
  public double beatRecv = -99, beatP = 0.6, beatAnchor;
  public long beatN0;
  public float beatEnv, beatHype, beatConf;
  public bool beatOn, beatLocked;
  double nextGrabAt;
  public bool leaving;
  public double eta = -1;
  bool etaSent;
  public double waveReqAt = -99, knockAt = -99;
  double caretSeenAt = -99;
  public RectangleF caret;
  public bool hasCaret;
  double caretGoodAt = -99;
  PointF lastSet;
  bool setPending;
  double idleWas, idleLast;
  // cb = whose turn it is right now (effects belong to a Clawd's picture)
  public readonly List<PFx> fx = new List<PFx>();
  Buddy cb;
  readonly Dictionary<string, double> cd = new Dictionary<string, double>();

  public PetBrain(IWorld w, PetCfg cfg, float monX, float monBottom, string face, string hat, double appearAt,
      int seed, Life life) {
    rndSeed = seed;
    Box = new ToyBox(this);
    W = Box.Wrap(w);
    C = cfg;
    uint hs = (uint)seed * 2654435761u;
    hs ^= hs >> 15;
    hs *= 2246822519u;
    hs ^= hs >> 13;
    rnd = new Random((int)(hs & 0x7FFFFFFF));
    for (int i = 0; i < 64; i++) rnd.Next();
    Life = life;
    this.appearAt = appearAt;
    faceA = face == "squint" ? "squint" : "tall";
    faceB = faceA == "tall" ? "squint" : "tall";
    baseHat = hat == "none" || hat == "" ? null : hat;
    tNow = w.Now;
    this.monX = monX;
    this.monBottom = monBottom;
    ReadMons();
    A = new Buddy(this, 1, rnd.Next());
    B = new Buddy(this, 2, rnd.Next());
    A.face = faceA;
    B.face = faceB;
    A.who = faceA == "tall" ? 1 : 2;
    B.who = 3 - A.who;
    cb = A;
    HatInit(A, baseHat);
    AtSpot = OwnSpot;
    double now = w.Now;
    nextGrabAt = now + Rnd(10, 18) * 60;
    lastHeard = now;
    idleLast = 0;
    HomeInit();
    if (LifeOn) {
      nextGrabAt = Math.Max(nextGrabAt, Math.Min(Life.Get("nextGrab"), now + 7200));
      Life.Tick(w.Local);
      Life.wasOut = true;
      Life.lastSeen = now;
    }
    A.SizeNow(false);
    B.SizeNow(false);
    A.PlaceAt(X0, bezelY + 40 * u, "none");
    A.Do("arrive", 3, A.Arrive());
  }
  // the monitors: read now and then, so a changed one never leaves anybody lost
  RectangleF desk;
  string monKey = "";
  void ReadMons() {
    monsAt = tNow;
    List<MonInfo> l = W.Monitors();
    if (l.Count == 0) return;
    string k = C.sizeMm.ToString(CultureInfo.InvariantCulture) + "/" + C.bigMm.ToString(CultureInfo.InvariantCulture);
    foreach (MonInfo m in l) k += "|" + m.scr + m.work + m.mm + m.main;
    if (k == monKey) return;
    bool first = monKey == "";
    monKey = k;
    mons.Clear();
    H = null;
    desk = RectangleF.Empty;
    for (int i = 0; i < l.Count; i++) {
      Mon m = new Mon(i, l[i], Math.Max(C.sizeMm, C.bigMm), l[i].main ? monBottom : 0);
      mons.Add(m);
      if (l[i].main && H == null) H = m;
      desk = desk.IsEmpty ? (RectangleF)m.scr : RectangleF.Union(desk, m.scr);
    }
    if (H == null) H = mons[0];
    X0 = monX < 0 ? H.scr.Left + H.scr.Width / 2f : H.scr.Left + Math.Min(H.scr.Width - 10, monX);
    bezelY = H.scr.Bottom - monBottom;
    if (first) return;
    Log("monitors changed");
    PanelClose();
    winsAt = -9;
    foreach (Buddy b in new Buddy[] { A, B }) {
      cb = b;
      Mon m = MonAt(b.X, b.Y - 8 * b.u);
      b.SetMon(m);
      if (b.Out && b.surf != "held" && b.surf != "inside" && !b.Is("arrive") && !b.Is("leave")) {
        b.Abort();
        if (b.OnSurf || b.X < m.scr.Left || b.X > m.scr.Right) b.PlaceAt(Cl(b.X, m.Min, m.Max), m.ground, "ground");
      }
    }
    if (A.OnSurf && B.OnSurf && A.surf == B.surf && A.mon == B.mon && Math.Abs(A.X - B.X) < 24 * A.u) {
      float g = 26 * B.u;
      B.X = B.X >= A.X && A.X + g <= B.mon.Max || A.X - g < B.mon.Min ? A.X + g : A.X - g;
    }
    cb = A;
    HomeFit();
  }
  public Mon MonAt(float x, float y) {
    Mon best = H;
    float bd = 1e18f;
    foreach (Mon m in mons) {
      float dx = Math.Max(0, Math.Max(m.scr.Left - x, x - m.scr.Right)), dy =
          Math.Max(0, Math.Max(m.scr.Top - y, y - m.scr.Bottom)), d = dx * dx + dy * dy;
      if (d < bd) {
        bd = d;
        best = m;
      }
    }
    return best;
  }
  // the monitor joined to this one on that side at that height, or null when there is a real edge
  public Mon Beside(Mon m, int side, float y) {
    if (C.farScreens) return null;
    foreach (Mon o in mons)
      if (o != m && Math.Abs(side < 0 ? o.scr.Right - m.scr.Left : o.scr.Left - m.scr.Right) <= 2 && y > o.scr.Top
          && y < o.ground)
        return o;
    return null;
  }
  public Mon Above(Mon m, float x) {
    if (C.farScreens) return null;
    foreach (Mon o in mons)
      if (o != m && Math.Abs(o.scr.Bottom - m.scr.Top) <= 2 && x > o.scr.Left && x < o.scr.Right) return o;
    return null;
  }
  public float Rnd(double a, double b) { return (float)(a + rnd.NextDouble() * (b - a)); }
  public bool Chance(double p) { return rnd.NextDouble() < p; }
  static float Cl(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
  public void Log(string m) {
    if (TraceOn && Trace.Count < 40000) Trace.Add(tNow.ToString("0.00", CultureInfo.InvariantCulture) + " " + m);
  }
  public float GroundMin() { return cb.mon.Small ? cb.mon.Min : work.Left + 10 * u; }
  public float GroundMax() { return cb.mon.Small ? cb.mon.Max : work.Right - 10 * u; }
  public int Hour { get { return W.Local.Hour; } }
  public bool Night {
    get {
      int h = Hour;
      return h >= 21 || h < 6;
    }
  }
  public bool Late {
    get {
      int h = Hour;
      return h >= 1 && h < 6;
    }
  }
  public bool Xmas {
    get {
      DateTime d = W.Local;
      return d.Month == 12 && (d.Day == 24 || d.Day == 25);
    }
  }
  public bool Festive {
    get {
      DateTime d = W.Local;
      return d.Month == 12 && d.Day <= 27;
    }
  }
  public bool Winter {
    get {
      int m = W.Local.Month;
      return m == 12 || m <= 2;
    }
  }
  public bool Ready(string k, double secs) {
    double v;
    return !cd.TryGetValue(k, out v) || tNow - v >= secs;
  }
  public void Used(string k) { cd[k] = tNow; }
  public Buddy Other(Buddy b) { return b == A ? B : A; }
  public bool Both {
    get { return A.surf != "none" && B.surf != "none" && A.mon == B.mon && !A.away && !B.away && !Hidden; }
  }
  public float Pace(Buddy b) {
    if (!LifeOn) return 1;
    return (float)(0.82 + 0.3 * Life.energy + 0.1 * Life.joy);
  }

  // ---------- effects ----------
  public PFx Fx(string k, float x, float y) {
    PFx f = new PFx();
    f.k = k;
    f.x = x;
    f.y = y;
    f.t0 = tNow;
    f.life = 1.2f;
    f.own = cb.id;
    f.px = cb.e;
    f.z = cb.s;
    f.mon = cb.mon;
    if (fx.Count < 260) fx.Add(f);
    return f;
  }
  // he goes to another screen: what still hangs in the air around him stays behind, as a little picture of its own
  public void LeaveFx(Buddy b, Mon m) {
    int own = 0;
    foreach (PFx f in fx)
      if (f.own == b.id && f.mon != m) {
        if (own == 0) own = PUFF + puffN++ % 8;
        f.own = own;
      }
  }
  public void Dust(float x, float y, int n, float s) {
    for (int i = 0; i < n; i++) {
      float d = i % 2 == 0 ? 1 : -1;
      PFx f = Fx("dust", x + d * Rnd(3, 16) * s, y - 1.5f * s);
      f.vx = d * Rnd(25, 80) * s;
      f.vy = -Rnd(6, 26) * s;
      f.drag = 4.5f;
      f.life = Rnd(0.35, 0.6);
      f.size = Rnd(0.7, 1.2);
    }
  }
  public void Puff(float x, float y, int d, float s) {
    PFx f = Fx("dust", x, y - 2 * s);
    f.vx = d * Rnd(20, 55) * s;
    f.vy = -Rnd(6, 20) * s;
    f.drag = 4;
    f.life = 0.45f;
    f.size = 0.85f;
  }
  public void Spark(float x, float y, int n) { Spark(x, y, n, Color.Empty); }
  public void Spark(float x, float y, int n, Color c) {
    for (int i = 0; i < n; i++) {
      double a = rnd.NextDouble() * 6.283, sp = Rnd(40, 120);
      PFx f = Fx("spark", x, y);
      f.vx = (float)(Math.Cos(a) * sp) * s;
      f.vy = (float)(Math.Sin(a) * sp - 20) * s;
      f.g = 130 * s;
      f.drag = 1.5f;
      f.life = Rnd(0.45, 0.85);
      f.size = Rnd(0.6, 1.1);
      f.col = c;
    }
  }
  static readonly string[] CONF = { "#FF5A7A", "#FFD25A", "#5AD1FF", "#8CFF7A", "#C77DFF", "#FFFFFF" };
  public void Confetti(float x, float y, int n) {
    for (int i = 0; i < n; i++) {
      double a = -Math.PI / 2 + (rnd.NextDouble() - 0.5) * 2.1, sp = Rnd(120, 300);
      PFx f = Fx("confetti", x, y);
      f.vx = (float)(Math.Cos(a) * sp) * s;
      f.vy = (float)(Math.Sin(a) * sp) * s;
      f.g = 380 * s;
      f.drag = 1.8f;
      f.life = Rnd(0.9, 1.7);
      f.col = Ink.H(CONF[i % 6]);
      f.rot = Rnd(0, 360);
      f.floor = groundY - 2;
    }
  }
  public void Hearts(Buddy b, int n) {
    V h = b.Head;
    for (int i = 0; i < n; i++) {
      PFx f = Fx("heart", h.x + (i - (n - 1) / 2f) * 15 * s, h.y - 8 * s - Rnd(0, 12) * s);
      f.vy = -Rnd(24, 38) * s;
      f.life = Rnd(1.3, 1.9);
      f.size = Rnd(0.75, 1.1);
      f.wob = true;
    }
  }
  public void Bang(Buddy b) {
    V h = b.Head;
    PFx f = Fx("bang", h.x + b.dir * 9 * u, h.y - 3 * u);
    f.vy = -14 * s;
    f.life = 1.0f;
  }
  public void Zed(Buddy b, float x, float y) {
    PFx f = Fx("z", x, y);
    f.vx = b.dir * 7 * s;
    f.vy = -15 * s;
    f.life = 2.5f;
    f.size = Rnd(0.8, 1.05);
  }

  // ---------- messages from below ----------
  public void Command(string line) {
    lastHeard = W.Now;
    line = line.Trim();
    string[] a = line.Split(' ');
    CultureInfo inv = CultureInfo.InvariantCulture;
    try {
      switch (a[0]) {
        // beat <on> <locked> <period> <anchorEpoch> <n> <conf> <env> <hype>
        case "beat":
          beatOn = a[1] == "1";
          beatLocked = a[2] == "1";
          beatP = Math.Max(0.25, double.Parse(a[3], inv));
          beatWall = double.Parse(a[4], inv);
          beatAnchor = beatWall - lag;
          beatN0 = long.Parse(a[5], inv);
          beatConf = float.Parse(a[6], inv);
          beatEnv = float.Parse(a[7], inv);
          beatHype = float.Parse(a[8], inv);
          beatRecv = W.Now;
          break;
        // claude <working> <asks> <dones>
        case "claude":
          {
            int w = int.Parse(a[1]), n = int.Parse(a[2]), d = int.Parse(a[3]);
            if (n > asks) askAt = W.Now;
            if (n == 0) nudges = 0;
            if (d > dones && w <= working) doneAt = W.Now;
            working = w;
            asks = n;
            dones = d;
            break;
          }
        case "info":
          Info(Js.Parse(line.Substring(5)));
          break;
        case "wave":
          waveReqAt = W.Now;
          break;
        // the owner pressed a key of the place below the screen
        case "knock":
          knockAt = W.Now;
          break;
        case "here":
          hereKey = true;
          break;
        case "visitor":
          VisitorAt(long.Parse(a[1]) / 1000.0 - lag, a.Length > 2 ? a[2] : "none", a.Length > 3 ? a[3] : null,
              Edge.Read(a, 4));
          break;
        // where the one on the place below the screen stands
        case "below":
          BelowIs(a);
          break;
        case "did":
          Did(a[1], a.Length > 2 ? line.Substring(line.IndexOf(a[1]) + a[1].Length + 1) : "");
          break;
        case "scene":
          SceneAnswer(a[1], a.Length > 2 ? a[2] : "");
          break;
        case "novisit":
          visitAsked = -99;
          break;
        case "bye":
          if (a.Length > 1) HomeOne(int.Parse(a[1], inv));
          else Leave(true);
          break;
        // (later on he changes his hat himself)
        case "hat":
          baseHat = a.Length > 1 && a[1] != "none" ? a[1] : null;
          if (baseHat != null && A.hat == null && W.Now < appearAt + 2) PutOn(A, baseHat);
          break;
        case "toys":
          Box.Command(a);
          break;
        case "cfg":
          C = PetCfg.Load();
          break;
        case "debugx":
          A.Abort();
          A.SizeNow(true);
          A.PlaceAt(float.Parse(a[1], inv), groundY, "ground");
          A.surf = "ground";
          break;
      }
    } catch {
    }
  }
  void Info(object o) {
    if (o == null) return;
    List<object> l = Js.Get(o, "sessions") as List<object>;
    if (l != null) {
      sessions.Clear();
      foreach (object x in l) {
        Session q = new Session();
        q.name = Js.Text(x, "n", "a chat");
        q.state = Js.Text(x, "s", "");
        q.at = Js.Num(x, "t", 0);
        sessions.Add(q);
      }
    }
    usage = Js.Num(o, "usage", usage);
    usageReset = Js.Num(o, "reset", usageReset);
    if (Js.Get(o, "wx") is string) wxAt = W.Now;
    wx = Js.Text(o, "wx", wx);
    temp = Js.Num(o, "temp", temp);
    windMph = Js.Num(o, "wind", windMph);
  }
  public string SessionName(string state) {
    Session b = null;
    foreach (Session q in sessions) if (q.state == state && (b == null || q.at > b.at)) b = q;
    if (b == null || string.IsNullOrEmpty(b.name)) return null;
    return b.name.Length > 34 ? b.name.Substring(0, 32).TrimEnd() + "..." : b.name;
  }
  public bool Music { get { return beatOn && tNow - beatRecv < 3; } }
  public double BeatPhase(double t) {
    if (!Music) return 0;
    double since = t - beatAnchor;
    if (since < 0) return 0;
    return (since % beatP) / beatP;
  }
  public float BeatPulse(double t) {
    if (!Music || beatConf < 0.2f) return 0;
    double since = t - beatAnchor;
    if (since < 0 || since > 4) return 0;
    double ph = (since % beatP) / beatP;
    return (float)Math.Exp(-ph * beatP * 7);
  }
  public long BeatCount(double t) {
    double since = Math.Max(0, t - beatAnchor);
    return beatN0 + (long)Math.Floor(since / beatP);
  }

  // ---------- one frame ----------
  double stepAt;
  public void Step(double real, float dt) {
    // something lies over the whole screen: everything stands still (clawd_pet_still.cs)
    dt = Math.Min(dt, 0.1f);
    if (Halt(real, dt)) return;
    double t = real - lag;
    // the computer was asleep: nobody has been silent
    if (stepAt > 0 && t - stepAt > 8) {
      lastHeard = Math.Max(lastHeard, t);
      Log("slept " + (int)(t - stepAt) + " s");
    }
    stepAt = t;
    tNow = t;
    dtNow = dt;
    Sense(t, dt);
    if (!leaving && t - lastHeard > 30) {
      Log("plugin silent: leaving");
      Leave(false);
    }
    if (LifeOn) LifeStep(t, dt);
    // a game in front that they could not wait for, or for more than a minute: everything is put down, and they pop up again after it
    if (covered && !Hidden && !(leaving && t > eta - 0.6)) Hide(t);
    if (Hidden) {
      if (leaving) LeavingStep(t);
      else if (!covered && t - hiddenAt > 0.8) Unhide();
      Fast = false;
      Sleeping = true;
      Layers.Clear();
      return;
    }
    Buddy[] bs = { A, B };
    // the window he was climbing was pulled off the screen
    clickEdge = W.LeftClicked();
    CatchStep(t);
    BarLive();
    Film.Move(t, dt);
    cb = A;
    Box.EdgeLive();
    foreach (Buddy b in bs)
      if (b.surf != "none") {
        cb = b;
        b.Physics(dt);
        if (b.surf == "wall" && !b.Holding && b.winH != IntPtr.Zero
            && (b.X < b.mon.scr.Left && Beside(b.mon, -1, b.Y - 6 * b.u) == null || b.X > b.mon.scr.Right
            && Beside(b.mon, 1, b.Y - 6 * b.u) == null)) {
          b.X = Cl(b.X, b.mon.Min, b.mon.Max);
          b.Fall("whoa!");
        }
        b.LedgeSee();
      }
    cb = A;
    LedgeStep(t);
    if (duo != null && Split && Box.Lone == null) EndDuo();
    if (!leaving) {
      BarStep(t);
      cb = A;
      Interrupts(t, dt);
    }
    if (!leaving) CalmStep(t, dt);
    foreach (Buddy b in bs) {
      cb = b;
      if (b.surf == "none" && b.act == null) continue;
      Act was = b.act;
      if (was != null && !b.co.Step(t) && (b.act == was || b.act == null)) {
        float[] low = KeepsSeat(was.name) ? b.Seated() : null;
        b.act = null;
        b.P.Reset();
        b.SeatedAs(low);
        b.scripted = false;
        b.backwards = b.freeX = false;
        b.footOn = null;
        Ended(b, was);
      }
      if (b.act == null && b.surf != "none" && !leaving && (duo == null || Box.Far(b))) {
        if (b.surf == "air") {
          if (b.ball) b.Do("thrown", 2, b.Thrown(b.throwSp));
          else b.Do("falling", 2, b.Falling(null));
        } else if (b.surf == "wall") b.Fall(null);
        else if (b.OnSurf) Decide(b);
      }
    }
    if (duo != null) {
      cb = A;
      if (!duoCo.Step(t) || t - duoAt > 150) EndDuo();
    }
    MissStep();
    cb = A;
    BoxPress();
    ToyStep(t, dt);
    BoxStep(t, dt);
    ApartStep(t, dt);
    HomeStep(t, dt);
    PanelStep(t, dt);
    BounceStep(dt);
    foreach (Buddy b in bs)
      if (b.surf != "none") {
        cb = b;
        b.Body(dt);
        b.PlaceBub(dt);
      }
    cb = A;
    Box.Late();
    LateStep(dt);
    FxStep(t, dt);
    MakeLayers(t);
    Rate(t);
    if (leaving) LeavingStep(t);
  }
  void Finish(string w) {
    Done = true;
    Box.Save();
    W.Eye(0, null, 0, 0);
    fx.Clear();
    toys.Clear();
    Layers.Clear();
    WritePlan();
    Out.Enqueue(w);
    Log(w);
    if (LifeOn) {
      Life.lastSeen = tNow;
      Life.Save();
    }
  }
  void FxStep(double t, float dt) {
    for (int i = fx.Count - 1; i >= 0; i--) {
      PFx f = fx[i];
      if (f.drag > 0) {
        float dd = Math.Max(0, 1 - f.drag * dt);
        f.vx *= dd;
        f.vy *= dd;
      }
      f.vy += f.g * dt;
      f.x += f.vx * dt;
      f.y += f.vy * dt;
      if (!float.IsNaN(f.floor) && f.y > f.floor) {
        f.y = f.floor;
        f.vy *= -0.35f;
        f.vx *= 0.6f;
      }
      if (t - f.t0 > f.life) fx.RemoveAt(i);
    }
  }
  public void Hide(double t) {
    Box.Hide();
    Hidden = true;
    hiddenAt = t;
    hides++;
    Log("hide");
    CalmOver("a game");
    fx.Clear();
    toys.Clear();
    PanelClose();
    if (duo != null) {
      duo = null;
      duoCo.Stop();
    }
    foreach (Buddy b in new Buddy[] { A, B }) {
      cb = b;
      b.Hush();
      if (b.surf == "none" && !b.Is("arrive")) continue;
      if (b.Is("arrive")) Out.Enqueue("landed");
      b.Abort();
      b.surf = "ground";
      b.winH = IntPtr.Zero;
      b.X = Cl(b.X, GroundMin(), GroundMax());
      b.Y = groundY;
    }
    if (visitPending) CancelVisit();
  }
  void Unhide() {
    Hidden = false;
    Mark(tNow);
    Log("show");
    bigDue = Math.Max(bigDue, tNow + Rnd(60, 150));
    foreach (Buddy b in new Buddy[] { A, B })
      if (b.surf != "none") {
        cb = b;
        b.PlaceAt(Cl(b.X, GroundMin(), GroundMax()), groundY, "ground");
        b.Do("pop", 3, b.PopUp(b == A ? 0 : 0.35f));
      }
  }

  // ---------- senses ----------
  void Sense(double t, float dt) {
    PointF c = Mouse();
    float d = (float)Math.Sqrt((c.X - cur.X) * (c.X - cur.X) + (c.Y - cur.Y) * (c.Y - cur.Y));
    curSpeed = curSpeed * 0.7f + (dt > 0 ? d / dt : 0) * 0.3f;
    // the pet moved the cursor: that's not the owner moving it
    if (holdingCursor && setPending) {
      float ud = (float)Math.Sqrt((c.X - lastSet.X) * (c.X - lastSet.X) + (c.Y - lastSet.Y) * (c.Y - lastSet.Y));
      if (ud > 6 * s + 3) {
        Log("he pulled the cursor away");
        LetGoOfCursor(null, "fight");
      }
      d = 0;
    }
    if (d > 1.5f) {
      curMovedAt = t;
      curStillSince = t;
    }
    curPrev = cur;
    cur = c;
    W.Listen(C.readTyping && !Hidden && !FullFront);
    int k = W.Keys();
    for (int i = 0; i < k; i++) keyTimes.Add(t);
    if (k > 0) lastKeyAt = t;
    while (keyTimes.Count > 0 && t - keyTimes[0] > 6) keyTimes.RemoveAt(0);
    if (k > 0) {
      if (t - lastKeyWas > 1.8) keyRunAt = t;
      lastKeyWas = t;
    }
    if (W.KeyHeld()) heldKeyAt = t;
    if (t - monsAt > 4) ReadMons();
    if (!Hidden && t - winsAt > (A.surf == "win" || B.surf == "win" || A.surf == "wall" || A.ball || B.ball ? Roped
        ? 0.08 : 0.25 : Roped ? 0.08 : 0.6)) {
      ReadWins();
      foreach (Buddy b in new Buddy[] { A, B }) if (b.surf == "win" && !b.scripted && !b.losing) CheckPerch(b);
    }
    if (t - caretSeenAt > 0.15 && TypingRate() > 0) {
      caretSeenAt = t;
      hasCaret = W.Caret(out caret);
      if (hasCaret) caretGoodAt = t;
    }
    // some input that is not the mouse moving: a key, the wheel. Only used to keep his paws off the mouse
    double id = W.IdleSec();
    if (id < 0.25 && t - curMovedAt > 0.4 && !W.Buttons()) busyAt = t - id;
    if (id < idleLast - 1 && idleLast > 60) {
      idleWas = idleLast;
      backAtDesk = t;
    }
    idleLast = id;
    FullStep(t);
    GoneSense(t, id, d > 1.5f || d > 0 && !holdingCursor ? d : 0, k > 0);
    BarSense(t);
    WordSense(t);
    Film.Sense(t);
  }
  double lastKeyWas = -99;
  public double backAtDesk = -99;
  public bool PanelUp { get { return panelOpen; } }
  public float TypingRate() {
    int n = 0;
    foreach (double k in keyTimes) if (tNow - k < 2) n++;
    return n / 2f;
  }
  public bool Typing { get { return TypingRate() >= 2.5f; } }
  // the owner is really writing: at least five seconds without a break, and no key held down (that would be a game or scrolling)
  public bool Steady {
    get {
      if (lastKeyAt - keyRunAt < 5 || tNow - lastKeyAt > 1.5 || tNow - heldKeyAt < 5) return false;
      int n = 0;
      foreach (double k in keyTimes) if (tNow - k < 5) n++;
      return n >= 12;
    }
  }
  public double WroteFor { get { return Steady ? tNow - keyRunAt : 0; } }
  // no key and no wheel for that long
  bool HandsOff(double sec) { return tNow - Math.Max(lastKeyAt, busyAt) > sec; }
  public bool OverPet(Buddy b, PointF p, float pad) {
    return !b.away && b.surf != "none" && b.surf != "inside" && HitBox(b, pad).Contains(p);
  }
  public RectangleF HitBox(Buddy b, float pad) {
    V c = b.Centre;
    return new RectangleF(c.x - 9 * u - pad, c.y - 6.5f * u - pad, 18 * u + pad * 2, 14 * u + pad * 2);
  }
  // places a speech bubble must not cover: the line being typed, the other Clawd
  public List<RectangleF> Avoid(Buddy b) {
    RectangleF bx;
    List<RectangleF> l = new List<RectangleF>();
    if (ClaudeFront && BarNow(out bx)) {
      bx.Inflate(6, 6);
      l.Add(bx);
    } else if (tNow - lastKeyAt < 4) {
      IntPtr h;
      RectangleF f;
      bool fg = W.Foreground(out h, out f);
      if (tNow - caretGoodAt < 4)
        l.Add(RectangleF.FromLTRB(fg ? f.Left : caret.X - 700, caret.Top - 14 * s, fg ? f.Right : caret.X + 500,
            caret.Bottom + 12 * s));
      else if (fg) l.Add(new RectangleF(f.Left + f.Width * 0.15f, f.Bottom - 130, f.Width * 0.7f, 130));
    }
    Buddy o = Other(b);
    if (o.surf != "none") {
      l.Add(HitBox(o, 4));
      if (o.bub != null && o.bub.placed) {
        RectangleF r = o.bub.r;
        r.Inflate(4, 4);
        l.Add(r);
      }
    }
    if (panelOpen) l.Add(panelR);
    if (clearOf != null && !clearOf.gone && !clearOf.free)
      l.Add(new RectangleF(clearOf.x - clearOf.p.w * clearOf.k, clearOf.y - clearOf.p.h * clearOf.k,
          2 * clearOf.p.w * clearOf.k, clearOf.p.h * clearOf.k + 5 * b.e));
    Box.KeepFree(b, l);
    return l;
  }
  public void Heard(Buddy b, string text) {
    NameSaid(b, text);
    Tell("line", text, b.who);
  }
  public bool Quiet(Buddy b) {
    return BarTyping && (OnBar(b) || InFront(b)) && !b.Is("bartype") || Typing && tNow - caretGoodAt < 4
        && Math.Abs(caret.X - b.X) < 340 * s && Math.Abs(caret.Y - b.Y) < 260 * s && !b.Is("read");
  }
  public bool TalkingNow(Buddy b) {
    return b.bub != null && tNow - b.bub.t0 < Math.Min(1.4, 0.2 + b.bub.text.Length * 0.045);
  }

  // ---------- surfaces: the bottom of the screen and the top edges of windows ----------
  List<Plat> ComputePlats() {
    List<Plat> res = new List<Plat>(), all = new List<Plat>();
    foreach (Mon m in mons)
      for (int i = 0; i < wins.Count; i++) {
        // on the way to the screen above or below
        PetWin w = wins[i];
        if (!w.perchable || w.max || !w.r.IntersectsWith(m.scr)) continue;
        float top = w.r.Top;
        Born(w);
        bool on = Rides(w.h);
        float cx = w.r.Left + w.r.Width / 2, y0 = m.work.Top + (on ? 11.5f : 26) * m.u, y1 =
            m.ground - (w.bar ? on ? 4 : 8 : on ? 1 : 24) * m.u;
        if (on && Stacked(m, -1, cx) != null) y0 = m.scr.Top;
        if (on && Stacked(m, 1, cx) != null) y1 = m.scr.Bottom - 0.01f;
        if (!Movie.Ours(w.h) && (top < y0 || top > y1 || w.r.Width < 90 * m.s)) continue;
        float inn = 5.5f * m.u + (w.bar ? 0.5f * w.rad : 0);
        // the edge of the player goes on beside the taskbar
        List<float[]> sp = new List<float[]>();
        Rectangle wide = w.h == Movie.LEDGE ? m.scr : m.work;
        sp.Add(new float[] { Math.Max(w.r.Left, wide.Left), Math.Min(w.r.Right, wide.Right) });
        // windows in front of it hide parts of its top edge (and the space above it)
        for (int j = 0; j < i; j++) {
          RectangleF o = wins[j].r;
          if (o.Top > top + 3 || o.Bottom < top - 40 * m.s || o.Right <= w.r.Left || o.Left >= w.r.Right
              || !Cuts(wins[j], w))
            continue;
          List<float[]> nsp = new List<float[]>();
          foreach (float[] a in sp) {
            if (o.Right <= a[0] || o.Left >= a[1]) {
              nsp.Add(a);
              continue;
            }
            if (o.Left > a[0]) nsp.Add(new float[] { a[0], o.Left });
            if (o.Right < a[1]) nsp.Add(new float[] { o.Right, a[1] });
          }
          sp = nsp;
        }
        Plat p = new Plat();
        p.w = w;
        p.mon = m;
        sp.RemoveAll(delegate(float[] a) { return a[1] <= a[0]; });
        p.raw = sp;
        foreach (float[] a in sp)
          if (a[1] - a[0] > 14 * m.u + 20) p.spans.Add(new float[] { a[0] + inn, a[1] - inn });
        all.Add(p);
      }
    // the same window on the next screen: one edge
    foreach (Plat p in all)
      if (p.whole == null) {
        // so narrow that only both halves together are a place
        List<Plat> same = new List<Plat>();
        foreach (Plat q in all) if (q.w == p.w) same.Add(q);
        List<float[]> wh = Joined(same, 5.5f * p.mon.u + (p.w.bar ? 0.5f * p.w.rad : 0), 14 * p.mon.u + 20);
        bool any = false;
        foreach (Plat q in same) {
          q.whole = wh;
          any |= q.spans.Count > 0;
        }
        if (!any && wh.Count > 0) p.spans.Add(wh[0]);
      }
    foreach (Plat p in all) if (p.spans.Count > 0) res.Add(p);
    return res;
  }
  public Plat FindPlat(IntPtr h) { return FindPlat(h, float.NaN); }
  // a window across two monitors is there twice
  public Plat FindPlat(IntPtr h, float x) {
    Plat r = null;
    foreach (Plat p in plats) if (p.w.h == h) { if (r == null || !float.IsNaN(x) && SpanAt(p, x) != null) r = p; }
    return r;
  }
  public float[] SpanAt(Plat p, float x) {
    float m = p.w.bar ? 4.5f * u + 0.5f * p.w.rad : 1.5f * u;
    foreach (float[] a in p.whole != null ? p.whole : p.spans) if (x >= a[0] - m && x <= a[1] + m) return a;
    return null;
  }
  bool Covered(float x, float y, int upTo) {
    for (int j = 0; j < upTo && j < wins.Count; j++) if (!wins[j].soft && wins[j].r.Contains(x, y)) return true;
    return false;
  }
  int ZOf(IntPtr h) {
    for (int i = 0; i < wins.Count; i++) if (wins[i].h == h) return i;
    return wins.Count;
  }
  void CheckPerch(Buddy b) {
    // the window has gone on since he was moved with it
    RectangleF sure;
    if (Movie.Ours(b.winH) || b.Doubts) return;
    Plat p = FindPlat(b.winH, b.X);
    if (p == null && BarEye.IsBar(b.winH) && b.Trusts(out sure)) return;
    float on = p != null && Math.Abs(p.w.r.Width - b.winR.Width) < 1.5f ? p.w.r.Left - b.winR.Left : 0, X = b.X + on;
    // the box got narrower: he goes in with its end (behind a window: he hops, see Lose)
    float[] sp = p == null ? null : SpanAt(p, X);
    if (sp == null && p != null && b.Moving) {
      foreach (float[] a in p.spans) if (X >= a[0] - 6 * u && X <= a[1] + 6 * u) sp = a;
    }
    if (sp == null && p != null && p.w.bar && (X < p.w.r.Left + 8 * u || X > p.w.r.Right - 8 * u)) {
      float bd = 30 * u;
      foreach (float[] a in p.spans) {
        float d = Math.Max(a[0] - X, X - a[1]);
        if (d < bd) {
          bd = d;
          sp = a;
        }
      }
    }
    if (sp == null && p != null && !b.rolling) sp = b.AlongTo(p, X);
    if (sp == null && b.rolling) {
      b.RollOff();
      return;
    }
    if (sp == null) {
      cb = b;
      Lose(b, Over(b), p);
      return;
    }
    b.spanL = sp[0] - on;
    b.spanR = sp[1] - on;
  }
  public bool StandOn(Buddy b, IntPtr h, float x) {
    ReadWins();
    Plat p = FindPlat(h, x);
    float[] sp = p == null ? null : SpanAt(p, x);
    if (sp == null) {
      b.surf = "wall";
      b.winH = h;
      b.Fall("whoa!");
      return false;
    }
    b.surf = "win";
    b.winH = h;
    b.winR = p.w.r;
    b.Y = p.w.r.Top;
    b.spanL = sp[0];
    b.spanR = sp[1];
    b.VX = b.VY = 0;
    b.scripted = false;
    b.justLanded = false;
    b.BarStart();
    if (b.clutch != null) return true;
    perchedAt = tNow;
    climbs++;
    if (LifeOn) {
      Life.Bump("climbs", 1);
      Life.Note("climb", "", Life.Today("climbs"), b.who);
      Life.Nature("bold", 0.004);
      if (Life.Record("height", groundY - b.Y)) b.Log("record height");
    }
    return true;
  }
  public double perchedAt = -999;
  public float SurfaceUnder(Buddy b) {
    if (b.OnSurf && b.surf != "ground") return b.Y;
    float land = b.mon.ground;
    if (b.surf == "ground") return land;
    foreach (Plat p in plats) {
      float top = p.w.r.Top;
      if (top >= b.Y - 2 && top < land && SpanAt(p, b.X) != null) land = top;
    }
    return land;
  }
  public void OnFall(Buddy b, string say) {
    if (leaving && b.Is("leave")) return;
    b.HushNow();
    if (duo != null && !Box.Far(b)) {
      b.Do("falling", 2, b.Falling(say));
      EndDuo();
      return;
    }
    b.Do("falling", 2, b.Falling(say));
  }
  public void OnThrown(Buddy b, float speed) {
    if (b.Is("leave")) return;
    b.Do("thrown", 2, b.Thrown(speed));
  }
  public void Thud(Buddy b) {
    Dust(b.X + (b.VX > 0 ? 7 : -7) * u, b.Y - 7 * u, 4, s);
    b.Jolt(-4, 0);
  }

  // ---------- the mouse ----------
  public void LetGoOfCursor(Buddy b, string why) {
    if (holdingCursor && (b == null || b == holder)) {
      holdingCursor = false;
      setPending = false;
      Log("release cursor: " + why);
    }
  }
  public bool TakeCursor(Buddy b) {
    if (!C.grabCursor || FullFront || W.Buttons() || !HandsOff(3) || Hidden || leaving) return false;
    holdingCursor = true;
    setPending = false;
    holder = b;
    grabs++;
    nextGrabAt = tNow + Rnd(C.grabEveryMinMin, C.grabEveryMaxMin) * 60;
    if (LifeOn) {
      Life.all["nextGrab"] = nextGrabAt;
      Life.dirty = true;
    }
    Log("grab cursor");
    return true;
  }
  // tests without a memory: the next outing knows when the last grab was
  public void CarryOver(PetBrain o) { nextGrabAt = Math.Max(nextGrabAt, o.nextGrabAt); }
  public void HoldCursorAt(float x, float y) {
    if (!holdingCursor) return;
    if (W.Buttons() || !HandsOff(0.5) || Hidden || leaving) {
      LetGoOfCursor(null, "safety");
      return;
    }
    x = Cl(x, scr.Left + 2, scr.Right - 3);
    y = Cl(y, scr.Top + 2, scr.Bottom - 3);
    W.SetCursor(x, y);
    lastSet = new PointF((float)Math.Round(x), (float)Math.Round(y));
    setPending = true;
    cur = lastSet;
  }
  public bool GrabTime {
    get {
      return C.grabCursor && tNow > nextGrabAt && !W.Buttons() && HandsOff(4) && tNow - curStillSince > 1
          && tNow - curMovedAt < 40 && !Hidden && asks == 0 && !panelOpen;
    }
  }
  // the owner pressed on a Clawd and pulled
  public void UserGrab(PointF at) {
    if (!C.grabPet || leaving || Hidden) return;
    Buddy b = OverPet(B, at, 8 * s) ? B : OverPet(A, at, 8 * s) ? A : null;
    if (b == null || b.Is("arrive") && !b.arrived || b.surf == "held") return;
    cb = b;
    if (duo != null && !Box.Far(b)) EndDuo();
    Touched();
    Handled(b);
    if (LifeOn) Life.Bump("picked", 1);
    b.HushNow();
    b.Do("held", 3, b.HeldAct());
    b.GrabBy();
    b.Log("picked up");
  }
  public void UserClick(PointF at) {
    if (leaving || Hidden || tNow - caughtAt < 0.7) return;
    Buddy b = OverPet(B, at, 3 * s) ? B : OverPet(A, at, 3 * s) ? A : null;
    if (b != null) Boop(b);
  }
  // (how he answers: clawd_pet_touch.cs)
  public void Boop(Buddy b) {
    cb = b;
    Touched();
    Handled(b);
    if (LifeOn) {
      Life.Bump("boops", 1);
      Life.Bump("boops" + b.who, 1);
      Life.Feel(0.03, 0.002);
    }
    if (RingingTimer) {
      StopRing();
      b.Do("cheer", 1, b.Quick("happy", "ok, off"));
      return;
    }
    // the first click brings the app; more clicks are just clicks
    if (asks > 0 && Ready("askopen", 4)) {
      Used("askopen");
      Out.Enqueue("ack");
      Log("open claude");
      if (b.Calm) {
        b.Do("boop", 1, b.Quick("happy", null));
        b.SayV("ask.open", 1);
      }
      return;
    }
    Clicked(b);
  }

  // ---------- things that cut in ----------
  float rubDir;
  Buddy rubOn;
  readonly List<double> rubs = new List<double>(), pets = new List<double>();
  void Interrupts(double t, float dt) {
    TouchStep(t);
    ChatStep(t);
    if (duo != null) {
      if (!(A.OnSurf && (B.OnSurf || B.surf == "none") && (asks > 0 && askAt > nudgedFor || RingingTimer))) return;
      EndDuo();
    }
    // rubbing back and forth = petting
    foreach (Buddy b in new Buddy[] { A, B })
      if (OverPet(b, cur, 4 * s) && curSpeed > 40 && !W.Buttons()) {
        if (rubOn != b) {
          rubs.Clear();
          rubOn = b;
        }
        float sg = Math.Sign(cur.X - curPrev.X);
        if (sg != 0 && sg != rubDir) {
          rubDir = sg;
          rubs.Add(t);
        }
      }
    rubs.RemoveAll(delegate(double x) { return t - x > 1.2; });
    if (rubs.Count >= 3 && rubOn != null && rubOn.OnSurf && rubOn.act != null && rubOn.act.prio < 2) {
      rubs.Clear();
      cb = rubOn;
      Petted(rubOn, t);
    }
    if (doneAt > 0) {
      if (Gone) doneAt = -99;
      else if (t - doneAt < 3 && LifeOn) {
        Life.Bump("done", 1);
        Life.Note("done", "", Life.Today("done"));
        Life.Feel(0.06, 0);
      }
      doneSeen = t;
      doneAt = -99;
      sayDone = t + Rnd(0.2, 1.2);
    }
    // the owner is back: after a long time the first one opens his eyes at once, the other one a little later. After
    // a short nap they take their time, and as long as he has a toy
    // in his hand or the toy box open they sleep on
    if (W.IdleSec() < 1.5) {
      bool second = false;
      foreach (Buddy b in new Buddy[] { A, B })
        if (b.Is("sleep") && t - b.act.t0 > 1) {
          if (b.wakeAt == 0)
            b.wakeAt = t + (t - backAtDesk < 10 && idleWas > 600 ? second ? Rnd(0.9, 3) : Rnd(0.1, 0.5) : second
                ? Rnd(12, 40) : Rnd(5, 14));
          second = true;
          if (Box.InUse) b.wakeAt = Math.Max(b.wakeAt, t + Rnd(4, 12));
          if (t >= b.wakeAt) {
            b.wakeAt = 0;
            cb = b;
            b.Do("wake", 1, b.Waking(t - backAtDesk < 10 ? idleWas : 0));
          }
        }
    }
    cb = A;
    Buddy a = A;
    if (!a.OnSurf && a.surf != "inside") return;
    if (a.act != null && a.act.prio >= 2) return;
    if (TellHim(t)) return;
    bool low = a.Low || a.surf == "inside" || a.Is("sit") || a.Is("nap") || a.Is("sleep");
    if (asks > 0 && askAt > nudgedFor) {
      nudgedFor = askAt;
      nudges = 1;
      nudgeAt = t + 360;
      a.Do("alert", 2, a.Alert(!FullFront));
      return;
    }
    if (asks > 0 && low && W.IdleSec() < 60 && (t > nudgeAt
        || (backAtDesk > nudgeAt - 100000 && backAtDesk > t - 4 && idleWas > 180 && Ready("nudgeback", 300)))) {
      Used("nudgeback");
      nudges++;
      nudgeAt = t + (nudges == 2 ? 900 : 1800);
      a.Do("nudge", 2, a.Alert(false));
      return;
    }
    if (RingingTimer && !a.Is("ring")) {
      a.Do("ring", 2, a.RingAct());
      return;
    }
    if (sayDone > 0 && t > sayDone) {
      if (t - sayDone > 20) sayDone = -1;
      else if (a.Free && a.OnSurf && a.bub == null && talk == null && chat == null) {
        sayDone = -1;
        if (Ready("doneSay", 240)) {
          Used("doneSay");
          a.Over("done", a.SomethingDone(SessionName("done")));
          return;
        }
      }
    }
    if (knockAt > 0) {
      if (t - knockAt > 3) knockAt = -99;
      else if (a.Free && a.OnSurf) {
        knockAt = -99;
        a.Over("wave", a.WaveBack());
        return;
      }
    }
    if (waveReqAt > 0) {
      if (t - waveReqAt > 3 || !Ready("waveback", 300)) waveReqAt = -99;
      else if (a.Free && a.OnSurf) {
        waveReqAt = -99;
        Used("waveback");
        a.Over("wave", a.WaveBack());
        return;
      }
    }
  }
  double sayDone = -1, doneSeen = -99;
  double nudgedFor = -99;
  public bool Reach(Buddy b, PointF p, float dx, float up) {
    return Math.Abs(p.X - b.X) < dx && p.Y < b.Y + 10 && p.Y > b.Y - up && p.X > b.SurfMin() - 40 * s
        && p.X < b.SurfMax() + 40 * s && scr.Contains((int)p.X, (int)p.Y);
  }
  public bool CursorNear(Buddy b, float d) {
    return Math.Abs(cur.X - b.X) < d && cur.Y > b.Y - 500 * s && cur.Y < b.Y + 20 && tNow - curMovedAt < 6
        && scr.Contains((int)cur.X, (int)cur.Y);
  }

  // ---------- leaving: a timed goodbye, so Clawd 1 drops back into the place below the screen at the right moment ----------
  public void Leave(bool toDeck) {
    if (leaving) return;
    leaving = true;
    double t = W.Now;
    tNow = t;
    LetGoOfCursor(null, "bye");
    PanelClose();
    CalmOver("bye");
    Log("leave");
    if (LifeOn && toDeck) Life.wasOut = false;
    if (duo != null) EndDuo();
    if (visitPending) {
      if (tNow < visitAt || Hidden) CancelVisit();
      else visitPending = false;
    }
    LeaveV2(t);
  }

  // ---------- what to show: a list of small pictures, back to front ----------
  // the room a small effect needs. In its own pixels, not only in his size: a note stands nine of them above its point, and its top was cut off.
  public static RectangleF FxBox(PFx f) {
    float m = Math.Max((f.k == "ring" ? 34 : 14) * f.z * Math.Max(1, f.size), 13 * f.px);
    return new RectangleF(f.x - m, f.y - m, m * 2, m * 2);
  }
  void MakeLayers(double t) {
    bool inBar = InBar(cur);
    Layers.Clear();
    HomeLayer();
    Box.Under();
    foreach (Toy y in toys) {
      Toy q = y;
      if (q.front) continue;
      RectangleF r = q.Bounds(q.u);
      Add("toy" + q.slot, RectangleF.Intersect(r, Room(q.mon)), false, delegate(Graphics g) { DrawToy(g, q); });
    }
    // words are never hidden behind a thing in front
    foreach (Buddy b in new Buddy[] { B, A })
      if (b.bub != null) {
        b.bub.over = false;
        if (b.bub.placed)
          foreach (Toy y in toys)
            if (y.front && y.mon == b.mon && y.Bounds(y.u).IntersectsWith(b.bub.r)) b.bub.over = true;
        if (b.bub.placed && Box.gal.Covers(b.bub.r)) b.bub.over = true;
      }
    foreach (Buddy b in new Buddy[] { B, A }) {
      if (b.surf == "none" && !HasFx(b.id)) continue;
      Buddy q = b;
      bool vis = b.surf != "none" && b.surf != "inside" && !b.away;
      RectangleF r = vis ? b.Bounds() : RectangleF.Empty;
      foreach (PFx f in fx)
        if (f.own == b.id) {
          RectangleF e = FxBox(f);
          r = r.IsEmpty ? e : RectangleF.Union(r, e);
        }
      if (r.IsEmpty) continue;
      if (b.surf == "inside" && b.bub != null && b.bub.placed)
        r = RectangleF.Union(r, RectangleF.Inflate(b.bub.r, 8, 10));
      bool hit = vis && C.grabPet && !holdingCursor && (!inBar || b.surf == "held")
          && (b.OnSurf || b.surf == "held" || b.surf == "wall") && OverPet(b, cur, 2);
      bool sign = asks > 0 && b == A && !leaving && !b.Is("alert") && b.bub == null && vis;
      r = RectangleF.Intersect(r, RoomOf(b));
      Add("clawd" + b.id, r, hit, delegate(Graphics g) {
        bool clip = q.clipL > -1e8f || q.clipR < 1e8f;
        GraphicsState st = clip ? g.Save() : null;
        if (clip)
          g.SetClip(RectangleF.FromLTRB(Math.Max(-1e5f, q.clipL), -1e5f, Math.Min(1e5f, q.clipR), 1e5f),
              CombineMode.Intersect);
        if (vis) Box.Sooty(g, q);
        if (clip) g.Restore(st);
        foreach (PFx f in fx) if (f.own == q.id) DrawFx(g, f);
        if (sign) NeedSign(g, q);
        q.DrawFront(g);
      });
    }
    // the near side of a basket, a cockpit, a tent
    foreach (Toy y in toys) {
      Toy q = y;
      if (q.front)
        Add("ftoy" + q.slot, RectangleF.Intersect(q.Bounds(q.u), Room(q.mon)), false, delegate(Graphics g) {
          DrawToy(g, q);
        });
    }
    foreach (Buddy b in new Buddy[] { B, A }) {
      Buddy q = b;
      if (b.surf != "none" && b.bub != null && b.bub.placed && (b.bub.loose || b.bub.over && !(PanelUp && b == A)))
        Add("words" + b.id, RectangleF.Intersect(b.bub.Room(tNow), RoomOf(b)), false, delegate(Graphics g) {
          q.DrawLoose(g);
        });
    }
    for (int o = PUFF; o < PUFF + 26; o++) {
      RectangleF r = RectangleF.Empty;
      int oo = o;
      foreach (PFx f in fx)
        if (f.own == o) {
          RectangleF e = RectangleF.Intersect(FxBox(f), Room(f.mon == null ? MonAt(f.x, f.y) : f.mon));
          if (e.IsEmpty) continue;
          r = r.IsEmpty ? e : RectangleF.Union(r, e);
        }
      if (!r.IsEmpty)
        Add("puff" + o, r, false, delegate(Graphics g) { foreach (PFx f in fx) if (f.own == oo) DrawFx(g, f); });
    }
    // an invisible hand around the mouse while he is in the air nearby, so the click is ours
    Box.Over();
    PanelLayer();
    if (pad && C.grabPet && (!inBar || A.surf == "held" || B.surf == "held")) {
      Layer l = new Layer();
      l.id = "catch";
      l.key = "pad";
      l.hit = true;
      Rectangle padR = new Rectangle((int)cur.X - 36, (int)cur.Y - 36, 72, 72);
      l.r = padR;
      l.draw = delegate(Graphics g) { g.FillRectangle(Ink.B(Color.FromArgb(1, 0, 0, 0)), padR); };
      Layers.Add(l);
    }
    Box.BoomLayer();
  }
  bool HasFx(int id) {
    foreach (PFx f in fx) if (f.own == id) return true;
    return false;
  }
  // the quiet "!" that stays until it's handled
  void NeedSign(Graphics g, Buddy b) {
    int p = b.e;
    V h = b.Head;
    float x = (float)Math.Round(h.x) - 6 * p, y = (float)Math.Round(h.y - (b.HatNow != null ? 10 : 3) * b.u +
        (float)Math.Sin(tNow * 2.2) * 0.8f * b.s) - NEEDS1.Split('/').Length * p;
    Ink.shadow = true;
    Ink.Spr(g, NEEDS1, x + p, y + p, p, false, Color.Empty);
    Ink.shadow = false;
    Ink.Spr(g, NEEDS1, x, y, p, false);
  }
  const string NEEDS1 =
      "..kkkkkkkkk../.kwwwwwwwwwk./kwwwwxxxwwwwk/kwwwwxxxwwwwk/kwwwwxxxwwwwk/kwwwwxxxwwwWk/kwwwwwxwwwwWk/kwwwwwwwwwwWk/kwwwwxxxwwwWk/kwwwwOOOwwwWk/.kWWWWWWWWWk./..kkkkwwkkk../.....kwk...../......k......";
  void Add(string id, RectangleF r, bool hit, Action<Graphics> d) {
    r = RectangleF.Intersect(r, desk);
    if (r.Width < 1 || r.Height < 1) return;
    Layer l = new Layer();
    l.id = id;
    l.r = Rectangle.FromLTRB((int)Math.Floor(r.Left), (int)Math.Floor(r.Top), (int)Math.Ceiling(r.Right),
        (int)Math.Ceiling(r.Bottom));
    l.hit = hit;
    l.draw = d;
    Layers.Add(l);
  }
  // frame rate: smooth while anything moves, gentle while it just breathes, slow while asleep
  void Rate(double t) {
    bool fast = Roped || holdingCursor || duo != null || ToysMove(t) || Box.Busy || panelAnim || homeMoving;
    bool asleep = true;
    foreach (Buddy b in new Buddy[] { A, B }) {
      if (b.surf == "none") continue;
      V v = b.Vel;
      bool lively = b.Cutting || b.act != null && b.act.prio > 0 && !b.Is("sleep") && !b.Is("nap") && !b.Is("laptop")
          && !b.Is("sit");
      if (!b.OnSurf && b.surf != "inside" || b.Moving || v.Len > 3 * s || lively || t - b.landAt < 0.6
          || t < b.petUntil || (b.bub != null && (t - b.bub.t0 < 0.4 || t > b.bub.until - 0.1)))
        fast = true;
      if (!(b.Is("sleep") || b.Is("nap")) || t - b.act.t0 < 4) asleep = false;
    }
    if (!fast)
      foreach (PFx f in fx)
        if (Math.Abs(f.vx) + Math.Abs(f.vy) > 45 * s || f.g > 0) {
          fast = true;
          break;
        }
    Fast = fast;
    Sleeping = asleep && !fast;
  }

  // ---------- life: mood over hours, nature over weeks ----------
  double finds0 = -99;
  public bool newDay;
  void LifeStep(double t, float dt) {
    if (Life.lastSeen > 0 && t - Life.lastSeen > 1)
      Life.Pass(Math.Min(t - Life.lastSeen, 72 * 3600), t - Life.lastSeen > 3600 || Sleeping, Night);
    Life.lastSeen = t;
    if (Life.Tick(W.Local)) {
      newDay = Life.Day > 1;
      Log("day " + Life.Day);
    }
    if (Life.dirty && t - lastSave > 20) {
      lastSave = t;
      Life.SaveSoon();
    }
    if (Late && W.IdleSec() < 60 && Ready("lateNote", 3600)) {
      Used("lateNote");
      int h = Hour % 12 == 0 ? 12 : Hour % 12;
      Life.Note("late", h + " AM", Hour);
    }
    if (Xmas && Ready("xmasNote", 7200)) {
      Used("xmasNote");
      if (W.Local.Day == 25) Life.Note("xmas", "", 1);
    }
    if (FindsFile != null && t - finds0 > 30) {
      finds0 = t;
      ReadDeckFinds();
    }
  }
  public string FindsFile;
  public readonly List<string> fromDeck = new List<string>();
  long findsAt;
  void ReadDeckFinds() {
    try {
      if (!Files.Exists(FindsFile)) return;
      long w = Files.ChangedAt(FindsFile);
      if (w == findsAt) return;
      double last = Life.findsRead;
      foreach (string l in Files.ReadLines(FindsFile)) {
        string[] p = l.Split(' ');
        double ms;
        if (p.Length < 2 || !double.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out ms)
            || ms <= Life.findsRead)
          continue;
        last = Math.Max(last, ms);
        string id = Life.FromDeck(p[1]);
        if (id != null && !Life.Has(id) && !fromDeck.Contains(id)) fromDeck.Add(id);
      }
      if (last > Life.findsRead) {
        Life.findsRead = last;
        Life.dirty = true;
      }
      findsAt = w;
    } catch {
    }
  }
}

partial class Buddy {
  public V Vel { get { return hipVel; } }
  public float clipL = -1e9f, clipR = 1e9f;
  public void PlaceBub(float dt) { PlaceBubble(dt); }
}
