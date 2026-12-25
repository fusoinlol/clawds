// Clawd the desktop pet: the prop box, fourth shelf. The big ball and the goals for the two little cars, the lid as a shield,
// a white dove, the rope ring (see clawd_pet_props.cs).
// 0,0,0 = the middle of its foot, x = forward, y = down, z = towards you when it faces right; about one picture pixel each.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

static partial class Props {
  static readonly Mat PANEL = Mat.Steps("#7D8799", "#98A3B5", "#B7C1D0", "#D6DDE8", "#EEF2F8", "#FFFFFF", 1), SEAM =
      M("#4A5468", 1), HEX = M("#5E6B84", 1), TEAM0 = M("#3F8CFF", 1), TEAM1 = M("#FF8A2A", 1), NET =
      Mat.Glow("#DDE6F5");
  static float[] ico;
  static float[] Ico() {
    if (ico != null) return ico;
    float g = 0.8507f, h = 0.5257f;
    ico = new float[] { 0, h, g, 0, h, -g, 0, -h, g, 0, -h, -g, h, g, 0, h, -g, 0, -h, g, 0, -h, -g, 0, g, 0, h, g,
        0, -h, -g, 0, h, -g, 0, -h };
    return ico;
  }
  static partial void Box4() {
    // twelve dark patches and light seams between them, so you can see it roll
    Add("bigball", 12, 24, 0, -12, delegate(Look q) {
      float[] v = Ico();
      if (q.c != 0) {
        Kit.Move(0, -12, 0);
        Kit.Stretch(1 + q.c * 0.5f, 1 - q.c, 1 + q.c * 0.5f);
        Kit.Move(0, 12, 0);
      }
      Kit.Ball(null, 0, -12, 0, 12, 12, 12, delegate(float a, float b, float c) {
        float m0 = -2, m1 = -2;
        for (int i = 0; i < 36; i += 3) {
          float d = a * v[i] + b * v[i + 1] + c * v[i + 2];
          if (d > m0) {
            m1 = m0;
            m0 = d;
          } else if (d > m1) m1 = d;
        }
        return m0 > 0.93f ? HEX : m0 > 0.895f ? SEAM : m0 - m1 < 0.045f ? SEAM : PANEL;
      });
    }).Hop(0.62f).Round();
    // the mouth of it looks forward. n = whose it is
    Add("goal", 10, 30, 0, 0, delegate(Look q) {
      Mat t = q.n == 0 ? TEAM0 : TEAM1;
      float W = 15, H = 28, D = 15;
      Kit.Glass(0.55f);
      for (int i = -3; i <= 3; i++) {
        float z = i * W / 3.5f;
        Kit.Line(NET, 7, -H, z, -2, -H, z, 1, 3);
        Kit.Line(NET, -2, -H, z, -D + 7, 0, z, 1, 3);
      }
      for (int i = 1; i < 6; i++) {
        float k = i / 6f, x = -2 - (D - 9) * k, y = -H * (1 - k);
        Kit.Line(NET, x, y, -W, x, y, W, 1, 3);
        for (int j = -1; j < 2; j += 2) Kit.Line(NET, 7, y, j * W, x, y, j * W, 1, 2);
      }
      Kit.Glass(0);
      for (int j = -1; j < 2; j += 2) {
        Kit.Tube(t, 7, 0, j * W, 7, -H, j * W, 1.3f, 1.3f, null, 10);
        Kit.Tube(LWHITE, 7, -H, j * W, -2, -H, j * W, 0.9f, 0.9f, null, 8);
        Kit.Tube(LWHITE, -2, -H, j * W, -D + 7, 0, j * W, 0.9f, 0.9f, null, 8);
        Kit.Tube(LWHITE, 7, -0.6f, j * W, -D + 7, -0.6f, j * W, 0.8f, 0.8f, null, 8);
      }
      Kit.Tube(t, 7, -H, -W, 7, -H, W, 1.3f, 1.3f, null, 10);
      Kit.Tube(LWHITE, -2, -H, -W, -2, -H, W, 0.9f, 0.9f, null, 8);
      Kit.Tube(LWHITE, -D + 7, -0.6f, -W, -D + 7, -0.6f, W, 0.9f, 0.9f, null, 8);
    }).See(58, 11).Up();
    // the lid of a pan, held in front of him
    Add("shield", 6, 12, 0, -6, delegate(Look q) {
      Kit.Move(0, -6, 0);
      Kit.TurnX(-90);
      Kit.Lathe(GREY, A(0.5f, 6, -0.6f, 6, -1.6f, 3.6f, -2.0f, 0.2f), null, true, 24);
      Kit.Ball(IRON, 0, -2.4f, 0, 1.2f, 0.8f, 1.2f);
    }).Hop(0.3f);
    // a = the wings: 0 folded, else open; it beats them by itself with b (how fast)
    Add("dove", 4, 6, -0.6f, 1.0f, delegate(Look q) {
      Kit.Ball(LWHITE, 0, -2.8f, 0, 3.0f, 2.1f, 2.0f);
      Kit.join = true;
      Kit.Ball(LWHITE, 2.4f, -4.6f, 0, 1.5f, 1.5f, 1.4f);
      Kit.Tube(LWHITE, 1.4f, -3.4f, 0, 2.2f, -4.4f, 0, 1.4f, 1.2f, null, 8);
      Kit.join = false;
      Kit.Tube(LORANGE, 3.6f, -4.5f, 0, 5.0f, -4.2f, 0, 0.7f, 0.3f, null, 6);
      for (int i = -1; i < 2; i += 2) Kit.Dot(INK, 2.9f, -4.9f, i * 1.3f, 1, 1, 2, 0.6f);
      Kit.Flap(LWHITE, -2.2f, -2.8f, -0.9f, -2.2f, -2.8f, 0.9f, -5.4f, -2.4f, 1.6f, -5.4f, -2.4f, -1.6f);
      float w = q.a > 0 ? 58 * S(q.t * 24) * q.a : 0;
      for (int i = -1; i < 2; i += 2) {
        Kit.Push();
        Kit.Move(0, -3.6f, i * 1.4f);
        if (q.a > 0) {
          Kit.TurnX(-i * w);
          Kit.Flap(WHITE, 1.6f, 0, 0, -2.0f, 0, 0, -3.4f, 0, i * 6.4f, 0.4f, 0, i * 6.8f);
        } else {
          Kit.TurnX(i * 74);
          Kit.Flap(WHITE, 1.4f, 0, 0, -1.6f, 0, 0, -4.4f, 0, i * 2.2f, -0.6f, 0, i * 2.8f);
        }
        Kit.Pop();
      }
      for (int i = -1; i < 2; i += 2) if (q.a == 0) Kit.Line(LORANGE, 0.2f, -0.9f, i * 0.8f, 0.4f, 0, i * 0.8f, 1, 3);
    }).Hop(0);
    // a thick rope laid out as a ring; seen from the side it is a long oval
    Add("ring", 46, 2, 0, 0, delegate(Look q) {
      float R1 = 45, R2 = 15;
      int n = 64;
      float[] p = new float[(n + 1) * 3];
      for (int i = 0; i <= n; i++) {
        float a = i * TAU / n;
        p[3 * i] = R1 * C(a);
        p[3 * i + 1] = -1.2f;
        p[3 * i + 2] = R2 * S(a);
      }
      Kit.Pipe(ROPE, 1.25f, 1.25f, p);
      for (int i = 0; i < 40; i++) {
        float a = (i + 0.5f) * TAU / 40;
        if (S(a) > -0.2f) Kit.Dot(OAK, R1 * C(a), -1.3f, R2 * S(a) + 1.1f, 1, 1, 2, 0.5f);
      }
    }).See(90, 22).Up();
  }
}

// ================= the little race cars: blue and orange, a big wing, and a rocket at the back =================
class Car : Vehicle {
  public const float SX = -1.5f, SY = -3.4f, WR = 4.8f;
  public float spin, boost, rock, rockV, dip, dipV;
  double puffAt;
  static readonly Mat[] MAIN = { Mat.Of("#3F8CFF", 1), Mat.Of("#FF8A2A", 1) }, DARK =
      { Mat.Of("#1F55B8", 1), Mat.Of("#C2560F", 1) };
  static readonly Mat PALE = Props.LWHITE, TYRE = Props.BLACK, RIM = Props.STEEL, SEAT = Mat.Of("#3A3A46", 0);
  public Car(Buddy b, int look) {
    this.look = look;
    Init(b, true);
    pitch = 9;
    view = 62;
    px = 0;
    py = -5;
    sx = SX;
    sy = SY;
    turnHz = 4.2f;
  }
  public override float ShadowW { get { return 17; } }
  // springs: it squats when it pulls away and nods when it stops
  public override void Tick(float dt) {
    spin += vx * dir * dt / (WR * k) * 57.3f;
    rockV += (-rock * 300 - rockV * 11) * dt;
    rock += rockV * dt;
    dipV += (-dip * 240 - dipV * 10) * dt;
    dip += dipV * dt;
    if (boost > 0.3f && K.tNow > puffAt) {
      puffAt = K.tNow + 0.05;
      V p = At(-20, -6);
      K.At(b, delegate {
        PFx f = K.Fx("dust", p.x, p.y);
        f.px = e;
        f.vx = -dir * 60 * s;
        f.vy = -Rnd(5, 30) * s;
        f.drag = 3;
        f.life = 0.35f;
      });
    }
  }
  static void Wheel(float x, float z, float a) {
    Kit.Push();
    Kit.Move(x, -WR, z);
    Kit.TurnX(90);
    Kit.Lathe(null, new float[] { -1.5f, WR * 0.9f, -1.2f, WR, 1.2f, WR, 1.5f, WR * 0.9f },
        delegate(float t, float h, float f) { return f == 0 ? TYRE : TYRE; }, false, 22);
    Kit.Lathe(RIM, new float[] { -1.75f, WR * 0.56f, 1.75f, WR * 0.56f }, null, false, 16);
    Kit.Pop();
    float sd = Math.Sign(z);
    for (int i = 0; i < 3; i++) {
      double q = (a + i * 120) * 0.01745;
      Kit.Dot(TYRE, x + 1.7f * Cos(q), -WR + 1.7f * Sin(q), z + sd * 1.9f, 1, 1, 2, 0.8f);
    }
  }
  public override void Paint() {
    int c = look % 2;
    Mat m = MAIN[c], d = DARK[c];
    foreach (float x0 in new float[] { -10.5f, 11 })
      foreach (float z0 in new float[] { -10.6f, 10.6f }) Wheel(x0, z0, spin);
    Kit.Move(0, rock, 0);
    Kit.TurnZ(dip);
    Kit.wall = d;
    Kit.Plate(null, delegate(float x, float y,
        float f) { return y > -4.0f ? d : y < -5.2f && y > -6.2f ? PALE : m; }, -9.6f, 9.6f, -15.4f, -2.4f, -16.6f,
        -6.2f, -15.6f, -10.2f, -9.4f, -10.2f, -7.8f, -6.9f, 6.2f, -6.9f, 8.2f, -9.4f, 10.4f, -9.2f, 17.2f, -6.0f,
        17.8f, -3.6f, 16.2f, -2.4f);
    Kit.wall = null;
    Kit.Line(PALE, 10.6f, -9.3f, 0, 17.0f, -6.1f, 0, 2, 4, 1.2f);
    Kit.Line(PALE, -15.4f, -10.3f, 0, -9.6f, -10.3f, 0, 2, 4, 1.2f);
    Kit.Box(SEAT, -7.6f, -7.0f, -8.4f, 6.0f, -6.6f, 8.4f);
    for (int i = -1; i < 2; i += 2) {
      Kit.Tube(RIM, -16.2f, -6.0f, i * 3.4f, -18.0f, -6.0f, i * 3.4f, 1.6f, 1.9f, null, 10);
      Kit.Box(d, -14.6f, -14.6f, i * 6.4f - 0.6f, -13.2f, -10.0f, i * 6.4f + 0.6f);
      Kit.Dot(Props.WARM, 17.4f, -5.0f, i * 6.6f, 2, 2, 5, 1);
      Kit.Dot(Props.RAGE, -16.4f, -7.8f, i * 7.4f, 1, 2, 4, 1);
    }
    Kit.Box(null, -17.6f, -15.8f, -10.6f, -11.8f, -14.4f, 10.6f, delegate(float x, float y, float f) {
      return f == 2 || f == 3 ? PALE : m;
    });
    for (int i = -1; i < 2; i += 2) Kit.Box(d, -18.0f, -17.2f, i * 10.6f - 0.5f, -11.4f, -13.4f, i * 10.6f + 0.5f);
    Kit.Dot(PALE, -0.6f, -4.9f, 10.0f, 5, 4, 5, 0.8f);
    if (c == 0) {
      Kit.Dot(Props.INK, -0.6f, -4.9f, 10.4f, 1, 3, 5, 1.2f);
    } else {
      Kit.Dot(Props.INK, -0.6f, -5.9f, 10.4f, 2, 1, 5, 1.2f);
      Kit.Dot(Props.INK, -0.1f, -4.9f, 10.4f, 1, 1, 5, 1.2f);
      Kit.Dot(Props.INK, -0.6f, -3.9f, 10.4f, 2, 1, 5, 1.2f);
    }
    if (boost > 0)
      for (int i = -1; i < 2; i += 2) {
        Kit.Push();
        Kit.Move(-18.2f, -6.0f, i * 3.4f);
        Kit.TurnZ(-90);
        Props.Fire(9.5f * boost, 1.9f, age + i);
        Kit.Pop();
      }
    Kit.Glass(0.35f, 0.5f);
    Kit.Flap(Props.PANE, 8.2f, -9.4f, -7.4f, 8.2f, -9.4f, 7.4f, 6.0f, -13.2f, 6.2f, 6.0f, -13.2f, -6.2f);
    Kit.Glass(0);
  }
  // one step: speeds up or slows down towards v (his pixels per second)
  public void Drive(float v, float dt) {
    float a = Cl(v - vx, -1500 * s * dt, 1500 * s * dt);
    vx += a;
    x += vx * dt;
    dipV += -a * dir / s * 0.10f;
    boost += ((Math.Abs(v) > 200 * s && vx * dir > 0 ? 1 : 0) - boost) * Math.Min(1, dt * 9);
    if (boost < 0.05f) boost = 0;
    if (y < Low0) {
      vy += 1000 * s * dt;
      y += vy * dt;
      if (y >= Low0) {
        y = Low0;
        rockV += Math.Min(170, vy / s * 0.3f);
        if (vy > 120 * s) Puffs(4, 9);
        vy = 0;
        tilt = 0;
      }
    }
  }
  public float Low0 { get { return float.IsNaN(landY) ? mon.ground : landY; } }
  public void Jump(float v) {
    if (y >= Low0 - 1) {
      vy = -v;
      y -= 1;
      rockV -= 60;
    }
  }
  // nobody in it any more: rolls out, becomes a toy again, is gone
  public override void Loose(float dt) {
    boost = Math.Max(0, boost - dt * 5);
    vx *= Math.Max(0, 1 - 2.4f * dt);
    x += vx * dt;
    if (y < Low0) {
      vy += 1000 * s * dt;
      y = Math.Min(Low0, y + vy * dt);
      tilt += (0 - tilt) * Math.Min(1, dt * 6);
      return;
    }
    tilt *= Math.Max(0, 1 - 9 * dt);
    if (freeAge > 0.4f) {
      grow -= dt * 3;
      if (grow < 0.35f) {
        Puffs(7, 8);
        gone = true;
      }
    }
  }
}
