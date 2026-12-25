// Clawd the desktop pet: more solid things for his paws and his lap (the long quiet acts of clawd_pet_quiet.cs). The same Kit and
// the same pixel size as he has himself; how it works: top of clawd_pet_gear.cs and clawd_pet_solid.cs.
//   Held: 0,0,0 = his paw, x forward, y down, z away from his middle.      Prop: 0,0,0 = his middle, feet = how deep the floor is.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;

static partial class Things {
  static float Cl1(float a) { return Math.Max(0, Math.Min(1, a)); }
  // for the picture tests
  public static readonly string[] MORE = { "icecream", "globe", "map", "map2", "popcorn", "phone", "apple", "stick",
      "lantern", "wand", "letter", "pad", "xtree", "xball", "xstar", "xlights", "xsheet", "xpunch" };

  static void Held2(string it, float amt) {
    switch (it) {
      // a waffle cone with three scoops, eaten from the top. amt 1 = all of it, 0 = nothing left
      case "icecream":
        {
          Mat w = C("#DDA45C"), d = C("#A9713A");
          float a = Cl1(amt), cone = Cl1(a / 0.24f), n = Cl1((a - 0.24f) / 0.76f) * 3;
          string[] c = { "#FF9DBC", "#FFF0D0", "#8A5532" };
          Kit.Move(0.5f, 3.2f, 0);
          if (a <= 0.02f) break;
          Kit.Lathe(null, new float[] { 0, 0.3f, -6.4f * cone, 0.3f + 2.4f * cone },
              delegate(float u, float h, float f) {
                return Fr(u * 7 + h * 0.34f) < 0.2f || Fr(u * 7 - h * 0.34f) < 0.2f ? d : w;
              });
          if (n <= 0) break;
          for (int i = 0; i < 3; i++) {
            float q = Cl1(n - i);
            if (q <= 0) break;
            float r = (2.95f - 0.32f * i) * (0.6f + 0.4f * q), y = -6.9f - 2.7f * i - 0.5f * q;
            Mat m = C(c[i]);
            Kit.Ball(m, 0, y, 0, r, r * 0.9f, r);
            if (i == 0) {
              Kit.join = true;
              for (int j = 0; j < 7; j++) Kit.Ball(m, 2.2f * Co(j * 0.9f), -6.2f, 2.2f * S(j * 0.9f), 0.8f);
              Kit.join = false;
            }
          }
          if (n > 2.6f) Kit.Ball(C("#E5484D", 1), 0, -15.4f, 0, 0.95f);
          break;
        }
      // amt = how much snow is still in the air
      case "globe":
        Kit.Move(2.6f, 2.6f, 1.0f);
        Kit.Facing(1);
        Kit.Whole();
        Kit.TurnY(-home.Lean3());
        Kit.Card(GlobePic(amt), 0.6f, 1.4f);
        break;
      case "map":
      case "map2":
        Kit.Move(0.4f, 3.6f, 1.6f);
        Kit.Facing(1);
        Kit.Whole();
        Kit.TurnY(-home.Lean3());
        Kit.Card(MapPic(it == "map2", amt), 0.35f, 0.35f);
        break;
      // a striped box; amt = how much is left
      case "popcorn":
        {
          Mat r = C("#E5484D"), p = C("#FFF0C2"), y = C("#FFD98A");
          float a = Cl1(amt);
          Kit.Move(0.6f, 3.0f, 0);
          Loft(null, 6, delegate(float u, float v, float f) { return Fr(u * 8 + 0.25f) < 0.5f ? r : White; }, 0,
              2.5f, 2.5f, 0, 0, -3.0f, 2.9f, 2.9f, 0, 0, -6.2f, 3.3f, 3.3f, 0, 0);
          Kit.Lathe(C("#B9803F"), new float[] { -4.6f, 2.6f, -4.7f, 0.1f });
          int n = (int)Math.Round(15 * a);
          for (int i = 0; i < n; i++) {
            float q = i * 2.39996f, rr = i < 9 ? 2.3f : 1.1f, h = -5.9f - (i < 9 ? 0.4f : 1.7f) - 0.5f * Fr(i * 0.7f);
            Kit.join = i > 0;
            Kit.Ball(i % 3 == 0 ? y : p, rr * Co(q), h, rr * S(q), 1.25f, 1.1f, 1.25f);
            Kit.join = false;
          }
          break;
        }
      // the receiver of a red telephone, with its curly cord
      case "phone":
        {
          Mat r = C("#D8353C", 2), d = C("#8E1F2A", 1), k = Mat.Glow("#2A1116");
          Kit.Move(0.2f, 0.3f, 0.6f);
          Kit.TurnZ(-6);
          Kit.Pipe(r, 1.15f, 1.15f, -0.6f, -3.8f, 0, 0.9f, -2.8f, 0, 1.5f, 0, 0, 0.9f, 2.8f, 0, -0.6f, 3.8f, 0);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            Kit.Move(-0.9f, i * 4.1f, 0);
            Kit.TurnZ(90);
            Kit.Lathe(r, new float[] { -1.0f, 1.9f, 0.6f, 2.0f, 1.2f, 1.5f });
            Kit.Lathe(d, new float[] { 1.2f, 1.5f, 1.4f, 0.1f });
            Kit.Dot(k, 0, 1.4f, 0, 1, 1, 3, 0.6f);
            Kit.Pop();
          }
          float dn = Math.Max(3, low - 5.4f);
          int n = 26;
          float[] q = new float[(n + 1) * 3];
          for (int i = 0; i <= n; i++) {
            float v = i / (float)n;
            q[3 * i] = -0.4f + 0.8f * S(i * 1.7f) - 2.4f * v * v;
            q[3 * i + 1] = 5.4f + dn * v;
            q[3 * i + 2] = 0.8f * Co(i * 1.7f) + swing * 0.03f * v * v;
          }
          Kit.Path(d, 1, 3, q);
          break;
        }
      // bite by bite until only the core is left
      case "apple":
        {
          Mat r = Mat.Steps("#7E1520", "#A81E28", "#D22F36", "#EE5148", "#FF8A74", "#FFF0E4", 2), fl = C("#FFF0CC"),
              st = C("#6B4226"), lf = C("#3DBA70"), sd = Mat.Glow("#4A2A16");
          float a = amt <= 0 ? 0 : Cl1(amt);
          Kit.Move(0.6f, 0.2f, 0);
          if (a < 0.16f) {
            Kit.Lathe(null, new float[] { 0, 0.5f, -0.4f, 2.0f, -1.4f, 1.1f, -3.2f, 0.9f, -4.8f, 1.2f, -5.6f, 2.1f,
                -6.0f, 0.4f }, delegate(float u, float h, float f) { return h > -0.8f || h < -5.0f ? r : fl; });
            Kit.Dot(sd, 1.0f, -3.0f, 0.4f, 1, 1, 3, 0.8f);
          } else {
            float[] bx = { 3.0f, 2.2f, 2.4f, -2.8f, 0.4f, 0.6f }, by = { -0.4f, 1.8f, -2.2f, 0.4f, -0.6f, 1.6f },
                bz = { 0.9f, 1.8f, 1.6f, 1.4f, 3.0f, 2.6f };
            int n = (int)Math.Round((1 - a) * 7);
            n = Math.Min(6, n);
            Kit.Ball(fl, 0, -3.1f, 0, 2.55f, 2.45f, 2.55f);
            Kit.Ball(null, 0, -3.1f, 0, 3.25f, 3.05f, 3.25f, delegate(float x, float y, float z) {
              for (int i = 0; i < n; i++) {
                float dx = x - bx[i], dy = y - by[i], dz = z - bz[i];
                if (dx * dx + dy * dy + dz * dz < 3.4f) return null;
              }
              return r;
            });
            if (n < 5) Kit.Dot(Mat.Glow("#FFFFFF"), 1.6f, -4.8f, 1.2f, 1, 1, 3, 1.2f);
          }
          Kit.Tube(st, 0, -5.4f, 0, 0.5f, -7.4f, 0, 0.45f, 0.35f, null, 8);
          if (a > 0.5f) {
            Kit.Push();
            Kit.Move(0.5f, -6.8f, 0.2f);
            Kit.TurnZ(-28);
            Kit.Ball(lf, 1.5f, 0, 0, 1.6f, 0.4f, 0.8f);
            Kit.Pop();
          }
          break;
        }
      // clawd_pet_records.cs
      case "pad":
        PadPic(amt);
        break;
      // clawd_pet_xmas.cs
      case "xtree":
      case "xball":
      case "xstar":
      case "xlights":
      case "xsheet":
      case "xpunch":
        XmasHeld(it, amt);
        break;
      // a drumstick, its end over the drum
      case "stick":
        {
          Mat w = C("#E0B070");
          Kit.TurnZ(Lp(122, 62, up));
          Kit.Tube(w, 0, 2.0f, 0, 0, -7.4f, 0, 0.6f, 0.45f, null, 8);
          Kit.Ball(w, 0, -7.8f, 0, 0.85f);
          break;
        }
      // hangs from his paw. amt = how bright it burns
      case "lantern":
        {
          Mat k = Mat.Steps("#141820", "#222835", "#333B4C", "#4A5468", "#7B879E", "#C6D0E2", 1), f0 =
              Mat.Glow("#FF9A3C"), f1 = Mat.Glow("#FFD25A"), f2 = Mat.Glow("#FFF8D8");
          float a = Cl1(amt), fk = 0.86f + 0.09f * S(t * 9) + 0.05f * S(t * 23.7f);
          Kit.TurnX(swing * 0.5f);
          Kit.TurnZ(-lee * 0.4f);
          Kit.Pipe(k, 0.4f, 0.4f, -2.0f, 3.0f, 0, -1.7f, 1.0f, 0, 0, 0, 0, 1.7f, 1.0f, 0, 2.0f, 3.0f, 0);
          Kit.Lathe(k, new float[] { 1.6f, 0.5f, 2.2f, 1.2f, 3.0f, 2.7f, 3.5f, 2.8f });
          Kit.Lathe(k, new float[] { 8.4f, 2.6f, 9.4f, 2.9f, 9.8f, 2.7f });
          for (int i = 0; i < 4; i++) {
            float q = i * TAU / 4 + 0.6f;
            Kit.Tube(k, 2.3f * Co(q), 3.4f, 2.3f * S(q), 2.3f * Co(q), 8.6f, 2.3f * S(q), 0.4f, 0.4f, null, 6);
          }
          Kit.Tube(White, 0, 8.6f, 0, 0, 7.0f, 0, 0.8f, 0.8f, null, 10);
          if (a > 0.05f) {
            float g = a * fk;
            Kit.Ball(f0, 0, 5.9f, 0, 1.1f * g, 1.7f * g, 1.1f * g);
            Kit.Ball(f1, 0.2f, 6.1f, 0.2f, 0.8f * g, 1.2f * g, 0.9f * g);
            Kit.Dot(f2, 0.6f, 6.4f, 0.6f, 1, 1, 3, 1.5f);
          }
          Kit.Glass(0.10f + 0.10f * a, 0.35f);
          Kit.Lathe(a > 0.05f ? Mat.Glow("#FFE9A8") : Lens, new float[] { 3.5f, 2.35f, 8.5f, 2.35f });
          Kit.Glass(0);
          if (a <= 0.05f) break;
          V3 m = Kit.At(0, 6, 0);
          float R = 15 * (0.6f + 0.4f * a);
          for (int j = -(int)R; j <= R; j++)
            for (int i = -(int)R; i <= R; i++) {
              float q = (float)Math.Sqrt(i * i + j * j) / R;
              if (q >= 1) continue;
              float v = 0.30f * a * fk * (1 - q) * (1 - q);
              int step = (int)(v * 16 + ((i + j) & 1) * 0.5f);
              if (step > 0) Kit.Film((int)m.x + i, (int)m.y + j, 40, 0xFFCF7A, step / 16f);
            }
          break;
        }
      // for soap bubbles: a stick with a ring
      case "wand":
        {
          Mat w = C("#4FB3DC", 1);
          Kit.Tube(w, 0, 2.6f, 0, 0, -2.2f, 0, 0.55f, 0.5f, null, 8);
          float[] q = new float[19 * 3];
          for (int i = 0; i <= 18; i++) {
            q[3 * i] = 0;
            q[3 * i + 1] = -4.1f + 1.9f * Co(i * TAU / 18);
            q[3 * i + 2] = 1.9f * S(i * TAU / 18);
          }
          Kit.TurnY(38);
          Kit.Path(w, 1, 4, q);
          Kit.Glass(0.18f + 0.1f * S(t * 5));
          Kit.Ball(Mat.Glow("#BFE8FF"), 0, -4.1f, 0, 0.3f, 1.7f, 1.7f);
          Kit.Glass(0);
          break;
        }
      // a sheet of paper that fills up, line by line, and the pencil that does it. amt = how much is written
      case "letter":
        {
          Kit.Move(0.6f, 2.6f, 1.8f);
          Kit.Facing(1);
          Kit.Whole();
          Kit.TurnY(-home.Lean3());
          float a = Cl1(amt) * 5;
          string[] rows = new string[13];
          for (int j = 0; j < 13; j++) {
            char[] c = "wwwwwwwwwww".ToCharArray();
            int l = (j - 2) / 2;
            if (j >= 2 && j % 2 == 0 && l < 5) {
              int full = LINES[l].Length, n = (int)Math.Round(full * Cl1(a - l));
              for (int i = 0; i < n; i++) if (LINES[l][i] != '.') c[1 + i] = 'v';
            }
            if (j == 12) c = "WWWWWWWWWWW".ToCharArray();
            rows[j] = new string(c);
          }
          Kit.Card(string.Join("/", rows), 0.35f, 0.35f);
          int at = Math.Min(4, (int)a);
          float px = (-4.5f + LINES[at].Length * Cl1(a - at)) / Kit.K, py = (2 + 2 * at - 12.5f) / Kit.K, wob =
              writing ? 0.35f * S(t * 21) : 0;
          V3 z0 = new V3(px, py + wob, 1.2f), z1 = new V3(px + 2.9f, py - 3.6f + wob, 3.4f);
          Kit.Tube(C("#FFC93C"), z0.x + 0.5f, z0.y - 0.6f, z0.z + 0.4f, z1.x, z1.y, z1.z, 0.7f, 0.7f, null, 8);
          Kit.Dot(Mat.Glow("#2A2A36"), z0.x, z0.y, z0.z, 1, 1, 3, 1);
          Kit.Ball(C("#FF8FB1"), z1.x, z1.y, z1.z, 0.85f);
          break;
        }
    }
  }
  public static bool writing;
  static readonly string[] LINES = { "vvv.vv", "vv.vvvv.v", "vvvv.vv.v", "v.vvv.vvv", "vv.vv" };

  // a snow globe: night in there, a little house with a light on, a tree. The flakes come down one pixel at a time
  static readonly Dictionary<int, string> globes = new Dictionary<int, string>();
  static string GlobePic(float amt) {
    int n = (int)Math.Round(15 * Cl1(amt)), k = n == 0 ? 0 : (int)(t * 5) % 56, key = k * 20 + n;
    string s;
    if (globes.TryGetValue(key, out s)) return s;
    string[] m = { "...ccccc...", "..cBBBBBc..", ".cwBBBBBBc.", "cwBBBrBBBBc", "cBBBrrrBBBc", "cBBrrrrrnBc",
        "cBBBsysBnBc", "cwwwssswNwc", ".cwwwwwwwc.", "..TTTTTTT..", ".TYYYYYYYT.", ".TTTTTTTTT." };
    char[][] r = new char[m.Length][];
    for (int j = 0; j < m.Length; j++) r[j] = m[j].ToCharArray();
    for (int i = 0; i < n; i++) {
      int x = 1 + (i * 4 + i / 9 * 2) % 9, y = 1 + ((i % 3 == 0 ? k : k / 2) + i * 3) % 7;
      if (r[y][x] == 'B') r[y][x] = 'w';
    }
    string[] o = new string[m.Length];
    for (int j = 0; j < o.Length; j++) o[j] = new string(r[j]);
    s = string.Join("/", o);
    globes[key] = s;
    return s;
  }
  // an old map in four folds: a coast, some woods, a dotted way and a cross. amt = how far it is unfolded, up = upside down
  static readonly Dictionary<int, string> maps = new Dictionary<int, string>();
  static string MapPic(bool up, float amt) {
    int pan = Math.Max(1, Math.Min(4, (int)Math.Round(4 * amt))), key = pan + (up ? 10 : 0);
    string s;
    if (maps.TryGetValue(key, out s)) return s;
    string[] m = { "ccc..............", "cccc.....nn......", "ccc..r...nnn..r.r", "cc..r.r...n....r.",
        "cc.....r......r.r", "ccc.....rr.r.....", "cccc.......r..nn.", ".ccc..n.....r.nnn", "..cc.nnn..rr...n.",
        "...cc.n..........", "....ccc.........." };
    List<string> l = new List<string>();
    for (int j = 0; j < 11; j++) {
      char[] r = new char[4 * pan + 1];
      for (int i = 0; i < r.Length; i++) {
        int x = up ? 16 - i : i, y = up ? 10 - j : j;
        char c = m[y][x];
        int fold = Math.Min(3, i / 4);
        r[i] = c != '.' ? c : i > 0 && i % 4 == 0 && i < 16 ? 'S' : fold % 2 == 0 ? 'l' : 's';
      }
      l.Add(new string(r));
    }
    s = string.Join("/", l.ToArray());
    maps[key] = s;
    return s;
  }

  // clawd_pet_box10.cs
  static partial void Prop3(string p, float feet);
  static void Prop2(string p, float feet) {
    Prop3(p, feet);
    // stands in front of him. home.drumHit = the moment of the last beat: the skin gives a little
    if (p == "drum") {
      Mat r = C("#3F78D8", 1), w = Mat.Glow("#FFD98A");
      float hit = Cl1(1 - (float)(home.K.tNow - home.drumHit) * 7);
      Kit.Move(9.6f, feet, 0);
      Kit.Whole();
      Kit.TurnY(-home.StepOf(90));
      Kit.Lathe(r, new float[] { 0, 4.9f, -5.8f, 4.9f });
      Ring(Gold, 4.95f, 0.55f, -0.5f, 24);
      Ring(Gold, 4.95f, 0.55f, -5.6f, 24);
      Kit.Lathe(White, new float[] { -5.9f, 4.7f, -6.0f + 0.7f * hit, 0.1f });
      int n = 8;
      float[] q = new float[(n + 1) * 3];
      for (int i = 0; i <= n; i++) {
        float a = i * TAU / n;
        q[3 * i] = 5.1f * Co(a);
        q[3 * i + 1] = i % 2 == 0 ? -1.0f : -5.0f;
        q[3 * i + 2] = 5.1f * S(a);
      }
      Kit.Path(w, 1, 3, q);
    }
  }
}
