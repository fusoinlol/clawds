// Clawd the desktop pet: the prop box, fifth shelf. Golf, punchbag, unicycle, boards, a very high ladder, pan and pancake, jelly,
// chili, soda, a cloud, a red button, banana, dominoes, a house of cards, a wall, a cannon, a pie (see clawd_pet_props.cs).
// 0,0,0 = the middle of its foot, x = forward, y = down, z = towards you when it faces right; about one picture pixel each.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Props {
  static readonly Mat LAWN = M("#4FB05A"), LAWN2 = M("#3F9A4D"), CAKE = M("#EDB25A"), CAKE2 = M("#C9822F"), CAKE3 =
      M("#FFE0A0"), JELLY = Mat.Steps("#1E7A43", "#2C9C55", "#43BF6C", "#66D987", "#9BF0B0", "#FFFFFF", 2), JELLY2 =
      Mat.Steps("#176638", "#24874A", "#37A85E", "#55C877", "#86E6A0", "#FFFFFF", 2), CLOUD =
      Mat.Steps("#8FA0BE", "#A9B7D1", "#C4CFE3", "#DDE5F2", "#F3F6FC", "#FFFFFF", 0), CLOUD2 =
      Mat.Steps("#3E4658", "#50596E", "#657088", "#7C88A2", "#97A3BC", "#B9C3D8", 0), PEEL = M("#FFD23F"), PEEL2 =
      M("#FFF3C9"), BRICK = M("#B5533C"), BRICK2 = M("#9C4331"), MORTAR = M("#D8C7B0"), STONE = M("#8C95A6"), CLUB =
      M("#59627A"), CREAMY = Mat.Steps("#D9C39A", "#EAD9B5", "#F7EBCF", "#FFF7E4", "#FFFFFF", "#FFFFFF", 0);
  static float[] Round0(float r, int n) {
    float[] q = new float[2 * n];
    for (int i = 0; i < n; i++) {
      q[2 * i] = r * C(i * TAU / n);
      q[2 * i + 1] = r * S(i * TAU / n);
    }
    return q;
  }
  static partial void Box5() {
    // ---------- golf ----------
    Add("club", 2.4f, 11.4f, 0, -10.4f, delegate(Look q) {
      Kit.Tube(GREY, 0, -9, 0, 0, -1.0f, 0, 0.6f, 0.6f, null, 8);
      Kit.Tube(BLACK, 0, -11.4f, 0, 0, -8, 0, 0.85f, 0.75f, null, 8);
      Kit.Pipe(CLUB, 1.0f, 1.15f, -0.2f, -1.2f, 0, 1.4f, -1.1f, 0, 2.6f, -1.0f, 0);
    }).Hop(0.3f);
    Add("golfball", 1.4f, 2.8f, 0, -1.4f,
        delegate(Look q) { Kit.Ball(LWHITE, 0, -1.4f, 0, 1.45f); }).Hop(0.55f).Round();
    // a small round lawn with a hole and a flag. a = the flag shakes
    Add("green", 13, 22, 0, 0, delegate(Look q) {
      Kit.Lathe(null, A(0, 13, -0.9f, 12.6f), delegate(float a, float h, float f) { return LAWN2; }, false, 30);
      Kit.wall = LAWN2;
      Kit.Push();
      Kit.Move(0, -0.95f, 0);
      Kit.TurnX(90);
      Kit.Plate(null, delegate(float x, float y, float f) {
        if ((x - 0) * (x - 0) + y * y * 0.8f < 4.4f) return INK;
        return Fr(x * 0.14f + 0.2f) < 0.5f ? LAWN : LAWN2;
      }, -0.05f, 0.05f, Round0(12.4f, 22));
      Kit.wall = null;
      Kit.Pop();
      float sh = q.a * S(q.t * 40);
      Kit.Tube(LWHITE, 0, -1, -0.8f, sh * 0.6f, -21, -0.8f, 0.55f, 0.55f, null, 8);
      Kit.Cloth(null, 9, 5, delegate(float a, float b) {
        float w = S(q.t * 7 - a * 5) * a * 0.9f;
        return new V3(sh * 0.6f + 0.4f + 8.0f * a, -21 + 5.4f * (b * (1 - a * 0.85f) + a * 0.42f), -0.8f + w);
      }, delegate(float a, float b, float f) {
        return a < 0.72f && a > 0.18f && Math.Abs(b - 0.5f) < 0.17f ? LWHITE : RED;
      });
    }).See(90, 16).Up();
    Add("divot", 3.4f, 3.4f, 0, 0, delegate(Look q) {
      Kit.Box(BROWN, -3.2f, -1.7f, -2.6f, 3.2f, 0, 2.6f);
      Kit.Box(LAWN, -3.4f, -2.6f, -2.8f, 3.4f, -1.6f, 2.8f);
      for (int i = 0; i < 7; i++)
        Kit.Line(i % 2 == 0 ? LAWN : GREEN, -3 + i, -2.5f, 2.6f - (i % 3), -3.2f + i * 1.06f, -3.6f - (i % 2) * 0.8f,
            2.6f - (i % 3), 1, 3);
    }).Hop(0.15f);

    // ---------- the punchbag on its spring. a = how far it leans (degrees), b = empty (0..1) ----------
    Add("punchbag", 6, 20, 0, 0, delegate(Look q) {
      Turned(IRON, 0, 0, 0, null, false, false, 0, 5.8f, -1.2f, 5.6f, -2.0f, 3.0f);
      Kit.Push();
      float x = 0, y = -2, th = 0, L = 8.5f;
      const int n = 8;
      float[] p = new float[3 * (n + 1)];
      p[1] = y;
      for (int i = 1; i <= n; i++) {
        th = (q.a + 60 * q.b) * (i - 0.5f) / n * 0.01745f;
        x += L / n * S(th);
        y -= L / n * C(th);
        p[3 * i] = x;
        p[3 * i + 1] = y;
      }
      Kit.Pipe(STEEL, 1.0f, 0.9f, p);
      for (int i = 1; i < n; i += 2) Kit.Dot(IRON, p[3 * i], p[3 * i + 1], 1.1f, 1, 1, 2, 0.6f);
      Kit.Move(x, y, 0);
      Kit.TurnZ(q.a + q.b * 95);
      float f0 = 1 - 0.62f * q.b;
      Kit.Stretch(f0, 1, f0);
      Kit.Lathe(null, A(0.4f, 1.4f, -0.8f, 3.2f, -2.8f, 4.3f, -5.4f, 4.4f, -7.8f, 3.6f, -9.4f, 1.8f, -9.9f, 0.2f),
          delegate(float a, float h, float f) { return h < -4.0f && h > -5.4f ? LWHITE : LRED; }, true, 24);
      Kit.Pop();
    }).See(90, 9).Up();
    Add("glove", 2.6f, 4.8f, -1.2f, -2.4f, delegate(Look q) {
      Kit.Ball(LRED, 0.9f, -2.5f, 0, 2.5f, 2.3f, 2.2f);
      Kit.join = true;
      Kit.Ball(LRED, 0.4f, -4.0f, 0.6f, 1.3f, 0.9f, 0.9f);
      Kit.join = false;
      Kit.Tube(LWHITE, -2.4f, -2.4f, 0, -1.0f, -2.4f, 0, 1.5f, 1.7f, null, 12);
    }).Hop(0.3f);
    Add("sorepaw", 2.6f, 4.8f, -0.8f, -2.4f, delegate(Look q) {
      Mat m = M("#F0503C"), l = M("#FF9A7A");
      Kit.Ball(m, 0.6f, -2.4f, 0, 2.5f, 2.3f, 2.3f);
      Kit.join = true;
      Kit.Tube(m, -1.8f, -2.4f, 0, 0, -2.4f, 0, 1.5f, 1.8f, null, 12);
      Kit.join = false;
      Kit.Dot(l, 1.0f, -3.6f, 1.9f, 2, 1, 4, 0.8f);
    });
    Add("sand", 8, 5, 0, 0, delegate(Look q) {
      Kit.Lathe(SAND, A(0, 8.2f, -1.2f, 6.6f, -3.0f, 3.6f, -4.4f, 1.4f, -4.9f, 0.1f), null, true, 24);
      for (int i = 0; i < 7; i++)
        Kit.Dot(CREAM, -5 + i * 1.7f, -0.8f - 2.6f * (1 - Math.Abs(i - 3) / 3.5f), 3.5f, 1, 1, i % 2 == 0 ? 4 : 2,
            0.6f);
    }).See(90, 14).Up();

    // ---------- unicycle: a = the wheel's angle ----------
    Add("unicycle", 5, 14.6f, 0, -8, delegate(Look q) {
      float a0 = q.a * 0.01745f;
      Hoop(BLACK, 0, -5.2f, 0, 4.7f, 0.75f, 22);
      Hoop(STEEL, 0, -5.2f, 0, 3.8f, 0.3f, 18);
      for (int i = 0; i < 4; i++) {
        float a = a0 + i * TAU / 8;
        Kit.Line(STEEL, 3.7f * C(a), -5.2f + 3.7f * S(a), 0, -3.7f * C(a), -5.2f - 3.7f * S(a), 0, 1, 3, 0.1f);
      }
      for (int i = -1; i < 2; i += 2) {
        Kit.Tube(LRED, 0, -5.2f, i * 1.5f, 0, -11.2f, i * 1.2f, 0.6f, 0.6f, null, 8);
        float cx = i * 2.4f * C(a0), cy = -5.2f + i * 2.4f * S(a0);
        Kit.Line(IRON, 0, -5.2f, i * 2.1f, cx, cy, i * 2.1f, 1, 3);
        Kit.Box(BLACK, cx - 1.1f, cy - 0.4f, i * 2.1f - 0.9f, cx + 1.1f, cy + 0.4f, i * 2.1f + 0.9f);
      }
      Kit.Ball(LRED, 0, -11.2f, 0, 1.4f, 0.9f, 1.7f);
      Kit.Tube(STEEL, 0, -11.2f, 0, 0, -13.2f, 0, 0.6f, 0.6f, null, 8);
      Kit.Ball(BLACK, -0.3f, -13.8f, 0, 3.3f, 1.0f, 1.9f);
      Kit.Ball(STEEL, 0, -5.2f, 0, 0.9f, 0.9f, 1.4f);
    }).Hop(0.4f);

    // ---------- a stack of boards on two blocks. n = how many less than eight, a = 0..1: broken from the top down, b = shaking ----------
    Add("boards", 9, 17, 0, 0, delegate(Look q) {
      float sh = q.b > 0 ? 0.5f * S(q.t * 60) * q.b : 0;
      for (int i = -1; i < 2; i += 2)
        Kit.Box(null, i * 6.8f - 1.7f, -4.4f, -3.6f, i * 6.8f + 1.7f, 0, 3.6f, delegate(float x, float y, float f) {
          return f < 2 && Math.Abs(y + 2.2f) < 1.0f && Math.Abs(x - i * 6.8f) < 0.8f ? IRON : STONE;
        });
      int N0 = 8 - q.n;
      for (int j = 0; j < N0; j++) {
        float k = Ez(Cl(q.a * 1.9f - (N0 - 1 - j) * 0.11f, 0, 1)), y = -4.4f - 1.55f * j;
        Mat m = j % 2 == 0 ? PINE : WOOD;
        if (k <= 0) {
          Kit.Box(m, -8.6f + sh, y - 1.4f, -3, 8.6f + sh, y, 3);
          continue;
        }
        float drop = 2.6f * k;
        for (int i = -1; i < 2; i += 2) {
          Kit.Push();
          Kit.Move(i * (8.6f - 1.4f * k), y + (j == 0 ? 0 : drop * j * 0.14f), 0);
          Kit.TurnZ(i * -(31 - j * 1.2f) * k);
          Kit.Box(null, i > 0 ? -8.5f : 0, -1.4f, -3, i > 0 ? 0 : 8.5f, 0, 3, delegate(float x, float yy, float f) {
            return f == (i > 0 ? 3 : 2) ? CREAM : m;
          });
          Kit.Pop();
        }
      }
    }).See(90, 10).Up();

    // ---------- a very high ladder with a board on top: a = how high. n = 1: no board ----------
    Add("ladder", 7, 24, 0, 0, delegate(Look q) {
      float H = q.a <= 0 ? 24 : q.a;
      for (int i = -1; i < 2; i += 2)
        Kit.Box(i > 0 ? OAK : WOOD, i * 3.6f - 0.8f, -H, -0.8f, i * 3.6f + 0.8f, 0, 0.8f);
      for (float y = 3; y < H - 1; y += 4) Kit.Box(PINE, -3.2f, -y - 0.6f, -0.5f, 3.2f, -y + 0.6f, 0.5f);
      if (q.n == 0) {
        Kit.Push();
        Kit.Move(-4.6f, -H, 0);
        Kit.TurnZ(q.b);
        Kit.Box(null, 0, -1.4f, -3.4f, 17, 0, 3.4f, delegate(float x, float y, float f) {
          return x > 14.6f ? LRED : f == 4 && Fr(x * 0.25f) < 0.5f ? SKY : LWHITE;
        });
        Kit.Pop();
      }
    }).See(90, 7).Up();
    // a wooden tub, he fits in up to the eyes. a = how full (0..1)
    Add("tub", 11.6f, 10, 0, 0, delegate(Look q) {
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) {
        if (f < 0) return h < -7 ? OAK : INK;
        if (h < -7.4f && h > -8.9f || h > -2.6f && h < -1.2f) return STEEL;
        return Fr(a * 12) < 0.12f ? OAK : ((int)(a * 12)) % 2 == 0 ? WOOD : PINE;
      }, false, true, 0, 10.0f, -10, 11.4f);
      if (q.a > 0.02f) {
        float y = -1.6f - 7.0f * q.a, r = 10 + 1.2f * q.a;
        Kit.Lathe(WATER, A(y + 0.3f, r, y, r), null, false, 24);
      }
      Kit.Lathe(OAK, A(0, 9.8f, -0.6f, 9.8f), null, false, 24);
    }).See(90, 15).Up().Hop(0.2f);

    // ---------- pancakes ----------
    Add("pan", 6, 2.4f, -10.4f, -1.4f, delegate(Look q) {
      Kit.Lathe(null, A(0, 4.4f, -1.7f, 5.6f), delegate(float a, float h, float f) {
        return f != 0 && h < -1 ? INK : BLACK;
      }, false, 24);
      Ring(IRON, 0, -1.7f, 0, 5.6f, 0.35f);
      Kit.Tube(BLACK, -5.2f, -1.4f, 0, -11.6f, -1.6f, 0, 0.7f, 0.9f, null, 8);
    }).See(90, 16).Flat().Hop(0.3f);
    // lies flat; outw 90 = you see its face. n = 1: two holes for the eyes, a = eaten from outside in
    Add("pancake", 5.3f, 1.6f, 0, -0.8f, delegate(Look q) {
      Kit.Push();
      Kit.Move(0, -0.7f, 0);
      Kit.TurnX(90);
      Kit.wall = CAKE3;
      float r2 = 28.5f * (1 - q.a);
      int sd = q.seed;
      Kit.Plate(null, delegate(float x, float y, float f) {
        float d2 = x * x + y * y;
        if (d2 > r2 + 3 * S(6 * (float)Math.Atan2(y, x) + sd) * (q.a > 0 ? 1 : 0)) return null;
        if (q.n == 1 && Math.Abs(Math.Abs(x) - 3.25f) < 0.9f && Math.Abs(y + 0.6f) < 1.5f) return null;
        if (d2 > 21) return CAKE3;
        float h = Hash((int)(x * 0.9f + 30) + sd, (int)(y * 0.9f + 30));
        return h > 0.72f ? CAKE2 : CAKE;
      }, -0.7f, 0.7f, Round0(5.3f, 18));
      Kit.wall = null;
      Kit.Pop();
    }).Flat().Hop(0.1f).See(90, 14);
    Add("dish", 7.4f, 1.8f, 0, -0.8f, delegate(Look q) {
      Kit.Lathe(LWHITE, A(0, 4.2f, -0.6f, 4.4f, -1.5f, 7.4f, -1.7f, 7.3f, -0.9f, 4.6f), null, true, 28);
      Ring(LBLUE, 0, -1.6f, 0, 7.0f, 0.25f, 24);
    }).See(90, 16).Flat().Hop(0.25f);

    // ---------- jelly. a = leans (wobble), b = pressed flat (0..1), n = 0..6 slices eaten from the top ----------
    Add("jelly", 8.6f, 12, 0, 0, delegate(Look q) {
      Kit.Lathe(LWHITE, A(0, 5.4f, -0.5f, 5.6f, -1.2f, 9.0f, -1.4f, 8.8f), null, true, 28);
      const int n = 6;
      float H = 9.2f * (1 - q.b * 0.72f), w = 1 + 0.42f * q.b;
      int left = n - Math.Min(n, q.n);
      for (int i = 0; i < left; i++) {
        float k0 = i / (float)n, k1 = (i + 1) / (float)n, r0 = (7.4f - 2.6f * k0 * k0) * w, r1 =
            (7.4f - 2.6f * k1 * k1) * w, x = q.a * (float)Math.Pow((k0 + k1) / 2, 1.4);
        Kit.join = i > 0;
        Kit.Push();
        Kit.Move(x, -1.2f, 0);
        bool top = i == left - 1;
        Kit.Lathe(null, top && q.n == 0 ? A(-H * k0, r0, -H * k1 + 0.7f, r1 + 0.1f, -H * k1, r1 - 1.0f,
            -H * k1 - 0.1f, 0.2f) : A(-H * k0, r0, -H * k1, r1), delegate(float a, float h, float f) {
              return Fr(a * 9) < 0.5f ? JELLY : JELLY2;
            }, true, 28);
        Kit.Pop();
      }
      Kit.join = false;
      if (q.n == 0) {
        Kit.Ball(CREAMY, q.a, -1.4f - H, 0, 2.6f, 1.2f, 2.6f);
        Kit.Ball(LRED, q.a * 1.08f, -3.4f - H, 0, 1.5f);
        Kit.Line(LEAF, q.a * 1.1f, -4.6f - H, 0, q.a * 1.15f + 0.8f, -6.0f - H, 0, 1, 3);
      }
    }).See(90, 13).Up();
    // ---------- hot: n = bites gone (0..2) ----------
    Add("chili", 2, 9, 0, -1.4f, delegate(Look q) {
      Kit.Tube(LEAF, 0, 0, 0, 0.2f, -1.9f, 0, 0.55f, 0.7f, null, 8);
      Kit.Ball(LEAF, 0.2f, -2.2f, 0, 1.7f, 0.9f, 1.7f);
      if (q.n == 0) Kit.Pipe(LRED, 1.7f, 0.35f, 0.2f, -2.6f, 0, 0.5f, -4.8f, 0, 1.4f, -6.8f, 0, 2.8f, -8.6f, 0);
      else if (q.n == 1) Kit.Pipe(LRED, 1.7f, 1.4f, 0.2f, -2.6f, 0, 0.5f, -4.8f, 0);
    });
    // out of the cake of the toy box
    Add("stickcandle", 1, 4, 0, -1.6f, delegate(Look q) { ToyArt.StickCandle(); }).Up();
    Add("candle", 3, 9, 0, -1.4f, delegate(Look q) {
      Kit.Lathe(GOLD, A(0, 3.0f, -0.6f, 3.2f, -0.9f, 1.2f), null, true, 18);
      Hoop(GOLD, -3.4f, -1.4f, 0, 1.0f, 0.4f, 10);
      Cyl(CREAMY, 0, -0.8f, 0, 1.3f, 5.6f);
      Kit.Line(INK, 0, -6.4f, 0, 0, -7.4f, 0, 1, 2);
      if (q.a > 0) {
        Kit.Push();
        Kit.Move(0, -6.9f, 0);
        Fire(3.6f * q.a, 1.0f, q.t);
        Kit.Pop();
      }
    }).Up().Hop(0.2f);
    // ---------- soda. n = 1: open, a = how fat it is from shaking ----------
    Add("soda", 3, 8, 0, -4, delegate(Look q) {
      float b = 1 + 0.2f * q.a;
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) {
        if (f != 0) return STEEL;
        if (h > -0.8f || h < -7.2f) return STEEL;
        float w = -4 + 1.1f * S(a * TAU * 2);
        return Math.Abs(h - w) < 0.9f ? LWHITE : LRED;
      }, true, false, 0, 2.3f, -0.8f, 2.7f, -2.2f, 2.8f * b, -4, 2.9f * b * b, -5.8f, 2.8f * b, -7.2f, 2.7f, -8,
          2.2f);
      if (q.n == 1) Kit.Dot(INK, 0.4f, -8.1f, 0, 2, 1, 1, 1);
    }).Hop(0.45f);
    // ---------- a small cloud of his own. n = 1: a big dark one, a = pressed, b = lightning in it ----------
    Add("cloud", 13, 12, 0, 0, delegate(Look q) {
      Mat m = q.b > 0 ? LIGHT : q.n == 1 ? CLOUD2 : CLOUD;
      float g = q.n == 1 ? 1.45f : 1;
      Kit.Grow(g);
      float w = 0.35f * S(q.t * 1.7f);
      Kit.Stretch(1 + q.a * 0.3f, 1 - q.a * 0.4f, 1);
      Kit.Ball(m, -1, -6.8f + w, 0, 6.4f, 5.6f, 4.6f);
      Kit.join = true;
      Kit.Ball(m, 6.2f, -4.8f - w, 0.6f, 5.2f, 4.2f, 3.8f);
      Kit.Ball(m, -7.6f, -4.4f - w, 0.4f, 5.0f, 3.9f, 3.6f);
      Kit.Ball(m, 2.6f, -8.4f + w, -0.8f, 4.4f, 3.8f, 3.4f);
      Kit.Ball(m, 0, -3.0f, 1.2f, 7.6f, 3.0f, 3.4f);
      Kit.Ball(m, 11, -3.2f, 0, 3.0f, 2.6f, 2.4f);
      Kit.join = false;
    }).See(90, 4);
    // ---------- the red button. a = how far out of the floor, b = pressed ----------
    Add("button", 7, 8, 0, 0, delegate(Look q) {
      float a = q.a <= 0 ? 0.02f : q.a;
      Kit.Stretch(1, a, 1);
      Kit.Box(null, -7.2f, -4.0f, -5, 7.2f, 0, 5, delegate(float x, float y, float f) {
        if (f == 4) return IRON;
        return Fr((f < 2 ? x : x + 3) * 0.17f + y * 0.17f) < 0.5f ? LYELLOW : BLACK;
      });
      Kit.Lathe(LRED, A(-4.0f, 4.8f, -5.0f + 0.7f * q.b, 4.8f, -6.8f + 2.0f * q.b, 3.8f, -7.6f + 2.6f * q.b, 1.6f,
          -7.7f + 2.7f * q.b, 0.1f), null, true, 24);
    }).See(90, 14).Up();
    // ---------- banana. n = 0 shut, 1 to 4 = open, bites gone ----------
    Add("banana", 2.4f, 10, -0.4f, -2, delegate(Look q) {
      if (q.n == 0) {
        Kit.Pipe(PEEL, 1.5f, 1.5f, 0, -0.6f, 0, 0.3f, -3, 0, 1.2f, -5.8f, 0, 2.6f, -8.2f, 0);
        Kit.join = false;
        Kit.Dot(BROWN, 3.1f, -9.4f, 0, 2, 2, 3, 0.8f);
        Kit.Dot(BROWN, 0, 0, 0, 2, 1, 2, 0.8f);
        return;
      }
      Kit.Pipe(PEEL, 1.4f, 1.5f, 0, -0.4f, 0, 0.1f, -2, 0, 0.4f, -4.0f, 0);
      float top = 9.2f - 1.7f * (q.n - 1);
      if (q.n < 4) Kit.Pipe(PEEL2, 1.2f, 1.0f, 0.4f, -3.8f, 0, 0.9f, -(3.8f + top) / 2, 0, 1.6f, -top, 0);
      for (int i = 0; i < 4; i++) {
        float a = i * TAU / 4 + 0.5f, c = C(a), s1 = S(a);
        Kit.Pipe(PEEL, 1.0f, 0.5f, 0.4f + c * 1.0f, -4.0f, s1 * 1.0f, 0.4f + c * 3.0f, -4.4f, s1 * 2.4f, 0.4f +
            c * 4.2f, -2.2f, s1 * 3.2f);
      }
    }).Hop(0.2f);
    Add("peel", 5, 2.6f, 0, -2, delegate(Look q) {
      for (int i = 0; i < 5; i++) {
        float a = i * TAU / 5 + 0.3f + q.seed, c = C(a), s1 = S(a) * 0.8f;
        Kit.Flap(i % 2 == 0 ? PEEL : PEEL2, c * 0.6f - s1 * 0.8f, -2.2f, s1 * 0.6f + c * 0.8f, c * 0.6f + s1 * 0.8f,
            -2.2f, s1 * 0.6f - c * 0.8f, c * 5.0f + s1 * 0.7f, -0.2f, s1 * 5.0f - c * 0.7f, c * 5.0f - s1 * 0.7f,
            -0.2f, s1 * 5.0f + c * 0.7f);
      }
      Kit.Ball(PEEL, 0, -2.0f, 0, 1.5f, 0.8f, 1.5f);
      Kit.Dot(BROWN, 0, -2.9f, 0, 1, 1, 2, 0.8f);
    }).See(90, 18).Flat().Hop(0.1f);
    Add("bin", 6, 14, 0, -9, delegate(Look q) {
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) {
        return f < 0 ? INK : h < -11.2f || h > -1.0f ? STEEL : Fr(a * 14) < 0.32f ? IRON : GREY;
      }, false, true, 0, 5.0f, -12.4f, 6.2f);
      Kit.Lathe(IRON, A(0, 5, -0.4f, 5), null, false, 22);
    }).See(90, 13).Up().Hop(0.2f);

    // ---------- dominoes: n = colour ----------
    Add("domino", 0.9f, 9, 0, 0, delegate(Look q) {
      Mat m = GAY[q.n % 6];
      int d = q.seed % 3;
      Kit.Box(m, -0.9f, -9, -2.6f, 0.9f, 0, 2.6f);
      for (int f = -1; f < 2; f += 2) {
        float x = f * 1.0f;
        Kit.Dot(LIGHT, x, -6.6f, 0, 1, 1, 4, 0.5f);
        if (d > 0) {
          Kit.Dot(LIGHT, x, -2.6f, 1.2f, 1, 1, 4, 0.5f);
          Kit.Dot(LIGHT, x, -2.6f, -1.2f, 1, 1, 4, 0.5f);
        }
      }
    }).Hop(0.2f);
    Add("bell", 4, 7, 0, -6.4f, delegate(Look q) {
      float r = q.a * S(q.t * 50) * 7;
      Kit.Push();
      Kit.Move(0, -7, 0);
      Kit.TurnZ(r);
      Kit.Lathe(GOLD, A(6, 4.0f, 5.2f, 3.6f, 3.2f, 2.8f, 1.4f, 2.2f, 0.6f, 1.0f, 0.4f, 0.1f), null, true, 20);
      Kit.Ball(BLACK, 0, 0, 0, 0.9f);
      Kit.Pop();
      Kit.Lathe(OAK, A(0, 4.2f, -0.9f, 4.2f), null, false, 20);
    }).Up().Hop(0.2f);
    // ---------- a house of fifteen cards. n = how many stand, a = trembles, b = this one is missing (1 = the first) ----------
    Add("cardhouse", 11, 25, 0, 0, delegate(Look q) {
      float tr = q.a > 0 ? 0.35f * S(q.t * 38) * q.a : 0;
      int left = q.n, id = 0;
      float[][] rows = { A(-7, 0, 7), A(-3.5f, 3.5f), A(0) };
      float y = 0;
      for (int r = 0; r < 3; r++) {
        foreach (float c0 in rows[r])
          for (int i = -1; i < 2; i += 2) {
            if (left-- <= 0) return;
            if (++id == (int)q.b) continue;
            float c = c0 + tr * (r + 1) * 0.5f;
            CardAt(c + i * 3.1f, y, c + i * 0.3f, y - 7.4f, i + r);
          }
        if (r < 2)
          for (int j = 0; j + 1 < rows[r].Length; j++) {
            if (left-- <= 0) return;
            id++;
            float a = rows[r][j] + tr * (r + 1) * 0.5f, b = rows[r][j + 1] + tr * (r + 1) * 0.5f;
            CardAt(a - 0.6f, y - 7.7f, b + 0.6f, y - 7.7f, j);
          }
        y -= 7.9f;
      }
    }).See(66, 9);

    // ---------- for two ----------
    Add("wall", 3.4f, 38, 0, 0, delegate(Look q) {
      float H = q.a <= 0 ? 38 : q.a;
      Kit.Box(null, -3, -H, -9, 3, 0, 9, delegate(float x, float y, float f) {
        if (f == 4) return MORTAR;
        float b = -y / 3.2f;
        int row = (int)b;
        if (Fr(b) < 0.2f) return MORTAR;
        float u = (f < 2 ? x + 3 : x + 9) / 6.2f + (row % 2) * 0.5f;
        if (Fr(u) < 0.12f) return MORTAR;
        return Hash(row, (int)u + 7) > 0.55f ? BRICK : BRICK2;
      });
      Kit.Box(STONE, -3.7f, -H - 1.5f, -9.6f, 3.7f, -H, 9.6f);
    }).See(62, 7).Up();
    // a = how steep the barrel stands (degrees), b = kicks back
    Add("cannon", 18.5f, 25, 0, 0, delegate(Look q) {
      Kit.Grow(1.25f);
      Kit.Push();
      Kit.Move(-q.b * 3, -9.4f, 0);
      Kit.TurnZ(-q.a);
      Kit.TurnZ(90);
      Kit.Lathe(null, A(9.4f, 0.4f, 9.0f, 4.0f, 7.4f, 6.4f, 4.6f, 7.4f, -13, 6.6f, -13.6f, 7.8f, -16.4f, 7.8f,
          -16.6f, 6.0f, -12.0f, 5.8f), delegate(float a, float h, float f) {
            if (h < -13.3f) return GOLD;
            if (h > 3.0f && h < 4.8f || h < -6.0f && h > -7.4f) return GOLD;
            return h > -13 && f == 0 ? LRED : INK;
          }, true, 26);
      Kit.Ball(GOLD, 0, 10.2f, 0, 1.5f);
      Kit.Pop();
      for (int i = -1; i < 2; i += 2) {
        Kit.Push();
        Kit.Move(-q.b * 3, 0, 0);
        Hoop(LYELLOW, 0, -6.4f, i * 8.6f, 5.6f, 0.9f, 22);
        for (int j = 0; j < 4; j++) {
          float a = j * TAU / 8 - q.b * 0.5f;
          Kit.Line(LYELLOW, 5 * C(a), -6.4f + 5 * S(a), i * 8.6f, -5 * C(a), -6.4f - 5 * S(a), i * 8.6f, 1, 3, 0.2f);
        }
        Kit.Ball(GOLD, 0, -6.4f, i * 9.2f, 1.4f, 1.4f, 0.8f);
        Kit.Pop();
      }
      Kit.Push();
      Kit.Move(-q.b * 3, 0, 0);
      Kit.Box(OAK, -13, -3.0f, -2, 0, -1.0f, 2);
      Kit.Pop();
    }).See(90, 8).Up();
    // a = the cream is gone (0..1)
    Add("pie", 5.4f, 6, 0, -0.6f, delegate(Look q) {
      Kit.Lathe(STEEL, A(0, 4.0f, -1.8f, 5.6f, -1.9f, 5.2f), null, true, 24);
      Kit.Lathe(CRUST, A(-1.6f, 5.3f, -2.3f, 5.5f, -2.6f, 4.6f), null, true, 24);
      if (q.a < 1) {
        Kit.Ball(CREAMY, 0, -2.4f, 0, 4.6f, 2.6f * (1 - q.a) + 0.4f, 4.6f);
        if (q.a < 0.1f) {
          Kit.Ball(CREAMY, 0, -5.0f, 0, 2.2f, 1.4f, 2.2f);
          Kit.Ball(LRED, 0, -6.6f, 0, 1.1f);
        }
      }
    }).See(90, 15).Flat().Hop(0.1f);
    // the cream on a face: a = slides down, b = licked away
    Add("splat", 7, 9, 0, -4.4f, delegate(Look q) {
      float s0 = 1 - q.b;
      if (s0 < 0.03f) return;
      Kit.Move(0, 0, 5.0f);
      Kit.Ball(CREAMY, 0, -4.6f + q.a * 1.6f, 0, 6.0f * s0, 3.6f * s0, 1.3f);
      Kit.join = true;
      for (int i = 0; i < 5; i++) {
        float x = (-4.6f + i * 2.3f) * s0, l = (1.2f + 1.6f * Fr(i * 0.37f + 0.2f)) * (1 + q.a * 1.7f) * s0;
        Kit.Ball(CREAMY, x, -2.4f + q.a * 1.4f + l * 0.5f, 0.3f, 1.25f * s0, 1.2f * s0 + l * 0.5f, 1.0f);
      }
      Kit.Ball(CREAMY, 2.6f * s0, -7.4f + q.a * 1.4f, 0, 2.4f * s0, 1.6f * s0, 1.0f);
      Kit.join = false;
    });
  }
  // one playing card seen a little from its side, from its lower edge to its upper edge
  static void CardAt(float x0, float y0, float x1, float y1, int n) {
    Kit.Flap(null, delegate(float a, float b, float f) {
      if (a < 0.13f || a > 0.87f || b < 0.09f || b > 0.91f) return LWHITE;
      return (((int)(a * 5) + (int)(b * 7)) & 1) == 0 ? (n % 2 == 0 ? RED : BLUE) : LWHITE;
    }, x0, y0, 2.7f, x0, y0, -2.7f, x1, y1, -2.7f, x1, y1, 2.7f);
    Kit.Line(LWHITE, x0, y0, 2.7f, x1, y1, 2.7f, 1, 4, 0.3f);
  }
}
