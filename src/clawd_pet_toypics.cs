// Clawd the desktop pet, the toy box: painting. 58 pictures (clawd_pet_toypics1.cs), each of the two paints his own. The picture stands on a small
// easel behind the paint set and grows step by step; then he holds it up and takes it to the others. It stays for good
// (clawd_pet_made.cs).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

class ToyPic {
  public string name, when, thing;
  public int who, of;
  public bool portrait;
  public string[] steps;
}

static partial class ToyPics {
  static List<ToyPic> l;
  public static List<ToyPic> L {
    get {
      if (l == null) {
        l = new List<ToyPic>();
        foreach (string s in ALL) {
          string[] a = s.Split('|');
          ToyPic p = new ToyPic();
          p.name = a[0];
          p.who = a[1][0] - '0';
          p.of = a[2][0] - '0';
          p.portrait = a[3] == "1";
          p.when = a[4];
          p.steps = new string[a.Length - 5];
          Array.Copy(a, 5, p.steps, 0, p.steps.Length);
          switch (p.name) {
            case "kite":
            case "cake":
            case "plant":
            case "guitar":
              p.thing = p.name;
              break;
            case "ducks":
              p.thing = "duck";
              break;
            case "ghost":
              p.thing = "blanket";
              break;
          }
          l.Add(p);
        }
      }
      return l;
    }
  }
  public static ToyPic Get(int i) { return i >= 0 && i < L.Count ? L[i] : null; }
  // the whole sheet, 22 x 16 of his pixels: lit on top, a shade on the right and below
  static readonly Dictionary<string, string> sheets = new Dictionary<string, string>();
  public static string Sheet(ToyPic p, int step) {
    string key = p.name + step, s;
    if (sheets.TryGetValue(key, out s)) return s;
    if (sheets.Count > 60) sheets.Clear();
    string[] r = p.steps[Math.Max(0, Math.Min(p.steps.Length, step) - 1)].Split('/');
    System.Text.StringBuilder b = new System.Text.StringBuilder(new string('w', 22));
    if (step <= 0) for (int i = 0; i < r.Length; i++) r[i] = new string('w', 21);
    foreach (string x in r) b.Append('/').Append(x).Append('W');
    b.Append('/').Append(new string('G', 22));
    return sheets[key] = b.ToString();
  }
  // on the easel behind the paint set
  public static void Easel(int pic, int step, Mat wood, Mat dark) {
    ToyPic p = Get(pic);
    if (p == null || step <= 0) return;
    for (int i = -1; i < 2; i += 2) Kit.Tube(wood, i * 9.5f, 0, -5.4f, i * 3.0f, -26.4f, -6.4f, 0.75f, 0.6f, null, 8);
    Kit.Box(dark, -11.5f, -8.2f, -5.6f, 11.5f, -7.2f, -3.6f);
    Kit.Stamp(Sheet(p, step), 0, -16.2f, -4.6f);
  }
}

partial class ToyBox {
  double PicAt(ToyPic p) {
    double t;
    return done.TryGetValue("pic:" + p.name, out t) ? t : -1;
  }
  public void Shown(ToyPic p) {
    done["pic:" + p.name] = now;
    dirty = true;
    K.Log("toy picture " + p.name);
  }
  // the other one may be painted again: four others have been shown since the last time
  public bool PortraitDue {
    get {
      double last = -1;
      foreach (ToyPic p in ToyPics.L) if (p.portrait) last = Math.Max(last, PicAt(p));
      if (last < 0) return true;
      int n = 0;
      foreach (ToyPic p in ToyPics.L) if (PicAt(p) > last) n++;
      return n >= 4;
    }
  }
  // which one he paints now. o = the other one, beside him (null: not there)
  public int NextPic(Buddy b, Buddy o) {
    bool face = o != null && PortraitDue;
    List<ToyPic> all = ToyPics.L, pool = new List<ToyPic>();
    foreach (ToyPic p in all)
      if (p.who == b.who && (p.when == "" || K.True(b, p.when == "rain" && K.True(b, "storm") ? "storm" : p.when)))
        pool.Add(p);
    int best = -1;
    double sum = 0;
    for (int pass = 0; pass < 2 && best < 0; pass++)
      foreach (ToyPic p in pool) {
        if (p.portrait && !face || pass == 0 && gal.HasPic(p.name)) continue;
        double at = PicAt(p);
        if (at >= 0) {
          int same = 0, since = 0;
          foreach (ToyPic x in pool)
            if (x.portrait == p.portrait) {
              same++;
              if (PicAt(x) > at) since++;
            }
          if (since < (pass == 0 ? 0.7 : 0.3) * (same - 1)) continue;
        }
        double w = p.portrait ? 1.6 : p.when != "" ? 3 : p.thing != null && Find(p.thing) != null ? 3 : 1;
        sum += w;
        if (R.NextDouble() * sum < w) best = all.IndexOf(p);
      }
    return best;
  }
}

partial class Buddy {
  public IEnumerator PaintPic(ToyItem it) {
    if (Has(it)) yield return SetDown(it, 1);
    if (!it.Free || !Near(it, 8)) yield break;
    if (Bx.PortraitDue && Next2 == null && Chance(0.5)) {
      yield return CallHim();
      if (!it.Free || !Near(it, 8)) yield break;
    }
    dir = it.b.x > X ? 1 : -1;
    int c = Bx.NextPic(this, Next2);
    ToyPic p = ToyPics.Get(c);
    if (p == null) yield break;
    it.q.c = c;
    it.q.d = 0;
    it.leanTill = Now + 4;
    SayV("toy.paint.go");
    yield return 1.6f;
    int n = p.steps.Length;
    for (int i = 0; i < n && it.Free; i++) {
      Buddy o = Next2;
      it.leanTill = Now + 5;
      P.turn = 24;
      P.a1 = 1.6f;
      P.f1 = 3;
      P.eyes = who == 1 ? "wink" : null;
      if (p.portrait && o != null) P.lx = o.X > X ? 1 : -1;
      else if (p.name == "cursor" || p.of == who) LookCursor(false);
      else {
        P.lx = -dir * 0.4f;
        P.ly = -0.9f;
      }
      yield return i == 0 ? 0.8f : 0.55f;
      if (!it.Free) break;
      it.q.n = 1 + rnd.Next(4);
      P.eyes = null;
      P.lx = dir * 0.6f;
      P.ly = -0.2f;
      P.turn = 44;
      double t0 = Now;
      bool put = false;
      float len = who == 1 ? 1.2f : 1.6f, wide = who == 1 ? 1 : 0.45f;
      while (Now - t0 < len) {
        P.a1 = 1.1f + wide * 0.6f * Sin2(Now * 11);
        P.f1 = 2.6f + wide * 0.8f * Sin2(Now * 7);
        P.lean = wide * 3 * Sin2(Now * 5.5);
        if (!put && Now - t0 > len * 0.6f) {
          put = true;
          it.q.d = i + 1;
        }
        if (it.q.a < 1 && Chance(0.02)) it.q.a = Math.Min(0.8f, it.q.a + 0.05f);
        yield return null;
      }
    }
    DryArms();
    P.lean = 0;
    P.lx = P.ly = 0;
    if (!it.Free || it.q.d < n) yield break;
    it.leanTill = Now + 12;
    P.turn = 40;
    P.lid = 0.35f;
    yield return who == 1 ? 0.5f : 1.1f;
    P.lid = 0;
    if (!it.Free || it.q.d < n || !Near(it, 14)) yield break;
    Bx.Shown(p);
    Work w = Bx.gal.OffEasel(this, p, it, null, 0);
    Bx.gal.Take(w, this, "up");
    P.turn = 6;
    P.a0 = P.a1 = 2.4f;
    P.eyes = who == 1 ? "star" : "happy";
    q.v += 3;
    yield return 0.4f;
    SayV("toy.pic." + p.name);
    yield return 3.8f;
    Buddy h = Next2;
    if (p.portrait && h != null && h.Free) {
      K.MyTurn(h);
      h.Over("pic", h.Speak("toy.pic.answer", 1.8));
      K.MyTurn(this);
      yield return 2;
    }
    P.eyes = null;
    yield return HangUp(w);
    DryArms();
    yield return 0.4f;
  }
}
