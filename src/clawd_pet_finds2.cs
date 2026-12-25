// Clawd the desktop pet: the second half of the things he finds and shows: from outside, washed over from the place below the screen, December.
// See clawd_pet_finds.cs. Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Things {
  static void FindFar(string id) {
    Mat hi = Mat.Glow("#FFFFFF"), k = Mat.Glow("#1B1B22");
    switch (id) {
      // ---------- from outside ----------
      case "mushroom":
        {
          Mat r = C("#E5484D", 1), w = C("#FFF6EC"), s0 = C("#F3E0C4"), g = Mat.Glow("#4FB35E");
          Kit.Lathe(s0, new float[] { 0, 2.5f, -1.6f, 2.2f, -6.4f, 1.9f });
          Kit.Lathe(C("#E3C79E"), new float[] { -5.6f, 2.0f, -5.4f, 5.0f }, null, true, 28, true);
          Kit.Ball(null, 0, -5.6f, 0, 5.8f, 5.6f, 5.6f, delegate(float x, float y, float z) {
            if (y > 0.04f) return null;
            float[] c = { 0.05f, -0.35f, 0.94f, -0.72f, -0.30f, 0.62f, 0.74f, -0.38f, 0.55f, -0.28f, -0.86f, 0.42f,
                0.42f, -0.88f, 0.2f };
            for (int i = 0; i < 5; i++) {
              float a = x - c[3 * i], b = y - c[3 * i + 1], d = z - c[3 * i + 2];
              if (a * a + b * b + d * d < 0.05f) return w;
            }
            return r;
          });
          for (int i = -1; i < 2; i += 2) Kit.Dot(k, i * 1.0f, -3.4f, 2.2f, 1, 1, 3, 1);
          Kit.Dot(Mat.Glow("#F3A0A0"), 0, -2.4f, 2.2f, 1, 1, 3, 1);
          Kit.Line(g, -3.6f, 0, 1.4f, -4.4f, -2.2f, 1.4f, 1, 3);
          Kit.Line(g, 3.4f, 0, 1.4f, 4.2f, -1.8f, 1.4f, 1, 3);
          break;
        }
      case "cactus":
        {
          Mat p = C("#D0703C"), g = C("#46A85A"), l = C("#74CC7E"), w = Mat.Glow("#F4FFE8"), f0 = C("#FF7FA8", 1);
          Kit.Lathe(p, new float[] { 0, 2.6f, -3.4f, 3.4f });
          Kit.Lathe(p, new float[] { -3.2f, 3.9f, -4.6f, 3.9f });
          Kit.Lathe(Mat.Glow("#5A3B22"), new float[] { -4.6f, 3.2f, -4.7f, 3.1f });
          for (int i = -1; i < 2; i += 2)
            Kit.Pipe(g, 1.1f, 1.0f, i * 1.8f, -7.6f - i * 0.6f, 0, i * 4.0f, -7.8f - i * 0.6f, 0, i * 4.3f,
                -10.2f - i * 0.6f, 0);
          Kit.Ball(null, 0, -8.4f, 0, 2.7f, 4.6f, 2.7f, delegate(float x, float y, float z) {
            return Fr((float)Math.Atan2(z, x) / TAU * 8) < 0.3f ? l : g;
          });
          for (int i = 0; i < 5; i++) Kit.Dot(w, i % 2 == 0 ? -1.2f : 1.3f, -5.8f - i * 1.5f, 2.6f, 1, 1, 3, 1);
          Kit.Dot(w, -4.2f, -8.8f, 1.0f, 1, 1);
          Kit.Dot(w, 4.3f, -9.8f, 1.0f, 1, 1);
          Kit.Ball(f0, 0.3f, -13.0f, 0, 1.6f, 1.0f, 1.6f);
          Kit.Dot(Mat.Glow("#FFE27A"), 0.3f, -13.4f, 1.2f, 1, 1, 3, 1);
          break;
        }
      // four hearts on a stem
      case "clover":
        Kit.Card(".ee.....ee../ennn...ennn./ennnn.ennnnN/.nnnzNznnnN./..nnznznnN../....NNN...../..nnznznnN../.ennzNzennN./ennnn.ennnnN/nnnN...nnnN./.nN..N..nN../.....N....../....N......./...N........",
            0.6f, 0.9f);
        if (Fr(t * 0.6f) < 0.3f) Kit.Dot(hi, 3.8f, -12.6f, 1.4f, 1, 1, 3, 1);
        break;
      case "shell":
        {
          Mat a = C("#FFC2A6", 1), b = C("#F08E7A", 1);
          Kit.Box(a, -2.4f, -2.2f, -1.0f, 2.4f, 0, 1.0f);
          for (int i = -4; i < 5; i++) {
            float q = i * 0.29f, x = 7.4f * S(q), y = -1.4f - 8.6f * Co(q) - 0.8f, z = 1.6f * Co(q * 1.2f);
            Kit.Tube(i % 2 == 0 ? a : b, 0.4f * S(q), -1.4f, 0, x, y, z, 0.5f, 1.35f, null, 10);
            Kit.join = true;
            Kit.Ball(i % 2 == 0 ? a : b, x, y, z, 1.35f);
            Kit.join = false;
          }
          break;
        }
      case "acorn":
        {
          Mat n = C("#C8843C", 2), a = C("#8A5A32"), b = C("#6B4224");
          Kit.TurnZ(10);
          Kit.Lathe(n, new float[] { 0, 0.3f, -1.0f, 1.2f, -3.4f, 3.3f, -7.0f, 3.8f });
          Kit.Lathe(null, new float[] { -6.4f, 4.2f, -7.4f, 4.7f, -9.6f, 3.6f, -10.8f, 0.8f },
              delegate(float u, float h, float f) {
                return ((int)Math.Floor(u * 18) + (int)Math.Floor(h * 1.1f)) % 2 == 0 ? a : b;
              });
          Kit.Pipe(b, 0.7f, 0.6f, 0, -10.6f, 0, 0.4f, -12.0f, 0, 1.6f, -12.8f, 0);
          break;
        }
      case "leaf":
        {
          Mat o = C("#E8842A"), v = Mat.Glow("#FFC66B"), d = Mat.Glow("#A5501C");
          Kit.TurnZ(8 * S(t * 1.6f));
          Kit.Plate(o, -0.5f, 0.5f, 0.4f, -2.8f, 3.4f, -2.2f, 3.0f, -3.8f, 6.2f, -5.2f, 5.2f, -6.4f, 6.6f, -9.0f,
              4.0f, -8.4f, 3.4f, -9.6f, 1.8f, -8.2f, 2.2f, -11.6f, 1.1f, -11.2f, 0, -13.4f, -1.1f, -11.2f, -2.2f,
              -11.6f, -1.8f, -8.2f, -3.4f, -9.6f, -4.0f, -8.4f, -6.6f, -9.0f, -5.2f, -6.4f, -6.2f, -5.2f, -3.0f,
              -3.8f, -3.4f, -2.2f, -0.4f, -2.8f);
          Kit.Line(d, 0, -3.0f, 0, 0.4f, 0, 0, 1, 3);
          Kit.Line(v, 0, -3.0f, 0.6f, 0, -11.2f, 0.6f, 1, 3);
          for (int i = -1; i < 2; i += 2) {
            Kit.Line(v, 0, -4.0f, 0.6f, i * 4.6f, -7.4f, 0.6f, 1, 3);
            Kit.Line(v, 0, -3.4f, 0.6f, i * 3.8f, -4.4f, 0.6f, 1, 3);
          }
          break;
        }
      case "moon":
        {
          Mat a = C("#D3D8E4"), b = C("#A2A9BC"), l = C("#EEF1F8");
          float[] c = { -0.35f, -0.45f, 0.82f, 0.42f, -0.10f, 0.90f, -0.55f, 0.35f, 0.75f, 0.15f, 0.60f, 0.78f,
              0.80f, -0.52f, 0.30f, 0.05f, -0.92f, 0.38f }, rr = { 0.36f, 0.30f, 0.24f, 0.22f, 0.26f, 0.2f };
          Kit.Ball(null, 0, -5.6f, 0, 5.8f, 5.6f, 5.4f, delegate(float x, float y, float z) {
            for (int i = 0; i < 6; i++) {
              float u = x - c[3 * i], v = y - c[3 * i + 1], w = z - c[3 * i + 2], q =
                  (float)Math.Sqrt(u * u + v * v + w * w);
              if (q < rr[i]) return b;
              if (q < rr[i] + 0.09f && v > 0) return l;
            }
            return a;
          });
          if (Fr(t * 0.7f) < 0.3f) Glint(5.0f, -10.4f, 3);
          break;
        }
      // somebody small and green looks out
      case "ufo":
        {
          Mat m = C("#BFC9DC", 1), v = C("#7A66F0", 1), gl = C("#8FDDF7", 1);
          int l = (int)(t * 5);
          Kit.Move(0, -2.4f + 0.7f * S(t * 2.4f), 0);
          Kit.TurnZ(6 * S(t * 1.7f));
          Kit.Ball(gl, 0, -3.4f, 0, 3.9f, 4.6f, 3.9f);
          Kit.Lathe(null, new float[] { 1.6f, 2.4f, 0.4f, 5.6f, -0.8f, 7.2f, -1.8f, 6.4f, -3.4f, 3.6f },
              delegate(float a, float h, float f) { return h > -0.6f ? v : m; });
          for (int i = -2; i < 3; i++)
            Kit.Dot(Mat.Glow((i + l + 20) % 3 == 0 ? "#FFF1A8" : "#FF9A5A"), i * 2.6f, -1.0f - 0.2f * i * i,
                6.0f - 0.5f * i * i, 1, 1, 3, 2);
          Kit.Stamp(".n.n./.nnn./nknkn/.nnn.", 0, -5.4f, 3.9f, false, 2);
          break;
        }
      case "note":
        {
          Mat p = C("#A86BE8", 2);
          Kit.TurnZ(5 * S(t * 4));
          Kit.Tube(p, -2.0f, -2.0f, 0, -2.0f, -10.8f, 0, 0.7f, 0.7f, null, 8);
          Kit.Tube(p, 5.0f, -3.0f, 0, 5.0f, -11.8f, 0, 0.7f, 0.7f, null, 8);
          Kit.Plate(p, -0.9f, 0.9f, -2.7f, -11.6f, 5.7f, -12.8f, 5.7f, -10.0f, -2.7f, -8.8f);
          for (int i = 0; i < 2; i++) {
            Kit.Push();
            Kit.Move(i == 0 ? -3.7f : 3.3f, i == 0 ? -1.8f : -2.8f, 0);
            Kit.TurnZ(-16);
            Kit.Ball(p, 0, 0, 0, 2.4f, 1.8f, 1.6f);
            Kit.Pop();
          }
          break;
        }
      // ---------- washed over from the place below the screen ----------
      case "floppy":
        {
          Mat b = C("#3F6FE0", 1), w = C("#F4F6FB"), g = Mat.Glow("#AEB6C8");
          Kit.Plate(b, -0.9f, 0.9f, -5.8f, -11.6f, 4.6f, -11.6f, 5.8f, -10.4f, 5.8f, 0, -5.8f, 0);
          Kit.Box(Iron, -3.2f, -11.6f, 0.7f, 3.4f, -7.6f, 1.4f);
          Kit.Dot(Mat.Glow("#2A3A66"), 1.8f, -9.6f, 1.4f, 1, 3, 3, 0.6f);
          Kit.Box(w, -4.2f, -5.8f, 0.7f, 4.2f, 0, 1.2f);
          for (int i = 0; i < 2; i++)
            Kit.Line(g, -3.0f, -4.2f + i * 1.9f, 1.3f, i == 0 ? 3.0f : 1.0f, -4.2f + i * 1.9f, 1.3f, 1, 3);
          Kit.Dot(k, -4.8f, -0.8f, 0.9f, 1, 1, 3, 0.6f);
          break;
        }
      // a small pile, and one that leans against it
      case "coins":
        {
          Mat g = Gold, d = Mat.Glow("#8A5A14");
          for (int i = 0; i < 5; i++) {
            Kit.Push();
            Kit.Move(-3.2f + (i == 1 ? 0.7f : i == 3 ? -0.7f : 0), -i * 2.3f, 0);
            Kit.Lathe(d, new float[] { 0, 3.2f, -0.9f, 3.2f });
            Kit.Lathe(g, new float[] { -0.8f, 3.4f, -2.3f, 3.4f });
            Kit.Pop();
          }
          Kit.Push();
          Kit.Move(3.6f, -3.8f, 4.0f);
          Flat(d, 0, 0, 0, -0.7f, 4.2f, 0.3f, 4.2f);
          Flat(g, 0, 0, 0, 0.2f, 3.6f, 0.9f, 3.5f);
          Kit.Stamp("..d../.ddd./ddddd/.ddd./..d..".Replace("d", "Y"), 0, 0, 1.0f, false, 2);
          Kit.Pop();
          if (Fr(t * 0.8f) < 0.25f) Kit.Dot(hi, -5.4f, -10.4f, 3.4f, 1, 1, 3, 2);
          break;
        }
      case "gem":
        Kit.Push();
        Kit.TurnY(t * 40);
        Kit.Lathe(C("#4FBCEB", 2), new float[] { 0, 0.15f, -6.8f, 5.8f, -9.8f, 3.4f }, null, false, 8);
        Kit.Pop();
        Kit.Dot(hi, -2.0f, -8.4f, 5.0f, 2, 1, 3, 4);
        if (Fr(t * 0.6f) < 0.2f) Glint(4.2f, -10.6f, 6);
        break;
      case "mixtape":
        Kit.Box(C("#3A4258", 1), -6.6f, -9.2f, -1.3f, 6.6f, 0, 1.3f);
        Kit.Stamp(Fr(t * 1.6f) < 0.5f
            ? "lllllllllll/lgggggglrrl/lllllllllll/rrrrrrrrrrr/lkwGkkkwGkl/lkGwkkkGwkl/lllllllllll"
            : "lllllllllll/lgggggglrrl/lllllllllll/rrrrrrrrrrr/lkGwkkkGwkl/lkwGkkkwGkl/lllllllllll", 0, -5.0f, 1.3f,
            false, 3);
        break;
      case "egg":
        {
          Mat a = C("#C9EFE3", 1), b = Mat.Glow("#4FA695"), b2 = Mat.Glow("#7CC7B6");
          // something in it moves now and then
          Kit.TurnZ(6 * S(t * 7) * Math.Max(0, S(t * 1.1f)));
          Kit.Lathe(a, new float[] { 0, 0.6f, -0.7f, 2.6f, -2.8f, 4.5f, -5.6f, 4.8f, -8.6f, 3.7f, -10.8f, 1.9f,
              -11.6f, 0.3f });
          float[] c = { -2.6f, -7.2f, 2, 0.8f, -9.0f, 1, 2.4f, -5.8f, 2, -0.6f, -4.6f, 1, -3.2f, -3.4f, 1, 1.2f,
              -2.2f, 2, 3.2f, -8.0f, 1 };
          for (int i = 0; i < 7; i++)
            Kit.Dot(c[3 * i + 2] > 1 ? b : b2, c[3 * i], c[3 * i + 1], 4.2f, (int)c[3 * i + 2], (int)c[3 * i + 2], 3,
                1);
          break;
        }
      case "trophy":
        {
          Mat g = Gold;
          Kit.Box(C("#5A3B22", 1), -3.2f, -2.4f, -2.4f, 3.2f, 0, 2.4f);
          Kit.Box(g, -1.6f, -1.8f, 2.3f, 1.6f, -0.7f, 2.6f);
          for (int i = -1; i < 2; i += 2)
            Kit.Pipe(g, 0.65f, 0.65f, i * 3.6f, -11.6f, 0, i * 6.2f, -11.4f, 0, i * 6.4f, -9.2f, 0, i * 3.0f, -7.4f,
                0);
          Kit.Lathe(g, new float[] { -2.4f, 2.0f, -3.0f, 1.1f, -4.8f, 0.8f, -5.6f, 1.7f, -7.8f, 3.8f, -12.4f, 4.4f },
              null, true, 26, true);
          Kit.Lathe(Mat.Dim(Mat.Dim(g)), new float[] { -11.6f, 4.0f, -11.7f, 3.9f });
          Ring(g, 4.4f, 0.45f, -12.4f, 22);
          Kit.Stamp("..w../.www./wwwww/.w.w.", 0, -9.4f, 4.3f);
          break;
        }
      case "compass":
        {
          Mat g = Gold, w = Mat.Glow("#FFFDF4"), r = Mat.Glow("#E5484D"), b = Mat.Glow("#3F6FE0"), d =
              Mat.Glow("#A8AEBE");
          Flat(g, 0, -5.8f, 0, -1.4f, 4.8f, -0.8f, 5.7f, 0.8f, 5.8f, 1.5f, 5.2f, 1.2f, 4.6f, 0.8f, 4.5f);
          Flat(w, 0, -5.8f, 0, 0.7f, 4.6f, 0.9f, 4.5f);
          for (int i = 0; i < 8; i++) {
            float q = i * TAU / 8;
            Kit.Dot(i % 2 == 0 ? k : d, 3.8f * S(q), -5.8f - 3.8f * Co(q), 0.9f, 1, 1, 3, 0.4f);
          }
          float a = 0.5f * S(t * 2.1f) + 0.35f * S(t * 3.3f + 1), x = S(a), y = -Co(a);
          Kit.Line(b, 0, -5.8f, 1.0f, -3.2f * x, -5.8f - 3.2f * y, 1.0f, 1, 3, 0.9f);
          Kit.Line(r, 0, -5.8f, 1.0f, 3.4f * x, -5.8f + 3.4f * y, 1.0f, 2, 3, 1.1f);
          Kit.Dot(k, 0, -5.8f, 1.0f, 1, 1, 3, 1.6f);
          Kit.Push();
          Kit.Move(0, -12.4f, 0);
          Kit.TurnX(90);
          Ring(g, 1.3f, 0.45f, 0, 12);
          Kit.Pop();
          break;
        }
      case "banana":
        {
          Mat y = C("#FFD84A", 1), d = Mat.Glow("#C99A22"), br = C("#6B4A2A");
          float[] p = { -5.6f, -9.8f, 0.9f, -5.2f, -7.0f, 1.8f, -3.6f, -4.4f, 2.2f, -1.0f, -2.7f, 2.4f, 2.0f, -2.6f,
              2.2f, 4.6f, -3.8f, 1.7f, 6.4f, -5.6f, 1.0f };
          bool j0 = false;
          for (int i = 0; i < 6; i++) {
            Kit.join = j0;
            Kit.Tube(y, p[3 * i], p[3 * i + 1], 0, p[3 * i + 3], p[3 * i + 4], 0, p[3 * i + 2], p[3 * i + 5], null,
                12);
            Kit.join = true;
            j0 = true;
            Kit.Ball(y, p[3 * i + 3], p[3 * i + 4], 0, p[3 * i + 5]);
          }
          Kit.join = false;
          Kit.Tube(br, -5.6f, -9.6f, 0, -6.0f, -11.8f, 0, 0.9f, 0.7f, null, 8);
          Kit.Ball(br, 6.8f, -6.0f, 0, 0.9f);
          Kit.Path(d, 1, 3, -4.6f, -7.4f, 1.9f, -3.0f, -4.6f, 2.3f, -0.6f, -3.0f, 2.5f, 2.2f, -3.0f, 2.3f, 4.8f,
              -4.4f, 1.8f);
          break;
        }
      case "oldkey":
        {
          Mat g = C("#CFA244", 2);
          Kit.Move(0.6f, 1.2f, 0);
          Kit.TurnZ(-26);
          Kit.Push();
          Kit.Move(-4.6f, -6.4f, 0);
          Kit.TurnX(90);
          Ring(g, 2.9f, 0.85f, 0, 18);
          Kit.Pop();
          Kit.Ball(g, -1.2f, -6.4f, 0, 1.2f);
          Kit.Tube(g, -1.4f, -6.4f, 0, 7.4f, -6.4f, 0, 0.9f, 0.9f, null, 10);
          Kit.Box(g, 3.8f, -6.0f, -0.6f, 5.0f, -2.6f, 0.6f);
          Kit.Box(g, 6.2f, -6.0f, -0.6f, 7.4f, -3.4f, 0.6f);
          break;
        }
      case "feather":
        {
          Mat a = C("#4C8DFF"), b = C("#86C2FF"), d = C("#2F62C8"), q = Mat.Glow("#F4F1FF");
          Kit.TurnZ(24 + 7 * S(t * 1.8f));
          Kit.Cloth(null, 10, 26, delegate(float u, float v) {
            float w = 6.2f * S(3.14159f * (v * 0.9f + 0.09f)) * (v < 0.12f ? 0.75f : 1), x = (u - 0.5f) * w;
            return new V3(x + 1.4f * v * v, -14.0f + v * 11.8f + Math.Abs(x) * 0.42f, 0.9f - 0.10f * x * x);
          }, delegate(float u, float v, float f) {
            return Fr(v * 9 + Math.Abs(u - 0.5f) * 0.6f) < 0.18f ? d : v < 0.34f ? b : a;
          });
          Kit.Line(q, 0.1f, -13.0f, 1.0f, 1.3f, -2.6f, 1.0f, 1, 3);
          Kit.Line(q, 1.3f, -2.6f, 1.0f, 2.0f, 0, 0.6f, 1, 3);
          break;
        }
      case "flower":
        {
          Mat p = C("#FF8FC0"), c = C("#FFD25A", 1), g = C("#3FAE58");
          Kit.Pipe(g, 0.6f, 0.55f, 0, -7.6f, 0, 0.8f, -4.0f, 0, 0, 0, 0);
          Kit.Push();
          Kit.Move(0.6f, -3.0f, 0.2f);
          Kit.TurnZ(-32);
          Kit.Ball(g, 2.6f, 0, 0, 2.6f, 1.1f, 0.5f);
          Kit.Pop();
          for (int i = 0; i < 6; i++) {
            Kit.Push();
            Kit.Move(0, -8.8f, 0.2f);
            Kit.TurnZ(i * 60 + 17);
            Kit.Ball(p, 2.9f, 0, 0, 2.3f, 1.7f, 0.7f);
            Kit.Pop();
          }
          Kit.Ball(c, 0, -8.8f, 0.6f, 1.8f, 1.8f, 1.1f);
          break;
        }
      // the empty shell
      case "snail":
        {
          Mat sh = C("#C4702A", 1), sc = C("#F0A94C", 1), ln = C("#7C4018");
          Kit.Move(0, -5.4f, 0);
          Kit.TurnZ(-12);
          Pat sp = delegate(float x, float y, float z) {
            float r = (float)Math.Sqrt(x * x + y * y), q = Fr(r * 2.35f - (float)Math.Atan2(y, x) / TAU * (z < 0 ? -1
                : 1) + 0.15f);
            return q < 0.22f ? ln : q < 0.62f ? sc : sh;
          };
          Kit.Ball(null, 0, 0, 0, 5.9f, 5.4f, 3.8f, sp);
          Kit.join = true;
          Kit.Ball(null, 0, 0, 0, 3.2f, 3.0f, 4.6f, delegate(float x, float y, float z) {
            return sp(x * 0.55f, y * 0.55f, z);
          });
          Kit.Tube(sc, 3.4f, 3.4f, 0.8f, 6.4f, 4.6f, 0.8f, 2.2f, 2.0f);
          Kit.join = false;
          break;
        }
      case "star":
        {
          Mat y = C("#FFC83A", 1), l = Mat.Glow("#FFF0A8");
          Kit.TurnZ(8 * S(t * 1.5f));
          Kit.Plate(y, -1.3f, 1.3f, StarOf(0, -6.4f, 6.8f, 3.1f, 5));
          Kit.Plate(l, -1.4f, 1.6f, StarOf(0, -6.4f, 4.2f, 2.0f, 5));
          for (int i = -1; i < 2; i += 2) Kit.Dot(k, i * 1.3f, -6.6f, 1.6f, 1, 2, 3, 1);
          if (Fr(t * 0.9f) < 0.5f) Kit.Dot(hi, 6.4f, -11.6f, 0, 1, 1);
          else Kit.Dot(hi, -6.6f, -3.0f, 0, 1, 1);
          break;
        }
      // a small golden Clawd
      case "golden":
        {
          Mat g = C("#FFCB36", 2);
          Kit.TurnY(20 * S(t * 1.3f));
          Kit.Box(g, -5.4f, -10.2f, -3.0f, 5.4f, -2.8f, 3.0f);
          for (int i = -1; i < 2; i += 2) {
            Kit.Box(g, i < 0 ? -7.2f : 5.4f, -7.6f, -1.2f, i < 0 ? -5.4f : 7.2f, -5.0f, 1.2f);
            for (int j = -1; j < 2; j += 2) {
              float x = i * 3.4f + j * 1.15f;
              Kit.Box(g, x - 0.7f, -2.8f, -1.8f, x + 0.7f, 0, 1.8f);
            }
          }
          Kit.Stamp("k....k/k....k", 0, -7.2f, 3.0f, false, 3);
          if (Fr(t * 0.7f) < 0.25f) Glint(-4.2f, -9.8f, 3.4f);
          break;
        }
      case "whale":
        {
          Mat b = C("#3F7FD8", 1), w = C("#EAF3FF"), wt = Mat.Glow("#9FE0FF");
          Kit.Move(-0.8f, 0, 0);
          Kit.TurnZ(4 * S(t * 2));
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            Kit.Move(6.8f, -8.2f, 0);
            Kit.TurnZ(i * 38 - 10);
            Kit.Ball(b, i * 1.9f, 0, i * 0.7f, 2.4f, 1.0f, 0.8f);
            Kit.Pop();
          }
          Kit.Tube(b, 3.6f, -4.6f, 0, 6.8f, -8.0f, 0, 2.1f, 0.9f);
          Kit.join = true;
          Kit.Ball(null, 0, -4.4f, 0, 5.9f, 4.3f, 3.9f, delegate(float x, float y, float z) {
            return y > 0.28f ? (Fr(x * 3.4f) < 0.22f ? Mat.Dim(w) : w) : b;
          });
          Kit.join = false;
          Kit.Dot(k, -3.4f, -4.8f, 3.2f, 1, 1, 3, 1);
          Kit.Dot(hi, -3.8f, -5.6f, 3.2f, 1, 1, 3, 1);
          Kit.Ball(b, 0.4f, -2.4f, 3.6f, 1.8f, 0.8f, 1.0f);
          float q = Math.Min(1, 2 * Fr(t * 0.8f));
          for (int i = -1; i < 2; i++)
            Kit.Line(wt, -1.4f, -9.2f, 0, -1.4f + i * 2.2f * q, -9.2f - 3.6f * q + Math.Abs(i) * 1.2f, 0, 1, 3);
          break;
        }
      case "duck":
        Kit.TurnY(28);
        Duck(0.86f, 0, false, true);
        break;
      // the footprint of somebody big, in plaster
      case "print":
        Kit.Card("..sssssssss../.ssTTsTsssss./sssTTsTsTssss/ssssssssTsTss/sssTTTTTssTss/sssTddddTTsss/sssTdddddTsss/ssssTddddTsss/ssssTdddTssss/ssssTdddTssss/ssssTdddTssss/sssssTTTsssss/.sssssssssss./..SSSSSSSSS..",
            0.7f, 0.7f);
        break;
      // a glitch in a jar
      case "glitch":
        {
          string[] c = { "#FF4FD8", "#3CF2E0", "#B7FF4F", "#FFE24F" };
          int fr = (int)(t * 9);
          Mat in0 = Mat.Glow("#28324E"), gl = Mat.Glow("#A9C6DA");
          Kit.Lathe(in0, new float[] { 0, 3.8f, -0.6f, 4.4f, -8.2f, 4.4f, -9.4f, 3.4f, -10.0f, 3.4f });
          for (int i = 0; i < 13; i++) {
            float h1 = Hash(i * 3 + fr / (1 + i % 3)), h2 = Hash(i * 5 + 7 + fr / (1 + i % 4));
            Kit.Dot(Mat.Glow(c[i % 4]), -2.4f + 4.8f * h1, -1.6f - 6.2f * h2, 4.4f, i % 3 == 0 ? 3 : 1, i % 4 == 1
                ? 2 : 1, 3, 1 + i * 0.05f);
          }
          for (int i = -1; i < 2; i += 2) Kit.Line(gl, i * 4.6f, -1.0f, 0.4f, i * 4.6f, -8.4f, 0.4f, 1, 3, 5);
          Kit.Line(gl, -3.4f, -0.2f, 0.4f, 3.4f, -0.2f, 0.4f, 1, 3, 5);
          Kit.Lathe(C("#8C94A8", 2), new float[] { -9.8f, 3.9f, -11.8f, 3.9f });
          Kit.Dot(hi, -3.0f, -6.6f, 4.4f, 1, 2, 3, 3);
          break;
        }
      // a rainbow in a bottle
      case "rainbow":
        {
          Mat gl = C("#CFE6F5", 1), ed = Mat.Glow("#A9C6DA");
          Kit.Lathe(null, new float[] { -0.6f, 3.5f, -7.8f, 3.5f }, delegate(float a, float h, float f) {
            return Mat.Glow(RAIN[Math.Max(0, Math.Min(5, (int)((h + 7.8f) / 1.2f + 0.5f * S(a * TAU * 2 + t * 3))))]);
          });
          Kit.Lathe(gl, new float[] { 0, 3.6f, -0.7f, 3.8f });
          Kit.Lathe(gl, new float[] { -7.7f, 3.7f, -9.4f, 1.9f, -10.8f, 1.8f });
          for (int i = -1; i < 2; i += 2) Kit.Line(ed, i * 4.1f, -0.6f, 0.4f, i * 4.1f, -7.6f, 0.4f, 1, 3, 5);
          Cork(-10.6f, 1.9f);
          Kit.Dot(hi, -2.2f, -6.0f, 3.6f, 1, 3, 3, 3);
          break;
        }
      case "fish":
        {
          Mat a = C("#4FCBE0", 1), b = C("#A8F0F4", 1), o = C("#FF9A5A");
          float w0 = 1.6f * S(t * 9), q = Fr(t * 0.8f);
          Kit.TurnY(-10 * S(t * 9));
          Kit.Flap(o, 4.0f, -4.8f, 0, 8.2f, -8.2f, w0, 7.0f, -4.8f, w0 * 0.6f, 8.2f, -1.4f, w0);
          Kit.Flap(o, -1.6f, -7.8f, 0, 2.6f, -9.8f, 0, 3.0f, -7.0f, 0);
          Kit.Ball(null, -0.6f, -4.8f, 0, 5.6f, 3.7f, 2.2f, delegate(float x, float y, float z) {
            return x < -0.52f ? a : Fr(x * 2.1f + 0.2f) < 0.3f ? b : a;
          });
          Kit.Ball(o, 0.4f, -3.6f, 2.0f, 1.6f, 0.9f, 0.6f);
          Kit.Dot(hi, -3.6f, -5.6f, 1.8f, 2, 2, 3, 1);
          Kit.Dot(k, -4.0f, -5.2f, 1.8f, 1, 1, 3, 2);
          Kit.Dot(k, -5.8f, -4.0f, 0.8f, 1, 1, 3, 1);
          Kit.Dot(Mat.Glow("#CFF4FF"), -7.4f, -6.0f - 4.5f * q, 0, 1, 1);
          break;
        }
      case "boot":
        {
          Mat b = C("#8F5E34"), d = C("#4A321F"), l = Mat.Glow("#F0D8A8");
          Kit.Move(-0.8f, 0, 0);
          Kit.Box(d, -4.4f, -1.3f, -2.7f, 6.6f, 0, 2.7f);
          Kit.Lathe(b, new float[] { -1.2f, 2.9f, -4.0f, 2.8f, -11.0f, 3.1f }, null, true, 22, true);
          Kit.join = true;
          Kit.Ball(b, 1.8f, -2.6f, 0, 4.8f, 2.6f, 2.6f);
          Kit.join = false;
          Kit.Lathe(Mat.Glow("#2E1E12"), new float[] { -10.4f, 2.7f, -10.5f, 2.6f });
          Ring(C("#B98450"), 3.1f, 0.55f, -11.0f, 20);
          for (int i = 0; i < 3; i++)
            Kit.Line(l, 0.6f + (i == 0 ? 0.8f : 0), -5.0f - i * 1.8f, 2.7f, 3.0f, -5.6f - i * 1.8f, 1.4f, 1, 3);
          Kit.Dot(C("#C4704A"), -1.6f, -4.2f, 2.6f, 2, 2, 3, 0.8f);
          break;
        }
      // with a message in it
      case "bottle":
        {
          Mat gl = C("#8FD3B4", 1), p = Mat.Glow("#FFF6DF"), r = Mat.Glow("#E5484D"), ink = Mat.Glow("#C9B48A");
          Kit.TurnZ(-8);
          Kit.Lathe(gl, new float[] { 0, 3.2f, -0.6f, 3.8f, -7.0f, 3.8f, -9.0f, 1.8f, -11.2f, 1.7f });
          Kit.Dot(p, 0.2f, -4.0f, 3.8f, 4, 5, 3, 1);
          Kit.Dot(ink, 0.2f, -5.2f, 3.8f, 2, 1, 3, 1.4f);
          Kit.Dot(r, 0.2f, -3.2f, 3.8f, 4, 1, 3, 1.4f);
          Cork(-10.9f, 1.8f);
          Kit.Dot(hi, -2.8f, -5.6f, 3.4f, 1, 3, 3, 2);
          break;
        }
      // ---------- December ----------
      case "cane":
        {
          Mat r = C("#E5484D", 1), w = C("#FFFDF8", 1), g = C("#3DBA70");
          float px = 0, py = 0;
          bool jj = false;
          Kit.Move(-2.2f, 0, 0);
          for (int i = 1; i <= 24; i++) {
            float s0 = i / 24f * 16.6f, x = 0, y = -s0;
            if (s0 >= 9.4f) {
              float a = (s0 - 9.4f) / 2.3f;
              x = 2.3f - 2.3f * Co(a);
              y = -9.4f - 2.3f * S(a);
            }
            Kit.join = jj;
            Kit.Tube((i / 2) % 2 == 0 ? r : w, px, py, 0, x, y, 0, 1.3f, 1.3f, null, 10);
            jj = true;
            px = x;
            py = y;
          }
          Kit.join = false;
          Kit.Ball(g, -1.5f, -5.4f, 1.0f, 1.6f, 1.1f, 0.8f);
          Kit.Ball(g, 1.5f, -5.4f, 1.0f, 1.6f, 1.1f, 0.8f);
          Kit.Ball(Gold, 0, -5.4f, 1.5f, 0.8f);
          break;
        }
      case "bauble":
        {
          Mat r = C("#E03A44", 2), y = C("#FFD25A", 1), w = C("#FFF6EC", 1);
          Kit.Move(0, -12.4f, 0);
          Kit.TurnZ(7 * S(t * 2.1f));
          Kit.Move(0, 12.4f, 0);
          Kit.Ball(null, 0, -5.0f, 0, 5.0f, 5.0f, 5.0f, delegate(float x, float a, float z) {
            float q = Math.Abs(a - 0.05f);
            if (q < 0.15f) return Fr((float)Math.Atan2(z, x) / TAU * 9) < 0.4f ? y : w;
            return q < 0.25f ? y : r;
          });
          Kit.Lathe(Gold, new float[] { -9.6f, 1.7f, -11.0f, 1.5f });
          Kit.Push();
          Kit.Move(0, -12.0f, 0);
          Kit.TurnX(90);
          Ring(Gold, 1.0f, 0.35f, 0, 10);
          Kit.Pop();
          Kit.Dot(hi, -2.4f, -8.0f, 3.8f, 1, 2, 3, 2);
          break;
        }
      // the gingerbread Clawd
      case "ginger":
        {
          Mat b = C("#C07A3C"), w = Mat.Glow("#FFF6EC");
          Kit.Plate(b, -1.2f, 1.2f, -5.6f, -11.0f, 5.6f, -11.0f, 5.6f, -8.2f, 7.4f, -8.2f, 7.4f, -5.4f, 5.6f, -5.4f,
              5.6f, -2.8f, 4.9f, -2.8f, 4.9f, 0, 3.2f, 0, 3.2f, -2.8f, 2.0f, -2.8f, 2.0f, 0, 0.5f, 0, 0.5f, -2.8f,
              -0.5f, -2.8f, -0.5f, 0, -2.0f, 0, -2.0f, -2.8f, -3.2f, -2.8f, -3.2f, 0, -4.9f, 0, -4.9f, -2.8f, -5.6f,
              -2.8f, -5.6f, -5.4f, -7.4f, -5.4f, -7.4f, -8.2f, -5.6f, -8.2f);
          for (int i = -1; i < 2; i += 2) {
            Kit.Dot(w, i * 2.6f, -8.0f, 1.2f, 1, 2, 3, 1);
            Kit.Line(w, i * 6.4f, -7.6f, 1.2f, i * 6.4f, -6.0f, 1.2f, 1, 3);
          }
          Kit.Stamp("w...w/.www.", 0, -5.8f, 1.2f);
          Kit.Stamp("w.w.w.w.w/.w.w.w.w.", 0, -3.6f, 1.2f);
          Kit.Stamp("w.w.w.w.w", 0, -10.2f, 1.2f);
          break;
        }
      case "flake":
        {
          Mat i0 = Mat.Steps("#6FA8D8", "#8CC2EA", "#AEDAF6", "#D6EFFC", "#FFFFFF", "#FFFFFF", 2);
          Kit.Move(0, -6.6f, 0);
          Kit.TurnZ(t * 14);
          for (int i = 0; i < 6; i++) {
            Kit.Push();
            Kit.TurnZ(i * 60);
            Kit.Tube(i0, 0, 0, 0, 6.2f, 0, 0, 0.75f, 0.5f, null, 8);
            for (int j = -1; j < 2; j += 2) Kit.Tube(i0, 3.0f, 0, 0, 4.8f, j * 2.0f, 0, 0.5f, 0.4f, null, 8);
            Kit.Pop();
          }
          Kit.Ball(i0, 0, 0, 0, 1.6f);
          break;
        }
      case "bell":
        {
          Mat r = C("#E5484D");
          Kit.Move(0, -10.6f, 0);
          Kit.TurnZ(11 * S(t * 11) * Math.Max(0, S(t * 1.6f)));
          Kit.Move(0, 10.6f, 0);
          Kit.Ball(Gold, 0, -4.8f, 0, 4.9f, 4.8f, 4.9f);
          Kit.Push();
          Kit.Move(0, -5.0f, 0);
          Kit.Lathe(Mat.Dim(Gold), new float[] { 0.5f, 5.0f, 0.2f, 5.3f, -0.3f, 5.3f, -0.6f, 5.0f }, null, true, 28,
              true);
          Kit.Pop();
          Kit.Line(k, -2.2f, -2.4f, 4.0f, 2.2f, -2.4f, 4.0f, 1, 3, 1.2f);
          Kit.Dot(k, -2.6f, -2.6f, 3.8f, 1, 2, 3, 1.4f);
          Kit.Dot(k, 2.6f, -2.6f, 3.8f, 1, 2, 3, 1.4f);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            Kit.Move(i * 2.4f, -10.6f, 0.6f);
            Kit.TurnZ(i * -18);
            Kit.Ball(r, 0, 0, 0, 2.3f, 1.4f, 1.0f);
            Kit.Pop();
            Kit.Line(r, i * 0.6f, -10.0f, 1.4f, i * 2.6f, -7.6f, 3.0f, 2, 3);
          }
          Kit.Ball(r, 0, -10.6f, 1.0f, 1.1f);
          break;
        }
      case "mitten":
        {
          Mat r = C("#E5484D"), w = C("#FFF6EC");
          Kit.TurnZ(8);
          Kit.Tube(r, 2.2f, -4.4f, 0, 4.8f, -7.4f, 0, 1.6f, 1.5f);
          Kit.join = true;
          Kit.Ball(r, 4.8f, -7.4f, 0, 1.5f);
          Kit.Ball(r, -0.4f, -7.4f, 0, 3.9f, 4.9f, 2.2f);
          Kit.join = false;
          Kit.Push();
          Kit.Stretch(1, 1, 0.66f);
          Kit.Lathe(null, new float[] { 0, 3.7f, -3.2f, 3.8f }, delegate(float a, float h, float f) {
            return Fr(a * 11) < 0.3f ? Mat.Dim(w) : w;
          });
          Kit.Pop();
          Kit.Stamp("..w../w.w.w/.www./w.w.w/..w..", -0.8f, -7.8f, 2.2f);
          break;
        }
    }
  }
}
