// Clawd the desktop pet: another colour for him for a while: red from chili, black from a bang, blue from the cold, gold, stone,
// or nothing at all but his eyes. The light and dark sides stay, only the colour changes, so it is painted over his finished
// picture before that is turned (clawd_pet_draw.cs, Render). Guard takes it off again at the end of every story.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

class Skin {
  // mix: 0 = his own colour, 1 = all of the new one. where: a pattern (x, y in picture pixels from the middle of his hips, y up)
  public string n;
  public float from, to = 1.1f, mix = 1;
  int[] ramp;
  public int eye;
  public bool none;
  public readonly HashSet<int> made = new HashSet<int>();
  public Func<int, int, bool> where;
  static readonly Dictionary<string, string[]> SETS = new Dictionary<string,
      string[]> { { "red", new string[] { "#7E1118", "#B51F26", "#E23A34", "#FF6A52", "" } },
      { "soot", new string[] { "#15151A", "#1F1F26", "#2B2B33", "#3D3D47", "#FFFFFF" } },
      { "ice", new string[] { "#4F9CC9", "#7CC4E8", "#A9E0F7", "#E2F7FF", "#1D3F5C" } },
      { "gold", new string[] { "#8A5A12", "#C98A1E", "#F2BE3C", "#FFE78F", "#5A3606" } },
      { "stone", new string[] { "#5D6472", "#7F8798", "#A2AABA", "#C6CDDA", "#3A3F4B" } },
      { "green", new string[] { "#4C7A35", "#6B9E48", "#8DBE62", "#B3DB85", "" } },
      { "white", new string[] { "#9FA9C4", "#C8D0E4", "#E9EDF8", "#FFFFFF", "" } },
      { "blue", new string[] { "#1F4FA8", "#3A72D6", "#5B97F2", "#8FBCFF", "" } },
      { "pink", new string[] { "#B8457A", "#DB6A9D", "#F58FBC", "#FFBDD9", "" } },
      { "purple", new string[] { "#5B3FA0", "#7A5BC4", "#9B7DE3", "#C3ACFA", "" } },
      { "yellow", new string[] { "#B8860F", "#DDAA1F", "#FFCB3D", "#FFE68A", "" } },
      { "mud", new string[] { "#3F2A18", "#573B22", "#6F4D2E", "#8A6540", "" } }, { "none", null } };
  public static Skin Of(string n) {
    Skin k = new Skin();
    k.n = n;
    string[] c = SETS[n];
    if (c == null) {
      k.none = true;
      return k;
    }
    k.ramp = new int[4];
    for (int i = 0; i < 4; i++) k.ramp[i] = Ink.Hex(c[i]).ToArgb();
    k.eye = c[4] == "" ? 0 : Ink.Hex(c[4]).ToArgb();
    return k;
  }
  public static readonly int INKED = Ink.INK.ToArgb();
  static int Blend(int a, int b, float k) {
    return unchecked((int)0xFF000000) | (int)(((a >> 16) & 255) * (1 - k) +
        ((b >> 16) & 255) * k) << 16 | (int)(((a >> 8) & 255) * (1 - k) +
        ((b >> 8) & 255) * k) << 8 | (int)((a & 255) * (1 - k) + (b & 255) * k);
  }
  // his own oranges, whatever the light: from #9E480C to #FFA24D
  public static bool His(int v) { return Mine(v); }
  static bool Mine(int v) {
    int r = (v >> 16) & 255, g = (v >> 8) & 255, b = v & 255;
    return r >= 0x90 && g * 100 > r * 44 && g * 100 < r * 65 && b * 100 > r * 6 && b * 100 < r * 31;
  }
  // the face is stamped on afterwards (Put in clawd_pet_draw.cs): it may go on every colour of his, on this one too. What of it is drawn there
  public bool Face(int under, bool his) { return none ? under == 0 || his : his || made.Contains(under); }
  // on black the eyes are white, and the glint in them is black
  public int Eye(int under, int v) {
    if (eye == 0 || mix <= 0.5f || !made.Contains(under)) return v;
    int r = (v >> 16) & 255, g = (v >> 8) & 255, b = v & 255;
    return r < 64 && g < 64 && b < 72 ? eye : r > 230 && g > 230 && b > 230 ? INKED : v;
  }
  // px: his picture, S wide; l, t, r, m = where something is; hy = his hips, high = how tall the body is over them
  public void On(int[] px, int S, int l, int t, int r, int m, int hy, int high) {
    int foot = m, last = 0;
    made.Clear();
    float tall = Math.Max(1, foot - (hy - high) + 1);
    for (int y = t; y <= m; y++) {
      float up = (foot - y) / tall;
      if (up < from || up > to) continue;
      for (int x = l; x <= r; x++) {
        int i = y * S + x, v = px[i];
        if (v == 0) continue;
        if (v == INKED && eye != 0 && mix > 0.5f && y > hy - high && y < hy) {
          px[i] = eye;
          continue;
        }
        if (!Mine(v) || where != null && !where(x - S / 2, hy - y)) continue;
        if (none) {
          px[i] = 0;
          continue;
        }
        float q = Math.Max(0, Math.Min(2.999f, (((v >> 16) & 255) - 0x98) / (float)(0xFF - 0x98) * 3));
        int a = (int)q, c = Blend(ramp[a], ramp[a + 1], (float)Math.Round((q - a) * 3) / 3);
        c = mix >= 1 ? c : Blend(v, c, mix);
        px[i] = c;
        if (c != last) {
          last = c;
          made.Add(c);
        }
      }
    }
  }
}
partial class Buddy {
  public Skin skin;
}
