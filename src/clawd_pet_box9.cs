// Clawd the desktop pet: the prop box, ninth shelf: the small things the third batch of stories needs besides (clawd_pet_solo3.cs and
// after it). 0,0,0 = the middle of its foot, x = forward, y = down, z = towards you when it faces right; about one picture pixel each.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Props {
  static readonly Mat SAND2 = M("#B98D4E"), SAND3 = M("#D9B06A"), SYRUP =
      Mat.Steps("#5A2A10", "#7A3A16", "#9C5220", "#C06C2C", "#E09A50", "#FFE2B0", 2), ROASTED = M("#B9702E"), CHAR =
      M("#4A3226"), LABEL = M("#F7EBCF"), CHOC = M("#6B4226"), CHOC2 = M("#8A5A36"), POT = M("#4C8DFF", 1);
  // the digits, 3 wide and 5 high, row by row (the 1 is only one wide)
  static readonly string[] DIGIT = { "111101101101111", "11111", "111001111100111", "111001111001111",
      "101101111001001", "111100111001111", "111100111101111", "111001001001001", "111101111101111",
      "111101111001111" };
  static partial void Box9() {
    // ---------- a sand castle. a = how far he has got (0..1): the mound, a tower to each side, the wall, the big tower, the flag ----------
    Add("castle", 9, 17, 0, 0, delegate(Look q) {
      Kit.Lathe(SAND, A(0, 9.2f, -1.2f, 8.4f, -2.2f, 6.6f), null, true, 26);
      for (int i = 0; i < 3; i++) {
        float k = Ez(Cl(q.a * 4 - i, 0, 1));
        if (k <= 0) continue;
        float x = i == 0 ? -5.4f : i == 1 ? 5.4f : 0, r = i == 2 ? 3.0f : 2.1f, h = (i == 2 ? 8.6f : 5.4f) * k, y =
            -1.6f - h;
        Cyl(SAND, x, -1.4f, 0, r, h + 0.2f);
        Cyl(SAND3, x, y, 0, r + 0.6f, 1.0f);
        if (k > 0.8f)
          for (int j = 0; j < 4; j++) {
            float an = j * TAU / 4 + 0.785f, cx = x + r * 0.95f * C(an), cz = r * 0.95f * S(an);
            Kit.Box(SAND, cx - 0.7f, y - 2.1f, cz - 0.7f, cx + 0.7f, y - 0.9f, cz + 0.7f);
          }
        if (k > 0.6f) Kit.Dot(SAND2, x, -1.6f - h * 0.62f, r, 1, 2, 3, 0.8f);
      }
      float w = Ez(Cl(q.a * 4 - 1.5f, 0, 1));
      if (w > 0) {
        Kit.Box(SAND, -5.4f, -1.6f - 3.4f * w, -1.0f, 5.4f, -1.4f, 1.0f);
        if (w > 0.7f) { Kit.Dot(SAND2, 0, -2.8f, 3.0f, 2, 3, 2, 0.8f); }
      }
      float f = Cl(q.a * 4 - 3, 0, 1);
      if (f > 0) {
        float top = -12.2f;
        Kit.Tube(OAK, 0, top, 0, 0, top - 5.2f * f, 0, 0.4f, 0.4f, null, 6);
        if (f > 0.5f)
          Kit.Cloth(RED, 5, 3, delegate(float a, float b) {
            return new V3(0.3f + 4.4f * a, top - 5.0f + 2.6f * b, 0.5f * S(q.t * 7 - a * 5) * a);
          });
      }
    }).See(90, 12).Up();

    // ---------- a score, held up: n = 0..10. In his paw it always looks at us, like the page of his list ----------
    Add("score", 0.7f, 13, 0, -0.8f, delegate(Look q) {
      if (q.held) {
        Kit.Facing(1);
        Kit.Whole();
      } else Kit.Facing(1);
      Kit.Tube(OAK, 0, 0, 0, 0, -5.0f, 0, 0.7f, 0.7f, null, 8);
      string t = q.n.ToString();
      int w = -1;
      foreach (char c in t) w += (c == '1' ? 1 : 3) + 1;
      char[][] r = new char[9][];
      for (int y = 0; y < 9; y++) {
        r[y] = new char[9];
        for (int x = 0; x < 9; x++) r[y][x] = y == 0 || y == 8 || x == 0 || x == 8 ? 'r' : 'w';
      }
      int at = (9 - w) / 2;
      foreach (char c in t) {
        int cw = c == '1' ? 1 : 3;
        string g = DIGIT[c - '0'];
        for (int i = 0; i < g.Length; i++) if (g[i] == '1') r[2 + i / cw][at + i % cw] = 'k';
        at += cw + 1;
      }
      string[] s = new string[9];
      for (int y = 0; y < 9; y++) s[y] = new string(r[y]);
      Kit.Move(0, -3.6f, 0);
      Kit.Card(string.Join("/", s), 0.5f, 0.45f);
    }).See(0, 6);

    // ---------- a bowl of batter with the spoon in it: a = how full ----------
    Add("batter", 5, 6, 0, -2.4f, delegate(Look q) {
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) {
        return f < 0 ? LWHITE : h < -3.6f && h > -4.6f ? LWHITE : LBLUE;
      }, true, true, 0, 2.6f, -0.6f, 2.8f, -2.2f, 4.2f, -5.4f, 5.0f);
      if (q.a > 0.02f) {
        float y = -0.8f - 3.8f * q.a, r = 2.8f + 1.8f * q.a;
        Kit.Lathe(CAKE3, A(y + 0.3f, r, y, r), null, false, 20);
      }
      Kit.Tube(PINE, -0.6f, -2.0f, -0.8f, -3.6f, -8.2f, -1.6f, 0.6f, 0.75f, null, 8);
    }).See(90, 20).Up().Hop(0.2f);
    // syrup, and what it looks like on top of a pancake: a = how far it has run down the sides
    Add("syrup", 2.4f, 10, 0, -4.4f, delegate(Look q) {
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) { return h > -4.6f && h < -1.4f ? LABEL : SYRUP; },
          true, false, 0, 2.4f, -0.5f, 2.7f, -5.0f, 2.7f, -6.6f, 1.6f, -8.2f, 1.1f);
      Cyl(LRED, 0, -8.0f, 0, 1.5f, 1.7f);
      Kit.Dot(LRED, 0, -3.0f, 2.8f, 2, 1, 3, 0.8f);
    }).See(90, 8).Up().Hop(0.3f);
    Add("coat", 5.6f, 1, 0, 0, delegate(Look q) {
      float r = 2.0f + 3.3f * Cl(q.a * 2, 0, 1);
      Kit.Lathe(SYRUP, A(0.5f, r, -0.5f, r - 0.3f, -0.9f, r - 1.6f, -1.0f, 0.2f), null, true, 24);
      float d = Cl(q.a * 2 - 1, 0, 1);
      Kit.join = true;
      if (d > 0)
        for (int i = 0; i < 6; i++) {
          float an = i * TAU / 6 + 0.5f, l = (2.4f + 3.6f * Hash(i, 5)) * d;
          Kit.Tube(SYRUP, 5.2f * C(an), 0, 5.2f * S(an), 5.6f * C(an), l, 5.6f * S(an), 1.3f, 1.0f, null, 8);
        }
      Kit.join = false;
    }).See(90, 14).Flat();
    // a piece of jelly that got away
    Add("blob", 3, 3, 0, -1.2f, delegate(Look q) {
      Kit.Ball(JELLY, 0, -1.3f, 0, 2.7f, 1.4f, 2.3f);
      Kit.join = true;
      Kit.Ball(JELLY2, 0.7f, -2.1f, 0.5f, 1.4f, 0.9f, 1.3f);
      Kit.join = false;
    }).Flat().Hop(0.5f);
    // ---------- a warning on a stick. The board hangs on two nails: a = how far it has swung round the lower one
    // (180 = upside down, and then it says something else), n = 1: the upper nail is gone ----------
    Add("sign", 7.4f, 19, 0, -7, delegate(Look q) {
      Kit.Tube(OAK, 0, 0, 0, 0, -18.4f, 0, 0.9f, 0.9f, null, 8);
      Kit.Push();
      Kit.Move(0, -11.0f, 1.6f);
      Kit.TurnZ(q.a);
      Kit.Move(0, 1.5f, 0);
      Kit.Card("rrrrrrrrrrrrrr/rwwwwwwwwwwwwr/rwkwwwkwwkkwwr/rwkkwwkwkwwkwr/rwkwkwkwkwwkwr/rwkwwkkwkwwkwr/rwkwwwkwwkkwwr/rwwwwwwwwwwwwr/rrrrrrrrrrrrrr",
          0.8f, 0.8f);
      Kit.Pop();
      Kit.Dot(IRON, 0, -11.0f, 2.4f, 1, 1, 4, 1);
      if (q.n == 0) Kit.Dot(IRON, 0, -17.0f, 2.4f, 1, 1, 4, 1);
    }).See(90, 0).Up();
    // ---------- a gold coin, from the end of a rainbow. n = 1: half out of its foil, and it is chocolate, 2 and 3 = bites gone ----------
    Add("gold", 3.2f, 6.4f, 0, -0.9f, delegate(Look q) {
      Kit.Move(0, -3.2f, 0);
      float[] p;
      if (q.n < 2) {
        p = new float[32];
        for (int i = 0; i < 16; i++) {
          p[2 * i] = 3.2f * C(i * TAU / 16);
          p[2 * i + 1] = 3.2f * S(i * TAU / 16);
        }
      } else {
        float[] a = new float[18];
        float h = q.n == 2 ? 0.45f : -0.25f;
        for (int i = 0; i < 9; i++) {
          float an = -h + i * (3.14159f + 2 * h) / 8;
          a[2 * i] = 3.2f * C(an);
          a[2 * i + 1] = 3.2f * S(an);
        }
        p = new float[24];
        a.CopyTo(p, 0);
        float y0 = a[1];
        p[18] = -1.7f;
        p[19] = y0 + 1.0f;
        p[20] = 0;
        p[21] = y0 + 0.3f;
        p[22] = 1.7f;
        p[23] = y0 + 1.0f;
      }
      int n = q.n;
      Kit.wall = n > 0 ? CHOC : GOLD;
      Kit.Plate(null, delegate(float x, float y, float f) {
        if (n > 0 && y < 0.6f + 0.6f * S(x * 2.6f))
          return f == 0 || f == 1 ? (x * x + y * y < 3.2f ? CHOC2 : CHOC) : CHOC;
        float r = (float)Math.Sqrt(x * x + y * y);
        return r > 2.35f || r < 1.2f ? GOLD : Mat.Dim(GOLD);
      }, -0.7f, 0.7f, p);
      Kit.wall = null;
    }).Hop(0.4f);
    // a scrap of confetti: n = colour
    Add("conf", 1.2f, 0.8f, 0, 0,
        delegate(Look q) { Kit.Box(GAY[q.n % 6], -1.2f, -0.8f, -0.9f, 1.2f, 0, 0.9f); }).Flat().Hop(0);
    // a banana that has left its peel
    Add("fruit", 2.2f, 9, 0, -1, delegate(Look q) {
      Kit.Pipe(PEEL2, 1.0f, 1.3f, 0, -0.5f, 0, 0.3f, -2.8f, 0, 1.0f, -5.4f, 0, 2.2f, -8.0f, 0);
    }).Hop(0.2f);
    // ---------- the peel as a hat: the end of the banana on top, one strip hangs down on each side of him ----------
    Add("peelhat", 8, 4.4f, 0, 0, delegate(Look q) {
      float w = 0.5f * S(q.t * 2.1f);
      Kit.Tube(BROWN, 0, -4.6f, 0, 0, -3.4f, 0, 0.7f, 0.9f, null, 8);
      Kit.Lathe(PEEL, A(-3.6f, 0.9f, -2.8f, 1.7f, -1.6f, 2.6f, -0.7f, 3.4f), null, true, 14);
      Kit.Box(PEEL, -2.4f, -1.5f, -7.0f, 2.4f, 0, 7.0f);
      Kit.Box(PEEL, -2.4f, -0.9f, -9.5f, 2.4f, 0, 9.5f);
      Kit.Box(PEEL, -6.0f, -0.8f, -2.5f, 6.0f, 0, 2.5f);
      for (int i = -1; i < 2; i += 2) {
        float z = i * 9.7f;
        Kit.Flap(PEEL, -1.9f, -2.6f, i * 1.8f, 1.9f, -2.6f, i * 1.8f, 2.5f, -0.9f, z, -2.5f, -0.9f, z);
        Kit.Flap(PEEL, -2.5f, -0.9f, z, 2.5f, -0.9f, z, 0.9f, 2.8f, z + i * (1.2f + w), -0.9f, 2.8f, z +
            i * (1.2f + w));
      }
      for (int i = -1; i < 2; i += 2) {
        float x = i * 6.2f;
        Kit.Flap(PEEL, i * 1.8f, -2.2f, -2.2f, i * 1.8f, -2.2f, 2.2f, x, -0.6f, 2.6f, x, -0.6f, -2.6f);
        Kit.Flap(PEEL, x, -0.6f, -2.6f, x, -0.6f, 2.6f, x + i * 0.6f, 3.0f, 0.9f, x + i * 0.6f, 3.0f, -0.9f);
      }
    }).See(90, 12).Up();
    // ---------- a spoon across a wooden wedge: a = how it lies, -1 = the bowl (in front) is down, 1 = the end of the handle is down ----------
    Add("flick", 10, 7, 0, 0, delegate(Look q) {
      Kit.Plate(OAK, -2.4f, 2.4f, A(-2.4f, 0, -0.6f, -3.6f, 0.6f, -3.6f, 2.4f, 0));
      Kit.Push();
      Kit.Move(0, -4.0f, 0);
      Kit.TurnZ(-14 * q.a);
      Kit.Box(STEEL, -8.4f, -0.5f, -0.6f, 5.4f, 0.3f, 0.6f);
      Kit.Box(STEEL, -10.2f, -0.5f, -1.7f, -7.6f, 0.3f, 1.7f);
      Kit.Push();
      Kit.Move(7.6f, 0.2f, 0);
      Kit.Lathe(STEEL, A(0.5f, 1.2f, 0.1f, 2.5f, -0.9f, 3.0f), null, true, 18, true);
      Kit.Pop();
      Kit.Pop();
    }).See(90, 12);
    // a cookie with chocolate in it
    Add("cooky", 3.2f, 2.0f, 0, -0.8f, delegate(Look q) {
      Kit.Lathe(CAKE2, A(0, 2.7f, -0.5f, 3.2f, -1.2f, 3.0f, -1.7f, 1.8f, -1.8f, 0.1f), null, true, 20);
      for (int i = 0; i < 5; i++) {
        float an = i * TAU / 5 + 0.5f;
        Kit.Dot(BROWN, 1.9f * C(an), -1.7f, 1.7f * S(an), 1, 1, 1, 0.9f);
      }
      Kit.Dot(BROWN, 0, -1.9f, 0, 1, 1, 1, 0.9f);
    }).See(90, 24).Flat().Hop(0.3f);
    // his sunglasses, when they are not on his nose
    Add("shades", 6.2f, 3.8f, -5.6f, -1.8f, delegate(Look q) {
      // held at one end, a little across, so that it can be seen from the front and from the side
      Mat k = Mat.Steps("#0B0B10", "#111118", "#181820", "#1F1F2A", "#343446", "#6E6E8C", 1), w = Mat.Glow("#FFFFFF");
      Kit.Move(-5.6f, 0, 0);
      Kit.TurnY(42);
      Kit.Move(5.6f, 0, 0);
      for (int i = -1; i < 2; i += 2) {
        float x0 = i < 0 ? -6.0f : 1.0f;
        Kit.Box(k, x0, -3.7f, -0.6f, x0 + 5.0f, -1.1f, 0.6f);
        Kit.Box(k, x0 + 0.6f, -1.1f, -0.6f, x0 + 4.4f, -0.1f, 0.6f);
        Kit.Dot(w, x0 + 1.2f, -2.9f, 0.8f, 1, 1, 3, 0.6f);
        Kit.Tube(k, i * 5.8f, -3.2f, -0.6f, i * 5.4f, -3.0f, -3.4f, 0.4f, 0.4f, null, 6);
      }
      Kit.Box(k, -1.1f, -3.7f, -0.5f, 1.1f, -2.7f, 0.5f);
    }).See(90, 8).Hop(0.3f);
    // the flower again, in a pot: a = how well it is
    Add("potted", 4, 17, 0, -2, delegate(Look q) {
      Turned(POT, 0, 0, 0, null, false, false, 0, 2.3f, -3.4f, 3.1f, -3.4f, 3.7f, -4.6f, 3.7f);
      Kit.Lathe(BROWN, A(-4.5f, 3.1f, -4.8f, 0.1f), null, false, 18);
      Kit.Move(0, -4.4f, 0);
      Get("flower").m(q);
    }).See(90, 12).Up().Hop(0.2f);
    // ---------- a marshmallow on a stick: a = how brown (0..1, over 0.85 it is black), n = bites gone (2 = only the stick) ----------
    Add("mallow", 9, 3.4f, 0, 0, delegate(Look q) {
      Kit.Tube(OAK, -1.6f, 0.4f, 0, 9.2f, -2.4f, 0, 0.5f, 0.4f, null, 6);
      if (q.n > 1) return;
      Kit.Push();
      Kit.Move(10.4f, -2.8f, 0);
      Kit.TurnZ(-15);
      float x1 = q.n == 1 ? 0.2f : 2.4f, br = q.a;
      Kit.Box(null, -2.2f, -2.1f, -2.0f, x1, 2.1f, 2.0f, delegate(float a, float b, float f) {
        float h = Hash((int)(a * 1.3f + 20), (int)(b * 1.3f + 20 + f * 7)) * 0.3f + br;
        return h > 1.0f ? CHAR : h > 0.72f ? ROASTED : h > 0.45f ? CAKE : h > 0.3f ? CAKE3 : LWHITE;
      });
      Kit.Pop();
    }).See(90, 6);
  }
}
