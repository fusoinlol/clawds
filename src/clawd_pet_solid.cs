// Clawd the desktop pet: solid things on his own pixel grid. Every vehicle, animal and prop of the stories is a small model
// made of balls, boxes, turned shapes, plates, cloth and lines. It is drawn again for every angle, tilt and size straight onto
// whole picture pixels, and one picture pixel takes e x e screen pixels, the very same e as his eyes, hats and edges have.
// Nothing is a picture that gets blown up, squeezed or turned as a block: it turns smoothly and stays sharp while he grows.
//   Mat    a colour with its light and dark steps (0 darkest ... 3 plain ... 5 glint). Light comes from the upper left, as on him
//   Kit    the paint table: Begin, then shapes, then Out. Units: k picture pixels each, about 1 (he is 23 wide and 19 high),
//          x = forward (right on the screen when it faces right), y = down, z = towards you when it faces right
//   Sheet  what comes out: the part behind him and the part in front of him
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

struct V3 {
  public float x, y, z;
  public V3(float a, float b, float c) {
    x = a;
    y = b;
    z = c;
  }
  public static V3 operator +(V3 a, V3 b) { return new V3(a.x + b.x, a.y + b.y, a.z + b.z); }
  public static V3 operator -(V3 a, V3 b) { return new V3(a.x - b.x, a.y - b.y, a.z - b.z); }
  public static V3 operator *(V3 a, float k) { return new V3(a.x * k, a.y * k, a.z * k); }
  public float Len { get { return (float)Math.Sqrt(x * x + y * y + z * z); } }
  public V3 Unit {
    get {
      float l = Len;
      return l < 1e-6f ? new V3(0, -1, 0) : new V3(x / l, y / l, z / l);
    }
  }
  public static V3 Cross(V3 a, V3 b) {
    return new V3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
  }
  public static float Dot(V3 a, V3 b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
}

// which colour is here? null = a hole. Ball: the point on it, -1..1 each way. Turned shapes: round (0..1), height, 0. Boxes and plates: place on
// the face, which face. Cloth: across, along, 1 = the outside, -1 = the inside
delegate Mat Pat(float a, float b, float c);
delegate V3 Surf(float a, float b);

class Mat {
  public readonly int[] c = new int[6];
  public bool flat;
  public float shine;
  public readonly short id;
  static readonly List<Mat> all = new List<Mat>();
  static readonly Dictionary<string, Mat> by = new Dictionary<string, Mat>();
  Mat() {
    id = (short)all.Count;
    all.Add(this);
  }
  public static Mat At(int id) { return all[id]; }
  public static Mat Of(string h) { return Of(h, 0); }
  // shine: 0 = cloth, wood; 1 = paint; 2 = metal, glass
  public static Mat Of(string h, float shine) {
    string key = h + "/" + shine;
    Mat m;
    if (by.TryGetValue(key, out m)) return m;
    m = new Mat();
    by[key] = m;
    m.shine = shine;
    Color b = h.Length == 1 ? Ink.PAL[h[0]] : Ink.Hex(h);
    float hu, s, v;
    Hsv(b, out hu, out s, out v);
    bool grey = s < 0.12f;
    float hs = grey ? 232 : hu, soft = v > 0.93f && s < 0.2f ? 0.55f : 1;
    m.c[3] = b.ToArgb();
    m.c[4] = Rgb(To(hu, 52, 5), s * (v > 0.9f ? 0.66f : 0.82f), v + (1 - v) * 0.45f);
    m.c[5] = Rgb(hu, s * 0.22f, 1);
    m.c[2] = Rgb(To(hs, 262, 4), grey ? s * 0.8f + 0.05f : Math.Min(1, s * 1.06f), v * (1 - 0.17f * soft));
    m.c[1] = Rgb(To(hs, 262, 9), grey ? s * 0.8f + 0.10f : Math.Min(1, s * 1.09f), v * (1 - 0.34f * soft));
    m.c[0] = Rgb(To(hs, 262, 13), grey ? s * 0.8f + 0.14f : Math.Min(1, s * 1.1f), v * (1 - 0.52f * soft));
    return m;
  }
  // one colour whatever the light does: flames, lamps, screens, eyes
  public static Mat Glow(string h) {
    string key = h + "*";
    Mat m;
    if (by.TryGetValue(key, out m)) return m;
    m = new Mat();
    by[key] = m;
    m.flat = true;
    int v = (h.Length == 1 ? Ink.PAL[h[0]] : Ink.Hex(h)).ToArgb();
    for (int i = 0; i < 6; i++) m.c[i] = v;
    return m;
  }
  // the five steps given one by one, dark to light: for black things, whose light side must not turn grey
  public static Mat Steps(string a, string b, string c, string d, string f, string g, float shine) {
    string key = a + b + c + d + f + g + shine;
    Mat m;
    if (by.TryGetValue(key, out m)) return m;
    m = new Mat();
    by[key] = m;
    m.shine = shine;
    string[] s = { a, b, c, d, f, g };
    for (int i = 0; i < 6; i++) m.c[i] = Ink.Hex(s[i]).ToArgb();
    return m;
  }
  // hides what is behind it and is not seen itself: his body, which is already drawn
  static Mat hid;
  public static Mat Hidden {
    get {
      if (hid == null) {
        hid = new Mat();
        hid.flat = true;
      }
      return hid;
    }
  }
  // only the glint, nothing else: light on glass
  public static Mat Gleam(string h, float shine) {
    string key = h + "^" + shine;
    Mat m;
    if (by.TryGetValue(key, out m)) return m;
    m = new Mat();
    by[key] = m;
    m.shine = shine;
    m.c[5] = Ink.Hex(h).ToArgb();
    return m;
  }
  // the same colour, one step darker everywhere: seams, linings
  Mat dim;
  public static Mat Dim(Mat a) {
    if (a.dim != null) return a.dim;
    Mat m = new Mat();
    m.flat = a.flat;
    m.shine = a.shine;
    for (int i = 0; i < 6; i++) m.c[i] = a.c[Math.Max(0, i - 1)];
    m.c[0] = a.c[0];
    a.dim = m;
    return m;
  }
  static float To(float h, float goal, float d) {
    float w = goal - h;
    while (w > 180) w -= 360;
    while (w < -180) w += 360;
    h += Math.Max(-d, Math.Min(d, w));
    return (h + 360) % 360;
  }
  static void Hsv(Color c, out float h, out float s, out float v) {
    float r = c.R / 255f, g = c.G / 255f, b = c.B / 255f, x = Math.Max(r, Math.Max(g, b)), n =
        Math.Min(r, Math.Min(g, b)), d = x - n;
    v = x;
    s = x <= 0 ? 0 : d / x;
    h = d <= 0 ? 0 : x == r ? 60 * ((g - b) / d) : x == g ? 60 * ((b - r) / d + 2) : 60 * ((r - g) / d + 4);
    if (h < 0) h += 360;
  }
  static int Rgb(float h, float s, float v) {
    float c = v * s, q = h / 60, x = c * (1 - Math.Abs(q % 2 - 1)), n = v - c, r = 0, g = 0, b = 0;
    int i = (int)q % 6;
    if (i == 0) {
      r = c;
      g = x;
    } else if (i == 1) {
      r = x;
      g = c;
    } else if (i == 2) {
      g = c;
      b = x;
    } else if (i == 3) {
      g = x;
      b = c;
    } else if (i == 4) {
      r = x;
      b = c;
    } else {
      r = c;
      b = x;
    }
    return unchecked((int)0xFF000000) | B(r + n) << 16 | B(g + n) << 8 | B(b + n);
  }
  static int B(float v) { return Math.Max(0, Math.Min(255, (int)Math.Round(v * 255))); }
}

// a finished picture; X, Y = where on the screen the model's 0,0,0 is, e = screen pixels per picture pixel
class Sheet {
  Bitmap bmp;
  int l, t, w, h;
  public bool Any { get { return w > 0; } }
  public RectangleF Box { get { return new RectangleF(l, t, w, h); } }
  public void Load(int[] src, int n, int o, int x0, int y0, int x1, int y1) {
    if (x1 < x0) {
      w = 0;
      return;
    }
    l = x0 - o;
    t = y0 - o;
    w = x1 - x0 + 1;
    h = y1 - y0 + 1;
    if (bmp == null || bmp.Width < w || bmp.Height < h) {
      if (bmp != null) bmp.Dispose();
      bmp = new Bitmap(w + 24, h + 24, PixelFormat.Format32bppPArgb);
    }
    BitmapData d = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
    int[] row = new int[w];
    for (int j = 0; j < h; j++) {
      int q = (y0 + j) * n + x0;
      for (int i = 0; i < w; i++) {
        int v = src[q + i], a = v >> 24 & 255;
        if (a > 0 && a < 255)
          v = a << 24 | (v >> 16 & 255) * a / 255 << 16 | (v >> 8 & 255) * a / 255 << 8 | (v & 255) * a / 255;
        row[i] = v;
      }
      Pixels.Write(row, 0, new IntPtr(d.Scan0.ToInt64() + j * (long)d.Stride), w);
    }
    bmp.UnlockBits(d);
  }
  static readonly ImageAttributes shade = MakeShade();
  static ImageAttributes MakeShade() {
    ImageAttributes a = new ImageAttributes();
    ColorMatrix m = new ColorMatrix();
    m.Matrix00 = m.Matrix11 = m.Matrix22 = 0;
    m.Matrix33 = 0.34f;
    a.SetColorMatrix(m);
    return a;
  }
  public void Show(Graphics g, float X, float Y, int e) {
    if (w > 0) {
      Set(g);
      g.DrawImage(bmp, new Rectangle((int)Math.Round(X) + l * e, (int)Math.Round(Y) + t * e, w * e, h * e),
          new Rectangle(0, 0, w, h), GraphicsUnit.Pixel);
    }
  }
  // the same small drop shadow he has: the shape in black, a step down and to the right
  public void Shade(Graphics g, float X, float Y, int e) {
    if (w > 0) {
      Set(g);
      g.DrawImage(bmp, new Rectangle((int)Math.Round(X) + l * e + e, (int)Math.Round(Y) + t * e + e, w * e, h * e),
          0, 0, w, h, GraphicsUnit.Pixel, shade);
    }
  }
  static void Set(Graphics g) {
    g.InterpolationMode = InterpolationMode.NearestNeighbor;
    g.PixelOffsetMode = PixelOffsetMode.Half;
  }
  // only its shape, in one colour (0..1 each)
  public void Tint(Graphics g, float X, float Y, int e, float r, float gr, float b) {
    if (w <= 0) return;
    Set(g);
    using (ImageAttributes a = new ImageAttributes()) {
      ColorMatrix m = new ColorMatrix();
      m.Matrix00 = m.Matrix11 = m.Matrix22 = 0;
      m.Matrix40 = r;
      m.Matrix41 = gr;
      m.Matrix42 = b;
      a.SetColorMatrix(m);
      g.DrawImage(bmp, new Rectangle((int)Math.Round(X) + l * e, (int)Math.Round(Y) + t * e, w * e, h * e), 0, 0, w,
          h, GraphicsUnit.Pixel, a);
    }
  }
  // is something drawn at this place on the screen, or at most "near" picture pixels beside it? X, Y, e as for Show
  public bool Has(float px, float py, float X, float Y, int e, int near) {
    int i = (int)Math.Floor((px - (int)Math.Round(X)) / e) - l, j =
        (int)Math.Floor((py - (int)Math.Round(Y)) / e) - t;
    for (int b = Math.Max(0, j - near); b <= Math.Min(h - 1, j + near); b++)
      for (int a = Math.Max(0, i - near); a <= Math.Min(w - 1, i + near); a++)
        if (bmp.GetPixel(a, b).A > 60) return true;
    return false;
  }
  // tests look at it
  public Bitmap Copy() { return w > 0 ? bmp.Clone(new Rectangle(0, 0, w, h), PixelFormat.Format32bppPArgb) : null; }
  public void Free() {
    if (bmp != null) {
      bmp.Dispose();
      bmp = null;
    }
    w = 0;
  }
}

static class Kit {
  public const int N = 512, O = N / 2;
  const float LX = -0.30f, LY = -0.70f, LZ = 0.65f, NONE = -1e9f;
  public const int RAW = 16;
  static float[] zb;
  static short[] mb;
  static byte[] bb;
  static ushort[] gb;
  static int[] near, far, cf, ck;
  static int bl = N, bt = N, br = -1, bm = -1;
  // join = the next shapes belong to the one before: no edge between them
  static float k = 2, split, alpha, fres;
  static readonly float[] m = new float[12];
  static readonly Stack<float[]> st = new Stack<float[]>();
  static ushort grp;
  public static bool join;

  // ---------- the view ----------
  // yaw: 90 = as modelled, facing right; 0 = towards you; -90 = left; 180 = away. pitch: how far you look down on it.
  // tilt: clockwise on the screen, around px, py
  public static void View(float[] v, float k, float yaw, float pitch, float tilt, float px, float py) {
    float a = yaw * 0.0174533f, b = pitch * 0.0174533f, c = tilt * 0.0174533f, sn = (float)Math.Sin(a), cs =
        (float)Math.Cos(a), sp = (float)Math.Sin(b), cp = (float)Math.Cos(b), sT = (float)Math.Sin(c), cT =
        (float)Math.Cos(c);
    if (Math.Abs(cs) < 1e-5f) cs = 0;
    float qx = px * sn, qy = py * cp + px * cs * sp;
    v[0] = k * (sn * cT - cs * sp * sT);
    v[1] = -k * cp * sT;
    v[2] = k * (-cs * cT - sn * sp * sT);
    v[3] = k * (qx - qx * cT + qy * sT);
    v[4] = k * (sn * sT + cs * sp * cT);
    v[5] = k * cp * cT;
    v[6] = k * (-cs * sT + sn * sp * cT);
    v[7] = k * (qy - qx * sT - qy * cT);
    v[8] = k * cs * cp;
    v[9] = -k * sp;
    v[10] = k * sn * cp;
    v[11] = 0;
  }
  public static V3 Map(float[] v, float x, float y, float z) {
    return new V3(v[0] * x + v[1] * y + v[2] * z + v[3], v[4] * x + v[5] * y + v[6] * z + v[7], v[8] * x + v[9] * y +
        v[10] * z + v[11]);
  }
  public static void Begin(float k0, float yaw, float pitch, float tilt, float px, float py, float splitZ) {
    if (zb == null) {
      zb = new float[N * N];
      mb = new short[N * N];
      bb = new byte[N * N];
      gb = new ushort[N * N];
      near = new int[N * N];
      far = new int[N * N];
      cf = new int[N * N];
      ck = new int[N * N];
      for (int i = 0; i < zb.Length; i++) zb[i] = NONE;
    }
    for (int j = bt; j <= bm; j++) {
      int q = j * N + bl, n = br - bl + 1;
      for (int i = q; i < q + n; i++) zb[i] = NONE;
      Array.Clear(near, q, n);
      Array.Clear(far, q, n);
      Array.Clear(cf, q, n);
      Array.Clear(ck, q, n);
    }
    bl = bt = N;
    br = bm = -1;
    k = k0;
    split = splitZ;
    st.Clear();
    grp = 1;
    join = mesh = false;
    alpha = fres = extra = 0;
    View(m, k0, yaw, pitch, tilt, px, py);
  }
  public static float K { get { return k; } }
  public static void Push() {
    float[] c = new float[12];
    Array.Copy(m, c, 12);
    st.Push(c);
  }
  public static void Pop() { Array.Copy(st.Pop(), m, 12); }
  public static void Move(float x, float y, float z) {
    m[3] += m[0] * x + m[1] * y + m[2] * z;
    m[7] += m[4] * x + m[5] * y + m[6] * z;
    m[11] += m[8] * x + m[9] * y + m[10] * z;
  }
  static void Mix(int a, int b, float deg) {
    float r = deg * 0.0174533f, c = (float)Math.Cos(r), s = (float)Math.Sin(r);
    for (int i = 0; i < 12; i += 4) {
      float p = m[i + a], q = m[i + b];
      m[i + a] = p * c + q * s;
      m[i + b] = -p * s + q * c;
    }
  }
  // clockwise as modelled: the nose goes down
  public static void TurnZ(float deg) { Mix(0, 1, deg); }
  // the nose comes towards you
  public static void TurnY(float deg) { Mix(0, 2, deg); }
  // rolls: the underside comes towards you
  public static void TurnX(float deg) { Mix(1, 2, deg); }
  public static void Grow(float s) {
    for (int i = 0; i < 12; i += 4) {
      m[i] *= s;
      m[i + 1] *= s;
      m[i + 2] *= s;
    }
  }
  public static V3 At(float x, float y, float z) { return Map(m, x, y, z); }
  // see-through shapes: draw them after all the solid ones. 0 = solid again
  // edge: how much more there is of it where you look along it (the rim of a glass)
  public static void Glass(float a, float edge = 0) {
    alpha = a;
    fres = edge;
    extra = 0;
  }
  // nearer to you, without moving on the screen
  public static void Lift(float z) { m[11] += z * k; }
  public static void Stretch(float x, float y, float z) {
    for (int i = 0; i < 12; i += 4) {
      m[i] *= x;
      m[i + 1] *= y;
      m[i + 2] *= z;
    }
  }
  // single picture pixels, counted from the model's 0,0
  public static void Px(int i, int j, float z, Mat mt, int band) { Set(i + O, j + O, z * k, mt, band | RAW); }
  public static void Film(int i, int j, float z, int rgb, float a) {
    i += O;
    j += O;
    if (i < 2 || j < 2 || i > N - 3 || j > N - 3) return;
    int q = j * N + i;
    if (z * k < zb[q]) return;
    if (i < bl) bl = i;
    if (i > br) br = i;
    if (j < bt) bt = j;
    if (j > bm) bm = j;
    int[] s = z * k > split ? near : far;
    s[q] = Over(s[q], rgb, a);
  }

  // ---------- things he wears and holds (clawd_pet_gear.cs) ----------
  // something that is already drawn: takes up room, is not painted. In picture pixels from 0,0
  public static void Block(int i0, int j0, int i1, int j1, float zl, float zr) {
    Next();
    for (int j = Math.Max(2, j0 + O); j < Math.Min(N - 2, j1 + O); j++)
      for (int i = Math.Max(2, i0 + O); i < Math.Min(N - 2, i1 + O); i++)
        Set(i, j, zl + (zr - zl) * (i - O + 0.5f - i0) / Math.Max(1, i1 - i0), Mat.Hidden, 3 | RAW);
  }
  // along the screen and towards you, in picture pixels
  public static void Shift(float dx, float dy, float dz) {
    m[3] += dx;
    m[7] += dy;
    m[11] += dz;
  }
  // the top leans towards you, around the 0,0,0 of now
  public static void Nod(float deg) {
    float r = deg * 0.0174533f, c = (float)Math.Cos(r), s = (float)Math.Sin(r);
    for (int i = 0; i < 3; i++) {
      float a = m[4 + i], b = m[8 + i];
      m[4 + i] = a * c + b * s;
      m[8 + i] = b * c - a * s;
    }
  }
  // clockwise on the screen
  public static void Roll(float deg) {
    float r = deg * 0.0174533f, c = (float)Math.Cos(r), s = (float)Math.Sin(r);
    for (int i = 0; i < 3; i++) {
      float a = m[i], b = m[4 + i];
      m[i] = a * c - b * s;
      m[4 + i] = a * s + b * c;
    }
  }
  // from here on x = right on the screen (or left, flip = -1), y = down, z = towards you, whatever he does
  public static void Facing(float flip) {
    float a = (float)Math.Sqrt(m[1] * m[1] + m[5] * m[5] + m[9] * m[9]);
    float x = m[3], y = m[7], z = m[11];
    for (int i = 0; i < 12; i++) m[i] = 0;
    m[0] = a * flip;
    m[5] = m[10] = a;
    m[3] = x;
    m[7] = y;
    m[11] = z;
  }
  // 0,0,0 on a corner between four pixels
  public static void Whole() {
    m[3] = (float)Math.Round(m[3]);
    m[7] = (float)Math.Round(m[7]);
  }
  // the other hand
  public static void Mirror() { for (int i = 2; i < 12; i += 4) m[i] = -m[i]; }

  static int Over(int d, int s, float a) {
    int A = (int)(a * 255);
    if (A <= 0) return d;
    int da = d >> 24 & 255;
    if (da == 0 || A >= 255) return s & 0xFFFFFF | A << 24;
    int oa = A + da * (255 - A) / 255, R = ((s >> 16 & 255) * A + (d >> 16 & 255) * da * (255 - A) / 255) / oa, G =
        ((s >> 8 & 255) * A + (d >> 8 & 255) * da * (255 - A) / 255) / oa, B =
        ((s & 255) * A + (d & 255) * da * (255 - A) / 255) / oa;
    return oa << 24 | (R > 255 ? 255 : R) << 16 | (G > 255 ? 255 : G) << 8 | (B > 255 ? 255 : B);
  }
  static void Set(int i, int j, float z, Mat mt, int band) {
    if (i < 2 || j < 2 || i > N - 3 || j > N - 3) return;
    int q = j * N + i;
    if (z < zb[q]) return;
    if (i < bl) bl = i;
    if (i > br) br = i;
    if (j < bt) bt = j;
    if (j > bm) bm = j;
    if (alpha > 0) {
      int v = mt.c[band & 7];
      if (v == 0) return;
      int[] a = z > split ? near : far;
      a[q] = Over(a[q], v, Math.Min(1, (alpha + extra) * (mesh ? ((i + j) & 1) == 0 ? 1.7f : 0.3f : 1)));
      return;
    }
    zb[q] = z;
    mb[q] = mt.id;
    bb[q] = (byte)band;
    gb[q] = grp;
  }
  // mesh: see-through things come out as gauze, every other pixel lighter
  static float extra;
  public static bool mesh;
  static int Band(float v, float shine) {
    return v > 0.68f ? (shine > 0 && v > 1 - 0.05f * shine ? 5 : 4) : v > 0.25f ? 3 : v > -0.12f ? 2 : 1;
  }
  // light on a flat face: tops are light, upright faces keep one step while they turn past you
  static float Even(float x, float y, float z) {
    float up = Math.Max(0, -y);
    return x * LX + y * LY + z * LZ + 0.08f * up - 0.06f * (1 - Math.Abs(y));
  }
  static void Next() { if (!join) grp++; }

  // ---------- round things ----------
  public static void Ball(Mat mt, float x, float y, float z, float r) { Ball(mt, x, y, z, r, r, r, null); }
  public static void Ball(Mat mt, float x, float y, float z, float rx, float ry, float rz) {
    Ball(mt, x, y, z, rx, ry, rz, null);
  }
  public static void Ball(Mat mt, float x, float y, float z, float rx, float ry, float rz, Pat p) {
    Next();
    if (rx <= 0 || ry <= 0 || rz <= 0) return;
    float cx = m[0] * x + m[1] * y + m[2] * z + m[3], cy = m[4] * x + m[5] * y + m[6] * z + m[7], cz = m[8] * x +
        m[9] * y + m[10] * z + m[11], s2 = m[0] * m[0] + m[4] * m[4] + m[8] * m[8];
    float ax = m[0] * rx, ay = m[4] * rx, az = m[8] * rx, bx = m[1] * ry, by = m[5] * ry, bz = m[9] * ry, dx =
        m[2] * rz, dy = m[6] * rz, dz = m[10] * rz, ia = 1 / (s2 * rx * rx), ib = 1 / (s2 * ry * ry), id =
        1 / (s2 * rz * rz);
    float ex = (float)Math.Sqrt(ax * ax + bx * bx + dx * dx), ey = (float)Math.Sqrt(ay * ay + by * by + dy * dy),
        a1 = az * ia, b1 = bz * ib, d1 = dz * id, A = a1 * a1 + b1 * b1 + d1 * d1;
    if (A < 1e-12f) return;
    int j0 = Math.Max(2, (int)Math.Floor(cy - ey) + O), j1 = Math.Min(N - 3, (int)Math.Ceiling(cy + ey) + O), i0 =
        Math.Max(2, (int)Math.Floor(cx - ex) + O), i1 = Math.Min(N - 3, (int)Math.Ceiling(cx + ex) + O);
    for (int j = j0; j <= j1; j++)
      for (int i = i0; i <= i1; i++) {
        float X = i - O + 0.5f - cx, Y = j - O + 0.5f - cy, sa = (ax * X + ay * Y) * ia, sb = (bx * X + by * Y) * ib,
            sd = (dx * X + dy * Y) * id, B = sa * a1 + sb * b1 + sd * d1, D =
            B * B - A * (sa * sa + sb * sb + sd * sd - 1);
        if (D < 0) continue;
        D = (float)Math.Sqrt(D);
        float t = (-B + D) / A, pa = sa + t * a1, pb = sb + t * b1, pd = sd + t * d1;
        Mat q = mt;
        float flip = 1;
        if (p != null) {
          q = p(pa, pb, pd);
          if (q == null) {
            t = (-B - D) / A;
            pa = sa + t * a1;
            pb = sb + t * b1;
            pd = sd + t * d1;
            q = p(pa, pb, pd);
            if (q == null) continue;
            flip = -1;
          }
        }
        if (q.flat) {
          Set(i, j, cz + t, q, 3);
          continue;
        }
        float u = pa * ia, v = pb * ib, w = pd * id, nx = u * ax + v * bx + w * dx, ny = u * ay + v * by + w * dy,
            nz = u * az + v * bz + w * dz, L = flip / (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
        if (fres > 0) {
          float g = 1 - Math.Abs(nz * L);
          extra = fres * g * g * g;
        }
        Set(i, j, cz + t, q, Band((nx * LX + ny * LY + nz * LZ) * L, q.shine));
      }
  }

  // ---------- meshes ----------
  const int VM = 12000;
  static readonly float[] X_ = new float[VM], Y_ = new float[VM], Z_ = new float[VM], NX = new float[VM], NY =
      new float[VM], NZ = new float[VM], U_ = new float[VM], V_ = new float[VM];
  static int vn;
  static int Vtx(float x, float y, float z, float nx, float ny, float nz, float u, float v) {
    if (vn >= VM) vn = 0;
    int i = vn++;
    X_[i] = m[0] * x + m[1] * y + m[2] * z + m[3];
    Y_[i] = m[4] * x + m[5] * y + m[6] * z + m[7];
    Z_[i] = m[8] * x + m[9] * y + m[10] * z + m[11];
    float a = m[0] * nx + m[1] * ny + m[2] * nz, b = m[4] * nx + m[5] * ny + m[6] * nz, c = m[8] * nx + m[9] * ny +
        m[10] * nz, l = (float)Math.Sqrt(a * a + b * b + c * c);
    if (l < 1e-6f) l = 1;
    NX[i] = a / l;
    NY[i] = b / l;
    NZ[i] = c / l;
    U_[i] = u;
    V_[i] = v;
    return i;
  }
  // both = seen from both sides (cloth, paper); otherwise only the outside is drawn
  static void Tri(int a, int b, int c, Mat mt, Pat p, float face, bool both) {
    float ax = X_[a], ay = Y_[a], az = Z_[a], bx = X_[b] - ax, by = Y_[b] - ay, bz = Z_[b] - az, cx = X_[c] - ax,
        cy = Y_[c] - ay, cz = Z_[c] - az, ar = bx * cy - cx * by;
    if (ar < 1e-5f && ar > -1e-5f) return;
    float gx = by * cz - bz * cy, gy = bz * cx - bx * cz, sx = NX[a] + NX[b] + NX[c], sy = NY[a] + NY[b] + NY[c],
        sz = NZ[a] + NZ[b] + NZ[c];
    bool seen = (gx * sx + gy * sy + ar * sz >= 0) == (ar > 0);
    if (!seen && !both) return;
    float fl = seen ? 1 : -1;
    if (both) face = fl;
    // d/dx and d/dy of a value = b-difference * A + c-difference * B
    float Ax = cy / ar, Bx = -by / ar, Ay = -cx / ar, By = bx / ar;
    float zx = bz * Ax + cz * Bx, zy = bz * Ay + cz * By, la = (NX[a] * LX + NY[a] * LY + NZ[a] * LZ) * fl, lb =
        (NX[b] * LX + NY[b] * LY + NZ[b] * LZ) * fl - la, lc = (NX[c] * LX + NY[c] * LY + NZ[c] * LZ) * fl - la, lx =
        lb * Ax + lc * Bx, ly = lb * Ay + lc * By;
    bool even = Math.Abs(lb) + Math.Abs(lc) < 1e-4f;
    if (even) la = Even(NX[a] * fl, NY[a] * fl, NZ[a] * fl);
    int band0 = mt == null ? 3 : mt.flat ? 3 : Band(la, mt.shine);
    float ux = 0, uy = 0, vx = 0, vy = 0;
    if (p != null) {
      float ub = U_[b] - U_[a], uc = U_[c] - U_[a], vb = V_[b] - V_[a], vc = V_[c] - V_[a];
      ux = ub * Ax + uc * Bx;
      uy = ub * Ay + uc * By;
      vx = vb * Ax + vc * Bx;
      vy = vb * Ay + vc * By;
    }
    float y0 = Math.Min(0, Math.Min(by, cy)) + ay, y1 = Math.Max(0, Math.Max(by, cy)) + ay;
    int j0 = Math.Max(2, (int)Math.Ceiling(y0 - 0.5f) + O), j1 =
        Math.Min(N - 3, (int)Math.Ceiling(y1 - 0.5f) - 1 + O);
    for (int j = j0; j <= j1; j++) {
      float y = j - O + 0.5f - ay, l = 1e9f, r = -1e9f, t;
      if ((0 <= y) != (by <= y)) {
        t = y / by * bx;
        if (t < l) l = t;
        if (t > r) r = t;
      }
      if ((by <= y) != (cy <= y)) {
        t = bx + (y - by) / (cy - by) * (cx - bx);
        if (t < l) l = t;
        if (t > r) r = t;
      }
      if ((cy <= y) != (0 <= y)) {
        t = cx + (y - cy) / -cy * -cx;
        if (t < l) l = t;
        if (t > r) r = t;
      }
      if (r < l) continue;
      int i0 = Math.Max(2, (int)Math.Ceiling(l + ax - 0.5f) + O), i1 =
          Math.Min(N - 3, (int)Math.Ceiling(r + ax - 0.5f) - 1 + O);
      for (int i = i0; i <= i1; i++) {
        float x = i - O + 0.5f - ax, z = az + zx * x + zy * y;
        if (z < zb[j * N + i]) continue;
        Mat q = mt;
        if (p != null) {
          q = p(U_[a] + ux * x + uy * y, V_[a] + vx * x + vy * y, face);
          if (q == null) continue;
        }
        Set(i, j, z, q, q.flat ? 3 : even && q == mt ? band0 : Band(la + lx * x + ly * y, q.shine));
      }
    }
  }
  // a shape turned on a lathe around the up-and-down axis: height, radius, height, radius... from one end to the other
  public static void Lathe(Mat mt, float[] pr, Pat p = null, bool smooth = true, int seg = 28, bool open = false) {
    Next();
    int n = pr.Length / 2;
    float[] sa = new float[seg + 1], ca = new float[seg + 1];
    for (int j = 0; j <= seg; j++) {
      double a = j * 6.283185 / seg;
      sa[j] = (float)Math.Sin(a);
      ca[j] = (float)Math.Cos(a);
    }
    float dirY = pr[2 * n - 2] >= pr[0] ? 1 : -1;
    int prev = -1;
    for (int i = 0; i + 1 < n; i++) {
      float y0 = pr[2 * i], r0 = pr[2 * i + 1], y1 = pr[2 * i + 2], r1 = pr[2 * i + 3];
      if (y0 == y1 && r0 == r1) {
        prev = -1;
        continue;
      }
      float na = 0, nb = 0, ma = 0, mb2 = 0;
      Slope(y0, r0, y1, r1, dirY, ref na, ref nb);
      ma = na;
      mb2 = nb;
      float qa = na, qb = nb;
      if (smooth && i > 0) Slope(pr[2 * i - 2], pr[2 * i - 1], y0, r0, dirY, ref na, ref nb);
      if (smooth && i + 2 < n) Slope(y1, r1, pr[2 * i + 4], pr[2 * i + 5], dirY, ref ma, ref mb2);
      vn = vn + 2 * (seg + 1) >= VM ? 0 : vn;
      int a0 = vn;
      for (int j = 0; j <= seg; j++) Vtx(sa[j] * r0, y0, ca[j] * r0, sa[j] * na, nb, ca[j] * na, j / (float)seg, y0);
      int b0 = vn;
      for (int j = 0; j <= seg; j++) Vtx(sa[j] * r1, y1, ca[j] * r1, sa[j] * ma, mb2, ca[j] * ma, j / (float)seg, y1);
      for (int j = 0; j < seg; j++) {
        Tri(a0 + j, a0 + j + 1, b0 + j, mt, p, 0, open);
        Tri(a0 + j + 1, b0 + j + 1, b0 + j, mt, p, 0, open);
      }
      prev = b0;
    }
    if (!open) {
      if (pr[1] > 0) Cap(mt, p, pr[0], pr[1], -dirY, sa, ca, seg);
      if (pr[2 * n - 1] > 0) Cap(mt, p, pr[2 * n - 2], pr[2 * n - 1], dirY, sa, ca, seg);
    }
  }
  static void Slope(float y0, float r0, float y1, float r1, float d, ref float a, ref float b) {
    float dy = (y1 - y0) * d, dr = (r1 - r0) * d, l = (float)Math.Sqrt(dy * dy + dr * dr);
    if (l < 1e-6f) return;
    a += dy / l;
    b += -dr / l;
  }
  static void Cap(Mat mt, Pat p, float y, float r, float up, float[] sa, float[] ca, int seg) {
    vn = vn + seg + 3 >= VM ? 0 : vn;
    int c = Vtx(0, y, 0, 0, up, 0, 0.5f, y), a = vn;
    for (int j = 0; j <= seg; j++) Vtx(sa[j] * r, y, ca[j] * r, 0, up, 0, j / (float)seg, y);
    for (int j = 0; j < seg; j++) Tri(c, a + j, a + j + 1, mt, p, up, false);
  }
  // a round bar between two points
  public static void Tube(Mat mt, float x0, float y0, float z0, float x1, float y1, float z1, float r0, float r1,
      Pat p = null, int seg = 14) {
    V3 d = new V3(x1 - x0, y1 - y0, z1 - z0);
    float L = d.Len;
    if (L < 1e-4f) return;
    V3 u = d * (1 / L), s = V3.Cross(u, Math.Abs(u.z) > 0.9f ? new V3(1, 0, 0) : new V3(0, 0, 1)).Unit, w =
        V3.Cross(s, u).Unit;
    Push();
    Move(x0, y0, z0);
    Basis(s, u, w);
    Lathe(mt, new float[] { 0, r0, L, r1 }, p, false, seg, false);
    Pop();
  }
  static void Basis(V3 a, V3 b, V3 c) {
    for (int i = 0; i < 12; i += 4) {
      float p = m[i], q = m[i + 1], r = m[i + 2];
      m[i] = p * a.x + q * a.y + r * a.z;
      m[i + 1] = p * b.x + q * b.y + r * b.z;
      m[i + 2] = p * c.x + q * c.y + r * c.z;
    }
  }
  // a bent bar through many points
  public static void Pipe(Mat mt, float r0, float r1, params float[] xyz) {
    int n = xyz.Length / 3;
    Next();
    bool j0 = join;
    join = true;
    for (int i = 0; i + 1 < n; i++) {
      float a = r0 + (r1 - r0) * i / (n - 1f), b = r0 + (r1 - r0) * (i + 1) / (n - 1f);
      Tube(mt, xyz[3 * i], xyz[3 * i + 1], xyz[3 * i + 2], xyz[3 * i + 3], xyz[3 * i + 4], xyz[3 * i + 5], a, b,
          null, 10);
      Ball(mt, xyz[3 * i + 3], xyz[3 * i + 4], xyz[3 * i + 5], b);
    }
    join = j0;
  }
  // cloth, paper, wings: any surface; na x nb little squares
  static V3[] sp = new V3[0];
  public static void Cloth(Mat mt, int na, int nb, Surf f, Pat p = null) {
    Next();
    int w = na + 1;
    if (sp.Length < w * (nb + 1)) sp = new V3[w * (nb + 1)];
    for (int j = 0; j <= nb; j++) for (int i = 0; i <= na; i++) sp[j * w + i] = f(i / (float)na, j / (float)nb);
    vn = 0;
    for (int j = 0; j <= nb; j++)
      for (int i = 0; i <= na; i++) {
        V3 a = sp[j * w + Math.Min(na, i + 1)] - sp[j * w + Math.Max(0, i - 1)], b =
            sp[Math.Min(nb, j + 1) * w + i] - sp[Math.Max(0, j - 1) * w + i], n = V3.Cross(a, b).Unit, q =
            sp[j * w + i];
        Vtx(q.x, q.y, q.z, n.x, n.y, n.z, i / (float)na, j / (float)nb);
      }
    for (int j = 0; j < nb; j++)
      for (int i = 0; i < na; i++) {
        int a = j * w + i;
        Tri(a, a + 1, a + w, mt, p, 1, true);
        Tri(a + 1, a + w + 1, a + w, mt, p, 1, true);
      }
  }
  // three or four corners, seen from both sides
  public static void Flap(Mat mt, params float[] q) { Flap(mt, null, q); }
  public static void Flap(Mat mt, Pat p, params float[] q) {
    Next();
    int n = q.Length / 3;
    V3 a = new V3(q[0], q[1], q[2]), b = new V3(q[3], q[4], q[5]), c = new V3(q[6], q[7], q[8]), nn =
        V3.Cross(b - a, c - a).Unit;
    vn = 0;
    float[] us = { 0, 1, 1, 0 }, vs = { 0, 0, 1, 1 };
    for (int i = 0; i < n; i++) Vtx(q[3 * i], q[3 * i + 1], q[3 * i + 2], nn.x, nn.y, nn.z, us[i], vs[i]);
    Tri(0, 1, 2, mt, p, 1, true);
    if (n > 3) Tri(0, 2, 3, mt, p, 1, true);
    // seen on its edge: still a line
    if (Math.Abs(NZ[0]) < 0.3f && mt != null) {
      int bd = Band(Math.Abs(NX[0] * LX + NY[0] * LY), 0);
      for (int i = 0; i < n; i++) Trace(mt, i, (i + 1) % n, bd);
    }
  }
  static void Trace(Mat mt, int a, int b, int band) {
    Seg(mt, X_[a], Y_[a], Z_[a], X_[b], Y_[b], Z_[b], 1, 1, band, 0, 0);
  }

  // ---------- square things ----------
  // faces for the pattern: 0 near side, 1 far side, 2 front, 3 back, 4 top, 5 bottom; the place on it is given in units
  public static void Box(Mat mt, float x0, float y0, float z0, float x1, float y1, float z1, Pat p = null) {
    Next();
    vn = 0;
    Face4(mt, p, 0, x0, y0, z1, x1, y0, z1, x1, y1, z1, x0, y1, z1, 0, 0, 1, x0, y0, x1, y1);
    Face4(mt, p, 1, x0, y0, z0, x1, y0, z0, x1, y1, z0, x0, y1, z0, 0, 0, -1, x0, y0, x1, y1);
    Face4(mt, p, 2, x1, y0, z0, x1, y0, z1, x1, y1, z1, x1, y1, z0, 1, 0, 0, z0, y0, z1, y1);
    Face4(mt, p, 3, x0, y0, z0, x0, y0, z1, x0, y1, z1, x0, y1, z0, -1, 0, 0, z0, y0, z1, y1);
    Face4(mt, p, 4, x0, y0, z0, x1, y0, z0, x1, y0, z1, x0, y0, z1, 0, -1, 0, x0, z0, x1, z1);
    Face4(mt, p, 5, x0, y1, z0, x1, y1, z0, x1, y1, z1, x0, y1, z1, 0, 1, 0, x0, z0, x1, z1);
  }
  static void Face4(Mat mt, Pat p, int f, float ax, float ay, float az, float bx, float by, float bz, float cx,
      float cy, float cz, float dx, float dy, float dz, float nx, float ny, float nz, float u0, float v0, float u1,
      float v1) {
    int a = vn;
    Vtx(ax, ay, az, nx, ny, nz, u0, v0);
    if (NZ[a] <= 0.001f) {
      vn = a;
      return;
    }
    Vtx(bx, by, bz, nx, ny, nz, u1, v0);
    Vtx(cx, cy, cz, nx, ny, nz, u1, v1);
    Vtx(dx, dy, dz, nx, ny, nz, u0, v1);
    Tri(a, a + 1, a + 2, mt, p, f, false);
    Tri(a, a + 2, a + 3, mt, p, f, false);
  }
  // a flat shape cut out of a board: outline in x, y; from z0 to z1
  public static void Plate(Mat mt, float z0, float z1, params float[] xy) { Plate(mt, null, z0, z1, xy); }
  static float[] pxs = new float[64], pys = new float[64], cr = new float[64];
  public static void Plate(Mat mt, Pat p, float z0, float z1, params float[] xy) {
    Next();
    int n = xy.Length / 2;
    if (pxs.Length < n) {
      pxs = new float[n];
      pys = new float[n];
      cr = new float[n];
    }
    float s = (float)Math.Sqrt(m[0] * m[0] + m[4] * m[4] + m[8] * m[8]), nx = m[2] / s, ny = m[6] / s, nz =
        m[10] / s, det = m[0] * m[5] - m[1] * m[4];
    bool thin = (z1 - z0) * s < 1;
    float z = nz >= 0 ? z1 : z0, sg = nz >= 0 ? 1 : -1;
    if (Math.Abs(det) > 1e-4f)
      Fill(mt, p, z, n, xy, det, Band(Even(nx * sg, ny * sg, nz * sg), mt == null ? 0 : mt.shine), sg);
    float area = 0;
    for (int i = 0; i < n; i++) {
      int q = (i + 1) % n;
      area += xy[2 * i] * xy[2 * q + 1] - xy[2 * q] * xy[2 * i + 1];
    }
    float o = area >= 0 ? 1 : -1;
    if (!thin) {
      vn = 0;
      for (int i = 0; i < n; i++) {
        int q = (i + 1) % n;
        float ax = xy[2 * i], ay = xy[2 * i + 1], bx = xy[2 * q], by = xy[2 * q + 1];
        Face4(mt ?? wall, null, 0, ax, ay, z0, bx, by, z0, bx, by, z1, ax, ay, z1, (by - ay) * o, -(bx - ax) * o, 0,
            0, 0, 0, 0);
      }
    } else if (Math.Abs(nz) < 0.35f)
      for (int i = 0; i < n; i++) {
        int q = (i + 1) % n;
        Line(mt ?? wall, xy[2 * i], xy[2 * i + 1], z, xy[2 * q], xy[2 * q + 1], z, 1, 3);
      }
  }
  // colour of the cut edges of a plate that has only a pattern
  public static Mat wall;
  static void Fill(Mat mt, Pat p, float z, int n, float[] xy, float det, int band, float side) {
    float tx = m[2] * z + m[3], ty = m[6] * z + m[7], tz = m[10] * z + m[11], a = 1e9f, b = -1e9f;
    for (int i = 0; i < n; i++) {
      pxs[i] = m[0] * xy[2 * i] + m[1] * xy[2 * i + 1] + tx;
      pys[i] = m[4] * xy[2 * i] + m[5] * xy[2 * i + 1] + ty;
      a = Math.Min(a, pys[i]);
      b = Math.Max(b, pys[i]);
    }
    int j0 = Math.Max(2, (int)Math.Ceiling(a - 0.5f) + O), j1 = Math.Min(N - 3, (int)Math.Ceiling(b - 0.5f) - 1 + O);
    for (int j = j0; j <= j1; j++) {
      float y = j - O + 0.5f;
      int c = 0;
      for (int i = 0; i < n; i++) {
        int q = (i + 1) % n;
        if ((pys[i] <= y) != (pys[q] <= y)) cr[c++] = pxs[i] + (y - pys[i]) / (pys[q] - pys[i]) * (pxs[q] - pxs[i]);
      }
      Array.Sort(cr, 0, c);
      for (int h = 0; h + 1 < c; h += 2) {
        int i0 = Math.Max(2, (int)Math.Ceiling(cr[h] - 0.5f) + O), i1 =
            Math.Min(N - 3, (int)Math.Ceiling(cr[h + 1] - 0.5f) - 1 + O);
        for (int i = i0; i <= i1; i++) {
          float X = i - O + 0.5f - tx, Y = y - ty, lx = (X * m[5] - Y * m[1]) / det, ly = (Y * m[0] - X * m[4]) / det;
          Mat q = mt;
          if (p != null) {
            q = p(lx, ly, side);
            if (q == null) continue;
          }
          Set(i, j, m[8] * lx + m[9] * ly + tz, q, q.flat ? 3 : band);
        }
      }
    }
  }

  // ---------- lines and dots: always whole pixels wide ----------
  public static void Line(Mat mt, float x0, float y0, float z0, float x1, float y1, float z1, int w = 1, int band =
      3, float lift = 0.8f) {
    Next();
    V3 a = At(x0, y0, z0), b = At(x1, y1, z1);
    Seg(mt, a.x, a.y, a.z, b.x, b.y, b.z, w, w, band, lift, 0);
  }
  // a rope: the strands show as steps of light and dark
  public static void Rope(Mat mt, float x0, float y0, float z0, float x1, float y1, float z1, int w = 1) {
    Next();
    V3 a = At(x0, y0, z0), b = At(x1, y1, z1);
    Seg(mt, a.x, a.y, a.z, b.x, b.y, b.z, w, w, 3, 0.8f, 3);
  }
  public static void Path(Mat mt, int w, int band, params float[] xyz) {
    for (int i = 0; i + 5 < xyz.Length; i += 3) {
      bool j = join;
      Line(mt, xyz[i], xyz[i + 1], xyz[i + 2], xyz[i + 3], xyz[i + 4], xyz[i + 5], w, band);
      join = true;
      if (i + 8 >= xyz.Length) join = j;
    }
    join = false;
  }
  static void Seg(Mat mt, float x0, float y0, float z0, float x1, float y1, float z1, int w, int h, int band,
      float lift, int twist) {
    int n = (int)Math.Ceiling(Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)));
    if (n > 2000) return;
    int ow = (w - 1) / 2, oh = (h - 1) / 2;
    for (int s = 0; s <= n; s++) {
      float t = n == 0 ? 0 : s / (float)n;
      int i = (int)Math.Floor(x0 + (x1 - x0) * t) + O - ow, j = (int)Math.Floor(y0 + (y1 - y0) * t) + O - oh;
      float z = z0 + (z1 - z0) * t + lift;
      int b = twist > 0 && s / twist % 2 == 1 ? band - 1 : band;
      for (int v = 0; v < h; v++)
        for (int u = 0; u < w; u++)
          Set(i + u, j + v, z, mt, (w > 1 && (u == w - 1 || v == h - 1) && !mt.flat ? Math.Max(0, b - 1) : b) | RAW);
    }
  }
  // a small block of w x h picture pixels at that point
  public static void Dot(Mat mt, float x, float y, float z, int w = 1, int h = 1, int band = 3, float lift = 1) {
    Next();
    V3 a = At(x, y, z);
    int i = (int)Math.Floor(a.x - (w - 1) / 2f) + O, j = (int)Math.Floor(a.y - (h - 1) / 2f) + O;
    for (int v = 0; v < h; v++) for (int u = 0; u < w; u++) Set(i + u, j + v, a.z + lift, mt, band | RAW);
  }
  // a tiny picture that always faces you, one letter per picture pixel; its middle on that point. Only for things as small as a face
  public static void Stamp(string rows, float x, float y, float z, bool flip = false, float lift = 1) {
    Next();
    V3 a = At(x, y, z);
    string[] r = rows.Split('/');
    int w = 0;
    foreach (string q in r) w = Math.Max(w, q.Length);
    int i0 = (int)Math.Floor(a.x - w / 2f + 0.5f) + O, j0 = (int)Math.Floor(a.y - r.Length / 2f + 0.5f) + O;
    for (int j = 0; j < r.Length; j++)
      for (int i = 0; i < r[j].Length; i++) {
        char ch = r[j][i];
        if (ch == '.' || ch == ' ') continue;
        Set(i0 + (flip ? w - 1 - i : i), j0 + j, a.z + lift, Mat.Of(ch.ToString()), 3 | RAW);
      }
  }

  // a small picture painted on a flat place that looks along x: one letter per unit, its middle on that point; from the back nothing is seen
  public static void Decal(string rows, float x, float y, float z) {
    string[] r = rows.Split('/');
    int h = r.Length, w = 0;
    foreach (string q in r) w = Math.Max(w, q.Length);
    if (m[8] <= 0.02f * k) return;
    float a = w / 2f, b = h / 2f;
    Flap(null, delegate(float u, float v, float f) {
      int i = Math.Min(w - 1, (int)(u * w)), j = Math.Min(h - 1, (int)(v * h));
      if (i >= r[j].Length) return null;
      char ch = r[j][i];
      return ch == '.' || ch == ' ' ? null : Mat.Glow(ch.ToString());
    }, x, y - b, z + a, x, y - b, z - a, x, y + b, z - a, x, y + b, z + a);
  }
  // a picture as a flat thing with some thickness, seen from the front as it is drawn; middle of its lower edge on
  // 0,0. In whole picture pixels. d0 = half as thick at the rim, d1 inside
  static readonly Dictionary<string, float[]> deep = new Dictionary<string, float[]>();
  public static void Card(string rows, float d0, float d1) {
    string[] r = rows.Split('/');
    int h = r.Length, w = 0;
    foreach (string q in r) w = Math.Max(w, q.Length);
    float[] dp;
    string key = rows + d0 + "," + d1;
    if (!deep.TryGetValue(key, out dp)) {
      dp = new float[w * h];
      for (int j = 0; j < h; j++)
        for (int i = 0; i < w; i++) {
          if (!Ink1(r, i, j)) continue;
          bool rim = !Ink1(r, i - 1, j) || !Ink1(r, i + 1, j) || !Ink1(r, i, j - 1) || !Ink1(r, i, j + 1);
          dp[j * w + i] = rim ? d0 : d1;
        }
      deep[key] = dp;
    }
    Push();
    Grow(1 / (float)Math.Sqrt(m[1] * m[1] + m[5] * m[5] + m[9] * m[9]));
    int x0 = -w / 2;
    Next();
    bool jn = join;
    join = true;
    for (int j = 0; j < h; j++)
      for (int i = 0; i < r[j].Length; i++) {
        float d = dp[j * w + i];
        if (d <= 0) continue;
        string c = r[j][i].ToString();
        Mat a = Mat.Glow(c), b = Mat.Dim(Mat.Of(c));
        Box(null, x0 + i, j - h, -d, x0 + i + 1, j - h + 1, d, delegate(float u, float v, float f) {
          return f < 2 ? a : b;
        });
      }
    join = jn;
    Pop();
  }
  static bool Ink1(string[] r, int i, int j) {
    return j >= 0 && j < r.Length && i >= 0 && i < r[j].Length && r[j][i] != '.' && r[j][i] != ' ';
  }

  // ---------- finished: edges catch the light on top and are darker below and on the right, as on him ----------
  public static void Out(Sheet back, Sheet front) {
    int fl = N, ft = N, fr = -1, fm = -1, kl = N, kt = N, kr = -1, km = -1;
    float t1 = 0.9f * k, t2 = 3.2f * k;
    for (int j = bt; j <= bm; j++)
      for (int q = j * N + bl, i = bl; i <= br; i++, q++) {
        float z = zb[q];
        int c = 0, d = 0;
        bool fr0 = false;
        if (z > NONE) {
          Mat mt = Mat.At(mb[q]);
          int b = bb[q];
          if ((b & RAW) != 0) b &= 7;
          else if (!mt.flat) {
            int g = gb[q];
            bool eu = Drop(q - N, g, z, t1, t2), ed = Drop(q + N, g, z, t1, t2), er = Drop(q + 1, g, z, t1, t2);
            if (eu && !ed) {
              if (b < 4) b++;
            } else if (ed || er) {
              if (b > 0) b--;
            } else if (zb[q - N] > z + t1 && gb[q - N] != g && b > 1) b--;
          }
          c = mt.c[b];
          fr0 = front != null && z > split;
        }
        int gn = near[q], gf = far[q];
        if (fr0) {
          d = c;
          c = 0;
        }
        if (gn != 0) {
          if (d != 0) d = Over(d, gn, (gn >> 24 & 255) / 255f);
          else if (front != null) d = gn;
          else gf = gf == 0 ? gn : Over(gf, gn, (gn >> 24 & 255) / 255f);
        }
        if (gf != 0 && !fr0) c = c == 0 ? gf : Over(c, gf, (gf >> 24 & 255) / 255f);
        if (c != 0) {
          ck[q] = c;
          if (i < kl) kl = i;
          if (i > kr) kr = i;
          if (j < kt) kt = j;
          if (j > km) km = j;
        }
        if (d != 0) {
          cf[q] = d;
          if (i < fl) fl = i;
          if (i > fr) fr = i;
          if (j < ft) ft = j;
          if (j > fm) fm = j;
        }
      }
    back.Load(ck, N, O, kl, kt, kr, km);
    if (front != null) front.Load(cf, N, O, fl, ft, fr, fm);
  }
  static bool Drop(int q, int g, float z, float t1, float t2) {
    return zb[q] < z - (gb[q] == g && zb[q] > NONE ? t2 : t1);
  }
  // for the tests: something nearer to you is right beside this pixel, so one small step later it may well be hidden
  public static bool Cut(int i, int j) {
    i += O;
    j += O;
    if (i < 2 || j < 2 || i > N - 3 || j > N - 3) return false;
    int q = j * N + i;
    if (zb[q] <= NONE || mb[q] == Mat.Hidden.id) return false;
    for (int b = -1; b < 2; b++) for (int a = -1; a < 2; a++) if (zb[q + b * N + a] > zb[q] + 0.9f * k) return true;
    return false;
  }
}
