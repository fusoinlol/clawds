// Clawd the desktop pet: the prop box, tenth shelf: a pizza and its oven, a sousaphone, an amplifier, coloured blocks, a tin robot,
// firework rockets, the two rings, a swing, the conjuror's cabinet, a paper donkey on balloons (clawd_pet_solo9.cs and after it).
// 0,0,0 = the middle of its foot, x = forward, y = down, z = towards you when it faces right; about one picture pixel each.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Props {
  static readonly Mat DOUGH = Mat.Steps("#B0905F", "#CBAA78", "#E3C998", "#F3DFB8", "#FFF1D6", "#FFFFFF", 0),
      CRUSTA = M("#B97A38"), CRUSTB = M("#DDA25A"), SAUCE = M("#D23F2E"), CHEESE = M("#FFD05A"), CHEESE2 =
      M("#FFE69A"), SALAMI = M("#A92B25"), BASIL = M("#3C9A4A"), CLAY = M("#D9A987"), CLAY2 = M("#B97C5C"), CLAY3 =
      M("#E8C3A2"), TIN = Mat.Steps("#5B6478", "#7C879E", "#9FAABF", "#C2CBDA", "#E3E8F0", "#FFFFFF", 2), LED =
      Mat.Glow("#58E6FF"), BOTTLE = Mat.Steps("#123B25", "#1B5736", "#25774A", "#319A60", "#5CC48A", "#DFFFF0", 2),
      GRILLE = M("#8D7B58"), GRILLE2 = M("#A8946B"), VELVET = M("#5B2E91"), VELVET2 = M("#7A45B8"), NIGHT =
      M("#2A1748"), GATE1 = Mat.Glow("#3FA9FF"), GATE2 = Mat.Glow("#FF9A3A"), GATE3 = Mat.Glow("#BFE4FF"), GATE4 =
      Mat.Glow("#FFE0B0");
  static readonly Mat[] TET = { M("#38C4E6", 1), M("#FFC93A", 1), M("#9A5FE0", 1), M("#3DBA70", 1), M("#E5484D", 1),
      M("#4C7DFF", 1), M("#F2842B", 1) };
  static float[] Pie(float r, float from, float to, int n) {
    bool all = to - from > TAU - 0.01f;
    float[] p = new float[all ? 2 * n : 2 * n + 4];
    int at = 0;
    if (!all) {
      p[0] = p[1] = 0;
      at = 2;
    }
    for (int i = 0; i < (all ? n : n + 1); i++) {
      float a = from + (to - from) * i / n;
      p[at++] = r * C(a);
      p[at++] = r * S(a);
    }
    return p;
  }
  // what is on a pizza at that place. made: 0 = only dough, 1 = sauce, 2 = cheese, 3 = everything
  static Mat Topping(float x, float y, float R, float made) {
    float r = (float)Math.Sqrt(x * x + y * y), an = (float)Math.Atan2(y, x);
    if (r > R - 1.5f) return Hash((int)(an * 5 + 40), 3) > 0.45f ? CRUSTB : CRUSTA;
    if (made <= 0 || r > (R - 1.5f) * Cl(made * 1.05f, 0, 1)) return DOUGH;
    if (r > R - 2.5f) return SAUCE;
    if (made > 2)
      for (int i = 0; i < 7; i++) {
        float a = i * TAU / 6 + 0.5f, q = i == 6 ? 0 : R * 0.56f, dx = x - q * C(a), dy = y - q * S(a);
        if (dx * dx + dy * dy < 3.4f && made > 2 + i / 7f) return SALAMI;
        float a2 = a + 0.5f;
        dx = x - q * 0.72f * C(a2);
        dy = y - q * 0.72f * S(a2);
        if (i < 6 && dx * dx + dy * dy < 0.9f && made > 2.9f) return BASIL;
      }
    float h = Hash((int)Math.Floor(x / 1.6f) + 50, (int)Math.Floor(y / 1.6f) + 50);
    return made <= 1 || h > made - 1 ? SAUCE : h > 0.42f ? CHEESE : CHEESE2;
  }
  static readonly string[] OVENFIRE = {
    "...kkkkkk.../.kkkkkkkkkk./kkkkkkkkkkkk/kkkkkkokkkkk/kkkokooRkkkk/kkkoooookokk/kkooyyoookkk/kokoywyyyook/kooyywwyyook/TdTTdTTdTTdT",
    "...kkkkkk.../.kkkkkkkkkk./kkkkkkkkkkkk/kkkkkkkkokkk/kkkkokkkookk/kkkRooooookk/kkkooyyyokkk/kkooyywyyook/kooyywwyyook/TdTTdTTdTTdT",
    "...kkkkkk.../.kkkkkkkkkk./kkkkkkkkkkkk/kkkkkkkkkkkk/kkkokkkokkkk/kkkoookookkk/kkRooyoooRkk/kooyyyywyokk/koyywwwyyook/TdTTdTTdTTdT" };
  static partial void Box10() {
    // ---------- dough: a = how far it is pulled (0 = a ball, 1 = as wide as he is), b = how far it has turned, c =
    // how much its rim hangs down (minus = it is thrown up) ----------
    Add("dough", 13, 3, 0, 0, delegate(Look q) {
      float k = Cl(q.a, 0, 1.3f), R = 3.6f + 9.8f * k, t = 2.6f - 1.5f * Math.Min(1, k), c = q.c * R * 0.55f;
      if (k < 0.06f) {
        Kit.Ball(DOUGH, 0, -2.7f, 0, 3.7f, 2.8f, 3.7f);
        Kit.Dot(LWHITE, 1.4f, -4.0f, 2.6f, 2, 1, 3, 0.8f);
        return;
      }
      Kit.Push();
      Kit.TurnY(q.b);
      Kit.Stretch(1.05f, 1, 0.95f);
      Kit.Lathe(DOUGH, A(0, 0.1f, c * 0.3f, R * 0.58f, c, R * 0.96f, c - t * 0.5f, R, c - t, R * 0.94f,
          c * 0.3f - t * 0.8f, R * 0.58f, -t * 0.7f, 0.1f), delegate(float a, float h, float f) {
            return Hash((int)(a * 18), (int)(h * 1.5f + 30)) > 0.84f ? LWHITE : DOUGH;
          }, true, 28);
      Kit.Pop();
    }).See(90, 20).Flat().Hop(0.1f);
    // ---------- the same dough, hanging over him down to his knees: a = how much he has eaten from inside (0.2 = a
    // hole at the mouth, 1 = the whole front, 1.3 = nothing left), b = 1: his eyes show as dents, c = where they look
    // (-1..1), d = how far his paws push it out ----------
    Add("draped", 13, 17, 0, 0, delegate(Look q) {
      Mat inner = Mat.Dim(Mat.Dim(DOUGH)), dent = Mat.Dim(Mat.Dim(Mat.Dim(DOUGH)));
      float hole = q.a <= 0 ? -1 : 1.2f + 9.6f * q.a, rest = q.a > 1 ? 1 - (q.a - 1) * 3.0f : 2;
      if (rest <= 0.02f) return;
      Surf lay = delegate(float a, float b1) {
        float an = -a * TAU, ca = C(an), sa = S(an), sx = Math.Sign(ca) * (float)Math.Pow(Math.Abs(ca), 0.62), sz =
            Math.Sign(sa) * (float)Math.Pow(Math.Abs(sa), 0.62), r, y;
        if (b1 < 0.4f) {
          float t = b1 / 0.4f;
          r = 0.97f * t;
          y = -17.4f + 0.9f * t * t * t;
        } else {
          float t = (b1 - 0.4f) / 0.6f;
          r = 0.97f + 0.05f * S(Math.Min(1, t * 2.2f) * 1.57f) + 0.07f * t * t;
          y = -16.4f + 12.2f * t + 1.1f * S(an * 5 + 0.6f) * t * t;
        }
        float push = q.d * 2.6f * (float)Math.Exp(-(y + 9.5f) * (y + 9.5f) / 9) * (float)Math.Pow(Math.Abs(sa), 8);
        return new V3(7.8f * r * sx, y, 12.3f * r * sz + Math.Sign(sa) * push);
      };
      Kit.Cloth(DOUGH, 52, 18, lay, delegate(float a, float b1, float f) {
        if (b1 > rest) return null;
        V3 v = lay(a, b1);
        float n = Hash((int)(a * 40), (int)(b1 * 14 + 3));
        if (v.x > 0.6f || Math.Abs(v.z) < 12) {
          float dz = v.z / 1.2f, dy = v.y + 8.4f, d = (float)Math.Sqrt(dz * dz + dy * dy) +
              0.7f * S((float)Math.Atan2(dy, dz) * 7);
          if (v.x > 0 && d < hole) return null;
          if (v.x > 0 && hole > 0 && d < hole + 1.1f) return inner;
        }
        if (q.b > 0.5f && v.x > 2 && Math.Abs(v.y + 11.6f) < 1.7f
            && Math.Abs(Math.Abs(v.z - q.c * 2.4f) - 3.6f) < 1.1f)
          return dent;
        return f < 0 ? inner : n > 0.86f ? LWHITE : DOUGH;
      });
    }).See(0, 8);
    // ---------- a pizza: a = what is still missing on it (1 = bare dough, 0 = finished), n = how many of the six pieces are gone ----------
    Add("pizza", 12, 2, 0, 0, delegate(Look q) {
      if (q.n > 5) return;
      float made = 3 * (1 - q.a);
      Kit.TurnY(q.b);
      Kit.TurnX(90);
      Kit.wall = CRUSTA;
      Kit.Plate(null, delegate(float x, float y, float f) { return Topping(x, y, 12, made); }, 0, 1.7f,
          Pie(12, q.n * TAU / 6, TAU, 30));
      Kit.wall = null;
    }).See(90, 24).Flat().Hop(0.1f);
    // one piece of it, tip forward: n = how often he has bitten into it
    Add("slice", 6, 2, -4.6f, -0.8f, delegate(Look q) {
      if (q.n > 3) return;
      Kit.Push();
      Kit.Move(5.6f, 0, 0);
      Kit.TurnY(180);
      Kit.TurnX(90);
      float x0 = q.n * 2.9f;
      float[] p = Pie(12, -0.5f, 0.5f, 10);
      if (x0 > 0) { p = Cat(A(x0, -0.5f * x0 * 0.55f, x0 + 0.9f, 0, x0, 0.5f * x0 * 0.55f), Rest(p)); }
      Kit.wall = CRUSTB;
      Kit.Plate(null, delegate(float x, float y, float f) { return Topping(x, y, 12, 3); }, 0, 1.5f, p);
      Kit.wall = null;
      Kit.Pop();
      for (int i = 0; i < 3; i++) {
        float x = 3.0f - i * 2.4f - q.n * 0.4f, l = 1.6f + 1.4f * Hash(i, 3) + 0.4f * S(q.t * 3 + i);
        Kit.Line(CHEESE, x, 0, 1.6f, x, l, 1.6f, 1, 3);
      }
    }).See(90, 24).Flat();
    // ---------- the oven, made of clay: a = how much smoke comes out of it is his business; the fire is always on ----------
    Add("oven", 15, 24, 0, 0, delegate(Look q) {
      Kit.Lathe(CLAY2, A(0, 14.4f, -2.2f, 14.4f, -2.2f, 13.2f), null, false, 28);
      Kit.Ball(null, 0, -2.0f, 0, 13, 15, 13, delegate(float a, float b, float d) {
        if (b > 0.02f) return null;
        float h = -b * 15, an = (float)Math.Atan2(d, a);
        int row = (int)(h / 2.6f);
        return Fr(h / 2.6f) < 0.16f || Fr(an * 3.2f + row * 0.5f) < 0.07f ? CLAY2
            : Hash(row, (int)Math.Floor(an * 3.2f + row * 0.5f) + 20) > 0.72f ? CLAY3 : CLAY;
      });
      Cyl(CLAY2, -5.0f, -13.4f, 0, 2.7f, 8.0f);
      Cyl(CLAY3, -5.0f, -20.8f, 0, 3.4f, 1.6f);
      Kit.Push();
      Kit.TurnY(90);
      float[] o = new float[26];
      for (int i = 0; i < 11; i++) {
        float an = 3.14159f * (1 - i / 10f);
        o[2 * i] = 8.2f * C(an);
        o[2 * i + 1] = -7.0f - 6.4f * S(an);
      }
      o[22] = 8.2f;
      o[23] = 0;
      o[24] = -8.2f;
      o[25] = 0;
      Kit.Plate(CLAY3, -14.6f, -8, o);
      Kit.Pop();
      Kit.Decal(OVENFIRE[(int)(q.t * 7) % 3], 14.8f, -5.6f, 0);
    }).See(50, 10).Up();

    // ---------- a sousaphone: the big horn that is worn. a = how much it swells just before something comes out, b =
    // 1: it is full of something ----------
    Add("sousa", 9, 30, 0, 0, delegate(Look q) {
      float[] r = new float[25 * 3];
      for (int i = 0; i < 25; i++) {
        float an = i * TAU / 24;
        r[3 * i] = 7.0f * C(an);
        r[3 * i + 1] = -5.7f - 2.6f * S(an);
        r[3 * i + 2] = 11.4f * S(an);
      }
      Kit.Pipe(GOLD, 1.45f, 1.45f, r);
      Kit.join = true;
      Kit.Pipe(GOLD, 1.5f, 2.0f, -2.6f, -8.1f, 10.4f, -5.9f, -12.0f, 9.4f, -7.4f, -18.4f, 5.6f, -6.6f, -24.0f, 1.6f,
          -3.6f, -26.0f, 0);
      Kit.join = false;
      Kit.Pipe(GOLD, 0.8f, 0.7f, 6.4f, -6.9f, 6.0f, 7.6f, -8.0f, 3.8f, 7.4f, -7.9f, 1.4f);
      Kit.Ball(STEEL, 7.2f, -7.9f, 0.6f, 0.9f, 1.3f, 1.3f);
      for (int i = 0; i < 3; i++) {
        Cyl(STEEL, 6.9f - i * 1.9f, -4.2f, 9.4f + i * 0.6f, 0.8f, 3.4f);
        Kit.Dot(LWHITE, 6.9f - i * 1.9f, -8.0f, 9.6f + i * 0.6f, 1, 1, 4, 0.8f);
      }
      float g = 1 + 0.22f * q.a;
      Kit.Push();
      Kit.Move(-4.4f, -26.0f, 0);
      Kit.TurnZ(82);
      Kit.Lathe(null, A(0, 2.0f, -3.4f, 2.6f * g, -6.4f, 3.7f * g, -8.6f, 5.4f * g, -10.0f, 7.9f * g, -10.4f,
          9.6f * g), delegate(float a, float h, float f) { return f < 0 ? Mat.Dim(Mat.Dim(GOLD)) : GOLD; }, true, 28,
          true);
      float[] w = new float[25 * 3];
      for (int i = 0; i < 25; i++) {
        float an = i * TAU / 24;
        w[3 * i] = 9.6f * g * C(an);
        w[3 * i + 1] = -10.4f;
        w[3 * i + 2] = 9.6f * g * S(an);
      }
      Kit.Pipe(GOLD, 0.6f, 0.6f, w);
      Kit.Pop();
    }).See(44, 6);
    // a note one can touch: n = colour, a = 1: with its eyes shut
    Add("bignote", 5, 17, 0, 0, delegate(Look q) {
      Mat m = GAY[q.n % 6];
      Kit.Push();
      Kit.Move(-1, -3.1f, 0);
      Kit.TurnZ(-16);
      Kit.Ball(m, 0, 0, 0, 4.6f, 3.2f, 2.8f);
      Kit.Pop();
      Kit.join = true;
      Kit.Tube(m, 2.9f, -3.6f, 0, 2.9f, -16.2f, 0, 0.85f, 0.85f, null, 8);
      Kit.Plate(m, -0.7f, 0.7f, A(2.9f, -16.8f, 4.6f, -14.6f, 6.9f, -12.8f, 7.4f, -10.2f, 6.6f, -7.8f, 6.0f, -10.2f,
          4.6f, -11.6f, 2.9f, -12.2f));
      Kit.join = false;
    }).See(90, 4).Up().Hop(0.3f);
    // a sock that has been looked for: n = colour
    Add("sock", 4, 7, -2, -6, delegate(Look q) {
      Mat a = GAY[q.n % 6];
      Pat p = delegate(float u, float h, float f) { return Fr(h * 0.36f + 0.1f) < 0.5f ? a : LWHITE; };
      Turned(null, -1.4f, 0, 0, p, true, true, -1.0f, 1.8f, -4.0f, 1.7f, -7.0f, 1.8f);
      Kit.join = true;
      Kit.Ball(a, 0.8f, -1.6f, 0, 3.0f, 1.6f, 1.8f);
      Kit.join = false;
      Kit.Ball(a, 2.9f, -1.6f, 0, 1.3f, 1.6f, 1.6f);
    }).Hop(0.15f);

    // ---------- an amplifier. a = how far the cloth in front of the loudspeaker is pushed out, n = where the big
    // knob points (0..10), b = 1: the lamp is on ----------
    Add("amp", 10.6f, 20, 0, -20, delegate(Look q) {
      Mat body = Mat.Steps("#15151C", "#1E1E28", "#292936", "#363647", "#4C4C62", "#7E7E98", 0);
      Kit.Box(body, -5.6f, -19, -9.6f, 5.0f, -0.8f, 9.6f);
      for (int i = -1; i < 2; i += 2) {
        Kit.Box(BLACK, -4.6f, -0.8f, i * 7.6f - 1, -2.6f, 0, i * 7.6f + 1);
        Kit.Box(BLACK, 2.0f, -0.8f, i * 7.6f - 1, 4.0f, 0, i * 7.6f + 1);
      }
      Kit.Box(null, 5.0f, -13.6f, -8.4f, 5.5f, -2.0f, 8.4f, delegate(float a, float b, float f) {
        return f != 2 ? LWHITE : Math.Abs(a) > 7.6f || b < -12.9f || b > -2.7f ? LWHITE
            : ((int)Math.Floor(a) + (int)Math.Floor(b) & 1) == 0 ? GRILLE : GRILLE2;
      });
      if (q.a > 0.02f)
        Kit.Ball(null, 5.2f, -7.8f, 0, 0.6f + 3.2f * q.a, 4.8f, 6.2f, delegate(float a, float b, float d) {
          return a < 0 ? null : ((int)Math.Floor(d * 6) + (int)Math.Floor(b * 5) & 1) == 0 ? GRILLE : GRILLE2;
        });
      Kit.Box(STEEL, 5.0f, -18.0f, -8.4f, 5.4f, -14.6f, 8.4f);
      Kit.Dot(q.b > 0.5f ? RAGE : BLACK, 5.5f, -16.3f, -7.2f, 2, 2, 3, 0.8f);
      for (int i = 0; i < 3; i++) Kit.Dot(INK, 5.5f, -16.3f, -4.4f + i * 2.6f, 1, 2, 3, 0.8f);
      Kit.Push();
      Kit.Move(5.4f, -16.3f, 5.4f);
      Kit.TurnY(90);
      Kit.TurnX(90);
      Kit.Lathe(INK, A(0, 1.9f, -0.9f, 1.7f), null, false, 14);
      Kit.Pop();
      float an = (-130 + 26 * q.n) * TAU / 360;
      Kit.Line(RAGE, 6.4f, -16.3f, 5.4f, 6.4f, -16.3f - 1.9f * C(an), 5.4f - 1.9f * S(an), 1, 3);
      Kit.Pipe(BLACK, 0.7f, 0.7f, 0, -19, -4, 0, -20.4f, -3, 0, -20.4f, 3, 0, -19, 4);
    }).See(32, 8).Up();
    // the plug, and the socket it belongs in: a = 1: it is in
    Add("plug", 3, 2.4f, -2.6f, -1.2f, delegate(Look q) {
      Kit.Tube(BLACK, -2.4f, -1.2f, 0, 0.8f, -1.2f, 0, 1.1f, 1.3f, null, 10);
      for (int i = -1; i < 2; i += 2) Kit.Box(STEEL, 0.8f, -1.5f, i * 0.8f - 0.3f, 3.2f, -0.9f, i * 0.8f + 0.3f);
    }).Hop(0.2f);
    Add("socket", 2.4f, 6, 0, 0, delegate(Look q) {
      Kit.Box(LWHITE, -1.2f, -6, -2.6f, 0.6f, 0, 2.6f);
      Kit.Dot(INK, 0.8f, -3.4f, -0.8f, 1, 2, 3, 0.8f);
      Kit.Dot(INK, 0.8f, -3.4f, 0.9f, 1, 2, 3, 0.8f);
    }).See(60, 6).Up();

    // a guitar with a cable, the same one he holds (P.prop "axe"), lying on the floor; a string that has wound itself
    // round him: a = how often (0..5), b = how much it trembles; a spring out of something that has been wound too
    // far
    Add("axe", 9, 9, 0, 0, delegate(Look q) {
      Kit.Move(0, -4.6f, 0);
      Axe(1);
    }).See(90, 6).Hop(0.12f);
    Add("coil", 11, 12, 0, 0, delegate(Look q) {
      int n = (int)(q.a * 12.8f);
      float sh = 0.9f * q.b * S(q.t * 70);
      V3 p0 = new V3(0, 0, 0);
      for (int i = 0; i <= n; i++) {
        float an = i * TAU / 16, ca = C(an), sa = S(an), x =
            6.3f * Math.Sign(ca) * (float)Math.Pow(Math.Abs(ca), 0.55), z =
            10.8f * Math.Sign(sa) * (float)Math.Pow(Math.Abs(sa), 0.55);
        V3 p = new V3(x + sh, (i <= 40 ? -4.8f - i * 0.125f : -13.8f - (i - 40) * 0.06f) + 0.3f * S(i * 1.9f), z);
        if (i > 0) Kit.Line(STEEL, p0.x, p0.y, p0.z, p.x, p.y, p.z, 1, i % 5 == 0 ? 5 : 4);
        p0 = p;
      }
    }).See(0, 4);
    Add("spiral", 2.6f, 7, 0, -3.5f, delegate(Look q) {
      V3 p0 = new V3(0, 0, 0);
      for (int i = 0; i <= 40; i++) {
        float an = i * TAU / 10;
        V3 p = new V3(2.3f * C(an), -i * 0.17f, 2.3f * S(an));
        if (i > 0) Kit.Tube(STEEL, p0.x, p0.y, p0.z, p.x, p.y, p.z, 0.5f, 0.5f, null, 5);
        p0 = p;
      }
    }).See(90, 10).Hop(0.55f);

    // ---------- one of the coloured blocks: n = colour, a = 1: it lights up ----------
    Add("cube", 4.75f, 9.5f, 0, 0, delegate(Look q) {
      Mat m = q.a > 0.5f ? LIGHT : TET[q.n % 7], d = q.a > 0.5f ? LIGHT : Mat.Dim(m);
      Kit.Box(null, -4.75f, -9.5f, -4.75f, 4.75f, 0, 4.75f, delegate(float a, float b, float f) {
        if (f >= 4) return m;
        return Math.Abs(a) > 3.5f || Math.Abs(b + 4.75f) > 3.5f ? d : m;
      });
      if (q.a <= 0.5f) {
        Kit.Dot(LIGHT, -2.4f, -7.4f, 4.8f, 2, 1, 3, 0.8f);
        Kit.Dot(LIGHT, -2.9f, -6.4f, 4.8f, 1, 1, 3, 0.8f);
      }
    }).See(90, 0).Hop(0);

    // ---------- a small robot made of tin. a = how far it has walked (1 = two steps), b = how high its arms are
    // (0..2.4), c = where its head looks (degrees), d = its eyes: 0 open, 1 happy, 2 shut, 3 wild, n = how far its
    // key is turned while they are shut ----------
    Add("tinbot", 5, 17, 0, -7, delegate(Look q) {
      float w = q.a * TAU;
      for (int i = -1; i < 2; i += 2) {
        float sw = 1.7f * S(w) * i, up = Math.Max(0, 1.3f * C(w) * i) * Math.Min(1, Math.Abs(S(w)) * 3 +
            (Fr(q.a * 2) > 0.02f ? 0.3f : 0));
        Kit.Box(IRON, sw - 1.7f, -1.7f - up, i * 2.4f - 1.4f, sw + 2.3f, -up, i * 2.4f + 1.4f);
        Kit.Tube(STEEL, sw * 0.8f, -1.6f - up, i * 2.4f, 0, -4.2f, i * 2.4f, 0.8f, 0.8f, null, 8);
      }
      Kit.Box(null, -3.0f, -9.8f, -4.0f, 3.0f, -3.8f, 4.0f, delegate(float a, float b, float f) {
        return f == 2 && b > -8.4f && b < -5.2f && Math.Abs(a) < 2.6f ? IRON : TIN;
      });
      Kit.Dot(RAGE, 3.1f, -7.6f, 1.4f, 1, 1, 3, 0.9f);
      Kit.Dot(FLAME2, 3.1f, -7.6f, 0, 1, 1, 3, 0.9f);
      Kit.Dot(LED, 3.1f, -7.6f, -1.4f, 1, 1, 3, 0.9f);
      Kit.Dot(LIGHT, 3.1f, -6.0f, 0, 3, 1, 3, 0.9f);
      for (int i = -1; i < 2; i += 2) {
        float an = q.b, x1 = 3.6f * S(an), y1 = -8.6f + 3.6f * C(an);
        Kit.Tube(STEEL, 0, -8.6f, i * 4.2f, x1, y1, i * 5.6f, 0.8f, 0.7f, null, 8);
        Kit.Ball(RED, x1 * 1.12f, y1 + 0.2f * C(an), i * 5.7f, 1.25f);
      }
      Kit.Push();
      Kit.Move(-3.0f, -7, 0);
      Kit.TurnX((int)(q.d + 0.5f) == 2 ? q.n : q.t * 140);
      Kit.Tube(GOLD, 0, 0, 0, -3.0f, 0, 0, 0.6f, 0.6f, null, 6);
      for (int i = -1; i < 2; i += 2) Kit.Ball(GOLD, -3.6f, i * 1.9f, 0, 0.7f, 1.8f, 1.2f);
      Kit.Pop();
      Cyl(STEEL, 0, -9.7f, 0, 1.3f, 1.0f);
      Kit.Push();
      Kit.Move(0, -10.6f, 0);
      Kit.TurnY(-q.c);
      Kit.Box(TIN, -2.8f, -5.2f, -3.7f, 2.8f, 0, 3.7f);
      int ey = (int)(q.d + 0.5f);
      for (int i = -1; i < 2; i += 2) {
        if (ey == 2) Kit.Dot(INK, 2.9f, -2.8f, i * 1.7f, 2, 1, 3, 0.9f);
        else if (ey == 1) {
          Kit.Dot(LED, 2.9f, -3.4f, i * 1.7f, 2, 1, 3, 0.9f);
          Kit.Dot(LED, 2.9f, -2.6f, i * 2.4f, 1, 1, 3, 0.9f);
        } else Kit.Dot(ey == 3 ? RAGE : LED, 2.9f, -3.1f, i * 1.7f, 2, 2, 3, 0.9f);
      }
      Kit.Dot(INK, 2.9f, -1.0f, 0, 3, 1, 3, 0.9f);
      for (int i = -1; i < 2; i += 2) Kit.Ball(STEEL, 0, -2.8f, i * 3.9f, 1.0f, 1.2f, 0.7f);
      Kit.Tube(STEEL, 0, -5.2f, 0, 0, -8.0f, 0, 0.35f, 0.35f, null, 6);
      Kit.Ball(Fr(q.t * 1.3f) < 0.5f ? RAGE : LRED, 0, -8.6f, 0, 1.1f);
      Kit.Pop();
    }).See(32, 6).Up().Hop(0.15f);

    // ---------- a firework rocket in its bottle: n = colour, a = 1: it is gone, b = how much of the fuse has burnt ----------
    Add("fwork", 3, 19, 0, 0, delegate(Look q) {
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) { return h < -2.0f && h > -4.6f ? LABEL : BOTTLE; },
          true, false, 0, 2.5f, -5.0f, 2.6f, -7.0f, 1.2f, -9.4f, 1.0f, -9.6f, 1.3f);
      if (q.a < 0.5f) {
        Kit.Push();
        Kit.Move(0, -7.6f, 0);
        Rocket1(q.n, q.b);
        Kit.Pop();
      }
    }).See(90, 8).Up().Hop(0.2f);
    Add("fwrock", 2, 12, 0, -4, delegate(Look q) { Rocket1(q.n, 1); }).See(90, 8);

    // a stick that throws sparks: a = how much of it has burnt (0..1), b = 1: it is alight. In his paw c, d = where
    // its tip is (picture pixels from his hip)
    Add("sparkler", 6, 17, 0, -1.6f, delegate(Look q) {
      float top = -15.4f + 8.4f * q.a;
      Kit.Tube(STEEL, 0, 0, 0, 0, -15.4f, 0, 0.45f, 0.45f, null, 6);
      if (top < -7.0f) Kit.Tube(IRON, 0, -6.6f, 0, 0, top, 0, 0.8f, 0.8f, null, 6);
      if (q.held) {
        V3 p = Kit.At(0, top, 0);
        q.c = p.x;
        q.d = p.y;
      }
      if (q.b < 0.5f) return;
      int f = (int)(q.t * 16);
      Kit.Ball(LIGHT, 0, top, 0, 1.3f);
      for (int i = 0; i < 13; i++) {
        float an = Hash(f, i) * TAU, r = 1.8f + 4.8f * Hash(i, f + 7);
        Kit.Dot(i % 3 == 0 ? LIGHT : i % 3 == 1 ? FLAME2 : FLAME, r * C(an), top + r * S(an), 0.6f, 1, 1, 3, 1);
      }
      for (int i = 0; i < 4; i++) {
        float an = Hash(f + 3, i) * TAU;
        Kit.Line(FLAME2, 1.6f * C(an), top + 1.6f * S(an), 0.4f, 4.4f * C(an), top + 4.4f * S(an), 0.4f, 1, 3);
      }
    }).See(90, 0).Hop(0.2f);
    // a clock that counts down: n = the number on it, -1 = it is happy, -2 = nothing; a = where its hammer is
    // (-1..1). It always looks at us, and it never leans: that would break its numbers
    Add("alarm", 10.6f, 19, 0, 0, delegate(Look q) {
      Kit.Facing(1);
      Kit.Whole();
      for (int i = -1; i < 2; i += 2) {
        Kit.Tube(IRON, i * 6.4f, -2.6f, 0, i * 8.2f, -0.6f, 0.6f, 1.1f, 1.1f, null, 8);
        Kit.Tube(IRON, i * 5.4f, -14.6f, 0, i * 5.4f, -16.0f, 0, 0.8f, 0.8f, null, 8);
        Kit.Ball(null, i * 5.4f, -16.0f, 0, 3.7f, 3.0f, 3.4f, delegate(float a, float b, float d) {
          return b > 0.12f ? null : GOLD;
        });
        Kit.Ball(GOLD, i * 5.4f, -18.9f, 0, 0.8f);
      }
      Kit.Tube(STEEL, 0, -14.6f, 0, q.a * 1.7f, -17.4f, 0, 0.5f, 0.5f, null, 6);
      Kit.Ball(IRON, q.a * 1.7f, -17.8f, 0, 1.2f, 1.0f, 1.0f);
      Kit.Box(LRED, -10.6f, -13.6f, -3.6f, 10.6f, -2.2f, 3.2f);
      Kit.Box(LRED, -9.4f, -14.8f, -3.2f, 9.4f, -1.2f, 2.8f);
      string t = q.n >= 0 ? q.n.ToString() : "";
      char ink = q.n >= 0 && q.n <= 3 ? 'x' : 'y';
      char[][] r = new char[11][];
      for (int y = 0; y < 11; y++) {
        r[y] = new char[17];
        for (int x = 0; x < 17; x++) r[y][x] = y == 0 || y == 10 || x == 0 || x == 16 ? 'W' : 'k';
      }
      int w = t.Length * 6 - 1, at = (17 - w) / 2;
      foreach (char c in t) {
        string g = NUM[c - '0'];
        for (int i = 0; i < 35; i++) if (g[i] == '#') r[2 + i / 5][at + i % 5] = ink;
        at += 6;
      }
      if (q.n == -1) {
        string g = "#.....##.....#..............#.....#.#####.";
        for (int i = 0; i < 42; i++) if (g[i] == '#') r[2 + i / 7][5 + i % 7] = 'e';
      }
      string[] s = new string[11];
      for (int y = 0; y < 11; y++) s[y] = new string(r[y]);
      Kit.Move(0, -2.0f, 3.6f);
      Kit.Card(string.Join("/", s), 0.6f, 0.45f);
    }).See(90, 0).Up().Hop(0.3f);
    // the big one: a = 1: fire comes out of it, b = how much of the fuse has burnt
    Add("fwbig", 6.6f, 31, 0, 0, delegate(Look q) {
      for (int i = 0; i < 3; i++) {
        Kit.Push();
        Kit.TurnY(120 * i + 20);
        Kit.Plate(LBLUE, -0.55f, 0.55f, A(2.6f, -10.4f, 6.8f, -3.6f, 6.8f, 0, 2.6f, -2.8f));
        Kit.Pop();
      }
      if (q.a > 0.5f) {
        Kit.Push();
        Kit.Move(0, -2.0f, 0);
        Kit.TurnZ(180);
        Fire(9 + 1.5f * S(q.t * 41), 2.6f, q.t);
        Kit.Pop();
      }
      Kit.Lathe(IRON, A(-1.4f, 1.9f, -3.2f, 2.6f), null, false, 18);
      Kit.Lathe(null, A(-3.0f, 3.5f, -21.0f, 3.5f), delegate(float a, float h, float f) {
        return h < -18.4f || h > -4.6f ? LYELLOW : Fr(h * 0.13f + a) < 0.5f ? LRED : LWHITE;
      }, false, 26);
      Kit.Lathe(LRED, A(-21.0f, 4.3f, -21.8f, 4.3f, -26.0f, 2.6f, -30.6f, 0.2f), null, true, 26);
      Kit.Ball(LYELLOW, 0, -30.8f, 0, 0.9f);
      if (q.a < 0.5f && q.b < 1) {
        float l = 1 - q.b;
        Kit.Pipe(LWHITE, 0.4f, 0.4f, 1.6f, -2.4f, 1.6f, 1.6f + 2.4f * l, -2.4f + 1.6f * l, 2.2f, 1.6f + 5.0f * l,
            -2.4f + 2.0f * l, 2.6f);
      }
    }).See(66, 5).Up().Hop(0.1f);
    // one that comes back: a = how far its parachute is open
    Add("fwdown", 8, 13, 0, 0, delegate(Look q) {
      Rocket1(q.n, 1);
      if (q.a < 0.05f) return;
      float o = q.a, r = 9.4f * o, y = -14 - 12.5f * o;
      Kit.Cloth(null, 24, 6, delegate(float a, float b) {
        float an = a * TAU, rr = r * S(b * 1.5f), sc = b > 0.95f ? 0.5f * Math.Abs(S(an * 4)) : 0;
        return new V3(rr * C(an), y + 6.4f * o * (1 - C(b * 1.5f)) - sc, rr * S(an));
      }, delegate(float a, float b, float f) {
        return ((int)(a * 8) & 1) == 0 ? f > 0 ? LWHITE : Mat.Dim(LWHITE) : f > 0 ? LRED : Mat.Dim(LRED);
      });
      for (int i = 0; i < 6; i++) {
        float an = i * TAU / 6 + 0.3f;
        Kit.Line(LWHITE, 0, -12.6f, 0, r * 0.98f * C(an), y + 6.0f * o, r * 0.98f * S(an), 1, 3);
      }
    }).See(90, 8);

    // ---------- the two rings. What goes into one comes out of the other. n = 0 blue, 1 orange, a = how far it is
    // open (0..1). "gate" stands, "gatef" lies ----------
    Add("gate", 6, 25, 0, 0, delegate(Look q) {
      Kit.Move(0, -12.4f, 0);
      Kit.TurnZ(90);
      GateRing(q, 11.8f);
    }).See(58, 0);
    Add("gatef", 12, 1, 0, 0, delegate(Look q) { GateRing(q, 11.8f); }).See(90, 15);

    // ---------- a swing for one: a = where the seat is (degrees), b = 1: nobody is on it (then the rope is straight) ----------
    Add("swing", 15, 44, 0, 0, delegate(Look q) {
      for (int i = -1; i < 2; i += 2) {
        float z = i * 9.0f;
        Kit.Tube(LRED, -13, 0, z * 1.15f, 0, -42, z, 1.1f, 1.0f, null, 10);
        Kit.Tube(LRED, 13, 0, z * 1.15f, 0, -42, z, 1.1f, 1.0f, null, 10);
        Kit.Tube(LWHITE, -6.3f, -21.5f, z * 1.08f, 6.3f, -21.5f, z * 1.08f, 0.6f, 0.6f, null, 8);
        Kit.Ball(LYELLOW, 0, -42.4f, z, 1.7f);
      }
      Kit.Tube(LBLUE, 0, -42, -10.6f, 0, -42, 10.6f, 1.2f, 1.2f, null, 10);
      Kit.Push();
      Kit.Move(0, -42, 0);
      Kit.TurnZ(-q.a);
      for (int i = -1; i < 2; i += 2) {
        Kit.Ball(STEEL, 0, 0, i * 6.4f, 1.6f, 1.6f, 0.7f);
        Kit.Rope(ROPE, 0, 0, i * 6.4f, 0, 34.0f, i * 6.4f, 1);
      }
      Kit.Box(WOOD, -3.2f, 34.0f, -7.6f, 3.2f, 35.2f, 7.6f);
      Kit.Pop();
    }).See(80, 6);

    // ---------- the conjuror's cabinet: the upper half with a window for the face, the lower one with holes for the
    // feet. a = how far the little door is open ----------
    Add("zigtop", 11.5f, 14, 0, 0, delegate(Look q) {
      Cabinet(-14, 0, 5.4f, -10.6f, -2.6f, 8.4f, q);
      Kit.Box(GOLD, -7.4f, -15.0f, -12.0f, 7.4f, -14.0f, 12.0f);
      Kit.Ball(GOLD, 0, -15.8f, 0, 1.4f);
    }).See(16, 6);
    Add("ziglow", 11.5f, 8, 0, 0, delegate(Look q) {
      Cabinet(-8, -2.4f, 0, 0, 0, 0, q);
      Kit.Dot(GOLD, 7.4f, -5.2f, -8.0f, 1, 1, 4, 0.9f);
      for (int i = 0; i < 3; i++) Star5(GOLD, 7.4f, -5.2f, -5 + 5 * i);
      float w = q.b * TAU;
      for (int i = 0; i < 4; i++) {
        float z = -7.2f + 4.8f * i, ph = w + (i % 2 == 0 ? 0 : 3.14159f), up = Math.Max(0, S(ph)) * 1.5f, sw =
            1.4f * C(ph);
        if (w == 0) up = sw = 0;
        Kit.Box(CLAWD, sw - 1.6f, -2.6f, z - 1.5f, sw + 1.6f, -up, z + 1.5f);
      }
    }).See(16, 6);

    // ---------- the paper donkey on its balloons: a = how battered it is (0..1), n = how many of the five balloons
    // are left (counted from the back: 0 = all, 5 = none), b = 1: it has eyes that see something ----------
    Add("pony", 14, 26, 0, 0, delegate(Look q) {
      Mat[] f1 = { LRED, LYELLOW, LGREEN, LBLUE, LPURPLE, LORANGE };
      Pat fr = delegate(float a, float b, float f) {
        if (q.a > 0.3f && f == 0 && Math.Abs(a + 2) + Math.Abs(b + 11) * 0.8f < 2.6f * q.a) return INK;
        float z = b * 0.72f + (Fr(a * 0.5f) < 0.5f ? 0.22f : 0);
        int i = (int)Math.Floor(z);
        return f1[((i % 6) + 6) % 6];
      };
      for (int i = -1; i < 2; i += 2)
        for (int j = -1; j < 2; j += 2)
          Kit.Box(null, i * 5.6f - 1.4f, -7.2f, j * 2.5f - 1.2f, i * 5.6f + 1.4f, 0, j * 2.5f + 1.2f, fr);
      Kit.Box(null, -7.4f, -15.0f, -4, 7.4f, -7, 4, fr);
      Kit.Push();
      Kit.Move(6.4f, -13.4f, 0);
      Kit.TurnZ(34);
      Kit.Box(null, -2.2f, -9.4f, -2.4f, 2.2f, 1, 2.4f, fr);
      for (int i = 0; i < 5; i++) Kit.Box(LPURPLE, -3.6f, -9.6f + i * 2, -0.9f, -2.0f, -8.2f + i * 2, 0.9f);
      Kit.Pop();
      Kit.Push();
      Kit.Move(12.0f, -20.6f, 0);
      Kit.TurnZ(16);
      Kit.Box(null, -3.6f, -3.0f, -2.7f, 5.0f, 2.8f, 2.7f, fr);
      Kit.Box(LWHITE, 3.6f, -1.6f, -2.8f, 5.4f, 2.9f, 2.8f);
      for (int i = -1; i < 2; i += 2) {
        Kit.Plate(LRED, i * 1.8f - 0.5f, i * 1.8f + 0.5f, A(-2.6f, -2.6f, -3.8f, -8.4f, -1.2f, -6.6f, -0.4f, -2.8f));
        Kit.Dot(q.b > 0.5f ? LIGHT : INK, 0.8f, -0.8f, i * 2.8f, 2, 2, 3, 0.8f);
        if (q.b > 0.5f) Kit.Dot(INK, 1.4f, -0.4f, i * 2.8f, 1, 1, 3, 1.2f);
        Kit.Dot(INK, 4.6f, 0.6f, i * 2.9f, 1, 1, 3, 0.8f);
      }
      Kit.Pop();
      for (int i = -1; i < 2; i++)
        Kit.Line(i == 0 ? LYELLOW : LGREEN, -7.4f, -14, i * 0.6f, -11.0f + i * 0.8f, -9.0f + i + 0.8f * S(q.t * 3),
            i, 1, 3);
      for (int i = q.n; i < 5; i++) {
        float bx = -8.5f + 4.3f * i + 0.8f * S(q.t * 1.3f + i), by = -38 - 5.5f * (i % 2) - 3 * S(i * 0.8f) +
            0.6f * S(q.t * 1.9f + i * 2), z = (i % 3 - 1) * 3.0f;
        Kit.Line(LWHITE, 0, -15, 0, bx, by + 5.4f, z, 1, 3);
        Kit.Ball(f1[(i * 2 + 1) % 6], bx, by, z, 4.7f, 5.5f, 4.7f);
        Kit.Ball(f1[(i * 2 + 1) % 6], bx, by + 5.6f, z, 0.9f);
        Kit.Dot(LIGHT, bx - 1.8f, by - 2.4f, z + 4.4f, 1, 2, 3, 0.8f);
      }
    }).See(76, 6).Up().Hop(0.2f);
    // the coloured stick for it, and what is inside: sweets in paper, n = colour
    Add("bat", 1.2f, 17, 0, -2.4f, delegate(Look q) {
      Kit.Tube(null, 0, 0, 0, 0, -17, 0, 0.9f, 1.3f, delegate(float a, float h, float f) {
        return Fr(h * 0.22f + a) < 0.34f ? LRED : Fr(h * 0.22f + a) < 0.67f ? LWHITE : LYELLOW;
      }, 10);
    });
    Add("sweet", 3, 3, 0, -1.5f, delegate(Look q) {
      Mat m = GAY[q.n % 6];
      Kit.Ball(m, 0, -1.5f, 0, 1.8f, 1.5f, 1.5f);
      Kit.join = true;
      for (int i = -1; i < 2; i += 2)
        Kit.Plate(m, -0.5f, 0.5f, A(i * 1.3f, -1.5f, i * 3.4f, -2.9f, i * 2.8f, -1.5f, i * 3.4f, -0.1f));
      Kit.join = false;
      Kit.Dot(LIGHT, -0.4f, -2.1f, 1.4f, 1, 1, 3, 0.8f);
    }).Flat().Hop(0.25f);
    // an iron weight, so that it does not fly away: a = how long the cord above it is
    Add("ballast", 3.4f, 6, 0, -5, delegate(Look q) {
      Turned(IRON, 0, 0, 0, null, false, false, 0, 3.2f, -4.0f, 3.0f, -4.6f, 1.6f, -5.0f, 1.4f);
      Hoop(STEEL, 0, -5.8f, 0, 1.2f, 0.45f, 10);
      if (q.a > 0) Kit.Line(LWHITE, 0, -6.8f, 0, q.b, -6.8f - q.a, 0, 1, 3);
    }).Up().Hop(0.1f);
  }
  // the numbers, five wide and seven high: on the clock, and written in the sky
  public static readonly string[] NUM =
      { ".###.#...##...##...##...##...#.###.", "..#...##....#....#....#....#...###.",
      ".###.#...#....#...#...#...#...#####", ".###.#...#....#..##.....##...#.###.",
      "...#...##..#.#.#..#.#####...#....#.", "######....####.....#....##...#.###.",
      ".###.#....#....####.#...##...#.###.", "#####....#...#...#....#....#....#..",
      ".###.#...##...#.###.#...##...#.###.", ".###.#...##...#.####....#....#.###." };
  static float[] Cat(float[] a, float[] b) {
    float[] r = new float[a.Length + b.Length];
    a.CopyTo(r, 0);
    b.CopyTo(r, a.Length);
    return r;
  }
  // without its tip, the other way round
  static float[] Rest(float[] p) {
    float[] r = new float[p.Length - 2];
    Array.Copy(p, 2, r, 0, r.Length);
    float[] o = new float[r.Length];
    for (int i = 0; i < r.Length / 2; i++) {
      o[2 * i] = r[r.Length - 2 - 2 * i];
      o[2 * i + 1] = r[r.Length - 1 - 2 * i];
    }
    return o;
  }
  static void Rocket1(int n, float burnt) {
    Mat m = GAY[n % 6];
    Kit.Tube(PINE, 0, 0, 0, 0, -7, 0, 0.45f, 0.45f, null, 6);
    Kit.Push();
    Kit.Move(0, -4.4f, 0);
    Kit.Lathe(null, A(0, 1.5f, -5.4f, 1.5f), delegate(float a, float h, float f) {
      return Fr(h * 0.36f + a) < 0.5f ? m : LWHITE;
    }, false, 14);
    Kit.Lathe(m, A(-5.4f, 2.0f, -8.2f, 0.1f), null, false, 14);
    Kit.Pop();
    if (burnt < 1)
      Kit.Line(LWHITE, 0.9f, -4.4f, 0.6f, 0.9f + 1.6f * (1 - burnt), -4.4f + 2.2f * (1 - burnt), 0.6f, 1, 3);
  }
  // the guitar with the sharp corners: its neck points along +x. w = how thick
  public static void Axe(float w) {
    Mat a = M("#E5383B", 1), b = LWHITE, k = INK, n = M("#5A3A22");
    Kit.join = true;
    for (int i = -1; i < 2; i += 2)
      Kit.Plate(a, -1.0f * w, 1.0f * w, A(3.4f, i * 1.7f, 3.4f, -i * 0.4f, -2.2f, -i * 0.2f, -7.6f, i * 3.4f, -6.0f,
          i * 5.8f));
    Kit.join = false;
    for (int sd = -1; sd < 2; sd += 2) {
      float z = sd * 1.15f * w;
      Kit.Dot(k, 1.0f, 0, z, 2, 3, 3, 0.5f);
      Kit.Dot(b, -1.0f, 0, z, 1, 3, 3, 0.5f);
      Kit.Dot(b, -4.2f, 3.0f, z, 2, 1, 4, 0.5f);
      Kit.Dot(b, -4.2f, -3.0f, z, 2, 1, 4, 0.5f);
    }
    Kit.Box(n, 3.2f, -0.9f, -0.6f, 12.4f, 0.9f, 0.7f);
    for (int i = 0; i < 3; i++)
      for (int sd = -1; sd < 2; sd += 2) Kit.Dot(b, 5.2f + i * 2.6f, 0, sd * 0.8f, 1, 1, 3, 0.7f);
    Kit.Line(b, -4.6f, 0, 1.3f * w, 3.0f, 0, 1.3f * w, 1, 3, 1.2f);
    Kit.Plate(a, -0.7f, 0.7f, A(12.2f, -1.0f, 15.6f, -2.2f, 14.8f, 0, 15.6f, 2.2f, 12.2f, 1.0f));
  }
  // round, lying flat, radius R: a bright rim, and inside something that turns
  static void GateRing(Look q, float R) {
    float r = R * Cl(q.a, 0, 1.15f);
    if (r < 0.6f) return;
    Mat a = q.n == 0 ? GATE1 : GATE2, b = q.n == 0 ? GATE3 : GATE4, deep = q.n == 0 ? Mat.Glow("#12305E")
        : Mat.Glow("#5E2A12"), mid = q.n == 0 ? Mat.Glow("#1F5FA8") : Mat.Glow("#B05A1C");
    float t = q.t * 1.6f;
    Kit.Push();
    Kit.TurnX(90);
    float[] p = new float[56];
    for (int i = 0; i < 28; i++) {
      p[2 * i] = r * C(i * TAU / 28);
      p[2 * i + 1] = r * S(i * TAU / 28);
    }
    Kit.wall = deep;
    Kit.Plate(null, delegate(float x, float y, float f) {
      float d = (float)Math.Sqrt(x * x + y * y) / R, an = (float)Math.Atan2(y, x) / TAU;
      return Fr(an * 3 + d * 1.9f - t) < 0.3f ? mid : deep;
    }, -0.2f, 0.2f, p);
    Kit.wall = null;
    Kit.Pop();
    float[] w = new float[29 * 3];
    for (int i = 0; i < 29; i++) {
      float an = i * TAU / 28;
      w[3 * i] = r * C(an);
      w[3 * i + 2] = r * S(an);
    }
    Kit.Pipe(a, 0.85f, 0.85f, w);
    for (int i = 0; i < 4; i++) {
      float an = i * TAU / 4 + t * 2.4f;
      Kit.Dot(b, r * C(an), 0, r * S(an), 2, 1, 3, 1.2f);
    }
  }
  static void Star5(Mat m, float x, float y, float z) {
    Kit.Dot(m, x, y, z, 3, 1, 3, 0.9f);
    Kit.Dot(m, x, y - 1, z, 1, 1, 3, 0.9f);
    Kit.Dot(m, x, y + 1, z, 1, 1, 3, 0.9f);
  }
  // a box from y0 to y1, open in front from w0 to w1, half as wide as ww (0 = no window): you see into it
  static void Cabinet(float y0, float y1, float lip, float w0, float w1, float ww, Look q) {
    const float X = 7.0f, W = 11.2f;
    Pat side = delegate(float a, float b, float f) { return Fr(a * 0.25f) < 0.25f ? VELVET2 : VELVET; };
    if (ww <= 0) {
      Kit.Box(null, -X, y0, -W, X, y1, W, side);
      Kit.Box(GOLD, -X - 0.4f, y0, -W - 0.4f, X + 0.4f, y0 + 1.0f, W + 0.4f);
      return;
    }
    Kit.Box(NIGHT, -X, y0, -W, -X + 0.8f, y1, W);
    Kit.Box(VELVET, -X, y0, -W, X, y1, -W + 1);
    Kit.Box(VELVET, -X, y0, W - 1, X, y1, W);
    Kit.Box(VELVET, -X, y0, -W, X, y0 + 1, W);
    Kit.Box(VELVET, -X, y1 - 0.6f, -W, X, y1, W);
    Kit.Box(null, X - 0.8f, y0, -W, X, y1, W, delegate(float a, float b, float f) {
      return f == 2 && Math.Abs(a) < ww && b > w0 && b < w1 ? null : f == 2 && Math.Abs(a) < ww + 1.2f
          && b > w0 - 1.2f && b < w1 + 1.2f ? GOLD : f == 3 && Math.Abs(a) < ww && b > w0 && b < w1 ? null
          : Fr(a * 0.25f) < 0.25f ? VELVET2 : VELVET;
    });
  }
}
static partial class Things {
  static partial void Prop3(string p, float feet) {
    if (p == "axe") {
      Kit.Move(7.0f, -2.8f, 0);
      Kit.TurnY(90);
      Kit.TurnZ(-24);
      Kit.Move(-0.6f, 0, 0);
      Props.Axe(1);
    }
  }
}
