// Clawd the desktop pet: the prop box, sixth shelf. What is left of a candle, a beard of foam, a hole in the floor, a rainbow,
// lightning, a flower that grows, a plate on a spring, a wall with a window (see clawd_pet_props.cs).
// 0,0,0 = the middle of its foot, x = forward, y = down, z = towards you when it faces right; about one picture pixel each.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Props {
  static readonly Mat[] BOW = { Mat.Glow("#FF5D62"), Mat.Glow("#FF9F45"), Mat.Glow("#FFDF5A"), Mat.Glow("#62D77C"),
      Mat.Glow("#57AEFF"), Mat.Glow("#A583FF") };
  // the rainbow: a piece of a circle that starts level, 40 above the floor, and comes down to it
  public const float BowR = 90, BowH = 40, BowEnd = 0.9817f;
  static partial void Box6() {
    Add("wax", 4.6f, 1.6f, 0, 0, delegate(Look q) {
      Kit.Lathe(CREAMY, A(0, 4.6f, -0.8f, 3.6f, -1.2f, 0.2f), null, true, 20);
      Kit.Line(INK, 0.4f, -1.0f, 0, 1.6f, -2.2f, 0, 1, 2);
    }).See(90, 16).Flat();
    // on his face, below the eyes: his face is a flat wall 5.2 in front of his middle
    Add("foam", 8, 9, 0, 0, delegate(Look q) {
      for (int i = 0; i < 7; i++) {
        float m = Math.Abs(i - 3), l = 4.6f - 0.75f * m;
        Kit.Ball(WHITE, -6.9f + i * 2.3f, -3.0f + l * 0.55f, 5.0f, 2.0f, l * 0.8f, 1.5f);
        Kit.join = true;
      }
      for (int i = -1; i < 2; i += 2) Kit.Ball(WHITE, i * 2.7f, -5.0f, 5.9f, 3.0f, 1.25f, 1.1f);
      Kit.join = false;
    });
    // a hole that somebody has put there. grow = how wide
    Add("hole", 10.6f, 0.6f, 0, 0, delegate(Look q) {
      Kit.Lathe(null, A(0, 10.8f, -0.3f, 10.3f), delegate(float a, float h, float f) { return f != 0 ? INK : GREY; },
          false, 30);
      Ring(GREY, 0, -0.35f, 0, 10.3f, 0.45f, 26);
    }).See(90, 15).Flat();
    // a = how far it has come down (0..1), b = gone again from the top (0..1)
    Add("rainbow", 40, 40, 0, 0, delegate(Look q) {
      float f0 = BowEnd * Cl(q.b, 0, 1), f1 = BowEnd * Cl(q.a, 0, 1);
      if (f1 - f0 < 0.02f) return;
      const int n = 20;
      float[] p = new float[4 * (n + 1)];
      for (int i = 0; i <= n; i++) {
        float f = f0 + (f1 - f0) * i / n;
        p[2 * i] = BowR * S(f);
        p[2 * i + 1] = BowR - BowH - BowR * C(f);
        int j = 2 * (2 * n + 1 - i);
        p[j] = (BowR - 9.6f) * S(f);
        p[j + 1] = BowR - BowH - (BowR - 9.6f) * C(f);
      }
      Kit.wall = BOW[0];
      Kit.Plate(null, delegate(float x, float y, float f) {
        if (y > 0) return null;
        float yy = y - (BowR - BowH), r = (float)Math.Sqrt(x * x + yy * yy);
        int i = (int)((BowR - r) / 1.6f);
        return BOW[i < 0 ? 0 : i > 5 ? 5 : i];
      }, -2.6f, 2.6f, p);
      Kit.wall = null;
    }).See(90, 5);
    // stands on its point
    Add("bolt", 6, 26, 0, 0, delegate(Look q) {
      Kit.Lift(9);
      Kit.Plate(FLAME2, -0.6f, 0.6f, A(0, 0, 5.6f, -11.4f, 2.2f, -10.6f, 6.8f, -20, 3.0f, -19.2f, 5.6f, -26, -0.6f,
          -16.0f, 2.6f, -16.6f, -2.2f, -8.2f, 1.6f, -8.8f));
      Kit.Lift(1);
      Kit.Line(LIGHT, 0.8f, -3.0f, 0, 2.6f, -8.8f, 0, 1, 4);
      Kit.Line(LIGHT, 1.0f, -9.8f, 0, 3.8f, -16.6f, 0, 1, 4);
      Kit.Line(LIGHT, 2.4f, -17.8f, 0, 4.4f, -23, 0, 1, 4);
    });
    // a = 0 a sad little thing .. 1 in full bloom
    Add("flower", 4, 13, 0, -4, delegate(Look q) {
      float g = Cl(q.a, 0, 1), h = 3.2f + 7.6f * g, bend = (1 - g) * 2.6f;
      Kit.Pipe(LEAF, 0.6f, 0.5f, 0, 0, 0, 0.2f, -h * 0.5f, 0, bend * 0.4f, -h * 0.92f, 0, bend, -h + bend * 0.5f, 0);
      float lf = Cl(g * 2.2f - 0.2f, 0, 1);
      if (lf > 0.05f)
        for (int i = -1; i < 2; i += 2) Kit.Ball(GREEN, i * 2.0f * lf, -2.6f - i * 0.5f, 0, 1.9f * lf, 0.75f, 1.0f);
      float b = 0.45f + 0.55f * Cl(g * 1.8f - 0.8f, 0, 1), cx = bend, cy = -h + bend * 0.5f;
      if (g > 0.4f)
        for (int i = 0; i < 6; i++) {
          float a = i * TAU / 6 + 0.3f;
          Kit.join = i > 0;
          Kit.Ball(PINK, cx + 2.1f * b * C(a), cy + 2.1f * b * S(a), 0, 1.5f * b, 1.5f * b, 0.9f);
        }
      Kit.join = false;
      Kit.Ball(g > 0.4f ? YELLOW : PINK, cx, cy, 0.7f, 1.2f * b + 0.2f, 1.2f * b + 0.2f, 1.0f);
    }).Up().Hop(0);
    // a = how far the spring is out (0..1)
    Add("springplate", 7.4f, 16, 0, 0, delegate(Look q) {
      float H = 0.8f + 14 * q.a;
      const int n = 22;
      float[] p = new float[3 * (n + 1)];
      for (int i = 0; i <= n; i++) {
        float a = i * TAU * 3.5f / n;
        p[3 * i] = 3.4f * C(a);
        p[3 * i + 1] = -H * i / n;
        p[3 * i + 2] = 3.4f * S(a);
      }
      if (q.a > 0.03f) Kit.Pipe(STEEL, 0.6f, 0.6f, p);
      Kit.Box(null, -7.4f, -H - 1.3f, -5, 7.4f, -H, 5, delegate(float x, float y, float f) {
        return f == 4 ? IRON : Fr(x * 0.17f + y * 0.17f) < 0.5f ? LYELLOW : BLACK;
      });
    }).See(90, 13).Up();
    // a wall with a window that is open to both sides: the opening starts 11 above the floor and is 23 high
    Add("window", 3.2f, 46, 0, 0, delegate(Look q) {
      Pat br = delegate(float x, float y, float f) {
        if (f == 4 || f == 5) return MORTAR;
        float b = -y / 3.2f;
        int row = (int)b;
        if (Fr(b) < 0.2f) return MORTAR;
        float u = (f < 2 ? x + 3 : x + 11) / 6.2f + (row % 2) * 0.5f;
        if (Fr(u) < 0.12f) return MORTAR;
        return Hash(row, (int)u + 7) > 0.55f ? BRICK : BRICK2;
      };
      Kit.Box(null, -2.8f, -11, -11, 2.8f, 0, 11, br);
      Kit.Box(null, -2.8f, -34, -11, 2.8f, -11, -7.6f, br);
      Kit.Box(null, -2.8f, -34, 7.6f, 2.8f, -11, 11, br);
      Kit.Box(null, -2.8f, -44, -11, 2.8f, -34, 11, br);
      Kit.Box(STONE, -3.5f, -45.5f, -11.6f, 3.5f, -44, 11.6f);
      Kit.Box(STONE, -3.6f, -11.8f, -8.4f, 3.6f, -10.6f, 8.4f);
    }).See(62, 7).Up();
  }
}
