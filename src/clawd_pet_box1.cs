// Clawd the desktop pet: the prop box, first shelf. Suitcase, sports, kitchen and magic things (see clawd_pet_props.cs).
// 0,0,0 = the middle of its foot, x = forward, y = down, z = towards you when it faces right; about one picture pixel each.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Props {
  static readonly Mat HIDE = M("#A8643A"), HIDE2 = M("#6E3F20"), LINING = M("#C8464E"), TILE = M("#EAF0FA", 1),
      CORN = M("#FFF1C4"), CORN2 = M("#FFD98A"), TOAST = M("#D98F45"), CRUST = M("#9A5A24"), BUTTER = M("#FFE27A"),
      INSIDE = Mat.Glow("#3A1418"), PLAST = M("#F0BE8E"), PLAST2 = M("#FBE3C6"), MINT =
      Mat.Steps("#3F8F80", "#58AE9C", "#74C9B5", "#93DDCA", "#B4EBDD", "#CFF5EB", 0);
  static partial void Box1() {
    // the suitcase everything big comes out of. a = how far the lid is open
    Add("case", 6.6f, 9.4f, 0, -9.6f, delegate(Look q) {
      float o = Cl(q.a, 0, 1);
      Pat side = delegate(float x, float y, float f) {
        if (f > 1) return HIDE;
        float ax = Math.Abs(x);
        if (ax > 3.0f && ax < 4.6f) return HIDE2;
        if (ax > 5.6f && (y < -6.4f || y > -1.2f)) return GOLD;
        return HIDE;
      };
      Kit.Box(null, -6.6f, -7.4f, -2.2f, 6.6f, 0, 0, side);
      if (o > 0) { Kit.Box(LINING, -5.8f, -6.7f, -0.1f, 5.8f, -0.7f, 0.12f); }
      Kit.Push();
      Kit.TurnX(o * 100);
      Kit.Box(null, -6.6f, -7.4f, 0, 6.6f, 0, 2.2f, side);
      if (o < 0.2f) {
        Kit.Dot(YELLOW, -0.6f, -3.4f, 2.3f, 2, 2, 3, 0.6f);
        Kit.Dot(SKY, 1.9f, -5.1f, 2.3f, 1, 1, 3, 0.6f);
        Kit.Dot(GOLD, -3.8f, -6.4f, 2.4f, 1, 1, 4, 0.7f);
        Kit.Dot(GOLD, 3.8f, -6.4f, 2.4f, 1, 1, 4, 0.7f);
      }
      Kit.Pop();
      Kit.Pipe(HIDE2, 0.6f, 0.6f, -2.2f, -7.3f, -0.6f, -2.0f, -9.4f, -0.6f, 2.0f, -9.4f, -0.6f, 2.2f, -7.3f, -0.6f);
    }).Hop(0.25f).Up();

    // ---------- sports ----------
    // a = how deep the cloth is pushed in, b = where (x)
    Add("trampoline", 20, 9, 0, 0, delegate(Look q) {
      for (int i = 0; i < 6; i++) {
        float a = (i + 0.5f) * TAU / 6, x = 17.6f * C(a), z = 17.6f * S(a) * 0.62f;
        Kit.Tube(STEEL, x, -8.4f, z, x * 1.05f, 0, z * 1.05f, 0.7f, 0.7f, null, 8);
      }
      // c = 1: torn open in the middle
      float dip = q.a, bx = q.b;
      Kit.Cloth(null, 30, 9, delegate(float a, float r) {
        float c = C(a * TAU), s1 = S(a * TAU), x = 15.4f * r * c, z = 15.4f * r * s1 * 0.62f, dx = (x - bx) / 15.4f,
            dz = z / 9.5f, f = Math.Max(0, 1 - (float)Math.Sqrt(dx * dx + dz * dz));
        return new V3(x, -8.6f + dip * f * f * (1.6f - 0.6f * f) * (1 - r * r * r), z);
      }, delegate(float a, float r, float f) {
        return q.c > 0 && r < q.c * (0.62f + 0.07f * S(a * TAU * 7)) ? null : r > 0.88f ? STEEL : BLACK;
      });
      Kit.Cloth(null, 36, 2, delegate(float a, float r) {
        float c = C(a * TAU), s1 = S(a * TAU), rr = 15.2f + 4.4f * r;
        return new V3(rr * c, -8.9f + 0.5f * Math.Abs(r - 0.5f), rr * s1 * 0.62f);
      }, delegate(float a, float r, float f) { return Fr(a * 6) < 0.08f ? LWHITE : LBLUE; });
      // mended
      if (q.n == 1) {
        Kit.Box(PLAST, -4.6f, -9.3f + dip, -1.5f, 4.6f, -8.9f + dip, 1.5f);
        Kit.Box(PLAST, -1.5f, -9.4f + dip, -4.4f, 1.5f, -9.0f + dip, 4.4f);
        Kit.Box(PLAST2, -1.5f, -9.5f + dip, -1.5f, 1.5f, -9.2f + dip, 1.5f);
      }
      Kit.join = false;
      for (int i = 0; i < 36; i++) {
        float a = i * TAU / 36, b = (i + 1) * TAU / 36;
        if (S(a) < -0.1f) continue;
        Kit.join = true;
        Kit.Line(DEEP, 19.6f * C(a), -8.2f, 12.1f * S(a), 19.6f * C(b), -8.2f, 12.1f * S(b), 1, 2, 0.5f);
      }
      Kit.join = false;
    }).See(90, 17).Up();
    Add("pin", 2.0f, 9.4f, 0, -5, delegate(Look q) {
      Kit.Lathe(null, A(0, 1.2f, -1.4f, 1.7f, -3.2f, 2.0f, -5.0f, 1.5f, -6.4f, 0.9f, -7.4f, 1.0f, -8.6f, 1.15f,
          -9.4f, 0.4f), delegate(float a, float h, float f) {
            return h < -5.8f && h > -6.8f || h < -4.6f && h > -5.3f ? RED : LWHITE;
          }, true, 18);
    }).Hop(0.3f);
    Add("bowlball", 4.6f, 9.2f, 0, -4.6f, delegate(Look q) {
      Mat b = M("#4B3FA6", 2), v = M("#7A5CE0", 2);
      Kit.Ball(null, 0, -4.6f, 0, 4.6f, 4.6f, 4.6f, delegate(float a, float b0, float c) {
        if (c > 0.6f || c < -0.6f) {
          float dx = a - 0.25f, dy = b0 + 0.35f;
          if (dx * dx + dy * dy < 0.026f || (dx + 0.42f) * (dx + 0.42f) + dy * dy < 0.026f
              || (dx + 0.2f) * (dx + 0.2f) + (dy - 0.42f) * (dy - 0.42f) < 0.03f)
            return INK;
        }
        return Fr(a * 1.7f + b0 * 1.1f + S(c * 4 + a * 3) * 0.3f) < 0.3f ? v : b;
      });
    }).Hop(0.12f).Round();
    // a = bends down at the ends (heavy), n = 1: the plates are balloons; c, d = how many plates have come off the
    // right and the left end (the outer one first)
    Add("barbell", 17, 13.2f, 0, -6.6f, delegate(Look q) {
      Kit.Push();
      Kit.Move(0, -6.6f, 0);
      float bend = q.a;
      Kit.Pipe(STEEL, 0.75f, 0.75f, 0, bend, -17, 0, bend * 0.4f, -11, 0, 0, -5, 0, 0, 5, 0, bend * 0.4f, 11, 0,
          bend, 17);
      for (int i = -1; i < 2; i += 2)
        for (int j = 0; j < 2; j++) {
          if (i > 0 && q.c > 1 - j) continue;
          if (i < 0 && q.d > 1 - j) continue;
          float z = i * (12.4f + j * 2.5f), r = j == 0 ? 6.6f : 5.0f;
          Kit.Push();
          Kit.Move(0, bend * 0.75f, z);
          Kit.TurnX(90);
          if (q.n == 1) Kit.Ball(j == 0 ? LRED : LYELLOW, 0, 0, 0, r, 1.5f, r);
          else {
            Mat m = j == 0 ? LRED : LYELLOW;
            Kit.Lathe(null, A(-1.1f, r - 0.5f, -0.9f, r, 0.9f, r, 1.1f, r - 0.5f),
                delegate(float a, float h, float f) { return m; }, false, 28);
            Kit.Lathe(IRON, A(-1.35f, r * 0.42f, 1.35f, r * 0.42f), null, false, 16);
          }
          Kit.Pop();
        }
      Kit.Pop();
    }).Hop(0.2f).See(10, 8).Flat();
    Add("plate", 5.6f, 11.2f, 0, -5.6f, delegate(Look q) {
      Mat m = q.n == 1 ? LYELLOW : LRED;
      Kit.Push();
      Kit.Move(0, -5.6f, 0);
      Kit.TurnX(90);
      Kit.Lathe(m, A(-1.1f, 5.2f, -0.9f, 5.6f, 0.9f, 5.6f, 1.1f, 5.2f), null, false, 26);
      Kit.Lathe(IRON, A(-1.35f, 2.2f, 1.35f, 2.2f), null, false, 14);
      Kit.Lathe(m, A(-1.45f, 0.8f, 1.45f, 0.8f), null, false, 10);
      Kit.Pop();
    }).Hop(0.3f).Round();

    // ---------- kitchen ----------
    // a = the bread stands this far out (0 = down), b = the slot glows, c = shaking
    Add("toaster", 8.0f, 10, 0, -5, delegate(Look q) {
      // n = how many slices are missing
      float sh = q.c > 0 ? 0.7f * S(q.t * 70) * q.c : 0;
      Kit.Move(sh, 0, 0);
      for (int i = -1; i < 2; i += 2) {
        Kit.Push();
        Kit.Move(0, -8.6f - q.a, i * 2.0f);
        if (q.a > -5 && (q.n == 0 || q.n == 1 && i < 0)) Slice(1, i > 0 ? 0 : 1);
        Kit.Pop();
      }
      for (int i = -1; i < 2; i += 2) Kit.Box(BLACK, i * 5.2f - 1.4f, -1.4f, -3.6f, i * 5.2f + 1.4f, 0, 3.6f);
      Kit.wall = MINT;
      Kit.Plate(null, delegate(float x, float y, float f) { return y > -3.0f && y < -1.9f ? STEEL : MINT; }, -4.0f,
          4.0f, -7.6f, -1.0f, 7.6f, -1.0f, 7.6f, -7.6f, 7.0f, -8.9f, 5.8f, -9.6f, -5.8f, -9.6f, -7.0f, -8.9f, -7.6f,
          -7.6f);
      Kit.wall = null;
      for (int i = -1; i < 2; i += 2) {
        if (q.b > 0) Kit.Box(i > 0 ? FLAME2 : FLAME, -5.4f, -9.9f, i * 2.0f - 0.9f, 5.4f, -9.5f, i * 2.0f + 0.9f);
        else Kit.Box(INK, -5.4f, -9.8f, i * 2.0f - 0.9f, 5.4f, -9.5f, i * 2.0f + 0.9f);
      }
      Kit.Dot(CREAM, -4.6f, -5.4f, 4.1f, 3, 3, 3, 0.6f);
      Kit.Dot(q.b > 0 ? RAGE : INK, -4.6f, -5.4f, 4.4f, 1, 1, 3, 0.8f);
      float lv = q.a > -2 ? 0 : 3.4f;
      Kit.Box(INK, 7.5f, -7.6f, -0.5f, 7.9f, -2.6f, 0.5f);
      Kit.Box(BLACK, 7.5f, -7.8f + lv, -1.4f, 9.8f, -6.2f + lv, 1.4f);
    }).Hop(0.15f).See(76, 24).Up();
    // n = 2: butter on it, b = bites gone (0 to 2)
    Add("toast", 4.6f, 9, 0, -2, delegate(Look q) { Slice(1, q.n, (int)q.b); }).Hop(0.2f);
    Add("butter", 2.6f, 2.4f, 0, -1.2f, delegate(Look q) { Kit.Box(BUTTER, -2.4f, -2.2f, -1.7f, 2.4f, 0, 1.7f); });
    // a = the lid is up this far, b = lid tilt, c = shaking, n = 1: no lid
    Add("pot", 8, 10, 0, -9, delegate(Look q) {
      float sh = q.c > 0 ? 0.6f * S(q.t * 60) * q.c : 0;
      Kit.Move(sh, 0, 0);
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) {
        return f != 0 && h < -6 ? INSIDE : h > -1.2f ? Mat.Dim(LRED) : LRED;
      }, false, false, -0.2f, 6.9f, -1.0f, 7.4f, -8.2f, 7.6f);
      Ring(LWHITE, 0, -8.3f, 0, 7.5f, 0.5f);
      for (int i = -1; i < 2; i += 2)
        Kit.Pipe(BLACK, 0.85f, 0.85f, i * 7.2f, -6.9f, -1.7f, i * 9.6f, -6.9f, -1.6f, i * 9.6f, -6.9f, 1.6f,
            i * 7.2f, -6.9f, 1.7f);
      if (q.n == 0) {
        Kit.Push();
        Kit.Move(0, -8.4f - q.a, 0);
        Kit.TurnZ(q.b);
        Kit.Lathe(LRED, A(0.3f, 7.9f, -0.4f, 7.9f, -1.7f, 5.4f, -2.3f, 2.0f, -2.4f, 0.1f), null, true, 26);
        Kit.Ball(BLACK, 0, -3.3f, 0, 1.3f, 1.1f, 1.3f);
        Kit.Pop();
      }
    }).Hop(0.15f).See(90, 19).Up();
    Add("lid", 8, 4, 0, -3, delegate(Look q) {
      Kit.Move(0, -0.4f, 0);
      Kit.Lathe(LRED, A(0.3f, 7.9f, -0.4f, 7.9f, -1.7f, 5.4f, -2.3f, 2.0f, -2.4f, 0.1f), null, true, 26);
      Kit.Ball(BLACK, 0, -3.3f, 0, 1.3f, 1.1f, 1.3f);
    }).Hop(0.45f).Flat();
    // the little stove. a = how high the flames, n = 1: with a rack on it, so that you see the fire under the pot
    Add("stove", 7, 6, 0, -3, delegate(Look q) {
      Kit.Box(IRON, -7, -4.6f, -4.6f, 7, 0, 4.6f);
      Kit.Box(BLACK, -7.4f, -5.4f, -5, 7.4f, -4.6f, 5);
      if (q.n == 1)
        for (int i = -1; i < 2; i += 2)
          for (int j = -1; j < 2; j += 2)
            Kit.Tube(IRON, i * 6.4f, -5.2f, j * 4.0f, i * 6.0f, -9.0f, j * 3.6f, 0.6f, 0.6f, null, 6);
      for (int i = 0; i < 3; i++) Kit.Dot(i == 1 ? RAGE : STEEL, -4 + i * 4, -2.3f, 4.7f, 2, 2, 4, 0.6f);
      if (q.a > 0)
        for (int i = -2; i < 3; i++) {
          Kit.Push();
          Kit.Move(i * 2.4f, -5.3f, 2.4f);
          Fire(3.2f * q.a + 0.8f * S(q.t * 21 + i * 2), 1.0f, q.t + i);
          Kit.Pop();
        }
    }).See(90, 12).Up();
    Add("corn", 1.7f, 3.0f, 0, 1.0f, delegate(Look q) {
      int s0 = q.seed % 3;
      Kit.Ball(CORN, 0, -1.6f, 0, 1.35f);
      Kit.join = true;
      Kit.Ball(CORN, 0.9f, -2.1f, 0.4f, 0.95f);
      Kit.Ball(s0 == 0 ? CORN2 : CORN, -0.8f, -1.0f, 0.6f, 0.95f);
      Kit.Ball(CORN, -0.3f, -2.5f, -0.2f, 0.9f);
      Kit.join = false;
      if (s0 != 1) Kit.Dot(CORN2, 0.2f, -1.4f, 1.4f, 1, 1, 2, 0.5f);
    }).Hop(0.32f);
    Add("kernel", 0.8f, 1.4f, 0, 1.4f,
        delegate(Look q) { Kit.Ball(M("#F0A92E", 1), 0, -0.8f, 0, 0.95f); }).Hop(0.4f).Round();

    // a glass jar big enough for a head. n = 1: honey in it
    Add("jar", 9, 17, 0, -8, delegate(Look q) {
      if (q.n == 1) { Turned(M("#F2A52E", 1), 0, 0, 0, null, false, false, -0.3f, 7.6f, -4.0f, 8.0f); }
      Turned(STEEL, 0, 0, 0, null, false, true, -14.6f, 8.0f, -16.6f, 8.0f);
      Kit.Glass(0.30f, 0.6f);
      Turned(PANE, 0, 0, 0, null, true, true, 0, 7.8f, -1.0f, 8.6f, -11.6f, 8.6f, -13.4f, 7.6f, -14.6f, 7.4f);
      Kit.Glass(0);
      Kit.Box(CREAM, -3.6f, -9, 8.2f, 3.6f, -4, 8.7f);
      Kit.Dot(M("#F2A52E"), 0, -6.5f, 9, 3, 2, 3, 0.8f);
    }).Hop(0.3f);

    // ---------- the big magnet and what it pulls ----------
    Add("magnet", 6.4f, 12, 0, -0.6f, delegate(Look q) {
      float[] p = new float[17 * 3];
      for (int i = 0; i <= 16; i++) {
        float a = (i / 16f) * (float)Math.PI;
        p[3 * i] = 4.4f * C(a);
        p[3 * i + 1] = -4.6f + 4.2f * S(a);
        p[3 * i + 2] = 0;
      }
      Kit.Pipe(LRED, 1.9f, 1.9f, p);
      Kit.join = true;
      Kit.Tube(LRED, 4.4f, -4.4f, 0, 4.4f, -8.6f, 0, 1.9f, 1.9f);
      Kit.Tube(LRED, -4.4f, -4.4f, 0, -4.4f, -8.6f, 0, 1.9f, 1.9f);
      Kit.join = false;
      for (int i = -1; i < 2; i += 2) Kit.Tube(STEEL, i * 4.4f, -8.6f, 0, i * 4.4f, -11.6f, 0, 2.0f, 2.0f);
    });
    Add("spoon", 2.2f, 11.4f, 0, -3, delegate(Look q) {
      Kit.Tube(STEEL, 0, 0, 0, 0, -6.6f, 0, 0.85f, 0.65f, null, 8);
      Kit.Ball(STEEL, 0, -8.6f, 0, 2.2f, 2.9f, 0.9f);
      Kit.Dot(GREY, 0, -8.4f, 0.9f, 2, 2, 3, 0.6f);
    }).Hop(0.4f);
    Add("fork", 1.6f, 10.4f, 0, -3, delegate(Look q) {
      Kit.Tube(STEEL, 0, 0, 0, 0, -6.4f, 0, 0.85f, 0.6f, null, 8);
      Kit.Box(STEEL, -1.6f, -7.4f, -0.4f, 1.6f, -6.2f, 0.4f);
      for (int i = -1; i < 2; i++) Kit.Line(STEEL, i * 1.4f, -7.2f, 0.2f, i * 1.4f, -10.2f, 0.2f, 1, 4);
    }).Hop(0.4f);
    Add("key", 2.4f, 9, 0, -7, delegate(Look q) {
      Hoop(GOLD, 0, -7, 0, 1.9f, 0.65f, 12);
      Kit.Tube(GOLD, 0, -5.2f, 0, 0, 0, 0, 0.7f, 0.7f, null, 8);
      Kit.Box(GOLD, 0, -1.4f, -0.4f, 2.2f, -0.2f, 0.4f);
      Kit.Box(GOLD, 0, -3.4f, -0.4f, 1.7f, -2.4f, 0.4f);
    }).Hop(0.4f);
    Add("tin", 2.8f, 6, 0, -1, delegate(Look q) {
      Mat c = GAY[(q.n + 3) % 6];
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) {
        return f != 0 ? STEEL : h > -0.9f || h < -5.1f ? STEEL : h < -2.2f && h > -3.8f && Fr(a * 4) < 0.5f ? LWHITE
            : c;
      }, false, false, 0, 2.5f, -0.6f, 2.8f, -5.4f, 2.8f, -6, 2.3f);
    }).Hop(0.35f);
    Add("panlid", 6, 3.4f, 0, -2.6f, delegate(Look q) {
      Kit.Lathe(STEEL, A(0, 6, -0.5f, 6, -1.6f, 3.6f, -2.0f, 0.2f), null, true, 24);
      Kit.Ball(BLACK, 0, -2.7f, 0, 1.0f, 0.9f, 1.0f);
    }).Hop(0.45f).Flat();
    Add("nut", 2.3f, 4.0f, 0, 0.8f, delegate(Look q) {
      Kit.Push();
      Kit.Move(0, -2.0f, 0);
      Kit.TurnX(90);
      Kit.Lathe(null, A(-0.9f, 2.4f, 0.9f, 2.4f), delegate(float a, float h, float f) { return STEEL; }, false, 6);
      Kit.Pop();
      Kit.Dot(INK, 0, -2.0f, 1, 2, 2, 3, 0.8f);
    }).Hop(0.4f).Round();

    // ---------- on a stage ----------
    // a tall hat, opening up. a = something pushes from inside
    Add("tallhat", 8.4f, 11, 0, 0, delegate(Look q) {
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) { return h > -8.4f && h < -6.2f ? LRED : BLACK; },
          true, false, 0, 5.4f, -1, 5.7f, -9.6f, 6.4f);
      Turned(BLACK, 0, 0, 0, null, true, true, -9.4f, 6.2f, -10.4f, 8.8f, -11.0f, 8.6f, -10.6f, 6.0f);
      Kit.Push();
      Kit.Move(0, -10.0f, 0);
      Kit.Lathe(INK, A(0, 5.9f, 0.3f, 5.9f), null, false, 24);
      Kit.Pop();
    }).Hop(0.25f).See(90, 20).Up();
    // seesaw: it tips around its middle with the thing's own tilt. The board alone; the stand is another thing
    Add("board", 27, 2.4f, 0, -1, delegate(Look q) {
      Kit.Box(null, -27, -1.5f, -4, 27, 0, 4, delegate(float x, float y, float f) {
        float ax = Math.Abs(x);
        return ax > 25 ? LYELLOW : ax > 13 && ax < 14.5f ? WINE : LRED;
      });
      for (int i = -1; i < 2; i += 2) {
        Kit.Box(LYELLOW, i * 15 - 1, -5.4f, -0.8f, i * 15 + 1, -1.4f, 0.8f);
        Kit.Tube(LYELLOW, i * 15, -5.4f, -3.4f, i * 15, -5.4f, 3.4f, 0.8f, 0.8f, null, 8);
      }
    }).See(90, 9).Flat();
    Add("stand", 7, 9, 0, 0, delegate(Look q) {
      for (int i = -1; i < 2; i += 2) {
        Kit.Tube(LBLUE, -6, 0, i * 3, 0, -8.4f, i * 2.2f, 1, 1, null, 8);
        Kit.Tube(LBLUE, 6, 0, i * 3, 0, -8.4f, i * 2.2f, 1, 1, null, 8);
        Kit.Tube(DEEP, -3.4f, -3.6f, i * 2.7f, 3.4f, -3.6f, i * 2.7f, 0.6f, 0.6f, null, 8);
      }
      Kit.Tube(STEEL, 0, -8.4f, -3.6f, 0, -8.4f, 3.6f, 1.3f, 1.3f, null, 12);
    }).See(90, 9).Up();
    // a long plank, carried
    Add("beam", 34, 3, 0, -1.4f, delegate(Look q) {
      Kit.Box(null, -34, -2.6f, -2.6f, 34, 0, 2.6f, delegate(float x, float y, float f) {
        if (f == 2 || f == 3) return OAK;
        float g = Fr(x * 0.045f + S(y * 1.4f + x * 0.12f) * 0.12f);
        return g < 0.10f ? WOOD : PINE;
      });
      for (int i = -1; i < 2; i += 2) {
        Kit.Dot(OAK, i * 21, -1.3f, 2.7f, 2, 1, 2, 0.6f);
        Kit.Dot(IRON, i * 32, -1.3f, 2.7f, 1, 1, 3, 0.6f);
      }
    }).See(90, 8).Hop(0.2f).Flat();
  }
  // a slice of bread, standing. side: which face it shows
  static void Slice(float s, int butter, int bites = 0) {
    Mat m = TOAST;
    float[] o = { -3.6f, 0, 3.6f, 0, 3.8f, -5.4f, 4.6f, -6.6f, 3.8f, -8.4f, 1.6f, -8.9f, -1.6f, -8.9f, -3.8f, -8.4f,
        -4.6f, -6.6f, -3.8f, -5.4f };
    Kit.wall = CRUST;
    Kit.Plate(null, delegate(float x, float y, float f) {
      float ax = Math.Abs(x);
      for (int i = 0; i < bites * 2; i++) {
        float bx = x - (4.6f - (i / 2) * 1.5f - (i % 2) * 1.9f), by = y + 9.2f - (i % 2) * 2.3f;
        if (i / 2 > 0) by -= 1.8f;
        if (bx * bx + by * by < 5.3f) return null;
      }
      if (ax > 3.0f || y > -0.8f || y < -8.0f) return CRUST;
      if (butter == 2 && f > 0 && Math.Abs(x) < 1.7f && Math.Abs(y + 4.4f) < 1.5f) return BUTTER;
      return Hash((int)(x * 1.2f + 40), (int)(y * 1.2f + 40)) > 0.86f ? CRUST : m;
    }, -0.8f, 0.8f, o);
    Kit.wall = null;
  }
}
