// Clawd the desktop pet: the things he finds and shows (the list is in clawd_pet_life.cs), each one a small solid model on his own
// pixel size. x = right, y = down, z = towards you; the thing stands on 0,0,0 and is 9 to 13 units high.
// The first half: what gets lost on a computer. The second half is clawd_pet_finds2.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Things {
  static float[] Oval(float cx, float cy, float rx, float ry, int n) {
    float[] o = new float[2 * n];
    for (int i = 0; i < n; i++) {
      o[2 * i] = cx + rx * Co(i * TAU / n);
      o[2 * i + 1] = cy + ry * S(i * TAU / n);
    }
    return o;
  }
  static float[] StarOf(float cx, float cy, float big, float small, int n) {
    float[] o = new float[4 * n];
    for (int i = 0; i < 2 * n; i++) {
      float a = -TAU / 4 + i * TAU / (2 * n), r = i % 2 == 0 ? big : small;
      o[2 * i] = cx + r * Co(a);
      o[2 * i + 1] = cy + r * S(a);
    }
    return o;
  }
  // a turned shape that looks at us: how near, how wide, how near, how wide ... from the back to the front
  static void Flat(Mat mt, float cx, float cy, float cz, params float[] pr) {
    Kit.Push();
    Kit.Move(cx, cy, cz);
    Kit.TurnX(90);
    Kit.Lathe(mt, pr, null, true, 24);
    Kit.Pop();
  }
  static float Hash(int i) { return Fr(S(i * 127.1f) * 43758.5f); }
  static readonly string[] RAIN = { "#FF5A5F", "#FF9F45", "#FFE066", "#5BD67A", "#4FA8FF", "#A97BFF" };
  static void Cork(float y, float r) { Kit.Lathe(C("#B98A5A"), new float[] { y, r * 0.92f, y - 2.2f, r * 1.05f }); }
  static void Jar(string col, float thick, params float[] pr) {
    Kit.Glass(thick, 0.75f);
    Kit.Lathe(C(col, 1), pr);
    Kit.Glass(0);
  }
  static void Glint(float x, float y, float z) {
    Mat hi = Mat.Glow("#FFFFFF");
    for (int i = -1; i < 2; i++) {
      Kit.Dot(hi, x + i, y, z, 1, 1, 3, 4);
      if (i != 0) Kit.Dot(hi, x, y + i, z, 1, 1, 3, 4);
    }
  }

  static readonly HashSet<string> FINDS =
      new HashSet<string>(( "marble button clip esc cursor cookie dust pixel pin usb battery sticky idea comma disc pencil bug hourglass magnet sock dice greg car ball pizza mug " +
      "mushroom cactus clover shell acorn leaf moon ufo note floppy coins gem mixtape egg trophy compass banana oldkey feather flower snail star golden whale " +
      "duck print glitch rainbow fish boot bottle cane bauble ginger flake bell mitten").Split(' '));
  public static bool HasFind(string id) { return id != null && FINDS.Contains(id); }
  public static void Find(string id) { if (!FindDesk(id)) FindFar(id); }

  static bool FindDesk(string id) {
    Mat hi = Mat.Glow("#FFFFFF"), k = Mat.Glow("#1B1B22");
    switch (id) {
      case "marble":
        {
          Mat b = C("#3F74E0", 2), l = C("#7FC4FF", 2), w = C("#EAF6FF", 2);
          Kit.Ball(null, 0, -5.4f, 0, 5.4f, 5.4f, 5.4f, delegate(float x, float y, float z) {
            float q = Fr(y * 0.62f + S(x * 2.4f + z * 1.4f + t * 0.8f) * 0.2f + x * 0.35f + 0.1f);
            return q < 0.15f ? w : q < 0.36f ? l : b;
          });
          Kit.Dot(hi, -2.2f, -8.6f, 4.4f, 2, 1, 3, 3);
          Kit.Dot(hi, -3.2f, -7.6f, 4.4f, 1, 1, 3, 3);
          return true;
        }
      case "button":
        {
          Mat r = C("#E5484D", 1), h = Mat.Glow("#5A141C");
          Flat(r, 0, -5.5f, 0, -1.2f, 4.6f, -0.9f, 5.4f, 0.6f, 5.5f, 1.3f, 4.9f, 1.2f, 4.1f, 0.8f, 4.0f);
          for (int i = 0; i < 4; i++)
            Kit.Dot(h, i % 2 == 0 ? -1.7f : 1.7f, i < 2 ? -7.1f : -3.7f, 1.0f, 2, 2, 3, 0.8f);
          return true;
        }
      case "clip":
        Kit.Card("..WWG../.W...G./W..W..g/W.W.G.g/W.W.G.g/W.W.G.g/W.W.G.g/W.W.G.g/W.W.G.g/..W.G.g/..W...g/..W...g/...Ggg.",
            0.5f, 0.5f);
        return true;
      case "esc":
        Kit.Box(C("#8A92A8"), -7, -10.4f, -2.4f, 7, 0, 0);
        Kit.Box(C("#C6CDDC"), -6.3f, -9.9f, 0, 6.3f, -0.9f, 1.0f);
        Kit.Box(C("#F2F5FB"), -5.8f, -9.6f, 1.0f, 5.8f, -1.8f, 2.4f);
        Kit.Stamp("kkk.kkk.kkk/k...k...k../kk..kkk.k../k.....k.k../kkk.kkk.kkk", 0, -5.8f, 2.4f, false, 3);
        return true;
      case "cursor":
        Kit.Move(-4.6f, -14.4f, 0);
        Kit.Grow(0.56f);
        Pointer(false, 0);
        return true;
      case "cookie":
        {
          Mat b = C("#D6A05C"), d = Mat.Glow("#5A3218"), d2 = Mat.Glow("#8A5A34"), cr = Mat.Glow("#E9C48A");
          float[] o = new float[72];
          float cx = 5.2f * Co(-0.85f), cy = 5.2f * S(-0.85f);
          // a round cookie with a bite out of its upper right side
          for (int i = 0; i < 36; i++) {
            float a = i * TAU / 36, r = 5.6f + 0.25f * S(i * 2.4f), pr = Co(a) * cx + S(a) * cy, q =
                2.7f * 2.7f - (cx * cx + cy * cy - pr * pr);
            if (q > 0 && pr > 0) r = Math.Min(r, pr - (float)Math.Sqrt(q));
            o[2 * i] = r * Co(a);
            o[2 * i + 1] = r * S(a) - 5.6f;
          }
          Kit.Plate(b, -1.1f, 1.1f, o);
          float[] c = { -2.6f, -8.2f, 0.4f, -7.0f, -3.2f, -4.6f, 0.2f, -3.6f, 3.0f, -4.6f, -1.2f, -1.6f, 2.4f,
              -1.9f };
          for (int i = 0; i < 7; i++) {
            Kit.Dot(d, c[2 * i], c[2 * i + 1], 1.1f, 2, 1 + i % 2, 3, 0.6f);
            Kit.Dot(d2, c[2 * i] - 0.6f, c[2 * i + 1] - 0.4f, 1.1f, 1, 1, 3, 0.9f);
          }
          for (int i = 0; i < 6; i++)
            Kit.Dot(cr, 4.4f * S(i * 2.1f), -5.6f + 4.2f * Co(i * 2.7f), 1.1f, 1, 1, 3, 0.5f);
          return true;
        }
      // the dust bunny: ears, two eyes, a nose, and fluff that never lies still
      case "dust":
        {
          Mat g = C("#A4ABBD"), l = C("#C6CCDA"), p = Mat.Glow("#F3A0B0"), f1 = Mat.Glow("#D9DEE9");
          float b = 0.25f * S(t * 5);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            Kit.Move(i * 1.9f, -7.4f, -0.4f);
            Kit.TurnZ(i * (12 + 5 * S(t * 3 + i)));
            Kit.Ball(g, 0, -2.6f, 0, 1.2f, 3.0f, 0.9f);
            Kit.Ball(p, 0, -2.5f, 0.5f, 0.6f, 2.0f, 0.6f);
            Kit.Pop();
          }
          Kit.Ball(null, 0, -4.2f - b, 0, 5.6f, 4.2f + b, 4.4f, delegate(float x, float y, float z) {
            return Fr(S(x * 7.3f + y * 11.1f) * 9.7f + z * 3.1f) < 0.35f ? l : g;
          });
          for (int i = 0; i < 14; i++) {
            float a = i * TAU / 14 + 0.2f * S(t * 2 + i);
            Kit.Dot(f1, 5.9f * Co(a), -4.2f + 4.6f * S(a), 0.5f, 1, 1, 3, 1);
          }
          for (int i = -1; i < 2; i += 2) {
            Kit.Dot(k, i * 1.9f, -5.0f, 4.0f, 1, 2, 3, 1.4f);
            Kit.Dot(hi, i * 1.9f - 0.4f, -5.8f, 4.0f, 1, 1, 3, 1.6f);
          }
          Kit.Dot(p, 0, -3.8f, 4.4f, 1, 1, 3, 1.4f);
          return true;
        }
      case "pixel":
        Kit.TurnY(16);
        Kit.Box(Mat.Steps("#0B0B10", "#15151C", "#20202A", "#2C2C39", "#3E3E50", "#77778E", 1), -4.8f, -9.6f, -4.8f,
            4.8f, 0, 4.8f);
        Kit.Stamp("G.G.G.G/.G...G./G.G.G.G", 0, -6.4f, 4.8f);
        Kit.Stamp(".GGG./G...G", 0, -2.6f, 4.8f);
        if (Fr(t * 0.4f) < 0.06f) Kit.Dot(Mat.Glow("#5BD67A"), 3.4f, -8.4f, 4.8f, 1, 1, 3, 1);
        return true;
      case "pin":
        {
          Mat r = C("#E5484D", 2);
          Kit.Move(-2.0f, 0, 0);
          Kit.TurnZ(20);
          Kit.Tube(Iron, 0, 0, 0, 0, -5.4f, 0, 0.35f, 0.55f, null, 8);
          Kit.Lathe(r, new float[] { -4.8f, 3.4f, -5.6f, 3.6f, -6.4f, 1.7f, -8.8f, 1.6f, -9.8f, 3.4f, -11.2f, 3.5f,
              -11.8f, 2.6f });
          return true;
        }
      case "usb":
        {
          Mat b = C("#3F7FD8", 1), w = Mat.Glow("#EAF3FF"), kk = Mat.Glow("#2A3044");
          Kit.Box(Iron, -2.6f, -12.8f, -1.2f, 2.6f, -8.2f, 1.2f);
          for (int i = -1; i < 2; i += 2) Kit.Dot(kk, i * 1.3f, -10.8f, 1.2f, 1, 2, 3, 0.7f);
          Kit.Box(b, -3.9f, -8.6f, -1.9f, 3.9f, 0, 1.9f);
          Kit.Dot(w, 0, -2.8f, 1.9f, 5, 3, 3, 0.7f);
          Kit.Dot(Mat.Glow("#8C9AC0"), 0, -2.8f, 1.9f, 3, 1, 3, 0.9f);
          Kit.Dot(S(t * 9) > 0 ? Mat.Glow("#7CFF9A") : Mat.Glow("#2E7A48"), 2.0f, -6.6f, 1.9f, 1, 1, 3, 0.7f);
          return true;
        }
      case "battery":
        {
          Mat kk = Mat.Steps("#121218", "#1C1C25", "#282834", "#363645", "#50506A", "#A0A0BC", 2), cu =
              C("#D98A3A", 2), y = Mat.Glow("#FFE27A");
          Kit.TurnZ(8);
          Kit.Lathe(null, new float[] { 0, 3.3f, -10.2f, 3.3f }, delegate(float a, float h, float f) {
            return h < -6.6f ? cu : kk;
          });
          Kit.Lathe(Iron, new float[] { -10.2f, 1.3f, -11.6f, 1.3f });
          Kit.Stamp(".w./www/.w.", 0, -8.4f, 3.3f);
          Kit.Dot(y, -0.5f, -3.6f, 3.3f, 1, 3, 3, 1);
          Kit.Dot(y, 0.6f, -2.4f, 3.3f, 1, 3, 3, 1);
          return true;
        }
      // nobody can read it any more
      case "sticky":
        {
          Mat y = C("#FFE066"), d = C("#E3B62E"), li = Mat.Glow("#F2CB45"), ink = Mat.Glow("#B98A22");
          float w0 = 0.6f * S(t * 2.2f);
          Kit.TurnZ(-6);
          Kit.Cloth(null, 12, 12, delegate(float u, float v) {
            float c = Math.Max(0, u + v - 1.25f);
            return new V3((u - 0.5f) * 11.4f - c * c * 3.2f, -11.4f + v * 11.4f - c * c * 4.2f, c * (4.6f + w0) +
                0.4f * v);
          }, delegate(float u, float v, float f) {
            return f <= 0 ? d : v < 0.16f ? li : u > 0.14f
                && (Math.Abs(v - 0.36f) < 0.045f && u < 0.80f || Math.Abs(v - 0.58f) < 0.045f && u < 0.66f
                || Math.Abs(v - 0.80f) < 0.045f && u < 0.40f) ? ink : y;
          });
          return true;
        }
      case "idea":
        {
          Mat y = C("#FFE27A", 2), ray = Mat.Glow("#FFF1A8");
          Kit.Ball(y, 0, -8.0f, 0, 4.2f, 4.2f, 4.2f);
          Kit.join = true;
          Kit.Lathe(y, new float[] { -5.4f, 3.4f, -3.2f, 2.0f });
          Kit.join = false;
          Kit.Lathe(Iron, new float[] { -3.4f, 1.9f, -2.8f, 2.2f, -2.2f, 1.8f, -1.6f, 2.2f, -1.0f, 1.7f, -0.2f,
              0.8f });
          Kit.Stamp("o.o.o/.o.o.", 0, -7.6f, 4.2f);
          Kit.Dot(hi, -2.0f, -10.4f, 3.6f, 1, 2, 3, 1);
          for (int i = 0; i < 5; i++) {
            float a = -TAU / 4 + (i - 2) * 0.66f;
            if (S(t * 6 + i * 2.2f) > -0.45f)
              Kit.Line(ray, 5.8f * Co(a), -8.0f + 5.8f * S(a), 0, 7.4f * Co(a), -8.0f + 7.4f * S(a), 0, 1, 3);
          }
          return true;
        }
      case "comma":
        {
          Mat b = Mat.Steps("#2A2E5C", "#3A4182", "#4E58A8", "#6672CC", "#8E9AF0", "#E2E6FF", 1);
          Kit.Ball(b, 0, -8.2f, 0, 3.7f, 3.5f, 2.8f);
          Kit.join = true;
          Kit.Pipe(b, 2.6f, 0.5f, 1.4f, -7.4f, 0, 2.4f, -5.2f, 0, 1.9f, -3.0f, 0, 0.4f, -1.2f, 0, -1.8f, 0, 0);
          Kit.join = false;
          return true;
        }
      case "disc":
        {
          Mat s0 = Mat.Glow("#D5DBE8"), s1 = Mat.Glow("#EEF2FA"), rim = Mat.Glow("#A9B2C6");
          Kit.wall = Iron;
          Kit.Plate(null, delegate(float x, float y, float f) {
            float dx = x, dy = y + 6.0f, r = (float)Math.Sqrt(dx * dx + dy * dy);
            if (r < 1.1f) return null;
            if (r < 2.3f) return r < 1.7f ? rim : s1;
            if (r > 5.4f) return rim;
            float a = Fr((float)Math.Atan2(dy, dx) / TAU * 2 + t * 0.12f);
            return a < 0.42f ? Mat.Glow(RAIN[(int)(a / 0.07f) % 6]) : a < 0.6f ? s1 : s0;
          }, -0.4f, 0.4f, Oval(0, -6.0f, 6.0f, 6.0f, 36));
          return true;
        }
      case "pencil":
        {
          Mat y = C("#FFC933", 1), y2 = C("#E09A1E", 1), wd = C("#F0CFA0"), pk = C("#FF8FA8");
          Kit.Move(-4.6f, -0.4f, 0);
          Kit.TurnZ(-42);
          Kit.Tube(k, 0, 0, 0, 0.9f, 0, 0, 0.2f, 0.6f, null, 8);
          Kit.Tube(wd, 0.8f, 0, 0, 3.0f, 0, 0, 0.55f, 1.7f, null, 8);
          Kit.Tube(null, 3.0f, 0, 0, 10.6f, 0, 0, 1.7f, 1.7f, delegate(float a, float h, float f) {
            return (int)(a * 6) % 2 == 0 ? y : y2;
          }, 6);
          Kit.Tube(Iron, 10.6f, 0, 0, 12.0f, 0, 0, 1.85f, 1.85f);
          Kit.Tube(pk, 12.0f, 0, 0, 13.8f, 0, 0, 1.6f, 1.4f);
          return true;
        }
      case "bug":
        Kit.Move(-0.6f, 0, 0);
        Kit.TurnY(34);
        Bug(1.45f, false);
        return true;
      case "hourglass":
        {
          Mat w = C("#A8703A"), gl = C("#CFE6F5", 1), sd = Mat.Glow("#F2C24C");
          float q = Fr(t * 0.05f), full = -7.0f - 3.6f * (1 - q), heap = -1.4f - 3.2f * q;
          Kit.Lathe(w, new float[] { 0, 4.7f, -1.4f, 4.7f });
          Kit.Lathe(w, new float[] { -11.6f, 4.7f, -13.0f, 4.7f });
          for (int i = -1; i < 2; i += 2)
            Kit.Tube(w, i * 4.1f, -1.2f, -0.4f, i * 4.1f, -11.8f, -0.4f, 0.5f, 0.5f, null, 8);
          Kit.Lathe(null, new float[] { -1.4f, 2.9f, -3.6f, 2.8f, -5.6f, 1.1f, -6.5f, 0.6f, -7.4f, 1.1f, -9.4f, 2.8f,
              -11.6f, 2.9f }, delegate(float a, float h, float f) {
                return h > heap || h > full && h < -6.6f ? sd : gl;
              });
          if (q < 0.95f)
            for (int i = 0; i < 4; i++)
              if (-6.2f + i * 1.2f < heap) Kit.Dot(sd, 0, -6.2f + i * 1.2f, 2.9f, 1, 1, 3, 1);
          Kit.Dot(hi, -1.5f, -10.2f, 2.8f, 1, 2, 3, 1);
          return true;
        }
      case "magnet":
        {
          Mat r = C("#E5484D", 1), y = Mat.Glow("#BFE8FF");
          float[] q = new float[13 * 3];
          q[0] = -3.5f;
          q[1] = -8.0f;
          q[36] = 3.5f;
          q[37] = -8.0f;
          for (int i = 0; i < 11; i++) {
            float a = i * 3.14159f / 10;
            q[3 * i + 3] = -3.5f * Co(a);
            q[3 * i + 4] = -5.4f + 3.5f * S(a);
          }
          Kit.Pipe(r, 1.8f, 1.8f, q);
          for (int i = -1; i < 2; i += 2) Kit.Tube(Iron, i * 3.5f, -7.8f, 0, i * 3.5f, -10.8f, 0, 1.9f, 1.9f);
          if (S(t * 7) > 0) {
            Kit.Line(y, -1.0f, -12.6f, 0, 1.0f, -12.0f, 0, 1, 3);
            Kit.Dot(y, -3.4f, -12.8f, 0, 1, 1);
          } else {
            Kit.Line(y, 1.2f, -12.8f, 0, -0.8f, -11.8f, 0, 1, 3);
            Kit.Dot(y, 3.6f, -12.8f, 0, 1, 1);
          }
          return true;
        }
      case "sock":
        {
          Mat w = C("#F4F1FF"), r = C("#E5484D"), b = C("#4C8DFF");
          Pat st = delegate(float a, float h, float f) { return Fr(h / 3.4f) < 0.5f ? w : r; };
          Kit.Move(-1.0f, 0, 0);
          Kit.Tube(null, -1.4f, -3.2f, 0, -1.4f, -11.4f, 0, 2.5f, 2.6f, st);
          Kit.Tube(w, -1.4f, -10.8f, 0, -1.4f, -12.4f, 0, 2.9f, 2.9f);
          Kit.Tube(null, -0.6f, -2.6f, 0, 4.4f, -2.0f, 0, 2.5f, 2.1f, st);
          Kit.Ball(b, -1.6f, -2.7f, 0, 2.8f, 2.7f, 2.6f);
          Kit.Ball(b, 4.7f, -2.0f, 0, 2.3f, 2.0f, 2.2f);
          return true;
        }
      case "dice":
        {
          Mat w = C("#FAFBFF", 1);
          Kit.Box(w, -5.0f, -10.0f, -5.0f, 5.0f, 0, 5.0f);
          Kit.Stamp("kk....kk/kk....kk/......../...rr.../...rr.../......../kk....kk/kk....kk", 0, -5.0f, 5.0f, false,
              3);
          return true;
        }
      // the pebble with the wobbly eyes
      case "greg":
        {
          Mat g = C("#A3A9B8"), d = C("#8A90A2"), sp = C("#C9CEDA");
          Kit.Ball(null, 0, -3.8f, 0, 6.0f, 3.9f, 4.2f, delegate(float x, float y, float z) {
            return Fr(S(x * 5.1f + y * 8.3f + z * 3.7f) * 7.3f) < 0.14f ? sp : y > 0.45f ? d : g;
          });
          Kit.join = true;
          Kit.Ball(g, -1.6f, -5.8f, -0.4f, 3.8f, 2.9f, 3.2f);
          Kit.Ball(g, 3.4f, -3.0f, 0.6f, 2.8f, 2.6f, 2.8f);
          Kit.join = false;
          float gx = 0.8f * S(t * 2.7f), gy = 0.6f * Co(t * 3.4f);
          Mat ew = Mat.Glow("#FFFFFF");
          for (int i = -1; i < 2; i += 2) {
            Kit.Dot(ew, i * 2.2f, -5.4f, 4.4f, 3, 3, 3, 3);
            Kit.Dot(k, i * 2.2f + gx, -5.2f + gy, 4.4f, 1, 2, 3, 3.4f);
          }
          Kit.Dot(Mat.Glow("#4A5064"), 0, -2.0f, 4.4f, 3, 1, 3, 3);
          return true;
        }
      case "car":
        {
          Mat r = C("#E5484D", 1), gl = Mat.Glow("#BFE8FF"), y = Mat.Glow("#FFE27A"), w = C("#F4F6FB");
          Kit.TurnY(26);
          Kit.Box(r, -6.6f, -5.2f, -3.0f, 6.6f, -1.6f, 3.0f);
          Kit.Box(null, -4.0f, -8.4f, -2.5f, 2.6f, -5.2f, 2.5f, delegate(float a, float b, float f) {
            return b < -7.6f || f == 4 ? r : f < 2 && Math.Abs(a + 0.8f) < 0.5f ? r : gl;
          });
          Kit.Box(w, -6.7f, -3.8f, -3.1f, 6.7f, -3.1f, 3.1f);
          for (int i = -1; i < 2; i += 2)
            for (int j = -1; j < 2; j += 2) {
              Kit.Push();
              Kit.Move(i * 3.9f, -1.8f, j * 3.0f);
              Kit.TurnX(90);
              Kit.Lathe(Black, new float[] { -0.8f, 1.8f, 0.8f, 1.8f }, null, true, 16);
              Kit.Lathe(Iron, new float[] { 0.8f, 0.9f, 1.0f, 0.8f }, null, true, 12);
              Kit.Pop();
              Kit.Dot(i > 0 ? y : Mat.Glow("#FF8A8A"), i * 6.6f, -4.4f, j * 1.9f, 1, 1, 3, 1);
            }
          return true;
        }
      case "ball":
        Football(5.0f, t * 26);
        return true;
      case "pizza":
        {
          Mat ch = C("#FFC94A", 1), cr = C("#CF9150"), pe = C("#D2333C"), ol = Mat.Glow("#3A8F4A"), dk =
              Mat.Glow("#A51F2A");
          Kit.TurnZ(-8);
          Kit.Plate(ch, -0.8f, 0.8f, -5.4f, -10.6f, 5.4f, -10.6f, 0.3f, 0, -0.3f, 0);
          Kit.Tube(cr, -6.0f, -11.2f, 0, 6.0f, -11.2f, 0, 1.6f, 1.6f);
          Kit.Ball(cr, -6.0f, -11.2f, 0, 1.6f);
          Kit.Ball(cr, 6.0f, -11.2f, 0, 1.6f);
          float[] c = { -2.3f, -8.2f, 2.1f, -7.4f, -0.1f, -4.4f };
          for (int i = 0; i < 3; i++) {
            Flat(pe, c[2 * i], c[2 * i + 1], 0.8f, 0, 1.6f, 0.5f, 1.5f);
            Kit.Dot(dk, c[2 * i] + 0.4f, c[2 * i + 1] + 0.4f, 1.3f, 1, 1, 3, 0.8f);
          }
          Kit.Dot(ol, 0.2f, -8.8f, 0.8f, 1, 1);
          Kit.Dot(ol, 1.6f, -5.0f, 0.8f, 1, 1);
          Kit.Dot(ol, -1.9f, -5.8f, 0.8f, 1, 1);
          // the cheese ran, a day ago
          Kit.Tube(ch, 2.2f, -5.6f, 0.4f, 2.2f, -3.0f, 0.4f, 0.7f, 0.5f, null, 8);
          return true;
        }
      case "mug":
        {
          Mat c = Mat.Glow("#6B3F22"), m = Mat.Glow("#FFF4E4");
          Kit.Move(-1.2f, 0, 0);
          Kit.Nod(8);
          Kit.Lathe(White, new float[] { 0, 3.3f, -0.5f, 3.9f, -8.2f, 4.1f }, null, true, 24, true);
          Kit.Lathe(c, new float[] { -7.0f, 3.7f, -7.1f, 3.6f });
          Kit.Ball(m, 1.0f, -7.4f, 1.2f, 1.2f, 0.8f, 1.2f);
          Kit.Ball(m, -1.4f, -7.4f, -0.4f, 1.1f, 0.8f, 1.1f);
          Ring(White, 4.0f, 0.45f, -8.2f, 22);
          Kit.Pipe(White, 0.75f, 0.75f, 3.8f, -6.8f, 0, 6.2f, -7.0f, 0, 7.2f, -5.0f, 0, 6.2f, -2.6f, 0, 3.7f, -2.0f,
              0);
          Kit.Stamp(".r.r./rrrrr/rrrrr/.rrr./..r..", 0, -3.6f, 4.0f);
          for (int i = 0; i < 2; i++) {
            float q = Fr(t * 0.5f + i * 0.5f);
            V3 a = Kit.At(-1 + i * 2, -9.4f - q * 4, 0);
            int x = (int)Math.Floor(a.x + 1.2f * S(t * 2.6f + i * 2 + q * 3));
            Kit.Film(x, (int)Math.Floor(a.y), 40, 0xFFFFFF, 0.6f * (1 - q));
            Kit.Film(x, (int)Math.Floor(a.y) + 1, 40, 0xFFFFFF, 0.4f * (1 - q));
          }
          return true;
        }
    }
    return false;
  }
}
