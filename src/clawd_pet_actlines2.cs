// Clawd the desktop pet: what he says when things happen to him: a fall, a sneeze, the mouse, a message from Claude, a timer, his
// house, snow and presents. How a line is written: top of clawd_pet_talk.cs. The acts:
// clawd_pet_acts.cs, clawd_pet_body.cs, clawd_pet_home.cs. {n} = a number the act hands over, {x} = a name in quote marks.
using System.Collections.Generic;

static partial class Voice {
  const string ACTS2 = @"
@pop.back
1 and here I am again!
1 there's room for me again!
1 hello again!
1 the screen is mine again!
2 I'm back
2 done? good. I'm back
2 quiet again. nice
2 so. where were we
@fall.ok
1 stuck the landing!
1 all four feet!
1 phew! that was close!
1 did you see that landing?
2 phew, that was close
2 still in one piece
2 that was the floor
2 planned. all of it
@fall.far
1 new record! {n} pixels!
1 {n} pixels! further than ever!
1 {n} pixels! I'm a bird!
2 {n} pixels. a record. great
2 {n} pixels. never again
2 {n}. write that down somewhere
@fall.back
1 wrong side up!
1 a little help?
1 hello, ceiling!
1 I'm a turtle!
2 well. this is me now
2 a little help
2 the ceiling is nice too
2 legs up. typical
@fall.up
1 and I'm back up!
1 and up!
1 up again!
2 there. feet down
2 easy
2 nobody needs to know
@fall.flat
1 ouch!
1 splat!
1 the floor is hard!
1 flat as a pancake!
2 ow
2 splat
2 the floor came fast
2 I live down here now
@trip
1 who put that there?
1 oops! I'm fine!
1 my own feet! again!
1 the floor jumped at me
2 you were looking somewhere else. good
2 stupid floor
2 four legs and still
2 I was only checking the floor
@sneeze.after
1 pardon me!
1 bless me!
1 wow, that was a big one
1 dust! I knew it!
2 that wasn't on purpose
2 bless me. thanks, me
2 that came out of nowhere
2 my head is empty now
@hic.hold
1 I'll hold my breath!
1 wait, I know a trick
1 hiccups! now I hold still
2 holding my breath
2 hiccups. great
2 nobody make me laugh
@hic.end
1 gone! it worked!
1 take that, hiccups!
1 no more hiccups!
2 gone. finally
2 beat them. barely
2 quiet. good
@mouse.chase
1 come here!
1 I'll get you!
1 wait, arrow! wait!
1 catch the arrow!
2 stop running
2 come here, you
2 slow down. short legs
2 one day I'll get you
@mouse.fast
1 it's faster than my eyes!
1 next time!
1 I nearly had it!
1 phew, you're quick!
2 too fast. fine
2 I let you win
2 that's enough running
2 it can't run forever
@mouse.got
1 got it!
1 boop! caught you!
1 you're mine, arrow!
1 I caught the mouse!
2 got you
2 ha. caught
2 one mouse. who's hungry
2 there you are
@mouse.miss
1 just past my paw!
1 how is it so fast?!
1 aw, missed
1 one more try!
2 gone. just like that
2 it moved. rude
2 I wasn't even trying
2 next time
@mouse.mine
1 mine now!
1 I'm borrowing this!
1 I need it for a second!
1 come with me, arrow!
2 mine. for a while
2 borrowing this
2 you get it back. later
2 this comes with me
@mouse.hey
1 hey! I had it!
1 ok, ok, it's yours!
1 you're strong!
2 hey
2 fine. take it
2 I wasn't done
@mouse.back
1 you can have it back!
1 all yours again!
1 thank you, that was fun!
2 here. I'm done with it
2 all yours
2 heh
@mouse.lean
1 hey there
1 a good arrow to lean on
1 I'm just resting here
1 nice and solid
2 don't move
2 finally something to lean on
2 come here often?
2 this is comfy. stay
@mouse.rude
1 whoa! warn me next time!
1 hey! I was leaning on that!
1 oh! it moved!
2 rude
2 I was using that
2 and there goes my wall
@alert.any
1 #me! Claude needs you!
1 Claude has a question for you!
1 hey! Claude is waiting for you!
1 Claude needs an answer!
2 #me. Claude needs you
2 psst. Claude wants something
2 Claude can't go on without you
2 Claude is asking for you
@alert.name
1 {x} needs you!
1 {x} has a question for you!
1 look, {x} is waiting for you!
2 {x} needs you
2 {x} wants something from you
2 {x} is waiting for an answer
@alert.still.any
1 Claude is still waiting!
1 don't forget Claude!
1 psst, Claude still needs you
2 Claude is still waiting for you
2 Claude hasn't moved. it needs you
2 that question is still open
@alert.still.name
1 {x} is still waiting!
1 don't forget {x}!
1 {x} still needs you!
2 {x} still needs you
2 {x} is still waiting
2 {x} won't answer itself
@ring.any
1 time's up!
1 ding ding! the timer is done!
1 riiing! time's up!
2 time's up
2 the timer is done. make it stop
2 ring ring. that's your timer
@ring.name
1 {x}! time's up!
1 ding ding! the {x} timer!
2 {x}. time's up
2 your {x} timer is done
@find.keep
1 there! looks good here
1 one more for my collection!
1 welcome home, little thing
1 the perfect place for it!
2 there
2 it can stay here
2 looks good. don't touch it
2 one more thing to dust
@find.many
1 {n} treasures now!
1 that makes {n} treasures!
2 {n} treasures. I need shelves
2 {n} things. where do I sleep now
@build.start
1 time to make my house bigger!
1 I have a plan!
1 big plans today!
1 I need a hammer and some luck
2 this house needs work
2 I have a plan. it has a roof
2 builder at work. that's me
2 one small renovation
@build.thumb
1 ow! my thumb!
1 ouch! that wasn't the nail!
2 my thumb. every time
2 ow. I don't even have thumbs
@plant.good
1 drink up, little plant!
1 look how tall it is!
1 good plant!
2 good plant
2 there. drink slowly
2 it keeps growing. I don't
@xgift.make
1 I made you something!
1 special delivery!
1 I have a present for you!
2 I made you something. it's small
2 special delivery. sign here
2 I have something for you
@xgift.for
1 for you!
1 it's for you! really!
2 for you
2 here. all yours
@xgift.open
1 shall I open it?
1 can I help you open it?
2 I can open it for you
2 want me to open it?
@xgift.wish
1[christmas] merry Christmas! this one's from me!
1[december,!christmas] it's nearly Christmas!
1[december,!christmas] I love December!
2[christmas] merry Christmas. I wrapped it myself
2[december,!christmas] Christmas is coming. be ready
2[december,!christmas] early present. don't get used to it
@snowman.start
1 I'm making a friend!
1 snowman time!
1 let's build a snowman!
2 I'm building somebody quiet
2 snowman. cold paws first
2 a friend who doesn't eat cookies
@snowman.end
1 hello, Frost!
1 he's perfect!
1 he has my eyes!
2 done. he looks like my uncle
2 he's cold. I like him
2 nice to meet you. don't melt
@climb.rest
1 ooh, that's a long way down!
1 so high already!
1 almost there!
1 I can climb anything!
2 this is higher than it looked
2 who builds windows this high
2 don't look down. I looked down
2 one paw at a time
@rope.up
1 rope time!
1 a rope and I'm up there!
1 hold on tight, me!
2 a rope. hold, please
2 stairs would be nice
2 going up. slowly
@who.there
1 who's there?
1 coming, coming!
1 hi! come in! oh, too small
2 yes? who is it
2 coming. slowly
2 I was asleep. nearly
@come.here
1 here I am!
1 here! what's up?
1 I ran the whole way!
2 yes, I'm here
2 here. what is it
2 I came as fast as I could
@shelf.show
1 this one?
1 good choice!
1 one of my favorites!
2 this one. yes
2 careful with that
2 top shelf
@ufo.what
1 what was THAT?
1 did something fly past?
2 uh. what was that
2 a very fast lamp?
@ufo.here
1 hello up there!
1 it came back! look!
2 it's back. of course it's back
2 it stopped right over me. why me
@ufo.up
1 whoa whoa whoa!
1 my feet! where's the floor?
2 hey! I was standing there!
2 put me down. slowly
@ufo.fun
1 actually, this is fun!
1 wheee! again, please!
2 fine. nice view
2 hm. it tickles
@ufo.after
1 nobody will believe me
1 they had such big eyes
2 nobody will believe this
2 they could have asked first
@ufo.left
1 they left something!
1 wait, they dropped this!
2 they forgot something
2 what's this? it's still warm
@duck.hear
1 do you hear that? quacking!
1 shh! something's coming!
2 what's that noise
2 quacking. I hear quacking
@duck.see
1 ducks!!
1 a parade!
2 oh. ducks
2 small ones too. aww
@duck.wait
1 hey, wait for the big duck!
1 can I be a duck too?
2 hold on. I'm coming
2 slower, please
@duck.march
1 left, right, left, right!
1 quack quack! am I doing it right?
2 where are we marching
2 I'm the last duck. good
@duck.bye
1 bye, ducks!
1 swim safe, little guys!
2 bye. eat well
2 safe trip, small ones
@snail.see
1 is that... gold?
1 ooh, a golden snail!
2 a snail. a shiny one
2 is that real gold?
@snail.race
1 want to race me?
1 to over there! ready?
2 race you. I might even win
2 first one over there wins
@snail.won
1 I beat a snail! I beat a snail!
1 first! by a mile!
2 won. finally, at something
2 ha. first
@snail.wait
1 take your time!
1 you're doing great!
2 no rush
2 wake me when you're here
@snail.gone
1 huh? the snail is gone!
1 it was right there!
2 gone. did it win?
2 never trust a slow one
@arrow.you
1 #me? is that you?
1 hi #me! ...#me?
2 #me? you look lost
2 is that #me's mouse?
@arrow.no
1 wait, you're over there!
1 no, #me's is over there!
2 no. there are two of them
2 that one is #me's. so who's this
@arrow.lost
1 are you lost?
1 come here, little one!
2 come here. I don't bite
2 lost? me too, sometimes
@arrow.pat
1 there you go!
1 aww, it likes that!
2 there. better?
2 good little arrow
@arrow.follow
1 it's following me!
1 look, it comes with me!
2 why is it behind me
2 it's still there. ok
@arrow.keep
1 can we keep it? please?
1 I'll call it Clicky!
2 fine. it can stay
2 it can sleep next to me
@arrow.bye
1 it knows the way now!
1 bye! visit me again!
2 there it goes. be careful
2 off you go. mind the icons
@star.look
1 so many stars tonight!
1 one of them is winking!
2 nice stars
2 the sky is doing well tonight
@star.fell
1 it fell right out of the sky!
1 a star! right there!
2 the sky dropped something
2 that was close
@star.hot
1 too hot! way too hot!
1 ow! it's still cooking!
2 ow. hot
2 hot. very hot. ow
@star.cool
1 cool down, little star!
1 almost... one more blow!
2 like soup. you have to blow
2 almost cool enough
@star.after
1 I made a wish. it's a secret
1 I'm keeping it forever!
2 I wished for soup
2 the sky has one less now. sorry
@santa.hear
1 shh! do you hear bells?
1 bells! up there!
2 bells? at this hour?
2 I hear bells
@santa.see
1 SANTA!!
1 it's him! it's really him!
2 oh. it's HIM
2 Santa! hey! over here!
@santa.drop
1 he dropped something!
1 a present! a flying present!
2 something's coming down
2 is that for me?
@santa.guess
1 it rattles! what's in it?
1 I can't wait! I can't wait!
2 not socks. please not socks
2 it's light. hm
@santa.thanks
1 he remembered us!
1 thank you, Santa!
2 he knew. how did he know
2 thanks, old man
@santa.after
1 best night of the year!
1 he waved! did you see? he waved!
2 good night, Santa
2 ok. now I believe in him
@count.on
1 {x}! again! again!
1 {x}! wheee!
2 {x}. still alive
2 {x}. gently, please
@count.lost
1 umm... I lost count! one!
1 wait, how many was that? ok, one!
2 hm. lost count. one
2 I blinked. back to one
@count.skip
1 {x}! wait, did I skip one?
1 {x}! or... whatever! {x}!
2 {x}. I may have skipped one
2 {x}. one got away. nobody saw
@caught.squeal
1 eeeee!
1 whee hee hee!
2 eep
2 oof. hi
@bug.yes
1 I got it! hello, little bug!
1 look! look! I got one!
2 got you. easy now
2 ha. in the net
@ball.hop
1 whoa! a ball under me!
1 too slow, ball!
1 I jumped it! did you see?
1 like jump rope, but round!
2 no. not today, ball
2 that was my exercise for today
2 it went under me. good
2 go around next time, ball
@ball.trap
1 got it! want it back?
1 is this yours?
1 mine now! kidding! mostly!
1 look what rolled in!
2 you lost something
2 I stopped it. you're welcome
2 a delivery. for you, I think
2 your ball ran away from you
@ball.back
1 back to you!
1 return to sender!
1 I can kick too!
1 one touch! easy!
2 no thanks. back it goes
2 wrong address, ball
2 yours, I believe
2 there. keep it on your side
@ball.bonk
1 ow! was that a ball?
1 hey! who kicked that?
1 I wasn't even playing!
1 a ball! right in the face!
2 ow. I'm not the goal
2 and I was so comfortable
2 who. kicked. that
2 I don't even play soccer
@ball.sorry
1 sorry! my foot did that!
1 oops! are you ok?
1 oh no! that wasn't for you!
1 sorry! the ball wanted to visit you!
2 sorry. I aimed at the wall
2 oh. that was you
2 my foot says sorry
2 oops. you make a good wall
@trip.go
1 off to the other screen!
1 long walk! see you!
2 I'm going over there
2 it's far. wish me luck
@trip.here
1 phew! that's a long way!
1 made it! whoo!
2 so... far...
2 next time I take the bus
@trip.home
1 my screen! finally!
1 back on my side!
2 back. my legs are done
2[corner] there's my corner
@trip.visit
1 knock knock! I walked all the way here!
1 I walked all this way for you!
2 I came to sit with you
2 got any snacks? long walk
@far.call
1 hello over there!
1 hey! can you see me?
2 hey! you! over there!
2 anybody home over there?
@far.answer
1 what? I can't hear you!
1 hi! you look so tiny!
2 what?
2 too far! send a letter!
@far.end
1 he's so small from here
1 I'll tell him later
2 good talk
2 never mind
";
  public static List<string> EventGroups {
    get {
      List<string> r = new List<string>();
      foreach (string l in ACTS2.Split('\n'))
        if (l.StartsWith("@") && !l.StartsWith("@@")) r.Add(l.Substring(1).Trim());
      return r;
    }
  }
}
