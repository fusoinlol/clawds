// Clawd the desktop pet: movie night. First of all: where is the player?
// The player's rectangle out of a short burst of pictures of a browser window (5 or 6 within two seconds). No Windows calls.
//   A video is what moves inside a box with straight sides, with the page's own flat colour around it. So a side of it is a long line with a step in
//   colour OR with movement on one side only, and everything that moves lies either wholly inside or wholly outside.
//   Two answers nearly as good = no answer.
//   Only every fifth row and column is kept while a burst lasts, and wiped at its end.
// It would rather find nothing than the wrong place: they stay at home then.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

class PlayerFinder {
  // v: rows y = j * 5, all x. u: columns x = i * 5, all y
  public const int ST = 5;
  int w, h, kw, kh, n;
  int[] v, u;
  byte[] mv, mu, fv, fu;
  bool[] nv, nu;
  public string why = "";
  public double score, second;
  public int moving;
  public bool full;
  public static int D(int a, int b) {
    int r = Math.Abs(((a >> 16) & 255) - ((b >> 16) & 255)), g = Math.Abs(((a >> 8) & 255) - ((b >> 8) & 255)), l =
        Math.Abs((a & 255) - (b & 255));
    return Math.Max(r, Math.Max(g, l));
  }
  // the same memory for every burst of the same window; it is wiped after each one (Wipe)
  public void Begin(int width, int height) {
    bool same = v != null && w == width && h == height;
    w = width;
    h = height;
    kw = w / ST;
    kh = h / ST;
    n = 0;
    over.Clear();
    if (same) {
      Wipe();
      return;
    }
    v = new int[w * kh];
    u = new int[kw * h];
    mv = new byte[w * kh];
    mu = new byte[kw * h];
    fv = new byte[w * kh];
    fu = new byte[kw * h];
    nv = new bool[w * kh];
    nu = new bool[kw * h];
  }
  // no = what lies in front of the window (other windows, the two of them): nobody knows what is under it
  // another window lies there: a box with something over it is not taken (their own pictures are only passed to Feed)
  readonly List<Rectangle> over = new List<Rectangle>();
  public void Over(Rectangle q) { over.Add(q); }
  public void Feed(int[] p, List<Rectangle> no) {
    for (int j = 0; j < kh; j++) {
      int a = j * ST * w, o = j * w;
      for (int x = 0; x < w; x++) {
        int c = p[a + x] & 0xFFFFFF;
        if (n > 0) {
          int d = D(c, v[o + x]);
          if (d > mv[o + x]) mv[o + x] = (byte)d;
        }
        v[o + x] = c;
      }
      for (int x = 6; x < w - 6; x++) {
        if (D(v[o + x], v[o + x - 1]) < 9) continue;
        if (D(v[o + x - 1], v[o + x - 5]) <= 5) fv[o + x] |= 1;
        if (D(v[o + x], v[o + x + 4]) <= 5) fv[o + x - 1] |= 2;
      }
    }
    for (int y = 0; y < h; y++) {
      int a = y * w, o = y * kw;
      for (int i = 0; i < kw; i++) {
        int c = p[a + i * ST] & 0xFFFFFF;
        if (n > 0) {
          int d = D(c, u[o + i]);
          if (d > mu[o + i]) mu[o + i] = (byte)d;
        }
        u[o + i] = c;
      }
    }
    for (int y = 6; y < h - 6; y++) {
      int o = y * kw;
      for (int i = 0; i < kw; i++) {
        if (D(u[o + i], u[o - kw + i]) < 9) continue;
        if (D(u[o - kw + i], u[o - 5 * kw + i]) <= 5) fu[o + i] |= 1;
        if (D(u[o + i], u[o + 4 * kw + i]) <= 5) fu[o - kw + i] |= 2;
      }
    }
    if (no != null)
      foreach (Rectangle q in no) {
        for (int j = 0; j < kh; j++)
          if (j * ST >= q.Top && j * ST < q.Bottom)
            for (int x = Math.Max(0, q.Left); x < Math.Min(w, q.Right); x++) nv[j * w + x] = true;
        for (int y = Math.Max(0, q.Top); y < Math.Min(h, q.Bottom); y++)
          for (int i = 0; i < kw; i++) if (i * ST >= q.Left && i * ST < q.Right) nu[y * kw + i] = true;
      }
    n++;
  }
  public void Wipe() {
    foreach (Array a in new Array[] { v, u, mv, mu, fv, fu, nv, nu }) if (a != null) Array.Clear(a, 0, a.Length);
    n = 0;
  }
  class Line {
    public int at, n;
    public bool edge;
    public ushort[] hit, page, known;
  }
  class Cand {
    public Line x0, x1, y0, y1;
    public Rectangle r;
    public int page;
    public float bare, lo, loY;
    public double s;
    public string why;
  }
  // the page's colour; YouTube lays a faint glow over it, so not to the last bit
  int T, page, tol;
  bool flat;
  bool Pg(int c) { return D(c, page) <= tol && !Bk(c) || D(c, 0x0F0F0F) <= 1 || D(c, 0xFFFFFF) <= 1; }
  bool Glow(int c) {
    return page == 0x0F0F0F && ((c >> 16) & 255) <= 120 && ((c >> 8) & 255) <= 120 && (c & 255) <= 120 && !Bk(c);
  }
  double pageShare;
  static int Sum(ushort[] a, int i, int j) { return a[j] - a[i]; }

  // one side: dir 1 = outside lies at the smaller numbers
  List<Line> Lines(bool vert, int dir) {
    int L = vert ? w : h, k = vert ? kh : kw;
    byte bit = (byte)(dir > 0 ? 1 : 2);
    byte[] f = vert ? fv : fu, m = vert ? mv : mu;
    int[] c = vert ? v : u;
    bool[] no = vert ? nv : nu;
    int[] cnt = new int[L];
    byte[] ok = new byte[L * k];
    for (int i = 6; i < L - 6; i++)
      for (int j = 0; j < k; j++) {
        int o = vert ? j * w + i : i * kw + j, s = vert ? dir : dir * kw;
        if (no[o] || no[o - s] || no[o - 5 * s]) {
          ok[i * k + j] = 4;
          continue;
        }
        int r = 0;
        if (flat && (Pg(c[o - s]) && D(c[o - s], c[o - 3 * s]) <= 2 && D(c[o - s], c[o - 6 * s]) <= 2
            || Glow(c[o - s]) && D(c[o - s], c[o - 3 * s]) <= 3 && D(c[o - s], c[o - 6 * s]) <= 6))
          r = 2;
        if ((f[o] & bit) != 0 || r == 2 && D(c[o], c[o - s]) >= 4 || (m[o] > T || m[o + s] > T || m[o + 2 * s] > T)
            && m[o - s] <= T / 2 && m[o - 2 * s] <= T / 2 && m[o - 4 * s] <= T / 2)
          r |= 1;
        ok[i * k + j] = (byte)r;
        if ((r & 1) != 0) cnt[i] += r == 3 ? 3 : 2;
      }
    List<Line> all = new List<Line>();
    for (int i = 6; i < L - 6; i++) {
      if (cnt[i] < k / 5 || cnt[i] < cnt[i - 1] || cnt[i] < cnt[i + 1] || cnt[i] < cnt[i - 2] || cnt[i] < cnt[i + 2])
        continue;
      Line e = new Line();
      e.at = i;
      e.n = cnt[i];
      all.Add(e);
    }
    all.Sort(delegate(Line a, Line b) { return b.n.CompareTo(a.n); });
    if (all.Count > 26) all.RemoveRange(26, all.Count - 26);
    foreach (Line e in all) {
      e.hit = new ushort[k + 1];
      e.page = new ushort[k + 1];
      e.known = new ushort[k + 1];
      for (int j = 0; j < k; j++) {
        byte r = ok[e.at * k + j];
        e.hit[j + 1] = (ushort)(e.hit[j] + (r & 1));
        e.page[j + 1] = (ushort)(e.page[j] + ((r & 2) >> 1));
        e.known[j + 1] = (ushort)(e.known[j] + (r == 4 ? 0 : 1));
      }
    }
    Line z = new Line();
    z.edge = true;
    z.at = dir > 0 ? 0 : L - 1;
    all.Add(z);
    return all;
  }
  // how much of a side is there, and how much of what lies just outside of it is the bare page
  static bool Side(Line e, int from, int to, out float hit, out float pg) {
    hit = 0.55f;
    pg = 0.5f;
    if (e.edge) return true;
    int a = from / ST + 5, b = to / ST - 5;
    if (b - a < 8) return false;
    int k = Sum(e.known, a, b);
    if (k < (b - a) * 0.35f) return false;
    hit = Sum(e.hit, a, b) / (float)k;
    pg = Sum(e.page, a, b) / (float)k;
    return hit >= 0.42f;
  }

  // YouTube's glow around the player follows the film: it moves too, but it is smooth and dim, and no patch of the film
  bool Shine(int o) {
    return o >= w + 5 && o < v.Length - w - 5 && Dim(v[o]) && D(v[o], v[o - 5]) <= 2 && D(v[o], v[o + 5]) <= 2
        && D(v[o], v[o - w]) <= 4 && D(v[o], v[o + w]) <= 4;
  }
  bool ShineU(int o) {
    return o >= 5 * kw + 1 && o < u.Length - 5 * kw - 1 && Dim(u[o]) && D(u[o], u[o - 5 * kw]) <= 2
        && D(u[o], u[o + 5 * kw]) <= 2 && D(u[o], u[o - 1]) <= 4 && D(u[o], u[o + 1]) <= 4;
  }
  static bool Dim(int c) { return ((c >> 16) & 255) <= 130 && ((c >> 8) & 255) <= 130 && (c & 255) <= 130; }
  // patches of movement
  List<Rectangle> patches = new List<Rectangle>();
  List<int> mass = new List<int>();
  void Patches() {
    const int C = 10;
    int cw = w / C + 1, ch = h / C + 1;
    int[] c = new int[cw * ch], id = new int[cw * ch];
    for (int j = 0; j < kh; j++)
      for (int x = 0; x < w; x += 2)
        if (mv[j * w + x] > T && !nv[j * w + x] && !Shine(j * w + x)) c[(j * ST / C) * cw + x / C]++;
    patches.Clear();
    mass.Clear();
    moving = 0;
    Stack<int> st = new Stack<int>();
    List<int[]> box = new List<int[]>();
    for (int i = 0; i < c.Length; i++) {
      if (c[i] < 2 || id[i] != 0) continue;
      int me = box.Count + 1, m = 0;
      int[] b = { w, h, 0, 0 };
      st.Push(i);
      id[i] = me;
      while (st.Count > 0) {
        int q = st.Pop(), qx = q % cw, qy = q / cw;
        m++;
        b[0] = Math.Min(b[0], qx);
        b[1] = Math.Min(b[1], qy);
        b[2] = Math.Max(b[2], qx);
        b[3] = Math.Max(b[3], qy);
        for (int dy = -1; dy <= 1; dy++)
          for (int dx = -1; dx <= 1; dx++) {
            int nx = qx + dx, ny = qy + dy;
            if (nx < 0 || ny < 0 || nx >= cw || ny >= ch) continue;
            int z = ny * cw + nx;
            if (id[z] == 0 && c[z] >= 2) {
              id[z] = me;
              st.Push(z);
            }
          }
      }
      b = new int[] { b[0], b[1], b[2], b[3], m };
      box.Add(b);
    }
    // to the pixel
    foreach (int[] b in box) {
      if (b[4] < 3) continue;
      int x0 = b[0] * C, x1 = Math.Min(w, b[2] * C + C), y0 = b[1] * C, y1 = Math.Min(h, b[3] * C + C), l = w, r = 0,
          t = h, o = 0;
      for (int j = y0 / ST; j < kh && j * ST < y1; j++)
        for (int x = x0; x < x1; x++)
          if (mv[j * w + x] > T && !Shine(j * w + x)) {
            if (x < l) l = x;
            if (x > r) r = x;
          }
      for (int y = y0; y < y1; y++)
        for (int i = x0 / ST; i < kw && i * ST < x1; i++)
          if (mu[y * kw + i] > T && !ShineU(y * kw + i)) {
            if (y < t) t = y;
            if (y > o) o = y;
          }
      if (r <= l || o <= t) continue;
      patches.Add(Rectangle.FromLTRB(l, t, r + 1, o + 1));
      mass.Add(b[4]);
      moving += b[4];
    }
  }
  // is a patch cut by the box? Then the box is not the player. Gives back how much of the movement lies inside
  double Inside(int x0, int y0, int x1, int y1) {
    int m = 0;
    for (int i = 0; i < patches.Count; i++) {
      Rectangle p = patches[i];
      const int E = 5;
      bool outside = p.Right <= x0 + E || p.Left >= x1 - E || p.Bottom <= y0 + E || p.Top >= y1 - E, inside =
          p.Left >= x0 - E && p.Right <= x1 + 1 + E && p.Top >= y0 - E && p.Bottom <= y1 + 1 + E;
      if (outside) continue;
      if (!inside) return -1;
      m += mass[i];
    }
    return moving == 0 ? 0 : m / (double)moving;
  }
  // nothing to be seen in it (a bar with glow on it, an empty panel): no picture
  bool Plain(int x0, int y0, int x1, int y1) {
    int k = 0, a = 0;
    for (int j = y0 / ST + 2; j < y1 / ST - 2; j += 3)
      for (int x = x0 + 10; x < x1 - 10; x += 7) {
        a++;
        int o = j * w + x;
        if (D(v[o], v[o + 3]) >= 9 || D(v[o], v[o + w]) >= 12) k++;
      }
    return k < a * 0.01;
  }
  // a smooth lane runs right through it from side to side, and runs on outside without a step: then it is two things
  // with the page (and its glow) between them
  bool Split(int x0, int y0, int x1, int y1, Line lx0, Line lx1, Line ly0, Line ly1) {
    int j0 = y0 / ST, j1 = y1 / ST, i0 = x0 / ST, i1 = x1 / ST;
    for (int x = x0 + 26; x < x1 - 26; x += 3) {
      int k = 0, a = 0;
      for (int j = j0 + 2; j < j1 - 1; j++) {
        int o = j * w + x;
        a++;
        if (nv[o] || !Bk(v[o]) && D(v[o], v[o - w]) <= 4 && D(v[o], v[o + 2]) <= 3) k++;
        else if (a > 20 && k < a * 0.9) break;
      }
      if (k > a * 0.97 && !(Step(ly0, x) && Step(ly1, x))
          && On(j0 - 1 >= 0 ? flat && D(v[(j0 - 1) * w + x], page) <= 1 && D(v[(j0 + 2) * w + x], page) > 1 ? 99
          : D(v[(j0 + 2) * w + x], v[(j0 - 1) * w + x]) : 99, j1 + 2 < kh
          ? D(v[(j1 - 1) * w + x], v[(j1 + 2) * w + x]) : 99)) {
        splitAt = "x " + x;
        return true;
      }
    }
    for (int y = y0 + 26; y < y1 - 26; y += 3) {
      int k = 0, a = 0;
      for (int i = i0 + 2; i < i1 - 1; i++) {
        int o = y * kw + i;
        a++;
        if (nu[o] || !Bk(u[o]) && D(u[o], u[o - 1]) <= 4 && D(u[o], u[o + 2 * kw]) <= 3) k++;
        else if (a > 20 && k < a * 0.9) break;
      }
      if (k > a * 0.97 && !(Step(lx0, y) && Step(lx1, y))
          && On(i0 - 1 >= 0 ? D(u[y * kw + i0 + 2], u[y * kw + i0 - 1]) : flat && D(u[y * kw + i0 + 2], page) <= 1
          ? 0 : 99, x1 > w - 70 && flat && D(u[y * kw + i1 - 1], page) <= 1 ? 0 : i1 + 2 < kw
          ? D(u[y * kw + i1 - 1], u[y * kw + i1 + 2]) : 99)) {
        splitAt = "y " + y;
        return true;
      }
    }
    return false;
  }
  // a flat dark film is a smooth lane as well, but it ends at both sides of the box, with a small step
  static bool Step(Line e, int at) {
    if (e == null || e.edge) return false;
    int j = at / ST, a = Math.Max(0, j - 2), b = Math.Min(e.hit.Length - 1, j + 3);
    return Sum(e.hit, a, b) >= (b - a) * 0.7;
  }
  // Both sides run on past the lower (or upper) edge: that edge is something in the film (the red line), and the
  // player is bigger. 2 = the upper and the lower edge
  // run on to the left and to the right: a picture with dark bars beside it, the player is as wide as the window
  static float Along(Line e, int from, int to) {
    if (e == null || e.edge) return 0;
    int a = Math.Max(0, from / ST), b = Math.Min(e.hit.Length - 1, to / ST);
    if (b - a < 6) return 0;
    int k = Sum(e.known, a, b);
    return k * 2 < b - a ? 0 : Sum(e.hit, a, b) / (float)k;
  }
  int Cut(Rectangle q, List<Line> l, List<Line> r, List<Line> t, List<Line> b) {
    Line x0 = Near(l, q.Left), x1 = Near(r, q.Right - 1), y0 = Near(t, q.Top), y1 = Near(b, q.Bottom - 1);
    if (Math.Min(Along(x0, q.Bottom + 8, q.Bottom + 50), Along(x1, q.Bottom + 8, q.Bottom + 50)) > 0.8f
        || Math.Min(Along(x0, q.Top - 50, q.Top - 8), Along(x1, q.Top - 50, q.Top - 8)) > 0.8f)
      return 1;
    int rim = w - q.Right > 90 ? w - 70 : w;
    if (q.Left < 40 || w - q.Right < 40 || Math.Abs(q.Left - (w - q.Right)) > 60) return 0;
    return Math.Min(Math.Min(Along(y0, 0, q.Left - 8), Along(y1, 0, q.Left - 8)),
        Math.Min(Along(y0, q.Right + 8, rim), Along(y1, q.Right + 8, rim))) > 0.3f && Along(y0, 0, q.Left - 8) +
        Along(y1, 0, q.Left - 8) + Along(y0, q.Right + 8, rim) + Along(y1, q.Right + 8, rim) > 1.5f ? 2 : 0;
  }
  static Line Near(List<Line> a, int at) {
    Line z = null;
    foreach (Line e in a) if (!e.edge && Math.Abs(e.at - at) <= 1 && (z == null || e.n > z.n)) z = e;
    return z;
  }
  static bool On(int a, int b) {
    return a == 99 ? b <= 3 : b == 99 ? a <= 3 : a <= 9 && b <= 9 && Math.Min(a, b) <= 4;
  }
  static bool Bk(int c) { return ((c >> 16) & 255) <= 5 && ((c >> 8) & 255) <= 5 && (c & 255) <= 5; }
  bool DarkX(int x, int t, int b, double most) {
    if (x < 0 || x >= w) return false;
    int k = 0, a = 0;
    for (int j = t / ST + 3; j < b / ST - 2; j++) {
      a++;
      if (nv[j * w + x] || Bk(v[j * w + x])) k++;
    }
    return a > 0 && k > a * most;
  }
  // ... and in theatre mode the glow lies on the black: smooth from top to bottom, not the page's colour, and the bare page right above and below
  bool Bare(int c) { return D(c, 0x0F0F0F) <= 1 || D(c, 0xFFFFFF) <= 1 || D(c, page) <= 1; }
  bool Bar(int x, int t, int b) { return BarKind(x, t, b, 0.88) == 2; }
  int BarKind(int x, int t, int b, double most) { return BarKind(x, t, b, most, 8); }
  // 2 = surely, 1 = could be (it looks like the page itself), 0 = no
  int BarKind(int x, int t, int b, double most, int least) {
    // open: something of the page lies over its lower end
    if (DarkX(x, t, b, most)) return 2;
    if (!flat || x < 0 || x >= w) return 0;
    int j0 = (t + ST - 1) / ST, j1 = b / ST;
    if (j0 < 2 || j1 + 2 >= kh || !Bare(v[(j0 - 2) * w + x])) return 0;
    int pc = v[(j1 + 2) * w + x], k = 0, a = 0, far = 0;
    bool open = !Bare(pc), cut = false;
    if (open) {
      if (most > 0.8) return 0;
      pc = v[(j0 - 2) * w + x];
    }
    for (int j = j0 + 2; j < j1 - 1; j++) {
      int o = j * w + x;
      bool ok = nv[o] || Dim(v[o]) && D(v[o], v[o - w]) <= 4;
      if (open && !ok) {
        if (a < (j1 - j0) * most) return 0;
        cut = true;
        break;
      }
      a++;
      if (ok) k++;
      if (D(v[o], pc) >= least) far++;
    }
    if (open && !cut) return 0;
    return k <= a * most ? 0 : far > a * 0.25 ? 2 : 1;
  }
  bool DarkY(int y, int l, int r) {
    if (y < 0 || y >= h) return false;
    int k = 0, a = 0;
    for (int i = l / ST + 3; i < r / ST - 2; i++) {
      a++;
      if (nu[y * kw + i] || Bk(u[y * kw + i])) k++;
    }
    return a > 0 && k > a * 0.88;
  }
  // from the side of the picture to the window's edge (or its scroll bar), if all of that is bar. far = how much a bar differs from the page
  int Reach(int from, int dir, int t, int b, int far) {
    int sure = 0, a = 0, x = from + 3 * dir;
    for (; x >= 0 && x < w; x += (far < 8 ? 2 : 4) * dir) {
      int k = BarKind(x, t, b, 0.7, far);
      if (k == 0) break;
      a++;
      if (k == 2) sure++;
    }
    if (dir < 0 && x >= 0 || a == 0 || sure * 2 <= a) return from;
    if (dir < 0) return 0;
    if (x <= w - 70) return from;
    x = Math.Min(w - 1, x);
    while (x > from && BarKind(x, t, b, 0.7, far) == 0) x--;
    return x;
  }
  // black beside or above a picture that is narrower or flatter than the player belongs to it
  Rectangle Black(Rectangle q) {
    int l = q.Left, r = q.Right - 1, t = q.Top, b = q.Bottom - 1;
    for (int k; (k = Bar(l - 1, t, b) ? 1 : Bar(l - 4, t, b) && Bar(l - 5, t, b) ? 4 : 0) > 0; ) l -= k;
    for (int k; (k = Bar(r + 1, t, b) ? 1 : Bar(r + 4, t, b) && Bar(r + 5, t, b) ? 4 : 0) > 0; ) r += k;
    for (int k; (k = DarkY(t - 1, l, r) ? 1 : DarkY(t - 4, l, r) && DarkY(t - 5, l, r) ? 4 : 0) > 0; ) t -= k;
    for (int k; (k = DarkY(b + 1, l, r) ? 1 : DarkY(b + 4, l, r) && DarkY(b + 5, l, r) ? 4 : 0) > 0; ) b += k;
    // the glow fades from bright to black and is just the page's colour somewhere between: on through that, when
    // there is bar again behind it, right to the window's edge
    int l2 = Reach(l, -1, t, b, 8), r2 = Reach(r, 1, t, b, 8);
    if (l2 == l && l > 0 || r2 == r && r < w - 1) {
      int l3 = Reach(l, -1, t, b, 2), r3 = Reach(r, 1, t, b, 2);
      if (l3 == 0 && r3 > w - 70) {
        l2 = 0;
        r2 = r3;
      }
    }
    l = l2;
    r = r2;
    // glow beside a player looks like a bar of it as well, but the bars go right to both edges of the window. If
    // these do not: only what is really black belongs to it
    // (narrow bars hardly differ from the page: only when both sides are like that)
    bool ends = l == 0 && r >= w - 70;
    if (!ends && l < q.Left) {
      l = q.Left;
      while (DarkX(l - 1, t, b, 0.88)) l--;
    }
    if (!ends && r > q.Right - 1) {
      r = q.Right - 1;
      while (DarkX(r + 1, t, b, 0.88)) r++;
    }
    return Rectangle.FromLTRB(l, t, r + 1, b + 1);
  }

  // plays = the browser makes sound, so a picture that does not move may be a video as well. screen = the window covers its whole monitor
  public Rectangle Result(bool plays, bool screen) {
    full = false;
    score = second = 0;
    why = "nothing";
    if (n < 2) return Rectangle.Empty;
    int[] hist = new int[256];
    int tot = 0;
    for (int i = 0; i < mv.Length; i += 3)
      if (mv[i] > 3) {
        hist[mv[i]]++;
        tot++;
      }
    T = 8;
    if (tot > 0) {
      int k = 0, q = 255;
      while (q > 0 && k < tot * 0.05) k += hist[q--];
      T = Math.Max(5, Math.Min(24, q / 5));
    }
    // YouTube's own two colours first, but any other will do (an add-on may paint it)
    Dictionary<int, int> co = new Dictionary<int, int>();
    int all = 0;
    for (int i = 0; i < v.Length; i += 7) {
      if (nv[i] || mv[i] > 2) continue;
      all++;
      int c;
      co.TryGetValue(v[i], out c);
      co[v[i]] = c + 1;
    }
    List<int> cols = new List<int>(), share = new List<int>();
    foreach (int q in new int[] { 0x0F0F0F, 0xFFFFFF }) {
      int k = 0;
      foreach (KeyValuePair<int, int> e in co) if (D(e.Key, q) <= 14 && !Bk(e.Key)) k += e.Value;
      if (k * 7.0 / v.Length > 0.05) {
        cols.Add(q);
        share.Add(k);
      }
    }
    if (cols.Count == 2 && share[1] > share[0]) {
      cols.Reverse();
      share.Reverse();
    }
    foreach (KeyValuePair<int, int> e in co)
      if (e.Value * 7.0 / v.Length > 0.1 && !Bk(e.Key) && D(e.Key, 0x0F0F0F) > 14 && D(e.Key, 0xFFFFFF) > 14
          && cols.Count < 5) {
        cols.Add(e.Key);
        share.Add(e.Value);
      }
    if (cols.Count == 0) {
      cols.Add(-1);
      share.Add(0);
    }
    Patches();
    List<Cand> good = new List<Cand>();
    Rectangle z = Rectangle.Empty;
    for (int i = 0; i < cols.Count; i++) {
      page = Math.Max(0, cols[i]);
      tol = i < 2 && (page == 0x0F0F0F || page == 0xFFFFFF) ? 14 : 3;
      flat = cols[i] >= 0;
      pageShare = share[i] * 7.0 / v.Length;
      minor = i == 1 && cols.Count > 1 && (cols[1] == 0x0F0F0F || cols[1] == 0xFFFFFF) && share[1] < share[0] * 0.6;
      Try(plays, good);
      if (good.Count > 0 && good[0].s > 0.2) break;
    }
    if (good.Count > 0) {
      score = good[0].s;
      second = good.Count > 1 ? good[1].s : 0;
      page = good[0].page;
      pageShare = page > 0 && cols.Contains(page) ? share[cols.IndexOf(page)] * 7.0 / v.Length : 0;
      why = good[0].why + string.Format(" score {0:0.000} next {1:0.000} page {2:X6} {3:0.00} T {4}", score, second,
          page, pageShare, T);
      if (score > 0.15 && second < score * (score < 0.3 ? 0.8 : 0.85)) z = good[0].r;
      else
        why = "in doubt: " + why + " | " + good[0].r + (good.Count > 1 ? " or " + good[1].r + " " + good[1].why : "");
    }
    // a weak one, and beside one of its sides lies something else than the page: not sure enough
    if (z.Width > 0 && !screen && score < 0.3 && good[0].lo < 0.3) {
      z = Rectangle.Empty;
      why = "something else than the page beside it; " + why;
    }
    // right up to the right edge but not to the left one, and no bar of tabs there: a piece of it is hidden
    if (z.Width > 0 && z.Right > w - 70 && z.Left > w - z.Right + 8
        && Bare(v[Math.Max(0, z.Top / ST - 3) * w + z.Left - 10])) {
      Rectangle half = z;
      z = Rectangle.Empty;
      why = "in doubt: only half of it can be seen (from " + half.X + " to " + half.Right + "); " + why;
    }
    // YouTube's player lies right under its top bar. Something much further down is an advertisement or a small film in the page
    if (z.Width > 0 && !screen) {
      int top = Head(z);
      if (top >= 0 && z.Width < (z.Top - top) * 5) {
        z = Rectangle.Empty;
        why = "too low on the page; " + why;
      }
    }
    // (the player itself was too dark to be seen)
    if (z.Width > 0 && !screen && z.Left >= w * 0.48) {
      z = Rectangle.Empty;
      why = "it begins in the right half: one of the little pictures beside the player; " + why;
    }
    if (z.Width > 0 && !screen && Mid(z)) {
      z = Rectangle.Empty;
      why = "in the middle with bare page on both sides: only a picture inside of the player; " + why;
    }
    // a strip of the white bar above it on top of a box that was looked for on a dark page: the player begins below that
    if (z.Width > 0 && !screen && good[0].page == 0x0F0F0F) {
      int y = z.Top;
      while (y < z.Top + 60 && White(y, z.Left, z.Right)) y++;
      if (y > z.Top + 3 && y < z.Top + 60) z = Rectangle.FromLTRB(z.Left, y, z.Right, z.Bottom);
    }
    // The film's name lies close under the player. A wide lane of bare page there, compared with the one above: dark
    // bars of the film in the page's own colour, and the player is higher
    if (z.Width > 0 && !screen) {
      int hd = Head(z), gap = Under(z);
      double k = hd < 0 || gap < 0 ? 0 : gap / (double)Math.Max(1, z.Top - hd);
      why = "under " + k.ToString("0.00") + " " + why;
      if (k > 0.52) {
        z = Rectangle.Empty;
        why = "an empty lane under it; " + why;
      }
    }
    foreach (Rectangle q in over)
      if (z.Width > 0 && q.IntersectsWith(Rectangle.Inflate(z, 12, 12))) {
        z = Rectangle.Empty;
        why = "something lies in front of it; " + why;
      }
    if (screen && !(z.Width > 0 && pageShare > 0.2 && tol == 14 && good[0].bare > 0.5 && z.Width < w * 0.97)) {
      full = moving > 0 || plays;
      z = full ? new Rectangle(0, 0, w, h) : Rectangle.Empty;
      why = "the whole screen; " + why;
    }
    return z;
  }
  // where the window's scroll bar begins (w = there is none): on a dark page it has the page's own colour, only the
  // piece one drags is lighter, flat right to the window's edge
  int Rail() {
    int best = w, most = 7;
    for (int x = Math.Max(8, w - 70); x < w - 8; x++) {
      int k = 0;
      for (int j = kh / 10; j < kh - 1; j++) {
        int o = j * w + x, end = j * w + w - 3;
        if (!nv[o] && D(v[o + 1], v[o - 2]) >= 30 && D(v[o], v[o - 1]) >= 12 && D(v[o + 1], v[end]) <= 3
            && D(v[o + 1], v[(o + end) / 2]) <= 3)
          k++;
      }
      if (k > most) {
        most = k;
        best = x;
      }
    }
    return best;
  }
  bool Mid(Rectangle q) {
    int a = q.Left, b = w - q.Right;
    return a > 60 && a > w * 0.06 && b > 60 && Math.Abs(a - b) <= 60;
  }
  // nothing but the page's own colour (or its glow) in there
  bool Strip(int x0, int y0, int x1, int y1) {
    int k = 0, n = 0;
    for (int j = y0 / ST + 1; j * ST < y1 && j < kh; j++)
      for (int x = Math.Max(0, x0); x < x1 && x < w; x += 2) {
        n++;
        int c = v[j * w + x];
        if (Pg(c) || Glow(c)) k++;
      }
    return n > 20 && k > n * 0.93;
  }
  bool White(int y, int x0, int x1) {
    int k = 0, n = 0;
    for (int i = x0 / ST + 3; i < x1 / ST - 2; i++) {
      n++;
      if (D(u[y * kw + i], 0xFFFFFF) <= 24) k++;
    }
    return n > 20 && k > n * 0.97;
  }
  // how far below it the next thing on the page begins (its left part: the film's name). -1 = the window ends before that
  int Under(Rectangle q) {
    int x1 = q.Left + q.Width * 2 / 5;
    for (int j = (q.Bottom + 6) / ST; j < kh; j++) {
      int k = 0;
      for (int x = Math.Max(0, q.Left + 2); x < x1; x++) {
        int o = j * w + x;
        if (nv[o]) return -1;
        if (!Pg(v[o]) && !Glow(v[o])) k++;
      }
      if (k >= 5) return j * ST - q.Bottom;
    }
    return -1;
  }
  // the smaller one of YouTube's two colours: a dark film on a light page looks like a dark page. Only in theatre
  // mode, from the left edge of the window on, is it really one
  bool minor;
  void Try(bool plays, List<Cand> good) {
    List<Line> l = Lines(true, 1), r = Lines(true, -1), t = Lines(false, 1), b = Lines(false, -1);
    t.RemoveAll(delegate(Line q) { return q.edge; });
    b.RemoveAll(delegate(Line q) { return q.edge; });
    List<Cand> list = new List<Cand>();
    foreach (Line x0 in l)
      foreach (Line x1 in r) {
        int ww = x1.at - x0.at + 1;
        if (ww < Math.Min(w * 0.3, 560) || ww < 320) continue;
        bool wide = x0.edge || ww > w * 0.9;
        if (minor && x0.at > 2 || x0.edge && x1.at < w - 75) continue;
        foreach (Line y0 in t) {
          float st, pt;
          if (!Side(y0, x0.at, x1.at, out st, out pt)) continue;
          foreach (Line y1 in b) {
            int hh = y1.at - y0.at + 1;
            if (hh < 180) continue;
            double asp = ww / (double)hh;
            if (asp < 1.2 || asp > (wide ? 6.5 : 3.3)) continue;
            if (y0.edge && y1.edge && x0.edge && x1.edge) continue;
            float sb, pb, sl, pl, sr, pr;
            if (!Side(y1, x0.at, x1.at, out sb, out pb) || !Side(x0, y0.at, y1.at, out sl, out pl)
                || !Side(x1, y0.at, y1.at, out sr, out pr))
              continue;
            double s = st * sb * sl * sr * (0.45 + 0.55 * pt) * (0.45 + 0.55 * pb) * (0.45 + 0.55 * pl) * (0.45 +
                0.55 * pr);
            if (s < 0.015) continue;
            double inn = Inside(x0.at, y0.at, x1.at, y1.at);
            if (inn < 0) continue;
            if (inn == 0 && (Math.Min(Math.Min(st, sb), Math.Min(sl, sr)) < (x0.edge ? 0.55 : 0.9)
                || Math.Min(pt, pb) < 0.8 || !x0.edge && Math.Min(pl, pr) < 0.8 || Plain(x0.at, y0.at, x1.at, y1.at)))
              continue;
            s *= 0.6 + 0.4 * inn;
            if (!wide) s *= Math.Abs(ww - hh * 16 / 9.0) < 3 + ww * 0.004 ? 1.3 : 0.9;
            s *= Math.Pow(ww * (double)hh / (w * (double)h), 0.3);
            Cand c = new Cand();
            c.r = Rectangle.FromLTRB(x0.at, y0.at, x1.at + 1, y1.at + 1);
            c.x0 = x0;
            c.x1 = x1;
            c.y0 = y0;
            c.y1 = y1;
            c.s = s;
            c.lo = 1;
            c.loY = Math.Min(y0.edge ? 1 : pt, y1.edge ? 1 : pb);
            if (x0.at > 12) c.lo = Math.Min(c.lo, pl);
            if (!x1.edge && x1.at < w - 70) c.lo = Math.Min(c.lo, pr);
            if (!y0.edge) c.lo = Math.Min(c.lo, pt);
            if (!y1.edge) c.lo = Math.Min(c.lo, pb);
            c.bare = x0.edge || x1.edge || y0.edge || y1.edge ? 0 : Math.Min(Math.Min(pt, pb), Math.Min(pl, pr));
            c.why = string.Format("{0:0.00}/{1:0.00} {2:0.00}/{3:0.00} {4:0.00}/{5:0.00} {6:0.00}/{7:0.00} in {8:0.00}",
                st, pt, sb, pb, sl, pl, sr, pr, inn);
            list.Add(c);
          }
        }
      }
    // the picture in the middle of the window and dark right up to one of its edges: up to the other one as well
    list.Sort(delegate(Cand a, Cand c) { return c.s.CompareTo(a.s); });
    int tried = 0, mine = 0;
    double top = 0;
    foreach (Cand c in list) {
      if (mine > 0 && c.s < top * 0.4 || tried++ > 400) break;
      if (Split(c.r.Left, c.r.Top, c.r.Right - 1, c.r.Bottom - 1, c.x0, c.x1, c.y0, c.y1)) continue;
      int cut = Cut(c.r, l, r, t, b);
      if (cut == 1) continue;
      bool mid = Math.Abs(c.r.Left - (w - c.r.Right)) <= 60 && c.r.Left > 8;
      c.r = Black(c.r);
      if (c.r.Left < c.x0.at - 12 && c.r.Right > c.x1.at + 12) c.lo = c.loY;
      if (mid && (c.r.Left == 0 || c.r.Right > w - 70)) cut = 2;
      // On YouTube a box in the middle of the window with the same bare lane on both sides is never the player (that
      // begins at the left, or is as wide as the window): on a dark page the lanes are its dark bars
      if (cut != 2 && page == 0x0F0F0F && Mid(c.r) && Head(c.r) >= 0) cut = 2;
      if (Head(new Rectangle(0, Math.Min(c.r.Top + 240, c.r.Bottom - 60), w, 60)) >= c.r.Top - 3) continue;
      if (cut == 2) {
        int e = -1;
        float hit, pg;
        foreach (Line q in r)
          if (!q.edge && q.at > w - 70 && Side(q, c.r.Top, c.r.Bottom - 1, out hit, out pg) && hit > 0.55f
              && q.at > e)
            e = q.at;
        if (e < 0) e = Rail() - 1;
        c.r = Rectangle.FromLTRB(0, c.r.Top, e + 1, c.r.Bottom);
      }
      if (mine++ == 0) top = c.s;
      c.page = page;
      good.Add(c);
    }
    good.Sort(delegate(Cand a, Cand c) { return c.s.CompareTo(a.s); });
    for (int i = 0; i < good.Count; i++)
      for (int k = good.Count - 1; k > i; k--) if (Alike(good[i].r, good[k].r, 5)) good.RemoveAt(k);
    // the same box once with and once without the scroll bar (or a narrow bar of tabs) at the window's edge: without it
    for (int i = 0; i < good.Count; i++)
      for (int k = 0; k < good.Count; k++) {
        Rectangle a = good[i].r, c = good[k].r;
        if (i == k || Math.Abs(a.Top - c.Top) > 5 || Math.Abs(a.Bottom - c.Bottom) > 5
            || !(a.Left >= c.Left && a.Right <= c.Right && a.Left - c.Left <= 60 && c.Right - a.Right <= 60))
          continue;
        if (c.Right == w && a.Right < w && !Bar((a.Right + w) / 2, a.Top, a.Bottom) || c.Left == 0 && a.Left > 0
            && !Bar(a.Left / 2, a.Top, a.Bottom)) {
          good[i].s = Math.Max(good[i].s, good[k].s);
          good.RemoveAt(k);
          i = -1;
          break;
        }
      }
    // the same box twice, once with a strip of bare page on its right or on top (up to the next thing on the page): without the strip
    for (int i = 0; i < good.Count; i++)
      for (int k = 0; k < good.Count; k++) {
        Rectangle a = good[i].r, c = good[k].r;
        if (i == k || Math.Abs(a.Left - c.Left) > 5 || Math.Abs(a.Bottom - c.Bottom) > 5 || c.Right - a.Right < -5
            || c.Right - a.Right > 60 || a.Top - c.Top < -5 || a.Top - c.Top > 60)
          continue;
        bool wide = c.Right - a.Right > 5, high = a.Top - c.Top > 5;
        if (!wide && !high || wide && !Strip(a.Right + 1, a.Top, c.Right - 1, a.Bottom) || high
            && !Strip(a.Left, c.Top + 1, a.Right, a.Top - 1))
          continue;
        good[i].s = Math.Max(good[i].s, good[k].s);
        good.RemoveAt(k);
        i = -1;
        break;
      }
    good.Sort(delegate(Cand a, Cand c) { return c.s.CompareTo(a.s); });
  }
  // How big is the page drawn? From where the page begins (the edge under the browser's own bars, right across the
  // window) to the player it is YouTube's top bar:
  // 56 of the page's pixels, 68 with the gap under it. 56 is taken, so the buttons are never thought smaller than they are. 0 = nobody knows
  public double Zoom(Rectangle q) {
    int best = Head(q);
    if (best < 0) return 0;
    double z = (q.Top - best) / 56.0;
    return z < 0.45 || z > 4 ? 0 : z;
  }
  // The same when the browser itself has said where the player is (FilmAsk), and one picture is enough. The page may
  // be scrolled: then the player's upper part is
  // under YouTube's top bar, so it is the bar's own lower edge that is looked for. Never too small: with a dark film
  // it can come out too big, so the smallest of a few counts
  // and where that edge is
  public int bar;
  // more: under the edge the top bar goes on, so it was the edge of the search box. In a wide, low window that box is as wide as the player
  public double BarZoom(Rectangle q) {
    bar = 0;
    int low = Math.Max(Math.Min(260, q.Bottom - 100), Math.Min(q.Top, q.Bottom - 100)), top =
        Head(new Rectangle(q.X, low, q.Width, 60), 0.75);
    if (top < 0) return 0;
    int i0 = Math.Max(0, q.Left / ST + 3), i1 = Math.Min(kw - 1, q.Right / ST - 3);
    if (i1 - i0 < 40) return 0;
    for (int y = top + 25; y < q.Bottom - 40 && y < h - 2 && y < top + 280; y++) {
      int step = 0, lane = 0, more = 0, k = 0;
      for (int i = i0; i <= i1; i++) {
        int o = y * kw + i;
        if (nu[o]) continue;
        k++;
        if (D(u[o + kw], u[o - 2 * kw]) >= 4) step++;
        if (D(u[o - 2 * kw], u[o - 6 * kw]) <= 2) lane++;
        if (D(u[o + 3 * kw], u[(top + 4) * kw + i]) <= 3) more++;
      }
      if (Math.Abs(y - q.Top) > 1 && more > k * 0.4) continue;
      if (k > 20 && lane > k * 0.95 && step > k * (Math.Abs(y - q.Top) <= 1 ? 0.3 : 0.7)) {
        bar = y;
        return (y - top) / 56.0;
      }
    }
    return 0;
  }
  int Head(Rectangle q) { return Head(q, 0.9); }
  int Head(Rectangle q, double all) {
    int best = -1;
    for (int y = 30; y <= q.Top - 40; y++) {
      int k = 0, a = 0;
      for (int i = 2; i < kw - 6; i += 2) {
        a++;
        int o = y * kw + i;
        if (nu[o]) {
          k++;
          continue;
        }
        if (D(u[o + 2 * kw], u[o - 2 * kw]) >= 5 && D(u[o + 2 * kw], u[o + 2 * kw + 1]) <= 3
            && D(u[o + 2 * kw], u[o + 5 * kw]) <= 3 && (Page1(u[o + 2 * kw]) || Glow(u[o + 2 * kw])))
          k++;
      }
      if (k > a * all) best = y;
    }
    return best;
  }
  bool Page1(int c) { return D(c, 0x0F0F0F) <= 14 && !Bk(c) || D(c, 0xFFFFFF) <= 3; }
  // Where the couch may stand on the lower edge: right of play, sound, the time and a chapter's name, left of the
  // buttons on the right (with room for one an add-on
  // has put there). Around the middle. false = there is no room: they stay at home
  public static bool Seat(Rectangle q, double z, int wide, out int x) {
    x = 0;
    if (z <= 0) return false;
    double l = q.Left + 405 * z, r = q.Right - 315 * z;
    if (r - l < wide) return false;
    double c = Math.Max(l + wide / 2.0, Math.Min(r - wide / 2.0, q.Left + q.Width * 0.5));
    x = (int)Math.Round(c - wide / 2.0);
    return true;
  }

  // for the tests: why was this box not taken?
  public string Explain(Rectangle q) {
    string o = "";
    foreach (int c in new int[] { 0x0F0F0F, 0xFFFFFF }) {
      page = c;
      tol = 14;
      flat = true;
      Line[] e = new Line[4];
      int[] at = { q.Left, q.Right - 1, q.Top, q.Bottom - 1 };
      for (int k = 0; k < 4; k++) {
        foreach (Line l in Lines(k < 2, k % 2 == 0 ? 1 : -1))
          if (Math.Abs(l.at - at[k]) <= 3 && (e[k] == null || e[k].edge)) e[k] = l;
        float hit = 0, pg = 0;
        bool ok = e[k] != null && Side(e[k], k < 2 ? q.Top : q.Left, k < 2 ? q.Bottom : q.Right, out hit, out pg);
        o += " " + "LRTB"[k] + (e[k] == null ? ":no line" : (ok ? ":" : ":weak ") + hit.ToString("0.00") + "/" +
            pg.ToString("0.00"));
      }
      o += " split " + Split(q.Left, q.Top, q.Right - 1, q.Bottom - 1, e[0], e[1], e[2], e[3]) + " cut " +
          Cut(q, Lines(true, 1), Lines(true, -1), Lines(false, 1), Lines(false, -1)) + " " + splitAt + " |";
    }
    o += " in " + Inside(q.Left, q.Top, q.Right - 1, q.Bottom - 1).ToString("0.00");
    foreach (Rectangle p in patches)
      if (p.Width * p.Height > 4000 || p.IntersectsWith(q) && !q.Contains(p))
        o += " patch " + p.X + "," + p.Y + " " + p.Width + "x" + p.Height;
    return o;
  }
  string splitAt = "";
  public static bool Alike(Rectangle a, Rectangle b, int d) {
    return Math.Abs(a.Left - b.Left) <= d && Math.Abs(a.Top - b.Top) <= d && Math.Abs(a.Right - b.Right) <= d
        && Math.Abs(a.Bottom - b.Bottom) <= d;
  }
}
