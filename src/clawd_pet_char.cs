// Clawd the desktop pet, the toy box: what the big green thing leaves on them. Right after the bang he is black from head to foot
// (Sooty in clawd_pet_nuke.cs). He shakes himself, and then he stays charred: more than two thirds of him are burnt,
// the brown edge counted, from the top down and
// from the feet up, with a brown edge. His middle comes back first, and from there it goes outwards for twenty minutes. Under 15 % there
// is no speck left to look at: one last shake, and he is clean.
//   ToyBox.burnt   when each of them was burnt (Clawd 1, Clawd 2; 0 = he is clean). In the memory with @boom, so it outlives a restart
//   Burn           paints it on his sheet before that is turned, so it is a part of him: it leans, tumbles and turns round with him
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

partial class ToyBox {
  public readonly double[] burnt = new double[2];
}

partial class Buddy {
  public const float CHAR = 0.76f, CHARLAST = 0.15f;
  public const double CHARSEC = 1200;
  // how much of him is burnt so long after it
  public static float Charred(double age) { return CHAR - (CHAR - CHARLAST) * Cl((float)(age / CHARSEC), 0, 1); }
  public string sootHat;
  bool shookOff;
  double Burnt {
    get { return Bx.burnt[who - 1]; }
    set {
      Bx.burnt[who - 1] = value;
      Bx.dirty = true;
    }
  }
  public void GetSooty() {
    soot = 1;
    Burnt = Now;
    sootHat = hat;
    shookOff = false;
  }
  public void GetClean() {
    if (Burnt > 0) Burnt = 0;
    soot = 0;
    sootHat = null;
  }

  public void SootStep(float dt) {
    if (Bx.boom != null) return;
    if (Burnt <= 0) {
      if (soot > 0) {
        soot -= dt * 0.35f;
        if (soot < 0.14f) {
          soot = 0;
          sootHat = null;
        }
      }
      return;
    }
    // he has yet to shake himself (Accident). If that is broken off, it comes off a little later by itself
    double age = Now - Burnt;
    if (age < -60 || soot == 0 && age > 7200) {
      GetClean();
      return;
    }
    if (soot > 0.97f && !shookOff && age < 60) return;
    float to = Charred(age);
    soot = soot > 0 && soot > CHAR + 0.01f ? Math.Max(to, soot - dt * 0.35f) : to;
    // nobody there: it wears off by itself, and it is not what he comes home to
    if (!Free || !OnSurf || away || bub != null || K.duo != null) return;
    if (K.Gone) {
      if (age > CHARSEC) GetClean();
      return;
    }
    if (Now - K.backT < 90) return;
    if (age > CHARSEC) {
      K.MyTurn(this);
      Over("char", LastShake());
      K.MyTurn(null);
      return;
    }
    if (age > 60 && soot > 0.22f && K.Ready("boom.char", 280) && Chance(dt / 70)) {
      K.Used("boom.char");
      K.MyTurn(this);
      Over("char", Speak("boom.char", 2.2));
      K.MyTurn(null);
    }
  }
  // like a wet dog: what is loose flies off, the rest is burnt in (Charred)
  public IEnumerator<object> Wet(float sec) {
    double t0 = Now, nf = 0, nc = 0;
    P.eyes = "closed";
    while (Now - t0 < sec) {
      float e = (float)(Now - t0);
      P.bx = 0.9f * Sin2(e * 44);
      P.lean = 5 * Sin2(e * 31);
      if (e > nf) {
        nf = e + 0.045;
        V c = Centre;
        PFx f = K.Fx("smoke", c.x + Rnd(-9, 9) * u, c.y + Rnd(-5, 5) * u);
        f.vx = Rnd(-70, 70) * s;
        f.vy = Rnd(-50, 10) * s;
        f.drag = 2;
        f.life = Rnd(0.4, 0.9);
        f.size = Rnd(0.4, 0.9);
      }
      if (e > nc) {
        nc = e + 0.06;
        PFx f = K.Fx("crumb", X + Rnd(-7, 7) * u, Head.y + Rnd(0, 7) * u);
        f.vx = Rnd(-90, 90) * s;
        f.vy = -Rnd(10, 80) * s;
        f.g = 260 * s;
        f.drag = 2;
        f.life = Rnd(0.4, 0.8);
        f.size = Rnd(1, 2);
        f.floor = Y;
        f.col = Ink.H("#2B2B33");
      }
      yield return null;
    }
    P.bx = P.lean = 0;
    P.eyes = null;
  }
  public System.Collections.IEnumerator ShakeOff(float wait) {
    yield return wait;
    shookOff = true;
    IEnumerator<object> w = Wet(1.1f);
    double t0 = Now;
    while (w.MoveNext()) {
      soot = Math.Max(CHAR, 1 - 0.4f * (float)(Now - t0));
      yield return null;
    }
    soot = CHAR;
    yield return 0.3f;
  }
  System.Collections.IEnumerator LastShake() {
    IEnumerator<object> w = Wet(0.8f);
    double t0 = Now;
    bool off = false;
    while (w.MoveNext()) {
      if (!off && Now - t0 > 0.35) {
        off = true;
        GetClean();
      }
      yield return null;
    }
    GetClean();
    yield return 0.3f;
    P.eyes = "happy";
    SayV("boom.clean");
    yield return 2.0f;
    P.eyes = null;
  }

  // ---------- where he is burnt ----------
  // Round him it is 44 Clawd pixels: his face -7 to 7, a side of 8, his back of 14, the other side of 8. Two lines go round, one down from
  // the top and one up from the feet, both in long soft waves. What lies above the one or under the other is burnt, so there are never
  // any loose specks. Each eye lies in a patch that is burnt or clean as a whole
  const float TOPLINE = 7.0f, UP = 3.3f;
  static float Wave(float a, int w, int k) {
    double t = a * 2 * Math.PI / 44;
    return w == 1 ? k == 0 ? 1 + 0.10f * S2(t + 0.6) + 0.20f * S2(3 * t + 2.2) + 0.10f * S2(5 * t + 0.4) : 1 +
        0.16f * S2(2 * t + 1.0) + 0.24f * S2(4 * t + 3.4) : k == 0 ? 1 + 0.10f * S2(t + 3.4) +
        0.20f * S2(3 * t + 5.5) + 0.10f * S2(4 * t + 1.2) : 1 + 0.16f * S2(2 * t + 4.0) + 0.24f * S2(4 * t + 0.6);
  }
  static float S2(double v) { return (float)Math.Sin(v); }
  static float Field0(float a, float deep, float up, int w) {
    return Math.Min(deep / (TOPLINE * Wave(a, w, 0)), up / (UP * Wave(a, w, 1)));
  }
  // small = burnt for long
  static float Field(float a, float deep, float up, int w) {
    // the last of it is one even rim along the top
    float v = Field0(a, deep, up, w);
    for (int i = -1; i < 2; i += 2) {
      float x = (a - i * 2.8f) / 3.0f, y = (deep - 3.6f) / 3.2f, d = (float)Math.Sqrt(x * x + y * y);
      if (d < 1) v += (Field0(i * 2.8f, 3.4f, 8.6f, w) - v) * Ease((1 - d) / 0.28f);
    }
    return deep < 1.5f ? Math.Min(v, 0.05f + deep * 0.01f) : v;
  }
  static readonly float[][] sorted = new float[2][];
  // the value under which exactly this part of him, seen from the front, is burnt
  static float Level(float k, int w) {
    float[] l = sorted[w - 1];
    if (l == null) {
      List<float> v = new List<float>();
      for (float y = 0.125f; y < 12; y += 0.25f)
        for (float x = -6.875f; x < 7; x += 0.25f)
          if (y < 9 || Math.Abs(Math.Abs(x) - 5.5f) < 1 || Math.Abs(Math.Abs(x) - 2) < 1)
            v.Add(Field(x, y, 12 - y, w));
      v.Sort();
      l = sorted[w - 1] = v.ToArray();
    }
    return l[Math.Max(0, Math.Min(l.Length - 1, (int)(k * l.Length)))];
  }
  static readonly int[] EDGE = { unchecked((int)0xFF3B2620), unchecked((int)0xFF6B391E), unchecked((int)0xFFB0581C) };
  readonly HashSet<int> burn = new HashSet<int>();
  bool Burning { get { return soot > 0.01f && soot <= 0.97f && skin == null && !Mark; } }
  // a little lighter than right after the bang: on a dark window he must not get lost
  static int Coal(int v) {
    float l = (v >> 16 & 255) * 0.3f + (v >> 8 & 255) * 0.59f + (v & 255) * 0.11f;
    return unchecked((int)0xFF000000) | (l < 42 ? 0x1C181C : l < 105 ? 0x2A2528 : l < 128 ? 0x352F32 : l < 170
        ? 0x443D40 : 0x625A5B);
  }
  // 0 = not his skin; else 16 = body and legs, 32 and 48 = his arms, and 1 clean, 2 burnt, 3 an arm that is only brown any more
  static byte[] burnMap;
  void Burn(int[] px, int S, int l, int t, int r, int m, int hx, int hy, int high) {
    burn.Clear();
    if (burnMap == null || burnMap.Length < S * S) burnMap = new byte[S * S];
    byte[] pt = burnMap;
    float lv = Level(soot, who), w = u * sX, uy = Math.Max(0.01f, high / 9f), c = Cos, n = Math.Abs(Sin), ac =
        Math.Max(0.02f, Math.Abs(c)), mm = M, b = 7 * Math.Abs(c), n1 = Math.Max(0.02f, n);
    bool plus = Sin > 0;
    bool[] over = { ArmNow(0).over, ArmNow(1).over };
    for (int y = t; y <= m; y++)
      for (int x = l; x <= r; x++) {
        int i = y * S + x, v = px[i];
        pt[i] = 0;
        if (v == 0) continue;
        float deep = (y + 0.5f - (hy - high)) / uy, q = (x + 0.5f - hx) / w;
        if (!global::Skin.His(v)) {
          if (hat != null && hat == sootHat && deep < 1) px[i] = Coal(v);
          continue;
        }
        int arm = -1;
        for (int k = 0; k < 2; k++) {
          Rectangle g = armR[k];
          if (g.Width > 0 && x >= hx + g.Left && x < hx + g.Right && y >= hy + g.Top && y < hy + g.Bottom
              && (over[k] || Math.Abs(q) > b + 4 * n))
            arm = k;
        }
        // an arm is burnt as a whole
        if (arm >= 0) {
          float k = soot - ((arm == 0) == (who == 1) ? 0.32f : 0.48f);
          pt[i] = (byte)(32 + 16 * arm + (k > 0.03f ? 2 : k > 0 ? 3 : 1));
          continue;
        }
        float s0;
        if (q >= mm - b && q <= mm + b)
          s0 = c >= 0 ? (q - mm) / ac : plus ? -15 - (mm + b - q) / ac : 15 + (q - mm + b) / ac;
        else if (q < mm - b) s0 = c >= 0 ? -7 - (mm - b - q) / n1 : 15 - (mm - b - q) / n1;
        else s0 = c >= 0 ? 7 + (q - mm - b) / n1 : -15 + (q - mm - b) / n1;
        if (s0 < -29) s0 = -29;
        if (s0 > 29) s0 = 29;
        // a leg goes evenly
        float up = 12 - deep;
        if (y >= hy) {
          up = 3;
          for (int k = 0; k < 4; k++) {
            Rectangle g = legR[k];
            if (g.Width > 0 && x >= hx + g.Left && x < hx + g.Right && y < hy + g.Bottom) {
              up = Math.Min(up, (hy + g.Bottom - y - 0.5f) / u);
              s0 = Place(k);
            }
          }
        }
        pt[i] = (byte)(Field(s0, Math.Max(0, deep), up, who) < lv ? 18 : 17);
      }
    Even(pt, S, l, t, r, m, hy, 18, 17, 9);
    Even(pt, S, l, t, r, m, hy, 17, 18, 5);
    int wide = u < 2.4f ? 1 : u < 4 ? 2 : 3;
    for (int y = t; y <= m; y++)
      for (int x = l; x <= r; x++) {
        int i = y * S + x, p = pt[i];
        if (p == 0) continue;
        int z;
        if ((p & 15) == 3) z = EDGE[1];
        else if (p == 34 || p == 50) z = Coal(px[i]);
        else if (p == 17) {
          if (!Next(pt, S, x, y, l, t, r, m, 1, 18)) continue;
          z = EDGE[2];
        } else if (p == 18)
          z = Next(pt, S, x, y, l, t, r, m, (wide + 1) / 2, 17) ? EDGE[1] : wide > 1
              && Next(pt, S, x, y, l, t, r, m, wide, 17) ? EDGE[0] : Coal(px[i]);
        else continue;
        px[i] = z;
        burn.Add(z);
      }
  }
  // the ends of the waves can leave a few pixels on their own at the lower edge of his body: a piece that small goes with what is around it
  static int[] pile;
  static void Even(byte[] pt, int S, int l, int t, int r, int m, int hy, int what, int to, int least) {
    if (pile == null || pile.Length < S * S) pile = new int[S * S];
    for (int y = t; y <= m && y < hy; y++)
      for (int x = l; x <= r; x++) {
        if (pt[y * S + x] != what) continue;
        int n = 0, k = 0;
        bool low = false, by = false;
        pile[n++] = y * S + x;
        pt[y * S + x] |= 64;
        while (k < n) {
          int j = pile[k++], jx = j % S, jy = j / S;
          if (jy >= hy) low = true;
          if (jx > l && pt[j - 1] == to || jx < r && pt[j + 1] == to || jy > t && pt[j - S] == to || jy < m
              && pt[j + S] == to)
            by = true;
          if (jx > l && pt[j - 1] == what) {
            pt[j - 1] |= 64;
            pile[n++] = j - 1;
          }
          if (jx < r && pt[j + 1] == what) {
            pt[j + 1] |= 64;
            pile[n++] = j + 1;
          }
          if (jy > t && pt[j - S] == what) {
            pt[j - S] |= 64;
            pile[n++] = j - S;
          }
          if (jy < m && pt[j + S] == what) {
            pt[j + S] |= 64;
            pile[n++] = j + S;
          }
        }
        if (n < least && by && !low) for (k = 0; k < n; k++) pt[pile[k]] = (byte)(to | 128);
      }
    for (int y = t; y <= m; y++) for (int x = l; x <= r; x++) pt[y * S + x] &= 63;
  }
  static bool Next(byte[] pt, int S, int x, int y, int l, int t, int r, int m, int far, int p) {
    for (int d = 1; d <= far; d++)
      if (x - d >= l && pt[y * S + x - d] == p || x + d <= r && pt[y * S + x + d] == p || y - d >= t
          && pt[(y - d) * S + x] == p || y + d <= m && pt[(y + d) * S + x] == p)
        return true;
    return false;
  }
  // on black his eyes are light, and the glint in them is black: each eye as a whole, whatever most of it lies on
  bool Lights(int[] pic, int w, int h, int x0, int y0, int S) {
    if (burn.Count == 0) return false;
    int on = 0, all = 0;
    for (int j = 0; j < h; j++)
      for (int i = 0; i < w; i++) {
        if ((pic[2 + j * w + i] & unchecked((int)0xFF000000)) == 0) continue;
        int X1 = x0 + i, Y1 = y0 + j;
        if (X1 < 0 || Y1 < 0 || X1 >= S || Y1 >= S) continue;
        int un = outPx[Y1 * S + X1];
        bool bu = burn.Contains(un);
        if (!bu && !Skin(un)) continue;
        all++;
        if (bu && un != EDGE[2]) on++;
      }
    return on * 2 > all;
  }
  static int EyeOn(bool light, int v) {
    if (!light) return v;
    int r = v >> 16 & 255, g = v >> 8 & 255, b = v & 255;
    return r < 64 && g < 64 && b < 72 ? unchecked((int)0xFFFFF3DC) : r > 230 && g > 230 && b > 230
        ? unchecked((int)0xFF1C181C) : v;
  }
}
