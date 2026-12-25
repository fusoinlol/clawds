// Runs the brain (clawd_pet.cs) and shows its pictures, 15 to 120 times a second. This is "Clawds.exe pet".
// How a picture gets onto the screen is in system/OwnWindows.cs, what it hears and says in lines of text in clawds_host.cs.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

class PetApp : ApplicationContext {
  public readonly PetBrain Brain;
  // a test: the windows are made, but never shown
  public readonly bool Ghost;
  // a window has come up: put them in order again
  public bool Restack;
  // something on the screen looks different from the last look
  public bool Changed = true;
  // seconds since the start
  public double At;
  readonly RealWorld world;
  readonly int parent;
  readonly Pulse pulse;
  readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
  readonly Stopwatch clock = Stopwatch.StartNew();
  readonly Dictionary<string, PictureWindow> windows = new Dictionary<string, PictureWindow>();
  readonly ConcurrentQueue<string> inbox = new ConcurrentQueue<string>();
  double lastAt, changedAt, goneSaid, parentLook, settingsLook, orderAt, costAt, costWas;
  bool fast, saidGone, quiet, over;
  int errors;

  public PetApp(PetBrain brain, RealWorld world, int parent, bool listens) {
    Brain = brain;
    this.world = world;
    this.parent = parent;
    Ghost = RealWorld.Dry;
    // made early, so that a new window never makes a jump stumble
    foreach (string id in new string[] { "home", "toy0", "clawd2", "clawd1" })
      windows[id] = new PictureWindow(this, id);
    if (listens) Pipe.Listen(inbox.Enqueue);
    pulse = new Pulse(Beat);
    timer.Interval = 15;
    timer.Tick += delegate { if (!fast || clock.Elapsed.TotalSeconds - lastAt > 0.07) Beat(); };
    timer.Start();
    costWas = Programs.SecondsUsed;
    Pipe.Say("ready");
  }

  // an error never becomes an error box of Windows on somebody's screen
  void Beat() {
    try {
      Tick();
    } catch (Exception e) {
      errors++;
      string at = e.StackTrace == null ? "" : e.StackTrace.Split('\n')[0].Trim();
      Pipe.Say("log error " + e.GetType().Name + ": " + e.Message.Replace('\n', ' ') + " " + at);
      if (errors > 20) End();
    }
  }

  void Tick() {
    if (over) return;
    double now = clock.Elapsed.TotalSeconds;
    float dt = lastAt == 0 ? 0.016f : (float)Math.Min(0.1, now - lastAt);
    lastAt = now;
    string line;
    while (inbox.TryDequeue(out line)) {
      if (line == "__eof") Brain.Leave(false);
      else Brain.Command(line);
    }
    NowAndThen(now);
    world.Poll();
    Brain.Step(world.Now, dt);
    if (Brain.Gone != saidGone || now > goneSaid) {
      saidGone = Brain.Gone;
      goneSaid = now + 5;
      Pipe.Say("nobody " + (int)Brain.GoneFor);
    }
    while (Brain.Out.Count > 0) Pipe.Say(Brain.Out.Dequeue());
    if (Brain.Done) {
      End();
      return;
    }
    if (Brain.Still) {
      StandStill();
      return;
    }
    quiet = false;
    Paint(now);
    if (!Ghost && (Restack || now > orderAt)) InOrder(now);
    Speed(now);
  }

  void NowAndThen(double now) {
    // the little Clawd next to the clock is gone: they go home, too
    if (now > parentLook) {
      parentLook = now + 3;
      if (parent > 0 && !Programs.Lives(parent)) Brain.Leave(false);
    }
    if (now > settingsLook) {
      settingsLook = now + 5;
      try {
        if (Files.ChangedAt(PetCfg.FilePath) != Brain.C.stamp) Brain.C = PetCfg.Load();
      } catch {
      }
    }
    if (now > costAt) {
      double used = Programs.SecondsUsed;
      if (costAt > 0) {
        string share = ((used - costWas) / 600 * 100).ToString("0.0", CultureInfo.InvariantCulture);
        Pipe.Say("log cpu " + share + "% of one core, " + Programs.Megabytes + " MB (last 10 min)");
      }
      costWas = used;
      costAt = now + 600;
    }
  }

  // somebody takes a screenshot: everything stays exactly as it is, and no click lands on them
  void StandStill() {
    if (!quiet) {
      quiet = true;
      foreach (PictureWindow w in windows.Values) w.NoHit();
    }
    fast = false;
    Every(40);
    pulse.Set(false, false);
  }

  public void Paint(double now) {
    At = now;
    Changed = false;
    HashSet<string> used = new HashSet<string>();
    foreach (Layer l in Brain.Layers) {
      PictureWindow w;
      if (!windows.TryGetValue(l.id, out w)) windows[l.id] = w = new PictureWindow(this, l.id);
      w.Show1(l);
      used.Add(l.id);
    }
    foreach (PictureWindow w in windows.Values) { if (!used.Contains(w.id)) w.Hide1(); }
    if (Changed) changedAt = now;
  }

  // the last picture in the list is the one on top
  void InOrder(double now) {
    Restack = false;
    orderAt = now + 5;
    IntPtr above = IntPtr.Zero;
    for (int i = Brain.Layers.Count - 1; i >= 0; i--) {
      PictureWindow w = windows[Brain.Layers[i].id];
      if (w.Shown1) above = w.PutBehind(above);
    }
  }

  // how soon the next picture has to come
  void Speed(double now) {
    // nothing moves: 15 looks a second are enough
    bool still = now - changedAt > 0.25 && !Brain.Full;
    fast = Brain.Fast && !Brain.Hidden && !still;
    if (fast) Every(90);
    else if (Brain.Hidden) Every(250);
    else if (Brain.Sleeping) Every(100);
    else Every(still ? 66 : 40);
    pulse.Set(fast, Brain.Full);
  }
  void Every(int ms) { if (timer.Interval != ms) timer.Interval = ms; }

  // ----- the mouse on one of the pictures (system/OwnWindows.cs) -----
  public void Drag(string id, Point at) {
    if (id == "home") Brain.HomeGrab(at);
    else if (id.StartsWith("clawd")) Brain.UserGrab(at);
  }
  public void Click(string id, Point at, bool right) {
    if (id == "panel") {
      if (!right) Brain.PanelClick(at);
    } else if (ToyBox.Mine(id)) {
      return;
    } else if (right) {
      if (id != "catch") Brain.PanelOpen("now", id == "home");
    } else if (id == "home") {
      Brain.HomeClick();
    } else if (id.StartsWith("clawd")) { Brain.UserClick(at); }
  }

  void End() {
    if (over) return;
    over = true;
    timer.Stop();
    pulse.Stop();
    if (Brain.LifeOn) Brain.Life.Save();
    Pipe.Say("gone");
    foreach (PictureWindow w in windows.Values) w.Hide1();
    world.Stop();
    ExitThread();
  }
}
