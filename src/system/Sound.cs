// HOW LOUD THE PC PLAYS. Nothing is recorded, kept or handed on, and the microphone is never opened.
//
//   SoundLevel   Windows' own level meter of the speakers: one number, how loud. For "is something playing?" (then
//                somebody is there although nobody touches the mouse) and for a loud place in a film.
//   SoundBeat    for dancing. Switch: "dance". It listens to what the speakers play, and every hundredth of a second of
//                it becomes two numbers at once: how loud, how much bass. Only these go on, to clawds_sound.cs, which
//                finds the beat in them. The sound itself is written over by the next piece, many times a second.
using System;
using System.Runtime.InteropServices;
using System.Threading;

// the sound part of Windows. It is not reached with [DllImport], but as objects. Only the steps that are used have a name
static class SoundParts {
  [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
  public class Devices { }

  [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  public interface IDevices {
    [PreserveSig] int NotUsed1(int a, int b, out IntPtr c);
    [PreserveSig] int Default(int flow, int role, out IDevice d);   // flow 0 = what plays sound. 1 would be the microphone: never asked for
  }

  [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  public interface IDevice {
    [PreserveSig] int Open(ref Guid what, int how, IntPtr nothing, [MarshalAs(UnmanagedType.IUnknown)] out object o);
    [PreserveSig] int NotUsed1(int a, out IntPtr b);
    [PreserveSig] int Name(out IntPtr s);
  }

  // the level meter
  [ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  public interface IMeter {
    [PreserveSig] int Peak(out float loud);
  }

  // what the speakers play
  [ComImport, Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  public interface IClient {
    [PreserveSig] int Init(int share, uint flags, long buffer, long period, IntPtr format, IntPtr session);
    [PreserveSig] int NotUsed1(out uint a);
    [PreserveSig] int NotUsed2(out long a);
    [PreserveSig] int NotUsed3(out uint a);
    [PreserveSig] int NotUsed4(int a, IntPtr b, out IntPtr c);
    [PreserveSig] int Format(out IntPtr f);
    [PreserveSig] int NotUsed5(out long a, out long b);
    [PreserveSig] int Start();
    [PreserveSig] int Stop();
    [PreserveSig] int NotUsed6();
    [PreserveSig] int NotUsed7(IntPtr a);
    [PreserveSig] int Service(ref Guid what, [MarshalAs(UnmanagedType.IUnknown)] out object o);
  }
  [ComImport, Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  public interface ICapture {
    [PreserveSig] int Get(out IntPtr data, out uint frames, out uint flags, out ulong a, out ulong b);
    [PreserveSig] int Release(uint frames);
    [PreserveSig] int Next(out uint frames);
  }

  // the speakers or headphones that are in use now, and their name (to notice when others are plugged in)
  public static IDevice Speakers(int role, out string name) {
    name = "";
    object all = null;
    try {
      all = new Devices();
      IDevice d;
      if (((IDevices)all).Default(0, role, out d) != 0) return null;
      IntPtr s;
      if (d != null && d.Name(out s) == 0) {
        name = Marshal.PtrToStringUni(s);
        Marshal.FreeCoTaskMem(s);
      }
      return d;
    } catch {
      return null;
    } finally {
      LetGo(all);
    }
  }
  public static void LetGo(object o) {
    if (o != null) Marshal.ReleaseComObject(o);
  }
}

static class SoundLevel {
  // ----- does something play? Looked at once a second, on a thread of its own -----
  static Thread slow;
  static volatile bool plays;
  static readonly bool[] last = new bool[20];
  static int n;

  // a short "ding" is no music: it has to be there in six of the last twenty seconds
  public static bool Plays {
    get {
      if (slow == null) slow = Begin(EverySecond);
      return plays;
    }
  }
  static void EverySecond() {
    while (true) {
      last[n++ % last.Length] = Now() > 0.0008f;
      int c = 0;
      foreach (bool b in last) {
        if (b) c++;
      }
      plays = c >= 6;
      Thread.Sleep(900);
    }
  }

  // the loudest of four looks. -1 = this PC has nothing to play sound with
  public static float Now() {
    float best = -1;
    Look(1, delegate(SoundParts.IMeter m) {
      best = 0;
      for (int i = 0; i < 4; i++) {
        float p;
        if (m.Peak(out p) == 0 && p > best) best = p;
        Thread.Sleep(30);
      }
    });
    return best;
  }

  // ----- how loud is the film just now? Ten times a second, only while they watch one with you -----
  static Thread quick;
  static volatile bool wanted;
  static volatile float level;

  public static float Film(bool on) {
    wanted = on;
    if (on && quick == null) quick = Begin(TenTimesASecond);
    return on ? level : 0;
  }
  static void TenTimesASecond() {
    while (true) {
      if (!wanted) {
        level = 0;
        Thread.Sleep(400);
        continue;
      }
      bool ok = Look(1, delegate(SoundParts.IMeter m) {
        for (int i = 0; i < 300 && wanted; i++) {
          float p;
          if (m.Peak(out p) != 0) break;
          level = p;
          Thread.Sleep(100);
        }
      });
      if (ok) continue;
      level = 0;
      Thread.Sleep(3000);
    }
  }

  static bool Look(int role, Action<SoundParts.IMeter> with) {
    object o = null;
    SoundParts.IDevice d = null;
    try {
      string name;
      d = SoundParts.Speakers(role, out name);
      if (d == null) return false;
      Guid meter = typeof(SoundParts.IMeter).GUID;
      if (d.Open(ref meter, 23, IntPtr.Zero, out o) != 0) return false;
      with((SoundParts.IMeter)o);
      return true;
    } catch {
      return false;
    } finally {
      SoundParts.LetGo(o);
      SoundParts.LetGo(d);
    }
  }
  static Thread Begin(ThreadStart run) {
    Thread t = new Thread(run);
    t.IsBackground = true;
    t.Priority = ThreadPriority.BelowNormal;
    t.Start();
    return t;
  }
}

static class SoundBeat {
  // called for every hundredth of a second of sound: how loud (0 to 1), how much bass, when
  public delegate void Level(double loud, double bass, double time);

  // Listens until it has been quiet for twenty seconds, other speakers are plugged in, or the switch is off.
  // look = called about a hundred times a second, for whoever wants to do something in between.
  public static void Listen(Level level, Action<double> look) {
    if (!Allowed.Beat) return;
    string name;
    SoundParts.IDevice speakers = SoundParts.Speakers(0, out name);
    if (speakers == null) return;
    object client = null, service = null;
    SoundParts.IClient c = null;
    IntPtr format = IntPtr.Zero;
    try {
      Guid what = typeof(SoundParts.IClient).GUID;
      if (speakers.Open(ref what, 23, IntPtr.Zero, out client) != 0) return;
      c = (SoundParts.IClient)client;
      if (c.Format(out format) != 0) return;
      int tag = (ushort)Marshal.ReadInt16(format, 0);
      int channels = Marshal.ReadInt16(format, 2);
      int rate = Marshal.ReadInt32(format, 4);
      int bits = Marshal.ReadInt16(format, 14);
      bool floats = (tag == 3 || tag == 0xFFFE) && bits == 32;
      if (channels < 1 || rate < 8000 || !floats && bits != 16) return;
      if (c.Init(0, 0x20000, 400000, 0, format, IntPtr.Zero) != 0) return;   // 0x20000 = what the speakers play
      what = typeof(SoundParts.ICapture).GUID;
      if (c.Service(ref what, out service) != 0) return;
      if (c.Start() != 0) return;
      Follow((SoundParts.ICapture)service, channels, rate, floats, name, level, look);
    } finally {
      try {
        if (c != null) c.Stop();
      } catch { }
      if (format != IntPtr.Zero) Marshal.FreeCoTaskMem(format);
      SoundParts.LetGo(service);
      SoundParts.LetGo(client);
      SoundParts.LetGo(speakers);
    }
  }

  static double Clock { get { return (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds; } }

  static void Follow(SoundParts.ICapture from, int channels, int rate, bool floats, string name, Level level, Action<double> look) {
    float[] f = new float[0];     // the piece that has just come in, written over by the next one
    short[] s = new short[0];
    int hop = rate / 100, n = 0, two = Math.Min(2, channels);
    double soft = 1 - Math.Exp(-2 * Math.PI * 150 / rate), low1 = 0, low2 = 0;   // lets the bass through, under 150 Hz
    double all = 0, bass = 0, time = 0, heard = Clock, came = Clock, looked = Clock;
    while (true) {
      Thread.Sleep(10);
      double t = Clock;
      uint waiting;
      while (from.Next(out waiting) == 0 && waiting > 0) {
        IntPtr data;
        uint frames, flags;
        ulong a, b;
        if (from.Get(out data, out frames, out flags, out a, out b) != 0) return;
        int length = (int)frames * channels;
        bool silent = (flags & 2) != 0;
        if (!silent && floats) {
          if (f.Length < length) f = new float[length];
          Marshal.Copy(data, f, 0, length);
        } else if (!silent) {
          if (s.Length < length) s = new short[length];
          Marshal.Copy(data, s, 0, length);
        }
        from.Release(frames);
        came = t;
        for (int i = 0; i < frames; i++) {
          double v = 0;
          if (!silent) {
            for (int j = 0; j < two; j++) {
              v += floats ? f[i * channels + j] : s[i * channels + j] / 32768.0;
            }
            v /= two;
          }
          low1 += soft * (v - low1);
          low2 += soft * (low1 - low2);
          all += v * v;
          bass += low2 * low2;
          if (++n < hop) continue;
          // a hundredth of a second is full: two numbers, and the sound is forgotten
          double loud = Math.Sqrt(all / n), deep = Math.Sqrt(bass / n);
          all = bass = 0;
          n = 0;
          if (loud > 0.0008) heard = t;
          // counted, not read from the clock each time: what comes in shakes by some hundredths of a second
          time = time == 0 || Math.Abs(t - time) > 0.25 ? t : time + 0.01 + (t - time - 0.01) * 0.02;
          level(loud, deep, time);
        }
      }
      if (t - came > 0.12) {      // nothing plays: nothing comes
        for (int i = 0; i < 12; i++) {
          time = time == 0 || Math.Abs(t - time) > 0.25 ? t : time + 0.01;
          level(0, 0, time);
        }
        came = t;
      }
      look(t);
      if (t - heard > 20 || t < heard - 5) return;
      if (t - looked > 5 || t < looked) {
        looked = t;
        if (!Allowed.Beat) return;
        string now;
        SoundParts.LetGo(SoundParts.Speakers(0, out now));
        if (now != name) return;  // the headphones were plugged in
      }
    }
  }
}
