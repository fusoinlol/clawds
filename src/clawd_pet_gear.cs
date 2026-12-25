// Clawd the desktop pet: everything he wears and everything in his paws. Each thing is a small model (clawd_pet_solid.cs) that
// belongs to his body: it is turned by the same angle as he is, hidden where he is in front of it, and drawn on his own pixel
// grid. There are no pictures that get swapped, mirrored or squeezed when he turns.
//   Gear()       puts his body, arms and legs in the way first, then draws hat, glasses, scarf, pack and what he holds
//   Things.Hat   the hats. 0,0,0 = the middle of the top of his head
//   Things.Held  what he can hold. 0,0,0 = his paw
// Units: about one picture pixel. His body: 18.3 wide (z -9.14 .. 9.14), 11.75 high, 10.4 deep (x -5.22 .. 5.22).
//        x = forward, the way he looks; y = down; z = to his right (on the left of the picture when he looks at us).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // one unit of the models in Clawd pixels
  public const float GU = 0.7663f;
  readonly Sheet gearPic = new Sheet();
  readonly Rectangle[] armR = new Rectangle[2], legR = new Rectangle[4];
  readonly float[] armD = new float[2], legD = new float[4];
  // pompoms, tassels, tails: they swing when he moves and lag when he turns
  readonly Spring swing = new Spring(0), twist = new Spring(0), tipS = new Spring(0), leeS = new Spring(0);
  float yawWas;

  void GearStep(float dt) {
    V ac = Rot(accel, -rot.x) * (1 / u);
    float side = ac.x;
    swing.v -= Cl(side, -500, 500) * dt * 3.2f;
    swing.To(0, 2.4f, 0.22f, dt);
    swing.x = Cl(swing.x, -55, 55);
    float d = Wrap(yaw.x - yawWas);
    yawWas = yaw.x;
    twist.x = Cl(twist.x - d * 0.55f, -60, 60);
    twist.To(0, 2.2f, 0.3f, dt);
    tipS.To(P.amt, 4, 0.9f, dt);
    leeS.To(Cl(-VX / Math.Max(1, 60 * s) * 6, -26, 26), 1.5f, 0.8f, dt);
  }
  float GearYaw { get { return (float)Math.Round(Wrap(yaw.x) / 1.5f) * 1.5f; } }
  // how near the surface of his body is at a place across the picture (picture pixels from the middle)
  float Near(float x) {
    float c = Cos, n = Math.Abs(Sin), a = Math.Abs(c), w = u * sX, m = M * w, b = 7 * a * w;
    bool left = m > 0;
    if (x > m - b && x < m + b) {
      float k = b < 0.5f ? 0.5f : (x - (m - b)) / (2 * b);
      return (4 * a + (left ? Lerp(7, -7, k) : Lerp(-7, 7, k)) * n) * w;
    }
    float o = Math.Abs(x - (left ? m - b : m + b)) / Math.Max(1, 8 * n * w);
    return (7 * n + 4 * a - 8 * a * Math.Min(1, o)) * w;
  }
  // same whole pixels as in BodyBox
  void InTheWay() {
    float c = Cos, n = Math.Abs(Sin), b = 7 * Math.Abs(c), m = M, W = b + 4 * n, w = u * sX;
    int L0 = -Rd(W * w), R0 = Rd(W * w), T = -Rd(9 * u * sY), F0 = Math.Max(L0, Rd((m - b) * w)), F1 =
        Math.Min(R0, Rd((m + b) * w));
    bool left = m > 0;
    float corner = 7 * n * w + 4 * Math.Abs(c) * w, back = 7 * n * w - 4 * Math.Abs(c) * w, off = -7 * n * w +
        4 * Math.Abs(c) * w;
    if (F1 > F0) Kit.Block(F0, T, F1, 0, left ? corner : off, left ? off : corner);
    if (left && F0 > L0) Kit.Block(L0, T, F0, 0, back, corner);
    if (!left && R0 > F1) Kit.Block(F1, T, R0, 0, corner, back);
    for (int i = 0; i < 2; i++)
      if (armR[i].Width > 0) Kit.Block(armR[i].Left, armR[i].Top, armR[i].Right, armR[i].Bottom, armD[i], armD[i]);
    for (int i = 0; i < 4; i++)
      if (legR[i].Width > 0 && legR[i].Height > 0)
        Kit.Block(legR[i].Left, legR[i].Top, legR[i].Right, legR[i].Bottom, legD[i], legD[i]);
  }
  public double TimerFrac { get { return K.TimerFrac; } }
  // for round things with stripes: they turn with him in steps of d degrees
  public float StepOf(float d) {
    float y = GearYaw;
    return y - (float)Math.Round(y / d) * d;
  }
  // flat things in his paw show us their face and turn a little with him
  public float Lean3() { return 32 * (float)Math.Sin(Rad(GearYaw)); }
  // from the paw to the tip of the fishing rod, in picture pixels, forward and down
  public V RodRel() {
    V d = RodTip() - Hand(1);
    return new V(d.x * dir, d.y);
  }
  // how far the wheels under him have turned
  public float RollOf(int i) { return X / Math.Max(1, 1.45f * GU * mapU) * dir + i; }
  bool Shades { get { return P.eyes == "cool" || P.eyes == "3d" || In3D || K.tNow < shadesUntil && surf != "held"; } }
  void Gear(Graphics g, Stub[] st) {
    string hat = HatNow;
    bool any = hat != null || scarf != null || Shades || P.h0 != null || P.h1 != null || P.over != null
        && P.over[0] != '#' || P.prop != null && P.prop != "juggle";
    if (!any) return;
    float t = (float)(K.tNow % 1000), k = u * GU;
    Kit.Begin(k, GearYaw, 0, 0, 0, 0, 1e9f);
    InTheWay();
    Things.t = t;
    Things.swing = swing.x;
    Things.twist = twist.x;
    Things.lee = leeS.x;
    Things.home = this;
    if (hat != null) {
      Kit.Push();
      Kit.Move(0, -9 / GU * sY, 0);
      Things.t = t + whirl;
      Things.worn = true;
      Things.Hat(hat, sX, sY);
      Things.worn = false;
      Things.t = t;
      Kit.Pop();
    }
    if (Shades) Things.Glasses(sX, sY, P.eyes == "3d" || In3D);
    if (scarf != null || P.prop == "scarf") Things.Scarf(scarf == null ? "#E5484D" : scarf, sX, sY);
    if (P.prop != null && P.prop != "juggle" && P.prop != "scarf") {
      Kit.Push();
      Things.flip = dir;
      Things.Prop(P.prop, sX, sY, HipH / GU);
      Kit.Pop();
    }
    for (int i = 0; i < 2; i++) {
      bool lead = (i == 0 ? -1 : 1) == dir;
      string it = lead ? P.h1 : P.h0;
      if (it == null) continue;
      Stub b = st[i];
      V3 o = Kit.At(0, 0, 0);
      Kit.Push();
      Look hq = hold[lead ? 1 : 0];
      Kit.Shift(Rd((b.tx + hq.ox) * u) - o.x, Rd((b.ty + hq.oy) * u) - o.y, armD[i] +
          (P.front && lead ? 0.6f : -0.2f) * u - o.z);
      if (i == 1) Kit.Mirror();
      Things.up = Cl((armH[i].x / sY - 1.5f) / 7f, 0, 1);
      Things.fore = Cl(armZ[i].x / 5.2f, -0.6f, 1);
      Things.low = (Rd(HipH * u) - Rd(b.ty * u)) / k;
      Things.flip = dir;
      Things.tip = tipS.x;
      if (!Props.Held(it, lead ? 1 : 0, this)) Things.Held(it, P.amt, P.front && lead);
      Kit.Pop();
    }
    if (P.over != null && P.over[0] != '#') {
      Kit.Push();
      Kit.Move(0, -9 / GU * sY - (hat == null ? 0 : Things.HatHigh(hat)), 0);
      Things.up = 1;
      Things.fore = 0;
      Things.flip = dir;
      Things.tip = 0;
      if (!Props.Held(P.over, 2, this)) Things.Over(P.over);
      Kit.Pop();
    }
    Kit.Out(gearPic, null);
    gearPic.Show(g, Rd(hipPt.x), Rd(hipPt.y), 1);
  }
}

static partial class Things {
  // time; how far loose ends swing and lag (degrees); the wind of his own running
  public static float t, swing, twist, lee, up, fore, low, tip, flip;
  public static int tint = -2;
  static readonly string[] BALS = { "#E5484D", "#5AA9E6", "#FFD25A", "#C77DFF" };
  public static bool worn;
  public static Buddy home;
  static Mat C(string h) { return Mat.Of(h, 0); }
  static Mat C(string h, float shine) { return Mat.Of(h, shine); }
  static float S(double a) { return (float)Math.Sin(a); }
  static float Co(double a) { return (float)Math.Cos(a); }
  const float TAU = 6.283185f;
  static float Fr(float a) { return a - (float)Math.Floor(a); }

  // ---------- shapes the Kit does not have ----------
  // a skin over rings: each ring = height, half length (x), half width (z), and how far its middle is moved (x, z). sq = 2: ovals, more = squarer
  static void Loft(Mat mt, float sq, Pat p, params float[] r) {
    int n = r.Length / 5, nb = Math.Max(6, (n - 1) * 4);
    float pw = 2 / sq;
    Kit.Cloth(mt, 28, nb, delegate(float a, float b) {
      float f = b * (n - 1);
      int i = Math.Min(n - 2, (int)f);
      float k = f - i;
      float[] v = new float[5];
      for (int j = 0; j < 5; j++) {
        float a0 = r[Math.Max(0, i - 1) * 5 + j], a1 = r[i * 5 + j], a2 = r[(i + 1) * 5 + j], a3 =
            r[Math.Min(n - 1, i + 2) * 5 + j];
        v[j] = a1 + 0.5f * k * (a2 - a0 + k * (2 * a0 - 5 * a1 + 4 * a2 - a3 + k * (3 * (a1 - a2) + a3 - a0)));
      }
      float c = Co(a * TAU), s = S(a * TAU);
      return new V3(v[3] + Math.Max(0, v[1]) * Math.Sign(c) * (float)Math.Pow(Math.Abs(c), pw), v[0], v[4] +
          Math.Max(0, v[2]) * Math.Sign(s) * (float)Math.Pow(Math.Abs(s), pw));
    }, p);
  }
  static void Ring(Mat mt, float r, float thick, float y, int seg) { Ring(mt, r, r, thick, y, seg); }
  static void Ring(Mat mt, float rx, float rz, float thick, float y, int seg) {
    float[] q = new float[(seg + 1) * 3];
    for (int i = 0; i <= seg; i++) {
      q[3 * i] = rx * Co(i * TAU / seg);
      q[3 * i + 1] = y;
      q[3 * i + 2] = rz * S(i * TAU / seg);
    }
    Kit.Pipe(mt, thick, thick, q);
  }

  // a band around a box, W wide and D deep (half sizes): height, how far it stands off, height, ... The pattern gets
  // the way along the edge from the middle of his front, so stripes and dots are even all around
  static void Belt(Pat p, float W, float D, params float[] yo) {
    float per = 4 * (W + D);
    int n = yo.Length / 2;
    Kit.Cloth(null, 60, n - 1, delegate(float u, float v) {
      int k = Math.Min(n - 1, (int)(v * (n - 1) + 0.5f));
      float o = yo[2 * k + 1], s = u * per, d = D + o, w = W + o;
      if (s < W) return new V3(d, yo[2 * k], s / W * w);
      s -= W;
      if (s < 2 * D) return new V3(d - s / (2 * D) * 2 * d, yo[2 * k], w);
      s -= 2 * D;
      if (s < 2 * W) return new V3(-d, yo[2 * k], w - s / (2 * W) * 2 * w);
      s -= 2 * W;
      if (s < 2 * D) return new V3(-d + s / (2 * D) * 2 * d, yo[2 * k], -w);
      s -= 2 * D;
      return new V3(d, yo[2 * k], -w + s / W * w);
    }, delegate(float u, float v, float f) {
      float s = u * per;
      return p(s > per / 2 ? s - per : s, v, f);
    });
  }

  // ================= hats =================
  static Mat Black { get { return Mat.Steps("#0E0E14", "#16161E", "#1E1E28", "#2A2A36", "#454557", "#8E8EA6", 1); } }
  static Mat Navy { get { return Mat.Steps("#10182C", "#17223C", "#1E2C4C", "#283A62", "#3E5488", "#8FA6D8", 0); } }
  static Mat Gold { get { return Mat.Steps("#7A4E12", "#A8741C", "#D29A2C", "#F6C445", "#FFE07A", "#FFF8D8", 2); } }
  static Mat Steel { get { return Mat.Steps("#4A5162", "#6A7284", "#8E97A8", "#B4BCCB", "#D8DEE8", "#FFFFFF", 2); } }
  static Mat Lens { get { return Mat.Steps("#1E5E86", "#2C7FAE", "#4FA8D4", "#7CCBEF", "#B4E6FF", "#FFFFFF", 2); } }
  static Mat Iron { get { return Mat.Steps("#3E4556", "#596073", "#79829A", "#9CA5BA", "#C2CAD9", "#F4F7FC", 1); } }
  static Mat White { get { return Mat.Steps("#8E98B4", "#AEB8D0", "#CDD5E6", "#EEF1F8", "#FFFFFF", "#FFFFFF", 0); } }
  static Mat Straw { get { return Mat.Steps("#8A6426", "#B4863A", "#D8AC54", "#F2CF78", "#FFE7A6", "#FFF6D8", 0); } }
  public static float HatHigh(string h) {
    switch (h) {
      case "headphones":
      case "earmuffs":
        return 2;
      case "tophat":
      case "chef":
      case "wizard":
      case "witch":
      case "cone":
      case "birthday":
      case "bunny":
      case "antlers":
        return 10;
      case "goggles":
      case "bandana":
        return 0.5f;
      default:
        return 6;
    }
  }
  static readonly Dictionary<string, float> tall = new Dictionary<string, float>();
  static readonly Sheet probe = new Sheet();
  // half as wide as it is
  public static float WideOf(string h) {
    Kit.Begin(1, 0, 0, 0, 0, 0, 1e9f);
    Hat(h, 1, 1);
    Kit.Out(probe, null);
    return probe.Any ? Math.Max(-probe.Box.Left, probe.Box.Right) * Buddy.GU : 0;
  }
  // how far a hat goes above his head, in Clawd pixels
  public static float Tall(string h) {
    float v;
    if (tall.TryGetValue(h, out v)) return v;
    Kit.Begin(1, 0, 0, 0, 0, 0, 1e9f);
    float a = t, b = swing, c = twist;
    t = swing = twist = 0;
    Hat(h, 1, 1);
    t = a;
    swing = b;
    twist = c;
    Kit.Out(probe, null);
    v = probe.Any ? Math.Max(0, -probe.Box.Top) * Buddy.GU : 0;
    tall[h] = v;
    return v;
  }
  // hats are seen a little from above, and the front of the brim rests on the edge of his head
  static void Sit() {
    Kit.Nod(9);
    Kit.Move(0, -0.95f, 0);
  }
  // a loose end that hangs down from here: n small balls, getting thinner; ends with a tuft or a ball
  static void Tail(Mat m, float x, float y, float z, float len, float r0, float r1, Mat end, float re) {
    float a = (swing + twist * 0.6f) * 0.0174533f;
    float px = x, py = y, pz = z;
    int n = Math.Max(2, (int)(len / 1.2f));
    for (int i = 1; i <= n; i++) {
      float k = i / (float)n, w = a * (0.3f + 0.7f * k), qx = px - S(w) * len / n * 0.4f, qy = py + Co(w) * len / n,
          qz = pz - S(w) * len / n;
      Kit.Tube(m, px, py, pz, qx, qy, qz, Lp(r0, r1, k - 1f / n), Lp(r0, r1, k), null, 8);
      Kit.join = true;
      px = qx;
      py = qy;
      pz = qz;
    }
    Kit.join = false;
    if (end != null) Kit.Ball(end, px, py + re * 0.6f, pz, re);
  }
  static float Lp(float a, float b, float k) { return a + (b - a) * k; }
  static void Fluff(Mat m, float x, float y, float z, float r) {
    Kit.Ball(m, x, y, z, r);
    Kit.join = true;
    for (int i = 0; i < 9; i++) {
      float a = i * 2.4f, b = (i / 8f - 0.5f) * 2.6f;
      Kit.Ball(m, x + r * 0.62f * Co(a) * Co(b), y + r * 0.62f * S(b), z + r * 0.62f * S(a) * Co(b), r * 0.52f);
    }
    Kit.join = false;
  }
  static bool Zig(float a, float n) { return Fr(a * n) < 0.5f; }

  public static void Hat(string h, float sX, float sY) {
    float W = 9.14f * sX, D = 5.22f * sX;
    switch (h) {
      // a cup on each side of the head, a padded band over the top
      case "headphones":
        {
          Mat k = Black, band = Black, pad = Mat.Steps("#7E1620", "#A3202B", "#C62C36", "#E0404A", "#EE5A60",
              "#FFB4B4", 0);
          float y = 3.0f;
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            Kit.Lift(1.6f);
            Kit.Move(0, y, i * W);
            Kit.TurnX(i * 90);
            Kit.Lathe(pad, new float[] { 0, 3.0f, 0.5f, 3.4f, 1.1f, 3.2f });
            Kit.Lathe(k, new float[] { 1.0f, 3.7f, 2.0f, 3.6f, 2.8f, 2.8f });
            Kit.Lathe(pad, new float[] { 2.7f, 1.6f, 3.0f, 1.5f });
            Kit.Pop();
          }
          float[] q = new float[13 * 3];
          for (int i = 0; i <= 12; i++) {
            float a = (i / 12f - 0.5f) * 2, up = (float)Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(a), 5)), 0.5);
            q[3 * i] = 0;
            q[3 * i + 1] = 1.2f - 2.7f * up;
            q[3 * i + 2] = a * (W + 1.4f);
          }
          for (int d = -1; d < 2; d++) {
            Kit.join = d > -1;
            for (int i = 0; i < 12; i++) {
              Kit.Tube(band, d * 0.8f, q[3 * i + 1], q[3 * i + 2], d * 0.8f, q[3 * i + 4], q[3 * i + 5], 0.85f,
                  0.85f, null, 8);
              Kit.join = true;
            }
          }
          Kit.join = false;
          break;
        }
      case "earmuffs":
        {
          Mat f = C("#FF8FB1"), b = C("#E5484D");
          Kit.Push();
          Kit.Lift(1.6f);
          for (int i = -1; i < 2; i += 2) { Fluff(f, 0, 3.0f, i * (W + 1.0f), 2.7f); }
          Kit.Pop();
          float[] q = new float[13 * 3];
          for (int i = 0; i <= 12; i++) {
            float a = (i / 12f - 0.5f) * 2, up = (float)Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(a), 4)), 0.5);
            q[3 * i] = 0;
            q[3 * i + 1] = 1.4f - 2.8f * up;
            q[3 * i + 2] = a * (W + 1.1f);
          }
          Kit.Pipe(b, 0.7f, 0.7f, q);
          break;
        }
      case "party":
        {
          Sit();
          Mat a = C("#7A5CFF"), b = C("#FF5A7A"), y = C("#FFD25A");
          Kit.Lathe(null, new float[] { 0.2f, 4.4f, -8.6f, 0.5f }, delegate(float r, float hh, float f) {
            float v = Fr(r * 2 + hh * 0.17f);
            return v < 0.42f ? a : v < 0.56f ? y : b;
          });
          Ring(y, 4.4f, 0.55f, 0, 18);
          Fluff(y, 0, -9.4f, 0, 1.5f);
          break;
        }
      case "tophat":
        {
          Sit();
          Mat k = Black, r = C("#C8323C");
          Loft(k, 2.3f, null, 0.6f, 5.0f, 7.6f, 0, 0, -0.5f, 5.0f, 7.8f, 0, 0, -0.7f, 4.0f, 6.0f, 0, 0);
          Loft(null, 2, delegate(float a, float q, float f) { return q > 0.1f && q < 0.36f ? r : k; }, 0, 4.1f, 5.0f,
              0, 0, -4.4f, 4.0f, 4.9f, 0, 0, -8.8f, 4.1f, 5.0f, 0, 0);
          Loft(k, 2, null, -8.7f, 4.1f, 5.0f, 0, 0, -8.8f, 0.1f, 0.1f, 0, 0);
          break;
        }
      case "crown":
        {
          Sit();
          Mat g = Mat.Steps("#8A5A14", "#B07C1E", "#D8A22E", "#F6C445", "#FFDF78", "#FFF6CC", 1), dk =
              Mat.Glow("#8A5A14");
          Kit.Lathe(g, new float[] { 0.3f, 5.2f, -5.8f, 6.0f }, delegate(float a, float hh, float f) {
            float v = Math.Abs(Fr(a * 6 + 0.5f) - 0.5f) * 2;
            return hh < -2.4f - 3.4f * v ? null : f < 0 ? dk : g;
          }, false, 48, true);
          Ring(g, 5.35f, 0.7f, 0, 24);
          for (int i = 0; i < 6; i++) {
            float a = i * TAU / 6 + TAU / 4;
            if (Kit.At(6.1f * Co(a), 0, 6.1f * S(a)).z > Kit.At(0, 0, 0).z - 2)
              Kit.Ball(g, 6.1f * Co(a), -6.0f, 6.1f * S(a), 0.95f);
            Kit.Ball(C(i % 2 == 0 ? "#E5484D" : "#4C8DFF", 2), 5.6f * Co(a + TAU / 12), -1.5f,
                5.6f * S(a + TAU / 12), 1.0f);
          }
          break;
        }
      case "flower":
        {
          Sit();
          Kit.Move(1.2f, -0.2f, 4.2f);
          Kit.TurnZ(-14);
          Mat p = C("#FF8FB1"), y = C("#FFD25A"), l = C("#3DBA70");
          for (int i = 0; i < 2; i++) {
            Kit.Push();
            Kit.TurnY(i * 150 + 20);
            Kit.Ball(l, 2.6f, 0.2f, 0, 2.4f, 0.55f, 1.2f);
            Kit.Pop();
          }
          Kit.Tube(l, 0, 0.6f, 0, 0, -2.4f, 0, 0.6f, 0.6f);
          Kit.Move(0, -4.2f, 0);
          Kit.TurnZ(6 * S(t * 1.7f) + swing * 0.2f);
          for (int i = 0; i < 5; i++) {
            float a = i * TAU / 5 - TAU / 4;
            Kit.Ball(p, 0.2f, 2.5f * S(a), 2.5f * Co(a), 1.0f, 1.75f, 1.75f);
          }
          Kit.Ball(y, 0.5f, 0, 0, 1.3f, 1.5f, 1.5f);
          break;
        }
      case "bow":
        {
          Sit();
          Mat p = C("#FF7FA8"), d = C("#E85A8A");
          Kit.Move(0, -2.0f, 0);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            if (i < 0) Kit.Mirror();
            Kit.TurnX(-6 + swing * 0.15f);
            Loft2(p, 0.6f, 0.9f, 0.9f, 2.4f, 1.5f, 2.9f, 4.6f, 1.7f, 3.0f, 5.6f, 0.4f, 1.6f);
            Kit.Ball(d, 0.8f, 0.1f, 4.0f, 0.9f, 1.4f, 1.5f);
            Kit.Tube(d, 0, 0.6f, 0.4f, 0, 2.4f, 2.6f, 0.7f, 1.1f);
            Kit.Pop();
          }
          Kit.Ball(d, 0.3f, 0, 0, 1.5f, 1.6f, 1.3f);
          break;
        }
      case "beanie":
        {
          Sit();
          Mat a = C("#6FC6F2"), b = C("#3F8FC9");
          Loft(null, 2.8f, delegate(float r, float q, float f) {
            return Fr(r * 14 + (q > 0.5f ? 0.25f : 0)) < 0.3f ? b : a;
          }, 0.4f, 5.7f, 8.6f, 0, 0, -3.0f, 5.6f, 8.0f, 0, 0, -5.6f, 4.0f, 5.4f, 0, 0, -6.6f, 0.4f, 0.5f, 0, 0);
          Loft(null, 2.8f, delegate(float r, float q, float f) { return Zig(r, 26) ? b : C("#2F74AE"); }, 0.7f, 5.9f,
              8.9f, 0, 0, 0.6f, 6.4f, 9.4f, 0, 0, -1.8f, 6.4f, 9.3f, 0, 0, -2.0f, 5.6f, 8.4f, 0, 0);
          Fluff(White, 0, -7.9f, 0, 1.9f);
          break;
        }
      case "pumpkin":
        {
          Sit();
          Mat o = C("#F2842B"), d = C("#C75F16"), n = C("#3E8A4A"), l = Mat.Glow("#FFD25A");
          for (int i = 0; i < 9; i++) {
            float a = i * TAU / 9;
            Kit.join = false;
            Kit.Ball(o, 2.9f * Co(a), -3.6f, 2.9f * S(a), 3.3f, 3.9f, 3.3f);
          }
          Kit.Tube(n, 0, -6.9f, 0, -0.7f, -9.0f, 0.5f, 1.1f, 0.7f);
          for (int i = -1; i < 2; i += 2) Kit.Dot(l, 5.6f, -4.7f, i * 2.0f, 2, 2, 3, 2.2f);
          for (int i = -2; i <= 2; i++)
            Kit.Dot(l, 5.6f, -2.2f - (Math.Abs(i) == 2 ? 0.9f : 0), i * 1.0f, 1, 1, 3, 2.4f);
          break;
        }
      case "nightcap":
        {
          Sit();
          Mat a = C("#5B4FD6"), y = C("#FFE07A"), w = White;
          float lag = (swing + twist) * 0.05f;
          Loft(null, 2.6f, delegate(float r, float q, float f) {
            float v = Fr(r * 6 + (int)(q * 5) * 0.37f), u = Fr(q * 5);
            return v < 0.16f && u > 0.35f && u < 0.75f ? y : a;
          }, 0.3f, 5.6f, 8.6f, 0, 0, -3.6f, 5.2f, 7.4f, 0, -0.4f, -6.6f, 3.6f, 4.6f, 0, -3.4f, -6.8f, 2.4f, 2.4f, 0,
              -7.4f - lag, -4.6f, 1.5f, 1.5f, 0, -10.2f - lag * 1.5f, -2.4f, 0.8f, 0.8f, 0, -11.2f - lag * 2);
          Loft(C("#8FB4FF"), 2.8f, null, 0.7f, 5.8f, 8.9f, 0, 0, 0.5f, 6.4f, 9.4f, 0, 0, -1.5f, 6.4f, 9.3f, 0, 0,
              -1.8f, 5.6f, 8.4f, 0, 0);
          Fluff(w, 0, -1.4f, -11.4f - lag * 2.4f, 1.7f);
          break;
        }
      case "santa":
        {
          Sit();
          Mat a = C("#E23B43");
          float lag = (swing + twist) * 0.05f;
          Loft(a, 2.6f, null, 0.3f, 5.6f, 8.6f, 0, 0, -3.4f, 5.4f, 7.8f, 0, -0.4f, -7.0f, 4.0f, 5.0f, 0, -2.6f,
              -8.4f, 2.8f, 2.9f, 0, -6.4f - lag, -6.0f, 1.9f, 1.8f, 0, -10.0f - lag * 1.5f, -3.4f, 1.1f, 1.1f, 0,
              -11.6f - lag * 2);
          Loft(White, 2.8f, null, 0.9f, 5.7f, 8.8f, 0, 0, 0.8f, 6.7f, 9.8f, 0, 0, -0.6f, 7.0f, 10.0f, 0, 0, -1.9f,
              6.6f, 9.6f, 0, 0, -2.3f, 5.4f, 8.4f, 0, 0);
          Fluff(White, 0, -2.0f, -11.8f - lag * 2.4f, 1.9f);
          break;
        }
      case "hardhat":
        {
          Sit();
          Mat y = C("#FFC93A"), l = C("#FFE99C"), d = C("#D98E16");
          Loft(y, 2.3f, null, 0.2f, 5.6f, 7.4f, 0, 0, -3.2f, 5.3f, 7.0f, 0, 0, -5.6f, 3.6f, 4.8f, 0, 0, -6.5f, 0.3f,
              0.4f, 0, 0);
          // the broad rib in the middle
          Kit.Cloth(l, 3, 18, delegate(float u, float v) {
            float a = (v - 0.5f) * 2.9f;
            return new V3(6.4f * S(a), -0.6f - 7.0f * Co(a), (u - 0.5f) * 2.8f);
          });
          Loft(d, 2.4f, null, 0.6f, 5.6f, 7.4f, 0, 0, 0.6f, 7.8f, 9.0f, 1.5f, 0, -0.8f, 7.8f, 9.0f, 1.5f, 0, -1.0f,
              5.4f, 7.2f, 0, 0);
          break;
        }
      case "explorer":
        {
          Sit();
          Mat b = C("#E3C48C"), d = C("#A87B45");
          Loft(b, 2.3f, null, 0.9f, 8.2f, 10.2f, 0, 0, -0.5f, 7.6f, 9.4f, 0, 0, -1.6f, 5.6f, 7.2f, 0, 0);
          Loft(null, 2, delegate(float a, float q, float f) { return q < 0.28f ? d : b; }, -1.2f, 5.7f, 7.2f, 0, 0,
              -4.2f, 5.2f, 6.6f, 0, 0, -6.6f, 3.4f, 4.4f, 0, 0, -7.6f, 0.4f, 0.4f, 0, 0);
          Kit.Ball(d, 0, -7.9f, 0, 1.0f, 0.7f, 1.0f);
          break;
        }
      case "chef":
        {
          Sit();
          Mat w = White;
          Kit.Lathe(null, new float[] { 0.3f, 4.7f, -4.2f, 5.0f }, delegate(float r, float hh, float f) {
            return hh > -0.9f ? C("#C9D2E6") : Fr(r * 16) < 0.2f ? Mat.Dim(w) : w;
          });
          for (int i = 0; i < 7; i++) {
            float a = i * TAU / 7 + 0.4f;
            Kit.Ball(w, 3.4f * Co(a), -6.4f, 3.4f * S(a), 3.1f, 2.9f, 3.1f);
          }
          Kit.Ball(w, 0, -8.4f, 0, 3.8f, 2.4f, 3.8f);
          break;
        }
      case "cowboy":
        {
          Sit();
          Mat b = C("#A8703A"), d = C("#6E4320");
          float[] rim = new float[29 * 3];
          for (int i = 0; i <= 28; i++) {
            float a = i * TAU / 28, c = Co(a), z = S(a);
            rim[3 * i] = 7.4f * c;
            rim[3 * i + 1] = 0.1f - 3.4f * z * z * z * z;
            rim[3 * i + 2] = 10.6f * z;
          }
          Kit.Cloth(b, 28, 4, delegate(float u, float v) {
            float a = u * TAU, c = Co(a), z = S(a);
            return new V3((4.4f + 3.0f * v) * c, -0.5f + v * (0.6f - 3.4f * z * z * z * z), (5.0f + 5.6f * v) * z);
          });
          Kit.join = true;
          Kit.Pipe(b, 0.6f, 0.6f, rim);
          Kit.join = false;
          Loft(null, 2.4f, delegate(float a, float q, float f) { return q < 0.25f ? d : b; }, 0.1f, 4.6f, 5.6f, 0, 0,
              -3.4f, 4.4f, 5.2f, 0, 0, -6.6f, 4.0f, 4.4f, 0, 0, -7.2f, 3.0f, 2.6f, 0, 0, -6.2f, 0.4f, 0.3f, 0, 0);
          Kit.Dot(Mat.Glow("#F6C445"), 4.6f, -1.1f, 0, 2, 2, 4, 0.6f);
          break;
        }
      case "witch":
        {
          Sit();
          Mat p = C("#6B4FC4"), y = Mat.Glow("#FFD25A"), o = C("#3FA75A");
          float lag = swing * 0.04f;
          Loft(p, 2.2f, null, 0.8f, 7.8f, 10.4f, 0, 0, -0.1f, 7.6f, 10.0f, 0, 0, -0.9f, 4.4f, 5.6f, 0, 0);
          Loft(null, 2, delegate(float a, float q, float f) { return q < 0.17f ? o : p; }, -0.4f, 4.6f, 5.8f, 0, 0,
              -4.6f, 3.2f, 3.8f, 0, 0, -8.0f, 2.0f, 2.2f, 0.4f, -0.4f, -10.6f, 1.2f, 1.2f, 0.2f, -2.2f - lag, -11.2f,
              0.5f, 0.5f, 0, -4.4f - lag * 2);
          Kit.Dot(y, 4.8f, -1.6f, 0, 4, 3, 3, 0.6f);
          Kit.Dot(o, 4.9f, -1.6f, 0, 2, 1, 1, 0.8f);
          break;
        }
      case "wizard":
        {
          Sit();
          Mat p = C("#3E63D8"), y = Mat.Glow("#FFE07A");
          float lag = swing * 0.05f;
          Pat st = delegate(float r, float q, float f) {
            float row = (float)Math.Floor(q * 5), v = Fr(r * 5 + row * 0.41f), u = Fr(q * 5);
            return Math.Abs(v - 0.5f) * 3.4f + Math.Abs(u - 0.5f) * 1.7f < 0.42f ? y : p;
          };
          Loft(null, 2, st, 0.2f, 5.6f, 6.4f, 0, 0, -4.0f, 4.0f, 4.4f, 0, 0, -8.0f, 2.4f, 2.6f, 0, 0, -10.8f, 1.4f,
              1.4f, -0.4f, -1.0f - lag, -12.2f, 0.4f, 0.4f, -0.8f, -3.0f - lag * 2);
          Loft(C("#2B47A8"), 2, null, 0.6f, 5.8f, 6.6f, 0, 0, 0.4f, 7.4f, 8.4f, 0, 0, -0.5f, 7.2f, 8.2f, 0, 0, -0.8f,
              5.2f, 6.0f, 0, 0);
          Kit.Ball(Gold, 0, -11.6f, -4.0f - lag * 2.4f, 0.9f);
          break;
        }
      case "bunny":
        {
          Sit();
          Mat w = White, p = C("#FFA9C4");
          Kit.Pipe(p, 0.55f, 0.55f, 0, 0.4f, -7.4f, 0, -0.4f, -4, 0, -0.5f, 0, 0, -0.4f, 4, 0, 0.4f, 7.4f);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            if (i < 0) Kit.Mirror();
            Kit.Move(0, -0.3f, 3.7f);
            Kit.TurnX(-7 + swing * 0.3f * i + 3 * S(t * 2.1f + i));
            Kit.Ball(w, 0, -5.4f, 0, 1.4f, 5.6f, 2.2f);
            Kit.Ball(p, 0.8f, -5.2f, 0, 0.95f, 4.2f, 1.2f);
            Kit.Pop();
          }
          break;
        }
      case "antlers":
        {
          Sit();
          Mat b = C("#9A6233"), d = C("#6E4320");
          Kit.Pipe(d, 0.55f, 0.55f, 0, 0.3f, -5.6f, 0, -0.4f, -3, 0, -0.4f, 3, 0, 0.3f, 5.6f);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            if (i < 0) Kit.Mirror();
            Kit.Move(0, -0.4f, 2.8f);
            Kit.TurnX(6);
            Kit.Pipe(b, 0.95f, 0.55f, 0, 0, 0, 0, -2.6f, 1.6f, 0, -4.8f, 4.0f, 0, -8.0f, 5.0f);
            Kit.join = true;
            Kit.Pipe(b, 0.75f, 0.5f, 0, -2.6f, 1.6f, 0.6f, -5.0f, 0.9f, 0.6f, -6.8f, 0.6f);
            Kit.Pipe(b, 0.7f, 0.45f, 0, -4.8f, 4.0f, 0.4f, -5.4f, 6.4f, 0.4f, -7.0f, 7.6f);
            Kit.join = false;
            Kit.Pop();
          }
          Kit.Ball(C("#E5484D", 2), 0, -1.4f, 0, 1.1f);
          break;
        }
      case "pirate":
        {
          Sit();
          Mat k = Black, g = Gold;
          for (int d = -1; d < 2; d += 2) {
            int dd = d;
            Kit.Cloth(k, 26, 6, delegate(float u, float v) {
              float z = (u - 0.5f) * 2, top = 1.4f + (dd > 0 ? 6.4f : 5.8f) * (float)Math.Pow(Math.Max(0, 1 - z * z),
                  0.75);
              return new V3(dd * (4.9f * (1 - 0.7f * z * z) - v * 1.8f), 0.7f - v * top - 1.8f * z * z, z * 10.2f);
            });
          }
          Kit.Ball(k, 0, -2.6f, 0, 4.2f, 3.4f, 7.0f);
          for (int d = -1; d < 2; d += 2) {
            float[] q = new float[15 * 3];
            for (int i = 0; i < 15; i++) {
              float z = (i / 14f - 0.5f) * 2, top = 1.4f +
                  (d > 0 ? 6.4f : 5.8f) * (float)Math.Pow(Math.Max(0, 1 - z * z), 0.75);
              q[3 * i] = d * (4.9f * (1 - 0.7f * z * z) - 1.8f);
              q[3 * i + 1] = 0.7f - top - 1.8f * z * z;
              q[3 * i + 2] = z * 10.2f;
            }
            Kit.Pipe(g, 0.45f, 0.45f, q);
          }
          Kit.Decal(".www./wwwww/wkwkw/wwwww/.w.w.", 5.3f, -3.2f, 0);
          break;
        }
      case "viking":
        {
          Sit();
          Mat m = Iron, g = C("#D29A2C", 1), w = C("#F3E6C8");
          Loft(m, 2.2f, null, 0.2f, 5.6f, 7.0f, 0, 0, -3.4f, 5.0f, 6.2f, 0, 0, -6.0f, 2.8f, 3.6f, 0, 0, -6.6f, 0.3f,
              0.3f, 0, 0);
          Loft(g, 2.2f, null, 0.7f, 5.4f, 6.8f, 0, 0, 0.5f, 6.0f, 7.4f, 0, 0, -1.3f, 5.9f, 7.3f, 0, 0, -1.5f, 5.2f,
              6.6f, 0, 0);
          Kit.Cloth(g, 2, 14, delegate(float u, float v) {
            float a = (v - 0.5f) * 2.9f;
            return new V3(5.7f * S(a), 0.1f - 7.0f * Co(a), (u - 0.5f) * 1.8f);
          });
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            if (i < 0) Kit.Mirror();
            Kit.Pipe(w, 1.8f, 0.5f, 0, -2.2f, 6.2f, 0, -2.6f, 8.8f, 0, -4.4f, 10.4f, 0, -7.4f, 10.8f);
            Kit.Pop();
          }
          break;
        }
      case "grad":
        {
          Sit();
          Mat k = Black, y = C("#FFD25A");
          Loft(k, 2.4f, null, 0.3f, 4.8f, 5.6f, 0, 0, -2.6f, 4.6f, 5.4f, 0, 0);
          Kit.Push();
          Kit.Move(0, -3.2f, 0);
          Kit.TurnY(45);
          Kit.Box(k, -6.6f, -0.6f, -6.6f, 6.6f, 0.4f, 6.6f);
          Kit.Pop();
          Kit.Ball(y, 0, -4.0f, 0, 0.8f);
          Kit.Line(y, 0, -4.0f, 0, 1.0f, -3.9f, 8.0f, 1, 4);
          Tail(y, 1.0f, -3.8f, 8.4f, 3.6f, 0.45f, 0.45f, null, 0);
          {
            float a = swing * 0.0174533f;
            Kit.Ball(y, 1.0f - S(a) * 1.4f, 0.4f, 8.4f - S(a) * 3.4f, 0.8f, 1.3f, 0.8f);
          }
          break;
        }
      case "straw":
        {
          Sit();
          Mat s0 = Straw, r = C("#E5484D");
          Loft(null, 2.4f, delegate(float a, float q, float f) {
            return q > 0.62f ? s0 : Fr(a * 20) < 0.3f ? Mat.Dim(s0) : s0;
          }, 0.6f, 6.2f, 9.0f, 0, 0, -0.4f, 6.2f, 9.0f, 0, 0, -0.6f, 4.6f, 6.4f, 0, 0);
          Loft(null, 2.4f, delegate(float a, float q, float f) { return q < 0.17f ? r : s0; }, -0.4f, 4.6f, 6.0f, 0,
              0, -4.4f, 4.5f, 5.9f, 0, 0, -4.8f, 4.0f, 5.2f, 0, 0, -4.9f, 0.1f, 0.1f, 0, 0);
          break;
        }
      case "propeller":
        {
          Sit();
          string[] cs = { "#E5484D", "#FFD25A", "#4C8DFF", "#3DBA70" };
          Kit.Ball(null, 0, 0.2f, 0, 5.4f, 5.8f, 6.2f, delegate(float a, float b, float c) {
            return b > 0 ? null : C(cs[(int)(Fr((float)Math.Atan2(c, a) / TAU + 1) * 8) % 4]);
          });
          Loft(C("#2A5BC4"), 2, null, 0.5f, 5.4f, 6.2f, 0, 0, 0.5f, 8.8f, 4.2f, 1.6f, 0, -0.3f, 8.6f, 4.0f, 1.6f, 0,
              -0.5f, 5.2f, 5.6f, 0, 0);
          Kit.Tube(Steel, 0, -5.2f, 0, 0, -7.2f, 0, 0.5f, 0.5f);
          Kit.Push();
          Kit.Move(0, -7.4f, 0);
          Kit.TurnY(t * 420 + swing * 6);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            if (i < 0) Kit.TurnY(180);
            Kit.TurnX(24);
            Kit.Ball(C("#E5484D"), 3.2f, 0, 0, 3.0f, 0.4f, 1.1f);
            Kit.Pop();
          }
          Kit.Ball(Gold, 0, 0, 0, 0.9f);
          Kit.Pop();
          break;
        }
      case "detective":
        {
          Sit();
          Mat a = C("#A47B4E"), b = C("#7C5733");
          Pat tw = delegate(float r, float q, float f) { return ((int)(r * 14) + (int)(q * 4)) % 2 == 0 ? a : b; };
          Loft(null, 2.2f, tw, 0.2f, 5.6f, 7.4f, 0, 0, -3.0f, 5.3f, 6.8f, 0, 0, -5.4f, 3.4f, 4.4f, 0, 0, -6.2f, 0.3f,
              0.4f, 0, 0);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            if (i < 0) Kit.TurnY(180);
            Kit.Cloth(a, 14, 4, delegate(float u, float v) {
              float g = (u - 0.5f) * 2.6f;
              return new V3(4.6f * Co(g) + 4.4f * v * Co(g), 0.0f + v * 1.5f, 6.8f * S(g) * (1 + 0.06f * v));
            });
            Kit.join = true;
            float[] rim = new float[27];
            for (int j = 0; j < 9; j++) {
              float g = (j / 8f - 0.5f) * 2.6f;
              rim[3 * j] = 9.0f * Co(g);
              rim[3 * j + 1] = 1.5f;
              rim[3 * j + 2] = 7.2f * S(g);
            }
            Kit.Pipe(a, 0.5f, 0.5f, rim);
            Kit.join = false;
            Kit.Pop();
          }
          Kit.Ball(b, 0, -6.4f, 0, 1.0f, 0.8f, 2.6f);
          break;
        }
      case "beret":
        {
          Sit();
          Mat n = Navy;
          Loft(n, 2, null, 0.3f, 5.0f, 6.0f, 0, 0, -1.2f, 5.4f, 6.6f, 0, 0);
          Kit.Push();
          Kit.Move(0, -2.4f, -1.6f);
          Kit.TurnX(9);
          Kit.Ball(n, 0, 0, 0, 6.6f, 2.5f, 8.2f);
          Kit.Tube(n, 0, -2.0f, 0, 0.2f, -3.9f, -0.5f, 0.5f, 0.4f);
          Kit.Pop();
          break;
        }
      case "bandana":
        {
          Mat r = C("#E5484D"), w = Mat.Glow("#FFFFFF");
          Pat dots = delegate(float a, float q, float f) {
            return Math.Abs(Fr(a / 4.5f) - 0.5f) < 0.12f && q > 0.3f && q < 0.62f ? w : r;
          };
          Belt(dots, W, D, 3.4f, 0.5f, 2.6f, 0.9f, 0.4f, 0.9f, -0.6f, 0.4f);
          Kit.Box(r, -D - 0.3f, -1.1f, -W - 0.3f, D + 0.3f, -0.4f, W + 0.3f);
          Kit.Ball(r, -D - 1.0f, 2.0f, 0, 1.2f, 1.3f, 1.4f);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            Kit.Move(-D - 1.0f, 2.4f, i * 0.6f);
            Kit.TurnX(i * -24 + swing * 0.6f);
            Kit.TurnZ(18 + Math.Abs(lee) * 1.6f + 4 * S(t * 5 + i));
            Kit.Plate(r, -0.5f, 0.5f, -0.7f, 0, 0.7f, 0, 1.3f, 4.6f, 0.1f, 3.9f, -1.2f, 4.8f);
            Kit.Pop();
          }
          break;
        }
      case "halo":
        {
          Kit.Nod(16);
          Kit.Move(0, -4.6f + 0.6f * S(t * 2.2f), 0);
          Kit.TurnY(-home.StepOf(15));
          Ring(Mat.Glow("#FFD65A"), 5.2f, 5.2f, 0.8f, 0, 24);
          break;
        }
      case "sprout":
        {
          Sit();
          Mat g = C("#4CC26E"), d = C("#2F8F4E");
          float w = 5 * S(t * 1.9f) + swing * 0.5f;
          Kit.TurnX(w);
          Kit.Pipe(d, 0.8f, 0.7f, 0, 0.6f, 0, 0.2f, -2.4f, 0.2f, 0, -4.4f, 0);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            if (i < 0) Kit.Mirror();
            Kit.Move(0, -4.2f, 0);
            Kit.TurnX(24 + w * 0.6f * i);
            Kit.Ball(g, 0, -0.2f, 3.3f, 1.9f, 1.15f, 3.3f);
            Kit.Line(d, 0.3f, -0.1f, 1.4f, 0.3f, -0.1f, 5.2f, 1, 3, 2.2f);
            Kit.Pop();
          }
          break;
        }
      case "leafhat":
        {
          Sit();
          Mat o = C("#F2772B"), d = C("#A8400E");
          Kit.Move(-1.0f, -0.6f, 0);
          Kit.TurnZ(-42 + swing * 0.2f);
          Kit.Move(0, 0, 0);
          float[] lf = { 0, 6.8f, 1.5f, 4.4f, 3.8f, 5.0f, 3.0f, 2.8f, 6.8f, 1.4f, 4.4f, -0.6f, 5.4f, -3.0f, 2.4f,
              -2.4f, 0, -3.6f, -2.4f, -2.4f, -5.4f, -3.0f, -4.4f, -0.6f, -6.8f, 1.4f, -3.0f, 2.8f, -3.8f, 5.0f,
              -1.5f, 4.4f };
          float[] q = new float[lf.Length];
          for (int i = 0; i < lf.Length; i += 2) {
            q[i] = lf[i];
            q[i + 1] = -lf[i + 1] * 1.05f;
          }
          Kit.Push();
          Kit.TurnY(90);
          Kit.Plate(o, -0.5f, 0.5f, q);
          Kit.Pop();
          Kit.Line(d, 0.6f, 3.0f, 0, 0.6f, -5.6f, 0, 1, 3, 0.6f);
          for (int i = -1; i < 2; i += 2) {
            Kit.Line(d, 0.6f, 0, 0, 0.6f, -1.6f, i * 4.6f, 1, 3, 0.6f);
            Kit.Line(d, 0.6f, -2.4f, 0, 0.6f, -4.6f, i * 2.4f, 1, 3, 0.6f);
          }
          break;
        }
      case "snowcap":
        {
          Mat w = White;
          Loft(w, 5, null, 1.2f, D + 0.5f, W + 0.5f, 0, 0, 0.2f, D + 0.9f, W + 0.9f, 0, 0, -1.6f, D + 0.4f, W + 0.4f,
              0, 0, -3.4f, D - 1.4f, W - 2.4f, 0, 0, -4.3f, 0.4f, 1.0f, 0, 0);
          for (int i = 0; i < 9; i++) {
            float a = i * TAU / 9, c = Co(a), z = S(a), q =
                1 / (float)Math.Max(Math.Abs(c) / (D + 0.5f), Math.Abs(z) / (W + 0.5f)), len = i == 0 ? 1.7f
                : c > 0.7f ? 0.7f : 0.9f + 1.5f * Math.Abs(S(i * 2.3f));
            Kit.join = true;
            Kit.Ball(w, q * c, 1.2f + len * 0.5f, q * z, 0.9f, len, 1.2f);
          }
          Kit.join = false;
          break;
        }
      case "cone":
        {
          Sit();
          Mat o = C("#FF6A2B"), w = White;
          Kit.Box(C("#E0531A"), -5.4f, -0.8f, -5.4f, 5.4f, 0.2f, 5.4f);
          Kit.Lathe(null, new float[] { -0.8f, 4.2f, -10.6f, 1.0f }, delegate(float a, float hh, float f) {
            return hh < -2.8f && hh > -5.0f || hh < -6.6f && hh > -8.2f ? w : o;
          });
          break;
        }
      case "lampshade":
        {
          Sit();
          Mat b = C("#F0D9A8"), d = C("#C99B52"), y = Mat.Glow("#FFF1C0");
          Kit.Lathe(null, new float[] { 0.4f, 7.6f, -7.4f, 4.2f }, delegate(float a, float hh, float f) {
            return Math.Abs(Fr(a * 16) - 0.5f) + Math.Abs(Fr(hh * 0.42f) - 0.5f) < 0.2f ? y : b;
          }, true, 32, true);
          Ring(d, 7.6f, 0.5f, 0.2f, 26);
          Ring(d, 4.2f, 0.5f, -7.4f, 20);
          Kit.Line(d, 0, -7.4f, -4, 0, -7.4f, 4, 1, 3);
          Kit.Ball(Gold, 0, -8.2f, 0, 0.8f);
          break;
        }
      case "bucket":
        {
          Sit();
          Mat m = Iron, d = Mat.Dim(m);
          Loft(null, 2, delegate(float a, float q, float f) { return q > 0.42f && q < 0.55f ? d : m; }, 0.3f, 4.8f,
              6.8f, 0, 0, -3.6f, 4.5f, 6.0f, 0, 0, -7.4f, 4.0f, 5.0f, 0, 0, -7.5f, 0.1f, 0.1f, 0, 0);
          Loft(m, 2, null, 0.7f, 4.6f, 6.8f, 0, 0, 0.6f, 5.0f, 7.5f, 0, 0, -0.5f, 5.0f, 7.5f, 0, 0, -0.7f, 4.6f,
              6.6f, 0, 0);
          break;
        }
      // a wrestler: his hair tied up into a leaf, and when he has it on also the thick belt around his middle, with its strings
      case "sumo":
        {
          Mat k = Black, tie = C("#F4F1FF");
          Kit.Push();
          Sit();
          Loft(k, 2.8f, null, 0.9f, D - 0.1f, W - 0.9f, 0, 0, -0.4f, D - 0.6f, W - 1.7f, 0, 0, -1.3f, D - 2.2f,
              W - 4.6f, 0, 0, -1.7f, 0.1f, 0.1f, 0, 0);
          Kit.Push();
          Kit.Move(-0.2f, -1.2f, 0);
          Kit.Lathe(k, new float[] { 0.4f, 2.3f, -0.4f, 1.8f });
          Kit.Lathe(tie, new float[] { -0.2f, 1.75f, -0.7f, 2.0f, -1.5f, 2.0f, -1.9f, 1.75f });
          Kit.Pop();
          Kit.Ball(k, 0.9f, -4.7f, 0, 2.9f, 2.0f, 4.1f);
          Kit.Pop();
          if (!worn) break;
          bool one = home != null && home.id == 1;
          Mat m = one ? C("#3450C8") : C("#B3304A"), d = Mat.Dim(m), str = one ? C("#FFC93A") : C("#F4F1FF");
          float hip = 9 / Buddy.GU * sY;
          Belt(delegate(float u, float v, float f) { return v > 0.42f && v < 0.58f ? d : m; }, W, D, hip - 4.6f,
              0.2f, hip - 4.3f, 1.0f, hip - 0.9f, 1.0f, hip - 0.5f, 0.2f);
          Kit.Box(m, D + 0.2f, hip - 5.0f, -1.9f, D + 1.8f, hip + 1.4f, 1.9f);
          Kit.Box(m, -D - 2.4f, hip - 5.8f, -2.6f, -D - 0.2f, hip - 0.4f, 2.6f);
          for (int i = -2; i < 3; i++) {
            if (i == 0) continue;
            float z = i * 1.9f + Math.Sign(i) * 1.0f, sw = S(swing * 0.0174533f) * 2.2f;
            Kit.Tube(str, D + 1.3f, hip - 0.8f, z, D + 1.4f - sw, hip + 2.2f, z, 0.5f, 0.45f, null, 8);
          }
          break;
        }
      case "pot":
        {
          Sit();
          Mat m = Iron, k = Black;
          Loft(m, 2, null, 0.3f, 4.8f, 6.6f, 0, 0, -4.6f, 4.7f, 6.4f, 0, 0, -5.8f, 3.8f, 5.0f, 0, 0, -5.9f, 0.1f,
              0.1f, 0, 0);
          Loft(m, 2, null, 0.7f, 4.6f, 6.6f, 0, 0, 0.6f, 5.0f, 7.2f, 0, 0, -0.4f, 5.0f, 7.2f, 0, 0, -0.6f, 4.6f,
              6.4f, 0, 0);
          for (int i = -1; i < 2; i += 2)
            Kit.Pipe(k, 0.75f, 0.75f, -1.8f, -2.4f, i * 6.2f, -1.6f, -2.4f, i * 8.8f, 1.6f, -2.4f, i * 8.8f, 1.8f,
                -2.4f, i * 6.2f);
          break;
        }
      case "nest":
        {
          Sit();
          Mat a = C("#9A6B3A"), b = C("#6E4822"), c0 = C("#C79A5E");
          Loft(null, 2, delegate(float r, float q, float f) {
            float v = Fr(r * 9 + q * 2.6f);
            return v < 0.3f ? b : v < 0.55f ? c0 : a;
          }, 0.4f, 4.6f, 6.0f, 0, 0, -0.6f, 5.8f, 7.8f, 0, 0, -2.4f, 6.2f, 8.2f, 0, 0, -3.2f, 5.2f, 7.0f, 0, 0,
              -1.8f, 4.0f, 5.4f, 0, 0);
          for (int i = -1; i < 2; i++)
            Kit.Ball(C("#8FD6F0"), i == 0 ? 1.4f : -0.6f, -3.6f, i * 3.0f, 1.6f, 2.0f, 1.6f);
          for (int i = 0; i < 4; i++) {
            float r = i * 1.6f + 0.6f;
            Kit.Line(b, 5.8f * Co(r), -2.0f, 7.8f * S(r), 6.8f * Co(r + 0.35f), -3.4f - i % 2, 9.0f * S(r + 0.35f),
                1, 3);
          }
          break;
        }
      case "sunhat":
        {
          Sit();
          Mat s0 = Straw, p = C("#FF7FA8");
          Pat wv = delegate(float a, float q, float f) { return Fr(q * 3.5f) < 0.3f ? Mat.Dim(s0) : s0; };
          Loft(null, 2.2f, wv, 1.4f, 8.8f, 11.8f, 0, 0, 0.2f, 8.0f, 10.6f, 0, 0, -0.6f, 5.0f, 6.6f, 0, 0);
          Loft(null, 2, delegate(float a, float q, float f) { return q < 0.2f ? p : s0; }, -0.2f, 5.2f, 6.8f, 0, 0,
              -3.2f, 4.7f, 6.2f, 0, 0, -5.4f, 3.0f, 4.0f, 0, 0, -6.1f, 0.3f, 0.3f, 0, 0);
          Kit.Push();
          Kit.Move(4.6f, -1.8f, 3.6f);
          for (int i = 0; i < 5; i++) {
            float a = i * TAU / 5;
            Kit.Ball(White, 0.4f, 1.4f * S(a), 1.4f * Co(a), 0.6f, 1.05f, 1.05f);
          }
          Kit.Ball(C("#FFB52E"), 0.9f, 0, 0, 0.9f);
          Kit.Pop();
          break;
        }
      case "goggles":
        {
          Mat k = Mat.Steps("#4A2F1A", "#50331D", "#56371F", "#5A3B22", "#624126", "#6E4C30", 0), b = Gold, gl =
              Mat.Steps("#1E5E86", "#2C7FAE", "#4FA8D4", "#7CCBEF", "#B4E6FF", "#FFFFFF", 2);
          Kit.Move(0, -0.8f, 0);
          Belt(delegate(float a, float q, float f) { return k; }, W, D, 3.0f, 0.7f, 1.0f, 0.7f);
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            Kit.Move(D + 0.4f, 1.4f, i * 3.5f);
            Kit.TurnZ(90);
            Kit.Lathe(b, new float[] { 0, 3.0f, -1.7f, 2.9f });
            Kit.Lathe(gl, new float[] { -1.5f, 2.1f, -1.9f, 2.0f });
            Kit.Pop();
            Kit.Dot(Mat.Glow("#FFFFFF"), D + 2.6f, 0.6f, i * 3.5f + 0.8f, 1, 1, 3, 1.2f);
          }
          Kit.Tube(b, D + 1.0f, 1.4f, -1, D + 1.0f, 1.4f, 1, 0.6f, 0.6f);
          break;
        }
      case "leprechaun":
        {
          Sit();
          Mat g = C("#2FA35E"), k = Black;
          Kit.Lathe(g, new float[] { 0.2f, 7.2f, -0.6f, 7.4f, -0.9f, 6.6f });
          Kit.Lathe(g, new float[] { -0.8f, 4.9f, -7.6f, 4.4f }, delegate(float a, float hh, float f) {
            return hh > -3.0f && hh < -0.8f ? k : g;
          });
          Kit.Box(Gold, 4.5f, -3.2f, -1.4f, 5.4f, -0.7f, 1.4f);
          Kit.Box(k, 5.0f, -2.4f, -0.5f, 5.6f, -1.5f, 0.5f);
          for (int i = 0; i < 3; i++)
            Kit.Ball(C("#66D08C"), 1.0f, -8.0f + S(i * 2.1f) * 0.9f, 3.6f + Co(i * 2.1f) * 0.9f, 0.6f, 0.85f, 0.85f);
          break;
        }
      case "turkey":
        {
          Sit();
          Mat b = C("#8A5230"), d = C("#5E3318");
          string[] cs = { "#E5484D", "#F2842B", "#FFD25A", "#F2842B", "#E5484D", "#FFD25A", "#F2842B" };
          for (int i = 0; i < 7; i++) {
            float a = (i - 3) * 0.42f;
            Kit.Push();
            Kit.Move(-2.4f, -1.6f, 0);
            Kit.TurnZ(-12);
            Kit.TurnX(a * 57.3f);
            Kit.Ball(C(cs[i]), 0, -5.2f, 0, 0.7f, 3.4f, 1.35f);
            Kit.Ball(d, 0.1f, -4.4f, 0, 0.8f, 2.4f, 0.55f);
            Kit.Pop();
          }
          Kit.Ball(b, 0, -2.4f, 0, 3.8f, 2.9f, 3.3f);
          for (int i = -1; i < 2; i += 2) Kit.Ball(d, -0.3f, -2.4f, i * 3.0f, 2.4f, 1.7f, 0.8f);
          Kit.Pipe(b, 1.3f, 1.0f, 2.8f, -3.4f, 0, 4.0f, -5.4f, 0, 4.2f, -6.8f, 0);
          Kit.Ball(b, 4.4f, -7.4f, 0, 1.4f);
          Kit.Tube(C("#FFD25A"), 5.4f, -7.2f, 0, 6.8f, -6.7f, 0, 0.7f, 0.2f);
          Kit.Ball(C("#E5484D"), 5.4f, -5.6f, 0, 0.6f, 1.2f, 0.6f);
          for (int i = -1; i < 2; i += 2) Kit.Dot(Mat.Glow("#1B1B22"), 5.0f, -7.8f, i * 1.1f, 1, 1, 3, 1);
          break;
        }
      case "star3d":
        {
          Sit();
          Mat y = Gold;
          Kit.Pipe(Black, 0.7f, 0.7f, 0, 0.6f, -7.6f, 0, -0.4f, -4.0f, 0, -0.5f, 0, 0, -0.4f, 4.0f, 0, 0.6f, 7.6f);
          for (int i = -1; i < 2; i++) {
            float a = 7 * S(t * 4 + i * 1.7f) + swing * 0.8f, up = i == 0 ? 6.4f : 4.4f;
            Kit.Push();
            Kit.Move(0, -0.6f, i * 5.0f);
            Kit.TurnX(i * -8 + a);
            Kit.Line(Iron, 0, 0, 0, 0, -up + 2, 0, 1, 3);
            Kit.Move(0, -up - 0.6f, 0);
            Kit.TurnY(90);
            float[] st = new float[20];
            for (int j = 0; j < 10; j++) {
              float r = j % 2 == 0 ? 3.4f : 1.65f, g = j * TAU / 10 - TAU / 4;
              st[2 * j] = r * Co(g);
              st[2 * j + 1] = r * S(g);
            }
            Kit.Plate(y, -0.8f, 0.8f, st);
            Kit.Pop();
          }
          break;
        }
      case "birthday":
        {
          Sit();
          Mat p = C("#FF9EBB"), c0 = C("#FFF4D6"), b = C("#C98A4E");
          Kit.Lathe(null, new float[] { 0.2f, 5.4f, -4.6f, 5.4f }, delegate(float a, float hh, float f) {
            if (f != 0) return p;
            float drip = -3.0f + 1.1f * S(a * TAU * 7);
            return hh < drip ? p : hh > -1.5f && hh < -0.9f ? c0 : b;
          });
          for (int i = 0; i < 7; i++) {
            float a = i * TAU / 7;
            Kit.Ball(i % 2 == 0 ? White : C("#E5484D", 1), 4.2f * Co(a), -5.0f, 4.2f * S(a), 0.9f);
          }
          for (int i = 0; i < 3; i++) {
            float z = (i - 1) * 2.4f, x = i == 1 ? 1.2f : -0.8f;
            {
              Mat ca = C(i == 1 ? "#8CE0FF" : "#C77DFF"), cw = White;
              Kit.Push();
              Kit.Move(x, -4.6f, z);
              Kit.Lathe(null, new float[] { 0, 0.62f, -2.9f, 0.62f }, delegate(float a, float hh, float f) {
                return Fr(a + hh * 0.7f) < 0.5f ? ca : cw;
              }, true, 10);
              Kit.Pop();
            }
            float fl = 0.35f * S(t * 13 + i * 2);
            Kit.Ball(Mat.Glow("#F2842B"), x, -8.6f, z + fl * 0.4f, 0.75f, 1.35f, 0.75f);
            Kit.Ball(Mat.Glow("#FFE98A"), x + 0.3f, -8.4f, z + fl * 0.4f, 0.5f, 0.8f, 0.5f);
          }
          break;
        }
      default:
        {
          Sit();
          Mat k = C("#7A5CFF");
          Kit.Lathe(k, new float[] { 0.3f, 5.4f, -5, 5.0f });
          break;
        }
    }
  }
  // a flat bow loop: thickness (x), half height, how far out (z), a few of them
  static void Loft2(Mat m, params float[] r) {
    int n = r.Length / 3;
    Kit.Cloth(m, 16, 9, delegate(float a, float b) {
      float f = b * (n - 1);
      int i = Math.Min(n - 2, (int)f);
      float k = Ez(f - i);
      return new V3(Lp(r[3 * i + 1], r[3 * i + 4], k) * 0.62f * Co(a * TAU),
          Lp(r[3 * i + 2], r[3 * i + 5], k) * S(a * TAU), Lp(r[3 * i], r[3 * i + 3], k));
    });
  }
  static float Ez(float k) { return k < 0 ? 0 : k > 1 ? 1 : k * k * (3 - 2 * k); }
  // ================= on his face, round his middle =================
  // sunglasses: two lenses, a bridge, bars along the sides of his head
  public static void Glasses(float sX, float sY, bool film = false) {
    Mat k = Mat.Steps("#0B0B10", "#111118", "#181820", "#1F1F2A", "#343446", "#6E6E8C", 1), w = Mat.Glow("#FFFFFF"),
        q = Mat.Glow("#4C4C66");
    if (film) k = Mat.Of("#F4F1FF", 0);
    float W = 9.14f * sX, D = 5.22f * sX, y = -9.3f * sY;
    for (int i = -1; i < 2; i += 2) {
      Kit.Push();
      if (i < 0) Kit.Mirror();
      Kit.Box(k, D + 0.2f, y, 0.9f, D + 1.4f, y + 2.6f, 7.1f);
      Kit.join = true;
      Kit.Box(k, D + 0.2f, y + 2.6f, 1.6f, D + 1.4f, y + 3.6f, 6.2f);
      Kit.join = false;
      Kit.Tube(k, D + 0.6f, y + 0.6f, 6.6f, D + 0.6f, y + 0.6f, W + 0.5f, 0.55f, 0.55f, null, 8);
      Kit.Tube(k, D + 0.8f, y + 0.6f, W + 0.4f, -0.8f, y + 0.6f, W + 0.4f, 0.55f, 0.55f, null, 8);
      if (film)
        Kit.Box(Mat.Of(i < 0 ? "#E8404A" : "#35B8E8", 0.35f), D + 1.2f, y + 0.7f, 1.7f, D + 1.75f, y + 2.7f, 6.3f);
      Kit.Pop();
    }
    Kit.Box(k, D + 0.3f, y, -1.2f, D + 1.2f, y + 1.1f, 1.2f);
    for (int i = 0; i < 2; i++) {
      float z = i == 0 ? 5.4f : -2.2f;
      Kit.Dot(w, D + 1.5f, y + 0.8f, z, 1, 1, 3, 0.6f);
      Kit.Dot(q, D + 1.5f, y + 1.8f, z - 1, 1, 1, 3, 0.6f);
    }
  }
  // knitted: a striped band round his middle, a knot in front, two ends that hang and blow
  public static void Scarf(string col, float sX, float sY) {
    Mat a = C(col), b = C("#F4F1FF");
    float W = 9.14f * sX, D = 5.22f * sX, y = -4.7f * sY;
    Belt(delegate(float u, float v, float f) { return Fr(u / 5 + 0.3f) < 0.36f ? b : a; }, W, D, y + 2.7f, 0.4f, y +
        2.2f, 0.9f, y + 0.5f, 0.9f, y, 0.4f);
    float z = W * 0.42f, wind = Math.Min(75, Math.Abs(lee) * 3.2f);
    Kit.Ball(a, D + 1.0f, y + 1.4f, z, 1.1f, 1.7f, 1.6f);
    for (int i = 0; i < 2; i++) {
      Kit.Push();
      Kit.Move(D + 0.9f, y + 2.4f, z + (i == 0 ? 0.7f : -0.9f));
      Kit.TurnX((i == 0 ? -9 : 7) + swing * (0.6f + 0.2f * i) + twist * 0.3f);
      Kit.TurnZ(-wind * 0.12f);
      float len = i == 0 ? 5.6f : 4.4f;
      int seg = i;
      Kit.Cloth(null, 3, 7, delegate(float u, float v) {
        return new V3(0.5f + 0.35f * S(v * 5 - t * 6 + seg) * (wind / 60), v * len, (u - 0.5f) * 2.4f);
      }, delegate(float u, float v, float f) { return v > 0.22f && v < 0.42f || v > 0.66f && v < 0.84f ? b : a; });
      Kit.Pop();
    }
  }

  // ================= under his feet, in his lap =================
  public static void Prop(string p, float sX, float sY, float feet) {
    if (p == "toys") {
      home.K.Box.OnHim(home, sX, sY);
      return;
    }
    switch (p) {
      // stands in front of him, a little to the side so that both his eyes can be seen, the screen looks at him
      case "laptop":
        {
          Mat g = Mat.Steps("#6B7386", "#878FA2", "#A4ACBD", "#C3CAD8", "#E2E6EE", "#FFFFFF", 1), k =
              Mat.Glow("#2A2D3A"), sc = Mat.Glow("#8CE0FF"), o = Mat.Glow("#F0852D"), w = Mat.Glow("#DFF6FF");
          Kit.Move(8.8f, feet, -3.2f);
          Kit.Box(null, 0, -1.3f, -6.2f, 7.8f, 0, 6.2f, delegate(float a, float b, float f) {
            return f == 4 && a > 1.6f && a < 6.6f && Math.Abs(b) < 5
                ? ((int)Math.Floor(a) + (int)Math.Floor(b)) % 2 == 0 ? k : Mat.Dim(g) : g;
          });
          Kit.Move(7.6f, -1.2f, 0);
          Kit.TurnZ(16);
          int l = (int)(t * 5);
          Kit.Box(null, -0.3f, -8.6f, -6.2f, 0.7f, 0, 6.2f, delegate(float a, float b, float f) {
            if (f == 3) {
              if (Math.Abs(a) > 5.4f || b > -0.8f || b < -7.8f) return k;
              int row = (int)Math.Floor(b);
              float wide = 2 + 6 * Fr((row + l) * 0.618f);
              return row % 2 == 0 && a < 4.6f && a > 4.6f - wide ? w : (row + l) % 5 == 0 && a < 3 && a > 1 ? o : sc;
            }
            return g;
          });
          Kit.Decal(".o.o.o./..ooo../ooooooo/..ooo../.o.o.o.", 0.75f, -4.3f, 0);
          break;
        }
      // a skateboard: it points where he rides, however he stands on it
      case "board":
        {
          Mat a = C("#4FB3DC"), b = C("#2C7FAE"), k = Black, wh = C("#FFD25A", 1), st = Iron;
          Kit.Move(0, feet, 0);
          Kit.Facing(flip);
          Kit.Whole();
          Kit.Cloth(k, 30, 3, delegate(float u, float v) {
            float x = (u - 0.5f) * 25, e2 = Math.Max(0, Math.Abs(x) - 8.6f);
            return new V3(x, -e2 * e2 * 0.13f, (v - 0.5f) * 6.4f * (1 - 0.35f * e2 / 4));
          });
          for (int j = 0; j < 2; j++) {
            float[] q = new float[31 * 3];
            for (int i = 0; i <= 30; i++) {
              float x = (i / 30f - 0.5f) * 25, e2 = Math.Max(0, Math.Abs(x) - 8.6f);
              q[3 * i] = x;
              q[3 * i + 1] = 0.7f - e2 * e2 * 0.13f;
              q[3 * i + 2] = j == 0 ? -2.6f : 3.0f;
            }
            Kit.Pipe(j == 0 ? b : a, 0.75f, 0.75f, q);
          }
          for (int i = -1; i < 2; i += 2) {
            Kit.Box(st, i * 6.6f - 1.2f, 1.2f, -2.4f, i * 6.6f + 1.2f, 2.2f, 2.8f);
            for (int j = -1; j < 2; j += 2) {
              Kit.Push();
              Kit.Move(i * 6.6f, 2.6f, j * 2.6f);
              Kit.TurnX(90);
              Kit.Lathe(wh, new float[] { -0.8f, 1.45f, 0.8f, 1.45f }, null, true, 16);
              Kit.Pop();
            }
            float r = home.RollOf(i);
            Kit.Dot(Mat.Glow("#A8741C"), i * 6.6f + 0.8f * Co(r), 2.6f + 0.8f * S(r), 3.4f, 1, 1, 3, 1.4f);
          }
          break;
        }
      // clawd_pet_xmas.cs
      case "xribbon":
        XmasRibbon(sX, sY);
        break;
      // over him while he sleeps, tucked in at the sides
      case "blanket":
        {
          Mat a = C("#4B5BD6"), b = C("#8C98FF"), y = Mat.Glow("#FFE07A");
          float W = 9.14f * sX, D = 5.22f * sX;
          Belt(delegate(float u, float v, float f) {
            if (v > 0.84f) return b;
            float r = Fr(u / 6 + (int)(v * 3.6f) * 0.5f), q = Fr(v * 3.6f);
            return Math.Abs(r - 0.5f) < 0.1f && Math.Abs(q - 0.5f) < 0.17f ? y : a;
          }, W, D, feet, 2.8f, feet * 0.5f, 2.1f, -1.0f, 1.6f, -3.6f, 1.2f, -5.0f, 1.1f, -5.8f, 0.5f);
          break;
        }
      // a backpack with a rolled-up mat on top
      case "pack":
        {
          Mat a = C("#3DBA70"), b = C("#2A8A50"), c0 = C("#E3C48C"), k = C("#7A5230");
          float D = 5.22f * sX, W = 9.14f * sX;
          Loft(a, 4, null, -1.4f, 2.4f, 4.6f, -D - 2.4f, 0, -1.8f, 2.7f, 5.2f, -D - 2.6f, 0, -6.0f, 2.6f, 5.0f,
              -D - 2.6f, 0, -8.6f, 1.7f, 4.0f, -D - 2.0f, 0, -9.2f, 0.4f, 1.4f, -D - 1.8f, 0);
          Kit.Box(b, -D - 6.0f, -4.8f, -3.2f, -D - 4.6f, -1.6f, 3.2f);
          Kit.Dot(Mat.Glow("#F6C445"), -D - 6.0f, -4.2f, 0, 2, 1, 3, 1);
          Kit.Tube(c0, -D - 2.4f, -10.2f, -5, -D - 2.4f, -10.2f, 5, 1.6f, 1.6f);
          for (int i = -1; i < 2; i += 2) {
            float z0 = i * 6.9f - 0.95f, z1 = i * 6.9f + 0.95f, tp = -9 / Buddy.GU * sY;
            Kit.Box(k, D + 0.1f, tp - 0.4f, z0, D + 0.7f, -4.2f, z1);
            Kit.join = true;
            Kit.Box(k, -D - 0.6f, tp - 0.9f, z0, D + 0.7f, tp - 0.1f, z1);
            Kit.join = false;
          }
          break;
        }
      // hangs from his shoulders, flies up behind when he runs
      case "cape":
        {
          Mat a = C("#D2333C"), b = C("#8E1F2A");
          float W = 8.4f * sX, D = 5.22f * sX, fly = Math.Min(1, Math.Abs(lee) / 22f);
          Kit.Cloth(null, 10, 12, delegate(float u, float v) {
            float z = (u - 0.5f) * 2, wv = S(v * 6 - t * (4 + 7 * fly) + z * 1.3f) * v * (0.5f + 1.1f * fly), an =
                0.10f + fly * 1.05f * v;
            return new V3(-D - 0.8f - v * 12.5f * S(an) - wv * 0.6f, -11.0f + v * 12.5f * Co(an) + wv * 0.4f * fly,
                z * W * (1 + 0.16f * v));
          }, delegate(float u, float v, float f) { return f > 0 ? a : b; });
          Kit.Pipe(Gold, 0.55f, 0.55f, -D, -11.2f, -W, D + 0.7f, -10.8f, -W * 0.98f, D + 0.9f, -9.4f, 0, D + 0.7f,
              -10.8f, W * 0.98f, -D, -11.2f, W);
          Kit.Ball(Gold, D + 1.2f, -9.3f, 0, 1.0f);
          break;
        }
      // held across his front
      case "guitar":
        {
          Mat w = C("#C98A4E", 1), d = C("#8A5230"), k = Black, s0 = Mat.Glow("#F4E3C0");
          Kit.Move(5.22f * sX + 1.6f, -2.6f, 0);
          Kit.TurnY(90);
          Kit.TurnZ(-24);
          float[] o = new float[48];
          for (int i = 0; i < 24; i++) {
            float a = i * TAU / 24, r = 3.7f + 0.75f * Co(2 * a) + (Co(a) < 0 ? 0.6f : 0);
            o[2 * i] = r * 1.15f * Co(a) - 1.6f;
            o[2 * i + 1] = r * 0.92f * S(a);
          }
          Kit.Plate(w, -1.1f, 1.1f, o);
          for (int i = -1; i < 2; i += 2) {
            Kit.Dot(k, -0.9f, 0, i * 1.2f, 3, 3, 3, 0.5f);
            Kit.Dot(d, -4.4f, 0, i * 1.2f, 1, 3, 3, 0.5f);
          }
          Kit.Box(d, 2.6f, -0.7f, -0.6f, 11.4f, 0.7f, 0.7f);
          Kit.Line(s0, -4.2f, 0, 1.3f, 11.2f, 0, 1.0f, 1, 3, 1.4f);
          Kit.Box(k, 11.2f, -1.1f, -0.7f, 13.6f, 1.1f, 0.7f);
          break;
        }
      default:
        Prop2(p, feet);
        break;
    }
  }

  // ================= over his head =================
  // small flat pictures of what he finds
  public static bool cards;
  public static void Over(string it) {
    if (it.StartsWith("t:")) {
      Treasure tr = Treasure.Get(it.Substring(2));
      if (tr != null) {
        Kit.Facing(1);
        Kit.Whole();
        Kit.TurnY(-home.Lean3());
        if (cards) {
          Kit.Card(tr.pix, 1.1f, 1.1f);
          return;
        }
        Kit.TurnY(16 * S(t * 1.3f));
        Kit.Nod(10);
        Find(tr.id);
      }
      return;
    }
    switch (it) {
      case "present":
        Present(0, 0, 1.2f);
        break;
      case "bug":
        Kit.Move(0, -0.6f, 0);
        Kit.TurnY(-40);
        Bug(1.25f, true, 0, true);
        break;
      case "snow":
        Kit.Ball(White, 0, -3.6f, 0, 4.0f, 3.8f, 4.0f);
        break;
      case "plank":
        Plank();
        break;
      default:
        Held(it, 1, false);
        break;
    }
  }
  // a wrapped present. shake: leans over; lid: how far the lid is up
  public static void Present(float shake, float lid, float grow) {
    Mat g = C("#3DBA70"), d = C("#2F9A5A"), y = C("#FFD25A");
    Pat rib = delegate(float a, float b, float f) {
      return Math.Abs(a) < 1.05f || f == 4 && Math.Abs(b) < 1.05f ? y : g;
    };
    Kit.Grow(grow);
    Kit.TurnZ(shake);
    Kit.Box(null, -4.4f, -6.2f, -4.4f, 4.4f, 0, 4.4f, rib);
    Kit.Push();
    Kit.Move(0, -lid, 0);
    Kit.TurnZ(-lid * 6);
    Kit.Box(null, -5.0f, -8.4f, -5.0f, 5.0f, -6.2f, 5.0f, delegate(float a, float b, float f) {
      return Math.Abs(a) < 1.05f || f == 4 && Math.Abs(b) < 1.05f ? y : d;
    });
    for (int i = -1; i < 2; i += 2) {
      Kit.Push();
      if (i < 0) Kit.Mirror();
      Kit.Move(0, -8.6f, 0.3f);
      Kit.TurnX(-34);
      Loft2(y, 0, 0.7f, 0.5f, 2.0f, 1.2f, 1.5f, 3.4f, 1.0f, 1.3f, 4.2f, 0.3f, 0.5f);
      Kit.Pop();
    }
    Kit.Ball(y, 0, -9.0f, 0, 1.0f);
    Kit.Pop();
  }
  static void Plank() {
    Mat a = C("#B9803F"), b = C("#7E5226"), n = Mat.Glow("#D7DCE8");
    Kit.Box(null, -11, -2.0f, -2.6f, 11, 0, 2.6f, delegate(float u, float v, float f) {
      if (f == 2 || f == 3) return b;
      if (f < 2) return Math.Abs(v + 1 + 0.3f * S(u * 1.3f)) < 0.35f && Fr(u * 0.21f) < 0.6f ? b : a;
      return Fr(v * 0.4f + 0.15f * S(u)) < 0.22f ? b : a;
    });
    for (int i = -1; i < 2; i += 2) Kit.Dot(n, i * 9.4f, -1.0f, 2.6f, 1, 1, 3, 0.6f);
  }

  // ================= in his paw =================
  // a beetle. grow = its size, run: its legs are moving, open: the wing cases stand open and the wings buzz
  public static void Bug(float grow, bool run) { Bug(grow, run, 0, false); }
  public static void Bug(float grow, bool run, float open) { Bug(grow, run, open, false); }
  // (paw = in his paw: legs of whole pixels that only wriggle) a beetle: shining wing cases with spots, under them
  // the thin wings it flies with, six legs that run, feelers, two big eyes
  public static void Bug(float grow, bool run, float open, bool paw) {
    Mat p = Mat.Steps("#5A2E9E", "#7440C2", "#8E58DE", "#A97BF2", "#C9A9FC", "#F3E8FF", 1), k =
        Mat.Steps("#2A1F52", "#372A6A", "#453680", "#554698", "#6C5CB4", "#9A8CDA", 0), leg = Mat.Glow("#5B4AA2"),
        sp = Mat.Glow("#5A2E9E"), w = Mat.Glow("#FFFFFF"), e2 = Mat.Glow("#1B1B22"), tip = Mat.Glow("#FFD25A"),
        wing = Mat.Glow("#CFE8FF");
    Kit.Grow(grow);
    float st = run ? t * 17 : 0;
    for (int i = -1; i < 2; i += 2)
      for (int j = 0; j < 3; j++) {
        float a = st + j * 2.1f + (i > 0 ? 3.1f : 0), x = (j - 1) * 2.7f - 0.2f, sw = run ? 0.8f * Co(a)
            : 0.4f * (j - 1), up2 = run ? Math.Max(0, S(a)) * 0.9f : 0;
        if (run && !paw) Kit.Line(leg, x, -2.6f, i * 1.6f, x + sw, -up2, i * 2.6f, 1, 3, 0.2f);
        else Kit.Dot(leg, x + sw * 0.6f, -1.1f - up2 * 0.7f, i * 2.3f, 1, 3, 3, 0.2f);
      }
    float px = Kit.K * grow;
    int eye = Math.Max(2, (int)(2.0f * px + 0.5f)), pw = Math.Max(1, (int)(0.8f * px + 0.5f)), ph =
        Math.Max(2, (int)(1.4f * px + 0.5f)), fh = Math.Max(2, (int)(1.5f * px + 0.5f)), dot =
        Math.Max(2, (int)(1.5f * px + 0.5f));
    Kit.Ball(k, 0.1f, -2.9f, 0, 3.7f, 1.0f, 2.3f);
    Kit.Ball(k, 3.7f, -3.5f, 0, 2.2f, 2.0f, 2.2f);
    for (int i = -1; i < 2; i += 2) {
      float an = 0.4f * S(t * 5 + i);
      Kit.Dot(leg, 3.4f, -6.2f, i * 1.0f, 1, fh, 3, 0.6f);
      Kit.Dot(tip, 4.2f, -7.6f + an * 0.4f, i * 1.3f, 1, 1, 4, 0.8f);
      if (Kit.At(4.6f, -3.8f, i * 1.9f).z < Kit.At(3.7f, -3.8f, 0).z) continue;
      Kit.Dot(w, 4.6f, -3.8f, i * 1.9f, eye, eye, 4, 0.8f);
      Kit.Dot(e2, 5.1f, -3.6f, i * 2.1f, pw, ph, 3, 1.4f);
    }
    if (open > 0.05f) {
      Kit.Glass(0.55f);
      for (int i = -1; i < 2; i += 2) {
        Kit.Push();
        if (i < 0) Kit.Mirror();
        Kit.Move(0.4f, -3.9f, 0.5f);
        Kit.TurnX(-20 - 50 * (0.5f + 0.5f * S(t * 90)));
        Kit.Ball(wing, -2.2f, 0, 3.4f, 2.2f, 0.25f, 3.6f);
        Kit.Pop();
      }
      Kit.Glass(0);
    }
    for (int i = -1; i < 2; i += 2) {
      Kit.Push();
      if (i < 0) Kit.Mirror();
      Kit.Move(2.4f, -3.7f, 0.2f);
      Kit.TurnY(open * 38);
      Kit.TurnX(-open * 30);
      Kit.Ball(null, -2.7f, 0.4f, 0.9f, 3.8f, 3.2f, 2.1f, delegate(float a, float b, float c) {
        return b > 0.32f ? null : p;
      });
      Kit.Dot(sp, -1.6f, -0.9f, 2.7f, dot, dot, 3, 0.5f);
      Kit.Dot(sp, -4.2f, -0.5f, 2.7f, dot, dot, 3, 0.5f);
      Kit.Pop();
    }
  }
  // a dart folded from a sheet of writing paper: a long nose, two wings with their outer halves bent up a little, the
  // keel he holds it at. It trembles a little in the air
  public static void Plane(float grow) { Plane(grow, 1); }
  public static void Plane(float grow, float air) {
    Mat w = Mat.Steps("#B9C4DC", "#CBD4E7", "#DDE4F1", "#F1F4FA", "#FFFFFF", "#FFFFFF", 0), o =
        Mat.Steps("#9FADCB", "#B2BED8", "#C5CFE4", "#D7DFEE", "#E6ECF6", "#F4F7FC", 0), d =
        Mat.Steps("#66739A", "#7683A9", "#8794B9", "#98A5C8", "#A9B5D5", "#BAC5E1", 0), fold = Mat.Glow("#8C9AC0");
    Kit.Grow(grow);
    float fl = 0.25f * S(t * 9) * air;
    Kit.Flap(d, 7.8f, 0, 0, -4.6f, 0, 0, -5.0f, 3.0f, 0, -1.8f, 2.6f, 0);
    for (int lay = air == 0 ? 1 : 0; lay >= 0; lay--)
      for (int i = -1; i < 2; i += 2) {
        float th = 0.45f * lay;
        Kit.Flap(w, 7.8f, th, 0, -4.6f, th, 0, -5.0f, th - 0.3f - fl * 0.5f, i * 3.0f);
        Kit.join = true;
        Kit.Flap(o, 7.8f, th, 0, -5.0f, th - 0.3f - fl * 0.5f, i * 3.0f, -5.4f, th - 1.0f - fl, i * 6.4f);
        Kit.join = false;
      }
    if (air > 0) Kit.Line(fold, 6.4f, 0, 0, -4.8f, 0, 0, 1, 3, 0.9f);
  }

  // 0,0,0 = the paw; x = forward, y = down, z = away from his middle
  public static void Held(string it, float amt, bool front) {
    if (it.StartsWith("t:")) {
      Treasure tr = Treasure.Get(it.Substring(2));
      if (tr != null) {
        Kit.Move(0.6f, 1.2f, 0.4f);
        Kit.Facing(1);
        Kit.Whole();
        Kit.TurnY(-home.Lean3());
        Kit.Nod(8);
        Find(tr.id);
      }
      return;
    }
    switch (it) {
      case "umbrella":
        {
          bool blue = home != null && home.who == 2;
          Mat r = C(blue ? "#3E8EDE" : "#E5484D"), c = C(blue ? "#F4F1FF" : "#FFF1D6"), k = C("#5A3B22"), st = Iron;
          float o = Ez(amt), R = Lp(1.7f, 11.6f, o), top = -18.4f, H = Lp(12.5f, 6.4f, o);
          Kit.TurnZ(-lee * 0.4f);
          Kit.TurnX(swing * 0.12f);
          Kit.TurnY(-home.StepOf(6));
          Kit.Line(st, 0, 1.0f, 0, 0, top - 1.6f, 0, 1, 4);
          Kit.Pipe(k, 0.75f, 0.75f, 0, -0.4f, 0, 0, 2.8f, 0, -0.5f, 4.0f, 0, -1.7f, 4.2f, 0, -2.6f, 3.2f, 0);
          Kit.Ball(Gold, 0, top - 1.2f, 0, 0.75f);
          Kit.Cloth(null, 40, 9, delegate(float u, float v) {
            float a = u * TAU, rib = Math.Abs(S(a * 4)), rr =
                R * (o > 0.5f ? S(v * 1.5f) : v) * (1 - 0.05f * rib * v), yy = top +
                H * (o > 0.5f ? 1 - Co(v * 1.5f) : v) - (v > 0.6f ? (v - 0.6f) * 3.2f * rib * o : 0);
            return new V3(rr * Co(a), yy, rr * S(a));
          }, delegate(float u, float v, float f) {
            bool red = (int)(u * 8) % 2 == 0;
            return f > 0 ? red ? Mat.Dim(Mat.Dim(r)) : Mat.Dim(Mat.Dim(c)) : red ? r : c;
          });
          break;
        }
      // a mug of cocoa
      case "cup":
        {
          Mat w = White, h2 = Mat.Glow("#6B3F22"), m = Mat.Glow("#FFF4E4");
          Kit.Move(0.4f, 1.6f, -0.9f * Ez(tip));
          Kit.TurnZ(-62 * Ez(tip));
          Kit.Lathe(w, new float[] { 0, 2.3f, -0.4f, 2.7f, -5.0f, 2.8f }, null, true, 22, true);
          Kit.Lathe(h2, new float[] { -4.2f, 2.5f, -4.3f, 2.4f });
          Kit.Ball(m, 0.7f, -4.6f, 0.6f, 0.9f, 0.6f, 0.9f);
          Kit.Ball(m, -0.8f, -4.6f, -0.6f, 0.8f, 0.6f, 0.8f);
          Ring(w, 2.75f, 0.35f, -5.0f, 18);
          Kit.Pipe(w, 0.55f, 0.55f, 0, -4.0f, 2.6f, 0, -4.2f, 4.1f, 0, -2.6f, 4.8f, 0, -1.2f, 4.0f, 0, -1.2f, 2.5f);
          Kit.Decal("r.r/rrr/.r.", 2.9f, -2.5f, 0);
          if (tip < 0.4f)
            for (int i = 0; i < 2; i++) {
              float q = Fr(t * 0.55f + i * 0.5f);
              V3 a = Kit.At(0.4f - i, -5.8f - q * 6, 0.6f - i * 1.4f);
              int x = (int)Math.Floor(a.x + 1.2f * S(t * 2.6f + i * 2 + q * 3));
              Kit.Film(x, (int)Math.Floor(a.y), 40, 0xFFFFFF, 0.62f * (1 - q));
              Kit.Film(x, (int)Math.Floor(a.y) + 1, 40, 0xFFFFFF, 0.45f * (1 - q));
            }
          break;
        }
      // gets smaller bite by bite
      case "cookie":
        {
          Mat b = C("#C98A4E"), d = Mat.Glow("#5A3218");
          int bites = amt <= 0 ? 0 : (int)Math.Round((1 - amt) * 5.4f);
          float[] ba = { 3.7f, 4.6f, 2.8f, 5.4f, 1.9f };
          float[] o = new float[72];
          bites = Math.Min(5, bites);
          Kit.Move(0.6f, -1.6f, 0);
          Kit.TurnY(68);
          for (int i = 0; i < 36; i++) {
            float a = i * TAU / 36, r = 4.0f;
            for (int j = 0; j < bites; j++) {
              float cx = 3.7f * Co(ba[j]), cy = 3.7f * S(ba[j]), pr = Co(a) * cx + S(a) * cy, q =
                  2.3f * 2.3f - (cx * cx + cy * cy - pr * pr);
              if (q > 0 && pr > 0) r = Math.Min(r, Math.Max(0.3f, pr - (float)Math.Sqrt(q)));
            }
            o[2 * i] = r * Co(a);
            o[2 * i + 1] = r * S(a);
          }
          Kit.Plate(b, -0.8f, 0.8f, o);
          float[] cq = { -1.8f, -1.6f, 1.4f, -2.0f, 0.2f, 0.4f, -2.2f, 1.2f, 1.8f, 1.4f, -0.4f, 2.4f };
          for (int i = 0; i < 6; i++) {
            float x = cq[2 * i], y = cq[2 * i + 1];
            bool gone = false;
            for (int j = 0; j < bites; j++) {
              float dx = x - 3.7f * Co(ba[j]), dy = y - 3.7f * S(ba[j]);
              if (dx * dx + dy * dy < 7.3f) gone = true;
            }
            if (!gone) {
              Kit.Dot(d, x, y, 0.8f, 1, 1, 3, 0.7f);
              Kit.Dot(d, x, y, -0.8f, 1, 1, 3, 0.7f);
            }
          }
          break;
        }
      // he reads it: we see the cover and the edges of the pages
      case "book":
        {
          Mat r = C("#C8323C"), pg = White, y = Mat.Glow("#FFD25A");
          float o = Ez(Math.Max(0, Math.Min(1, (amt - 0.02f) * 1.25f)));
          Kit.Move(1.2f, 1.4f, 0);
          Kit.TurnZ(16 * o);
          Kit.Move(0, 0, -2.8f * (1 - o));
          for (int i = 0; i < 2; i++) {
            Kit.Push();
            if (i == 1) {
              Kit.Mirror();
              Kit.TurnY(-(170 * (1 - o)) + 12 * o);
            } else Kit.TurnY(12 * o);
            Kit.Box(r, 0, -7.6f, 0, 0.8f, 0, 5.7f);
            Kit.Box(pg, i == 1 && o < 0.6f ? -0.2f : -1.0f, -7.2f, 0.1f, 0, -0.4f, 5.3f);
            if (i == 0) {
              Kit.Box(y, 0.8f, -6.4f, 1.4f, 0.95f, -5.6f, 4.5f);
              Kit.Box(y, 0.8f, -3.2f, 2.2f, 0.95f, -1.6f, 3.8f);
            }
            Kit.Pop();
          }
          break;
        }
      // the alarm clock: bells, feet, the red hand shows what is left
      case "clock":
        {
          Mat r = C("#E5484D", 1), w = Mat.Glow("#FFFDF6"), k = Mat.Glow("#1B1B22"), g = Gold;
          bool ring = amt > 0.5f;
          Kit.Move(0.4f, -3.4f, 0);
          if (ring) Kit.TurnX(9 * S(t * 60));
          Kit.Push();
          Kit.TurnZ(-90);
          Kit.Lathe(r, new float[] { -1.4f, 3.4f, -0.8f, 4.1f, 1.2f, 4.1f, 1.6f, 3.6f });
          Kit.Lathe(w, new float[] { 1.5f, 3.2f, 1.75f, 3.1f });
          Kit.Pop();
          for (int i = 0; i < 4; i++) Kit.Dot(k, 1.8f, 2.5f * S(i * TAU / 4), 2.5f * Co(i * TAU / 4), 1, 1, 3, 0.4f);
          float a = ring ? 0 : (float)(home.TimerFrac * TAU), sd = Kit.At(0, 0, 1).x > Kit.At(0, 0, 0).x ? 1 : -1;
          Kit.Line(k, 1.9f, 0, 0, 1.9f, -1.7f, 0, 1, 3, 0.6f);
          Kit.Line(Mat.Glow("#E5484D"), 1.9f, 0, 0, 1.9f, -2.3f * Co(a), 2.3f * S(a) * sd, 1, 3, 0.9f);
          for (int i = -1; i < 2; i += 2) {
            Kit.Tube(Iron, 0, 3.4f, i * 2.2f, 0, 5.0f, i * 3.0f, 0.6f, 0.6f, null, 8);
            Kit.Push();
            Kit.Move(0, -3.9f, i * 2.5f);
            Kit.TurnX(i * 28);
            Kit.Ball(g, 0, 0, 0, 1.9f, 1.5f, 1.9f);
            Kit.Pop();
          }
          Kit.Tube(Iron, 0, -4.0f, 0, 0, -5.8f, ring ? 1.4f * S(t * 60) : 0, 0.45f, 0.45f, null, 8);
          Kit.Ball(Iron, 0, -6.0f, ring ? 1.6f * S(t * 60) : 0, 0.7f);
          break;
        }
      case "balloon":
        {
          int bc = tint > -2 ? tint : home != null ? home.tint : -1;
          Mat p = C(bc < 0 ? "#FF7FA8" : BALS[bc], 2), w = Mat.Glow("#E6EAF2");
          float a = -swing * 0.5f - 3 * S(t * 1.7f), b2 = lee * 1.2f, m = 0.6f * S(t * 1.3f);
          Kit.TurnX(a);
          Kit.TurnZ(-b2);
          Kit.Line(w, 0, 0.6f, 0, m, -6, 0.4f, 1, 3);
          Kit.Line(w, m, -6, 0.4f, 0, -11.4f, 0, 1, 3);
          Kit.Lathe(p, new float[] { -11.2f, 0.9f, -12.4f, 0.4f, -13.4f, 1.9f });
          Kit.join = true;
          Kit.Ball(p, 0, -18.2f, 0, 5.0f, 5.8f, 5.0f);
          Kit.join = false;
          break;
        }
      case "yoyo":
        {
          Mat b = C("#4FB3DC", 1), y = C("#FFD25A"), w = Mat.Glow("#E6EAF2");
          float k = amt > 1.5f ? 1 : Math.Abs(S(t * 3.1f)) * (amt <= 0 ? 1 : Math.Min(1, amt)), L = 2.4f +
              Math.Max(0.6f, Math.Min(9.5f, low - 6.6f)) * k;
          Kit.Line(w, 0.6f, 0.4f, 0, 0.6f, L, 0, 1, 3);
          Kit.Move(0.6f, L + 1.6f, 0);
          Kit.TurnY(24);
          Kit.TurnZ(90);
          float sp2 = t * 9;
          Pat q = delegate(float a, float hh, float f) {
            return f != 0 && a != 0.5f && Fr(a * 2 + sp2) < 0.24f ? y : b;
          };
          Kit.Lathe(null, new float[] { -1.3f, 2.4f, -0.4f, 2.5f, -0.3f, 0.8f }, q, false, 20);
          Kit.Lathe(null, new float[] { 1.3f, 2.4f, 0.4f, 2.5f, 0.3f, 0.8f }, q, false, 20);
          break;
        }
      // a telescope; it starts at his eye
      case "scope":
        {
          Mat g = Gold, d = Mat.Steps("#3A2012", "#54301A", "#7A4A28", "#9A6236", "#C08850", "#F0C890", 1), gl = Lens;
          Kit.TurnY(34);
          Kit.TurnZ(-24);
          Kit.TurnZ(-90);
          Kit.Lathe(g, new float[] { -0.2f, 1.7f, 0.8f, 1.5f });
          Kit.Lathe(d, new float[] { 0.8f, 1.2f, 5.2f, 1.25f });
          Kit.Lathe(g, new float[] { 5.0f, 1.75f, 6.0f, 1.75f });
          Kit.Lathe(d, new float[] { 6.0f, 1.6f, 10.2f, 1.7f });
          Kit.Lathe(g, new float[] { 10.0f, 2.2f, 11.0f, 2.2f });
          Kit.Lathe(d, new float[] { 11.0f, 2.05f, 15.0f, 2.2f });
          Kit.Lathe(g, new float[] { 14.6f, 2.8f, 16.0f, 2.9f });
          Kit.Lathe(gl, new float[] { 15.8f, 2.2f, 16.2f, 2.0f, 16.4f, 0.1f });
          break;
        }
      case "camera":
        {
          Mat k = Black, s0 = Mat.Dim(Iron);
          Kit.Move(0.4f, 0.8f, 0);
          Kit.Box(null, -1.4f, -5.4f, -4.4f, 1.4f, 0, 4.4f, delegate(float a, float b, float f) {
            return f < 4 && b < -4.3f ? s0 : f == 4 ? s0 : k;
          });
          Kit.Box(s0, -0.9f, -6.2f, -1.4f, 0.9f, -5.0f, 1.4f);
          Kit.Box(C("#E5484D", 1), -0.6f, -5.7f, 2.4f, 0.6f, -5.0f, 3.6f);
          Kit.Push();
          Kit.Move(1.2f, -2.3f, 0);
          Kit.TurnZ(-90);
          Kit.Lathe(s0, new float[] { 0, 2.1f, 1.8f, 2.0f });
          Kit.Lathe(Mat.Glow("#1E3E5E"), new float[] { 1.7f, 1.5f, 2.0f, 1.4f });
          Kit.Pop();
          Kit.Dot(Mat.Glow("#7CCBEF"), 3.4f, -2.0f, -0.5f, 1, 1, 3, 0.6f);
          Kit.Dot(Mat.Glow("#FFFFFF"), 3.4f, -3.0f, 0.5f, 1, 1, 3, 0.6f);
          Kit.Dot(Mat.Glow("#FFF1A8"), 1.5f, -4.2f, -3.0f, 2, 1, 3, 0.6f);
          break;
        }
      case "photo":
        Kit.Move(0.4f, 1.4f, 2.8f);
        Kit.Facing(1);
        Kit.Whole();
        Kit.TurnY(-home.Lean3());
        Kit.Card(home.snapPhoto
            ?? "wwwwwwwwwww/wcccccccwcw/wcoooooocww/wcokookoccw/wcokookoccw/woooooooocw/wcoooooocnw/wnonoonoNnw/wNoNooNoNNw/wwwwwwwwwww/wwwwwwwwwww/WWWWWWWWWWW",
            0.4f, 0.4f);
        break;
      case "note":
        Kit.Move(0.6f, 1.2f, 2.2f);
        Kit.Facing(1);
        Kit.Whole();
        Kit.TurnY(-home.Lean3());
        Kit.Card(home.snapNote
            ?? "wwwwwwwW./wwwwwwwwW/wGGGGGwww/wwwwwwwww/wGGGGGGGw/wwwwwwwww/wGGGGwwww/wwwwwwwww/wGGGGGGww/wwwwwwwWW",
            0.35f, 0.35f);
        break;
      case "plane":
        Kit.Move(1.4f, -1.8f, 0);
        Kit.TurnZ(-12);
        Kit.TurnX(-58);
        Plane(1.5f, 0);
        break;
      case "carrot":
        {
          Mat o = C("#F2842B"), d = C("#B8570F"), g = C("#3DBA70");
          Kit.TurnZ(-90);
          Kit.Move(0, -1.6f, 0);
          Kit.Lathe(null, new float[] { 0, 1.3f, 1.0f, 1.9f, 4.4f, 1.3f, 8.2f, 0.2f },
              delegate(float a, float hh, float f) {
                return Math.Abs(Fr(hh * 0.45f + a * 0.5f) - 0.5f) < 0.09f && Fr(a * 3) < 0.6f ? d : o;
              });
          for (int i = -1; i < 2; i++)
            Kit.Pipe(g, 0.7f, 0.35f, 0, 0.2f, 0, i * 0.8f, -1.8f, i * 0.9f, i * 2.0f, -3.6f + Math.Abs(i) * 0.8f,
                i * 1.6f);
          break;
        }
      case "snowball":
      case "snow":
        Kit.Move(0.6f, -1.2f, 0);
        Kit.Ball(White, 0, 0, 0, 2.7f, 2.5f, 2.7f);
        Kit.join = true;
        Kit.Ball(White, 0.9f, -0.9f, 0.9f, 1.9f);
        Kit.join = false;
        break;
      case "hammer":
        {
          Mat w = C("#A8703A"), s0 = Iron;
          Kit.TurnZ(Lp(96, -28, up));
          Kit.Tube(w, 0, 2.2f, 0, 0, -9.0f, 0, 0.75f, 0.65f, null, 8);
          Kit.Box(s0, -3.4f, -10.8f, -1.5f, 2.4f, -7.8f, 1.5f);
          Kit.join = true;
          Kit.Box(s0, 2.2f, -11.2f, -1.8f, 3.8f, -7.4f, 1.8f);
          Kit.join = false;
          break;
        }
      // a watering can; the water comes out where the drops start
      case "can":
        {
          Mat b = C("#4FB3DC", 1), d = C("#2C7FAE"), k = Mat.Glow("#1C4E72");
          Kit.TurnZ(16);
          Kit.Move(0, 2.2f, 0);
          Kit.Lathe(b, new float[] { 0, 3.1f, -5.0f, 2.7f });
          Ring(d, 3.0f, 0.4f, -0.4f, 18);
          Kit.Lathe(k, new float[] { -5.0f, 2.1f, -5.1f, 2.0f });
          Kit.Pipe(b, 0.95f, 0.75f, 2.2f, -1.2f, 0, 4.6f, -2.6f, 0, 7.4f, -5.6f, 0);
          Kit.Push();
          Kit.Move(7.6f, -5.9f, 0);
          Kit.TurnZ(48);
          Kit.Lathe(d, new float[] { 0.6f, 0.8f, -0.7f, 1.9f });
          Kit.Pop();
          Kit.Pipe(d, 0.6f, 0.6f, 1.6f, -5.0f, 0, 0.4f, -7.4f, 0, -2.4f, -7.6f, 0, -4.8f, -5.0f, 0, -3.0f, -1.6f, 0);
          break;
        }
      // stands on the floor, however high his paw is
      case "broom":
        {
          Mat w = C("#A8703A"), y = C("#E8B84A"), d = C("#CD9C3E"), r = C("#E5484D");
          float an = Lp(20, -26, fore), g = Math.Max(5, low / Math.Max(0.6f, Co(an * 0.0174533f)));
          Kit.TurnZ(an);
          Kit.Tube(w, 0, -9.5f, 0, 0, g - 5.0f, 0, 0.7f, 0.7f, null, 8);
          Loft(null, 2.4f, delegate(float a, float v, float f) { return v < 0.2f ? r : Fr(a * 7) < 0.36f ? d : y; },
              g - 5.6f, 0.9f, 1.1f, 0, 0, g - 3.8f, 1.6f, 2.6f, 0, 0, g - 1.6f, 2.0f, 4.0f, 0, 0, g, 2.1f, 4.6f, 0,
              0);
          break;
        }
      // a butterfly net; it comes down with his paw
      case "net":
        {
          Mat w = C("#A8703A"), r = Iron, m = Mat.Glow("#F1F3FA");
          Kit.TurnZ(Lp(92, 4, up));
          Kit.Tube(w, 0, 3.2f, 0, 0, -9.4f, 0, 0.7f, 0.65f, null, 8);
          Kit.Move(0, -13.2f, 0);
          Kit.TurnY(26);
          float[] q = new float[51];
          for (int i = 0; i <= 16; i++) {
            float a = i * TAU / 16;
            q[3 * i] = 0;
            q[3 * i + 1] = 4.0f * Co(a);
            q[3 * i + 2] = 4.0f * S(a);
          }
          Kit.Path(r, 1, 4, q);
          float sag = 1.6f + swing * 0.04f;
          Kit.Glass(0.42f);
          Kit.mesh = true;
          Kit.Cloth(m, 22, 8, delegate(float u, float v) {
            float a = u * TAU, rr = 3.9f * Co(v * 1.45f);
            return new V3(-6.6f * S(v * 1.45f), rr * Co(a) + sag * v * v, rr * S(a));
          });
          Kit.mesh = false;
          Kit.Glass(0);
          break;
        }
      // the line starts at its tip (RodTip)
      case "rod":
        {
          Mat w = C("#A8703A"), k = Black, g = Gold;
          Kit.Facing(flip);
          V tp = home.RodRel();
          float x = tp.x / Kit.K, y = tp.y / Kit.K;
          Kit.Pipe(w, 0.8f, 0.45f, -x * 0.22f, -y * 0.22f, 0, x * 0.35f, y * 0.42f, 0, x * 0.72f, y * 0.82f, 0, x, y,
              0);
          Kit.Push();
          Kit.Move(x * 0.12f, y * 0.12f + 1.4f, 0.4f);
          Kit.TurnX(90);
          Kit.Lathe(g, new float[] { -0.8f, 1.3f, 0.8f, 1.3f }, null, true, 14);
          Kit.Pop();
          Kit.Dot(k, x * 0.12f, y * 0.12f + 1.4f, 1.6f, 1, 1, 3, 0.8f);
          break;
        }
      case "bug":
        Kit.Move(0.6f, 0.6f, 0);
        Bug(1.25f, true, 0, true);
        break;
      case "present":
        Kit.Move(3.0f, 2.0f, 0);
        Present(0, 0, 0.8f);
        break;
      case "plank":
        Plank();
        break;
      // clawd_pet_things.cs
      default:
        Held2(it, amt);
        break;
    }
  }
}
