// Clawd the desktop pet: is the owner there?
//   Gone      the one rule for everything: ten minutes without a real movement of the mouse, a click or a key, AND nothing to hear for
//             a minute and a half (music, a film, a call), AND no game or film over the screen. A film that is paused is quiet: gone.
//   while     what has begun may end (a minute, then it is packed up). After that they sit in their places, doze, sleep. Nothing big, no
//             rides, no trips, no talks, no toys, nothing for the green one. Every clock for such things stands still meanwhile.
//   Back      the first real movement: eyes open and at the mouse in the same moment, then a look (ten minutes), a hello (an hour), joy
//             (hours) or a good morning. One of the two says one line at most. If Claude has asked for him, they tell him once, after that.
// The sound is only measured, how loud, never heard or kept (SoundLevel in system/Sound.cs).
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;

partial class PetBrain {
  public const double AWAY10 = 600, HUSH = 90, FINISH = 60;
  double realAt = -1, heardAt = -1, goneAt = -1, soundAsk = -1, inWas = -1, movedAt9 = -99, tellAt = -1;
  float moved9;
  int lastFirst;
  bool hereKey;
  public bool Gone { get { return goneAt >= 0; } }
  // since he last touched anything
  public double GoneFor { get { return Gone ? tNow - realAt : 0; } }
  public int backs;
  public double backT = -99, backWas;

  // once a frame, from Sense. id = how long there was no input at all, d = how far the mouse went in this frame (not when one of them had it)
  void GoneSense(double t, double id, float d, bool key) {
    if (realAt < 0) {
      realAt = t - Math.Min(id, 7 * 86400);
      heardAt = t;
      inWas = id;
    }
    // a desk that shakes moves it by a pixel
    bool real = key || hereKey || W.Buttons();
    hereKey = false;
    if (d > 0) {
      if (t - movedAt9 > 1.2) moved9 = 0;
      moved9 += d;
      movedAt9 = t;
      if (moved9 > 5) real = true;
    }
    // a key or the wheel
    else if (id < inWas - 0.5 && id < 0.5 && t - movedAt9 > 1) real = true;
    inWas = id;
    if (t - soundAsk > 1) {
      soundAsk = t;
      if (Music || Film.Plays || W.Sounding() || ToyBox.InCall != null && ToyBox.InCall()) heardAt = t;
    }
    if (cover == 1 || cover == 3 || Hidden) heardAt = t;
    double was = t - realAt;
    bool empty = was >= AWAY10 && t - heardAt >= HUSH;
    if (real) {
      bool gone = Gone || empty;
      realAt = t;
      goneAt = -1;
      if (gone) Back(t, was);
      return;
    }
    if (empty && !Gone) {
      goneAt = t;
      Log("nobody is there");
      Tell("gone", "", 0);
    } else if (!empty && Gone) {
      goneAt = -1;
      Later(t);
      Log("there is sound again");
      Tell("sound", "", 0);
    }
  }

  // once a frame while he is gone, in place of everything that begins something
  void GoneStep(double t, float dt) {
    if (bigDue > 0) bigDue += dt;
    if (rideDue > 0) rideDue += dt;
    if (danceDue > 0) danceDue += dt;
    if (pixDue > 0) pixDue += dt;
    if (stayUntil < 1e17) stayUntil += dt;
    if (visitUntil < 1e17) visitUntil += dt;
    Box.Pause(dt);
    upNext2 = 0;
    sayDone = -1;
    tellAt = -1;
    A.next = B.next = pairNext = null;
    foreach (Buddy b in new Buddy[] { A, B }) b.outUntil = Math.Min(b.outUntil, t);
    if (t - goneAt < FINISH) return;
    if (talk != null) EndTalk("nobody is there");
    PackUpBig(null);
  }
  // nothing that waited comes all at once
  void Later(double t) {
    Mark(t);
    bigDue = Math.Max(bigDue, t + Rnd(120, 260));
    rideDue = Math.Max(rideDue, t + Rnd(360, 780));
    SetWhen("talknext0", Math.Max(When("talknext0"), t + Rnd(300, 720)));
    SetWhen("talknext1", Math.Max(When("talknext1"), t + Rnd(1200, 3000)));
    chatAt = Math.Max(chatAt, t + Rnd(200, 420));
    foreach (Buddy b in new Buddy[] { A, B }) {
      b.mutterAt = Math.Max(b.mutterAt, t + Rnd(70, 200));
      SetWhen("hatnext" + b.who, Math.Max(When("hatnext" + b.who), t + Rnd(8, 40) * 60));
      if (b.hat != null) b.hatUntil = Math.Max(b.hatUntil, t + Rnd(3, 12) * 60);
    }
    farAt = Math.Max(farAt, t + Rnd(120, 300));
    if (pixDue > 0) pixDue = Math.Max(pixDue, t + Rnd(300, 900));
  }
  // 0 a look, 1 a hello, 2 joy, 3 good morning
  int Glad(double was) {
    DateTime left = W.Local.AddSeconds(-was);
    if (was > 4 * 3600 && Hour >= 4 && Hour < 12 && (left.Date != W.Local.Date || left.Hour < 4)) return 3;
    return was < 1800 ? 0 : was < 3 * 3600 ? 1 : 2;
  }
  void Back(double t, double was) {
    Later(t);
    backs++;
    backT = t;
    backWas = was;
    int lv = Glad(was);
    Log("somebody is back after " + (int)was + " s");
    Tell("back", lv.ToString(), 0);
    if (Hidden || leaving || duo != null) return;
    Buddy f = lastFirst == 0 ? Chance(0.5) ? A : B : Other(lastFirst == A.who ? A : B);
    if (Chance(0.25)) f = Other(f);
    if (!Greets(f)) f = Other(f);
    lastFirst = f.who;
    bool talks = asks == 0 && (lv > 0 || Chance(0.5));
    if (asks > 0) tellAt = t + Rnd(2.2, 3);
    foreach (Buddy b in new Buddy[] { A, B }) {
      b.wakeAt = 0;
      if (!Greets(b)) {
        if (b.Out) b.Jolt(3, 0);
        continue;
      }
      bool slept = b.Asleep;
      cb = b;
      b.HushNow();
      if (b.surf == "inside") b.Do("wake", 1, b.WakeUp(was));
      else b.Do("noticed", 1, b.Noticed(lv, b == f, talks, was, slept));
    }
    cb = A;
    Used("welcome");
    if (LifeOn && lv > 0) Life.Feel(lv == 1 ? 0.06 : 0.12, 0.003);
  }
  bool Greets(Buddy b) {
    return b.Out && !b.away && (b.OnSurf || b.surf == "inside") && !b.scripted && !b.Moving
        && (b.act == null || b.act.prio < 2) && !Box.On(b);
  }
  // Claude has asked for him while he was gone: that comes right after the hello, once. True = the other calls wait
  bool TellHim(double t) {
    if (Gone) return true;
    if (tellAt < 0) return false;
    if (asks == 0) {
      tellAt = -1;
      return false;
    }
    if (t < tellAt || !A.OnSurf && A.surf != "inside" || A.act != null && A.act.prio >= 2) return t < tellAt + 15;
    tellAt = -1;
    bool fresh = askAt > nudgedFor;
    nudgedFor = askAt;
    nudges = Math.Max(1, nudges);
    nudgeAt = t + 900;
    Used("nudgeback");
    cb = A;
    A.Do(fresh ? "alert" : "nudge", 2, A.Alert(fresh));
    return true;
  }
}

partial class ToyBox {
  // nobody is there: what they would do with the toys by the clock is put off by that much
  public void Pause(float dt) {
    foreach (Keep k in keeps)
      if (k != null) {
        k.until += dt;
        k.next += dt;
        k.fetchAt += dt;
      }
    foreach (ToyItem it in items) {
      it.moreAt += dt;
      if (it.fresh) it.thrown += dt;
    }
    nearAt = -1;
  }
}

partial class Buddy {
  // There he is again. The eyes are open and at the mouse before anything else happens
  public IEnumerator Noticed(int lv, bool first, bool talks, double was, bool slept) {
    bool edge = surf == "win";
    P.lid = 0;
    if (slept && K.Winter) P.prop = "blanket";
    P.eyes = slept || lv > 0 ? "big" : null;
    P.turn = Math.Min(P.turn, 20);
    LookCursor(false);
    q.v += lv == 0 ? 2 : 5;
    double t0 = Now;
    float wait = first ? 0.3f : Rnd(0.5, 0.9);
    while (Now - t0 < wait) {
      LookCursor(false);
      yield return null;
    }
    if (P.loaf > 0.5f) {
      P.q = 0.06f;
      P.prop = null;
      P.loaf = 0;
      if (edge && surf == "win") P.dangle = 1;
      else P.sit = 1;
      q.v += 3;
      yield return 0.25f;
      P.q = 0;
    }
    if (!OnSurf) yield break;
    if (lv > 0) P.eyes = "happy";
    if (first && talks)
      SayV(lv == 0 ? "back.look" : lv == 1 ? "back.glad" : lv == 2 ? "back.joy" : "back.morning", lv > 1 ? 1 : 0,
          null, GoneText(was));
    if (lv == 0) {
      if (first && (!talks || Chance(0.4))) yield return Wave(0.7);
    } else if (lv == 1) {
      if (first || Chance(0.5)) yield return Wave(first ? 1.2 : 0.8);
      else
        yield return For(0.8, delegate(float k) {
          P.q = 0.06f * Sin2(k * 25) * (1 - k);
          LookCursor(false);
        });
    }
    // both paws up, and up and down
    else if (lv == 2) {
      bool up = surf == "ground" && Chance(first ? 0.8 : 0.4);
      if (up) {
        yield return StandUp();
        if (!OnSurf) yield break;
        P.eyes = "happy";
      }
      P.a0 = P.a1 = 2.3f;
      for (int i = 0; i < (first ? 3 : 2); i++) {
        if (up) {
          Hop(i == 0 ? 22 : 13);
          while (surf == "air") yield return null;
          if (!OnSurf) yield break;
          q.v -= 4;
        } else q.v += 7;
        if (i == 0) K.Hearts(this, first ? 3 : 1);
        yield return up ? 0.12f : 0.34f;
      }
      P.a0 = P.a1 = 0;
      P.blush = true;
      yield return Wave(first ? 1.3 : 0.8);
      P.blush = false;
    } else {
      yield return Wave(0.9);
      if (!OnSurf) yield break;
      P.eyes = "sleepy";
      yield return 0.3f;
      P.eyes = null;
      yield return Stretch(true);
      P.eyes = "happy";
    }
    t0 = Now;
    while (Now - t0 < 1.3) {
      LookCursor(false);
      yield return null;
    }
    P.lx = P.ly = 0;
    P.eyes = null;
  }
}

static partial class Voice {
  public const string GONE = @"
@back.look
1 oh, there's my favorite hand!
1 oh! somebody's here!
1 hi again!
1 you're back! that was quick
1 good, you're here. I almost fell asleep
1 hey! welcome back
1 snack break? did you bring me one?
1 {x}! I counted
1 nothing happened. I checked
1 your chair was empty for {x}
1 back already? nice!
1 I sat very still. did you see?
2 oh. you're back
2 mm? oh, it's you
2 that was {x}. very peaceful
2 hi. don't mind me
2 I kept the screen warm
2 I was only resting my eyes
2 it's you. that's fine
2 I didn't touch anything
2 so the break is over
2 hello, hello
2 we were quiet. you're welcome
2 nobody stole your chair
1 oh good, the mouse is alive!
1 look, it moves! hi!
1 I knew you'd come back!
1 welcome back to the desk!
1 oh, hello! did you miss me?
1 psst! they're back!
1 the desk is open again!
1 hi! I was just thinking of you!
1 your keyboard was so lonely!
1 hey hey! ready when you are!
1 I kept an eye on things. both eyes!
1 yay, the hand is back!
1 tadaa! still here!
2 oh. company
2 back so soon. fine by me
2 the quiet part is over, then
2 I wasn't asleep. I was thinking
2 mm. I heard a mouse
2 good timing. I just ran out of nothing to do
2 hello again. everything's where you left it
2 the chair missed you. I'm neutral
2 that's you, isn't it. good
2 you're back. I'll sit up straight. in a minute
2 noted. you're here
2 hey. carry on, I'm watching
2 nice break?
@back.glad
1 you're back! {x} is long!
1 finally! hi hi hi!
1 look who's here!
1 I waited! mostly asleep, but I waited!
1 #me! you came back!
1 hey! where were you for {x}?
1 it moves! you're here! hi!
1 {x} without you. way too quiet!
1 welcome back! I saved your spot
1 yay, somebody's home!
1 I practiced sitting still for {x}!
1 good nap. and now you! perfect!
2 so that's where you were. not here
2 {x}. I had a very good nap
2 welcome back. nothing broke
2 oh good, it's you
2 hello. I guarded everything. asleep
2 you were gone for {x}. I noticed
2 back to work, hm?
2 it was quiet. I liked it. hi
2 the lights are on again. hi, #me
2 did you have a nice time?
2 I stayed right here, as you can see
2 there you are. I kept one eye open
1 hello hello! big news! nothing happened!
1 you came back! that's my favorite thing you do!
1 oh, finally somebody to look at!
1 I was starting to talk to the wallpaper!
1 hi! the screen was so quiet without you!
1 you're here! okay, what did I miss?
1 hooray! the good part of the day starts now!
1 I heard the mouse and I jumped!
1 there's my human! hi!
1 I waited right here! the whole time!
1 welcome home! well, welcome to the desk!
1 guess who sat still the whole time! me! mostly!
1 wave at me! I'm waving at you!
2 oh. good. I was getting comfortable with the silence
2 you're back. I didn't touch the keyboard. much
2 there. now the room makes sense again
2 I kept it warm in here. by sitting
2 welcome back. I moved a little to the left
2 ah, movement. hello, you
2 you took a while. I approve of long breaks
2 hey. nothing to report. best kind of report
2 back at last. I'll wake up properly now
2 I was thinking about you. briefly
2 I see you found the way back
2 good. now I can stop guarding the screen
2 hello. I'd get up, but look at me
@back.joy
1 #ME! you're back!
1 {x}! I missed you!
1 you're here! you're really here!
1 best moment of the day! hi!
1 I thought about you for {x}!
1 you're back! you're back! you're back!
1 finally! I was so good the whole time!
1 hello! hello! did I say hello?
1 that was the longest nap ever. hi!
1 it was {x}! tell me everything!
1 my favorite person is back!
1 oh wow, it's you! hi!
2 you're back. I'm not crying
2 {x}. that's too long, even for me
2 I missed you. don't tell anyone
2 there you are. now the day is good
2 oh! it's you! I mean, hi
2 I slept {x}. I'm ready for anything. almost
2 finally. it was so quiet here
2 I kept your seat. well, mine
2 welcome home
2 you took your time. good to see you
2 hi, #me. I saved you some quiet
2 it isn't the same without you
1 you're home! I mean, you're at the desk! same thing!
1 I'm so happy I could do a flip! later! hi!
1 is it really you? say something! okay, wiggle the mouse!
1 I saved up all my hellos! hello hello hello!
1 the lights! the mouse! it's really you!
1 never go that long again! okay, sometimes!
1 oh oh oh! you're back!
1 I told everyone you'd come back! there's only one everyone!
1 I got so good at waiting! but this is better!
1 quick, tell me one thing about your day!
1 all my legs are dancing! you're here!
1 I looked at the door the whole time!
1 today just got so much better!
2 well. look who remembered us
2 you're here. I may smile. there, done
2 I had a whole dream while you were gone. several
2 okay. I admit it. this is nice
2 finally somebody who knows how to use a mouse
2 I counted to a very high number. hi
2 if I had a tail, it would move a little
2 you. here. good
2 I was fine without you. mostly. a bit
2 don't look at me, I have something in my eye
2 that was a long one. sit down, stay a while
2 there's that face. I like that face
2 all right, one hug. quickly
@back.morning
1 good morning, #me! I'm up first! was I?
1 morning! it's a new day!
1 good morning! did you sleep well?
1 rise and shine! that's you!
1 morning! I dreamed about pancakes!
1 it's tomorrow already! hi!
1 good morning! what are we doing today?
1 you're up! so am I! good morning!
1 morning! my legs are awake too. all of them
1 good morning! I waited all night!
2 good morning
2 morning. is it really that late?
2 oh. it's morning already
2 good morning. five more minutes?
2 morning, #me. I slept like a brick
2 good morning. you first, I'll watch
2 a new day. let's go slowly
2 morning. coffee for you, a nap for me
2 hm? oh. good morning
2 good morning. nothing happened all night
1 good morning! the desk is ready! I checked!
1 hello, new day! hello, you!
1 morning! I'm already smiling!
1 wakey wakey! oh, you are awake!
1 good morning! first one to stretch wins!
1 the sun is up and so are you! perfect!
1 morning! today smells like a good day!
1 hi! I slept like a starfish!
1 good morning! did you dream about me?
1 up we get! it's a big day!
1 morning, morning, morning!
1 I'm awake! I'm awake! are you awake?
1 good morning! let's start with something easy!
1 oh, it got bright in here! hi!
1 yay, morning! my favorite part before lunch!
2 morning. let's not overdo it
2 ah. you again. so it's really morning
2 good morning. I'm awake on one side
2 morning. I had the night shift. I slept through it
2 is it a new day already? it looks used
2 good morning. talk softly
2 I'm up. don't check
2 morning. my eyes open at their own speed
2 so. another one of those days. good
2 good morning. nobody broke in. I'd have slept through it
2 hello. I'd like the slow version of today
2 morning. you look awake. how?
2 mm. good morning. that's all I have right now
2 morning. first we sit. then we see
2 up already? I'm impressed
";
}
