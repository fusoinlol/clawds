// Clawd the desktop pet, the toy box: the big one. A picture over the whole monitor and nothing else: no window is moved, closed or
// changed, no file, no sound, no setting. Clicks and typing go through it (its window is made that way in the host).
//   Boom      what is on the screen at time t: a point of light, one soft swell of light, the wave that breaks the desktop into
//             shards, the cloud, burning bits, ash, silence. Everything on his own pixel grid (e x e screen pixels each).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;

// The cloud: 60 small pictures in src/pictures/cloud, eight a second. The same up to 34 colours in all of them
class BoomFilm {
  public const int N = 60, Fps = 8;
  public readonly int W, H;
  public readonly int[] Pal = new int[256];
  byte[] now;
  int which;
  public static BoomFilm Open() {
    try {
      return new BoomFilm();
    } catch {
      return null;
    }
  }
  BoomFilm() {
    using (Bitmap b = Files.BuiltIn("cloud.00.png")) {
      W = b.Width;
      H = b.Height;
      now = Pixels.Numbers(b, Pal);
    }
  }
  // for every dot of picture i its number in Pal
  public byte[] Frame(int i) {
    i = Math.Max(0, Math.Min(N - 1, i));
    if (i == which) return now;
    using (Bitmap b = Files.BuiltIn("cloud." + i.ToString("00") + ".png")) now = Pixels.Numbers(b, Pal);
    which = i;
    return now;
  }
}

class Boom : IDisposable {
  // seconds: the wave starts, the cloud starts, the desktop mends, the cloud turns to ash (its film ends at 8.0, the
  // first holes are there at 8.5: it must not stand still for longer), it is gone, all over
  public const float WAVE = 0.70f, FILM = 0.56f, HEAL = 6.6f, CRUMB = 7.3f, GONE = 12.8f, END = 18.8f;
  // somebody or something that stands in it: his picture in screen pixels, already drawn
  public class Actor {
    public int[] a;
    public int w, h, x, y;
    public bool soot = true;
  }
  class Shard {
    public float d, ux, uy, hit, kx, ky, rx, ry, heal;
    public int dx, dy, top = int.MaxValue, low = -1;
    public bool on;
    public readonly List<int> span = new List<int>(), edge = new List<int>();
  }
  // k: 1 spark, 2 burning lump, 3 smoke behind a lump, 4 dust along the ground, 5 ash, 6 spark in the stem, 7 splinter of the desktop
  struct Bit {
    public byte k;
    public float x, y, vx, vy, t0, life, s, ph;
    public int c;
  }
  static readonly int[] FIRE = Hexs("FFFBDC FFEC8E FFD04C FFA92C F97A1E DB4A1C A62B20 6E1B22 3F1420"), WARM =
      Hexs("2A1520 4A1E25 74302A A04B30 C96C3A E8934B FBBE6E"), DUST =
      Hexs("2B2228 43332F 604A3D 80654E A38463 C3A57D DDC49A"), ASH = Hexs("3A363C 5B565A 7F797A A7A09D CFC8C2");
  static int[] Hexs(string s) {
    string[] p = s.Split(' ');
    int[] r = new int[p.Length];
    for (int i = 0; i < r.Length; i++) r[i] = Convert.ToInt32(p[i], 16);
    return r;
  }

  public readonly int SW, SH, e, W, H, cx, cy;
  public float t;
  public readonly Bitmap Bmp;
  public readonly List<Actor> Cast = new List<Actor>();
  public bool HasStill { get { return still != null; } }
  static readonly int[] BAYER = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
  readonly int[] px;
  readonly OpenPicture paper;
  int[] still;
  readonly ushort[] dm, dl;
  readonly int far;
  readonly int[] lut, gap;
  readonly Shard[] sh;
  readonly List<Shard> order = new List<Shard>();
  readonly BoomFilm film;
  readonly byte[] crumb;
  readonly Bit[] bits = new Bit[4200];
  int bitN;
  readonly Random rnd;
  readonly float[] heap;
  float spawnAsh, spawnSpark;
  int filmAt = -1, wasCut;
  float ringR = -1;

  // x, floor: where it goes off, in screen pixels from the corner of this monitor. picture = the desktop now (screen pixels) or null
  public Boom(int sw, int shh, int e, float x, float floor, int[] picture, int seed) {
    SW = sw;
    SH = shh;
    this.e = e;
    W = (sw + e - 1) / e;
    H = (shh + e - 1) / e;
    cx = (int)(x / e);
    cy = (int)(floor / e);
    rnd = new Random(seed);
    still = picture;
    paper = new OpenPicture(SW, SH);
    px = paper.Dots;
    Bmp = paper.Bmp;
    dm = new ushort[W * H];
    dl = new ushort[W * H];
    int fx = Math.Max(cx, W - cx), fy = Math.Max(cy, H - cy);
    far = (int)Math.Sqrt(fx * fx + fy * fy) + 2;
    lut = new int[far + 1];
    gap = new int[far + 1];
    heap = new float[W];
    for (int y = 0; y < H; y++)
      for (int i = 0, q = y * W; i < W; i++, q++) {
        float a = i + 0.5f - cx, b = y + 0.5f - cy + 6;
        float dd = (float)Math.Sqrt(a * a + b * b);
        dm[q] = (ushort)Math.Min(far, dd);
        dl[q] = (ushort)Math.Max(0, Math.Min(far, dd + (BAYER[(y & 3) * 4 + (i & 3)] - 7.5f) * (0.5f + dd / 210)));
      }
    film = BoomFilm.Open();
    if (film != null) {
      crumb = new byte[film.W * film.H];
      float[] n1 = Noise(film.W, film.H, 26), n2 = Noise(film.W, film.H, 7);
      for (int i = 0; i < crumb.Length; i++) {
        float up = 1 - (float)(i / film.W) / film.H;
        crumb[i] = (byte)(255 * Math.Max(0, Math.Min(1, 0.46f * n1[i] + 0.26f * n2[i] +
            0.10f * (float)rnd.NextDouble() + 0.18f * (1 - up))));
      }
    }
    sh = Break();
    foreach (Shard s in sh) if (s != null) order.Add(s);
    order.Sort(delegate(Shard a, Shard b) { return b.d.CompareTo(a.d); });
  }
  // the desktop may be in the last picture too
  public void Dispose() {
    Drop();
    paper.Dispose();
  }
  // the desktop as it is now
  public void Picture(int[] p) {
    if (p != null && p.Length != SW * SH) {
      Array.Clear(p, 0, p.Length);
      p = null;
    }
    still = p;
  }
  // wiped, not only forgotten   // he touched something: the real desktop comes back at once
  public void Drop() {
    if (still != null) Array.Clear(still, 0, still.Length);
    still = null;
  }
  float[] Noise(int w, int h, int cell) {
    int gw = w / cell + 3;
    float[] g = new float[gw * (h / cell + 3)], r = new float[w * h];
    for (int i = 0; i < g.Length; i++) g[i] = (float)rnd.NextDouble();
    for (int y = 0; y < h; y++)
      for (int x = 0; x < w; x++) {
        float a = (float)(x % cell) / cell, b = (float)(y % cell) / cell;
        a = a * a * (3 - 2 * a);
        b = b * b * (3 - 2 * b);
        int q = y / cell * gw + x / cell;
        r[y * w + x] = (g[q] * (1 - a) + g[q + 1] * a) * (1 - b) + (g[q + gw] * (1 - a) + g[q + gw + 1] * a) * b;
      }
    return r;
  }
  float R(float a, float b) { return a + (b - a) * (float)rnd.NextDouble(); }
  static float Ease(float a, float b, float v) {
    v = (v - a) / (b - a);
    v = v < 0 ? 0 : v > 1 ? 1 : v;
    return v * v * (3 - 2 * v);
  }
  static float Wob(float v, int s) {
    return (float)(Math.Sin(v * 1.0 + s * 2.1) * 0.5 + Math.Sin(v * 1.73 + s * 5.3) * 0.32 +
        Math.Sin(v * 2.9 + s * 1.7) * 0.18);
  }
  // how far the wave has come, s seconds after its start
  public static float Reach(float s) { return s <= 0 ? 0 : 40 + 780 * (float)Math.Pow(s, 0.86); }
  static float When(float d) { return d <= 40 ? WAVE : WAVE + (float)Math.Pow((d - 40) / 780, 1 / 0.86); }

  // ---------- the desktop breaks like a pane that was hit at one point: small pieces near it, big ones far away ----------
  Shard[] Break() {
    const int M = 19;
    double s = 2 * Math.PI / 10.5;
    const double r0 = 13;
    int rings = (int)(Math.Log(far / r0) / s) + 3;
    Shard[] all = new Shard[rings * M];
    double[] ju = new double[all.Length], jv = new double[all.Length];
    for (int i = 0; i < all.Length; i++) {
      ju[i] = i / M + 0.5 + (rnd.NextDouble() - 0.5) * 0.78;
      jv[i] = i % M + 0.5 * (i / M & 1) + (rnd.NextDouble() - 0.5) * 0.78;
    }
    short[] id = new short[W * H];
    for (int y = 0; y < H; y++)
      for (int x = 0; x < W; x++) {
        double a = x + 0.5 - cx, b = y + 0.5 - cy, u =
            Math.Max(0.02, Math.Log(Math.Max(2, Math.Sqrt(a * a + b * b)) / r0) / s + 0.5), v =
            (Math.Atan2(b, a) / (2 * Math.PI) + 1) * M;
        int ku = (int)u, kv = (int)Math.Floor(v);
        double best = 1e9;
        int bi = 0;
        for (int i = Math.Max(0, ku - 1); i <= Math.Min(rings - 1, ku + 1); i++)
          for (int j = kv - 2; j <= kv + 1; j++) {
            int q = i * M + ((j % M) + M) % M;
            double du = (ju[q] - u) * 0.92, dv = jv[q] - v;
            dv -= Math.Round(dv / M) * M;
            double dd = Math.Abs(du) + Math.Abs(dv) + 0.35 * Math.Max(Math.Abs(du), Math.Abs(dv));
            if (dd < best) {
              best = dd;
              bi = q;
            }
          }
        id[y * W + x] = (short)bi;
      }
    for (int y = 0; y < H; y++)
      for (int x = 0; x < W; ) {
        int q = id[y * W + x], x0 = x;
        while (x < W && id[y * W + x] == q) x++;
        Shard c = all[q];
        if (c == null) all[q] = c = new Shard();
        c.span.Add(y);
        c.span.Add(x0);
        c.span.Add(x);
        c.top = Math.Min(c.top, y);
        c.low = Math.Max(c.low, y);
      }
    for (int y = 0; y < H; y++)
      for (int x = 0; x < W; x++) {
        int i = y * W + x, q = id[i];
        bool l = x > 0 && id[i - 1] != q || y > 0 && id[i - W] != q, d = x < W - 1 && id[i + 1] != q || y < H - 1
            && id[i + W] != q;
        if (l || d) {
          all[q].edge.Add(i);
          all[q].edge.Add(l ? 1 : 2);
        }
      }
    foreach (Shard c in all)
      if (c != null) {
        double sx = 0, sy = 0, n = 0;
        for (int i = 0; i < c.span.Count; i += 3) {
          int w = c.span[i + 2] - c.span[i + 1];
          sx += w * (c.span[i + 1] + c.span[i + 2]) * 0.5;
          sy += w * c.span[i];
          n += w;
        }
        float a = (float)(sx / n) - cx, b = (float)(sy / n) - cy;
        c.d = Math.Max(1, (float)Math.Sqrt(a * a + b * b));
        c.ux = a / c.d;
        c.uy = b / c.d;
        c.hit = When(c.d * 0.92f);
        float near = (float)Math.Exp(-c.d / 190);
        float ang = R(-0.7f, 0.7f), kx = c.ux * (float)Math.Cos(ang) - c.uy * (float)Math.Sin(ang), ky =
            c.ux * (float)Math.Sin(ang) + c.uy * (float)Math.Cos(ang), k = (6 + 15 * near) * R(0.7f, 1.3f), r =
            (2.2f + 8 * near) * R(0.5f, 1.4f);
        c.kx = kx * k;
        c.ky = ky * k;
        c.rx = kx * r + R(-1.2f, 1.2f);
        c.ry = ky * r + R(0.2f, 2.2f);
        c.heal = HEAL + 0.9f * (1 - c.d / far) + R(0, 0.35f);
      }
    return all;
  }

  // ---------- time ----------
  public void Step(float dt) {
    if (dt > 0.1f) dt = 0.1f;
    float was = t, trail = Math.Min(1, dt * 60);
    t += dt;
    ringR = t > WAVE && t < WAVE + 1.5f ? Reach(t - WAVE) : -1;
    foreach (Shard s in order) {
      s.on = false;
      s.dx = s.dy = 0;
      float a = t - s.hit;
      if (a <= 0) continue;
      float h = Ease(s.heal, s.heal + 0.5f, t);
      if (h >= 1) continue;
      s.on = true;
      float set = 1 - (float)(Math.Exp(-7 * a) * Math.Cos(13 * a)), kick =
          (float)(Math.Exp(-3.4 * a) * Math.Sin(12 * a)), rum = 0.8f * (1 - Ease(2.5f, 5.5f, t));
      s.dx = (int)Math.Round((s.rx * set + s.kx * kick + rum * Wob(t * 23 + s.d, 1)) * (1 - h));
      s.dy = (int)Math.Round((s.ry * set + s.ky * kick + rum * Wob(t * 21 + s.d, 2)) * (1 - h));
    }
    if (was < WAVE && t >= WAVE) {
      for (int i = 0; i < 90; i++) {
        double a = -Math.PI / 2 + R(-1.35f, 1.35f);
        float v = R(90, 430);
        Add(1, cx + R(-10, 10), cy - R(4, 20), (float)Math.Cos(a) * v, (float)Math.Sin(a) * v * 1.05f, R(0.7f, 2.4f),
            R(0.6f, 2.4f));
      }
      for (int i = 0; i < 9; i++) {
        double a = -Math.PI / 2 + (i - 4) * 0.25 + R(-0.12f, 0.12f);
        float v = R(230, 400);
        Add(2, cx + R(-8, 8), cy - R(8, 22), (float)Math.Cos(a) * v, (float)Math.Sin(a) * v, R(2.6f, 3.8f),
            R(2.4f, 4.4f));
      }
      for (int i = 0; i < 95; i++) {
        double a = -Math.PI / 2 + R(-1.45f, 1.45f);
        float d = R(16, 300), v = R(60, 330), x = cx + (float)Math.Cos(a) * d, y = cy + (float)Math.Sin(a) * d;
        int X = (int)(x * e), Y = (int)(y * e);
        if (still == null || X < 0 || Y < 0 || X >= SW || Y >= SH) continue;
        Add(7, x, y, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v - R(0, 90), R(1.6f, 3.4f),
            R(1.8f, 5.0f) * (0.8f + d / 200));
        bits[bitN - 1].t0 = When(d);
        bits[bitN - 1].c = still[Y * SW + X];
      }
    }
    if (ringR > 0)
      for (float r = Reach(was - WAVE); r < ringR; r += 3.4f)
        foreach (int s in new int[] { -1, 1 }) {
          float x = cx + s * (r + R(-3, 3)), big = 0.55f + 0.75f * (float)Math.Exp(-r / 330);
          if (x > -20 && x < W + 20)
            Add(4, x, cy - R(0, 5) * big, s * R(10, 74) * (0.3f + 0.7f * (float)Math.Exp(-r / 300)), -R(1, 20) * big,
                R(1.2f, 3.0f), R(3.5f, 10.5f) * big);
        }
    if (t > 1.6f && t < 7.5f) {
      spawnSpark += dt * 26 * (1 - Ease(4.5f, 7.5f, t));
      while (spawnSpark > 1) {
        spawnSpark--;
        Add(6, cx + R(-34, 34), cy - R(4, 130), R(-10, 10), -R(30, 95), R(0.8f, 2.0f), 1);
      }
    }
    if (t > 8.2f && t < 15.6f) {
      spawnAsh += dt * W * 0.075f * Ease(8.2f, 10.5f, t) * (1 - Ease(13.8f, 15.6f, t));
      while (spawnAsh > 1) {
        spawnAsh--;
        Add(5, R(-20, W + 20), -3, R(-5, 5), R(20, 46), 40, R(0.7f, 2.3f));
      }
    }
    for (int i = 0; i < bitN; ) {
      Bit b = bits[i];
      float age = t - b.t0;
      bool gone = age > b.life;
      b.x += b.vx * dt;
      b.y += b.vy * dt;
      if (b.k == 1) {
        b.vy += 230 * dt;
        b.vx *= 1 - 0.7f * dt;
        b.vy *= 1 - 0.35f * dt;
        if (b.y > cy) gone = true;
      } else if (b.k == 2) {
        b.vy += 210 * dt;
        float sp = (float)Math.Sqrt(b.vx * b.vx + b.vy * b.vy) * dt;
        for (float n = 0; n < sp && b.vy * b.vy + b.vx * b.vx > 90; n += 2.0f) {
          float w = 1 - Ease(0.2f, 1, age / b.life) * 0.6f;
          Add(3, b.x - b.vx * dt * n / sp + R(-1, 1), b.y - b.vy * dt * n / sp + R(-1, 1), b.vx * 0.05f + R(-4, 4),
              b.vy * 0.05f - R(3, 10), R(0.7f, 1.7f), b.s * w * R(0.75f, 1.25f));
          bits[bitN - 1].t0 -= dt * n / sp;
        }
        if (b.y > cy - 2 && b.vy > 0) {
          b.y = cy - 2;
          b.vy *= -0.32f;
          b.vx *= 0.55f;
          if (b.vy > -14) {
            b.vy = 0;
            b.vx = 0;
          }
        }
      } else if (b.k == 3 || b.k == 4) {
        float dr = b.k == 4 ? 1.5f : 0.8f;
        b.vx *= 1 - dr * dt;
        b.vy *= 1 - dr * dt;
      }
      // at the end a breath of wind takes along what is still in the air
      else if (b.k == 5) {
        b.x += Wob(t * 1.7f + b.ph * 9, 3) * 11 * dt;
        int c = (int)b.x;
        float top = c >= 0 && c < W ? heap[c] : 0;
        if (b.y > cy - top) {
          gone = true;
          Pile(c, 0.42f * b.s);
        }
        if (t > 16.2f) {
          b.vx += 170 * dt;
          if (t > 16.5f + 2.1f * b.ph) gone = true;
        }
      } else if (b.k == 6) b.x += Wob(t * 5 + b.ph * 9, 4) * 26 * dt;
      else if (b.k == 7) {
        if (age < 0) {
          b.x -= b.vx * dt;
          b.y -= b.vy * dt;
        } else {
          b.vy += 260 * dt;
          b.vx *= 1 - 0.5f * dt;
          if (b.y > cy + 6) gone = true;
        }
      }
      if (gone) bits[i] = bits[--bitN];
      else bits[i++] = b;
    }
    // a breath of wind takes it away
    if (t > 16.4f) {
      float w = (t - 16.4f) / 1.9f * (W + 160) - 80;
      for (int i = 0; i < W; i++) if (i < w) heap[i] = Math.Max(0, heap[i] - dt * 9);
    }
  }
  void Pile(int c, float v) {
    for (int i = 0; i < 3; i++) {
      int l = Math.Max(0, Math.Min(W - 1, c - 1)), r = Math.Max(0, Math.Min(W - 1, c + 1));
      if (c >= 0 && c < W) {
        if (heap[l] < heap[c] - 0.8f) c = l;
        else if (heap[r] < heap[c] - 0.8f) c = r;
      }
    }
    if (c >= 0 && c < W) heap[c] = Math.Min(6, heap[c] + v);
  }
  void Add(byte k, float x, float y, float vx, float vy, float life, float s) {
    if (bitN >= bits.Length) return;
    Bit b = new Bit();
    b.k = k;
    b.x = x;
    b.y = y;
    b.vx = vx;
    b.vy = vy;
    b.t0 = t;
    b.life = life;
    b.s = s;
    b.ph = (float)rnd.NextDouble();
    bits[bitN++] = b;
  }

  // ---------- light: how the desktop looks at each distance ----------
  float Swell { get { return Ease(0.32f, 0.86f, t) * (1 - Ease(0.92f, 2.5f, t)); } }
  float Fire { get { return Ease(0.5f, 1.1f, t) * (1 - 0.55f * Ease(2.0f, 5.5f, t)) * (1 - Ease(5.5f, 9.5f, t)); } }
  float Dark {
    get {
      float a = 0.34f * Ease(0, 0.4f, t) * (1 - Ease(0.5f, 0.9f, t)), b = 0.70f * Ease(0.9f, 1.5f, t);
      return Math.Max(a, b * (1 - 0.30f * Ease(8.5f, 12.5f, t)) * (1 - Ease(13.5f, 17.8f, t)));
    }
  }
  static float Q(float v, float n) { return (float)Math.Floor(v * n + 0.5f) / n; }
  void Light() {
    float s = Swell, f = Fire, dk = Dark, cool = Ease(5, 10, t), Rg = 70 +
        190 * Ease(0.5f, 1.6f, t) - 60 * Ease(3, 8, t), open = 40 + 1500 * Ease(0.3f, 0.95f, t);
    for (int d = 0; d <= far; d++) {
      float r = 0, g = 0, b = 0, a = 0;
      Over(ref r, ref g, ref b, ref a, 24 - 6 * cool, 11 + 5 * cool, 17 + 5 * cool,
          dk * (0.88f + 0.12f * Math.Min(1, d / 420f)));
      Over(ref r, ref g, ref b, ref a, 140, 34, 26, Q(0.50f * f * (float)Math.Exp(-d / (Rg * 1.5f)), 16));
      Over(ref r, ref g, ref b, ref a, 255, 138, 48, Q(0.80f * f * (float)Math.Exp(-d / (Rg * 0.8f)), 18));
      float w = s * Math.Max(0, Math.Min(1, (open - d) / 260 + 0.35f)) * (0.985f - 0.12f * d / far);
      Over(ref r, ref g, ref b, ref a, 255, 251 - 20f * d / far, 238 - 62f * d / far, Q(w, 30));
      lut[d] = B(a) << 24 | B(r) << 16 | B(g) << 8 | B(b);
      float ge = f * (float)Math.Exp(-d / 210.0);
      r = 13;
      g = 7;
      b = 11;
      a = 1;
      Over(ref r, ref g, ref b, ref a, 214, 62, 24, Q(Math.Min(1, ge * 1.35f), 12));
      Over(ref r, ref g, ref b, ref a, 255, 190, 84, Q(Math.Max(0, ge * 1.6f - 0.55f), 10));
      Over(ref r, ref g, ref b, ref a, 255, 246, 226, Q(w, 30));
      gap[d] = 255 << 24 | B(r / 255 > 1 ? 1 : r / 255) << 16 | B(g / 255) << 8 | B(b / 255);
    }
  }
  static int B(float v) {
    int i = (int)(v * 255 + 0.5f);
    return i < 0 ? 0 : i > 255 ? 255 : i;
  }
  // colours 0..255, but what comes in through the first four is already times its alpha (0..1), except in gap, where a = 1 and r, g, b stay 0..255
  static void Over(ref float r, ref float g, ref float b, ref float a, float R, float G, float Bl, float A) {
    if (A <= 0) return;
    if (A > 1) A = 1;
    float k = a >= 1 && r + g + b > 1.001f ? 1 : 1 / 255f;
    r = r * (1 - A) + R * k * A;
    g = g * (1 - A) + G * k * A;
    b = b * (1 - A) + Bl * k * A;
    a = a + (1 - a) * A;
  }

  // ---------- the picture ----------
  public void Paint() {
    Light();
    int sx = 0, sy = 0;
    if (still != null && t > WAVE) {
      float amp = 8 * (float)Math.Exp(-(t - WAVE) / 0.8) + 1.1f * (1 - Ease(2, 5, t));
      sx = (int)Math.Round(amp * Wob(t * 39, 5));
      sy = (int)Math.Round(amp * Wob(t * 43, 6));
    }
    bool any = sx != 0 || sy != 0;
    foreach (Shard q in order)
      if (q.on) {
        any = true;
        break;
      }
    Strips(H, delegate(int y0, int y1) {
      if (still == null) Veil(y0, y1);
      else Pane(sx, sy, any, y0, y1);
      Ring(y0, y1);
    });
    float s = Swell;
    foreach (Actor a in Cast) Stand(a, sx, sy, s);
    Dust();
    Bits(false);
    Cloud(s, sx / 2, sy / 2);
    Bits(true);
    Heap();
    if (t < 1.0f) Point();
  }
  // painted by several hands at once, each has its own strip of the picture: up to four million pixels, 60 times a second
  // Alone: one hand only, for the test that both ways give the same picture
  static readonly ParallelOptions HANDS = new ParallelOptions { MaxDegreeOfParallelism =
      Math.Max(1, Math.Min(6, Environment.ProcessorCount - 2)) };
  public static bool Alone;
  static void Strips(int rows, Action<int, int> f) {
    int n = Alone ? 1 : HANDS.MaxDegreeOfParallelism * 2;
    if (n < 3) {
      f(0, rows);
      return;
    }
    Parallel.For(0, n, HANDS, delegate(int i) { f(rows * i / n, rows * (i + 1) / n); });
  }
  public int[] Px { get { return px; } }
  void Veil(int y0, int y1) {
    for (int y = y0; y < y1; y++) {
      int o = y * e * SW, q = y * W;
      for (int x = 0; x < W; x++) {
        int v = lut[dl[q + x]], i = o + x * e;
        for (int k = 0; k < e && x * e + k < SW; k++) px[i + k] = v;
      }
      for (int k = 1; k < e && y * e + k < SH; k++) Array.Copy(px, o, px, o + k * SW, SW);
    }
  }
  static int Mix(int s, int v) {
    int ia = 255 - (v >> 24 & 255);
    ia += ia >> 7;
    return unchecked((int)0xFF000000) | ((((s & 0xFF00FF) * ia >> 8) & 0xFF00FF) +
        (v & 0xFF00FF)) | ((((s & 0xFF00) * ia >> 8) & 0xFF00) + (v & 0xFF00));
  }
  void Pane(int sx, int sy, bool any, int y0, int y1) {
    if (any)
      for (int y = y0; y < y1; y++) {
        int o = y * e * SW, q = y * W;
        for (int x = 0; x < W; x++) {
          int v = gap[dl[q + x]], i = o + x * e;
          for (int k = 0; k < e && x * e + k < SW; k++) px[i + k] = v;
        }
        for (int k = 1; k < e && y * e + k < SH; k++) Array.Copy(px, o, px, o + k * SW, SW);
      }
    foreach (Shard s in order) {
      int dx = s.dx + sx, dy = s.dy + sy;
      if (s.low + dy + 1 < y0 || s.top + dy - 1 >= y1) continue;
      List<int> sp = s.span, ed = s.edge;
      if (s.on)
        for (int i = 0; i < ed.Count; i += 2) {
          int p = ed[i], x = p % W + dx, y = p / W + dy;
          if (y >= y0 && y < y1) {
            Rim(x - 1, y);
            Rim(x + 1, y);
          }
          if (y > y0 && y <= y1) Rim(x, y - 1);
          if (y >= y0 - 1 && y < y1 - 1) Rim(x, y + 1);
        }
      for (int i = 0; i < sp.Count; i += 3) {
        int y = sp[i] + dy;
        if (y < y0 || y >= y1) continue;
        int x0 = Math.Max(sp[i + 1], -dx), x1 = Math.Min(sp[i + 2], W - dx);
        for (int k = 0; k < e; k++) {
          int Y = y * e + k, S = sp[i] * e + k;
          if (Y >= SH || S >= SH) break;
          int o = Y * SW + dx * e, z = S * SW, q = y * W + dx;
          for (int x = x0; x < x1; x++) {
            int v = lut[dl[q + x]], ia = 255 - (v >> 24 & 255), rb = v & 0xFF00FF, gr = v & 0xFF00, a = x * e, l =
                Math.Min(a + e, Math.Min(SW, SW - dx * e));
            ia += ia >> 7;
            for (; a < l; a++) {
              int c = still[z + a];
              px[o + a] = unchecked((int)0xFF000000) | ((((c & 0xFF00FF) * ia >> 8) & 0xFF00FF) +
                  rb) | ((((c & 0xFF00) * ia >> 8) & 0xFF00) + gr);
            }
          }
        }
      }
      if (s.on)
        for (int i = 0; i < ed.Count; i += 2) {
          int p = ed[i], x = p % W + dx, y = p / W + dy;
          if (y < y0 || y >= y1) continue;
          if (ed[i + 1] == 1) Dab(x, y, 255, 236, 214, 0.26f);
          else Dab(x, y, 20, 8, 10, 0.24f);
        }
    }
    // the air bends the picture where the wave is
    if (ringR > 0) {
      int r1 = (int)ringR, r0 = Math.Max(0, r1 - 15);
      for (int y = Math.Max(y0, cy - r1 - 6); y < y1; y++)
        for (int x = Math.Max(0, cx - r1 - 1); x < Math.Min(W, cx + r1 + 2); x++) {
          int d = dm[y * W + x];
          if (d > r1 || d < r0) continue;
          float k = (float)Math.Sin((d - r0) / 15.0 * Math.PI) * 6, ux = (x - cx) / Math.Max(1f, d), uy =
              (y - cy) / Math.Max(1f, d);
          int X = Math.Max(0, Math.Min(W - 1, x - (int)Math.Round(ux * k))), Y =
              Math.Max(0, Math.Min(H - 1, y - (int)Math.Round(uy * k)));
          int v = lut[d];
          for (int j = 0; j < e; j++)
            for (int n = 0; n < e; n++) {
              int a = X * e + n, b = x * e + n, c = Y * e + j, o = y * e + j;
              if (a < SW && b < SW && c < SH && o < SH) px[o * SW + b] = Mix(still[c * SW + a], v);
            }
        }
    }
  }
  // the wave: a bright line with three fainter ones behind it
  void Ring(int y0, int y1) {
    if (ringR <= 0) return;
    int r1 = (int)ringR;
    float k = (float)Math.Exp(-ringR / 700);
    for (int y = Math.Max(y0, cy - r1 - 7); y < y1; y++)
      for (int x = Math.Max(0, cx - r1 - 1); x < Math.Min(W, cx + r1 + 2); x++) {
        int d = dm[y * W + x] - r1;
        if (d > 0 || d <= -26) {
          if (d < -26 && x < cx) {
            int far2 = 2 * cx - x - 2;
            if (far2 > x) x = Math.Min(far2, W);
          }
          continue;
        }
        Dab(x, y, 255, 236, 200, k * (d > -3 ? 0.85f : d > -8 ? 0.40f : d > -15 ? 0.20f : 0.09f));
      }
  }
  void Rim(int x, int y) {
    if (x < 0 || y < 0 || x >= W || y >= H) return;
    int c = gap[dm[y * W + x]], r = (c >> 16 & 255) / 2 + 9, g = (c >> 8 & 255) / 2 + 4, b = (c & 255) / 2 + 7;
    Dot(x, y, r << 16 | g << 8 | b);
  }
  // one picture pixel, in whatever is there already
  void Dab(int x, int y, int r, int g, int b, float a) {
    if (x < 0 || y < 0 || x >= W || y >= H || a <= 0) return;
    int A = a >= 1 ? 256 : (int)(a * 256), I = 256 - A;
    for (int j = 0; j < e; j++)
      for (int i = 0; i < e; i++) {
        int X = x * e + i, Y = y * e + j;
        if (X >= SW || Y >= SH) continue;
        int q = Y * SW + X, d = px[q];
        px[q] = ((255 * A + (d >> 24 & 255) * I) >> 8) << 24 | ((r * A + (d >> 16 & 255) * I) >> 8) << 16 | ((g * A +
            (d >> 8 & 255) * I) >> 8) << 8 | ((b * A + (d & 255) * I) >> 8);
      }
  }
  void Dab(int x, int y, int c, float a) { Dab(x, y, c >> 16 & 255, c >> 8 & 255, c & 255, a); }
  // them: black against the light, and afterwards just black. Same place, same pose
  void Stand(Actor a, int sx, int sy, float s) {
    float so = a.soot ? Ease(1.0f, 1.6f, t) : 0;
    int ox = a.x + sx * e, oy = a.y + sy * e;
    for (int y = 0; y < a.h; y++) {
      int Y = oy + y;
      if (Y < 0 || Y >= SH) continue;
      for (int x = 0; x < a.w; x++) {
        int c = a.a[y * a.w + x], al = c >> 24 & 255, X = ox + x;
        if (al == 0 || X < 0 || X >= SW) continue;
        float r = (c >> 16 & 255) * 255f / al, g = (c >> 8 & 255) * 255f / al, b = (c & 255) * 255f / al;
        if (so > 0) {
          int z = al < 200 ? 0x0A080A : Soot(r, g, b);
          r += ((z >> 16 & 255) - r) * so;
          g += ((z >> 8 & 255) - g) * so;
          b += ((z & 255) - b) * so;
        }
        float bl = Math.Min(1, s * 1.15f) * 0.96f;
        r += (22 - r) * bl;
        g += (12 - g) * bl;
        b += (16 - b) * bl;
        int q = Y * SW + X, d = px[q], I = 255 - al;
        px[q] = (al + (d >> 24 & 255) * I / 255) << 24 | Math.Min(255, (int)(r * al / 255) +
            (d >> 16 & 255) * I / 255) << 16 | Math.Min(255, (int)(g * al / 255) +
            (d >> 8 & 255) * I / 255) << 8 | Math.Min(255, (int)(b * al / 255) + (d & 255) * I / 255);
      }
    }
  }
  // what soot makes of a colour: everything black, only what was black (his eyes) is light
  public static int Soot(float r, float g, float b) {
    float l = (r * 0.3f + g * 0.59f + b * 0.11f);
    return l < 42 ? 0xFFF3DC : l < 90 ? 0x1C181C : l < 128 ? 0x2B262A : l < 170 ? 0x3A3438 : 0x4E474A;
  }

  void Cloud(float s, int sx, int sy) {
    if (film == null || t < FILM || t > GONE) return;
    int f = (int)((t - FILM) * BoomFilm.Fps);
    if (f != filmAt) { filmAt = f; }
    byte[] c = film.Frame(f);
    int cut = (int)(256 * Ease(CRUMB, GONE, t) * 1.02f), x0 = cx - film.W / 2 + sx, y0 = cy - film.H + sy, loose = 0;
    float wh = Math.Min(0.86f, s * 0.9f);
    int[] pal = new int[256];
    for (int i = 1; i < 256; i++) {
      int v = film.Pal[i], r = v >> 16 & 255, g = v >> 8 & 255, b = v & 255;
      pal[i] = (int)(r + (255 - r) * wh) << 16 | (int)(g + (250 - g) * wh) << 8 | (int)(b + (232 - b) * wh);
    }
    if (cut <= 0) {
      Strips(film.H, delegate(int a, int b) {
        for (int y = a; y < b; y++) {
          int Y = y0 + y;
          if (Y < 0 || Y >= H) continue;
          int o = Y * e * SW, w = y * film.W;
          for (int x = Math.Max(0, -x0); x < Math.Min(film.W, W - x0); x++) {
            int v = c[w + x];
            if (v == 0) continue;
            int p = unchecked((int)0xFF000000) | pal[v], X = (x0 + x) * e;
            for (int j = 0; j < e && Y * e + j < SH; j++)
              for (int n = 0; n < e && X + n < SW; n++) px[o + j * SW + X + n] = p;
          }
        }
      });
      wasCut = cut;
      return;
    }
    for (int y = 0; y < film.H; y++) {
      int Y = y0 + y;
      if (Y < 0 || Y >= H) continue;
      for (int x = 0; x < film.W; x++) {
        int i = y * film.W + x, v = c[i];
        if (v == 0) continue;
        if (cut > 0) {
          int k = crumb[i];
          if (k < cut) {
            if (k >= wasCut && loose < 60 && rnd.Next(14) == 0 && bitN < 2600) {
              loose++;
              Add(5, x0 + x, Y, R(-7, 7), R(8, 40), 40, R(0.7f, 2.2f));
            }
            continue;
          }
        }
        int X = x0 + x;
        if (X < 0 || X >= W) continue;
        int p = unchecked((int)0xFF000000) | pal[v];
        int o = Y * e * SW + X * e;
        for (int j = 0; j < e && Y * e + j < SH; j++)
          for (int n = 0; n < e && X * e + n < SW; n++) px[o + j * SW + n] = p;
      }
    }
    wasCut = cut;
  }
  // the dust along the ground: all puffs added up to one soft hill, and the light falls on that hill, not on each puff
  const int DH = 76;
  float[] hill;
  void Dust() {
    int top = cy - DH + 3, x0 = W, x1 = -1;
    if (hill == null) hill = new float[W * DH];
    for (int i = 0; i < bitN; i++) {
      Bit b = bits[i];
      if (b.k != 4) continue;
      float k = (t - b.t0) / b.life;
      if (k < 0 || k > 1) continue;
      float r = 1.75f * b.s * (0.5f + 0.9f * Ease(0, 0.5f, k)) * (1 - Ease(0.45f, 1, k)), X = b.x, Y = b.y - top;
      if (r < 1) continue;
      int l = Math.Max(1, (int)(X - r)), g = Math.Min(W - 2, (int)(X + r) + 1);
      if (g < l) continue;
      if (l < x0) x0 = l;
      if (g > x1) x1 = g;
      for (int y = Math.Max(0, (int)(Y - r)); y <= Math.Min(DH - 1, (int)(Y + r) + 1); y++)
        for (int x = l; x <= g; x++) {
          float a = (x + 0.5f - X) / r, c = (y + 0.5f - Y) / r, q = 1 - a * a - c * c;
          if (q > 0) hill[y * W + x] += q * q;
        }
    }
    if (x1 < x0) return;
    float late = 0.13f * Ease(2.5f, 6f, t);
    Strips(DH - 2, delegate(int ya, int yb) {
      for (int y = ya + 1; y < yb + 1; y++)
        for (int x = x0; x <= x1; x++) {
          int i = y * W + x;
          float f = hill[i];
          if (f < 0.30f) continue;
          float gx = hill[i + 1] - hill[i - 1], gy = hill[i + W] - hill[i - W], l =
              (float)Math.Sqrt(gx * gx + gy * gy) + 0.10f;
          float near = (float)Math.Exp(-Math.Abs(x - cx) / 230f), s = 0.40f + 0.13f * near +
              (0.20f * gx * (x > cx ? 1 : 1) + 0.34f * gy) / l - 0.10f * y / DH - late;
          Dot(x, top + y, DUST[Math.Max(0, Math.Min(6, (int)(s * 8.2f)))]);
        }
    });
    Array.Clear(hill, 0, hill.Length);
  }
  // smoke behind the burning pieces: many balls painted as one mass, first the dark rims of all, then the lighter middles of all, up and to the left
  void Billow(byte kind) {
    for (int p = 0; p < 5; p++)
      for (int i = 0; i < bitN; i++) {
        Bit b = bits[i];
        if (b.k != kind) continue;
        float k = (t - b.t0) / b.life;
        if (k < 0 || k > 1) continue;
        float r = kind == 4 ? b.s * (0.5f + 0.9f * Ease(0, 0.5f, k)) * (1 - Ease(0.5f, 1, k))
            : b.s * (0.7f + 0.8f * k) * (1 - Ease(0.5f, 1, k));
        if (r < 0.7f) continue;
        float rr = r * (1 - 0.21f * p), X = b.x - r * 0.15f * p, Y = b.y - r * 0.19f * p;
        int c;
        if (kind == 4) {
          if (p == 4) continue;
          c = DUST[Math.Max(1,
              Math.Min(6, 2 + p + (int)(1.6f * Math.Exp(-Math.Abs(b.x - cx) / 170)) - (int)(k * 2.2f)))];
        } else if (k < 0.16f) c = FIRE[Math.Max(1, 6 - p - (k < 0.07f ? 1 : 0))];
        else c = WARM[Math.Max(0, Math.Min(5, p - (int)((k - 0.16f) * 4.2f) + (k < 0.3f ? 1 : 0)))];
        if (rr < 0.6f) continue;
        for (int y = (int)Math.Floor(Y - rr); y <= Y + rr; y++)
          for (int x = (int)Math.Floor(X - rr); x <= X + rr; x++) {
            float u = x + 0.5f - X, v = y + 0.5f - Y;
            if (u * u + v * v <= rr * rr) Dot(x, y, c);
          }
      }
  }
  void Dot(int x, int y, int c) {
    if (x < 0 || y < 0 || x >= W || y >= H) return;
    c |= unchecked((int)0xFF000000);
    for (int j = 0; j < e; j++)
      for (int i = 0; i < e; i++) if (x * e + i < SW && y * e + j < SH) px[(y * e + j) * SW + x * e + i] = c;
  }
  // a three-cornered piece of the desktop, turning over as it flies: one side has its colour, the other is dark
  void Splinter(Bit b, float age) {
    double a = b.ph * 6.28 + age * (4 + 7 * b.ph) * (b.ph > 0.5f ? 1 : -1), fl =
        Math.Cos(age * (6 + 5 * b.ph) + b.ph * 9);
    float r = b.s;
    float[] X = new float[3], Y = new float[3];
    for (int n = 0; n < 3; n++) {
      double q = a + n * 2.094 + (n == 1 ? 0.5 : 0), l = r * (n == 0 ? 1.35 : 0.8), u = Math.Cos(q) * l, v =
          Math.Sin(q) * l * (0.25 + 0.75 * Math.Abs(fl));
      X[n] = b.x + (float)u;
      Y[n] = b.y + (float)v;
    }
    HashSet<int> hit = new HashSet<int>();
    float lit = fl > 0 ? 1.0f : 0.42f;
    int R0 = (int)((b.c >> 16 & 255) * lit), G0 = (int)((b.c >> 8 & 255) * lit), B0 = (int)((b.c & 255) * lit), d =
        (int)Math.Min(far, Math.Sqrt((b.x - cx) * (b.x - cx) + (b.y - cy) * (b.y - cy))), c =
        Mix(R0 << 16 | G0 << 8 | B0, lut[d]);
    for (int y = (int)Math.Floor(Math.Min(Y[0], Math.Min(Y[1], Y[2]))); y <= Math.Max(Y[0],
        Math.Max(Y[1], Y[2])); y++)
      for (int x = (int)Math.Floor(Math.Min(X[0], Math.Min(X[1], X[2]))); x <= Math.Max(X[0],
          Math.Max(X[1], X[2])); x++) {
        float U = x + 0.5f, V = y + 0.5f;
        float e0 = (X[1] - X[0]) * (V - Y[0]) - (Y[1] - Y[0]) * (U - X[0]), e1 =
            (X[2] - X[1]) * (V - Y[1]) - (Y[2] - Y[1]) * (U - X[1]), e2 =
            (X[0] - X[2]) * (V - Y[2]) - (Y[0] - Y[2]) * (U - X[2]);
        if (e0 >= 0 && e1 >= 0 && e2 >= 0 || e0 <= 0 && e1 <= 0 && e2 <= 0) {
          Dab(x + 1, y + 1, 10, 4, 8, 0.55f);
          hit.Add(y * 8192 + x + 1024);
        }
      }
    foreach (int q in hit) Dot(q % 8192 - 1024, q / 8192, c);
    foreach (int q in hit)
      if (!hit.Contains(q - 1) && !hit.Contains(q - 8192)) Dab(q % 8192 - 1024, q / 8192, 255, 240, 220, 0.5f);
  }
  void Bits(bool front) {
    if (!front) Billow(3);
    for (int i = 0; i < bitN; i++) {
      Bit b = bits[i];
      if (b.k == 3 || b.k == 4) continue;
      float age = t - b.t0, k = age / b.life;
      if (front == (b.k == 2) || age < 0) continue;
      int x = (int)Math.Floor(b.x), y = (int)Math.Floor(b.y);
      if (b.k == 1 || b.k == 6) {
        int c = (int)Math.Min(8, 1 + k * 7);
        if (k > 0.86f && ((int)(age * 14) & 1) == 0) continue;
        Dab(x, y, FIRE[c], 1);
        if (b.k == 1) {
          if (b.s > 1.5f && k < 0.5f) {
            Dab(x + 1, y, FIRE[Math.Min(8, c + 1)], 1);
            Dab(x, y + 1, FIRE[Math.Min(8, c + 1)], 1);
          }
          for (int n = 1; n < 4; n++) {
            int tx = (int)Math.Floor(b.x - b.vx * n * 0.011f), ty = (int)Math.Floor(b.y - b.vy * n * 0.011f);
            if (tx != x || ty != y) Dab(tx, ty, FIRE[Math.Min(8, c + 1 + n)], 0.8f - 0.2f * n);
          }
        }
      } else if (b.k == 2) Puff(b.x, b.y, b.s * 0.8f, FIRE, 1 + (int)(k * 5), 0, true);
      else if (b.k == 7) Splinter(b, age);
      else if (b.k == 5) {
        int c = ASH[(int)(b.ph * 4.99f)];
        Dab(x, y, c, 1);
        if (b.s > 1.7f) Dab(x + ((int)(b.ph * 40) & 1), y + 1, ASH[Math.Max(0, (int)(b.ph * 4.99f) - 1)], 1);
      }
    }
  }
  // a little ball of smoke or fire, light from the upper left. Fire: light in the middle, from = its hottest colour now
  void Puff(float x, float y, float r, int[] ramp, int from, float old, bool lump) {
    if (r < 0.6f) return;
    int n = ramp.Length;
    for (int j = (int)Math.Floor(y - r); j <= y + r; j++)
      for (int i = (int)Math.Floor(x - r); i <= x + r; i++) {
        float a = (i + 0.5f - x) / r, b = (j + 0.5f - y) / r, q = a * a + b * b;
        if (q > 1) continue;
        int c;
        if (ramp == FIRE) c = Math.Min(n - 1, from + (int)(q * 3.2f));
        else {
          float l = 0.5f - 0.42f * a - 0.55f * b - 0.45f * old;
          c = Math.Max(0, Math.Min(n - 1, (int)(l * (n - 0.6f))));
        }
        if (lump && ((i * 7 + j * 13) & 7) == 0) c = Math.Min(n - 1, c + 2);
        Dab(i, j, ramp[c], 1);
      }
  }
  void Heap() {
    for (int x = 0; x < W; x++) {
      int h = (int)(heap[x] + 0.35f);
      for (int k = 0; k < h; k++) Dab(x, cy - 1 - k, ASH[k == h - 1 ? 4 : k == h - 2 ? 3 : 2], 1);
    }
  }
  // the first thing one sees: a star, very small, very bright
  void Point() {
    float a = Ease(0, 0.34f, t) * (1 - Ease(0.6f, 0.95f, t));
    if (a <= 0) return;
    int L = (int)(4 + 26 * a), y0 = cy - 14, r = (int)(1 + 5 * a);
    for (int j = -r; j <= r; j++)
      for (int i = -r; i <= r; i++) if (i * i + j * j <= r * r + 1) Dab(cx + i, y0 + j, 255, 253, 240, 1);
    for (int n = r; n < L; n++) {
      float k = 1 - (float)n / L;
      Dab(cx + n, y0, 255, 244, 208, k);
      Dab(cx - n, y0, 255, 244, 208, k);
      Dab(cx, y0 - n, 255, 244, 208, k);
      if (n < 14) Dab(cx, y0 + n, 255, 244, 208, k);
      if (n < L * 0.42f) {
        int m = n * 7 / 10;
        Dab(cx + m, y0 - m, 255, 226, 150, k);
        Dab(cx - m, y0 - m, 255, 226, 150, k);
        Dab(cx + m, y0 + m, 255, 226, 150, k);
        Dab(cx - m, y0 + m, 255, 226, 150, k);
      }
    }
  }
}
