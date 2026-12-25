// Clawd the desktop pet: Christmas.
//   xtree      a tree out of his pocket, folded up like an umbrella. It snaps open, he hangs baubles on it, one falls off, the star
//              takes three jumps, the lights will not come on until he bumps into it. Then he sits beside it for a while with a cup of
//              cocoa, folds it up again and puts it back into his pocket
//   papersnow  no snow outside? A hole punch and three sheets of paper
//   eve        24 December, late: a cookie and a glass of milk for Santa, and a long evening
//   giftme     25 December: he is the present
//   carol      the two of them sing
// Everything he needs is built, used and taken away inside the scene: nothing may stay on the screen when he is not there .
// So the things look after themselves (XmasToy): when he is thrown, called away or gone, they are gone a moment later.
// What he says: clawd_pet_words_xmas.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

// ================= how the things look =================
static partial class Things {
  static readonly string[] BAUBLE = { "#E5484D", "#FFC93C", "#4C8DFF", "#C77DFF", "#FF8FB1", "#E5484D", "#F2842B",
      "#4FB3DC" }, LIGHT = { "#FFE9A8", "#FF6B6B", "#7FD0FF", "#8CFF9A" }, DARK =
      { "#8A7A4E", "#7E3438", "#3F6280", "#3E7848" };
  // where each bauble hangs: on which skirt of the tree, and in which direction from the trunk (0 = towards us, minus = left)
  static readonly float[] HANG = { 0, -0.86f, 1, 0.66f, 0, 0.10f, 1, -0.44f, 2, 0.50f, 0, 0.98f, 2, -0.66f };
  // the four skirts, from the lowest up: lower edge, upper end, half its width
  static readonly float[] SKIRT = { -5.8f, -15.6f, 11.4f, -11.8f, -20.8f, 8.9f, -17.6f, -25.6f, 6.4f, -22.8f, -30.8f,
      4.1f };
  static float SkirtLow(int i, float q) { return Lp(-4.6f - i * 5.6f, SKIRT[3 * i], q); }
  // where bauble i hangs, seen from the foot of the tree, in units of the models
  public static V3 HangAt(int i, float open) {
    int t0 = (int)HANG[2 * i];
    float a = HANG[2 * i + 1], r = Lp(2.0f, SKIRT[3 * t0 + 2], open) * 0.96f;
    return new V3(r * S(a), SkirtLow(t0, Cl1(open)) + 1.0f, r * Co(a));
  }
  public const float TREETOP = -32.4f;

  static void Bulb(int i, float x, float y, float z) {
    Kit.Ball(C(BAUBLE[i % 8], 2), x, y, z, 1.45f);
    Kit.Dot(Mat.Glow("#FFFFFF"), x - 0.5f, y - 0.5f, z + 1.2f, 1, 1, 4, 1.2f);
    Kit.Dot(Gold, x, y - 1.7f, z, 1, 1, 3, 0.6f);
  }
  static Mat StarGold {
    get { return Mat.Steps("#8F5F12", "#BF861B", "#E9AE2B", "#FFD04A", "#FFE88C", "#FFFFFF", 2); }
  }

  // The tree. open 0 = folded up, 1 = it stands there (a little more while it springs); balls = how many hang on it; star 0 none, 1 stuck on
  // crooked, 2 put straight; lit 0 no lights, 1 to 4 = so many rounds of them hang there dark, 9 = they are on; e = seconds
  public static void Fir(float open, int balls, int star, int lit, float e) {
    float o = Math.Max(0, open), q = Cl1(open);
    Mat g = Mat.Steps("#0C3423", "#124A30", "#1B6640", "#278453", "#43A76B", "#8AD6A2", 0), d =
        Mat.Steps("#092A1C", "#0E3C27", "#155234", "#1D6943", "#2E8857", "#6BBF89", 0), l =
        Mat.Steps("#124A30", "#1B6640", "#278453", "#3FA167", "#66C78A", "#C2F1CE", 0), under = Mat.Glow("#0A2D1E"),
        sn = Mat.Steps("#8FA6C8", "#B4C6E0", "#D9E4F4", "#F2F7FF", "#FFFFFF", "#FFFFFF", 0);
    Kit.Lathe(C("#C8323C", 1), new float[] { 0, 2.8f, -3.4f, 3.5f });
    Ring(Gold, 3.45f, 0.45f, -3.4f, 22);
    Kit.Lathe(C("#4A2E1C"), new float[] { -3.3f, 3.1f, -3.5f, 0.2f });
    Kit.Tube(C("#7A4E2A"), 0, -3.2f, 0, 0, -9, 0, 1.0f, 0.9f, null, 8);
    for (int i = 0; i < 4; i++) {
      float low1 = SkirtLow(i, q), top = SKIRT[3 * i + 1], R = Lp(2.6f - 0.34f * i, SKIRT[3 * i + 2], o), ph =
          i * 0.9f + 0.4f;
      int n = 9 - i, ii = i;
      Kit.Cloth(null, 36, 8, delegate(float u, float v) {
        float a = u * TAU, w = Co(a * n + ph), r = R * (0.08f + 0.92f * v) * (1 + 0.12f * w * v * q);
        return new V3(r * Co(a), Lp(top, low1, (float)Math.Pow(v, 1.15)) + (1.2f * w - 0.4f) * v * v * q, r * S(a));
      }, delegate(float u, float v, float f) {
        if (f > 0) return under;
        float w = Co(u * TAU * n + ph), h = Hash((int)(u * 34) * 13 + (int)(v * 6) * 101 + ii * 977);
        if (v > 0.86f && w > 0.2f && h > 0.42f) return sn;
        return h < 0.26f || v < 0.16f ? d : h > 0.80f || v > 0.8f && w > 0 ? l : g;
      });
    }
    for (int i = 0; i < Math.Min(balls, HANG.Length / 2); i++) {
      V3 p = HangAt(i, o);
      Bulb(i, p.x, p.y, p.z);
    }
    // a string of lights round every skirt
    if (lit > 0)
      for (int i = 0; i < Math.Min(4, lit); i++) {
        int m = 7 - i;
        for (int j = 0; j < m; j++) {
          float a = -1.25f + 2.5f * (j + (i % 2) * 0.5f) / (m - 0.5f), v = 0.60f, R =
              Lp(2.6f, SKIRT[3 * i + 2], o) * 0.66f, y = Lp(SKIRT[3 * i + 1], SkirtLow(i, q), 0.555f) +
              0.5f * Math.Abs(S(j * 1.57f));
          int id = i * 3 + j;
          bool on = lit == 9 && ((int)(e * 1.3f) + id) % 4 != 0;
          Kit.Dot(Mat.Glow(on ? LIGHT[id % 4] : DARK[id % 4]), R * S(a), y, R * Co(a), 1, 1, 4, 2.2f);
          if (!on) continue;
          V3 p = Kit.At(R * S(a), y, R * Co(a));
          int px = (int)Math.Floor(p.x), py = (int)Math.Floor(p.y), rgb = Ink.H(LIGHT[id % 4]).ToArgb() & 0xFFFFFF;
          for (int dy = -1; dy < 2; dy++)
            for (int dx = -1; dx < 2; dx++)
              if (dx != 0 || dy != 0) Kit.Film(px + dx, py + dy, 40, rgb, dx == 0 || dy == 0 ? 0.42f : 0.20f);
        }
      }
    if (star > 0) {
      Kit.Push();
      Kit.Move(0, TREETOP + 2.4f, 0);
      Kit.TurnZ(star == 1 ? 24 : 7);
      Kit.Plate(StarGold, -0.8f, 0.8f, StarOf(0, -2.2f, 3.9f, 1.75f, 5));
      Kit.Pop();
    }
  }

  // in his paw: the folded tree, a bauble (amt = which one), the star, the string of lights, the sheet that gets its holes (amt = how many), the punch
  static bool XmasHeld(string it, float amt) {
    switch (it) {
      case "xtree":
        Kit.Move(0.5f, 10.5f, 0);
        Kit.TurnZ(5);
        Fir(0, 0, 0, 0, t);
        return true;
      case "xball":
        Bulb((int)amt, 0.6f, -0.8f, 0);
        return true;
      case "xstar":
        Kit.Move(0.6f, -1.8f, 0.6f);
        Kit.Facing(1);
        Kit.TurnY(-home.Lean3());
        Kit.Plate(StarGold, -0.8f, 0.8f, StarOf(0, 0, 3.9f, 1.75f, 5));
        return true;
      case "xlights":
        {
          Mat w = Mat.Glow("#2C5A3C");
          Kit.Move(0.4f, 1.2f, 0.8f);
          for (int i = 0; i < 3; i++) {
            float r = 3.0f - 0.5f * i;
            float[] q = new float[15 * 3];
            for (int j = 0; j <= 14; j++) {
              q[3 * j] = r * 0.8f * Co(j * TAU / 14 + i);
              q[3 * j + 1] = r * S(j * TAU / 14 + i) + 0.4f * i;
              q[3 * j + 2] = 0.6f * i;
            }
            Kit.Path(w, 1, 3, q);
          }
          for (int i = 0; i < 9; i++)
            Kit.Dot(Mat.Glow(DARK[i % 4]), 2.6f * Co(i * 0.7f) * 0.8f, 2.6f * S(i * 0.7f) + 0.3f, 1.2f, 1, 1, 4, 2);
          return true;
        }
      case "xsheet":
        {
          Kit.Move(0.7f, 1.8f, 2.2f);
          Kit.Facing(1);
          Kit.Whole();
          Kit.TurnY(-home.Lean3());
          int n = (int)amt;
          string[] rows = new string[11];
          for (int j = 0; j < 11; j++) {
            char[] c = (j == 10 ? "WWWWWWWWWWW" : "wwwwwwwwwwW").ToCharArray();
            if (j == 2 || j == 5 || j == 8)
              for (int i = 0; i < 3; i++) if ((j - 2) / 3 * 3 + i < n) c[2 + 3 * i] = '.';
            rows[j] = new string(c);
          }
          Kit.Card(string.Join("/", rows), 0.35f, 0.35f);
          return true;
        }
      case "xpunch":
        {
          float p = amt - (float)Math.Floor(amt);
          Mat r = C("#D8353C", 2), k = Mat.Steps("#3E4658", "#59637A", "#7F8AA3", "#A9B4CC", "#D3DCEC", "#FFFFFF", 2);
          Kit.TurnZ(-18);
          Kit.Pipe(r, 0.85f, 0.7f, -2.4f + 1.1f * p, 3.8f, 0, -1.3f + 0.4f * p, 1.2f, 0, 0, -1.0f, 0);
          Kit.Pipe(r, 0.85f, 0.7f, 2.2f - 1.1f * p, 3.8f, 0, 1.2f - 0.4f * p, 1.2f, 0, 0, -1.0f, 0);
          Kit.Ball(k, 0, -1.2f, 0, 1.25f);
          Kit.Box(k, -1.7f, -4.4f, -0.9f, -0.5f, -1.0f, 0.9f);
          Kit.Box(k, 0.9f - 0.9f * p, -4.4f, -0.9f, 1.9f - 0.9f * p, -1.0f, 0.9f);
          return true;
        }
      default:
        return false;
    }
  }
  // a little heap of paper dots, full = 0 to 1
  static void DotHeap(float full) {
    if (full <= 0.02f) return;
    float f = (float)Math.Sqrt(full);
    Mat w = White, b = C("#D5DFF2"), c = C("#BFCCE6");
    Kit.Lathe(null, new float[] { 0, 6.4f * f, -0.7f * f, 6.0f * f, -1.9f * f, 4.0f * f, -3.0f * f, 1.8f * f,
        -3.5f * f, 0.2f }, delegate(float a, float h, float s0) {
          float v = Hash((int)(a * 40) * 7 + (int)(h * 2.2f) * 53);
          return v < 0.24f ? c : v < 0.45f ? b : w;
        });
    for (int i = 0; i < (int)(7 * full); i++) {
      float a = Hash(i + 3) * TAU, r = (6.8f + 2.2f * Hash(i + 11)) * f;
      Kit.Dot(w, r * Co(a), -0.3f, r * S(a) * 0.5f, 1, 1, 3, 1);
    }
  }
  // a plate with a cookie and a glass of milk. eaten 0 to 4 bites, sip = the milk is lower
  // he is the present: a ribbon round him both ways. The bow on his head is his hat for the scene
  public static void XmasRibbon(float sX, float sY) {
    Mat p = C("#FF7FA8", 0.6f), d = C("#E85A8A");
    float W = 9.14f * sX, D = 5.22f * sX, top = -9 / 0.7663f * sY, o = 0.42f;
    Kit.join = true;
    Kit.Box(p, D, top - o, -1.45f, D + o, 0, 1.45f);
    Kit.Box(p, -D - o, top - o, -1.45f, -D, 0, 1.45f);
    Kit.Box(p, -D - o, top - o, -1.45f, D + o, top, 1.45f);
    Kit.join = false;
    Belt(delegate(float u, float v, float f) { return v < 0.16f || v > 0.84f ? d : p; }, W, D, -0.9f * sY, 0.3f,
        -1.3f * sY, 0.55f, -3.2f * sY, 0.55f, -3.6f * sY, 0.3f);
    Kit.Ball(d, D + 0.7f, -2.2f * sY, 0, 0.8f, 1.5f, 1.7f);
  }
  static void SantaPlate(int eaten, bool sip) {
    Mat p = Mat.Steps("#7F8CA8", "#A5B1CA", "#C9D3E6", "#E8EEF8", "#FFFFFF", "#FFFFFF", 1), rim =
        Mat.Glow("#D8353C"), g = Mat.Glow("#A9C6DA"), m = White;
    Kit.Lathe(p, new float[] { 0, 3.0f, -0.6f, 4.6f, -1.3f, 6.2f });
    Ring(rim, 6.1f, 0.3f, -1.4f, 26);
    if (eaten < 4) {
      Kit.Push();
      Kit.Move(0.2f, -4.6f, 0.4f);
      Kit.TurnX(-12);
      Held("cookie", 1 - eaten * 0.24f, true);
      Kit.Pop();
    } else
      for (int i = 0; i < 7; i++)
        Kit.Dot(C(i % 3 == 0 ? "#7A4A22" : "#C68A4C"), -3.6f + 1.2f * i, -1.7f - 0.4f * (i % 2), 1.4f * S(i * 2.1f),
            1, 1, 3, 1.4f);
    Kit.Push();
    Kit.Move(-9.4f, 0, 0.8f);
    float top = sip ? -3.4f : -5.6f;
    Kit.Lathe(m, new float[] { 0, 1.9f, top, 2.3f, top - 0.1f, 0.2f });
    Ring(g, 2.45f, 0.3f, -7.2f, 16);
    for (int i = -1; i < 2; i += 2) Kit.Line(g, i * 2.3f, top, 0, i * 2.45f, -7.2f, 0, 1, 3);
    Kit.Dot(Mat.Glow("#FFFFFF"), 0.9f, top - 1.0f, 2.0f, 1, 2, 3, 1);
    Kit.Pop();
  }
  // everything of this file that stands or lies about
  public static void Xmas(Toy y, float e) {
    switch (y.kind) {
      case "xtree":
        Kit.Roll(y.rot);
        Fir(y.size, y.stage, y.star, y.lit, e);
        break;
      case "xball":
        Kit.Move(0, -1.5f, 0);
        Kit.TurnZ((float)Math.Round(y.rot / 15) * 15);
        Bulb(y.stage, 0, 0, 0);
        break;
      case "xpile":
        DotHeap(y.size);
        break;
      case "xplate":
        SantaPlate(y.stage, y.star > 0);
        break;
    }
  }
}

// ================= what they do on the screen =================
partial class PetBrain {
  public bool XmasDays(int from, int to) {
    DateTime d = W.Local;
    return d.Month == 12 && d.Day >= from && d.Day <= to;
  }
  double XmasFits(Buddy b, string n) {
    double idle = W.IdleSec();
    if (b.surf != "ground" && n != "xtree" && n != "papersnow") return 0;
    switch (n) {
      case "xtree":
        return XmasDays(22, 26) ? 2.2 : 0;
      case "papersnow":
        return XmasDays(22, 28) && !(WeatherFresh && wx == "snow") ? 1.0 : 0;
      // once, and somebody should see it
      case "eve":
        return XmasDays(24, 24) && Hour >= 20 && idle < 120 && !AtWork && tNow - When("act:eve") > 40 * 3600 ? 24 : 0;
      case "giftme":
        return XmasDays(25, 25) && idle < 90 && !AtWork && tNow - When("act:giftme") > 40 * 3600 ? 14 : 0;
    }
    return 0;
  }
  // plan = the scene it belongs to. When its owner is not in that scene any more, it goes
  public Toy XmasThing(string kind, float x, float y, string plan) {
    Toy t = AddToy(kind, x, y);
    t.plan = plan;
    t.life = 900;
    t.by = cb.who;
    float w = kind == "xtree" ? 15 : kind == "xball" ? 5 : kind == "xpile" ? 11 : 14, up = kind == "xtree" ? 34
        : kind == "xplate" ? 12 : 8;
    t.box = new RectangleF(-w * t.u, -up * t.u, 2 * w * t.u, (up + 3) * t.u);
    t.step = XmasStep;
    t.paint = XmasPaint;
    return t;
  }
  void XmasStep(Toy y, float dt) {
    if (!cb.Out || cb.mon != y.mon || cb.act == null || cb.act.name != y.plan)
      y.life = Math.Min(y.life, (float)(tNow - y.t0) + 0.7f);
    if (y.kind != "xball" || y.rest) return;
    float u = y.u, s = y.s, g = y.mon.ground;
    y.vy += 900 * s * dt;
    y.x += y.vx * dt;
    y.y += y.vy * dt;
    if (y.y >= g) {
      y.y = g;
      if (y.vy > 60 * s) {
        y.vy *= -0.5f;
        Puff(y.x, g, y.vx > 0 ? -1 : 1, s);
      } else y.vy = 0;
      y.vx *= y.vy == 0 ? Math.Max(0, 1 - 1.6f * dt) : 0.9f;
    }
    y.x = Cl(y.x, y.mon.work.Left + 6 * u, y.mon.work.Right - 6 * u);
    y.rot += y.vx * dt / (1.1f * u) * 57.3f;
    if (y.vy == 0 && y.y >= g && Math.Abs(y.vx) < 6 * s) {
      y.vx = 0;
      y.rest = true;
    }
  }
  void XmasPaint(Graphics g, Toy t) {
    float e = (float)(tNow - t.t0), left = t.life - e, x0 = t.x;
    if (left <= 0 || left < 0.25f && (int)(e * 24) % 2 == 0) return;
    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
    if (t.shake > 0) t.x += (float)Math.Round(Math.Sin(tNow * 50) * 2 * t.shake) * t.e;
    float half = t.kind == "xtree" ? 3.2f + 4.6f * Math.Min(1, t.size) : t.kind == "xball" ? 1.2f : t.kind == "xpile"
        ? 5 * (float)Math.Sqrt(t.size) : 8.5f;
    if (half > 0.5f) Floor1(g, t, half);
    Solid(g, t, 90, t.kind == "xplate" ? 24 : t.kind == "xpile" ? 14 : 6, 0, 1, delegate { Things.Xmas(t, e); });
    t.x = x0;
  }

  // ---------- the two of them sing ----------
  void Tone(Buddy b, string col, float up) {
    cb = b;
    V h = b.Head;
    PFx n = Fx("note", h.x + Rnd(-10, 10) * s, h.y - 2 * s);
    n.vx = Rnd(-10, 10) * s;
    n.vy = -up * s;
    n.life = 1.5f;
    n.col = Ink.H(col);
    cb = A;
  }
  IEnumerator Carol() {
    yield return Meet(36 * u, "walk");
    if (!Together) yield break;
    Chat c = null;
    foreach (Chat x in Voice.Carols) if (c == null || When("talk:" + x.name) < When("talk:" + c.name)) c = x;
    if (c == null) yield break;
    SetWhen("talk:" + c.name, tNow);
    A.P.turn = B.P.turn = 12;
    Buddy f = Either, o = Other(f);
    f.P.eyes = "closed";
    f.P.a1 = 1.2f;
    f.P.f1 = 2.4f;
    yield return 0.5f;
    f.P.a1 = f.P.f1 = 0;
    f.P.eyes = null;
    f.SayV("carol.start");
    yield return 2.6f;
    if (!Together) yield break;
    // first the right note: one hums it, the other one is a little too high. Once more
    for (int i = 0; i < 4; i++) {
      Buddy q = i % 2 == 0 ? f : o, z = Other(q);
      q.P.eyes = "closed";
      q.P.mouth = "o";
      q.P.a1 = 0.8f;
      q.P.f1 = 1.4f;
      Tone(q, i == 1 ? "#E5484D" : "#FFD25A", i == 1 ? 60 : 30);
      double h0 = tNow;
      while (tNow - h0 < 1.0 && Together) {
        q.P.lean = 3 * (float)Math.Sin((tNow - h0) * 5);
        q.P.q = i == 1 ? 0.06f : -0.02f;
        yield return null;
      }
      q.P.eyes = q.P.mouth = null;
      q.P.a1 = q.P.f1 = q.P.lean = q.P.q = 0;
      if (!Together) yield break;
      if (i == 1) {
        z.dir = q.X > z.X ? 1 : -1;
        z.P.turn = 36;
        z.P.lx = 0.7f * z.dir;
        z.P.eyes = "big";
        yield return 0.9f;
        q.P.eyes = "sly";
        yield return 0.6f;
        z.P.eyes = q.P.eyes = null;
        z.P.turn = 12;
        z.P.lx = 0;
      } else yield return 0.25f;
    }
    foreach (Buddy b in AB) {
      b.P.eyes = "happy";
      b.P.q = -0.05f;
    }
    yield return 0.25f;
    foreach (Buddy b in AB) b.P.q = 0;
    yield return 0.45f;
    if (!Together) yield break;
    double t0 = tNow, note = 0;
    foreach (VLine v in c.l) {
      if (!Together) yield break;
      double t1 = tNow, T = v.text.StartsWith("~") ? 1.4 : 1.5 + v.text.Length * 0.055;
      Buddy b = v.who == B.who ? B : A, z = Other(b);
      bool sing = v.ges == null || v.ges == "sing";
      if (!v.text.StartsWith("~")) b.Say(v.text, sing ? 0 : 2);
      if (!sing) {
        b.P.eyes = v.ges == "laugh" ? "happy" : v.ges == "doubt" ? "sly" : v.ges == "gasp" ? "big" : null;
        b.P.mouth = null;
        b.P.lean = 0;
        b.dir = z.X > b.X ? 1 : -1;
        b.P.turn = 34;
        b.P.lx = 0.6f * b.dir;
      }
      while (tNow - t1 < T && Together) {
        float k = (float)(tNow - t0), sw = (float)Math.Sin(k * 2.7);
        foreach (Buddy q in AB) {
          bool on = sing && q == b;
          q.P.bx = 0.5f * sw;
          q.P.lean = 5 * sw * q.dir;
          q.P.q = -0.03f * Math.Abs((float)Math.Sin(k * 2.7));
          if (!sing) {
            q.P.lean = q.P.bx = 0;
            continue;
          }
          q.P.turn = 12;
          q.P.lx = 0;
          q.P.eyes = on && ((int)(k / 2.3) % 2 == 0) ? "closed" : "happy";
          q.P.mouth = on && (k * 3.4) % 1 < 0.55 && !v.text.StartsWith("~") ? "open" : null;
          q.P.a0 = q.P.a1 = on ? 0.9f + 0.3f * sw : 0.3f;
          q.P.f0 = q.P.f1 = on ? 1.6f : 0;
        }
        if (sing && tNow > note && !v.text.StartsWith("~")) {
          note = tNow + Rnd(0.45, 0.8);
          cb = b;
          V h = b.Head;
          PFx n = Fx("note", h.x + Rnd(-14, 14) * s, h.y - 2 * s);
          n.vx = Rnd(-12, 12) * s;
          n.vy = -Rnd(22, 38) * s;
          n.life = 1.6f;
          n.col = Ink.H(new string[] { "#FFD25A", "#FF8FB1", "#8CFF9A" }[rnd.Next(3)]);
          cb = A;
        }
        yield return null;
      }
      b.P.lx = 0;
    }
    // and once more without words, both of them
    double hum = tNow;
    note = 0;
    int who1 = 0;
    while (tNow - hum < 7 && Together) {
      float k = (float)(tNow - t0), sw = (float)Math.Sin(k * 2.7);
      foreach (Buddy q in AB) {
        q.P.bx = 0.5f * sw;
        q.P.lean = 6 * sw * q.dir;
        q.P.turn = 12;
        q.P.eyes = "closed";
        q.P.mouth = (k * 1.7 + (q == A ? 0 : 0.5)) % 1 < 0.5 ? "o" : null;
        q.P.a0 = q.P.a1 = 0.7f + 0.3f * sw;
        q.P.f0 = q.P.f1 = 1.2f;
      }
      if (tNow > note) {
        note = tNow + 0.42;
        who1++;
        Tone(who1 % 2 == 0 ? A : B, who1 % 3 == 0 ? "#8CFF9A" : who1 % 3 == 1 ? "#FF8FB1" : "#FFD25A", 30);
      }
      yield return null;
    }
    foreach (Buddy b in AB) {
      b.P.mouth = b.P.eyes = null;
      b.P.a0 = b.P.a1 = b.P.f0 = b.P.f1 = b.P.bx = b.P.q = b.P.lean = 0;
      b.P.turn = 8;
    }
    if (!Together) yield break;
    yield return 0.5f;
    foreach (Buddy b in AB) {
      b.P.lean = 16 * 1;
      b.P.eyes = "closed";
    }
    yield return 1.1f;
    foreach (Buddy b in AB) {
      b.P.lean = 0;
      b.P.eyes = "happy";
    }
    if (!Together) yield break;
    o.SayV("carol.end");
    yield return 2.4f;
    foreach (Buddy b in AB) b.P.eyes = null;
  }
}

partial class Buddy {
  // a bit too far, and back
  static float Spring(float k) {
    float z = k - 1;
    return 1 + 2.7f * z * z * z + 1.7f * z * z;
  }
  // walks with the thing in his front paw
  IEnumerator Bring(float x) {
    P.on0 = P.on1 = P.front = false;
    P.a1 = 0.9f;
    P.f1 = 3;
    double t0 = Now;
    Walkish();
    dir = x > X ? 1 : -1;
    SetGait("walk");
    goalX = Room(x);
    while (!float.IsNaN(goalX) && surf == "ground" && Now - t0 < 12) {
      P.a1 = 0.9f;
      P.f1 = 3;
      yield return null;
    }
    goalX = float.NaN;
  }

  // ================= the tree out of his pocket =================
  public IEnumerator PocketTree() {
    if (surf != "ground") yield break;
    int d = ToMiddle;
    float unit = u * GU;
    yield return Go(Cl(X + d * 16 * u, mon.Min + 10 * u, mon.Max - 10 * u), "walk");
    if (surf != "ground") yield break;
    dir = d;
    P.turn = 30;
    P.lx = 0.7f * d;
    P.ly = 0.5f;
    yield return Rnd(1.0, 1.8);
    P.lx = P.ly = 0;
    SayV("xtree.start", 2);
    yield return 2.6f;
    yield return Reach();
    P.h1 = "xtree";
    q.v += 3;
    yield return Hold(7.6f, -0.8f, 1.4);
    P.eyes = "happy";
    SayV("xtree.small", 2);
    yield return Hold(7.6f, -0.8f, 2.6);
    P.eyes = null;
    if (surf != "ground") yield break;
    P.hip = 2;
    P.lean = 8;
    yield return Hold(9.0f, 1.5f, 0.35);
    P.h1 = null;
    P.on1 = P.front = false;
    Toy tr = K.XmasThing("xtree", X + d * 12.5f * u, Y, "xtree");
    tr.size = 0;
    q.v -= 3;
    K.Dust(tr.x, Y, 3, s);
    P.hip = 3;
    P.lean = 0;
    P.a1 = 0;
    yield return 0.6f;
    // nothing happens
    P.lx = 0.8f * d;
    yield return Rnd(1.4, 2.2);
    SayV("xtree.wait", 2);
    yield return 2.4f;
    for (int i = 0; i < 2; i++) {
      P.a1 = 0.7f;
      P.f1 = 3;
      yield return 0.12f;
      tr.shake = 0.5f;
      tr.rot = d * 3;
      q.v -= 1;
      yield return 0.1f;
      tr.rot = 0;
      P.a1 = 0.2f;
      P.f1 = 1;
      yield return 0.45f;
    }
    P.a1 = P.f1 = 0;
    yield return 0.9f;
    P.lean = 12;
    P.ly = 0.4f;
    yield return Rnd(1.0, 1.6);
    if (surf != "ground") yield break;
    // now it does
    VX = -d * 190 * s;
    P.lean = -14;
    P.ly = P.lx = 0;
    P.eyes = "big";
    flail = 0.8f;
    P.a0 = P.a1 = 1.8f;
    q.v += 6;
    for (int i = 0; i < 16; i++) {
      PFx f = K.Fx("crumb", tr.x + Rnd(-6, 6) * u, Y - Rnd(6, 20) * u);
      f.vx = Rnd(-150, 150) * s;
      f.vy = -Rnd(30, 150) * s;
      f.g = 380 * s;
      f.drag = 1.2f;
      f.life = Rnd(0.7, 1.4);
      f.floor = Y - 1;
      f.size = i % 3 == 0 ? 2 : 1;
      f.col = Ink.H(i % 2 == 0 ? "#278453" : "#43A76B");
    }
    double t0 = Now;
    while (Now - t0 < 0.42) {
      tr.size = Math.Max(0.02f, Spring((float)((Now - t0) / 0.42)));
      yield return null;
    }
    tr.size = 1;
    yield return 0.5f;
    P.lean = 0;
    P.a0 = P.a1 = 0;
    if (surf != "ground") yield break;
    yield return For(0.7, delegate(float k) { P.bx = 0.5f * Sin2(k * 46) * (1 - k); });
    P.bx = 0;
    Crumbs(4, "#43A76B");
    dir = d;
    P.turn = 26;
    P.eyes = "star";
    SayV("xtree.open", 1);
    yield return 2.6f;
    P.eyes = null;
    // the baubles. The fourth one does not want to stay
    int fall = rnd.Next(2, 5);
    for (int i = 0; i < 6; i++) {
      yield return HangOne(tr, i, i == 0 || i == 3);
      if (surf != "ground") yield break;
      if (i == fall) {
        dir = tr.x > X ? -1 : 1;
        P.turn = 24;
        P.eyes = "happy";
        yield return 0.7f;
        V3 at = Things.HangAt(i, 1);
        tr.stage = i;
        Toy b = K.XmasThing("xball", tr.x + at.x * unit, Y + at.y * unit, "xtree");
        b.stage = i;
        b.vx = Math.Sign(at.x + 0.01f) * 46 * s;
        tr.shake = 0.2f;
        yield return 0.55f;
        P.eyes = "big";
        q.v += 3;
        double t1 = Now;
        while (Now - t1 < 4 && !b.rest) {
          LookAt(b.x, b.y, false);
          yield return null;
        }
        SayV("xtree.fell", 2);
        yield return Go(b.x - Math.Sign(b.x - X) * 8 * u, "trot");
        if (surf != "ground") yield break;
        dir = b.x > X ? 1 : -1;
        P.eyes = null;
        P.turn = 40;
        P.hip = 1.6f;
        P.lean = 10;
        P.a1 = 0.2f;
        P.f1 = 3;
        yield return 0.4f;
        b.life = 0;
        P.h1 = "xball";
        P.amt = i;
        P.hip = 3;
        P.lean = 0;
        yield return 0.5f;
        yield return HangOne(tr, i, false);
        if (surf != "ground") yield break;
        P.a1 = 1.5f;
        P.f1 = 2;
        P.eyes = "strain";
        yield return 0.9f;
        SayV("xtree.stay", 2);
        yield return 1.9f;
        P.a1 = P.f1 = 0;
        P.eyes = null;
      }
    }
    // the star: three jumps
    float near = tr.x - d * 11.5f * u;
    yield return Go(near, "walk");
    if (surf != "ground") yield break;
    dir = d;
    P.turn = 30;
    yield return Reach();
    P.h1 = "xstar";
    P.eyes = "star";
    yield return Hold(7.6f, -2.4f, 0.8);
    SayV("xtree.star", 2);
    yield return Hold(7.6f, -2.4f, 2.0);
    P.eyes = null;
    for (int j = 0; j < 3; j++) {
      if (j == 1) {
        yield return Bring(near - d * 26 * u);
        if (surf != "ground") yield break;
        dir = d;
        P.turn = 44;
        yield return 0.5f;
        P.h1 = "xstar";
        P.a1 = 1.8f;
        P.f1 = 2;
        VX = 0;
        Walkish();
        SetGait("run");
        goalX = near;
        double t2 = Now;
        while (!float.IsNaN(goalX) && surf == "ground" && Now - t2 < 3) {
          P.a1 = 1.8f;
          yield return null;
        }
        goalX = float.NaN;
        if (surf != "ground") yield break;
      }
      P.on1 = P.front = false;
      P.hip = 1.7f;
      P.q = -0.10f;
      P.a1 = 1.2f;
      P.f1 = 2;
      yield return 0.22f;
      P.hip = 3;
      P.q = 0;
      P.a1 = 2.6f;
      P.f1 = 1.5f;
      Hop(j == 0 ? 15 : j == 1 ? 24 : 40);
      double up = Now;
      while (surf == "air" && VY < 0 && Now - up < 1) yield return null;
      if (j == 2 && surf == "air") {
        tr.star = 1;
        P.h1 = null;
        tr.shake = 0.4f;
        K.Spark(tr.x, Y + Things.TREETOP * unit, 8);
      } else if (j == 1) {
        tr.rot = d * 9;
        tr.shake = 0.5f;
      }
      while (surf == "air") yield return null;
      if (surf != "ground") yield break;
      P.a1 = P.f1 = 0;
      yield return 0.5f;
      if (j == 0) {
        SayV("xtree.miss", 2);
        yield return 2.2f;
      } else if (j == 1) {
        P.eyes = "big";
        yield return 0.7f;
        P.a0 = P.a1 = 0.9f;
        P.f0 = P.f1 = 3;
        yield return For(0.8, delegate(float k) {
          tr.rot = d * (9 - 11 * Ease(k));
          P.lean = 6 * k;
        });
        yield return For(0.4, delegate(float k) { tr.rot = d * (-2 + 2 * k); });
        tr.rot = 0;
        P.lean = 0;
        P.a0 = P.a1 = P.f0 = P.f1 = 0;
        P.eyes = null;
        yield return 0.8f;
      }
    }
    P.lean = 9;
    yield return 1.6f;
    SayV("xtree.crooked", 2);
    yield return 2.4f;
    P.lean = 0;
    if (Chance(0.5)) {
      P.hip = 1.8f;
      yield return 0.2f;
      P.hip = 3;
      P.a1 = 2.6f;
      Hop(38);
      yield return 0.24f;
      tr.star = 2;
      while (surf == "air") yield return null;
      if (surf != "ground") yield break;
      P.a1 = 0;
      yield return 1.0f;
    }
    // the lights: twice past it with the string, and nothing
    yield return Reach();
    P.h1 = "xlights";
    yield return Hold(7.6f, -1.0f, 1.2);
    for (int j = 0; j < 4; j++) {
      yield return Bring(tr.x + (j % 2 == 0 ? d : -d) * 15 * u);
      if (surf != "ground") yield break;
      tr.lit = j + 1;
      tr.shake = 0.15f;
      yield return 0.25f;
    }
    P.h1 = null;
    P.a1 = P.f1 = 0;
    yield return Go(tr.x - d * 17 * u, "walk");
    if (surf != "ground") yield break;
    dir = d;
    P.turn = 22;
    yield return 0.6f;
    for (int c = 0; c < 2; c++) {
      P.a0 = P.a1 = 1.2f;
      P.f0 = P.f1 = 1;
      yield return 0.2f;
      for (int j = 0; j < 2; j++) {
        P.f0 = P.f1 = 3.4f;
        q.v -= 1;
        yield return 0.12f;
        P.f0 = P.f1 = 1;
        yield return 0.2f;
      }
      P.a0 = P.a1 = P.f0 = P.f1 = 0;
      yield return 1.3f;
      if (c == 0) {
        SayV("xtree.clap", 2);
        yield return 2.4f;
      } else {
        LookCursor(false);
        yield return 1.2f;
      }
    }
    yield return Go(tr.x - d * 11 * u, "walk");
    if (surf != "ground") yield break;
    dir = d;
    P.turn = 60;
    P.lean = -8;
    yield return 0.35f;
    P.lean = 12;
    P.bx = d * 1.5f;
    yield return 0.10f;
    q.v -= 3;
    tr.shake = 0.7f;
    tr.rot = d * 5;
    yield return 0.12f;
    tr.lit = 9;
    yield return 0.09f;
    tr.lit = 4;
    P.bx = 0;
    P.lean = 0;
    tr.rot = 0;
    yield return 0.14f;
    tr.lit = 9;
    yield return 0.07f;
    tr.lit = 4;
    yield return 0.3f;
    tr.lit = 9;
    P.eyes = "star";
    q.v += 5;
    K.Spark(tr.x, Y - 14 * u, 8);
    yield return Go(tr.x - d * 20 * u, "walk");
    if (surf != "ground") yield break;
    dir = d;
    P.turn = 26;
    P.eyes = "star";
    SayV("xtree.lit", 1);
    yield return Hops(2, 16);
    yield return 2.2f;
    P.eyes = null;
    Bump("trees");
    // sits beside it
    yield return SitDown(false);
    P.turn = 26;
    yield return Take("cup", 7.2f, -1.6f);
    double end = Now + Rnd(55, 95), say = Now + Rnd(3, 6), hum = Now + Rnd(8, 14);
    while (Now < end && surf == "ground") {
      yield return Linger(7.2f, -1.6f, Rnd(3, 7));
      if (Now > say) {
        say = Now + Rnd(20, 32);
        P.lx = 0.6f * d;
        P.ly = -0.5f;
        SayV(K.Sees(this) != null && Chance(0.4) ? "xtree.both" : "xtree.sit", 2);
        yield return Hold(7.2f, -1.6f, 2.8);
        P.lx = P.ly = 0;
        continue;
      }
      if (Now > hum) {
        hum = Now + Rnd(18, 28);
        P.eyes = "closed";
        double h0 = Now, nt = 0;
        while (Now - h0 < 6) {
          P.lean = 4 * Sin2((Now - h0) * 2.6);
          HandTo(7.2f, -1.6f);
          if (Now > nt) {
            nt = Now + Rnd(0.5, 0.9);
            Note(4);
          }
          yield return null;
        }
        P.lean = 0;
        P.eyes = "happy";
        yield return Hold(7.2f, -1.6f, 0.8);
        P.eyes = null;
        continue;
      }
      yield return Hold(4.6f, -2.7f, 0.35);
      P.eyes = "closed";
      P.lean = -7;
      P.amt = 1;
      yield return Hold(4.4f, -3.2f, Rnd(0.8, 1.4));
      P.amt = 0;
      P.lean = 0;
      P.eyes = "happy";
      yield return Hold(7.2f, -1.6f, 1.0);
      P.eyes = null;
    }
    if (surf != "ground") yield break;
    yield return Stow();
    yield return StandUp();
    // and back into the pocket with it
    P.turn = 26;
    P.ly = -0.4f;
    P.lx = 0.6f * d;
    yield return 1.0f;
    SayV("xtree.pack", 2);
    yield return 2.6f;
    P.lx = P.ly = 0;
    yield return Go(tr.x - d * 11.5f * u, "walk");
    if (surf != "ground") yield break;
    dir = d;
    P.turn = 40;
    tr.lit = 0;
    yield return 0.5f;
    P.hip = 1.7f;
    P.q = -0.1f;
    yield return 0.2f;
    P.hip = 3;
    P.q = 0;
    P.a1 = 2.4f;
    P.f1 = 2;
    Hop(36);
    while (surf == "air" && VY < 0) yield return null;
    tr.star = 0;
    double t3 = Now;
    while (Now - t3 < 0.5) {
      float k = (float)((Now - t3) / 0.5);
      tr.size = 1 - Ease(k);
      if (k > 0.35f) tr.stage = 0;
      if (surf == "ground") P.a1 = 0.8f;
      yield return null;
    }
    tr.size = 0;
    tr.stage = 0;
    K.Dust(tr.x, tr.y, 4, s);
    while (surf == "air") yield return null;
    if (surf != "ground") yield break;
    P.a1 = 0.8f;
    P.f1 = 3;
    yield return 0.6f;
    P.hip = 2;
    P.lean = 8;
    yield return 0.3f;
    tr.life = 0;
    P.h1 = "xtree";
    P.hip = 3;
    P.lean = 0;
    q.v += 2;
    yield return Hold(7.6f, -0.8f, 1.2);
    yield return Stow();
    P.eyes = "happy";
    SayV("xtree.end", 2);
    yield return 2.4f;
    P.eyes = null;
  }
  // one bauble: out of his pocket, over there, and on. The high ones with a hop
  IEnumerator HangOne(Toy tr, int i, bool look) {
    float unit = u * GU;
    V3 p = Things.HangAt(i, 1);
    int side = p.x < 0 ? -1 : 1;
    float at = tr.x + side * 14.5f * u;
    if (at < mon.Min || at > mon.Max) {
      side = -side;
      at = tr.x + side * 14.5f * u;
    }
    if (P.h1 != "xball") {
      P.turn = 26;
      yield return Reach();
      P.h1 = "xball";
      P.amt = i;
      yield return Hold(7.4f, -1.4f, look ? 1.0 : 0.35);
      if (look) {
        P.eyes = "happy";
        SayV("xtree.hang", 2);
        yield return Hold(7.4f, -1.8f, 1.8);
        P.eyes = null;
      }
    }
    P.amt = i;
    yield return Bring(at);
    if (surf != "ground") yield break;
    dir = -side;
    P.turn = 38;
    bool high = p.y < -15;
    P.on1 = P.front = false;
    P.f1 = 3;
    if (high) {
      P.hip = 1.8f;
      P.q = -0.08f;
      yield return 0.18f;
      P.hip = 3;
      P.q = 0;
      P.a1 = 2.0f;
      Hop(20);
      yield return 0.2f;
    } else {
      P.a1 = p.y < -9 ? 1.5f : 0.8f;
      P.lean = 6;
      yield return 0.4f;
    }
    P.h1 = null;
    tr.stage = Math.Max(tr.stage, i + 1);
    tr.shake = 0.2f;
    K.Spark(tr.x + p.x * unit, tr.y + p.y * unit, 2);
    while (surf == "air") yield return null;
    P.a1 = P.f1 = 0;
    P.lean = 0;
    yield return Rnd(0.4, 0.9);
    P.amt = 0;
  }

  // ================= snow out of paper =================
  public IEnumerator PaperSnow() {
    if (surf != "ground") yield break;
    dir = ToMiddle;
    P.turn = 24;
    P.ly = -0.9f;
    yield return Rnd(1.4, 2.4);
    P.lx = 0.6f * dir;
    yield return 0.9f;
    P.lx = P.ly = 0;
    SayV("xsnow.start", 2);
    yield return 2.8f;
    yield return SitDown(false);
    P.turn = 22;
    yield return Reach();
    P.h1 = "xsheet";
    P.h0 = "xpunch";
    P.amt = 0;
    yield return Hold2(7.0f, -1.2f, 4.4f, 0.9);
    Toy pile = K.XmasThing("xpile", X + dir * 15 * u, Y, "papersnow");
    pile.size = 0;
    for (int sh = 0; sh < 3 && surf == "ground"; sh++) {
      for (int i = 0; i < 9; i++) {
        double t0 = Now;
        while (Now - t0 < 0.15) {
          P.amt = i + 0.9f * (float)((Now - t0) / 0.15);
          P.ly = 0.6f;
          P.lx = 0.4f * dir;
          HandsTo(7.0f, -1.2f, 4.4f);
          yield return null;
        }
        P.amt = i + 1;
        q.v -= 1;
        V h = OnBody(8, -1);
        for (int j = 0; j < 2; j++) {
          PFx f = K.Fx("crumb", h.x + Rnd(0, 6) * dir * u, h.y);
          f.vx = dir * Rnd(20, 70) * s;
          f.vy = -Rnd(5, 40) * s;
          f.g = 420 * s;
          f.life = 0.7f;
          f.floor = Y - 1;
          f.col = Color.White;
        }
        pile.size = (sh * 9 + i + 1) / 27f;
        yield return Hold2(7.0f, -1.2f, 4.4f, Rnd(0.10, 0.34));
        if (sh == 0 && i == 4) SayV("xsnow.punch", 2);
        if (i == 6 && sh == 1) {
          P.eyes = "strain";
          yield return Hold2(7.0f, -1.2f, 4.4f, 1.2);
          P.eyes = null;
        }
      }
      P.lx = P.ly = 0;
      if (sh == 0) {
        P.on0 = false;
        yield return Hold(5.0f, -4.6f, 0.5);
        P.eyes = "wink";
        double t1 = Now;
        while (Now - t1 < 1.6) {
          HandTo(5.0f, -4.6f);
          LookCursor(false);
          yield return null;
        }
        SayV("xsnow.hole", 2);
        yield return Hold(5.0f, -4.6f, 2.0);
        P.eyes = null;
      }
      if (sh == 2) break;
      yield return Hold2(7.0f, -1.2f, 4.4f, 0.4);
      P.h1 = null;
      yield return 0.2f;
      yield return Reach();
      P.h1 = "xsheet";
      P.amt = 0;
      yield return Hold2(7.0f, -1.2f, 4.4f, Rnd(0.5, 1.2));
    }
    P.on0 = false;
    yield return Stow();
    yield return StandUp();
    if (surf != "ground") yield break;
    // up with it
    for (int r = 0; r < 2; r++) {
      yield return Go(pile.x - dir * 8 * u, "walk");
      if (surf != "ground") yield break;
      dir = pile.x > X ? 1 : -1;
      P.turn = 34;
      P.hip = 1.5f;
      P.lean = 11;
      P.a0 = P.a1 = 0.2f;
      P.f0 = P.f1 = 3;
      float s0 = pile.size;
      yield return For(0.7, delegate(float k) { pile.size = Lerp(s0, r == 0 ? 0.35f : 0, k); });
      P.hip = 3;
      P.lean = -4;
      P.a0 = P.a1 = 0.8f;
      P.f0 = P.f1 = 2.6f;
      P.turn = 10;
      yield return 0.5f;
      P.hip = 1.8f;
      P.lean = 0;
      yield return 0.18f;
      P.hip = 3;
      P.a0 = P.a1 = 2.5f;
      P.f0 = P.f1 = 0;
      q.v += 6;
      Hop(14);
      P.eyes = "star";
      if (r == 0) SayV("xsnow.throw", 1);
      for (int i = 0; i < (r == 0 ? 34 : 22); i++) {
        PFx f = K.Fx("snow", X + Rnd(-7, 7) * u, Y - Rnd(15, 19) * u);
        f.vx = Rnd(-95, 95) * s;
        f.vy = -Rnd(110, 250) * s;
        f.g = 88 * s;
        f.drag = 1.7f;
        f.life = Rnd(3.0, 5.2);
        f.size = Rnd(0.6, 1.1);
        f.rot = Rnd(0, 6);
        f.floor = Y - 1;
      }
      while (surf == "air") yield return null;
      if (surf != "ground") yield break;
      yield return For(2.6, delegate(float k) {
        P.turn = 360 * Ease(k);
        P.a0 = P.a1 = 1.9f;
        P.ly = -0.6f;
      });
      yield return 0.35f;
      P.turn = 0;
      yaw.x -= 360 * dir;
      P.a0 = P.a1 = 0;
      P.ly = 0;
      if (r == 0) {
        P.ly = -1;
        P.lean = -7;
        P.eyes = "closed";
        P.mouth = "tongue";
        yield return 1.7f;
        P.lean = 0;
        P.ly = 0;
        P.mouth = "chew";
        P.eyes = "strain";
        q.v += 2;
        yield return 0.9f;
        SayV("xsnow.taste", 2);
        yield return 2.2f;
        P.mouth = null;
        P.eyes = null;
      } else {
        P.eyes = "happy";
        yield return 1.6f;
        P.eyes = null;
      }
    }
    // sweeps up after himself
    pile.life = 0;
    yield return Reach();
    P.h1 = "broom";
    int w = dir;
    yield return 0.4f;
    for (int i = 0; i < 6; i++) {
      P.turn = 40;
      P.a1 = 0.7f;
      P.f1 = 1.2f;
      P.lean = -3;
      yield return 0.28f;
      P.f1 = 3;
      P.lean = 7;
      for (int j = 0; j < 4; j++) {
        PFx f = K.Fx("crumb", X + w * Rnd(7, 13) * u, Y - Rnd(0, 2) * u);
        f.vx = w * Rnd(30, 90) * s;
        f.vy = -Rnd(5, 30) * s;
        f.g = 300 * s;
        f.life = 0.6f;
        f.floor = Y - 1;
        f.col = Color.White;
      }
      K.Puff(X + w * 9 * u, Y, w, s);
      yield return 0.3f;
      if (i == 2) {
        goalX = float.NaN;
        yield return Bring(X + w * 12 * u);
        if (surf != "ground") yield break;
        dir = w;
      }
    }
    P.lean = 0;
    P.a1 = P.f1 = 0;
    yield return 0.3f;
    SayV("xsnow.sweep", 2);
    yield return Stow();
    P.eyes = "happy";
    yield return 2.0f;
    P.eyes = null;
    Bump("papersnow");
  }

  // ================= 24 December, late: for Santa =================
  public IEnumerator SantaEve() {
    if (surf != "ground") yield break;
    int d = ToMiddle;
    yield return Go(Cl(X + d * 10 * u, mon.Min + 12 * u, mon.Max - 12 * u), "walk");
    if (surf != "ground") yield break;
    dir = d;
    P.turn = 26;
    yield return Reach();
    P.h1 = "cookie";
    P.amt = 1;
    P.eyes = "happy";
    yield return Hold(7.6f, -2.4f, 1.0);
    SayV("xeve.plate", 2);
    yield return Hold(7.6f, -2.4f, 2.8);
    P.eyes = null;
    P.hip = 1.8f;
    P.lean = 9;
    yield return Hold(9, 1.5f, 0.4);
    P.h1 = null;
    P.on1 = P.front = false;
    Toy pl = K.XmasThing("xplate", X + d * 17 * u, Y, "eve");
    q.v -= 2;
    yield return 0.3f;
    P.hip = 3;
    P.lean = 0;
    yield return 0.6f;
    yield return SitDown(false);
    P.turn = 30;
    double t0 = Now, d0 = Rnd(11, 16);
    bool said = false;
    while (Now - t0 < d0) {
      float z = (float)(Now - t0);
      P.ly = z % 5 < 1.6f ? -0.9f : 0;
      P.lx = Sin2(z * 0.8) * 0.8f;
      if (!said && z > 5) {
        said = true;
        SayV("xeve.wait", 2);
      }
      yield return null;
    }
    P.lx = P.ly = 0;
    P.eyes = "closed";
    P.mouth = "open";
    P.lean = -7;
    P.a1 = 1.2f;
    P.f1 = 2;
    yield return 1.6f;
    P.mouth = null;
    P.eyes = null;
    P.lean = 0;
    P.a1 = P.f1 = 0;
    yield return Rnd(1.5, 3);
    // only to see whether it is still good
    for (int i = 0; i < 4; i++) {
      if (surf != "ground") yield break;
      double t1 = Now, look = i == 0 ? 3.4 : Rnd(1.6, 2.6);
      while (Now - t1 < look) {
        P.lx = 0.8f * d;
        P.ly = 0.7f;
        P.lean = 5 * (float)Math.Min(1, (Now - t1) / 1.5);
        yield return null;
      }
      if (i == 0) {
        P.lx = P.ly = 0;
        LookCursor(false);
        yield return 1.4f;
      }
      P.lean = 11;
      P.a1 = 0.5f;
      P.f1 = 3;
      yield return 0.35f;
      pl.stage = 4;
      P.h1 = "cookie";
      P.amt = 1 - i * 0.24f;
      P.lean = 4;
      yield return Hold(6.4f, -2.4f, 0.4);
      P.eyes = "happy";
      yield return Hold(5.2f, -2.8f, 0.18);
      q.v -= 2;
      P.amt = 1 - (i + 1) * 0.24f;
      Crumbs(4, "#C68A4C");
      P.mouth = "chew";
      yield return Hold(6.4f, -2.4f, 0.9);
      if (i < 3) {
        P.lean = 11;
        yield return Hold(9, 1.2f, 0.3);
        P.h1 = null;
        pl.stage = i + 1;
      } else P.h1 = null;
      P.on1 = P.front = false;
      P.a1 = P.f1 = 0;
      P.lean = 0;
      yield return 0.8f;
      P.mouth = null;
      P.eyes = null;
      if (i == 0) SayV("xeve.bite", 2);
      else if (i == 2) SayV("xeve.more", 2);
      // it was not him. He whistles
      double t2 = Now, sit = i == 3 ? 2.5 : Rnd(5, 9), nt = Now + 0.8;
      while (Now - t2 < sit) {
        P.lx = -0.8f * d;
        P.ly = -0.7f;
        if (i > 0 && Now > nt && Now - t2 < 3.5) {
          nt = Now + 0.6;
          P.mouth = "o";
          Note(2);
        } else if (Now - t2 > 3.5) P.mouth = null;
        yield return null;
      }
      P.mouth = null;
      P.lx = P.ly = 0;
    }
    P.lx = 0.8f * d;
    P.ly = 0.7f;
    yield return 1.6f;
    pl.star = 1;
    P.lean = 8;
    yield return 0.6f;
    P.lean = 0;
    P.eyes = "happy";
    yield return 0.8f;
    P.eyes = "big";
    P.lx = P.ly = 0;
    q.v += 4;
    yield return StandUp();
    yield return 0.5f;
    SayV("xeve.end", 1);
    yield return 3.2f;
    P.eyes = "happy";
    if (surf != "ground") yield break;
    P.hip = 1.8f;
    P.lean = 9;
    P.a1 = 0.3f;
    P.f1 = 3;
    yield return 0.4f;
    pl.life = 0;
    P.hip = 3;
    P.lean = 0;
    yield return Stow();
    P.eyes = null;
    Bump("santaeve");
  }

  // ================= 25 December: he is the present =================
  public IEnumerator GiftMe() {
    if (surf != "ground") yield break;
    float to = Fresh ? Cl(K.cur.X, mon.Min + 60 * s, mon.Max - 60 * s) : Room(X + ToMiddle * 220 * s);
    yield return Go(Math.Abs(to - X) > 520 * s ? X + Math.Sign(to - X) * 520 * s : to, "trot");
    if (surf != "ground") yield break;
    P.turn = 12;
    P.eyes = "happy";
    SayV("xme.start", 1);
    yield return 2.8f;
    P.eyes = null;
    P.turn = 160;
    yield return 0.7f;
    yield return For(1.8, delegate(float k) {
      P.a0 = P.a1 = 0.8f + 0.3f * Sin2(k * 40);
      P.f0 = P.f1 = 2;
      P.bx = 0.3f * Sin2(k * 40);
    });
    P.bx = 0;
    P.turn = 105;
    P.lx = 0.8f * dir;
    yield return 0.8f;
    SayV("xme.peek", 2);
    yield return 2.4f;
    P.lx = 0;
    P.turn = 175;
    yield return 0.5f;
    P.a0 = P.a1 = 2.5f;
    P.f0 = P.f1 = 0;
    yield return 0.5f;
    K.Wear(this, "bow", 90);
    q.v += 3;
    yield return 0.35f;
    P.prop = "xribbon";
    q.v -= 5;
    P.a0 = P.a1 = 0.8f;
    yield return 0.45f;
    P.a0 = P.a1 = 0;
    P.hip = 1.8f;
    yield return 0.25f;
    P.hip = 3;
    P.turn = 0;
    q.v += 5;
    yield return 0.3f;
    P.a0 = P.a1 = 1.7f;
    P.f0 = P.f1 = 1;
    P.eyes = "star";
    K.Confetti(X, Y - 14 * u, 26);
    SayV("xme.tada", 1);
    yield return 2.8f;
    if (surf != "ground") yield break;
    K.Hearts(this, 3);
    P.eyes = "happy";
    P.blush = true;
    P.a0 = P.a1 = P.f0 = P.f1 = 0;
    yield return 1.4f;
    SayV("xme.after", 2);
    yield return 2.6f;
    P.blush = false;
    P.eyes = null;
    yield return SitDown(false);
    P.turn = 16;
    double end = Now + Rnd(16, 28);
    while (Now < end && surf == "ground") {
      if (Fresh) LookCursor(false);
      else P.lx = 0.5f * Sin2(Now * 0.7);
      P.lean = 1.5f * Sin2(Now * 1.2);
      yield return null;
    }
    P.lean = 0;
    P.lx = P.ly = 0;
    yield return StandUp();
    P.a0 = P.a1 = 2.5f;
    yield return 0.5f;
    costume = null;
    P.prop = null;
    Crumbs(5, "#FF7FA8");
    q.v += 2;
    yield return 0.3f;
    P.a0 = P.a1 = 0;
    yield return 0.6f;
    Bump("giftme");
  }
}
