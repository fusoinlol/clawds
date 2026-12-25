// Clawd the desktop pet: movie night, what they sit on. One thing for the two of them, made of the same solid shapes as all his things: the
// couch, and for the whole screen also bean bags, a cinema made of a cardboard box, a car (drive-in), a tent of blankets and a bath tub. What
// belongs to it is drawn along with it: the popcorn between them, the blanket over their laps, the cups on the arms, a duck that watches too.
// And how it gets up there: on balloons, on rockets, on a rotor, or down on a parachute. Where it is says Movie (clawd_pet_movie.cs).
// Every measure in model units, 0,0,0 = the middle of its foot; x = to the right, y = down, z = towards us. The two of them sit at z = 0.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;

partial class Couch : Vehicle {
  // in his size: how far from the middle each of them sits, how wide all of it is (arms, elbows)
  public const float SIT = 10.8f, WIDE = 52, UNDER = 48;
  public static readonly string[] KINDS = { "couch", "picnic", "pillows", "swing", "hammock", "tub", "car", "box",
      "tent", "own:bag+camp" };
  public string kind = "couch", lift;
  public float pop, blanket, sheet, cups, up = 1, jolt, duck, wheels, foam = 1, curtain = 1, lamp, loft;
  public int colour, shape;
  public bool popFront = true;
  public readonly float[] dent = new float[2];
  public Couch(Buddy b, string kind, float x, float y) {
    Be(kind);
    Init(b, true);
    this.x = x;
    this.y = y;
    view = 90;
    pitch = 9;
    fixedSize = false;
    sz = 0;
    dir = 1;
    YawSet(90);
  }
  protected override float YawGoal { get { return 90; } }
  protected override bool Stuck { get { return true; } }
  // a toy of his that has come along and stands next to him
  public string[] beside = new string[2];
  public float Tall { get { return kind == "box" ? 27 : kind == "tent" ? 25 : framed ? 30 : 23; } }
  // loft: 0..1, bucket and cups are up in the air (it falls). sy: where they sit, for what lies in front of them: without it a row
  // of the seat was drawn over their legs
  public override void Tick(float dt) {
    sx = sz = 0;
    sy = -High / UK;
    jolt = Math.Max(0, jolt - dt * 2.2f);
    for (int i = 0; i < 2; i++) dent[i] = Math.Max(0, dent[i] - dt * 3);
    if (kind == "air" && !free) gone = true;
  }
  public void Sink(int side) { dent[side < 0 ? 0 : 1] = 1; }
  public V Pop() { return At(0, Top - 8.4f, 3.2f); }
  float Top {
    get {
      return kind == "couch" ? -7.2f : kind == "car" ? -11 : kind == "tub" ? -13 : kind == "box" ? -4.8f
          : kind == "tent" ? -MATTRESS : Under;
    }
  }
  // nobody on it any more: it falls to the floor, folds up and is gone
  int hits;
  double folds;
  public override void Loose(float dt) {
    // what has carried them goes on up without them
    if (kind == "air") {
      vy -= 210 * s * dt;
      y += vy * dt;
      x += 16 * s * dt * (float)Math.Sin(freeAge * 3);
      if (lift == "rotor") tilt += 30 * dt;
      if (y < mon.scr.Top - 30 * u || freeAge > 5) gone = true;
      return;
    }
    float gy = mon.ground;
    lift = null;
    if (y < gy) {
      vy += 1000 * s * dt;
      y += vy * dt;
      x += vx * dt;
      tilt += vx * dt * 0.02f;
      if (y >= gy) {
        y = gy;
        if (hits++ < 2 && vy > 120 * s) {
          vy *= -0.24f;
          vx *= 0.4f;
          Puffs(5, 16);
        } else vy = 0;
      }
      return;
    }
    tilt *= Math.Max(0, 1 - dt * 8);
    if (folds == 0) folds = K.tNow + 1.6;
    double e = K.tNow - folds;
    if (e < 0) return;
    grow = Math.Max(0.02f, 1 - Buddy.Ease((float)(e / 0.45)));
    if (e > 0.45) {
      Puffs(7, 8);
      gone = true;
    }
  }
  public override void Ride(float dx, float dy, float was) { }
  public override void Adrift() { }
  public override float ShadowW { get { return 0; } }

  static Mat M(string h) { return Mat.Of(h, 0); }
  static float S(double a) { return (float)Math.Sin(a); }
  static float C(double a) { return (float)Math.Cos(a); }
  static readonly Mat[][] CLOTH = { new Mat[] { M("#C8394C"), M("#9C2438"), M("#E0596A") },
      new Mat[] { M("#2F8F8A"), M("#1F6B6B"), M("#4FB3AA") }, new Mat[] { M("#7A5BC0"), M("#583F96"), M("#9B7FDB") },
      new Mat[] { M("#3F6FC4"), M("#2B4F96"), M("#6B95E0") } };
  static readonly Mat PLAID1 = M("#3E7CC9"), PLAID2 = M("#F2E6C8"), PLAID3 = M("#D8544F"), CARD = M("#C99A62"),
      CARD2 = M("#A97B48"), CARD3 = M("#E0B884"), SEAM = Mat.Glow("#5B3F24"), FOAM =
      Mat.Steps("#A9BBD6", "#C9D7EA", "#E3ECF7", "#F6FAFF", "#FFFFFF", "#FFFFFF", 0), BRASS = Props.GOLD, LEG =
      M("#6B4226");
  static readonly Mat CORN = M("#FFF0C2"), CORN2 = M("#FFD98A");
  void B(Mat m, float x0, float y0, float z0, float x1, float y1, float z1) { Kit.Box(m, x0, y0, z0, x1, y1, z1); }
  // a box with soft edges: three boxes, each a little smaller in one direction
  void Soft(Mat m, float x0, float y0, float z0, float x1, float y1, float z1, float r) {
    B(m, x0 + r, y0, z0 + r, x1 - r, y1, z1 - r);
    B(m, x0, y0 + r, z0 + r, x1, y1 - r, z1 - r);
    B(m, x0 + r, y0 + r, z0, x1 - r, y1 - r, z1);
  }

  public override void Paint() {
    float w = K == null ? 0 : (float)(K.tNow % 1000), j = jolt > 0 ? 0.7f * S(w * 46) * jolt : 0;
    if (j != 0) Kit.TurnZ(j);
    if (up < 1) {
      Kit.Move(0, 0, 0);
      Kit.Grow(Math.Max(0.02f, up));
    }
    switch (kind) {
      case "air":
        break;
      case "couch":
        Sofa();
        break;
      case "own":
      case "picnic":
      case "pillows":
      case "swing":
      case "hammock":
        Seats(w);
        break;
      case "box":
        Cinema(w);
        break;
      case "car":
        Car(w);
        break;
      case "tent":
        Tent(w);
        break;
      case "tub":
        Tub(w);
        break;
      default:
        Rug();
        break;
    }
    if (kind != "air") Extras(w);
    for (int i = 0; i < 2; i++) if (beside[i] != null && kind != "air") ToySeat.Stand(beside[i], i == 0 ? -1 : 1, w);
    if (lift != null) Lift(w);
  }
  void Sofa() {
    Mat[] c = CLOTH[colour % CLOTH.Length];
    Mat a = c[0], d = c[1], h = c[2];
    for (int i = -1; i < 2; i += 2) {
      B(LEG, i * 25 - 1.2f, -1.8f, -3, i * 25 + 1.2f, 0, -1);
      B(LEG, i * 25 - 1.2f, -1.8f, -13, i * 25 + 1.2f, 0, -11);
    }
    // the frame, its long front edge, and what is seen between the two cushions
    B(d, -27, -4.2f, -14, 27, -1.6f, -1.2f);
    B(d, -1, -6.0f, -12, 1, -4, -1.6f);
    B(d, -1.8f, -24.9f, -16, 1.8f, -5, -13.3f);
    for (int i = 0; i < 2; i++) {
      float x0 = i == 0 ? -26.4f : 0.4f, q = 1.1f * dent[i];
      Soft(a, x0, -7.2f + q, -12.5f, x0 + 26, -4.0f, -0.9f, 0.8f);
    }
    for (int i = 0; i < 2; i++) {
      float x0 = i == 0 ? -26.4f : 0.4f;
      Soft(a, x0, -24.5f, -16.5f, x0 + 26, -4.2f, -12.8f, 1.2f);
      Kit.Dot(d, x0 + 13, -17.5f, -12.6f, 1, 1, 3, 1.2f);
      Kit.Dot(d, x0 + 6, -21.5f, -12.6f, 1, 1, 3, 1.2f);
      Kit.Dot(d, x0 + 20, -21.5f, -12.6f, 1, 1, 3, 1.2f);
    }
    // the roll along the top
    Kit.Pipe(h, 1.3f, 1.3f, -25.6f, -24.9f, -14.8f, 25.6f, -24.9f, -14.8f);
    for (int i = -1; i < 2; i += 2) {
      float x0 = i * 29.2f;
      Soft(a, x0 - 3, -11.6f, -16, x0 + 3, -1.4f, 1.4f, 0.9f);
      Kit.Push();
      Kit.Move(x0, -12.2f, -7);
      Kit.TurnX(90);
      Kit.Lathe(h, new float[] { -8.8f, 3.3f, 8.8f, 3.3f }, null, false, 18);
      Kit.Pop();
      Kit.Dot(d, x0, -12.2f, 2.2f, 2, 2, 3, 1.4f);
    }
  }
  void Rug() {
    if (kind == "floor") return;
    for (int i = -1; i < 2; i += 2) {
      Kit.Push();
      Kit.Move(i * SIT / UK2 + i * 1.5f, 0, -2);
      Soft(i < 0 ? PLAID1 : PLAID3, -13, -2.4f, -6, 13, 0, 3, 1.1f);
      Kit.Pop();
    }
  }
  const float UK2 = UK;
  // a big cardboard box, a hole in its front, a curtain and a row of lights
  void Cinema(float w) {
    B(CARD2, -31, -3, -14, 31, 0, -1);
    B(CARD2, -31, -31, -15, 31, 0, -13.5f);
    B(CARD, -32, -31, -14, -29.6f, 0, 2.5f);
    B(CARD, 29.6f, -31, -14, 32, 0, 2.5f);
    B(CARD, -32, -33.5f, -14, 32, -30, 3);
    B(CARD3, -32, -4.8f, -2.2f, 32, 0, -1.0f);
    B(CARD3, -34, -34.5f, 2.6f, 34, -29.5f, 3.6f);
    for (int i = -8; i < 9; i++)
      Kit.Dot(((int)(w * 3) + i + 40) % 3 == 0 ? Props.LIGHT : Mat.Glow("#F6C445"), i * 3.9f, -32, 3.8f, 1, 1, 3,
          1.6f);
    for (int i = 0; i < 5; i++)
      B(i % 2 == 0 ? SEAM : CARD2, -8 + i * 3.6f, -1.8f, -1.1f, -6 + i * 3.6f, -1.0f, -0.8f);
    float open = 1 - 0.86f * curtain;
    for (int i = -1; i < 2; i += 2)
      for (int n = 0; n < 5; n++) {
        float a = i * (29.4f - n * 5.9f * open - 0.3f), z = 1.6f + 0.5f * (n % 2);
        B(n % 2 == 0 ? CLOTH[0][0] : CLOTH[0][1], Math.Min(a, a - i * (1 + 5.2f * open)), -30, z,
            Math.Max(a, a - i * (1 + 5.2f * open)), -4.4f, z + 0.6f);
      }
  }
  // an open car, seen from the side. It never goes anywhere
  void Car(float w) {
    Mat a = Props.LRED, d = Props.WINE;
    Soft(a, -34, -10.7f, -14, 34, -3, -0.8f, 1.6f);
    B(d, -26, -11.5f, -12, 25, -10, -1);
    B(CLOTH[2][1], -25, -18, -13, -21, -8, -2);
    B(CLOTH[2][1], 0.5f, -17, -13, 3, -8, -4);
    B(Props.STEEL, -35.5f, -5.4f, -10, -33.5f, -3.4f, -1);
    B(Props.STEEL, 33.5f, -5.4f, -10, 35.5f, -3.4f, -1);
    Kit.Pipe(Props.STEEL, 0.6f, 0.6f, 25, -10.5f, -6, 28.5f, -19, -6);
    Kit.Glass(0.35f, 0.5f);
    B(Props.PANE, 26, -18.5f, -11, 27.6f, -10.5f, 0);
    Kit.Glass(0);
    Kit.Ball(lamp > 0 ? Props.LIGHT : Props.WARM, 34, -8.6f, -2.0f, 1.4f, 1.7f, 1.7f);
    Kit.Box(Props.STEEL, -20, -5.2f, -0.9f, 20, -4.5f, -0.6f);
    for (int i = -1; i < 2; i += 2) B(Props.WINE, i * 1.2f - 0.3f, -10, -0.9f, i * 1.2f + 0.3f, -3.4f, -0.6f);
    for (int i = -1; i < 2; i += 2) {
      Kit.Push();
      Kit.Move(i * 28, -4.6f, -0.6f);
      Kit.TurnZ(wheels);
      Kit.TurnX(90);
      Kit.Lathe(Props.BLACK, new float[] { -1.4f, 4.8f, 1.4f, 4.8f }, null, false, 22);
      Kit.Lathe(Props.STEEL, new float[] { -1.7f, 2.4f, 1.7f, 2.4f }, null, false, 12);
      Kit.Pop();
    }
  }
  // two sticks and a blanket over them
  void Tent(float w) {
    for (int i = -1; i < 2; i += 2) Kit.Pipe(Props.PINE, 0.8f, 0.8f, i * 30, 0, -4, i * 27.5f, -27, -4);
    float sag = 0.5f * S(w * 1.3);
    for (int n = 0; n < 12; n++) {
      float a = -30 + n * 5, z = (n + 0.5f - 6) / 6, y0 = -28 + 3.0f * (1 - z * z) + sag * (1 - z * z);
      B(n % 2 == 0 ? PLAID1 : PLAID2, a, y0, -14, a + 5, y0 + 1.6f, 1.8f);
      B(n % 2 == 0 ? PLAID1 : PLAID2, a, y0, 1.4f, a + 5, y0 + 4.4f - (n % 2) * 1.2f, 2.2f);
    }
    B(CLOTH[2][1], -29, -24, -15, 29, 0, -14);
    for (int i = 0; i < 9; i++)
      Kit.Dot(Mat.Glow("#FFE27A"), -26 + i * 6.5f, -21 + 5 * S(i * 2.1), -13.8f, 1, 1, 3,
          (int)(w * 1.5 + i * 0.7) % 3 == 0 ? 0.5f : 1.4f);
    Soft(PLAID3, -27, -MATTRESS, -11, 27, 0, -0.9f, 0.7f);
    B(PLAID2, -26.6f, -1.6f, -1.2f, 26.6f, -0.9f, -0.7f);
  }
  // a bath tub full of foam
  void Tub(float w) {
    Mat a = Props.LWHITE;
    for (int i = -1; i < 2; i += 2) Kit.Ball(BRASS, i * 22, -1.4f, 0, 2.4f, 1.6f, 2.4f);
    Soft(a, -31, -11.5f, 0.6f, 31, -2, 3.4f, 1.3f);
    Soft(a, -31, -11.5f, -14, 31, -2, -12, 1.3f);
    B(a, -32, -11.5f, -13, -29, -3, 3);
    B(a, 29, -11.5f, -13, 32, -3, 3);
    Kit.Pipe(a, 1.2f, 1.2f, -32, -12, 3, 32, -12, 3);
    Kit.Pipe(BRASS, 0.9f, 0.9f, 31, -12, -6, 31, -18, -6, 27, -18.5f, -6, 26.6f, -16, -6);
    for (int n = 0; n < 17; n++) {
      float a0 = -27 + n * 3.4f, r = (2.3f + 1.1f * Math.Abs(S(n * 2.7))) * foam, bob = 0.5f * S(w * 1.7 + n);
      Kit.Ball(FOAM, a0, -12.2f + bob, n % 2 == 0 ? 0.8f : -4, r, r * 0.86f, r);
    }
    // their feet, on the rim
    for (int i = 0; i < 4; i++) {
      float x = (i < 2 ? -1 : 1) * SIT / UK + (i % 2 == 0 ? -4.6f : 4.6f), up =
          0.7f * Math.Max(0, S(w * 2.1 + i * 1.7));
      B(Props.CLAWD, x - 1.4f, -14.6f - up, 2.4f, x + 1.4f, -11.4f - up, 4.8f);
    }
  }
  void Extras(float w) {
    float top = Top;
    if (pop > 0) {
      Kit.Push();
      Kit.Move(0, top - 5 * loft, 3.2f);
      if (loft > 0) Kit.TurnZ(9 * loft * S(w * 11));
      Kit.Grow(0.9f);
      Bucket(Math.Min(1, pop));
      Kit.Pop();
    }
    if (cups > 0 && (kind == "couch" || kind == "tub" || kind == "car" || kind == "tent" || kind == "floor"))
      for (int i = -1; i < 2; i += 2) {
        float cx = kind == "couch" ? i * 29.2f : i * 27, cy = kind == "couch" ? -15.4f : kind == "tub" ? -13 : top;
        Kit.Push();
        Kit.Move(cx, cy - 6 * loft, 1);
        if (loft > 0) Kit.TurnZ(-i * 14 * loft);
        Kit.Grow(cups);
        Kit.Lathe(i < 0 ? Props.LRED : Props.LBLUE, new float[] { 0, 1.7f, -5.4f, 2.4f }, null, false, 16);
        Kit.Lathe(Props.WHITE, new float[] { -5.4f, 2.6f, -6.2f, 2.5f }, null, false, 16);
        Kit.Pipe(i < 0 ? Props.WHITE : Props.YELLOW, 0.45f, 0.45f, 0.3f, -6, 0, 1.0f, -9, 0, 2.6f, -9.8f, 0);
        Kit.Pop();
      }
    if (duck > 0) {
      Kit.Push();
      Kit.Move(kind == "couch" ? 0 : 0, (kind == "couch" ? -26 : kind == "picnic" ? -1 : kind == "pillows" ? -9
          : top - 1) - 1.5f * Math.Abs(S(w * 9)) * (duck > 1 ? 1 : 0), kind == "couch" ? -13 : kind == "picnic" ? -12
          : kind == "pillows" ? -11 : 3);
      Kit.Grow(Math.Min(1, duck) * 0.62f);
      Kit.TurnY(-24);
      Things.Duck(1, 0, false, false);
      Kit.Pop();
    }
    // over both their laps, as high as they have pulled it up
    if (blanket > 0) {
      float h = 9.5f * blanket, y0 = top - h + 1.5f, foot = kind == "couch" ? 1.5f : kind == "pillows" ? 3 : 0.5f;
      for (int n = 0; n < 10; n++) {
        float a = -24 + n * 4.8f, wv = 0.5f * S(n * 1.9 + w * 0.8), y = y0 +
            1.0f * Math.Abs(S(n * 0.63)) - (n < 2 || n > 7 ? -1.2f : 0) + wv;
        Mat m = n % 3 == 0 ? PLAID3 : n % 3 == 1 ? PLAID1 : PLAID2;
        B(m, a, y, 1.6f, a + 4.8f, top + foot, 3.0f + 0.3f * (n % 2));
        B(PLAID2, a, y + h * 0.42f, 3.1f, a + 4.8f, y + h * 0.42f + 1.0f, 3.5f);
      }
    }
    // a bed sheet behind them, for the shadow play
    if (sheet > 0) {
      float h = 40 * sheet;
      for (int i = -1; i < 2; i += 2) Kit.Pipe(Props.PINE, 0.7f, 0.7f, i * 24, 0, -18, i * 24, -h - 9, -18);
      B(Mat.Glow("#FFF6DC"), -23, -h - 8, -18.4f, 23, -8, -18);
      if (shape > 0 && sheet > 0.9f) {
        Kit.Push();
        Kit.Move(4 * S(w * 2.2), -27 - 1.2f * Math.Abs(S(w * 5)), -17);
        Kit.Card(SHADOWS[(shape - 1) % SHADOWS.Length], 0.3f, 0.2f);
        Kit.Pop();
      }
    }
  }
  // what the two of them make with their paws: a rabbit, a dragon, a bird, a big fish
  static readonly string[] SHADOWS = { "....ii....ii......./....iii..iii......./.....ii..ii......../.....iiiiii......../....iiiiiiii......./....ii.iiiiiiiii.../....iiiiiiiiiiiiii./.....iiiiiiiiiiiiii/.....iiiiiiiiiiiiii/.....iiii....iiiii.",
    ".iiii.............../ii.iii..i..i..i...../iiiiiiiiiiiiiiii..../.....iiiiiiiiiiiii.../ii.iii.iiiiiiiiiiii./.iiii...iii...iii.iii/........iii...iii...i",
    "ii..............ii/iiii..........iiii/.iiiii......iiiii./...iiiii..iiiii.../.....iiiiiiii...../.......iiii......./........iiii....../.........ii.......",
    ".......ii........../.....iiiiii......ii/...iiiiiiiiii..iii./..ii.iiiiiiiiiiiii./.iiiiiiiiiiiiiiii.../....iiiiiiiiiiiiii./...iiiiiiiiiii..iii./.....iiiiii......ii" };
  public static void Bucket(float a) {
    Kit.Lathe(null, new float[] { 0, 3.6f, -7.4f, 4.8f }, delegate(float u0, float v, float f) {
      return (u0 * 10 + 100) % 1 < 0.5f ? Props.RED : Props.WHITE;
    }, false, 20);
    Kit.Lathe(CORN2, new float[] { -7.2f, 4.6f, -7.3f, 0.1f });
    int n = (int)Math.Round(17 * a);
    for (int i = 0; i < n; i++) {
      float q = i * 2.39996f, r = i < 10 ? 3.5f : i < 15 ? 1.9f : 0.4f, h =
          -7.4f - (i < 10 ? 0.5f : i < 15 ? 2.0f : 3.0f);
      Kit.join = i > 0;
      Kit.Ball(i % 3 == 0 ? CORN2 : CORN, r * C(q), h, r * S(q), 1.5f, 1.35f, 1.5f);
    }
    Kit.join = false;
  }
  void Lift(float w) {
    if (kind == "own" || was == "own") {
      LiftOwn(w);
      return;
    }
    float gy = Grip;
    switch (lift) {
      case "balloons":
        for (int i = 0; i < 5; i++) {
          float bx = -26 + i * 13 + 1.2f * S(w * 1.4 + i), by = -52 - 7 * (i % 2) + 1.2f * S(w * 1.9 + i * 2), tx =
              i < 2 ? -29 : i > 2 ? 29 : 0;
          Kit.Path(Props.WHITE, 1, 3, new float[] { tx, i == 2 ? (gy < -10 ? -25 : gy) : gy, i == 2 ? -15 : -6, bx,
              by + 9, -8 });
          Kit.Ball(Props.GAY[i], bx, by, -8, 6.2f, 7.4f, 6.2f);
          Kit.Ball(Props.GAY[i], bx, by + 7.6f, -8, 1.1f, 1, 1.1f);
          Kit.Dot(Props.LIGHT, bx - 2.4f, by - 3, -1.8f, 1, 2, 3, 1.3f);
        }
        break;
      case "rockets":
        for (int i = -1; i < 2; i += 2) {
          Kit.Push();
          Kit.Move(i * 35, -3, -4);
          Kit.Lathe(Props.STEEL, new float[] { 0, 2.8f, -10, 2.8f, -14, 0.2f }, null, false, 16);
          Kit.Lathe(Props.RED, new float[] { -10, 2.9f, -14.4f, 0.3f }, null, false, 16);
          Kit.Move(0, 1, 0);
          Kit.TurnX(180);
          Props.Fire(9 + 2 * S(w * 30 + i), 2.6f, w);
          Kit.Pop();
        }
        break;
      case "rotor":
        {
          Kit.Pipe(Props.STEEL, 0.9f, 0.9f, 0, -25, -15, 0, -42, -15);
          float a = w * 1500;
          Kit.Push();
          Kit.Move(0, -42, -15);
          Kit.TurnY(a);
          B(Props.GREY, -30, -0.6f, -1.4f, 30, 0.4f, 1.4f);
          Kit.Pop();
          Kit.Ball(Props.RED, 0, -42.6f, -15, 2, 1.6f, 2);
          break;
        }
      case "chute":
        for (int n = 0; n < 9; n++) {
          float q = (n - 4) / 4.5f, bx = q * 27, by = -50 - 12 * (float)Math.Sqrt(Math.Max(0, 1 - q * q));
          Kit.Path(Props.WHITE, 1, 3, new float[] { q < 0 ? -29 : 29, gy, -6, bx, -48, -6 });
          Kit.Box(n % 2 == 0 ? Props.RED : Props.WHITE, bx - 3.3f, by, -14, bx + 3.3f, -47.5f, 2);
        }
        break;
    }
  }
}
