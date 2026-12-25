// Clawd the desktop pet: more things to ride. A jetpack, a paper plane, a magic carpet, a giant soap bubble, a pigeon, a space
// hopper, and the heap of earth that travels along when he digs. Models made of solid shapes, facing right (see Kit).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  public float RotNow { get { return rot.x; } }
}

// ================= jetpack: two tanks on his back =================
class Jet : Vehicle {
  public float thrust, want, shake;
  public bool on, cold;
  public int spits;
  double pu;
  float spin;
  public Jet(Buddy b) {
    Init(b, true);
    look = R.Next(3);
  }
  public override bool Late { get { return true; } }
  protected override bool Stuck { get { return !free; } }
  protected override float YawGoal { get { return free ? yaw.x : b.YawDeg; } }
  const float TX = -8.2f, TZ = 7.7f;
  bool own;
  void Hang() {
    V c = b.Hips;
    x = c.x;
    y = c.y;
    tilt = b.RotNow;
    dir = b.dir;
  }
  // from now on it turns around its own middle
  void Own() {
    if (own) return;
    own = true;
    V a = At(TX, -5.5f), z;
    px = TX;
    py = -5.5f;
    z = At(TX, -5.5f);
    x += a.x - z.x;
    y += a.y - z.y;
  }
  public override void Tick(float dt) {
    if (!free) Hang();
    thrust += (want - thrust) * Math.Min(1, dt * (want > thrust ? 26 : 13));
    if (thrust > 0.25f && K.tNow > pu) {
      pu = K.tNow + (free ? 0.05 : 0.075);
      for (int i = -1; i < 2; i += 2) {
        V p = At(TX, 9 + thrust * 9, i * TZ);
        K.At(b, delegate {
          PFx f = K.Fx("smoke", p.x + Rnd(-1, 1) * u, p.y);
          f.px = e;
          double a = tilt * Math.PI / 180;
          f.vx = -(float)Math.Sin(a) * 150 * s + Rnd(-22, 22) * s;
          f.vy = (float)Math.Cos(a) * 150 * s;
          f.drag = 3.4f;
          f.life = Rnd(0.35, 0.6);
        });
      }
    }
  }
  static readonly Mat[] CAP = { Mat.Of("#E5484D", 1), Mat.Of("#4C8DFF", 1), Mat.Of("#FFC23D", 1) };
  static readonly Mat WHITE = Mat.Of("#E9EDF4", 2), IRON = Mat.Of("#8C94A6", 2), DARK = Mat.Of("#43434F", 1), HIDE =
      Mat.Of("#7A4A24"), GOLD = Mat.Of("#FFD25A", 2), HOT = Mat.Glow("#FF9A4A"), DIAL = Mat.Of("#FFFDF9"), RED =
      Mat.Glow("#E5484D");
  Pat paint;
  Mat Tank(float a, float b1, float c) {
    return b1 > -1.6f && b1 < 0.6f ? CAP[look % 3] : b1 > 1.2f && b1 < 1.7f ? CAP[look % 3] : WHITE;
  }
  static readonly float[] DOME = { -9.4f, 0.2f, -8.9f, 1.4f, -7.9f, 2.4f, -6.4f, 3.0f, -5.4f, 3.15f }, HULL =
      { -5.4f, 3.0f, 3.4f, 3.0f }, TAPER = { 3.4f, 3.0f, 4.7f, 1.8f }, NOZZLE =
      { 4.7f, 1.4f, 5.6f, 1.6f, 7.6f, 2.7f };
  public override void Paint() {
    if (paint == null) paint = Tank;
    if (!own) Kit.Stretch(b.SqX, b.SqY, b.SqX);
    Mat cap = CAP[look % 3];
    float sh = shake > 0 ? 0.6f * Sin(age * 60) * shake : 0;
    for (int i = -1; i < 2; i += 2) {
      Kit.Push();
      Kit.Move(TX + sh, -4.6f, i * TZ);
      Kit.Lathe(cap, DOME, null, true, 24, true);
      Kit.Lathe(WHITE, HULL, paint, false, 24, true);
      Kit.Lathe(IRON, TAPER, null, false, 24, true);
      Kit.Lathe(DARK, NOZZLE, null, true, 20, true);
      if (thrust > 0.1f) {
        Kit.Push();
        Kit.Move(0, 7.2f, 0);
        Kit.Lathe(HOT, new float[] { 0, 2.3f, 0.2f, 2.3f }, null, false, 14);
        Kit.Pop();
      }
      Kit.Push();
      Kit.TurnY(i * 90);
      Kit.Plate(cap, -0.35f, 0.35f, 2.8f, -1.2f, 5.6f, 3.6f, 5.6f, 6, 2.8f, 3.2f);
      Kit.Pop();
      Kit.Ball(IRON, 0, -9.7f, 0, 0.9f);
      if (thrust > 0.04f) {
        Kit.Push();
        Kit.Move(0, 7.3f, 0);
        Kit.TurnZ(180);
        HotAir.Flame(3 + thrust * (15 + 3 * Sin(age * 53 + i) + 2 * Sin(age * 91)), 2.5f,
            0.8f * Sin(age * 37 + i * 2));
        Kit.Pop();
      }
      Kit.Pop();
    }
    Kit.Box(DARK, TX - 1.4f + sh, -9, -TZ, TX + 1.4f + sh, -7.4f, TZ);
    Kit.Box(DARK, TX - 1.4f + sh, -3.4f, -TZ, TX + 1.4f + sh, -1.8f, TZ);
    Kit.Box(IRON, TX - 2.4f + sh, -9.6f, -2.4f, TX + 1.6f + sh, -1.2f, 2.4f);
    Kit.Ball(DIAL, TX - 2.4f + sh, -6.6f, 0, 0.5f, 1.7f, 1.7f);
    Kit.Line(RED, TX - 3 + sh, -6.6f, 0, TX - 3 + sh, -6.6f - 1.3f * Cos(1.9 - thrust * 3),
        1.3f * Sin(1.9 - thrust * 3));
    if (!own)
      for (int i = -1; i < 2; i += 2) {
        Kit.Box(HIDE, 5.1f, -11.8f, i * 5.4f - 0.8f, 5.6f, -2.2f, i * 5.4f + 0.8f);
        Kit.Box(HIDE, -6.6f, -12.2f, i * 5.4f - 0.8f, 5.6f, -11.6f, i * 5.4f + 0.8f);
        Kit.Box(HIDE, -6.6f, -3.3f, i * 9.3f - 0.25f, 5.4f, -2, i * 9.3f + 0.25f);
      }
    else
      for (int i = -1; i < 2; i += 2)
        Kit.Path(HIDE, 2, 3, TX + 2, -9, i * 4.6f, TX + 6, -5 + Sin(age * 14 + i), i * 5, TX + 5 + 2 * Sin(age * 11),
            0, i * 5.4f, TX + 8 + 2 * Sin(age * 9 + i), 4, i * 5);
    if (!own) {
      Kit.Box(HIDE, 5.1f, -3.3f, -9.3f, 5.6f, -2, 9.3f);
      Kit.Box(GOLD, 5.5f, -3.7f, -1.5f, 6.1f, -1.6f, 1.5f);
    }
  }
  // alone it goes wild: zigzags up and ends as a little firework. Cold: it just falls
  public override void Loose(float dt) {
    Own();
    if (cold) {
      want = 0;
      vy += 1500 * s * dt;
      y += vy * dt;
      x += vx * dt;
      spin += dt * 200 * dir;
      tilt = spin;
      if (y > mon.ground - 6 * e) {
        Puffs(9, 8);
        K.At(b, delegate { K.Spark(x, y, 4); });
        gone = true;
      }
      return;
    }
    if (freeAge < dt * 1.5f) {
      spin = tilt;
      vy = -240 * s;
    }
    want = 1;
    spin += Sin(freeAge * 5.5f + look) * 330 * dt;
    spin *= 1 - dt * 0.7f;
    double a = spin * Math.PI / 180;
    vx += ((float)Math.Sin(a) * 620 * s - vx) * dt * 4;
    vy += (-(float)Math.Cos(a) * 620 * s - vy) * dt * 4;
    x += vx * dt;
    y += vy * dt;
    tilt = spin;
    if (y > mon.ground - 10 * u) {
      y = mon.ground - 10 * u;
      vy = -200 * s;
    }
    if (freeAge > 1.9f || y < mon.scr.Top + 12 * u) {
      K.At(b, delegate {
        for (int i = 0; i < 26; i++) {
          double q = i * 6.283 / 13;
          float sp = (i % 2 == 0 ? 170 : 90) * s;
          PFx f = K.Fx("spark", x, y);
          f.px = e;
          f.vx = (float)Math.Cos(q) * sp;
          f.vy = (float)Math.Sin(q) * sp;
          f.g = 110 * s;
          f.drag = 1.6f;
          f.life = Rnd(0.6, 1.0);
          f.col = Ink.H(i % 3 == 0 ? "#FFD25A" : i % 3 == 1 ? "#FF6A3D" : "#8CE0FF");
        }
      });
      gone = true;
    }
  }
}

// ================= a paper plane, folded from one big sheet =================
class Dart : Vehicle {
  // fold: 0 flat sheet, 1 and 2 on the way, 3 = done; v, g = speed and climbing angle
  public float fold = 3, crumple, v, g, quiver;
  public const float SX = -5, SY = -9;
  public Dart(Buddy b) {
    Init(b, true);
    py = -8;
    pitch = 15;
    view = 72;
    sx = SX;
    sy = SY;
  }
  float fs = -1;
  public override float ShadowW { get { return fold < 2.5f ? 0 : 15; } }
  static readonly Mat PAPER = Mat.Of("#FFFFFF"), UNDER = Mat.Of("#C9D6EC"), RULE = Mat.Glow("#DCE8FB"), MARGIN =
      Mat.Glow("#F6B9C3"), CREASE = Mat.Glow("#A9BAD8");
  static readonly Pat SIDES = delegate(float a, float b, float c) { return c > 0 ? PAPER : UNDER; }, SIDES2 =
      delegate(float a, float b, float c) { return c > 0 ? UNDER : PAPER; };
  // half a sheet as a four-cornered piece, folded in three steps: the front corners in, again, then up into a plane. s = which half
  static readonly float[][] STEP = { new float[] { 21, -0.4f, 0, 21, -0.4f, 15, -21, -0.4f, 15, -21, -0.4f, 0 },
      new float[] { 21, -0.5f, 0, 6, -1.2f, 15, -21, -0.5f, 15, -21, -0.4f, 0 },
      new float[] { 23, -0.8f, 0, -13, -2.4f, 9.5f, -21, -1.2f, 9, -21, -0.4f, 0 },
      new float[] { 25, -8, 0, -22, -13.6f, 18, -17, -8.8f, 0.8f, -17, -8.8f, 0.8f } };
  float[] Half(float f, int s0) {
    int i = Math.Max(0, Math.Min(2, (int)f));
    float q = Buddy.Ease(f - i);
    float[] a = STEP[i], b0 = STEP[i + 1], o = new float[12];
    for (int j = 0; j < 12; j++) o[j] = Lerp(a[j], b0[j], q) * (j % 3 == 2 ? s0 : 1);
    if (q > 0 && q < 1) o[4] -= 7 * Sin(q * 3.14159);
    return o;
  }
  public override void Tick(float dt) {
    if (fs < 0) fs = fold;
    fs += Cl(fold - fs, -dt * 7, dt * 7);
  }
  public override void Paint() {
    float q = quiver > 0 ? Sin(age * 70) * quiver : 0, f = Cl(fs, 0, 3), keel = Cl(f - 2, 0, 1);
    Kit.Move(0, -9 * Sin(pitch * 0.01745f) * (1 - keel), 0);
    if (quiver > 0) Kit.TurnZ(q * 2);
    for (int s0 = -1; s0 < 2; s0 += 2) {
      float[] h = Half(f, s0);
      if (crumple > 0) {
        h[0] -= 13 * crumple;
        h[1] -= 1;
      }
      Kit.Flap(PAPER, s0 > 0 ? SIDES : SIDES2, h);
      if (keel > 0)
        Kit.Flap(UNDER, h[0], h[1], h[2], Lerp(-21, -17, keel), h[10], 0.7f * s0, Lerp(-21, -12, keel), -0.4f, 0);
      // the corner that comes over
      if (f > 0 && f < 2) {
        float g = Math.Min(1, f), ph = g * 3.14159f, cz = Cos(ph), up = Sin(ph);
        if (f <= 1)
          Kit.Flap(UNDER, 21, -0.6f, 0, 6, -1.4f, 15 * s0, 13.5f + 7.5f * cz, -0.8f - 10.6f * up,
              (7.5f + 7.5f * cz) * s0);
        else Kit.Flap(UNDER, h[0], h[1] - 0.3f, 0, h[3], h[4] - 0.3f, h[5], Lerp(6, -8, f - 1), -1.4f, 0.4f * s0);
      }
      // it is a page from a school book: thin blue lines, one red one, the crease in the middle
      Kit.join = true;
      if (f < 2.4f)
        for (int i = 1; i < 4; i++) {
          float a = i * 0.25f;
          Kit.Line(RULE, Lerp(h[0], h[9], a), Lerp(h[1], h[10], a) - 0.2f, Lerp(h[2], h[11], a), Lerp(h[3], h[6], a),
              Lerp(h[4], h[7], a) - 0.2f, Lerp(h[5], h[8], a), 1, 3, 0.3f);
        }
      if (s0 < 0 && f < 2.4f)
        Kit.Line(MARGIN, Lerp(h[0], h[3], 0.55f), Lerp(h[1], h[4], 0.55f) - 0.2f, Lerp(h[2], h[5], 0.55f),
            Lerp(h[9], h[6], 0.55f), Lerp(h[10], h[7], 0.55f) - 0.2f, Lerp(h[11], h[8], 0.55f), 1, 3, 0.35f);
      if (s0 > 0) Kit.Line(CREASE, h[0], h[1] - 0.2f, h[2], h[9], h[10] - 0.2f, 0, 1, 3, f < 2.4f ? 0.4f : 1.6f);
      Kit.join = false;
    }
    if (crumple > 0)
      for (int i = 0; i < 6; i++) {
        float X = 25 - 13 * crumple - 1 + i * 1.7f, Y = -9 + (i % 2 == 0 ? -1.8f : 1.6f);
        Kit.Flap(i % 2 == 0 ? PAPER : UNDER, X, Y, -2.4f, X + 1.9f, Y + (i % 2 == 0 ? 3.4f : -3.4f), -2, X + 1.9f,
            Y + (i % 2 == 0 ? 3.4f : -3.4f), 2, X, Y, 2.4f);
      }
  }
  // speed becomes height, height becomes speed
  public void Glide(float dt, float hold) {
    int n = Math.Max(1, (int)Math.Ceiling(dt / 0.005f));
    float h = dt / n, G = 640 * s, vt = 330 * s;
    for (int i = 0; i < n; i++) {
      float r = Math.Max(0.12f, v / vt);
      v += (-G * Sin(g) - 0.11f * G * r * r) * h;
      if (v < 20 * s) v = 20 * s;
      g += Cl(G / vt * (r - (float)Math.Cos(g) / r) * 0.8f + hold, -5.5f, 5.5f) * h;
      x += dir * v * (float)Math.Cos(g) * h;
      y -= v * Sin(g) * h;
      if (g > 1.62f) {
        g = 3.14159f - g;
        dir = -dir;
      }
      if (g < -1.5f) g = -1.5f;
    }
    tilt = -g * 57.3f * dir;
  }
  public override void Loose(float dt) {
    if (fold < 2.9f || y > mon.ground - 12 * u && Math.Abs(v) < 60 * s) {
      if (freeAge < 0.02f) Puffs(7, 8);
      gone = true;
      return;
    }
    if (v < 60 * s) v = 60 * s;
    Glide(dt, 0);
    if (y > mon.ground - 2 * u || x < mon.scr.Left - 40 * u || x > mon.scr.Right + 40 * u) {
      Puffs(6, 7);
      gone = true;
    }
  }
}

// ================= a flying carpet with a will of its own =================
class Carpet : Vehicle {
  // rear = the front lifts like a head; rolled 0..1 from the front end
  public float wave = 1, rear, tailUp, rolled, nod, wag, wrap, twist;
  public int turnR = 1;
  public const float L = 46;
  public Carpet(Buddy b) {
    Init(b, true);
    look = R.Next(3);
    py = -4;
    pitch = 28;
    view = 90;
    rug = At0;
    pat = Woven;
    roll = Rolled;
    shell = Around;
  }
  readonly Surf rug, shell;
  readonly Pat pat, roll;
  public override float ShadowW { get { return 18; } }
  public float Yat(float t) {
    float a = t > 0.1f ? (t - 0.1f) : 0, z = t < -0.3f ? -0.3f - t : 0;
    return -4 + wave * 1.7f * Sin(age * 6.2f - t * 3.4f) * (0.45f +
        0.55f * Math.Abs(t)) - rear * a * a * 26 - tailUp * z * z * 34 + nod * a * 5;
  }
  static readonly string[][] COL = { new string[] { "#B8323A", "#FFD25A", "#2A5BC4", "#7E1F28", "#FFF4D6" },
      new string[] { "#5B3FA6", "#FFD25A", "#E0567F", "#3B2873", "#FFF4D6" },
      new string[] { "#1F7A6B", "#FFD25A", "#D9483B", "#13514A", "#FFF4D6" } };
  Mat c0, gold, c2, dk, cr;
  float x1;
  const float W = 11.5f;
  V3 At0(float a, float b1) {
    float X = Lerp(-L / 2, x1, a), w = b1 * 2 - 1;
    return new V3(X, Yat(X / (L / 2)) + 0.5f * wave * Sin(age * 5 + X * 0.2f) * w, w * W);
  }
  // the weave, as big as his pixels (across it is seen from the side, so everything is wider that way): a gold hem, a dark band
  // with cream knots, and in the field one big star with a small one on each side. m = along, j = across, in units
  Mat Knot(float m, float j) {
    float aj = Math.Abs(j), am = Math.Min(m, L - m);
    if (aj > W - 2.1f || am < 1.2f) return gold;
    if (aj > W - 4.5f || am < 3.6f) {
      float q = (aj > W - 4.5f ? m : j * 0.5f + 40) / 4;
      q -= (float)Math.Floor(q);
      return q < 0.3f ? cr : dk;
    }
    if (am < 4.8f) return gold;
    float x0 = Math.Abs(m - L / 2), d = x0 / 9.5f + aj / 7.6f;
    if (d < 0.22f) return cr;
    if (d < 0.5f) return c2;
    if (d < 0.74f) return gold;
    if (d < 1) return cr;
    x0 = Math.Abs(x0 - 13.6f);
    d = x0 / 3.6f + aj / 5.4f;
    return d < 0.45f ? cr : d < 1 ? c2 : c0;
  }
  Mat Woven(float a, float b1, float face) { return face < 0 ? dk : Knot(a * (x1 + L / 2), (b1 * 2 - 1) * W); }
  Mat Wound(float a, float b1, float f) {
    if (f < 0) return dk;
    float j = Math.Abs(b1 * 13.2f - 6.6f), m = a * 60;
    if (j > 5.5f) return gold;
    if (j > 4.4f) {
      m = m / 4;
      m -= (float)Math.Floor(m);
      return m < 0.3f ? cr : dk;
    }
    m = Math.Abs((m + 7.5f) % 15 - 7.5f);
    float d = m / 5.6f + j / 4.2f;
    return d < 0.25f ? cr : d < 0.62f ? c2 : d < 1 ? gold : c0;
  }
  Mat Rolled(float a, float b1, float c) { return Knot(L * (1 - rolled) + a * 9 + 3, b1 - W); }
  V3 Around(float a, float b1) {
    double A = (a - 0.5) * 6.283185 + twist * 0.0174533 * 3;
    return new V3((float)Math.Sin(A) * 11.2f, -13.2f * (1 - b1) - 0.3f, (float)Math.Cos(A) * 8.6f);
  }
  void Fringe(float X, float d) {
    float Y = Yat(X / (L / 2));
    for (int i = 0; i <= 12; i++) {
      float z = -W + 0.5f + i * (2 * W - 1) / 12, sw = Sin(age * 8 + i * 0.8f) * 0.7f;
      Kit.Line(gold, X, Y, z, X + d * 2.8f, Y + 0.4f + sw, z + 0.3f * sw, 1, i % 2 == 0 ? 3 : 2);
    }
  }
  public override void Paint() {
    string[] k0 = COL[look % 3];
    c0 = Mat.Of(k0[0]);
    gold = Mat.Of(k0[1]);
    c2 = Mat.Of(k0[2]);
    dk = Mat.Of(k0[3]);
    cr = Mat.Of(k0[4]);
    x1 = L / 2 - rolled * (L - 5);
    Kit.Move(0, -W * Sin(pitch * 0.01745f) + 3.4f, 0);
    // wrapped round him up to the eyes; what is left of it lies on the floor to one side
    if (wrap > 0) {
      Kit.Move(0, -2.5f, 0);
      Kit.Cloth(c0, 44, 10, shell, Wound);
      float rest = (1 - wrap) * L;
      if (rest > 2)
        Kit.Cloth(c0, 24, 6, delegate(float a, float b1) {
          return new V3(-9 - a * rest, -0.6f - 0.3f * Sin(a * 9), (b1 * 2 - 1) * W * 0.6f);
        }, delegate(float a, float b1, float f) { return f > 0 ? dk : Knot(a * rest, (b1 * 2 - 1) * W); });
      return;
    }
    if (x1 > -L / 2 + 1) {
      Kit.Cloth(c0, 46, 10, rug, pat);
      for (int i = 0; i < 23; i++) {
        float a = Lerp(-L / 2, x1, i / 23f), z = Lerp(-L / 2, x1, (i + 1) / 23f);
        Kit.join = i > 0;
        Kit.Line(dk, a, Yat(a / (L / 2)) + 0.7f, W, z, Yat(z / (L / 2)) + 0.7f, W, 1, 2);
      }
      Kit.join = false;
      Fringe(-L / 2, -1);
    }
    if (rolled < 0.02f) Fringe(L / 2, 1);
    else {
      float q = 2.2f + 3.0f * rolled, yy = Yat(x1 / (L / 2)) - q + 0.6f;
      Kit.Tube(c0, x1 + 0.6f, yy, -W, x1 + 0.6f, yy, W, q, q, roll, 24);
      for (int e0 = -1; e0 < 2; e0 += 2) {
        float pr = 0.3f, a0 = 0;
        Kit.join = false;
        for (int i = 1; i <= 26; i++) {
          float a = i * 0.62f, r0 = q * i / 27f;
          Kit.Line(i % 2 == 0 ? gold : dk, x1 + 0.6f + pr * Cos(a0), yy + pr * Sin(a0), e0 * (W + 0.15f), x1 + 0.6f +
              r0 * Cos(a), yy + r0 * Sin(a), e0 * (W + 0.15f), 1, 3);
          Kit.join = true;
          pr = r0;
          a0 = a;
        }
        Kit.join = false;
      }
    }
  }
  public void Fly(float gx, float gy, float dt, float top) {
    float wx = Cl((gx - x) * 1.1f, -top, top), wy = Cl((gy - y) * 1.5f, -200 * s, 200 * s) + 16 * s * Sin(age * 2.1f);
    vx += Cl((wx - vx) * 2.0f, -420 * s, 420 * s) * dt;
    vy += (wy - vy) * Math.Min(1, dt * 3.2f);
    x += vx * dt;
    y += vy * dt;
    wave += (1 + 0.8f * Math.Abs(vx) / (300 * s) - wave) * Math.Min(1, dt * 3);
    tilt = Cl(vy / s * 0.055f * Math.Sign(vx == 0 ? 1 : vx), -16, 16);
    if (Math.Abs(vx) > 40 * s) dir = vx > 0 ? 1 : -1;
  }
  public override void Loose(float dt) {
    if (freeAge < 0.01f && (rolled > 0.3f || wrap > 0 || y > mon.ground - 3 * u && Math.Abs(vx) < 5)) {
      Puffs(8, 9);
      gone = true;
      return;
    }
    wave = 1.7f;
    vy += (-330 * s - vy) * dt * 1.6f;
    vx += (dir * 460 * s - vx) * dt * 1.8f;
    x += vx * dt;
    y += vy * dt;
    tilt = -20 * dir;
    if (y < mon.scr.Top - 20 * u || x < mon.scr.Left - 30 * u || x > mon.scr.Right + 30 * u) gone = true;
  }
}

// ================= a soap bubble big enough for him =================
class Soap : Vehicle {
  public float r = 18, wob, wobV, poke, pokeA, spin;
  public Soap(Buddy b) {
    Init(b, true);
    py = -18;
  }
  public override float ShadowW { get { return r * 0.6f; } }
  public override void Tick(float dt) {
    int n = Math.Max(1, (int)Math.Ceiling(dt / 0.01f));
    float h = dt / n;
    for (int i = 0; i < n; i++) {
      wobV += (-wob * 210 - wobV * 3.2f) * h;
      wob += wobV * h;
    }
  }
  protected override float YawGoal { get { return 90; } }
  static readonly int[] HUES = { 0x7FD8FF, 0xA9F0E2, 0xE9F7B0, 0xFFE0A3, 0xFFB4C9, 0xD9A8FF, 0x9FB4FF };
  static int Hue(float h) {
    h = (h % 1 + 1) % 1 * HUES.Length;
    int i = (int)h % HUES.Length, a = HUES[i], b = HUES[(i + 1) % HUES.Length];
    float q = (float)Math.Floor((h - (int)h) * 4) / 4;
    return (int)((a >> 16 & 255) + ((b >> 16 & 255) - (a >> 16 & 255)) * q) << 16 | (int)((a >> 8 & 255) +
        ((b >> 8 & 255) - (a >> 8 & 255)) * q) << 8 | (int)((a & 255) + ((b & 255) - (a & 255)) * q);
  }
  // a film as thin as nothing: clear in the middle, rainbow bands that crawl along the rim, two windows mirrored in it
  public override void Paint() {
    float k0 = Kit.K, bre = wob + 0.018f * Sin(age * 2.6f), rx = r * (1 + bre) * k0, ry = r * (1 - bre) * k0, cy =
        -18 * k0;
    int m = (int)Math.Ceiling(Math.Max(rx, ry) + (poke > 0 ? poke * k0 : 0)) + 1;
    for (int j = -m; j <= m; j++)
      for (int i = -m; i <= m; i++) {
        float X = (i + 0.5f) / rx, Y = (j + 0.5f) / ry, d = (float)Math.Sqrt(X * X + Y * Y), a = 0, px1 =
            1 / Math.Min(rx, ry);
        if (poke > 0.05f || d > 0.4f) a = (float)Math.Atan2(Y, X);
        if (poke > 0.05f) {
          float q = (float)Math.IEEERemainder(a - pokeA, 6.28319);
          d /= 1 + poke / r * (float)Math.Exp(-q * q * 14);
        }
        if (d >= 1) continue;
        float ed = 1 - (float)Math.Sqrt(1 - d * d);
        int Yp = (int)Math.Floor(cy) + j;
        float h = a / 6.28319f * 2 + ed * 1.7f + 0.07f * Sin(Y * 5 + age * 1.3f) + age * 0.07f + spin * 0.2f;
        Kit.Film(i, Yp, -1, 0xDDF4FF, 0.07f);
        if (d > 1 - 1.25f * px1) Kit.Film(i, Yp, 1, Hue(h), 0.95f);
        else if (ed > 0.10f) Kit.Film(i, Yp, 1, Hue(h), 0.06f + 0.62f * ed * ed + (d > 1 - 2.6f * px1 ? 0.18f : 0));
        if (d < 0.9f) {
          float wx = X + 0.46f - Y * 0.12f, wy = Y + 0.50f + X * 0.12f;
          if (Math.Abs(wx) < 0.17f && Math.Abs(wy) < 0.18f && Math.Abs(wx) > 0.6f * px1 && Math.Abs(wy) > 0.6f * px1)
            Kit.Film(i, Yp, 1, 0xFFFFFF, 0.82f);
          wx = X - 0.52f;
          wy = Y - 0.52f;
          if (Math.Abs(wx - wy) < 0.13f && Math.Abs(wx + wy) < 0.10f) Kit.Film(i, Yp, 1, 0xFFFFFF, 0.5f);
        }
      }
  }
  public V Mid { get { return At(0, -18); } }
  public void Pop() {
    V c = Mid;
    float R0 = r * k;
    K.At(b, delegate {
      PFx o = K.Fx("ring", c.x, c.y);
      o.life = 0.22f;
      o.size = R0 / (26 * s);
      o.col = Color.FromArgb(200, 240, 255);
      for (int i = 0; i < 16; i++) {
        double a = i * 6.283 / 16;
        PFx f = K.Fx("drop", c.x + (float)Math.Cos(a) * R0, c.y + (float)Math.Sin(a) * R0);
        f.px = e;
        f.vx = (float)Math.Cos(a) * 90 * s;
        f.vy = (float)Math.Sin(a) * 90 * s;
        f.g = 420 * s;
        f.life = 0.5f;
        f.floor = b.mon.ground;
      }
      for (int i = 0; i < 4; i++) {
        PFx f = K.Fx("bubble", c.x + Rnd(-9, 9) * u, c.y + Rnd(-8, 8) * u);
        f.px = e;
        f.vy = -Rnd(20, 60) * s;
        f.vx = Rnd(-30, 30) * s;
        f.life = Rnd(0.9, 1.7);
      }
    });
    End();
  }
  public override void Loose(float dt) {
    if (r < 7) {
      gone = true;
      return;
    }
    if (K.Hidden) {
      gone = true;
      return;
    }
    Pop();
  }
}

// ================= a town pigeon =================
class Pigeon : Vehicle {
  // open 0..1: the wings, ph: where the beat is
  public float open, ph, flap, bob, peck, look2, walk, stretch, puffed;
  public bool fly;
  public const float SX = -2, SY = -16;
  public Pigeon(Buddy b) {
    Init(b, true);
    px = -2;
    py = -12;
    pitch = 8;
    view = 74;
    sx = SX;
    sy = SY;
    wing = WingAt;
    feathers = Feathers;
    tailF = TailAt;
  }
  public override float ShadowW { get { return 13; } }
  public override void Tick(float dt) {
    if (fly) {
      open += (1 - open) * Math.Min(1, dt * 12);
      ph += dt * flap;
    } else { open += (0 - open) * Math.Min(1, dt * 9); }
  }
  static readonly Mat GREY = Mat.Of("#A6AFC2"), PALE = Mat.Of("#CBD2DF"), SLATE = Mat.Of("#7C869C"), NIGHT =
      Mat.Of("#3F4250"), GREEN = Mat.Of("#35A587", 1), PLUM = Mat.Of("#9A66C4", 1), ROSE = Mat.Of("#B9A3C4"), PINK =
      Mat.Of("#EE6E88"), WHITE = Mat.Of("#FFFFFF"), AMBER = Mat.Glow("#FF8A2B"), INK = Mat.Glow("#1B1B22"), SPARK =
      Mat.Glow("#FFFFFF");
  // which wing is being drawn, where it is in its beat, how fast it goes down
  readonly Surf wing, tailF;
  readonly Pat feathers;
  int ws;
  float wu, wd;
  static readonly Pat COAT = delegate(float a, float b, float c) { return b > 0.42f ? PALE : GREY; }, NECK =
      delegate(float a, float b, float c) {
        float q = a * 9 + b * 0.75f;
        q -= (float)Math.Floor(q / 3) * 3;
        return q < 1.2f ? GREEN : q < 2 ? PLUM : SLATE;
      };
  static readonly Pat FOLDED = delegate(float a, float b, float c) {
    float q = a + 0.3f * b;
    if (q > -0.62f && q < -0.48f || q > -0.26f && q < -0.12f) return NIGHT;
    if (a < -0.72f) return SLATE;
    float s0 = a * 7 + (Math.Floor(b * 5) % 2 == 0 ? 0.5f : 0);
    s0 -= (float)Math.Floor(s0);
    return b > -0.35f && s0 < 0.13f ? GREY : PALE;
  };
  static readonly Pat TAIL = delegate(float a, float b, float c) {
    float q = b * 7;
    q -= (float)Math.Floor(q);
    return a > 0.93f ? PALE : a > 0.72f ? NIGHT : q < 0.12f ? GREY : SLATE;
  };
  V3 TailAt(float a, float b1) {
    float w = b1 * 2 - 1;
    return new V3(-10 - 16 * a + 1.5f * w * w * a, -11.5f + a * (5.2f - 3.5f * open) - 1.4f * (1 - w * w) * a,
        w * (2.8f + a * (1.8f + 6.5f * open)));
  }
  // a = from the front edge to the back, b1 = from the shoulder to the tip. The tip comes after the shoulder
  V3 WingAt(float a, float b1) {
    double A = 0.95 * wu + 0.55 * b1 * wd;
    float r0 = 3.6f + 25 * b1 * open, y1 = -15.5f - (float)Math.Sin(A) * 25 * b1 * open, z1 =
        r0 * (0.35f + 0.65f * (float)Math.Cos(A)), ch = Lerp(13.5f, 7.5f, b1), x0 = 4.5f - 1.5f * b1 - 9 * b1 * b1;
    return new V3(x0 - a * ch, y1 + 1.6f * a * a + (float)Math.Sin(a * 3.14159) * -1.2f, ws * z1);
  }
  static Mat Feathers(float a, float b1, float face) {
    float q = b1 * 8;
    q -= (float)Math.Floor(q);
    if (b1 > 0.62f && a > 0.45f && q > 0.80f - 0.12f * b1) return null;
    if (a > 0.80f || b1 > 0.94f) return NIGHT;
    if (a > 0.42f && a < 0.53f || a > 0.62f && a < 0.71f && b1 < 0.75f) return b1 < 0.66f ? NIGHT : SLATE;
    if (a > 0.53f && q < 0.12f) return SLATE;
    return b1 > 0.7f ? SLATE : face > 0 ? PALE : GREY;
  }
  static void Leg(float x, float z, float lift, float fwd) {
    Kit.Tube(PINK, x, -7, z, x + fwd * 0.6f, -4, z, 0.75f, 0.6f, null, 8);
    Kit.Tube(PINK, x + fwd * 0.6f, -4, z, x + fwd, -0.7f - lift, z, 0.6f, 0.6f, null, 8);
    for (int i = -1; i < 2; i++)
      Kit.Line(PINK, x + fwd, -0.6f - lift, z, x + fwd + 3.2f, -0.5f - lift, z + i * 1.5f, 1, 3);
    Kit.Line(PINK, x + fwd, -0.6f - lift, z, x + fwd - 1.8f, -0.5f - lift, z, 1, 2);
  }
  public override void Paint() {
    Kit.Move(0, -3.4f * Sin(pitch * 0.01745f), 0);
    float hb = bob;
    wu = Sin(ph);
    wd = Cos(ph) * -0.9f;
    if (fly && open > 0.5f)
      for (int i = -1; i < 2; i += 2) {
        Kit.Tube(PINK, -3, -6.6f, i * 2.4f, -8.5f, -4.4f, i * 2.4f, 0.75f, 0.55f, null, 8);
        Kit.Line(PINK, -8.5f, -4.4f, i * 2.4f, -11, -3.8f, i * 2.9f, 1, 3);
        Kit.Line(PINK, -8.5f, -4.4f, i * 2.4f, -11, -4.6f, i * 1.9f, 1, 2);
      }
    else {
      Leg(-1, 2.6f, Math.Max(0, Cos(walk)) * 2, Sin(walk) * 3);
      Leg(-1, -2.6f, Math.Max(0, -Cos(walk)) * 2, -Sin(walk) * 3);
    }
    Kit.Cloth(SLATE, 10, 14, tailF, TAIL);
    Kit.Ball(GREY, -2, -11.6f, 0, 12.8f + puffed, 6.6f + puffed, 6.4f + puffed, COAT);
    Kit.Ball(ROSE, 5, -11.6f, 0, 7.4f + puffed, 6.5f + puffed, 6.0f + puffed);
    // neck and head: bob while it walks, go down to the floor when it pecks
    float hx = 11 + hb + peck * 4 + stretch * 2, hy = -24 - stretch * 4 + peck * 19, mx = Lerp(6.5f, hx, 0.45f) +
        0.8f, my = Lerp(-13.5f, hy, 0.5f);
    Kit.Tube(SLATE, 5.5f, -12.5f, 0, mx, my, 0, 5.0f, 3.9f, NECK, 18);
    Kit.join = true;
    Kit.Tube(SLATE, mx, my, 0, hx - 0.4f, hy + 0.6f, 0, 3.9f, 3.4f, NECK, 18);
    Kit.Ball(SLATE, mx, my, 0, 3.9f);
    Kit.join = false;
    Kit.Ball(SLATE, hx, hy, 0, 4.4f, 4.0f, 3.7f);
    Kit.Tube(NIGHT, hx + 3.4f, hy + 0.6f, 0, hx + 8.2f, hy + 2.0f, 0, 1.35f, 0.35f, null, 10);
    Kit.Ball(WHITE, hx + 4.0f, hy - 0.5f, 0, 1.5f, 0.95f, 1.5f);
    bool shut = age * 0.41f % 1 < 0.045f;
    for (int i = -1; i < 2; i += 2) {
      Kit.Ball(AMBER, hx + 1.1f, hy - 0.7f, i * 3.1f, 1.35f, shut ? 0.35f : 1.35f, 0.75f);
      if (!shut) {
        Kit.Ball(INK, hx + 1.2f + look2 * 0.4f, hy - 0.7f, i * 3.7f, 0.75f, 0.8f, 0.4f);
        Kit.Dot(SPARK, hx + 0.8f, hy - 1.2f, i * 4.1f);
      }
    }
    // folded: tucked along the sides. Open: beating
    if (open > 0.3f) for (ws = -1; ws < 2; ws += 2) Kit.Cloth(PALE, 9, 24, wing, feathers);
    else
      for (int i = -1; i < 2; i += 2) {
        Kit.Ball(NIGHT, -15.5f, -10.2f, i * 3.6f, 7.5f, 1.6f, 1.1f);
        Kit.Ball(PALE, -4.2f, -12.6f, i * 4.7f, 11, 5.0f, 2.5f, FOLDED);
      }
  }
  // every beat gives a push up, between them it sinks a little
  public void Fly(float gx, float gy, float dt, float top) {
    float need = Cl((y - gy) / (30 * u), -0.6f, 1);
    flap = 13 + 9 * Math.Max(0, need) + (Math.Abs(vx) < 60 * s ? 6 : 0);
    float beat = Math.Max(0, -(float)Math.Cos(ph));
    vy += (430 * s - beat * (950 + 620 * need) * s) * dt;
    vy *= 1 - 1.7f * dt;
    float want = Cl((gx - x) * 1.1f, -top, top);
    vx += (want - vx) * Math.Min(1, dt * 2.4f);
    vy += (Cl((gy - y) * 2.2f, -240 * s, 190 * s) - vy) * Math.Min(1, dt * 3.4f);
    x += vx * dt;
    y += vy * dt;
    if (Math.Abs(vx) > 30 * s) dir = vx > 0 ? 1 : -1;
    tilt = Cl(vy / s * 0.05f * dir - (Math.Abs(vx) < 50 * s ? 12 : 0) * dir, -22, 22);
  }
  public override void Loose(float dt) {
    if (freeAge < 0.01f) { vy = -120 * s; }
    fly = true;
    flap = 21;
    stretch = 0;
    peck = 0;
    vy += (-300 * s - vy) * dt * 2.2f;
    vx += (dir * 380 * s - vx) * dt * 1.8f;
    x += vx * dt;
    y += vy * dt;
    tilt = -14 * dir;
    if (y < mon.scr.Top - 30 * u || x < mon.scr.Left - 40 * u || x > mon.scr.Right + 40 * u) gone = true;
  }
}

// ================= a space hopper: a big rubber ball with two ears to hold on to =================
class Hopper : Vehicle {
  // roam: nobody holds it, it bounces and rolls until the floor has stopped it
  public float sq, sqV, face, flat, roll;
  public bool roam;
  public const float R0 = 12;
  public static readonly string[] COL = { "#FF7043", "#3DBA70", "#4C8DFF", "#FF6FA3" };
  public Hopper(Buddy b) {
    Init(b, true);
    look = 1 + R.Next(3);
    py = -12;
    view = 46;
    pitch = 6;
    face0 = Skin0;
  }
  readonly Pat face0;
  Mat c0;
  static readonly Mat INK = Mat.Glow("#1B1B22"), WHITE = Mat.Glow("#FFFFFF"), TONGUE = Mat.Of("#FF8FA8");
  // the silly face in front
  Mat Skin0(float a, float b1, float c) {
    if (a > 0.1f) {
      float ex1 = Math.Abs(c) - 0.36f, ey1 = b1 + 0.20f;
      float q = ex1 * ex1 / 0.021f + ey1 * ey1 / 0.052f;
      if (q < 1) {
        float gx = c - (c > 0 ? 0.30f : -0.42f), gy = b1 + 0.29f;
        return gx * gx + gy * gy < 0.0042f ? WHITE : INK;
      }
      float mw = c * c, my = 0.42f - mw * 1.25f;
      if (Math.Abs(c) < 0.45f && Math.Abs(b1 - my) < 0.045f) return INK;
      if (Math.Abs(c) < 0.17f && b1 > my && b1 < my + 0.20f - mw * 3.4f) return TONGUE;
    }
    return c0;
  }
  public override float ShadowW { get { return 10; } }
  public override void Tick(float dt) {
    int n = Math.Max(1, (int)Math.Ceiling(dt / 0.008f));
    float h = dt / n;
    for (int i = 0; i < n; i++) {
      sqV += (-sq * 420 - sqV * 9) * h;
      sq += sqV * h;
    }
    sq = Cl(sq, -0.5f, 0.35f);
    if (roam && !free) {
      n = Math.Max(1, (int)Math.Ceiling(dt / 0.009f));
      for (int i = 0; i < n; i++) Roll(dt / n);
    }
  }
  // only its own weight, the floor, the two sides of the screen, and whoever stands in its way
  void Roll(float dt) {
    float fl = float.IsNaN(landY) ? mon.ground : landY, R1 = R0 * k, lo = mon.work.Left + R1, hi =
        mon.work.Right - R1;
    vy += 1500 * s * dt;
    y += vy * dt;
    x += vx * dt;
    if (x < lo && vx < 0) {
      x = lo;
      vx = -vx * 0.7f;
      sqV -= 3;
    }
    if (x > hi && vx > 0) {
      x = hi;
      vx = -vx * 0.7f;
      sqV -= 3;
    }
    Buddy o = b == K.A ? K.B : K.A;
    if (o.Out && !o.away && o.mon == mon && o.surf == "ground") {
      float dx = o.X - x, near = R1 + 6 * o.u;
      if (Math.Abs(dx) < near && dx * vx > 0 && y > o.TopY) {
        x = o.X - Math.Sign(dx) * near;
        vx = -vx * 0.5f;
        sqV -= 4;
        o.Jolt(-4, -8);
      }
    }
    if (y < fl) return;
    y = fl;
    if (vy > 90 * s) {
      vy = -vy * 0.72f;
      sqV -= 5;
      vx *= 0.93f;
      return;
    }
    vy = 0;
    vx *= Math.Max(0, 1 - 1.5f * dt);
    roll += vx / s * dt * 0.085f;
    if (Math.Abs(vx) < 7 * s) {
      vx = 0;
      roam = false;
    }
  }
  // where he sits
  public float Top { get { return -2 * R0 * (1 + sq) * (1 - flat * 0.82f); } }
  static Mat Rib(float a, float b1, float c) {
    float q = b1 / 1.5f;
    q -= (float)Math.Floor(q);
    return q < 0.35f ? ribD : rib;
  }
  static Mat rib, ribD;
  static readonly Pat RIB = Rib;
  public override void Paint() {
    c0 = Mat.Of(COL[look % 4], 1);
    rib = c0;
    ribD = Mat.Dim(c0);
    float ry = R0 * (1 + sq) * (1 - flat * 0.82f), rx = R0 * (1 - sq * 0.75f) * (1 + flat * 0.35f), cy = -ry, ty =
        cy - ry;
    Kit.Ball(c0, 0, cy, 0, rx, ry, rx, flat < 0.4f ? face0 : null);
    for (int i = -1; i < 2; i += 2) {
      float w = 1.6f * Sin(age * 13 + i) * Math.Min(1, Math.Abs(sqV) * 0.2f), h = 1 - flat * 0.6f;
      Kit.Tube(c0, 1.0f, ty + 1.6f, i * 3.6f, 1.6f + w, ty - 4.6f * h, i * 5.6f, 1.9f, 1.5f, RIB, 14);
      Kit.Ball(c0, 1.7f + w, ty - 5.8f * h, i * 6.0f, 2.3f);
    }
    Kit.Ball(ribD, -rx * 0.98f, cy, 0, 0.8f, 1.2f, 1.2f);
  }
  // hops on by itself, smaller and smaller, and rolls off
  public override void Loose(float dt) {
    vy += 1500 * s * dt;
    y += vy * dt;
    x += vx * dt;
    if (y > mon.ground) {
      y = mon.ground;
      if (vy > 90 * s) {
        vy = -vy * 0.72f;
        sqV -= 5;
        vx *= 0.93f;
      } else vy = 0;
    }
    if (freeAge > 2.6f) {
      flat = Math.Min(1, flat + dt * 1.6f);
      vx = -dir * 500 * s * flat;
      vy = -170 * s * Sin(freeAge * 9);
      if (flat >= 1) {
        Puffs(5, 5);
        gone = true;
      }
    }
    if (x < mon.scr.Left - 20 * u || x > mon.scr.Right + 20 * u) gone = true;
  }
}

// ================= he digs: a heap of earth that travels =================
class Mound : Vehicle {
  public float h = 1, move, trail;
  public int seed;
  public Mound(Buddy b) {
    Init(b, true);
    seed = R.Next(99);
    view = 90;
  }
  double pt;
  public override void Tick(float dt) {
    trail += (Math.Min(1, Math.Abs(move)) - trail) * Math.Min(1, dt * 3);
    if (move != 0 && K.tNow > pt) {
      pt = K.tNow + 0.06;
      K.At(b, delegate {
        PFx f = K.Fx("crumb", x + Rnd(-5, 5) * u, y - Rnd(2, 6) * u * h);
        f.px = e;
        f.vx = Rnd(-90, 90) * s - Math.Sign(move) * 40 * s;
        f.vy = -Rnd(70, 190) * s;
        f.g = 700 * s;
        f.floor = y;
        f.life = 0.7f;
        f.col = Ink.H(R.Next(2) == 0 ? "#6B4421" : "#A8733D");
      });
    }
  }
  static readonly Mat EARTH = Mat.Of("#8A5A2B"), CLAY = Mat.Of("#A8733D"), PEAT = Mat.Of("#6B4421"), STONE =
      Mat.Of("#A9ADB8"), WORM = Mat.Of("#F08CA0");
  protected override float YawGoal { get { return 90; } }
  public override bool Whole { get { return true; } }
  static float Hash(int a, int b) {
    int n = a * 73856093 ^ b * 19349663;
    n = (n << 13) ^ n;
    return ((n * (n * n * 15731 + 789221) + 1376312589) & 0xFFFFFF) / 16777216f;
  }
  static float Noise(float q, int s0) {
    int i = (int)Math.Floor(q);
    q -= i;
    q = q * q * (3 - 2 * q);
    return Hash(i, s0) * (1 - q) + Hash(i + 1, s0) * q;
  }
  float High(float X, float wx) {
    float m = (float)Math.Exp(-X * X / 74) * 9.5f * h, tr = X * Math.Sign(move == 0 ? 1 : move) < 0
        ? trail * 2.6f * Math.Max(0, 1 - Math.Abs(X) / 40) : 0, H = Math.Max(m, tr);
    return H < 0.4f ? 0 : H + (Noise(wx * 0.55f, seed) * 1.7f + Noise(wx * 1.4f, seed + 7) * 0.9f) * Math.Min(1,
        H * 0.35f);
  }
  // earth: every lump keeps its place on the ground while the heap travels through under it; left slopes catch the light
  public override void Paint() {
    float k0 = Kit.K;
    int R1 = (int)(41 * k0), ox = (int)Math.Floor(x / e);
    for (int i = -R1; i <= R1; i++) {
      float X = i / k0, wx = (ox + i) / k0, H = High(X, wx);
      if (H * k0 < 1) continue;
      float sl = High(X + 0.6f, wx + 0.6f) - High(X - 0.6f, wx - 0.6f);
      int top = -(int)Math.Round(H * k0);
      for (int j = top; j < 0; j++) {
        int d = j - top, cx = (int)Math.Floor((ox + i + (j & 4)) / 4f), cy = (int)Math.Floor(j / 3f);
        float n = Hash(cx, cy + seed * 31), n2 = Hash(ox + i, j + seed * 17), v = 0.42f +
            sl * 0.22f - d / (H * k0) * 0.42f + (n - 0.5f) * 0.55f;
        Mat m = n > 0.955f ? STONE : n < 0.24f ? PEAT : n > 0.70f ? CLAY : EARTH;
        int band = d == 0 ? 4 : v > 0.62f ? 4 : v > 0.22f ? 3 : v > -0.05f ? 2 : 1;
        if (n2 > 0.93f) band = Math.Min(4, band + 1);
        else if (n2 < 0.09f) band = Math.Max(0, band - 1);
        Kit.Px(i, j, 1, m, band);
      }
    }
    if (move == 0 && h > 0.6f && (seed & 3) == 0) {
      float w = Sin(age * 2.2f) * 0.5f + 0.5f, Y = -High(5.5f, ox / k0 + 5.5f) * 0.8f;
      Kit.Lift(2);
      Kit.Pipe(WORM, 0.8f, 0.7f, 5.5f, Y + 1, 0, 6, Y - 1.4f * w, 0, 7 + w, Y - 2.6f * w, 0, 8.4f + w, Y - 2.2f * w +
          Sin(age * 5) * 0.4f, 0);
    }
  }
  public override void Loose(float dt) {
    move = 0;
    h -= dt * 1.5f;
    if (h <= 0.05f) gone = true;
  }
}
