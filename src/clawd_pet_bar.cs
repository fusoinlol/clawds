// Clawd the desktop pet: the message box of the Claude app is solid. He can sit on it, walk on it, be dropped on it, bounce off
// it (the round ends too) and jump down from it. It goes with its window, and it grows and shrinks while the owner types.
// Finding it: asking the app (UI Automation) would switch on its accessibility tree for as long as it runs, which costs it time
// on every change and holds the whole chat as text. So this looks from outside: now and then it copies the bottom of the app's
// window into memory, finds the rounded box by its shape (a wide even area, the same other colour all around it, round corners)
// and keeps a few numbers: where it is and how big. The picture is wiped right after each look. Nothing is saved, nothing is
// read, nothing leaves this file. It runs on a thread of its own, slowly, and not at all when nobody is near.
//   BarFinder   the search in a picture (no Windows calls: tests feed it painted ones)
//   BarEye      when to look, at which window, and where the box is right now
//   ScreenBar   the real screen
//   PetBrain    how often to look, who sits where, what to do while the owner types
//   Buddy       riding it, bouncing off it, sitting on its ends
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Threading;

// where the box is, measured from its window (sideways from the middle, up from the bottom edge), so it goes with the window between two looks
class BarSpot {
  public IntPtr own;
  public float dx, w, top, bot;
  public int rad, fill, back;
  public double at;
  // from the box's left end: places with nothing at all behind him, places where a menu sits on it
  public List<float[]> clear = new List<float[]>(), shut = new List<float[]>();
  public RectangleF In(RectangleF win) {
    return new RectangleF(win.Left + win.Width / 2 + dx - w / 2, win.Bottom - top, w, top - bot);
  }
  public BarSpot Copy() { return (BarSpot)MemberwiseClone(); }
  public bool Same(BarSpot o, float d) {
    return o != null && own == o.own && Math.Abs(dx - o.dx) <= d && Math.Abs(w - o.w) <= d
        && Math.Abs(top - o.top) <= d && Math.Abs(bot - o.bot) <= d;
  }
}
// r and b are the last pixels of the box; part = something covers a piece of it; high = it reaches above the picture
class BarBox {
  public int l, t, r, b, fill, back, rad;
  public List<float[]> clear = new List<float[]>(), shut = new List<float[]>();
  public bool part, high;
}

class BarFinder {
  // moreL, moreR = the window goes on where the picture ends
  public int minW = 260, body = 46, wide = 46;
  public string why = "";
  public List<string> trace;
  public bool moreL, moreR;
  int[] px;
  int w, h;
  List<Rectangle> no;
  static bool Close(int a, int b, int t) {
    if (((a ^ b) & 0xFFFFFF) == 0) return true;
    int d = ((a >> 16) & 255) - ((b >> 16) & 255);
    if (d > t || d < -t) return false;
    d = ((a >> 8) & 255) - ((b >> 8) & 255);
    if (d > t || d < -t) return false;
    d = (a & 255) - (b & 255);
    return d <= t && d >= -t;
  }
  static bool Same(int a, int b) { return Close(a, b, 2); }
  // the colour around the box
  int bt = 2;
  bool Back(int a, int b) { return Close(a, b, bt); }
  // ... with the box's soft shadow on it: all of it a little darker by the same amount
  static bool Shade(int a, int back) {
    int r = ((back >> 16) & 255) - ((a >> 16) & 255), g = ((back >> 8) & 255) - ((a >> 8) & 255), b =
        (back & 255) - (a & 255);
    return r >= -2 && g >= -2 && b >= -2 && r <= 18 && g <= 18 && b <= 18
        && Math.Max(r, Math.Max(g, b)) - Math.Min(r, Math.Min(g, b)) <= 3;
  }
  bool Around(int a, int back) { return Back(a, back) || Shade(a, back); }
  bool No(int x, int y) {
    for (int i = 0; i < no.Count; i++) if (no[i].Contains(x, y)) return true;
    return false;
  }
  bool Is(int x, int y, int c) { return Same(px[y * w + x], c) || No(x, y); }

  // pixels = width x height, row 0 on top. blocked = places that show something else (windows in front, the pet himself): there anything goes.
  // was = the box as it was a moment ago in the same picture, or null. The lowest box that fits is the one.
  public BarBox Find(int[] pixels, int width, int height, List<Rectangle> blocked, BarBox was) {
    px = pixels;
    w = width;
    h = height;
    no = blocked;
    why = "nothing wide";
    int need = was != null ? Math.Max(70, (was.r - was.l) * 3 / 10) : minW, step = 6;
    for (int y = h - 5; y >= 8; y -= 2) {
      int x = 3;
      while (x < w - need) {
        int c = px[y * w + x], j = x + step;
        if (No(x, y)) {
          x += step;
          continue;
        }
        while (j < w - 3 && Is(j, y, c)) j += step;
        if (j - x < need - step) {
          x = j;
          continue;
        }
        BarBox b = Check(x, j - step, y, c, was);
        if (trace != null)
          trace.Add("row " + y + " from " + x + " to " + (j - step) + " colour " + ((c >> 16) & 255) + "," +
              ((c >> 8) & 255) + "," + (c & 255) + ": " +
              (b == null ? why : "box " + b.l + "," + b.t + " " + (b.r - b.l + 1) + "x" + (b.b - b.t + 1) +
              (b.high ? " high" : "")));
        if (b != null && (was != null || !b.high)) {
          why = "found";
          return b;
        }
        x = j;
      }
    }
    return null;
  }

  // a wide even stretch in row y: is it the inside of the box?
  BarBox Check(int a, int z, int y, int c, BarBox was) {
    while (a > 0 && Same(px[y * w + a - 1], c)) a--;
    while (z < w - 1 && Same(px[y * w + z + 1], c)) z++;
    while (z > a && No(z, y)) z--;
    while (a < z && No(a, y)) a++;
    bool cutL = a > 0 && No(a - 1, y), cutR = z < w - 1 && No(z + 1, y);
    if (z - a < 60) return null;
    if (!cutL && a < 5 || !cutR && z > w - 6) {
      why = "touches the side";
      return null;
    }
    if (cutL && cutR && was == null) {
      why = "both ends hidden";
      return null;
    }
    bool known = was != null && Same(c, was.fill) && (Math.Abs(a - was.l) <= 12 || Math.Abs(z - was.r) <= 12);
    int L = -1, R = -1;
    if (!cutL) {
      L = Even(a - 9, a - 4, y);
      if (L < 0) L = Even(a - 14, a - 9, y);
      if (L < 0 && !known) {
        why = "no even colour on the left";
        return null;
      }
    }
    if (!cutR) {
      R = Even(z + 4, z + 9, y);
      if (R < 0) R = Even(z + 9, z + 14, y);
      if (R < 0 && !known) {
        why = "no even colour on the right";
        return null;
      }
    }
    bool offL = !cutL && L < 0, offR = !cutR && R < 0;
    if (L >= 0 && R >= 0 && !Close(L, R, 3)) {
      if (!known) {
        why = "different colours left and right";
        return null;
      }
      if (Close(L, was.back, 3)) offR = true;
      else if (Close(R, was.back, 3)) offL = true;
      else return null;
    }
    // the two of them sit in front of both ends, and it grows: its ends are where they were, how tall it is can be seen in the middle
    bool both = cutL && cutR && was != null && Same(c, was.fill) && a >= was.l - 12 && z <= was.r + 12
        && y <= was.b + 8;
    int back = was != null && (offL || offR) || both ? was.back : L >= 0 ? L : R;
    if (back < 0 || Same(back, c)) {
      why = "same colour outside";
      return null;
    }
    bt = Close(back, c, 5) ? 2 : 3;
    // up and down along the inside of both ends, where there is never any text
    bool useL = !cutL && !offL, useR = !cutR && !offR;
    if (!useL && !useR && !both) return null;
    int top = y, bot = y;
    if (useL) {
      top = Math.Min(top, Along(a + 3, y, -1, c));
      bot = Math.Max(bot, Along(a + 3, y, 1, c));
    }
    if (useR) {
      top = Math.Min(top, Along(z - 6, y, -1, c));
      bot = Math.Max(bot, Along(z - 6, y, 1, c));
    }
    // how far it goes to the sides below the round corners (buttons may stand in between), and from there up and down once more, right beside the ends
    int l0 = both ? was.l : a, r0 = both ? was.r : z, yl = y, yr = y;
    for (int turn = 0; turn < 4; turn++) {
      int l1 = l0, r1 = r0, t1 = top, b1 = bot;
      for (int yy = Math.Max(top, y - 40); yy <= Math.Min(bot, y + 40); yy++) {
        int q;
        if (useL && (q = Edge(l1, yy, -1, c, back)) >= 0 && q < l0) {
          l0 = q;
          yl = yy;
        }
        if (useR && (q = Edge(r1, yy, 1, c, back)) > r0) {
          r0 = q;
          yr = yy;
        }
      }
      // further up there is more to see of a round end
      if (useL) {
        top = Math.Min(top, Along(l0 + 3, yl, -1, c));
        bot = Math.Max(bot, Along(l0 + 3, yl, 1, c));
      }
      if (useR) {
        top = Math.Min(top, Along(r0 - 5, yr, -1, c));
        bot = Math.Max(bot, Along(r0 - 5, yr, 1, c));
      }
      if (l0 == l1 && r0 == r1 && top == t1 && bot == b1) break;
    }
    bool high = top <= 1;
    if (bot >= h - 3) {
      why = "reaches the bottom";
      return null;
    }
    if (offL) l0 = Math.Min(l0, was.l + 1);
    if (offR) r0 = Math.Max(r0, was.r - 1);
    // the first and the last rows are round at both ends (or he sits in front of them): they are found in the middle,
    // where the edge is straight. Lines of text leave enough of the box's colour, outside there is none of it
    int m0 = l0 + (r0 - l0) / 5, m1 = r0 - (r0 - l0) / 5;
    if (cutL || offL) m0 = Math.Max(a + 4, m0);
    if (cutR || offR) m1 = Math.Min(z - 4, m1);
    if (m1 - m0 < 20) {
      m0 = a + 14;
      m1 = z - 14;
    }
    if (m1 - m0 < 12) return null;
    int up = top, room = both ? 170 : 60;
    while (room-- > 0 && up > 0 && Inside(m0, m1, up - 1, c)) up--;
    int dn = bot;
    room = 60;
    while (room-- > 0 && dn < h - 1 && Inside(m0, m1, dn + 1, c)) dn++;
    if (!Mostly(m0, m1, up, c, 0.3f, 2)) {
      int k = 0;
      while (k++ < 14 && !Mostly(m0, m1, up, c, 0.3f, 2)) up++;
      if (k > 14) {
        why = "no clean top";
        return null;
      }
    }
    if (up <= 1) high = true;
    if (dn >= h - 3) {
      why = "reaches the bottom";
      return null;
    }
    if (dn - up < 20) {
      why = "too flat";
      return null;
    }
    BarBox b = new BarBox();
    b.fill = c;
    b.back = back;
    b.l = l0;
    b.r = r0;
    b.t = up;
    b.b = dn;
    b.high = high;
    b.part = cutL || cutR || offL || offR;
    // one line of another colour around it belongs to it
    int my = (up + dn) / 2;
    if (b.t > 1 && !MostlyAround(m0, m1, b.t - 1, back, 0.6f)) b.t--;
    if (b.b < h - 2 && !MostlyAround(m0, m1, b.b + 1, back, 0.6f)) b.b++;
    if (useL && b.l > 1 && !Around(px[my * w + b.l - 1], back)) b.l--;
    if (useR && b.r < w - 2 && !Around(px[my * w + b.r + 1], back)) b.r++;
    if (was != null && b.part) {
      if (cutL) b.l = Math.Min(b.l, was.l);
      if (cutR) b.r = Math.Max(b.r, was.r);
    }
    if (b.r - b.l < (was != null ? 60 : minW) || b.b - b.t < 24) {
      why = "too small";
      return null;
    }
    if (!high && b.b - b.t > Math.Max(170, h * 0.8f)) {
      why = "too tall";
      return null;
    }
    // the same even colour above it and below it
    bool same = was != null && Same(c, was.fill) && Math.Abs(b.l - was.l) <= 12 && Math.Abs(b.r - was.r) <= 12;
    if (!high) {
      int ya = b.t - 4;
      if ((ya < 0 || !MostlyAround(m0, m1, ya, back, 0.55f)) && !same
          && !(useL && useR && ya >= 0 && Page(l0 - 5, ya, back) && Page(r0 + 5, ya, back)
          && !Same(px[ya * w + (m0 + m1) / 2], c))) {
        why = "something else above";
        return null;
      }
    }
    if (b.b + 3 >= h || !MostlyAround(m0, m1, b.b + 3, back, 0.55f)) {
      why = "something else below";
      return null;
    }
    // round corners: the bottom row is shorter than the middle
    int rad = 0;
    for (int e = 0; e < 26 && dn - e > up; e++) {
      int row = dn - e;
      if (Same(px[row * w + (useL ? l0 : r0)], c)) break;
      rad = e + 1;
    }
    b.rad = both ? was.rad : rad + 1;
    if (was == null && rad < 2) {
      why = "square corners";
      return null;
    }
    // the message box has its buttons at the lower right, and there is only one of it: a list of cards or a page of code has several alike
    if (!same && !high && dn - up < 30) {
      why = "too flat for it";
      return null;
    }
    if (!same && !high && useL && useR && h - dn > 72 && !Central(l0 - 6, r0 + 6, my, back)) {
      why = "not in the middle";
      return null;
    }
    if (!same && !high) {
      if (useR && !Buttons(r0, up, dn, c)) {
        why = "no buttons in it";
        return null;
      }
      if (useL && useR && (Twin(l0, r0, up - 5, -1, c, back) || Twin(l0, r0, dn + 5, 1, c, back))) {
        why = "one of several";
        return null;
      }
    }
    if (!high) Above(b);
    return b;
  }
  // The quick question: is its outline still exactly where it was? Asked in columns all along it, and whatever the
  // colours are now: the app darkens its page
  // when it shows a picture. seen = how much of its top edge is not hidden behind something
  public bool Still(int[] pixels, int width, int height, List<Rectangle> blocked, BarBox k, out int fill,
      out int back, out float seen) {
    px = pixels;
    w = width;
    h = height;
    no = blocked;
    const int N = 40;
    int n = 0, ok = 0, nb = 0, okb = 0;
    List<int> xs = new List<int>(), ins = new List<int>(), outs = new List<int>();
    fill = k.fill;
    back = k.back;
    seen = 0;
    int x0 = k.l + k.rad + 4, x1 = k.r - k.rad - 4;
    int[] end = new int[2], endOk = new int[2];
    if (k.t < 5 || k.b < k.t + 12 || k.t + 6 >= h || x1 - x0 < 60) return false;
    for (int i = 0; i < N; i++) {
      int x = x0 + (x1 - x0) * i / (N - 1);
      if (x < 0 || x >= w || No(x, k.t - 4) || No(x, k.t) || No(x, k.t + 5)) continue;
      xs.Add(x);
      ins.Add(px[(k.t + 3) * w + x] & 0xFFFFFF);
      outs.Add(px[(k.t - 4) * w + x] & 0xFFFFFF);
      n++;
    }
    seen = n / (float)N;
    if (n < 7) return false;
    int f = Most(ins), b = Most(outs);
    if (Close(f, b, 2)) return false;
    for (int i = 0; i < n; i++) {
      bool y = Same(ins[i], f) && Same(px[(k.t + 5) * w + xs[i]], f) && !Same(outs[i], f);
      int e = xs[i] < x0 + (x1 - x0) / 10 ? 0 : xs[i] > x1 - (x1 - x0) / 10 ? 1 : -1;
      if (y) ok++;
      if (e >= 0) {
        end[e]++;
        if (y) endOk[e]++;
      }
    }
    // both ends have to be there too, or it has only moved a little to the side
    if (ok < n * 0.7f || end[0] > 1 && endOk[0] * 2 < end[0] || end[1] > 1 && endOk[1] * 2 < end[1]) return false;
    if (k.b + 4 < h) {
      foreach (int x in xs) {
        if (No(x, k.b - 3) || No(x, k.b + 4)) continue;
        nb++;
        if (Same(px[(k.b - 3) * w + x], f) && !Same(px[(k.b + 4) * w + x], f)) okb++;
      }
      if (nb > 6 && okb < nb * 0.6f) return false;
    }
    fill = f;
    back = b;
    return true;
  }
  static int Most(List<int> l) {
    int c = 0, n = 0;
    foreach (int v in l)
      if (n == 0) {
        c = v;
        n = 1;
      } else if (v == c) n++;
      else n--;
    return c;
  }
  bool Page(int x, int y, int back) { return x < 0 || x >= w || No(x, y) || Around(px[y * w + x], back); }
  // as much empty page on its left as on its right. Where the picture ends there may be more of it
  bool Central(int xl, int xr, int y, int back) {
    int l = 0, r = 0;
    while (xl >= 0 && (No(xl, y) || Around(px[y * w + xl], back))) {
      xl--;
      l++;
    }
    while (xr < w && (No(xr, y) || Around(px[y * w + xr], back))) {
      xr++;
      r++;
    }
    return (l - r < 46 || xr >= w && moreR) && (r - l < 46 || xl < 0 && moreL);
  }
  int Even(int x0, int x1, int y) {
    if (x0 < 0 || x1 >= w) return -1;
    int c = -1;
    for (int x = x0; x <= x1; x++) {
      if (No(x, y)) continue;
      if (c < 0) c = px[y * w + x] & 0xFFFFFF;
      else if (!Same(px[y * w + x], c)) return -1;
    }
    return c;
  }
  // the last row in this direction (d) where three pixels side by side have the box's colour. What is hidden behind
  // something is stepped over, but does not count
  int Along(int x, int y, int d, int c) {
    int last = y;
    for (int n = y + d; n >= 0 && n < h; n += d) {
      bool seen = false;
      for (int i = 0; i < 3; i++) {
        if (x + i < 0 || x + i >= w) return last;
        if (No(x + i, n)) continue;
        if (!Same(px[n * w + x + i], c)) return last;
        seen = true;
      }
      if (seen) last = n;
    }
    return last;
  }
  // the outermost pixel of the box in this row, from x on in direction d: buttons are stepped over, the page around
  // it ends it. Less than 0: nothing seen
  int Edge(int x, int y, int d, int c, int back) {
    int last = -1;
    for (int n = 0, q = x; n < 40 && q >= 0 && q < w; n++, q += d) {
      if (No(q, y)) continue;
      int v = px[y * w + q];
      if (Same(v, c)) last = q;
      else if (Back(v, back)) break;
    }
    return last;
  }
  bool Mostly(int x0, int x1, int y, int c, float part, int tol) {
    if (y < 0 || y >= h) return false;
    int n = 0, ok = 0;
    for (int x = Math.Max(0, x0); x <= x1 && x < w; x += 3) {
      if (No(x, y)) continue;
      n++;
      if (Close(px[y * w + x], c, tol)) ok++;
    }
    return n == 0 || ok >= n * part;
  }
  bool Inside(int x0, int x1, int y, int c) {
    int n = 0, ok = 0;
    for (int x = Math.Max(0, x0); x <= x1 && x < w; x += 3) {
      if (No(x, y)) continue;
      n++;
      if (Same(px[y * w + x], c)) ok++;
    }
    return n > 0 && ok >= n * 0.3f;
  }
  bool MostlyAround(int x0, int x1, int y, int back, float part) {
    if (y < 0 || y >= h) return false;
    int n = 0, ok = 0;
    for (int x = Math.Max(0, x0); x <= x1 && x < w; x += 3) {
      if (No(x, y)) continue;
      n++;
      if (Around(px[y * w + x], back)) ok++;
    }
    return n == 0 || ok >= n * part;
  }
  // something that is not the box's own colour at its lower right: send, microphone. True too when that place is hidden
  bool Buttons(int r0, int up, int dn, int c) {
    int n = 0, hid = 0, all = 0;
    for (int y = Math.Max(up + 2, dn - 40); y <= dn - 3; y++)
      for (int x = Math.Max(0, r0 - 58); x <= r0 - 5; x++) {
        all++;
        if (No(x, y)) {
          hid++;
          continue;
        }
        if (!Same(px[y * w + x], c)) n++;
      }
    return n >= 24 || hid * 2 > all;
  }
  // another box of the same colour with its ends at the same places, further up
  bool Twin(int l0, int r0, int from, int d, int c, int back) {
    int run = 0;
    for (int y = from, n = 0; y >= 0 && y < h && n < 420; y += d, n++) {
      bool hidL = No(l0 + 2, y) || No(l0 - 5, y), hidR = No(r0 - 2, y) || No(r0 + 5, y);
      if (l0 < 6 || r0 > w - 7 || hidL && hidR) {
        run = 0;
        continue;
      }
      bool on = (hidL || Same(px[y * w + l0 + 2], c) && Around(px[y * w + l0 - 5], back))
          && (hidR || Same(px[y * w + r0 - 2], c) && Around(px[y * w + r0 + 5], back));
      run = on ? run + 1 : 0;
      if (run >= 12) return true;
    }
    return false;
  }

  // what is right above the box: places as wide as he is with nothing at all behind him, and places where a menu sits on it
  void Above(BarBox b) {
    // 0 nothing, 1 something, 2 = he stands in front of it
    int n = (b.r - b.l + 1) / 4, y0 = Math.Max(0, b.t - body), y1 = b.t - 4;
    if (n < 4 || y1 <= y0) return;
    int[] dirty = new int[n];
    for (int i = 0; i < n; i++) {
      int x = b.l + 2 + i * 4, seen = 0, all = 0;
      if (x >= w) break;
      for (int y = y0; y <= y1 && dirty[i] == 0; y += 2) {
        all++;
        if (No(x, y)) continue;
        seen++;
        if (!Back(px[y * w + x], b.back)) dirty[i] = 1;
      }
      if (dirty[i] == 0 && seen * 2 < all) dirty[i] = 2;
    }
    for (int i = 0; i < n; i++)
      if (dirty[i] == 2) {
        int j = i;
        while (j < n && dirty[j] == 2) j++;
        bool l = i > 0 && dirty[i - 1] == 1, r = j < n && dirty[j] == 1;
        for (int k = i; k < j; k++) dirty[k] = l && r ? 1 : 0;
        i = j - 1;
      }
    int half = Math.Max(1, wide / 8);
    Spans(b.clear, n, delegate(int i) {
      for (int j = Math.Max(0, i - half); j <= Math.Min(n - 1, i + half); j++) if (dirty[j] == 1) return false;
      return true;
    });
    // a menu: a wide even area that ends a few pixels above the box, with a clean edge
    bool[] shut = new bool[n];
    for (int y = b.t - 3; y >= Math.Max(12, b.t - 16); y--) {
      int i = 0;
      while (i < n) {
        int e;
        if (!Run(b, y, i, n, out i, out e)) break;
        if ((e - i) * 4 >= wide * 1.5f && !Wide(b, y + 1, i, e, 0.5f) && Wide(b, y - 4, i + 1, e - 1, 0.7f)
            && Wide(b, y - 10, i + 1, e - 1, 0.7f) && LikeBox(b, y - 4, i + 1, e - 1))
          for (int j = i; j < e; j++) shut[j] = true;
        i = e;
      }
    }
    Spans(b.shut, n, delegate(int i) { return shut[i]; });
  }
  // the next stretch in this row that is not the colour around the box
  bool Run(BarBox b, int y, int from, int n, out int s, out int e) {
    s = from;
    while (s < n && (b.l + 2 + s * 4 >= w || No(b.l + 2 + s * 4, y) || Back(px[y * w + b.l + 2 + s * 4], b.back)))
      s++;
    e = s;
    if (s >= n) return false;
    for (int i = s; i < n; i++) {
      int x = b.l + 2 + i * 4;
      if (x >= w) break;
      if (No(x, y)) continue;
      if (Back(px[y * w + x], b.back)) break;
      e = i + 1;
    }
    return true;
  }
  // the colour most of this row has: nearer to the box than to the page around it?
  bool LikeBox(BarBox b, int y, int i0, int i1) {
    int c = 0, n = 0;
    for (int i = i0; i < i1; i++) {
      int x = b.l + 2 + i * 4;
      if (x >= w || No(x, y)) continue;
      int v = px[y * w + x] & 0xFFFFFF;
      if (n == 0) {
        c = v;
        n = 1;
      } else if (v == c) n++;
      else n--;
    }
    return Far(c, b.fill) < Far(c, b.back);
  }
  static int Far(int a, int b) {
    return Math.Abs(((a >> 16) & 255) - ((b >> 16) & 255)) + Math.Abs(((a >> 8) & 255) - ((b >> 8) & 255)) +
        Math.Abs((a & 255) - (b & 255));
  }
  bool Wide(BarBox b, int y, int i0, int i1, float part) {
    int all = 0, ok = 0;
    if (y < 0) return false;
    for (int i = i0; i < i1; i++) {
      int x = b.l + 2 + i * 4;
      if (x >= w || No(x, y)) continue;
      all++;
      if (!Back(px[y * w + x], b.back)) ok++;
    }
    return all > 0 && ok >= all * part;
  }
  void Spans(List<float[]> res, int n, Func<int, bool> on) {
    int s = -1;
    for (int i = 0; i <= n; i++) {
      bool o = i < n && on(i);
      if (o && s < 0) s = i;
      if (!o && s >= 0) {
        res.Add(new float[] { s * 4, i * 4 });
        s = -1;
      }
    }
  }
}

// what the eye needs from the desktop: the real one is ScreenBar below, the tests have a painted one
interface IBarSrc {
  double Now { get; }
  Rectangle All { get; }
  // every window, front to back; "claude" is set on the app's own
  List<PetWin> Windows();
  RectangleF Bounds(IntPtr h);
  // the pixels there, always in the same memory
  int[] Grab(Rectangle g);
  // something lies over the whole screen there just now (empty = over any)
  bool Veil(RectangleF at);
  // forget them
  void Wipe();
}

class BarEye {
  readonly IBarSrc src;
  readonly BarFinder find = new BarFinder();
  volatile BarSpot spot;
  BarSpot maybe;
  double maybeAt, fullAt = -9, seenAt = -9, missAt = -1, gone, darkAt = -1, cornerAt = -9;
  int blind, off1;
  IntPtr sunk;
  double sunkAt = -99;
  readonly int[] corner = new int[6];
  volatile Rectangle[] mine = new Rectangle[0];
  volatile int every;
  volatile bool over;
  Thread th;
  readonly AutoResetEvent go = new AutoResetEvent(false);
  public volatile int looks, peeks, finds;
  public volatile string why = "";
  public double ms, msMax;
  public BarEye(IBarSrc src) { this.src = src; }
  public List<string> Trace {
    get { return find.trace; }
    set { find.trace = value; }
  }
  public BarSpot Spot { get { return spot; } }
  // a box gets its window's number plus this: real window numbers have 32 bits
  const long TAG = 0x100000000L;
  public static IntPtr HandleOf(IntPtr own) { return new IntPtr(own.ToInt64() + TAG); }
  public static IntPtr OwnerOf(IntPtr h) { return new IntPtr(h.ToInt64() - TAG); }
  public static bool IsBar(IntPtr h) { return h.ToInt64() >= TAG; }

  // how often to look (0 = not at all, less than that: not now, but the box is where it was), where the pet's own
  // pictures are, how tall and how wide he is there
  public void Want(int ms, List<Rectangle> own, int body, int wide) {
    int was = every;
    every = ms;
    if (own != null) mine = own.ToArray();
    if (body > 0) {
      find.body = body;
      find.wide = wide;
    }
    if (ms <= 0) {
      if (was > 0 || ms == 0 && was < 0) go.Set();
      return;
    }
    if (th == null) {
      th = new Thread(Loop);
      th.IsBackground = true;
      th.Priority = ThreadPriority.BelowNormal;
      th.Start();
    }
    if (was <= 0 || ms < was / 2) go.Set();
  }
  public void Stop() {
    over = true;
    go.Set();
  }
  void Loop() {
    int wait = 0;
    while (true) {
      int e = every;
      go.WaitOne(e <= 0 ? -1 : Math.Max(15, wait));
      if (over) return;
      e = every;
      if (e <= 0) {
        if (e == 0) Forget();
        wait = 0;
        continue;
      }
      long a = Stopwatch.GetTimestamp();
      try {
        wait = Tick(e);
      } catch (Exception ex) {
        Unsure(ex.GetType().Name);
        wait = 500;
      }
      double d = (Stopwatch.GetTimestamp() - a) * 1000.0 / Stopwatch.Frequency;
      ms += (d - ms) * 0.1;
      if (d > msMax) msMax = d;
    }
  }
  void Forget() {
    BarSpot s = spot;
    if (s != null && Sat) {
      sunk = s.own;
      sunkAt = src.Now;
    }
    spot = null;
    maybe = null;
    gone = 0;
    missAt = darkAt = -1;
    blind = 0;
  }
  // somebody sits on it, or is just about to (BarPace), or their things lie on it
  bool Sat { get { return every > 0 && (every <= 300 || Laden); } }
  // one look; gives back how many milliseconds to wait for the next one
  public int Tick(int e) {
    // he is on it: a tiny look often, a real one now and then
    BarSpot s = spot;
    if (Shaded(s)) return 60;
    if (s != null && blind == 0 && e <= 200 && src.Now - fullAt < 0.42) {
      int k = Peek(s);
      if (k > 0) {
        peeks++;
        return e;
      }
    }
    fullAt = src.Now;
    bool soon = Look();
    return soon ? gone > 0.15 || darkAt >= 0 ? 90 : 35 : spot == null && maybe != null ? 300 : e;
  }
  // under a veil there is nothing to be seen of the box. It is where it was, until the veil is gone
  bool Shaded(BarSpot s) { return src.Veil(s == null ? RectangleF.Empty : s.In(src.Bounds(s.own))); }

  // The app's window: the one with the box he sits on, as long as it is there, else the first one from the front. front = what lies before it
  PetWin Mine(List<PetWin> all, List<Rectangle> front, IntPtr keep) {
    if (keep != IntPtr.Zero) {
      bool there = false;
      foreach (PetWin p in all) if (p.h == keep && p.claude) there = true;
      if (!there) keep = IntPtr.Zero;
    }
    foreach (PetWin p in all) {
      if (keep != IntPtr.Zero ? p.h == keep : p.claude && p.r.Width >= 380 && p.r.Height >= 300) return p;
      front.Add(Rectangle.Round(p.r));
    }
    return null;
  }
  // two narrow columns near the ends: is the top edge still where it was? 1 = yes, 0 = look properly
  int Peek(BarSpot s) {
    Rectangle own = Rectangle.Round(src.Bounds(s.own));
    RectangleF r = s.In(own);
    int top = (int)Math.Round(r.Top);
    foreach (int side in new int[] { 1, -1 }) {
      int x = side > 0 ? (int)r.Right - s.rad - 12 : (int)r.Left + s.rad + 8;
      Rectangle g = new Rectangle(x, top - 9, 4, 18);
      if (!src.All.Contains(g)) continue;
      bool hid = false;
      foreach (Rectangle m in mine) {
        Rectangle q = m;
        q.Inflate(4, 4);
        if (q.IntersectsWith(g)) hid = true;
      }
      if (hid) continue;
      int[] p = src.Grab(g);
      if (p == null) return 0;
      int ok = 1;
      for (int i = 0; i < 4 && ok == 1; i++) {
        for (int y = 0; y < 5; y++) if (!Near(p[y * 4 + i], s.back, 3)) ok = 0;
        for (int y = 12; y < 16; y++) if (!Near(p[y * 4 + i], s.fill, 2)) ok = 0;
      }
      src.Wipe();
      return ok;
    }
    return 0;
  }
  static bool Near(int a, int b, int t) {
    return Math.Abs(((a >> 16) & 255) - ((b >> 16) & 255)) <= t && Math.Abs(((a >> 8) & 255) - ((b >> 8) & 255)) <= t
        && Math.Abs((a & 255) - (b & 255)) <= t;
  }

  // ---------- there, somewhere else, gone, or nobody knows ----------
  // He sits on it, so a mistake costs him his seat. What a look can say:
  //   seen      its outline is where it was, or it has grown, or its ends have moved because something opened beside it in the app
  //   moved     it is somewhere else in the same window: believed when it was seen there for a second and a half
  //   (longer while a menu or a little picture of Windows
  //             is open or half of it is hidden: what looks like a box may be a piece of that)
  //   unsure    something is in front of it, the window is moving, there is no picture: it is where it was as long as its window is there
  //   missing   nothing is in front of it and it is not there: believed after a second and a half. A window that is
  //   just closing is out of Windows' list,
  //             but its picture is still fading away; or the app shows a picture over its page (then the rest of the page is darker, and he waits)
  public const double SURE = 1.5;
  const double UNSEEN = 5, DARK = 300;
  bool Seen(BarSpot s) {
    gone = 0;
    missAt = darkAt = -1;
    blind = 0;
    seenAt = src.Now;
    maybe = null;
    finds++;
    spot = s;
    Corners(s);
    return false;
  }
  // nobody on it, and out of sight for a while: then it is as good as gone
  bool Unsure(string w) {
    why = w;
    blind++;
    missAt = -1;
    if (!Sat && src.Now - seenAt > UNSEEN) Forget();
    return w == "it is moving";
  }
  bool Missing(BarSpot was, bool fly) {
    blind++;
    double t = src.Now, d = missAt < 0 ? 0 : Math.Min(0.25, t - missAt);
    missAt = t;
    if (Sat && (fly || Dark(was))) {
      if (darkAt < 0) darkAt = t;
      if (t - darkAt < DARK) {
        why += fly ? ", a menu of Windows is open" : ", the app shows something over its page";
        return true;
      }
    } else darkAt = -1;
    gone += d;
    if (gone < (Sat ? SURE : 0.12)) return true;
    Forget();
    return false;
  }

  // a proper look. true = something is going on, look again soon
  // Hung: somebody hangs from its edge, in front of it. Laden: something of theirs lies on it
  Rectangle lastWin;
  double hauledAt = -9;
  public static volatile bool Hung, Laden;
  public bool Look() {
    looks++;
    List<Rectangle> front = new List<Rectangle>();
    BarSpot was = spot;
    List<PetWin> all = src.Windows();
    PetWin own = Mine(all, front, was != null && Sat ? was.own : Sat && src.Now - sunkAt < 6 ? sunk : IntPtr.Zero);
    if (own == null) {
      why = "no window";
      Forget();
      return false;
    }
    if (was != null && was.own != own.h) {
      was = null;
      Forget();
    }
    Rectangle r = Rectangle.Round(own.r);
    bool near = was != null && blind == 0, fly = false;
    foreach (PetWin p in all) if (p.soft) fly = true;
    // a strip at the bottom of the window: a small one around the box if it is known, a bigger one to find it
    int x0 = r.Left, x1 = r.Right, y1 = r.Bottom, y0 = Math.Max(r.Top + 36, r.Bottom - 700);
    if (r.Width > 1800) {
      int c = r.Left + r.Width / 2 + 60;
      x0 = Math.Max(r.Left, c - 900);
      x1 = Math.Min(r.Right, c + 900);
    }
    // the owner pulls the window about: nothing else about it changes meanwhile
    if (r.Size == lastWin.Size && r.Location != lastWin.Location) hauledAt = src.Now;
    lastWin = r;
    if (was != null && Sat && src.Now - hauledAt < 0.2) return Unsure("it is moving");
    // it would look narrower or lower than it is
    if (was != null && !src.All.Contains(Rectangle.Round(was.In(r)))) {
      return Unsure("half of it is off the screen");
    }
    if (near) {
      RectangleF b0 = was.In(r);
      x0 = Math.Max(r.Left, (int)b0.Left - 60);
      x1 = Math.Min(r.Right, (int)b0.Right + 60);
      y0 = Math.Max(r.Top + 36, (int)b0.Top - 150);
      y1 = Math.Min(r.Bottom, (int)b0.Bottom + 16);
    }
    Rectangle g = Rectangle.Intersect(Rectangle.FromLTRB(x0, y0, x1, y1), src.All);
    if (g.Width < 200 || g.Height < 60) return Unsure("off the screen");
    foreach (Rectangle f in front) if (f.Contains(g)) return Unsure("behind a window");
    // the box goes along with it, a look now would be off
    int[] p1 = src.Grab(g);
    if (p1 == null) return Unsure("no picture");
    if (Rectangle.Round(src.Bounds(own.h)) != r) {
      src.Wipe();
      return Unsure("it is moving");
    }
    find.moreL = g.Left > r.Left + 2;
    find.moreR = g.Right < r.Right - 2;
    List<Rectangle> no = new List<Rectangle>();
    foreach (Rectangle f in front) Block(no, f, 2, g);
    foreach (Rectangle f in mine) Block(no, f, 3, g);
    BarBox wb = null;
    if (was != null) {
      RectangleF b0 = was.In(r);
      wb = new BarBox();
      wb.fill = was.fill;
      wb.back = was.back;
      wb.rad = was.rad;
      wb.l = (int)Math.Round(b0.Left - g.X);
      wb.r = (int)Math.Round(b0.Right - g.X) - 1;
      wb.t = (int)Math.Round(b0.Top - g.Y);
      wb.b = (int)Math.Round(b0.Bottom - g.Y) - 1;
    }
    BarBox b = find.Find(p1, g.Width, g.Height, no, wb);
    if (b == null && was != null && !near) b = find.Find(p1, g.Width, g.Height, no, null);
    string said = find.why;
    bool still = false;
    int fill = 0, back = 0;
    float seen = 1;
    BarSpot s = null;
    if (b != null && !b.high) {
      s = new BarSpot();
      s.own = own.h;
      s.w = b.r + 1 - b.l;
      s.dx = g.X + b.l + s.w / 2 - (r.Left + r.Width / 2f);
      s.top = r.Bottom - (g.Y + b.t);
      s.bot = r.Bottom - (g.Y + b.b + 1);
      s.rad = b.rad;
      s.fill = b.fill;
      s.back = b.back;
      s.at = src.Now;
      s.clear = b.clear;
      s.shut = b.shut;
    }
    if (was != null && (s == null || !Alike(s, was)))
      still = find.Still(p1, g.Width, g.Height, no, wb, out fill, out back, out seen);
    src.Wipe();
    why = said;
    if (was == null) {
      // seen twice in the same place: that is it
      if (s == null) {
        maybe = null;
        return false;
      }
      if (s.bot > r.Height * 0.66f) {
        why = "too high up";
        maybe = null;
        return false;
      }
      if (!s.Same(maybe, 1.01f)) {
        maybe = s;
        maybeAt = src.Now;
        why = "maybe";
        return false;
      }
      if (src.Now - maybeAt < 0.2) return false;
      return Seen(s);
    }
    // he covers a bit of its rim while he swings: it has not grown or shrunk
    if (Hung && s != null && was != null && Math.Abs(s.w - was.w) < 24 && Math.Abs(s.dx - was.dx) < 14
        && Math.Abs(s.top - was.top) < 6) {
      s.dx = was.dx;
      s.w = was.w;
      s.top = was.top;
      s.bot = was.bot;
    }
    // its ends have moved
    if (s != null && !Alike(s, was) && Reaches(s, was) && !b.part && Near(s.fill, was.fill, 3)
        && Near(s.back, was.back, 3))
      return Seen(s);
    if (still) {
      s = was.Copy();
      s.fill = fill;
      s.back = back;
      s.at = src.Now;
      why = "found";
      off1 = 0;
      return Seen(s);
    }
    // one pixel more or less now and then is the picture, not the box
    if (s != null && Alike(s, was)) {
      if (s.Same(was, 1.01f) && !s.Same(was, 0.3f) && off1++ < 4) {
        s.dx = was.dx;
        s.w = was.w;
        s.top = was.top;
        s.bot = was.bot;
      } else off1 = 0;
      return Seen(s);
    }
    // it reaches above the picture: once more with a bigger one
    if (b != null && b.high && near) {
      blind = 1;
      return true;
    }
    // its ends have moved, but not all of it can be seen, or it is somewhere else
    if (s != null) {
      bool ends = Reaches(s, was);
      if (maybe == null || !Alike(s, maybe)) {
        maybe = s;
        maybeAt = src.Now;
        why = "somewhere else";
        return ends || Missing(was, fly);
      }
      maybe = s;
      if (src.Now - maybeAt >= (ends ? 0.03 : !Sat ? 0.2 : fly || b.part ? UNSEEN : SURE)) return Seen(s);
      blind++;
      why = "somewhere else";
      return true;
    }
    maybe = null;
    if (seen < 0.3f) return Unsure("hidden");
    return Missing(was, fly);
  }
  // the same box a moment later: it grows upward (or both ways in the middle of the page), its ends stay where they are
  static bool Alike(BarSpot a, BarSpot b) {
    return a.own == b.own && Math.Abs(a.dx - b.dx) <= 14 && Math.Abs(a.w - b.w) <= 28 && Level(a, b);
  }
  static bool Level(BarSpot a, BarSpot b) { return Math.Abs(a.bot - b.bot) <= 8 || Math.Abs(a.top - b.top) <= 8; }
  // ... and when a panel opens or closes beside it in the app, it gets narrower or wider in the same place
  static bool Reaches(BarSpot a, BarSpot b) {
    float l = Math.Max(a.dx - a.w / 2, b.dx - b.w / 2), r = Math.Min(a.dx + a.w / 2, b.dx + b.w / 2);
    return a.own == b.own && Level(a, b) && r - l >= 0.5f * Math.Min(a.w, b.w);
  }

  // ---------- has the app darkened its page? ----------
  // Six places at the left and right side of its window, where there is hardly ever anything but the page. When most
  // of them are darker by the same part than
  // they were, the app shows a picture or asks something, and the box is under that. Only these six colours are kept
  static Rectangle Place(Rectangle r, int i) {
    return new Rectangle(i % 2 == 0 ? r.Left + 5 : r.Right - 22, r.Top +
        (int)(r.Height * (i < 2 ? 0.35f : i < 4 ? 0.65f : 0.93f)), 2, 2);
  }
  int ColourAt(Rectangle q) {
    if (!src.All.Contains(q)) return -1;
    int[] p = src.Grab(q);
    int c = p == null ? -1 : p[0] & 0xFFFFFF;
    src.Wipe();
    return c;
  }
  static int Light(int c) { return ((c >> 16) & 255) + ((c >> 8) & 255) + (c & 255); }
  bool Dark(BarSpot s) {
    if (cornerAt < 0) return false;
    Rectangle r = Rectangle.Round(src.Bounds(s.own));
    List<float> l = new List<float>();
    for (int i = 0; i < 6; i++) {
      int c = corner[i] < 0 ? -1 : ColourAt(Place(r, i));
      if (c >= 0 && Light(corner[i]) > 20) l.Add(Light(c) / (float)Light(corner[i]));
    }
    if (l.Count < 4) return false;
    l.Sort();
    float m = l[l.Count / 2];
    int n = 0;
    foreach (float k in l) if (Math.Abs(k - m) <= 0.12f) n++;
    return m <= 0.85f && n >= 4;
  }
  // (dark for a minute with the box in sight: that is how it looks now)
  void Corners(BarSpot s) {
    double t = src.Now;
    if (!Sat || t - cornerAt < 2) return;
    if (cornerAt >= 0 && t - cornerAt < 60 && Dark(s)) return;
    cornerAt = t;
    Rectangle r = Rectangle.Round(src.Bounds(s.own));
    for (int i = 0; i < 6; i++) corner[i] = ColourAt(Place(r, i));
  }
  static void Block(List<Rectangle> no, Rectangle f, int more, Rectangle g) {
    f.Inflate(more, more);
    Rectangle q = Rectangle.Intersect(f, g);
    if (q.Width > 0 && q.Height > 0) {
      q.Offset(-g.X, -g.Y);
      no.Add(q);
    }
  }

  // the box as one more window in the list, right in front of its own
  public static void AddTo(List<PetWin> l, BarSpot s) {
    if (s == null) return;
    for (int i = 0; i < l.Count; i++)
      if (l[i].h == s.own) {
        PetWin w = new PetWin();
        w.h = HandleOf(s.own);
        w.own = s.own;
        w.bar = w.perchable = true;
        w.r = s.In(l[i].r);
        w.rad = s.rad;
        w.clear = s.clear;
        w.shut = s.shut;
        l.Insert(i, w);
        return;
      }
  }
}

// ================= who sits where, how often to look, what to do while the owner types =================
partial class PetBrain {
  public PetWin Bar;
  public bool ClaudeFront, BarTyping, barCalm = true;
  double frontAt = -9, barTypedAt = -99, eyeToldAt = -9, boutAt = -99;
  public double sentAt = -99;
  int workWas;
  public int barMs;
  RectangleF barR;
  double barRAt = -1;
  bool barThere;
  readonly List<KeyValuePair<double, Rectangle>> drew = new List<KeyValuePair<double, Rectangle>>();
  void ReadWins() {
    winsAt = tNow;
    wins = W.Windows();
    if (!C.chatBar)
      wins.RemoveAll(delegate(PetWin w) { return w.bar; });
    Bar = null;
    foreach (PetWin w in wins)
      if (w.bar) {
        Bar = w;
        break;
      }
    barRAt = -1;
    plats = ComputePlats();
  }
  // the list of windows is a little old, the box in it never is
  void BarLive() {
    if (Bar == null) return;
    RectangleF r;
    if (!BarNow(out r)) {
      ReadWins();
      return;
    }
    if (r != Bar.r) {
      Bar.r = r;
      plats = ComputePlats();
    }
  }
  public bool OnBar(Buddy b) { return b.surf == "win" && BarEye.IsBar(b.winH); }
  // where the box is right now
  public bool BarNow(out RectangleF r) {
    if (Bar == null || !C.chatBar) {
      r = RectangleF.Empty;
      return false;
    }
    if (barRAt != tNow) {
      bool gone;
      barRAt = tNow;
      barThere = W.WinRect(Bar.h, out barR, out gone) && !gone;
    }
    r = barR;
    return barThere;
  }
  public bool BarSolid(Buddy b, out RectangleF r) { return BarNow(out r) && r.IntersectsWith(b.mon.scr); }
  // another window is in front of it there
  public bool BarHid(float x) {
    RectangleF r;
    return !BarNow(out r) || Covered(Cl(x, r.Left + 1, r.Right - 1), r.Top + 2, ZOf(Bar.h));
  }
  // the mouse is in the box: whatever it does there is meant for the app
  public bool InBar(PointF p) {
    RectangleF r;
    return BarNow(out r) && r.Contains(p) && !Covered(p.X, p.Y, ZOf(Bar.h));
  }
  public bool BarSpan(float x) {
    foreach (Plat p in plats) if (p.w.bar && SpanAt(p, x) != null) return true;
    return false;
  }
  // he walks on the floor right in front of the box, or of the row of buttons under it
  public bool InFront(Buddy b) {
    RectangleF r;
    return b.surf == "ground" && BarSolid(b, out r) && b.X > r.Left - 7 * b.u && b.X < r.Right + 7 * b.u
        && r.Bottom > b.Y - 26 * b.u;
  }
  public bool BarBehind(Mon m, float x) {
    RectangleF r;
    return BarNow(out r) && r.IntersectsWith(m.scr) && x > r.Left - 9 * m.u && x < r.Right + 9 * m.u
        && r.Bottom > m.ground - 26 * m.u;
  }

  // ---------- something big beside the box ----------
  // The box is near the floor and the owner may write in it at any moment. A big thing on the floor then happens on one side of it, as if the
  // screen ended there (Mon.Part): nobody plays in front of it, and nothing has to be broken off when he begins to write. He stays on
  // the side he is on, unless there is little room there and much on the other. Not for trips, for what happens in his seat, and for
  // whoever only comes along the floor. When the big thing is over the whole floor is his again.
  // What lies about out of the toy box counts too: nobody puts his weights down in the middle of the plant. Then he takes the stretch between
  // two things that has room enough and is not far away (Clear). When there is no such stretch he plays where he is, as before.
  static readonly HashSet<string> NOSTAGE =
      Names("bar window read pounce grab leanon invite visit outing tomain company fromdeck hometime edgepeek peekdeck perch ducks snail ufo build sweep water movein toy given can");
  public static bool Whole(string n) { return NOSTAGE.Contains(n); }
  const float ROOMY = 150, TIGHT = 60;
  // only the test switches it off, to see the difference
  public static bool Tidy = true;
  Mon StageFor(Buddy b, bool two) {
    Mon m = b.mon.All;
    RectangleF r;
    bool bar = BarNow(out r) && r.IntersectsWith(m.scr) && r.Bottom > m.ground - 26 * m.u;
    float l = r.Left - 14 * m.u, q = r.Right + 14 * m.u;
    List<float[]> lie = Tidy ? Box.OnFloor(m) : new List<float[]>();
    if (lie.Count > 0) {
      if (bar) lie.Add(new float[] { l, q });
      Mon c = Clear(b, two, m, lie);
      if (c != null) return c;
    }
    if (!bar) return m;
    float wl = (l - m.Min) / m.u, wr = (m.Max - q) / m.u;
    if (Math.Max(wl, wr) < TIGHT) return m;
    bool left = two && Other(b).X < l != b.X < l ? wl > wr : b.X < (l + q) / 2;
    if ((left ? wl : wr) < ROOMY && (left ? wr : wl) > (left ? wl : wr)) left = !left;
    return left ? m.Part(m.Min, l) : m.Part(q, m.Max);
  }
  // the best stretch between what lies there (from, to): up to ROOMY every bit of room counts, after that only a little, and so does the way over there
  Mon Clear(Buddy b, bool two, Mon m, List<float[]> lie) {
    lie.Sort(delegate(float[] x, float[] y) { return x[0].CompareTo(y[0]); });
    float a = m.Min, best = -1e9f, lo = 0, hi = 0, at = two && Other(b).mon == m ? (b.X + Other(b).X) / 2 : b.X;
    for (int i = 0; i <= lie.Count; i++) {
      float z = i < lie.Count ? Math.Min(lie[i][0], m.Max) : m.Max, w = (z - a) / m.u;
      if (w >= TIGHT) {
        float v = Math.Min(w, ROOMY) + 0.2f * Cl(w - ROOMY, 0, 300) - 0.12f * Math.Max(0,
            Math.Max(a - at, at - z)) / m.u;
        if (v > best) {
          best = v;
          lo = a;
          hi = z;
        }
      }
      if (i < lie.Count) a = Math.Max(a, lie[i][1]);
    }
    return best < -1e8f ? null : m.Part(lo, hi);
  }
  public void StageOn(Buddy b, string n) {
    b.Stage(b.surf == "none" || b.surf == "inside" || duo != null || SEATED.Contains(n) || SMALL.Contains(n)
        || ANSWER.Contains(n) || NOSTAGE.Contains(n) ? b.mon.All : StageFor(b, false));
  }
  void StageTwo() {
    Mon m = StageFor(A, true);
    A.Stage(m);
    B.Stage(m.Small && B.mon == m ? m.Part(m.Min, m.Max) : B.mon.All);
  }
  void StageOff() {
    if (A.mon.Small) A.Stage(A.mon.All);
    if (B.mon.Small) B.Stage(B.mon.All);
  }
  // where to stand to look at what the owner writes in the box: beside it
  public float BesideBar(Buddy b, float x) {
    RectangleF r;
    if (!BarBehind(b.mon, x) || !BarNow(out r)) return x;
    float l = r.Left - 17 * b.u, q = r.Right + 17 * b.u;
    bool la = l > b.mon.Min, lb = q < b.mon.Max;
    return !la && !lb ? x : !lb || la && b.X - l < q - b.X ? l : q;
  }

  void BarSense(double t) {
    BarEye.Hung = Bar != null && (A.Holding && A.winH == Bar.h || B.Holding && B.winH == Bar.h);
    BarEye.Laden = Bar != null && Box.LiesOn(Bar.h);
    int ms = BarPace(t);
    if (t >= eyeRest)
      if (ms != barMs || ms > 0 && t - eyeToldAt > (Bar != null && ms <= 600 ? 0.03 : 0.12)) {
        eyeToldAt = t;
        barMs = ms;
        if (ms <= 0) {
          drew.Clear();
          W.Eye(0, null, 0, 0);
        } else {
          foreach (Layer l in Layers) drew.Add(new KeyValuePair<double, Rectangle>(t, l.r));
          drew.RemoveAll(delegate(KeyValuePair<double, Rectangle> q) { return t - q.Key > 0.15; });
          List<Rectangle> m = new List<Rectangle>();
          foreach (KeyValuePair<double, Rectangle> q in drew) if (!m.Contains(q.Value)) m.Add(q.Value);
          W.Eye(ms, m, (int)(17 * A.u), (int)(18 * A.u));
        }
      }
    if (t - frontAt > 0.25) {
      frontAt = t;
      IntPtr h;
      RectangleF r;
      ClaudeFront = Bar != null && W.Foreground(out h, out r) && h == Bar.own;
    }
    // a chat began to work right after he wrote in the box: he sent it
    if (working > workWas && t - barTypedAt < 8) sentAt = t;
    workWas = working;
    if (ClaudeFront && Typing) barTypedAt = t;
    bool ty = ClaudeFront && t - barTypedAt < 5;
    if (ty && !BarTyping) { if (t - boutAt > 25) barCalm = Chance(0.85); }
    if (ty) boutAt = t;
    BarTyping = ty;
  }
  // how often the eye looks, in milliseconds: often when he is on the box, now and then while it might matter, not at all otherwise
  int BarPace(double t) {
    // nothing to see behind a game. On the other monitor he sits on
    if (FullFront && (Bar == null || !OnBar(A) && !OnBar(B)
        || FullOn(MonAt(Bar.r.Left + Bar.r.Width / 2, Bar.r.Top))))
      return 0;
    if (!C.chatBar || Hidden || Done || leaving && !OnBar(A) && !OnBar(B)) return 0;
    int best = 0;
    foreach (Buddy b in new Buddy[] { A, B }) {
      if (b.surf == "none" || b.surf == "inside" && Bar == null) continue;
      bool app = false;
      foreach (PetWin w in wins)
        if (w.claude && !w.bar && w.r.IntersectsWith(b.mon.scr)) {
          app = true;
          break;
        }
      if (!app) continue;
      int ms = b.Is("sleep") ? 6000 : 2500;
      RectangleF r;
      if (OnBar(b)) ms = t - lastKeyAt < 4 || t - sentAt < 2 ? 80 : b.Is("sleep") ? 300 : 120;
      else if (BarNow(out r)) {
        float dx = Math.Max(0, Math.Max(r.Left - b.X, b.X - r.Right)), dy =
            Math.Max(0, Math.Max(r.Top - b.Y, b.Y - 12 * u - r.Bottom)), d = Math.Max(dx, dy);
        if (b.aim == Bar.h) ms = 120;
        else if (b.ball || b.surf == "held" || b.surf == "air") ms = d < 500 * s ? 120 : 400;
        else if (!b.Is("sleep")) ms = d < 200 * s ? 600 : 1500;
      }
      best = best == 0 ? ms : Math.Min(best, ms);
    }
    // their things lie on it, wherever the two of them are: the owner writes, and it goes up and down under them
    if (BarEye.Laden) {
      int ms = ClaudeFront && t - lastKeyAt < 4 || t - sentAt < 2 ? 80 : ClaudeFront ? 600 : 1500;
      best = best == 0 ? ms : Math.Min(best, ms);
    }
    return best;
  }

  // a menu has opened on the box: he is in front of it
  bool Shut(float x, float half) {
    if (Bar == null || Bar.shut == null) return false;
    RectangleF r;
    if (!BarNow(out r)) return false;
    foreach (float[] a in Bar.shut) if (x + half > r.Left + a[0] && x - half < r.Left + a[1]) return true;
    return false;
  }
  bool ClearAt(float x, float half) {
    RectangleF r;
    if (Bar == null || Bar.clear == null || !BarNow(out r)) return true;
    foreach (float[] a in Bar.clear)
      if (x - half >= r.Left + a[0] - 6 && x + half <= r.Left + a[1] + 6 || x >= r.Left + a[0] && x <= r.Left + a[1]
          && a[1] - a[0] > half)
        return true;
    return false;
  }
  void BarStep(double t) {
    if (Bar == null) return;
    foreach (Buddy b in new Buddy[] { A, B }) {
      // the owner writes in the box and he is on the floor right in front of it: after a moment he gets up and goes, whatever he was busy with
      if (BarTyping && b.surf == "ground" && !b.scripted && !b.Cutting && (duo == null || Box.Far(b)) && talk == null
          && chat == null && (b.act == null || b.act.prio <= 1) && !b.Is("stepaside") && !b.Passing && InFront(b)) {
        if (b.inFrontAt == 0) b.inFrontAt = t;
        else if (t - b.inFrontAt > 1.2) {
          b.inFrontAt = 0;
          b.stayUntil = 0;
          cb = b;
          b.Do("stepaside", 1, b.StepAside());
        }
        continue;
      }
      b.inFrontAt = 0;
      if (!OnBar(b) || b.scripted || b.act != null && b.act.prio >= 3) continue;
      cb = b;
      if (b.Is("makeroom")) continue;
      if (Shut(b.X, 5 * u)) {
        if (duo != null && !Box.Far(b)) EndDuo();
        b.Do("makeroom", 2, b.MakeRoom());
        continue;
      }
      // a cup of cocoa or a book he has out may stay out
      if (C.readTyping && BarTyping && barCalm && (duo == null || Box.Far(b)) && talk == null && chat == null
          && !b.Cutting && b.next == null && (b.act == null || b.Is("spot")) && b.OnSurf)
        b.Do("bartype", 1, b.BarType());
    }
    cb = A;
  }
  // the nearest place on the box where he is not in front of a menu, or nothing
  public float FreeSpot(Buddy b) {
    // (and not where the other one goes)
    float best = float.NaN, bd = 1e9f, at = PlaceOf(Other(b), b.mon, Bar.h);
    foreach (Plat p in plats)
      if (p.w.bar)
        foreach (float[] a in p.spans)
          for (float x = a[0]; x <= a[1] + 0.1f; x += 4 * b.u) {
            float d = Math.Abs(x - b.X) + (Math.Abs(x - at) < 16 * b.u ? 200 * b.u : 0);
            if (d < bd && !Shut(x, 8 * b.u) && !OnThing(b, p.mon, p.w.h, p.w.r.Top, x)) {
              bd = d;
              best = x;
            }
          }
    b.Claim(best, Bar.h);
    return best;
  }

  // where to sit on it: an end. While the owner types the right one, away from the text, unless something is there already
  public float BarSeat(Buddy b, bool typing, out int side) {
    side = 1;
    float[] sp = null;
    foreach (Plat p in plats)
      if (p.w.bar) foreach (float[] a in p.spans) if (sp == null || a[1] - a[0] > sp[1] - sp[0]) sp = a;
    if (sp == null || Bar == null) return b.X;
    Buddy o = Other(b);
    float l = sp[0], r = sp[1], gap = 17 * b.u, at = PlaceOf(o, b.mon, Bar.h);
    if (!typing) side = Chance(0.35) ? (b.X < (l + r) / 2 ? 1 : -1) : b.X < (l + r) / 2 ? -1 : 1;
    else if (!ClearAt(r, 5 * b.u) && ClearAt(l, 5 * b.u) || Shut(r, 8 * b.u)) side = -1;
    // two of them: the end belongs to the one who has it already or who is nearer to it, and the other one sits down next to him
    float end = side < 0 ? l : r, my = Math.Abs(b.X - end), his = Math.Abs(o.X - end);
    if (typing && OnBar(b) && OnBar(o) && (o.Is("spot") || o.Is("bartype")) && my > 5 * b.u
        && (his < my - 1 || his <= my + 1 && o.who < b.who))
      at = Math.Abs(at - end) < gap ? at : end;
    bool taken = Math.Abs(at - end) < gap - b.u;
    if (taken && !typing) side = -side;
    float x = side < 0 ? l : r;
    if (taken && typing) x = side < 0 ? Math.Min(r, at + gap) : Math.Max(l, at - gap);
    if (OnThing(b, b.mon, Bar.h, Bar.r.Top, x)) {
      float n = Near(b, b.mon.All, Bar.h, x, at, gap * 0.97f);
      if (!float.IsNaN(n)) x = n;
    }
    b.Claim(x, Bar.h);
    return x;
  }
  public Way BarWay(Buddy b, float x) {
    return Bar == null || !C.chatBar || b.surf != "ground" ? null : WayUp(b, Bar.h, x);
  }
  bool BarUp(Buddy b) {
    RectangleF r;
    if (!BarSolid(b, out r) || b.surf != "ground") return false;
    foreach (Plat p in plats) if (p.w.bar && p.mon == b.mon) return true;
    return false;
  }
}

partial class Buddy {
  // only on his way past the box
  public bool Passing { get { return !float.IsNaN(goalX) && !K.BarBehind(mon, goalX); } }
  // on the wrong side of the box, or before it: first he walks over to where the big thing is going to be
  public bool OffStage { get { return mon.Small && surf == "ground" && (X < mon.Min - 1 || X > mon.Max + 1); } }
  // (two of them: the nearer one goes further in, so that they do not end up in each other)
  public IEnumerator ToStage() {
    float a = Cl(X, mon.Min, mon.Max), d = a > X ? 1 : -1, deep = Rnd(12, 45);
    Buddy o = K.Other(this);
    bool two = K.pairNext != null && o.Out && o.mon == mon;
    if (two && o.OffStage)
      deep = Math.Abs(a - X) < Math.Abs(a - o.X) || Math.Abs(a - X) == Math.Abs(a - o.X) && who == 1 ? Rnd(42, 54)
          : Rnd(8, 14);
    float x = Cl(a + d * deep * u, mon.Min, mon.Max);
    if (two && !o.OffStage && Math.Abs(x - o.X) < 24 * u) {
      x = o.X - d * 26 * u;
      if ((x - a) * d < 0) x = o.X + d * 26 * u;
      x = Cl(x, mon.Min, mon.Max);
    }
    Hush();
    yield return Go(x, Math.Abs(x - X) > 260 * s ? "trot" : "walk");
    if (OffStage) Stage(mon.All);
  }
  // aim = the window he is on his way up to; barLag = how far his feet are under the top edge right now (less than 0:
  // above it), and how fast that changes
  public IntPtr aim;
  float barLag, barV, barUp, hitPush;
  bool barOut;
  int outs;
  double outAt = -9;
  public double inFrontAt;
  public void BarStart() {
    barLag = barV = barUp = 0;
    hopping = false;
    appR = RectangleF.Empty;
    doubtAt = unseenAt = -1;
  }
  // how round the end is that he holds on to
  float EndRad {
    get {
      PetWin w = K.Bar;
      return w != null && (winH == w.h || aim == w.h) ? w.rad : 0;
    }
  }

  // The box goes with its window, and its top edge comes up or drops when it grows or shrinks. Up: it lifts him, quickly and
  // softly, and he bobs. Down: he drops after it. He keeps doing what he was doing. When its ends move because something opened beside it
  // in the app, he stays where he is: only the window carries him sideways. An end that comes past him takes him along
  RectangleF appR;
  double doubtAt = -1, unseenAt = -1;
  const double DOUBT = 1.6;
  // nobody can find the box, but its window was moved a moment ago and is still there: then he sits where it was in
  // the window until the eye has looked again
  public bool Trusts(out RectangleF r) {
    r = winR;
    double t = K.tNow;
    RectangleF a;
    bool g;
    if (!OnBarNow || appR.IsEmpty || t - winMovedAt > 6 || !K.W.WinRect(BarEye.OwnerOf(winH), out a, out g) || g
        || Math.Abs(a.Width - appR.Width) > 1 || Math.Abs(a.Height - appR.Height) > 1)
      return false;
    if (unseenAt < 0) {
      unseenAt = t;
      Log("the box is out of sight, its window is there");
    }
    if (t - unseenAt > DOUBT) return false;
    r.Offset(a.Left - appR.Left, a.Bottom - appR.Bottom);
    return true;
  }
  public bool Doubts {
    get { return doubtAt >= 0 && K.tNow - doubtAt < DOUBT || unseenAt >= 0 && K.tNow - unseenAt < DOUBT; }
  }
  void RideBar(RectangleF r, float dt) {
    double t = K.tNow;
    RectangleF o = winR, a0 = appR, a1;
    bool g;
    if (!K.W.WinRect(BarEye.OwnerOf(winH), out a1, out g)) a1 = a0;
    if (a0.IsEmpty) a0 = a1;
    bool whole = Math.Abs(a1.Width - a0.Width) < 1 && Math.Abs(a1.Height - a0.Height) < 1;
    float dx = whole ? a1.Left - a0.Left : 0, move = r.Bottom - o.Bottom, rise = r.Height - o.Height, inside =
        move - (whole ? a1.Bottom - a0.Bottom : 0);
    appR = a1;
    // right after the window was pulled the box is suddenly somewhere else in it: more likely a wrong look than the
    // truth. For a moment he believes the window
    if (Math.Abs(inside) > 60 && whole && t - winMovedAt < 5 && (!scripted || Holding)
        && !Jumped(dx, a1.Bottom - a0.Bottom, true)) {
      if (doubtAt < 0) {
        doubtAt = t;
        Log("does not believe that the box is somewhere else");
      }
      if (t - doubtAt < DOUBT) {
        r = new RectangleF(o.X + dx, o.Y + a1.Bottom - a0.Bottom, o.Width, o.Height);
        move = r.Bottom - o.Bottom;
        rise = inside = 0;
      }
    } else doubtAt = -1;
    // the box is at another place on the page, or the window was sent somewhere else: he does not fly along
    bool pulled = Holding;
    if ((!scripted || pulled) && (Jumped(dx, move, whole) || Math.Abs(inside) > 60)) {
      if (pulled) {
        Fall("whoa!");
        return;
      }
      K.Lose(this, "went somewhere else at once", null);
      return;
    }
    winR = r;
    spanL += r.Left - o.Left;
    spanR += r.Right - o.Right;
    Pulls(dx, whole ? a1.Bottom - a0.Bottom : 0);
    if (dx != 0) Carry(dx);
    if (pulled) {
      clutch.seenAt = t;
      winR = o;
      HoldStep(r, dt);
      return;
    }
    if (Math.Abs(dx) > 0.5f || Math.Abs(move) > 0.5f) {
      Shift(dx, move);
      winMovedAt = t;
      accLean = Cl(accLean - dx * 0.8f / s, -16, 16);
      if (Math.Abs(dx) > 8) flail = 0.6f;
      if (surf == "wall" && pull > SWINGS) {
        VX = Cl(dragX * 0.35f, -500 * s, 500 * s);
        BarStart();
        Fall("whoa!");
        return;
      }
      if (surf == "win" && K.LifeOn && rush > 60) K.Life.Bump("rides", dt);
    }
    if (surf != "win") {
      BarStart();
      return;
    }
    if (Math.Abs(rise) > 0.4f) {
      barLag += rise;
      if (rise > 0) {
        barV = 0;
        barUp = 0;
        q.v -= Cl(rise / u * 0.4f, 1, 4.5f);
        hip.v -= Cl(rise / u * 2.5f, 4, 26);
        K.BarMoved(this, rise);
      } else {
        barV = Math.Max(0, barV);
        if (rise < -7 * u) flail = 0.7f;
        K.BarMoved(this, rise);
      }
    }
    if (barLag > 0) {
      float v = Math.Max(barLag * 22, 90 * u);
      barUp = Math.Max(barUp, v);
      barLag -= v * dt;
      if (barLag <= 0) {
        barLag = 0;
        barV = -Cl(barUp * 0.28f, 0, 250 * s);
        barUp = 0;
      }
    } else if (barLag < 0 || barV < 0) {
      barV += 2.1f * G(s) * dt;
      barLag += barV * dt;
      if (barLag >= 0) {
        float v = barV;
        barLag = barV = 0;
        if (v > 50 * s) q.v -= Cl(v / s * 0.014f, 0.6f, 7);
        if (v > 260 * s) K.Dust(X, r.Top, 3, s);
      }
    }
    if (!Riding(r, dt)) return;
    if (scripted) return;
    Y = r.Top + barLag;
    if (!rolling && !freeX) {
      float st = Math.Max(240 * s, 9 * Math.Max(spanL - X, X - spanR)) * dt;
      if (X < spanL - 0.3f) X = Math.Min(spanL, X + st);
      else if (X > spanR + 0.3f) X = Math.Max(spanR, X - st);
    }
  }

  // ---------- flying against it ----------
  bool Touches(RectangleF r, float x, float y) {
    return x > r.Left - Ext(new V(1, 0)) && x < r.Right + Ext(new V(-1, 0)) && y > r.Top - Ext(new V(0, 1))
        && y < r.Bottom + Ext(new V(0, -1));
  }
  // let go of inside the box: it pushes him out on top, like a cork. Let go of right beside it or under it he is outside, and it is solid
  void BarPop() {
    barOut = false;
    hitPush = 0;
    RectangleF r;
    if (!K.BarSolid(this, out r) || K.BarHid(X)) return;
    V m = Mid;
    if (!Touches(r, m.x, m.y) || !r.Contains(m.x, m.y)) return;
    barOut = true;
    float need = Y - r.Top + 3 * u;
    VY = Math.Min(VY, -(float)Math.Sqrt(2 * BG(mon) * Math.Max(4 * u, need)));
    VX *= 0.4f;
    if (need > 9 * u) {
      K.Spark(X, r.Top, 4);
      Log("pops out of the box");
    }
  }
  // c = where the ball was, x, y = where it would be. Bounces off the top, the ends and the underside; the round ends throw it outward
  bool BarBounce(V c, float x, float y) {
    RectangleF r;
    if (!K.BarSolid(this, out r)) {
      barOut = false;
      return false;
    }
    if (!Touches(r, x, y)) {
      barOut = false;
      return false;
    }
    if (barOut || K.BarHid(x)) return false;
    // off = how far out on a round end
    float ex = Ext(new V(1, 0)), l = r.Left - ex, rr = r.Right + Ext(new V(-1, 0)), t = r.Top - Ext(new V(0, 1)), b =
        r.Bottom + Ext(new V(0, -1)), rad = Math.Max(4, K.Bar.rad), off = x < r.Left + rad ? x - (r.Left + rad)
        : x > r.Right - rad ? x - (r.Right - rad) : 0;
    // the side he came from. A corner of him got in already (he was let go of right beside it, he turned, or it grew): the nearest side
    float dl = x - l, dr = rr - x, du = y - t, dd = b - y, m = Math.Min(Math.Min(dl, dr), Math.Min(du, dd));
    int side = c.y <= t + 2 && Math.Abs(off) < rad + 0.7f * ex ? 1 : c.y >= b - 2 ? 2 : c.x <= l + 2 && VX > 0 ? 3
        : c.x >= rr - 2 && VX < 0 ? 4 : m == du ? VY > 60 ? 1 : 0 : m == dd ? VY < -60 ? 2 : 0 : m == dl ? VX > 60
        ? 3 : 0 : VX < -60 ? 4 : 0;
    if (side == 1) {
      Plat p = K.FindPlat(K.Bar.h, x);
      if (p != null) {
        float[] q = K.SpanAt(p, x);
        if (q == null) {
          q = p.spans[0];
          foreach (float[] a in p.spans)
            if (Math.Min(Math.Abs(a[0] - x), Math.Abs(a[1] - x)) < Math.Min(Math.Abs(q[0] - x), Math.Abs(q[1] - x)))
              q = a;
        }
        Hit(new V(0, 1), r.Top, p, q, x);
        hitPush = Math.Sign(off) * Cl(Math.Abs(off) / (rad + 0.5f * ex), 0, 1);
        return true;
      }
    }
    if (side == 2) {
      Hit(new V(0, -1), r.Bottom, null, null, x);
      return true;
    }
    if (side == 3) {
      Hit(new V(1, 0), r.Left, null, null, y);
      return true;
    }
    if (side == 4) {
      Hit(new V(-1, 0), r.Right, null, null, y);
      return true;
    }
    if (m == du) {
      y = Math.Max(t, y - 4);
      VY = Math.Min(VY, -80);
    } else if (m == dl) {
      x = Math.Max(l, x - 4);
      VX = Math.Min(VX, -90);
    } else if (m == dr) {
      x = Math.Min(rr, x + 4);
      VX = Math.Max(VX, 90);
    } else {
      y = Math.Min(b, y + 4);
      VY = Math.Max(VY, 40);
    }
    X = x;
    Y = y + 7.5f * u;
    Within();
    return true;
  }
  // an ordinary jump or fall that passes it: he slides off the round end, and bumps his head if he jumps up under it
  void BarPush(ref float nx, ref float ny, float dt) {
    RectangleF r;
    if (K.Bar == null || aim == K.Bar.h || crossing || Is("hopoff") && !longFall || Is("hopup") || Is("arrive")
        || Is("leave") || !K.BarSolid(this, out r))
      return;
    float hw = 6.2f * u, tall = 12 * u;
    if (nx + hw <= r.Left || nx - hw >= r.Right || ny <= r.Top + 1 || ny - tall >= r.Bottom || K.BarHid(nx)) {
      barOut = false;
      return;
    }
    if (barOut) return;
    if (VY < 0 && Y - tall >= r.Bottom - 3 * u) {
      ny = r.Bottom + tall;
      VY = 40 * s;
      q.v -= 6;
      if (K.Ready("bonk", 1.5)) {
        K.Used("bonk");
        V h = Head;
        K.Spark(h.x, r.Bottom + 1, 4);
        if (Chance(0.3)) SayV("bar.bonk");
      }
      return;
    }
    // he comes down on it from above: that is a landing (Sub). It came up right where he is: it throws him up, but
    // not for ever, then he slides out at the side
    float outL = nx + hw - r.Left, outR = r.Right - nx + hw, need = Math.Min(outL, outR);
    int d = outL < outR ? -1 : 1;
    if (need > 13 * u) {
      if (VY > 0 && Y <= r.Top + 1 && K.BarSpan(nx)) return;
      if (Now - outAt > 3) outs = 0;
      outAt = Now;
      if (++outs < 4) {
        barOut = true;
        VY = -(float)Math.Sqrt(2 * G(s) * (ny - r.Top + 5 * u));
        return;
      }
    }
    nx += d * Math.Min(need, Math.Max(300 * s, need * 16) * dt);
    if (VX * d < 70 * s) VX = d * 70 * s;
  }

  // ================= up there =================
  // a big thing: up onto it. Then he lives up there for a while like at any other seat (clawd_pet_spot.cs); if he
  // likes it, an end of it becomes his spot
  public IEnumerator GoBar() {
    int side;
    float x = K.BarSeat(this, K.ClaudeFront, out side), hx;
    bool home = K.Bar != null && K.Home(K.Bar.h, this, out hx);
    if (home) {
      K.Home(K.Bar.h, this, out x);
      Claim(x, K.Bar.h);
    }
    Way w = K.BarWay(this, x);
    if (w == null) {
      yield return Idle(1.5f);
      yield break;
    }
    K.SetWhen("bars", Now);
    if (Low3) yield return StandUp();
    dir = w.stand > X ? 1 : -1;
    P.turn = 36;
    P.ly = -0.7f;
    P.lx = dir * 0.6f;
    yield return Rnd(0.8, 1.5);
    P.ly = P.lx = 0;
    yield return GoUp(w);
    if (!K.OnBar(this)) yield break;
    x = K.Aside(this, x);
    Claim(x, winH);
    act.prio = 1;
    Bump("bars");
    if (K.LifeOn && K.Ready("barnote", 1800)) {
      K.Used("barnote");
      Li.Note("bar", "", Li.Today("bars"), who);
    }
    yield return Go(x, "walk");
    if (!K.OnBar(this)) yield break;
    if (K.Ready("barhello", 1200) && Chance(0.6)) {
      K.Used("barhello");
      P.turn = 10;
      P.eyes = "happy";
      SayV("bar.up");
      yield return 1.1f;
      P.eyes = null;
    }
    if (!K.OnBar(this)) yield break;
    yield return SitOnEnd(-side);
    stayAt = null;
    if (home) {
      act.prio = 0;
      yield break;
    }
    stayUntil = Now + Rnd(420, 1300);
    act.prio = 0;
  }
  // how far he is turned when he sits on an edge
  public const float SEATED = 24;
  // sits down on the end with his legs over the edge; to = which way he looks. The film uses the same (clawd_pet_sill.cs)
  IEnumerator SitOnEnd(int to) {
    goalX = float.NaN;
    Face(to);
    P.q = -0.05f;
    P.hip = 2.2f;
    yield return 0.12f;
    P.q = 0;
    P.hip = 3;
    P.dangle = 1;
    P.sit = P.loaf = 0;
    P.turn = SEATED;
    hip.v -= 8;
    yield return 0.35f;
  }
  // the owner is typing right under him: he sits still, away from the text, and reads along. Now and then a small thing
  public IEnumerator BarType() {
    int side;
    float x = K.BarSeat(this, true, out side);
    if (Math.Abs(x - X) > 3 * u) {
      P.sit = P.dangle = P.loaf = 0;
      yield return Go(x, "walk");
    }
    if (!K.OnBar(this)) yield break;
    int to = -side;
    if (P.dangle < 0.5f || dir != to) yield return SitOnEnd(to);
    double t0 = Now, small = Now + Rnd(8, 18), glad = -9, doze = Now + Rnd(35, 90);
    float line = 0;
    while (K.OnBar(this) && (K.BarTyping || Now - t0 < 2.5)) {
      float rate = K.TypingRate();
      line += K.dtNow * (0.1f + 0.05f * rate);
      if (line > 1.12f) line = 0;
      float k = Cl(line, 0, 1);
      P.turn = 24;
      P.lx = to < 0 ? Lerp(-1, -0.35f, k) : Lerp(0.2f, 1, k);
      P.ly = 0.9f;
      P.lean = 3 + 0.8f * Sin2(Now * 1.3);
      P.eyes = Now < glad ? "happy" : rate > 8 ? "big" : null;
      // Claude has started to work on it
      if (Now - K.sentAt < 0.3 && Now - t0 > 2 && K.Ready("barsent", 20)) {
        K.Used("barsent");
        glad = Now + 1;
        q.v += 2.5f;
        P.ly = -0.4f;
        if (K.Ready("barsentsay", 900)) {
          K.Used("barsentsay");
          SayV("bar.sent", 2);
        }
      }
      if (Now > doze && rate < 7) {
        doze = Now + Rnd(60, 150);
        P.eyes = "sleepy";
        for (int i = 0; i < 2 && K.OnBar(this); i++) {
          P.lean = 9;
          P.lid = 1;
          yield return Rnd(1.2, 2.4);
          P.lean = 2;
          P.lid = 0;
          q.v += 2;
          if (i == 0) yield return 0.5f;
        }
        P.eyes = "big";
        yield return 0.6f;
        P.eyes = null;
      } else if (Now > small) {
        small = Now + Rnd(9, 20);
        switch (rnd.Next(5)) {
          case 0:
            P.lean = 8;
            yield return Rnd(0.8, 1.4);
            break;
          case 1:
            P.ly = -0.3f;
            P.lx = 0;
            yield return Rnd(0.7, 1.3);
            break;
          case 2:
            LookCursor(false);
            yield return Rnd(0.7, 1.2);
            break;
          case 3:
            P.a1 = 1.6f;
            P.f1 = 0.6f;
            yield return For(0.8, delegate(float z) { P.a1 = 1.7f + 0.2f * Sin2(z * 34); });
            P.a1 = P.f1 = 0;
            break;
          default:
            P.bx = Rnd(-0.5, 0.5);
            yield return 0.6f;
            P.bx = 0;
            break;
        }
      }
      yield return null;
    }
    // he stays where he sits
    P.lean = 0;
    P.eyes = null;
    P.ly = 0;
    if (K.OnBar(this)) {
      stayAt = null;
      stayUntil = Math.Max(stayUntil, Now + Rnd(200, 500));
    }
  }
  // sits on an end for a while, legs hanging: looks round, reads what is above him, looks down at the box, dozes
  public IEnumerator BarSit(float sec) {
    if (!K.OnBar(this)) yield break;
    if (P.dangle < 0.5f) {
      int side;
      float x = K.BarSeat(this, false, out side);
      yield return Go(x, Math.Abs(x - X) > 240 * s ? "trot" : "walk");
      if (!K.OnBar(this)) yield break;
      yield return SitOnEnd(Chance(0.6) ? side : -side);
    }
    double end = Now + sec;
    if (Chance(0.3) && K.Ready("barsay", 240)) {
      K.Used("barsay");
      SayV("bar.sit");
    }
    while (Now < end && K.OnBar(this)) {
      double t0 = Now, d;
      P.turn = 24;
      P.lean = 0;
      P.eyes = null;
      int c = rnd.Next(10);
      if (c < 3 && Fresh) {
        d = Rnd(1.5, 3);
        while (Now - t0 < d && K.OnBar(this)) {
          LookCursor(false);
          yield return null;
        }
      }
      // reads what Claude wrote, line by line
      else if (c < 5) {
        d = Rnd(2.5, 5);
        float row = -0.9f;
        if (Chance(0.4)) dir = -dir;
        while (Now - t0 < d && K.OnBar(this)) {
          P.lx = -0.8f + 1.6f * (float)(((Now - t0) * 0.8) % 1);
          P.ly = row + 0.12f * (float)Math.Floor((Now - t0) * 0.8);
          P.turn = 12;
          yield return null;
        }
      }
      // what is in the box?
      else if (c == 5) {
        P.lean = 9;
        P.ly = 1;
        P.lx = dir * 0.4f;
        yield return Rnd(1, 2);
      }
      // nods off for a moment
      else if (c == 6) {
        P.eyes = "sleepy";
        yield return 0.8f;
        P.lid = 1;
        P.lean = 8;
        yield return Rnd(1.5, 4);
        P.lid = 0;
        P.lean = 0;
        q.v += 2;
        P.eyes = "big";
        yield return 0.4f;
        P.eyes = null;
      }
      // hums to himself
      else if (c == 7) {
        P.eyes = "happy";
        double t1 = Now;
        while (Now - t1 < 2.2 && K.OnBar(this)) {
          P.lean = 4 * Sin2((Now - t1) * 4.2);
          P.bx = 0.4f * Sin2((Now - t1) * 4.2);
          yield return null;
        }
        P.bx = 0;
      } else {
        P.lx = Rnd(-1, 1);
        P.ly = Rnd(-0.7, 0.7);
        if (Chance(0.25)) dir = -dir;
        yield return Rnd(1.2, 2.8);
      }
    }
    P.lid = 0;
    P.lean = 0;
    P.eyes = null;
    if (K.OnBar(this)) yield return StandUp();
  }
  // reads what Claude wrote above him, line by line; or looks down into the box
  IEnumerator ReadUp() {
    float t0 = P.turn;
    if (Chance(0.3)) {
      P.lean = 8;
      P.ly = 1;
      P.lx = dir * 0.4f;
      yield return Rnd(1.2, 2.4);
      if (Chance(0.25) && K.Ready("barsay", 900)) {
        K.Used("barsay");
        SayV("bar.sit");
        yield return 1;
      }
    } else {
      P.turn = 12;
      yield return For(Rnd(3, 6), delegate(float k) {
        float z = k * 5;
        P.lx = -0.8f + 1.6f * (z - (float)Math.Floor(z));
        P.ly = -0.9f + 0.12f * (float)Math.Floor(z);
      });
    }
    P.lx = P.ly = P.lean = 0;
    P.turn = t0;
  }
  // along the edge like on a rope, arms out
  public IEnumerator Balance() {
    if (!K.OnBar(this)) yield break;
    float lo = spanL, hi = spanR;
    Buddy o = K.Other(this);
    if (K.OnSame(this, o)) {
      if (o.X > X) hi = Math.Max(X, o.X - 19 * u);
      else lo = Math.Min(X, o.X + 19 * u);
    }
    float to = hi - X > X - lo ? hi : lo;
    if (Math.Abs(to - X) < 24 * u) yield break;
    if (Math.Abs(to - X) > 460 * s) to = X + Math.Sign(to - X) * 460 * s;
    int d = Math.Sign(to - X);
    if (d == 0) yield break;
    dir = d;
    P.turn = 40;
    P.a0 = P.a1 = 1.25f;
    yield return 0.4f;
    Walkish();
    P.turn = 40;
    SetGait("sneak");
    goalV = 30 * s;
    goalX = to;
    double t0 = Now, slip = Now + Rnd(2.5, 6);
    if (Chance(0.4)) SayV("bar.balance");
    while (!float.IsNaN(goalX) && K.OnBar(this) && Now - t0 < 20) {
      float w = Sin2((Now - t0) * 3.1);
      P.a0 = 1.25f + 0.35f * w;
      P.a1 = 1.25f - 0.35f * w;
      P.lean = 5 * w;
      P.ly = 0.6f;
      P.lx = dir * 0.6f;
      if (Now > slip) {
        slip = Now + 99;
        float g = goalX;
        goalX = float.NaN;
        P.eyes = "big";
        flail = 1;
        double t1 = Now;
        while (Now - t1 < 0.9 && K.OnBar(this)) {
          float e = (float)(Now - t1);
          P.lean = 17 * Sin2(e * 15) * (1 - e);
          flail = 0.8f;
          yield return null;
        }
        P.eyes = "happy";
        yield return 0.3f;
        P.eyes = null;
        goalX = g;
      }
      yield return null;
    }
    P.a0 = P.a1 = 0;
    P.lean = 0;
    P.ly = 0;
    if (!K.OnBar(this)) yield break;
    P.turn = 0;
    P.eyes = "happy";
    P.a0 = P.a1 = 2.2f;
    yield return 0.6f;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.3f;
  }
  // knocks on the box: anybody in there?
  public IEnumerator Knock() {
    if (!K.OnBar(this)) yield break;
    P.turn = 34;
    P.ly = 1;
    P.lean = 8;
    yield return 0.5f;
    for (int i = 0; i < 3; i++) {
      P.hip = 1.9f;
      P.a1 = -0.6f;
      P.f1 = 1.6f;
      yield return 0.09f;
      P.a1 = 0.2f;
      P.f1 = 2;
      K.Puff(X + dir * 7 * u, Y, dir, s * 0.7f);
      yield return 0.12f;
    }
    P.hip = 3;
    P.a1 = P.f1 = 0;
    SayV("bar.knock");
    P.lean = 12;
    P.q = -0.05f;
    yield return 1.5f;
    P.lean = 0;
    P.q = 0;
    P.ly = 0;
    P.lx = 0;
    P.turn = 0;
    yield return 0.6f;
    if (Chance(0.5)) {
      SayV("bar.knock2");
      yield return 1.2f;
    }
  }
  // waits for Claude: drums on the edge with both paws
  public IEnumerator DrumBar() {
    if (!K.OnBar(this)) yield break;
    if (P.dangle < 0.5f) {
      int side;
      float x = K.BarSeat(this, false, out side);
      yield return Go(x, "walk");
      if (!K.OnBar(this)) yield break;
      yield return SitOnEnd(-side);
    }
    double t0 = Now, d = Rnd(4, 8), beat = Now;
    int n = 0;
    while (Now - t0 < d && K.OnBar(this)) {
      if (Now > beat) {
        n++;
        beat = Now + (n % 4 == 0 ? 0.42 : 0.17);
        if (n % 2 == 0) {
          P.a0 = -0.2f;
          P.a1 = 0.7f;
        } else {
          P.a1 = -0.2f;
          P.a0 = 0.7f;
        }
        q.v -= 0.4f;
      }
      P.ly = -0.7f;
      P.lx = 0.5f * Sin2((Now - t0) * 0.9);
      yield return null;
    }
    P.a0 = P.a1 = 0;
    P.ly = 0;
    if (K.working > 0 && Chance(0.4)) SayV("bar.wait");
    yield return 1;
  }
  // a menu opens on the box and he is in front of it: out of the way, at once
  public IEnumerator MakeRoom() {
    P.sit = P.dangle = P.loaf = 0;
    P.eyes = "big";
    q.v += 2;
    Hush();
    float x = K.FreeSpot(this);
    yield return 0.05f;
    if (!K.OnBar(this)) yield break;
    if (!float.IsNaN(x) && Math.Abs(x - X) < 260 * s) {
      if (Math.Abs(x - X) < 80 * s) yield return JumpTo(x, Y, 9 * s);
      else yield return Go(x, "run");
      if (!K.OnBar(this)) yield break;
      P.eyes = null;
      dir = -Math.Sign(x - X);
      yield return 0.5f;
      act.prio = 1;
      yield return Idle(1.5f);
      yield break;
    }
    int d = X - spanL < spanR - X ? -1 : 1;
    if ((d < 0 ? spanL : spanR) < mon.Min + 14 * u) d = 1;
    if ((d < 0 ? spanL : spanR) > mon.Max - 14 * u) d = -1;
    float edge = d < 0 ? spanL : spanR;
    if (Math.Abs(edge - X) > 30 * u) {
      yield return Go(edge, "dash");
      if (!K.OnBar(this)) yield break;
    }
    dir = d;
    P.turn = 55;
    P.hip = 1.5f;
    P.q = -0.15f;
    yield return 0.09f;
    if (!K.OnBar(this)) yield break;
    P.hip = 3;
    P.q = 0;
    P.a0 = P.a1 = 2;
    IntPtr was = winH;
    Leap(d * 170 * s, -210 * s);
    longFall = true;
    skipH = was;
    skipAt = K.tNow;
    while (surf == "air") {
      P.ly = 1;
      yield return null;
    }
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.2f;
    yield return StepAside();
  }
  // on the floor right in front of it: steps out to the side
  public IEnumerator StepAside() {
    RectangleF r;
    if (!K.InFront(this) || !K.BarSolid(this, out r)) yield break;
    float a = r.Left - 17 * u, b = r.Right + 17 * u;
    bool la = a > mon.Min, lb = b < mon.Max;
    if (!la && !lb) yield break;
    float x = !lb || la && X - a < b - X ? a : b;
    x += (x == a ? -1 : 1) * Rnd(0, 60) * s;
    if (Low3) yield return StandUp();
    yield return Go(x, Math.Abs(x - X) > 200 * s ? "trot" : "walk");
    P.turn = 0;
    yield return 0.3f;
  }
}

partial class PetBrain {
  // the top edge came up (or dropped) under him: sometimes he says something about it
  public void BarMoved(Buddy b, float rise) {
    b.Log("bar " + (rise > 0 ? "up " : "down ") + Math.Abs(rise).ToString("0"));
    if (Math.Abs(rise) < 9 * u || !Ready("barmoved", 420) || !Chance(0.5)) return;
    Used("barmoved");
    b.SayV(rise > 0 ? "bar.grows" : "bar.drops", 2);
  }
}
