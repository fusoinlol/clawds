// Clawds: two small creatures that live on your screen. This is where the program starts.
//   Clawds.exe                   the little Clawd next to the clock: starts them, sends them home (clawds_host.cs)
//   Clawds.exe --login           the same, started by Windows: they come up a few minutes later, by themselves
//   Clawds.exe up|home|toys|pause|resume|status|quit      tells the running one what to do
//   Clawds.exe autostart on|off  the entry that starts it with Windows (HKCU\Software\Microsoft\Windows\CurrentVersion\Run, "Clawds")
//   Clawds.exe name "Sam"        what they call you ("" = no name)
//   Clawds.exe selftest [minutes]    plays through made-up desktops, nothing is shown (clawds_selftest.cs)
//   Clawds.exe scene FILE.txt    draws a made-up desktop picture by picture into the folder "scenes" (see scenes/README.md)
//   Clawds.exe pet ..., petok, sound     the parts it starts by itself
using System;

static class Program {
  [STAThread] static int Main(string[] a) {
    Desktop.RealPixels();
    string w = a.Length == 0 ? "" : a[0].ToLowerInvariant();
    if (w == "sound") {
      SoundMain.Run();
      return 0;
    }
    if (w == "selftest") return SelfTest.Run(a);
    if (w == "scene") return PetHost.Scene(a);
    if (w.StartsWith("pet")) {
      PetHost.Run(a);
      return 0;
    }
    return TrayHost.Run(a, w);
  }
}
