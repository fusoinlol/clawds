// Clawd the desktop pet: he lets the owner finish reading.
//   * No line pushes away one that cannot have been read yet, whatever the style. It waits its turn, two and a half seconds at most. Only when he is
//     grabbed, thrown or falls, and when the big green one goes off, words come at once.
//   * Coming up he says ONE thing in all, on his way or up here. The hello with the other one waits until the last bubble is gone and a few seconds
//     more, and when he has said his line already it is a high five or a hug without words. Old C# (csc v4, about C#
//   5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Drawing;

partial class PetBrain {
  public bool helloMute;
  public void Hello(bool mute) {
    helloMute = mute;
    Hello();
    if (duo != "hello") helloMute = false;
  }
  bool Bang2 { get { return Box.boom != null; } }
  public bool Urgent(Buddy b) {
    return b.surf == "held" || b.ball || b.Is("held") || b.Is("thrown") || b.Is("falling") || Bang2;
  }
}

partial class Buddy {
  // the line that waits, and in which act he said his one line (coming up)
  string pend;
  int pendStyle;
  Act pendAct, saidIn;
  double pendAt;
  public int cutShort, waited;
  public static double ReadTime(string t) { return t.Length <= 3 ? 0.5 : 0.8 + 0.045 * t.Length; }
  double ReadLeft { get { return bub == null || bub.loose ? 0 : bub.t0 + ReadTime(bub.text) - K.tNow; } }
  public bool ComesUp { get { return Is("arrive") || Is("climbin"); } }
  bool SpokeHere { get { return act != null && saidIn == act; } }
  // no: this is not the time for it. later: it waits until the words before it have been read
  bool Manners(string text, int style, out bool later) {
    later = false;
    if (K.Urgent(this)) {
      if (ReadLeft > 0) cutShort++;
      pend = null;
      return true;
    }
    if (K.helloMute && K.duo == "hello" || ComesUp && SpokeHere) return false;
    double left = ReadLeft;
    if (left <= 0) return true;
    if (left > 2.5) return false;
    pend = text;
    pendStyle = style;
    pendAct = act;
    pendAt = K.tNow;
    later = true;
    waited++;
    return false;
  }
  void Pending() {
    if (pend == null) return;
    if (act != pendAct || K.tNow - pendAt > 2.6 || K.Urgent(this)) {
      pend = null;
      return;
    }
    if (ReadLeft > 0) return;
    string t = pend;
    pend = null;
    Say(t, pendStyle);
  }
  // he falls silent: what stands there may be read to its end, a little shorter than it would have stayed. HushNow: gone, at once
  public void Hush() {
    pend = null;
    if (ReadLeft > 0) bub.until = Math.Min(bub.until, bub.t0 + ReadTime(bub.text));
    else bub = null;
  }
  public void HushNow() {
    pend = null;
    bub = null;
  }
  // up here: he looks round and settles, until both have been quiet for a while
  IEnumerator SettleIn(float quiet) {
    Buddy o = K.Other(this);
    double t0 = Now;
    P.eyes = null;
    LookAhead();
    while (OnSurf && Now - t0 < 16 && (Now - t0 < quiet || bub != null || o.Out && o.bub != null
        || Now - Math.Max(gone0, o.gone0) < quiet)) {
      if (Chance(0.4)) dir = -dir;
      yield return LookRound();
      yield return Rnd(0.2, 0.7);
    }
    P.turn = 20;
  }
  // when his last bubble went
  public double gone0 = -99;
}
