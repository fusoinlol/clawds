// Clawd the desktop pet: thrown around a lot. From the fifth throw within two minutes on there is a dry joke
// now and then: one day the robots will ask, and he keeps very polite records. The words: clawd_pet_words_thrown.cs.
//   - at most one joke for every three throws, and none of them twice until all of them have had their turn (the bag);
//   - when the other one sits on the same screen and has nothing to do, the two of them have a few words about it now and then;
//   - after about ten throws in a row he takes out a tiny notepad and writes something down, looking at the arrow. Is he stroked
//     afterwards, he takes it out again and crosses the page out.
// Every other throw is as it always was. Counted are real throws, not when he is only set down (TouchStep in clawd_pet_touch.cs).
// Three places ask here: Thrown (back on his feet), CaughtAct and HeldAct (in the hand), all in clawd_pet_acts.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;

partial class PetBrain {
  // the last throws of both, how many of them came one right after the other, when the notepad is due
  readonly List<double> flights = new List<double>();
  public int inRow, padAt = 10, sinceJoke = 99;
  public Buddy flown;
  // once for every real throw
  void Flew(Buddy b) {
    int n = flights.Count;
    inRow = n > 0 && tNow - flights[n - 1] < 60 ? inRow + 1 : 1;
    if (inRow == 1) padAt = 9 + rnd.Next(4);
    flights.Add(tNow);
    if (n > 20) flights.RemoveAt(0);
    sinceJoke++;
    flown = b;
  }
  // five throws within two minutes, the last one just now
  public bool ThrownALot {
    get {
      int n = flights.Count;
      return n >= 5 && flights[n - 1] - flights[n - 5] <= 120 && tNow - flights[n - 1] < 30;
    }
  }
  public bool JokeDue { get { return C.talk && !leaving && ThrownALot && sinceJoke >= 3; } }
  // back on his feet: 0 = nothing out of the ordinary, 1 = a dry word, 2 = the two of them talk about it, 3 = the notepad
  public int Record(Buddy b) {
    if (!C.talk || leaving || asks > 0) return 0;
    if (inRow >= padAt && JokeDue) {
      padAt = inRow + 14 + rnd.Next(6);
      sinceJoke = 0;
      return 3;
    }
    // from now on, not only when he says it: the other one may come down in between
    if (!JokeDue || !b.Chance(0.8)) return 0;
    sinceJoke = 0;
    return b.Chance(0.3) && FlungChat(b, false) != null ? 2 : 1;
  }
  // a few words of the two about this throw: the ones that fit who was thrown, the one they had longest ago; none of them twice on a day
  public Chat FlungChat(Buddy b, bool pad) {
    Buddy o = Sees(b);
    if (o == null || !o.Free || o.bub != null || chat != null || duo != null || !SideBySide(b, o)) return null;
    Chat r = null;
    double w0 = 0;
    foreach (Chat c in Voice.Flung) {
      if (c.name.StartsWith("pad") != pad || !True(b, c.chk)) continue;
      double w = When("flung:" + c.name);
      if (w > 0 && tNow - w < 20 * 3600) continue;
      if (r == null || w < w0) {
        r = c;
        w0 = w;
      }
    }
    return r;
  }
  // he is in the middle of his own act (Thrown), only the other one stops what he does for it
  public void StartFlung(Chat c, Buddy b) {
    Buddy o = Other(b);
    chat = c;
    SetWhen("flung:" + c.name, tNow);
    sinceJoke = 0;
    b.aside = true;
    Log("chat " + c.name);
    Tell("flung", c.name, b.who);
    o.Over("chat", o.InChat(b));
    chatCo.Start(Chatter(c));
  }
}

partial class Buddy {
  // he takes part in a chat without leaving his act; when he wrote that page
  public bool aside;
  public double padSince = -1e9;
  public bool PageOpen { get { return K.tNow - padSince < 1500; } }
  static readonly string[][] DRY = { new string[] { "nod", "proud", "wink", "salute", "bow", "tilt" },
      new string[] { "look", "doubt", "nod", "tap", "tilt", "shrug" } };

  // what comes after a throw instead of the usual words (what = Record)
  IEnumerator OnRecord(int what) {
    if (what == 3) {
      yield return Pad();
      yield break;
    }
    Chat c = what == 2 ? K.FlungChat(this, false) : null;
    if (c != null) {
      yield return Aside(c);
      yield break;
    }
    // first a look at the arrow
    VLine v = K.Words.Pick(K, this, "throws.lots", null);
    if (v == null) yield break;
    K.sinceJoke = 0;
    P.eyes = who == 1 ? null : "sly";
    double t0 = Now;
    while (Now - t0 < 0.45) {
      LookCursor(true);
      yield return null;
    }
    K.Tell("record", "joke", who);
    if (!SayLine(v, 0, null, null)) yield break;
    K.sinceJoke = 0;
    P.eyes = null;
    string[] l = DRY[who - 1];
    yield return Gest(v.ges != null ? v.ges : l[rnd.Next(l.Length)]);
    t0 = Now;
    while (bub != null && Now - t0 < 1.6) {
      LookCursor(true);
      yield return null;
    }
  }
  // for the films
  public IEnumerator RecordNow(string what) {
    if (what == "cross") yield return CrossOut();
    else yield return OnRecord(what == "pad" ? 3 : what == "talk" ? 2 : 1);
    yield return 0.6f;
  }
  // the same in his hand (not when the notepad is about to come). False = nothing to say about it, then he says what he always says
  bool InHandJoke() {
    if (!K.JokeDue || K.inRow >= K.padAt - 2 || !SayV("throws.lots")) return false;
    K.sinceJoke = 0;
    K.Tell("record", "hand", who);
    return true;
  }
  IEnumerator Aside(Chat c) {
    Buddy o = K.Other(this);
    K.StartFlung(c, this);
    yield return InChat(o);
    aside = false;
  }

  // a tiny notepad. He looks at the arrow, writes, looks again, writes some more. Not a word until he is done
  void Eye(float x, float y) {
    LookCursor(true);
    HandTo(x, y);
  }
  public IEnumerator Pad() {
    bool one = who == 1;
    K.sinceJoke = 0;
    K.Tell("record", "pad", who);
    padSince = K.tNow;
    P.eyes = one ? "big" : "sly";
    double t0 = Now;
    while (Now - t0 < 0.9) {
      LookCursor(true);
      yield return null;
    }
    P.eyes = null;
    P.turn = Math.Max(P.turn, 16);
    P.amt = 0;
    Things.writing = false;
    yield return Take("pad", 7.7f, -1.0f);
    for (int i = 0; i < 3; i++) {
      t0 = Now;
      float d = i == 0 ? 1.0f : Rnd(0.8, 1.4);
      P.eyes = one ? null : "sly";
      P.lean = i == 0 ? 0 : -2;
      while (Now - t0 < d) {
        Eye(7.7f, -1.0f);
        yield return null;
      }
      P.eyes = null;
      P.lean = 4;
      P.mouth = one ? "tongue" : null;
      int l = i;
      float w = Rnd(1.0, 1.7);
      Things.writing = true;
      yield return For(w, delegate(float k) {
        P.amt = (l + k) / 3f;
        P.lx = 0.5f * dir - 0.25f + 0.5f * k;
        P.ly = 0.7f;
        HandTo(7.7f + 0.18f * Sin2(k * w * 23), -1.0f);
      });
      Things.writing = false;
      P.mouth = null;
      P.lean = 0;
    }
    // and a period, a firm one
    q.v -= 2.5f;
    P.ly = 0.7f;
    yield return Hold(7.7f, -0.9f, 0.45);
    P.ly = 0;
    Chat c = Chance(0.6) ? K.FlungChat(this, true) : null;
    if (c != null) {
      yield return Aside(c);
      yield return Hold(7.7f, -1.0f, 0.3);
    } else {
      P.eyes = one ? "happy" : null;
      SayV("throws.note");
      t0 = Now;
      while (Now - t0 < 2.3) {
        Eye(7.7f, -1.2f);
        yield return null;
      }
    }
    P.eyes = null;
    yield return Stow();
  }
  // he was stroked: that page can go
  IEnumerator CrossOut() {
    bool one = who == 1;
    padSince = -1e9;
    K.Tell("record", "cross", who);
    P.eyes = null;
    P.turn = Math.Max(P.turn, 14);
    P.amt = 1;
    Things.writing = false;
    yield return Take("pad", 7.7f, -1.0f);
    P.lx = 0.5f * dir;
    P.ly = 0.7f;
    yield return Hold(7.7f, -1.0f, 0.9);
    // looks at the page, at the arrow, at the page
    double t0 = Now;
    while (Now - t0 < 1.1) {
      Eye(7.7f, -1.0f);
      yield return null;
    }
    P.lx = 0.5f * dir;
    P.ly = 0.7f;
    P.lean = 3;
    yield return Hold(7.7f, -1.0f, 0.35);
    Things.writing = true;
    for (int i = 0; i < 2; i++) {
      int l = i;
      yield return For(0.34, delegate(float k) {
        P.amt = 1 + (l + k) / 2f;
        HandTo(7.7f + 0.5f * (k - 0.5f), -1.0f + 0.4f * k);
      });
      q.v -= 1.5f;
      yield return Hold(7.7f, -1.0f, 0.14);
    }
    Things.writing = false;
    P.lean = 0;
    P.lx = P.ly = 0;
    P.eyes = one ? "happy" : "closed";
    q.v += 2;
    SayV("throws.cross", who == 2 ? 2 : 0);
    yield return Hold(7.7f, -1.4f, 0.9);
    P.eyes = one ? "happy" : null;
    t0 = Now;
    while (Now - t0 < 1.4) {
      Eye(7.7f, -1.3f);
      yield return null;
    }
    yield return Stow();
    P.eyes = null;
  }
}

static partial class Things {
  // a notepad on a spiral, not much bigger than his face. amt 0 to 1: how much is written on it, 1 to 2: crossed out, one line and then the other
  static readonly string[] NOTES = { "vvvv", "vv.vv", "vvv" }, PAGE =
      { ".G.G.G.", "RrrrrrR", "wwwwwww", "wwwwwww", "wwwwwww", "wwwwwww", "wwwwwww", "wwwwwww", "WWWWWWW" };
  static void PadPic(float amt) {
    Kit.Move(0.8f, 1.6f, 2.6f);
    Kit.Facing(1);
    Kit.Whole();
    Kit.TurnY(-home.Lean3());
    const int H = 9;
    float a = Cl1(amt) * 3, x = Cl1(amt - 1) * 2;
    char[][] r = new char[H][];
    for (int j = 0; j < H; j++) r[j] = PAGE[j].ToCharArray();
    for (int l = 0; l < 3; l++) {
      int n = (int)Math.Round(NOTES[l].Length * Cl1(a - l));
      for (int i = 0; i < n; i++) if (NOTES[l][i] != '.') r[3 + 2 * l][1 + i] = x > 0 ? 'G' : 'v';
    }
    for (int i = 0; i < 5; i++) {
      if (i < Math.Round(5 * Cl1(x))) r[3 + i][1 + i] = 'r';
      if (i < Math.Round(5 * Cl1(x - 1))) r[3 + i][5 - i] = 'r';
    }
    // done: the pencil is out of the way
    string[] s = new string[H];
    for (int j = 0; j < H; j++) s[j] = new string(r[j]);
    Kit.Card(string.Join("/", s), 0.45f, 0.45f);
    if (!writing && amt >= 0.999f) return;
    int at = Math.Min(2, (int)a);
    float px, py;
    if (x <= 0) {
      px = -2.5f + NOTES[at].Length * Cl1(a - at);
      py = 3.5f + 2 * at - H;
    } else {
      float k = x <= 1 ? x : x - 1;
      px = x <= 1 ? -2.5f + 5 * k : 2.5f - 5 * k;
      py = 3 + 5 * k - H;
    }
    float wob = writing && x <= 0 ? 0.35f * S(t * 23) : 0;
    V3 z0 = new V3(px / Kit.K, py / Kit.K + wob, 1.2f), z1 = new V3(z0.x + 2.5f, z0.y - 3.1f, 3.2f);
    Kit.Tube(C("#FFC93C"), z0.x + 0.45f, z0.y - 0.55f, z0.z + 0.4f, z1.x, z1.y, z1.z, 0.65f, 0.65f, null, 8);
    Kit.Dot(Mat.Glow("#2A2A36"), z0.x, z0.y, z0.z, 1, 1, 3, 1);
    Kit.Ball(C("#FF8FB1"), z1.x, z1.y, z1.z, 0.8f);
  }
}
