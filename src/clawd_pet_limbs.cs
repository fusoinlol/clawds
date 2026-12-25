// Clawd the desktop pet: arms and legs. He is a wide block on four short posts, with a stub on each side: the same Clawd as on
// the place below the screen.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Buddy {
  public const float LEG = 3, ARM = 2, LAG = 0.7f;
  // from the front all four in a row, from the side two near ones and two far ones looking out beside them
  static readonly float[] LEGF = { -5, -2, 2, 5 }, LEGS = { -2.6f, -1.85f, 1.85f, 2.6f }, LEGOFF =
      { 0, 0.5f, 0.07f, 0.57f };
  // on the ground: where the foot stands in the world, how high it is lifted
  readonly float[] footW = new float[4], footL = new float[4], footO = new float[4], stepK = new float[4], stepX =
      new float[4];
  readonly bool[] step = new bool[4];
  bool feetAir = true;
  // hanging: how far the foot trails, how long the leg is
  readonly Spring[] lagS = { new Spring(0), new Spring(0), new Spring(0), new Spring(0) }, lenS =
      { new Spring(3), new Spring(3), new Spring(3), new Spring(3) };
  // arms: height, forward; hb = holding on to something
  readonly Spring[] armH = { new Spring(4.5f), new Spring(4.5f) }, armZ = { new Spring(0), new Spring(0) };
  readonly float[] hb = new float[2];
  readonly Spring splayS = new Spring(0);
  // footOn: not used by the short legs
  public V[] footOn;
  public float flail;
  float gaitUp;

  int LegW { get { return Math.Max(2 * e, Rd(2 * u / e) * e); } }
  // the hips are never higher above the feet than the legs are long; more than that and he leaves the ground
  float HipH { get { return Math.Min(LEG, hip.x); } }
  // where a leg stands under the body
  float Place(int i) {
    float a = Math.Abs(Wrap(yaw.x)), c = Math.Abs(Cos), n = Math.Abs(Sin);
    if (a > 90) a = 180 - a;
    float m = HalfW * sX - LegW / (2 * u);
    return Cl(Lerp(LEGF[i] * (c + 0.55f * n), LEGS[i], Ease((a - 50) / 36)) * (0.5f + 0.5f * sX) * (1 +
        0.25f * splayS.x), -m, m);
  }
  // everything at rest, at once
  void LimbsAt(bool hanging) {
    feetAir = hanging;
    splayS.Snap(0);
    gaitUp = 0;
    for (int i = 0; i < 4; i++) {
      step[i] = false;
      footO[i] = footL[i] = 0;
      footW[i] = X + Place(i) * u;
      lagS[i].Snap(0);
      lenS[i].Snap(LEG);
    }
    for (int i = 0; i < 2; i++) {
      armH[i].Snap(4.5f);
      armZ[i].Snap(0);
      hb[i] = 0;
    }
  }

  // ---------- legs ----------
  bool Gallop { get { return Moving && (gait == "run" || gait == "dash"); } }
  // running is one little hop after the other: this part of each round he is on the ground
  const float TOUCH = 0.38f;
  float Frac(float a) { return a - (float)Math.Floor(a); }
  void Feet(float dt, bool air) {
    float t = (float)(K.tNow % 1000);
    V ac = Rot(accel, -rot.x) * (1 / u);
    splayS.To(P.splay, 5, 0.7f, dt);
    // nothing under them: they hang down, wiggle and trail a little
    if (air || P.dangle > 0.5f || loose > 0.6f || surf == "none" || surf == "inside") {
      if (!feetAir) {
        feetAir = true;
        for (int i = 0; i < 4; i++) {
          lagS[i].Snap(Cl((footW[i] - hipPt.x) / u - Place(i), -LAG, LAG));
          lenS[i].Snap(Cl(HipH - footL[i], 0.8f, LEG));
          step[i] = false;
        }
      }
      for (int i = 0; i < 4; i++) {
        float pull = 1.5f * Cl(P.tuck, -0.2f, 1.3f), side = 0;
        if (P.dangle > 0.5f) {
          pull = 0.5f + 0.45f * Sin2(t * 2.1f + i * 1.9f + id);
          side = 0.4f * Sin2(t * 2.1f + i * 1.9f + id + 1.3f);
        } else if (surf == "held") pull += 0.35f + 0.3f * Sin2(t * 2.6f + i * 1.7f);
        if (flail > 0) {
          float w = t * 17 + i * 2.2f;
          pull += flail * 0.65f * (1 + Sin2(w));
          side += flail * 0.5f * Sin2(w + 1);
        }
        Spring a = lagS[i], b = lenS[i];
        a.v -= Cl(ac.x, -600, 600) * dt * 0.22f;
        a.To(Cl(side, -LAG, LAG), 6, 0.4f, dt);
        if (Math.Abs(a.x) > LAG) {
          a.x = Math.Sign(a.x) * LAG;
          a.v *= 0.3f;
        }
        b.v -= Cl(ac.y, -600, 600) * dt * 0.16f;
        b.To(LEG - pull, 9, 0.5f, dt);
        if (b.x > LEG) {
          b.x = LEG;
          b.v = Math.Min(0, b.v);
        }
        if (b.x < 0.8f) {
          b.x = 0.8f;
          b.v = Math.Max(0, b.v);
        }
      }
      return;
    }
    if (feetAir) {
      feetAir = false;
      for (int i = 0; i < 4; i++) {
        footO[i] = lagS[i].x;
        footW[i] = hipPt.x + (Place(i) + footO[i]) * u;
        footL[i] = Cl(HipH - lenS[i].x, 0, LEG);
        step[i] = false;
      }
    }
    bool moving = Moving, gallop = Gallop;
    int sg = Math.Sign(VX);
    if (moving) phase += Math.Abs(VX) * dt / (stride * u);
    float round = Frac(phase);
    for (int i = 0; i < 4; i++) {
      float place = Place(i);
      // small quick steps: the foot is lifted, put down a little ahead, and carried back under him
      if (moving) {
        float off, lift;
        if (gallop) {
          bool lead = i > 1 == sg > 0;
          if (round < TOUCH) {
            off = Lerp(0.35f, -0.5f, round / TOUCH) * sg;
            lift = 0;
          } else {
            float k = (round - TOUCH) / (1 - TOUCH);
            off = (lead ? 0.6f : -0.6f) * sg * (float)Math.Sin(k * Math.PI);
            lift = 1.0f * (float)Math.Sin(k * Math.PI);
          }
        } else {
          float ph = Frac(phase + LEGOFF[i]);
          if (ph < swFrac) {
            float k = ph / swFrac;
            off = Lerp(-0.42f, 0.42f, Ease(k)) * sg;
            lift = (float)Math.Sin(Math.PI * Math.Pow(k, 0.85)) * liftH;
          } else {
            off = Lerp(0.42f, -0.42f, (ph - swFrac) / (1 - swFrac)) * sg;
            lift = 0;
          }
        }
        step[i] = false;
        footO[i] += (off - footO[i]) * Math.Min(1, dt * 30);
        footL[i] += (lift - footL[i]) * Math.Min(1, dt * 45);
        footW[i] = hipPt.x + (place + footO[i]) * u;
        continue;
      }
      float home = hipPt.x + (place - Cl(bx.x, -0.6f, 0.6f)) * u, goal = tap > 0 && i == (dir > 0 ? 3 : 0) ? tap : 0;
      // a small step to get back under the body
      if (step[i]) {
        stepK[i] += dt / 0.13f;
        float k = Math.Min(1, stepK[i]);
        footW[i] = Lerp(stepX[i], home, Ease(k));
        goal = Math.Max(goal, (float)Math.Sin(k * Math.PI) * 0.9f);
        if (k >= 1) step[i] = false;
        footL[i] = goal;
        continue;
      }
      float d = home - footW[i];
      if (Math.Abs(d) > 5 * u) footW[i] = home;
      else if (Math.Abs(d) > 0.42f * u) {
        if (!step[i ^ 1]) {
          step[i] = true;
          stepK[i] = 0;
          stepX[i] = footW[i];
        }
      } else footW[i] += d * Math.Min(1, dt * 9);
      footL[i] += (goal - footL[i]) * Math.Min(1, dt * 30);
    }
  }

  // ---------- arms ----------
  // front hand to a spot on its own front (its lap, next to its mouth): as far as the stub gets
  public void HandTo(float x, float y) {
    V p = OnBody(x, y);
    P.on1 = true;
    P.w1 = new PointF(p.x, p.y);
    P.front = true;
  }
  public void HandsTo(float x, float y, float gap) {
    HandTo(x + gap / 2, y);
    V p = OnBody(x - gap / 2, y);
    P.on0 = true;
    P.w0 = new PointF(p.x, p.y);
  }
  void Hands(float dt) {
    GearStep(dt);
    GripStep(dt);
    // stretched up a stub looks over the edge of his head by one pixel, more would be ears
    V ac = Rot(accel, -rot.x) * (1 / u);
    float an = Math.Abs(Sin), t = (float)(K.tNow % 1000), top = 9 * sY - 0.5f;

    // with something over his ears the arms hang a little lower
    string hat = HatNow;
    bool phones = hat == "headphones" || hat == "earmuffs";
    for (int i = 0; i < 2; i++) {
      bool lead = (i == 0 ? -1 : 1) == dir, on = lead ? P.on1 : P.on0;
      float a = lead ? P.a1 : P.a0, f = lead ? P.f1 : P.f0;
      string it = lead ? P.h1 : P.h0;
      if (Gallop) {
        float r = Frac(phase);
        if (a < 1.2f) a += r < TOUCH ? -0.35f : 0.9f * (float)Math.Sin((r - TOUCH) / (1 - TOUCH) * Math.PI);
      } else if (Moving && a <= 0.6f) f += 0.95f * (float)Math.Sin((phase + (i == 0 ? 0 : 0.5f)) * Math.PI * 2);
      // what he carries is held out in front of him, not behind his back
      if (flail > 0.05f && surf != "wall") a += flail * 0.55f * Sin2(t * 19 + i * 3);
      if (it != null && a < 1.7f && !on) f = Math.Max(f, 2.6f * an);
      // a raised paw is seen beside his face, also when he is half turned
      if (lead && it == null && !on && f == 0 && a > 1 && !Gallop)
        f = 2.9f * Math.Min(1, 1.5f * an) * Math.Min(1, 2 * a - 2);
      Spring h = armH[i], z = armZ[i];
      h.v += Cl(ac.y, -600, 600) * dt * 0.3f;
      h.To(a >= 0 ? Lerp((phones ? 3.6f : 4.5f) * sY, top, Math.Min(1, a / 2.4f))
          : (4.5f + 1.9f * Math.Max(-1.6f, a)) * sY, 6.2f, 0.55f, dt);
      if (h.x > top) {
        h.x = top;
        h.v = Math.Min(0, h.v);
      }
      if (h.x < 1.5f) {
        h.x = 1.5f;
        h.v = Math.Max(0, h.v);
      }
      z.v -= Cl(ac.x * Sin, -600, 600) * dt * 0.2f;
      z.To(Cl(1.7f * f, -2.7f, 5.2f), 6.2f, 0.6f, dt);
      hb[i] += ((on ? 1 : 0) - hb[i]) * Math.Min(1, dt * 22);
    }
  }
  // one arm as we see it from here
  // its middle, half its size, the tip (where he holds things), and whether it is on our side of the body
  struct Stub {
    public float x, y, hw, hh, tx, ty;
    public bool over;
  }
  Stub ArmNow(int i) {
    Stub b = new Stub();
    int side = i == 0 ? -1 : 1;
    bool lead = side == dir;
    float c = Cos, n = Sin, ac = Math.Abs(c), an = Math.Abs(n), W = HalfW * sX, h = armH[i].x, z = armZ[i].x, up =
        Cl((h / sY - 4.5f) / 4.5f, 0, 1), k = hb[i];
    b.hw = ac + 1.25f * an;
    b.hh = 1.5f;
    b.over = side * n < -0.001f;
    float lim = W + ARM - b.hw, away = side * c >= 0 ? 1 : -1;
    b.x = Cl(side * (7 * sX + 1) * c + z * n, -lim, lim);
    b.y = -h;
    b.tx = b.x + away * 0.7f * ac * (1 - up) + n * 0.8f * Cl(z / 3, 0, 1);
    b.ty = b.y - 0.9f * up;
    if (k < 0.01f) return b;
    // on his front: a short bar from the edge inwards, what he holds is at its end
    V p = ToBody(lead ? P.w1 : P.w0);
    if (P.front && c > 0.05f) {
      float xe = side * (7 * sX + 0.4f) * c + 4.6f * n, x1 = side > 0 ? Cl(p.x, xe - 2.5f * c, Math.Max(xe, W + ARM))
          : Cl(p.x, Math.Min(xe, -W - ARM), xe + 2.5f * c), y1 = Cl(-p.y, 1.5f, 9 * sY - 0.5f), root = side > 0
          ? Math.Max(x1 + 1.4f, xe) : Math.Min(x1 - 1.4f, xe), end = x1 - side * 0.5f;
      if (side > 0) root = Math.Min(root, Math.Max(W + ARM, xe));
      else root = Math.Max(root, -W - ARM);
      b.x = Lerp(b.x, (root + end) / 2, k);
      b.hw = Lerp(b.hw, Math.Abs(root - end) / 2, k);
      b.hh = Lerp(b.hh, 1.25f, k);
      b.y = Lerp(b.y, -y1, k);
      b.tx = Lerp(b.tx, x1, k);
      b.ty = Lerp(b.ty, -y1, k);
      b.over = true;
      return b;
    }
    float px = Cl(p.x, -lim, lim), py = Cl(-p.y, 1.5f, 9 * sY + 0.5f);
    b.x = Lerp(b.x, px, k);
    b.y = Lerp(b.y, -py, k);
    b.tx = Lerp(b.tx, px, k);
    b.ty = Lerp(b.ty, -py, k);
    if (P.front) b.over = true;
    return b;
  }
  // a spot in the world as his body sees it. While he is being drawn it goes through the same steps as the picture, so the paw is exactly there
  // mapU, mapE = his size and pixel on the screen while he is measured in picture pixels
  bool drawing, mapSkew;
  float mapA, mapTk, mapU;
  int mapE = 1, mapGround;
  V mapHip;
  V ToBody(PointF w) {
    V d = new V(w.X, w.Y) - (drawing ? mapHip : hipPt);
    if (drawing && mapSkew) d = new V(d.x + d.y * mapTk, d.y);
    else d = Rot(d, drawing ? -mapA : -rot.x);
    return d * (1 / (drawing ? mapU : u));
  }
  public V Hand(int front) {
    Stub b = ArmNow((front == 1 ? dir : -dir) < 0 ? 0 : 1);
    return hipPt + Rot(new V(b.tx * u, b.ty * u), rot.x);
  }
  // near the top of his right paw when it is stretched up
  V PawUp {
    get {
      float c = Cos, lim = HalfW * sX + ARM - Math.Abs(c) - 1.25f * Math.Abs(Sin);
      return new V(Cl((7 * sX + 1) * c, -lim, lim), -(9 * sY + 1.6f));
    }
  }

  // the same with a thing on him or in his paw
  public IEnumerator Table(string it, string how) {
    if (how == "hat") {
      hat = it;
      hatUntil = K.tNow + 99;
    } else if (how == "scarf") scarf = "#" + it;
    IEnumerator r = Round(4);
    while (r.MoveNext()) {
      if (how == "held") {
        P.h1 = it;
        P.amt = 1;
        P.a1 = 1;
        P.f1 = 1.5f;
      } else if (how == "prop") P.prop = it;
      else if (how == "over") {
        P.over = it;
        P.a0 = P.a1 = 2.4f;
      } else if (how == "eyes") P.eyes = it;
      yield return r.Current;
    }
  }
  // once around, evenly: for looking at him from every side
  public IEnumerator Round(float sec) {
    double t0 = K.tNow;
    while (K.tNow - t0 < sec) {
      float d = (float)((K.tNow - t0) / sec) * 360;
      yaw.Snap(d * dir);
      P.turn = d;
      yield return null;
    }
    yaw.Snap(0);
    P.turn = 0;
  }

  // ---------- drawing them ----------
  // what was really drawn, for the test
  public class LimbRec {
    public char k;
    public int i;
    public float len, wide, off, out_;
    public string note;
  }
  public List<LimbRec> recs;
  // "pettest limbs": every leg and arm in a colour of its own, and the way from the picture back to his body
  public static bool Mark;
  static readonly float[] mk = new float[12];
  static Color Tag(Color c, int id) { return Mark ? Color.FromArgb(255, id + 1, 0, 255) : c; }
  // squashed and stretched with the rest of him: these keep a leg or an arm from getting longer than when he stands
  float legFit = 1, armFit = 1;
  void Legs(Graphics g, bool inFront) {
    for (int i = 0; i < 4; i++) legR[i] = Rectangle.Empty;
    if (P.loaf > 0.6f && !feetAir && hip.x < 0.45f) return;
    int lw = LegW, hx = Rd(hipPt.x), hy = Rd(hipPt.y), x0, y0 = inFront ? hy - Rd(0.5f * u) : hy;
    float n = Math.Abs(Sin);
    bool level = !feetAir && (mapSkew || mapA == 0);
    int[] x = new int[4], y = new int[4];
    float a = Math.Abs(Wrap(yaw.x));
    if (a > 90) a = 180 - a;
    for (int i = 0; i < 4; i++) {
      float place = Place(i);
      if (level) {
        x0 = hx + Rd((footW[i] - mapHip.x) / mapE - lw / 2f);
        int lo = hx + Rd((place - LAG) * u - lw / 2f), hi = hx + Rd((place + LAG) * u - lw / 2f);
        x[i] = Math.Max(lo, Math.Min(hi, x0));
        y[i] = Math.Min(mapGround - Rd(footL[i] * u), hy + Rd(LEG * u));
      } else {
        float o = feetAir ? lagS[i].x : footO[i], len = feetAir ? lenS[i].x : HipH - footL[i];
        if (inFront) len = Math.Min(len, LEG - 0.5f);
        x[i] = hx + Rd((place + o) * u - lw / 2f);
        y[i] = Math.Min(hy + Rd(len * legFit * u), y0 + Rd(LEG * u));
      }
    }
    // always a gap between two legs
    if (a < 62) {
      int g1 = lw + e;
      if (x[2] - x[1] < g1) {
        int d = g1 - (x[2] - x[1]);
        x[1] -= d / 2;
        x[2] += d - d / 2;
      }
      x[0] = Math.Min(x[0], x[1] - g1);
      x[3] = Math.Max(x[3], x[2] + g1);
    }
    SmoothingMode sm = g.SmoothingMode;
    g.SmoothingMode = SmoothingMode.None;
    for (int pass = 0; pass < 2; pass++)
      for (int i = 0; i < 4; i++) {
        bool far = i % 2 == (Sin >= 0 ? 1 : 0);
        if (pass == 0 != far) continue;
        if (y[i] <= y0) continue;
        Ink.R(g, Tag(far && n > 0.3f ? Ink.Mix(Ink.OR_D, Ink.FAR, (n - 0.3f) * 1.8f) : Ink.OR_D, i), x[i], y0, lw,
            y[i] - y0);
        legR[i] = Rectangle.FromLTRB(x[i] - hx, y0 - hy, x[i] + lw - hx, y[i] - hy);
        legD[i] = (far ? -3 : 3) * n * u + 2 * u;
        if (recs != null) {
          LimbRec r = new LimbRec();
          r.k = 'L';
          r.i = i;
          r.len = (y[i] - (inFront ? y0 : hy)) / u / legFit;
          r.wide = lw / u;
          r.off = (x[i] + lw / 2f - hx) / u - Place(i);
          recs.Add(r);
        }
      }
    g.SmoothingMode = sm;
  }
  void Arm(Graphics g, int i, Stub b) {
    // measured from his edge, so stub and body move together
    int p = e, W = Rd(HalfW * sX * u), hx = Rd(hipPt.x), w = Math.Max(2 * p, Rd(2 * b.hw * u / p) * p), hh =
        Math.Max(2 * p, Rd(2 * b.hh * u / p) * p), y0 = Rd(hipPt.y) + Rd(b.y * u - hh / 2f), x0 = b.x > 0 ? hx + W +
        Rd(((b.x + b.hw) * u - W) * armFit) - w : hx - W + Rd(((b.x - b.hw) * u + W) * armFit);
    // past his edge it always reaches back to the body, and stretched up it still has one row beside him, however the pixels fall
    y0 = Math.Max(y0, Rd(hipPt.y) - Rd(9 * u * sY) + p - hh);
    {
      int x1 = x0 + w;
      if (b.x > 0 && x1 > hx + W) x0 = Math.Min(x0, hx + W);
      else if (b.x <= 0 && x0 < hx - W) x1 = Math.Max(x1, hx - W);
      w = x1 - x0;
    }
    armR[i] = new Rectangle(x0 - hx, y0 - Rd(hipPt.y), w, hh);
    float dd = (-(i == 0 ? -1 : 1) * (7 * sX + 1) * Sin + armZ[i].x * Cos + 1.25f) * u, mid = x0 - hx + w / 2f;
    armD[i] = b.over ? Math.Max(dd, Near(mid) + 1.2f * u) : dd;
    SmoothingMode sm = g.SmoothingMode;
    g.SmoothingMode = SmoothingMode.None;
    bool side = Math.Abs(Sin) > 0.3f;
    if (b.over) {
      bool lit = M > 0 || P.front && hb[i] > 0.5f;
      Ink.R(g, Tag(lit ? Ink.OR_D : Ink.H("#B8570F"), 4 + i), x0, y0, w, hh);
      Ink.R(g, Tag(Ink.H(lit ? "#E48436" : "#DE7C2C"), 4 + i), x0, y0, w, p);
      Ink.R(g, Tag(lit ? Ink.FAR : Ink.H("#9E480C"), 4 + i), x0, y0 + hh - p, w, p);
    } else {
      int x1 = x0 + w;
      if (b.x > 0) x0 -= p;
      else x1 += p;
      Ink.R(g, Tag(side ? Ink.FAR : Ink.OR_D, 4 + i), x0, y0, x1 - x0, hh);
    }
    g.SmoothingMode = sm;
    if (recs != null) {
      LimbRec r = new LimbRec();
      r.k = 'A';
      r.i = i;
      r.len = 2 * b.hw;
      r.wide = 2 * b.hh;
      r.out_ = Math.Max(Math.Max(x0 + w - hx - W, hx - W - x0) / u, (-(y0 - Rd(hipPt.y)) - Rd(9 * u * sY)) / u);
      recs.Add(r);
    }
  }
}
