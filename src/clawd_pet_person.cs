// When was a PERSON last at the keyboard or the mouse?
// Windows keeps one time only, "the last input". On some computers a device or a program renews it all by itself, four times a second, day and
// night. Then nobody ever seems to leave: no Clawd falls asleep, the keys never slow down.
// Such a beat is known by its even steps and does not count. Every other step of that time, every move of the mouse and every button is somebody.
// It only looks at times, never at keys. 
using System;

class Person {
  // so many even steps in a row are a machine (that clock goes in ticks of 15.6 ms). A hand's own steps are quicker or uneven
  const int SURE = 12;
  const double EVEN = 17, NEAR = 33, LEAST = 180;
  uint seen, key, hand, beat;
  bool begun, moved;
  double period, off;
  int n;
  readonly uint[] step = new uint[SURE], was = new uint[SURE + 1];
  public bool Machine { get { return period > 0; } }

  // input = the time of the last input, now = the same clock now (milliseconds; both begin again at 0 after 49 days),
  // mouse = it has moved or a button is down.
  // Answers for how many seconds nobody has been there. Wants to be asked a few times a second
  public double Away(uint input, uint now, bool mouse) {
    if (!begun) {
      begun = true;
      seen = key = input;
    }
    if (input != seen) {
      uint d = unchecked(input - seen), before = key;
      seen = input;
      bool on = OnBeat(input);
      if (!on) key = input;
      Learn(d, before, on);
    }
    // the beat has stopped
    else if (period > 0 && Since(input, now) > period * 4 + 1000) {
      period = 0;
      n = 0;
    }
    if (mouse) {
      hand = now;
      moved = true;
    }
    // 46 days are enough
    double a = Since(key, now), b = moved ? Since(hand, now) : a;
    if (a > 4e9) key = unchecked(now - 4000000000);
    if (b > 4e9) moved = false;
    return Math.Min(Math.Min(a, b), 4e9) / 1000;
  }
  // a moment that is still to come: now
  static double Since(uint a, uint now) {
    uint d = unchecked(now - a);
    return d > 0xFFFF0000 ? 0 : d;
  }

  // does this step fall on the known beat? Its place is followed slowly, it may drift
  bool OnBeat(uint t) {
    if (period <= 0) return false;
    double x = unchecked(t - beat) + off, k = Math.Round(x / period), e = x - k * period;
    if (k < 1 || Math.Abs(e) > NEAR) return false;
    beat = t;
    off = e * 0.85;
    period += e / k * 0.01;
    return true;
  }
  // the last steps: are they all the same length, or two or three times as long when a look came late?
  void Learn(uint d, uint before, bool on) {
    step[n % SURE] = d;
    was[n % (SURE + 1)] = before;
    if (++n >= SURE * (SURE + 1) * 100) n -= SURE * (SURE + 1) * 99;
    if (on || n < SURE) return;
    double least = 1e9, sum = 0, beats = 0;
    foreach (uint s in step) least = Math.Min(least, s);
    if (least < LEAST) return;
    foreach (uint s in step) {
      sum += s;
      beats += Math.Round(s / least);
    }
    double p = sum / beats;
    foreach (uint s in step) if (Math.Abs(s - Math.Round(s / p) * p) > EVEN) return;
    // a beat that has just begun: none of these steps was a person, nor the one they began with
    period = p;
    beat = seen;
    off = 0;
    key = was[n > SURE ? n % (SURE + 1) : 0];
  }
}
