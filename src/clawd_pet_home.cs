// Clawd the desktop pet: the small home at the bottom of the screen (a box on day 1, then a hut, a cottage, a house), the
// plant, the shelf with its treasures, loose things lying about (Toys), timers, and the little panel you get with a right
// click. Drawn with the same paint box as Clawd (clawd_pet_draw.cs).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;

// something lying, rolling or flying about: x, y = the point it stands on
class Toy {
  public int by;
  public float u, s;
  public int e = 1;
  public Mon mon;
  public int slot;
  public string kind;
  public float x, y, vx, vy, rot, size = 3, shake, a = 0;
  public int stage, dir = 1;
  public bool rest;
  public double t0;
  public float life = 10;
  public int seed;
  // a ball: who has his foot on it, whom it has hit, who sees it coming and what he will do (clawd_pet_kick.cs)
  public float yaw = float.NaN;
  public double yawAt;
  public Buddy at, hit;
  public double atTill;
  public int meet;
  public string plan;
  // painted and moved by whoever made it (clawd_pet_stage.cs); box = its size around x, y; front = in front of the Clawds
  public Action<Graphics, Toy> paint;
  public Action<Toy, float> step;
  public RectangleF box;
  public bool front;
  public int lit, star;
  public RectangleF Bounds(float u) {
    if (paint != null) {
      RectangleF z = box;
      z.Offset(x, y);
      return z;
    }
    float w = 8 * u, up = 12 * u, dn = 3 * u;
    if (kind.StartsWith("art:")) {
      Pic p = Art.Get(kind.Substring(4));
      if (p != null)
        return new RectangleF(x - (Math.Max(p.ax, p.w - p.ax) + 3) * e, y - (p.ay + 3) * e,
            (Math.Max(p.ax, p.w - p.ax) + 3) * 2 * e, (p.h + 6) * e);
    }
    switch (kind) {
      case "ball":
      case "snowball":
      case "snowb":
        w = (size + 2.5f) * u;
        up = (size * 2 + 3) * u;
        break;
      case "snowman":
        w = 15 * u;
        up = 26 * u;
        break;
      case "ducks":
        w = 46 * u;
        up = 18 * u;
        break;
      case "snail":
        w = 14 * u;
        up = 14 * u;
        break;
      case "present":
        w = 9 * u;
        up = 14 * u;
        break;
      case "plane":
        w = 13 * u;
        up = 14 * u;
        dn = 10 * u;
        break;
      case "balloon":
        w = 12 * u;
        up = 24 * u;
        break;
      case "ufo":
        w = 22 * u;
        up = 18 * u;
        dn = Math.Max(4 * u, a + 4 * u);
        break;
      case "sleigh":
        w = 62 * u;
        up = 24 * u;
        dn = 16 * u;
        break;
      case "arrow":
        w = 16 * u;
        up = 16 * u;
        dn = 16 * u;
        break;
      case "star":
        w = 30 * u;
        up = 30 * u;
        dn = 8 * u;
        break;
      case "chute":
        w = 20 * u;
        up = 36 * u;
        break;
    }
    return new RectangleF(x - w, y - up, w * 2, up + dn);
  }
}

partial class PetBrain {
  // ================= loose things =================
  public readonly List<Toy> toys = new List<Toy>();
  public Toy AddToy(string kind, float x, float y) {
    Toy t = new Toy();
    t.by = duo != null && !Box.Far(cb) ? 0 : cb.who;
    t.mon = cb.mon;
    t.u = cb.GoalU;
    t.s = t.u / 3;
    t.e = cb.GoalE;
    t.kind = kind;
    t.x = x;
    t.y = y;
    t.t0 = tNow;
    t.seed = rnd.Next(1000);
    while (toys.Count > 9) toys.RemoveAt(0);
    for (int s0 = 0; s0 < 12; s0++) {
      bool used = false;
      foreach (Toy o in toys) if (o.slot == s0) used = true;
      if (!used) {
        t.slot = s0;
        break;
      }
    }
    toys.Add(t);
    return t;
  }
  void ToyStep(double t, float dt) {
    for (int i = toys.Count - 1; i >= 0; i--) {
      Toy y = toys[i];
      int fx0 = fx.Count;
      cb = y.by == 2 ? B : A;
      float u = y.u, s = y.s, groundY = y.mon.ground, lo = y.mon.work.Left + 4 * u, hi = y.mon.work.Right - 4 * u;
      Rectangle scr = y.mon.scr;
      if (t - y.t0 > y.life) {
        toys.RemoveAt(i);
        continue;
      }
      y.shake = Math.Max(0, y.shake - dt * 1.5f);
      if (y.step != null) {
        y.step(y, dt);
        continue;
      }
      switch (y.kind) {
        case "ball":
          {
            if (!y.rest) {
              y.vy += 1000 * s * dt;
              y.x += y.vx * dt;
              y.y += y.vy * dt;
              if (y.y > groundY) {
                y.y = groundY;
                if (y.vy > 60 * s) {
                  y.vy *= -0.62f;
                  Puff(y.x, groundY, y.vx > 0 ? -1 : 1, s);
                } else {
                  y.vy = 0;
                  y.rest = true;
                }
                y.vx *= 0.86f;
              }
            } else {
              y.x += y.vx * dt;
              y.vx *= Math.Max(0, 1 - 0.75f * dt);
              if (Math.Abs(y.vx) < 3 * s) y.vx = 0;
              if (y.vy < 0) y.rest = false;
            }
            if (y.x < lo + y.size * u) {
              y.x = lo + y.size * u;
              y.vx = Math.Abs(y.vx) * 0.7f;
            }
            if (y.x > hi - y.size * u) {
              y.x = hi - y.size * u;
              y.vx = -Math.Abs(y.vx) * 0.7f;
            }
            y.rot += y.vx * dt / (y.size * u) * 57.3f;
            BallMeets(y, t, dt);
            break;
          }
        case "snowb":
          y.vy += 1000 * s * dt;
          y.x += y.vx * dt;
          y.y += y.vy * dt;
          if (y.y > groundY) {
            Splat(y.x, groundY);
            toys.RemoveAt(i);
          }
          break;
        // a real little glider: it swoops when it is fast and stalls when it is slow
        case "plane":
          {
            if (y.rest) break;
            float vt = 175 * s, g = 230 * s, v = Math.Max(20 * s, (float)Math.Sqrt(y.vx * y.vx + y.vy * y.vy)), th =
                (float)Math.Atan2(-y.vy, Math.Abs(y.vx));
            int d = y.vx >= 0 ? 1 : -1;
            if (y.stage == 0) {
              y.stage = 1;
              y.dir = d;
            }
            v += (-g * (float)Math.Sin(th) - 0.24f * v * v / vt) * dt;
            th += (g / (vt * vt) * v - g * (float)Math.Cos(th) / Math.Max(40 * s, v)) * dt;
            if (v < 20 * s) v = 20 * s;
            y.vx = y.dir * v * (float)Math.Cos(th);
            y.vy = -v * (float)Math.Sin(th);
            y.x += y.vx * dt;
            y.y += y.vy * dt;
            y.rot = -th * 57.3f * y.dir;
            if (y.x < lo || y.x > hi) {
              y.dir = -y.dir;
              y.vx = -y.vx;
              y.x = Cl(y.x, lo, hi);
            }
            if (y.y < scr.Top + 20) {
              y.y = scr.Top + 20;
              y.vy = 30 * s;
            }
            if (y.y > groundY - 2 * u) {
              y.y = groundY - 1.4f * u;
              if (Math.Abs(y.vx) > 40 * s && y.vy > 0) { Puff(y.x, groundY, -y.dir, s); }
              y.vx *= 0.3f;
              y.rest = true;
              y.rot = 0;
            }
            break;
          }
        case "bug":
          y.x += y.vx * dt;
          y.vx *= Math.Max(0, 1 - 1.5f * dt);
          if (Math.Abs(y.vx) < 14 * s) {
            y.vx = 0;
            if (Chance(dt * 0.9)) y.vx = (Chance(0.5) ? -1 : 1) * Rnd(40, 90) * s;
          }
          if (y.vx != 0) y.dir = Math.Sign(y.vx);
          if (y.x < lo + 20 || y.x > hi - 20) {
            y.vx = -y.vx;
            y.x = Cl(y.x, lo + 20, hi - 20);
          }
          y.y = groundY;
          break;
        case "present":
        case "glint":
          break;
        case "balloon":
          y.vy += y.a * dt;
          y.x += y.vx * dt;
          y.y += y.vy * dt;
          break;
        // a pixel picture that drifts along (a = pull downwards)
        default:
          if (y.kind.StartsWith("art:")) {
            y.vy += y.a * dt;
            y.x += y.vx * dt;
            y.y += y.vy * dt;
          }
          break;
        case "chute":
          y.vy = 62 * s;
          y.y = Math.Min(groundY, y.y + y.vy * dt);
          y.rot = 9 * (float)Math.Sin((t - y.t0) * 2.1);
          y.x += (float)Math.Cos((t - y.t0) * 2.1) * 12 * s * dt;
          break;
      }
      // its dust belongs to the thing, not to a Clawd who may be far away
      for (int n = fx0; n < fx.Count; n++) {
        PFx f = fx[n];
        f.own = PUFF + 12 + y.slot % 14;
        f.mon = y.mon;
        f.px = y.e;
        f.z = y.s;
      }
    }
    cb = A;
  }
  // a game is over or was cut off: what was still flying or rolling is gone a moment later, nothing plays on by itself
  public void LeaveToys(int who) {
    foreach (Toy y in toys)
      if (y.by == who) {
        float age = (float)(tNow - y.t0);
        switch (y.kind) {
          case "ball":
          case "snowb":
          case "glint":
          case "bug":
          case "present":
            y.life = Math.Min(y.life, age + 1.6f);
            break;
          case "snowball":
            y.life = Math.Min(y.life, age + 12);
            break;
          case "snowman":
            if (y.stage < 4) y.life = Math.Min(y.life, age + 12);
            break;
        }
      }
  }
  public void Splat(float x, float y) {
    for (int i = 0; i < 9; i++) {
      double a = -Math.PI * rnd.NextDouble();
      PFx f = Fx("crumb", x, y - 1);
      f.vx = (float)Math.Cos(a) * Rnd(40, 150) * s;
      f.vy = (float)Math.Sin(a) * Rnd(40, 150) * s;
      f.g = 600 * s;
      f.life = Rnd(0.35, 0.7);
      f.size = Rnd(1, 2.2);
      f.col = Ink.H(i % 3 == 0 ? "#D9E6FF" : "#FFFFFF");
      f.floor = groundY - 1;
    }
    PFx p = Fx("puff", x, y);
    p.life = 0.35f;
    p.size = 0.9f;
  }

  // a solid thing (clawd_pet_things2.cs) at its place, on the same pixel size as he has. 0,0,0 = the point it stands on; turn 90 = as modelled
  readonly Dictionary<int, Sheet> solids = new Dictionary<int, Sheet>();
  // the dark spot under it, one row of his pixels: the higher it is, the smaller
  static void Floor1(Graphics g, Toy t, float half) {
    float h = t.mon.ground - t.y;
    int e = t.e, w = (int)Math.Round(half * t.u * Math.Max(0.35f, 1 - h / (110 * t.u)) / e);
    int x = (int)Math.Round(t.x);
    g.SmoothingMode = SmoothingMode.None;
    g.FillRectangle(Ink.B(Color.FromArgb(h > 2 * e ? 60 : 85, 0, 0, 0)), x - w * e, (int)t.mon.ground - e, 2 * w * e,
        e);
    g.SmoothingMode = SmoothingMode.AntiAlias;
  }
  static void Floor1(Graphics g, Toy t, float half, float dx) {
    float x = t.x;
    t.x = (float)Math.Round(x) + (float)Math.Round(dx / t.e) * t.e;
    Floor1(g, t, half);
    t.x = x;
  }
  // the way it looks: it turns round in a moment, past us, instead of jumping over to the other side. off = how far its nose comes towards us
  float Turned(Toy t, float off) {
    float want = t.dir * (90 - off);
    if (float.IsNaN(t.yaw) || tNow - t.yawAt > 0.5) t.yaw = want;
    else {
      float d = want - t.yaw, m = (float)(tNow - t.yawAt) * 560;
      t.yaw += Math.Max(-m, Math.Min(m, d));
    }
    t.yawAt = tNow;
    return t.yaw;
  }
  // yaw 90 = as modelled, 0 = towards us; pitch = how far we look down on it; tilt = clockwise; grow = 1, or less while it comes and goes
  void Solid(Graphics g, Toy t, float yaw, float pitch, float tilt, float grow, Action model) {
    Sheet p;
    if (!solids.TryGetValue(t.slot, out p)) solids[t.slot] = p = new Sheet();
    Things.t = (float)(tNow % 1000);
    Things.swing = Things.twist = Things.lee = 0;
    Things.home = A;
    Things.up = 0.5f;
    Things.fore = 0;
    Things.flip = 1;
    Things.tip = 1;
    Kit.Begin(t.u / t.e * Buddy.GU, (float)Math.Round(yaw), pitch, (float)Math.Round(tilt / 2) * 2, 0, 0, 1e9f);
    if (grow != 1) Kit.Grow(Math.Max(0.02f, grow));
    model();
    Kit.Out(p, null);
    float X = (float)Math.Round(t.x), Y = (float)Math.Round(t.y);
    SmoothingMode m = g.SmoothingMode;
    p.Shade(g, X, Y, t.e);
    p.Show(g, X, Y, t.e);
    g.SmoothingMode = m;
  }
  // every loose thing is a small solid model on the same pixel size as the two of them (clawd_pet_things2.cs)
  void DrawToy(Graphics g, Toy t) {
    if (t.paint != null) {
      GraphicsState s0 = g.Save();
      t.paint(g, t);
      g.Restore(s0);
      return;
    }
    const float U = 1 / Buddy.GU;
    float u = t.u, a = u / t.e;
    double e0 = tNow - t.t0;
    float e = (float)e0, k = Math.Min(1, (float)(t.life - e0) / 0.25f);
    if (k <= 0.01f) return;
    if (t.dir == 0) t.dir = 1;
    GraphicsState st = g.Save();
    g.SmoothingMode = SmoothingMode.None;
    g.PixelOffsetMode = PixelOffsetMode.Half;
    if (t.kind == "art:hook" || t.kind == "art:ladder") {
      if (k == 1 || (int)(e * 24) % 2 != 0) {
        float x0 = t.x;
        if (t.shake > 0) t.x += (float)Math.Round(Math.Sin(tNow * 50) * 2 * t.shake) * t.e;
        if (t.kind == "art:hook")
          Solid(g, t, 72, 10, 0, 1, delegate { Things.Hook(); });
        else
          Solid(g, t, 90, 6, 0, 1, delegate { Things.Ladder(); });
        t.x = x0;
      }
      g.Restore(st);
      return;
    }
    if (t.kind.StartsWith("art:")) {
      if (k < 1 && (int)(e * 24) % 2 == 0) {
        g.Restore(st);
        return;
      }
      Ink.Art1(g, t.kind.Substring(4), (float)Math.Round(t.x) +
          (t.shake > 0 ? (float)Math.Round(Math.Sin(tNow * 50) * 2 * t.shake) * t.e : 0), (float)Math.Round(t.y),
          t.e, t.dir < 0);
      g.Restore(st);
      return;
    }
    switch (t.kind) {
      case "ball":
        Floor1(g, t, t.size * 1.5f);
        Solid(g, t, 90, 0, 0, 1, delegate { Things.Football(t.size * U * k, t.rot); });
        break;
      case "glint":
        Floor1(g, t, 2.4f);
        Solid(g, t, 60, 14, 0, 1, delegate { Things.Glint(e); });
        break;
      case "present":
        Floor1(g, t, 6.4f);
        Solid(g, t, 62, 16, t.shake > 0 ? (float)Math.Sin(tNow * 60) * 7 * t.shake : 0, Math.Min(1, e * 6) * k,
            delegate {
              Kit.Move(0, -1.9f, 0);
              Things.Present(0, t.shake > 0 ? 0.5f * Math.Abs((float)Math.Sin(tNow * 47)) : 0, 1.2f);
            });
        break;
      case "snowb":
        Solid(g, t, 90, 0, 0, 1, delegate { Things.Snowball(1.9f * U, e * 420); });
        break;
      case "snowball":
        Floor1(g, t, t.size * 1.15f);
        Solid(g, t, 90, 0, 0, 1, delegate { Things.Snowball(t.size * U * k, t.rot); });
        break;
      case "snowman":
        {
          float left = (float)(t.life - e0), melt = left < 9 ? Math.Max(0, 1 - left / 9) : 0;
          Floor1(g, t, t.size * (1.15f + 0.6f * melt));
          Solid(g, t, 26, 8, 0, 1, delegate { Things.Snowman(t.size * U, t.stage, melt); });
          break;
        }
      // we look down on both its wings
      case "plane":
        Floor1(g, t, 5);
        Solid(g, t, Turned(t, 10), 42, t.rot, k, delegate {
          Kit.Move(0, t.rest ? -3.6f : -2.4f, 0);
          if (t.rest) Kit.TurnX(t.dir * 14);
          Things.Plane(1.5f);
        });
        break;
      case "bug":
        Floor1(g, t, 4.4f);
        Solid(g, t, Turned(t, 28), 20, 0, k, delegate {
          Kit.Move(0, -2.0f, 0);
          Things.Bug(1.45f, Math.Abs(t.vx) > 1);
        });
        break;
      case "balloon":
        Solid(g, t, 90, 0, 6 * (float)Math.Sin(e * 1.4), k, delegate {
          Things.tint = t.stage - 1;
          Things.Held("balloon", 0, false);
          Things.tint = -2;
        });
        break;
      // the big one in front, four small ones after it, all in step
      case "ducks":
        {
          bool go = Math.Abs(t.vx) >= 1;
          float yaw = Turned(t, 24);
          for (int i = 0; i < 5; i++) Floor1(g, t, i == 0 ? 6 : 3.6f, t.dir * (i == 0 ? 27 : 8 - i * 10 + 4) * u);
          Solid(g, t, yaw, 10, 0, 1, delegate {
            Kit.Move(0, -0.8f, 0);
            for (int i = 4; i >= 0; i--) {
              float ph = e * (i == 0 ? 8 : 11.5f) + i * 1.3f;
              Kit.Push();
              Kit.Shift((float)Math.Round(t.dir * (i == 0 ? 27 : 8 - i * 10 + 4) * a), go
                  ? -(float)Math.Round(Math.Abs(Math.Sin(ph)) * (i == 0 ? 0.6f : 1.2f) * a) : 0, 0);
              Things.Duck(i == 0 ? 1.1f : 0.66f, ph, go, i > 0);
              Kit.Pop();
            }
          });
          break;
        }
      case "snail":
        Floor1(g, t, 8);
        Solid(g, t, Turned(t, 20), 10, 0, k, delegate {
          Kit.Move(0, -0.8f, 0);
          Things.Snail(e, Math.Abs(t.vx) > 0.1f || !t.rest);
        });
        break;
      case "ufo":
        Solid(g, t, 90, 12, 0, 1, delegate {
          Kit.Push();
          Kit.Roll(t.rot + 3 * (float)Math.Sin(e * 2.3));
          Things.Ufo(e, t.a > 2);
          Kit.Pop();
          if (t.a > 2) Things.Beam(e, (int)(t.a / t.e), 4 * a, 12 * a);
        });
        break;
      case "arrow":
        Solid(g, t, 90 + 14 * (float)Math.Sin(e * 0.9), 0, t.rot, k, delegate {
          Kit.Grow(0.8f);
          Things.Pointer(t.stage > 0, e);
        });
        break;
      case "star":
        Solid(g, t, 90, 0, 0, 1, delegate {
          Things.Comet(e, (float)(Math.Atan2(-t.vy, -t.vx) * 57.29578), (int)(26 * a));
        });
        break;
      case "chute":
        {
          bool down = t.y >= t.mon.ground - 1;
          if (down) Floor1(g, t, 6.4f);
          Solid(g, t, down ? 62 : 70 + 12 * (float)Math.Sin(e * 0.8), 14, down ? 0 : t.rot, k, delegate {
            Things.Chute(e, down);
          });
          break;
        }
      case "sleigh":
        Solid(g, t, t.dir * 78, 8, 0, 1, delegate { Things.Sleigh(e); });
        break;
    }
    g.Restore(st);
  }
  static float Lerp0(float a, float b, float k) { return a + (b - a) * k; }

  // ================= home =================
  public bool HomeOn { get { return C.home; } }
  public bool homeNew, homeUp, homeSleep, homeMoving, homeDrag;
  public int homeLevel;
  public float homeX, homeDeep, homeRise = 1;
  public double homeBump = -99;
  public int homeWork;
  public Buddy homeIn, homeUse;
  float doorK;
  double homeSeen;
  float dragOff;
  static readonly float[] HW = { 13, 17, 20, 22 }, HH = { 12, 31, 37, 53 }, DOOR = { 0, -5, -6.5f, -8 };
  public float DoorX() { return DOOR[homeLevel] * H.u; }
  float doorTo;
  public float homeDoor {
    get { return doorTo; }
    set { doorTo = value; }
  }
  void HomeInit() {
    homeX = DefaultHome();
    if (LifeOn) {
      homeLevel = Math.Max(0, Math.Min(3, Life.homeLevel));
      if (double.IsNaN(Life.homeX)) {
        homeNew = C.home;
        homeUp = false;
      } else {
        homeX = Cl((float)Life.homeX, H.work.Left + 24 * H.u, H.work.Right - 24 * H.u);
        homeUp = true;
      }
    } else homeUp = true;
    homeRise = 0;
    homeSeen = tNow;
  }
  float DefaultHome() { return H.work.Right - 46 * H.u; }
  // the shelf stands on the side with more room
  int Side { get { return homeX > (H.work.Left + H.work.Right) / 2f ? -1 : 1; } }
  public float PlantX() { return homeX - Side * (HW[homeLevel] + (Festive ? 17 : 6)) * H.u; }
  public float HomeTop() { return H.ground - HH[homeLevel] * H.u * Math.Max(0.12f, Ease0(homeRise)); }
  static float Ease0(float k) { return Buddy.Ease(k); }
  public string HomeName(int l) {
    return l == 0 ? "a box" : l == 1 ? "a wooden hut" : l == 2 ? "a cottage" : "a real house";
  }
  public string HomeSay(int l) {
    return l == 1 ? "walls! a door!" : l == 2 ? "it has a chimney!" : "we have an upstairs!";
  }
  public int HomeDue() {
    if (!LifeOn) return homeLevel;
    int d = Life.Day, f = Life.finds.Count;
    double min = Life.Get("minutes");
    return d >= 90 && f >= 26 ? 3 : d >= 24 && f >= 12 ? 2 : d >= 4 && min >= 40 ? 1 : 0;
  }
  // the plant: it wants water once a day and grows a little each time
  string DayKey { get { return W.Local.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); } }
  public bool PlantThirsty() { return LifeOn && (Life.plant == 0 ? tNow - appearAt > 240 : Life.watered != DayKey); }
  public void WateredPlant() {
    if (!LifeOn) return;
    if (Life.plant == 0) Life.planted = DayKey;
    Life.plant = Math.Min(6, Life.plant + 1);
    Life.watered = DayKey;
    Life.dirty = true;
    Life.Bump("watered", 1);
    if (Life.plant == 5) Life.Note("plant", "The plant flowered.", 1);
  }
  public string PlantSay() {
    int p = LifeOn ? Life.plant : 1;
    return p == 1 ? "I planted a seed" : p == 2 ? "it's coming up!" : p == 3 ? "look, leaves" : p == 4
        ? "is that a bud?" : p == 5 ? "it's a flower!!" : "good plant";
  }

  public void HomeFit() { homeX = Cl(homeX, H.work.Left + 24 * H.u, H.work.Right - 24 * H.u); }
  void HomeStep(double t, float dt) {
    if (LifeOn) Life.Bump("minutes", dt / 60);
    homeMoving = false;
    TimerStep(t);
    if (!HomeOn || !homeUp) { return; }
    if (homeIn != null && homeIn.surf != "inside") homeIn = null;
    if (homeUse != null && homeUse.surf != "inside" && homeUse.act == null) homeUse = null;
    float want = !Out1 || leaving || Covered() && homeIn == null && homeUse == null && !homeDrag && !A.Is("build")
        && !A.Is("water") && !A.Is("sweep") && !(panelOpen && panelHome) ? 0 : 1;
    if (want != homeRise) {
      float step = dt / 0.55f;
      homeRise = Math.Abs(want - homeRise) <= step ? want : homeRise + Math.Sign(want - homeRise) * step;
      homeMoving = true;
    }
    if (doorK != doorTo) {
      float step = dt / 0.22f;
      doorK = Math.Abs(doorTo - doorK) <= step ? doorTo : doorK + Math.Sign(doorTo - doorK) * step;
      homeMoving = true;
    }
    if (homeLevel > 1 && homeRise > 0.95f && Chance(dt * (homeIn != null || Winter ? 1.3 : 0.4))) {
      cb = A;
      PFx f = Fx("smoke", homeX + Chim() * H.u, H.ground - ChimTop() * H.u);
      f.own = PUFF + 8;
      f.vy = -Rnd(12, 20) * H.s;
      f.vx = Rnd(2, 9) * H.s;
      f.life = Rnd(2.2, 3.4);
      f.size = Rnd(0.7, 1.2);
      f.rot = Rnd(0, 6);
      f.own = 0;
    }
    if (homeDrag) {
      homeMoving = true;
      if (!W.Buttons()) {
        homeDrag = false;
        if (LifeOn) {
          Life.homeX = homeX;
          Life.dirty = true;
        }
        homeBump = t;
      } else {
        float nx = Cl(cur.X + dragOff, H.work.Left + (HW[homeLevel] + 4) * H.u,
            H.work.Right - (HW[homeLevel] + 4) * H.u);
        homeX += (nx - homeX) * Math.Min(1, dt * 18);
        if (homeIn != null) { homeIn.X = homeX + DoorX(); }
      }
    }
  }
  float Chim() { return homeLevel == 2 ? 12.5f : 14; }
  float ChimTop() { return homeLevel == 2 ? 38 : 54; }
  bool Out1 { get { return A.Out && !A.Is("arrive") || B.Out; } }
  // a window lies over the spot: the house sinks away, all of it (tree and shelf too)
  bool Covered() {
    float y = H.ground - 14 * H.u;
    foreach (PetWin w in wins)
      if (w.r.Contains(homeX, y) || w.r.Contains(homeX - 20 * H.u, y) || w.r.Contains(homeX + 20 * H.u, y))
        return true;
    return false;
  }
  public void HomeGrab(PointF at) {
    if (leaving || Hidden || homeRise < 0.9f) return;
    homeDrag = true;
    dragOff = homeX - at.X;
  }
  public void HomeClick() {
    if (leaving || Hidden) return;
    homeBump = tNow;
    if (homeIn != null && duo == null) {
      Buddy b = homeIn;
      cb = b;
      b.Do("comeout", 2, b.Answer());
      return;
    }
    PanelOpen("finds", true);
  }
  RectangleF HomeBox() {
    float hw = HW[homeLevel] * H.u;
    return new RectangleF(homeX - hw, HomeTop(), hw * 2, H.ground - HomeTop());
  }

  void HomeLayer() {
    bool sm = HasFx(0);
    if (!HomeOn || !homeUp || homeRise < 0.01f) return;
    float hw = (HW[homeLevel] + 27) * H.u, top = (HH[homeLevel] + 14) * H.u;
    RectangleF r = new RectangleF(homeX - hw, H.ground - top, hw * 2, top);
    foreach (PFx f in fx)
      if (f.own == 0) r = RectangleF.Union(r, new RectangleF(f.x - 12 * H.s, f.y - 12 * H.s, 24 * H.s, 24 * H.s));
    if (homeIn != null) r = RectangleF.Union(r, homeIn.Bounds());
    bool hit = homeDrag || homeRise > 0.95f && !holdingCursor && HomeBox().Contains(cur) && !OverPet(A, cur, 2)
        && !OverPet(B, cur, 2);
    string key = null;
    bool live = homeMoving || sm || homeIn != null || tNow - homeBump < 0.6 || A.Is("build") || A.Is("water");
    if (!live)
      key = homeX + "," + homeLevel + "," + homeRise + "," + doorK + "," + Hour + "," + TimerText() + "," +
          (Festive ? (long)(tNow / 0.7) : 0) + "," + (LifeOn ? Life.finds.Count + Life.favourite + Life.plant +
          Life.watered : "") + wx + W.Local.Day;
    Add("home", r, hit, delegate(Graphics g) {
      DrawHome(g);
      foreach (PFx f in fx) if (f.own == 0) DrawFx(g, f);
    });
    if (Layers.Count > 0 && Layers[Layers.Count - 1].id == "home") Layers[Layers.Count - 1].key = key;
  }

  void DrawHome(Graphics g) {
    g.SmoothingMode = SmoothingMode.AntiAlias;
    g.PixelOffsetMode = PixelOffsetMode.Half;
    int l = homeLevel;
    float rise = Ease0(homeRise), sink = (1 - rise) * (HH[l] + 40) * H.u, e = (float)(tNow - homeBump), jolt =
        e < 0.6f ? (float)(Math.Exp(-e * 7) * Math.Sin(e * 34)) : 0;
    GraphicsState st = g.Save();
    g.SetClip(new RectangleF(homeX - 4000, H.ground - 4000, 8000, 4000), CombineMode.Intersect);
    g.TranslateTransform(homeX, H.ground + sink);
    GraphicsState a = g.Save();
    if (rise > 0.02f) {
      Ink.shadow = false;
      g.FillEllipse(Ink.B(Color.FromArgb((int)(60 * rise), 0, 0, 0)), -(HW[l] + 2) * H.u, -1.6f * H.u,
          (HW[l] + 2) * 2 * H.u, 2.8f * H.u);
    }
    if (l > 0 || LifeOn) {
      Shelf(g);
      if (Festive) Tree(g);
      Plant(g);
    }
    g.ScaleTransform(H.u * (1 + 0.03f * jolt), H.u * (1 - 0.05f * jolt));
    bool night = Hour >= 18 || Hour < 7;
    if (l == 0) BoxBack(g);
    else House(g, l, night);
    g.Restore(a);
    if (homeIn != null) DrawInside(g, homeIn);
    g.ScaleTransform(H.u * (1 + 0.03f * jolt), H.u * (1 - 0.05f * jolt));
    if (l == 0) BoxFront(g);
    else Door(g, l, night);
    if (Festive && l > 0) Lights(g, l);
    if (l > 0 && (wx == "snow" || Xmas || (W.Local.Month == 12 && W.Local.Day == 26))) RoofSnow(g, l);
    Sign(g);
    g.Restore(st);
  }
  // whoever is in there, seen through the open box, the open door, or as a face in the window
  void DrawInside(Graphics g, Buddy b) {
    GraphicsState st = g.Save();
    g.TranslateTransform(-homeX, -H.ground);
    if (homeLevel == 0) {
      b.Draw(g, true);
    } else if (homeDeep < 1) {
      float dx = homeX + DoorX();
      g.SetClip(new RectangleF(dx - 8.5f * H.u, H.ground - 15 * H.u, 17 * H.u, 15 * H.u), CombineMode.Intersect);
      float z = 1 - 0.18f * homeDeep;
      g.TranslateTransform(dx, H.ground - homeDeep * 1.2f * H.u);
      g.ScaleTransform(z, z);
      g.TranslateTransform(-dx, -H.ground);
      b.Draw(g, true);
    }
    g.Restore(st);
  }
  void BoxBack(Graphics g) {
    Ink.R(g, "#7A5228", -12.4f, -12, 24.8f, 12);
    Ink.R(g, "#8F6233", -12.4f, -12, 24.8f, 1.2f);
    Ink.Poly(g, "#B07A42", -12.6f, -12, -12.6f, -11, -18.4f, -7.6f, -18, -9.2f);
    Ink.Poly(g, "#B07A42", 12.6f, -12, 12.6f, -11, 18.4f, -8, 18, -9.6f);
  }
  static readonly string[] HOMEW = { "1.1.111.1...1.111", "1.1.1.1.11.11.1..", "111.1.1.1.1.1.11.",
      "1.1.1.1.1...1.1..", "1.1.111.1...1.111" };
  void BoxFront(Graphics g) {
    Ink.R(g, "#C68F55", -13, -11, 26, 11);
    Ink.R(g, "#D9A468", -13, -11, 26, 1);
    Ink.R(g, "#A8733D", 12, -11, 1, 11);
    Ink.R(g, "#A8733D", -13, -1, 26, 1);
    Ink.R(g, "#E6C690", -2, -11, 4, 2.6f);
    for (int i = 0; i < 6; i++) Ink.R(g, "#BA8349", -12, -9.4f + i * 1.6f, 23, 0.3f);
    g.SmoothingMode = SmoothingMode.None;
    for (int j = 0; j < 5; j++)
      for (int i = 0; i < 17; i++) if (HOMEW[j][i] == '1') Ink.R(g, "#6B4421", -9f + i, -7.4f + j, 1.02f, 1.02f);
    g.SmoothingMode = SmoothingMode.AntiAlias;
    if (Festive) {
      string[] c = { "#FF5A5A", "#FFD25A", "#5AD1FF", "#8CFF7A" };
      for (int i = 0; i < 7; i++) {
        float x = -12 + i * 4, y = -10.4f + 1.1f * (float)Math.Sin(i * Math.PI / 1.5);
        bool on = ((long)(tNow / 0.7) + i) % 2 == 0;
        Ink.Circ(g, on ? Ink.H(c[i % 4]) : Ink.Mix(Ink.H(c[i % 4]), Color.Black, 0.45f), x, y, 0.75f);
      }
    }
  }
  // a window; the light is on at night, and somebody may be looking out
  void Win(Graphics g, float x, float y, float w, float h, bool night, bool face) {
    bool dark = homeSleep && homeIn != null;
    if (night && !dark)
      for (int i = 3; i > 0; i--)
        g.FillEllipse(Ink.B(Color.FromArgb(18, 255, 210, 90)), x - i * 2, y - i * 2, w + i * 4, h + i * 4);
    Ink.R(g, "#5A3A1E", x - 0.9f, y - 0.9f, w + 1.8f, h + 1.8f);
    Color sky = dark ? Ink.H("#26324F") : night ? Ink.H("#FFD98A") : Ink.H("#A9DDF5");
    Ink.R(g, sky, x, y, w, h);
    if (!night && !dark)
      Ink.Poly(g, "#CDEDFB", x + 0.5f, y + h * 0.7f, x + w * 0.6f, y + 0.4f, x + w * 0.85f, y + 0.4f, x + 0.5f, y +
          h);
    if (face && homeIn != null && homeDeep >= 1 && !homeSleep) {
      float lx = Cl((cur.X - homeX) / (300 * H.s), -1, 1), ly = Cl((cur.Y - H.ground + 50) / (300 * H.s), -1, 1),
          bw = w * 0.84f, cx = x + w / 2 + lx * 0.5f, ty = y + h * 0.36f;
      Ink.R(g, Ink.OR, cx - bw / 2, ty, bw, y + h - ty);
      Ink.R(g, Ink.OR_L, cx - bw / 2, ty, bw, 0.7f);
      float ey = ty + 1.5f + ly * 0.5f;
      bool bl = (tNow + 0.6) % 3.4 < 0.12;
      Ink.R(g, Ink.INK, cx - bw * 0.24f + lx * 0.7f - 0.4f, bl ? ey + 1 : ey, 0.85f, bl ? 0.5f : 2);
      Ink.R(g, Ink.INK, cx + bw * 0.24f + lx * 0.7f - 0.4f, bl ? ey + 1 : ey, 0.85f, bl ? 0.5f : 2);
    }
    Ink.R(g, "#5A3A1E", x + w / 2 - 0.3f, y, 0.6f, h);
    Ink.R(g, "#5A3A1E", x, y + h / 2 - 0.3f, w, 0.6f);
    Ink.R(g, "#E6C690", x - 1.5f, y + h + 0.7f, w + 3, 1);
  }
  void House(Graphics g, int l, bool night) {
    if (l == 1) {
      Ink.R(g, "#B07A42", -15, -19, 30, 19);
      for (int i = 0; i < 6; i++) {
        Ink.R(g, "#9A6836", -15, -19 + i * 3.2f + 2.8f, 30, 0.4f);
        Ink.R(g, "#C48D52", -15, -19 + i * 3.2f, 30, 0.4f);
      }
      Ink.R(g, "#8A5A2B", -15, -19, 1.4f, 19);
      Ink.R(g, "#8A5A2B", 13.6f, -19, 1.4f, 19);
      Ink.Poly(g, "#A06E3A", -15, -18.8f, 15, -18.8f, 0, -29.5f);
      Ink.Circ(g, night ? "#FFD98A" : "#7A5228", 0, -22.6f, 1.7f);
      Ink.Poly(g, "#6B4421", -18, -17, 0, -31, 0, -28, -18, -14.4f);
      Ink.Poly(g, "#5A3A1E", 18, -17, 0, -31, 0, -28, 18, -14.4f);
      Ink.Poly(g, "#84562C", -18, -17, 0, -31, 0, -30.2f, -18, -16.2f);
      Win(g, 6, -13.4f, 7, 6.6f, night, true);
    } else {
      float wt = l == 2 ? -20 : -20;
      Ink.R(g, "#F1E4C8", -18, wt, 36, 20);
      Ink.R(g, "#E0CFAC", 15.6f, wt, 2.4f, 20);
      Ink.R(g, "#8C93A3", -18.4f, -3, 36.8f, 3);
      for (int i = 0; i < 9; i++) Ink.R(g, "#737A8B", -18.4f + i * 4.2f + (i % 2) * 0.6f, -3, 0.5f, 3);
      Ink.R(g, "#737A8B", -18.4f, -1.7f, 36.8f, 0.4f);
      Ink.R(g, "#7A5228", -18, wt, 1.4f, 17);
      Ink.R(g, "#7A5228", 16.6f, wt, 1.4f, 17);
      Ink.R(g, "#7A5228", -18, wt, 36, 1.2f);
      if (l == 3) {
        Ink.R(g, "#F1E4C8", -16, -36, 32, 16);
        Ink.R(g, "#E0CFAC", 13.8f, -36, 2.2f, 16);
        Ink.R(g, "#7A5228", -16, -36, 1.3f, 16);
        Ink.R(g, "#7A5228", 14.7f, -36, 1.3f, 16);
        Win(g, -11, -31.6f, 7, 7, night, false);
        Win(g, 4, -31.6f, 7, 7, night, true);
        Ink.R(g, "#6B4421", -19.5f, -21, 39, 1.6f);
        Ink.R(g, "#84562C", -19.5f, -21, 39, 0.5f);
      }
      float rt = l == 2 ? -20 : -36, w0 = l == 2 ? 21 : 19, hh = l == 2 ? 14 : 14;
      float cx = Chim();
      Ink.R(g, "#9A4A3C", cx - 2.2f, rt - hh - 3.4f, 4.4f, 11);
      Ink.R(g, "#B65C4B", cx - 2.7f, rt - hh - 4, 5.4f, 1.6f);
      for (int i = 0; i < 3; i++) Ink.R(g, "#7F3B30", cx - 2.2f + (i % 2) * 1.6f, rt - hh - 1.6f + i * 2, 1.6f, 0.4f);
      Ink.Poly(g, "#C2483E", -w0, rt + 2.4f, -w0 + 7, rt - hh, w0 - 7, rt - hh, w0, rt + 2.4f);
      for (int i = 0; i < 5; i++) {
        float y = rt - hh + 1 + i * 3.1f, k = (y - (rt - hh)) / (hh + 2.4f), hw = w0 - 7 + 7 * k;
        Ink.R(g, "#A33A32", -hw, y + 2.1f, hw * 2, 0.5f);
        for (float x = -hw + (i % 2) * 1.8f; x < hw - 1; x += 3.6f) Ink.R(g, "#A33A32", x, y, 0.45f, 2.2f);
      }
      Ink.Poly(g, "#D9605A", -w0 + 7, rt - hh, w0 - 7, rt - hh, w0 - 6.6f, rt - hh + 0.9f, -w0 + 6.6f, rt - hh +
          0.9f);
      Ink.Poly(g, "#8A2E28", -w0, rt + 2.4f, w0, rt + 2.4f, w0 - 0.4f, rt + 1.4f, -w0 + 0.4f, rt + 1.4f);
      Win(g, 5.5f, -14, 9, 7.4f, night, l == 2);
      foreach (float bx in new float[] { 5, 8, 11, 14 }) {
        Ink.Circ(g, "#3DBA70", bx + 0.5f, -5.9f, 1.1f);
        Ink.Circ(g, Winter ? "#E5484D" : "#FF8FB1", bx + 0.5f, -6.7f, 0.7f);
      }
      Ink.R(g, "#8A5A2B", 4, -5.6f, 12, 1.9f);
      if (l == 3) {
        Ink.Line(g, Ink.H("#7D8494"), 0.7f, -7, rt - hh, -7, rt - hh - 6);
        float f = (float)Math.Sin(tNow * 2.4);
        Ink.Poly(g, "#F2842B", -7, rt - hh - 6, -0.6f, rt - hh - 5.2f + f * 0.4f, -7, rt - hh - 2.6f);
      }
    }
    float dx = DOOR[l];
    Ink.RR(g, l == 1 ? "#5A3A1E" : "#6B4421", dx - 9.4f, -15.6f, 18.8f, 17, 3);
    GraphicsState st = g.Save();
    g.SetClip(new RectangleF(dx - 12, -20, 24, 20), CombineMode.Intersect);
    Ink.RR(g, homeSleep && homeIn != null ? "#1B2036" : night ? "#8A5A24" : "#3A2618", dx - 8.4f, -14.6f, 16.8f, 17,
        2.2f);
    g.Restore(st);
  }
  // the door swings: it gets narrower toward its hinge
  void Door(Graphics g, int l, bool night) {
    float dx = DOOR[l], open = Buddy.Ease(doorK), w = 16.8f * (1 - 0.86f * open), x0 = dx - 8.4f;
    GraphicsState st = g.Save();
    g.SetClip(new RectangleF(dx - 12, -20, 24, 20), CombineMode.Intersect);
    string c = l == 1 ? "#A8733D" : l == 2 ? "#3F8F6B" : "#2F6FA8", d = l == 1 ? "#8A5A2B" : l == 2 ? "#2F7354"
        : "#235680";
    float sk = 1.6f * open;
    using (GraphicsPath p = new GraphicsPath()) {
      p.AddPolygon(new PointF[] { new PointF(x0, 0), new PointF(x0, -13), new PointF(x0 + 1.6f * (1 - open), -14.6f),
          new PointF(x0 + w - 1.6f * (1 - open), -14.6f + sk), new PointF(x0 + w, -13 + sk),
          new PointF(x0 + w, 0 + sk * 0.6f) });
      g.FillPath(Ink.B(Ink.H(c)), p);
    }
    for (int i = 1; i < 4; i++) Ink.R(g, d, x0 + w * i / 4f, -14 + sk, 0.45f, 14);
    if (open < 0.6f) {
      Ink.Circ(g, "#FFD25A", x0 + w - 2.2f, -6.6f, 0.8f);
      if (Festive) {
        using (Pen p = new Pen(Ink.H("#2E9E5B"), 1.5f)) g.DrawEllipse(p, x0 + w / 2 - 2.4f, -12, 4.8f, 4.8f);
        Ink.Circ(g, "#E5484D", x0 + w / 2, -7.2f, 0.9f);
        Ink.Circ(g, "#FFD25A", x0 + w / 2 - 2, -10.6f, 0.5f);
        Ink.Circ(g, "#FFD25A", x0 + w / 2 + 2, -10, 0.5f);
      }
    }
    g.Restore(st);
    Ink.R(g, "#9AA1B1", dx - 9, -0.8f, 18, 0.8f);
  }
  // one wire, sagging between hooks
  void Lights(Graphics g, int l) {
    float y0 = l == 1 ? -14.6f : l == 2 ? -17.4f : -33.4f, w = l == 1 ? 17 : l == 2 ? 20 : 18;
    string[] c = { "#FF5A5A", "#FFD25A", "#5AD1FF", "#8CFF7A" };
    PointF[] p = new PointF[13];
    for (int i = 0; i < 13; i++) {
      float x = -w + i * w / 6f, sag = (float)Math.Abs(Math.Sin(i * Math.PI / 3)) * 1.6f;
      p[i] = l == 1 ? new PointF(x, y0 - (1 - Math.Abs(x) / w) * 13.2f + sag) : new PointF(x, y0 + sag);
    }
    using (Pen q = new Pen(Ink.H("#1E3A2A"), 0.4f)) g.DrawLines(q, p);
    for (int i = 0; i < 13; i++) {
      bool on = ((long)(tNow / 0.7) + i) % 2 == 0;
      Color b = Ink.H(c[i % 4]);
      if (on) Ink.Circ(g, Color.FromArgb(70, b), p[i].X, p[i].Y + 0.7f, 1.8f);
      Ink.Circ(g, on ? b : Ink.Mix(b, Color.Black, 0.45f), p[i].X, p[i].Y + 0.7f, 0.85f);
    }
  }
  void RoofSnow(Graphics g, int l) {
    if (l == 1) {
      Ink.Poly(g, "#FFFFFF", -18.6f, -17.2f, 0, -32, 18.6f, -17.2f, 17, -15.8f, 13, -18, 10.6f, -17.6f, 6, -23, 3,
          -25, 0, -28.4f, -4, -25.6f, -7, -21.6f, -10, -20, -13, -17, -17, -16);
      return;
    }
    float rt = l == 2 ? -20 : -36, w0 = l == 2 ? 21 : 19, hh = 14;
    Ink.Poly(g, "#FFFFFF", -w0 + 5.4f, rt - hh + 2.6f, -w0 + 6.8f, rt - hh - 1.4f, w0 - 6.8f, rt - hh - 1.4f,
        w0 - 5.4f, rt - hh + 2.6f, w0 - 9, rt - hh + 4.4f, w0 - 12, rt - hh + 2.8f, 3, rt - hh + 5, -1, rt - hh + 3,
        -6, rt - hh + 4.8f, -10, rt - hh + 3);
    Ink.RR(g, "#FFFFFF", -w0 - 0.6f, rt + 0.6f, w0 * 2 + 1.2f, 2, 1);
    Ink.RR(g, "#FFFFFF", Chim() - 3, rt - hh - 5.2f, 6, 1.6f, 0.8f);
  }
  // its favourite things, where everybody can see them
  void Shelf(Graphics g) {
    if (!LifeOn || Life.order.Count == 0) return;
    float px = Math.Max(1, (float)Math.Round(0.62f * H.u)), x0 =
        Side * (HW[homeLevel] + (homeLevel == 0 ? 17 : 14)) * H.u, w = 23 * H.u;
    List<string> l = new List<string>();
    if (Life.favourite != "" && Life.Has(Life.favourite)) l.Add(Life.favourite);
    for (int i = Life.order.Count - 1; i >= 0 && l.Count < 6; i--)
      if (!l.Contains(Life.order[i])) l.Add(Life.order[i]);
    int rows = l.Count > 3 ? 2 : 1;
    Ink.R(g, "#6B4421", x0 - w / 2, -(rows * 8.6f + 1.6f) * H.u, 1.2f * H.u, (rows * 8.6f + 1.6f) * H.u);
    Ink.R(g, "#6B4421", x0 + w / 2 - 1.2f * H.u, -(rows * 8.6f + 1.6f) * H.u, 1.2f * H.u, (rows * 8.6f + 1.6f) * H.u);
    for (int r = 0; r < rows; r++) {
      float y = -(1.8f + r * 8.6f) * H.u;
      Ink.R(g, "#A8733D", x0 - w / 2 - 0.6f * H.u, y, w + 1.2f * H.u, 1.3f * H.u);
      Ink.R(g, "#C48D52", x0 - w / 2 - 0.6f * H.u, y, w + 1.2f * H.u, 0.4f * H.u);
      int n = Math.Min(3, l.Count - r * 3);
      for (int i = 0; i < n; i++) {
        Treasure t = Treasure.Get(l[r * 3 + i]);
        if (t == null) continue;
        Bitmap b = Ink.Sprite(t.pix);
        Ink.Pix(g, t.pix, (float)Math.Round(x0 + (i - (n - 1) / 2f) * 7.3f * H.u),
            (float)Math.Round(y - b.Height * px / 2f), px);
      }
    }
  }
  void Tree(Graphics g) {
    float x = -Side * (HW[homeLevel] + 7.4f) * H.u;
    float z = homeLevel == 0 ? 0.72f : 1;
    GraphicsState st = g.Save();
    g.TranslateTransform(x, 0);
    g.ScaleTransform(H.u * z, H.u * z);
    Ink.R(g, "#6B4421", -1, -3, 2, 3);
    Ink.Poly(g, "#2E8B57", -6.4f, -2.6f, 6.4f, -2.6f, 0, -9.6f);
    Ink.Poly(g, "#349C63", -5.2f, -6.8f, 5.2f, -6.8f, 0, -13);
    Ink.Poly(g, "#3DAF70", -3.9f, -10.8f, 3.9f, -10.8f, 0, -16.4f);
    float[] bx = { -3.8f, 0.4f, 4, -2, 2.6f, 0 }, by = { -3.6f, -4.6f, -3.4f, -7.8f, -8.2f, -11.8f };
    string[] c = { "#E5484D", "#FFD25A", "#5AD1FF", "#FFD25A", "#E5484D", "#C77DFF" };
    for (int i = 0; i < 6; i++) {
      bool on = ((long)(tNow / 0.7) + i) % 3 != 0;
      Ink.Circ(g, on ? Ink.H(c[i]) : Ink.Mix(Ink.H(c[i]), Color.Black, 0.35f), bx[i], by[i], 0.8f);
    }
    Ink.Star(g, 0, -17, 2.2f, Ink.H("#FFD25A"));
    if (Xmas) {
      Ink.R(g, "#E5484D", -7.4f, -3.4f, 4, 3.4f);
      Ink.R(g, "#FFFFFF", -5.8f, -3.4f, 0.8f, 3.4f);
      Ink.R(g, "#5A8CFF", 3, -2.8f, 4.6f, 2.8f);
      Ink.R(g, "#FFD25A", 5, -2.8f, 0.8f, 2.8f);
    }
    g.Restore(st);
  }
  void Plant(Graphics g) {
    int p = LifeOn ? Life.plant : 0;
    if (p == 0) return;
    float x = PlantX() - homeX;
    bool dry = LifeOn && Life.watered != "" && Life.watered != DayKey
        && Life.watered != W.Local.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    float sw = (float)Math.Sin(tNow * 1.3) * 0.25f + (dry ? 1.6f : 0);
    GraphicsState st = g.Save();
    g.TranslateTransform(x, 0);
    g.ScaleTransform(H.u, H.u);
    Ink.Poly(g, "#C2683E", -2.6f, -4, 2.6f, -4, 2, 0, -2, 0);
    Ink.R(g, "#D97C4E", -3, -4.6f, 6, 1.3f);
    Ink.R(g, "#5A3A1E", -2.4f, -4.7f, 4.8f, 0.5f);
    string gr = dry ? "#9AA357" : "#3DBA70", gd = dry ? "#7D8544" : "#2B8F55";
    float h = p == 1 ? 1.4f : p == 2 ? 3 : p == 3 ? 5 : p == 4 ? 7 : 8.4f;
    Ink.Line(g, Ink.H(gd), 0.8f, 0, -4.6f, sw, -4.6f - h);
    if (p >= 2) {
      Ink.Poly(g, gr, sw * 0.4f, -4.6f - h * 0.5f, -2.4f, -6 - h * 0.55f, -0.6f, -4.2f - h * 0.6f);
      Ink.Poly(g, gr, sw * 0.5f, -4.9f - h * 0.55f, 2.6f, -6.4f - h * 0.6f, 0.8f, -4.4f - h * 0.65f);
    }
    if (p >= 3) {
      Ink.Poly(g, gd, 0, -5, -2.6f, -6.4f, -0.4f, -6.4f);
      Ink.Poly(g, gd, 0, -5, 2.6f, -6.2f, 0.4f, -6.4f);
    }
    if (p == 4) Ink.Circ(g, "#D9557F", sw, -5 - h, 1.2f);
    if (p >= 5) {
      float fy = -5.2f - h;
      for (int i = 0; i < 5; i++) {
        double a = i * 1.2566 - 1.57 + sw * 0.1;
        Ink.Circ(g, "#FF8FB1", sw + (float)Math.Cos(a) * 1.7f, fy + (float)Math.Sin(a) * 1.7f, 1.25f);
      }
      Ink.Circ(g, "#FFD25A", sw, fy, 1.1f);
      if (p >= 6) {
        Ink.Line(g, Ink.H(gd), 0.6f, 0, -7, 2.8f + sw, -10.6f);
        Ink.Circ(g, "#FF8FB1", 2.8f + sw, -11.2f, 1.1f);
        Ink.Circ(g, "#FFD25A", 2.8f + sw, -11.2f, 0.5f);
      }
    }
    g.Restore(st);
  }
  // the time left on the next timer, on a little board over the roof
  void Sign(Graphics g) {
    string s0 = TimerText();
    if (s0 == null) return;
    float y = -HH[homeLevel] - 9.5f;
    Font f = Ink.F(4.6f, true);
    float w = Ink.Measure(s0, f).Width + 7.6f;
    GraphicsState st = g.Save();
    if (homeRise < 0.5f) g.TranslateTransform(0, 1);
    Ink.Line(g, Ink.H("#6B4421"), 1, 0, y + 6, 0, y + 11);
    Ink.RR(g, "#23232B", -w / 2 - 0.6f, y - 0.6f, w + 1.2f, 8.2f, 2.4f);
    Ink.RR(g, "#FFFDF9", -w / 2, y, w, 7, 2);
    Ink.RR(g, "#F2842B", -w / 2, y + 5.9f, w * (float)(1 - TimerFrac), 1.1f, 0.5f);
    Ink.Text(g, s0, f, Ink.H("#1C1C22"), -w / 2 + 3.8f, y + 0.2f);
    g.Restore(st);
  }

  // ================= timers =================
  readonly List<PetTimer> own = new List<PetTimer>();
  public List<PetTimer> Timers { get { return LifeOn ? Life.timers : own; } }
  public PetTimer ringing;
  public bool RingingTimer { get { return ringing != null; } }
  PetTimer NextTimer() {
    PetTimer b = null;
    foreach (PetTimer t in Timers) if (t != ringing && (b == null || t.end < b.end)) b = t;
    return b;
  }
  public float TimerFrac {
    get {
      PetTimer t = ringing != null ? ringing : NextTimer();
      return t == null ? 0 : (float)Math.Max(0, Math.Min(1, (Wall - t.start) / Math.Max(1, t.end - t.start)));
    }
  }
  static string Clock(double sec) {
    int v = Math.Max(0, (int)Math.Ceiling(sec));
    return v >= 3600 ? v / 3600 + ":" + (v / 60 % 60).ToString("00") + ":" + (v % 60).ToString("00") : v / 60 + ":" +
        (v % 60).ToString("00");
  }
  public string TimerText() {
    if (ringing != null) return "done!";
    PetTimer t = NextTimer();
    return t == null ? null : Clock(t.end - Wall);
  }
  public void AddTimer(double min, string name) {
    PetTimer t = new PetTimer();
    t.start = Wall;
    t.end = Wall + min * 60;
    t.name = name;
    Timers.Add(t);
    if (LifeOn) {
      Life.Bump("timers", 1);
      Life.SaveSoon();
    }
    Log("timer " + min);
    if (A.Calm && duo == null) {
      cb = A;
      A.Do("clock", 1, A.WindClock(min + " minutes, go!"));
    }
  }
  public void DropTimer(PetTimer t) {
    Timers.Remove(t);
    if (ringing == t) ringing = null;
    if (LifeOn) Life.dirty = true;
  }
  void TimerStep(double t) {
    if (ringing != null) return;
    for (int i = Timers.Count - 1; i >= 0; i--) {
      PetTimer x = Timers[i];
      if (Wall < x.end) continue;
      if (Wall - x.end > 900) {
        Timers.RemoveAt(i);
        if (LifeOn) Life.dirty = true;
        continue;
      }
      ringing = x;
      Log("timer rings");
      Out.Enqueue("ring");
      return;
    }
  }
  public void StopRing() {
    if (ringing == null) return;
    DropTimer(ringing);
    ringing = null;
    Log("timer stopped");
  }

  // ================= the panel =================
  class Hot {
    public RectangleF r;
    public Action act;
    public string id;
  }
  public bool panelOpen, panelAnim, panelHome;
  public RectangleF panelR;
  string tab = "now";
  float panelK;
  readonly List<Hot> hots = new List<Hot>();
  int diaryPage;
  string hotId = "";
  double panelT;
  const float PW = 344, PH = 502;
  float Z { get { return Math.Max(1, Math.Min(1.6f, scr.Height / 1080f)); } }
  static readonly Color BG = Ink.Hex("#08090A"), CARD = Ink.Hex("#121316"), LINE = Ink.Hex("#24262B"), TX =
      Ink.Hex("#F7F8F8"), DIM = Ink.Hex("#8A8F98"), ACC = Ink.Hex("#F2842B");
  public void PanelOpen(string t, bool fromHome) {
    if (leaving || Hidden) return;
    if (panelOpen && tab == t) {
      PanelClose();
      return;
    }
    panelOpen = true;
    panelHome = fromHome;
    tab = t;
    panelT = tNow;
    diaryPage = 0;
    float w = PW * Z, h = PH * Z, cx = fromHome ? homeX : A.X, top = fromHome ? HomeTop() - 16 * u
        : A.Centre.y - 22 * u;
    float x = Cl(cx - w / 2, work.Left + 8, work.Right - w - 8), y = top - h;
    if (y < work.Top + 8) {
      y = Cl(A.Centre.y - h / 2, work.Top + 8, groundY - h - 8);
      x = A.X + 16 * u + w < work.Right ? A.X + 16 * u : A.X - 16 * u - w;
    }
    panelR = new RectangleF((float)Math.Round(x), (float)Math.Round(y), w, h);
    Log("panel " + t);
  }
  public void PanelClose() {
    if (!panelOpen) return;
    panelOpen = false;
    panelHome = false;
    hots.Clear();
    Log("panel closed");
  }
  void PanelStep(double t, float dt) {
    float want = panelOpen ? 1 : 0;
    panelAnim = Math.Abs(want - panelK) > 0.001f;
    if (panelAnim) {
      float st = dt / 0.13f;
      panelK = Math.Abs(want - panelK) <= st ? want : panelK + Math.Sign(want - panelK) * st;
    }
    bool click = clickEdge;
    if (!panelOpen) return;
    string h = "";
    foreach (Hot q in hots) if (q.r.Contains(cur)) h = q.id;
    hotId = h;
    if (click && t - panelT > 0.25 && !panelR.Contains(cur) && !OverPet(A, cur, 4)) PanelClose();
  }
  public void PanelHit(string id) {
    foreach (Hot h in hots.ToArray())
      if (h.id == id && h.act != null) {
        h.act();
        return;
      }
  }
  public void PanelClick(PointF p) {
    if (!panelOpen) return;
    foreach (Hot h in hots.ToArray())
      if (h.r.Contains(p) && h.act != null) {
        h.act();
        return;
      }
  }
  void PanelLayer() {
    if (panelK <= 0) return;
    RectangleF r = panelR;
    r.Inflate(14, 14);
    float k = panelK;
    string key = tab + hotId + k + diaryPage + (tab == "now" ? TimerText() + Timers.Count + working + asks + dones +
        usage + sessions.Count + (long)(tNow / 5) + SessKey() + B.surf + (A.act == null ? "" : A.act.name)
        : tab == "set" ? C.Json() : tab == "finds" ? "" + (LifeOn ? Life.finds.Count + Life.favourite : "") : "" +
        (LifeOn ? Life.log.Count : 0)) + (LifeOn ? Life.Mood() + Life.Day : "");
    Add("panel", r, panelOpen && panelR.Contains(cur), delegate(Graphics g) { DrawPanel(g); });
    Layer l = Layers[Layers.Count - 1];
    if (l.id == "panel") {
      l.key = key;
      l.alpha = (int)(255 * Buddy.Ease(k));
      l.panel = true;
    }
  }
  string SessKey() {
    string r = "";
    foreach (Session q in sessions) r += q.name + q.state;
    return r;
  }
  bool Hover(string id) { return hotId == id; }
  void HotAt(string id, RectangleF r, Action a) {
    Hot h = new Hot();
    h.id = id;
    h.r = r;
    h.act = a;
    hots.Add(h);
  }
  float Tx(Graphics g, string t, float px, bool semi, Color c, float x, float y) {
    Font f = Ink.F(px * Z, semi);
    Ink.Text(g, t, f, c, x, y);
    return Ink.Measure(t, f).Width;
  }
  string Fit(string t, float px, bool semi, float max) {
    Font f = Ink.F(px * Z, semi);
    if (Ink.Measure(t, f).Width <= max) return t;
    while (t.Length > 1 && Ink.Measure(t + "...", f).Width > max) t = t.Substring(0, t.Length - 1);
    return t.TrimEnd() + "...";
  }
  void Button(Graphics g, string id, string t, RectangleF r, bool on, Action a) {
    bool hv = Hover(id);
    Ink.RR(g, on ? ACC : hv ? Ink.H("#24262B") : Ink.H("#17181C"), r.X, r.Y, r.Width, r.Height, 7 * Z);
    if (!on)
      using (GraphicsPath p = Ink.Round(r.X, r.Y, r.Width, r.Height, 7 * Z))
        using (Pen q = new Pen(hv ? Ink.H("#3A3D45") : LINE, 1)) g.DrawPath(q, p);
    t = Fit(t, 12.5f, true, r.Width - 12 * Z);
    Font f = Ink.F(12.5f * Z, true);
    SizeF m = Ink.Measure(t, f);
    Ink.Text(g, t, f, on ? Ink.H("#1A0E04") : TX, r.X + (r.Width - m.Width) / 2, r.Y +
        (r.Height - m.Height) / 2 - 0.5f);
    HotAt(id, r, a);
  }

  void DrawPanel(Graphics g) {
    hots.Clear();
    g.SmoothingMode = SmoothingMode.AntiAlias;
    g.PixelOffsetMode = PixelOffsetMode.Half;
    float z = Z, x = panelR.X, y = panelR.Y + (1 - Buddy.Ease(panelK)) * 8, w = panelR.Width, h = panelR.Height, p =
        14 * z;
    for (int i = 6; i > 0; i--)
      Ink.RR(g, Color.FromArgb(11, 0, 0, 0), x - i, y - i + 4, w + i * 2, h + i * 2, 14 * z + i);
    Ink.RR(g, Ink.H("#2A2C32"), x - 1, y - 1, w + 2, h + 2, 13 * z);
    Ink.RR(g, BG, x, y, w, h, 12 * z);
    // who it is and how it feels
    GraphicsState st = g.Save();
    g.TranslateTransform(x + p + 13 * z, y + p + 17 * z);
    g.ScaleTransform(1.85f * z, 1.85f * z);
    Ink.R(g, Ink.OR_D, -5, 0, 2, 3);
    Ink.R(g, Ink.OR_D, -2.4f, 0, 2, 3);
    Ink.R(g, Ink.OR_D, 0.6f, 0, 2, 3);
    Ink.R(g, Ink.OR_D, 3.2f, 0, 2, 3);
    Ink.R(g, Ink.OR, -7, -8.6f, 14, 9);
    Ink.R(g, Ink.OR_L, -7, -8.6f, 14, 1);
    if (faceA == "squint") {
      using (Pen q = new Pen(Ink.INK, 1)) {
        g.DrawLines(q, new PointF[] { new PointF(-3.6f, -6.4f), new PointF(-1.9f, -4.9f), new PointF(-3.6f, -3.4f) });
        g.DrawLines(q, new PointF[] { new PointF(3.6f, -6.4f), new PointF(1.9f, -4.9f), new PointF(3.6f, -3.4f) });
      }
    } else {
      Ink.R(g, Ink.INK, -3, -6.4f, 1, 3);
      Ink.R(g, Ink.INK, 2, -6.4f, 1, 3);
    }
    g.Restore(st);
    float tx = x + p + 38 * z;
    Tx(g, C.name1, 15, true, TX, tx, y + p - 1);
    string mood = LifeOn ? "Day " + Life.Day + ", " + Life.Mood() + ". " + char.ToUpper(Life.NatureWords()[0]) +
        Life.NatureWords().Substring(1) + "." : "Just visiting.";
    Tx(g, Fit(mood, 12, false, w - 38 * z - p * 2 - 24 * z), 12, false, DIM, tx, y + p + 19 * z);
    RectangleF cr = new RectangleF(x + w - p - 20 * z, y + p - 2, 22 * z, 22 * z);
    if (Hover("close")) Ink.RR(g, Ink.H("#24262B"), cr.X, cr.Y, cr.Width, cr.Height, 6 * z);
    float cc = cr.X + cr.Width / 2, cd2 = cr.Y + cr.Height / 2, q4 = 4 * z;
    Ink.Line(g, DIM, 1.5f * z, cc - q4, cd2 - q4, cc + q4, cd2 + q4, true);
    Ink.Line(g, DIM, 1.5f * z, cc + q4, cd2 - q4, cc - q4, cd2 + q4, true);
    HotAt("close", cr, delegate { PanelClose(); });
    // tabs
    string[] ids = { "now", "finds", "diary", "set" }, names = { "Now", "Finds", "Diary", "Settings" };
    float ty = y + p + 44 * z, xx = x + p;
    for (int i = 0; i < 4; i++) {
      string id = ids[i];
      float tw = Ink.Measure(names[i], Ink.F(13 * z, true)).Width;
      bool on = tab == id;
      Tx(g, names[i], 13, true, on ? TX : Hover("t" + id) ? Ink.H("#C6CAD2") : DIM, xx, ty);
      if (on) Ink.RR(g, ACC, xx, ty + 21 * z, tw, 2 * z, z);
      HotAt("t" + id, new RectangleF(xx - 6 * z, ty - 4 * z, tw + 12 * z, 28 * z), delegate {
        tab = id;
        diaryPage = 0;
      });
      xx += tw + 20 * z;
    }
    Ink.R(g, LINE, x + 1, ty + 23 * z, w - 2, 1);
    RectangleF body = RectangleF.FromLTRB(x + p, ty + 35 * z, x + w - p, y + h - p);
    if (tab == "now") PanelNow(g, body);
    else if (tab == "finds") PanelFinds(g, body);
    else if (tab == "diary") PanelDiary(g, body);
    else PanelSet(g, body);
  }
  void PanelNow(Graphics g, RectangleF r) {
    float z = Z, y = r.Y;
    int n = 0;
    List<Session> l = new List<Session>(sessions);
    l.Sort(delegate(Session a, Session b) {
      int x = Rank(a.state).CompareTo(Rank(b.state));
      return x != 0 ? x : b.at.CompareTo(a.at);
    });
    foreach (Session q in l) {
      if (n >= 4) break;
      n++;
      RectangleF row = new RectangleF(r.X - 6 * z, y - 2 * z, r.Width + 12 * z, 24 * z);
      string id = "s" + n;
      if (Hover(id)) Ink.RR(g, Ink.H("#17181C"), row.X, row.Y, row.Width, row.Height, 6 * z);
      Color c = q.state == "needs" ? ACC : q.state == "working" ? Ink.H("#6FA8FF") : q.state == "done"
          ? Ink.H("#4CC38A") : Ink.H("#4A4E57");
      Ink.Circ(g, c, r.X + 4 * z, y + 10 * z, 3.6f * z);
      string sst = q.state == "needs" ? "needs you" : q.state == "working" ? "working" : q.state == "done"
          ? "finished" : "quiet";
      float sw = Ink.Measure(sst, Ink.F(12 * z, false)).Width;
      Tx(g, Fit(q.name, 13, true, r.Width - sw - 26 * z), 13, true, TX, r.X + 14 * z, y);
      Tx(g, sst, 12, false, q.state == "needs" ? ACC : DIM, r.Right - sw, y + 1 * z);
      HotAt(id, row, delegate {
        Out.Enqueue("ack");
        PanelClose();
      });
      y += 25 * z;
    }

    if (usage >= 0) {
      y += 3 * z;
      string us = "Usage " + Math.Round(usage) + "%";
      float uw = Tx(g, us, 13, true, TX, r.X, y);
      if (usageReset > tNow) {
        string rs = "resets " + new DateTime(1970, 1, 1, 0, 0, 0,
            DateTimeKind.Utc).AddSeconds(usageReset).ToLocalTime().ToString("h:mm tt", CultureInfo.InvariantCulture);
        float rw = Ink.Measure(rs, Ink.F(12 * z, false)).Width;
        Tx(g, rs, 12, false, DIM, r.Right - rw, y + z);
      }
      y += 22 * z;
      Ink.RR(g, Ink.H("#1D1F24"), r.X, y, r.Width, 5 * z, 2.5f * z);
      Ink.RR(g, usage > 85 ? Ink.H("#E5484D") : ACC, r.X, y,
          Math.Max(5 * z, r.Width * (float)Math.Min(1, usage / 100)), 5 * z, 2.5f * z);
      y += 14 * z;
    }
    y += 4 * z;
    Tx(g, "Timer", 12, true, DIM, r.X, y);
    y += 20 * z;
    int[] ms = { 5, 10, 25, 45 };
    float bw = (r.Width - 3 * 8 * z) / 4;
    for (int i = 0; i < 4; i++) {
      int m = ms[i];
      Button(g, "m" + m, m + " min", new RectangleF(r.X + i * (bw + 8 * z), y, bw, 30 * z), false, delegate {
        AddTimer(m, "");
      });
    }
    y += 38 * z;
    int k = 0;
    foreach (PetTimer t in Timers) {
      if (k++ >= 2) break;
      PetTimer tt = t;
      string id = "x" + k;
      Tx(g, ringing == t ? "Done!" : Clock(t.end - Wall), 14, true, TX, r.X, y);
      Tx(g, "of " + Math.Round((t.end - t.start) / 60) + " min", 12, false, DIM, r.X + 58 * z, y + 2 * z);
      float cw = Ink.Measure("Stop", Ink.F(12 * z, true)).Width;
      Tx(g, "Stop", 12, true, Hover(id) ? TX : DIM, r.Right - cw, y + 2 * z);
      HotAt(id, new RectangleF(r.Right - cw - 8 * z, y - 3 * z, cw + 14 * z, 26 * z), delegate {
        if (ringing == tt) StopRing();
        else DropTimer(tt);
      });
      y += 25 * z;
    }
    float by = r.Bottom - 30 * z, b2 = (r.Width - 8 * z) / 2;
    bool here = B.surf != "none";
    Button(g, "visit", here ? "Send one home" : "Call the other one", new RectangleF(r.X, by - 38 * z, b2, 30 * z),
        false, delegate {
          if (here) SendHome();
          else StartVisit();
          PanelClose();
        });
    Button(g, "come", "Come here", new RectangleF(r.X + b2 + 8 * z, by - 38 * z, b2, 30 * z), false, delegate {
      PanelClose();
      if (A.OnSurf || A.surf == "inside") {
        cb = A;
        A.Do("come", 2, A.ComeHere());
      }
    });
    bool asleep = A.Is("sleep") || A.Is("nap");
    Button(g, "nap", asleep ? "Wake up" : "Take a nap", new RectangleF(r.X, by, b2, 30 * z), false, delegate {
      PanelClose();
      cb = A;
      if (asleep) A.Do("wake", 2, A.WakeUp(0));
      else if (A.OnSurf) A.Do("nap", 0, A.Nap(false));
    });
    Button(g, "leave", "Go home", new RectangleF(r.X + b2 + 8 * z, by, b2, 30 * z), false, delegate {
      Out.Enqueue("goinghome");
      Leave(true);
    });
  }
  static int Rank(string s) { return s == "needs" ? 0 : s == "working" ? 1 : s == "done" ? 2 : 3; }
  void PanelFinds(Graphics g, RectangleF r) {
    float z = Z;
    int cols = 9;
    float cell = r.Width / cols, y = r.Y;
    int have = LifeOn ? Life.finds.Count : 0;
    Tx(g, have + " of " + Treasure.All.Count + " found", 12, true, DIM, r.X, y);
    y += 20 * z;
    string info = null, sub = null;
    float ch = Math.Min(cell, 34 * z);
    for (int i = 0; i < Treasure.All.Count; i++) {
      Treasure t = Treasure.All[i];
      float cx = r.X + (i % cols) * cell, cy = y + (i / cols) * ch;
      string id = "f" + t.id;
      bool got = LifeOn && Life.Has(t.id), hv = Hover(id), fav = LifeOn && Life.favourite == t.id;
      Ink.RR(g, hv ? Ink.H("#24262B") : CARD, cx + 1.5f, cy + 1.5f, cell - 3, ch - 3, 6 * z);
      float px = Math.Max(1, (float)Math.Floor(2 * z));
      if (got) Ink.Pix(g, t.pix, (float)Math.Round(cx + cell / 2), (float)Math.Round(cy + ch / 2), px);
      else {
        Ink.shadow = true;
        Bitmap b = Ink.Sprite(t.pix);
        Ink.shadow = false;
        using (System.Drawing.Imaging.ImageAttributes ia = new System.Drawing.Imaging.ImageAttributes()) {
          System.Drawing.Imaging.ColorMatrix m = new System.Drawing.Imaging.ColorMatrix();
          m.Matrix40 = 0.15f;
          m.Matrix41 = 0.155f;
          m.Matrix42 = 0.175f;
          ia.SetColorMatrix(m);
          g.InterpolationMode = InterpolationMode.NearestNeighbor;
          g.DrawImage(b, new Rectangle((int)(cx + cell / 2 - b.Width * px / 2),
              (int)(cy + ch / 2 - b.Height * px / 2), (int)(b.Width * px), (int)(b.Height * px)), 0, 0, b.Width,
              b.Height, GraphicsUnit.Pixel, ia);
        }
      }
      if (fav)
        using (GraphicsPath p = Ink.Round(cx + 1.5f, cy + 1.5f, cell - 3, ch - 3, 6 * z))
          using (Pen q = new Pen(ACC, 1.5f)) g.DrawPath(q, p);
      if (hv) {
        info = got ? char.ToUpper(t.name[0]) + t.name.Substring(1) : "Not found yet";
        if (got) {
          DateTime d;
          string when = DateTime.TryParse(Life.finds[t.id], CultureInfo.InvariantCulture, DateTimeStyles.None, out d)
              ? d.ToString("MMM d", CultureInfo.InvariantCulture) : "";
          int cnt = (int)Life.Get("got:" + t.id);
          sub = "Found " + when + (cnt > 1 ? ", " + cnt + " times so far" : "") + ". Click to put it on top.";
        } else
          sub = t.rare == 0 ? "Comes on a special day, or turns up at home." : t.rare >= 3 ? "Very hard to find."
              : t.rare == 2 ? "Not easy to find." : "Clawd will come across it.";
      }
      Treasure tt = t;
      HotAt(id, new RectangleF(cx, cy, cell, ch), delegate {
        if (!got) return;
        Life.favourite = tt.id;
        Life.dirty = true;
        if (A.Calm && duo == null) {
          cb = A;
          A.Do("find", 1, A.HoldUp(tt));
        }
      });
    }
    Tx(g, info != null ? info : "Things Clawd found", 13, true, TX, r.X, r.Bottom - 36 * z);
    Tx(g, Fit(sub != null ? sub : "Point at one to see what it is.", 12, false, r.Width), 12, false, DIM, r.X,
        r.Bottom - 17 * z);
  }
  void PanelDiary(Graphics g, RectangleF r) {
    float z = Z, y = r.Y;
    List<string[]> d = LifeOn ? Life.Diary() : new List<string[]>();
    List<KeyValuePair<bool, string>> rows = new List<KeyValuePair<bool, string>>();
    foreach (string[] e in d)
      for (int i = 0; i < e.Length; i++) rows.Add(new KeyValuePair<bool, string>(i == 0, e[i]));
    int per = 12, pages = Math.Max(1, (rows.Count + per - 1) / per);
    diaryPage = Math.Max(0, Math.Min(pages - 1, diaryPage));
    if (rows.Count == 0) Tx(g, "Nothing yet. Come back tomorrow.", 13, false, DIM, r.X, y);
    for (int i = diaryPage * per; i < Math.Min(rows.Count, (diaryPage + 1) * per); i++) {
      bool hd = rows[i].Key;
      if (hd && i > diaryPage * per) y += 5 * z;
      Tx(g, Fit(rows[i].Value, 13, hd, r.Width - (hd ? 0 : 12 * z)), 13, hd, hd ? TX : Ink.H("#B4B8C0"), r.X +
          (hd ? 0 : 12 * z), y);
      if (!hd) Ink.Circ(g, Ink.H("#4A4E57"), r.X + 4 * z, y + 10 * z, 1.8f * z);
      y += 20.5f * z;
    }
    if (pages > 1) {
      Button(g, "newer", "Newer", new RectangleF(r.X, r.Bottom - 28 * z, 76 * z, 28 * z), false, delegate {
        diaryPage--;
      });
      Button(g, "older", "Older", new RectangleF(r.Right - 76 * z, r.Bottom - 28 * z, 76 * z, 28 * z), false,
          delegate { diaryPage++; });
      string pg = (diaryPage + 1) + " of " + pages;
      float pw = Ink.Measure(pg, Ink.F(12 * z, false)).Width;
      Tx(g, pg, 12, false, DIM, r.X + (r.Width - pw) / 2, r.Bottom - 22 * z);
    }
  }
  static readonly string[] SETK = { "talk", "grabPet", "grabCursor", "chaseCursor", "climbWindows", "chatBar",
      "movies", "videoTitles", "flashPicture", "callCheck", "readTyping", "home", "visits", "comeBack" }, SETN =
      { "Talks", "Can be picked up", "May take the mouse, rarely", "Chases the mouse", "Climbs windows",
      "Sits on Claude's chat bar", "Movie night on YouTube", "May read the title of the video",
      "Flash may use a picture of the screen", "Big green toy waits during calls",
      "Notices that you type, never what", "Has a home", "Clawd 2 can visit", "Comes back after a restart" };
  void PanelSet(Graphics g, RectangleF r) {
    float z = Z, y = r.Y;
    for (int i = 0; i < SETK.Length; i++) {
      string k = SETK[i];
      bool on = C.Get(k);
      RectangleF row = new RectangleF(r.X - 6 * z, y - 4 * z, r.Width + 12 * z, 26 * z);
      if (Hover("c" + k)) Ink.RR(g, Ink.H("#17181C"), row.X, row.Y, row.Width, row.Height, 6 * z);
      Tx(g, k == "visits" ? C.name2 + " can visit" : SETN[i], 13, false, TX, r.X, y);
      float sx = r.Right - 32 * z;
      Ink.RR(g, on ? ACC : Ink.H("#2A2C32"), sx, y + z, 32 * z, 18 * z, 9 * z);
      Ink.Circ(g, Color.White, sx + (on ? 23 : 9) * z, y + 10 * z, 6.6f * z);
      HotAt("c" + k, row, delegate {
        C.Set(k, !C.Get(k));
        C.Save();
        if (k == "home" && C.home && !homeUp) {
          if (LifeOn && double.IsNaN(Life.homeX)) homeNew = true;
          else homeUp = true;
        }
        if (k == "visits" && !C.visits && B.surf != "none") SendHome();
      });
      y += 26 * z;
    }
    Tx(g, C.hideFullscreen ? "It hides for games and full screen." : "They stay for games and full screen.", 12,
        false, DIM, r.X, r.Bottom - 17 * z);
  }
}

partial class Buddy {
  public IEnumerator Answer() {
    P.eyes = "big";
    K.Bang(this);
    yield return 0.35f;
    yield return ComeOut();
    LookCursor(true);
    SayV("who.there");
    yield return Hops(1, 14);
    yield return 0.8f;
  }
  public IEnumerator ComeHere() {
    if (surf == "inside") yield return ComeOut();
    P.sit = P.loaf = P.dangle = 0;
    P.eyes = "big";
    yield return 0.2f;
    if (surf == "win" && K.cur.Y > Y + 60 * s) yield return GetDown();
    if (!OnSurf) yield break;
    yield return Go(K.cur.X, "run", 60 * s);
    P.turn = 10;
    P.eyes = "happy";
    SayV("come.here");
    P.a1 = 1.5f;
    P.f1 = 0.5f;
    yield return 0.9f;
    P.a1 = P.f1 = 0;
    P.eyes = null;
    yield return Watch(3);
  }
  public IEnumerator HoldUp(Treasure tr) {
    if (surf == "inside") yield return ComeOut();
    P.sit = P.loaf = P.dangle = 0;
    P.turn = 0;
    P.over = "t:" + tr.id;
    P.a0 = P.a1 = 2.4f;
    P.eyes = "happy";
    q.v += 5;
    V h = Head;
    K.Spark(h.x, h.y - 6 * u, 6);
    SayV("shelf.show");
    yield return 1.8f;
    P.over = null;
    P.a0 = P.a1 = 0;
    P.eyes = null;
    yield return 0.3f;
  }
}
