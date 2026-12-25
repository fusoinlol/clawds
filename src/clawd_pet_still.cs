// Clawd the desktop pet: something lies over a whole screen. A screenshot tool does that too. If it counted as a full
// screen game, everything would be put down,
// and afterwards they would pop up from below. So:
//   2  a veil everybody knows (a screenshot tool, Alt+Tab, task view): they stand still and stay on the picture
//   1  a window nobody knows: the same for two seconds, it may be a screenshot tool too. After that their pictures go away. A window that
//      was there for a minute once is remembered (its program, never its title), and the next time they go at once
//   3  a real game: their pictures go away at once
// All that time the clock in here (tNow) stands still too.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

partial class PetBrain {
  public double lag;
  public double Wall { get { return tNow + lag; } }
  // nothing moves, and the pictures stay as they are (PetApp paints nothing)
  public bool Still;
  // how often, and how long the last time
  public int stills;
  public double stood;
  public const double UNKNOWN = 2, MINUTE = 60, PATIENCE = 90, SLEPT = 150;
  // wide = programs that were in front of everything for a minute
  bool froze, bored, covered, mouseStays, mouseJumps;
  int cover, noted;
  double oneAt, froAt, awayAt, clearAt, lag0, eyeRest = -99, beatWall;
  string front = "", veil = "";
  readonly HashSet<string> wide = new HashSet<string>();

  // a veil counts on whichever screen it is, anything else only on the main one and where one of them is
  int Cover() {
    int r = 0;
    foreach (Mon m in mons) {
      int f = W.Front(m.scr);
      if (f == 2) return 2;
      if (f > r && (!C.hideFullscreen || m == H || A.Out && A.mon == m || B.Out && B.mon == m)) r = f;
    }
    return r;
  }
  // only which program, never what is written on it
  string FrontName() {
    IntPtr h;
    RectangleF r;
    return W.Foreground(out h, out r) ? W.Program(h) : "";
  }
  bool Told(Buddy b) { return b.Out && b.announced && tNow < b.goneAt + 1; }
  bool Timed {
    get {
      return leaving || visitPending || Box.boom != null || A.Is("arrive") || B.Is("arrive") || B.Is("climbin")
          || A.Is("leave") || B.Is("leave") || Told(A) || Told(B);
    }
  }

  // true = nothing happens in this step
  bool Halt(double real, float dt) {
    int c = Cover();
    if (c == 1 && cover != 1) {
      WideRead();
      oneAt = real;
      front = FrontName();
    } else if (c == 1 && front != "" && real - oneAt > MINUTE) {
      wide.Add(front);
      if (real - oneAt > 3 * MINUTE) WideKeep(front);
    }
    // a game or a film: they stay (clawd_pet_full.cs)
    cover = c;
    if (!C.hideFullscreen && FullSense(real, c)) c = 0;
    if (c != 0) clearAt = real;
    else bored = false;
    bool timed = Done || Timed;
    covered = c == 3 || c == 1 && (real - oneAt > UNKNOWN || front != "" && wide.Contains(front)) || Hidden && c != 0;
    if (!froze) {
      if (c == 0 || Hidden || timed || c == 2 && bored) return false;
      froze = true;
      froAt = real;
      lag0 = lag;
      stills++;
      veil = (c == 2 ? "a screenshot or the like, " : c == 3 ? "a game, " : "a window over the screen, ") +
          FrontName();
      LetGoOfCursor(null, "veil");
      W.Eye(-1, null, 0, 0);
      Log("stands still " + c);
    }
    lag = Math.Max(lag0, real - tNow);
    if (covered && !Hidden) {
      Hidden = true;
      awayAt = real;
      Layers.Clear();
      W.Listen(false);
      Log("out of sight");
    }
    if (!timed && (c != 0 || Hidden && real - clearAt < 0.25)
        && (Hidden ? real - awayAt < MINUTE : real - froAt < PATIENCE)) {
      Still = !Hidden;
      Fast = false;
      Sleeping = Hidden;
      return true;
    }
    // a veil that does not go away: he goes on with his day under it
    if (!Hidden && c != 0 && !timed) bored = true;
    GoOn(real, dt);
    if (Hidden) {
      Hidden = false;
      if (c != 0) Hide(tNow);
    }
    return false;
  }
  void GoOn(double real, float dt) {
    // (longer than that only when the computer slept)
    froze = Still = false;
    stood = real - froAt;
    lag = lag0 + Math.Max(0, Math.Min(real - lag0 - tNow - dt, SLEPT));
    beatAnchor = beatWall - lag;
    // the mouse has been somewhere else meanwhile. Who hung on it is let go of where he hangs, and nobody is startled by its jump
    if ((A.surf == "held" || B.surf == "held" || Box.Hands) && !W.LeftDown()) mouseStays = true;
    else mouseJumps = true;
    A.HandRests();
    B.HandRests();
    Box.HandRests();
    curSpeed = 0;
    setPending = false;
    W.LeftClicked();
    W.Keys();
    // the veil may still be fading away: windows and chat box are where they were for a moment longer
    winsAt = tNow + 0.1;
    barRAt = -1;
    eyeRest = tNow + 0.7;
    eyeToldAt = -9;
    string t = "stood still for " + stood.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) +
        " s: " + veil + (Hidden ? ", out of sight" : "");
    Log(t);
    if (noted++ < 60) Out.Enqueue("log " + t);
  }
  PointF Mouse() {
    PointF c = W.Cursor();
    if (mouseStays) {
      mouseStays = false;
      mouseJumps = true;
      return cur;
    }
    if (mouseJumps) {
      mouseJumps = false;
      cur = c;
    }
    return c;
  }
}
partial class Buddy {
  public void HandRests() {
    hvN = 0;
    holdInit = false;
  }
}
partial class ToyBox {
  public void HandRests() { hn = 0; }
}

// ---------------- the real desktop: which window is what. Only class and program, never a title ----------------
static class Veils {
  // programs that take pictures of the screen, or lie over all of it for a moment to measure or pick something
  static readonly HashSet<string> TOOLS =
      new HashSet<string>(("snippingtool screensketch sharex greenshot lightshot flameshot picpick snagit32 snagitcapture snagiteditor snipaste screenpresso monosnap gyazo gyazowin puush hypersnap winsnap fscapture " +
      "screenshotcaptor ksnip lightscreen screenrec droplr joxi nimbus powertoys.powerocr powertoys.colorpickerui powertoys.measuretoolui powertoys.zoomit powertoys.cropandlock zoomit zoomit64 gamebar gamebarftserver nvidia_share nvidia_overlay").Split(' '));
  // Windows itself. Alt+Tab and the task view lie over everything but the taskbar; Start, search and the like only
  // sit in a corner, whatever their windows say
  static readonly HashSet<string> SHELL =
      new HashSet<string>("MultitaskingViewFrame TaskSwitcherWnd TaskSwitcherOverlayWnd XamlExplorerHostIslandWindow".Split(' '));
  static readonly HashSet<string> NEVER =
      new HashSet<string>("Progman WorkerW Shell_TrayWnd Shell_SecondaryTrayWnd NotifyIconOverflowWindow ForegroundStaging".Split(' '));
  static readonly HashSet<string> CORNER =
      new HashSet<string>("startmenuexperiencehost searchapp searchui searchhost shellexperiencehost textinputhost peopleexperiencehost".Split(' '));

  // 0 never counts, 1 an ordinary window, 2 a veil when it covers a screen (with or without the taskbar), 4 always a
  // veil (Win+Shift+S: that program does nothing else)
  public static int Kind(string cls, string prog) {
    if (NEVER.Contains(cls) || CORNER.Contains(prog)) return 0;
    if (prog == "screenclippinghost") return 4;
    return SHELL.Contains(cls) || TOOLS.Contains(prog.Replace(' ', '_')) ? 2 : 1;
  }
  // what the window in front (of this kind, there) means for this screen: 0 nothing, 1 an unknown one covers it, 2 a
  // veil, 3 a game (Windows says so itself)
  // work = that screen without the taskbar: the picture of Alt+Tab leaves the taskbar free
  public static int Judge(int kind, RectangleF r, Rectangle scr, Rectangle work, bool game) {
    if (kind == 0) return 0;
    if (kind == 4) return 2;
    bool all = Covers(r, scr);
    if (kind == 2) return all || Covers(r, work) ? 2 : 0;
    if (game && r.IntersectsWith(scr)) return 3;
    return all ? 1 : 0;
  }
  // What a window in the list of Windows is for the two of them. null = nothing, they do not see it. soft = something
  // of Windows that comes and goes: Alt+Tab
  // when its picture is smaller than the screen, the little pictures over the taskbar, every menu of a right click,
  // whatever the desktop itself shows without a title bar,
  // the frame of a screenshot tool. It hides what is behind it, but nothing stands on it and nobody has to get up for
  // it.  whole = it covers a screen, young = it was not there two seconds ago
  static readonly HashSet<string> FLY =
      new HashSet<string>("TaskListThumbnailWnd TaskListOverlayWnd LivePreview TopLevelWindowForOverflowXamlIsland Xaml_WindowedPopupClass #32768 SysShadow tooltips_class32".Split(' '));
  public static PetWin Sort(string cls, string prog, bool tool, bool caption, bool titled, RectangleF b, bool whole,
      bool young) {
    // a veil is no wall and no roof; what nobody knows may be one, for two seconds
    if (NEVER.Contains(cls) && cls != "ForegroundStaging" || cls == "Windows.UI.Core.CoreWindow" || b.Width < 40
        || b.Height < 30)
      return null;
    int kind = Kind(cls, prog);
    if (whole && (kind != 1 || young)) return null;
    PetWin w = new PetWin();
    w.cls = cls;
    w.r = b;
    w.soft = SHELL.Contains(cls) || FLY.Contains(cls) || cls == "ForegroundStaging" || kind == 4
        || CORNER.Contains(prog) || !caption && (prog == "explorer" || TOOLS.Contains(prog.Replace(' ', '_')));
    w.perchable = !w.soft && !tool && titled && b.Width >= 150 && b.Height >= 80;
    return w;
  }
  public static bool Covers(RectangleF r, Rectangle scr) {
    return r.Left <= scr.Left && r.Top <= scr.Top && r.Right >= scr.Right && r.Bottom >= scr.Bottom;
  }
  public static bool Whole(RectangleF r) {
    foreach (Rectangle s in Desktop.Screens) if (Covers(r, s)) return true;
    return false;
  }
}
