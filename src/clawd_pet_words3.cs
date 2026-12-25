// What the two of them say when the owner strokes them with the mouse, the sounds they make, and the envy of the other one. How to
// read and write these lists: top of clawd_pet_talk.cs. One to five words, never the same joke twice.
static partial class Voice {
  const string PETS = @"
@pet
1 yes yes yes
1 engine's warming up
1 a bit to the left
1 oh, that's the good spot
1 charging... 60 percent
1 theory: this is free
1 theory: arrows are warm
1 I'm melting, the good way
1 my legs went soft
1 static! I'm full of static
1 any genies? no? keep rubbing
1 am I shiny yet?
1 this beats climbing
1 is this what cats get?
1 I'd purr if I could
1 brrrrm... oh, that's me
1 I forgot my theory
1 this is my whole plan
1 keep going, I'm counting
1 now do the other half
1 I'd sign up for this
1 you missed a spot. kidding
1 my corners are rounding off
1 you're getting good at this
1 yes, that's my head
1 that tickles my ideas
1 thoughts are falling out
1 everything is going great
1 science can wait
1 do I have a chin?
1 scratch behind the... anywhere
1 I'm going to fall over
1 the arrow likes me!
1 I trained that arrow
1 good arrow. good boy
1 my turn to pet you
1 top tier petting
1 best part of the job
1 so this is petting! wow
1 is this a massage? fancy
1 one more lap
1 zero notes, perfect
1 let's do this all day
1 my eyes closed themselves
1 ten more seconds? twenty?
1 look at me, so calm
1 you smell like mouse pad
1 good thing I live here
1 we're officially friends now
1 tingly. scientifically tingly
1 results: very nice
1 you're making me wobbly
1 ok now I'm a puddle
1 I can hear colors. orange
1 left side's jealous of right
1 I'm being ironed! nicely!
1 warmer... warmer... yes, there
1 did my sword just melt?
1 I'll remember this on Mondays
1 my shadow wants one too
1 write this down: more
1 am I doing it right?
1 this is how heroes rest
1 I feel freshly polished
1 all my alarms went quiet
1 ooh, the long way round
1 my dents are popping out
1 hello, hand. welcome
1 I was dusty. thank you
1 brave guys get petted too
1 I'd wag, but no tail
1 careful, I might float off
1 this goes in the diary
1 is it my birthday?
1 more science, please. slower
1 I'll never climb again. maybe
1 that one reached my heart
1 can we keep this hand?
1 my knees said thank you
1 even my left foot's smiling
1 I'm a happy square
1 my elbows are applauding
1 my worries slid right off
1 stay there. right there. yes
1 petting is my new sport
1 you have nice arrow manners
1 the squish is loading
1 hm! hm! hm! that's happiness
1 what did I do right?
1 I'd clap, but I'm busy
1 round and round, like planets
1 my belly wants a turn
1 it's like warm rain, sideways
1 I'm glowing, aren't I
1 bravest nap of my life
1 don't tell the windows
1 every pixel says hi
1 my toes are humming
1 I've gone all quiet inside
1 moving in. this is home
1 mission: stay right here
1 somebody pinch me. no, pet
1 my hops are recharging
1 there goes my serious face
1 I believe in this arrow
1 this is better than flying
1[pets>8] {pets} pets today. I count
1[first] first pets of the day!
1[first] a good day starts here
1[first] you came straight to me
1[long] {days} days without this!
1[long] I missed this so much
1[woken] am I still dreaming?
1[woken] wake me like this always
1[thrown] ah. you make it better
1[thrown] ok. all is forgiven
1[late] late night pets count double
1[late] now I'm getting sleepy
1[late] keep going, I'll guard you
1[morning] better than any alarm clock
1[morning] morning pets! day improved
1[evening] perfect end of a day
1[hat] around the hat. expert
1[hat] the hat likes it too
1[music] petted to the beat!
1[music] this song and this. wow
1[both] sorry, Squinty. my turn
1[both] do Squinty after. he sighs
1[win] pets with a view
1[act=cocoa] cocoa AND pets?!
1[act=book] I can't read like this
1[act=laptop] typing got very slow
1[rain] rain outside, pets inside
1[cold] warmest thing today, you
1[christmas] this is my present, right?
1[spot] pets, in my own spot
2 hm. fine. continue
2 don't make it weird
2 I'm not enjoying this. more
2 not purring. that's hunger
2 who told you I'm soft?
2 legs? what legs
2 mind the hairdo
2 are you dusting me?
2 I'm warm bread now
2 this counts as exercise
2 don't stop, I'm busy
2 my tension lives there
2 I'll give you an hour
2 wake me never
2 melting. send a bowl
2 ignore the drool
2 you didn't see me smile
2 doctor said twice a day
2 my blanket has competition
2 left shoulder, please
2 I'm only here for this
2 cancel my meetings
2 now add a snack
2 ok you're hired
2 no complaints. suspicious
2 very professional
2 I'm asleep, keep going
2 slower, like stirring honey
2 yes, clockwise
2 I'll need a nap after
2 my grumpy is coming off
2 careful, you'll find feelings
2 pets are free today
2 this doesn't mean anything
2 fine, we're friends
2 you've done this before
2 my back thanks you. privately
2 almost better than pie
2 everything's blurry and nice
2 I'm a cushion now
2 again? if you insist
2 put this on the schedule
2 quiet, I'm being petted
2 ok, that's disarming
2 my eyebrows are relaxing
2 mm. bread thoughts
2 take your time
2 nobody move
2 you're in my will now
2 I have no further questions
2 I should complain more often
2 better than a heater
2 I'd tip, but I'm broke
2 hold on, other cheek
2 purring ironically
2 you may proceed. slowly
2 this is why I sit
2 I'm folding like laundry
2[!monday] where was this on Monday?
2 my spine is a noodle
2 one more round, bartender
2 don't look at me. continue
2 there was a knot there
2 I was born for this
2 I've gone all custard
2 mm. yes. paperwork can wait
2 easy on the crust
2 somebody's good at this
2 I'm not a cat. meow
2 I'd move, but why
2 rub it in. go on
2 that's where the grumpy lives
2 it's fine. it's very fine
2 there goes my whole day
2 my knees left the chat
2 I'd like this gift wrapped
2 are you available weekends?
2 if I snore, that's applause
2 this hand has references
2 ok, one compliment: ok
2 I'm being buttered. finally
2 you're ruining my reputation
2 longer. for medical reasons
2 I forgot what I hate
2 my frown took a break
2 smooth. like a good pudding
2 is this included? great
2 I might say something nice
2 I'm loading a nap
2 don't tell my schedule
2 huh. I have a neck
2 nobody's petted there in years
2 toasty. evenly toasty
2 I'm getting used to this
2 look, no wrinkles
2 hush. hand's working
2 I believe in you, hand
2 I wasn't lonely. anyway, more
2 I'm calm. inside too
2 this hand can stay
2 yes. hm. yes. hm. yes
2 I'll be useless all day
2 five more minutes. or years
2 you found the off switch
2 my shoulders went home
2 stay. I made room
2[pets>8] {pets} pets. I'm not counting
2[first] finally, somebody read my mind
2[first] first one today. overdue
2[first] I was going to ask
2[long] {days} days. my back noticed
2[long] about time, hand
2[woken] ok, waking up is allowed
2[woken] put me back to sleep
2[thrown] apology accepted. keep going
2[thrown] yes. that's where I landed
2[late] pet me to bed
2[late] shh. night pets
2[late] it's {hour}. perfect hour
2[morning] breakfast can wait. a bit
2[morning] gentle. I'm still baking
2[evening] evenings were made for this
2[hat] under the brim. there
2[hat] you may pet the hat
2[music] slow song, slow pets
2[music] in time, please. lovely
2[both] see? this is my turn
2[both] the tall one can wait
2[win] mind the edge. more
2[act=cocoa] cocoa in, pets on. perfect
2[act=book] same line, fifth time
2[act=laptop] this is billable
2[rain] rain and this. I'm done
2[cold] finally, central heating
2[christmas] best gift. don't wrap it
2[spot] and in my spot, too
@pet.sound
1 mmmm
1 aaah
1 oooh
1 prrrrr
1 hihihi
1 eee!
1 brrrm brrrm
1 heee
1 purr? purr!
1 wheeze. happy wheeze
1 awww
1 ahhhh yes
1 mmhm!
1 mmmh!
1 lalala
1 hm hm hm
1 tehe
1 weee
1 ohhh there
1 yee!
1 mwah
1 ooh la la
1 bzzzz
1 hnnng. good
1 tickle tickle
2 mrrr
2 hmmm
2 rrrrr
2 mmph
2 hnnn
2 ahem. mm
2 uhuh
2 zzz... no, awake
2 mrow. what?
2 hff
2 ohh. oh
2 brrb
2 grmmmm
2 mlem mlem
2 haaah
2 nnngood
2 mhm mhm
2 pffrrr
2 slurp. sorry
2 hrrrm. yes
2 mmmsoup
2 prr. ignore that
2 murf
2 oof. nice oof
2 hoooo
@pet.happy
1 best day ever!
1 more of everything!
1 I love it here!
1 too happy! must jump!
1 I'm all sparkles!
1 joy leak! joy leak!
1 somebody hold me!
1 my heart did a cartwheel!
1 this is the top!
1 happy level: rocket!
1 I could lift a window!
1 yes! yes! all of it!
1 full tank! full tank!
1 I'm the luckiest square!
1 tell everyone! tell the clock!
1 did you see that?! joy!
1 I'm fizzing over!
1 hooray for hands!
1 I need to hug something!
1 nothing beats this! nothing!
1 my feet won't stay down!
1 put me on the fridge!
1 maximum squish!
1 look! hearts! my hearts!
1 who's a good Clawd? me!
2 ok! fine! I'm happy!
2 look away, I'm smiling!
2 this is better than dinner!
2 my soul just giggled!
2 oh no. joy
2 I hopped. on purpose
2 don't write this down!
2 love you! who said that?
2 dessert came early!
2 I'm not crying, I'm glazed
2 warm! everywhere! warm!
2 I take back all sighs!
2 wow. I have a heart
2 happy. officially. stamped
2 all my buttons are pressed!
2 so morning people feel this?
2 I'd do a cartwheel. mentally
2 every cushion should know this
2 this is my Friday face!
2 somebody frame this
2 my grumpy just resigned!
2 I've peaked. good night
2 yes, I squealed. moving on
2 hearts? whose hearts? oh. mine
2 feelings! so many feelings!
@pet.enough
1 I'm a puddle now
1 I can't feel my corners
1 too comfy... to... hop
1 battery at 200 percent
1 brave? not until tomorrow
1 goodbye, bones, if any
1 is it possible to overpet?
1 I'm officially liquid
1 I forgot which way's up
1 leave some for tomorrow
1 so soft. who am I?
1 send help. no, send more
1 I'm hand shaped now
1 my diary gets a chapter
1 leave me here. sparkling
1 squish limit reached. ignoring it
1 my own name? gone. happy
1 I might be glowing
1 you've petted me smooth
1 my brave took a nap
1 everything's cotton now
1 I live under here now
1 arrow, you must be tired
1 pet complete. thinking... pet again
1 tell my sword I'm fine
2 and... I'm asleep
2 lights out. keep petting
2 good night, everyone
2 I'm done. well done. crispy
2 zz... don't stop... zz
2 I've reached room temperature
2 closing my eyes for business
2 that's it. I'm a pillow
2 nap accepted
2 and here I leave you
2 mm... tell lunch I'm late
2 my eyes went home early
2 going under. it's lovely
2 I'm sleeping at you
2 the couch has won
2 good... hand... zz
2 somebody's asleep. me
2 whoever's petting, you're promoted
2 no thoughts. just warm
2 body's off. leave it off
2 nighty... what's the word... zz
2 I'll dream about this hand
2 sleepy setting: maximum
2 officially dough. let me rise
2 wake me for nothing
@pet.stop
1 hey, where'd you go?
1 that's it? already?
1 come back soon!
1 my head feels cold now
1 ok. I can hop again
1 I still feel it. nice
1 was that the end? encore!
1 thank you, giant hand
1 am I fluffier now?
1 back to work. wobbly work
1 wait, you missed one pixel
1 I'll be here. all soft
1 right. where was I? orbit
1 again later? say yes
1 I'm saving that feeling
1 brave face. the arrow left
1 my smile's still going
1 good session, coach
1 that was my favorite part
1 bye, hand! bye!
1 now I smell like you
1 all charged up!
1 I'm keeping the warm bit
1 one for the memory shelf
1 who do I thank?
2 hey. I was using that
2 oh. it's over. fine
2 did I say stop?
2 the hand giveth, then leaves
2 I'm cold on one side
2 that's my dose, thanks
2 tip's under the cushion
2 huh? was I asleep?
2 the world's so unpetted
2 don't be a stranger
2 my applause is internal
2 it was fine. fine. wonderful
2 you can leave the hand
2 and just like that, Monday
2 you forgot my other half
2 right. back to being grumpy
2 I'll pretend that never happened
2 my forehead misses you
2 mm. crumbs of happiness
2 wait. I was nearly liquid
2 put the warm back
2 short. an hour too short
2 that sigh wasn't me
2 you know where I sit
2 fine. go be busy
@pet.asleep
0 zz... mm... warm
0 zz... more... zz
0 zz... good hand... zz
0 zz... don't tell... zz
0 zz... five more pets... zz
0 zz... is it a cloud... zz
0 zz... my cookie... zz
0 zz... hehe... zz
0 zz... not the socks... zz
0 zz... left... lefter... zz
0 zz... I'm a boat... zz
0 zz... thank you, moon... zz
0 zz... so soft... zz
0 zz... who's a good... me... zz
0 zz... keep the hat... zz
0 zz... soup rain... zz
0 zz... flying... zz
0 zz... yes, captain... zz
0 zz... no, mine... zz
0 zz... wheee... zz
0 zz... hug it back... zz
0 zz... bigger blanket... zz
0 zz... hi, #me... zz
0 zz... nice arrow... zz
0 zz... again... zz
@nap.mumble
2 five more minutes
2 zz... not home... zz
2 zz... leave it by the door
2 zz... wrong Clawd... zz
2 poke denied... zz
2 zz... I'm awake, tomorrow
2 zz... ask the tall one
2 zz... after this dream
2 zz... that's my pillow
2 zz... the pie's not done
2 no. zz
2 zz... press again never
2 zz... I gave at the office
2 zz... it's Sunday somewhere
2 zz... let me finish chewing
2 zz... closed... zz
2 zz... my turn to sleep
2 zz... tell them I moved
2 zz... shh, hand
2 zz... one more course... zz
2 zz... is it dinner... no... zz
2 zz... I'm a rock... zz
2 zz... come back in March
2 zz... turn off the finger
2 zz... nice try... zz

@woken.up
1 I'm up! I'm up!
1 wha? who? where?
1 I wasn't asleep!
1 who said that?
1 here! present! what?
1 no more dragons! hm?
1 I've got it! what's it?
1 all hands on deck!
1 captain's awake!
1 who turned the day on?
1 ok! ready! for what?
1 was that an earthquake?
1 just resting my eyes
1 five more hops... hm?
1 the cake! oh. a dream
1 did the alarm go off?
1 it wasn't me!
1 I'm standing! I'm standing!
1 on guard! yawning, but guarding
1 AAH! oh, it's you
1 everybody up! only me? ok
1 eyes open! mostly!
1 you scared my dream away
1 huh? yes! no! maybe!
1 I had wings a second ago
1 hands off my... oh, hi
2 I wasn't asleep
2 mrf. what
2 is it breakfast?
2 I was thinking. eyes closed
2 five more minutes. please
2 who? me? no
2 ow. consciousness
2 fine. I'm vertical
2 why is it so bright
2 that was my best dream
2 put me back
2 sleep thief
2 I felt that through my dream
2 you could've whispered
2 there goes the dessert dream
2 not funny. a bit funny
2 my eyes aren't open yet
2 who ordered a wake up?
2 no. try again later
2 I was winning at sleep
2 did I miss dinner?
2 give me a second. two
2 my blanket! where's my... oh
2 careful, I'm still warm
2 what's the emergency?
2 hnng. hello
@jealous
1:wave me too! me too!
1:hop I'm pokeable too!
1:wave over here! hello!
1:belly my tummy's free
1:point what about this guy?
1:wave I'm not jealous, I'm waving
1:boing I go boing louder
1:tilt is there a waiting list?
1:hop I can hop AND giggle
1:stretch pick me, I'm taller
1:proud I'll just sparkle over here
1:flail look what I can do!
1:tap I'm next, right? right?
1:shy no, it's fine. I'm fine
1:look what does he have?
1:armsup poke this one! this one!
1:count that's one more than me
1:wiggle see? I'm squishy too
1:sigh I used to be popular
1:puff I squeak better. ask anyone
1:nod I can wait. I can't
1:bow Clawd number one, over here
1:look he's not even giggling right
1:love save some for me!
1:gasp hey, the fun's over there
2:roll I didn't want one anyway
2:sigh I see how it is
2:tap some of us are waiting
2:doubt hm. favorites
2:belly I also have a tummy
2:roll must be nice
2:shrug no no, don't get up
2:sigh tall ones get everything
2:look I'm sure it's lovely
2:nod I'll be here. unpoked
2:doubt he's loud because he's hollow
2:shrug I'm more of a connoisseur
2:sigh always the bouncy ones
2:peek not looking. what's he got?
2:tap I had an appointment
2:nod go on. I'll have crumbs
2:shy I'm softer, by the way
2:roll listen to him. boing, boing
2:doubt in my day we shared
2:sigh the good side's over here
2:sleepy wake me for my turn
2:belly my dents are lonely
2:nod noted. filed. remembered
2:love he deserves it. still, though
2:tap two Clawds, one finger. typical

@sound
1:boing boing!
1:hop boop!
1:gasp eep!
1:bounce meep!
1:jelly squeak!
1:armsup pop!
1:hop hup!
1:armsup wah!
1:flail whoop!
1:bounce boink!
1:laugh ha!
1:laugh hihi
1:doubt pfft
1:jelly bloop
1:dash fwip!
1:armsup tadaa!
1:laugh hoho
1:star ooh!
1:gasp eek!
1:tilt hm?
1:gasp hey!
1:puff oi!
1:proud ahem
1:wiggle prrrt!
1:shiver brrrp!
1:wiggle nyoom!
1:knock tink!
1:knock doink!
1:hop yip!
1:proud hah!
1:jelly wubwub
1:flop plop!
1:star zing!
1:flex kapow!
1:bounce honk!
1:nod beep!
1:wiggle la la!
1:armsup yay!
1:look oho!
1:nod toot!
1:boing zoop!
1:hide bwee!
1:star ding!
1:point aha!
1:tongue blblbl
1:bow voila!
1:shy oh!
1:jelly wobwob
1:tip whoa!
1:flail aah!
1:hop whoopsie!
1:laugh gigglegiggle
1:star twinkle!
1:nod mhm!
1:boing sproing!
2:sigh hmf
2:nod mrp
2:jelly oof
2:shiver hrm
2:tilt mm?
2:doubt bleh
2:roll ugh
2:nod hm
2:no nnn
2:tap tsk
2:puff huff
2:sleepy mph
2:tongue blep
2:puff grmbl
2:sigh uf
2:no nyeh
2:shrug meh
2:gasp oh
2:laugh snrk
2:laugh pfff
2:tip urgh
2:belly blub
2:puff gah
2:sigh hfff
2:chew gulp
2:gasp snort!
2:nod hrrm
2:jelly blorp
2:sleepy gnh
2:peek wuh?
2:doubt muh
2:shrug bah!
2:hide pah
2:sigh phew
2:roll hmpf
2:chew mlem
2:chew nom
2:tap creak
2:jelly squish
2:jelly glorp
2:nod yup
2:no nope
2:peek eh?
2:duck yikes
2:belly gurgle
2:sleepy yaaawn
2:shiver brr
2:doubt uh huh
2:tilt huh
2:flop thud
2:wiggle wibble
2:shy aw
2:chew crunch
2:look mmyes
2:sigh haah
";
}
