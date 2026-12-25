// Clawd the desktop pet: what he says in the first ten big stories (clawd_pet_solo1.cs, clawd_pet_solo2.cs, clawd_pet_two1.cs). When:
//   tramp.idea = he hopped twice by himself and it was far too low. tramp.watch = he stands on the trampoline, out of breath, now the big
//     jumps come. tramp = two somersaults and a landing on his feet. tramp.rim = he came down on the edge, was thrown off, slapped the
//     trampoline, and it hit him back. tramp.fixed = he went through it head first and has just put a plaster on the hole. tramp.nest = he
//     comes back from above the screen with a nest on his head, tramp.bye = the dove flies away with it.
//   bowl.idea = he has measured the empty floor with one eye. bowl.pin = one pin nearly fell, it stands again. bowl.soft = the first throw
//     stops halfway, bowl.some = it gets three pins. bowl.all = all ten, bowl.spare = the other seven. bowl.wind = the ball stopped just
//     before the pins and he blew them over. bowl.stuck = his paw is stuck in the ball. bowl.last = one of the ten still stands.
//   toast.idea = his belly rumbles. toast.wait = the lever is down. toast = he caught both slices without looking. toast.you = he has eaten
//     one and holds the other one out to the owner. toast.hat = the slice landed on his head. toast.gone = it left through the top of the
//     screen, toast.bite = and comes back with bites in it.
//   rake.idea = leaves came down everywhere. rake.heap = the heap is done. rake = he jumped over the rake and it got him from behind.
//     rake.row = five more came down, rake.gone = he walked into all of them and now they vanish. rake.got = he caught the handle.
//     rake.jump = he lies in the heap, one leaf on his head, rake.again = the leaves are everywhere again.
//   fall.up = it gets dark around his feet, he looks up. fall.feather = it was only a feather. fall.piano = a piano came down where he
//     stood. fall.follow = the dark spot follows him. fall.hat = a hat with a propeller came down on his head. fall.clever = he stepped
//     aside, the anvil missed him. fall.heavy = the anvil is in the suitcase now, and the suitcase does not move.
//   weights.idea = he has looked at his muscles. weights.feather = he lies flat under the bar. weights.easy = it is very light (the discs
//     fell off, or they are balloons). weights.did = he really lifted it. weights.up = the balloons lift him.
//   corn.idea = he feels like popcorn. corn.wait = nothing pops yet. corn.full = he ate the whole heap and one popped out again. corn.face =
//     he is covered in it. corn.one = he ate five of the six himself, one popped. corn.burp = the others popped inside him.
//   magnet.idea = the magnet got a nut. magnet.pull = it drags him along. magnet.stuck = it sticks to the edge of the screen. magnet.knight =
//     a bucket, a lid and a fork. magnet.run = a wave of iron comes after him. magnet.tidy = he threw the magnet away, they all hang on it.
//   seesaw.idea = he has a stand, the other one has the board. seesaw = he is high up. seesaw.gone = the other one left through the top of the
//     screen. seesaw.anvil = he comes back and an anvil sits there. seesaw.level = level, with hats and cups. seesaw.sorry = the other one
//     landed hard.
//   sumo.idea = who is stronger? sumo.win = he held him off with one paw, yawned, let go, and the other one ran out. sumo.side = he hopped, the
//     other one ran out under him. sumo.tip = one touch on the nose, and the other one fell over. sumo.both = both lie on their backs.
//     sumo.tickle = he is tickled with a feather. sumo.tea = they sit in the ring, the cups come next.
static partial class Voice {
  const string PLAYW1 = @"
@x.tramp.idea
1 my legs need backup!
1 that was it? I can go higher!
1 the floor isn't helping at all!
1 too low! I need something bouncier!
1 I know just the thing. springs!
1 hopping is fine. FLYING is better!
1 four inches. I want forty!
1 what this jump needs is a trampoline!
1 good legs, wrong floor!
1 why jump small when you own a trampoline?
1 the ceiling thinks it's safe. ha!
1 I was born for more up!
1 up! I want more up!
2 two inches. embarrassing
2 there must be a lazier way up
2 my knees would like some springs
2 the floor gives nothing back
2 I do own a trampoline, actually
2 jumping, but with help. yes
2 all that work for two inches
2 let something else do the jumping
2 I was up there for half a second
2 my legs say no. springs say yes
2 up is nice. getting there isn't
2 a floor with some give. that's what I want
2 I need a floor that believes in me
@x.tramp.watch
1 watch this! don't blink!
1 okay, that was the warm-up!
1 and now the jump of the DAY!
1 ready? I'm ready! are you ready?
1 eyes on me! here I go!
1 three! two! one! ish!
1 you'll want to remember this!
1 count my spins! out loud!
1 next stop, way up there!
1 that was gentle. this won't be!
1 springs, don't fail me now!
1 deep breath. BIG jumps!
1 I've got one more gear!
2 fine. one big one
2 watch closely. I won't repeat it
2 now the part I haven't practiced
2 if this goes wrong, look away
2 goodbye, dignity
2 okay. the fancy version
2 I've been saving energy for this
2 no clapping yet
2 my stomach voted against this
2 one proper jump. then a snack
2 in my head this always goes well
2 how hard can up be
2 everybody stay calm. especially me
@x.tramp
1 NAILED it! both flips!
1 TWO flips! did you count?
1 and I stuck the landing!
1 ten out of ten! I was the judge!
1 two flips, zero crashes!
1 please tell me you saw that!
1 upside down twice! on purpose!
1 that one goes in my memoirs!
1 feet first! FEET FIRST!
1 the floor never saw me coming!
1 somebody frame that jump!
1 flip, flip, floor! perfect!
1 I'd pay to see that!
2 I felt nothing
2 two flips. and I kept my lunch
2 landed it. I'm as surprised as you
2 that's my exercise for the year
2 elegant. that's the word you want
2 my stomach will land any minute
2 both flips were on purpose
2 I saw my own feet go by
2 no, I won't do it again
2 that was the plan. both times
2 you may clap now
2 upside down, everything looks the same
2 the floor and I are friends again
@x.tramp.rim
1 who put a rim there?!
1 it hit me BACK!
1 hey! no hitting!
1 ow! okay, we're even!
1 who taught you that?!
1 two to nothing for the trampoline!
1 I only touched you a LITTLE!
1 unfair! you have springs!
1 are we fighting? I'm losing!
1 first the edge, now this?!
1 slaps bounce back! good to know!
1 hey! I only jumped on you!
1 I'm telling everyone about this!
2 it started it
2 fine. I deserved that
2 beaten by sports equipment
2 note to self: it hits back
2 I'd like to speak to its manager
2 so that's how it is between us
2 the trampoline won. twice
2 okay. no more slapping
2 that's what I get for touching it
2 even my revenge bounced
2 we're not friends anymore
2 I'll forgive it. eventually
2 ouch. and ouch for my pride
@x.tramp.fixed
1 good as new!
1 one bandage, all better!
1 nobody will ever know!
1 doctor Clawd saves the day!
1 there! stronger than before!
1 shh! you didn't see a hole!
1 all patched up! brave trampoline!
1 a bandage and a kind word!
1 hole? what hole?
1 fixed it! I'm so handy!
1 it only needed a little love!
1 no jumping for a week, trampoline!
1 and that's why I carry bandages!
2 there. never happened
2 nobody looks at the middle anyway
2 one bandage. that'll hold an elephant
2 it was like that when I got here
2 we tell no one
2 professional work. don't touch it
2 if anyone asks, it's a design
2 my head made a window. I closed it
2 that's my whole repair budget
2 looks better than before. almost
2 rest now. you've been through a lot
2 I break it, I fix it. eventually
2 it covers most of the hole. most
@x.tramp.nest
1 shhh, they're asleep!
1 I went up alone. I came back with eggs!
1 is that a nest? on MY head?
1 don't move! I'm a tree now!
1 eggs! I'm responsible for eggs!
1 nobody sneeze!
1 a souvenir from up there!
1 congratulations to me! I have eggs!
1 what did I hit up there?!
1 hello, tiny eggs! I'm your driver!
1 new hat! it has eggs in it!
1 careful steps. very careful steps!
1 somebody up there lost a house!
2 great. I'm a tree
2 somebody's home is on my head
2 I'm not sitting on them
2 quiet. there are eggs up there
2 I only wanted to jump
2 warm, though. the nest, I mean
2 don't say omelet
2 so this is how you become a parent
2 my head has tenants
2 nobody told me it was occupied up there
2 I hope nobody hatches
2 this wasn't in the trampoline manual
2 okay. slow movements from now on
@x.tramp.bye
1 bye, eggs! be good!
1 call me when they hatch!
1 sorry about the house!
1 fly safe! don't drop them!
1 I'll miss being a tree!
1 name one after me!
1 bye! lovely family!
1 that's one strong bird!
1 say hi to the neighbors up there!
1 come visit! bring the kids!
1 best babysitting I ever did!
1 goodbye, tiny roommates!
1 wow. she carried the whole house!
2 bye. no hard feelings
2 they grow up so fast
2 my head feels empty now. no jokes
2 send a postcard
2 and there goes my hat
2 that's that. just me again
2 good tenants. very quiet
2 bye, breakfast. I mean, kids
2 she took it well
2 tell them I was a good tree
2 I was just getting used to it
2 take care. it's windy up there
2 one change of address. done
@x.bowl.idea
1 this floor is BEGGING for bowling!
1 so much floor! so few pins!
1 long, flat, empty. bowling time!
1 it's a bowling alley! it just didn't know!
1 you know what fits here? ten pins!
1 perfect! straight as a ruler!
1 I measured it with my eye! bowling!
1 smooth floor, strong arm. let's go!
1 what a lane! somebody should throw something!
1 nobody's using this floor? MINE!
1 pins over there, hero over here!
1 time for a very heavy hobby!
1 I feel a strike coming!
2 a long empty floor. how sad. bowling?
2 looks like a lane to me
2 all this floor and nothing knocked over
2 something could roll here
2 I'd like to throw one heavy thing
2 no running, lots of noise. my sport
2 flat floor. that's half the work done
2 bowling. mostly standing around. perfect
2 it's about ten pins too empty
2 good length. for bowling, I mean
2 I'd like to knock something over, politely
2 this floor was made for rolling
2 the only sport where the ball comes back. sometimes
@x.bowl.pin
1 phew! it stands!
1 nobody breathe near it!
1 straight! well, straight enough!
1 got you, wobbly!
1 one touch from the master!
1 stay! good pin!
1 that was close! too close!
1 one of them always wobbles!
1 standing proud! like me!
1 don't you dare fall now!
1 saved it with one paw!
1 ten of ten, standing tall!
1 don't move until I say so!
2 every family has one like that
2 stay. please
2 okay. no sudden noises
2 that took ten years off me
2 straight enough for me
2 steady now. I know the feeling
2 it leaned. we've all been there
2 that's one pin with character
2 now stay like that until I ruin it
2 I've never cared so much about a pin
2 my whole heart just wobbled
2 crooked is fine. fallen isn't
2 fixed. I should charge for this
@x.bowl.soft
1 that was a practice ball!
1 too gentle! I was being NICE!
1 it got tired!
1 okay, more muscle next time!
1 is the floor uphill?!
1 the pins are laughing at me!
1 halfway! that counts as half!
1 roll! roll! aaand it stopped!
1 I blinked and it quit!
1 that one was just to scare them!
1 slowest ball in history! a record!
1 my arm was still asleep!
1 come on, ball! that's not a finish line!
2 it gave up. I respect that
2 halfway. a good place to rest
2 that's exactly my morning speed
2 the pins didn't even look up
2 wait for it. no. never mind
2 a ball after my own heart
2 a little short. story of my life
2 I was being polite to the pins
2 and now I have to go get it
2 it needed a push. so do I
2 no rush, ball. really
2 that was my gentle side
2 it lost interest. so did I, nearly
@x.bowl.some
1 three! three is a start!
1 three down! seven to go!
1 only three?! they look scared, though!
1 a practice ball! and it still got three!
1 three! I didn't even aim!
1 I'll call those three a warning!
1 three fell! the others got the message!
1 not ALL of them! but not bad!
1 okay, who's next? all of you!
1 my arm's still warming up! three already!
1 that was me being gentle!
1 three pins! one tiny throw!
1 good! now the other seven!
2 three. I've had worse mornings
2 three fell. the rest pretend not to notice
2 three. let's not get excited
2 a small win. three small wins
2 seven left. they look nervous. good
2 that was the polite version
2 three down. I could stop here
2 well. at least it got there
2 three. the easy ones, probably
2 I'd call that a soft opening
2 some fell, some are stubborn. I relate
2 three out of ten. room to grow
2 not great. not zero
@x.bowl.all
1 STRIKE!
1 all ten! ALL TEN!
1 not one left standing!
1 what a throw! what an arm!
1 did you hear that crash?!
1 every single one! I'm counting again!
1 pins: zero! me: ten!
1 they never had a chance!
1 that's how it's done, everybody!
1 who wants an autograph?!
1 one ball, ten pins, zero mercy!
1 I'm framing this floor!
1 down they go! all of them!
2 well. that was the plan
2 all of them. I'm a little scared of me
2 strike. I'd like a snack now
2 well. that's settled
2 ten pins. one nap. fair trade
2 I barely touched them
2 and that's why I never practice
2 quiet now. so peaceful
2 they were tired anyway
2 I'd do that again. tomorrow
2 that felt better than it should
2 good ball. nice ball
2 lying down. it suits them
@x.bowl.spare
1 SPARE! all gone!
1 and down go the other seven!
1 that's everybody! goodnight, pins!
1 two throws! ten pins! ha!
1 the second one is always the best!
1 seven at once! did you SEE?!
1 nobody left to hit! hooray!
1 told you they'd fall! all of you!
1 clean floor! empty lane! what a day!
1 first three, then the rest! I planned it!
1 and THAT'S how you finish a job!
1 the last seven never saw it coming!
1 second try! best try!
2 a spare. a strike with a break in it
2 the other seven. as promised
2 two throws. I like to take my time
2 all down. nobody's in a hurry here
2 spare. I'll take it
2 done. in two easy steps
2 seven at once. I surprised myself
2 all of them. now who picks them up
2 first three, then seven. I can count
2 well. I finished something
2 a second try. always underrated
2 everybody's lying down. I'm jealous
2 the second ball was personal
@x.bowl.wind
1 must have been the wind!
1 wow! that ball had a late effect!
1 I touched NOTHING! with my paws!
1 they fainted! it happens!
1 what? I was just breathing!
1 good lungs count as skill!
1 the rules don't mention breathing!
1 strike! kind of! shh!
1 a light breeze! very local!
1 did you feel that draft?
1 keep this between us, okay?
1 delayed strike! very rare!
1 my breath is a weapon! ha!
2 drafty in here
2 I exhaled. it's allowed
2 a breeze. don't look into it
2 we'll call that a strike
2 teamwork. me and the air
2 they fell on their own. nearly
2 I have a strong sigh
2 that's what they get for standing there
2 no paws were used
2 check the rules. take your time
2 weather. what can you do
2 oh no. anyway
2 I was only whistling
@x.bowl.stuck
1 it won't come off!
1 I have a new paw! it's HEAVY!
1 uh oh. we're one now!
1 let go! no, YOU let go!
1 help! the ball ate my paw!
1 well, I live with a ball now!
1 next time I check the hole size!
1 who makes holes this small?!
1 okay. don't panic. PANIC!
1 I'm half bowling ball!
1 it likes me too much!
1 come out, paw! dinner's ready!
1 stuck! officially stuck!
2 great. I have a ball for a paw
2 we'll just have to live like this
2 it was a tight fit going in
2 I knew that hole looked hungry
2 so this is a long relationship
2 nobody panic. I'm already doing it
2 could be worse. could be both paws
2 my paw has retired
2 well, I won't blow away
2 pull gently. or not at all
2 this is why I don't do sports
2 hello, ball. I guess it's us now
2 does anybody have butter
@x.bowl.last
1 FALL! fall already!
1 oh come ON!
1 nine! and one showoff!
1 you! yes, you! down!
1 that pin is cheating!
1 it winked at me! I saw it!
1 one! just ONE left!
1 why are you like this, pin?!
1 nine friends fell. and you?!
1 don't you smile at me!
1 it wobbled! that's HALF down!
1 what is it made of?!
1 somebody glued that one!
2 of course. one has to be special
2 nine of ten. the tenth has opinions
2 stubborn. I respect it. a little
2 everyone else is lying down, pin
2 I've seen that look. in the mirror
2 there's one in every crowd
2 we can do this all day. please not
2 fine. stand there. see if I care
2 and I was about to go home
2 it's mocking me. quietly
2 the lazy way didn't work
2 just lean a little. for me
2 nine is a lovely number
@x.toast.idea
1 my belly just voted. TOAST!
1 you know what I need? TOAST!
1 emergency! I'm hungry!
1 hear that rumble? that's toast o'clock!
1 crunchy! warm! toast! now!
1 warm bread! best idea bread ever had!
1 my tummy's making plans without me!
1 all systems empty! bring bread!
1 bread is good. HOT bread is better!
1 I could eat a whole LOAF!
1 stomach says toast! I obey!
1 nothing fixes a day like toast!
1 hungry! it just hit me!
2 I'm having a toast feeling
2 my stomach has sent a letter
2 I could eat. I can always eat
2 small hole in my belly. toast-shaped
2 time for something warm and square
2 hungry. surprise
2 one slice. or a loaf. we'll see
2 bread, but warmer. that's the plan
2 my belly growled. I agree with it
2 no more thinking until there's toast
2 toast is just bread with ambition
2 I was going to do something. toast instead
2 a snack would fix most of this
@x.toast.wait
1 and now we wait! I hate waiting!
1 hurry up, toast!
1 done yet? now? how about now?
1 the longest minute of my life!
1 I can smell it already! almost!
1 don't burn! I believe in you!
1 cooking is mostly staring!
1 I'm watching you, toaster!
1 count with me! one! two! nine!
1 chef at work! stand back!
1 any second now! ANY second!
1 brown but not black! please!
1 it's glowing! it's HAPPENING!
2 and now, nothing. my favorite part
2 good things take two minutes
2 no rush. yes rush
2 I'll just stand here and drool
2 waiting. I'm quite good at it
2 golden, please. not charcoal
2 don't rush the bread
2 a watched toaster never pops
2 this is what patience smells like
2 wake me when it jumps
2 it's warm over here. nice
2 the toaster works. I supervise
2 if it burns, I saw nothing
@x.toast
1 caught them! BOTH of them!
1 didn't even look!
1 left paw! right paw! TOAST!
1 that's called timing!
1 looked away, caught both!
1 toast ninja! that's me!
1 zero toasts were dropped!
1 I could do that with six slices!
1 and the audience goes NUTS!
1 two for two! warm ones!
1 years of hunger trained me for this!
1 tell me that wasn't smooth!
1 fresh from the air!
2 the trick is not to look
2 it knows where it belongs
2 my only sport
2 I've dropped enough to learn
2 caught. never doubted it. much
2 when it's food, I'm fast
2 both of them. one for each cheek
2 straight to the chef
2 reflexes. only for bread
2 you pretend you don't care. it comes
2 warm landing
2 that's what hunger does to a body
2 that goes on my resume
@x.toast.you
1 this one's for you! here!
1 want a bite? it's still warm!
1 come closer! open wide!
1 one for me, one for you! deal?
1 saved you a slice! the good one!
1 take it! before I do!
1 you look hungry! are you hungry?
1 sharing! look, I'm sharing!
1 last chance! three! two!
1 chef's choice! I'm the chef!
1 guests first! that's you!
1 come on! it fits through the screen!
1 I only chewed the other one!
2 here. I'm not a monster
2 one for you. don't get used to it
2 take it. quickly, before I think
2 want it? say no. please say no
2 I'm offering. that's rare
2 it's yours if you can reach it
2 toast? no? okay
2 my last slice. think about that
2 go on. I counted them. it's fine
2 see? I share. sometimes
2 for you. with love and crumbs
2 warm, square, for you
2 speak now or watch me eat it
@x.toast.hat
1 new hat! it's warm!
1 does it suit me? it smells great!
1 fashion you can EAT!
1 my head is toasty! get it?
1 perfect fit! straight from the toaster!
1 look! I'm a sandwich!
1 every hat should smell like this!
1 hat first, snack later!
1 it landed like it knew me!
1 I'm wearing lunch!
1 ten out of ten, would wear again!
1 good thing there's no butter on it!
1 the bread has chosen me!
2 a hat. and later, dinner
2 warm. I'm keeping it on
2 at least I know where it is
2 finally a hat I understand
2 it's not mine, it just lives there
2 I look delicious
2 goes with everything. even jam
2 my size. and medium brown
2 nobody laugh. it's warm
2 practical. you can't eat a beret
2 the crust brings out my eyes
2 I've worn worse
2 so this is fine dining
@x.toast.gone
1 where's my TOAST?!
1 come back! I love you!
1 it's in space now!
1 that toaster has POWER!
1 what goes up must... hello?
1 my toast has left the building!
1 too strong! way too strong!
1 any second it comes down! aaany second!
1 goodbye, little astronaut!
1 did anybody see where it went?
1 that was my favorite slice!
1 okay, who turned it up to ten?!
1 first toast in orbit! and it's MINE!
2 well. there goes lunch
2 that was a healthy toast
2 it'll come back when it's hungry
2 some toast wants to be free
2 and I was so close
2 gone. like all good things
2 I'll wait. it has to land somewhere
2 the ceiling gets a snack
2 the toaster has a temper
2 up there. of course
2 I hope somebody enjoys it
2 so long, crunchy friend
2 note to self: setting one
@x.toast.bite
1 who was that?!
1 hey! somebody ATE some!
1 it had corners when it left!
1 that's MY toast! who are you?!
1 show yourself, toast thief!
1 I can see teeth marks!
1 bite marks! this is a crime scene!
1 you could've ASKED!
1 the sky has TEETH!
1 was it at least good?!
1 next time I'm charging you!
1 my poor toast! look at it!
1 come down here and say sorry!
2 I know you're up there
2 somebody up there owes me a corner
2 at least leave a tip
2 they didn't even finish it
2 so that's who lives up there
2 I was going to do that myself
2 you're welcome. I guess
2 no manners in the sky either
2 I'd have shared. no, I wouldn't
2 small mouth. big nerve
2 they liked it. good taste
2 fine. we split it
2 already chewed. saves me some work
@x.rake.idea
1 who cleans that up? oh. ME!
1 leaves! everywhere! okay, rake time!
1 the floor disappeared!
1 a whole tree just fell on me!
1 that's a LOT of leaves!
1 don't worry! I've got a rake!
1 this calls for a professional!
1 hey, wind! you forgot something!
1 I counted them! too many!
1 pretty! and a huge mess!
1 where did they come from? there's no tree!
1 give me five minutes! and a rake!
1 somebody shook a tree! not me!
2 great. outside came inside
2 somebody has to rake this. oh no. me
2 I liked the floor better before
2 and there isn't even a tree here
2 I'll do it. nobody ask me again
2 there goes my break
2 they looked so nice up there
2 the wind never cleans up after itself
2 leaves. nature's laundry
2 fine. where's the rake
2 I could leave them. ha. leave
2 one leaf is nice. this is work
2 pretty. until you hold the rake
@x.rake.heap
1 look at that heap! I built that!
1 done! not a leaf left!
1 now THAT is a pile!
1 biggest heap on the whole screen!
1 beautiful! I could jump in! no! later!
1 clean floor! happy me!
1 Mount Clawd! it's official!
1 stand back and admire it!
1 one pile! zero mess!
1 I should do this for a living!
1 from chaos to mountain! ta-da!
1 that wasn't so hard! phew!
1 every leaf knows its place now!
2 done. I'd like a chair now
2 not a bad heap
2 looks soft. just saying
2 my best work. nobody touch it
2 one pile. I'm exhausted
2 that's what a good heap looks like
2 now nobody breathe on it
2 I made a mountain. out of leaves
2 tidy. until the next wind
2 there. I contributed
2 round, soft, finished. like me
2 I'm a little proud. a little
2 it's a bed, if you think about it
@x.rake
1 okay, who left that here?! oh!
1 I jumped OVER you! that's cheating!
1 it waited for me! it WAITED!
1 ow! betrayed by my own rake!
1 I was doing so well!
1 from BEHIND?! really?!
1 ow! my head! my pride!
1 rakes have it in for me!
1 one second of glory! ONE!
1 that was supposed to be my big moment!
1 ouch! it's faster than it looks!
1 nobody told me it does that!
1 I jumped SO high! and for WHAT?!
2 me. I put it there
2 I cleared it. and then I didn't
2 every single time
2 it got me from behind. classy
2 I should have used a broom
2 that's what pride feels like. ouch
2 lesson learned. until next time
2 the leaves are laughing. I can hear them
2 ow. but quietly
2 never turn your back on a rake
2 I deserve a softer hobby
2 it was a good jump, though
2 and I looked so good for a second
@x.rake.row
1 oh no! it brought FRIENDS!
1 five more?! who ordered five more?!
1 that's not a path! that's a trap!
1 I can make it! I can't make it!
1 you have GOT to be kidding!
1 it's raining rakes!
1 okay! deep breath! one at a time!
1 one was plenty! who's sending these?!
1 they lined up! they PLANNED this!
1 five rakes! one face! bad math!
1 I know how this ends!
1 there's no way around! I checked!
1 I'm not scared! my face is!
2 of course. five more
2 I see. so it's personal
2 I'd go around. I know I won't
2 well, this will hurt
2 fine. one by one, then
2 somebody really likes rakes
2 one was enough for me. honestly
2 oh good. a row
2 I already know the ending
2 my face would like to go home
2 five more ouches. I can count ahead
2 at least they're in order
2 it has a family
@x.rake.gone
1 where did they go?!
1 cowards! come back!
1 ha! scared them all off!
1 did I dream that? my head says no!
1 gone! all five! POOF!
1 I win! I think I win!
1 rakes don't just VANISH! do they?
1 first they hit me, then they run?!
1 they were RIGHT there!
1 nobody will ever believe me!
1 hello? rakes?
1 I have bumps to prove it!
1 good! and stay gone!
2 now they leave. a bit late
2 sure. now that we're done
2 I have the bump. so it happened
2 not even an apology
2 gone. I'd like to be gone too
2 I'm not going to ask
2 good. let's never talk about this
2 no rakes. no proof. just my headache
2 one moment sooner would've been nice
2 five rakes. no witnesses
2 my head remembers all of them
2 they cleaned up after themselves. good manners
2 poof. easy for them
@x.rake.got
1 HA! I knew you'd try that!
1 caught it! not this time!
1 too slow, rake!
1 who's the boss? ME!
1 I saw that coming! finally!
1 paw: one! rake: nothing!
1 you thought! you THOUGHT!
1 reflexes like lightning!
1 my nose says thank you!
1 never again! I know your tricks!
1 nice try, stick!
1 fool me once! that's it! just once!
1 gotcha! right by the handle!
2 not today, rake
2 hello there. sit. stay
2 I know the rest of that joke
2 and this is why I go slow
2 caught. my face is very proud
2 we know each other now
2 I'm slow, not silly
2 that's close enough, thank you
2 you'll have to try harder
2 there's a first time for everything
2 paw beats rake. write that down
2 easy now. good rake
2 no. bad rake
@x.rake.jump
1 best idea EVER!
1 it's like a bed! that crunches!
1 I'm a leaf now!
1 worth it! totally worth it!
1 you can't see me! I'm a bush!
1 crunchy! in a good way!
1 I raked it, so I get to wreck it!
1 come in! there's room!
1 splash! but with leaves!
1 THIS is why you rake!
1 one jump! best jump!
1 there's one on my head, isn't there?
1 nobody rake me! I'm in here!
2 so that's what it's for
2 I'm not getting up
2 finally. a bed I made myself
2 wake me in spring
2 soft. loud. but soft
2 the raking was worth it. almost
2 I could be a hedgehog
2 nobody tell the rake
2 this is the good part
2 something's tickling. leave it
2 I've found my office
2 warm in here. smells like a park
2 five more minutes. or hours
@x.rake.again
1 oh. right. I did that
1 okay! who did this?! oh
1 I just CLEANED that!
1 back to the beginning! yay!
1 worth it! but oh no!
1 that's the thing about jumping in!
1 the heap! it's everywhere!
1 and we start again! from zero!
1 nobody warned me! except me!
1 hm! slightly less tidy now!
1 I only regret the raking part!
1 that looks like before! exactly like before!
1 rake! we need to talk!
2 ah. consequences
2 I had one job. now I have it twice
2 well. that was a nice heap
2 round two. hooray. hooray
2 I'm not doing this again. am I
2 this is the part nobody films
2 maybe they look nice like this
2 if nobody moves, it's decoration
2 I undid myself
2 lots of work. two seconds of joy
2 could somebody call the wind
2 I could just say it's modern art
2 every party ends with a broom
@x.fall.up
1 uh oh. what's up there?
1 that shadow isn't mine!
1 something's coming! something BIG!
1 why is it dark down here?
1 is that for me?
1 hello? anybody up there?
1 my shadow grew! I didn't!
1 that's either a cloud or trouble!
1 who turned off the light?
1 whatever it is, please be soft!
1 okay, what did you drop?
1 I have a bad feeling about up!
1 big shadow! small me! hmm!
2 it got dark. only here. why only here
2 I know this. this is never good
2 please be a cloud
2 that's not my shadow. I know mine
2 something's coming down. of course it's me
2 shade. nice. wait
2 whatever you are, take your time
2 I was standing here first
2 that's growing. why is it growing
2 oh good. a surprise
2 I'd like to speak to the ceiling
2 if it's food, I'm ready
2 please don't be heavy
@x.fall.feather
1 hee! it tickles!
1 a feather! I was scared of a FEATHER!
1 ha! is that all you've got?
1 phew! I love you, feather!
1 big shadow! tiny feather! what?!
1 I knew it! I totally knew it!
1 that was the scariest feather ever!
1 so light! so rude! scaring me like that!
1 mine now! thanks, bird!
1 and I closed my eyes for THIS?
1 look! a gift from a bird!
1 best thing that ever fell on me!
1 okay, heart! you can slow down!
2 that was it?
2 I prepared for the worst. it's soft
2 all that shadow for this
2 I aged for a feather
2 a feather. I can live with that
2 good. I like things that weigh nothing
2 somebody up there is missing a bit
2 well. I feel silly now
2 finally, something falls gently on me
2 nobody tell the tall one I ducked
2 soft. I'll allow it
2 my life flashed by. mostly naps
2 thank you. more like this, please
@x.fall.piano
1 I was standing RIGHT there!
1 that's a PIANO!
1 who throws pianos?!
1 the feather saved my life!
1 new rule! never stand still!
1 that could've been me in B flat!
1 I heard every key at once!
1 feather first, then piano?! who does that?!
1 somebody up there has bad aim! or GOOD aim!
1 wow! do I get to keep it?
1 my knees are playing a tune!
1 excuse me! you dropped your PIANO!
1 a second ago that spot was MINE!
2 so the feather was just the warning
2 that was my spot. a second ago
2 I'd like to thank the feather
2 a piano. on my spot. fine
2 I was nearly a very short song
2 good thing I followed the feather
2 somebody up there owes me an apology
2 that's one way to deliver it
2 the movers need a talk
2 I'm not paying for that
2 wandering off saved my life. remember that
2 flat. it wanted to make me flat
2 my heart just hit a high note
@x.fall.follow
1 stop following me!
1 it goes where I go!
1 shoo! bad shadow!
1 go haunt somebody else!
1 why me?! what did I do?!
1 I move, it moves! not fair!
1 it's as fast as me! nobody is!
1 is this a game? I don't like this game!
1 leave me alone! I'm walking here!
1 it has a crush on me!
1 we're not friends! stop it!
1 every step! every single step!
1 pick somebody your own size!
2 it likes me. wonderful
2 we're together now, apparently
2 I've never been followed by a dark spot
2 could you at least keep some distance
2 this is why I stay in bed
2 it has nothing better to do either
2 I walked. it walked. we're even
2 go away. I have snacks to think about
2 great. my own private eclipse
2 don't you have a home
2 I know you're there. I can see you
2 popular at last
2 walking didn't help. it never does
@x.fall.hat
1 for me?!
1 it has a PROPELLER!
1 best thing that ever fell from the sky!
1 I was hiding from a HAT!
1 it fits! it fits PERFECTLY!
1 free hat! thank you, sky!
1 does it fly? please say it flies!
1 all that worry for the best hat ever!
1 the sky has great taste!
1 so THAT was following me!
1 I'm taking back everything I said!
1 what does this do? I must know!
1 a delivery! and I almost ran away!
2 I didn't order this
2 a hat. with a fan. why not
2 all that drama for a hat
2 it chased me around for this
2 well. it's my size
2 a hat with a propeller. I'm nervous
2 it could have just knocked
2 okay. that's not the worst delivery
2 I look ready for takeoff. I'm not
2 somebody thinks I need air
2 I'll wear it. once. don't stare
2 so that's what was up there
2 not my color. I'll keep it
@x.fall.clever
1 too slow, anvil!
1 ha! missed me!
1 big brain! BIG brain!
1 nobody drops an anvil on ME!
1 I saw it coming! I'm a genius!
1 nice try, sky!
1 and that's why you look down first!
1 always one step ahead! or seven!
1 dodged it! like a champion!
1 what a loud way to miss!
1 brains: one! anvil: nothing!
1 still in one piece! this piece!
1 you'll have to get up earlier for me!
2 I can read shadows
2 I moved. for once it paid off
2 that's why you walk away from things
2 I was there. now I'm here. ha
2 an anvil. how old-fashioned
2 waiting is also a sport. I won
2 thinking. it works sometimes
2 nearly a pancake. I like pancakes
2 so much noise for nothing
2 missed by a mile. and a nap
2 experience, my friends
2 that one had my name on it. misspelled
2 I'd like to see it get up now
@x.fall.heavy
1 it won't MOVE!
1 who packed this?! oh. me!
1 on three! one! two! no!
1 it's stuck to the planet!
1 come ON! I'm strong! I'm so strong!
1 the anvil's still in there! of course!
1 my back says no! my pride says yes!
1 is this glued down?!
1 travel light, they said!
1 lift with the legs! what legs?!
1 I'm not done! I'm just resting!
1 tiny case! GIANT problem!
1 nobody's stealing THIS one!
2 ah. it still weighs the same
2 packing is not the hard part
2 I live here now. next to it
2 small case. big mistake
2 putting it in a case didn't help
2 we could just leave it. as art
2 I'm pulling. you can't tell, but I am
2 it's winning
2 physics. I forgot about physics
2 okay. slowly. very slowly
2 one more pull, then lunch
2 wheels. this needed wheels
2 I packed it. I didn't think about after
@x.weights.idea
1 look at these muscles! LOOK!
1 I'm so strong today! who needs lifting?
1 arms of steel! short steel!
1 bring me something heavy!
1 today I lift a LOT!
1 feel that! that's pure arm!
1 my muscles are bored!
1 somebody hand me a mountain!
1 I could lift this whole screen!
1 strong legs! strong arms! let's prove it!
1 I was born with this! mostly!
1 two arms! both loaded!
1 time to scare some weights!
2 there's a muscle in there somewhere
2 I feel strong. it'll pass. quick
2 look closely. closer. there
2 I've been saving these arms
2 I lift snacks daily. this is similar
2 might as well use them once
2 strong. under the soft part
2 one lift. then I'm retired
2 don't laugh. they're compact
2 I opened a jar once. so
2 that's not fluff. well, some of it
2 short arms. less distance. smart
2 let's see what these are for
@x.weights.feather
1 heavy feather!
1 the FEATHER did that!
1 I had it! until the feather!
1 could somebody take the feather off?
1 one feather too many!
1 I'm okay! I'm flat, but I'm okay!
1 a feather! beaten by a FEATHER!
1 so close! SO close!
1 what do birds EAT?!
1 new plan! lifting from below!
1 the floor is nice! very nice!
1 that doesn't count! feathers are illegal!
1 help! not much! just a little!
2 it was the feather
2 I'll just stay here
2 I had the bar. nobody mentioned feathers
2 this is also resting
2 tell my snacks I love them
2 flat. but at peace
2 and that was my limit. to the ounce
2 could be worse. could be two feathers
2 it looked so harmless
2 so that's where my limit is
2 everything was fine. then poultry
2 I've been pressed. like a flower
2 nobody lift me. I'm comfortable
@x.weights.easy
1 easy peasy!
1 look! no sweat!
1 is that all?!
1 light as a snack!
1 I'm stronger than I thought!
1 ha! this is nothing!
1 up it goes! like magic!
1 who's the strongest? this guy!
1 I'm not even trying!
1 bring the REAL weights!
1 too easy! way too easy!
1 I could hold this till dinner!
1 I think I broke gravity!
2 light today
2 huh. I'm strong. who knew
2 hm. that's suspiciously light
2 that went well. I don't trust it
2 lighter than my lunch
2 easy. let's stop while it's easy
2 this is my kind of weight
2 maybe I've always been strong
2 I can lift that and think of cake
2 nobody look too closely
2 up. down. done. snack
2 it barely weighs anything. perfect
2 so this is sports. I like it
@x.weights.did
1 did you SEE that?! tell me you did!
1 I DID it! all of it!
1 over my HEAD! everything!
1 strongest on the whole screen!
1 every last ounce!
1 my arms are made of LIGHTNING!
1 tell everybody! tell EVERYBODY!
1 up! and it stayed up!
1 nobody thought I could! I did!
1 that's a new me! a BIG me!
1 where's my medal?!
1 it was heavy! I was stubborn!
1 champion! cham! pi! on!
2 once a year is enough
2 I did it. now I need a week off
2 that's all the strength I had
2 please put that on a cake
2 I lifted it. horrible. I'm proud
2 so that's what arms are for
2 never again. but wow
2 nobody helped. I checked
2 I think something in me clicked
2 you saw that. good. I can't do it twice
2 my arms are humming
2 it went up. I still can't believe it
2 that was for all the naps
@x.weights.up
1 wait! WAIT! down! DOWN!
1 I'm too strong! I'm FLYING!
1 the weights are lifting ME!
1 this is not how it works!
1 hey! I'm supposed to lift YOU!
1 whoa! wrong way! wrong way!
1 no no no! the floor's down there!
1 is this what strong feels like?!
1 help! I'm winning too much!
1 let me down! gently! GENTLY!
1 balloons?! who sold me balloons?!
1 okay, that's enough up!
1 I can see my shadow! it's getting SMALL!
2 ah. it's lifting me
2 I knew it was too light
2 this is not the gym I signed up for
2 okay. that's high enough for a gym
2 balloons. of course they're balloons
2 so this is my workout. leaving
2 goodbye, floor. I liked you
2 I should let go. I won't
2 I've never weighed this little. nice
2 somebody write down how strong I was
2 well, technically it's lifting
2 let go and fall, or hold on and travel
2 I wanted to lift something. not this way
@x.corn.idea
1 you know what this moment needs? POPCORN!
1 popcorn! I want popcorn! popcorn!
1 my mouth is ready for popcorn!
1 a snack that JUMPS! yes please!
1 hungry for something loud!
1 time for the best food with a lid!
1 popcorn first! questions later!
1 tiny corn! big dreams!
1 I'm cooking! stand back!
1 crunchy! salty! NOW!
1 who needs a movie? I need popcorn!
1 pot! fire! corn! let's go!
1 one pot of corn, coming up!
2 I could go for some popcorn
2 a small snack. a big pot of it
2 popcorn. it cooks itself
2 I don't need a movie for this
2 my belly wants something that crunches
2 just a handful. of pots
2 corn is fine. popped corn is a friend
2 a snack you can hear coming
2 light food. I'll eat lots of it
2 it's mostly air. so it's healthy
2 too quiet. needs popping
2 salt, corn, patience. I have two of those
2 I've been thinking. mostly about popcorn
@x.corn.wait
1 pop! come on! POP!
1 it's on! why no pop?
1 hello in there! any time now!
1 the suspense is KILLING me!
1 wait for it! waaait for it!
1 I heard something! no. that was me!
1 one little pop! just one!
1 corn! you had ONE job!
1 are they asleep in there?
1 it's hot! I'm ready! THEY'RE not!
1 how long can corn think about it?!
1 the quiet before the pop!
1 okay, corn! on three!
2 nothing yet. I know how corn feels
2 they're thinking about it
2 no hurry. my belly says hurry
2 I've seen faster corn
2 quiet in there. too quiet
2 it'll pop when I look away. always
2 waiting for corn. living the dream
2 maybe they're shy
2 I'd knock, but it's hot
2 good corn takes its time. bad corn too
2 one of us has to be patient. not me
2 I can hear nothing. very clearly
2 any minute. or any hour
@x.corn.full
1 no regrets!
1 one escaped! I felt it!
1 I ate the WHOLE heap!
1 I think I'm part popcorn now!
1 excuse me! that was a late one!
1 my belly is still cooking!
1 not one left! well, one!
1 I'm so full I POP!
1 the mountain is gone! I'm the mountain!
1 okay! that was the last room I had!
1 still popping in there! hee hee!
1 can't move! don't want to!
1 best meal I ever had to climb!
2 never again. until tomorrow
2 I'm a bag now
2 all of it. nobody stopped me
2 one came back. it had its reasons
2 full. finally. completely
2 that one wasn't done yet
2 I ate a mountain. I feel like one
2 no dinner for me. maybe a small one
2 excuse me. that was the corn talking
2 I regret nothing. slowly
2 there's popcorn up to here
2 roll me home, somebody
2 I'd do it all again. later
@x.corn.face
1 extra crunchy!
1 I'm the snack now!
1 I can reach one! and another!
1 it came to ME this time!
1 popcorn mask! very healthy!
1 is there some on my face? GOOD!
1 I opened the lid! best mistake EVER!
1 I look amazing! I taste amazing!
1 mmm! me, but salty!
1 I'm a cloud! a delicious cloud!
1 my face smells like the movies!
1 nobody wipe me off!
1 this is how snacks should arrive!
2 perfect
2 saves me the walk
2 finally, food that comes to me
2 don't help me. I've got this
2 I'm wearing it well
2 good. no plates to wash
2 I'd call that a direct hit
2 one for the left cheek. one for the right
2 I'll clean up. with my mouth
2 a bit much. in the best way
2 it tickles. I'll eat it
2 this is the beard I always wanted
2 not how I planned it. better
@x.corn.one
1 one?! that was ALL of it?!
1 more! hello? MORE!
1 that's it? one popcorn?!
1 a whole pot for ONE popcorn!
1 one went in, one came out! math!
1 oh no. I ate the rest too early!
1 next time I put in more than one!
1 who ate all the corn? oh. ME!
1 that was delicious! all one of it!
1 smallest snack I ever cooked!
1 empty! the pot is EMPTY!
1 one pop and the party's over?!
1 it was a good one! the ONLY one!
2 that was it. that was the meal
2 one. I chewed slowly. it didn't help
2 five for me, one for the pot. bad plan
2 hm. I may have eaten the others
2 all that fire for one popcorn
2 a very short meal
2 I waited longer than I chewed
2 the pot is done. I'm not
2 one popcorn. the diet version
2 I should have left the pot some corn
2 it was good. it was lonely
2 I've had bigger crumbs
2 no more coming. I looked
@x.corn.burp
1 'scuse me!
1 that was my TUMMY!
1 I'm a popcorn machine!
1 oh! so THAT'S where they pop!
1 wow! I'm cooking from inside!
1 more! I can do more! wait! no!
1 did that come out of ME?!
1 I swallowed them raw! oops!
1 belly's hot enough, I guess!
1 look! homemade!
1 hic! pop! hic! oh dear!
1 I've got butterflies! no! popcorn!
1 new talent! new talent!
2 that was the last one. I think
2 ah. they're ready
2 inside job
2 raw corn. never rush raw corn
2 well. it's cooked now
2 excuse my popcorn
2 I contain more than you think
2 that explains the rumbling
2 next time I wait for the pot
2 I'm the pot now, it seems
2 it tickled. and then it didn't
2 please don't shake me
2 fresh from the belly. anyone?
@x.magnet.idea
1 it WORKS! what else can it catch?
1 come to me, metal things!
1 I have a superpower now!
1 one nut! now everything else!
1 I didn't even touch it!
1 abracadabra! no! MAGNET!
1 so that's what the red thing does!
1 let's see what's hiding out there!
1 more! bigger! shinier!
1 all your spoons belong to me!
1 pointing it at stuff is the BEST!
1 it came to me! like a puppy!
1 today a nut! next, a spoon! then the WORLD!
2 it fetches. I never have to walk again
2 a nut. let's try for something tasty
2 things come to me now. finally
2 does it work on cheese
2 lazy fishing. I love it
2 that's the best arm I ever had
2 it pulls, I stand. good deal
2 a nut. now, where's the silverware
2 this could save me a lot of steps
2 with great magnets come great spoons
2 why walk when things can fly
2 useful. I'm keeping it
2 it only works on metal. pity
@x.magnet.pull
1 whoa! WHOA! not so fast!
1 STOP! where are we going?!
1 it's pulling ME!
1 brakes! BRAKES!
1 wrong way! bad magnet!
1 I'm not doing this! IT is!
1 help! I'm being walked!
1 slow down! SLOW DOWN!
1 what is it chasing?!
1 let go? NEVER! okay, maybe!
1 heel, magnet! HEEL!
1 this thing has a mind of its own!
1 I'm sliding! why am I sliding?!
2 oh no. it has plans
2 we're leaving, apparently
2 I didn't agree to this
2 so now it walks me
2 fine. but slowly. SLOWLY
2 this is not my walking speed
2 it smells iron. I smell trouble
2 I should have kept the receipt
2 whatever it wants, it can have
2 my feet have given up. so have I
2 is there a button. there's no button
2 at least I'm not using my legs
2 wherever this is going, no
@x.magnet.stuck
1 it won't let GO!
1 what's in that wall?!
1 pull! PUUULL!
1 stuck! totally stuck!
1 is the whole edge made of iron?!
1 give it back! it's mine!
1 on three! one! two! HNNG!
1 it loves that wall more than me!
1 come back! we had plans!
1 I loosened it! I felt it! no!
1 it's never coming off! NEVER!
1 okay, wall! this is between us!
1 that's one strong magnet! dang it!
2 well. that's decoration now
2 it has found its home
2 I'd pull harder, but I'd rather not
2 that's the wall's magnet now
2 so there's iron in there. good to know
2 it's happy there. look at it
2 we'll just hang a coat on it
2 nothing I do will move that
2 strong. stubborn. I know the type
2 I'll try once more. for show
2 I pulled. you saw me pull
2 maybe if I ask nicely
2 it met a wall. it fell in love
@x.magnet.knight
1 have at thee!
1 Sir Clawd! at your service!
1 show me the dragon!
1 a knight! I'm a KNIGHT!
1 kneel! no? okay, wave!
1 for honor! and for snacks!
1 my fork is at your command!
1 who dares challenge me?!
1 armor! straight from the kitchen!
1 I protect this whole screen!
1 no dragon can touch me now!
1 fear the FORK!
1 tin head! iron heart!
2 Sir Clawd. hello
2 the knight of the kitchen
2 I rescue leftovers
2 a bucket on my head. I've never felt braver
2 the dragon can come. after lunch
2 chivalry isn't dead. it's napping
2 somebody is missing a fork
2 it echoes in here
2 I defend this spot. only this one
2 armor is just heavy pajamas
2 noble. a bit rusty, but noble
2 don't knock. it's loud in here
2 my quest is dinner
@x.magnet.run
1 nope nope nope!
1 RUN! not you! ME!
1 they're all coming! ALL of them!
1 that's too much metal!
1 I said one at a TIME!
1 the spoons are ANGRY!
1 why did I point it THAT way?!
1 I take it back! all of it!
1 too popular! I'm too popular!
1 not the forks! NOT THE FORKS!
1 faster, legs! FASTER!
1 it's a stampede! a SHINY one!
1 help! the whole kitchen's after me!
2 I take it back. all of it
2 that's more than I ordered
2 nope. no. no thank you
2 I only wanted a spoon
2 okay. running. I hate running
2 it's the silverware. it's revenge
2 somebody turn this thing off
2 I'm being hunted by a kitchen
2 legs, now would be good
2 too much. way too much
2 they can have the magnet
2 well. this escalated
2 one at a time, please. ONE
@x.magnet.tidy
1 all tidy!
1 done! one neat ball of everything!
1 look! modern art!
1 cleaned up! with ONE throw!
1 and nobody got forked! phew!
1 the magnet got them ALL!
1 problem solved! over there!
1 that's a lot of stuff on one magnet!
1 they only wanted the magnet! not me!
1 I meant to do that! all of it!
1 it looks like a robot's lunch!
1 ha! outsmarted a pile of metal!
1 I'm never doing that again! maybe!
2 that's my workout
2 one lump. easy to ignore
2 there. sorted. in a way
2 good throw. I was highly motivated
2 they seem happy together
2 all in one place. that's tidy
2 it was never about me. good
2 that's one heavy meatball
2 and it's quiet again. good
2 never wave a magnet near a kitchen
2 I survived the silverware
2 I'll call it a sculpture
2 now I have to carry all that
@x.seesaw.idea
1 Squinty! we need a seesaw!
1 you go up! I go down! then we switch!
1 idea! one board, two Clawds!
1 you know what's missing here? a SEESAW!
1 let's bounce each other!
1 I have a stand! got a board?
1 two of us! that's exactly one seesaw!
1 I'll show you what UP looks like!
1 it takes two! look! we're two!
1 up and down! all day! come on!
1 hey! let's find out who's heavier!
1 best thing you can do with a plank!
1 Squinty! want to fly a little?
2 you know what this needs? a seesaw
2 I'd like to go up without jumping
2 let's sit on a board. you push
2 half the time you're resting. a seesaw
2 how about a game where we sit
2 I have half a seesaw. you?
2 exercise, but with a seat
2 two Clawds. one board. do the math
2 a sitting sport. finally
2 you look like you could use a lift
2 I've got an idea. it has two ends
2 seesaw? you jump, I sit
2 I'm in the mood for up and down
@x.seesaw
1 higher! HIGHER!
1 wheeeeeee!
1 one more! one MORE!
1 I'm flying! Squinty, I'm FLYING!
1 look how HIGH!
1 more! push more!
1 wow! you look tiny from here!
1 front row seat in the SKY!
1 woohoo! don't stop!
1 up! up! UP!
1 is that all you weigh? MORE!
1 my tummy stayed down there!
1 this board is the BEST!
2 that's high enough
2 whee. I said whee
2 oh. oh, that's high
2 my stomach is still down there
2 I can see the dust on everything
2 gentle. GENTLE
2 not bad. not bad at all
2 please don't get off
2 I'm enjoying this. don't tell anyone
2 you're heavier than you look
2 up is fine. it's the down
2 okay. one more. maybe two
2 I could do this sitting. I am. nice
@x.seesaw.gone
1 uh. where did he go?
1 Squinty?! SQUINTY!
1 oops! too much push!
1 he went UP! he didn't come down!
1 did anybody see a Squinty?
1 he left! through the ROOF!
1 I'm heavier than I thought! sorry!
1 he'll be back! gravity works! right?
1 that's a new record! for him!
1 hello up there! is it nice?
1 I only sat down! that's all I did!
1 should I worry? I'm a little worried!
1 okay! who catches him?
2 huh. he's gone
2 he'll come down. they usually do
2 well, it got quiet
2 the tall one is now the high one
2 that's one way to end an argument
2 I'll wait. I'm sitting anyway
2 up is easy for him. down takes longer
2 I hope he packed a sandwich
2 I didn't do anything. I just sat
2 nice view, I bet. I'll ask him
2 should I save him some lunch
2 no rush. I've got the whole board
2 he does that. going places
@x.seesaw.anvil
1 Squinty? you look different!
1 wow! did you eat something?
1 Squinty! you turned into IRON!
1 hey! that's my seat!
1 I was gone for ONE minute!
1 who are you? where's Squinty?
1 are you okay? you're very cold!
1 say something! anything!
1 nice to meet you! very solid!
1 did I miss something?!
1 you've gained a little weight!
1 okay, this is new! hello?
1 blink if you're Squinty!
2 you've changed
2 you look heavier. don't take it badly
2 oh. we have a guest
2 that's not the tall one. too quiet
2 excuse me. you're in my seat
2 he's very calm today
2 finally somebody who listens
2 tall one? blink if that's you
2 I look away once. once
2 hello. do you talk
2 new haircut?
2 you've lost your legs. and your face
2 hm. he used to be more orange
@x.seesaw.level
1 nobody move! it's PERFECT!
1 level! we're LEVEL!
1 we weigh exactly the same! with hats!
1 don't breathe! don't even blink!
1 this is what teamwork looks like!
1 stay! staaay!
1 look! flat as a table!
1 we did it! now never move again!
1 a sip for you, a sip for me! careful!
1 perfectly even! like twins!
1 shh! the board is thinking!
1 best balance in history! shh!
1 if you sneeze, we're done!
2 nobody breathe. nobody sneeze
2 this is it. this is the life
2 level. let's never get off
2 one hat each, one cup each. fair
2 don't laugh. you'll ruin it
2 the goal is nothing. we're winning
2 I've waited my whole life for this quiet
2 steady. drink slowly
2 we're very good at doing nothing
2 we're good at this, tall one
2 if you lean, I lean
2 enjoy it. something always comes along
2 so this is what balance tastes like
@x.seesaw.sorry
1 sorry!! sorry!
1 are you okay?! say you're okay!
1 oops! that was me! sorry!
1 that looked SO high! sorry!
1 you flew! I'm sorry! but you FLEW!
1 I owe you one! or two!
1 forgive me? please? pretty please?
1 my fault! all mine! mostly!
1 do you need a hug? I need a hug!
1 next time you get the good end!
1 I'll never do that again! today!
1 you're so tough! sorry!
1 that was an accident! a big one!
2 my mistake
2 you're in one piece. good
2 I'd say sorry. so. sorry
2 that landing looked rough. sorry
2 okay, that one's on me
2 no more boards today
2 here. lean on me for a second
2 I should have warned you
2 you landed well. sort of. sorry
2 let's not tell anyone. sorry
2 I'll make it up to you. with soup
2 anything broken? no? good. sorry
2 that wasn't nice of me
@x.sumo.idea
1 Squinty! you! me! a ring! NOW!
1 who's stronger? let's find out!
1 I bet I can push you over!
1 time for a very round sport!
1 I challenge you to SUMO!
1 big day! somebody gets pushed!
1 two wrestlers! one ring! let's go!
1 I've been eating for this!
1 ready to be moved, Squinty?
1 let's settle this with our bellies!
1 you look pushable!
1 one of us leaves the ring! not me!
1 I feel HEAVY today! in a good way!
2 you and me. sumo. slowly
2 I've been training. at the table
2 finally a sport for my figure
2 let's see who's harder to move. me
2 the one sport where lunch helps
2 you push. I just stand there
2 I'd like to lean on you. competitively
2 bet you can't move me. nobody can
2 I was built for this. look at me
2 tall things fall over. let's test it
2 I'm not stubborn. I'm heavy
2 no running. just pushing. good sport
2 sumo. it's hugging, but serious
@x.sumo.win
1 one paw! ONE PAW!
1 I even yawned! did you see me yawn?
1 ha! I only used one paw!
1 champion of the ring! me!
1 you ran out all by yourself!
1 didn't even break a sweat!
1 great running! wrong direction!
1 the winner! and I'm not even tired!
1 one paw did ALL the work!
1 you almost had me! no, you didn't!
1 your forehead fits my paw perfectly!
1 I could do this in my sleep! nearly did!
1 is that all you've got, Squinty?
2 one paw. the other one was resting
2 I barely did anything. as usual
2 you do the running. I do the winning
2 I yawned in the middle. sorry
2 laziness wins again
2 one paw. that's my sport for today
2 no hard feelings. soft landing, I hope
2 good fight. for one of us
2 I just held my paw out
2 you ran very well. nowhere, but well
2 I let go. that was the whole trick
2 that's what naps are for. strength
2 that was one paw. imagine two
@x.sumo.tip
1 boop! and over he goes!
1 one touch! on the NOSE!
1 down goes Squinty!
1 I barely touched him! look at him!
1 and down comes the big tree!
1 he fell over! from a BOOP!
1 the secret move! the nose boop!
1 you okay down there, champ?
1 that's all it took?!
1 and THAT'S how you do it! gently!
1 you can get up now! it's over!
1 I win! and nobody got pushed!
1 smallest punch in the world! big result!
2 boop
2 I only said hello to his nose
2 tall things tip over. it's known
2 one touch. he was wound up
2 gravity did it. I helped
2 I didn't push. I suggested
2 he was very tense. he isn't now
2 that's the whole fight. a nose
2 less is more. look at him
2 down he goes. take your time, tall one
2 I barely leaned
2 sorry. your nose was right there
2 I win. quietly
@x.sumo.side
1 bye!
1 where are you going?!
1 the ring's over HERE, Squinty!
1 whoosh! there he goes!
1 wow! what a run! wrong way!
1 did you mean to do that?
1 missed me! by a whole ring!
1 come back! I'm right here!
1 that's out! THAT'S OUT!
1 fastest exit ever!
1 great speed! bad aim!
1 I win! I only hopped!
1 one hop! and he's gone! easy!
2 after you
2 oh. was that meant for me
2 the way out? you found it
2 I hopped. he did the rest
2 you seemed busy. I let you pass
2 and off he goes
2 running is how you lose. noted
2 one hop. that's my whole workout
2 bye. write sometime
2 I just got out of the way. upward
2 nice run. nobody asked for it
2 next time, stop before the rope
2 so much energy. such bad aim
@x.sumo.both
1 again! in a minute!
1 I think we BOTH won!
1 ow! that was AWESOME!
1 I can see stars! can you see stars?
1 who won? the floor won!
1 we bounce! did you know we bounce?
1 same time! same floor! amazing!
1 everything hurts! let's call it a tie!
1 you're squishier than you look!
1 okay! nobody's stronger! wow!
1 nice view of up, from down here!
1 I'd get up, but I won't!
1 two flat champions!
2 let's call it a draw
2 I'll stay down here. it's fine
2 so. we're equally bad at this
2 ow. same time next year
2 I think I'm inside out
2 good fight. I'm going to lie here
2 the floor wins. it always does
2 you're made of rubber. so am I
2 at least it's warm down here
2 that was one bump too many
2 both flat. fair is fair
2 we should have started with tea
2 nobody won. nobody has to clean up
@x.sumo.tickle
1 not fair!!
1 hee hee! STOP! hee!
1 no tickling! that's cheating!
1 ha ha! I can't! ha! push!
1 a FEATHER?! where did you get that?!
1 stop it! hee! I mean it! hee!
1 my weak spot! how did you KNOW?!
1 that's illegal! ha ha! so illegal!
1 I'm losing! hee! I'm laughing!
1 not the belly! NOT the belly!
1 all my strength! it's giggling away!
1 you sneaky! ha! little! hee!
1 no! hee! no feathers! hee!
2 no. stop. no
2 hah. stop that. hah
2 I'm not ticklish. hee. am I
2 that's not in the rules. hee
2 I'm a serious wrestler. heh. heh
2 put. the feather. down
2 this is beneath us. ha. stop
2 I hate that I like this
2 you'll pay. heh. for this
2 not there. anywhere but there. ha
2 don't tell anyone I giggled
2 oh no. I'm laughing. help
2 cheater. heh. cheater
@x.sumo.tea
1 good fight! tea?
1 champions drink tea!
1 time out! tea time!
1 wrestling makes me thirsty!
1 cups out! I'm too flat to wrestle!
1 to us! the bounciest wrestlers ever!
1 tea first! round three later!
1 nobody won, so we BOTH get tea!
1 now this is a sport I'd win!
1 same tea, same bruises! friends!
1 sitting! in the ring! is that allowed?
1 big wrestlers, tiny cups!
1 my cup! your cup! no more bumps!
2 finally. tea
2 I fought for this. literally
2 this is the round I came for
2 you hit hard. sit. drink
2 tea fixes most things. and knees
2 much better than fighting
2 cheers, tall one
2 the best part of any sport
2 no winner. just tea. I like it
2 my belly hurts. tea helps
2 you fight well. you sit better
2 truce. with a little sugar
2 one more sip and I forgive you
";
}
