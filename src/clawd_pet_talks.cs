// Clawd the desktop pet: the two of them sit together and talk. One of them walks over to where the
// other one sits, settles down next to him, they talk, and then he goes back to his own place.
//   short:  a catch-up, 4 to 8 lines, about a minute          (@@short:name in the word lists)
//   long:   a real talk about one thing, 4 to 10 minutes, with pauses, looks and silences      (@@talk:name)
// Both stay in their seats all the time. While the owner clicks or strokes one of them the talk waits, and then it goes on. When one
// of them is picked up, falls or has to call the owner, it is over. A talk counts as a quiet thing: the big things wait until it is done.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;

class Talk {
  public Chat c;
  public Buddy host, guest;
  public double t0, lost, stuck;
  public float x;
  public string surf;
  public int lines;
  public bool stays, little, seated, silent, over, back;
}

partial class PetBrain {
  public Talk talk;
  readonly Co talkCo = new Co();
  double talkTry;
  // he belongs to the talk and is not there yet
  public bool TalkNeeds(Buddy b) {
    return talk != null && !talk.over && (b == talk.host || b == talk.guest) && !b.Is("talk");
  }
  bool InSeat(Buddy b) {
    return b.Is("spot") && b.Free && b.Low3 && b.surf == "ground" && !b.Moving && b.grown && b.At(b.seat)
        && !HandOn(b) && b.bub == null;
  }

  void TalkMaybe(double t) {
    if (A.Is("house") || B.Is("house")) return;
    if (t < talkTry) return;
    talkTry = t + Rnd(4, 9);
    if (!C.talk || duo != null || chat != null || visitPending || leaving || BigOn || A.next != null
        || B.next != null || pairNext != null || asks > 0 || RingingTimer || holdingCursor || panelOpen
        || Sees(A) != B || !InSeat(A) || !InSeat(B))
      return;
    // nobody there to see it
    if (When("talknext0") == 0) SetWhen("talknext0", t + Rnd(4, 14) * 60);
    if (When("talknext1") == 0) SetWhen("talknext1", t + Rnd(25, 80) * 60);
    if (W.IdleSec() > 100) return;
    bool stay = Math.Min(visitUntil, stayUntil) - t > 660;
    int big = t > When("talknext1") && stay && !AtWork ? 1 : t > When("talknext0") ? 0 : -1;
    if (big < 0) return;
    Chat c = PickTalk(big == 1);
    if (c == null && big == 1 && t > When("talknext0")) {
      big = 0;
      c = PickTalk(false);
    }
    if (c == null) {
      talkTry = t + 120;
      return;
    }
    StartTalk(c, null);
  }
  // the one that was told longest ago, or never; none of them twice on one day
  static string TalkKey(Chat c) { return (c.big ? "talk:" : "short:") + c.name; }
  Chat PickTalk(bool big) {
    List<Chat> l = new List<Chat>();
    int day = LifeOn ? Life.Day : 1;
    foreach (Chat c in Voice.Talks)
      if (c.big == big && day >= c.day && True(A, c.chk) && tNow - When(TalkKey(c)) > 20 * 3600) l.Add(c);
    if (l.Count == 0) return null;
    l.Sort(delegate(Chat a, Chat b) { return When(TalkKey(a)).CompareTo(When(TalkKey(b))); });
    int same = 1;
    double w0 = When(TalkKey(l[0]));
    while (same < l.Count && When(TalkKey(l[same])) - w0 < 60) same++;
    return l[rnd.Next(Math.Min(l.Count, Math.Max(same, 3)))];
  }
  public bool StartTalk(Chat c, Buddy host) {
    // the curious one does most of the walking
    if (talk != null || !SameFloor(A, B)) return false;
    if (host == null) host = Chance(0.6) ? (A.who == 2 ? A : B) : (A.who == 1 ? A : B);
    Buddy g = Other(host);
    float at = PlaceBeside(host);
    if (float.IsNaN(at)) {
      host = g;
      g = Other(host);
      at = PlaceBeside(host);
      if (float.IsNaN(at)) return false;
    }
    Talk k = new Talk();
    k.c = c;
    k.host = host;
    k.guest = g;
    k.t0 = tNow;
    k.x = at;
    k.surf = host.surf;
    talk = k;
    Log("talk " + (c.big ? "long " : "short ") + c.name + ", at " + host.who);
    Tell("talk", (c.big ? "long " : "short ") + c.name, g.who);
    SetWhen(TalkKey(c), tNow);
    talkCo.Start(TalkScript(k));
    return true;
  }
  void EndTalk(string why) {
    if (talk == null) return;
    Talk k = talk;
    talk = null;
    talkCo.Stop();
    double t = tNow;
    Log("talk over, " + why + ", " + k.lines + " lines, " + (t - k.t0).ToString("0") + " s");
    Tell("talkend", why + " " + k.lines + " " + (t - k.t0).ToString("0"), 0);
    // next to each other already: another word soon
    if (k.c.big) SetWhen("talknext1", t + Rnd(90, 160) * 60);
    SetWhen("talknext0", Math.Max(When("talknext0"), t + (k.little ? Rnd(8, 15) : Rnd(k.c.big ? 35 : 25, 55)) * 60));
    bigDue = Math.Max(bigDue, t + Rnd(90, 160));
    chatAt = Math.Max(k.stays ? 0 : chatAt, t + (k.stays ? Rnd(150, 400) : Rnd(400, 900)));
    foreach (Buddy b in new Buddy[] { A, B }) b.mutterAt = Math.Max(b.mutterAt, t + Rnd(60, 180));
  }
  void TalkStep(double t) {
    if (talk == null) {
      TalkMaybe(t);
      return;
    }
    Talk k = talk;
    if (leaving || duo != null || k.host.mon != k.guest.mon || !A.Out || !B.Out) {
      EndTalk("called away");
      return;
    }
    if (!k.over && (!k.host.Is("talk") || !k.guest.Is("talk"))) {
      if (k.lost == 0) k.lost = t;
      bool gone = (k.host.act != null && k.host.act.prio > 1) || (k.guest.act != null && k.guest.act.prio > 1);
      if (gone || t - k.lost > (k.seated ? 2 : 15)) EndTalk("one of them had something else to do");
      return;
    }
    k.lost = 0;
    if (!k.seated && t - k.t0 > 130) {
      EndTalk("never got there");
      return;
    }
    if (k.host.Cutting || k.guest.Cutting) {
      if (k.stuck == 0) k.stuck = t;
      if (t - k.stuck > 60) EndTalk("they were kept busy");
      return;
    }
    if (k.stuck > 0 && t - k.stuck > 1.2) k.back = true;
    k.stuck = 0;
    if (!talkCo.Step(t)) EndTalk("done");
  }
  IEnumerator TalkScript(Talk k) {
    // for a few words not always with a hello and a goodbye
    Buddy h = k.host, g = k.guest;
    while (!(k.seated && h.Is("talk") && h.Low3 && g.Low3)) yield return null;
    yield return Rnd(0.7, 1.4);
    Buddy a = Chance(0.75) ? g : h, b = Other(a);
    VLine v = null;
    bool brief = k.little && Chance(0.65);
    if (!brief) {
      v = Words.Pick(this, a, a == g ? "talk.hello" : "talk.ask", null);
      if (v != null) yield return TalkLine(k, a, v, v.key);
      v = Words.Pick(this, b, b == h ? "talk.ok" : "talk.here", null);
      if (v != null) yield return TalkLine(k, b, v, v.key);
    }
    yield return Rnd(0.8, 2);
    int n = 0;
    foreach (VLine x in k.c.l) {
      if (x.text == "~" || x.text == "~~") {
        k.silent = true;
        yield return x.text == "~" ? Rnd(7, 13) : Rnd(15, 28);
        k.silent = false;
        yield return 0.5f;
        continue;
      }
      // the owner had a word with one of them: where were we?
      if (k.back) {
        k.back = false;
        Buddy y = Either;
        v = n > 0 && Chance(0.7) ? Words.Pick(this, y, "talk.back", null) : null;
        if (v != null) yield return TalkLine(k, y, v, v.key);
      }
      Buddy w = A.who == x.who ? A : B;
      if (!True(w, x.chk)) continue;
      if (x.text == "") {
        w.part = x.ges;
        yield return Rnd(1.6, 2.8);
        continue;
      }
      // the silences stand in the talk itself, where the joke needs them
      yield return TalkLine(k, w, x, "chat.line");
      n++;
    }
    yield return Rnd(1.2, 3);
    k.stays = Chance(k.little ? 0.7 : 0.5);
    v = k.stays || brief ? null : Words.Pick(this, g, "talk.bye", null);
    if (v != null) yield return TalkLine(k, g, v, v.key);
    if (!k.stays && !brief && Chance(0.7)) {
      v = Words.Pick(this, h, "talk.bye2", null);
      if (v != null) yield return TalkLine(k, h, v, v.key);
    }
    k.over = true;
    yield return 0.6f;
  }
  IEnumerator TalkLine(Talk k, Buddy b, VLine v, string key) {
    // the owner is typing right there: they wait for a moment
    Buddy o = Other(b);
    string text = Fill(b, v.text, null, null);
    for (int i = 0; i < 4; i++) {
      cb = b;
      bool ok = b.Say(text, v.ges == "whisper" ? 2 : v.ges == "shout" ? 1 : 0);
      cb = A;
      if (ok) break;
      if (i == 3) yield break;
      yield return 3f;
    }
    Words.Said(b.who, key, v.hash, tNow, key == "chat.line" ? null : v.text);
    k.lines++;
    b.part = v.ges != null ? v.ges : text.EndsWith("?") ? "tilt" : Chance(0.45) ? "nod" : Chance(0.4) ? "look" : null;
    o.hears = tNow;
    // his words stand until the other one answers
    float wait = Math.Max(2.6f, 1.15f + text.Length * 0.055f + (k.c.big ? Rnd(1.2, 2.8) : Rnd(0.5, 1.9)));
    if (b.bub != null) b.bub.until = tNow + wait - 0.1;
    yield return wait;
  }
}

partial class Buddy {
  // stays where he sits, and sees the other one coming
  public IEnumerator TalkHost(Talk k) {
    if (!Low3) yield return SitDown(false);
    while (K.talk == k && !k.seated && !k.over) {
      Buddy g = k.guest;
      int d = g.X > X ? 1 : -1;
      if (Math.Abs(g.X - X) < 400 * s) {
        dir = d;
        P.turn = 30;
      }
      LookAt(g.Centre.x, g.Centre.y, false);
      yield return 0.1f;
    }
    yield return SitTogether(k, k.guest);
  }
  public IEnumerator TalkGuest(Talk k) {
    yield return Rnd(0.2, 0.9);
    yield return UpFrom();
    float far = Math.Abs(k.x - X), x0 = X;
    if (far > 700 * s && Chance(0.5)) {
      yield return Go(Lerp(x0, k.x, Rnd(0.4, 0.7)), "trot");
      if (surf != k.surf) yield break;
      yield return LookRound();
    }
    for (int i = 0; i < 3 && surf == k.surf && Math.Abs(k.x - X) > 3 * u; i++)
      yield return Go(k.x, Math.Abs(k.x - X) > 500 * s ? "trot" : "walk");
    if (surf != k.surf) yield break;
    dir = k.host.X > X ? 1 : -1;
    P.turn = 34;
    yield return 0.35f;
    P.sit = 1;
    q.v += 1;
    hip.v -= 8;
    yield return For(0.6, delegate(float e) { P.bx = 0.4f * Sin2(e * 19) * (1 - e); });
    P.bx = 0;
    k.seated = true;
    yield return SitTogether(k, k.host);
    if (k.stays) {
      stayAt = null;
      stayUntil = Math.Max(stayUntil, Now + Rnd(420, 1100));
      yield break;
    }
    yield return UpFrom();
    P.turn = 30;
    if (Chance(0.7)) yield return Wave(0.8);
  }
  // stands up, whatever act this is
  IEnumerator UpFrom() {
    if (Low3) {
      P.lean = 6;
      P.q = -0.06f;
      yield return 0.12f;
      P.sit = P.dangle = P.loaf = 0;
      P.lean = 0;
      P.q = 0;
      q.v += 2;
      yield return 0.28f;
    }
  }
  // turned to each other. Who speaks moves with it, the other one listens; when nobody speaks they look out into the room
  IEnumerator SitTogether(Talk k, Buddy o) {
    part = null;
    double look = 0;
    float lx = 0, ly = 0, tn = 30;
    while (K.talk == k && !k.over) {
      int d = o.X > X ? 1 : -1;
      dir = d;
      if (part != null) {
        string g = part;
        part = null;
        P.turn = 30;
        P.lx = d * 0.8f;
        yield return Gest(g);
        dir = d;
        continue;
      }
      if (k.silent) {
        if (Now > look) {
          look = Now + Rnd(1.5, 4);
          lx = Rnd(-1, 1);
          ly = Rnd(-0.7, 0.3);
          tn = Rnd(0, 26);
        }
        P.turn = tn;
        P.lx = lx;
        P.ly = ly;
        P.lean = 1.6f * Sin2(Now * 0.9 + who);
      } else {
        P.turn = 30;
        float e = (float)(Now - hears);
        P.lx = d * 0.8f;
        P.ly = Cl((o.Centre.y - Centre.y) / (200 * s), -1, 1);
        P.lean = e < 1.6f ? 3 * Sin2(Math.Min(1, e) * 3.1416) : 0;
      }
      yield return null;
    }
    P.lean = 0;
    P.lx = P.ly = 0;
    yield return 0.3f;
  }
}
