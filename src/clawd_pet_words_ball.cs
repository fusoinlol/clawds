// Clawd the desktop pet: more words for being picked up, thrown and caught (the same groups as BALL in clawd_pet_talk.cs, where the
// first lines of each stand). How a line is written: top of clawd_pet_talk.cs. What is certain in each group:
//   held         the owner holds him up with the mouse, for some seconds already      held.shaken  and shakes him
//   throw.soft   he has just left the hand, not very fast (four words at most)    throw.hard   very fast, he yells
//   bounce.far   he flies on over the edge onto another screen                    bounce.many  back on his feet after {n} bounces
//   ball.done    back on his feet after a throw       ball.often  the same, at least the fifth throw in a quarter of an hour
//   ball.soft    he was put down gently               caught      plucked out of the air
//   caught.streak  {n} catches without touching the floor        caught.record  {n}, more than ever before
static partial class Voice {
  const string BALL2 = @"
@held
1 this is your captain. we're flying
1 put me anywhere. surprise me!
1 is this a tour?
1 my feet are off the floor!
1 left! no, my left!
1 up is my favorite direction
1 I weigh nothing! almost!
1 crane mode!
1 look, no legs!
1 are we there yet?
1 the floor's so small now
1 this is my flying face
1 a bit to the left. perfect
1 you have a good grip
1 drop me off at the top
1 so this is how birds feel
1 don't let go! or do!
1 I'm the prize! you won me!
1 somebody take a picture!
1 next stop?
1 do you always drive like this?
1 I'm not scared. I'm excited
1 do a loop!
1 aim for the soft pixels
1 my legs still want to walk
1 is this how icons feel?
1 first class! wow!
1 where would you like me?
1 best elevator ever
1 I trust you. mostly
1 pick a spot! I love them all
1 and now, the big swing!
1 I'm hanging here like a coat
1 can we fly past the clock?
1 I'd wave, but I'm holding on
1 one Clawd, ready for delivery
2 I didn't order a ride
2 careful, I'm full of snacks
2 somewhere soft, please
2 this isn't my spot
2 I can walk. I just don't
2 are you moving me or hugging me?
2 ok. but no dropping
2 my feet miss the floor
2 please don't swing. thanks
2 I'd like a window seat
2 this is higher than I agreed to
2 is there food where we're going?
2 at least I don't have to walk
2 wake me when we land
2 your arrow's pointy
2 hold me level. I'm half liquid
2 I'll just hang here, then
2 this side up. it's on the label
2 there was a nap down there for me
2 lower. lower. floor. thank you
2 I hope you know where we're going
2 carried around. how fancy
2 I've decided to allow this
2 more travel than I wanted
2 you break it, you feed it
2 both hands, please
2 don't look at my feet
2 I'm heavier than I look. sorry
2 set me down like an egg
2 I'm calm. this is me being calm
2 if this goes to the fridge, say so
2 ground floor, please
2 gently. I'm an antique
2 I'll remember this
2 ok, that's enough sky
2 I had plans. they were down there
@held.shaken
1 I'm a bottle of juice!
1 there's two of everything!
1 my eyes are still going
1 are you mixing me?
1 I can hear my crumbs rattle!
1 no coins in here! I checked!
1 I'm a maraca!
1 w-w-wait
1 b-b-best ride ever
1 did I pass the test?
1 is it me or the screen?
1 again! no, wait! no, again!
1 I forgot my name. it was a good one
1 who's driving?!
1 my thoughts all fell to the left
1 I see nine arrows!
1 earthquake! small one!
1 I'm not dice!
1 I've got hiccups in my feet
1 is this the washing machine?
1 slower! or faster! just not this!
1 where did the floor go?
1 my left is on the right now
1 am I ready to pour?
1 every idea I had is now one idea
1 shake shake shake! hey!
2 I'm not ketchup
2 my lunch is asking questions
2 keep going and I'll be butter
2 I had everything sorted in there
2 I'm fizzy now. don't open me
2 you've mixed up my naps
2 which one of you did that?
2 my insides want to speak to you
2 I'd like to get off here
2 enough. I'm stirred
2 everything in me moved one seat over
2 you'd be dizzy, too
2 I was calm. remember calm?
2 the world can stop now
2 both of you, stop it
2 my legs are in a knot
2 enough wobble for a year
2 I just saw my own back
2 this isn't how you wake somebody
2 hold still. one of us should
2 I'll need a very long sit after this
2 what did I ever do to you?
2 put me down. wherever down is
2 I think I'm a smoothie
2 that wasn't on the menu
2 something came loose. it was me
@throw.soft
1 off I go!
1 airborne!
1 look, no hands!
1 catch me!
1 yippee!
1 here I come!
1 woohoo!
1 up, up!
1 bird mode!
1 hello, air!
1 lift off!
1 zoom!
1 nice arm!
1 and away!
1 bounce time!
1 wind in my face!
1 make way!
1 tuck and roll!
1 best shortcut ever!
1 I'm a comet!
1 floor, wait there!
1 fly, me, fly!
1 my favorite! air!
1 up I go!
2 oh no, air
2 careful!
2 wait wait wait
2 here we go
2 oop
2 must we?
2 eek
2 mind the walls
2 so much air
2 no no no
2 gently!
2 where's the floor?
2 I don't fly
2 oh dear
2 bad idea
2 I'm a ball now
2 legs in!
2 brace
2 I hate air
2 floor, please
2 this wasn't my idea
2 somebody stop me
2 and up. why
2 I'd rather walk
2 goodbye, balance
@throw.hard
1 ROCKET CLAWD!
1 FASTER!
1 TO THE MOOOON!
1 YEEEHAW!
1 I AM THE WIND!
1 BEST. DAY. YET!
1 WARP SPEEEED!
1 NO BRAKES!
1 WOOOSH!
1 SUPER CLAWD!
1 I CAN SEE TOMORROW!
1 COMING THROUGH!
1 COWABUNGA!
1 SO FAAAST!
1 I'M A SHOOTING STAR!
1 HELLO, WALL!
1 THIS IS LIVING!
1 WHAT AN ARM!
1 LOOK OUT BELOW!
1 FULL SPEED!
1 CATCH ME IF YOU CAN!
1 I HAVE NO WINGS! I DON'T CARE!
1 OUTTA MY WAY!
1 ONE CLAWD, EXPRESS!
2 NOOOOO!
2 TOO FAST!
2 MY SNACKS!
2 WALL! WALL! WALL!
2 PUT ME BAAACK!
2 STOP THE AIR!
2 I REGRET EVERYTHING!
2 I WAS BEING GOOD!
2 THIS ISN'T SITTING!
2 SOMEBODY CATCH ME!
2 I WANT DOWN!
2 MY POOR LEGS!
2 THAT'S A WALL!
2 I'M NOT A BIRD!
2 EYES CLOSED! EYES CLOSED!
2 TELL MY SPOT I LOVE IT!
2 BAD! BAD! BAD!
2 WHO DOES THIS?!
2 I'M A POTATO, NOT A PLANE!
2 I HAD PLANS!
2 OW, IN ADVANCE!
2 NOT LIKE THIS!
2 WHERE ARE THE BRAKES?!
2 THIS IS A COMPLAINT!
@bounce.many
1 {n}! and I'm still round!
1 {n} bounces! write it down!
1 {n}! did you see them all?
1 {n} hits and not one scratch!
1 {n}! who needs legs?
1 {n} bounces! I'm made of rubber!
1 {n}! the walls know my name now
1 {n} bounces! the floor says thanks
1 {n}! I felt like a drum!
1 {n}! that deserves a medal
1 {n}! can we beat that?
1 {n} times boing!
1 {n}! even my shadow's dizzy
1 {n} bounces! that's science!
1 {n}! I could teach this
1 {n}! I lost count and found it again
1 {n}! who's keeping score? me!
1 {n} bounces! the crowd goes wild!
1 {n}! is that a lot? it felt like a lot
1 {n}! and I counted the small ones, too
1 {n}! no ball does it like me
1 {n} bounces! I said hi to every wall
1 {n}! somebody give me a trophy!
1 {n} bounces! one more and I'd be flat
2 {n}. my back counted along
2 {n} bounces. I remember each one
2 {n}. that's enough for this month
2 {n} bounces. I'll be sore in {n} places
2 {n}. why do I know that?
2 {n}. the floor and I need a break
2 {n}. I'm sending a bill
2 {n}. I'd like some of them back
2 {n} bounces. one was plenty
2 {n}. and nobody said sorry
2 {n}. I stopped enjoying it at one
2 {n} hits. the wall's fine, by the way
2 {n}! I'm not proud. I'm a bit proud
2 {n} bounces. I lost a thought on the way
2 {n}. that's how you mash a Clawd
2 {n}. a ball would've complained
2 {n}. I've met every pixel now
2 {n}. let's round it down to zero
2 {n}. I counted to stay calm
2 {n}. next time, try a ball
2 {n} bounces. good thing I have no bones
2 {n}. so that's my workout for the year
2 {n}. I can still hear them
2 {n}. sitting has zero. just saying
@bounce.far
1 new land!
1 hello, other side!
1 I crossed the border!
1 I need a passport!
1 whoa, more screen!
1 exploring! by accident!
1 wrong turn! great turn!
1 I'm abroad!
1 new screen, who's this?
1 look where I am!
1 off to new pixels!
1 hello, neighbors!
1 I went right through!
1 far, far away!
1 now I'm over here!
1 longest trip ever!
1 I'm a traveler now!
1 guess where I am!
1 I'll send a postcard!
1 and into the next one!
1 the gap didn't stop me!
1 this screen's mine now!
1 did I just teleport?
1 same Clawd, new screen!
2 this isn't my screen
2 I didn't pack for this
2 oh good, another screen
2 wrong room, sorry
2 and how do I get back?
2 there's more of it?
2 that's a long walk home
2 lost. thanks
2 who lives here?
2 I was happy over there
2 abroad. without a snack
2 the other screen. of course
2 somebody call me a taxi
2 different screen, same walls
2 this is far from my spot
2 I've been shipped
2 I don't know these pixels
2 next time, ask first
2 I didn't even say goodbye
2 I'm not from here
2 my crumbs are over there
2 excuse me, which screen is this?
2 so there's an outside
2 I'll need directions. and a nap
@ball.done
1 eleven out of ten!
1 one more! I'm warm now!
1 did you see that?!
1 that was ME!
1 I flew! a bit!
1 what a ride!
1 I'd like that every day
1 higher next time!
1 I kept my eyes open! the whole time!
1 you've got a good arm
1 who needs wings?
1 new favorite game!
1 I'm fine! I'm GREAT!
1 the wind! the floor! me!
1 that was a good one!
1 can I throw you now?
1 did anybody film that?
1 ready for round two!
1 that's how you travel!
1 more! with a spin!
1 I was a bird for a second
1 that throw gets a nine. make it ten!
1 my legs came back! hi, legs!
1 and that was only a warmup
1 best part: all of it
1 I left a dent in the air
1 landing? nailed it! sort of!
2 and down. thank you
2 ok. who threw me?
2 I'd like to lie down now
2 was that necessary?
2 let me count my legs. four. phew
2 ground. good old ground
2 that's enough sport for me
2 I'm a sitter, not a flyer
2 I left my stomach up there
2 please warn me next time
2 I don't bounce. I just did, but I don't
2 not bad. never again
2 my dignity landed over there
2 I'll pretend that was a nap
2 I saw my whole life. mostly sitting
2 still in one piece. a flat one
2 I need a snack and an apology
2 the wall says hi
2 well. I'm awake now
2 you owe me a crumb
2 nobody saw my face, right?
2 flying: two stars
2 that's why I never go out
2 give me a minute. or a week
2 I hope that was fun for somebody
2 I've had calmer days
@ball.often
1 let's never stop!
1 you're getting really good at this
1 your arm must be tired. I'm not!
1 I know every wall by name now
1 this is my new job!
1 we should join a league
1 the walls are starting to like me
1 we're a great team!
1 the next one's the best one!
1 I think I'm aerodynamic now
1 do I get air miles?
1 my legs forgot what they're for
1 you throw, I fly. good system
1 not tired! not tired! a bit dizzy!
1 I was a ball in another life
1 keep going, I'm learning so much
1 let's go for the record!
1 the floor and I are old friends now
1 you could do this for a living
1 my shadow can't keep up anymore
1 can we do this at the Olympics?
1 I stopped being scared three throws ago
1 again! I found a new way to scream!
1 throwing me is a very good habit
2 I've stopped asking why
2 do you have any other toys?
2 my legs would like a word
2 I'm out of screams
2 this counts as exercise, right?
2 I've seen this screen from every side
2 maybe throw a cushion for a while
2 I'm starting to expect it
2 I'll bill you by the throw
2 you're getting stronger. great
2 I used to have a shape
2 even the wall's tired
2 let's play the game where I sit
2 tell me when we're done
2 I'd complain, but I'm too dizzy
2 your arm never gets tired. noted
2 nobody throws a cake like this
2 I think you've made your point
2 keep the dignity. I don't need it now
2 I know what's coming. it's air
2 my crumbs are all over the place
2 at this point I'm a ball with opinions
2 we could also just look at each other
2 I've started screaming in advance
@ball.soft
1 like a feather!
1 aww, gentle!
1 thanks for the lift!
1 perfect parking
1 right on my feet!
1 smooth!
1 here's good!
1 you have a gift for this
1 and out we get
1 touchdown! a tiny one
1 thank you, captain
1 I didn't feel a thing
1 the royal way down
1 nice spot! did you pick it?
1 careful hands. I like them
1 I can take it from here
1 door to door service!
1 that's how you put down a Clawd
1 delivered!
1 my feet say hi
1 not even a bump!
1 so soft! do it again!
1 excellent driver!
1 parked. don't forget where!
2 oh. how kind
2 now that's a landing
2 you do have manners
2 ahh. no flying
2 soft. just how I like it
2 I'd recommend you
2 you've practiced
2 good. nothing broke
2 I'll stay right here, then
2 see? nobody had to scream
2 five stars for the driver
2 put down like a cake. lovely
2 not even a wobble
2 that was kind
2 now slowly step away
2 gentle is my favorite speed
2 I didn't spill anything
2 that was almost a hug
2 ok. you may carry me again
2 feet first. as it should be
2 so you can be careful
2 hm. here's fine, too
2 I'm impressed. quietly
2 like a leaf. a heavy leaf
@caught
1 safe!
1 right out of the air!
1 like a pro!
1 whoa, you're quick!
1 throw me back!
1 what a save!
1 I knew you'd be there!
1 out of the sky! into your hand!
1 are you a goalie?
1 that was close!
1 great timing!
1 fast hands!
1 yoink!
1 I was hoping for that!
1 caught in mid whee!
1 that's teamwork!
1 I barely saw you coming!
1 gotcha! wait, you got me
1 smooth! do that again!
1 I didn't even get to land!
1 plucked like an apple!
1 you and me: a circus!
1 and the crowd says ooh!
1 ha! no floor for me!
2 you came back for me
2 phew. close
2 better than the wall
2 I take back what I yelled
2 ok. heart, slow down
2 safe. nobody move
2 saved. I'll name a crumb after you
2 you threw me, you caught me. even
2 good. now hold still
2 not a wall. I'm so happy
2 you have your moments
2 hands beat floors
2 just before the bad part
2 I owe you one. a small one
2 that was the good ending
2 so you do care
2 I'd hug you, but I'm still shaking
2 nice grip. keep it
2 now nobody throw anything
2 a rescue. from you. by you
2 I'd aged a little by then
2 oh. an arrow. my hero
2 let's stop while I'm whole
2 this is the part I like
@caught.streak
1 {n}! we're on a roll!
1 {n} catches! are you a robot?
1 {n}! don't blink now!
1 {n}! no floor at all!
1 {n}! the circus will call!
1 {n}! I forgot how the floor feels
1 {n}! faster! higher!
1 {n}! I believe in your hands!
1 {n}! nobody breathe!
1 {n}! like a yo yo!
1 {n}! we should sell tickets
1 {n}! and not one bruise!
1 {n}! you could juggle eggs!
1 {n}! one more! no, two!
1 {n}! the floor's getting jealous
1 {n}! look at us go!
1 {n}! I'm basically a frisbee!
1 {n}! gravity is losing!
1 {n}! my feet are on vacation
1 {n}! is this a sport? it should be!
1 {n}! I'll never land again!
1 {n}! up, down, up, you!
1 {n}! your hand deserves a medal
1 {n}! keep going! keep going!
2 {n}. you can stop while it's going well
2 {n}. I'm starting to trust you
2 {n}. it only takes one miss
2 {n} catches. and still no snack
2 {n}. fine, that's impressive
2 {n}. let's end on a good one
2 {n}. am I a juggling ball?
2 {n} catches. can I land now?
2 {n}. your hands beat your ideas
2 {n}. don't look away. please
2 {n}. somebody's having fun. not me
2 {n}. I'm keeping my eyes shut
2 {n}. you'd be great with plates
2 {n}. up, down, up. I get it
2 {n}. is the prize sitting?
2 {n}. I hope nobody sneezes
2 {n}. ok, I'm a little proud of us
2 {n}. one of us should get tired soon
2 {n}. this is how pancakes feel
2 {n}. next stop, please
2 {n}. I had a floor once
2 {n}. nobody claps. they might distract you
2 {n}. I've stopped being nervous. I'm numb
2 {n}. I'd like to be put down as a winner
@caught.record
1 {n}! we've never had that many!
1 {n}! the most ever!
1 {n}! history!
1 {n}! new best!
1 {n}! tell everybody!
1 {n}! stop the clocks! a record!
1 {n}! put it on a plaque!
1 {n} catches! nobody beats us!
1 {n}! that goes on the wall!
1 record! record! {n}!
1 {n}! ring the bells!
1 {n}! the old record is crying
1 {n}! we're champions!
1 {n}! that's the top! so far!
1 {n}! somebody write that down!
1 {n}! we broke it! the record, I mean!
1 {n}! I want it on a cake!
1 {n}! and we're not done!
1 {n}! best team on this screen!
1 {n}! call the newspaper!
1 {n}! that number's ours now!
1 {n}! I'll tell my grandkids!
1 {n}! a record, and I'm the ball!
1 {n}! remember where you were today!
2 {n}. a record. let's never beat it
2 {n}. a new best. can I land?
2 {n}. that's the record. we can stop
2 {n}. I'm part of history. a dizzy part
2 {n}. put my name next to yours
2 {n}. more than ever. why?
2 {n}. a record. do I get dinner?
2 {n}. that's worth a small smile
2 {n}. nobody can take that from us
2 {n}. new best. old me
2 {n}. our record. mostly my suffering
2 {n}. that deserves a long sit
2 {n}. a record. frame it and put me down
2 {n}. we peaked. let's retire
2 {n}. I'll tell the crumbs about this
2 {n}. ok, now even I'm impressed
2 {n}. best ever. my knees say never
2 {n}. I'd clap, but you're holding me
2 {n}. a record nobody asked for
2 {n}. the best I ever did, and I did nothing
2 {n}. write it down, then let me go
2 {n}. I'm famous. I feel sick
2 {n}. so this is success. bumpy
2 {n}. we should stop being this good
";
}
