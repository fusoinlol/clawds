// Clawd the desktop pet, the toy box: what they say about the things. Same rules as everywhere (clawd_pet_talk.cs): 1 = the tall
// one (brave, curious, counts, has theories), 2 = the squinty one (dry, cosy, hungry, secretly soft), 0 = either. Every line has to
// be true when it is said and clear to somebody who sees them for the first time. About the nuke: clawd_pet_nukelines.cs.
static partial class Voice {
  const string TOYS1 = @"
@toy.new
1 for me? really?
1 what does it do?
1 I accept!
2 is it heavy? it looks heavy
2 for me. hm. thank you
2 I'll hold it, fine
@toy.hm
1 I'm thinking about it
1 hm. give me a minute
2 not today, thing
2 we just look at each other, it's nice
@toy.seen
1 oh! what's that?
1 something's lying there!
1 a thing! I saw it first
1 that wasn't there before
2 who left this here?
2 is that edible?
2 I know I'm going to end up holding it
2 oh, stuff
@toy.want
1 here! up here! me!
1 ooh, gimme!
1 is it for me? say it's for me!
1 I'm reaching! I'm REACHING!
1 lower! a bit lower!
2 I'd hold that, if it helps
2 you know where I am
2 I'm not begging, these are stretches
2 my arms are this long. just so you know
@toy.caught
1 I HAVE IT! I HAVE IT!
1 out of the AIR! like a frog!
1 mine!
1 nice throw!
1 easy. do it again
2 I caught it. by accident
2 oh. my hands did that
2 ha. still got it
2 a little warning next time
@toy.robbed
1 hey! I was using that!
1 no no no, come back!
1 wait, I wasn't done!
1 that was mine for a whole minute
2 oh. ok. bye then
2 and just like that, it's gone
2 I'm writing this down
2 I wasn't finished, but sure
@toy.cleared
1 where did everything go?
1 it's so tidy. I don't like it
1 who cleaned up in here?
2 all gone. well, more room to lie down
2 finally, I can see the floor
@toy.hop
1 ha! missed!
1 like a jump rope!
1 you have to get up earlier than that!
2 I felt the breeze
2 my knees say no more of that
@toy.missed
1 nope!
1 too high!
2 I live lower than that
2 that had my name on it
@toy.bonk
1 ow. ok. ow
1 my face found it
1 who threw that?
1 it's fine, I have another side
2 ow. lovely
2 of course. of course it hits me
2 I was just standing here
2 that's going on my list

@toy.ball
1 a ball! for ME!
1 it's round on every side!
1 best shape there is
2 a ball. it wants me to move, doesn't it
2 it's rounder than me. barely
@toy.board
1 it's got WHEELS on it!
1 I was born to do this
1 four wheels, no brakes, perfect
2 a bed with wheels, finally
2 my legs can retire now
@toy.guitar
1 I'm in a band now
1 plug me in!
1 six strings, two paws, no plan
2 oh. I know one song. it's slow
2 careful, I get sad with these
@toy.rod
1 I'll catch us dinner!
1 something big lives here, I can feel it
2 sitting still, holding a stick. my sport
2 wake me if it bites
@toy.cake
1 whose birthday is it? please say mine
1 CAKE!
2 oh. oh, it's beautiful
2 nobody talk to me for a while
2 for us both? we'll see
@toy.scope
1 I can see the future with this
1 a very long eye!
1 captain Clawd sees EVERYTHING!
2 good, now I can be nosy from here
2 pointy end to the eye. right?
@toy.paint
1 I'm an artist now, don't rush me
1 I feel a masterpiece coming
2 is the red one jam?
2 fine, I'll express myself
@toy.blanket
1 it's not a blanket, it's a cape
1 I know exactly what this is for
2 oh. oh, it's warm
2 this is the best day
@toy.kite
1 it wants to fly! me too!
1 I just need some wind
2 a very light pet, on a string
2 it pulls. I don't like being pulled
@toy.duck
1 it's looking at me!
1 hello! do you work here?
1 a colleague!
2 oh no. it's cute
2 it has a better smile than me
@toy.jet
1 straps! fire! YES!
1 finally, somebody trusts me
1 is this thing full? it's full!
2 this is a bad idea with straps
2 does it have a low setting?
@toy.magnet
1 it pulls! invisible pulling!
1 science!
2 it makes things come to me. finally
2 heavy, and slightly rude
@toy.plant
1 a tiny tree!
1 I'll raise it as my own
2 hello, small quiet one
2 we have a lot in common. we both sit
@toy.car
1 it has a key! it has a KEY!
1 I don't have a license. let's go
2 cute. where's the back seat?
2 it's small, or I'm big. it's small
@toy.box
1 a rocket! a ship! a castle!
1 it's empty! the best kind!
2 it's my size. it is
2 finally, my own place

@toy.ball.head
1 watch this! no hands!
1 I use my head for this
2 I'll do three. then I retire
2 it keeps coming back. like Mondays
@toy.ball.done
1 and THAT is called ball control!
1 no flowers, please! ok, some flowers
1 my head is ball shaped now
2 nobody expected that. I didn't
2 stop here, while it's going well
@toy.ball.lost
1 the ball got tired
1 so close to a record!
1 it slipped, my head is too round
2 gravity won again
2 I let it go. on purpose
@toy.ball.wall
1 me against the wall
1 wall, are you ready?
2 the wall plays better than some people
2 I kick, it comes back. simple
@toy.ball.gone
1 it didn't come back?
1 the wall kept it. rude
2 good. I was tired
2 the wall quit first
@toy.ball.ride
1 look! I'm in the circus!
1 I am one with the ball
1 up here I'm tall!
2 why did I climb up here
2 nobody move. nobody breathe
@toy.ball.fell
1 I meant to get off there
1 the floor caught me
1 did I look cool until then?
2 yes. this is where I live now
2 I said it. nobody listens
@toy.ball.sit
2 a chair that hugs back
2 boing. boing. this is nice
1 boing! higher! boing! higher!
@toy.ball.sit2
2 don't tell the ball I like it
2 I could work from here
1 I can't stop!
@toy.catch.go
1 catch! ready? catch!
1 paws up!
2 here, you have it
2 catch, but gently
@toy.catch.got
1 ha! easy
1 got it! again!
2 got it. somehow
2 my paws are awake today
@toy.catch.miss
1 almost! I touched it! nearly!
1 the sun was in my eyes
2 it went around me
2 I let that one pass
@toy.catch.sorry
1 I said catch! after
1 sorry! are you dizzy?
2 oops. a bit
2 I aimed for your paws. mostly
@toy.catch.mine
2 my turn is a long turn
2 I have it now. game over
@toy.catch.end
1 we're so good at this
1 not one window broken!

@toy.board.go
1 watch my feet!
1 no brakes, no problem!
2 I'm only going there and back
2 this is fast enough. this is FAST ENOUGH
@toy.board.fell
1 the board stopped, I had plans
1 did you see how far I flew?
1 landed it! with my face!
2 I remember why I walk
2 leave me here a moment
@toy.board.end
1 I could do that all day
1 smooth. so smooth
2 arrived. alive. great
2 that was me, being cool, once
@toy.board.watch
1 now the big trick
1 I've done this a lot. in my head
2 don't look, it's embarrassing
@toy.board.yes
1 I LANDED IT! I'M STILL STANDING!
1 nailed it! first try! today!
2 what. what just happened
@toy.board.no
1 come back! we weren't done!
1 the board did the trick without me
2 it left me. fair
@toy.board.bed
2 a bed that takes me places
2 so close to the floor. perfect
1 I steer with my belly!
@toy.board.bed2
2 are we there yet?
2 I moved without getting up. my dream
1 flat is faster!
@toy.board.taxi
1 I'm opening a taxi company
1 taxi! who needs a taxi?
2 you there, you're the driver now
2 I'll push, but only once
@toy.board.taxi2
1 seat belts! oh. no seat belts!
1 next stop, over there!
2 write to me when you get there
2 fare is one snack

@toy.guitar.one
1 A ONE! A TWO! A NINE!
1 this one's called LOUD!
1 hello, desktop!
@toy.guitar.yeah
1 YEAAAAH!
1 SOLOOOO!
1 I CAN'T FEEL MY PAWS!
@toy.guitar.end
1 thank you! goodnight!
1 no autographs. ok, one
1 that was all of my song
@toy.guitar.soft
2 this one is about soup
2 it only has two notes, both sad
2 a small song, for nobody special
@toy.guitar.softend
2 fin.
2 I have something in my eye
2 that's the whole album
@toy.guitar.asleep
2 good, asleep. it works every time
2 that's what it's for. shh
@toy.guitar.plant
1 this one's for the plant!
2 I read that they like music
0 a little song, so you grow
@toy.guitar.plant2
1 it grew! it's a fan!
2 it moved. I'm not crying
0 same time tomorrow, plant?
@toy.guitar.nuke
1 a song for the big green one!
2 this one goes out to the melon
0 it looks like a good listener
@toy.guitar.nuke2
1 it hums along! hear that?
2 it knows the bass part
1 it has a really deep voice
@toy.guitar.duck
1 duck, this one's for you
2 the duck asked for something slow
0 front row, very small audience
@toy.guitar.duck2
1 the duck didn't blink once!
2 best audience I ever had. silent
0 it wants another one, I can tell

@toy.rod.go
1 I see it. I'm going to get it
1 one good throw, watch
2 why walk, when I can throw
2 come here, small thing
@toy.rod.bite
1 IT'S BITING!
1 it's a BIG one!
2 oh no, it works
@toy.rod.got
1 I caught it! I CAUGHT IT!
1 it fought like a whale!
2 well. it's here now
2 all that, and it isn't food
@toy.rod.duck
1 I caught a duck! it's smiling!
2 one duck. it seems fine with it
@toy.rod.ball
1 a rare round fish!
2 it's a ball. I'll pretend it's a fish
@toy.rod.cake
1 I caught a CAKE!
2 best fish of my life
@toy.rod.kite
1 a flying fish!
2 it's very thin, for a fish
@toy.rod.blanket
2 I caught a nap
1 a flat blue one! very rare
@toy.rod.board
1 a fish with wheels!
2 it even drives itself in
@toy.rod.plant
2 seaweed. in a pot
1 I caught a salad!
@toy.rod.car
1 I caught a car! with a stick!
2 parked it. you're welcome
@toy.rod.box
1 the fish comes in a box now!
2 I caught a house
@toy.rod.sit
1 now we wait. I love waiting. is it over?
1 something's down there, I know it
2 perfect. nothing to do, on purpose
2 shh. I'm busy sitting
@toy.rod.none
1 it was THIS big!
1 it got away! it waved!
2 gone. good, I'd have had to stand up
2 it only wanted to say hi

@toy.scope.mouse
1 I see an arrow. a HUGE arrow
1 I can see every pixel of that arrow
2 there's #me's arrow. it looks lost
2 the arrow is doing nothing. relatable
@toy.scope.other
1 I see a giant! oh. it's you
1 you have crumbs. I can see them all
2 you look worse from close up
2 hello, enormous one
@toy.scope.other2
1 you're much smaller without it
2 ah. that's better. further away
@toy.scope.night
1 I'm looking for the moon in here
1 I counted eleven stars. or icons
2 I look at the stars, they mind their own business
2 it's dark in there. cozy
@toy.scope.wrong
1 everything is so far away!
1 I'm a giant!
2 finally, everybody is far away
2 this way round is better
@toy.scope.wrong2
1 oh. it has a front
2 I know it's the wrong end, I like it
2 the world is nicer when it's small
@toy.scope.end
1 my report: it's all still there
1 I saw things. big things
2 nothing. excellent
2 I've seen enough for today
@toy.scope.high
1 ship ahoy! no. icon ahoy!
1 taskbar ahead!
2 I see the edge. let's not go there
@toy.scope.high2
1 it was a taskbar. again
2 no snacks in any direction

@toy.paint.go
1 hold still, everybody!
1 a new work. it will be big
2 I'll paint what I feel. so, food
2 don't look yet
@toy.pic.answer
1 do I look like that? I look GREAT
1 my mustache is perfect!
2 I don't have a mustache
2 it's horrible. I'm keeping it
";
  const string TOYS2 = @"
@toy.cake.wish
1 blow, and make a wish!
1 I know what I'm wishing for!
2 I wish for more of this
2 shh, I'm wishing
@toy.cake.wished
1 I can't tell you. it's a rocket
2 it came true, it's cake
@toy.cake.bite
1 mmh! it tastes like a birthday!
1 one piece. I'm being very good
2 oh. oh yes
2 I taste vanilla, and joy
@toy.cake.more
2 that was the small piece
2 just making it straight
2 the cake asked me to
@toy.cake.left
1[!sit] {x} pieces left, I counted
1 there are {x} left. I'm saving them
@toy.cake.gone
1 all gone. I'm proud and a bit sick
2 finished it. somebody had to
@toy.cake.empty
1 where is it? it was RIGHT here
1 maybe it's under the plate. no
2 an empty plate. the saddest thing there is
2 don't look at me
@toy.cake.smell
1 it smells SO good. just a bit closer
1 I'm only smelling it
@toy.cake.face
1 I regret nothing
1 it's even better from inside
2 mmmpf. good
@toy.cake.guard
2 nobody touches this
2 I'm only watching it. for safety
@toy.cake.guard2
2 pieces keep going missing. strange
2 I'll have to eat the evidence
@toy.cake.for2
1 one for you, one for me!
1 we share, that's the rule
2 I brought cake. be nice to me
2 I cut, you choose. no. I choose
@toy.cake.count
1 wait. you had {x}!
1 I counted. {x} for you!
@toy.cake.so
2 {x}? I felt like fewer
2 you count, I eat. teamwork
@toy.cake.fair
1 exactly fair, I counted!
1 we're so good at sharing

@toy.blanket.hero
1 I'm SUPER CLAWD!
1 never fear, I'm here!
1 somebody needs help! somewhere!
2 this is a costume. I'm not enjoying it
@toy.blanket.fly
1 up, up, and
1 now I fly!
2 I jump, then I lie down
@toy.blanket.land
1 crime is over for today
1 the floor needed saving
2 nailed the lying down part
@toy.blanket.nap
1 only testing it. for a minute
1 superheroes sleep too
2 do not disturb. ever
2 if anybody asks, I'm laundry
2 finally. my real job
@toy.blanket.nap2
1 how long was I gone?
2 I had soup in my dream
2 five more hours
@toy.blanket.boo0
1 hehe. nobody knows it's me
2 I'm a ghost. leave me alone
@toy.blanket.boo
1 BOOOO!
1 I'm a ghoooost!
2 boo. or whatever
2 I haunt this desktop now
@toy.blanket.me
1 it was me! the whole time!
1 did I scare you? a little?
2 it's warm under there, by the way
2 ghosting is tiring
@toy.blanket.seen
1 the blanket is ALIVE!
1 I wasn't scared! YOU were scared!
2 nice feet, ghost
2 hello, blanket

@toy.kite.go
1 run first, then it flies!
1 come on, wind!
2 fine. one run. one
2 it had better be worth the steps
@toy.kite.up
1 it's UP! look how high!
1 it's dancing!
2 ok. that's quite nice
2 it does all the work. I like it
@toy.kite.gust
1 WOOOOAH!
1 I'M THE KITE NOW!
2 put me DOWN!
2 I DID NOT ORDER THIS
@toy.kite.down
1 one more! higher! no, lower!
1 I flew! by accident!
2 I miss the floor when I'm not on it
2 never let go. also, never again
@toy.kite.tie
1 tied on! what could happen?
2 I'll just tie it to me, so I can nap
2 now my paws are free for nothing
@toy.kite.where
1 I moved! I was asleep!
2 I fell asleep over there
2 best walk I ever slept through

@toy.duck.ask
1 duck, you're smart. am I tall?
1 tell me honestly, duck. nice hat?
1 duck, what's my horoscope?
2 duck, should I get up today?
2 be honest, duck. is there cake?
@toy.duck.what
1 hm? speak up!
1 say that again?
2 mhm. and how did that make you feel?
2 I'm listening, take your time
@toy.duck.says
1 it said YES!
1 it says I'm the tallest!
2 it says lie down. it's a doctor
2 it said no. I like this duck
@toy.duck.last
1 ok, ok, you win
2 it always has the last word
2 rude, but correct
@toy.duck.hat
1 new hat! it has a face!
1 balancing! nobody sneeze!
2 it's not a hat, it's a friend
2 not one word about the duck
@toy.duck.fell
1 duck overboard!
1 I bowed. it didn't
2 oops. sorry, captain
2 it jumped. I saw it
@toy.duck.joke
1 what do you call a fish with no eyes? fsh!
1 why did the crab never share? he was shellfish!
1 what do clouds wear? thunderwear!
2 I'd tell you a joke about pizza, it's too cheesy
2 what's orange and sounds like a parrot? a carrot
@toy.duck.silent
1 nothing? not even a smile?
1 tough crowd
2 it's smiling. it was smiling before, though
2 yes, I didn't laugh either
@toy.duck.laughs
1 HA! it laughed!
2 there. it only needed help
@toy.duck.sea
1 your ship is ready, captain duck!
2 in you go. it's dry, but it's yours
@toy.duck.sea2
1 big waves today!
1 storm! hold on, duck!
2 calm sea, one passenger, no snacks
2 it isn't even seasick

@toy.jet.count
1 three! two! I'm skipping one! GO!
1 all systems yes!
2 who reads the manual. not me
@toy.jet.up
1 WOOOOOOHOOOO!
1 I CAN SEE MY HOUSE!
2 TOO HIGH, TOO HIGH
@toy.jet.end
1 AGAIN! no. wait. AGAIN!
1 I touched the sky, it's soft
1 which way is down? this? great
2 I'm a floor person
@toy.jet.loud
2 only the lowest setting. thank you
2 I'm not flying. I'm sitting higher
1 today I'll go slow. I promise
@toy.jet.chair
2 now THIS is a chair
2 no legs on it. no legs on me
2 somebody bring me soup up here
1 I'm floating! like a boss!
@toy.jet.warm
2 warm behind too. ten out of ten
2 I'm keeping it on Sundays
1 my feet fell asleep in the air!

@toy.magnet.go
1 let's see what it likes!
1 come here, metal things!
2 I point, it comes. in theory
2 pulling without walking. yes
@toy.magnet.clack
1 IT JUMPED ON!
1 CLACK! did you hear that?
2 oh. it came. it really came
2 that was faster than expected
@toy.magnet.off
1 let go! LET GO!
2 off. off! bad magnet
@toy.magnet.end
1 it had to say goodbye first
1 they're in love, I think
2 I'm not doing that twice
2 now I know how it works. too well
@toy.magnet.stuck
1 I'M STUCK! this is GREAT!
1 it's got me!
2 well. I live here now
2 I walked toward it. not on purpose
@toy.magnet.likes
1 it likes me!
1 it didn't want me to leave
2 clingy. big, green and clingy
2 it's nice to be wanted
@toy.magnet.mouse
1 I'm going to catch the arrow with it!
1 come here, arrow!
2 arrow. come. sit
@toy.magnet.nothing
1 the arrow isn't made of iron. I checked
2 nothing. it's like calling a cat

@toy.plant.talk
1 you can do it, plant! grow!
1 once upon a time there was a leaf
1 stand up straight, little one
2 I talk to you because you don't answer
2 how was your day? mine too
2 no hurry. I don't hurry either
@toy.plant.grew
1 IT GREW! I SAW IT!
1 a new leaf! I'll name it Leaf
2 look at you. all grown up
2 I didn't do anything. best result ever
@toy.plant.big
1 it's done growing! I raised that!
2 fully grown. now you can move out
@toy.plant.hide
1 nobody can see me
1 I'm a bush now
2 I'm a plant. plants don't get up
2 water me on sundays
@toy.plant.found
1 how did you find me?
1 did the eyes give it away?
2 ok, you found me. well done
2 it's the feet, isn't it
@toy.plant.small
1 so small, but trying so hard!
1 it's one paw tall
@toy.plant.tall
1 it's nearly as tall as me!
1 taller than last time, I'm sure!
@toy.plant.note
1 I'll remember that number. what was it?
1 at this speed it's a tree by Friday

@toy.car.key
1 first you wind it. then you run!
1 more! more! a bit more!
2 I turn this, it does the rest
2 this counts as my exercise
@toy.car.go
1 GO! GO! wait for me!
1 not without me! come back!
2 there it goes. with my whole effort
2 wait, I have to follow it now?
@toy.car.end
1 it's tired. me too!
1 best driver I ever chased
2 finally. it ran out
2 I walked. are you happy, car?
@toy.car.in
1 I fit! watch!
2 I'm not too big, it's a small car
@toy.car.brum
1 BRRRRUM!
1 out of the way!
2 brum. I guess
@toy.car.stop
1 out of gas. it's a long walk home
2 parked. perfectly
@toy.car.driver
1 the duck gets to drive today
2 duck, take the car
@toy.car.bye
1 bye! drive safely!
2 don't call me from the road
@toy.car.crash
1 it has no driving license, does it?
2 that dent was there before

@toy.box.fits
1 it fits! kind of! it fits!
2 see? my size
2 it fits. don't look at the sides
2 I'm in. mostly
@toy.box.stay
1 I live here now. visiting hours are over
2 I'm not getting out. ever
2 smells like new. I love it
@toy.box.stuck
1 it doesn't want to let me go
2 I'm not stuck. I'm staying
2 give me a second. or an hour
@toy.box.rocket
1 the rocket is ready! hold your hats!
2 to the moon. gently
@toy.box.sea
1 set sail! the floor is water!
2 a boat. of course it's a boat
@toy.box.race
1 ready, set, GO!
2 how fast does a box go? let's not
@toy.box.there
1 we're here! it looks like home!
1 best flight ever, barely any bumps
2 we moved a tiny bit. I'm exhausted
2 I don't see a moon
@toy.box.sneak
1 nobody look. there's nobody in this box
2 this is an empty box. go away
@toy.box.boo
1 HAPPY BOXDAY!
1 IT'S ME!
2 hello. it was dark in there
2 tadaa
@toy.shop.open
1 the shop is open! one of everything!
1 fresh from the floor! come and look!
2 I sell this. I don't know what it is
@toy.shop.price
1 hardly used! only one paw print!
1 special price, today only: one hug
2 it costs a sandwich
2 no refunds. I'd have to get up
@toy.shop.free
1 ok, ok, you can have it for free
2 nobody? good. I'm keeping it
2 closed. lunch
@toy.can
1 hey! wrong can!
1 hello. I am NOT garbage
1 was that really necessary?
1 wrong address!
2 so I'm garbage now. good to know
2 very funny
2 it's actually quite roomy in here
2 so this is what you think of me
@toy.can2
1 we will never speak of this
1 do I smell? be honest
1 I'm telling EVERYBODY
2 and now I need a bath
2 I've had worse naps
2 next time, knock first
@toy.can3
1 hahaha! sorry. are you ok?
1 you still have something on your head
2 it suits you
2 I didn't see anything
";
}
