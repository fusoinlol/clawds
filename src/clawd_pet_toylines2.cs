// Clawd the desktop pet, the toy box: more of what they say about the things (the first part and the rules: clawd_pet_toylines.cs).
// What comes up often has the most lines, so that nothing comes round again for days.
static partial class Voice {
  const string TOYS3 = @"
@toy.new
1 for keeps? or only for a minute?
1 I'll take good care of it! mostly!
2 did I order this?
2 is there a manual? never mind
@toy.hm
1 I have so many ideas that none came out
1 wait, I had something. it's gone
2 let's pretend we already played
2 the thing and I are both resting
@toy.seen
1 who dropped that? can I have it?
1 ooh, a delivery!
1 finders keepers! is that the rule?
1 it fell from the sky. I love the sky
1 is it alive? hello? are you alive?
1 I'm going in for a closer look
1 treasure! probably!
1 hey. hey! there's something there!
1 step back, everybody, I'm a professional
1 a clue! no idea what for
2 somebody left their things lying around
2 that wasn't on my list for today
2 if it's broken, it wasn't me
2 hm. do I have to walk there?
2 it looks harmless. so do I
2 another thing. where do they come from
2 I'll look at it. only look
2 well, that's not mine. yet
2 it's lying down. good idea, actually
2 I hope it's soft
@toy.want
1 drop it! I'll catch it! probably!
1 pick me! pick me!
1 I can almost touch it!
1 over here! the good looking one!
1 you're teasing me, aren't you
1 don't give it to the other one!
1 my paws are open! look!
1 I've been good! ask anybody!
1 is it a surprise? I love it already!
2 is that for me, or just passing by?
2 I won't jump for it. ok, once
2 put it down slowly. here. on me
2 I'm right here, no pressure
2 looks interesting. from down here
2 hm. I could use one of those
2 you're holding that like you'd share
2 a little more to the left. there
@toy.caught
1 caught it! with both paws!
1 never in doubt!
1 whoa. that was fast, and I was faster
1 again! harder! no, softer!
1 reflexes like a cat. a square cat
1 I'm a goalkeeper now
1 safe! it's safe with me!
1 it flew right into my arms! it likes me!
2 hm. good hands, me
2 don't expect that twice
2 I was just stretching, and there it was
2 you could have just handed it to me
2 and I didn't even get up
2 I have it. do I have to give it back?
2 saved it. you're welcome
2 my mother always said I'd catch something
@toy.robbed
1 we were having a moment!
1 that's mine! ok, was mine!
1 where are you taking it?
1 ok, but bring it back after!
1 not fair, you have longer arms
1 I wasn't even at the good part!
1 but I just got the hang of it!
1 fine! I'll play with my feet!
2 easy come, easy go
2 take it. I'm not even sad
2 I was about to put it down anyway
2 sure, help yourself
2 you give, you take. like the weather
2 I had plans with that
2 oh. we were just getting along
2 and I had finally found a good grip
@toy.cleared
1 hello? things? anybody?
1 all gone! even the good ones!
1 I had names for those
1 it echoes in here now!
1 ok. new game. it's called nothing
1 was it something I said?
2 quiet. clean. suspicious
2 somebody tidied up. it wasn't me
2 good. I was tired of owning things
2 I'll miss the one I leaned on
2 the floor looks naked
2 that's one way to tidy up
@toy.hop
1 hop! easy!
1 didn't even touch me!
1 I've got springs in my feet!
1 again! roll it again!
1 and he clears it! what an athlete!
1 not today, rolling thing!
1 this is why I don't skip leg day
2 I jumped. write it down
2 up and over. that's enough for today
2 nearly took my toes off
2 rolling things. always in a hurry
2 I can still do that. good to know
2 that was close, and also unnecessary
2 no running in the house, please
@toy.missed
1 whoosh! right over me!
1 ducked it! like a pro!
1 I felt the wind on that one!
1 you'll have to aim lower!
1 I saw it coming! this time!
1 ha! I'm shorter than I look!
1 flat like a pancake! works every time!
2 being short pays off
2 I was going to lie down anyway
2 missed. good. let's leave it at that
2 that's why I stay low
2 it was in a hurry. I let it pass
2 my best move is no move
2 down here nothing ever hits you
@toy.bonk
1 BONK. that was my forehead
1 good aim! ow!
1 did I catch it? with my face?
1 I saw three stars. no, four
1 my head says hi back
1 is there a mark? does it look cool?
1 ow! do that again! no, don't!
1 right between the eyes! nice shot!
2 that was my good side
2 right on the sore spot. thank you
2 my face is not a target
2 why is it always me
2 I felt that in my feet
2 you're lucky I'm too tired to be angry
2 that used to be my good ear
2 I'd duck, but it's so much work

@toy.ball
1 round! bouncy! mine!
1 ok. ok ok ok. ball
1 does it bounce? please bounce
1 I've waited my whole life for this ball
1 watch out, world, I have a ball!
2 let me guess. it rolls away
2 it looks well fed. I respect that
2 no legs, and always on the run
2 so this is going to be exercise
2 stripy. like my pajamas
@toy.board
1 wheels on a plank! genius!
1 it goes by itself! almost!
1 does it come with a helmet?
1 finally, I can be late faster!
2 so I stand still and move anyway. sold
2 finally, shoes that do the work
2 this ends on the floor, I know it
2 I'll have the slow one, please
2 it has more wheels than I have plans
@toy.guitar
1 is it loud? please be loud!
1 prepare your ears!
1 I know exactly no chords!
1 this is going on my first album!
2 finally somebody asks for my music
2 it's shaped like me. in the middle
2 I play slow, and I sleep in between
2 a box with strings and feelings
@toy.rod
1 a stick with a surprise at the end!
1 one small fish for me, please!
1 there must be a whale here somewhere
1 I'll need a very big bucket
2 a stick that does the walking for me
2 a stick and no talking. perfect
2 good. a reason to do nothing
2 I'll fish for something already cooked
@toy.cake
1 do I have to share? do I?
1 the whole cake? for one Clawd?
1 somebody thought of everything!
1 it's round AND it's food!
2 finally, a gift that understands me
2 I knew you liked me
2 I need a minute alone with this
2 no fork needed
2 it's what I've been saying all day
@toy.scope
1 ooh, what's far away today?
1 one eye closed, one eye huge!
1 I'll find us an island!
1 nothing can hide from me now!
2 now I can watch without walking there
2 a tube for looking. fancy
2 far away things can stay there. I'll look
2 let's see what everybody is eating
@toy.paint
1 red! yellow! blue! all of them!
1 who wants to be famous? hold still!
1 this floor needs some color
1 every great painter started square!
2 I'll paint one thing, then I lie down
2 I have feelings, and now I have paint
2 smells like yoghurt. it isn't
2 blue for sad, yellow for cheese
@toy.blanket
1 soft! and it flaps!
1 this is how heroes get dressed
1 it's my color! it's everybody's color!
1 I feel stronger already!
2 I don't need anything else. goodbye
2 it's like a hug that doesn't talk
2 I've waited for you, blanket
2 soft on both sides. well done, whoever
@toy.kite
1 up! up! it wants up!
1 a bird on a leash!
1 is it windy in here? let's find out!
1 so many colors, and it FLIES!
2 so I hold it, and it does the flying
2 it looks like my aunt's curtain
2 if it pulls, I let go. just so you know
2 it wants to leave. I know the feeling
@toy.duck
1 so yellow! so serious!
1 quack? quack! it understands!
1 do you take baths, or give them?
1 I've got a good feeling about this duck
2 you have kind eyes. sit down
2 finally, somebody calm
2 we have the same haircut. none
2 you look like you keep secrets
@toy.jet
1 it has TWO engines! TWO!
1 goodbye, floor!
1 I've trained for this! in my head!
1 where's the button for the moon?
2 no. no no. ok, maybe a little
2 warm, heavy, loud. I like the first one
2 what happens if I sneeze with this on?
2 my feet have questions
@toy.magnet
1 what sticks to it? what sticks to ME?
1 I can feel the force! it tickles!
1 watch out, spoons!
1 everything will come to me! EVERYTHING!
2 so things come to me now. my whole plan
2 does it work on cookies?
2 a horseshoe for a very big horse
2 it's pulling my fillings
@toy.plant
1 does it need water? a song? a hat?
1 my very first tree!
1 it has leaves! it's doing great!
1 one day it'll be taller than me!
2 finally, somebody who likes sitting around
2 you don't talk. I like you already
2 is it the kind with snacks on it?
2 it's green and it does nothing. a role model
@toy.car
1 vroom! VROOM!
1 tiny wheels! tiny doors!
1 who's driving? nobody? ME!
1 red ones go faster, everybody knows that
2 nice car. does it come in my size?
2 it runs around, I watch. good deal
2 a key in the back. I need one too
2 no parking on my feet, please
@toy.box
1 what was in it? ME, in a minute!
1 cardboard! the king of all toys!
1 I can be anything in this!
1 is there a smaller box in it? no? ok!
2 four walls. that's all I ever wanted
2 so who ordered me a house?
2 smells like mail. I love it
2 best thing about presents is the box

@toy.ball.head
1 and up! and up! and up!
1 my record is four. or two
1 eyes on the ball, ball on the head
2 my head finally has a job
2 up you go. please stay up
2 I'm good at this for about a minute
@toy.ball.done
1 perfect landing! perfect ball!
1 I could do this in a stadium!
2 and catch. now I need a chair
2 I'd bow, but then it falls down
2 that's it. show's over
@toy.ball.lost
1 I sneezed. balls hate that
1 ok, that round was practice
1 it bounced wrong! I bounced right!
2 there it goes. have fun
2 I'm not picking that up. ok, later
2 it had enough of me
@toy.ball.wall
1 it's a very honest opponent
1 kick! wall! kick! wall!
1 the wall has never lost. until today!
2 wall, be nice to me
2 no team, no talking. good game
2 it always comes back. I admire that
@toy.ball.gone
1 it went on vacation!
1 hello? ball? come home!
2 it rolled away without me. fair
2 I'll wait here. it knows where I live
@toy.ball.ride
1 I'm rolling! on purpose!
1 don't look down, it's round down there!
1 all the best heroes ride something!
2 it moves. nobody said it moves
2 easy, ball. easy. nice ball
2 I'd like to get off at the next stop
@toy.ball.fell
1 the ball started it
1 ten points for the landing!
1 I flew! mostly down!
2 oh good. the floor again
2 gravity and I are old friends
2 let's say that was on purpose
@toy.ball.sit
1 it's a chair that says boing!
1 up! down! up! down! I love it!
1 sitting is SO much better with air
2 it gives in a little. so do I
2 finally a seat with some humor
2 up and down without doing anything
@toy.ball.sit2
1 my tummy is doing somersaults!
1 higher! ball, HIGHER!
2 my worries can't keep up with this
2 I'm bouncing. tell no one
@toy.catch.go
1 think fast! no, faster!
1 ready or not, here comes a thing!
1 you and me! best team on this screen!
2 here. your turn to hold it
2 if you drop it, you pick it up
2 one throw. ok, a few
@toy.onhead
1 something is sitting on me!
1 is it raining toys?
1 my head is NOT a shelf!
1 did I get taller?
1 hello? is anybody up there?
1 who turned the gravity up?
1 I thought that was my hair!
1 don't tell me. it's a bird!
2 there is something on my head
2 I'm not furniture
2 great. now I'm a table
2 it picked me. I didn't ask
2 I wondered why the sky was so low
2 this hat is not my size
2 I carried that the whole time?
2 no. I'm not a shelf
@toy.onhead2
1 and down you go!
1 last stop! everybody out!
1 tadaa! empty head!
1 my neck says thank you!
2 there. gravity still works
2 much better. where was I
2 find another table
2 I'll keep my head to myself
@toy.catch.got
1 straight into the paws!
1 mine! no, yours! no, MINE!
1 did you see that? I have arms!
2 there. nobody panic
2 my arms are longer than I thought
2 that one was easy. thank you
@toy.catch.miss
1 it was too fast! or I was too slow!
1 my paws were still loading!
1 let's say that one didn't count
2 I saw it. I just didn't agree with it
2 it wanted to see the floor
2 oh. was that mine?
@toy.catch.sorry
1 oops! your face was in the way!
1 it slipped! it REALLY slipped!
1 you were supposed to use your PAWS!
2 sorry. in my head you caught it
2 that looked soft from here
2 oh. well. you're awake now
@toy.catch.mine
2 I'll keep it warm for you
2 finished. I win, I think
2 it stays here now. it's tired
@toy.catch.end
1 best game ever! ten out of ten!
1 we should do this for a living!
2 enough. my arms want to go home
2 nobody got hurt. a rare day
2 ok. that was almost fun

@toy.board.go
1 out of the way, small icons!
1 this is what legs are for! kicking off!
1 full speed! what's full speed?
2 I'll just roll a bit. like a cheese
2 one push, and then we see
2 no tricks. I mean it, board
@toy.board.fell
1 who put a floor there?
1 I stopped with my whole body!
1 that was nearly a flip!
2 I knew it. I said it. I did it anyway
2 the board is fine. thanks for asking
2 my face is not a brake
@toy.board.end
1 parked it! like a glove!
1 legs? never heard of them!
2 no bones lost. good trip
2 I didn't fall. where's my medal?
2 more fun than walking. don't tell anyone
@toy.board.watch
1 this one's called the flying toast!
1 everybody quiet! this is the hard one!
1 I saw this in a dream once
2 I'll try the small trick. it's very small
2 if I fall, it was the board
2 hold my soup
@toy.board.yes
1 put that on a poster!
1 it went ALL the way round!
1 my feet found it again!
2 I'm as surprised as you are
2 it worked. I'm stopping forever now
2 huh. I'm cool. since when?
@toy.board.no
1 it's fine! everything's fine!
1 the board flew better than me
1 wrong foot! or wrong board!
2 yes. that's more like me
2 at least one of us can fly
2 I'd do it again, but I won't
@toy.board.bed
1 lying down AND moving! what a time!
1 belly down, nose first, let's go!
2 finally a car I can lie in
2 good night. drive slowly
2 no feet needed. this is my sport
@toy.board.bed2
1 I can see every crumb down here!
1 I'm the fastest pancake alive!
2 I went for a walk today. sort of
2 don't stop, I nearly fell asleep
2 wake me up at the taskbar
@toy.board.taxi
1 who wants to see the world? you do!
1 please keep all leaves and wings inside!
2 you travel, I'll watch
2 go on, sit. it's only a little trip
2 I need somebody to test this first
@toy.board.taxi2
1 say hello to the other side for me!
1 and OFF you go!
1 no tips needed! ok, small ones!
2 bye. call me when you're there
2 it knows the way. there's only one
2 don't be late for lunch

@toy.guitar.one
1 this goes out to everybody I know! both of you!
1 are you READY? I'm not! let's GO!
2 ok. loud song. short, but loud
2 cover your ears, I'm in a mood
@toy.guitar.yeah
1 THIS IS THE GOOD BIT!
1 MY EARS ARE SMILING!
1 CAN YOU HEAR ME, KITCHEN?
2 oh. this is waking me up
2 I haven't felt this in years
@toy.guitar.end
1 my paws are smoking!
1 did we break anything? no? next time!
1 you've been a great floor!
2 that's enough for this century
2 now I need a nap and some water
@toy.guitar.soft
1 a quiet one. I CAN be quiet. see?
1 this is a love song. to lunch
2 this one is called rain on a cookie
2 I wrote this in the dark, lying down
2 it's about a door that wouldn't close
@toy.guitar.softend
1 I made myself sad! it worked!
1 that was beautiful. who played that?
2 it never had a happy ending
2 I'll stop there. the string is crying too
2 thank you both. all three of you
@toy.guitar.asleep
1 shh. my first standing ovation, lying down
1 they fell asleep! I'm that good!
2 sleep well. I'll play the rest inside
2 one listener, fast asleep. best review
@toy.guitar.plant
1 dear plant, this has exactly your color
2 they say music makes leaves happy
2 a song for somebody who can't walk away
@toy.guitar.plant2
1 it danced! with its LEAVES!
1 our plant has taste!
2 it leaned in. nobody leans in for me
2 grow slowly. there's no rush
@toy.guitar.nuke
1 big one, this is your song!
1 you look like you enjoy bass
2 for the round one in the front row
2 it doesn't clap, but it means well
@toy.guitar.nuke2
1 it's singing the low part!
2 it hummed. on the beat, too
2 we should start a trio
@toy.guitar.duck
1 this is the duck's favorite. I decided
2 no clapping, duck. just feel it
2 a slow one, for somebody yellow
@toy.guitar.duck2
1 it's speechless! completely speechless!
1 it stared at me the WHOLE time!
2 the duck gets it. nobody else does
2 not a dry eye. well, two dry eyes

@toy.rod.go
1 don't move, you! I'm fishing!
1 the trick is all in the elbow. I have none
1 over there! something's not nailed down!
2 I'll bring it here. sitting would be better
2 let's see who wants to come to me
2 one throw, then lunch
@toy.rod.bite
1 it's pulling! I'm pulling! EVERYBODY'S PULLING!
1 hold on hold on hold on!
2 well. now I have to do something
2 it's strong. or I'm not
2 hm. it says yes
@toy.rod.got
1 come and see! come and SEE!
1 biggest catch on the whole desktop!
1 and I didn't even get wet!
2 it came quietly. I like that
2 delivered to my feet. as it should be
2 not bad for a stick
@toy.rod.duck
1 it swam all the way over! dry!
2 it looks like it wanted to come
@toy.rod.ball
1 it rolled right into the net! no net!
2 no fins, no bones. very practical
@toy.rod.cake
1 there's CAKE in this lake!
2 I'm fishing here every day now
@toy.rod.kite
1 I'm fishing in the SKY!
2 it's a bit bony
@toy.rod.blanket
1 it's so soft! what a fish!
2 this lake understands me
@toy.rod.board
1 this one can go home by itself!
2 a very flat fish. on wheels
@toy.rod.plant
1 the lake has a garden!
2 I'll put you back in the shade
@toy.rod.car
1 beep beep, says the fish!
2 it's red, it's small, it was parked wrong
@toy.rod.box
1 there's a fish in there! no. just air!
2 an empty one. they were faster than me
@toy.rod.sit
1 fish like it quiet. I'm QUIET
1 a fish is coming. I can feel it
1 I named the worm. his name is Tim
2 best sport in the world
2 if nothing comes, I've still sat here
2 the water's calm. there's no water
@toy.rod.none
1 it looked me in the eye and left!
1 next time I'm bringing a bigger stick!
2 it wasn't hungry. that makes one of us
2 nothing. a complete success
2 I've eaten worse than nothing

@toy.scope.mouse
1 it's an arrow! it's ENORMOUS! it moves!
1 I'm watching you, arrow!
2 #me's arrow. pointy. a bit nervous
2 it doesn't know that I'm looking
@toy.scope.other
1 I can count your eyes! two!
1 oh! there's a very big square coming!
2 you've got something on your face. it's a face
2 up close you're mostly orange
@toy.scope.other2
1 there you are! normal size again!
1 did you just shrink?
2 without the tube I like you better
2 you've been the same all along. hm
@toy.scope.night
1 a shooting star! or a notification!
1 the moon has a face! it looks tired!
2 the stars don't call, they don't write
2 so much black. so nicely done
@toy.scope.wrong
1 everything moved to the next town!
1 look how tiny my problems are!
2 now the noise is far away too
2 this is how I like my neighbors
@toy.scope.wrong2
1 who built it backwards? oh. me
2 there's no wrong end. only opinions
2 both ends have a hole. I chose one
@toy.scope.end
1 all clear! no pirates today!
1 there's a lot of world out there!
2 far away it's the same as here
2 that's enough far for one day
@toy.scope.high
1 I can see my whole life from up here!
2 further up, same view. more wind
2 no land. good. land means walking
@toy.scope.high2
1 nobody waved back!
1 I'll draw a map. it's mostly flat
2 there's a corner over there. thrilling
2 I saw tomorrow. it looks like today
@toy.scope.sub
1 dive! dive! DIVE!
1 all hands on deck! both of mine!
1 close the lid! it's a flap! close the flap!
2 captain speaking. mind the flaps
2 going down. please don't ring
2 this is a submarine. ask the box
@toy.scope.sub2
1 enemy taskbar, straight ahead!
1 I see legs! oh, they're mine!
1 it's very orange down here!
2 the sea is quiet. and made of cardboard
2 periscope up. shoulders down
2 nobody up there has noticed. good
@toy.scope.sub3
1 we're up! is it still today?
1 I swam the whole ocean! sitting down!
2 very deep. for a box
2 same desktop. we must have gone round it

@toy.paint.go
1 nobody breathe! the paint is listening!
1 I see a shape! I'm painting the shape!
1 step one: look at it. step two: art!
2 this might take a while. or a minute
2 I'll start with the easy bit. white
2 don't laugh. it's finished when I say so
@toy.pic.answer
1 hang it up! HANG IT UP!
1 are my eyes really THAT nice?
2 it's me. sadly it's very good
2 who's that? oh no

@toy.cake.wish
1 deep breath! big wish! small cake!
1 don't tell it out loud or it's gone!
2 same wish as always
2 one breath. that's my sport for today
@toy.cake.wished
1 it's a secret! it has wheels!
1 I wished for another candle!
2 I can't say. it has cheese on it
2 my wish was for silence. so
@toy.cake.bite
1 pink AND brown! two flavors of happy!
1 this is why I have a mouth!
2 mmh. nobody speak
2 I'd marry this cake
2 there's a layer. there's ANOTHER layer
@toy.cake.more
2 I'm not finished. I'm never finished
2 a slice for me, and one for later me
2 it was leaning. I had to do something
@toy.cake.left
1 still {x} left! rich! I'm rich!
1 {x} pieces to go. I'm pacing myself
2 {x} left. they look lonely
@toy.cake.gone
1 where did it go? oh. right. me
1 I ate a circle!
2 nothing left but the memory. and the plate
2 it was a small cake. it became small
@toy.cake.empty
1 I only turned round for a minute!
1 if I look away, maybe it comes back
2 so this is what loss feels like
2 I can still smell it. cruel
@toy.cake.smell
1 is that vanilla? let me get closer
1 one tiny sniff. nose only
2 I'll just check that it's still good
2 hm. strawberry. come here
@toy.cake.face
1 I came for the smell and stayed for the cream
1 my whole face is delicious!
2 I tripped. slowly. on purpose
2 don't wake me. I'm in cake
@toy.cake.guard
1 stop! who goes there? is it a fork?
2 this area is closed. it has cake in it
2 I'm on duty. a very sweet duty
@toy.cake.guard2
1 somebody's been eating the cake! it was me!
2 there was a thief. he looked like me
2 I tested it. it's not poisoned. again
@toy.cake.for2
1 half for you, half for me, half for later!
2 sit. we have business to discuss
2 I'm only sharing because you saw it
@toy.cake.count
1 {x}! I saw every single one!
1 {x} pieces! that's not sharing, that's sport!
@toy.cake.so
2 {x} small ones. they were small
2 you were slow. I was hungry
@toy.cake.fair
1 same for everybody! like in a book!
1 nobody cried! best cake day ever!
2 even. I must be getting old

@toy.blanket.hero
1 it's not flying, it's falling with style!
1 the city needs me! which city?
1 nobody knows who I am! I'm Clawd!
2 I only save people who live nearby
2 captain nap, at your service
@toy.blanket.fly
1 ready, steady, SWOOSH!
1 cape on, brain off!
2 this is a very low jump. respect it
2 I believe in the cape. a little
@toy.blanket.land
1 the hero lands! on his face!
1 that's how the big ones do it too
2 a hero knows when to stay down
2 crime can wait. I'm comfortable
@toy.blanket.nap
1 it's dark and warm and it's all mine!
1 I'm a burrito now
2 good night. it's not even night
2 I've become part of the furniture
2 the world can wait outside
@toy.blanket.nap2
1 is it tomorrow already?
1 I slept so hard I'm tired now
2 no. put it back
2 I was a very good potato
2 who turned the day back on?
@toy.blanket.boo0
1 two eyes, one sheet, no feet! perfect!
1 shh. I'm invisible and very round
2 I'm doing this lying down, mostly
2 it's a quiet kind of ghost
@toy.blanket.boo
1 WHOOOO! it's me, the laundry!
1 give me your SNACKS!
2 beware. I'm slightly cold
2 I've come for your cookies
@toy.blanket.me
1 surprise! under it: me! again!
1 I nearly scared myself!
2 that was my whole ghost program
2 a ghost with a day job
@toy.blanket.seen
1 a GHOST! wait. it has your feet!
1 do that again, I wasn't ready!
2 the laundry is talking
2 is there room for two under there?

@toy.kite.go
1 legs, now! wind, now!
1 up you go, little triangle!
2 running. for a kite. look at me
2 I'll run until I remember I can't
@toy.kite.up
1 it's waving at everybody!
1 I'm flying! well, one of us is!
2 look at it go. so little effort
2 it's peaceful up there. no feet
@toy.kite.gust
1 THE WIND LIKES ME TOO MUCH!
1 IS THIS HOW BIRDS DO IT?
2 GROUND? COME BACK!
2 THIS IS NOT ON THE TICKET
@toy.kite.down
1 I saw the top of a window! dusty!
1 the wind and I are best friends now!
2 I've seen the sky. it's overrated
2 thank you, floor. I'll never leave again
@toy.kite.tie
1 safety first! double knot! probably!
1 now we're a team, kite!
2 it can't leave without me. and I'm asleep
2 if I'm not here later, look up
@toy.kite.where
1 did I sleepwalk? I sleep-FLEW!
1 this isn't where I put myself!
2 the bed moved. I didn't mind
2 I've been moved. gently. I approve

@toy.duck.ask
1 duck, heads or tails? do you have a tail?
1 duck, who's the best? take your time
1 duck, will I ever be round?
2 duck, is it lunch? just nod
2 between us, duck. do I snore?
2 duck, what would you do about Mondays?
@toy.duck.what
1 is that a yes?
1 one quack for yes, two for also yes!
2 hm. and then?
2 that's a bold thing to say
@toy.duck.says
1 it says I should follow my dreams! all six!
1 it said it's proud of me!
2 it says I look tired. thanks
2 it recommends soup
@toy.duck.last
1 fine! but we're talking about this later!
1 I was going to say exactly that!
2 hard to argue with that
2 well. it said what it said
@toy.duck.hat
1 am I still handsome? the duck says yes!
1 two heads are better than one!
2 it wanted a better view
2 it's warm, and it doesn't judge
@toy.duck.fell
1 it can't swim down there! it's DRY!
1 man over... duck over board!
2 it left without saying anything. typical
2 short career as a hat
@toy.duck.joke
1 why don't eggs tell jokes? they'd crack up!
1 what's brown and sticky? a STICK!
1 why did the bicycle fall over? two tired!
2 I had a joke about soup. it was warmer yesterday
2 what do you call a sleeping bull? a bulldozer
2 how do trees get online? they log in
@toy.duck.silent
1 was it the timing? it was the timing
1 do you want me to explain it?
2 that's how I look too when people joke
2 not a feather moved. respect
@toy.duck.laughs
1 finally! my best audience!
1 it gets it! two minutes later, but it gets it!
2 a bit late, but it counts
2 that's a pity laugh. I'll take it
@toy.duck.sea
1 a duck should have a proper boat!
1 all aboard who's yellow!
2 it's a duck. it should be at sea
2 smallest ship, biggest captain
@toy.duck.sea2
1 land in sight! turn left, duck!
1 ding ding! the captain wants more waves!
2 I'm the wind today. a light one
2 it's going well. nobody has drowned

@toy.jet.count
1 helmet? don't have one! GO!
1 five! nine! two! close enough!
1 dear diary, today I fly!
2 if I don't come back, eat my soup
2 which one is the off button?
@toy.jet.up
1 I'M A ROCKET WITH FEET!
1 GOOD MORNING, CLOUDS!
1 IT'S SO HIGH! IT'S SO GOOD!
2 I LIVE DOWN THERE!
2 WHO THOUGHT OF THIS? ME?
@toy.jet.end
1 my tummy is still up there!
1 did the birds see me? say yes!
2 the best part was the floor
2 I've flown. now I never have to again
2 my legs forgot what they're for
@toy.jet.loud
1 quiet engines! like a mouse! with fire!
2 no moon today. just a bit off the ground
2 this is how old people fly
@toy.jet.chair
1 look, I'm lying on NOTHING!
1 this is my office now
2 a chair with a heated back
2 the floor can miss me for a while
2 I could read a book up here. I won't
@toy.jetboard
1 wheels. rocket. me. what are we waiting for?
1 this one rolls, this one burns. be friends!
1 why walk when you can WHOOSH?
1 I did the numbers. there were no numbers!
2 I walk a lot. that ends today
2 wheels and a rocket. so it's basically sitting
2 with a rocket it's downhill everywhere
2 one little push. how bad can it be
@toy.jetboard.go
1 WHEEEEEEEE!
1 TOO FAST! TOO FAST! DON'T STOP!
1 I CAN'T FEEL MY FEET!
1 OUT OF THE WAAAAY!
2 oh. oh no. OH NO
2 WHO BUILDS THIS WITHOUT BRAKES?
2 THIS WAS A MISTAAAAKE
2 I TAKE IT ALL BAAACK
@toy.jetboard.end
1 AGAIN! but with a pillow over there!
1 did you see me? I was a comet!
1 the wall started it!
1 a new record! in WALL!
2 we tell nobody about this
2 the wall and I have met now
2 so that's what brakes are for
2 ow. nice ride, though
@toy.jet.warm
1 toasty! crispy, even!
2 my back hasn't felt this good in years
2 why isn't every chair on fire a bit

@toy.magnet.engine
1 magnet pulls board, board carries me. I'm a GENIUS!
1 free driving! forever! why does nobody do this?
1 look! a car, but without the car!
2 it pulls, I stand. finally an honest deal
2 a board that goes by itself. about time
2 less walking. that's all I ever asked for
@toy.magnet.engine2
1 any second now! I can feel it!
1 come on, wheels! come on, MAGNET!
1 it's pulling! it's pulling my arm!
2 it has to warm up first. like me
2 is it going? it's not going
2 perhaps it's on its lunch break
@toy.magnet.engine3
1 IT WORKS! IT WORKS! I DID IT!
1 SEE? THAT'S SCIENCE!
1 nobody kicked anything! you saw nothing!
2 there. all magnet. no feet at all
2 I may have helped it a tiny bit
2 and it took only one little kick
@toy.magnet.engine4
1 it's empty. who empties a magnet?
1 that was a hundred miles at least!
1 it only goes when I kick. strange magnet
2 well. we've arrived, then
2 it stopped. smart thing. I'd stop too
2 good trip. same room, though
@toy.magnet.go
1 step right up, spoons and nails!
1 it's humming! or that's me!
2 stand back, I'm about to not move
2 let's see who can't resist me
@toy.magnet.clack
1 IT CAME! LIKE A DOG!
1 did you see? it FLEW!
2 hm. that nearly took my arm off
2 a bit pushy, but ok
@toy.magnet.off
1 it won't come OFF! it loves it!
1 pull! PULL! oh, that's me!
2 now they're stuck. and so am I
2 let go. I said let go. please?
@toy.magnet.end
1 friends come and go! this one flew!
1 my arm is one inch longer now!
2 that's enough attraction for today
2 I got it off. my paw wants a vacation
@toy.magnet.stuck
1 it's holding my hand!
1 I've made a very heavy friend!
2 it wants me to stay. fine
2 this is what I get for walking
@toy.magnet.likes
1 we clicked! really CLICKED!
1 it's a hugger!
2 I feel wanted. and bruised
2 next time a handshake is fine
@toy.magnet.mouse
1 come to papa, pointy one!
1 it's pointy, it MUST be metal!
2 I'll just hold this up and look bored
2 come on, arrow. it's warm here
@toy.magnet.nothing
1 maybe it's made of wood!
1 it noticed me. it chose freedom
2 it didn't even turn round
2 fine. I didn't want an arrow anyway

@toy.plant.talk
1 did you know you're my favorite plant?
1 drink up, stand up, grow up!
1 I'll tell you a secret, but don't leaf!
2 you're doing well. better than me today
2 I'd water you, but then I'd have to get up
2 between us: I also just want light and quiet
@toy.plant.grew
1 did you hear that? it went pop!
1 it's taller! I'm so proud! I'm crying!
2 oh. for me? you didn't have to
2 up you go. no pressure
@toy.plant.big
1 look at you! and I was there from the start!
1 one more leaf and it needs its own window!
2 you're bigger than my plans
2 done growing. now the good part. sitting
@toy.plant.hide
1 rustle. rustle
1 I'm not a Clawd. I'm a rare flower
2 if anybody comes, I photosynthesize
2 finally, a job with no walking
@toy.plant.found
1 was it because I was orange?
1 I'll hide better! close your eyes!
2 a very observant person, you are
2 fine. I was getting a leaf in my ear
@toy.plant.small
1 you've got time! I was small once too!
1 one paw and a half! huge, for a baby!
2 short. like all the good ones
2 it's exactly nap height
@toy.plant.tall
1 stop growing, I just measured you!
1 it's catching up with me! slow down!
2 taller than my ambitions
2 soon it can reach the snacks for me
@toy.plant.note
1 written down! on my paw! in my head!
1 this is what scientists do all day!
2 noted. somewhere. forgotten
2 same as yesterday, plus a bit

@toy.car.key
1 crank, crank, crank! I love this part!
1 it ticks! that means it's happy!
2 I wind it up, and then it winds me up
2 one more turn. my paw has retired
@toy.car.go
1 it's so FAST! it's so SMALL!
1 follow that car! that's me! I'm following!
2 off you go. bring back bread
2 look at it. so much energy, no plan
@toy.car.end
1 pit stop! somebody get a tiny wrench!
1 that car owes me a new pair of lungs!
2 even cars need a nap
2 it drove that far just to stop
@toy.car.in
1 breathe in, sit down, hold on!
1 half of me fits! the important half!
2 if I sit very still, it looks right
2 I've been in smaller. no, I haven't
@toy.car.brum
1 four wheels and a dream! brrrrm!
1 BEEP BEEP! coming through!
2 no hurry. that's exactly how fast I want it
2 left. I said left. oh well
@toy.car.stop
1 that was the whole road trip! loved it!
1 where's the gas station on this desktop?
2 we're there. wherever this is
2 now somebody has to carry me back
@toy.car.driver
1 license? it's a DUCK, it doesn't need one!
1 seat, mirror, duck! ready!
2 you drive. I'll complain from here
2 it has more patience than I do
@toy.car.bye
1 write to me! or quack!
1 look at it! it's not even scared!
2 mind the edge. and the other edge
2 there goes my best friend
@toy.car.crash
1 parking needs a bit of practice!
1 it jumped out! like in the movies!
2 it looked at the scenery. happens
2 no witnesses. just us two

@toy.box.fits
1 breathe out, and... in! nearly in!
1 it's snug! it's a hug with corners!
2 made to measure. for somebody else
2 my legs are outside. that's called a balcony
@toy.box.stay
1 I'm sending out invitations!
1 this is where I'll write my book!
2 rent is free, view is brown. perfect
2 now I just need a lid
@toy.box.stuck
1 it's holding on to me! how sweet!
1 one leg out! wrong leg!
2 go ahead without me
2 it took me years to find this. let me stay
@toy.box.rocket
1 ten! nine! eight! boring! GO!
1 destination: UP! or over there!
2 rocket. sure. where's the food?
2 I'll fly if I can sit
@toy.box.sea
1 the captain is on board! that's me!
1 left is called something else here!
2 I get seasick in cardboard
2 if we sink, I'm already sitting
@toy.box.race
1 vroom vroom! that's my mouth doing that!
1 number one! because I'm the only one!
2 I drive this box like I live. slowly
2 the finish line can come to me
@toy.box.there
1 new planet! same floor!
1 thank you for flying cardboard!
2 I'd like to go back now. lying down
2 all that hopping, and it's still today
@toy.box.sneak
1 I'm not even here! this is my box talking!
1 this will be SO good! shhh!
2 I'll surprise somebody. or fall asleep
2 nothing to see. it's a box. walk on
@toy.box.boo
1 IT WAS A CLAWD ALL ALONG!
1 BOX! CLAWD! BOX! CLAWD!
2 you've got mail. it's me
2 I've been in here since Tuesday
@toy.shop.open
1 come in, come in! mind the no door!
1 everything must go! there's one thing!
2 we have this. or nothing. nothing's cheaper
2 the shop is open. please don't come all at once
@toy.shop.price
1 it's yours for a snack! a BIG snack!
1 two for the price of three!
2 one cookie. no, I can't break a cookie
2 for you? the same as for everybody
@toy.shop.free
1 closing down! after four seconds! what a run!
1 nobody? then I'll buy it! deal!
2 business is slow. just how I like it
2 sold out. of patience
@toy.can
1 this lid is on MY head!
1 I'm not even recyclable!
1 there's half a cookie in here, by the way
2 smells like Monday in here
2 wrong day for the garbage. it's not even Tuesday
2 you could have just said go away
@toy.can2
1 that never happened! NEVER!
1 I was in there for a reason! I forgot it!
1 who has a towel? a big one?
2 I met a banana. nice guy
2 I'm telling your keyboard about this
@toy.can3
1 what's it like in there? tell me EVERYTHING!
1 are you garbage now? it's ok if you are!
2 you left something. your dignity
2 I'd have come to get you. later
@toy.high
1 it's on the roof! the ROOF!
1 I can almost reach it! almost! no!
1 who puts a toy on the top shelf?
1 that's not a throw, that's a mountain!
1 I'll jump! watch my form!
2 it's up there. I'm down here. sad story
2 nice place for it. terrible place for me
2 I'd jump, but I've met my legs
2 well. it lives there now
2 even the toys get a window seat
@toy.high2
1 hey! tall one! a little help?
1 ok, new plan! YOU get it!
1 my arms are from the wrong department!
1 can you reach? you've got that arrow!
2 you have a mouse. use it
2 it has to come down sometime. so I wait
2 one of us should really do something
2 no rush. I can look at it from here
@toy.bar.lift
1 the floor is an elevator!
1 going up! who pressed that?
2 the floor is moving. not my idea
2 oh. I take the elevator now
@toy.bar.aside
1 am I in the way? not anymore!
2 yes, yes. I'm moving
";
}
