// Clawd the desktop pet, the toy box: weight. Things fall, bounce, tip over, slide, roll, stack and lie still. They hang from the
// hand by the very point he took hold of, and fly on with the speed and spin they had when he let go.
//   TBody   one thing: a convex outline or a ball, turning round the middle of its weight. Screen pixels, seconds, radians
//           (clockwise on the screen, y points down)
//   TLedge  a window top: carries what comes from above, lets through what comes from below; things on it ride along when the
//           window is moved and tip over its ends
//   Posts   the Clawds as the things meet them: boxes that nobody pushes. What flies or rolls against one bounces off him, what lies
//           still is walked past (it is then behind him), until it has been clear of him once
//   TWorld  the steps: 1/360 of a second each, contacts solved one after the other a few times. Things that lie still sleep and
//           cost nothing until something touches them.
// Knows nothing about Clawds, monitors or pictures. Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

// win = the window it belongs to (the message box: the app's), low = the lower side of what it is the top of. Nothing
// in them: it only moves as a whole
class TLedge {
  public long id;
  public float x0, x1, y, vx, vy, low;
  public RectangleF win;
  public bool seen;
}

class TBody {
  public int id;
  public ToyDef d;
  public float k;
  public float x, y, a, vx, vy, w;
  public float im, ii, r;
  public int n;
  public float[] lx, ly, wx, wy;
  public float reach, drag;
  public bool flip;
  // the room it is in: +-1e9 = open there
  public float left = -1e9f, right = 1e9f, floor = 1e9f, top = -1e9f;
  // off: somebody has it, it is not in this world. glued: somebody sits in it up there, it goes where he goes. roll:
  // how far its wheels have turned, degrees
  public bool awake = true, off, held, wheels, post, glued;
  internal bool lifted;
  public float quiet, roll, restX, restY;
  public TBody restOn;
  public readonly List<TBody> pass = new List<TBody>();
  // what it lies on: 0 nothing, 1 the floor, 2 a thing, else a ledge
  public long on;
  public TBody onBody;
  public double tHit = -9;
  public float hitV;
  // the hand: where on it, where to, how strong
  public float gx, gy, tx, ty, jx, jy, pull;
  public readonly List<long> above = new List<long>();
  internal float bx, by, bw, lastY;
  public TBody(ToyDef d, float k) {
    this.d = d;
    Size(k);
  }
  // where its foot would be if it stood upright: the 0,0 of its model
  public float Foot { get { return y + d.cy * k; } }
  // the outline in screen pixels round the middle of its weight; weight and how hard it is to turn follow from it
  public void Size(float k0) {
    k = k0;
    r = d.round * k;
    wheels = d.n == "board" || d.n == "car";
    float m = Math.Max(0.05f, d.mass);
    im = 1 / m;
    drag = d.n == "kite" ? 1.6f : 0.05f / m;
    if (r > 0) {
      n = 0;
      reach = r;
      ii = 1 / (0.42f * m * r * r);
      return;
    }
    List<PointF> p = new List<PointF>();
    for (int i = 0; i + 1 < d.hull.Length; i += 2)
      p.Add(new PointF(d.hull[i] * (flip ? -k : k), (d.hull[i + 1] + d.cy) * k));
    p = Convex(p);
    n = p.Count;
    lx = new float[n];
    ly = new float[n];
    wx = new float[n];
    wy = new float[n];
    reach = 0;
    double area = 0, inr = 0;
    for (int i = 0; i < n; i++) {
      lx[i] = p[i].X;
      ly[i] = p[i].Y;
      reach = Math.Max(reach, (float)Math.Sqrt(lx[i] * lx[i] + ly[i] * ly[i]));
      PointF q = p[(i + 1) % n];
      double c = p[i].X * q.Y - p[i].Y * q.X;
      area += c / 2;
      inr += c / 12 * (p[i].X * p[i].X + p[i].X * q.X + q.X * q.X + p[i].Y * p[i].Y + p[i].Y * q.Y + q.Y * q.Y);
    }
    ii = (float)(area / (m * Math.Max(1, inr)));
    Turned();
  }
  // seen from its other side: the outline is turned round as well, and it stays on the floor
  public void Face(int f) {
    if (flip == f < 0) return;
    float l = Low;
    bool lies = on != 0 && !off && !held;
    flip = f < 0;
    Size(k);
    if (!lies) return;
    y += l - Low;
    Turned();
    Wake();
  }
  // the same place on the screen, but its other end is its head now: what lay on its back lies on its belly
  public void Over() {
    float l = Low;
    a = (float)Math.IEEERemainder(a + Math.PI, 2 * Math.PI);
    flip = !flip;
    Size(k);
    y += l - Low;
    Turned();
    Wake();
  }
  // corners in order, the inside on the right hand side (y down): so the outward side of an edge (ex, ey) is (ey, -ex)
  static List<PointF> Convex(List<PointF> p) {
    p.Sort(delegate(PointF a, PointF b) { return a.X != b.X ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y); });
    List<PointF> h = new List<PointF>();
    for (int s = 0; s < 2; s++) {
      int st = h.Count;
      for (int i = 0; i < p.Count; i++) {
        PointF c = s == 0 ? p[i] : p[p.Count - 1 - i];
        while (h.Count >= st + 2) {
          PointF a = h[h.Count - 2], b = h[h.Count - 1];
          if ((b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X) <= 0.01f) h.RemoveAt(h.Count - 1);
          else break;
        }
        h.Add(c);
      }
      h.RemoveAt(h.Count - 1);
    }
    return h;
  }
  public void Turned() {
    float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
    for (int i = 0; i < n; i++) {
      wx[i] = x + lx[i] * c - ly[i] * s;
      wy[i] = y + lx[i] * s + ly[i] * c;
    }
  }
  // a point on it, on the screen
  public PointF Out(float px, float py) {
    float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
    return new PointF(x + px * c - py * s, y + px * s + py * c);
  }
  // and back
  public PointF In(float px, float py) {
    float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
    px -= x;
    py -= y;
    return new PointF(px * c + py * s, -px * s + py * c);
  }
  public float Low {
    get {
      if (r > 0) return y + r;
      float m = -1e9f;
      for (int i = 0; i < n; i++) m = Math.Max(m, wy[i]);
      return m;
    }
  }
  public float High {
    get {
      if (r > 0) return y - r;
      float m = 1e9f;
      for (int i = 0; i < n; i++) m = Math.Min(m, wy[i]);
      return m;
    }
  }
  public float Lft {
    get {
      if (r > 0) return x - r;
      float m = 1e9f;
      for (int i = 0; i < n; i++) m = Math.Min(m, wx[i]);
      return m;
    }
  }
  public float Rgt {
    get {
      if (r > 0) return x + r;
      float m = -1e9f;
      for (int i = 0; i < n; i++) m = Math.Max(m, wx[i]);
      return m;
    }
  }
  public bool Upright { get { return Math.Cos(a) > 0.92; } }
  // degrees, -180..180
  public float Tilt { get { return (float)(Math.IEEERemainder(a, 2 * Math.PI) * 57.29578); } }
  public bool Slow { get { return vx * vx + vy * vy < 60 && Math.Abs(w) < 0.12f; } }
  public void Wake() {
    awake = true;
    quiet = 0;
  }
  // is the point on it (or at most "near" pixels beside it)?
  public bool Has(float px, float py, float near) {
    if (r > 0) return (px - x) * (px - x) + (py - y) * (py - y) <= (r + near) * (r + near);
    for (int i = 0; i < n; i++) {
      int j = (i + 1) % n;
      float ex = wx[j] - wx[i], ey = wy[j] - wy[i], l = (float)Math.Sqrt(ex * ex + ey * ey) + 1e-4f;
      if (((px - wx[i]) * ey - (py - wy[i]) * ex) / l > near) return false;
    }
    return true;
  }
  // the highest point of it over px, or +1e9 when it is not there: where something can stand on it
  public float TopAt(float px) {
    if (r > 0) {
      float q = r * r - (px - x) * (px - x);
      return q < 0 ? 1e9f : y - (float)Math.Sqrt(q);
    }
    float m = 1e9f;
    for (int i = 0; i < n; i++) {
      int j = (i + 1) % n;
      float u, v;
      if (!Cross(i, j, px, out u, out v)) continue;
      m = Math.Min(m, v);
    }
    return m;
  }
  public bool Cross(int i, int j, float px, out float u, out float v) {
    u = px;
    v = 0;
    float x0 = wx[i], x1 = wx[j];
    if (px < Math.Min(x0, x1) || px > Math.Max(x0, x1) || Math.Abs(x1 - x0) < 1e-4f) return false;
    v = wy[i] + (wy[j] - wy[i]) * (px - x0) / (x1 - x0);
    return true;
  }
}

class TWorld {
  class Con {
    public TBody a, b;
    public float nx, ny, px, py, pen, ax, ay, bx, by, mn, mt, jn, jt, jp, bounce, mu, sx, sy;
    public long key;
    public long with;
  }
  public readonly List<TBody> All = new List<TBody>(), Posts = new List<TBody>();
  public readonly List<TLedge> Ledges = new List<TLedge>();
  public float grav = 2700;
  public const float H = 1 / 360f;
  float left;
  // a thing hits something: it, the other or null, how fast, where, how much it is a landing (1) or a side (0)
  public Action<TBody, TBody, float, float, float, float> Bump;
  List<Con> cons = new List<Con>(), old = new List<Con>();
  readonly Stack<Con> pool = new Stack<Con>();
  public double t;
  public int steps;
  public bool Busy {
    get {
      foreach (TBody b in All) if (!b.off && (b.awake || b.held)) return true;
      return false;
    }
  }

  // nothing sleeps on in the air when what it lay on is gone, also when everything else is asleep
  void Lost() {
    foreach (TBody b in All)
      if (!b.awake && !b.off && b.restOn != null
          && (b.restOn.off || b.restOn.held || Math.Abs(b.x - b.restOn.x - b.restX) +
          Math.Abs(b.y - b.restOn.y - b.restY) > 1.5f)) {
        b.restOn = null;
        b.Wake();
      }
  }
  public void Step(float dt) {
    Lost();
    if (!Busy) {
      left = 0;
      t += dt;
      return;
    }
    left += Math.Min(dt, 0.1f);
    while (left >= H) {
      left -= H;
      Sub();
    }
  }
  public void Grab(TBody b, float px, float py, float pull) {
    PointF l = b.In(px, py);
    b.gx = l.X;
    b.gy = l.Y;
    b.tx = px;
    b.ty = py;
    b.jx = b.jy = 0;
    b.held = true;
    b.off = false;
    b.pull = pull;
    b.Wake();
    b.above.Clear();
  }
  public void Drop(TBody b) {
    b.held = false;
    b.Wake();
    b.above.Clear();
  }
  public void WakeAll() { foreach (TBody b in All) b.Wake(); }
  // The ledges of this moment; one that moved or went away wakes what lay on it.
  // Two ways of moving. The whole window is pulled about: that is a push, it has a speed, and things slide or tip
  // over. Or only the edge is somewhere else, because
  // the box has got a line more or somebody pulls at the window's frame: then it lifts or lowers what lies on it, and
  // everything on top of that, by just as much, and
  // nothing notices. Its ends may come and go under what lies there: only what loses a part of its hold wakes up
  public void SetLedges(List<TLedge> now, float dt) {
    foreach (TLedge m in now) {
      m.vx = m.vy = 0;
      TLedge o = null;
      foreach (TLedge l in Ledges)
        if (l.id == m.id && (o == null || Math.Abs(l.x0 - m.x0) < Math.Abs(o.x0 - m.x0))) o = l;
      if (o == null) foreach (TLedge l in Ledges) if (Grows(l, m)) o = l;
      if (o == null || dt <= 0) continue;
      PointF p = Pulled(o, m);
      m.vx = Cl(p.X / dt, 3000);
      m.vy = Cl(p.Y / dt, 3000);
    }
    foreach (TBody b in All) b.lifted = false;
    foreach (TLedge o in Ledges)
      foreach (TBody b in All) {
        bool on = b.on == o.id;
        if (b.off || b.held || !on && !b.above.Contains(o.id)) continue;
        TLedge m = Later(o, now, b.Lft, b.Rgt);
        if (m == null) {
          b.Wake();
          continue;
        }
        PointF p = Pulled(o, m);
        if (Math.Abs(p.X) > 0.4f || Math.Abs(p.Y) > 0.4f) b.Wake();
        if (!Grows(o, m)) continue;
        if (m.id != o.id) {
          b.above.Remove(o.id);
          if (!b.above.Contains(m.id)) b.above.Add(m.id);
          if (on) b.on = m.id;
        }
        if (b.glued) continue;
        float by = m.y - o.y - p.Y;
        if (on) {
          if (by != 0) Lift(b, by);
          if (Slips(b, o, m)) b.Wake();
        }
        // it was just coming down on it: the edge has not gone past it, it is under it
        else if (b.on == 0 && by < 0 && b.Low > m.y && b.Rgt > m.x0 && b.Lft < m.x1) Lift(b, m.y - b.Low);
      }
    Ledges.Clear();
    Ledges.AddRange(now);
  }
  // the same edge, only higher, lower, longer or shorter: the lower side of what it belongs to is where it was (or it has grown both ways)
  static bool Grows(TLedge o, TLedge m) {
    if (o.win.IsEmpty || m.win.IsEmpty || o.id >> 3 != m.id >> 3) return false;
    return Math.Abs(m.low - o.low - (Whole(o, m) ? m.win.Bottom - o.win.Bottom : 0)) <= 60 || m.y <= o.y + 1
        && m.low >= o.low - 1 || m.y >= o.y - 1 && m.low <= o.low + 1;
  }
  static bool Whole(TLedge o, TLedge m) {
    return Math.Abs(o.win.Width - m.win.Width) < 1 && Math.Abs(o.win.Height - m.win.Height) < 1;
  }
  static PointF Pulled(TLedge o, TLedge m) {
    return !Grows(o, m) ? new PointF(Math.Abs(m.x0 - o.x0) > 0.4f ? m.x0 - o.x0 : m.x1 - o.x1, m.y - o.y)
        : Whole(o, m) ? new PointF(m.win.X - o.win.X, m.win.Bottom - o.win.Bottom) : PointF.Empty;
  }
  // the piece of that edge which is under it now: something in front of the window may have cut it in two, and then they are counted anew
  static TLedge Later(TLedge o, List<TLedge> now, float a, float b) {
    TLedge best = null, same = null;
    float most = 0;
    foreach (TLedge l in now) {
      if (l.id == o.id && (same == null || Math.Abs(l.x0 - o.x0) < Math.Abs(same.x0 - o.x0))) same = l;
      if (!Grows(o, l)) continue;
      float w = Math.Min(b, l.x1) - Math.Max(a, l.x0);
      if (w > most) {
        most = w;
        best = l;
      }
    }
    return best ?? same;
  }
  // an end of the edge has gone past a corner it stands on
  static bool Slips(TBody b, TLedge o, TLedge m) {
    float a = b.x, z = b.x, low = b.Low;
    if (b.r <= 0) {
      a = 1e9f;
      z = -1e9f;
      for (int i = 0; i < b.n; i++)
        if (b.wy[i] > low - 1.5f) {
          a = Math.Min(a, b.wx[i]);
          z = Math.Max(z, b.wx[i]);
        }
    }
    return m.x0 > o.x0 + 0.01f && a < m.x0 || m.x1 < o.x1 - 0.01f && z > m.x1;
  }
  // up or down with everything that lies on it, asleep or not, without a speed
  public void Lift(TBody b, float by) {
    if (b.lifted) return;
    b.lifted = true;
    b.y += by;
    b.Turned();
    foreach (TBody o in All) if (!o.off && !o.held && o.on == 2 && o.onBody == b) Lift(o, by);
  }
  static float Cl(float v, float m) { return v < -m ? -m : v > m ? m : v; }

  void Sub() {
    Lost();
    t += H;
    steps++;
    foreach (TBody b in All) {
      if (b.off || !b.awake && !b.held) continue;
      b.vy += grav * H;
      float dr = Math.Max(0, 1 - b.drag * H);
      b.vx *= dr;
      b.vy *= dr;
      b.w *= 1 - 0.35f * H;
      if (b.d.n == "kite" && b.on == 0 && !b.held) {
        b.vx += (float)Math.Sin(t * 5 + b.id) * 900 * H;
        b.w += (float)Math.Cos(t * 5 + b.id) * 9 * H;
      }
      Hand(b);
      b.bx = b.by = b.bw = 0;
    }
    List<Con> sw = old;
    old = cons;
    cons = sw;
    cons.Clear();
    Find();
    foreach (Con c in old) pool.Push(c);
    old.Clear();
    // the floor has the last word
    for (int it = 0; it < 8; it++) {
      foreach (TBody b in All) if (b.held && !b.off) Pull(b);
      for (int i = cons.Count - 1; i >= 0; i--) Solve(cons[i]);
    }
    foreach (Con c in cons) c.jp = 0;
    for (int it = 0; it < 4; it++) for (int i = cons.Count - 1; i >= 0; i--) Part(cons[i]);
    foreach (TBody b in All) {
      if (b.off || !b.awake) continue;
      float sp = b.vx * b.vx + b.vy * b.vy;
      if (sp > 25e6f) {
        float q = 5000 / (float)Math.Sqrt(sp);
        b.vx *= q;
        b.vy *= q;
      }
      b.w = Cl(b.w, 60);
      b.x += (b.vx + b.bx) * H;
      b.y += (b.vy + b.by) * H;
      b.a += (b.w + b.bw) * H;
      b.Turned();
      Inside(b);
      if (float.IsNaN(b.x + b.y + b.a + b.vx + b.vy + b.w)) {
        b.x = (Math.Max(b.left, -9999) + Math.Min(b.right, 9999)) / 2;
        b.y = b.floor - b.reach;
        b.a = b.vx = b.vy = b.w = 0;
        b.Turned();
      }
    }
    Rest();
  }

  // whatever happens, it never lies deeper than a pixel in the floor or in a wall (from far outside it slides in quickly)
  public static void Inside(TBody b) {
    float dy = b.floor - b.Low + 1.2f, dx = 0, l = b.Lft - b.left + 1.2f, r = b.right - b.Rgt + 1.2f;
    if (dy > 0) dy = 0;
    if (b.left > -1e8f && l < 0) dx = -l;
    else if (b.right < 1e8f && r < 0) dx = r;
    dx = Cl(dx, 5);
    if (dx == 0 && dy == 0) return;
    b.x += dx;
    b.y += dy;
    b.Turned();
  }

  // ---------- who touches whom ----------
  // how fast the point px, py of a comes nearer to b (or to a wall that moves with sx, sy), and how far that is in one step
  static float Way(TBody a, TBody b, float nx, float ny, float px, float py, float sx, float sy) {
    float vx = a.vx - a.w * (py - a.y) - sx, vy = a.vy + a.w * (px - a.x) - sy;
    if (b != null) {
      vx -= b.vx - b.w * (py - b.y);
      vy -= b.vy + b.w * (px - b.x);
    }
    return Math.Max(0, -(vx * nx + vy * ny) * H);
  }
  static float Reach(TBody a, TBody b) {
    float vx = a.vx - b.vx, vy = a.vy - b.vy;
    return 0.3f + H * ((float)Math.Sqrt(vx * vx + vy * vy) + Math.Abs(a.w) * a.reach + Math.Abs(b.w) * b.reach);
  }
  void Add(TBody a, TBody b, float nx, float ny, float px, float py, float pen, float sx, float sy, long key,
      long with, float hop, float rub) {
    Con c = pool.Count > 0 ? pool.Pop() : new Con();
    c.a = a;
    c.b = b;
    c.nx = nx;
    c.ny = ny;
    c.px = px;
    c.py = py;
    c.pen = pen;
    c.sx = sx;
    c.sy = sy;
    c.key = key;
    c.with = with;
    c.ax = px - a.x;
    c.ay = py - a.y;
    float rn = c.ax * ny - c.ay * nx, rt = c.ax * nx + c.ay * ny, kn = Im(a) + rn * rn * Ii(a), kt = Im(a) +
        rt * rt * Ii(a);
    if (b != null) {
      c.bx = px - b.x;
      c.by = py - b.y;
      float sn = c.bx * ny - c.by * nx, st = c.bx * nx + c.by * ny;
      kn += Im(b) + sn * sn * Ii(b);
      kt += Im(b) + st * st * Ii(b);
    }
    c.mn = kn > 0 ? 1 / kn : 0;
    c.mt = kt > 0 ? 1 / kt : 0;
    c.jn = c.jt = c.jp = 0;
    c.mu = rub;
    c.bounce = 0;
    Con was = null;
    foreach (Con o in old)
      if (o.key == key && o.a == a && o.b == b) {
        was = o;
        break;
      }
    float vn = Vn(c);
    bool fresh = true;
    foreach (Con o in old)
      if (o.a == a && o.b == b && o.with == with) {
        fresh = false;
        break;
      }
    if (was != null) {
      float keep = was.bounce > 0 ? 0 : 0.95f;
      c.jn = was.jn * keep;
      c.jt = was.jt * keep;
      Push(c, c.nx * c.jn - c.ny * c.jt, c.ny * c.jn + c.nx * c.jt);
      c.bounce = was.bounce > 0 && vn < 0 ? was.bounce : 0;
    } else if (vn < -70) c.bounce = -vn * hop * Math.Min(1, (-vn - 40) / 160);
    if (fresh && vn < -60) {
      a.tHit = t;
      a.hitV = -vn;
      if (Bump != null) Bump(a, b, -vn, px, py, -ny);
      if (b != null) {
        b.tHit = t;
        b.hitV = -vn;
      }
    }
    cons.Add(c);
  }
  static float Im(TBody b) { return b.awake && !b.off ? b.im : 0; }
  static float Ii(TBody b) { return b.awake && !b.off ? b.ii : 0; }
  float Vn(Con c) {
    TBody a = c.a, b = c.b;
    float vx = a.vx - a.w * c.ay - c.sx, vy = a.vy + a.w * c.ax - c.sy;
    if (b != null) {
      vx -= b.vx - b.w * c.by;
      vy -= b.vy + b.w * c.bx;
    }
    return vx * c.nx + vy * c.ny;
  }
  void Push(Con c, float ix, float iy) {
    TBody a = c.a, b = c.b;
    if (a.awake) {
      a.vx += ix * a.im;
      a.vy += iy * a.im;
      a.w += (c.ax * iy - c.ay * ix) * a.ii;
    }
    if (b != null && b.awake) {
      b.vx -= ix * b.im;
      b.vy -= iy * b.im;
      b.w -= (c.bx * iy - c.by * ix) * b.ii;
    }
  }

  void Find() {
    foreach (TBody b in All) {
      if (b.off || !b.awake) continue;
      long was = b.on;
      b.on = 0;
      b.onBody = null;
      float hop = b.d.hop, rub = b.d.rub;
      if (b.wheels && Math.Cos(b.a) > 0.9) rub = 0.03f;
      Plane(b, 0, -1, b.floor, 1, hop, rub);
      if (b.left > -1e8f) Plane(b, 1, 0, b.left, 3, hop, b.d.rub * 0.6f);
      if (b.right < 1e8f) Plane(b, -1, 0, b.right, 4, hop, b.d.rub * 0.6f);
      if (b.top > -1e8f) Plane(b, 0, 1, b.top, 5, hop, 0.3f);
      if (b.held) {
        b.above.Clear();
        continue;
      }
      float low = b.Low;
      foreach (TLedge l in Ledges) {
        bool ab = b.above.Contains(l.id);
        if (!ab && low <= l.y + 2.5f) {
          b.above.Add(l.id);
          ab = true;
        } else if (ab && (b.y > l.y + (was == l.id ? 9 : 1) || low > l.y + 46)) {
          b.above.Remove(l.id);
          ab = false;
        }
        if (ab && low > l.y - 0.5f - Math.Max(0, (b.vy - l.vy) * H + Math.Abs(b.w) * b.reach * H) && b.Rgt > l.x0
            && b.Lft < l.x1)
          OnLedge(b, l, hop, rub);
      }
    }
    for (int i = 0; i < All.Count; i++)
      for (int j = i + 1; j < All.Count; j++) {
        TBody a = All[i], b = All[j];
        if (a.off || b.off || !a.awake && !b.awake) continue;
        float dx = a.x - b.x, dy = a.y - b.y, rr = a.reach + b.reach;
        if (dx * dx + dy * dy > rr * rr) continue;
        if (a.r > 0 && b.r > 0) Balls(a, b);
        else if (a.r > 0) BallPoly(a, b);
        else if (b.r > 0) BallPoly(b, a);
        else Polys(a, b);
      }
    foreach (TBody p in Posts)
      foreach (TBody b in All) {
        if (b.off || b.held || !b.awake || b.pass.Contains(p)) continue;
        float dx = b.x - p.x, dy = b.y - p.y, rr = b.reach + p.reach;
        if (dx * dx + dy * dy > rr * rr) continue;
        if (b.r > 0) BallPoly(b, p);
        else Polys(b, p);
      }
  }
  // how deep one is in the other (screen pixels), below 0: so far apart
  public static float Deep(TBody b, TBody p) {
    int f;
    if (b.r <= 0) return -Math.Max(Gap(b, p, out f), Gap(p, b, out f));
    float best = -1e9f;
    for (int i = 0; i < p.n; i++) {
      int j = (i + 1) % p.n;
      float ex = p.wx[j] - p.wx[i], ey = p.wy[j] - p.wy[i], q = (float)Math.Sqrt(ex * ex + ey * ey) + 1e-6f;
      best = Math.Max(best, ((b.x - p.wx[i]) * ey - (b.y - p.wy[i]) * ex) / q);
    }
    return b.r - best;
  }
  // a wall: everything on the side the arrow points to is free
  void Plane(TBody b, float nx, float ny, float at, long id, float hop, float rub) {
    if (b.r > 0) {
      float px = b.x - nx * b.r, py = b.y - ny * b.r, pen = nx != 0 ? (at - px) * nx : (at - py) * ny;
      if (pen > -0.3f || pen > -Way(b, null, nx, ny, px, py, 0, 0)) {
        Add(b, null, nx, ny, px, py, pen, 0, 0, id * 100, id, hop, rub);
        if (id == 1) b.on = 1;
      }
      return;
    }
    for (int i = 0; i < b.n; i++) {
      float pen = nx != 0 ? (at - b.wx[i]) * nx : (at - b.wy[i]) * ny;
      if (pen > -0.3f || pen > -Way(b, null, nx, ny, b.wx[i], b.wy[i], 0, 0)) {
        Add(b, null, nx, ny, b.wx[i], b.wy[i], pen, 0, 0, id * 100 + i, id, hop, rub);
        if (id == 1) b.on = 1;
      }
    }
  }
  void OnLedge(TBody b, TLedge l, float hop, float rub) {
    if (b.r > 0) {
      float cx = Math.Max(l.x0, Math.Min(l.x1, b.x)), dx = b.x - cx, dy = b.y - l.y, dd =
          (float)Math.Sqrt(dx * dx + dy * dy);
      if (dd < 0.01f || dy > 0 || dd > b.r + 0.3f && dd - b.r > Way(b, null, dx / dd, dy / dd, cx, l.y, l.vx, l.vy))
        return;
      Add(b, null, dx / dd, dy / dd, cx, l.y, b.r - dd, l.vx, l.vy, l.id * 100, l.id, hop, rub);
      b.on = l.id;
      return;
    }
    for (int i = 0; i < b.n; i++)
      if (b.wx[i] >= l.x0 && b.wx[i] <= l.x1 && (b.wy[i] > l.y - 0.3f
          || l.y - b.wy[i] < Way(b, null, 0, -1, b.wx[i], b.wy[i], l.vx, l.vy))) {
        Add(b, null, 0, -1, b.wx[i], b.wy[i], Math.Min(12, b.wy[i] - l.y), l.vx, l.vy, l.id * 100 + i, l.id, hop,
            rub);
        b.on = l.id;
      }
    for (int e = 0; e < 2; e++) {
      float cx = e == 0 ? l.x0 : l.x1, best = -1e9f, nx = 0, ny = -1;
      for (int i = 0; i < b.n; i++) {
        int j = (i + 1) % b.n;
        float u, v;
        if (!b.Cross(i, j, cx, out u, out v) || v < best) continue;
        best = v;
        float ex = b.wx[j] - b.wx[i], ey = b.wy[j] - b.wy[i], q = (float)Math.Sqrt(ex * ex + ey * ey);
        nx = -ey / q;
        ny = ex / q;
        if (ny > 0) {
          nx = -nx;
          ny = -ny;
        }
      }
      if (best > l.y - 0.3f && b.TopAt(cx) < l.y) {
        if (ny > -0.35f) {
          nx = e == 0 ? -0.94f : 0.94f;
          ny = -0.34f;
        }
        Add(b, null, nx, ny, cx, best, Math.Min(12, (best - l.y) * -ny), l.vx, l.vy, l.id * 100 + 50 + e, l.id, hop,
            rub);
        b.on = l.id;
      }
    }
  }
  // the arrow points from b to a
  void Pair(TBody a, TBody b, float nx, float ny, float px, float py, float pen, int key) {
    // he comes down on something that lies there: he lands in front of it and does not press it into the floor
    if (pen < -0.3f && -pen > Way(a, b, nx, ny, px, py, 0, 0)) return;
    if (b.post && ny > 0.5f && a.on != 0 && a.on != 2) {
      a.pass.Add(b);
      return;
    }
    // also when what it lies on drives away under it
    float v = 0;
    if (a.awake != b.awake && !a.post && !b.post) {
      TBody s = a.awake ? b : a, m = a.awake ? a : b;
      v = (m.vx - m.w * (py - m.y)) * (m == a ? -nx : nx) + (m.vy + m.w * (px - m.x)) * (m == a ? -ny : ny);
      bool top = s == a ? ny < -0.5f : ny > 0.5f;
      float along = (m.vy + m.w * (px - m.x)) * nx - (m.vx - m.w * (py - m.y)) * ny;
      if (v > 26 || m.held || pen > 2.5f || top && Math.Abs(along) > 10) s.Wake();
    }
    float rub = (float)Math.Sqrt(a.d.rub * b.d.rub);
    if (a.wheels && a.Upright && ny < -0.7f || b.wheels && b.Upright && ny > 0.7f) rub = 0.02f;
    Add(a, b, nx, ny, px, py, pen, 0, 0, 100000 + b.id * 1000L + key, 100000 + b.id,
        Math.Max(a.d.hop, b.d.hop) * 0.8f, rub);
    if (ny < -0.5f) {
      if (a.on == 0) {
        a.on = 2;
        a.onBody = b;
      }
    } else if (ny > 0.5f) {
      if (b.on == 0) {
        b.on = 2;
        b.onBody = a;
      }
    }
  }
  void Balls(TBody a, TBody b) {
    float dx = a.x - b.x, dy = a.y - b.y, l = (float)Math.Sqrt(dx * dx + dy * dy);
    if (l > a.r + b.r + Reach(a, b)) return;
    if (l < 0.01f) {
      dx = 0;
      dy = -1;
      l = 1;
    }
    Pair(a, b, dx / l, dy / l, b.x + dx / l * b.r, b.y + dy / l * b.r, a.r + b.r - l, 0);
  }
  // a = the ball
  void BallPoly(TBody a, TBody b) {
    float best = -1e9f, nx = 0, ny = -1, far = a.r + Reach(a, b);
    int bi = 0;
    for (int i = 0; i < b.n; i++) {
      int j = (i + 1) % b.n;
      float ex = b.wx[j] - b.wx[i], ey = b.wy[j] - b.wy[i], q = (float)Math.Sqrt(ex * ex + ey * ey) + 1e-6f, s =
          ((a.x - b.wx[i]) * ey - (a.y - b.wy[i]) * ex) / q;
      if (s > far) return;
      if (s > best) {
        best = s;
        bi = i;
        nx = ey / q;
        ny = -ex / q;
      }
    }
    int bj = (bi + 1) % b.n;
    float fx = b.wx[bj] - b.wx[bi], fy = b.wy[bj] - b.wy[bi], u =
        ((a.x - b.wx[bi]) * fx + (a.y - b.wy[bi]) * fy) / (fx * fx + fy * fy + 1e-6f);
    if (best > 0 && (u < 0 || u > 1)) {
      float cx = u < 0 ? b.wx[bi] : b.wx[bj], cy = u < 0 ? b.wy[bi] : b.wy[bj], dx = a.x - cx, dy = a.y - cy, l =
          (float)Math.Sqrt(dx * dx + dy * dy);
      if (l > far || l < 0.01f) return;
      Pair(a, b, dx / l, dy / l, cx, cy, a.r - l, 1);
      return;
    }
    Pair(a, b, nx, ny, a.x - nx * a.r, a.y - ny * a.r, a.r - best, 0);
  }
  // the side of a that b is farthest away from
  static float Gap(TBody a, TBody b, out int face) {
    float best = -1e9f;
    face = 0;
    for (int i = 0; i < a.n; i++) {
      int j = (i + 1) % a.n;
      float ex = a.wx[j] - a.wx[i], ey = a.wy[j] - a.wy[i], q = (float)Math.Sqrt(ex * ex + ey * ey) + 1e-6f, nx =
          ey / q, ny = -ex / q, m = 1e9f;
      for (int c = 0; c < b.n; c++) m = Math.Min(m, (b.wx[c] - a.wx[i]) * nx + (b.wy[c] - a.wy[i]) * ny);
      if (m > best) {
        best = m;
        face = i;
      }
    }
    return best;
  }
  void Polys(TBody a, TBody b) {
    int fa, fb;
    float far = Reach(a, b), ga = Gap(a, b, out fa);
    if (ga > far) return;
    float gb = Gap(b, a, out fb);
    if (gb > far) return;
    bool flip = gb > ga + 0.25f;
    TBody r = flip ? b : a, o = flip ? a : b;
    int f = flip ? fb : fa, g = (f + 1) % r.n;
    float ex = r.wx[g] - r.wx[f], ey = r.wy[g] - r.wy[f], q = (float)Math.Sqrt(ex * ex + ey * ey) + 1e-6f;
    ex /= q;
    ey /= q;
    float nx = ey, ny = -ex;
    int inc = 0;
    float md = 1e9f;
    for (int i = 0; i < o.n; i++) {
      int j = (i + 1) % o.n;
      float hx = o.wx[j] - o.wx[i], hy = o.wy[j] - o.wy[i], h = (float)Math.Sqrt(hx * hx + hy * hy) + 1e-6f, d =
          (hy * nx - hx * ny) / h;
      if (d < md) {
        md = d;
        inc = i;
      }
    }
    int in2 = (inc + 1) % o.n;
    float x0 = o.wx[inc], y0 = o.wy[inc], x1 = o.wx[in2], y1 = o.wy[in2], s0 = (x0 - r.wx[f]) * ex +
        (y0 - r.wy[f]) * ey, s1 = (x1 - r.wx[f]) * ex + (y1 - r.wy[f]) * ey;
    for (int c = 0; c < 2; c++) {
      float s = c == 0 ? s0 : s1, x = c == 0 ? x0 : x1, y = c == 0 ? y0 : y1, lim = s < 0 ? 0 : s > q ? q : s;
      if (lim != s) {
        if (Math.Abs(s1 - s0) < 1e-4f) continue;
        float m = (lim - s0) / (s1 - s0);
        if (m < 0 || m > 1) continue;
        x = x0 + (x1 - x0) * m;
        y = y0 + (y1 - y0) * m;
      }
      float dep = (x - r.wx[f]) * nx + (y - r.wy[f]) * ny;
      if (dep > far) continue;
      if (flip) Pair(a, b, nx, ny, x, y, -dep, 10 + c);
      else Pair(a, b, -nx, -ny, x, y, -dep, 20 + c);
    }
  }

  // ---------- pushing back ----------
  void Solve(Con c) {
    float vn = Vn(c), j = (-vn + c.bounce) * c.mn, was = c.jn;
    if (c.pen < 0 && c.bounce == 0) j += c.pen / H * c.mn;
    c.jn = Math.Max(0, was + j);
    j = c.jn - was;
    Push(c, c.nx * j, c.ny * j);
    TBody a = c.a, b = c.b;
    float vx = a.vx - a.w * c.ay - c.sx, vy = a.vy + a.w * c.ax - c.sy;
    if (b != null) {
      vx -= b.vx - b.w * c.by;
      vy -= b.vy + b.w * c.bx;
    }
    float vt = -vx * c.ny + vy * c.nx, m = c.mu * c.jn, w = c.jt;
    c.jt = Math.Max(-m, Math.Min(m, w - vt * c.mt));
    w = c.jt - w;
    Push(c, -c.ny * w, c.nx * w);
  }
  // what sank in comes out again, without giving it speed
  void Part(Con c) {
    bool hit = c.pen < -0.3f && c.bounce > 0;
    if (c.pen < 0.35f && !hit) return;
    TBody a = c.a, b = c.b;
    float ia = Im(a), ja = Ii(a), ib = b == null ? 0 : Im(b), jb = b == null ? 0 : Ii(b);
    // what lies on the ground is not pressed into it: the upper one gives way
    if (b != null && !hit && Math.Abs(c.ny) > 0.5f) {
      TBody lo = a.y > b.y ? a : b;
      if (lo.on != 0) {
        if (lo == a) ia = ja = 0;
        else ib = jb = 0;
      }
    }
    float rn = c.ax * c.ny - c.ay * c.nx, kn = ia + rn * rn * ja, vx = a.bx - a.bw * c.ay, vy = a.by + a.bw * c.ax;
    if (b != null) {
      float sn = c.bx * c.ny - c.by * c.nx;
      kn += ib + sn * sn * jb;
      vx -= b.bx - b.bw * c.by;
      vy -= b.by + b.bw * c.bx;
    }
    if (kn <= 0) return;
    // hit: it flies the last bit up to the touch
    float want = hit ? c.pen / H - Vn(c) : Math.Min(300, 0.18f / H * (c.pen - 0.35f)), j =
        (want - vx * c.nx - vy * c.ny) / kn, was = c.jp;
    c.jp = hit ? was + j : Math.Max(0, was + j);
    j = c.jp - was;
    float ix = c.nx * j, iy = c.ny * j;
    a.bx += ix * ia;
    a.by += iy * ia;
    a.bw += (c.ax * iy - c.ay * ix) * ja;
    if (b != null) {
      b.bx -= ix * ib;
      b.by -= iy * ib;
      b.bw -= (c.bx * iy - c.by * ix) * jb;
    }
  }

  // ---------- the hand: a short, strong rubber band from the point he holds to the mouse ----------
  void Hand(TBody b) {
    if (!b.held) return;
    b.w *= 1 - 2.2f * H;
    PointF p = b.Out(b.gx, b.gy);
    b.vx += b.jx * b.im;
    b.vy += b.jy * b.im;
    b.w += ((p.X - b.x) * b.jy - (p.Y - b.y) * b.jx) * b.ii;
  }
  void Pull(TBody b) {
    PointF p = b.Out(b.gx, b.gy);
    float rx = p.X - b.x, ry = p.Y - b.y, om = 62, h = H, soft = 1 / (h * om * om / b.im * (h + 2 * 0.9f / om)),
        beta = h * om * om / b.im * soft;
    float k11 = b.im + ry * ry * b.ii + soft, k12 = -rx * ry * b.ii, k22 = b.im + rx * rx * b.ii + soft, det =
        k11 * k22 - k12 * k12;
    if (Math.Abs(det) < 1e-12f) return;
    float cx = b.vx - b.w * ry + beta * (p.X - b.tx) + soft * b.jx, cy = b.vy + b.w * rx + beta * (p.Y - b.ty) +
        soft * b.jy, ix = -(k22 * cx - k12 * cy) / det, iy = -(k11 * cy - k12 * cx) / det;
    float nx = b.jx + ix, ny = b.jy + iy, m = (float)Math.Sqrt(nx * nx + ny * ny), max = b.pull * grav / b.im * H;
    if (m > max) {
      nx *= max / m;
      ny *= max / m;
    }
    ix = nx - b.jx;
    iy = ny - b.jy;
    b.jx = nx;
    b.jy = ny;
    b.vx += ix * b.im;
    b.vy += iy * b.im;
    b.w += (rx * iy - ry * ix) * b.ii;
  }

  // what touches it at this moment, for the tests
  public string Touch(TBody b) {
    string s = "";
    System.Globalization.CultureInfo I = System.Globalization.CultureInfo.InvariantCulture;
    foreach (Con c in cons)
      if (c.a == b || c.b == b) {
        TBody o = c.a == b ? c.b : c.a;
        s += " [" + (o == null ? "" + c.with : (o.d.n + (o.awake ? "" : "(asleep)"))) + " n " +
            (c.a == b ? c.nx : -c.nx).ToString("0.00", I) + "," + (c.a == b ? c.ny : -c.ny).ToString("0.00", I) +
            " in " + c.pen.ToString("0.0", I) + " j " + c.jn.ToString("0", I) + " b " + c.bounce.ToString("0", I) +
            "]";
      }
    return s;
  }

  // ---------- lying still ----------
  void Rest() {
    foreach (TBody b in All) {
      if (b.off || !b.awake || b.held) continue;
      if (b.r > 0 && b.on != 0) {
        b.w *= 1 - 0.55f * H;
        float s = 29f * b.k * H;
        b.vx = Math.Abs(b.vx) < s ? 0 : b.vx - Math.Sign(b.vx) * s;
      }
      if (b.wheels && b.on != 0 && Math.Cos(b.a) > 0.9) {
        b.roll += b.vx / (b.k * 1.55f) * 57.3f * H;
        float s = 13.2f * b.k * H;
        b.vx = Math.Abs(b.vx) < s ? 0 : b.vx - Math.Sign(b.vx) * s;
      }
      if (b.Slow && b.on != 0) b.quiet += H;
      else b.quiet = 0;
    }
    foreach (TBody b in All)
      if (b.awake && !b.off && !b.held && b.quiet > 0.35f) {
        bool calm = true;
        foreach (Con c in cons)
          if (c.a == b && c.b != null && c.b.awake && c.b.quiet < 0.2f || c.b == b && c.a.awake && c.a.quiet < 0.2f) {
            calm = false;
            break;
          }
        if (calm) {
          b.awake = false;
          b.vx = b.vy = b.w = 0;
          b.restOn = b.onBody;
          if (b.onBody != null) {
            b.restX = b.x - b.onBody.x;
            b.restY = b.y - b.onBody.y;
          }
        }
      }
  }
}
