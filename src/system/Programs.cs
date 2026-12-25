// STARTING PROGRAMS. The Clawds start only themselves: Clawds.exe is one file that runs in up to three parts,
// so that a mistake in one of them cannot freeze the others:
//   Clawds.exe            the little Clawd next to the clock
//   Clawds.exe pet ...    shows them
//   Clawds.exe sound      listens for the beat
// (and "Clawds.exe petok", for a second: is this a good moment to come up?)
// The only other program that is ever started is the Explorer of Windows, for "Open their folder" in the menu.
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

static class Programs {
  public static string Exe { get { return Application.ExecutablePath; } }
  public static int MyNumber { get { return Process.GetCurrentProcess().Id; } }

  public static void OpenTheirFolder() {
    try {
      Process.Start("explorer.exe", "\"" + Files.Home + "\"");
    } catch { }
  }

  // is the part that started this one still there?
  public static bool Lives(int number) {
    try {
      using (Process p = Process.GetProcessById(number)) {
        return !p.HasExited;
      }
    } catch {
      return false;
    }
  }

  // how much of the PC this program uses, for its log
  public static double SecondsUsed { get { return Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds; } }
  public static long Megabytes { get { return Process.GetCurrentProcess().WorkingSet64 / 1048576; } }

  // everything else on the PC goes first
  public static void StepBack() {
    try {
      Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal;
    } catch { }
  }
}

// one part of the program, started by the one next to the clock. They talk in lines of text
class Part : IDisposable {
  readonly Process p;

  // said = called with every line it prints, and with "__over" when it has ended (from another thread)
  public Part(string arguments, bool listens, Action<string> said) {
    ProcessStartInfo i = new ProcessStartInfo(Programs.Exe, arguments);
    i.UseShellExecute = false;
    i.CreateNoWindow = true;
    i.RedirectStandardInput = listens;
    i.RedirectStandardOutput = true;
    i.StandardOutputEncoding = new UTF8Encoding(false);
    p = Process.Start(i);
    Thread t = new Thread(delegate() {
      try {
        string line;
        while ((line = p.StandardOutput.ReadLine()) != null) said(line);
      } catch { }
      said("__over");
    });
    t.IsBackground = true;
    t.Start();
  }

  public void Say(string line) {
    try {
      byte[] b = new UTF8Encoding(false).GetBytes(line + "\n");
      Stream s = p.StandardInput.BaseStream;
      s.Write(b, 0, b.Length);
      s.Flush();
    } catch { }
  }
  // waits a moment for its end
  public int ExitCode() {
    try {
      p.WaitForExit(3000);
      return p.ExitCode;
    } catch {
      return 0;
    }
  }
  // it ends by itself when nobody talks to it any more, and if not, it is ended
  public void HangUp() {
    try {
      p.StandardInput.Close();
      if (!p.WaitForExit(300)) p.Kill();
    } catch { }
  }
  public void End() {
    try {
      p.Kill();
    } catch { }
  }
  public void StepBack() {
    try {
      p.PriorityClass = ProcessPriorityClass.BelowNormal;
    } catch { }
  }
  public void Dispose() {
    p.Dispose();
  }
}

// the other end of that line: what the part itself reads and prints
static class Pipe {
  static StreamWriter to;

  public static void Say(string line) {
    try {
      if (to == null) {
        to = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false));
        to.AutoFlush = true;
      }
      to.WriteLine(line);
    } catch { }
  }
  // heard = called with every line, and with "__eof" when nobody is at the other end any more (from another thread)
  public static void Listen(Action<string> heard) {
    Thread t = new Thread(delegate() {
      try {
        using (StreamReader r = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false))) {
          string line;
          while ((line = r.ReadLine()) != null) heard(line);
        }
      } catch { }
      heard("__eof");
    });
    t.IsBackground = true;
    t.Start();
  }
}
