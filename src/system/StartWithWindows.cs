// "START WITH WINDOWS": one entry in the registry of this user, called Clawds.
// It is only written when you switch it on (in the menu, or with install.ps1 -StartWithWindows),
// and uninstall.ps1 takes it out. Together with InCall.cs this is all the program does with the registry.
using System;
using Microsoft.Win32;

static class StartWithWindows {
  const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
  const string Entry = "Clawds";

  public static bool On {
    get {
      try {
        using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Run)) {
          return k != null && k.GetValue(Entry) != null;
        }
      } catch {
        return false;
      }
    }
  }

  // what went wrong, or null
  public static string Set(bool on) {
    if (Files.Trial) return "a trial in another folder (CLAWDS_DATA): the entry of Windows is not touched";
    try {
      using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Run)) {
        if (on) k.SetValue(Entry, "\"" + Programs.Exe + "\" --login");
        else k.DeleteValue(Entry, false);
      }
      return null;
    } catch (Exception e) {
      return "could not change it: " + e.Message;
    }
  }
}
