// Clawds: the little Clawd next to the clock. It starts the program that shows them (Clawds.exe pet), tells it when somebody comes up or goes
// home, and lets them come by themselves now and then. The two talk in lines of text.
//   to the pet:  visitor <ms> <hat> <how> <x> <v> <dir> <lean> <front> <vy>   the other one comes over the bottom edge too, at that moment
//                bye | bye <who>    home, all of them or one       toys toggle | open    the toy box      beat ...   see clawds_sound.cs
//                below -            nobody stands in the way below       novisit <why>    the other one can't come       ping     every two seconds
//   from it:     landed (the first one is up) | up <who> (the other one is up) | down <who> <ms> <how> ...   he is
//   over the edge at <ms>    | invite <how> | full <0 or 1>   something is full screen
//                gone | busy | nobody <seconds> | log <text>
// who: 1 = the tall-eyed one (Peepers), 2 = the squinting one (Squinty). <ms> = milliseconds since 1970.
// CLAWDS_HIDDEN=1 (tests): no icon, no hotkey, and nothing of them is ever shown.
// Old C# (about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

class TrayHost : ApplicationContext {
  static bool Hidden { get { return Files.Hidden; } }
  static CultureInfo Inv { get { return CultureInfo.InvariantCulture; } }
  static double Now { get { return Desktop.Clock; } }

  // ================= started from outside =================
  public static int Run(string[] a, string w) {
    try {
      Files.MakeHome();
    } catch (Exception e) {
      Console.WriteLine("cannot use the folder " + Place.Data + ": " + e.Message);
      return 2;
    }
    if (w == "autostart") {
      if (a.Length > 1) {
        string wrong = StartWithWindows.Set(a[1] == "on");
        if (wrong != null) Console.WriteLine(wrong);
      }
      Console.WriteLine("starts with Windows: " + (StartWithWindows.On ? "yes" : "no"));
      return 0;
    }
    if (w == "name") {
      PetCfg c = PetCfg.Load();
      if (a.Length > 1) {
        c.owner = Owner.Clean(a[1]);
        c.Save();
      }
      Console.WriteLine("name: " + (c.owner == "" ? "(none)" : c.owner));
      return 0;
    }
    bool first;
    using (Mutex m = new Mutex(true, Place.Lock("Host"), out first)) {
      if (!first) return Ask(w == "" || w == "--login" ? "up" : w);
      if (w == "status") {
        Console.WriteLine("not running");
        return 1;
      }
      if (w == "quit" || w == "home" || w == "pause") {
        Console.WriteLine("not running");
        return 0;
      }
      if (w != "" && w != "--login" && w != "up" && w != "toys" && w != "resume") {
        Console.WriteLine("not known: " + w);
        return 2;
      }
      Application.EnableVisualStyles();
      Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
      TrayHost h = new TrayHost(w == "--login");
      Application.ThreadException += delegate(object o, ThreadExceptionEventArgs e) {
        h.Log("error " + e.Exception.GetType().Name + ": " + e.Exception.Message);
      };
      if (w == "toys") h.Toys();
      Application.Run(h);
      GC.KeepAlive(m);
      return 0;
    }
  }
  // the one that runs reads this file, does it, and answers in the other one
  static int Ask(string w) {
    string q = Place.Of("ask.txt"), r = Place.Of("answer.txt");
    try {
      Files.Delete(r);
      Files.Write(q + ".tmp", w);
      Files.Delete(q);
      Files.Move(q + ".tmp", q);
    } catch (Exception e) {
      Console.WriteLine("could not ask: " + e.Message);
      return 1;
    }
    for (int i = 0; i < 80; i++) {
      Thread.Sleep(100);
      try {
        if (Files.Exists(r)) {
          string s = Files.Read(r);
          Files.Delete(r);
          Console.WriteLine(s);
          return 0;
        }
      } catch {
      }
    }
    Console.WriteLine("no answer");
    return 1;
  }

  // ================= who is where =================
  enum At { Home, Coming, Up, Leaving }
  class One {
    public int who;
    public At at;
    public double t, homeAt;
    public bool wanted;
    public string Face { get { return who == 2 ? "squint" : "tall"; } }
  }
  readonly One[] two = { new One(), new One() };
  readonly Random rnd = new Random();
  readonly ConcurrentQueue<string> inbox = new ConcurrentQueue<string>();
  readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
  Part pet, sound;
  int run;
  bool byeSaid, paused, full, toysWanted, ending, asking, bothToday;
  double startedAt, pingAt, planAt, notBefore, bothAt, endAt, askAt, findAt, soundAt, petAt;
  int crashes;
  string lastHow = "", beat = "";
  NotifyIcon icon;
  HotKey key;
  string keyText;
  PetCfg cfg = PetCfg.Load();
  long cfgStamp;
  double Rnd(double a, double b) { return a + rnd.NextDouble() * (b - a); }
  bool Runs { get { return pet != null; } }
  bool Anybody { get { return two[0].at != At.Home || two[1].at != At.Home; } }
  One Other(One o) { return two[2 - o.who]; }

  TrayHost(bool login) {
    two[0].who = 1;
    two[1].who = 2;
    Trim();
    Log("started" + (login ? " by Windows" : "") + (Hidden ? ", hidden" : ""));
    startedAt = Now;
    bool fresh = !Files.Exists(Place.Of("pet_life.json"));
    findAt = startedAt + Rnd(2, 6) * 3600;
    if (!Hidden) {
      icon = new NotifyIcon();
      icon.Icon = Face(false);
      icon.Text = "Clawds";
      icon.ContextMenuStrip = new ContextMenuStrip();
      icon.ContextMenuStrip.Opening += delegate { Menu(); };
      icon.MouseUp += delegate(object o, MouseEventArgs e) {
        if (e.Button == MouseButtons.Left) TrayMenu.Open(icon);
      };
      Menu();
      icon.Visible = true;
      Hotkey();
    }
    if (login) {
      planAt = Now + Rnd(90, 240);
      notBefore = planAt;
    } else {
      planAt = Now + Rnd(30, 80) * 60;
      Up(two[0], true);
      bothAt = Now + (fresh ? 24 : 9);
      bothToday = true;
    }
    Power.Tell(delegate(bool gone) { if (!gone) notBefore = Math.Max(notBefore, Now + 60); });
    timer.Interval = 200;
    timer.Tick += delegate {
      try {
        Tick();
      } catch (Exception e) {
        Log("error " + e.GetType().Name + ": " + e.Message);
      }
    };
    timer.Start();
  }

  // ---------- up and home ----------
  static readonly string[] HOWS = { "jump", "rope", "balloon", "umbrella", "ladder", "spring", "heli", "hotair",
      "hero", "jetpack", "glide", "carpet", "bubble", "pigeon", "hopper" };
  string How() {
    string h;
    do
      h = rnd.Next(3) > 0 ? HOWS[rnd.Next(6)] : HOWS[6 + rnd.Next(HOWS.Length - 6)]; while (h == lastHow);
    lastHow = h;
    return h;
  }
  // where he comes over the edge (144 = 16 mm from the middle of the place they use), how fast to the side, which way he looks
  string Edge(string how, int who) {
    bool leap = how == "jump" || how == "spring";
    double x = (who == 1 ? -1 : 1) * Rnd(40, 260);
    return x.ToString("0", Inv) + " " + (leap ? Rnd(-60, 60) : 0).ToString("0", Inv) + " " +
        (rnd.Next(2) == 0 ? 1 : -1) + " 0 " + (leap || how == "ladder" ? 1 : 0) + " 0";
  }
  static string Ms(double t) { return ((long)(t * 1000)).ToString(Inv); }
  void Up(One o, bool asked) { Up(o, asked, null); }
  void Up(One o, bool asked, string how) {
    // first all the way home, then up again
    if (o.at == At.Coming || o.at == At.Up) return;
    if (o.at == At.Leaving || Runs && byeSaid) {
      o.wanted = true;
      return;
    }
    if (paused) Pause(false);
    if (how == null || Array.IndexOf(HOWS, how) < 0) how = How();
    o.wanted = false;
    o.at = At.Coming;
    o.t = Now;
    if (!Runs) {
      Start(o, asked ? "combo" : "self", how);
      return;
    }
    Send("visitor " + Ms(Now + 1.2) + " none " + how + " " + Edge(how, o.who));
    Log(Name(o) + " comes up too, by " + how);
  }
  void Start(One o, string why, string how) {
    byeSaid = false;
    full = false;
    string head = ++run + " ", say = "pet " + Ms(Now + 1.8) + " " + o.Face + " none " + Programs.MyNumber + " " +
        o.who + " " + why + " " + how + " " + Edge(how, o.who);
    try {
      pet = new Part(say, true, delegate(string l) { inbox.Enqueue(head + l); });
    } catch (Exception e) {
      Log("could not start: " + e.Message);
      pet = null;
      o.at = At.Home;
      return;
    }
    petAt = Now;
    Log(Name(o) + " comes up by " + how + (why == "self" ? ", by himself" : ""));
    Send("below -");
  }
  void Send(string l) { if (pet != null) pet.Say(l); }
  void HomeOne(One o) {
    o.wanted = false;
    if (o.at == At.Home || o.at == At.Leaving) return;
    if (Other(o).at == At.Home || Other(o).at == At.Leaving) {
      AllHome();
      return;
    }
    o.at = At.Leaving;
    o.t = Now;
    Send("bye " + o.who);
    Log(Name(o) + " is called home");
  }
  void AllHome() {
    two[0].wanted = two[1].wanted = false;
    bothToday = toysWanted = false;
    if (!Runs || byeSaid) return;
    byeSaid = true;
    foreach (One o in two)
      if (o.at != At.Home) {
        o.at = At.Leaving;
        o.t = Now;
      }
    Send("bye");
    Log("called home");
  }
  string Name(One o) { return cfg.NameOf(o.who); }
  void Toys() {
    if (paused) Pause(false);
    One a = two[0], b = two[1];
    if (a.at == At.Up || b.at == At.Up) {
      Send("toys toggle");
      return;
    }
    toysWanted = true;
    if (!Anybody) Up(a, true);
  }
  void Pause(bool on) {
    paused = on;
    Log(on ? "pause" : "goes on");
    if (on) AllHome();
    else {
      notBefore = Now + 60;
      planAt = Math.Max(planAt, notBefore);
    }
    if (icon != null) icon.Icon = Face(on);
  }
  void Quit() {
    if (ending) return;
    ending = true;
    endAt = Now + 14;
    AllHome();
  }

  // ================= five times a second =================
  void Tick() {
    double t = Now;
    string l;
    while (inbox.TryDequeue(out l)) {
      int k = l.IndexOf(' ');
      string h = l.Substring(0, k);
      l = l.Substring(k + 1).Trim();
      if (h == "s") Heard(l);
      else if (h == "ok") Answer(l);
      else if (h == run.ToString(Inv)) Line(l);
    }
    if (Runs && (t - pingAt > 2 || t < pingAt)) {
      pingAt = t;
      Send("ping");
    }
    foreach (One o in two) {
      if (o.at == At.Leaving && o.homeAt > 0 && t > o.homeAt + 0.6) {
        o.at = At.Home;
        o.homeAt = 0;
        Log(Name(o) + " is home");
      } else if (o.at == At.Coming && t - o.t > 25) {
        o.at = At.Up;
        Log(Name(o) + " is up");
      } else if (o.at == At.Leaving && o.homeAt == 0 && t - o.t > 60 && Runs) {
        o.at = At.Up;
        Log(Name(o) + " did not go");
      }
    }
    if (!ending) {
      foreach (One o in two)
        if (o.wanted && o.at == At.Home && !(Runs && byeSaid)) {
          if (Other(o).at == At.Coming) {
            o.wanted = false;
            bothToday = true;
            bothAt = Math.Max(bothAt, t + 4);
          } else Up(o, true);
        }
      Both(t);
      Alone(t);
    }
    SoundStep(t);
    if (toysWanted && (two[0].at == At.Up || two[1].at == At.Up)) {
      toysWanted = false;
      Send("toys open");
    }
    if (t - askAt > 0.6 || t < askAt) {
      askAt = t;
      Asked();
      Settings();
    }
    // something turns up at home: he tells about it next time
    if (t > findAt) {
      findAt = t + Rnd(4, 14) * 3600;
      if (!Anybody && !paused)
        try {
          string[] f = { "fish:boot", "fish:duck", "fish:bottle", "fish:key", "fish:crown", "fish", "ducks", "giant",
              "chest:key" };
          Files.Append(Place.Of("clawd_finds.txt"), Ms(t) + " " + f[rnd.Next(f.Length)] + "\n");
        } catch {
        }
    }
    if (ending && (!Runs || t > endAt)) End();
  }
  // the second one follows by himself
  void Both(double t) {
    if (!bothToday) return;
    One a = two[0].at == At.Up ? two[0] : two[1].at == At.Up ? two[1] : null;
    if (a == null) {
      if (!Anybody && !two[0].wanted && !two[1].wanted) bothToday = false;
      return;
    }
    One b = Other(a);
    if (b.at != At.Home) {
      bothToday = false;
      return;
    }
    if (t < bothAt || full || byeSaid) return;
    bothToday = false;
    Up(b, true);
  }
  // they come up by themselves now and then
  void Alone(double t) {
    if (paused || Anybody || Runs || asking || !cfg.alone || t < Math.Max(planAt, notBefore)) return;
    asking = true;
    try {
      new Part("petok", false, delegate(string l) { inbox.Enqueue("ok " + l); });
    } catch {
      asking = false;
      planAt = t + 1800;
    }
  }
  // is it a good moment? Not while a game runs, nobody is there, or he is typing
  void Answer(string l) {
    if (l == "__over") {
      asking = false;
      return;
    }
    if (!asking) return;
    asking = false;
    double t = Now;
    if (paused || ending || Anybody || Runs) return;
    if (!l.StartsWith("ok")) {
      planAt = t + Rnd(3, 6) * 60;
      return;
    }
    int who = rnd.Next(2) + 1;
    string how = null;
    bool both = false;
    Plan(out who, ref how, ref both);
    planAt = t + Rnd(30, 80) * 60;
    bothToday = both;
    bothAt = t + Rnd(30, 120);
    Up(two[who - 1], false, how);
  }
  // what he wrote down when he went home
  void Plan(out int who, ref string how, ref bool both) {
    who = rnd.Next(2) + 1;
    try {
      string p = Files.Read(Place.Of("pet_plan.json"));
      Match m = Regex.Match(p, "\"who\":([12])");
      if (m.Success) who = int.Parse(m.Groups[1].Value, Inv);
      m = Regex.Match(p, "\"how\":\"(\\w+)\"");
      if (m.Success) how = m.Groups[1].Value;
      both = p.Contains("\"both\":true");
      Files.Delete(Place.Of("pet_plan.json"));
    } catch {
    }
  }
  void PlanNext(double t) {
    planAt = t + Rnd(40, 100) * 60;
    notBefore = t + 25 * 60;
    try {
      Match m = Regex.Match(Files.Read(Place.Of("pet_plan.json")), "\"after\":(\\d+)");
      if (m.Success)
        planAt = Math.Min(t + 4 * 3600, Math.Max(notBefore, double.Parse(m.Groups[1].Value, Inv) / 1000));
    } catch {
    }
  }

  // ---------- what the pet says ----------
  void Line(string l) {
    string[] a = l.Split(' ');
    double t = Now;
    switch (a[0]) {
      case "landed":
        foreach (One o in two)
          if (o.at == At.Coming) {
            o.at = At.Up;
            Log(Name(o) + " is up");
          }
        break;
      case "up":
        if (a.Length > 1 && (a[1] == "1" || a[1] == "2")) {
          One o = two[a[1] == "1" ? 0 : 1];
          if (o.at == At.Coming) {
            o.at = At.Up;
            Log(Name(o) + " is up");
          }
        }
        break;
      case "down":
        {
          int w;
          double ms;
          if (a.Length > 2 && int.TryParse(a[1], out w) && (w == 1 || w == 2)
              && double.TryParse(a[2], NumberStyles.Float, Inv, out ms)) {
            One o = two[w - 1];
            o.at = At.Leaving;
            o.homeAt = Math.Max(t, ms / 1000);
            Log(Name(o) + " goes home" + (a.Length > 3 ? ", " + a[3] : ""));
          }
          break;
        }
      case "invite":
        {
          One o = two[0].at == At.Up ? two[1] : two[0];
          if (o.at == At.Home && !paused && !byeSaid) Up(o, false, a.Length > 1 ? a[1] : null);
          else Send("novisit busy");
          break;
        }
      case "scene":
        if (a.Length > 1) Send("scene no " + a[1] + " away");
        break;
      case "full":
        full = a.Length > 1 && a[1] == "1";
        break;
      case "busy":
        Log("another one is still there");
        break;
      case "log":
        Log("  " + l.Substring(4));
        break;
      case "__over":
        Over(t);
        break;
    }
  }
  void Over(double t) {
    int code = pet.ExitCode();
    pet.Dispose();
    bool lost = !byeSaid && (two[0].at == At.Up || two[1].at == At.Up || two[0].at == At.Coming
        || two[1].at == At.Coming);
    One back = two[0].at != At.Home ? two[0] : two[1];
    pet = null;
    byeSaid = false;
    foreach (One o in two) {
      o.at = At.Home;
      o.homeAt = 0;
    }
    Log(lost ? "it stopped by itself (" + code + ")" : "everybody is home");
    PlanNext(t);
    if (!lost || ending || paused) {
      crashes = 0;
      return;
    }
    if (++crashes < 3) back.wanted = true;
    else {
      Log("stopped three times: they stay home");
      planAt = t + 3600;
      notBefore = planAt;
      crashes = 0;
    }
  }

  // ---------- the beat ----------
  void SoundStep(double t) {
    bool want = Runs && !byeSaid && cfg.dance && !Hidden;
    if (want && sound == null && t > soundAt) {
      soundAt = t + 30;
      try {
        sound = new Part("sound", true, delegate(string l) { inbox.Enqueue("s " + l); });
        sound.StepBack();
      } catch (Exception e) {
        Log("no ears: " + e.Message);
        sound = null;
      }
    }
    if (!want && sound != null) Deaf();
  }
  void Deaf() {
    Part p = sound;
    sound = null;
    p.HangUp();
    p.Dispose();
    if (beat != "") {
      beat = "";
      Send(BeatTracker.OFF);
    }
  }
  void Heard(string l) {
    if (l == "__over") {
      if (sound != null) {
        sound.Dispose();
        sound = null;
        Send(BeatTracker.OFF);
      }
      return;
    }
    if (!l.StartsWith("beat ")) return;
    bool on = l.StartsWith("beat 1");
    if (on != (beat != "")) Log(on ? "music" : "no music");
    beat = on ? l : "";
    Send(l);
  }

  // ---------- asked from outside, settings, log ----------
  void Asked() {
    string q = Place.Of("ask.txt"), w;
    try {
      if (!Files.Exists(q)) return;
      w = Files.Read(q).Trim().ToLowerInvariant();
      Files.Delete(q);
    } catch {
      return;
    }
    string s = "ok";
    if (w == "up") UpBoth(6);
    else if (w == "home") AllHome();
    else if (w == "toys") Toys();
    else if (w == "pause") Pause(true);
    else if (w == "resume") Pause(false);
    else if (w == "quit") {
      s = "bye";
      Quit();
    } else if (w != "status") s = "not known: " + w;
    if (w == "status")
      s = "running" + (paused ? ", paused" : "") + "\r\n" + Name(two[0]) + ": " + Say(two[0]) + "\r\n" +
          Name(two[1]) + ": " + Say(two[1]) + "\r\ntoy box key: " + (key == null ? "none" : keyText) +
          "\r\nstarts with Windows: " + (StartWithWindows.On ? "yes" : "no") + "\r\nfolder: " + Place.Data;
    try {
      Files.Write(Place.Of("answer.tmp"), s);
      Files.Delete(Place.Of("answer.txt"));
      Files.Move(Place.Of("answer.tmp"), Place.Of("answer.txt"));
    } catch {
    }
  }
  // one after the other
  void UpBoth(double later) {
    if (paused) Pause(false);
    foreach (One o in two) if (o.at == At.Leaving) o.wanted = true;
    if (two[0].at == At.Up) Up(two[1], true);
    else if (two[1].at == At.Up) Up(two[0], true);
    else {
      if (!Anybody) Up(two[0], true);
      bothToday = true;
      bothAt = Now + later;
    }
  }
  static string Say(One o) {
    return o.at == At.Home ? "at home" : o.at == At.Up ? "on the screen" : o.at == At.Coming ? "coming up"
        : "going home";
  }
  void Settings() {
    try {
      long s = Files.ChangedAt(PetCfg.FilePath);
      if (s == cfgStamp) return;
      cfg = PetCfg.Load();
      cfgStamp = Files.ChangedAt(PetCfg.FilePath);
      if (!Hidden) Hotkey();
    } catch {
    }
  }
  static readonly object logLock = new object();
  void Log(string s) {
    try {
      lock (logLock)
        Files.Append(Place.Of("clawds.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", Inv) + "  " + s + "\r\n");
    } catch {
    }
  }
  void Trim() {
    try {
      string f = Place.Of("clawds.log");
      if (Files.Exists(f) && Files.Length(f) > 600000) {
        string t = Files.Read(f);
        Files.Write(f, t.Substring(t.IndexOf('\n', t.Length - 200000) + 1));
      }
    } catch {
    }
  }
  void End() {
    timer.Stop();
    if (sound != null) Deaf();
    if (pet != null) pet.End();
    if (key != null) key.Dispose();
    if (icon != null) {
      icon.Visible = false;
      icon.Dispose();
    }
    Log("ended");
    ExitThread();
  }

  // ================= the menu =================
  ToolStripMenuItem Item(string t, Action a) {
    ToolStripMenuItem m = new ToolStripMenuItem(t);
    if (a != null)
      m.Click += delegate { a(); };
    return m;
  }
  void Menu() {
    Settings();
    ToolStripItemCollection l = icon.ContextMenuStrip.Items;
    l.Clear();
    foreach (One o in two) {
      One x = o;
      bool up = o.at == At.Up || o.at == At.Coming;
      ToolStripMenuItem m = Item((up ? "Bring " : "Send ") + Name(o) + (up ? " home" : " up"), delegate {
        if (up) HomeOne(x);
        else Up(x, true);
      });
      if (o.at == At.Leaving) {
        m.Text = Name(o) + " is on the way home";
        m.Enabled = false;
      }
      l.Add(m);
    }
    bool all = two[0].at != At.Home && two[1].at != At.Home;
    l.Add(Item(all ? "Bring both home" : "Send both up", delegate {
      if (all) AllHome();
      else UpBoth(4);
    }));
    l.Add(new ToolStripSeparator());
    ToolStripMenuItem b = Item("Toy box", Toys);
    if (key != null) b.ShortcutKeyDisplayString = keyText;
    l.Add(b);
    ToolStripMenuItem p = Item("Pause (they stay home)", delegate { Pause(!paused); });
    p.Checked = paused;
    l.Add(p);
    l.Add(new ToolStripSeparator());
    ToolStripMenuItem s = Item("Settings", null);
    s.DropDownItems.Add(Item(cfg.owner == "" ? "My name..." : "My name: " + cfg.owner + "...", AskName));
    s.DropDownItems.Add(new ToolStripSeparator());
    Switches(s, new string[,] {
      { "alone", "They come up by themselves now and then" },
      { "talk", "They talk" },
      { "dance", "They dance to the beat of what the PC plays" },
      { "climbWindows", "They sit on windows" },
      { "hideForFullscreen", "They hide while something is full screen" } });
    s.DropDownItems.Add(new ToolStripSeparator());
    ToolStripMenuItem h = Item("Off until you switch it on:", null);
    h.Enabled = false;
    s.DropDownItems.Add(h);
    // what each of them opens: system/Allowed.cs
    Switches(s, new string[,] {
      { "readTyping", "They notice THAT you type, never what, and sit still meanwhile" },
      { "movies", "Movie night: they look for a YouTube video in your browser and watch along" },
      { "videoTitles", "...and may read the title of that video" },
      { "chatBar", "They look for the message box of the Claude app and sit on it" },
      { "flashPicture", "The big green toy may use one picture of your screen for its flash" },
      { "callCheck", "The big green toy waits while a microphone or camera is in use" },
      { "grabCursor", "They may take your mouse, rarely and gently" } });
    s.DropDownItems.Add(new ToolStripSeparator());
    ToolStripMenuItem w = Item("Start with Windows", delegate { StartWithWindows.Set(!StartWithWindows.On); });
    w.Checked = StartWithWindows.On;
    s.DropDownItems.Add(w);
    s.DropDownItems.Add(Item("Open their folder", delegate { Programs.OpenTheirFolder(); }));
    l.Add(s);
    l.Add(new ToolStripSeparator());
    l.Add(Item("Quit", Quit));
  }
  void Switches(ToolStripMenuItem to, string[,] k) {
    for (int i = 0; i < k.GetLength(0); i++) {
      string id = k[i, 0];
      ToolStripMenuItem m = Item(k[i, 1], delegate {
        PetCfg c = PetCfg.Load();
        c.Set(id, !c.Get(id));
        c.Save();
        Settings();
      });
      m.Checked = cfg.Get(id);
      to.DropDownItems.Add(m);
    }
  }
  void AskName() {
    using (Form f = new Form()) {
      f.Text = "Clawds";
      f.FormBorderStyle = FormBorderStyle.FixedDialog;
      f.MaximizeBox = f.MinimizeBox = false;
      f.StartPosition = FormStartPosition.CenterScreen;
      f.AutoScaleMode = AutoScaleMode.Dpi;
      f.Font = SystemFonts.MessageBoxFont;
      f.ClientSize = new Size(320, 118);
      f.TopMost = true;
      Label q = new Label();
      q.Text = "What should they call you?\r\n(Empty: they do without a name.)";
      q.SetBounds(14, 12, 292, 36);
      TextBox x = new TextBox();
      x.Text = cfg.owner;
      x.MaxLength = 16;
      x.SetBounds(14, 50, 292, 24);
      Button ok = new Button();
      ok.Text = "OK";
      ok.DialogResult = DialogResult.OK;
      ok.SetBounds(150, 82, 75, 26);
      Button no = new Button();
      no.Text = "Cancel";
      no.DialogResult = DialogResult.Cancel;
      no.SetBounds(231, 82, 75, 26);
      f.Controls.AddRange(new Control[] { q, x, ok, no });
      f.AcceptButton = ok;
      f.CancelButton = no;
      if (f.ShowDialog() == DialogResult.OK) {
        PetCfg c = PetCfg.Load();
        c.owner = Owner.Clean(x.Text);
        c.Save();
        Settings();
      }
    }
  }

  // ---------- his face, drawn here: no picture file ----------
  static Icon Face(bool grey) {
    int n = TrayPicture.Size;
    using (Bitmap b = new Bitmap(n, n)) {
      using (Graphics g = Graphics.FromImage(b)) {
        float u = n / 16f;
        g.SmoothingMode = SmoothingMode.None;
        using (SolidBrush o = new SolidBrush(grey ? Color.FromArgb(140, 140, 146) : Color.FromArgb(217, 119, 87))) {
          g.FillRectangle(o, 2 * u, 3 * u, 12 * u, 8 * u);
          g.FillRectangle(o, 0, 6 * u, 16 * u, 2 * u);
          foreach (int x in new int[] { 3, 5, 10, 12 }) g.FillRectangle(o, x * u, 11 * u, u, 3 * u);
        }
        g.FillRectangle(Brushes.Black, 5 * u, 5 * u, u, 2 * u);
        g.FillRectangle(Brushes.Black, 10 * u, 5 * u, u, 2 * u);
      }
      return TrayPicture.From(b);
    }
  }

  // ---------- the hotkey of the toy box ----------
  void Hotkey() {
    if (keyText == cfg.toyKey) return;
    keyText = cfg.toyKey;
    if (key != null) {
      key.Dispose();
      key = null;
    }
    if (keyText == "") return;
    HotKey k = new HotKey(keyText, Toys);
    if (k.Ok) key = k;
    else {
      k.Dispose();
      Log("the keys " + keyText + " are taken or not known: the toy box opens from the menu");
    }
  }
}
