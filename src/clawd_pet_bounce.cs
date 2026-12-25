// Clawd the desktop pet: with music they bounce along, nearly all the time.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;

partial class PetBrain {
  // for the tests: the same hour without it
  public bool noBounce;
  bool sure;
  float loud = 0.3f;
  public bool Bouncy { get { return sure; } }
  void BounceStep(float dt) {
    sure = !noBounce && MusicOn && beatConf >= (sure ? 0.2f : 0.3f) && tNow - beatAnchor < 4;
    loud += (Math.Min(1, beatEnv * 1.4f) - loud) * Math.Min(1, dt * 1.5f);
    A.Bounce(dt, sure, loud);
    B.Bounce(dt, sure, loud);
  }
}

partial class Buddy {
  // how far it has faded in; how far down he is now; until when he goes on (or has a rest); only every other beat.
  // Its own luck, so that nothing else in his day changes
  public float beatK, squash;
  double beatTill;
  bool beatRest = true, half;
  Random br;
  // he sits, stands or lies there and is not in the middle of something that has its own movement
  bool Bounces {
    get {
      return OnSurf && !Moving && !scripted && !tumble && !rolling && !ball && float.IsNaN(roll) && act != null
          && act.prio < 2 && !Asleep && !Is("sleep") && !Is("nap") && !Is("dance") && !Is("x.weights")
          && P.eyes != "sleep" && P.prop != "drum" && P.prop != "guitar" && Math.Abs(Wrap(rot.x)) < 30
          && K.duo == null;
    }
  }
  // 1 on the beat; it goes down in the last moment before it and comes up slowly, as on the keys
  float Dip(double t) {
    double p = K.beatP, since = t - K.beatAnchor;
    if (since < 0) since += p * 4;
    long n = K.beatN0 + (long)Math.Floor(since / p);
    double f = since - Math.Floor(since / p) * p, next = p - f;
    if (half) {
      if (n % 2 != 0) f += p;
      else next += p;
    }
    float down = (float)Math.Exp(-f * 7);
    if (next < 0.09) {
      float k = (float)(1 - next / 0.09);
      down += (1 - down) * k * k * (3 - 2 * k);
    }
    return down;
  }
  public void Bounce(float dt, bool on, float loud) {
    if (!on && beatK <= 0) {
      squash = 0;
      beatTill = 0;
      return;
    }
    if (br == null) br = new Random(who * 7919 + (int)(K.tNow * 10) % 100000);
    if (K.tNow > beatTill) {
      beatRest = beatTill > 0 && !beatRest;
      double r = br.NextDouble();
      beatTill = K.tNow + (beatRest ? who == 1 ? 4 + 5 * r : 6 + 8 * r : who == 1 ? 60 + 70 * r : 45 + 55 * r);
      if (!beatRest)
        half = K.beatP < 0.42 ? who == 2 || br.NextDouble() < 0.5 : br.NextDouble() < (who == 1 ? 0.1 : 0.35);
    }
    bool go = on && !beatRest && Bounces;
    float step = dt / (float)(2 * K.beatP);
    beatK = go ? Math.Min(1, beatK + step) : Math.Max(0, beatK - step * (OnSurf && !tumble && !scripted ? 1 : 6));
    if (beatK <= 0) {
      squash = 0;
      return;
    }
    float a = beatK * beatK * (3 - 2 * beatK) * (who == 1 ? 1.12f : 0.92f) * (0.8f + 0.5f * loud);
    if (K.OnBar(this) && K.BarTyping) a *= 0.45f;
    float goal = a * Dip(K.tNow), most = dt * 22;
    squash += Math.Max(-most, Math.Min(most, goal - squash));
  }
}
// for the tests: where he is, his hips and all four feet, and what he does
partial class Buddy {
  public string Stand() {
    string s = surf + " " + (act == null ? "-" : act.name) + " " + X + " " + Y + " " + hipPt.x + " " + hipPt.y;
    for (int i = 0; i < 4; i++) s += " " + footW[i];
    return s;
  }
}
