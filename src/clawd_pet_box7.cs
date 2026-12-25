// Clawd the desktop pet: the prop box, seventh shelf. Small things for the longer stories: a plaster, leaves, a lump of chalk, a cup
// on a stick, sheet music (see clawd_pet_props.cs).
// 0,0,0 = the middle of its foot, x = forward, y = down, z = towards you when it faces right; about one picture pixel each.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Props {
  // the leaves of the season: autumn and winter brown and gold, spring blossom, summer green
  static readonly Mat[] FALL = { M("#D98F2B"), M("#C2532B"), M("#E3B23C"), M("#A8482E"), M("#B9793F") }, BLOOM =
      { M("#FFB7CF"), M("#FF8FB1"), M("#FFD9E6"), M("#FFC4D8"), M("#F7A8C4") }, GREENS =
      { M("#4FA860"), M("#3B8E50"), M("#7CC06A"), M("#5DB06C"), M("#8CCB66") };
  public static Mat LeafMat(int n) {
    int m = DateTime.Now.Month;
    Mat[] l = m >= 3 && m <= 5 ? BLOOM : m >= 6 && m <= 8 ? GREENS : FALL;
    return l[(n & 0x7FFFFFFF) % l.Length];
  }
  static partial void Box7() {
    // a sticking plaster, before it sticks
    Add("plaster", 4.6f, 3.2f, 0, -1.6f, delegate(Look q) {
      Kit.Box(PLAST, -4.6f, -3.0f, -0.35f, 4.6f, 0, 0.35f);
      Kit.Box(PLAST2, -1.6f, -2.8f, -0.5f, 1.6f, -0.2f, 0.5f);
      for (int i = -1; i < 2; i += 2) Kit.Dot(PLAST2, i * 3.2f, -1.5f, 0.5f, 1, 1, 2, 0.5f);
    }).Flat();
    // one leaf, lying; n = which colour
    Add("leaf", 2.4f, 1.6f, -2.0f, 0.2f, delegate(Look q) {
      Mat m = LeafMat(q.seed);
      Kit.wall = Mat.Dim(m);
      Kit.Push();
      Kit.Move(0, -0.7f, 0);
      Kit.TurnX(q.seed % 3 == 0 ? 64 : 48);
      Kit.Plate(null, delegate(float x, float y, float f) { return Math.Abs(y) < 0.36f ? Mat.Dim(m) : m; }, -0.35f,
          0.35f, -2.2f, 0, -1.0f, -1.5f, 0.6f, -1.7f, 2.5f, 0, 0.6f, 1.7f, -1.0f, 1.5f);
      Kit.wall = null;
      Kit.Line(BROWN, -3.0f, 0.1f, 0, -2.0f, 0, 0, 1, 2);
      Kit.Pop();
    }).Hop(0).Flat();
    // a lump of chalk for the paws
    Add("chalk", 2.2f, 3.0f, 0, -0.6f, delegate(Look q) {
      Kit.Box(WHITE, -2.0f, -2.8f, -1.8f, 2.0f, 0, 1.8f);
      Kit.Dot(GREY, 0.6f, -1.2f, 1.9f, 1, 1, 2, 0.5f);
    }).Hop(0.2f);
    // a bone from under the floor, still a bit dirty. b = 1: brushed clean
    Add("bone", 6.6f, 4.6f, -3.4f, -2.3f, delegate(Look q) {
      Mat b = M("#F3E9D2"), d = M("#CDB88E"), mud = M("#7A5230");
      Kit.Tube(b, -4.4f, -2.3f, 0, 4.4f, -2.3f, 0, 1.25f, 1.25f, null, 10);
      for (int i = -1; i < 2; i += 2)
        for (int j = -1; j < 2; j += 2) Kit.Ball(b, i * 5.0f, -2.3f + j * 1.2f, 0, 1.6f, 1.45f, 1.5f);
      Kit.Dot(d, -4.4f, -2.3f, 1.8f, 1, 1, 2, 0.6f);
      Kit.Dot(d, 4.4f, -2.3f, 1.8f, 1, 1, 2, 0.6f);
      Kit.Dot(LIGHT, -5.2f, -4.0f, 1.2f, 1, 1, 2, 0.5f);
      if (q.b < 0.5f) {
        Kit.Dot(mud, 1.2f, -2.0f, 1.5f, 2, 1, 2, 0.5f);
        Kit.Dot(mud, 5.4f, -1.0f, 1.6f, 1, 1, 2, 0.5f);
      }
    }).Hop(0.2f);
    // a little gold cup with two handles
    Add("cup0", 3.6f, 8.0f, 0, -4, delegate(Look q) {
      Turned(GOLD, 0, 0, 0, null, true, false, 0, 2.6f, -0.9f, 2.4f, -1.4f, 0.9f, -3.0f, 0.8f, -3.8f, 2.4f, -7.6f,
          3.0f);
      for (int i = -1; i < 2; i += 2)
        Kit.Pipe(GOLD, 0.5f, 0.5f, i * 2.8f, -7.0f, 0, i * 4.6f, -6.6f, 0, i * 4.4f, -4.8f, 0, i * 2.5f, -4.4f, 0);
      Kit.Dot(LIGHT, -1.0f, -6.2f, 2.8f, 1, 2, 3, 0.8f);
    }).Hop(0.25f).Up();
  }
}
