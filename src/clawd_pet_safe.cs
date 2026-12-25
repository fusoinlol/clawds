// What he remembers has to survive a crash, a blue screen and a power cut. Every file with memories is written the same way: first into a
// new file next to the old one (.tmp), pushed down to the disk, and only then the two change places in one step; the one before stays as
// .bak. So at any moment one whole file is there, and Copies() says in which order to look for it. A file can also have a copy from the
// start of the day (.day). In the real program the writing is done on a thread of its own: pushing something down to a busy disk can take a
// tenth of a second, and he must not stand still for that.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

static class Safe {
  // the real program. The tests write thousands of times and need neither the push nor the thread
  public static bool Real;
  static readonly object disk = new object();
  static readonly Dictionary<string, long> newest = new Dictionary<string, long>();
  static long count;

  // now: it is down on the disk when this comes back. day = also make the copy of the day
  public static bool Write(string path, string text) { return Write(path, text, false); }
  public static bool Write(string path, string text, bool day) {
    return Put(path, text, day, Interlocked.Increment(ref count));
  }
  // in a moment: after(false) when it did not work, and that comes from the other thread
  public static void Soon(string path, string text, bool day, Action<bool> after) {
    long n = Interlocked.Increment(ref count);
    if (!Real) {
      after(Put(path, text, day, n));
      return;
    }
    ThreadPool.QueueUserWorkItem(delegate(object o) { after(Put(path, text, day, n)); });
  }
  static bool Put(string path, string text, bool day, long n) {
    lock (disk) {
      // something newer was quicker
      long had;
      if (newest.TryGetValue(path, out had) && had > n) return true;
      try {
        byte[] b = new UTF8Encoding(false).GetBytes(text);
        Down(path + ".tmp", b);
        if (Files.Exists(path)) Files.Replace(path + ".tmp", path, path + ".bak");
        else Files.Move(path + ".tmp", path);
        newest[path] = n;
        if (day) try { Down(path + ".day", b); } catch { }
        return true;
      } catch {
        return false;
      }
    }
  }
  static void Down(string file, byte[] b) { Files.WriteSafely(file, b, Real); }

  // where a whole file may be, the best place first. Without the file itself the program ended between the two steps:
  // then the new one is whole, it was down on the disk before that
  public static string[] Copies(string path) {
    return Files.Exists(path) ? new string[] { path, path + ".bak", path + ".tmp", path + ".day" }
        : new string[] { path + ".tmp", path + ".bak", path + ".day" };
  }
  // what is in the first copy that is good, or null. shut = one of them is there and nobody may read it now (then
  // nothing may be written over it either)
  public static string Read(string path, Predicate<string> good, out string src, out bool shut) {
    src = null;
    shut = false;
    foreach (string f in Copies(path))
      for (int go = 0; go < 6; go++) {
        if (!Files.Exists(f)) break;
        string t;
        try {
          t = Files.Read(f);
        } catch (IOException) {
          if (go < 5) Thread.Sleep(100);
          else shut = true;
          continue;
        } catch {
          shut = true;
          break;
        }
        if (!good(t)) break;
        src = f;
        shut = false;
        return t;
      }
    return null;
  }
  // for the tests
  public static void Gone(string path) {
    foreach (string x in new string[] { "", ".bak", ".tmp", ".day", ".bad" })
      try {
        Files.Delete(path + x);
      } catch {
      }
  }
  // a file other people write too (his settings): the copy next to it is always the last good one
  public static void Twin(string path, string text) {
    lock (disk)
      try {
        string b = path + ".bak";
        if (!Files.Exists(b) || Files.Read(b) != text) Down(b, new UTF8Encoding(false).GetBytes(text));
      } catch {
      }
  }
}
