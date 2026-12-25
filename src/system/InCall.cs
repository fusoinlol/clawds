// "ARE YOU IN A CALL?" OFF until you switch it on (callCheck).
// Windows keeps a list of which program uses the microphone or the camera; the little microphone in the taskbar is
// drawn from the same list. This only reads the times in that list. The microphone and the camera are never opened.
// With it, the loud green toy waits until you have hung up.
using System;
using Microsoft.Win32;

static class InCall {
  const string List = @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\";

  public static bool Now() {
    if (!Allowed.CallCheck) return false;
    return InUse("microphone") || InUse("webcam");
  }

  static bool InUse(string what) {
    try {
      using (RegistryKey all = Registry.CurrentUser.OpenSubKey(List + what)) {
        if (all == null) return false;
        foreach (string name in all.GetSubKeyNames()) {
          using (RegistryKey one = all.OpenSubKey(name)) {
            if (name != "NonPackaged") {
              if (InUse(one)) return true;
              continue;
            }
            // ordinary programs stand one level deeper
            foreach (string program in one.GetSubKeyNames()) {
              using (RegistryKey p = one.OpenSubKey(program)) {
                if (InUse(p)) return true;
              }
            }
          }
        }
      }
    } catch { }
    return false;
  }

  // began since the PC was switched on, not more than four hours ago, and has not ended
  static bool InUse(RegistryKey k) {
    if (k == null) return false;
    object start = k.GetValue("LastUsedTimeStart");
    object stop = k.GetValue("LastUsedTimeStop");
    if (!(start is long) || !(stop is long)) return false;
    if ((long)stop != 0 || (long)start <= 0) return false;
    DateTime began = DateTime.FromFileTime((long)start);
    DateTime now = DateTime.Now;
    return began > now.AddMilliseconds(-(double)Calls.GetTickCount64()) && began > now.AddHours(-4);
  }
}
