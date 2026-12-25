// THE DESKTOP, as the Clawds sense it: monitors, the mouse, whether somebody is there. This is always on, except moving the mouse.
//
//   Desktop      the monitors and the clock
//   RealWorld    everything the brain of the Clawds may ask or do, in one list. (The brain only knows the interface IWorld in
//                clawd_pet.cs. In the self-test there is a made-up desktop behind it instead of this one: FakeWorld.)
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

static class Desktop {
  // Windows gives real pixels, and does not blow small pictures up
  public static void RealPixels() {
    Calls.SetProcessDPIAware();
  }

  // seconds since 1970
  public static double Clock { get { return (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds; } }

  public static Rectangle Everything { get { return SystemInformation.VirtualScreen; } }
  public static List<Rectangle> Screens {
    get {
      List<Rectangle> l = new List<Rectangle>();
      foreach (Screen s in Screen.AllScreens) l.Add(s.Bounds);
      return l;
    }
  }
  // the same without the taskbar
  public static List<Rectangle> WorkAreas {
    get {
      List<Rectangle> l = new List<Rectangle>();
      foreach (Screen s in Screen.AllScreens) l.Add(s.WorkingArea);
      return l;
    }
  }
  public static Rectangle WorkArea(Rectangle screen) {
    foreach (Screen s in Screen.AllScreens) {
      if (s.Bounds == screen) return s.WorkingArea;
    }
    return screen;
  }

  // main = the one they come up on: number <wanted>, or the main monitor of Windows
  public static List<MonInfo> Monitors(int wanted) {
    List<MonInfo> l = new List<MonInfo>();
    Screen[] all = Screen.AllScreens;
    foreach (Screen s in all) {
      MonInfo m = new MonInfo();
      m.scr = s.Bounds;
      m.work = s.WorkingArea;
      m.main = wanted >= 0 && wanted < all.Length ? s == all[wanted] : s.Primary;
      m.mm = MillimetresInAPixel(s);
      l.Add(m);
    }
    return l;
  }
  // a Clawd is as big in the hand on every monitor. 0 = the monitor does not say
  static float MillimetresInAPixel(Screen s) {
    IntPtr dc = Calls.CreateDC(s.DeviceName, null, null, IntPtr.Zero);
    if (dc == IntPtr.Zero) return 0;
    int mm = Calls.GetDeviceCaps(dc, 4);   // 4 = how wide it is, in millimetres
    Calls.DeleteDC(dc);
    return mm > 0 ? mm / (float)Math.Max(1, s.Bounds.Width) : 0;
  }
}

partial class RealWorld : IWorld, IFilmWorld {
  // a test on a real desktop: it may look, but it shows nothing and touches nothing
  public static bool Dry { get { return Files.Hidden; } }

  public double Now { get { return Desktop.Clock; } }
  public DateTime Local { get { return DateTime.Now; } }
  public List<MonInfo> Monitors() {
    return Desktop.Monitors(Place.Settings.monitor);
  }

  // ----- the mouse -----
  const int Left = 1, Right = 2, Middle = 4;
  bool leftWas, clicked;

  // only ever asked for these three buttons
  static bool MouseDown(int button) {
    if (button != Left && button != Right && button != Middle) return false;
    return !Dry && (Calls.GetAsyncKeyState(button) & 0x8000) != 0;
  }
  public bool LeftDown() {
    return MouseDown(Left);
  }
  public bool Buttons() {
    return MouseDown(Left) || MouseDown(Right) || MouseDown(Middle);
  }
  // once for every picture, so that a quick click is not missed
  public void Poll() {
    if (Dry) return;
    short state = Calls.GetAsyncKeyState(Left);
    bool down = (state & 0x8000) != 0, between = (state & 1) != 0;
    if (!leftWas && (down || between)) clicked = true;
    leftWas = down;
  }
  public bool LeftClicked() {
    bool c = clicked;
    clicked = false;
    return c;
  }
  public PointF Cursor() {
    Calls.Spot p;
    Calls.GetCursorPos(out p);
    return new PointF(p.x, p.y);
  }
  // can the pointer be seen? A game may hide it
  public bool Pointer() {
    Calls.Pointer p = new Calls.Pointer();
    p.size = Marshal.SizeOf(typeof(Calls.Pointer));
    return !Calls.GetCursorInfo(ref p) || (p.flags & 1) != 0;
  }
  // "He may take the mouse, rarely". OFF until you switch it on (grabCursor)
  public void SetCursor(float x, float y) {
    if (Dry || !Allowed.MoveMouse) return;
    Calls.SetCursorPos((int)Math.Round(x), (int)Math.Round(y));
    mouseWas = Cursor();
    mouseKnown = true;
  }

  // ----- is somebody there? -----
  readonly Person person = new Person();
  PointF mouseWas;
  bool mouseKnown;

  // Seconds since somebody touched the mouse or a key. Windows only tells the time of it (see clawd_pet_person.cs)
  public double IdleSec() {
    Calls.LastInput i = new Calls.LastInput();
    i.size = 8;
    Calls.GetLastInputInfo(ref i);
    PointF c = Cursor();
    bool moved = mouseKnown && c != mouseWas;
    mouseWas = c;
    mouseKnown = true;
    return person.Away(i.time, (uint)Environment.TickCount, moved || Buttons());
  }
  // does the PC play something? Then somebody is there, too (Sound.cs)
  public bool Sounding() {
    return Dry || SoundLevel.Plays;
  }

  // ----- somebody types (Typing.cs, off until you switch it on) -----
  KeyEar ear;
  bool wanted, tried;

  public bool Listen(bool on) {
    if (tried && on == wanted) return ear != null && ear.On == on;
    wanted = on;
    tried = true;
    try {
      if (ear == null) {
        if (!on) return true;
        ear = new KeyEar();
      }
      return ear.Listen(on);
    } catch {
      return false;
    }
  }
  public int Keys() {
    return ear == null ? 0 : ear.Count.Take();
  }
  public bool KeyHeld() {
    return ear != null && ear.Count.Held();
  }
  public bool Caret(out RectangleF r) {
    return OtherWindows.TextCursor(out r);
  }

  // ----- the windows of other programs (OtherWindows.cs) -----
  public List<PetWin> Windows() {
    List<PetWin> l = OtherWindows.All();
    if (eye != null) BarEye.AddTo(l, eye.Spot);
    return l;
  }
  public string Program(IntPtr h) {
    return OtherWindows.Program(h);
  }
  public int Front(Rectangle screen) {
    return OtherWindows.Covering(screen);
  }
  public bool Foreground(out IntPtr h, out RectangleF r) {
    h = OtherWindows.InFront;
    r = RectangleF.Empty;
    if (h == IntPtr.Zero || OtherWindows.IsOwn(h)) return false;
    r = OtherWindows.Bounds(h);
    return true;
  }
  public bool WinRect(IntPtr h, out RectangleF r, out bool gone) {
    if (!BarEye.IsBar(h)) return OtherWindows.Where(h, out r, out gone);
    // the message box of the Claude app: it goes along with its window
    r = RectangleF.Empty;
    gone = true;
    BarSpot b = eye == null ? null : eye.Spot;
    IntPtr app = BarEye.OwnerOf(h);
    if (b == null || b.own != app || !OtherWindows.Where(app, out r, out gone)) return false;
    gone = !OtherWindows.Shown(app);
    r = b.In(r);
    return true;
  }

  // ----- the message box of the Claude app (clawd_pet_bar.cs, off until you switch it on) -----
  BarEye eye;
  public void Eye(int ms, List<Rectangle> own, int body, int wide) {
    if (eye == null) {
      if (ms <= 0) return;
      eye = new BarEye(new ScreenBar());
    }
    eye.Want(ms, own, body, wide);
  }

  // ----- movie night (Browser.cs, off until you switch it on) -----
  FilmEye film;
  ScreenFilm page;
  public FilmNow Film(int ms, List<Rectangle> own) {
    if (Dry) return null;
    if (film == null) {
      if (ms <= 0) return null;
      page = new ScreenFilm();
      film = new FilmEye(page);
    }
    if (own != null) page.own = own;
    film.Want(ms);
    return ms <= 0 ? null : page.Where(film);
  }
  // one line for the log: how the looking went
  public string FilmWhy {
    get {
      if (film == null) return "never looked";
      return film.why + (film.Unsure ? " (unsure)" : "") + ", looks " + film.looks + ", asked " + film.asks + ", pictures " + film.bursts;
    }
  }
  public float Loud(bool on) {
    return Dry ? 0 : SoundLevel.Film(on);
  }

  public void Stop() {
    if (eye != null) eye.Stop();
    if (film != null) film.Stop();
  }
}

// what BarEye needs from the real screen
class ScreenBar : IBarSrc {
  readonly ScreenPiece piece = new ScreenPiece(delegate { return Allowed.ClaudeWindow; });

  public double Now { get { return Desktop.Clock; } }
  public Rectangle All { get { return Desktop.Everything; } }
  public List<PetWin> Windows() {
    return OtherWindows.All();
  }
  public RectangleF Bounds(IntPtr h) {
    return OtherWindows.Bounds(h);
  }
  public bool Veil(RectangleF at) {
    return OtherWindows.Shaded(at);
  }
  public int[] Grab(Rectangle g) {
    return piece.Look(g);
  }
  public void Wipe() {
    piece.Wipe();
  }
}

// the PC goes to sleep or wakes up: after that nobody comes up for a minute
static class Power {
  // asleep = called with true when it goes to sleep, with false when it is back
  public static void Tell(Action<bool> asleep) {
    Microsoft.Win32.SystemEvents.PowerModeChanged += delegate(object o, Microsoft.Win32.PowerModeChangedEventArgs e) {
      if (e.Mode != Microsoft.Win32.PowerModes.StatusChange) asleep(e.Mode == Microsoft.Win32.PowerModes.Suspend);
    };
  }
}
