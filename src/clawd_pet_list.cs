// Clawd the desktop pet: his list. Before he does something he has never done, he takes out the list of everything he wants to try
// (it is much longer than he thought), picks the next thing, does it, and ticks it off.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class Buddy {
  // the roll falls open, reaches the floor and runs away over it. He reads, finds the next thing, and up it all goes again
  public IEnumerator ListOut() {
    if (!OnSurf) yield break;
    Straight();
    P.turn = 16;
    P.ly = -0.8f;
    P.lx = 0.5f * dir;
    yield return 0.55f;
    P.eyes = "big";
    q.v += 6;
    hip.v += 10;
    yield return 0.35f;
    P.eyes = null;
    P.lx = P.ly = 0;
    // the paper runs to the side where there is more room, and never over the other one
    Buddy o = K.Other(this);
    float l = X - SurfMin(), r = SurfMax() - X;
    if (o.Out && o.mon == mon && Math.Abs(o.Y - Y) < 30 * u) {
      float g = Math.Abs(o.X - X) - 26 * u;
      if (o.X > X) r = Math.Min(r, g);
      else l = Math.Min(l, g);
    }
    float room = dir > 0 ? r : l;
    if (room < 44 * u) {
      if (Math.Max(l, r) > room + 6 * u) dir = r > l ? 1 : -1;
      room = Math.Max(l, r);
    }
    P.turn = 34;
    yield return Fetch(1, "wishlist");
    P.turn = 34;
    P.a1 = 1.9f;
    P.f1 = 2.8f;
    P.lean = -3;
    yield return 0.3f;
    // it hangs from his paw: moved after his body, so it never trails behind
    V h = Hand(1);
    Empty(1);
    Thing t = new Thing(this, "wishlist", h.x, Y, 12);
    t.landY = Y;
    t.dir = dir;
    t.shadow = 0;
    t.Facing(dir * t.view);
    t.q.a = 0.5f;
    t.q.n = K.Firsts;
    float len = 0.5f;
    bool snap = false;
    t.onTick = delegate(Thing z) {
      V p = Hand(1);
      z.x = p.x + 2.4f * u * dir;
      z.y = Y;
      z.fall = false;
      z.q.b = Math.Max(2, (Y - p.y) / U(1));
      z.q.a = len;
      z.landY = Y;
    };
    yield return null;
    float high = Math.Max(2, (Y - Hand(1).y) / U(1)), run = Cl(room / U(1) - 14, 6, 58);
    P.ly = 0.4f;
    yield return For(0.2, delegate(float k) { len = Lerp(0.5f, high, k * k); });
    q.v -= 2;
    K.At(this, delegate { K.Dust(Hand(1).x, Y, 4, s); });
    P.eyes = "big";
    P.ly = 0.9f;
    double t0 = Now;
    while (Now - t0 < 1.7) {
      float k = (float)(1 - Math.Exp(-(Now - t0) * 2.6));
      len = high + run * k;
      P.lx = dir * Lerp(0.2f, 1, k);
      yield return null;
    }
    yield return 0.35f;
    LookCursor(false);
    yield return 0.5f;
    P.eyes = null;
    // reads it from the top: the ones that are done, and the next one
    P.lean = 4;
    for (int i = 0; i < 3; i++) {
      P.lx = dir * (0.15f + 0.3f * i);
      P.ly = 0.2f + 0.3f * i;
      yield return 0.3f;
    }
    P.lx = 0.9f * dir;
    P.ly = 0.8f;
    yield return 0.3f;
    P.eyes = who == 1 ? "big" : null;
    q.v += 5;
    P.lean = 0;
    SayX("new");
    t0 = Now;
    while (Now - t0 < 2.5) {
      if (Now - t0 > 1.1) LookCursor(false);
      yield return null;
    }
    // a tug, and it all rolls up into his paw
    P.eyes = null;
    P.lx = 0.7f * dir;
    P.ly = 0.5f;
    P.lean = -7;
    P.a1 = 2.6f;
    float l0 = len;
    yield return For(0.42, delegate(float k) {
      len = Lerp(l0, 0.5f, k * k);
      t.q.c = 1.6f * Sin2(k * 3.14);
    });
    t.q.c = 0;
    if (!snap) {
      snap = true;
      q.v -= 5;
      hip.v -= 12;
      P.lean = 3;
    }
    t.End();
    stuff.Remove(t);
    Take(1, "wishlist").a = 0.5f;
    P.eyes = "closed";
    yield return 0.22f;
    P.eyes = null;
    P.lean = 0;
    P.a1 = 1.2f;
    P.f1 = 1.4f;
    yield return 0.2f;
    yield return Nod(1);
    yield return Stow(1);
    P.turn = 20;
    yield return 0.2f;
  }
  // the other one comes a step closer and wants to see it too
  public IEnumerator ListSee(Buddy o) {
    if (!OnSurf) yield break;
    yield return 1.6f;
    dir = o.X >= X ? 1 : -1;
    P.turn = 30;
    yield return LookTwice(o.X, o.Y - 6 * u);
    P.eyes = null;
    double t0 = Now;
    while (Now - t0 < 2.8) {
      LookAt(o.X + o.dir * 20 * u * (float)Math.Min(1, (Now - t0) / 1.6), o.Y - 2 * u, false);
      yield return null;
    }
    yield return Nod(1);
    P.lx = P.ly = 0;
  }
  // done: out comes the list once more, one big tick
  public IEnumerator ListTick() {
    if (!OnSurf) yield break;
    Straight();
    P.turn = 20;
    yield return Fetch(1, "wishpage");
    P.turn = 16;
    Look p = hold[1];
    p.n = K.Firsts;
    p.a = 0;
    Things.writing = false;
    HandTo(7.7f, -1.0f);
    P.lx = 0.5f * dir;
    P.ly = 0.7f;
    yield return Hold(7.7f, -1.0f, 0.9);
    P.lean = 3;
    P.mouth = who == 1 ? "tongue" : null;
    Things.writing = true;
    yield return For(0.55, delegate(float k) {
      p.a = k;
      HandTo(7.7f + 0.5f * (k - 0.5f), -1.0f + 0.25f * Sin2(k * 6.28));
    });
    Things.writing = false;
    P.mouth = null;
    P.lean = 0;
    q.v += 4;
    hip.v += 8;
    P.eyes = "happy";
    if (who == 1) P.blush = true;
    K.At(this, delegate {
      V c = Hand(1);
      for (int i = 0; i < 4; i++) {
        PFx f = K.Fx("spark", c.x + Rnd(-5, 5) * u, c.y - Rnd(2, 9) * u);
        f.vy = -Rnd(8, 26) * s;
        f.vx = Rnd(-16, 16) * s;
        f.life = Rnd(0.4, 0.7);
        f.size = 3;
        f.col = Ink.H("#FFE07A");
      }
    });
    SayX("newend");
    double t0 = Now;
    while (Now - t0 < 2.4) {
      HandTo(7.7f, -1.2f);
      if (Now - t0 > 0.5) LookCursor(false);
      yield return null;
    }
    P.eyes = null;
    P.blush = false;
    P.on1 = P.front = false;
    yield return Stow(1);
    yield return Rnd(0.4, 0.8);
  }
}

static partial class Props {
  static partial void Box8() {
    // the list on its roll, from the side. a = how much of it hangs out, b = how high his paw is above the floor, n =
    // how many are ticked, c = it is being pulled in
    Add("wishlist", 62, 24, 0, -1.4f, delegate(Look q) {
      float L = q.a, b = q.b < 1 ? 1.4f : q.b, R = Math.Min(2.2f, b * 0.5f), r = 0.8f + 1.5f * Cl(1 - L / 74, 0, 1),
          up = Math.Max(0, b - R);
      const float HW = 4.3f;
      int done = q.n;
      float wave = q.c, t = q.t;
      Func<float, float, V3> at = delegate(float s0, float z) {
        float w = wave * S(t * 30 - s0 * 0.55f) * Cl(s0 / 7, 0, 1);
        if (s0 <= up) return new V3(1.0f + w * 0.6f, -b + s0, z);
        float a = (s0 - up) / R;
        if (a < 1.571f) return new V3(1.0f + R * (1 - C(a)), -R + R * S(a) - 0.3f, z);
        return new V3(1.0f + R + s0 - up - 1.571f * R, -0.3f - Math.Abs(w) * 1.4f, z);
      };
      Kit.Tube(OAK, 0, -b, -HW - 1.2f, 0, -b, HW + 1.2f, 0.75f, 0.75f, null, 8);
      for (int i = -1; i < 2; i += 2) Kit.Ball(GOLD, 0, -b, i * (HW + 1.5f), 1.05f);
      Kit.Tube(LWHITE, 0, -b, -HW, 0, -b, HW, 1.25f, 1.25f, null, 12);
      if (L > 0.8f)
        Kit.Cloth(null, 10, Math.Max(4, (int)(L * 0.9f)), delegate(float v, float h) {
          return at(h * L, (v - 0.5f) * 2 * HW);
        }, delegate(float v, float h, float f) {
          float s0 = h * L - 2.0f;
          int row = (int)Math.Floor(s0 / 3.6f);
          float y = s0 - row * 3.6f, z = v;
          if (s0 < 0) return LWHITE;
          if (y < 0.9f || y > 2.5f) return LWHITE;
          if (z > 0.70f && z < 0.92f) return row < done ? GREEN : GREY;
          return z < 0.60f && z > 0.60f - 0.24f - 0.26f * Hash(row, 7) ? INKLINE : LWHITE;
        });
      V3 e = at(L, 0);
      bool low = L > up + 1.571f * R;
      Kit.Push();
      Kit.Move(e.x + (low ? 0 : 0.2f), low ? -r : e.y, 0);
      Kit.TurnZ(L * 28);
      Kit.TurnX(90);
      Kit.Lathe(null, A(-HW, 0.05f, -HW, r, HW, r, HW, 0.05f), delegate(float a, float h, float f) {
        return Math.Abs(h) > HW - 0.05f ? (((int)(a * 6)) % 2 == 0 ? GREY : LWHITE) : a < 0.12f ? GREY : LWHITE;
      }, false, 14);
      Kit.Pop();
    }).See(124, 13);
    // one page of it, held up: the newest ones. a = the tick is being made
    Add("wishpage", 6, 12, 0, 0, delegate(Look q) { Things.WishPage(q); });
  }
}

static partial class Things {
  static readonly string[] WISH = { "YTTTTTTTTTTTY", ".wwwwwwwwwww.", ".wNwwGGGGGww.", ".wwwwwwwwwww.",
      ".wGGGwwvvvvw.", ".wGwGwwwwwww.", ".wGGGwwvvwww.", ".wwwwwwwwwww.", ".wwwwwwwwwww.", ".wGwwGGGGwww.",
      ".wwwwwwwwwww.", ".WWWWWWWWWWW." };
  // down to the right, then up and away over the edge of its box
  static readonly int[,] TICK = { { 2, 5 }, { 2, 6 }, { 3, 6 }, { 3, 7 }, { 4, 6 }, { 4, 5 }, { 5, 5 }, { 5, 4 },
      { 6, 4 }, { 6, 3 } };
  public static void WishPage(Look q) {
    Kit.Move(3.6f, 2.6f, 2.6f);
    Kit.Facing(1);
    Kit.Whole();
    if (home != null) Kit.TurnY(-home.Lean3());
    const int H = 12;
    char[][] r = new char[H][];
    for (int j = 0; j < H; j++) r[j] = WISH[j].ToCharArray();
    int len = TICK.GetLength(0), n = (int)Math.Round(len * Cl1(q.a));
    for (int i = 0; i < n; i++) r[TICK[i, 1]][TICK[i, 0]] = 'n';
    string[] s = new string[H];
    for (int j = 0; j < H; j++) s[j] = new string(r[j]);
    Kit.Card(string.Join("/", s), 0.45f, 0.45f);
    if (!writing) return;
    int at = Math.Min(len - 1, Math.Max(0, n - 1));
    float px = TICK[at, 0] - 6.0f, py = TICK[at, 1] + 0.5f - H;
    V3 z0 = new V3(px / Kit.K, py / Kit.K, 1.2f), z1 = new V3(z0.x + 2.5f, z0.y - 3.1f, 3.2f);
    Kit.Tube(C("#FFC93C"), z0.x + 0.45f, z0.y - 0.55f, z0.z + 0.4f, z1.x, z1.y, z1.z, 0.65f, 0.65f, null, 8);
    Kit.Dot(Mat.Glow("#1E7A45"), z0.x, z0.y, z0.z, 1, 1, 3, 1);
    Kit.Ball(C("#3DBA70"), z1.x, z1.y, z1.z, 0.8f);
  }
}
