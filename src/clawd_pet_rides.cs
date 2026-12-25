// Clawd the desktop pet: ways to get around. Every ride works for three things: coming up, going home,
// and crossing the screen or hopping to a window or the other monitor. Each has its own weight, its own way to start and to
// land, small mishaps and at least two endings. Two of them at once: clawd_pet_rideacts2.cs.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

// ================= the helicopter: a small red one with a glass nose =================
class Heli : Vehicle {
  public float rpm, spin, rockV, rock, power = 1;
  public int hits;
  public bool smoke, door;
  double puffAt;
  float tail, wob;
  public Heli(Buddy b) {
    Init(b, true);
    px = 2;
    py = -15;
    pitch = 8;
    view = 68;
    sx = SX;
    sy = SY;
  }
  // the seat
  public const float SX = 5.5f, SY = -5;
  public override float ShadowW { get { return 17; } }
  public override void Tick(float dt) {
    spin += dt * rpm * 46;
    tail += dt * rpm * 61;
    rockV += (-rock * 260 - rockV * 9) * dt;
    rock += rockV * dt;
    float gy = float.IsNaN(landY) ? mon.ground : landY, up = gy - y;
    // the wind from above blows the dust away
    if (rpm > 0.45f && up < 34 * u && y <= gy + 2 && R.NextDouble() < dt * 34 * rpm)
      K.At(b, delegate {
        float d = R.Next(2) == 0 ? 1 : -1;
        PFx f = K.Fx("dust", x + d * Rnd(6, 14) * u, gy - 1);
        f.px = e;
        f.vx = d * Rnd(70, 190) * s * rpm;
        f.vy = -Rnd(2, 26) * s;
        f.drag = 2.6f;
        f.life = Rnd(0.35, 0.7);
      });
    if (smoke && K.tNow > puffAt) {
      puffAt = K.tNow + 0.09;
      K.At(b, delegate {
        V p = At(-14, -27.4f, 3.8f);
        PFx f = K.Fx("smoke", p.x, p.y);
        f.px = e;
        f.vx = -vx * 0.1f + Rnd(-8, 8) * s;
        f.vy = -Rnd(20, 42) * s;
        f.life = Rnd(0.9, 1.5);
        f.rot = Rnd(0, 6);
      });
    }
  }
  static readonly Mat RED = Mat.Of("#E5484D", 1), DRED = Mat.Of("#A82E36", 1), CREAM = Mat.Of("#FFF4D6", 1), IRON =
      Mat.Of("#8C94A6", 2), DARK = Mat.Of("#43434F", 1), GLASS = Mat.Of("#BFE8FF"), LAMP = Mat.Glow("#FFE27A"),
      BLADE = Mat.Of("#C3CAD6", 1), TIP = Mat.Of("#FFD25A"), AIR = Mat.Glow("#AEB8C8"), SKIN = Mat.Glow("#F2842B"),
      EYE = Mat.Glow("#1B1B22"), SHINE = Mat.Gleam("#FFFFFF", 0.32f);
  static readonly Pat HULL = delegate(float a, float b, float c) {
    // his face on the side
    if (Math.Abs(a + 0.52f) < 0.035f) return DARK;
    if (a < -0.52f) {
      float dx = (a + 0.74f) * 15, dy = (b + 0.02f) * 11;
      if (dx * dx + dy * dy < 7.3f)
        return dy > -1.3f && dy < 1.1f && Math.Abs(dx) < 1.75f
            ? (dy < 0.1f && dy > -0.85f && Math.Abs(Math.Abs(dx) - 0.85f) < 0.3f ? EYE : SKIN) : CREAM;
      return b > 0.86f ? DRED : b > 0.5f && b < 0.58f ? CREAM : RED;
    }
    if (b > 0.58f) return b > 0.88f ? DRED : Math.Abs(a - 0.2f) < 0.02f || Math.Abs(a + 0.35f) < 0.02f ? DRED : RED;
    if (b > 0.49f) return CREAM;
    if (b < -0.84f) return RED;
    if (Math.Abs(c) < 0.045f && a > 0.1f || Math.Abs(a - 0.24f) < 0.03f) return DARK;
    return null;
  };
  static readonly Pat PANE = delegate(float a, float b, float c) { return HULL(a, b, c) == null ? GLASS : null; },
      GLINT = delegate(float a, float b, float c) { return HULL(a, b, c) == null ? SHINE : null; };
  static readonly Pat BOOM = delegate(float a, float b, float c) {
    return b > 15 && b < 17.2f || b > 18.4f && b < 19.6f ? CREAM : RED;
  }, FIN = delegate(float x, float y, float c) { return y < -27.4f ? CREAM : y < -25.8f ? DRED : RED; }, DISC =
      delegate(float x, float y, float c) {
        float d = x * x + y * y;
        return d > 680 && d < 760 ? TIP : AIR;
      };
  static float[] Round(float r, int n) {
    float[] p = new float[n * 2];
    for (int i = 0; i < n; i++) {
      p[2 * i] = r * (float)Math.Cos(i * 6.28319 / n);
      p[2 * i + 1] = r * (float)Math.Sin(i * 6.28319 / n);
    }
    return p;
  }
  static readonly float[] BIG = Round(27.5f, 40), SMALL = Round(5.6f, 20);
  public override void Paint() {
    Kit.Move(0, -9 * Sin(pitch * 0.01745f), 0);
    for (int q = -1; q < 2; q += 2) {
      float z = q * 8.6f;
      Kit.Pipe(IRON, 0.8f, 0.8f, -13, -1, z, 13, -1, z, 16.6f, -2.2f, z, 18.6f, -4.8f, z);
      Kit.Tube(IRON, -6, -1.2f, z, -4.5f, -7 + rock, q * 5.4f, 0.65f, 0.65f);
      Kit.Tube(IRON, 10.6f, -1.2f, z, 9.6f, -6.6f + rock, q * 5.4f, 0.65f, 0.65f);
    }
    Kit.Move(0, rock, 0);
    float j = rpm > 0.1f && rpm < 0.75f ? ((int)(age * 26) % 2) * 0.5f : 0;
    // tail: boom, fin, the little plane, the small rotor
    Kit.Tube(RED, -7, -17.6f, 0, -34, -19.2f, 0, 5.4f, 1.5f, BOOM, 20);
    Kit.Plate(RED, FIN, -0.55f, 0.55f, -29, -19.4f, -33.6f, -30.5f, -37.6f, -30.5f, -35.6f, -18.4f);
    Kit.Plate(DRED, -0.45f, 0.45f, -31.5f, -18.4f, -34.6f, -12.8f, -36.4f, -12.8f, -35.4f, -18.6f);
    Kit.Box(RED, -28.8f, -19.4f, -7.4f, -25.4f, -18.5f, 7.4f);
    Kit.Box(CREAM, -28.8f, -20.6f, 7.2f, -25.4f, -17.6f, 7.9f);
    Kit.Box(CREAM, -28.8f, -20.6f, -7.9f, -25.4f, -17.6f, -7.2f);
    Kit.Push();
    Kit.Move(-34.4f, -21.5f, 2.2f);
    Kit.Tube(IRON, 0, 0, -1.8f, 0, 0, 0.6f, 0.7f, 0.7f);
    if (rpm < 0.6f) {
      Kit.TurnZ(tail * 57.3f);
      for (int i = 0; i < 2; i++) {
        Kit.Plate(BLADE, -0.2f, 0.2f, 0.6f, -0.65f, 5.6f, -0.55f, 5.6f, 0.55f, 0.6f, 0.65f);
        Kit.TurnZ(180);
      }
    }
    Kit.Pop();
    // the engine on the roof, the mast, the seat, the panel with its dials
    Kit.Ball(DARK, -4.5f, -26, 0, 8.4f, 3.8f, 5.2f);
    Kit.Tube(IRON, -10.5f, -26, 3, -14, -27.4f, 3.8f, 1.2f, 1.35f);
    Kit.Tube(IRON, 1, -26, 0, 1, -32.4f + j, 0, 0.85f, 0.85f);
    Kit.Push();
    Kit.Move(1, -29.4f, 0);
    Kit.Lathe(DARK, new float[] { 0, 2.2f, 1, 2.2f }, null, false, 16);
    Kit.Pop();
    Kit.Box(DARK, -5, -18.5f, -5.2f, -3, -6, 5.2f);
    Kit.Box(DARK, 13.6f, -11, -4.6f, 16, -6.6f, 4.6f);
    Kit.Dot(LAMP, 13.5f, -10, 2.4f, 1, 1);
    Kit.Dot(Mat.Glow("e"), 13.5f, -10, 0.4f, 1, 1);
    Kit.Dot(Mat.Glow("r"), 13.5f, -10, -1.6f, 1, 1);
    Kit.Ball(RED, 4, -15, 0, 15, 11, 11, HULL);
    Kit.Ball(CREAM, 18, -7.6f, 0, 1.9f);
    Kit.Ball(LAMP, 18.8f, -7.6f, 0, 1.4f);
    // the big rotor: three blades that hang while it stands, a disc of air when it is fast
    float ry = -32.6f + j, dr = 2.4f * (1 - rpm) - 1.2f * rpm;
    Kit.Ball(DARK, 1, ry, 0, 2.2f, 1.3f, 2.2f);
    for (int i = 0; i < 3; i++) {
      Kit.Push();
      Kit.Move(1, ry - 0.5f, 0);
      Kit.TurnY(spin * 57.3f + i * 120);
      for (int g = 0; g < 4; g++) {
        float a = 1.8f + g * 6.4f, z = a + 6.4f, y0 = dr * a * a / 740, y1 = dr * z * z / 740;
        if (rpm < 0.62f) Kit.Flap(g == 3 ? TIP : BLADE, a, y0, -1.1f, z, y1, -1.1f, z, y1, 1.1f, a, y0, 1.1f);
      }
      Kit.Pop();
    }
    // see-through: the air in the rotors, the panes and the light on them
    if (rpm > 0.3f) {
      Kit.Glass(0.30f * rpm);
      Kit.Push();
      Kit.Move(1, ry - 0.6f, 0);
      Kit.TurnX(90);
      Kit.Plate(AIR, DISC, 0, 0, BIG);
      Kit.Pop();
      Kit.Glass(0.5f * rpm);
      for (int i = 0; i < 3; i++) {
        float a = spin * 0.31f + i * 2.094f;
        Kit.Line(BLADE, 1 + 3 * Cos(a), ry - 0.6f, 3 * Sin(a), 1 + 27 * Cos(a), ry - 0.6f, 27 * Sin(a), 1, 4);
      }
      Kit.Push();
      Kit.Move(-34.4f, -21.5f, 2.8f);
      Kit.Glass(0.42f * rpm);
      Kit.Plate(AIR, 0, 0, SMALL);
      Kit.Pop();
    }
    Kit.Glass(0.14f, 0.5f);
    Kit.Ball(GLASS, 4, -15, 0, 14.8f, 10.8f, 10.8f, PANE);
    Kit.Glass(0.85f);
    Kit.Ball(SHINE, 4, -15, 0, 14.9f, 10.9f, 10.9f, GLINT);
    Kit.Glass(0);
  }
  // flies toward a point by leaning; gives true when it is there
  public bool Fly(float gx, float gy, float dt, float top) {
    int n = Math.Max(1, (int)Math.Ceiling(dt / 0.008f));
    float h = dt / n;
    for (int i = 0; i < n; i++) {
      wob += h;
      float dx = gx - x, want = Cl(dx * 1.5f, -top, top), lean = Cl((want - vx) / (150 * s) * 15, -17, 17);
      tilt += (lean - tilt) * Math.Min(1, h * 3.4f);
      vx += tilt / 15 * 330 * s * h;
      vx *= 1 - 0.35f * h;
      // the floor is the floor
      float wy = Cl((gy - y) * 2.0f, -210 * s, 130 * s) + 7 * s * Sin(wob * 2.3);
      vy += Cl(wy * power + (1 - power) * 340 * s - vy, -420 * s * h, 420 * s * h);
      x += vx * h;
      y += vy * h;
      float fl = float.IsNaN(landY) ? mon.ground : landY;
      if (y > fl && vy > 0 && y < fl + 12 * u) {
        y = fl;
        if (vy > 60 * s) {
          rockV += 170;
          hits++;
          Puffs(5, 9);
        }
        vy *= -0.4f;
      }
    }
    return Math.Abs(gx - x) < 5 * u && Math.Abs(vx) < 26 * s && Math.Abs(gy - y) < 5 * u;
  }
  // the pilot is gone: it staggers, spins away and is off the top or the side in a moment
  public override void Loose(float dt) {
    rpm = Math.Min(1, rpm + dt);
    if (freeAge < 0.02f && rpm < 0.3f) {
      Puffs(9, 8);
      gone = true;
      return;
    }
    tilt += (30 * Sin(freeAge * 9) - tilt) * Math.Min(1, dt * 5);
    if (Sin(freeAge * 11) > 0.96f) dir = -dir;
    float a = Cl(freeAge * 1.4f, 0, 1);
    vx += (dir * 60 * s * Sin(freeAge * 5) - vx) * dt * 2;
    vy += (-520 * s * a - vy) * Math.Min(1, dt * 2.2f);
    x += vx * dt;
    y += vy * dt;
    if (y < mon.scr.Top - 4 * u) gone = true;
  }
}

// ================= the hot air balloon: a wicker basket, a burner, a big striped cloth =================
class HotAir : Vehicle {
  // bare: without the cloth, that is somewhere else
  public float fill = 1, burn, lift, sway, swayV, hot, bags = 2, wind, breathe, glow, drapeX;
  public bool torn, bare;
  double pt;
  static readonly string[][] COL = { new string[] { "#E5484D", "#FFF4D6", "#2A5BC4" },
      new string[] { "#4C8DFF", "#FFD25A", "#2A5BC4" }, new string[] { "#3DBA70", "#FFF4D6", "#23814A" },
      new string[] { "#8A4FC4", "#FFB3C7", "#5B2F8C" }, new string[] { "#E5484D", "#F2842B", "#23814A" },
      new string[] { "#F2842B", "#F2842B", "#C9631A" } };
  static readonly string[] BOW = { "#E5484D", "#F2842B", "#FFD25A", "#3DBA70", "#4C8DFF", "#8A4FC4" };
  public HotAir(Buddy b) {
    Init(b, true);
    py = -62;
    pitch = 7;
    look = R.Next(6);
    drapeX = -1;
    turn0 = Rnd(0, 6);
  }
  // it turns a little, this way and that
  float turn0;
  protected override float YawGoal { get { return 90 + (fill > 0.9f ? 24 * Sin(age * 0.5f + turn0) : 0); } }
  public const float SX = 0, SY = -4;
  public override float ShadowW { get { return 13; } }
  public override void Tick(float dt) {
    float target = burn > 0 ? 1 : 0;
    glow += (target - glow) * Math.Min(1, dt * (target > glow ? 14 : 5));
    breathe += dt * 1.7f;
    int n = Math.Max(1, (int)Math.Ceiling(dt / 0.01f));
    float h = dt / n;
    for (int i = 0; i < n; i++) {
      swayV += (-sway * 7.5f - swayV * 0.9f) * h;
      sway += swayV * h;
    }
    if (torn && K.tNow > pt) {
      pt = K.tNow + 0.05;
      K.At(b, delegate {
        V p = At(16, -74, 12);
        PFx f = K.Fx("dust", p.x, p.y);
        f.px = e;
        f.vx = -vx * 0.4f + Rnd(-30, 30) * s;
        f.vy = Rnd(-30, 30) * s;
        f.drag = 2;
        f.life = 0.5f;
      });
    }
  }
  // half the width of the cloth, t from the mouth to the top
  static float Half(float t) {
    float y = t * 54;
    return y < 19 ? 5 + 14.6f * (float)Math.Pow(y / 19, 0.85)
        : 22.5f * (float)Math.Sqrt(Math.Max(0, 1 - (y - 31.5f) * (y - 31.5f) / (22.6f * 22.6f)));
  }
  static readonly Mat WICK = Mat.Of("#C68A4C"), WICK2 = Mat.Of("#A56B35"), WICK3 = Mat.Of("#DDB27A"), HIDE =
      Mat.Of("#8A5A2B"), PAD = Mat.Of("#6E4526"), ROPE = Mat.Of("#A97B45"), IRON = Mat.Of("#98A1B3", 2), SACK =
      Mat.Of("#D9B98A"), CREAM = Mat.Of("#FFF4D6"), SKIN = Mat.Of("#F2842B"), EYE = Mat.Glow("#1B1B22"), F1 =
      Mat.Glow("#FF7A33"), F2 = Mat.Glow("#FFC94A"), F3 = Mat.Glow("#FFF6D8"), F0 = Mat.Glow("#7CC8FF");
  // woven: over and under, every fifth cane is a light one. On both long sides a little sign with his face
  static readonly Pat WEAVE = delegate(float a, float b, float c) {
    if (c < 2 && Math.Abs(a) < 5 && b > -9.6f && b < -2.4f) {
      float w = Math.Abs(a), y = b + 6;
      if (w > 4 || Math.Abs(y) > 2.9f) return HIDE;
      if (w < 3 && y > -2 && y < 2) return y < 0.4f && y > -1.4f && w > 1 && w < 2 ? EYE : SKIN;
      return CREAM;
    }
    int i = (int)Math.Floor(a / 1.05f + 40), j = (int)Math.Floor((b + 12) / 1.0f);
    return i % 5 == 0 ? (j % 2 == 0 ? WICK3 : WICK) : (i + j) % 2 == 0 ? WICK : WICK2;
  };
  const int RN = 32;
  readonly V3[] rc = new V3[RN + 1], rn = new V3[RN + 1];
  readonly float[] rh = new float[RN + 1];
  static Mat[] m0 = new Mat[16], m1 = new Mat[16], m2 = new Mat[16], mg = new Mat[16];
  static string Warm(string h, float q) {
    Color a = Ink.H(h), w = Ink.H("#FFE08A");
    return ColorTranslator.ToHtml(Color.FromArgb((int)(a.R + (w.R - a.R) * q), (int)(a.G + (w.G - a.G) * q),
        (int)(a.B + (w.B - a.B) * q)));
  }
  Surf cloth;
  Pat gores;
  V3 ClothAt(float a, float b) {
    float q = b * RN;
    int i = Math.Min(RN - 1, (int)q);
    q -= i;
    double A = (a - 0.5) * 6.283185;
    V3 c = rc[i] + (rc[i + 1] - rc[i]) * q, n = rn[i] + (rn[i + 1] - rn[i]) * q;
    float h = rh[i] + (rh[i + 1] - rh[i]) * q, s0 = (float)Math.Sin(A) * h;
    V3 p = new V3(c.x + n.x * s0, c.y + n.y * s0, (float)Math.Cos(A) * h);
    if (p.y > -0.4f) p.y = -0.4f;
    return p;
  }
  Mat Gore(float a, float b, float face) {
    // the seams
    int g = (int)(glow * 3.99f * Math.Max(0, 1 - b * 1.2f));
    g = g < 0 ? 0 : g > 3 ? 3 : g;
    if (face > 0) return m2[g + 8];
    if (b < 0.05f || b > 0.965f) return m2[g];
    float q = a * 12;
    int i = (int)Math.Floor(q);
    q -= i;
    if (q < 0.045f || q > 0.955f) return i % 2 == 0 ? m0[g + 8] : m1[g + 8];
    // number six: his own face, up there
    if (look == 4) return Mat.Of(Warm(BOW[((i + (int)(b * 9)) % 6 + 6) % 6], g * 0.16f));
    if (look == 5) {
      float x = (a - 0.5f) * 12, y = (b - 0.6f) * 14;
      if (Math.Abs(Math.Abs(x) - 1.15f) < 0.3f && y > -0.75f && y < 1.25f)
        return y > 0.7f && Math.Abs(x) > 1.0f && Math.Abs(x) < 1.3f ? CREAM : EYE;
      return m0[g];
    }
    if (b > 0.50f && b < 0.62f) {
      float z = Math.Abs(q - 0.5f) * 2, h = (b - 0.515f) / 0.09f;
      return h > 0 && h < 1 && h > z - 0.28f && h < z + 0.28f ? mg[g] : m2[g];
    }
    return i % 2 == 0 ? m0[g] : m1[g];
  }
  public override void Paint() {
    float f = fill < 0 ? 0 : fill, lay = f < 1 ? Buddy.Ease(1 - f) : 0;
    string[] col = COL[look % 6];
    if (cloth == null) {
      cloth = ClothAt;
      gores = Gore;
    }
    for (int g = 0; g < 4; g++) {
      float q = g * 0.16f;
      m0[g] = Mat.Of(Warm(col[0], q));
      m1[g] = Mat.Of(Warm(col[1], q));
      m2[g] = Mat.Of(Warm(col[2], q));
      mg[g] = Mat.Of(Warm("#FFD25A", q));
      m0[g + 8] = Mat.Dim(m0[g]);
      m1[g + 8] = Mat.Dim(m1[g]);
      m2[g + 8] = Mat.Dim(m2[g]);
    }
    Kit.Move(0, -8 * Sin(pitch * 0.01745f), 0);
    // the cloth: a bent tube. Empty it hangs over the rim and lies on the floor, full it stands up and swings a little behind the basket
    float up = Cl(f * 3.4f, 0, 1), len = 54 * (0.8f + 0.2f * Math.Min(1, f)), fat = f < 1 ? 0.14f +
        0.86f * (float)Math.Pow(f, 1.3) : f, qx = 0, qy = Lerp(-13, -37, up), br = 1 + 0.018f * Sin(breathe), flap =
        f < 0.95f ? Sin(age * 9) * 0.10f * (1 - f) * f * 3 : 0;
    const int NN = RN * 4;
    for (int i = 0; i <= NN; i++) {
      float t = i / (float)NN, hw = Half(t) * fat * br * (1 + 0.05f * glow * t), bend = t * len < 14 ? 1.5f
          : qy < -hw - 2 ? 2.75f : 1.571f, a0 = drapeX * (bend * lay + flap * t * 6) - sway * 0.010f * t, ux =
          Sin(a0), uy = -Cos(a0);
      if (i > 0) {
        qx += ux * len / NN;
        qy += uy * len / NN;
      }
      if (lay > 0 && qy > -hw * 0.9f - 1) qy = -hw * 0.9f - 1;
      if (torn) hw *= 1 + 0.1f * Sin(age * 30 + t * 9);
      if (i % 4 == 0) {
        rc[i / 4] = new V3(qx, qy, 0);
        rn[i / 4] = new V3(-uy, ux, 0);
        rh[i / 4] = Math.Max(0.15f, hw);
      }
    }
    if (!bare) Kit.Cloth(m0[0], 48, RN, cloth, gores);
    if (f > 0.9f) {
      V3 top = rc[RN];
      float w = Sin(age * 5) * 1.2f;
      Kit.Line(IRON, top.x, top.y, 0, top.x, top.y - 5, 0, 1);
      Kit.Flap(mg[0], top.x, top.y - 5.4f, 0, top.x - 6, top.y - 4.2f + w, 1.5f * Sin(age * 6), top.x, top.y - 2.6f,
          0);
    }
    // ropes, frame, burner, flame
    float by = -12 - 17 * up;
    if (f > 0.55f)
      for (int i = 0; i < 4; i++) {
        float X1 = i < 2 ? -1 : 1, z1 = i % 2 == 0 ? -1 : 1;
        Kit.Rope(ROPE, X1 * 10.4f, -11, z1 * 7.6f, rc[1].x + X1 * 4, rc[1].y, z1 * 3.6f);
        Kit.Rope(ROPE, X1 * 10.4f, -11, z1 * 7.6f, rc[1].x + X1 * 5.6f, rc[1].y, z1 * 0.8f);
      }
    if (up > 0.02f) {
      for (int i = 0; i < 4; i++) {
        float X1 = i < 2 ? -1 : 1, z1 = i % 2 == 0 ? -1 : 1;
        Kit.Tube(IRON, X1 * 9.8f, -11, z1 * 7.2f, X1 * 6, by, z1 * 4, 0.5f, 0.5f, null, 8);
      }
      Kit.Tube(IRON, -6, by, -4, 6, by, -4, 0.6f, 0.6f, null, 8);
      Kit.Tube(IRON, -6, by, 4, 6, by, 4, 0.6f, 0.6f, null, 8);
      Kit.Tube(IRON, -6, by, -4, -6, by, 4, 0.6f, 0.6f, null, 8);
      Kit.Tube(IRON, 6, by, -4, 6, by, 4, 0.6f, 0.6f, null, 8);
      Kit.Box(IRON, -5, by - 0.8f, -1, 5, by, 1);
      for (int i = -1; i < 2; i += 2) {
        Kit.Push();
        Kit.Move(i * 2.1f, by - 0.6f, 0);
        Kit.Lathe(IRON, new float[] { 0, 1.5f, -1, 1.7f, -1.4f, 1.3f, -2, 1.7f, -2.4f, 1.3f, -3, 1.7f, -3.6f, 1.5f },
            null, false, 14);
        Kit.Pop();
      }
    }
    if (burn > 0)
      for (int i = -1; i < 2; i += 2) {
        float fl = (9 + 5 * burn) * (0.85f + 0.2f * Sin(age * 47 + i) * Sin(age * 31)), wv =
            0.7f * Sin(age * 41 + i * 2);
        Kit.Push();
        Kit.Move(i * 2.1f, by - 4.2f, 0);
        Flame(fl, 2.5f, wv);
        Kit.Pop();
      }
    // the basket: four woven walls, leather round the rim, sandbags on their hooks
    Kit.Box(PAD, -11, -1.6f, -8.4f, 11, -0.4f, 8.4f);
    Kit.Box(WICK, -11, -10.4f, 7.5f, 11, -1.4f, 8.4f, WEAVE);
    Kit.Box(WICK, -11, -10.4f, -8.4f, 11, -1.4f, -7.5f, WEAVE);
    Kit.Box(WICK, 10.1f, -10.4f, -8.4f, 11, -1.4f, 8.4f, WEAVE);
    Kit.Box(WICK, -11, -10.4f, -8.4f, -10.1f, -1.4f, 8.4f, WEAVE);
    Kit.Pipe(HIDE, 1.15f, 1.15f, -10.7f, -10.8f, -8, 10.7f, -10.8f, -8, 10.7f, -10.8f, 8, -10.7f, -10.8f, 8, -10.7f,
        -10.8f, -8);
    for (int i = 0; i < (int)bags; i++) Sack(i == 0 ? -13.4f : 13.4f, -10.4f);
  }
  static void Sack(float x, float y) {
    Kit.Rope(ROPE, x * 0.88f, y, 0, x, y + 2.4f, 0);
    Kit.Ball(SACK, x, y + 5.6f, 0, 2.1f, 2.7f, 2.1f);
    Kit.Tube(SACK, x, y + 3.4f, 0, x, y + 2, 0, 0.7f, 1.2f, null, 10);
    Kit.Tube(HIDE, x, y + 3.5f, 0, x, y + 3.1f, 0, 0.95f, 0.95f, null, 10);
  }
  // fire: three shapes inside each other, blue at the root. Stands on 0,0,0 and licks upwards
  public static void Flame(float h, float r, float wv) {
    Fire(F1, h, r, wv, 0);
    Fire(F2, h * 0.74f, r * 0.68f, wv * 0.7f, r);
    Fire(F3, h * 0.46f, r * 0.38f, wv * 0.4f, r * 1.6f);
    Kit.Push();
    Kit.Lift(r * 1.8f);
    Kit.Lathe(F0, new float[] { 0.3f, r * 0.55f, -0.7f, r * 0.62f }, null, false, 12);
    Kit.Pop();
  }
  static void Fire(Mat m, float h, float r, float wv, float lift) {
    Kit.Push();
    Kit.Lift(lift);
    float[] q = { 0, 0.55f, 0.12f, 0.88f, 0.28f, 1, 0.45f, 0.86f, 0.62f, 0.58f, 0.8f, 0.3f, 1, 0.04f };
    bool j = Kit.join;
    for (int i = 0; i + 3 < q.Length; i += 2) {
      float a = q[i], b = q[i + 2];
      Kit.Tube(m, wv * a * a, -a * h, 0, wv * b * b, -b * h, 0, r * q[i + 1], r * q[i + 3], null, 12);
    }
    Kit.join = j;
    Kit.Pop();
  }
  // floats: the burner decides about up and down (it answers late), the wind about the rest
  public void Drift(float gx, float gy, float dt, float sp) {
    int n = Math.Max(1, (int)Math.Ceiling(dt / 0.01f));
    float h = dt / n;
    for (int i = 0; i < n; i++) {
      if (burn > 0 ? y < gy - 1.5f * u || lift > 0.95f : y > gy + 3 * u && lift < 0.35f) burn = burn > 0 ? 0 : 1;
      lift += ((burn > 0 ? 1.15f : -0.42f) - lift) * h * (burn > 0 ? 1.1f : 0.55f);
      vy += (-lift * 88 * s - vy) * h * 1.5f;
      y += vy * h;
      float want = Cl((gx - x) * 0.55f, -sp, sp), ax = (want - vx) * 0.9f;
      vx += ax * h;
      x += vx * h;
      swayV -= ax / s * 0.10f * h;
    }
    tilt = sway * 1.0f;
  }
  // without its passenger it is far too light: off it goes, up and away. Torn: it lets its air out in circles
  public override void Loose(float dt) {
    burn = 0;
    if (fill < 0.6f) {
      if (freeAge < 0.02f) Puffs(10, 12);
      gone = true;
      return;
    }
    if (torn) {
      fill -= dt * 0.42f;
      float a = freeAge * 7 + Sin(freeAge * 3) * 2;
      vx += ((float)Math.Cos(a) * 520 * s - vx) * dt * 6;
      vy += ((float)Math.Sin(a) * 420 * s - 120 * s - vy) * dt * 6;
      tilt = freeAge * 330 * dir;
      if (fill < 0.62f) {
        Puffs(12, 10);
        gone = true;
        return;
      }
    } else {
      vy += (-430 * s - vy) * dt * 1.3f;
      vx += (dir * 40 * s - vx) * dt;
      swayV += Sin(freeAge * 4) * dt * 20;
      tilt = sway;
    }
    x += vx * dt;
    y += vy * dt;
    if (y < mon.scr.Top - 4 * u) gone = true;
  }
}

// ================= a big cloth lying over him =================
class ClothOn : Vehicle {
  // off: 0..1 pulled off, then it is a heap on that side of him
  public float off, poke, pokeX;
  public int side = 1;
  public ClothOn(Buddy b, int look) {
    Init(b, true);
    this.look = look;
    pitch = 10;
  }
  public static readonly string[] A1 = { "#E5484D", "#4C8DFF", "#3DBA70", "#8A4FC4", "#E5484D", "#F2842B" }, A2 =
      { "#FFF4D6", "#FFD25A", "#FFF4D6", "#FFB3C7", "#FFD25A", "#F2842B" };
  Mat c0, c1;
  float hw, top, slide;
  Surf over;
  Pat bands;
  public override bool Late { get { return true; } }
  protected override float YawGoal { get { return 90; } }
  // a lump: high where he is, folds that run down and out over the floor
  V3 Lay(float a, float b1) {
    float ex = 34 - off * 22, i = (a * 2 - 1) * ex, z0 = (b1 * 2 - 1), d = Math.Max(0, Math.Abs(i) - hw * 0.6f), dz =
        Math.Max(0, Math.Abs(z0) * 15 - 6), h = top * (float)Math.Exp(-(d * d + dz * dz) / 30) * (1 - off * 0.75f) +
        0.9f + 1.0f * Sin(i * 0.75f + z0 * 2) * Math.Min(1, (d + dz) * 0.2f);
    h += poke * 3.4f * (float)Math.Exp(-(i - pokeX) * (i - pokeX) / 7 - z0 * z0 * 2);
    float edge = Math.Max(Math.Abs(a * 2 - 1), Math.Abs(z0));
    if (edge > 0.94f) h = Math.Min(h, 0.3f + 0.5f * Sin(i + age * 6));
    return new V3(i + slide, -Math.Max(0.2f, h) - off * 10 * Sin(off * 3.1f), z0 * 15 + 0.8f * Sin(i * 0.6f));
  }
  Mat Band(float a, float b1, float face) {
    float q = a * 11 + (b1 - 0.5f) * 0.7f;
    int i = (int)Math.Floor(q);
    q -= i;
    return q < 0.04f ? Mat.Dim(i % 2 == 0 ? c0 : c1) : i % 2 == 0 ? c0 : c1;
  }
  public override void Paint() {
    x = b.X;
    y = b.FeetY();
    dir = 1;
    c0 = Mat.Of(A1[look % 6]);
    c1 = Mat.Of(A2[look % 6]);
    hw = 11.8f;
    top = 16.4f * (1 + 0.02f * Sin(age * 5));
    slide = off * 30 * side;
    if (over == null) {
      over = Lay;
      bands = Band;
    }
    Kit.Move(0, -0.8f, 0);
    Kit.Lift(9 * (1 - off));
    Kit.Cloth(c0, 68, 16, over, bands);
  }
  public override void Loose(float dt) {
    if (freeAge < 0.02f) Puffs(8, 9);
    gone = true;
  }
}

// ================= the hero's cape: a chain of points that the wind and his own speed pull about =================
class Cape : Vehicle {
  // blow = a wind that only he has; over = 0..1 it lies over his head
  const int N = 10;
  readonly V[] p = new V[N], o = new V[N];
  public float seg = 1.75f, blow, over;
  bool first = true;
  double acc;
  // outside, lining
  static readonly string[][] COL = { new string[] { "#E5484D", "#A82E36" }, new string[] { "#4C8DFF", "#FFD25A" },
      new string[] { "#8A4FC4", "#FFB3C7" }, new string[] { "#23A06B", "#FFD25A" } };
  public override bool Late { get { return true; } }
  protected override float YawGoal { get { return 90; } }
  static readonly Mat GOLD = Mat.Of("#FFD25A", 2);
  public Cape(Buddy b, int look) {
    Init(b, true);
    this.look = look % 4;
    dir = 1;
    cloth = At0;
    col = Col0;
    hood = Hood;
  }
  readonly Surf cloth, hood;
  readonly Pat col;
  Mat c0, c1;
  V3 side;
  V Neck() {
    V3 p = b.Skin(0, -8.4f, -4.4f);
    return new V(p.x, p.y);
  }
  public override void Tick(float dt) {
    V a = Neck();
    float sg = seg * u * 0.74f;
    if (!first && (a - p[0]).Len > 22 * u) first = true;
    if (first) {
      first = false;
      for (int i = 0; i < N; i++) o[i] = p[i] = new V(a.x - b.dir * i * 0.1f, a.y + i * sg);
    }
    acc = Math.Min(0.1, acc + dt);
    const float h = 1 / 120f;
    V a0 = p[0];
    int n = (int)(acc / h);
    for (int q = 0; q < n; q++) {
      acc -= h;
      V at = a0 + (a - a0) * ((q + 1) / (float)n);
      float gy = Ground0() - e * 0.6f;
      for (int i = 1; i < N; i++) {
        V v = (p[i] - o[i]) * 0.972f;
        V d = p[i] - p[i - 1];
        float L = Math.Max(0.01f, d.Len), sp = (p[i] - o[i]).Len / h, fl =
            Sin(age * 15 - i * 0.95f) * (sp * 1.6f + Math.Abs(blow) * 620 * s) * (0.3f + i * 0.09f);
        V f = new V(-d.y / L * fl - b.dir * blow * (900 + 260 * Sin(age * 3.1)) * s, d.x / L * fl + 560 * s);
        o[i] = p[i];
        p[i] = p[i] + v + f * (h * h);
      }
      p[0] = at;
      for (int it = 0; it < 6; it++)
        for (int i = 1; i < N; i++) {
          V d = p[i] - p[i - 1];
          float L = Math.Max(0.01f, d.Len), k = (L - sg) / L;
          if (i == 1) p[1] = p[1] - d * k;
          else {
            p[i] = p[i] - d * (k * 0.5f);
            p[i - 1] = p[i - 1] + d * (k * 0.5f);
          }
          p[0] = at;
          if (p[i].y > gy) p[i].y = gy;
        }
    }
    x = a.x;
    y = a.y;
  }
  float Ground0() { return b.surf == "ground" || b.surf == "win" ? b.Y : b.mon.ground; }
  // across a (0..1, his right to his left), down b (0..1): it hangs from both shoulders, wider below, puffed out by the air, with folds that run down
  V3 At0(float a, float b1) {
    float q = b1 * (N - 1);
    int i = Math.Min(N - 2, (int)q);
    q -= i;
    V c = p[i] + (p[i + 1] - p[i]) * q, d = p[i + 1] - p[i];
    if (i + 2 < N) d = d * (1 - q) + (p[i + 2] - p[i + 1]) * q;
    float L = Math.Max(0.01f, d.Len);
    V3 dn = new V3(d.x / L, d.y / L, 0), nn = V3.Cross(dn, side).Unit;
    float w = a * 2 - 1, hw = Lerp(6.4f, 11.5f, (float)Math.Pow(b1, 0.7)), puff = (1.2f + 3.6f * b1) * (1 - w * w),
        fold = b1 * (1.5f * Sin(w * 7.5f + look + 0.6f * Sin(age * 2)) + 0.8f * Sin(age * 15 - b1 * 9 + w * 1.4f));
    return new V3((c.x - p[0].x) / k, (c.y - p[0].y) / k, z0) + side * (w * hw) + nn * (puff + fold);
  }
  float z0;
  Mat Col0(float a, float b1, float face) {
    bool hem = b1 > 0.95f;
    return face * inside > 0 ? (hem ? GOLD : c0) : c1;
  }
  float inside = 1;
  // over his face: a sack of cloth with folds, his hands push at it from inside
  V3 Hood(float a, float b1) {
    double A = (a - 0.5) * 6.283185;
    float r = b1 < 0.3f ? (float)Math.Sqrt(Math.Max(0, 1 - (1 - b1 / 0.3f) * (1 - b1 / 0.3f))) : 1 +
        0.14f * (b1 - 0.3f), f = 1 + 0.05f * Sin(A * 7 + look) * b1, dn = b1 < 0.3f ? -13.2f + 2.2f * (1 - r) * 1.4f
        : -13.2f + (b1 - 0.3f) * 18.5f;
    V3 q = b.Skin((float)Math.Sin(A) * 8.0f * r * f, dn * 0.7663f + (b1 > 0.9f ? 0.4f * Sin(A * 5 + age * 9) : 0),
        (float)Math.Cos(A) * 5.4f * r * f);
    return new V3((q.x - x) / k, (q.y - y) / k, q.z / k);
  }
  public override void Paint() {
    c0 = Mat.Of(COL[look][0]);
    c1 = Mat.Of(COL[look][1]);
    sx = sy = 0;
    float cs = b.YawC, sn = b.YawS;
    if (over > 0.5f) {
      inside = 1;
      Kit.Cloth(c0, 40, 14, hood, null);
      return;
    }
    side = new V3(cs, 0, -sn);
    z0 = b.Skin(0, -8.4f, -4.4f).z / k;
    inside = -1;
    Kit.Cloth(c0, 18, 20, cloth, col);
    // the collar runs round his neck to a gold clasp in front
    V3 l = b.Skin(-7.3f, -8.3f, 4.1f), r = b.Skin(7.3f, -8.3f, 4.1f), lb = b.Skin(-7.3f, -8.3f, -4.3f), rb =
        b.Skin(7.3f, -8.3f, -4.3f), g = b.Skin(0, -8.0f, 4.4f);
    Bar(c0, l, r);
    Bar(c0, l, lb);
    Bar(c0, r, rb);
    Kit.Ball(GOLD, (g.x - x) / k, (g.y - y) / k, g.z / k, 1.5f, 1.5f, 1.2f);
  }
  void Bar(Mat m, V3 a, V3 b1) {
    Kit.Tube(m, (a.x - x) / k, (a.y - y) / k, a.z / k, (b1.x - x) / k, (b1.y - y) / k, b1.z / k, 0.95f, 0.95f, null,
        8);
  }
  public override void Loose(float dt) {
    if (freeAge < 0.02f) {
      K.At(b, delegate {
        K.Dust(x, y + 8 * u, 4, s);
        for (int i = 0; i < 6; i++) {
          PFx f = K.Fx("dust", x + Rnd(-7, 7) * u, y + Rnd(0, 9) * u);
          f.px = e;
          f.vy = -30 * s;
          f.drag = 3;
          f.life = 0.45f;
        }
      });
    }
    gone = true;
  }
}
partial class Buddy {
  // a spot on his body in the world: lx = towards his left (your right when he faces you), ly = up is minus, from the
  // hips, lz = out of his front. z = how near it is to you, in pixels
  public V3 Skin(float lx, float ly, float lz) {
    float c = Cos, n = Sin;
    V p = L(lx * c + lz * n, ly);
    return new V3(p.x, p.y, (lz * c - lx * n) * u * sX);
  }
  public float YawDeg { get { return yaw.x; } }
  public float SqX { get { return sX; } }
  public float SqY { get { return sY; } }
  public float YawC { get { return Cos; } }
  public float YawS { get { return Sin; } }
  public V Hips { get { return hipPt; } }
  public void TurnTo(float deg) {
    rot.x = deg;
    rot.v = 0;
  }
}
