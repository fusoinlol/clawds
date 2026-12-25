// Clawd the desktop pet: the small movements that go with a line (named after the colon in the word lists), talking to himself,
// and the little chats between the two. All of it on the spot: standing he uses his legs, sitting he does it with his body, and
// with something in his hands he leaves the arms alone.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  public static readonly string[] GESTS =
      ("hop bounce wiggle wink nod no shrug wave salute bow flex poke whisper shout puff shy think count hide belly flop stretch peek freeze back tip dizzy jelly love star sleepy gasp laugh tap look tilt tongue proud shiver armsup sigh knock hat point chew write doubt roll yawn boing duck flail " +
      "five guess secret dare dash").Split(' ');
  void Arms(float back, float front) {
    if (Full) return;
    P.a0 = back;
    P.a1 = front;
  }
  // quicker than his body could swing
  void Tremble(float px) {
    bx.x = (int)Math.Floor(Now * 19) % 2 == 0 ? px : -px;
    bx.v = 0;
  }
  // whom his movements are for: the other one while the two of them talk, else the owner, and that is the arrow
  Buddy With {
    get { return Cutting ? cut.what == "chat" ? K.Other(this) : null : Is("talk") ? K.Other(this) : null; }
  }
  PointF Aim {
    get {
      Buddy o = With;
      return o == null ? K.cur : new PointF(o.Centre.x, o.Centre.y);
    }
  }
  void Swing(float back, float front) {
    if (Full) return;
    P.f0 = back;
    P.f1 = front;
  }
  public IEnumerator Gest(string g) {
    bool low = Low3, full = Full;
    float turn0 = P.turn;
    int d0 = dir;
    if (full && (g == "salute" || g == "think" || g == "hide" || g == "belly" || g == "write" || g == "five"
        || g == "guess" || g == "knock" || g == "point" || g == "count" || g == "hat"))
      g = g == "hide" ? "shy" : g == "five" || g == "guess" ? "bounce" : "nod";
    if (low && g == "dash" || g == "dash" && (surf != "ground" || SurfMax() - SurfMin() < 420 * s)) g = "bounce";
    if (g == "flop" && P.dangle > 0.5f) g = "tip";
    switch (g) {
      case "hop":
        if (low) goto case "bounce";
        yield return Hops(1, 14);
        break;
      // (his body swings by itself about 3.7 times a second: a push in that rhythm shows, a faster one does not)
      case "bounce":
        for (int i = 0; i < 3; i++) {
          q.v -= 7.5f - 1.8f * i;
          if (!low) {
            P.hip = 2.2f;
            yield return 0.08f;
            P.hip = 3;
          } else yield return 0.08f;
          yield return 0.2f;
        }
        break;
      case "wiggle":
        yield return For(1.05, delegate(float k) {
          P.bx = 1.25f * Sin2(k * 17) * (1 - 0.4f * k);
          P.lean = -8 * Sin2(k * 17 + 0.5f) * (1 - 0.4f * k);
        });
        break;
      case "wink":
        P.eyes = "wink";
        P.lean = 4;
        q.v += 1.5f;
        yield return 0.75f;
        break;
      case "nod":
        for (int i = 0; i < 2; i++) {
          P.lean = 9;
          P.q = -0.09f;
          P.ly = 0.7f;
          yield return 0.16f;
          P.lean = -1;
          P.q = 0.02f;
          P.ly = -0.1f;
          yield return 0.17f;
        }
        break;
      case "no":
        yield return For(0.85, delegate(float k) {
          P.turn = 27 * Sin2(k * 21) * (1 - 0.4f * k);
          P.lid = 0.3f;
        });
        break;
      case "shrug":
        Arms(0.95f, 0.95f);
        Swing(1.2f, 1.2f);
        P.q = 0.09f;
        P.lean = -3;
        P.lid = 0.35f;
        yield return 0.65f;
        Arms(0, 0);
        Swing(0, 0);
        q.v -= 2.5f;
        break;
      case "wave":
        if (full) goto case "nod";
        yield return Wave(0.95);
        break;
      case "salute":
        P.turn = 10;
        P.a1 = 2.0f;
        P.f1 = 1.3f;
        P.hip = 3.35f;
        P.q = 0.05f;
        q.v += 2;
        yield return 0.75f;
        P.a1 = P.f1 = 0;
        q.v -= 2;
        break;
      case "bow":
        P.lean = 17;
        P.q = -0.07f;
        Arms(-0.7f, 0.6f);
        Swing(-1.5f, 1.8f);
        P.lid = 1;
        yield return 0.75f;
        P.lean = -2;
        P.lid = 0;
        Arms(0, 0);
        Swing(0, 0);
        yield return 0.2f;
        break;
      case "flex":
        Arms(1.45f, 1.45f);
        P.eyes = "strain";
        yield return For(1.0, delegate(float k) {
          P.q = 0.07f + 0.04f * Sin2(k * 22);
          Arms(1.45f + 0.28f * Sin2(k * 22), 1.45f + 0.28f * Sin2(k * 22));
        });
        break;
      case "poke":
        if (full) goto case "bounce";
        dir = Aim.X > X ? 1 : -1;
        P.turn = 32;
        P.a1 = 1.4f;
        for (int i = 0; i < 2; i++) {
          P.f1 = 3;
          P.lean = 5;
          yield return 0.12f;
          P.f1 = -0.5f;
          P.lean = 0;
          yield return 0.13f;
        }
        P.f1 = P.a1 = 0;
        break;
      case "whisper":
        dir = Aim.X > X ? 1 : -1;
        P.turn = 30;
        P.eyes = "sly";
        yield return For(1.5, delegate(float k) {
          P.lean = 9 * Ease(k * 5);
          if (!full) HandTo(6.6f, -3.0f);
        });
        if (!full) P.on1 = P.front = false;
        break;
      case "shout":
        Arms(1.4f, 1.4f);
        Swing(1.2f, 1.2f);
        P.q = 0.13f;
        P.hip = 3.4f;
        P.mouth = "open";
        P.eyes = "closed";
        yield return For(0.8, delegate(float k) { Tremble(0.35f); });
        break;
      case "puff":
        P.puff = true;
        P.eyes = "grumpy";
        q.v += 3;
        P.q = 0.06f;
        yield return 1.0f;
        P.puff = false;
        break;
      case "shy":
        dir = Aim.X > X ? -1 : 1;
        P.turn = 44;
        P.blush = true;
        P.ly = 0.7f;
        P.lx = dir;
        P.eyes = "closed";
        yield return 0.6f;
        P.eyes = null;
        P.ly = 0;
        P.lx = -dir * 0.9f;
        yield return 0.6f;
        break;
      case "think":
        P.ly = -0.9f;
        P.lx = dir * 0.6f;
        P.lean = -4;
        yield return For(1.2, delegate(float k) { HandTo(6.3f, -2.4f); });
        P.on1 = P.front = false;
        break;
      case "count":
        P.turn = 22;
        P.ly = 0.35f;
        for (int i = 0; i < 3; i++) {
          P.a1 = 1.3f;
          P.f1 = 2.2f;
          q.v += 1;
          yield return 0.15f;
          P.a1 = 0.7f;
          P.f1 = 1.5f;
          yield return 0.16f;
        }
        P.a1 = P.f1 = 0;
        break;
      case "hide":
        P.eyes = "closed";
        yield return For(1.0, delegate(float k) {
          HandsTo(4.6f, -5.2f, 5.5f);
          P.lean = 6 * Ease(k * 4);
          P.q = -0.05f;
        });
        P.on0 = P.on1 = P.front = false;
        P.a0 = P.a1 = 0.5f;
        P.eyes = "big";
        P.lean = 0;
        yield return 0.4f;
        break;
      case "belly":
        P.turn = 14;
        P.ly = 1;
        yield return For(1.2, delegate(float k) {
          HandsTo(5.2f, -1.6f, 5f);
          P.q = -0.05f + 0.045f * Sin2(k * 34) * (1 - k);
        });
        P.on0 = P.on1 = P.front = false;
        break;
      case "flop":
        {
          float l0 = P.loaf, s0 = P.sit;
          q.v -= 7;
          P.loaf = 1;
          P.sit = 0;
          P.splay = 0.9f;
          P.eyes = "closed";
          Arms(0.5f, 0.5f);
          yield return 1.25f;
          P.eyes = null;
          P.splay = 0;
          P.loaf = l0;
          P.sit = s0;
          Arms(0, 0);
          q.v += 3;
          yield return 0.3f;
          break;
        }
      case "stretch":
        P.hip = 2.2f;
        P.q = -0.08f;
        yield return 0.15f;
        P.hip = 3.6f;
        P.q = 0.18f;
        Arms(2.3f, 2.3f);
        P.eyes = "closed";
        P.mouth = "o";
        yield return 0.8f;
        P.mouth = null;
        q.v -= 3;
        break;
      case "peek":
        P.eyes = "closed";
        P.q = -0.04f;
        yield return 0.55f;
        P.eyes = "wink";
        P.lean = 3;
        yield return 0.6f;
        break;
      case "freeze":
        Arms(1.3f, 0.4f);
        Swing(1.5f, -1);
        P.eyes = "big";
        P.lean = 3;
        yield return 1.7f;
        break;
      case "back":
        P.turn = 150;
        yield return 1.15f;
        P.turn = 58;
        P.lx = dir;
        yield return 0.5f;
        break;
      case "tip":
        Arms(1.5f, 1.5f);
        P.eyes = "big";
        yield return For(1.1, delegate(float k) {
          P.lean = 15 * Sin2(k * 11) * (1 - 0.75f * k);
          P.bx = 0.6f * Sin2(k * 11 + 0.5f) * (1 - k);
        });
        q.v -= 3;
        break;
      case "dizzy":
        P.eyes = "swirl";
        P.dizzy = true;
        yield return For(1.5, delegate(float k) {
          P.lean = 9 * Sin2(k * 8.5);
          P.bx = 0.9f * Sin2(k * 8.5 + 0.5);
        });
        P.dizzy = false;
        break;
      case "jelly":
        q.v -= 7;
        yield return For(1.25, delegate(float k) {
          P.q = -0.17f * Sin2(k * 25) * (1 - k);
          P.bx = 0.7f * Sin2(k * 25 + 1.6f) * (1 - k);
        });
        break;
      case "love":
        P.eyes = "love";
        P.blush = true;
        K.Hearts(this, 2);
        P.q = 0.04f;
        yield return For(1.0, delegate(float k) { P.lean = 4 * Sin2(k * 9); });
        break;
      case "star":
        P.eyes = "star";
        P.q = 0.08f;
        q.v += 2;
        Arms(1.1f, 1.1f);
        yield return 0.95f;
        break;
      case "sleepy":
        P.eyes = "sleepy";
        P.lid = 0.5f;
        yield return For(1.2, delegate(float k) {
          P.lean = 8 * Ease(k * 1.3f);
          P.q = -0.05f * k;
        });
        q.v += 2.5f;
        break;
      case "gasp":
        P.eyes = "big";
        P.mouth = "o";
        P.q = 0.1f;
        P.hip = 3.4f;
        P.lean = -5;
        Arms(1.4f, 1.4f);
        yield return 0.75f;
        P.mouth = null;
        break;
      case "laugh":
        P.eyes = "closed";
        P.lean = -4;
        yield return For(1.1, delegate(float k) {
          P.q = 0.085f * Sin2(k * 24) * (1 - 0.3f * k);
          if (K.tNow > (bub == null ? 0 : bub.t0 + 0.7)) P.mouth = "grin";
        });
        P.mouth = null;
        break;
      case "tap":
        P.lid = 0.3f;
        Arms(0.35f, 0.35f);
        yield return For(1.2, delegate(float k) {
          P.lean = -2;
          tap = low ? 0 : Math.Max(0, Sin2(k * 26)) * 1.9f;
          if (low) P.q = 0.055f * Sin2(k * 24);
        });
        tap = 0;
        break;
      case "look":
        {
          double t0 = Now;
          while (Now - t0 < 1.0) {
            if (With != null) LookAt(Aim.X, Aim.Y, false);
            else LookCursor(!low);
            P.lean = 4 * Ease((float)(Now - t0) * 3);
            yield return null;
          }
          break;
        }
      case "tilt":
        P.lean = -10;
        P.eyes = who == 1 ? "big" : null;
        {
          double t0 = Now;
          while (Now - t0 < 0.95) {
            LookAt(Aim.X, Aim.Y, false);
            yield return null;
          }
        }
        break;
      case "tongue":
        P.mouth = "tongue";
        P.eyes = "wink";
        P.lean = 5;
        yield return 0.85f;
        P.mouth = null;
        break;
      case "proud":
        Arms(0.45f, 0.45f);
        Swing(-1.2f, -1.2f);
        P.q = 0.1f;
        P.lean = -5;
        P.eyes = "closed";
        yield return 1.0f;
        break;
      case "shiver":
        P.q = -0.06f;
        P.lid = 0.25f;
        Arms(0.35f, 0.35f);
        Swing(1.4f, 1.4f);
        yield return For(1.0, delegate(float k) { Tremble(0.5f); });
        break;
      case "armsup":
        Arms(2.2f, 2.2f);
        P.eyes = who == 1 ? "happy" : "star";
        if (!low) {
          P.hip = 2.2f;
          yield return 0.08f;
          P.hip = 3;
          Hop(12);
          while (surf == "air") yield return null;
        } else q.v += 3;
        yield return 0.6f;
        break;
      case "sigh":
        P.q = 0.09f;
        P.eyes = "closed";
        yield return 0.4f;
        P.q = -0.09f;
        P.lean = 4;
        P.mouth = "o";
        yield return 0.6f;
        P.mouth = null;
        break;
      case "knock":
        for (int i = 0; i < 3; i++) {
          P.a1 = 2.2f;
          P.f1 = 0.4f;
          yield return 0.1f;
          P.a1 = 1.75f;
          q.v -= 1.6f;
          yield return 0.11f;
        }
        P.a1 = P.f1 = 0;
        break;
      case "hat":
        Arms(2.1f, 2.1f);
        P.ly = -0.8f;
        yield return For(0.8, delegate(float k) { P.lean = 3 * Sin2(k * 16) * (1 - k); });
        break;
      case "point":
        P.turn = 38;
        P.a1 = 1.1f;
        P.f1 = 3;
        P.lx = dir;
        yield return 0.9f;
        break;
      case "chew":
        P.mouth = "chew";
        P.ly = -0.3f;
        yield return 1.1f;
        P.mouth = null;
        break;
      case "write":
        P.turn = 26;
        P.h1 = "note";
        P.a1 = 0.6f;
        P.f1 = 2.3f;
        P.ly = 0.7f;
        P.lx = dir * 0.6f;
        yield return For(1.4, delegate(float k) {
          P.a0 = 0.5f;
          P.f0 = 2.4f + 0.7f * Sin2(k * 44);
        });
        P.h1 = null;
        P.a0 = P.a1 = P.f0 = P.f1 = 0;
        break;
      case "doubt":
        P.eyes = "sly";
        P.lean = -5;
        P.lx = 0.7f * dir;
        yield return 1.0f;
        break;
      case "roll":
        P.lid = 0.2f;
        P.eyes = "tall";
        yield return For(0.95, delegate(float k) {
          P.ly = -Sin2(k * 3.1416);
          P.lx = -dir * (float)Math.Cos(k * 3.1416);
          P.lean = -3;
        });
        break;
      case "yawn":
        P.eyes = "closed";
        P.mouth = "yawn";
        P.q = 0.08f;
        P.lean = -5;
        yield return 0.95f;
        P.mouth = null;
        P.q = 0;
        P.eyes = "sleepy";
        yield return 0.4f;
        break;
      case "boing":
        P.q = -0.24f;
        P.hip = 1.5f;
        yield return 0.12f;
        P.q = 0.24f;
        P.hip = 3.5f;
        yield return 0.16f;
        P.q = 0;
        P.hip = 3;
        yield return For(0.5, delegate(float k) { P.q = 0.08f * Sin2(k * 24) * (1 - k); });
        break;
      case "duck":
        if (!low) P.hip = 1.1f;
        P.q = -0.2f;
        P.ly = -1;
        Arms(0.4f, 0.4f);
        yield return 0.75f;
        P.hip = 3;
        P.q = 0;
        q.v += 2;
        break;
      case "flail":
        if (full) goto case "wiggle";
        {
          double t0 = Now;
          while (Now - t0 < 0.8) {
            flail = 1;
            P.a0 = 1.2f + 0.5f * Sin2(Now * 23);
            P.a1 = 1.2f - 0.5f * Sin2(Now * 23);
            P.lean = 4 * Sin2(Now * 15);
            yield return null;
          }
          flail = 0;
        }
        break;
      case "five":
        yield return Ask("five", 2.8, "five.no");
        break;
      case "guess":
        yield return Ask("guess", 3.4, null);
        break;
      case "secret":
        yield return Ask("secret", 3.4, null);
        break;
      case "dare":
        yield return Ask("dare", 3.6, "dare.no");
        break;
      case "dash":
        {
          float x0 = X;
          int d = K.cur.X > X ? -1 : 1;
          if (Room(X + d * 200 * s) == X || Math.Abs(Room(X + d * 200 * s) - X) < 120 * s) d = -d;
          yield return 0.35f;
          yield return Go(Room(X + d * 210 * s), "run");
          if (surf != "ground") yield break;
          dir = -d;
          P.turn = 40;
          P.eyes = "big";
          P.hip = 2.2f;
          yield return 1.1f;
          P.hip = 3;
          P.eyes = null;
          yield return Go(x0, "trot");
          break;
        }
      default:
        yield return 0.8f;
        break;
    }
    P.eyes = P.mouth = null;
    P.q = P.lean = P.bx = P.lid = P.lx = P.ly = 0;
    P.hip = 3;
    P.puff = false;
    if (!full) {
      P.a0 = P.a1 = P.f0 = P.f1 = 0;
      P.on0 = P.on1 = P.front = false;
    }
    if (P.turn != turn0) P.turn = turn0;
    if (g == "shy" || g == "poke" || g == "whisper") dir = d0;
  }

  // ---------- talking to himself, or to nobody in particular ----------
  static readonly string[][] SOFT = { new string[] { "look", "tilt", "nod", "wiggle", "proud", "point", "think",
      "star", "bounce", "stretch", "count" }, new string[] { "sigh", "roll", "doubt", "nod", "belly", "chew",
      "shrug", "sleepy", "tilt", "yawn", "tap" } };
  // One thing he says while nothing much is going on; he keeps his seat. False = not now, or nothing true and new to say.
  public bool Mutter() { return Mutter(null); }
  public bool Mutter(Predicate<VLine> also) {
    if (!Free || Moving || bub != null || K.duo != null || !K.C.talk || K.leaving || K.Hidden || K.Quiet(this))
      return false;
    VLine v = K.Words.Pick(K, this, "idle", also);
    if (v == null) return false;
    Over("mutter", Muttering(v));
    return true;
  }
  public IEnumerator Muttering(VLine v) {
    string g = v.ges;
    if (g == null) {
      string[] l = SOFT[who - 1];
      for (int i = 0; i < 6 && (g == null || touch.moves.Contains(g)); i++) g = l[rnd.Next(l.Length)];
    }
    touch.moves.Add(g);
    if (touch.moves.Count > 8) touch.moves.RemoveAt(0);
    if (!Low3) P.turn = Rnd(8, 30);
    P.ly = Rnd(-0.7, 0.2);
    P.lx = Rnd(-0.8, 0.8);
    yield return Rnd(0.35, 0.8);
    P.lx = P.ly = 0;
    if (!K.True(this, v.chk) || !SayLine(v, g == "whisper" ? 2 : 0, null, null)) yield break;
    yield return 0.15f;
    yield return Gest(g);
    double t0 = Now;
    while (bub != null && Now - t0 < 3) yield return null;
    yield return 0.3f;
  }
}

partial class PetBrain {
  // ---------- a little chat between the two, when they are side by side ----------
  readonly Co chatCo = new Co();
  public Chat chat;
  public double chatDone = -9999;
  public bool Chatting { get { return chat != null; } }
  // Starts one when both are free and beside each other (clawd_pet_beside.cs). False = not now.
  public bool ChatMaybe() { return ChatMaybe(null); }
  public bool ChatMaybe(Predicate<Chat> also) {
    if (chat != null || duo != null || leaving || Hidden || !C.talk || visitPending || Sees(A) != B || !A.Free
        || !B.Free || A.Moving || B.Moving || A.bub != null || B.bub != null || Quiet(A) || Quiet(B)
        || !SideBySide(A, B))
      return false;
    Chat c = Words.PickChat(this, also);
    if (c == null) return false;
    StartChat(c);
    return true;
  }
  public void StartChat(Chat c) {
    chat = c;
    if (!c.film) Words.Said(1, "chat", c.hash, tNow, null);
    Log("chat " + c.name);
    A.Over("chat", A.InChat(B));
    B.Over("chat", B.InChat(A));
    chatCo.Start(Chatter(c));
  }
  bool InIt(Buddy b) { return b.Cutting && b.cut.what == "chat" || b.aside && b.Is("thrown"); }
  // somebody was clicked, picked up or called away: then it is simply over
  void ChatStep(double t) {
    if (chat == null) return;
    if (InIt(A) && InIt(B) && Sees(A) == B && asks == 0 && chatCo.Step(t)) return;
    chatCo.Stop();
    Log("chat over " + chat.name);
    chat = null;
    chatDone = t;
  }
  IEnumerator Chatter(Chat c) {
    yield return 0.5f;
    for (int i = 0; i < c.l.Count; i++) {
      VLine v = c.l[i];
      Buddy b = A.who == v.who ? A : B, o = Other(b);
      string text = Fill(b, v.text, null, null);
      o.Hush();
      cb = b;
      if (!b.Say(text, v.ges == "whisper" ? 2 : v.ges == "shout" ? 1 : 0)) {
        cb = A;
        yield break;
      }
      if (!c.film) Words.Said(b.who, "chat.line", v.hash, tNow, null);
      b.part = v.ges != null ? v.ges : text.EndsWith("?") ? "tilt" : "nod";
      o.hears = tNow;
      cb = A;
      yield return 0.75f + text.Length * 0.05f + Rnd(0.15, 0.7);
    }
    yield return 0.9f;
  }
}

partial class PetBrain {
  bool DebugWords(string[] a) {
    if (a[0] == "over") {
      SetWhen("goover", -9999);
      return GoOver();
    }
    // "record pad 2", joke, talk, cross
    if (a[0] == "record") {
      Buddy b = a.Length > 2 && A.who != int.Parse(a[2]) ? B : A;
      cb = b;
      flown = b;
      b.Do("thrown", 2, b.RecordNow(a[1]));
      cb = A;
      return true;
    }
    if (a[0] == "chat") {
      foreach (Chat c in Voice.Chats)
        if (c.name == a[1]) {
          StartChat(c);
          return true;
        }
      return false;
    }
    if (a[0] == "mutter") {
      Buddy b = A.who == int.Parse(a[1]) ? A : B;
      cb = b;
      foreach (VLine v in Voice.For("idle"))
        if (v.who == b.who && v.text.Contains(a[2])) {
          b.Over("mutter", b.Muttering(v));
          break;
        }
      cb = A;
      return true;
    }
    return false;
  }
}

partial class Buddy {
  // the movement for the line he is saying; when the other one said something
  public string part;
  public double hears = -99;
  // turned to each other until the chat is over; whoever speaks moves, the other one listens
  public IEnumerator InChat(Buddy o) {
    part = null;
    int d = o.X > X ? 1 : -1;
    bool low = Low3;
    dir = d;
    P.turn = low ? 30 : 38;
    yield return 0.2f;
    while (K.chat != null) {
      P.lx = d * 0.8f;
      P.ly = Cl((o.Centre.y - Centre.y) / (200 * s), -1, 1);
      if (part != null) {
        string g = part;
        part = null;
        yield return Gest(g);
        dir = d;
        P.turn = low ? 30 : 38;
        continue;
      }
      float e = (float)(Now - hears);
      P.lean = e < 1.6f ? 3 * Sin2(Math.Min(1, e) * 3.1416) : 0;
      yield return null;
    }
    P.lean = 0;
    P.lx = P.ly = 0;
    yield return 0.35f;
  }
}
