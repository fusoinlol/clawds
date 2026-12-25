// Clawd the desktop pet: movie night, the other seats. Everything here is one kind of Couch (clawd_pet_couch.cs), so it is carried, falls, bounces
// and folds up exactly like the couch.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

partial class Couch {
  public static readonly string[] BOTH = { "picnic", "pillows", "swing", "hammock", "tub", "car", "box", "tent" },
      EACH = { "bag", "camp", "crate", "books", "ladder", "carseat", "stool", "tyre", "case", "shroom", "tv",
      "stump" };
  // was: what the thing that flies on by itself has carried ("air")
  public string[] own = { "bag", "camp" };
  public string was;
  public float slack;
  public bool framed;
  // how deep they hang, and how high they hang on their own stand
  public const float BENCH = 4.4f, MATTRESS = 4.8f;
  const float SWING = 19, SWINGUP = -34, SAG = 19, HAMUP = -27;
  public bool Hangs { get { return (kind == "swing" || kind == "hammock") && !framed; } }
  public bool Each { get { return kind == "own"; } }
  public void Be(string k) {
    int i0 = k.IndexOf('/');
    beside[0] = beside[1] = null;
    if (i0 > 0) {
      string[] z = k.Substring(i0 + 1).Split('+');
      beside[0] = z[0] == "" ? null : z[0];
      beside[1] = z.Length > 1 && z[1] != "" ? z[1] : null;
      k = k.Substring(0, i0);
    }
    if (k.StartsWith("own:")) {
      string[] a = k.Substring(4).Split('+');
      own = new string[] { a[0], a.Length > 1 ? a[1] : a[0] };
      kind = "own";
    } else kind = k;
  }
  public string Name { get { return kind == "own" ? "own:" + own[0] + "+" + own[1] : kind; } }

  // ---------- how high they sit, and how ----------
  // the top of it, in model units
  static float SeatY(string it) {
    switch (it) {
      case "bag":
        return -7.0f;
      case "camp":
        return -7.8f;
      case "crate":
        return -14.0f;
      case "books":
        return -14.4f;
      case "ladder":
        return -14.4f;
      case "carseat":
        return -6.7f;
      case "stool":
        return -15.7f;
      case "tyre":
        return -9.0f;
      case "case":
        return -14.2f;
      case "shroom":
        return -11.2f;
      case "tv":
        return -13.6f;
      case "stump":
        return -13.8f;
      default:
        return it.StartsWith("t:") ? -ToySeat.High(it.Substring(2)) : 0;
    }
  }
  public float HighOf(int side) {
    switch (kind) {
      case "own":
        return -SeatY(own[side < 0 ? 0 : 1]) * UK;
      case "couch":
        return 5.4f;
      case "picnic":
        return (BENCH + 0.8f) * UK;
      case "pillows":
        return 6.0f;
      case "swing":
        return -Lerp(framed ? SWINGUP + 22 : SWING, -3.2f, framed ? 0 : slack) * UK;
      case "hammock":
        return -HamY(0.5f + 14.1f / 62) * UK;
      case "box":
        return 3.7f;
      case "car":
        return 8.2f;
      case "tent":
        return MATTRESS * UK;
      case "tub":
        return 8.4f;
      default:
        return 0;
    }
  }
  public float High { get { return HighOf(1); } }
  // at a place between them, in his size from the middle: one step from the one height to the other
  public float HighAt(float xu) {
    if (kind != "own") return High;
    float a = HighOf(-1), b = HighOf(1);
    return a + (b - a) * Buddy.Ease((xu + 3) / 6);
  }
  public string Pose() { return kind == "belly" ? "loaf" : kind == "tub" ? "sit" : "dangle"; }
  public bool Soft_ {
    get {
      return kind == "couch" || kind == "pillows" || kind == "hammock" || kind == "own"
          && Array.IndexOf(own, "ladder") < 0 && (own[0] == "bag" || own[0] == "carseat" || own[0] == "shroom")
          && (own[1] == "bag" || own[1] == "carseat" || own[1] == "shroom");
    }
  }
  // one blanket over both their laps
  public bool Lap {
    get { return kind == "couch" || kind == "pillows" || kind == "picnic" || kind == "swing" || kind == "floor"; }
  }
  // they can get up on it and jump about
  public bool Stage {
    get { return kind == "couch" || kind == "pillows" || kind == "picnic" || kind == "floor" || kind == "own"; }
  }
  float TableY {
    get {
      float a = Math.Max(SeatY(own[0]), SeatY(own[1]));
      return a > -4 ? 0 : Math.Max(-10, a + 1.5f);
    }
  }
  // what the bucket stands on
  float Under {
    get {
      return kind == "own" ? TableY : kind == "picnic" ? -0.8f - BENCH : kind == "pillows" ? -8.4f : kind == "swing"
          ? -High / UK : kind == "hammock" ? HamY(0.5f) - 1.4f : 0;
    }
  }
  // where the balloons are tied
  float Grip {
    get {
      string kind = was ?? this.kind;
      return kind == "couch" || kind == "tub" || kind == "tent" || kind == "box" ? -14 : kind == "car" ? -10
          : kind == "swing" || kind == "hammock" ? framed ? -30 : -1 : -3;
    }
  }

  void Seats(float w) {
    switch (kind) {
      case "own":
        Own(w);
        break;
      case "picnic":
        Picnic(w);
        break;
      case "pillows":
        Pillows();
        break;
      case "swing":
        Swing(w);
        break;
      case "hammock":
        Hammock(w);
        break;
    }
  }
  void Own(float w) {
    for (int i = 0; i < 2; i++) {
      int sd = i == 0 ? -1 : 1;
      float y = SeatY(own[i]);
      Kit.Push();
      Kit.Move(sd * SIT / UK, 0, 0);
      Kit.Lift(Sin(pitch * 0.0174533f) * (y + High / UK));
      Item(own[i], sd, dent[i], w);
      Kit.Pop();
    }
    float t = TableY;
    if (pop > 0 && t < 0) {
      Kit.Push();
      Kit.Move(0, 0, 1.8f);
      Kit.Lathe(LEG, new float[] { 0, 3.6f, -0.8f, 3.2f, -1.0f, 0.8f, t + 1.2f, 0.7f }, null, false, 16);
      Kit.Lathe(OAKTOP, new float[] { t + 1.3f, 4.3f, t, 4.3f }, null, false, 20);
      Kit.Pop();
    }
  }
  static readonly Mat OAKTOP = M("#B9793F"), WICKER = M("#C08A4A"), WICKER2 = M("#9A6833"), INSIDE = M("#4A2F1C"),
      HIDE = M("#A5683A"), HIDE2 = M("#7C4A26"), RUST = M("#C75A3A"), PAGE = M("#FFF4D6"), NAIL =
      Mat.Glow("#7A4E26"), RUBBER = Mat.Steps("#101218", "#191C24", "#232732", "#303543", "#454B5C", "#6B7388", 0),
      TREAD = Mat.Steps("#0A0B10", "#101218", "#171A22", "#1F232D", "#2A2F3C", "#3A4050", 0), CAP = M("#D9413F"),
      BARK = M("#7A5334"), BARK2 = M("#4A2E1A"), BARKL = M("#8F6440"), RINGA = M("#E8C48C"), RINGB = M("#CFA162"),
      GINGHAM = M("#D8434A"), GINGPINK = M("#EE9A9A"), GINGWHITE = M("#FFF6EE");
  static readonly Mat[] BOOKS = { M("#2F6F8F"), M("#C8503C"), M("#4E8A54"), M("#7A4FA0"), M("#D9A032") };
  static readonly Mat[] BARS = { Mat.Glow("#F4F4F4"), Mat.Glow("#F2D43C"), Mat.Glow("#3CCFD6"), Mat.Glow("#46C35A"),
      Mat.Glow("#D44FC4"), Mat.Glow("#E0443E"), Mat.Glow("#3F62D8") };
  static float[] F(params float[] v) { return v; }
  // a cushion on the board: its deck is too thin to sit on
  public static void Pad(int sd) {
    Mat m = CLOTH[sd < 0 ? 2 : 0][0], l = CLOTH[sd < 0 ? 2 : 0][2];
    Kit.Box(m, -11, -7.8f, -10, 11, -4.0f, -0.9f);
    Kit.join = true;
    Kit.Box(m, -11.8f, -7.1f, -10.6f, 11.8f, -4.7f, -0.9f);
    Kit.join = false;
    Kit.Box(l, -11.4f, -4.9f, -1.2f, 11.4f, -4.3f, -0.6f);
  }

  // ---------- one for each: 0,0,0 = the middle of its foot, 27 wide at most ----------
  void Item(string it, int sd, float dn, float w) {
    switch (it) {
      case "bag":
        {
          Mat m = sd < 0 ? CLOTH[1][0] : Props.ORANGE, l = sd < 0 ? CLOTH[1][2] : Props.YELLOW, d = sd < 0
              ? CLOTH[1][1] : RUST;
          Pat p = delegate(float a, float b, float c) {
            double g = Math.Atan2(a, c) * 1.2732 + 8.5;
            return Math.Abs(g - Math.Floor(g) - 0.5) > 0.455 ? d : null == m ? m : ((int)Math.Floor(g) & 1) == 0 ? m
                : l;
          };
          Kit.Ball(m, 0, -5.0f + dn, -8, 13.2f + dn, 5.4f - 0.6f * dn, 7.4f, p);
          Kit.join = true;
          Kit.Ball(m, 0, -11.5f, -11.5f, 10.6f, 9.6f, 5, p);
          Kit.join = false;
          Kit.Ball(d, 0, -21, -12, 1.8f, 1.6f, 1.6f);
          Kit.Dot(Props.WHITE, 10.4f, -4.4f, -1.6f, 2, 3, 3, 2);
          break;
        }
      case "camp":
        {
          Mat m = sd < 0 ? M("#2F7F6E") : M("#3F6FC4"), d = sd < 0 ? M("#1F5A4E") : M("#2B4F96"), l = sd < 0
              ? M("#F2C14E") : M("#F2F4FA");
          for (int i = -1; i < 2; i += 2) {
            Kit.Pipe(Props.IRON, 0.75f, 0.75f, i * 11.4f, -13, -0.8f, i * 11.4f, 0, -0.8f);
            Kit.Pipe(Props.IRON, 0.75f, 0.75f, i * 11.2f, -22.5f, -13.4f, i * 11.4f, 0, -12.6f);
            B(Props.BLACK, i * 11.4f - 1.4f, -1, -2.2f, i * 11.4f + 1.4f, 0, 0.4f);
          }
          Kit.Pipe(Props.STEEL, 0.6f, 0.6f, -10.8f, -0.8f, -2.2f, 10.8f, -6.4f, -2.2f);
          Kit.Pipe(Props.STEEL, 0.6f, 0.6f, 10.8f, -0.8f, -2.8f, -10.8f, -6.4f, -2.8f);
          Kit.Ball(Props.IRON, 0, -3.6f, -1.6f, 1.1f, 1.1f, 0.8f);
          // the seat, with its hem
          B(m, -10.8f, -7.8f + 0.7f * dn, -12.6f, 10.8f, -6.8f + 0.7f * dn, -1.2f);
          B(m, -10.8f, -7.2f, -1.5f, 10.8f, -4.4f, -0.9f);
          B(l, -10.8f, -4.5f, -1.5f, 10.8f, -3.7f, -0.8f);
          B(m, -10.6f, -22.5f, -13.6f, 10.6f, -8.4f, -12.8f);
          B(l, -10.6f, -21.2f, -12.9f, 10.6f, -19.6f, -12.6f);
          B(d, -10.6f, -23.2f, -14, 10.6f, -22, -12.6f);
          for (int i = -1; i < 2; i += 2)
            Soft(d, i * 11.4f - 1.6f, -14, -12.4f, i * 11.4f + 1.6f, -12.6f, 0.4f, 0.5f);
          {
            float x = sd * 11.4f;
            Kit.Push();
            Kit.Move(x, -13.8f, -2);
            Kit.Lathe(sd < 0 ? Props.LRED : Props.LBLUE, F(0, 1.4f, -4.4f, 1.9f), null, false, 14);
            Kit.Lathe(Props.WHITE, F(-4.4f, 2.1f, -5, 2.0f), null, false, 14);
            Kit.Pipe(Props.WHITE, 0.4f, 0.4f, 0.2f, -5, 0, 0.8f, -8, 0);
            Kit.Pop();
          }
          break;
        }
      // the frame and the slanting board are what one knows it by: they are in the part under his legs
      case "crate":
        {
          B(INSIDE, -12, -12.8f, -13.4f, 12, -0.4f, -2.2f);
          for (int i = 0; i < 4; i++) {
            B(i % 2 == 1 ? Props.WOOD : Props.PINE, -12.4f, -12.6f + i * 3.15f, -2.4f, 12.4f,
                (i == 0 ? -9.8f : -10.1f) + i * 3.15f, -1.7f);
            B(Props.WOOD, -12.9f, -12.6f + i * 3.15f, -13, -12.2f, -10.1f + i * 3.15f, -2);
            B(Props.WOOD, 12.2f, -12.6f + i * 3.15f, -13, 12.9f, -10.1f + i * 3.15f, -2);
          }
          B(Props.PINE, -13, -2.6f, -1.5f, 13, 0, -0.8f);
          for (int i = -1; i < 2; i += 2) {
            B(Props.PINE, i * 11.6f - 1.6f, -13, -1.5f, i * 11.6f + 1.6f, 0, -0.8f);
            for (int n = 0; n < 3; n++) Kit.Dot(NAIL, i * 11.6f, -10.6f + n * 4.6f, -0.7f, 1, 1, 3, 1);
          }
          for (int i = 0; i < 3; i++)
            B(i == 1 ? Props.WOOD : Props.PINE, -13.8f, -14, -14 + i * 4.5f, 13.8f, -12.8f, -9.9f + i * 4.5f);
          break;
        }
      // the wide ones are at the bottom and stick out, with their white pages
      case "books":
        {
          float y = 0;
          float[] hh = { 3.0f, 2.6f, 2.8f, 2.2f, 2.0f, 1.8f }, tw = { 2, -6, 5, -4, 6, -3 }, ww =
              { 14.4f, 12.2f, 13.6f, 11.6f, 12.4f, 11.0f };
          for (int i = 0; i < 6; i++) {
            Mat m = BOOKS[(i + (sd < 0 ? 0 : 2)) % 5];
            float h = hh[i], a = ww[i], y0 = y - h;
            bool back = i % 2 == 1;
            Kit.Push();
            Kit.Move(sd * 0.5f * (i % 3), 0, -8.4f);
            Kit.TurnY(tw[i] * sd);
            B(m, -a, y - 0.6f, -6, a, y, 6);
            B(m, -a, y0, -6, a, y0 + 0.6f, 6);
            if (back) {
              B(m, -a, y0, 4.8f, a, y, 6.1f);
              for (int n = -1; n < 2; n += 2)
                B(Props.GOLD, n * (a - 2.4f) - 0.6f, y0, 6.0f, n * (a - 2.4f) + 0.6f, y, 6.3f);
              B(Props.GOLD, -3.5f, y0 + h * 0.4f, 6.0f, 3.5f, y0 + h * 0.4f + 0.7f, 6.3f);
            } else {
              B(PAGE, -a + 0.9f, y0 + 0.5f, -5.4f, a - 0.6f, y - 0.5f, 5.6f);
              B(m, -a, y0, -6, -a + 1.1f, y, 6.1f);
              if (i == 2) B(Props.RED, 6.2f, y - 1.6f, 5.6f, 7.4f, y + 2.0f, 6.2f);
            }
            Kit.Pop();
            y = y0;
          }
          break;
        }
      case "ladder":
        {
          Mat m = Props.YELLOW, d = M("#D99A1E");
          for (int i = -1; i < 2; i += 2) {
            Kit.Pipe(Props.STEEL, 0.7f, 0.7f, i * 7.4f, -13.4f, -9.6f, i * 10.4f, 0, -16);
            Kit.Pipe(m, 1.05f, 1.05f, i * 7.8f, -14, -2.6f, i * 11.2f, -0.6f, -1.8f);
            B(Props.BLACK, i * 11.3f - 1.4f, -1.3f, -3.2f, i * 11.3f + 1.4f, 0, -0.6f);
            Kit.Pipe(Props.STEEL, 0.7f, 0.7f, i * 7.8f, -14, -10, i * 7.4f, -29, -11);
          }
          Kit.Pipe(Props.STEEL, 0.7f, 0.7f, -7.4f, -29, -11, 7.4f, -29, -11);
          B(m, -9.8f, -14.4f, -11, 9.8f, -11.4f, -1.0f);
          B(d, -9.8f, -11.5f, -1.4f, 9.8f, -10.6f, -0.8f);
          B(m, -9.0f, -9.6f, -5.6f, 9.0f, -8.6f, -1.2f);
          B(d, -9.0f, -8.7f, -1.7f, 9.0f, -8.1f, -1.0f);
          B(m, -10.2f, -5.0f, -5.8f, 10.2f, -4.0f, -1.2f);
          B(d, -10.2f, -4.1f, -1.7f, 10.2f, -3.5f, -1.0f);
          Kit.Pipe(Props.IRON, 0.4f, 0.4f, -8.8f, -6.8f, -3, -8.8f, -6.8f, -12.5f);
          Kit.Pipe(Props.IRON, 0.4f, 0.4f, 8.8f, -6.8f, -3, 8.8f, -6.8f, -12.5f);
          Kit.Dot(Props.LIGHT, -6.4f, -4.7f, -1, 2, 1, 3, 1.4f);
          Kit.Dot(CLOTH[1][2], 5.8f, -9.2f, -1, 2, 1, 3, 1.4f);
          Kit.Dot(CLOTH[1][2], 7.0f, -4.2f, -1, 1, 2, 3, 1.4f);
          break;
        }
      case "carseat":
        {
          Mat a = sd < 0 ? M("#B5313C") : M("#D9BC8C"), d = sd < 0 ? M("#7E1F2B") : M("#A5814F"), l = sd < 0
              ? M("#F1E2C4") : M("#7C4A26");
          for (int i = -1; i < 2; i += 2) {
            B(Props.STEEL, i * 7.6f - 0.8f, -1.2f, -14, i * 7.6f + 0.8f, 0, -0.8f);
            B(Props.IRON, i * 7.6f - 0.6f, -2.6f, -12, i * 7.6f + 0.6f, -1, -3);
          }
          Soft(a, -9.6f, -6.7f + dn, -13, 9.6f, -2.0f, -1.0f, 1.1f);
          B(l, -9.4f, -3.4f, -1.4f, 9.4f, -2.8f, -0.8f);
          for (int i = -1; i < 2; i += 2) {
            Soft(d, i * 11.0f - 1.9f, -8.2f, -13, i * 11.0f + 1.9f, -2.2f, -0.6f, 0.9f);
            Soft(d, i * 10.2f - 2.2f, -21, -15.4f, i * 10.2f + 2.2f, -6, -10.6f, 1.1f);
          }
          Soft(a, -9.0f, -23, -16, 9.0f, -5, -12.6f, 1.3f);
          for (int i = -1; i < 2; i++) B(d, i * 4.4f - 0.3f, -21.8f, -12.8f, i * 4.4f + 0.3f, -7, -12.4f);
          for (int i = -1; i < 2; i += 2)
            Kit.Pipe(Props.STEEL, 0.55f, 0.55f, i * 2.8f, -22, -14, i * 2.8f, -25.4f, -14);
          Soft(a, -5.8f, -30, -15.6f, 5.8f, -24.8f, -12.6f, 1.2f);
          B(l, -4.4f, -29.6f, -12.8f, 4.4f, -29.0f, -12.4f);
          Kit.Path(Props.STEEL, 2, 2, F(sd * 12.4f, -20, -10.4f, sd * 13.2f, -13, -9.4f, sd * 12.9f, -8.4f, -8));
          B(Props.RED, sd * 12.9f - 0.8f, -8.6f, -8.4f, sd * 12.9f + 0.8f, -6.8f, -7.2f);
          break;
        }
      case "stool":
        {
          Mat v = sd < 0 ? Props.LRED : Props.LGREEN;
          Kit.Push();
          Kit.Move(0, 0, -12.4f);
          Kit.Lathe(Props.STEEL, F(0, 7.6f, -0.7f, 7.6f, -1.5f, 5.0f, -2.0f, 1.5f, -12.4f, 1.3f), null, true, 26);
          for (int i = 0; i < 20; i++) {
            float a = i * 0.314159f, b = a + 0.314159f;
            Kit.join = i > 0;
            Kit.Tube(Props.STEEL, 5.6f * S(a), -6.2f, 5.6f * C(a), 5.6f * S(b), -6.2f, 5.6f * C(b), 0.6f, 0.6f, null,
                8);
          }
          Kit.join = false;
          Kit.Pipe(Props.STEEL, 0.5f, 0.5f, -5.4f, -6.2f, 0, 5.4f, -6.2f, 0);
          Kit.Lathe(Props.STEEL, F(-10.0f, 7.4f, -10.4f, 11.4f, -11.6f, 11.4f), null, false, 30);
          Kit.Lathe(v, F(-11.4f, 11.8f, -14.7f + 0.5f * dn, 11.8f, -15.6f + 0.6f * dn, 10.2f, -15.9f + 0.7f * dn,
              0.2f), null, true, 30);
          Kit.Pop();
          break;
        }
      case "tyre":
        {
          Mat paint = sd < 0 ? M("#3F8FD0") : M("#4FB3AA"), dark = sd < 0 ? M("#2A66A0") : M("#2C7F7A"), top = sd < 0
              ? M("#F2C53D") : M("#E8743B"), topd = sd < 0 ? M("#BF8F1E") : M("#AE4D22");
          for (int n = 0; n < 2; n++) {
            bool up = n == 1;
            Mat m = up ? top : paint, t = up ? topd : dark;
            Kit.Push();
            Kit.Move(up ? sd * 0.7f : 0, -4.5f * n + (up ? 0.5f * dn : 0), -12.4f);
            Kit.TurnY(n * 21);
            Kit.Lathe(m, F(0, 8.4f, -0.5f, 10.7f, -1.3f, 11.5f, -3.2f, 11.5f, -4.0f, 10.7f, -4.5f, 8.4f, -4.4f, 5.6f,
                -3.0f, 5.2f), delegate(float a, float y, float f) {
                  float g = a * 34;
                  g -= (float)Math.Floor(g);
                  return y < -1.0f && y > -3.5f && (g < 0.36f || Math.Abs(y + 2.25f) < 0.3f) ? t : m;
                }, true, 34);
            Kit.Lathe(TREAD, F(-3.4f, 5.3f, -3.5f, 5.3f), null, false, 18);
            Kit.Pop();
          }
          break;
        }
      // the grip, the two belts with their buckles and the corners: all of it under his legs
      case "case":
        {
          Mat m = sd < 0 ? HIDE : M("#3F7F8C"), d = sd < 0 ? HIDE2 : M("#285862"), st = sd < 0 ? M("#E0B884")
              : M("#C98A4C");
          Soft(m, -14, -14.2f + 0.4f * dn, -14, 14, 0, -1.4f, 1.0f);
          B(d, -14.2f, -9.0f, -14.2f, 14.2f, -8.2f, -1.2f);
          for (int i = -1; i < 2; i += 2) {
            B(st, i * 8.2f - 1.2f, -14.4f + 0.4f * dn, -14.2f, i * 8.2f + 1.2f, 0, -1.1f);
            B(Props.GOLD, i * 8.2f - 1.7f, -7.4f, -1.2f, i * 8.2f + 1.7f, -4.6f, -0.8f);
            B(st, i * 8.2f - 0.6f, -6.6f, -1.0f, i * 8.2f + 0.6f, -5.4f, -0.6f);
            B(d, i * 12.9f - 1.3f, -2.8f, -1.6f, i * 12.9f + 1.3f, 0, -1.0f);
            B(d, i * 12.9f - 1.3f, -14, -1.6f, i * 12.9f + 1.3f, -11.4f, -1.0f);
          }
          Kit.Pipe(Props.GOLD, 0.6f, 0.6f, -4.0f, -7.4f, -1.2f, -4.0f, -8.8f, -1.2f);
          Kit.Pipe(Props.GOLD, 0.6f, 0.6f, 4.0f, -7.4f, -1.2f, 4.0f, -8.8f, -1.2f);
          Kit.Path(d, 2, 2, F(-4.0f, -7.4f, -0.8f, -3.2f, -4.2f, -0.8f, 3.2f, -4.2f, -0.8f, 4.0f, -7.4f, -0.8f));
          Kit.Dot(Props.LIGHT, sd * 11.8f, -6.4f, -0.9f, 3, 3, 3, 1.2f);
          Kit.Dot(Props.RAGE, sd * 11.8f, -6.4f, -0.8f, 1, 1, 3, 1.6f);
          break;
        }
      case "shroom":
        {
          Mat c = sd < 0 ? CAP : M("#8A63D2");
          Kit.Push();
          Kit.Move(0, 0, -9);
          Kit.Lathe(PAGE, F(0, 5.4f, -1.6f, 4.6f, -6, 3.9f, -7, 4.6f), null, true, 22);
          Kit.Lathe(M("#E8D2A6"), F(-5.2f, 10.8f, -6.2f, 4.2f), null, false, 26);
          Kit.Pop();
          Kit.Ball(c, 0, -6.2f + 0.7f * dn, -9, 12.8f + 0.5f * dn, 6.0f - 0.6f * dn, 8.6f,
              delegate(float a, float b, float z) { return b > 0.16f ? null : c; });
          float[] sp = F(-10.2f, -8.0f, -3.4f, 10.4f, -7.4f, -3.4f, -5.6f, -6.6f, -1.2f, 4.8f, -6.4f, -1.0f, -10.8f,
              -10, -8, 10.0f, -10.4f, -8);
          for (int i = 0; i + 2 < sp.Length; i += 3)
            Kit.Ball(Props.WHITE, sp[i], sp[i + 1], sp[i + 2], i < 6 ? 1.7f : 1.2f, 1.1f, 1.0f);
          Kit.Lathe(PAGE, F(0, 0.1f, -0.1f, 0.1f));
          Kit.Push();
          Kit.Move(sd * 9.4f, 0, -2.4f);
          Kit.Lathe(PAGE, F(0, 1.2f, -2.6f, 0.9f), null, true, 12);
          Kit.Ball(c, 0, -2.8f, 0, 2.6f, 1.9f, 2.2f);
          Kit.Dot(Props.LIGHT, 0.6f, -3.4f, 2, 1, 1, 3, 1);
          Kit.Pop();
          for (int i = 0; i < 5; i++) {
            float x = -9 + i * 1.5f - (i > 2 ? 0 : 1);
            Kit.Line(i % 2 == 0 ? Props.LEAF : Props.GREEN, x, 0, -2, x + (i % 2 == 0 ? -0.8f : 0.8f), -2.6f - i % 3,
                -2, 1, 3);
          }
          break;
        }
      case "tv":
        {
          Soft(Props.WOOD, -12.4f, -13.6f, -14, 12.4f, -1.8f, -1.6f, 0.8f);
          B(Props.OAK, -12.0f, -13.2f, -1.8f, 12.0f, -2.2f, -1.4f);
          for (int i = -1; i < 2; i += 2) {
            Kit.Pipe(LEG, 0.9f, 0.6f, i * 8.6f, -1.8f, -3, i * 10.4f, 0, -2);
            Kit.Pipe(LEG, 0.9f, 0.6f, i * 8.6f, -1.8f, -12, i * 10.4f, 0, -13);
          }
          B(Props.BLACK, -11.0f, -10.0f, -1.6f, 5.8f, -2.4f, -1.1f);
          int beat = (int)(w * 9);
          bool snow = ((int)(w / 7) + (sd < 0 ? 0 : 1)) % 3 == 0;
          if (snow)
            Kit.Box(null, -10.2f, -9.4f, -1.3f, 5.0f, -3.0f, -0.9f, delegate(float a, float b, float f) {
              int n = ((int)(a * 1.1f + 40) * 7349 ^ (int)(b * 1.1f + 60) * 9151 ^ beat * 3571) & 255;
              return n > 170 ? BARS[0] : n > 80 ? SNOW : SNOW2;
            });
          else
            for (int i = 0; i < 7; i++)
              B(BARS[i], -10.2f + i * 2.17f, -9.4f, -1.3f, -10.2f + (i + 1) * 2.17f, -3.0f, -0.9f);
          for (int i = 0; i < 2; i++) {
            Kit.Push();
            Kit.Move(9, -9.4f + i * 3.0f, -1.4f);
            Kit.TurnX(90);
            Kit.Lathe(Props.GOLD, F(-0.9f, 1.3f, 0.4f, 1.3f), null, false, 12);
            Kit.Pop();
          }
          for (int i = 0; i < 3; i++) B(INSIDE, 7.2f, -5.8f + i * 1.2f, -1.5f, 10.8f, -5.2f + i * 1.2f, -1.2f);
          Kit.Ball(Props.IRON, 0, -13.8f, -11, 2.4f, 1.4f, 2);
          for (int i = -1; i < 2; i += 2) {
            Kit.Pipe(Props.STEEL, 0.5f, 0.4f, i * 0.8f, -14.6f, -11, i * 9.6f, -31, -11.5f);
            Kit.Ball(Props.STEEL, i * 9.8f, -31.4f, -11.5f, 0.9f);
          }
          break;
        }
      // the pale cut stands out all round, the roots go wide, and a sawn-off branch shows its rings to the front
      case "stump":
        {
          Kit.Push();
          Kit.Move(0, 0, -14.2f);
          Pat p = delegate(float a, float y, float f) {
            float g = a * 18 + 0.25f * S(y * 0.5f);
            g -= (float)Math.Floor(g);
            return g < 0.3f ? BARK2 : BARKL;
          };
          Kit.Lathe(BARKL, F(0, 13.6f, -1.6f, 12.2f, -4, 11.4f, -11, 11.6f, -12.2f, 12.8f), p, true, 32);
          Mat[] r = { RINGA, RINGB, RINGA, RINGB, RINGA };
          Kit.Lathe(RINGB, F(-9.6f, 12.9f, -10.2f, 13.2f, -13.2f, 13.2f), null, false, 32);
          for (int i = 0; i < 5; i++)
            Kit.Lathe(r[i], F(-13.2f, 13.2f - i * 2.6f, -13.5f - 0.08f * i, 13.2f - i * 2.6f), null, false, 28);
          Kit.Pop();
          for (int i = -1; i < 2; i += 2) {
            Kit.Ball(BARKL, i * 12.6f, -1.2f, -5.4f, 3.4f, 2.2f, 2.8f);
            Kit.Ball(BARK2, i * 5.6f, -0.7f, -2.6f, 2.8f, 1.4f, 1.8f);
          }
          Kit.Push();
          Kit.Move(sd * 3.4f, -5.2f, -2.6f);
          Kit.TurnX(-90);
          Kit.Lathe(BARK2, F(0.4f, 4.4f, -1.2f, 4.4f), null, false, 20);
          for (int i = 0; i < 3; i++)
            Kit.Lathe(i == 1 ? HIDE : RINGA, F(-1.2f, 3.6f - i * 1.25f, -1.3f - 0.1f * i, 3.6f - i * 1.25f), null,
                false, 18);
          Kit.Pop();
          Kit.Pipe(BARK, 1.0f, 0.6f, sd * 10.8f, -6.4f, -6, sd * 14.4f, -9.6f, -5);
          Kit.Ball(Props.LEAF, sd * 15.0f, -10.8f, -4.6f, 2.1f, 1.4f, 1.2f);
          Kit.Ball(Props.GREEN, sd * 13.0f, -11.2f, -4.6f, 1.6f, 1.2f, 1.1f);
          Kit.Push();
          Kit.Move(-sd * 7.2f, 0, -0.9f);
          Kit.Lathe(PAGE, F(0, 1.0f, -2.4f, 0.8f), null, true, 10);
          Kit.Ball(M("#D9413F"), 0, -2.8f, 0, 2.3f, 1.5f, 1.7f);
          Kit.Pop();
          break;
        }
      default:
        if (it.StartsWith("t:")) ToySeat.Paint(it.Substring(2), sd, w);
        break;
    }
  }
  static readonly Mat SNOW = Mat.Glow("#9AA3B5"), SNOW2 = Mat.Glow("#4A5162");

  // ---------- for both ----------
  void Picnic(float w) {
    float drop = BENCH - 0.9f;
    for (int i = -1; i < 2; i++) {
      B(Props.WOOD, i * 28 - 1.6f, -BENCH, -14, i * 28 + 1.6f, 0, -11.5f);
      B(Props.WOOD, i * 28 - 1.6f, -BENCH, -4, i * 28 + 1.6f, 0, -1.5f);
    }
    Kit.Move(0, -BENCH, 0);
    Pat p = delegate(float a, float b, float f) {
      int i = (int)Math.Floor((a + 60) / 2.6f), j = (int)Math.Floor((b + 60) / 2.6f);
      return (i & 1) == 0 && (j & 1) == 0 ? GINGHAM : ((i ^ j) & 1) == 0 ? GINGWHITE : GINGPINK;
    };
    Kit.Box(GINGHAM, -33, -0.8f, -16, 33, 0, -1.2f, p);
    if (drop > 0.5f) {
      Kit.Box(GINGHAM, -33, -0.8f, -1.4f, 33, drop, -0.9f, p);
      for (int i = 0; i < 26; i++)
        Kit.Line(GINGWHITE, -32.5f + i * 2.6f, drop, -0.9f, -32.5f + i * 2.6f, drop + 1.2f, -0.9f, 1, 3);
    }
    // the basket, with a loaf of bread, and the thermos
    Kit.Push();
    Kit.Move(-28.6f, -0.8f, -8);
    Kit.TurnY(-14);
    Pat k = delegate(float a, float b, float f) {
      int i = (int)Math.Floor((a + 40) / 1.5f), j = (int)Math.Floor((b + 40) / 1.3f);
      return ((i ^ j) & 1) == 0 ? WICKER : WICKER2;
    };
    Kit.Box(WICKER, -5, -6.4f, -4, 5, 0, 4, k);
    B(WICKER2, -5.4f, -7.2f, -4.4f, 5.4f, -6.2f, 4.4f);
    Kit.Push();
    Kit.Move(-1.6f, -9, 0);
    Kit.TurnZ(-62);
    Kit.Ball(M("#D9A05A"), 0, 0, 0, 6.2f, 1.7f, 1.7f);
    for (int i = -1; i < 2; i++) Kit.Dot(PAGE, i * 2.6f, -0.6f, 1.5f, 1, 2, 3, 1);
    Kit.Pop();
    Kit.Box(GINGWHITE, 0.4f, -7.8f, -4.6f, 5.6f, -4.4f, 4.6f, delegate(float a, float b, float f) {
      int i = (int)Math.Floor((a + 40) / 1.3f), j = (int)Math.Floor((b + 40) / 1.3f);
      return ((i ^ j) & 1) == 0 ? PLAID1 : GINGWHITE;
    });
    Kit.Pipe(WICKER2, 0.7f, 0.7f, -4.6f, -6.6f, 0, -4.2f, -11.4f, 0, -1.6f, -13.6f, 0, 1.6f, -13.6f, 0, 4.2f, -11.4f,
        0, 4.6f, -6.6f, 0);
    Kit.Pop();
    Kit.Push();
    Kit.Move(27.2f, -0.8f, -7);
    Kit.Lathe(Props.LGREEN, F(0, 2.5f, -8, 2.5f, -9, 1.9f), null, false, 18);
    Kit.Lathe(Props.STEEL, F(-1.2f, 2.65f, -2, 2.65f), null, false, 18);
    Kit.Lathe(Props.LWHITE, F(-9, 2.0f, -11.4f, 1.8f), null, false, 16);
    Kit.Pop();
    Kit.Ball(Props.LRED, 31.2f, -2.6f, -3.6f, 1.9f, 1.8f, 1.8f);
    Kit.Line(LEG, 31.2f, -4.2f, -3.6f, 31.8f, -5.6f, -3.6f, 1, 2);
    Kit.Dot(Props.GREEN, 32.6f, -5.0f, -3.2f, 2, 1, 3, 1.4f);
  }
  // a cushion lying on its middle: soft, a seam around it, a knot at every corner. pat: 0 plain, 1 stripes, 2 dots, 3 a big button
  void Cushion(Mat m, Mat l, float x, float y, float z, float a, float h, float d, float turn, int pat) {
    Kit.Push();
    Kit.Move(x, y, z);
    if (turn != 0) Kit.TurnZ(turn);
    Kit.Box(m, -a, -h * 0.5f, -d, a, h * 0.5f, d);
    Kit.join = true;
    B(m, -a + 1.4f, -h, -d + 0.9f, a - 1.4f, h, d - 0.5f);
    B(m, -a + 1, -h * 0.72f, -d - 0.6f, a - 1, h * 0.72f, d + 0.6f);
    Kit.join = false;
    float f = d + 0.6f;
    if (pat == 1)
      for (float i = -a + 2.4f; i < a - 1.5f; i += 3.4f)
        B(l, i, -h * 0.72f, f - 0.2f, i + 1.2f, h * 0.72f, f + 0.15f);
    else if (pat == 2)
      for (int i = 0; i < 5; i++)
        Kit.Dot(l, -a + 2.4f + i * (2 * a - 4.8f) / 4, (i % 2 == 0 ? -0.32f : 0.34f) * h, f, 2, 2, 3, 1.2f);
    else if (pat == 3) Kit.Ball(l, 0, 0, f, 1.4f, 1.2f, 0.6f);
    for (int i = -1; i < 2; i += 2)
      for (int j = -1; j < 2; j += 2) Kit.Ball(l, i * (a - 0.1f), j * h * 0.62f, d - 0.6f, 0.9f, 0.9f, 0.9f);
    Kit.Pop();
  }
  void Pillows() {
    Mat r = CLOTH[0][0], r2 = CLOTH[0][2], t = CLOTH[1][0], t2 = CLOTH[1][2], v = CLOTH[2][0], v2 = CLOTH[2][2], b =
        CLOTH[3][0], b2 = CLOTH[3][2], y = M("#E9B63A"), y2 = M("#FFE39A"), c = M("#F1E2C4"), c2 = M("#C9A66B");
    Cushion(b, b2, -21.5f, -12.5f, -15.4f, 8.4f, 7.2f, 1.9f, -13, 1);
    Cushion(y, y2, -7, -15.5f, -16.4f, 8.2f, 7.4f, 1.9f, 5, 2);
    Cushion(r, r2, 8, -14.6f, -16.0f, 8.4f, 7.4f, 1.9f, -7, 3);
    Cushion(t, t2, 22, -12, -15.2f, 8.2f, 7.0f, 1.9f, 12, 1);
    Cushion(v, v2, -24, -2.4f, -7.4f, 9.2f, 2.4f, 5.6f, 3, 2);
    Cushion(c, c2, -7.6f, -2.3f, -7.2f, 8.6f, 2.3f, 5.4f, -2, 1);
    Cushion(b, b2, 8.4f, -2.3f, -7.2f, 8.4f, 2.3f, 5.4f, 2, 0);
    Cushion(r, r2, 24.4f, -2.4f, -7.4f, 9.0f, 2.4f, 5.6f, -3, 2);
    Cushion(t, t2, -15.2f, -6.0f + dent[0], -7.4f, 9.6f, 2.0f, 5.4f, -1.5f, 3);
    Cushion(y, y2, 15.2f, -6.0f + dent[1], -7.4f, 9.6f, 2.0f, 5.4f, 1.5f, 1);
    Cushion(v, v2, 0, -6.4f, -9.4f, 7.0f, 1.9f, 4.4f, 0, 0);
  }
  // what holds on to the edge
  void Clamp(float x, float y, float z) {
    B(Props.IRON, x - 1.5f, y - 1.4f, z - 2, x + 1.5f, y + 0.2f, z + 2);
    B(Props.STEEL, x - 0.8f, y, z - 0.8f, x + 0.8f, y + 1.8f, z + 0.8f);
  }
  // two pairs of legs and a bar across
  void Stand(float top, float x) {
    for (int i = -1; i < 2; i += 2) {
      Kit.Pipe(Props.PINE, 1.1f, 1.1f, i * 33, 0, -1.8f, i * x, top, -8);
      Kit.Pipe(Props.WOOD, 1.1f, 1.1f, i * 33, 0, -15, i * x, top, -8.6f);
      Kit.Pipe(Props.WOOD, 0.7f, 0.7f, i * (x + (33 - x) * 0.62f), top * 0.38f, -4.2f, i * (x + (33 - x) * 0.62f),
          top * 0.38f, -12.4f);
    }
    Kit.Pipe(Props.PINE, 1.2f, 1.2f, -x - 2, top, -8.2f, x + 2, top, -8.2f);
  }
  void Swing(float w) {
    float y = -High / UK, up = framed ? SWINGUP : 0;
    Mat[] c = CLOTH[(colour + 1) % CLOTH.Length];
    if (framed) Stand(up, 29);
    B(Props.PINE, -27, y + 1.6f, -11.4f, 27, y + 3.2f, -1.2f);
    B(Props.WOOD, -27, y + 3.1f, -11, 27, y + 4.6f, -1.3f);
    for (int i = 0; i < 2; i++) {
      float x0 = i == 0 ? -24 : 0.4f;
      Soft(c[0], x0, y + 0.7f * dent[i], -10.8f, x0 + 23.6f, y + 1.9f, -1.0f, 0.6f);
      B(c[2], x0 + 0.6f, y + 1.0f, -1.2f, x0 + 23, y + 1.5f, -0.8f);
    }
    for (int i = -1; i < 2; i += 2) {
      float x = i * 25.8f;
      Kit.Rope(Props.ROPE, x, y + 3.4f, -2.2f, x, Math.Min(up + 1.5f, y - 1), -7, 2);
      Kit.Rope(Props.ROPE, x, y + 3.4f, -10.6f, x + i * 0.9f, Math.Min(up + 1.5f, y - 1), -8, 2);
      Kit.Ball(Props.ROPE, x, y + 4.2f, -2, 1.3f, 1.3f, 1.2f);
      if (!framed && slack < 0.6f) Clamp(x, 0, -7.4f);
      // ivy, with a flower here and there
      float len = y - up;
      if (len > 6)
        for (int n = 0; n < 5; n++) {
          float k = (n + 0.6f) / 5.4f, yy = up + 2 + (len - 3) * k;
          Kit.Dot(n % 2 == 0 ? Props.LEAF : Props.GREEN, x + (n % 2 == 0 ? -1.6f : 1.8f), yy, -4, 2, 2, 3, 2);
          if (n % 2 == 0) Kit.Dot(Props.PINK, x + 1.2f, yy + 1.2f, -4, 2, 2, 3, 2.4f);
        }
      if (slack > 0.6f && !framed)
        for (int n = 0; n < 2; n++)
          Kit.Path(Props.ROPE, 2, 3, F(x - i * 1.5f, y - 0.4f - n * 1.2f, -3, x + i * 3.5f, y - 1.0f - n * 1.2f, -3,
              x + i * 1.5f, y - 1.8f - n * 1.2f, -3));
    }
  }
  // its cloth: a = 0..1 from the left end to the right one
  // flat in the middle: they both sit on it, not beside a hollow
  static float Deep(float s) { return (float)Math.Pow(Math.Min(1, s * 1.27f), 0.72); }
  float HamY(float a) {
    float s = 4 * a * (1 - a), up = framed ? HAMUP : 0;
    return up + (framed ? 1 : 1 - slack) * (2.4f + (SAG - 2.4f) * Deep(s)) - (framed ? 0 : slack) * 1.6f;
  }
  void Hammock(float w) {
    float up = framed ? HAMUP : 0, fl = framed ? 0 : slack, br = 0.25f * S(w * 1.1);
    Mat a0 = M("#E8743B"), a1 = M("#FFD35A"), a2 = M("#2F9C95"), a3 = M("#FFF1D6");
    if (framed)
      for (int i = -1; i < 2; i += 2) {
        Kit.Pipe(Props.WOOD, 1.3f, 1.2f, i * 32, 0, -6, i * 33, HAMUP - 4, -6.4f);
        B(Props.PINE, i * 32 - 1.5f, -1.6f, -16, i * 32 + 1.5f, 0, 0);
        Kit.Ball(Props.GOLD, i * 33, HAMUP - 4.6f, -6.4f, 1.6f);
      }
    Kit.Cloth(a0, 26, 7, delegate(float a, float b) {
      float s = 4 * a * (1 - a), deep = Deep(s), wide = 0.35f + 0.65f * Math.Min(1, s * 2.2f), y = HamY(a) +
          br * deep;
      float back = Math.Max(0, 1 - b * 2.3f), lip = Math.Max(0, b - 0.7f) * 3.33f;
      return new V3(-29.5f + 59 * a, y - ((15.5f * back * back) * deep - 3.4f * lip * deep) * (1 - fl), -6.6f +
          (b - 0.5f) * 11.4f * wide - 3.4f * back);
    }, delegate(float a, float b, float f) {
      int n = (int)(b * 14.99f);
      return n % 5 == 0 ? a3 : n % 5 == 1 ? a2 : n % 5 == 2 ? a1 : n % 5 == 3 ? a2 : a0;
    });
    // the broad hem they sit on
    {
      float y = HamY(0.5f) + br * (1 - fl);
      B(a2, -23.4f, y + 0.1f, -2.2f, 23.4f, y + 3.4f, -1.0f);
      B(a1, -23.4f, y + 3.3f, -2.2f, 23.4f, y + 4.3f, -0.9f);
    }
    for (int i = 2; i < 25; i++) {
      float a = i / 26f, y = HamY(a) + br;
      if (fl < 0.6f) {
        Kit.Line(i % 2 == 0 ? a3 : a1, -29.5f + 59 * a, y + 2.6f, -1.2f, -29.5f + 59 * a, y + 5.4f, -1.2f, 1, 3, 0);
      }
    }
    for (int i = -1; i < 2; i += 2) {
      float hx = i * 32.6f, y0 = HamY(i < 0 ? 0 : 1);
      B(Props.PINE, i * 29.5f - 0.7f, y0 - 0.8f, -9.4f, i * 29.5f + 0.7f, y0 + 0.8f, -3.6f);
      if (fl < 0.7f) {
        for (int n = 0; n < 3; n++) Kit.Rope(Props.ROPE, i * 29.5f, y0, -4 - n * 2.4f, hx, up + 0.6f, -6.4f);
        if (!framed) Clamp(hx, 0, -6.4f);
      }
    }
  }

  // ---------- what lifts and lowers them: every one of two seats has its own ----------
  void LiftOwn(float w) {
    for (int q = 0; q < 2; q++) {
      int sd = q == 0 ? -1 : 1;
      float top = SeatY(own[q]), hold = Math.Min(-3, top * 0.6f);
      Kit.Push();
      Kit.Move(sd * SIT / UK, 0, 0);
      switch (lift) {
        case "balloons":
          for (int i = 0; i < 3; i++) {
            float bx = -8.6f + i * 8.6f + sd * 2 + 1.2f * S(w * 1.4 + i + q * 2), by = top - 40 - 7 * (i % 2) +
                1.2f * S(w * 1.9 + i * 2 + q);
            Kit.Path(Props.WHITE, 1, 3, F(i == 0 ? -11 : i == 2 ? 11 : 0, i == 1 ? top - 14 : hold, i == 1 ? -14
                : -6, bx, by + 9, -8));
            int col = (i + q * 3) % 6;
            Kit.Ball(Props.GAY[col], bx, by, -8, 5.4f, 6.5f, 5.4f);
            Kit.Ball(Props.GAY[col], bx, by + 6.7f, -8, 1.0f, 0.9f, 1.0f);
            Kit.Dot(Props.LIGHT, bx - 2.1f, by - 2.7f, -2.4f, 1, 2, 3, 1.3f);
          }
          break;
        case "rockets":
          for (int i = -1; i < 2; i += 2) {
            Kit.Push();
            Kit.Move(i * 10.4f, -1, -15);
            Kit.Grow(0.72f);
            Kit.Lathe(Props.STEEL, F(0, 2.8f, -10, 2.8f, -14, 0.2f), null, false, 16);
            Kit.Lathe(Props.RED, F(-10, 2.9f, -14.4f, 0.3f), null, false, 16);
            Kit.Move(0, 1, 0);
            Kit.TurnX(180);
            Props.Fire(10 + 2 * S(w * 30 + i + q), 2.6f, w + q);
            Kit.Pop();
          }
          break;
        case "rotor":
          Kit.Pipe(Props.STEEL, 0.8f, 0.8f, 0, top + 1, -15, 0, top - 27, -15);
          Kit.Push();
          Kit.Move(0, top - 27, -15);
          Kit.TurnY(w * 1500 + q * 70);
          B(Props.GREY, -13, -0.6f, -1.2f, 13, 0.4f, 1.2f);
          Kit.Pop();
          Kit.Ball(Props.RED, 0, top - 27.6f, -15, 1.8f, 1.5f, 1.8f);
          break;
        case "chute":
          for (int n = 0; n < 7; n++) {
            float k = (n - 3) / 3.5f, bx = k * 13, by = top - 32 - 9 * (float)Math.Sqrt(Math.Max(0, 1 - k * k));
            if (n % 2 == 0) Kit.Path(Props.WHITE, 1, 3, F(k < 0 ? -10.5f : 10.5f, hold, -6, bx, top - 31, -6));
            Kit.Box(n % 2 == 0 ? q == 0 ? Props.RED : Props.BLUE : Props.WHITE, bx - 1.95f, by, -12, bx + 1.95f,
                top - 30.5f, 0);
          }
          break;
      }
      Kit.Pop();
    }
  }
}

// one of his toys as a seat (the box, the board, the folded blanket), or standing beside him (the duck, the plant, the guitar)
static class ToySeat {
  public static bool Sit(string n) { return n == "box" || n == "board" || n == "blanket"; }
  public static bool Beside(string n) { return n == "duck" || n == "plant" || n == "guitar"; }
  public static float High(string n) { return n == "box" ? 10.4f : n == "board" ? 7.8f : 6.0f; }
  static readonly ToyLook q = new ToyLook();
  public static void Paint(string n, int sd, float w) {
    ToyDef d = ToyArt.Get(n);
    if (d == null) return;
    q.t = w;
    Kit.Push();
    Kit.Move(n == "board" ? sd * 4 : 0, 0, n == "box" ? -8.6f : n == "board" ? -5 : -7.6f);
    if (n == "blanket") Kit.Grow(1.3f);
    Kit.TurnY(n == "board" ? 0 : (90 - d.view) * -sd * 0.5f);
    d.m(q);
    Kit.Pop();
    if (n == "board") Couch.Pad(sd);
  }
  public static void Stand(string n, int sd, float w) {
    ToyDef d = ToyArt.Get(n);
    if (d == null) return;
    q.t = w;
    Kit.Push();
    Kit.Move(sd * 28.4f, 0, -5);
    if (n == "guitar") Kit.TurnZ(sd * 6);
    if (sd > 0) Kit.TurnY(n == "duck" ? 160 : 0);
    d.m(q);
    Kit.Pop();
  }
}
