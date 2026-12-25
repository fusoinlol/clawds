// Clawd the desktop pet: the prop box, second shelf. The small things that belong to the rides (see clawd_pet_props.cs).
// 0,0,0 = the middle of its foot, x = forward, y = down, z = towards you when it faces right; about one picture pixel each.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Props {
  static readonly Mat BREAD = M("#E2B06A"), WICKER = M("#C99550"), WICKER2 = M("#9A6A32"), LEATHER = M("#8C5A34"),
      WORM = M("#F08FA0"), ICE = Mat.Steps("#2E7FA8", "#48A6CF", "#6CC8E8", "#9AE2F6", "#D6F6FF", "#FFFFFF", 2),
      PAPER = Mat.Steps("#9AA6C4", "#BCC6DC", "#D8DEEC", "#F6F8FC", "#FFFFFF", "#FFFFFF", 0), INKLINE =
      Mat.Glow("#8FA8D8");
  static partial void Box2() {
    Add("helitoy", 4.6f, 5.8f, -1.0f, 1.2f, delegate(Look q) {
      for (int i = -1; i < 2; i += 2) Kit.Line(IRON, -2.4f, -0.4f, i * 1.5f, 3.0f, -0.4f, i * 1.5f, 1, 3);
      Kit.Ball(LRED, 0.8f, -2.7f, 0, 2.5f, 2.0f, 1.9f);
      Kit.Ball(SKY, 2.1f, -2.9f, 0, 1.6f, 1.4f, 1.5f);
      Kit.Tube(LRED, -1, -3.0f, 0, -4.4f, -3.5f, 0, 0.9f, 0.55f, null, 8);
      Kit.Box(LYELLOW, -5.0f, -4.9f, -0.35f, -4.0f, -2.9f, 0.35f);
      Kit.Push();
      Kit.Move(0.7f, -5.0f, 0);
      Kit.TurnY(q.t * 260);
      Kit.Box(STEEL, -4.6f, -0.4f, -0.55f, 4.6f, 0.2f, 0.55f);
      Kit.Pop();
      Kit.Dot(IRON, 0.7f, -4.7f, 0.6f, 1, 1, 3, 0.4f);
    }).Hop(0.3f);
    Add("basket", 4.2f, 8.4f, 0, -7.6f, delegate(Look q) {
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) {
        return f < 0 ? WICKER2 : ((int)Math.Floor(a * 12) + (int)Math.Floor(h * 0.8f)) % 2 == 0 ? WICKER : WICKER2;
      }, false, true, -0.1f, 3.0f, -4.2f, 3.7f);
      Ring(LEATHER, 0, -4.3f, 0, 3.7f, 0.6f, 14);
      float[] p = new float[27];
      for (int i = 0; i < 9; i++) {
        float a = i / 8f * (float)Math.PI;
        p[3 * i] = 3.7f * C(a);
        p[3 * i + 1] = -4.4f - 3.6f * S(a);
      }
      Kit.Pipe(WICKER2, 0.6f, 0.6f, p);
    }).Hop(0.25f);
    Add("sandbag", 2.6f, 4.8f, 0, 0.8f, delegate(Look q) {
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) {
        return h < -3.1f && h > -3.8f ? RED : h > -2.4f && h < -1.4f && Math.Abs(a - 0.25f) < 0.1f ? ROPE : SAND;
      }, true, false, 0, 1.7f, -0.6f, 2.4f, -1.9f, 2.6f, -3.0f, 1.4f, -3.5f, 0.9f, -4.6f, 1.5f);
    }).Hop(0.12f).Up();
    Add("crumb0", 1.4f, 2.0f, 0, 1.2f, delegate(Look q) {
      Kit.Ball(BREAD, -0.3f, -1.0f, 0, 1.1f);
      Kit.join = true;
      Kit.Ball(BREAD, 0.7f, -0.7f, 0.3f, 0.8f);
      Kit.join = false;
      Kit.Dot(CRUST, -0.9f, -0.9f, 0.9f, 1, 1, 3, 0.4f);
    }).Hop(0.3f);
    Add("feather", 4.4f, 2.8f, -4.2f, 0.4f, delegate(Look q) {
      Kit.wall = GREY;
      Kit.Plate(null, delegate(float x, float y, float f) {
        return Math.Abs(y + 1.1f + x * 0.07f) < 0.42f ? WHITE : y < -1.2f ? LWHITE : M("#C9D3E6");
      }, -0.35f, 0.35f, -2.8f, -0.3f, -2.2f, -1.7f, 0.6f, -2.7f, 3.4f, -2.4f, 4.4f, -1.3f, 3.0f, -0.4f, 0.4f, 0.1f);
      Kit.wall = null;
      Kit.Line(GREY, -4.4f, -0.4f, 0, -2.4f, -0.8f, 0, 1, 3);
    }).Hop(0).Flat();
    Add("wand", 3, 10, 0, -1.4f, delegate(Look q) {
      Kit.Tube(LPURPLE, 0, 0, 0, 0, -4.4f, 0, 0.8f, 0.8f, null, 8);
      Hoop(PINK, 0, -7.0f, 0, 2.4f, 0.75f, 16);
      Kit.Glass(0.35f);
      Kit.Push();
      Kit.Move(0, -7.0f, 0);
      Kit.TurnX(90);
      Kit.Lathe(PANE, A(0, 2.0f, 0.1f, 2.0f), null, false, 14);
      Kit.Pop();
      Kit.Glass(0);
    });
    Add("spade", 2.4f, 13.2f, 0, -7, delegate(Look q) {
      Kit.Tube(WOOD, 0, -3.4f, 0, 0, -10.6f, 0, 0.75f, 0.75f, null, 8);
      Kit.Pipe(LRED, 0.65f, 0.65f, 0, -10.4f, 0, -1.7f, -11.2f, 0, -1.7f, -12.8f, 0, 1.7f, -12.8f, 0, 1.7f, -11.2f,
          0, 0, -10.4f, 0);
      Kit.Plate(STEEL, null, -0.5f, 0.5f, -2.2f, -4.4f, 2.2f, -4.4f, 2.1f, -1.4f, 0, 0.3f, -2.1f, -1.4f);
      Kit.Line(IRON, 0, -4.2f, 0.55f, 0, -1.8f, 0.55f, 1, 3, 0.4f);
    }).Hop(0.35f);
    Add("boot", 3.9f, 7.2f, -1, -6.4f, delegate(Look q) {
      Kit.Box(BLACK, -3.3f, -0.8f, -1.9f, 3.9f, 0, 1.9f);
      Turned(LEATHER, -1.2f, 0, 0, null, false, true, -0.6f, 2.0f, -6.2f, 1.9f, -7.0f, 2.3f);
      Kit.join = true;
      Kit.Ball(LEATHER, 1.3f, -1.8f, 0, 2.5f, 1.7f, 1.9f);
      Kit.join = false;
      for (int i = 0; i < 2; i++) Kit.Dot(LYELLOW, 0.6f, -3.6f - i * 1.6f, 1.2f, 2, 1, 3, 0.8f);
      Kit.Box(LRED, -3.0f, -4.6f, 1.6f, -1.4f, -3.0f, 2.1f);
    }).Hop(0.3f).Up();
    Add("worm", 4.6f, 3.2f, -1.5f, 1.2f, delegate(Look q) {
      float[] p = new float[30];
      for (int i = 0; i < 10; i++) {
        float x = -4 + i * 0.9f;
        p[3 * i] = x;
        p[3 * i + 1] = -0.9f - 1.5f * Math.Max(0, S(x * 0.95f - q.t * 7));
        p[3 * i + 2] = 0.7f * S(x * 0.8f + q.t * 3);
      }
      Kit.Pipe(WORM, 0.7f, 1.0f, p);
      Kit.join = true;
      Kit.Ball(WORM, p[27] + 0.3f, p[28] - 0.3f, p[29], 1.25f);
      Kit.join = false;
      Kit.Dot(INK, p[27] + 0.7f, p[28] - 0.6f, p[29] + 0.9f, 1, 1, 3, 1);
    }).Hop(0.1f);
    Add("gem", 3.4f, 5.0f, 0, 0.8f, delegate(Look q) {
      Kit.Lathe(ICE, A(0, 0.15f, -3.0f, 3.3f, -3.3f, 3.3f, -4.7f, 2.1f), null, false, 8);
      Kit.Dot(LIGHT, -1.0f, -3.7f, 2.6f, 1, 1, 3, 1);
    }).Hop(0.4f);
    Add("paper", 3.6f, 9, 0.6f, -1.6f, delegate(Look q) {
      Kit.wall = PAPER;
      Kit.Plate(null, delegate(float x, float y, float f) {
        float r = Fr(-y / 1.95f);
        int l = (int)(-y / 1.95f);
        return Math.Abs(x) < (l == 1 ? 1.2f : l == 3 ? 2.0f : 2.6f) && r > 0.40f && r < 0.86f && y > -8.2f
            && y < -0.8f ? INKLINE : PAPER;
      }, -0.3f, 0.3f, -3.6f, 0, 3.6f, 0, 3.6f, -9, -3.6f, -9);
      Kit.wall = null;
    }).Hop(0);
    Add("paperball", 2.6f, 5.0f, 0, 0.6f, delegate(Look q) {
      Mat g1 = M("#C6CFE2");
      Kit.Ball(null, 0, -2.5f, 0, 2.6f, 2.5f, 2.6f, delegate(float a, float b, float c) {
        float f = Fr(a * 1.9f + b * 1.3f + S(c * 5 + b * 4) * 0.35f);
        return f < 0.16f ? GREY : f < 0.5f ? g1 : PAPER;
      });
    }).Hop(0.35f).Round();
    // the space hopper without its air: a crumpled lump with two horns. n = its colour (as in Hopper)
    Add("rubber", 4.2f, 6.4f, -0.4f, 0.4f, delegate(Look q) {
      Mat c = Mat.Of(Hopper.COL[q.n % 4], 1), d = Mat.Dim(c);
      Kit.Ball(null, 0, -2.7f, 0, 4.0f, 2.8f, 3.2f, delegate(float a, float b, float f) {
        return Fr(a * 1.6f + S(b * 5 + f * 3) * 0.35f) < 0.24f ? d : c;
      });
      Kit.join = true;
      Kit.Tube(c, -1.2f, -4.4f, 0.6f, -3.6f, -6.4f, 1.0f, 1.0f, 0.9f, null, 8);
      Kit.Tube(c, 1.6f, -4.6f, -0.4f, 3.4f, -6.6f, 0.2f, 1.0f, 0.9f, null, 8);
      Kit.join = false;
      Kit.Dot(INK, 1.4f, -3.2f, 3.0f, 1, 2, 3, 1);
      Kit.Dot(INK, -0.8f, -2.9f, 3.1f, 1, 2, 3, 1);
    }).Hop(0.2f).Flat();
    Add("clothball", 4.4f, 8, -0.5f, 0.6f, delegate(Look q) {
      Mat c1 = Mat.Of(ClothOn.A1[q.n % 6]), c2 = Mat.Of(ClothOn.A2[q.n % 6]), c3 = Mat.Dim(c1);
      Kit.Ball(null, 0, -3.9f, 0, 4.4f, 3.9f, 4.0f, delegate(float a, float b, float c) {
        float f = Fr((float)Math.Atan2(b + 0.25f * S(a * 5), a + 0.2f * S(c * 6)) / TAU * 7);
        return f < 0.1f ? c3 : f < 0.55f ? c1 : c2;
      });
      Kit.Ball(c1, 2.2f, -6.4f, 1.0f, 1.8f, 1.3f, 1.6f);
      Kit.Ball(c2, -2.6f, -5.8f, 1.6f, 1.6f, 1.4f, 1.4f);
    }).Hop(0.15f);
  }
}
