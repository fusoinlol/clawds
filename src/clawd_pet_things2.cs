// Clawd the desktop pet: solid models of the things that lie, roll and fly about (Toy, clawd_pet_home.cs). The same Kit and the same
// pixel size as he has himself; how it works: top of clawd_pet_gear.cs and clawd_pet_solid.cs. Here 0,0,0 = the point it stands on.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;

static partial class Things {
  // the twelve corners of an icosahedron: where the dents of a snowball are
  static V3[] corners;
  static V3[] Corners() {
    if (corners != null) return corners;
    List<V3> l = new List<V3>();
    l.Add(new V3(0, -1, 0));
    l.Add(new V3(0, 1, 0));
    for (int i = 0; i < 5; i++) {
      l.Add(new V3(0.8944f * Co(i * TAU / 5), -0.4472f, 0.8944f * S(i * TAU / 5)));
      l.Add(new V3(0.8944f * Co((i + 0.5f) * TAU / 5), 0.4472f, 0.8944f * S((i + 0.5f) * TAU / 5)));
    }
    corners = l.ToArray();
    return corners;
  }
  // a football: one black patch in the middle, five round it that go round while it rolls, and always a white edge, so that it stays a ball
  // on a dark desktop. r = half its width, rot = how far it has rolled
  public static void Football(float r, float rot) {
    Mat w = Mat.Steps("#8C95AA", "#B4BCCD", "#D3D9E5", "#EEF1F7", "#FFFFFF", "#FFFFFF", 0), d = Mat.Glow("#1E2029");
    if (r < 0.4f) return;
    float mid = r * 0.31f, far = r * 0.66f, half = Math.Max(0.72f, r * 0.20f);
    Kit.Move(0, -r, 0);
    Kit.TurnZ((float)Math.Round(rot / 12) * 12);
    Kit.Ball(null, 0, 0, 0, r, r, r, delegate(float x, float y, float z) {
      float l = (float)Math.Sqrt(x * x + y * y + z * z);
      if (l < 1e-4f) return w;
      x *= r / l;
      y *= r / l;
      if (x * x + y * y < mid * mid) return d;
      for (int i = 0; i < 5; i++) {
        float dx = x - far * S(i * TAU / 5), dy = y + far * Co(i * TAU / 5);
        if (dx * dx + dy * dy < half * half) return d;
      }
      return w;
    });
  }

  // a juggling ball with a white belt, a little bigger than his eye is high; turn = 0 to 7
  static readonly Dictionary<string, Sheet> beads = new Dictionary<string, Sheet>();
  public static Sheet Bead(string col, int turn) {
    string key = col + turn;
    Sheet s;
    if (beads.TryGetValue(key, out s)) return s;
    Mat m = C(col, 1), w = White;
    Kit.Begin(1, 90, 0, 0, 0, 0, 1e9f);
    Kit.TurnX(24);
    Kit.TurnZ(turn * 45);
    Kit.Ball(null, 0, 0, 0, 3.0f, 3.0f, 3.0f, delegate(float x, float y, float z) {
      return Math.Abs(y) < 0.24f ? w : m;
    });
    s = new Sheet();
    Kit.Out(s, null);
    beads[key] = s;
    return s;
  }

  // ---------- snow ----------
  static readonly V3[] LUMPS = { new V3(0.62f, -0.66f, 0.42f), new V3(-0.72f, -0.36f, 0.59f),
      new V3(0.10f, 0.80f, 0.59f), new V3(0.80f, 0.34f, -0.49f), new V3(-0.50f, 0.52f, -0.69f),
      new V3(-0.12f, -0.55f, -0.83f) };
  // r = half its width; its lumps and dents turn with it
  public static void Snowball(float r, float rot) {
    if (r < 0.4f) return;
    Mat w = White, d = Mat.Dim(w);
    V3[] c = Corners();
    Kit.Move(0, -r, 0);
    Kit.TurnX(20);
    Kit.TurnZ((float)Math.Round(rot / 8) * 8);
    Kit.Ball(null, 0, 0, 0, r, r, r, delegate(float x, float y, float z) {
      foreach (V3 q in c) if (x * q.x + y * q.y + z * q.z > 0.966f) return d;
      return w;
    });
    Kit.join = true;
    foreach (V3 q in LUMPS) Kit.Ball(w, q.x * r * 0.76f, q.y * r * 0.76f, q.z * r * 0.76f, r * 0.33f);
    Kit.join = false;
  }
  // b = half the width of the lower ball. stage 1: one ball, 2: the head is on, 3: his nose, 4: eyes, arms, scarf and hat. melt 0 to 1
  // melt 0 to 1: he gets wide and low, the head sinks in, and a puddle grows under him
  public static void Snowman(float b, int stage, float melt) {
    Mat w = White, k = Black, r = C("#E5484D"), cr = C("#FFF1D6"), br = C("#6B4A2A"), ice = C("#BFDDF6", 1);
    float m = melt, by = b * (1 - 0.74f * m), bx = b * (1 + 0.42f * m), h = b * 0.72f * (1 - 0.22f * m), hy1 =
        h * (1 - 0.30f * m), neck = -by * 1.80f, hy = neck - hy1 * 0.66f;
    if (m > 0.04f)
      Kit.Lathe(ice, new float[] { -0.9f, bx * (0.55f + 0.5f * m), -0.3f, bx * (0.9f + 0.62f * m), 0.2f,
          bx * (0.86f + 0.62f * m) });
    Kit.Ball(w, 0, -by * 0.93f, 0, bx, by * 0.97f, bx);
    if (stage < 2) return;
    Kit.Ball(w, 0, hy, 0, h, hy1 * 0.97f, h);
    if (stage >= 3) {
      Kit.Tube(C("#F58A2C"), h * 0.84f, hy + hy1 * 0.08f, 0, h * 0.84f + 4.6f, hy + hy1 * 0.20f + 1.6f * m, 0, 1.1f,
          0.2f, null, 8);
    }
    if (stage < 4) return;
    for (int i = -1; i < 2; i += 2) {
      V3 d = new V3(0.84f, -0.36f, i * 0.44f).Unit;
      Kit.Dot(k, d.x * h, hy + d.y * hy1, d.z * h, 2, 2, 2, 1.2f);
      float dr = b * 0.55f * m;
      Kit.Pipe(br, 0.6f, 0.45f, 0.4f, -by * 1.22f, i * bx * 0.78f, 0.9f, -by * 1.22f - b * 0.33f + dr,
          i * (bx * 0.78f + b * 0.50f), 0.6f, -by * 1.22f - b * 0.76f + dr * 2, i * (bx * 0.78f + b * 0.88f));
      Kit.Line(br, 0.8f, -by * 1.22f - b * 0.40f + dr, i * (bx * 0.78f + b * 0.58f), 1.6f, -by * 1.22f - b * 0.34f +
          dr, i * (bx * 0.78f + b * 0.96f), 1, 3);
    }
    for (int i = -2; i < 3; i++) {
      V3 d = new V3(0.88f, 0.50f - 0.05f * i * i, i * 0.17f).Unit;
      Kit.Dot(k, d.x * h, hy + d.y * hy1, d.z * h, 1, 1, 2, 1.2f);
    }
    for (int i = 0; i < 3; i++) {
      float a = -0.62f + i * 0.42f;
      Kit.Dot(k, bx * Co(a), -by * 0.93f + by * 0.97f * S(a), 0, 2, m > 0.6f ? 1 : 2, 2, 1.2f);
    }
    Kit.Push();
    Kit.Move(0, neck + 0.2f, 0);
    Kit.Lathe(null, new float[] { -1.5f, h * 0.72f, -1.2f, h * 1.00f, 1.0f, h * 1.05f, 1.4f, h * 0.80f },
        delegate(float a, float y, float f) { return Fr(a * 9) < 0.5f ? r : cr; });
    Kit.Move(h * 0.90f, 0.8f, h * 0.42f);
    Kit.TurnZ(-9 - 40 * m);
    Kit.Box(null, -0.7f, 0, -1.4f, 0.4f, 5.4f, 1.4f, delegate(float a, float y, float f) {
      return y > 4.6f ? cr : Fr(y * 0.42f) < 0.5f ? r : cr;
    });
    Kit.Pop();
    Kit.Push();
    Kit.Move(-0.3f, hy - hy1 * 0.80f, 0);
    Kit.TurnZ(-8 - 12 * m);
    Kit.Lathe(k, new float[] { 0.5f, h * 1.02f, -0.3f, h * 1.02f });
    Kit.Lathe(k, new float[] { -0.2f, h * 0.64f, -h * 1.05f, h * 0.68f });
    Kit.Lathe(r, new float[] { -0.3f, h * 0.67f, -1.7f, h * 0.675f }, null, true, 28, true);
    Kit.Pop();
  }
  public static void Glint(float e) {
    // one flash, then a little pause
    Kit.Ball(C("#D8A22E", 2), 0, -1.1f, 0, 2.3f, 1.7f, 2.3f);
    Kit.Dot(Mat.Glow("#FFFFFF"), -0.8f, -2.0f, 1.4f, 1, 1, 3, 2);
    float p = Fr(e * 0.75f);
    int n = p < 0.55f ? (int)Math.Round(5 * S(p / 0.55f * 3.14f)) : 0;
    if (n < 1) return;
    Mat a = Mat.Glow("#FFE27A"), b = Mat.Glow("#FFFFFF");
    const int x = 1, y = -4;
    Kit.Px(x, y, 40, b, 3);
    for (int i = 1; i <= n; i++) {
      Mat q = i > n * 0.55f ? a : b;
      Kit.Px(x + i, y, 40, q, 3);
      Kit.Px(x - i, y, 40, q, 3);
      Kit.Px(x, y - i, 40, q, 3);
      if (y + i < 0) Kit.Px(x, y + i, 40, q, 3);
    }
    if (n > 3)
      for (int i = -1; i < 2; i += 2) {
        Kit.Px(x + i, y - 1, 40, a, 3);
        Kit.Px(x + i, y + 1, 40, a, 3);
      }
  }

  // ---------- animals ----------
  // ph = where he is in his step, go: he walks. He waddles: leans from foot to foot, his tail goes along
  public static void Duck(float grow, float ph, bool go, bool small) {
    Mat y = small ? C("#FFD84F") : White, wg = small ? C("#F4C02F") : C("#DDE4F2"), o = C("#F58A2C", 1), od =
        Mat.Dim(o), k = Mat.Glow("#1B1B22"), hi = Mat.Glow("#FFFFFF"), bl = C("#4C8DFF");
    Kit.Grow(grow);
    float s = go ? S(ph) : 0, c = go ? Co(ph) : 0;
    for (int i = -1; i < 2; i += 2) {
      float fx = 0.5f + i * s * 1.9f, up2 = Math.Max(0, i * c) * 1.5f;
      Kit.Tube(od, 0.2f, -3.4f, i * 1.5f, fx, -0.6f - up2, i * 1.7f, 0.5f, 0.45f, null, 8);
      Kit.Flap(o, fx - 1.0f, -0.4f - up2, i * 1.7f, fx + 2.3f, -0.2f - up2, i * 1.7f - 1.5f, fx + 2.3f, -0.2f - up2,
          i * 1.7f + 1.5f);
      Kit.Dot(o, fx + 1.0f, -0.4f - up2, i * 1.7f, 2, 1, 3, 1);
    }
    Kit.Push();
    Kit.Move(0, -3.2f, 0);
    Kit.TurnX(8 * s);
    Kit.Ball(y, 0, -2.4f, 0, 5.4f, 3.5f, 3.7f);
    Kit.join = true;
    Kit.Ball(y, 2.7f, -3.0f, 0, 2.9f, 3.0f, 3.0f);
    Kit.Push();
    Kit.Move(-4.3f, -4.0f, 0);
    Kit.TurnZ(32 + 6 * s);
    Kit.Ball(y, -1.2f, 0, 0, 2.6f, 1.2f, 1.6f);
    Kit.Pop();
    Kit.Tube(y, 3.1f, -4.0f, 0, 4.0f, -8.0f, 0, 2.2f, 1.8f);
    Kit.join = false;
    // little ones have big heads
    Kit.Push();
    Kit.Move(4.4f, -9.4f, 0);
    Kit.TurnZ(3 * c);
    float hr = small ? 3.9f : 3.0f;
    Kit.Ball(y, 0, small ? 0.4f : 0, 0, hr, hr * 0.94f, hr * 0.94f);
    float bk = small ? 0.9f : 0;
    Kit.Ball(o, 3.4f + bk, 0.5f + bk, 0, 2.2f, 0.75f, 1.6f);
    Kit.Ball(od, 3.0f + bk, 1.3f + bk, 0, 1.6f, 0.5f, 1.2f);
    for (int i = -1; i < 2; i += 2) {
      Kit.Dot(k, 1.6f + bk, -0.9f + bk, i * (2.3f + bk), 1, 2, 3, 1.4f);
      if (!small) Kit.Dot(hi, 1.9f, -1.6f, i * 2.3f, 1, 1, 3, 1.5f);
    }
    Kit.Pop();
    // the big one wears a bow
    if (!small) {
      for (int i = -1; i < 2; i += 2) Kit.Ball(bl, 4.2f, -6.0f, i * 1.5f, 1.0f, 0.9f, 1.4f);
      Kit.Ball(bl, 5.3f, -6.0f, 0, 0.9f, 0.9f, 0.9f);
    }
    for (int i = -1; i < 2; i += 2) {
      Kit.Push();
      if (i < 0) Kit.Mirror();
      Kit.Move(-0.4f, -3.4f, 3.2f);
      Kit.TurnX(-6 - 9 * Math.Abs(s));
      Kit.TurnZ(-6);
      Kit.Ball(wg, -0.6f, 0.5f, 0.3f, 3.2f, 1.9f, 0.9f);
      Kit.Ball(Mat.Dim(wg), -3.0f, 0.8f, 0.2f, 1.9f, 0.8f, 0.6f);
      Kit.Pop();
    }
    Kit.Pop();
  }
  public static void Snail(float e, bool go) {
    Mat b = C("#F2DCA6"), d = C("#DDB873"), sh = C("#E09A1E", 2), sc = C("#FFD24A", 2), ln = C("#A5650F", 1), k =
        Mat.Glow("#1B1B22"), w = Mat.Glow("#FFFFFF"), pk = Mat.Glow("#F59A8C");
    float s = go ? 0.6f * S(e * 3) : 0, hx = 8.0f + s;
    Kit.Ball(d, 0.6f + s * 0.5f, -0.9f, 0, 8.8f + s * 0.6f, 1.0f, 2.7f);
    Kit.Ball(b, 0.8f + s * 0.5f, -1.8f, 0, 7.4f, 1.3f, 2.2f);
    Kit.join = true;
    Kit.Tube(b, 4.6f, -1.8f, 0, hx - 0.4f, -5.2f, 0, 2.1f, 1.8f);
    Kit.Ball(b, hx, -5.8f, 0, 2.3f, 2.1f, 2.1f);
    Kit.join = false;
    for (int i = -1; i < 2; i += 2) {
      float sx = hx + 1.4f + 0.7f * S(e * 1.7f + i), sy = -11.2f + 0.5f * S(e * 2.3f + i * 2);
      Kit.Pipe(d, 0.55f, 0.45f, hx + 0.4f, -7.2f, i * 0.9f, hx + 1.0f, -9.2f, i * 1.6f, sx, sy, i * 2.1f);
      Kit.Ball(w, sx, sy - 0.4f, i * 2.1f, 1.35f);
      Kit.Dot(k, sx + 0.9f, sy - 0.4f, i * 2.2f, 1, 2, 3, 1.6f);
      Kit.Line(d, hx + 1.9f, -5.2f, i * 0.9f, hx + 3.4f, -4.6f + 0.4f * S(e * 4 + i), i * 1.4f, 1, 3);
      Kit.Dot(pk, hx + 1.0f, -5.0f, i * 1.9f, 1, 1, 3, 1);
    }
    Kit.Dot(k, hx + 2.2f, -4.8f, 0.9f, 2, 1, 3, 1);
    Kit.Push();
    Kit.Move(-1.6f, -6.6f + 0.2f * S(e * 3), 0);
    Kit.TurnZ(-12 + 3 * s);
    Pat sp = delegate(float x, float y, float z) {
      float r = (float)Math.Sqrt(x * x + y * y), q = Fr(r * 2.35f - (float)Math.Atan2(y, x) / TAU * (z < 0 ? -1
          : 1) + 0.15f);
      return q < 0.22f ? ln : q < 0.62f ? sc : sh;
    };
    Kit.Ball(null, 0, 0, 0, 5.8f, 5.5f, 3.7f, sp);
    Kit.join = true;
    Kit.Ball(null, 0, 0, 0, 3.2f, 3.0f, 4.5f, delegate(float x, float y, float z) {
      return sp(x * 0.55f, y * 0.55f, z);
    });
    Kit.join = false;
    Kit.Pop();
  }

  // ---------- visitors from above ----------
  // the saucer: lamps run round its rim, somebody green looks out of the dome
  public static void Ufo(float e, bool beam) {
    Mat m = Mat.Steps("#3E465C", "#566079", "#75809B", "#97A3BC", "#BFC9DC", "#F2F6FD", 1), v = C("#6B57E8", 1), g =
        C("#6FDB7E"), k = Mat.Glow("#15151C"), w = Mat.Glow("#FFFFFF"), on = Mat.Glow("#FFF1A8"), of =
        Mat.Glow("#A98BFF"), cy = Mat.Glow("#6FE3E8"), d = Mat.Dim(m);
    Kit.Lathe(null, new float[] { -4.0f, 7.2f, -2.9f, 11.5f, -1.2f, 17.0f, -0.2f, 18.4f, 0.8f, 17.4f, 2.8f, 11.0f,
        3.9f, 6.6f }, delegate(float a, float y, float f) {
          if (y > -1.0f && y < 0.7f) return v;
          return y < -1.0f && Fr(a * 12) < 0.07f || y > 0.7f && Fr(a * 10) < 0.08f ? d : m;
        }, true, 40);
    Kit.Lathe(beam ? Mat.Glow("#D8FFD8") : k, new float[] { 3.9f, 5.6f, 4.3f, 5.2f });
    for (int i = 0; i < 12; i++) {
      float a = i * TAU / 12 + 0.13f;
      bool lit = ((int)(e * 9) + i) % 4 == 0;
      Kit.Ball(lit ? on : i % 2 == 0 ? of : cy, 14.8f * Co(a), -1.9f, 14.8f * S(a), 1.35f);
    }
    float n = 1.2f * S(e * 1.1f), nod = 0.3f * S(e * 2.7f);
    Kit.Push();
    Kit.Move(0, -7.0f + nod, 0);
    Kit.TurnY(n * 18);
    Kit.Ball(g, 0, 3.0f, 0, 2.2f, 2.0f, 2.2f);
    Kit.Ball(g, 0, -0.4f, 0, 3.1f, 3.3f, 3.0f);
    for (int i = -1; i < 2; i += 2) {
      Kit.Dot(k, 2.4f, -0.2f, i * 1.5f, 2, 3, 3, 1.4f);
      Kit.Dot(w, 2.6f, -1.0f, i * 1.5f + 0.3f, 1, 1, 3, 1.8f);
      Kit.Line(g, 0, -3.4f, i * 0.8f, 0.4f, -5.2f, i * 1.9f, 1, 3);
      Kit.Dot(on, 0.4f, -5.4f, i * 2.0f, 1, 1, 3, 1);
    }
    Kit.Pop();
    Kit.Glass(0.16f, 0.75f);
    Kit.Ball(Mat.Glow("#A8E6FF"), 0, -4.0f, 0, 7.4f, 9.4f, 7.4f, delegate(float x, float y, float z) {
      return y > 0.06f ? null : Mat.Glow("#A8E6FF");
    });
    Kit.Glass(0);
    for (int i = 0; i < 4; i++) Kit.Dot(w, 3.0f, -11.4f + i * 1.3f, 4.6f + i * 0.5f, 1, 1, 3, 3);
  }
  // the light under it: L picture pixels long, half as wide as w0 at the top and w1 at the bottom, rings run up in it
  public static void Beam(float e, int L, float w0, float w1) {
    for (int j = 4; j < L; j++) {
      float q = j / (float)L, h = w0 + (w1 - w0) * q, a = 0.62f - 0.40f * q, r = Fr((1 - q) * 3 + e * -0.9f);
      if (r < 0.10f) a += 0.24f;
      int n = (int)Math.Round(h);
      for (int i = -n; i <= n; i++) {
        bool rim = Math.Abs(i) > n - 2;
        if (rim && ((i + j) & 1) == 0) continue;
        Kit.Film(i, j, -30, r < 0.10f ? 0xE6FFE6 : 0xB4FFBE, a * (rim ? 0.6f : 1));
      }
    }
  }
  // a mouse pointer that has lost its way. Its tip is on 0,0; awake: it has eyes
  public static void Pointer(bool awake, float e) {
    Mat k = Mat.Steps("#0E0E14", "#17171F", "#1F1F29", "#2A2A36", "#3A3A48", "#6A6A7C", 0), w =
        Mat.Steps("#9AA3BA", "#BCC4D6", "#DDE3EE", "#FFFFFF", "#FFFFFF", "#FFFFFF", 0), ink = Mat.Glow("#1B1B22");
    Kit.Plate(k, -1.2f, 1.2f, 0, 0, 0, 22.9f, 5.5f, 17.7f, 9.4f, 26.8f, 13.8f, 25.0f, 9.9f, 16.1f, 16.6f, 16.1f);
    Kit.Plate(w, -1.6f, 1.6f, 1.3f, 3.1f, 1.3f, 19.9f, 5.9f, 15.2f, 10.0f, 25.1f, 12.2f, 24.2f, 8.1f, 14.8f, 13.6f,
        14.8f);
    if (!awake) return;
    bool shut = Fr(e * 0.31f) < 0.04f;
    float l = 0.6f * S(e * 1.1f);
    for (int i = 0; i < 2; i++) Kit.Dot(ink, 3.9f + i * 4.0f + l, 10.6f + i * 0.5f, 1.8f, 1, shut ? 1 : 3, 3, 1);
  }
  static float[] star5;
  static float[] Star5(float R, float r) {
    float[] q = new float[20];
    for (int i = 0; i < 10; i++) {
      float a = i * TAU / 10 - 1.5708f, l = i % 2 == 0 ? R : r;
      q[2 * i] = l * Co(a);
      q[2 * i + 1] = l * S(a);
    }
    return q;
  }
  // a falling star: way = where it comes from (degrees on the screen), its tail is L picture pixels long
  public static void Comet(float e, float way, int L) {
    if (star5 == null) star5 = Star5(6.4f, 3.0f);
    float dx = Co(way * 0.0174533f), dy = S(way * 0.0174533f);
    int n0 = Math.Min(70, L + 8);
    Kit.Push();
    Kit.Facing(1);
    Kit.Roll(e * 260);
    Kit.Plate(Mat.Steps("#C98A1C", "#E0A22A", "#F6C445", "#FFE27A", "#FFF4C0", "#FFFFFF", 1), -1.4f, 1.4f, star5);
    Kit.Pop();
    Kit.Ball(Mat.Glow("#FFFDF0"), 0, 0, 2, 2.0f);
    for (int j = -n0; j <= n0; j++)
      for (int i = -n0; i <= n0; i++) {
        float d = i * dx + j * dy, o = Math.Abs(i * dy - j * dx);
        if (d < 1 || d > L) continue;
        float q = d / L, h = 5.2f * (1 - q * 0.86f);
        if (o > h) continue;
        float a = (1 - q) * (1 - 0.55f * o / h);
        if (q > 0.35f && ((i + j) & 1) == 0) a *= 0.35f;
        Kit.Film(i, j, -20, o < h * 0.4f ? 0xFFF9DC : q < 0.5f ? 0xFFD25A : 0xFF9C5A, a * 0.9f);
      }
  }
  // a present under a parachute. 0,0,0 = the floor under the present. Landed: only the present
  public static void Chute(float e, bool down) {
    if (down) {
      Present(0, 0, 1.2f);
      return;
    }
    Mat r = C("#E5484D"), c = C("#FFF1D6"), rd = Mat.Dim(Mat.Dim(r)), cd = Mat.Dim(Mat.Dim(c)), ln =
        Mat.Glow("#E6EAF2");
    const float R = 14.5f, top = -39;
    float br = 1 + 0.03f * S(e * 3.1f);
    for (int i = 0; i < 8; i++) {
      float a = (i + 0.5f) * TAU / 8;
      Kit.Line(ln, 0, -13.4f, 0, R * br * Co(a), top + 13.0f, R * br * S(a), 1, 3);
    }
    Kit.Cloth(null, 48, 9, delegate(float u, float v) {
      float a = u * TAU, rib = Math.Abs(S(a * 4));
      float rr = R * br * S(v * 1.52f) * (1 + 0.04f * rib * v), y = top +
          13.6f * (1 - Co(v * 1.52f)) - (v > 0.7f ? (v - 0.7f) * 4.6f * rib : 0);
      return new V3(rr * Co(a), y, rr * S(a));
    }, delegate(float u, float v, float f) {
      bool red = (int)(u * 8) % 2 == 0;
      return v < 0.09f ? r : f > 0 ? red ? rd : cd : red ? r : c;
    });
    Present(0, 0, 1.2f);
  }

  // ---------- Santa ----------
  // 0,0,0 = the middle of his belly
  static void Reindeer(float ph, bool red) {
    Mat f = C("#9A6536"), l = C("#C79A66"), d = C("#6E4524"), k = Mat.Glow("#1B1B22"), a = C("#E2C08A"), h =
        C("#D23A3F"), g = Gold;
    float s = S(ph);
    for (int i = -1; i < 2; i += 2)
      for (int j = 0; j < 2; j++) {
        float x = j == 0 ? -3.2f : 3.0f, w = S(ph + (j == 0 ? 0 : 2.4f) + i * 0.35f) * 2.8f;
        Kit.Pipe(i < 0 ? d : f, 0.75f, 0.5f, x, 0.8f, i * 1.3f, x + w * 0.6f, 3.4f, i * 1.4f, x +
            w * 1.3f - (j == 0 ? 0.8f : -0.4f), 6.0f, i * 1.4f);
        Kit.Dot(k, x + w * 1.3f - (j == 0 ? 0.8f : -0.4f), 6.4f, i * 1.4f, 1, 1, 3, 1);
      }
    Kit.Ball(f, 0, -0.6f, 0, 5.0f, 2.5f, 2.2f);
    Kit.join = true;
    Kit.Tube(f, 3.4f, -1.2f, 0, 6.0f, -5.4f, 0, 1.8f, 1.3f);
    Kit.join = false;
    Kit.Ball(l, -5.0f, -1.8f, 0, 1.0f, 1.2f, 0.9f);
    Kit.Push();
    Kit.Move(1.7f, -0.6f, 0);
    Kit.TurnZ(90);
    Kit.Lathe(h, new float[] { -0.55f, 2.62f, 0.55f, 2.62f }, null, true, 20, true);
    Kit.Pop();
    Kit.Dot(g, 2.0f, 1.8f, 1.2f, 1, 1, 3, 1);
    Kit.Ball(f, 7.0f, -6.6f, 0, 2.3f, 1.5f, 1.4f);
    Kit.Ball(l, 8.8f, -6.0f, 0, 1.3f, 1.0f, 1.0f);
    Kit.Ball(red ? Mat.Glow("#FF3B4A") : k, 10.0f, -6.6f, 0, red ? 1.1f : 0.6f);
    for (int i = -1; i < 2; i += 2) {
      Kit.Dot(k, 7.6f, -7.2f, i * 1.3f, 1, 1, 3, 1);
      Kit.Ball(f, 5.4f, -7.6f, i * 1.5f, 0.9f, 0.5f, 0.8f);
      Kit.Path(a, 1, 4, 6.0f, -8.0f, i * 0.7f, 5.2f, -10.4f, i * 1.8f, 6.4f, -12.6f, i * 2.4f);
      Kit.Line(a, 5.2f, -10.4f, i * 1.8f, 3.6f, -11.8f, i * 2.2f, 1, 4);
    }
  }
  // x = forward; 0,0,0 = the middle of the sleigh
  public static void Sleigh(float e) {
    Mat r = C("#D23A3F", 1), g = Gold, b = C("#8A5A2B"), sk = C("#F3CBA0"), w = White, k = Black, m = C("#3DBA70"),
        bl = C("#5A8CFF"), y = C("#FFD25A");
    float bob = 0.9f * S(e * 5);
    for (int i = 3; i >= 0; i--) {
      Kit.Push();
      Kit.Move(20 + i * 15, S(e * 5 + i * 0.9f) * 1.7f - 2 - i * 0.7f, 0);
      Reindeer(e * 11 + i * 1.4f, i == 3);
      Kit.Pop();
    }
    Kit.Push();
    Kit.Move(0, bob, 0);
    Kit.Path(b, 1, 3, 4.8f, -6.0f, 1.5f, 22, -3.6f + S(e * 5) * 1.7f - bob, 2.2f, 37, -4.4f +
        S(e * 5 + 0.9f) * 1.7f - bob, 2.2f, 52, -5.0f + S(e * 5 + 1.8f) * 1.7f - bob, 2.2f, 67, -5.6f +
        S(e * 5 + 2.7f) * 1.7f - bob, 2.2f);
    for (int i = -1; i < 2; i += 2) {
      Kit.Pipe(g, 0.55f, 0.5f, -14, 7.0f, i * 3.6f, 8, 7.0f, i * 3.6f, 11.6f, 5.0f, i * 3.6f, 12.2f, 2.6f, i * 3.6f);
      Kit.Line(g, -8, 4, i * 3.6f, -8.6f, 7, i * 3.6f, 1, 3);
      Kit.Line(g, 3, 4, i * 3.6f, 3.4f, 7, i * 3.6f, 1, 3);
    }
    Kit.Plate(r, -4.6f, 4.6f, -15, -9, -11.6f, -9, -8.4f, -2.4f, 5, -2.4f, 8.2f, -6, 10.4f, -5, 6.4f, 4.4f, -11.4f,
        4.4f);
    for (int i = -1; i < 2; i += 2) {
      Kit.Path(g, 1, 4, -15, -9, i * 4.8f, -11.6f, -9, i * 4.8f, -8.4f, -2.4f, i * 4.8f, 5, -2.4f, i * 4.8f, 8.2f,
          -6, i * 4.8f, 10.4f, -5, i * 4.8f);
      Kit.Path(g, 1, 3, -9, 1.2f, i * 4.8f, -5, 0, i * 4.8f, -1, 1.2f, i * 4.8f, 3, 0, i * 4.8f);
    }
    Kit.Ball(b, -7.4f, -6.4f, 0, 4.4f, 5.0f, 3.9f);
    Kit.Box(m, -10.4f, -13.4f, -1.8f, -7.0f, -10.0f, 1.6f, delegate(float a, float c, float f) {
      return Math.Abs(a + 8.7f) < 0.55f ? y : m;
    });
    Kit.Box(bl, -6.4f, -12.6f, -1.6f, -3.6f, -9.8f, 1.2f, delegate(float a, float c, float f) {
      return Math.Abs(a + 5) < 0.5f ? w : bl;
    });
    Kit.Ball(r, 1.2f, -5.4f, 0, 3.7f, 4.4f, 3.5f);
    Kit.Ball(k, 1.4f, -3.2f, 0, 3.8f, 0.8f, 3.6f);
    Kit.Ball(sk, 1.9f, -11.0f, 0, 2.6f, 2.5f, 2.5f);
    Kit.Ball(w, 2.9f, -9.3f, 0, 2.3f, 2.5f, 2.4f);
    Kit.Ball(sk, 4.4f, -10.9f, 0, 0.7f);
    for (int i = -1; i < 2; i += 2) Kit.Dot(k, 4.0f, -11.7f, i * 1.0f, 1, 1, 3, 1.2f);
    Kit.Push();
    Kit.Move(1.7f, -13.0f, 0);
    Kit.Lathe(w, new float[] { -0.8f, 2.3f, -0.2f, 2.9f, 0.7f, 2.6f });
    Kit.Pop();
    Kit.Pipe(r, 2.3f, 0.6f, 1.6f, -13.8f, 0, 0.8f, -15.6f, 0, -1.4f, -16.8f, 0, -3.4f, -16.0f + 0.6f * S(e * 5), 0);
    Kit.Ball(w, -4.0f, -15.8f + 0.6f * S(e * 5), 0, 1.1f);
    float wv = S(e * 7);
    Kit.Pipe(r, 1.3f, 1.1f, 1.4f, -7.4f, 3.0f, 2.6f, -10.0f, 5.0f, 3.2f + wv * 1.4f, -13.0f, 5.4f);
    Kit.Ball(m, 3.4f + wv * 1.6f, -14.2f, 5.4f, 1.3f);
    Kit.Pipe(r, 1.3f, 1.1f, 2.0f, -7.4f, -2.4f, 4.8f, -6.0f, -1.5f);
    Kit.Pop();
  }

  // the grappling hook that bit into the edge of the screen: three claws, a shaft, the rope tied round it. 0,0,0 = where the point went in
  public static void Hook() {
    Mat r = C("#D8AE6E"), r2 = C("#9C7440");
    for (int i = 0; i < 3; i++) {
      Kit.Push();
      Kit.TurnY(i * 120);
      Kit.Pipe(Iron, 1.1f, 0.9f, 0, -2.4f, 0, -0.3f, -4.8f, 0, -1.7f, -6.1f, 0, -3.5f, -5.6f, 0, -4.4f, -3.6f, 0);
      Kit.join = true;
      Kit.Tube(Iron, -4.4f, -3.6f, 0, -4.0f, 0.4f, 0, 0.9f, 0.1f, null, 8);
      Kit.join = false;
      Kit.Pop();
    }
    Kit.Tube(Iron, 0, -3.0f, 0, 0, 2.6f, 0, 1.1f, 1.1f);
    Kit.Tube(null, 0, 1.8f, 0, 0, 5.6f, 0, 1.8f, 1.6f, delegate(float a, float h, float f) {
      return Fr(h * 0.55f + a) < 0.4f ? r2 : r;
    });
  }
  // the top end of a ladder: two rails, a rung every 5 units, a nail in each. 0,0,0 = the middle of its top
  public static void Ladder() {
    Mat w = C("#D49A5A"), d = C("#A56C35"), g = C("#B9803F"), n = Mat.Glow("#E6EAF2");
    for (int i = 0; i < 7; i++)
      Kit.Tube(null, -10.4f, 3.4f + i * 5.2f, 0, 10.4f, 3.4f + i * 5.2f, 0, 1.0f, 1.0f,
          delegate(float a, float h, float f) { return Fr(h * 0.13f + a * 2) < 0.12f ? d : g; }, 10);
    for (int i = -1; i < 2; i += 2) {
      int q = i;
      Kit.Tube(null, i * 10.4f, 0, 0, i * 10.4f, 40, 0, 1.45f, 1.45f, delegate(float a, float h, float f) {
        return Fr(a * 3 + S(h * 0.31f + q) * 0.22f) < 0.16f ? d : w;
      });
      Kit.Ball(w, i * 10.4f, 0, 0, 1.45f, 0.9f, 1.45f);
      for (int j = 0; j < 7; j++) Kit.Dot(n, i * 10.4f, 3.4f + j * 5.2f, 1.4f, 1, 1, 3, 1);
    }
  }
}
