// Clawd the desktop pet: the prop box, third shelf. Rake, piano, anvil, playing cards, the shadow of something that is on its
// way down, and hats that nobody is wearing right now (see clawd_pet_props.cs).
// 0,0,0 = the middle of its foot, x = forward, y = down, z = towards you when it faces right; about one picture pixel each.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Props {
  static readonly Mat CASE = M("#7E4A2A", 1), CASE2 = M("#5A321B", 1), KEYS =
      Mat.Steps("#A8A08C", "#C9C2AE", "#E3DDCB", "#FBF7EA", "#FFFFFF", "#FFFFFF", 0), FELT = M("#B5323C");
  static partial void Box3() {
    // its foot = the bar with the teeth; the teeth point back, so they stand up when it lies on the floor with the handle ahead
    Add("rake", 3.0f, 19, 0, -11, delegate(Look q) {
      Kit.Tube(WOOD, 0, -1.2f, 0, 0, -18.4f, 0, 0.85f, 0.75f, null, 8);
      Kit.Ball(LYELLOW, 0, -18.3f, 0, 1.05f, 0.95f, 1.05f);
      Kit.Tube(LYELLOW, 0, -2.6f, 0, 0, -1.2f, 0, 1.15f, 1.15f, null, 8);
      Kit.Tube(RED, 0, -0.9f, -5.2f, 0, -0.9f, 5.2f, 0.85f, 0.85f, null, 8);
      for (int i = -2; i < 3; i++)
        Kit.Tube(RED, -0.2f, -0.9f, i * 2.4f, -3.6f, -0.4f, i * 2.4f, 0.55f, 0.5f, null, 6);
    }).Hop(0.15f).See(64, 12);

    // an upright piano, its keys towards us. a = the top board stands open, b = the front hangs loose, c = squashed
    // (landing), d = the key that is down (1..13)
    Add("piano", 15.4f, 26, 0, -12, delegate(Look q) {
      if (q.c != 0) Kit.Stretch(1 + q.c * 0.5f, 1 - q.c, 1 + q.c * 0.5f);
      Kit.Box(CASE2, -5.4f, -1.8f, -14.6f, 2.6f, 0, 14.6f);
      Kit.Box(null, -5, -25, -14, 2, -1.8f, 14, delegate(float a, float b, float f) {
        if (f != 2) return CASE;
        float az = Math.Abs(a), y = b;
        bool up = y < -13.8f && y > -23.4f && az < 12.2f, down = y > -9.4f && y < -3.4f && az < 12.2f;
        if (up && !(y < -14.8f && y > -22.4f && az < 11.2f) || down && !(y > -8.4f && y < -4.4f && az < 11.2f))
          return CASE2;
        return CASE;
      });
      Kit.Push();
      Kit.Move(-5, -25, 0);
      Kit.TurnZ(-q.a * 62);
      Kit.Box(CASE2, -0.6f, -1.3f, -15, 7.8f, 0, 15);
      Kit.Pop();
      Kit.Push();
      Kit.Move(2, -10.4f, 0);
      Kit.TurnZ(q.b * 24);
      Kit.Box(CASE, 0, -2.0f, -14, 5.6f, 0, 14);
      Kit.Box(null, 0.4f, -2.9f, -12.8f, 5.0f, -2.0f, 12.8f, delegate(float a, float b, float f) {
        if (f != 4) return KEYS;
        float z = b + 12.8f;
        int k = (int)(z / 1.97f);
        float r = z / 1.97f - k;
        if (q.d > 0 && k == (int)q.d - 1) return GREY;
        int o = k % 7;
        return a < 3.0f && r > 0.62f && o != 2 && o != 6 ? BLACK : a < 3.0f && r < 0.22f && k > 0 && o != 0 && o != 3
            ? BLACK : KEYS;
      });
      Kit.Box(CASE2, 0.2f, -3.6f, -14.4f, 5.8f, 0, -12.8f);
      Kit.Box(CASE2, 0.2f, -3.6f, 12.8f, 5.8f, 0, 14.4f);
      for (int i = -1; i < 2; i += 2) { Kit.Box(CASE2, 3.4f, 0, i * 13.5f - 0.8f, 5.2f, 10.4f, i * 13.5f + 0.8f); }
      Kit.Pop();
      if (q.b == 0) {
        Kit.Box(PAPER, 2.1f, -21.6f, -4.6f, 2.8f, -15.0f, 4.6f);
        for (int i = 0; i < 3; i++)
          for (int j = -1; j < 2; j += 2)
            Kit.Line(INKLINE, 2.9f, -20.4f + i * 2, j * 1.0f, 2.9f, -20.4f + i * 2, j * 3.4f, 1, 1);
      }
      for (int i = -1; i < 2; i += 2) Kit.Dot(GOLD, 2.8f, -1.0f, i * 1.6f, 1, 1, 3, 0.8f);
    }).Hop(0.10f).See(20, 11).Up();

    Add("anvil", 9.5f, 9.4f, 0, -4, delegate(Look q) {
      if (q.c != 0) Kit.Stretch(1 + q.c * 0.4f, 1 - q.c, 1 + q.c * 0.4f);
      Kit.Box(IRON, -5.2f, -2.0f, -3.8f, 5.2f, 0, 3.8f);
      Kit.Box(IRON, -3.0f, -5.2f, -2.4f, 3.0f, -2.0f, 2.4f);
      Kit.Box(null, -6.6f, -9.2f, -3.4f, 5.4f, -5.2f, 3.4f, delegate(float a, float b, float f) {
        return f == 4 ? STEEL : IRON;
      });
      Kit.Tube(IRON, 5.2f, -7.5f, 0, 11.4f, -8.5f, 0, 1.9f, 0.45f, null, 12);
    }).Hop(0.03f).See(74, 12).Up();

    // one playing card, standing on its short edge; the wide sides look along x. n = the suit on its face
    Add("card", 0.5f, 8.2f, 0, -1, delegate(Look q) {
      Mat ink = q.n % 2 == 0 ? RED : BLACK;
      Kit.Box(null, -0.42f, -8.2f, -3.0f, 0.42f, 0, 3.0f, delegate(float a, float b, float f) {
        if (f < 2 || f > 3) return LWHITE;
        float az = Math.Abs(a);
        if (f == 3)
          return az > 2.2f || b < -7.4f || b > -0.8f ? LWHITE
              : ((int)Math.Floor(a + 9) + (int)Math.Floor(b + 20)) % 2 == 0 ? LBLUE : DEEP;
        float y = b + 4.1f;
        return Math.Abs(a) + Math.Abs(y) * 0.8f < 1.5f ? ink : LWHITE;
      });
    }).Hop(0.1f).See(64, 12);

    // only its shadow is here yet
    Add("shade", 0.5f, 0.2f, 0, 0, delegate(Look q) { });
  }
  // a hat without a head: "hat:tophat" and so on
  static Prop HatProp(string n) {
    string h = n.Substring(4);
    float hi = Math.Max(4, Things.HatHigh(h) + 2);
    return Add(n, 7.5f, hi, 0, -1, delegate(Look q) {
      Things.t = q.t;
      Things.swing = Things.twist = Things.lee = Things.tip = 0;
      Things.Hat(h, 1, 1);
    }).Hop(0.3f).See(40, 8).Up();
  }
}
