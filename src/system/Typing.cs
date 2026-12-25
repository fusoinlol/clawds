// THAT A KEY WAS PRESSED, NEVER WHICH ONE. OFF until you switch it on (readTyping).
// With it they sit quietly and watch while you write.
//
//   What comes out of this file is one number: how many keys went down since the last time somebody asked (Count.Take).
//   To count a key once and not again and again while it is held, there is one mark for it in memory (down). The mark is
//   gone when the key is let go. Apart from that mark, which key it was is not kept. It is
//   never written down, logged or handed on.
//   There is no keyboard hook. Windows is asked for "raw input" of keyboards, on a window nobody sees.
//   Keys that other programs press come without a keyboard and are left out.
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// the counting by itself, so that it can be tested without a keyboard
class KeyCount {
  readonly bool[] down = new bool[1024];
  int presses;
  bool held;

  // flags as Windows gives them: 1 = let go, 2 and 4 = the extra keys
  public void Event(bool realKeyboard, int code, int flags) {
    if (!realKeyboard) return;
    int i = code & 255;
    if ((flags & 2) != 0) i |= 256;
    if ((flags & 4) != 0) i |= 512;
    if ((flags & 1) != 0) {
      down[i] = false;
      return;
    }
    if (down[i]) {
      held = true;
      return;
    }
    down[i] = true;
    presses++;
  }

  // new presses since the last time somebody asked
  public int Take() {
    int n = presses;
    presses = 0;
    return n;
  }
  // was a key held down long enough to repeat? (somebody plays or scrolls, and does not write)
  public bool Held() {
    bool h = held;
    held = false;
    return h;
  }
  public void Clear() {
    Array.Clear(down, 0, down.Length);
    presses = 0;
    held = false;
  }
}

class KeyEar : NativeWindow {
  const int RawInput = 0xFF, Read = 0x10000003, Keyboard = 1, HalfAKey = 255;
  public readonly KeyCount Count = new KeyCount();
  public bool On;
  readonly byte[] raw = new byte[64];

  public KeyEar() {
    CreateParams p = new CreateParams();
    p.Parent = new IntPtr(-3);   // a window that is never shown and only gets messages
    CreateHandle(p);
  }

  public bool Listen(bool on) {
    if (on && !Allowed.Typing) on = false;
    if (on == On) return true;
    Calls.InputDevice[] d = { new Calls.InputDevice() };
    d[0].page = 1;
    d[0].usage = 6;              // 1 and 6 = keyboards. Nothing else is asked for
    d[0].flags = on ? 0x100 : 1; // 0x100 = also while another window is in front, 1 = stop
    d[0].window = on ? Handle : IntPtr.Zero;
    if (!Calls.RegisterRawInputDevices(d, 1, Marshal.SizeOf(typeof(Calls.InputDevice)))) return false;
    On = on;
    Count.Clear();
    return true;
  }

  protected override void WndProc(ref Message m) {
    if (m.Msg == RawInput && On) {
      if (Allowed.Typing) OneEvent(m.LParam);
      else Listen(false);
    }
    base.WndProc(ref m);
  }

  void OneEvent(IntPtr input) {
    int head = 8 + 2 * IntPtr.Size, size = raw.Length;
    int n = Calls.GetRawInputData(input, Read, raw, ref size, head);
    if (n < head + 8 || BitConverter.ToInt32(raw, 0) != Keyboard) return;
    bool real = IntPtr.Size == 8 ? BitConverter.ToInt64(raw, 8) != 0 : BitConverter.ToInt32(raw, 8) != 0;
    int code = BitConverter.ToUInt16(raw, head);
    int flags = BitConverter.ToUInt16(raw, head + 2);
    bool half = BitConverter.ToUInt16(raw, head + 6) == HalfAKey;
    Array.Clear(raw, 0, raw.Length);
    if (!half) Count.Event(real, code, flags);
  }
}
