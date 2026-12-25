// Clawd the desktop pet: what he says when something happens to him (the first lines of each group: clawd_pet_actlines2.cs and
// clawd_pet_lines.cs; the acts: clawd_pet_acts.cs, clawd_pet_body.cs, clawd_pet_home.cs). How a line is written: top of
// clawd_pet_talk.cs. What is true when it is said:
//   pop.back = something filled the whole screen, now there is room again. fall = he fell. fall.far = the owner threw him, a record, {n}
//   pixels. fall.back = on his back, all legs in the air. fall.up = on his feet again. fall.flat = flat on his face, dizzy. trip = he
//   stumbled over nothing and looks at the floor.   hic.hold = cheeks full, he holds his breath. hic.end = the hiccups are gone.
//   mouse = the mouse pointer: he runs after it, jumps on it, drags it away (mine), the owner pulls it back (hey), he gives it back, he
//   leans on it while it rests, and it moves away (rude).   alert = Claude has a question and waits; {x} = the name of that chat in
//   quote marks. ring = a timer has run out, he holds the clock; a click on him stops it. {x} = the name of the timer.
//   find.keep = he puts a treasure in his house. find.many = {n} treasures, every tenth.   build = he makes his house bigger.
//   xgift = December 24 and 25: a present for the owner. xgift.open = he waits because the mouse has not come near it.
//   who.there = the owner clicked on his house. come.here = the owner called him. shelf.show = the owner picked a treasure, he holds it up.
//   read = the owner has been typing for a while, he sits next to it. read.done = the typing has stopped.
static partial class Voice {
  const string EVENTW1 = @"
@pop.back
1 hello, big wide screen!
1 I waited so nicely!
1 and we're open again!
1 surprise! still here!
1 did you miss me? I missed everything!
1 everything's where I left it!
1 hello, everybody! hello, icons!
1[floor] my floor! I have it back!
1 it was so dark down there!
1 I'm full of energy! where do I start?
1 peek! is it safe? yes!
1 front of the house again!
1 ta-da! the small one returns!
1 I stretched down there! I'm ready!
1 all clear! I'm coming out!
1 one Clawd, as good as new!
1 that felt long! was it long?
1 what did I miss? tell me everything!
1 finally! I had so much to say!
1 I'm up! the show goes on!
1 my screen! our screen! ok, your screen!
1 it's little me again!
2 the coast is clear. fine
2 I was resting. now I'm resting here
2 room again. let me sit in it
2[spot] back at my seat. hold the applause
2 back to my normal amount of screen
2 I heard it got quiet. perfect
2 hello again. I saved my energy
2 it was nice down there. it's nice here
2 so the big thing is over. good
2[spot] my seat is cold. thanks
2 I'm back. don't get up
2 did I miss lunch
2 everything is still here. so am I
2 I nearly got used to the dark
2 you needed the whole screen. noted
2 allow me to sit where I sat
2 there. normal again
2 no applause, please. ok, a little
2 I came back for the floor
2 back. with the same face
2 it's me. the quiet part of the screen
2 I'll pretend I was never gone
@fall.ok
1 I landed! on purpose!
1 that was a big step!
1 the floor and I just met!
1 four points for the landing! one per foot!
1 whoa! that was higher than I thought!
1 bounce! and done!
1 my stomach is still coming down!
1 I land like a cat! a square one!
1 knees: good! eyes: good! all here!
1 again! no! once is enough!
1 gravity says hi!
1 I'm fine! the floor's fine too!
1 express elevator, going down!
1 nothing broken! I counted!
1 that was flying with a short ending!
1 did the floor come up or did I come down?
1 safe! like in baseball!
1 I almost grew wings!
1 solid ground, I love you!
1 what a trip! a short one!
1 next time with a parachute!
1 tumble, rumble, standing!
2 down. that was the fast way
2 the floor was where I left it
2 I've landed. nobody clap
2 my knees want a word with me
2 that's one way to get down
2 ok. that woke me up
2 I didn't enjoy that. a bit
2 all feet present. good
2 next time the stairs
2 I meant to sit down anyway
2 gravity. still working
2 soft landing. for a brick
2 I'm down. let's stay down
2 well, that saved some walking
2 a short flight. no snacks
2 part of me is still up there
2 no damage. only feelings
2 the ground is honest. hard, but honest
2 I've had worse landings
2 low is good. low is safe
2 not graceful. but finished
2 thank you, floor
@fall.far
1 {n} pixels! write that on the wall!
1 I flew {n} pixels! like a rocket with legs!
1 a new best! {n}! throw me again!
1 {n}! goodbye, old record!
1 wow! {n} pixels! what an arm you have!
1 did you measure that? {n}!
1 {n} pixels through the air! I waved!
1 best flight ever! {n} pixels!
1 I'm in the record book! {n}!
1 {n}! from there to HERE!
1 nobody ever threw me that far! {n}!
1 {n} pixels and I kept my eyes open!
1 longest throw so far! {n} pixels!
1 yes! {n}! can we beat it?
1 I saw the whole screen go by! {n}!
1 {n} pixels! birds are jealous!
1 call the newspaper! {n} pixels!
1 we did it! {n} pixels! good throw!
1 {n} pixels! my tummy did them all twice!
1 record! record! {n}! record!
1 {n}! I'm the champion of being thrown!
1 {n} pixels! and the landing was free!
2 {n} pixels. congratulations to your arm
2 a record. {n}. I was there. sadly
2 {n}. the farthest I've gone without walking
2 you threw me {n} pixels. we should talk
2 {n} pixels. I counted on the way
2 {n}. new record. please don't break it
2 {n}. that's my travel for this year
2 so that's what {n} pixels feel like. long
2 {n}. a personal best. it wasn't my idea
2 {n} pixels. next time I pack a lunch
2 {n}. farther than ever. good for you
2 {n}. I'd like to walk back, slowly
2 the record is {n}. let it rest. me too
2 {n} pixels. birds do this for free
2 that was far. {n}. I felt each pixel
2 you've got a good arm. {n}. unfortunately
2 {n} pixels and no seat belt
2 I've never been this far from my seat. {n}
2 {n}. the old record was also too much
2 {n}. a long way for a homebody
2 {n} pixels. tell them I was brave
2 {n}. can I have the certificate and a chair
@fall.back
1 my legs are looking for the floor!
1 hey! all my legs are up here!
1 which way is up? not this way!
1 wiggle, wiggle, wiggle!
1 so this is what the sky looks like!
1 flip me! somebody! flip!
1 I'm a table now!
1 don't worry! I've seen turtles do this!
1 one, two, roll! no! one, two...
1 hello, feet! I can see you!
1 hello, ceiling! nice to meet you!
1 I'm swimming! in nothing!
1 my back is very round today!
1 push! pull! anything!
1 I'll get up in a second! two seconds!
1 the world is upside down! again!
1 I'm stuck! in a funny way!
1 running! why am I not moving?
1 who needs floors? me! I do!
1 a tiny nudge would help!
1 I look silly, don't I? don't answer!
1 rocking! like a chair!
2 this is not a nap. it looks like one
2 somebody turn me over. like a pancake
2 I could stay here. I might
2 my feet have never been this useless
2 so. the underside of everything
2 tell nobody what you're seeing
2 I'm a bowl now. put fruit in me
2 legs, do something
2 four legs up, no plan
2 I've had better angles
2 the ceiling needs paint
2 wait. it'll pass. no, it won't
2 turtles know this feeling
2 I'm waving with my feet. come help
2 the floor is on my back. finally
2 not my best side
2 a small push. don't make it a big thing
2 I always wondered what's up there. nothing
2 upside down. like my plans
2 if you laugh, laugh quietly
2 here I am. a beetle with opinions
2 gravity put me here. gravity can help
@fall.up
1 feet! I missed you!
1 and he's back! the crowd stands up!
1 flipped it! like a pro!
1 all better! the world is right again!
1 one good roll and done!
1 hello, floor! this side is better!
1 I did that all by myself!
1 this way up! now I remember!
1 turtle no more!
1 hop! back in business!
1 my feet are on the right end again!
1 dust off! and smile!
1 you can't keep a good Clawd down!
1 got it! it's all in the wiggle!
1 standing! I'm so good at standing!
1 phew! the sky is up again!
1 down, up, what's the difference? a lot!
1 see? no problem!
1 aah! up feels so good!
1 I'm a Clawd again, not a table!
1 that was exercise! good exercise!
1 right side up! as printed on the box!
2 feet. floor. good. in that order
2 up again. no questions
2 I'm standing. let's not talk about before
2 there. the world makes sense
2 it took a while. so does soup
2 I wasn't stuck. I was looking around
2 upright. for now
2 no help needed. I took my time
2 and that's how it's done. slowly
2 my back says thanks
2 I got up. that's my sport
2 the floor is under me again. as it should be
2 the ceiling can go back up
2 back to normal. normal is good
2 one roll a day. that's it
2 well, that was a view
2 I'm tall again. a bit
2 see. I don't need a crane
2 on my feet. please notice
2 dignity: coming back. slowly
2 next time I'll just stay there
2 this side up. somebody should write it on me
@fall.flat
1 pancake landing!
1 my face found the floor first!
1 I'm so flat you could mail me!
1 hello, floor! that was quick!
1 everything is spinning! hi, everything!
1 who pulled the floor up so fast?
1 I saw a lot of little Clawds!
1 ow! but also: wow!
1 flat! like a stamp!
1 I left a print! a perfect me!
1 I hit the ground! the ground won!
1 ok! that one hurt a bit!
1 I need to puff myself up again!
1 my wings didn't open! oh, right!
1 round and round goes the room!
1 belly flop! ten points!
1 the floor is harder than it looks!
1 thump! that was me!
1 are my eyes still on top?
1 I think I'm wider now!
1 next time: feet first! feet first!
1 first I was a star! then a carpet!
2 down. completely
2 I've become a rug
2 that was the whole front of me
2 the floor is closer than I thought
2 I'd get up. the room is still turning
2 flat is also a shape
2 somebody iron me back
2 my landing gear forgot to come out
2 face first. always honest
2 I heard a noise. it was me
2 I'm fine. ask the floor
2 well. that's one way to lie down
2 three rooms. no, two. no, one. good
2 no bounce. noted
2 I met the floor. all of it
2 that was loud for somebody so soft
2 give me a moment to be round again
2 there's a dent. we share it
2 that's what I get for leaving the ground
2 gravity was in a hurry
2 my thoughts are still in the air
2 bring a blanket. I'm already in position
@trip
1 hey! who left a nothing here?
1 that was my secret move!
1 whoa! invisible stone!
1 my left foot started it!
1 I was testing the floor! it works!
1 too many feet! I always say it!
1 and I was doing so well!
1 did you see that? don't tell Squinty!
1 ow! ok! walking again! one, two...
1 the floor grabbed me!
1 I went faster than my legs!
1 oops-a-daisy!
1 there's a bump here! I swear!
1 left, right, left, floor!
1 it's a dance! it's a new dance!
1 I only wanted to see it up close!
1 hm! smooth! so why?
1 four feet and nobody in charge!
1 that pixel! that one there!
1 run first, look later! bad plan!
1 tada! my famous flying walk!
1 I was looking at a really nice corner!
2 a crack. I'm sure there was a crack
2 I'm walking on a floor I don't trust
2 my feet had a meeting. nobody agreed
2 hello, floor. no, don't get up
2 and that's the danger of walking
2 I looked away for one step
2 a pixel stood out. somebody should fix that
2 it was the wind. from below
2 that was a shortcut. downwards
2 and that's my walk for today
2 gravity has a sense of humor
2 I was going too fast. so, at all
2 who puts a floor there
2 one leg went home early
2 I'm not clumsy. I'm spontaneous
2 smooth. I mean the floor
2 forget what you saw. I already have
2 walking. overrated
2 next time I'll take the couch with me
2 I fell over my own mood
2 it's flat. I checked. it's really flat
2 my feet are on a break, it seems
@sneeze.after
1 one more? no! that was all of it!
1 my whole head shook!
1 did I blow anything away?
1 that came from my toes!
1 whew! all clear up here!
1 my eyes went all the way back!
1 one! I bet there's a second one!
1 nobody catch that!
1 I moved backwards! did you see?
1 that was louder than me! nearly!
1 a feather! it must have been a feather!
1 hello again, air!
1 that sneeze had its own weather!
1 a sneeze like a trumpet!
1 I feel lighter!
1 who's thinking of me? somebody is!
1 phew! that one was in there for days!
1 bless everybody!
1 I sneezed myself awake!
1 tissue? tissue! anybody?
1 my ideas are all mixed up now!
1 shake, shake! ok! normal!
2 pardon. that was the dust's fault
2 there goes a good nap
2 I've been holding that since lunch
2 bless me. somebody has to
2 that was more wind than I am
2 no cold. just drama
2 ow. my everything
2 it's out. let's never speak of it
2 loud for a quiet one, I know
2 my eyes are watering. don't read into it
2 the dust and I are not friends
2 I blinked and moved three steps
2 if that was a cold, it's gone now
2 somebody should clean in here. not me
2 one sneeze. that's my workout
2 next one I'll aim away. promise
2 what was I thinking about. gone
2 good. now my head is quiet
2 that felt better than it sounded
2 I'd like a blanket now
2 the screen is clean on that side now
2 sorry. and you're welcome
@hic.hold
1 I puff up! then it goes away!
1 I won't breathe until it stops!
1 shh! I'm scaring it from inside!
1 cheeks full! don't poke them!
1 I'm a balloon now! wait for it!
1 this always works! nearly always!
1 count with me! in my head!
1 one big gulp of air! here goes!
1 hold it... hold it...
1 hiccups hate this trick!
1 I learned this from a frog!
1 stop jumping, tummy!
1 mmmmph!
1 no air in, no hic out!
1 ready? cheeks! go!
1 I'm stronger than a hiccup!
1 my cheeks are full of nothing!
1 trick number one! I only have one!
1 don't make me laugh now!
1 I'm going under! like a diver!
1 and now: nobody move!
1 watch my cheeks!
2 quiet. I'm fighting something
2 one breath. a long one
2 it has to end sometime
2 I'm closing the door on it
2 mouth shut. that's easy for me
2 no more air until it behaves
2 let's see who gives up first
2 this is my concentration face
2 hold on. holding on
2 breathing is off for now
2 if it comes back, I'm moving out
2 big breath. small hope
2 I'm full of air and regret
2 my tummy thinks it's a frog
2 let's all be very still
2 it worked last time. or it got bored
2 don't scare me. that's an old trick
2 I'm a pillow now. a stubborn one
2 hush. science
2 I ate too fast. I'd do it again
2 in. hold. think of stones
2 everybody calm. mostly my belly
@hic.end
1 gone! bye, little jumper!
1 I win! breathing again!
1 ha! beat it with my cheeks!
1 listen! nothing! so good!
1 my tummy says sorry!
1 silence in the belly! hooray!
1 it's over! I was so brave!
1 the trick! it's a real trick!
1 aaah! air! I love air!
1 hiccup free since right now!
1 one, two, three... no hic! yes!
1 gone! and it didn't even say goodbye!
1 quiet tummy, happy Clawd!
1 done hopping! unless I want to!
1 I kind of miss it! no, I don't!
1 cured! by me! doctor me!
1 now I can talk without jumping!
1 my belly is calm like a lake!
1 out of hiccups! all sold out!
1 that's that! next problem, please!
1 I can drink things again!
1 sixty seconds of brave! or six!
2 it's over. let's be still
2 silence. I missed it
2 good. I can eat again
2 done. it got tired before I did
2 no more jumping. as it should be
2 I can hear myself think. about lunch
2 well held, me
2 there. a normal belly
2 it stopped. nobody say hiccup
2 peace. in the middle of me
2 I knew it would give up
2 breathing. in, out, no surprises
2 a quiet Clawd again. you're welcome
2 now I'm tired. all that hopping
2 it's gone. I feel a bit empty
2 not one more. I'm waiting. no. good
2 I outlasted it. that's my whole skill
2 calm. like before. but prouder
2 the frog moved out
2 cheeks down. case closed
2 I'm never eating that fast again. today
2 well. that was more sport than I planned
@mouse.chase
1 you can't hide! I see you right there!
1 run, run, run!
1 I see you! I'm right behind you!
1 faster, feet! it's getting away!
1 it's so quick for something without legs!
1 stop! I only want to be friends!
1 here, arrow, arrow, arrow!
1 left! no, right! no, left!
1 this is my workout!
1 tag! you're it! almost!
1 I'm gaining on it!
1 one more step! ten more steps!
1 it has turbo! I have knees!
1 no fair! you can fly!
1 come back here, pointy!
1 I'm a hunter! a small one!
1 nearly! nearly! nearly!
1 where are you going? me too!
1 the great mouse chase!
1 zoom, zoom, zoom!
1 don't stop! this is fun!
1 I'll follow you to the end of the screen!
2 why do I always do this
2 wait. I'm not built for this
2 walk. can't we walk
2 it ran first. I'm only following
2 this arrow thinks it's funny
2 you move one hand. I move four legs
2 I see you. stand still
2 fine. a little run
2 running. I can't believe it
2 it's going left. of course it's going left
2 don't make me hurry
2 I'm after you. at my speed
2 come back. I have a question
2 I'd catch you if I cared. I care a bit
2 one nap less and I'd have you
2 here I come. puff. here I come
2 whoever is holding you: slower
2 I'm not chasing. I'm going the same way
2 stop wiggling
2 what's the hurry
2 you're small. I'm smaller. come on
2 there. no, there. no, there
@mouse.fast
1 puff! it has no brakes!
1 how does it do that?
1 my legs need new batteries!
1 you win, arrow! today!
1 what a run! did you see my speed?
1 it was this close! really!
1 good race! good race! puff!
1 I'll get you when you stop!
1 wow! I'm full of run now!
1 the arrow never gets tired! cheater!
1 it's shy! that's all!
1 one sip of water and I'm back!
1 I was faster in the middle!
1 next time I'll use a net!
1 it's scared of me! clearly!
1 my tongue wants to lie down!
1 ok! break! then again!
1 you've got a quick hand up there!
1 not bad for a Clawd on foot!
1 I almost touched its tail!
1 that's cardio! hooray!
1 it went everywhere! I went everywhere!
2 it has a hand. I have legs. unfair
2 gone. good riddance. come back
2 I'm breathing for three
2 that was a mistake. a fast one
2 it won't stand still. like some people
2 my legs just quit
2 I've seen enough of that arrow
2 you can have it. I'm done
2 I'll wait here until it gets bored
2 why run. it always comes back
2 I was close. in spirit
2 note to me: don't
2 puff. whose idea was that
2 let somebody else chase it
2 next time I'll ride something
2 it's only an arrow. I keep telling myself
2 my heart is out of shape. so is the rest
2 the chase is over. nobody won. me least
2 I need a chair and an explanation
2 it doesn't even get out of breath
2 all that for a little triangle
2 next time I'll chase a sandwich. it waits
@mouse.got
1 ha! nobody escapes these paws!
1 I touched it! I touched it!
1 it's so smooth!
1 you're it! no takebacks!
1 one paw! that's all I needed!
1 hello, little arrow!
1 jumped it! did you see that jump?
1 caught one! can I keep it?
1 yes! the hunt was a success!
1 it tickles my paw!
1 and they said it can't be done!
1 pounce! perfect!
1 right on top of it!
1 tell the cats! I'm one of them now!
1 arrow: zero! me: one!
1 I've got you surrounded! by me!
1 what do I do with it now?
1 that's the fastest thing I ever caught!
1 don't wiggle! ok, wiggle!
1 silent like a leaf, quick like a Clawd!
1 I'd like a photo of this!
1 a wild arrow! and I tamed it!
2 see. patience
2 one jump. no running. that's how
2 it didn't see me coming
2 mine. for a second
2 you were looking the other way
2 got it. it's lighter than it looks
2 the trick is to look bored
2 I pounced. don't make it a thing
2 a mouse. a real... well, an arrow
2 that's dinner sorted. no? pity
2 I'm quick when it counts
2 caught. now what
2 soft paws, sharp mind
2 hm. smaller than I thought
2 one of us blinked. not me
2 well. look who I've got
2 I sat there for so long. worth it
2 this is the cat in me
2 it's not even scared. rude
2 and now I let it go. I'm generous
2 somewhere a cat is proud
2 hold still. I'm enjoying this
@mouse.miss
1 I got air! a lot of air!
1 where did you go? oh, there!
1 good jump! wrong place!
1 I landed where it was!
1 it saw me! I was so sneaky!
1 again! my aim was sleepy!
1 that was a test pounce!
1 so quick! do it again!
1 I'll pretend that was a dance!
1 whoops! floor!
1 next time I'll look first, then jump!
1 it knew! how did it know?
1 you have good reflexes up there!
1 missed by a whole me!
1 my shadow scared it!
1 hey, stay where I jump!
1 ok! one more time! slower!
1 I caught a bit of dust! it counts!
1 I pounced on nothing! I win nothing!
1 cats make it look so easy!
1 almost had it! don't laugh!
1 argh! slippery little thing!
2 it left. I'd have left too
2 I was early. or late. one of them
2 and that's why I don't hunt
2 the floor caught me instead
2 I saw that going better
2 nothing. like my plan
2 jumping at arrows. look at me
2 it knows my tricks. both of them
2 gravity got in the way
2 you did that on purpose
2 one jump a day. that was it
2 I only wanted to scare it
2 the next one will sit still. surely
2 my eyes were faster than my legs
2 it's fine. I wasn't hungry for arrow
2 I'll get the next one. there's only one
2 wrong place, right idea
2 that looked silly. I felt it
2 the arrow and I agree: no
2 I'm too old for pouncing. and too lazy
2 a good jump, wasted
2 so close. so, so not close
@mouse.mine
1 finders keepers!
1 I've got the arrow! follow me!
1 this belongs in my collection!
1 heave ho! come along!
1 you can't have it! not yet!
1 look! I'm the boss of the mouse!
1 it's heavier than it looks!
1 I'll show it my favorite corner!
1 time for a walk, arrow!
1 hands off! I'm driving!
1 mouse thief! that's me!
1 hee hee! got your arrow!
1 just a small trip! you'll get it back!
1 I pull, it comes! amazing!
1 where do we go? this way!
1 a little robbery! a friendly one!
1 you weren't using it! were you?
1 my turn with the mouse!
1 it wants to see the other side!
1 I always wanted one of these!
1 come on, pointy, let's go home!
1 one arrow, to go, please!
2 this way. don't pull
2 I'm taking this. complain later
2 it followed me. I'm dragging it, but still
2 you've had it long enough
2 tax. on arrows
2 I need something pointy
2 it was in my way. now it isn't
2 don't look at me like that. I'm busy
2 a break for your hand. you're welcome
2 quiet. nobody saw this
2 I'm only cleaning up
2 it's mine until I'm tired
2 I'll put it somewhere. good luck
2 you can ask for it. politely
2 this arrow is coming with me. no questions
2 heavy. but I want it
2 a small theft. very small
2 one does need hobbies
2 I found it lying around. in your hand
2 drag, drag, drag. what a life
2 you rest your hand. I'll steer
2 relax. I know where I'm going
@mouse.hey
1 whoa! you pulled so hard!
1 wait! I wasn't finished!
1 aw! it was just getting good!
1 ok! tug of war! you win!
1 you're so much bigger! not fair!
1 hey! my new toy!
1 but we were going somewhere!
1 fine! you had it first!
1 it slipped right out of my paws!
1 give it ba... oh, right! it's yours!
1 next time I'll hold it with both!
1 you only had to ask!
1 robbed! by the owner!
1 my paws are empty again!
1 one more minute? no? ok!
1 that's some grip you've got!
1 you missed it, didn't you?
1 it waved at me! it didn't want to go!
1 hmph! I'll get another one! oh, there's only one!
1 ok! but it liked me better!
1 sneaky hand! very sneaky!
1 I'll be back for it!
2 and it's gone. I had plans for it
2 no manners, that hand
2 you could have said please
2 all right. no need to yank
2 I was being careful with it
2 take it. it's a boring arrow
2 we were just getting to know each other
2 that was my good arm
2 so strong. for clicking, I suppose
2 I'll remember that pull
2 you win. you have the whole hand
2 I was nearly home with it
2 careful. there was a Clawd on that
2 next time I'll tie it to something
2 possessive. noted
2 fine. go click something
2 it chose you. I saw it
2 I'd pull back, but I'd lose
2 rough. I was gentle
2 there goes my only tool
2 well, I had it for a while
2 one day you'll beg me to hold it
@mouse.back
1 here you go! as good as new!
1 special delivery: one arrow!
1 I parked it for you!
1 there! I took good care of it!
1 that's enough mouse for me!
1 back to work, little arrow!
1 thanks for lending it to me!
1 I'm done! it's a bit dizzy!
1 you're free, little arrow! fly!
1 it told me all about you! good things!
1 see? I'm an honest thief!
1 here! I only borrowed it a bit!
1 you can have your turn now!
1 it wants to go home! here!
1 same arrow! I didn't swap it!
1 I moved it! you're welcome!
1 your mouse, sir! no scratches!
1 I always give things back! mostly!
1 ok, it's heavy! you carry it!
1 bye, arrow! come visit!
1 that was the best walk ever!
1 I taught it to heel! watch!
2 it's all yours. bit used
2 there. I've seen everything it can do
2 take it back. it doesn't cook
2 I'm bored of it. congratulations
2 it's heavy. you deal with it
2 returned. no late fee, I hope
2 keep an eye on it. I nearly kept it
2 here. it missed you. it didn't say so
2 I've decided you need it more
2 thank you for your patience
2 that's as far as I pull things
2 it's exactly where I left it. which is here
2 no damage. some wear
2 I'd carry it back, but no
2 you can go on clicking
2 my arms are done. so is the robbery
2 it was a loan. this is the giving back part
2 one arrow, lightly dragged
2 you look lost without it
2 there. the thief needs a nap now
2 I only wanted it until I had it
2 I let it go. that's what grown-ups do
@mouse.lean
1 look how cool I am!
1 this arrow is taken!
1 best leaning spot on the screen!
1 don't mind me! just being cool!
1 it holds me! what a strong arrow!
1 so! how's it going?
1 hm! pretty good post!
1 I'm not lazy! I'm leaning!
1 me and the mouse: old friends!
1 please don't need it right now!
1 somebody left a wall here! thanks!
1 lean left, look cool, done!
1 it's the arrow that needs me, really!
1 I whistle in my head now!
1 just me and my arrow!
1 thank you for parking it here!
1 nice mouse! good mouse! stay!
1 if you move it, I fall! no pressure!
1 this is how cowboys wait!
1 a rest stop! perfect!
1 my elbow loves this thing!
1 I could lean here for hours!
2 a wall with a view
2 good arrow. quiet. reliable
2 nobody needs this right now. good
2 I'm not tired. I'm architecture
2 half standing, half sleeping. ideal
2 leave it there. forever, please
2 it's doing the standing for both of us
2 this is what it's for. I'm sure
2 I like an arrow that stays put
2 standing is fine if you have help
2 cool, I know
2 I've leaned on worse
2 if anyone asks, I'm working
2 it points up. I point nowhere
2 thank you for holding still
2 my back was looking for this
2 you can take your time. really
2 I'd nod, but I'd slip
2 finally. furniture
2 the best use of a mouse. ask me
2 careful. one move and I'm on the floor
2 two things are not moving. I like us
@mouse.rude
1 hey! that was my wall!
1 whoa! whoa! ok, standing!
1 my cool! it's gone!
1 you could have yelled timber!
1 I almost fell on my good side!
1 where's my post? come back, post!
1 and I looked so cool before!
1 ok, who moved the furniture?
1 a warning would be nice! beep beep!
1 it just left! in the middle of a lean!
1 good thing I have quick feet!
1 you made me dance!
1 ahh! air! I'm leaning on air!
1 I trusted that arrow!
1 oh, you need it? oh, ok!
1 that woke me up!
1 trick arrow! trick arrow!
1 my elbow is still there!
1 wobble! wobble! I'm good!
1 don't tell anyone I squeaked!
1 that's how you lose a friend, arrow!
1 so much for looking cool!
2 that was load-bearing
2 my whole day was resting on that
2 I see. so it's like that
2 thank you for the exercise
2 wonderful. now I'm standing
2 no warning. no respect
2 the furniture here is unreliable
2 well, I'm awake
2 I had just found the right angle
2 and they call ME lazy
2 of course. now you need it
2 you owe me a wall
2 I lean, you click. that was the deal
2 next time I lean on something honest
2 I nearly had to catch myself. nearly
2 not cool. and I was so cool
2 it's gone. so is my posture
2 that lean had a future
2 careful with other people's walls
2 so nobody can stand here in peace
2 I've been moved. not in the nice way
2 and that's how trust ends
@ask.open
1 here, look!
1 opening it for you!
1 right this way!
1 it's waiting for you
1 it needs your answer!
1 one Claude, coming up!
1 ta-da, your Claude!
1 go on, tell it!
1 quick, quick, it's your turn
1 Claude wants to hear from you
2 there, it's open
2 it asked for you
2 your move
2 your turn now
2 it only needs a word
2 I'll hold the door
2 go on, it's waiting
2 at your service
2 I opened it for you
2 say yes, or say no
@alert.any
1 #me! over here! Claude is asking something!
1 Claude stopped! it needs your answer!
1 knock knock! a question from Claude!
1 Claude wants to know something! come look!
1 big news! Claude needs you!
1 psst, #me! Claude is stuck without you!
1 attention, please! Claude is waiting!
1 Claude raised its hand! your turn!
1 a question just came in! from Claude!
1 #me! your Claude is calling!
1 only you can help! Claude is waiting!
1 hello! Claude has something to ask you!
1 Claude needs a word from you!
1 come quick! well, normal quick! Claude needs you!
1 your answer, please! Claude is holding its breath!
1 I'm jumping because Claude needs you!
1 Claude said pause! now it's your turn!
1 message for #me! from Claude!
1 Claude can't decide this one alone!
1 hey, boss! Claude has a question!
1 #me! Claude is looking at you!
1 Claude rang the bell! that's you!
2 #me. a question. from Claude
2 Claude is waiting. I'm only the messenger
2 somebody should answer Claude. somebody is you
2 I got up for this. Claude needs you
2 Claude stopped working. it wants to ask you
2 one answer, please. for Claude
2 sorry to bother you. Claude has a question
2 it's Claude. it's for you
2 Claude can't go on until you've looked
2 Claude is sitting there like me. waiting
2 your turn. Claude is done thinking for now
2 this is me being loud. Claude needs you
2 a small thing. Claude can't do it alone
2 Claude knocked. I opened. it's for you
2 please answer Claude so I can sit down
2 Claude is looking for you. I said I'd tell you
2 a polite question is waiting. it's Claude's
2 #me. Claude. a question. go
2 Claude would like a word. with you, not me
2 you. Claude. now. please
2 look at Claude for a second. then we all rest
2 Claude asked. I don't know the answer. you do
@alert.name
1 {x} stopped! it needs you!
1 {x} is calling you!
1 #me! {x} wants an answer!
1 knock knock! it's {x}!
1 your turn in {x}!
1 {x} is stuck without you!
1 hey! {x} has a question!
1 quick! look at {x}!
1 {x} can't go on alone!
1 a question from {x}!
1 message from {x}!
1 {x} raised its hand!
1 hello! {x} is waiting!
1 only you can help {x}!
1 {x} needs a word from you!
1 psst! {x} is asking for you!
1 big question in {x}!
1 {x} wants you! yes, you!
1 time to look at {x}!
1 go, go! {x} is waiting!
1 {x} said pause! your turn!
1 {x} is looking for you!
2 {x}. it's asking for you
2 {x} stopped. it wants an answer
2 your turn in {x}
2 {x} can't go on without you
2 {x} has a question
2 it's {x}. it needs you
2 somebody should look at {x}. you
2 #me. {x}. when you can
2 {x} is sitting there, waiting
2 {x} needs one word from you
2 a question. from {x}
2 I got up for this: {x} needs you
2 {x} would like a moment
2 look at {x}. then we can both sit
2 {x} is stuck. nicely, but stuck
2 {x} and you should talk
2 one answer for {x}, please
2 {x} called. I picked up
2 go and see {x}. I'll wait
2 {x}. that one. it's waiting
2 it's about {x}. I'm the messenger
2 {x} asked. you know the answer
@alert.still.any
1 hello again! Claude still needs you!
1 Claude is still there! still waiting!
1 psst! Claude's question is still open!
1 #me? Claude asked something! remember?
1 still waiting! Claude, I mean! me too!
1 tap tap! Claude needs that answer!
1 one little answer! for Claude! please!
1 Claude hasn't moved an inch!
1 knock knock, again! it's still Claude!
1 your turn! still your turn! Claude waits!
1 same message as before! Claude!
1 Claude is being so patient! look!
1 don't leave Claude hanging!
1 a small reminder! a loud one! Claude!
1 it's me again! it's about Claude again!
1 Claude would love an answer!
1 shall I wave more? Claude is waiting!
1 hey! Claude's question didn't go away!
1 all of Claude's work is waiting for you!
1 Claude is still looking at you!
1 last call! well, no! Claude is waiting!
1 your Claude still has a question!
2 Claude again. still the same question
2 still waiting. Claude. not me. me too
2 it's about Claude. again
2 Claude is patient. I'm less patient
2 Claude could use that answer now
2 I told you already. Claude needs you
2 one answer for Claude and we all sit down
2 Claude is still sitting there. like a statue
2 reminder. Claude. question. you
2 you haven't answered Claude. I'm not judging
2 hello. me. Claude. the usual
2 Claude's question is getting cold
2 please. Claude needs one word
2 Claude and I are both looking at you
2 it's still open. Claude's question
2 I could answer Claude. it wouldn't be good
2 Claude won't nag. that's my job
2 still your turn. no rush. a little rush
2 somebody is waiting for you. it's Claude
2 I was sitting so well. Claude still needs you
2 it won't go away by itself. Claude's question
2 Claude is where you left it. waiting
@alert.still.name
1 hello again! {x} needs you!
1 {x}! still open!
1 psst! {x} is still there!
1 {x} is so patient! look!
1 still your turn in {x}!
1 one little answer for {x}!
1 {x} again! it really needs you!
1 still a question in {x}!
1 tap tap! {x}!
1 {x} hasn't moved! it's waiting!
1 me again! {x} again!
1 {x} would love an answer!
1 don't leave {x} hanging!
1 #me? {x}? remember?
1 knock knock! still {x}!
1 {x} is looking at you!
1 hey! {x} is still asking!
1 a loud reminder: {x}!
1 {x} can't go on without you!
1 your answer, please! for {x}!
1 {x} needs one word from you!
1 {x}! any answer will do!
2 {x}. still. yes
2 again: {x} needs you
2 {x} hasn't moved
2 {x} is getting cold
2 it's about {x}. again
2 {x} is patient. I'm less patient
2 one answer for {x} and I'll sit down
2 {x} and I are both waiting
2 reminder. {x}. you
2 you haven't answered {x}. I noticed
2 still open: {x}
2 {x} is waiting for one word
2 me again. {x} again
2 look at {x}. please. for me
2 {x} is still sitting there
2 your turn in {x}. still
2 {x} won't go away. neither will I
2 nothing new. {x} is waiting
2 {x}. that's all I came to say
2 {x} needs you. I'm still being nice
2 somebody forgot {x}. not me
2 {x} is where you left it. waiting
@ring.any
1 ring ring! your time is up!
1 the clock is going crazy! stop it!
1 beep beep beep! that's your timer!
1 it's time! the timer says so!
1 three, two, one, zero! done!
1 wake up, everybody! the timer!
1 your timer! it's so loud! I love it!
1 hear that? that's your timer!
1 the minutes are all gone!
1 ding! whatever it was, the time is up!
1 riiiing! I'm holding it! it's shaking!
1 you asked for a bell! here's the bell!
1 hello! timer! hello!
1 the timer! come and turn it off!
1 no more minutes! I looked!
1 brrring! this clock means you!
1 time's up, time's up, time's up!
1 I'm shaking with the clock! hurry!
1 your countdown is done!
1 the timer reached the end! what a finish!
1 poke me and it stops!
1 it rang! I didn't touch it!
2 it's ringing. it's not me. it's your timer
2 your time is up. I only hold the clock
2 the timer. please. it's so loud
2 something is done. ask your timer
2 this clock has no manners
2 you set it. I suffer
2 ring. ring. ring. please
2 time. it's time. that's all it says
2 your timer is finished. I nearly am too
2 a loud little thing. it's for you
2 stop the clock and I'll be nice all day
2 the minutes ran out. they always do
2 poke me and it's quiet. do it
2 it rings because you told it to
2 hello. this noise is yours
2 it's over. whatever it was. go
2 no more waiting. here's the noise
2 my arm is shaking. come quick
2 bell. loud. you. now
2 the timer is at zero. so is my patience
2 that's the sound of zero
2 I had such a quiet minute before this
@ring.name
1 your {x} timer is ringing!
1 {x}! {x}! {x}!
1 it's time for {x}!
1 ring ring! it's about {x}!
1 the {x} timer is done! come on!
1 beep beep! {x}!
1 hello! {x}! time!
1 the clock says {x}!
1 hey, #me! {x}!
1 zero minutes left for {x}!
1 you wanted to know about {x}! now!
1 {x}! that's what this noise is!
1 riiing! {x}! riiing!
1 the countdown for {x} is over!
1 time for {x}! go, go!
1 this bell is for {x}!
1 I'm holding the {x} clock! it's loud!
1 {x}! the clock is shaking!
1 {x}! I didn't forget it!
1 wake up! {x} time!
1 {x}! the clock says it's time!
1 brrring! {x}! brrring!
1 {x} is done! the clock never lies!
2 {x}. now. says the clock
2 this noise means {x}
2 it's {x} time. sadly for my nerves
2 the {x} timer. please make it stop
2 {x}. you asked me to be loud
2 ring. {x}. ring
2 your time for {x} is up
2 hello. {x}. goodbye, silence
2 the clock says {x}. I say: quiet
2 {x} is over. or it starts. you know which
2 I'm only the bell. it's about {x}
2 {x}. don't say I didn't tell you
2 zero. {x}. go
2 you and {x} have an appointment
2 that was the last minute of {x}
2 {x}. there. now switch it off
2 time for {x}. and then for silence
2 somebody wanted {x}. here's the bell
2 {x}. I'd go now
2 this clock knows one word: {x}
2 the minutes for {x} ran out
2 bell. {x}. thank you
2 poke me and {x} stops ringing
@find.keep
1 into the house it goes!
1 now it has a home!
1 it fits perfectly! nearly!
1 my house is getting so pretty!
1 there! next to the other good things!
1 I'll visit it every day!
1 sleep well, treasure!
1 it's safe now! I'm the guard!
1 mine! and a little bit yours!
1 the shelf is happy!
1 oh, it looks great in there!
1 what a day! one more treasure!
1 don't tell the pirates!
1 in you go! wipe your feet!
1 this makes my house a museum!
1 every good thing needs a place!
1 a little to the left! perfect!
1 found it, carried it, kept it!
1 you live here now! with me!
1 I love it when things have a spot!
1 treasure room: open!
1 door open, treasure in, door shut!
2 home. both of us
2 that's its place now. forever
2 in. nobody touches it
2 now it's furniture
2 I carried it. it owes me
2 one more thing that's mine
2 it's quiet in there. it'll like it
2 my house is small. my taste isn't
2 safe. I can sleep again
2 I don't collect things. they just stay
2 it fits. barely. like me
2 there. it looks expensive
2 it's not clutter. it's mine
2 I'll look at it before I sleep
2 that corner needed something
2 good. now the house is worth more
2 no visitors. ok, one. you
2 put away. I'm so grown-up
2 it matches nothing. I love it
2 found. kept. nap
2 it has a roof now. lucky thing
2 welcome. house rule: quiet
@find.many
1 {n}! I'm richer than a pirate!
1 number {n}! a round one!
1 {n} treasures! I know them all by name!
1 wow! {n}! I need a bigger house!
1 that's {n}! where does the screen keep them?
1 look at me! collector of {n} things!
1 {n}! I should open a museum!
1 treasure number {n}! drum roll!
1 {n}! my eyes find everything!
1 I counted twice! {n}!
1 {n} treasures and no map!
1 it's {n} now! tell the newspaper!
1 {n}! dragons are jealous!
1 the {n} club! members: me!
1 {n}! next stop: even more!
1 if I stack them, that's a tower of {n}!
1 number {n}! that deserves a cake!
1 {n}! good thing I can count that far!
1 {n} treasures! not one for sale!
1 hooray for number {n}!
1 {n}! I'm basically a king!
1 {n} good things in one small house!
2 {n}. I'm not messy. I'm a collector
2 that's {n}. all of them important
2 {n} treasures. dusting day will be long
2 number {n}. I'll stop. no, I won't
2 {n}. somebody should insure me
2 {n} things I didn't need. now I do
2 that makes {n}. it started with one
2 {n}. the house is getting heavier. like me
2 I own {n} things and one blanket
2 {n}. nobody asks where I put them
2 {n} treasures. I could retire
2 a round number. {n}. I like round
2 {n}. if I trip, it's because of these
2 my {n} favorite things. in one place
2 {n}. a normal amount
2 {n} and counting. slowly
2 I've got {n} reasons to stay home
2 {n}. some people have hobbies. I have this
2 {n}. a burglar would need a truck
2 look at all that. {n}. I did that
2 {n}. you may look. don't breathe on them
2 number {n}. it gets the good spot
@build.start
1 hammer: yes! nails: yes! plan: almost!
1 this house is about to grow!
1 step one: hit something!
1 I'm the architect! and the hammer guy!
1 my house wants to be a castle!
1 roll up your sleeves, me!
1 it's going to be so big! a bit big!
1 today I build! tomorrow I live in it!
1 stand back! builder at work!
1 more room! more windows! more everything!
1 I drew the plan on my paw!
1 watch this! it's going to get noisy!
1 who needs an architect? I have eyes!
1 this old house deserves a surprise!
1 nails, boards, courage! go!
1 a bigger house for bigger ideas!
1 let's make it fancy!
1 I've been dreaming about this wall!
1 ready, house? this won't hurt!
1 hammer time!
1 building is like cooking, but louder!
1 first I tap, then I bang, then I bow!
2 the house is too small. or I'm too much
2 let's make it cozier. with a hammer
2 I've thought about this for a whole minute
2 somebody has to do it. there's only me
2 a bit more house. a bit more nap
2 I've got wood and an opinion
2 I'll measure once and hope
2 I want a second corner to sit in
2 noise first, coziness later
2 hard work. I'll do it once
2 the wall looked at me funny
2 more house, same me
2 I'm adding room. for snacks, mostly
2 this will be crooked. and mine
2 if it falls down, it's modern art
2 hold my cocoa. I'm building
2 a house should fit like a blanket
2 no plan survives the hammer
2 this is my idea of a big day
2 quiet, please. I'm about to be loud
2 no house is ever finished. let's start
2 I could move. or I could hammer
@build.thumb
1 yow! wrong target!
1 ow ow ow ow!
1 the nail moved!
1 my paw! my poor paw!
1 AAH! ok! still building!
1 I hit something soft! me!
1 bad hammer! bad!
1 nail: zero! paw: one!
1 ouchie!
1 I'm fine! it's only my favorite paw!
1 youch! who's aiming?
1 ow! I felt that in my eyes!
1 that's not where the nail is!
1 ow! hold the nail, not the paw!
1 hot! hot! hot paw!
1 that's going to be a big thumb!
1 the hammer is stronger than me!
1 oops! ow! oops!
1 ow! look! stars!
1 I need a bandage and a new plan!
1 it's ok! I have another one!
1 ow! that one had feelings!
1 aim: bad! power: very good!
2 ow. the good paw
2 and that's why I don't work
2 the hammer bit me
2 ow. right. that's not the nail
2 I saw it coming and did it anyway
2 pain. with rhythm
2 grr. who invented hammers
2 ow. I needed that one
2 wonderful. flat paw
2 that was me. that was definitely me
2 I'll hold the nail with my eyes next time
2 it's fine. I'll use the other one
2 hammer, one. me, nothing
2 ow. now it's warm
2 nail, in. paw, out. not the other way
2 ow. I said a very quiet word
2 that'll hurt tomorrow. and now
2 somebody blow on it. no? fine
2 I hit it. just not the nail
2 ow. even the house flinched
2 one day I'll hire somebody
2 that's enough building for this paw
2 next time I build with pillows
@plant.good
1 it smiled! plants can smile!
1 grow, grow, grow!
1 I think it grew! just now!
1 it drinks faster than me!
1 look at those leaves!
1 hello, plant! you look green today!
1 I talk to it! it listens so well!
1 someday I'll climb it!
1 cheers, plant!
1 I'm a gardener! a real one!
1 water for you, hugs for you!
1 it was thirsty! I could tell!
1 it leans toward me! it likes me!
1 sun, water, me! that's all it needs!
1 I named every leaf!
1 soon we'll need a bigger pot!
1 there you go! slurp!
1 my plant is the best plant!
1 did you see it wiggle? I did!
1 it's growing and I helped!
1 one day it'll carry cookies! I hope!
1 it grew again! it's nearly my size!
2 drink. you've earned it
2 it never complains. I could learn from that
2 good leaves. calm leaves
2 we're both growing. in different directions
2 it stands there all day. my kind of plant
2 quiet, green, thirsty. a good roommate
2 I gave it water. it gave me a look
2 no rush. grow when you like
2 one of us has to be healthy
2 it's doing well. we both sit still a lot
2 it doesn't say thanks. it just gets taller
2 there. that's dinner for you
2 we don't talk much. it works
2 I raised that. from almost nothing
2 green suits you
2 it lives on light. I tried that. no
2 water. done. we both rest now
2 it's bigger than my plans
2 I like it. don't tell the plant
2 half of gardening is standing here
2 it grew while I slept. good teamwork
2 stay green, little one
@xgift.make
1 look what I've got for you!
1 #me! #me! I have something!
1 I've been working on this in secret!
1 ho ho ho! that's me!
1 a present! with a bow! for you!
1 I wrapped it myself! with my arms!
1 stay there! don't peek! ok, peek!
1 it's heavy! it's full of nice!
1 this one's for the best human I know!
1 careful! present coming through!
1 I couldn't wait! here I come!
1 Santa asked me to help! he did!
1 guess what! guess! no, wait, look!
1 a surprise! try to look surprised!
1 one present, made by paw!
1 I thought about you and then I made this!
1 knock knock! present here!
1 I hid it for so long! like three hours!
1 I'm so excited I could wrap myself!
1 beep beep! gift truck!
1 #me, close your eyes! no! open!
1 it took all my tape! all of it!
2 wait there. I'm bringing something
2 don't get excited. ok, a bit excited
2 it's for you. I made it when nobody looked
2 I was in a giving mood. it's rare
2 something small. from someone small
2 I've got a box. it has your name on it
2 a present. I didn't eat it. that's love
2 here comes something nice. and me
2 I worked on this. me. worked
2 it's wrapped. mostly
2 Santa is busy. you get me
2 for once I'm carrying something that isn't lunch
2 you've been good. I checked. sort of
2 it's heavy. feelings weigh a lot
2 make room. a gift is coming
2 I don't do this for everybody. there's only you
2 one present. no returns
2 careful with it. I was
2 I thought you might like this
2 this took me three naps
2 you didn't ask. that's how presents work
2 a box. a bow. a small Clawd under it
@xgift.for
1 here! from me to you!
1 yours! all yours!
1 ta-da! for #me!
1 this one has your name on it!
1 merry everything!
1 it's for you! not for me! I checked!
1 put it under your tree! or open it now!
1 special! for a special human!
1 there! I'm so proud of it!
1 with love! from the small one!
1 you deserve it! every ribbon!
1 big hug included!
1 don't thank me! ok, thank me!
1 for you, for you, for you!
1 I hope you like it! I love it!
1 a gift! from my heart and my house!
1 for being so nice to us!
1 to #me, love, Clawd!
1 look! a bow! just for you!
1 special price: nothing!
1 go on! it won't bite!
1 to you! with extra tape!
1 here! it's been waiting for you!
2 yours. don't lose it
2 there. it's for you. I'm not crying
2 from me. you know who
2 for all the petting. and the poking
2 a thank you. in box form
2 for you. I kept the receipt. kidding
2 to the big one from the small one
2 here. I mean it
2 it's not much. but it's wrapped
2 for the hand that pets me
2 happy holidays. quietly
2 yours. and you didn't even behave
2 because it's that time of year
2 open it or just look at it. both fine
2 for putting up with us
2 take it. before I get shy
2 with warm regards. from my blanket
2 it's yours. I'll miss it
2 this is me being nice. remember it
2 a small box for a big friend
2 no strings. one ribbon. yours
2 there. now we're even
2 merry quiet to you
@xgift.open
1 go on! touch it!
1 you have to open it! that's the fun part!
1 it's waiting! I'm waiting! we're waiting!
1 bring the mouse over here!
1 don't you want to know what's inside?
1 I'll count to three! then I open it!
1 pull the ribbon! please please!
1 I can't stand the waiting!
1 it won't open itself! will it?
1 come on! just a little peek!
1 the bow is the door!
1 I know what it is! I won't tell! hurry!
1 are you shy? it's only a present!
1 my paws are itching! can I?
1 hello? present? hello?
1 I'm not looking! I'm looking!
1 one touch and it opens!
1 you do the lid, I do the yay!
1 psst! the present is over here!
1 should I shake it for you?
1 the present can't wait either!
1 come closer with the arrow! closer!
1 it's better on the inside!
2 it's right there. you can't miss it
2 take your time. I only waited all year
2 I could open it. I know how. I closed it
2 bring the mouse. it opens
2 it's a present. people usually open those
2 no hurry. the box is patient. I'm not
2 you're thinking. it's a box. open it
2 don't be polite. open it
2 shall I? I have paws
2 you look at it, it looks at you
2 one small touch. that's all it wants
2 I'd hate to spoil it. it's... no
2 should I turn around while you open it
2 the ribbon comes off. I tested it
2 hello. present. you
2 go on. I wrapped it so you could unwrap it
2 closed presents make me nervous
2 if you don't, I will. gladly
2 there's something in it. I remember that much
2 you first. it's yours
2 I'll count to ten. slowly. ten
2 the paper isn't the present. common mistake
2 I can wait. I'm famous for it
@xgift.wish
1 happy holidays, #me!
1 you're the best human! that's why!
1 that's from my own collection!
1 every present needs a hug! here's mine!
1 do you like it? say yes!
1 I picked the best one!
1 thank you for having us!
1 warm paws and cookies for everybody!
1 may your days be full of snacks!
1 I wish you a thousand good days!
1 that's for being you!
1 happy everything, #me!
1 it looks even better out here!
1 now you have a treasure too!
1 it was mine! now it's ours!
1[christmas] Christmas! it's really here!
1[christmas] best day of the year! and you're here!
1[christmas] jingle, jingle! merry Christmas!
1[christmas] I waited a whole year for this!
1[december,!christmas] Christmas is so close I can smell it!
1[december,!christmas] I couldn't wait for Christmas!
1[december,!christmas] an early one! because I'm impatient!
2 happy holidays. from the quiet one
2 that was mine. now it's yours. you're welcome
2 I picked it because it looked like you
2 put it somewhere warm
2 may your cocoa stay hot
2 I wish you naps. many of them
2 thank you for the warm screen
2 that's my whole speech. happy holidays
2 be well. eat something nice
2 you're all right, you know
2 I hope you like it. it's the one I had
2 peace, quiet and a second dessert
2 there. my best one. no, second best
2 I dusted it for you
2 it's small, but it traveled far
2[christmas] it's Christmas. I'm allowed to be soft
2[christmas] Christmas. the warm kind
2[christmas] today I share. mark the date
2[christmas] merry Christmas. that's all. no, one hug
2[december,!christmas] it's not Christmas yet. act surprised later
2[december,!christmas] a bit early. so am I, for once
2[december,!christmas] Christmas takes too long. here
@snowman.start
1 hello, snow! I have plans for you!
1 he needs a name! but first a belly!
1 roll, roll, roll! here we go!
1 I'm going to build the best one ever!
1 a snowman! taller than Squinty!
1 first the big ball! then the smaller one!
1 warm paws ready! cold snow ready!
1 one friend, made of snow! coming right up!
1 he'll stand right here! perfect spot!
1 this snow is the good kind! sticky!
1 who wants a frozen friend? me!
1 I know how it goes: big, medium, head!
1 let's wake up a snowman!
1 gather, snow! gather!
1 I'll give him my best smile!
1 time to get my paws cold!
1 one snowman, coming up!
1 my biggest work of art! so far!
1 he'll need eyes! I know a lot about eyes!
1 don't watch! ok, watch!
1 a snowman is a friend you can roll!
1 step one: snow! step two: more snow!
2 I'll roll. you watch. fair
2 somebody to sit next to. he won't talk
2 a snowman. finally a calm roommate
2 I'm about to touch snow. on purpose
2 it's work. but then he just stands there. ideal
2 he'll be round. like all good people
2 get up, snow. you've got a job
2 three rounds, two eyes, no opinions
2 I need someone who's colder than me
2 this one will be a good listener
2 big ball first. big sigh first
2 I'm making company. with a shelf life
2 roll it, lift it, regret it
2 he'll get my seat when I'm asleep
2 snow doesn't build itself. I asked
2 a cold job for a warm heart
2 nobody tell him about spring
2 gloves would be smart. no gloves
2 a snowman is just a nap that stands up
2 let's build somebody who never leaves. until March
2 one friend, freshly rolled
2 I'll make him short. we'll get along
@snowman.end
1 look at him! he's looking at you!
1 he's so handsome! I made him!
1 welcome to the screen, Frost!
1 don't melt! that's an order!
1 best snowman in the world! the small world!
1 he's smiling! I'm smiling! everybody smile!
1 meet my new best cold friend!
1 I'd hug him, but brr! I'll hug him!
1 he's done! he's really done!
1 stay right there! good snowman!
1 I think he blinked!
1 can he live with us?
1 he came out even better than me!
1 if he waves, don't scream!
1 Frost, this is #me! #me, Frost!
1 it's alive! no! but almost!
1 somebody give him a cookie!
1 that's what two cold paws can do!
1 he doesn't say much! I'll do the talking!
1 say cheese, Frost!
1 I hope he likes it here!
1 tomorrow I'll make him a brother!
2 look at him. no worries at all
2 hello, Frost. you've got the good spot
2 finished. one of us can rest. it's him
2 he has a nice, quiet face
2 he stands still better than me. almost
2 a friend who never interrupts
2 I gave him my smile. I wasn't using it
2 well built. a bit chilly
2 he's already bored. I like him
2 don't turn the heating on
2 round, calm and cold. role model
2 we've known each other a minute. feels longer
2 he won't eat my snacks. perfect guest
2 that's the most work I've done standing
2 if he moves, I'm leaving
2 good. now somebody make me some cocoa
2 stay as long as the weather lets you
2 he looks at me like he knows
2 my paws are frozen. he's worth it
2 he's my best work. there isn't much
2 now there are more of us. quiet ones
2 I won't get attached. ok, too late
@climb.rest
1 one paw, other paw, rest!
1 goats do this for fun! me too!
1 just a quick look around!
1 my arms are awake now!
1 half a window is still a lot of window!
1 hello, floor! you're so small!
1 phew! windows are steep!
1 the screen looks so big from here!
1 a breather! climbers do that!
1 keep going, paws! we're nearly heroes!
1 who needs stairs?
1 don't worry! I've got a good grip!
1 the air is thinner up here! I think!
1 I left my fear down there!
1 one more push! after this one breath!
1 this window is taller than it looked!
1 whoa! don't blow, wind!
1 look, no hands! no! hands! hands!
1 the top! I can almost smell it!
1 hang on! I am hanging on!
1 this is what paws are made for!
1 if I sneeze now, bye bye!
2 I could've stayed down. remember that
2 resting. on a wall. as one does
2 the view isn't worth it. yet
2 nobody told me it keeps going up
2 hold on. literally
2 halfway. to what. why
2 my arms have questions
2 who put the top so far away
2 I'll live here now. on the side
2 if I let go, that's a choice
2 gravity and I are negotiating
2 a window. why not a door
2 there's a draft up here
2 one breath. then another complaint
2 I'm not stuck. I'm enjoying it. slowly
2 next time I'll take the rope
2 flies do this without sweating
2 it looked smaller from below
2 don't rush me. I'm vertical
2 up. why is it always up
2 my next hobby will be on the floor
2 I'm a picture now. on a wall
@rope.up
1 hook, fly! be good!
1 I throw, it catches, I climb! easy!
1 like a pirate! a small one!
1 swing it! swing it! and throw!
1 up we go, the fun way!
1 my rope! my best friend today!
1 stand back! rope coming through!
1 watch this throw!
1 ladders are for painters!
1 I learned knots for this!
1 aim high! higher!
1 one good throw and I'm king up there!
1 here, rope, rope! up you go!
1 next floor: that window!
1 tied it myself! with a double bow!
1 yo ho! climbing time!
1 hook, line and Clawd!
1 I go up like a spider!
1 a little rope, a lot of courage!
1 please hold, please hold, please hold!
1 adventure! with a hook on it!
1 let's see what's on top!
2 I'd take the elevator. there isn't one
2 one throw. if it holds, I climb. sigh
2 a rope. because somebody forgot the stairs
2 up there it's warm. I'm told
2 hook. window. hope
2 I don't trust it. I'll use it anyway
2 this looked easier in my head
2 hold my weight. don't comment on it
2 I'm only doing this for the view. and the nap
2 fine. let's go up
2 rope, do your thing
2 my arms have been warned
2 one good knot. I hope it's good
2 next time I'll live up there
2 it's a long way for short arms
2 somebody pull. nobody? fine
2 pirates had crews for this
2 climbing. voluntarily. write it down
2 if it slips, I meant to sit down
2 one eye shut. now I can aim
2 so. the hard way
2 here goes my calm day
@who.there
1 you knocked! I came! hi!
1 was that you? hello, you!
1 the door! it's for me! it's always for me!
1 hi! sorry about the mess!
1 a visitor! a big one!
1 yes? who? oh! it's you!
1 knock knock! no, wait, you say that!
1 nobody ever knocks! this is great!
1 I'm home! and now I'm out!
1 one second! ok! here!
1 you found my house!
1 hello! do you want to see my kitchen?
1 I heard a bang! was it a nice bang?
1 good thing I was awake!
1 welcome, welcome! small door, big hello!
1 did you bring anything?
1 what's up? me! I'm up!
1 you have a very loud finger!
1 is it pizza? no! even better! you!
1 hi there! how are you? I'm good!
1 house inspection? it's all perfect!
1 I ran to the door! it's not far!
2 the door is fine. it survived
2 yes. it's me. who else
2 I was in the good corner. what is it
2 you knocked. nobody does that softly
2 if it's about the noise, it wasn't me
2 hello. the house isn't for sale
2 I'm up. I'm up. mostly
2 what. oh. you. hello
2 one knock would've been enough
2 I was just about to nap. now I'm here
2 nobody home. no, wait. me
2 if you're selling something, I'm poor
2 it's a small house. it still took a while
2 is it food? no? ok, hello
2 no need to knock twice
2 my roof heard you too
2 good timing. I'd run out of silence
2 hi. mind the step. there's no step
2 I opened. that's my good deed
2 knocking like that. on a house this size
2 yes. I live here. don't tell the mailman
2 I was busy doing nothing. go on
@come.here
1 I'm here! what do we do?
1 called and delivered!
1 whoosh! did you see that? so fast!
1 you need me! I knew it!
1 present! like in school!
1 hi hi hi! what is it?
1 I was on my way already!
1 your favorite Clawd has arrived!
1 right next to your mouse! hi!
1 somebody said my name!
1 what's the plan? tell me the plan!
1 I ran! did you see me run?
1 I came running! feel my heart!
1 yes, captain!
1 I'm all yours! for a bit!
1 tell me, tell me, tell me!
1 is it time to play?
1 I was hoping you'd call me!
1 here, boss! what needs doing?
1 you rang? I ran!
1 look how close I am now!
1 where's the adventure?
1 one Clawd, right on time!
2 here. I ran. remember that
2 you called. I was sitting
2 this better be snacks
2 I'm here. out of breath, but here
2 reporting. tiredly
2 you wanted me. that's nice. why
2 I came. don't make it a habit
2 yes. I can hear you. everybody can
2 here I stand. what now
2 I'm faster when there's food
2 ok. I'm close. talk to me
2 is this about the cookie
2 at your service. for five minutes
2 I hurried. you can't tell, but I did
2 present. mostly
2 somebody needed a quiet one?
2 I was far. now I'm not
2 what's so urgent. me? oh
2 my seat is getting cold. so, what is it
2 look. me. here. as requested
2 so. who's in trouble
2 you whistle, I sigh, I come
@shelf.show
1 ta-da! from my own collection!
1 oh, that one! I love that one!
1 found it all by myself!
1 look! it's still shiny!
1 you have good taste!
1 careful! it's very rare! there's one!
1 this one has a story! a long one!
1 here it is! in all its glory!
1 my treasure! our treasure!
1 isn't it beautiful? say yes!
1 straight from the shelf!
1 want to see it closer? here!
1 I dust this one every day!
1 and now, the star of my collection!
1 you picked my favorite! they're all my favorite!
1 remember this one? I do!
1 one of a kind! like me!
1 I'd never sell it! ok, never!
1 higher! can you see it now?
1 I know exactly where I found it!
1 museum tour! this way!
1 look with your eyes, not your mouse!
2 that one. good eye
2 it's old. so is my love for it
2 here. look. don't breathe on it
2 you like it. I can tell. put it back
2 I found it when nobody was looking
2 this is the quiet star of the shelf
2 it does nothing. very well
2 not for sale. don't ask
2 I look at it when I can't sleep
2 ah. a classic
2 this one came home with me
2 worth a fortune. to me
2 it has a scratch. we don't talk about it
2 you want to see it. I want to keep it
2 there are others. this is the good one
2 here. admire it quietly
2 I remember that day. I was hungry
2 holding it up. my arms want credit
2 yes, it's real. I think
2 it gets dusted once a year. lucky thing
2 some people have photos. I have this
2 enough looking. it's shy
@read.start
1 tap tap tap! I heard typing!
1 so many letters! can I look?
1 the keys are busy! I came to see!
1 I love it when you type!
1 what are we writing today?
1 don't stop! I'm just sitting here!
1 new words! fresh ones!
1 I followed the sound of the keys!
1 type something with a crab in it!
1 is it a story? is there a hero?
1 your letters are running! I'll watch them!
1 front row for the typing!
1 ooh, sentences!
1 I'll be your audience!
1 may I sit next to your words?
1 hello, words! hello, #me!
1 keep going! I want to know how it ends!
1 I'm here to cheer for the letters!
1 I'll look for typos! I'm good at it!
1 typing! my favorite kind of rain!
1 I can read! watch me read!
1 you type! I turn my eyes left and right!
2 you type. I'll sit. good team
2 I heard keys. I thought it was rain
2 don't look at me. look at your words
2 so that's where the noise comes from
2 I'll read over your shoulder. quietly
2 type slower. I'm enjoying it
2 words, words, words. go on
2 I only came for the clicking sound
2 one long sentence after another. cozy
2 you have something to say. I have time
2 I won't say a thing. starting now
2 this is like a campfire. with keys
2 is there a part about dinner
2 pretend I'm a paperweight
2 I'm here for moral support. and the warmth
2 don't hurry the last word
2 typing is better than a lullaby
2 write it nicely. I'm reading
2 carry on. I'm just a small reader
2 I'll sit here and nod at your sentences
2 a good page is warm on both sides
2 you write. I'll be the quiet part
@read.fast
1 whoa! the keys can't keep up!
1 you're typing like a rainstorm!
1 so fast! are you racing somebody?
1 my eyes are running after the letters!
1 ten fingers! I count fifty!
1 that keyboard is getting a workout!
1 zoom! there goes a whole sentence!
1 wow! you type faster than I talk!
1 I blinked and missed a line!
1 speed typing! and the crowd goes wild!
1 the letters are out of breath!
1 is there a prize for this?
1 hold on tight, keyboard!
1 your fingers are dancing!
1 fastest typing in the world! I'm sure!
1 go, fingers, go!
1 wait for me! I'm still on the first word!
1 it sounds like popcorn!
1 that's not typing! that's drumming!
1 so many words per second!
1 I'm getting dizzy just reading!
1 slow down! the commas are falling off!
2 that's faster than I think
2 the keyboard needs a break. so do I
2 I can't read that fast. I won't try
2 somebody had coffee
2 you'll wear the letters off
2 it sounds like hail in there
2 breathe. then the next sentence
2 the words won't run away, you know
2 my eyes gave up two lines ago
2 that's a lot of fingers
2 impressive. loud, but impressive
2 even the space bar is sweating
2 I'll read the short version later
2 you type like I eat
2 poor keys. brave keys
2 if I had fingers, they'd be jealous
2 a storm of letters. I'll stay low
2 you must be very sure about this
2 fast. is it an angry letter
2 I've never been that quick. at anything
2 wake me at the period
2 one day those keys will ask for a raise
@read.done
1 the end! I loved it!
1 wow! look at all those words!
1 can I sign it too?
1 the keys are resting now! good keys!
1 and then? tell me what comes then!
1 I liked the middle best!
1 quiet! the typing stopped!
1 good job, fingers!
1 did you mention me? a little?
1 that's a wrap! is it?
1 no typos! I think! I can't spell!
1 more! more! no? ok!
1 you wrote that! all by yourself!
1 I'd read the next one too!
1 now you press the big key, right?
1 applause for the writer!
1 I understood almost everything! half!
1 is it finished or are you thinking?
1 great ending! was that the ending?
1 your keyboard says phew!
1 thank you for letting me watch!
1 that was better than a movie!
2 and quiet again. nice ending
2 good words. I knew some of them
2 you stopped. I was just getting comfortable
2 well written. I assume
2 I'd change nothing. I didn't follow it
2 silence. the best punctuation
2 a solid piece of typing
2 I read along. my lips didn't move
2 no dragons. but good
2 the keys are cooling down
2 thinking now? I'll think with you
2 that was nice. like rain that stopped
2 you can send it. or frame it
2 I've read worse. mostly my own
2 not one word about soup. pity
2 finished? I'll go back to my spot
2 it needed a snack scene
2 your hands look like they need a cookie
2 it had everything. except a nap
2 I stayed for the whole thing. that's praise
2 so. that's said
2 I'll remember the short words
";
}
