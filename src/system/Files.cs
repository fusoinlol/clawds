// EVERY FILE this program reads or writes goes through here.
// It has one folder: %LOCALAPPDATA%\Clawds. A path outside of it is refused (Mine).
// What is in there: settings.json, clawds.log, and the pet_ files: their days, toys and paintings.
// For a trial, the variable CLAWDS_DATA names another folder. Then nothing else on the PC is touched.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Text;

static class Files {
  static readonly UTF8Encoding Plain = new UTF8Encoding(false);

  // ----- the folder -----
  static readonly string trial = Environment.GetEnvironmentVariable("CLAWDS_DATA");
  public static bool Trial { get { return !string.IsNullOrEmpty(trial); } }

  // CLAWDS_HIDDEN=1: a test. Nothing is shown and nothing is touched
  public static readonly bool Hidden = Environment.GetEnvironmentVariable("CLAWDS_HIDDEN") == "1";

  public static readonly string Home = Path.GetFullPath(Trial ? trial : Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Clawds"));

  public static void MakeHome() {
    Directory.CreateDirectory(Home);
  }

  // the lock on the door: anything that is not inside the folder ends in an error
  static string Mine(string path) {
    string full = Path.GetFullPath(path);
    if (!full.StartsWith(Home.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase)) {
      throw new UnauthorizedAccessException("not in the Clawds' folder: " + full);
    }
    return full;
  }

  // ----- looking -----
  public static bool Exists(string path) {
    return File.Exists(Mine(path));
  }
  public static long Length(string path) {
    return new FileInfo(Mine(path)).Length;
  }
  public static long ChangedAt(string path) {
    return File.GetLastWriteTimeUtc(Mine(path)).Ticks;
  }
  public static string Read(string path) {
    return File.ReadAllText(Mine(path));
  }
  public static string[] ReadLines(string path) {
    return File.ReadAllLines(Mine(path));
  }

  // ----- writing -----
  public static void Write(string path, string text) {
    File.WriteAllText(Mine(path), text, Plain);
  }
  public static void Append(string path, string text) {
    File.AppendAllText(Mine(path), text, Plain);
  }
  // toDisk: it comes back only when Windows has really written it down, so a power cut cannot lose it
  public static void WriteSafely(string path, byte[] bytes, bool toDisk) {
    using (FileStream f = new FileStream(Mine(path), FileMode.Create, FileAccess.Write, FileShare.Read)) {
      f.Write(bytes, 0, bytes.Length);
      f.Flush(toDisk);
    }
  }
  public static void Copy(string from, string to, bool over) {
    File.Copy(Mine(from), Mine(to), over);
  }
  public static void Move(string from, string to) {
    File.Move(Mine(from), Mine(to));
  }
  // the new one takes the place of the old one in a single step. backup = where the old one goes, null = nowhere
  public static void Replace(string from, string to, string backup) {
    File.Replace(Mine(from), Mine(to), backup == null ? null : Mine(backup));
  }
  public static void Delete(string path) {
    File.Delete(Mine(path));
  }

  // ----- pictures that are part of the program (src/pictures), built into Clawds.exe -----
  // The name is looked up in this program itself, not on the disk.
  public static Bitmap BuiltIn(string name) {
    Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
    if (s == null) return null;
    using (s) using (Bitmap b = new Bitmap(s)) {
      return b.Clone(new Rectangle(0, 0, b.Width, b.Height), b.PixelFormat);
    }
  }

  // ----- for people who change the Clawds: Clawds.exe scene my-scene.txt -----
  // Reads the text file somebody named on the command line...
  public static string ReadScene(string path) {
    if (!path.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)) {
      throw new ArgumentException("a scene is a .txt file");
    }
    return File.ReadAllText(path);
  }
  // ...and puts the pictures of it into the folder "scenes" in their own folder.
  public static string SceneFolder(string name) {
    string d = Mine(Path.Combine(Path.Combine(Home, "scenes"), name));
    Directory.CreateDirectory(d);
    foreach (string f in Directory.GetFiles(d, "*.png")) {
      File.Delete(f);
    }
    return d;
  }
  public static void SavePicture(string path, Bitmap b) {
    b.Save(Mine(path), ImageFormat.Png);
  }
}
