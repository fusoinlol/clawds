// Clawd the desktop pet: what the two of them say in their games. How a line is written: top of
// clawd_pet_talk.cs. The games: clawd_pet_duo2.cs. Either of them can be the one who asks, wins or loses, so every group has lines
// for both. {n} = the number the game hands over: how many jumps, how many passes.
using System.Collections.Generic;

static partial class Voice {
  const string DUO1 = @"
@invite.call
1 hey! come up!
1 hello! up here! come visit!
1 come up! it's nice up here!
1 want to play? come up!
2 hey. come up. I have room
2 psst. up here
2 come up if you like. bring snacks
2 anyone down there? come up
@invite.nobody
1 maybe later, then
1 nobody home?
1 hm, no answer
1 I'll try again another time
2 no? more snacks for me
2 nobody. fine
2 they're busy. or asleep
2 I didn't want company anyway
@hi5.ask
1 high five, buddy!
1 up here! high five!
1 paw up! ready?
1 give me five!
2 high five. a small one
2 paw. up. now
2 fine, high five
2 come on, up here
@hi5.miss
1 nothing but air!
1 we missed!
1 you were late! or I was early
1 again, on three!
2 that was my eye
2 well. that was air
2 we need to practice
2 we both missed. so nobody missed
@hi5.yes
1 yes!
1 paws like magnets!
1 perfect five!
1 what a team!
2 ha! that worked
2 ow. good one
2 yes. finally
2 that's how you do it
@hi5.after
1 my paw is still buzzing
1 best high five today!
1 we're getting good at this
1 again tomorrow?
2 once is enough
2 my paw hurts. worth it
2 good. now we sit
2 ok, that was fun
@hug.ask
1 hug?
1 come here, you!
1 bring it in!
1 I need a hug, please
2 hug. quick, before I change my mind
2 come here. don't make it weird
2 fine. a hug
2 I'm cold. hug me
@hug.after
1 that was a good hug
1 you're so warm!
1 best friend!
1 hugs are the best invention
2 ok, ok. enough
2 this stays between us
2 you smell like cookies
2 hm. one more tomorrow
@bye.out
1 that was fun! I'm going home
1 time for me to go down again
1 I'll come back soon!
1 see you later, up here
2 I'm off. my bed is waiting
2 that was nice. don't tell anyone
2 enough adventure. I'm going home
2 time to go. thanks for the snacks
@bye.wave
1 bye! see you soon!
1 land softly!
1 bye! watch your head!
1 I'll miss you! for a bit!
2 bye. careful with the drop
2 bye. quiet at last
2 go on then. see you
2 bye. bring snacks next time
@dance2.break
1 phew! you're good!
1 wait, my legs
1 now you show me a step!
1 the next part is ours!
2 breathe. we're not that young
2 you stepped on my foot
2 which foot was that?
2 nice moves. I'm surprised
@dance2.end
1 we should do this every day!
1 what a show!
1 eight feet, one beat!
1 that was OUR song
2 we were good. I was better
2 my feet. all four of them
2 ok, I liked that
2 thank you. no more songs
@piggy.ask
1 lift me up? I want to see!
1 can I ride on your head?
1 taxi! one small Clawd, please
1 you be the horse!
2 carry me. I'm tired
2 is that seat on your head free?
2 my legs are done. use yours
2 taxi
@piggy.ok
1 ok, up you go!
1 climb on!
1 hop on, captain!
1 your horse is ready!
2 fine. up you go
2 one ride. one
2 get on. mind my eyes
2 I'm going to regret this
@piggy.oof
1 oof! you're heavy!
1 what did you eat?
1 got you! I think!
1 hold on tight!
2 you're heavier than last time
2 how many cookies is that?
2 you weigh more than you look
2 my poor neck
@piggy.go
1 onwards!
1 go, horse, go!
1 that way! go, go!
1 I'm so tall now!
2 forward. slowly
2 that way. no bumps
2 a bit to the left. good
2 now this is traveling
@piggy.back
1 and now back home!
1 turn around, please!
1 other way! full speed!
1 back we go!
2 back to the start, please
2 turn. gently
2 wrong way. other way
2 home, driver
@piggy.end
1 best ride ever!
1 can we ride again tomorrow?
1 thank you, taxi!
1 I could see everything!
2 thanks. five stars
2 good ride. a bit wobbly
2 you may keep the change
2 my turn to carry? no. my back
@piggy.done
1 next time you carry me!
1 I'm as strong as a horse!
1 phew! was I fast?
1 that's one tall friend
2 that was the last time
2 you owe me a cookie
2 my legs are jelly now
2 I'm shorter now. thanks
@snow.start
1 snowball fight!
1 first to five wins!
1 you're going down!
1 catch this!
2 snowball fight. sorry in advance
2 I've got snow and a plan
2 first to five. loser gets the snacks
2 say goodbye to your dry face
@snow.rest
1 wait! my paws are frozen!
1 break! I can't feel my feet!
1 time out! warm paws first
1 stop, stop! one minute!
2 break. cold paws
2 truce. for a minute
2 time out. my toes
2 stop. I need to feel my arms
@snow.hit
1 hey, that's cold!
1 right in the face!
1 cold! cold! cold!
1 good throw!
2 hey. not the face
2 cold. so cold
2 I'll remember that
2 that went down my back
@snow.ha
1 ha! got you!
1 bullseye!
1 one more for me!
1 did that tickle?
2 ha
2 sorry. no, I'm not
2 that was for the last cookie
2 too easy
@snow.miss
1 missed me!
1 too slow!
1 over my head!
1 ha! try again!
2 you aimed at the wall, I hope
2 I didn't even move. nearly
2 aim, then throw
2 was that for me?
@snow.win
1 {n} hits! I win!
1 snow champion!
1 victory! and cold paws!
1 I'm the king of snow!
2 that's that. I win
2 I win. cocoa, please
2 winner. finally
2 {n} hits. I counted
@race.ask
1 race you!
1 I bet I'm faster!
1 best of three! who's faster?
1 to the end and back! race me!
2 race? short one
2 I bet you a cookie I'm faster
2 race me. I had a good nap
2 best of three. don't cry
@race.ok
1 you're on!
1 ready when you are!
1 prepare to lose!
1 I was born for this!
2 fine. eat my dust
2 ok. slowly at first
2 you're going to be sorry
2 if I must
@race.early
1 hey, wait for the GO!
1 too early! back you go!
1 no head starts!
1 I didn't say go!
2 hey. back
2 not yet. nice try
2 we say GO first. rules
2 cheater. back to the line
@race.win
1 first!
1 too fast for you!
1 did you see me go?
1 zoom, and I'm there!
2 first. ha
2 and I wasn't even trying
2 short legs, big heart
2 slowpoke
@race.again
1 again! again! from the start!
1 I wasn't ready!
1 my leg was asleep!
1 one more! now I know the way!
2 again. that didn't count
2 I had the outside lane
2 my shoe was open. I have no shoes
2 fine. once more
@race.even
1 one each! last one counts!
1 now it gets serious!
1 one all! the winner takes it!
1 the last run! deep breath!
2 one each. final round
2 now I'm awake
2 one more and it's decided
2 the last one. I'm hungry
@race.all
1 I'm the champion!
1 fastest Clawd in the world!
1 I won the whole thing!
1 a gold medal, please!
2 champion. I'll take cookies
2 won. now I need a chair
2 the fastest. put that on my door
2 I win. wake me tomorrow
@race.lose
1 well run! next time I win
1 you're fast! really fast!
1 I'll train every day!
1 second place is silver!
2 there was a crumb on the way
2 fine. you're faster. I'm cuter
2 running is overrated
2 good. can we sit now?
@frog.start
1 leapfrog! stay down!
1 you're the frog, I jump!
1 head down! here I come!
1 leapfrog! to the end and back!
2 stay down. I'm jumping
2 leapfrog. don't look up
2 duck. no, frog
2 don't move. seriously
@frog.turn
1 end of the room! turn around!
1 and back again!
1 other way now!
1 wall! turn!
2 that's the end. back we go
2 no more floor. turn around
2 round we go
2 and now the same, but back
@frog.mid
1 your back is comfy!
1 I counted! five so far!
1 jumping is my thing!
1 phew! we're real frogs
2 stop. my knees
2 five jumps. I feel ninety
2 one breath, frog
2 who had this idea?
@frog.good
1 we jumped the whole way! ribbit!
1 best frogs on this screen!
2 no more frog today
2 ribbit. ow. ribbit
@frog.end
1 {n} jumps! new record?
1 {n} jumps! ribbit!
1 that was {n}! I counted
1 {n} jumps and nobody fell!
2 {n} jumps. my poor back
2 {n}. that's enough frog
2 {n} jumps. I'm a flat frog now
2 {n} jumps. ribbit. good night
@tug.start
1 tug of war! grab the rope!
1 I bet you can't pull me!
1 best of three! hold tight!
1 who's stronger? let's see!
2 tug of war. I weigh a lot
2 take the rope. don't let go
2 I had two cookies. be afraid
2 pull if you can
@tug.pull
1 hnnng!
1 pull! pull!
1 a bit more! a bit more!
1 I won't let go!
2 grrr
2 not today
2 I'm not moving
2 my arms
@tug.win
1 ha! strong legs!
1 and you're down!
1 one for me!
1 all four feet on the floor!
2 and down
2 that's cookie power
2 down. told you
2 stand like a rock. that's all
@tug.again
1 the rope slipped! again!
1 one more! I'm ready now!
1 I wasn't holding on!
1 again! that was close!
2 my foot slipped. again
2 again. I wasn't awake
2 that was the wind. once more
2 fine. now I'm angry
@tug.lose
1 you win! you're so strong!
1 ok, you're the champion
1 good pull! really!
1 I'll eat more, then we'll see
2 fine, you win
2 my arms are longer now. thanks
2 you win. carry me home
2 ok. you're strong. happy?
@pass.start
1 think fast!
1 soccer! pass it to me!
1 how long can we keep it going?
1 you and me and a ball!
2 one ball, no running
2 pass it here. nicely
2 a few passes. slow ones
2 soccer. from where I stand
@pass.rest
1 wait, my foot!
1 phew, small break
1 good passes! one second
1 how many was that? I lost count
2 halftime
2 break. the ball is tired
2 hold on. breathing
2 we need oranges now
@pass.bonk
1 bonk!
1 header! I meant that!
1 ow! nice one!
1 used my head!
2 ow. my good side
2 bonk. my thinking part
2 that was not a pass
2 I saw stars. and a ball
@pass.lost
1 it rolled where I can't go!
1 it went too far!
1 oh no, our ball!
1 ball! we weren't finished!
2 it's out of reach. game over
2 the ball left. so do I
2 too far. somebody call it
2 let it go
@pass.good
1 we never dropped it once! ok, once!
1 that was a real match! almost!
2 good game. short, but good
2 my foot did all that
@pass.end
1 {n} passes! we're so good!
1 {n} in a row! well, nearly
1 {n}! we should go pro!
1 {n} passes! what a game!
2 {n} passes. my foot is flat
2 {n}. not bad for short legs
2 {n} passes. sign us up
2 {n} passes. now we sit
@hide.start
1 hide and seek! I count!
1 you hide, I count!
1 I close my eyes! hide!
1 go hide! no peeking, promise!
2 you hide. I count. slowly
2 hide and seek. I'll shut my eyes
2 go on, hide. I need the rest
2 I count. take your time
@hide.ready
1 ready or not, here I come!
1 I'm coming!
1 eyes open! where are you?
1 watch out, I'm coming!
2 ready or not. I'm coming
2 ok. looking
2 done counting. where to
2 here I come. no hurry
@hide.no
1 not here!
1 hmm, not here either
1 are you under there? no
1 where, where, where?
2 not here
2 no. only dust
2 nobody. good hiding
2 cold. very cold
@hide.found
1 found you! I'm a detective!
1 ha! there you are!
1 knock knock! found you!
1 I know you're in there!
2 found you
2 I can hear you breathing
2 come out. I win
2 knock knock. that's you
@hide.how
1 who told you?
1 you found me! again!
1 I was so quiet!
1 I thought I was invisible!
2 there is only one house
2 what took you so long
2 I nearly fell asleep in there
2 was it the snoring?
@gift.here
1 look what I have for you!
1 this is for you!
1 a present! from me!
1 surprise! open it!
2 here. it's nothing big
2 this is for you. don't cry
2 I found the paper somewhere
2 a present. I wrapped it myself
@gift.guess
1 is it a boat?
1 it rattles! is it a robot?
1 is it a hat? it's a hat!
1 it's a very small horse!
2 is it edible?
2 it's soup. please say soup
2 it's a blanket. no? hm
2 is it a smaller present?
@gift.open
1 just open it!
1 warm! no, cold! open it!
1 I can't wait! open it!
1 nope! look inside!
2 just open it
2 no. guess less, open more
2 it doesn't bite. open it
2 no. but I like your ideas
@gift.thanks
1 thank you! I love it!
1 just what I wanted!
1 you're the best!
1 I'll keep it forever!
2 thank you. it's perfect
2 oh. you remembered
2 I got something in my eye
2 thanks. I have nothing for you. hug?
";
  public static List<string> DuoGroups {
    get {
      List<string> r = new List<string>();
      foreach (string l in DUO1.Split('\n'))
        if (l.StartsWith("@") && !l.StartsWith("@@")) r.Add(l.Substring(1).Trim());
      return r;
    }
  }
}
