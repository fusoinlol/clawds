// Part of the self-test: arms and legs always meet the body.
// He is drawn with arms and legs in marker colours; then every pixel that can be reached from the body is ticked off.
// What is left of an arm or a leg hangs in the air. Tried in poses put together by hand, also ones no act has yet.
// Old C# (about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

partial class Buddy {
  // Plain: without the things he wears and holds
  static bool Plain;
  int[] seenPx, todo;
  static int LimbAt(int v) {
    int id = ((v >> 16) & 255) - 1;
    return (v & 0xFFFF) == 0x00FF && ((uint)v >> 24) == 255 && id >= 0 && id < 6 ? id : -1;
  }

  public void Adrift(out int arms, out int legs) {
    Mark = Plain = true;
    try {
      Render();
    } finally {
      Mark = Plain = false;
    }
    int S = SZ, n = 0;
    arms = legs = 0;
    if (seenPx == null || seenPx.Length != S * S) {
      seenPx = new int[S * S];
      todo = new int[S * S];
    }
    Array.Clear(seenPx, 0, S * S);
    for (int y = Math.Max(0, oT); y <= oB; y++)
      for (int x = Math.Max(0, oL); x <= oR; x++) {
        int i = y * S + x;
        if ((uint)outPx[i] >> 24 != 0 && LimbAt(outPx[i]) < 0) {
          seenPx[i] = 1;
          todo[n++] = i;
        }
      }
    while (n > 0) {
      int i = todo[--n], x = i % S, y = i / S;
      for (int k = 0; k < 4; k++) {
        int X1 = x + (k == 0 ? 1 : k == 1 ? -1 : 0), Y1 = y + (k == 2 ? 1 : k == 3 ? -1 : 0), j = Y1 * S + X1;
        if (X1 < 0 || Y1 < 0 || X1 >= S || Y1 >= S || seenPx[j] != 0 || (uint)outPx[j] >> 24 == 0) continue;
        seenPx[j] = 1;
        todo[n++] = j;
      }
    }
    for (int y = Math.Max(0, oT); y <= oB; y++)
      for (int x = Math.Max(0, oL); x <= oR; x++) {
        int i = y * S + x, id = LimbAt(outPx[i]);
        if (id >= 0 && seenPx[i] == 0) {
          if (id > 3) arms++;
          else legs++;
        }
      }
  }

  // one pose: turned, squashed, leaning; the front hand at a spot (k = how far it got there), or both arms free (k = 0: up at y, forward x)
  public void PoseBy(int d, float turn, float squash, float lean, float x, float y, float k, bool front) {
    dir = d;
    yaw.Snap(turn);
    rot.Snap(lean);
    sX = squash;
    sY = 1 / (squash * squash);
    P.on0 = P.on1 = false;
    hb[0] = hb[1] = 0;
    P.front = front;
    armZ[0].Snap(0);
    armZ[1].Snap(0);
    armH[0].Snap(4.5f * sY);
    armH[1].Snap(4.5f * sY);
    if (k <= 0) {
      for (int i = 0; i < 2; i++) {
        armH[i].Snap(Cl(-y, 1.5f, 9 * sY - 0.5f));
        armZ[i].Snap(x);
      }
      return;
    }
    V a = OnBody(x, y), b = OnBody(-x, y);
    P.w1 = new PointF(a.x, a.y);
    P.w0 = new PointF(b.x, b.y);
    hb[0] = hb[1] = k;
  }
}

static class LimbTest {
  // "" = all well; how many poses were looked at comes back in <poses>
  public static string Run(out int poses) {
    poses = 0;
    int arms = 0, legs = 0;
    string first = "";
    foreach (float mm in new float[] { 0.277f, 0.18f, 0.226f, 0.12f }) {
      // millimetres in a pixel: an ordinary screen, a sharp one, a small laptop, a very sharp one
      Buddy a = Standing(mm);
      foreach (int d in new int[] { 1, -1 })
        foreach (float q in new float[] { 0.86f, 0.95f, 1, 1.06f, 1.2f })
          for (int turn = 0; turn < 360; turn += 30)
            foreach (float lean in new float[] { 0, 12 })
              for (int c = 0; c < 18; c++) {
                float x, y, k;
                if (c < 16) {
                  x = -13 + c % 8 * 3.7f;
                  y = c < 8 ? -3 : -8;
                  k = c % 3 == 0 ? 0.6f : 1;
                } else {
                  x = 0;
                  y = c == 16 ? -4.5f : -9;
                  k = 0;
                }
                int la, ll;
                a.PoseBy(d, turn, q, lean, x, y, k, c % 2 == 0);
                a.Adrift(out la, out ll);
                poses++;
                if (la > 0) arms++;
                if (ll > 0) legs++;
                if (la + ll > 0 && first.Length < 600)
                  first += string.Format(CultureInfo.InvariantCulture,
                      "\r\n          {0}: turned {1}, squashed {2:0.00}, leaning {3}, hand at {4:0.0} {5:0.0}, looking {6}, {7} mm",
                      la > 0 ? "arm" : "leg", turn, q, lean, x, y, d > 0 ? "right" : "left", mm);
              }
    }
    return arms + legs == 0 ? "" : ": " + arms + " with an arm in the air, " + legs + " with a leg in the air" +
        first;
  }
  // one of them, up and standing still
  static Buddy Standing(float mm) {
    PetHost.Scenario sc =
        PetHost.Parse("life rich\nappear -9\ndate 2026-06-15 14:00\nclean 1\ncursor 0 1000 200\nend 999\ncfg \"talk\":false\nat 0 500\n");
    sc.W.mm = mm;
    PetBrain b = PetHost.MakeBrain(sc);
    int ci = 0;
    double ping = -9;
    List<double[]> music = new List<double[]>();
    for (double t = -0.5; t < 0.6; t += 1 / 60.0) {
      sc.W.Advance(t);
      PetHost.Feed(sc, b, t, ref ci, ref ping, music);
      b.Step(sc.W.Now, 1 / 60f);
    }
    b.A.Abort();
    b.A.P.Reset();
    for (int i = 0; i < 90; i++) b.A.Body(1 / 60f);
    return b.A;
  }
}
