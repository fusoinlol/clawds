// Clawd the desktop pet, the toy box: what the sixteen things look like. Each one is a small solid model (clawd_pet_solid.cs),
// drawn again for every angle straight onto his own pixel grid. Nothing here is a picture that gets turned or blown up.
//   ToyLook   how a thing is right now: its clock, how open, how full, how grown
//   ToyDef    what it is: its model, its size, how heavy, how much it bounces, its outline for the physics (clawd_pet_toyphys.cs)
//   ToyArt    the sixteen models and the trash can. 0,0,0 = the middle of its foot on the floor, x = right, y = down,
//             z = towards you. Units: about one picture pixel (he is 18 wide and 15 high)
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

class ToyLook {
  // roll: turned round its long axis (degrees), only the nuke. rope: where the tail of the kite is (x, y from its lower tip, units), null = as painted
  public float t, a, b, c, d, roll;
  public int n;
  public bool on;
  public int seed;
  public float[] rope;
  public void Copy(ToyLook o) {
    t = o.t;
    a = o.a;
    b = o.b;
    c = o.c;
    d = o.d;
    n = o.n;
    on = o.on;
    seed = o.seed;
    roll = o.roll;
  }
}
delegate void ToyModel(ToyLook q);

// w = half as wide, h = how high, cy = where its weight sits above its foot; gx, gy, gz = where a paw holds it
class ToyDef {
  public string n, label;
  public ToyModel m;
  public float w, h, cy, gx, gy, gz, mass = 1, hop = 0.25f, rub = 0.6f, round, pitch = 10, view = 90, barTilt,
      barView = 90, barPitch = 10;
  public float[] hull;
  public int idx;
  public ToyDef Weigh(float mass, float hop, float rub) {
    this.mass = mass;
    this.hop = hop;
    this.rub = rub;
    return this;
  }
  public ToyDef Hold(float x, float y, float z) {
    gx = x;
    gy = y;
    gz = z;
    return this;
  }
  public ToyDef See(float view, float pitch) {
    this.view = barView = view;
    this.pitch = barPitch = pitch;
    return this;
  }
  public ToyDef Bar(float tilt, float view, float pitch) {
    barTilt = tilt;
    barView = view;
    barPitch = pitch;
    return this;
  }
  public ToyDef Hull(params float[] xy) {
    hull = xy;
    return this;
  }
  public ToyDef Round(float r) {
    round = r;
    return this;
  }
  // where its weight sits: a duck, a car and a cake have it low, so they stand up again
  public ToyDef Low(float y) {
    cy = y;
    return this;
  }
}

static partial class ToyArt {
  static readonly List<ToyDef> all = new List<ToyDef>();
  static readonly Dictionary<string, ToyDef> by = new Dictionary<string, ToyDef>();
  public static List<ToyDef> All {
    get {
      Make();
      return all;
    }
  }
  public static ToyDef Get(string n) {
    Make();
    ToyDef d;
    return n != null && by.TryGetValue(n, out d) ? d : null;
  }
  static ToyDef Add(string n, string label, float w, float h, ToyModel m) {
    ToyDef d = new ToyDef();
    d.n = n;
    d.label = label;
    d.w = w;
    d.h = h;
    d.cy = h / 2;
    d.m = m;
    d.idx = all.Count;
    d.hull = new float[] { -w, 0, -w, -h, w, -h, w, 0 };
    all.Add(d);
    by[n] = d;
    return d;
  }
  static void Make() {
    if (all.Count > 0) return;
    Add("ball", "ball", 5, 10, Ball).Weigh(0.5f, 0.78f, 0.5f).Hold(0, -5, 0).Round(5);
    Add("board", "skateboard", 13, 5.4f, Board).Weigh(1.2f, 0.3f, 0.7f).Hold(0, -4.4f, 0).Hull(-7.2f, 0, -9, -1.6f,
        -13, -6.6f, -9, -5.2f, 9, -5.2f, 13, -6.6f, 9, -1.6f, 7.2f, 0).Bar(-64, 90, -68);
    Add("guitar", "guitar", 5, 25, Guitar).Weigh(1.1f, 0.2f, 0.6f).Hold(0, -14, 0).Hull(-3.4f, 0, -5, -2.2f, -5,
        -5.5f, -3.8f, -11, -1.5f, -24.6f, 1.5f, -24.6f, 3.8f, -11, 5, -5.5f, 5, -2.2f, 3.4f, 0).Bar(8, 72, 4);
    Add("rod", "fishing rod", 2, 28, Rod).Weigh(0.6f, 0.2f, 0.7f).Hold(0, -3, 0).Hull(-0.9f, 0, -1, -5.6f, -0.5f,
        -12, 0.3f, -18, 2.6f, -27.6f, 3.8f, -27, 4.4f, -6.2f, 0.9f, 0).Bar(-14, 90, 4);
    Add("cake", "cake", 7.4f, 8, Cake).Weigh(1.5f, 0.08f, 0.9f).Hold(0, 0, 0).See(90, 20).Low(4).Hull(-7.4f, -0.4f,
        -7.4f, -1.2f, -6.4f, -7.6f, -4.8f, -9.2f, -1.2f, -11.4f, 0.6f, -11.4f, 4.8f, -9.2f, 6.4f, -7.6f, 7.4f, -1.2f,
        7.4f, -0.4f, 5, 0, -5, 0);
    Add("scope", "telescope", 7, 15, Scope).Weigh(1.2f, 0.2f, 0.8f).Hold(0, -8, 0).See(74, 8).Hull(-4.8f, 0, -8, -8,
        -7.4f, -9.6f, 7, -16.6f, 8.6f, -13.6f, 4.8f, 0);
    Add("paint", "paint set", 8, 9, Paint).Weigh(1.6f, 0.12f, 0.8f).Hold(0, -8, 0).See(80, 18).Low(3.6f).Hull(-8, 0,
        -8, -2.6f, -7.2f, -6.6f, -3, -15.6f, -1.6f, -16.2f, -0.6f, -15.2f, 7.2f, -6.6f, 8, -2.6f, 8, 0);
    Add("blanket", "blanket", 7.6f, 6, Blanket).Weigh(0.7f, 0.04f, 0.95f).Hold(0, -3, 0).See(76, 20);
    Add("kite", "kite", 6.4f, 17, Kite).Weigh(0.25f, 0.2f, 0.6f).Hold(0, -6, 0).Hull(0, 0, -6.4f, -10.6f, 0, -17,
        6.4f, -10.6f).Bar(10, 74, 4);
    Add("duck", "rubber duck", 5.6f, 10.6f, Duck).Weigh(0.4f, 0.55f, 0.6f).Hold(0, -4, 0).See(66,
        10).Low(3.1f).Hull(-3.4f, 0, -5.4f, -2.4f, -5.2f, -6.4f, 0.6f, -10.2f, 3.2f, -10.6f, 5, -8.6f, 6, -7, 4.6f,
        -2.4f, 3.4f, 0);
    Add("jet", "jetpack", 5.6f, 14, Jet).Weigh(1.8f, 0.2f, 0.7f).Hold(0, -8, 0).See(90, 8).Hull(-4.6f, 0, -5.4f, -3,
        -5.4f, -10, -3, -14, 3, -14, 5.4f, -10, 5.4f, -3, 4.6f, 0);
    Add("magnet", "magnet", 5.6f, 11, Magnet).Weigh(1.6f, 0.15f, 0.6f).Hold(0, -9, 0).See(76, 8).Hull(-5.5f, 0,
        -5.5f, -6, -3.6f, -10, 0, -11.2f, 3.6f, -10, 5.5f, -6, 5.5f, 0);
    // the start of the stem counts: a pot never stays on its head
    Add("plant", "plant", 4.6f, 9, Plant).Weigh(1.4f, 0.1f, 0.8f).Hold(0, -4, 0).See(80, 14).Low(2.8f).Hull(-3.2f, 0,
        -4.6f, -5.8f, -0.7f, -12.4f, 0.7f, -12.4f, 4.6f, -5.8f, 3.2f, 0);
    Add("car", "toy car", 8.6f, 8.8f, Car).Weigh(0.9f, 0.3f, 0.8f).Hold(0, -5, 0).See(74, 14).Low(3.4f).Hull(-7, 0,
        -12.4f, -2.4f, -12.8f, -5.6f, -1.8f, -8.8f, 2.6f, -8.8f, 8.6f, -4.4f, 8.6f, -2.2f, 7, 0);
    Add("box", "cardboard box", 10.8f, 12, Carton).Weigh(1.0f, 0.14f, 0.7f).Hold(0, -6, 6.4f).See(74,
        18).Hull(-10.8f, 0, -10.8f, -10.2f, 10.8f, -10.2f, 10.8f, 0);
    Add("nuke", "nuke", 17, 14.6f, Nuke).Weigh(4.0f, 0.1f, 0.8f).Hold(0, -7, 7).See(82, 12).Hull(-18.6f, -0.6f,
        -18.6f, -13.8f, -5, -14.2f, 3, -14.4f, 9, -13.4f, 14, -10.4f, 16.4f, -7.2f, 14, -4, 9, -1, 3, 0, -5, -0.2f);
  }

  // ---------- colours ----------
  static Mat M(string h) { return Mat.Of(h, 0); }
  static Mat M(string h, float shine) { return Mat.Of(h, shine); }
  static readonly Mat WHITE = Mat.Steps("#8E98B4", "#AEB8D0", "#CDD5E6", "#F1F4FA", "#FFFFFF", "#FFFFFF", 0),
      LWHITE = Mat.Steps("#8E98B4", "#AEB8D0", "#CDD5E6", "#F1F4FA", "#FFFFFF", "#FFFFFF", 1), BLACK =
      Mat.Steps("#0E0E14", "#16161E", "#1E1E28", "#2A2A36", "#454557", "#8E8EA6", 1), GOLD =
      Mat.Steps("#7A4E12", "#A8741C", "#D29A2C", "#F6C445", "#FFE07A", "#FFF8D8", 2), STEEL =
      Mat.Steps("#4A5162", "#6A7284", "#8E97A8", "#B4BCCB", "#D8DEE8", "#FFFFFF", 2), IRON =
      Mat.Steps("#2B303C", "#3B4150", "#515969", "#6C7587", "#97A1B3", "#E4E9F2", 1);
  static readonly Mat RED = M("#E5484D", 1), YEL = M("#FFCB3A", 1), BLUE = M("#3F86F0", 1), GREEN = M("#3DBA70", 1),
      ORANGE = M("#F2842B", 1), WOOD = M("#B9793F"), OAK = M("#8A5A2B"), PINK = M("#FF9DBD"), INK =
      Mat.Glow("#1B1B22"), LIGHT = Mat.Glow("#FFFFFF");
  static readonly Mat OLIVE = Mat.Steps("#232B1B", "#36422A", "#4C5B38", "#66794A", "#8B9F64", "#DCE8B2", 1),
      OLIVE2 = Mat.Steps("#1B2216", "#2A3421", "#3C492D", "#51613C", "#718252", "#B9C98C", 1), HAZ =
      Mat.Steps("#7A5A0C", "#A87E14", "#D8A622", "#FFCF36", "#FFE479", "#FFFBE0", 1), PITCH =
      Mat.Steps("#0C0C10", "#121217", "#19191F", "#24242C", "#3C3C48", "#7E7E90", 1), BUTTON =
      Mat.Steps("#6E0F16", "#98161F", "#C41F2B", "#F0323C", "#FF7A72", "#FFF0EC", 2);
  static float S(double a) { return (float)Math.Sin(a); }
  static float C(double a) { return (float)Math.Cos(a); }
  const float TAU = 6.283185f;
  static float Fr(float a) { return a - (float)Math.Floor(a); }
  static float Lp(float a, float b, float k) { return a + (b - a) * k; }
  static float Cl(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
  static float Ez(float k) { return k < 0 ? 0 : k > 1 ? 1 : k * k * (3 - 2 * k); }
  static float Hash(int a, int b) {
    unchecked {
      int n = a * 73856093 ^ b * 19349663;
      n = (n << 13) ^ n;
      return ((n * (n * n * 15731 + 789221) + 1376312589) & 0xFFFFFF) / 16777216f;
    }
  }
  static float[] A(params float[] v) { return v; }
  // ---------- shapes that come up again ----------
  static void Turned(Mat m, float x, float y, float z, Pat p, bool smooth, bool open, params float[] pr) {
    Kit.Push();
    Kit.Move(x, y, z);
    Kit.Lathe(m, pr, p, smooth, 26, open);
    Kit.Pop();
  }
  static void Ring(Mat m, float x, float y, float z, float r, float thick, int seg = 20) {
    float[] q = new float[(seg + 1) * 3];
    for (int i = 0; i <= seg; i++) {
      q[3 * i] = x + r * C(i * TAU / seg);
      q[3 * i + 1] = y;
      q[3 * i + 2] = z + r * S(i * TAU / seg);
    }
    Kit.Pipe(m, thick, thick, q);
  }
  // stands at x, y, z like a wheel seen from the side; ang = how far it has rolled
  static void Wheel(Mat tyre, Mat hub, float x, float y, float z, float r, float wide, float ang) {
    Kit.Push();
    Kit.Move(x, y, z);
    Kit.TurnZ(ang);
    Kit.TurnX(90);
    Kit.Lathe(tyre, A(-wide, r * 0.5f, -wide, r * 0.88f, -wide * 0.6f, r, wide * 0.6f, r, wide, r * 0.88f, wide,
        r * 0.5f), null, true, 22);
    Kit.join = true;
    Kit.Lathe(null, A(-wide - 0.12f, r * 0.52f, wide + 0.12f, r * 0.52f), delegate(float a, float h, float f) {
      return hub;
    }, false, 18);
    Kit.join = false;
    Kit.Pop();
    for (int i = 0; i < 2; i++) {
      float q = ang * 0.0174533f + i * 3.14159f;
      Kit.Dot(tyre, x + r * 0.34f * C(q), y + r * 0.34f * S(q), z + (z >= 0 ? wide : -wide) * 1.2f, 1, 1, 2, 0.5f);
    }
  }
  // a wheel of a few pixels only: a round block, a dark middle, one light mark that goes round with it
  static void Roller(Mat m, Mat mid, float x, float y, float z, float r, float wide, float ang) {
    Kit.Push();
    Kit.Move(x, y, z);
    Kit.TurnX(90);
    Kit.Lathe(m, A(-wide, r, wide, r), null, false, 20);
    Kit.Pop();
    float q = ang * 0.0174533f, sd = z >= 0 ? wide : -wide;
    Kit.Dot(mid, x, y, z + sd, 1, 1, 3, 0.5f);
    Kit.Dot(LIGHT, x + r * 0.62f * C(q), y + r * 0.62f * S(q), z + sd, 1, 1, 3, 0.4f);
  }
  static void Star(Mat m, float x, float y, float z) {
    Kit.Dot(m, x, y, z, 3, 1, 3, 0.6f);
    Kit.Dot(m, x, y, z, 1, 3, 3, 0.7f);
  }
  // a small picture painted on a flat side that looks towards you (along z), its middle on x, y, z; one letter per
  // picture pixel (Ink.PAL). It turns with the
  // thing, stays whole pixels at every angle, and is gone when that side looks away
  static void Decal(string rows, float x, float y, float z) {
    string[] r = rows.Split('/');
    int h = r.Length, w = 0;
    foreach (string a in r) w = Math.Max(w, a.Length);
    V3 o = Kit.At(x, y, z), ax = Kit.At(x + 1, y, z) - o, ay = Kit.At(x, y + 1, z) - o;
    float det = ax.x * ay.y - ax.y * ay.x, k = Kit.K;
    if (det < 0.35f * k * k) return;
    float lx = (float)Math.Sqrt(ax.x * ax.x + ax.y * ax.y), ly = (float)Math.Sqrt(ay.x * ay.x + ay.y * ay.y), ox =
        (float)Math.Floor(o.x) + (w % 2 == 1 ? 0.5f : 0), oy = (float)Math.Floor(o.y) + (h % 2 == 1 ? 0.5f : 0);
    int R = (w + h) / 2 + 2, ci = (int)Math.Floor(o.x), cj = (int)Math.Floor(o.y);
    for (int j = cj - R; j <= cj + R; j++)
      for (int i = ci - R; i <= ci + R; i++) {
        float px = i + 0.5f - ox, py = j + 0.5f - oy, u = (px * ay.y - py * ay.x) / det * lx, v =
            (py * ax.x - px * ax.y) / det * ly;
        int a = (int)Math.Floor(u + w / 2f + 0.001f), b = (int)Math.Floor(v + h / 2f + 0.001f);
        if (a < 0 || b < 0 || b >= h || a >= r[b].Length) continue;
        char ch = r[b][a];
        if (ch == '.' || ch == ' ') continue;
        Kit.Px(i, j, (o.z + u / lx * ax.z + v / ly * ay.z + 0.9f) / k, Mat.Glow(ch.ToString()), 3);
      }
  }

  // ---------- the limits of a look ----------
  // Whatever wrote these values (a hit, a throw, one of their plays, an old file): a picture never grows out of its thing. What they mean stands
  // above each model. Angles go round and round, everything else has an end. (How each of them finds its way back: Live in clawd_pet_toyplay.cs)
  public static void Within(string n, ToyLook q) {
    switch (n) {
      case "board":
        q.a = Turns(q.a);
        break;
      case "car":
        q.a = Turns(q.a);
        q.b = Turns(q.b);
        break;
      case "rod":
        q.a = Lim(q.a, -1, 1);
        q.b = Lim(q.b, 0, 1);
        break;
      case "cake":
        q.a = Lim(q.a, 0, 1);
        q.d = Lim(q.d, 0, 1);
        q.n = (int)Lim(q.n, 0, 8);
        if (q.n > 0 || q.d > 0.5f) q.on = false;
        break;
      case "scope":
        q.a = Lim(q.a, -20, 36);
        q.b = Lim(q.b, 0, 1);
        break;
      case "plant":
        q.a = Lim(q.a, 0, 6);
        q.b = Lim(q.b, 0, 1);
        q.c = Lim(q.c, -1, 1);
        break;
      case "paint":
        q.a = Lim(q.a, 0, 1);
        q.b = Lim(q.b, 0, 1);
        q.c = Lim(q.c, 0, 200);
        q.d = Lim(q.d, 0, 9);
        break;
      case "nuke":
        q.a = Turns(q.a);
        q.b = Lim(q.b, 0, 1);
        q.c = Lim(q.c, 0, 1);
        q.d = Lim(q.d, 0, 1);
        break;
      // ball, guitar, paint, blanket, kite, duck, jet, magnet, box
      default:
        q.a = Lim(q.a, 0, 1);
        q.b = Lim(q.b, 0, 1);
        break;
    }
  }
  static float Turns(float a) { return a > -1e7f && a < 1e7f ? a % 360 : 0; }
  static float Lim(float v, float lo, float hi) { return v >= lo ? v <= hi ? v : hi : lo; }

  // ================= 1 ball =================
  // a beach ball: six slices that meet in a cap turned towards you, so you see it roll
  static void Ball(ToyLook q) {
    Mat w = LWHITE;
    Mat[] c = { RED, w, BLUE, w, YEL, w };
    V3 h = new V3(0.30f, -0.34f, 0.89f).Unit, u = V3.Cross(h, new V3(0, 1, 0)).Unit, v = V3.Cross(h, u);
    Kit.Ball(null, 0, -5, 0, 5, 5, 5, delegate(float a, float b, float d) {
      V3 p = new V3(a, b, d);
      float k = V3.Dot(p, h);
      if (k > 0.955f || k < -0.955f) return RED;
      float an = (float)Math.Atan2(V3.Dot(p, v), V3.Dot(p, u)) / TAU + 1;
      return c[(int)(an * 6) % 6];
    });
  }

  // ================= 2 skateboard =================
  // a: how far the wheels have turned (degrees)
  static float Kick(float x) {
    float e = Math.Max(0, Math.Abs(x) - 8.4f);
    return -4.0f - e * e * 0.115f;
  }
  static void Board(ToyLook q) {
    Mat grip = PITCH, teal = M("#1FA8A0", 1), cream = M("#FFF1CF"), or = ORANGE, wh = M("#FFD25A", 1);
    float R = 13;
    Surf top = delegate(float a, float b) {
      float x = (a - 0.5f) * 2 * R, w = 3.5f * (float)Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Abs(x) / R, 7)));
      return new V3(x, Kick(x) - 1.3f, (b - 0.5f) * 2 * w);
    };
    Surf low = delegate(float a, float b) {
      V3 p = top(a, b);
      return new V3(p.x, p.y + 1.3f, -p.z);
    };
    Kit.Cloth(grip, 34, 4, top, null);
    Kit.Cloth(null, 34, 6, low, delegate(float a, float b, float f) {
      float x = (a - 0.5f) * 2 * R, z = -(b - 0.5f) * 7;
      if (Math.Abs(x) < 2.9f && Math.Abs(z) < 2.2f) {
        bool eye = Math.Abs(Math.Abs(z) - 1.1f) < 0.45f && x > -1.4f && x < 0.6f;
        return eye ? INK : or;
      }
      float s = x + z * 0.55f;
      return s > 5.2f && s < 7.0f || s > 8.4f && s < 9.6f || s < -5.2f && s > -7.0f || s < -8.4f && s > -9.6f ? cream
          : teal;
    });
    for (int j = -1; j < 2; j += 2) {
      float[] e = new float[35 * 3];
      for (int l = 0; l < 2; l++) {
        for (int i = 0; i < 35; i++) {
          V3 p = top(i / 34f, j < 0 ? 0 : 1);
          e[3 * i] = p.x;
          e[3 * i + 1] = p.y + (l == 0 ? 0.45f : 1.15f);
          e[3 * i + 2] = p.z * 0.985f;
        }
        Kit.Pipe(l == 0 ? cream : teal, 0.4f, 0.4f, e);
      }
    }
    for (int i = -1; i < 2; i += 2) {
      Kit.Box(STEEL, i * 7.2f - 1.1f, -4.2f, -1.2f, i * 7.2f + 1.1f, -2.6f, 1.2f);
      Kit.Tube(STEEL, i * 7.2f, -1.9f, -2.9f, i * 7.2f, -1.9f, 2.9f, 0.6f, 0.6f, null, 8);
      for (int j = -1; j < 2; j += 2) Roller(wh, M("#A8641C"), i * 7.2f, -1.9f, j * 2.7f, 1.9f, 0.8f, q.a);
    }
  }

  // ================= 3 guitar =================
  // a: a string is still trembling (0..1)
  static float[] guitarLine;
  static float[] GuitarLine() {
    if (guitarLine != null) return guitarLine;
    float[] l = A(0, 0, -2.6f, 0.0f, -4.4f, -1.0f, -5.0f, -3.0f, -4.7f, -5.0f, -3.5f, -6.6f, -3.3f, -7.8f, -3.9f,
        -9.2f, -3.7f, -10.8f, -2.6f, -11.8f, -0.9f, -12.0f);
    int n = l.Length / 2;
    float[] r = new float[(2 * n - 1) * 2];
    for (int i = 0; i < n; i++) {
      r[2 * i] = l[2 * i];
      r[2 * i + 1] = l[2 * i + 1];
    }
    for (int i = 1; i < n; i++) {
      int k = 2 * n - 1 - i;
      r[2 * k] = -l[2 * i];
      r[2 * k + 1] = l[2 * i + 1];
    }
    return guitarLine = r;
  }
  static void Guitar(ToyLook q) {
    Mat top = M("#EBB35C", 1), burst = M("#C97A34", 1), side = M("#7E4220"), neck = M("#5C3620"), hd = M("#8A4B26"),
        pearl = Mat.Glow("#FFF4D8"), hole = Mat.Glow("#23130C"), str = Mat.Glow("#FFF6DC");
    Kit.wall = side;
    Kit.Plate(null, delegate(float x, float y, float f) {
      if (f < 0) return side;
      float dy = y + 7.6f, d = (float)Math.Sqrt(x * x + dy * dy);
      if (d < 1.75f) return hole;
      if (d < 2.5f) return neck;
      if (Math.Abs(y + 3.1f) < 0.5f && Math.Abs(x) < 2.1f) return neck;
      if (x > 1.2f && x < 3.4f && y > -7.4f && y < -4.4f && x - 1.2f < (y + 7.6f) * 1.1f) return neck;
      float e = (float)Math.Pow(Math.Pow(Math.Abs(x) / 5.0, 2.4) + Math.Pow(Math.Abs(y + 5.6) / 6.2, 2.4), 1 / 2.4);
      return e > 0.86f ? burst : top;
    }, -1.7f, 1.7f, GuitarLine());
    Kit.Box(null, -1.0f, -20.6f, 0.4f, 1.0f, -9.4f, 2.1f, delegate(float x, float y, float f) {
      return f == 0 && Fr((y + 20.6f) / 1.9f) < 0.3f ? hd : neck;
    });
    Kit.Plate(hd, 0.3f, 1.8f, -1.0f, -20.2f, -2.0f, -21.2f, -1.8f, -24.6f, 0, -25.0f, 1.8f, -24.6f, 2.0f, -21.2f,
        1.0f, -20.2f);
    for (int i = 0; i < 2; i++)
      for (int j = -1; j < 2; j += 2) Kit.Dot(GOLD, j * 2.5f, -21.8f - i * 1.8f, 1.0f, 1, 1, 3, 0.6f);
    float w = q.a * 0.7f * S(q.t * 55);
    Kit.Line(str, w * 0.2f, -3.2f, 2.3f, w, -9, 2.4f, 1, 3, 0.8f);
    Kit.Line(str, w, -9, 2.4f, 0, -20.4f, 2.4f, 1, 3, 0.8f);
  }

  // ================= 4 fishing rod =================
  // a: how much it bends (-1..1), b: line out? 0 = the float hangs at the rod
  static void Rod(ToyLook q) {
    Mat cork = M("#D9A566"), cane = M("#C4742E", 1), dark = M("#6B3A1C"), fl = Mat.Glow("#E6EAF2");
    float bend = 3.2f + q.a * 5;
    Kit.Tube(cork, 0, 0, 0, 0, -5.6f, 0, 0.95f, 0.8f, null, 10);
    Kit.Tube(dark, 0, -5.4f, 0, 0, -6.6f, 0, 1.05f, 1.0f, null, 10);
    float[] p = new float[9 * 3];
    for (int i = 0; i < 9; i++) {
      float k = i / 8f;
      p[3 * i] = bend * k * k;
      p[3 * i + 1] = -6.4f - 21.4f * k + Math.Abs(bend) * k * k * 0.25f;
      p[3 * i + 2] = 0;
    }
    Kit.Pipe(cane, 0.62f, 0.34f, p);
    for (int i = 1; i < 4; i++) {
      int k = i * 2 + 1;
      Kit.Dot(GOLD, p[3 * k] + 0.7f, p[3 * k + 1], 0.6f, 1, 1, 4, 0.8f);
    }
    Kit.Push();
    Kit.Move(1.7f, -7.4f, 0.6f);
    Kit.TurnX(90);
    Kit.Lathe(STEEL, A(-1.1f, 1.7f, 1.1f, 1.7f), null, false, 18);
    Kit.Pop();
    Kit.Dot(BLACK, 1.7f, -7.4f, 1.8f, 1, 1, 3, 0.9f);
    Kit.Line(STEEL, 1.7f, -7.4f, 2.0f, 3.4f, -6.4f, 2.0f, 1, 3, 1.4f);
    Kit.Dot(RED, 3.6f, -6.2f, 2.0f, 1, 1, 3, 1.6f);
    if (q.b < 0.5f) {
      float tx = p[24], ty = p[25], sw = 0.7f * S(q.t * 1.9f + q.seed);
      float bx = tx + 1.6f + sw * 0.5f, by = -17.0f;
      Kit.Line(fl, tx, ty, 0, bx, by, 0, 1, 3, 0.4f);
      Kit.Ball(RED, bx, by + 1.4f, 0.4f, 1.5f, 1.5f, 1.5f, delegate(float a, float b, float c) {
        return b < 0.05f ? RED : LWHITE;
      });
      Kit.Line(fl, bx, by + 2.6f, 0, bx, by + 5.0f, 0, 1, 3, 0.4f);
      Kit.Path(STEEL, 1, 4, bx, by + 5.0f, 0, bx + 0.2f, by + 6.2f, 0, bx - 1.2f, by + 6.4f, 0, bx - 1.3f, by + 5.4f,
          0);
    }
  }

  // ================= 5 cake =================
  // n: pieces eaten (0..8), on: the candle burns, a: how far it has burnt down, d: 1 = the candle has been taken out.
  // The pieces go one after the other round the plate, from its right side towards us; the cake is turned (CakeYaw) so that the open side always
  // looks at the one who eats, and what is left stands in front. A candle and a missing piece are never seen together
  public static float CakeYaw(int n, bool right) {
    float s0 = -45 * (n / 2);
    if (n == 7) s0 = -180;
    return 90 - (right ? s0 : 180 - s0 - 45 * Math.Max(1, n));
  }
  static void Cake(ToyLook q) {
    Mat plate = LWHITE, rim = M("#8CC8F4"), shade = M("#AEB6CC"), sponge = M("#8A5230"), cream = M("#FFF3DA"), ice =
        M("#FF8DB4", 1), ch = BUTTON;
    float R = 6.1f, y0 = -1.0f, y1 = -7.2f, from = q.n / 8f;
    int left = 8 - q.n;
    // 0 = the right side, on towards us
    Func<float, float> way = delegate(float a) { return Fr(0.25f - a + 4); };
    Func<float, bool> cut = delegate(float a) { return q.n > 0 && way(a) < from; };
    Turned(plate, 0, 0, 0, delegate(float a, float h, float f) { return f == 0 && h > -0.75f ? rim : plate; }, true,
        false, 0, 4.4f, -0.5f, 7.2f, -1.0f, 7.5f);
    // the top of the plate: a line round it, the shadow under the cake, crumbs where a piece was
    Kit.Cloth(null, 48, 8, delegate(float a, float b) {
      return new V3(S(a * TAU) * b * 7.4f, -1.06f, C(a * TAU) * b * 7.4f);
    }, delegate(float a, float b, float f) {
      float r = b * 7.4f, w = way(a);
      if (r > 6.3f && r < 7.0f) {
        if (left == 8 || !cut(a)) return shade;
        return rim;
      }
      if (left > 0 && r < 7.0f) {
        if (!cut(a)) return shade;
        float da = Math.Min(Math.Abs(w - from), Math.Min(w, 1 - w)) * TAU;
        if (r * (float)Math.Sin(Math.Min(1.57f, da)) < 1.3f) return shade;
      }
      if (q.n > 0 && cut(a) && r > 1.6f && r < 5.8f) {
        int i = (int)Math.Floor(w * 8), k = (i * 7 + 3) % 5;
        float ca = (i + 0.3f + 0.1f * k) / 8, dr = 2.6f + 0.6f * k;
        float dx = r * S(w * TAU) - dr * S(ca * TAU), dy = r * C(w * TAU) - dr * C(ca * TAU);
        if (dx * dx + dy * dy < 0.36f) return i % 3 == 1 ? ice : sponge;
      }
      return plate;
    });
    if (left == 0) return;
    Pat wall = delegate(float a, float h, float f) {
      if (cut(a)) return null;
      float drip = -5.4f + 1.15f * S(a * TAU * 6 + 0.7f) + 0.5f * S(a * TAU * 11);
      return h < drip ? ice : Math.Abs(h + 3.2f) < 0.55f ? cream : sponge;
    };
    Kit.Push();
    Kit.Lathe(null, A(y0, R - 0.25f, y0 - 0.5f, R, y1 + 0.8f, R, y1, R - 0.6f), wall, true, 48, true);
    Kit.join = true;
    Kit.Cloth(null, 32, 5, delegate(float a, float b) {
      return new V3(S(a * TAU) * b * (R - 0.55f), y1, C(a * TAU) * b * (R - 0.55f));
    }, delegate(float a, float b, float f) { return cut(a) ? null : ice; });
    Kit.join = false;
    Kit.Pop();
    if (q.n > 0)
      for (int i = 0; i < 2; i++) {
        float a = (0.25f - (i == 0 ? 0 : from)) * TAU, x = S(a) * (R - 0.3f), z = C(a) * (R - 0.3f);
        Kit.Flap(null, delegate(float u, float v, float f) {
          return v < 0.14f ? ice : Math.Abs(v - 0.64f) < 0.1f ? cream : sponge;
        }, 0, y1, 0, x, y1, z, x, y0, z, 0, y0, 0);
      }
    for (int i = q.n; i < 8; i++) {
      float a = 0.25f - (i + 0.5f) / 8, x = S(a * TAU) * 4.7f, z = C(a * TAU) * 4.7f;
      Kit.Ball(cream, x, y1 - 0.5f, z, 1.05f, 0.85f, 1.05f);
      if (i % 2 == 1) Kit.Dot(ch, x, y1 - 1.5f, z, 2, 2, 3, 0.9f);
    }
    if (q.n == 0 && q.d < 0.5f) {
      float h = 3.8f * (1 - 0.6f * q.a);
      Stick(0, y1, 0, h);
      if (q.on) Flame(0, y1 - h - 0.2f, 0, 1, q.t);
      else Kit.Dot(INK, 0, y1 - h - 0.6f, 0, 1, 1, 3, 1);
    }
  }
  static void Stick(float x, float y, float z, float h) {
    Mat blue = BLUE;
    Kit.Push();
    Kit.Move(x, y, z);
    Kit.Lathe(null, A(0, 0.8f, -h, 0.8f), delegate(float a, float b, float f) {
      return Fr(b * 0.42f + a) < 0.5f ? blue : LWHITE;
    }, false, 14);
    Kit.Pop();
  }
  // the same candle in his paw, with a little cake at its end
  public static void StickCandle() {
    Stick(0, 0, 0, 3.8f);
    Kit.Dot(INK, 0, -4.4f, 0, 1, 1, 3, 1);
    Kit.Ball(M("#FF8DB4", 1), 0, 0.1f, 0, 0.9f, 0.6f, 0.9f);
  }
  static readonly Mat FL1 = Mat.Glow("#FF8A2A"), FL2 = Mat.Glow("#FFD84A"), FL3 = Mat.Glow("#FFF9D8");
  // a small flame: whole pixels, alive
  static void Flame(float x, float y, float z, float g, float t) {
    int k = (int)(t * 9) % 4;
    V3 a = Kit.At(x, y, z);
    int i = (int)Math.Floor(a.x), j = (int)Math.Floor(a.y);
    int sw = k == 1 ? 1 : k == 3 ? -1 : 0;
    Kit.Px(i, j, 40, FL2, 3);
    Kit.Px(i, j - 1, 40, FL3, 3);
    Kit.Px(i - 1, j - 1, 40, FL1, 3);
    Kit.Px(i + 1, j - 1, 40, FL1, 3);
    Kit.Px(i, j - 2, 40, FL2, 3);
    Kit.Px(i + sw, j - 3, 40, FL1, 3);
    if (k % 2 == 0) Kit.Px(i, j - 4, 40, FL1, 3);
  }

  // ================= 6 telescope =================
  // a: turns the tube up (degrees more than at rest), b: twinkle in the lens
  static void Scope(ToyLook q) {
    Mat brass = GOLD, tube = Mat.Steps("#4A1E14", "#6A2A1A", "#8E3B24", "#B5502F", "#DA7A4C", "#FFD9B8", 1), leg =
        M("#9A6236"), gl = Mat.Steps("#1E5E86", "#2C7FAE", "#4FA8D4", "#7CCBEF", "#B4E6FF", "#FFFFFF", 2);
    float[] f = { -4.6f, 2.4f, 4.6f, 2.4f, 0.6f, -4.2f };
    for (int i = 0; i < 3; i++) {
      Kit.Tube(leg, 0, -9.0f, 0, f[2 * i], 0, f[2 * i + 1], 0.75f, 0.6f, null, 8);
      Kit.Ball(BLACK, f[2 * i], -0.4f, f[2 * i + 1], 0.8f, 0.5f, 0.8f);
    }
    Kit.Ball(brass, 0, -9.3f, 0, 1.5f);
    Kit.Push();
    Kit.Move(0, -10.6f, 0);
    Kit.TurnZ(-24 - q.a);
    Kit.TurnZ(-90);
    Kit.Lathe(BLACK, A(-8.8f, 1.3f, -7.8f, 1.3f), null, false, 16);
    Kit.Lathe(brass, A(-7.8f, 1.0f, -5.2f, 1.0f), null, false, 16);
    Kit.Lathe(brass, A(-5.6f, 1.9f, -4.6f, 1.9f), null, false, 18);
    Kit.Lathe(tube, A(-4.6f, 1.65f, 5.6f, 2.1f), null, true, 22);
    Kit.Lathe(brass, A(5.2f, 2.8f, 7.6f, 2.9f), null, false, 22);
    Kit.Lathe(gl, A(7.5f, 2.2f, 7.7f, 1.8f, 7.8f, 0.05f), null, true, 16);
    Kit.Lathe(brass, A(0.1f, 2.15f, 1.1f, 2.2f), null, false, 20);
    if (q.b > 0) {
      V3 a = Kit.At(0, 8.2f, 0);
      int i = (int)Math.Floor(a.x), j = (int)Math.Floor(a.y), r = q.b > 0.5f ? 2 : 1;
      for (int k = -r; k <= r; k++) {
        Kit.Px(i + k, j, 40, LIGHT, 3);
        Kit.Px(i, j + k, 40, LIGHT, 3);
      }
    }
    Kit.Pop();
  }

  // ================= 7 paint set =================
  // three pots in a wooden carrier and a brush. n: colour on the brush (0 red, 1 yellow, 2 blue), a: how empty
  static readonly Mat[] PAINTS = { M("#F0444C", 1), M("#FFCB2E", 1), M("#3B8CF5", 1) };
  public static Mat PaintOf(int i) { return PAINTS[((i % 3) + 3) % 3]; }
  static void Paint(ToyLook q) {
    Mat wood = M("#C98A4E"), dark = M("#9A6232"), tin = STEEL;
    if (q.d >= 0.5f) ToyPics.Easel((int)(q.c + 0.5f), (int)(q.d + 0.5f), wood, dark);
    Kit.Box(null, -8, -2.6f, 2.5f, 8, 0, 3.3f, delegate(float x, float y, float f) {
      return f == 0 && Fr(x * 0.17f + 0.4f * S(y * 2)) < 0.12f ? dark : wood;
    });
    Kit.Box(wood, -8, -2.6f, -3.3f, 8, 0, -2.5f);
    for (int i = -1; i < 2; i += 2) Kit.Box(wood, i * 7.6f - 0.4f, -2.6f, -3.3f, i * 7.6f + 0.4f, 0, 3.3f);
    Kit.Box(dark, -8, -0.6f, -3, 8, 0, 3);
    for (int i = 0; i < 3; i++) {
      float x = (i - 1) * 5.0f, lv = -6.4f;
      Mat p = PAINTS[i];
      int k = i;
      Turned(null, x, -0.6f, 0, delegate(float a, float h, float f) {
        float an = a > 0.5f ? a - 1 : a;
        float d1 = k == 0 ? 0.04f : k == 1 ? -0.07f : 0.09f, d2 = d1 - 0.13f;
        float drip = Math.Abs(an - d1) < 0.045f ? 3.4f : Math.Abs(an - d2) < 0.04f ? 1.9f : 0.9f;
        return h < -6.0f + drip ? p : h > -0.8f || Math.Abs(h + 2.0f) < 0.2f ? Mat.Dim(tin) : tin;
      }, false, true, 0, 2.15f, -6.0f, 2.15f);
      Kit.join = true;
      Ring(p, x, lv, 0, 2.15f, 0.42f, 18);
      Kit.join = false;
      Turned(p, x, 0, 0, null, false, false, lv + 0.4f, 2.0f, lv + 0.35f, 2.0f);
    }
    Kit.Push();
    Kit.Move(-5.0f, -5.0f, -0.6f);
    Kit.TurnZ(16);
    Kit.Tube(M("#E8A54C", 1), 0, 0, 0, 0, -6.6f, 0, 0.6f, 0.7f, null, 8);
    Kit.Tube(STEEL, 0, -6.6f, 0, 0, -8.0f, 0, 0.95f, 0.95f, null, 10);
    Kit.Lathe(null, A(-8.0f, 0.9f, -9.2f, 1.25f, -10.6f, 0.9f, -11.6f, 0.1f), delegate(float a, float h, float f) {
      return h > -9.0f ? M("#E9D3A4") : PAINTS[((q.n % 3) + 3) % 3];
    }, true, 14);
    Kit.Pop();
  }

  // ================= 8 blanket =================
  // folded three times: blue wool, two cream stripes at each end, stars. a: how flat somebody sits on it (0..1)
  static readonly Mat BL = Mat.Steps("#1E2A78", "#2A3A9C", "#3448BC", "#4459D8", "#6E83F2", "#C9D2FF", 0), CREAM =
      M("#FFF1D2"), STAR = Mat.Glow("#FFDC5E");
  static Mat Wool(float x) {
    float a = Math.Abs(x);
    return a > 5.5f && a < 6.4f || a > 3.9f && a < 4.7f ? CREAM : BL;
  }
  static void Blanket(ToyLook q) {
    float hh = 2.15f * (1 - 0.4f * q.a), y = 0;
    float[] of = { 0.1f, -0.35f, 0.25f };
    Pat top = delegate(float a, float b, float f) { return Wool(a); };
    for (int i = 0; i < 3; i++) {
      float x0 = -7.4f + of[i], x1 = 7.4f + of[i], yt = y - hh, ym = y - hh / 2, sx = of[i];
      Kit.Box(null, x0, yt, -4.4f, x1, y, 3.6f, delegate(float a, float b, float f) {
        return Wool(f == 4 || f < 2 ? a - sx : 0);
      });
      Kit.join = true;
      Kit.Tube(null, x0, ym, 3.6f, x1, ym, 3.6f, hh / 2, hh / 2, delegate(float a, float h, float f) {
        return f != 0 ? BL : Wool(h - 7.4f);
      }, 14);
      Kit.join = false;
      y = yt;
    }
    Star(STAR, -1.9f, y - 0.1f, -0.4f);
    Star(STAR, 2.3f, y - 0.1f, -1.6f);
    Kit.Dot(STAR, 0.4f, y - 0.1f, 2.6f, 1, 1, 3, 0.7f);
    Kit.Dot(STAR, -0.9f, -hh * 1.5f, 4.9f, 1, 1, 3, 0.9f);
    Kit.Dot(STAR, 2.2f, -hh * 0.5f, 4.9f, 1, 1, 3, 0.9f);
  }

  // ================= 9 kite =================
  // a: how full of wind it is (0..1), b: a spring gust in the tail
  static void Kite(ToyLook q) {
    Mat r = RED, y = YEL, b = BLUE, g = GREEN, st = M("#7A4E26"), w = Mat.Glow("#FFFFFF");
    float bow = 1.2f + 2.2f * q.a, cy = -10.6f;
    Kit.Flap(r, 0, -17, 0, -6.4f, cy, 0, 0, cy, bow);
    Kit.Flap(y, 0, -17, 0, 0, cy, bow, 6.4f, cy, 0);
    Kit.Flap(b, 0, 0, 0, 0, cy, bow, -6.4f, cy, 0);
    Kit.Flap(g, 0, 0, 0, 6.4f, cy, 0, 0, cy, bow);
    Kit.Line(st, 0, -17, 0, 0, cy, bow, 1, 3, 0.6f);
    Kit.Line(st, 0, cy, bow, 0, 0, 0, 1, 3, 0.6f);
    Kit.Line(st, -6.4f, cy, 0, 0, cy, bow, 1, 3, 0.5f);
    Kit.Line(st, 0, cy, bow, 6.4f, cy, 0, 1, 3, 0.5f);
    float[] tl = new float[8 * 3];
    for (int i = 0; i < 8; i++) {
      float k = i / 7f, sw = S(q.t * (2.2f + 5 * q.a) - k * 5 + q.seed) * (0.5f + 1.2f * q.a) * k;
      tl[3 * i] = 0.2f + 9.5f * k - q.a * k * 3;
      tl[3 * i + 1] = (-1.8f + 1.7f * C(k * 7.6f) - 1.4f * k) * (1 - q.a) + 7 * q.a * k + sw;
      tl[3 * i + 2] = 0.8f;
      if (q.rope != null) {
        tl[3 * i] = q.rope[2 * i];
        tl[3 * i + 1] = q.rope[2 * i + 1];
      }
    }
    Kit.Path(w, 1, 3, tl);
    Mat[] bw = { y, r, b };
    for (int i = 0; i < 3; i++) {
      int k = 2 + i * 2 + (i == 2 ? 1 : 0);
      float x = tl[3 * k], yy = tl[3 * k + 1];
      Kit.Dot(bw[i], x - 0.9f, yy, 0.8f, 1, 3, 3, 0.8f);
      Kit.Dot(bw[i], x + 0.9f, yy, 0.8f, 1, 3, 3, 0.8f);
    }
  }

  // ================= 10 rubber duck =================
  // a: squeezed (0..1), b: its beak open, on: it has shut its eyes
  static void Duck(ToyLook q) {
    Mat y = Mat.Steps("#A8690C", "#CF8D14", "#F0B422", "#FFD536", "#FFE98A", "#FFFFFF", 2), d = M("#F2B21E", 1), o =
        M("#F57C1F", 1);
    float s = q.a, fy = 1 - 0.34f * s, fx = 1 + 0.16f * s;
    Kit.Push();
    Kit.Stretch(fx, fy, fx);
    Kit.Ball(y, -0.2f, -3.5f, 0, 4.9f, 3.4f, 3.9f);
    Kit.join = true;
    Kit.Tube(y, -3.4f, -4.4f, 0, -5.6f, -6.9f, 0, 1.7f, 0.45f, null, 12);
    Kit.Ball(y, 1.6f, -6.4f, 0, 2.2f, 1.9f, 2.0f);
    Kit.join = false;
    Kit.Ball(y, 2.1f, -8.2f, 0, 2.85f, 2.7f, 2.7f);
    for (int i = -1; i < 2; i += 2) {
      Kit.Push();
      Kit.Move(-0.9f, -4.3f, i * 3.45f);
      Kit.TurnZ(-14);
      Kit.Ball(d, 0, 0, 0, 2.5f, 1.6f, 0.9f);
      Kit.Pop();
      if (q.on) Kit.Dot(INK, 3.6f, -8.5f, i * 1.7f, 2, 1, 3, 1.4f);
      else { Kit.Dot(INK, 3.7f, -8.7f, i * 1.75f, 1, 2, 3, 1.4f); }
    }
    Kit.Ball(o, 5.2f, -7.9f - 0.4f * q.b, 0, 1.55f, 0.62f, 1.6f);
    Kit.Ball(Mat.Dim(o), 5.0f, -7.1f + 0.5f * q.b, 0, 1.25f, 0.55f, 1.35f);
    Kit.Pop();
  }

  // ================= 11 jetpack =================
  // a: thrust (0..1), seen from behind: two tanks, a plate between them, straps
  static readonly Mat TANK = Mat.Steps("#4E5F7E", "#6C80A2", "#92A6C6", "#C3D1E6", "#EAF1FB", "#FFFFFF", 2);
  static void Jet(ToyLook q) {
    Mat t = TANK, r = RED, k = PITCH, st = IRON, belt = M("#8A5A30");
    for (int i = -1; i < 2; i += 2) {
      float x = i * 3.5f;
      Turned(null, x, 0, 0, delegate(float a, float h, float f) { return h > -5.6f && h < -4.5f ? YEL : t; }, true,
          false, -2.7f, 1.6f, -3.4f, 2.35f, -10.8f, 2.35f);
      Turned(r, x, 0, 0, null, true, false, -10.6f, 2.45f, -11.7f, 2.3f, -12.8f, 1.7f, -13.5f, 0.8f, -13.7f, 0.1f);
      Turned(st, x, 0, 0, null, false, true, -2.8f, 0.9f, -1.9f, 0.95f, -0.9f, 1.4f, 0, 1.95f);
      Turned(q.a > 0.02f ? FL2 : Mat.Glow("#0C0C10"), x, 0, 0, null, false, false, -0.9f, 1.3f, -1.0f, 1.2f);
      if (q.a > 0.02f) {
        float l = (3.5f + 6 * q.a) * (0.85f + 0.3f * S(q.t * 47 + i));
        Turned(FL1, x, 0, 0, null, true, true, 0.2f, 1.6f, l * 0.35f, 1.8f, l * 0.75f, 0.9f, l, 0.05f);
        Kit.Lift(2);
        Turned(FL2, x, 0, 0, null, true, true, 0.1f, 1.0f, l * 0.3f, 1.2f, l * 0.55f, 0.6f, l * 0.72f, 0.05f);
        Kit.Lift(1);
        Turned(FL3, x, 0, 0, null, true, true, 0.1f, 0.6f, l * 0.2f, 0.7f, l * 0.36f, 0.05f);
        Kit.Lift(-3);
      }
    }
    Kit.Box(belt, -1.7f, -9.8f, 0.6f, 1.7f, -8.2f, 1.6f);
    Kit.Box(belt, -1.7f, -5.6f, 0.6f, 1.7f, -4.0f, 1.6f);
    Kit.Box(st, -1.0f, -10.4f, -1.0f, 1.0f, -3.4f, 1.0f);
    Kit.Dot(GOLD, 0, -8.9f, 1.8f, 1, 1, 4, 0.8f);
    Kit.Dot(GOLD, 0, -4.7f, 1.8f, 1, 1, 4, 0.8f);
    Kit.Dot(q.a > 0.05f ? Mat.Glow("#FF4B3A") : Mat.Glow("#6BFF8E"), 0, -6.9f, 1.2f, 1, 1, 3, 0.9f);
    for (int i = -1; i < 2; i += 2)
      Kit.Pipe(belt, 0.5f, 0.5f, i * 1.8f, -10.4f, -1.4f, i * 2.7f, -9.8f, -3.8f, i * 2.7f, -6, -4.2f, i * 1.8f,
          -4.2f, -1.4f);
  }

  // ================= 12 magnet =================
  // a: how hard it pulls (0..1): sparks between its feet
  static float[] magnetLine;
  static void Magnet(ToyLook q) {
    if (magnetLine == null) {
      List<float> p = new List<float>();
      p.Add(-5.5f);
      p.Add(0);
      for (int i = 0; i <= 14; i++) {
        float a = 3.14159f - i * 3.14159f / 14;
        p.Add(5.5f * C(a));
        p.Add(-5.7f - 5.4f * S(a));
      }
      p.Add(5.5f);
      p.Add(0);
      p.Add(2.3f);
      p.Add(0);
      for (int i = 0; i <= 10; i++) {
        float a = i * 3.14159f / 10;
        p.Add(2.3f * C(a));
        p.Add(-5.7f - 2.3f * S(a));
      }
      p.Add(-2.3f);
      p.Add(0);
      magnetLine = p.ToArray();
    }
    Mat r = Mat.Steps("#6E1218", "#9A1B22", "#C4262F", "#EE3A42", "#FF7D77", "#FFE9E4", 1), s0 = STEEL, hi =
        M("#FF8C84");
    Kit.wall = r;
    Kit.Plate(null, delegate(float x, float y, float f) {
      if (y > -2.9f) return s0;
      float dx = x, dy = y + 5.7f, d = (float)Math.Sqrt(dx * dx + dy * dy);
      return dy < 0 && dx < 1.0f && dx > -4.2f && d > 4.0f && d < 4.9f ? hi : r;
    }, -1.9f, 1.9f, magnetLine);
    for (int i = -1; i < 2; i += 2) { Kit.Box(s0, i * 3.9f - 1.62f, -2.9f, -1.95f, i * 3.9f + 1.62f, 0.02f, 1.95f); }
    if (q.a > 0.02f)
      for (int k = 0; k < 2; k++) {
        int f = (int)(q.t * 14) + k * 5;
        float y = 1.2f + k * 1.3f + Hash(f, 3) * 1.5f, px = -3.6f, py = y;
        for (int i = 1; i <= 5; i++) {
          float x = -3.6f + i * 7.2f / 5, yy = i == 5 ? y : y + (Hash(f, i) - 0.5f) * 2.6f * q.a;
          Kit.Line(k == 0 ? FL3 : FL2, px, py, 1, x, yy, 1, 1, 3, 1);
          px = x;
          py = yy;
        }
      }
  }

  // ================= 13 plant =================
  // a: how far it has grown (0 = a sprout ... 4 = a sunflower, 6 = a giant), b: droops (0..1, thirsty), c: how far it is bent to one side (-1..1)
  // Its stem has ONE length, whatever happens to it: it bends like a rod that is held at its foot, most of all down there, and the leaves and
  // the flower turn along with it. x, y: the points of the stem, dir: which way it goes there (degrees, 0 = straight up)
  // so many degrees its tip leans when c is 1; the small sway it always has adds less than 4
  public const int STEM = 8;
  public const float BEND = 31;
  public static float StemLength(ToyLook q) { return 2.2f + Lim(q.a, 0, 6) * 3.1f; }
  static float StemDir(ToyLook q, float k) {
    return (BEND * Lim(q.c, -1, 1) + 3.6f * S(q.t * 0.9f + q.seed)) * (2 - k) * k + Lim(q.b, 0, 1) * 150 * k * k;
  }
  public static void Stem(ToyLook q, float[] x, float[] y, float[] dir) {
    float step = StemLength(q) / (STEM - 1);
    x[0] = dir[0] = 0;
    y[0] = -5.2f;
    for (int i = 1; i < STEM; i++) {
      float a = StemDir(q, (i - 0.5f) / (STEM - 1)) / 57.29578f;
      x[i] = x[i - 1] + step * S(a);
      y[i] = y[i - 1] - step * C(a);
      dir[i] = StemDir(q, i / (STEM - 1f));
    }
  }
  static void Leaf(Mat m, float x, float y, float z, float len, float up, float to) {
    Kit.Push();
    Kit.Move(x, y, z);
    Kit.TurnY(-to);
    Kit.TurnZ(-up);
    Kit.Ball(m, len * 0.55f, 0, 0, len * 0.55f, len * 0.13f + 0.25f, len * 0.30f);
    Kit.Pop();
  }
  static void Plant(ToyLook q) {
    Mat pot = M("#D2693A"), rim = M("#E37E4A"), soil = Mat.Glow("#4A2E1E"), g = M("#46B25A"), g2 = M("#2F8F4E"),
        pet = M("#FFC62E"), eye = M("#6B3F1E");
    Turned(pot, 0, 0, 0, null, false, false, 0, 2.7f, -4.6f, 3.9f);
    Turned(rim, 0, 0, 0, null, false, true, -4.2f, 4.4f, -5.9f, 4.6f);
    Turned(soil, 0, 0, 0, null, false, false, -5.3f, 4.2f, -5.35f, 4.1f);
    float gr = Lim(q.a, 0, 6), dr = Lim(q.b, 0, 1);
    int n = STEM - 1;
    float[] x = new float[STEM], y = new float[STEM], to = new float[STEM], p = new float[STEM * 3];
    Stem(q, x, y, to);
    for (int i = 0; i <= n; i++) {
      p[3 * i] = x[i];
      p[3 * i + 1] = y[i];
    }
    Kit.Pipe(g2, 0.55f + gr * 0.06f, 0.5f, p);
    int pairs = 1 + (int)Math.Min(4, gr);
    for (int i = 0; i < pairs; i++) {
      float k = pairs == 1 ? 1 : 0.28f + 0.62f * i / pairs;
      int j = Math.Min(n, (int)(k * n));
      float len = (gr < 1 ? 2.6f + gr : 3.6f - i * 0.2f + gr * 0.2f), up = 34 - dr * 80 + 4 * S(q.t * 1.3f + i);
      int sd = i % 2 == 0 ? 1 : -1;
      Kit.Push();
      Kit.Move(x[j], y[j], 0);
      Kit.TurnZ(to[j]);
      Leaf(g, 0, 0, 0, len, up, sd * 24);
      Leaf(i % 2 == 0 ? g2 : g, 0, -0.2f, 0, len, up - 6, 180 + sd * 24);
      Kit.Pop();
    }
    // the bud and the flower look where the end of the stem looks
    Kit.Push();
    Kit.Move(x[n], y[n], 0);
    Kit.TurnZ(to[n]);
    if (gr >= 2 && gr < 3) {
      Kit.Ball(g, 0, -1.2f, 0, 1.5f, 1.9f, 1.5f);
      Kit.join = true;
      Kit.Ball(pet, 0, -2.6f, 0, 0.9f, 1.0f, 0.9f);
      Kit.join = false;
    }
    if (gr >= 3) {
      float R = Math.Min(1, (gr - 2.6f) / 1.2f) * (2.4f + 0.28f * gr), lean = 14 + dr * 60;
      Kit.Push();
      Kit.Move(0, -R * 0.7f, 0.8f);
      Kit.TurnY(-20 - 34 * Lim(q.c, -1, 1));
      Kit.TurnX(-lean + 24);
      for (int i = 0; i < 12; i++) {
        float a = i * TAU / 12;
        Kit.Push();
        Kit.TurnZ(i * 30);
        Kit.Ball(i % 2 == 0 ? pet : M("#F6A91E"), R * 1.25f, 0, -0.1f, R * 0.72f, R * 0.34f, 0.35f);
        Kit.Pop();
      }
      Kit.Ball(eye, 0, 0, 0.2f, R, R, 0.9f);
      Kit.Dot(INK, -R * 0.34f, -0.2f, 1.2f, 1, 2, 3, 1);
      Kit.Dot(INK, R * 0.34f, -0.2f, 1.2f, 1, 2, 3, 1);
      Kit.Pop();
    }
    Kit.Pop();
  }

  // ================= 14 toy car =================
  // a: wheels (degrees), b: the key (degrees), on: lights
  static void Car(ToyLook q) {
    Mat r = Mat.Steps("#7A1118", "#A31A22", "#CC2A31", "#F0434A", "#FF7C74", "#FFE3DE", 1), w = LWHITE, gl =
        Mat.Steps("#2A6E96", "#3C8CB8", "#5FB2DA", "#9ADAF6", "#D4F2FF", "#FFFFFF", 2), tyre = PITCH;
    Kit.wall = r;
    float[] body = A(-8.2f, -1.8f, -8.6f, -3.6f, -8.0f, -5.0f, -5.0f, -5.7f, 4.6f, -5.7f, 7.6f, -5.0f, 8.6f, -3.6f,
        8.4f, -1.8f);
    Kit.Plate(null, delegate(float x, float y, float f) {
      float dx = x + 0.2f, dy = y + 3.7f;
      if (dx * dx + dy * dy < 2.6f) return w;
      return y > -2.6f ? Mat.Dim(r) : Math.Abs(y + 4.0f) < 0.42f && Math.Abs(dx) > 2.2f ? w : r;
    }, -3.5f, 3.5f, body);
    float[] cab = A(-4.6f, -5.6f, -3.0f, -8.5f, 1.8f, -8.7f, 4.2f, -5.6f);
    Kit.Plate(null, delegate(float x, float y, float f) {
      return y < -8.0f || y > -6.0f || Math.Abs(x + 0.4f) < 0.45f || x < -3.6f + (-5.6f - y) * 0.5f
          || x > 3.0f - (-5.6f - y) * 0.6f ? r : gl;
    }, -2.7f, 2.7f, cab);
    Kit.Flap(gl, 2.2f, -8.3f, -2.2f, 2.2f, -8.3f, 2.2f, 4.1f, -5.8f, 2.2f, 4.1f, -5.8f, -2.2f);
    Kit.Dot(INK, -0.2f, -3.7f, 3.6f, 1, 3, 3, 0.6f);
    for (int j = -1; j < 2; j += 2) {
      Kit.Ball(q.on ? FL3 : GOLD, 8.2f, -3.8f, j * 2.3f, 0.7f, 0.8f, 0.8f);
      for (int i = -1; i < 2; i += 2) Wheel(tyre, STEEL, i * 5.1f, -2.2f, j * 3.4f, 2.2f, 0.95f, q.a);
    }
    Kit.Box(STEEL, 7.8f, -2.4f, -3.2f, 9.0f, -1.4f, 3.2f);
    Kit.Push();
    Kit.Move(-8.4f, -4.0f, 0);
    Kit.TurnX(q.b);
    Kit.Tube(GOLD, 0, 0, 0, -1.8f, 0, 0, 0.5f, 0.5f, null, 8);
    for (int j = -1; j < 2; j += 2) {
      Kit.Plate(GOLD, delegate(float x, float y, float f) {
        float dx = x + 2.9f, dy = Math.Abs(y) - 1.75f;
        return dx * dx + dy * dy < 0.5f ? null : GOLD;
      }, -0.4f, 0.4f, -1.6f, j * 0.3f, -1.4f, j * 2.0f, -2.2f, j * 3.3f, -3.6f, j * 3.3f, -4.5f, j * 2.0f, -4.0f,
          j * 0.6f);
    }
    Kit.Pop();
  }

  // ================= 15 cardboard box =================
  // a: flaps (0 = shut, 1 = wide open). half: 0 = all of it, 1 = only what is behind somebody in it, 2 = only what is in front of him
  static readonly Mat KRAFT = M("#D29E60"), KRAFTIN = M("#94643A"), KRAFTTOP = M("#E2B87E"), TAPE = M("#F0DCAE");
  public static int half;
  static void Carton(ToyLook q) {
    // wide enough for him (his body is 18.3), with a rim on both sides
    Mat o = KRAFT, i0 = KRAFTIN;
    float W = 10.6f, H = 10.0f, D = 6.8f, th = 0.6f, op = q.a;
    if (half != 2) {
      Kit.Box(null, -W, -H, -D, W, 0, -D + th, delegate(float x, float y, float f) {
        return f == 0 ? i0 : f == 4 ? KRAFTTOP : o;
      });
      for (int s0 = -1; s0 < 2; s0 += 2) {
        int sd = s0;
        Kit.Box(null, s0 > 0 ? W - th : -W, -H, -D, s0 > 0 ? W : -W + th, 0, D, delegate(float x, float y, float f) {
          return f == (sd > 0 ? 3 : 2) ? i0 : f == 4 ? KRAFTTOP : o;
        });
      }
      Kit.Box(i0, -W, -0.4f, -D, W, 0, D);
    }
    if (half != 1) {
      Kit.Box(null, -W, -H, D - th, W, 0, D, delegate(float x, float y, float f) {
        return f == 1 ? i0 : f == 4 ? KRAFTTOP : o;
      });
      Decal("..T.....T../.TTT...TTT./TTTTT.TTTTT/..T.....T../..T.....T../.........../TTTTTTTTTTT", 0, -3.0f, D);
    }
    if (half != 1) {
      float an = Lp(0, 236, op) * 0.0174533f, l = 3.9f, y1 = -H - S(an) * l, z1 = D - C(an) * l;
      Kit.Flap(null, delegate(float u, float v, float f) {
        return Math.Abs(u - 0.5f) < 0.075f ? TAPE : f > 0 ? i0 : o;
      }, -W, -H, D, W, -H, D, W - 0.4f, y1, z1, -W + 0.4f, y1, z1);
    }
    if (half != 2) {
      {
        float an = Lp(0, 112, op) * 0.0174533f, l = 4.4f;
        Kit.Flap(null, delegate(float u, float v, float f) {
          return Math.Abs(u - 0.5f) < 0.075f ? TAPE : f > 0 ? o : i0;
        }, -W, -H, -D, W, -H, -D, W - 0.4f, -H - S(an) * l, -D + C(an) * l, -W + 0.4f, -H - S(an) * l, -D +
            C(an) * l);
      }
      for (int s0 = -1; s0 < 2; s0 += 2) {
        float an = Lp(0, 158, op) * 0.0174533f, l = 5.0f, x1 = s0 * (W - C(an) * l), y1 = -H - S(an) * l - 0.1f;
        int sd = s0;
        Kit.Flap(null, delegate(float u, float v, float f) { return f > 0 == sd > 0 ? i0 : o; }, s0 * W, -H, -D,
            s0 * W, -H, D, x1, y1, D - 0.6f, x1, y1, -D + 0.6f);
      }
    }
  }

  // ================= 16 the nuke =================
  // They have no idea. a: the little propeller at its nose (degrees), b: how deep the button is pressed (0..1), c: it hums (0..1): the lamp
  // turns red and the needle climbs, n: 0 = nobody has painted it, 1 = it has a face, 2 = flowers, 3 = stripes; d: polish on the button (0..1)
  static readonly float[] NUKE = { -14.6f, 3.0f, -12.0f, 4.1f, -8.6f, 5.7f, -4.4f, 6.85f, 0.4f, 7.2f, 5.0f, 7.0f,
      9.0f, 6.0f, 12.2f, 4.4f, 14.4f, 2.7f };
  // what the Clawds paint on it, seen from the side: h = along it, y = below its middle. 1 a grin with teeth like on an old plane,
  // 2 flowers, 3 stripes to make it faster. The other side gets the same
  static readonly string[] GRIN = { "..www...", "..wkw...", "..www...", "........", "rwrwrwrw", ".rrrrrrr",
      "..wrwrw." };
  static readonly string[] DAISY = { ".p.p.", "ppppp", ".pyp.", "ppppp", ".p.p." };
  static readonly float[] BLOOM = { -5.9f, -3.6f, 9.4f, -2.6f, -6.3f, 3.2f, 9.0f, 3.2f, -11.8f, -0.4f };
  static readonly Mat ROSE = M("#FF8FB8"), SKY = M("#7EC8FF"), WOOL = M("#D9483B"), WOOL2 = M("#FFE9C9");
  static float Fat(float h) {
    for (int i = 2; i < NUKE.Length; i += 2)
      if (h <= NUKE[i]) return Lp(NUKE[i - 1], NUKE[i + 1], (h - NUKE[i - 2]) / (NUKE[i] - NUKE[i - 2]));
    return 2.7f;
  }
  static Mat Painted(int art, float h, float v, bool mark) {
    float y = Fat(Cl(h, -14.6f, 14.4f)) * S(v / 7);
    if (art == 1) {
      if (h < 6.8f) return null;
      int i = (int)Math.Floor(h - 6.8f), j = (int)Math.Floor(y + 3.4f);
      if (i > 7 || j < 0 || j > 6) return OLIVE;
      char c = GRIN[j][i];
      return c == 'w' ? WHITE : c == 'k' ? PITCH : c == 'r' ? RED : OLIVE;
    }
    if (mark) return null;
    if (art == 2) {
      for (int i = 0; i < BLOOM.Length; i += 2) {
        int a = (int)Math.Floor(h - BLOOM[i] + 2.5f), b = (int)Math.Floor(y - BLOOM[i + 1] + 2.5f);
        if (a < 0 || b < 0 || a > 4 || b > 4 || DAISY[b][a] == '.') continue;
        return DAISY[b][a] == 'y' ? YEL : i % 6 == 0 ? ROSE : i % 6 == 2 ? WHITE : SKY;
      }
      return h > 7.9f && h < 11.7f || h < -3.4f && h > -8.2f && y > 0 ? OLIVE : null;
    }
    return y > -4.6f && y < -0.6f && !(h < -3.6f && y > -0.9f) ? y < -3.7f || y > -1.5f ? WHITE : RED : null;
  }
  static void Nuke(ToyLook q) {
    const float cy = -7.2f;
    Kit.Push();
    Kit.Move(0, cy, 0);
    if (q.roll != 0) Kit.TurnX(q.roll);
    if (q.c > 0) Kit.Move(0, 0.18f * q.c * S(q.t * 70), 0);
    Kit.Push();
    Kit.TurnZ(-90);
    Mat txt = Mat.Glow("#C6D29A"), ol = OLIVE, seam = Mat.Dim(Mat.Dim(OLIVE));
    const float TX = 2.0f;
    int art = q.n;
    Kit.Lathe(null, NUKE, delegate(float a, float h, float f) {
      // v: down along the skin, 0 = right in front of you
      if (f != 0) return ol;
      float an = a > 0.5f ? a - 1 : a, v = -an * TAU * 7.0f, dx = h - TX, dy = v, d =
          (float)Math.Sqrt(dx * dx + dy * dy);
      if (art != 0) {
        Mat pm = Painted(art, h, v, d < 4.45f);
        if (pm != null) return pm;
      }
      if (d < 4.45f) {
        if (d < 0.85f) return PITCH;
        if (d < 1.35f || d > 3.85f) return HAZ;
        double g = Math.Atan2(dy, dx) / TAU * 3 + 0.75;
        g -= Math.Floor(g);
        return Math.Abs(g - 0.5) > 0.25 ? HAZ : PITCH;
      }
      if (h > 8.3f && h < 11.3f) return Fr((v * 1.0f + h) / 3.9f) < 0.5f ? HAZ : PITCH;
      if (Math.Abs(h + 9.0f) < 0.42f || Math.Abs(h - 7.6f) < 0.3f) return seam;
      if (h < -3.6f && h > -8.0f && v > 0.5f && v < 4.3f) {
        float r = (v - 0.5f) / 1.55f;
        int row = (int)r;
        if (r - row < 0.52f) {
          float c0 = (h + 8.0f) / 0.8f;
          int ci = (int)c0;
          bool on = row == 0 ? ci != 2 : row == 1 ? ci != 3 && ci < 5 : ci > 0 && ci < 4;
          if (on) return txt;
        }
      }
      return ol;
    }, true, 40);
    Kit.join = false;
    // steel nose with its little propeller
    Kit.Lathe(STEEL, A(14.2f, 2.9f, 15.4f, 2.3f, 16.4f, 1.0f, 17.4f, 0.8f), null, true, 20);
    Kit.Pop();
    Kit.Push();
    Kit.Move(17.3f, 0, 0);
    Kit.TurnX(q.a);
    for (int i = 0; i < 2; i++) {
      Kit.Push();
      Kit.TurnX(i * 180);
      Kit.TurnY(0);
      Kit.Ball(GOLD, 0, -1.9f, 0, 0.5f, 1.6f, 0.95f);
      Kit.Pop();
    }
    Kit.Ball(GOLD, 0.3f, 0, 0, 0.8f);
    Kit.Pop();
    // the tail: four fins in a round shroud
    for (int i = 0; i < 4; i++) {
      Kit.Push();
      Kit.TurnX(45 + i * 90);
      Kit.Plate(OLIVE2, -0.45f, 0.45f, -8.6f, -5.0f, -14.0f, -7.0f, -18.4f, -7.0f, -17.0f, -1.2f, -13.0f, -2.6f);
      Kit.Pop();
    }
    Kit.Push();
    Kit.TurnZ(-90);
    Kit.Lathe(null, A(-19.0f, 6.9f, -15.0f, 6.9f), delegate(float a, float h, float f) {
      return h < -18.0f ? HAZ : OLIVE2;
    }, false, 32, true);
    Kit.Pop();
    // on its back: a loop to lift it by, and the button
    Kit.Pipe(STEEL, 0.6f, 0.6f, 4.6f, -6.6f, 0, 4.8f, -8.6f, 0, 6.6f, -8.6f, 0, 6.8f, -6.2f, 0);
    Kit.Push();
    Kit.Move(-4.6f, -6.6f, 0);
    Kit.TurnZ(-6);
    Kit.Box(null, -3.6f, -1.0f, -2.8f, 3.6f, 0.8f, 2.8f, delegate(float a, float b, float f) {
      return Fr((a + b * 1.0f) / 2.4f) < 0.5f ? HAZ : PITCH;
    });
    Kit.Lathe(STEEL, A(-0.9f, 2.9f, -1.7f, 2.75f), null, false, 20);
    float dn = 1.3f * q.b;
    Kit.Lathe(BUTTON, A(-1.4f, 2.2f, -2.9f + dn, 2.2f, -3.7f + dn, 1.7f, -4.15f + dn, 0.7f, -4.2f + dn, 0.1f), null,
        true, 20);
    if (q.d > 0.5f) {
      V3 a = Kit.At(-0.9f, -3.7f + dn, 1.0f);
      int i = (int)Math.Floor(a.x), j = (int)Math.Floor(a.y);
      Kit.Px(i, j, 40, LIGHT, 3);
      if (Fr(q.t * 0.6f) < 0.25f) {
        Kit.Px(i - 1, j, 40, LIGHT, 3);
        Kit.Px(i + 1, j, 40, LIGHT, 3);
        Kit.Px(i, j - 1, 40, LIGHT, 3);
        Kit.Px(i, j + 1, 40, LIGHT, 3);
      }
    }
    Kit.Pop();
    // the scarf that was knitted for it: once around, and its two ends hang down in front
    if (q.on) {
      Kit.Push();
      Kit.TurnZ(-90);
      Kit.Lathe(null, A(7.0f, 6.2f, 7.2f, 7.6f, 8.5f, 7.9f, 10.0f, 7.0f, 10.2f, 5.4f),
          delegate(float a, float h, float f) { return Fr(a * 12 + 0.1f) < 0.5f ? WOOL : WOOL2; }, true, 48, true);
      Kit.Pop();
      for (int i = 0; i < 2; i++) {
        Kit.Push();
        Kit.Move(7.7f + 1.9f * i, 0.6f, 6.9f - 0.5f * i);
        Kit.TurnZ(10 - 22 * i + 2 * S(q.t * 1.3f + i));
        Kit.Box(null, -1.4f, -1.2f, -0.2f, 1.4f, 5.6f - 0.9f * i, 0.9f, delegate(float a, float b, float f) {
          return Fr(b / 2.6f + 0.3f) < 0.5f ? WOOL : WOOL2;
        });
        Kit.Pop();
      }
    }
    // the lamp: green while all is well
    bool red = q.c > 0.02f;
    Kit.Dot(PITCH, -10.6f, -1.2f, 5.0f, 4, 4, 2, 0.4f);
    if (!red || Fr(q.t * (1.2f + 2 * q.c)) < 0.6f)
      Kit.Dot(Mat.Glow(red ? "#FF4B3A" : Fr(q.t * 0.35f + 0.1f) < 0.8f ? "#6BFF8E" : "#2C7A44"), -10.6f, -1.2f, 5.4f,
          2, 2, 3, 0.9f);
    else Kit.Dot(Mat.Glow("#6A1812"), -10.6f, -1.2f, 5.4f, 2, 2, 3, 0.9f);
    Kit.Pop();
  }

  // ================= the trash can =================
  // a: how far the lid is open (0..1), b: something is inside and bumps the lid (0..1). half as for the box
  public static bool noLid;
  static Mat Tin { get { return Mat.Steps("#4C5568", "#626C80", "#7D889C", "#9DA8BB", "#C6CEDB", "#FFFFFF", 1); } }
  public static void Lid() {
    Mat m = Tin;
    Turned(m, 0, 0, 0, null, true, false, 0.2f, 6.1f, -0.7f, 6.1f, -1.9f, 4.4f, -2.5f, 1.4f);
    Kit.Pipe(m, 0.6f, 0.6f, -1.8f, -2.2f, 0, -1.6f, -3.9f, 0, 1.6f, -3.9f, 0, 1.8f, -2.2f, 0);
  }
  public static void Can(ToyLook q) {
    Mat m = Tin, dk = Mat.Glow("#14161C"), d = Mat.Dim(m);
    float H = 11.4f;
    if (half != 1)
      Turned(null, 0, 0, 0, delegate(float a, float h, float f) {
        return Fr(a * 12 + 0.25f) < 0.34f && h < -1.2f && h > -H + 1.8f ? d : m;
      }, false, true, 0, 4.4f, -H, 5.5f);
    if (half == 0) Turned(dk, 0, 0, 0, null, false, false, -H + 0.7f, 5.2f, -H + 0.6f, 5.1f);
    if (half == 1) Turned(dk, 0, 0, -1.0f, null, false, true, -H + 5, 4.6f, -H + 0.2f, 5.1f);
    Ring(m, 0, -H, 0, 5.5f, 0.6f, 24);
    if (half != 1) Ring(m, 0, -0.5f, 0, 4.5f, 0.45f, 22);
    if (half != 2 && !noLid) {
      Kit.Push();
      Kit.Move(5.6f, -H - 0.3f - 0.8f * q.b, 0);
      Kit.TurnZ(104 * Ez(q.a) + 7 * q.b);
      Kit.Move(-5.6f, 0, 0);
      Lid();
      Kit.Pop();
    }
  }
}
