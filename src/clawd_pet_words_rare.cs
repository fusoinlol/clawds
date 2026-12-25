// Clawd the desktop pet: more words for the rare visitors (clawd_pet_rare.cs), the trips from one screen to the other and calling across
// (clawd_pet_rooms.cs), counting catches out loud, and the end of the games. The first lines of each group: clawd_pet_actlines2.cs.
// How a line is written: top of clawd_pet_talk.cs. What is true when it is said:
//   arrow = a second mouse pointer that belongs to nobody. you: he takes it for the owner. no: he sees the owner's own one. lost: holds out a
//   paw. pat: he strokes it. follow: it comes after him. keep: he would like to keep it. bye: it flies away.
//   duck = a mother duck and four small ones. hear: only the quacking. see: there they are. wait: he runs after them. march: he walks
//   at the end of the line. bye: they go on without him.      santa = the evening of December 24. drop: a present on a parachute.
//   guess: he shakes it. thanks: it is open. after: he sits and looks up at the sky.
//   snail = a golden one. race: he asks it. won: by a lot. wait: he sits and waits for it. gone: he nodded off, and it is not there any more.
//   star = look: at night, he looks up. fell: one came down next to him. hot: he touched it. cool: he blows on it. after: he has kept it.
//   ufo = what: something went past. here: it is right above him. up: it lifts him up. fun: it turns him around. after: he is back on
//   the floor and looks up. left: something lies there.
//   trip.go: he sets off for the other screen. here, home, visit: he has arrived, out of breath (somewhere else, at home, at the other one's).
//   far.call: he shouts over to the other screen. answer: the other one shouts back. end: he gives up.
//   count.on: {x} = the number, four and up. count.lost: back to one. count.skip: {x} = the number after next.
//   ball = somebody plays with a ball and it rolls to the other one. hop: he jumped over it. trap: he has his foot on it and talks to
//   the one who plays. back: he kicked it straight back. bonk: it hit him. sorry: the one who kicked it says that.
//   caught.squeal = plucked out of the air. bug.yes = he has a bug in his net and lets it go again. frog.good, pass.good = after the game.
static partial class Voice {
  const string RAREW1 = @"
@caught.squeal
1 gotcha! no, you got me!
1 yip yip!
1 whoopee!
1 hee hee!
1 ooh! hand!
1 eek! hi!
1 waaah! again!
1 snatched!
1 yahoo!
1 bonk! no! hand!
1 whee! stop!
1 aaand stop!
1 ha! soft landing!
1 eep! that tickles!
1 hoo hoo!
1 swoosh! grab!
1 yay! a hand!
1 oh! oh! oh!
1 whooo!
1 plop! hello!
1 nice grab!
1 wah! hello!
1 ta-daaa!
2 urk
2 hff. hi
2 ah. a hand
2 mmpf
2 ooh. warm
2 gah. hand
2 mrf. hi
2 huh. alive
2 yoink. ok
2 hup
2 meep
2 oh. stopped
2 whoa. easy
2 ngh. thanks
2 phew. solid ground
2 ack
2 hey, hand
2 eeeh
2 blorp. thanks
2 woah. ok
2 uh. nice catch
2 hic. sorry
2 brr. air
@count.on
1 {x}! I'm not even dizzy!
1 {x}! who's counting? me!
1 {x}! faster!
1 {x}! this is easy math!
1 {x}! you never miss!
1 {x}! my favorite so far!
1 {x}! count with me!
1 {x}! what comes after that? more!
1 {x}! high one!
1 {x}! nobody drop anybody!
2 {x}. my stomach says fewer
2 {x}. I'm only the ball
2 {x}. write it down
2 {x}. and no end in sight
2 {x}. I'd have stopped at two
2 {x}. let's not make it a habit
2 {x}. you're enjoying this
2 {x}. soft hands. I'll give you that
2 {x}. is there a prize
2 {x}. I'm getting good at falling
@count.lost
1 oh no! what comes next? one!
1 I got excited and forgot! one!
1 was that nine? five? let's say one!
1 I blinked! ok, from the top! one!
1 numbers are hard in the air! one!
1 my head is spinning! start over! one!
1 too fast for my fingers! I have none! one!
1 who took my number? one!
1 I dropped the count! one!
1 somewhere up there I lost it! one!
2 I forgot. so, one
2 the numbers fell out. one
2 I was looking at the view. one
2 a lot. let's say one
2 where was I. nowhere. one
2 I'm bad at this upside down. one
2 my abacus is spinning. one
2 it was more than three. one
2 I can count or fly. one
2 start over. one. sigh
@count.skip
1 {x}! or is it? yes! {x}!
1 {x}! one of them went by too fast!
1 {x}! I count the good ones double!
1 {x}! math in the air is different!
1 {x}! I rounded up!
1 {x}! close enough!
1 {x}! I skipped the boring one!
1 {x}! bonus point for style!
1 {x}! did anybody see the one before?
1 {x}! numbers are only a suggestion!
2 {x}. I was rounding
2 {x}. the last one was free
2 {x}. let's not check
2 {x}. somewhere I missed one. fine
2 {x}. that one counted twice. it felt like two
2 {x}. I count in big steps
2 {x}. trust me. or don't
2 {x}. who's going to argue
2 {x}. one of us lost one
2 {x}. the shorter way to ten
@bug.yes
1 gotcha! you're so tiny!
1 look at its little legs!
1 I'm the best bug friend in the world!
1 one swoop! that's all!
1 hello! welcome to my net!
1 it's looking at me! hi!
1 caught it! did you see that?
1 shh! don't scare it! I got it!
1 it has more legs than me!
1 a real one! alive! and cute!
1 I'll only say hello! then you can go!
1 so shiny! look, look!
1 yes! the net works!
1 I ran so fast for you, little guy!
1 don't be scared! I'm nice!
1 it tickles! it tickles!
1 meet #me, little bug! #me, this is bug!
1 you were hard to catch! good job, you!
1 look what I've got! it's got wings!
1 one bug, please! thank you!
1 hi! what's your name? I'm Peepers!
1 it's smaller than my eye! almost!
1 net: full! heart: full!
2 there you are. all that running for you
2 hello, small one. nice legs
2 one swing. I'm as surprised as you
2 I've got you. now what
2 don't look at me like that
2 you're lighter than a crumb
2 I ran for this. be impressed
2 calm down. I've had my lunch
2 a bug. in my net. as planned
2 you've got six legs. show-off
2 I only wanted to see you up close
2 hm. you're prettier than I thought
2 it sits so still. that's a talent
2 shh. nobody gets eaten today
2 you and me, small and tired
2 that's my sport for this month
2 it blinked. I think we're friends
2 a good net does half the work
2 you can go in a second. let me brag
2 caught. gently. I'm not a monster
2 look at that. a tiny grumpy face. like mine
2 it buzzes. I like it. quietly
2 I'd give you a name, but Peepers took them all
@frog.good
1 hop hop hooray!
1 my legs still want to jump!
1 I touched the sky! nearly!
1 you jump like a real frog, Squinty!
1 same pond tomorrow?
1 over and over! literally!
1 that was the best jumping ever!
1 I'm all springs inside now!
1 did you see how high I went?
1 frog team! high five! ribbit!
1 I need a pond now!
1 up, over, plop! perfect!
1 I didn't squash you once! did I?
1 let's hop all the way home!
1 nobody jumps like us!
1 my belly's still in the air!
1 I'd win the frog Olympics!
1 one more? no? ok! soon!
1 ribbit means thank you!
1 my knees say wow!
1 Squinty, you're a great thing to jump over!
1 croak! I mean, hooray!
1 jumping is just flying in small pieces!
2 my back has footprints on it
2 I jumped. several times. remember that
2 I'm more of a toad, I think
2 frogs do this all day. poor frogs
2 I've been jumped over enough for a week
2 nice. now nobody jump
2 I left the ground on purpose. never again
2 you landed well. mostly next to me
2 I'll be the pond next time
2 that was fun. I'm shocked too
2 my knees want the week off
2 I hop. therefore I'm tired
2 somebody get me a lily pad to lie on
2 well jumped, tall one
2 I could hear my own legs complain
2 for a square guy I'm quite bouncy
2 green suits neither of us
2 good. my jumps for this year are done
2 ribbit. that's all I have to say
2 I flew over you. you're taller than you look
2 enough. frogs need naps too
2 not bad for four short legs
2 I'm sweating like a pond
@pass.good
1 what a pass! what a team!
1 you've got a golden foot, Squinty!
1 the ball loves us!
1 back and forth! forever, please!
1 I could play until the lights go out!
1 did you see my last one? straight as a ruler!
1 we need shirts with numbers!
1 that's how the pros do it! I think!
1 my left foot is a star!
1 best game I've ever played! today!
1 you catch, I kick! or was it the other way?
1 everybody wins! especially me!
1 thank you, ball! good job, ball!
1 we should tell a coach about us!
1 I only missed the ones I missed!
1 four feet each! no wonder we're good!
1 one day there'll be a stadium!
1 I'm not even tired! ok, a bit!
1 the grass was missing! the rest was perfect!
1 good match! same time tomorrow?
1 I kicked it exactly where you were!
1 yes! that's what I call teamwork!
1 my foot says thank you to your foot!
2 the ball did most of the running. good ball
2 I didn't move. I still played well
2 you kick hard for a skinny guy
2 my foot is awake now. just the one
2 no goals. no arguments. ideal game
2 I stopped most of them. with my face
2 it always came back. I respect that
2 nice passes. some of them on purpose
2 we didn't break anything. new record
2 I'll call that a workout
2 the ball is dizzy. I get it
2 I've earned an orange. or a pie
2 half time. for the rest of the day
2 that was almost sport
2 good. now the ball can rest too
2 I'd sign autographs, but nobody asked
2 you can keep the ball. I keep the glory
2 straight passes. I'm impressed. slightly
2 next game I'll be the goal
2 I kicked it. it left. that's the game
2 four feet and only one works. it's enough
2 good game. my couch calls
2 we're not bad. don't tell the coach
@trip.go
1 I'm off! guard my spot!
1 adventure time! the other screen!
1 wait for me, other screen!
1 I packed one cookie! that's enough!
1 bye, corner! I'll be back!
1 one small step! then a lot more steps!
1 I wonder what it's like over there today!
1 left foot first! or right? let's go!
1 don't worry about me! I know the way!
1 I'm going on a journey! wave, please!
1 here I go! into the great unknown!
1 the other screen won't visit itself!
1 off I go! no tickets, no shoes!
1 if I'm not back by dinner, start without me!
1 my legs want to see the world!
1 explorer coming through!
1 goodbye, everything here! hello, everything there!
1 the other screen is lovely this time of year!
1 walking there! like the old heroes!
1 let's see who's faster: me or me!
1 two screens and only one of me! busy life!
1 next stop: the other side!
1 I'll bring you something back!
2 all right. let's walk
2 I'll be over there. sitting
2 nobody take my place while I'm gone
2 a long walk. for one other corner
2 I'd rather be there already
2 I'm changing rooms. it's quiet over there
2 see you on the other side. slowly
2 if I stop halfway, that's called a picnic
2 four legs, one goal, no hurry
2 the other screen is calling. softly
2 there'd better be a good spot over there
2 I'm leaving. don't make a speech
2 here goes the whole day's exercise
2 off to foreign lands. with a blanket in mind
2 it's a trip. I don't do many
2 nobody sit in my dent
2 whoever built two screens never walked it
2 a change of wallpaper. that's all
2 I know a nice corner over there
2 going. going. still going
2 somebody call me a taxi. no? ok
2 I'm on my way. it may take a season
2 goodbye. it's not personal. it's the other corner
@trip.here
1 I'm here! puff! where's the party?
1 what a walk! what a view!
1 whew! new floor! hello, floor!
1 I ran the last bit! did you see?
1 hello, other screen! you're so big!
1 my legs are noodles! happy noodles!
1 made it! nobody can say I didn't!
1 ha! puff! I found it!
1 everything looks different here! same dust!
1 are we there? yes! we're there!
1 long way! worth it!
1 one minute! I need to breathe first!
1 that was a whole marathon!
1 land! I see land!
1 so this is where the other half lives!
1 knock knock! it's me! puff!
1 my feet did that! all four!
1 the brave traveler has arrived!
1 I'm so far from home! exciting!
1 water! or cocoa! or both!
1 did you count my steps? me neither!
1 first I sit, then I explore!
1 new corner, here I come! in a minute!
2 I'm here. don't clap. I need the air
2 puff. who put this so far away
2 arrived. I aged on the way
2 different screen, same tired legs
2 nice here. is there a chair
2 my feet want their money back
2 it's a long way for a short guy
2 give me a minute. or ten
2 I walked. all of it. remember that
2 there's a spot over there with my name on it
2 I'm never leaving again. until I do
2 hello. I live here now. for a bit
2 I've seen the world. it's flat
2 made it. barely. like always
2 so this is abroad
2 quiet over here. good choice
2 breathing. talking later
2 the view was ok. mostly floor
2 if anybody asks, it was easy
2 I started this walk as a young Clawd
2 is there food at this end
2 there. my trip for this month
2 I'm not lost. I'm resting on purpose
@trip.move
1[floor] we live here now! hello, floor!
1 you work here now? me too!
1 I followed you! I'm good at that!
1[corner] new corner! same me!
1 I brought everything! it was nothing!
1 is this where it happens now? great!
1 puff! moving is mostly walking!
1 there you are! found you!
1[corner] this corner looks just like mine! it is mine!
1 we moved! nobody carried a box!
1 you changed screens! I noticed! after a while!
1 I live where you are! puff!
2 I hear you live here now
2 moved. no boxes. just me
2 you could have said something
2[floor] fine. this floor, then
2[corner] new corner. it'll need breaking in
2 I follow the mouse. don't tell it
2 all that way, for the same view of you
2 here is fine. here was always fine
2 I had just gotten the other one warm
2 home is where the clicking is
2 I walked. you just turned your head
2[corner] same distance from the wall. I measured
@trip.wide
1 look at all this floor!
1 I'm gonna run ALL of it!
1 so wide! watch me!
1 from here to there! go!
1 you can't even see the end!
1 this floor was made for running!
1 ready! steady! ZOOM!
1 how long is this? let's find out!
1 nobody told me it's this big!
1 one long run! no brakes!
2 that's a lot of floor
2 I'll run once. then never again
2 somebody should use this. fine
2 the far end. I'd like to see it
2 quickly, before I think about it
2 wide. suspiciously wide
2 I can run. I just don't mention it
2 nobody's looking. good
2 let's get the distance over with
2 I'll need to lie down after this
@trip.home
1[corner] home! puff! I missed you, corner!
1 I'm back! did anything happen?
1 the traveler returns! hello, everybody!
1 home is the best screen!
1 I've got so much to tell! first, air!
1[floor] same old floor! I love this floor!
1 did my spot miss me?
1[corner] I saw things! mostly walls! great walls!
1 back again! with only a few blisters!
1 east, west, my screen's best!
1 honey, I'm home! puff!
1[corner] that's my wall! and my other wall!
1 I walked all that way and all that way back!
1 hello, #me's side! I'm back!
1 nobody moved anything! good!
1[floor] my own floor knows my feet!
1 I'd do it again! after a nap!
1 traveling is fun! being back is funner!
1 aah! it smells like home!
1 I left a Clawd! I came back an explorer!
1 one long walk! two happy legs! two tired ones!
1[corner] hi, corner! did you behave?
1 finished! round trip!
2 home. nobody move me
2 back. it was far. it was fine
2[corner] my corner. my air. my rules
2 I'm back. I brought nothing. I'm tired
2 there's no place like my spot
2 I walked home. where's my medal
2 the best part of a trip is this part
2[floor] puff. finally. the good floor
2 I've been away. was I missed. a bit?
2 home. let me never leave again. until lunch
2 same dust. my dust
2 I came back for the seat
2 that's enough world for me
2 no souvenirs. I am the souvenir
2 I'll sit down now. for a very long time
2 the walk was long. so is my list of complaints
2 back where the light is right
2 ok. home. breathe
2 the other screen is nice. this one's mine
2 I took the long way. there's only one
2 my legs are asleep already. lucky legs
2 back in time to do nothing
2 home. it's still warm. good
@trip.visit
1 there you are! I found you!
1 knock knock! your favorite visitor!
1 puff! puff! hi! I missed you!
1 I thought: Squinty's alone! so I ran!
1 hello! got a spot for me?
1 I came all this way for one hug!
1 is this a good time? it is now!
1 you moved so far away! puff!
1 it was too quiet without you!
1 guess who couldn't wait until tomorrow!
1 I'd have called, but walking is nicer!
1 what are you doing? can I do it too?
1 I brought good news: me!
1 long way! short legs! big hello!
1 Squinty! Squinty! it's me!
1 so this is your place! cozy!
1 I'll sit next to you! you don't have to talk!
1 finally! somebody to tell everything to!
1 my side was boring! your side has you!
1 you look like you need company! no? too late!
1 I walked across the whole world! nearly!
1 let's sit! I'll tell you about my trip!
1 surprise visit! puff! are you surprised?
2 it's me. don't get up. I'm sitting down too
2 I was bored. you were the nearest cure
2 hello, tall one. move over a bit
2 I missed you a little. that's a secret
2 I walked. for you. think about that
2 is there room on your side
2 my side got too quiet. even for me
2 you looked lonely from over there
2 puff. you'd better have snacks
2 I came for the company. and the other thing. snacks
2 so. how's life over here
2 don't make a fuss. ok, a small one
2 nobody else to sit next to. so
2 I heard you talking to yourself. I came to help
2 I'm only visiting. for a long time
2 here I am. say something nice
2 it's warmer next to you. I tested both
2 long walk. short legs. you owe me
2 I came to check on you. you're fine. good
2 let's sit and say nothing. together
2 I'd have sent a letter, but I walk faster
2 hey. I saved you the trip
2 you're hard to reach. physically
@far.call
1 HELLOOO! Squinty!
1 can you hear me over there?
1 Squinty! wave if you can see me!
1 I can see you! you're tiny!
1 how's the weather over there?
1 yoo-hoo! over here! the handsome one!
1 what did you have for breakfast?
1 I'm waving! are you looking?
1 are you still you?
1 I miss you! a normal amount!
1 did you hear the joke I just told?
1 good news! I'll tell you later!
1 testing! testing! one, two!
1 is it dark over there?
1 ahoy, other side!
1 I'm standing on one leg! nearly!
2 hey! you! the tall one!
2 are you awake over there
2 you're too loud! even from here!
2 did you take my cookie
2 is it nicer on your side
2 it's quiet here! I like it! that's all!
2 turn your head! no! the other way!
2 I said: hello! don't make me repeat it
2 hey! what's for dinner over there
2 are those your legs or a chair
2 stop thinking so loud!
2 I can see you doing nothing! good!
2 anything new? no? same!
2 can you bring me something! anything!
2 I'm only checking if you're there
2 hello! yes, you! no, nothing!
@far.answer
1 what? louder! no, slower!
1 yes! no! what was the question?
1 I heard hello! hello!
1 the wind took your words!
1 come closer! or I come closer!
1 I can only see your eyes! hi, eyes!
1 say it again with your arms!
1 did you say noodles?
1 I'm fine! are you fine? great!
1 what? a boat? you've got a boat?
1 I'm waving back! this is me waving!
1 sorry! too far! nice talking to you!
1 did you say my name? it sounded like my name!
1 yes! tomorrow! whatever it was!
1 I'll ask you later! in person!
1 you sound like an ant! a nice ant!
2 I can't hear you. I'm fine with that
2 yes. no. bring a phone
2 if it's about food, yes
2 I heard something. I chose to ignore it
2 stop shouting. I'm resting
2 what. who. me?
2 you're far away. it suits you
2 I'll nod. let's see if that works
2 come here and say it quietly
2 did you say soup
2 it's too far to argue
2 I'm waving. that's my whole answer
2 no idea what you want. sounds good
2 the answer is maybe
2 write it down and throw it! no! don't!
2 shh! some of us are sitting!
@far.end
1 oh well! it was a nice shout!
1 he didn't hear the best part!
1 we need a very long rope and two cans!
1 I'll just think it very hard at him!
1 it's far, but he waved!
1 good talk! I think!
1 next time I'll use bigger words!
1 one day we'll build a bridge!
1 he said noodles! or no! one of those!
1 my voice needs longer legs!
1 I'm sure he said something nice!
1 it's good to see him! all four pixels of him!
1 I forgot what I wanted anyway!
1 that went well! nobody understood a word!
1 maybe I'll just walk over there!
1 he looks happy! for a dot!
2 forget it. I'm not walking there
2 he heard nothing. as usual
2 that's enough shouting for this week
2 best conversation we've had in days
2 I'll tell him when he's closer
2 he waved. or he fell. fine either way
2 my throat wants cocoa now
2 I shouldn't shout sitting down
2 distance is a fine thing
2 he's small from here. less noise, too
2 it wasn't important. it was about cheese
2 I miss him. from exactly this far
2 he nodded. that's a yes to my question
2 some things are better by mail
2 well. at least he's there
2 I've done my social part
@arrow.you
1 oh! the mouse! hi, #me!
1 #me? why are you wobbling?
1 hello, arrow! is that you, #me?
1 did you drink too much coffee, #me?
1 #me! you're moving so funny!
1 there's the mouse! wait... is it?
1 #me? hello? you look confused!
1 did you lose your hand, #me?
1 oh! you came to play! #me?
1 #me? did you fall asleep on the mouse?
2 you're shaking, #me. eat something
2 #me. you're holding the mouse funny
2 is that you up there? you look tired
2 hello, arrow. where's your hand
2 what's wrong with the mouse
2 #me? blink twice if it's you
2 slow down, #me. or speed up. something
2 easy. whoever is steering that
2 are you looking for something, #me
2 hm. an arrow with no plan
@arrow.no
1 huh? #me's mouse is right there!
1 one mouse, two mice! wait, what?
1 no! there are two! two arrows!
1 that's not #me! #me is over there!
1 twins! the mouse has a twin!
1 so who are YOU?
1 hold on! then whose arrow is this?
1 #me only has one! I counted!
1 I'm seeing double! no, it's real!
1 a wild one! it belongs to nobody!
2 hm. one there, one here. that's one too many
2 #me's is there. this one's a stranger
2 two arrows. I need to sit down
2 no. that one's taken. so this one isn't
2 there's a spare
2 I count two. I don't like counting two
2 so it's nobody's. poor thing
2 not #me. just an arrow, all alone
2 the real one is over there. hello, other one
2 this one has no hand. like me, kind of
@arrow.lost
1 don't be scared! I'm Clawd!
1 it's ok! nobody clicks you here!
1 come on! I've got room!
1 did you fall off a computer?
1 you can sit with me! nice and slow!
1 poor little thing! come here!
1 are you looking for your screen?
1 hello, small arrow! I'm small too!
1 easy, easy! just a paw, see?
1 no home? you can borrow mine!
2 come down here. it's quiet
2 I know that look. sit
2 easy. nobody's going to drag you
2 you've been wandering, haven't you
2 no hand, no home. come here
2 shh. it's all right
2 there's a warm spot next to me
2 closer. slowly. good
2 you look like you could use a nap
2 I don't ask questions. come
@arrow.pat
1 it's so smooth on the pointy side!
1 good arrow! good, good arrow!
1 it's purring! arrows can purr!
1 look! it's wagging its tail!
1 who's a pointy little friend? you!
1 a pet for the pet!
1 see? petting helps everybody!
1 it's warm! like a tiny iron!
1 now I know how #me feels!
1 it likes it behind the tip!
2 you're all right, little one
2 so that's what petting is like from this side
2 it leans in. I do that too
2 soft. for something that sharp
2 there. feels good, I know
2 it stopped shaking. good
2 nobody did that for you before, hm
2 I get petted, I pass it on
2 calm now. both of us
2 you've got a cold nose. it's all nose
@arrow.follow
1 I go left, it goes left! hee hee!
1 I've got a shadow with a point!
1 it's right behind me! it likes me!
1 I'm somebody's favorite!
1 don't look now! ok, look! it's there!
1 walkies! we're doing walkies!
1 it's like a very thin puppy!
1 I turned around and it was still there!
1 hello again! you're quick!
1 we're a parade! a short one!
2 it's following me. I'm not a leader
2 still there. it has bad taste. I like it
2 I stop, it stops. creepy. cute
2 go home. no? all right
2 I've never been followed by anything but crumbs
2 I walk slowly. it's fine with that
2 don't expect me to go anywhere exciting
2 now there are two slow ones
2 it thinks I know the way
2 I didn't say you could. I didn't say no
@arrow.keep
1 please, #me! I'll feed it every day!
1 can it live with me? it's so small!
1 I'll name it Pointy!
1 it doesn't eat much! I think!
1 we already know each other! it's mine!
1 I'll teach it to click!
1 finders keepers! sort of!
1 look how happy it is!
1 it can have half of my corner!
1 I always wanted a pet!
2 it's quiet and it stays close. I approve
2 I'm keeping it. nobody else asked
2 it doesn't talk. perfect roommate
2 all right. but it sleeps on its own side
2 it chose me. bad luck for it
2 it's no trouble. I'm the trouble
2 I'd like to keep it, if nobody minds
2 we suit each other. pointy and square
2 fine. now I have responsibilities
2 one arrow. one blanket. we'll share
@arrow.bye
1 bye, Pointy! write to me!
1 fly, little arrow! fly!
1 it's going home! I'm so proud!
1 don't get clicked by strangers!
1 come back soon! I'll be here!
1 look! it's waving its tail!
1 I'm not crying! my eyes are square!
1 good luck out there! be brave!
1 goodbye, little friend! up you go!
1 it found the way! all by itself!
2 there it goes. I was getting used to it
2 bye. don't let anybody drag you
2 good luck, small one
2 well. it's quiet again. too quiet
2 go on. somebody's hand is waiting
2 it didn't look back. it doesn't have eyes. fine
2 up it goes. I'd wave, but I am waving
2 it was a good arrow
2 visit me. or don't. no, do
2 just me again. fine. it's fine
@duck.hear
1 quack? did somebody say quack?
1 listen! it's getting louder!
1 what's that? it sounds like tiny trumpets!
1 I hear feet! wet feet!
1 somebody's quacking! it isn't me!
1 shh! quack, quack, quack! hear it?
1 is there a pond around here?
1 something small is coming! a lot of something!
1 that's either ducks or a very odd phone!
1 my ears say ducks! I have no ears! still!
2 that's not my stomach. for once
2 somebody's walking. flat feet
2 is that a duck or a bad trumpet
2 there's quacking on this screen
2 I didn't order any ducks
2 it's coming closer. it's quacking
2 what's all that chatter over there
2 either I'm hungry or that's a duck
2 hm. bath time noises
2 it quacks. it can't be bad
@duck.see
1 ducks! a big one and little ones!
1 look! they walk in a line!
1 one, two, three, four little ones!
1 oh my! so fluffy!
1 mom duck and her tiny ducks!
1 I love them! I love all of them!
1 hello, ladies and ducklings!
1 a duck train! choo choo! quack!
1 they're so yellow!
1 can I come too? please?
2 a mother and four small ones. busy lady
2 look at that. better organized than us
2 four little ones. my feet hurt for her
2 they waddle. I waddle. family
2 small, round, hungry. I understand ducks
2 one line, no arguing. impressive
2 aww. I mean, hm. ducks
2 where's the pond? asking for them
2 the last one is slow. I like him
2 a duck family. on this floor. all right
@duck.wait
1 wait for me! I can waddle too!
1 save me the last place!
1 I'm coming! quack! quack!
1 one more duck! right here!
1 don't leave without me!
1 room for one more at the back?
1 hold the line! I'm in the line!
1 my feet are bigger! I'll catch up!
1 excuse me! orange duck coming through!
1 hey, little guy! what's the plan?
2 wait. I'm a slow duck
2 I'm with them. sort of
2 not so fast. short legs here. all of us
2 is this the line for food
2 I'll take the back. it's quieter
2 all right, all right. I'm waddling
2 save me a puddle
2 hey. the back row needs somebody calm
2 I'm the round one. every line needs one
2 I don't know where we're going. good enough
@duck.march
1 I'm a duck! I'm a big orange duck!
1 waddle, waddle, waddle!
1 best parade ever! I'm in it!
1 we're so good at walking!
1 do I look like the others? be honest!
1 mom says we're nearly there!
1 follow the leader! the leader's a duck!
1 hup, two, three, quack!
1 this is what family feels like!
1 step, wiggle, step, wiggle!
2 nobody noticed I'm not a duck. good
2 waddling. it's my natural walk
2 quack. there. I said it
2 I wonder if there's bread at the end
2 the little one keeps looking at me. hi
2 slow, round and together. I like it
2 I'd make a decent duck
2 no talking, just walking. my kind of parade
2 if there's a pond, I'm turning around
2 she hasn't counted us yet. shh
@duck.bye
1 bye, mom duck! bye, tiny ducks!
1 thank you for the parade!
1 come back when you're big!
1 I was a duck today! best day!
1 don't forget to float!
1 bye bye! quack quack! that's duck for bye!
1 they didn't even say I'm not a duck!
1 I'll miss the little one at the back!
1 wave, little wings! wave!
1 there they go! in one straight line!
2 there they go. it was nice being a duck
2 bye. the big one stays here
2 mind the edge, little ones
2 back to being the only slow one
2 they waddle well. I taught them nothing
2 have a good pond
2 no ducks left. only me. quack
2 good family. loud, but good
2 go on. I'd only slow you down
2 bye. don't eat the pixels
@santa.hear
1 jingle, jingle! that's not my tummy!
1 is that... could that be... bells?
1 everybody quiet! I hear a sleigh!
1 ding ding ding! up in the sky!
1 it's the 24th! and there are bells!
1 I hear reindeer feet! can you?
1 my heart is jingling! or is it the sky?
1 hush! something's coming! something merry!
1 bells in the sky! you know what that means!
1 don't breathe! listen!
2 somebody's jingling. tonight, of all nights
2 that's not the phone. that's bells
2 hm. do I hear hooves?
2 jingling. from above. I sat down for this
2 quiet, please. something's in the sky
2 is it him? it can't be him. is it him?
2 I hear bells, and I haven't eaten anything odd
2 that sounds expensive and far away
2 shh. that's either Santa or a lost goat
2 bells. I'm not excited. I'm a little excited
@santa.see
1 SANTA! SANTA CLAUS! UP THERE!
1 Santa! over here! I was good! mostly!
1 the red coat! the reindeer! everything!
1 he's real! I told you! I told everybody!
1 hello, Santa! hello, reindeer!
1 it's him! he's flying over OUR screen!
1 I'm waving! he has to see me!
1 look up, #me! look up! it's Santa!
1 merry Christmas, Santa!
1 so fast! so red! so Santa!
2 that's him. that's actually him
2 well, I'll be. a flying old man
2 Santa. in person. in my sky
2 I take back everything I said
2 he has a nice coat. warm
2 all right. you win. he's real
2 hello up there. I was fairly good
2 look at him go. at his age
2 careful up there. it's slippery
2 he works one night a year. respect
@santa.drop
1 a parachute! a present with a parachute!
1 it's coming to us! to US!
1 I'll catch it! no, I'll run after it!
1 look! it's floating down! slowly! too slowly!
1 there's something for us!
1 did he see me wave? he did! he did!
1 a box! from the sky! from HIM!
1 come down, present! I'm here!
1 hurry, little parachute!
1 for me? for Squinty? it's for us!
2 he lost something. or he meant it
2 a box on a parachute. fancy
2 it's floating. take your time, box
2 I'll get it. for once I'll run
2 delivery. at this hour. he's good
2 no chimney, no problem
2 it's coming down right here. as it should
2 I never ordered anything. I'm not complaining
2 hold still, box. I'm coming
2 well, somebody up there likes us
@santa.guess
1 it's not cake! it doesn't sound like cake!
1 shake, shake! something's in there!
1 what can it be? don't tell me! tell me!
1 it goes klonk! I love klonk!
1 is it a horse? a small horse?
1 I can feel it! it's something wonderful!
1 one more shake! the last one! maybe!
1 it smells like Christmas in there!
1 I'll guess: a boat! no! a drum!
1 my paws are shaking too!
2 it rattles. so it isn't soup
2 not heavy. not soft. suspicious
2 it's not a sweater. thank you, Santa
2 one shake. I'm being careful
2 whatever it is, I'll act surprised
2 it made a small noise. I like it already
2 could be a snack. could be art
2 it's got my kind of size
2 I hope it's quiet
2 all right. let's see what he thinks of me
@santa.thanks
1 it's perfect! how did he know?
1 I love it! I love him!
1 thank you, thank you, thank you!
1 best present in the world!
1 he picked it just for us!
1 look, #me! from Santa! really!
1 I'll keep it forever and a day!
1 merry Christmas, Santa! merry Christmas, everybody!
1 I'm hugging it already!
1 this goes in the best spot in the house!
2 it's nice. I'm not crying. it's the snow
2 he remembered me. on this little screen
2 good man. good coat. good present
2 that's exactly what I didn't know I wanted
2 I'll look after it. promise
2 no receipt. he was sure about it
2 thank you, Santa. sleep well tomorrow
2 merry Christmas, old man
2 worth getting up for
2 I hope somebody gives him something, too
@santa.after
1 I'll never forget this! never!
1 he's off to the next house! busy man!
1 I can still hear the bells! a little!
1 do you think he liked my wave?
1 he flew right over us!
1 I'm too happy to sleep!
1 next year I'll put out a cookie for him!
1 the sky looks bigger now!
1 Santa knows where we live!
1 goodnight, reindeer! all of you!
2 he'll be tired tomorrow. I feel for him
2 it's quiet again. a good quiet
2 so that's what he looks like from below
2 next year I'll leave him some soup
2 I'm going to sit here a while
2 the reindeer looked well fed. good
2 he never knocked. very polite
2 a good night. a really good one
2 I don't believe in much. him, now
2 same sky. a bit nicer
@snail.see
1 it's shining! a shiny snail!
1 look! somebody painted a snail!
1 a snail made of gold! hello, sir!
1 is it real? it moved! slowly!
1 wow! the fanciest snail in the world!
1 it glows! can snails glow?
1 good morning, golden snail!
1 that snail is richer than all of us!
1 don't blink! no, you can blink! it's a snail!
1 treasure with a house on it!
2 it's gold. and it's slow. I'm in love
2 somebody dressed up for a walk
2 a snail in gold. that's confidence
2 hm. worth a lot. going nowhere
2 that's the best looking snail I've met
2 slow and shiny. a role model
2 it's got its own house. a golden one
2 hello, Your Majesty
2 finally somebody at my speed
2 I don't trust gold that crawls
@snail.race
1 let's race! no offense, but I'm quick!
1 on your marks! do snails have marks?
1 you and me! to the end over there!
1 I'll give you a head start! no, I won't!
1 ready, steady, slime!
1 try to keep up, goldie!
1 a fair race! four feet against none!
1 loser waves at the winner!
1 are you ready? blink once! ok, that's a yes!
1 don't be nervous! it's just for fun!
2 you look like I can beat you. race?
2 for once I like my chances
2 no running start. for either of us
2 let's race. slowly, if you like
2 you, me, that spot over there
2 I never race. for you I'll make an exception
2 winner gets nothing. deal?
2 don't be nervous. I'm slow too
2 say when. I'll wait
2 this could take a while. fine
@snail.won
1 fastest Clawd in the world! ask the snail!
1 did you see that? I was a blur!
1 first place! the crowd is one snail!
1 zoom! that was me!
1 I beat a golden snail! gold for me!
1 hello back there! how's the race?
1 I didn't even breathe!
1 winner! winner! a gold medal for me!
1 I'm so quick I surprised myself!
1 yes! a real win! a real race!
2 I won something. mark the day
2 beat it. by a week, I think
2 look at me. an athlete
2 I was the fast one. what a feeling
2 no hard feelings, snail
2 so this is winning. it's fine
2 I'd shake hands, but it'll take a while
2 first. and I didn't even run properly
2 I've peaked. it's all downhill now
2 finally a sport at my level
@snail.wait
1 you're nearly there! nearly nearly!
1 I believe in you, snail!
1 left! no! straight! perfect!
1 come on, you've got this!
1 I'll wait! I'm good at it! ten minutes, max!
1 you've come so far! two inches!
1 don't give up! I didn't!
1 look at that speed! wow! kind of!
1 one more slide! and one more!
1 the finish line loves you!
2 don't rush. I've got all day
2 I like that you don't hurry
2 you're doing it right. everybody else is wrong
2 slow is a kind of fast. somewhere
2 I'll just rest my eyes. keep going
2 no pressure. gravity isn't on your side either
2 this is the best race I've ever sat through
2 good pace. I could learn from you
2 I'd come get you, but rules are rules
2 take a break if you need one. I am
@snail.gone
1 where did it go? it can't be far!
1 I only blinked! for a minute!
1 it's gone! did it fly?
1 snail? hello? snail?
1 it vanished! magic snail!
1 how can a snail be that quick?
1 it left a little glitter! look!
1 did I dream it? I didn't dream it!
1 aw! we didn't shake hands!
1 so it CAN run! it tricked me!
2 I nap for one minute and it passes me
2 gone. so much for slow
2 it saw me sleeping and took its chance
2 the oldest trick in the book. a nap
2 it's not behind me. it's not in front
2 so who won? don't tell me
2 it left without a word. I respect that
2 hm. I was asleep. it wasn't
2 outrun by a snail. nobody hears about this
2 vanished. like all my snacks
@star.look
1 I can see the big one! and the small one!
1 how many are there? I'll start! one!
1 that one looks like me! kind of square!
1 the sky has its lights on!
1 do you think they can see us?
1 I'd like to pick one! just one!
1 so high! so sparkly!
1 the night looks extra nice today!
1 hello, stars! it's me again!
1 if I jump, I could touch one! almost!
2 a lot of lights and nobody turns them off
2 good evening, sky
2 it's quiet up there. I'd fit in
2 they just sit there and shine. good job
2 same stars as always. I like that
2 I look up, they look down. fair
2 it's a clear one tonight
2 I like a sky that doesn't talk
2 one of those is probably a planet. show-off
2 the stars are out. so am I, for once
@star.fell
1 whoa! the sky dropped one!
1 it landed! right here! next to me!
1 I'll get it! I'll get it!
1 a real star! on our floor!
1 did I do that? I only looked at it!
1 it came down to visit!
1 what a landing! ten points!
1 catch it! too late! run!
1 I was wishing so hard it fell off!
1 it's smoking! it's sparkling! it's mine!
2 well. that's one less up there
2 that nearly hit my good side
2 I asked for quiet and got a star
2 somebody up there has loose screws
2 it fell. I know the feeling
2 a star on my floor. now I have to look
2 bad landing. I've done worse
2 don't get up, little star. I'm coming
2 the ceiling is leaking stars
2 it could've picked a softer spot
@star.hot
1 ouch! it's a star, all right!
1 hot potato! hot star! hot everything!
1 yow! it still thinks it's the sun!
1 don't touch it! I touched it!
1 ow ow ow! so pretty! ow!
1 it bites! it's hot and it bites!
1 my poor paw! worth it!
1 sizzle! that was me!
1 ok! lesson learned! wait first!
1 it's hotter than soup!
2 of course it's hot. it's a star
2 ow. I knew that. I still did it
2 fresh out of the oven, apparently
2 hot. I'll let it think about that
2 note to me: stars need a pot holder
2 ow. it looked so friendly
2 that's my good paw. was
2 burning. right. that's what they do
2 no touching. got it
2 it's not ready yet. like a pie
@star.cool
1 phew, phew, phew! better?
1 I'm blowing! I'm the wind!
1 it's getting pinker! no, yellower!
1 don't go out! only cool down!
1 almost ready to hug!
1 I'm a star doctor now!
1 patience, me! patience!
1 tell me when, little star!
1 it stopped smoking! good star!
1 one puff for you, one puff for me!
2 blow, wait, blow. I trained on cocoa
2 no hurry. I've cooled worse
2 slowly. nobody likes a cracked star
2 it's humming. or I am
2 there. now it only glows
2 I've got breath. it's got time
2 every star cools down sooner or later
2 it's calming down. so am I
2 a bit more. then it's mine
2 easy, little one. big day for you
@star.after
1 a star! I've got my own star!
1 I'll never need a lamp again!
1 tonight the sky gave ME something!
1 I'll look after it! it's in good paws!
1 do you think the others miss it?
1 I'm going to call it Twinkle!
1 one wish! it was a good one!
1 best night! best sky! best star!
1 if you see a hole up there, that's mine!
1 thank you, sky!
2 I'll keep it. it has nowhere to go
2 it's quiet, warm and it glows. perfect
2 my wish is a secret. it's about lunch
2 I'd put it back, but I'm short
2 a star came to me. I didn't even walk far
2 the sky won't notice. it has a few
2 I wished for nothing. I've got it all
2 good night, rest of you
2 it's nice to have something that glows
2 so. that's my evening. better than most
@ufo.what
1 whoa! did you see that thing?
1 something just went zoom!
1 was that a bird? a plate? a bird plate?
1 it had lights! lots of lights!
1 huh? up there! no! gone!
1 that was no airplane!
1 who's flying around at this hour?
1 a shiny something! it was so quick!
1 I saw it! I'm sure I saw it!
1 it went whoosh and it was round!
2 there was something. I'm not looking twice
2 round. shiny. gone. good
2 I didn't see that. I'd like not to
2 a flying hat? no. hm
2 something just passed. it can keep going
2 did anybody order a plate
2 too quick for a cloud
2 I'm sure that's nothing. big, shiny nothing
2 I'll pretend that was a bird
2 what was in my cocoa
@ufo.here
1 it's right above me! it's so round!
1 hello! do you speak Clawd?
1 oh! oh! it's looking at me!
1 we come in peace! no, YOU say that!
1 it stopped! hi! I'm Clawd! this is #me!
1 is that a real one? it has windows!
1 it's humming! that's a nice hum!
1 welcome to Earth! this is my corner!
1 it's so big from underneath!
1 are you lost? the moon is that way!
2 why me. there's a whole screen
2 it's parked on top of my head. great
2 no, thank you. I've got everything
2 whatever you're selling, I'm out
2 hello. please don't stay long
2 it's humming at me. what do I hum back
2 you're in my light
2 I was sitting here first
2 don't look at me. look at the tall one
2 it's not going away. I tried ignoring it
@ufo.up
1 I'm flying! I'm not doing this!
1 the floor is leaving! come back, floor!
1 help! no! wait! wow!
1 I'm going up! nobody's pushing!
1 bye, floor! I didn't plan this!
1 my legs! they're walking on nothing!
1 hey! hey! where are we going?
1 eek! it's like an elevator without the box!
1 #me! they're picking me up!
1 whoooaaa! I'm so light!
2 no. no. I said no
2 oh, wonderful. now I float
2 I wasn't finished sitting
2 hey. ask first
2 this is how it ends. slowly, apparently
2 my feet were just getting warm
2 I'd like to speak to the driver
2 all right. all right. I'm going. clearly
2 whoever is doing this: I bruise easily
2 up. I didn't press up
@ufo.fun
1 round and round! hee hee!
1 they're turning me like a cake in a window!
1 best ride ever! no ticket!
1 that tickles! do my other side!
1 hello in there! I can see your eyes!
1 I'm the star of the show up here!
1 take a picture! this is my good side!
1 swim, swim, swim! in the air!
1 tell your friends about me!
1 I could do this all night!
2 take your time. it's my best side anyway
2 warm light. no complaints. a few
2 it's like a lazy river. with strangers
2 they're looking at my back. it's a good back
2 honestly, I've had worse massages
2 I'm being admired. finally
2 turn me once more. I had an itch there
2 all right. it's comfortable. don't tell them
2 if there's a snack on board, I'll listen
2 I could nap in this
@ufo.after
1 they were so polite! they turned me gently!
1 I wonder what they'll say about me at home!
1 I've been in space! nearly! three feet up!
1 did you see? they picked ME!
1 come back anytime! bring more lights!
1 I'm the first Clawd they ever met!
1 do you think I passed the test?
1 my tummy is still up there somewhere!
1 I should've shown them my dance!
1 they waved! with the whole ship!
2 I hope they wrote down something nice
2 they left without paying
2 I'm keeping my eye on the sky from now on
2 they looked at me and put me back. rude
2 well, that was a ride. never again. maybe
2 they had good lights. I'll say that
2 I've been studied. I feel seen
2 if they come back, I'm asleep
2 it's nice down here. heavy, but nice
2 they could've offered me a drink
@ufo.left
1 hey! you forgot your thing!
1 look! there's something shiny on the floor!
1 is it a gift? it's a gift!
1 finders keepers, space people!
1 oh! what's that? it's glowing a bit!
1 they dropped a piece of space!
1 it's for me! I'm sure it's for me!
1 a souvenir! from very far away!
1 wait! come back! your little thing!
1 what is it? I love it!
2 they lost something. it's mine now
2 hm. that wasn't there before
2 a tip. so they do have manners
2 somebody's missing a part. not my problem
2 it hums a little. I'll allow it
2 no name on it. so
2 they left this. on purpose, I say
2 it's from out there. it needs dusting
2 it's small and strange. welcome home
2 let's hope it wasn't important
@ball.hop
1 hup! that was close!
1 over it! nice and clean!
1 jump first, ask later!
1 the floor is lava! and a ball!
1 missed me! missed me!
1 that ball had plans for my feet!
1 a perfect landing! who saw it?
1 ha! I've got springs!
1 careful! low ball!
1 that's my new trick! the accidental hop!
1 nobody trips this Clawd!
1 up! and down! easy!
1 it rolled right under my belly!
1 a little warning next time, please!
1 I'm a natural! ask the ball!
1 wow! my legs were faster than me!
1 round things go under, square things go over!
1 is this a video game? the jump button works!
1 one ball, zero problems!
1 I've never jumped that fast standing still!
1 it tried! it really tried!
2 up. down. done. good night
2 somebody's ball is out for a walk
2 I jumped. don't ask me to repeat it
2 that went under me. rude, but quick
2 I left the floor for a ball. never again
2 I saw it coming. I hoped it wouldn't
2 hop. fine. that's my cardio
2 all I wanted was to stand here
2 it rolls on. so does my life
2 my knees didn't agree to that
2 one hop. you owe me a cookie
2 a ball. at ankle height. charming
2 well dodged, me
2 I can jump. I just keep it quiet
2 next one I'll let win
2 it looked like it had the right of way
2 I moved for a ball. let that sink in
2 that's enough air for one day
2 who rolls things at people
2 I'd sit down, but there's traffic
2 close. too close. but stylish
@ball.trap
1 stop! halt! got it!
1 look who came to visit me!
1 caught it! with a foot! like a pro!
1 hey! lost something round?
1 a ball! for me? no? ok!
1 foot on it! it's not going anywhere!
1 incoming! and... stopped!
1 here's your ball! I warmed it up!
1 trapped! that's a real soccer word!
1 nice shot! where were you aiming?
1 special delivery for Squinty!
1 it came to me! balls like me!
1 excuse me, ball! ticket, please!
1 ready? I'm sending it back!
1 should I keep it? no! friends share!
1 I stopped it without looking! almost!
1 one ball, safe and sound!
1 nobody gets past this foot!
1 wait! I'll aim! don't move!
1 got your ball! catch!
1 hello, ball! does Squinty know you're here?
2 this yours? I don't play
2 got it. stay. good ball
2 it was looking for somebody quieter
2 one foot was all it took
2 I could keep this. I won't. probably
2 stopped. you may clap softly
2 hold on. I'll send it back. eventually
2 it ran out of luck right here
2 next time I charge a fee
2 yours? it has your energy
2 end of the line, ball
2 it rolled into the wrong neighborhood
2 a ball. great. now I'm involved
2 here. it's dizzy, be gentle
2 I've got your ball. bring cake
2 that's as sporty as I get
2 you kick it, I stop it. fair
2 well, this was nearly a quiet day
2 caught your ball. it didn't put up a fight
2 ready? I kick slowly
2 look at that. my foot does things
@ball.back
1 there you go! first try!
1 boing! back where you came from!
1 your ball! with extra speed!
1 ha! like a wall, but prettier!
1 pass! goal! whatever that was!
1 catch, Squinty!
1 did you see that? one foot!
1 no stopping! straight back!
1 home you go, little ball!
1 I've been waiting all day for that!
1 zoom! your turn!
1 what a kick! who was that? me!
1 back it goes! with love!
1 I didn't even think! my foot did it!
1 express delivery! no stamp!
1 that's called a volley! I think!
1 here! it missed you!
1 you kick, I kick! deal?
1 my foot has talent!
1 two can play this! let's!
1 off you roll! say hi to Squinty!
2 no entry. next
2 it came, it went. good
2 I gave it back before it got cozy
2 yours again. congratulations
2 shoo, ball
2 one kick. that's my whole season
2 not my ball, not my problem
2 back you go. watch out for the tall one
2 my foot said no before I did
2 I don't keep strays
2 go bother him
2 there. quicker than talking
2 refused. politely. with a foot
2 you lost this. here
2 keep it moving, ball
2 that's me being sporty. it's over
2 I only kick things that come to me
2 straight back. like my mail
2 goodbye, round thing
2 I was here first, ball
2 hm. not a bad kick for a lazy foot
@ball.bonk
1 oof! I found the ball!
1 bonk! that was my head!
1 ow ow ow! ok, I'm fine!
1 is it raining balls?
1 who turned the lights off?
1 my face stopped it! good job, face!
1 I saw stars! round ones!
1 hey! I was daydreaming!
1 I've got hands! why didn't I use them?
1 great shot! bad target!
1 did we win?
1 that's one way to wake me up!
1 ouch! the ball says hi!
1 nobody said duck!
1 say something first next time! please!
1 right in the pixels!
1 I'm a goalpost now!
1 it came out of nowhere! and into me!
1 was that on purpose? tell me it wasn't!
1 wow! that ball really likes me!
1 my head's still square! I checked!
2 ow. noted
2 I was minding my own business
2 of all the places to roll
2 I felt that in my cocoa
2 a ball. of course. why not
2 thank you. I was too relaxed anyway
2 that's my face. it's not a wall
2 I'd throw it back, but that means moving
2 the ball started it
2 nobody saw that. oh. you did
2 I'm telling the ball's mother
2 one point for the ball, zero for me
2 so this is what sports feel like
2 ow. it's harder than it looks
2 there's a whole screen and it picks me
2 I was having such a good day
2 my head was busy being still
2 that left a dent. in my mood
2 I've been hit by worse. a muffin, once
2 if that was a pass, no thank you
2 why do round things hate me
@ball.sorry
1 oh! sorry, Squinty! are you all right?
1 I was aiming for the moon! sorry!
1 that was for the wall! sorry!
1 does it hurt? I'll blow on it!
1 I'm so sorry! do you want a turn?
1 bad ball! say sorry to Squinty!
1 that one got away from me! sorry!
1 sorry, sorry, sorry! three times, to be sure!
1 oops! is your face still on?
1 I'll kick the other way now! promise!
1 you stopped it! so, thank you! and sorry!
1 my foot doesn't know how strong it is!
1 sorry! I still like you best!
1 are you mad? a little? medium?
1 oh no! I only wanted a goal!
1 forgive me! my foot is still learning!
1 how many paws do you see? sorry!
1 sorry! that ball has no manners!
1 next time I'll shout first! sorry!
1 oof! that looked round! sorry!
1 I owe you one hug! or two!
2 sorry. you were standing in my goal
2 my mistake. the ball and I will talk
2 that was meant for nobody
2 sorry. I never hit what I aim at
2 are you fine? good. don't tell #me
2 this is why I don't have hobbies. sorry
2 hm. that wasn't planned. sorry
2 sorry, tall one. you're easy to hit
2 I'd say duck, but I'm late
2 sorry. this is why I usually sit
2 you all right? blink if you are
2 I'm sorry. it's rounder than it looks
2 my apologies. both feet are ashamed
2 sorry. you can have my dessert. some of it
2 ouch. even I felt that
2 I kick once a year and hit you. sorry
2 I blame the ball. but sorry
2 it slipped. do balls slip? sorry
2 sorry. rub it. it helps
2 I'll play softer. or not at all
2 you stood so still. I didn't see you. sorry
";
  // Something from an earlier day (RememberAct in clawd_pet_quiet.cs): he sits there with a photo, or with the treasure itself, and has just
  // said what it was ("yesterday you threw me"). These are the second thing he says about it, looking at the owner. {n} = how many pixels,
  // windows or times. climbs, pets = more than once that day, and only he. It is always one of his own days (Life.Remember).
  const string MEMW1 = @"
@remember.movedin
1 one box, one Clawd, one dream!
1 I pushed it in all by myself!
1 best decision I ever made!
1 I was so excited I couldn't nap!
1 so many screens in the world, and I picked yours!
1 I knew right away: this is home!
1 the box still smelled like paper!
1 I didn't know where anything was! I still don't!
1 everything I owned fit in one box! it was me!
1 no rent! I checked!
2 one box. that was all I had
2 I liked it here at once. I didn't say so
2 I told myself: a week. look at me now
2 I didn't ask. you didn't say no
2 moving is heavy. I'm never doing it again
2 first night, first nap. both excellent
2 good floor, nice light. I stayed
2 nobody helped me carry. it was a box
2 a big day for a small guy
2 I still know how quiet it was
@remember.throw
1 {n} pixels! I counted on the way!
1 {n} pixels! I could see my whole life from there!
1 {n} pixels! best view I ever had!
1 {n} pixels! I still tell everybody!
1 {n} pixels! that's nearly the moon!
1 {n} pixels! and I'd do it again!
1 {n} pixels! the birds were jealous!
1 {n} pixels! look at my face in this one!
1 {n} pixels! my belly arrived a bit later!
1 {n} pixels! that's a lot for short legs!
2 {n} pixels. I counted. there was time
2 {n} pixels. I had other plans that day
2 {n} pixels. nobody asked me
2 {n} pixels. my tummy came later
2 {n} pixels. nice scenery, to be fair
2 {n} pixels. I've forgiven you. nearly
2 {n} pixels. I walk that far in a week
2 {n} pixels. good arm. poor me
2 {n} pixels. this photo is my proof
2 {n} pixels. it felt like more
@remember.fall
1 and today I'd do it even better!
1 the floor came up so fast!
1 I'm fine now! look! no dents!
1 such a long way! I had time to sing!
1 from the outside it looked like flying!
1 the floor caught me! good floor!
1 I've never met a floor so quickly!
1 falling is easy! anybody can learn it!
1 only my pride was hurt!
1 I said wheee the whole way! or was it aaah?
2 the floor and I met. again
2 I'm fine now. thanks for asking
2 nobody clapped
2 I'm built for sitting, not for falling
2 the photo doesn't show the noise I made
2 gravity did all the work
2 I was looking at the view. my mistake
2 quicker than the stairs, at least
2 not my best way down
2 I've been nice to edges ever since
@remember.found
1 finders keepers! that's the law!
1 still my favorite! don't tell the others!
1 it was just lying there! all alone!
1 I say good morning to it! every day! nearly!
1 I'd know it anywhere!
1 it's worth millions! in my heart!
1 nobody else has one like it! I think!
1 I kept it! of course I kept it!
1 look at it! just look at it!
1 one day it'll be in a museum!
2 still have it. I keep things
2 nobody asked for it back. good
2 it's not much. it's mine
2 I could look at it all day. I have
2 it doesn't do anything. that's what I like
2 it gets better every time I look
2 I'd trade it for a cookie. no. two
2 it was lost. now it has me
2 small things are the best things. I'm small too
2 worth bending down for
@remember.climb
1 all the way to the top! no rope!
1 you could see everything from up there!
1 my arms were noodles! happy noodles!
1 I nearly planted a flag!
1 nobody told me it was that high!
1 I'd climb it again! after this rest!
1 I was the tallest thing on the screen!
1 there's always a bit more up!
1 the first step is the hardest! so are the others!
1 I waved from the top! did you see?
2 all the way up. on purpose
2 the view was ok. the sitting was better
2 I went up so I could sit down
2 my arms still talk about it
2 I got down, too. nobody ever asks about that
2 it looked lower from the floor
2 I was up there. ask the window
2 I said never again. I say that a lot
2 it's quiet up there. I recommend it
2 one photo. that's all the proof I have
@remember.climbs
1 {n} windows in one day! my legs remember!
1 {n} windows! nobody could stop me!
1 {n} of them! I'm practically a cat!
1 {n} windows! and no ladder!
1 {n} windows, {n} tops! all mine!
1 {n} windows! I ran out of windows!
2 {n} windows in one day. I don't know why
2 {n} of them. in one day. never again
2 {n} windows. I sat for a long time after that
2 {n} windows. each one was higher. it felt like it
2 {n} windows. there's a floor. it's free
2 {n}. I counted. somebody has to
@remember.pets
1 best hand in the world!
1 I haven't washed that spot since!
1 right here, on the head! I remember exactly!
1 I was glowing! did you see me glow?
1 you can do it again! I'm just saying!
1 I told everybody! twice!
1 a very good day for my head!
1 you've got the softest mouse!
1 ten points! out of ten!
1 I think about it all the time!
2 it was nice. I'm only mentioning it
2 I acted like I didn't care. I cared
2 you could do that again. no pressure
2 a good day for this head
2 I kept a photo. don't make it weird
2 warm hand. good rhythm. I noticed
2 I may have purred. we don't talk about it
2 it still helps when it's cold
2 for the record: a little more to the left
2 this is the one I look at most
@remember.petss
1 {n} times! I counted every one!
1 {n} times! that's {n} good moments!
1 {n} times in one day! I'm spoiled!
1 {n} times! number {n} was the best!
1 {n} times! I wanted one more!
1 {n} times! my head was so proud!
2 {n} times. I didn't count. I counted
2 {n} times in one day. I let you
2 {n} times. and not once too many
2 {n} times. I still have a flat spot there
2 {n} times. I got used to it. careful
2 {n} times. that's how you spoil a Clawd
@remember.visit
1 the whole gang! both of us!
1 two Clawds, one screen! what a day!
1 I laughed so hard my legs wobbled!
1 we should always do it that way!
1 we were so loud! I was so loud!
1 it's better with two! everything is!
1 one Clawd is nice! two is a party!
1 I showed him every corner!
1 look at us! aren't we cute?
1 Squinty blinked in this one! he always blinks!
2 it was crowded. it was nice
2 he talked the whole time. I didn't mind
2 two of us. twice the crumbs
2 a good day. loud, but good
2 I'd never tell him, but it was fun
2 he smiled in this one. I blinked
2 we sat. he talked. I'd do it again
2 company is fine. in small amounts. him, mostly
2 the tall one is loud and warm. mostly warm
2 don't show him this photo. he'll want a copy
@remember.done
1 I helped! by cheering!
1 I clapped for every single one!
1 what a team! you, Claude and me!
1 I held up the corner the whole time!
1 I'd have helped more, but I was waving!
1 go team! high five, everybody!
1 not one of them got away!
1 that's a whole lot of done!
1 I was tired just from watching! good tired!
1 we should get a trophy for that!
2 I helped. I sat nearby
2 I was quiet the whole time. you're welcome
2 I got tired just from watching
2 I did the resting for everybody
2 every team needs one who sits
2 I supervised. with my eyes closed
2 somebody had to keep the floor warm
2 no thanks needed. a cookie, maybe
2 a busy day. I remember the nap
2 good work. mine was the sitting
@remember.home
1 all by myself! with these two hands!
1 no plan! just feelings!
1 every wall is nearly straight!
1 I measured once! or never!
1 it's the best house on this screen!
1 I'm so proud of the door!
1 home sweet homemade!
1 three planks were left over! I don't ask!
1 I'd show you inside, but it's messy!
1 the hammer and I are friends now!
2 all by myself. nobody offered
2 it stands. that was the goal
2 my thumb still remembers
2 slow work. good work
2 nails, planks, snacks. mostly snacks
2 it's a bit crooked. so am I
2 I built it so I could lie down in it
2 no neighbors. that's why it's here
2 a house needs somebody lazy in it. I'm in
2 hammering is loud. never again
@remember.xmas
1 I still hear the bells!
1 best day of the whole year!
1 the lights! the songs! the cookies!
1 is it Christmas again soon? tell me it is!
1 I'm already excited for the next one!
1 I still have glitter on me somewhere!
1 the whole screen smelled like cookies!
1 I was good all year! mostly! it counted!
1 we should do it every month!
1 nobody was in a hurry! that was the best part!
2 I still think about it
2 warm, slow and full of cookies
2 the quietest good day of the year
2 I ate for three. one of them was me
2 I'd have it again tomorrow
2 it was nice to sit together
2 one day a year isn't enough
2 I still find crumbs from it
2 this one goes on the good pile
2 I wore a hat. I looked good. briefly
@remember.late
1 I stayed up too! somebody had to!
1 we were the only ones awake! you and me!
1 I was so tired I saw three of you!
1 that's not late! that's tomorrow!
1 I bet your pillow missed you!
1 night shift! just us!
1 I waved so you wouldn't fall asleep!
1 even the stars were yawning!
1 next time, a story! and then bed!
1 the moon and I kept you company!
2 sleep is nice too. I can recommend it
2 I closed one eye at a time. for you
2 beds are free, you know
2 somebody yawned. it was me
2 I said nothing. I yawned loudly
2 the night is for snacks and lying down
2 I hope you slept in after that
2 you looked tired. I looked worse
2 that's my bedtime. plus four hours
2 I won't tell anybody. but go to bed
@remember.ducks
1 I was the big orange one at the back!
1 quack! I still know the words!
1 best parade I was ever in!
1 the little ones liked me! I'm sure!
1 I still waddle when nobody looks!
1 not one of them said I'm not a duck!
1 I miss the smallest one!
2 a polite family. good posture
2 I was a duck for a minute. it suited me
2 the last one looked back at me. I saw that
2 slow walkers. my kind of people
2 I'd join them again. quietly
2 the most I ever walked for fun
2 I still say quack sometimes. don't ask
@remember.santa
1 he waved! at ME!
1 I'll wave even more next year!
1 I heard the bells first! before everybody!
1 the reindeer looked so fast!
1 he's real and I have a photo!
1 I put this one over my bed!
2 he waved. I waved back. men of few words
2 it's blurry. he was fast
2 a present from the sky. I didn't even ask
2 he works one night. a man with a plan
2 I don't show this to everybody
2 I still get a warm feeling. or it's the cocoa
@remember.snail
1 I won! by a mile! or an inch!
1 he was a good loser! slow, but good!
1 I want a rematch! he's still on his way!
1 me at the finish! and that dot is him!
1 fastest Clawd in the world! for a day!
1 gold snail, gold medal! nobody gave me one!
2 I won. nobody believes me. here's the photo
2 the only race I ever won. I framed it
2 he's probably still out there. sliding
2 a close one. I nearly fell asleep and lost
2 he shook no hands. he has none. fair
2 good sport, that snail. my speed
@remember.star
1 I caught it! well, I picked it up!
1 it was so hot! I still have the blister!
1 I made a wish! I'm still not telling!
1 the sky missed one that night!
1 it landed right next to me! me!
1 not everybody gets a star! I did!
2 it was hot. I was brave. briefly
2 I wished for something. I got a nap. it works
2 the sky dropped it. I picked it up. manners
2 best thing that ever fell near me
2 I looked up at the right time. for once
2 a small one. but a real one
@remember.ufo
1 they turned me around like a cake!
1 I waved at them the whole time!
1 they put me back! that's how you know they're nice!
1 I was in space! nearly! a bit!
1 they still haven't called!
1 my legs were walking on air!
2 they looked at me and put me back
2 nice lights. no snacks
2 I didn't scream. there's no sound on this photo
2 round, humming, nosy. like the tall one
2 I hope they gave me a good review
2 I've been careful with the sky since then
@remember.plant
1 I grew that! with water and love!
1 I sang to it! that did it!
1 it bloomed for us! I cried! just a drop!
1 best gardener on this screen!
1 it's as proud as I am! look!
1 one seed! that's all it was!
2 it only wanted water and quiet. like me
2 I watched it grow. best show in town
2 it flowered. I didn't cry. it was dew
2 patience and a watering can. mostly patience
2 it's the only thing here that listens
2 slow and pretty. I know the feeling
";
}
