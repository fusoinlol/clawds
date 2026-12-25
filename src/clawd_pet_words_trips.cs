// Clawd the desktop pet: more words for coming up, saying hello, going home, and for what the other one does down
// there (the same groups as TRIPS in clawd_pet_talk.cs, where the first lines of each stand). How a line is written: top of
// clawd_pet_talk.cs. What is certain in each group:
//   go.up        still on the place below the screen, about to come up (28 letters at most: small bubble)      grow 
//   he has just grown to his big size
//   up.look      the owner called him, he looks around       up.ready   after that hello          up.self  came by himself, no hello
//   up.called    the owner called him           up.second  the second one arrives where the first one is
//   up.high      shot much too high by a spring          up.balloon hangs from a balloon      up.umbrella  floats down under an umbrella
//   up.ladder    on the ladder        up.ladder2  he is up and looks down at the ladder; nobody has to be holding it
//   hi.*         his first hello for hours: morning 5 to 11, day to 18, evening to 23, then late
//   bye.called   the owner sent him home, in a hurry         bye.self   goes home by himself
//   down.*       on the edge, just before he dives, floats, climbs down, or walks backwards over it      down.slip  over he goes
//   carry.*      one rides home on the other: he asks, the other one answers, they jump
//   see.off      the other one is just going home        alone      he has gone
//   did.*        the other one, down on the place below the screen, waves, falls asleep, wakes up, dances, is
//   stroked, finds something, or there is a show
static partial class Voice {
  const string TRIPS2 = @"
@go.up
1 time for the big screen
1 up there is calling me
1 going up! don't wait
1 I'm off on a mission
1 somebody has to explore it
1 see you on the big side
1 I need more room to hop
1 my legs want an adventure
1 what's new up there?
1 they miss me up there
1 back soon, with stories!
1 I'm going all the way up
1 watch me go!
1 I've got a good feeling
1 I packed nothing. I'm ready
1 off I go! be brave, basement
1 I heard it's bigger up there
1 the arrow may need my help
1 I can't sit here all day
1 up! it's always up!
2 the couch up there is better
2 I'll go sit somewhere bigger
2 more room for sitting
2 no buttons up there. good
2 I need a change of floor
2 my turn for the view
2 a little trip. very little
2 I'm only going to sit there
2 keep my pillow warm
2 I miss my other spot
2 I'll take my nap upstairs
2 one of us has to do it
2 I'll bring you a crumb
2 hold the fort. sit on it
2 fine, I'll go
2 no hurry. I'm late already
2 upstairs. personal reasons
2 I'd like to see some sky
2 I go up, I sit, I come back
2 stay seated. I'm going
2 it's a long way to a nap
@grow
1 look how big I am!
1 ta-da! full size!
1 I grew! did you see?
1 bigger! better! me!
1 small was nice. big is nicer
1 hello, long legs
1 pop! there I am
1 more me for everybody!
1 I'm huge! ok, medium
1 one size up!
1 I feel ten feet tall
1 watch out, big Clawd!
1 room for all my ideas
1 from small to tall!
1 finally, the big version
1 unfolded!
1 the same, only more
1 that tickles every time
1 new size, same genius
1 my feet are far away now
1 big enough for anything
1 I should've grown years ago
2 more of me to sit with
2 oof. unfolded
2 better. I was folded
2 big again. hungry again
2 now I take up proper space
2 there's the rest of me
2 extra large. as ordered
2 I always forget this part
2 my stomach grew first
2 wider, too. good
2 it's not weight. it's zoom
2 hello, belly. long time
2 well, that's all of me
2 growing up took one second
2 I creak a bit when I do that
2 nice. my legs came along
2 same Clawd, bigger portion
2 now I need a bigger snack
2 puffed up like bread
2 being small was cute. it's over
2 full size. half awake
2 all of me made it
@up.look
1 so much screen!
1 what a view!
1 hello, big world!
1 this place is HUGE
1 I could run for miles!
1 look how far it goes!
1 it smells like adventure
1 where do I start?
1 did somebody clean up here?
1 so much room to hop!
1 this is where it all happens!
1 I missed all this space
1 let's see, let's see...
1 I can go left! or right!
1 so many corners to check
1 my kingdom!
1 what changed since last time?
1 just like I remember, but wider
1 a whole screen! for us!
1 nobody told me it's this pretty
1 wow. who dusts all this?
1 big floor, big sky, big me
2 big. as usual
2 so this is upstairs
2 a lot of floor to not walk on
2 where's the comfortable part?
2 good. nobody's in my way
2 far too much space for one nap
2 wide. very wide
2 I see a few good places to sit
2 hm. no fridge
2 well, it's roomy
2 everything's so far apart up here
2 who needs this much screen?
2 ok. it'll do
2 still no couch
2 somewhere in here there's a crumb
2 looks calm. don't ruin it
2 let me find the quiet end
2 it's nice. I won't say it twice
2 oh. this again. good
2 so many pixels to ignore
2 the ceiling's still up there. good
2 it could use a rug
@up.ready
1 what's first?
1 ok! what do we do?
1 give me a job!
1 all my legs are ready
1 adventure, here I come!
1 where do you need me?
1 I'm all yours!
1 let's make today loud
1 first a lap, then a plan
1 I'll go look at everything!
1 ready! steady! wait, for what?
1 I'll be good. mostly
1 I'm going to find something shiny
1 so, which corner first?
1 let me at it!
1 you work, I explore
1 I brought my best mood
1 ok, big screen, show me something
1 who wants fun? me!
1 I'm going to touch everything
1 what can I climb around here?
1 today's a good day to hop
2 now, where do I sit?
2 hello done. now sitting
2 you won't even notice me
2 I'll be quiet. it's my talent
2 point me to the soft part
2 that was the exciting part of my day
2 I'll start with a break
2 don't mind me. I'm furniture
2 I'll supervise. seated
2 first things first: nothing
2 that was a lot of hello
2 if you need me, don't
2 any snacks on the program?
2 I'll go be cozy now
2 ok. settling begins
2 you do the work. I do the sighing
2 let's keep it calm
2 I came, I waved, I'm done
2 big plans: none
2 my usual corner, please
2 now the good part: sitting
2 I'll be low and wide over there
@up.self
1 surprise! it's me
1 I was in the neighborhood
1 did somebody say adventure?
1 I couldn't wait any longer
1 I was bored. now I'm not
1 I had an idea. it's up here
1 I got curious again
1 nobody called me. I came anyway
1 just checking on things
1 I missed the big floor
1 I brought you... me!
1 I let myself in
1 I've come to help! with what?
1 hello, screen. round two
1 the basement's too small for my plans
1 I followed my feet
1 here for the view!
1 I wanted to wave from close up
1 my legs said up, so up
1 I finished everything down there
1 knock knock. I'm in already
2 passing through. slowly
2 I was told there's sitting up here
2 it's only me. sit down
2 I needed a bigger couch
2 don't clap
2 I'm here on snack business
2 I took a wrong turn. on purpose
2 change of scenery. same me
2 I heard it's warm up here
2 pretend you ordered me
2 my legs needed air
2 I'm on a break from my break
2 I brought my own silence
2 nobody sent me. I just get like this
2 a little outing. very brave of me
2 one of those days. I went out
2 shh. I'm sneaking
2 hello. no speeches
2 I was nearby
2 I got lonely. I mean bored
2 here I am. try to stay calm
2 all that way for a nap
2 I forgot why I came. I'll stay, then
@up.called
1 here I am! what's up?
1 that was my button!
1 one Clawd, as ordered!
1 I came as fast as I could!
1 somebody needs me!
1 yes! I'm here! what is it?
1 delivery! it's me!
1 I felt a press!
1 tell me the plan!
1 you pressed, I came!
1 special delivery, slightly orange
1 I knew you'd call
1 room service!
1 ready! what are we doing?
1 best button you ever pressed
1 I dropped everything to come!
1 present!
1 one press, one Clawd. that's the deal
1 a new Clawd! congratulations!
1 emergency? no? good! hi!
1 I love being called
1 here! with all four feet!
1 took me no time at all!
2 you pressed. I suppose that's me
2 somebody ordered a Clawd
2 yes? I was about to sit
2 this better be about food
2 ok, I'm up. literally
2 I heard you the first time
2 I came. slowly, but I came
2 you could've just waved
2 fine, you have me. now what?
2 I'm here. you may relax
2 what is it? is it soft?
2 that button works. sadly
2 I left a warm spot for this
2 here I am. don't look so happy
2 all this way for you
2 so. you missed me
2 at your service. sitting counts, right?
2 I hope this is about snacks
2 present. in body
2 you called, I sighed, I came
2 if it's work, I'm somebody else
2 you wanted the calm one? here
2 what can I not do for you?
2 I was in the middle of nothing
@up.second
1 now we're complete!
1 did you start without me?
1 two is better!
1 here comes the fun one!
1 make room! I'm here!
1 you can't have all this alone!
1 what did I miss?
1 hi, roommate!
1 it was boring without you
1 look, it's us again!
1 party of two!
1 I heard you're having fun
1 the team's back!
1 so THIS is where everybody is
1 twice the Clawd!
1 nobody leaves me downstairs!
1 tell me everything you did!
1 I came to help you sit
1 found you!
1 one plus one is us!
1 I ran out of things to do alone
2 somebody has to keep an eye on you
2 I'm only here because you are
2 don't start. I just got here
2 two of us. there goes the quiet
2 is there a second couch?
2 I followed the noise
2 I wasn't worried. I was walking by
2 hi. no hopping at me
2 did you save me a seat?
2 ok. who's hungry?
2 I thought you'd be louder
2 so. what have you broken?
2 you look bigger up here
2 I'm the quiet half
2 nice place. is this all yours?
2 I saw you up here. sitting wrong
2 here I am. you're welcome
2 the good half has arrived
2 now sit. we're complete
2 it was tidy down there. I hated it
2 scoot over
2 I came to sit next to somebody
@up.high
1 too up! TOO UP!
1 hello, birds!
1 so high! so very high!
1 wrong floor!
1 I overshot!
1 that's a strong spring!
1 next stop: ceiling!
1 BOIIIING!
1 this isn't my floor!
1 who needs a ladder!
1 is this space?!
1 higher than planned!
1 the spring likes me!
1 whoaaa, nice view!
1 mission control?!
1 I'm weather now!
1 floor, wait for me!
1 yes! yes! oh no! yes!
1 best spring ever!
1 I passed the floor!
1 up! still up! why up?!
1 I'm taller than everything!
1 look, Ma, no floor!
2 too much spring!
2 that's the ceiling!
2 I said a little push!
2 let me down!
2 I don't live up here!
2 why so much?!
2 never again!
2 is anybody catching me?
2 I can see my mistake from here
2 too much sky!
2 bring the floor up!
2 oh, that's high. OH
2 a ladder! next time a ladder!
2 I was told: gentle!
2 I looked down. why did I look?
2 who needs this much height?!
2 I'm a bird now. great
2 that spring is fired!
2 gravity! any time now!
2 goodbye, floor!
2 I had such a calm plan!
2 nobody needs to be here!
2 this isn't sitting height!
@up.balloon
1 lighter than air! me!
1 look, no stairs!
1 it's pulling me! good balloon!
1 I'm a balloon pilot now
1 up we float!
1 don't anybody sneeze
1 I've got a balloon and a dream
1 my legs are swinging!
1 one balloon, one Clawd, no plan
1 slow flying is still flying
1 where are the brakes on this?
1 so this is how clouds travel
1 is this thing full enough?
1 I'm the basket!
1 wave, everybody!
1 wind, be nice!
1 landing is the next problem
1 I feel like a birthday
1 hold tight, me!
1 no flapping needed!
1 captain of one balloon!
1 it's round and it likes me!
2 finally, no walking
2 a ride. with a string
2 nobody look at my feet
2 slow. I like slow
2 the balloon does all the work
2 I'm not heavy. see?
2 all my trips should be like this
2 it holds me. I'm touched
2 up without effort. finally
2 please, no pointy things
2 I trust this string. do I?
2 I could nap like this
2 this is my speed
2 steady, balloon. steady
2 I'm basically a happy suitcase
2 no bumps. very classy
2 I weigh exactly one balloon
2 if it pops, I was never here
2 I look elegant. don't laugh
2 round things are the best things
2 floating suits me
2 is there a snack on this flight?
@up.umbrella
1 the wind picked me up!
1 I'm a dandelion!
1 umbrellas can FLY!
1 thanks, wind!
1 landing with style!
1 who needs rain?
1 up fast, down slowly!
1 I rode the wind!
1 the wind and I are friends now
1 parachute mode!
1 look! no falling!
1 I'm a very slow meteor
1 a bit left, wind!
1 swing left, swing right!
1 that gust had my name on it
1 gently... gently... me!
1 is it raining? no? great!
1 nobody told me umbrellas do this!
1 floating is falling, but polite
1 I should do this at every wind!
1 down I float!
1 I'll take the slow way down!
1 my own private cloud!
2 like a very calm leaf
2 it's dry under here, at least
2 no walking, no rain. good
2 slow is the only way down
2 the umbrella did most of it
2 nobody rush me
2 an entrance, finally
2 I'd like all falling to be like this
2 good umbrella. steady
2 down, but with manners
2 that wind was rude, but useful
2 I can see where I'll sit
2 almost there. no hurry, floor
2 this beats stairs
2 easy does it
2 a soft arrival. at last
2 I'm not falling. I'm lowering
2 floating is sitting, but higher
2 so calm. somebody paint this
2 please thank the wind for me
2 blown in like the mail
2 I hold it, it holds me
@up.ladder
1 one foot, other foot, next foot
1 I'm climbing! look!
1 who needs an elevator!
1 left foot! other left foot!
1 this ladder's good!
1 almost up!
1 hup! hup! hup!
1 four feet, many rungs
1 I'm basically a firefighter
1 nearly there!
1 hold on, all of me!
1 it wobbles! I love it!
1 climbing is just walking, but up
1 step, step, step, yes!
1 how many rungs? lots!
1 a mountain with steps!
1 coming! don't start without me!
1 it's leg day!
1 next rung! hello!
1 I'm stronger than I look!
1 one more! and one more!
1 if you see my head, wave!
1 I can smell the top!
1 so this is what giraffes see!
2 why are the steps so far apart
2 one rung at a time. with breaks
2 it's stairs with holes in them
2 I could be sitting right now
2 halfway. let's call it done
2 whose idea was up?
2 my legs want a raise
2 is there a bench on this thing?
2 every rung is a decision
2 carry me, ladder
2 huff. puff. rung
2 I was hoping for an escalator
2 don't wobble, ladder. we're a team
2 the view better be good
2 one more, then I live here
2 if I stop, I'll stay
2 who put the screen so high?
2 I was promised an elevator
2 almost. I've said that before
2 left, right, sigh
2 a ladder is a fence with ambition
2 up is the worst direction
2 I packed too much belly for this
@up.ladder2
1 bye, ladder!
1 good ladder!
1 nice steps, ladder! thanks!
1 you can rest now, ladder
1 ladder away!
1 stand back! ladder!
1 I did it! every single step!
1 same time next time, ladder?
1 I'll miss you, ladder
1 that's how you climb!
1 down you go!
1 ladder, you were great
1 good work, team ladder
1 watch out down there!
1 and nobody fell off!
1 no more rungs? aww
1 best ladder I ever climbed
1 phew! up is done
1 that was almost too easy
1 don't wait for me, ladder
1 whee, there it goes!
1 my legs did that! these legs!
1 I'm up! who's next?
1 so long, and thanks for the rungs
1 ladder, take a bow!
2 goodbye, ladder. no hard feelings
2 you may go now, ladder
2 good. let's never do that again
2 I won't need you again. I hope
2 take it away. I live here now
2 nice ladder. too many steps
2 well. that was a climb
2 rest, ladder. I will, too
2 fold yourself, ladder
2 I'm not going down that way
2 you were steady. I respect that
2 one of us is very tired. it's me
2 and stay down there
2 a good ladder knows when to leave
2 my legs aren't speaking to you, ladder
2 up. that's my sport for the week
2 close the ladder, it's drafty
2 bye. you were mostly air
2 thanks for carrying me. sort of
2 it was a long relationship
2 next time, come with a cushion
2 there. now it's somebody else's ladder
2 I climbed it. nobody can take that away
2 you did your part, ladder
@hi.morning
1 good morning, good morning!
1 rise and shine! I did!
1 hi! did you sleep well?
1 morning! the day's still new!
1 look who's awake! us!
1 good morning, big face!
1 a fresh day! I saved you some
1 morning! you look almost awake
1 good morning! I'm full of ideas!
1 here's your morning wave!
1 the early Clawd gets the pixel!
1 morning! I ironed my legs
1 hi #me! today's going to be good
1 wakey wakey! oh, you are
1 it's morning! I love this part!
1 good morning! coffee yet?
1 hello from the early shift!
1 morning! nothing's gone wrong yet!
1 you, me, a whole day!
1 good morning! I brought energy!
1 hi! did you dream about me?
1 morning! I'm wide awake! are you?
2 morning. let's not rush
2 good morning. quietly
2 hello. it's very morning
2 hi. I'm awake in theory
2 morning. did you eat?
2 so it's a day again
2 good morning. one eye's still asleep
2 hey. coffee first, talking later
2 morning, #me. soft voice, please
2 you're early. or I'm late
2 morning. I had a speech. it's gone
2 hello. the bed was better
2 good morning. as far as I can tell
2 hi. is it a toast day?
2 oh, it's you. good. morning
2 another morning. they keep coming
2 hi. don't mind my hair
2 morning. I'm mostly here
2 good morning. sit. breathe. eat
2 morning. pancakes would help
2 up already? respect
2 hi. let's have a slow one
2 good morning. that was my whole plan
2 morning. my feet woke up first
@hi.day
1 hi! and hi again!
1 hey #me! it's me!
1 good to see you!
1 hello, favorite human!
1 hey! I missed that face
1 hi! what are you up to?
1 hello from the little one!
1 hi! here's a wave! and one more!
1 hey hey! how's it going?
1 hi! did you drink some water?
1 it's you! I was hoping it's you
1 ahoy, #me!
1 hello, hello, is this on?
1 hi! tell me something good!
1 yoohoo! over here!
1 hello! ready when you are!
1 hi, boss! all legs present!
1 hey, you! yes, you!
1 hi! I practiced this wave
1 good day, good sir!
1 hello! the fun has arrived!
1 hi #me! how's your day?
2 hello. nice to be seen
2 hey. don't stop for me
2 hi. have you eaten?
2 good. it's you
2 hello, #me. no fuss
2 oh, it's you. nice
2 hi. you may wave back
2 hello. I'm waving. that's a lot for me
2 hi. I'd hug you, but the glass
2 hello. still me
2 hi, #me. a snack would suit you
2 hello. this is my friendly face
2 hey. let's have a quiet one
2 hello there. mind if I sit?
2 good to see you. don't tell anybody
2 hey. I came all the way for this
2 hi. you're doing fine, by the way
2 oh, hi. I was waving anyway
2 hello. nobody panic
2 hey, #me. drink something
2 hi. this is my best wave
2 well, hello. I missed you. a bit
@hi.evening
1 good evening!
1 hello, evening crew!
1 evening! how was your day?
1 hi! the day's almost done!
1 good evening, dear audience!
1 hey! did you have dinner?
1 evening! I saved some energy!
1 hi #me! what a day, huh?
1 the evening show starts now!
1 hello! it's cozy hour!
1 evening! what was the best part today?
1 hey! the fun part of the day!
1 good evening! I dressed up. sort of
1 hi! still awake, both of us!
1 evening, boss! all quiet here
1 hello! I found more energy!
1 good evening! shall we?
1 hey #me! that day went fast!
1 evening! anything left to do?
1 hi! your evening Clawd is here!
1 hello, you! hello, evening!
1 evening! I'm not even tired!
1 one wave before the night!
2 good evening. softly
2 evening, #me. you can slow down now
2 hello. best part of the day
2 evening. what's for dinner?
2 hi. this is my evening face. it's the same
2 evening. that was a lot of day
2 hey. feet up, if you can
2 good evening. let's call it a day
2 evening. the couch misses you
2 hi, #me. you've done enough
2 evening. let's be lazy together
2 hello. it's late enough for slippers
2 good evening. did you eat properly?
2 evening. I can hear the pillow already
2 hey. the day's over. we won
2 hi. anything warm in the kitchen?
2 evening. nobody has to hurry now
2 good evening. one Clawd, half asleep
2 evening. it went by without me. good
2 hi. evenings are my best sport
2 good evening. let's do less
2 hey, #me. be nice to your back
@hi.late
1 psst! it's me!
1 hi! it's very late! good!
1 the night crew's here!
1 shh! hello!
1 hey! can't sleep either?
1 it's late! everything's secret now
1 hi #me! quietly! HI! oops
1 we should be in bed! we aren't!
1 late night explorers!
1 one last wave for today!
1 who sleeps? not us!
1 hi! is tomorrow here yet?
1 late night, big plans!
1 hey! want to whisper?
1 good night! I mean, hello!
1 it's so late it's early!
1 bedtime? never heard of it!
1 hi! I'll stay if you stay
1 this is the secret part of the day
1 still going! I'm impressed!
1 hey #me! one more idea, then bed?
1 the moon's up, we're up! hi!
2 it's late, #me
2 hi. bed is also nice, you know
2 hello. why are we awake?
2 it's late. I'll whisper
2 hi. is it yesterday or tomorrow?
2 the pillow called. it's for you
2 hey. finish up. I'll wait
2 late again. I brought my tired face
2 hi. I won't tell anybody what time it is
2 is there a midnight snack, at least?
2 good night. or hello. you choose
2 you're still here. so I'm still here
2 it's dark. that's a hint, you know
2 hi. my eyes are half open. as always
2 go to bed. after saying hi
2 late. but nice and quiet
2 hey. tomorrow is watching us
2 I'd yawn, but then you'd start, too
2 hello. even the clock looks tired
2 ten more minutes, then bed. both of us
2 hi. I was almost somebody who sleeps
2 let's be proud, and then asleep
2 late nights are for snacks and bad ideas
@bye.called
1 home time! bye!
1 got it! going!
1 bye, big screen!
1 I'm off! wave back!
1 yes, boss! down I go!
1 that was fun! bye!
1 quick exit! watch!
1 call me again soon!
1 bye! don't forget me!
1 see you downstairs!
1 I'm going! I'm going!
1 zoom! bye!
1 bye! I left nothing behind!
1 until next time!
1 so soon? ok! bye!
1 what a place! bye!
1 bye! miss me a little!
1 home! home! home!
1 the basement needs me! bye!
1 farewell! big wave!
1 already gone! almost!
1 byeee!
1 I heard you! legs, go!
2 fine, I'm going
2 bye. I was done anyway
2 down already? good
2 I heard you. going
2 ok. but I liked it here
2 home. my favorite direction
2 bye. water the pixels
2 on my way. at my speed, but faster
2 I'll walk. no, run. ugh
2 see you. eat something
2 my bed called, too
2 yes, yes. down
2 you know where to find me
2 bye, #me. nice sitting with you
2 leaving. no speech
2 right. that's my cue
2 take care of my spot
2 I was just getting comfy. bye
2 ok, closing time
2 bye. the crumbs can stay
2 as you wish. sigh. bye
2 good. I was hungry anyway
2 gone. nearly
@bye.self
1 I've seen everything! for now!
1 time to go! bye!
1 my shift is over!
1 going home! so much to tell!
1 bye! it was great up here!
1 I'm off! don't be sad!
1 the basement misses me!
1 home time! my legs say so
1 I'll be downstairs if you need me!
1 that was a good visit!
1 off I go! wave, please!
1 see you soon, big screen!
1 adventure done! snack next!
1 I must go. very important. no idea what
1 I'm heading down! hold my spot!
1 thanks for the view!
1 gotta hop!
1 bye! be good, screen!
1 explorers go home sometimes, too
1 my stuff's downstairs. bye!
1 I'll go tell the basement about today
1 bye #me! same screen, next time!
1 I've run out of corners! bye!
2 right. I'm going home
2 well. this was nice. bye
2 I sat here enough. now I'll sit there
2 bye. don't get up
2 home. there's a snack down there
2 I'm out of sitting. need a refill
2 that's enough going out for me
2 bye, #me. look after yourself
2 this is me leaving quietly
2 I miss my own corner
2 ok. off I go. slowly
2 if you need me, I'm lying down
2 my visit is over. no tears
2 going down. the easy direction
2 thanks for having me. nice floor
2 bye. keep the spot free
2 I should go before I grow roots
2 nap time. the real one
2 the couch won't sit on itself
2 I'll see myself out
2 heading home. wake nobody
2 time to be small again
2 a pleasure. mostly the sitting
@down.dive
1 one, two, dive!
1 perfect form, coming up!
1 splash! any second!
1 judges ready?
1 no fear! ok, some!
1 look! headfirst!
1 deep breath!
1 this one's for you!
1 geronimo!
1 big dive, little Clawd!
1 I learned this from a duck
1 ten points, please!
1 down is just up backwards!
1 double spin! maybe!
1 stand back! experts only!
1 three, two...
1 see you at the bottom!
1 I call this one the brick
1 and now, the finale!
1 I've got this! do I? I do!
1 diving board? don't need one!
1 last one in is a rectangle!
1 did I bring a towel? too late!
1 nobody splash me!
2 this is the part I don't like
2 nobody told me it's this deep
2 headfirst. who decided that?
2 down. fast. let's go
2 if I splash, sorry
2 my eyes are closed already
2 no applause, please
2 ok. one, two... two... two...
2 quick, before I think about it
2 think of dinner. and go
2 a dive. at my age
2 and now, gravity
2 let's get it over with
2 it looks deeper from up here
2 I'm a stone. stones are calm
2 shortest way home
2 I was never good at this. watch
2 belly first, probably
2 oh well
2 feet, say goodbye
2 this isn't a hobby
2 I'd like it noted that I'm brave
2 last look. and down
2 whoever invented jumping, hm
@down.umbrella
1 my elevator's here!
1 umbrella, don't fail me now!
1 float mode on!
1 down like a feather!
1 no rain, just style!
1 bye! look how slow!
1 here comes the gentle part!
1 next floor: home!
1 open, jump, float!
1 I'm my own parachute!
1 wave until I'm gone!
1 one umbrella to go!
1 slow and fancy!
1 it opened! good sign!
1 down we drift!
1 hold tight and hop!
1 the soft way home!
1 I love this part!
1 umbrella first, me second!
1 bye bye bye... slowly...
1 floating home!
1 no umbrella was ever this proud!
1 gravity, meet my umbrella!
1 I leave like a movie star!
2 the civilized way
2 no diving for me, thanks
2 slowly. as it should be
2 down, with dignity
2 an umbrella and no hurry
2 this is how grown ups leave
2 the calm way home
2 soft landing, booked
2 if it closes, I'll be upset
2 floating down. do not disturb
2 umbrella up, me down
2 the slow elevator
2 quiet exit
2 gravity and I made a deal
2 no splash, no drama
2 nice and steady
2 wind, behave
2 I'm taking the scenic way
2 there. like a tea bag
2 it's not raining. I'm just careful
2 and I sink. beautifully
2 down like a warm leaf
2 my favorite way to leave
2 I could have a snack on the way
@down.rope
1 rope's on! here I go!
1 I'm a mountain Clawd!
1 good knot! great knot!
1 foot, foot, foot, foot!
1 hooked! let's go!
1 nobody touch the rope!
1 backwards! that's the trick!
1 I checked it twice! once!
1 climbing down is climbing, too!
1 last look, then down!
1 secret agent exit!
1 this is the exciting exit!
1 see you at the other end!
1 I love knots!
1 the hard way down! my favorite!
1 my feet know the way
1 a rope, a hook, a hero!
1 all tied up! bye!
1 it holds! I think! go!
1 rope, this is Clawd. Clawd, rope
1 watch my technique!
1 if it's tight, it's right!
1 all it needs is me at the end!
1 over the edge! on purpose!
2 one foot at a time
2 a rope. fine. it's something
2 I tested it. by looking at it
2 I trust the hook. I don't know why
2 backwards, so I don't see it
2 tell me when I'm down
2 no sudden winds, please
2 this isn't how I'd design it
2 down the rope. like a heavy spider
2 if I let go, that's also down
2 my arms are short. this takes a while
2 hold, rope. hold
2 it's a short rope and a long story
2 nobody breathe
2 good rope. nice rope
2 I do my own stunts. sadly
2 is that knot supposed to look like that?
2 gravity does half of it
2 careful. precious cargo
2 and down, like laundry
2 if you hear a thump, that was me
2 eyes closed. hands don't need eyes
2 easy. easy. easy
@down.fall
1 bye! what a great visit!
1 keep waving! I'm not done!
1 I could wave all day!
1 bye, everybody! bye, windows!
1 one more wave! and one more!
1 goodbye! nothing can go wrong now!
1 I never look where I walk! bye!
1 look, I can do it backwards!
1 bye! it's all under control!
1 it's safe! I checked! bye!
1 so long! the floor goes on forever!
1 bye! is the edge close? nah!
1 best visit ever! byeee!
1 I walk backwards so I can see you!
1 don't worry about me!
1 goodbye! I'm a very careful Clawd!
1 see you soon! sooner than you think!
1 bye! I'll send a letter!
1 one last look at you! bye!
1 goodbye, goodbye, goodb...
1 and that's how you leave a room!
1 what could be behind me? bye!
1 bye! I've never once fallen!
1 watch this exit! so smooth!
2 goodbye. I'll just back away slowly
2 bye, #me. I know where the edge is
2 see you. I'm very good at leaving
2 well, goodbye. nothing to see here
2 bye. no accidents this time
2 goodbye. watch how calmly I leave
2 so long. I'm careful. I always am
2 bye. I feel something behind me
2 see you. it was cozy
2 bye. I won't turn around. why would I
2 farewell. a dignified farewell
2 bye now. nice and slow
2 see you later. eat, drink, sit
2 goodbye. that went well
2 bye. is it drafty here?
2 so. bye. I'll just take one step back
2 goodbye, big floor
2 bye. finally an elegant exit
2 bye, bye. I've done this before
2 goodbye. I'll remember this floor
2 bye. I have ground under my feet. I think
2 see you soon. very soon, probably
2 take care. I certainly do
2 the edge is miles away. bye
@down.slip
1 EDGE! THERE'S AN EDGE!
1 wrong step!
1 I MEANT THAAAT!
1 no floor! no floor!
1 byeeeEEEE!
1 I forgot the edge!
1 WHERE'S THE REST?!
1 still waving!
1 I'M OK! FOR NOW!
1 this way works, too!
1 found the edge!
1 uh... OH!
1 I take it baaack!
1 falling! stylishly!
1 SURPRISE EXIT!
1 that wasn't floor!
1 gravity! you again!
1 too far! too far!
1 look, no ground!
1 the floor quit!
1 WHEEE! I mean, help!
1 end of screen!
1 smooth! SMOOOOTH!
2 there it is. the edge
2 always the edge
2 and there goes my grip
2 I called it
2 why me
2 that's an edge
2 OH COME ON
2 I said careful
2 typical
2 down it is
2 no floor. great
2 wrong way
2 so much for elegant
2 there goes the dignity
2 and there I go
2 one step too many
2 it was going so well
2 should've looked
2 ugh, gravity
2 this again
2 nope nope nope
2 I hate being right
2 at least it's the way home
@carry.ask
1 can I ride on you?
1 you walk, I wave. deal?
1 my legs are out of hops
1 piggyback? please?
1 be my horse!
1 I've always wanted to ride home
1 can I be the top half?
1 you look strong today
1 I'm tired in all four legs
1 let me up! I'll steer!
1 one ride home, please
1 I'll hold on really well!
1 I ran out of energy. carry me?
1 what if I sit on you and you walk?
1 taxi!
1 next time I carry you. promise!
1 pretty please? all the way down?
1 I weigh almost nothing!
1 hold still, I'm climbing on!
1 let's go home as a tower!
1 I'll be your hat!
1 I'd like the seat with the view!
1 you be the legs, I'll be the view!
2 I'll be on top. don't discuss
2 I'm too full to walk
2 you have legs. use them for us both
2 carry me. it's been a long sit
2 my legs closed early today
2 I'd walk, but I don't want to
2 you're basically a couch with feet
2 let me on. my battery's low
2 I'd like to be delivered
2 is that head free?
2 home, please. gently
2 I'll ride. you do the effort
2 you've got energy. I've got weight
2 be a good bus
2 I walked here. that was my half
2 bend down a bit. perfect
2 carry me and I'll say something nice
2 I'm not lazy. I'm precious
2 no more steps. they're all used up
2 would you lift a friend?
2 I'll lean on you. with everything
2 warm, soft, sleepy. that's the load
2 my turn on top. it's always my turn
@carry.ok
1 I'm the strongest bus!
1 next stop: home!
1 of course! jump up!
1 hold on tight up there!
1 yes! I'm a horse!
1 climb on, sleepyhead
1 tickets, please! kidding!
1 get on! I've got you!
1 I could carry two of you! ok, one!
1 express line! hop up!
1 legs ready! load me!
1 sure! wave from up there!
1 I was born to carry!
1 easy! you're light! sort of!
1 tower time!
1 ok! but I pick the songs
1 four legs are enough for both!
1 you steer, I gallop!
1 that's what friends are for!
1 my head is your couch!
1 let's do it! don't look down!
1 best ride on the screen, coming up!
1 up you go! I ate a big breakfast!
2 don't drool on me
2 get on. before I change my mind
2 ok. but no hopping up there
2 sigh. one way only
2 only because it's you
2 don't wiggle
2 that's one crumb per floor
2 sit still and nobody gets dropped
2 I carry, you're quiet. deal?
2 my poor head. ok
2 only because it's all downhill
2 feet off my eyes
2 I'm a couch, not a horse. but ok
2 all right. gently, gently. oof
2 the things I do
2 you're heavier than your jokes
2 no singing. no steering
2 this is friendship. write it down
2 careful, that's where I think
2 one passenger. no luggage
2 I'll go slow. I always go slow
2 up with you, then
2 don't get used to it
2 fine, but you owe me a nap
@carry.jump
1 giddyup!
1 jump, horse, jump!
1 down we go! together!
1 double dive!
1 both of us! at once!
1 I'm not even walking!
1 best taxi ever!
1 don't let go of me!
1 faster, bus! faster!
1 look, we're flying! both!
1 home by air!
1 woohoo, team!
1 steady! STEADY!
1 I love this bus!
1 off the edge! yes!
1 timberrr!
1 falling in a stack!
1 one, two, us!
1 hold on, everybody!
1 wave! we're leaving!
1 last stop, everybody!
1 I'm steering! nobody's steering!
1 two Clawds, one landing!
2 wait, we're jumping?
2 nobody said jumping!
2 I wanted the slow bus!
2 not the edge! NOT THE EDGE!
2 let me off!
2 walk! I said walk!
2 this isn't the ride I booked!
2 your head is slippery!
2 oh, this was a mistake!
2 brakes! where are the brakes?
2 warn me next time!
2 I take it back!
2 too fast, bus!
2 there was a slow way!
2 home. HOME. HOOOME!
2 is this insured?
2 I trusted you!
2 gently! GENTLY!
2 worst bus! best friend!
2 if we crash, you're the cushion!
2 I'm awake now!
2 who taught you driving?!
2 are we home yet?!
@see.off
1 bye, Squinty! be good!
1 don't forget me down there!
1 come up again soon!
1 I'll keep your spot warm!
1 write me a letter!
1 have a good trip! it's short!
1 wave when you're down!
1 careful! it's a long way down!
1 say hi to the basement!
1 I'll tell you what you missed!
1 bye! who do I talk to now?
1 I'll hold the fort!
1 don't touch my stuff down there!
1 miss you already! go! no, stay! go!
1 happy landing!
1 if you get lonely, look up!
1 bye! bring back a snack!
1 see you later, sleepy!
1 tuck in your legs!
1 last one up here wins! I win!
1 it was fun with you here!
1 I'll wave until you're gone!
1 I'll be loud for both of us!
1 save me a seat!
2 off you go. mind your head
2 bye. hop quietly
2 don't break anything down there
2 go on. I've got sitting to do
2 see you. I'll enjoy the quiet. a bit
2 careful. it's farther than it looks
2 be good. or be quiet. pick one
2 bye, tall one. don't land on your face
2 I'll stay. somebody has to
2 if you find food, call me
2 take your noise with you. leave a little
2 no racing. there's nobody to race
2 say hello to my bed
2 good. now both halves are mine
2 yes. I'm waving back
2 don't touch my pillow
2 go slow. nobody's chasing you
2 see you at bedtime
2 I'll miss you in about an hour
2 down you go. gently, for once
2 it'll be so quiet. hm
2 I'm not sad. it's my resting face
2 have fun. I'll have the spot
@alone
1 I miss him already
1 it's so quiet. hello? hello!
1 ok. now I'm the whole team
1 who do I show things to now?
1 all this screen and only me
1 I can hear my own feet
1 I'll talk to myself. hi, me!
1 one Clawd left. a good one
1 more room to hop! yay. yay
1 I'll be brave. starting now
1 nobody here to call Squinty
1 I win every race now. too easy
1 I could sing! nobody will sigh
1 wow. no sighing at all
1 me, myself and the arrow
1 what do I do with my theories now?
1 I'll save up my stories
1 I'm fine! just louder than needed
1 solo mission!
1 all crumbs are mine now. hm
1 I bet he's bored without me
1 everybody left. by everybody I mean him
1 I'd tell him I miss him. he'd sigh
1 a day off from Squinty. I don't want it
2 no hopping. no yelling. hm
2 quiet. exactly what I wanted. I think
2 well. who do I sigh at now?
2 it's very tidy without him
2 I could nap. nobody would wake me. hm
2 so much quiet. where do I put it?
2 more crumbs for me. ok, that helps
2 I didn't know quiet is this quiet
2 alone with my snacks. a dream. mostly
2 nobody to roll my eyes at
2 it's not lonely. it's roomy
2 now who says the loud parts?
2 I'd tell him it's quiet, but he's gone
2 just me and the floor. we get along
2 I have both good sides now
2 he left his noise in my head
2 calm. calm. too calm
2 I'll enjoy this. any minute now
2 so that's how my own thoughts sound
2 well. I still have me
2 the quiet one won. now what?
2 one's a good number. two's better
2 he'll be back. he forgot to say something
@did.waves
1 he's waving! at me!
1 hello, little one!
1 hi hi hi, down there!
1 I'm waving back!
1 look, he waves with everything!
1 hey! how's the basement?
1 yoohoo, downstairs!
1 nice wave! here's mine!
1 I can see you! can you see me?
1 hello from the top floor!
1 greetings, basement!
1 two waves for you!
1 hi, Squinty!
1 wait, I need both arms for this!
1 hello! you look so small!
1 come up! it's nice!
1 a wave! that made my day
1 I love it when he does that
1 he started it!
1 hello, hello, little roommate!
1 I'll wave until he stops!
1 miss you, too! probably!
1 that's Clawd for: I like you
2 hi. put your arm down now
2 he never gets tired of that
2 hello down there. calm down
2 I saw it. nice wave
2 one wave back. that's my limit
2 he's waving again. fine. wave
2 yes. I exist. hello
2 there. are we good?
2 he looks so small. good
2 hello, noisy one
2 wave received
2 my arm's tired already
2 if I wave back, he does it again. ok
2 hi. stay down there. it's warm
2 somebody's happy
2 this is my wave. it's a small one
2 he means well
2 look at him. all arms
2 hello. yes. still me up here
2 alright. one more. that's it
2 waving is just slow hugging
2 and a nod. that's extra
2 good. he's still there
@did.sleep
1 shhh, he's sleeping
1 he fell asleep! again!
1 shhh! nobody hop!
1 good night, Squinty!
1 look, he's so flat when he sleeps
1 I could wake him. I won't. I could
1 he's dreaming about cheese, I bet
1 who sings him a lullaby? me?
1 nap down there! everybody whisper!
1 he sleeps like a loaf
1 I'll guard his dreams from up here
1 aww. he's smiling. or chewing
1 he's off duty. I'm on!
1 psst. is he really asleep?
1 that looks cozy. no! stay awake, me!
1 he won. the sleeping race
1 shh. big quiet. starting now
1 I'll tell him what he missed
1 he naps, I do the adventures. deal
1 another nap? I lost count
1 careful, everybody! sleeping Clawd!
1 good night, little neighbor
1 if he snores, I'll hear it up here
1 he makes it look so easy
2 he's in my bed
2 finally. he's off
2 asleep. even his feet are quiet
2 good. one of us does it right
2 shh. nobody wake the loud one
2 look at him. I taught him that
2 peace downstairs
2 I'm jealous. in a calm way
2 that's my pillow. it's fine
2 when he sleeps, he's almost quiet
2 whoever wakes him gets to keep him
2 he'll be twice as loud later
2 a nap without me. rude
2 good idea. I'm next
2 he did it all by himself. proud
2 good night, noise
2 he ran out of hops
2 this is my favorite version of him
2 nobody ring anything
2 so that's what off looks like
2 he counts in his sleep, you know
2 enjoy it, basement
2 and now, a lot of nothing
2 somebody put a blanket on him
@did.wake
1 he's up! hi!
1 look, somebody's awake!
1 good nap? good nap!
1 welcome back, sleepy!
1 you missed so much! nothing, really!
1 finally! I have so much to tell you!
1 hello, crumpled one!
1 awake! the team's back!
1 he opened one eye! that counts!
1 up, up, up! yes!
1 how was it? any cheese?
1 now we can be loud again!
1 there he is!
1 I waved the whole time! did you see?
1 back from dreamland!
1 hey! you've got sleep on your face!
1 coffee for the little one!
1 tell me your dream! all of it!
1 I guarded you! you're welcome!
1 awake, and he looks tired already
1 good morning! or whatever it is!
1 he woke up! I didn't do it!
1 rise and sit! that's your thing
1 hello again! where were you?
2 and there goes the quiet
2 he's awake. it was nice while it lasted
2 hello, noise
2 back already?
2 hello. you can keep sleeping
2 he's up. hide the crumbs
2 that nap was too short. for me
2 look. he's full of energy. great
2 he'll hop in three, two...
2 good nap? don't answer loudly
2 he woke up all by himself. sadly
2 welcome back. sit
2 I knew it couldn't last
2 awake. I can feel it from here
2 you could've had another hour
2 somebody charged him
2 well. hello again
2 careful, basement. he's up
2 he slept, and I'm still tired. how?
2 one of us is awake enough for two
2 sleep again. please. for me
2 oh good. I was getting lonely. I mean cold
2 hi. you have pillow on you
2 there he is. and there's the smile
@did.dance
1 look at those moves!
1 he's dancing! HE'S DANCING!
1 go, Squinty, go!
1 I want to dance, too!
1 nice feet! all four!
1 that's my move! he stole it!
1 shake it, downstairs!
1 he's got rhythm! somewhere!
1 party downstairs!
1 encore! encore!
1 what a wiggle!
1 I didn't know he could bend like that
1 teach me that one!
1 the basement is shaking!
1 who put coins in him?
1 dance like nobody's watching! I'm watching!
1 his feet are having a great day
1 bravo! again! from the top!
1 he dances like a happy table
1 I can feel it up here!
1 turn! turn! oh, nice turn!
1 next dance is mine!
1 he sits all day and then THIS!
2 that's a lot of legs for one song
2 is he ok?
2 he's got the moves. take them away
2 it's more of a wobble
2 I see. a dance. hm
2 he counts while he dances. I can tell
2 my feet hurt just watching
2 points for trying
2 he looks like popcorn
2 I used to dance. then I sat down
2 good. let it all out
2 wrong beat. right spirit
2 ok, that turn was nice
2 he'll want me to do that next. no
2 the floor down there is very patient
2 watching counts as exercise, right?
2 don't tell him I'm nodding along
2 he's happy. fine. dance
2 it's a dance or a bee. hard to say
2 so many steps and he's still there
2 I give it a six. and a half
2 that's my bed he's dancing on
2 he never runs out. where does he get it?
@did.petted
1 ooh, he's getting pets!
1 pets! down there! not here!
1 hello? there's a head up here, too!
1 he likes that! do me!
1 I'm not jealous! I'm just waving!
1 my head is free, by the way
1 leave some for me!
1 so that's where the pets go!
1 aww! look at his face!
1 he's melting! I've seen it before!
1 one for him, one for me! that's fair!
1 knock knock! pets for upstairs?
1 I'm next in line! I made a line!
1 do I need a ticket for that?
1 he gets pets, I get a view
1 good! he needed that! now me!
1 I'll stand very still. just in case
1 pets are happening without me!
1 that looks soft!
1 remember me? orange? great head?
1 I'll pretend that was for both of us
1 he's purring! I can tell from here!
1 two Clawds, two heads, just saying
1 I can be petted, too! ask anybody!
2 I noticed. I notice everything
2 he gets pets, I get dust
2 my head was right here the whole time
2 fine. I didn't want any. I did
2 it's ok. I'm used to a cold head
2 next time, start upstairs
2 hm. nice for him
2 my head's also round, just so you know
2 I'll wait. I'm good at waiting
2 pets. down there. sigh
2 I'm not looking. I'm looking
2 he wiggles. I'd just melt. think about it
2 one pet for me? a small one?
2 no, no. go on. don't mind me
2 I'd hold still. he never does
2 somebody's getting very spoiled
2 it's fine. I have the better spot
2 well. he's cute. I'll give him that
2 I felt that. from here. almost
2 that's how it starts. then he wants more
2 I have a very pettable back. no pressure
2 I'll remember who went first
2 one hand for him. you have two, right?
@did.find
1 ooh, he found something!
1 treasure! downstairs!
1 show me! hold it up!
1 is it shiny? tell me it's shiny!
1 a find! add it to the pile!
1 what is it? what is it?
1 he always finds the good stuff
1 finders sharers! that's the rule!
1 our collection is growing!
1 I can't see it from here! higher!
1 is it alive?
1 I'd have found it, too! probably!
1 put it with the others!
1 don't eat it! look at it first!
1 he's got something! this is huge!
1 is there a second one for me?
1 what luck! what eyes!
1 we need a museum!
1 good eyes, Squinty!
1 guess what it is! no, tell me!
1 from here it's a dot! a great dot!
1 careful with it! it's history!
1 new treasure! best day!
1 is it older than us?
2 he found something. brace yourself
2 if it's edible, half is mine
2 what is it now?
2 is it soft?
2 put it where I can't trip on it
2 another thing for the pile
2 does it do anything? no? perfect
2 he'll tell me about it for a week
2 good for him. is it cheese?
2 looks like junk. I like it already
2 show me later. when I'm lying down
2 if it's a stone again, look surprised
2 does it have crumbs on it?
2 don't lick it. he'll lick it
2 keep it away from my bed
2 we're rich. in small things
2 well spotted, loud one
2 tell me it's a snack
2 is it ours now? good
2 somebody lost that. we won
2 hm. shiny. I'd sit on it
2 fine, it's pretty. keep it
2 one more and we need a shelf
2 I found something once, too. a nap
@did.event
1 something's happening! something big!
1 whoa! look down there!
1 and I'm up here! of course!
1 big show downstairs!
1 is that normal down there?
1 I want to be there! and here!
1 what IS that?
1 a party downstairs, without me!
1 look! look down there!
1 did I leave something on?
1 everybody all right down there?
1 this is better than a movie!
1 front row! top balcony!
1 I can't look! I'm looking!
1 is Squinty in charge of that? oh no
1 it's getting exciting!
1 I'm gone for one minute!
1 ooh! aah! oh!
1 somebody write this down!
1 the best view's from up here!
1 what a show! and it's free!
1 I'd help! I'm very far away!
1 I hope it's a little dangerous
1 again! tell them to do it again!
2 he's alone for one minute, and this
2 whatever that is, I'm up here
2 it's loud down there. I can see it
2 that's why I came upstairs
2 not my shift
2 I'm sure it's fine. is it fine?
2 good thing I'm not there
2 somebody else can handle that
2 he looks busy. good
2 I'll look again when it's over
2 call me when there's cake
2 this will take some sweeping
2 I'd help, but I'm sitting
2 my bed better survive this
2 there's always something down there
2 hm. dramatic
2 nobody asked me. lovely
2 he wanted adventure. there it is
2 tell me how it ends
2 at least he's not bored
2 whoever did that, clean it up
2 from up here it's almost pretty
2 ok. who's going to tell #me?
";
}
