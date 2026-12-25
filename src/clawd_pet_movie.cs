// Clawd the desktop pet: movie night.
//   Movie     knows where the film is (FilmNow), carries the couch along with it, and says when they come, what comes next and when they go
//   LEDGE     the lower edge of the player, from its left end to its right end (clawd_pet_sill.cs). Nobody makes room
//   for the player's buttons. It is there like the top edge of a
//             window, so he can be put down on it by hand, sits there like anywhere else, and answers clicks and calls as always
//   When      after a few minutes of a film, for about every second one; or at once when the owner puts one of them there himself
//   Lost      nobody knows where the player is right now: the couch lets go at once and falls, with them on it, and
//   they stay seated (clawd_pet_sill.cs).
//             Known again: it carries them back up. Who sits on the bare edge drops, and comes up again on a balloon.
//   Never a couch in the wrong place
//   Full      over a film that fills the screen: another seat each time, at the lower edge of the screen, and there they stay
//   What they do up there: clawd_pet_moviebits.cs. What they say: clawd_pet_movielines.cs, clawd_pet_filmsubj.cs. The real screen and the made-up one
//   for the tests: clawd_pet_moviereal.cs. How the player is found: clawd_pet_film.cs
// The title is only in memory while they watch. No line with a word from it is ever logged.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

// the film as it is right now, on the screen. zoom = how big the page is drawn (0 = nobody knows), screen = it fills the screen
class FilmNow {
  public IntPtr own;
  public RectangleF r;
  public float zoom;
  public bool screen, plays;
  public string title;
}
// ms = how often to look (0 = not at all). Loud: how loud it is, 0..1, only while somebody watches
interface IFilmWorld {
  FilmNow Film(int ms, List<Rectangle> own);
  float Loud(bool on);
  string FilmWhy { get; }
}

partial class Movie {
  // not a window: nobody climbs up there or walks over to it
  public static readonly IntPtr LEDGE = new IntPtr(-7708);
  public static bool Ours(IntPtr h) { return h == BoxWorld.BAR || h == LEDGE; }
  readonly PetBrain K;
  readonly IFilmWorld W;
  readonly Random rnd;
  public Movie(PetBrain k, IWorld w, int seed) {
    K = k;
    W = w as IFilmWorld;
    rnd = new Random(seed);
  }
  float Rnd(double a, double b) { return (float)(a + rnd.NextDouble() * (b - a)); }
  bool Chance(double p) { return rnd.NextDouble() < p; }
  static float Cl(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
  Buddy[] Two { get { return new Buddy[] { K.A, K.B }; } }

  // ================= the film =================
  public const double LOST = 2.4;
  public FilmNow now;
  FilmNow last;
  double lostAt = -1, pausedAt = -1, playSum, startAt = -1, tryAt;
  bool rolled, wants;
  public bool fresh;
  string title;
  public FilmSubject Subj = FilmSubject.None;
  public readonly Dictionary<uint, double> said = new Dictionary<uint, double>();
  public readonly HashSet<string> mum = new HashSet<string>();
  public bool Plays { get { return now != null && now.plays; } }
  public bool Screen { get { return last != null && last.screen; } }
  public double PausedFor { get { return pausedAt < 0 ? 0 : K.tNow - pausedAt; } }
  public Mon Where {
    get { return last == null ? K.H : K.MonAt(last.r.Left + last.r.Width / 2, last.r.Bottom - 4).All; }
  }
  // its lower edge on that screen
  public float L, R, Edge;
  public bool Room;
  void Measure(FilmNow f) {
    Mon m = Where;
    float need = (Couch.WIDE + 3) * m.u;
    Edge = f.screen ? m.scr.Bottom : f.r.Bottom;
    L = Math.Max(f.r.Left, m.scr.Left) + 4;
    R = Math.Min(f.r.Right, m.scr.Right) - 4;
    Room = R - L >= need && Edge <= m.scr.Bottom + 1 && Edge > m.work.Top + 70 * m.u;
  }
  public bool byHand;
  public IntPtr Own { get { return last == null ? IntPtr.Zero : last.own; } }
  public bool CanPut { get { return K.C.movies && last != null && Room; } }
  // why nobody can be put down there right now: never a title
  public string Why {
    get {
      return W == null ? "" : now != null || last != null ? Room ? "it is known"
          : "too small, or its lower edge is out of sight" : W.FilmWhy;
    }
  }
  public void ByHand() {
    byHand = true;
    if (last != null) Measure(last);
  }
  // where it catches the one the owner lets go of: all of the player's edge, also the part of it on the next screen
  public RectangleF Zone {
    get {
      if (last == null) return RectangleF.Empty;
      if (last.screen) return RectangleF.FromLTRB(L, Top, R, Top + 1);
      float o = 6 * K.A.u, y = last.r.Bottom - 4;
      RectangleF s = RectangleF.FromLTRB(K.MonAt(last.r.Left + 1, y).All.scr.Left, 0,
          K.MonAt(last.r.Right - 1, y).All.scr.Right, 1);
      return RectangleF.FromLTRB(Math.Max(last.r.Left - o, s.Left), Top, Math.Min(last.r.Right + o, s.Right), Top +
          1);
    }
  }
  bool Handed {
    get {
      foreach (Buddy b in Two) if (b.handed && (b.surf == "air" || b.surf == "held")) return true;
      return false;
    }
  }
  // once a frame, from PetBrain.Sense
  public void Sense(double t) {
    if (W == null) return;
    bool busy = On;
    foreach (Buddy b in Two) {
      if (b.OnSurf && !b.OnEdge) b.handed = false;
      if (b.OnEdge || b.Is("setdown")) busy = true;
    }
    if (!busy) byHand = false;
    bool any = K.C.movies && !K.Hidden && !K.Leaving && (K.A.Out || K.B.Out);
    int ms = !any ? 0 : On ? K.W.IdleSec() < 1.2 || phase == "lost" || phase == "drop" || phase == "rest" ? 80 : 400
        : InHand ? 300 : now != null ? 1000 : 2500;
    now = W.Film(ms, any ? K.Drawn() : null);
    if (!any) now = null;
    if (now == null) {
      if (lostAt < 0) lostAt = t;
      if (t - lostAt > LOST) {
        last = null;
        Room = false;
        if (t - lostAt > 8) Forget();
      }
      return;
    }
    lostAt = -1;
    last = now;
    Measure(now);
    if (now.title != title) {
      bool was = title != null;
      mum.Clear();
      title = now.title;
      rolled = wants = false;
      playSum = 0;
      startAt = -1;
      Subj = FilmSubject.Of(title);
      if (On) {
        Dress();
        if (was) fresh = true;
      }
    }
    if (now.plays) {
      pausedAt = -1;
      playSum += K.dtNow;
    } else if (pausedAt < 0) pausedAt = t;
  }
  void Forget() {
    if (title == null) return;
    title = null;
    mum.Clear();
    Subj = FilmSubject.None;
    playSum = 0;
    pausedAt = -1;
    rolled = wants = false;
    startAt = -1;
  }
  bool InHand {
    get {
      foreach (Buddy b in Two) if (b.surf == "held" || b.surf == "air" && !b.scripted) return true;
      return false;
    }
  }
  // the edge counts as a place: while somebody sits there, and while one of them is in the owner's hand or in the air
  public bool Solid {
    get {
      return K.C.movies && last != null && (Room && (now != null || phase == "lost" || byHand)
          && (On || InHand || K.A.OnEdge || K.B.OnEdge) || Handed && CanPut);
    }
  }
  public float Top { get { return Math.Min(Edge, Where.scr.Bottom - HANGS * K.A.u); } }
  public RectangleF Rect { get { return Handed || last != null ? Zone : RectangleF.FromLTRB(L, Top, R, Top + 1); } }

  // ================= the evening =================
  // force: a test wants this seat
  public bool On;
  public Couch c;
  public string phase = "", Big, how = "", force, seatKind = "couch";
  double phaseAt, onAt;
  float at = 0.5f;
  public int leftWho = 1, aboard;
  float gx, gy, gT;
  double g0 = -1;
  Buddy lead;
  public int Side(Buddy b) { return b.who == leftWho ? -1 : 1; }
  public float Seat(Buddy b) { return b.bare || c == null ? EdgeX(b) : c.x + Side(b) * Couch.SIT * b.u; }
  public float Level(Buddy b) { return b.bare || c == null ? Top : c.y; }
  public bool Sits { get { return phase == "sit"; } }
  public int Sitting {
    get {
      int n = 0;
      foreach (Buddy b in Two) if (b.OnEdge) n++;
      return n;
    }
  }
  // a sad or a terrible thing: they only watch
  public bool Quiet { get { return Subj.dark; } }
  void Phase(string p) {
    phase = p;
    phaseAt = K.tNow;
  }
  float GoalX {
    get {
      float h = Couch.WIDE * K.A.u / 2;
      return Beside(L + h + (R - L - 2 * h) * at, h);
    }
  }
  void Dress() {
    foreach (Buddy b in Two) b.mvHat = null;
    if (Subj.dark) return;
    if (Subj.hat != null && Chance(0.75))
      (Chance(0.6) ? K.A.who == 1 ? K.A : K.B : K.A.who == 1 ? K.B : K.A).mvHat = Subj.hat;
    if (Subj.hat2 != null && Chance(0.5)) foreach (Buddy b in Two) if (b.mvHat == null) b.mvHat = Subj.hat2;
  }

  // they want to watch and only wait for their five minutes: nothing else big begins now (for a quarter of an hour at most)
  public bool Waits {
    get {
      return !On && wants && last != null && Room && Plays && startAt >= 0 && playSum >= startAt
          && playSum < startAt + 900;
    }
  }
  // may they set off? Both there, on that screen, with nothing to do, and the last big thing long enough ago
  void Maybe(double t) {
    if (!K.C.movies || last == null || !Room || !Plays || t < tryAt) return;
    tryAt = t + 1;
    if (startAt < 0) startAt = Rnd(100, 240);
    if (playSum < startAt) return;
    if (!rolled) {
      rolled = true;
      wants = Chance(0.6);
      K.Log(wants ? "movie night: they want to watch" : "movie night: not this one");
    }
    if (!wants || K.BigOn || t < K.BigDue || !K.BigRested(t) || K.BusyNow || K.Pending2 || !K.FilmReady(K.A)
        || !K.FilmReady(K.B))
      return;
    if (K.A.mon.All != Where || K.B.mon.All != Where) {
      Over(t);
      return;
    }
    Begin(null, null);
  }
  // the film runs on the other monitor: they go over there first. That is a trip like any other, so the couch comes five minutes later
  double overAt = -1e9;
  void Over(double t) {
    if (t - overAt < 900) return;
    overAt = t;
    Mon m = Where;
    K.Log("movie night: over to the other screen");
    foreach (Buddy b in Two)
      if (b.mon.All != m) {
        Buddy z = b;
        K.At(b, delegate { z.Do("trip", 1, z.FilmTrip(m)); });
      }
  }
  // put = the one the owner has put there
  public void Begin(Buddy put, string seat) {
    double t = K.tNow;
    K.DropPlans();
    On = true;
    onAt = t;
    fresh = false;
    Big = null;
    wants = rolled = true;
    g0 = -1;
    aboard = 0;
    toldPause = false;
    leftWho = K.A.X <= K.B.X ? K.A.who : K.B.who;
    K.Log("movie night" + (put != null ? " (put there)" : ""));
    K.Tell("movie", put != null ? "hand" : "self", put == null ? 0 : put.who);
    nextBit = t + Rnd(9, 16);
    nextTalk = t + Rnd(16, 34);
    stirAt = missAt = t;
    calmTill = 0;
    softFrom = -1;
    slow = 0.12f;
    lead = put != null ? put : K.A.who == 1 ? K.A : K.B;
    string kind = seat != null ? seat : put != null ? "edge" : force ?? Tonight(true);
    changeAt = -1;
    changed = false;
    foreach (Buddy b in Two) {
      b.mvSit = null;
      b.mvDip = 0;
    }
    wasScreen = last.screen;
    wasW = last.r.Width;
    // no seat for it: he sits right there on the edge, and watches
    if (put != null) {
      byHand = true;
      if (!put.bare || !put.edPlan) Put(put);
      Phase("sit");
      Dress();
      return;
    }
    if (kind.StartsWith("edge")) {
      how = "edge";
      Pose(kind.Length > 5 ? kind.Substring(5) : "dangle");
      K.Log("movie seat " + kind + ":" + poses);
      K.Tell("movieseat", "edge:" + poses, 0);
      PlanBoth();
      Phase("sit");
      Big = "moviecome";
      Dress();
      foreach (Buddy b in Two) {
        Buddy z = b;
        K.At(b, delegate { z.Do("moviefloat", 1, z.MovieUp(z == lead ? 0 : 1.4f)); });
      }
      return;
    }
    foreach (Buddy b in Two) b.bare = b.edPlan = false;
    at = forceAt >= 0 ? forceAt : PickAt();
    how = last.screen || Edge > Where.ground - 60 * K.A.u ? "here"
        : new string[] { "balloons", "balloons", "rockets", "rotor" }[rnd.Next(4)];
    if (forceHow != null) how = forceHow;
    seatKind = kind;
    K.Log("movie seat " + kind);
    K.Tell("movieseat", kind, 0);
    Phase("come");
    Big = "moviecome";
    Dress();
    foreach (Buddy b in Two) b.Do("moviecome", 1, b.MovieCome(b == lead));
  }
  Couch New(Buddy b, string kind, float x, float y) {
    Couch q = new Couch(b, kind, x, y);
    q.colour = K.LifeOn ? K.Life.Day / 3 : rnd.Next(4);
    q.on = IntPtr.Zero;
    q.cups = 1;
    q.pop = 1;
    Fit(q);
    q.slack = 1;
    Toys(q);
    return q;
  }
  // on the way: where the couch waits on the floor
  public float FloorX {
    get {
      float w = Couch.WIDE * K.A.u / 2;
      Mon m = c != null && phase == "down" ? c.mon : Where;
      return Cl(GoalX, m.Min + w, m.Max - w);
    }
  }
  public bool Coming { get { return On && phase == "come" && last != null && Room; } }
  public void Unfold(Buddy b) {
    if (c != null) return;
    K.At(b, delegate {
      c = New(b, seatKind, FloorX, b.mon.ground);
      c.up = 0.02f;
      c.Puffs(8, 14);
    });
  }
  public void Off() {
    if (c == null || phase != "come" && phase != "rest") return;
    gx = c.x;
    gy = c.y;
    float d = Math.Abs(Edge - c.y) + Math.Abs(GoalX - c.x) * 0.5f, v = how == "rockets" ? 330 : how == "rotor" ? 210
        : 170;
    gT = how == "here" ? 0.01f : Cl(d / (v * K.A.s), 1.6f, 7.5f);
    Fit(c);
    c.lift = how == "here" ? null : how;
    Phase("fly");
    if (how == "rockets") c.Puffs(16, 24);
  }
  public void Down() {
    if (c == null) {
      End("over");
      return;
    }
    gx = c.x;
    gy = c.y;
    gT = Cl((c.mon.ground - c.y) / (120 * K.A.s), 0.01f, 8);
    c.lift = gT > 0.5f ? "chute" : null;
    Phase("down");
  }
  public void End(string why) {
    if (!On) return;
    K.Log("movie night over: " + why);
    K.Tell("movieend", why, 0);
    On = false;
    Big = null;
    Phase("");
    aboard = 0;
    g0 = -1;
    if (c != null) {
      c.lift = null;
      c.loft = 0;
      c.Let();
      c = null;
    }
    W.Loud(false);
    startAt = playSum + Rnd(240, 480);
    rolled = true;
    wants = Chance(0.4);
    foreach (Buddy b in Two) {
      b.mvHat = b.mvDo = b.mvRun = b.mvSit = null;
      b.mvTilt = 0;
      b.edPlan = b.bare = false;
      if (b.OnEdge && !b.losing) {
        if (K.Leaving || K.Hidden) {
          if (!b.Is("leave")) b.Fall(null);
        } else K.Lose(b, why, null);
      } else if (b.surf == "wall" && (b.Is("moviecome") || b.Is("moviego") || b.Is("moviefloat") || b.Is("moviedrop"))) {
        b.P.h1 = null;
        b.Fall(null);
      }
    }
  }

  // ---------- once a frame, before the bodies: where is the couch now? ----------
  float wasW;
  double emptyAt = -99;
  bool wasScreen;
  public void Move(double t, float dt) {
    ToysBack();
    foreach (Buddy b in Two) {
      if (!b.OnEdge) {
        b.mvOn = false;
        b.mvDip = b.mvTilt = 0;
      }
      if (b.surf == "held") b.edPlan = false;
    }
    // he stays where he came down, and goes on as on the message box: Thrown, then MovieLife sits down
    foreach (Buddy b in Two)
      if (b.OnEdge && b.handed && last != null) {
        b.handed = b.aimed = false;
        ByHand();
        b.rolling = false;
        b.VX = 0;
        Landed2(b);
      }
    if (!On) {
      if (now != null && Room)
        foreach (Buddy b in Two)
          if (b.OnEdge && !b.scripted && !K.Leaving && !K.Hidden) {
            Begin(b, null);
            break;
          }
      if (!On) return;
    }
    if (K.Leaving || K.Hidden) {
      End("they leave");
      return;
    }
    Hanging(t, dt);
    if (phase == "lost") {
      Lost(t);
      return;
    }
    if (phase == "drop" || phase == "rest") {
      Falls(t, dt);
      return;
    }
    if (c != null && c.gone) c = null;
    // it has lost its hold
    if ((now == null || last == null || !Room) && phase != "down" && phase != "landed") {
      if (c != null && Riders > 0 && (phase == "sit" || phase == "fly" || last == null || !Room)) {
        Drop(now == null ? "where is the player?" : "no room any more", Big == "moviego");
        return;
      }
      if (phase == "sit" && c == null && now == null) {
        K.Log("movie: where is it?");
        if (Big == "moviego") {
          End("over");
          return;
        }
        Big = null;
        W.Loud(false);
        Phase("lost");
        foreach (Buddy b in Two) if (b.OnEdge) b.Hush();
        return;
      }
      if (last == null || !Room) {
        End(last == null ? "the film is gone" : "no room any more");
        return;
      }
    }
    if (c == null && phase != "come" && phase != "sit") {
      End("no couch");
      return;
    }
    // both sit on the bare edge now
    if (phase == "sit" && c != null) {
      bool used = Riders > 0;
      foreach (Buddy b in Two)
        if (!b.bare && (b.Is("moviefloat") || b.Is("setdown") || b.surf == "held" || b.surf == "air")) used = true;
      if (used || Sitting == 0) emptyAt = t;
      else if (t - emptyAt > 1.2) {
        K.Log("movie: nobody on the couch any more");
        c.Let();
        c = null;
      }
    }
    float u = K.A.u, s = K.A.s, e = (float)(t - phaseAt);
    if (c != null && c.up < 1) c.up = Math.Min(1, c.up + dt * 2.6f);
    if (phase == "come") {
      if (c != null) {
        c.x = FloorX;
        c.y = c.mon.ground;
      }
      return;
    }
    if (phase == "fly" || phase == "down") {
      // on the way up: it waits in the air until it is known where to
      bool fly = phase == "fly";
      if (fly && now == null) {
        phaseAt += dt;
        hung = true;
        return;
      }
      if (fly && hung) {
        hung = false;
        gx = c.x;
        gy = c.y;
        gT = how == "here" ? 0.01f : Cl((Math.Abs(Edge - gy) + Math.Abs(GoalX - gx) * 0.5f) / (170 * s), 0.8f, 7.5f);
        phaseAt = t;
        e = 0;
      }
      float k = Cl(e / Math.Max(0.01f, gT), 0, 1), q = Buddy.Ease(k), tx = fly ? GoalX
          : Cl(gx, FloorX - 60 * u, FloorX + 60 * u), ty = fly ? Edge : c.mon.ground, sway =
          (float)Math.Sin(e * 2.1) * (1 - k) * Math.Min(1, e);
      bool soft = !fly || how == "balloons";
      c.x = gx + (tx - gx) * q + sway * u * (soft ? 5 : 1);
      c.y = gy + (ty - gy) * q;
      {
        Mon o = K.MonAt(c.x, c.y - 6 * u).All;
        if (c.mon.All != o) c.GoOver(o);
      }
      c.tilt = gT < 0.5f ? 0 : sway * (soft ? 4 : 1.5f);
      if (fly && how == "rockets" && k < 0.95f && Chance(dt * 26))
        K.At(lead, delegate {
          PFx f = K.Fx("dust", c.x + (Chance(0.5) ? -1 : 1) * 27 * u, c.y + 3 * u);
          f.vy = 60 * s;
          f.vx = Rnd(-20, 20);
          f.life = 0.7f;
          f.drag = 2;
        });
      if (k < 1) return;
      c.tilt = 0;
      if (!fly) {
        Phase("landed");
        c.lift = null;
        c.Puffs(8, 20);
        return;
      }
      string l = c.lift;
      c.lift = null;
      FlyOn(l);
      c.Puffs(6, 20);
      c.jolt = 0.6f;
      wasScreen = last.screen;
      wasW = last.r.Width;
      Phase("sit");
      return;
    }
    if (phase != "sit") return;
    // another shape of the page (theatre, full screen): over there with a little hop. Scrolled or pulled along: it goes with it at once
    if (last.screen != wasScreen || Math.Abs(last.r.Width - wasW) > 3) {
      bool other = last.screen != wasScreen;
      wasScreen = last.screen;
      wasW = last.r.Width;
      Respace();
      foreach (Buddy b in Two) if (b.OnEdge && b.bare) Hopped(b);
      if (c != null) {
        gx = c.x;
        gy = c.y;
        g0 = t;
        bool stood = c.framed;
        Fit(c);
        if (other || c.framed != stood) {
          c.up = 0.4f;
          c.Puffs(10, 18);
          foreach (Buddy b in Two)
            if (b.OnEdge && !b.bare && b.Is("movie") && !b.Cutting) {
              b.mvDo = null;
              Buddy z = b;
              K.At(b, delegate { z.Do("movie", 0, z.MovieLife()); });
            }
        }
      }
    }
    if (c == null) return;
    float x1 = GoalX, y1 = Edge;
    if (g0 >= 0) {
      float k = (float)((t - g0) / 0.55);
      if (k >= 1) g0 = -1;
      else {
        float q = Buddy.Ease(k);
        x1 = gx + (x1 - gx) * q;
        y1 = gy + (y1 - gy) * q - 10 * u * (float)Math.Sin(k * Math.PI);
      }
    }
    c.x = x1;
    c.y = y1;
    Mon m = Where;
    if (c.mon.All != m) c.GoOver(m);
  }
  // ---------- nobody knows where the player is ----------
  // STARTS: that long they look about on the bare edge before they drop
  public const double HANG = 1.0, BACK = 14, STARTS = 0.35;
  bool hung;
  double backTill = -1;
  void Lost(double t) {
    double e = t - phaseAt;
    if (now != null) {
      if (!Room) End("no room any more");
      else Back(t);
      return;
    }
    if (e > BACK) {
      End("the film is gone");
      return;
    }
    foreach (Buddy b in Two)
      if (b.OnEdge && !b.losing) {
        if (e > STARTS && t - b.landAt > HANG) K.Lose(b, "the film is lost", null);
        else if (b.Is("movie") && b.mvRun != "lost" && !b.Cutting) {
          Buddy z = b;
          K.At(b, delegate {
            z.mvDo = null;
            z.Do("movie", 0, z.MovieLost());
            z.mvRun = "lost";
          });
        }
      } else if (b.surf == "ground" && b.Out && Landed(b) && !b.Is("moviewait") && !K.HandOn(b)) {
        Buddy z = b;
        K.At(b, delegate { z.Do("moviewait", 0, z.MovieWait()); });
      }
  }
  void Back(double t) {
    K.Log("movie: there it is");
    wasScreen = last.screen;
    wasW = last.r.Width;
    Phase("sit");
    backTill = t + BACK;
    missAt = t;
    nextBit = Math.Max(nextBit, t + 5);
    nextTalk = Math.Max(nextTalk, t + 8);
    foreach (Buddy b in Two) if (b.OnEdge && !b.losing) Hopped(b);
  }
  // down from the edge, and nothing else keeps him
  bool Landed(Buddy b) {
    return b.Low || b.Is("hopoff") && b.surf == "ground" && b.act.prio == 1 && !b.scripted && !b.tumble && !b.Cutting;
  }
  // the ones who had to drop: up again, one after the other
  void Again(double t) {
    foreach (Buddy b in Two)
      if (!b.OnEdge && b.Out && (b.mon.All == Where || Reaches(b)) && Landed(b) && !K.HandOn(b) && t >= missAt) {
        missAt = t + 0.4;
        Buddy z = b;
        K.At(b, delegate { z.Do("moviefloat", 1, z.MovieFloat(0)); });
        return;
      }
  }

  // from Physics: the one who sits there goes along
  public void Ride(Buddy b, float dt) {
    b.winR = Rect;
    b.spanL = Math.Min(b.X, L + 3 * b.u);
    b.spanR = Math.Max(b.X, R - 3 * b.u);
    b.VX = 0;
    b.goalX = float.NaN;
    if (On && (phase == "lost" || !b.bare && c != null && b.Is("moviedrop"))) return;
    if (!On) {
      if (last == null || !Room) {
        K.Lose(b, "the film is gone", null);
        return;
      }
      b.Y = Top;
      return;
    }
    if (!b.mvOn || !b.bare && (c == null || phase != "sit")) {
      if (!b.bare || !b.edPlan) Put(b);
      b.mvOn = true;
      b.mvX = (b.X - Seat(b)) / b.u;
      b.mvY = 0;
    }
    // he moves over on his bottom (clawd_pet_apart.cs)
    if (b.bare && b.Scoots) Plan(b, b.X - b.mvX * Near2(b) * b.u);
    float sx = Seat(b), nx = sx + b.mvX * Near2(b) * b.u, ny = Level(b) - b.mvY * b.u - b.MvUpNow();
    Swung(b, ref nx, ref ny);
    b.Shift(nx - b.X, ny - b.Y);
    b.P.dy = b.bare || c == null ? -b.mvDip : c.HighAt(Side(b) * Couch.SIT + b.mvX) * Math.Max(0,
        1 - Math.Max(0, Math.Abs(Side(b) * Couch.SIT + b.mvX) - 21) / 6);
    {
      Mon o = K.MonAt(b.X, Edge - 6).All;
      if (b.mon.All != o) b.SetMon(o);
    }
  }

  // ================= what comes next (from CalmStep). True = nothing else begins tonight =================
  double nextBit, nextTalk, calmTill, stirAt, missAt, bigFrom, loudAt = -99, softFrom = -1, leaveAt;
  float loud, slow;
  bool toldPause;
  readonly Dictionary<string, double> done = new Dictionary<string, double>();
  public string bitNow = "";
  bool Any(string act) { return K.A.Is(act) || K.B.Is(act); }
  public bool Step(double t, float dt) {
    if (!On) {
      Maybe(t);
      return On;
    }
    double p0 = t - phaseAt;
    if (phase == "come" && p0 > 100 || phase == "fly" && p0 > gT + 4 || phase == "landed" && p0 > 9
        || phase == "down" && p0 > gT + 6) {
      End("it took too long");
      return true;
    }
    if (phase == "come") {
      if (!Any("moviecome")) End("they were called away");
      return true;
    }
    if (phase == "landed") {
      if (!Any("moviego") && Riders == 0) End("over");
      return true;
    }
    if (phase != "sit") return true;
    if (Big == "moviecome") {
      if (p0 > 1.5) Big = null;
    } else if (Big != null && Big != "moviego") {
      bool busy = false;
      foreach (Buddy b in Two) if (b.OnEdge && (b.mvDo != null || b.mvRun != null)) busy = true;
      if (!busy || t - bigFrom > 90) Big = null;
    }
    if (t < backTill && Sitting < 2) {
      Again(t);
      if (Sitting == 0) return true;
    }
    if (Sitting == 0) {
      bool air = Any("moviefloat");
      foreach (Buddy b in Two) if (b.surf == "held" || b.surf == "air" || b.surf == "wall") air = true;
      if (!air) End("nobody sits there");
      return true;
    }
    Hear(t);
    if (t >= backTill) Join(t);
    if (Big == "moviego") {
      if (!Any("moviego")) Big = null;
      return true;
    }
    // the film stands still: both look at the owner. After a long while they get up and leave
    if (!Plays) {
      softFrom = -1;
      double p = PausedFor;
      if (p > 1.6 && !toldPause) {
        toldPause = true;
        leaveAt = t + (byHand ? Rnd(1200, 2400) : Rnd(150, 240));
        nextBit = t + Rnd(20, 40);
        foreach (Buddy b in Two) if (Ready(b)) b.mvDo = "paused";
      } else if (toldPause && t > leaveAt) Go();
      else if (toldPause && t > nextBit) {
        nextBit = t + Rnd(25, 60);
        Small(t);
      }
      return true;
    }
    if (fresh) {
      fresh = toldPause = false;
      nextTalk = t + Rnd(12, 25);
      if (Both && !Quiet) Give("rate");
      return true;
    }
    if (toldPause) {
      toldPause = false;
      if (!Quiet) foreach (Buddy b in Two) if (Ready(b)) b.mvDo = "goeson";
      nextBit = t + Rnd(10, 20);
      return true;
    }
    if (K.Talking || t < nextBit && t < nextTalk && (t < K.BigDue || !K.BigRested(t))) return true;
    // before the other big ones: they would always take its turn
    Change(t);
    if (Big == "mv.change") return true;
    if (Both && !Quiet && Big == null && t >= K.BigDue && K.BigRested(t) && t - onAt > 60) {
      string b = PickBit(3, t);
      if (b != null) {
        Big = "mv." + b;
        bigFrom = t;
        Give(b);
        nextBit = t + Rnd(40, 70);
        return true;
      }
    }
    Shuffle(t);
    if (t >= nextTalk) {
      nextTalk = t + Rnd(55, 125) * (Quiet ? 3 : 1);
      if (Both && !Quiet && Talk()) {
        nextBit = Math.Max(nextBit, t + Rnd(12, 24));
        if (Chance(0.2)) {
          calmTill = t + Rnd(120, 240);
          nextTalk = Math.Max(nextTalk, calmTill);
        }
        return true;
      }
    }
    if (t >= nextBit) {
      nextBit = t + Rnd(20, 60) * (t < calmTill ? 1.6f : 1);
      Small(t);
    }
    return true;
  }
  bool Ready(Buddy b) { return b.OnEdge && b.Is("movie") && !b.Cutting && b.mvRun == null && b.mvDo == null; }
  bool Both { get { return Ready(K.A) && Ready(K.B); } }
  public void Give(string n) { Give(n, Chance(0.5) ? 1 : 2); }
  void Give(string n, int first) {
    Buddy a = K.A.who == first ? K.A : K.B;
    K.Log("movie bit " + n);
    K.Tell("moviebit", n, 0);
    bitNow = n;
    done[n] = K.tNow;
    a.mvRole = 0;
    K.Other(a).mvRole = 1;
    a.mvDo = n;
    K.Other(a).mvDo = n;
  }
  void Small(double t) {
    bool two = Both;
    if (!two && !Ready(K.A) && !Ready(K.B)) return;
    string n = PickBit(two && Chance(0.6) ? 2 : 1, t);
    if (n == null) return;
    if (MovieBit.Of(n).n == 2) {
      Give(n);
      return;
    }
    Buddy b = Ready(K.A) && (!Ready(K.B) || Chance(0.5)) ? K.A : K.B;
    Single(b, n);
  }
  public void Single(Buddy b, string n) {
    K.Log("movie bit " + n + " " + b.who);
    K.Tell("moviebit", n, b.who);
    bitNow = n;
    done[n] = K.tNow;
    b.mvRole = 0;
    b.mvDo = n;
  }
  // the one that rested longest, a little shuffled. sort: 1 = one of them, 2 = both, 3 = big
  string PickBit(int sort, double t) {
    List<MovieBit> l = new List<MovieBit>();
    foreach (MovieBit m in MovieBit.All) {
      if (m.n != sort || Quiet && !m.quiet || !m.Fits(this)) continue;
      double d;
      m.last = done.TryGetValue(m.name, out d) ? d : -1e9 + rnd.NextDouble() * 1e8;
      if (t - m.last > 420) l.Add(m);
    }
    if (l.Count == 0) return null;
    l.Sort(delegate(MovieBit a, MovieBit b) { return a.last.CompareTo(b.last); });
    return l[rnd.Next(Math.Min(l.Count, Math.Max(2, l.Count / 3)))].name;
  }
  // bangs and long silence: only how loud it is
  void Hear(double t) {
    loud = W.Loud(true);
    float was = slow;
    slow += (loud - slow) * Math.Min(1, K.dtNow * 0.35f);
    if (!Plays || Quiet || t - onAt < 8) return;
    if (loud > 0.3f && loud > 2.4f * was + 0.08f && t - loudAt > 45 && !K.Talking && Big == null) {
      loudAt = t;
      K.Log("movie bang");
      K.Tell("moviebit", "bang", 0);
      foreach (Buddy b in Two)
        if (b.OnEdge && b.Is("movie") && !b.Cutting) {
          b.mvRole = b == lead ? 0 : 1;
          Buddy z = b;
          K.At(b, delegate { z.Do("movie", 0, z.MovieLife("bang")); });
        }
      nextBit = Math.Max(nextBit, t + 12);
      return;
    }
    if (loud > 0.004f && loud < 0.03f) {
      if (softFrom < 0) softFrom = t;
      if (t - softFrom > 25 && Both && t - stirAt > 240) {
        stirAt = softFrom = t;
        Give(Chance(0.5) ? "leanin" : "dozeon");
        nextBit = t + Rnd(25, 50);
      }
    } else softFrom = -1;
  }
  // only one of them sits there: the other one comes on a balloon
  void Join(double t) {
    if (Sitting != 1 || t - missAt < 1.6) return;
    Buddy b = K.A.OnEdge ? K.B : K.A;
    if (!b.Out || b.mon.All != Where && !Reaches(b) || !b.Low || b.Is("moviefloat") || b.Moving || K.HandOn(b)
        || b.stayUntil - t > 180 && t - onAt > 5) {
      missAt = t - 0.6;
      return;
    }
    missAt = t + 20;
    K.At(b, delegate { b.Do("moviefloat", 1, b.MovieFloat(0)); });
  }
  void Go() {
    Big = "moviego";
    bigFrom = K.tNow;
    bool first = true;
    foreach (Buddy b in Two)
      if (b.OnEdge) {
        Buddy z = b;
        bool f = first;
        K.At(b, delegate { z.Do("moviego", 1, z.bare ? z.MovieDown(f) : z.MovieGo(f)); });
        first = false;
      }
  }
  public string forceHow;
  public float forceAt = -1;
  public void Force(string[] a) {
    double t = K.tNow;
    if (a[1] == "start") {
      if (a.Length > 2) force = a[2];
      if (a.Length > 3) forceHow = a[3];
      if (last != null && Room && !On) Begin(null, null);
    } else if (a[1] == "kind") force = a[2];
    else if (a[1] == "at") forceAt = float.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture);
    else if (a[1] == "go") GoNow();
    else if (a[1] == "pose") {
      foreach (Buddy b in Two) {
        b.mvSit = a[2] == "half" ? b.who == 1 ? "stand" : "dangle" : a[2];
        Again3(b);
      }
      poseAt = t + 1e6;
    } else if (a[1] == "change") {
      next3 = a.Length > 2 ? a[2] : null;
      Big = "mv.change";
      bigFrom = t;
      changed = true;
      Give("change", 1);
    } else if (a[1] == "talk") nextTalk = t;
    else if (a[1] == "still") nextBit = nextTalk = t + 1e6;
    else if (a[1] == "bit") {
      nextBit = Math.Max(nextBit, t + 30);
      MovieBit m = MovieBit.Of(a[2]);
      if (m != null && m.n == 1)
        Single(a.Length > 3 && a[3] == "2" ? K.A.who == 2 ? K.A : K.B : K.A.who == 1 ? K.A : K.B, a[2]);
      else {
        if (m != null && m.n == 3) {
          Big = "mv." + a[2];
          bigFrom = t;
        }
        Give(a[2], a.Length > 3 ? int.Parse(a[3]) : 1);
      }
    } else if (a[1] == "put") {
      Buddy b = K.A.who == int.Parse(a[2]) ? K.A : K.B;
      float x = float.Parse(a[3], System.Globalization.CultureInfo.InvariantCulture);
      K.DebugPlace(b, x, Edge - 60 * b.u);
      b.surf = "air";
      b.StartBall(0, 0, 0);
    }
  }
  public void GoNow() { if (On && phase == "sit") Go(); }

  // ---------- words ----------
  bool Talk() {
    Chat q = FilmTalk.Pick(K, Subj);
    if (q == null) return false;
    K.StartChat(q);
    K.Tell("movietalk", q.name, 0);
    return true;
  }
  // a line with a word from the title stays between them
  public bool Mum(string t) {
    if (title == null || t == null) return false;
    if (mum.Contains(t)) return true;
    foreach (string w in Subj.words) if (t.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0) return true;
    return false;
  }
  // nothing they have made is put down in front of the player (over a full screen it stays where it is)
  public bool Before(Mon m, out float a, out float b) {
    a = b = 0;
    if (last == null || last.screen || !last.r.IntersectsWith(m.scr) || last.r.Bottom < m.ground - 45 * m.u
        && last.r.Bottom < m.ground) {
      if (last == null || last.screen || !last.r.IntersectsWith(m.scr) || last.r.Bottom <= m.ground - 45 * m.u)
        return false;
    }
    a = last.r.Left;
    b = last.r.Right;
    return true;
  }
}

// ================= in the brain =================
partial class PetBrain {
  Movie film0;
  public Movie Film {
    get {
      if (film0 == null) film0 = new Movie(this, ((BoxWorld)W).w, rndSeed ^ 77171);
      return film0;
    }
  }
  int rndSeed;
  public bool Pending2 { get { return A.next != null || B.next != null || pairNext != null; } }
  public void DropPlans() {
    A.next = B.next = pairNext = null;
    A.standby = B.standby = false;
  }
  public bool FilmReady(Buddy b) { return ReadyFor(b) && !HandOn(b) && !OnBar(b); }
  public bool BusyNow { get { return AtWork || asks > 0 || RingingTimer || panelOpen; } }
  public bool Talking { get { return talk != null || chat != null; } }
  public List<Rectangle> Drawn() {
    List<Rectangle> l = new List<Rectangle>();
    foreach (KeyValuePair<double, Rectangle> q in drew) if (!l.Contains(q.Value)) l.Add(q.Value);
    foreach (Layer y in Layers) if (!l.Contains(y.r)) l.Add(y.r);
    return l;
  }
}

partial class Buddy {
  public bool OnEdge { get { return surf == "win" && winH == Movie.LEDGE; } }
  public string mvDo, mvRun, mvHat;
  public int mvRole;
  public bool mvOn;
  public float mvX, mvY;
  public double glassTill = -1;
  bool In3D { get { return OnEdge && K.tNow < glassTill; } }
  Movie Mv { get { return K.Film; } }
  int Mside { get { return bare && !Mv.Close ? X < (Mv.L + Mv.R) / 2 ? -1 : 1 : Mv.Side(this); } }
  float Mx { get { return Mside * Couch.SIT / Vehicle.UK; } }
  void MvLook() {
    Movie m = Mv;
    P.lx = Cl(((m.L + m.R) / 2 - X) / (200 * u), -1, 1) * 0.6f - Mside * 0.12f;
    P.ly = -0.95f;
  }
  // how he sits there when nothing happens: turned and with his legs like on the message box, there is only one way to sit (clawd_pet_bar.cs, SitOnEnd)
  void MvBase() {
    P.Reset();
    Sitting(MvWay);
    P.dy = bare || Mv.c == null ? -mvDip : Mv.c.HighOf(Mside);
    dir = -Mside;
    P.turn = SEATED;
    MvLook();
    if (Now < glassTill) P.eyes = "3d";
  }
  // he has come up to the bare edge and stands on it: down on his bottom, legs over it, like at the end of the message box
  IEnumerator MvDownOn() {
    if (!bare || MvWay != "dangle" || P.dangle > 0.5f) yield break;
    yield return SitOnEnd(-Mside);
    if (OnEdge) MvLook();
  }

  public IEnumerator MovieLife() { return MovieLife(null); }
  public IEnumerator MovieLife(string first) {
    bool down = bare && first == null && MvWay == "dangle" && !Low3;
    if (down) {
      P.Reset();
      P.dy = -mvDip;
    } else MvBase();
    mvDo = first;
    mvRun = null;
    if (mvX != 0 || mvY != 0) yield return MvShift(0, 5);
    if (down && mvDip < 0.5f) {
      while (K.HandOn(this) && OnEdge) {
        LookCursor(true);
        yield return 0.1f;
      }
      if (!OnEdge) yield break;
      yield return TakeSeat();
      if (!OnEdge) yield break;
      MvBase();
    }
    double look = Now + Rnd(2, 6), end = 0;
    int what = 0;
    float ph = Rnd(0, 6);
    if (MvWay == "hang" && mvDip < 1) yield return MvLower();
    else if (MvWay != "hang" && mvDip > 0.5f) {
      yield return MvHeave();
      if (!OnEdge) yield break;
      P.dangle = 0;
      if (MvWay == "dangle") yield return SitOnEnd(-Mside);
      if (!OnEdge) yield break;
      MvBase();
    }
    while (OnEdge && Mv.On) {
      if (mvDo != null) {
        string n = mvDo;
        mvDo = null;
        mvRun = n;
        P.kick = 0;
        P.on0 = P.on1 = P.front = false;
        if (mvDip > 0.5f) {
          yield return MvHeave();
          if (!OnEdge) break;
          MvBase();
          P.dangle = 1;
        }
        yield return MvBit(n, mvRole);
        if (!OnEdge) break;
        if (Math.Abs(mvX) > 0.5f) yield return MvShift(0, 4);
        mvRun = null;
        mvX = mvY = 0;
        MvBase();
        if (MvWay == "hang" && Mv.On) yield return MvLower();
        look = Now + Rnd(3, 8);
        continue;
      }
      if (Now > look) {
        what = rnd.Next(9);
        end = Now + Rnd(0.8, 2.4);
        look = end + Rnd(3, 11);
        if (what == 3) q.v += 2;
      }
      bool n1 = Now < end;
      Buddy o = K.Other(this);
      if (K.HandOn(this)) LookCursor(false);
      else if (n1 && what == 0 && o.OnEdge) LookAt(o.Centre.x, o.Centre.y, false);
      else if (n1 && what == 1 && Fresh) LookCursor(false);
      else if (n1 && what == 2) {
        P.lx = 0.8f;
        P.ly = -0.9f;
      } else if (n1 && what == 5) {
        P.lx = -0.8f;
        P.ly = -0.9f;
      } else MvLook();
      P.lean = 1.1f * Sin2(Now * 0.9 + ph) + (n1 && what == 6 ? 5 : 0);
      P.bx = n1 && what == 4 ? 0.35f : 0;
      if (Now > glassTill && P.eyes == "3d") P.eyes = null;
      if (P.eyes == "big") P.eyes = null;
      MvPose(ph);
      yield return null;
    }
    mvRun = null;
  }
  // it is gone, couch and all: left, right, down. After that he drops (Lost)
  public IEnumerator MovieLost() {
    P.Reset();
    P.dy = -mvDip;
    if (mvDip > 0.5f) Paws();
    P.eyes = "big";
    P.turn = 12;
    P.dangle = 0;
    q.v += 3;
    yield return 0.14f;
    for (int i = 0; i < 2; i++) {
      P.lx = (i == 0 ? 1 : -1) * Mside * 0.95f;
      P.turn = 26;
      dir = (i == 0 ? 1 : -1) * Mside;
      yield return 0.3f;
    }
    P.lx = 0;
    P.ly = 1;
    P.turn = 10;
    while (OnEdge && Mv.phase == "lost") yield return null;
  }
  // down on the floor: he waits for it there, looking up and about
  public IEnumerator MovieWait() {
    P.turn = 14;
    float ph = Rnd(0, 6);
    while (OnSurf && Mv.On && Mv.phase == "lost") {
      P.lx = 0.8f * Sin2(Now * 1.6 + ph);
      P.ly = -0.85f;
      yield return null;
    }
    P.lx = P.ly = 0;
  }
  // along the seat with a small hop, to = how far from his own place (u)
  IEnumerator MvShift(float to, float high) {
    float x0 = mvX, y0 = mvY, T = Cl((Math.Abs(to - x0) + Math.Abs(y0) * 0.5f) / 60, 0.22f, 1.4f);
    if (Math.Abs(to - x0) > 0.3f || Math.Abs(y0) > 0.3f)
      yield return For(T, delegate(float k) {
        mvX = Lerp(x0, to, Ease(k));
        mvY = y0 * (1 - k) + high * Sin2(k * 3.14159);
      });
    mvX = to;
    mvY = 0;
    q.v -= 4;
    if (Mv.c != null && !bare) Mv.c.Sink(Mside);
  }

  // ---------- how he gets there ----------
  public IEnumerator MovieCome(bool lead) {
    Movie m = Mv;
    P.turn = 16;
    LookAt(m.FloorX, m.Edge, false);
    q.v += 3;
    yield return lead ? 0.5f : 0.9f;
    if (lead && !m.Quiet) SayV("mv.start");
    yield return lead ? 1.1f : 0.5f;
    yield return StandUp();
    P.lx = P.ly = 0;
    if (surf == "win") yield return GetDown();
    if (!OnSurf || !m.Coming) yield break;
    float half = (Couch.WIDE / 2 + 7) * u;
    yield return Go(Cl(m.FloorX + Mside * half, mon.Min, mon.Max), Math.Abs(m.FloorX - X) > 900 * s ? "run"
        : Math.Abs(m.FloorX - X) > 260 * s ? "trot" : "walk");
    if (!OnSurf || !m.Coming) yield break;
    dir = -Mside;
    P.turn = 44;
    double t0 = Now;
    if (lead) {
      Buddy o = K.Other(this);
      while (o.Is("moviecome") && Math.Abs(o.X - m.FloorX) > half + 30 * u && Now - t0 < 50 && m.Coming) {
        P.lx = 0.6f * dir;
        yield return null;
      }
      if (!m.Coming) yield break;
      P.a1 = 1.8f;
      P.f1 = 1.4f;
      q.v += 4;
      yield return 0.18f;
      m.Unfold(this);
      P.a1 = P.f1 = 0;
    }
    while (m.c == null && Now - t0 < 20 && m.Coming) yield return null;
    yield return lead ? 0.75f : 1.15f;
    if (!OnSurf || !m.Coming || m.c == null) yield break;
    Couch c = m.c;
    yield return HopIn(c, Mx, SeatAt(c, 0));
    if (surf != "wall") yield break;
    m.aboard++;
    c.Sink(Mside);
    Sitting(c.Pose());
    P.a0 = P.a1 = 0;
    dir = -Mside;
    P.turn = SEATED;
    t0 = Now;
    bool told = false;
    while (m.On && m.c == c && !m.Sits) {
      if (m.phase == "drop" || m.phase == "rest") {
        yield return MovieDrop(c);
        yield break;
      }
      c.Seat(this, Mx, SeatAt(c, 0), 0);
      if (lead && m.phase == "come" && (m.aboard > 1 && Now - t0 > 0.5 || Now - t0 > 5)) m.Off();
      if (m.phase == "fly") {
        P.ly = -0.8f;
        bool fire = c.lift == "rockets";
        if (!told && !lead && !m.Quiet && m.how != "here") {
          told = true;
          SayV("mv.up", 2);
        }
        P.eyes = fire ? who == 1 ? "star" : "strain" : null;
        P.a0 = P.a1 = fire ? who == 1 ? 2.2f : 0.6f : 0;
      }
      yield return null;
    }
    if (!m.On || m.c != c) {
      Fall(null);
      yield break;
    }
    MvSeat(c);
    P.eyes = "happy";
    yield return 0.5f;
    P.eyes = null;
  }
  void MvSeat(Couch c) {
    surf = "win";
    winH = Movie.LEDGE;
    winR = Mv.Rect;
    scripted = tumble = false;
    VX = VY = 0;
    justLanded = false;
    landAt = Now;
    mvOn = true;
    mvX = mvY = 0;
    X = Mv.Seat(this);
    Y = Mv.Level(this);
    spanL = Mv.L + 3 * u;
    spanR = Mv.R - 3 * u;
    MvBase();
    if (bare && MvWay == "dangle") P.dangle = 0;
    dyS.Snap(P.dy);
    hipInit = false;
    q.v -= 3;
  }
  public IEnumerator FilmTrip(Mon m) {
    if (surf == "win") yield return GetDown();
    if (surf != "ground") yield break;
    yield return TripTo(m, false, null);
    if (mon.All == m.All) {
      outUntil = stayUntil = Now + 1500;
      stayAt = null;
    }
  }
  // it is over: a stretch, a word, and down on the parachute
  public IEnumerator MovieGo(bool lead) {
    Movie m = Mv;
    MvBase();
    P.ly = 0;
    yield return lead ? 0.2f : 0.7f;
    P.a0 = P.a1 = 2.2f;
    P.q = 0.14f;
    P.eyes = "closed";
    P.mouth = "o";
    yield return 0.9f;
    P.a0 = P.a1 = P.q = 0;
    P.eyes = P.mouth = null;
    q.v -= 3;
    if (lead && !m.Quiet) SayV("mv.go");
    yield return 1.6f;
    if (!OnEdge || m.c == null) yield break;
    Couch c = m.c;
    if (lead) m.Down();
    else while (m.On && m.c == c && m.Sits && OnEdge) yield return null;
    if (!m.On || m.c != c) yield break;
    Lift();
    P.dy = 0;
    dyS.Snap(0);
    while (m.On && m.c == c && m.phase == "down") {
      c.Seat(this, Mx, SeatAt(c, 0), 0);
      P.ly = 0.7f;
      yield return null;
    }
    if (!m.On || m.c != c) {
      Fall(null);
      yield break;
    }
    yield return lead ? 0.15f : 0.4f;
    yield return HopOut(c, new Goal(K, mon, X), Mside * (Couch.WIDE / 2 + 2) * u);
    dir = -Mside;
    P.turn = 34;
    yield return 0.5f;
    P.a1 = 1.4f;
    yield return 0.3f;
    P.a1 = 0;
    double t0 = Now;
    Buddy o = K.Other(this);
    while (o.Is("moviego") && !o.OnSurf && Now - t0 < 2) yield return null;
    yield return 0.5f;
  }
}
