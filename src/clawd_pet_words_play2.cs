// Clawd the desktop pet: what he says in the ten stories with a ride (clawd_pet_ridestory1.cs, _ridestory2.cs, _ridestory3.cs). When:
//   heli.toy = he holds a little toy helicopter. heli.big = he clapped twice and it is as big as a real one. heli.captain = he sits in it,
//     headphones on, the engine is still off. heli.oops = it got a paw's height off the floor and dropped. heli.up = high up. heli.cough =
//     the engine stopped, he thumped it, it runs again. heli.again = much too fast for a landing, up again for another try. heli.pieces =
//     it fell to pieces, the toy lay in the middle and is in his paw again. heli.done = landed well, he pats it.
//   hotair.wind = one paw up, he knows where the wind comes from. hotair.fire = the burner went off right over his head. hotair.heavy = the
//     balloon hops but does not go up, sandbags hang on it. hotair.up = quiet, he leans over the rim. hotair.leak = it got a hole, whizzed
//     about, he fell out. hotair.gone = it flew off without him. hotair.cloth = he crawled out from under the cloth, it is a ball in his paw.
//   hero.here = cape and mask. hero.flop = flat on his front after the first jump. hero.up = he stands in the air. hero.saved = a flower fell
//     from the sky, he caught it and set it down. hero.wall = the cape blew over his eyes, he flew into the edge of the screen. hero.empty =
//     the power ran out up there. hero.cape = he stepped on his own cape. hero.over = no cape any more, he whistles, he knows nothing.
//   jet.manual = he has turned the manual every way. jet.count = he says it while he hops three times: three beats! jet.whoa = the wild
//     start is over, he hangs in the air. jet.art = he looks at the heart or the star he drew with smoke, jet.me = he drew himself. jet.soot =
//     his face is black. jet.straps = the pack flew on without him. jet.hot = he burned his paw on it.
//   dart.fold = he starts to fold a huge sheet. dart.slip = the plane slid off without him, he sits on the floor. dart.fly = on it, in the
//     air. dart.nose = it stands on its nose in the floor. dart.leaf = it came down from side to side. dart.done = a good landing.
//   carpet.shy = it slid away from under his foot, twice. carpet.word = he orders it to fly, nothing happens. carpet.please = that is the
//     word. carpet.fly = in the air. carpet.thrown = it threw him off. carpet.sorry = it is sorry, he strokes it. carpet.roll = it rolled
//     itself up with him inside, only his eyes look out, carpet.rolled = and let him spin out. carpet.bye = it bowed, he bowed.
//   soap.small = a bubble like a pea burst on his nose. soap.big = he stands in a big one, soap.fly = and flies in it. soap.pop = it burst
//     up there. soap.hit = the mouse poked it. soap.sneeze = he sneezed inside. soap.dizzy = it bounced, he tumbled about in it.
//   pigeon.call = he whistled, nobody came. pigeon.fare = he offers a crumb, the pigeon looks away. pigeon.fly = on its back.
//     pigeon.dive = it saw a crumb and went straight down with him. pigeon.walk = he is too heavy, it walks. pigeon.bye = thank you.
//   hopper.pump = the bouncy ball is half full. hopper.slip = he slid off it, sits on the floor. hopper.go = the first bounces. hopper.bonk =
//     his head hit the top of the screen. hopper.circus = he ran on top of it, jumped off. hopper.air = he lets the air out.
//   mole.map = the map has an X. mole.wrong = he looks out of the heap, wrong place. mole.bone, mole.boot, mole.gem = what he found.
//     mole.worm = a worm sat under his helmet and crawls off. mole.flat = he patted the heap flat, nothing to see.
//   new = before something he has never done: his list of things to try has rolled out far over the floor, he has found the next one.
//   newend = he has done it and just made a green tick on the list. {firsts} = how many such things he has done, this one counted.
static partial class Voice {
  const string PLAYW2 = @"
@x.heli.toy
1 brrrrm! this is captain Clawd!
1 it's small, but it has big dreams!
1 chop chop chop chop!
1 where to, tiny helicopter?
1 I do all the sounds myself!
1 every pilot starts somewhere!
1 attention, desktop! low flying helicopter!
1 look! it has a real little propeller!
1 loop! dive! and one more loop!
1 my other car is a helicopter!
1 the passengers are imaginary but happy!
1 this one never needs gas!
1 it would look better with me in it!
2 it's not a toy. it's a very small helicopter
2 whup whup whup. that's the propeller
2 I'm not playing. I'm testing it
2 the best kind of flying. my feet are down here
2 one size too small. for me, I mean
2 I'd fit in there if I skipped lunch
2 quiet engine. it's my mouth
2 cleared for takeoff. from my paw
2 the doors don't open. I checked
2 smooth flight so far
2 I had one like this when I was small. smaller
2 somewhere in there sits a tiny me
2 this helicopter has never been late
@x.heli.big
1 it GREW! did you see that?!
1 two claps and it's REAL!
1 that is now a very big helicopter!
1 I should clap at more things!
1 whoa! it ate its vegetables!
1 now THAT'S my size!
1 who needs a pilot's license?!
1 big! shiny! MINE!
1 clapping works! I knew it!
1 it even has a real seat now!
1 somebody pinch me! gently!
1 dreams DO come true! after two claps!
1 I'm getting in! no question!
2 I only clapped
2 well. that won't go back in my pocket
2 that got out of hand
2 now I have to fly it. it's only polite
2 I'm never clapping near my cookies again
2 so everything I own could be bigger. hm
2 great. where do I park this
2 you saw it too, right
2 it was cheaper when it was small
2 okay, stay calm. it's bigger than you
2 so that's what the clapping is for
2 nice. real windows and everything
2 my paws did that. I need a moment
@x.heli.captain
1 this is your captain speaking!
1 fasten your seat belts! all one of them!
1 headphones on! I look SO professional!
1 all the buttons! ALL of them are mine!
1 Clawd to tower! there's no tower? even better!
1 ladies and gentlemen, please hold on!
1 today we fly over there and maybe back!
1 I've trained for this! for a whole minute!
1 which one is the up button?
1 captain Clawd, ready for the sky!
1 snacks will be served! to me!
1 no smoking! I hope the engine heard that!
1 mirrors? check! hero? check!
2 this is your captain. he has questions
2 one of these buttons must be up
2 the headphones are the best part. so quiet
2 we'll be flying at a sensible height
2 in case of trouble, scream
2 the captain asks everyone not to look
2 all passengers are me. we're complete
2 please return your fears to the upright position
2 check, check, and whatever this one does. check
2 estimated arrival, eventually
2 I've read half the instructions
2 there's no in-flight meal. I'm leaving
2 welcome aboard. this was not my idea
@x.heli.oops
1 that was just the test hop!
1 the floor came back very quickly!
1 oof! still counts as flying!
1 too little gas! more gas!
1 it's shy! give it a second!
1 my bones! do I have bones?!
1 okay! wrong button!
1 that's one small hop for a helicopter!
1 I only wanted to scare the floor!
1 who put gravity in here?!
1 up means UP, helicopter!
1 short flight! nice landing, though!
1 I felt that one in my toes!
2 we have arrived. at the same place
2 thank you for flying one inch
2 shortest trip of my life
2 my stomach stayed up there
2 that was almost sky
2 let's say that was planned
2 ouch. that was my sitting side
2 it changed its mind
2 so that's how high we're allowed
2 we've landed. everybody survived. all one of me
2 okay. once more, with feeling
2 the helicopter needs a pep talk
2 up, it said. for a second it was right
@x.heli.up
1 the whole desktop fits under my feet!
1 look at me! no hands! okay, one hand!
1 the floor looks so far away! it IS far away!
1 wheeee! I mean, professional flying noises!
1 flying is just falling, but the good way!
1 everything's so small! except me!
1 captain Clawd owns the sky!
1 hey, icons! look up!
1 higher than any hop I ever hopped!
1 this beats walking by a LOT!
1 I should've done this years ago!
1 nobody honk! I'm turning!
1 best seat on the whole screen!
2 that's a long way to my snacks
2 it's loud, but the view is nice
2 I can see my nap spot from here
2 nobody can tickle me up here
2 so far, no crash. writing that down
2 it shakes. or that's me
2 I'm not steering. we have an agreement
2 more air up here. nobody's using it
2 smooth. suspiciously smooth
2 I'd wave, but I need both paws
2 this is what a good chair should do
2 not bad for a machine I clapped at
2 if I drop something, I'm sorry in advance
@x.heli.cough
1 one good thump and she purrs again!
1 that's how professionals fix things!
1 phew! it only had to cough!
1 did you hear that silence?! horrible!
1 don't EVER do that again!
1 three thumps! I counted them!
1 my heart stopped with it!
1 it runs! I'm a genius with fists!
1 engines need love! and a little violence!
1 we almost took the short way down!
1 nobody panic! I did it for everybody!
1 it listens to my paw!
1 bless you, helicopter!
2 it's back. my stomach isn't
2 that's called maintenance
2 for a second there it was very quiet
2 we fell a little. let's not talk about it
2 it just needed to be understood. and hit
2 I aged a year up here
2 good engine. please keep doing that
2 I saw the floor coming. it waved
2 fixed. don't ask me what I fixed
2 so that's what the dashboard is for
2 a cough. it should drink some tea
2 it only stopped to see if I was awake
2 I was about to write my will
@x.heli.again
1 too fast! way too fast! once more!
1 I meant to do that! next round!
1 the landing spot moved! I swear!
1 pull up! pull up! I'm pulling!
1 lap two! hold on, everybody!
1 hello floor! goodbye floor!
1 almost! almost doesn't count!
1 nope! that floor came up way too fast!
1 a good pilot knows when to try again!
1 that was a fly-by! for the fans!
1 one more circle! it's prettier that way!
1 the floor was too close! rude!
1 second try! the first one was free!
2 no. nope. again
2 that was the rehearsal
2 let's pretend we were just looking
2 landing is harder than it sounds
2 I blinked and there was a floor
2 around again. it's scenic
2 a little less fast would be nice
2 I wasn't ready. neither was the floor
2 second attempt. nobody watch
2 I'd like to land slower than that
2 so close. dangerously close
2 up again. it's safer up there
2 I'll come back when I'm calmer
@x.heli.pieces
1 it's little again! aw!
1 okay! back to pocket size!
1 the big one had a small one inside!
1 one kick! ONE kick! wow!
1 nobody tell the insurance!
1 sorry, little one! you were very brave!
1 it fell apart! but not my toy!
1 landing, crash, kick, toy! what a day!
1 still my favorite! even this size!
1 helicopters are like onions! who knew!
1 everything broke except the best part!
1 phew! this one still has its propeller!
1 maybe I'll fly it by paw again!
2 well. now it fits in my pocket again
2 so it was a toy all along
2 I kicked it once. gently. mostly
2 I walked away from that. so did it
2 all that metal, and this was inside
2 it shrinks when you kick it. noted
2 bad landing. good souvenir
2 we don't talk about the big one
2 there you are. let's stay small
2 some parts are missing. most of them
2 one of us needs a rest. both of us
2 it isn't hurt. it's just little again
2 next time I'm taking the bus
@x.heli.done
1 soft as a feather! did you see?
1 good helicopter! GOOD helicopter!
1 thank you for flying with captain Clawd!
1 all in one piece! both of us!
1 parked! perfectly!
1 my legs still think they're flying!
1 what a machine! what a pilot!
1 the floor! I missed you!
1 best landing of my whole career!
1 you earned a nap, big guy!
1 no scratches! well, no new ones!
1 I'd fly with me again!
1 mission complete! the mission was flying!
2 we've landed. I may let go now
2 good job. you did most of it
2 solid ground. my favorite kind
2 everything still wobbles. or I do
2 please take your belongings and your fears
2 nobody clapped. they usually clap
2 we're down, and on purpose this time
2 that's enough sky for one day
2 thank you, helicopter. don't tell anyone I screamed
2 it parks better than I do
2 five stars. bring a pillow
2 I like you better with the engine off
2 I'd do it again. in a year
@x.hotair.wind
1 it's blowing THAT way! perfect!
1 wind! free wind! nobody's using it!
1 my paw says it's balloon weather!
1 leaves are flying! I should too!
1 the wind asked if I'm coming!
1 good wind! it smells like adventure!
1 it goes from here to over there! me too!
1 one paw up, and I know everything!
1 feel that? that's my ride!
1 hold on to your hats! it's windy!
1 this wind has plans! so do I!
1 today the weather is on MY side!
1 a breeze like that needs a balloon!
2 a light breeze, going my way. how kind
2 the wind does all the work. I like it already
2 if leaves can do it, so can I
2 my paw is cold. so there's wind
2 it's going over there. I might join it
2 travel without walking. finally
2 no engine, no pedals. just weather
2 this wind has room for one more
2 warm paw side, cold paw side. that way
2 I could float. I'm built like a cushion
2 I'd rather be carried. always
2 the sky is moving. let's not waste it
2 smells like rain. no, that's me
@x.hotair.fire
1 WHOA! hot! hot up there!
1 is my hair on fire? do I HAVE hair?
1 so THAT'S what the string does!
1 it breathes FIRE!
1 there's a dragon up there!
1 third time's the charm! and the flame!
1 hello, warm! goodbye, sleepy!
1 this balloon has a temper!
1 okay! hot air! it's working!
1 I pulled it a little! it pulled back a LOT!
1 warm! very warm! TOO warm!
1 next time I'll duck first!
1 the string is not a toy! got it!
2 ah. there it is
2 my head is medium rare
2 it could have said something first
2 now I'm awake. and warm
2 so it does work. good to know. ow
2 I smell toast. it's me
2 that was closer than I like my fire
2 this would be great for marshmallows
2 well, the heating's on
2 one gentle pull, they said
2 I pulled a string and met the sun
2 I'm fine. a little crispy
2 it was sleeping. now it isn't
@x.hotair.heavy
1 too heavy! it's not me! it's the bags!
1 up! up! oh. down!
1 come on, balloon! put your back into it!
1 something is holding us! two somethings!
1 it hops! balloons shouldn't hop!
1 those sandbags are cheating!
1 we need to lose some weight! not me!
1 almost flying! almost!
1 sand can't fly! that's the problem!
1 I had ONE breakfast! okay, two!
1 out with the sand! sorry, sand!
1 who packs SAND for a trip?!
1 the balloon wants to! the bags don't!
2 it's the sandbags. it's definitely the sandbags
2 I skipped one cookie for this
2 we're too heavy. nobody look at me
2 up, says the balloon. no, says the sand
2 so much sand and not one beach
2 it lifts me like I lift weights
2 something has to go. I vote sand
2 up a bit, down a bit. like my plans
2 one of us is overpacked
2 I'm not heavy. I'm well packed
2 we hop. it's not what I paid for
2 goodbye, sand. it was you or lunch
2 the floor doesn't want to let go of me
@x.hotair.up
1 so quiet up here! HELLO!
1 the whole desktop, and I'm on top of it!
1 no motor! just me and the breeze!
1 I can spit from here! I won't!
1 look how small the taskbar is!
1 floating! like a very brave cloud!
1 I'm taller than all the windows!
1 slow is nice too! don't tell anyone!
1 everybody down there looks so busy!
1 if I had a flag, I'd wave it!
1 the view! THE VIEW!
1 I could count every pixel from here!
1 sky captain Clawd! at your service!
2 quiet. finally. this is my kind of fast
2 the only noise up here is me chewing
2 this is how I'd like to do everything
2 a chair in the sky. somebody understood me
2 from here you all look very busy
2 no hurry. the wind isn't in a hurry either
2 it's like a nap with a view
2 I should live in a basket
2 nobody can hand me any work up here
2 I'm drifting. professionally
2 clouds have a good life. I see it now
2 time for something warm to drink
2 don't lean too far. that's my whole plan
@x.hotair.leak
1 there was a HOLE in it!
1 round and round and round and DOWN!
1 I was a balloon for a second there!
1 pffffft! that's the last thing I heard!
1 who poked it?! nobody? hmm!
1 that was the fast way home!
1 it flew like crazy! so did I!
1 what goes up comes down in circles!
1 my balloon ran out of balloon!
1 the sky dropped me! rude!
1 next time I'll check for holes!
1 I landed! the balloon is still deciding!
1 three seconds of rocket! for free!
2 I heard a hiss. I hoped it was a snake
2 that balloon had a hole. now it is one
2 so that's what air sounds like when it leaves
2 I'm never eating before a flight again
2 it went everywhere except where I wanted
2 the trip was lovely until the hole
2 everything spins. is it me or the room
2 I saw the whole screen. nine times
2 well, we got down
2 one small hole, one big opinion
2 a slow leak would have been nicer
2 it let go of me first. I noticed
2 calm ride, they said. very calm
@x.hotair.gone
1 hey! HEY! you forgot me!
1 come back! that's my balloon!
1 it left without its captain!
1 without me it's too light! oops!
1 it's free now! fly, balloon!
1 there goes my ride! and it's not even sad!
1 I only got out for a second!
1 wait for meeee! no? okay!
1 it was a good balloon! too good!
1 my cocoa is still up there!
1 next time I'll tie a knot!
1 have fun! send pictures!
1 it's going on vacation without me!
2 oh. it was me who kept it down
2 and there it goes. they always do
2 I should have tied it to something
2 so I was the heavy part
2 it didn't even look back
2 my cup is still in there
2 goodbye. you were a good chair
2 it's happier up there. I'm happier down here
2 that's the last time I step out first
2 I wonder where it wants to go
2 somebody will find a balloon today
2 well. I hope it likes the ceiling
2 I'd chase it, but it's up
@x.hotair.cloth
1 who turned off the lights?! oh, hi!
1 phew! daylight! I missed you!
1 I was a ghost! did I scare you?
1 caught me like a butterfly!
1 all that balloon, and it fits in one paw!
1 I won! balloon zero, Clawd one!
1 it hugged me! a bit too much!
1 big blanket! very big blanket!
1 it landed on me! it does that when it's tired!
1 I found the exit all by myself!
1 folding is for people with time!
1 now that's one big napkin!
1 it was dark in there! I wasn't scared! much!
2 it was warm in there. I almost stayed
2 finally, a blanket my size. and then some
2 I thought it was bedtime
2 it fell asleep on me
2 so this is what laundry feels like
2 I crumple better than I fold
2 good trip. soft ending
2 I met nobody in there. nice
2 there. a balloon to go
2 I liked it better as a balloon
2 now I know how a sandwich feels
2 light again. it's a bit much
2 I could sew a hundred socks out of this
@x.hero.here
1 fear not, desktop! I'm HERE!
1 somebody call for a HERO?
1 super Clawd! at your service!
1 the cape makes me faster! it's science!
1 evil, beware! also dust!
1 by day a pet! right now, THIS!
1 this mask hides everything! who am I?
1 no villain is safe! are there villains?
1 justice has short legs!
1 the desktop is in good paws now!
1 I felt danger! or hunger! let's go!
1 ta-daaa! new me!
1 who's this mysterious stranger?!
2 yes, it's a cape. no more questions
2 somebody has to do it. sadly it's me
2 the desktop needed a hero. it got a cozy one
2 I'm here to help. until dinner
2 nobody knows who I am. nice, for once
2 hero for a minute. then a nap
2 it's not a blanket. today it's a cape
2 crime doesn't sleep. I do. let's hurry
2 this outfit has no pockets
2 I'm the hero you get, not the one you ordered
2 mysterious, isn't it. that's the mask
2 my superpower is being warm
2 villains, please go home. I'm tired
@x.hero.flop
1 the floor attacked me!
1 I'm checking the floor for clues!
1 testing gravity! it works!
1 ouch! heroes don't say ouch! oof!
1 that was the pre-flight!
1 all heroes have days like this!
1 I flew! for a very short time!
1 stealth mode! very low!
1 my belly landed first! brave belly!
1 don't worry! the floor broke my fall!
1 I'm not down! I'm lying in wait!
1 wind was against me! there's no wind!
1 every legend starts on its face!
2 I meant to lie down
2 the floor needed saving. I'm hugging it
2 I can fly. just not up
2 let me stay here a second
2 gravity, my old enemy
2 heroic. from a certain angle
2 this is my secret hideout. the floor
2 that went better in my head
2 the cape did nothing. nothing
2 nobody look. heroes need privacy
2 I've landed. now for the takeoff
2 soft floor. I could get used to this
2 and that's why heroes wear masks
@x.hero.up
1 yes, I'm floating! take your time!
1 look! no ground! no problem!
1 up here, being amazing!
1 this is my good side! they all are!
1 gravity? never met it!
1 hold still, sky! I'm posing!
1 is it a bird? NO! it's better!
1 all is calm! because of me!
1 I could stay up here ALL day!
1 from here I see every danger! none? good!
1 wind in my cape! sky under my feet!
1 the desktop is safe! you're welcome!
1 standing! on NOTHING!
2 I'm standing on air. don't tell the air
2 all quiet below. my work is done
2 from here I can see who needs a nap
2 heroically doing nothing. my specialty
2 it's drafty up here. nobody mentions that
2 somebody take the picture. my belly's in
2 floating is mostly not thinking about it
2 no crime in sight. good. I'm busy
2 I could get used to not walking
2 one paw on my hip. that's how it's done
2 the cape knows what it's doing. I don't
2 I'm watching over you all. mostly over snacks
2 up is easy. ask me later about down
@x.hero.saved
1 saved! not one petal lost!
1 I caught it! IN THE AIR!
1 fear not, tiny flower! you're safe!
1 it fell from the sky! I was there!
1 all in a day's work! a flower's day!
1 no thanks needed! okay, a little!
1 somebody dropped you! somebody caught you!
1 pot? fine! flower? fine! hero? FINE!
1 this is why I wear the cape!
1 you can stop shaking, flower!
1 look! it's smiling at me!
1 every petal still on! I counted!
1 falling flowers, call Clawd!
2 there. down gently. no harm done
2 it was falling. I had a free paw
2 you're safe now. drink something
2 a flower fell. I cared more than I expected
2 I didn't save the world. I saved this one
2 careful next time. windowsills are tricky
2 nice to meet you. sorry about the height
2 it says thank you. I speak flower
2 one flower rescued. that's my week done
2 it's lighter than most of my problems
2 you may keep the pot
2 not even dizzy. brave little thing
2 I'd do it again. for a small one
@x.hero.wall
1 who put an edge there?!
1 I couldn't see! the cape was in my eyes!
1 the screen ends HERE! now I know!
1 the world is smaller than I thought!
1 ow! I found the end of the screen!
1 bad cape! BAD cape!
1 I flew at full speed! blind! ow!
1 the edge won! this time!
1 heroes need windshield wipers!
1 I slid down the whole thing! gracefully!
1 whose idea was a cape?! mine? hmm!
1 is my face still round? was it ever?
1 that wall came out of nowhere!
2 so that's where the screen stops
2 I was wondering what's over there. a wall
2 the cape did that. it owes me an apology
2 I'll take the cape off. or the eyes
2 my face knows every inch of that edge
2 heroes should have lights in front
2 it's harder than it looks. the edge
2 I left a print. it's my best side
2 that's what I get for flying in a curtain
2 I'd like to report a wall
2 flying was fine. arriving wasn't
2 next time, a shorter cape
2 I stopped the wall. with my face
@x.hero.empty
1 I ran out of super!
1 my power has a time limit?!
1 nobody told me it runs on batteries!
1 up there, everything just stopped!
1 even heroes need a charger!
1 I looked down! never look down!
1 zero percent! in the middle of the sky!
1 I was flying! and then I wasn't!
1 gravity remembered me!
1 super Clawd is now regular Clawd!
1 I swam! the air is terrible for swimming!
1 that's enough hero for one tank!
1 who do I call when I fall?!
2 empty. just like my stomach
2 I should have had a second breakfast
2 so that's what low battery feels like
2 the hero is out. try again after lunch
2 powers off. floor on
2 I got the small tank, apparently
2 heroes should come with a warning light
2 it lasts exactly until you need it
2 I fell with dignity. some of it
2 the air let go. I don't blame it
2 it was a trial version
2 next time I'll save some for the landing
2 I'll walk from here. thank you
@x.hero.cape
1 who's standing on my cape?! ME?!
1 perfect landing! terrible second step!
1 my cape tripped me! traitor!
1 nobody warned me about the outfit!
1 I beat gravity! the cape beat me!
1 villains zero! cape one!
1 capes are long! legs are short! ow!
1 that part wasn't in the comic!
1 the landing was SO good, though!
1 bam! right on my proud face!
1 who made this so LONG?!
1 I stepped on my own success!
1 the crowd saw only the landing! please!
2 I stepped on myself
2 pride goes first. then the face
2 it's a size too heroic
2 and that's why other heroes stopped wearing them
2 two steps. I almost made three
2 my own cape. of all enemies
2 the landing was good. let's stop there
2 I need this hemmed
2 four legs, one cape. that's a bad mix
2 that's what I get for looking proud
2 everyone's a hero until they walk
2 the floor and I meet again
2 next time I'll carry it like a bride
@x.hero.over
1 hero? what hero? haven't seen one!
1 I was here the whole time! ask anyone!
1 did you see that guy? so handsome!
1 a cape? me? never owned one!
1 who was that masked stranger?!
1 just a normal pet! standing normally!
1 I missed it! was it great? it was, right?
1 shh! nobody must know!
1 he went that way! very fast!
1 strange! he's gone, and I just got here!
1 I bet he was tall! and brave!
1 secret's safe! what secret? exactly!
1 anyway! nice weather!
2 no idea who that was
2 I was napping. I have witnesses. none
2 he looked nothing like me. nothing
2 a hero? here? must have been the light
2 I only came out for the snacks
2 whoever he was, he needs a rest
2 we've never been seen together. suspicious
2 don't look at me. I have short legs
2 capes are silly. I've heard
2 some stranger. warm eyes, though
2 let's talk about something else. cheese
2 I saw nothing. and I saw it well
2 if he comes back, tell him well done
@x.jet.manual
1 it's upside down! or I am!
1 step one, put it on! good enough!
1 I don't need a manual! I need a sky!
1 it says read carefully! no time!
1 so many arrows! they all point up!
1 pictures only? and I still don't get it!
1 page one is a warning! page two too!
1 I read the first word! it was the!
1 blah blah fire blah blah up! got it!
1 who writes these?! a toaster?!
1 real pilots just try things!
1 I turned it four ways! nothing!
1 done reading! let's fly!
2 it makes sense in no direction
2 it says some assembly. I hope it's done
2 this is either a jetpack or a bookshelf
2 step seven is missing. it's always step seven
2 I understood the picture of the cloud
2 it's in twelve languages. none of them mine
2 the drawing smiles. he hasn't read it either
2 warning, it says. then lots of small words
2 I'll read it after. if there's an after
2 there's one screw left over. in the picture too
2 it says ask a grown-up
2 fine. we'll learn by falling
2 I've read enough to be worried
@x.jet.count
1 three! two! ONE!
1 three! two! one! LIFTOFF!
1 and three! and two! and GO!
1 one! two! three! FLY!
1 ready! steady! UP!
1 3! 2! 1! see you up there!
1 three! two and a half! ONE!
1 one for luck! two for luck! GO!
1 knees! elbows! ENGINES!
1 hop one! hop two! ROCKET!
1 three! two! one! hold my cocoa!
1 ten! five! one! close enough!
1 tick! tick! WHOOSH!
2 three. two. fine, one
2 three. two. do I have to. one
2 one. two. and then whatever happens
2 three. two. one. don't look
2 ready. not ready. go
2 three. two. one. mommy
2 four. three. okay, that's enough
2 one. two. skip a few. go
2 three. deep breath. one
2 up in three. two. eventually
2 three. two. wait. okay, one
2 left. right. up
2 3. 2. 1. I regret this
@x.jet.whoa
1 it works! IT WORKS! help!
1 that was the start?! what's the middle?!
1 whoa! whoa! okay! okay! whoa!
1 I left my stomach on the floor!
1 up! I'm up! how do I down?!
1 it has two speeds! off and AAAH!
1 my ears are still down there!
1 again! again! no! down! no! AGAIN!
1 I'm steering! no I'm not! yes I am!
1 fast! it's very, VERY fast!
1 I went around in circles! upward!
1 nobody touch any buttons! including me!
1 page three! it was on page three!
2 I should have read page two
2 it's up. so am I. unrelated things to like
2 no sudden moves. that includes breathing
2 why is there no seat
2 I take back what I said about manuals
2 it went off without asking me
2 I agreed to up. not to THIS much up
2 everything is fine. my paws say otherwise
2 I'd like to speak to the ground
2 it wobbles. I wobble. teamwork
2 my back is warm. too warm
2 I counted to one. what did I expect
2 so this is what popcorn feels like
@x.jet.art
1 I drew that! with my BACK!
1 look! art! made of smoke!
1 somebody hang that in a museum!
1 ta-daaa! straight from the sky!
1 I didn't lift the pen once!
1 it's for you! all of it!
1 quick, look! it won't last!
1 biggest drawing I ever made!
1 a masterpiece! still warm!
1 I signed it with a smell!
1 the sky needed decorating!
1 and I drew it upside down! partly!
1 the sky looked so empty before!
2 I drew that. don't make it weird
2 the lines are a bit wobbly. so was I
2 hurry up and like it. it's fading
2 not bad with a fire on my back
2 it's art. it'll be gone in a minute
2 it looked better in my head. no, it didn't
2 that one's for you. there, I said it
2 I only meant to turn left
2 smoke isn't good for much. but look
2 it took me all my courage and some fuel
2 no eraser up here. had to get it right
2 I do small ones on request
2 nobody told me I could draw
@x.jet.me
1 that's ME! that's my face!
1 I'm in the sky! twice!
1 handsome! and so big!
1 look at that guy! what a guy!
1 I got the eyes just right!
1 a self-portrait! in smoke!
1 four legs! two eyes! one legend!
1 finally, a picture that does me justice!
1 the sky never looked this good!
1 hello up there! hello me!
1 I could look at me all day!
1 the legs are short! like the real ones!
1 somebody take a photo of the photo!
2 it's me. I'm a bit puffy
2 I look calmer in smoke
2 four legs, two eyes. that covers it
2 so that's what I look like from outside
2 I drew the belly in. artistic freedom
2 he looks tired. good likeness
2 easy to draw. I'm mostly a box
2 one of me is enough. two, briefly
2 it's a bit big. but so are my feelings
2 when the wind comes, I'll take it personally
2 now I'm up there forever. or a minute
2 he doesn't talk much. I like him
2 not vain. just out of ideas
@x.jet.soot
1 did it work? why is it so dark?
1 why is everybody looking at me?
1 I'm fine! what's that smell?
1 that landing was SMOKIN'!
1 is there something on my face?
1 the jetpack said goodbye! loudly!
1 who turned my face off?
1 I can taste the rocket!
1 perfect flight! small pop at the end!
1 I feel toasted! in a good way!
1 where's my jetpack? oh! everywhere!
1 it went out with style! so did I!
1 blink if you can see me! I'm blinking!
2 I'm well done
2 is it me, or is it evening
2 don't say anything
2 I liked my old color
2 I smell like a barbecue. now I'm hungry
2 so that's what page nine was about
2 I'm going to need a bath. a long one
2 the jetpack is over. so is my face
2 that was the off switch, apparently
2 at least my back is warm
2 I'll just stand here and steam a little
2 next time I'm taking the stairs
2 tell me it washes off
@x.jet.straps
1 hey! that was MY jetpack!
1 it left without me! like a rocket! it IS one!
1 straps! I forgot the straps!
1 come back! you forgot the pilot!
1 it's probably in space by now!
1 fly, little rocket! be free!
1 I was attached to it! apparently not!
1 so that's what the buckles are for!
1 one second pilot, next second pedestrian!
1 I loved that jetpack! for a minute!
1 it's faster without me! I'm not jealous!
1 good luck up there! no brakes!
1 next one gets a double knot!
2 one of us kept flying. not me
2 buckle up, said the manual. page four
2 there goes the hard part. I kept the falling
2 it didn't even slow down
2 I felt so light. then I saw why
2 easy come, easy go. mostly go
2 it never liked me
2 now it's somebody else's problem
2 a knot. one knot. that's all it needed
2 I'd wave, but I'm offended
2 I hope it lands softer than I did
2 so I was only the passenger
2 my back feels empty. and cold
@x.jet.hot
1 HOT! hot hot hot!
1 ow! it bit me!
1 who touches a rocket?! me! ow!
1 my paw! my good paw!
1 I forgot the part with the fire!
1 it's still cooking!
1 fffff! fffff! better!
1 never pat a jetpack! lesson learned!
1 it's hot! why did nobody SAY so?!
1 my paw is well done!
1 ssssss! did you hear that? that was me!
1 good rocket! bad to pet!
1 ice! snow! anything cold!
2 ow. of course it's hot. it's a rocket
2 that's what I get for being nice
2 I patted it. it patted back
2 I have one warm paw now
2 blowing helps. it always looks silly
2 this one paw smells like bacon
2 it's not mad. it's just hot
2 and now I can't hold a cookie. tragic
2 next time I'll wave at it
2 I thought we were friends
2 hot. the one word I needed on page one
2 I touch one thing. one
2 a little warning would have been warm enough
@x.dart.fold
1 bigger paper, bigger plane! logic!
1 fold here! fold there! airline!
1 this one's for passengers! I'm the passenger!
1 step one, fold! step two, FLY!
1 nobody makes paper planes like me!
1 the small one flew! so will the big one!
1 I only need one sheet! one HUGE sheet!
1 corner to corner! nose to the sky!
1 I learned this in no school!
1 no instructions! no glue! no fear!
1 watch these corners! so sharp!
1 my own airline! made of paper!
1 it'll carry me! paper is strong! is it?
2 a little bigger and I could sit on it
2 the corners have to meet. like old friends
2 nobody rush me. folding is quiet work
2 I once folded a napkin. same thing
2 it's only paper. so are my plans
2 crease it like you mean it
2 I need a plane that's my size
2 no engine, no noise. I like that in a plane
2 fold, press, breathe. fold
2 this would also make a fine hat
2 if it doesn't fly, it's a tent
2 the small one had no room for me
2 neat corners. the rest is luck
@x.dart.slip
1 hey! wait for the pilot!
1 it left! without ME!
1 it can't wait to fly! I like that!
1 the plane was early! I was on time!
1 come back here, you sheet of paper!
1 I jumped! it moved! who does that?
1 I sat down very hard on nothing!
1 so fast already! imagine it in the air!
1 my seat drove off!
1 missed it! next plane, same plane!
1 that's going to be a record! once I'm on it!
1 it works! just not with me!
1 the floor caught me! as usual!
2 I missed my flight
2 it left on time. I didn't
2 my seat isn't where I sat
2 no, no. go ahead. I'll sit here
2 slippery thing. I admire it
2 boarding could be smoother
2 so it slides. now we know
2 I'd like a plane that waits
2 a cushion would have been thoughtful
2 it's in more of a hurry than I am
2 I'm fine. my landing gear is soft
2 that plane has never met a passenger before
2 next time I'll sit down first, then push
@x.dart.fly
1 I'm flying on PAPER!
1 look, no engine! no walls! no brakes!
1 wheeee! office supplies are amazing!
1 smooth as butter! paper butter!
1 this is what paper is FOR!
1 lean left! lean right! YES!
1 nobody sneeze! I mean it!
1 it holds! IT HOLDS!
1 I folded this! with my own paws!
1 the wind is my engine!
1 hold on to nothing! there's nothing!
1 fastest sheet of paper in the world!
1 I'm the captain, the crew and the cargo!
2 please don't rain
2 I trust this paper more than I should
2 very quiet up here. just a little rustling
2 one wrong fold and I'm a napkin
2 don't look down. it's just paper down there
2 this used to be a drawing pad
2 I'm lighter than I thought. thank you, paper
2 it's all in the corners
2 surprisingly comfy. for stationery
2 I'd relax, but then I'd fall
2 no seat belt. no seat, really
2 so far the paper believes in me
2 we're gliding. I'm not touching anything
@x.dart.nose
1 the nose found the floor!
1 it's parked! pointy side down!
1 straight into the ground! perfect aim!
1 okay! that corner wasn't straight!
1 it went down! it really wanted to!
1 my beautiful plane! it's a sign now!
1 did it hurt? it's only paper! it's fine!
1 deep! it went in deep!
1 the front fell onto the front!
1 crash landing! emphasis on crash!
1 now it's modern art!
1 I think it's looking for something down there!
1 that's a very short nose now!
2 it wanted to go home. straight home
2 well. it stands nicely
2 so that's the pointy end
2 I flew first class. I landed in cargo
2 it's a lawn ornament now
2 I folded that nose with love
2 we aimed at the floor. bull's-eye
2 it stopped. I didn't. that's physics
2 it's not broken. it's resting on its nose
2 a small crease, a big opinion
2 I've seen better landings. from bricks
2 paper beats rock. floor beats paper
2 all that sky, and it picked this spot
@x.dart.leaf
1 left! right! left! right! floor!
1 I was a leaf! a brave leaf!
1 best swing I've ever been on!
1 that was the soft way down!
1 rock-a-bye Clawd! what a ride!
1 it swayed! I swayed! we landed!
1 again! that was like a hammock!
1 softest landing on record!
1 I was autumn! for a whole minute!
1 side to side! all the way down!
1 my stomach is still going left!
1 paper knows how to land!
1 no crash! just a swing with an ending!
2 like a leaf. a well fed one
2 I nearly fell asleep on the way down
2 left, right, left. my stomach says hello
2 that's how everybody should come down
2 a hammock with an arrival time
2 gentle. somebody finally got it right
2 the air put me down like a baby
2 slow, soft, a bit seasick. perfect
2 I've had beds that rocked less
2 autumn has the right idea
2 no engine, no crash, no hurry. my flight
2 the leaves never told us how nice that is
2 now I only need a pile to lie in
@x.dart.done
1 landed! on paper! with PAPER!
1 thank you! thank you! no autographs!
1 ladies and gentlemen, we've arrived!
1 a perfect glide! a perfect slide!
1 and not one wrinkle! okay, two!
1 paper airlines! always on time!
1 you may clap for the plane too!
1 I folded it! I flew it! I'm bowing!
1 what a flight! what a sheet!
1 zero gas! zero noise! ten points!
1 I'm booking the return trip!
1 that plane earned its fold!
1 smoothest landing in office history!
2 we're down. the paper held. so did I
2 thank you for flying with a sheet of paper
2 that was nearly elegant
2 no crumpling. on either side
2 the paper did well. I sat well
2 I'd bow lower, but I'm dizzy
2 it's only paper. don't tell it I said that
2 one sheet, one trip, no regrets
2 you may now unfold your seats
2 I still can't believe that worked
2 on the ground and in one piece. two pieces
2 best use of paper since the menu
2 I'll keep it. it knows me now
@x.carpet.shy
1 hey! come back! I don't bite!
1 it's ticklish! my foot is not THAT bad!
1 it's scared of my feet! all four!
1 it moved! carpets don't MOVE!
1 easy, carpet! nice carpet!
1 it's alive! and it's shy!
1 don't run away! I'm a friend!
1 it doesn't know me yet! hi!
1 twice! it did that twice!
1 I only wanted to step on you! oh!
1 it's like a puppy! a flat puppy!
1 okay, no feet! let's talk first!
1 are you playing with me, carpet?
2 it doesn't like feet. fair
2 I'd run too if someone stepped on me
2 shy. I know the type. I am the type
2 easy now. I'm slow and I'm soft
2 most carpets hold still. this one has feelings
2 we got off on the wrong foot. mine
2 I should have knocked
2 nobody asked it. nobody ever asks carpets
2 relax. I'm lighter than I look. slightly
2 let's start over. hello, carpet
2 so it's that kind of carpet
2 I wiped my feet, if that helps
2 it's not you. it's my shoes. I have none
@x.carpet.word
1 FLY! I command you!
1 up, carpet! UP!
1 abracadabra! hocus pocus! GO!
1 rise, mighty carpet! RISE!
1 open sesame! no? okay! UP!
1 by the power of Clawd! FLY!
1 carpet! full speed! forward!
1 to the sky! right now!
1 giddy up! no? shoo! up! go!
1 fly, my beauty! FLY!
1 I say up! U! P!
1 engage! launch! engage launch!
1 alakazam! that always works!
2 up. now. chop chop
2 fly, carpet. I haven't got all day
2 abra. cadabra. whatever comes next
2 rise. I don't want to say it twice
2 hey, rug. up
2 simsalabim. or however that goes
2 off we go. any time now
2 to the kitchen. fast
2 go on. fly. be a good floor
2 ready for takeoff. that was your cue
2 I order you to do the fun part
2 upward. it's the direction over my head
2 carpet, engage. it works in movies
@x.carpet.please
1 oh! PLEASE!
1 dear carpet! please, please, please!
1 pretty please? with fringe on top?
1 I forgot the magic word! please!
1 would you please fly? please?
1 please, your fluffiness?
1 pleeeease!
1 mom was right! PLEASE!
1 kind carpet! brave carpet! please?
1 oh, THAT word! please!
1 please? I'll vacuum you!
1 please fly me! thank you!
1 one please! from the heart!
2 all right. please
2 please. there, I said it
2 would you be so kind. please
2 it wants the word, doesn't it. please
2 please. and I'm sorry about the shouting
2 please, carpet. I have short legs
2 how rude of me. please
2 please. I'd ask nicely, but this is me asking nicely
2 pretty please. nobody heard that
2 if it's not too much trouble. please
2 please and thank you. both. just in case
2 manners. of course. please
2 may I. please
@x.carpet.fly
1 a whole new way to get around!
1 I'm flying on a FLOOR!
1 softest seat in the sky!
1 yes! carpet! YES!
1 no wheels! no wings! just magic!
1 it's so soft! and so fast!
1 left a bit! please! see? it listens!
1 higher! please! thank you!
1 my feet are warm AND I'm flying!
1 who needs roads?!
1 all it took was one nice word!
1 it's waving at the other rugs!
1 look at us go! me and my rug!
2 finally. a floor that comes with me
2 it's flying. and it's warm. I'm keeping it
2 this is the best sitting I've ever done
2 manners get you everywhere. literally
2 cozy and dangerous. mostly cozy
2 other people walk. how sad
2 I may never step off this again
2 a living room with a view
2 it knows where it's going. one of us should
2 not too fast. crumbs fly off
2 I'd nap up here if I dared
2 smooth. somebody combed this air
2 this is how royalty goes to the fridge
@x.carpet.thrown
1 what was THAT for?!
1 we were getting along so well!
1 you THREW me! I felt it!
1 bad carpet! no vacuum for you!
1 is it because of the cookie crumbs?!
1 I said PLEASE!
1 that's no way to treat a passenger!
1 I'm not talking to you! ...well?!
1 bucked off! by a RUG!
1 you had ONE passenger! ONE!
1 I can get off by myself, you know!
1 say sorry! I'm waiting!
1 hey! that was NOT a tickle!
2 I have nothing to say to you
2 thrown off by home decor
2 we need to talk. about that
2 I'm not angry. I'm disappointed
2 so that's how you treat guests
2 don't you wave your fringe at me
2 one bad day and the rug kicks you out
2 I said please and everything
2 this is why people nail you down
2 go on. explain yourself
2 next time I'm riding the sofa
2 you could have just asked me to get off
2 look at me when I'm grumpy at you
@x.carpet.sorry
1 aw! okay! friends again!
1 I can't stay mad at you!
1 forgiven! you're too fluffy!
1 it's fine! everybody has a bad day!
1 no more bucking! deal? deal!
1 there, there! good rug!
1 it said sorry! with its whole fringe!
1 come here, you big softy!
1 I threw a fit once too! we're even!
1 okay okay! I like you too!
1 all good! go fly! have fun!
1 one little pat for my wild little rug!
1 best carpet I ever fell off of!
2 fine. I can't be mad at something this soft
2 apology accepted. mind the landing next time
2 I was tired of sitting anyway
2 it's all right. I throw people off too. by talking
2 there. we both had a moment
2 you're forgiven. don't tell the doormat
2 we're good. just warn me next time
2 nobody ever says sorry that softly
2 okay. come here. mind the fringe
2 that's the nicest sorry I ever got
2 I wasn't really mad. I was really falling
2 it means well. it's just woven that way
2 friends again. that didn't take long
@x.carpet.roll
1 mmmf! who turned off my arms?!
1 I'm a burrito! help! or don't!
1 it caught me! it's hugging me!
1 I can't see my feet! or anything!
1 let me out! or in! I'm confused!
1 this carpet wants to KEEP me!
1 I'm the filling! who's hungry?!
1 so tight! so warm! so stuck!
1 mission: hop! it's all I can do!
1 roll call! get it? roll? help!
1 somebody unroll me! this side up!
1 I've been delivered! open me!
1 I look like a very fancy sausage!
2 I didn't ask for this. but don't stop
2 warm. dark. I'm not leaving
2 so this is what a cinnamon roll feels like
2 finally, a blanket that takes charge
2 I'm wrapped. somebody write a card
2 tell the others I was cozy
2 I can't move. for once I have an excuse
2 five more minutes in here
2 either a hug or a trap. I'll take it
2 my arms are in here somewhere
2 a snug fit. it must know my size
2 shhh. I'm a rug now
2 don't put me in the closet
@x.carpet.rolled
1 the room is spinning! or I am!
1 I got un-burritoed!
1 warn me before you unroll me!
1 seven turns! I counted! or eight!
1 very funny, carpet! VERY funny!
1 everything's still going around!
1 who's laughing?! the rug's laughing!
1 I went in straight and came out twisty!
1 that was some exit!
1 I know which way is up! it's... that?
1 stop nodding! it's not THAT funny!
1 first a hug, then a spin cycle!
1 I'm free! and I'm so dizzy!
2 I was comfortable in there
2 I've been unpacked. rudely
2 laugh all you want. you're a rug
2 my brain is still rolled up
2 that's how you wake somebody up. badly
2 now I know how dough feels
2 one of us thinks that was funny
2 it spat me out like a cherry pit
2 I had a nice cocoon. had
2 I'd shake my head, but it's still shaking
2 there are two carpets. both are grinning
2 all right. that was a little funny
2 give me a second. the floor is late
@x.carpet.bye
1 thank you, noble rug!
1 what a gentleman of a carpet!
1 it bowed! so I bowed! so fancy!
1 the honor was mine, fluffy one!
1 ten out of ten! would fly again!
1 bye, carpet! you were great up there!
1 best rug I ever met!
1 I'll shake you out gently! promise!
1 good flight! good manners! good rug!
1 sleep well, magic carpet!
1 next time we go even higher! please!
1 you fly, I say please! we're a team!
1 look at us being polite!
2 thank you. most floors don't do that
2 after you. no, after you
2 the pleasure was mine. so was the seat
2 it has better manners than me
2 that's how you leave a party
2 I bowed to a rug. it deserved it
2 rest now. you've carried me far enough
2 a pleasure. no crumbs left behind. few
2 good carpet. you may be flat again
2 I'll put in a good word with the vacuum
2 same time next year
2 I've met lords with fewer tassels
2 until next time. I'll bring the word
@x.soap.small
1 I sneezed bigger bubbles than that!
1 right between the eyes! plop!
1 a baby bubble! it kissed me!
1 was that ALL?!
1 hey! it popped on my face!
1 it came to say hi! and bye!
1 that one was a sample!
1 cute! now a REAL one!
1 one pea! I ordered a planet!
1 smallest bubble in the world! I made it!
1 it tickled! do it again!
1 okay, more air! MUCH more air!
1 tiny! it didn't even make a sound!
2 I've blinked bigger than that
2 it sat on my nose and quit
2 so small it was almost a secret
2 it came back to apologize
2 that was more of a dot
2 I blew. it barely answered
2 brave little thing. gone now
2 a bubble for ants
2 it looked me in the eye. then nothing
2 all that soap for one kiss
2 we knew each other for two seconds
2 I'm not crying. it's soap
2 that's what you get for half a breath
@x.soap.big
1 I'm IN it! I'm inside the bubble!
1 it swallowed me! and I like it!
1 hello out there! I live in here now!
1 my own planet! population me!
1 nobody poke it! NOBODY poke it!
1 everything is rainbow from in here!
1 I blew this! and it ate me!
1 I'm a goldfish! blub!
1 private room! round walls!
1 so shiny! don't touch! I mean me!
1 can you hear me out there? HELLO!
1 clean from all sides!
1 today I'm a snow globe!
2 well. now I'm soap
2 it's quiet in here. and very round
2 I made it too big. or just right
2 my own room, finally. no door, though
2 smells like laundry. good laundry
2 don't make me laugh. it's thin
2 I'm not trapped. I'm wrapped
2 no corners. where do I put my snacks
2 everybody out there looks a bit pink
2 please, nobody with claws
2 one breath and I moved in
2 so this is what a lunch box feels like
2 keep your elbows in. note to me
@x.soap.fly
1 I'm floating! I'm a balloon with legs!
1 up, up and please don't pop!
1 lighter than air! finally official!
1 the world is so shiny from here!
1 no engine! no wings! just SOAP!
1 bubble captain Clawd! full float ahead!
1 everybody hold their breath! and their needles!
1 I stopped walking and it FLIES!
1 this is the cleanest I've ever flown!
1 nobody sneeze! especially me!
1 so high! in SOAP!
1 I'm in a rainbow! literally!
1 hands off the walls! hands OFF the walls!
2 it's thin. I'm not. let's not think about it
2 flying by soap. mother would worry
2 don't touch anything. there's only one thing
2 so quiet. you can hear the shine
2 whoever has a needle, put it down
2 I'm a snack in a wrapper
2 gently, wind. gently
2 my feet have nothing to do. they like it
2 I'm thinking light thoughts. very light
2 one wrong itch and it's over
2 floating in a bubble. my inner life, outside
2 warm, round, a bit wet. it's a bath that flies
2 where it goes, I go. that's the contract
@x.soap.pop
1 pop! and there was no floor!
1 it was there! and then it WASN'T!
1 I stood on air for a whole second!
1 the elevator broke!
1 that was a very sudden ending!
1 bubbles can't be trusted! but so pretty!
1 poof! no bubble! all Clawd!
1 my house exploded! quietly!
1 did YOU hear a pop? I FELT one!
1 it lasted longer than I thought!
1 from the penthouse to the floor!
1 clean landing! get it? soap? clean?
1 okay! who breathed on it?!
2 all good things go pop
2 it couldn't hold my big personality
2 for a moment I was still up there. alone
2 no warning. just weather under my feet
2 soap has its limits. so do I
2 my home is gone. my feet are wet
2 it was nice while it was round
2 it went pop. I went down
2 lovely up there. shame about the walls
2 I miss it. it smelled so clean
2 I knew it. thin walls
2 that's real estate for you
2 rent was cheap. now I know why
@x.soap.hit
1 HEY! that was my bubble!
1 you POKED it!
1 I saw that! that was you!
1 pointy! your mouse is pointy!
1 who raised you?! a needle?!
1 I was LIVING in there!
1 one poke! ONE poke and I'm homeless!
1 okay, you owe me a bubble!
1 do I poke YOUR house?!
1 the arrow did it! I have proof!
1 you couldn't resist, could you?!
1 not cool! I was so high up!
1 rude! but good aim!
2 I saw the arrow. it was you
2 did that feel good. be honest
2 there's a word for that. poking
2 I lived there. for a minute
2 everyone wants to pop it. you did
2 I'm not mad. I'm wet
2 that arrow should come with a cork
2 you could have just waved
2 some people can't have nice bubbles
2 I'll remember this at breakfast
2 next time I'm bringing a helmet
2 go on. poke something your own size
2 I hope it was worth it. it looked fun
@x.soap.sneeze
1 ACHOO! I popped my own house!
1 I sneezed myself out!
1 one sneeze! no walls!
1 gesundheit to me! and goodbye, bubble!
1 soap tickles! nobody told me!
1 I tried to hold it! I tried SO hard!
1 my nose did it! which nose? good question!
1 that sneeze had a runway!
1 I pushed and pushed! and then ACHOO!
1 never pepper a bubble!
1 it survived my paws! not my sneeze!
1 strongest sneeze on the desktop!
1 well! that's one way out!
2 bless me. and rest in peace, bubble
2 I'm allergic to my own house
2 I pushed it, I poked it. then I sneezed
2 the exit was a sneeze. of course
2 it came out of nowhere. from inside
2 I held it in as long as I could
2 my nose has no manners
2 one sneeze and the place comes down
2 at least everything's clean now
2 soap up the nose. every time
2 that's why I don't dust
2 I didn't mean it, bubble
2 excuse me. to the bubble, mostly
@x.soap.dizzy
1 round and round and round and pop!
1 I was laundry! just now!
1 bounce, tumble, bounce, tumble, floor!
1 which one of you is the real screen?
1 my feet were on top! then not!
1 spin cycle complete!
1 I'm clean! and I can't stand!
1 that bubble was a hamster wheel!
1 is the floor bouncing? or me?
1 I saw my own feet go by! three times!
1 whee! ugh! whee! ugh!
1 best worst ride ever!
1 don't tumble dry me!
2 I've been washed. too well
2 now I feel sorry for my socks
2 everything's round. including the corners
2 I'd like to get off. oh. I am off
2 my lunch went the other way around
2 six bounces. my stomach did seven
2 so that's what the dryer does to people
2 stop the room. I want to sit down
2 clean on the outside. chaos inside
2 I've lost track of up
2 next bubble, no bouncing
2 that wasn't flying. that was cooking
2 give me a minute. or a bucket
@x.pigeon.call
1 hmm! no taxi! louder, then!
1 hello? pigeons? anybody?
1 that was a GOOD whistle! where are they?
1 they're probably on their lunch break!
1 maybe they don't speak whistle!
1 okay! now with both paws!
1 one bird! that's all I'm asking!
1 I ordered a pigeon two minutes ago!
1 is this sky even open?
1 I know you can hear me, birds!
1 not one feather! rude!
1 watch out! the next one's LOUD!
1 taxi! TAXI! with feathers!
2 nobody. typical
2 the birds are pretending not to hear
2 it's always hard to get a pigeon at this hour
2 that whistle had crumbs in it
2 maybe if I looked more like bread
2 I'll try the big whistle. sorry, ears
2 no birds. I'd walk, but no
2 somewhere a pigeon rolled its eyes
2 they only come when you have lunch
2 one more try. then I nap
2 I left a very clear whistle
2 empty sky. bad service
2 fine. the emergency whistle
@x.pigeon.fare
1 what? it's a GOOD crumb!
1 a crumb is money! isn't it?
1 it's not looking! it's NOT looking!
1 okay! too small? it's too small!
1 come on! it's fresh! it's almost bread!
1 wow! what an expensive bird!
1 I offered it my BEST crumb!
1 it wants more! they always want more!
1 hey! over here! crumb!
1 you drive a hard bargain, feather guy!
1 one crumb for one flight! no? hmm!
1 this pigeon has standards!
1 maybe it only takes cards!
2 too good for crumbs. I see
2 prices have gone up, apparently
2 it turned its back. I felt that
2 everything's more expensive these days
2 that was going to be my dinner, too
2 so a crumb won't do it
2 I respect a bird that knows its worth
2 fine. I know what you want. it hurts
2 I'd have flown me for that crumb
2 it didn't even sniff it
2 there goes my cookie
2 business bird. tough one
2 not hungry, or not impressed
@x.pigeon.fly
1 I'm riding a PIGEON!
1 giddy up! follow that cloud!
1 flap flap flap! we're so fast!
1 best taxi in town! feather seats!
1 I'm a bird person now!
1 left at the next window, please!
1 it's so soft! and so bumpy!
1 one cookie! worth EVERY crumb!
1 look at me! I have wings! borrowed ones!
1 hold on! hold ON! wheee!
1 wings! feathers! and ME on top!
1 hello, birds! I'm one of you!
1 higher! coo! that means higher!
2 warm. soft. a bit too much flapping
2 feather seats. they don't tell you that
2 it smells like bread up here. it's the driver
2 please don't see any crumbs down there
2 one cookie per trip. I've paid worse
2 it knows every rooftop. I know none
2 I'm holding its neck. it hasn't complained
2 the driver doesn't talk. perfect
2 up, down, up, down. my cookie would hate this
2 don't stop for statues
2 my knees are in its wings. sorry
2 no pillow needed. I'm sitting on one
2 nobody asks a pigeon where it learned to fly
@x.pigeon.dive
1 all that for ONE crumb?!
1 you nearly lost your passenger!
1 warn me! WARN me next time!
1 I left my scream up there!
1 straight down! for BREAD!
1 I paid you a cookie!
1 brakes! do pigeons have brakes?!
1 so THAT'S what a dive is!
1 my stomach wants to talk to you!
1 it saw food! I know that look!
1 fastest pigeon alive! hungriest too!
1 excuse me! I was still ON!
1 crumb first, passenger second! got it!
2 priorities. I get it. but still
2 one crumb. I aged ten years for a crumb
2 I'd have done the same. slower
2 so we stop for snacks now
2 at least share it
2 next time I check the floor for bread
2 that was not on the route
2 I'm okay. my insides are on the way
2 a cookie wasn't enough for you
2 I understand hunger. not that much
2 my seat dropped. I had to come with it
2 this is why pigeons don't get a license
2 it ate. I'm shaking. everyone's fine
@x.pigeon.walk
1 why are we WALKING?
1 I'm not heavy! I'm heroic!
1 a flying taxi! on foot!
1 did you run out of flap?!
1 okay! horse mode!
1 it's fine! I like the view from here!
1 giddy up! slower than I thought!
1 are you tired? was it the cookie?
1 we could've walked without the bird!
1 left, right, left! good pigeon!
1 first walk I ever flew!
1 you ate a whole cookie! FLAP!
1 scenic route! very scenic! very slow!
2 I paid for wings
2 it gave up. politely
2 not one word about my weight
2 this is just walking, but higher
2 it's the bones. mine are very dense
2 slow and warm. I actually prefer it
2 we were flying. then I was me
2 I had two breakfasts. one was a mistake
2 nobody honk. we're doing our best
2 take your time. I'm not in it
2 I'd get off, but it's so comfy
2 now I'm a hat on a pigeon
2 so that's my limit. one pigeon
@x.pigeon.bye
1 thanks for the ride, feather friend!
1 bye! same time tomorrow?
1 five stars for the pigeon!
1 you're the best bird I ever sat on!
1 keep the change! it's a crumb!
1 fly safe! mind the statues!
1 say hi to the rooftops!
1 thank you! coo! that means thank you!
1 good bird! brave bird! soft bird!
1 I'll whistle again! LOUD!
1 what a pilot! what a tail!
1 it's puffing up! it's proud! me too!
1 you've earned this one! last crumb!
2 thank you. here's something for the family
2 a crumb for the driver. don't spend it at once
2 it was an honor. a bumpy one
2 you may go. I'm keeping the memories
2 next time I'm bringing bread. real bread
2 bye. you have crumbs on your chin
2 good service. few words. I'll be back
2 look how round it gets. I like it
2 we understood each other. mostly the food part
2 fly home. you've earned a nap
2 it's the best seat I ever apologized to
2 thank you, bird. my knees say so too
2 it was never about the cookie. was it
@x.hopper.pump
1 halfway! my leg is ON FIRE!
1 come on, ball! get FAT!
1 it's growing! look at it grow!
1 pump! puff! pump! puff! phew!
1 this counts as leg day!
1 half a ball! half a hero!
1 it drinks SO much air!
1 I'm not tired! my foot is tired!
1 it still looks like a pancake with ears!
1 bigger! rounder! BOUNCIER!
1 who's the best pump on the desktop?!
1 four more! or forty! no idea!
1 don't you dare leak now!
2 half full. or half flat. I'm an optimist
2 all this work to sit down
2 it's eating better than I am
2 I'd use my own air, but I need it
2 a break. it's not going anywhere
2 why don't these come already round
2 my leg just handed in its notice
2 so far it's a very expensive cushion
2 whoever invented air made it heavy
2 it should pump me for a change
2 I sweat, it grows. sounds fair
2 almost a ball. almost a workout
2 every push costs me a cookie
@x.hopper.slip
1 it threw me off! like a horse!
1 the seat is round! who makes round seats?!
1 slippery! it's a slippery one!
1 I sat! it rolled! I'm down here!
1 that didn't count! I wasn't ready!
1 it moved! you saw it move!
1 oh, you want to PLAY? okay!
1 my behind is okay! thanks for asking!
1 it's laughing at me! with that face!
1 round one goes to the ball!
1 I held on to the ears! to WHAT? the air!
1 I'll be back! in a second! ow!
1 nobody sits on THAT the first time!
2 it waited until I was comfortable
2 I sat on it. it disagreed
2 round things and I have a history
2 that smile. it's smug
2 I prefer chairs. they hold still
2 it wasn't a fall. I got off early
2 so I'm not a rider. good to know
2 the floor and my behind know each other
2 it's grinning. of course it's grinning
2 one of us is too round. maybe both
2 I'd like to see you sit on me
2 okay. now it's personal
2 it's only a ball. a mean one
@x.hopper.go
1 boing! boing! BOING!
1 yes! hold the ears! hold the EARS!
1 it works! I'm a kangaroo!
1 who needs legs when you've got rubber?!
1 up! down! up! down! UP!
1 higher! come on, higher!
1 I'm the king of the bounce!
1 it likes me now! I can tell!
1 this is how I'm going EVERYWHERE!
1 ride 'em, Clawd! YEEHAW!
1 look! my feet aren't doing anything!
1 my cheeks! are! wobbling!
1 best thing that ever had ears!
2 up. down. up. I get the idea
2 it's like walking, but with regret
2 my lunch is bouncing too
2 okay. that's a little bit fun
2 don't tell anybody I'm smiling
2 I can feel my cheeks arrive later
2 all right, round one. let's go
2 bouncy. everything on me is bouncy now
2 hold the ears. think of nothing
2 this is what sofas dream about
2 no pedals, no engine. just a silly face
2 it does the work. I do the wobbling
2 I should do meetings on this
@x.hopper.bonk
1 ow! who put a ceiling there?!
1 I touched the top! with my HEAD!
1 found it! the top of the screen!
1 I went as high as you can go! ow!
1 too high! TOO high! bonk!
1 is my head flat now? flatter?
1 I bounced off the sky!
1 that's as high as this screen gets!
1 record! painful record!
1 stars! so many stars! indoors!
1 the ball was fine! my head wasn't!
1 did you hear the bonk? that was me!
1 no more roof for me today!
2 I've met the ceiling. we didn't click
2 so the screen has a top. good to know
2 up has an end. nobody mentions that
2 that bump is mine now
2 I was tall for a second. then shorter
2 ow. my thoughts are all over the place
2 there's no more up up there
2 my head says it was full speed
2 one of those stars has my name
2 a helmet. that's the thing I forgot
2 I think I dented the top
2 it's low, for a sky
2 next time, bounce smaller
@x.hopper.circus
1 ta-daaa! the running ball act!
1 did you see my feet?! so FAST!
1 circus Clawd! no net!
1 I ran backwards to go forwards!
1 and the crowd goes wild! right?!
1 balance! speed! very short legs!
1 not ONE wobble! okay, nine wobbles!
1 hire me! I come with my own ball!
1 four legs, one ball, zero plan!
1 no elephants were needed!
1 I should charge for tickets!
1 that was harder than it looked! it looked HARD!
1 thank you! next show in five minutes!
2 I'm too old for the circus
2 I was only trying to get off
2 that was running, but for no reason
2 it looked planned. let's leave it at that
2 my legs did something new today
2 no applause, please. a snack will do
2 I ran a mile and I'm still here
2 where's the net. where was the net
2 it rolled. I panicked. artistically
2 so that's what a clown's day is like
2 I've never been so awake
2 don't ask me how I stayed on. I'll cry
2 a round treadmill. what a horrible idea
@x.hopper.air
1 pffffffff! bye, big guy!
1 out with the air! sorry, ball!
1 excuse me! that wasn't me!
1 hear that? that's the ball! I promise!
1 deflate! relax! good ball!
1 what a sound! ha! what a SOUND!
1 all that pumping! and now pffff!
1 going down! ground floor!
1 you bounced well! rest now!
1 back to pancake, my friend!
1 it's sighing! it had fun too!
1 the funniest noise on the whole desktop!
1 nine pumps in! one big pffff out!
2 there it goes. all my hard work
2 that noise was the ball. write that down
2 breathe out. I know I will
2 I also make that sound when I sit down
2 long day for a round guy
2 so much air, so little to say
2 let it all out. that's healthy
2 it goes flat so gracefully. I don't
2 pfff. my thoughts exactly
2 goodbye, bouncy. hello, flat
2 and that's how I feel every evening
2 it'll fit in my pocket in a second
2 shhh. listen. it's saying goodnight
@x.mole.map
1 an X! X means TREASURE!
1 three steps, then dig! easy!
1 this map is old! it smells old!
1 the X is right around here somewhere!
1 real pirates follow the X!
1 treasure! under this very floor!
1 I found this map! in my pocket!
1 left at the crumb, straight on, DIG!
1 somebody buried something! for ME!
1 X marks the spot! I'm coming, spot!
1 a treasure map! why didn't I look sooner?!
1 if I hold it like this, it's close!
1 gold! or cheese! or gold cheese!
2 an X. somebody was very sure about this
2 so I'm standing on treasure. typical
2 three steps. I can manage three steps
2 this map was drawn by somebody hungry
2 I hope it's food
2 the X is a bit smudged. so am I
2 it says dig. it doesn't say please
2 someone hid something. now I want it
2 I don't like digging. I like finding
2 right under us, apparently. all this time
2 an old map, a short walk. fine by me
2 either treasure or a water pipe
2 the spot is near. good. I'm lazy
@x.mole.wrong
1 this isn't it! where am I?!
1 no treasure here! just dirt!
1 I dug too far! or not enough!
1 that was a left! I dug a right!
1 the map lied! or I held it wrong!
1 hello! wrong floor! sorry!
1 did anybody see a treasure go by?
1 so dark down there! so many turns!
1 I took the wrong tunnel!
1 maybe the X was a spider!
1 nope! nope nope nope!
1 I met a root! we argued!
1 close! I can smell it! or that's me!
2 not here. of course not here
2 dirt. more dirt. then me
2 I should have turned at the root
2 no gold, no cheese. nothing
2 I've dug past it. I can feel it
2 underground has no street signs
2 somebody moved the X
2 lovely view. wrong hole
2 I have dirt in places I didn't know
2 back down, then. it's cooler there anyway
2 so moles do this every day. poor guys
2 I'd ask for directions, but only worms live here
2 even the map is dark down there
@x.mole.bone
1 a BONE! somebody's lunch!
1 treasure! crunchy treasure!
1 it's a dinosaur! a small one!
1 I found a dinosaur! part of one!
1 a dog buried this! sorry, dog!
1 a real bone! I'm an archaeologist!
1 not gold! but it's OLD!
1 who lost this? don't you need it?
1 a million years old! or since Tuesday!
1 the pirate forgot his drumstick!
1 all that digging for a bone! YES!
1 look! it's shaped like a bone!
1 into the museum with it! my pocket!
2 a bone. somebody will be looking for this
2 it's a bone. I had hoped for a sandwich
2 there was a chicken on it once. I'm late
2 some dog has a map with an X
2 so that's what the X was. leftovers
2 old. dry. still looks tasty
2 I dug all that way for somebody's snack
2 a dinosaur toe. let me believe it
2 treasure is a big word for it
2 I'll keep it. bones are good listeners
2 whoever you were, thanks
2 I was hoping for gold. or a ham
2 no meat on it. what a letdown
@x.mole.worm
1 you were on my HEAD?!
1 oh! hello, worm! sorry about your house!
1 somebody was riding along!
1 a stowaway! a wiggly one!
1 my helmet had a passenger!
1 bye, little guy! mind the hole!
1 I thought it was my own thoughts wiggling!
1 it's my guide! it knew the way all along!
1 treasure? no! a friend!
1 he didn't pay for the ride!
1 look at him go! no legs! so brave!
1 I wondered who was tickling me!
1 go on! dig in peace!
2 so that's who was breathing up there
2 one worm. under my hat. the whole time
2 sorry. I think I dug through your kitchen
2 go home. tell nobody
2 it had a better view than me
2 no treasure. but company
2 he's even slower than me. finally
2 you could have knocked. on the hat
2 my hat was occupied. I had no idea
2 he looks like spaghetti. don't. don't think it
2 there he goes. all of him
2 I know that feeling. dug up and confused
2 no gold down there. just him. he's nice
@x.mole.boot
1 a boot! only ONE boot!
1 old! smelly! MINE!
1 who buried a boot?!
1 the pirate had ONE leg! that explains it!
1 is this the treasure?! the TREASURE?!
1 it's vintage! very, very vintage!
1 does it fit? I've got four feet! no!
1 phew! that boot has been places!
1 somewhere somebody hops on one leg!
1 a boot! full of dirt! and history!
1 all that digging for a shoe!
1 cinderella got a new style!
1 it smells like adventure! old adventure!
2 a boot. I dug for a boot
2 it smells like it was buried for a reason
2 one shoe. I'd need three more
2 I hope nobody's still in it
2 someone's having a cold foot since forever
2 the map should have warned me
2 no gold. just sole. ha
2 my nose says put it back
2 I've had better treasures from my pocket
2 good leather. terrible air
2 this X was a joke. a long one
2 maybe there's money in it. no. mud
2 finders keepers. sadly
@x.mole.gem
1 TREASURE! real treasure!
1 it SPARKLES! I knew it!
1 the map was right! the map was RIGHT!
1 I'm rich! rich, I tell you!
1 look at that shine! wow!
1 blue! bright! and all mine!
1 worth every shovel!
1 a gem! an actual gem!
1 I dug it up! with these paws!
1 sorry, pirates! I was faster!
1 it was under the floor all this time!
1 shiny! I'm never giving it back!
1 best hole I ever dug!
2 oh. it's real
2 well, well. hello, shiny
2 the map didn't lie. I'm suspicious
2 I'd trade it for a sandwich. a big one
2 all this time I walked right over it
2 it's cold and beautiful. like leftover pizza
2 I found something. me. of all people
2 no more work for me. ever
2 somebody hid it well. not well enough
2 it glitters. I might cry. I won't
2 so this is what rich feels like. dirty
2 finally a hole that pays off
2 I'll polish it. then stare at it
@x.mole.flat
1 there! nobody was ever here!
1 good as new! what hole?
1 you saw nothing! NOTHING!
1 flat! smooth! innocent!
1 I leave a floor the way I found it! almost!
1 all closed! come again!
1 the secret stays down there!
1 not a bump! well, a tiny one!
1 clean work! hero of the shovel!
1 dig, find, pat, done!
1 the floor says thank you! maybe!
1 and nobody trips! that's service!
1 if anyone asks, it was a mole!
2 there. it was never open
2 flat again. like my mood before lunch
2 no evidence. just me with a spade
2 a tidy hole is no hole
2 blame the mole. everybody does
2 I pat it, it forgets. good floor
2 that's the nicest I've ever left a place
2 shhh. it's sleeping again
2 I tuck floors in now, apparently
2 my work here is done. my back agrees
2 nothing to see here. really. go on
2 even I can't tell where it was
2 dirt back where dirt belongs
@x.new
1 next on my list! here we go!
1 I've never done this before!
1 so many things! this one now!
1[firsts>3] number {firsts}! that's the next one!
1 the list says it! I'll do it!
1 never tried this one! watch me!
1 one new thing! right now!
1 oh! I forgot I wrote THAT down!
1 first time ever! wish me luck!
1 my whole list! look how long it is!
1 there! that one! that's a good one!
1 I saved this one for you!
1 you have to see this! it's new!
1 deep breath! new thing!
1 ooh! OOH! that one!
1 list, list, list! aha! this!
1 how did this list get so long?!
1 eeny, meeny, miny, THIS!
1 things to try before I'm tall!
1 it says be brave! okay!
1 something new! says who? my list!
1 I need a longer day for this list!
1 new thing! don't blink!
1 this one sounds dangerous! perfect!
1 I've been waiting for this one!
1 are you looking? good! new thing!
2 the list. let's see what's left
2 next one. hm. okay
2 I've never done this. should be fine
2 things to try before dinner
2[firsts>3] number {firsts}. I was hoping for a nap
2 I wrote that? I must have been hungry
2 new thing. slowly, then
2 this list is longer than I am
2 one new thing. then a snack
2 okay. that one. no turning back
2 why did I write that down
2 it says here I'm brave
2 never tried it. that's the point
2 if this goes wrong, blame the list
2 so many things, so little couch
2 I've been walking around that one for a while
2 I kept this for when you're here
2 you're here. good. watch this
2 every time I look, it's longer
2 this one sounds soft. let's hope
2 could be fun. could be a story
2 sleeping is on here too. that's later
2 I can't read my writing. I'll guess
2 somebody has to try it. me, apparently
2 no thinking. just doing. ugh
2 fine. something new. don't tell my bed
@x.newend
1 tick! the best sound there is!
1 done! and I'd do it again!
1 I did a new thing! ME!
1 one more off the list!
1 now I've done that, too!
1 did you see ALL of that?!
1 first time! not the last time!
1 that goes in my diary!
1[firsts>3] {firsts} things done! look at me go!
1[firsts>3] {firsts} ticks! I counted twice!
1 it says so here! I did it!
1 and that's how you do that!
1 best tick so far! look!
1 I pressed so hard the pencil squeaked!
1 that was even better than on paper!
1 another tick! my favorite thing to draw!
1 remember this day! I will!
1 what a thing! what's next? soon!
1 my list is proud of me!
1 tried it! loved it! ticked it!
1 the list got shorter! I got taller!
1 somebody frame this page!
1 I can do that now! it's official!
1 green tick! that means GOOD!
1 one small tick! one big Clawd!
1 wait till my bed hears about this!
2 tick. that felt good
2 done. never again. maybe tomorrow
2 off the list. finally
2 one less to worry about
2 it was on the list. now it isn't
2 I survived. that gets a tick
2 not as bad as it sounded
2 okay, I liked it. don't tell anyone
2 the tick is the best part
2 seven out of ten. eight with a snack
2 new things are tiring. good tiring
2 well. now I know
2 that one goes in the diary
2 one done. the list doesn't look shorter
2 me. I did that. hm
2[firsts>3] {firsts} things. not bad for somebody this short
2[firsts>3] that makes {firsts}. I need a longer pencil
2 ticked. no more questions
2 see, I try things
2 it looked easier on paper
2 ticked and tired
2 next one another day. no hurry
2 worth it. mostly
2 I'm proud. it'll pass
2 there. now it's official
2 my list, my tick, my nap
";
}
