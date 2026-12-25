// Clawd the desktop pet: words for the short trips by ride (clawd_pet_travel.cs). They fit all ten things: no line says what he is sitting in.
//   ride.go = he has decided to go somewhere. ride.fly = in the air. ride.two = in the air, and the other one hangs on underneath.
//   ride.over = on the way to the other monitor. ride.lost = the window he wanted to land on is gone. ride.else = landed somewhere else.
//   ride.there = landed. ride.hang = the one underneath has just grabbed hold. ride.off = he has let go and stands. ride.wave = it left without him.
//   ride.race = off for a race. ride.won = first one there. ride.second = second one there.
static partial class Voice {
  const string TRAVEL = @"
@ride.go
1 I'm not walking THAT!
1 let's go over there!
1 time for a trip!
1 oh! I know how I get there!
1 hold my spot!
1 be right there! wherever that is!
1 I've got just the thing for this!
1 my feet said no. so!
2 walking is for people with time
2 I have a ride for that
2 I'm going out. briefly
2 far. so, not on foot
2 there. I want to be there
2 legs are off duty
2 a change of scenery, then
2 I'll take the short way
1 I need to be over there! right now!
1 you have to see this one!
1 it's too far for these legs!
1 okay okay okay! trip time!
1 I have places to be!
1 guess who isn't walking today!
1 don't blink! I'm leaving!
1 let's see what's over there!
1 I packed nothing! let's go!
1 it's a good day to go somewhere!
1 stand back! I'm taking off!
1 I'm going THAT way!
1 walking? me? now? no!
1 this calls for something bigger!
1 I've been here long enough!
1 all aboard! just me? all aboard!
1 I'm going on a trip! a small one!
2 this seat is taken. by nobody. I'm leaving
2 I could walk. I won't
2 there's a better way to do this
2 I'll be over there. don't follow
2 I've seen this spot now
2 my feet had a long day
2 one ticket. one way
2 let's get this over with
2 I'm needed elsewhere. probably
2 time to move. sitting down
2 that's a lot of steps. no
2 I know a shortcut
2 departure. on time, as always
2 I'm not lazy. I'm efficient
2 fine. I'll go and look
2 I called ahead. nobody picked up
2 it's over there, and I'm over here
@ride.fly
1 wheeeee! hee hee!
1 look how small everything is!
1 hi, everybody down there!
1 I never want to walk again!
1 the taskbar looks so tiny!
1 this beats walking!
1 are we there yet? no? GOOD!
1 I'm steering! I think!
2 traffic is light today
2 no luggage. ideal
2 the view is acceptable
2 on schedule
2 I don't look down. I looked down
2 smooth so far
2 nobody up here but me
2 much better than stairs
1 the air is so AIRY up here!
1 no hands! okay, hands! hands!
1 I can see the whole desk!
1 faster! no wait! this is good!
1 I was made for the sky!
1 look at me go!
1 wind in my face! I love it!
1 don't look down don't look down!
1 birds do this every day?! LUCKY!
1 is anybody watching? I hope so!
1 this part is my favorite!
1 almost there! I think! maybe!
1 up here it's all mine!
1 I should do this every day!
1 my tummy is still down there!
1 hello, pixels! goodbye, pixels!
1 left! no! other left!
2 the floor looks better from here
2 I might do this more often
2 no traffic lights. finally
2 I'd wave, but I'm busy
2 nice and quiet up here
2 I paid for the window side
2 we're on course. I'm told
2 a bit windy. I'll allow it
2 this is faster than it looks
2 I'm fine. I'm holding on for fun
2 no snacks on this trip. noted
2 I can see my spot from here
2 it's all downhill from here. hopefully
2 don't talk to the driver
2 I closed my eyes for the good part
2 this is the calm part
2 it does what I want. so far
@ride.two
1 are you still down there?
1 hold on extra tight!
1 you're heavier than you look!
1 no wiggling back there!
1 next stop: wherever I land!
1 two for the price of one!
2 you could have walked
2 stop swinging
2 this is not a bus
2 don't look at me. look ahead
2 if you let go, wave
2 feet up at the landing
1 how's the view down there?
1 we're a TEAM! hold on!
1 don't let go! please don't let go!
1 it steers funny with you there!
1 are you waving? don't wave!
1 passenger! say something!
1 I can feel you wiggling!
2 I didn't sell you a ticket
2 lift your feet
2 you're the reason we're slow
2 hold on. that's all you have to do
2 please keep your arms up there
2 we're one Clawd over the limit
2 no singing down there
@ride.over
1 other monitor, here I come!
1 I'm crossing over!
1 see you on the other side!
1 next screen, please!
1 off to the neighbors!
2 changing screens
2 I'll be next door
2 see you over there
2 passport, check
2 one screen over, please
1 there's a whole other screen over there!
1 goodbye, this side! hello, that side!
1 big jump! hold your breath!
1 I'm going all the way over!
1 over the edge I go!
1 there's more desk behind this edge!
1 the other side has no idea!
2 this side is full of me already
2 leaving this screen. it was fine
2 I hear the other side is quieter
2 the edge. I know the edge
2 moving on, one screen at a time
2 forward my mail to the next screen
2 a longer trip, this one
@ride.lost
1 hey! where did it go?!
1 that was my landing spot!
1 come back, window! please!
1 uh. new plan!
1 I had it! it was that close!
2 it moved. of course it moved
2 my landing spot just left
2 fine. somewhere else, then
2 that was there a second ago
2 turning around
1 who took my window?!
1 it was there! and now it's NOT!
1 abort! abort! other plan!
1 eek! no landing here!
1 oh come on! I was almost there!
1 where do I land now?!
1 stop moving the places!
2 and it's gone
2 that's a new one
2 somebody closed my airport
2 I see. nothing. I see nothing
2 plan B. there's always a plan B
2 I'll take what's left, then
2 it couldn't wait ten seconds
@ride.else
1 close enough!
1 I totally meant to land here!
1 this works too!
1 surprise landing!
1 well! hello, new place!
2 not where I was going
2 this will do
2 I planned this. just now
2 a detour. nothing more
2 same thing, other place
1 not there! but here! here's good!
1 I found a new place! by accident!
1 shh! this is where I wanted to be!
1 phew! solid ground!
1 plan B is my favorite plan!
1 I wanted to come here all along!
1 any landing is a good landing!
2 here, then
2 wrong place. right way up
2 I had a different picture of this
2 it has a floor. good enough
2 let's say this was the plan
2 I asked for the other one
2 close. in a wide sense
@ride.there
1 I made it! in one piece!
1 ta-da! landed!
1 wow! what a landing!
1 one more time! pleeease!
1 and I didn't even get tired!
1 ten out of ten! would ride again!
2 arrived
2 on time, too
2 that's how you travel
2 no tip needed
2 solid ground. good
2 I barely felt that
1 perfect landing! write that down!
1 hello, new spot!
1 I'm here! did you miss me?
1 that was SO fast!
1 my legs feel all wobbly! happy wobbly!
1 both feet on the ground! all four!
1 best trip of my LIFE!
1 I want to go back! and come again!
1 wow! it's nice over here!
1 did it! all by myself!
1 zero crashes! new record!
1 thank you for flying with me!
1 whee! okay! what's over here?
1 I'm still tingling!
1 landed! nobody panic!
1 told you I'd be right over!
1 feet! ground! hello again!
1 what a ride! what a RIDE!
1 I was so brave! did you notice?
2 here we are
2 quick, wasn't it
2 that was my good landing
2 I've had worse
2 nothing broke. a good trip
2 seven steps saved. easily
2 and nobody clapped
2 I'd do that again. later
2 the ground and I have made up
2 that went the way I said
2 no bags to pick up. nice
2 right on the spot. more or less
2 please stay seated until I stop
2 it's the same air over here
2 I didn't scream. that was the wind
2 done. where's my chair
2 on foot I'd still be walking
2 I give it four stars
2 a clean landing. frame it
@ride.hang
1 wait for meee!
1 make room! here I come!
1 I got it! I got it!
1 whoa! up we go!
1 you forgot somebody! me!
2 I'm coming along
2 don't mind me
2 one extra passenger
2 I don't need a seat
2 this holds. I assume
1 got it! don't look at me! fly!
1 take me with you!
1 I'm on! go go go!
1 hanging on with everything I have!
1 surprise! I'm coming too!
1 my feet are in the AIR!
1 is this safe? who cares!
2 I'm not here. keep going
2 cheaper this way
2 standing room only, I see
2 I was going that way anyway
2 it's fine. I've got two arms
2 don't shake it
2 I'll get off when it stops
@ride.off
1 thank you, that was amazing!
1 let's do that again!
1 my arms are SO long now!
1 I flew! kind of!
1 best passenger ever, that's me!
2 thanks. never again
2 I'd have preferred a seat
2 my stop
2 that was not on the ticket
2 my arms want a word with you
1 I didn't let go once!
1 that was better than sitting!
1 my turn to steer next time!
1 wow! my paws are tired!
1 I hung on the WHOLE way!
1 you're a great driver! mostly!
1 hello ground! I missed you!
2 I've had softer rides
2 I'll take the stairs back
2 my arms are longer now. great
2 you hit every bump up there
2 I counted. I almost let go twice
2 for free, it was okay
2 let's not make this a habit
@ride.wave
1 hey! you forgot me!
1 bring me something!
1 okay! next time then!
1 bye! have fun!
1 aw. just missed it!
2 I'll walk, thanks
2 go on without me
2 I'll be here
2 missed it. on purpose
2 more floor for me
1 send me a postcard!
1 save me a seat next time!
1 wait! aw! okay! bye!
1 tell me how it was!
1 I'll guard the floor!
1 have a good trip!
1 so high! look at that!
2 off he goes
2 peace and quiet. at last
2 don't hurry back
2 I'll keep your spot warm. or not
2 looks windy up there
2 I get seasick anyway
2 that thing had one more seat
@ride.race
1 race you! ready? GO!
1 last one there does the dishes!
1 bet I'm faster!
1 on your marks! get set!
1 first one there wins EVERYTHING!
2 race. now. don't cry
2 I'll be there first
2 try to keep up
2 loser carries the snacks
2 I give you a head start. no, I don't
1 on three! one! THREE!
1 I'm already winning!
1 you'll only see my dust!
1 loser says something nice!
1 no cheating! okay, a little cheating!
1 my ride's faster than yours!
1 ready, set, bye!
2 second place is over there, for you
2 don't look at me. look where you fly
2 let's see who gets there. me
2 this won't take long
2 I'd say good luck, but no
2 may the better one win. so, me
2 I started already. keep up
@ride.won
1 I got here FIRST!
1 I WON! did you see?!
1 fastest Clawd alive!
1 winner winner!
1 woohoo! I did it!
2 first. naturally
2 I've been here for hours
2 I was starting to worry
2 and that's a win
2 no surprises there
1 number one! number one!
1 I beat you! I really beat you!
1 best racer on this desk!
1 I forgot to breathe the whole way!
1 I want a medal! a big one!
1 undefeated! as of right now!
1 I win I win I win!
2 oh. you're here too
2 I had time for a nap
2 let the record show
2 it wasn't close
2 I even slowed down at the end
2 you may applaud
2 one for me
@ride.second
1 no fair! you cheated!
1 I had headwind!
1 again! this time I win!
1 second is also a medal!
1 I stopped to look at things!
2 I wasn't racing
2 your start was early
2 I took the scenic way
2 I let you
2 enjoy it while it lasts
1 best of three! come on!
1 my ride was sleepy!
1 I let you win! this time!
1 aw! SO close!
1 you're fast! I'm faster tomorrow!
1 I took a wrong turn! in the air!
1 okay okay! you win! wow!
2 I stopped for the view
2 first is overrated
2 you were lucky with the wind
2 I measured it. it was a tie
2 was that today?
2 I land better, though
2 quality takes time
";
}
