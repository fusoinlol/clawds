// Part of the self-test: when the big green toy goes off, both of them are black afterwards, wherever the other one is just then.
// Its time has come; the other one stands beside it, lives up on a window, sleeps up there, is in the owner's hand, or is being stroked.
// Old C# (about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Drawing;

partial class ToyBox {
  // put down at this place, as if it had always been there
  public ToyItem Lay(string n, float x) {
    ToyDef d = ToyArt.Get(n);
    Mon m = K.MonAt(x, K.H.ground - 60);
    ToyItem it = new ToyItem(d, d.idx, m.u * Buddy.GU);
    it.mon = m;
    it.b.x = x;
    it.b.y = m.ground - d.cy * it.b.k - 1;
    it.yaw = Look(it);
    it.outSince = K.tNow;
    items.Add(it);
    world.All.Add(it.b);
    Room(it);
    it.b.Turned();
    for (int i = 0; i < 60; i++) TWorld.Inside(it.b);
    BarSlot s = SlotOf(d);
    if (s != null) s.gone = true;
    Born(it);
    return it;
  }
}

static class GreenTest {
  public static readonly string[] WHERE = { "beside it", "up on his window", "asleep up on his window",
      "in the owner's hand", "stroked on the floor" };

  class Play {
    public readonly PetBrain b;
    public readonly FakeWorld W;
    double ping = -9;
    public Play(int seed) {
      PetHost.Scenario sc = new PetHost.Scenario();
      sc.seed = seed;
      sc.appear = -9;
      sc.end = 1e9;
      sc.life = "rich";
      W = sc.W;
      W.scr = new Rectangle(0, 0, 1920, 1080);
      W.work = new Rectangle(0, 0, 1920, 1040);
      W.mm = 0.277f;
      W.date0 = new DateTime(2026, 5, 4, 14, 0, 0);
      sc.x0 = 400;
      W.cur = new PointF(900, 300);
      FakeWin f = new FakeWin();
      f.id = "notes";
      f.t0 = 0;
      f.t1 = 1e9;
      f.r = new RectangleF(260, 330, 620, 420);
      W.wins.Add(f);
      b = PetHost.MakeBrain(sc);
      Sec(0.5);
      b.A.Abort();
      b.A.SizeNow(true);
      Put(b.A, 560);
      b.DebugB(60);
      Put(b.B, 1190);
      b.visitUntil = b.stayUntil = 1e18;
      Sec(1.3);
    }
    void Put(Buddy z, float x) {
      Mon m = b.mons[0];
      b.DebugPlace(z, x, 540);
      z.PlaceAt(x, m.ground, "ground");
      z.stayAt = null;
    }
    public void Frame() {
      double t = W.t + 1 / 60.0;
      W.Advance(t);
      W.lastInput = t - 2;
      if (t - ping > 2) {
        ping = t;
        b.Command("ping");
      }
      b.Step(W.Now, 1 / 60f);
      b.Out.Clear();
    }
    public void Sec(double s) {
      double e = W.t + s;
      while (W.t < e - 1e-6) Frame();
    }
    public void LivesUp(Buddy z) {
      FakeWin w = W.wins[0];
      Spot t = new Spot();
      t.win = true;
      t.mon = "0,0";
      t.prog = w.id;
      t.side = -1;
      t.mm = 30;
      b.NewSpot(z.who, t, "test");
      float x = w.r.Left + 110;
      z.Abort();
      z.PlaceAt(x, w.r.Top, "ground");
      z.surf = "win";
      b.StandOn(z, W.H(w), x);
    }
    public void Take(Buddy z) {
      W.cur = new PointF(z.X, z.Centre.y);
      Frame();
      W.hand = true;
      Frame();
      W.handDown = true;
      Frame();
      b.UserGrab(new Point((int)z.X, (int)z.Centre.y));
    }
  }

  // "" = both were black, and clean again after a while
  public static string Run(int k) {
    Play p = new Play(1700 + k);
    ToyBox x = p.b.Box;
    Buddy a = k % 2 == 0 ? p.b.A : p.b.B, z = p.b.Other(a);
    if (k == 1 || k == 2) p.LivesUp(a);
    p.Sec(5);
    if (k == 2) {
      p.b.MyTurn(a);
      a.Do("nap", 0, a.Nap(true));
      p.b.MyTurn(null);
      for (int i = 0; i < 1800 && !a.Asleep; i++) p.Frame();
      if (!a.Asleep) return "he does not fall asleep";
    }
    ToyItem it = x.Lay("nuke", 980);
    it.fuse = 601;
    it.lived = 602;
    double t0 = p.W.t;
    bool held = false;
    while (x.booms == 0) {
      if (p.W.t - t0 > 900) return "it never went off";
      if (k == 3 && !held && (x.Pressing || p.b.duo != null || it.armed)) {
        held = true;
        p.Take(a);
      }
      if (k == 4 || k == 3 && !held) a.touch.any = p.b.tNow;
      p.Frame();
    }
    string surf = a.surf;
    if (k == 2 && surf != "win" || k == 3 && surf != "held") return "he is not where he should be: " + surf;
    p.Sec(3);
    if (a.soot < 1 || z.soot < 1) return "one of them stays clean (" + surf + ")";
    if (k == 3) {
      p.W.handDown = false;
      p.Frame();
      p.W.hand = false;
    }
    p.Sec(k == 3 ? 80 : 22);
    return a.soot > 0.9f || z.soot > 0.9f ? "the soot is never shaken off" : "";
  }
}
