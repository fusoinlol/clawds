// THE COMPLETE LIST of what this program calls in Windows directly.
// No other file has a [DllImport] line. (Two parts of Windows are reached another way, as objects:
// the sound, in Sound.cs, and the place of the video in Firefox, in Browser.cs.)
// Nothing here can go online, install a keyboard hook, read another program's memory, or press a key.
// Where a function could do more than it is used for here, the line says what it is used for.
// tests/check-source.ps1 has the same list: a function that is not on it makes the test fail.
using System;
using System.Runtime.InteropServices;
using System.Text;

static class Calls {
  // ----- the mouse -----
  [StructLayout(LayoutKind.Sequential)]
  public struct Spot { public int x, y; }
  [StructLayout(LayoutKind.Sequential)]
  public struct Pointer { public int size, flags; public IntPtr shape; public int x, y; }

  [DllImport("user32.dll")]
  public static extern bool GetCursorPos(out Spot p);
  [DllImport("user32.dll")]
  public static extern bool GetCursorInfo(ref Pointer p);           // can the pointer be seen? A game may hide it
  [DllImport("user32.dll")]
  public static extern bool SetCursorPos(int x, int y);             // they "take the mouse". Only if you switched that on
  [DllImport("user32.dll")]
  public static extern short GetAsyncKeyState(int button);          // asked for the three mouse buttons only (Desktop.cs, MouseDown)

  // ----- is somebody there? -----
  [StructLayout(LayoutKind.Sequential)]
  public struct LastInput { public int size; public uint time; }

  [DllImport("user32.dll")]
  public static extern bool GetLastInputInfo(ref LastInput i);      // the time of the last key or mouse move, nothing about it

  // ----- noticing THAT a key was pressed (Typing.cs, off until you switch it on) -----
  [StructLayout(LayoutKind.Sequential)]
  public struct InputDevice { public ushort page, usage; public int flags; public IntPtr window; }

  [DllImport("user32.dll", SetLastError = true)]
  public static extern bool RegisterRawInputDevices(InputDevice[] d, int n, int size);
  [DllImport("user32.dll")]
  public static extern int GetRawInputData(IntPtr input, int what, byte[] data, ref int size, int headSize);

  // ----- where windows are -----
  [StructLayout(LayoutKind.Sequential)]
  public struct Box { public int left, top, right, bottom; }
  [StructLayout(LayoutKind.Sequential)]
  public struct Placement { public int length, flags, show; public Spot min, max; public Box normal; }
  [StructLayout(LayoutKind.Sequential)]
  public struct ThreadWindows { public int size, flags; public IntPtr active, focus, capture, menuOwner, moveSize, caret; public Box caretBox; }
  public delegate bool EachWindow(IntPtr window, IntPtr unused);

  [DllImport("user32.dll")]
  public static extern bool EnumWindows(EachWindow each, IntPtr unused);
  [DllImport("user32.dll")]
  public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")]
  public static extern bool GetWindowRect(IntPtr window, out Box b);
  [DllImport("user32.dll")]
  public static extern bool GetClientRect(IntPtr window, out Box b);
  [DllImport("user32.dll")]
  public static extern bool GetWindowPlacement(IntPtr window, ref Placement p);
  [DllImport("user32.dll")]
  public static extern bool ClientToScreen(IntPtr window, ref Spot p);
  [DllImport("user32.dll")]
  public static extern bool IsWindow(IntPtr window);
  [DllImport("user32.dll")]
  public static extern bool IsWindowVisible(IntPtr window);
  [DllImport("user32.dll")]
  public static extern bool IsIconic(IntPtr window);                // put away in the taskbar
  [DllImport("user32.dll")]
  public static extern bool IsZoomed(IntPtr window);                // maximized
  [DllImport("user32.dll")]
  public static extern bool IsHungAppWindow(IntPtr window);
  [DllImport("user32.dll")]
  public static extern int GetWindowLong(IntPtr window, int what);  // its style: has it a frame, does the mouse go through it
  [DllImport("user32.dll", CharSet = CharSet.Unicode)]
  public static extern int GetClassName(IntPtr window, StringBuilder name, int size);   // the kind of window, for example "Shell_TrayWnd"
  [DllImport("user32.dll")]
  public static extern int GetWindowTextLength(IntPtr window);      // has it a title at all?
  [DllImport("user32.dll", CharSet = CharSet.Unicode)]
  public static extern int GetWindowText(IntPtr window, StringBuilder title, int size);  // the title. One place only: Browser.cs, for movie night
  [DllImport("user32.dll")]
  public static extern bool GetGUIThreadInfo(int thread, ref ThreadWindows w);           // where the blinking text cursor is
  [DllImport("dwmapi.dll")]
  public static extern int DwmGetWindowAttribute(IntPtr window, int what, out Box b, int size);
  [DllImport("dwmapi.dll")]
  public static extern int DwmGetWindowAttribute(IntPtr window, int what, out int v, int size);
  [DllImport("shell32.dll")]
  public static extern int SHQueryUserNotificationState(out int state);                  // Windows' own answer to "is a game running?"

  // ----- which program a window belongs to: its file name -----
  [DllImport("user32.dll")]
  public static extern int GetWindowThreadProcessId(IntPtr window, out int process);
  [DllImport("kernel32.dll")]
  public static extern IntPtr OpenProcess(int rights, bool inherit, int process);        // always with 0x1000: "may ask for its name", nothing more
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
  public static extern bool QueryFullProcessImageName(IntPtr process, int flags, StringBuilder name, ref int size);
  [DllImport("kernel32.dll")]
  public static extern bool CloseHandle(IntPtr h);
  [DllImport("kernel32.dll")]
  public static extern ulong GetTickCount64();                      // since when the PC runs

  // ----- looking at the screen (ScreenPictures.cs, off until you switch it on) -----
  [DllImport("gdi32.dll")]
  public static extern bool BitBlt(IntPtr to, int x, int y, int w, int h, IntPtr from, int fromX, int fromY, int how);
  [DllImport("gdi32.dll")]
  public static extern bool PatBlt(IntPtr on, int x, int y, int w, int h, int how);      // paints it black again
  [DllImport("user32.dll")]
  public static extern bool SetWindowDisplayAffinity(IntPtr window, uint a);             // for their own windows: not in that picture

  // ----- where the video is in Firefox (Browser.cs, off until you switch it on) -----
  [DllImport("oleacc.dll")]
  public static extern int AccessibleObjectFromWindow(IntPtr window, int what, ref Guid kind,
    [MarshalAs(UnmanagedType.Interface)] out FilmAsk.IAcc a);

  // ----- showing their own pictures (OwnWindows.cs) -----
  [StructLayout(LayoutKind.Sequential)]
  public struct Size { public int w, h; }
  [StructLayout(LayoutKind.Sequential, Pack = 1)]
  public struct Blend { public byte op, flags, alpha, format; }
  [StructLayout(LayoutKind.Sequential)]
  public struct BitmapInfo {
    public int size, w, h;
    public short planes, bits;
    public int compression, imageSize, xPerMeter, yPerMeter, used, important, colors;
  }

  [DllImport("user32.dll")]
  public static extern IntPtr GetDC(IntPtr window);
  [DllImport("user32.dll")]
  public static extern int ReleaseDC(IntPtr window, IntPtr dc);
  [DllImport("gdi32.dll")]
  public static extern IntPtr CreateCompatibleDC(IntPtr dc);
  [DllImport("gdi32.dll")]
  public static extern IntPtr CreateDIBSection(IntPtr dc, ref BitmapInfo i, int usage, out IntPtr bits, IntPtr section, int offset);
  [DllImport("gdi32.dll")]
  public static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
  [DllImport("gdi32.dll")]
  public static extern bool DeleteObject(IntPtr o);
  [DllImport("gdi32.dll")]
  public static extern bool DeleteDC(IntPtr dc);
  [DllImport("gdi32.dll")]
  public static extern bool GdiFlush();
  [DllImport("user32.dll")]
  public static extern bool UpdateLayeredWindow(IntPtr window, IntPtr screen, ref Spot at, ref Size size,
    IntPtr from, ref Spot fromAt, int key, ref Blend b, int flags);
  [DllImport("user32.dll")]
  public static extern bool ShowWindow(IntPtr window, int how);
  [DllImport("user32.dll")]
  public static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int w, int h, int flags);
  [DllImport("user32.dll")]
  public static extern int SetWindowLong(IntPtr window, int what, int value);
  [DllImport("user32.dll")]
  public static extern bool PostMessage(IntPtr window, int message, IntPtr a, IntPtr b); // to its own window only: the next picture is due
  [DllImport("dwmapi.dll")]
  public static extern int DwmFlush();                              // waits for the next picture of the monitor
  [DllImport("winmm.dll")]
  public static extern int timeBeginPeriod(int ms);
  [DllImport("winmm.dll")]
  public static extern int timeEndPeriod(int ms);
  [DllImport("user32.dll")]
  public static extern bool DestroyIcon(IntPtr icon);
  [DllImport("user32.dll")]
  public static extern bool SetProcessDPIAware();                   // sharp pictures on every monitor

  // ----- how big a monitor is, in millimetres -----
  [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
  public static extern IntPtr CreateDC(string driver, string monitor, string port, IntPtr mode);
  [DllImport("gdi32.dll")]
  public static extern int GetDeviceCaps(IntPtr dc, int what);

  // ----- the keys that open the toy box (Ctrl+Alt+F8) -----
  [DllImport("user32.dll")]
  public static extern bool RegisterHotKey(IntPtr window, int id, uint with, uint key);
  [DllImport("user32.dll")]
  public static extern bool UnregisterHotKey(IntPtr window, int id);
}
