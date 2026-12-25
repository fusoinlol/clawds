// MOVIE NIGHT: is the front tab of the browser a YouTube video, and where on the screen is it? Then they sit down and watch.
// OFF until you switch it on (movies). While it is off, no title is read, no browser is asked, no pixel is looked at.
//
//   ScreenFilm   Reads the title of a browser window (Firefox, Chrome, Edge, Brave, Vivaldi). FilmTitle.Of in clawd_pet_filmtitle.cs
//                keeps it only if it ends like a YouTube video's. Unless you also switch on "videoTitles", the title itself is
//                thrown away right here, and only a number made from it is left, to notice that another video began.
//   FilmAsk      Asks Firefox the way a screen reader does where one element of that page is: YouTube's player. What comes
//                back is a box and whether it is out of sight. No text is ever asked for, and no other tab.
// For the other browsers, and when Firefox says nothing, the edge of the player is looked for in the pixels (ScreenPictures.cs).
// Nothing of it is written down.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

class ScreenFilm : IFilmSrc {
  readonly ScreenPiece piece = new ScreenPiece(delegate { return Allowed.Movies; });
  public volatile List<Rectangle> own = new List<Rectangle>();   // where the Clawds are: their own pixels are not the film

  public double Now { get { return Desktop.Clock; } }
  public bool Sound { get { return SoundLevel.Plays; } }
  public List<Rectangle> Mine() {
    return own;
  }
  public int[] Grab(Rectangle g) {
    return piece.Look(g);
  }
  public void Wipe() {
    piece.Wipe();
  }

  // the browser window with a YouTube video in its front tab, the one on top if there are two. null = there is none
  public FilmWin Film() {
    if (!Allowed.Movies) return null;
    List<Rectangle> over = new List<Rectangle>();   // what lies above that window
    foreach (PetWin p in OtherWindows.All()) {
      string program = OtherWindows.Program(p.h);
      if (!FilmTitle.Browser(program) || p.r.Width < 480 || p.r.Height < 320 || !OtherWindows.HasTitle(p.h)) {
        if (!p.soft) over.Add(Rectangle.Round(p.r));
        continue;
      }
      string title = Title(p.h, program);
      if (title == null) {
        over.Add(Rectangle.Round(p.r));
        continue;
      }
      FilmWin w = new FilmWin();
      w.h = p.h;
      w.title = title;
      w.asks = program == "firefox";
      w.over = over;
      return Area(p.h, out w.area, out w.screen) ? w : null;
    }
    return null;
  }

  // THE ONLY PLACE where the title of a window is read
  static string Title(IntPtr h, string program) {
    StringBuilder s = new StringBuilder(600);
    Calls.GetWindowText(h, s, 600);
    string title = FilmTitle.Of(program, s.ToString());
    s.Length = 0;
    if (title == null || Allowed.VideoTitles) return title;
    return Owner.Mark(title);
  }

  static bool Area(IntPtr h, out Rectangle inside, out bool fullScreen) {
    inside = OtherWindows.Inside(h);
    fullScreen = !OtherWindows.HasFrame(h) && Desktop.Screens.Contains(inside);
    return inside.Width > 0;
  }

  // the film as they need it: where the player is now. It goes along with its window
  public FilmNow Where(FilmEye e) {
    FilmSpot s = e.Spot;
    string title = e.Title;
    if (s == null || title == null) return null;
    Rectangle inside;
    bool fullScreen;
    if (!Area(s.own, out inside, out fullScreen)) return null;
    if (fullScreen != s.screen || inside.Size != s.size) return null;   // the page is laid out anew: the place is not true any more
    FilmNow f = new FilmNow();
    f.own = s.own;
    f.r = s.In(inside);
    f.zoom = (float)s.zoom;
    f.screen = s.screen;
    f.plays = e.Plays;
    f.title = title;
    return f;
  }
}

class FilmAsk {
  // ----- the part of Windows that screen readers use. Only the steps that are used have a name here -----
  [ComImport, Guid("e22ad333-b25f-460c-83d0-0581107395c9")]
  class Automation { }

  [ComImport, Guid("352ffba8-0973-437c-a61f-f64cafd81df9"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface ICondition { }

  [ComImport, Guid("b32a92b5-bc25-4078-9c08-d7ee95c48e03"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IQuestions {
    void Add(int what);
  }

  // "void a0();" and the like: Windows finds these functions by counting. The ones that are not used only keep their place.
  [ComImport, Guid("d22108aa-8ac5-49a5-837b-37bbb3d7591e"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IElement {
    void a0(); void a1(); void a2(); void a3();
    [PreserveSig] int FindFirst(int where, ICondition c, IQuestions q, out IElement e);
    void a5();
    [PreserveSig] int Update(IQuestions q, out IElement e);
    void a7(); void a8();
    [PreserveSig] int Answer(int what, [MarshalAs(UnmanagedType.Struct)] out object v);
  }

  [ComImport, Guid("34723aff-0c9d-49d0-9896-7ab52df8cd8a"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IAutomation {
    void a0(); void a1(); void a2(); void a3(); void a4(); void a5(); void a6(); void a7(); void a8();
    void a9(); void a10(); void a11(); void a12(); void a13(); void a14(); void a15(); void a16();
    [PreserveSig] int NewQuestions(out IQuestions q);
    void a18(); void a19();
    [PreserveSig] int NewCondition(int what, [MarshalAs(UnmanagedType.Struct)] object v, out ICondition c);
    void a21(); void a22(); void a23(); void a24(); void a25(); void a26(); void a27(); void a28();
    void a29(); void a30(); void a31(); void a32(); void a33(); void a34(); void a35(); void a36();
    void a37(); void a38(); void a39(); void a40(); void a41(); void a42(); void a43(); void a44();
    void a45(); void a46(); void a47(); void a48(); void a49(); void a50(); void a51(); void a52();
    [PreserveSig] int FromAcc(IAcc a, int child, out IElement e);
    void a54(); void b0(); void b1(); void b2();
    [PreserveSig] int ConnectLimit(int ms);
    void b4();
    [PreserveSig] int AnswerLimit(int ms);
  }

  [ComImport, Guid("618736e0-3c3d-11cf-810c-00aa00389b71"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
  public interface IAcc {
    void a0(); void a1(); void a2(); void a3(); void a4(); void a5(); void a6(); void a7();
    void a8(); void a9(); void a10(); void a11(); void a12(); void a13(); void a14(); void a15();
    [PreserveSig] int Go(int where, [MarshalAs(UnmanagedType.Struct)] object from, [MarshalAs(UnmanagedType.Struct)] out object to);
  }

  // ----- the three things that are asked: which element has this id, its box, is it out of sight -----
  const int Id = 30011, ItsBox = 30001, OutOfSight = 30022;
  const string Player = "movie_player";
  const int FrontPage = 0x1009;   // the page of the front tab
  const int Limit = 1500;         // ms: a browser that does not answer is left alone

  IAutomation automation;
  ICondition isPlayer;
  IQuestions questions;
  IElement player;
  IntPtr window;
  bool hadBox, wentAway;

  public string why = "";
  public bool away;    // it is there, but out of sight
  public bool blind;   // it is there, but Firefox does not know where
  public bool none;    // Firefox has answered, and there is no player on this page

  bool Ready() {
    if (automation != null) return true;
    IAutomation a = (IAutomation)new Automation();
    a.ConnectLimit(Limit);
    a.AnswerLimit(Limit);
    if (a.NewCondition(Id, Player, out isPlayer) != 0 || a.NewQuestions(out questions) != 0) return false;
    questions.Add(ItsBox);
    questions.Add(OutOfSight);
    automation = a;
    return true;
  }
  static void LetGo(object o) {
    if (o != null && Marshal.IsComObject(o)) Marshal.ReleaseComObject(o);
  }
  public void Forget() {
    LetGo(player);
    player = null;
    window = IntPtr.Zero;
  }
  bool No(string because) {
    why = because;
    return false;
  }

  // Where is the player in the front tab of this window? false = there is none, or the browser says nothing
  public bool Find(IntPtr h, out Rectangle r) {
    r = Rectangle.Empty;
    away = blind = none = false;
    if (window != h) wentAway = false;
    Forget();
    hadBox = false;
    if (!Allowed.Movies) return No("switched off");
    if (Calls.IsHungAppWindow(h)) return No("it hangs");
    IAcc root = null;
    object document = null;
    IElement page = null, hit = null;
    try {
      if (!Ready()) return No("no automation");
      Guid kind = typeof(IAcc).GUID;
      int e = Calls.AccessibleObjectFromWindow(h, -4, ref kind, out root);
      if (e != 0 || root == null) return No("window silent " + e.ToString("x"));
      e = root.Go(FrontPage, 0, out document);
      IAcc d = document as IAcc;
      if (e != 0 || d == null) return No("no front page " + e.ToString("x"));
      e = automation.FromAcc(d, 0, out page);
      if (e != 0 || page == null) return No("page silent " + e.ToString("x"));
      e = page.FindFirst(4, isPlayer, questions, out hit);
      if (e != 0 || hit == null) {
        none = e == 0;
        return No("no player " + e.ToString("x"));
      }
      bool ok = Read(hit, out r);
      if (ok || away) {
        player = hit;
        hit = null;
        window = h;
      }
      return ok;
    } catch (Exception x) {
      return No(x.GetType().Name);
    } finally {
      LetGo(hit);
      LetGo(page);
      LetGo(document);
      LetGo(root);
    }
  }

  // The same element once more. false = it is gone, or out of sight (another tab, scrolled away)
  public bool Follow(IntPtr h, out Rectangle r) {
    r = Rectangle.Empty;
    away = blind = none = false;
    if (!Allowed.Movies) {
      Forget();
      return No("switched off");
    }
    if (player == null || window != h) return No("not known");
    if (Calls.IsHungAppWindow(h)) return No("it hangs");
    IElement now = null;
    try {
      int e = player.Update(questions, out now);
      if (e != 0 || now == null) {
        wentAway = false;
        Forget();
        return No("gone " + e.ToString("x"));
      }
      return Read(now, out r);
    } catch (Exception x) {
      Forget();
      return No(x.GetType().Name);
    } finally {
      LetGo(now);
    }
  }

  bool Read(IElement e, out Rectangle r) {
    r = Rectangle.Empty;
    object box, hidden;
    double[] q = e.Answer(ItsBox, out box) == 0 ? box as double[] : null;   // left, top, width, height
    if (e.Answer(OutOfSight, out hidden) == 0 && hidden is bool && (bool)hidden) {
      away = true;
      if (hadBox) wentAway = true;
      blind = !wentAway && (q == null || q.Length < 4 || q[2] < 1 && q[3] < 1);
      return No(blind ? "Firefox does not know where" : "out of sight");
    }
    if (q == null || q.Length < 4 || q[2] < 100 || q[3] < 60) {
      hadBox = wentAway = false;
      none = true;
      return No("no box");
    }
    r = new Rectangle((int)Math.Round(q[0]), (int)Math.Round(q[1]), (int)Math.Round(q[2]), (int)Math.Round(q[3]));
    hadBox = true;
    wentAway = false;
    why = "asked";
    return true;
  }
}
