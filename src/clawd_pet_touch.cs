// Clawd the desktop pet: what happens when the owner clicks him or strokes him with the mouse.
//   - Every click squashes him at once. A new answer comes as soon as the last one could be read.
//   - About half the answers are words, the rest is a sound, a look or a small movement.
//   - Many clicks in a row: he gets ticklish, dizzy, sulks, gives in (not always all of it, not always in this order), and then
//     he is simply glad about the company. Some lines start a small game: a paw to slap, two fists to guess from, a secret.
//   - He stays where he is and goes on with what he was doing afterwards (Over: something small on top of the act that runs).
//     Is he in the middle of something big, then he only gives a jolt and a word.
// Also here: the small movements that go with a line (Gest), talking to himself (Mutter) and the little chats of the two (ChatMaybe).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

class Touch {
  // last touched at all, last clicked; is this the first today, how many days since the last one
  public double any = -1e9, at = -99;
  public bool first;
  public int days;
  // this row of clicks
  public int row, answers, phase, inPhase, mark, step;
  public int[] plan;
  public bool closed, envy;
  // this stroking
  public double petAt = -99, petFrom, petSay, joyAt, longAt;
  public string petHow = "lean";
  public bool joy, much;
  // he asked for something: the next click is the answer
  public string game;
  public double gameTill;
  public readonly List<string> moves = new List<string>();
  public readonly List<int> deck = new List<int>(), petDeck = new List<int>();
}
class Cut {
  public int depth, dir;
  public double left;
  public PetPose was;
  public float goalX;
  public string what;
}

partial class PetBrain {
  static readonly string[] PHASE = { "click", "click.tickle", "click.dizzy", "click.sulk", "click.givein", "click" };
  static readonly int[] MARKS = { 25, 50, 75, 100, 150, 200, 250, 300, 400, 500, 600, 700, 800, 900, 1000, 1500,
      2000, 3000, 5000, 10000 };
  // the owner's hand is on him, whatever for: first time today? how long has it been?
  public void Handled(Buddy b) {
    Touch T = b.touch;
    double t = tNow;
    if (t - T.any > 60) {
      double was = LifeOn ? Life.Get("touch" + b.who) : 0, five = t - (W.Local.TimeOfDay.TotalHours + 19) % 24 * 3600;
      T.first = LifeOn && (was > 0 ? was < five : Life.Today("boops") + Life.Today("pets") +
          Life.Today("picked") < 1);
      T.days = was > 0 && t > was ? (int)((t - was) / 86400) : 0;
    }
    T.any = t;
    if (LifeOn) {
      Life.all["touch" + b.who] = Math.Floor(t);
      Life.dirty = true;
    }
  }
  public bool HandOn(Buddy b) { return tNow - b.touch.any < 4; }
  void Clicked(Buddy b) {
    Touch T = b.touch;
    double t = tNow;
    if (t - T.at > 3.6) {
      T.row = T.answers = T.phase = T.inPhase = T.mark = T.step = 0;
      T.plan = null;
      T.closed = T.envy = false;
    }
    T.at = t;
    T.row++;
    if (b.OnSurf && !b.scripted) b.Jolt(-9, -40);
    else b.Jolt(-8, 0);
    if (T.game != null) {
      if (t < T.gameTill && b.At("boop")) {
        string g = T.game;
        T.game = null;
        b.Over("boop", b.Game(g));
        return;
      }
      T.game = null;
    }
    bool mark = T.mark < MARKS.Length && T.row >= MARKS[T.mark];
    if (mark) while (T.mark < MARKS.Length && T.row >= MARKS[T.mark]) T.mark++;
    // he is still saying something, let it be read
    if (!mark && b.bub != null && t - b.bub.t0 < Math.Max(0.85, 0.3 + 0.042 * b.bub.text.Length)) return;
    if (b.CalledOut()) {
      if (b.bub == null) b.Answer(Words.Pick(this, b, "click", null), 0);
      return;
    }
    if (b.Is("sleep") || b.Is("nap")) {
      if (b.who == 2 && T.row == 1 && b.P.loaf > 0.5f && !b.Cutting && b.Chance(0.45)) b.Over("mumble", b.Mumble());
      else b.Do("startled", 2, b.Chance(b.who == 2 ? 0.55 : 0.25) ? b.WakeSlow() : b.Startled());
      return;
    }
    if (!b.Calm || duo != null && !Box.Far(b) || b.act != null && b.act.prio > 0 && !b.Mine) {
      if (b.bub == null && b.Out && b.surf != "held" && !b.Is("arrive") && !b.Is("leave")
          && Ready("busyline" + b.who, 5)) {
        Used("busyline" + b.who);
        b.Answer(Words.Pick(this, b, "click.busy", null), 0);
      }
      return;
    }
    T.answers++;
    T.inPhase++;
    if (T.plan == null) {
      if (T.answers > 4 || T.row >= 7 && T.answers > 2) {
        T.plan = Row(b);
        T.step = 0;
        T.phase = T.plan[0];
        T.inPhase = 1;
      }
    } else if (T.step < T.plan.Length && T.inPhase > (T.phase == 1 ? 3 : T.phase == 2 ? 2 : T.phase == 3
        ? (b.who == 1 ? 2 : 3) : 1)) {
      T.step++;
      T.phase = T.step < T.plan.Length ? T.plan[T.step] : 5;
      T.inPhase = 1;
    }
    string key = mark ? "click.count" : PHASE[T.phase];
    bool news = T.answers == 1 && (T.first || T.days >= 2 || t - b.wokeAt < 90);
    int kind = mark || news || T.inPhase == 1 && T.phase > 0 && T.phase < 5 ? 0 : Deal(T.deck, b);
    if (kind == 1 && T.phase > 0 && T.phase < 5) kind = 2;
    VLine v = kind == 0 ? Words.Pick(this, b, key, null) : null;
    if (kind == 1 || kind == 0 && v == null) v = Words.Pick(this, b, "sound", null);
    if (news) {
      T.first = false;
      T.days = 0;
    }
    b.Over("boop", b.Reaction(v, mark ? 1 : 0, v != null && v.ges != null ? v.ges : b.Move(T.phase, v == null),
        T.phase));
    Envy(b);
  }
  // words, a sound, only a movement: two, one and one out of every four, in a new order each time
  int Deal(List<int> d, Buddy b) {
    if (d.Count == 0) {
      d.AddRange(new int[] { 0, 0, 1, 2 });
      for (int i = 3; i > 0; i--) {
        int j = b.rnd.Next(i + 1), x = d[i];
        d[i] = d[j];
        d[j] = x;
      }
    }
    int r = d[0];
    d.RemoveAt(0);
    return r;
  }
  static int[] Row(Buddy b) {
    double r = b.rnd.NextDouble();
    return r < 0.4 ? new int[] { 1, 2, 3, 4 } : r < 0.6 ? new int[] { 1, 3, 4 } : r < 0.75 ? new int[] { 2, 1, 4 }
        : r < 0.9 ? new int[] { 1, 2, 4 } : new int[] { 3, 1, 4 };
  }

  // the other one sees it and wants some too
  Buddy envious;
  double envyAt;
  void Envy(Buddy b) {
    Touch T = b.touch;
    Buddy o = Sees(b);
    if (T.envy || envious != null || o == null || !Ready("envy", 45) || !b.Chance(0.4)) return;
    T.envy = true;
    envious = o;
    envyAt = tNow + Rnd(0.7, 1.6);
  }

  // strokes: back and forth over him (called for every few strokes)
  void Petted(Buddy b, double t) {
    Touch T = b.touch;
    Touched();
    Handled(b);
    if (LifeOn) {
      Life.Bump("pets", 1);
      Life.Bump("pets" + b.who, 1);
      Life.Note("pets", "", Life.Today("pets"), b.who);
      Life.Feel(0.07, 0.006);
      Life.Nature("cuddly", 0.004);
    }
    if (asks > 0) Out.Enqueue("ack");
    bool anew = t - T.petAt > 2.4;
    T.petAt = t;
    if (b.Is("sleep") || b.Is("nap")) {
      if (Ready("hearts", 1.6)) {
        Used("hearts");
        Hearts(b, 1);
      }
      if (b.bub == null && Ready("dreamt" + b.who, 6) && b.Chance(0.6)) {
        Used("dreamt" + b.who);
        b.Answer(Words.Pick(this, b, "pet.asleep", null), 2);
      }
      return;
    }
    b.petUntil = t + 1.5;
    if (Ready("hearts", 0.8)) {
      Used("hearts");
      Hearts(b, 1 + rnd.Next(2));
    }
    if (anew) {
      T.petFrom = t;
      T.petSay = t + Rnd(0.4, 0.8);
      T.joyAt = t + Rnd(5.5, 8);
      T.longAt = t + Rnd(15, 22);
      T.joy = T.much = T.envy = false;
      T.petHow = b.HowPetted();
    }
    // in the middle of something: a few hearts, and he goes on
    if (b.act != null && b.act.prio > 0 && !b.Mine) return;
    if (!b.At("petted")) b.Over("petted", b.Petting());
    if (!anew && t - T.petFrom > 2) Envy(b);
  }

  // every frame
  void TouchStep(double t) {
    foreach (Buddy b in new Buddy[] { A, B }) {
      Touch T = b.touch;
      if (b.Out) {
        if (b.upAt > 1e17) b.upAt = t;
      } else b.upAt = 1e18;
      bool z = b.Asleep;
      if (z) {
        if (b.sleptAt < 0) b.sleptAt = t;
      } else if (b.sleptAt >= 0) {
        if (t - b.sleptAt > 20) {
          b.napMin = (t - b.sleptAt) / 60;
          b.wokeAt = t;
        }
        b.sleptAt = -1;
      }
      // a real throw: set down gently he does not tumble
      if (b.Is("thrown") && b.act.t0 != b.thrownT0) {
        b.thrownT0 = b.act.t0;
        if (b.tumble) {
          if (LifeOn) Life.Bump("throws" + b.who, 1);
          Flew(b);
        }
      }
      // a long row of clicks is over: he has something to say about it
      if (T.row >= 8 && !T.closed && t - T.at > 3.7) {
        T.closed = true;
        if (b.Calm && duo == null && b.act != null && b.act.prio < 1 && !z && b.Chance(0.8)) {
          cb = b;
          VLine v = Words.Pick(this, b, "click.after", null);
          if (v != null) b.Over("boop", b.Reaction(v, 0, v.ges != null ? v.ges : b.Move(0, false), 0));
        }
      }
    }
    if (envious != null && t > envyAt) {
      Buddy o = envious;
      envious = null;
      Buddy b = Other(o);
      if (Sees(b) == o && o.Free && duo == null && t - Math.Max(b.touch.at, b.touch.petAt) < 4) {
        bool near = SideBySide(o, b);
        VLine v = near ? Words.Pick(this, o, "jealous", null) : null;
        if (v != null || !near) {
          Used("envy");
          cb = o;
          o.Over("envy", o.Envying(b, v));
        }
      }
    }
    cb = A;
  }
}

partial class Buddy {
  public double sleptAt = -1, thrownT0;
  public Cut cut;
  public bool Cutting { get { return cut != null; } }
  public bool Asleep { get { return (Is("sleep") || Is("nap")) && (P.loaf > 0.5f || surf == "inside"); } }
  // an answer to the owner himself
  public bool Mine { get { return Is("boop") || Is("petted") || Is("superHappy") || Is("grumpy"); } }
  // really nothing to do: he sits, stands or strolls about.
  static readonly HashSet<string> IDLING =
      new HashSet<string>("spot idle walk sit stretch yawn watch edgesit".Split(' '));
  public bool Spare {
    get {
      return Free && IDLING.Contains(act.name) && next == null && bub == null && P.over == null && P.prop == null
          && P.h1 == null && K.duo == null && K.talk == null && K.chat == null && !K.HasToys(this)
          && K.tNow - wokeAt > 25;
    }
  }
  // nothing going on that a word would disturb
  public bool Free { get { return Calm && !Cutting && !Asleep && act != null && act.prio == 0; } }

  // is he busy with this answer?
  public bool At(string what) { return cut != null ? cut.what == what : Is(what); }
  // something small on top of what he is doing. He keeps his seat and what he holds, and afterwards he goes on where he was
  public void Over(string what, IEnumerator e) {
    if (e == null) {
      if (cut != null) Uncut();
      return;
    }
    string name = what == "petted" ? what : "boop";
    if (act == null || act.name == "boop" || act.name == "petted") {
      Do(name, 1, e);
      return;
    }
    if (cut == null) {
      cut = new Cut();
      cut.depth = co.Depth;
      cut.left = co.Left(K.tNow);
      cut.was = P.Clone();
      cut.goalX = goalX;
      cut.dir = dir;
    } else co.Drop(cut.depth);
    touch.game = what == "boop" ? touch.game : null;
    cut.what = what;
    goalX = float.NaN;
    tap = 0;
    PetPose w = cut.was;
    P.sit = w.sit;
    P.loaf = w.loaf;
    P.dangle = w.dangle;
    P.cap = w.cap;
    P.Soft();
    co.Push(OnTop(e));
    Log("over " + what);
  }
  IEnumerator OnTop(IEnumerator e) {
    yield return e;
    while (surf == "air") yield return null;
    Uncut();
  }
  void Uncut() {
    Cut c = cut;
    if (c == null) return;
    cut = null;
    co.Drop(Math.Max(c.depth, 0) + (co.Depth > c.depth ? 1 : 0));
    P.From(c.was);
    dir = c.dir;
    goalX = c.goalX;
    tap = 0;
    roll = float.NaN;
    co.Wait(K.tNow + c.left);
  }
  public bool Answer(VLine v, int style) {
    if (v == null) return false;
    must = true;
    bool r = SayLine(v, style, null, null);
    must = false;
    return r;
  }

  // ---------- clicked ----------
  // what he does when the line does not say: by itself, then for tickled, dizzy, sulking, giving in; first Clawd 1, then Clawd 2
  static readonly string[][] MOVES = { new string[] { "hop", "wiggle", "tilt", "nod", "armsup", "star", "laugh",
      "poke", "bounce", "boing", "proud", "look", "wave", "gasp", "jelly", "shy", "duck" },
      new string[] { "tilt", "nod", "look", "roll", "doubt", "peek", "jelly", "shrug", "sleepy", "wiggle", "sigh",
      "belly", "chew", "tap", "duck", "boing" }, new string[] { "laugh", "wiggle", "bounce", "jelly", "flail" },
      new string[] { "laugh", "wiggle", "jelly", "shy", "duck" }, new string[] { "dizzy", "tip" },
      new string[] { "dizzy", "tip" }, new string[] { "puff" }, new string[] { "puff", "sigh" },
      new string[] { "flop", "armsup", "laugh" }, new string[] { "flop", "sigh", "jelly" } };
  static readonly string[][] SILENT = { new string[] { "hop", "wiggle", "tilt", "star", "laugh", "poke", "boing",
      "look", "wave", "gasp", "jelly", "shy", "duck", "wink", "tongue", "flop", "tip", "hide", "back", "stretch",
      "love", "freeze", "peek", "flail", "salute" }, new string[] { "tilt", "look", "roll", "doubt", "peek", "jelly",
      "shrug", "sleepy", "wiggle", "sigh", "belly", "chew", "tap", "duck", "boing", "wink", "tongue", "flop", "tip",
      "hide", "back", "yawn", "love", "freeze", "poke" } };
  // never one of his last eight
  public string Move(int phase, bool silent) {
    string[] l = silent && (phase == 0 || phase == 5) ? SILENT[who - 1]
        : MOVES[(phase == 5 ? 0 : phase) * 2 + who - 1];
    List<string> c = new List<string>();
    foreach (string x in l) if (!touch.moves.Contains(x)) c.Add(x);
    string g = c.Count > 0 ? c[rnd.Next(c.Count)] : l[rnd.Next(l.Length)];
    return g;
  }
  public IEnumerator Reaction(VLine v, int style, string g, int phase) {
    touch.moves.Add(g);
    if (touch.moves.Count > 8) touch.moves.RemoveAt(0);
    P.eyes = "closed";
    if (!Low3) P.turn = Math.Min(P.turn, 24);
    yield return 0.09f;
    P.eyes = null;
    Answer(v, g == "whisper" ? 2 : g == "shout" ? 1 : style);
    // stands there with his back to the hand until it stops
    if (phase == 2) P.dizzy = true;
    if (phase == 3) {
      dir = K.cur.X > X ? -1 : 1;
      P.turn = 128;
      P.puff = true;
      P.eyes = "grumpy";
      q.v += 3;
      while (K.tNow - touch.at < 2.6) {
        P.lean = 2.5f * Sin2(Now * 2.2);
        yield return null;
      }
      P.turn = 62;
      P.lx = -0.8f;
      yield return 0.5f;
      P.puff = false;
      yield break;
    }
    // and a look at whoever did that
    if (phase == 1 || phase == 5) P.blush = true;
    yield return Gest(g);
    P.dizzy = false;
    double t0 = Now;
    while (Now - t0 < 0.55) {
      LookCursor(!Low3);
      yield return null;
    }
  }
  // the first click does not get him up
  public IEnumerator Mumble() {
    P.eyes = "sleepy";
    P.lid = 0.4f;
    P.lean = -2;
    yield return 0.35f;
    Answer(K.Words.Pick(K, this, "nap.mumble", null), 2);
    yield return 1.5f;
    P.eyes = "sleep";
    P.lid = 0;
    P.lean = 4;
    yield return 0.6f;
  }
  // no jump: one eye, then who did that, then the rest of him
  public IEnumerator WakeSlow() {
    P.loaf = 0.9f;
    P.sit = 0;
    P.lean = 4;
    P.eyes = "wink";
    q.v -= 3;
    yield return 0.75f;
    LookCursor(false);
    P.lean = -2;
    yield return 0.55f;
    P.eyes = "sleepy";
    Answer(K.Words.Pick(K, this, "woken.up", null), who == 2 ? 2 : 0);
    yield return 1.0f;
    P.loaf = 0.4f;
    P.q = -0.05f;
    yield return 0.4f;
    P.loaf = 0;
    P.lean = 0;
    P.q = 0;
    q.v += 2;
    yield return 0.5f;
    if (Chance(0.6)) yield return Gest("yawn");
    yield return Stretch(false);
  }
  public IEnumerator Envying(Buddy b, VLine v) {
    dir = b.X > X ? 1 : -1;
    if (!Low3 || P.turn > 0) P.turn = 40;
    P.lx = dir;
    P.eyes = who == 1 ? "big" : "sly";
    yield return 0.45f;
    if (v != null) Answer(v, 0);
    else yield return 0.5f;
    P.eyes = null;
    yield return Gest(v == null ? who == 1 ? "tilt" : "sigh" : v.ges != null ? v.ges : who == 1 ? "wave" : "sigh");
    P.turn = 40;
    P.lx = dir;
    yield return 0.8f;
  }

  // the next click was the answer to something he asked for
  public IEnumerator Game(string g) {
    if (g == "five") {
      bool full = Full;
      if (!full) {
        P.turn = 12;
        P.a1 = 2.2f;
        P.f1 = 2.6f;
      }
      yield return 0.05f;
      V h = Hand(1);
      K.Spark(h.x, h.y, 9);
      PFx r = K.Fx("ring", h.x, h.y);
      r.life = 0.4f;
      Jolt(-5, 0);
      P.lean = -5;
      Answer(K.Words.Pick(K, this, "five.yes", null), 1);
      P.eyes = "star";
      yield return 0.25f;
      P.f1 = 0;
      P.lean = 0;
      yield return Gest("armsup");
    }
    // the side he clicked on
    else if (g == "guess") {
      bool front = K.cur.X > X == dir > 0, yes = Chance(0.5);
      P.turn = 0;
      P.ly = 0.3f;
      P.lx = K.cur.X > X ? 0.8f : -0.8f;
      P.a0 = P.a1 = 0.7f;
      P.f0 = P.f1 = 1.6f;
      yield return 0.3f;
      if (front) {
        P.a1 = 1.5f;
        if (yes) P.h1 = "cookie";
      } else {
        P.a0 = 1.5f;
        if (yes) P.h0 = "cookie";
      }
      P.amt = 1;
      P.eyes = yes ? "star" : null;
      Answer(K.Words.Pick(K, this, yes ? "guess.yes" : "guess.no", null), 0);
      yield return 1.5f;
      P.h0 = P.h1 = null;
      P.a0 = P.a1 = P.f0 = P.f1 = 0;
      yield return Gest(yes ? "chew" : "laugh");
    } else if (g == "secret") {
      P.eyes = null;
      dir = K.cur.X > X ? 1 : -1;
      Answer(K.Words.Pick(K, this, "click.secret", null), 2);
      yield return Gest("whisper");
      yield return 0.6f;
    } else if (g == "dare") {
      P.eyes = "big";
      Answer(K.Words.Pick(K, this, "dare.yes", null), 0);
      yield return Gest(who == 1 ? "gasp" : "sigh");
    }
    touch.game = null;
    yield return 0.3f;
  }
  // waits for the click it belongs to
  IEnumerator Ask(string g, double sec, string none) {
    touch.game = g;
    touch.gameTill = Now + sec;
    double t0 = Now;
    while (Now - t0 < sec) {
      float e = (float)(Now - t0);
      LookCursor(false);
      if (g == "five") {
        P.a1 = 2.05f + 0.12f * Sin2(e * 7);
        P.f1 = 0.9f;
        P.hip = 3.3f;
      } else if (g == "guess") {
        P.turn = 0;
        P.a0 = 0.75f + 0.12f * Sin2(e * 5);
        P.a1 = 0.75f - 0.12f * Sin2(e * 5);
        P.f0 = P.f1 = 1.9f;
      } else if (g == "secret") {
        P.lean = 5;
        P.eyes = "sly";
      } else P.eyes = e % 1.4f < 0.8f ? "closed" : "wink";
      yield return null;
    }
    touch.game = null;
    P.a0 = P.a1 = P.f0 = P.f1 = P.lean = 0;
    P.hip = 3;
    P.eyes = null;
    if (none != null) {
      Answer(K.Words.Pick(K, this, none, null), 0);
      yield return Gest(who == 1 ? "tilt" : "shrug");
    }
  }

  // ---------- stroked ----------
  static readonly string[] HOW = { "lean", "melt", "kick", "arms", "topple", "chin", "purr" };
  public string HowPetted() {
    List<string> c = new List<string>(HOW);
    c.Remove(touch.petHow);
    if (Full) c.Remove("arms");
    if (P.dangle > 0.5f) {
      c.Remove("melt");
      c.Remove("topple");
    }
    return c[rnd.Next(c.Count)];
  }
  public IEnumerator Petting() {
    Touch T = touch;
    double t0 = Now;
    bool low = Low3, full = Full, doze = false;
    float loaf0 = P.loaf, sit0 = P.sit, turn0 = low ? P.turn : 14;
    if (!low) P.turn = 14;
    while (Now < petUntil) {
      float e = (float)(Now - t0), on = Ease(e * 2), to = Cl((K.cur.X - X) / (12 * s), -9, 9) * dir, w = Sin2(e * 9);
      P.eyes = doze ? "sleep" : "happy";
      P.blush = true;
      if (low) P.sit = sit0;
      P.lx = Cl((K.cur.X - X) / (60 * s), -1, 1);
      if (doze) {
        P.loaf = 1;
        P.lean = 3 + 0.3f * to;
        P.q = -0.09f + 0.03f * Sin2(e * 2);
        if (K.Ready("petz" + who, 1.7)) {
          K.Used("petz" + who);
          V h = OnBody(6, -9);
          K.Zed(this, h.x, h.y);
        }
      } else
        switch (T.petHow) {
          case "melt":
            {
              float k = Ease(e / 3.5f);
              P.loaf = Math.Max(loaf0, k * 0.85f);
              P.splay = 0.6f * k;
              P.q = -0.03f - 0.1f * k + 0.02f * w;
              P.lean = 0.5f * to;
              break;
            }
          case "kick":
            P.lean = 5 + 0.4f * to;
            P.q = -0.04f + 0.02f * w;
            tap = Math.Max(0, Sin2(e * 26)) * 1.2f * on;
            P.eyes = "closed";
            break;
          case "arms":
            P.a0 = P.a1 = on * (2.0f + 0.2f * w);
            P.f0 = 0.4f * w;
            P.f1 = -0.4f * w;
            P.q = 0.05f + 0.03f * w;
            P.lean = 0.5f * to;
            break;
          case "topple":
            {
              float k = e % 4.2f;
              P.lean = k < 3.2f ? Lerp(2, low ? 13 : 19, Ease(k / 3.2f)) : -4;
              if (k >= 3.2f && k < 3.26f) {
                q.v += 2;
                P.eyes = "big";
              }
              P.q = -0.05f;
              if (!full) P.a0 = P.a1 = k > 3.2f ? 1.4f : 0.2f;
              break;
            }
          case "chin":
            P.ly = -1;
            P.lean = -7 + 0.4f * to;
            P.q = 0.07f + 0.015f * w;
            P.eyes = "closed";
            break;
          case "purr":
            Tremble(0.3f * on);
            P.q = -0.05f + 0.02f * Sin2(e * 5);
            P.lean = 0.7f * to;
            P.eyes = "closed";
            break;
          default:
            P.lean = to + 2 * w;
            P.q = -0.06f + 0.035f * Sin2(e * 18);
            if (!full) P.a0 = P.a1 = 0.35f + 0.25f * w;
            break;
        }
      if (Now > T.petSay && bub == null) {
        T.petSay = Now + Rnd(3, 4.8);
        int kind = Now - T.petFrom < 1.5 && Chance(0.5) ? 0 : DealPet();
        if (kind < 2 && !doze) {
          VLine v = kind == 0 ? K.Words.Pick(K, this, "pet", null) : null;
          if (v == null) v = K.Words.Pick(K, this, "pet.sound", null);
          if (Answer(v, who == 2 ? 2 : 0) && kind == 0) {
            T.first = false;
            T.days = 0;
          }
        }
      }
      if (!T.joy && Now > T.joyAt && !doze) {
        T.joy = true;
        if (K.Ready("petjoy" + who, 90)) {
          K.Used("petjoy" + who);
          T.petSay = Now + Rnd(3, 5);
          yield return PetJoy(low, full);
          T.petHow = HowPetted();
          t0 = Now;
        }
      }
      if (!T.much && Now > T.longAt) {
        T.much = true;
        T.petSay = Now + 4;
        Answer(K.Words.Pick(K, this, "pet.enough", null), who == 2 ? 2 : 0);
        if (who == 2 || Chance(0.35)) doze = true;
        else T.petHow = "melt";
      }
      yield return null;
    }
    // clawd_pet_records.cs
    tap = 0;
    P.bx = P.a0 = P.a1 = P.f0 = P.f1 = P.q = P.splay = P.lean = 0;
    P.loaf = loaf0;
    P.sit = sit0;
    P.turn = turn0;
    P.eyes = doze ? "sleepy" : "happy";
    float len = (float)(Now - T.petFrom);
    yield return 0.5f;
    P.eyes = null;
    if (PageOpen && len > 1.5f && !doze && !full && !Full && OnSurf) {
      yield return CrossOut();
      yield break;
    }
    if (len > 3.5f && (doze || Chance(0.5))) {
      K.Used("petstop");
      double t1 = Now;
      while (bub != null && Now - t1 < 1.4) {
        LookCursor(!low);
        yield return null;
      }
      Answer(K.Words.Pick(K, this, "pet.stop", null), who == 2 ? 2 : 0);
      t1 = Now;
      while (Now - t1 < 1.5) {
        LookCursor(!low);
        P.lean = 3 * Ease((float)(Now - t1));
        yield return null;
      }
      P.lean = 0;
    } else {
      double t1 = Now;
      while (Now - t1 < 0.6) {
        LookCursor(!low);
        yield return null;
      }
    }
  }
  int DealPet() {
    List<int> d = touch.petDeck;
    if (d.Count == 0) {
      d.AddRange(new int[] { 0, 0, 1, 2 });
      for (int i = 3; i > 0; i--) {
        int j = rnd.Next(i + 1), x = d[i];
        d[i] = d[j];
        d[j] = x;
      }
    }
    int r = d[0];
    d.RemoveAt(0);
    return r;
  }
  // so much stroking: it has to go somewhere
  IEnumerator PetJoy(bool low, bool full) {
    tap = 0;
    P.splay = 0;
    P.bx = 0;
    K.Hearts(this, 4);
    if (!full) K.Confetti(Head.x, Head.y, 12);
    P.eyes = who == 1 ? "star" : "love";
    Answer(K.Words.Pick(K, this, "pet.happy", null), 1);
    if (low) {
      for (int i = 0; i < 4; i++) {
        P.q = -0.13f;
        if (!full) P.a0 = P.a1 = 0.2f;
        yield return 0.12f;
        P.q = 0.14f;
        if (!full) P.a0 = P.a1 = 2;
        yield return 0.16f;
      }
      P.q = 0;
    } else
      for (int i = 0; i < 3; i++) {
        P.hip = 1.7f;
        P.q = -0.12f;
        if (!full) P.a0 = P.a1 = -0.5f;
        yield return 0.1f;
        P.hip = 3;
        P.q = 0;
        if (!full) P.a0 = P.a1 = 2.3f;
        if (i < 2) dir = -dir;
        P.turn = 30;
        Hop(who == 1 ? 24 + i * 7 : 10);
        while (surf == "air") yield return null;
      }
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.3f;
  }
}
