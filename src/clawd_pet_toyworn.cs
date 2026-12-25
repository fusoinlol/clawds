// Clawd the desktop pet, the toy box: things that change their shape on him. The blanket as a cape, tucked in around him, or over
// his head as a ghost with two holes for his eyes; the pictures he paints, held up over his head for us to see.
// Same kit, same pixel grid and same colours as the things themselves (clawd_pet_toyart.cs).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Drawing;

static partial class Things {
  static Mat TWool { get { return Mat.Steps("#1E2A78", "#2A3A9C", "#3448BC", "#4459D8", "#6E83F2", "#C9D2FF", 0); } }
  static Mat TWool2 { get { return Mat.Steps("#18215E", "#212E7E", "#2A3A9C", "#3448BC", "#5468E0", "#AAB6FF", 0); } }
  static Mat TCream { get { return C("#FFF1D2"); } }
  static Mat TStar { get { return Mat.Glow("#FFDC5E"); } }
  // little stars in rows, every second row moved by half
  static bool Starry(float u, float v) {
    int row = (int)Math.Floor(v);
    float a = Fr(u + row * 0.5f) - 0.5f, b = Fr(v) - 0.5f;
    return Math.Abs(a) < 0.16f && Math.Abs(b) < 0.09f || Math.Abs(a) < 0.06f && Math.Abs(b) < 0.24f;
  }
  public static void Worn(string how, float sX, float sY, float feet) {
    Mat a = TWool, a2 = TWool2, c = TCream, y = TStar;
    float W = 9.14f * sX, D = 5.22f * sX;
    switch (how) {
      // wrapped up in it from head to foot, with a hem around his face: only the face looks out
      case "tuck":
        {
          float[] pb = { 0, 0.09f, 0.18f, 0.44f, 0.78f, 1 }, py =
              { -13.0f, -12.8f, -12.0f, -7.6f, -1.7f, feet - 0.4f }, ox = { 0, 0.4f, 0.8f, 1.1f, 1.8f, 4.0f }, oz =
              { 0, 0.4f, 1.0f, 2.9f, 3.5f, 5.6f }, sc = { 0.02f, 0.72f, 1, 1, 1, 1 };
          Kit.Push();
          Kit.Lift(5);
          Kit.Cloth(null, 64, 26, delegate(float u, float v) {
            int i = 0;
            while (i < 4 && v > pb[i + 1]) i++;
            float k = (v - pb[i]) / (pb[i + 1] - pb[i]), h = Lp(py[i], py[i + 1], k), q = Lp(sc[i], sc[i + 1], k),
                s0 = S(u * TAU), c0 = Co(u * TAU), wave = S(u * TAU * 5 + 1) * 0.5f * Math.Max(0, v - 0.7f) / 0.3f;
            if (h < 0) h *= sY;
            return new V3((D + Lp(ox[i], ox[i + 1], k) + wave) * q * Math.Sign(c0) * (float)Math.Pow(Math.Abs(c0),
                0.42f), h, (W + Lp(oz[i], oz[i + 1], k) + wave) * q * Math.Sign(s0) * (float)Math.Pow(Math.Abs(s0),
                0.42f));
          }, delegate(float u, float v, float f) {
            int i = 0;
            while (i < 4 && v > pb[i + 1]) i++;
            float h = Lp(py[i], py[i + 1], (v - pb[i]) / (pb[i + 1] - pb[i])), z =
                (float)Math.Pow(Math.Abs(S(u * TAU)), 0.42f) * W;
            if (Co(u * TAU) > 0 && v > 0.18f) {
              if (z < 6.7f * sX && h > -11.0f && h < -3.3f) return null;
              if (z < 8.0f * sX && h < -2.2f) return c;
            }
            return v > 0.93f ? c : v > 0.2f && v < 0.88f && Starry(u * 13, v * 6.4f) ? y : a;
          });
          Kit.Pop();
          break;
        }
      case "ghost":
        {
          float[] pb = { 0, 0.09f, 0.18f, 0.42f, 0.74f, 1 }, py =
              { -13.0f, -12.8f, -12.0f, -7.6f, -2.4f, feet - 0.7f }, ox = { 0, 0.4f, 0.9f, 1.2f, 1.8f, 2.7f }, oz =
              { 0, 0.4f, 1.0f, 3.0f, 3.4f, 4.0f }, sc = { 0.02f, 0.72f, 1, 1, 1, 1 };
          Kit.Push();
          Kit.Lift(5);
          Kit.Cloth(null, 48, 14, delegate(float u, float v) {
            int i = 0;
            while (i < 4 && v > pb[i + 1]) i++;
            float k = (v - pb[i]) / (pb[i + 1] - pb[i]), h = Lp(py[i], py[i + 1], k), q = Lp(sc[i], sc[i + 1], k),
                s0 = S(u * TAU), c0 = Co(u * TAU), low = Math.Max(0, v - 0.6f) / 0.4f, wave =
                S(u * TAU * 6 + t * 2.6f) * 0.55f * low;
            if (h < 0) h *= sY;
            h += wave * 0.8f;
            return new V3((D + Lp(ox[i], ox[i + 1], k) + wave) * q * Math.Sign(c0) * (float)Math.Pow(Math.Abs(c0),
                0.42f), h, (W + Lp(oz[i], oz[i + 1], k) + wave) * q * Math.Sign(s0) * (float)Math.Pow(Math.Abs(s0),
                0.42f));
          }, delegate(float u, float v, float f) {
            if (f <= 0 && false) return a2;
            if (v > 0.90f || v > 0.80f && v < 0.85f) return c;
            return v > 0.16f && v < 0.78f && Starry(u * 13, v * 7) ? y : a;
          });
          bool shut = Fr(t / 3.7f) < 0.045f;
          Mat o = Mat.Glow("#E07A22"), k0 = Mat.Glow("#1B1B22"), rim = Mat.Glow("#1E2A78");
          for (int i = -1; i < 2; i += 2) {
            float z = 3.3f * i, x = D + 1.35f, yy = -7.4f * sY;
            Kit.Box(rim, x, yy - 2.7f, z - 1.9f, x + 0.3f, yy + 2.7f, z + 1.9f);
            Kit.Box(o, x + 0.2f, yy - 2.0f, z - 1.3f, x + 0.5f, yy + 2.0f, z + 1.3f);
            if (shut) Kit.Box(k0, x + 0.4f, yy + 0.2f, z - 1.2f, x + 0.8f, yy + 1.1f, z + 1.2f);
            else Kit.Box(k0, x + 0.4f, yy - 1.7f, z - 0.65f, x + 0.8f, yy + 1.7f, z + 0.65f);
          }
          Kit.Pop();
          break;
        }
      // a cape: from his shoulders down his back, tied under his chin. A hero always has a little wind of his own,
      // and when he runs it flies. It turns its starry side to us
      default:
        {
          float W2 = 8.4f * sX, fly = Math.Min(1, 0.5f + 0.06f * S(t * 1.9f) +
              0.5f * Math.Min(1, Math.Abs(lee) / 22f)), sd = 2.2f * (float)Math.Sin(home.YawW / 57.29578f);
          sd = sd < -1 ? -1 : sd > 1 ? 1 : sd;
          float L = 12.8f + 6.5f * Math.Max(0, fly - 0.45f) / 0.55f;
          Kit.Cloth(null, 14, 16, delegate(float u, float v) {
            float z = (u - 0.5f) * 2, wv = S(v * 5 - t * (3 + 7 * fly) + z * 0.9f) * v * (0.4f + 0.7f * fly), an =
                0.10f + fly * 1.22f * Math.Min(1, 0.25f + v), ps = 0.95f * fly * sd * Math.Min(1, v * 1.7f), w1 =
                W2 * (1 + 0.10f * v);
            return new V3(-D - 0.8f - v * L * S(an) - wv * 0.4f,
                Math.Min(feet - 0.6f, -11.0f + v * L * Co(an) + z * w1 * S(ps) + wv * 0.8f), z * w1 * Co(ps) +
                wv * S(ps));
          }, delegate(float u, float v, float f) {
            if (v > 0.88f) return c;
            float su = u * 2.0f + 0.25f, sv = v * 2.7f - 0.35f;
            int row = (int)Math.Floor(sv);
            float sa = Fr(su + row * 0.5f) - 0.5f, sb = Fr(sv) - 0.5f;
            return v < 0.8f && (Math.Abs(sa) < 0.17f && Math.Abs(sb) < 0.11f || Math.Abs(sa) < 0.07f
                && Math.Abs(sb) < 0.26f) ? y : f > 0 ? a : a2;
          });
          Kit.Pipe(a, 0.75f, 0.75f, -D, -11.2f, -W2, D + 0.7f, -10.7f, -W2 * 0.98f, D + 0.9f, -9.0f, -1.2f);
          Kit.Pipe(a, 0.75f, 0.75f, D + 0.9f, -9.0f, 1.2f, D + 0.7f, -10.7f, W2 * 0.98f, -D, -11.2f, W2);
          Kit.Ball(a, D + 1.5f, -8.9f, 0, 1.2f, 1.1f, 1.5f);
          for (int i = -1; i < 2; i += 2)
            Kit.Tube(c, D + 1.6f, -8.4f, i * 0.8f, D + 1.8f, -6.2f + 0.3f * i, i * (2.0f + 0.4f * S(t * 3)), 0.6f,
                0.9f, null, 8);
          break;
        }
    }
  }

  // he fell into the cake: cream around his mouth, on his cheeks and his forehead, a cherry on his head. k = how much of it is still there
  public static void Cream(float k, float sX, float sY) {
    Mat w = C("#FFF3DA"), p = C("#FF8DB4", 1), r = C("#E8364A", 2);
    float D = 5.22f * sX + 0.1f;
    Kit.Push();
    Kit.Lift(4);
    Kit.Ball(w, D, -4.3f * sY, 0.2f, 0.9f, 1.8f * k, 3.4f * k);
    Kit.Ball(p, D + 0.4f, -3.4f * sY, -1.7f, 0.8f, 1.1f * k, 1.7f * k);
    Kit.Ball(w, D, -5.4f * sY, 6.3f * sX, 0.9f, 1.5f * k, 1.7f * k);
    if (k > 0.5f) {
      Kit.Ball(p, D, -5.0f * sY, -6.4f * sX, 0.9f, 1.3f * k, 1.6f * k);
      Kit.Ball(p, D, -10.6f * sY, 2.6f, 0.9f, 1.1f * k, 1.9f * k);
    }
    if (k > 0.8f) {
      Kit.Ball(w, 1.6f, -12.0f * sY, -3.0f, 2.6f, 1.1f, 3.0f);
      Kit.Ball(p, 1.2f, -12.9f * sY, -2.6f, 1.6f, 0.9f, 1.8f);
      Kit.Ball(r, 1.4f, -14.2f * sY, -2.6f, 1.25f);
    }
    Kit.Pop();
  }

  // paint on his face, from thinking with the brush in his paw: one dab after the other
  public static void Dabs(float k, float sX, float sY) {
    Mat a = C("#3E7BFA"), b = C("#F5C531", 1), r = C("#E8364A", 2), g = C("#3DBB6B");
    float D = 5.22f * sX + 0.1f;
    Kit.Push();
    Kit.Lift(4);
    Kit.Ball(a, D, -10.4f * sY, 3.4f, 0.7f, 0.9f, 1.8f);
    if (k > 0.4f) {
      Kit.Ball(r, D, -4.4f * sY, -5.0f * sX, 0.7f, 1.1f, 1.5f);
      Kit.Ball(b, D, -5.0f * sY, 5.6f * sX, 0.7f, 0.9f, 1.3f);
    }
    if (k > 0.8f) {
      Kit.Ball(g, D, -10.8f * sY, -3.0f, 0.7f, 0.8f, 1.4f);
      Kit.Ball(a, D + 0.2f, -3.0f * sY, 1.2f, 0.6f, 0.7f, 1.6f);
    }
    Kit.Pop();
  }

  // a scarf that grows between his paws, k = how far he is; the ball of wool lies next to him
  public static void Knitting(float k, float sX, float feet) {
    Mat r = C("#D9483B"), c = C("#FFE9C9"), st = C("#D8DEE8", 2);
    float x = 5.22f * sX + 3.0f, y = -5.4f, len = 10.5f * k, hang = Math.Min(len, Math.Max(1, feet - y - 0.8f)),
        rest = len - hang;
    Pat p = delegate(float a, float b, float f) { return Fr((b - y - 10.5f * k) / 2.6f) < 0.5f ? r : c; };
    Kit.Box(null, x - 0.45f, y, -1.8f, x + 0.45f, y + hang, 1.8f, p);
    if (rest > 0.2f)
      Kit.Box(null, x + 0.45f, y + hang - 0.9f, -1.8f, x + 0.45f + rest, y + hang, 1.8f,
          delegate(float a, float b, float f) { return Fr((a - x) / 2.6f) < 0.5f ? c : r; });
    float w = 0.5f * S(t * 15);
    Kit.Tube(st, x + 0.5f, y - 2.6f + w, -3.4f, x + 0.9f, y + 0.5f, 1.6f, 0.34f, 0.3f, null, 8);
    Kit.Tube(st, x + 0.9f, y - 2.6f - w, 3.4f, x + 0.6f, y + 0.5f, -1.6f, 0.34f, 0.3f, null, 8);
    Kit.Ball(r, x + 0.5f, y - 2.8f + w, -3.6f, 0.65f);
    Kit.Ball(r, x + 0.9f, y - 2.8f - w, 3.6f, 0.65f);
    Kit.Ball(r, x + 0.5f, feet - 1.7f, 7.6f, 1.75f);
    Kit.Path(c, 1, 3, x + 0.9f, y + 0.2f, 1.7f, x + 1.4f, feet - 0.6f, 4.0f, x + 0.8f, feet - 1.2f, 6.2f);
  }

  // the picture he holds up (clawd_pet_toypics.cs)
  public static void Picture(int c, float top) {
    ToyPic p = ToyPics.Get(c);
    if (p == null) return;
    Kit.Push();
    Kit.Move(0, top, 0);
    Kit.Facing(1);
    Kit.Whole();
    Kit.TurnY(-home.Lean3());
    Kit.Lift(3);
    Kit.Stamp(ToyPics.Sheet(p, p.steps.Length), 0, -8.6f, 0.9f);
    Kit.Pop();
  }
}

partial class ToyBox {
  // how he wears it: "cape", "tuck", "ghost", or null = back in his arms
  public void Wear(ToyItem it, string how) {
    if (it.by == null) return;
    if (how == null) {
      it.worn = null;
      if (it.spot == "worn") Shift(it, "arms");
      return;
    }
    it.worn = how;
    if (it.spot != "worn") Shift(it, "worn");
  }
  // the hook of the fishing rod is in it: that counts as a touch
  public void Tug(ToyItem it, float vx, float up) {
    if (!it.Free) return;
    it.b.vx = vx;
    if (up != 0) it.b.vy = up;
    it.b.Wake();
    it.touched = true;
  }
  // one leaf more
  public void Grow1(ToyItem it) {
    it.grow = Math.Min(1, 6 - it.q.a);
    dirty = true;
  }
}
partial class Buddy {
  public float FeetUnits { get { return HipH / GU; } }
}
