// THE CLAWDS' OWN WINDOWS. Every picture of them is a small window without a frame, on top of the others.
// The mouse goes through it, unless it is right over something that can be picked up. It never takes the keyboard away
// from the program you are working in, and it has no button in the taskbar.
//
//   PictureWindow   one picture on the screen
//   Pulse           a beat in step with the monitor, so that they move smoothly
//   HotKey          the keys that open the toy box
//   TrayPicture     the little Clawd next to the clock as an icon
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

class PictureWindow : Form {
  const int Layered = 0x80000, MouseGoesThrough = 0x20, LittleTool = 0x80, NeverActive = 0x8000000, OnTop = 0x8;
  const int MoreStyle = -20, MouseActivate = 0x21, DontActivate = 3;
  const int OutOfSight = 0, ShowWithoutFocus = 4;

  readonly PetApp app;
  public readonly string id;
  public bool Shown1;
  IntPtr mem, dib, bits, old;
  Bitmap paper;
  int roomW, roomH;
  bool takesMouse;
  // what is on the screen now: nothing is sent twice
  string lastKey;
  Rectangle lastPlace;
  int lastAlpha = -1;
  long lastSum;
  double newAt, lookAt;
  int[] row = new int[256];

  public PictureWindow(PetApp app, string id) {
    this.app = app;
    this.id = id;
    FormBorderStyle = FormBorderStyle.None;
    ShowInTaskbar = false;
    StartPosition = FormStartPosition.Manual;
    TopMost = true;
    Location = new Point(-32000, -32000);
    Size = new Size(64, 64);
    Cursor = Cursors.Hand;
    OtherWindows.AddOwn(Handle);
  }
  protected override bool ShowWithoutActivation { get { return true; } }
  protected override CreateParams CreateParams {
    get {
      CreateParams p = base.CreateParams;
      p.ExStyle |= Layered | MouseGoesThrough | LittleTool | NeverActive | OnTop;
      return p;
    }
  }
  protected override void WndProc(ref Message m) {
    if (m.Msg == MouseActivate) {
      m.Result = (IntPtr)DontActivate;
      return;
    }
    base.WndProc(ref m);
  }

  // ----- room for a picture this big -----
  void Room(int w, int h) {
    if (w <= roomW && h <= roomH) return;
    int nw = Math.Max(roomW, (w + 63) / 64 * 64), nh = Math.Max(roomH, (h + 63) / 64 * 64);
    Free();
    roomW = nw;
    roomH = nh;
    IntPtr screen = Calls.GetDC(IntPtr.Zero);
    mem = Calls.CreateCompatibleDC(screen);
    Calls.ReleaseDC(IntPtr.Zero, screen);
    Calls.BitmapInfo i = new Calls.BitmapInfo();
    i.size = 40;
    i.w = roomW;
    i.h = -roomH;
    i.planes = 1;
    i.bits = 32;
    dib = Calls.CreateDIBSection(mem, ref i, 0, out bits, IntPtr.Zero, 0);
    old = Calls.SelectObject(mem, dib);
    paper = new Bitmap(roomW, roomH, roomW * 4, PixelFormat.Format32bppPArgb, bits);
    lastKey = null;
  }
  void Free() {
    if (paper != null) paper.Dispose();
    paper = null;
    if (mem == IntPtr.Zero) return;
    Calls.SelectObject(mem, old);
    Calls.DeleteObject(dib);
    Calls.DeleteDC(mem);
    mem = IntPtr.Zero;
  }
  IntPtr RowAt(int y) {
    return new IntPtr(bits.ToInt64() + (long)y * roomW * 4);
  }

  // ----- show this picture -----
  public void Show1(Layer l) {
    SetHit(l.hit && !app.Brain.Blind);
    bool same = Shown1 && l.r == lastPlace && l.alpha == lastAlpha;
    if (same && l.key != null && l.key == lastKey) return;
    // this one sits still while the other one walks: a look 20 times a second is enough, the first change brings the full speed back
    if (same && !app.Brain.Full && app.At - newAt > 0.15 && app.At - lookAt < 0.045 && app.At >= lookAt) return;
    lookAt = app.At;
    int w = l.r.Width, h = l.r.Height;
    Room(w, h);
    bool ready = l.raw != null && l.raw.Length >= w * h;   // already painted, dot by dot (the big green toy)
    if (ready) {
      for (int y = 0; y < h; y++) Pixels.Write(l.raw, y * w, RowAt(y), w);
    } else if (!(Shown1 && l.key != null && l.key == lastKey && l.r.Size == lastPlace.Size)) {
      Draw(l, w, h);
    }
    Calls.GdiFlush();
    long sum = ready ? lastSum + 1 : Sum(w, h);
    if (same && sum == lastSum) {   // the same picture at the same place: the screen has it already
      lastKey = l.key;
      return;
    }
    lastSum = sum;
    newAt = app.At;
    app.Changed = true;
    Send(l, w, h);
    lastKey = l.key;
    lastPlace = l.r;
    lastAlpha = l.alpha;
    if (Shown1) return;
    Shown1 = true;
    app.Restack = true;
    if (!app.Ghost) Calls.ShowWindow(Handle, ShowWithoutFocus);
  }
  void Draw(Layer l, int w, int h) {
    using (Graphics g = Graphics.FromImage(paper)) {
      g.SetClip(new Rectangle(0, 0, w, h));
      g.CompositingMode = CompositingMode.SourceCopy;
      g.FillRectangle(Brushes.Transparent, 0, 0, w, h);
      g.CompositingMode = CompositingMode.SourceOver;
      g.TranslateTransform(-l.r.X, -l.r.Y);
      l.draw(g);
      g.Flush(FlushIntention.Sync);
    }
  }
  void Send(Layer l, int w, int h) {
    IntPtr screen = Calls.GetDC(IntPtr.Zero);
    Calls.Spot at, from = new Calls.Spot();
    at.x = l.r.X;
    at.y = l.r.Y;
    Calls.Size size;
    size.w = w;
    size.h = h;
    Calls.Blend b = new Calls.Blend();
    b.alpha = (byte)Math.Max(0, Math.Min(255, l.alpha));
    b.format = 1;   // every dot has its own transparency
    Calls.UpdateLayeredWindow(Handle, screen, ref at, ref size, mem, ref from, 0, ref b, 2);
    Calls.ReleaseDC(IntPtr.Zero, screen);
  }
  // one number for the whole picture, to see whether it has changed
  long Sum(int w, int h) {
    if (row.Length < w) row = new int[(w + 255) / 256 * 256];
    long q = 17;
    for (int y = 0; y < h; y++) {
      Pixels.Read(RowAt(y), row, 0, w);
      for (int i = 0; i < w; i++) q = unchecked(q * 31 + row[i]);
    }
    return q;
  }

  public void Hide1() {
    if (!Shown1) return;
    Shown1 = false;
    app.Changed = true;
    lastKey = null;
    SetHit(false);
    if (!app.Ghost) Calls.ShowWindow(Handle, OutOfSight);
    if (roomW * roomH > 2500000) {   // as big as a monitor: not kept
      Free();
      roomW = roomH = 0;
    }
  }
  // right behind this other window of theirs. Zero = on top of everything
  public IntPtr PutBehind(IntPtr other) {
    Calls.SetWindowPos(Handle, other == IntPtr.Zero ? new IntPtr(-1) : other, 0, 0, 0, 0, 0x1 | 0x2 | 0x10);   // size, place and focus stay
    return Handle;
  }

  // ----- the mouse -----
  public void NoHit() {
    SetHit(false);
  }
  void SetHit(bool on) {
    if (on == takesMouse) return;
    takesMouse = on;
    int style = Calls.GetWindowLong(Handle, MoreStyle);
    Calls.SetWindowLong(Handle, MoreStyle, on ? style & ~MouseGoesThrough : style | MouseGoesThrough);
  }
  Point downAt;
  bool down;
  protected override void OnMouseDown(MouseEventArgs e) {
    if (e.Button != MouseButtons.Left) return;
    down = true;
    downAt = Control.MousePosition;
    Capture = true;
    if (app.Brain.Box.Press(id, downAt)) down = false;
  }
  protected override void OnMouseMove(MouseEventArgs e) {
    if (!down) return;
    Point p = Control.MousePosition;
    if (Math.Abs(p.X - downAt.X) + Math.Abs(p.Y - downAt.Y) <= 5) return;
    down = false;
    app.Drag(id, downAt);
  }
  protected override void OnMouseUp(MouseEventArgs e) {
    Capture = false;
    if (e.Button == MouseButtons.Right) {
      app.Click(id, Control.MousePosition, true);
    } else if (down) {
      down = false;
      app.Click(id, Control.MousePosition, false);
    }
  }
  protected override void Dispose(bool all) {
    Free();
    base.Dispose(all);
  }
}

// A thread of its own waits for each new picture of the monitor and posts one beat at a time to the window thread, so mouse
// and window messages always get their turn. full = every picture of the monitor, otherwise about 60 a second.
// If the monitor sleeps and stops beating, the ordinary timer in PetApp carries on.
class Pulse : NativeWindow {
  const int Beat = 0x8001;
  readonly Action tick;
  readonly ManualResetEvent go = new ManualResetEvent(false);
  int waiting;
  volatile bool on, full, over;
  long last;

  public Pulse(Action tick) {
    this.tick = tick;
    CreateParams p = new CreateParams();
    p.Parent = new IntPtr(-3);
    CreateHandle(p);
    Thread t = new Thread(Loop);
    t.IsBackground = true;
    t.Priority = ThreadPriority.AboveNormal;
    t.Start();
  }
  public void Set(bool on, bool full) {
    this.full = full;
    if (on == this.on) return;
    this.on = on;
    if (on) {
      Calls.timeBeginPeriod(1);
      go.Set();
    } else {
      go.Reset();
      Calls.timeEndPeriod(1);
    }
  }
  public void Stop() {
    Set(false, false);
    over = true;
    go.Set();
    DestroyHandle();
  }
  static double Ms(long ticks) {
    return ticks * 1000.0 / Stopwatch.Frequency;
  }
  void Loop() {
    while (true) {
      go.WaitOne();
      if (over) return;
      long a = Stopwatch.GetTimestamp();
      Calls.DwmFlush();
      long b = Stopwatch.GetTimestamp();
      if (Ms(b - a) < 0.4) Thread.Sleep(4);
      if (!full && Ms(b - last) < 12) continue;
      last = b;
      if (Interlocked.CompareExchange(ref waiting, 1, 0) == 0) Calls.PostMessage(Handle, Beat, IntPtr.Zero, IntPtr.Zero);
    }
  }
  protected override void WndProc(ref Message m) {
    if (m.Msg != Beat) {
      base.WndProc(ref m);
      return;
    }
    try {
      tick();
    } finally {
      Interlocked.Exchange(ref waiting, 0);
    }
  }
}

// One combination of keys, given to Windows ("Ctrl+Alt+F8"). Windows says when exactly this one was pressed, and nothing about others
class HotKey : NativeWindow, IDisposable {
  const int Pressed = 0x312;
  const uint Alt = 1, Ctrl = 2, Shift = 4, Win = 8, NotAgainWhileHeld = 0x4000;
  readonly Action act;
  public readonly bool Ok;

  public HotKey(string keys, Action act) {
    this.act = act;
    uint with = 0;
    Keys key = Keys.None;
    foreach (string part in keys.Split('+')) {
      string w = part.Trim().ToLowerInvariant();
      if (w == "ctrl") with |= Ctrl;
      else if (w == "alt") with |= Alt;
      else if (w == "shift") with |= Shift;
      else if (w == "win") with |= Win;
      else {
        if (w.Length == 1 && char.IsDigit(w[0])) w = "d" + w;
        if (w == "" || !Enum.TryParse<Keys>(w, true, out key)) return;
      }
    }
    if (key == Keys.None || with == 0) return;
    CreateParams p = new CreateParams();
    p.Parent = new IntPtr(-3);
    CreateHandle(p);
    Ok = Calls.RegisterHotKey(Handle, 1, with | NotAgainWhileHeld, (uint)key);
  }
  protected override void WndProc(ref Message m) {
    if (m.Msg == Pressed) act();
    else base.WndProc(ref m);
  }
  public void Dispose() {
    if (Handle == IntPtr.Zero) return;
    Calls.UnregisterHotKey(Handle, 1);
    DestroyHandle();
  }
}

static class TrayPicture {
  public static int Size { get { return Math.Max(16, SystemInformation.SmallIconSize.Width); } }

  public static Icon From(Bitmap b) {
    IntPtr h = b.GetHicon();
    using (Icon i = Icon.FromHandle(h)) {
      Icon r = (Icon)i.Clone();
      Calls.DestroyIcon(h);
      return r;
    }
  }
}

static class TrayMenu {
  // A left click opens the menu, too. Windows Forms can do that, but has no public name for it, so it is called by its inner name
  public static void Open(NotifyIcon icon) {
    try {
      System.Reflection.MethodInfo m = typeof(NotifyIcon).GetMethod("ShowContextMenu",
        System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
      m.Invoke(icon, null);
    } catch { }
  }
}
