// THE WINDOWS OF OTHER PROGRAMS: where they are, and which program they belong to. The Clawds climb on them, walk
// behind them and stay out of the way of a game, so they have to know that. This is always on.
//
//   What is read:   place and size, in front of or behind which other window, maximized or put away, whether it has a frame,
//                   the kind of window (its "class", such as Shell_TrayWnd for the taskbar), the file name of its program
//                   (chrome, code, ...), and whether it has a title at all.
//   What is not:    the title itself (one exception with a switch of its own: Browser.cs), and anything inside a window.
//   Written down:   the file name of a program whose window they were on or that covered a whole screen, in clawds.log.
//                   Of windows they like to sit on, and of programs that were in front for a long time, also in what they
//                   remember (pet_life.json, pet_toys.txt). pet_full.txt has only numbers of windows and times.
//   No other window is ever moved, closed, resized or written into.
// The rules for what counts as a wall, a floor or a game are in clawd_pet_still.cs (class Veils).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

static class OtherWindows {
  const int Style = -16, MoreStyle = -20;
  const int Frame = 0xC00000, Child = 0x40000000, LittleTool = 0x80, MouseGoesThrough = 0x20, NeverActive = 0x8000000;

  // the Clawds' own windows, which don't count as other ones
  static readonly HashSet<IntPtr> own = new HashSet<IntPtr>();
  public static void AddOwn(IntPtr h) {
    lock (own) own.Add(h);
  }
  public static bool IsOwn(IntPtr h) {
    lock (own) return own.Contains(h);
  }
  // those of them that can be seen, for FlashPicture
  public static List<IntPtr> Own() {
    int me = Programs.MyNumber;
    List<IntPtr> l = new List<IntPtr>();
    Calls.EnumWindows(delegate(IntPtr h, IntPtr unused) {
      int process;
      Calls.GetWindowThreadProcessId(h, out process);
      if (process == me && Calls.IsWindowVisible(h)) l.Add(h);
      return true;
    }, IntPtr.Zero);
    return l;
  }

  // ----- one window -----
  public static RectangleF Bounds(IntPtr h) {
    Calls.Box b;
    // 9 = without the invisible border Windows draws around it
    if (Calls.DwmGetWindowAttribute(h, 9, out b, Marshal.SizeOf(typeof(Calls.Box))) != 0) Calls.GetWindowRect(h, out b);
    return RectangleF.FromLTRB(b.left, b.top, b.right, b.bottom);
  }
  static RectangleF Whole(IntPtr h) {
    Calls.Box b;
    return Calls.GetWindowRect(h, out b) ? RectangleF.FromLTRB(b.left, b.top, b.right, b.bottom) : RectangleF.Empty;
  }
  // it exists, but Windows does not show it (another virtual desktop)
  static bool Cloaked(IntPtr h) {
    int v;
    return Calls.DwmGetWindowAttribute(h, 14, out v, 4) == 0 && v != 0;
  }
  static string Kind(IntPtr h) {
    StringBuilder s = new StringBuilder(128);
    Calls.GetClassName(h, s, 128);
    return s.ToString();
  }
  public static bool HasFrame(IntPtr h) {
    return (Calls.GetWindowLong(h, Style) & Frame) == Frame;
  }
  public static bool HasTitle(IntPtr h) {
    return Calls.GetWindowTextLength(h) > 0;
  }
  // it is there and can be seen
  public static bool Shown(IntPtr h) {
    return Calls.IsWindow(h) && Calls.IsWindowVisible(h) && !Calls.IsIconic(h) && !Cloaked(h);
  }
  // where it is now. false = there is no such window any more. gone = it is there, but nobody can stand on it
  public static bool Where(IntPtr h, out RectangleF r, out bool gone) {
    r = RectangleF.Empty;
    gone = true;
    if (!Calls.IsWindow(h)) return false;
    gone = !Shown(h) || Calls.IsZoomed(h);
    r = Bounds(h);
    return true;
  }
  // the part inside its frame
  public static Rectangle Inside(IntPtr h) {
    Calls.Box b;
    if (!Shown(h) || !Calls.GetClientRect(h, out b)) return Rectangle.Empty;
    Calls.Spot corner = new Calls.Spot();
    Calls.ClientToScreen(h, ref corner);
    return new Rectangle(corner.x, corner.y, b.right, b.bottom);
  }

  // ----- which program it belongs to: the file name in small letters, without .exe -----
  class Known {
    public string name = "";
    public double at;
  }
  static readonly Dictionary<IntPtr, Known> names = new Dictionary<IntPtr, Known>();

  // asked once for each window and remembered for five minutes
  public static string Program(IntPtr h) {
    double now = Desktop.Clock;
    lock (names) {
      Known k;
      if (names.TryGetValue(h, out k) && Math.Abs(now - k.at) < 300) return k.name;
      if (names.Count > 400) names.Clear();
      k = new Known();
      k.at = now;
      int process;
      Calls.GetWindowThreadProcessId(h, out process);
      IntPtr p = Calls.OpenProcess(0x1000, false, process);   // 0x1000 = "may ask for its name", nothing more
      if (p != IntPtr.Zero) {
        StringBuilder s = new StringBuilder(600);
        int n = 600;
        try {
          if (Calls.QueryFullProcessImageName(p, 0, s, ref n)) k.name = Path.GetFileNameWithoutExtension(s.ToString()).ToLowerInvariant();
        } catch { }
        Calls.CloseHandle(p);
      }
      names[h] = k;
      return k.name;
    }
  }

  // ----- all of them, front to back -----
  public static List<PetWin> All() {
    List<PetWin> l = new List<PetWin>();
    Calls.EnumWindows(delegate(IntPtr h, IntPtr unused) {
      PetWin w = One(h);
      if (w != null) l.Add(w);
      return true;
    }, IntPtr.Zero);
    return l;
  }
  // null = nothing for them: they do not see it
  static PetWin One(IntPtr h) {
    if (IsOwn(h) || !Calls.IsWindowVisible(h) || Calls.IsIconic(h) || Cloaked(h)) return null;
    int more = Calls.GetWindowLong(h, MoreStyle);
    if ((more & MouseGoesThrough) != 0) return null;   // the picture of some other program over everything
    RectangleF b = Bounds(h);
    if (b.Width < 40 || b.Height < 30) return null;
    string kind = Kind(h), program = Program(h);
    bool tool = (more & LittleTool) != 0, whole = Veils.Whole(b);
    PetWin w = Veils.Sort(kind, program, tool, HasFrame(h), HasTitle(h), b, whole, whole && Young(h));
    if (w == null) return null;
    w.h = h;
    w.max = Calls.IsZoomed(h) || FillsAScreen(b);
    w.claude = Allowed.ClaudeWindow && kind == "Chrome_WidgetWin_1" && !tool && b.Width >= 380 && b.Height >= 300 && program == "claude";
    return w;
  }
  static bool FillsAScreen(RectangleF b) {
    foreach (Rectangle w in Desktop.WorkAreas) {
      if (Veils.Covers(b, w)) return true;
    }
    return false;
  }

  // it covers a whole screen, and it was not there two seconds ago: it may be a screenshot tool
  static readonly Dictionary<IntPtr, double[]> seen = new Dictionary<IntPtr, double[]>();   // first and last time it was seen
  static bool Young(IntPtr h) {
    double now = Desktop.Clock;
    lock (seen) {
      double[] a;
      if (!seen.TryGetValue(h, out a) || now - a[1] > 3 || now < a[0]) {
        if (seen.Count > 200) seen.Clear();
        seen[h] = a = new double[] { now, now };
      }
      a[1] = now;
      return now - a[0] < PetBrain.UNKNOWN;
    }
  }

  // ----- the one in front -----
  public static IntPtr InFront { get { return Calls.GetForegroundWindow(); } }

  static IntPtr frontWas;
  static double frontAt = -9;
  static int frontKind;
  static RectangleF frontAreaNow;
  static bool frontGame;

  // Does the window in front cover this screen? The answers are in Veils.Judge: 0 no, 1 something, 2 a screenshot tool, 3 a game.
  // Looked at properly when another window comes to the front, and five times a second
  public static int Covering(Rectangle screen) {
    IntPtr h = InFront;
    if (h == IntPtr.Zero) return 0;
    double now = Desktop.Clock;
    if (h != frontWas || Math.Abs(now - frontAt) > 0.2) {
      frontWas = h;
      frontAt = now;
      bool mine = IsOwn(h);
      string program = mine ? "" : Program(h);
      frontKind = mine ? 0 : Veils.Kind(Kind(h), program);
      frontAreaNow = Whole(h);
      if (frontKind == 2 && !Veils.Whole(frontAreaNow) && CoversElsewhere(program)) frontKind = 4;
      int state;   // Windows' own answer: 3 = a game has the screen to itself, 4 = a presentation
      frontGame = frontKind == 1 && Calls.SHQueryUserNotificationState(out state) == 0 && (state == 3 || state == 4);
    }
    return Veils.Judge(frontKind, frontAreaNow, screen, Desktop.WorkArea(screen), frontGame);
  }
  // a screenshot tool is in front with a small window: does another one of its windows lie over a screen?
  static bool CoversElsewhere(string program) {
    bool yes = false;
    Calls.EnumWindows(delegate(IntPtr h, IntPtr unused) {
      if (!Calls.IsWindowVisible(h) || Calls.IsIconic(h) || !Veils.Whole(Whole(h)) || Cloaked(h) || Program(h) != program) return true;
      yes = true;
      return false;
    }, IntPtr.Zero);
    return yes;
  }
  // full screen, a game or a presentation, as Windows itself says
  public static bool Busy {
    get {
      int state;
      return Calls.SHQueryUserNotificationState(out state) == 0 && (state == 2 || state == 3 || state == 4);
    }
  }
  // something lies over this place just now, so a look at the pixels there would not show the page
  public static bool Shaded(RectangleF at) {
    IntPtr h = InFront;
    if (h == IntPtr.Zero || IsOwn(h)) return false;
    string program = Program(h);
    int kind = Veils.Kind(Kind(h), program);
    if (kind == 0 || kind == 1 && program == "claude") return false;
    if (kind == 4) return true;
    RectangleF r = Whole(h);
    foreach (Rectangle s in Desktop.Screens) {
      if (Veils.Covers(r, kind == 2 ? Desktop.WorkArea(s) : s) && (at.IsEmpty || at.IntersectsWith(s))) return true;
    }
    return false;
  }

  // ----- is there a game behind the window in front, or put away in the taskbar? -----
  // Windows without a frame that fill a screen. Nobody comes up by himself then
  public static List<IntPtr> GamesBehind() {
    List<IntPtr> l = new List<IntPtr>();
    IntPtr front = InFront;
    Calls.EnumWindows(delegate(IntPtr h, IntPtr unused) {
      if (h != front && Calls.IsWindowVisible(h) && LooksLikeAGame(h)) l.Add(h);
      return true;
    }, IntPtr.Zero);
    return l;
  }
  static bool LooksLikeAGame(IntPtr h) {
    int style = Calls.GetWindowLong(h, Style), more = Calls.GetWindowLong(h, MoreStyle);
    if ((style & Frame) == Frame || (style & Child) != 0) return false;
    if ((more & (LittleTool | MouseGoesThrough | NeverActive)) != 0 || !HasTitle(h)) return false;
    RectangleF r = Whole(h);
    if (Calls.IsIconic(h)) {
      Calls.Placement p = new Calls.Placement();
      p.length = Marshal.SizeOf(typeof(Calls.Placement));
      if (!Calls.GetWindowPlacement(h, ref p)) return false;
      r = RectangleF.FromLTRB(p.normal.left, p.normal.top, p.normal.right, p.normal.bottom);
    }
    return Veils.Whole(r) && !Cloaked(h) && Veils.Kind(Kind(h), Program(h)) == 1;
  }

  // ----- the blinking text cursor -----
  // They look at it while you write. Part of the switch "readTyping". Its place only, not the text around it
  public static bool TextCursor(out RectangleF r) {
    r = RectangleF.Empty;
    IntPtr h = InFront;
    if (!Allowed.Typing || h == IntPtr.Zero) return false;
    int process;
    int thread = Calls.GetWindowThreadProcessId(h, out process);
    Calls.ThreadWindows w = new Calls.ThreadWindows();
    w.size = Marshal.SizeOf(typeof(Calls.ThreadWindows));
    if (!Calls.GetGUIThreadInfo(thread, ref w) || w.caret == IntPtr.Zero) return false;
    Calls.Spot p;
    p.x = w.caretBox.left;
    p.y = w.caretBox.top;
    if (!Calls.ClientToScreen(w.caret, ref p) || p.x == 0 && p.y == 0) return false;
    r = new RectangleF(p.x, p.y, Math.Max(1, w.caretBox.right - w.caretBox.left), Math.Max(8, w.caretBox.bottom - w.caretBox.top));
    return true;
  }
}
