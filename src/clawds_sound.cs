// Clawds: hears the beat of what the PC plays, so that they can dance to it. A small program of its own (Clawds.exe sound), that only runs
// while one of them is on the screen and "dance" is on. Nothing is recorded: every hundredth of a second of sound becomes two numbers (how
// loud, how much bass), the last eight seconds of those numbers are in memory, and out of them comes one thing: when the next beat is.
//   prints   beat <on> <locked> <seconds a beat> <time of the last beat> <its number> <how sure> <loud now> <a loud part>
// Talking, a film or a game do not make them dance: only a steady beat does, one that has held for some seconds.
// Old C# (about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

// loudness in, beats out. All times are seconds
class BeatTracker {
  const int N = 800;
  readonly float[] onset = new float[N], onsetB = new float[N], tempo = new float[101];
  int at, since, curL, warm, votes, lockScore;
  double prevB, prevBb, prevR;
  public bool On, Locked;
  public double LockedAt, Beat, Next, Period = 0.6, Conf, Env, Hype;
  public long Count;
  double slow, lng, voteDiff = 99, driftT, relockT;
  readonly List<double> drift = new List<double>();
  readonly List<double[]> wide = new List<double[]>();
  readonly Queue<bool> clear = new Queue<bool>();
  void Unlock() {
    lockScore = 0;
    Locked = false;
    driftT = 0;
    clear.Clear();
  }

  // one hundredth of a second: how loud, how much bass
  public void Level(double r, double b, double t) {
    if (lng == 0 && r > 0) slow = lng = Env = r;
    Env += (r - Env) * (r > Env ? 0.5 : 0.08);
    slow += (r - slow) * 0.01;
    lng += (r - lng) * 0.0012;
    On = lng > 0.004;
    warm = On && r > 0 ? warm + 1 : On ? warm : 0;
    double o = Math.Max(0, b - prevB) * 2 + Math.Max(0, r - prevR);
    prevB = b;
    prevR = r;
    onsetB[at % N] = (float)Math.Max(0, b - prevBb);
    prevBb = b;
    onset[at++ % N] = (float)o;
    if (++since >= 50) {
      since = 0;
      Track(t);
    }
    if (Conf > 0 && Next > 0 && t >= Next) {
      Beat = Next;
      Count++;
      Next += Period;
      if (t - Beat > Period) {
        Beat = t;
        Next = t + Period;
      }
    }
    double ratio = slow / Math.Max(0.005, lng);
    Hype += ((ratio > 1.12 ? 1 : 0) - Hype) * 0.008;
  }

  // the tempo: how well the last eight seconds fit onto themselves, moved by one beat. Then where the beats lie
  void Track(double t) {
    float[] x = new float[N];
    double mean = 0, energy = 0;
    for (int i = 0; i < N; i++) {
      x[i] = onset[(at + i) % N];
      mean += x[i];
    }
    mean /= N;
    for (int i = 0; i < N; i++) {
      x[i] -= (float)mean;
      energy += x[i] * x[i];
    }
    // silence: the old song is forgotten
    if (energy < 1e-6 || !On) {
      Conf = 0;
      Unlock();
      Array.Clear(tempo, 0, tempo.Length);
      curL = 0;
      Next = 0;
      return;
    }
    for (int L = 30; L <= 100; L++) {
      double a = Fit(x, L), bpm = 6000.0 / L, w = Math.Exp(-0.5 * Math.Pow(Math.Log(bpm / 105, 2) / 0.8, 2));
      tempo[L] = (float)(tempo[L] * 0.965 + Math.Max(0, a / energy) * w);
    }
    int best = 30;
    for (int L = 31; L <= 100; L++) if (tempo[L] > tempo[best]) best = L;
    // stays with a tempo until another one is clearly better
    if (curL > 0 && tempo[curL] > 0) {
      double ratio = curL / (double)best;
      bool kin = false;
      foreach (double r in new double[] { 4 / 3.0, 0.75, 1.5, 2 / 3.0 })
        if (Math.Abs(ratio - r) / r < 0.04) kin = true;
      if (tempo[best] < tempo[curL] * (kin ? 2 : 1.25)) best = curL;
      else curL = best;
    } else curL = best;
    double l0 = best + Peak(tempo[Math.Max(30, best - 1)], tempo[best], tempo[Math.Min(100, best + 1)]), sw = 0, sl =
        0;
    // the same beat measured over two, three, four beats: finer
    for (int k = 1; k <= 4; k++) {
      int c = (int)Math.Round(l0 * k);
      if (c + 4 >= N / 2) break;
      int bi = c;
      double bv = double.NegativeInfinity;
      for (int d = -3; d <= 3; d++) {
        double v = Fit(x, c + d);
        if (v > bv) {
          bv = v;
          bi = c + d;
        }
      }
      sw += k;
      sl += bi + Peak(Fit(x, bi - 1), bv, Fit(x, bi + 1));
    }
    // 65 to 130 beats a minute, that can be danced
    double P = Math.Max(0.3, Math.Min(1, (sw > 0 ? sl / sw : l0) / 100));
    while (P < 0.46) P *= 2;
    while (P > 0.93) P /= 2;
    double sum = 0;
    for (int k = 30; k <= 100; k++) sum += tempo[k];
    Conf = warm < 300 ? 0 : Math.Min(1, tempo[best] / (sum / 71) / 3);
    Period = Math.Abs(P - Period) / Period < 0.05 ? Period * 0.8 + P * 0.2 : P;
    if (Conf <= 0) return;

    // 1 = every beat is like the one before; a voice stays under 0.17, songs are far over it
    double fits = 0;
    int most = 0;
    for (int k = 1; k <= 4; k++) {
      int g = (int)Math.Round(Period * 100 * k);
      if (g > N / 2) break;
      double v = -9;
      for (int d = -2; d <= 2; d++) v = Math.Max(v, Fit(x, g + d) * N / (N - g) / energy);
      fits += v;
      most++;
    }
    fits /= most;
    int Li = (int)Math.Round(Period * 100);
    double[] comb = new double[Li];
    for (int phi = 0; phi < Li; phi++)
      for (int k = 0; N - 1 - phi - k * Li >= 0; k++) {
        int i = N - 1 - phi - k * Li;
        comb[phi] += Math.Max(0, x[i] + mean) * Math.Exp(-k * 0.12);
      }
    int bp = 0;
    double top = -1;
    for (int phi = 0; phi < Li; phi++) {
      double v = Around(comb, phi);
      if (v > top) {
        top = v;
        bp = phi;
      }
    }
    double clarity = top / Math.Max(1e-9, Around(comb, bp + Li / 2)), last = t - bp / 100.0;
    if (Next == 0) {
      Beat = last;
      Next = last + Period;
      return;
    }
    double diff = (last - Beat) % Period;
    if (diff > Period / 2) diff -= Period;
    if (diff < -Period / 2) diff += Period;
    // a fast even drum: every second one is a beat, no matter which
    if (clarity < 1.15 && fits > 0.4) {
      double h = Period / 2;
      if (diff > h / 2) diff -= h;
      else if (diff < -h / 2) diff += h;
      clarity = 1.2;
    }
    // the beat is gone, although it is not silent: somebody talks
    bool good = fits > 0.17 && clarity >= 1.15 && Math.Abs(diff) < 0.12 * Period;
    clear.Enqueue(good);
    if (clear.Count > 40) clear.Dequeue();
    if (Locked && clear.Count == 40) {
      int c = 0;
      foreach (bool q in clear) if (q) c++;
      if (c < 12) {
        Unlock();
        return;
      }
    }
    if (clarity < 1.15) return;
    if (!Locked) {
      lockScore = good ? lockScore + 1 : Math.Max(0, lockScore - 2);
      if (lockScore >= 6) {
        Locked = true;
        LockedAt = t;
      }
    }
    if (Locked) {
      Hold(diff, clarity, t);
      return;
    }
    if (good) {
      Next += diff * 0.35;
      votes = 0;
      return;
    }
    votes = Math.Abs(diff - voteDiff) < 0.06 ? votes + 1 : 1;
    voteDiff = diff;
    bool half = Math.Abs(Math.Abs(diff) - Period / 2) < 0.15 * Period;
    if (votes >= (half ? 6 : 3)) {
      Next += diff;
      votes = 0;
    }
  }
  // once it is sure, the clock is trusted: a little nudge every five seconds, a jump only if most of the last fifteen say the same
  void Hold(double diff, double clarity, double t) {
    if (driftT == 0) {
      driftT = relockT = t;
      drift.Clear();
      wide.Clear();
    }
    if (clarity >= 1.4) {
      wide.Add(new double[] { t, diff });
      if (Math.Abs(diff) < 0.15 * Period) drift.Add(diff);
    }
    while (wide.Count > 0 && t - wide[0][0] > 15) wide.RemoveAt(0);
    if (t - driftT >= 5) {
      if (drift.Count >= 4) Next += Middle(drift) * 0.6;
      drift.Clear();
      driftT = t;
    }
    if (t - relockT < 5) return;
    relockT = t;
    int most = 0;
    double where = 0;
    foreach (double[] c in wide) {
      int n = 0;
      foreach (double[] d in wide) if (Math.Abs(d[1] - c[1]) < 0.04) n++;
      if (n > most) {
        most = n;
        where = c[1];
      }
    }
    if (wide.Count >= 10 && most >= 0.7 * wide.Count && Math.Abs(where) > 0.15 * Period) {
      List<double> near = new List<double>();
      foreach (double[] d in wide) if (Math.Abs(d[1] - where) < 0.04) near.Add(d[1]);
      Next += Middle(near);
      wide.Clear();
    }
  }
  static double Middle(List<double> l) {
    List<double> s = new List<double>(l);
    s.Sort();
    return s[s.Count / 2];
  }
  static double Fit(float[] x, int lag) {
    double a = 0;
    for (int i = lag; i < x.Length; i++) a += x[i] * x[i - lag];
    return a;
  }
  static double Peak(double a, double b, double c) {
    double d = a - 2 * b + c;
    return d < 0 ? Math.Max(-1, Math.Min(1, 0.5 * (a - c) / d)) : 0;
  }
  static double Around(double[] c, int i) {
    double v = 0;
    for (int d = -2; d <= 2; d++) v += c[((i + d) % c.Length + c.Length) % c.Length];
    return v;
  }
  // they dance once it has held for five seconds
  public bool Dance(double t) { return On && Locked && Conf > 0 && t - LockedAt > 5; }
  public string Line(double t) {
    CultureInfo c = CultureInfo.InvariantCulture;
    return "beat 1 1 " + Period.ToString("0.0000", c) + " " + Beat.ToString("0.000", c) + " " + Count + " " +
        Conf.ToString("0.00", c) + " " + Math.Min(1, Env).ToString("0.00", c) + " " + Hype.ToString("0.00", c);
  }
  public const string OFF = "beat 0 0 0.6 0 0 0 0 0";

  // for the self-test: made-up sound, no speakers. A drum at 120 beats a minute has to be found and followed; a voice
  // (random bursts) must not make them dance
  public static string Check() {
    string bad = "";
    foreach (int bpm in new int[] { 88, 120, 128, 140, 172 }) {
      BeatTracker k = new BeatTracker();
      double P = 60.0 / bpm, first = -1, worst = 0;
      Random R = new Random(bpm);
      for (int i = 0; i < 6000; i++) {
        double t = 1000 + i * 0.01, ph = (i * 0.01) % P, e = Math.Exp(-ph * 14), r = 0.05 + 0.25 * e +
            0.01 * R.NextDouble();
        k.Level(r, 0.2 * e, t);
        if (k.Dance(t)) {
          if (first < 0) first = t - 1000;
          if (t > 1040) {
            double off = (k.Beat - 1000) % k.Period;
            double real = (k.Beat - 1000) % P;
            real = Math.Min(real, P - real);
            worst = Math.Max(worst, real);
          }
        }
      }
      if (first < 0 || first > 25 || worst > 0.06)
        bad += " " + bpm + " beats: " + (first < 0 ? "not found" : "found after " + first.ToString("0") + " s, " +
            (worst * 1000).ToString("0") + " ms off");
    }
    int dances = 0;
    for (int s = 0; s < 6; s++) {
      BeatTracker k = new BeatTracker();
      Random R = new Random(s);
      double lev = 0, goal = 0;
      for (int i = 0; i < 12000; i++) {
        if (R.Next(14) == 0) goal = R.Next(3) == 0 ? 0.01 : 0.05 + 0.25 * R.NextDouble();
        lev += (goal - lev) * 0.3;
        k.Level(lev + 0.005 * R.NextDouble(), lev * 0.4 * R.NextDouble(), 1000 + i * 0.01);
        if (k.Dance(1000 + i * 0.01)) dances++;
      }
    }
    if (dances > 12000 * 6 * 0.03)
      bad += " they dance to talking, " + (dances / 720.0).ToString("0") + " percent of the time";
    return bad;
  }
}

// this is "Clawds.exe sound"
static class SoundMain {
  static bool said;
  // prints the beat, or once that there is none any more
  static void Tell(BeatTracker k, double t) {
    bool dance = k != null && k.Dance(t);
    if (dance || said) Pipe.Say(dance ? k.Line(t) : BeatTracker.OFF);
    said = dance;
  }
  public static void Run() {
    // the one who started it is gone
    Pipe.Listen(delegate(string line) { if (line == "__eof") Environment.Exit(0); });
    Thread t = new Thread(Loop);
    t.SetApartmentState(ApartmentState.MTA);
    t.Start();
    t.Join();
  }
  static void Loop() {
    while (true) {
      // only a look at the level meter of Windows once a second, until something plays for a while
      int loud = 0;
      while (loud < 2) {
        loud = SoundLevel.Now() > 0.002f ? loud + 1 : 0;
        Thread.Sleep(900);
      }
      BeatTracker k = new BeatTracker();
      double told = 0;
      try {
        SoundBeat.Listen(k.Level, delegate(double t) {
          if (t - told <= 0.25 && t >= told) return;
          told = t;
          Tell(k, t);
        });
      } catch {
      }
      Tell(null, 0);
      Thread.Sleep(2000);
    }
  }
}
