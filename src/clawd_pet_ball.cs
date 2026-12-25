// Clawd the desktop pet: throwing and catching. Let go of him while the mouse is moving and he flies like a bouncy ball: he
// keeps the speed and spin of the throw, squashes against whatever he hits (floor, sides, top, window tops, the outside of
// a window), springs off a little slower each time and rolls to a stop. He crosses to the next monitor where two join. A
// press near his path catches him, a bit early or late still counts, and he swings in the hand from the speed he had.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Buddy {
  public bool ball, rolling;
  public int bounces, wallHits, catches;
  public float spun, power;
  public double ballAt;
  float bounceE = 0.8f;
  Mon ballMon;
  public int crossings;
  // the moment it is squashed against something
  float hitK = -1, hitD, hitV, hitDeep, hitAt;
  V hitN;
  Plat hitP;
  float[] hitSpan;
  float hitR, hitT, hitW;
  // the squash and stretch, as a direction and an amount
  readonly Spring dfA = new Spring(0), dfB = new Spring(0);
  public V Mid { get { return new V(X, Y - 7.5f * u); } }
  // gravity for a ball: a drop from the top of the screen takes a bit under a second
  static float BG(Mon m) { return 2.5f * m.scr.Height; }
  // the spin that goes with that speed along a surface, never too fast to see
  static float SpinFor(float v) { return 1300 * (float)Math.Tanh(v * 0.0048f); }

  // how far the body reaches from its middle in the direction n, turned as it is now
  float Ext(V n) { return Ext(n, rot.x); }
  float Ext(V n, float deg) {
    float r = Rad(deg), c = (float)Math.Cos(r), k = (float)Math.Sin(r), ax = Math.Abs(n.x * c + n.y * k) * 6.7f, d =
        n.y * c - n.x * k;
    return (ax + Math.Abs(d) * 4.4f + Math.Max(0, d) * (LEG - 1.5f * P.tuck)) * u;
  }

  public float ExtNow(float x, float y) {
    return Ext(new V(x, y)) * (hitK >= 0 ? 1 - hitDeep * (float)Math.Sin(Math.Min(1, hitK) * Math.PI) : 1);
  }
  public void StartBall(float vx, float vy, float spin) {
    surf = "air";
    winH = IntPtr.Zero;
    VX = vx;
    VY = vy;
    float sp = (float)Math.Sqrt(vx * vx + vy * vy);
    power = Cl((sp - 250) / 2300, 0, 1);
    bounceE = Lerp(0.5f, 0.83f, power);
    if (K.leaving) bounceE = 0.3f;
    ball = true;
    rolling = false;
    chute = flat = false;
    scripted = false;
    hitK = -1;
    bounces = wallHits = crossings = 0;
    spun = 0;
    fallFrom = Y;
    airSince = ballAt = K.tNow;
    throwX = X;
    throwSp = sp;
    tumble = sp > 330 && !aimed;
    av = tumble ? spin : 0;
    ballMon = mon;
    skipH = IntPtr.Zero;
    goalX = float.NaN;
    BarPop();
    EdgePop();
    ToyPop();
  }
  void Ball(float dt) {
    float sp = (float)Math.Sqrt(VX * VX + VY * VY);
    int n = Math.Max(1, Math.Min(40, (int)Math.Ceiling(sp * dt / 5)));
    spun += Math.Abs(av) * dt / 360;
    for (int i = 0; i < n && ball && surf == "air"; i++) BallStep(dt / n);
    // never lost
    if (K.tNow - ballAt > 14) bounceE = Math.Min(bounceE, 0.35f);
    if (float.IsNaN(X + Y + VX + VY)) {
      X = (mon.Min + mon.Max) / 2;
      Y = mon.ground;
      VX = VY = 0;
    }
  }
  void BallStep(float h) {
    if (hitK >= 0) {
      Squashed(h);
      return;
    }
    float drag = 1 - 0.09f * h;
    VX *= drag;
    VY = VY * drag + BG(mon) * h;
    V c = Mid;
    if (aimed && VX != 0 && (aimX - X - VX * h) * VX <= 0) {
      VX = 0;
      X = aimX;
      c = Mid;
    }
    float x = c.x + VX * h, y = c.y + VY * h;
    int side = VX < 0 ? -1 : 1;
    // the sides: through to the next monitor where they join, otherwise off the edge
    float ex = Ext(new V(side, 0)), edge = side < 0 ? mon.scr.Left : mon.scr.Right;
    if ((x + side * ex - edge) * side > 0) {
      Mon o = K.Beside(mon, side, y);
      if (o == null) {
        Hit(new V(side, 0), edge, null, null, y);
        return;
      }
      if ((x - edge) * side > 0) {
        SetMon(o);
        crossings++;
      }
    }
    if (K.Bar != null && BarBounce(c, x, y)) return;
    if (Bx.bar.open && ToyBounce(c, x, y)) return;
    // the outside of a window, when he comes at it across the bare desktop
    PetWin w = K.SideHit(c.x + side * ex, x + side * ex, y, side);
    if (w != null) {
      Hit(new V(side, 0), side > 0 ? w.r.Left : w.r.Right, null, null, y);
      return;
    }
    if (VY < 0) {
      float et = Ext(new V(0, -1));
      if (y - et < mon.scr.Top) {
        Mon o = K.Above(mon, x);
        if (o == null) {
          Hit(new V(0, -1), mon.scr.Top, null, null, x);
          return;
        }
        if (y < mon.scr.Top) {
          SetMon(o);
          crossings++;
        }
      }
    } else {
      float ed = Ext(new V(0, 1)), land = mon.ground;
      Plat lp = null;
      float[] ls = null;
      foreach (Plat p in K.plats) {
        float top = p.w.r.Top;
        if (p.mon != mon || p.w.bar || p.w.h == skipH && K.tNow - skipAt < 0.5) continue;
        if ((c.y + ed <= top + 2 || aimed && p.w.h == Movie.LEDGE && c.y <= top) && y + ed >= top && top < land) {
          float[] q = K.SpanAt(p, x);
          if (q != null) {
            land = top;
            lp = p;
            ls = q;
          }
        }
      }
      if (y + ed >= land) {
        Hit(new V(0, 1), land, lp, ls, x);
        return;
      }
    }
    X = x;
    Y = y + 7.5f * u;
    Within();
  }
  void Refit() {
    if (hitK < 0) Within();
    else {
      Press(hitK);
      if (hitN.y != 0) WithinX();
      else WithinY();
    }
  }
  // turning near an edge never pushes a corner through it
  void Within() {
    WithinX();
    WithinY();
  }
  void WithinY() {
    float d = Ext(new V(0, 1));
    if (Mid.y + d > mon.ground) Y = mon.ground - d + 7.5f * u;
  }
  void WithinX() {
    float l = Ext(new V(-1, 0)), r = Ext(new V(1, 0));
    if (X - l < mon.scr.Left && K.Beside(mon, -1, Mid.y) == null) X = mon.scr.Left + l;
    if (X + r > mon.scr.Right && K.Beside(mon, 1, Mid.y) == null) X = mon.scr.Right - r;
  }
  // n = toward the surface, at = where the surface is, along = the free coordinate at that moment
  void Hit(V n, float at, Plat p, float[] span, float along) {
    float v = VX * n.x + VY * n.y;
    if (n.x != 0) Y = along + 7.5f * u;
    else X = along;
    hitN = n;
    hitAt = at;
    hitP = p;
    hitSpan = span;
    hitPush = 0;
    hitV = Math.Max(0, v);
    hitK = 0;
    hitDeep = Cl(0.05f + hitV / 4200, 0.05f, 0.44f);
    hitD = Cl(0.034f + hitV / 52000, 0.034f, 0.085f);
    impact = hitV;
    landAt = K.tNow;
    hitR = rot.x;
    hitT = (n.y != 0 ? 0 : 90) - rot.x;
    hitT -= 180 * (float)Math.Round(hitT / 180);
    hitW = tumble ? Cl((hitDeep - 0.11f) / 0.11f, 0, 1) : 0;
    K.Trace1(this);
    if (n.y > 0) bounces++;
    else wallHits++;
    if (hitV > 130) K.Impact(this, n, at, hitV);
    Press(0);
  }
  // against the surface, k = how far through the bounce
  void Press(float k) {
    float deep = hitDeep * (float)Math.Sin(Math.Min(1, k) * Math.PI), d = Ext(hitN) * (1 - deep), a =
        1 / (1 - deep) - 1;
    if (hitN.x != 0) {
      X = hitAt - hitN.x * d;
      dfA.Snap(-a);
    } else {
      Y = hitAt - hitN.y * d + 7.5f * u;
      dfA.Snap(a);
    }
    dfB.Snap(0);
  }
  void Squashed(float h) {
    hitK += h / hitD;
    if (hitN.x != 0) {
      Y += VY * h * 0.6f;
      float top = mon.scr.Top + 8 * u, low = mon.ground - 4 * u;
      if (Mid.y < top) Y = top + 7.5f * u;
      if (Mid.y > low) Y = low + 7.5f * u;
    } else {
      X += VX * h * 0.6f;
      float ex = Ext(new V(1, 0));
      int side = VX < 0 ? -1 : 1;
      float edge = side < 0 ? mon.scr.Left : mon.scr.Right;
      if ((X + side * ex - edge) * side > 0) {
        Mon o = K.Beside(mon, side, Mid.y);
        if (o == null) X = edge - side * ex;
        else if ((X - edge) * side > 0) {
          SetMon(o);
          crossings++;
        }
      }
    }
    Press(hitK);
    if (hitN.y != 0) WithinX();
    else WithinY();
    if (hitK < 1) return;
    hitK = -1;
    // off again: a little slower each time, the surface grips the spin
    float e = bounceE * (1 - 0.011f * Math.Min(20, bounces + wallHits)) * Cl(0.55f + hitV / 700, 0.55f, 1), vn =
        hitV * e;
    float sg = hitN.y > 0 ? 1 : hitN.y < 0 ? -1 : 0;
    dfA.v = (hitN.x != 0 ? 1 : -1) * Cl(hitV / 90, 1, 22);
    if (sg != 0) {
      VY = -hitN.y * vn;
      if (tumble) {
        float slip = SpinFor(VX) * sg - av;
        av += slip * 0.6f;
        VX = VX * 0.985f - slip * 0.05f * sg;
      } else VX *= aimed ? 0 : 0.7f;
    } else {
      VX = -hitN.x * vn;
      if (tumble) {
        float slip = SpinFor(VY) * -hitN.x - av;
        av += slip * 0.5f;
        VY += slip * 0.05f * hitN.x;
      }
    }
    // a round end throws him outward
    if (hitPush != 0) {
      VX += hitPush * (70 + 0.55f * hitV);
      if (Math.Abs(hitPush) > 0.35f && VX * hitPush < 90) VX = Math.Sign(hitPush) * 90;
      VY *= 1 - 0.3f * Math.Abs(hitPush);
    }
    // out of bounce: rolls
    if (hitN.y > 0 && (vn < 62 && Math.Abs(hitPush) < 0.35f)) {
      ball = false;
      rolling = tumble || Math.Abs(VX) > 30;
      VY = 0;
      landedFell = Y - fallFrom;
      if (hitP != null) {
        surf = "win";
        winH = hitP.w.h;
        winR = hitP.w.r;
        spanL = hitSpan[0];
        spanR = hitSpan[1];
        Y = winR.Top;
        BarStart();
      } else {
        surf = "ground";
        winH = IntPtr.Zero;
        Y = mon.ground;
      }
      Log("ball down after " + bounces + "+" + wallHits + " bounces, " + (K.tNow - ballAt).ToString("0.0") + " s");
      q.v -= 2;
      justLanded = false;
      landedHard = false;
    }
  }
  // along the floor or a window top, slower and slower
  void Roll(float dt) {
    float fr = 150 + 0.55f * Math.Abs(VX);
    VX = Math.Abs(VX) <= fr * dt ? 0 : VX - Math.Sign(VX) * fr * dt;
    X += VX * dt;
    spun += Math.Abs(av) * dt / 360;
    if (tumble) {
      float w = Cl(VX / (6.4f * u) * 57.3f, -1100, 1100), side = Math.Abs((float)Math.Sin(Rad(rot.x * 2)));
      av += (w * (1.25f - 0.5f * side) - av) * Math.Min(1, dt * 16);
    }
    if (surf == "win") {
      if (X < spanL - 3 * u || X > spanR + 3 * u) RollOff();
    } else {
      if (Bx.bar.open) ToyWall();
      int side = VX < 0 ? -1 : 1;
      float ex = 6 * u, edge = side < 0 ? mon.scr.Left : mon.scr.Right;
      if ((X + side * ex - edge) * side > 0) {
        Mon o = K.Beside(mon, side, Y - 7 * u);
        if (o == null) {
          X = edge - side * ex;
          if (Math.Abs(VX) > 40) {
            dfA.v = -6;
            K.Impact(this, new V(side, 0), edge, Math.Abs(VX));
          }
          VX *= -0.55f;
          wallHits++;
        } else if ((X - edge) * side > 0) {
          SetMon(o);
          crossings++;
        }
      }
    }
    if (Math.Abs(VX) < 13) {
      rolling = false;
      VX = 0;
    }
  }
  public void RollOff() {
    bool bar = BarEye.IsBar(winH) || Movie.Ours(winH);
    rolling = false;
    ball = true;
    surf = "air";
    skipH = winH;
    skipAt = K.tNow;
    winH = IntPtr.Zero;
    VY = 0;
    hitK = -1;
    fallFrom = Y;
    tumble = true;
    barOut = false;
    if (bar) {
      VY = -40 * s;
      VX = Math.Sign(VX) * Math.Max(Math.Abs(VX), 100 * s);
    }
    Log("rolls off the edge");
  }

  // in flight he stretches along his path, after a hit he wobbles
  void Deform(float dt) {
    if (hitK >= 0) return;
    float a = 0, b = 0;
    if (surf == "air" && ball) {
      float sp = (float)Math.Sqrt(VX * VX + VY * VY);
      if (sp > 60) {
        float k = Cl((sp - 700) / 9000, 0, 0.2f);
        a = k * (VX * VX - VY * VY) / (sp * sp);
        b = k * 2 * VX * VY / (sp * sp);
      }
    } else if (surf == "held") a = -Cl((Math.Abs(swV) - 4) * 0.012f, 0, 0.12f);
    dfA.To(a, 9, 0.3f, dt);
    dfB.To(b, 9, 0.45f, dt);
    dfA.x = Cl(dfA.x, -0.95f, 0.95f);
    dfB.x = Cl(dfB.x, -0.95f, 0.95f);
  }
  bool Bent { get { return dfA.x * dfA.x + dfB.x * dfB.x > 0.0012f; } }
  // splat: squashed hard he lies flat against what he hit, in the picture; the next moment he goes on turning where he was
  bool FlatOn { get { return hitK >= 0 && hitW > 0.7f && Math.Abs(dfA.x) > 0.17f; } }
  // turned = as he is drawn now. Askew to him it only bends him a little, or he would become a rhomb
  Matrix BendM(float turn) {
    float a = (float)Math.Sqrt(dfA.x * dfA.x + dfB.x * dfB.x), th = 0.5f * (float)Math.Atan2(dfB.x, dfA.x);
    a = Math.Min(a, Lerp(0.95f, 0.22f, Ease(1.3f * Math.Abs((float)Math.Sin(2 * (Rad(turn) - th))))));
    float k = 1 + a, c = (float)Math.Cos(th), n = (float)Math.Sin(th), m11 = c * c * k + n * n / k, m12 =
        c * n * (k - 1 / k), m22 = n * n * k + c * c / k;
    if (Math.Abs(m12) < 0.004f) m12 = 0;
    V o = Mid;
    return new Matrix(m11, m12, m12, m22, o.x - (m11 * o.x + m12 * o.y), o.y - (m12 * o.x + m22 * o.y));
  }

  // ---------- where it has just been: for catching, and for the streak behind it ----------
  const int TN = 72;
  readonly float[] trX = new float[TN], trY = new float[TN];
  readonly double[] trT = new double[TN];
  int trN;
  public void TraceAdd(double t) {
    V c = surf == "air" && ball || surf == "held" ? Mid : Centre;
    int i = trN % TN;
    trX[i] = c.x;
    trY[i] = c.y;
    trT[i] = t;
    trN++;
  }
  public void TraceClear() { trN = 0; }
  static float SegDist(float px, float py, float ax, float ay, float bx, float by) {
    float dx = bx - ax, dy = by - ay, l = dx * dx + dy * dy, k = l < 1e-4f ? 0
        : Cl(((px - ax) * dx + (py - ay) * dy) / l, 0, 1);
    dx = px - ax - dx * k;
    dy = py - ay - dy * k;
    return (float)Math.Sqrt(dx * dx + dy * dy);
  }
  // how close its path came to a point: from "back" seconds ago until "ahead" seconds from now
  public float PathDist(PointF p, double t, double back, float ahead) {
    V c = ball ? Mid : Centre;
    float best = SegDist(p.X, p.Y, c.x, c.y, c.x, c.y);
    float lx = c.x, ly = c.y;
    for (int k = 0; k < TN - 1 && k < trN; k++) {
      int i = (trN - 1 - k) % TN;
      best = Math.Min(best, SegDist(p.X, p.Y, trX[i], trY[i], lx, ly));
      lx = trX[i];
      ly = trY[i];
      if (t - trT[i] > back) break;
    }
    if (ahead > 0) {
      V v = ball ? new V(VX, VY) : Vel;
      float g = surf == "air" ? ball ? BG(mon) : G(s) : 0, x = c.x, y = c.y;
      for (int k = 1; k <= 4; k++) {
        float e = ahead * k / 4, nx = c.x + v.x * e, ny = c.y + v.y * e + g * e * e / 2;
        if (ny > mon.ground) ny = mon.ground;
        best = Math.Min(best, SegDist(p.X, p.Y, x, y, nx, ny));
        x = nx;
        y = ny;
      }
    }
    return best;
  }
  public float CatchR {
    get {
      float z = u / 1.333f, sp = ball ? (float)Math.Sqrt(VX * VX + VY * VY) : Vel.Len;
      return ball ? Cl(30 * z + sp * 0.042f, 34 * z, 165) : surf == "wall" ? 15 * z
          : Cl(15 * z + sp * 0.05f, 15 * z, 80);
    }
  }
  // three little speed lines behind him, drawn like the rest of him: whole pixels, thinning out to dots at the far end
  void Streak(Graphics g) {
    if (!ball || hitK >= 0) return;
    float sp = (float)Math.Sqrt(VX * VX + VY * VY);
    if (sp < 800 || trN < 4) return;
    double t = K.tNow;
    V c = Mid, d = new V(VX / sp, VY / sp), n = new V(-d.y, d.x);
    float len = Cl(sp * 0.02f, 14, 46) * e, born = (float)(t - landAt) * sp;
    g.SmoothingMode = SmoothingMode.None;
    Color a = Ink.H("#FFD9A0"), b = Ink.OR_L;
    for (int i = -1; i <= 1; i++) {
      float l0 = (i == 0 ? 10.5f : 8.5f) * u, l1 = l0 + len * (i == 0 ? 1 : i < 0 ? 0.55f : 0.7f), off = i * 4.6f * u;
      int lx = int.MinValue, ly = 0, cnt = 0;
      for (float q = l0; q < l1; q += 0.5f * e) {
        if (bounces + wallHits > 0 && q > born) break;
        int x = Rd((c.x + n.x * off - d.x * q) / e) * e, y = Rd((c.y + n.y * off - d.y * q) / e) * e;
        if (x == lx && y == ly) continue;
        lx = x;
        ly = y;
        cnt++;
        float k = (q - l0) / (l1 - l0);
        if (k > 0.45f && cnt % 2 == 0 || k > 0.75f && cnt % 4 != 1) continue;
        Ink.R(g, k < 0.3f ? b : a, x, y, e, e);
        if (i == 0 && k < 0.5f)
          Ink.R(g, b, Math.Abs(d.x) > Math.Abs(d.y) ? x : x + e, Math.Abs(d.x) > Math.Abs(d.y) ? y + e : y, e, e);
      }
    }
    g.SmoothingMode = SmoothingMode.AntiAlias;
  }

  // ---------- in the hand ----------
  const int HN = 24;
  readonly float[] hvX = new float[HN], hvY = new float[HN];
  readonly double[] hvT = new double[HN];
  int hvN;
  float holdIn = 0.16f;
  public double holdUntil;
  void HandTrack() {
    int i = hvN % HN;
    hvX[i] = K.cur.X;
    hvY[i] = K.cur.Y;
    hvT[i] = K.tNow;
    hvN++;
  }
  // how fast the hand was going when it let go: the last few hundredths of a second, helped by the best moment just
  // before (people open the hand a touch late)
  V Flick() {
    double t = K.tNow;
    int n = Math.Min(hvN, HN);
    if (n < 2) return new V(0, 0);
    int e0 = (hvN - 1) % HN;
    V last = new V(0, 0), top = new V(0, 0);
    bool got = false;
    for (int k = 1; k < n; k++) {
      int i = (hvN - 1 - k) % HN;
      double dt = t - hvT[i];
      if (dt > 0.12) break;
      if (dt >= 0.038 && !got || k == n - 1 && !got) {
        got = true;
        last = new V((hvX[e0] - hvX[i]) / (float)Math.Max(0.01, dt), (hvY[e0] - hvY[i]) / (float)Math.Max(0.01, dt));
      }
      for (int j = k + 1; j < n; j++) {
        int m = (hvN - 1 - j) % HN;
        double d2 = hvT[i] - hvT[m];
        if (t - hvT[m] > 0.12) break;
        if (d2 < 0.024) continue;
        V v = new V((hvX[i] - hvX[m]) / (float)d2, (hvY[i] - hvY[m]) / (float)d2);
        if (v.Len > top.Len) top = v;
        break;
      }
    }
    V r = last;
    float lt = top.Len, ll = last.Len;
    if (lt > ll * 1.05f && ll > 90) {
      float same = Cl((top.x * last.x + top.y * last.y) / (lt * ll), 0, 1);
      r = last * (1 - 0.85f * same) + top * (0.85f * same);
    }
    float l = r.Len;
    if (l > 6500) r = r * (6500 / l);
    return r;
  }
  public void CatchSwing(V v) {
    float Len = 11.5f * u, t = v.x * (float)Math.Cos(swA) - v.y * (float)Math.Sin(swA);
    swV = Cl(t / Len * 0.3f, -13, 13);
    V c = Mid;
    float dx = c.x - K.cur.X, dy = c.y - K.cur.Y;
    holdIn = Cl((float)Math.Sqrt(dx * dx + dy * dy) / 1500, 0.045f, 0.12f);
    dfA.v += Cl(v.Len / 260, 0, 9) * (Math.Abs(v.x) > Math.Abs(v.y) ? -1 : 1);
  }
}

partial class PetBrain {
  // ---------- pressing and catching ----------
  public bool clickEdge, pad;
  double pressAt = -99, letGoAt = -99;
  bool pressUsed = true, leftWas;
  public double caughtAt = -99;
  public int throwsLately;
  public double lastThrow = -9999;
  // a press this much after he went past, or this much before he gets there, still counts
  const double LATE = 0.16, EARLY = 0.24;
  public void Trace1(Buddy b) { b.TraceAdd(tNow); }
  bool Catchable(Buddy b) { return b.surf == "air" || b.surf == "wall" && b.Out; }
  void CatchStep(double t) {
    bool down = W.LeftDown();
    if (clickEdge) {
      pressAt = t;
      pressUsed = panelOpen && panelR.Contains(cur) || InBar(cur) || Box.Hands;
    }
    if (leftWas && !down) letGoAt = t;
    leftWas = down;
    pad = false;
    Buddy best = null;
    float bd = 1e9f;
    foreach (Buddy b in new Buddy[] { A, B }) {
      if (b.surf == "none" || b.surf == "inside") {
        b.TraceClear();
        continue;
      }
      b.TraceAdd(t);
      if (b.surf == "held") {
        pad = true;
        continue;
      }
      if (!clickEdge && b.Towed || !C.grabPet || !Catchable(b) || leaving && b.Is("leave") && b.surf != "air"
          || b.Is("arrive") && t < appearAt + 0.1)
        continue;
      if (!b.ball && Box.ForToys(cur) && !OverPet(b, cur, 2)) continue;
      float r = b.CatchR;
      double late = b.ball ? LATE : 0.08;
      if (b.PathDist(cur, t, late, b.ball ? 0.18f : 0.02f) < (b.ball ? r + 16 : r)) pad = true;
      if (pressUsed) continue;
      float d = clickEdge ? b.PathDist(cur, t, late, 0.02f) : t - pressAt < EARLY && (down || t - letGoAt < 0.08)
          ? b.PathDist(cur, t, 0.02, 0) / 0.9f : 1e9f;
      if (d < r && d < bd) {
        bd = d;
        best = b;
      }
    }
    if (best != null) {
      pressUsed = true;
      Catch(best);
    }
    // pressing on him for a moment without moving also picks him up
    if (down && !pressUsed && t - pressAt > 0.26 && t - pressAt < 0.6) {
      foreach (Buddy b in new Buddy[] { B, A })
        if (b.OnSurf && !b.Towed && OverPet(b, cur, 2)) {
          pressUsed = true;
          UserGrab(cur);
          break;
        }
    }
  }
  public int catchTries;
  void Catch(Buddy b) {
    cb = b;
    V v = b.ball ? new V(b.VX, b.VY) : b.Vel;
    bool wasBall = b.ball;
    if (b.Is("arrive") && !b.arrived) {
      b.arrived = true;
      Out.Enqueue("landed");
    }
    if (duo != null && !Box.Far(b)) EndDuo();
    if (wasBall) b.catches++;
    else b.catches = 0;
    caughtAt = tNow;
    b.Hush();
    int c = b.catches;
    b.Log("caught" + (wasBall ? " in the air " + c : ""));
    b.Do("held", 3, b.CaughtAct(v.Len, wasBall));
    b.GrabBy();
    b.CatchSwing(v);
    b.holdUntil = tNow + 0.13;
    if (LifeOn) {
      Life.Bump(wasBall ? "catches" : "picked", 1);
      if (c >= 3) Life.Record("juggle", c);
    }
  }
  // the outside of a window that he would fly into between x0 and x1 at height y, coming across the bare desktop
  public PetWin SideHit(float x0, float x1, float y, int side) {
    for (int i = 0; i < wins.Count; i++) {
      PetWin w = wins[i];
      if (!w.perchable || w.max || w.bar || Movie.Ours(w.h)) continue;
      float edge = side > 0 ? w.r.Left : w.r.Right;
      if ((edge - x0) * side < -1 || (x1 - edge) * side < 0 || y < w.r.Top + 5 * u || y > w.r.Bottom) continue;
      if (Covered(edge - side * 5, y, wins.Count) || Covered(edge + side * 4, y, i)) continue;
      return w;
    }
    return null;
  }
  // little bits fly off where he hits
  public void Impact(Buddy b, V n, float at, float v) {
    Buddy keep = cb;
    cb = b;
    float k = Cl(v / 2400, 0, 1), z = Math.Max(1, s * 2);
    V c = b.Mid;
    float x = n.x != 0 ? at : c.x, y = n.y != 0 ? at : c.y;
    int m = 2 + (int)(k * 7), own = PUFF + puffN++ % 8;
    for (int i = 0; i < m; i++) {
      float d = i % 2 == 0 ? 1 : -1, sp = Rnd(40, 90 + 260 * k);
      PFx f = Fx(k > 0.35f && i < 3 ? "spark" : "dust", x + (n.y != 0 ? d * Rnd(4, 10) * z : -n.x * 2), y +
          (n.x != 0 ? d * Rnd(4, 10) * z : -n.y * 1));
      if (n.y != 0) {
        f.vx = d * sp;
        f.vy = -n.y * Rnd(4, 40 + 70 * k);
      } else {
        f.vy = d * sp;
        f.vx = -n.x * Rnd(4, 40 + 70 * k);
      }
      f.own = own;
      f.drag = 5;
      f.life = Rnd(0.22, 0.42);
      f.size = Rnd(0.6, 1);
    }
    cb = keep;
  }
  // each hit keeps its own little picture, so nothing has to stretch across the screen
  public const int PUFF = 40;
  int puffN;
  // the monitor's own frame rate
  public bool Full { get { return A.ball || B.ball || A.surf == "held" || B.surf == "held" || pad; } }
}
